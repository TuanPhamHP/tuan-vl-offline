#!/usr/bin/env python3
"""
Tranh giao diện JX2 cho Rương chứa đồ, Hành trang, khung chat, sạp hàng và cửa sổ Chợ (chủ dự án 23/12/2026: "Rương đồ và ô đồ làm đúng thiết kế source offline, bao gồm
hình ảnh cũng như số lượng"). Giải các tệp .spr mà ini giao diện gốc trỏ tới (ui/d869935d rương, update_c/4b7593bb hành trang,
update_c/0fd2045a mở rộng hành trang; màn chọn nhân vật ui/fb1b47c4, hàm cs_art) ra PNG trong Assets/Game/Art/Ui/Resources/Ui/Jx2/ (gitignore như mọi tài nguyên JX2), kèm .meta
sprite một ảnh, không mipmap. Nút có ba khung: <tên>.png thường, <tên>_1.png nhấn, <tên>_2.png rê chuột. Tọa độ đặt tranh lấy từ ini,
ghi ở Runtime/UI/Jx2Win.cs.

Chạy: python3 -I Tools/Jx2Gen/gen_ui.py (thêm đối số tuao thì chỉ ghi tranh của Tủ áo)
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
    # Màn chọn nhân vật (cửa sổ [SelRole] của ui/fb1b47c4.txt; chủ dự án 27/12/2026 chọn làm theo màn chọn nhân vật JX2; Runtime/UI/CharSelect.cs):
    # nút Bắt đầu [Ok] 170 × 29, Tạo mới nhân vật [New], Xóa nhân vật [Del], Trở lại [Cancel] 124 × 24 (chữ Việt vẽ sẵn trong tranh của
    # client), khung sáng ô nhân vật đang chọn 123 × 74 (ui/d26affd8)
    'cs_ok': (r'\UImage\第三版\d登陆界面\k开始游戏\k开始游戏_a.spr', '81db7016'),
    'cs_new': (r'\UImage\第三版\d登陆界面\y以有角色\x新建人物_a.spr', '4a6104a8'),
    'cs_del': (r'\UImage\第三版\d登陆界面\y以有角色\s删除人物_a.spr', '2732fe88'),
    'cs_back': (r'\UImage\第三版\d登陆界面\x新建角色\h后退_a.spr', 'c1a62d89'),
    'cs_ring': (r'\UImage\第三版\JOJO1\登陆界面\选中光圈.spr', 'f75ed1ba'),
    # Tủ áo Thiên Biến Tiếu (ini ui/b22321f7 khung, ui/b63938da [PlayerExhibit] và dải mua; chủ dự án 29/12/2026 đưa ảnh bảng của bản JX2
    # điện thoại làm mẫu; Runtime/UI/Panels/TuAoPanel.Khung.cs): nút xoay trái, xoay phải dưới khung mặc thử 30 × 29 (z左转_a, y右转_a), nút
    # thẻ của khung 83 × 34 (分页按钮: khung 0 thường, 1 đang chọn, 2 rê chuột)
    'tuao_rot_l': (r'\UImage\第三版\t通用\a按钮\z左转_a.spr', '33fe0869'),
    'tuao_rot_r': (r'\UImage\第三版\t通用\a按钮\y右转_a.spr', '80712825'),
    'tuao_tab': (r'\UImage\第三版\s收藏界面\分页按钮.spr', '4a1a8397'),
}
# Tranh nằm trong raw/shiina (gói riêng của bản offline): ô đánh dấu hạn mua 1 Tuần, 1 Tháng, Vĩnh cửu của Tủ áo 17 × 17 ([btnSellType_*] của
# ui/b63938da, d对勾_无有a: khung 0 trống, 1 có dấu)
ART_SHIINA = {
    'tuao_check': (r'\UImage\第三版\t通用\a按钮\d对勾_无有a.spr', '0eb70191'),
}

# Tranh màn chọn nhân vật phải cắt, ghép lại (cs_*): tên → (đường dẫn engine, mã băm tệp trong raw/uimage)
CS_SRC = {
    # Khung [SelRole] 794 × 435: chỉ có tấm "Chọn nhân vật" ba ô ở góc phải trên (646..794, 1..281), phần còn lại trong suốt
    'frame': (r'\UImage\第三版\d登陆界面\y以有角色\y以有角色底框.spr', '6accd327'),
    # Cửa sổ báo tin của màn đăng nhập (ui/83a1ad7d [Init]): khung tối viền mây 354 × 169 giữa tranh 800 × 600
    'tip': (r'\UImage\第三版\JOJO1\登陆界面\登陆信息提示窗.spr', 'ae6b9ddd'),
    # Khung chọn máy chủ (ui/7676fac8): dưới khung là hai thanh ô gõ Tài khoản, Mật khẩu (y 363..389, 389..415)
    'srv': (r'\UImage\第三版\d登陆界面\d登陆服务器\d登陆服务器_底框.spr', 'f1dad3d1'),
}
# Tranh nền của [SelRole] (LoginBg=Login3 trong ui/46ef3b3b.txt: x新建角色_背景图1024.jpg, mọi độ phân giải từ 1024 dùng chung tranh này)
CS_BG = (r'\UImage\第三版\d登陆界面\x新建角色\x新建角色_背景图1024.jpg', 'd0f28996')


def cs_art(Spr, meta):
    """
    Tranh màn chọn nhân vật cắt từ tranh client, để CharSelect giãn được theo màn ngang và màn dọc (cắt 9 mảnh):
    cs_panel tấm "Chọn nhân vật" đã xóa chữ tiêu đề và ba ô (nền trơn ở giữa, hoa văn ở bốn góc), cs_title chữ tiêu đề kèm dải nền,
    cs_slot một ô nhân vật trống, cs_tip khung báo tin, cs_input thanh ô gõ không kèm chữ (hai đầu kim cương cộng thân thanh), cs_bg
    tranh nền chép nguyên tệp jpg. Meta của nhóm này cho bản web tới 1024 điểm ảnh (meta mẫu chỉ 256), để tranh nền phủ cả màn hình và
    số cắt 9 mảnh khớp cỡ tranh
    """
    from PIL import Image
    big = meta.replace('    maxTextureSize: 256', '    maxTextureSize: 1024')
    n = 0

    def save(img, name):
        nonlocal n
        dst = os.path.join(OUT, name + '.png')
        img.save(dst, optimize=True)
        if not os.path.exists(dst + '.meta'):
            open(dst + '.meta', 'w', encoding='utf-8').write(big.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
        n += 1

    def spr(key):
        return Spr(open(os.path.join(RAW, CS_SRC[key][1] + '.spr'), 'rb').read()).image(0, full=True).convert('RGBA')

    panel = spr('frame').crop((646, 1, 794, 281))      # 148 × 280
    save(panel.crop((18, 4, 130, 28)), 'cs_title')      # chữ "Chọn nhân vật" (cả dấu nặng) trên dải nền tiêu đề
    save(panel.crop((15, 41, 132, 106)), 'cs_slot')     # ô đầu tiên, 117 × 65
    px = panel.load()
    # Dải tiêu đề đồng màu theo hàng: chép cột 128 (ngoài chữ) đè lên phần có chữ và bóng chữ
    for y in range(4, 28):
        for x in range(19, 128):
            px[x, y] = px[128, y]
    # Ba ô: lấp bằng màu nền trơn của tấm
    flat = px[10, 120]
    for y in range(41, 254):
        for x in range(15, 132):
            px[x, y] = flat
    save(panel, 'cs_panel')
    tip = spr('tip')
    save(tip.crop(tip.getbbox()), 'cs_tip')             # 354 × 169
    srv = spr('srv')
    bar = Image.new('RGBA', (17 + 140 + 14, 26))
    bar.paste(srv.crop((272, 363, 289, 389)), (0, 0))
    bar.paste(srv.crop((352, 363, 492, 389)), (17, 0))
    bar.paste(srv.crop((492, 363, 506, 389)), (157, 0))
    save(bar, 'cs_input')
    dst = os.path.join(OUT, 'cs_bg.jpg')
    with open(os.path.join(RAW, CS_BG[1] + '.jpg'), 'rb') as f, open(dst, 'wb') as o:
        o.write(f.read())
    if not os.path.exists(dst + '.meta'):
        open(dst + '.meta', 'w', encoding='utf-8').write(big.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
    return n + 1

# Khung sáng theo cấp bộ châu: màu → mã băm tệp \UImage\第三版\c沧海遗珠\UI_框（绿/蓝/紫/金）.spr (tệp .frm trong raw/update_c)
RAW_UC = os.path.expanduser('~/personal/jx2-assets/raw/update_c')
GLOW = {'luc': '67e33823', 'lam': 'a8b7b867', 'tim': 'd1d63667', 'vang': '1a0528fb'}


def main():
    from spr import Spr
    from ui_icons import clean_meta
    os.makedirs(OUT, exist_ok=True)
    meta = clean_meta(open(META_SRC, encoding='utf-8').read()).replace('    enableMipMap: 1', '    enableMipMap: 0')
    n = 0
    # "tuao": chỉ ghi tranh của Tủ áo (tuao_*), không ghi đè tranh đã có của bảng khác
    only = sys.argv[1] if len(sys.argv) > 1 else None
    shiina = os.path.join(os.path.dirname(RAW), 'shiina')
    for name, (_, key) in list(ART.items()) + list(ART_SHIINA.items()):
        if only and not name.startswith(only + '_'):
            continue
        src = os.path.join(shiina if name in ART_SHIINA else RAW, key + '.spr')
        s = Spr(open(src, 'rb').read())
        for i in range(min(s.frames, 3)):
            dst = os.path.join(OUT, name + ('' if i == 0 else '_%d' % i) + '.png')
            s.image(i, full=True).save(dst, optimize=True)
            if not os.path.exists(dst + '.meta'):
                open(dst + '.meta', 'w', encoding='utf-8').write(meta.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
            n += 1
    if only:
        print('đã ghi %d tranh vào %s' % (n, OUT))
        return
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
    n += cs_art(Spr, meta)
    print('đã ghi %d tranh vào %s' % (n, OUT))


if __name__ == '__main__':
    main()
