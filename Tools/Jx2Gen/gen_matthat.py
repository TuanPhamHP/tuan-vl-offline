# Sinh Assets/Game/Core/Data/MatThatGen.cs cho Mật thất sư môn, Sát Thủ Đường, truy nã sát thủ và Tàng Bảo Đồ (docs/thiet-ke/mat-that-sat-thu.md):
#  - tọa độ server (ô 32 đơn vị thế giới) đổi ra ô sim bằng jx2world.cell_sim rồi kéo về ô đi được gần nhất đi tới được từ điểm vào (cùng
#    cách gen_worldboss.py): bảy mật thất 3101 tới 3107 (script/task/faction_back_room/stage_info.lua TB_ENTRY_POS, TB_BOSS_POS, TB_NPC_POS),
#    Tiếp dẫn sư môn ở bảy map phái (npc_master.lua backroom_main: tọa độ bản đồ x/8, y/16), Sát Thủ Đường 885 (killer_hall_head.lua
#    tNpcRegion, tEntrancePos, mission_head.lua, autoexec.lua AddKillerHall ở map 318, tExitPos ở Thành Đô 300), điểm sát thủ truy nã
#    (settings/task/killer/killer_pos.txt) và chỗ chôn kho báu (cangbaotu_pos.txt) trên các map có trong game;
#  - chỉ số các mẫu NPC (npcs.json, cùng luật gen_yenvan.py): thủ vệ, cao thủ mật thất của 14 hệ phái theo 9 độ khó (npcs.txt dòng 1546 tới
#    1797, mỗi hệ phái 9 thủ vệ rồi 9 cao thủ theo cấp), bốn mẫu Sát Thủ Đường, sát thủ, đồng hành, đầu mục theo cấp, yêu quái kho báu;
#  - model mỗi mẫu lấy theo kiểu hiển thị (res_type) từ quái, NPC game đã có model (Jx2Npcs.cs, *_models.tsv); không có thì để trống.
# Chạy: python3 -I Tools/Jx2Gen/gen_matthat.py
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402
from gen_worldboss import reach_spot, W_num  # noqa: E402

sys.path.insert(0, '/home/tuanpham/personal/jx2-assets/tools/rules')
from common import find, rows  # noqa: E402

ROOT = W.ROOT
OUT = os.path.join(ROOT, 'Assets', 'Game', 'Core', 'Data', 'MatThatGen.cs')
CORE = os.path.join(ROOT, 'Assets', 'Game', 'Core', 'Data')

# Bảy phái theo thứ tự TB_FACTION_NAME của server: id phái game, map phái, mật thất, điểm vào, chỗ boss, mười chỗ thủ vệ, Tiếp dẫn sư môn
FACTIONS = [
    ('thieulam', 204, 3101, (1591, 3222), (1591, 3202),
     [(1591, 3187), (1596, 3188), (1601, 3193), (1606, 3197), (1611, 3203), (1607, 3208), (1603, 3202), (1598, 3197), (1593, 3193), (1589, 3187)], (205, 204)),
    ('vodang', 312, 3102, (1588, 3229), (1590, 3204),
     [(1583, 3199), (1587, 3199), (1591, 3199), (1595, 3199), (1599, 3199), (1583, 3203), (1587, 3203), (1591, 3203), (1595, 3203), (1599, 3203)], (233, 204)),
    ('ngami', 303, 3103, (1583, 3216), (1603, 3201),
     [(1596, 3191), (1601, 3195), (1605, 3199), (1609, 3203), (1614, 3207), (1594, 3194), (1598, 3198), (1602, 3202), (1606, 3206), (1610, 3211)], (214, 191)),
    ('caibang', 209, 3104, (1599, 3216), (1597, 3189),
     [(1588, 3184), (1593, 3184), (1598, 3184), (1603, 3184), (1608, 3184), (1588, 3186), (1593, 3186), (1598, 3186), (1603, 3186), (1608, 3186)], (191, 200)),
    ('duongmon', 305, 3105, (1593, 3221), (1586, 3199),
     [(1584, 3195), (1588, 3195), (1592, 3195), (1595, 3195), (1598, 3195), (1583, 3201), (1587, 3201), (1591, 3201), (1595, 3201), (1599, 3201)], (209, 183)),
    ('duonggia', 219, 3106, (1575, 3177), (1599, 3174),
     [(1602, 3165), (1602, 3173), (1602, 3181), (1602, 3189), (1599, 3160), (1596, 3156), (1599, 3193), (1603, 3189), (1607, 3184), (1607, 3172)], (192, 183)),
    ('ngudoc', 407, 3107, (1606, 3218), (1600, 3194),
     [(1591, 3189), (1596, 3189), (1600, 3189), (1604, 3189), (1609, 3189), (1591, 3192), (1596, 3192), (1600, 3192), (1604, 3192), (1609, 3192)], (196, 197)),
]
# Dòng đầu (catalog row) khối 18 mẫu của từng hệ phái JX2: 9 thủ vệ độ khó 1 tới 9 rồi 9 cao thủ
ROUTE_ROWS = {2: 1545, 3: 1563, 4: 1581, 6: 1599, 8: 1617, 9: 1635, 11: 1653, 12: 1671, 14: 1689, 15: 1707, 17: 1725, 18: 1743, 20: 1761, 21: 1779}

# Sát Thủ Đường (map 885)
STD_MAP = 885
STD_ENTRY_NPC = (318, 1567, 2753)      # Nam nhân thần bí ở Trúc Ty động 2 (autoexec.lua AddKillerHall)
STD_QUEST_NPC = (1562, 3188)            # Đường Minh Đức (mission_head.lua MS_InitMission)
STD_EXIT_NPC = (1570, 3190)             # Nam nhân thần bí trong đường (lúc kết thúc)
STD_IN = [(1573, 3186), (1586, 3204), (1548, 3168), (1533, 3137), (1565, 3106), (1593, 3077), (1682, 3165), (1653, 3194), (1629, 3222),
          (1711, 2960), (1738, 2986), (1770, 3016)]
STD_HC = [(1533, 3137), (1565, 3106), (1593, 3077), (1682, 3165), (1653, 3194), (1629, 3222), (1711, 2960), (1738, 2986), (1770, 3016)]
STD_PDC = [(1630, 3039), (1718, 3126), (1784, 3070), (1734, 3048), (1700, 3026), (1682, 2990)]
STD_LDC = [(1672, 3082)]
STD_KB = [(1611, 3147)]
STD_EXIT = (300, [(1654, 3643), (1893, 3648), (1908, 3449), (1679, 3463)])

# Mẫu cố định của Sát Thủ Đường
STD_TPL = ['Hương chủ Sát Thủ Đường', 'Phó Đường chủ Sát Thủ Đường', 'Nhân đồ phủ -Quỷ Ngược', 'Kim bài sát thủ']


def entry_of(mid):
    src = open(os.path.join(CORE, 'Jx2Maps.cs'), encoding='utf8').read()
    m = re.search(r'\["jx%d"\] = new Jx2Map \{[^}]*?EntryX = ([\d.]+), EntryY = ([\d.]+)' % mid, src)
    return (float(m.group(1)), float(m.group(2))) if m else None


GEO = {}


def geo(mid, island=None):
    """
    Lưới map mid và khoảng cách BFS: từ điểm vào của map, hoặc (island là ô thế giới) từ ô đi được gần ô đó nhất. Mật thất Võ Đang ở đỉnh
    Huyền Vũ Phong phải dùng Thê Vân Tung mới lên (npc_master.lua), mảng có thủ vệ không nối với điểm vào nên các điểm của mật thất tính
    theo mảng chứa thủ vệ đầu tiên
    """
    k = (mid, island)
    if k in GEO:
        return GEO[k]
    f = os.path.join(W.WORK, 'geo', '%d.json' % mid)
    e = entry_of(mid)
    if not os.path.exists(f) or e is None:
        GEO[k] = None
        return None
    d = W.jload(f)
    m = L.Map(d)
    g = W.Geo(d['pw'], d['ph'])
    if island is not None:
        q = reach_spot(m, [0] * (m.n * m.n), W.cell_sim(g, d['rect'], island[0], island[1]))
        ex, ey = q
    else:
        ex, ey = d['enter'] or e
    dist = L.bfs_dist(m, int(ex), int(ey))
    GEO[k] = (d, m, g, dist)
    return GEO[k]


def spot(mid, X, Y, island=None):
    """Ô sim đi được gần ô thế giới (X, Y) của map mid; None khi map không có trong game hay không tìm được"""
    t = geo(mid, island)
    if t is None:
        return None
    d, m, g, dist = t
    return reach_spot(m, dist, W.cell_sim(g, d['rect'], X, Y))


def must(mid, X, Y, island=None):
    p = spot(mid, X, Y, island)
    if p is None:
        sys.exit('không tìm được ô đi được cho (%d, %d) ở map %d' % (X, Y, mid))
    return p


def uniq(mid, pts, island):
    """
    Chỗ đứng riêng cho từng điểm: ô đi được gần nhất chưa ai đứng. Lưới chung chỉ giữ mảng lớn của map (docs/thiet-ke/luoi-map-jx2.md), mảng
    đỉnh Huyền Vũ Phong của mật thất Võ Đang bị bỏ nên mười thủ vệ dồn về đoạn đường lên đỉnh; ở đó mỗi người một ô
    """
    d, m, g, dist = geo(mid, island)
    used, out = set(), []
    for X, Y in pts:
        at = W.cell_sim(g, d['rect'], X, Y); best, bd = None, None
        for j in range(m.n):
            for i in range(m.n):
                if not m.free(i, j) or dist[j * m.n + i] < 0 or (i, j) in used:
                    continue
                q = (i + .5 - at[0]) ** 2 + (j + .5 - at[1]) ** 2
                if bd is None or q < bd:
                    bd, best = q, (i, j)
        if best is None:
            sys.exit('hết ô cho thủ vệ ở map %d' % mid)
        used.add(best); out.append((best[0] + .5, best[1] + .5))
    return out


def P(p):
    return '{ %s, %s }' % (W_num(p[0]), W_num(p[1]))


def PL(lst):
    return '{ %s }' % ', '.join('%s, %s' % (W_num(p[0]), W_num(p[1])) for p in lst)


def esc(s):
    return s.replace('\\', '\\\\').replace('"', '\\"')


def res_models():
    """Kiểu hiển thị (res_type) → (Body, Model, Scale) của quái, NPC game đã có model: Jx2Npcs.cs (jxm_<dòng catalog>) và *_models.tsv"""
    cat = json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npcs.json')))['npcs']
    by_row = {s['row']: s for s in cat}
    out = {}
    src = open(os.path.join(CORE, 'Jx2Npcs.cs'), encoding='utf8').read()
    for m in re.finditer(r'new MobDef \{ Id = "jxm_(\d+)", Name = "([^"]*)", Look = new Look \{ Body = "(\w+)", Model = "([^"]+)", Scale = ([\d.]+) \}', src):
        s = by_row.get(int(m.group(1)))
        if s and s.get('res_type') and s['res_type'] not in out:
            out[s['res_type']] = (m.group(3), m.group(4), float(m.group(5)))
    for f in os.listdir(os.path.dirname(os.path.abspath(__file__))):
        if not f.endswith('_models.tsv') or f == 'npc_models.tsv':
            continue
        for ln in open(os.path.join(os.path.dirname(os.path.abspath(__file__)), f), encoding='utf8'):
            c = ln.rstrip('\n').split('\t')
            if ln.startswith('#') or len(c) < 2 or not c[1]:
                continue
            if c[0] not in out:
                out[c[0]] = ('human', c[1], float(c[2] or 1) if len(c) > 2 else 1.0)
    return out


TBL = {'SLSJ': 2, 'SLCS': 3, 'SLWS': 4, 'TM': 6, 'EMFJ': 8, 'EMSJ': 9, 'GBJY': 11, 'GBWY': 12, 'WDDJ': 14, 'WDSJ': 15, 'YMQQ': 17, 'YMGQ': 18, 'WDXX': 20, 'WDGS': 21}


def stage_info():
    """
    Bảng ải của 14 hệ phái (stage_info.lua TB_*_INFO): tên hiện của thủ vệ, cao thủ, giờ ải 9; mỗi độ khó 1 tới 9 có số thủ vệ đứng cùng lúc,
    giờ và số phải hạ của ải 1 tới 8
    """
    sys.path.insert(0, '/home/tuanpham/personal/jx2-assets/tools/rules')
    from common import smart
    f = os.path.join(W.ROOT, '..', 'jx2offline_tuan', 'extract', 'server', 'script', 'task', 'faction_back_room', 'stage_info.lua')
    f = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/script/task/faction_back_room/stage_info.lua')
    txt = '\n'.join(smart(b.rstrip(b'\r'))[0] for b in open(f, 'rb').read().split(b'\n'))
    out = {}
    for code, route in TBL.items():
        m = re.search(r'TB_%s_INFO = \n\{(.*?)\n\}\n' % code, txt, re.S)
        b = m.group(1)
        names = re.findall(r'\{"[^"]*","([^"]*)"\}', b)
        bt = re.search(r'\[3\] = \{(\d+),(\d+)\};', b)
        diffs = {}
        for k, v in re.findall(r'\[(\d)\] = \n\t\{\n(.*?)\n\t\}', b, re.S):
            arr = [list(map(int, a.split(','))) for a in re.findall(r'\{([\d,]+)\}', v)]
            diffs[int(k)] = arr[:3]
        out[route] = (names[0], names[1], int(bt.group(1)), [diffs[d] for d in range(1, 10)])
    return out


def table(name):
    r = rows(find('\\settings\\task\\killer\\%s.txt' % name)[0])
    h = r[0]
    return [dict(zip(h, x)) for x in r[2:]]


def main():
    cat = json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npcs.json')))['npcs']
    by_row = {s['row']: s for s in cat}
    by_name = {}
    for s in cat:
        by_name.setdefault(s['name'].strip(), s)
    wx = {r['Tên mô phỏng']: r for r in json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npc_wuxing.json')))['rows']}
    models = res_models()

    mobs = {}   # khóa → mẫu catalog

    def add(key, s):
        mobs[key] = s
        return key

    # Mật thất: 14 hệ phái × (9 thủ vệ, 9 cao thủ); kiểm tên khối
    for route, base in ROUTE_ROWS.items():
        for k in range(18):
            s = by_row.get(base + k)
            want = 'thủ vệ' if k < 9 else 'cao thủ'
            if s is None or want not in s['name']:
                sys.exit('dòng %d (hệ phái %d) không phải %s: %s' % (base + k, route, want, s and s['name']))
            add('mt%d_%s%d' % (route, 'g' if k < 9 else 'b', k % 9 + 1), s)
    for n in STD_TPL:
        add(n, by_name[n])
    km = table('killer_mode'); kp = table('killer_par_mode'); bm = table('cangbaotu_monster_mode'); kt = table('killer_top_mode')
    for t, col in ((km, 'KillerMode'), (kp, 'KillerParMode'), (bm, 'MonsterMode'), (kt, 'KillerTopMode')):
        for r in t:
            n = r[col].strip()
            if n not in by_name:
                sys.exit('thiếu mẫu %s' % n)
            add(n, by_name[n])

    # Tọa độ
    rooms = []
    for sect, fmap, room, ent, boss, guards, rec in FACTIONS:
        isl = guards[0]
        gp = uniq(room, guards, isl)
        rooms.append((sect, fmap, room, must(room, *ent, isl), must(room, *boss, isl), gp, must(fmap, rec[0] * 8, rec[1] * 16)))
    std = {
        'entry_npc': must(STD_ENTRY_NPC[0], STD_ENTRY_NPC[1], STD_ENTRY_NPC[2]),
        'quest': must(STD_MAP, *STD_QUEST_NPC), 'exit_npc': must(STD_MAP, *STD_EXIT_NPC),
        'in': [must(STD_MAP, *q) for q in STD_IN], 'hc': [must(STD_MAP, *q) for q in STD_HC], 'pdc': [must(STD_MAP, *q) for q in STD_PDC],
        'ldc': [must(STD_MAP, *q) for q in STD_LDC], 'kb': [must(STD_MAP, *q) for q in STD_KB], 'out': [must(STD_EXIT[0], *q) for q in STD_EXIT[1]],
    }
    kpos = []
    for r in table('killer_pos'):
        mid = int(r['MapID']); p = spot(mid, int(r['WorldX']), int(r['WorldY']))
        if p is not None:
            kpos.append((int(r['Level']), int(r['PosID']), mid, r['MapName'].strip(), p, int(r['MapX']), int(r['MapY'])))
    tpos = []
    for r in table('cangbaotu_pos'):
        mid = int(r['MapID']); p = spot(mid, int(r['WorldX']), int(r['WorldY']))
        if p is not None:
            tpos.append((0, int(r['PosID']), mid, r['MapName'].strip(), p, int(r['MapX']), int(r['MapY'])))

    SI = stage_info()
    o = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_matthat.py',
         '// Mật thất sư môn, Sát Thủ Đường, truy nã sát thủ, Tàng Bảo Đồ: tọa độ server JX2 (script/task/faction_back_room, killer_hall, killer;',
         '// settings/task/killer) đổi ra ô sim (jx2world.cell_sim, kéo về ô đi được gần nhất) và chỉ số mẫu NPC (npcs.txt, cùng luật gen_yenvan.py).',
         'using System.Collections.Generic;', '',
         'namespace LacKiem.Data', '{',
         '    /// <summary>Một điểm của bảng server (killer_pos.txt, cangbaotu_pos.txt): khu cấp, mã điểm, map game, tên map, ô sim, tọa độ bản đồ hiện cho người chơi</summary>',
         '    public sealed class StPos { public int Lvl, Id; public string Map, MapName; public double X, Y; public int Mx, My; }', '',
         '    public static class MatThatGen', '    {',
         '        /// <summary>Theo thứ tự MatThat.FACTIONS: phái, map phái, map mật thất</summary>',
         '        public static readonly string[] SECT = { %s };' % ', '.join('"%s"' % r[0] for r in rooms),
         '        public static readonly string[] SECT_MAP = { %s };' % ', '.join('"jx%d"' % r[1] for r in rooms),
         '        public static readonly string[] ROOM = { %s };' % ', '.join('"jx%d"' % r[2] for r in rooms),
         '        /// <summary>Điểm vào mật thất (TB_ENTRY_POS), chỗ cao thủ ải 9 (TB_BOSS_POS), Tiếp dẫn sư môn ở map phái</summary>',
         '        public static readonly double[][] ENTRY = { %s };' % ', '.join('new double[] %s' % P(r[3]) for r in rooms),
         '        public static readonly double[][] BOSS = { %s };' % ', '.join('new double[] %s' % P(r[4]) for r in rooms),
         '        public static readonly double[][] RECEPT = { %s };' % ', '.join('new double[] %s' % P(r[6]) for r in rooms),
         '        /// <summary>Mười chỗ thủ vệ mỗi mật thất (TB_NPC_POS), từng cặp x, y</summary>',
         '        public static readonly double[][] GUARD =', '        {']
    for r in rooms:
        o.append('            new double[] %s,' % PL(r[5]))
    o += ['        };', '',
          '        /// <summary>Hệ phái JX2 có mật thất (stage_info.lua): tên hiện thủ vệ, cao thủ; giờ ải 9 (giây)</summary>',
          '        public static readonly int[] ROUTES = { %s };' % ', '.join(str(r) for r in SI),
          '        public static readonly string[] GUARD_NAME = { %s };' % ', '.join('"%s"' % esc(SI[r][0]) for r in SI),
          '        public static readonly string[] BOSS_NAME = { %s };' % ', '.join('"%s"' % esc(SI[r][1]) for r in SI),
          '        public static readonly double[] BOSS_TIME = { %s };' % ', '.join(str(SI[r][2]) for r in SI),
          '        /// <summary>Theo ROUTES, độ khó 1 tới 9, ải 1 tới 8: số thủ vệ đứng cùng lúc, giờ ải (giây), số phải hạ</summary>',
          '        public static readonly int[][][] COUNT = { %s };' % ', '.join('new[] { %s }' % ', '.join('new[] { %s }' % ', '.join(map(str, SI[r][3][d][0])) for d in range(9)) for r in SI),
          '        public static readonly int[][][] TIME = { %s };' % ', '.join('new[] { %s }' % ', '.join('new[] { %s }' % ', '.join(map(str, SI[r][3][d][1])) for d in range(9)) for r in SI),
          '        public static readonly int[][][] NEED = { %s };' % ', '.join('new[] { %s }' % ', '.join('new[] { %s }' % ', '.join(map(str, SI[r][3][d][2])) for d in range(9)) for r in SI),
          '',
          '        /* ---------- Sát Thủ Đường (map 885) ---------- */',
          '        public const string STD_MAP = "jx%d", STD_ENTRY_MAP = "jx%d", STD_EXIT_MAP = "jx%d";' % (STD_MAP, STD_ENTRY_NPC[0], STD_EXIT[0]),
          '        /// <summary>Nam nhân thần bí ở Trúc Ty động 2 (vào), Đường Minh Đức, Nam nhân thần bí trong đường (ra)</summary>',
          '        public static readonly double[] STD_ENTRY_NPC = %s, STD_QUEST = %s, STD_EXIT_NPC = %s;' % (P(std['entry_npc']), P(std['quest']), P(std['exit_npc'])),
          '        /// <summary>Mười hai chỗ vào (ba cửa, chín phòng; tEntrancePos), chín phòng Hương chủ, sáu chỗ Phó Đường chủ, chỗ Lý Đại Chủy, chỗ Kim bài sát thủ</summary>',
          '        public static readonly double[] STD_IN = %s, STD_HC = %s, STD_PDC = %s, STD_LDC = %s, STD_KB = %s;' % (PL(std['in']), PL(std['hc']), PL(std['pdc']), PL(std['ldc']), PL(std['kb'])),
          '        /// <summary>Bốn chỗ ra ở Thành Đô (tExitPos)</summary>',
          '        public static readonly double[] STD_OUT = %s;' % PL(std['out']), '',
          '        /// <summary>Điểm sát thủ truy nã (killer_pos.txt) trên các map có trong game</summary>',
          '        public static readonly StPos[] KILLER_POS =', '        {']
    for lv, pid, mid, nm, p, mx, my in kpos:
        o.append('            new StPos { Lvl = %d, Id = %d, Map = "jx%d", MapName = "%s", X = %s, Y = %s, Mx = %d, My = %d },' % (lv, pid, mid, esc(nm), W_num(p[0]), W_num(p[1]), mx, my))
    o += ['        };', '        /// <summary>Chỗ chôn kho báu (cangbaotu_pos.txt) trên các map có trong game</summary>', '        public static readonly StPos[] TREASURE_POS =', '        {']
    for lv, pid, mid, nm, p, mx, my in tpos:
        o.append('            new StPos { Lvl = %d, Id = %d, Map = "jx%d", MapName = "%s", X = %s, Y = %s, Mx = %d, My = %d },' % (lv, pid, mid, esc(nm), W_num(p[0]), W_num(p[1]), mx, my))
    o.append('        };')
    # Mẫu sát thủ theo khu cấp
    def lvmap(t, col):
        d = {}
        for r in t:
            d.setdefault(int(r['Level']), []).append(r[col].strip())
        return ', '.join('[%d] = new[] { %s }' % (k, ', '.join('"%s"' % esc(x) for x in v)) for k, v in sorted(d.items()))
    o += ['        /// <summary>Khu cấp → mẫu sát thủ (killer_mode.txt), đồng hành (killer_par_mode.txt), yêu quái kho báu (cangbaotu_monster_mode.txt), sát thủ đầu mục (killer_top_mode.txt)</summary>',
          '        public static readonly Dictionary<int, string[]> KILLER = new Dictionary<int, string[]> { %s };' % lvmap(km, 'KillerMode'),
          '        public static readonly Dictionary<int, string[]> KILLER_PAR = new Dictionary<int, string[]> { %s };' % lvmap(kp, 'KillerParMode'),
          '        public static readonly Dictionary<int, string[]> TREASURE_MOB = new Dictionary<int, string[]> { %s };' % lvmap(bm, 'MonsterMode'),
          '        public static readonly Dictionary<int, string[]> KILLER_TOP = new Dictionary<int, string[]> { %s };' % lvmap(kt, 'KillerTopMode'),
          '',
          '        /// <summary>Mẫu NPC: "mt&lt;hệ phái&gt;_g&lt;độ khó&gt;" thủ vệ, "_b&lt;độ khó&gt;" cao thủ mật thất; tên mẫu server cho Sát Thủ Đường, sát thủ, yêu quái</summary>',
          '        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>', '        {']
    for key, s in mobs.items():
        st = GY.stats(s, wx)
        pa, ma = s.get('phys_attack') or [0, 0], s.get('magic_attack') or [0, 0]
        if not isinstance(pa, list): pa = [pa, pa]
        if not isinstance(ma, list): ma = [ma, ma]
        f = ['Key = "%s"' % esc(key), 'Row = %d' % (s['row'] + 1), 'Kind = %d' % int(s.get('kind') or 0), 'Boss = %d' % int(s.get('boss') or 0),
             'Res = "%s"' % esc(s.get('res_type') or ''), 'Hp = %s' % GY.num(s.get('life') or 0),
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
        if md:
            f.append('Model = "%s"' % md[1])
            if md[2] != 1:
                f.append('Hk = %s' % GY.num(md[2]))
        o.append('            ["%s"] = new YvMob { %s },' % (esc(key), ', '.join(f)))
    up = []
    for ln in open(os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/uplevel.txt'), 'rb').read().split(b'\n')[1:]:
        c = ln.split(b'\t')
        if len(c) > 1 and c[0].strip().isdigit():
            up.append((int(c[0]), int(c[1].strip() or 0)))
    up = [v for k, v in sorted(up) if k <= 150]
    sur = [r['Text'].strip() for r in table('killer_surname')]
    fir = [r['Text'].strip() for r in table('killer_firstname')]
    o += ['        };',
          '        /// <summary>Kinh nghiệm lên cấp của JX2 chưa chuyển sinh theo cấp 1 tới 150 (settings/uplevel.txt cột 2; chỉ số 0 là cấp 1)</summary>',
          '        public static readonly double[] JX2_NEED = { %s };' % ', '.join(str(v) for v in up),
          '        /// <summary>Trang bị chưa giám định yêu quái kho báu rơi (cangbaotu_equip.txt Genre 0: mẫu Jx2Items "Detail_Particular")</summary>',
          '        public static readonly string[] TREASURE_EQUIP = { %s };' % ', '.join('"%s_%s"' % (r['Detail'].strip(), r['Particular'].strip()) for r in table('cangbaotu_equip') if r['Genre'].strip() == '0'),
          '        /// <summary>Họ, tên sát thủ (killer_surname.txt, killer_firstname.txt)</summary>',
          '        public static readonly string[] SURNAME = { %s };' % ', '.join('"%s"' % esc(x) for x in sur),
          '        public static readonly string[] FIRSTNAME = { %s };' % ', '.join('"%s"' % esc(x) for x in fir),
          '        /// <summary>Cấp của mẫu (cột cấp npcs.txt) theo khóa MOBS</summary>',
          '        public static readonly Dictionary<string, int> LVL = new Dictionary<string, int> { %s };' % ', '.join('["%s"] = %d' % (esc(k), int(s.get('level') or 1)) for k, s in mobs.items()),
          '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(o))
    nm = sum(1 for s in mobs.values() if models.get(s.get('res_type') or ''))
    print('mật thất %d, điểm sát thủ %d, kho báu %d, mẫu %d (có model %d)' % (len(rooms), len(kpos), len(tpos), len(mobs), nm))
    print('đã ghi', os.path.relpath(OUT, ROOT))


if __name__ == '__main__':
    main()
