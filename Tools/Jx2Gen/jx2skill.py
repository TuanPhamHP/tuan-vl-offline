# Đọc chiêu JX2 (jx2-assets/catalog/rules/skills/<route>.json) thành mô hình gọn: loại chiêu, nhịp gây sát thương, vùng theo nhịp,
# trạng thái kèm theo, tầm, bán kính, thời gian ra đòn. gen_skills.py dùng mô hình này để sinh SkillsJx2.cs, ra_soat.py dùng để lập
# bảng rà soát. Chỉ đọc JSON như dữ liệu.
#
# Đọc thẳng từ dữ liệu ([C], chieu.md, luat.md): 18 khung mỗi giây; NextSkillID và độ trễ skill_nextskill_wait_time (hoặc cột
# NextSkillWaitTime); FollowingSkillID (đòn khi xung kích tới nơi); MissleWaitTime; skill_missle_num; LifeTime, Speed, CollidRange,
# DamageRange của đạn; missle_damage_interval; chiêu con khi đạn tan, va chạm (missle_vanish_skill_id, missle_collide_skill_id); chiêu
# con của thú nuôi (imme_ask_pet_to_use_skill) và của trạng thái lan tỏa (state_diffuse_skill_effect, giá trị = id << 16 | cấp);
# skill_effect_persist_time (giây: mô tả client "choáng [=skill_effect_persist_time] giây" khớp số); xác suất probability_factor_x.
# Suy đoán ([Đ], kiểm bằng mô tả client và độ dài động tác):
#  - độ trễ của chiêu con tính từ lúc chiêu cha bắt đầu (Giáng Long: 17 chưởng ở khung 3..67, rồng ở khung 72, BurstTime 90;
#    Khu Xà cấp 7: nhát 2, 6, rồi thức 2 ở khung 15, BurstTime 21, động tác 1,2 giây);
#  - MissleGenerateData là số khung giữa hai viên khi sinh lần lượt (Đả Cẩu Bổng Pháp: 4 nhát ở khung 4, 9, 14, 19, thức 2 ở 26
#    trong động tác 33 khung);
#  - đơn vị CollidRange/DamageRange là 16 điểm bản đồ (7 ≈ một đòn cận chiến 96 điểm), một ô của game là 60 điểm bản đồ;
#  - đạn đứng yên sống lâu hơn hai lần missle_damage_interval là vùng gây sát thương theo nhịp;
#  - hình thế sinh đạn MisslesForm: 1 thẳng hàng (mọi viên trúng mục tiêu), 2 quạt (sinh lần lượt cách nhau từ 2 khung thì như bắn
#    liên tiếp, sinh cùng lúc thì mỗi mục tiêu ăn một viên), 3 vòng tròn (mỗi mục tiêu một viên), 0 tường và 4 ngẫu nhiên (sinh
#    lần lượt thì mỗi viên một nhịp, sinh cùng lúc thì một phần ba số viên trúng một mục tiêu).
import json, os, re, math

FPS = 18.0
UNIT = 60.0          # điểm bản đồ JX2 cho một ô của game (96 là tầm tay không, ra 1,6 ô)
CELL = 16.0          # [Đ] điểm bản đồ cho một đơn vị CollidRange/DamageRange
MAX_BEATS = 12       # số nhịp tối đa của một lần ra đòn (nhiều hơn thì gộp nhịp kề nhau, giữ tổng hệ số)
CHANNEL = 70         # [quy đổi] dòng nhịp dài hơn chừng này khung (khoảng 4 giây) thì thành vùng theo nhịp, không khóa người chơi cả đoạn
ZONE_MIN_LIFE = 2    # đạn đứng yên sống ít nhất chừng này lần missle_damage_interval thì là vùng
# Hệ số sát thương: X% × KX + Z × KZ. KX = 1,5 (21/12/2026, cùng lúc cộng đủ từng nhát): đòn thường JX2 (100% mỗi 17 khung) quy ra
# đúng sát thương mỗi giây của đòn thường trong lõi (0,95 ÷ ATK_SPEED mỗi 1,5 giây), nên chiêu X% mạnh bằng X% đòn thường như JX2;
# quy đổi cũ 0,5 làm hầu hết chiêu yếu hơn đòn thường. Z (sát thương cố định) nhân cùng tỉ lệ
KX, KZ = 1.5, 3 / 800.0
# Nền chiến đấu JX2 (docs/thiet-ke/chien-dau-jx2.md, chủ dự án 23/12/2026): hệ số mỗi nhát là đúng X% / 100 nhân lực đánh đã gieo; Z thành
# trị số cộng thẳng (SkillDef.Flat, FlatNpc); A..E là điểm cộng thẳng mỗi điểm thuộc tính (SkillDef.AttrK). KX, KZ cũ chỉ còn cho độc
RAW_KX = 1.0

CC_STUN = ('state_vertigo', 'state_sleep', 'state_confusion', 'state_paralysis', 'state_delude', 'state_lock')
DOT = ('state_poison_damage', 'state_lost_life_per18', 'state_lost_life_per18_monster', 'state_bleeding', 'state_gu_poison_damage',
       'state_blood_extract', 'state_damage_life_when_doskill', 'state_damage_life_point_when_doskill', 'state_lost_p_life_per18',
       'state_move_damage_life_per18')
BAD = CC_STUN + DOT + ('state_fetter', 'state_slow', 'state_slow_attack', 'state_attack_speed_dec', 'state_burst_dec_rate',
                       'state_p_attack_percent_dec', 'state_m_attack_percent_dec', 'state_physical_parmor_per_dec',
                       'state_magic_parmor_per_dec', 'state_physical_parmor_per_dec_no_ignore', 'state_magic_parmor_per_dec_no_ignore',
                       'state_physical_parmor_poi_dec', 'state_magic_parmor_poi_dec', 'state_dodge_percent_adjust',
                       'state_change_defend_series', 'state_block_qinggong', 'state_block_type',
                       'state_damage_mana_max', 'state_armor_dec', 'state_physical_def_point_dec', 'state_neili_defence_point_dec',
                       'state_block_left_skill', 'state_random_curse', 'state_attack_rate_point_reduce', 'state_attack_rate_percent_reduce',
                       'state_damage_life_max', 'state_observe_dec')
# Ba lớp giảm phòng của engine (co-che-lech-29-12.md mục 5): phần trăm phòng thủ trang bị (per), tỉ lệ phòng (poi), điểm phòng; bản nội
# công (MAGIC_DEC) vào trường nội (MdefP, MdefR, Mdef), còn lại vào trường ngoại
PER_DEC = ('state_physical_parmor_per_dec', 'state_magic_parmor_per_dec', 'state_physical_parmor_per_dec_no_ignore',
           'state_magic_parmor_per_dec_no_ignore')
POI_DEC = ('state_physical_parmor_poi_dec', 'state_magic_parmor_poi_dec')
PT_DEC = ('state_physical_def_point_dec', 'state_neili_defence_point_dec')
MAGIC_DEC = ('state_magic_parmor_per_dec', 'state_magic_parmor_per_dec_no_ignore', 'state_magic_parmor_poi_dec', 'state_neili_defence_point_dec')
# Loại chiêu JX2 không có cơ chế tương ứng trong game (chế tạo, cầm khúc tắt, dịch chuyển, gu nuôi, thú nuôi, đổi cách dùng...)
UTIL_TYPES = (9, 11, 12, 13, 14, 18, 19, 24, 25, 26, 31)


def link(x, pts):
    """Link() của skillfunctions.lua (đường thẳng giữa hai mốc, ngoại suy ở hai đầu); pts: [[cấp, giá trị], …]"""
    n = len(pts)
    if n == 0: return None
    if n == 1: return pts[0][1]
    def f(a, b):
        x1, y1, x2, y2 = a[0], a[1], b[0], b[1]
        return y2 if y1 == y2 else (y2 - y1) * (x - x1) / (x2 - x1) + y1
    if x < pts[0][0]: return f(pts[0], pts[1])
    if x > pts[-1][0]: return f(pts[-2], pts[-1])
    for i in range(1, n):
        if pts[i - 1][0] <= x <= pts[i][0]: return f(pts[i - 1], pts[i])
    return pts[-1][1]


class Db:
    def __init__(self, src):
        self.all = {}; self.route = {}
        for fn in os.listdir(src):
            m = re.match(r'(\d+)\.json$', fn)
            if not m: continue
            d = json.load(open(os.path.join(src, fn), encoding='utf-8'))
            self.route[int(m.group(1))] = d
            for s in d['skills']: self.all[s['id']] = s

    def get(self, i):
        try: return self.all.get(int(i))
        except (TypeError, ValueError): return None


def attr(s, g, a, lv):
    for e in (s.get('level_data') or {}).get(g, []) or []:
        if e.get('attr') == a and e.get('points'): return link(lv, e['points'])
    return None


def default(s, a):
    for i in range(1, 5):
        if s.get('DefaultAttrib%d' % i) == a: return s.get('DefaultValue%d' % i)
    return None


def magics(s, g):
    return (s.get('level_data') or {}).get(g, []) or []


def mv(e, k, lv):
    p = e.get(k)
    return link(lv, p) if p else None


def has_magic(s, names, groups=('damage', 'state', 'imme')):
    return any(e.get('magic') in names for g in groups for e in magics(s, g))


def missile(s, lv):
    """Thuộc tính đạn của một chiêu ở cấp lv (bảng missles.txt cộng ghi đè theo cấp trong script)"""
    m = s.get('missle') or {}
    if not m and not s.get('MissleID'): return None
    g = lambda a: attr(s, 'missle', a, lv)
    return {
        'id': m.get('ID'), 'name': m.get('Name'),
        'n': int(g('skill_missle_num') or s.get('MissleNum') or 1),
        'form': s.get('MisslesForm'), 'order': s.get('MissleGenerateOrder'), 'gd': s.get('MissleGenerateData') or 0,
        'wait': s.get('MissleWaitTime') or 0,
        'life': g('missle_life_time') or m.get('LifeTime') or 2, 'speed': g('missle_speed') or m.get('Speed') or 0,
        'mk': m.get('MoveKind'), 'type': m.get('Type'),
        'coll': g('missle_collide_range_w') or m.get('CollidRangeW') or 0,
        'dmgw': g('missle_damage_range_w') or g('missle_dammge_range_w') or m.get('DamageRangeW') or m.get('CollidRangeW') or 0,
        'int': g('missle_damage_interval'), 'vanish': g('missle_vanish_after_collide'), 'dn': g('missle_damage_num'),
        'vanish_skill': g('missle_vanish_skill_id'), 'collide_skill': g('missle_collide_skill_id'),
        'p1': m.get('Param1'), 'param2': g('missle_param2'),
    }


def dmg_coef(s, lv):
    """Hệ số sát thương thô của một nhát ở cấp lv; None nếu chiêu không gây sát thương. damage_life_monster (sát thương cộng thêm lên
    NPC của chiêu sát khí) góp phần Z khi damage_life không có Z, như quy đổi cũ"""
    x = z = f = st = None; hit = False
    for e in magics(s, 'damage'):
        m = e.get('magic')
        ss = sum(mv(e, 'damage_factor_' + k, lv) or 0 for k in 'abcde')
        # damage_reserved là sát thương khi chiêu tấn công ghi hệ số theo chỉ số (Huyền Võ Kiếm Trận: "mỗi kiếm khí gây sát thương
        # [=damage_0]"); chỉ có Z thì là tham số khác (tốc xung kích Dương Gia, độ bền lưới, cơ quan)
        if m not in ('damage_life', 'damage_life_monster') and not (m == 'damage_reserved' and ss and s.get('Type') == 1): continue
        xx = mv(e, 'damage_factor_x', lv); zz = mv(e, 'damage_factor_z', lv); ff = mv(e, 'damage_factor_f', lv)
        if not (xx or zz or ff or ss): continue
        hit = True
        x = x if x is not None else xx
        z = z if z else zz
        f = f if f is not None else ff
        st = st if st else (ss or None)
    pct = None
    for e in magics(s, 'imme'):
        if e.get('magic') == 'imme_life_percent_damage': pct = mv(e, 'damage_factor_z', lv); hit = True
    if not hit: return None
    c = (x or 0) / 100 * RAW_KX
    # chỉ có hệ số theo công vũ khí (F: Phần Cầm Chử Hạc Quyết): hệ số lực đánh 0, phần F ở SkillDef.WpnK (wpn_k; vòng 4 lô 14, trước coi F
    # như phần trăm đòn thường)
    if c <= 0 and pct: c = 1.0              # chỉ có % sinh lực tối đa (đánh người chơi): tạm 1
    return c


def wpn_k(s, lv):
    """Phần trăm ngoại công vũ khí cộng vào mỗi đòn (damage_factor_f của damage_life, chia 100) ở cấp lv; 0 nếu chiêu không có"""
    for e in magics(s, 'damage'):
        if e.get('magic') == 'damage_life':
            f = mv(e, 'damage_factor_f', lv)
            if f: return f / 100
    return 0


# Hệ số theo tiềm năng của JX2 (damage_factor_a..e; mô tả client "Hiệu quả liên quan …"): a Sức mạnh, b Gân cốt, c Thân pháp,
# d Nội công, e Linh hoạt, sang tiềm năng của game theo cùng bảng Jx2Attrs.POT5 của phần đồ. [Đ] mỗi điểm tiềm năng cộng hệ số/100 điểm
# sát thương, quy ra hệ số đòn như phần Z (KZ); lõi tính lúc chạy theo tiềm năng thật (SkillDef.AttrK, DpsK; chủ dự án 22/12/2026)
ATTR_OF = {'a': 'coluc', 'b': 'thechat', 'c': 'phanxa', 'd': 'noinang', 'e': 'cambien'}


def attr_k(s, lv, groups, names):
    """Hệ số theo tiềm năng (khóa tiềm năng của game → hệ số mỗi điểm) của magic đầu tiên trong names có ghi a..e"""
    for g in groups:
        for e in magics(s, g):
            if e.get('magic') not in names: continue
            r = {ATTR_OF[k]: round(mv(e, 'damage_factor_' + k, lv) / 100, 6) for k in 'abcde' if mv(e, 'damage_factor_' + k, lv)}
            if r: return r
    return None


# Trạng thái tốt có trị số theo thuộc tính của người tung (JX2 a..e là % mỗi điểm: Kim Chung Tráo "điểm phòng ngự ngoại công tăng 25(b)"
# là 25% Gân cốt): trường Buff → khóa "<trường>.<tiềm năng>" của SkillDef.BuffK, lõi cộng lúc tung chiêu
BUFF_K = {'state_o_defence_point_add': 'pdef', 'state_i_defence_point_add': 'mdef', 'state_accuracy_point_increase': 'acc', 'state_damage_point': 'dmg',
          'state_attack_speed_add': 'haste', 'state_burst_enhance_rate': 'burst', 'state_max_damage': 'maxdmg',
          'state_p_attack_percent_add': 'atkp', 'state_m_attack_percent_add': 'atkp', 'state_neili_per_per8f': 'mpregen'}
# a..e là phần trăm mỗi điểm cho tốc, tỉ lệ sát thương tối đa, lực đánh phần trăm (chia 10000 ra phần); hồi nội lực mỗi 8 khung chia 500000
# (Độ Nguyên Quyết d 10 là 0,002% nội lực mỗi giây mỗi điểm Nội công, cùng thang z / 5000 của phần cố định); còn lại là điểm (chia 100)
BUFF_K_DIV = {'haste': 10000, 'burst': 10000, 'maxdmg': 10000, 'atkp': 10000, 'mpregen': 500000}


def buff_k(s, lv):
    r = {}
    for e in magics(s, 'state'):
        f = BUFF_K.get(e.get('magic'))
        if not f: continue
        for k in 'abcde':
            v = mv(e, 'damage_factor_' + k, lv)
            # tốc đánh, tốc thi triển: a..e là phần trăm mỗi điểm (Quang Minh Bút Pháp 0,01% → 0,2% Thân pháp), lõi lưu phần
            # tốc đánh và tốc thi triển của JX2 là hai trạng thái, lõi chỉ có một tốc nên lấy mức lớn hơn (Nghiệp Hỏa Trận Phụ Kỳ ghi cả hai)
            if v: r['%s.%s' % (f, ATTR_OF[k])] = max(r.get('%s.%s' % (f, ATTR_OF[k]), 0), round(v / BUFF_K_DIV.get(f, 100), 7)) if f in ('atkp', 'haste', 'burst') else round(r.get('%s.%s' % (f, ATTR_OF[k]), 0) + v / BUFF_K_DIV.get(f, 100), 7)
        # trần của lực đánh phần trăm theo tiềm năng (damage_factor_m, Sát ý 10% → 25%)
        m = mv(e, 'damage_factor_m', lv)
        if f == 'atkp' and m and any(mv(e, 'damage_factor_' + k, lv) for k in 'abcde'): r['atkp.cap'] = round(m / 100, 4)
    return r or None


def dmg_z(s, lv):
    """Trị số cộng thẳng của một nhát (JX2 damage_life Z) và phần chỉ cộng khi đánh NPC (damage_life_monster Z)"""
    a = b = 0
    for e in magics(s, 'damage'):
        m = e.get('magic'); z = mv(e, 'damage_factor_z', lv) or 0
        if m == 'damage_life' and not a: a = z
        elif m == 'damage_life_monster' and not b: b = z
    return a, b


def persist(s, lv):
    return attr(s, 'base', 'skill_effect_persist_time', lv)


def code_skill(v):
    """Giá trị trạng thái mã hóa id chiêu ở 16 bit cao (id << 16 | cấp)"""
    try: v = int(v)
    except (TypeError, ValueError): return None
    return v >> 16 if v > 65535 else None


def states(s, lv, as_bad=False):
    """Trạng thái xấu (lên kẻ địch) và tốt (lên mình) của một chiêu, đã quy đổi sang trường của Buff ở lõi; trả kèm xác suất dính
    (probability_factor_x hoặc common_probability) và tên magic gốc"""
    bad, good, raw_bad, raw_good = {}, {}, [], []
    common = None
    for e in magics(s, 'state'):
        if e.get('magic') == 'common_probability': common = mv(e, 'probability_factor_x', lv)
    cc_ch = None; other_ch = None; qg_ch = None; npc_dot = None; base_dot = None
    # xác suất ghi của từng nhóm (kể cả 100%): khống chế, phong tỏa khinh công, chảy máu, còn lại; nhóm có xác suất riêng tách sang hiệu ứng
    # xấu thứ hai (SkillDef.Debuff2) khi chiêu có nhiều nhóm
    px = {}
    def chance(e):
        px = mv(e, 'probability_factor_x', lv)
        if px is None and common is not None: px = common
        return None if px is None else max(0.0, min(1.0, px / 100.0))
    for e in magics(s, 'state'):
        m = e.get('magic'); z = mv(e, 'damage_factor_z', lv) or 0; x = mv(e, 'damage_factor_x', lv) or 0
        c = mv(e, 'damage_factor_c', lv) or 0; ee = mv(e, 'damage_factor_e', lv) or 0
        if m in BAD and not (m == 'state_dodge_percent_adjust' and z >= 0 and not as_bad):
            raw_bad.append(m); ch = chance(e)
            grp = 'cc' if m in CC_STUN or m in ('state_fetter', 'state_random_curse', 'state_block_type', 'state_block_left_skill') else 'qg' if m == 'state_block_qinggong' else 'bl' if m == 'state_bleeding' else 'ot'
            if ch is not None: px[grp] = max(px.get(grp, 0), ch)
            if m in CC_STUN or m == 'state_fetter' or m == 'state_random_curse':
                if ch is not None and ch < 1: cc_ch = max(cc_ch or 0, ch)
            elif m == 'state_block_qinggong':
                if ch is not None and ch < 1: qg_ch = max(qg_ch or 0, ch)
            elif ch is not None and ch < 1: other_ch = max(other_ch or 0, ch)
            # ngủ (state_sleep): như choáng, bị đánh thì tỉnh (Buff.Sleep)
            if m == 'state_sleep': bad['Stun'] = True; bad['Sleep'] = True
            # tê liệt (state_paralysis, engine KSpecialAttribute::Palsy): vẫn như choáng, thêm Buff.Palsy để người mang ra đòn mất 25% đòn
            # (Game.Hit, chủ dự án chốt 30/12/2026)
            elif m == 'state_paralysis': bad['Stun'] = True; bad['Palsy'] = True
            elif m in CC_STUN: bad['Stun'] = True
            elif m == 'state_fetter': bad['Root'] = True
            # lời nguyền (Tâm Cổ): z = số giây × 65536 + phần nghìn xác suất mỗi giây rơi vào trạng thái ngẫu nhiên (Buff.Curse, CurseDur);
            # trước quy về choáng 30%
            elif m == 'state_random_curse':
                if z > 0: bad['Curse'] = round((int(z) & 0xFFFF) / 1000, 4); bad['CurseDur'] = int(z) >> 16
            elif m == 'state_block_qinggong': bad['NoQg'] = True     # phong tỏa khinh công (Game.CanLeap, chủ dự án 23/12/2026)
            elif m in ('state_block_type', 'state_block_left_skill'): bad['Silence'] = True     # phong chiêu, khóa võ công (Buff.Silence)
            elif m == 'state_slow': bad['Slow'] = max(bad.get('Slow', 0), min(0.85, abs(z or c * 5) / 100))
            elif m in ('state_slow_attack', 'state_attack_speed_dec', 'state_burst_dec_rate'):
                if not z: continue   # dòng rỗng ở cấp này: không gán mặc định (rà soát 22/12/2026)
                v = abs(z) / 100 if 0 < abs(z) < 1000 else 0.3
                bad['AtkSlow'] = max(bad.get('AtkSlow', 0), min(0.6, v))
            elif m == 'state_attack_rate_point_reduce':
                # giảm chính xác (Linh Miêu Vận "chính xác kẻ thù giảm 150 điểm"): lõi đo chính xác khác thang JX2, quy 500 điểm = 100%
                bad['AccP'] = -min(0.6, max(-bad.get('AccP', 0), abs(z) / 500 if z else 0.15))
            elif m == 'state_attack_rate_percent_reduce':
                bad['AccP'] = -min(0.6, max(-bad.get('AccP', 0), abs(z) / 100 if 0 < abs(z) <= 100 else 0.15))
            elif m in ('state_p_attack_percent_dec', 'state_m_attack_percent_dec', 'state_observe_dec'):
                if not z: continue
                v = abs(z) / 100 if 0 < abs(z) <= 100 else 0.15
                bad['AtkP'] = -min(0.6, max(-bad.get('AtkP', 0), v))
            # Giảm phòng theo đúng lớp, đúng loại của engine như dòng đồ (docs/thiet-ke/co-che-lech-29-12.md mục 5, chủ dự án giao 29/12/2026;
            # trước mọi dạng quy về Debuff.DefP, phần trăm điểm phòng cả ngoại lẫn nội, dạng điểm quy về 15%):
            # [E] *_parmor_per_dec (KSpecialAttribute::DecPhysicalParmorPer, DecMagicParmorPer, "phòng thủ trang bị") là phần trăm điểm phòng
            # đúng loại (Buff.PdefP ngoại, MdefP nội; game không có lớp trang bị riêng nên lấy lớp điểm như dòng đồ pdefdown, mdefdown)
            elif m in PER_DEC:
                if not z: continue
                f = 'MdefP' if m in MAGIC_DEC else 'PdefP'
                v = abs(z) / 100 if 0 < abs(z) <= 100 else 0.15
                bad[f] = -min(0.6, max(-bad.get(f, 0), v))
            # [E] *_parmor_poi_dec (DecPhysicalParmorPoint) là tỉ lệ phòng đúng loại (Buff.PdefR, MdefR), JX2 ghi phần trăm (Huyền Thủy Trận 4% → 16%)
            elif m in POI_DEC:
                if not z: continue
                f = 'MdefR' if m in MAGIC_DEC else 'PdefR'
                bad[f] = -min(0.6, max(-bad.get(f, 0), abs(z) / 100))
            # điểm phòng đúng loại theo trị của chiêu (Buff.Pdef, Mdef âm: Kim Tỏa Trận 60 → 360 điểm, Tàn Vân Kiếm Canh 100 điểm)
            elif m in PT_DEC:
                if not z: continue
                f = 'Mdef' if m in MAGIC_DEC else 'Pdef'
                bad[f] = min(bad.get(f, 0), -abs(z))
            # xuyên hộ giáp (Bá Vương Tạ Giáp 5 → 85 điểm; Buff.ArmorDec, vòng 4 lô 14, trước quy về giảm phòng thủ 15%)
            elif m == 'state_armor_dec':
                if z > 0: bad['ArmorDec'] = max(bad.get('ArmorDec', 0), z)
            # chảy máu (state_bleeding) là trạng thái đánh dấu, tự nó không mất máu (Buff.Bleed): Huyết Cổ hút máu, ấn Minh Giáo kích khi có nó
            elif m == 'state_bleeding': bad['Bleed'] = True
            elif m in ('state_lost_p_life_per18', 'state_move_damage_life_per18'):
                # mất % sinh lực tối đa mỗi giây (Buff.DpsHpP; Truy Hồn ấn chỉ khi di chuyển, Buff.MoveOnly)
                if z > 0: bad['DpsHpP'] = round(max(bad.get('DpsHpP', 0), z / 100), 4)
                if m == 'state_move_damage_life_per18': bad['MoveOnly'] = True
            # mất phần sinh lực mỗi lần tự ra đòn (Buff.CastHurt: Nguyệt Thực Khúc 70 → 118 phần nghìn, Thi Cổ); trước quy về độc giả
            elif m == 'state_damage_life_when_doskill':
                if z > 0: bad['CastHurt'] = round(max(bad.get('CastHurt', 0), z / 1000), 4)
            # phần điểm mỗi lần tự ra đòn: script server ghi X% lực đánh người tung (Thi Cổ 30% → 110%, Buff.CastHurtAtk, lõi đổi ra điểm lúc
            # gắn), bản client ghi Z điểm (20 → 80, Buff.CastHurtFlat)
            elif m == 'state_damage_life_point_when_doskill':
                if x > 0: bad['CastHurtAtk'] = round(max(bad.get('CastHurtAtk', 0), x / 100), 4)
                if z > 0: bad['CastHurtFlat'] = max(bad.get('CastHurtFlat', 0), z)
            # phần độc cộng thêm khi mục tiêu là quái (Phong Cổ: quái nhận thêm một bản gấp đôi): Buff.DpsNpcK tính ở cuối
            elif m == 'state_lost_life_per18_monster':
                npc_dot = (x, z)
            elif m in DOT:
                # Độc đúng số JX2 (chủ dự án chốt 24/12/2026: chuyển hết độc các phái theo JX2): X% lực đánh mỗi giây (Buff.Dps, phần lần
                # công) cộng Z điểm mỗi giây (Buff.DpsFlat); độc cổ phát mỗi 3 giây nên chia 3. Trước quy X% × 1,5 + Z × 3/800 lần công, trần 1,5
                k3 = 3 if m == 'state_gu_poison_damage' else 1
                if x > 0: bad['Dps'] = round(max(bad.get('Dps', 0), x / 100 / k3), 4)
                if z > 0: bad['DpsFlat'] = round(max(bad.get('DpsFlat', 0), z / k3), 1)
                if m == 'state_lost_life_per18': base_dot = (x, z)
                # độc cổ "không gây tử vong" (Buff.NoKill); Huyết Cổ chỉ hút máu khi mục tiêu đang chảy máu (Buff.NeedBleed)
                if m in ('state_gu_poison_damage', 'state_blood_extract'): bad['NoKill'] = True
                if m == 'state_blood_extract': bad['NeedBleed'] = True
            elif m == 'state_dodge_percent_adjust': bad['Dodge'] = -min(0.4, abs(z) / 100)
            continue
        if as_bad: continue
        put = lambda k, v, cap: good.__setitem__(k, round(max(good.get(k, 0), min(cap, v)), 3))
        # Điểm phòng, điểm chính xác, điểm sát thương giữ đúng số điểm JX2 (Buff.Pdef, Mdef, Acc, Dmg; 24/12/2026); phần theo thuộc tính
        # của người tung (a..e) đọc riêng ở buff_k, nên magic chỉ có a..e (Kim Chung Tráo) không có Z vẫn tính là đã biết
        pts = lambda k, v: good.__setitem__(k, max(good.get(k, 0), v)) if v > 0 else None
        known = True
        if m in ('state_p_attack_percent_add', 'state_m_attack_percent_add', 'state_weapondam_percent_add', 'state_add_damage_percent') and z > 0: put('AtkP', z / 100, 0.6)
        # tăng uy lực đòn xung kích kế tiếp (Buff.ChargeP; vòng 4 lô 14, trước gộp vào lực đánh)
        elif m == 'state_charge_attack_add' and z > 0: put('ChargeP', z / 100, 1)
        elif m in ('state_strength_add_percent', 'state_energy_add_percent', 'state_dexterity_add_percent', 'state_observe_add_percent') and z > 0: put('AtkP', z / 100, 0.3)
        elif m == 'state_damage_point': pts('Dmg', z)
        # tỉ lệ sát thương tối đa (Buff.MaxDmgP: Thiên Hỏa Diễm Dương 4% → 8%); trước quy về lực đánh +10%
        elif m == 'state_max_damage' and z > 0: put('MaxDmgP', z / 100, 0.5)
        elif m in ('state_attack_add_spec', 'state_max_damage', 'state_maximumattack'): put('AtkP', 0.1, 0.6)
        # Đổi đòn thường (Long Trảo Thủ, Thất Bảo Chiếu Pháp, Quang Minh Bút Pháp): giá trị là id chiêu × 65536 + cấp; đòn thường thành chiêu
        # đó trong lúc tăng sức còn (Buff.Basic, lõi lấy cấp theo cấp chiêu gốc)
        elif m == 'state_convert_common_attack' and z > 0: good['Basic'] = 'jx%d' % (int(z) >> 16)
        # [E] bỏ qua x% điểm phòng mỗi đòn (KSpecialAttribute::IgnorePointDefencePercent, Long Trảo Thủ 45% → 75%): chắc chắn, không đụng
        # tỉ lệ phòng (Buff.PtPen); khác state_ignore_defence là xác suất bỏ qua hết phòng (Buff.Pen). Trước 29/12/2026 quy về Pen
        elif m == 'state_ignore_point_defence_per' and z > 0: put('PtPen', z / 100, 0.9)
        elif m == 'state_attack_speed_add' and z > 0: put('Haste', z / 100, 0.5)
        # tốc thi triển của chiêu (Buff.Burst), tách khỏi tốc đánh của đòn thường (Buff.Haste): chủ dự án chốt 24/12/2026
        elif m == 'state_burst_enhance_rate': put('Burst', max(z, c * 5) / 100 if (z or c) else 0.1, 0.5)
        elif m == 'state_move_speed_percent_add' and (z > 0 or c > 0): put('Speed', max(z, c * 5) / 100, 0.6)
        elif m == 'state_critical_hit_rate' and z > 0: put('Crit', z / 100, 0.4)
        elif m == 'state_dodge_percent_adjust': put('Dodge', max(z, c) / 100 if (z or c) else 0.05, 0.4)
        elif m in ('state_dodge_point_increase', 'state_perfect_dodge_rate'): put('Dodge', 0.1 if z < 500 else 0.2, 0.4)
        elif m in ('state_physical_parmor_per_add', 'state_magic_parmor_per_add') and z > 0: put('DefP', min(z, 100) / 100 * 0.6, 0.6)
        # nội công góp vào phòng thủ (chỉ Kim Cang Bất Hoại): bảng chỉnh tay ghi BuffK "mdefof.noinang", lõi nhân phần nội phòng của Nội công
        elif m == 'state_energy_i_defend_per_add': pass
        elif m == 'state_o_defence_point_add': pts('Pdef', z)
        elif m == 'state_i_defence_point_add': pts('Mdef', z)
        # [E] tỉ lệ phòng đúng loại (Buff.PdefR, MdefR như Ngự Kiếm Quyết, Xảo Chiến Quyết chỉnh tay; trước quy về phòng thủ +15% cố định)
        elif m in ('state_physical_parmor_poi_add', 'state_magic_parmor_poi_add'):
            if z > 0: put('MdefR' if m == 'state_magic_parmor_poi_add' else 'PdefR', z / 100, 1)
        elif m in ('state_armor_add', 'state_vitality_add_percent'): put('DefP', 0.15, 0.6)
        # state_fast_recovery là "thời gian thọ thương rút ngắn" (Kim Chung Tráo), không phải hồi sinh lực: game chưa có thọ thương nên bỏ qua
        elif m in ('state_life_per_per8f', 'state_life_restore_per8f', 'state_life_restore_per10s', 'state_life_per10s_anytime', 'state_life_percent_per10s_anytime'): put('HpRegenP', 0.02, 0.05)
        elif m in ('state_neili_per_per8f', 'state_neili_restore_per10s', 'state_neili_per10s_anytime'): put('MpRegenP', 0.02, 0.05)
        elif m == 'state_reduce_damage_percent' and z > 0: put('Dr', z / 100, 0.5)
        elif m == 'state_receive_half_damage' and z > 0: put('Dr', z / 200, 0.5)
        elif m in ('state_physical_damage_absorb', 'state_magic_damage_absorb', 'state_shelter_new'): put('Shield', 1.5, 3)
        elif m == 'state_accuracy_point_increase': pts('Acc', z)
        elif m == 'state_attack_rate_point_add': put('AccP', z / 500 if z else 0.2, 0.6)
        elif m == 'state_accuracy_percent_adjust' and z > 0: put('AccP', z / 100, 0.6)
        elif m in ('state_physic_damage_rebound', 'state_magic_damage_rebound'): put('Thorns', z / 100 if z > 0 else 0.1, 0.8)   # phản đòn (Buff.Thorns, lõi có từ đợt 7b đồ)
        # miễn dịch trạng thái xấu (Buff.Immune, xác suất; JX2 z là phần trăm), trước quy giả thành giảm 10% sát thương
        elif m == 'state_immune': put('Immune', (z / 100) if z > 0 else 1, 1)
        elif m == 'state_life_max_percent_add': put('Dr', 0.1, 0.5)
        # kháng khống chế theo loại trong lúc tăng sức (Kim Chung Tráo kháng choáng, Thái Ất Tiêu Diêu Công kháng đánh lui và định thân)
        elif m == 'state_vertigo_immune' and z > 0: put('CcStun', z / 100, 0.9)
        elif m == 'state_fetter_immune' and z > 0: put('CcRoot', z / 100, 0.9); put('CcKnock', z / 100, 0.9)
        elif m == 'state_knockback_immune' and z > 0: put('CcKnock', z / 100, 0.9)
        elif m == 'state_no_affect_per_att_speed' and z > 0: put('CcSlow', z / 100, 0.9)
        elif m == 'state_mana_replace_per_damage' and z > 0: put('Dr', z / 200, 0.35)     # nội lực triệt tiêu một phần sát thương (Vô Ngã Tâm Pháp)
        else: known = False
        if known: raw_good.append(m)
    # trạng thái ghi dạng _dec trên chính mình (Vô Trần Thần Công: lực đánh giảm khi bật); chiêu có hiệu ứng chỉ dành cho kẻ địch (mất máu
    # khi tự ra đòn của Nguyệt Thực Khúc) thì trạng thái tốt là lên kẻ địch, giữ hiệu ứng xấu
    if good and (s.get('UseRange') or 9999) >= 9000 and 'CastHurt' not in bad:
        for e in magics(s, 'state'):
            if e.get('magic') in ('state_p_attack_percent_dec', 'state_m_attack_percent_dec'):
                z = mv(e, 'damage_factor_z', lv) or 0
                if z: good['AtkP'] = -min(0.8, abs(z) / 100)
        bad = {}; raw_bad = []
    # độc lên quái nhận thêm (state_lost_life_per18_monster so với state_lost_life_per18): tỉ lệ theo Z, không có Z thì theo X
    if npc_dot and base_dot and ('Dps' in bad or 'DpsFlat' in bad):
        r = npc_dot[1] / base_dot[1] if base_dot[1] else (npc_dot[0] / base_dot[0] if base_dot[0] else 0)
        if r > 0: bad['DpsNpcK'] = round(r, 3)
    # Xác suất riêng từng nhóm (chủ dự án duyệt 24/12/2026, vòng 4): chiêu có nhiều nhóm hiệu ứng xấu thì nhóm chính (hiệu ứng thường, không
    # có thì khống chế) mang xác suất của nó, nhóm có ghi xác suất riêng (khống chế, phong tỏa khinh công, chảy máu) thành hiệu ứng xấu thứ
    # hai bad2 với xác suất của nhóm đó, kể cả 100% ở cấp cao (để mọi cấp cùng cấu trúc); nhóm không ghi xác suất thì đi cùng nhóm chính.
    # Trước đây lõi chỉ có một xác suất nên khống chế hiếm đi kèm hiệu ứng luôn dính bị bỏ (Tĩnh Dạ Tư mất ngủ 6–10%)
    note = None
    ch = None; bad2 = None
    if bad:
        G3 = {'cc': ('Stun', 'Root', 'Sleep', 'Palsy', 'Silence'), 'qg': ('NoQg',), 'bl': ('Bleed',)}
        P = [(g, [k for k in ks if k in bad]) for g, ks in G3.items()]
        P = [(g, ks) for g, ks in P if ks]
        ot = [k for k in bad if not any(k in ks for ks in G3.values())]
        if ot: P = [('ot', ot)] + P
        if len(P) <= 1:
            ch = cc_ch if any(k in bad for k in G3['cc']) else qg_ch if 'NoQg' in bad else other_ch
        else:
            main = P[0][0]; mp = px.get(main)
            ch = mp if mp is not None and mp < 1 else None
            b2 = {}; c2 = None
            for g, ks in P[1:]:
                if px.get(g) is None: continue
                for k in ks: b2[k] = bad.pop(k)
                c2 = max(c2 or 0, px[g])
            if b2: b2['Chance'] = round(c2, 3); bad2 = b2
    return bad, good, ch, raw_bad, raw_good, note, bad2


# Hiệu ứng xấu theo tiềm năng của người tung (JX2 a..e của trạng thái xấu, m là trần phần trăm): magic → trường Buff của SkillDef.DebuffK.
# Phần trăm mỗi điểm chia 10000 ra phần (Bạo Sát Kình e 10 là 0,1% phòng mỗi điểm Linh hoạt), điểm chính xác chia 100 (Linh Miêu Vận c 15
# là 0,15 điểm mỗi điểm Thân pháp); giảm thì âm
# giảm phòng thủ trang bị theo tiềm năng vào đúng loại (PdefP ngoại, MdefP nội) như phần cố định (states, 29/12/2026)
DEBUFF_K = {'state_physical_parmor_per_dec': 'PdefP', 'state_magic_parmor_per_dec': 'MdefP', 'state_physical_parmor_per_dec_no_ignore': 'PdefP',
            'state_magic_parmor_per_dec_no_ignore': 'MdefP', 'state_p_attack_percent_dec': 'AtkP', 'state_m_attack_percent_dec': 'AtkP',
            'state_attack_rate_point_reduce': 'Acc', 'state_attack_rate_percent_reduce': 'AccP', 'state_slow': 'Slow',
            'state_attack_speed_dec': 'AtkSlow', 'state_burst_dec_rate': 'AtkSlow', 'state_damage_life_when_doskill': 'CastHurt'}


def debuff_k(s, lv):
    r = {}
    for e in magics(s, 'state'):
        f = DEBUFF_K.get(e.get('magic'))
        if not f: continue
        got = False
        for k in 'abcde':
            v = mv(e, 'damage_factor_' + k, lv)
            if not v: continue
            got = True
            # CastHurt ghi phần nghìn (trần m 150 là 15%), các trường khác phần trăm
            r['%s.%s' % (f, ATTR_OF[k])] = round((1 if f in ('Slow', 'AtkSlow', 'CastHurt') else -1) * v / (100 if f == 'Acc' else 100000 if f == 'CastHurt' else 10000), 7)
        m = mv(e, 'damage_factor_m', lv)
        if got and m: r[f + '.cap'] = round(m if f == 'Acc' else m / 1000 if f == 'CastHurt' else m / 100, 4)
    return r or None


def knock(s, lv):
    for e in magics(s, 'damage') + magics(s, 'imme'):
        if e.get('magic') in ('damage_knockback', 'imme_knockback', 'imme_must_knockback'):
            # z là quãng lùi theo đơn vị 16 điểm bản đồ như CollidRange (Toái Kim Tiễn z = 9: chủ dự án đo 2,5 ô, 9 × 16 / 60 = 2,4)
            z = mv(e, 'damage_factor_z', lv) or 3
            return max(0.5, min(5.0, round(z * CELL / UNIT, 2)))
    return None


def node_chain(db, s, lv, burst):
    """Các chiêu tự phát theo sau (NextSkillID), kèm khung bắt đầu tính từ lúc tung chiêu chính. Vòng lặp (cầm khúc, vũ đạo tự gọi
    lại chính nó) thì lặp tới hết BurstTime của chiêu chính."""
    out = [(s, 0.0)]; x = s; t = 0.0; steps = 0; cap = burst if burst and burst > 0 else 120
    while x.get('NextSkillID') and steps < 60:
        w = attr(x, 'base', 'skill_nextskill_wait_time', lv)
        if w is None: w = x.get('NextSkillWaitTime') or 0
        nx = db.get(x['NextSkillID'])
        if nx is None or w >= 9000: break
        loop = any(nx is y for y, _ in out)
        t += w; steps += 1
        if loop and (t > cap or w <= 0): break
        # chuỗi không vòng: dừng sau BurstTime cộng 1 giây (Đả Cẩu Côn Trận: "múa côn kéo dài 10 giây", BurstTime 181 khung)
        if not loop and t > max(cap + 18, 60): break
        out.append((nx, t)); x = nx
    return out


def extra_nodes(db, x, t, lv):
    """Chiêu con phát kèm một nút: của thú nuôi (Thúy Yên Linh Nữ chỉ huy Linh Điêu), của trạng thái lan tỏa, của đạn khi tan, va chạm"""
    out = []
    for e in magics(x, 'imme'):
        if e.get('magic') == 'imme_ask_pet_to_use_skill':
            k = db.get(mv(e, 'damage_factor_z', lv))
            if k: out.append((k, t + 4, 'thú nuôi'))
    for e in magics(x, 'state'):
        if e.get('magic') == 'state_diffuse_skill_effect':
            k = db.get(code_skill(mv(e, 'damage_factor_z', lv)))
            if k: out.append((k, t + 18, 'lan tỏa'))
        if e.get('magic') == 'state_receive_damage_when_get_wound':
            # ấn ký Minh Giáo Huyết Nhân: kẻ địch mang ấn bị chảy máu thì phát chiêu con (id << 16 | cấp); lõi chưa có điều kiện chảy
            # máu nên coi như phát luôn [quy đổi]
            k = db.get(code_skill(mv(e, 'damage_factor_z', lv)))
            if k: out.append((k, t + 18, 'ấn ký'))
    mi = missile(x, lv)
    if mi:
        for k in ('vanish_skill', 'collide_skill'):
            if mi.get(k) and db.get(mi[k]):
                dt = mi['wait'] + (mi['life'] if k == 'vanish_skill' and mi['speed'] else 0)
                out.append((db.get(mi[k]), t + min(dt, 36), 'đạn tan' if k == 'vanish_skill' else 'đạn chạm'))
    return out


def ani_names(s, col):
    a = (s.get('client') or {}).get(col) or ''
    out = []
    for p in re.split(r'[,，|]', a):
        p = p.strip().lstrip(':*').strip()
        if p and p not in out: out.append(p)
    return out


def ani_seq(s, col):
    """Chuỗi động tác: bảng chiêu client ghi dấu ':' ở đầu (':弹琴1a,弹琴1b') là engine phát lần lượt, động tác đầu một lần (ngồi xuống),
    động tác sau là vòng lặp (gẩy đàn); không có dấu ':' thì các tên là phương án thay thế (ani_names) và trả None. Giữ đủ thứ tự, không
    bỏ trùng (':冲锋1,冲锋1' là vào và lặp cùng một động tác). Nhiều chuỗi thay thế nhau cách bằng '|' (':刀易筋经,刀易筋经|:棍易筋经,…')
    thì lấy chuỗi đầu"""
    a = ((s.get('client') or {}).get(col) or '').split('|')[0].strip()
    if not a.startswith(':'): return None
    out = [p.strip().lstrip('*').strip() for p in re.split(r'[,，]', a[1:])]
    out = [p for p in out if p]
    return out if len(out) >= 2 else None


def per_target(mi):
    """Số viên của một lượt sinh đạn trúng một mục tiêu và khoảng khung giữa hai viên"""
    n, f, gd = mi['n'], mi['form'], mi['gd']
    if mi.get('order') == 6 and n > 1:
        # Mã máy chủ SO2GameSvrD (29/12/2026): thứ tự 6 cho mỗi viên một khung riêng ngẫu nhiên trong 0 … MissleGenerateData − 1; vị trí theo
        # hình thế (tường: rải ngang). [Đ] một phần sáu số viên trúng một mục tiêu; Lưu Quang Tuyệt Ảnh Tiễn chỉnh tay ở ovr_duonggia_conlon.py
        return max(1, int(math.ceil(n / 6.0))), 0, False
    seq = gd and gd >= 2 and n > 1
    if n <= 1: return 1, 0, False
    if f == 1: return n, (gd if gd else 0), False
    if f == 2: return (n, gd, False) if seq else (1, 0, True)
    if f == 3: return 1, 0, True
    if f in (0, 4, 5): return (n, gd, False) if seq else (max(1, int(math.ceil(n / 3.0))), 0, False)
    return (n, gd, False) if seq else (1, 0, True)


def model(db, s, lv):
    """Mô hình một chiêu chính ở cấp lv. Trả dict; 'notes' ghi cách suy ra những chỗ không đọc thẳng"""
    M = {'id': s['id'], 'name': s['name'], 'type': s.get('Type'), 'tt': s.get('TargetType'), 'notes': []}
    note = M['notes'].append
    use = attr(s, 'base', 'skill_use_range', lv) or s.get('UseRange')
    B = attr(s, 'base', 'skill_burst_time', lv) or s.get('BurstTime') or 0
    M['burst'] = B; M['use'] = use
    # Thời gian ra chiêu (động tác) đo trong GameServer (~/personal/jx2-skill-timeline, 23/12/2026): làm tròn lên của burst × 100 ÷
    # |BurstSpeed|. Nhát của chiêu con rơi sau mốc này thì chạy tiếp khi người đã tự do (nhịp có At > 1)
    # Ưu tiên số trong timeline (TL_ACTION, gen_skills nạp; bộ đọc script của nó tính skill_burst_time theo cấp đúng như server)
    bsp = abs(s.get('BurstSpeed') or 100) or 100
    ta = TL_ACTION.get(s['id'])
    M['action'] = (ta[min(lv, len(ta)) - 1] if isinstance(ta, list) else ta) if ta else (int(math.ceil(B * 100.0 / bsp - 1e-9)) if B else 0)
    # BurstSpeed là tốc phát cả chuỗi của chiêu (động tác, MissleWaitTime, chiêu con theo sau): mốc nhát chia cùng tỉ lệ (Sư Tử Hống
    # BurstSpeed 600: động tác 11 khung, tiếng gầm ở khung 54 / 6 = 9, không phải 3 giây sau)
    M['bscale'] = bsp / 100.0
    cd = attr(s, 'base', 'skill_cast_interval', lv)
    if cd is None: cd = default(s, 'skill_cast_interval')
    M['cd'] = (cd or 0) / FPS
    M['mp'] = attr(s, 'cost', 'cost_mana_point', lv) or 0
    M['mp_ps'] = attr(s, 'cost', 'cost_mana_per_second', lv)
    # nội lực theo phần nội lực tối đa (SkillDef.MpP: Yên Vũ Mê Li 4%)
    M['mp_p'] = (attr(s, 'cost', 'cost_mana_percent', lv) or 0) / 100
    # tốn phần sinh lực tối đa (SkillDef.HpCost: Thiên Kiếp Phần 5%, Vẫn Thương ấn 4% tới 10%)
    M['hp_cost'] = (attr(s, 'cost', 'cost_life_percent', lv) or 0) / 100
    M['sk'] = attr(s, 'cost', 'cost_momentum', lv)
    M['horse'] = int(s.get('HorseLimit') or 0)
    ty = s.get('Type')
    if ty == 3:
        M['kind'] = 'passive'; return M
    # ----- Các nút: chiêu chính, chiêu tự phát theo sau, chiêu đi kèm khi xung kích tới nơi, chiêu con của thú nuôi, lan tỏa, đạn -----
    nodes = [(x, t, 'chuỗi' if i else 'chính') for i, (x, t) in enumerate(node_chain(db, s, lv, B))]
    if s.get('FollowingSkillID') and db.get(s['FollowingSkillID']):
        f = db.get(s['FollowingSkillID'])
        # xung kích JX2 kéo dài theo quãng đường (BurstTime là trần); lõi lướt tức thì, nên đòn khi tới nơi tính từ khung 8 [quy đổi]
        off = 8.0 if ty == 20 else max(1.0, B - 2)
        nodes += [(x, off + t, 'xung kích') for x, t in node_chain(db, f, lv, f.get('BurstTime') or 18)]
    i = 0
    while i < len(nodes) and len(nodes) < 80:
        x, t, why = nodes[i]
        for k, tk, w in extra_nodes(db, x, t, lv):
            if not any(k is y and abs(tt - tk) < 1 for y, tt, _ in nodes): nodes.append((k, tk, w))
        i += 1
    trap = ty == 8
    # Bẫy: số bẫy tối đa cùng lúc là số đạn của chiêu (skill_missle_num, "Số bẫy tối đa")
    M['trap_n'] = (missile(s, lv) or {}).get('n', 1) if trap else None
    # Xung kích (Type 20): đòn theo sau (FollowingSkillID) bắn đạn bay nhanh (đầu sói của Bôn Lang Thương) thì lõi phóng đạn thẳng
    # phía trước sau khi tới nơi; đạn chậm hoặc đứng yên (Đảo Hải Thương) thì đánh quanh chỗ tới
    fm = missile(db.get(s['FollowingSkillID']), lv) if ty == 20 and db.get(s.get('FollowingSkillID')) else None
    M['shot'] = bool(fm and (fm['speed'] or 0) >= 100)
    # ----- Nhịp gây sát thương lên một mục tiêu -----
    hits = []; zone = None; geo = None; base_c = None; dmg_nodes = []; vol = None
    for x, t, why in list(nodes):
        mi = missile(x, lv)
        if mi and mi['type'] == 4 and mi.get('p1') and code_skill(mi.get('param2')) and db.get(code_skill(mi['param2'])):
            # Trận kỳ (Minh Giáo Trận Binh): cờ đứng LifeTime khung, mỗi Param1 khung phát chiêu con ghi ở missle_param2
            ch = db.get(code_skill(mi['param2']))
            zone = zone or {'ticks': max(1, int(mi['life'] // mi['p1'])), 'every': mi['p1'] / FPS, 'from': ch['id'], 'r': missile(ch, lv) and missile(ch, lv)['dmgw'] or 13}
            cc = dmg_coef(ch, lv)
            if cc is not None: hits.append((t + mi['wait'], cc)); base_c = base_c if base_c is not None else cc
            dmg_nodes.append((ch, t)); geo = geo or missile(ch, lv) or mi
            note('trận kỳ đứng %.0f giây, mỗi %.1f giây phát chiêu %s [C]' % (mi['life'] / FPS, mi['p1'] / FPS, ch['id']))
    for x, t, why in nodes:
        c = dmg_coef(x, lv); mi = missile(x, lv)
        if mi and mi['type'] == 4 and mi.get('p1') and code_skill(mi.get('param2')): continue
        bad_here = has_magic(x, BAD, ('state',))
        if mi and mi['int'] and 0 < mi['int'] < 900 and not mi['speed'] and mi['life'] >= ZONE_MIN_LIFE * mi['int'] and (c is not None or bad_here):
            k = max(1, int(mi['life'] // mi['int']))
            if zone is None: zone = {'ticks': k, 'every': mi['int'] / FPS, 'from': x['id'], 'r': mi['dmgw'] or mi['coll']}
            if c is not None:
                dmg_nodes.append((x, t)); base_c = base_c if base_c is not None else c
                hits.append((t + mi['wait'], c))
            elif bad_here: dmg_nodes.append((x, t))
            geo = geo or mi
            continue
        if c is None:
            if bad_here and (mi or why != 'chính'): dmg_nodes.append((x, t))
            if mi and why == 'chính': geo = geo or mi
            continue
        dmg_nodes.append((x, t))
        if base_c is None: base_c = c
        if not mi:
            w = x.get('MissleWaitTime') or ((6 if ty == 20 else B * 0.55) if why == 'chính' else 1)
            if why == 'thú nuôi' and B: t = min(t, max(1.0, B * 0.5))
            hits.append((t + w, c)); continue
        geo = geo or mi
        if why == 'thú nuôi' and B: t = min(t, max(1.0, B * 0.5))      # [quy đổi] thú nuôi ra đòn trong lúc người còn thổi tiêu, không kéo dài đòn của người
        per, step, volley = per_target(mi)
        if volley and mi['n'] > 1: vol = vol or {'count': mi['n'], 'form': mi['form']}
        if per > 1 and mi['form'] in (0, 4, 5) and not step: note('%s viên hình thế %s sinh cùng lúc: tính %s viên trúng một mục tiêu [Đ]' % (mi['n'], mi['form'], per))
        if per > 1 and not step:
            # viên sinh cùng lúc rải khắp vùng: trải các nhát trong thời gian ra đòn của chính nút đó (chiêu con không ghi BurstTime: 2 khung)
            bn = (attr(x, 'base', 'skill_burst_time', lv) or x.get('BurstTime') or 0) if why == 'chính' else (x.get('BurstTime') or 0)
            step = max(1.0, min(18.0, (bn - mi['wait']) / per)) if bn > mi['wait'] else 2
        for j in range(per): hits.append((t + mi['wait'] + j * step, c))
    hits.sort()
    M['hits_raw'] = hits; M['base_c'] = base_c; M['zone'] = zone
    # id các nút gây sát thương, hiệu ứng xấu theo thứ tự: cột UseAR của nút đầu là cờ gieo trúng trượt của chiêu (gen_skills.use_ar)
    M['dmg_ids'] = [x['id'] for x, _ in dmg_nodes]
    M['attr_k'] = next((k for k in (attr_k(x, lv, ('damage',), ('damage_life',)) for x, _ in dmg_nodes) if k), None)
    # phần theo công vũ khí của nút gây sát thương đầu tiên có F (Yên Vũ Mê Li: F ở chiêu con 1821)
    M['wpn_k'] = next((w for w in (wpn_k(x, lv) for x, _ in dmg_nodes) if w), 0)
    zz = next(((a, b) for a, b in (dmg_z(x, lv) for x, _ in dmg_nodes) if a or b), (0, 0)); M['flat'], M['flat_npc'] = zz
    M['dps_k'] = next((k for k in (attr_k(x, lv, ('state',), DOT) for x in [s] + [y for y, _ in dmg_nodes]) if k), None)
    # độc cổ (state_gu_poison_damage) phát mỗi 3 giây: phần theo tiềm năng chia 3 như phần Dps (states), không thì mạnh gấp 3
    if M['dps_k'] and any(e.get('magic') == 'state_gu_poison_damage' for x in [s] + [y for y, _ in dmg_nodes] for e in magics(x, 'state')):
        M['dps_k'] = {k: v / 3 for k, v in M['dps_k'].items()}
    # ----- Trạng thái -----
    bad = {}; good = {}; chance = None; dur = None; rb = []; rg = []; bad2 = None; dk = None; bsrc = None
    src = [s] + [x for x, _ in dmg_nodes] + [x for x, _, _ in nodes]
    for x in src:
        b, g, ch, rb1, rg1, nt, b2 = states(x, lv, as_bad=trap and x is not s)
        if b and not bad:
            bad = b; chance = ch; dur = persist(x, lv); rb = rb1; bad2 = b2; dk = debuff_k(x, lv); bsrc = x
            if nt: note(nt)
        if g and not good:
            good = g; rg = rg1; M['good_dur'] = persist(x, lv)
    if trap and not bad:
        b, g, ch, rb1, rg1, nt, b2 = states(s, lv, as_bad=True)
        if b: bad, chance, dur, rb, bad2, dk = b, ch, persist(s, lv), rb1, b2, debuff_k(s, lv); good = {}
    # Ấn chờ chảy máu (state_receive_damage_when_get_wound, Hủ Thương ấn): độc của chiêu con chỉ phát khi kẻ địch mang ấn bị chảy máu; ấn
    # nằm chờ trong thời gian của chiêu chính (Buff.Wound)
    if bsrc is not None and bsrc is not s and any(x is bsrc and w == 'ấn ký' for x, _, w in nodes) and any(k in bad for k in ('Dps', 'DpsFlat', 'DpsHpP')):
        bad = {'Wound': dict(bad, _dur=dur)}; dur = persist(s, lv) or dur; chance = None; bad2 = None; dk = None
        note('ấn chờ %g giây, kẻ địch bị chảy máu thì phát độc của chiêu con %s' % (dur or 0, bsrc['id']))
    M['bad'] = bad; M['chance'] = chance; M['bad_dur'] = dur; M['raw_bad'] = rb; M['good'] = good; M['raw_good'] = rg; M['buff_k'] = buff_k(s, lv)
    M['bad2'] = bad2; M['debuff_k'] = dk
    if M.get('good_dur') is None: M['good_dur'] = persist(s, lv)
    M['push'] = next((knock(x, lv) for x, _, _ in nodes if knock(x, lv)), None)
    # xác suất đánh lui (Mị Hoa 40% tới 100%; SkillDef.PushP, lõi gieo ở mỗi nhịp vùng)
    M['push_p'] = next((mv(e, 'probability_factor_x', lv) / 100 for x, _, _ in nodes for e in magics(x, 'damage') + magics(x, 'imme')
                        if e.get('magic') in ('damage_knockback', 'imme_knockback', 'imme_must_knockback') and mv(e, 'probability_factor_x', lv) is not None), None)
    # phá phòng (SkillDef.DefAdd: Đại Tu Di Chưởng damage_attack_enemy_def_add 1 tới 4)
    M['def_add'] = next((mv(e, 'damage_factor_z', lv) / 100 for x in [s] + [y for y, _ in dmg_nodes] for e in magics(x, 'damage')
                         if e.get('magic') == 'damage_attack_enemy_def_add' and mv(e, 'damage_factor_z', lv)), 0)
    # hệ số cộng thêm khi đánh quái theo tỉ lệ X% với damage_life (SkillDef.CoefNpc: Linh Miêu Vận 60% tới 150% gấp đôi lên quái)
    lx = sum(mv(e, 'damage_factor_x', lv) or 0 for x, _ in dmg_nodes[:1] for e in magics(x, 'damage') if e.get('magic') == 'damage_life')
    nx = sum(mv(e, 'damage_factor_x', lv) or 0 for x, _ in dmg_nodes[:1] for e in magics(x, 'damage') if e.get('magic') == 'damage_life_monster')
    M['npc_k'] = round(nx / lx, 4) if lx > 0 and 0 < nx <= 1000 else 0
    M['pull'] = any(has_magic(x, ('damage_draw_near',), ('damage',)) for x, _, _ in nodes)
    M['go_near'] = has_magic(s, ('damage_go_near',), ('damage',))
    heal = any(has_magic(x, ('imme_life_point_add', 'imme_life_percent_add', 'imme_revival'), ('imme',)) for x, _, _ in nodes[:3])
    summon = any(has_magic(x, ('imme_summon_npc', 'imme_npc_corpse_revival'), ('imme',)) for x, _, _ in nodes[:3])
    dispel = has_magic(s, ('damage_dispell_type', 'imme_poison_state_dispel', 'imme_poison_damage_per_dec'), ('damage', 'imme')) and not hits
    # bỏ qua phản đòn của mục tiêu (SkillDef.ThornsIgnore: Xả Thân Quyết 25% → 100%)
    M['thorns_ign'] = next((mv(e, 'damage_factor_z', lv) / 100 for x, _, _ in nodes for e in magics(x, 'damage')
                            if e.get('magic') == 'damage_ignore_rebound_per' and mv(e, 'damage_factor_z', lv)), 0)
    # giải trừ trạng thái xấu lúc tung (SkillDef.Cleanse: Hỗn Độn Đấu Phách)
    M['dispel'] = has_magic(s, ('damage_dispell_type',), ('damage',))
    M['heal'] = heal; M['summon'] = summon
    # ----- Hình học -----
    g = geo
    M['static'] = bool(g and not g['speed'])
    M['rad'] = max(0.5, min(4.5, (g['dmgw'] or g['coll'] or 7) * CELL / UNIT / 2)) if g else None
    if zone and zone.get('r'): M['zrad'] = max(0.6, min(4.5, zone['r'] * CELL / UNIT / 2))
    M['vol'] = vol
    M['fly'] = (g['speed'] * g['life'] / UNIT) if g and g['speed'] else None
    # tốc đạn (điểm mỗi khung) của bảng đạn: lõi bay đúng tốc này (SkillDef.Speed, chủ dự án chốt 26/12/2026: thay 13 ô mỗi giây chung)
    M['speed'] = g['speed'] if g and g['speed'] else None
    M['pierce'] = bool(g and g['speed'] and not g['vanish'])
    M['ring'] = bool(g and g['form'] == 3 and g['n'] > 2)
    # ----- Loại -----
    charge = ty == 20 or s.get('MoveType') == 30 and ty != 10 or M['go_near']
    jump = ty == 21
    self_area = use is None or use >= 9000
    if ty in UTIL_TYPES and not hits: kind = 'utility'
    elif trap: kind = 'trap'
    elif hits or (zone and (bad or ty == 28)):
        if charge: kind = 'dash'
        elif (use or 0) <= 160 and not self_area: kind = 'strike'
        elif g and g['speed']:
            kind = ('nova' if self_area else 'blast') if M['ring'] else 'bolt'
        elif self_area: kind = 'nova'
        else: kind = 'blast'
    elif dispel and not good and not heal: kind = 'utility'   # chiêu có giải trừ kèm tăng sức, hồi máu vẫn là buff, heal
    elif charge or jump: kind = 'dash'
    elif heal: kind = 'heal'
    elif summon: kind = 'summon'
    elif bad and not good and s.get('TargetType') in (0, None) and self_area and not g:
        kind = 'buff'; M['good'] = {'AtkP': 0.1}; M['bad'] = {}
        note('chiêu tự thân, trạng thái xấu là hiệu ứng kèm đòn đánh của mình: quy về +10%% công [quy đổi]')
    elif bad and not good: kind = 'debuff_nova' if self_area and not (g and not g['speed'] and s.get('TargetType') != 1) else 'debuff'
    elif good or M['buff_k']: kind = 'buff'   # chỉ có trị số theo thuộc tính (Kim Lô Hộ Thể: 20% tới 60% Gân cốt) vẫn là tăng sức
    else: kind = 'utility'
    if ty == 15 and kind == 'buff': M['toggle'] = True
    M['kind'] = kind
    M['single'] = kind == 'strike' and (g is None or (g['dmgw'] or g['coll'] or 0) <= 9) and s.get('TargetType') == 2
    return M


# ---------------------------------------------------------------- Quy đổi sang trường SkillDef của lõi ----------------------------
CAST_MIN, CAST_MAX = 0.25, 6.5
# Thời gian ra chiêu (khung) theo cấp đọc từ ~/personal/jx2-skill-timeline/route-*.json (timing.action_frames), gen_skills nạp
TL_ACTION = {}
RANGE_MIN, RANGE_MAX = 1.6, 7.0
TICK_MAX = 1e9                          # [quy đổi] trần hệ số mỗi nhịp vùng (cả vùng cộng đủ mọi nhịp như JX2)
TRAP_CD = 6.0                           # [quy đổi] bẫy JX2 không có hồi chiêu mà giới hạn số bẫy và tốn Cơ quan: lõi đặt hồi chiêu tối thiểu
TRAP_NEAR = 1.0                         # bẫy đặt quanh người một ô (UseRange 32 của JX2; chủ dự án 22/12/2026)
RUSH_AT = 0.4                           # [quy đổi] xung kích: lao từ đầu đòn, tới nơi ở 40% thời gian ra đòn (JX2 lao theo tốc xung kích tới khi chạm địch)
SHOT_LEN = 3.0                          # [quy đổi] quãng bay (ô) của đạn đòn theo sau xung kích (đạn JX2 sống 2 đến 3 khung, vùng trúng dài)


def beats_of(hits, cast_frames):
    """Gộp các nhịp (khung, hệ số) thành tối đa MAX_BEATS nhịp; trả [(phần thời gian ra đòn, K)] và tổng K"""
    if not hits: return [], 0
    k0 = hits[0][1] or 1
    pts = [(t, c / k0) for t, c in hits]
    while len(pts) > MAX_BEATS:
        # gộp cặp kề nhau gần nhất
        j = min(range(len(pts) - 1), key=lambda i: pts[i + 1][0] - pts[i][0])
        a, b = pts[j], pts[j + 1]
        pts[j:j + 2] = [((a[0] + b[0]) / 2, a[1] + b[1])]
    out = []; prev = 0.0
    for t, k in pts:
        # nhịp sau thời gian ra chiêu (At > 1) nổ khi người đã tự do (lõi: Game.Tails)
        a = max(prev + 0.02, max(0.05, t / cast_frames))
        out.append((round(a, 3), round(k, 2))); prev = a
    return out, sum(k for _, k in out)


def to_game(M):
    """Trường SkillDef (dict tên trường → giá trị số/chuỗi) từ một mô hình ở một cấp; kèm 'why' (các ghi chú quy đổi)"""
    k = M['kind']; why = list(dict.fromkeys(M['notes'])); G = {'kind': k}
    use = M['use']; B = M['burst'] or 18
    self_area = use is None or use >= 9000
    rng = RANGE_MAX if self_area else max(RANGE_MIN, min(RANGE_MAX, (use or 96) / UNIT))
    hits = M.get('hits_raw') or []
    if M.get('action') and M.get('bscale', 1) != 1 and not (k == 'dash' and M['type'] == 20): hits = [(t / M['bscale'], c) for t, c in hits]
    if k == 'dash' and M['type'] == 20 and hits and hits[-1][0] < 60:
        # Xung kích của JX2 kéo dài theo quãng đường (BurstTime là thời gian tối đa); lõi lướt tức thì ở nhịp đầu rồi ra đòn
        B = max(hits[-1][0] + 4, 12)
        why.append('xung kích JX2 dài tới %.1f giây thành lao tới trong %d%% đầu đòn rồi ra đòn [quy đổi]' % ((M['burst'] or 0) / FPS, RUSH_AT * 100))
    elif k == 'dash' and M['type'] == 20 and not hits:
        B = min(B, 18)
    span = (hits[-1][0] - hits[0][0]) if len(hits) > 1 else 0
    zone = M.get('zone')
    channel = len(hits) >= 4 and (span > CHANNEL or B > 120)
    if k in ('strike', 'nova', 'bolt', 'blast', 'dash', 'trap'):
        c0 = M['base_c'] or 0
        G['range'] = rng
        if k == 'strike':
            G['radius'] = 0.5 if M['single'] else round(max(1.0, min(rng, (M['rad'] or 1) + 0.4) - 0.4), 2)
            if M['single']: G['single'] = True   # đòn một mục tiêu: lõi đánh thẳng mục tiêu trong tầm (SkillDef.Single), không quét cung
        elif k == 'bolt': G['radius'] = round(max(0.4, min(1.5, M['rad'] or 0.5)), 2)
        elif k == 'nova':
            r = M['rad'] or 2
            if M.get('ring') and M.get('fly'): r = max(r, min(4.5, M['fly'])); why.append('vòng đạn tỏa quanh thân: bán kính theo quãng bay [Đ]')
            G['radius'] = round(max(1.5, min(4.5, r)), 2)
        else:
            r = M.get('zrad') or M['rad'] or 1.2
            if M.get('ring') and M.get('fly'): r = max(r, min(3.5, M['fly'])); why.append('vòng đạn tỏa ra từ điểm nổ: bán kính theo quãng bay [Đ]')
            G['radius'] = round(max(0.8, min(4.5, r)), 2)
        if k == 'dash': G['radius'] = round(max(1.0, min(3.0, M['rad'] or 1.2)), 2)
        if k == 'trap':
            G['kind'] = k = 'blast'; G['trap'] = True; G['range'] = min(rng, 5) if rng > 1.6 else 5
            why.append('bẫy JX2 (đặt dưới chân, chạm thì kích, tối đa vài cái, tốn Cơ quan): thành vùng đặt dưới chân mục tiêu, hồi chiêu ít nhất %g giây [quy đổi]' % TRAP_CD)
            if not zone: zone = {'ticks': 8, 'every': 1.0}
        # Vùng theo nhịp: đạn đứng yên sống nhiều nhịp, hoặc dòng nhịp dài (cầm khúc, vũ đạo, chiêu sát khí kéo dài)
        if channel and not (zone and len(hits) <= 3):
            waves = sorted(set(round(t) for t, _ in hits))
            ticks = max(2, min(30, len(waves)))
            every = max(0.25, span / FPS / max(1, ticks - 1)) if span else 1.0
            per = sum(c for _, c in hits) / ticks
            zone = {'ticks': ticks, 'every': round(every, 2), 'per': per}
            why.append('dòng %d nhịp kéo dài %.1f giây: thành vùng %d nhịp, mỗi %.2f giây [quy đổi]' % (len(hits), span / FPS, ticks, zone['every']))
            # đạn bay ra từ người, đòn cận chiến, xung kích kéo dài: vùng quanh thân đi theo người; đạn đứng yên đặt ở mục tiêu: vùng tại chỗ
            if k in ('bolt', 'strike', 'dash') or (k == 'blast' and (M['type'] in (10, 20) or (M.get('sk') and M['tt'] == 1))):
                G['kind'] = k = 'nova'; G['radius'] = round(max(G['radius'], 3.0), 2)
            if k == 'nova': G['follow'] = True
        if zone:
            per = zone.get('per') or max([c for _, c in hits] or [c0])
            ticks = zone['ticks']
            if per <= 0: per = 0
            tick = min(TICK_MAX, per) if per > 0 else 0
            G['ticks'] = ticks; G['every'] = round(zone['every'], 2); G['coef'] = round(tick, 3)
            if k == 'nova' and not G.get('follow') and zone.get('from') is None: G['follow'] = True
            first = hits[0][0] if hits else (B * 0.5)
            cf = max(first + 4, min(B, first + 12)) if B else first + 8
            # vùng đặt tại chỗ (không bám người): động tác dài đúng thời gian ra chiêu JX2
            if M.get('action') and not G.get('follow') and not channel: cf = M['action']
            G['cast'] = round(max(CAST_MIN, min(CAST_MAX if not G.get('follow') else 1.5, cf / FPS)), 3); G['impact'] = round(max(0.05, min(0.95, first / (G['cast'] * FPS))), 3)
            if per > TICK_MAX: why.append('hệ số mỗi nhịp vùng kẹp ở %.2f (trần %.1f mỗi nhịp) [quy đổi]' % (tick, TICK_MAX))
        else:
            # Động tác dài đúng thời gian ra chiêu JX2; xung kích giữ cách cũ (lao tới rồi ra đòn, lõi SkillDef.Rush)
            cf = M['action'] if M.get('action') and not (k == 'dash' and M['type'] == 20) else max(B, (hits[-1][0] + 3) if hits else B)
            cast = max(CAST_MIN, min(CAST_MAX, cf / FPS))
            G['cast'] = round(cast, 3)
            bs, sk = beats_of(hits, cast * FPS)
            # Cộng đủ từng nhát như JX2 (chủ dự án chốt 21/12/2026): mỗi nhịp mang đúng hệ số nhát đó của JX2, tổng một lần tung là
            # tổng các nhát (bỏ nguyên tắc cũ "tổng một lần tung = thức 1" và phép nhân giữ sát thương mỗi giây theo thời gian ra đòn)
            k0 = (hits[0][1] or 1.0) if hits else c0
            G['coef_total'] = k0 * sk if bs else c0
            if len(bs) > 1:
                G['beats'] = bs; G['impact'] = bs[0][0]; G['coef'] = k0
            elif bs:
                G['impact'] = bs[0][0]; G['coef'] = hits[0][1] or c0
            else: G['coef'] = c0
            if cf / FPS > CAST_MAX: why.append('thời gian ra đòn %.1f giây kẹp còn %.1f [quy đổi]' % (cf / FPS, CAST_MAX))
        if k == 'bolt':
            v = M.get('vol')
            # Quạt đạn sinh cùng lúc: mỗi mục tiêu ăn một viên. Đòn nhiều nhịp thì mỗi nhịp một viên (lõi dùng chung Count cho mọi nhịp)
            if v and not G.get('beats'): G['count'] = v['count']; G['spread'] = 1.2 if v['form'] == 2 else 2 * math.pi * (1 - 1.0 / v['count'])
            if M['pierce']: G['pierce'] = True
            if M.get('fly'): G['fly'] = round(max(1.0, min(2.0, M['fly'] / rng)), 2) if rng else None
            # tốc bay theo bảng đạn: điểm mỗi khung × 18 khung ÷ 60 điểm một ô
            if M.get('speed'): G['speed'] = round(M['speed'] * FPS / UNIT, 2)
        if G.get('trap'):
            # Bẫy nằm chờ rồi kích một lần (lõi SkillDef.Trap): bỏ vùng theo nhịp, đặt quanh người, số bẫy tối đa theo số đạn
            G.pop('ticks', None); G.pop('every', None); G['range'] = TRAP_NEAR; G['count'] = M.get('trap_n') or 1
            why.append('bẫy nằm chờ %g giây quanh người, chạm thì kích một lần rồi tan, tối đa %d bẫy [C]' % (180, G['count']))
        if k == 'dash' and M['type'] == 20:
            # Xung kích (lõi SkillDef.Rush): lao ngay từ đầu đòn, không vận chiêu (chủ dự án 22/12/2026); các nhát gộp thành một đòn khi tới nơi
            G['rush'] = True; G['impact'] = RUSH_AT
            if G.get('beats'): G['coef'] = G.get('coef_total') or G['coef']; G.pop('beats')
            if M.get('shot'): G['shot'] = SHOT_LEN
        if M.get('push'): G['push'] = M['push']
        if M.get('pull'): G['pull'] = True
    elif k in ('debuff', 'debuff_nova'):
        G['kind'] = 'blast' if k == 'debuff' else 'nova'
        G['range'] = rng if k == 'debuff' else 2
        G['radius'] = round(max(0.8, min(4.5, M.get('zrad') or M['rad'] or 2.2)), 2) if k == 'debuff' else round(max(2, min(4.5, M['rad'] or 3)), 2)
        G['coef'] = 0
        if zone: G['ticks'] = zone['ticks']; G['every'] = round(zone['every'], 2)
        if channel or (B > 120 and k == 'debuff_nova'):
            G['ticks'] = max(2, min(30, int(B // 18))); G['every'] = 1.0; G['follow'] = True
            why.append('cầm khúc/vũ đạo kéo dài %.0f giây: vùng quanh thân mỗi giây [quy đổi]' % (B / FPS))
        # cầm khúc, vũ đạo kéo dài giữ động tác ngắn (vùng bám người lo phần kéo dài); còn lại đúng thời gian ra chiêu JX2
        G['cast'] = round(max(CAST_MIN, min(1.5, B / FPS)), 3) if G.get('follow') else round(max(CAST_MIN, min(CAST_MAX, (M.get('action') or B) / FPS)), 3)
        if M.get('pull'): G['pull'] = True
    elif k == 'heal':
        G['range'] = 0; G['radius'] = 3; G['cast'] = round(max(CAST_MIN, min(CAST_MAX, (M.get('action') or B) / FPS)), 3); G['coef'] = 0
    elif k == 'summon':
        G['range'] = 0; G['radius'] = 0; G['cast'] = round(max(CAST_MIN, min(CAST_MAX, (M.get('action') or B) / FPS)), 3); G['coef'] = 0.6; G['count'] = 1
    elif k == 'dash':
        G['range'] = rng; G['radius'] = 0.5; G['cast'] = 0.3; G['coef'] = 0
    elif k == 'buff':
        # trạng thái kéo dài (JX2 Type 17: động tác bằng cả thời gian trạng thái) giữ động tác ngắn như cũ
        a = M.get('action') or B
        G['range'] = 0; G['radius'] = 0; G['cast'] = round(max(CAST_MIN, min(CAST_MAX, a / FPS)), 3) if a / FPS <= CAST_MAX else round(min(1.8, B / FPS), 3); G['coef'] = 0
    # Hiệu ứng xấu
    if M['bad'] and G['kind'] in ('strike', 'nova', 'bolt', 'blast', 'dash'):
        d = M['bad_dur']
        if d is None or d <= 0: d = 2
        G['debuff'] = dict(M['bad']); G['debuff_dur'] = max(0.5, min(60, d))
        if M['chance'] is not None and M['chance'] < 1: G['debuff']['Chance'] = round(M['chance'], 2)
        if M.get('bad2'): G['debuff2'] = dict(M['bad2'])
        if M.get('debuff_k'): G['debuff_k'] = dict(M['debuff_k'])
    if G['kind'] == 'buff' or (M['good'] and G['kind'] == 'heal'):
        d = M.get('good_dur') or 30
        G['buff'] = dict(M['good']); G['buff_dur'] = max(2 if G['kind'] == 'heal' else 8, min(300, d))
        if M.get('toggle'): G['toggle'] = True; G['drain'] = M.get('mp') or 1
    return G, why
