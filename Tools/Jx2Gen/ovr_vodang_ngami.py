# Bảng chỉnh tay chiêu JX2 của Võ Đang (route 14 Đạo Gia kiếm, route 15 Tục Gia bút) và Nga My (route 8 Phật Gia kiếm, route 9 Tục Gia cầm),
# rà soát 22/12/2026 theo mô tả client JX2 (EffectDesc) và chuỗi chiêu con. gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung.
# Khóa là id chiêu JX2; giá trị ghi đè trường của to_game ở cấp cao nhất, 'lo' là phần ghi đè riêng cấp 1, 'cs' là trường C# ghi thẳng,
# 'passive' là ({khóa: cấp 1}, {khóa: cấp cao nhất}) của chiêu bị động, None là bỏ trường. Số ghi "ước lượng" là số dữ liệu JX2 không có.
#
# Quy ước hệ số cấp 1 của đòn nhiều nhát: lõi không đổi số nhịp (Beats) theo cấp, nên chiêu JX2 cấp 1 bắn 1 viên, cấp cao nhất 3 viên
# vẫn có đủ nhịp của cấp cao nhất; hệ số cấp 1 chia đều sao cho tổng một lần tung bằng tổng của JX2 ở cấp 1. Các mục đó ghi cả 'coef'
# cấp cao nhất (đúng số mô hình đọc ra) để gen_skills.py không kẹp sàn 1,2 cả lần tung lên hệ số cấp 1.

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


# Khung ra đòn của Thần Môn Thập Tam Kiếm (BurstTime 112 khung): thức 1 mười nhát ở khung 72..90, thức 2 hai hàng kiếm ở khung 80 và 88
# (gấp 2 thức 1), thức 3 ở khung 104 (gấp 4,67 thức 1); nhịp trùng khung gộp hệ số
_TM = [(72, 1), (74, 1), (76, 1), (78, 1), (80, 3), (82, 1), (84, 1), (86, 1), (88, 3), (90, 1), (104, 4.67)]

OVR = {
    # ---------------- Route 14: Võ Đang Đạo Gia (kiếm) ----------------
    125: {'passive': ({'atkP': 0.025, 'mpP': 0.02, 'haste': 0.05, 'mpRegen': 0.3, 'dodgeP': 0.2, 'defP': 0.016},
                      {'atkP': 0.25, 'mpP': 0.12, 'haste': 0.15, 'mpRegen': 1.5, 'dodgeP': 0.2, 'defP': 0.016}),
          'why': 'state_burst_enhance_rate là "tốc độ thi triển tăng 5% (tối đa 10–20%, theo Thân pháp)", không phải chí mạng: đổi crit thành haste 0,05 → 0,15 (cấp cao nhất ước lượng)'},
    126: {'coef': 2.25, 'pierce': None, 'lo': {'coef': 0.325},
          'why': 'kiếm khí đánh "kẻ địch đơn độc theo đường thẳng", xuyên thấu chỉ có ở chiêu phụ: bỏ xuyên; cấp 1 chỉ 1 nhát 0,975 nên hệ số mỗi nhịp 0,325'},
    127: {'coef': 2.681, 'pierce': None, 'lo': {'coef': 0.425},
          'why': 'đánh kẻ địch đơn độc, "Tấn công xuyên thấu" là chiêu phụ Quang Diệu Thần Châu: bỏ xuyên; cấp 1 chỉ 1 nhát 1,275 nên hệ số mỗi nhịp 0,425'},
    128: {'coef': 0.956, 'lo': {'coef': 0.163},
          'why': 'cấp 1 chỉ 1 nhát (X 25%, Z 30 = 0,49) mà đang mang hệ số cấp cao nhất: chia cho 3 nhịp'},
    129: {'coef': 1.05, 'pierce': None, 'lo': {'coef': 0.194},
          'why': 'đánh kẻ địch đơn độc, xuyên thấu là chiêu phụ Phong Quyển Tàn Vân: bỏ xuyên; cấp 1 chỉ 1 nhát 0,58 chia 3 nhịp'},
    130: {'coef': 2.269, 'lo': {'coef': 0.39},
          'why': 'cấp 1 chỉ 1 nhát (X 66%, Z 48 = 1,17) mà đang mang hệ số cấp cao nhất: chia cho 3 nhịp'},
    131: {'coef': 1.875, 'lo': {'coef': 0, 'push': 3.2},
          'why': 'cấp 1 JX2 không có sát thương (X, Z = 0, tăng dần tới 100%/100 ở cấp 8) và đánh lui "kích" z=12 = 3,2 ô; trước đó cấp 1 chép số cấp 8'},
    133: {'beats': None, 'radius': 2,
          'why': 'kiếm quét "theo hàng ngang 5–7 ô", mỗi kẻ địch trúng một nhát: bỏ 3 nhịp chồng lên một mục tiêu, nổ một lần bán kính 2 ô (ước lượng theo hàng 7 viên)'},
    136: {'pierce': True,
          'why': 'mô tả "tấn công tất cả kẻ địch trên đường thẳng": đạn xuyên thấu'},
    137: {'kind': 'blast', 'beats': None, 'ticks': 20, 'every': 1, 'radius': 3, 'coef': 3.0, 'impact': 0.84, 'lo': {'coef': 1.8},
          'why': 'kiếm trận 17 kiếm khí phủ một vùng, duy trì 20 giây, đâm kẻ địch bên trong (3000 → 5000 điểm mỗi kiếm khí): thành vùng 20 nhịp mỗi giây; trước đó 12 nhịp tức thì cộng ra hệ số khoảng 320. Hệ số mỗi nhịp, bán kính là ước lượng'},
    139: {'pierce': True,
          'why': 'mô tả "tấn công tất cả kẻ địch trên 2 đường thẳng": hai luồng xuyên thấu'},
    140: {'pierce': True,
          'why': 'mô tả "tấn công tất cả kẻ địch trên 3 đường thẳng": ba luồng xuyên thấu'},
    141: {'coef': 1.125, 'beats': [(round(f / 112.0, 3), k) for f, k in _TM], 'impact': round(72 / 112.0, 3), 'pierce': True, 'lo': {'coef': 0.546},
          'why': '13 chiêu kiếm: thức 1 mười nhát, thức 2 hai nhát (gấp 2), thức 3 một nhát (gấp 4,67), "tấn công nhóm lớn kẻ địch" nên xuyên; trước đó nhịp gộp sai thành tổng 26,7 lần hệ số thay vì 18,7. Cấp 1 hệ số mỗi nhát 0,546 để tổng bằng JX2'},
    142: {'beats': None, 'cs': {'Rays': 4, 'RayLen': 7},
          'why': 'địa kiếm nổ ở điểm nhắm rồi tỏa 4 luồng kiếm khí hình chữ thập (chiêu con 346, 4 viên hình thế 3): nổ rồi tỏa 4 luồng (Rays), mỗi kẻ địch trúng một lần'},
    144: {'ticks': None, 'every': None, 'cs': {'Rays': 8, 'RayLen': 7}, 'coef': 15.795, 'impact': 0.8, 'lo': {'coef': 8.19},
          'why': 'thức 1 nổ ở vị trí chỉ định (546% → 1053%), thức 2 tỏa 8 hướng (chiêu con 283): nổ rồi tỏa 8 luồng; trước đó thành vùng 2 nhịp kẹp hệ số 6. Luồng tỏa trong lõi mang cùng hệ số vụ nổ (JX2 chỉ khoảng một nửa)'},
    # Vô Ngã Tâm Pháp: nội lực gánh 25% → 67% sát thương nhận, mỗi điểm nội lực chặn 4,5 → 7,5 sát thương (state_mana_replace_per_damage,
    # state_mana_replace_damage_per / 10); trước đây bộ sinh quy thành giảm sát thương 12,5% → 33,5%, không trừ nội lực (chủ dự án 23/12/2026)
    132: {'buff': {'MpGuard': 0.67, 'MpGuardK': 7.5}, 'lo': {'buff': {'MpGuard': 0.25, 'MpGuardK': 4.5}},
          'why': 'nội lực gánh 25% → 67% sát thương, mỗi điểm nội lực chặn 4,5 → 7,5 sát thương (trước là Dr 12,5% → 33,5%)'},
    145: {'radius': 2.5, 'beats': [(0.826, 1), (0.98, 1)], 'impact': 0.826,
          # Chiêu phụ khi lên tầng: Thất Tinh Lạc Trường Không công +25%, choáng 2 giây; Bắc Đẩu Chuyển Thái Hư công +50%, choáng 3 giây
          'ups': [{'name': 'Thất Tinh Lạc Trường Không', 'k': 1.25, 'debuff': {'Stun': True}, 'dur': 2},
                  {'name': 'Bắc Đẩu Chuyển Thái Hư', 'k': 1.5, 'debuff': {'Stun': True}, 'dur': 3}],
          'why': '7 kiếm khí rơi như thất tinh trong một vùng, "sát thương diện rộng": vùng nổ bán kính 2,5 ô, một mục tiêu dính khoảng 2 trong 7 kiếm (ước lượng); trước đó cả 7 kiếm cùng rơi vào một mục tiêu, tổng hệ số 60'},
    138: {'coef': 0, 'stance': {'DefP': 1.0}, 'stance_dur': 2, 'lo': {'stance_dur': 0.5},
          'why': 'dịch chuyển tới chỗ chỉ định, không gây sát thương; tới nơi tăng phòng ngự 100% trong 0 → 2 giây (cấp 1 JX2 là 0 giây, đặt 0,5)'},
    146: {'ticks': 24, 'every': 0.25, 'lo': {'ticks': 12, 'every': 0.25},
          'why': 'phi kiếm phóng ra trong 3 giây ở cấp 1, 6 giây ở cấp 20 (missle_generate_data 54 → 108 khung): vùng 12 → 24 nhịp mỗi 0,25 giây, trước đó 4,5 giây ở mọi cấp'},

    # ---------------- Route 15: Võ Đang Tục Gia (bút) ----------------
    149: {'buff': {'Haste': 0.2}, 'lo': {'buff': {'Haste': 0.1}},
          'why': 'đòn thường có tỷ lệ liên kích (đánh thêm một nhát 100%), không tăng công: quy về tăng tốc đánh 10% → 20% (ước lượng), bỏ +10% công gán bừa'},
    151: {'kind': 'dash', 'range': 7, 'radius': 0.5, 'coef': 0, 'lo': {'range': 5.33},
          'why': 'khinh công nhảy tới sau lưng kẻ địch (tầm 320 → 512, kẹp 7 ô), không gây sát thương: thành lướt tới mục tiêu; "2–3 giây sau tự quay về chỗ cũ" lõi chưa có'},
    152: {'coef': 1.44, 'lo': {'coef': 0.58},
          'why': 'cấp 1 thức 1 chỉ 2 nhát (cấp 7: 5 nhát), tổng cấp 1 JX2 khoảng 4,5: hệ số mỗi nhịp cấp 1 0,58'},
    154: {'single': True, 'radius': 0.5, 'debuff_dur': 3, 'stance': {'Pen': 0.8}, 'stance_dur': 3.4, 'lo': {'debuff_dur': 3},
          'why': 'toàn lực đánh một đối phương, định thân 3 giây ở mọi cấp, "sau khi sử dụng có 3 giây để thu chiêu": đòn một mục tiêu, ra đòn 0,39 giây rồi thu chiêu 3 giây'},
    155: {'buff': {'AtkP': 0.1, 'Haste': 0.15, 'Dmg': 100}, 'lo': {'buff': {'AtkP': 0.04, 'Haste': 0.1, 'Dmg': 10}},
          'why': 'trận pháp tăng tấn công 4% → 10%, tốc độ xuất chiêu 10% → 15%, sát thương 10 → 100 điểm; trước đó cấp 1 mang +10% công của cấp 7'},
    156: {'kind': 'dash', 'range': 5, 'radius': 1.0, 'coef': 7.5, 'cast': 2.4, 'impact': 0.15, 'lo': {'coef': 4.5},
          'why': 'tàng hình rồi xuất hiện cạnh mục tiêu đánh Tàn Ảnh Thích (300% → 500%), "2 giây để thu chiêu": thành lướt tới mục tiêu rồi đánh, ra đòn 0,4 giây cộng thu chiêu 2 giây; tàng hình, vô địch 10 giây lõi chưa có'},
    158: {'coef': 2.88, 'single': None, 'radius': 1.2, 'lo': {'coef': 1.15},
          'why': 'mô tả "sát thương diện rộng" (vùng sát thương 9 = 1,2 ô): đánh vùng trước mặt thay vì một mục tiêu; cấp 1 thức 1 chỉ 2 nhát (cấp 7: 4), tổng JX2 khoảng 5,9 nên hệ số mỗi nhịp cấp 1 1,15'},

    # ---------------- Route 8: Nga My Phật Gia (kiếm) ----------------
    78: {'coef': 2.64, 'lo': {'coef': 0.70},
         'why': 'cấp 1 chỉ 1 nhát (X 77%, Z 66 = 1,4), cấp 7 mới 2 nhát: hệ số mỗi nhịp cấp 1 0,70; trước đó cấp 1 chép hệ số cấp 7'},
    79: {'buff': {'MpRegenP': 0.025}, 'lo': {'buff': {'MpRegenP': 0.008}},
         'why': 'hồi nội lực mỗi giây 0,8% → 2,5% (state_neili_per_per8f / 50) trong 10 giây; trước đó 2% ở mọi cấp'},
    85: {'buff': {'Dr': 0.28}, 'lo': {'buff': {'Dr': 0.12}},
         'why': 'tăng giới hạn sinh lực 14% → 39% trong 300 giây; lõi chưa có tăng máu tạm thời nên quy về giảm sát thương tương đương máu hiệu dụng (1 − 1/1,14 → 1 − 1/1,39); trước đó 10% ở mọi cấp'},

    # ---------------- Route 9: Nga My Tục Gia (cầm) ----------------
    91: song(30, 0.5, 2, 'cầm khúc 15 giây quanh thân, mỗi giây 3 → 4 mũi cầm âm, trừ 1 → 2 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
    93: song(14, 1, 3, 'cầm khúc 14 giây quanh thân, mỗi giây một đợt, trừ 2 → 3 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
    95: song(15, 1, 6, 'cầm khúc 15 giây giảm công kẻ địch quanh thân, trừ 4 → 8 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
    97: song(15, 1, 8, 'cầm khúc 15 giây giảm phòng thủ kẻ địch quanh thân, trừ 5 → 10 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
    99: {'pierce': True,
         'why': 'đập vỡ đàn "gây sát thương cho tất cả kẻ địch trên đường thẳng": đạn xuyên thấu'},
    100: song(15, 1, 9, 'cầm khúc 15 giây làm chậm kẻ địch quanh thân, trừ 6 → 12 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
    101: dict(song(15, 1, 8, 'cầm khúc 15 giây, mỗi giây một đợt sát thương, có xác suất choáng 2 giây (trước 1 giây), trừ 7 → 8 nội lực mỗi giây, mỗi lúc một khúc, không niệm'),
              debuff_dur=2, lo={'ticks': 15, 'every': 1, 'debuff_dur': 2}),
    102: {'cast': 0.5, 'impact': None, 'cs': {'Dance': True, 'Sit': True}, 'radius': SONG_R,
          'why': 'Trấn Hồn Khúc 15 giây là cầm khúc: không niệm, ngồi (bay lơ lửng) tấu suốt khúc, tung thì khúc khác dừng (mỗi lúc một khúc)'},
    # Đoạn Thủy Tâm Pháp: thu nội khí, ngắt ngay cầm khúc đang tấu (thêm sau khi lõi cho chiêu buff Dance không có Buff chỉ ngưng điệu)
    94: {'kind': 'buff', 'buff': None, 'cs': {'Dance': True}, 'why': 'ngắt ngay cầm khúc đang tấu, không có tăng sức kèm theo'},
}
