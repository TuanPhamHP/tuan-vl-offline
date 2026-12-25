# Sinh Assets/Game/Core/Data/ThaiNhatThapGen.cs cho phó bản Thái Nhất Tháp (docs/thiet-ke/thai-nhat-thap.md; research/thai-nhat-thap/tnt_rules.md,
# tnt_spawns.tsv):
#  - tọa độ server (ô 32 đơn vị thế giới) của map mẫu 6075 lấy từ script/missions/taiyi/ (head.lua tPlayerPos, tNpcPos; stage/tstage0*.lua), và
#    của bốn thành có Tiên Phong Dương Tôn Bảo, Mộc Quế Anh (global/autoexec.lua dòng 2774 tới 2795), đổi ra ô sim bằng jx2world.cell_sim. Lưới 6075
#    giữ mọi mảng có điểm server (jx2world.keep_islands: khu vào, khu chết và sáu sân tách rời nhau, server dời người bằng SetPos); chạy
#    "jx2world.py geo 6075 --force" rồi "jx2world.py link --batch 3" trước. Điểm ở thành kéo về ô đi được gần nhất;
#  - bảy cụm bẫy ải 6 (\script\missions\taiyi\trap\head.lua, id client f2f3d0bc) lấy từ Jx2Data/work/geo/6075.json;
#  - chỉ số các mẫu NPC bản Anh Hùng (TYT_H…) và bản Thường (TYT_N…), catalog rules/npc/npcs.json, cùng luật gen_yenvan.py;
#  - model từng mẫu đọc từ Tools/Jx2Gen/tnt_models.tsv do gen_npcs.py ghi.
# Chạy: python3 -I Tools/Jx2Gen/gen_taiyi.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này để gắn model
import json
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'ThaiNhatThapGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'tnt_models.tsv')
MAP = 6075

# Điểm trên map 6075. Chỉ số ải 0 là khu chuẩn bị đầu (tStage00), ải 1 tới 6 như nStageId của script
ENTRY = (1320, 2853)                                  # vào phó bản (entryPos, tPlayerPos[0])
PREP0_MGY, PREP0_YZB = (1321, 2836), (1325, 2834)      # Mộc Quế Anh (mở ải 1), Dương Tôn Bảo ở khu chuẩn bị đầu
DEATH, JJG = (1420, 3137), (1416, 3120)                # khu chết (SetTempRevPos), Thanh Thanh Cô Nương
START = [None, (1452, 2909), (1617, 2915), (1629, 3191), (1212, 3491), (1449, 3538), (1645, 3506)]   # tPlayerPos[ải][1]
END = [None, (1460, 2864), (1640, 2871), (1630, 3192), (1248, 3450), (1449, 3473), (1663, 3487)]     # tPlayerPos[ải][2]
# Mộc Quế Anh, Dương Tôn Bảo đánh cùng (ải 1, 2, 4, 5, 6); ải 3 là Tiên Phong đứng ở khu chuẩn bị
ALLY_MGY = [None, (1453, 2908), (1611, 2915), (1638, 3189), (1224, 3472), (1443, 3529), (1649, 3495)]
ALLY_YZB = [None, (1446, 2904), (1618, 2919), (1632, 3183), (1229, 3478), (1454, 3529), (1654, 3502)]
END_MGY = [None, (1463, 2856), (1636, 2858), (1639, 3187), (1249, 3439), (1443, 3466), (1661, 3478)]  # Mộc Quế Anh ở khu kết thúc (sang ải kế)
END_YZB = [None, (1469, 2861), (1642, 2857), (1634, 3182), (1254, 3445), (1456, 3468), (1671, 3487)]
BOSS = [None, (1456, 2880), (1627, 2891), (1642, 3209), (1241, 3461), (1451, 3495), (1663, 3487)]     # ải 3 là Mộc Quế Anh bị mê hoặc
CHEST = [None, (1461, 2869), (1640, 2863), (1630, 3191), (1244, 3451), (1448, 3469), (1662, 3487)]   # chỗ rơi rương (±5 ô thế giới)
ST2_RODS = [(1621, 2875), (1604, 2897), (1619, 2915), (1639, 2921), (1659, 2898), (1659, 2898), (1637, 2876), (1629, 2892), (1650, 2888),
            (1600, 2910)]                                                     # Cột Thu Lôi (điểm 5, 6 trùng nhau như server)
ST3_YZB = (1612, 3182)                                                        # Dương Tôn Bảo bị mê hoặc
ST3_PUPPET = [(1631, 3191), (1629, 3182), (1640, 3196), (1624, 3189), (1639, 3189), (1617, 3182)]
ST3_MEIMO = [(1591, 3187), (1597, 3192), (1593, 3198), (1597, 3199), (1598, 3207), (1602, 3205), (1605, 3202), (1609, 3205), (1607, 3206),
             (1601, 3212), (1601, 3219), (1604, 3219), (1607, 3215), (1609, 3213), (1612, 3209), (1616, 3208), (1617, 3212), (1614, 3216),
             (1612, 3218), (1615, 3226), (1618, 3231), (1621, 3226), (1622, 3223), (1625, 3221), (1628, 3224), (1628, 3229), (1626, 3237),
             (1632, 3236), (1637, 3235), (1639, 3240), (1642, 3238), (1635, 3236)]   # Mị Ma (head.lua dòng 243 tới 254)
ST4_MUSH = [(1245, 3495), (1237, 3422), (1280, 3465), (1209, 3460), (1211, 3492), (1259, 3440), (1261, 3487), (1213, 3444)]   # tám chỗ nấm
ST5_CENTER = (1451, 3494)                                                     # giữa đài (đích của boss trước chiêu cuối)
# Bốn vòng tuần tra của Lưu Kim Phong Bạo (A, B, C, D ở bốn phía; E, F, G, H ở bốn góc trong): mỗi vòng bốn điểm theo thứ tự đi
ST5_PATROL = [[(1449, 3455), (1492, 3499), (1447, 3545), (1406, 3498)], [(1447, 3545), (1406, 3498), (1449, 3455), (1492, 3499)],
              [(1471, 3477), (1429, 3475), (1474, 3519), (1428, 3521)], [(1428, 3521), (1474, 3519), (1471, 3477), (1429, 3475)]]
ST6_CENTER, ST6_SHADOW = (1648, 3502), (1659, 3508)                           # chỗ boss bị dịch tới ở 35-65% máu, chỗ bóng mọc
ST6_FIRE = [(1648, 3477), (1657, 3485), (1670, 3495), (1679, 3502), (1672, 3516), (1660, 3526), (1640, 3537), (1633, 3529), (1622, 3519),
            (1610, 3511), (1622, 3492), (1636, 3477), (1640, 3492), (1632, 3504), (1634, 3516), (1650, 3523), (1622, 3500), (1623, 3507),
            (1630, 3485), (1645, 3514), (1628, 3498), (1673, 3474), (1674, 3497)]   # 23 chỗ Liệt Hỏa
TRAP_ID = 'f2f3d0bc'
# Bốn thành (autoexec.lua dòng 2777 tới 2786): Dương Tôn Bảo (bản Thường), Mộc Quế Anh (bản Anh Hùng), chỗ ra khi rời phó bản (tExitPos)
TOWNS = {350: ((1407, 2853), (1413, 2856), (1407, 2860)), 300: ((1807, 3349), (1803, 3353), (1805, 3362)),
         200: ((1378, 3063), (1372, 3068), (1383, 3069)), 100: ((1430, 2791), (1436, 2784), (1440, 2800))}

# Mẫu NPC (tên mẫu của npcs.txt); bản Anh Hùng rồi bản Thường; catalog đánh số dòng sớm hơn npcs.txt một dòng
NAMES = ['TYT_HyuxiuluoXY', 'TYT_HXYsuiying', 'TYT_HjingleiTYS', 'TYT_HyehuoTYS', 'TYT_HTYXS', 'TYT_HtaiyiYZB', 'TYT_HtaiyiMGY', 'TYT_Hkuilei',
         'TYT_Hmeimo', 'TYT_Hmeimoking', 'TYT_HBixie', 'TYT_HHHLJ', 'TYT_LJFB', 'TYT_HYLFH', 'TYT_HYLFHshadow', 'TYT_HSongsoul', 'TYT_TaiyiBSYZB',
         'TYT_TaiyiBSMGY', 'TYT_NyuxiuluoXY', 'TYT_NXYsuiying', 'TYT_NjingleiTYS', 'TYT_NyehuoTYS', 'TYT_NTYXS', 'TYT_NtaiyiYZB', 'TYT_NtaiyiMGY',
         'TYT_NBixie', 'TYT_NHHLJ', 'TYT_NYLFH', 'TYT_NSongsoul', 'TYT_HtaiyiFire', 'TYT_NtaiyiFire', 'TYT_HHLJsword', 'TYT_YLfire',
         'TYT_XianfengYZB', 'TYT_XianfengMGY', 'TYT_Jingjing', 'TYT_Bileizhen', 'TYT_BlackMogu', 'TYT_GrennMogu', 'TYT_RedMogu', 'TYT_BlueMogu']


def server_points():
    """Mọi điểm server của phó bản trên map 6075: jx2world.keep_islands giữ mọi mảng ô trống có các điểm này"""
    pts = [ENTRY, PREP0_MGY, PREP0_YZB, DEATH, JJG, ST3_YZB, ST5_CENTER, ST6_CENTER, ST6_SHADOW]
    for lst in (START, END, ALLY_MGY, ALLY_YZB, END_MGY, END_YZB, BOSS, CHEST):
        pts += [p for p in lst if p]
    pts += ST2_RODS + ST3_PUPPET + ST3_MEIMO + ST4_MUSH + ST6_FIRE
    for r in ST5_PATROL:
        pts += r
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
    for mid, (yzb, mgy, ex) in TOWNS.items():
        td, tm, tgeo = GY.geo_of(mid)
        tdist = L.bfs_dist(tm, int(td['enter'][0]), int(td['enter'][1])) if td.get('enter') else None
        ts = lambda p: GY.reach_spot(tm, tdist, W.cell_sim(tgeo, td['rect'], p[0], p[1]))  # noqa: E731
        towns[mid] = (ts(yzb), ts(mgy), ts(ex))
    traps = [t for t in d.get('traps') or [] if t['id'] == TRAP_ID]
    if len(traps) != 7:
        sys.exit('lưới 6075 có %d cụm bẫy %s, cần 7' % (len(traps), TRAP_ID))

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

    P = lambda p: '{ %s, %s }' % (GY.num(p[0]), GY.num(p[1]))  # noqa: E731
    PL = lambda lst: '{ %s }' % ', '.join('%s, %s' % (GY.num(q[0]), GY.num(q[1])) for q in lst)  # noqa: E731
    PS = lambda lst: 'new[] { %s }' % ', '.join('null' if p is None else 'new double[] %s' % P(spot(p)) for p in lst)  # noqa: E731
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_taiyi.py',
           '// Thái Nhất Tháp: tọa độ server của map mẫu 6075 (script/missions/taiyi) và bốn thành có Tiên Phong (autoexec.lua) đổi ra ô sim',
           '// (jx2world.cell_sim; lưới 6075 giữ mọi mảng có điểm server), bảy cụm bẫy ải 6, chỉ số các mẫu NPC (cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class ThaiNhatThapGen', '    {',
           '        /// <summary>Map của phó bản (mẫu 6075)</summary>',
           '        public const string MAP = "jx6075";',
           '        /// <summary>Điểm vào %s; Mộc Quế Anh, Dương Tôn Bảo ở khu chuẩn bị đầu; khu chết %s và Thanh Thanh Cô Nương %s</summary>' % (ENTRY, DEATH, JJG),
           '        public static readonly double[] ENTRY = %s, PREP0_MGY = %s, PREP0_YZB = %s, DEATH = %s, JJG = %s;' % (
               P(spot(ENTRY)), P(spot(PREP0_MGY)), P(spot(PREP0_YZB)), P(spot(DEATH)), P(spot(JJG))),
           '        /// <summary>Theo ải 1 tới 6 (chỉ số 0 trống): chỗ đứng đầu ải, khu kết thúc, Mộc Quế Anh và Dương Tôn Bảo đánh cùng (ải 3: Tiên Phong',
           '        /// đứng ở khu chuẩn bị), hai người ở khu kết thúc, boss (ải 3: Mộc Quế Anh bị mê hoặc), chỗ rơi rương</summary>',
           '        public static readonly double[][] START = %s, END = %s, ALLY_MGY = %s, ALLY_YZB = %s,' % (PS(START), PS(END), PS(ALLY_MGY), PS(ALLY_YZB)),
           '            END_MGY = %s, END_YZB = %s, BOSS = %s, CHEST = %s;' % (PS(END_MGY), PS(END_YZB), PS(BOSS), PS(CHEST)),
           '        /// <summary>Ải 2: mười Cột Thu Lôi (từng cặp x, y; điểm 5, 6 trùng như server)</summary>',
           '        public static readonly double[] ST2_RODS = %s;' % PL([spot(p) for p in ST2_RODS]),
           '        /// <summary>Ải 3: Dương Tôn Bảo bị mê hoặc; sáu chỗ Con Rối; 32 chỗ Mị Ma (bản Anh Hùng)</summary>',
           '        public static readonly double[] ST3_YZB = %s, ST3_PUPPET = %s, ST3_MEIMO = %s;' % (
               P(spot(ST3_YZB)), PL([spot(p) for p in ST3_PUPPET]), PL([spot(p) for p in ST3_MEIMO])),
           '        /// <summary>Ải 4: tám chỗ nấm</summary>',
           '        public static readonly double[] ST4_MUSH = %s;' % PL([spot(p) for p in ST4_MUSH]),
           '        /// <summary>Ải 5: giữa đài; bốn vòng tuần tra của Lưu Kim Phong Bạo, mỗi vòng bốn điểm theo thứ tự đi</summary>',
           '        public static readonly double[] ST5_CENTER = %s;' % P(spot(ST5_CENTER)),
           '        public static readonly double[][] ST5_PATROL = { %s };' % ', '.join('new double[] %s' % PL([spot(p) for p in r]) for r in ST5_PATROL),
           '        /// <summary>Ải 6: chỗ boss bị dịch tới ở 35-65%% máu, chỗ bóng mọc; 23 chỗ Liệt Hỏa; bảy cụm bẫy (tâm x, y, bán kính ô sim)</summary>',
           '        public static readonly double[] ST6_CENTER = %s, ST6_SHADOW = %s, ST6_FIRE = %s;' % (
               P(spot(ST6_CENTER)), P(spot(ST6_SHADOW)), PL([spot(p) for p in ST6_FIRE])),
           '        public static readonly double[] ST6_TRAP = { %s };' % ', '.join('%s, %s, %s' % (GY.num(t['x']), GY.num(t['y']), GY.num(round(min(t['ext'], math.sqrt(t['cells'] / math.pi)), 2))) for t in traps),
           '        /// <summary>Bốn thành (khóa map game): Dương Tôn Bảo (bản Thường), Mộc Quế Anh (bản Anh Hùng), chỗ ra khi rời phó bản (từng cặp x, y)</summary>',
           '        public static readonly Dictionary<string, double[]> TOWNS = new Dictionary<string, double[]>', '        {']
    for mid, (a, b, c) in towns.items():
        out.append('            ["jx%d"] = new double[] { %s, %s, %s, %s, %s, %s },' % (mid, GY.num(a[0]), GY.num(a[1]), GY.num(b[0]), GY.num(b[1]), GY.num(c[0]), GY.num(c[1])))
    out += ['        };',
            '        /// <summary>Mẫu NPC theo khóa (cột tên mẫu của npcs.txt; TYT_H… bản Anh Hùng, TYT_N… bản Thường)</summary>',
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
        f.append('Init = "%s"' % (s.get('init_script') or '').split('\\')[-1])
        f.append('MDef = %s' % GY.num(s.get('magic_defence') or 0)); f.append('MDefP = %s' % GY.num(s.get('magic_defence_pct') or 0))
        aura = GY.aura_of(s)
        if aura:
            f.append('Aura = %d' % aura)
        md = models.get(s.get('res_type') or '')
        if md and md[0]:
            f.append('Model = "%s"' % md[0])
            if md[1] != 1:
                f.append('Hk = %s' % GY.num(md[1]))
        out.append('            ["%s"] = new YvMob { %s },' % (s['name'], ', '.join(f)))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('vào', spot(ENTRY), 'khu chết', spot(DEATH), 'thành', towns)
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
