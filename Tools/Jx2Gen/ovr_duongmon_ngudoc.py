# Bảng chỉnh tay chiêu Đường Môn (route 6 Ám Khí, route 31 Nhậm Hiệp) và Ngũ Độc (route 20 Tà Hiệp, route 21 Cổ Sư), rà soát 22/12/2026,
# sửa lại 24/12/2026 theo đề xuất chủ dự án duyệt (đối chiếu từng chiêu với script server JX2, timeline jx2-skill-timeline/route-*.json).
# gen_skills.py nạp dict OVR dưới đây đè lên bảng OVR chung: khóa là id chiêu JX2, giá trị ghi đè trường của jx2skill.to_game ở cấp cao
# nhất ('lo' là phần riêng cấp 1, 'passive' là bị động (cấp 1, cấp cao nhất), 'lvtab' là số từng cấp, 'why' là lý do). Số nào ghi "ước
# lượng" là dữ liệu JX2 không cho thẳng. Chỗ lõi chưa có cơ chế (giới hạn số mục tiêu mỗi nhịp, nội lực theo phần trăm, giải trừ, độc
# không gây chết, chảy máu, mất phần trăm sinh lực mỗi giây) thì chưa giả bằng số khác, ghi ở 'why'.
OVR = {
    # ---------------- Route 6 Đường Môn Ám Khí ----------------
    # Đoạt Phách Phiên: ngủ 4–6 giây; giảm phòng ngự khi đang ngủ chỉ có từ cấp 4 (state_sleep_defence_per_reduce 0, 0, 0, 15, 20, 25),
    # trước nội suy thẳng 0 → 25% nên cấp 2, 3 có −5%, −10%
    69: {'debuff': {'Stun': True, 'DefP': -0.25}, 'lo': {'debuff': {'Stun': True, 'DefP': 0}},
         'lvtab': {'Debuff.DefP': [0, 0, 0, -0.15, -0.2, -0.25]},
         'why': 'ngủ kèm giảm phòng thủ khi đang ngủ, cấp 1–3 không có, cấp 4–6 là 15%, 20%, 25% (script server)'},
    # Mãn Thiên Hoa Vũ: 9 châm ở cấp 1 tới 15 châm ở cấp 7 rơi ngẫu nhiên quanh điểm nhắm (MisslesForm 4), mỗi châm 181% → 313% lực đánh
    # (script server; bản client 344%). Lõi giữ bộ 15 nhịp của cấp cao nhất cho mọi cấp, mỗi mục tiêu ăn khoảng một phần ba số châm (quy
    # ước của mô hình cho hình thế ngẫu nhiên), nên hệ số mỗi nhịp ở cấp L bằng X% × số châm cấp L / 15 / 3 (cấp 1: 0,362; cấp 7: 1,043).
    # Trước cấp 1 ra 0,603 mỗi nhịp, cao hơn JX2 khoảng 67%. Tầng 3 (chiêu con 303) bắn 12 → 18 châm cùng X%, nên K = 18 / 15 = 1,2
    73: {'radius': 2.0, 'raw': True, 'coef': 1.0433, 'lo': {'coef': 0.362},
         'lvtab': {'Coef': [0.362, 0.4511, 0.55, 0.6587, 0.7771, 0.9053, 1.0433]},
         'ups': [{'name': 'Phi Hoa Trích Diệp', 'k': 1, 'debuff': {'DpsFlat': 600}, 'dur': 6},
                 {'name': 'Hoa Vũ Tản Lưu Tinh', 'k': 1.2, 'debuff': {'DpsFlat': 900}, 'dur': 4}],
         'why': 'mưa châm rơi ngẫu nhiên vùng rộng: bán kính 2 ô (ước lượng), mỗi mục tiêu ăn khoảng 1/3 số châm, hệ số theo số châm từng '
                'cấp (9 → 15) và 181% → 313% của script server; tầng 3 bắn 18 châm thay 15 nên K 1,2; độc của tầng 2, 3 đúng 600, 900 điểm mỗi giây (chiêu 301, 303)'},
    # Hấp Tinh Trận: cơ quan bay missle_life_time 110 khung (6 giây) ở cấp 1, 218 khung (12 giây) ở cấp 10; mỗi 2 giây một loạt châm
    # (chiêu 521). Mỗi châm gây 5% → 12% sinh lực mục tiêu theo cấp (imme_life_percent_damage), cộng 500 → 1500 với quái. Quy đổi giữ
    # như cũ: khoảng 2,4 châm trúng mỗi loạt, mỗi châm hệ số 1 ở mức 12% (ước lượng), nên hệ số mỗi loạt ở cấp L bằng 2,4 × phần trăm
    # cấp L / 12 (cấp 1: 1,0) và cộng thêm với quái 2,4 × (500 → 1500) đúng từng cấp của script server
    74: {'lo': {'ticks': 3, 'coef': 1.5},
         'lvtab': {'Coef': [1.0, 1.0, 1.2, 1.2, 1.4, 1.4, 1.6, 1.6, 1.8, 1.8, 2.0, 2.0, 2.0, 2.0, 2.2, 2.2, 2.2, 2.2, 2.4, 2.4],
                   'FlatNpc': [1200, 1320, 1440, 1560, 1680, 1800, 1920, 2040, 2160, 2400, 2520, 2640, 2760, 2880, 3000, 3120, 3240, 3360,
                               3480, 3600]},
         'why': 'cơ quan bay 6 giây ở cấp 1 (3 loạt châm), 12 giây ở cấp 10 (6 loạt); hệ số mỗi loạt theo phần trăm sinh lực của châm '
                '(5% → 12%), khoảng 2,4 châm trúng mỗi loạt (ước lượng)'},
    # Thiên La Địa Võng: bẫy giãn cách 2 giây (skill_cast_interval 36 khung), không phải 6 giây của bẫy thường. Lưới có độ bền, phá được
    # thì thoát; lõi chưa có định thân tan theo sát thương nhận nên giữ định thân đủ 12 giây
    # vòng 4 lô 12 theo đề xuất (chủ dự án chọn làm 24/12/2026): lưới có độ bền thay cho định thân cứng
    404: {'cd': 2, 'debuff': {'Root': True, 'Cage': 3.333, 'CageHp': 50000, 'CageHpK': 95},
          'lo': {'debuff': {'Root': True, 'Cage': 5, 'CageHp': 12500, 'CageHpK': 45}},
          'lvtab': {'Debuff.Cage': [5, 5, 5, 5, 5, 3.333, 3.333, 3.333, 3.333, 3.333],
                    'Debuff.CageHp': [12500, 18750, 25000, 31250, 37500, 12500, 21875, 31250, 40625, 50000],
                    'Debuff.CageHpK': [45, 55, 65, 75, 85, 45, 57.5, 70, 82.5, 95]},
          'why': 'lưới chụp 12 giây (chiêu con 416): vòng 64 vật cản bán kính 300 điểm (5 ô) ở cấp 1–5, 32 vật cản bán kính 200 (3,33 ô) '
                 'ở cấp 6–10; người bị nhốt đi lại trong vòng, cố ra ngoài thì đánh vào lưới; độ bền damage_reserved Z + A × Sức mạnh '
                 'người đặt (12500 + 45 → 37500 + 85, cấp 6 lại 12500 + 45 → 50000 + 95). Bẫy mật tịch đặt xa 5 ô, giãn cách 2 giây như JX2'},

    # ---------------- Route 31 Đường Môn Nhậm Hiệp ----------------
    # Mị ảnh Tâm Pháp (script server): không có dòng tăng lực đánh (số 25 là state_physicalwound_per_add, tốc hồi phục ngoại thương);
    # hồi sinh lực 6 → 60 điểm mỗi 10 giây chỉ khi ngồi thiền, game chưa có nên ghi dòng chưa có tác dụng như Cung Tâm Pháp; sinh lực
    # cộng thêm bằng 0 suốt cấp 1–10. Né lưu phái (state_perfect_dodge_rate 39, state_observe_perfdodge_add −100) quy về né 20%, ước lượng
    1872: {'passive': ({'dodgeP': 0.2}, {'dodgeP': 0.2}),
           'lines': [('Hạn chế vũ khí sử dụng Chủy Thủ', None, True),
                     ('Ngồi thiền mỗi 10 giây tăng hồi phục sinh lực {0}', [6, 12, 18, 24, 30, 36, 42, 48, 54, 60], False),
                     ('?Tăng sinh lực tối đa {0} điểm', [0, 0, 0, 0, 0, 0, 0, 0, 0, 0], False),
                     ('Giới hạn Sát ý tối đa {0}', [10], False),
                     ('Chỉnh sửa phòng ngự lưu phái', None, False),
                     ('Chỉnh sửa hiệu quả dược liệu', None, False),
                     ('Sửa né tránh lưu phái', None, True)],
           'why': 'bỏ +25% lực đánh (số đó là tốc hồi phục ngoại thương) và hồi sinh lực luôn bật (JX2 chỉ hồi khi ngồi thiền); né lưu phái '
                  'quy về né 20% (ước lượng); mô tả theo đủ dòng EffectDesc, dòng chưa có cơ chế thì ghi rõ'},
    # Linh Tê Truy Mệnh: phi đao đuổi theo một mục tiêu (đạn MoveKind 3, bay chậm 16, sống 7 giây), không xuyên
    1874: {'pierce': None, 'why': 'phi đao truy kích một mục tiêu (đạn đuổi), không xuyên qua nhiều kẻ địch'},
    # Sát ý: "Thọ thương giảm 10% → 70%" (state_fast_recovery) là rút ngắn động tác bị đánh, không phải hồi máu. Ngoại kích theo Linh hoạt
    # (state_p_attack_percent_add e 5 → 10, trần m 10 → 25 theo script server): ngoại kích 0,05% → 0,1% mỗi điểm Linh hoạt, kẹp trần 10% →
    # 25% (BuffK atkp, atkp.cap; vòng 4 lô 9, trước lấy mức trần làm số cố định). Chính xác 100 → 200 điểm cộng 1 × Linh hoạt, phòng thủ nội
    # ngoại công 35% Linh hoạt đọc thành BuffK
    1875: {'buff': {'Acc': 200}, 'lo': {'buff': {'Acc': 100}},
           'why': 'bỏ hồi máu gán nhầm từ "thọ thương giảm"; ngoại kích 0,05% → 0,1% mỗi điểm Linh hoạt, trần 10% → 25%; chính '
                  'xác 100 → 200 điểm cộng 1 × Linh hoạt; phòng nội ngoại công 35% Linh hoạt'},
    # Hỗn Độn Đấu Phách: giải trừ tới 99 trạng thái xấu lúc tung, miễn dịch mọi khống chế 6 giây (state_immune 100%), tốc chạy 30% → 100%
    # (30, 41, 53, 65, 76, 88, 100 theo script server), giảm mạnh sát thương nhận 6 giây, hồi 35 giây. Mô hình xếp nhầm vào tiện ích vì có
    # damage_dispell_type nên đổi loại thành tăng sức. Giảm sát thương 50% là ước lượng (state_destiny_armor_point_add e 5 → 50, m 50 →
    # 400). Kháng choáng, định thân, đánh lui, làm chậm đặt 100% (lõi còn kẹp ở trần kháng khống chế); lõi chưa có lệnh giải trừ
    1879: {'kind': 'buff', 'buff': {'Speed': 1.0, 'Dr': 0.5, 'CcStun': 1, 'CcRoot': 1, 'CcKnock': 1, 'CcSlow': 1}, 'buff_dur': 6,
           'lo': {'buff': {'Speed': 0.3, 'Dr': 0.5}},
           'lvtab': {'Buff.Speed': [0.3, 0.41, 0.53, 0.65, 0.76, 0.88, 1.0]},
           'why': 'thế thân 6 giây: tốc chạy +30% → +100% đúng từng cấp, miễn khống chế (kháng choáng, định thân, đánh lui, làm chậm 100%), '
                  'giảm mạnh sát thương nhận (50%, ước lượng); giải trừ trạng thái xấu lúc tung chưa có'},
    # Yên Vũ Mê Li: "xoay nhanh và phóng phi đao vào mục tiêu ngẫu nhiên xung quanh", "mỗi nửa giây sát thương 5 kẻ địch", thi triển 3
    # giây: 6 nhịp cách đều 0,5 giây (trước 0,39 giây) quanh thân. Hệ số 124% → 250% và 0,11 → 0,55 Sức mạnh do bộ sinh đọc đúng. Bán kính
    # 4 ô là ước lượng (UseRange 600, mỗi nhát vùng 17 đơn vị khoảng 2,3 ô). Tốn 4% nội lực tối đa (cost_mana_percent) và giới hạn 5 kẻ
    # địch mỗi nhịp chưa có cơ chế trong lõi
    1882: {'kind': 'nova', 'radius': 4.0, 'impact': 0.093, 'cs': {'MaxHit': 5},
           'beats': [(0.093, 1), (0.26, 1), (0.427, 1), (0.593, 1), (0.76, 1), (0.927, 1)],
           'why': 'xoay người phóng phi đao vào kẻ địch quanh mình trong 3 giây: 6 nhịp cách nhau 0,5 giây quanh thân, bán kính 4 ô (ước '
                  'lượng); tốn 4% nội lực tối đa và tối đa 5 kẻ địch mỗi nhịp chưa có'},
    # Thiên ảnh tuyệt sát: 5 giây, mỗi nửa giây đánh 3 kẻ địch ngẫu nhiên quanh thân; bán kính 1,5 ô quá hẹp cho "sát thương kẻ địch xung
    # quanh", 3,5 ô là ước lượng. Trong lúc thi triển, chiêu con 1830 cho bản thân miễn dịch trạng thái bất lợi 5 giây với xác suất 20% (cấp
    # 1), 50% (cấp 10), 100% (cấp 20), nội suy thẳng giữa các mốc: quy về kháng choáng, định thân, đánh lui, làm chậm. Giới hạn 3 mục tiêu
    # mỗi nhịp chưa có cơ chế trong lõi
    1883: {'radius': 3.5,
           'stance': {'CcStun': 1.0, 'CcRoot': 1.0, 'CcKnock': 1.0, 'CcSlow': 1.0}, 'stance_dur': 5,
           'lo': {'stance': {'CcStun': 0.2, 'CcRoot': 0.2, 'CcKnock': 0.2, 'CcSlow': 0.2}},
           'lvtab': {f: [0.2, 0.2333, 0.2667, 0.3, 0.3333, 0.3667, 0.4, 0.4333, 0.4667, 0.5, 0.55, 0.6, 0.65, 0.7, 0.75, 0.8, 0.85, 0.9, 0.95, 1.0]
                     for f in ('Buff.CcStun', 'Buff.CcRoot', 'Buff.CcKnock', 'Buff.CcSlow')},
           'why': 'đánh kẻ địch ngẫu nhiên quanh thân: bán kính 3,5 ô (ước lượng); lúc thi triển tự thân kháng khống chế 20% → 100% trong 5 '
                  'giây (chiêu con 1830); tối đa 3 mục tiêu mỗi nhịp chưa có'},

    # ---------------- Route 20 Ngũ Độc Tà Hiệp ----------------
    # Ngũ Độc Đao Pháp: tốc đánh 20, 22, 25, 28, 31, 33, 36, 39, 42, 45% (script server; mô hình kẹp trần 35%). Mọi võ công tẩm độc 10 giây
    # (state_quench_posion, áp cho 100% chiêu): 60 → 120 điểm cộng 0,3 → 0,5 × Thân pháp mỗi giây; phần điểm quy theo thang Z của độc
    # (Z × 3 / 800 lần công mỗi giây), cả hai đúng từng cấp (ProcLine.VLv, KLv)
    365: {'passive': ({'haste': 0.2}, {'haste': 0.45}),
          'passive_lv': {'haste': [0.2, 0.22, 0.25, 0.28, 0.31, 0.33, 0.36, 0.39, 0.42, 0.45]},
          'procs': [{'Kind': 'poison', 'Id': 'jx365', 'V': 0.225, 'Chance': 1, 'Dur': 10,
                     'VLv': [round(z * 3 / 800, 5) for z in (60, 66, 72, 78, 84, 90, 96, 102, 111, 120)],
                     'KLv': {'phanxa': [c / 100 for c in (30, 31, 33, 35, 37, 39, 41, 43, 45, 50)]}}],
          'why': 'tốc đánh +20% → +45% đúng từng cấp JX2 (bỏ trần của mô hình bị động); mọi đòn trúng tẩm độc 10 giây theo cấp (60 → 120 '
                 'điểm quy ra lần công) cộng 0,3 → 0,5 × Thân pháp'},
    # Tà Độc Công: chiêu lan tỏa (state_diffuse_skill_effect, chiêu 776) gắn khói độc lên cương thi 300 giây, kẻ địch quanh nó mỗi giây
    # trúng độc. Lõi chưa có cương thi thật: quy về vùng độc quanh thân 300 giây (bán kính 2 ô, ước lượng), mỗi giây áp độc. Hồi chiêu
    # thành 300 giây theo luật vùng bám người của gen_skills (một luồng khói như một cương thi)
    376: {'kind': 'nova', 'follow': True, 'radius': 2.0, 'ticks': 300, 'every': 1, 'cast': 1.5, 'impact': 0.5, 'coef': 0,
          'debuff': {'DpsFlat': 60}, 'debuff_dur': 1.5, 'lo': {'debuff': {'DpsFlat': 24}},
          'why': 'khói độc trên cương thi kéo dài 300 giây: vùng độc quanh thân 300 giây, mỗi giây trúng độc (trước chỉ một lần độc 1 giây)'},
    # Vô Thiên Ma Công (sát khí): gọi Tu La Quỷ Vương 10 giây (cấp 1–10) tới 15 giây (cấp 19–20), mỗi giây chém một kẻ địch ngẫu nhiên
    # bằng Cửu U Đoạt Mệnh Đao: phần trăm sinh lực, với quái cộng 20.000 → 40.000 (mô tả JX2 từng cấp). Thú nuôi của lõi (Cổ trùng 25 giây,
    # công 0,9) không giống: quy về vùng quanh thân mỗi giây; hệ số 0,8 → 1,6 thay cho phần phần trăm sinh lực là ước lượng. Giới hạn một
    # mục tiêu mỗi nhịp và mất thêm 2% → 5% sinh lực mỗi giây chưa có cơ chế trong lõi
    775: {'kind': 'nova', 'follow': True, 'range': 7, 'radius': 4.0, 'ticks': 15, 'every': 1, 'raw': True, 'coef': 1.6, 'cast': 1.5, 'cs': {'MaxHit': 1},
          'impact': 0.6, 'flat_npc': 40000,
          'debuff': {'DpsHpP': 0.05}, 'debuff_dur': 10,
          'lo': {'ticks': 10, 'coef': 0.8, 'flat_npc': 20000, 'debuff': {'DpsHpP': 0.02}, 'debuff_dur': 5},
          'lvtab': {'Ticks': [10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15],
                    'FlatNpc': [20000, 21000, 22000, 23000, 24000, 25000, 26000, 27000, 28000, 30000, 31000, 32000, 33000, 34000, 35000,
                                36000, 37000, 38000, 39000, 40000],
                    # kẻ trúng đao Thi Vương (chiêu 557) mất 2% (cấp 1–10), 3% (11–16), 4% (17–19), 5% (20) sinh lực tối đa mỗi giây
                    'Debuff.DpsHpP': [0.02] * 10 + [0.03] * 6 + [0.04] * 3 + [0.05],
                    'Debuff.Dur': [5] * 12 + [6, 6.5, 7, 7.5, 8, 8.5, 9, 10]},
          'why': 'Quỷ Vương tồn tại 10 → 15 giây đúng từng cấp, mỗi giây chém kẻ địch quanh: vùng quanh thân mỗi giây, với quái cộng 20.000 '
                 '→ 40.000 như JX2 (hệ số theo lực đánh là ước lượng); một mục tiêu mỗi nhịp và mất sinh lực theo phần trăm chưa có'},

    # ---------------- Route 21 Ngũ Độc Cổ Sư ----------------
    # Phong Cổ: mất máu mỗi giây là chắc chắn, chảy máu kèm theo có xác suất riêng 70% → 100% (SkillDef.Debuff2). Độc đúng script server
    # 30% → 60% lực đánh cộng 60 → 240 điểm mỗi giây (bộ sinh đọc thẳng), quái nhận thêm một bản gấp đôi (Buff.DpsNpcK 2, tổng gấp ba)
    351: {'debuff_dur': 2,
          'why': 'độc cắn mất máu chắc chắn trong 2 giây: 30% → 60% lực đánh cộng 60 → 240 điểm mỗi giây, với quái gấp ba; chảy máu 70% → 100%'},
    # Độc Cổ, Huyết Cổ, Thi Cổ, Tâm Cổ: "Thả 1 cổ" lên một mục tiêu; mô hình cho bán kính 2,2 ô mặc định. Cổ kéo dài 90 giây ở cấp 1–5,
    # 60 giây ở cấp 6–7 (skill_effect_persist_time của script server; mô hình kẹp 60 giây). Cổ độc, cổ huyết không làm mục tiêu chết, Huyết
    # Cổ chỉ hút máu khi mục tiêu đang chảy máu: lõi chưa có hai luật này
    354: {'radius': 0.8, 'debuff_dur': 60, 'lo': {'debuff_dur': 90},
          'lvtab': {'Debuff.Dur': [90, 90, 90, 90, 90, 60, 60]},
          'why': 'thả một con cổ lên một mục tiêu, không lan vùng; cổ sống 90 giây ở cấp 1–5, 60 giây ở cấp 6–7; độc không gây chết chưa có'},
    356: {'radius': 0.8, 'debuff_dur': 60, 'lo': {'debuff_dur': 90},
          'lvtab': {'Debuff.Dur': [90, 90, 90, 90, 90, 60, 60]},
          'why': 'thả một con cổ hút máu lên một mục tiêu, không lan vùng; cổ sống 90 giây ở cấp 1–5, 60 giây ở cấp 6–7; chỉ hút khi mục tiêu '
                 'đang chảy máu và không gây chết chưa có'},
    # Thi Cổ: script server ghi 9 giây ở cấp 6 (90 ở cấp 1–5, 60 ở cấp 7), có thể là lỗi dữ liệu của JX2 nhưng giữ đúng số server. Mất máu
    # mỗi lần mục tiêu ra chiêu: phần trăm (state_damage_life_when_doskill, Buff.CastHurt) và phần theo lực đánh người thả cổ 30% → 110% của script server (vòng 4 lô 12, CastHurtAtk)
    358: {'radius': 0.8, 'debuff_dur': 60, 'lo': {'debuff_dur': 90},
          'lvtab': {'Debuff.Dur': [90, 90, 90, 90, 90, 9, 60]},
          'why': 'thả một con cổ lên một mục tiêu, không lan vùng; cổ sống 90 giây ở cấp 1–5, 9 giây ở cấp 6, 60 giây ở cấp 7 (đúng script '
                 'server); mỗi lần mục tiêu ra chiêu mất 1% → 3% sinh lực tối đa cộng phần Thân pháp, Linh hoạt (trần 6%) cộng 30% → 110% lực đánh người thả cổ'},
    # Tâm Cổ (script server): cổ sống 90 giây (cấp 1–5), 60 giây (cấp 6–7); mỗi giây xác suất 1,8%, 2,1%, 2,4%, 2,7%, 3%, 4%, 3,5% rơi
    # vào một trạng thái ngẫu nhiên (hỗn loạn, ngủ, choáng, tê liệt, định thân, chảy máu) trong 2 giây (cấp 6: 3 giây); bộ sinh đọc
    # state_random_curse thành Buff.Curse, CurseDur, lõi quy trạng thái về choáng, ngủ, định thân, chảy máu
    360: {'radius': 0.8, 'lvtab': {'Debuff.Dur': [90, 90, 90, 90, 90, 60, 60]}, 'why': 'cổ bám mục tiêu 90 → 60 giây, mỗi giây 1,8% → 4% rơi vào trạng thái ngẫu nhiên 2 → 3 giây; một mục tiêu'},
    # Vạn Cổ Thực Thiên: đàn cổ bò chậm (tốc 4) tồn tại 30 giây (đạn sống 540 khung, sát thương mỗi 18 khung, vùng 16 đơn vị), ai chạm
    # mỗi giây mất máu 70% → 120% lực đánh cộng 300 → 440 điểm (script server, bộ sinh đọc thẳng), với quái nhận thêm một bản bằng thế
    # (Buff.DpsNpcK 1); chảy máu kèm theo có xác suất riêng 65% → 100% (SkillDef.Debuff2). Mô hình bỏ qua vùng vì đạn có tốc độ
    361: {'ticks': 30, 'every': 1, 'coef': 0, 'debuff_dur': 1.5,
          'why': 'đàn cổ tồn tại 30 giây, mỗi giây làm mất máu kẻ địch trong vùng 70% → 120% lực đánh cộng 300 → 440 điểm, với quái gấp đôi; '
                 'chảy máu 65% → 100%'},
    # Vô Ảnh Ma Cổ: Ma Cổ bay chậm 15 giây, mỗi giây đánh một kẻ địch ngẫu nhiên quanh nó: 20% → 100% lực đánh, với quái cộng 15.000 →
    # 35.000 (script server). Bỏ hệ số chỉnh tay của bảng chung (2,4 thang cũ, nhân cả phần cộng với quái thành 24.000 → 56.000) để lấy
    # đúng số JX2 từng cấp. Ôn dịch (chiêu con 558) 5 giây tới cấp 12 rồi tăng dần tới 10 giây ở cấp 20; mất 1% → 3% sinh lực mỗi giây
    # và giới hạn một mục tiêu mỗi nhịp chưa có cơ chế trong lõi
    774: {'coef': '__bo__', 'lo': {'debuff_dur': 5},
          'lvtab': {'Coef': [0.2, 0.24, 0.28, 0.32, 0.36, 0.41, 0.45, 0.49, 0.53, 0.57, 0.62, 0.66, 0.7, 0.74, 0.78, 0.83, 0.87, 0.91, 0.95, 1.0],
                    'FlatNpc': [15000, 16000, 17000, 18000, 19000, 20000, 21000, 22000, 23500, 25000, 26000, 27000, 28000, 29000, 30000,
                                31000, 32000, 33000, 34000, 35000],
                    'Debuff.Dur': [5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 6, 6, 7, 7, 8, 8, 9, 10]},
          'why': 'Ma Cổ bay chậm 15 giây, mỗi giây đánh kẻ địch quanh nó: vùng 15 nhịp, 20% → 100% lực đánh, với quái cộng 15.000 → 35.000 '
                 'đúng từng cấp; ôn dịch 5 giây tới cấp 12 rồi tới 10 giây; một mục tiêu mỗi nhịp và ôn dịch theo phần trăm sinh lực chưa có'},
}
