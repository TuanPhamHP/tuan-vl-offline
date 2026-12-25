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
#   client-pak/shiina/0f0d83de.txt        特殊坐骑动作路径表: thư mục động tác riêng, ẩn vũ khí, độ nâng người cưỡi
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
SPECIAL = os.path.join(JX, 'client-pak', 'shiina', '0f0d83de.txt')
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
    spec = {}
    for r in rows(SPECIAL)[1:]:
        if len(r) >= 5 and r[0]:
            spec[r[0]] = (clean(r[1], 40).replace('\\', '/').strip('/'), num(r[3]) == 1, num(r[4]))
    yb = open(os.path.join(SV, 'script', 'item', 'yujian.lua'), 'rb').read()
    yujian = set(m.group(1).decode() for m in re.finditer(rb'tItem\s*=\s*\{\s*0\s*,\s*105\s*,\s*(\d+)\s*\}', yb))

    packs = Packs()
    os.makedirs(ICONS, exist_ok=True)
    meta_tpl = open(os.path.join(ICONS, 'horse_07a0.png.meta'), encoding='utf-8').read()
    icon_done = {}
    used_rows = set()
    out, dropped = [], 0
    # Món thiếu kiểu hiển thị (Hiệp Dực 21) mượn kiểu của món cùng tên
    by_name = {}
    for r in horse:
        if clean(r[21], 16): by_name.setdefault(clean(r[0], 60), clean(r[21], 16))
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
        ipath = r[19].strip()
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
        sp = spec.get(st)
        tier = max(1, int(num(r[24], 1)))
        grp, charm = col.get(p, ('', 0))
        out.append({
            'id': 'ma' + p, 'name': clean(r[0], 60), 'desc': clean(r[20]), 'sect': sect,
            'lvl': max(1, num(r[14], 1)), 'tier': tier, 'model': st,
            'draw': DRAW_BY_TIER.get(min(10, tier), '马02') if special else st,
            'icon': key, 'dur': max(1, num(r[7], 1)), 'feed': round(num(r[28]) * MONEY_K),
            'speed': round(speed, 4), 'base': base, 'special': special, 'noskill': p in yujian and sect != 'duonggia',
            'need': NEED.get(script), 'ani': sp[0] if sp and special else '', 'hidew': bool(sp and sp[1]), 'height': sp[2] if sp else 0,
            'group': grp, 'charm': charm,
        })
    ids = [x['id'] for x in out]
    assert len(ids) == len(set(ids)), 'trùng id thú cưỡi'
    # Dòng thêm mà script phát ngựa gắn (Mã Bài 3,403) cũng cần định nghĩa
    used_rows.update(['403', '306', '404'])

    o = []
    o.append('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_horses.py (docs/thiet-ke/thu-cuoi.md mục 1, 2, 7)')
    o.append('// Nguồn: bảng server JX2 bản rời settings/item/horse.txt, item_inhesion_attr.txt, item_attribute.txt, collect/horse.txt,')
    o.append('//   script/item/yujian.lua và bảng thú cưỡi đặc biệt client shiina/0f0d83de.txt. Lấy %d thú cưỡi (81 ngựa 马xx và thú đặc' % len(out))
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
    o.append('        /// <summary>Thú đặc biệt (0f0d83de): thư mục động tác riêng, ẩn vũ khí khi cưỡi, độ nâng người cưỡi (điểm JX2)</summary>')
    o.append('        public string AniPath; public bool HideWeapon; public double Height;')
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
                  'SpeedP = %s, Base = new string[] { %s }, Special = %s, NoSkill = %s, Need = %s, AniPath = %s, HideWeapon = %s, Height = %s, Group = %s, Charm = %s },') % (
            cs(x['id']), cs(x['name']), cs(x['desc']), cs(x['sect']), fmt(x['lvl']), fmt(x['tier']), cs(x['model']), cs(x['draw']), cs(x['icon']),
            fmt(x['dur']), fmt(x['feed']), fmt(x['speed']), ', '.join(cs(b) for b in x['base']), str(x['special']).lower(), str(x['noskill']).lower(),
            cs(x['need']), cs(x['ani']), str(x['hidew']).lower(), fmt(x['height']), cs(x['group']), fmt(x['charm'])))
    o.append('        };')
    o.append('    }')
    o.append('}')
    open(OUT, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
    n_icon = sum(1 for v in icon_done.values() if v)
    print('Đã sinh %s: %d thú cưỡi (%d đặc biệt, %d ngự kiếm), bỏ %d; %d icon' % (
        os.path.relpath(OUT, REPO), len(out), sum(x['special'] for x in out), sum(x['noskill'] for x in out), dropped, n_icon))


if __name__ == '__main__':
    main()
