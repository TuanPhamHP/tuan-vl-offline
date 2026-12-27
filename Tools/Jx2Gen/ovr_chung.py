# Chỉnh tay chiêu mật tịch chung route 0 (phổ thông cao, Tứ Linh), vòng M4 của docs/thiet-ke/mat-tich-day-du.md (mục 3.3, 7), 27/12/2026.
# Số từng thành theo script server 秘籍武功/*.lua (补金术, 补石术, 五鬼搬运术, 天霞神功, 紫霞神功, 沾衣十八跌, 四灵战意诀, 四灵天衣诀,
# 四灵紫衣诀, 四灵无双诀); gen_skills.py nạp đè lên bảng OVR. Mô hình chung đọc các chiêu này thành tiện ích không tác dụng vì lõi chưa
# có thuộc tính tương ứng; lõi M4 thêm các trường Buff dưới đây (Core/Types.cs) và cơ chế ở Sim/Game.Combat.cs, Sim/Game.Book.cs.
#
# - Bổ Kim, Bổ Thạch (Type 17, động tác 打坐): ngồi vận công 1200 giây (skill_effect_persist_time), mỗi state_weapon_restore_time /
#   state_armor_restore_time giây hồi 1 độ bền, tốn 1 Tinh Thiết. Bước đi tan (state_move_del_magic), ra đòn hay bị đánh trúng cũng tan
#   như tọa thiền. Giãn cách theo server skill_cast_interval 10800 khung = 600 giây (mô tả client ghi 10 giây).
# - Thiên Hà: state_poison_perdure_dec, state_non_poison_perdure_add âm (cùng trị) là hiệu ứng xấu trên thân ngắn đi (Buff.InCut);
#   state_assist_effect_add âm từ thành 6 là hiệu quả tăng sức tự tung yếu đi (Buff.AssistK).
# - Tử Hà: state_poison_perdure_add, state_non_poison_perdure_add dương là hiệu ứng mình gây dài thêm (Buff.OutExt); state_assist_effect_add
#   dương là hiệu quả tăng sức tự tung mạnh thêm.
# - Triêm Y: state_knockback_when_lose_hp z = 9 · 65536 + n, n% bị đánh trúng thì đẩy lùi kẻ đánh 9 đơn vị 16 điểm (Buff.KnockHurt,
#   quãng Skills.KNOCK_HURT).
# - Tứ Linh: ghép Triêm Y với state_dodge_point_increase (điểm né, Buff.DodgePt) và Thiên Hà theo đúng script từng cuốn. Tử Y chỉ có đẩy
#   lùi (script server không có dòng Tử Hà dù mô tả client ghi "Kéo dài thời gian").
# - Ngũ Quỷ: state_max_carry_percent_add, game không có sức nặng: bị động rỗng, thẻ chiêu ghi chưa có tác dụng.

REPAIR_T = [60, 48, 40, 34, 30, 26, 24, 22, 20, 18]
IN_CUT = [0.1, 0.15, 0.2, 0.25, 0.3, 0.1, 0.15, 0.2, 0.25, 0.3]
OUT_EXT = IN_CUT
ASSIST_DN = [0, 0, 0, 0, 0, -0.1, -0.1, -0.1, -0.1, -0.15]
ASSIST_UP = [0, 0, 0, 0, 0, 0.1, 0.1, 0.1, 0.1, 0.15]
KNOCK = [round(0.01 * i, 2) for i in range(1, 11)]
DODGE_PT = [10, 15, 20, 25, 30, 35, 40, 45, 50, 60]


def tab(name, vals):
    """Buff cấp cao nhất, cấp 1 và bảng theo cấp cho một trường"""
    return {name: vals[-1]}, {name: vals[0]}, {'Buff.' + name: vals}


def merge(*parts):
    hi, lo, lv = {}, {}, {}
    for h, l, t in parts: hi.update(h); lo.update(l); lv.update(t)
    return hi, lo, lv


def entry(parts, dur, cd, why, flags=None):
    hi, lo, lv = merge(*parts)
    if flags: hi.update(flags); lo.update(flags)
    return {'kind': 'buff', 'buff': hi, 'buff_dur': dur, 'cd': cd, 'lo': {'buff': lo}, 'lvtab': lv, 'why': why}


SIT = {'MoveDel': True, 'AtkDel': True, 'HurtDel': True}
THIEN_HA = (tab('InCut', IN_CUT), tab('AssistK', ASSIST_DN))
TU_HA = (tab('OutExt', OUT_EXT), tab('AssistK', ASSIST_UP))
KNOCK_T = tab('KnockHurt', KNOCK)
DODGE_T = tab('DodgePt', DODGE_PT)

# Tu La Công (修罗功.lua): công nội, ngoại +20 → +50%, tốc chạy theo bảng, và state_physical_parmor_poi_dec, state_magic_parmor_poi_dec
# 100 → 60 (thành 9) → 50. Engine ghi đơn vị là phần trăm giảm sát thương trực tiếp ("Phòng ngự nội ngoại công giảm x%"), tức tỉ lệ phòng
# (Buff.PdefR, MdefR), không phải điểm phòng; lõi không hạ tỉ lệ phòng xuống dưới 0 (Game.RateDown)
TU_LA_DEF = [-1.0, -0.95, -0.9, -0.85, -0.8, -0.75, -0.7, -0.65, -0.6, -0.5]

OVR = {
    459: {'kind': 'buff', 'buff': {'AtkP': 0.5, 'Speed': 0.2, 'PdefR': -0.5, 'MdefR': -0.5}, 'buff_dur': 10, 'cd': 180,
          'lo': {'buff': {'AtkP': 0.2, 'Speed': 0.1, 'PdefR': -1.0, 'MdefR': -1.0}},
          'lvtab': {'Buff.PdefR': TU_LA_DEF, 'Buff.MdefR': TU_LA_DEF}, 'why': 'thêm tỉ lệ phòng nội, ngoại −100% → −50% (state_*_parmor_poi_dec)'},
    460: entry([tab('RepairT', REPAIR_T)], 1200, 600, 'ngồi vận công 20 phút, mỗi 60 → 18 giây hồi 1 độ bền vũ khí, tốn 1 Tinh Thiết; đi, đánh, bị đánh là dừng',
               dict(SIT, RepairSlot='weapon')),
    461: entry([tab('RepairT', REPAIR_T)], 1200, 600, 'ngồi vận công 20 phút, mỗi 60 → 18 giây hồi 1 độ bền món y phục thấp nhất, tốn 1 Tinh Thiết; đi, đánh, bị đánh là dừng',
               dict(SIT, RepairSlot='armor')),
    462: {'lines': [('Sức lực tối đa tăng {0}%', [10, 12, 14, 16, 18, 20, 22, 24, 27, 30], False)], 'why': 'sức mang: game không có sức nặng, chưa có tác dụng'},
    463: entry(list(THIEN_HA), 120, 60, 'hiệu ứng xấu trên thân ngắn đi 10 → 30%; từ thành 6 tăng sức tự tung yếu đi 10 → 15%'),
    464: entry(list(TU_HA), 120, 60, 'hiệu ứng mình gây dài thêm 10 → 30%; từ thành 6 tăng sức tự tung mạnh thêm 10 → 15%'),
    465: entry([KNOCK_T], 90, 180, 'bị đánh trúng thì 1 → 10% đẩy lùi kẻ đánh'),
    967: entry([KNOCK_T, DODGE_T], 90, 180, 'Triêm Y cộng né 10 → 60 điểm'),
    968: entry([KNOCK_T] + list(THIEN_HA), 90, 180, 'Triêm Y cộng Thiên Hà'),
    969: entry([KNOCK_T], 120, 180, 'Triêm Y (script server không có dòng Tử Hà)'),
    970: entry([KNOCK_T, DODGE_T] + list(THIEN_HA), 120, 180, 'Triêm Y cộng né 10 → 60 điểm và Thiên Hà'),
}
