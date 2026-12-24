# Chỉnh tay sau rà soát 22/12/2026: Dương Gia Thương Kỵ (route 17), Dương Gia Cung Kỵ (route 18, trừ 739, 741, 744 đã chỉnh theo chủ
# dự án trong gen_skills.py), Côn Lôn Thiên Sư (route 23) và Côn Lôn Kiếm Tôn (route 32). gen_skills.py nạp dict OVR dưới đây đè lên bảng
# OVR chung; khóa là id chiêu JX2, giá trị ghi đè trường của to_game ở cấp cao nhất, 'lo' ghi đè riêng cấp 1, 'why' là lý do dẫn mô tả
# client JX2 (EffectDesc). Số nào không có trong dữ liệu JX2 thì ghi rõ là ước lượng.
OVR = {
    # ---------------- Route 17: Dương Gia Thương Kỵ ----------------
    # Phá Phong Thương: "liên tục tấn công mục tiêu đơn lẻ", tầm thương 300 (5 ô); bản sinh thành vùng nổ quanh điểm nhắm
    # Chủ dự án 23/12/2026: tầm 4 ô, tung vào điểm thì tự nhắm kẻ địch gần nhất trong tầm (Game.SingleAim)
    722: {'kind': 'strike', 'single': True, 'radius': 0.5, 'range': 4, 'coef': 1.845, 'lo': {'coef': 0.78},
          'why': 'mô tả "liên tục tấn công mục tiêu đơn lẻ": đâm thẳng một mục tiêu trong tầm 5 ô, không nổ vùng'},
    # Xảo Chiến Quyết: "trong 3 giây, lực tấn công tăng 10% → 50%" (skill_effect_persist_time 3); bản sinh để 8 giây.
    # Lùi người 96 → 288 điểm (1,6 → 4,8 ô) chưa có cơ chế lõi
    # Chủ dự án 23/12/2026: thi triển là giật lùi 3 ô (SkillDef.Hop), tăng né và tăng mạnh công trong 3 giây. Né +30% là ước lượng
    726: {'buff': {'AtkP': 0.5, 'Dodge': 0.3}, 'buff_dur': 3, 'lo': {'buff': {'AtkP': 0.1, 'Dodge': 0.3}}, 'cs': {'Hop': 3},
          'why': 'lùi người 3 ô, tăng công 10% → 50% và né 30% trong 3 giây'},
    # Thiên Hành Thương, chủ dự án 23/12/2026: vòng tròn đường kính 2,5 ô quanh người; đòn 1 bốn nhát, đòn 2 một nhát đẩy lùi 2 ô
    # 23/12/2026 lần hai: phạm vi gấp 1,5 (1,25 → 1,875 ô bán kính)
    727: {'radius': 1.875, 'push': 2, 'why': 'vòng quanh thân bán kính 1,875 ô (gấp 1,5 lần đường kính 2,5 ô), nhát cuối đẩy lùi 2 ô'},
    # Ngự Mã Thuật, chủ dự án 23/12/2026: phạm vi ảnh hưởng và sát thương gấp 2,5 lần bản sinh (2,53 → 6,33 ô)
    730: {'radius': 6.33, 'why': 'phạm vi quanh thân gấp 2,5 lần bản sinh'},
    # Bích Nguyệt Phi Tinh Thương, chủ dự án 23/12/2026 (mô tả client: trạng thái bão kích 3 giây, tốc 2,2 lần, mỗi giây 8431 sát
    # thương quanh thân và giảm tốc 40% trong 2 giây; hết trạng thái thì Phi Tinh Quyết 19458): vùng bám người 3 nhịp mỗi giây, chạy
    # nhanh gấp 2,2 (thế đứng Speed 1,2), hết vùng thì ném thương (SkillDef.Throw = 19458 / 8431). Hệ số mỗi nhịp quy theo Phá Phong
    # Thương cùng nhánh (1,845 ứng 4215 điểm): 8431 điểm ra khoảng 3,7, lấy 4; cấp 1 giữ tỉ lệ cấp 1 / cấp 7 của bản sinh (0,45)
    # Hệ số thang JX2 (raw): bão kích 300% → 450% lực đánh mỗi nhịp (damage_life factor_x cấp 1 → 7)
    # Chủ dự án 23/12/2026 lần hai: tốc chạy chỉ tăng 5% (cấp 1) → 25% (cấp 7); trong lúc bão kích không tung được chiêu khác (Hold)
    731: {'kind': 'nova', 'radius': 1.47, 'ticks': 3, 'every': 1, 'cast': 0.4, 'impact': 0.5, 'coef': 4.5, 'lo': {'coef': 3.0, 'stance': {'Speed': 0.05}}, 'raw': True,
          'stance': {'Speed': 0.25}, 'stance_dur': 3.5, 'rush': None, 'shot': None, 'cs': {'Throw': 2.31, 'Hold': True},
          'why': 'bão kích 3 giây: mỗi giây đánh quanh thân, chạy nhanh thêm 5% → 25%, không tung được chiêu khác; hết bão kích thì ném thương Phi Tinh (2,31 lần một nhịp)'},
    # Liên Hoàn Toàn Long Thương (sát khí): giảm tốc 0% (cấp 1–10) → 75% (cấp 20) luôn dính, chỉ phong tỏa khinh công mới có xác
    # suất 30%; bản sinh gắn xác suất 30% vào giảm tốc. Chiêu 555 kèm theo: miễn dịch, tỉ lệ phòng ngự +1% → +15% trong 5 → 10 giây,
    # tốc chạy còn 80% khi múa thương
    732: {'debuff': {'Slow': 0.75}, 'debuff_dur': 3, 'stance': {'DefP': 0.15, 'Slow': 0.2}, 'stance_dur': 10,
          'lo': {'debuff': {'Slow': 0}, 'stance': {'DefP': 0.01, 'Slow': 0.2}, 'stance_dur': 5},
          'why': 'giảm tốc 75% luôn dính (xác suất 30% là của phong tỏa khinh công); tự thân +15% phòng ngự, chạy còn 80% khi múa thương'},

    # ---------------- Route 18: Dương Gia Cung Kỵ (739, 741, 744 giữ bản chủ dự án) ----------------
    # Hai tâm pháp theo đúng mô tả và trị số từng cấp của JX2 (chủ dự án 24/12/2026: "sai hết cả mô tả và hiệu quả từng tầng"). Số từng cấp
    # lấy từ timeline server (jx2-skill-timeline/route-18.json, factor_z), chữ theo EffectDesc của client. Bản sinh trước kẹp tốc đánh ở
    # 30% rồi co cả cấp 1 (12,9% thay cho 15%), và gán hồi sinh lực 0,1 → 0,6%, nội lực 0,3 → 1,5 không đúng nghĩa "khi ngồi thiền mỗi 10
    # giây hồi … điểm". Dòng game chưa có cơ chế (ngồi thiền, lên ngựa, ngoại thương, sửa phòng ngự lưu phái, dược liệu) vẫn ghi nhưng không
    # có tác dụng
    733: {'passive': ({'haste': 0.15, 'crit': 0.01}, {'haste': 0.35, 'crit': 0.15}),
          'passive_lv': {'haste': [0.15, 0.17, 0.19, 0.21, 0.23, 0.26, 0.28, 0.30, 0.32, 0.35],
                         'crit': [0.01, 0.02, 0.04, 0.05, 0.07, 0.08, 0.10, 0.11, 0.13, 0.15]},
          'lines': [('Yêu cầu vũ khí cung tiễn', None, True),
                    ('Khi ngồi thiền, mỗi 10 giây tăng hồi phục sinh lực {0} điểm', [20, 26, 33, 40, 46, 53, 60, 66, 73, 80], False),
                    ('Khi ngồi thiền, mỗi 10 giây tăng hồi phục nội lực {0} điểm', [5, 5, 6, 6, 7, 7, 8, 8, 9, 10], False),
                    ('Tốc độ tấn công tăng {0}%', [15, 17, 19, 21, 23, 26, 28, 30, 32, 35], True),
                    ('Tăng xác suất đánh trí mạng {0}%', [1, 2, 4, 5, 7, 8, 10, 11, 13, 15], True),
                    ('Tăng tốc độ lên ngựa {0}%', [100, 130, 160, 200, 230, 260, 300, 330, 360, 400], False),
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
    735: {'coef': 1.77, 'lo': {'coef': 0.42},
          'why': 'cấp 1 chỉ 3 tiễn: hệ số mỗi nhịp cấp 1 chia đều cho 9 nhịp để tổng bằng 3 mũi'},
    # Triền Vân Tiễn: sát thương 0 ở cấp 1–4, 120% cấp 5, 180% cấp 8 (damage_factor_x); bản sinh để 2,7 ở mọi cấp
    738: {'coef': 2.7, 'lo': {'coef': 0},
          'why': 'cấp 1–4 không gây sát thương (chỉ giảm tốc, giảm né), sát thương tăng dần tới 180% ở cấp 8'},
    # Chánh Khí Tiễn: bắn một mũi tên (đạn tốc 150) mang độc 10 giây; bản sinh thành vùng nổ tại điểm nhắm. Độc mỗi giây với quái
    # 88 → 220 điểm (tỉ lệ cấp 1 / cấp 9 = 0,4)
    740: {'kind': 'bolt', 'radius': 0.5, 'impact': 0.632, 'debuff': {'Dps': 0.6}, 'debuff_dur': 10, 'lo': {'debuff': {'Dps': 0.24}},
          'why': 'một mũi tên mang độc 10 giây (không phải vùng nổ); độc cấp 1 bằng 0,4 lần cấp 9 như 88 / 220'},
    # Huyễn Thần Quyết: "Duy trì 10 phút" (skill_effect_persist_time 600); bản sinh kẹp 300 giây. Mỗi cấp một hiệu ứng kèm đòn đánh
    # (đổi hệ, chuyển nội công, độc, làm chậm) chưa có cơ chế, giữ +10% công làm hiệu ứng thay thế
    742: {'kind': 'buff', 'buff': {'AtkP': 0.1}, 'buff_dur': 600, 'why': 'duy trì 10 phút như mô tả; hiệu ứng kèm đòn (độc, làm chậm, đổi hệ) chưa có, giữ +10% công thay thế'},

    # ---------------- Route 23: Côn Lôn Thiên Sư ----------------
    # Ngự Phong Quyết: tốc chạy +40% → +100% (tối đa 100%), duy trì 5 giây; bản sinh 8 giây, trần 60%
    1022: {'buff': {'Speed': 1.0}, 'buff_dur': 5, 'lo': {'buff': {'Speed': 0.4}},
           'why': 'tốc chạy +40% → +100% trong 5 giây như mô tả'},
    # Cuồng Lôi Phù: "tại phạm vi ngẫu nhiên xuất hiện 9 đạo Lạc Lôi"; bán kính rải lấy theo skill_param1 = skill_param2 = 11
    # (11 × 16 / 60 / 2 ≈ 1,5 ô, ước lượng), mỗi mục tiêu vẫn ăn 3 đạo
    1023: {'radius': 1.5, 'why': '9 đạo sét rải ngẫu nhiên trong vùng khoảng 1,5 ô quanh điểm nhắm (ước lượng theo skill_param 11)'},
    # Dương Sa Quyết: sinh lực +2000 → +12000 điểm; bản sinh kẹp trần cả hai đầu nên cấp 1 bằng cấp 6
    1025: {'passive': ({'hpP': 0.033}, {'hpP': 0.2}),
           'why': 'sinh lực +2000 → +12000 điểm: cấp 1 bằng 1/6 cấp 6'},
    # Canh Phong Quyết: "Quanh thân tạo cuồng phong cuốn bay kẻ địch" (đạn đứng yên sinh tại người, không có MissleReferenceFrame);
    # bản sinh thành vùng nổ ở điểm nhắm cách 7 ô
    1026: {'kind': 'nova', 'radius': 2, 'coef': 1.5, 'push': 5, 'lo': {'coef': 1.2, 'push': 4.8},
           'why': 'cuồng phong quanh thân đẩy lùi kẻ địch, không phải nổ tại điểm nhắm'},
    # Vô Cực Phong Lôi Quyết (sát khí): giảm chính xác 0% (cấp 1–10) → 30% (cấp 11) → 75% (cấp 20); chiêu 1033 kèm theo: miễn
    # dịch, tỉ lệ phòng ngự +1% → +15% trong 6 giây, "ngự kiếm phi hành tăng cực đại tốc độ di chuyển" (+50% là ước lượng)
    1032: {'debuff': {'AccP': -0.75}, 'debuff_dur': 6, 'stance': {'DefP': 0.15, 'Speed': 0.5}, 'stance_dur': 6,
           'lo': {'debuff': {'AccP': 0}, 'stance': {'DefP': 0.01, 'Speed': 0.5}},
           'why': 'giảm chính xác tăng dần 0 → 75%; tự thân +15% phòng ngự và tăng tốc chạy khi ngự kiếm (+50% ước lượng)'},

    # ---------------- Route 32: Côn Lôn Kiếm Tôn ----------------
    # Đoạn Thủy Kiếm Canh: kiếm khí chữ thập, Kiếm Tôn tạo kiếm khí ngang và Linh Kiếm (chiêu 1846) tạo kiếm khí dọc, mỗi đường mỗi
    # nửa giây một nhát 60% → 300%; bản sinh chỉ tính kiếm khí ngang. Kẻ địch ở tâm chữ thập ăn cả hai nhát
    1891: {'coef': 9.0, 'lo': {'coef': 1.8},
           'why': 'kiếm khí ngang của Kiếm Tôn và kiếm khí dọc của Linh Kiếm cùng đánh mỗi nửa giây: mỗi nhịp gồm hai nhát'},
    # Kiếm Thủ Không Minh: Linh Kiếm canh giữ 15 giây, phe ta trong vùng giảm 10% → 50% sát thương nhận (trần m của
    # state_reduce_damage_percent), hồi chiêu 60 giây. Lõi chưa có vùng bảo hộ đồng đội nên quy về giảm sát thương cho bản thân;
    # phần kẻ địch vào vùng giảm 30% công chưa làm
    1896: {'kind': 'buff', 'range': 0, 'radius': 0, 'cast': 1.0, 'buff': {'Dr': 0.5}, 'buff_dur': 15, 'lo': {'buff': {'Dr': 0.1}},
           'why': 'Linh Kiếm canh giữ 15 giây: giảm 10% → 50% sát thương nhận; kẻ địch trong vùng giảm công chưa làm'},
    # Vạn Kiếm Hóa Vũ Trận (sát khí): "mưa kiếm tấn công khu vực mục tiêu" (đạn sinh tại điểm nhắm, tầm 600), duy trì 5 giây;
    # bản sinh thành vùng quanh thân đi theo người, 28 nhịp trong 7 giây
    1897: {'kind': 'blast', 'follow': None, 'every': 0.18, 'coef': 6, 'lo': {'every': 0.18, 'coef': 5.009},
           'why': 'mưa kiếm rơi xuống vùng mục tiêu trong 5 giây, không đi theo người; Linh Kiếm khổng lồ giáng cuối chưa làm'},
}
