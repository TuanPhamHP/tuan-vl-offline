# Chỉnh tay chiêu Thúy Yên (route 29 Vũ Tiên, route 30 Linh Nữ) sau khi rà mô tả client JX2 ngày 22/12/2026, sửa theo đối chiếu script
# server JX2 chủ dự án duyệt 24/12/2026 (nhóm C); gen_skills.py nạp đè lên bảng OVR. Hệ số chỉnh tay thang cũ quy theo X% × 1,5 + Z ×
# 3/800 như mô hình chung; 'raw': True là hệ số ghi thẳng thang JX2 (X% / 100).
#
# Vũ Tiên: vũ đạo JX2 (Type 10) là điệu múa duy trì quanh thân tới khi dừng, mỗi giây trừ nội lực (cost_mana_per_second), mỗi lúc một
# điệu, Đoạn Vân Quyết ngưng điệu đang múa. Lõi: SkillDef.Dance (vùng bám người, Drain nội lực mỗi giây), không niệm.
# Linh Nữ: mỗi chiêu là một đòn tiếng tiêu rồi Linh Điêu xông vào đánh nhiều nhát (imme_ask_pet_to_use_skill). Linh Điêu là thú nuôi
# thật (Game.Pet.cs); các nhát của nó là nhịp của cùng đòn sau nhịp PetFrom (cs), chỉ đánh khi Điêu còn sống và Điêu lao tới mục tiêu.
# Coef là một nhát của Điêu, nhát tiếng tiêu và nhát mạnh là hệ số K. PetFrom −1 là cả đòn do Điêu làm.
# Thời gian một điệu múa theo thời gian ra chiêu đo trong GameServer JX2 (~/personal/jx2-skill-timeline route-29; chủ dự án 23/12/2026:
# trước để vùng 600 giây "múa tới khi dừng" thì dùng một chiêu là múa mãi). Hết thời gian, hết nội lực, múa điệu khác hay Đoạn Vân
# Quyết thì điệu dừng
DANCE_DUR = {1167: 10, 1169: 5, 1171: 5, 1173: 5, 1176: 8}

# Miễn dịch trạng thái xấu của chiêu sát khí (state_immune, chiêu con 1250 của Cửu Vỹ Hoa Tiên Quyết; phần trăm theo cấp 1 tới 20):
# kháng choáng, định thân, đánh lui, giảm làm chậm cùng mức (Buff.CcStun, CcRoot, CcKnock, CcSlow)
IMMUNE = [0.2, 0.23, 0.26, 0.3, 0.33, 0.36, 0.4, 0.43, 0.46, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95, 1.0]
CC = ('CcStun', 'CcRoot', 'CcKnock', 'CcSlow')


def immune(v):
    return {k: v for k in CC}


def dance(sid, every, drain, why):
    return {'kind': 'nova', 'ticks': int(round(DANCE_DUR[sid] / every)), 'every': every, 'follow': True, 'cast': 0.5, 'impact': None,
            'cs': {'Dance': True, 'Drain': drain}, 'why': why}


OVR = {
    # ---------------- Vũ Tiên ----------------
    1165: {'passive': ({'mpRegen': 0.3}, {'mpRegen': 1.5}),
           'why': 'hồi nội lực khi ngồi thiền; bỏ +25% công đọc nhầm từ dòng nội thương'},
    # Khởi Vũ: state_cast_technique_rate 1% → 5% là xác suất xuất chiêu (lên tầng), không phải tốc ra chiêu; lõi chưa có khóa tâm pháp
    # cộng xác suất lên tầng nên tạm giữ tốc ra chiêu (xem báo cáo đối chiếu 24/12/2026)
    1166: {'passive': ({'tierP': 0.01}, {'tierP': 0.05}), 'why': 'tăng tỷ lệ xuất chiêu (lên tầng chiêu) 1% → 5%, cộng vào xác suất tầng 2 và tầng 3 (Stats.Tier2, Tier3); trạng thái Khởi Vũ làm điều kiện múa chưa có'},
    # Linh Miêu Vận: giảm chính xác kẻ địch đúng 30 → 150 điểm (state_attack_rate_point_reduce, Buff.Acc điểm JX2; trước quy 10% → 30%)
    # cộng 0,15 → 0,45 × Thân pháp (bộ sinh đọc thành SkillDef.DebuffK); phần đánh quái thêm 60% → 150% lực đánh (damage_life_monster) chưa có
    1167: dict(dance(1167, 0.5, 1, 'vũ đạo 10 giây, mỗi nửa giây một đợt, giảm chính xác kẻ địch quanh thân 30 → 150 điểm, trừ 1 nội lực mỗi giây'),
               debuff={'Acc': -150}, debuff_dur=5, lo={'debuff': {'Acc': -30}},
               # vòng 4 lô 18: tầng Hoa Gian Khinh Đạp (chiêu con 1184) thêm 5% giảm tỉ lệ chính xác (state_attack_rate_percent_reduce)
               ups=[{'name': 'Hoa Gian Khinh Đạp', 'k': 1, 'debuff': {'Acc': -150, 'AccP': -0.05}, 'dur': 5}],
               lvtab={'Ups.0.Debuff.Acc': [-30, -50, -70, -90, -110, -130, -150]}),
    1169: dance(1169, 1, 2, 'vũ đạo 5 giây, mỗi giây một đợt đánh lui, trừ 2 nội lực mỗi giây'),
    1171: dance(1171, 1, 3, 'vũ đạo 5 giây, mỗi giây một đợt giảm phòng thủ, trừ 3 nội lực mỗi giây'),
    1173: dance(1173, 1, 3, 'vũ đạo 5 giây, mỗi giây một đợt làm chậm, trừ 3 nội lực mỗi giây'),
    # Mộng Xà: giảm tốc đánh luôn dính, tê liệt có xác suất riêng 40% (cấp 1) → 100% (cấp 7) như script server (bộ sinh tách thành
    # SkillDef.Debuff2; trước cả hiệu ứng mang chung xác suất của tê liệt)
    1176: dance(1176, 1, 5, 'vũ đạo 8 giây, mỗi giây một đợt giảm tốc đánh luôn dính, tê liệt 40% → 100% xác suất riêng, trừ 5 nội lực mỗi giây'),
    # Thiên Hỏa Diễm Dương: tỉ lệ sát thương tối đa +4% → 8% (state_max_damage, mốc server 4, 4, 5, 6, 6, 7, 8) nâng mức trần của khoảng
    # lực đánh nên quy về lực đánh +2% → 4% (một nửa); trước bộ sinh gán +10% mọi cấp. Lõi chưa có điệu cổ vũ (múa 5 giây, trừ 3 nội lực
    # mỗi giây) nên vẫn là tăng sức tức thì
    # Thiên Hỏa Diễm Dương (vòng 4 lô 8): điệu cổ vũ múa 5 giây (SkillDef.DanceBuff: khóa người múa, trừ 3 nội lực mỗi giây), mỗi nhịp gắn tăng
    # sức 60 giây cho bản thân và đồng đội trong 3 ô: sát thương +20 → +80 điểm cộng 0,2 × Thân pháp, tốc đánh +10% → +40%, tỉ lệ sát thương
    # tối đa +4% → 8% cộng 0,01% mỗi điểm Thân pháp (Buff.MaxDmgP, trước quy về lực đánh +2% → 4%); tầng 2 thêm 10% chí mạng, tầng 3 thêm 15%
    # chí mạng và 5% bỏ qua phòng ngự (chiêu 1181, 1182 theo đề xuất đối chiếu)
    1174: {'cast': 0.5, 'radius': 3, 'ticks': 5, 'every': 1, 'cs': {'DanceBuff': True, 'Drain': 3},
           'buff': {'Dmg': 80, 'Haste': 0.4, 'MaxDmgP': 0.08}, 'lo': {'buff': {'Dmg': 20, 'Haste': 0.1, 'MaxDmgP': 0.04}, 'ticks': 5, 'every': 1},
           'lvtab': {'Buff.MaxDmgP': [0.04, 0.04, 0.05, 0.06, 0.06, 0.07, 0.08]},
           'ups': [{'buff': {'Crit': 0.1}}, {'buff': {'Crit': 0.15, 'Pen': 0.05}}],
           'why': 'điệu cổ vũ 5 giây, mỗi nhịp tăng sức 60 giây cho mình và đồng đội trong 3 ô: sát thương +20 → +80 điểm, tốc đánh +10% → +40%, tỉ lệ sát thương tối đa +4% → 8%'},
    1170: {'kind': 'buff', 'buff': {'Speed': 1.0}, 'buff_dur': 3, 'cast': 0.3, 'cs': {'Dance': True}, 'lo': {'buff': {'Speed': 0.5}},
           'why': 'ngưng mọi vũ đạo ngay rồi tăng tốc chạy 50% tới 100% trong 3 giây'},
    1175: {'coef': 0, 'why': 'nhảy tới chỗ chỉ định, không gây sát thương'},
    # Túy Mộng Ngâm (mật tịch, bảng OVR chung giữ phần ngủ 2 giây đã duyệt vòng 3): giãn cách đúng 60 giây (1080 khung) của JX2, trước
    # chỉnh tay 10 giây nên gần như luôn bật
    1194: {'cd': '__bo__', 'why': 'kẻ đánh trúng bị ngủ 5 giây (chủ dự án chốt 24/12/2026), bị đánh thì tỉnh, 10% mỗi cấp; hồi 5% sinh lực theo xác suất (duyệt vòng 3); giãn cách 60 giây như JX2'},
    # Loan Phụng Cửu Thiên (sát khí): vũ đạo 10 giây quanh thân. JX2 không có phần theo lực đánh: đánh NPC đúng 2.000 → 5.800 điểm mỗi
    # đợt (FlatNpc bộ sinh đọc), đánh người 5% → 20% sinh lực tối đa (lõi chưa có), nên Coef 0 (trước 100% lực đánh mỗi nhịp tự thêm)
    1196: {'cast': 0.5, 'impact': None, 'coef': 0, 'raw': True,
           'why': 'vũ đạo trấn phái 10 giây quanh thân, không niệm; quái chỉ nhận 2.000 → 5.800 điểm mỗi đợt như JX2 (bỏ 100% lực đánh tự thêm)'},
    # ---------------- Linh Nữ ----------------
    # Lạc Hoa Quyết (số script server): tiếng tiêu 145% mọi cấp, Điêu đột kích 4 nhát 72% + 14 → 102 + 0,36 × Linh hoạt (chiêu 1231), 2 nhát
    # mạnh 72% + 0 → 262 + 0,72 × Linh hoạt (1232). Coef ghi thẳng 72% (trước hệ số chỉnh tay theo bản client 72% → 79% đội cả Coef lẫn
    # Flat lên 10%), nhịp đầu K = 145 / 72. Hai nhát mạnh giữ K 1,2 thay cho phần cộng thẳng lớn hơn (lõi chưa có Flat riêng từng nhịp).
    # Tầng Lưu Thủy Vô Tình (chiêu 1233) đổi hai nhát mạnh 72% thành 93%; lõi chỉ áp K tầng vào nhịp cuối nên dồn cả +2 × 21% vào nhịp
    # cuối: K = (1,2 × 0,72 + 0,42) / (1,2 × 0,72) ≈ 1,49
    1219: {'cs': {'PetFrom': 1}, 'kind': 'blast', 'radius': 0.8, 'cast': 1.0, 'impact': 0.5,
           # nhát tiếng tiêu 145% không có phần cộng thẳng, phần tiềm năng (KA, KF 0); 4 nhát Điêu 72% + 14 → 102 + 0,36 × Linh hoạt; 2 nhát
           # Điêu mạnh 72% + 0 → 262 + 0,72 × Linh hoạt (KA 2, KF theo cấp 0 → 262 / 102) theo script server (chiêu 1231, 1232)
           'beats': [(0.5, 2.01, 0, 0), (0.72, 1), (0.78, 1), (0.83, 1), (0.89, 1), (0.94, 1, 2, 2.5686), (0.97, 1, 2, 2.5686)],
           'lvtab': {'Beats.5.KF': [0, 1.5357, 2.0233, 2.2586, 2.4167, 2.5057, 2.5686], 'Beats.6.KF': [0, 1.5357, 2.0233, 2.2586, 2.4167, 2.5057, 2.5686]},
           'coef': 0.72, 'raw': True, 'lo': {'coef': 0.72}, 'ups': [{'name': 'Lưu Thủy Vô Tình', 'k': 1.583}],
           'why': 'một đòn tiếng tiêu 145% rồi Linh Điêu đánh 6 nhát 72% (4 nhát thường, 2 nhát mạnh có phần cộng, phần Linh hoạt riêng) theo script server; tầng 2 hai nhát mạnh 72% → 93% dồn vào nhịp cuối (K 1,583)'},
    # Đào Hoa Chương: Điêu thả khói độc tại chỗ 15 giây, mỗi giây độc 25 tới 150 điểm, kẻ trúng độc nhận thêm 5% tới 10% sát thương
    1220: {'cs': {'PetFrom': -1}, 'kind': 'blast', 'range': 7, 'radius': 1.73, 'cast': 1.5, 'impact': 0.63, 'ticks': 15, 'every': 1, 'coef': 0,
           'debuff': {'DpsFlat': 150, 'Dr': -0.1}, 'debuff_dur': 3, 'buff': None, 'lo': {'debuff': {'DpsFlat': 25, 'Dr': -0.05}},
           'why': 'khói độc 15 giây quanh mục tiêu: độc mỗi giây và tăng sát thương nhận vào (trước bị sinh thành +5% công)'},
    # Bách Hoa Tâm Kinh: tiếng tiêu 132% rồi Điêu ra đòn đặc biệt; chưa có cho ăn nên lấy Định Phúc (300% tới 480%, 65% đánh ngã)
    1221: {'cs': {'PetFrom': 1}, 'kind': 'blast', 'radius': 1.2, 'cast': 1.0, 'impact': 0.5, 'beats': [(0.5, 0.35), (0.72, 1)], 'coef': 7.2,
           'lo': {'coef': 4.5}, 'debuff': {'Stun': True, 'Chance': 0.65}, 'debuff_dur': 1,
           'why': 'tiếng tiêu rồi Linh Điêu ra đòn Định Phúc (chưa có cho ăn đổi đòn), 65% đánh ngã 1 giây (thời gian ước lượng)'},
    # Tỏa Tâm Quyết: tiếng tiêu 144% rồi Điêu cắn, mất sinh lực mỗi giây 48, 240, 432, 624, 816, 1008, 1200 điểm cộng 0,12 → 3,6 × Gân
    # cốt trong 10 giây (chiêu 1236). Phần cố định quy Z × 3/800 lần công như mọi độc, bỏ trần 1,5 (trước từ cấp 3 không mạnh thêm); phần
    # theo Gân cốt bộ sinh đọc đúng JX2. Tầng Tâm Loạn Sầu Sinh (chiêu 1237) giảm thêm 30% tốc thi triển của mục tiêu
    1222: {'radius': 0.6, 'debuff': {'DpsFlat': 1200}, 'lo': {'debuff': {'DpsFlat': 48}},
           'ups': [{'name': 'Tâm Loạn Sầu Sinh', 'k': 1, 'debuff': {'AtkSlow': 0.3}}],
           'why': 'Điêu cắn một mục tiêu, mất sinh lực 10 giây: đúng 48 → 1200 điểm mỗi giây (Buff.DpsFlat, trước quy ra 0,18 → 4,5 lần công) cộng phần theo Gân cốt; tầng 2 giảm 30% tốc ra đòn'},
    1223: {'kind': 'heal', 'cast': 1.5, 'cs': {'HealP': 0.2}, 'why': 'hồi 20% sinh lực tối đa (giải độc chưa có trong lõi)'},
    1225: {'passive': ({'accP': 0.05}, {'accP': 0.05}), 'procs': [{'Kind': 'root', 'Id': 'jx1225', 'V': 1, 'Chance': 0.05, 'Dur': 1}],
           'why': 'chính xác tăng 5%, mọi đòn đánh 5% định thân 1 giây'},
    1226: {'buff': {'Dmg': 350}, 'lo': {'buff': {'Dmg': 70}},
           'why': 'sát thương cộng 70 tới 350 điểm (đúng số điểm, lõi có từ 24/12/2026); kháng làm chậm chưa có trong lõi'},
    # Bách Điệp Nghênh Hương Quyết: tiếng tiêu 130–143% rồi Điêu đánh 5 lần trong vùng (58% + 26 tới 114% + 128)
    1227: {'cs': {'PetFrom': 1}, 'kind': 'blast', 'radius': 1.5, 'cast': 1.5, 'impact': 0.4,
           'beats': [(0.4, 1.2), (0.6, 1), (0.66, 1), (0.72, 1), (0.78, 1), (0.84, 1)], 'coef': 2.19, 'lo': {'coef': 0.97},
           'why': 'một đòn tiếng tiêu rồi Linh Điêu đánh 5 lần quanh mục tiêu (trước chỉ 2 nhịp)'},
    # Ngọc Long Xuyên Nguyệt Quyết: tầng Tật Phong Tiêu Âm (chiêu 1248, state_fetter) định thân 2 giây, tầng Ý Loạn Tình Mê choáng 2 giây
    # (trước hai tầng không có hiệu ứng)
    1229: {'pierce': True,
           'ups': [{'name': 'Tật Phong Tiêu Âm', 'k': 1, 'debuff': {'Root': True}, 'dur': 2},
                   {'name': 'ý Loạn Tình Mê', 'k': 1, 'debuff': {'Stun': True}, 'dur': 2}],
           'why': 'Linh Điêu lao thẳng, đánh 3 lần mọi kẻ địch trên đường (trước không xuyên); tầng 2 định thân 2 giây, tầng 3 choáng 2 giây'},
    # Cửu Vỹ Hoa Tiên Quyết (sát khí): Điêu hóa Cửu Vĩ Tiên Điêu đánh, JX2 không có phần theo lực đánh: đánh NPC đúng 10.000 → 29.000 điểm
    # mỗi đòn (chiêu 1276), đánh người 28% → 85% sinh lực tối đa (lõi chưa có), nên Coef 0 (trước 667% → 2000% lực đánh); bản thân miễn
    # dịch trạng thái xấu 20% → 100% trong 6 giây (chiêu con 1250; trước quy thành giảm sát thương 20% → 70% trong 5 giây). Số đòn (2)
    # chưa đo được trong server
    1230: {'cs': {'PetFrom': -1, 'HpPct': 0.28}, 'kind': 'blast', 'range': 7, 'radius': 1.5, 'cast': 1.5, 'impact': 0.3, 'beats': [(0.3, 1), (0.7, 1)],
           'coef': 0, 'raw': True, 'flat_npc': 29000, 'lo': {'coef': 0, 'flat_npc': 10000, 'stance': immune(0.2)},
           'stance': immune(1.0), 'stance_dur': 6, 'buff': None, 'lvtab': dict({'Buff.' + k: IMMUNE for k in CC}, HpPct=[0.28, 0.31, 0.34, 0.37, 0.4, 0.43, 0.46, 0.49, 0.52, 0.55, 0.58, 0.61, 0.64, 0.67, 0.7, 0.73, 0.76, 0.79, 0.82, 0.85]),
           'why': 'Cửu Vĩ Tiên Điêu đánh 2 đòn (Điêu Uy, chiêu con 1276), quái nhận 10.000 → 29.000 điểm mỗi đòn, người bị đánh mất 28% → 85% sinh lực '
                  'tối đa như JX2 (vòng 4 lô 18; trước thiếu nên đánh người chỉ 1 điểm); miễn dịch trạng thái 20% → 100% trong 6 giây lúc xuất chiêu'},
    # Linh Động Quyết: bị đánh thì 25% giảm sát thương nhận và tăng tốc chạy trong 3 giây; JX2 5% → 10% cộng theo Gân cốt, tối đa 45%:
    # lấy 20% (ước lượng, ProcLine chưa theo cấp chiêu)
    1224: {'passive': ({}, {}), 'procs': [{'Kind': 'buff', 'Id': 'jx1224', 'On': 'hurt', 'Self': True, 'Chance': 0.25, 'Dur': 3, 'Buff': {'Dr': 0.2, 'Speed': 0.2}}],
           'why': 'bị đánh thì 25% giảm 20% sát thương nhận và tăng 20% tốc chạy trong 3 giây (mức 20% ước lượng)'},
    # Phồn Hoa Mậu (mật tịch, bảng OVR chung giữ phần làm chậm, suy yếu kẻ đánh đã duyệt vòng 3): giãn cách đúng 60 giây (1080 khung) của
    # JX2, trước chỉnh tay 10 giây nên với tăng sức 10 giây gần như duy trì liên tục
    # phần theo Linh hoạt (đề xuất đối chiếu theo script server): làm chậm thêm 0,06% mỗi điểm, trần 80%; giảm tốc xuất chiêu thêm 0,04%, trần 60%
    1253: {'cd': '__bo__', 'buff_k': {'hurtslow.cambien': 0.0006, 'hurtslow.cap': 0.8, 'hurtatkslow.cambien': 0.0004, 'hurtatkslow.cap': 0.6}, 'buff': {'HurtSlow': 0.3, 'HurtDown': 0.1, 'HurtDur': 3, 'HurtExtend': 0.15, 'HurtAtkSlow': 0.2},
           'lo': {'buff': {'HurtSlow': 0.03, 'HurtDown': 0.01, 'HurtDur': 3, 'HurtExtend': 0.0, 'HurtAtkSlow': 0.02}},
           'why': 'kẻ đánh trúng bị chậm, suy yếu và giảm tốc xuất chiêu 2% → 20% trong 3 giây (Buff.HurtAtkSlow); xác suất kéo dài tăng sức thành 15 giây (duyệt vòng 3); '
                  'giãn cách 60 giây như JX2; phần theo Linh hoạt chưa có'},
}
