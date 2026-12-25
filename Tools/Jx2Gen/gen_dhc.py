# Sinh Assets/Game/Core/Data/DiaHuyenCungGen.cs cho phó bản Địa Huyền Cung (docs/thiet-ke/dia-huyen-cung.md; research/dia-huyen-cung/dhc_rules.md,
# dhc_spawns.tsv):
#  - tọa độ server của map mẫu 427 (script/missions/dixuangong/: mission.lua, stage/stage0.lua tới stagexx.lua) và Phượng Tường 500 (autoexec.lua
#    dòng 2729 tới 2732), đổi ra ô sim bằng jx2world.cell_sim. Lưới 427 giữ mọi mảng có điểm server (SERVER_GRID; lưới chung chỉ giữ mảng lớn nhất
#    không chứa phó bản), lưới 500 dựng với ngưỡng 3 để khu đông nối vào thành (jx2world.NEED3); chạy "jx2world.py geo 427 --force",
#    "jx2world.py geo 500 --force" rồi "jx2world.py link --batch 3" trước;
#  - chỉ số các mẫu NPC (npcs.json, cùng luật gen_yenvan.py; bốn chiêu đọc từ npcs.txt cho vòng sáng 1336 theo cấp);
#  - model từng mẫu đọc từ Tools/Jx2Gen/dhc_models.tsv do gen_npcs.py ghi.
# Chạy: python3 -I Tools/Jx2Gen/gen_dhc.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này để gắn model
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'DiaHuyenCungGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'dhc_models.tsv')
MAP, TOWN = 427, 500
ENTRY = (1625, 3277)
ST0_SCOUT, ST0_RUN = (1644, 3257), (1660, 3241)        # Lâu La Thám Tử, chỗ nó chạy tới
RESET = [(1644, 3257), (1644, 3257), (1674, 3234), (1721, 3168)]   # chỗ đặt lại theo ải 0, 1, 2, 3 (ải x, hậu trường như ải 3)
TRAP1, TRAP2 = ((1657, 3230), (1670, 3242)), ((1692, 3189), (1705, 3201))   # hai dải bẫy chéo (stage0.lua dòng 22 tới 32)
ST1_BOSS, ST1_GO = (1660, 3241), (1644, 3257)
ST1_EV = [(1648, 3244), (1660, 3254), (1634, 3271), (1629, 3266), (1634, 3271)]   # Thiên Quân, Vạn Mã, Nam Cung Vãn Vãn, Tử Quyên, Lâm Xung
ST1_LH, ST1_LNP = (1660, 3240), (1661, 3243)           # Liễu Hiên, Lưu Như Phong sau ải 1
ST2_BOSS = (1681, 3214)
ST2_TC = [(1682, 3209), (1692, 3218), (1674, 3218), (1683, 3228)]          # bốn Tuyền Cứ
ST2_RUN_FROM, ST2_RUN_TO = (1702, 3190), (1660, 3240)  # người chạy từ, tới
ST2_ICE = [(1662, 3217), (1670, 3205), (1693, 3232), (1685, 3239), (1679, 3213), (1686, 3223)]   # Hàn Băng Trận
ST2_FIRE = [(1670, 3205), (1693, 3232), (1693, 3207), (1671, 3231), (1682, 3217)]               # Liệt Hỏa Trận
ST2_LH, ST2_ALLY = (1653, 3248), (1649, 3251)          # Liễu Hiên, Võ Lâm Tinh Anh sau ải 2
ST3_BOSS, ST3_GO = (1723, 3170), (1732, 3160)          # Cung Chủ, chỗ đi tới khi đánh (cũng là chỗ 693 Cửu Long Hội Tụ)
STX = [(1732, 3160), (1731, 3171), (1723, 3163), (1724, 3179), (1716, 3170)]  # bản Thiên Kiêu: Cung Chủ, Pháp Sư, Ngục Tốt, hai Tinh Anh
SXX_SCOUT, SXX_BOSS = (1715, 3188), (1721, 3168)       # Thám Tử Tuần Tra (ô server chặn), Mộ Hậu Chủ Sứ
NPC_IN, NPC_OUT = (1778, 3097), (1780, 3102)            # Côn Lôn Phái Vân Hi Hòa, chỗ ra (Phượng Tường)

NAMES = ['Tuần La Lâu Địa', 'Thiên Âm Pháp Sư Địa', 'Thiên Quân Địa', 'Vạn Mã Địa', 'Nam Cung Vãn Vãn Địa', 'Nam Cung Tử Quyên Địa', 'Lâm Xung Địa',
         'Lưu Như Phong Địa', 'Liễu Hiên Địa', 'Thiên Âm Ngục Tốt Địa', 'Tuyền Cứ Địa'] + ['Giam Cầm Địa%d' % i for i in range(1, 11)] + \
        ['Võ Lâm Nhân Sĩ Địa%d' % i for i in range(1, 11)] + ['Giam Cầm Nhân Sĩ Địa%d' % i for i in range(1, 11)] + \
        ['Địa Huyền Cung Cung Chủ Địa', 'Cương Thi Địa1', 'Cương Thi Địa2', 'Cương Thi Địa3', 'Minh Giáo Thám Tự Địa', 'Người gỗ1',
         'Hồng Kỳ Tinh Địa', 'Hắc Kỳ Tinh Địa', 'Lam Kỳ Tinh Địa', 'Hoàng Kỳ Tinh Địa', 'Bạch Kỳ Tinh Địa', 'Hồng Kỳ Chủ Địa', 'Hắc Kỳ Chủ Địa',
         'Lam Kỳ Chủ Địa', 'Hoàng Kỳ Chủ Địa', 'Bạch Kỳ Chủ Địa', 'Lôi Thường Chủ Địa', 'Hỏa Đường Chủ Địa', 'Phong Đường Chủ Địa', 'Uyển Nhu Vân Địa',
         'Uyển Thanh Nhi Địa', 'Hàn Băng Trận Địa', 'Liệt Hỏa Trận Địa', 'KLyunxihe', 'tongbaoxiang', 'yinbaoxiang', 'jinbaoxiang', 'IBbaoxiang']


def line_pts(a, b):
    """Các ô server trên dải chéo từ a tới b (bẫy dựng theo từng ô, stage0.lua dòng 22 tới 32)"""
    n = max(abs(b[0] - a[0]), abs(b[1] - a[1]))
    return [(a[0] + round((b[0] - a[0]) * i / n), a[1] + round((b[1] - a[1]) * i / n)) for i in range(n + 1)]


def server_points():
    """Mọi điểm server của phó bản trên map 427: jx2world.keep_islands giữ mọi mảng có các điểm này"""
    return [ENTRY, ST0_SCOUT, ST0_RUN, ST1_BOSS, ST1_GO, ST1_LH, ST1_LNP, ST2_BOSS, ST2_RUN_FROM, ST2_RUN_TO, ST2_LH, ST2_ALLY, ST3_BOSS, ST3_GO,
            SXX_BOSS] + RESET + ST1_EV + ST2_TC + ST2_ICE + ST2_FIRE + STX + line_pts(*TRAP1) + line_pts(*TRAP2)


def main():
    d, m, geo = GY.geo_of(MAP)
    raw = lambda p: W.cell_sim(geo, d['rect'], p[0], p[1])  # noqa: E731

    def spot(p, far=1.5):
        q = raw(p)
        if m.free(int(q[0]), int(q[1])):
            return (round(q[0], 2), round(q[1], 2))
        r = L.free_spot(m, q, set())
        if r is None or (r[0] - q[0]) ** 2 + (r[1] - q[1]) ** 2 > far * far:
            sys.exit('điểm server %s rơi vào ô chặn (%.2f, %.2f) của lưới map %d' % (p, q[0], q[1], MAP))
        return r
    td, tm, tgeo = GY.geo_of(TOWN)
    tdist = L.bfs_dist(tm, int(td['enter'][0]), int(td['enter'][1])) if td.get('enter') else None
    tspot = lambda p: GY.reach_spot(tm, tdist, W.cell_sim(tgeo, td['rect'], p[0], p[1]))  # noqa: E731
    traps = [(round(raw(p)[0], 2), round(raw(p)[1], 2)) for p in line_pts(*TRAP1)], [(round(raw(p)[0], 2), round(raw(p)[1], 2)) for p in line_pts(*TRAP2)]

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
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_dhc.py',
           '// Địa Huyền Cung: tọa độ server của map mẫu 427 (script/missions/dixuangong) và Phượng Tường 500 đổi ra ô sim (jx2world.cell_sim; lưới 427 giữ',
           '// mọi mảng có điểm server), và chỉ số các mẫu NPC (cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class DiaHuyenCungGen', '    {',
           '        public const string MAP = "jx427", TOWN = "jx500";',
           '        /// <summary>Điểm vào; Lâu La Thám Tử và chỗ nó chạy tới; chỗ đặt lại theo ải 0, 1, 2, 3 (từng cặp)</summary>',
           '        public static readonly double[] ENTRY = %s, ST0_SCOUT = %s, ST0_RUN = %s, RESET = %s;' % (P(spot(ENTRY)), P(spot(ST0_SCOUT)), P(spot(ST0_RUN)), S(RESET)),
           '        /// <summary>Hai dải bẫy chéo (từng cặp ô sim)</summary>',
           '        public static readonly double[] TRAP1 = %s, TRAP2 = %s;' % (PL(traps[0]), PL(traps[1])),
           '        /// <summary>Ải 1: Pháp Sư, chỗ đi tới; năm NPC sự kiện (Thiên Quân, Vạn Mã, Nam Cung Vãn Vãn, Tử Quyên, Lâm Xung); Liễu Hiên, Lưu Như Phong</summary>',
           '        public static readonly double[] ST1_BOSS = %s, ST1_GO = %s, ST1_EV = %s, ST1_LH = %s, ST1_LNP = %s;' % (P(spot(ST1_BOSS)), P(spot(ST1_GO)), S(ST1_EV), P(spot(ST1_LH)), P(spot(ST1_LNP))),
           '        /// <summary>Ải 2: Ngục Tốt, bốn Tuyền Cứ, người chạy từ, tới; sáu chỗ Hàn Băng Trận, năm chỗ Liệt Hỏa Trận; Liễu Hiên, Võ Lâm Tinh Anh sau ải</summary>',
           '        public static readonly double[] ST2_BOSS = %s, ST2_TC = %s, ST2_RUN_FROM = %s, ST2_RUN_TO = %s, ST2_ICE = %s, ST2_FIRE = %s, ST2_LH = %s, ST2_ALLY = %s;' % (
               P(spot(ST2_BOSS)), S(ST2_TC), P(spot(ST2_RUN_FROM)), P(spot(ST2_RUN_TO)), S(ST2_ICE), S(ST2_FIRE), P(spot(ST2_LH)), P(spot(ST2_ALLY))),
           '        /// <summary>Ải 3: Cung Chủ, chỗ đi tới; bản Thiên Kiêu: Cung Chủ, Pháp Sư, Ngục Tốt, hai Tinh Anh; hậu trường: Thám Tử Tuần Tra, Mộ Hậu Chủ Sứ</summary>',
           '        public static readonly double[] ST3_BOSS = %s, ST3_GO = %s, STX = %s, SXX_SCOUT = %s, SXX_BOSS = %s;' % (P(spot(ST3_BOSS)), P(spot(ST3_GO)), S(STX), P(spot(SXX_SCOUT, 3)), P(spot(SXX_BOSS))),
           '        /// <summary>Côn Lôn Phái Vân Hi Hòa ở Phượng Tường %s, chỗ ra %s</summary>' % (NPC_IN, NPC_OUT),
           '        public static readonly double[] NPC = %s, EXIT = %s;' % (P(tspot(NPC_IN)), P(tspot(NPC_OUT))),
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
    print('vào', spot(ENTRY), 'Vân Hi Hòa', tspot(NPC_IN), 'mẫu', len(NAMES))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
