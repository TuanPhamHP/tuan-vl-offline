# Sinh Assets/Game/Core/Data/YenVanGen.cs cho phó bản Kiếm Đãng Yến Vân (docs/thiet-ke/kiem-dang-yen-van.md, vòng A1):
#  - tọa độ server (ô 32 đơn vị thế giới) của map mẫu 8013 Trụy Long Sơn và map 300 Thành Đô, lấy từ script/missions/jiandangyanyun/
#    (head.lua: tNpcPos, tPlayerPos, tTrapResetPos, tTrapPoints, tDeathPos; mission.lua: entryPos, exitPos; global/autoexec.lua: AddJDYYNpc),
#    đổi ra ô sim bằng jx2world.cell_sim, điểm trên map 8013 giữ đúng tọa độ server (lưới của map đó giữ mọi mảng có điểm server,
#    jx2world.keep_islands, nên chạy "jx2world.py geo 8013 --force" rồi "jx2world.py link --batch 3" trước), điểm ở Thành Đô kéo về ô đi
#    được gần nhất, bẫy giữ nguyên;
#  - chỉ số các mẫu NPC của phó bản (dòng 3165 tới 3225 của settings/npcs.txt, bản giải ở catalog/rules/npc/npcs.json), cộng bạo kích,
#    Phá Địch, Vô Cụ của script khởi tạo, công thủ ngũ hành của npc_wuxing.txt và thọ thương, cùng luật với gen_npcs.py;
#  - model của từng mẫu (Look.Model, tỉ lệ dáng) đọc từ Tools/Jx2Gen/yenvan_models.tsv do gen_npcs.py ghi (vòng A5).
# Chạy: python3 -I Tools/Jx2Gen/gen_yenvan.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này để gắn model
import json
import os
import re
import sys
import unicodedata

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
sys.path.insert(0, os.path.join(os.path.expanduser('~/personal/jx2-assets'), 'tools/map'))
from jxmap import tcvn3  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'YenVanGen.cs')
JX = os.path.expanduser('~/personal/jx2-assets')
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')

# ---------- Tọa độ server (head.lua, mission.lua, autoexec.lua) ----------
MAP, TOWN = 8013, 300
ENTRY = (1562, 3264)            # mission.lua msPosition.entryPos
DEATH = (1695, 3250)            # head.lua tDeathPos: chỗ hồi sinh ở khu chết
EXIT = (1798, 3556)             # mission.lua msPosition.exitPos (map 300)
LAC_PHI = (1792, 3565)          # global/autoexec.lua AddJDYYNpc (map 300)
ZONE = [(1580, 3317), (1563, 3409), (1614, 3510), (1676, 3577), (1707, 3680), (1707, 3680)]   # tPlayerPos 01..06
NPC = {                         # tNpcPos: khóa nhân vật (head.lua tNpcs) và pha ("01_1" chuẩn bị ải 1, "0x_2_2" chiến đấu)
    'qy:01_1': (1580, 3319), 'smr:01_1': (1553, 3255), 'zr:01_2_2': (1586, 3336), 'zr:06_2_2': (1692, 3699),
    'tny:02_1': (1559, 3415), 'yy:02_2_2': (1557, 3431), 'yy:06_2_2': (1695, 3712),
    'lwq:03_1': (1629, 3529), 'syy:03_2_2': (1617, 3543), 'syy:06_2_2': (1702, 3706), 'shx:03_2_2': (1628, 3530), 'shx:06_2_2': (1706, 3720),
    'fj:03_2_2': (1629, 3510), 'fj:06_2_2': (1695, 3712), 'smmf:04_1': (1679, 3576), 'sl:04_1': (1692, 3591), 'sl:06_2_2': (1705, 3727),
    'tbh:04_2_2': (1679, 3625), 'tbh:06_2_2': (1698, 3706), 'lf:05_1': (1708, 3681), 'lf:06_1': (1708, 3681), 'lf:05_2_3': (1708, 3681),
    'hy:05_2_1': (1696, 3700), 'hy:05_2_2': (1696, 3700), 'hy:05_2_3': (1696, 3700), 'hy:06_2_2': (1703, 3712), 'jjg:0': (1706, 3245),
}
# Người thần bí đi qua năm điểm trước khi biến mất (tstage01.lua, cảnh mở ải 1)
SMR_PATH = [(1565, 3277), (1573, 3291), (1576, 3301), (1581, 3306), (1585, 3304)]  # g_NpcAI:setWayPoint
# Điểm cố định của kịch bản từng ải (stage/tstage0x.lua, MkDataTable của pha chiến đấu): khóa "<ải>:<bảng>"
STAGE_DIR = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/script/missions/jiandangyanyun/stage')
POINT_TABLES = {1: {'tPoints_BZH': 'BZH', 'tPoints_YHCS': 'YHCS'}, 2: {'tPoints_HG': 'HG', 'tPoints_CH': 'CH', 'tPoints_HY': 'HY'},
                3: {'tPoints_HY': 'HY'}, 4: {'tPoints_BYJ': 'BYJ'}, 5: {'tPoints_Followers': 'FOL', 'tPoint_JP': 'JP', 'tNpcList_XM': 'XM'}}
EXTRA_POINTS = {'1:CENTER': [(1588, 3336)]}      # tstage01.lua YuHuoChongSheng: SetNpcPos(nZrIdx, 1588, 3336)


def stage_points():
    """Bảng điểm của từng ải và tên mẫu của bảng bản sao thủ tọa (ải 5); đọc thẳng script server (GBK lẫn TCVN3, chỉ cần số và chữ không dấu)"""
    out, xm = {}, []
    for st, tabs in POINT_TABLES.items():
        f = os.path.join(STAGE_DIR, 'tstage%02d.lua' % st)
        t = re.sub(r'--[^\n]*', '', open(f, 'rb').read().decode('latin1'))
        for name, key in tabs.items():
            m = re.search(r'self\.%s\s*=\s*\{' % name, t)
            if not m:
                sys.exit('thiếu bảng %s ở ải %d' % (name, st))
            i, depth = m.end(), 1
            while depth:
                depth += {'{': 1, '}': -1}.get(t[i], 0); i += 1
            body = t[m.end():i - 1]
            out['%d:%s' % (st, key)] = [(int(a), int(b)) for a, b in re.findall(r'\{\s*(\d{4})\s*,\s*(\d{4})\s*\}', body)]
            if key == 'XM':
                xm = [unicodedata.normalize('NFC', tcvn3(n.encode('latin1'))) for n in re.findall(r'\{\s*"([^"]+)"\s*,', body)]
    out.update(EXTRA_POINTS)
    return out, xm


TRAP_RESET = {1: (1587, 3336), 2: (1562, 3430), 3: (1629, 3530), 4: (1689, 3589), 5: (1705, 3713), 6: (1705, 3713)}
TRAP = {                        # tTrapPoints: mỗi bẫy là một đoạn thẳng chặn lối ra vào khu
    1: [((1565, 3399), (1576, 3385)), ((1570, 3281), (1574, 3309)), ((1582, 3301), (1565, 3285))],
    2: [((1589, 3471), (1606, 3494)), ((1565, 3399), (1576, 3385))],
    3: [((1652, 3566), (1669, 3563)), ((1589, 3471), (1606, 3494))],
    4: [((1712, 3667), (1724, 3652)), ((1666, 3604), (1678, 3637)), ((1727, 3608), (1708, 3634)), ((1652, 3566), (1669, 3563))],
    5: [((1718, 3650), (1714, 3678)), ((1709, 3671), (1724, 3652))],
    6: [((1718, 3650), (1714, 3678)), ((1709, 3671), (1724, 3652))],
}

# ---------- Chỉ số mẫu NPC (cùng luật gen_npcs.py) ----------
ROWS = [1185] + list(range(3165, 3226)) + [3242]    # 1185 Kim Bài (tstage05.lua), 3242 Hỏa Thần Chi Ảnh (tstage01.lua)
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'yenvan_models.tsv')
WX_COLS = (('Công-Kim', 'Công-Mộc', 'Công-Thủy', 'Công-Hỏa', 'Công-Thổ'), ('Phòng-Kim', 'Phòng-Mộc', 'Phòng-Thủy', 'Phòng-Hỏa', 'Phòng-Thổ'))
INIT_KEYS = {'state_critical_point_increase': 'CritPt', 'state_critical_damage_increase': 'CritDmg', 'state_def_critical_point_increase': 'AntiCrit',
             'state_def_critical_damage_increase': 'AntiCritD', 'state_destiny_attack_point_add': 'PhaDich', 'state_destiny_armor_point_add': 'VoCu'}
FAST_REC = {635: (50, 100, 20), 619: (5, 100, 20), 860: (100, 100, 1)}


def npc_init(path):
    if not path:
        return {}
    f = os.path.join(SRV, path.replace('\\', '/').lstrip('/'))
    out = {}
    if os.path.exists(f):
        for ln in open(f, encoding='gbk', errors='replace'):
            m = re.search(r'\{\s*"(state_[a-z_]+)"\s*,\s*(-?\d+)', ln.split('--')[0])
            if m:
                out[m.group(1)] = out.get(m.group(1), 0) + int(m.group(2))
    return out


def stats(s, wx):
    r = {'CritPt': float(s.get('crit') or 0), 'CritDmg': float(s.get('crit_damage') or 0), 'AntiCrit': float(s.get('anti_crit') or 0),
         'AntiCritD': float(s.get('anti_crit_damage') or 0), 'PhaDich': 0.0, 'VoCu': 0.0}
    for k, v in npc_init(s.get('init_script')).items():
        if k in INIT_KEYS:
            r[INIT_KEYS[k]] += v
    fr = 0.0
    for i in (1, 2, 3, 4):
        try:
            sk = int(s.get('skill%d' % i))
        except (TypeError, ValueError):
            continue
        if sk in FAST_REC:
            lo, hi, mx = FAST_REC[sk]; lv = int(s.get('skill%d_level' % i) or 1)
            fr = max(fr, lo + (hi - lo) * (min(mx, lv) - 1) / max(1, mx - 1))
    r['Recover'] = 17.0 if s.get('recover_time') is None else float(s['recover_time'])
    r['FastRec'] = round(fr, 2)
    w = wx.get(s['name'])
    r['EleAtk'] = [float(w.get(c) or 0) for c in WX_COLS[0]] if w else None
    r['EleDef'] = [float(w.get(c) or 0) for c in WX_COLS[1]] if w else None
    return r


def num(v):
    v = float(v)
    return str(int(v)) if v == int(v) else ('%.2f' % v).rstrip('0').rstrip('.')


def reach_spot(m, dist, at):
    """Ô đi được, đi tới được từ điểm vào (dist >= 0 khi có), gần (x, y) nhất"""
    cx, cy = int(at[0]), int(at[1])
    best, bd = None, None
    for r in range(0, 40):
        if best is not None and (r - 1.5) ** 2 > bd:
            break
        for j in range(cy - r, cy + r + 1):
            for i in (range(cx - r, cx + r + 1) if j in (cy - r, cy + r) else (cx - r, cx + r)):
                if not m.free(i, j) or (dist is not None and dist[j * m.n + i] < 0):
                    continue
                d = (i + .5 - at[0]) ** 2 + (j + .5 - at[1]) ** 2
                if bd is None or d < bd:
                    bd, best = d, (i + .5, j + .5)
    return best


def server_points():
    """
    Mọi điểm server của phó bản trên map 8013 (ô 32 đơn vị thế giới): điểm vào, khu chết, chỗ đứng đầu khu, NPC và boss, đường đi của
    người thần bí, chỗ về giữa khu khi giẫm bẫy, điểm kịch bản từng ải. jx2world.keep_islands giữ mọi mảng ô trống có các điểm này
    """
    pts = [ENTRY, DEATH] + list(ZONE) + list(NPC.values()) + list(SMR_PATH) + list(TRAP_RESET.values())
    for lst in stage_points()[0].values():
        pts += lst
    return pts


_NPC_ROWS = None


def npc_skills(row):
    """Bốn chiêu (id, cấp, tỉ lệ) của dòng row của settings/npcs.txt (cột 26 tới 37; catalog chỉ ghi hai chiêu đầu)"""
    global _NPC_ROWS
    if _NPC_ROWS is None:
        _NPC_ROWS = open(os.path.join(SRV, 'settings', 'npcs.txt'), 'rb').read().split(b'\n')
    c = _NPC_ROWS[row - 1].split(b'\t') if 0 < row <= len(_NPC_ROWS) else []
    out = []
    for i in range(4):
        v = [c[25 + i * 3 + k].strip() if 25 + i * 3 + k < len(c) else b'' for k in range(3)]
        if v[0].isdigit():
            out.append((int(v[0]), int(v[1]) if v[1].isdigit() else 1, int(v[2]) if v[2].isdigit() else 0))
    return out


def aura_of(s):
    """Cấp chiêu 1336 (NPC vòng sáng duy trì) trong bốn chiêu của mẫu ở npcs.txt (dòng = row của catalog + 1); 0 là không có"""
    for sid, lv, _ in npc_skills(s['row'] + 1):
        if sid == 1336:
            return lv
    return 0


def geo_of(mid):
    d = W.jload(os.path.join(W.WORK, 'geo', '%d.json' % mid))
    return d, L.Map(d), W.Geo(d['pw'], d['ph'])


def main():
    d, m, geo = geo_of(MAP)
    # Chủ dự án chốt đánh ở giữa khu như server: điểm trên map 8013 giữ đúng tọa độ server (chỉ đổi cell_sim), lưới giữ mọi mảng có điểm
    # server (jx2world.keep_islands); điểm rơi vào ô chặn thì dừng để soi lại lưới
    raw = lambda p: W.cell_sim(geo, d['rect'], p[0], p[1])  # noqa: E731
    def spot(p):
        q = raw(p)
        if not m.free(int(q[0]), int(q[1])):
            sys.exit('điểm server %s rơi vào ô chặn (%.2f, %.2f) của lưới map %d' % (p, q[0], q[1], MAP))
        return (round(q[0], 2), round(q[1], 2))
    e0 = spot(ENTRY)
    td, tm, tgeo = geo_of(TOWN)
    tdist = L.bfs_dist(tm, int(td['enter'][0]), int(td['enter'][1])) if td.get('enter') else None
    tspot = lambda p: reach_spot(tm, tdist, W.cell_sim(tgeo, td['rect'], p[0], p[1]))  # noqa: E731

    srv = {s['row']: s for s in json.load(open(os.path.join(JX, 'catalog/rules/npc/npcs.json')))['npcs']}
    models = {}
    if os.path.exists(MODELS_TSV):
        for ln in open(MODELS_TSV, encoding='utf8'):
            if ln.startswith('#') or not ln.strip():
                continue
            c = ln.rstrip('\n').split('\t')
            models[c[0]] = (c[1], float(c[2] or 1))
    wx = {r['Tên mô phỏng']: r for r in json.load(open(os.path.join(JX, 'catalog/rules/npc/npc_wuxing.json')))['rows']}

    P = lambda p: '{ %s, %s }' % (num(p[0]), num(p[1]))  # noqa: E731
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_yenvan.py',
           '// Kiếm Đãng Yến Vân: tọa độ server của map mẫu 8013 Trụy Long Sơn và map 300 Thành Đô (script/missions/jiandangyanyun/) đổi ra ô sim',
           '// (jx2world.cell_sim, đúng tọa độ server; lưới giữ mọi mảng có điểm server, jx2world.keep_islands), và chỉ số các mẫu NPC của phó bản',
           '// (settings/npcs.txt dòng 3165 tới 3225, script khởi tạo, npc_wuxing.txt; cùng luật gen_npcs.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    /// <summary>',
           '    /// Một mẫu NPC của Kiếm Đãng Yến Vân theo npcs.txt server: khóa (cột tên mẫu), dòng, kiểu (0 người đánh được, 6 vật, NPC), loại boss',
           '    /// (2 boss, 1 quái gọi), sinh lực, công min max, phòng thủ điểm và phần trăm, né, chính xác, bạo kích, bạo thương, chống bạo kích,',
           '    /// chống bạo thương, Phá Địch, Vô Cụ, tốc chạy, thọ thương (khung) và giảm thời gian trúng thương (%), hệ công và hệ thủ (0 vô, 1',
           '    /// Kim … 5 Thổ của server), điểm công thủ ngũ hành, kiểu hiển thị (res_type, khóa model của client), script khởi tạo',
           '    /// </summary>',
           '    public sealed class YvMob',
           '    {',
           '        public string Key, Res, Init; public int Row, Kind, Boss, AtkSeries, DefSeries;',
           '        public double Hp, AtkMin, AtkMax, Def, DefP, Dodge, Acc, CritPt, CritDmg, AntiCrit, AntiCritD, PhaDich, VoCu, Spd, Recover, FastRec;',
           '        public double[] EleAtk, EleDef;',
           '        /// <summary>Look.Model của kiểu hiển thị (null khi chưa có model) và tỉ lệ dáng theo độ cao tên của client (Tools/Jx2Gen/yenvan_models.tsv)</summary>',
           '        public string Model; public double Hk = 1;',
           '        /// <summary>Thủ nội công (điểm, %%) của mẫu; chỉ ThaiNhatThapGen ghi (ải 3 có hai boss miễn nhiễm chéo), Kiếm Đãng, Vạn Kiếm Trũng dùng thủ ngoại</summary>',
           '        public double MDef, MDefP;',
           '        /// <summary>Cấp vòng sáng 1336 "NPC vòng sáng duy trì" của mẫu (chiêu 2 của npcs.txt; cấp 12 tỏa Boss tiêu phòng 1425), 0 là không có</summary>',
           '        public int Aura;',
           '    }', '',
           '    public static class YenVanGen', '    {',
           '        /// <summary>Map của phó bản (mẫu 8013) và thành có Lạc Phi (map 300)</summary>',
           '        public const string MAP = "jx%d", TOWN = "jx%d";' % (MAP, TOWN),
           '        /// <summary>Điểm vào map phó bản (entryPos %s), chỗ hồi sinh ở khu chết (tDeathPos %s)</summary>' % (ENTRY, DEATH),
           '        public static readonly double[] ENTRY = %s, DEATH = %s;' % (P(e0), P(spot(DEATH))),
           '        /// <summary>Lạc Phi ở Thành Đô (AddJDYYNpc %s) và chỗ ra khi rời phó bản (exitPos %s)</summary>' % (LAC_PHI, EXIT),
           '        public static readonly double[] LAC_PHI = %s, EXIT = %s;' % (P(tspot(LAC_PHI)), P(tspot(EXIT))),
           '        /// <summary>Chỗ đứng của đội ở đầu từng khu (tPlayerPos), chỉ số 0 là ải 1; ải 6 (Sao chép) chung khu ải 5</summary>',
           '        public static readonly double[][] ZONE =', '        {']
    for i, p in enumerate(ZONE):
        out.append('            new double[] %s, // ải %d, server %s' % (P(spot(p)), i + 1, p))
    out += ['        };',
            '        /// <summary>Chỗ NPC theo khóa "&lt;nhân vật&gt;:&lt;pha&gt;" (tNpcPos; nhân vật như YenVan.NPC, pha "01_1" chuẩn bị ải 1, "01_2_2" chiến đấu)</summary>',
            '        public static readonly Dictionary<string, double[]> NPC = new Dictionary<string, double[]>', '        {']
    for k, p in NPC.items():
        out.append('            ["%s"] = new double[] %s, // server %s' % (k, P(spot(p)), p))
    out += ['        };',
            '        /// <summary>Năm điểm Người thần bí đi qua ở cảnh mở ải 1 (tstage01.lua)</summary>',
            '        public static readonly double[] SMR_PATH = { %s };' % ', '.join('%s, %s' % (num(q[0]), num(q[1])) for q in (spot(p) for p in SMR_PATH)),
            '        /// <summary>Chỗ bị đẩy về khi giẫm bẫy theo ải (tTrapResetPos)</summary>',
            '        public static readonly Dictionary<int, double[]> TRAP_RESET = new Dictionary<int, double[]>', '        {']
    for st, p in TRAP_RESET.items():
        out.append('            [%d] = new double[] %s,' % (st, P(spot(p))))
    out += ['        };',
            '        /// <summary>Bẫy chặn lối ra vào khu theo ải (tTrapPoints): mỗi bẫy bốn số x1, y1, x2, y2 (ô sim, không kéo về ô đi được)</summary>',
            '        public static readonly Dictionary<int, double[]> TRAP = new Dictionary<int, double[]>', '        {']
    for st, segs in TRAP.items():
        vals = []
        for a, b in segs:
            pa, pb = raw(a), raw(b)
            vals += [num(round(pa[0], 2)), num(round(pa[1], 2)), num(round(pb[0], 2)), num(round(pb[1], 2))]
        out.append('            [%d] = new double[] { %s },' % (st, ', '.join(vals)))
    pts, xm = stage_points()
    out += ['        };',
            '        /// <summary>Điểm cố định của kịch bản từng ải (khóa "&lt;ải&gt;:&lt;bảng&gt;", từng cặp x, y ô sim đúng tọa độ server): BZH Bất Tri Hỏa, YHCS chỗ ra',
            '        /// Hộ Tống Hắc Dầu, CENTER chỗ Chúc Dung đứng khi Dục Hỏa Trùng Sinh; HG Hắc Quan, CH Thương Hỏa, HY Quạ Đen (ải 2) hay Kiến Đen (ải 3);',
            '        /// BYJ Bát Vân Kiếm; FOL hoa hồng, JP Kim Bài, XM bản sao thủ tọa (ải 5)</summary>',
            '        public static readonly Dictionary<string, double[]> POINTS = new Dictionary<string, double[]>', '        {']
    for k, lst in pts.items():
        out.append('            ["%s"] = new double[] { %s },' % (k, ', '.join('%s, %s' % (num(q[0]), num(q[1])) for q in (spot(p) for p in lst))))
    miss = [n for n in xm if n not in {srv[r]['name'] for r in ROWS if r in srv}]
    if miss:
        sys.exit('tên bản sao không có trong mẫu: %s' % miss)
    out += ['        };',
            '        /// <summary>Mẫu của 15 bản sao thủ tọa Tâm Ma Huyễn Tượng theo thứ tự POINTS["5:XM"] (tstage05.lua tNpcList_XM)</summary>',
            '        public static readonly string[] XM_MOB = { %s };' % ', '.join('"%s"' % n for n in xm),
            '        /// <summary>Mẫu NPC theo khóa (cột tên mẫu của npcs.txt)</summary>',
            '        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>', '        {']
    for r in ROWS:
        s = srv.get(r)
        if not s:
            continue
        st = stats(s, wx)
        pa, ma = s.get('phys_attack') or [0, 0], s.get('magic_attack') or [0, 0]
        f = ['Key = "%s"' % s['name'], 'Row = %d' % r, 'Kind = %d' % int(s.get('kind') or 0), 'Boss = %d' % int(s.get('boss') or 0),
             'Res = "%s"' % (s.get('res_type') or ''), 'Hp = %s' % num(s.get('life') or 0),
             'AtkMin = %s' % num(max(pa[0], ma[0])), 'AtkMax = %s' % num(max(pa[1], ma[1])),
             'Def = %s' % num(s.get('phys_defence') or 0), 'DefP = %s' % num(s.get('phys_defence_pct') or 0),
             'Dodge = %s' % num(s.get('dodge') or 0), 'Acc = %s' % num(s.get('hit') or 0), 'Spd = %s' % num(s.get('move_speed') or 0),
             'AtkSeries = %d' % int(s.get('atk_series') or 0), 'DefSeries = %d' % int(s.get('def_series') or 0)]
        for k in ('CritPt', 'CritDmg', 'AntiCrit', 'AntiCritD', 'PhaDich', 'VoCu', 'Recover', 'FastRec'):
            f.append('%s = %s' % (k, num(st[k])))
        for k in ('EleAtk', 'EleDef'):
            if st[k] and any(st[k]):
                f.append('%s = new double[] { %s }' % (k, ', '.join(num(x) for x in st[k])))
        f.append('Init = "%s"' % (s.get('init_script') or '').split('\\')[-1])
        aura = aura_of(s)
        if aura:
            f.append('Aura = %d' % aura)
        md = models.get(s.get('res_type') or '')
        if md and md[0]:
            f.append('Model = "%s"' % md[0])
            if md[1] != 1:
                f.append('Hk = %s' % num(md[1]))
        out.append('            ["%s"] = new YvMob { %s },' % (s['name'], ', '.join(f)))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('vào', e0, 'khu', [spot(p) for p in ZONE], 'Lạc Phi', tspot(LAC_PHI))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
