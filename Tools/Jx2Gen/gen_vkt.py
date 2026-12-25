# Sinh Assets/Game/Core/Data/VanKiemTrungGen.cs cho phó bản Vạn Kiếm Trũng (docs/thiet-ke/van-kiem-trung.md; research/van-kiem-trung/vkt_rules.md):
#  - tọa độ server (ô 32 đơn vị thế giới) của map mẫu 6020 và map 500 Phượng Tường lấy từ settings/static_script/missions/cangjianshanzhuang/
#    (mission.lua, head.lua) và global/autoexec.lua, đổi ra ô sim bằng jx2world.cell_sim; điểm trên map 6020 giữ đúng tọa độ server (lưới của
#    map đó giữ mọi mảng có điểm server, jx2world.keep_islands, nên mật thất tách rời sân vẫn còn; chạy "jx2world.py geo 6020 --force" rồi
#    "jx2world.py link --batch 3" trước), điểm ở Phượng Tường kéo về ô đi được gần nhất; bốn trụ phong ấn là ô chặn nên giữ tọa độ thô;
#  - chỉ số các mẫu NPC của phó bản (bản Thường, catalog rules/npc/npcs.json, cùng luật gen_yenvan.py: script khởi tạo, ngũ hành, thọ thương);
#  - model từng mẫu đọc từ Tools/Jx2Gen/vkt_models.tsv do gen_npcs.py ghi.
# Chạy: python3 -I Tools/Jx2Gen/gen_vkt.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này để gắn model
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'VanKiemTrungGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'vkt_models.tsv')
MAP, TOWN = 6020, 500

# Điểm trên map 6020 (mission.lua, head.lua)
ENTRY = (1696, 3158)              # vào phó bản, đầu ải 1-3 (tFildPos)
STAGE4 = (1693, 3139)             # đầu ải 4
DEATH = (1760, 3232)              # mật thất (SetTempRevPos)
TRAN_LINH = (1760, 3234)          # Trận Linh (mẫu Ngô Nhân Hạnh)
GUIDE = (1689, 3149)              # Giang Biệt Hạc lúc chuẩn bị (NPC mở ải)
NDD, NNH = (1697, 3152), (1690, 3161)
ALLY_FIGHT = [(1676, 3153), (1684, 3148), (1690, 3139)]   # ba NPC phe ta chạy tới khi ải 1-3 bắt đầu (bản Thường)
FISH = [(1672, 3125), (1667, 3137), (1684, 3120), (1698, 3122), (1663, 3150)]   # năm điểm sinh quái đợt (fishPos)
GATHER = (1689, 3154)             # quái đợt, boss ải 1 chạy tới
BOSS1, BOSS2 = (1682, 3134), (1698, 3160)
DIEP = [(1688, 3166), (1701, 3149), (1700, 3163)]         # Thiên Kiếm, Địa Kiếm, Nhân Kiếm ra lần lượt
TRIO = (1686, 3151)               # bộ ba cùng ra, chỗ Diệp chạy tới
ST4_NNH, ST4_NDD, ST4_GBH = (1698, 3153), (1693, 3157), (1686, 3151)
MKN, MKN_GO, KIEM_MA, NNH_GO = (1699, 3164), (1698, 3160), (1679, 3139), (1682, 3143)
CHEST = (1699, 3163)              # rương qua ải (±5 ô thế giới), Kim Rương
EXIT_NDD = (1696, 3151)           # Nhậm Doanh Doanh sau ải 4 (rời phó bản)
SEALS = {'ung': (1704, 3145), 'long': (1679, 3170), 'phuong': (1704, 3195), 'ho': (1730, 3170)}   # trụ phong ấn: ô chặn, chỉ để vẽ
# Điểm trên map 500 (autoexec.lua new_task_npc_create2; mission.lua lúc rời)
HTQ, EXIT = (1699, 3059), (1706, 3060)

# Mẫu NPC (tên mẫu của npcs.txt, bản Thường); catalog đánh số dòng sớm hơn npcs.txt một dòng
NAMES = ['Thạch Nhân Quỹ Khổi Lỗi', 'Mộc Nhân Yêu', 'Hỏa Diễm Thạch Nhân Khổi Lỗi', 'Cơ Quan Bàn Long Trụ', 'Thiên Kiếm Diệp Phong',
         'Địa Kiếm Diệp Băng', 'Nhân Kiếm Diệp Mộng', 'Huyễn ảnh Kiếm Hồn', 'Vạn Kiếm Nhậm Doanh Doanh', 'Vạn Kiếm Nhậm Ngã Hành',
         'Vạn Kiếm Giang Biệt Hạc', 'Vạn Kiếm Binh Mã Dũng', 'Vạn Kiếm Binh Mã Dũng Xạ Thủ', 'Vạn Kiếm Binh Mã Thống Lĩnh',
         'Vạn Kiếm Thống Lĩnh phân thân', 'Vạn Kiếm Ma Kiếm Nô', 'Kiếm Ma Giang Biệt Hạc', 'Ngô Nhân Hạnh', 'Thần giáo Hắc Tổng Quản']


def server_points():
    """Mọi điểm server của phó bản trên map 6020 (trừ trụ phong ấn): jx2world.keep_islands giữ mọi mảng ô trống có các điểm này"""
    return [ENTRY, STAGE4, DEATH, TRAN_LINH, GUIDE, NDD, NNH, GATHER, BOSS1, BOSS2, TRIO, ST4_NNH, ST4_NDD, ST4_GBH, MKN, MKN_GO, KIEM_MA,
            NNH_GO, CHEST, EXIT_NDD] + ALLY_FIGHT + FISH + DIEP


def main():
    d, m, geo = GY.geo_of(MAP)
    raw = lambda p: W.cell_sim(geo, d['rect'], p[0], p[1])  # noqa: E731

    def spot(p):
        q = raw(p)
        if m.free(int(q[0]), int(q[1])):
            return (round(q[0], 2), round(q[1], 2))
        # Điểm nằm sát tháp giữa bệ (Nhân Kiếm, Ma Kiếm Nô) rơi vào ô chặn: lấy ô trống gần nhất trong 1,5 ô
        r = L.free_spot(m, q, set())
        if r is None or (r[0] - q[0]) ** 2 + (r[1] - q[1]) ** 2 > 2.25:
            sys.exit('điểm server %s rơi vào ô chặn (%.2f, %.2f) của lưới map %d' % (p, q[0], q[1], MAP))
        return r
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
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_vkt.py',
           '// Vạn Kiếm Trũng: tọa độ server của map mẫu 6020 và map 500 Phượng Tường (missions/cangjianshanzhuang, autoexec.lua) đổi ra ô sim',
           '// (jx2world.cell_sim; lưới 6020 giữ mọi mảng có điểm server nên mật thất còn), và chỉ số các mẫu NPC bản Thường (cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class VanKiemTrungGen', '    {',
           '        /// <summary>Map của phó bản (mẫu 6020) và thành có Hắc Tổng Quản (map 500 Phượng Tường)</summary>',
           '        public const string MAP = "jx6020", TOWN = "jx500";',
           '        /// <summary>Điểm vào, đầu ải 1-3 %s; đầu ải 4 %s; mật thất %s và Trận Linh %s</summary>' % (ENTRY, STAGE4, DEATH, TRAN_LINH),
           '        public static readonly double[] ENTRY = %s, STAGE4 = %s, DEATH = %s, TRAN_LINH = %s;' % (P(spot(ENTRY)), P(spot(STAGE4)), P(spot(DEATH)), P(spot(TRAN_LINH))),
           '        /// <summary>Giang Biệt Hạc (mở ải), Nhậm Doanh Doanh, Nhậm Ngã Hành lúc chuẩn bị; chỗ ba NPC phe ta chạy tới khi ải 1-3 bắt đầu</summary>',
           '        public static readonly double[] GUIDE = %s, NDD = %s, NNH = %s, ALLY_FIGHT = %s;' % (P(spot(GUIDE)), P(spot(NDD)), P(spot(NNH)), PL([spot(p) for p in ALLY_FIGHT])),
           '        /// <summary>Năm điểm sinh quái đợt (fishPos, từng cặp x, y), điểm tụ của quái đợt và boss ải 1</summary>',
           '        public static readonly double[] FISH = %s, GATHER = %s;' % (PL([spot(p) for p in FISH]), P(spot(GATHER))),
           '        /// <summary>Boss ải 1 (Thống Lĩnh), ải 2 (Bàn Long Trụ); ải 3 Thiên Kiếm, Địa Kiếm, Nhân Kiếm ra lần lượt (từng cặp), chỗ bộ ba cùng ra</summary>',
           '        public static readonly double[] BOSS1 = %s, BOSS2 = %s, DIEP = %s, TRIO = %s;' % (P(spot(BOSS1)), P(spot(BOSS2)), PL([spot(p) for p in DIEP]), P(spot(TRIO))),
           '        /// <summary>Ải 4: Nhậm Ngã Hành, Nhậm Doanh Doanh, Giang Biệt Hạc đầu ải; Ma Kiếm Nô ra và chạy tới; Kiếm Ma Giang Biệt Hạc; Nhậm Ngã Hành chạy tới</summary>',
           '        public static readonly double[] ST4_NNH = %s, ST4_NDD = %s, ST4_GBH = %s, MKN = %s, MKN_GO = %s, KIEM_MA = %s, NNH_GO = %s;' % (
               P(spot(ST4_NNH)), P(spot(ST4_NDD)), P(spot(ST4_GBH)), P(spot(MKN)), P(spot(MKN_GO)), P(spot(KIEM_MA)), P(spot(NNH_GO))),
           '        /// <summary>Tâm rương qua ải (rải ±5 ô thế giới), chỗ Kim Rương; Nhậm Doanh Doanh sau ải 4 (rời phó bản)</summary>',
           '        public static readonly double[] CHEST = %s, EXIT_NDD = %s;' % (P(spot(CHEST)), P(spot(EXIT_NDD))),
           '        /// <summary>Bốn trụ phong ấn (Ưng, Long, Phượng, Hổ; tọa độ thô, ô chặn): chỉ để vẽ cảnh phá ấn đầu mỗi ải</summary>',
           '        public static readonly double[] SEALS = %s;' % PL([(round(raw(p)[0], 2), round(raw(p)[1], 2)) for p in SEALS.values()]),
           '        /// <summary>Hắc Tổng Quản ở Phượng Tường %s và chỗ ra khi rời phó bản %s</summary>' % (HTQ, EXIT),
           '        public static readonly double[] HTQ = %s, EXIT = %s;' % (P(tspot(HTQ)), P(tspot(EXIT))),
           '        /// <summary>Mẫu NPC theo khóa (cột tên mẫu của npcs.txt, bản Thường)</summary>',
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
        md = models.get(s.get('res_type') or '')
        if md and md[0]:
            f.append('Model = "%s"' % md[0])
            if md[1] != 1:
                f.append('Hk = %s' % GY.num(md[1]))
        out.append('            ["%s"] = new YvMob { %s },' % (s['name'], ', '.join(f)))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('vào', spot(ENTRY), 'mật thất', spot(DEATH), 'Hắc Tổng Quản', tspot(HTQ))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
