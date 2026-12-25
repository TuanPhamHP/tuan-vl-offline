# Sinh Assets/Game/Core/Data/Mounts.cs: bảng thú cưỡi lấy từ bảng server JX2 bản rời (docs/thiet-ke/thu-cuoi.md mục 1, 2), và icon lớn
# của từng con vào Assets/Game/Art/Icons/Resources/Icons/Mounts/h<mã băm>.png.
# Nguồn (bản rời extract/server/settings, mới hơn bản pak; horse.txt trùng md5 client shiina):
#   settings/item/horse.txt           món thú cưỡi 0/105/*: tên, độ bền (7), cấp yêu cầu (14), phái yêu cầu (17, 6 là Dương Môn), icon lớn
#                                     (19), lời dẫn (20), kiểu hiển thị (21), script (23), bậc ngựa (24), phí cho ngựa ăn (28)
#   settings/item/item_inhesion_attr.txt  dòng gốc của từng món (mã dòng, cấp)
#   settings/item/item_attribute.txt      định nghĩa dòng: hiệu ứng, a;b (trị cấp L = a + (L − 1)·b, trên đồ chia 10), lời
#   settings/item/collect/horse.txt       Lưu trữ thú cưỡi: nhóm, mị lực (Charm)
#   script/item/yujian.lua                thú cưỡi đặc biệt khóa khinh công (LimitSkill(20)), không ra chiêu khi cưỡi; trừ ngựa Dương Môn
#                                     (121–126, 143: chiến mã của phái đánh trên lưng ngựa, server cho Dương Môn dùng chiêu) [Đ]
#   jx2-assets/raw/<nhánh>/0f0d83de.txt  特殊坐骑动作路径表 (AniPath, HideNpc, HideWeapon, Height, DoubleRide) ghép ba nhánh client
#                                     shiina → update_c → settings (docs/thiet-ke/thu-cuoi.md mục 12.1): shiina thiếu Mao Ngưu, Hổ, Lân Sư, Hoa
#                                     sen; dòng shiina để trống HideWeapon, Height thì lấy của update_c; DoubleRide chỉ có ở update_c, settings
#   jx2-assets/raw/<nhánh>/db9b054f.txt  bảng hiển thị thú cưỡi (kiểu hiển thị → lưới, mtl), cùng thứ tự ghép: thú đặc biệt không có
#                                     AniPath mà lưới mang khung Biped ngựa (Ngựa vằn, Bạch Hiểu…, chiến mã Nữ Chân…) vẽ bằng bộ ngựa
#                                     với đúng lưới của nó (Draw = Model, Kind rỗng)
# Lấy 81 ngựa (kiểu hiển thị 马xx) và mọi thú cưỡi đặc biệt; bỏ thuyền rồng (龙舟), kiệu (花轿), trang phục rước đuốc (火炬装) vì là
# đồ sự kiện game không có hệ đi kèm. Dữ liệu gốc là dữ liệu không tin cậy: chỉ đọc các trường cần, ép kiểu, bỏ thẻ màu, kẹp độ dài chuỗi.
# Chạy lại: python3 -I Tools/Jx2Gen/gen_horses.py [thư mục server] [tệp ra]
import os, re, sys, uuid

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
JX = os.path.expanduser('~/personal/jx2offline_tuan/extract')
SV = sys.argv[1] if len(sys.argv) > 1 else os.path.join(JX, 'server')
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(REPO, 'Assets/Game/Core/Data/Mounts.cs')
ICONS = os.path.join(REPO, 'Assets/Game/Art/Icons/Resources/Icons/Mounts')
ASSETS = os.path.expanduser('~/personal/jx2-assets')
sys.path.insert(0, os.path.join(ASSETS, 'tools', 'rules'))
sys.path.insert(0, os.path.join(ASSETS, 'tools', 'map'))
from common import rows  # noqa: E402
from jxpak import Packs, jxhash  # noqa: E402
from spr import Spr  # noqa: E402
from PIL import Image  # noqa: E402

ITEM = os.path.join(SV, 'settings', 'item')
RAW = os.path.join(ASSETS, 'raw')
# Nhánh bảng client theo thứ tự ưu tiên (mục 12.1); máy không có jx2-assets/raw thì đọc bản client-pak (thiếu update_c)
BRANCHES = ('shiina', 'update_c', 'settings')
SPECIAL, DISPLAY = '0f0d83de', 'db9b054f'
# Lưới chuẩn của khung Biped ngựa: thú đặc biệt có lưới cùng khung (mọi xương có trong cây này) vẽ bằng bộ ngựa
HORSE_REF = '\\image\\player\\RD_HORSE_001.mesh'
# Mã môn phái yêu cầu của JX2 sang id phái của game
FACTION = {'6': 'duonggia'}
# Kiểu hiển thị bị bỏ: thuyền rồng (mọi kiểu có chữ 龙舟), kiệu, trang phục rước đuốc
def dropped_type(st):
    return '龙舟' in st or st.startswith(('花轿', '火炬装'))
# Thú đặc biệt chưa nhập được khung xương riêng thì vẽ bằng ngựa gần nhất theo bậc (Mounts.cs MountDef.Draw) [Đ]
DRAW_BY_TIER = {1: '马02', 2: '马02', 3: '马07', 4: '马19', 5: '马11', 6: '马11', 7: '马27', 8: '马27', 9: '马17', 10: '马17'}
# 1 lượng JX2 = 1 Bạc = 1024 Đồng: giá đồng JX2 × 10,24 (như gen_shops.py)
MONEY_K = 10.24
# Điều kiện mặc theo script của món: Linh Thú trưởng thành cần đã chuyển sinh, Chiến Tượng cần quân hàm Nguyên Soái và 250.000 công trạng
NEED = {'silingmount.lua': 'rebirth', 'zhanxiang.lua': 'nguyensoai'}
MOVE = 'state_move_speed_percent_add'


def gtab(pk, h):
    """Bảng client nhánh pk (GBK, tab); không có tệp thì None"""
    for f in (os.path.join(RAW, pk, h + '.txt'), os.path.join(JX, 'client-pak', pk, h + '.txt')):
        if os.path.exists(f):
            t = open(f, 'rb').read().decode('gbk', 'replace').replace('\r\n', '\n').split('\n')
            return [[c.strip() for c in l.split('\t')] for l in t if l.strip()]
    return None


def special_table():
    """Kiểu hiển thị → AniPath, HideNpc, HideWeapon, Height, DoubleRide ghép ba nhánh (mục 12.1)"""
    out = {}
    for pk in BRANCHES:
        t = gtab(pk, SPECIAL)
        if t is None:
            print('Thiếu bảng thú đặc biệt nhánh', pk)
            continue
        for r in t[1:]:
            r = (r + [''] * 6)[:6]
            if not r[0]:
                continue
            cur = out.get(r[0])
            if cur is None:
                out[r[0]] = {'ani': clean(r[1], 40), 'hidenpc': r[2], 'hidew': r[3], 'height': r[4], 'double': r[5] if pk != 'shiina' else ''}
                continue
            # Nhánh sau chỉ điền ô nhánh trước để trống (shiina trống là mất dữ liệu khi đổi tên); cột 5 của shiina là HasSlot
            for k, i in (('ani', 1), ('hidew', 3), ('height', 4)):
                if not cur[k]:
                    cur[k] = clean(r[i], 40) if k == 'ani' else r[i]
            if pk != 'shiina' and not cur['double']:
                cur['double'] = r[5]
    return out


def display_table():
    """Kiểu hiển thị → (lưới, mtl) ghép ba nhánh, nhánh trước thắng"""
    out = {}
    for pk in BRANCHES:
        for r in (gtab(pk, DISPLAY) or [])[1:]:
            r = (r + [''] * 3)[:3]
            if r[0] and r[1] and r[0] not in out:
                out[r[0]] = (r[1], r[2])
    return out


def mesh_bones(d):
    """Tên xương của lưới KSword3D (như Jx2.Mesh trong Editor/Jx2/Jx2Core.cs); không phải lưới thì None"""
    import struct
    if not d or len(d) < 0x120 or d[:3] != b'KSw' or d[0x54:0x56] != b'HS':
        return None
    u = lambda i: struct.unpack_from('<i', d, 0x90 + 4 * i)[0]
    o = u(11)
    if o <= 0 or o + 4 > len(d):
        return []
    nb = struct.unpack_from('<i', d, o)[0]; o += 4
    names = []
    for _ in range(max(0, min(nb, 1024))):
        if o + 64 > len(d):
            break
        names.append(d[o:o + 30].split(b'\0')[0].decode('gbk', 'replace'))
        o += 60
        nc = struct.unpack_from('<i', d, o)[0]; o += 4 + 30 * nc + 128
        nr = struct.unpack_from('<i', d, o)[0]; o += 4 + 8 * nr
    return names


def clean(s, n=200):
    s = re.sub(r'<color[^>]*>|</color>|<[^>]{0,20}>', '', str(s or ''))
    s = ' '.join(s.split())
    return s[:n]


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"' if s is not None else 'null'


def num(v, d=0):
    try:
        f = float(v)
        return f if f == f and abs(f) < 1e12 else d
    except (TypeError, ValueError):
        return d


def fmt(v):
    return str(int(v)) if v == int(v) else repr(round(v, 6))


def main():
    horse = [r for r in rows(os.path.join(ITEM, 'horse.txt'))[1:] if len(r) > 28 and r[1] == '0' and r[2] == '105']
    inh = {}
    for r in rows(os.path.join(ITEM, 'item_inhesion_attr.txt'))[1:]:
        if len(r) > 4 and r[0] == '0' and r[1] == '105':
            inh[r[2]] = [(r[i], int(num(r[i + 1], 1))) for i in (3, 5, 7) if len(r) > i + 1 and r[i] and r[i] != '0']
    attr = {r[0]: r for r in rows(os.path.join(ITEM, 'item_attribute.txt'))[1:] if r}
    col = {}
    for r in rows(os.path.join(ITEM, 'collect', 'horse.txt'))[1:]:
        if len(r) > 12 and r[2].startswith('0;105;'):
            col[r[2].split(';')[2]] = (clean(r[1], 40), num(r[12]))
    spec = special_table()
    disp = display_table()
    yb = open(os.path.join(SV, 'script', 'item', 'yujian.lua'), 'rb').read()
    yujian = set(m.group(1).decode() for m in re.finditer(rb'tItem\s*=\s*\{\s*0\s*,\s*105\s*,\s*(\d+)\s*\}', yb))

    packs = Packs()
    # Cây xương ngựa chuẩn: thú đặc biệt không AniPath mà lưới chỉ có xương của cây này thì vẽ bằng bộ ngựa (nhóm A1, mục 12.2)
    horse_bones = set(mesh_bones(packs.read(HORSE_REF)) or [])
    bones_of = {}
    def horse_frame(model):
        mesh = disp.get(model, ('', ''))[0]
        if not mesh or not horse_bones:
            return False
        if mesh not in bones_of:
            bones_of[mesh] = mesh_bones(packs.read('\\image\\player\\' + mesh))
        b = bones_of[mesh]
        return bool(b) and set(b) <= horse_bones
    def has_mesh(model):
        mesh = disp.get(model, ('', ''))[0]
        return bool(mesh) and packs.find('\\image\\player\\' + mesh) is not None
    os.makedirs(ICONS, exist_ok=True)
    meta_tpl = open(os.path.join(ICONS, 'horse_07a0.png.meta'), encoding='utf-8').read()
    icon_done = {}
    used_rows = set()
    out, dropped = [], 0
    # Món thiếu kiểu hiển thị (Hiệp Dực 21) mượn kiểu của món cùng tên
    by_name, icon_by_name = {}, {}
    for r in horse:
        if clean(r[21], 16): by_name.setdefault(clean(r[0], 60), clean(r[21], 16))
        if r[19].strip(): icon_by_name.setdefault(clean(r[0], 60), r[19].strip())
    for r in horse:
        st = clean(r[21], 16) or by_name.get(clean(r[0], 60), '马02')
        if dropped_type(st):
            dropped += 1
            continue
        p = r[3]
        sect = FACTION.get(r[17].strip()) if r[17].strip() else None
        special = not st.startswith('马')
        base = []
        speed = 0.0
        for aid, lv in inh.get(p, []):
            a = attr.get(aid)
            if not a or len(a) < 21:
                continue
            used_rows.add(aid)
            base.append('%s:%d' % (aid, lv))
            if a[10] == MOVE:
                ab = (a[11].split(';') + ['0'])[:2]
                speed += (num(ab[0]) + (lv - 1) * num(ab[1])) / 10 / 100
        # Icon lớn: tệp a0.spr theo đường dẫn ở cột 19, khóa là mã băm đường dẫn (không trùng như tên tệp đã bỏ chữ Hán)
        # Món thiếu icon (Hiệp Dực 21) mượn icon của món cùng tên (Hiệp Dực 50, zhuanshenghorse2a0.spr) [Đ]
        ipath = r[19].strip() or icon_by_name.get(clean(r[0], 60), '')
        key = None
        if ipath:
            key = 'h%08x' % jxhash(ipath)
            if key not in icon_done:
                data = packs.read(ipath)
                ok = False
                if data:
                    try:
                        im = Spr(data).image(0, full=True).convert('RGBA')
                        im.save(os.path.join(ICONS, key + '.png'), optimize=True)
                        mp = os.path.join(ICONS, key + '.png.meta')
                        if not os.path.exists(mp):
                            m = re.sub(r'guid: [0-9a-f]{32}', 'guid: ' + uuid.uuid4().hex, meta_tpl).replace('horse_07a0', key)
                            open(mp, 'w', encoding='utf-8').write(m)
                        ok = True
                    except Exception:
                        ok = False
                icon_done[key] = ok
            if not icon_done[key]:
                key = None
        script = r[23].replace('/', '\\').split('\\')[-1].strip().lower()
        sp = spec.get(st) or {}
        ani = sp.get('ani', '').replace('\\', '/').strip('/') if special else ''
        tier = max(1, int(num(r[24], 1)))
        grp, charm = col.get(p, ('', 0))
        # Vẽ: ngựa 马xx và thú khung ngựa không AniPath (A1) dùng bộ ngựa với đúng kiểu của nó; thú có AniPath và lưới riêng mang Kind
        # (thư mục động tác, khóa của bộ thú cưỡi đặc biệt), Draw là ngựa gần nhất theo bậc để vẽ tạm khi gói chưa tải hoặc chưa nhập;
        # thú không có lưới (Long Mã 1–6) chỉ có ngựa gần nhất [Đ]
        a1 = special and not ani and horse_frame(st)
        kind = ani if special and ani and has_mesh(st) else ''
        out.append({
            'id': 'ma' + p, 'name': clean(r[0], 60), 'desc': clean(r[20]), 'sect': sect,
            'lvl': max(1, num(r[14], 1)), 'tier': tier, 'model': st,
            'draw': st if not special or a1 else DRAW_BY_TIER.get(min(10, tier), '马02'),
            'icon': key, 'dur': max(1, num(r[7], 1)), 'feed': round(num(r[28]) * MONEY_K),
            'speed': round(speed, 4), 'base': base, 'special': special, 'noskill': p in yujian and sect != 'duonggia',
            'need': NEED.get(script), 'ani': ani, 'kind': kind, 'hidew': num(sp.get('hidew')) == 1, 'height': num(sp.get('height')),
            'hidenpc': num(sp.get('hidenpc')) == 1, 'double': num(sp.get('double')) == 1,
            'group': grp, 'charm': charm,
        })
    ids = [x['id'] for x in out]
    assert len(ids) == len(set(ids)), 'trùng id thú cưỡi'
    # Dòng thêm mà script phát ngựa gắn (Mã Bài 3,403) cũng cần định nghĩa
    used_rows.update(['403', '306', '404'])

    o = []
    o.append('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_horses.py (docs/thiet-ke/thu-cuoi.md mục 1, 2, 7)')
    o.append('// Nguồn: bảng server JX2 bản rời settings/item/horse.txt, item_inhesion_attr.txt, item_attribute.txt, collect/horse.txt,')
    o.append('//   script/item/yujian.lua, bảng thú cưỡi đặc biệt và bảng hiển thị client (0f0d83de, db9b054f ghép shiina → update_c → settings).')
    o.append('//   Lấy %d thú cưỡi (81 ngựa 马xx và thú đặc' % len(out))
    o.append('//   biệt); bỏ %d thuyền rồng, kiệu, trang phục rước đuốc. Id là ma<particular> của JX2 (ổn định, save lưu id này).' % dropped)
    o.append('using System.Collections.Generic;')
    o.append('')
    o.append('namespace LacKiem.Data')
    o.append('{')
    o.append('    /// <summary>Một dòng thuộc tính item_attribute dùng trên thú cưỡi: hiệu ứng, trị a;b (cấp L là a + (L − 1)·b, trên đồ chia 10), lời gốc</summary>')
    o.append('    public sealed class MountRow { public string Magic, Text; public double A, B; public MountRow(string m, double a, double b, string t) { Magic = m; A = a; B = b; Text = t; } }')
    o.append('')
    o.append('    /// <summary>Một thú cưỡi (dữ liệu gốc JX2, Mounts.ALL)</summary>')
    o.append('    public sealed class MountDef')
    o.append('    {')
    o.append('        public string Id, Name, Desc;')
    o.append('        /// <summary>Phái được cưỡi (SectId); null là phái nào cũng cưỡi được. "duonggia" là chiến mã Dương Môn (chiêu Horse 2 đòi loại này)</summary>')
    o.append('        public string Sect;')
    o.append('        /// <summary>Cấp yêu cầu (bản rời: 10 mọi con) và bậc ngựa 1..10 (cột "Cấp", Ngự Mã Thuật cộng phòng theo bậc)</summary>')
    o.append('        public double Lvl, Tier;')
    o.append('        /// <summary>Kiểu hiển thị JX2 (ví dụ "马02", "金麒麟") và kiểu ngựa đang dùng để vẽ (thú đặc biệt chưa nhập khung riêng thì là ngựa gần nhất theo bậc)</summary>')
    o.append('        public string Model, Draw;')
    o.append('        /// <summary>Tên tranh icon lớn (Runtime: Resources/Icons/Mounts/&lt;Icon&gt;.png); null thì giao diện lấy tranh dự phòng</summary>')
    o.append('        public string Icon;')
    o.append('        /// <summary>Độ bền tối đa (cột 7) và phí cho ngựa ăn đầy độ bền theo Đồng (cột 28 × 10,24)</summary>')
    o.append('        public double Dur, Feed;')
    o.append('        /// <summary>Tốc chạy cộng thêm khi cưỡi từ dòng gốc (phần: 0,2 là 20%), cộng ngoài trần Attrs.CAPS.Speed</summary>')
    o.append('        public double SpeedP;')
    o.append('        /// <summary>Dòng gốc "mã dòng:cấp" (Mounts.ROWS); dòng không phải tốc chạy có tác dụng khi cưỡi qua Jx2Attrs.MAGIC</summary>')
    o.append('        public string[] Base;')
    o.append('        /// <summary>Thú cưỡi đặc biệt (không phải ngựa 马xx); NoSkill: script yujian.lua, khi cưỡi không ra chiêu, không khinh công</summary>')
    o.append('        public bool Special, NoSkill;')
    o.append('        /// <summary>Điều kiện mặc theo script: "rebirth" đã trùng sinh (chuyển sinh), "nguyensoai" quân hàm Nguyên Soái và 250.000 công trạng</summary>')
    o.append('        public string Need;')
    o.append('        /// <summary>Thú đặc biệt (0f0d83de, ghép shiina → update_c → settings): thư mục động tác riêng, ẩn vũ khí khi cưỡi, độ nâng')
    o.append('        /// thanh tên trên đầu (điểm JX2; không phải độ nâng người cưỡi: tệp động tác người cưỡi đã mang độ cao chỗ ngồi, mục 12.1)</summary>')
    o.append('        public string AniPath; public bool HideWeapon; public double Height;')
    o.append('        /// <summary>Khóa bộ thú cưỡi đặc biệt (thư mục động tác, Runtime Jx2Mounts); rỗng là vẽ bằng bộ ngựa theo Draw (ngựa 马xx, thú khung')
    o.append('        /// ngựa, thú không có tài nguyên)</summary>')
    o.append('        public string Kind;')
    o.append('        /// <summary>Ẩn người cưỡi (HideNpc, Diều Bay) và cưỡi đôi được (DoubleRide của bảng update_c, chưa có hệ cưỡi đôi)</summary>')
    o.append('        public bool HideNpc, DoubleRide;')
    o.append('        /// <summary>Lưu trữ thú cưỡi (collect/horse.txt): nhóm và mị lực; 0 là không cất được</summary>')
    o.append('        public string Group; public double Charm;')
    o.append('        /// <summary>Chiến mã Dương Môn (môn phái yêu cầu 6): chiêu chỉ đánh khi cưỡi (Horse 2) đòi loại này</summary>')
    o.append('        public bool War => Sect == "duonggia";')
    o.append('    }')
    o.append('')
    o.append('    public static partial class Mounts')
    o.append('    {')
    o.append('        /// <summary>Dòng item_attribute mà thú cưỡi dùng (dòng gốc và dòng script phát ngựa gắn thêm)</summary>')
    o.append('        public static readonly Dictionary<string, MountRow> ROWS = new Dictionary<string, MountRow>')
    o.append('        {')
    for aid in sorted(used_rows, key=int):
        a = attr.get(aid)
        if not a:
            continue
        ab = (a[11].split(';') + ['0'])[:2]
        o.append('            [%s] = new MountRow(%s, %s, %s, %s),' % (cs(aid), cs(a[10]), fmt(num(ab[0])), fmt(num(ab[1])), cs(clean(a[20], 60))))
    o.append('        };')
    o.append('')
    o.append('        /// <summary>Mọi thú cưỡi theo thứ tự của bảng gốc</summary>')
    o.append('        public static readonly List<MountDef> ALL = new List<MountDef>')
    o.append('        {')
    for x in out:
        o.append(('            new MountDef { Id = %s, Name = %s, Desc = %s, Sect = %s, Lvl = %s, Tier = %s, Model = %s, Draw = %s, Icon = %s, Dur = %s, Feed = %s, '
                  'SpeedP = %s, Base = new string[] { %s }, Special = %s, NoSkill = %s, Need = %s, AniPath = %s, HideWeapon = %s, Height = %s, Kind = %s, '
                  'HideNpc = %s, DoubleRide = %s, Group = %s, Charm = %s },') % (
            cs(x['id']), cs(x['name']), cs(x['desc']), cs(x['sect']), fmt(x['lvl']), fmt(x['tier']), cs(x['model']), cs(x['draw']), cs(x['icon']),
            fmt(x['dur']), fmt(x['feed']), fmt(x['speed']), ', '.join(cs(b) for b in x['base']), str(x['special']).lower(), str(x['noskill']).lower(),
            cs(x['need']), cs(x['ani']), str(x['hidew']).lower(), fmt(x['height']), cs(x['kind']), str(x['hidenpc']).lower(), str(x['double']).lower(),
            cs(x['group']), fmt(x['charm'])))
    o.append('        };')
    o.append('    }')
    o.append('}')
    open(OUT, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
    n_icon = sum(1 for v in icon_done.values() if v)
    print('Đã sinh %s: %d thú cưỡi (%d đặc biệt, %d ngự kiếm), bỏ %d; %d icon; %d có AniPath, %d có Kind (%d kiểu), %d vẽ bằng bộ ngựa' % (
        os.path.relpath(OUT, REPO), len(out), sum(x['special'] for x in out), sum(x['noskill'] for x in out), dropped, n_icon,
        sum(1 for x in out if x['ani']), sum(1 for x in out if x['kind']), len(set(x['kind'] for x in out if x['kind'])),
        sum(1 for x in out if not x['kind'] and x['draw'] == x['model'])))


if __name__ == '__main__':
    main()
