# Sinh Assets/Game/Core/Data/Jx2Combat.cs: số liệu nền chiến đấu JX2 (docs/thiet-ke/chien-dau-jx2.md, chủ dự án chốt 23/12/2026)
#   - nhóm sinh lực của từng nhánh (Sĩ, Hiệp, Ẩn) đo trong game, hệ số sinh lực tâm pháp nền, điều chỉnh phòng ngự hệ phái
#   - phần thuộc tính tự cộng theo hệ phái tại mỗi cấp (faction_bounce.txt, đã là tổng tại cấp L)
#   - thang số quái theo cấp: trung vị các mẫu quái thường có trong NpcSort của map (Jx2Npcs.MOBS), theo từng khoảng 10 cấp
#   - bảng ngũ hành tương khắc (anti_series.txt)
# Nguồn: ~/personal/jx2-combat-formula (phiên source offline dựng từ GameServer, README mục 0 là số đo), catalog/rules/npc/npcs.json.
# Chạy: python3 -I Tools/Jx2Gen/gen_combat.py
import json, os, re, statistics

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
FORMULA = os.path.expanduser('~/personal/jx2-combat-formula')
NPCS = os.path.expanduser('~/personal/jx2-assets/catalog/rules/npc/npcs.json')
OUT = os.path.join(REPO, 'Assets/Game/Core/Data/Jx2Combat.cs')

# Id nhánh của game theo route JX2 (gen_skills.py BID)
BID = {4: 'votong', 14: 'daogia'}
def bid(r): return BID.get(r, 'jx%d' % r)

# Nhóm sinh lực theo route, đo trên 22 route ở cấp 16 (README mục 0)
CLASS = {}
for r in (2, 11, 17, 18, 25, 26, 31): CLASS[r] = 'si'
for r in (6, 9, 12, 15, 20, 27, 29, 30): CLASS[r] = 'hiep'
for r in (3, 4, 8, 14, 21, 23, 32): CLASS[r] = 'an'
# Tâm pháp nền cộng Thân pháp, Linh hoạt vào công kích (README mục 1.3, % của quy đổi chuẩn): route → (Sức mạnh, Thân pháp, Linh hoạt) cho
# ngoại công hoặc (Nội công, Thân pháp, Linh hoạt) cho nội công. Hệ số Sức mạnh ở các route này chưa đo nên giữ 100
ATK_EXTRA = {12: (100, 100, 50), 15: (100, 50, 100), 18: (100, 100, 0), 20: (100, 100, 0), 9: (100, 100, 0), 21: (100, 0, 100), 30: (50, 0, 100)}
# Ngũ hành tương khắc: % sát thương, hàng là hệ bên đánh, cột là hệ bên chịu (README mục 1.4)
ELEMS = ['vo', 'kim', 'moc', 'thuy', 'hoa', 'tho', 'am']
ANTI = [[100, 90, 90, 90, 90, 90, 0], [110, 90, 125, 100, 75, 100, 50], [110, 75, 90, 100, 100, 125, 50], [110, 100, 100, 90, 125, 75, 50],
        [110, 125, 100, 75, 90, 100, 50], [110, 100, 75, 125, 100, 90, 50], [150, 125, 125, 125, 125, 125, 75]]

life = json.load(open(os.path.join(FORMULA, 'player_life_by_level.json'), encoding='utf-8'))
bounce = life['faction_bounce']['routes']
base = {x['route']: x for x in life['route_base_passive']['routes']}

# ---- Thang số quái: mẫu quái thường có trong NpcSort của map ----
npcs = {x['row']: x for x in json.load(open(NPCS, encoding='utf-8'))['npcs']}
rows = sorted(set(int(r) for r in re.findall(r'new MobDef \{ Id = "jxm_(\d+)"', open(os.path.join(REPO, 'Assets/Game/Core/Data/Jx2Npcs.cs'), encoding='utf-8').read())))
def rng(v): return v if isinstance(v, list) else ([v, v] if isinstance(v, (int, float)) else [0, 0])
mobs = []
for r in rows:
    x = npcs.get(r)
    if not x or not x.get('level') or not x.get('life') or x.get('boss'): continue
    pa, ma = rng(x.get('phys_attack')), rng(x.get('magic_attack'))
    mobs.append((x['level'], x['life'], max(pa[0], ma[0]), max(pa[1], ma[1]), x.get('hit') or 0, x.get('dodge') or 0, x.get('phys_defence') or 0,
                 x.get('phys_defence_pct') or 0, x.get('magic_defence') or 0, x.get('magic_defence_pct') or 0))
BANDS = list(range(0, 80, 10))
table = []
for b in BANDS:
    s = [m for m in mobs if b <= m[0] < b + 10]
    table.append([b + 5] + [statistics.median(m[i] for m in s) for i in range(1, 10)])
# Từ cấp 80 bảng còn ít mẫu thường (nhiều mẫu đặc biệt): nối theo đà tăng của khoảng 60–79 (sinh lực, công gấp 1,6 mỗi 10 cấp)
for b in (80, 90, 100, 110, 120):
    p = table[-1]
    table.append([b + 5, p[1] * 1.6, p[2] * 1.45, p[3] * 1.45, p[4] * 1.2, p[5] + 10, p[6], p[7], p[8], p[9]])
# Phòng thủ quái: trung vị theo khoảng dao động mạnh, làm trơn bằng trung bình trượt 3 khoảng
for col in (6, 7, 8, 9):
    v = [t[col] for t in table]
    for i in range(len(table)): table[i][col] = round(statistics.mean(v[max(0, i - 1):i + 2]), 1)


def num(v):
    v = round(float(v), 3)
    return str(int(v)) if v == int(v) else repr(v)


L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_combat.py (nguồn ghi ở đầu script; thiết kế docs/thiet-ke/chien-dau-jx2.md).',
     'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{', '    public static partial class Jx2Combat', '    {',
     '        /// <summary>Nhóm sinh lực của nhánh: "si", "hiep", "an" (đo trong game, 22 route)</summary>',
     '        public static readonly Dictionary<string, string> CLASS = new Dictionary<string, string>', '        {']
for r in sorted(CLASS): L.append('            ["%s"] = "%s",' % (bid(r), CLASS[r]))
L += ['        };', '',
      '        /// <summary>Hệ số sinh lực tâm pháp nền: cộng hệ số × (cấp + 1) sinh lực (state_level_2_max_life_rate, đo ở Dương Môn Thương Kỵ)</summary>',
      '        public static readonly Dictionary<string, double> LIFE_RATE = new Dictionary<string, double>', '        {']
for r in sorted(base): L.append('            ["%s"] = %s,' % (bid(r), num(base[r]['level_2_max_life_rate'] or 0)))
L += ['        };', '',
      '        /// <summary>Điều chỉnh phòng ngự hệ phái: phần trăm hiệu quả phòng thủ của trang bị bị trừ (ngoại, nội; *_parmor_per_dec_no_ignore trừ *_per_add)</summary>',
      '        public static readonly Dictionary<string, double[]> DEF_ADJ = new Dictionary<string, double[]>', '        {']
for r in sorted(base):
    x = base[r]
    p = (x.get('physical_parmor_per_dec_no_ignore') or 0) + (x.get('physical_parmor_per_dec') or 0) - (x.get('physical_parmor_per_add') or 0)
    m = (x.get('magic_parmor_per_dec_no_ignore') or 0) + (x.get('magic_parmor_per_dec') or 0) - (x.get('magic_parmor_per_add') or 0)
    L.append('            ["%s"] = new double[] { %s, %s },' % (bid(r), num(p / 100.0), num(m / 100.0)))
L += ['        };', '',
      '        /// <summary>Phần trăm quy đổi thuộc tính vào công kích của nhánh có tâm pháp cộng Thân pháp, Linh hoạt: (thuộc tính chính, Thân pháp, Linh hoạt)</summary>',
      '        public static readonly Dictionary<string, double[]> ATK_EXTRA = new Dictionary<string, double[]>', '        {']
for r in sorted(ATK_EXTRA): L.append('            ["%s"] = new double[] { %s },' % (bid(r), ', '.join(num(v / 100.0) for v in ATK_EXTRA[r])))
L += ['        };', '',
      '        /// <summary>Phần thuộc tính tự cộng theo hệ phái tại cấp L (phần tử L − 1): Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt (faction_bounce.txt)</summary>',
      '        public static readonly Dictionary<string, int[][]> BOUNCE = new Dictionary<string, int[][]>', '        {']
for r in sorted(bounce, key=int):
    t = bounce[r]['bonus_total_by_level']
    L.append('            ["%s"] = new[] { %s },' % (bid(int(r)), ', '.join('new[] { %s }' % ', '.join(str(int(v)) for v in row[1:]) for row in t)))
L += ['        };', '',
      '        /// <summary>Thang số quái thường theo cấp (cấp giữa khoảng, sinh lực, công min, công max, chính xác, né tránh, ngoại phòng điểm, %,',
      '        /// nội phòng điểm, %): trung vị mẫu quái trong map JX2, nội suy theo cấp ở Jx2Combat.MobAt</summary>',
      '        public static readonly double[][] MOB = new[]', '        {']
for t in table: L.append('            new double[] { %s },' % ', '.join(num(v) for v in t))
L += ['        };', '',
      '        /// <summary>Thứ tự hệ của bảng ngũ hành (vo là không thuộc tính, am là Âm)</summary>',
      '        public static readonly string[] ELEMS = { %s };' % ', '.join('"%s"' % e for e in ELEMS),
      '        /// <summary>Ngũ hành tương khắc: phần trăm sát thương, hàng là hệ bên đánh, cột là hệ bên chịu (anti_series.txt)</summary>',
      '        public static readonly int[][] ANTI = new[] { %s };' % ', '.join('new[] { %s }' % ', '.join(str(v) for v in row) for row in ANTI),
      '    }', '}', '']
open(OUT, 'w', encoding='utf-8').write('\n'.join(L))
print('Jx2Combat.cs: %d nhánh, %d mẫu quái, %d khoảng cấp' % (len(CLASS), len(mobs), len(table)))
for t in table: print('  cấp %3d: sinh lực %8.0f, công %6.0f–%6.0f, chính xác %5.0f, né %4.0f, ngoại phòng %4.1f/%4.1f%%, nội phòng %4.1f/%4.1f%%' % tuple(t))
