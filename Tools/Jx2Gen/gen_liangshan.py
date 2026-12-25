# Sinh Assets/Game/Core/Data/LuongSonGen.cs cho phó bản Lương Sơn Quần Hùng Hội (docs/thiet-ke/luong-son.md; research/luong-son/ls_rules.md):
#  - tọa độ ải 1 tới 4 đọc thẳng basePos, tRulePoses của script/missions/liangshan/stage/stage_*.lua (điểm = basePos + rule / (5; 2,5), như
#    stagebase.lua dòng 151 tới 158; 13 điểm POS_1..9, BOSS, WAIT_1, WAIT_2, PASS, ải 4 thêm bốn công tắc); ải 5, 6 và thành theo ls_spawns.tsv;
#    đổi ra ô sim bằng jx2world.cell_sim trên lưới hiện có của map 6007 (một mảng, mọi điểm đều đi được; điểm lệch dưới 1,5 ô kéo về ô trống);
#  - 18 nhóm boss (boss chính và hai hộ vệ liền sau ở npcs.txt), Bang chúng, thú săn, NPC chờ, trợ thủ, công tắc, cơ quan, hiệp sĩ ải ẩn, rương:
#    chỉ số bản npcs.json cùng luật gen_yenvan.py (script khởi tạo 3FBNPC.lua, ngũ hành, bốn chiêu đọc từ npcs.txt cho vòng sáng 1336);
#  - model từng mẫu đọc từ Tools/Jx2Gen/ls_models.tsv do gen_npcs.py ghi.
# Chạy: python3 -I Tools/Jx2Gen/gen_liangshan.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này để gắn model
import json
import math
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'LuongSonGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'ls_models.tsv')
STAGE_DIR = os.path.join(GY.SRV, 'script', 'missions', 'liangshan', 'stage')
MAP = 6007
ENTRY = (1630, 3262)                                   # EnterMsPos (liangshan.ini)
INI_BASE = {1: (1566, 3175), 2: (1560, 3067)}          # StageBasePos (liangshan.ini) của ải 1, 2
# Ải 5 (Thiên Kiêu, stage_5.lua): chỗ đứng, Đới Tông mở ải; bốn boss ở POS 2, 4, 6, 8 của ải 4; Đới Tông qua ải như ải 4
ST5_START, ST5_WAIT = (1650, 3130), (1645, 2966)
# Ải 6 Tụ Nghĩa Đường (stage_6.lua, basePos 1597, 2820): boss, Đới Tông, 18 tượng hảo hán theo id boss 1..18
ST6_BOSS, ST6_WAIT = (1597, 2840), (1613, 2860)
ST6_STATUE = [(1594, 2826), (1590.4, 2829.6), (1586.8, 2833.2), (1583.2, 2836.8), (1579.6, 2840.4), (1576, 2844), (1600, 2826), (1603.6, 2829.6),
              (1607.2, 2833.2), (1610.8, 2836.8), (1614.4, 2840.4), (1618, 2844), (1576.8, 2848.4), (1580.4, 2852), (1584, 2855.6), (1587.6, 2859.2),
              (1591.2, 2862.8), (1594.8, 2866.4)]
# Ba thành có Thần Hành Thái Bảo Đới Tông (autoexec.lua dòng 1877 tới 1888) và chỗ ra (LeaveMsPos)
TOWNS = {100: ((1368, 2873), (1364, 2880)), 200: ((1161, 2862), (1165, 2852)), 300: ((1967, 3537), (1967, 3548))}

# Mười bẫy của map (LS/trap/trap1.lua tới trap10.lua; id client là băm đường dẫn script, jx2world.jxhash): trap10 là đường tắt Tụ Nghĩa Đường
TRAP_IDS = {'7f51666a': 1, '7877c425': 2, '7515a2d0': 3, '7634008b': 4, '72eaef46': 5, '4f894df1': 6, '48af2bac': 7, '454db667': 8, '466c1412': 9,
            'bbd96e9a': 10}
TRAP10_BACK = (1645, 3170)                             # trap10.lua: ngoài ải 5 thì đưa về đây ("Không biết đường đi")
# 18 boss theo id của tmission.lua (dòng npcs.txt của boss chính; hai hộ vệ là hai dòng liền sau), nhóm theo BossStep
BOSS_ROWS = [1991, 1994, 1997, 2000, 2006, 2009, 2015, 2018, 2024, 2003, 2027, 2030, 2033, 2036, 2039, 2042, 2012, 2021]
BOSS_GROUP = [1, 1, 2, 2, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 5, 5, 5, 5]
# Mẫu khác theo dòng npcs.txt: Bang chúng bốn đường, thú săn ải 3, NPC chờ, trợ thủ, công tắc và cơ quan ải 4, hiệp sĩ ải ẩn, rương, Đới Tông
OTHER_ROWS = {'bang': [2057, 2058, 2059, 2060], 'thu': [1915, 1916, 1917, 1918], 'st1_wait': [2047, 2046], 'lo_tuan_nghia': [2052],
              'tro_thu': [2053, 2055, 2054, 2056], 'st3_wait': [2062, 2061], 'thang_long': [2067], 'co_quan': [2068, 2070, 2074, 2072],
              'cong_tac': [2069, 2071, 2075, 2073], 'hiep_si': [2079, 2078, 2077, 2076], 'nap_na': [2080], 'ruong_hieu_ung': [2048, 2049, 2050, 2051],
              'ruong': [2962, 2963, 2964, 2965], 'doi_tong': [2045], 'ruong_mo': [521]}


def stage_points(n):
    """13 điểm (ải 4: 17) của ải n từ basePos, tRulePoses của stage_n.lua"""
    src = open(os.path.join(STAGE_DIR, 'stage_%d.lua' % n), 'rb').read().decode('latin1')
    base = re.search(r'basePos\s*=\s*\{\s*([\d.]+)\s*,\s*([\d.]+)\s*\}', src)
    # Ải 1, 2 lấy basePos ở liangshan.ini (StageBasePos)
    bx, by = (float(base.group(1)), float(base.group(2))) if base else INI_BASE[n]
    body = re.search(r'tRulePoses\s*=\s*\{(.*?)\n\}', src, re.S).group(1)
    pts = []
    for m in re.finditer(r'\{\s*([^,{}]+?)\s*,\s*([^,{}]+?)\s*\}', body):
        rx = eval(m.group(1), {'__builtins__': {}}); ry = eval(m.group(2), {'__builtins__': {}})  # biểu thức số như (1578-1600)*5
        pts.append((bx + rx / 5.0, by + ry / 2.5))
    return pts


def server_points():
    """Mọi điểm server của phó bản trên map 6007 (lưới hiện có đã giữ đủ, hàm này để soi)"""
    pts = [ENTRY, ST5_START, ST5_WAIT, ST6_BOSS, ST6_WAIT] + ST6_STATUE
    for n in range(1, 5):
        pts += stage_points(n)
    return pts


def main():
    d, m, geo = GY.geo_of(MAP)
    raw = lambda p: W.cell_sim(geo, d['rect'], p[0], p[1])  # noqa: E731

    def spot(p):
        q = raw(p)
        if m.free(int(q[0]), int(q[1])):
            return (round(q[0], 2), round(q[1], 2))
        r = L.free_spot(m, q, set())
        if r is None or (r[0] - q[0]) ** 2 + (r[1] - q[1]) ** 2 > 2.25:
            sys.exit('điểm server %s rơi vào ô chặn (%.2f, %.2f) của lưới map %d' % (p, q[0], q[1], MAP))
        return r

    towns = {}
    for mid, (npc, ex) in TOWNS.items():
        td, tm, tgeo = GY.geo_of(mid)
        tdist = L.bfs_dist(tm, int(td['enter'][0]), int(td['enter'][1])) if td.get('enter') else None
        ts = lambda p: GY.reach_spot(tm, tdist, W.cell_sim(tgeo, td['rect'], p[0], p[1]))  # noqa: E731
        towns[mid] = (ts(npc), ts(ex))

    cat = json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npcs.json')))['npcs']
    by_row = {s['row'] + 1: s for s in cat}
    models = {}
    if os.path.exists(MODELS_TSV):
        for ln in open(MODELS_TSV, encoding='utf8'):
            if ln.startswith('#') or not ln.strip():
                continue
            c = ln.rstrip('\n').split('\t')
            models[c[0]] = (c[1], float(c[2] or 1))
    wx = {r['Tên mô phỏng']: r for r in json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npc_wuxing.json')))['rows']}

    P = lambda p: '{ %s, %s }' % (GY.num(p[0]), GY.num(p[1]))  # noqa: E731
    PL = lambda lst: '{ %s }' % ', '.join('%s, %s' % (GY.num(q[0]), GY.num(q[1])) for q in lst)  # noqa: E731
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_liangshan.py',
           '// Lương Sơn Quần Hùng Hội: tọa độ server của map mẫu 6007 (script/missions/liangshan, liangshan.ini) và ba thành có Đới Tông đổi ra ô sim',
           '// (jx2world.cell_sim), 18 nhóm boss cùng hộ vệ và mọi mẫu NPC của phó bản (chỉ số npcs.json, cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class LuongSonGen', '    {',
           '        /// <summary>Map của phó bản (mẫu 6007)</summary>',
           '        public const string MAP = "jx6007";',
           '        /// <summary>Điểm vào %s</summary>' % (ENTRY,),
           '        public static readonly double[] ENTRY = %s;' % P(spot(ENTRY)),
           '        /// <summary>Ải 1 tới 4 (chỉ số 0 trống): 13 điểm theo tRulePoses (từng cặp x, y): POS_1..9, BOSS, WAIT_1, WAIT_2, PASS; ải 4 thêm bốn công tắc</summary>',
           '        public static readonly double[][] POS = { null, %s };' % ', '.join('new double[] %s' % PL([spot(p) for p in stage_points(n)]) for n in range(1, 5)),
           '        /// <summary>Ải 5: chỗ đứng, Đới Tông mở ải (bốn boss ở POS 2, 4, 6, 8 của ải 4)</summary>',
           '        public static readonly double[] ST5_START = %s, ST5_WAIT = %s;' % (P(spot(ST5_START)), P(spot(ST5_WAIT))),
           '        /// <summary>Ải 6 Tụ Nghĩa Đường: boss, Đới Tông, 18 tượng hảo hán theo id boss (từng cặp)</summary>',
           '        public static readonly double[] ST6_BOSS = %s, ST6_WAIT = %s, ST6_STATUE = %s;' % (P(spot(ST6_BOSS)), P(spot(ST6_WAIT)), PL([spot(p) for p in ST6_STATUE])),
           '        /// <summary>Mười bẫy (số bẫy, tâm x, y, bán kính ô sim: nhỏ hơn giữa tầm xa nhất và bán kính hình tròn cùng số ô); chỗ trap10 đưa về</summary>',
           '        public static readonly double[] TRAPS = { %s };' % ', '.join('%d, %s, %s, %s' % (TRAP_IDS[t['id']], GY.num(t['x']), GY.num(t['y']), GY.num(round(max(1.0, min(t['ext'], math.sqrt(t['cells'] / math.pi))), 2))) for t in d.get('traps') or [] if t['id'] in TRAP_IDS),
           '        public static readonly double[] TRAP10_BACK = %s;' % P(spot(TRAP10_BACK)),
        '        /// <summary>Ba thành (khóa map game): Đới Tông, chỗ ra (x, y, x, y)</summary>',
           '        public static readonly Dictionary<string, double[]> TOWNS = new Dictionary<string, double[]>', '        {']
    for mid, (a, b) in towns.items():
        out.append('            ["jx%d"] = new double[] { %s, %s, %s, %s },' % (mid, GY.num(a[0]), GY.num(a[1]), GY.num(b[0]), GY.num(b[1])))
    out += ['        };',
            '        /// <summary>18 boss theo id 1..18 (chỉ số 0 trống): khóa mẫu của boss chính, nhóm BossStep; hộ vệ là hai mẫu GUARD[id]</summary>',
            '        public static readonly string[] BOSS = { null, %s };' % ', '.join('"%s"' % by_row[r]['name'] for r in BOSS_ROWS),
            '        public static readonly int[] BOSS_GROUP = { 0, %s };' % ', '.join(str(g) for g in BOSS_GROUP),
            '        public static readonly string[][] GUARD = { null, %s };' % ', '.join('new[] { "%s", "%s" }' % (by_row[r + 1]['name'], by_row[r + 2]['name']) for r in BOSS_ROWS),
            '        /// <summary>Mẫu khác theo nhóm (khóa MOBS)</summary>',
            '        public static readonly Dictionary<string, string[]> SETS = new Dictionary<string, string[]>', '        {']
    for k, rows in OTHER_ROWS.items():
        out.append('            ["%s"] = new[] { %s },' % (k, ', '.join('"%s"' % by_row[r]['name'] for r in rows)))
    out += ['        };',
            '        /// <summary>Mẫu NPC theo khóa (cột tên mẫu của npcs.txt)</summary>',
            '        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>', '        {']
    rows = []
    for r in BOSS_ROWS:
        rows += [r, r + 1, r + 2]
    for lst in OTHER_ROWS.values():
        rows += lst
    seen = set()
    for row in rows:
        s = by_row[row]
        if s['name'] in seen:
            continue
        seen.add(s['name'])
        st = GY.stats(s, wx)
        pa, ma = s.get('phys_attack') or [0, 0], s.get('magic_attack') or [0, 0]
        f = ['Key = "%s"' % s['name'], 'Row = %d' % row, 'Kind = %d' % int(s.get('kind') or 0), 'Boss = %d' % int(s.get('boss') or 0),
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
        f.append('Init = "%s"' % (s.get('init_script') or '').split('\\')[-1])
        f.append('MDef = %s' % GY.num(s.get('magic_defence') or 0)); f.append('MDefP = %s' % GY.num(s.get('magic_defence_pct') or 0))
        aura = GY.aura_of(s)
        if aura:
            f.append('Aura = %d' % aura)
        md = models.get(s.get('res_type') or '')
        # Lỗ Tuần Nghĩa (res 宋江): bản \image\passby\082 có lưới mà thiếu chất liệu, hoạt cảnh; dùng model Tống Giang [Đ]
        if (not md or not md[0]) and s.get('res_type') == '宋江':
            md = models.get('及时雨宋江')
        if md and md[0]:
            f.append('Model = "%s"' % md[0])
            if md[1] != 1:
                f.append('Hk = %s' % GY.num(md[1]))
        out.append('            ["%s"] = new YvMob { %s },' % (s['name'], ', '.join(f)))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('vào', spot(ENTRY), 'thành', towns, 'mẫu', len(seen))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
