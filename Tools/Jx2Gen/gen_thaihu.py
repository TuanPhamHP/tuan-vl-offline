# Sinh Assets/Game/Core/Data/ThaiHuGen.cs cho Thái Hư Huyễn Cảnh (docs/thiet-ke/thong-thien-thai-hu.md):
#  - tọa độ server của bốn cảnh (Băng Thiên Tuyết Địa, Giang Nam Xuân Sắc, Dung Nham Địa Ngục, Hạn Hải Hoàng Sa) trên map mẫu 1010 (server dùng bản
#    3010 chung địa hình cho lối vào Tuyền Châu): điểm vào tNEW_WORLD của script/太虚幻境/head.lua và 80 chỗ quái mỗi cảnh của settings/太虚幻境/
#    monster.txt, đổi ra ô sim bằng jx2world.cell_sim. Lưới 1010 giữ mọi mảng có điểm server (SERVER_GRID); chạy "jx2world.py geo 1010 --force"
#    rồi "jx2world.py link --batch 3" trước;
#  - chỉ số chín mẫu quái của tMonsterType (npcs.json, cùng luật gen_yenvan.py); model đọc từ Tools/Jx2Gen/thaihu_models.tsv do gen_npcs.py ghi.
# Chạy: python3 -I Tools/Jx2Gen/gen_thaihu.py
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'ThaiHuGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'thaihu_models.tsv')
MAP = 1010
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings')
ENTRY = [(1543, 3297), (1625, 3300), (1542, 3458), (1625, 3470)]   # tNEW_WORLD, chỉ số cảnh 0..3
NAMES = ['Kinh nghiệm Thỏ', 'Kinh nghiệm Phụng hoàng', 'Kinh nghiệm Hỏa Kỳ Lân', 'Kinh nghiệm Thực nhân thảo', 'Kinh nghiệm Bò Tây Tạng',
         'Kinh nghiệm Cầm Tiên Tử', 'Phi Thiên3', 'Đà La Ni Tăng', 'Đọat Bảo Nhân',
         # Thợ rèn Lưu (gmscript.lua: hiện ở Linh Bảo Sơn khi có người dùng Thiết chùy của Mạc Tam)
         'Thợ rèn Lưu']


def zones():
    """Bốn danh sách 80 chỗ quái (cột x, y từng cảnh của monster.txt, bỏ hai dòng đầu)"""
    base = SRV.encode()
    d = [x for x in os.listdir(base) if x.decode('gbk', 'replace') == '太虚幻境']
    rows = [ln.split(b'\t') for ln in open(os.path.join(base, d[0], b'monster.txt'), 'rb').read().replace(b'\r\n', b'\n').split(b'\n') if ln.strip()][2:]
    return [[(int(r[2 * z]), int(r[2 * z + 1])) for r in rows if len(r) > 2 * z + 1 and r[2 * z].strip()] for z in range(4)]


def server_points():
    """Mọi điểm server của Thái Hư trên map 1010: jx2world.keep_islands giữ mọi mảng có các điểm này"""
    pts = list(ENTRY)
    for z in zones():
        pts += z
    return pts


def main():
    d, m, geo = GY.geo_of(MAP)
    raw = lambda p: W.cell_sim(geo, d['rect'], p[0], p[1])  # noqa: E731

    def spot(p, far=2.0):
        q = raw(p)
        if m.free(int(q[0]), int(q[1])):
            return (round(q[0], 2), round(q[1], 2))
        r = L.free_spot(m, q, set())
        if r is None or (r[0] - q[0]) ** 2 + (r[1] - q[1]) ** 2 > far * far:
            sys.exit('điểm server %s rơi vào ô chặn (%.2f, %.2f) của lưới map %d' % (p, q[0], q[1], MAP))
        return r
    cat = json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npcs.json')))['npcs']
    by_name = {}
    for s in cat:
        by_name.setdefault(s['name'], s)
    models = {}
    if os.path.exists(MODELS_TSV):
        for ln in open(MODELS_TSV, encoding='utf8'):
            if ln.startswith('#') or not ln.strip():
                continue
            c = ln.rstrip('\n').split('\t')
            models[c[0]] = (c[1], float(c[2] or 1))
    wx = {r['Tên mô phỏng']: r for r in json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npc_wuxing.json')))['rows']}
    PL = lambda lst: '{ %s }' % ', '.join('%s, %s' % (GY.num(q[0]), GY.num(q[1])) for q in lst)  # noqa: E731
    zs = zones()
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_thaihu.py',
           '// Thái Hư Huyễn Cảnh: điểm vào và 80 chỗ quái của bốn cảnh trên map mẫu 1010 (script/太虚幻境/head.lua, settings/太虚幻境/monster.txt) đổi ra ô sim',
           '// (jx2world.cell_sim; lưới 1010 giữ mọi mảng có điểm server), và chỉ số chín mẫu quái (cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class ThaiHuGen', '    {',
           '        public const string MAP = "jx1010";',
           '        /// <summary>Điểm vào của bốn cảnh (từng cặp x, y; tNEW_WORLD)</summary>',
           '        public static readonly double[] ENTRY = %s;' % PL([spot(p) for p in ENTRY]),
           '        /// <summary>80 chỗ quái của từng cảnh (từng cặp x, y; cột của monster.txt)</summary>',
           '        public static readonly double[][] SPAWN =', '        {']
    for z in zs:
        out.append('            new double[] %s,' % PL([spot(p) for p in z]))
    out += ['        };',
            '        /// <summary>Chín mẫu quái của tMonsterType (cùng thứ tự) và Thợ rèn Lưu</summary>',
            '        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>', '        {']
    for name in NAMES:
        s = by_name.get(name)
        if not s:
            sys.exit('thiếu mẫu %s trong catalog' % name)
        st = GY.stats(s, wx)
        pa, ma = s.get('phys_attack') or [0, 0], s.get('magic_attack') or [0, 0]
        f = ['Key = "%s"' % s['name'], 'Row = %d' % (s['row'] + 1), 'Kind = %d' % int(s.get('kind') or 0), 'Boss = %d' % int(s.get('boss') or 0),
             'Res = "%s"' % (s.get('res_type') or ''), 'Hp = %s' % GY.num(s.get('life') or 0),
             'AtkMin = %s' % GY.num(max(pa[0], ma[0])), 'AtkMax = %s' % GY.num(max(pa[1], ma[1])),
             'Def = %s' % GY.num(s.get('phys_defence') or 0), 'DefP = %s' % GY.num(s.get('phys_defence_pct') or 0),
             'Dodge = %s' % GY.num(s.get('dodge') or 0), 'Acc = %s' % GY.num(s.get('hit') or 0), 'Spd = %s' % GY.num(s.get('move_speed') or 0),
             'AtkSeries = %d' % int(s.get('atk_series') or 0), 'DefSeries = %d' % int(s.get('def_series') or 0)]
        for k in ('CritPt', 'CritDmg', 'AntiCrit', 'AntiCritD', 'PhaDich', 'VoCu', 'Recover', 'FastRec'):
            f.append('%s = %s' % (k, GY.num(st[k])))
        for k in ('EleAtk', 'EleDef'):
            if st[k] and any(st[k]):
                f.append('%s = new double[] { %s }' % (k, ', '.join(GY.num(x) for x in st[k])))
        f.append('MDef = %s' % GY.num(s.get('magic_defence') or 0)); f.append('MDefP = %s' % GY.num(s.get('magic_defence_pct') or 0))
        md = models.get(s.get('res_type') or '')
        if md and md[0]:
            f.append('Model = "%s"' % md[0])
            if md[1] != 1:
                f.append('Hk = %s' % GY.num(md[1]))
        out.append('            ["%s"] = new YvMob { %s },' % (s['name'], ', '.join(f)))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('vào', [spot(p) for p in ENTRY], 'mẫu', len(NAMES))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
