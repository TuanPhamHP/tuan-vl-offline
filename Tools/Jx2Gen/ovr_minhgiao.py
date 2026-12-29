# Chỉnh tay chiêu Minh Giáo (route 25 Thánh Chiến, 26 Trận Binh, 27 Huyết Nhân), rà soát 22/12/2026, sửa theo đối chiếu script server JX2
# chủ dự án duyệt 24/12/2026 (nhóm E).
# gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung: khóa là id chiêu JX2, giá trị ghi đè trường của to_game ở cấp cao
# nhất, 'lo' ghi đè riêng cấp 1, 'passive' là ({khóa: cấp 1}, {khóa: cấp cao nhất}) của chiêu bị động, 'lvtab' là trị số từng cấp,
# 'why' là lý do (dẫn mô tả JX2). Số ghi "quy đổi" là chỗ lõi chưa có cơ chế JX2 tương ứng.
# Bỏ chỉnh tay (bộ sinh tự đọc script server, 24/12/2026): Sí Diệm Kích 1057 (chính xác 0,6 → 1,2 × Sức mạnh, lực đao 20 → 80 điểm;
# trước cộng thêm 12% → 24% chính xác thành tính hai lần), Hàn Băng Tâm Pháp 1131 (bỏ +2,5% → 25% lực đánh không có gốc JX2; tốc thi
# triển 0,02 → 0,04 vẫn là quy đổi số cố định vì lõi chưa có tốc ra đòn theo Thân pháp)

# Miễn dịch trạng thái xấu lúc vận chiêu sát khí (state_immune của script server, phần trăm theo cấp 1 tới 20): kháng choáng, định thân,
# đánh lui, giảm làm chậm cùng mức (Buff.CcStun, CcRoot, CcKnock, CcSlow; lõi kẹp ở Attrs.CAPS.CcRes)
IMMUNE = [0.2, 0.23, 0.26, 0.3, 0.33, 0.36, 0.4, 0.43, 0.46, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95, 1.0]
CC = ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')


def immune(v):
    return {k: v for k in CC}


OVR = {
    # ---------------- Route 25: Thánh Chiến (đao) ----------------
    # Kim Lô Hộ Thể: "điểm phòng thủ ngoại công tăng 20(b)%" (cấp 1) tới 60(b)% (cấp 9) là 20% tới 60% Gân cốt; chiêu sinh là tâm pháp
    # bị động, bộ sinh đọc thẳng thành PassiveK pdef.thechat (24/12/2026), không còn chỉnh tay
    # Liệt Dượng Trảm: nhịp 2 nhân K theo cấp cao nhất (364/197); ở cấp 1 hai thức là 115% và 138%, tổng 3,8 chứ không phải 4,9
    1056: {'coef': 2.955, 'lo': {'coef': 1.332},
           'why': 'cấp 1 hai thức 115% + 138%: hạ hệ số nhịp đầu để tổng khớp JX2 (nhịp 2 dùng chung K của cấp cao nhất)'},
    # Thiên Kiếp Phần: chiêu một mục tiêu (Type 2, không đạn), không có đòn trực tiếp, chỉ gắn bỏng mỗi giây 19% → 87% lực đánh trong
    # 5 giây (state_lost_life_per18, số server từng cấp). Trước nhân thêm 1,5 như quy đổi độc cũ nên mạnh hơn JX2 50%
    1058: {'radius': 0.5, 'debuff': {'Dps': 0.87}, 'lo': {'debuff': {'Dps': 0.19}},
           'lvtab': {'Debuff.Dps': [0.19, 0.28, 0.38, 0.48, 0.57, 0.67, 0.77, 0.87]},
           'why': 'một mục tiêu; bỏng mỗi giây đúng 19% → 87% lực đánh trong 5 giây như script server (bỏ nhân 1,5)'},
    # Chích Phong Tuyền: "Xoay nhanh tạo Hỏa Toàn Phong đánh bay kẻ thù xung quanh", 5 nhát, nhát cuối đẩy lùi
    1061: {'kind': 'nova', 'radius': 1.5, 'lo': {'coef': 1.2},
           'why': 'xoay quanh thân đánh kẻ thù xung quanh (bản sinh nổ ở điểm nhắm cách 7 ô)'},
    # Bá Hoàng Đoạn: "tấn công tất cả kẻ thù trước mặt theo đường thẳng": dung nham xuyên thấu
    1062: {'pierce': True, 'why': 'dung nham đánh mọi kẻ thù trên đường thẳng: xuyên thấu'},
    # Bạo Sát Kình: bản thân giảm tỉ lệ phòng ngự 5% → 23% trong 5 giây (chiêu con 1081). Phần giảm phòng địch cộng thêm 0,1 × Linh hoạt
    # phần trăm chưa có (lõi chưa có hệ số tiềm năng cho hiệu ứng xấu)
    # Chiêu con 1081 là state_*_parmor_per_dec cả ngoại lẫn nội: phần trăm điểm phòng đúng loại (Buff.PdefP, MdefP; co-che-lech-29-12.md
    # mục 5, trước DefP)
    1065: {'stance': {'PdefP': -0.23, 'MdefP': -0.23}, 'stance_dur': 5, 'lo': {'stance': {'PdefP': -0.05, 'MdefP': -0.05}},
           'why': 'tự giảm phòng ngự 5% → 23% trong 5 giây khi ra chiêu (chiêu con 1081)'},
    # Càn Khôn Đại Na Di (sát khí): đứng vận 5 giây, mỗi giây chém kẻ thù xung quanh, không phải nổ ở điểm nhắm. JX2 không có phần theo
    # lực đánh: đánh NPC đúng 2.000 → 5.800 điểm mỗi luồng (FlatNpc bộ sinh đọc), đánh người 16% → 35% sinh lực tối đa (lõi chưa có), nên
    # Coef 0 (trước hệ số cấp 1 chỉnh tay 7,5 thành Coef 5 giả mỗi nhịp; bỏ chỉnh tay thì bộ sinh tạm đặt 1). Bản thân miễn dịch trạng
    # thái xấu 20% → 100% trong 5 giây
    1066: {'kind': 'nova', 'radius': 3.07, 'coef': 0, 'raw': True, 'stance': immune(1.0), 'stance_dur': 5,
           'lo': {'coef': 0, 'debuff': {'Slow': 0.2, 'Chance': 0.5}, 'stance': immune(0.2)},
           'lvtab': {'Buff.' + k: IMMUNE for k in CC},
           'why': 'mỗi giây đánh kẻ thù quanh thân trong 5 giây; quái chỉ nhận 2.000 → 5.800 điểm mỗi nhịp như JX2 (bỏ Coef 5 giả); miễn dịch trạng thái 20% → 100% khi vận'},

    # ---------------- Route 26: Trận Binh (bút) ----------------
    # Quang Minh Bút Pháp: đổi đòn thường thành chiêu 1118 (Buff.Basic, bộ sinh đọc), chính xác +100 → +300 điểm, tốc đánh 0,01 → 0,2 ×
    # Thân pháp điểm. Lõi chưa có tốc đánh theo Thân pháp nên tốc đánh giữ quy đổi 1% → 20% (ứng với 100 Thân pháp), theo mốc từng cấp
    # của script server (hệ số c 1, 3, 5, 8, 10, 12, 15, 17, 20)
    1084: {'buff': {'Acc': 300}, 'lo': {'buff': {'Acc': 100}}, 'ups': [{'buff': {'_dur': 300}}],
           'why': 'chính xác +100 → +300 điểm; tốc đánh theo Thân pháp 0,01% → 0,2% mỗi điểm (BuffK haste.phanxa); đòn thường thành Quang Minh Bút Pháp Thường (Buff.Basic); tầng 2 (chiêu 1097) kéo dài 300 giây thay 180'},
    # Huyền Thủy Trận: "Tỷ lệ phòng ngự nội ngoại công giảm 4%" → 16%; bản sinh quy dạng điểm về 15% cố định. Tỉ lệ phòng đúng loại
    # (state_*_parmor_poi_dec: Debuff.PdefR, MdefR; co-che-lech-29-12.md mục 5, trước DefP)
    1087: {'debuff': {'PdefR': -0.16, 'MdefR': -0.16}, 'lo': {'debuff': {'PdefR': -0.04, 'MdefR': -0.04}},
           'why': 'tỉ lệ phòng ngự giảm 4% → 16% theo mô tả, thay 15% cố định'},
    # Phong Binh Lệnh: điểm huyệt một mục tiêu (Type 2, không đạn), khóa chiêu 2 giây
    1088: {'radius': 0.5, 'why': 'điểm huyệt một mục tiêu, không phải vùng'},
    # Tấn Ảnh Lệnh (tiện ích): ẩn thân kèm vô địch tạm thời 4 giây (cấp 1) tới 10 giây (cấp 7), hồi chiêu 120 giây; lõi chưa có ẩn
    # thân, vô địch nên quy về giảm sát thương nhận ở trần 70% của lõi; dùng chiêu không làm mất hiệu quả như JX2
    1090: {'kind': 'buff', 'range': 0, 'radius': 0, 'cast': 0.5, 'buff': {'Dr': 0.7}, 'buff_dur': 10, 'lo': {'buff_dur': 4},
           'why': 'ẩn thân, vô địch 4 → 10 giây: quy về giảm 70% sát thương nhận (trần của lõi), chưa mất khi ra chiêu'},
    # Ngũ Linh Quy Nguyên (tiện ích): mọi thuộc tính +20 → +50 điểm trong 300 giây; lõi không có buff điểm thuộc tính
    1095: {'kind': 'buff', 'range': 0, 'radius': 0, 'buff': {'AtkP': 0.1, 'DefP': 0.1}, 'buff_dur': 300,
           'lo': {'buff': {'AtkP': 0.04, 'DefP': 0.04}},
           'why': 'mọi thuộc tính +20 → +50 điểm trong 300 giây: quy về công, phòng thủ +4% → +10% [ước lượng]'},
    # Quang Minh Ngũ Hành Trận (sát khí): đứng bày trận 5 giây, mỗi giây đánh kẻ thù xung quanh. Như Càn Khôn Đại Na Di: quái chỉ nhận
    # 2.000 → 5.800 điểm mỗi luồng, Coef 0 (bỏ hệ số cấp 1 chỉnh tay 7,5); chiêu nối 1111 tăng né tránh 200 → 580 điểm (lõi chưa có điểm
    # né tránh trong tăng sức nên giữ quy đổi 10% → 20%), chiêu nối 1215 miễn dịch trạng thái xấu 20% → 100% trong 5 giây
    1096: {'kind': 'nova', 'coef': 0, 'raw': True, 'stance': dict(immune(1.0), Dodge=0.2), 'stance_dur': 5,
           'lo': {'coef': 0, 'stance': dict(immune(0.2), Dodge=0.1)},
           'lvtab': {'Buff.' + k: IMMUNE for k in CC},
           'why': 'mỗi giây đánh kẻ thù quanh thân trong 5 giây; quái chỉ nhận 2.000 → 5.800 điểm mỗi nhịp như JX2 (bỏ Coef 5 giả); miễn dịch trạng thái 20% → 100%, né tránh +200 → +580 điểm quy về 10% → 20% trong lúc bày trận'},
    # Phụ Kỳ Lệnh (mật tịch, bảng OVR chung giữ phần phòng thủ khi máu thấp): hồi chiêu, nội lực theo mốc từng cấp của script server
    # (skill_cast_interval 2160 → 1440 khung rồi 1080 ở cấp 10; nội lực 80 → 35 rồi 25), trước nội suy thẳng 120 → 60 giây
    # Phụ Kỳ Lệnh (vòng 4 lô 10): ngoài cờ 3 phút phòng thủ khi máu thấp, tung một lần là đeo trận kỳ sau lưng tới hết phiên; cờ đổi theo trận
    # vừa lập (chủ dự án chốt 24/12/2026, JX2 chọn bằng lệnh 1261 → 1265): Kim Tỏa, Huyền Thủy, Bàn Mộc, Nghiệp Hỏa, Thổ Lao Trận ứng với cờ
    # Phụ Kỳ 1119 → 1123, cứ 2 giây tỏa hào quang cấp bằng cấp trận cho mình và đồng đội trong 6 ô (bán kính ước lượng)
    1203: {'lvtab': {'Cd': [120, 115, 110, 105, 100, 95, 90, 85, 80, 60], 'Mp': [80, 74, 68, 63, 57, 51, 46, 40, 35, 25]},
           'flags': {1085: 1119, 1087: 1120, 1089: 1121, 1092: 1122, 1093: 1123},
           'note': 'Trận kỳ đeo sau lưng đổi theo trận vừa lập (Kim Tỏa, Huyền Thủy, Bàn Mộc, Nghiệp Hỏa, Thổ Lao), JX2 chọn cờ bằng lệnh riêng.',
           'why': 'cờ 3 phút: máu dưới 5–25% thì phòng thủ +35–50% (script 负旗令(子).lua); đeo trận kỳ theo trận vừa lập, tỏa hào quang cho đồng đội; hồi chiêu 120 → 80 giây rồi 60 ở cấp 10, nội lực 80 → 35 rồi 25 theo script server'},
    # Năm cờ Phụ Kỳ (chiêu ẩn, số script server theo cấp trận): Kim Tỏa lực công +1% → 7%; Huyền Thủy hồi 1% → 5% sinh lực mỗi 10 giây;
    # Bàn Mộc 3% → 15% miễn tiêu hao nội lực (quy về giảm tiêu hao); Nghiệp Hỏa tốc đánh, tốc thi triển +1% → 5%; Thổ Lao 3% → 9% nhận nửa
    # sát thương. Phần theo tiềm năng (a) bộ sinh đọc thành BuffK
    1119: {'kind': 'buff', 'buff': {'AtkP': 0.07}, 'lo': {'buff': {'AtkP': 0.01}}, 'buff_dur': 2, 'why': 'cờ Kim Tỏa: lực công +1% → 7%'},
    1120: {'kind': 'buff', 'buff': {'HpRegenP': 0.005}, 'lo': {'buff': {'HpRegenP': 0.001}}, 'buff_dur': 2,
           'lvtab': {'Buff.HpRegenP': [0.001, 0.001, 0.002, 0.002, 0.003, 0.004, 0.005]}, 'why': 'cờ Huyền Thủy: hồi 1% → 5% sinh lực mỗi 10 giây'},
    1121: {'kind': 'buff', 'buff': {'ManaCost': 0.15}, 'lo': {'buff': {'ManaCost': 0.03}}, 'buff_dur': 2, 'why': 'cờ Bàn Mộc: 3% → 15% miễn tiêu hao nội lực'},
    1122: {'kind': 'buff', 'buff': {'Haste': 0.05, 'Burst': 0.05}, 'lo': {'buff': {'Haste': 0.01, 'Burst': 0.01}}, 'buff_dur': 2,
           'lvtab': {'Buff.Haste': [0.01, 0.01, 0.02, 0.02, 0.03, 0.04, 0.05], 'Buff.Burst': [0.01, 0.01, 0.02, 0.02, 0.03, 0.04, 0.05]},
           'why': 'cờ Nghiệp Hỏa: tốc đánh (đòn thường) và tốc thi triển (chiêu) +1% → 5%'},
    1123: {'kind': 'buff', 'buff': {'HalfDmg': 0.09}, 'lo': {'buff': {'HalfDmg': 0.03}}, 'buff_dur': 2, 'why': 'cờ Thổ Lao: 3% → 9% nhận nửa sát thương'},

    # ---------------- Route 27: Huyết Nhân (trảo) ----------------
    # Hủ Thương ấn: ấn lên một mục tiêu, mỗi giây 50 → 250 điểm cộng 0,65 → 2 × Gân cốt, 1,75 → 3,5 × Thân pháp trong 5 giây. Phần theo
    # tiềm năng bộ sinh đọc đúng JX2 (DpsK). Ấn nằm chờ 15 giây trên mục tiêu, mục tiêu bị chảy máu (Thí Cảnh Trảo, Đoạn Cốt Trảo, Cuồng
    # Phong Trảo) thì ấn phát chiêu con 1288: mất 50 → 250 điểm mỗi giây (Buff.DpsFlat) cộng phần tiềm năng trong 5 giây (Buff.Wound)
    1133: {'radius': 0.5, 'debuff': {'Wound': {'DpsFlat': 250, '_dur': 5}}, 'lo': {'debuff': {'Wound': {'DpsFlat': 50, '_dur': 5}}},
           'why': 'ấn ký lên một mục tiêu, chờ 15 giây; mục tiêu bị chảy máu thì ấn phát: 50 → 250 điểm mỗi giây trong 5 giây cộng phần theo Gân cốt, Thân pháp đúng JX2'},
    # Thanh Dực Bộ Pháp: khinh công nhảy tới vị trí chỉ định, không gây sát thương (bản sinh gán tạm 1,2 → 1,6)
    1134: {'coef': 0, 'why': 'khinh công thuần, nhảy tới vị trí chỉ định, không có sát thương'},
    # Hàn Băng Huyết Chướng (tiện ích): mất máu thì hồi máu; giá trị mã hóa 300 → 1000 không rõ đơn vị nên chưa quy đổi (xem báo cáo)
    # Hấp Huyết ấn: đánh trúng hồi 100 → 600 điểm sinh lực (state_npc_event_2_magic, 16 bit cao); lõi có hút máu theo phần trăm
    1136: {'passive': ({'leech': 0.02}, {'leech': 0.05}),
           'why': 'đánh trúng hồi 100 → 600 điểm sinh lực: quy về hút máu 2% → 5% sát thương [ước lượng]'},
    # Hàn Huyết ấn: tê liệt, khóa võ công 3 giây, một mục tiêu; script server đặt cùng xác suất 50% (cấp 1) → 100% (cấp 6) cho cả tê liệt
    # (mô tả client chỉ ghi ở dòng khóa võ công nên trước để luôn dính); tê liệt mang Buff.Palsy (state_paralysis, 30/12/2026)
    1137: {'radius': 0.5, 'debuff': {'Stun': True, 'Palsy': True, 'Silence': True, 'Chance': 1}, 'lo': {'debuff': {'Stun': True, 'Palsy': True, 'Silence': True, 'Chance': 0.5}},
           'why': 'tê liệt 3 giây xác suất 50% → 100% theo cấp như script server; một mục tiêu'},
    # Thích Cốt ấn: "Tăng tất cả võ công trên lực công của NPC đối địch 40%" → 100%; mỗi đòn giảm công kẻ địch 3% → 15% trong 90 khung
    # (5 giây, special_state_config dòng 11; 16 bit cao của state_npc_event_2_magic), đúng từng cấp (ProcLine.VLv)
    1138: {'passive': ({'npcP': 0.4}, {'npcP': 1.0}),
           'procs': [{'Kind': 'atkdown', 'Id': 'jx1138', 'V': 0.15, 'VLv': [0.03, 0.05, 0.07, 0.09, 0.11, 0.13, 0.15], 'Chance': 1, 'Dur': 5}],
           'why': 'sát thương lên NPC +40% → +100%, không áp lên đấu thủ lôi đài (chủ dự án 22/12/2026); mỗi đòn giảm công kẻ địch 3% → 15% theo cấp trong 5 giây'},
    # Truy Hồn ấn: ấn lên một mục tiêu; xác suất dính 50% (cấp 1) → 100% (cấp 7) theo mốc server 50, 58, 66, 75, 83, 91, 100. Mục tiêu
    # mất 4% → 10% sinh lực tối đa mỗi giây khi di chuyển (Buff.DpsHpP, MoveOnly)
    1139: {'radius': 0.5, 'debuff': {'DpsHpP': 0.1, 'MoveOnly': True, 'Chance': 1}, 'lo': {'debuff': {'DpsHpP': 0.04, 'MoveOnly': True, 'Chance': 0.5}},
           'lvtab': {'Debuff.Chance': [0.5, 0.58, 0.66, 0.75, 0.83, 0.91, 1.0]},
           'why': 'ấn ký một mục tiêu, xác suất 50% → 100% theo cấp như script server; mục tiêu mất 4% → 10% sinh lực tối đa mỗi giây khi di chuyển'},
    # Vẫn Thương ấn (vòng 4 lô 8): ấn ký lên một mục tiêu, chờ 10 giây; mục tiêu bị chảy máu thì ấn phát chiêu con 1163: mất 4% → 10% sinh
    # lực tối đa cộng 0,01% mỗi điểm Gân cốt (Buff.HitHpPct, boss nhận Skills.BOSS_HPP phần), giảm tốc ra đòn 13% → 25% cộng 0,04% mỗi điểm Thân
    # pháp trong 5 giây. Không có đòn trực tiếp (trước quy về 100% → 250% lực đánh)
    1143: {'radius': 0.5, 'coef': 0, 'raw': True, 'lo': {'coef': 0, 'debuff': {'Wound': {'AtkSlow': 0.13, 'HitHpPct': 0.04, '_dur': 5}}},
           'debuff': {'Wound': {'AtkSlow': 0.25, 'HitHpPct': 0.1, '_dur': 5}}, 'debuff_dur': 10,
           'debuff_k': {'AtkSlow.phanxa': 0.0004, 'HitHpPct.thechat': 0.0001},
           'why': 'ấn ký lên một mục tiêu, chờ 10 giây; bị chảy máu thì ấn phát: mất 4% → 10% sinh lực tối đa, giảm tốc ra đòn 13% → 25% trong 5 giây'},
    # Thí Cảnh Trảo: "có tỉ lệ nhất định khiến kẻ thù chịu sát thương gấp đôi" 1 giây; chủ dự án chốt 30% (22/12/2026, giữ khi đối chiếu
    # 24/12/2026 dù script server ghi 30 → 100). Chảy máu luôn dính (Buff.Bleed, kích ấn Hủ Thương), phần gấp đôi có xác suất riêng 30%
    1140: {'debuff': {'Bleed': True}, 'debuff2': {'Dr': -1, 'Chance': 0.3}, 'debuff_dur': 1, 'why': 'chảy máu 1 giây; 30% chịu sát thương gấp đôi trong 1 giây'},
}
