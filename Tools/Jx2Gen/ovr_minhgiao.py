# Chỉnh tay chiêu Minh Giáo (route 25 Thánh Chiến, 26 Trận Binh, 27 Huyết Nhân), rà soát 22/12/2026.
# gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung: khóa là id chiêu JX2, giá trị ghi đè trường của to_game ở cấp cao
# nhất, 'lo' ghi đè riêng cấp 1, 'passive' là ({khóa: cấp 1}, {khóa: cấp cao nhất}) của chiêu bị động, 'why' là lý do (dẫn mô tả JX2).
# Số ghi "ước lượng" là chỗ dữ liệu JX2 tính theo chỉ số nhân vật (hệ số a, b, c) hoặc lõi chưa có chỉ số tương ứng.

OVR = {
    # ---------------- Route 25: Thánh Chiến (đao) ----------------
    # Kim Lô Hộ Thể: "điểm phòng thủ ngoại công tăng 20%" (cấp 1) tới 60% (cấp 9); bản sinh gán cứng 15%
    1055: {'buff': {'DefP': 0.6}, 'lo': {'buff': {'DefP': 0.2}},
           'why': 'điểm phòng thủ ngoại công tăng 20% (cấp 1) tới 60% (cấp 9) theo mô tả, thay mức 15% gán cứng'},
    # Liệt Dượng Trảm: nhịp 2 nhân K theo cấp cao nhất (364/197); ở cấp 1 hai thức là 115% và 138%, tổng 3,8 chứ không phải 4,9
    1056: {'coef': 2.955, 'lo': {'coef': 1.332},
           'why': 'cấp 1 hai thức 115% + 138%: hạ hệ số nhịp đầu để tổng khớp JX2 (nhịp 2 dùng chung K của cấp cao nhất)'},
    # Sí Diệm Kích: chính xác +60 → +120 điểm (hệ số a theo sức mạnh), lực đao +20 → +80 điểm; mô hình không đọc hệ số a
    1057: {'passive': ({'accP': 0.12, 'atkP': 0.02}, {'accP': 0.24, 'atkP': 0.08}),
           'why': 'chính xác +60 → +120 điểm (500 điểm = 100%), lực đao +20 → +80 điểm quy về công 2% → 8% [ước lượng]'},
    # Thiên Kiếp Phần: chiêu một mục tiêu (Type 2, không đạn), bỏng mỗi giây 19% → 87% trong 5 giây; trần 0,6 của mô hình cắt mất nửa
    1058: {'radius': 0.5, 'debuff': {'Dps': 1.305}, 'lo': {'debuff': {'Dps': 0.285}},
           'why': 'một mục tiêu; bỏng mỗi giây 19% → 87% (× 1,5) trong 5 giây, bỏ trần 0,6'},
    # Chích Phong Tuyền: "Xoay nhanh tạo Hỏa Toàn Phong đánh bay kẻ thù xung quanh", 5 nhát, nhát cuối đẩy lùi
    1061: {'kind': 'nova', 'radius': 1.5, 'lo': {'coef': 1.2},
           'why': 'xoay quanh thân đánh kẻ thù xung quanh (bản sinh nổ ở điểm nhắm cách 7 ô)'},
    # Bá Hoàng Đoạn: "tấn công tất cả kẻ thù trước mặt theo đường thẳng": dung nham xuyên thấu
    1062: {'pierce': True, 'why': 'dung nham đánh mọi kẻ thù trên đường thẳng: xuyên thấu'},
    # Bạo Sát Kình: bản thân giảm tỉ lệ phòng ngự 5% → 23% trong 5 giây (chiêu con 1081)
    1065: {'stance': {'DefP': -0.23}, 'stance_dur': 5, 'lo': {'stance': {'DefP': -0.05}},
           'why': 'tự giảm phòng ngự 5% → 23% trong 5 giây khi ra chiêu (chiêu con 1081)'},
    # Càn Khôn Đại Na Di (sát khí): đứng vận 5 giây, mỗi giây chém kẻ thù xung quanh, không phải nổ ở điểm nhắm
    1066: {'kind': 'nova', 'radius': 3.07, 'lo': {'coef': 7.5, 'debuff': {'Slow': 0.2, 'Chance': 0.5}},
           'why': 'mỗi giây gây sát thương kẻ thù xung quanh thân trong 5 giây: quanh thân, không nổ ở điểm nhắm'},

    # ---------------- Route 26: Trận Binh (bút) ----------------
    # Quang Minh Bút Pháp: chính xác +100 → +300 điểm, tốc đánh +1 → +20 điểm; đổi đòn thường thành đòn xuyên (lõi chưa có) nên bỏ +10% công gán bừa
    1084: {'buff': {'AccP': 0.6, 'Haste': 0.2}, 'lo': {'buff': {'AccP': 0.2, 'Haste': 0.01}},
           'why': 'chính xác +100 → +300 điểm, tốc đánh +1 → +20 điểm [ước lượng 1 điểm = 1%]; bỏ +10% công gán cho phần đổi đòn thường'},
    # Huyền Thủy Trận: "Tỷ lệ phòng ngự nội ngoại công giảm 4%" → 16%; bản sinh quy dạng điểm về 15% cố định
    1087: {'debuff': {'DefP': -0.16}, 'lo': {'debuff': {'DefP': -0.04}},
           'why': 'tỉ lệ phòng ngự giảm 4% → 16% theo mô tả, thay 15% cố định'},
    # Phong Binh Lệnh: điểm huyệt một mục tiêu (Type 2, không đạn), khóa chiêu 2 giây
    1088: {'radius': 0.5, 'why': 'điểm huyệt một mục tiêu, không phải vùng'},
    # Tấn Ảnh Lệnh (tiện ích): ẩn thân kèm vô địch tạm thời 4 giây (cấp 1) tới 10 giây (cấp 7), hồi chiêu 120 giây; lõi chưa có ẩn
    # thân, vô địch nên quy về giảm sát thương nhận ở trần 70% của lõi; dùng chiêu không làm mất hiệu quả như JX2
    1090: {'kind': 'buff', 'range': 0, 'radius': 0, 'cast': 0.5, 'buff': {'Dr': 0.7}, 'buff_dur': 10, 'lo': {'buff_dur': 4},
           'why': 'ẩn thân, vô địch 4 → 10 giây: quy về giảm 70% sát thương nhận (trần của lõi), chưa mất khi ra chiêu'},
    # Ngũ Linh Quy Nguyên (tiện ích): mọi thuộc tính +20 → +50 điểm trong 300 giây; lõi không có buff điểm thuộc tính
    1095: {'kind': 'buff', 'range': 0, 'radius': 0, 'cast': 1.5, 'buff': {'AtkP': 0.1, 'DefP': 0.1}, 'buff_dur': 300,
           'lo': {'buff': {'AtkP': 0.04, 'DefP': 0.04}},
           'why': 'mọi thuộc tính +20 → +50 điểm trong 300 giây: quy về công, phòng thủ +4% → +10% [ước lượng]'},
    # Quang Minh Ngũ Hành Trận (sát khí): đứng bày trận 5 giây, mỗi giây đánh kẻ thù xung quanh; bản thân tăng né tránh 200 → 580 điểm
    1096: {'kind': 'nova', 'stance': {'Dodge': 0.2}, 'stance_dur': 5, 'lo': {'coef': 7.5, 'stance': {'Dodge': 0.1}},
           'why': 'mỗi giây đánh kẻ thù xung quanh trong 5 giây; né tránh +200 → +580 điểm cho bản thân trong lúc bày trận'},

    # ---------------- Route 27: Huyết Nhân (trảo) ----------------
    # Hàn Băng Tâm Pháp: state_burst_enhance_rate là tốc độ thi triển, bản sinh đọc nhầm thành chí mạng
    1131: {'passive': ({'atkP': 0.025, 'hpP': 0.01, 'haste': 0.02, 'hpRegenP': 0.001, 'mpRegen': 0.3},
                       {'atkP': 0.25, 'hpP': 0.1, 'haste': 0.04, 'hpRegenP': 0.006, 'mpRegen': 1.5}),
           'why': 'tốc độ thi triển võ công tăng (hệ số c 2 → 4, theo thân pháp): tốc đánh, không phải chí mạng'},
    # Hủ Thương ấn: ấn lên một mục tiêu, mỗi giây 50 → 250 điểm (× 3/800) trong 5 giây; bỏ trần 0,6
    1133: {'radius': 0.5, 'debuff': {'Dps': 0.94}, 'lo': {'debuff': {'Dps': 0.188}},
           'why': 'ấn ký lên một mục tiêu; sát thương mỗi giây z 50 → 250, bỏ trần 0,6 (kích khi chảy máu chưa có, gây thẳng)'},
    # Thanh Dực Bộ Pháp: khinh công nhảy tới vị trí chỉ định, không gây sát thương (bản sinh gán tạm 1,2 → 1,6)
    1134: {'coef': 0, 'why': 'khinh công thuần, nhảy tới vị trí chỉ định, không có sát thương'},
    # Hàn Băng Huyết Chướng (tiện ích): mất máu thì hồi máu; giá trị mã hóa 300 → 1000 không rõ đơn vị nên chưa quy đổi (xem báo cáo)
    # Hấp Huyết ấn: đánh trúng hồi 100 → 600 điểm sinh lực (state_npc_event_2_magic, 16 bit cao); lõi có hút máu theo phần trăm
    1136: {'passive': ({'leech': 0.02}, {'leech': 0.05}),
           'why': 'đánh trúng hồi 100 → 600 điểm sinh lực: quy về hút máu 2% → 5% sát thương [ước lượng]'},
    # Hàn Huyết ấn: tê liệt luôn dính (p = 100%), chỉ khóa võ công mới 50% ở cấp 1; một mục tiêu
    1137: {'radius': 0.5, 'debuff': {'Stun': True},
           'why': 'tê liệt 3 giây luôn dính (50% chỉ là khóa võ công cấp 1); một mục tiêu'},
    # Thích Cốt ấn: "Tăng tất cả võ công trên lực công của NPC đối địch 40%" → 100%; giảm công kẻ địch 3% → 15% mỗi đòn chưa có
    1138: {'passive': ({'npcP': 0.4}, {'npcP': 1.0}), 'procs': [{'Kind': 'atkdown', 'Id': 'jx1138', 'V': 0.15, 'Chance': 1, 'Dur': 3}],
           'why': 'sát thương lên NPC +40% → +100%, không áp lên đấu thủ lôi đài (chủ dự án 22/12/2026); mỗi đòn giảm công kẻ địch 15% trong 3 giây (mức cấp cao nhất, thời gian ước lượng)'},
    # Truy Hồn ấn: ấn lên một mục tiêu; xác suất dính 50% ở cấp 1 lên 100% ở cấp 7, lõi không tăng được xác suất theo cấp nên bỏ
    1139: {'radius': 0.5, 'debuff': {'Dps': 0.3}, 'lo': {'debuff': {'Dps': 0.12}},
           'why': 'ấn ký một mục tiêu; xác suất 50% → 100%: Hi không mang Chance nên cấp cao nhất vẫn 50%, bỏ xác suất'},
    # Vẫn Thương ấn: ấn ký lên một mục tiêu
    1143: {'radius': 0.5, 'why': 'ấn ký lên một mục tiêu, không phải vùng'},
    # Thí Cảnh Trảo: "có tỉ lệ nhất định khiến kẻ thù chịu sát thương gấp đôi" 1 giây; chủ dự án chốt 30% (22/12/2026). Lõi chỉ có một
    # xác suất cho cả hiệu ứng xấu nên phần mất máu cũng theo 30%
    1140: {'debuff': {'Dps': 0.1, 'Dr': -1, 'Chance': 0.3}, 'debuff_dur': 1, 'why': '30% chịu sát thương gấp đôi trong 1 giây'},
}
