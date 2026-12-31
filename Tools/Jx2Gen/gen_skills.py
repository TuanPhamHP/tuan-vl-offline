# Sinh Assets/Game/Core/Data/SkillsJx2.cs: phái, nhánh (hệ phái) và chiêu chính của mọi hệ phái JX2.
# Nguồn: /home/tuanpham/personal/jx2-assets/catalog/rules/skills/<route>.json (trích từ skills.txt phía server, script Lua tính
# chỉ số theo cấp, và bảng chiêu phía client). Chạy lại: python3 -I Tools/Jx2Gen/gen_skills.py [thư mục skills] [tệp ra]
import glob, json, os, re, sys, unicodedata

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2skill as J  # noqa: E402
import jx2learn as JL  # noqa: E402
from linename import atk_pct  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = sys.argv[1] if len(sys.argv) > 1 else '/home/tuanpham/personal/jx2-assets/catalog/rules/skills'
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, '../../Assets/Game/Core/Data/SkillsJx2.cs')

# ---- Quy đổi (ghi lại ở đầu tệp sinh) ----
FPS = 18.0          # khung mỗi giây của JX2: hồi chiêu, thời gian ra đòn tính bằng khung
UNIT = 60.0         # đơn vị tầm của JX2 cho một ô của game (96 là tầm tay không, ra 1,6 ô)
RANGE_MIN, RANGE_MAX = 1.6, 7.0
MELEE = 160         # UseRange từ mức này trở xuống là đòn cận chiến
KX, KZ = J.KX, J.KZ   # hệ số sát thương: Coef = X% × KX + Z × KZ (jx2skill.py)
CAST_MIN, CAST_MAX = 0.5, 1.8
CD_MIN = 1.0        # chiêu tấn công không ghi hồi chiêu: 1 giây (hồi chiêu 0 trong lõi nghĩa là đòn thường, bị chia tốc đánh)
# Đòn thường: lõi chia cho Skills.ATK_SPEED (0,4) lúc nạp bảng, nên 0,6 giây thành 1,5 giây (JX2 đo 27 khung mỗi đòn ở tốc đánh 71) và
# hệ số 0,4 thành 1,0 (JX2: đòn thường 100% lực đánh, mọi cấp; nền chiến đấu JX2 23/12/2026)
BASIC_CAST, BASIC_COEF = 0.6, 0.4

# route -> (phái, tên nhánh, loại vũ khí của lõi, id đòn thường JX2 theo vũ khí)
ROUTES = {
    2: ('thieulam', 'Tục Gia', ['saber', 'staff'], 3),
    3: ('thieulam', 'Thiền Tăng', ['zen_staff'], 6),
    4: ('thieulam', 'Võ Tông', ['gauntlet'], 2),
    14: ('vodang', 'Đạo Gia', ['sword'], 4),
    6: ('duongmon', 'Ám Khí', ['hidden_weapon'], 7),
    31: ('duongmon', 'Nhậm Hiệp', ['dagger'], 17),
    8: ('ngami', 'Phật Gia', ['sword'], 4),
    9: ('ngami', 'Tục Gia', ['zither'], 9),
    11: ('caibang', 'Tĩnh Y', ['gauntlet'], 2),
    12: ('caibang', 'Ô Y', ['staff'], 5),
    15: ('vodang', 'Tục Gia', ['brush'], 8),
    17: ('duonggia', 'Thương Kỵ', ['spear'], 11),
    18: ('duonggia', 'Cung Kỵ', ['bow'], 12),
    20: ('ngudoc', 'Tà Hiệp', ['twin_blades'], 13),
    21: ('ngudoc', 'Cổ Sư', ['claw'], 14),
    23: ('conlon', 'Thiên Sư', ['sword'], 4),
    32: ('conlon', 'Kiếm Tôn', ['sword'], 4),
    25: ('minhgiao', 'Thánh Chiến', ['saber'], 3),
    26: ('minhgiao', 'Trận Binh', ['brush'], 8),
    27: ('minhgiao', 'Huyết Nhân', ['claw'], 14),
    29: ('thuyyen', 'Vũ Tiên', ['lingzhi'], 15),
    30: ('thuyyen', 'Linh Nữ', ['flute'], 16),
}
# Thứ tự hiện trên bảng bái sư; Võ Tông, Đạo Gia đứng đầu phái như khi còn làm tay
ORDER = [4, 2, 3, 14, 15, 8, 9, 6, 31, 20, 21, 11, 12, 17, 18, 23, 32, 25, 26, 27, 29, 30]
# Tiềm năng chính và phụ của từng hệ phái theo lời sư phụ, trang chính thức Kingsoft và Baike (chủ dự án gửi bảng 24/12/2026,
# docs/thiet-ke/chien-dau-jx2.md mục Tiềm năng theo hệ phái). Khóa: coluc Sức mạnh, phanxa Thân pháp, noinang Nội công, thechat Gân cốt,
# cambien Linh hoạt. Tỉ lệ cộng điểm gợi ý (BranchDef.Ratio, auto dùng): chính 3; một tiềm năng phụ 2; hai tiềm năng phụ xếp thứ tự 2 và 1,
# ngang nhau ("Gân cốt = Linh hoạt") mỗi bên 1,5
ATTR_PLAN = {
    2: ('thechat', [('coluc', 2)]),
    4: ('noinang', [('phanxa', 2)]),
    3: ('noinang', [('thechat', 1.5), ('cambien', 1.5)]),
    14: ('noinang', [('cambien', 2), ('thechat', 1)]),
    15: ('cambien', [('phanxa', 2), ('coluc', 1)]),
    8: ('noinang', [('thechat', 2)]),
    9: ('noinang', [('phanxa', 2)]),
    11: ('coluc', [('thechat', 2)]),
    12: ('phanxa', [('cambien', 2), ('coluc', 1)]),
    # Đường Môn: bảng ghi phụ "Nội công, Sức mạnh" kèm lời "Sức mạnh cho phi tiêu, Nội công cho độc và bẫy"; phi tiêu là đòn chính và
    # người chơi cộng Thân pháp rồi Sức mạnh, nên Sức mạnh đứng trước (auto xếp Nội công trước thì lực đánh cấp 10 còn 60%, kẹt ở boss đầu)
    6: ('phanxa', [('coluc', 2), ('noinang', 1)]),
    31: ('cambien', [('coluc', 2)]),
    17: ('coluc', [('thechat', 2)]),
    18: ('phanxa', [('coluc', 2), ('noinang', 1)]),
    20: ('phanxa', [('coluc', 2)]),
    21: ('cambien', [('noinang', 2)]),
    23: ('noinang', [('cambien', 1.5), ('thechat', 1.5)]),
    32: ('phanxa', [('thechat', 2)]),
    25: ('coluc', [('thechat', 2)]),
    26: ('cambien', [('phanxa', 2)]),
    27: ('phanxa', [('noinang', 2)]),
    29: ('phanxa', [('coluc', 2)]),
    30: ('cambien', [('thechat', 2)]),
}


def plan_cs(r):
    """Main, Sub, Ratio của hệ phái theo ATTR_PLAN"""
    main, subs = ATTR_PLAN[r]
    ratio = {main: 3}; ratio.update(dict(subs))
    return main, 'new List<string> { %s }' % ', '.join('"%s"' % k for k, _ in subs), jsmap(ratio)
# Id nhánh: jx<route>, trừ hai hệ trước làm tay (Võ Tông, Đạo Gia) giữ id cũ để save, túi Yếu Quyết, Mật Tịch không đổi.
# Chiêu làm tay vt_*, dg_* đã thay bằng chiêu sinh (save bản 17 đổi id, Tools/Jx2Gen/gen_skills.py LEGACY ghi bảng đổi)
BID = {4: 'votong', 14: 'daogia'}
WEAPON_NAME = {'saber': 'Đao', 'staff': 'Côn', 'zen_staff': 'Thiền Trượng', 'hidden_weapon': 'Ám Khí', 'dagger': 'Chủy Thủ', 'sword': 'Kiếm',
               'zither': 'Cầm', 'gauntlet': 'Bao Tay', 'brush': 'Bút', 'spear': 'Thương', 'bow': 'Cung', 'twin_blades': 'Song Đao', 'claw': 'Trảo',
               'lingzhi': 'Linh Chi', 'flute': 'Địch'}
# Phái mới (chưa có trong Skills.SECTS): tên, hệ mặc định, màu linh mạch, hình binh khí tạm của renderer, màu áo 2D
NEW_SECTS = {
    'caibang': ('Cái Bang', 'tho', '#d8a15a', 'staff', ('#8a6a3c', '#3e2c1a', '#d9b36a')),
    'duonggia': ('Dương Gia', 'kim', '#ffd27a', 'bow', ('#a8322a', '#3a1c18', '#e8c46a')),
    'conlon': ('Côn Lôn', 'thuy', '#9fd8ff', 'sword', ('#dfe8f2', '#2a4a6a', '#9fc4e0')),
    'minhgiao': ('Minh Giáo', 'hoa', '#ff9a5c', 'blade', ('#b8402a', '#2a1a1a', '#f0b060')),
    'thuyyen': ('Thúy Yên', 'moc', '#b6f0a0', 'whisk', ('#bfe6c8', '#3a6a52', '#f2d0e0')),
}
# Vũ khí nhập môn của phái mới (rơi khi chưa chọn hệ): lấy loại đã có tên riêng ở cả 7 bậc trong bảng đồ lớp nền (ItemLooks),
# vì chưa có tên riêng cho thương, bút, linh chi…; vũ khí đúng loại của hệ phái thì tặng lúc bái sư (BranchDef.WeaponTypes)
ENTRY = {'caibang': 'staff', 'duonggia': 'bow', 'conlon': 'sword', 'minhgiao': 'saber', 'thuyyen': 'whisk'}
ENTRY_NAME = {'staff': 'Côn', 'bow': 'Cung', 'sword': 'Kiếm', 'saber': 'Đao', 'whisk': 'Phất Trần'}
SECT_ELEM = {'thieulam': 'kim', 'vodang': 'vo', 'ngami': 'thuy', 'duongmon': 'kim', 'ngudoc': 'moc'}
SECT_COLOR = {'thieulam': '#ffcf5c', 'vodang': '#8fe3ff', 'ngami': '#ffd6e4', 'duongmon': '#e0b85a', 'ngudoc': '#9be35f'}
SECT_NAME = {'thieulam': 'Thiếu Lâm', 'vodang': 'Võ Đang', 'ngami': 'Nga Mi', 'duongmon': 'Đường Môn', 'ngudoc': 'Ngũ Độc'}


def norm(s):
    s = unicodedata.normalize('NFD', s.lower())
    s = ''.join(c for c in s if unicodedata.category(c) != 'Mn').replace('đ', 'd')
    return re.sub(r'[^a-z0-9]', '', s)


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"').replace('\r', ' ').replace('\n', ' ') + '"'


def num(v):
    v = round(float(v), 3)
    return str(int(v)) if v == int(v) else repr(v)


def clean(t):
    """Lời mô tả chiêu của client JX2: mỗi dòng (<enter>) thành một câu, câu chưa có dấu kết thì thêm dấu chấm, chữ đầu câu viết hoa
    (bảng Võ công từng ghi "sát thương diện rộng Người thường khó chống đỡ nổi")"""
    out = []
    for part in re.split(r'<enter>', t or ''):
        part = re.sub(r'\s+', ' ', re.sub(r'<[^>]*>', '', part)).strip()
        if not part: continue
        part = part[0].upper() + part[1:]
        if part[-1] not in '.!?:;…': part += '.'
        out.append(part)
    return ' '.join(out)


# Cấp đang dựng khi sinh bảng trị số theo cấp (lv_tab): ends() trả (cấp 1, cấp AT) và mô hình "cấp cao nhất" của skill_cs lấy ở cấp AT
AT = None


def ends(points):
    """(giá trị cấp 1, giá trị cấp cao nhất) của một dãy [[cấp, giá trị]…]; đang dựng bảng theo cấp thì vế sau là giá trị ở cấp AT."""
    if not points: return None
    if AT is not None: return float(J.link(1, points)), float(J.link(AT, points))
    return float(points[0][1]), float(points[-1][1])


def attr(s, group, name):
    for x in (s.get('level_data') or {}).get(group, []):
        if x.get('attr') == name: return ends(x.get('points'))
    return None


def magic(s, group, name, keys=('damage_factor_z', 'damage_factor_x', 'damage_factor_b', 'damage_factor_c', 'damage_factor_a', 'damage_factor_e', 'damage_factor_m')):
    for x in (s.get('level_data') or {}).get(group, []):
        if x.get('magic') == name:
            for k in keys:
                if x.get(k): return ends(x[k])
    return None


# Chiêu làm tay cũ của Võ Tông, Đạo Gia sang id chiêu JX2 (SaveFile.V16to17 dùng cùng bảng; chiêu không có trong JX2 thì bỏ)
LEGACY = {'vt_lahancong': 33, 'vt_thatbao': 34, 'vt_lahanquyen': 35, 'vt_cadiep': 36, 'vt_huenhan': 37, 'vt_vida': 38, 'vt_vanthu': 39,
          'vt_lahantran': 40, 'vt_daitudi': 41, 'vt_voanh': 42, 'vt_longtrao': 43, 'vt_nhulai': 44,
          'dg_kiemkinh': 125, 'dg_kiemphap': 126, 'dg_vonga': 132, 'dg_thaithanh': 133, 'dg_trienmong': 134, 'dg_lacsuong': 135,
          'dg_tichduong': 136, 'dg_huyenvu': 137, 'dg_ngukiem': 138, 'dg_luongnghi': 139, 'dg_tamthanh': 140, 'dg_thanmon': 141,
          'dg_dianinh': 142, 'dg_thienthanh': 143, 'dg_batquai': 144, 'dg_chanvu': 145, 'dg_thaicuc': 146}


# Yếu Quyết (chữ, chủ dự án duyệt 20/12/2026; Vô Ngã, Huyền Võ Kiếm Trận, Chính Lưỡng Nghi sửa theo JX2 jue.tsv ngày 25/12/2026) của chiêu Đạo Gia làm tay cũ, chuyển sang chiêu JX2 tương ứng để túi Yếu Quyết Đạo Gia
# vẫn ra món (Pouches.YqPool đọc SkillDef.Yq); ba chiêu làm tay không có trong JX2 (Thái Hư, Ngũ Hành, Huyền Thiên) bỏ cùng Yếu Quyết
YQ = {126: 'Nội công cơ bản +8%', 136: 'Thi triển nhanh hơn 25%', 125: 'Nội lực dưới 30% thì hồi nội lực gấp đôi', 134: 'Thời gian +60%, nội lực −40%',
      132: 'Thi triển nhanh hơn 60%; bị đánh có 12% đánh lui đối phương', 133: 'Hồi chiêu −5 giây',
      135: 'Thời gian +60%, nội lực −40%', 139: 'Mỗi đòn cộng 500 sát thương', 137: 'Nội lực −40%, hồi chiêu −36 giây', 138: 'Hồi chiêu −12 giây',
      144: '+10% tỉ lệ lên tầng 2', 140: '+10% tỉ lệ lên tầng 2', 141: '+10% tỉ lệ lên tầng 2', 142: '+10% tỉ lệ lên tầng 2',
      143: '+10% tỉ lệ lên tầng 2', 145: 'Khi bảy sao xuất hiện, kẻ địch trong vùng giảm 50% tốc chạy'}

ALL = {}   # id chiêu JX2 → bản ghi (main() nạp)
TIMELINE = os.path.expanduser('~/personal/jx2-skill-timeline')
TL = {}    # id chiêu JX2 → bản ghi timeline (thời gian ra chiêu, lên tầng; main() nạp)
LEARN = {}  # id chiêu JX2 → cấp học theo script sư phụ (jx2learn.py, main() nạp)
DB = None  # jx2skill.Db, main() nạp
# Cột UseAR của settings/skill/skills.txt server JX2 (engine SO2GameSvrD nạp vào m_params[0xE] ở 0x6A5CDE, ô trống là 1; hàm nhận đòn
# 0x5B5083 bỏ hẳn bước gieo trúng trượt khi cột là 0). Chủ dự án chốt làm theo engine ngày 30/12/2026: SkillDef.UseAR, SkillUp.UseAR
SERVER_SKILLS = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/skill/skills.txt')
USEAR = {}  # id chiêu JX2 → 1 gieo trúng trượt, 0 luôn trúng (main() nạp)


def load_usear(path=SERVER_SKILLS):
    """Cột UseAR của skills.txt: id chiêu → 0 hay 1 (ô trống là 1 như engine). Tệp thiếu thì dừng, để không sinh mất cờ"""
    lines = open(path, 'rb').read().split(b'\n')
    head = lines[0].rstrip(b'\r').decode('ascii', 'replace').split('\t')
    k_id, k_ar = head.index('ID'), head.index('UseAR')
    out = {}
    for ln in lines[1:]:
        c = ln.rstrip(b'\r').split(b'\t')
        if len(c) <= k_id: continue
        try: sid = int(c[k_id])
        except ValueError: continue
        out[sid] = 0 if (c[k_ar].strip() if len(c) > k_ar else b'') == b'0' else 1
    return out


def use_ar(M, s):
    """UseAR của chiêu game: theo chiêu JX2 gây sát thương thật của dạng gốc (nút gây sát thương đầu tiên của mô hình M, như engine lấy id
    của KSkill phát đòn); mô hình không có nút gây sát thương thì lấy chính chiêu s"""
    ids = M.get('dmg_ids') or [s['id']]
    return USEAR.get(ids[0], 1)
NOTES = {}  # id chiêu game → ghi chú quy đổi (ra_soat.py đọc lại qua gen_skills.notes())


def anis(s, col='AniBurstSkillNotOnHorse'):
    return J.ani_names(s, col)


def anis_seq(s, col='AniBurstSkillNotOnHorse'):
    """Chuỗi động tác [vào, lặp, ...] khi bảng chiêu client ghi dấu ':' (cầm khúc Nga My: ngồi xuống rồi gẩy đàn); không thì None"""
    return J.ani_seq(s, col)


def default_interval(s):
    for i in ('1', '2', '3'):
        if s.get('DefaultAttrib' + i) == 'skill_cast_interval': return float(s.get('DefaultValue' + i) or 0)
    return 0.0


def passive_of(s):
    lo, hi = {}, {}
    def put(k, v, scale=0.01, cap=0.5):
        if v is None or k in lo: return
        raw_b = abs(v[1]) * scale; b = min(cap, raw_b)
        if b <= 0: return
        # kẹp trần ở cấp cao nhất rồi giữ tỉ lệ cho cấp 1 (trước kẹp cả hai đầu nên cấp 1 có thể bằng cấp cao nhất)
        a = abs(v[0]) * scale * (b / raw_b)
        lo[k], hi[k] = (a if a > 0 else round(b / 10, 4)), b
    g = lambda n: magic(s, 'state', n)
    gz = lambda n: magic(s, 'state', n, ('damage_factor_z',))
    book = s['id'] in BOOK_SK
    if book:
        # Tâm pháp mật tịch (vòng M1, docs/thiet-ke/mat-tich-day-du.md mục 3.2 và 4): đọc thêm các thuộc tính engine có mà bộ đọc tâm pháp
        # nền bỏ qua. Tiềm năng cộng thẳng vào năm tiềm năng như dòng đồ (KSpecialAttribute::AddAllAbility gọi StrengthAdd … ObserveAdd
        # cùng một trị; Chars.CalcStats cộng ngoài trần tự phân, vẫn kẹp trần tổng); Phá Địch, Vô Cụ là điểm như Văn Sức; sinh lực, nội lực
        # là điểm (tâm pháp 70 cộng 1.000–2.000 sinh lực, không quy ra phần trăm như tâm pháp nền)
        put('allPot5', gz('state_add_allability'), 1, 200)
        for m, k in (('state_add_strength', 'coluc'), ('state_add_energy', 'noinang'), ('state_add_vitality', 'thechat'),
                     ('state_add_dexterity', 'phanxa'), ('state_add_observe', 'cambien')):
            put(k, gz(m), 1, 200)
        put('phaDich', gz('state_destiny_attack_point_add'), 1, 200)
        put('voCu', gz('state_destiny_armor_point_add'), 1, 200)
        put('hp', gz('state_life_max_point_add'), 1, 5000)
        put('mp', gz('state_neili_max_point_add'), 1, 5000)
        # Xác suất tấn công tối đa (state_max_damage) là điểm Bạo Kích, mỗi điểm 1% bạo kích như dòng đồ (Jx2Attrs.MAGIC, engine SO2GameSvrD)
        put('crit', g('state_max_damage'), 0.01, 0.2)
        # Bỏ qua né tránh (Hiệp Ảnh Bộ 1905, 1906, 30266: 1% → 10%): [E] state_ignore_dodge là KSpecialAttribute::IgnourAllDodge, xác suất
        # mỗi đòn bỏ qua toàn bộ né tránh (khóa ignDodge, Stats.IgnDodge, Game.Hit gieo dodgeRng); trước 29/12/2026 quy ra chính xác phần
        # trăm vì lõi chưa có bỏ qua né (docs/thiet-ke/co-che-lech-29-12.md mục 3)
        put('ignDodge', g('state_ignore_dodge'), 0.01, 0.3)
        # Kéo dài tăng sức công, thủ (phần, khóa Kim Xà atkBuffT, defBuffT); tỉ lệ xuất chiêu vào xác suất lên tầng chiêu (tierP, như Khởi Vũ)
        put('atkBuffT', g('state_attack_buff_time'), 0.01, 0.5)
        put('defBuffT', g('state_defence_buff_time'), 0.01, 0.5)
        put('tierP', g('state_cast_technique_rate'), 0.01, 0.3)
        # Chưa có chỉ số tương ứng nên bỏ: state_life_link (nối máu), state_burst_enhance_rate_spec_1 (tốc thi triển riêng một chiêu, số gói),
        # *_parmor_per_add_when_life_less_than_per (không có trị Z), state_max_carry_percent_add (sức mang)
    # physicalwound/magicwound_per_add là tốc hồi phục ngoại/nội thương, không phải lực đánh (rà soát 22/12/2026)
    put('atkP', g('state_p_attack_percent_add') or g('state_m_attack_percent_add') or g('state_weapondam_percent_add2'), 0.01, 0.3)
    put('hpP', g('state_life_max_percent_add'), 0.01, 0.4)
    put('mpP', g('state_neili_max_percent_add'), 0.01, 0.4)
    # trần tốc đánh 35% là mức cao nhất của tâm pháp nền JX2 (Dương Gia Thương, Cung Tâm Pháp 10 → 35%); Khúc Nghệ Tinh Thông ghi 60% vẫn kẹp
    # chỉ đọc Z (số cố định); phần theo tiềm năng (a..e) đi qua passive_k, không lấy nhầm C làm số cố định (Hàn Băng Tâm Pháp)
    put('haste', gz('state_attack_speed_add'), 0.01, 0.35)
    # tốc thi triển (chiêu) tách khỏi tốc đánh (đòn thường): chủ dự án chốt 24/12/2026, tốc đánh và tiềm năng chỉ cho đòn thường
    put('burst', gz('state_burst_enhance_rate'), 0.01, 0.35)
    if g('state_life_restore_per10s'): lo['hpRegenP'], hi['hpRegenP'] = 0.001, 0.006
    if g('state_neili_restore_per10s'): lo['mpRegen'], hi['mpRegen'] = 0.3, 1.5
    # Rà soát 22/12/2026: đọc thêm chính xác, né tránh, phòng thủ, tốc chạy, chí mạng, lực đánh theo điểm của tâm pháp JX2
    put('accP', g('state_accuracy_percent_adjust'), 0.01, 0.3)
    # Điểm chính xác, điểm phòng giữ đúng số điểm JX2 (24/12/2026; trước quy ra phần trăm), phần theo thuộc tính ở passive_k
    put('accR', gz('state_accuracy_point_increase'), 1, 2000)
    put('dodgeP', g('state_dodge_percent_adjust'), 0.01, 0.3)
    put('defP', g('state_physical_parmor_per_add') or g('state_magic_parmor_per_add'), 0.006, 0.3)
    put('pdef', gz('state_o_defence_point_add'), 1, 2000)
    put('mdef', gz('state_i_defence_point_add'), 1, 2000)
    # điểm hộ giáp (lớp phòng thứ tư của JX2: tâm pháp nền 50, 80; vòng 4 lô 14, trước quy ra phòng thủ 0,02% mỗi điểm): lõi trừ thẳng ở đòn
    # giữa người với người
    put('parmor', gz('state_physical_armor_add') or gz('state_armor_add'), 1, 2000)
    put('marmor', gz('state_magic_armor_add') or gz('state_armor_add'), 1, 2000)
    put('speed', g('state_move_speed_percent_add'), 0.01, 0.3)
    put('crit', g('state_critical_hit_rate'), 0.01, 0.2)
    put('atkP', g('state_weapondam_percent_add'), 0.01, 0.3)
    if not book:
        put('hpP', g('state_life_max_point_add'), 0.0002, 0.2)
        put('mpP', g('state_neili_max_point_add'), 0.0002, 0.2)
    # Điểm sát thương cộng thẳng vào lực đánh (Cung Pháp Tổng quyết "sát thương cung tiễn tăng 10 điểm", Dương Gia Thương Pháp Tổng
    # Quyết "lực tấn công thương tăng 20 điểm"; 24/12/2026): đúng số JX2, chỉ đọc Z (phần theo thuộc tính ở passive_k)
    # Thiếu Lâm đao pháp ghi 400 tới 1000 điểm, gấp khoảng 20 lần mọi tâm pháp cùng loại (20 tới 83): chưa rõ đơn vị nên bỏ qua
    # Kháng khống chế theo loại (chủ dự án 24/12/2026, Game.CcResist): choáng, định thân và đánh lui ("kháng đánh lui và định thân"),
    # đánh lui, giảm ảnh hưởng làm chậm; JX2 ghi phần trăm
    put('ccStun', g('state_vertigo_immune'), 0.01, 0.9)
    put('ccRoot', g('state_fetter_immune'), 0.01, 0.9)
    put('ccKnock', g('state_fetter_immune') or g('state_knockback_immune'), 0.01, 0.9)
    put('ccSlow', g('state_no_affect_per_att_speed'), 0.01, 0.9)
    z = gz('state_damage_point') or gz('state_weapondam_point_add')
    if z and z[1] <= DMG_POINT_MAX: put('dmg', z, 1, DMG_POINT_MAX)
    # tâm pháp không có chỉ số nào lõi có (điều kiện vũ khí, miễn khống chế, thú nuôi, cầm khúc...): để trống, không gán tác dụng giả
    return lo, hi


def passive_lines_cs(o):
    """Trường C# của tâm pháp chỉnh tay theo đúng JX2 (chủ dự án 24/12/2026): 'passive_lv' {khóa Passive: [trị số cấp 1, cấp 2…]} thành
    PassiveLv; 'lines' [(dòng mô tả có "{0}", [số theo cấp] hoặc None, có tác dụng trong game hay không)] thành Lines, LineVals, LineOn"""
    out = []
    if o.get('passive_lv'):
        out.append('PassiveLv = new JsMap<double[]> { %s }' % ', '.join('["%s"] = new double[] { %s }' % (k, ', '.join(num(x) for x in v)) for k, v in o['passive_lv'].items()))
    if o.get('lines'):
        L = o['lines']
        out.append('Lines = new[] { %s }' % ', '.join(cs(x[0]) for x in L))
        out.append('LineVals = new double[][] { %s }' % ', '.join('new double[] { %s }' % ', '.join(num(v) for v in x[1]) if x[1] else 'null' for x in L))
        out.append('LineOn = new[] { %s }' % ', '.join('true' if x[2] else 'false' for x in L))
    return out


# Tâm pháp có trị số theo thuộc tính (JX2 damage_factor_a..e, mô tả "Hiệu quả liên quan đến Thân pháp"): a..e là % mỗi điểm thuộc tính,
# lõi cộng hệ số × tổng thuộc tính (SkillDef.PassiveK, khóa "<chỉ số>.<tiềm năng>" như BuffK): lực đánh, điểm phòng, điểm chính xác
PASSIVE_K = {'state_damage_point': 'dmg', 'state_weapondam_point_add': 'dmg', 'state_o_defence_point_add': 'pdef', 'state_i_defence_point_add': 'mdef',
             'state_accuracy_point_increase': 'acc', 'state_burst_enhance_rate': 'burst', 'state_attack_speed_add': 'haste',
             # thời gian hỗ trợ tấn công, phòng thủ kéo dài theo tiềm năng (Ngọc Nữ Tâm Kinh 0,2% mỗi điểm Thân pháp; chủ dự án 31/12/2026)
             'state_attack_buff_time': 'atkbufft', 'state_defence_buff_time': 'defbufft'}


def passive_k(s):
    lo, hi = {}, {}
    for x in (s.get('level_data') or {}).get('state', []):
        f = PASSIVE_K.get(x.get('magic'))
        if not f: continue
        for k in 'abcde':
            v = ends(x.get('damage_factor_' + k))
            if v and v[1]:
                # tốc thi triển theo tiềm năng: a..e là phần trăm mỗi điểm (Võ Đang Kiếm Kinh 0,05% Thân pháp), lõi lưu phần (chia thêm 100)
                sc = 10000 if f in ('haste', 'burst', 'atkbufft', 'defbufft') else 100
                key = '%s.%s' % (f, J.ATTR_OF[k]); lo[key], hi[key] = lo.get(key, 0) + v[0] / sc, hi.get(key, 0) + v[1] / sc
    return lo, hi


def haste_cap(s, magics=('state_attack_speed_add',)):
    """Trần tốc đánh (state_attack_speed_add) hay tốc thi triển (magics = state_burst_enhance_rate) theo tiềm năng của tâm pháp (damage_factor_m
    phần trăm): (cấp 1, cấp cao nhất) hoặc None"""
    for x in (s.get('level_data') or {}).get('state', []):
        if x.get('magic') in magics and any(x.get('damage_factor_' + k) for k in 'abcde'):
            m = ends(x.get('damage_factor_m'))
            if m and m[1]: return m[0] / 100, m[1] / 100
    return None


def immune_child(s, lv):
    """(xác suất miễn dịch, thời gian giây, tan khi bước đi) của chiêu con có state_immune nối theo chiêu s; None nếu không có"""
    seen, q = set(), [ALL.get(s.get(k)) for k in ('NextSkillID', 'FollowingSkillID') if s.get(k)]
    while q:
        x = q.pop(0)
        if not x or x['id'] in seen: continue
        seen.add(x['id'])
        for e in J.magics(x, 'state'):
            if e.get('magic') == 'state_immune':
                v = J.mv(e, 'damage_factor_z', min(lv, int(x.get('MaxLevel') or lv)))
                if v: return min(1.0, v / 100), J.persist(x, min(lv, int(x.get('MaxLevel') or lv))), any(y.get('magic') == 'state_move_del_magic' for y in J.magics(x, 'state'))
        q += [ALL.get(x[k]) for k in ('NextSkillID', 'FollowingSkillID') if x.get(k)]
    return None


def hp_pct(s, lv):
    """Phần sinh lực tối đa của mục tiêu mỗi nhát (JX2 imme_life_percent_damage, ở chiêu hay chiêu con nối theo); 0 nếu không có"""
    seen, q = set(), [s]
    while q:
        x = q.pop(0)
        if not x or x['id'] in seen: continue
        seen.add(x['id'])
        for e in J.magics(x, 'imme') + J.magics(x, 'damage'):
            if e.get('magic') == 'imme_life_percent_damage':
                v = J.mv(e, 'damage_factor_z', lv)
                if v: return v / 100
        q += [ALL.get(x[k]) for k in ('NextSkillID', 'FollowingSkillID') if x.get(k)]
    return 0


def tl_attr_k(sid, lv):
    """Hệ số theo tiềm năng (khóa tiềm năng → hệ số mỗi điểm) của damage_life ở cấp lv, đọc từ timeline; None nếu không có"""
    for m in (TL.get(sid) or {}).get('damage') or []:
        if m.get('magic') != 'damage_life': continue
        r = {}
        for k in 'abcde':
            v = m.get('factor_' + k)
            if isinstance(v, list): v = v[min(len(v), lv) - 1] if v else None
            if v: r[J.ATTR_OF[k]] = round(v / 100, 6)
        return r or None
    return None


# Trường điểm của Buff: số điểm thật của JX2, không nâng sàn cấp 1 như các trường phần trăm
POINT_KEYS = ('PShield', 'Pdef', 'Mdef', 'Acc', 'Dmg')


def jsmap6(d):
    """JsMap hệ số mỗi điểm tiềm năng (rất nhỏ, khoảng 0,001): ghi 6 chữ số thập phân, num() chỉ giữ 3"""
    return 'new JsMap<double> { ' + ', '.join('["%s"] = %s' % (k, repr(round(v, 6))) for k, v in d.items()) + ' }'


def jsmap(d):
    return 'new JsMap<double> { ' + ', '.join('["%s"] = %s' % (k, num(v)) for k, v in d.items()) + ' }'


def buff_cs(d, dur, good):
    parts = []
    if dur is not None: parts.append('Dur = %s' % num(dur))
    if good is not None: parts.append('Good = %s' % ('true' if good else 'false'))
    for k, v in d.items():
        # kích hoạt gắn theo tăng sức (Buff.Procs: Huyễn Thần quyết), danh sách dict trường ProcLine
        if k == 'Procs': parts.append('Procs = new[] { %s }' % ', '.join(proc_cs(p) for p in v)); continue
        # Buff lồng (Buff.Wound: ấn chờ chảy máu), thời gian của nó ở khóa '_dur'
        if isinstance(v, dict): parts.append('%s = %s' % (k, buff_cs({a: b for a, b in v.items() if a != '_dur'}, v.get('_dur'), False if good is not None else None)))
        else: parts.append('%s = %s' % (k, 'true' if v is True else cs(v) if isinstance(v, str) else num(v)))
    return 'new Buff { ' + ', '.join(parts) + ' }'


def buff_delta(d2, d1):
    """Trường của Buff cấp cao nhất d2 khác cấp 1 d1 (cho Hi); Buff lồng so từng trường, cờ true giữ ở cấp 1"""
    out = {}
    for k, v in d2.items():
        if v is True: continue
        if isinstance(v, dict):
            w = d1.get(k) if isinstance(d1.get(k), dict) else {}
            sub = {a: b for a, b in v.items() if b is not True and (a == '_dur' and num(b) != num(w.get(a, 0)) or a != '_dur' and (a not in w or num(b) != num(w[a])))}
            if sub: out[k] = sub
        elif k not in d1 or num(v) != num(d1[k]): out[k] = v
    return out


def tiers_of(s, maxlv):
    """Lên tầng JX2 (chiêu 1, chiêu 2; chủ dự án 23/12/2026: xác suất theo cấp chiêu của JX2 cộng May Mắn): chiêu sở hữu là chính nó hoặc
    chiêu con nối theo sau đầu tiên có SubSkill1ID/2ID. Mỗi tầng: tên (skill_res, qua timeline), xác suất theo cấp
    (skill_sub_skillN_probability), K = sát thương chiêu thay thế / chiêu sở hữu (theo % lực đánh), hiệu ứng xấu của chiêu thay thế
    khi khác chiêu sở hữu. Trả [] khi chiêu không có tầng"""
    seen, q, owner = set(), [s], None
    while q:
        x = q.pop(0)
        if not x or x['id'] in seen: continue
        seen.add(x['id'])
        if x.get('SubSkill1ID') or x.get('SubSkill2ID'): owner = x; break
        q += [DB.get(x[k]) for k in ('NextSkillID', 'FollowingSkillID') if x.get(k)]
    if owner is None: return []
    names = {t['slot']: t['name'] for t in (TL.get(s['id']) or {}).get('upgrade_tiers') or [] if t.get('name')}
    def dx(x, lv):
        return sum(J.mv(e, 'damage_factor_x', lv) or 0 for e in J.magics(x, 'damage') if e.get('magic') == 'damage_life')
    ob, _, och = J.states(owner, maxlv)[:3]
    out = []
    for k in (1, 2):
        v = DB.get(owner.get('SubSkill%dID' % k)) if owner.get('SubSkill%dID' % k) else None
        if v is None: continue
        P = [round((J.attr(owner, 'base', 'skill_sub_skill%d_probability' % k, lv) or 0) / 100.0, 3) for lv in range(1, maxlv + 1)]
        a, b = dx(owner, maxlv), dx(v, maxlv)
        if not (a and b):
            a, b = J.dmg_coef(owner, maxlv) or 0, J.dmg_coef(v, maxlv) or 0
        u = {'name': names.get(k) or re.sub(r'\s*\(chiêu \d\)\s*$', '', v['name']) + ' tầng %d' % (k + 1), 'k': round(b / a, 3) if a and b else 1, 'p': P}
        # nhịp tầng là đòn của chiêu con (SubSkillNID): gieo trúng trượt theo cột UseAR của chiêu con (Liên Xạ Thuật 735 gieo, chiêu con 759 không)
        u['use_ar'] = USEAR.get(v['id'], 1)
        # thức tầng cộng thẳng nhiều hơn thức gốc (damage_life Z: Tích Dương Kiếm Khí +3000, Xả Thân Thành Phật +500): SkillUp.Flat
        za, zb = J.dmg_z(owner, maxlv)[0] or 0, J.dmg_z(v, maxlv)[0] or 0
        if zb > za: u['flat'] = round(zb - za, 1)
        # thức tầng lấy lực đánh tối đa (state_maximumattack ở chiêu tầng hay chiêu nối ngay sau: Nhập Ma Cầu Phật, La Hán Phục Hổ)
        if any(e.get('magic') == 'state_maximumattack' for x in (v, DB.get(v.get('NextSkillID'))) if x for e in J.magics(x, 'state')): u['max_atk'] = True
        # thức tầng cộng phần tiềm năng nhiều hơn thức gốc (Thiếu Âm Quyết tầng 2 Thân pháp, Linh hoạt +2 mỗi điểm): SkillUp.AttrK
        ka = J.attr_k(owner, maxlv, ('damage',), ('damage_life',)) or {}; kb = J.attr_k(v, maxlv, ('damage',), ('damage_life',)) or {}
        if ka and kb:
            dk = {a: round(b - ka.get(a, 0), 4) for a, b in kb.items() if b - ka.get(a, 0) > 1e-3}
            if dk: u['attr_k'] = dk
        # phá phòng thêm (damage_attack_enemy_def_add): SkillUp.DefAdd
        def da(x): return sum((J.mv(e, 'damage_factor_z', maxlv) or 0) / 100 for e in J.magics(x, 'damage') if e.get('magic') == 'damage_attack_enemy_def_add')
        if da(v) > da(owner): u['def_add'] = round(da(v) - da(owner), 4)
        # thức tầng có phần công vũ khí lớn hơn (Khu Xà Côn Pháp tầng 2 F 125% so với 100%): SkillUp.WpnMul
        wa, wb = J.wpn_k(owner, maxlv), J.wpn_k(v, maxlv)
        if wa and wb and abs(wb / wa - 1) > 1e-3: u['wpn_mul'] = round(wb / wa, 4)
        # thức tầng tự mang bỏ qua phòng ngự lên người tung (state_ignore_defence của chiêu con Type 2 tự thân: Hồi Phong Kiếm Canh tầng 2, 3
        # là 10%, 20% trong 7 giây, script server 回风剑罡(子招1), (子招2)): SkillUp.Buff.Pen, xác suất mỗi đòn bỏ qua hết phòng như dòng đồ
        pen = sum(J.mv(e, 'damage_factor_z', maxlv) or 0 for e in J.magics(v, 'state') if e.get('magic') == 'state_ignore_defence')
        if pen > 0: u['buff'] = {'Pen': round(pen / 100, 4), '_dur': J.persist(v, maxlv) or 2}
        vb, _, vch = J.states(v, maxlv)[:3]
        if vb and (vb != ob or vch != och):
            u['debuff'] = dict(vb)
            if vch is not None and vch < 1: u['debuff']['Chance'] = round(vch, 2)
            u['dur'] = J.persist(v, maxlv) or J.persist(owner, maxlv) or 2
        out.append(u)
    return out


def procs_cs(sid):
    """SkillDef.Procs từ khóa 'procs' của bảng chỉnh tay: danh sách dict trường ProcLine (Kind, Id, V, Chance, Dur, On, Self, Buff)"""
    out = [proc_cs(p) for p in OVR.get(sid, {}).get('procs') or []]
    return ('Procs = new[] { ' + ', '.join(out) + ' }') if out else None


def proc_cs(p):
    """Một ProcLine C# từ dict trường của nó"""
    parts = []
    for k, v in p.items():
        if k == 'Buff': parts.append('Buff = ' + buff_cs(v, None, True))
        elif k == 'VLv': parts.append('VLv = new double[] { %s }' % ', '.join(num(x) for x in v))
        elif k == 'K': parts.append('K = ' + jsmap6(v))
        elif k == 'KLv': parts.append('KLv = new JsMap<double[]> { %s }' % ', '.join('["%s"] = new double[] { %s }' % (a, ', '.join(repr(round(x, 6)) for x in b)) for a, b in v.items()))
        else: parts.append('%s = %s' % (k, 'true' if v is True else 'false' if v is False else cs(v) if isinstance(v, str) else num(v)))
    return 'new ProcLine { ' + ', '.join(parts) + ' }'


# Tên hiệu ứng dựng bằng code (SkillFx, chỉ dùng khi chiêu chưa có hiệu ứng gốc JX2) và icon dự phòng theo loại chiêu
FX = {'strike': 'slash', 'nova': 'whirl', 'buff': 'guard', 'heal': 'light', 'passive': '', 'dash': 'blink', 'summon': 'light'}
ICON = {'strike': 'quyen', 'nova': 'taodia', 'bolt': 'thaicuc', 'blast': 'trienmong', 'buff': 'vonga', 'heal': 'phatquang', 'passive': 'kiemkinh',
        'dash': 'ngukiem', 'summon': 'phatquang'}
ATTACK = ('strike', 'nova', 'bolt', 'blast', 'dash')
# Nền chiến đấu JX2 (23/12/2026): hệ số đúng X% của JX2, bỏ sàn và trần (trước: sàn cả lần tung 1,2, trần mỗi nhát 24 / 30, sàn nhịp vùng 0,3)
COEF_LO, COEF_HI_MAX, COEF_LO_MAX = 0, 1e9, 1e9
TICK_LO = 0
# Hệ số chỉnh tay trong OVR viết theo thang cũ (X% × 1,5 + Z × 3/800): đổi sang thang JX2 bằng cách chia OLD_KX
OLD_KX = 1.5
DMG_POINT_MAX = 200                               # [quy đổi] điểm sát thương tâm pháp lớn hơn mức này là đơn vị khác (Thiếu Lâm đao pháp), bỏ qua
DPS_ATTR_MAX = 1.5                                 # [quy đổi] trần phần độc cộng theo tiềm năng ở 300 điểm (lần công mỗi giây)
SK_SUB = (1900,)                                   # chiêu con tự phát (Linh Kiếm của Vạn Kiếm Hóa Vũ Trận): script ghi cost_momentum nhưng không thu sát khí

# Chỉnh tay sau khi rà (catalog/rules/ra-soat-chieu.md): chiêu có cơ chế JX2 mà mô hình chung không đọc ra. Khóa là id chiêu JX2,
# giá trị ghi đè trường của to_game ở cấp cao nhất (và cấp 1 nếu có cùng khóa); 'why' là lý do hiện trong bảng rà soát.
OVR = {
    # Hấp Tinh Trận (Đường Môn, sát khí): cơ quan bay 12 giây, mỗi 2 giây bắn 5 Hấp tinh châm (chiêu 521) [C mô tả]
    74: {'kind': 'blast', 'range': 7, 'radius': 3, 'ticks': 6, 'every': 2, 'coef': 3.6, 'cast': 1.0, 'impact': 0.6, 'why': 'cơ quan Hấp Tinh bay 12 giây, mỗi 2 giây bắn châm (chiêu 521): vùng 6 nhịp'},
    # Thiên La Địa Võng (bẫy lưới): chạm bẫy thì lưới chụp xuống giữ 12 giây (Vô Song: 8 giây) [C mô tả]
    # Bẫy mật tịch môn phái là bẫy duy nhất đặt xa được, 5 ô (Skills.TRAP_BOOK; chủ dự án 22/12/2026: bẫy khác chỉ 1 ô quanh người)
    404: {'debuff': {'Root': True}, 'debuff_dur': 12, 'range': 5, 'why': 'lưới chụp giữ chân 12 giây; bẫy mật tịch đặt xa 5 ô'},
    984: {'debuff': {'Root': True}, 'debuff_dur': 12, 'why': 'lưới chụp giữ chân 12 giây'},
    # Bốn chiêu mật tịch sơ cấp bộ sinh chưa đọc được cơ chế (chủ dự án duyệt ở trang "Duyệt Mật Tịch JX2" vòng 3, 22/12/2026;
    # số từ script 秘籍武功/*.lua của server)
    # Phụ Kỳ Lệnh: cắm cờ 3 phút, sinh lực dưới 5% (cấp 1) tới 25% (cấp 10) thì phòng thủ nội công +35%, ngoại công +35% tới +50%
    1203: {'kind': 'buff', 'buff': {'LowHp': 0.25, 'LowDefP': 0.5, 'LowMdefP': 0.35}, 'buff_dur': 180,
           'lo': {'buff': {'LowHp': 0.05, 'LowDefP': 0.35, 'LowMdefP': 0.35}}, 'why': 'cờ 3 phút: máu dưới 5–25% thì phòng thủ +35–50% (script 负旗令(子).lua)'},
    # Hồi Phong Liệt Diệm: game chưa có nộ khí của Minh Giáo, quy sang tốc ra đòn: 4 + cấp giây, +2% mỗi cấp
    # Script JX2 của ba chiêu dưới không có giãn cách (tung lại bất cứ lúc nào, chỉ tốn nội lực): hồi chiêu bằng thời gian tăng sức
    1202: {'kind': 'buff', 'buff': {'Haste': 0.2}, 'buff_dur': 14, 'cd': 14, 'lo': {'buff': {'Haste': 0.02}, 'buff_dur': 5, 'cd': 5},
           'why': 'nộ khí quy sang tốc ra đòn: tăng sức 4 + cấp giây, tốc ra đòn +2% mỗi cấp (duyệt vòng 3)'},
    # Túy Mộng Ngâm: vũ đạo 10 giây, kẻ đánh trúng có 10% mỗi cấp bị ngủ 2 giây; hồi 5% sinh lực theo xác suất tới 15% ở cấp 10
    1194: {'kind': 'buff', 'buff': {'HurtStun': 1.0, 'HurtStunDur': 5, 'HurtHeal': 0.15}, 'buff_dur': 10, 'cd': 10,
           'lo': {'buff': {'HurtStun': 0.1, 'HurtStunDur': 5, 'HurtHeal': 0.0}}, 'why': 'kẻ đánh trúng bị ngủ 5 giây (chủ dự án chốt 24/12/2026), 10% mỗi cấp; hồi 5% sinh lực theo xác suất (duyệt vòng 3)'},
    # Phồn Hoa Mậu: tăng sức 10 giây, kẻ đánh trúng bị chậm 3% và giảm công, phòng 1% mỗi cấp trong 3 giây; xác suất kéo dài thành 15 giây
    1253: {'kind': 'buff', 'buff': {'HurtSlow': 0.3, 'HurtDown': 0.1, 'HurtDur': 3, 'HurtExtend': 0.15}, 'buff_dur': 10, 'cd': 10,
           'lo': {'buff': {'HurtSlow': 0.03, 'HurtDown': 0.01, 'HurtDur': 3, 'HurtExtend': 0.0}}, 'why': 'kẻ đánh trúng bị chậm và suy yếu 3 giây; xác suất kéo dài tăng sức thành 15 giây (duyệt vòng 3)'},
    1432: {'debuff': {'Root': True}, 'debuff_dur': 8, 'why': 'lưới chụp giữ chân 8 giây'},
    # Vạn Tướng Thần Công (Nga My Phật gia, sát khí): đồng đội vô địch, tự thân hấp thụ sát thương; sát thương lan tỏa mỗi 3 giây chưa có
    89: {'kind': 'buff', 'buff': {'Shield': 3, 'Dr': 0.3, 'Speed': 0.3}, 'buff_dur': 30, 'why': 'vô địch, hấp thụ sát thương: quy về khiên và giảm sát thương; sát thương lan tỏa mỗi 3 giây chưa làm'},
    # Liên Hoàn Toàn Long Thương, Vô Cực Phong Lôi Quyết (sát khí): múa thương / phong lôi quanh thân, mỗi nửa giây gây sát thương [C mô tả]
    732: {'kind': 'nova', 'radius': 3, 'ticks': 20, 'every': 0.5, 'coef': 1.8, 'cast': 1.0, 'impact': 0.5, 'why': 'múa thương 10 giây, mỗi nửa giây sát thương quanh thân'},
    # Bôn Lang Thương: lao tới rồi gầm ra đầu sói (chiêu con 748, đạn 401), "Tấn công cùng lúc 2 mục tiêu" [C mô tả]
    724: {'count': 2, 'why': 'đầu sói trúng cùng lúc tối đa 2 mục tiêu'},
    1032: {'kind': 'nova', 'radius': 3, 'ticks': 12, 'every': 0.5, 'coef': 2.4, 'cast': 1.0, 'impact': 0.5, 'why': 'phong lôi 6 giây quanh thân, mỗi nửa giây sát thương'},
    # Bá Vương Tường Phụng Tiễn (sát khí): phượng hoàng lửa bay tới, mỗi giây phóng 16 mao tiễn (chiêu 556) [C mô tả]
    745: {'kind': 'blast', 'radius': 3, 'ticks': 10, 'every': 1, 'coef': 3.0, 'cast': 3.5, 'impact': 0.86, 'push': 2, 'why': 'phượng hoàng bay tới rồi mỗi giây phóng mao tiễn (chiêu 556): vùng 10 nhịp'},
    # Vô Ảnh Ma Cổ (sát khí): Ma Cổ bay chậm 15 giây, mỗi giây biến hóa đánh một kẻ địch ngẫu nhiên [C mô tả]
    774: {'kind': 'blast', 'radius': 3, 'ticks': 15, 'every': 1, 'coef': 2.4, 'cast': 3.5, 'impact': 0.86, 'why': 'Ma Cổ bay chậm 15 giây, mỗi giây đánh một kẻ địch quanh nó: vùng 15 nhịp'},
    # Dương Gia Cung Kỵ (chủ dự án 22/12/2026). Lưu Quang Tuyệt Ảnh Tiễn: 12 hàng tiễn, mỗi hàng 5 mũi tỏa hẹp 0,5 rad, nên kẻ địch
    # cách dưới khoảng 5,6 ô dính đủ 5 mũi, xa hơn dính 3. Trúng đủ một chiêu lấy khoảng 35–40% máu một bản sao Dương Gia Cung Kỵ
    # trên lôi đài (cấp 55 chiêu cấp 1, cấp 73 chiêu cấp 7)
    744: {'beats': [(round(0.2 + i * 0.06, 2), 1) for i in range(12)], 'impact': 0.2, 'count': 5, 'spread': 0.5, 'coef': 0.85, 'lo': {'coef': 0.75},
          'why': '12 hàng tiễn, mỗi hàng 5 mũi tỏa hẹp: trúng 3 tới 5 nhịp mỗi hàng'},
    # Toái Kim Tiễn: đẩy lùi 2,5 ô (thêm 1,5 ô so với dữ liệu JX2) và choáng ngắn làm khựng, ngắt chiêu đang ra
    741: {'push': 2.5, 'debuff': {'Stun': True}, 'debuff_dur': 0.5, 'blast': 2, 'cd': 0.05,
          'why': 'đẩy lùi 2,5 ô, choáng 0,5 giây làm khựng và ngắt chiêu đang ra; chủ dự án 28/12/2026: bỏ hồi chiêu (một nhịp 0,05 giây, hồi chiêu 0 '
                 'trong lõi là đòn thường), chạm mục tiêu hay vật cản thì nổ, đánh và đẩy lùi mọi kẻ địch trong 2 ô quanh mục tiêu'},
    # Kỳ Môn Thuẫn: không niệm, bấm là phát; 10 mũi tên tỏa vòng cung 150 độ (đứng sát dính cả 10), kèm thế đứng 10 giây vẫn đi được
    # với tốc chạy 20% và tăng phòng thủ cho bản thân. Suốt thế đứng: khiên chặn mọi đòn bay của địch (mô tả JX2 "bức tường chắn"), mỗi
    # giây bắn thêm một loạt 10 mũi như lúc bấm, hệ số giữ nguyên (chủ dự án chốt 22/12/2026, chiều)
    739: {'kind': 'bolt', 'range': 7, 'radius': 0.5, 'count': 10, 'spread': 2.618, 'cast': 0.3, 'impact': None, 'ticks': None, 'every': None,
          'coef': 1.0, 'stance': {'Slow': 0.8, 'DefP': 0.5, 'Block': True, 'CastDel': True}, 'stance_dur': 10,
          'lo': {'coef': 0.6, 'stance': {'Slow': 0.8, 'DefP': 0.3, 'Block': True, 'CastDel': True}}, 'cs': {'Volley': 1},
          'why': 'không niệm; thế đứng 10 giây đi được với tốc 20%, tăng phòng thủ, khiên chặn đòn bay, mỗi giây một loạt 10 mũi tỏa 150 độ (chủ dự án 22/12/2026)'},
}

# Bảng chỉnh tay theo nhóm phái (rà soát 22/12/2026): mỗi tệp Tools/Jx2Gen/ovr_<nhóm>.py khai báo dict OVR cùng định dạng, nạp đè lên
# bảng trên. Khóa thêm: 'cs' là trường C# ghi thẳng (dict tên trường → giá trị số, chuỗi hoặc bool; ví dụ {'Arc': 120}); với chiêu bị động,
# 'passive': ({khóa: giá trị cấp 1}, {khóa: giá trị cấp cao nhất}) thay cho phần đọc tự động. Khóa 'lvtab': {trường LvTab: [trị số cấp 1, cấp 2…]}
# đè lên bảng theo cấp (SkillDef.LvTab, trường như "Coef", "Cd", "Buff.Haste", "Debuff.Chance", "Passive.hpP"). Giá trị '__bo__' bỏ khóa đó
# khỏi bảng chỉnh tay đã có (bỏ chỉnh tay ở bảng trên mà không phải sửa nó); entry chỉ còn '__bo__' thì bỏ cả entry. Khóa 'dtok':
# {chỗ trống i: {'Z': [trị số theo cấp]}} đè chỗ trống của mô tả JX2 (SkillDescJx2.cs) cho khớp số liệu đã chốt
import glob as _glob, importlib.util as _iu  # noqa: E402
for _fn in sorted(_glob.glob(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'ovr_*.py'))):
    _sp = _iu.spec_from_file_location(os.path.basename(_fn)[:-3], _fn); _m = _iu.module_from_spec(_sp); _sp.loader.exec_module(_m)
    for _k, _v in _m.OVR.items():
        _o = dict(OVR.get(_k, {}), **_v)
        _o = {k: v for k, v in _o.items() if not (isinstance(v, str) and v == '__bo__')}
        if _o: OVR[_k] = _o
        else: OVR.pop(_k, None)



# Dương Gia Cung Kỵ (chủ dự án 22/12/2026): tên không tự xuyên mục tiêu, chỉ xuyên nhờ yếu quyết Cung Pháp quyết khảm trong Mật Tịch
# (Skills.PIERCE_YQ); tên bay xa gấp BOW_FLY lần quãng cũ, tầm tung giữ nguyên, để đánh kiểu vừa chạy vừa bắn
BOW_ROUTE, BOW_FLY = 18, 2.0


def bow(G):
    G = dict(G); G.pop('pierce', None)
    rng = G.get('range') or RANGE_MAX
    # 'fly_jx' (chỉnh tay): quãng bay đúng bảng đạn JX2, không nhân BOW_FLY (phượng Bá Vương bay 10 giây, 26/12/2026)
    G['fly'] = G['fly_jx'] if G.get('fly_jx') else round(BOW_FLY * (G.get('fly') or (rng + 1.2) / rng), 2)
    return G


SV_MAGIC = {'SKILL_MAGIC_DAMAGE_ATTRIB': 'damage', 'SKILL_MAGIC_STATE_ATTRIB': 'state', 'SKILL_MAGIC_IMME_ATTRIB': 'imme'}


def server_level_data(s, t):
    """Thay level_data của chiêu s bằng số script server của bản ghi timeline t (mảng theo cấp, một số là mọi cấp như nhau); False nếu
    timeline không có số script"""
    raw = t.get('raw') or {}
    mg = raw.get('script_magic_by_level'); at = raw.get('script_attrs_by_level')
    if mg is None and at is None: return False
    # mảng server dài tới cấp mở rộng qua mật tịch (Thiên Cân Hạp 17 cấp, chiêu chỉ có 7): cắt về đúng số cấp của chiêu
    n = int(s.get('MaxLevel') or (t.get('levels') or {}).get('max') or (t.get('levels') or {}).get('array_len') or 1)
    pts = lambda v: [[i + 1, x] for i, x in enumerate((v if isinstance(v, list) else [v] * n)[:n])]
    old = s.get('level_data') or {}
    grp = {e['attr']: g for g in ('base', 'cost', 'missle') for e in old.get(g, []) or [] if e.get('attr')}
    new = {'base': [], 'cost': [], 'missle': [], 'damage': [], 'state': [], 'imme': []}
    for a, v in (at or {}).items():
        g = grp.get(a) or ('cost' if a.startswith('cost_') else 'missle' if a.startswith('missle_') else 'base')
        new[g].append({'attr': a, 'points': pts(v)})
    for k, g in SV_MAGIC.items():
        for e in (mg or {}).get(k) or []:
            new[g].append(dict({'magic': e.get('magic')}, **{f: pts(v) for f, v in e.items() if f != 'magic'}))
    s['level_data'] = new
    return True


def former_of(s):
    """Chiêu phải ra ngay trước (FormerSkillID): [id] hoặc [a, b] khi ghép a × 1024 + b; [] nếu không có"""
    v = int(s.get('FormerSkillID') or 0)
    if v <= 0: return []
    if v in ALL: return [v]
    return [x for x in (v >> 10, v & 1023) if x in ALL]


CC_KEYS = ('ccStun', 'ccRoot', 'ccKnock', 'ccSlow')
CC_BUFF = ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')
MERGE_BUFF = CC_BUFF + ('Basic', 'Pen', 'PtPen', 'Immune')


def cc_merge(G, auto):
    """Tăng sức chỉnh tay (OVR 'buff') vẫn nhận kháng khống chế theo JX2 (Vô Tướng Thần Công, Thái Ất Tiêu Diêu Công, Sát ý, Túy Điệp)"""
    if G.get('kind') not in ('buff', 'heal') or not auto.get('buff'): return
    add = {k: v for k, v in auto['buff'].items() if k in MERGE_BUFF and k not in (G.get('buff') or {})}
    if add: G['buff'] = dict(G.get('buff') or {}, **add)


OVR_R = {}   # id chiêu → tỉ lệ hệ số chỉnh tay / hệ số tự sinh ở cấp cao nhất (ovr gọi cho cấp cao nhất trước, cấp 1 dùng lại)


def ovr(sid, G, why, lo=False):
    """Ghi đè theo OVR; lo=True là số liệu cấp 1 (khóa trong 'lo' đè khóa chung). Giá trị None là bỏ trường đó"""
    o = OVR.get(sid)
    if not o: return G
    G = dict(G)
    keys = dict(o)
    if lo: keys.update(o.get('lo', {}))
    r_hi = OVR_R.get(sid) if lo else None
    for k, v in keys.items():
        if k == 'why': why.append(v + ' [chỉnh tay]')
        elif k == 'lo': continue
        elif v is None: G.pop(k, None)
        elif k == 'coef' and not o.get('raw'):
            # Hệ số chỉnh tay theo thang cũ: giữ tỉ lệ so với hệ số tự sinh cùng thang cũ (X% × 1,5 + Z × 3/800), áp lên số JX2 thô. Tỉ lệ
            # tính một lần ở cấp cao nhất; cấp 1 không ghi 'coef' riêng thì dùng lại đúng tỉ lệ đó (trước tính lại ở cấp 1 nên hệ số
            # bằng nhau mọi cấp). Trị số cộng thẳng (Flat, FlatNpc) chỉ nhân tỉ lệ của cấp cao nhất (trước nhân cả tỉ lệ cấp 1, có khi
            # hai lần, nên FlatNpc cấp 1 lớn gấp chục lần cấp cao nhất: Vạn Kiếm Hóa Vũ Trận 267.147 → 20.000; rà soát 24/12/2026)
            a = G.get('auto_raw') or 0; z = G.get('flat') or 0; old = a * OLD_KX + z * J.KZ
            if lo and 'coef' not in o.get('lo', {}) and r_hi is not None: r = r_hi
            else: r = v / old if old > 0 else 1 / OLD_KX
            G[k] = round(a * r if a > 0 else (v / OLD_KX if old <= 0 else 0), 4)
            rf = r if not lo else (r_hi if r_hi is not None else 1)
            if z: G['flat'] = round(z * rf, 1)
            if G.get('flat_npc'): G['flat_npc'] = round(G['flat_npc'] * rf, 1)
            if not lo: OVR_R[sid] = r
        else: G[k] = v
    if o.get('kind') in ('nova', 'blast', 'buff') and 'beats' in G and 'ticks' in o: G.pop('beats', None)
    if o.get('kind') == 'buff':
        for k in ('beats', 'ticks', 'every', 'impact', 'debuff'): G.pop(k, None)
        G['coef'] = 0
    return G


def tags_of(G):
    k = G['kind']; d = G.get('debuff') or {}
    t = []
    if k == 'strike': t.append('single' if G.get('radius', 1) <= 0.5 else 'aoe')
    elif k == 'bolt': t.append('aoe' if G.get('count') or G.get('pierce') or G.get('blast') else 'single')
    elif k in ('nova', 'blast'): t.append(('single' if k == 'blast' and G.get('radius', 1) <= 0.5 else 'aoe') if G.get('coef', 0) > 0 else 'control')
    elif k == 'dash': t.append('mobility')
    if G.get('trap'): t.append('trap')
    elif k in ('buff', 'heal'): t.append('buff')
    elif k == 'summon': t.append('summon')
    d2 = G.get('debuff2') or {}
    if (d.get('Stun') or d.get('Root') or d2.get('Stun') or d2.get('Root')) and 'control' not in t: t.append('control')
    return t or ['buff']


# Chiêu mật tịch (đợt MT3, docs/thiet-ke/jx2-yeu-quyet-mat-tich.md mục 6.2): id chiêu → cấp đeo của cuốn dạy nó. Không học ở sư phụ,
# có khi mang cuốn có từ 1 thành, cấp chiêu bằng số thành (lõi: SkillDef.Book, Game.SyncBookSkills). Đợt MT3 chỉ sách sư môn sơ cấp;
# vòng M1 (docs/thiet-ke/mat-tich-day-du.md) thêm trung cấp, Chân Quyển, Bí Điển và chiêu chung route 0
BOOK_SK = {}
# Chiêu chung của mật tịch phổ thông cao (Tu La Công … Triêm Y Thập Bát Điệt), Ngũ Hành, Bách Thảo, Tứ Linh: Branch = null, Sect = R0_SECT
# (không phái nào, để không lọt vào bộ chiêu Tân Thủ hay Skills.BookOf của phái nào); lõi coi Branch null là dùng được ở mọi hệ phái
ROUTE0_BOOK = set(range(459, 466)) | {495, 496, 967, 968, 969, 970}
R0_SECT, R0_ELEM, R0_COLOR = 'chung', 'vo', '#e8d9a8'
# Chiêu chủ động bậc trên mà mô hình chung chỉ ra chiêu tiện ích (không tung được) trong khi chiêu sơ cấp cùng hệ phái đã có bảng chỉnh tay
# (Phụ Kỳ, Túy Mộng, Phồn Hoa): kế thừa bảng của chiêu sơ cấp, vì chiêu chủ động gần như không đổi qua các bậc (mat-tich-day-du.md mục
# 3.1, tier_diff); chỗ server khác số giữa hai bậc ghi ở BOOK_INHERIT_ADJ (Hồng Trần Túy Mộng Ngâm duy trì 10 thành 15 giây)
BOOK_INHERIT = {1300: 1203, 1458: 1203, 30255: 1203, 1305: 1194, 1462: 1194, 30259: 1194, 1308: 1253, 1464: 1253, 30261: 1253,
                1296: 1202, 1456: 1202, 30253: 1202}
# Hồi Phong Trảm Nhật Công (route 25 bậc trên, vòng M4 rà lại): mô hình chung đọc chiêu tán ra 1298 (imme_life_percent_add 1%) thành chiêu
# hồi máu theo lực đánh, mất phần nộ khí. Script server giữ cơ chế của Hồi Phong Liệt Diệm (state_diffuse_skill_effect, chiêu tán 1290 →
# 1298), chỉ khác: duy trì 1 → 12 giây thay 1 → 10, và chiêu tán thêm hồi 1% sinh lực. Kế thừa bảng chỉnh tay của 1202 (nộ khí quy ra tốc
# ra đòn, 4 + thời gian JX2 giây, hồi chiêu bằng thời gian) cộng hồi 1% sinh lực mỗi giây trong lúc tăng sức [quy đổi]
_HP_DUR = [4 + x for x in (1, 2, 3, 5, 6, 7, 8, 10, 11, 12)]
_HP_ADJ = {'buff': {'Haste': 0.2, 'HpRegenP': 0.01}, 'buff_dur': _HP_DUR[-1], 'cd': _HP_DUR[-1], 'radius': 0,
           'lo': {'buff': {'Haste': 0.02, 'HpRegenP': 0.01}, 'buff_dur': _HP_DUR[0], 'cd': _HP_DUR[0]}, 'lvtab': {'Buff.Dur': _HP_DUR, 'Cd': _HP_DUR}}
BOOK_INHERIT_ADJ = {1305: {'buff_dur': 15}, 1462: {'buff_dur': 15}, 30259: {'buff_dur': 15}, 1296: _HP_ADJ, 1456: _HP_ADJ, 30253: _HP_ADJ}


def learn_cs(s, maxlv):
    """Unlock, Lv (cấp nhân vật cho từng cấp chiêu), Req (chiêu cần trước) theo script sư phụ JX2; chiêu mật tịch thì cấp đeo của sách"""
    if s['id'] in BOOK_SK: return ['Unlock = %d' % BOOK_SK[s['id']], 'Book = true']
    # chiêu không do sư phụ dạy (đòn thường thay thế của Long Trảo Thủ, Thất Bảo Chiếu Pháp): không học được, cấp theo chiêu gốc
    if s['id'] not in LEARN: return ['Unlock = 0']
    rec = LEARN[s['id']]
    lv = JL.levels(rec, maxlv)
    f = ['Unlock = %d' % lv[0], 'Lv = new double[] { %s }' % ', '.join(str(x) for x in lv)]
    req = [(a, b) for a, b in rec['req'] if a in LEARN]
    if req:
        f.append('Req = new JsMap<double> { %s }' % ', '.join('["jx%d"] = %d' % (a, b) for a, b in req))
        if rec.get('any'): f.append('ReqAny = true')
    return f


# Tốc xuất chiêu theo nhánh: thời gian thi triển chiêu tấn công (không gồm đòn thường) nhân hệ số này. Cái Bang Ô Y (bổng) chậm 20% theo
# chủ dự án 23/12/2026 (tốc 0,8 lần, tức thời gian gấp 1 / 0,8)
CAST_K = {'jx12': round(1 / 0.8, 4)}


def skill_cs(s, sid, sect, branch, elem, color, dmg, unlock, basic=False, sub_basic=False):
    f = ['Id = "%s"' % sid, 'Sect = "%s"' % sect, 'Branch = %s' % ('null' if branch is None else '"%s"' % branch)]
    if basic:
        # Đòn thường của hệ: theo đòn thường của các phái trong lõi (tầm theo UseRange của đòn thường JX2 theo vũ khí)
        kind = 'bolt' if (s.get('UseRange') or 0) > MELEE else 'strike'
        rng = max(RANGE_MIN, min(RANGE_MAX, (s.get('UseRange') or 96) / UNIT))
        f += ['Max = 20', 'Elem = "%s"' % elem, 'Name = "Đánh thường"', 'Kind = "%s"' % kind, 'Tags = new[] { "single" }', 'Unlock = %d' % unlock,
              'Range = %s' % num(rng), 'Radius = %s' % num(round(max(1.0, rng - 0.4), 2) if kind == 'strike' else 0.5), 'Cd = 0', 'Mp = 0',
              'Cast = %s' % num(BASIC_CAST), 'Coef = %s' % num(BASIC_COEF)]
        if sid == 'jxb%d' % BOW_ROUTE: f.append('Fly = %s' % num(bow({'kind': 'bolt', 'range': rng})['fly']))
        # đòn thường JX2 1–17 đều có UseAR 1 (gieo trúng trượt); giữ kiểm để bảng server đổi thì tệp sinh theo
        if not USEAR.get(s['id'], 1): f.append('UseAR = false')
        f += [
              'Fx = "%s"' % (FX['strike'] if kind == 'strike' else ('petal' if dmg == 'noi' else 'arrow')), 'Color = "%s"' % color, 'Icon = "%s"' % ICON[kind], 'Desc = "Đòn thường."']
        return '            new SkillDef { ' + ', '.join(f) + ' },', kind
    jmax = int(s.get('MaxLevel') or 10)
    maxlv = max(2, min(20, jmax))
    # ngũ hành chỉnh tay (OVR 'elem': Phục Hổ Khí Công, Cà Sa Phục Ma ngũ hành Không), 'cs' Elem làm trùng trường
    elem = OVR.get(s['id'], {}).get('elem', elem)
    lo = J.model(DB, s, 1); hi = J.model(DB, s, AT or maxlv)
    why = []
    # chiêu tiện ích mà bảng chỉnh tay cho loại khác (Đoạn Vân Quyết thành tăng sức, Hoàn Thần Thuật thành hồi máu) thì sinh như chiêu chủ động
    if hi['kind'] == 'passive' or (hi['kind'] == 'utility' and 'kind' not in OVR.get(s['id'], {})):
        f += ['Max = %d' % maxlv, 'Elem = "%s"' % elem, 'Name = %s' % cs(s['name']), 'Kind = "passive"']
        if hi['kind'] == 'utility':
            # Chiêu tiện ích JX2 chưa có cơ chế trong game (chế tạo, gu nuôi, thú nuôi, đổi cách dùng, ngắt cầm khúc...): giữ trong bảng,
            # không tung được, không có tác dụng
            f += ['Tags = new[] { "utility" }'] + learn_cs(s, maxlv) + ['Passive = new JsMap<double>()']
            why.append('tiện ích JX2 chưa có cơ chế trong game: giữ làm bị động không tác dụng')
        else:
            plo, phi = passive_of(s)
            if 'passive' in OVR.get(s['id'], {}):
                # tâm pháp chỉnh tay vẫn nhận kháng khống chế của JX2 (Tiêu Dao Du giảm ảnh hưởng làm chậm)
                jlo, jhi = plo, phi
                plo, phi = (dict(x) for x in OVR[s['id']]['passive']); why.append(OVR[s['id']].get('why', 'bị động chỉnh tay') + ' [chỉnh tay]')
                for k in CC_KEYS:
                    if k in jhi and k not in phi: plo[k], phi[k] = jlo[k], jhi[k]
            klo, khi = passive_k(s)
            if any(k.startswith('haste.') for k in khi):
                hc = haste_cap(s)
                if hc: plo = dict(plo, hasteCap=hc[0]); phi = dict(phi, hasteCap=hc[1])
            if any(k.startswith('burst.') for k in khi):
                hc = haste_cap(s, ('state_burst_enhance_rate',))
                if hc: plo = dict(plo, burstCap=hc[0]); phi = dict(phi, burstCap=hc[1])
            # PassiveK ghi 6 chữ số lẻ (tốc thi triển 0,0005 mỗi điểm; num() chỉ giữ 3 nên thành 0,001)
            f += ['Tags = new[] { "buff" }'] + learn_cs(s, maxlv) + ['Passive = ' + jsmap(plo)] + (['PassiveK = ' + jsmap6(klo)] if khi else [])
            f.append('Hi = new SkillLv { Passive = %s%s }' % (jsmap(phi), ', PassiveK = ' + jsmap6(khi) if khi else ''))
            f += passive_lines_cs(OVR.get(s['id'], {}))
        desc = OVR.get(s['id'], {}).get('desc') or clean((s.get('client') or {}).get('Desc'))
        for k, v in (OVR.get(s['id'], {}).get('cs') or {}).items():
            f.append('%s = %s' % (k, 'true' if v is True else 'false' if v is False else cs(v) if isinstance(v, str) else num(v)))
        if procs_cs(s['id']): f.append(procs_cs(s['id']))
        f += ['Fx = ""', 'Color = "%s"' % color, 'Icon = "kiemkinh"', 'Desc = %s' % cs(desc)]
        if s['id'] in YQ: f.insert(len(f) - 1, 'Yq = %s' % cs(YQ[s['id']]))
        NOTES[sid] = why
        return '            new SkillDef { ' + ', '.join(f) + ' },', hi['kind']
    G, w2 = J.to_game(hi); why += w2
    G['auto_raw'] = G.get('coef') or 0; G['flat'] = hi.get('flat') or 0; G['flat_npc'] = hi.get('flat_npc') or 0
    OVR_R.pop(s['id'], None)
    G = ovr(s['id'], G, why)
    cc_merge(G, J.to_game(hi)[0])
    g1, _ = J.to_game(lo); g1m = g1
    g1['auto_raw'] = g1.get('coef') or 0; g1['flat'] = lo.get('flat') or 0; g1['flat_npc'] = lo.get('flat_npc') or 0
    same = g1['kind'] == G['kind'] and bool(g1.get('beats')) == bool(G.get('beats')) and bool(g1.get('ticks')) == bool(G.get('ticks'))
    if not same:
        # cấp 1 khác cấu trúc cấp cao nhất: chép cấu trúc nhưng giữ hệ số mỗi nhát và hiệu ứng xấu của chính cấp 1
        g1 = dict(G)
        # trị số tự sinh và trị số cộng thẳng là của chính cấp 1 (G đã nhân tỉ lệ chỉnh tay; chép sang rồi ovr cấp 1 nhân lần nữa thì FlatNpc
        # cấp 1 gấp mấy lần cấp cao nhất: Bá Vương Tường Phụng 140.000 → 70.000; rà soát 24/12/2026)
        g1['auto_raw'], g1['flat'], g1['flat_npc'] = g1m.get('auto_raw') or 0, g1m.get('flat') or 0, g1m.get('flat_npc') or 0
        if (g1m.get('coef') or 0) > 0 and (G.get('coef') or 0) > 0: g1['coef'] = g1m['coef']
        if g1m.get('debuff') and G.get('debuff'): g1['debuff'] = g1m['debuff']; g1['debuff_dur'] = g1m.get('debuff_dur') or G.get('debuff_dur')
        for k in ('debuff2', 'debuff_k'):
            if g1m.get(k) and G.get(k): g1[k] = g1m[k]
        # thời gian ra chiêu của chính cấp 1 (JX2 đổi theo cấp, La Hán Quyền 0,44 → 0,72 giây); vùng theo nhịp giữ một động tác
        if not G.get('ticks') and g1m.get('cast'): g1['cast'] = g1m['cast']
    # tổng số nhát của cấp 1 (lõi chỉ có một bộ Beats theo cấp cao nhất: hệ số cấp 1 nhân tỉ lệ số nhát cấp 1 / cấp cao nhất)
    sk_lo = (sum(b[1] for b in g1m['beats']) if g1m.get('beats') else 1) if (g1m.get('coef') or 0) > 0 else None
    g1 = ovr(s['id'], g1, [], True) if s['id'] in OVR else g1
    cc_merge(g1, J.to_game(lo)[0])
    if s.get('Route') == BOW_ROUTE and G['kind'] == 'bolt':
        G, g1 = bow(G), bow(g1); why.append('tên không tự xuyên (chỉ xuyên nhờ yếu quyết Cung Pháp quyết), bay xa gấp %g lần [chủ dự án]' % BOW_FLY)
    kind = G['kind']
    f.append('Max = %d' % maxlv)
    if sub_basic: f.append('BasicSub = true')
    if kind in ATTACK and (hi.get('sk') or jmax >= 20): f.append('Ult = true')
    f += ['Elem = "%s"' % elem, 'Name = %s' % cs(s['name']), 'Kind = "%s"' % kind]
    f += ['Tags = new[] { %s }' % ', '.join('"%s"' % t for t in tags_of(G))] + learn_cs(s, maxlv)
    hl = int(s.get('HorseLimit') or 0)
    if hl in (1, 2): f.append('Horse = %d' % hl)
    H = []
    def both(name, a, b, fmt=num):
        f.append('%s = %s' % (name, fmt(a)))
        if b is not None and fmt(b) != fmt(a): H.append('%s = %s' % (name, fmt(b)))
    # Hồi chiêu, nội lực đọc thẳng (khung / 18); chiêu tấn công không ghi hồi chiêu: 1 giây (hồi chiêu 0 trong lõi là đòn thường)
    cd1, cd2 = lo['cd'], hi['cd']
    if cd1 <= 0 and cd2 <= 0: cd1 = cd2 = default_interval(s) / FPS
    if cd1 <= 0: cd1 = cd2 if cd2 > 0 else (CD_MIN if kind in ATTACK else 8)
    if cd2 <= 0: cd2 = cd1
    if kind in ATTACK: cd1, cd2 = max(CD_MIN, cd1), max(CD_MIN, cd2)
    if G.get('trap'): cd1, cd2 = max(J.TRAP_CD, cd1), max(J.TRAP_CD, cd2)
    # Hồi chiêu chỉnh tay (OVR 'cd', cấp 1 ở 'lo')
    if 'cd' in OVR.get(s['id'], {}): cd2 = OVR[s['id']]['cd']; cd1 = (OVR[s['id']].get('lo') or {}).get('cd', cd2)
    # Đòn thường thay thế (SkillDef.BasicSub): ra liền như đòn thường, không hồi chiêu
    if sub_basic: cd1 = cd2 = 0
    if G.get('follow') and G.get('ticks') and not (G.get('cs') or {}).get('Dance'):
        # Vùng quanh thân từ cầm khúc, vũ đạo, chiêu kéo dài: JX2 chỉ giữ một khúc, một điệu mỗi lúc; hồi chiêu ít nhất bằng thời gian vùng
        dur = G['ticks'] * G['every']; cd1, cd2 = max(dur, cd1), max(dur, cd2)
    sk_on = bool(hi.get('sk')) and s['id'] not in SK_SUB
    if hi.get('sk'):
        # Chiêu sát khí (trấn phái): JX2 tiêu ô sát khí theo cấp (SkillDef.Sk, Game.SatKhi.cs), không hồi chiêu, không nội lực. Hồi chiêu 0 trong
        # lõi là đòn thường nên giữ ít nhất CD_MIN (chủ dự án 27/12/2026 bỏ hồi chiêu 60 giây thay cho sát khí)
        cd1, cd2 = max(CD_MIN, cd1), max(CD_MIN, cd2)
        if sk_on: why.append('chiêu sát khí: tốn %g tới %g ô sát khí theo cấp, không hồi chiêu' % (lo['sk'], hi['sk']))
    # Nội lực đúng bảng JX2 (chủ dự án 23/12/2026: bỏ nén min(v, 20 + v / 4), không chỉnh lại thanh nội lực)
    mpc = lambda v: round(v)
    mp1, mp2 = mpc(lo['mp'] or 0), mpc(hi['mp'] or 0)
    beats = G.get('beats'); ticks = G.get('ticks')
    if kind in ATTACK:
        if ticks:
            c1, c2 = g1.get('coef', 0), G.get('coef', 0)
            if c2 > 0: c1 = max(TICK_LO, min(c1 or c2 * 0.4, c2)); c2 = max(c1, c2)
        else:
            # Hệ số mỗi nhát (nhịp đầu; nhịp sau nhân K theo tỉ lệ sát thương JX2 của nhát đó): tổng một lần tung là tổng các nhát như JX2
            p1 = g1.get('coef') if g1.get('coef') is not None else (lo['base_c'] or 0)
            p2 = G.get('coef') if G.get('coef') is not None else (hi['base_c'] or 0)
            if p2 <= 0 and p1 <= 0 and not G.get('debuff') and 'coef' not in OVR.get(s['id'], {}) and not hi.get('wpn_k'): p1, p2 = 1.0, 1.6; why.append('chiêu tấn công không đọc được hệ số: tạm 1,0 → 1,6')
            sk = sum(b[1] for b in beats) if beats else 1
            # hệ số chỉnh tay (OVR) giữ nguyên, không kẹp sàn, trần
            if (p2 > 0 or p1 > 0) and 'coef' not in OVR.get(s['id'], {}):
                # sàn: cả lần tung ít nhất COEF_LO; trần mỗi nhát COEF_LO_MAX ở cấp 1, COEF_HI_MAX ở cấp cao nhất
                if beats and sk_lo and sk_lo < sk: p1 *= sk_lo / sk
                p1 = max(COEF_LO / sk, min(COEF_LO_MAX, p1)); p2 = max(p1, min(COEF_HI_MAX, p2))
            c1, c2 = round(p1, 3), round(p2, 3)
    else:
        c1 = c2 = 0
    if kind == 'summon': c1, c2 = 0.6, 0.9
    both('Range', round(g1.get('range', 0), 3), round(G.get('range', 0), 3))
    both('Radius', round(g1.get('radius', 0), 2), round(G.get('radius', 0), 2))
    both('Cd', round(cd1, 3), round(cd2, 3))
    both('Mp', mp1, mp2)
    # Sát khí mỗi lần tung (cost_momentum theo cấp; bảng từng cấp đi vào LvTab "Sk")
    if sk_on: both('Sk', lo['sk'], hi['sk'])
    # Loại chiêu không tự tính thời gian ra chiêu (đổi loại bằng OVR): lấy đúng thời gian ra chiêu JX2 của cấp đó
    for d, m in ((G, hi), (g1, lo)):
        if 'cast' not in d and m.get('action') and m['action'] / FPS <= J.CAST_MAX: d['cast'] = round(max(J.CAST_MIN, m['action'] / FPS), 3)
    # Tốc xuất chiêu theo nhánh (CAST_K): thời gian thi triển chiêu tấn công nhân thêm, sau mọi chỉnh tay
    ck = CAST_K.get(branch, 1)
    if ck != 1 and kind in ATTACK and not basic:
        for d in ([G] if g1 is G else [G, g1]): d['cast'] = round(d.get('cast', 1) * ck, 3)
    # Đòn nhiều nhịp cũng ghi thời gian ra chiêu theo cấp: nhịp tính theo phần thời gian ra chiêu nên co giãn theo
    if ticks: f.append('Cast = %s' % num(G['cast']))
    else: both('Cast', g1.get('cast', G.get('cast', 1)), G.get('cast'))
    both('Coef', c1, c2)
    # Trị số cộng thẳng mỗi nhát (Z của damage_life, damage_life_monster; chiêu chỉnh tay đã nhân tỉ lệ ở ovr)
    if kind in ATTACK:
        f1, f2 = g1.get('flat') or 0, G.get('flat') or 0
        if f1 or f2: both('Flat', round(f1, 1), round(f2, 1))
        n1, n2 = g1.get('flat_npc') or 0, G.get('flat_npc') or 0
        if n1 or n2: both('FlatNpc', round(n1, 1), round(n2, 1))
        # Phần theo công vũ khí (JX2 damage_factor_f; SkillDef.WpnK)
        w1, w2 = lo.get('wpn_k') or 0, hi.get('wpn_k') or 0
        if w1 or w2: both('WpnK', round(w1, 4), round(w2, 4))
        # Phần sinh lực tối đa của mục tiêu khi đánh người (SkillDef.HpPct; quái nhận FlatNpc như JX2)
        h1, h2 = hp_pct(s, 1), hp_pct(s, AT or maxlv)
        if h1 or h2: both('HpPct', round(h1, 4), round(h2, 4))
        # Số mục tiêu tối đa mỗi nhịp của chiêu quanh thân, vùng (missle_damage_num)
        if kind in ('nova', 'blast'):
            d1, d2 = (J.missile(s, 1) or {}).get('dn') or 0, (J.missile(s, AT or maxlv) or {}).get('dn') or 0
            if d2 and d2 > 0: both('MaxHit', int(d1 or d2), int(d2))
    if G.get('impact') is not None and kind in ATTACK: f.append('Impact = %s' % num(G['impact']))
    # Nội lực theo phần nội lực tối đa (cost_mana_percent), tốn sinh lực (cost_life_percent)
    if lo.get('mp_p') or hi.get('mp_p'): both('MpP', round(lo.get('mp_p') or 0, 4), round(hi.get('mp_p') or 0, 4))
    if lo.get('hp_cost') or hi.get('hp_cost'): both('HpCost', round(lo.get('hp_cost') or 0, 4), round(hi.get('hp_cost') or 0, 4))
    if kind in ATTACK:
        # phá phòng; hệ số cộng thêm lên quái cùng thang với Coef; xác suất đánh lui của vùng theo nhịp
        if lo.get('def_add') or hi.get('def_add'): both('DefAdd', round(lo.get('def_add') or 0, 4), round(hi.get('def_add') or 0, 4))
        if (hi.get('npc_k') or 0) > 0 and c2 > 0: both('CoefNpc', round(c1 * (lo.get('npc_k') or hi['npc_k']), 4), round(c2 * hi['npc_k'], 4))
        if (G.get('push') or G.get('push_beats')) and hi.get('push_p') is not None and (hi['push_p'] < 1 or (lo.get('push_p') or 1) < 1):
            both('PushP', round(min(1, lo.get('push_p') if lo.get('push_p') is not None else hi['push_p']), 3), round(min(1, hi['push_p']), 3))
        if lo.get('thorns_ign') or hi.get('thorns_ign'): both('ThornsIgnore', round(lo.get('thorns_ign') or 0, 3), round(hi.get('thorns_ign') or 0, 3))
    # Nhịp: (mốc, K) hay (mốc, K, KA, KF) khi phần tiềm năng, phần cộng thẳng của nhịp khác các nhịp khác (bảng chỉnh tay)
    def beat_cs(b):
        a, k = b[0], b[1]; ka = b[2] if len(b) > 2 else 1; kf = b[3] if len(b) > 3 else 1
        if ka != 1 or kf != 1: return 'new Beat(%s, %s, %s, %s)' % (num(a), num(k), num(ka), num(kf))
        return ('new Beat(%s)' % num(a)) if k == 1 else ('new Beat(%s, %s)' % (num(a), num(k)))
    if beats: f.append('Beats = new[] { %s }' % ', '.join(beat_cs(b) for b in beats))
    if ticks:
        t1 = g1.get('ticks') or ticks
        both('Ticks', t1, ticks); both('Every', g1.get('every') or G['every'], G['every'])
    if kind == 'bolt':
        if G.get('count'): f += ['Count = %s' % num(G['count']), 'Spread = %s' % num(round(G['spread'], 3))]
        if G.get('pierce'): f.append('Pierce = true')
        if G.get('fly'): f.append('Fly = %s' % num(G['fly']))
        # Đạn nổ khi chạm (SkillDef.Blast): bán kính vùng nổ quanh mục tiêu hay chỗ chạm vật cản
        if G.get('blast'): f.append('Blast = %s' % num(G['blast']))
        if G.get('speed'): f.append('Speed = %s' % num(G['speed']))
    if kind == 'summon': f.append('Count = 1')
    if G.get('trap'):
        f.append('Trap = true'); both('Count', g1.get('count') or G['count'], G['count'])
    if G.get('rush') and kind == 'dash':
        f.append('Rush = true')
        if G.get('shot'): f.append('Shot = %s' % num(G['shot']))
        if G.get('count'): f.append('Count = %s' % num(G['count']))
    if G.get('single') and kind == 'strike': f.append('Single = true')
    if G.get('push'): both('Push', g1.get('push') or G['push'], G['push'])
    if G.get('pull'): f.append('Pull = true')
    if kind == 'heal':
        f.append('Heal = 1.2'); H.append('Heal = 2.2')
    if G.get('debuff') and kind in ATTACK:
        d2 = dict(G['debuff']); d1 = dict(g1.get('debuff') or d2)
        dur1, dur2 = g1.get('debuff_dur') or G['debuff_dur'], G['debuff_dur']
        f.append('Debuff = ' + buff_cs(d1, dur1, False))
        delta = buff_delta(d2, d1)
        if delta or num(dur2) != num(dur1): H.append('Debuff = ' + buff_cs(delta, dur2 if num(dur2) != num(dur1) else None, None))
        # Hiệu ứng xấu thứ hai có xác suất riêng (SkillDef.Debuff2), cùng thời gian với hiệu ứng chính
        if G.get('debuff2') or g1.get('debuff2'):
            e2 = dict(G.get('debuff2') or g1['debuff2']); e1 = dict(g1.get('debuff2') or e2)
            f.append('Debuff2 = ' + buff_cs(e1, dur1, False))
            dl2 = buff_delta(e2, e1)
            if dl2 or num(dur2) != num(dur1): H.append('Debuff2 = ' + buff_cs(dl2, dur2 if num(dur2) != num(dur1) else None, None))
        # Hiệu ứng xấu theo tiềm năng của người tung (SkillDef.DebuffK)
        if G.get('debuff_k'):
            k2 = G['debuff_k']; k1 = g1.get('debuff_k') or {}
            f.append('DebuffK = ' + jsmap6({k: k1.get(k, 0) for k in k2})); H.append('DebuffK = ' + jsmap6(k2))
    # Hệ số theo tiềm năng (SkillDef.AttrK cho mỗi nhát, DpsK cho độc mỗi giây): lõi cộng theo tiềm năng thật của người ra đòn.
    # Catalog thiếu a..e của damage_life ở hai khúc đàn Nga My (Tùy ý Khúc 91, Mê Tâm Phiêu Hương Khúc 101) mà script server có: lấy bù
    # từ timeline (cùng nguồn script, đọc bằng bộ khác)
    if not hi.get('attr_k'):
        hk = tl_attr_k(s['id'], AT or maxlv)
        if hk: hi['attr_k'] = hk; lo['attr_k'] = tl_attr_k(s['id'], 1) or hk; why.append('hệ số theo tiềm năng lấy từ timeline (catalog thiếu)')
    for key, fld in (('attr_k', 'AttrK'), ('dps_k', 'DpsK')):
        dbf = G.get('debuff') or {}
        if kind not in ATTACK or not hi.get(key) or (fld == 'DpsK' and not (dbf.get('Dps') or dbf.get('DpsFlat') or (dbf.get('Wound') or {}).get('Dps') or (dbf.get('Wound') or {}).get('DpsFlat'))): continue
        k2 = hi[key]; k1 = lo.get(key) or {}
        # DpsK giữ đúng a..e / 100 của JX2: Game.Hit cộng thẳng AttrBonus(DpsK) vào độc mỗi giây như điểm sát thương (trước thu nhỏ theo
        # "300 điểm cộng tối đa 1,5 lần công" nên 300 điểm chỉ thêm khoảng 1 sát thương mỗi giây; rà soát 24/12/2026)
        # hệ số mỗi điểm tiềm năng rất nhỏ (khoảng 0,001): ghi 6 chữ số thập phân, num() chỉ giữ 3
        j6 = lambda d: 'new JsMap<double> { ' + ', '.join('["%s"] = %s' % (k, repr(round(v, 6))) for k, v in d.items()) + ' }'
        f.append('%s = %s' % (fld, j6({k: k1.get(k, 0) for k in k2})))
        H.append('%s = %s' % (fld, j6(k2)))
    # Miễn dịch của người tung trong lúc vận chiêu: chiêu con "Miễn dịch …" nối theo (NextSkillID, FollowingSkillID) có state_immune
    # (Đả Cẩu Côn Trận, Vô Thượng Thái Cực Kiếm, Vô Cực Phong Lôi Quyết: 20% → 100% theo cấp) thành thế đứng Buff.Immune
    if kind in ATTACK:
        for d, lv0 in ((G, AT or maxlv), (g1, 1)):
            im = immune_child(s, lv0)
            if not im: continue
            st = dict(d.get('stance') or {}); st.setdefault('Immune', im[0])
            # chiêu con có state_move_del_magic (Tẩy Tủy Kinh, Đả Cẩu Côn Trận, Vô Thượng Thái Cực Kiếm): bước đi thì miễn dịch và vùng của chiêu tan
            if im[2]: st['MoveDel'] = True; d['move_stop'] = True
            d['stance'] = st
            if not d.get('stance_dur'): d['stance_dur'] = im[1] or (d.get('ticks') or 0) * (d.get('every') or 0) or 5
    if G.get('move_stop') and kind in ATTACK: f.append('MoveStop = true')
    if G.get('stance') and kind in ATTACK:
        # Thế đứng của chiêu tấn công (chỉnh tay, Kỳ Môn Thuẫn): tăng sức cho bản thân lúc phát chiêu, ghi vào Buff
        b2 = dict(G['stance']); b1 = dict(g1.get('stance') or b2)
        dur1, dur2 = g1.get('stance_dur') or G['stance_dur'], G['stance_dur']
        f.append('Buff = ' + buff_cs(b1, dur1, True))
        delta = {k: v for k, v in b2.items() if num(v) != num(b1.get(k, 0))}
        if delta or num(dur2) != num(dur1): H.append('Buff = ' + buff_cs(delta, dur2 if num(dur2) != num(dur1) else None, None))
    # phần theo tiềm năng của tăng sức: bộ sinh đọc a..e, bảng chỉnh tay ghi đè bằng khóa 'buff_k' (Phồn Hoa Mậu: phần Linh hoạt của hiệu ứng khi bị đánh)
    bk2 = (OVR.get(s['id'], {}).get('buff_k') or hi.get('buff_k')) if kind in ('buff', 'heal') else None
    if kind in ('buff', 'heal') and (G.get('buff') or bk2):
        b2 = dict(G.get('buff') or {}); b1 = dict(g1.get('buff') or b2)
        for k in list(b2):
            if k not in b1: b1[k] = b2[k]
        # cấp 1 tối thiểu 30% cấp cao nhất (dữ liệu JX2 nhiều trạng thái chỉ ghi một mốc); chiêu mật tịch có số cấp 1 chỉnh tay thì giữ đúng số đó.
        # Chiêu có số script server từng cấp (TL) thì không nâng sàn: số cấp 1 là số thật của JX2 (La Hán Trận phản đòn 5%, không phải 6%)
        if s['id'] not in TL and (s['id'] not in BOOK_SK or 'buff' not in (OVR.get(s['id'], {}).get('lo') or {})):
            for k, v in b2.items():
                # PShield và các trường điểm (phòng, chính xác, sát thương) là số điểm thật của JX2 ở cả hai mốc, không nâng sàn
                if k not in POINT_KEYS and k not in CC_BUFF and isinstance(v, (int, float)) and not isinstance(v, bool) and v > 0 and (b1.get(k) or 0) < v * 0.3: b1[k] = round(v * 0.3, 3)
        dur1, dur2 = g1.get('buff_dur') or G.get('buff_dur') or 30, G.get('buff_dur') or 30
        f.append('Buff = ' + buff_cs(b1, dur1, True))
        delta = {k: v for k, v in b2.items() if not isinstance(v, (str, list)) and num(v) != num(b1.get(k, 0))}
        if delta or num(dur2) != num(dur1): H.append('Buff = ' + buff_cs(delta, dur2 if num(dur2) != num(dur1) else None, None))
        if G.get('toggle'): f += ['Toggle = true', 'Drain = %s' % num(max(1, mpc(hi['mp'] or 1)))]
        # Giải trừ mọi trạng thái xấu lúc tung (damage_dispell_type)
        if hi.get('dispel'): f.append('Cleanse = true')
        # Phần theo thuộc tính của người tung (Kim Chung Tráo 25% tới 70% Gân cốt vào ngoại phòng): lõi cộng lúc tung chiêu
        if bk2:
            # bảng chỉnh tay ghi số cấp 1 riêng ở 'lo' (Kim Cang Bất Hoại 70% → 250%), không có thì dùng chung số cấp cao nhất
            bk1 = (OVR.get(s['id'], {}).get('lo') or {}).get('buff_k') or OVR.get(s['id'], {}).get('buff_k') or lo.get('buff_k') or bk2
            f.append('BuffK = ' + jsmap6({k: bk1.get(k, 0) for k in bk2})); H.append('BuffK = ' + jsmap6(bk2))
    if dmg and kind in ATTACK:
        dt = s.get('DamageType')
        if dt in (0, 1): f.append('Dmg = "%s"' % ('ngoai' if dt == 0 else 'noi'))
    # Không gieo trúng trượt (cột UseAR = 0 của skills.txt, chủ dự án chốt 30/12/2026): Toái Kim Tiễn 741, Xuyên Vân Trụy Nguyệt Tiễn 427
    if kind in ATTACK and not use_ar(hi, s): f.append('UseAR = false')
    if H: f.append('Hi = new SkillLv { ' + ', '.join(H) + ' }')
    fx = FX.get(kind)
    if fx is None: fx = ('petal' if dmg == 'noi' else 'arrow') if kind == 'bolt' else ('frost' if dmg == 'noi' else 'quake')
    # mô tả chỉnh tay (OVR 'desc') khi mô tả client JX2 sai chiêu (Vô Tướng Thần Công ghi mô tả của Phá Ma Chú)
    desc = OVR.get(s['id'], {}).get('desc') or clean((s.get('client') or {}).get('Desc'))
    for k, v in (G.get('cs') or {}).items():
        f.append('%s = %s' % (k, 'true' if v is True else 'false' if v is False else cs(v) if isinstance(v, str) else num(v)))
    # Đẩy lùi theo từng nhịp ('push_beats': [ô nhịp 1, ô nhịp 2...]) và tầng chiêu khi lên tầng ('ups': [{'name', 'k', 'debuff', 'dur'}, ...])
    # Chuỗi liên chiêu ('after': id chiêu phải vừa ra ngay trước)
    # Chiêu phải nối sau chiêu khác: cột FormerSkillID của skills.txt (một id, hoặc hai id ghép a × 1024 + b: Vi Đà Quyền ghi 35876 là
    # La Hán Quyền 35 hoặc Ca Diệp Thối 36); OVR 'after' đè nếu có
    if not G.get('after'): G['after'] = former_of(s)
    if G.get('after'): f.append('After = new[] { %s }' % ', '.join(cs('jx%d' % x if isinstance(x, int) else x) for x in G['after']))
    if G.get('push_beats'): f.append('PushBeats = new double[] { %s }' % ', '.join(num(x) for x in G['push_beats']))
    # Tầng chiêu đọc từ JX2 (tiers_of) cho mọi chiêu tấn công; tầng chỉnh tay (OVR 'ups') giữ tên, K, hiệu ứng của nó, lấy xác suất JX2
    # Tăng sức cũng lên tầng (JX2 SubSkill của chiêu tăng sức: Vô Sắc Vô Không, Quang Minh Bút Pháp tầng 2): chỉ khi bảng chỉnh tay ghi
    # hiệu quả của tầng ('ups' có 'buff'), lấy tên và xác suất của JX2
    ups = tiers_of(s, maxlv) if (kind in ATTACK or kind == 'buff') and not basic else []
    if kind == 'buff' and not G.get('ups'): ups = []
    if G.get('ups'):
        ups = [dict(u, p=u.get('p') or (ups[i]['p'] if i < len(ups) else None), name=u.get('name') or (ups[i]['name'] if i < len(ups) else s['name'] + ' tầng %d' % (i + 2)),
                    use_ar=u.get('use_ar', ups[i].get('use_ar', 1) if i < len(ups) else 1))
               for i, u in enumerate(G['ups'])]
    def up_extra(u):
        r = ''.join(', %s = %s' % (fk, 'true' if u[uk] is True else num(u[uk])) for uk, fk in (('flat', 'Flat'), ('push', 'Push'), ('all', 'All'), ('max_atk', 'MaxAtk'),
                    ('def_add', 'DefAdd'), ('splash_k', 'SplashK'), ('splash_r', 'SplashR'), ('wpn_mul', 'WpnMul')) if u.get(uk))
        # chiêu con của tầng không gieo trúng trượt (cột UseAR = 0 của chiêu con; SkillUp.UseAR, Game.ResolveBeat, Game.UpDef)
        if kind in ATTACK and u.get('use_ar', 1) == 0: r += ', UseAR = false'
        if u.get('attr_k'): r += ', AttrK = ' + jsmap6(u['attr_k'])
        if u.get('buff'): r += ', Buff = ' + buff_cs({a: b for a, b in u['buff'].items() if a != '_dur'}, u['buff'].get('_dur'), None)
        if u.get('extra'): r += ', Extra = ' + buff_cs({a: b for a, b in u['extra'].items() if a != '_dur'}, u['extra'].get('_dur'), False)
        return r
    if ups:
        f.append('Ups = new[] { %s }' % ', '.join('new SkillUp { Name = %s, K = %s%s%s%s }' % (
            cs(u['name']), num(u.get('k', 1)), (', Debuff = ' + buff_cs(u['debuff'], u.get('dur'), False)) if u.get('debuff') else '',
            (', P = new double[] { %s }' % ', '.join(num(x) for x in u['p'])) if u.get('p') and any(u['p']) else '', up_extra(u)) for u in ups))
    if procs_cs(s['id']): f.append(procs_cs(s['id']))
    # Trận kỳ đeo sau lưng (OVR 'flags': {id trận: id chiêu cờ}; Phụ Kỳ Lệnh)
    if OVR.get(s['id'], {}).get('flags'):
        f.append('Flags = new JsMap<string> { %s }' % ', '.join('["jx%d"] = "jx%d"' % (a, b) for a, b in OVR[s['id']]['flags'].items()))
    # chiêu xung kích (JX2 Type 20: lao tới rồi ra chiêu theo sau): Buff.ChargeP của Xảo Chiến Quyết tăng đòn đầu tiên của nó
    if s.get('Type') == 20: f.append('Charge = true')
    # chỗ game đổi so với JX2 do chủ dự án chốt (OVR 'note'), bảng Võ công in dưới mô tả
    if OVR.get(s['id'], {}).get('note'): f.append('Note = %s' % cs(OVR[s['id']]['note']))
    f += ['Fx = "%s"' % fx, 'Color = "%s"' % color, 'Icon = "%s"' % ICON[kind], 'Desc = %s' % cs(desc)]
    if s['id'] in YQ: f.insert(len(f) - 1, 'Yq = %s' % cs(YQ[s['id']]))
    NOTES[sid] = why
    return '            new SkillDef { ' + ', '.join(f) + ' },', kind


# ---- Bảng trị số đúng từng cấp (SkillDef.LvTab; chủ dự án 24/12/2026: chiêu mọi phái phải đúng số từng cấp của JX2) ----
# Lõi nội suy thẳng từ cấp 1 tới cấp cao nhất, còn JX2 ghi mốc gãy (Võ Đang Bút pháp lĩnh hội 30, 35, … 70 rồi 80). lv_tab dựng lại dòng
# SkillDef ở từng cấp (AT) bằng chính các phép quy đổi của skill_cs, rồi ghi mảng cho trường nào lệch đường thẳng; lõi đặt đè sau nội suy.
LV_NUM = ('Range', 'Radius', 'Cd', 'Mp', 'Cast', 'Coef', 'Flat', 'FlatNpc', 'Ticks', 'Every', 'Count', 'Spread', 'Push', 'Heal', 'HpPct', 'MaxHit', 'MpP',
          'HpCost', 'DefAdd', 'CoefNpc', 'PushP', 'ThornsIgnore', 'WpnK', 'Sk')
LV_MAP = ('AttrK', 'DpsK', 'BuffK', 'Passive', 'PassiveK', 'DebuffK')


def _top(body):
    """Tách 'K = v, K2 = new X { ... }' ở mức ngoài cùng thành {K: v}"""
    out, depth, cur, q = {}, 0, '', False
    parts = []
    for ch in body:
        if ch == '"': q = not q
        if not q:
            if ch in '{[(': depth += 1
            elif ch in '}])': depth -= 1
            elif ch == ',' and depth == 0: parts.append(cur.strip()); cur = ''; continue
        cur += ch
    if cur.strip(): parts.append(cur.strip())
    for p in parts:
        if ' = ' in p:
            k, v = p.split(' = ', 1); out[k.strip()] = v.strip()
    return out


def _inner(raw, head):
    m = re.match(re.escape(head) + r' \{ ?(.*?) ?\}$', raw, re.S)
    return m.group(1) if m else ''


def flat_vals(line):
    """Trị số của một dòng SkillDef sinh ra: (trường thường, trường Hi) dạng {"Coef": 1.2, "Buff.Haste": 0.1, "AttrK.cambien": 0.2}"""
    body = _inner(line.strip().rstrip(','), 'new SkillDef')
    def take(fs, dst):
        for k, v in fs.items():
            if k in LV_NUM:
                try: dst[k] = float(v)
                except ValueError: pass
            elif k in ('Buff', 'Debuff', 'Debuff2'):
                for bk, bv in _top(_inner(v, 'new Buff')).items():
                    if bk == 'Good': continue
                    try: dst[k + '.' + bk] = float(bv)
                    except ValueError: pass
            elif k in LV_MAP:
                for mk, mv in re.findall(r'\["([^"]+)"\] = (-?[\d.eE+-]+)', _inner(v, 'new JsMap<double>')): dst[k + '.' + mk] = float(mv)
    top = _top(body); lo, hi = {}, {}
    take({k: v for k, v in top.items() if k != 'Hi'}, lo)
    if 'Hi' in top: take(_top(_inner(top['Hi'], 'new SkillLv')), hi)
    # tổng hệ số các nhịp (Beats) và cấu trúc chiêu, để lv_tab quy hệ số mỗi nhịp về bộ nhịp của cấp cao nhất
    bs = re.findall(r'new Beat\(([\d.]+)(?:, ([\d.]+))?\)', top.get('Beats', ''))
    lo['#beats'] = sum(float(k) if k else 1.0 for _, k in bs) if bs else 1.0
    lo['#sig'] = (top.get('Kind'), 'Ticks' in top, 'Trap' in top, 'Rush' in top)
    return lo, hi


def lv_tab(args, maxlv, line0):
    """{trường: [trị số cấp 1..maxlv]} cho các trường lệch đường thẳng của lõi (cấp 1 giữ trường thường, cấp cao nhất là trị số JX2 ở cấp đó)"""
    global AT
    if maxlv < 2: return {}
    lo0, hi0 = flat_vals(line0)
    keep = dict(NOTES); rows = []; hand = set()
    # Trường chỉnh tay (bảng OVR) giữ nội suy cũ. Các cấp giữa dựng khi bỏ OVR (OVR giữ tỉ lệ ở từng cấp nên dựng kèm OVR thì cấp nào
    # cũng ra số cấp cao nhất); trường nào bỏ OVR mà cấp 1 hay cấp cao nhất khác đi là chỉnh tay
    sid = args[0]['id']; o = OVR.pop(sid, None)
    try:
        if o is not None:
            ln, _ = skill_cs(*args); l, h = flat_vals(ln)
            hand = {k for k in set(lo0) | set(hi0) | set(l) | set(h) if lo0.get(k) != l.get(k) or hi0.get(k, lo0.get(k)) != h.get(k, l.get(k))}
        for L in range(1, maxlv + 1):
            AT = L
            ln, _ = skill_cs(*args)
            l, h = flat_vals(ln); rows.append({k: h.get(k, l.get(k)) for k in set(l) | set(h)})
    except (ZeroDivisionError, KeyError, TypeError, ValueError):
        return {}   # bỏ OVR thì không dựng được dòng: coi cả chiêu là chỉnh tay
    finally:
        AT = None; NOTES.clear(); NOTES.update(keep)
        if o is not None: OVR[sid] = o
    # cấp nào khác cấu trúc (loại chiêu, vùng theo nhịp, bẫy, xung kích) thì không dựng được bảng cho chiêu đó
    if any(r.get('#sig') != lo0['#sig'] for r in rows): return {}
    # lõi chỉ có bộ nhịp của cấp cao nhất: hệ số mỗi nhịp ở cấp L nhân tổng nhịp cấp L / tổng nhịp cấp cao nhất (cấp 1 skill_cs đã quy;
    # so với dòng cấp cao nhất dựng cùng cách, vì OVR có thể bỏ bộ nhịp)
    top_b = rows[-1]['#beats']
    for r in rows:
        if 'Coef' in r and r['#beats'] and top_b: r['Coef'] = round(r['Coef'] * r['#beats'] / top_b, 4)
    out = {}
    for k in sorted(set(lo0) | set(hi0)):
        a = lo0.get(k)
        if a is None or k in hand or k.startswith('#'): continue
        b = hi0.get(k, a)
        ex = [r.get(k) for r in rows]
        # cấp luôn dính hiệu ứng không ghi Chance: xác suất 1 (trước bỏ cả trường nên rơi về Chance của cấp 1; Mộng Xà Kiếm)
        if k.endswith('.Chance'): ex = [1.0 if v is None else v for v in ex]
        if any(v is None for v in ex): continue
        # trị số đặt cứng hai đầu, không theo mốc JX2 (hồi phục tâm pháp 0,001 → 0,006): dựng ở cấp 1 đã ra số cấp cao nhất thì bỏ
        if (b >= a and ex[0] > a + max(1e-6, abs(a) * 2e-3)) or (b < a and ex[0] < a - max(1e-6, abs(a) * 2e-3)): continue
        # cấp 1 là trường thường (có sàn của skill_cs, tăng sức cấp 1 ít nhất 30% cấp cao nhất); cấp sau không tụt dưới cấp 1. Hệ số tiềm năng
        # của hiệu ứng xấu (DebuffK) giữ đúng số JX2 từng cấp (Dương Quan Tam Điệp 6, 7, 8, 5, 5, 5 phần vạn), so lệch theo tỉ lệ vì số rất nhỏ
        fine = k.startswith('DebuffK.')
        ex[0] = a
        if not fine: ex = [ex[0]] + [max(a, v) if b >= a else min(a, v) for v in ex[1:]]
        lin = [a + (b - a) * i / (maxlv - 1) for i in range(maxlv)]
        if k == 'Mp': lin = [round(x) for x in lin]
        if all(abs(e - l) <= (max(1e-7, abs(e) * 2e-3) if fine else max(1e-3, abs(e) * 2e-3)) for e, l in zip(ex, lin)): continue
        out[k] = ex
    return out


def lv_cs(tab):
    def n6(v):
        v = round(float(v), 6)
        return str(int(v)) if v == int(v) else repr(v)
    return 'LvTab = new JsMap<double[]> { %s }' % ', '.join('["%s"] = new double[] { %s }' % (k, ', '.join(n6(x) for x in v)) for k, v in tab.items())


def with_lv(line, args, s):
    """Gắn LvTab vào dòng SkillDef của chiêu s (args là tham số đã gọi skill_cs)"""
    maxlv = max(2, min(20, int(s.get('MaxLevel') or 10)))
    tab = lv_tab(args, maxlv, line)
    if 'passive_lv' in OVR.get(s['id'], {}):
        tab = {k: v for k, v in tab.items() if not k.startswith('Passive.')}
    # Nội lực mỗi giây của cầm khúc, vũ đạo theo cấp (cost_mana_per_second: Tĩnh Dạ Tư 4 rồi 8 từ cấp 4; trước lấy trung bình cấp 1 và cấp
    # cao nhất): trường thường là cấp 1, bảng theo cấp khi JX2 đổi theo cấp
    if re.search(r', Drain = [\d.]+', line) and 'Toggle = true' not in line:
        dr = [J.attr(s, 'cost', 'cost_mana_per_second', L) for L in range(1, maxlv + 1)]
        if all(v is not None for v in dr):
            line = re.sub(r', Drain = [\d.]+', ', Drain = %s' % num(dr[0]), line, count=1)
            if len(set(dr)) > 1: tab['Drain'] = dr
    # Sát khí mỗi lần tung đúng từng cấp (cost_momentum, floor của nội suy giữa các mốc): luôn ghi bảng, cả khi lv_tab không dựng được dòng
    # của chiêu (chiêu đổi cấu trúc theo cấp), để lõi không nội suy thẳng 5 → 10
    if re.search(r', Sk = [\d.]+', line):
        sk = [J.attr(s, 'cost', 'cost_momentum', L) for L in range(1, maxlv + 1)]
        if all(v is not None for v in sk): tab['Sk'] = [float(int(v)) for v in sk]
    # bảng theo cấp viết tay (OVR 'lvtab') đè lên bảng tự dựng
    for k, v in (OVR.get(s['id'], {}).get('lvtab') or {}).items():
        assert isinstance(v, (list, tuple)) and len(v) == maxlv, 'lvtab %s của chiêu %d phải đủ %d cấp' % (k, s['id'], maxlv)
        tab[k] = list(v)
    if not tab: return line
    LVSTAT[0] += 1; LVSTAT[1] += len(tab)
    assert line.endswith(' },'), line[-20:]
    return line[:-3] + ', ' + lv_cs(tab) + ' },'


LVSTAT = [0, 0]
SUB_DONE = set()   # id chiêu đòn thường thay thế đã dựng


# ---- Mô tả JX2 theo cấp (SkillDescJx2.cs; chủ dự án 24/12/2026: bảng Võ công ghi đúng mô tả, số từng tầng và phần theo tiềm năng) ----
# Mỗi chiêu: các dòng EffectDesc của client (bỏ thẻ màu, {…} thành chữ thường), mỗi chỗ [=…] thành {i}; chỗ trống i có trị số theo cấp:
# Z (số cố định), X (% lực đánh thường), K (mỗi điểm tiềm năng cộng thêm, công thức script: X·lực đánh + (1 + cấp·Y)·(A..E% tiềm năng) + Z)
# hoặc T (chữ chọn theo trị số, "skill_valid_object?2:Bản thân,6:…"). Lõi điền số bằng tiềm năng thật của người xem (SkillText.Jx2Lines).
DESC = {}
DESC_RE = re.compile(r'\[=([^\]]*)\]')
PLAIN_COL = {'skill_valid_object': 'ValidObject', 'skill_use_range': 'UseRange', 'skill_burst_time': 'BurstTime', 'skill_burst_speed_percent': 'BurstSpeed'}


def _plain(tgt, key, L):
    for g in ('base', 'cost', 'missle'):
        v = J.attr(tgt, g, key, L)
        if v is not None: return float(v)
    v = J.default(tgt, key)
    if v is not None: return float(v)
    if key == 'skill_missle_num': return float((J.missile(tgt, L) or {}).get('n') or tgt.get('MissleNum') or 1)
    if key in ('missle_life_time', 'missle_speed'): return float((J.missile(tgt, L) or {}).get('life' if key == 'missle_life_time' else 'speed') or 0)
    if key in PLAIN_COL and tgt.get(PLAIN_COL[key]) is not None: return float(tgt[PLAIN_COL[key]])
    if key == 'missle_generate_data': return float(tgt.get('MissleGenerateData') or 0)
    return None


def _choice(spec, v):
    """'2:Bản thân,6:Bản thân hoặc đội ngũ' → chữ ứng với trị số v (khớp đúng, không thì mốc lớn nhất không vượt v)"""
    parts = re.split(r'(?:^|,|\s)(-?\d+):', spec)
    opts = [(int(parts[i]), parts[i + 1].strip().rstrip(',')) for i in range(1, len(parts) - 1, 2)]
    if not opts: return spec
    if v is None: return opts[0][1]
    for k, t in opts:
        if k == round(v): return t
    le = [o for o in opts if o[0] <= v]
    return (max(le)[1] if le else opts[0][1])


def _tok(s, expr, L):
    """Trị số một chỗ trống ở cấp L: {'z', 'x', 'k'} hoặc {'t'}; None là không đọc được"""
    tgt = s; lv = L
    m = re.match(r'(\d+)=(.*)$', expr)
    if m:
        tgt = DB.get(int(m.group(1))) or ALL.get(int(m.group(1)))
        if not tgt: return None
        lv = min(L, int(tgt.get('MaxLevel') or L) or L); expr = m.group(2)
    m = re.match(r'([a-z_]*[a-z])(_?\d+)?(p?)((?:[<>]|&ss_\d+)*)\s*(.*)$', expr)
    if not m: return None
    key = m.group(1) + (m.group(2) or '')
    pfx, op = m.group(3), m.group(5).strip()
    g = re.match(r'(state|damage|imme)_(\d+)$', key)
    r = None
    if g:
        lst = J.magics(tgt, g.group(1)); i = int(g.group(2))
        if i < len(lst):
            e = lst[i]
            if pfx:
                v = J.mv(e, 'probability_factor_x', lv); r = {'z': float(v if v is not None else 100), 'x': 0, 'k': {}}
            else:
                y = (J.mv(e, 'damage_factor_y', lv) or 0) / 100
                k = {J.ATTR_OF[a]: (J.mv(e, 'damage_factor_' + a, lv) or 0) / 100 * (1 + lv * y) for a in 'abcde' if J.mv(e, 'damage_factor_' + a, lv)}
                r = {'z': float(J.mv(e, 'damage_factor_z', lv) or 0), 'x': float(J.mv(e, 'damage_factor_x', lv) or 0), 'k': k}
    else:
        v = _plain(tgt, key + pfx, lv)
        if v is not None: r = {'z': v, 'x': 0, 'k': {}}
    if r is None: return None
    if op.startswith('?'): return {'t': _choice(op[1:], r['z'])}
    om = re.match(r'([/*\-])\s*(-?\d+(?:\.\d+)?)$', op)
    if om:
        n = float(om.group(2))
        if om.group(1) == '-': r['z'] -= n
        elif n != 0:
            f = (1 / n) if om.group(1) == '/' else n
            r = {'z': r['z'] * f, 'x': r['x'] * f, 'k': {a: v * f for a, v in r['k'].items()}, 'dec': om.group(1) == '/'}
    return r


def desc_of(s, maxlv):
    """(dòng, chỗ trống) của mô tả JX2 chiêu s; None khi client không có EffectDesc"""
    t = (s.get('client') or {}).get('EffectDesc')
    if not t: return None
    exprs = []
    def rep(m):
        exprs.append(m.group(1).strip()); return '{%d}' % (len(exprs) - 1)
    # bảng client có chỗ quên dấu đóng ("[=state_2%"): thêm lại trước khi tách
    t = re.sub(r'\[=([a-z0-9_=]+)(?![\]a-z0-9_=/*?<>&-])', r'[=\1]', t)
    t = DESC_RE.sub(rep, t)
    t = re.sub(r'<color[^>]*>', '', t).replace('<enter>', '\n').replace('{', '\x00').replace('}', '\x01')
    t = re.sub(r'\x00(\d+)\x01', lambda m: '{%s}' % m.group(1), t).replace('\x00', '').replace('\x01', '')
    lines = [re.sub(r'\s+', ' ', x).strip() for x in t.split('\n')]
    lines = [x for x in lines if x]
    toks = []
    for ex in exprs:
        rows = [_tok(s, ex, L) for L in range(1, maxlv + 1)]
        if any(r is None for r in rows): toks.append({'T': ['?']}); continue
        if 't' in rows[0]: toks.append({'T': [r.get('t', '?') for r in rows]}); continue
        d = {'Z': [r['z'] for r in rows]}
        if any(r['x'] for r in rows): d['X'] = [r['x'] for r in rows]
        ks = sorted({a for r in rows for a in r['k']})
        if ks: d['K'] = {a: [r['k'].get(a, 0) for r in rows] for a in ks}
        if any(r.get('dec') for r in rows): d['Dec'] = True
        toks.append(d)
    return lines, toks


def desc_cs(sid, d):
    def arr(v):
        if all(abs(x - v[0]) < 1e-9 for x in v): v = v[:1]
        def n6(x):
            x = round(float(x), 6)
            return str(int(x)) if x == int(x) else repr(x)
        return 'new double[] { %s }' % ', '.join(n6(x) for x in v)
    lines, toks = d
    tt = []
    for t in toks:
        f = []
        if 'T' in t:
            v = t['T'] if len(set(t['T'])) > 1 else t['T'][:1]
            f.append('T = new[] { %s }' % ', '.join(cs(x) for x in v))
        else:
            f.append('Z = ' + arr(t['Z']))
            if 'X' in t: f.append('X = ' + arr(t['X']))
            if 'K' in t: f.append('K = new JsMap<double[]> { %s }' % ', '.join('["%s"] = %s' % (a, arr(v)) for a, v in t['K'].items()))
            if t.get('Dec'): f.append('Dec = true')
        tt.append('new DescTok { ' + ', '.join(f) + ' }')
    return '            ["%s"] = new SkillDesc { Lines = new string[] { %s }, Toks = new DescTok[] { %s } },' % (sid, ', '.join(cs(x) for x in lines), ', '.join(tt))


def add_desc(sid, s):
    d = desc_of(s, max(2, min(20, int(s.get('MaxLevel') or 10))))
    if not d: return
    # Chỗ trống chỉnh tay (OVR 'dtok': {chỗ i: {'Z': [trị số cấp 1, cấp 2…]}}) khi số của client lệch số liệu chủ dự án chốt
    for i, t in (OVR.get(s['id'], {}).get('dtok') or {}).items(): d[1][i] = dict(t)
    DESC[sid] = d


def main(write=True):
    data = {}
    for fn in os.listdir(SRC):
        m = re.match(r'(\d+)\.json$', fn)
        if m: data[int(m.group(1))] = json.load(open(os.path.join(SRC, fn), encoding='utf-8'))
    basics = {s['id']: s for s in data[0]['skills']}
    for d0 in data.values():
        for s0 in d0['skills']: ALL[s0['id']] = s0
    global DB
    DB = J.Db(SRC)
    USEAR.update(load_usear())
    print('UseAR của skills.txt: %d chiêu, %d chiêu không gieo trúng trượt' % (len(USEAR), sum(1 for v in USEAR.values() if not v)))
    # Timeline xuất chiêu đo trong GameServer (phiên source offline dựng, 23/12/2026): thời gian ra chiêu theo cấp
    for fn in glob.glob(os.path.join(TIMELINE, 'route-*.json')):
        for s0 in json.load(open(fn, encoding='utf-8'))['skills']:
            TL[s0['id']] = s0
            fr = ((s0.get('timing') or {}).get('action_frames') or {}).get('frames')
            if fr: J.TL_ACTION[s0['id']] = fr
    # Số theo cấp lấy từ script server JX2 (chủ dự án chọn bản server 24/12/2026 ở trang "Đối chiếu chiêu JX2"): catalog trích từ script bản
    # client (gói update_c, có chiêu cao hơn 10–33%), timeline trích từ chính GameServer máy ảo; chiêu có trong timeline thì thay level_data
    nsv = 0
    for sid0, t0 in TL.items():
        for db_s in (ALL.get(sid0), DB.get(sid0)):
            if db_s is not None and server_level_data(db_s, t0): nsv += 1
    print('số theo cấp từ script server: %d bản ghi' % nsv)
    LEARN.update(JL.load())
    # Chiêu mật tịch theo hệ phái (cột 7 của book.txt, catalog/rules/mat_tich.tsv): sư môn sơ cấp (đợt MT3), trung cấp, Chân Quyển (cả
    # cao cấp, siêu cấp dùng chung cặp chiêu, cấp đeo 75) và Bí Điển (cấp đeo 90), vòng M1 của docs/thiet-ke/mat-tich-day-du.md. Trong
    # một hệ phái xếp theo bậc rồi theo thứ tự bảng, để chiêu sơ cấp giữ chỗ cũ trong tệp sinh
    tiers = ('Sư môn sơ cấp', 'Sư môn trung cấp', 'Chân Quyển', 'Bí Điển')
    book_by_route, book_r0, rank = {}, [], {}
    for ln in open(os.path.join(os.path.dirname(SRC), 'mat_tich.tsv'), encoding='utf-8').read().split('\n')[1:]:
        c = ln.split('\t')
        if len(c) < 8: continue
        if not c[4].strip():
            # Chiêu chung không thuộc hệ phái nào (route 0): phổ thông cao Tu La … Triêm Y, Ngũ Hành, Bách Thảo, Tứ Linh (mục 3.3).
            # Phổ thông thấp Trường Quyền … Kim Thiền (450–458) ngoài phạm vi chủ dự án nêu
            for x in re.findall(r'(\d+):', c[6]):
                if int(x) in ROUTE0_BOOK and int(x) not in BOOK_SK: BOOK_SK[int(x)] = int(c[7] or 45); book_r0.append(int(x))
            continue
        t = next((i for i, k in enumerate(tiers) if k in c[2]), None)
        if t is None: continue
        for x in re.findall(r'(\d+):', c[6]):
            if int(x) not in BOOK_SK:
                BOOK_SK[int(x)] = int(c[7] or 45); rank[int(x)] = t; book_by_route.setdefault(int(c[4]), []).append(int(x))
    for v in book_by_route.values(): v.sort(key=lambda x: rank[x])
    for k, b in BOOK_INHERIT.items():
        if k not in OVR and b in OVR:
            OVR[k] = dict(json.loads(json.dumps(OVR[b])), **BOOK_INHERIT_ADJ.get(k, {}))
            OVR[k]['why'] = OVR[b].get('why', 'bảng chỉnh tay') + ' (kế thừa chiêu sơ cấp jx%d)' % b
            if 'flags' in OVR[b]: OVR[k]['flags'] = dict(OVR[b]['flags'])
    sects, branches, skills, ani, icon, stat = [], [], [], {}, {}, []
    aniH, aniF = {}, {}
    aniS = {}   # id chiêu → chuỗi động tác [vào, lặp, ...] (JX2_ANI_SEQ)
    seen_sect = set()
    for r in ORDER:
        sect, bname, wts, basic_id = ROUTES[r]
        # Bộ chiêu chính: đúng các chiêu sư phụ dạy (có trong bảng cấp học); biến thể Mật Tịch (bản Mật Tịch, Vô Song) và chiêu con
        # lọt vào danh sách chính (Bá Vương Tường Phụng Tiễn Vũ Mao 556) ẩn tới khi có hệ thống Mật Tịch
        d = data[r]; main_sk = [s for s in d['skills'] if s['id'] in LEARN and '(bỏ)' not in s['name']]
        dts = [s.get('DamageType') for s in main_sk if s.get('DamageType') in (0, 1)]
        dmg = 'noi' if dts.count(1) > dts.count(0) else 'ngoai'
        ranged = sum(1 for s in main_sk if s.get('Type') == 1 and MELEE < (s.get('UseRange') or 0) < 9000) > sum(1 for s in main_sk if s.get('Type') == 1 and (s.get('UseRange') or 0) <= MELEE)
        brange = max(RANGE_MIN, min(RANGE_MAX, (basics[basic_id].get('UseRange') or 96) / UNIT))
        if ranged and brange < 5: brange = 5
        mainattr, subattr, ratio = plan_cs(r)
        if sect in NEW_SECTS and sect not in seen_sect:
            nm, el, col, wpn, (c1, c2, c3) = NEW_SECTS[sect]
            role = ('Nội công' if dmg == 'noi' else 'Ngoại công') + (', tầm xa' if ranged else ', cận chiến')
            routes_of = [ROUTES[x][1] for x in ORDER if ROUTES[x][0] == sect]
            sects.append('            new SectDef { Id = "%s", Name = %s, Role = %s, Weapon = %s, EntryWeaponTypes = new List<string> { %s }, Diff = "Vừa", Desc = %s, Dmg = "%s", Main = "%s", Sub = %s, Ratio = %s, Range = %s, HpK = 1, AtkK = 1, DefK = 1, C1 = "%s", C2 = "%s", C3 = "%s", Wpn = "%s", Hair = "#1a1412", Aura = "%s", Pitch = %s },' % (
                sect, cs(nm), cs(role), cs(ENTRY_NAME[ENTRY[sect]]), '"%s"' % ENTRY[sect], cs('Hệ phái: ' + ', '.join(routes_of) + '.'), dmg, mainattr, subattr, ratio, num(brange), c1, c2, c3, wpn, col, cs(nm + ' nhận đệ tử theo hệ phái: ' + ', '.join(routes_of) + '.')))
        seen_sect.add(sect)
        elem = NEW_SECTS[sect][1] if sect in NEW_SECTS else SECT_ELEM[sect]
        color = NEW_SECTS[sect][2] if sect in NEW_SECTS else SECT_COLOR[sect]
        bid = BID.get(r, 'jx%d' % r)
        branches.append('            new BranchDef { Id = "%s", Sect = "%s", Name = %s, Weapon = %s, Role = %s, Dmg = "%s", Main = "%s", Sub = %s, Ratio = %s, Range = %s, WeaponTypes = new List<string> { %s }, Desc = %s },' % (
            bid, sect, cs(bname), cs(' hoặc '.join(WEAPON_NAME[w] for w in wts)), cs(('Nội công' if dmg == 'noi' else 'Ngoại công') + (', đánh xa' if ranged else ', cận chiến')), dmg, mainattr, subattr, ratio, num(brange),
            ', '.join('"%s"' % w for w in wts), cs(d['route_name'] + ': %d chiêu của JX2.' % len(main_sk))))
        skills.append('            // ---- Route %d: %s (%d chiêu chính + đòn thường) ----' % (r, d['route_name'], len(main_sk)))
        b = basics[basic_id]
        line, _ = skill_cs(b, 'jxb%d' % r, sect, bid, elem, color, dmg, 10, basic=True)
        skills.append(line); ani['jxb%d' % r] = anis(b)
        # Icon đòn thường theo vũ khí (普通攻击_弓.spr...)
        ic = (b.get('client') or {}).get('Icon')
        if ic: icon['jxb%d' % r] = ic
        kinds = {}
        n = len(main_sk)
        for i, s in enumerate(main_sk):
            unlock = None   # cấp học lấy từ LEARN trong skill_cs
            sid = 'jx%d' % s['id']
            args = (s, sid, sect, bid, elem, color, dmg, unlock)
            line, kind = skill_cs(*args)
            skills.append(with_lv(line, args, s)); kinds[kind] = kinds.get(kind, 0) + 1; add_desc(sid, s)
            a = anis(s)
            if a: ani[sid] = a
            q = anis_seq(s)
            if q: aniS[sid] = q
            a = anis(s, 'AniBurstSkillOnHorse')
            if a: aniH[sid] = a
            # Xung kích: động tác đòn theo sau khi tới nơi (chiêu FollowingSkillID, Bôn Lang Thương 杨家奔狼枪)
            fs = ALL.get(s.get('FollowingSkillID')) if s.get('Type') == 20 else None
            a = anis(fs, 'AniBurstSkillOnHorse') if fs else None
            if a: aniF[sid] = a
            ic = (s.get('client') or {}).get('Icon')
            if ic: icon[sid] = ic
        # Chiêu mật tịch của hệ phái (sau bộ chiêu chính)
        for bsid in book_by_route.get(r, []):
            s = ALL.get(bsid)
            if s is None: continue
            sid = 'jx%d' % bsid
            args = (s, sid, sect, bid, elem, color, dmg, None)
            line, kind = skill_cs(*args)
            skills.append(with_lv(line, args, s)); kinds['mật tịch'] = kinds.get('mật tịch', 0) + 1; add_desc(sid, s)
            a = anis(s)
            if a: ani[sid] = a
            q = anis_seq(s)
            if q: aniS[sid] = q
            a = anis(s, 'AniBurstSkillOnHorse')
            if a: aniH[sid] = a
            ic = (s.get('client') or {}).get('Icon')
            if ic: icon[sid] = ic
        # Chiêu đòn thường thay thế mà tăng sức của hệ phái trỏ tới (Buff.Basic), chiêu con của đòn kết tại chỗ (SkillDef.EndSkill) và mũi
        # con trên đường bay (SkillDef.SubSkill): dựng ẩn (nhánh <bid>_dt không có trong BRANCHES)
        subs = {int(x): k for ln in skills for k, x in re.findall(r'(Basic|EndSkill|SubSkill|Stream|Aura) = "jx(\d+)"', ln)}
        # chiêu cờ của trận kỳ (SkillDef.Flags: ["jx<trận>"] = "jx<cờ>")
        for ln in skills:
            fm = re.search(r'Flags = new JsMap<string> \{([^}]*)\}', ln)
            if fm: subs.update({int(x): 'Flag' for x in re.findall(r'= "jx(\d+)"', fm.group(1))})
        for bx in sorted(set(subs) - set(SUB_DONE)):
            s = ALL.get(bx)
            if s is None or ('jx%d' % bx) in DESC: continue
            SUB_DONE.add(bx)
            args = (s, 'jx%d' % bx, sect, bid + '_dt', elem, color, dmg, None, False, subs[bx] == 'Basic')
            line, _ = skill_cs(*args)
            skills.append(with_lv(line, args, s)); kinds['đòn thường thay thế'] = kinds.get('đòn thường thay thế', 0) + 1
        stat.append((r, d['route_name'], sect, bid, n, kinds))
    # Chiêu chung route 0 (vòng M1): sinh như chiêu mật tịch hệ phái, nhánh null; chiêu con ẩn (nếu có) đi nhánh R0_SECT_dt
    skills.append('            // ---- Chiêu mật tịch chung, route 0 (%d chiêu: phổ thông cao, Ngũ Hành, Bách Thảo, Tứ Linh) ----' % len(book_r0))
    n0 = len(skills)
    for bsid in book_r0:
        s = ALL.get(bsid)
        if s is None: continue
        sid = 'jx%d' % bsid
        args = (s, sid, R0_SECT, None, R0_ELEM, R0_COLOR, 'ngoai', None)
        line, kind = skill_cs(*args)
        skills.append(with_lv(line, args, s)); add_desc(sid, s)
        a = anis(s)
        if a: ani[sid] = a
        q = anis_seq(s)
        if q: aniS[sid] = q
        a = anis(s, 'AniBurstSkillOnHorse')
        if a: aniH[sid] = a
        ic = (s.get('client') or {}).get('Icon')
        if ic: icon[sid] = ic
    subs = {int(x): k for ln in skills[n0:] for k, x in re.findall(r'(Basic|EndSkill|SubSkill|Stream|Aura) = "jx(\d+)"', ln)}
    for bx in sorted(set(subs) - set(SUB_DONE)):
        s = ALL.get(bx)
        if s is None or ('jx%d' % bx) in DESC: continue
        SUB_DONE.add(bx)
        args = (s, 'jx%d' % bx, R0_SECT, R0_SECT + '_dt', R0_ELEM, R0_COLOR, 'ngoai', None, False, subs[bx] == 'Basic')
        line, _ = skill_cs(*args)
        skills.append(with_lv(line, args, s))
    print('chiêu mật tịch chung route 0: %d chiêu, %d chiêu con ẩn' % (len(book_r0), len(skills) - n0 - len(book_r0)))
    o = []
    o.append('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_skills.py')
    o.append('// Nguồn: catalog/rules/skills/<route>.json trích từ client và server JX2 offline (skills.txt, script Lua theo cấp, bảng chiêu client).')
    o.append('// Lấy nguyên từ JX2: tên chiêu, mô tả (bỏ thẻ màu), danh sách chiêu chính của từng hệ phái, cấp chiêu tối đa (kẹp 2..20),')
    o.append('//   loại vũ khí của hệ, tên động tác và icon gốc (JX2_ANI, JX2_ICON). Mô hình chiêu ở Tools/Jx2Gen/jx2skill.py, bảng rà soát ở')
    o.append('//   jx2-assets/catalog/rules/ra-soat-chieu.md (Tools/Jx2Gen/ra_soat.py).')
    o.append('// Đọc thẳng: hồi chiêu = skill_cast_interval / 18; thời gian ra đòn = skill_burst_time (BurstTime) / 18 kẹp %g..%g giây; nhịp gây' % (J.CAST_MIN, J.CAST_MAX))
    o.append('//   sát thương theo chiêu con NextSkillID (độ trễ tính từ lúc tung), skill_missle_num, MissleWaitTime, MissleGenerateData; vùng theo')
    o.append('//   nhịp khi đạn đứng yên sống nhiều lần missle_damage_interval; trạng thái từ level_data.state (thời gian skill_effect_persist_time')
    o.append('//   tính bằng giây, xác suất probability_factor_x); đẩy lùi, kéo về; HorseLimit; chiêu sát khí (cost_momentum) là chiêu cuối, Sk là số ô sát khí mỗi lần tung.')
    o.append('//   UseAR = false: cột UseAR = 0 của settings/skill/skills.txt server (nút gây sát thương đầu tiên; tầng theo chiêu con), đòn không gieo trúng trượt.')
    o.append('// Cấp học: bảng SKILLS trong script sư phụ phía server (catalog/rules/skill-learn.json, Tools/Jx2Gen/jx2learn.py): Unlock là cấp')
    o.append('//   nhân vật cho cấp chiêu 1, Lv là cấp nhân vật cho từng cấp chiêu (quá mốc cuối sư phụ dạy thì mỗi cấp chiêu thêm tối đa 3 cấp),')
    o.append('//   Req là chiêu phải học trước (ReqAny: một trong số đó). Bộ chiêu chính là đúng các chiêu sư phụ dạy: biến thể Mật Tịch ẩn.')
    o.append('// Quy đổi: tầm = UseRange / %g ô kẹp %g..%g; hệ số mỗi nhát = X%% × %g + Z / %g; cộng đủ từng nhát như JX2 (mỗi nhịp mang hệ số' % (UNIT, RANGE_MIN, RANGE_MAX, KX, 1 / KZ))
    o.append('//   nhát đó, trần mỗi nhát 24, cấp cao nhất 30, sàn cả lần tung 1,2; KX: đòn thường JX2 bằng đòn thường của lõi); vùng theo nhịp: mỗi nhịp một hệ số đủ (kẹp %g), cả vùng cộng' % J.TICK_MAX)
    o.append('//   đủ mọi nhịp; dòng nhịp dài hơn khoảng 4 giây (cầm khúc, vũ đạo, chiêu sát khí kéo dài) thành vùng theo')
    o.append('//   nhịp; xung kích thành lướt tức thì; nội lực = min(gốc, 20 + gốc × 0,25); cấp 1 và cấp cao nhất nội suy thẳng.')
    o.append('// Đoán hoặc tạm: bán kính theo DamageRange × 16 / 60 / 2 ô; hình thế sinh đạn; trạng thái JX2 chỉ quy đổi phần lõi có (công,')
    o.append('//   thủ, tốc, chí mạng, né, hồi phục, khiên, choáng, trói, chậm, giảm tốc ra đòn, độc); hệ ngũ hành,')
    o.append('//   màu theo phái; chiêu tiện ích JX2 chưa có cơ chế (chế tạo, gu nuôi, thú nuôi, đổi cách dùng) giữ làm bị động không tác dụng.')
    o.append('using System.Collections.Generic;')
    o.append('using LacKiem.Core;')
    o.append('')
    o.append('namespace LacKiem.Data')
    o.append('{')
    o.append('    /// <summary>Phái, hệ phái và chiêu sinh từ dữ liệu JX2 (Tools/Jx2Gen/gen_skills.py); Skills nạp thêm vào SECTS, BRANCHES, SKILLS</summary>')
    o.append('    public static class SkillsJx2')
    o.append('    {')
    o.append('        /// <summary>Nhánh sinh từ JX2 (mọi nhánh trong BRANCHES: jx&lt;route&gt;, cùng Võ Tông votong và Đạo Gia daogia)</summary>')
    o.append('        public static bool IsJx(string branch) => branch != null && GEN.Contains(branch);')
    o.append('        static readonly HashSet<string> GEN = new HashSet<string> { %s };' % ', '.join('"%s"' % BID.get(r, 'jx%d' % r) for r in ORDER))
    o.append('')
    o.append('        /// <summary>Phái mới so với Skills.SECTS, theo thứ tự hiện trên bảng bái sư</summary>')
    o.append('        public static readonly List<SectDef> SECTS = new List<SectDef>')
    o.append('        {'); o += sects; o.append('        };'); o.append('')
    o.append('        /// <summary>Mỗi hệ phái (route) của JX2 là một nhánh; Id nhánh là jx&lt;route&gt;</summary>')
    o.append('        public static readonly List<BranchDef> BRANCHES = new List<BranchDef>')
    o.append('        {'); o += branches; o.append('        };'); o.append('')
    o.append('        /// <summary>Id chiêu là jx&lt;id chiêu JX2&gt;; đòn thường của hệ là jxb&lt;route&gt; và đứng đầu bộ chiêu</summary>')
    o.append('        public static readonly List<SkillDef> SKILLS = new List<SkillDef>')
    o.append('        {'); o += skills; o.append('        };'); o.append('')
    o.append('        /// <summary>Id chiêu sang tên động tác gốc (tệp ani của client JX2), theo thứ tự ghi trong bảng chiêu client</summary>')
    o.append('        public static readonly Dictionary<string, string[]> JX2_ANI = new Dictionary<string, string[]>')
    o.append('        {')
    for k, v in ani.items(): o.append('            ["%s"] = new[] { %s },' % (k, ', '.join(cs(x) for x in v)))
    o.append('        };'); o.append('')
    o.append('        /// <summary>')
    o.append('        /// Chiêu có chuỗi động tác (bảng chiêu client ghi dấu \':\' ở đầu): động tác đầu phát một lần, động tác sau là vòng lặp (cầm khúc')
    o.append('        /// Nga My: ngồi xuống 弹琴1a rồi gẩy đàn 弹琴1b). JX2_ANI giữ cùng các tên nhưng coi là phương án thay thế')
    o.append('        /// </summary>')
    o.append('        public static readonly Dictionary<string, string[]> JX2_ANI_SEQ = new Dictionary<string, string[]>')
    o.append('        {')
    for k, v in aniS.items(): o.append('            ["%s"] = new[] { %s },' % (k, ', '.join(cs(x) for x in v)))
    o.append('        };'); o.append('')
    o.append('        /// <summary>Như JX2_ANI nhưng là động tác khi đang cưỡi ngựa (cột AniBurstSkillOnHorse)</summary>')
    o.append('        public static readonly Dictionary<string, string[]> JX2_ANI_HORSE = new Dictionary<string, string[]>')
    o.append('        {')
    for k, v in aniH.items(): o.append('            ["%s"] = new[] { %s },' % (k, ', '.join(cs(x) for x in v)))
    o.append('        };'); o.append('')
    o.append('        /// <summary>Xung kích (SkillDef.Rush): động tác đòn theo sau khi tới nơi, lúc đang cưỡi (AniBurstSkillOnHorse của chiêu FollowingSkillID)</summary>')
    o.append('        public static readonly Dictionary<string, string[]> JX2_ANI_FOLLOW = new Dictionary<string, string[]>')
    o.append('        {')
    for k, v in aniF.items(): o.append('            ["%s"] = new[] { %s },' % (k, ', '.join(cs(x) for x in v)))
    o.append('        };'); o.append('')
    o.append('        /// <summary>Id chiêu sang tên tệp icon .spr gốc</summary>')
    o.append('        public static readonly Dictionary<string, string> JX2_ICON = new Dictionary<string, string>')
    o.append('        {')
    for k, v in icon.items(): o.append('            ["%s"] = %s,' % (k, cs(v)))
    o.append('        };')
    o.append('    }')
    o.append('}')
    if not write: return NOTES
    open(OUT, 'w', encoding='utf-8').write(atk_pct('\n'.join(o) + '\n'))
    q = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_skills.py (desc_of)',
         '// Mô tả chiêu JX2 theo cấp: cột EffectDesc của bảng chiêu client, bỏ thẻ màu, mỗi chỗ [=…] thành {i}. Chỗ trống có trị số theo cấp',
         '// (phần tử i là cấp i + 1, một phần tử là mọi cấp như nhau): Z số cố định, X phần trăm lực đánh thường, K mỗi điểm tiềm năng cộng',
         '// thêm (đã gồm hệ số cấp Y), T chữ chọn theo trị số, Dec là số có phần lẻ (đã chia khung ra giây). SkillText.Jx2Lines điền số.',
         'using System.Collections.Generic;', 'using LacKiem.Core;', '', 'namespace LacKiem.Data', '{',
         '    /// <summary>Mô tả chiêu JX2 theo cấp (sinh bởi Tools/Jx2Gen/gen_skills.py); khóa là id chiêu của game</summary>',
         '    public static class SkillDescJx2', '    {',
         '        public static readonly Dictionary<string, SkillDesc> ALL = new Dictionary<string, SkillDesc>', '        {']
    q += [desc_cs(k, v) for k, v in DESC.items()]
    q += ['        };', '    }', '}']
    open(os.path.join(os.path.dirname(OUT), 'SkillDescJx2.cs'), 'w', encoding='utf-8').write(atk_pct('\n'.join(q) + '\n'))
    print('mô tả JX2 theo cấp: %d chiêu, %d chỗ trống (%d không đọc được)' % (len(DESC), sum(len(t) for _, t in DESC.values()),
          sum(1 for _, t in DESC.values() for x in t if x.get('T') == ['?'])))
    tot = 0
    for r, nm, sect, bid, n, kinds in stat:
        tot += n; print('route %2d %-34s %-9s %-5s %2d chiêu  %s' % (r, nm, sect, bid, n, ' '.join('%s=%d' % kv for kv in sorted(kinds.items()))))
    print('bảng theo cấp (LvTab): %d chiêu, %d trường' % tuple(LVSTAT))
    print('tổng: %d phái mới, %d nhánh, %d chiêu chính + %d đòn thường; JX2_ANI %d, JX2_ICON %d' % (len(sects), len(branches), tot, len(branches), len(ani), len(icon)))


if __name__ == '__main__':
    main()
