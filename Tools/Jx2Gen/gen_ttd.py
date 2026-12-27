# Sinh Assets/Game/Core/Data/ThongThienGen.cs cho phó bản Hồn Đoạn Thông Thiên Đỉnh (docs/thiet-ke/thong-thien-thai-hu.md):
#  - tọa độ server (ô 32 đơn vị thế giới) của map mẫu 6019 Thông Thiên Huyễn Cảnh lấy từ settings/static_script/missions/hunduantongtianding/
#    (head.lua tPos, tbResetPos, tFildPos, tStartPos, tTtdBoxAward; mission.lua) và Phượng Tường 500 (global/autoexec.lua new_ttd_npc_create,
#    msPosition.exitPos), đổi ra ô sim bằng jx2world.cell_sim. Lưới 6019 giữ mọi mảng có điểm server (SERVER_GRID); chạy
#    "jx2world.py geo 6019 --force" rồi "jx2world.py link --batch 3" trước;
#  - chỉ số các mẫu NPC (npcs.json, cùng luật gen_yenvan.py, gen_dhc.py);
#  - model từng mẫu đọc từ Tools/Jx2Gen/ttd_models.tsv do gen_npcs.py ghi.
# Chạy: python3 -I Tools/Jx2Gen/gen_ttd.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này để gắn model
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'ThongThienGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'ttd_models.tsv')
MAP, TOWN = 6019, 500
ENTRY = (1592, 3201)                     # msPosition.entryPos
DEATH, WRD = (1474, 2961), (1480, 2961)  # SetTempRevPos, Ngô Nhân Đạo
# Nhậm Doanh Doanh lúc chuẩn bị ải k (ải 1: tPos.qrs; ải k > 1: tQrsPos[k-1] của ttd_createQRS; ải ẩn 8 chung chỗ ải 7)
PREP = [(1608, 3197), (1664, 3115), (1615, 3007), (1597, 2963), (1577, 2937), (1556, 2779), (1621, 2692), (1621, 2692)]
START = [(1643, 3186), (1632, 3048), (1609, 2984), (1597, 2963), (1531, 2851), (1607, 2693), (1607, 2693), (1652, 2660)]   # tStartPos
FAIL = [(1592, 3201), (1674, 3141), (1627, 3033), (1592, 2952), (1592, 2952), (1531, 2802), (1615, 2690), (1615, 2690)]    # tFildPos
RESET = [(1674, 3141), (1627, 3033), (1592, 2952), (1597, 2963), (1556, 2779), (1615, 2690), (1615, 2690), (1652, 2660)]   # tbResetPos
CHEST = [(1672, 3124), (1620, 3007), (1603, 2969), (1588, 2946), (1547, 2788), (1611, 2698), (1643, 2661), (1643, 2661)]   # tTtdBoxAward
# Ải 1: 12 Thông Thiên Tử Vệ, 10 Thần Giáo Tinh Anh (năm màu, mỗi màu hai), Huyết Hầu Tiêu Dương đứng rồi đi tới
TYSS = [(1643, 3173), (1652, 3181), (1647, 3151), (1662, 3164), (1677, 3179), (1692, 3164), (1700, 3137), (1691, 3117), (1674, 3118), (1674, 3139),
        (1684, 3129), (1679, 3134)]
WLRS = [(1650, 3151), (1662, 3166), (1691, 3119), (1676, 3119), (1675, 3179), (1692, 3166), (1704, 3137), (1679, 3134), (1684, 3139), (1674, 3129)]
BOSS1_INIT, BOSS1 = (1664, 3108), (1679, 3134)
# Ải 2: Thất Sát, Phá Quân, Tham Lang; Sát Phá Lang; bốn chỗ Thất Sát nhảy tới
BOSS2 = [(1618, 3022), (1628, 3021), (1633, 3050)]
SPL = (1619, 3015)
QS_JUMP = [(1611, 3015), (1626, 3016), (1646, 3059), (1626, 3052)]
# Ải 3: Phục Mộng, 10 chỗ Ngạc Mộng Chi Hoa
BOSS5 = (1599, 2966)
FISH = [(1585, 2929), (1579, 2940), (1571, 2946), (1578, 2947), (1584, 2953), (1584, 2961), (1589, 2955), (1589, 2946), (1594, 2944), (1594, 2952)]
# Ải 4: Tất Yển ở tế đàn; năm chỗ Huyết Nhục Khổi Lỗi ra và chỗ cuối đường đi của chúng; tâm chiêu vùng 1635
ALTAR = (1588, 2949)
PUPPET = [(1535, 2972), (1579, 3016), (1611, 2989), (1593, 2915), (1637, 2957)]
PUPPET_GO = [(1577, 2947), (1585, 2953), (1587, 2950), (1594, 2943), (1590, 2944)]
AOE4 = (1586, 2947)
# Ải 5: Kiếm Ma Giang Biệt Hạc, chín Ma Kiếm (J1..J9), Lò luyện Tàng Kiếm; Nhậm Doanh Doanh bị trói ở cuối đường (tQrsMovePos[5]); chỗ cả đội sau ải
KIEMMA = (1533, 2820)
SWORDS = [(1515, 2810), (1526, 2798), (1537, 2805), (1552, 2815), (1557, 2839), (1550, 2853), (1539, 2850), (1531, 2862), (1515, 2847)]
LO = (1531, 2823)
QRS5 = (1528, 2826)
# Ải 6: Hắc Trưởng Lão, Bạch Trưởng Lão
BOSS6 = [(1617, 2679), (1632, 2695)]
# Ải 7, ải ẩn 8: Thông Thiên Lão Tổ, Tà Nhậm Ngã Hành (bị đặt ở 1614, 2698), Hướng Vấn Thiên, Nhậm Ngã Hành (ải 8); Nhậm Doanh Doanh (tQrsMovePos[7]);
# năm chỗ hoa hồng ra và chỗ chúng chạy tới
LAOTO, TA_NNH, HVT, NNH_B = (1656, 2646), (1614, 2698), (1648, 2645), (1656, 2654)
QRS7 = (1593, 2707)
ROSE = [(1603, 2709), (1596, 2709), (1592, 2720), (1600, 2732), (1606, 2720)]
ROSE_GO = (1647, 2656)
# Kết cục (stageFight9, 10): Nhậm Doanh Doanh, cả đội đứng
END_QRS, END_TEAM = (1647, 2656), (1651, 2659)
# Phượng Tường: Thánh Nữ Nhậm Doanh Doanh (autoexec.lua new_ttd_npc_create) và chỗ ra (msPosition.exitPos)
NPC_IN, NPC_OUT = (1742, 3039), (1736, 3043)

NAMES = ['Thông Thiên Nhậm Doanh Doanh', 'Thông Thiên Hướng Vấn Thiên', 'Ngô Nhân Đạo', 'Thông Thiên Tử Vệ', 'Thông Thiên Ma Vệ',
         'Nhật Nguyệt giáo đồ xanh', 'Nhật Nguyệt giáo đồ vàng', 'Nhật Nguyệt giáo đồ đỏ', 'Nhật Nguyệt giáo đồ trắng', 'Nhật Nguyệt giáo đồ đen',
         'Huyết Hầu Tiêu Dương', 'Thất Sát', 'Phá Quân', 'Tham Lang', 'Sát Phá Lang', 'Phục Mộng', 'Ngạc Mộng Chi Noãn', 'Tham Lam Chi Mộng',
         'Phẫn Nộ Chi Mộng', 'Si Mê Chi Mộng', 'Tất Yển', 'Thông Thiên Huyết Nhục Khổi Lỗi', 'Thông Thiên Huyết Ma Khổi Lỗi', 'Kiếm Ma Giang Biệt Hạc',
         'Bàn Xà', 'Tử Điện', 'Đoạn thủy', 'Triều Dương kiếm', 'Thạch Duyện kiếm', 'Độ Hồn kiếm', 'Hiên Viên kiếm', 'Truy Tình kiếm', 'Tàng Sát',
         'Lò nướng lớn', 'Hắc Trưởng Lão Tiêu Nguyệt', 'Bạch Trưởng Lão Tất Thiên', 'Thiên Sí Cổ', 'Minh Hàn Cổ', 'Thông Thiên Lão Tổ 7A',
         'Thông Thiên Nhậm Ngã Hành A', 'Thông Thiên Lão Tổ 7B', 'Thông Thiên Nhậm Ngã Hành B', 'Tật Đố Chi Huyết Tường Vi',
         'Tư Luyến Chi Phấn Mai Khôi ', 'Bảo rương Tài nguyên']


def server_points():
    """Mọi điểm server của phó bản trên map 6019: jx2world.keep_islands giữ mọi mảng có các điểm này"""
    return [ENTRY, DEATH, WRD, BOSS1_INIT, BOSS1, SPL, BOSS5, ALTAR, AOE4, KIEMMA, LO, QRS5, LAOTO, TA_NNH, HVT, NNH_B, QRS7, ROSE_GO, END_QRS,
            END_TEAM] + PREP + START + FAIL + RESET + CHEST + TYSS + WLRS + BOSS2 + QS_JUMP + FISH + PUPPET + PUPPET_GO + SWORDS + BOSS6 + ROSE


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
    # Sân ải 2 (thung lũng giữa 1611..1646, 3007..3059) gần như không có tranh nền nên lưới game chặn, ba boss rơi vào ba mảng rời: mọi điểm đánh
    # của ải 2 kéo về ô trống gần nhất trong mảng chứa điểm đầu ải 2 (tStartPos[2]) [Đ]
    n = m.n
    lab = [-1] * (n * n)
    for s0 in range(n * n):
        if m.g[s0] or lab[s0] >= 0:
            continue
        stack = [s0]; lab[s0] = s0
        while stack:
            k = stack.pop(); x, y = k % n, k // n
            for kk, ok in ((k + 1, x + 1 < n), (k - 1, x > 0), (k + n, y + 1 < n), (k - n, y > 0)):
                if ok and not m.g[kk] and lab[kk] < 0:
                    lab[kk] = s0; stack.append(kk)

    def spot_in(p, ref):
        q, r0 = raw(p), spot(ref, 5.0)
        want = lab[int(r0[1]) * n + int(r0[0])]
        best, bd = None, None
        for dy in range(-20, 21):
            for dx in range(-20, 21):
                x, y = int(q[0]) + dx, int(q[1]) + dy
                if 0 <= x < n and 0 <= y < n and lab[y * n + x] == want:
                    dd = (x + .5 - q[0]) ** 2 + (y + .5 - q[1]) ** 2
                    if bd is None or dd < bd:
                        best, bd = (x + .5, y + .5), dd
        if best is None:
            sys.exit('không tìm được ô trong mảng của %s cho điểm %s' % (ref, p))
        return best
    S2 = lambda lst: PL([spot_in(p, START[1]) for p in lst])  # noqa: E731
    # Danh sách theo ải: phần tử thứ k (0 là ải 1) thuộc ải 2 thì kéo về mảng ải 2
    SX = lambda lst, k: PL([spot_in(p, START[1]) if i == k else spot(p, 5.0) for i, p in enumerate(lst)])  # noqa: E731
    td, tm, tgeo = GY.geo_of(TOWN)
    tdist = L.bfs_dist(tm, int(td['enter'][0]), int(td['enter'][1])) if td.get('enter') else None
    tspot = lambda p: GY.reach_spot(tm, tdist, W.cell_sim(tgeo, td['rect'], p[0], p[1]))  # noqa: E731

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
    S = lambda lst: PL([spot(p) for p in lst])  # noqa: E731
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_ttd.py',
           '// Hồn Đoạn Thông Thiên Đỉnh: tọa độ server của map mẫu 6019 (settings/static_script/missions/hunduantongtianding) và Phượng Tường 500 đổi ra',
           '// ô sim (jx2world.cell_sim; lưới 6019 giữ mọi mảng có điểm server), và chỉ số các mẫu NPC (cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class ThongThienGen', '    {',
           '        public const string MAP = "jx6019", TOWN = "jx500";',
           '        /// <summary>Điểm vào; khu hồi sinh (SetTempRevPos) và Ngô Nhân Đạo</summary>',
           '        public static readonly double[] ENTRY = %s, DEATH = %s, WRD = %s;' % (P(spot(ENTRY)), P(spot(DEATH)), P(spot(WRD))),
           '        /// <summary>Theo ải 1..8 (từng cặp x, y): Nhậm Doanh Doanh lúc chuẩn bị, đầu ải, chỗ về khi thua, chỗ đặt lại sau khi qua ải, rương</summary>',
           '        public static readonly double[] PREP = %s, START = %s, FAIL = %s, RESET = %s, CHEST = %s;' % (SX(PREP, 2), SX(START, 1), SX(FAIL, 2), SX(RESET, 1), SX(CHEST, 1)),
           '        /// <summary>Ải 1: 12 Thông Thiên Tử Vệ, 10 Thần Giáo Tinh Anh (xanh, xanh, vàng, vàng, đỏ, đỏ, trắng, trắng, đen, đen), Huyết Hầu Tiêu Dương lúc đứng và chỗ đi tới</summary>',
           '        public static readonly double[] TYSS = %s, WLRS = %s, BOSS1_INIT = %s, BOSS1 = %s;' % (S(TYSS), S(WLRS), P(spot(BOSS1_INIT)), P(spot(BOSS1))),
           '        /// <summary>Ải 2: Thất Sát, Phá Quân, Tham Lang; Sát Phá Lang; bốn chỗ Thất Sát nhảy tới</summary>',
           '        public static readonly double[] BOSS2 = %s, SPL = %s, QS_JUMP = %s;' % (S2(BOSS2), S2([SPL]), S2(QS_JUMP)),
           '        /// <summary>Ải 3: Phục Mộng, mười chỗ Ngạc Mộng Chi Hoa</summary>',
           '        public static readonly double[] BOSS5 = %s, FISH = %s;' % (P(spot(BOSS5)), S(FISH)),
           '        /// <summary>Ải 4: tế đàn (Tất Yển), năm chỗ Huyết Nhục Khổi Lỗi ra và chỗ chúng đi tới, tâm chiêu vùng 1635</summary>',
           '        public static readonly double[] ALTAR = %s, PUPPET = %s, PUPPET_GO = %s, AOE4 = %s;' % (P(spot(ALTAR)), S(PUPPET), S(PUPPET_GO), P(spot(AOE4))),
           '        /// <summary>Ải 5: Kiếm Ma Giang Biệt Hạc, chín Ma Kiếm (Bàn Xà … Tàng Sát), Lò luyện Tàng Kiếm, Nhậm Doanh Doanh bị trói</summary>',
           '        public static readonly double[] KIEMMA = %s, SWORDS = %s, LO = %s, QRS5 = %s;' % (P(spot(KIEMMA)), S(SWORDS), P(spot(LO)), P(spot(QRS5))),
           '        /// <summary>Ải 6: Hắc Trưởng Lão, Bạch Trưởng Lão</summary>',
           '        public static readonly double[] BOSS6 = %s;' % S(BOSS6),
           '        /// <summary>Ải 7, 8: Thông Thiên Lão Tổ, Tà Nhậm Ngã Hành, Hướng Vấn Thiên, Nhậm Ngã Hành (ải 8), Nhậm Doanh Doanh; năm chỗ hoa hồng ra, chỗ chúng chạy tới</summary>',
           '        public static readonly double[] LAOTO = %s, TA_NNH = %s, HVT = %s, NNH_B = %s, QRS7 = %s, ROSE = %s, ROSE_GO = %s;' % (
               P(spot(LAOTO)), P(spot(TA_NNH)), P(spot(HVT)), P(spot(NNH_B)), P(spot(QRS7)), S(ROSE), P(spot(ROSE_GO))),
           '        /// <summary>Kết cục: Nhậm Doanh Doanh và chỗ cả đội đứng</summary>',
           '        public static readonly double[] END_QRS = %s, END_TEAM = %s;' % (P(spot(END_QRS)), P(spot(END_TEAM))),
           '        /// <summary>Thánh Nữ Nhậm Doanh Doanh ở Phượng Tường %s, chỗ ra %s</summary>' % (NPC_IN, NPC_OUT),
           '        public static readonly double[] NPC = %s, EXIT = %s;' % (P(tspot(NPC_IN)), P(tspot(NPC_OUT))),
           '        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>', '        {']
    for name in NAMES:
        s = by_name.get(name)
        if not s:
            sys.exit('thiếu mẫu %s trong catalog' % name)
        st = GY.stats(s, wx)
        pa, ma = s.get('phys_attack') or [0, 0], s.get('magic_attack') or [0, 0]
        key = s['name'].strip()
        f = ['Key = "%s"' % key, 'Row = %d' % (s['row'] + 1), 'Kind = %d' % int(s.get('kind') or 0), 'Boss = %d' % int(s.get('boss') or 0),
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
        out.append('            ["%s"] = new YvMob { %s },' % (key, ', '.join(f)))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('vào', spot(ENTRY), 'Nhậm Doanh Doanh', tspot(NPC_IN), 'mẫu', len(NAMES))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
