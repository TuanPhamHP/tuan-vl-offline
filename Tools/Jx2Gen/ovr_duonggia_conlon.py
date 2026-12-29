# Chỉnh tay sau rà soát 22/12/2026: Dương Gia Thương Kỵ (route 17), Dương Gia Cung Kỵ (route 18, 741 giữ bản chủ dự án trong
# gen_skills.py), Côn Lôn Thiên Sư (route 23) và Côn Lôn Kiếm Tôn (route 32). gen_skills.py nạp dict OVR dưới đây đè lên bảng
# OVR chung; khóa là id chiêu JX2, giá trị ghi đè trường của to_game ở cấp cao nhất, 'lo' ghi đè riêng cấp 1, 'why' là lý do dẫn mô tả
# client JX2 (EffectDesc). Số nào không có trong dữ liệu JX2 thì ghi rõ là ước lượng.
# Vòng 24/12/2026 (đề xuất đối chiếu JX2 chủ dự án đã duyệt): số từng cấp lấy từ script server JX2 (timeline route-*.json,
# script_magic_by_level, script_attrs_by_level), không lấy bản client; trường nào lõi nội suy thẳng mà JX2 có mốc gãy thì ghi 'lvtab'.
# Chiêu đổi loại so với bản sinh (xung kích thành vùng quanh thân, tường đạn thành loạt tên) thì bộ sinh không tự dựng bảng theo cấp,
# nên 'lvtab' ghi đủ mọi trường lệch. Hệ số ghi thẳng thang JX2 ('raw': X% / 100). Khóa '__bo__' bỏ khóa cùng tên của bảng OVR chung
SATKHI_CC = [0.2, 0.23, 0.26, 0.3, 0.33, 0.36, 0.4, 0.43, 0.46, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95, 1.0]
# Chiêu sát khí 20 cấp của Dương Gia, Côn Lôn: phần cộng với NPC (damage_life_monster), tỉ lệ phòng ngự tự thân (parmor_poi_add)
SATKHI_NPC = [1000, 1100, 1200, 1300, 1400, 1500, 1600, 1700, 1800, 2000, 2100, 2200, 2300, 2400, 2500, 2600, 2700, 2800, 2900, 3000]
SATKHI_DEF = [0.01, 0.02, 0.03, 0.04, 0.05, 0.06, 0.07, 0.08, 0.09, 0.1, 0.11, 0.11, 0.12, 0.12, 0.13, 0.13, 0.14, 0.14, 0.15, 0.15]


def _cc(v):
    """Miễn dịch trạng thái xấu của JX2 (state_immune z%) quy về bốn loại kháng khống chế của lõi (Buff.CcStun, CcRoot, CcKnock, CcSlow)"""
    return {'Buff.' + k: list(v) for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')}


OVR = {
    # ---------------- Route 17: Dương Gia Thương Kỵ ----------------
    # Phá Phong Thương: "liên tục tấn công mục tiêu đơn lẻ", tầm thương 300 điểm (5 ô); bản sinh thành vùng nổ quanh điểm nhắm.
    # Chủ dự án 23/12/2026: tung vào điểm thì tự nhắm kẻ địch gần nhất trong tầm (Game.SingleAim). Tầm 4 ô của ngày 23/12 đổi về 5 ô
    # theo đề xuất đã duyệt 24/12. Server: thức 1 đâm 3 nhát (cấp 1–3) rồi 4 nhát, 38% → 82%; thức 2 (chiêu 746) 1 nhát (cấp 1–5) rồi
    # 2 nhát, 180% → 270%; tổng mỗi lần tung 2,94 → 8,68 lần lực đánh. Lõi giữ bộ nhịp cấp cao nhất (4 + 2 nhát, nhát thức 2 K 3,29) nên
    # hệ số mỗi nhịp từng cấp bằng tổng JX2 cấp đó chia 10,58. Thời gian ra chiêu 2 giây (cấp 1–5), 2,5 giây (cấp 6–7); nội lực 3 → 4
    722: {'kind': 'strike', 'single': True, 'radius': 0.5, 'range': 5, 'coef': 0.82, 'raw': True, 'lo': {'coef': 0.2779},
          'lvtab': {'Coef': [0.2779, 0.3176, 0.3573, 0.4471, 0.4877, 0.7656, 0.82], 'Cast': [2, 2, 2, 2, 2, 2.5, 2.5], 'Mp': [3, 3, 3, 3, 4, 4, 4]},
          'why': 'đâm một mục tiêu trong tầm 5 ô (300 điểm), không nổ vùng; tổng sát thương từng cấp đúng script server (thức 1 3 → 4 nhát, thức 2 1 → 2 nhát)'},
    # Xảo Chiến Quyết: lùi người 96 → 288 điểm (1,6 → 4,8 ô), trong 3 giây lực đánh +10% → +50% (chiêu nối 1292) và uy lực xung kích kế
    # tiếp +10% → +50% (state_charge_attack_add, lõi chưa có nên gộp vào lực đánh). Bản sinh để 8 giây; AtkP 10, 20, 30, 40, 50% đúng
    # đường thẳng nên không cần bảng theo cấp. Chủ dự án 23/12/2026: lùi 3 ô cố định (SkillDef.Hop). Né +30% không có trong JX2: phần bù
    # cho chữ "tức thì tránh đòn" chủ dự án chọn 23/12 (đề xuất duyệt cho phép giữ nếu ghi rõ là phần bù)
    # vòng 4 lô 14 (chủ dự án chốt 24/12/2026: chỉ một đòn kế tiếp): đòn xung kích kế tiếp +10% → 50% (state_charge_attack_add), lực đánh
    # +10% → 50% của chiêu nối 1292, tầng 2 (chiêu con 751, 8% → 15%) thêm 100% tỉ lệ phòng ngoại, nội công 3 giây; bỏ né 30% không có trong JX2
    726: {'buff': {'AtkP': 0.5, 'ChargeP': 0.5}, 'buff_dur': 3, 'lo': {'buff': {'AtkP': 0.1, 'ChargeP': 0.1}}, 'cs': {'Hop': 3},
          'ups': [{'buff': {'PdefR': 1, 'MdefR': 1}}],
          'why': 'lùi người 3 ô (chủ dự án chốt), lực đánh +10% → +50% trong 3 giây đúng JX2 (chiêu nối 1292), đòn đầu tiên của chiêu xung '
                 'kích kế tiếp mạnh thêm 10% → 50% rồi mất; tầng 2 miễn gần hết sát thương 3 giây (tỉ lệ phòng +100%, trần 95%)'},
    # Thiên Hành Thương, chủ dự án 23/12/2026: vòng quanh người, đòn 1 bốn nhát, đòn 2 một nhát đẩy lùi 2 ô; 23/12 lần hai phạm vi gấp 1,5
    # (1,25 → 1,875 ô bán kính). JX2: vùng 13 đơn vị (khoảng 1,73 ô), đẩy 18 đơn vị (khoảng 4,8 ô) với xác suất 40% → 100%. Sát thương đã
    # đúng script server từng cấp (thức 1 2 → 4 nhát 140% → 200%, thức 2 280% → 400%): bộ sinh tự dựng bảng theo cấp
    727: {'radius': 1.875, 'push': 2,
          'why': 'vòng quanh thân bán kính 1,875 ô, nhát cuối đẩy lùi 2 ô (chủ dự án chốt, JX2 1,73 ô và 4,8 ô); sát thương từng cấp đúng script server'},
    # Ngự Mã Thuật, chủ dự án 23/12/2026: phạm vi ảnh hưởng gấp 2,5 lần bản sinh (2,53 → 6,33 ô), lệch JX2 (19 đơn vị, khoảng 2,53 ô).
    # Hệ số 50% → 150%, giảm tốc 25% → 80% trong 4 → 6 giây, nội lực, hồi chiêu đúng script server
    730: {'radius': 6.33, 'note': 'Phạm vi quanh thân 6,33 ô, gấp 2,5 lần JX2.',
          'why': 'phạm vi quanh thân 6,33 ô, gấp 2,5 lần JX2 (chủ dự án chốt); hệ số, giảm tốc, thời gian đúng JX2'},
    # Bích Nguyệt Phi Tinh Thương, chủ dự án 23/12/2026: bão kích 3 giây, vùng bám người 3 nhịp mỗi giây, hết vùng thì ném thương Phi
    # Tinh Quyết (SkillDef.Throw) vào kẻ địch gần nhất; trong lúc bão kích không tung được chiêu khác (Hold). Server: mỗi nhịp 300% → 450%
    # lực đánh (cấp 1 → 7), giảm tốc 40% trong 2 giây; Phi Tinh Quyết (chiêu 767) 625% → 1000%, tức 2,08 → 2,22 lần một nhịp. Throw chỉ
    # có một trị số nên lấy cấp cao nhất 1000 / 450 (cấp 1 ném mạnh hơn JX2 khoảng 7%). Tốc xung kích JX2 0,9 → 2,2 lần, chủ dự án 23/12
    # lần hai chốt tốc chạy chỉ thêm 5% (cấp 1) → 25% (cấp 7)
    731: {'lvtab': {'Throw': [2.0833, 2.1138, 2.1429, 2.1653, 2.1875, 2.2047, 2.2222]}, 'kind': 'nova', 'radius': 1.47, 'ticks': 3, 'every': 1, 'cast': 0.4, 'impact': 0.5, 'coef': 4.5, 'raw': True,
          'lo': {'coef': 3.0, 'stance': {'Speed': 0.05}}, 'stance': {'Speed': 0.25}, 'stance_dur': 3.5, 'rush': None, 'shot': None,
          'cs': {'Throw': 2.222, 'Hold': True, 'Speed': 45},
          'why': 'bão kích 3 giây: mỗi giây đánh quanh thân 300% → 450%, chạy nhanh thêm 5% → 25% (chủ dự án chốt), không tung được chiêu khác; hết bão kích ném thương Phi Tinh 2,22 lần một nhịp (JX2 625% → 1000%)'},
    # Liên Hoàn Toàn Long Thương (sát khí): bảng chung đặt vùng quanh thân 20 nhịp mỗi nửa giây (giữ). Server: mỗi nhịp 20% → 100% lực
    # đánh, với NPC cộng 1000 → 3000; múa 5 giây (cấp 1–2) tăng dần tới 10 giây (cấp 11–20), nên số nhịp 10 → 20; giảm tốc 0 (cấp 1–10)
    # rồi 30% → 75% trong 3 giây. Chiêu 555 kèm theo: miễn dịch trạng thái xấu 20% → 100% (quy về bốn loại kháng khống chế), tỉ lệ phòng ngự
    # +1% → +15% trong 5 → 10 giây; khi múa chạy còn 80%. Phần 5% → 10% sinh lực tối đa khi đánh người (SkillDef.HpPct); phong tỏa khinh
    # công có xác suất riêng 0 (cấp 1–10), 5% → 30% (cấp 11–20) như script server (SkillDef.Debuff2, vòng 4)
    732: {'coef': 1.0, 'raw': True, 'debuff': {'Slow': 0.75}, 'debuff_dur': 3, 'stance': dict({'DefP': 0.15, 'Slow': 0.2}, **{k: 1.0 for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')}),
          'stance_dur': 10,
          'lo': {'coef': 0.2, 'ticks': 10, 'debuff': {'Slow': 0}, 'stance': dict({'DefP': 0.01, 'Slow': 0.2}, **{k: 0.2 for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')}),
                 'stance_dur': 5},
          'lvtab': dict({'Coef': [0.2, 0.24, 0.28, 0.32, 0.36, 0.41, 0.45, 0.49, 0.53, 0.57, 0.62, 0.66, 0.7, 0.74, 0.78, 0.83, 0.87, 0.91, 0.95, 1.0],
                         'FlatNpc': SATKHI_NPC,
                         'Ticks': [10, 10, 12, 12, 14, 14, 16, 16, 18, 18] + [20] * 10,
                         'Debuff2.Chance': [0] * 10 + [0.05, 0.05, 0.1, 0.1, 0.15, 0.15, 0.2, 0.2, 0.25, 0.3],
                         'Debuff.Slow': [0] * 10 + [0.3, 0.35, 0.4, 0.45, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75],
                         'Buff.Dur': [5, 5, 6, 6, 7, 7, 8, 8, 9, 9] + [10] * 10,
                         'Buff.DefP': SATKHI_DEF}, **_cc(SATKHI_CC)),
          'why': 'múa thương 5 → 10 giây, mỗi nửa giây quét quanh thân 20% → 100% lực đánh, với NPC cộng 1000 → 3000; giảm tốc 30% → 75% từ cấp 11; tự thân miễn dịch 20% → 100%, phòng ngự +1% → +15%, chạy còn 80%'},

    # ---------------- Route 18: Dương Gia Cung Kỵ (741 giữ bản chủ dự án) ----------------
    # Hai tâm pháp theo đúng mô tả và trị số từng cấp của JX2 (chủ dự án 24/12/2026: "sai hết cả mô tả và hiệu quả từng tầng"). Số từng cấp
    # lấy từ timeline server (jx2-skill-timeline/route-18.json, factor_z), chữ theo EffectDesc của client. Bản sinh trước kẹp tốc đánh ở
    # 30% rồi co cả cấp 1 (12,9% thay cho 15%), và gán hồi sinh lực 0,1 → 0,6%, nội lực 0,3 → 1,5 không đúng nghĩa "khi ngồi thiền mỗi 10
    # giây hồi … điểm". Dòng game chưa có cơ chế (ngồi thiền, ngoại thương, sửa phòng ngự lưu phái, dược liệu) vẫn ghi nhưng không
    # có tác dụng; tốc lên ngựa có tác dụng từ 25/12/2026 (Game.MountSpeedAdd, docs/thiet-ke/thu-cuoi.md mục 2.4)
    733: {'passive': ({'haste': 0.15, 'crit': 0.01}, {'haste': 0.35, 'crit': 0.15}),
          'passive_lv': {'haste': [0.15, 0.17, 0.19, 0.21, 0.23, 0.26, 0.28, 0.30, 0.32, 0.35],
                         'crit': [0.01, 0.02, 0.04, 0.05, 0.07, 0.08, 0.10, 0.11, 0.13, 0.15]},
          'lines': [('Yêu cầu vũ khí cung tiễn', None, True),
                    ('Khi ngồi thiền, mỗi 10 giây tăng hồi phục sinh lực {0} điểm', [20, 26, 33, 40, 46, 53, 60, 66, 73, 80], False),
                    ('Khi ngồi thiền, mỗi 10 giây tăng hồi phục nội lực {0} điểm', [5, 5, 6, 6, 7, 7, 8, 8, 9, 10], False),
                    ('Tốc độ tấn công tăng {0}%', [15, 17, 19, 21, 23, 26, 28, 30, 32, 35], True),
                    ('Tăng xác suất đánh trí mạng {0}%', [1, 2, 4, 5, 7, 8, 10, 11, 13, 15], True),
                    ('Tăng tốc độ lên ngựa {0}%', [100, 130, 160, 200, 230, 260, 300, 330, 360, 400], True),
                    ('?Tăng tốc độ hồi phục ngoại thương {0}%', [0, 0, 5, 7, 10, 12, 15, 17, 20, 25], False),
                    ('Sửa phòng ngự lưu phái', None, False),
                    ('Sửa hiệu quả dược liệu', None, False),
                    ('Thân pháp tăng ngoại công', None, False)],
          'why': 'tốc đánh 15% → 35%, chí mạng 1% → 15% đúng từng cấp JX2; mô tả theo đủ dòng EffectDesc, dòng chưa có cơ chế thì ghi rõ'},
    734: {'passive': ({'dodgeP': 0.05, 'dmg': 10}, {'dodgeP': 0.05, 'dmg': 40}),
          'passive_lv': {'dmg': [10, 13, 16, 20, 23, 26, 30, 33, 36, 40]},
          'lines': [('Tỷ lệ né tránh tăng 5% điểm', None, True),
                    ('Sát thương cung tiễn tăng {0} điểm', [10, 13, 16, 20, 23, 26, 30, 33, 36, 40], True),
                    ('(Hiệu quả liên quan đến thân pháp)', None, True)],
          'why': 'né tránh +5%, sát thương cung +10 → 40 điểm đúng từng cấp JX2 (phần theo Thân pháp ở PassiveK), mô tả theo EffectDesc'},
    # Trận Liệu Thuật: "phục hồi sinh lực 5% → 10%" (imme_life_percent_add); bản sinh hồi 1,2 → 2,2 lần công cộng 8% máu.
    # HealP chưa nội suy theo cấp nên lấy mức cấp cao nhất 10%
    736: {'cs': {'HealP': 0.1}, 'why': 'hồi 10% sinh lực tối đa như mô tả (cấp 1 của JX2 là 5%, HealP chưa nội suy theo cấp)'},
    # Liên Xạ Thuật: "liên tiếp bắn 3 → 9 tiễn"; lõi dùng chung 9 nhịp cho mọi cấp nên cấp 1 bắn 9 mũi đủ sức. Hạ hệ số cấp 1 để tổng
    # bằng 3 mũi × 84% (9 × 0,42 = 3 × 1,26)
    # Liên Xạ Thuật (chủ dự án chốt 24/12/2026): số mũi tăng 3 → 7 theo cấp (BeatN), mỗi nhịp một mũi rải đều trong lúc ra chiêu, mỗi mũi
    # 77% → 99% lực đánh (script server damage_life X, trước 9 nhịp ở mọi cấp, cấp 7 tổng hơn 10 lần lực đánh); mỗi lần tung 1 tới 3 mũi
    # chệch ngẫu nhiên trong ±15 độ (SkillDef.Wobble), các mũi khác bay thẳng
    # Liên Xạ Thuật (chủ dự án chốt 26/12/2026, theo server thay bản 24/12): MissleNum 9 hình quạt (MisslesForm 2), sinh ngẫu nhiên lần lượt
    # (MissleGenerateOrder 3) cách nhau 3 khung sau MissleWaitTime 8, cả chuỗi theo BurstSpeed 120 (chia 1,2); số mũi bắn ra theo mô tả
    # "liên tiếp bắn [skill_display_persist_time] tiễn" 3 → 9 theo cấp (BeatN), mỗi mũi vào một hướng của quạt 9 hướng chia đều trong 20 độ
    # (SkillDef.Fan, FanN; góc quạt ước lượng [Đ]: hẹp đủ để cả quạt trúng một mục tiêu trong tầm 7 ô như bản cũ đa số mũi bay thẳng; quạt
    # 36 độ làm Cung Kỵ chết 37 lần trong sim 64 giờ), mỗi mũi 77% → 99% lực đánh đúng damage_life X của server (chủ dự án chốt "đủ hệ số
    # JX2" 26/12/2026, bỏ bản chia hệ số theo số mũi)
    735: {'raw': True, 'coef': 0.99, 'lo': {'coef': 0.77}, 'cs': {'Fan': 20, 'FanN': 9},
          'beats': [(0.222, 1), (0.306, 1), (0.389, 1), (0.472, 1), (0.556, 1), (0.639, 1), (0.722, 1), (0.806, 1), (0.889, 1)],
          'lvtab': dict({'Coef': [0.77, 0.8, 0.84, 0.88, 0.91, 0.95, 0.99], 'BeatN': [3, 4, 5, 6, 7, 8, 9]}, **{'Beats.0.At': [0.476, 0.417, 0.351, 0.303, 0.267, 0.247, 0.222], 'Beats.1.At': [0.655, 0.573, 0.482, 0.417, 0.367, 0.34, 0.306], 'Beats.2.At': [0.833, 0.729, 0.614, 0.53, 0.467, 0.432, 0.389], 'Beats.3.At': [0.95, 0.885, 0.746, 0.644, 0.567, 0.525, 0.472], 'Beats.4.At': [0.95, 0.95, 0.877, 0.758, 0.667, 0.617, 0.556], 'Beats.5.At': [0.95, 0.95, 0.95, 0.871, 0.767, 0.71, 0.639], 'Beats.6.At': [0.95, 0.95, 0.95, 0.95, 0.867, 0.802, 0.722], 'Beats.7.At': [0.95, 0.95, 0.95, 0.95, 0.95, 0.895, 0.806], 'Beats.8.At': [0.95, 0.95, 0.95, 0.95, 0.95, 0.95, 0.889]}),
          # mô tả client ghi 3 → 9 tiễn: chỗ trống số tiễn theo BeatN cho bảng Võ công khớp số mũi bắn ra
          'dtok': {1: {'Z': [3, 4, 5, 6, 7, 8, 9]}},
          'why': 'bắn liên tiếp 3 → 9 mũi theo cấp như mô tả JX2, quạt 9 hướng trong 20 độ (MisslesForm 2) thứ tự ngẫu nhiên, mỗi mũi 77% → 99% lực đánh như server'},
    # Triền Vân Tiễn (server): sát thương 0 ở cấp 1–4 rồi 120%, 140%, 160%, 180% (cấp 5–8); giảm tốc theo hai vòng 20% → 35% (cấp 1–4),
    # 20% → 39% (cấp 5–8) trong 6 giây (cấp 1–4), 8 giây (cấp 5–8); giảm né 6% → 28%; nội lực 4 (cấp 1–4), 5 (cấp 5–8). Phần cộng theo
    # Nội công (trần 85%) lõi chưa có, giữ số cố định
    738: {'coef': 1.8, 'raw': True, 'lo': {'coef': 0},
          'lvtab': {'Coef': [0, 0, 0, 0, 1.2, 1.4, 1.6, 1.8], 'Debuff.Dur': [6, 6, 6, 6, 8, 8, 8, 8],
                    'Debuff.Slow': [0.2, 0.25, 0.3, 0.35, 0.2, 0.26, 0.32, 0.39],
                    'Debuff.Dodge': [-0.06, -0.1, -0.13, -0.16, -0.19, -0.22, -0.25, -0.28]},
          'why': 'cấp 1–4 không gây sát thương (chỉ giảm tốc, giảm né 6 giây), cấp 5–8 gây 120% → 180% và kéo dài 8 giây, giảm tốc theo hai vòng như JX2'},
    # Kỳ Môn Thuẫn: giữ bản chủ dự án chốt 22/12/2026 ở bảng chung (thế đứng 10 giây, mỗi giây một loạt 10 mũi, hệ số giữ nguyên, tốc
    # chạy 20%), lệch JX2: JX2 bắn 5 loạt cách nhau 2 giây (chiêu 960 → 964), mỗi mũi 60% → 100%, tung chiêu khác thì hủy thế đứng (lõi
    # chưa có). Nội lực đúng server 8, 8, 9, 9, 10
    739: {'lvtab': {'Mp': [8, 8, 9, 9, 10]}, 'cs': {'Volley': 2, 'Speed': 45},
          'note': 'Khiên chặn mọi đòn bay trong 10 giây; bảng JX2 ghi thêm hai tham số khiên (60 → 80, 40 → 200) chưa rõ nghĩa.',
          'why': 'không niệm; thế đứng 10 giây đi được với tốc 20%, tăng phòng thủ, khiên chặn đòn bay, 5 loạt 10 mũi tỏa 150 độ cách nhau 2 giây như JX2 (chiêu 960 → 964, đạn 429 tốc 150; chủ dự án chốt 26/12/2026 theo server, thay bản mỗi giây một loạt 22/12); tung chiêu khác thì thế đứng tan như JX2 (đòn thường không tính); nội lực đúng từng cấp'},
    # Chánh Khí Tiễn: bắn một mũi tên (đạn tốc 150) mang độc 10 giây; bản sinh thành vùng nổ tại điểm nhắm. Server: mỗi giây mất 88% →
    # 220% lực đánh với quái (22% → 66% với người chơi); độc đúng số JX2 từ lô 5 (Dps 0,22 → 0,66, quái nhận thêm DpsNpcK); vòng 4 lô 15 bỏ
    # bảng Debuff.Dps 1,32 → 1,5 còn sót của bản quy đổi cũ (đè lên số JX2, độc gấp khoảng 6 lần).
    # Nội lực theo bậc 4 (cấp 1–3), 7 (cấp 4–6), 10 (cấp 7–9). Tầng 2 (chiêu 772) cộng thẳng 3300 sát thương chưa có (SkillUp chưa có Flat)
    740: {'kind': 'bolt', 'radius': 0.5, 'impact': 0.632, 'debuff_dur': 10,
          'lvtab': {'Mp': [4, 4, 4, 7, 7, 7, 10, 10, 10]},
          'why': 'một mũi tên mang độc 10 giây (không phải vùng nổ); độc theo phần với quái 88% → 220% lực đánh mỗi giây quy đổi kẹp trần 1,5; nội lực theo bậc 4, 7, 10'},
    # Huyễn Thần Quyết (server): tăng sức 10 phút, mỗi cấp một hiệu ứng riêng (cấp 1 ngũ hành ngẫu nhiên, cấp 2 sát thương âm 75%, cấp 3
    # chuyển 50% lực đánh sang nội công, cấp 4 lực đánh +15% và tiêu hao nội lực +20%, cấp 5 đòn đánh 20% làm chậm 30% trong 2 giây, cấp 6
    # tẩm độc 160 điểm trong 10 giây); mọi cấp 50% kháng đánh ngã (state_knockdown_immune, quy về kháng đánh lui). Lõi chỉ làm được cấp 4
    # và kháng; các hiệu ứng kèm đòn (theo cấp, chỉ khi còn tăng sức) chưa có cơ chế. Tiêu hao nội lực +20% ghi ManaCost −0,2 (lõi kẹp
    # phần giảm tiêu hao ở 0 nên chỉ trừ bớt phần giảm từ nơi khác)
    # Huyễn Thần quyết (script server): mỗi cấp một hiệu quả riêng, không cộng dồn. Cấp 5 đánh trúng 20% làm chậm đòn 30% trong 2 giây
    # (state_slow_attack 30 × 65536 + 20), cấp 6 mọi đòn tẩm độc 10 giây 160 điểm (quy Z × 3 / 800 lần công) cộng 0,2 × Nội công, 0,3 × Thân
    # pháp mỗi giây (state_quench_posion); tầng 2 đánh trúng 5% đánh lui (chiêu 770, 1 ô ước lượng), tầng 3 5% định thân (chiêu 771, 2 giây ước
    # lượng). Kích hoạt gắn theo tăng sức (Buff.Procs), chỉ kích khi tăng sức còn
    742: {'kind': 'buff', 'buff_dur': 600,
          'buff': {'AtkP': 0, 'ManaCost': 0, 'CcKnock': 0.5, 'RandElem': 0, 'AtkTrans': 0, 'YinP': 0,
                   'Procs': [{'Kind': 'atkslow', 'Id': 'jx742:cham', 'V': 0.3, 'Chance': 0.2, 'Dur': 2},
                             {'Kind': 'poison', 'Id': 'jx742:doc', 'V': 0.6, 'K': {'noinang': 0.2, 'phanxa': 0.3}, 'Chance': 1, 'Dur': 10}]},
          'ups': [{'buff': {'Procs': [{'Kind': 'push', 'Id': 'jx742:lui', 'V': 1, 'Chance': 0.05, 'Dur': 0}]}},
                  {'buff': {'Procs': [{'Kind': 'root', 'Id': 'jx742:dinh', 'V': 2, 'Chance': 0.05, 'Dur': 2}]}}],
          'lvtab': {'Buff.AtkP': [0, 0, 0, 0.15, 0, 0], 'Buff.ManaCost': [0, 0, 0, -0.2, 0, 0],
                    'Buff.RandElem': [1, 0, 0, 0, 0, 0], 'Buff.AtkTrans': [0, 0, 0.5, 0, 0, 0], 'Buff.YinP': [0, 0.75, 0, 0, 0, 0],
                    'Buff.Procs.0.Chance': [0, 0, 0, 0, 0.2, 0], 'Buff.Procs.1.Chance': [0, 0, 0, 0, 0, 1]},
          'why': 'duy trì 10 phút, mọi cấp kháng đánh ngã 50%; cấp 4 lực đánh +15%, tiêu hao nội lực +20%; cấp 5 đánh trúng 20% làm chậm đòn 30% '
                 'trong 2 giây; cấp 6 tẩm độc 10 giây; tầng 2, 3 đánh trúng 5% đánh lui, định thân; cấp 1 mỗi đòn ngũ hành ngẫu nhiên (Buff.RandElem), '
                 'cấp 2 75% lực đánh mang hiệu quả thuộc tính âm (Buff.YinP, tương khắc theo hệ âm của bảng JX2), cấp 3 chuyển 50% sát thương ngoại công sang tính như nội công (Buff.AtkTrans)'},
    # Lưu Quang Tuyệt Ảnh Tiễn (server): tổng cộng 18 → 36 tiễn (cấp 1 → 7, thêm 3 mỗi cấp), mỗi tiễn 77% → 110% lực đánh, thi triển 4
    # giây, đạn sinh từ giây thứ nhất. Bỏ bản chủ dự án 22/12 (12 hàng × 5 mũi = 60 mũi mọi cấp) theo đề xuất đã duyệt 24/12: ba hàng ở
    # giây 1, 2, 3, mỗi hàng 6 → 12 mũi tỏa hẹp 0,5 rad, nên tổng số mũi đúng JX2 từng cấp. Đứng gần dưới khoảng 5 ô thì dính đủ mọi mũi
    # (18 → 36 nhát), xa hơn dính ít dần. Tầng 2, 3 (chiêu 765, 766) cộng thẳng 165, 330 mỗi mũi chưa có (SkillUp chưa có Flat)
    # Chủ dự án chốt 26/12/2026 theo server: mỗi hàng là tường mũi (MisslesForm 0) xếp ngang vuông góc hướng bắn, cách nhau 0,2 ô (ước lượng
    # [Đ]), bay song song thay vì tỏa quạt; đạn bay từ trên không (Height 240, ZSpeed −24, phần hình ở Jx2FxView); tốc 150 theo bảng đạn
    # 29/12/2026 (chủ dự án báo kèm video JX2 gốc: "9 hàng tiễn nối đuôi nhau, mỗi hàng 4 tiễn"; đọc mã máy chủ SO2GameSvrD): ba hàng trên sai
    # nhịp. MissleGenerateOrder 6 là "mỗi viên một khung riêng": viên thứ i ra ở khung ngẫu nhiên chưa dùng trong 0 … MissleGenerateData − 1
    # (36 khung, hàm 0x6a7766 nhánh 6), cộng MissleWaitTime 18. Cấp 7 có 36 viên nên mỗi khung một viên suốt 2 giây (khung 18 → 53 của động
    # tác 72 khung); cấp 1 có 18 viên rải trong 36 khung. Quy ra 9 nhịp mỗi 4 khung (0,222 giây), mỗi nhịp 2 → 4 mũi (Count không nguyên
    # 18 / 9 … 36 / 9, Game.FireBolts chia đủ số mũi server), nhịp đầu ở khung 18. Tường MisslesForm 0 (skill_param1 6 điểm giữa hai viên): mỗi
    # nhịp 4 mũi cách 0,6 ô, các nhịp lệch làn 0,2 ô nối nhau (LaneStep) nên ba nhịp liền nhau lấp kín tường 12 làn cách 0,2 ô như bản 26/12
    # (một mục tiêu vẫn dính khoảng hai phần ba số mũi). Tầng 2, 3 (chiêu 765, 766) là SubSkill thay cả lần tung, mỗi viên của chiêu con
    # cộng 165, 330 (damage_factor_z): áp mọi nhịp ('all')
    744: {'beats': [(round((18 + 4 * i) / 72.0, 4), 1) for i in range(9)], 'impact': 0.25, 'count': 4, 'spread': 0.5, 'coef': 1.1, 'raw': True,
          'lo': {'coef': 0.77}, 'cs': {'Lane': 0.6, 'LaneStep': 0.2},
          'ups': [{'flat': 165, 'all': True}, {'flat': 330, 'all': True}],
          'lvtab': {'Coef': [0.77, 0.82, 0.88, 0.93, 0.99, 1.04, 1.1], 'Count': [round(n / 9.0, 4) for n in (18, 21, 24, 27, 30, 33, 36)]},
          'why': 'tổng cộng 18 → 36 tiễn như JX2, mỗi tiễn một khung trong 2 giây: 9 đợt nối đuôi mỗi 0,22 giây, mỗi đợt 2 → 4 mũi song song; mỗi tiễn 77% → 110% lực đánh, '
                 'tầng 2, 3 cộng 165, 330 mỗi tiễn của cả lần tung'},
    # Bá Vương Tường Phụng Tiễn (sát khí, server): phượng hoàng bay tới, tan khi chạm (missle_vanish_after_collide), trúng một lần: 35% → 75%
    # sinh lực tối đa, với NPC cộng 15000 → 35000, đẩy lùi 18 đơn vị (4,8 ô); bỏ vùng 10 nhịp của bảng chung. Trên đường bay cứ nửa giây
    # phóng mao tiễn (chiêu 556: 0 mũi cấp 1–5, 4 → 16 mũi cấp 6–20, mỗi mũi với NPC 1000 → 2000) chưa có cơ chế (đạn phóng đạn con).
    # Phần trăm sinh lực lõi chưa có: hệ số lực đánh tạm 1 như bộ sinh (chiêu chỉ có % sinh lực) nhân theo % sinh lực từng cấp / 35%
    # Mao tiễn (chiêu con 556 của Bá Vương Tường Phụng Tiễn, dựng ẩn): JX2 không có phần lực đánh
    # 26/12/2026 (chủ dự án chốt theo server): mao tiễn có đạn thật, đạn 159 tốc 30 điểm mỗi khung (9 ô mỗi giây), sống 72 khung (36 ô, Fly
    # 36 / 7), vùng trúng 3 (0,4 ô); Game.SubShots tỏa vòng SubCount mũi quanh phượng
    556: {'coef': 0, 'raw': True, 'lo': {'coef': 0}, 'radius': 0.4, 'cs': {'Speed': 9, 'Fly': 5.14},
          'lvtab': {'FlatNpc': [0] * 5 + [1000] * 10 + [1200, 1400, 1600, 1800, 2000], 'HpPct': [0] * 5 + [0.05] * 10 + [0.06, 0.07, 0.08, 0.09, 0.1]}, 'why': 'mao tiễn: với NPC 0 → 2000 điểm, đánh người 0 → 10% sinh lực như JX2'},
    745: {'kind': '__bo__', 'radius': '__bo__', 'ticks': '__bo__', 'every': '__bo__', 'cast': '__bo__', 'impact': '__bo__', 'push': '__bo__',
          'coef': 0, 'raw': True, 'lo': {'coef': 0},
          # mao tiễn (chiêu con 556): đạn bay cứ 9 khung phóng mũi con, 0 mũi cấp 1–5, 4 → 16 mũi cấp 6–20, mỗi mũi với NPC 1000 → 2000 và
          # 5% → 10% sinh lực khi đánh người; mũi trúng kẻ địch gần đạn trong 3 ô (ước lượng)
          # phượng bay đúng bảng đạn 158 (chủ dự án chốt 26/12/2026): tốc 80 điểm mỗi khung (24 ô mỗi giây, bộ sinh tự ghi Speed), sống 180
          # khung (10 giây, 240 ô: Fly 240 / 7, không nhân BOW_FLY), tan khi chạm kẻ địch đầu tiên
          'fly_jx': 34.29,
          'cs': {'SubSkill': 'jx556', 'SubEvery': 0.5},
          'lvtab': {'SubCount': [0] * 5 + [round(4 + i * 12 / 14) for i in range(15)]},
          'why': 'phượng hoàng bay tới trúng một lần, với NPC cộng 15000 → 35000, đánh người 35% → 75% sinh lực tối đa (HpPct), không có phần lực đánh như JX2, '
                 'đẩy lùi 4,8 ô; từ cấp 6 trên đường bay cứ nửa giây phóng 4 → 16 mao tiễn (chiêu con 556)'},

    # ---------------- Route 23: Côn Lôn Thiên Sư ----------------
    # Ngự Phong Quyết: tốc chạy +40% → +100% (tối đa 100%), duy trì 5 giây; bản sinh 8 giây, trần 60%
    # vòng 4 lô 15: tầng 2 (chiêu con 1037, 8% → 15%) thêm 30% né trong 5 giây
    1022: {'buff': {'Speed': 1.0}, 'buff_dur': 5, 'lo': {'buff': {'Speed': 0.4}}, 'ups': [{'buff': {'Dodge': 0.3}}],
           'why': 'tốc chạy +40% → +100% trong 5 giây như mô tả'},
    # Cuồng Lôi Phù: "tại phạm vi ngẫu nhiên xuất hiện 9 đạo Lạc Lôi"; bán kính rải lấy theo skill_param1 = skill_param2 = 11
    # (11 × 16 / 60 / 2 ≈ 1,5 ô, ước lượng), mỗi mục tiêu vẫn ăn 3 đạo
    1023: {'radius': 1.5, 'why': '9 đạo sét rải ngẫu nhiên trong vùng khoảng 1,5 ô quanh điểm nhắm (ước lượng theo skill_param 11)'},
    # Dương Sa Quyết: sinh lực +2000 → +12000 điểm; bản sinh kẹp trần cả hai đầu nên cấp 1 bằng cấp 6
    1025: {'passive': ({'hpP': 0.033}, {'hpP': 0.2}),
           'why': 'sinh lực +2000 → +12000 điểm: cấp 1 bằng 1/6 cấp 6'},
    # Canh Phong Quyết: "Quanh thân tạo cuồng phong cuốn bay kẻ địch" (đạn đứng yên sinh tại người, vùng 15 khoảng 2 ô); bản sinh thành
    # vùng nổ ở điểm nhắm cách 7 ô. Server: 40% → 100% lực đánh (trước ghi cấp 1 theo thang cũ nên ra 80%), đánh lui 18 đơn vị (cấp 1–5),
    # 24, 27 (cấp 6, 7) quy ra 4,8 ô rồi kẹp 5 ô
    1026: {'kind': 'nova', 'radius': 2, 'coef': 1.0, 'raw': True, 'push': 5, 'lo': {'coef': 0.4, 'push': 4.8},
           'lvtab': {'Push': [4.8, 4.8, 4.8, 4.8, 4.8, 5, 5]},
           'why': 'cuồng phong quanh thân 40% → 100% lực đánh, đẩy lùi kẻ địch 4,8 → 5 ô, không phải nổ tại điểm nhắm'},
    # Vô Cực Phong Lôi Quyết (sát khí, server): JX2 ngự kiếm bay xung kích 6 giây đánh quanh mình, bảng chung quy thành vùng quanh thân 12
    # nhịp mỗi nửa giây (giữ). Mỗi nhịp 10% → 50% lực đánh, với NPC cộng 1000 → 3000; giảm chính xác 0 (cấp 1–10) rồi 30% → 75%. Chiêu
    # 1033 kèm theo: miễn dịch trạng thái xấu 20% → 100% (quy về bốn loại kháng khống chế), tỉ lệ phòng ngự +1% → +15% trong 6 giây, "ngự
    # kiếm phi hành tăng cực đại tốc độ di chuyển" (+50% là ước lượng). Phần 1% → 20% sinh lực tối đa lõi chưa có (cộng vào hệ số thì
    # tăng cả sát thương lên quái, JX2 với NPC chỉ cộng 1000 → 3000), chưa làm
    1032: {'coef': 0.5, 'raw': True, 'debuff': {'AccP': -0.75}, 'debuff_dur': 6,
           'stance': dict({'DefP': 0.15, 'Speed': 0.5}, **{k: 1.0 for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')}), 'stance_dur': 6,
           'lo': {'coef': 0.1, 'debuff': {'AccP': 0}, 'stance': dict({'DefP': 0.01, 'Speed': 0.5}, **{k: 0.2 for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')})},
           'lvtab': dict({'Coef': [0.1, 0.12, 0.14, 0.16, 0.18, 0.2, 0.22, 0.24, 0.26, 0.28, 0.31, 0.33, 0.35, 0.37, 0.39, 0.41, 0.43, 0.45, 0.47, 0.5],
                          'FlatNpc': SATKHI_NPC,
                          'Debuff.AccP': [0] * 10 + [-0.3, -0.35, -0.4, -0.45, -0.5, -0.55, -0.6, -0.65, -0.7, -0.75],
                          'Buff.DefP': SATKHI_DEF}, **_cc(SATKHI_CC)),
           'why': 'phong lôi 6 giây quanh thân, mỗi nửa giây 10% → 50% lực đánh, với NPC cộng 1000 → 3000; giảm chính xác 30% → 75% từ cấp 11; tự thân miễn dịch 20% → 100%, phòng ngự +1% → +15%, tốc chạy +50% (ước lượng)'},

    # ---------------- Route 32: Côn Lôn Kiếm Tôn ----------------
    # Đoạn Thủy Kiếm Canh: kiếm khí chữ thập, Kiếm Tôn tạo kiếm khí ngang và Linh Kiếm (chiêu 1846) tạo kiếm khí dọc, mỗi đường mỗi
    # nửa giây một nhát 60% → 300% cộng 0,45 → 0,70 × Sức mạnh (server); bản sinh chỉ tính kiếm khí ngang. Kẻ địch ở tâm chữ thập ăn cả
    # hai nhát, nên mỗi nhịp gộp hai nhát: hệ số 1,2 → 6 và phần theo Sức mạnh 0,9 → 1,4
    1891: {'coef': 6.0, 'raw': True, 'lo': {'coef': 1.2},
           'lvtab': {'AttrK.coluc': [0.9, 0.98, 1.06, 1.14, 1.22, 1.3, 1.4]},
           'why': 'kiếm khí ngang của Kiếm Tôn và kiếm khí dọc của Linh Kiếm cùng đánh mỗi nửa giây: mỗi nhịp gồm hai nhát, cả phần theo Sức mạnh'},
    # Kiếm Thủ Không Minh (server): Linh Kiếm canh giữ 15 giây, phe ta trong vùng giảm 0,05 → 0,1 × Gân cốt % sát thương nhận, trần 10%,
    # 16%, 23%, 30%, 36%, 43%, 50% (state_reduce_damage_percent hệ số b, trần m), hồi chiêu 60 giây. Lõi chưa có vùng bảo hộ đồng đội và
    # giảm sát thương theo Gân cốt nên lấy đúng trần từng cấp cho bản thân; phần kẻ địch vào vùng giảm sát thương gây ra chưa làm
    # vòng 4 lô 13 theo đề xuất (chủ dự án chọn làm 24/12/2026): vùng bảo hộ đạn 536 (DamageRange 15 × 16 điểm, 4 ô), Linh Kiếm dùng chiêu 1860
    # lên đồng đội trong vùng (state_reduce_damage_percent B 0,05% → 0,1% mỗi điểm Gân cốt, trần M 10% → 50%) và 1861 lên kẻ địch trong vùng
    # (state_p/m_attack_percent_dec B 0,05% → 0,1% mỗi điểm Gân cốt, trần 30%, 2 giây mỗi lần chạm)
    1896: {'kind': 'buff', 'range': 0, 'radius': 0, 'cast': 1.0, 'buff_dur': 15,
           'buff': {'Aura': 'jx1861', 'AuraEvery': 1, 'AuraR': 4}, 'lo': {'buff': {'Aura': 'jx1861', 'AuraEvery': 1, 'AuraR': 4}, 'buff_k': {'dr.thechat': 0.0005, 'dr.cap': 0.1}},
           'buff_k': {'dr.thechat': 0.001, 'dr.cap': 0.5}, 'cs': {'AllyR': 4},
           'lvtab': {'BuffK.dr.thechat': [0.0005, 0.0005, 0.0006, 0.0007, 0.0008, 0.0009, 0.001], 'BuffK.dr.cap': [0.1, 0.16, 0.23, 0.3, 0.36, 0.43, 0.5]},
           'why': 'Linh Kiếm mở vùng bảo hộ 15 giây: giảm sát thương nhận 0,05% → 0,1% mỗi điểm Gân cốt người tung, trần 10% → 50% từng cấp, '
                  'cho bản thân và đồng đội trong 4 ô lúc tung (AllyR); cứ 1 giây kẻ địch trong 4 ô quanh người giảm lực đánh 0,05% → 0,1% mỗi '
                  'điểm Gân cốt, trần 30%, 2 giây (hào quang chiêu con 1861). Vùng đi theo người thay cho đi theo Linh Kiếm, đồng đội vào vùng '
                  'sau lúc tung không nhận'},
    # chiêu con của vùng bảo hộ lên kẻ địch (hào quang của Kiếm Thủ Không Minh, cấp theo chiêu chủ): giảm lực đánh 0,05% → 0,1% (cấp 7) → 0,15%
    # (cấp 17) mỗi điểm Gân cốt người tung, trần 30%, 2 giây; không có sát thương
    1861: {'kind': 'nova', 'radius': 4, 'coef': 0, 'raw': True, 'debuff': {'AtkP': 0}, 'debuff_dur': 2,
           'lo': {'coef': 0, 'debuff_k': {'AtkP.thechat': -0.0005, 'AtkP.cap': 0.3}}, 'debuff_k': {'AtkP.thechat': -0.0015, 'AtkP.cap': 0.3},
           'lvtab': {'DebuffK.AtkP.thechat': [-0.0005, -0.0005833, -0.0006667, -0.00075, -0.0008333, -0.0009167, -0.001, -0.00105, -0.0011, -0.00115, -0.0012, -0.00125, -0.0013, -0.00135, -0.0014, -0.00145, -0.0015]},
           'why': 'kẻ địch trong vùng bảo hộ giảm lực đánh theo Gân cốt người tung, trần 30%'},
    # Vạn Kiếm Hóa Vũ Trận (sát khí, server): "mưa kiếm tấn công khu vực mục tiêu" (đạn sinh tại điểm nhắm), 80 kiếm rơi trong 5 giây,
    # mỗi kiếm 1% (cấp 1–10), 2% (cấp 11–20) sinh lực tối đa cộng 0,1 → 1 × Thân pháp, với NPC cộng 1200 → 5000; không có phần theo lực
    # đánh. Bản sinh thành vùng quanh thân đi theo người, 28 nhịp trong 7 giây; ở đây vùng tại điểm nhắm 28 nhịp trong 5 giây. Bỏ hệ số
    # thang cũ (nhân cả FlatNpc lên 4 lần): hệ số lực đánh tạm 1 như bộ sinh (chiêu chỉ có % sinh lực; vùng hệ số 0 thì lõi không đánh),
    # FlatNpc đúng số thô mỗi nhịp. Chiêu 1899 kèm theo: miễn dịch trạng thái xấu 20% → 100% trong 5 giây. Linh Kiếm khổng lồ giáng cuối
    # (chiêu 1900: 21% → 40% sinh lực, NPC 5000 → 100000) chưa có cơ chế
    # Linh Kiếm (chiêu con 1900 của Vạn Kiếm Hóa Vũ Trận, dựng ẩn): JX2 không có phần lực đánh, chỉ 0,4 → 4 × Thân pháp, NPC 5000 → 100000
    1900: {'coef': 0, 'raw': True, 'lo': {'coef': 0}, 'why': 'Linh Kiếm giáng xuống tâm vùng: chỉ phần Thân pháp, với NPC và % sinh lực như JX2'},
    1897: {'kind': 'blast', 'follow': None, 'every': 0.18, 'stance': {k: 1.0 for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')}, 'stance_dur': 5,
           'coef': 0, 'raw': True, 'cs': {'EndSkill': 'jx1900'},
           'lo': {'every': 0.18, 'coef': 0, 'stance': {k: 0.2 for k in ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')}},
           'lvtab': dict({'AttrK.phanxa': [0.1, 0.14, 0.19, 0.24, 0.28, 0.33, 0.38, 0.43, 0.47, 0.52, 0.57, 0.62, 0.66, 0.71, 0.76, 0.81, 0.85, 0.9, 0.95, 1.0]},
                         **_cc(SATKHI_CC)),
           'why': 'mưa kiếm rơi xuống vùng mục tiêu trong 5 giây, không đi theo người; với NPC cộng 1200 → 5000 mỗi nhịp, theo Thân pháp 0,1 → 1, đánh người 1% → 2% '
                  'sinh lực, không có phần lực đánh như JX2; tự thân miễn dịch 20% → 100%; hết mưa thì Linh Kiếm khổng lồ giáng xuống tâm vùng (chiêu con 1900: '
                  '0,4 → 4 × Thân pháp, với NPC 5000 → 100000, đánh người 21% → 40% sinh lực)'},
}
