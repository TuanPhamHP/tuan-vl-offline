# Bảng chỉnh tay chiêu Đường Môn (route 6 Ám Khí, route 31 Nhậm Hiệp) và Ngũ Độc (route 20 Tà Hiệp, route 21 Cổ Sư), rà soát 22/12/2026.
# gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung: khóa là id chiêu JX2, giá trị ghi đè trường của jx2skill.to_game ở cấp cao
# nhất ('lo' là phần riêng cấp 1, 'passive' là bị động (cấp 1, cấp cao nhất), 'why' là lý do dẫn mô tả client JX2). Số nào ghi "ước lượng"
# là dữ liệu JX2 không cho thẳng.
OVR = {
    # ---------------- Route 6 Đường Môn Ám Khí ----------------
    # Đoạt Phách Phiên: hôn mê 4–6 giây, "trong trạng thái hôn mê giảm phòng ngự 25%" (cấp 1 để trống, cấp 6 z=25)
    69: {'debuff': {'Stun': True, 'DefP': -0.25}, 'lo': {'debuff': {'Stun': True, 'DefP': 0}},
         'why': 'hôn mê kèm giảm 25% phòng thủ khi đang hôn mê (mô tả: cấp 1 để trống, cấp 6 là 25%)'},
    # Mãn Thiên Hoa Vũ: 9–15 châm rơi ngẫu nhiên (MisslesForm 4) quanh điểm nhắm, mỗi châm vùng 5 đơn vị (khoảng 0,67 ô), "đánh diện rộng".
    # Mô hình chung cho mọi châm trúng một mục tiêu và bán kính chỉ 0,8 ô; ở đây trải vùng 2 ô (ước lượng theo skill_param1/2 = 6) và
    # mỗi mục tiêu ăn khoảng một phần ba số châm (cùng quy ước "một phần ba số viên" của mô hình cho hình thế ngẫu nhiên), nên hệ số mỗi
    # nhịp bằng một phần ba của 344% × 1,5 (cấp 1: 181%)
    73: {'radius': 2.0, 'coef': 1.72, 'lo': {'coef': 0.905},
         'why': 'mưa châm rơi ngẫu nhiên vùng rộng: bán kính 2 ô (ước lượng), mỗi mục tiêu ăn khoảng 1/3 số châm nên hệ số mỗi nhịp bằng 1/3 sát thương một châm'},
    # Hấp Tinh Trận: cơ quan bay missle_life_time 110 khung (6 giây) ở cấp 1, 218 khung (12 giây) ở cấp 20; mỗi 2 giây một loạt châm
    74: {'lo': {'ticks': 3}, 'why': 'cơ quan bay 6 giây ở cấp 1 (3 loạt châm), 12 giây ở cấp 20 (6 loạt)'},

    # ---------------- Route 31 Đường Môn Nhậm Hiệp ----------------
    # Mị ảnh Tâm Pháp: state_life_max_point_add bằng 0 từ cấp 1 tới cấp 10 (chỉ có giá trị ở cấp 11–20, vượt MaxLevel 10), nên bỏ hpP
    1872: {'passive': ({'atkP': 0.25, 'hpRegenP': 0.001, 'dodgeP': 0.2}, {'atkP': 0.25, 'hpRegenP': 0.006, 'dodgeP': 0.2}),
           'why': 'bỏ +20% sinh lực: sinh lực cộng thêm chỉ có ở cấp 11–20, vượt cấp tối đa 10 của tâm pháp'},
    # Linh Tê Truy Mệnh: phi đao đuổi theo một mục tiêu (đạn MoveKind 3, bay chậm 16, sống 7 giây), không xuyên
    1874: {'pierce': None, 'why': 'phi đao truy kích một mục tiêu (đạn đuổi), không xuyên qua nhiều kẻ địch'},
    # Sát ý: "Thọ thương giảm 70%" (state_fast_recovery) là rút ngắn động tác bị đánh, không phải hồi máu; thiếu "Ngoại kích +5→10%"
    # (state_p_attack_percent_add chỉ ghi e, m theo linh hoạt: lấy e làm mức, ước lượng)
    1875: {'buff': {'Acc': 200, 'AtkP': 0.1}, 'lo': {'buff': {'Acc': 100, 'AtkP': 0.05}},
           'why': 'bỏ hồi máu gán nhầm từ "thọ thương giảm"; thêm ngoại kích +5% → +10% (ước lượng theo hệ số e); chính xác đúng 100 → 200 điểm; '
                  'điểm phòng nội ngoại công 35% Linh hoạt đọc thành BuffK, bỏ mức 15% gán cứng'},
    # Hỗn Độn Đấu Phách: giải trừ trạng thái xấu, miễn khống chế, tốc chạy +30% → +100%, "giảm mạnh sát thương phải chịu" 6 giây, hồi 35
    # giây. Mô hình xếp nhầm vào tiện ích vì có damage_dispell_type; gen_skills.py hiện bỏ qua OVR với chiêu tiện ích, mục này chờ
    # người giao cho phép đổi loại (xem báo cáo). Giảm sát thương 50% là ước lượng (state_destiny_armor_point_add e=50 m=400)
    1879: {'kind': 'buff', 'buff': {'Speed': 1.0, 'Dr': 0.5}, 'buff_dur': 6, 'lo': {'buff': {'Speed': 0.3, 'Dr': 0.5}},
           'why': 'thế thân 6 giây: tốc chạy +30% → +100%, giảm mạnh sát thương nhận (50%, ước lượng); giải trừ, miễn khống chế chưa có'},
    # Yên Vũ Mê Li: "xoay nhanh và phóng phi đao vào mục tiêu ngẫu nhiên xung quanh", mỗi nhát (chiêu con 1821, cách 7 khung) đánh
    # quanh thân, thi triển 3 giây; mô hình đặt thành nổ tại điểm nhắm bán kính 1,47 ô. Bán kính 4 ô là ước lượng (UseRange 600, mỗi
    # nhát vùng 17 đơn vị khoảng 2,3 ô)
    1882: {'kind': 'nova', 'radius': 4.0, 'coef': 3.75, 'lo': {'coef': 1.86},
           'why': 'xoay người phóng phi đao vào kẻ địch quanh mình trong 3 giây: 6 nhịp quanh thân, bán kính 4 ô (ước lượng)'},
    # Thiên ảnh tuyệt sát: 5 giây, mỗi nửa giây đánh 3 kẻ địch ngẫu nhiên quanh thân (đạn ngẫu nhiên, mỗi nhát vùng 11 đơn vị);
    # bán kính 1,5 ô quá hẹp cho "sát thương kẻ địch xung quanh"; 3,5 ô là ước lượng
    1883: {'radius': 3.5, 'why': 'đánh kẻ địch ngẫu nhiên quanh thân: bán kính 3,5 ô (ước lượng)'},

    # ---------------- Route 20 Ngũ Độc Tà Hiệp ----------------
    # Ngũ Độc Đao Pháp: tốc đánh +20% → +45% (mô hình kẹp trần 30%)
    365: {'passive': ({'haste': 0.2}, {'haste': 0.45}), 'why': 'tốc đánh +20% → +45% như JX2 (bỏ trần 30% của mô hình bị động)'},
    # Tà Độc Công: chiêu lan tỏa (state_diffuse_skill_effect, chiêu 776) gắn khói độc lên cương thi 300 giây, kẻ địch quanh nó mỗi giây
    # trúng độc. Lõi chưa có cương thi thật: quy về vùng độc quanh thân 300 giây (bán kính 2 ô, ước lượng), mỗi giây áp độc. Hồi chiêu
    # thành 300 giây theo luật vùng bám người của gen_skills (một luồng khói như một cương thi)
    376: {'kind': 'nova', 'follow': True, 'radius': 2.0, 'ticks': 300, 'every': 1, 'cast': 1.5, 'impact': 0.5, 'coef': 0,
          'debuff': {'Dps': 0.225}, 'debuff_dur': 1.5, 'lo': {'debuff': {'Dps': 0.09}},
          'why': 'khói độc trên cương thi kéo dài 300 giây: vùng độc quanh thân 300 giây, mỗi giây trúng độc (trước chỉ một lần độc 1 giây)'},
    # Vô Thiên Ma Công (sát khí): gọi Tu La Quỷ Vương 10 giây (cấp 1) → 15 giây (cấp 20), mỗi giây chém một kẻ địch ngẫu nhiên, kẻ địch
    # quanh nó mất máu theo % mỗi giây. Thú nuôi của lõi (Cổ trùng 25 giây, công 0,9) không giống: quy về vùng quanh thân mỗi giây như
    # Vô Ảnh Ma Cổ 774; hệ số 2,4 mỗi nhịp lấy theo 774 (ước lượng, sát thương JX2 tính theo % sinh lực)
    775: {'kind': 'nova', 'follow': True, 'range': 7, 'radius': 4.0, 'ticks': 15, 'every': 1, 'coef': 2.4, 'cast': 1.5, 'impact': 0.6,
          'lo': {'ticks': 10, 'coef': 1.2},
          'why': 'Quỷ Vương tồn tại 10 → 15 giây, mỗi giây chém kẻ địch quanh: vùng quanh thân mỗi giây (hệ số theo Vô Ảnh Ma Cổ, ước lượng)'},

    # ---------------- Route 21 Ngũ Độc Cổ Sư ----------------
    # Phong Cổ: mất máu mỗi giây là chắc chắn (p=100%), chỉ chảy máu kèm theo mới là "xác suất nhất định"; lõi chỉ có một Chance cho cả
    # Buff nên bỏ Chance 0,7. Dps giữ trần 0,6 của mô hình (JX2: 0,675 → 2,07 mỗi giây, với quái gấp đôi)
    351: {'debuff': {'Dps': 0.6}, 'debuff_dur': 2, 'why': 'độc cắn mất máu chắc chắn trong 2 giây (bỏ xác suất 70% của hiệu ứng chảy máu phụ)'},
    # Độc Cổ, Huyết Cổ, Thi Cổ, Tâm Cổ: "Thả 1 cổ" lên một mục tiêu; mô hình cho bán kính 2,2 ô mặc định
    354: {'radius': 0.8, 'why': 'thả một con cổ lên một mục tiêu, không lan vùng'},
    356: {'radius': 0.8, 'why': 'thả một con cổ hút máu lên một mục tiêu, không lan vùng'},
    358: {'radius': 0.8, 'why': 'thả một con cổ lên một mục tiêu, không lan vùng'},
    # Tâm Cổ: mỗi giây 1,8% → 3,5% rơi vào trạng thái phụ ngẫu nhiên kéo dài 2 giây, cổ sống 90 → 60 giây. Bản sinh thành choáng 60 giây
    # với xác suất 30%; sửa thành choáng 2 giây, xác suất 30% (xấp xỉ một lần phát tác)
    360: {'radius': 0.8, 'debuff': {'Stun': True, 'Chance': 0.3}, 'debuff_dur': 2,
          'why': 'trạng thái phụ ngẫu nhiên chỉ kéo dài 2 giây (trước bị thành choáng 60 giây); một mục tiêu'},
    # Vạn Cổ Thực Thiên: đàn cổ bò chậm (tốc 4) tồn tại 30 giây (đạn sống 540 khung, sát thương mỗi 18 khung, vùng 16 đơn vị), ai chạm
    # mỗi giây mất máu. Mô hình bỏ qua vùng vì đạn có tốc độ, ra một lần độc 1 giây với xác suất 65% (của chảy máu phụ)
    361: {'ticks': 30, 'every': 1, 'coef': 0, 'debuff': {'Dps': 0.6}, 'debuff_dur': 1.5,
          'why': 'đàn cổ tồn tại 30 giây, mỗi giây làm mất máu kẻ địch trong vùng (trước chỉ một lần 1 giây, xác suất 65%)'},
    # Vô Ảnh Ma Cổ: ôn dịch mất máu kéo dài 5 giây ở cấp 1, 10 giây ở cấp 20 (chiêu con 558)
    774: {'lo': {'debuff_dur': 5}, 'why': 'Ma Cổ bay chậm 15 giây, mỗi giây đánh một kẻ địch quanh nó: vùng 15 nhịp; ôn dịch 5 giây ở cấp 1, 10 giây ở cấp 20'},
}
