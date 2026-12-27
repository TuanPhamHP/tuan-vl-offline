#!/usr/bin/env python3
"""
Tranh giao diện JX2 cho Rương chứa đồ, Hành trang, khung chat, sạp hàng và cửa sổ Chợ (chủ dự án 23/12/2026: "Rương đồ và ô đồ làm đúng thiết kế source offline, bao gồm
hình ảnh cũng như số lượng"). Giải các tệp .spr mà ini giao diện gốc trỏ tới (ui/d869935d rương, update_c/4b7593bb hành trang,
update_c/0fd2045a mở rộng hành trang) ra PNG trong Assets/Game/Art/Ui/Resources/Ui/Jx2/ (gitignore như mọi tài nguyên JX2), kèm .meta
sprite một ảnh, không mipmap. Nút có ba khung: <tên>.png thường, <tên>_1.png nhấn, <tên>_2.png rê chuột. Tọa độ đặt tranh lấy từ ini,
ghi ở Runtime/UI/Jx2Win.cs.

Chạy: python3 -I Tools/Jx2Gen/gen_ui.py
"""
import os
import sys
import uuid

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.expanduser('~/personal/jx2-assets/raw/uimage')
TOOLS = os.path.expanduser('~/personal/jx2-assets/tools')
OUT = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Jx2')
META_SRC = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Hud', 'de_icon.png.meta')
sys.path.insert(0, os.path.join(TOOLS, 'map'))
sys.path.insert(0, os.path.join(ROOT, 'Tools', 'UiIcons'))

# Tên trong game → (đường dẫn engine, mã băm tệp trong raw/uimage)
ART = {
    'box_frame': (r'\UImage\第三版\t通用\t图素\x小面版底图.spr', 'c21e8c53'),
    'box_back': (r'\UImage\第三版\t通用\t图素\b摆摊_箱子_店铺面版_底图.spr', '9f21cd84'),
    'bag_frame': (r'\UImage\第三版\b背包\b背包面版_底图.spr', 'f2342c39'),
    'bagext_frame': (r'\UImage\第三版\b背包\b背包扩展面版_底图.spr', 'c6566769'),
    'btn_slot': (r'\UImage\第三版\b背包\t图标按钮底图.spr', 'cd0e90c1'),
    'cell_glow': (r'\UImage\第三版\z主界面\a按钮\36x36光晃.spr', '3d25426e'),
    'page_box': (r'\UImage\第三版\t通用\t图素\x小黑框.spr', 'a5296b6e'),
    'coin_gold': (r'\UImage\第三版\t通用\t图素\j金币.spr', 'd48a89d4'),
    'coin_silver': (r'\UImage\第三版\t通用\t图素\y银币.spr', '766e5feb'),
    'coin_copper': (r'\UImage\第三版\t通用\t图素\t铜币.spr', '7202a630'),
    'btn_put_money': (r'\UImage\第三版\t通用\23x26按钮\m买入图标_a.spr', 'df7f80b9'),
    'btn_get_money': (r'\UImage\第三版\t通用\23x26按钮\m卖出图标_a.spr', '54425d15'),
    'btn_sort': (r'\UImage\第三版\t通用\a按钮\m每日指引.spr', '720eeba5'),
    'btn_split': (r'\UImage\第三版\t通用\23x26按钮\c折分图标-a.spr', 'e05991b3'),
    'btn_lock_box': (r'\UImage\第三版\t通用\a按钮\s锁关_储物箱_a.spr', '74c69c59'),
    'btn_password': (r'\UImage\第三版\t通用\23x26按钮\x修改密码图标_a.spr', '22c9a4e4'),
    'btn_prev': (r'\UImage\第三版\t通用\a按钮\x向左_a.spr', '05bab752'),
    'btn_next': (r'\UImage\第三版\t通用\a按钮\x向右_a.spr', '8791d2b6'),
    'btn_close': (r'\UImage\第三版\t通用\a按钮\g关闭_a.spr', 'ec149ecc'),
    'btn_exbag': (r'\UImage\第三版\t通用\a按钮\b背包图标_a.spr', 'bcbd6d44'),
    'btn_status': (r'\UImage\第三版\t通用\23x26按钮\k槐梧男_a.spr', 'df00aebd'),
    'btn_stall': (r'\UImage\第三版\t通用\23x26按钮\b摆摊图标_a.spr', 'a88f6489'),
    # Nút chữ của cửa sổ sạp hàng (ui/7bc72b99 người mua, ui/6b461df4 chủ sạp; chủ dự án 23/12/2026): nút 4 chữ 67 × 21, nút 2 chữ 47 × 21
    'btn_4': (r'\UImage\第三版\t通用\a按钮\4字按钮_a.spr', '4d7a4f42'),
    'btn_2': (r'\UImage\第三版\t通用\a按钮\2字按钮_a.spr', '6a161379'),
    'btn_item_lock': (r'\UImage\第三版\w物品锁定\装备锁定按钮.spr', '407a9a18'),
    # Khung chat (cửa sổ tin nhắn ui/181bce67, thanh nhập update_c/0c294e41, bảng biểu cảm ui/fb65a16c; chủ dự án 23/12/2026)
    'chat_tab': (r'\UImage\第三版\z主界面\a按钮\p频道分页_a.spr', 'bd14e7de'),
    'chat_up': (r'\UImage\第三版\t通用\a按钮\x向上_a.spr', '51485c80'),
    'chat_down': (r'\UImage\第三版\t通用\a按钮\x向下_a.spr', '08bcdada'),
    'chat_bottom': (r'\UImage\第三版\t通用\a按钮\x向下打开_a.spr', 'cde84feb'),
    'chat_size': (r'\UImage\第三版\t通用\a按钮\s上下滑动钮_a.spr', '8fe462cb'),
    'chat_emo': (r'\UImage\第三版\z主界面\a按钮\b表情图标_a.spr', '38578ed7'),
    'chat_bar': (r'\UImage\第三版\z主界面\t图素\l聊天输入框.spr', '7dcfb691'),
    'emo_frame': (r'\UImage\第三版\JOJO1\主界面聊天表情框\图标底图.spr', 'f31bf3cc'),
    # Cửa sổ Chợ, đấu giá (chủ dự án 24/12/2026 đưa ảnh cửa sổ Đấu giá của VLTK2 làm mẫu; JX2 offline không có cửa sổ này): khung lớn có
    # thanh tiêu đề của bảng quản lý bang hội 600 × 453, nút tab của khung lớn 76 × 24
    'dg_frame': (r'\UImage\第三版\b帮派\b帮会管理面版_底图1.spr', 'fbaf8bf7'),
    'tab_big': (r'\UImage\第三版\t通用\a按钮\d大面版分页按钮_a.spr', '24414e0e'),
    # Cửa sổ Thương Hải Châu (ini shiina/e1bf0ad9, 600 × 435; docs/thiet-ke/thuong-hai-chau.md): khung chung, nền lớn, nền vỏ sò của bảy ô,
    # ô châu, ô vuông, ô tròn, nền kết quả, nền tách, nút bốn chữ (khung 0 thường, 1 nhấn, 2 xám), khung chữ, mũi tên, nút hỏi
    'lp_frame': (r'\UImage\第三版\t通用\t图素\d底\底版_1.spr', '5fb43a84'),
    'lp_big': (r'\UImage\第三版\c沧海遗珠\大底版.spr', 'f18ba29c'),
    'lp_shell': (r'\UImage\第三版\c沧海遗珠\底版1.spr', '32507782'),
    'lp_slot': (r'\UImage\第三版\c沧海遗珠\水魂装备底.spr', '53ccd907'),
    'lp_cell': (r'\UImage\第三版\c沧海遗珠\装备底图-方.spr', 'fc28ff09'),
    'lp_round': (r'\UImage\第三版\c沧海遗珠\装备底图.spr', '944fcbc6'),
    'lp_base3': (r'\UImage\第三版\c沧海遗珠\底版3.spr', '09646086'),
    'lp_base2': (r'\UImage\第三版\c沧海遗珠\底版2.spr', '0fee7a04'),
    'lp_tab': (r'\UImage\第三版\c沧海遗珠\4字按钮.spr', 'c3cb8c3f'),
    'lp_inner': (r'\UImage\第三版\t通用\t图素\d底\内底_3.spr', '63615299'),
    'lp_arrow': (r'\UImage\第三版\j技能\w武功技能\e娥眉佛家\03_箭头.spr', '0ac4352e'),
    'btn_help': (r'\UImage\第三版\t通用\a按钮\w问号_a.spr', '462a8653'),
    # Nút mở bảng châu trong giao diện F3 (btnLeftPearl của client-pak/shiina/d7f84ff7.ini, tip "Thương Hải Châu")
    'btn_left_pearl': (r'\UImage\第三版\c沧海遗珠\官印按钮.spr', '1a8f5172'),
    # Ô số sát khí 1 tới 10 (cửa sổ [Momentum] của ui/4023ae09.txt, NumberImageRoot; 23 × 22, một tới ba khung 160 ms; Runtime/UI/HudSatKhi.cs)
    'sk_1': (r'\UImage\momentum_number\1.spr', 'f6ae46d1'),
    'sk_2': (r'\UImage\momentum_number\2.spr', 'f04838b8'),
    'sk_3': (r'\UImage\momentum_number\3.spr', 'f26a9aaf'),
    'sk_4': (r'\UImage\momentum_number\4.spr', 'cc757c96'),
    'sk_5': (r'\UImage\momentum_number\5.spr', 'ce17df7d'),
    'sk_6': (r'\UImage\momentum_number\6.spr', 'c831b164'),
    'sk_7': (r'\UImage\momentum_number\7.spr', 'c5dc134b'),
    'sk_8': (r'\UImage\momentum_number\8.spr', 'c7fef532'),
    'sk_9': (r'\UImage\momentum_number\9.spr', 'c1995719'),
    'sk_10': (r'\UImage\momentum_number\10.spr', '5624cf25'),
}

# Khung sáng theo cấp bộ châu: màu → mã băm tệp \UImage\第三版\c沧海遗珠\UI_框（绿/蓝/紫/金）.spr (tệp .frm trong raw/update_c)
RAW_UC = os.path.expanduser('~/personal/jx2-assets/raw/update_c')
GLOW = {'luc': '67e33823', 'lam': 'a8b7b867', 'tim': 'd1d63667', 'vang': '1a0528fb'}


def main():
    from spr import Spr
    from ui_icons import clean_meta
    os.makedirs(OUT, exist_ok=True)
    meta = clean_meta(open(META_SRC, encoding='utf-8').read()).replace('    enableMipMap: 1', '    enableMipMap: 0')
    n = 0
    for name, (_, key) in ART.items():
        s = Spr(open(os.path.join(RAW, key + '.spr'), 'rb').read())
        for i in range(min(s.frames, 3)):
            dst = os.path.join(OUT, name + ('' if i == 0 else '_%d' % i) + '.png')
            s.image(i, full=True).save(dst, optimize=True)
            if not os.path.exists(dst + '.meta'):
                open(dst + '.meta', 'w', encoding='utf-8').write(meta.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
            n += 1
    # Khung sáng quanh ô châu khi bộ châu đang kích hoạt (ImageEffectPath của ini shiina/e1bf0ad9: cấp bộ 1–2 lục, 3–5 lam, 6 tím,
    # 7 vàng), tệp .frm 22 khung 128 × 128 trong raw/update_c, ghi mỗi khung một tệp lp_glow_<màu>_<khung>.png
    for color, key in GLOW.items():
        s = Spr(open(os.path.join(RAW_UC, key + '.frm'), 'rb').read())
        for i in range(s.frames):
            dst = os.path.join(OUT, 'lp_glow_%s_%d.png' % (color, i))
            s.image(i, full=True).save(dst, optimize=True)
            if not os.path.exists(dst + '.meta'):
                open(dst + '.meta', 'w', encoding='utf-8').write(meta.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
            n += 1
    # Ô gõ chat: góc trên trái của thanh nhập JX2 (367 × 24; ô vuông kênh bên trái, mặt cười, bong bóng, phím Enter bên phải),
    # phần còn lại của tranh là thanh ô kỹ năng, game không dùng
    from PIL import Image
    src = os.path.join(OUT, 'chat_bar.png'); dst = os.path.join(OUT, 'chat_input.png')
    Image.open(src).crop((1, 1, 368, 25)).save(dst, optimize=True)
    if not os.path.exists(dst + '.meta'):
        open(dst + '.meta', 'w', encoding='utf-8').write(meta.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
    n += 1
    print('đã ghi %d tranh vào %s' % (n, OUT))


if __name__ == '__main__':
    main()
