# Bảng chỉnh tay chiêu JX2 của Thiếu Lâm (route 2 Tục Gia, 3 Thiền Tăng, 4 Võ Tông) và Cái Bang (route 11 Tĩnh Y, 12 Ô Y), rà soát
# 22/12/2026 theo mô tả client JX2 (EffectDesc). gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung: khóa là id chiêu JX2, giá trị
# ghi đè trường của to_game ở cấp cao nhất, 'lo' là phần ghi đè riêng cấp 1, 'passive' thay phần đọc tự động của chiêu bị động,
# 'why' là lý do (dẫn mô tả JX2). Số nào ghi "ước lượng" là quy đổi khi dữ liệu JX2 không cho số trực tiếp.
# Đợt đối chiếu với script server JX2 (24/12/2026, chủ dự án duyệt đề xuất nhóm A): số theo cấp lấy từ timeline
# ~/personal/jx2-skill-timeline (raw.script_magic_by_level, raw.script_attrs_by_level); chỗ nào bộ sinh đã tự đọc đúng thì bỏ chỉnh tay,
# chỗ cần cơ chế lõi chưa có thì ghi trong 'why' hoặc chú thích, không thay bằng số khác.

# Miễn dịch trạng thái xấu của người niệm, múa (state_immune 20% → 100% theo cấp; Tẩy Tủy Kinh chiêu con 520, Đả Cẩu Côn Trận 529)
_IMM = [0.2, 0.23, 0.26, 0.3, 0.33, 0.36, 0.4, 0.43, 0.46, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95, 1.0]
# Dịch Cân Kinh: số đạo chiến khí bằng skill_burst_time / 18 (54, 72 … 180 khung), mỗi đạo là một trạng thái 30 giây riêng nên cộng dồn
_DAO = [3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6, 7, 7, 8, 8, 9, 9, 9, 10]
# mỗi đạo +55 → +100 điểm nội, ngoại phòng (chiêu con 500, 502 …), ngoại công +3% từ cấp 11 (4%, 5% ở cấp 19, 20), giảm thọ thương 1%, 2%, 3%
# ở cấp 18, 19, 20; thế đứng mang tổng của mọi đạo
_DCK_DEF = [p * d for p, d in zip([55, 60, 65, 70, 75, 80, 85, 90, 95] + [100] * 11, _DAO)]
_DCK_ATK = [round(a * d / 100, 4) for a, d in zip([0] * 10 + [3] * 8 + [4, 5], _DAO)]
_DCK_DR = [round(a * d / 100, 4) for a, d in zip([0] * 17 + [1, 2, 3], _DAO)]
# Bá Vương Tạ Giáp giảm phòng thủ trang bị từng cấp: thức gốc, tầng 2, tầng 3 (chiêu 121, 245, 246)
_BV_DEF = ([-0.06, -0.09, -0.12, -0.16, -0.19, -0.22, -0.26], [-0.16, -0.19, -0.22, -0.26, -0.29, -0.32, -0.36],
           [-0.21, -0.24, -0.27, -0.31, -0.34, -0.37, -0.41])

OVR = {
    # ---------------- Route 2: Thiếu Lâm Tục Gia (đao, côn) ----------------
    21: {'passive': ({'hpRegenP': 0.001, 'dodgeP': 0.08, 'parmor': 80}, {'hpRegenP': 0.006, 'dodgeP': 0.08, 'parmor': 80}),
         'why': 'tâm pháp nhập môn chỉ hồi sinh lực khi ngồi thiền, hộ giáp và "tốc độ hồi phục ngoại thương" (physicalwound), không tăng lực đánh: bỏ atkP'},
    23: {'passive': ({'atkP': 0.07}, {'atkP': 0.2}), 'cs': {'Weapon': 'staff'},
         'why': 'côn pháp "nâng lực côn 7% → 20%" (weapondam_percent_add2) như đao pháp, bộ sinh không đọc biến thể _add2 nên để trống'},
    # 25 Phong Ma côn pháp, 28 Vô Thường côn pháp: bỏ chỉnh tay định thân cố định 20% (24/12/2026), bộ sinh đọc xác suất server theo cấp
    # (25: 10%, 12%, 15%, 17%, 20%; 28: 8% → 20%). Tầng 2 Nhập Ma Cầu Phật (25) là đòn lấy lực đánh tối đa (state_maximumattack), tầng 2
    # Vô Định Vô Pháp (28) thêm đánh lui khoảng 0,8 ô (damage_knockback 3): SkillUp chưa có cờ lực đánh tối đa và đẩy lùi nên K giữ 1
    # vòng 4 lô 15: tầng Vô Định Vô Pháp (chiêu con 168) đánh lui 3 đơn vị đạn (48 điểm, 0,8 ô)
    28: {'ups': [{'name': 'Vô Định Vô Pháp', 'k': 1, 'push': 0.8}]},
    29: {'push': 0.8, 'debuff': {'Stun': True}, 'debuff_dur': 0.5,
         'why': 'xung kích "100% đẩy lui đối phương", "chặn đối phương xuất chiêu 50% → 100%": đẩy lùi 0,8 ô (mức mặc định z = 3, ước lượng) và choáng 0,5 giây làm ngắt chiêu '
                '(giữ quy đổi, 24/12/2026). Tầng 2 Xả Thân Thành Phật +500 điểm sát thương và bỏ qua 25% → 100% phản đòn chưa làm: SkillUp chưa có Flat, chiêu chưa có trường bỏ qua phản đòn'},
    31: {'single': None, 'radius': 1.0, 'debuff': {'Stun': True, 'Chance': 0.3}, 'debuff_dur': 2, 'cs': {'DebuffLast': True},
         'ups': [{'name': 'Đạt Ma Quan Triều Kình', 'k': 1.25, 'debuff': {'Stun': True, 'Chance': 0.5}, 'dur': 2},
                 {'name': 'Đạt Ma Vô Lượng Kình', 'k': 1.5, 'debuff': {'Stun': True, 'Chance': 0.8}, 'dur': 2}],
         'why': '"tấn công địch trong phạm vi nhỏ 2 lần liên tục": đòn quạt trước mặt, không phải một mục tiêu. Thức 2 có sẵn 30% choáng 2 giây như JX2 '
                '(chủ dự án chốt lại 24/12/2026, SkillDef.DebuffLast); tầng 2 Đạt Ma Quan Triều Kình, tầng 3 Đạt Ma Vô Lượng Kình thay thức 2 '
                'bằng thức mạnh gấp 1,25 và 1,5 (server 222% → 416% thành 278% → 520%, 333% → 624%), lõi chỉ nhân nhịp cuối; 50% và 80% choáng 2 giây'},
    # vòng 4 lô 18: Phật tượng không có phần lực đánh trong script server (chỉ % sinh lực khi đánh người, cộng thẳng với quái): hệ số 0
    32: {'coef': 0, 'raw': True, 'lo': {'coef': 0, 'ticks': 3, 'stance': {'Pdef': _DCK_DEF[0], 'Mdef': _DCK_DEF[0], 'AtkP': 0, 'Dr': 0}},
         'stance': {'Pdef': _DCK_DEF[-1], 'Mdef': _DCK_DEF[-1], 'AtkP': _DCK_ATK[-1], 'Dr': _DCK_DR[-1]}, 'stance_dur': 30, 'cs': {'Hold': True},
         'lvtab': {'Ticks': _DAO, 'FlatNpc': [3100, 3200, 3300, 3400, 3500, 3600, 3700, 3800, 3900, 4000, 4000, 4200, 4200, 4400, 4400, 4600, 4600, 4800, 4800, 5000],
                   'Buff.Pdef': _DCK_DEF, 'Buff.Mdef': _DCK_DEF, 'Buff.AtkP': _DCK_ATK, 'Buff.Dr': _DCK_DR},
         'why': 'đứng vận 3 → 10 giây (skill_burst_time 54 → 180 khung), mỗi giây một đạo chiến khí phóng Phật tượng; mỗi đạo là trạng thái 30 giây riêng nên cộng dồn: '
                '+55 → +100 điểm nội, ngoại phòng mỗi đạo (trước quy ra phòng thủ 15% → 30%), ngoại công +3% → 5% mỗi đạo chỉ từ cấp 11, giảm thọ thương 1% → 3% chỉ từ cấp 18; '
                'thế đứng 30 giây mang tổng mọi đạo, số đạo, NPC +3100 → 5000 đúng từng cấp (LvTab); giữ tay suốt lúc vận (Hold). Miễn dịch 5% mỗi đạo, làm chậm kẻ đánh chưa làm'},

    # ---------------- Route 3: Thiếu Lâm Thiền Tăng (trượng) ----------------
    45: {'passive': ({'mpRegen': 0.3, 'dodgeP': 0.08, 'marmor': 80, 'mdef': 5},
                     {'mpRegen': 1.5, 'dodgeP': 0.08, 'marmor': 80, 'mdef': 30}),
         'why': '"tốc độ thi triển tăng 0,05% × Thân pháp (tối đa 10%)" là burst_enhance_rate, tức tốc ra chiêu chứ không phải chí mạng: PassiveK chưa có khóa tốc ra chiêu '
                'kèm trần nên giữ 5% cố định (bằng 100 Thân pháp); điểm phòng ngự nội công +5, 7, 10 … 25, 30 theo cấp (LvTab, trước thiếu); "hồi phục nội thương" '
                'không tăng lực đánh: bỏ atkP'},
    # Chiêu JX2 không có giãn cách (Phục Hổ Khí Công, chiêu nối Võ Tông; vòng 4 lô 11 theo đề xuất): hồi chiêu 0,05 giây, coi như không hồi chiêu
    # mà vẫn khác đòn thường (hồi chiêu 0 trong lõi là đòn thường); chiêu nối còn bị giới hạn bởi tụ khí và cửa sổ nối chiêu
    46: {'cast': 1.611, 'lo': {'cast': 0.944, 'flat': 45}, 'elem': 'vo', 'cd': 0.05,
         'lvtab': {'Flat': [45, 55, 65, 75, 85, 130, 170], 'Cast': [0.944, 0.944, 0.944, 0.944, 0.944, 1.611, 1.611]},
         'why': 'cấp 1 → 5 phát 1 chưởng 70% → 170% cộng 90 → 170 điểm, cấp 6, 7 phát 2 chưởng 120%, 160% cộng 130, 170 điểm mỗi chưởng: lõi dùng chung 2 nhịp nên cấp 1 → 5 '
                'mỗi nhịp nửa chưởng (hệ số bộ sinh tự chia, điểm cộng thẳng 45 → 85); cấp 6, 7 thi triển 19 khung ở tốc 67% thành 29 khung (1,611 giây, đo trong server). '
                'Ngũ hành Không (khóa elem); tầng 2 La Hán Phục Hổ lấy lực đánh tối đa (SkillUp.MaxAtk, bộ sinh đọc state_maximumattack); không hồi chiêu chưa làm (Cd 0 là đòn thường)'},
    47: {'passive': ({'mpGuard': 0.15, 'mpGuardK': 12}, {'mpGuard': 0.35, 'mpGuardK': 12}),
         'lvtab': {'Passive.mpGuard': [0.15, 0.19, 0.23, 0.27, 0.31, 0.35]},
         'why': '"nội lực triệt tiêu 15% → 35% sát thương, 1 nội lực gánh 12 sát thương" (mana_replace_per_damage, mana_replace_damage_per 120): '
                'khóa tâm pháp mpGuard, mpGuardK (Stats.MpGuard, như Buff.MpGuard của Vô Ngã Tâm Pháp). "Tăng hiệu quả kỹ năng tích trượng" chưa rõ nghĩa'},
    49: {'radius': 0.6, 'debuff': {'NoElem': True, 'Slow': 0.5, 'AtkSlow': 0.3, 'Chance': 0.75},
         'lo': {'debuff': {'NoElem': True, 'Slow': 0, 'AtkSlow': 0, 'Chance': 0.75}},
         'ups': [{'name': 'Kim Chử Trấn Ma', 'k': 1, 'extra': {'Root': True, '_dur': 10}}],
         'lvtab': {'Debuff.AtkSlow': [0, 0, 0.1, 0.1, 0.1, 0.2, 0.2, 0.3]},
         'why': 'pháp chú lên một đối phương, 75%: chuyển phòng ngự ngũ hành của đối phương thành không thuộc tính 60 giây (không còn tương khắc, '
                'kháng ngũ hành; trước đây thiếu, chủ dự án báo sai hiệu quả 23/12/2026); giảm tốc chạy 0, 10, 10, 20 … 50%, tốc đánh 0, 0, 10, 10, 10, 20, 20, 30% '
                'đúng từng cấp. Tầng 2 Kim Chử Trấn Ma định thân 10 giây (chiêu con 199) gắn riêng bên cạnh hiệu ứng gốc 60 giây (SkillUp.Extra). '
                'JX2 ghi yêu ma thuộc tính âm, game áp mọi mục tiêu (chờ chủ dự án chốt)'},
    # vòng 4 lô 12 theo đề xuất (chủ dự án chọn làm 24/12/2026): đúng state_energy_i_defend_per_add thay cho nội phòng 20% → 60% ước lượng
    50: {'kind': 'buff', 'buff_dur': 180, 'buff_k': {'mdefof.noinang': 2.5}, 'lo': {'buff_k': {'mdefof.noinang': 0.7}}, 'ups': [{'buff': {'MdefR': 0.05}}],
         'why': '"tăng nhiều phòng thủ nội công": nội phòng cộng thêm 70% → 250% phần nội phòng do Nội công tạo ra (state_energy_i_defend_per_add, '
                'lõi nhân Jx2Combat.DefOf lúc tung chiêu); tầng 2 Khu Ma Tráo (chiêu con 200, từ cấp 5) thêm 5% tỉ lệ nội phòng '
                '(state_magic_parmor_poi_add). Giảm bị đánh gãy chiêu 5% → 15% chưa có vì game chưa có cơ chế gãy chiêu'},
    53: {'buff': {'PShield': 10000, 'PShieldK': 10, 'CcRoot': 1.0, 'CcSlow': 1.0, 'CcKnock': 0},
         'lo': {'buff': {'PShield': 2000, 'PShieldK': 6, 'CcRoot': 0.5, 'CcSlow': 0.5, 'CcKnock': 0}},
         'ups': [{'buff': {'PShield': 15000, 'PdefR': 0.05}}],
         'lvtab': {'Buff.CcRoot': [0.5, 0.5, 0.75, 0.75, 1.0, 1.0], 'Buff.CcSlow': [0.5, 0.5, 0.75, 0.75, 1.0, 1.0],
                   'Ups.0.Buff.PShield': [4000, 6200, 8400, 10600, 12800, 15000]},
         'desc': 'Thiếu Lâm thiền công. Triệt tiêu sát thương ngoại công nhận vào, tránh định thân và giảm tốc xuất chiêu.',
         'why': 'triệt tiêu 2000 → 10000 điểm sát thương ngoại công, trừ thẳng tới hết (chủ dự án 23/12/2026), cộng thêm theo Gân cốt (JX2 6 → 10 lần theo cấp, '
                'Buff.PShieldK); tránh định thân (fetter_immune) và giảm tốc xuất chiêu (attack_burst_dec_immune) 50%, 50%, 75%, 75%, 100%, 100%: '
                'kháng định thân và kháng làm chậm (trước nhầm kháng đánh lui), 100% là miễn hẳn. Tầng 2 Vô Sắc Vô Không triệt tiêu 4000 → 15000 (chiêu 204; '
                'phần +5 tỷ lệ ngoại phòng chưa có trường trong tăng sức); mô tả client ghi nhầm của Phá Ma Chú nên viết lại'},
    # Thời gian ra chiêu lấy đúng số đo JX2 (Cà Sa 0,83 giây, Sư Tử Hống 0,61 giây; chủ dự án 23/12/2026 thay cho mức giảm 70%, 30% trước đó)
    52: {'impact': 0.45, 'beats': [(0.45, 0.5), (0.7, 0.5)], 'push': 1.5, 'push_beats': [1, 1.5], 'elem': 'vo',
         'ups': [{'name': 'Tụ Lãm Càn Khôn', 'k': 1.103, 'all': True, 'push': 4, 'splash_k': 2.2, 'splash_r': 1.5}],
         'why': 'chủ dự án 23/12/2026: đẩy lùi hai nhịp, nhịp đầu 1 ô, nhịp sau 1,5 ô (mỗi nhịp nửa lực đánh). Tầng 2 Tụ Lãm Càn Khôn thay cả chưởng (K 1,103 mọi nhịp, '
                'SkillUp.All), đánh lan 220% quanh mục tiêu có đẩy lùi 4 ô (chiêu con 203, damage_knockback 15; bán kính lan 1,5 ô ước lượng); ngũ hành Không'},
    # vòng 4 lô 18 theo script server: không có phần lực đánh (chỉ % sinh lực khi đánh người, cộng thẳng 2000 → 5000 với quái), giảm hiệu
    # quả phòng ngự 20% → 40% rồi giữ (state_*_parmor_per_dec), trừ 0 → 100 điểm phòng (state_physical_def_point_dec, neili_defence), làm
    # chậm chỉ từ cấp 16 (5, 5, 10, 15, 15%); trước đó hệ số lực đánh tạm 1, giảm phòng tới 60%, làm chậm nội suy 0 → 60%
    57: {'coef': 0, 'raw': True,
         'lo': {'coef': 0, 'ticks': 7, 'debuff': {'PdefP': -0.2, 'MdefP': -0.2, 'Slow': 0, 'Pdef': 0, 'Mdef': 0}, 'stance': {'CcStun': _IMM[0], 'CcRoot': _IMM[0], 'CcKnock': _IMM[0], 'CcSlow': _IMM[0]}, 'stance_dur': 7},
         'debuff': {'PdefP': -0.4, 'MdefP': -0.4, 'Slow': 0.15, 'Pdef': -100, 'Mdef': -100},
         'stance': {'CcStun': _IMM[-1], 'CcRoot': _IMM[-1], 'CcKnock': _IMM[-1], 'CcSlow': _IMM[-1]}, 'stance_dur': 15, 'cs': {'Hold': True},
         'lvtab': {'Ticks': [7, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 10, 10, 11, 11, 12, 12, 13, 14, 15],
                   'Debuff.PdefP': [-0.2, -0.25, -0.3, -0.35] + [-0.4] * 16, 'Debuff.MdefP': [-0.2, -0.25, -0.3, -0.35] + [-0.4] * 16, 'Debuff.Slow': [0] * 15 + [0.05, 0.05, 0.1, 0.15, 0.15],
                   'Debuff.Pdef': [0, -6, -12, -18, -24, -30, -36, -42, -48, -54, -60, -70, -80, -90, -100, -100, -100, -100, -100, -100], 'Debuff.Mdef': [0, -6, -12, -18, -24, -30, -36, -42, -48, -54, -60, -70, -80, -90, -100, -100, -100, -100, -100, -100],
                   'Buff.Dur': [7, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 10, 10, 11, 11, 12, 12, 13, 14, 15],
                   'Buff.CcStun': _IMM, 'Buff.CcRoot': _IMM, 'Buff.CcKnock': _IMM, 'Buff.CcSlow': _IMM},
         'why': 'đứng niệm chú 7 → 15 giây (skill_burst_time 126 → 270 khung), mỗi giây một nhịp, giữ tay suốt lúc niệm (Hold); người niệm miễn dịch trạng thái xấu '
                '20% → 100% (chiêu con 520) quy về kháng khống chế, lõi còn kẹp trần 70% và chưa dừng khi di chuyển (state_move_del_magic). Phòng ngự mục tiêu −20% ở cấp 1 '
                'tới −40% từ cấp 5 đúng từng cấp, phần cộng dồn mỗi giây (state_state0_add 2% → 10% từ cấp 6) quy về thêm tới −20%, trần −60% (ước lượng); chậm 0 → 60% '
                'giữ ước lượng cũ. Hồi chiêu 60 giây thay sát khí'},

    # ---------------- Route 4: Thiếu Lâm Võ Tông (quyền) ----------------
    33: {'passive': ({'hpRegenP': 0.001, 'mpRegen': 0.3, 'dodgeP': 0.08, 'hp': 350}, {'hpRegenP': 0.006, 'mpRegen': 1.5, 'dodgeP': 0.08, 'hp': 800}),
         'why': 'sinh lực tối đa +350 → +800 điểm cộng thẳng (state_life_max_point_add, khóa tâm pháp hp; trước quy ra hpP 7% → 16%); '
                '"tốc độ hồi phục ngoại thương" (physicalwound_per_add) không phải lực đánh: bỏ atkP'},
    # Tụ khí, chuỗi liên chiêu Võ Tông theo JX2 (chủ dự án 23/12/2026; trước đó bộ sinh bỏ cost_gas_point, FormerSkillID,
    # skill_cast_effect_time, skill_gaslimit nên cả nhánh không có tụ khí). Luật ở Sim/Game.Qi.cs
    34: {'cd': 0, 'cs': {'Gather': True},
         'why': 'Thất Bảo Chiếu Pháp là chiêu tụ khí: mỗi lần thi triển +1 ô (trần bằng cấp chiêu), không hồi chiêu, nội lực theo ô 30/60/80 '
                '(Skills.QiMp); tăng sức bám theo khi còn ô, đòn thường thành Thất Bảo Quyền Pháp nội công (Buff.Basic, chiêu 175)'},
    35: {'cs': {'Qi': 1, 'Link': 3, 'Chain': 1}, 'why': 'tiêu 1 ô, mở 3 giây cho Vi Đà Quyền, Văn Thù Xuất Vân Thối'},
    36: {'cs': {'Qi': 1, 'Link': 3, 'Chain': 1}, 'why': 'tiêu 1 ô, mở 3 giây cho Vi Đà Quyền, Văn Thù Xuất Vân Thối'},
    37: {'cs': {'Qi': 2}, 'buff': {'Dodge': 0.05, 'QiBack': 0.3}, 'lo': {'buff': {'Dodge': 0.05, 'QiBack': 0.15}},
         'why': 'tiêu 2 ô; 300 giây: đang có ô mà bị đánh thì 15% → 30% hồi 1 ô (tốn 28 nội lực)'},
    # Chiêu nối Võ Tông giữ hồi chiêu 1 giây: JX2 không hồi chiêu, nhưng Cd 0 trong lõi là đòn thường (chia ATK_SPEED lúc nạp)
    38: {'cs': {'Qi': 2, 'Link': 2, 'Chain': 2}, 'after': [35, 36], 'cd': 0.05,
         'ups': [{'name': 'Vi Đà Phục Ma', 'k': 1.25, 'debuff': {'Root': True, 'Chance': 1}, 'dur': 1}],
         'why': 'tiêu 2 ô, phải vừa ra La Hán Quyền hoặc Ca Diệp Thối; mở 2 giây. Tầng 2 Vi Đà Phục Ma thay thức 2 (chiêu 182): mô tả "lực tấn công tăng 25%, '
                'định thân 1 giây", K 1,25 nhân nhịp cuối và định thân 1 giây chắc chắn (script server của chiêu 183 chép nguyên thức 1 nên bộ sinh ra K 0,686)'},
    39: {'cs': {'Qi': 2, 'Link': 2, 'Chain': 2}, 'after': [35, 36], 'cd': 0.05, 'why': 'tiêu 2 ô, phải vừa ra La Hán Quyền hoặc Ca Diệp Thối; mở 2 giây'},
    # Vô Ảnh Cước, Đại Tu Di Chưởng dứt đòn mở cửa sổ 5 giây (tính từ lúc dứt động tác) cho Vô Ảnh Cước hay Đại Tu Di Chưởng; tung một trong
    # hai trong cửa sổ thì dứt đòn lại có 5 giây, quá 5 giây thì đi lại chuỗi từ đầu (chủ dự án chốt 31/12/2026; server JX2 FormerSkillID chỉ
    # có Vi Đà, Văn Thù)
    41: {'cs': {'Qi': 2, 'Link': 5, 'Chain': 3}, 'after': [38, 41, 42], 'cd': 0.05,
         'why': 'tiêu 2 ô, nối sau Vi Đà Quyền hoặc trong 5 giây sau Vô Ảnh Cước, Đại Tu Di Chưởng; dứt đòn mở 5 giây cho hai chiêu đó (chủ dự án chốt 31/12/2026). Phá phòng (damage_attack_enemy_def_add 1, 2, 2, 2, 3, 3, 4% sát thương mỗi 1% tỷ lệ ngoại phòng của mục tiêu; '
                'tầng 2, 3 cộng thêm 1%, 2%) chưa làm: lõi chưa có hệ số theo phòng ngự mục tiêu'},
    42: {'single': None, 'radius': 1.2, 'cs': {'Qi': 3, 'Link': 5, 'Chain': 3}, 'after': [38, 39, 41, 42], 'cd': 0.05,
         'why': '"đối với nhóm lớn kẻ địch, nhún người bay lên đá liên tục" (DamageRange 9): đá quạt trước mặt, không phải một mục tiêu; '
                'đá xong mở 5 giây cho Vô Ảnh Cước, Đại Tu Di Chưởng (chủ dự án chốt 31/12/2026)'},
    # 43 Long Trảo Thủ: 15 giây đòn thường thành Long Trảo Thủ (chiêu 192: mỗi trảo 75% → 135% nội công, Buff.Basic), bỏ qua 45% → 75%
    # nội phòng (Buff.Pen); bỏ bản quy đổi cũ tốc đánh +50%, lực đánh +10% → 35% (chủ dự án duyệt 24/12/2026, JX2 không có dòng này)
    # Trảo Long Trảo Thủ (đòn thường thay thế của 43): skill_burst_speed_percent −450, −600 nên mỗi trảo 4 khung (cấp 1 → 5), 3 khung (cấp 6, 7),
    # đo trong server đúng 4 và 3 khung. JX2 không cho tốc đánh tác động; lõi còn chia thời gian ra đòn cho tốc đánh (chưa có cờ miễn)
    192: {'cast': 0.167, 'lo': {'cast': 0.222}, 'lvtab': {'Cast': [0.222, 0.222, 0.222, 0.222, 0.222, 0.167, 0.167]}, 'cs': {'NoHaste': True},
          'why': 'mỗi trảo 4 khung (cấp 1 → 5), 3 khung (cấp 6, 7) do tốc xuất chiêu −450%, −600% (đo trong server), không chịu tốc đánh (SkillDef.NoHaste); '
                 'trước 18 khung như đòn thường'},

    # ---------------- Route 11: Cái Bang Tĩnh Y (quyền) ----------------
    103: {'passive': ({'hpRegenP': 0.001, 'dodgeP': 0.08, 'pdef': 3, 'parmor': 50}, {'hpRegenP': 0.006, 'dodgeP': 0.08, 'pdef': 25, 'parmor': 50}),
          'why': 'điểm phòng ngự ngoại công +3, 5, 7, 10 … 25 theo cấp (khóa pdef, LvTab; trước quy ra defP 0,1% → 0,5%); hộ giáp ngoại phòng +50 điểm (khóa parmor, '
                 'vòng 4 lô 14; trước quy về defP 1%); "tốc độ hồi phục ngoại thương" (physicalwound_per_add) không phải lực đánh: bỏ atkP'},
    108: {'debuff': {'Root': True, 'Chance': 0.5},
          'why': 'túm tối đa 4 kẻ địch, định thân 3 → 4 giây; giảm phòng thủ trong dữ liệu bằng 0 (mô tả không có) nên bỏ DefP −15% gán mặc định'},
    # 109 Tiêu Dao Du: bỏ chỉnh tay (24/12/2026), bộ sinh đọc chính xác +150 → +250 điểm (accR; trước accP 18% → 30%), tốc đánh 35% → 75% kẹp
    # trần tâm pháp 35% (0,163 → 0,35), giảm ảnh hưởng làm chậm 10% → 50%. Bỏ kẹp tốc đánh (75% như JX2) chờ chủ dự án quyết
    # Tiêu Dao Du (chủ dự án chốt 25/12/2026: bỏ kẹp theo JX2): tốc đánh 35% → 75% (state_attack_speed_add), từ vòng 4 lô 16 tốc đánh chỉ
    # rút ngắn đòn thường; trước kẹp 16% → 35% theo trần chung của bộ sinh
    109: {'passive': ({'haste': 0.35, 'accR': 150, 'ccSlow': 0.1}, {'haste': 0.75, 'accR': 250, 'ccSlow': 0.5}),
          'why': 'tốc đánh 35% → 75%, chính xác 150 → 250, giảm ảnh hưởng làm chậm 10% → 50% đúng JX2 từng cấp'},
    110: {'why': 'xác suất 30% choáng 2 giây theo script server (skill_effect_persist_time 2; vòng 4 lô 15, trước 1 giây theo chữ mô tả); tầng 2 50% choáng'},
    # vòng 4 lô 15: kháng làm chậm 0 tới cấp 4, 10% cấp 5–6, 20% cấp 7–8 (state_no_affect_per_att_speed); tầng 240 lực đánh +5%, tầng 241
    # lực đánh +5% và tốc chạy +10%
    111: {'buff': {'Acc': 500, 'AtkP': 0.3}, 'lo': {'buff': {'Acc': 100, 'AtkP': 0.05}},
          'ups': [{'buff': {'AtkP': 0.35}}, {'buff': {'AtkP': 0.35, 'Speed': 0.1}}],
          'lvtab': {'Buff.CcSlow': [0, 0, 0, 0, 0.1, 0.1, 0.2, 0.2], 'Ups.0.Buff.AtkP': [0.1, 0.1357, 0.1714, 0.2071, 0.2429, 0.2786, 0.3143, 0.35], 'Ups.1.Buff.AtkP': [0.1, 0.1357, 0.1714, 0.2071, 0.2429, 0.2786, 0.3143, 0.35]},
          'why': 'mỗi 1% sinh lực mất tăng 0,1% → 0,6% lực đánh: quy về lực đánh 5% → 30% (giả định mất nửa máu, ước lượng); '
                 '"giảm ảnh hưởng làm chậm" không phải tốc chạy: bỏ Speed; chính xác giữ đúng 100 → 500 điểm (lõi có điểm chính xác từ 24/12/2026)'},

    # ---------------- Route 12: Cái Bang Ô Y (côn) ----------------
    114: {'passive': ({'haste': 0.1, 'dodgeP': 0.2}, {'haste': 0.3, 'dodgeP': 0.2}),
          'why': '"hồi phục ngoại thương" và "thân pháp, linh hoạt tăng ngoại công" (quy đổi chỉ số) không phải +25% lực đánh: bỏ atkP'},
    116: {'kind': 'strike', 'single': True, 'radius': 0.5,
          'ups': [{'name': 'Bát Thảo Tầm Xà', 'k': 1.25, 'wpn_mul': 1.25, 'all': True, 'push': 0.5}],
          'lvtab': {'Coef': [0.464, 0.5217, 0.5797, 0.6377, 0.8687, 0.9855, 1.1], 'Cast': [0.834, 0.834, 0.834, 0.834, 1.459, 1.459, 1.459], 'Mp': [3, 3, 3, 3, 4, 4, 4]},
          'why': '"đánh côn liên tiếp vào kẻ địch đơn độc": một mục tiêu trong tầm 5 ô, không nổ vùng. Số server: thức 1 80% → 110% (cấp 5 thành 2 đòn 90%), thức 2 '
                 '80% → 160%, thi triển 12 khung (cấp 1 → 4) rồi 21 khung (cấp 5 → 7), nhân 1,25 của Ô Y (LvTab; trước cấp 1 theo bản client cập nhật). Tầng 2 '
                 'Bát Thảo Tầm Xà mỗi thức +25% (K 1,25) và đánh lui: lõi chỉ nhân nhịp cuối, SkillUp chưa có đẩy lùi'},
    118: {'buff': {'Acc': 130}, 'lo': {'buff': {'Acc': 25}},
          'why': '"giảm ảnh hưởng giảm tốc, làm chậm" không phải tăng tốc chạy: bỏ Speed 10%, giữ chính xác 25 → 130 điểm'},
    119: {'radius': 0.6, 'lo': {'debuff': {'AtkP': -0.1, 'Slow': 0.1, 'Dodge': 0}},
          'why': 'lên một mục tiêu; cấp 1 chậm 10%, lực đánh −10%, né chưa giảm (trước cấp 1 bằng cấp 7)'},
    # vòng 4 lô 14 (chủ dự án chốt 24/12/2026: hộ giáp trừ thẳng điểm, giả định): xuyên hộ giáp state_armor_dec 5 → 85, tầng 2 8 → 136,
    # tầng 3 10 → 170 và −5% tỉ lệ phòng (state_*_parmor_poi_dec của chiêu con 246)
    # Giảm phòng thủ trang bị (state_*_parmor_per_dec_no_ignore) đúng loại: ngoại vào PdefP, nội vào MdefP (co-che-lech-29-12.md mục 5;
    # trước gộp vào DefP)
    121: {'radius': 0.6, 'debuff': {'PdefP': -0.26, 'MdefP': -0.26, 'ArmorDec': 85}, 'lo': {'debuff': {'PdefP': -0.06, 'MdefP': -0.06, 'ArmorDec': 5}},
          'ups': [{'name': 'Thể Vô Hoàn Phu', 'k': 1, 'debuff': {'PdefP': -0.36, 'MdefP': -0.36, 'ArmorDec': 136}, 'dur': 45},
                  {'name': 'Ngọc Toái Ngõa Tiêu', 'k': 1, 'debuff': {'PdefP': -0.41, 'MdefP': -0.41, 'ArmorDec': 170, 'PdefR': -0.05, 'MdefR': -0.05}, 'dur': 45}],
          'lvtab': {'Debuff.PdefP': _BV_DEF[0], 'Debuff.MdefP': _BV_DEF[0],
                    'Debuff.ArmorDec': [5, 18, 31, 45, 58, 71, 85],
                    'Ups.0.Debuff.PdefP': _BV_DEF[1], 'Ups.0.Debuff.MdefP': _BV_DEF[1],
                    'Ups.0.Debuff.ArmorDec': [8, 29, 50, 72, 93, 114, 136],
                    'Ups.1.Debuff.PdefP': _BV_DEF[2], 'Ups.1.Debuff.MdefP': _BV_DEF[2],
                    'Ups.1.Debuff.ArmorDec': [10, 36, 63, 90, 116, 143, 170]},
          'why': 'giảm 6% → 26% hiệu quả phòng ngự một kẻ địch đúng từng cấp; giảm lực đánh trong dữ liệu bằng 0 nên bỏ AtkP −15% gán mặc định. Phần theo Linh hoạt '
                 '(0,02% → 0,03% mỗi điểm, trần 50%) bộ sinh đọc thành DebuffK; tầng 2 −16% → −36% theo cấp, tầng 3 thêm 5 điểm tỷ lệ phòng (chiêu 245, 246); '
                 'xuyên hộ giáp 5 → 85 điểm (tầng 2 8 → 136, tầng 3 10 → 170), lõi trừ hộ giáp ở đòn giữa người với người'},
    # vòng 4 lô 13 (chủ dự án chốt 24/12/2026: cả nhóm chia nhau): liên kết sinh lực chiêu con 530, z mã hóa bán kính × 65536 + phần trăm
    # (19660820 = 300 điểm, 20%), 5 ô, 20% ở cấp 6 tới 70% ở cấp 20, 10 giây
    124: {'stance': {'Dr': 0.5, 'CcStun': _IMM[-1], 'CcRoot': _IMM[-1], 'CcKnock': _IMM[-1], 'CcSlow': _IMM[-1]}, 'stance_dur': 10,
          'cs': {'Hold': True, 'LinkR': 5, 'LinkDur': 10},
          'lo': {'stance': {'Dr': 0, 'CcStun': _IMM[0], 'CcRoot': _IMM[0], 'CcKnock': _IMM[0], 'CcSlow': _IMM[0]}},
          'lvtab': {'Buff.Dr': [0] * 10 + [0.2, 0.23, 0.26, 0.3, 0.33, 0.36, 0.4, 0.43, 0.46, 0.5],
                    'Buff.CcStun': _IMM, 'Buff.CcRoot': _IMM, 'Buff.CcKnock': _IMM, 'Buff.CcSlow': _IMM,
                    'LinkP': [0] * 5 + [0.2, 0.25, 0.3, 0.35, 0.4, 0.43, 0.46, 0.49, 0.52, 0.55, 0.58, 0.61, 0.64, 0.67, 0.7]},
          'why': 'đứng múa côn 10 giây, giữ tay suốt lúc múa (Hold); chiêu con 529: bản thân miễn dịch trạng thái xấu 20% → 100% quy về kháng khống chế (lõi còn kẹp '
                 'trần 70%, chưa dừng khi di chuyển), giảm thọ thương 0 tới cấp 10, 20% → 50% từ cấp 11 (LvTab). Từ cấp 6 liên kết sinh lực 10 giây với đồng đội trong 5 ô: ai bị đánh thì '
                 '20% → 70% sát thương chia đều cho đồng đội gần (state_team_life_link của chiêu con 530)'},
    # Thiếu Lâm đao pháp: chỉ có tác dụng khi cầm đao (chủ dự án 22/12/2026: bị động theo vũ khí đang cầm)
    22: {'cs': {'Weapon': 'saber'}, 'why': 'chỉ có tác dụng khi cầm đao'},
}
