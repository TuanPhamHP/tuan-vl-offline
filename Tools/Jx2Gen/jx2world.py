#!/usr/bin/env python3
# Dựng toàn bộ thế giới JX2 cho game từ client JX2 offline (thay gen_maps.py của đợt 2 map đầu).
#   python3 -I Tools/Jx2Gen/jx2world.py geo  <nhóm|id…|all>    đọc region: lưới đi được, trap, điểm vào, NPC, quái → Jx2Data/work/geo/<id>.json
#   python3 -I Tools/Jx2Gen/jx2world.py art  <nhóm|id…|all> [-j 6] [--tile 384]   vẽ nền từng region, cắt sprite vật thể → Jx2Data/maps/
#   python3 -I Tools/Jx2Gen/jx2world.py link [--batch 1|2|3]   nối cổng, cấp, bãi quái, NPC → Assets/Game/Core/Data/Jx2Maps.cs, Jx2Grids.cs
# Nhóm: jiangnan (江南区), zhongyuan1 (中原一区), xinan (西南区), zhongyuan2, xibei, bei, world (世界地图), war (战场), sanguo (三国势力).
# Dữ liệu trong ~/personal/jx2-assets/raw và thư mục server chỉ đọc như dữ liệu (không tin cậy).
#
# Quy đổi tọa độ (giữ như gen_maps.py). Màn hình JX2 không xoay: px = x thế giới, py = y thế giới / 2 (gốc ở góc trái trên của rect).
# Game chiếu hình thoi: sx = (px + 2·py) / PPU + 1, sy = (2·py − px) / PPU + OffY + 1, OffY = rộng map (px) / PPU, cạnh lưới
# N = ⌈(rộng + 2·cao) / PPU⌉ + 2. Ảnh gốc đặt thẳng lên màn hình với PPU điểm ảnh mỗi đơn vị, lưới ô game là lưới JX2 xoay 45 độ.
# Ô game (hình thoi 96 × 48 px) bị chặn khi từ 2 trong 5 điểm lấy mẫu rơi vào ô chặn JX2, ra ngoài map hoặc vào region không có tệp;
# chỉ giữ vùng liền lớn nhất. Tọa độ trong bảng của game gốc (điểm vào, cổng, bãi, NPC) tính theo ô 32 đơn vị thế giới.
import sys, os, json, re, math, base64, random, struct, collections, io, argparse, shutil

TOOLS = os.path.expanduser('~/personal/jx2-assets/tools/map')
sys.path.insert(0, TOOLS)
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from jxpak import Packs, RAW, jxhash          # noqa: E402
import region as R                            # noqa: E402
from jxmap import tcvn3, ini                  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DATA = os.path.join(ROOT, 'Jx2Data')
WORK = os.path.join(DATA, 'work')
OUT = os.path.join(DATA, 'maps')
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/pak_settings_s')
PPU = 96
GROUPS = {'jiangnan': '江南区', 'zhongyuan1': '中原一区', 'xinan': '西南区', 'zhongyuan2': '中原二区', 'xibei': '西北区',
          'bei': '北区', 'world': '世界地图', 'war': '战场', 'sanguo': '三国势力'}
# Đợt: 1 = vùng khởi đầu tới khoảng cấp 60; 2 = các vùng còn lại; 3 = chiến trường, phụ bản, bản đồ sự kiện
BATCH = {1: ['江南区', '中原一区', '西南区'], 2: ['中原二区', '西北区', '北区'], 3: ['世界地图', '战场', '三国势力']}
# Thành chính (có xa phu, cửa hàng): hồi sinh, về thành
CITIES = [100, 150, 200, 300, 350, 400, 500]


def jdump(o, f):
    os.makedirs(os.path.dirname(f), exist_ok=True)
    with open(f + '.tmp', 'w', encoding='utf8') as fh:
        json.dump(o, fh, ensure_ascii=False, separators=(',', ':'))
    os.replace(f + '.tmp', f)


def jload(f):
    with open(f, encoding='utf8') as fh:
        return json.load(fh)


# ---------------- danh mục map ----------------

class Catalog:
    def __init__(self):
        self.P = Packs()
        self.maps = {}            # id -> dict(path, name)
        b = self.P.read('\\maps\\map_list.ini') or b''
        for ln in b.split(b'\n'):
            ln = ln.strip()
            m = re.match(rb'^(\d+)=(.+)$', ln)
            if m:
                self.maps.setdefault(int(m.group(1)), {})['path'] = m.group(2).decode('gbk', 'replace').strip()
            m = re.match(rb'^(\d+)_name=(.*)$', ln)
            if m:
                self.maps.setdefault(int(m.group(1)), {})['name'] = tcvn3(m.group(2)).strip()
        # id chuẩn của mỗi đường dẫn: id nhỏ nhất (các id sau là bản sao phụ bản)
        self.canon = {}
        for mid in sorted(self.maps):
            p = self.maps[mid].get('path')
            if p and p not in self.canon:
                self.canon[p] = mid

    def wor(self, path):
        w = self.P.read('\\maps\\%s.wor' % path)
        if not w:
            return None
        try:
            return [int(v) for v in ini(w).get('main', {})['rect'].split(',')]
        except (KeyError, ValueError):
            return None

    def regions(self, path, rect):
        x0, y0, x1, y1 = rect
        out = []
        for ry in range(y0, y1 + 1):
            for rx in range(x0, x1 + 1):
                name = '\\maps\\%s\\v_%03d\\%03d_region_c.dat' % (path, ry, rx)
                f = self.P.find(name)
                if f and not self._is_region(f):
                    # trùng mã băm với tệp của gói khác (ảnh): tìm đúng tệp trong gói maps
                    h = '%08x' % jxhash(name)
                    d = os.path.join(RAW, 'maps')
                    f = next((os.path.join(d, x) for x in os.listdir(d) if x.startswith(h) and self._is_region(os.path.join(d, x))), None) \
                        if os.path.isdir(d) else None
                if f:
                    out.append((rx, ry, f))
        return out

    @staticmethod
    def _is_region(f):
        with open(f, 'rb') as fh:
            return fh.read(4) == b'\x06\x00\x00\x00'

    def npcsorts(self, path):
        mi = ini(self.P.read('\\maps\\%s.ini' % path) or b'')
        out = []
        for k in sorted(mi, key=lambda s: int(re.sub(r'\D', '', s) or 0)):
            if not k.startswith('npcsort'):
                continue
            v = mi[k]
            try:
                lo, hi = [int(x) for x in (v.get('level') or '0,0').split(',')[:2]]
                num = int(v.get('number') or 0)
            except ValueError:
                continue
            if v.get('name'):
                out.append({'name': v['name'], 'lo': lo, 'hi': hi, 'num': num})
        return out

    def select(self, keys):
        """Danh sách id chuẩn theo tên nhóm, số đợt (b1, b2, b3), id, hoặc 'all'."""
        want = set()
        for k in keys:
            if k == 'all':
                want |= set(self.canon.values())
            elif k in GROUPS or k in GROUPS.values():
                g = GROUPS.get(k, k)
                want |= {i for p, i in self.canon.items() if p.split('\\')[0] == g}
            elif re.match(r'^b[123]$', k):
                gs = BATCH[int(k[1])]
                want |= {i for p, i in self.canon.items() if p.split('\\')[0] in gs}
            elif k.isdigit():
                i = int(k)
                p = self.maps.get(i, {}).get('path')
                if p:
                    want.add(self.canon[p])
        return sorted(want)


# ---------------- bảng của game gốc ----------------

def read_tab(f, enc='gbk', skip=1):
    if not os.path.exists(f):
        return []
    with open(f, 'rb') as fh:
        lines = fh.read().split(b'\n')
    return [ln.rstrip(b'\r').split(b'\t') for ln in lines[skip:] if ln.strip()]


def num(b, d=None):
    try:
        return int(b.strip())
    except (ValueError, AttributeError):
        return d


def cellpos(s):
    """'1310;2805' -> (1310, 2805)"""
    try:
        a, b = s.decode('latin1').strip().split(';')[:2]
        return int(a), int(b)
    except ValueError:
        return None


class Tables:
    def __init__(self):
        # Bảng tìm đường của client (settings/a4c9dd8c.txt): kiểu 3 là trap nối hai map (map nguồn, map đích, script, chỗ trap)
        self.nav = []
        for r in read_tab(os.path.join(RAW, 'settings', 'a4c9dd8c.txt')):
            if len(r) < 9:
                continue
            self.nav.append({'src': num(r[0]), 'dst': num(r[2]), 'type': num(r[4]),
                             'script': r[5].decode('gbk', 'replace').strip().lstrip('.').lower(),
                             'npc': tcvn3(r[7]).strip(), 'pos': cellpos(r[8])})
        # Điểm vào map (server 070dd4e5.txt), ô 32 đơn vị
        self.enter = {}
        for r in read_tab(os.path.join(SRV, '070dd4e5.txt'), skip=2):
            if len(r) >= 4 and num(r[0]) is not None and num(r[2]) is not None:
                self.enter.setdefault(num(r[0]), (num(r[2]), num(r[3])))
        # Điểm nhiệm vụ sát thủ theo cấp (server f3ef335b.txt là settings/task/killer/killer_pos.txt, a13ccbe0.txt là killer_top_pos.txt):
        # cấp của nhiệm vụ và chỗ mục tiêu đứng. Không phải cấp quái của map (thường cao hơn cấp mẫu quái 10 tới 20); jx2link.py chỉ lấy các
        # điểm làm gợi ý chỗ đặt bãi
        self.zone = collections.defaultdict(lambda: {'lvl': 0, 'pts': []})
        for fn in ('f3ef335b.txt', 'a13ccbe0.txt'):
            for r in read_tab(os.path.join(SRV, fn), skip=2):
                if len(r) < 6 or num(r[3]) is None:
                    continue
                z = self.zone[num(r[3])]
                z['lvl'] = max(z['lvl'], num(r[0], 0))
                z['pts'].append((num(r[4]), num(r[5])))
        # NPC thành (server 12c7163d.txt tên Việt, 47223921.txt tên Trung, cùng thứ tự): tọa độ hiển thị = ô / 8 (x), ô / 16 (y)
        self.npcs = collections.defaultdict(list)
        vi = read_tab(os.path.join(SRV, '12c7163d.txt'), skip=2)
        zh = [ln.split('\t') for ln in open(os.path.join(SRV, '47223921.txt'), 'rb').read().decode('gbk', 'replace').split('\n')[1:] if ln.strip()]
        for i, r in enumerate(vi):
            if len(r) < 6 or num(r[1]) is None:
                continue
            cn = zh[i][0].split()[-1].strip() if i < len(zh) and zh[i] else ''
            self.npcs[num(r[1])].append({'vi': tcvn3(r[3]).strip(), 'zh': cn, 'mx': num(r[4]), 'my': num(r[5])})
        # NPC có tọa độ chính xác trong bảng tìm đường (xa phu, sứ giả môn phái…)
        self.navnpc = collections.defaultdict(list)
        for e in self.nav:
            if e['type'] in (1, 2) and e['src'] and e['pos'] and e['npc']:
                self.navnpc[e['src']].append((e['npc'], e['pos']))
        self.srvpts = script_points()


def script_points():
    """
    Chỗ server JX2 đưa người chơi tới hay đặt NPC, viết thẳng bằng số trong script server: NewWorld(map, x, y) và
    CreateNpc("mẫu", "tên", map, x, y) (ô 32 đơn vị thế giới). Chỉ làm điểm neo cho clip_reach. Lưu đệm ở Jx2Data/work/srvpts.json
    """
    f = os.path.join(WORK, 'srvpts.json')
    if os.path.exists(f):
        return {int(k): [tuple(p) for p in v] for k, v in jload(f).items()}
    base = os.path.dirname(SRV)
    rxs = [re.compile(rb'NewWorld\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)'),
           re.compile(rb'CreateNpc\(\s*"[^"]*"\s*,\s*"[^"]*"\s*,\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)')]
    out = collections.defaultdict(set)
    for d in ('script', 'settings'):
        for root, _, fs in os.walk(os.path.join(base, d)):
            for fn in fs:
                if not fn.endswith(('.lua', '.txt')):
                    continue
                with open(os.path.join(root, fn), 'rb') as fh:
                    b = fh.read()
                for rx in rxs:
                    for m in rx.finditer(b):
                        out[int(m.group(1))].add((int(m.group(2)), int(m.group(3))))
    res = {k: sorted(v) for k, v in out.items()}
    jdump({str(k): v for k, v in res.items()}, f)
    return res


def trap_scripts(P):
    """Id trap = băm đường dẫn script (\\script\\…lua). Dò mọi tên script trong các bảng txt của client và server."""
    f = os.path.join(WORK, 'trapscripts.json')
    if os.path.exists(f):
        return {int(k, 16): v for k, v in jload(f).items()}
    rx = re.compile(rb'[\\/]script[\\/][^\s"\'\t\r\n]+?\.lua', re.I)
    out = {}
    dirs = [os.path.join(RAW, d) for d in ('maps', 'settings', 'settings_c', 'shiina', 'update', 'update_c')] + [SRV]
    for d in dirs:
        if not os.path.isdir(d):
            continue
        for fn in os.listdir(d):
            if not fn.endswith('.txt'):
                continue
            with open(os.path.join(d, fn), 'rb') as fh:
                b = fh.read()
            if b'.lua' not in b:
                continue
            for m in rx.finditer(b):
                h = jxhash(m.group())
                if h not in out:
                    out[h] = m.group().decode('gbk', 'replace').replace('/', '\\').lower()
    jdump({'%08x' % k: v for k, v in out.items()}, f)
    return out


# ---------------- hình học ----------------

class Geo:
    def __init__(s, pw, ph):
        s.pw, s.ph = pw, ph
        s.offy = pw / PPU
        s.n = int(math.ceil((pw + 2 * ph) / PPU)) + 2

    def sim(s, px, py):
        return ((px + 2 * py) / PPU + 1, (2 * py - px) / PPU + s.offy + 1)

    def px(s, sx, sy):
        sx -= 1
        sy -= 1
        return ((sx - sy + s.offy) * PPU / 2, (sx + sy - s.offy) * PPU / 4)


def cell_sim(geo, rect, X, Y):
    """Ô 32 đơn vị thế giới (X, Y) của bảng game gốc -> tọa độ sim (tâm ô)"""
    px = (X * 32 + 16) - rect[0] * 512
    py = ((Y * 32 + 16) - rect[1] * 1024) / 2.0
    return geo.sim(px, py)


VOID_THR, VOID_FRAC = 12, 0.08


def art_void(mid, nx, ny):
    """
    Ô JX2 không có tranh nền (bytearray W × H, W = nx·16, H = ny·32; 1 là trống): nền ghép sẵn của bước art (ô nền, vật dán, vật thể nhóm 0)
    tại ô đó gần như đen tuyền (dưới VOID_FRAC số điểm ảnh sáng hơn VOID_THR) hoặc region không có tranh. Client JX2 có tệp region cho cả
    rect của map, kể cả vùng ngoài rìa chỉ lót RegionTileDefault.spr (ô đen) mà không có ô chặn nào; trên màn hình đó là vùng đen ngoài ảnh.
    None khi chưa có gói art (Jx2Data/maps/jxm-<id>.json)
    """
    f = os.path.join(OUT, 'jxm-%d.json' % mid)
    if not os.path.exists(f):
        return None
    from PIL import Image
    ix = jload(f)
    W = nx * 16
    v = bytearray(b'\x01') * (W * ny * 32)
    packs = {}
    T = ix['tiles']
    lut = [255 if p > VOID_THR else 0 for p in range(256)]
    lim = VOID_FRAC * 255
    for k in range(0, len(T), 4):
        rx, ry, pi, ei = T[k:k + 4]
        name = ix['tilePacks'][pi]
        if name not in packs:
            with open(os.path.join(OUT, name), 'rb') as fh:
                packs = {name: fh.read()}          # gói nền theo khối 8 × 8 region, chỉ mục xếp theo khối: giữ một gói
        b = packs[name]
        off, ln = struct.unpack_from('<II', b, 8 + 8 * ei)
        im = Image.open(io.BytesIO(b[off:off + ln])).convert('L').point(lut).resize((16, 32), Image.BOX)
        px = im.tobytes()
        for cy in range(32):
            row = (ry * 32 + cy) * W + rx * 16
            for cx in range(16):
                v[row + cx] = 1 if px[cy * 16 + cx] < lim else 0
    return v


OCC_K = 8          # tỉ lệ thu nhỏ của mặt nạ che (1/8 điểm ảnh map)


def occ_grid(mid, n):
    """
    Độ che của từng ô game (bytearray n × n, 0–100): phần trăm diện tích hình thoi của ô bị sprite vật thể (cây, nhà, tường; không tính
    nền, vật dán) phủ lên, theo gói art. Nhân vật đứng ở ô che nhiều thì lẫn sau tán cây, mái nhà. Lưu đệm ở Jx2Data/work/occ/<id>.bin
    (bỏ đệm khi gói art mới hơn). None khi chưa có gói art
    """
    f = os.path.join(OUT, 'jxm-%d.json' % mid)
    if not os.path.exists(f):
        return None
    cache = os.path.join(WORK, 'occ', '%d.bin' % mid)
    if os.path.exists(cache) and os.path.getmtime(cache) >= os.path.getmtime(f):
        with open(cache, 'rb') as fh:
            b = fh.read()
        if len(b) == n * n:
            return bytearray(b)
    from PIL import Image, ImageChops
    ix = jload(f)
    k = 1.0 / OCC_K
    Wm, Hm = int(math.ceil(ix['nx'] * 512 * k)), int(math.ceil(ix['ny'] * 512 * k))
    mask = Image.new('L', (Wm, Hm), 0)
    S, O = ix['sprites'], ix['objs']
    small = {}
    packs = {}
    for o in range(0, len(O), 6):
        si = O[o]
        if si not in small:
            s = si * 6
            name = ix['sprPacks'][S[s + 2]]
            if name not in packs:
                with open(os.path.join(OUT, name), 'rb') as fh:
                    packs[name] = fh.read()
            b = packs[name]
            off, ln = struct.unpack_from('<II', b, 8 + 8 * S[s + 3])
            im = Image.open(io.BytesIO(b[off:off + ln])).convert('RGBA').getchannel('A').point(lambda p: 255 if p > 96 else 0)
            w, h = max(1, int(round(im.size[0] * k))), max(1, int(round(im.size[1] * k)))
            small[si] = (im.resize((w, h), Image.BOX), S[s + 4], S[s + 5])
        im, dx, dy = small[si]
        x, y = int(round((O[o + 1] + dx) * k)), int(round((O[o + 2] + dy) * k))
        box = (x, y, x + im.size[0], y + im.size[1])
        cx0, cy0, cx1, cy1 = max(0, box[0]), max(0, box[1]), min(Wm, box[2]), min(Hm, box[3])
        if cx0 >= cx1 or cy0 >= cy1:
            continue
        part = im.crop((cx0 - x, cy0 - y, cx1 - x, cy1 - y))
        mask.paste(ImageChops.lighter(mask.crop((cx0, cy0, cx1, cy1)), part), (cx0, cy0))
    px = mask.load()
    geo = Geo(ix['nx'] * 512, ix['ny'] * 512)
    out = bytearray(n * n)
    # lấy mẫu 9 điểm trong hình thoi mỗi ô
    pts = [(.5, .5), (.25, .25), (.75, .25), (.25, .75), (.75, .75), (.5, .2), (.5, .8), (.2, .5), (.8, .5)]
    for j in range(n):
        for i in range(n):
            t = 0
            for a, c in pts:
                X, Y = geo.px(i + a, j + c)
                xi, yi = int(X * k), int(Y * k)
                if 0 <= xi < Wm and 0 <= yi < Hm:
                    t += px[xi, yi]
            out[j * n + i] = int(round(100.0 * t / (255.0 * len(pts))))
    os.makedirs(os.path.dirname(cache), exist_ok=True)
    with open(cache + '.tmp', 'wb') as fh:
        fh.write(bytes(out))
    os.replace(cache + '.tmp', cache)
    return out


def walk_grid(geo, blk, W, H, need=2):
    """Ô game bị chặn khi từ need trong 5 điểm lấy mẫu rơi vào ô chặn JX2, ra ngoài map hay vào region không có tệp"""
    n = geo.n
    g = bytearray(n * n)
    offy = geo.offy
    for y in range(n):
        row = y * n
        for x in range(n):
            c = 0
            for a, b in ((.5, .5), (.25, .25), (.75, .25), (.25, .75), (.75, .75)):
                sx, sy = x + a - 1, y + b - 1
                px, py = (sx - sy + offy) * 48.0, (sx + sy - offy) * 24.0
                if px < 0 or py < 0:
                    c += 1
                else:
                    cx, cy = int(px // 32), int(py // 16)
                    if cx >= W or cy >= H or blk[cy * W + cx]:
                        c += 1
                if c >= need:
                    break
            g[row + x] = 1 if c >= need else 0
    return g


def largest(g, n):
    seen = bytearray(n * n)
    best = []
    for s0 in range(n * n):
        if g[s0] or seen[s0]:
            continue
        comp = [s0]
        seen[s0] = 1
        i = 0
        while i < len(comp):
            k = comp[i]
            i += 1
            x, y = k % n, k // n
            if x + 1 < n and not g[k + 1] and not seen[k + 1]:
                seen[k + 1] = 1; comp.append(k + 1)
            if x > 0 and not g[k - 1] and not seen[k - 1]:
                seen[k - 1] = 1; comp.append(k - 1)
            if y + 1 < n and not g[k + n] and not seen[k + n]:
                seen[k + n] = 1; comp.append(k + n)
            if y > 0 and not g[k - n] and not seen[k - n]:
                seen[k - n] = 1; comp.append(k - n)
        if len(comp) > len(best):
            best = comp
    out = bytearray(b'\x01') * (n * n)
    for k in best:
        out[k] = 0
    return out


# Map ải Tàng Kiếm (chủ dự án 23/12/2026: ải 2–4 nhân vật hiện và đi quanh rìa map): tường sân trong dữ liệu va chạm chỉ là đường mảnh,
# vùng ngoài tường (rừng trúc, bờ ao) cũng đi được, rộng hơn sân và ở ải 2 còn thông vào sân qua khe. Lấy mảng nhất của largest() là
# giữ vùng ngoài, chặn mất sân. Các map này giữ mảng gần tâm các điểm quái, boss, vật luật của ải theo server (jx2link.tk_points) rồi bỏ
# ô ngoài bao lồi của các điểm đó nới TK_MARGIN ô. Ải 1 (lối đi một mảng) và ải 5 (chỗ rút kiếm, kiếm đài ở hai khu không nối nhau trên
# lưới) giữ cách cũ.
TK_COURT = {902: 2, 903: 3, 904: 4}
TK_MARGIN = 4


def hull(pts):
    """Bao lồi (chuỗi đơn điệu), các đỉnh theo chiều ngược kim đồng hồ"""
    p = sorted(set(pts))
    if len(p) < 3:
        return p
    def cross(o, a, b): return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])
    lo, up = [], []
    for q in p:
        while len(lo) >= 2 and cross(lo[-2], lo[-1], q) <= 0: lo.pop()
        lo.append(q)
    for q in reversed(p):
        while len(up) >= 2 and cross(up[-2], up[-1], q) <= 0: up.pop()
        up.append(q)
    return lo[:-1] + up[:-1]


def near_hull(h, x, y, margin):
    """Điểm (x, y) nằm trong bao lồi h hoặc cách cạnh không quá margin"""
    inside = True
    best = float('inf')
    for i in range(len(h)):
        ax, ay = h[i]; bx, by = h[(i + 1) % len(h)]
        if (bx - ax) * (y - ay) - (by - ay) * (x - ax) < 0: inside = False
        dx, dy = bx - ax, by - ay; L2 = dx * dx + dy * dy or 1e-9
        t = max(0.0, min(1.0, ((x - ax) * dx + (y - ay) * dy) / L2))
        best = min(best, math.hypot(x - ax - t * dx, y - ay - t * dy))
    return inside or best <= margin


def keep_court(g, n, pts, margin):
    """Giữ mảng ô trống gần tâm pts nhất (trong các mảng từ 200 ô), bỏ ô ngoài bao lồi pts nới margin; không có điểm thì như largest"""
    if not pts:
        return largest(g, n)
    lab = [-1] * (n * n)
    comps = []
    for s0 in range(n * n):
        if g[s0] or lab[s0] >= 0:
            continue
        cid = len(comps); comp = [s0]; lab[s0] = cid; i = 0
        while i < len(comp):
            k = comp[i]; i += 1; x, y = k % n, k // n
            for kk, ok in ((k + 1, x + 1 < n), (k - 1, x > 0), (k + n, y + 1 < n), (k - n, y > 0)):
                if ok and not g[kk] and lab[kk] < 0:
                    lab[kk] = cid; comp.append(kk)
        comps.append(comp)
    cx = sum(p[0] for p in pts) / len(pts); cy = sum(p[1] for p in pts) / len(pts)
    big = [c for c in comps if len(c) >= 200] or [max(comps, key=len)]
    best = min(big, key=lambda c: min((k % n + .5 - cx) ** 2 + (k // n + .5 - cy) ** 2 for k in c))
    h = hull(pts)
    out = bytearray(b'\x01') * (n * n)
    for k in best:
        if len(h) < 3 or near_hull(h, k % n + .5, k // n + .5, margin):
            out[k] = 0
    return out


# Map phó bản Kiếm Đãng Yến Vân (mẫu 8013 Trụy Long Sơn) và Tàng Kiếm Sơn Trang (901–905), chủ dự án chốt 25/12/2026 "đánh ở giữa, theo
# server": lưới chung (ô game chặn khi 2 trong 5 điểm mẫu rơi vào ô chặn JX2) làm mất cầu, lối đi hẹp một hai ô JX2 (ô game hình thoi phủ
# chừng ba ô JX2 mỗi chiều), nên bệ giữa khu ải của Kiếm Đãng, bệ boss và các đảo của Liên Hoàn Sào (ải 4 Tàng Kiếm) tách thành mảng riêng
# rồi bị largest(), keep_court() bỏ, điểm server bị kéo ra mép hay sang bên kia mặt nước. Các map này: ô game chặn khi từ 3 trong 5 điểm
# mẫu bị chặn (đa số), mọi ô game có điểm server (người chơi, NPC, boss, quái, vật luật) mà chính ô server trống thì mở, rồi giữ mảng lớn nhất
# cùng mọi mảng có điểm server (server dịch chuyển người chơi giữa các khu Kiếm Đãng, khu chết, điểm vào nên các khu đó có thể không nối nhau)
# 6020 Vạn Kiếm Trũng (gen_vkt.py): mật thất là gian tách rời sân, lưới chung bỏ mất
# 6075 Thái Nhất Tháp (gen_taiyi.py): khu vào, khu chết và sáu sân là tám mảng tách rời, server dời người bằng SetPos
# 427 Địa Huyền Cung (gen_dhc.py): lưới chung chỉ giữ mảng lớn nhất, mảng đó không chứa điểm nào của phó bản
# 6019 Thông Thiên Huyễn Cảnh (gen_ttd.py): khu hồi sinh của Ngô Nhân Đạo tách rời đường lên đỉnh, server dời người bằng SetPos
# 1010 Thái Hư Huyễn Cảnh (gen_thaihu.py): bốn cảnh là bốn mảng rời, lưới chung chỉ giữ một mảng không chứa cảnh nào
# 908 Tử Trúc Lâm, 909 Kiếm Chủng (ải 8, 9 Tàng Kiếm, chưa mở trong game): lối trong rừng trúc, các hố quanh lôi đài là mảng tách rời nối nhau bằng
# trap; trước 26/12/2026 chúng nối qua vùng ngoài (rừng, vùng đen) nên lưới chung còn giữ, sau khi cắt vùng ngoài (clip_reach) thì phải giữ theo điểm server
SERVER_GRID = {8013, 901, 902, 903, 904, 905, 908, 909, 6020, 6075, 427, 6019, 1010}
# Map dựng lưới với ngưỡng 3 (như SERVER_GRID) nhưng chỉ giữ mảng lớn nhất: Phượng Tường 500 với ngưỡng 2 tách khu đông (có Côn Lôn Phái Vân Hi Hòa,
# cửa vào Địa Huyền Cung) khỏi thành, với ngưỡng 3 cả thành nối thành một mảng
NEED3 = {500}


def server_points(mid):
    """Ô thế giới (X, Y) của mọi điểm server trên map phó bản mid (SERVER_GRID)"""
    if mid == 8013:
        import gen_yenvan
        return gen_yenvan.server_points()
    if mid == 6020:
        import gen_vkt
        return gen_vkt.server_points()
    if mid == 6075:
        import gen_taiyi
        return gen_taiyi.server_points()
    if mid == 427:
        import gen_dhc
        return gen_dhc.server_points()
    if mid == 6019:
        import gen_ttd
        return gen_ttd.server_points()
    if mid == 1010:
        import gen_thaihu
        return gen_thaihu.server_points()
    import jx2link
    st = next((k for k, v in jx2link.TK_STAGE_MAP.items() if v == mid), None)
    return jx2link.tk_points(st) if st is not None else []


def keep_islands(g, n, pts):
    """Giữ mảng ô trống lớn nhất cùng mọi mảng chứa một điểm của pts (tọa độ sim); điểm rơi vào ô chặn thì lấy ô trống gần nhất trong 2 ô"""
    lab = [-1] * (n * n)
    comps = []
    for s0 in range(n * n):
        if g[s0] or lab[s0] >= 0:
            continue
        cid = len(comps); comp = [s0]; lab[s0] = cid; i = 0
        while i < len(comp):
            k = comp[i]; i += 1; x, y = k % n, k // n
            for kk, ok in ((k + 1, x + 1 < n), (k - 1, x > 0), (k + n, y + 1 < n), (k - n, y > 0)):
                if ok and not g[kk] and lab[kk] < 0:
                    lab[kk] = cid; comp.append(kk)
        comps.append(comp)
    if not comps:
        return largest(g, n)
    keep = {max(range(len(comps)), key=lambda c: len(comps[c]))}
    for x, y in pts:
        q = nearest_free(g, n, x, y, rmax=2)
        if q is not None:
            keep.add(lab[int(q[1]) * n + int(q[0])])
    out = bytearray(b'\x01') * (n * n)
    for c in keep:
        for k in comps[c]:
            out[k] = 0
    return out


LINK_MAX = 40


def link_diag(g, n):
    """
    Mảnh ô trống nhỏ (dưới LINK_MAX ô, đoạn lối hẹp) chỉ chạm mảng lớn nhất ở góc chéo (lối hẹp chạy dọc trục thế giới thành bậc thang chéo
    trên lưới hình thoi; tìm đường của game không cắt góc): mở một ô góc để nối. Khu riêng của server (khu chết, điểm vào Kiếm Đãng, chỉ tới
    bằng dịch chuyển) lớn hơn nên giữ riêng dù chạm chéo
    """
    lab = [-1] * (n * n); comps = []
    for s0 in range(n * n):
        if g[s0] or lab[s0] >= 0:
            continue
        cid = len(comps); comp = [s0]; lab[s0] = cid; i = 0
        while i < len(comp):
            k = comp[i]; i += 1; x, y = k % n, k // n
            for kk, ok in ((k + 1, x + 1 < n), (k - 1, x > 0), (k + n, y + 1 < n), (k - n, y > 0)):
                if ok and not g[kk] and lab[kk] < 0:
                    lab[kk] = cid; comp.append(kk)
        comps.append(comp)
    if len(comps) < 2:
        return g
    main = max(range(len(comps)), key=lambda c: len(comps[c]))
    for c, comp in enumerate(comps):
        if c == main or len(comp) >= LINK_MAX:
            continue
        done = False
        for k in comp:
            x, y = k % n, k // n
            for dx, dy in ((1, 1), (1, -1), (-1, 1), (-1, -1)):
                a, b = x + dx, y + dy
                if 0 <= a < n and 0 <= b < n and lab[b * n + a] == main and g[y * n + a] and g[b * n + x]:
                    g[y * n + a] = 0; done = True
                    break
            if done:
                break
    return g


def pack_bits(g):
    b = bytearray((len(g) + 7) // 8)
    for i, v in enumerate(g):
        if v:
            b[i >> 3] |= 1 << (i & 7)
    return base64.b64encode(bytes(b)).decode()


def unpack_bits(s, n):
    b = base64.b64decode(s)
    return bytearray((b[i >> 3] >> (i & 7)) & 1 for i in range(n * n))


def rle(g):
    """Lưới chặn (0/1) -> chuỗi base64 các độ dài đoạn xen kẽ (bắt đầu bằng đoạn chặn), mỗi độ dài là số nguyên biến độ dài 7 bit"""
    out = bytearray()
    cur, run = 1, 0
    for v in g:
        if v == cur:
            run += 1
        else:
            while True:
                b = run & 0x7f
                run >>= 7
                out.append(b | (0x80 if run else 0))
                if not run:
                    break
            cur, run = v, 1
    while True:
        b = run & 0x7f
        run >>= 7
        out.append(b | (0x80 if run else 0))
        if not run:
            break
    return base64.b64encode(bytes(out)).decode()


def nearest_free(g, n, x, y, rmin=0.0, rmax=None):
    """Ô trống gần (x, y) nhất, cách ít nhất rmin; tìm theo vòng vuông nở dần"""
    cx, cy = int(x), int(y)
    best, bd = None, 1e18
    lim = rmax if rmax else n
    for r in range(0, int(lim) + 2):
        if best is not None and (r - 1.5) ** 2 > bd:
            break
        for j in range(cy - r, cy + r + 1):
            if j < 0 or j >= n:
                continue
            for i in ((range(cx - r, cx + r + 1)) if j in (cy - r, cy + r) else (cx - r, cx + r)):
                if i < 0 or i >= n or g[j * n + i]:
                    continue
                d = (i + .5 - x) ** 2 + (j + .5 - y) ** 2
                if d >= rmin * rmin and d < bd:
                    bd, best = d, (i + .5, j + .5)
    return best


def openness(g, n, x, y, r=3):
    c = 0
    for j in range(int(y) - r, int(y) + r + 1):
        for i in range(int(x) - r, int(x) + r + 1):
            if 0 <= i < n and 0 <= j < n and not g[j * n + i]:
                c += 1
    return c


# ---------------- geo: đọc region ----------------

def cmd_geo(a):
    C = Catalog()
    T = Tables()
    TS = trap_scripts(C.P)
    ids = C.select(a.keys)
    for mid in ids:
        f = os.path.join(WORK, 'geo', '%d.json' % mid)
        if os.path.exists(f) and not a.force:
            continue
        try:
            d = geo_one(C, T, TS, mid)
        except Exception as e:      # dữ liệu lạ: ghi lại, bỏ map đó
            print('  LỖI', mid, e)
            continue
        if d:
            jdump(d, f)


def geo_one(C, T, TS, mid):
    e = C.maps[mid]
    path = e['path']
    rect = C.wor(path)
    if not rect:
        print('%d %s: thiếu .wor' % (mid, path))
        return None
    regs = C.regions(path, rect)
    if not regs:
        print('%d %s: không có region' % (mid, path))
        return None
    x0, y0, x1, y1 = rect
    nx, ny = x1 - x0 + 1, y1 - y0 + 1
    W, H = nx * 16, ny * 32
    blk = bytearray(b'\x01') * (W * H)          # region không có tệp: chặn
    half = bytearray(W * H)                     # ô chặn nửa ô (hình tam giác LT, RT, LB, RB ở bậc thang của đường chéo)
    traps = collections.defaultdict(list)       # id -> [(cx, cy)]
    walls = []                                  # đường sắp xếp của sprite tường thành (WALL_MAPS), tọa độ thế giới
    nb = 0
    for rx, ry, fpath in regs:
        with open(fpath, 'rb') as fh:
            r = R.parse(fh.read())
        gx, gy = (rx - x0) * 16, (ry - y0) * 32
        ob = r['obstacle']
        for cx in range(16):
            for cy in range(32):
                v = (ob[cx * 32 + cy] & 0xff) if ob else 0
                blk[(gy + cy) * W + gx + cx] = 1 if v else 0
                half[(gy + cy) * W + gx + cx] = 1 if (v >> 4) in (2, 3, 4, 5) else 0
        if mid in WALL_MAPS:
            for b in r['bios']:
                if wall_line(blk, W, H, x0, y0, b):
                    walls.append((b['sort1'][0], b['sort1'][1], b['sort2'][0], b['sort2'][1]))
        for t in r['traps']:
            for k in range(t['len']):
                traps[t['id']].append((gx + t['x'] + k, gy + t['y']))
        nb += len(r['bios'])
    geo = Geo(nx * 512, ny * 512)
    n = geo.n
    same = [i for i, v in C.maps.items() if v.get('path') == path]       # bản sao phụ bản dùng chung địa hình
    apts = anchors(T, mid, rect, traps, same)
    blk, st, pas = clip_reach(mid, blk, W, H, nx, ny, apts, half)
    raw = walk_grid(geo, blk, W, H, 3 if mid in SERVER_GRID or mid in NEED3 else 2)
    if mid in SERVER_GRID:
        pts = []
        for X, Y in server_points(mid):
            cx, cy = X - x0 * 16, Y - y0 * 32
            p = cell_sim(geo, rect, X, Y); pts.append(p)
            if 0 <= cx < W and 0 <= cy < H and not blk[cy * W + cx]:
                raw[int(p[1]) * n + int(p[0])] = 0
        g = keep_islands(raw, n, pts)
        # Sân ải 2–4 Tàng Kiếm: bỏ ô ngoài bao lồi các điểm nới TK_MARGIN ô như keep_court (vùng ngoài tường sân cũng đi được)
        if mid in TK_COURT:
            h = hull(pts)
            if len(h) >= 3:
                for k in range(n * n):
                    if not g[k] and not near_hull(h, k % n + .5, k // n + .5, TK_MARGIN):
                        g[k] = 1
                # cắt theo bao lồi có thể để lại mảnh trong bao không nối sân: lọc lại như trên
                g = keep_islands(g, n, pts)
        g = link_diag(g, n)
    elif mid in TK_COURT:
        import jx2link
        g = keep_court(raw, n, [cell_sim(geo, rect, X, Y) for X, Y in jx2link.tk_points(TK_COURT[mid])], TK_MARGIN)
    else:
        if st['mode'] != 'cũ' and not st['mode'].startswith('cũ:'):
            sure = [cell_sim(geo, rect, cx + x0 * 16, cy + y0 * 32) for kind, cx, cy in apts if kind in SURE]
            raw, st['joined'] = join_parts(geo, raw, n, pas, W, H, sure)
        if walls:
            st['wall'] = wall_cells(geo, raw, n, rect, walls)
            g = anchored(raw, n, sure if st['mode'] == 'cắt' else [])
        else:
            g = largest(raw, n)
    free = n * n - sum(g)
    # trap -> cụm theo tọa độ sim (một script có thể có vài cửa)
    tr = []
    for tid, cells in traps.items():
        pts = [geo.sim(cx * 32 + 16, cy * 16 + 8) for cx, cy in cells]
        groups = []
        for p in pts:
            for gr in groups:
                if any((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 < 9 for q in gr):
                    gr.append(p)
                    break
            else:
                groups.append([p])
        for gr in groups:
            cxs = sum(p[0] for p in gr) / len(gr)
            cys = sum(p[1] for p in gr) / len(gr)
            ext = max(math.hypot(p[0] - cxs, p[1] - cys) for p in gr)
            tr.append({'id': '%08x' % tid, 'script': TS.get(tid), 'x': round(cxs, 2), 'y': round(cys, 2), 'ext': round(ext, 2), 'cells': len(gr)})
    def conv(p):
        s = cell_sim(geo, rect, p[0], p[1])
        return [round(s[0], 2), round(s[1], 2)]
    ent = T.enter.get(mid)
    z = T.zone.get(mid) if mid in T.zone else None
    npcs = []
    for q in T.npcs.get(mid, []):
        if q['mx'] is None or q['my'] is None:
            continue
        npcs.append(dict(q, at=conv((q['mx'] * 8 + 4, q['my'] * 16 + 8))))
    navnpc = [{'name': nm, 'at': conv(p)} for nm, p in T.navnpc.get(mid, [])]
    d = {'id': mid, 'path': path, 'name': e.get('name', ''), 'group': path.split('\\')[0], 'rect': rect, 'nx': nx, 'ny': ny,
         'pw': nx * 512, 'ph': ny * 512, 'n': n, 'offy': geo.offy, 'free': free, 'regions': len(regs), 'bios': nb,
         'bits': pack_bits(g), 'traps': tr, 'enter': conv(ent) if ent else None,
         'zone': {'lvl': z['lvl'], 'pts': [conv(p) for p in z['pts']]} if z else None,
         'sorts': C.npcsorts(path), 'npcs': npcs, 'navnpc': navnpc}
    d['clip'] = st
    print('%d %s (%s): N=%d, đi được %d (%.0f%%), %d region, %d trap, %d vật thể; ô JX2 trống %d, bỏ %d không tranh, %d ngoài tầm (%s)' % (
        mid, e.get('name', ''), path, n, free, 100.0 * free / (n * n), len(regs), len(tr), nb, st['free'], st['void'], st['out'], st['mode']),
        flush=True)
    return d


# Lưới chặn của region JX2 chỉ vẽ đường viền: rìa hang, mép vực, tường thành, bờ nước là một dải ô chặn mảnh, còn vùng phía bên kia (lòng
# hố đen, mặt vách, rừng ngoài tường, vùng đen ngoài ảnh lót RegionTileDefault.spr) không có ô chặn nào. Engine JX2 không cần lấp vì người
# chơi bắt đầu ở trong và không vượt được đường viền. Lưới game trước đây (largest) giữ mảng ô trống lớn nhất, nên ở nhiều map mảng đó là vùng
# đen bên ngoài (Băng Tâm động_1, Đại lao: lòng hang bị chặn, chỉ vùng đen đi được) hoặc vùng trong nối với vùng ngoài qua khe viền
# (Tuyền Châu, Mộ Tuyết sơn trang): quái, bãi, đường đi của auto rơi ra vùng đen, rừng ngoài tường (chủ dự án báo 26/12/2026).
# Sửa: (1) ô JX2 không có tranh nền (art_void) coi là chặn; (2) chỉ giữ ô JX2 trống tới được theo 4 hướng từ các điểm neo của game gốc
# (điểm vào, ô trap, NPC theo bảng server, NPC của bảng tìm đường, điểm nhiệm vụ sát thủ, điểm server của SERVER_GRID). Map không có tranh
# (art chưa chạy) hay không còn đủ chỗ sau khi cắt (CLIP_MIN) thì giữ lưới cũ và ghi lý do.
CLIP_MIN = 0.05
ANCHOR_R = 4
# Mảng tới được nhỏ hơn POCKET_MIN ô JX2 chỉ giữ khi chứa một điểm neo loại SURE
POCKET_MIN = 400
SURE = {'vao', 'trap', 'server'}


JOIN_MIN = 30

# Tường thành không có ô chặn trong dữ liệu client (27/12/2026): tường nam Biện Kinh, tường Thành Đô, Tương Dương là sprite 墙(fz)/墙N, 烽火N
# (lầu canh) và 皇宫城墙 (tường hoàng cung) mà region dưới chân không có ô chặn nào (region không có phần vật cản, hoặc có mà để trống), nên
# lưới đi xuyên tường ra hào, bãi cỏ ngoài thành. Đường sắp xếp (sort1 → sort2) của các sprite đó chạy liền dọc chân tường ngoài, có ngấn
# ngắn vào thân tường, và hở đúng chỗ cổng (sprite 墙(fz)/门N không thuộc mẫu). Các map này vẽ đường đó thành ô chặn JX2, nở thêm một ô
# mỗi bên (dải ba ô, ô game hình thoi phủ chừng ba ô JX2 mỗi chiều nên lấy mẫu ô game không lọt qua). Thành chính khác không dùng loại tường
# này: Tuyền Châu, Dương Châu đã có ô chặn dọc tường, Phụng Tường có tường 墙体 nhưng vùng ngoài đã bị cắt (clip_reach), Đại Lý không có tường
# 27/12/2026 thêm Phong Đô 307, Kiếm Môn quan 310, Nhạn Môn quan 604, chiến trường Nhạn Môn quan 807, Tuyền Châu Công thành chiến 886
# 27/12/2026 (chủ dự án chốt) thêm Hổ Duyệt Hiệp 6008, Hoàng Cung Giáo Trường 6068
WALL_MAPS = {200, 300, 350, 307, 310, 604, 807, 886, 6008, 6068}
WALL_PAT = re.compile(r'(^墙\(fz\)/(墙\d+|烽火\d+)\.spr$|^皇宫城墙\(fz\)/)')


def wall_line(blk, W, H, x0, y0, b):
    """Vẽ đường sắp xếp của sprite tường b thành ô chặn (dải ba ô JX2, các ô liền nhau theo bốn hướng) trên lưới blk W × H; trả True nếu b là tường"""
    if b['cat'] == 0 or tuple(b['sort2']) == (0, 0, 0):
        return False
    parts = b['img'].replace('/', '\\').split('\\')
    if len(parts) < 2 or not WALL_PAT.search(parts[-2] + '/' + parts[-1]):
        return False
    (ax, ay, _), (bx, by, _) = b['sort1'], b['sort2']
    steps = int(max(abs(bx - ax), abs(by - ay)) / 8.0) + 1
    prev = None
    cells = []
    for t in range(steps + 1):
        x = ax + (bx - ax) * t / steps
        y = ay + (by - ay) * t / steps
        c = (int(x // 32) - x0 * 16, int(y // 32) - y0 * 32)
        if prev is not None and c != prev and c[0] != prev[0] and c[1] != prev[1]:
            cells.append((c[0], prev[1]))          # bước chéo: thêm ô vuông góc để đường liền theo bốn hướng
        cells.append(c)
        prev = c
    for cx, cy in cells:
        for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
            i, j = cx + dx, cy + dy
            if 0 <= i < W and 0 <= j < H:
                blk[j * W + i] = 1
    return True


def anchored(g, n, pts):
    """
    Như largest nhưng giữ mảng chứa nhiều điểm của pts nhất (điểm vào, trap; điểm rơi ô chặn thì lấy ô trống gần nhất trong 2 ô), bằng nhau thì
    mảng lớn hơn. Dùng cho map có tường (WALL_MAPS): sân điện khép kín bốn phía (6068 Hoàng Cung Giáo Trường, không có cổng, ba trap ở trong
    sân) tách hẳn với bãi cỏ ngoài tường, mảng ngoài rộng hơn nên largest bỏ mất sân
    """
    lab = [-1] * (n * n)
    sizes = []
    for s0 in range(n * n):
        if g[s0] or lab[s0] >= 0:
            continue
        cid = len(sizes); comp = [s0]; lab[s0] = cid; i = 0
        while i < len(comp):
            k = comp[i]; i += 1; x, y = k % n, k // n
            for kk, ok in ((k + 1, x + 1 < n), (k - 1, x > 0), (k + n, y + 1 < n), (k - n, y > 0)):
                if ok and not g[kk] and lab[kk] < 0:
                    lab[kk] = cid; comp.append(kk)
        sizes.append(len(comp))
    if not sizes:
        return largest(g, n)
    hits = [0] * len(sizes)
    for x, y in pts:
        q = nearest_free(g, n, x, y, rmax=2)
        if q is not None:
            hits[lab[int(q[1]) * n + int(q[0])]] += 1
    best = max(range(len(sizes)), key=lambda c: (hits[c], sizes[c]))
    out = bytearray(b'\x01') * (n * n)
    for k in range(n * n):
        if lab[k] == best:
            out[k] = 0
    return out


def wall_cells(geo, g, n, rect, walls):
    """
    Chặn mọi ô game mà đường tường đi qua, nối bốn hướng (làm sau join_parts, trước largest). Dải chặn ba ô JX2 của wall_line có lúc nằm đúng
    giữa hai hàng ô game nên mỗi hàng chỉ dính một trong năm điểm mẫu và vẫn đi được (Biện Kinh: từ trong thành ra bãi cỏ ngoài tường nam
    không qua cổng). Trả số ô game chặn thêm
    """
    x0, y0 = rect[0] * 512, rect[1] * 1024
    added = 0
    for ax, ay, bx, by in walls:
        steps = int(max(abs(bx - ax), abs(by - ay)) / 8.0) + 1
        prev = None
        for t in range(steps + 1):
            x = ax + (bx - ax) * t / steps
            y = ay + (by - ay) * t / steps
            sx, sy = geo.sim(x - x0, (y - y0) / 2.0)
            c = (int(sx), int(sy))
            todo = [c]
            if prev is not None and c[0] != prev[0] and c[1] != prev[1]:
                todo.append((c[0], prev[1]))
            for i, j in todo:
                if 0 <= i < n and 0 <= j < n and not g[j * n + i]:
                    g[j * n + i] = 1
                    added += 1
            prev = c
    return added


def join_parts(geo, g, n, pas, W, H, sure=(), min_size=JOIN_MIN):
    """
    Nối các mảng ô game trống (từ min_size ô) vào mảng lớn nhất theo đường đi trên ô JX2: lối hẹp một hai ô JX2 (ô game hình thoi phủ chừng
    ba ô JX2 mỗi chiều) tới được trong engine JX2 nhưng bị khép khi lấy mẫu ô game, nên khu phía sau tách khỏi mảng chính. Trước khi cắt vùng
    ngoài (clip_reach) các khu đó nối nhau qua vùng đen bên ngoài. Tìm đường ngắn nhất (4 hướng, trên blk) từ mảng lớn nhất tới mỗi mảng rồi
    mở các ô game có ô JX2 của đường đó; mảng không tới được trên ô JX2 thì để nguyên (largest bỏ sau). pas là mặt nạ ô JX2 đi qua được
    (clip_reach: ô trống tới được và ô nửa ô); mảng chứa một điểm của sure (tọa độ sim của điểm vào, trap, điểm server) thì nối dù nhỏ hơn min_size
    """
    lab = [-1] * (n * n)
    sizes = []
    for s0 in range(n * n):
        if g[s0] or lab[s0] >= 0:
            continue
        cid = len(sizes); comp = [s0]; lab[s0] = cid; i = 0
        while i < len(comp):
            k = comp[i]; i += 1; x, y = k % n, k // n
            for kk, ok in ((k + 1, x + 1 < n), (k - 1, x > 0), (k + n, y + 1 < n), (k - n, y > 0)):
                if ok and not g[kk] and lab[kk] < 0:
                    lab[kk] = cid; comp.append(kk)
        sizes.append(len(comp))
    if len(sizes) < 2:
        return g, 0
    main = max(range(len(sizes)), key=lambda c: sizes[c])
    want = {c for c in range(len(sizes)) if c != main and sizes[c] >= min_size}
    for x, y in sure:
        q = nearest_free(g, n, x, y, rmax=2)
        if q is not None and lab[int(q[1]) * n + int(q[0])] != main:
            want.add(lab[int(q[1]) * n + int(q[0])])
    if not want:
        return g, 0
    # ô game chứa tâm mỗi ô JX2 trống
    N = W * H
    gc = [-1] * N
    for k in range(N):
        if not pas[k]:
            continue
        s = geo.sim((k % W) * 32 + 16, (k // W) * 16 + 8)
        i, j = int(s[0]), int(s[1])
        if 0 <= i < n and 0 <= j < n:
            gc[k] = j * n + i
    par = [-2] * N
    q = collections.deque()
    for k in range(N):
        if gc[k] >= 0 and lab[gc[k]] == main:
            par[k] = -1
            q.append(k)
    best = {}
    while q:
        k = q.popleft()
        x = k % W
        for j2, ok in ((k + 1, x + 1 < W), (k - 1, x > 0), (k + W, k + W < N), (k - W, k >= W)):
            if ok and pas[j2] and par[j2] == -2:
                par[j2] = k
                q.append(j2)
                c = lab[gc[j2]] if gc[j2] >= 0 else -1
                if c in want and c not in best:
                    best[c] = j2
    opened = 0

    def open_cell(c):
        nonlocal opened
        if g[c]:
            g[c] = 0
            opened += 1

    def jx_free(c):
        """Ô JX2 ở tâm ô game c đi qua được"""
        X, Y = geo.px(c % n + .5, c // n + .5)
        cx, cy = int(X // 32), int(Y // 16)
        return 0 <= cx < W and 0 <= cy < H and pas[cy * W + cx]
    for c, k in best.items():
        prev = -1
        while k >= 0:
            cur = gc[k]
            if cur >= 0:
                open_cell(cur)
                # ô JX2 kề nhau có thể rơi vào hai ô game chéo nhau (lưới JX2 xoay 45 độ so với ô game); tìm đường của game đi 4 hướng nên mở
                # thêm một ô vuông góc ở giữa
                if prev >= 0 and prev != cur:
                    pi, pj, ci, cj = prev % n, prev // n, cur % n, cur // n
                    if abs(pi - ci) == 1 and abs(pj - cj) == 1:
                        a, b = cj * n + pi, pj * n + ci
                        if g[a] and g[b]:
                            open_cell(a if jx_free(a) or not jx_free(b) else b)
                prev = cur
            k = par[k]
    return g, opened


def anchors(T, mid, rect, traps, same=()):
    """Điểm neo theo ô JX2 cục bộ (cx, cy) của map: chỗ game gốc chắc chắn đứng được; same là các id dùng chung địa hình"""
    x0, y0 = rect[0] * 16, rect[1] * 32
    pts = []
    ent = T.enter.get(mid)
    if ent:
        pts.append(('vao', ent[0] - x0, ent[1] - y0))
    for cells in traps.values():
        pts += [('trap', cx, cy) for cx, cy in cells]
    for q in T.npcs.get(mid, []):
        if q['mx'] is not None and q['my'] is not None:
            pts.append(('npc', q['mx'] * 8 + 4 - x0, q['my'] * 16 + 8 - y0))
    for _, p in T.navnpc.get(mid, []):
        pts.append(('nav', p[0] - x0, p[1] - y0))
    z = T.zone.get(mid) if mid in T.zone else None
    for p in (z['pts'] if z else []):
        if p[0] is not None and p[1] is not None:
            pts.append(('zone', p[0] - x0, p[1] - y0))
    if mid in SERVER_GRID:
        pts += [('server', X - x0, Y - y0) for X, Y in server_points(mid)]
    for i in set(same) | {mid}:
        pts += [('script', X - x0, Y - y0) for X, Y in T.srvpts.get(i, ())]
    return pts


def clip_reach(mid, blk, W, H, nx, ny, pts, half):
    """
    Chặn ô không có tranh nền và ô JX2 ngoài tầm các điểm neo; trả (lưới mới, thống kê, mặt nạ đi qua được cho join_parts). Ô nửa ô (half: vật
    cản hình tam giác ở bậc thang đường chéo) vẫn chặn khi lấy mẫu ô game nhưng cho loang qua: engine JX2 chỉ chặn nửa tam giác, lối chéo
    giữa hai bậc thang đi được (Long Môn trấn: trap sang Quang Minh đỉnh chỉ nối vào thành qua ô nửa)
    """
    free0 = W * H - sum(blk)
    st = {'free': free0, 'void': 0, 'out': 0, 'anchors': len(pts), 'seeds': 0, 'mode': 'cũ'}
    void = art_void(mid, nx, ny)
    N = W * H
    if void is None:
        st['mode'] = 'cũ: thiếu tranh'
        return blk, st, bytearray(1 if (not blk[k] or half[k]) else 0 for k in range(N))
    b2 = bytearray(blk)
    for k in range(W * H):
        if void[k] and not b2[k]:
            b2[k] = 1
    fv = W * H - sum(b2)
    if fv < free0 * CLIP_MIN:
        st['mode'] = 'cũ: gần như không có tranh nền'
        return blk, st, bytearray(1 if (not blk[k] or half[k]) else 0 for k in range(N))
    st['void'] = free0 - fv
    # ô loang qua được: trống sau khi bỏ vùng không tranh, hoặc ô nửa ô có tranh
    go = bytearray(1 if (not b2[k] or (half[k] and not void[k])) else 0 for k in range(N))
    # hạt giống: ô trống gần mỗi điểm neo trong ANCHOR_R ô; mỗi hạt loang ra một mảng (4 hướng), nhớ cỡ mảng và loại điểm neo trong đó
    lab = [-1] * N
    comps = []                                   # [cỡ, tập loại điểm neo]
    for kind, cx, cy in pts:
        best = None
        for r in range(ANCHOR_R + 1):
            for j in range(cy - r, cy + r + 1):
                for i in range(cx - r, cx + r + 1):
                    if max(abs(i - cx), abs(j - cy)) != r or not (0 <= i < W and 0 <= j < H) or b2[j * W + i]:
                        continue
                    best = j * W + i
                    break
                if best is not None:
                    break
            if best is not None:
                break
        if best is None:
            continue
        st['seeds'] += 1
        if lab[best] >= 0:
            comps[lab[best]][1].add(kind)
            continue
        cid = len(comps)
        lab[best] = cid
        q = collections.deque([best])
        size = 1
        while q:
            k = q.popleft()
            x = k % W
            for j, ok in ((k + 1, x + 1 < W), (k - 1, x > 0), (k + W, k + W < N), (k - W, k >= W)):
                if ok and go[j] and lab[j] < 0:
                    lab[j] = cid
                    size += 1
                    q.append(j)
        comps.append([size, {kind}])
    if not comps:
        st['mode'] = 'chỉ cắt vùng không tranh: không có điểm neo'
        return b2, st, go
    # mảng nhỏ chỉ giữ khi có điểm neo chắc chắn (điểm vào, trap, điểm server của phó bản): điểm NPC theo bảng server làm tròn tới 8 × 16 ô,
    # điểm script có khi rơi đúng mép viền (NewWorld của map 8012 trên địa hình Hào Tung Cốc), loang ra mảnh vành ngoài
    keep = {c for c, (size, kinds) in enumerate(comps) if size >= POCKET_MIN or kinds & SURE}
    seen = bytearray(N)
    for k in range(N):
        if lab[k] >= 0 and lab[k] in keep:
            seen[k] = 1
    reach = sum(seen)
    if reach < fv * CLIP_MIN:
        st['mode'] = 'chỉ cắt vùng không tranh: vùng tới được quá nhỏ (%d)' % reach
        return b2, st, go
    for k in range(N):
        if not seen[k]:
            b2[k] = 1
    st['out'] = fv - sum(1 for k in range(N) if seen[k] and not b2[k])
    st['mode'] = 'cắt'
    return b2, st, seen


# ---------------- art: nền và vật thể ----------------

def cmd_art(a):
    C = Catalog()
    ids = C.select(a.keys)
    todo = [i for i in ids if a.force or not os.path.exists(os.path.join(OUT, 'jxm-%d.json' % i))]
    print('vẽ %d map (%d tiến trình)' % (len(todo), a.jobs), flush=True)
    if a.jobs <= 1:
        for i in todo:
            print(art_one(i, a.tile, a.quality), flush=True)
    else:
        import multiprocessing as mp
        with mp.get_context('fork').Pool(a.jobs, maxtasksperchild=1) as pool:
            for r in pool.imap_unordered(_art_job, [(i, a.tile, a.quality) for i in todo]):
                print(r, flush=True)


def _art_job(t):
    try:
        return art_one(*t)
    except Exception as e:
        import traceback
        return 'LỖI %s: %s\n%s' % (t[0], e, traceback.format_exc())


class SprCache:
    def __init__(self, P):
        self.P = P
        self.spr = {}
        self.img = collections.OrderedDict()
        self.missing = set()
        self.px = 0

    def frame(self, path, i):
        from PIL import Image
        k = (path, i)
        if k in self.img:
            self.img.move_to_end(k)
            return self.img[k]
        if path not in self.spr:
            s = None
            d = self.P.read(path)
            if d is None:
                self.missing.add(path)
            else:
                try:
                    from spr import Spr
                    s = Spr(d)
                except Exception:
                    s = None
            self.spr[path] = s
        s = self.spr[path]
        v = None
        if s is not None and i < s.frames:
            try:
                w, h, ox, oy, px = s.frame(i)
                if w and h:
                    v = Image.frombytes('RGBA', (w, h), px)
            except Exception:
                v = None
        self.img[k] = v
        self.px += v.size[0] * v.size[1] if v is not None else 0
        # giữ bộ nhớ mỗi tiến trình dưới khoảng 200 MB ảnh đã giải
        while self.px > 50_000_000 and len(self.img) > 1:
            _, o = self.img.popitem(last=False)
            if o is not None:
                self.px -= o.size[0] * o.size[1]
        return v


BLOCK = 8          # cạnh khối region của một gói nền
SPR_PACK = 2 << 20  # trần mỗi gói sprite (byte)
SPR_REC = 6         # sprite trong chỉ mục: rộng, cao, gói, mục, lệch x, lệch y (so với góc khung gốc)


class PackWriter:
    """Gói nhị phân đơn giản: 'JXP1', u32 số mục, (u32 vị trí, u32 độ dài) × số mục, rồi dữ liệu"""

    def __init__(self):
        self.items = []

    def add(self, b):
        self.items.append(b)
        return len(self.items) - 1

    def size(self):
        return sum(len(b) for b in self.items)

    def write(self, f):
        n = len(self.items)
        head = 8 + 8 * n
        tab = bytearray()
        off = head
        for b in self.items:
            tab += struct.pack('<II', off, len(b))
            off += len(b)
        with open(f + '.tmp', 'wb') as fh:
            fh.write(b'JXP1' + struct.pack('<I', n) + tab)
            for b in self.items:
                fh.write(b)
        os.replace(f + '.tmp', f)


def art_one(mid, tile, quality):
    from PIL import Image
    Image.MAX_IMAGE_PIXELS = None
    C = Catalog()
    e = C.maps[mid]
    path = e['path']
    rect = C.wor(path)
    regs = C.regions(path, rect)
    x0, y0, x1, y1 = rect
    nx, ny = x1 - x0 + 1, y1 - y0 + 1
    pw, ph = nx * 512, ny * 512
    geo = Geo(pw, ph)
    P = C.P
    cache = SprCache(P)
    # mọi thứ vẽ lên nền (ô nền, vật dán, vật thể nhóm 0) gom theo region bị phủ
    buckets = collections.defaultdict(list)
    bios = []
    n = 0

    def put(key, px, py, w, h, img, fr):
        for ry in range(max(0, py // 512), min(ny - 1, (py + max(h, 1) - 1) // 512) + 1):
            for rx in range(max(0, px // 512), min(nx - 1, (px + max(w, 1) - 1) // 512) + 1):
                buckets[(rx, ry)].append((key, px, py, img, fr))

    def spx(x, y, z=0):
        sx, sy = R.to_screen(x, y, z)
        return int(round(sx - x0 * 512)), int(round(sy - y0 * 512))

    for rx, ry, fpath in regs:
        with open(fpath, 'rb') as fh:
            r = R.parse(fh.read())
        bx, by = (rx - x0) * 512, (ry - y0) * 512
        for t in r['tiles']:
            put((0, 0, 0, n), bx + t['h'] * 32, by + t['v'] * 32, 64, 64, t['img'], t['frame'])
            n += 1
        for c in r['covers']:
            px, py = spx(c['x'], c['y'])
            put((1, c['layer'], c['order'], n), px, py, c['w'], c['h'], c['img'], c['frame'])
            n += 1
        for b in r['bios']:
            px, py = spx(*b['p'][0])
            if b['cat'] == 0:
                put((2, 0, 0, n), px, py, b['w'], b['h'], b['img'], b['frame'])
                n += 1
                continue
            s1, s2 = b['sort1'], b['sort2']
            if tuple(s2) != (0, 0, 0):
                sxw, syw = (s1[0] + s2[0]) / 2.0, (s1[1] + s2[1]) / 2.0
            else:
                sxw, syw = s1[0], s1[1]
            top = 1 if tuple(s1) == (0, 0, 0) else 0
            q = geo.sim(sxw - x0 * 512, (syw - y0 * 1024) / 2.0)
            bios.append((b['img'], b['frame'], px, py, round(q[0], 2), round(q[1], 2), top))
    have = {(rx - x0, ry - y0) for rx, ry, _ in regs}
    # tranh toàn map (bảng Bản đồ, minimap): mỗi vùng ov_side px, cạnh dài nhất không quá 2048
    ov_k = min(64 / 512.0, 2048.0 / max(pw, ph))
    ov_side = max(4, int(round(512 * ov_k)))
    ov_tiles = {}
    # ----- nền: mỗi region một JPG, gói theo khối BLOCK × BLOCK region -----
    packs = {}          # (bx, by) -> PackWriter
    tiles = []          # [rx, ry, gói, mục]
    names = []
    for (rx, ry) in sorted(have, key=lambda t: (t[1] // BLOCK, t[0] // BLOCK, t[1], t[0])):
        canvas = Image.new('RGBA', (512, 512), (0, 0, 0, 255))
        X, Y = rx * 512, ry * 512
        for key, px, py, img, fr in sorted(buckets.get((rx, ry), []), key=lambda t: t[0]):
            im = cache.frame(img, fr)
            if im is None:
                continue
            x, y = px - X, py - Y
            w, h = im.size
            l, t_, rr, b = max(0, -x), max(0, -y), min(w, 512 - x), min(h, 512 - y)
            if l >= rr or t_ >= b:
                continue
            if (l, t_, rr, b) != (0, 0, w, h):
                im = im.crop((l, t_, rr, b))
            canvas.alpha_composite(im, (x + l, y + t_))
        g = canvas.convert('RGB')
        ov_tiles[(rx, ry)] = g.resize((ov_side, ov_side), Image.BOX)
        if tile != 512:
            g = g.resize((tile, tile), Image.LANCZOS)
        bio = io.BytesIO()
        g.save(bio, 'JPEG', quality=quality, optimize=True)
        k = (rx // BLOCK, ry // BLOCK)
        if k not in packs:
            packs[k] = PackWriter()
            names.append('jxm-%d-t%d_%d.bin' % (mid, k[0], k[1]))
        pi = names.index('jxm-%d-t%d_%d.bin' % (mid, k[0], k[1]))
        tiles += [rx, ry, pi, packs[k].add(bio.getvalue())]
    for k, pwr in packs.items():
        pwr.write(os.path.join(OUT, 'jxm-%d-t%d_%d.bin' % (mid, k[0], k[1])))
    # ----- vật thể: sprite theo thứ tự khối của lần dùng đầu, gói tới khoảng SPR_PACK -----
    bios.sort(key=lambda b: ((b[3] // 512) // BLOCK, (b[2] // 512) // BLOCK, b[3], b[2]))
    sid = {}
    sprites = []        # SPR_REC số mỗi sprite
    objs = []           # [sprite, px, py, sx*100, sy*100, top]
    cur = None
    spr_names = []
    for img, fr, px, py, sx, sy, top in bios:
        k = (img, fr)
        if k not in sid:
            im = cache.frame(img, fr)
            if im is None:
                sid[k] = -1
            else:
                bb = im.getbbox()
                if not bb:
                    sid[k] = -1
                else:
                    # cắt viền trong suốt (giữ lệch để đặt đúng chỗ), giảm về bảng 256 màu có alpha: nhỏ khoảng 4 lần, mắt khó thấy khác
                    im = im.crop(bb)
                    bio = io.BytesIO()
                    im.quantize(256, method=Image.FASTOCTREE).save(bio, 'PNG', optimize=True)
                    if cur is None or cur.size() > SPR_PACK:
                        if cur is not None:
                            cur.write(os.path.join(OUT, spr_names[-1]))
                        cur = PackWriter()
                        spr_names.append('jxm-%d-s%d.bin' % (mid, len(spr_names)))
                    sid[k] = len(sprites) // SPR_REC
                    sprites += [im.size[0], im.size[1], len(spr_names) - 1, cur.add(bio.getvalue()), bb[0], bb[1]]
        s = sid[k]
        if s < 0:
            continue
        objs += [s, px, py, int(round(sx * 100)), int(round(sy * 100)), top]
    if cur is not None:
        cur.write(os.path.join(OUT, spr_names[-1]))
    # tranh toàn map: nền thu nhỏ, rồi vật thể theo thứ tự độ sâu (vật vẽ trên cùng sau cùng)
    ov = Image.new('RGB', (nx * ov_side, ny * ov_side), (0, 0, 0))
    for (rx, ry), im in ov_tiles.items():
        ov.paste(im, (rx * ov_side, ry * ov_side))
    ova = ov.convert('RGBA')
    small = {}
    for img, fr, px, py, sx, sy, top in sorted(bios, key=lambda b: (b[6], b[4] + b[5])):
        k = (img, fr)
        if k not in small:
            im = cache.frame(img, fr)
            if im is None:
                small[k] = None
            else:
                w, h = max(1, int(round(im.size[0] * ov_side / 512.0))), max(1, int(round(im.size[1] * ov_side / 512.0)))
                small[k] = im.resize((w, h), Image.BOX)
        im = small[k]
        if im is None:
            continue
        x, y = int(round(px * ov_side / 512.0)), int(round(py * ov_side / 512.0))
        W2, H2 = ova.size
        l, t_, rr, b = max(0, -x), max(0, -y), min(im.size[0], W2 - x), min(im.size[1], H2 - y)
        if l < rr and t_ < b:
            ova.alpha_composite(im.crop((l, t_, rr, b)) if (l, t_, rr, b) != (0, 0) + im.size else im, (x + l, y + t_))
    ov_name = 'jxm-%d-o.jpg' % mid
    ova.convert('RGB').save(os.path.join(OUT, ov_name), 'JPEG', quality=82, optimize=True)
    idx = {'id': mid, 'ppu': PPU, 'offY': geo.offy, 'tile': tile, 'region': 512, 'nx': nx, 'ny': ny,
           'tilePacks': names, 'tiles': tiles, 'sprPacks': spr_names, 'sprites': sprites, 'objs': objs,
           'overview': ov_name, 'ovSide': ov_side}
    jdump(idx, os.path.join(OUT, 'jxm-%d.json' % mid))
    tb = sum(os.path.getsize(os.path.join(OUT, f)) for f in names)
    sb = sum(os.path.getsize(os.path.join(OUT, f)) for f in spr_names)
    return '%d %s: %d nền (%.1f MiB, %d gói), %d sprite (%.1f MiB, %d gói), %d vật thể, thiếu %d tệp sprite' % (
        mid, e.get('name', ''), len(tiles) // 4, tb / 1048576.0, len(names), len(sprites) // SPR_REC, sb / 1048576.0, len(spr_names),
        len(objs) // 6, len(cache.missing))


def main():
    ap = argparse.ArgumentParser()
    sp = ap.add_subparsers(dest='cmd', required=True)
    g = sp.add_parser('geo')
    g.add_argument('keys', nargs='+')
    g.add_argument('--force', action='store_true')
    g.set_defaults(fn=cmd_geo)
    r = sp.add_parser('art')
    r.add_argument('keys', nargs='+')
    r.add_argument('-j', '--jobs', type=int, default=1)
    r.add_argument('--tile', type=int, default=320)
    r.add_argument('--quality', type=int, default=75)
    r.add_argument('--force', action='store_true')
    r.set_defaults(fn=cmd_art)
    ln = sp.add_parser('link')
    ln.add_argument('--batch', type=int, default=1)
    ln.set_defaults(fn=lambda a: __import__('jx2link').cmd_link(a))
    a = ap.parse_args()
    a.fn(a)


if __name__ == '__main__':
    main()
