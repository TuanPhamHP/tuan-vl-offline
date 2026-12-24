# Bảng chỉnh tay chiêu JX2 của Thiếu Lâm (route 2 Tục Gia, 3 Thiền Tăng, 4 Võ Tông) và Cái Bang (route 11 Tĩnh Y, 12 Ô Y), rà soát
# 22/12/2026 theo mô tả client JX2 (EffectDesc). gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung: khóa là id chiêu JX2, giá trị
# ghi đè trường của to_game ở cấp cao nhất, 'lo' là phần ghi đè riêng cấp 1, 'passive' thay phần đọc tự động của chiêu bị động,
# 'why' là lý do (dẫn mô tả JX2). Số nào ghi "ước lượng" là quy đổi khi dữ liệu JX2 không cho số trực tiếp.
OVR = {
    # ---------------- Route 2: Thiếu Lâm Tục Gia (đao, côn) ----------------
    21: {'passive': ({'hpRegenP': 0.001, 'dodgeP': 0.08, 'defP': 0.016}, {'hpRegenP': 0.006, 'dodgeP': 0.08, 'defP': 0.016}),
         'why': 'tâm pháp nhập môn chỉ hồi sinh lực khi ngồi thiền, hộ giáp và "tốc độ hồi phục ngoại thương" (physicalwound), không tăng lực đánh: bỏ atkP'},
    23: {'passive': ({'atkP': 0.07}, {'atkP': 0.2}), 'cs': {'Weapon': 'staff'},
         'why': 'côn pháp "nâng lực côn 7% → 20%" (weapondam_percent_add2) như đao pháp, bộ sinh không đọc biến thể _add2 nên để trống'},
    25: {'debuff': {'Root': True, 'Chance': 0.2},
         'why': 'mô tả "xác suất 20% định thân 1 giây" (dữ liệu 10% → 30%; Chance của lõi không nội suy theo cấp nên lấy 20%)'},
    28: {'debuff': {'Root': True, 'Chance': 0.2},
         'why': 'mô tả "20% định thân 1 giây" (dữ liệu 8% → 30%; Chance không nội suy theo cấp nên lấy 20%)'},
    29: {'push': 0.8, 'debuff': {'Stun': True}, 'debuff_dur': 0.5,
         'why': 'xung kích "100% đẩy lui đối phương", "chặn đối phương xuất chiêu 50% → 100%": đẩy lùi 0,8 ô (mức mặc định z = 3, ước lượng) và choáng 0,5 giây làm ngắt chiêu'},
    31: {'single': None, 'radius': 1.0, 'debuff': None,
         'ups': [{'name': 'Đạt Ma Quan Triều Kình', 'k': 1.25, 'debuff': {'Stun': True, 'Chance': 0.5}, 'dur': 2},
                 {'name': 'Đạt Ma Vô Lượng Kình', 'k': 1.5, 'debuff': {'Stun': True, 'Chance': 0.8}, 'dur': 2}],
         'why': '"tấn công địch trong phạm vi nhỏ 2 lần liên tục": đòn quạt trước mặt, không phải một mục tiêu. Choáng chỉ có khi lên tầng (chủ dự án '
                '23/12/2026): tầng 2 Đạt Ma Quan Triều Kình công +25%, 50% choáng 2 giây; tầng 3 Đạt Ma Vô Lượng Kình công +50%, 80% choáng 2 giây'},
    32: {'lo': {'ticks': 3, 'stance': {'DefP': 0.15, 'AtkP': 0.01, 'Dr': 0.01}},
         'stance': {'DefP': 0.3, 'AtkP': 0.5, 'Dr': 0.3}, 'stance_dur': 30,
         'why': 'mỗi giây một đạo chiến khí (cấp 1: 3 đạo, cấp 20: 10 đạo) phóng Phật tượng; mỗi đạo cộng dồn phòng ngự, +5% ngoại công, '
                '−3% thọ thương trong 30 giây (chiêu con 500–518 khác id nên cộng dồn): quy về thế đứng 30 giây, mức cộng dồn đủ 10 đạo (ước lượng)'},

    # ---------------- Route 3: Thiếu Lâm Thiền Tăng (trượng) ----------------
    45: {'passive': ({'mpRegen': 0.3, 'haste': 0.05, 'dodgeP': 0.08, 'defP': 0.016}, {'mpRegen': 1.5, 'haste': 0.05, 'dodgeP': 0.08, 'defP': 0.016}),
         'why': '"tốc độ thi triển tăng 5% (tối đa 10%)" là burst_enhance_rate, tức tốc ra chiêu chứ không phải chí mạng; "hồi phục nội thương" không tăng lực đánh: bỏ atkP'},
    46: {'lo': {'coef': 0.7},
         'why': 'cấp 1 chỉ 1 chưởng x=70 z=90 (hệ số 1,39), cấp 7 mới 2 chưởng: lõi dùng chung 2 nhịp cho mọi cấp nên cấp 1 mỗi nhịp 0,7 (trước chép nhầm hệ số cấp 7)'},
    47: {'passive': ({'defP': 0.075}, {'defP': 0.175}),
         'why': '"nội lực triệt tiêu 15% → 35% sát thương" (mana_replace_per_damage): lõi chưa có khiên nội lực, quy về phòng thủ z/200 như Vô Ngã Tâm Pháp'},
    49: {'radius': 0.6, 'debuff': {'NoElem': True, 'Slow': 0.5, 'AtkSlow': 0.3, 'Chance': 0.75},
         'lo': {'debuff': {'NoElem': True, 'Slow': 0, 'AtkSlow': 0, 'Chance': 0.75}},
         'why': 'pháp chú lên một đối phương, 75%: chuyển phòng ngự ngũ hành của đối phương thành không thuộc tính 60 giây (không còn tương khắc, '
                'kháng ngũ hành; trước đây thiếu, chủ dự án báo sai hiệu quả 23/12/2026); giảm tốc chạy 0 → 50%, tốc đánh 0 → 30% theo cấp'},
    50: {'buff': {'MdefP': 0.6}, 'lo': {'buff': {'MdefP': 0.2}},
         'why': '"tăng nhiều phòng thủ nội công": nội công góp vào phòng ngự +70% → 250%, quy về nội phòng (MdefP) 20% → 60% (ước lượng) thay cho phòng thủ chung 30%'},
    53: {'buff': {'PShield': 10000}, 'lo': {'buff': {'PShield': 2000}},
         'why': 'triệt tiêu 2000 → 10000 điểm sát thương ngoại công, trừ thẳng tới hết (chủ dự án 23/12/2026; trước là khiên chặn mọi sát thương theo '
                'lực đánh), cộng thêm theo Thể Chất (Skills.PSHIELD_PER_THECHAT, ước lượng)'},
    # Thời gian ra chiêu lấy đúng số đo JX2 (Cà Sa 0,83 giây, Sư Tử Hống 0,61 giây; chủ dự án 23/12/2026 thay cho mức giảm 70%, 30% trước đó)
    52: {'impact': 0.45, 'beats': [(0.45, 0.5), (0.7, 0.5)], 'push': 1.5, 'push_beats': [1, 1.5],
         'why': 'chủ dự án 23/12/2026: đẩy lùi hai nhịp, nhịp đầu 1 ô, nhịp sau 1,5 ô (mỗi nhịp nửa lực đánh)'},
    57: {'lo': {'ticks': 7, 'debuff': {'DefP': -0.2, 'Slow': 0}}, 'debuff': {'DefP': -0.6, 'Slow': 0.6},
         'why': 'niệm chú 7 giây (cấp 1) → 15 giây (cấp 20), mỗi giây một nhịp; cấp cao phòng ngự −40% và chậm 15% cộng thêm 10% mỗi giây: '
                'cấp 20 quy về mức trần −60% phòng ngự, chậm 60% (ước lượng)'},

    # ---------------- Route 4: Thiếu Lâm Võ Tông (quyền) ----------------
    33: {'passive': ({'hpRegenP': 0.001, 'mpRegen': 0.3, 'dodgeP': 0.08, 'hpP': 0.07}, {'hpRegenP': 0.006, 'mpRegen': 1.5, 'dodgeP': 0.08, 'hpP': 0.16}),
         'why': '"tốc độ hồi phục ngoại thương" (physicalwound_per_add) không phải lực đánh: bỏ atkP'},
    # Tụ khí, chuỗi liên chiêu Võ Tông theo JX2 (chủ dự án 23/12/2026; trước đó bộ sinh bỏ cost_gas_point, FormerSkillID,
    # skill_cast_effect_time, skill_gaslimit nên cả nhánh không có tụ khí). Luật ở Sim/Game.Qi.cs
    34: {'cd': 0, 'cs': {'Gather': True},
         'why': 'Thất Bảo Chiếu Pháp là chiêu tụ khí: mỗi lần thi triển +1 ô (trần bằng cấp chiêu), không hồi chiêu, nội lực theo ô 28/35/40 '
                '(Skills.QiMp); tăng sức bám theo khi còn ô; AtkP 0,1 giữ tạm thay cho "đòn thường thành Thất Bảo Quyền Pháp hệ nội công"'},
    35: {'cs': {'Qi': 1, 'Link': 3, 'Chain': 1}, 'why': 'tiêu 1 ô, mở 3 giây cho Vi Đà Quyền, Văn Thù Xuất Vân Thối'},
    36: {'cs': {'Qi': 1, 'Link': 3, 'Chain': 1}, 'why': 'tiêu 1 ô, mở 3 giây cho Vi Đà Quyền, Văn Thù Xuất Vân Thối'},
    37: {'cs': {'Qi': 2}, 'buff': {'Dodge': 0.05, 'QiBack': 0.3}, 'lo': {'buff': {'Dodge': 0.05, 'QiBack': 0.15}},
         'why': 'tiêu 2 ô; 300 giây: đang có ô mà bị đánh thì 15% → 30% hồi 1 ô (tốn 28 nội lực)'},
    38: {'cs': {'Qi': 2, 'Link': 2, 'Chain': 2}, 'after': [35, 36], 'why': 'tiêu 2 ô, phải vừa ra La Hán Quyền hoặc Ca Diệp Thối; mở 2 giây'},
    39: {'cs': {'Qi': 2, 'Link': 2, 'Chain': 2}, 'after': [35, 36], 'why': 'tiêu 2 ô, phải vừa ra La Hán Quyền hoặc Ca Diệp Thối; mở 2 giây'},
    41: {'cs': {'Qi': 2, 'Link': 2, 'Chain': 3}, 'after': [38], 'why': 'tiêu 2 ô, chỉ nối sau Vi Đà Quyền'},
    42: {'single': None, 'radius': 1.2, 'cs': {'Qi': 3, 'Link': 2, 'Chain': 3}, 'after': [38, 39],
         'why': '"đối với nhóm lớn kẻ địch, nhún người bay lên đá liên tục" (DamageRange 9): đá quạt trước mặt, không phải một mục tiêu'},
    43: {'buff': {'Haste': 0.5, 'AtkP': 0.35}, 'lo': {'buff': {'Haste': 0.5, 'AtkP': 0.1}},
         'why': '15 giây đòn thường thành Long Trảo Thủ: tốc đánh +450% → 600%, mỗi trảo 75% → 135%, bỏ qua 45% → 75% nội phòng: '
                'quy về tốc đánh +50% và lực đánh +10% → 35% (ước lượng), thay cho +10% công'},

    # ---------------- Route 11: Cái Bang Tĩnh Y (quyền) ----------------
    103: {'passive': ({'hpRegenP': 0.001, 'dodgeP': 0.08, 'defP': 0.001}, {'hpRegenP': 0.006, 'dodgeP': 0.08, 'defP': 0.005}),
          'why': '"tốc độ hồi phục ngoại thương" (physicalwound_per_add) không phải lực đánh: bỏ atkP'},
    108: {'debuff': {'Root': True, 'Chance': 0.5},
          'why': 'túm tối đa 4 kẻ địch, định thân 3 → 4 giây; giảm phòng thủ trong dữ liệu bằng 0 (mô tả không có) nên bỏ DefP −15% gán mặc định'},
    109: {'passive': ({'haste': 0.14, 'accP': 0.18}, {'haste': 0.3, 'accP': 0.3}),
          'why': 'tốc đánh 35% → 75%, chính xác 150 → 250 điểm: giữ trần 0,3 của bộ sinh nhưng cấp 1 theo tỉ lệ (trước cấp 1 bằng cấp 5)'},
    110: {'debuff_dur': 1,
          'why': 'mô tả "xác suất 30% choáng 1 giây" (trước 2 giây theo mặc định khi thiếu thời gian)'},
    111: {'buff': {'Acc': 500, 'AtkP': 0.3}, 'lo': {'buff': {'Acc': 100, 'AtkP': 0.05}},
          'why': 'mỗi 1% sinh lực mất tăng 0,1% → 0,6% lực đánh: quy về lực đánh 5% → 30% (giả định mất nửa máu, ước lượng); '
                 '"giảm ảnh hưởng làm chậm" không phải tốc chạy: bỏ Speed; chính xác giữ đúng 100 → 500 điểm (lõi có điểm chính xác từ 24/12/2026)'},

    # ---------------- Route 12: Cái Bang Ô Y (côn) ----------------
    114: {'passive': ({'haste': 0.1, 'dodgeP': 0.2}, {'haste': 0.3, 'dodgeP': 0.2}),
          'why': '"hồi phục ngoại thương" và "thân pháp, linh hoạt tăng ngoại công" (quy đổi chỉ số) không phải +25% lực đánh: bỏ atkP'},
    116: {'kind': 'strike', 'single': True, 'radius': 0.5, 'lo': {'coef': 1.755},
          'why': '"đánh côn liên tiếp vào kẻ địch đơn độc": một mục tiêu trong tầm 5 ô, không nổ vùng'},
    118: {'buff': {'Acc': 130}, 'lo': {'buff': {'Acc': 25}},
          'why': '"giảm ảnh hưởng giảm tốc, làm chậm" không phải tăng tốc chạy: bỏ Speed 10%, giữ chính xác 25 → 130 điểm'},
    119: {'radius': 0.6, 'lo': {'debuff': {'AtkP': -0.1, 'Slow': 0.1, 'Dodge': 0}},
          'why': 'lên một mục tiêu; cấp 1 chậm 10%, lực đánh −10%, né chưa giảm (trước cấp 1 bằng cấp 7)'},
    121: {'radius': 0.6, 'debuff': {'DefP': -0.26}, 'lo': {'debuff': {'DefP': -0.06}},
          'why': 'giảm 6% → 26% hiệu quả phòng ngự một kẻ địch; giảm lực đánh trong dữ liệu bằng 0 nên bỏ AtkP −15% gán mặc định'},
    124: {'stance': {'Dr': 0.5}, 'stance_dur': 10, 'lo': {'stance': {'Dr': 0.01}},
          'why': 'trong 10 giây múa côn bản thân giảm thọ thương tới 50% (chiêu con 529, từ cấp 11): thế đứng tự thân'},
    # Thiếu Lâm đao pháp: chỉ có tác dụng khi cầm đao (chủ dự án 22/12/2026: bị động theo vũ khí đang cầm)
    22: {'cs': {'Weapon': 'saber'}, 'why': 'chỉ có tác dụng khi cầm đao'},
}
