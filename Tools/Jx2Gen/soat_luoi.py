#!/usr/bin/env python3
# Soát lưới đi được của map JX2 so với tranh nền (docs/thiet-ke/luoi-map-jx2.md).
#   python3 -I Tools/Jx2Gen/soat_luoi.py [all|nhóm|id…] [--out THƯ_MỤC] [--anh 40] [--nguon cs|geo] [--tag truoc]
# Nguồn lưới: cs (mặc định) là lưới game đang dùng (Assets/Game/Core/Data/Jx2Grids.cs, điểm vào, cổng, bãi, boss trong Jx2Maps.cs);
# geo là Jx2Data/work/geo/<id>.json (chưa qua link, chỉ có lưới, điểm vào, NPC theo bảng server).
# Đo mỗi map:
#   trong  ô game đi được (theo 5 điểm lấy mẫu như walk_grid, từ 3 điểm) rơi vào ô JX2 không có tranh nền (art_void: nền ghép đen tuyền,
#          vùng ngoài ảnh) — tính trên số ô đi được
#   toi    ô đi được mà tranh toàn map (jxm-<id>-o.jpg, đã vẽ cả vật thể) tại tâm ô gần như đen
#   lech   dò độ lệch: tỉ lệ điểm gốc của vật thể (đường sắp xếp sort1→sort2 của cây, nhà, tường) rơi vào ô chặn JX2 thô, thử dịch
#          (dx, dy) điểm ảnh; báo độ dịch tốt nhất, điểm số ở (0, 0) và ở độ dịch tốt nhất (cùng tỉ lệ cho lưới game)
#   ngoai  điểm (điểm vào, cổng, bãi, boss, NPC) nằm trên ô chặn hay ô không có tranh
#   cauhinh N, OffY của Jx2Maps.cs khác chỉ mục tranh (jxm-<id>.json) hay geo
# Ra: <out>/xep-hang[-tag].tsv (xếp theo mức lệch), <out>/soat[-tag].json, ảnh chồng thu nhỏ <out>/anh[-tag]/<id>.jpg cho --anh map lệch nhất
# (cùng mọi id ghi rõ trên dòng lệnh). Ảnh: ô chặn làm tối, ô đi được để sáng, ô đi được không có tranh tô đỏ, bãi quái hồng, NPC vàng,
# điểm vào trắng, cổng xanh lơ, boss cam.
import sys, os, re, json, math, argparse, collections

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W                       # noqa: E402
import region as R                         # noqa: E402

ROOT = W.ROOT
CORE = os.path.join(ROOT, 'Assets', 'Game', 'Core', 'Data')
OUT_DEF = os.path.expanduser('~/personal/lackiem-scratch-backup/map-grid')
SAMPLES = ((.5, .5), (.25, .25), (.75, .25), (.25, .75), (.75, .75))


# ---------------- đọc dữ liệu game ----------------

def read_cs():
    """Jx2Maps.cs, Jx2Grids.cs -> {id số: dict(n, offy, grid, entry, portals, camps, boss, npcs)}"""
    with open(os.path.join(CORE, 'Jx2Grids.cs'), encoding='utf8') as f:
        grids = dict(re.findall(r'\["jx(\d+)"\] = "([A-Za-z0-9+/=]*)"', f.read()))
    with open(os.path.join(CORE, 'Jx2Maps.cs'), encoding='utf8') as f:
        src = f.read()
    out = {}
    heads = list(re.finditer(r'\["jx(\d+)"\] = new Jx2Map \{', src))
    for hi, m in enumerate(heads):
        end = heads[hi + 1].start() if hi + 1 < len(heads) else src.find('\n        };', m.end())
        mid, body = int(m.group(1)), src[m.end():end]
        def f1(k, d=None):
            q = re.search(r'\b%s = (-?[0-9.]+|double\.NaN)' % k, body)
            return d if not q or q.group(1) == 'double.NaN' else float(q.group(1))
        n = int(f1('N'))
        e = {'n': n, 'offy': f1('OffY'), 'entry': (f1('EntryX'), f1('EntryY')),
             'portals': [(float(a), float(b)) for a, b in re.findall(r'new Jx2Portal \{ X = ([0-9.]+), Y = ([0-9.]+)', body)],
             'camps': [], 'boss': None, 'npcs': []}
        q = re.search(r'CampXY = new double\[\] \{([^}]*)\}', body)
        if q and q.group(1).strip():
            v = [float(x) for x in q.group(1).split(',')]
            e['camps'] = list(zip(v[0::2], v[1::2]))
        bx, by = f1('BossX'), f1('BossY')
        if bx is not None and by is not None:
            e['boss'] = (bx, by)
        e['grid'] = rle_dec(grids.get(str(mid), ''), n)
        out[mid] = e
    for m in re.finditer(r'new NpcDef \{ Id = "[^"]*", Name = "([^"]*)",[^\n]*?Map = "jx(\d+)", X = ([0-9.]+), Y = ([0-9.]+)', src):
        mid = int(m.group(2))
        if mid in out:
            out[mid]['npcs'].append((float(m.group(3)), float(m.group(4)), m.group(1)))
    return out


def rle_dec(s, n):
    import base64
    b = base64.b64decode(s) if s else b''
    r = bytearray(b'\x01') * (n * n)
    p = k = 0
    v = 1
    while p < len(b):
        run = sh = 0
        while True:
            c = b[p]; p += 1
            run |= (c & 0x7f) << sh; sh += 7
            if not (c & 0x80) or p >= len(b):
                break
        for _ in range(run):
            if k >= n * n:
                break
            r[k] = v; k += 1
        v ^= 1
    return r


# ---------------- đo ----------------

def raw_obstacle(C, mid):
    """Ô chặn JX2 thô (1 = chặn, region không có tệp cũng chặn), rect, danh sách điểm gốc vật thể (px, py) theo điểm ảnh map"""
    e = C.maps[mid]
    rect = C.wor(e['path'])
    regs = C.regions(e['path'], rect)
    x0, y0, x1, y1 = rect
    nx, ny = x1 - x0 + 1, y1 - y0 + 1
    Wc, Hc = nx * 16, ny * 32
    blk = bytearray(b'\x01') * (Wc * Hc)
    base = []
    for rx, ry, f in regs:
        with open(f, 'rb') as fh:
            r = R.parse(fh.read())
        gx, gy = (rx - x0) * 16, (ry - y0) * 32
        ob = r['obstacle']
        for cx in range(16):
            for cy in range(32):
                blk[(gy + cy) * Wc + gx + cx] = 1 if (ob and (ob[cx * 32 + cy] & 0xff)) else 0
        for b in r['bios']:
            if b['cat'] == 0:
                continue
            s1, s2 = b['sort1'], b['sort2']
            if tuple(s1) == (0, 0, 0):
                continue
            pts = [s1] if tuple(s2) == (0, 0, 0) else [[s1[0] + (s2[0] - s1[0]) * t / 4.0, s1[1] + (s2[1] - s1[1]) * t / 4.0] for t in range(5)]
            for p in pts:
                base.append((p[0] - x0 * 512, (p[1] - y0 * 1024) / 2.0))
    return rect, nx, ny, blk, base


def shift_search(blk, Wc, Hc, base):
    """Điểm số (tỉ lệ điểm gốc vật thể trên ô chặn JX2) theo độ dịch; trả (điểm ở 0, (dx, dy) tốt nhất, điểm tốt nhất)"""
    if len(base) < 30:
        return None, (0, 0), None
    step = max(1, len(base) // 4000)
    pts = base[::step]

    def score(dx, dy):
        c = 0
        for px, py in pts:
            cx, cy = int((px + dx) // 32), int((py + dy) // 16)
            if 0 <= cx < Wc and 0 <= cy < Hc and blk[cy * Wc + cx]:
                c += 1
        return c / len(pts)
    s0 = score(0, 0)
    best, bs = (0, 0), s0
    for dx in range(-256, 257, 32):
        for dy in range(-128, 129, 16):
            s = score(dx, dy)
            if s > bs + 1e-9:
                best, bs = (dx, dy), s
    # tinh chỉnh quanh chỗ tốt nhất
    bx, by = best
    for dx in range(bx - 32, bx + 33, 8):
        for dy in range(by - 16, by + 17, 4):
            s = score(dx, dy)
            if s > bs + 1e-9:
                best, bs = (dx, dy), s
    return s0, best, bs


def measure(C, mid, src, ov_cache=None):
    """Đo một map; src: dict(n, offy, grid, entry, portals, camps, boss, npcs)"""
    rect, nx, ny, blk, base = raw_obstacle(C, mid)
    Wc, Hc = nx * 16, ny * 32
    pw, ph = nx * 512, ny * 512
    geo = W.Geo(pw, ph)
    n, g = src['n'], src['grid']
    void = W.art_void(mid, nx, ny)
    r = {'id': mid, 'name': C.maps[mid].get('name', ''), 'group': C.maps[mid]['path'].split('\\')[0], 'n': n}
    # cấu hình: N, OffY của game so với hình học của rect
    r['cauhinh'] = '' if (n == geo.n and abs((src['offy'] or 0) - geo.offy) < 1e-6) else 'N %s/%s OffY %s/%s' % (n, geo.n, src['offy'], geo.offy)
    ix_f = os.path.join(W.OUT, 'jxm-%d.json' % mid)
    if os.path.exists(ix_f):
        ix = W.jload(ix_f)
        if abs(ix['offY'] - geo.offy) > 1e-6 or ix['nx'] != nx or ix['ny'] != ny:
            r['cauhinh'] += ' tranh offY %s nx %s ny %s' % (ix['offY'], ix['nx'], ix['ny'])
    else:
        ix = None
        r['cauhinh'] += ' thiếu tranh'

    def cell_void(i, j):
        """Số điểm mẫu (trong 5) của ô game (i, j) rơi vào ô JX2 không có tranh hay ngoài map"""
        c = 0
        for a, b in SAMPLES:
            px, py = geo.px(i + a, j + b)
            if px < 0 or py < 0:
                c += 1; continue
            cx, cy = int(px // 32), int(py // 16)
            if cx >= Wc or cy >= Hc or (void is not None and void[cy * Wc + cx]):
                c += 1
        return c
    free = 0
    vcells = []
    for j in range(n):
        row = j * n
        for i in range(n):
            if g[row + i]:
                continue
            free += 1
            if void is not None and cell_void(i, j) >= 3:
                vcells.append((i, j))
    r['free'] = free
    r['trong'] = len(vcells)
    r['trong_pct'] = round(100.0 * len(vcells) / max(1, free), 2)
    # tối trên tranh toàn map
    toi = 0
    if ix is not None:
        im = ov_cache if ov_cache is not None else load_ov(ix)
        k = ix['ovSide'] / 512.0
        px_ = im.load()
        Wi, Hi = im.size
        for j in range(n):
            for i in range(n):
                if g[j * n + i]:
                    continue
                px, py = geo.px(i + .5, j + .5)
                x, y = int(px * k), int(py * k)
                if 0 <= x < Wi and 0 <= y < Hi:
                    p = px_[x, y]
                    if max(p) <= 14:
                        toi += 1
                else:
                    toi += 1
    r['toi_pct'] = round(100.0 * toi / max(1, free), 2)
    # độ lệch vật thể so với ô chặn thô
    s0, best, bs = shift_search(blk, Wc, Hc, base)
    r['lech'] = {'s0': None if s0 is None else round(s0, 3), 'best': best, 'sb': None if bs is None else round(bs, 3), 'npts': len(base)}
    # điểm trên ô chặn, ô không có tranh
    bad = []
    pts = [('vao', src['entry'])] + [('cong', p) for p in src['portals']] + [('bai', p) for p in src['camps']]
    if src.get('boss'):
        pts.append(('boss', src['boss']))
    pts += [('npc', (x, y)) for x, y, _ in src['npcs']]
    for kind, p in pts:
        if p is None or p[0] is None:
            continue
        i, j = int(p[0]), int(p[1])
        if not (0 <= i < n and 0 <= j < n) or g[j * n + i]:
            bad.append((kind, round(p[0], 1), round(p[1], 1), 'chặn'))
        elif void is not None and cell_void(i, j) >= 3:
            bad.append((kind, round(p[0], 1), round(p[1], 1), 'không tranh'))
    r['ngoai'] = bad
    r['npts'] = len(pts)
    # mức lệch để xếp hạng
    gain = 0 if s0 is None or best == (0, 0) else (bs - s0)
    r['diem'] = round(r['trong_pct'] + 0.5 * r['toi_pct'] + 100 * gain + 5 * len(bad) / max(1, len(pts)) * 10 + (50 if r['cauhinh'].strip() else 0), 2)
    r['_vcells'] = vcells
    return r


def load_ov(ix):
    from PIL import Image
    return Image.open(os.path.join(W.OUT, ix['overview'])).convert('RGB')


def draw(C, mid, src, r, out):
    from PIL import Image, ImageDraw
    ix = W.jload(os.path.join(W.OUT, 'jxm-%d.json' % mid))
    rect = C.wor(C.maps[mid]['path'])
    nx, ny = rect[2] - rect[0] + 1, rect[3] - rect[1] + 1
    geo = W.Geo(nx * 512, ny * 512)
    ov = load_ov(ix).convert('RGBA')
    k = ix['ovSide'] / 512.0
    # phóng ảnh nhỏ lên cho dễ nhìn (cạnh dài tới khoảng 1600)
    z = max(1.0, min(3.0, 1600.0 / max(ov.size)))
    if z > 1.01:
        ov = ov.resize((int(ov.size[0] * z), int(ov.size[1] * z)), Image.BILINEAR)
    k *= z
    lay = Image.new('RGBA', ov.size, (0, 0, 0, 0))
    dr = ImageDraw.Draw(lay)
    n, g = src['n'], src['grid']
    vs = set(r['_vcells'])
    # ô chặn làm tối (cả phần ảnh ngoài lưới), ô đi được để sáng, ô đi được không có tranh tô đỏ
    dr.rectangle((0, 0, ov.size[0], ov.size[1]), fill=(0, 0, 0, 150))
    for j in range(n):
        for i in range(n):
            if g[j * n + i]:
                continue
            px, py = geo.px(i + .5, j + .5)
            x, y = px * k, py * k
            poly = [(x, y - 24 * k), (x + 48 * k, y), (x, y + 24 * k), (x - 48 * k, y)]
            dr.polygon(poly, fill=(255, 40, 40, 170) if (i, j) in vs else (0, 0, 0, 0))

    def dot(p, col, rad):
        px, py = geo.px(p[0], p[1])
        x, y = px * k, py * k
        dr.ellipse((x - rad, y - rad, x + rad, y + rad), fill=col, outline=(0, 0, 0, 255))
    for p in src['camps']:
        dot(p, (255, 60, 220, 255), 5)
    for x, y, _ in src['npcs']:
        dot((x, y), (255, 230, 0, 255), 3)
    for p in src['portals']:
        dot(p, (0, 230, 255, 255), 6)
    if src.get('boss'):
        dot(src['boss'], (255, 140, 0, 255), 7)
    if src['entry'] and src['entry'][0] is not None:
        dot(src['entry'], (255, 255, 255, 255), 6)
    ov.alpha_composite(lay)
    dr2 = ImageDraw.Draw(ov)
    txt = '%d %s  trống %.1f%%  tối %.1f%%  điểm lệch %d/%d  vật lệch %s' % (
        mid, r['name'], r['trong_pct'], r['toi_pct'], len(r['ngoai']), r['npts'], r['lech']['best'])
    dr2.rectangle((0, 0, ov.size[0], 22), fill=(0, 0, 0, 200))
    try:
        from PIL import ImageFont
        fnt = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 15)
    except Exception:
        fnt = None
    dr2.text((6, 3), txt, fill=(255, 255, 255, 255), font=fnt)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    ov.convert('RGB').save(out, quality=82)


GEO_DIR = os.path.join(W.WORK, 'geo')


def geo_src(mid):
    d = W.jload(os.path.join(GEO_DIR, '%d.json' % mid))
    return {'n': d['n'], 'offy': d['offy'], 'grid': W.unpack_bits(d['bits'], d['n']), 'entry': tuple(d['enter']) if d.get('enter') else None,
            'portals': [], 'camps': [], 'boss': None, 'npcs': [(q['at'][0], q['at'][1], q['vi']) for q in d.get('npcs', [])]}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('keys', nargs='*', default=['all'])
    ap.add_argument('--out', default=OUT_DEF)
    ap.add_argument('--anh', type=int, default=40, help='số ảnh chồng cho các map lệch nhất')
    ap.add_argument('--nguon', choices=('cs', 'geo'), default='cs')
    ap.add_argument('--tag', default='')
    ap.add_argument('--geo-dir', default=None, help='thư mục geo khác (với --nguon geo)')
    a = ap.parse_args()
    global GEO_DIR
    if a.geo_dir:
        GEO_DIR = a.geo_dir
    C = W.Catalog()
    cs = read_cs() if a.nguon == 'cs' else None
    want = set(C.select(a.keys or ['all']))
    explicit = {int(k) for k in a.keys if k.isdigit()}
    ids = sorted(want & set(cs)) if cs is not None else sorted(i for i in want if os.path.exists(os.path.join(GEO_DIR, '%d.json' % i)))
    tag = ('-' + a.tag) if a.tag else ''
    res = []
    for mid in ids:
        src = cs[mid] if cs is not None else geo_src(mid)
        try:
            r = measure(C, mid, src)
        except Exception as e:           # map thiếu dữ liệu: ghi lại, đi tiếp
            print('  LỖI', mid, e, flush=True)
            continue
        res.append((r, src))
        print('%5d %-28s trống %6.2f%% tối %6.2f%% lệch %s→%s %s điểm %d/%d %s' % (
            mid, r['name'][:28], r['trong_pct'], r['toi_pct'], r['lech']['s0'], r['lech']['sb'], r['lech']['best'], len(r['ngoai']), r['npts'],
            r['cauhinh']), flush=True)
    res.sort(key=lambda t: -t[0]['diem'])
    os.makedirs(a.out, exist_ok=True)
    with open(os.path.join(a.out, 'xep-hang%s.tsv' % tag), 'w', encoding='utf8') as f:
        f.write('hạng\tid\ttên\tvùng\tđiểm\tô đi được\tô không tranh\t% không tranh\t% tối\tvật@0\tvật tốt nhất\tdịch\tđiểm lệch/điểm\tcấu hình\tđiểm lệch (mẫu)\n')
        for k, (r, _) in enumerate(res, 1):
            f.write('%d\t%d\t%s\t%s\t%.2f\t%d\t%d\t%.2f\t%.2f\t%s\t%s\t%s\t%d/%d\t%s\t%s\n' % (
                k, r['id'], r['name'], r['group'], r['diem'], r['free'], r['trong'], r['trong_pct'], r['toi_pct'], r['lech']['s0'], r['lech']['sb'],
                '%d,%d' % tuple(r['lech']['best']), len(r['ngoai']), r['npts'], r['cauhinh'].strip(),
                '; '.join('%s %s,%s %s' % b for b in r['ngoai'][:6])))
    W.jdump([{k: v for k, v in r.items() if not k.startswith('_')} for r, _ in res], os.path.join(a.out, 'soat%s.json' % tag))
    pick = [t for t in res[:a.anh]] + [t for t in res[a.anh:] if t[0]['id'] in explicit]
    for r, src in pick:
        try:
            draw(C, r['id'], src, r, os.path.join(a.out, 'anh%s' % tag, '%d.jpg' % r['id']))
        except Exception as e:
            print('  LỖI vẽ', r['id'], e, flush=True)
    tot_free = sum(r['free'] for r, _ in res)
    tot_void = sum(r['trong'] for r, _ in res)
    print('%d map: %d ô đi được, %d ô không tranh (%.2f%%), %d map có trên 1%% ô không tranh, %d điểm lệch' % (
        len(res), tot_free, tot_void, 100.0 * tot_void / max(1, tot_free), sum(1 for r, _ in res if r['trong_pct'] > 1),
        sum(len(r['ngoai']) for r, _ in res)))


if __name__ == '__main__':
    main()
