# Bảng chỉnh tay chiêu JX2 của Võ Đang (route 14 Đạo Gia kiếm, route 15 Tục Gia bút) và Nga My (route 8 Phật Gia kiếm, route 9 Tục Gia cầm),
# rà soát 22/12/2026 theo mô tả client JX2 (EffectDesc) và chuỗi chiêu con. gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung.
# Khóa là id chiêu JX2; giá trị ghi đè trường của to_game ở cấp cao nhất, 'lo' là phần ghi đè riêng cấp 1, 'cs' là trường C# ghi thẳng,
# 'passive' là ({khóa: cấp 1}, {khóa: cấp cao nhất}) của chiêu bị động, None là bỏ trường. Số ghi "ước lượng" là số dữ liệu JX2 không có.
#
# Quy ước hệ số cấp 1 của đòn nhiều nhát: lõi không đổi số nhịp (Beats) theo cấp, nên chiêu JX2 cấp 1 bắn 1 viên, cấp cao nhất 3 viên
# vẫn có đủ nhịp của cấp cao nhất; hệ số cấp 1 chia đều sao cho tổng một lần tung bằng tổng của JX2 ở cấp 1. Các mục đó ghi cả 'coef'
# cấp cao nhất (đúng số mô hình đọc ra) để gen_skills.py không kẹp sàn 1,2 cả lần tung lên hệ số cấp 1.
#
# Đợt đối chiếu 24/12/2026 (chủ dự án duyệt đề xuất ở trang "Đối chiếu chiêu JX2"): số theo cấp lấy từ script server JX2 (timeline
# route-*.json), khác bản client thì theo server. Mục nào trước đây ghim hệ số theo thang cũ đã bỏ để bộ sinh đọc thẳng số server;
# 'lvtab' ghi số từng cấp ở chỗ JX2 không đi thẳng. Tầng chiêu (Ups) lõi chỉ nhân K vào nhịp cuối (JX2 thay thức cuối): chiêu mà tầng
# JX2 thay cả chiêu (Ngọc Nữ Kiếm Pháp, Thượng Thanh Vô Cực Công) đặt K nhịp cuối sao cho tổng một lần tung bằng JX2.

# Cầm khúc Nga My Tục Gia (Type 10): khúc đàn quanh thân trong thời gian ghi ở mô tả (14–15 giây), mỗi giây trừ nội lực
# (cost_mana_per_second), mỗi lúc một khúc. Lõi: SkillDef.Dance (vùng bám người, Drain nội lực mỗi giây, tung khúc khác thì khúc cũ dừng),
# không niệm. Drain không đổi theo cấp nên lấy trung bình cấp 1 và cấp cao nhất (ước lượng)
# Sit (chủ dự án 23/12/2026: "thi triển chiêu sẽ ngồi gẩy đàn, gây damage, hiệu ứng, liên tục trong thời gian tung chiêu dài"): tung khúc
# thì ngồi xuống Skills.SIT_IN giây rồi ngồi tấu đủ Ticks × Every giây, người đứng yên; bước đi, ra lệnh khác, choáng, hết nội lực thì
# khúc dừng (JX2 state_move_del_magic). Lõi ở Core/Sim/Game.Song.cs
# Phạm vi: mọi khúc đàn quanh thân 4 ô ở mọi cấp (chủ dự án 24/12/2026: "tất cả các chiêu đàn đều có phạm vi 4 ô mặc định"; trước đó
# bộ sinh ước 2,5 đến 3,3 ô theo EffectRadius)
SONG_R = 4
def song(ticks, every, drain, why):
    cs = {'Dance': True, 'Sit': True}
    if drain: cs['Drain'] = drain
    return {'kind': 'nova', 'ticks': ticks, 'every': every, 'follow': True, 'cast': 0.5, 'impact': None, 'cs': cs, 'radius': SONG_R,
            'lo': {'ticks': ticks, 'every': every}, 'why': why}


# Miễn dịch trạng thái xấu theo cấp của JX2 (state_immune 20% tới 100%, chiêu sát khí 20 cấp: Vạn Tướng Thần Công, Vô Thượng Thái Cực
# Kiếm, Thiên Âm Trấn Hồn Khúc): lõi chưa có miễn dịch chung nên quy về kháng bốn loại khống chế (Buff.CcStun, CcRoot, CcKnock, CcSlow)
IMMUNE20 = [0.2, 0.23, 0.26, 0.3, 0.33, 0.36, 0.4, 0.43, 0.46, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95, 1.0]
CC4 = ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')
def cc4(v): return {k: v for k in CC4}
def cc4_lv(head, arr): return {'%s.%s' % (head, k): list(arr) for k in CC4}


# Khung ra đòn của Thần Môn Thập Tam Kiếm (BurstTime 112 khung): thức 1 mười nhát ở khung 72..90, thức 2 hai hàng kiếm ở khung 80 và 88
# (gấp 2 thức 1), thức 3 ở khung 104 (gấp 4,67 thức 1); nhịp trùng khung gộp hệ số
_TM = [(72, 1), (74, 1), (76, 1), (78, 1), (80, 3), (82, 1), (84, 1), (86, 1), (88, 3), (90, 1), (104, 4.67)]

# Phần tiềm năng mỗi nhịp của Thượng Thanh Vô Cực Công (script server): thức 1 có 2, 2, 2, 3, 3, 4, 4 nhát, mỗi nhát 0,66 → 1,32 ×
# (Linh hoạt, Thân pháp), thức 2 0,99 → 1,98 (gấp 1,5). Lõi cộng phần tiềm năng như nhau ở mọi nhịp (Beat.K chỉ nhân phần lực đánh)
# và có 5 nhịp theo cấp cao nhất, nên mỗi nhịp mang (số nhát thức 1 × thức 1 + thức 2) / 5 để tổng một lần tung bằng JX2
_TT_K = [round((n * a + b) / 5, 3) for n, a, b in zip([2, 2, 2, 3, 3, 4, 4], [0.66, 0.77, 0.88, 0.99, 1.10, 1.21, 1.32],
                                                      [0.99, 1.15, 1.32, 1.48, 1.65, 1.81, 1.98])]

OVR = {
    # ---------------- Route 14: Võ Đang Đạo Gia (kiếm) ----------------
    # Võ Đang Kiếm Kinh (script server): nội lực tối đa +2% tới 12% (mpP theo bảng của bộ sinh) và +250 tới 2500 điểm (mp); tốc độ thi
    # triển 0,05% mỗi điểm Thân pháp, trần 10% tới 20% (lõi chưa có tâm pháp tốc độ theo thuộc tính: giữ 5% tới 15% cố định, quy đổi);
    # hồi nội lực khi ngồi thiền 40 tới 140 mỗi 10 giây (quy về mpRegen); né hoàn hảo 14 (dodgeP 0,2 như quy ước các tâm pháp nền khác).
    # Không có dòng tăng lực đánh (atkP cũ là cách đọc nhầm state_magicwound_per_add, tốc hồi nội thương). Điều chỉnh phòng ngự hệ phái:
    # phần ngoại công −20% lõi đã tính ở Jx2Combat.DEF_ADJ; hộ giáp nội công 80 điểm (state_magic_armor_add, cách tính JX2 chưa rõ) chỉ
    # vào nội phòng (mdefP 1,6%), trước là defP tăng cả ngoại phòng, ngược chiều JX2
    125: {'passive': ({'mpP': 0.02, 'mp': 250, 'mpRegen': 0.3, 'dodgeP': 0.2, 'marmor': 80},
                      {'mpP': 0.12, 'mp': 2500, 'mpRegen': 1.5, 'dodgeP': 0.2, 'marmor': 80}),
          'why': 'bỏ lực đánh (JX2 không có); thêm nội lực tối đa 250 → 2500 điểm; hộ giáp nội công chỉ vào nội phòng; tốc độ thi triển theo Thân pháp quy về 5% → 15% (lõi chưa có tâm pháp tốc độ theo thuộc tính)'},
    126: {'coef': 2.25, 'pierce': None, 'lo': {'coef': 0.325}, 'cs': {'NoHaste': True},
          'why': 'kiếm khí đánh "kẻ địch đơn độc theo đường thẳng", xuyên thấu chỉ có ở chiêu phụ: bỏ xuyên; cấp 1 chỉ 1 nhát 0,975 nên hệ số mỗi nhịp 0,325'},
    127: {'coef': 2.681, 'pierce': None, 'lo': {'coef': 0.425},
          'why': 'đánh kẻ địch đơn độc, "Tấn công xuyên thấu" là chiêu phụ Quang Diệu Thần Châu: bỏ xuyên; cấp 1 chỉ 1 nhát 1,275 nên hệ số mỗi nhịp 0,425'},
    128: {'coef': 0.956, 'lo': {'coef': 0.163},
          'why': 'cấp 1 chỉ 1 nhát (X 25%, Z 30 = 0,49) mà đang mang hệ số cấp cao nhất: chia cho 3 nhịp'},
    129: {'coef': 1.05, 'pierce': None, 'lo': {'coef': 0.194},
          'why': 'đánh kẻ địch đơn độc, xuyên thấu là chiêu phụ Phong Quyển Tàn Vân: bỏ xuyên; cấp 1 chỉ 1 nhát 0,58 chia 3 nhịp'},
    130: {'coef': 2.269, 'lo': {'coef': 0.39},
          'why': 'cấp 1 chỉ 1 nhát (X 66%, Z 48 = 1,17) mà đang mang hệ số cấp cao nhất: chia cho 3 nhịp'},
    # Bôn Lôi Kiếm Quyết (script server): cấp 1–4 không có sát thương, từ cấp 5 gây 70% + 70 tới 100% + 100; đẩy lùi bắt buộc đi răng
    # cưa 12, 18, 27, 36 rồi lại 12, 18, 27, 36 (z × 16 / 60 ô, kẹp 5 ô); nội lực 20, 30, 40, 50, 70, 80, 90, 100
    131: {'lo': {'coef': 0, 'push': 3.2},
          'lvtab': {'Coef': [0, 0, 0, 0, 0.7, 0.8, 0.9, 1], 'Flat': [0, 0, 0, 0, 70, 80, 90, 100],
                    'Push': [3.2, 4.8, 5, 5, 3.2, 4.8, 5, 5], 'Mp': [20, 30, 40, 50, 70, 80, 90, 100]},
          'why': 'cấp 1–4 không có sát thương, cấp 5 nhảy lên 70% + 70 tới 100% + 100 ở cấp 8; đẩy lùi 12, 18, 27, 36 lặp hai vòng (3,2 tới 5 ô); nội lực theo bảng server (trước nội suy thẳng)'},
    133: {'beats': None, 'radius': 2,
          'why': 'kiếm quét "theo hàng ngang 5–7 ô", mỗi kẻ địch trúng một nhát: bỏ 3 nhịp chồng lên một mục tiêu, nổ một lần bán kính 2 ô (ước lượng theo hàng 7 viên)'},
    136: {'pierce': True,
          'why': 'mô tả "tấn công tất cả kẻ địch trên đường thẳng": đạn xuyên thấu'},
    # Huyền Võ Kiếm Trận (script server): mỗi kiếm khí 200% + 100 tới 360% + 500 lực đánh, mỗi giây một lần (missle_damage_interval 18),
    # trận giữ 20 giây; bản client ghi 3000 tới 5000 điểm cố định. Bỏ hệ số ghim theo thang cũ, mỗi nhịp mang đúng số một kiếm khí
    137: {'kind': 'blast', 'beats': None, 'ticks': 20, 'every': 1, 'radius': 3, 'impact': 0.84,
          'why': 'kiếm trận 20 giây, mỗi giây kiếm khí đâm kẻ địch trong trận 200% + 100 tới 360% + 500 (số server, mỗi nhịp một kiếm khí); bán kính là ước lượng'},
    139: {'pierce': True,
          'why': 'mô tả "tấn công tất cả kẻ địch trên 2 đường thẳng": hai luồng xuyên thấu'},
    140: {'pierce': True,
          'why': 'mô tả "tấn công tất cả kẻ địch trên 3 đường thẳng": ba luồng xuyên thấu'},
    # Thần Môn Thập Tam Kiếm: hệ số chỉnh tay giữ đúng số server (thức 1 45% → 75%, thức 2 60% → 150%, thức 3 110% → 350%). Tầng chỉ thay
    # thức 3 (nhịp cuối): Yến Tử Sao Thủy 270% → 700% (K 2) giảm công 50% trong 15 giây, Tiếu Ngữ Giải Di 450% → 1050% (K 3) giảm công 75%
    # trong 15 giây (bộ sinh kẹp giảm công 60% nên ghi tay)
    141: {'coef': 1.125, 'beats': [(round(f / 112.0, 3), k) for f, k in _TM], 'impact': round(72 / 112.0, 3), 'pierce': True, 'lo': {'coef': 0.546},
          'ups': [{'name': 'Yến Tử Sao Thủy', 'k': 2, 'debuff': {'AtkP': -0.5}, 'dur': 15},
                  {'name': 'Tiếu Ngữ Giải Di', 'k': 3, 'debuff': {'AtkP': -0.75}, 'dur': 15}],
          'why': '13 chiêu kiếm: thức 1 mười nhát, thức 2 hai nhát (gấp 2), thức 3 một nhát (gấp 4,67), "tấn công nhóm lớn kẻ địch" nên xuyên; tầng chỉ thay thức 3 (K 2 và 3 ở nhịp cuối), tầng 2 giảm công 75% trong 15 giây'},
    142: {'beats': None, 'cs': {'Rays': 4, 'RayLen': 7},
          'why': 'địa kiếm nổ ở điểm nhắm rồi tỏa 4 luồng kiếm khí hình chữ thập (chiêu con 346, 4 viên hình thế 3): nổ rồi tỏa 4 luồng (Rays), mỗi kẻ địch trúng một lần'},
    # Bát Quái Kiếm Khí (script server): thức 1 nổ ở khung 72 trên 108 (400% → 700%), thức 2 tỏa 8 luồng ở khung 99 (chiêu 283, 220% → 400%).
    # Bỏ hệ số ghim theo bản client (546% → 1053%); luồng tỏa trong lõi vẫn mang hệ số vụ nổ và phát cùng lúc với vụ nổ
    144: {'ticks': None, 'every': None, 'cs': {'Rays': 8, 'RayLen': 7, 'RayK': 0.55, 'RayAt': 0.917}, 'impact': 0.667,
          'lvtab': {'RayK': [0.55, 0.556, 0.56, 0.564, 0.567, 0.569, 0.571]},
          'why': 'thức 1 nổ ở vị trí chỉ định (400% → 700% theo script server), mốc nổ khung 72 trên 108; thức 2 tỏa 8 luồng (chiêu con 283, 220% → 400%) ở khung 99 (RayAt 0,917), hệ số luồng bằng 55% → 57% vụ nổ đúng từng cấp (RayK), tầng chiêu không nhân luồng'},
    # Vô Ngã Tâm Pháp (script server): nội lực gánh 25, 35, 45, 55, 65, 75, 45, 55, 67% sát thương nhận, mỗi điểm nội lực chặn
    # state_mana_replace_damage_per / 10 = 4,5 (cấp 1–6), 6,5, 7,7, 9 sát thương; duy trì 300 giây
    132: {'buff': {'MpGuard': 0.67, 'MpGuardK': 9.0}, 'lo': {'buff': {'MpGuard': 0.25, 'MpGuardK': 4.5}},
          'lvtab': {'Buff.MpGuard': [0.25, 0.35, 0.45, 0.55, 0.65, 0.75, 0.45, 0.55, 0.67],
                    'Buff.MpGuardK': [4.5, 4.5, 4.5, 4.5, 4.5, 4.5, 6.5, 7.7, 9.0],
                    'Ups.0.Buff.MpGuard': [0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.5, 0.6, 0.72], 'Ups.0.Buff.MpGuardK': [6, 6, 6, 6, 6, 6, 8, 9.5, 11]},
          'ups': [{'buff': {'MpGuard': 0.72, 'MpGuardK': 11.0}}],
          'why': 'nội lực gánh 25% → 75% rồi tụt về 45% ở cấp 7 (67% ở cấp 9), mỗi điểm nội lực chặn 4,5 tới cấp 6 rồi 6,5, 7,7, 9 (số server từng cấp); '
                 'tầng Thiên Địa Vô Ngã (chiêu con 256) gánh thêm 5%, mỗi điểm nội lực chặn thêm 1,5 → 2'},
    145: {'radius': 2.5, 'beats': [(0.826, 1), (0.98, 1)], 'impact': 0.826,
          # Chiêu phụ khi lên tầng: Thất Tinh Lạc Trường Không công +25%, choáng 2 giây; Bắc Đẩu Chuyển Thái Hư công +50%, choáng 3 giây
          'ups': [{'name': 'Thất Tinh Lạc Trường Không', 'k': 1.25, 'debuff': {'Stun': True}, 'dur': 2},
                  {'name': 'Bắc Đẩu Chuyển Thái Hư', 'k': 1.5, 'debuff': {'Stun': True}, 'dur': 3}],
          'why': '7 kiếm khí rơi như thất tinh trong một vùng, "sát thương diện rộng": vùng nổ bán kính 2,5 ô, một mục tiêu dính khoảng 2 trong 7 kiếm (ước lượng); trước đó cả 7 kiếm cùng rơi vào một mục tiêu, tổng hệ số 60'},
    # Ngự Kiếm Quyết (script server): tới nơi tăng 100% phòng ngự trong skill_display_persist_time 0, 0, 0, 2, 2 giây (cấp 1–3 không có)
    # vòng 4 lô 15: phần tăng phòng ngự là tầng (chiêu con 263, nối 337: tỉ lệ phòng ngoại, nội công +100%, tốc chạy +50%, 3 giây; xác suất
    # 8% → 15%), không phải thế đứng theo cấp (skill_display_persist_time 0, 0, 0, 2, 2 chỉ là thời gian hiện hình)
    138: {'coef': 0, 'ups': [{'name': 'Ngự Kiếm Quyết tầng 2', 'k': 1, 'buff': {'PdefR': 1, 'MdefR': 1, 'Speed': 0.5, '_dur': 3}}],
          'why': 'dịch chuyển tới chỗ chỉ định, không gây sát thương; lên tầng (8% → 15%) thì tới nơi tỉ lệ phòng +100% và tốc chạy +50% trong 3 giây'},
    # Vô Thượng Thái Cực Kiếm (script server): mỗi kiếm 10% → 100% lực đánh, với NPC cộng 1000, 1100 … 2000 (cấp 10) … 3000; phóng kiếm
    # trong missle_generate_data 54 … 108 khung (đi răng cưa theo cấp tu luyện) thành 12 … 24 nhịp mỗi 0,25 giây; lúc phát chiêu bản thân
    # miễn dịch trạng thái xấu 20% → 100% trong 7 … 10 giây (chiêu con 544), quy về kháng bốn loại khống chế
    146: {'ticks': 24, 'every': 0.25, 'stance': cc4(1.0), 'stance_dur': 10,
          'lo': {'ticks': 12, 'every': 0.25, 'stance': cc4(0.2), 'stance_dur': 7},
          'lvtab': dict({'Coef': [0.1, 0.14, 0.19, 0.24, 0.28, 0.33, 0.38, 0.43, 0.47, 0.52, 0.57, 0.62, 0.66, 0.71, 0.76, 0.81, 0.85, 0.9, 0.95, 1.0],
                         'FlatNpc': [1000, 1100, 1200, 1300, 1400, 1500, 1600, 1700, 1800, 2000, 2066, 2133, 2200, 2266, 2333, 2400, 2500, 2600, 2800, 3000],
                         'Ticks': [12, 12, 16, 16, 20, 12, 12, 16, 16, 20, 12, 16, 16, 20, 16, 16, 20, 20, 20, 24],
                         'Buff.Dur': [7, 7, 8, 8, 9, 7, 7, 8, 8, 9, 8, 8, 8, 9, 8, 8, 9, 9, 9, 10]}, **cc4_lv('Buff', IMMUNE20)),
          'why': 'phi kiếm phóng ra trong 3 tới 6 giây theo cấp (missle_generate_data, 12 tới 24 nhịp mỗi 0,25 giây); với NPC cộng 1000 → 3000 theo bảng server; lúc phát chiêu kháng khống chế 20% → 100% trong 7 → 10 giây (miễn dịch trạng thái xấu của JX2)'},

    # ---------------- Route 15: Võ Đang Tục Gia (bút) ----------------
    # vòng 4 lô 18: script server không có tốc đánh (bỏ 10% → 20% ước lượng); kháng định thân, đánh lui 2% → 10% cộng 0,03% mỗi điểm Thân
    # pháp, trần 30% và 300% (state_fetter_immune, state_knockback_immune c 3, m)
    149: {'buff_k': {'ccroot.phanxa': 0.0003, 'ccroot.cap': 0.3, 'ccknock.phanxa': 0.0003, 'ccknock.cap': 1},
          'why': 'đòn thường đổi thành Thái Ất bút pháp (chiêu 289) 180 giây; kháng định thân, đánh lui 2% → 10% cộng 0,03% mỗi điểm Thân pháp (trần 30%, 300%)'},
    151: {'kind': 'dash', 'range': 7, 'radius': 0.5, 'coef': 0, 'lo': {'range': 5.33}, 'lvtab': {'Range': [5.333, 6.4, 7, 7]},
          'why': 'khinh công nhảy tới sau lưng kẻ địch (tầm 320 → 512, kẹp 7 ô), không gây sát thương: thành lướt tới mục tiêu; "2–3 giây sau tự quay về chỗ cũ" lõi chưa có'},
    152: {'coef': 1.44, 'lo': {'coef': 0.58},
          'why': 'cấp 1 thức 1 chỉ 2 nhát (cấp 7: 5 nhát), tổng cấp 1 JX2 khoảng 4,5: hệ số mỗi nhịp cấp 1 0,58'},
    # Thiếu Âm Quyết: ra đòn 7 khung (trúng ở khung 6) rồi thu chiêu 54 khung (AnkyloseTime, 3 giây không làm được gì): thời gian ra chiêu
    # 61 khung = 3,389 giây, mốc trúng 6 / 61, như cách làm với Tàn Ảnh Quyết. Bỏ qua phòng ngự giữ bằng tăng sức Pen (lõi kẹp 80%) đúng
    # bằng thời gian ra chiêu, nên chỉ đòn này hưởng. Định thân 2 giây ở cấp 1–5, 3 giây ở cấp 6–7 (skill_effect_persist_time server)
    154: {'single': True, 'radius': 0.5, 'cast': 3.389, 'impact': 0.098, 'cs': {'Pen': 1},
          'lvtab': {'Debuff.Dur': [2, 2, 2, 2, 2, 3, 3]},
          'why': 'toàn lực đánh một đối phương, định thân 2 giây (cấp 6–7: 3 giây); ra đòn 0,39 giây rồi thu chiêu 3 giây tính vào thời gian ra chiêu (3,389 giây); đòn bỏ qua toàn bộ phòng ngự (SkillDef.Pen 1); tầng 2 cộng phần Thân pháp, Linh hoạt (bộ sinh đọc SkillUp.AttrK từ chiêu 297)'},
    155: {'buff': {'AtkP': 0.1, 'Burst': 0.15, 'Dmg': 100}, 'lo': {'buff': {'AtkP': 0.04, 'Burst': 0.1, 'Dmg': 10}},
          'why': 'trận pháp tăng tấn công 4% → 10%, tốc độ xuất chiêu 10% → 15%, sát thương 10 → 100 điểm; trước đó cấp 1 mang +10% công của cấp 7'},
    # Tàn Ảnh Quyết: đòn Tàn Ảnh Thích (chiêu 330, script server) 300% → 500% lực đánh + 3 → 5 × Linh hoạt + 2,5 → 4,5 × Thân pháp; bộ
    # sinh không đọc phần tiềm năng của chiêu con nên ghi bảng theo cấp
    156: {'kind': 'dash', 'range': 5, 'radius': 1.0, 'coef': 7.5, 'cast': 2.4, 'impact': 0.15, 'lo': {'coef': 4.5},
          # hai bước (SkillDef.Stealth): bấm lần đầu tàng hình 60, 90, 120 giây theo cấp (skill_burst_time 1080 → 2160 khung), vô địch 10 giây
          # đầu, quái mất dấu; bấm lần nữa thì hiện ra cạnh mục tiêu đánh Tàn Ảnh Thích, tàng hình và vô địch mất
          'cs': {'Stealth': 60, 'StealthInv': 10},
          'lvtab': {'AttrK.cambien': [3.0, 3.4, 3.8, 4.2, 4.6, 5.0], 'AttrK.phanxa': [2.5, 2.9, 3.3, 3.7, 4.1, 4.5], 'Stealth': [60, 60, 90, 90, 120, 120]},
          'why': 'tàng hình rồi xuất hiện cạnh mục tiêu đánh Tàn Ảnh Thích (300% → 500% + 3 → 5 × Linh hoạt + 2,5 → 4,5 × Thân pháp), "2 giây để thu chiêu": thành lướt tới mục tiêu rồi đánh, ra đòn 0,4 giây cộng thu chiêu 2 giây; tàng hình, vô địch 10 giây lõi chưa có'},
    # Thượng Thanh Vô Cực Công (script server): thức 1 có 2, 2, 2, 3, 3, 4, 4 nhát 126% → 192%, thức 2 (chiêu 298) 143% → 220%; bộ sinh tự
    # quy hệ số mỗi nhịp theo số nhát từng cấp. Tầng (chiêu 299, 300) thay cả chiêu: thức 1 231%, 275% và thức 2 (chiêu 30150, 30151)
    # 253%, 297% kèm tê liệt 5 giây, 10 giây ở cấp 7. Lõi chỉ nhân K vào nhịp cuối (thức 2), nên K = (tổng tầng − 4 nhát thức 1 gốc) /
    # thức 2 gốc để tổng một lần tung bằng JX2 (1,852 và 2,849); tê liệt quy về choáng như các chiêu Tục Gia khác. Phần tiềm năng theo
    # số nhát từng cấp ở _TT_K
    # Vòng 4 lô 7 (chủ dự án chọn làm 24/12/2026): nhịp cuối (thức 2) mang 1,5 lần phần tiềm năng (Beat.KA), phần tiềm năng mỗi nhịp là
    # a × (số nhát thức 1 + 1,5) / 5,5 để tổng một lần tung đúng JX2; tầng thay cả chiêu từ nhịp đầu (SkillUp.All, K = tổng tầng / tổng gốc ở
    # cấp 7: 1177 / 988 = 1,191 và 1397 / 988 = 1,414), cộng phần tiềm năng của tầng (165, 198 / 247, 297), tê liệt chỉ ở thức 2 (DebuffLast)
    158: {'single': None, 'radius': 1.2, 'cs': {'DebuffLast': True},
          'beats': [(0.311, 1), (0.356, 1), (0.4, 1), (0.444, 1), (0.8, 1.15, 1.5)],
          'lvtab': {'AttrK.phanxa': [0.42, 0.49, 0.56, 0.81, 0.9, 1.21, 1.32], 'AttrK.cambien': [0.42, 0.49, 0.56, 0.81, 0.9, 1.21, 1.32]},
          'ups': [{'name': 'Đông Chí Dương Sinh', 'k': 1.191, 'all': True, 'attr_k': {'phanxa': 0.24, 'cambien': 0.24}, 'debuff': {'Stun': True}, 'dur': 5},
                  {'name': 'Chính Khí Bát Phương', 'k': 1.414, 'all': True, 'attr_k': {'phanxa': 1.016, 'cambien': 1.016}, 'debuff': {'Stun': True}, 'dur': 10}],
          'why': 'mô tả "sát thương diện rộng" (vùng sát thương 9 = 1,2 ô): đánh vùng trước mặt thay vì một mục tiêu; hệ số theo số nhát từng cấp của server; tầng thay cả chiêu nên K nhịp cuối giữ tổng như JX2, thức 2 tê liệt 5 và 10 giây'},

    # ---------------- Route 8: Nga My Phật Gia (kiếm) ----------------
    # Ngọc Nữ Kiếm Pháp (script server): cấp 1–5 một viên 70% + 60 tới 130% + 120, cấp 6–7 hai viên 110% + 100 và 130% + 120. Lõi có 2 nhịp
    # theo cấp cao nhất nên cấp 1–5 chia đôi một viên cho 2 nhịp. Cấp 6–7 skill_burst_speed_percent 67, server đo 29 khung (1,61 giây).
    # Tầng Phiêu Tuyết Xuyên Vân (chiêu 220, 160% so với 130%, gấp 1,231) thay cả hai nhịp: K nhịp cuối 2 × 1,231 − 1 = 1,462
    78: {'lvtab': {'Coef': [0.35, 0.425, 0.5, 0.575, 0.65, 1.1, 1.3], 'Flat': [30, 37.5, 45, 52.5, 60, 100, 120],
                   'Cast': [0.944, 0.944, 0.944, 0.944, 0.944, 1.611, 1.611]},
         'ups': [{'name': 'Phiêu Tuyết Xuyên Vân', 'k': 1.462}],
         'why': 'cấp 1–5 chỉ 1 viên (chia đôi cho 2 nhịp), cấp 6–7 hai viên, số theo script server (70% + 60 tới 130% + 120); cấp 6–7 ra chiêu 1,61 giây theo số đo; tầng thay cả chiêu nên K nhịp cuối 1,462'},
    # Độ Nguyên Quyết (script server): hồi nội lực mỗi giây state_neili_per_per8f / 50 = 0,8, 1,0, 1,2, 1,5, 2,0, 2,5% trong 10 giây.
    # Phòng ngự giảm 100% (state_physical/magic_parmor_poi_dec 100) và mất hiệu lực khi đi hay đánh (state_move_del_magic: Buff.MoveDel,
    # AtkDel). Phần hồi theo Nội công (d 10 → 20) chưa có: tăng sức theo tiềm năng của lõi chưa nhận hồi nội lực
    # poi_dec là tỉ lệ phòng đúng loại (Buff.PdefR, MdefR −100%, lõi hạ tới 0 như Tu La Công; co-che-lech-29-12.md mục 5, trước DefP −1 xóa điểm phòng)
    79: {'cs': {'AllyR': 7.5}, 'buff': {'MpRegenP': 0.025, 'PdefR': -1, 'MdefR': -1, 'MoveDel': True, 'AtkDel': True},
         'lo': {'buff': {'MpRegenP': 0.008, 'PdefR': -1, 'MdefR': -1, 'MoveDel': True, 'AtkDel': True}},
         'lvtab': {'Buff.MpRegenP': [0.008, 0.01, 0.012, 0.015, 0.02, 0.025],
                   # phần theo Nội công đúng mô tả server từng cấp (0,002% → 0,004% mỗi điểm; chủ dự án báo 31/12/2026 buff khác mô tả)
                   'BuffK.mpregen.noinang': [0.00002, 0.000024, 0.000028, 0.000032, 0.000036, 0.00004]},
         'why': 'hồi nội lực mỗi giây 0,8%, 1,0%, 1,2%, 1,5%, 2,0%, 2,5% theo cấp (state_neili_per_per8f / 50) trong 10 giây; trước đó nội suy thẳng'},
    # Bất Diệt Tâm Pháp (script server, state_life_max_percent_add): giới hạn sinh lực +14, 19, 24, 29, 39% theo cấp, cộng 0,05% mỗi điểm Gân
    # cốt (b 5), trần 90% (m 90), trong 300 giây (Buff.HpMaxP; chủ dự án báo 31/12/2026 buff chỉ ghi giảm sát thương, không tăng máu)
    85: {'buff': {'HpMaxP': 0.39}, 'lo': {'buff': {'HpMaxP': 0.14}}, 'cs': {'AllyR': 7.5},
         'lvtab': {'Buff.HpMaxP': [0.14, 0.19, 0.24, 0.29, 0.39]}, 'buff_k': {'hpmaxp.thechat': 0.0005, 'hpmaxp.cap': 0.9},
         'why': 'tăng giới hạn sinh lực 14%, 19%, 24%, 29%, 39% theo cấp, cộng 0,05% mỗi điểm Gân cốt, trần 90%, trong 300 giây (Buff.HpMaxP); trước 31/12/2026 lõi chưa có tăng máu tạm thời nên quy về giảm sát thương 12% → 28%'},
    # Lưu Thủy Quyết: tốc chạy cộng 0,05% mỗi điểm Gân cốt, trần 80% như mô tả server (chủ dự án báo 31/12/2026 buff khác mô tả: 29% so với 44%)
    83: {'buff_k': {'speed.thechat': 0.0005, 'speed.cap': 0.8},
         'why': 'tốc chạy cộng 0,05% mỗi điểm Gân cốt, trần 80% (Buff.Speed); trước đó bộ sinh chưa đọc phần theo tiềm năng của tốc chạy'},
    # Phật Quang Chiến Khí, Phật Âm Chiến Ý: lực đánh cộng 0,01% mỗi điểm Nội công ở cấp 1 tới 4, 0,02% từ cấp 5 như mô tả server (trước nội suy thẳng)
    86: {'lvtab': {'BuffK.atkp.noinang': [0.0001, 0.0001, 0.0001, 0.0001, 0.0002, 0.0002]},
         'why': 'phần lực đánh theo Nội công đúng từng cấp: 0,01% cấp 1 tới 4, 0,02% cấp 5, 6 (trước nội suy thẳng 0,01% → 0,02%)'},
    87: {'lvtab': {'BuffK.atkp.noinang': [0.0001, 0.0001, 0.0001, 0.0001, 0.0002, 0.0002]},
         'why': 'phần lực đánh theo Nội công đúng từng cấp: 0,01% cấp 1 tới 4, 0,02% cấp 5, 6 (trước nội suy thẳng 0,01% → 0,02%)'},
    # Vạn Tướng Thần Công (sát khí, script server): 30 giây triệt tiêu 500 → 5000 điểm sát thương ngoại công và chừng ấy nội công (đủ 5000
    # từ cấp 10; Buff.PShield, MShield); phòng ngự nội ngoại 0% tới cấp 10 rồi 5, 5, 5, 10, 10, 10, 15, 15, 20, 20% (quy về giảm sát thương
    # như cũ); tốc chạy 0% tới cấp 15 rồi 10, 10, 20, 20, 30%; miễn dịch trạng thái xấu 20% → 100% (Buff.Immune). Chiêu con 522 lan tỏa: cứ
    # 4 giây (cấp 6–10: 3 giây, cấp 19–20: 5 giây) bản thân và đồng đội gần vô địch 1 → 3 giây, giảm 25% → 75% nội lực tiêu hao; chiêu con
    # 523: cứ 3 giây đánh kẻ địch quanh thân 3 ô (ước lượng), với NPC 1200 → 5000, đánh người 5% → 25% sinh lực. Ghi đè 'buff' của bảng chung
    89: {'buff': {'PShield': 5000, 'MShield': 5000, 'Immune': 1.0, 'Dr': 0.2, 'Speed': 0.3, 'InvEvery': 5, 'InvDur': 3, 'InvMana': 0.75,
                  'Aura': 'jx523', 'AuraEvery': 3, 'AuraR': 3},
         'lo': {'buff': {'PShield': 500, 'MShield': 500, 'Immune': 0.2, 'Dr': 0, 'Speed': 0, 'InvEvery': 4, 'InvDur': 1, 'InvMana': 0.25,
                         'Aura': 'jx523', 'AuraEvery': 3, 'AuraR': 3}},
         'lvtab': {'Buff.PShield': [500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 4500, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000], 'Buff.MShield': [500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 4500, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000], 'Buff.Immune': IMMUNE20,
                   'Buff.Dr': [0] * 10 + [0.05, 0.05, 0.05, 0.1, 0.1, 0.1, 0.15, 0.15, 0.2, 0.2],
                   'Buff.Speed': [0] * 15 + [0.1, 0.1, 0.2, 0.2, 0.3],
                   'Buff.InvEvery': [4] * 5 + [3] * 5 + [4] * 8 + [5, 5], 'Buff.InvDur': [1] * 10 + [2] * 8 + [3, 3],
                   'Buff.InvMana': [0.25, 0.28, 0.31, 0.35, 0.38, 0.41, 0.45, 0.48, 0.51, 0.55, 0.57, 0.59, 0.61, 0.63, 0.65, 0.67, 0.69, 0.71, 0.73, 0.75]},
         'why': 'triệt tiêu 500 → 5000 điểm sát thương ngoại công và nội công (đủ từ cấp 10); phòng ngự 0% tới cấp 10 rồi 5% → 20% (quy về giảm sát thương), tốc chạy 0% tới cấp 15 rồi 10% → 30%, miễn dịch trạng thái xấu 20% → 100%; cứ 3 → 5 giây bản thân và đồng đội gần vô địch 1 → 3 giây, giảm nội lực tiêu hao 25% → 75%; cứ 3 giây đánh kẻ địch quanh thân'},
    # chiêu con 523 của Vạn Tướng Thần Công (dựng ẩn): không có phần lực đánh
    523: {'coef': 0, 'raw': True, 'lo': {'coef': 0}, 'radius': 3,
          'lvtab': {'HpPct': [0.05, 0.05, 0.06, 0.06, 0.07, 0.07, 0.08, 0.08, 0.09, 0.1, 0.11, 0.13, 0.14, 0.16, 0.17, 0.19, 0.2, 0.22, 0.23, 0.25]},
          'why': 'vùng quanh thân của Vạn Tướng Thần Công: với NPC 1200 → 5000, đánh người 5% → 25% sinh lực'},

    # ---------------- Route 9: Nga My Tục Gia (cầm) ----------------
    # Tùy ý Khúc: mỗi nhịp nửa giây mang nửa loạt cầm âm (3 mũi, 4 từ cấp 5): hệ số mỗi nhịp bộ sinh đã nhân số mũi; phần Thân pháp (2 mỗi
    # mũi) cũng nhân theo (3 rồi 4 mỗi nhịp) cho khớp
    91: dict(song(30, 0.5, 2, 'cầm khúc 15 giây quanh thân, mỗi giây 3 → 4 mũi cầm âm (mỗi nhịp nửa loạt, cả hệ số lẫn phần Thân pháp), mỗi mũi trúng một kẻ địch '
                              '(mỗi nhịp tối đa 2 kẻ gần nhất, nửa loạt 1,5 → 2 mũi làm tròn lên), trừ 1 → 2 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
             lvtab={'AttrK.phanxa': [3, 3, 3, 3, 4, 4, 4], 'MaxHit': [2] * 7}),
    93: dict(song(14, 1, 3, 'cầm khúc 14 giây quanh thân, mỗi giây một đợt, trừ 2 → 3 nội lực mỗi giây, mỗi lúc một khúc, không niệm; kẻ địch trong khúc mỗi lần tự '
                            'ra đòn mất 7% → 11,8% sinh lực tối đa cộng phần theo Thân pháp, trần 15%, không kết liễu, thủ lĩnh bỏ qua (Buff.CastHurt), từ cấp 4 ra đòn nhanh hơn 50%'),
             lvtab={'Debuff.AtkSlow': [0, 0, 0, -0.5, -0.5, -0.5, -0.5, -0.5]}),
    # Ba khúc khống chế (script server): cấp 4 tụt về mức thấp hơn cấp 3 (bộ sinh kẹp không dưới cấp 1 nên ghi tay)
    95: dict(song(15, 1, 6, 'cầm khúc 15 giây giảm công kẻ địch quanh thân 15, 25, 35, 10, 19, 28% theo cấp, trừ 4 → 8 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
             lvtab={'Debuff.AtkP': [-0.15, -0.25, -0.35, -0.1, -0.19, -0.28]}),
    97: dict(song(15, 1, 8, 'cầm khúc 15 giây giảm phòng thủ kẻ địch quanh thân 10, 17, 25, 8, 14, 24% theo cấp, trừ 5 → 10 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
             lvtab={'Debuff.PdefP': [-0.1, -0.17, -0.25, -0.08, -0.14, -0.24], 'Debuff.MdefP': [-0.1, -0.17, -0.25, -0.08, -0.14, -0.24]}),
    99: {'pierce': True,
         'why': 'đập vỡ đàn "gây sát thương cho tất cả kẻ địch trên đường thẳng": đạn xuyên thấu'},
    100: dict(song(15, 1, 9, 'cầm khúc 15 giây làm chậm kẻ địch quanh thân 15, 25, 35, 10, 19, 29% theo cấp, trừ 6 → 12 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
              lvtab={'Debuff.Slow': [0.15, 0.25, 0.35, 0.1, 0.19, 0.29]}),
    101: dict(song(15, 1, 8, 'cầm khúc 15 giây, mỗi giây một đợt sát thương, có xác suất choáng 2 giây (trước 1 giây), trừ 7 → 8 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
              debuff_dur=2, lo={'ticks': 15, 'every': 1, 'debuff_dur': 2}),
    # Thiên Âm Trấn Hồn Khúc (script server): mỗi giây một đợt vùng (chiêu 526, 527) 20% → 100% lực đánh, với NPC cộng 1200 → 3000 (đủ từ
    # cấp 10), đánh người 5% → 10% sinh lực, phong chiêu 6% → 30% trong 1 → 3 giây (Buff.Silence); dòng nhịp thứ hai là luồng cầm khí thẳng
    # (chiêu con 525 dựng ẩn, 114% → 200%, NPC 3000 → 5000, đánh người 5% → 15%) chỉ từ cấp 11, cứ 2 giây một luồng (SkillDef.Stream). 8 giây
    # đầu miễn dịch trạng thái xấu 20% → 100% (chiêu con 524, bước đi thì mất)
    # luồng cầm khí thẳng (chiêu con 525 của Thiên Âm Trấn Hồn Khúc, dựng ẩn): chỉ số của riêng 525, không gộp chuỗi 526, 527 của vùng
    525: {'ticks': None, 'every': None, 'debuff': None, 'raw': True, 'coef': 2.0, 'lo': {'coef': 0.2},
          'lvtab': {'Coef': [0.2, 0.29, 0.38, 0.48, 0.57, 0.67, 0.76, 0.86, 0.95, 1.05, 1.14, 1.24, 1.33, 1.43, 1.52, 1.62, 1.71, 1.81, 1.9, 2.0],
                    'FlatNpc': [0] * 10 + [3000, 3200, 3400, 3600, 3800, 4000, 4200, 4400, 4700, 5000],
                    'HpPct': [0] * 10 + [0.05, 0.06, 0.07, 0.08, 0.09, 0.1, 0.11, 0.12, 0.13, 0.15]},
          'why': 'luồng cầm khí thẳng: 20% → 200% lực đánh, từ cấp 11 với NPC 3000 → 5000, đánh người 5% → 15% sinh lực'},
    102: {'cast': 0.5, 'impact': None, 'cs': {'Dance': True, 'Sit': True, 'Stream': 'jx525', 'StreamEvery': 2, 'StreamFrom': 11}, 'radius': SONG_R,
          'ticks': 15, 'every': 1, 'lo': {'ticks': 15, 'every': 1},
          'lvtab': {'Coef': [0.2, 0.24, 0.28, 0.32, 0.36, 0.41, 0.45, 0.49, 0.53, 0.57, 0.62, 0.66, 0.7, 0.74, 0.78, 0.83, 0.87, 0.91, 0.95, 1.0],
                    'FlatNpc': [1200, 1400, 1600, 1800, 2000, 2200, 2400, 2600, 2800] + [3000] * 11,
                    'HpPct': [0.05] * 4 + [0.06] * 4 + [0.07] * 4 + [0.08] * 4 + [0.09] * 3 + [0.1],
                    'Debuff.Chance': [0.06, 0.07, 0.08, 0.09, 0.1, 0.11, 0.12, 0.13, 0.14, 0.15, 0.16, 0.17, 0.18, 0.19, 0.2, 0.22, 0.24, 0.26, 0.28, 0.3],
                    'Debuff.Dur': [1] * 9 + [2] * 9 + [3, 3]},
          'why': 'Trấn Hồn Khúc 15 giây là cầm khúc ngồi tấu (mỗi lúc một khúc); cấp 1–10 chỉ 15 đợt vùng mỗi giây, luồng cầm khí thẳng chỉ có từ cấp 11 (số server); 8 giây đầu kháng khống chế 20% → 100% (miễn dịch trạng thái xấu của JX2)'},
    # Đoạn Thủy Tâm Pháp: thu nội khí, ngắt ngay cầm khúc đang tấu. Luật tấu khúc JX2 ở lõi (Game.Song.cs): tấu thì bị giữ tới hết khúc,
    # Đoạn Thủy là lệnh duy nhất dừng khúc sớm
    94: {'kind': 'buff', 'buff': None, 'cs': {'Dance': True},
         'why': 'ngắt ngay cầm khúc đang tấu, lệnh duy nhất dừng khúc sớm (tấu thì bị giữ tới hết khúc), không có tăng sức kèm theo'},
}
