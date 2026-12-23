# Chỉnh tay chiêu Thúy Yên (route 29 Vũ Tiên, route 30 Linh Nữ) sau khi rà mô tả client JX2 ngày 22/12/2026; gen_skills.py nạp đè lên
# bảng OVR. Hệ số quy theo X% × 1,5 + Z × 3/800 như mô hình chung.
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


def dance(sid, every, drain, why):
    return {'kind': 'nova', 'ticks': int(round(DANCE_DUR[sid] / every)), 'every': every, 'follow': True, 'cast': 0.5, 'impact': None,
            'cs': {'Dance': True, 'Drain': drain}, 'why': why}


OVR = {
    # ---------------- Vũ Tiên ----------------
    1165: {'passive': ({'mpRegen': 0.3}, {'mpRegen': 1.5}),
           'why': 'hồi nội lực khi ngồi thiền; bỏ +25% công đọc nhầm từ dòng nội thương'},
    1166: {'passive': ({'haste': 0.01}, {'haste': 0.05}), 'why': 'tăng tỷ lệ xuất chiêu 5%'},
    1167: dict(dance(1167, 0.5, 1, 'vũ đạo 10 giây, mỗi nửa giây một đợt, giảm chính xác kẻ địch quanh thân, trừ 1 nội lực mỗi giây'),
               debuff={'AccP': -0.3}, debuff_dur=5, lo={'debuff': {'AccP': -0.1}}),
    1169: dance(1169, 1, 2, 'vũ đạo 5 giây, mỗi giây một đợt đánh lui, trừ 2 nội lực mỗi giây'),
    1171: dance(1171, 1, 3, 'vũ đạo 5 giây, mỗi giây một đợt giảm phòng thủ, trừ 3 nội lực mỗi giây'),
    1173: dance(1173, 1, 3, 'vũ đạo 5 giây, mỗi giây một đợt làm chậm, trừ 3 nội lực mỗi giây'),
    1176: dance(1176, 1, 5, 'vũ đạo 8 giây, mỗi giây một đợt giảm tốc đánh, tê liệt, trừ 5 nội lực mỗi giây'),
    1174: {'cast': 0.5, 'why': 'điệu cổ vũ không niệm'},
    1170: {'kind': 'buff', 'buff': {'Speed': 1.0}, 'buff_dur': 3, 'cast': 0.3, 'cs': {'Dance': True}, 'lo': {'buff': {'Speed': 0.5}},
           'why': 'ngưng mọi vũ đạo ngay rồi tăng tốc chạy 50% tới 100% trong 3 giây'},
    1175: {'coef': 0, 'why': 'nhảy tới chỗ chỉ định, không gây sát thương'},
    1196: {'cast': 0.5, 'impact': None, 'why': 'vũ đạo trấn phái 10 giây quanh thân, không niệm'},
    # ---------------- Linh Nữ ----------------
    # Lạc Hoa Quyết: tiếng tiêu 145–160%, Điêu đột kích 4 nhát (72% + 14 tới 79% + 112), nhát 5, 6 mạnh hơn (72% tới 79% + 288)
    1219: {'cs': {'PetFrom': 1}, 'kind': 'blast', 'radius': 0.8, 'cast': 1.0, 'impact': 0.5,
           'beats': [(0.5, 1.6), (0.72, 1), (0.78, 1), (0.83, 1), (0.89, 1), (0.94, 1.2), (0.97, 1.2)],
           'coef': 1.605, 'lo': {'coef': 1.13}, 'why': 'một đòn tiếng tiêu rồi Linh Điêu đánh 6 nhát (4 nhát thường, 2 nhát mạnh)'},
    # Đào Hoa Chương: Điêu thả khói độc tại chỗ 15 giây, mỗi giây độc 25 tới 150 điểm, kẻ trúng độc nhận thêm 5% tới 10% sát thương
    1220: {'cs': {'PetFrom': -1}, 'kind': 'blast', 'range': 7, 'radius': 1.73, 'cast': 1.5, 'impact': 0.63, 'ticks': 15, 'every': 1, 'coef': 0,
           'debuff': {'Dps': 0.56, 'Dr': -0.1}, 'debuff_dur': 3, 'buff': None, 'lo': {'debuff': {'Dps': 0.094, 'Dr': -0.05}},
           'why': 'khói độc 15 giây quanh mục tiêu: độc mỗi giây và tăng sát thương nhận vào (trước bị sinh thành +5% công)'},
    # Bách Hoa Tâm Kinh: tiếng tiêu 132% rồi Điêu ra đòn đặc biệt; chưa có cho ăn nên lấy Định Phúc (300% tới 480%, 65% đánh ngã)
    1221: {'cs': {'PetFrom': 1}, 'kind': 'blast', 'radius': 1.2, 'cast': 1.0, 'impact': 0.5, 'beats': [(0.5, 0.35), (0.72, 1)], 'coef': 7.2,
           'lo': {'coef': 4.5}, 'debuff': {'Stun': True, 'Chance': 0.65}, 'debuff_dur': 1,
           'why': 'tiếng tiêu rồi Linh Điêu ra đòn Định Phúc (chưa có cho ăn đổi đòn), 65% đánh ngã 1 giây (thời gian ước lượng)'},
    # Tỏa Tâm Quyết: tiếng tiêu 144% rồi Điêu cắn, mất sinh lực mỗi giây 48 tới 1200 điểm trong 10 giây
    1222: {'radius': 0.6, 'debuff': {'Dps': 1.5}, 'lo': {'debuff': {'Dps': 0.18}},
           'why': 'Điêu cắn một mục tiêu, mất sinh lực 10 giây; 1200 điểm mỗi giây quy ra 4,5 lần đòn thường, kẹp còn 1,5 (ước lượng)'},
    1223: {'kind': 'heal', 'cast': 1.5, 'cs': {'HealP': 0.2}, 'why': 'hồi 20% sinh lực tối đa (giải độc chưa có trong lõi)'},
    1225: {'passive': ({'accP': 0.05}, {'accP': 0.05}), 'procs': [{'Kind': 'root', 'Id': 'jx1225', 'V': 1, 'Chance': 0.05, 'Dur': 1}],
           'why': 'chính xác tăng 5%, mọi đòn đánh 5% định thân 1 giây'},
    1226: {'buff': {'AtkP': 0.25}, 'lo': {'buff': {'AtkP': 0.05}},
           'why': 'sát thương cộng 70 tới 350 điểm quy ra 5% tới 25% công (ước lượng); kháng làm chậm chưa có trong lõi'},
    # Bách Điệp Nghênh Hương Quyết: tiếng tiêu 130–143% rồi Điêu đánh 5 lần trong vùng (58% + 26 tới 114% + 128)
    1227: {'cs': {'PetFrom': 1}, 'kind': 'blast', 'radius': 1.5, 'cast': 1.5, 'impact': 0.4,
           'beats': [(0.4, 1.2), (0.6, 1), (0.66, 1), (0.72, 1), (0.78, 1), (0.84, 1)], 'coef': 2.19, 'lo': {'coef': 0.97},
           'why': 'một đòn tiếng tiêu rồi Linh Điêu đánh 5 lần quanh mục tiêu (trước chỉ 2 nhịp)'},
    1229: {'pierce': True, 'why': 'Linh Điêu lao thẳng, đánh 3 lần mọi kẻ địch trên đường (trước không xuyên)'},
    # Cửu Vỹ Hoa Tiên Quyết (sát khí): Điêu hóa Cửu Vĩ Tiên Điêu, mỗi đòn đánh NPC 10000 tới 29000 điểm, bản thân miễn dịch 20% tới 100%
    1230: {'cs': {'PetFrom': -1}, 'kind': 'blast', 'range': 7, 'radius': 1.5, 'cast': 1.5, 'impact': 0.3, 'beats': [(0.3, 1), (0.7, 1)], 'coef': 30,
           'lo': {'coef': 10, 'stance': {'Dr': 0.2}}, 'stance': {'Dr': 0.7}, 'stance_dur': 5, 'buff': None,
           'why': 'Cửu Vĩ Tiên Điêu đánh 2 đòn rất mạnh, miễn dịch lúc xuất chiêu thành giảm sát thương (trước chỉ là tăng sức giảm 10% sát thương)'},
    # Linh Động Quyết: bị đánh thì 25% giảm sát thương nhận và tăng tốc chạy trong 3 giây; JX2 5% → 10% cộng theo Gân cốt, tối đa 45%:
    # lấy 20% (ước lượng, ProcLine chưa theo cấp chiêu)
    1224: {'passive': ({}, {}), 'procs': [{'Kind': 'buff', 'Id': 'jx1224', 'On': 'hurt', 'Self': True, 'Chance': 0.25, 'Dur': 3, 'Buff': {'Dr': 0.2, 'Speed': 0.2}}],
           'why': 'bị đánh thì 25% giảm 20% sát thương nhận và tăng 20% tốc chạy trong 3 giây (mức 20% ước lượng)'},
}
