#!/usr/bin/env python3
"""
Icon nút kiểu tiên hiệp cho giao diện (chủ dự án 22/12/2026: thay nút chữ bằng icon SVG nhỏ, vẽ dạng tiên hiệp).
Mỗi icon là một ấn tròn: nền ngọc theo loại việc có vân sáng, vòng vàng bốn mây cuộn, hình vẽ vàng kem có quầng sáng.
Viết SVG ở đây, dựng thành PNG nền trong suốt bằng Chrome headless (một trang lưới, chụp một lần rồi cắt), ghi vào
Assets/Game/Art/Ui/Resources/Ui/Icons/<tên>.png kèm .meta như tranh HUD. Runtime/UI/UiIcons.cs nạp theo tên và chọn icon theo chữ trên nút.

Chạy: python3 -I Tools/UiIcons/ui_icons.py [--only ten1,ten2] [--sheet đường/dẫn.png]
"""
import argparse
import os
import subprocess
import sys
import tempfile
import uuid

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Icons')
META_SRC = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Hud', 'de_icon.png.meta')
CHROME = '/usr/bin/google-chrome'
PX = 128

# Màu nền ngọc theo loại việc: (giữa, mép)
TONE = {
    'ngoc': ('#3f9a86', '#0a2621'),    # hành động thường
    'lam': ('#4a78c0', '#0a1733'),     # di chuyển, xem, điều hướng
    'son': ('#b5443c', '#2b0909'),     # bỏ, phá, đóng
    'tim': ('#8452c0', '#1b0b30'),     # võ công, mật tịch, tu luyện
    'ho': ('#8f5a16', '#1e0f03'),      # tiền, mua bán
}

DARK = '#2a1606'


def S(d, w=5.0):
    """Nét vẽ: viền nâu đậm bên dưới, nét vàng bên trên"""
    return (f'<path d="{d}" fill="none" stroke="{DARK}" stroke-width="{w + 3.2}" stroke-linecap="round" stroke-linejoin="round"/>'
            f'<path d="{d}" fill="none" stroke="url(#gl)" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"/>')


def F(d, extra=''):
    """Khối tô vàng kem viền nâu"""
    return f'<path d="{d}" class="g" {extra}/>'


def C(cx, cy, r):
    return f'<circle cx="{cx}" cy="{cy}" r="{r}" class="g"/>'


def D(d):
    """Khối tô nâu đậm (lỗ, khe)"""
    return f'<path d="{d}" fill="{DARK}"/>'


def coin(cx, cy, r):
    h = r * 0.34
    return C(cx, cy, r) + f'<circle cx="{cx}" cy="{cy}" r="{r * 0.72}" fill="none" stroke="{DARK}" stroke-width="1.2" opacity="0.7"/>' + \
        D(f'M{cx - h} {cy - h}h{2 * h}v{2 * h}h{-2 * h}z')


def chest(y=56, w=44, h=20):
    x = 50 - w / 2
    return (F(f'M{x} {y}L{x} {y - 6}Q50 {y - 19} {x + w} {y - 6}L{x + w} {y}Z') +
            F(f'M{x} {y}h{w}v{h}a2 2 0 0 1 -2 2h{-w + 4}a2 2 0 0 1 -2 -2z') +
            S(f'M{x + 8} {y - 9}V{y + h}M{x + w - 8} {y - 9}V{y + h}', 1.4) +
            F(f'M46 {y - 4}h8v9h-8z') + D(f'M49 {y - 1}h2v4h-2z'))


def arrow(x, y1, y2, w=5):
    """Mũi tên dọc từ y1 tới y2 (y2 > y1 là chỉ xuống)"""
    k = 7 if y2 > y1 else -7
    return S(f'M{x} {y1}V{y2}M{x - 7} {y2 - k}L{x} {y2}L{x + 7} {y2 - k}', w)


def star4(cx, cy, r):
    q = r * 0.28
    return F(f'M{cx} {cy - r}L{cx + q} {cy - q}L{cx + r} {cy}L{cx + q} {cy + q}L{cx} {cy + r}L{cx - q} {cy + q}L{cx - r} {cy}L{cx - q} {cy - q}Z')


def bolt(cx=66, cy=68, k=1.0):
    """Tia chớp nhỏ góc dưới phải (bán nhanh, phân giải nhanh)"""
    p = [(4, -12), (-5, 2), (0, 2), (-3, 12), (6, -2), (1, -2)]
    d = 'M' + 'L'.join(f'{cx + x * k} {cy + y * k}' for x, y in p) + 'Z'
    return F(d)


def person(cx=46, cy=50, k=1.0):
    return C(cx, cy - 12 * k, 8 * k) + F(f'M{cx - 15 * k} {cy + 18 * k}Q{cx - 15 * k} {cy}  {cx} {cy}Q{cx + 15 * k} {cy} {cx + 15 * k} {cy + 18 * k}Z')


def scroll(extra=''):
    return (F('M30 30h40v40h-40z') + F('M27 26h46a4 4 0 0 1 0 8h-46a4 4 0 0 1 0-8z') + F('M27 66h46a4 4 0 0 1 0 8h-46a4 4 0 0 1 0-8z') +
            S('M37 42h26M37 50h20M37 58h24', 1.6) + extra)


def gate():
    return (F('M22 40L50 24L78 40L72 42L50 31L28 42Z') + F('M30 42h40v5h-40z') +
            F('M33 47h8v27h-8zM59 47h8v27h-8z') + F('M41 50h18v24h-4v-12a5 5 0 0 0 -10 0v12h-4z'))


def book_open():
    return (F('M50 34Q38 26 24 30V70Q38 66 50 74Q62 66 76 70V30Q62 26 50 34Z') + S('M50 35V72', 1.6) +
            S('M30 40Q38 38 45 42M30 50Q38 48 45 52M55 42Q62 38 70 40M55 52Q62 48 70 50', 1.3))


def book_closed():
    return F('M30 26h34a4 4 0 0 1 4 4v42h-36a4 4 0 0 1 -4 -4v-38a4 4 0 0 1 4 -4z') + S('M34 26V72M40 40h20M40 48h14', 1.6)


def checkbox(x, y, s, mark=True):
    r = F(f'M{x} {y}h{s}v{s}h{-s}z')
    if mark:
        r += S(f'M{x + s * 0.2} {y + s * 0.52}L{x + s * 0.42} {y + s * 0.74}L{x + s * 0.82} {y + s * 0.24}', 3)
    return r


def hammer():
    return (S('M38 66L62 42', 6) +
            F('M52 26L70 44L64 50L46 32Z') + F('M50 30l-6 6 6 6 6-6z'))


def anvil():
    return F('M24 46h46q4 0 6 4l-14 4v6h6v8h-34v-8h6v-6q-10-2-16-8z')


def dice():
    return (F('M50 24L74 36V62L50 76L26 62V36Z') + S('M26 36L50 48L74 36M50 48V76', 1.6) +
            f'<circle cx="50" cy="36" r="3.2" fill="{DARK}"/><circle cx="36" cy="52" r="3" fill="{DARK}"/><circle cx="40" cy="62" r="3" fill="{DARK}"/>'
            f'<circle cx="60" cy="52" r="3" fill="{DARK}"/><circle cx="66" cy="62" r="3" fill="{DARK}"/>')


SWORD = F('M50 16L55 24V58H45V24Z') + F('M36 58h28v5h-28z') + F('M46 63h8v10h-8z') + C(50, 77, 3.5)

# Tên icon → (màu nền, hình vẽ)
G = {
    # Tiền, mua bán
    'gui_tien': ('ho', chest(58) + arrow(50, 18, 40)),
    'rut_tien': ('ho', chest(62) + arrow(50, 42, 18)),
    'gui_het': ('ho', chest(60) + arrow(40, 18, 40, 4.4) + arrow(60, 18, 40, 4.4)),
    'rut_het': ('ho', chest(62) + arrow(40, 42, 18, 4.4) + arrow(60, 42, 18, 4.4)),
    'tien': ('ho', coin(42, 54, 16) + coin(60, 40, 12)),
    'mua': ('ho', F('M38 38Q50 32 62 38L58 44Q76 56 68 70Q50 80 32 70Q24 56 42 44Z') + S('M40 41H60', 2) +
            coin(50, 60, 8)),
    'ban': ('ho', coin(42, 56, 16) + S('M54 42L70 26M60 26H70V36', 4.4)),
    'ban_nhanh': ('ho', coin(38, 58, 12) + coin(52, 44, 12) + coin(36, 36, 9) + bolt(68, 66)),
    'giao_dich': ('ho', coin(36, 40, 11) + coin(64, 60, 11) + S('M52 32Q66 32 68 46M48 68Q34 68 32 54', 3.6) +
                  S('M64 42L68 47L72 42M28 58L32 53L36 58', 3)),
    # Rương, đồ
    'mo_trang': ('ho', C(38, 40, 11) + D('M34.5 36.5h7v7h-7z') + S('M46 48L70 72M60 62L66 56M66 68L72 62', 5)),
    'mo': ('ngoc', S('M30 40L24 26M50 34V20M70 40L76 26', 3) + chest(64)),
    'mo_het': ('ngoc', S('M30 40L24 26M50 34V20M70 40L76 26', 3) + chest(64) + bolt(70, 72, 0.8)),
    'phan_giai': ('son', hammer() + star4(34, 70, 8) + star4(26, 54, 5) + star4(46, 76, 4)),
    'phan_giai_nhanh': ('son', hammer() + star4(32, 70, 7) + star4(26, 54, 4.5) + bolt(66, 70, 0.9)),
    'sua': ('ngoc', anvil() + S('M58 22L44 36', 5) + F('M52 16l12 12-6 6-12-12z')),
    'ren': ('ngoc', anvil() + star4(68, 30, 7) + star4(56, 24, 4)),
    'cuong_hoa': ('tim', F('M50 22Q66 40 62 56Q60 70 50 74Q40 70 38 56Q34 40 50 22Z') + D('M50 44Q57 54 54 62Q52 67 50 68Q48 67 46 62Q43 54 50 44Z') +
                  S('M30 36L30 24M26 28L30 24L34 28M70 36L70 24M66 28L70 24L74 28', 2.6)),
    'kham': ('tim', F('M50 24L70 42L50 76L30 42Z') + S('M30 42H70M40 42L50 24L60 42L50 76L40 42', 1.5)),
    'mac': ('ngoc', F('M38 26L50 32L62 26L76 36L70 46L64 42V74H36V42L30 46L24 36Z') + S('M50 32V74M44 32L50 44L56 32', 1.6)),
    'qua': ('ngoc', F('M28 44h44v10h-44z') + F('M32 54h36v20h-36z') + S('M50 44V74', 3) +
            F('M50 44Q38 26 32 36Q30 44 50 44ZM50 44Q62 26 68 36Q70 44 50 44Z')),
    'dung': ('ngoc', star4(50, 48, 22) + star4(70, 26, 7) + star4(28, 72, 6)),
    'uong': ('ngoc', C(50, 58, 16) + C(50, 34, 9) + F('M47 20h6v6h-6z') + S('M42 44Q50 48 58 44', 2) + S('M57 24Q66 20 70 28', 2)),
    'trong': ('ngoc', S('M50 74V46', 4) + F('M50 50Q32 50 28 34Q46 32 50 50Z') + F('M50 44Q54 26 72 26Q70 44 50 44Z') + S('M30 74H70', 3)),
    # Sách, võ công
    'mang': ('tim', book_open()),
    'cat': ('tim', book_closed() + arrow(70, 50, 76, 3.6)),
    'luyen_ky': ('tim', S('M28 40Q50 14 72 40', 2.2) + C(50, 34, 7) + F('M50 42Q62 42 62 56L72 66Q50 74 28 66L38 56Q38 42 50 42Z')),
    'xep_chieu': ('tim', F('M28 28h19v19h-19zM53 28h19v19h-19zM28 53h19v19h-19z') + F('M53 53h19v19h-19z', 'opacity="0.55"')),
    'bai_su': ('tim', F('M30 54h40q-2 16-20 18q-18-2-20-18z') + F('M26 50h48v5h-48z') + S('M36 72L32 78M64 72L68 78', 3) +
               S('M42 48V26M50 48V22M58 48V26', 2.2) + S('M42 24Q38 20 42 16M58 24Q62 20 58 16M50 20Q46 16 50 12', 1.4)),
    'theo': ('tim', SWORD),
    # Di chuyển, điều hướng
    'di_toi': ('lam', F('M36 62q-7-2-6-12q2-10 8-8q6 3 4 12q-1 9-6 8z') + C(34, 38, 2.6) + C(39, 37, 2.4) + C(43, 39, 2.2) +
               F('M62 50q-7-2-6-12q2-10 8-8q6 3 4 12q-1 9-6 8z') + C(60, 26, 2.6) + C(65, 25, 2.4) + C(69, 27, 2.2)),
    'than_hanh': ('lam', F('M26 30L42 24L58 30L74 24V70L58 76L42 70L26 76Z') + S('M42 24V70M58 30V76', 1.4) +
                  S('M32 62Q40 52 48 56T66 38', 2.4) + star4(66, 38, 5)),
    've_thanh': ('lam', gate()),
    'vao': ('lam', gate() + arrow(50, 54, 72, 3.4)),
    'thoat': ('son', F('M30 24h26v52h-26z') + C(50, 52, 2.4) + S('M58 50H76M70 44L76 50L70 56', 4)),
    'truoc': ('lam', S('M58 30L40 50L58 70', 7)),
    'sau': ('lam', S('M42 30L60 50L42 70', 7)),
    'len_ngua': ('lam', F('M34 74Q36 56 44 46L40 30L48 36Q58 26 68 30Q74 34 74 42L70 48Q66 46 62 48L64 74Z') + D('M58 38a2.4 2.4 0 1 0 0.1 0z') +
                 S('M48 36Q44 50 40 52', 1.4)),
    # Nhiệm vụ
    'nhan': ('ngoc', scroll(S('M64 56V72M56 64H72', 4))),
    'tra': ('ngoc', scroll(S('M56 64L62 70L74 56', 4))),
    'bo': ('son', scroll(S('M58 58L72 72M72 58L58 72', 4))),
    'ke_lai': ('lam', F('M26 32h48a4 4 0 0 1 4 4v24a4 4 0 0 1 -4 4h-26l-12 10v-10h-10a4 4 0 0 1 -4 -4v-24a4 4 0 0 1 4 -4z') +
               f'<circle cx="38" cy="48" r="3.4" fill="{DARK}"/><circle cx="50" cy="48" r="3.4" fill="{DARK}"/><circle cx="62" cy="48" r="3.4" fill="{DARK}"/>'),
    'nop': ('ngoc', S('M24 56V70H76V56', 4) + arrow(50, 22, 54, 5)),
    'hoi_sinh': ('ngoc', F('M50 26Q60 40 50 62Q40 40 50 26Z') + F('M50 62Q36 40 26 44Q30 60 50 62Z') + F('M50 62Q64 40 74 44Q70 60 50 62Z') +
                 F('M50 64Q32 56 22 58Q34 72 50 68Q66 72 78 58Q68 56 50 64Z')),
    # Chọn, xác nhận
    'xac_nhan': ('ngoc', S('M28 52L44 66L72 34', 7)),
    'dong': ('son', S('M32 32L68 68M68 32L32 68', 7)),
    'chon': ('ngoc', checkbox(30, 30, 40)),
    'chon_het': ('ngoc', checkbox(24, 24, 22) + checkbox(54, 24, 22) + checkbox(24, 54, 22) + checkbox(54, 54, 22)),
    'bo_chon': ('lam', F('M30 30h40v40h-40z') + S('M40 50H60', 4)),
    'tat_ca': ('lam', star4(36, 36, 10) + star4(64, 36, 10) + star4(36, 64, 10) + star4(64, 64, 10)),
    'them': ('ngoc', S('M50 28V72M28 50H72', 7)),
    'bot': ('son', S('M28 50H72', 7)),
    'x2': ('ho', '<text x="50" y="64" text-anchor="middle" font-family="Georgia,serif" font-weight="bold" font-size="40" class="g" stroke-width="1.6">×2</text>'),
    'dung_lai': ('son', F('M32 32h36v36h-36z')),
    'choi': ('ngoc', dice()),
    'ngau_nhien': ('lam', dice()),
    'doi': ('lam', S('M30 46Q32 28 50 28Q62 28 68 38M70 54Q68 72 50 72Q38 72 32 62', 4.4) + S('M62 38H70V30M38 62H30V70', 4)),
    'dem_lai': ('lam', S('M68 50A18 18 0 1 1 60 35', 5) + F('M54 26L70 30L62 44Z')),
    'luu': ('son', F('M40 22h20v14h-20z') + F('M34 36h32v10h-32z') + F('M28 46h44v26h-44z') + S('M38 56h24M38 64h24M50 52V70', 1.8)),
    # Nhân vật, tổ đội
    'tao_moi': ('ngoc', person(44, 52) + S('M66 30V48M57 39H75', 4)),
    'goi': ('ngoc', S('M44 30V74M30 44H58', 5) + C(44, 26, 6) + S('M66 30V46M58 38H74', 3.6)),
    'nam': ('lam', f'<circle cx="44" cy="56" r="15" fill="none" stroke="{DARK}" stroke-width="9"/><circle cx="44" cy="56" r="15" fill="none" stroke="url(#gl)" stroke-width="5.4"/>' +
            S('M55 45L70 30M58 30H70V42', 5)),
    'nu': ('son', f'<circle cx="50" cy="40" r="15" fill="none" stroke="{DARK}" stroke-width="9"/><circle cx="50" cy="40" r="15" fill="none" stroke="url(#gl)" stroke-width="5.4"/>' +
           S('M50 55V76M41 66H59', 5)),
    'dau': ('ngoc', F('M50 24L76 50L50 76L24 50Z') + star4(50, 50, 12)),
    # Mục menu, tab
    'nhan_vat': ('lam', person(50, 54, 1.15)),
    'nhiem_vu': ('ngoc', scroll()),
    'tui': ('ho', F('M38 38Q50 32 62 38L58 44Q76 56 68 70Q50 80 32 70Q24 56 42 44Z') + S('M40 41H60', 2) + star4(50, 60, 7)),
    'loi_dai': ('son', '<g transform="rotate(42 50 50)">' + SWORD + '</g><g transform="rotate(-42 50 50)">' + SWORD + '</g>'),
    'auto': ('tim', C(50, 50, 22) + D('M50 28A22 22 0 0 1 50 72A11 11 0 0 1 50 50A11 11 0 0 0 50 28Z') +
             f'<circle cx="50" cy="39" r="3.6" fill="{DARK}"/>' + C(50, 61, 3.6)),
    'cai_dat': ('lam', F('M41 24H59L76 41V59L59 76H41L24 59V41Z') + D('M50 39a11 11 0 1 0 0.1 0z') + C(50, 50, 5) +
                S('M44 30H56M44 70H56M30 44V56M70 44V56', 2.2)),
    'hien_thi': ('lam', F('M20 50Q50 22 80 50Q50 78 20 50Z') + D('M50 38a12 12 0 1 0 0.1 0z') + C(50, 50, 7) + D('M50 46.5a3.5 3.5 0 1 0 0.1 0z')),
}

HEAD = '''<defs>
<radialGradient id="bg" cx="42%" cy="36%" r="70%"><stop offset="0" stop-color="{a}"/><stop offset="1" stop-color="{b}"/></radialGradient>
<radialGradient id="mist" cx="35%" cy="28%" r="45%"><stop offset="0" stop-color="#ffffff" stop-opacity="0.28"/><stop offset="1" stop-color="#ffffff" stop-opacity="0"/></radialGradient>
<linearGradient id="ring" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff2bf"/><stop offset="0.45" stop-color="#e8b850"/><stop offset="1" stop-color="#8c5a1a"/></linearGradient>
<linearGradient id="gl" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff8dc"/><stop offset="0.55" stop-color="#f6d47a"/><stop offset="1" stop-color="#d49a36"/></linearGradient>
<filter id="glow" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="3.2"/></filter>
<style>.g{{fill:url(#gl);stroke:{dark};stroke-width:1.7;stroke-linejoin:round}}</style>
</defs>'''


def cloud(angle):
    """Mây cuộn như ý đặt trên vòng vàng ở góc angle (độ)"""
    return (f'<g transform="rotate({angle} 50 50) translate(50 7.5)">'
            f'<path d="M-7 1.5a4 4 0 0 1 3.5-5.5a4.6 4.6 0 0 1 7 0a4 4 0 0 1 3.5 5.5z" fill="url(#ring)" stroke="{DARK}" stroke-width="0.9"/>'
            f'<path d="M-3.2 0.6a1.8 1.8 0 1 1 2.4 -1.6M3.2 0.6a1.8 1.8 0 1 0 -2.4 -1.6" fill="none" stroke="{DARK}" stroke-width="0.8"/></g>')


def svg(name):
    tone, glyph = G[name]
    a, b = TONE[tone]
    parts = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{PX}" height="{PX}" viewBox="0 0 100 100">',
             HEAD.format(a=a, b=b, dark=DARK),
             '<circle cx="50.8" cy="51.6" r="46" fill="#000" opacity="0.35"/>',
             '<circle cx="50" cy="50" r="43" fill="url(#bg)"/>',
             '<circle cx="50" cy="50" r="43" fill="url(#mist)"/>',
             '<circle cx="50" cy="50" r="43" fill="none" stroke="url(#ring)" stroke-width="5"/>',
             f'<circle cx="50" cy="50" r="45.6" fill="none" stroke="{DARK}" stroke-width="0.9" opacity="0.8"/>',
             '<circle cx="50" cy="50" r="37.6" fill="none" stroke="#f6d47a" stroke-width="0.9" opacity="0.5"/>']
    parts += [cloud(a) for a in (45, 135, 225, 315)]
    parts.append(f'<g filter="url(#glow)" opacity="0.6">{glyph.replace("url(#gl)", "#fff0b0").replace(DARK, "#fff0b0")}</g>')
    parts.append(glyph)
    parts.append('</svg>')
    out = ''.join(parts)
    # Các SVG nằm chung một trang khi dựng: id gradient, bộ lọc và lớp kiểu phải riêng từng icon, không thì trang lấy định nghĩa đầu tiên
    for k in ('bg', 'mist', 'ring', 'gl', 'glow'):
        out = out.replace(f'id="{k}"', f'id="{k}_{name}"').replace(f'url(#{k})', f'url(#{k}_{name})')
    return out.replace('class="g"', f'class="g_{name}"').replace('.g{', f'.g_{name}{{')


def clean_meta(src):
    """Meta của tranh HUD (sprite, không mipmap, alpha là trong suốt) bỏ bảng khung cắt: một sprite cả ảnh, guid để điền"""
    out, skip = [], None
    for l in src.splitlines(True):
        if skip is not None:
            if l.startswith(' ' * skip + '-') or l.startswith(' ' * (skip + 1)):
                continue
            skip = None
        if l.startswith('guid:'):
            out.append('guid: GUID\n'); continue
        if l.startswith('  internalIDToNameTable:'):
            out.append('  internalIDToNameTable: []\n'); skip = 2; continue
        if l.startswith('    sprites:'):
            out.append('    sprites: []\n'); skip = 4; continue
        if l.startswith('    nameFileIdTable:'):
            out.append('    nameFileIdTable: {}\n'); skip = 4; continue
        if l.startswith('  spriteMode:'):
            l = '  spriteMode: 1\n'
        if l.startswith('    enableMipMap:'):
            l = '    enableMipMap: 1\n'    # icon 128 điểm ảnh thu về 28–40: có mipmap thì không răng cưa
        out.append(l)
    return ''.join(out)


def render(names, sheet=None):
    cols = 8
    rows = (len(names) + cols - 1) // cols
    html = ['<html><body style="margin:0;background:transparent;display:grid;grid-template-columns:repeat(%d,%dpx);grid-auto-rows:%dpx">' % (cols, PX, PX)]
    html += [svg(n) for n in names]
    html.append('</body></html>')
    with tempfile.TemporaryDirectory() as tmp:
        hp = os.path.join(tmp, 'icons.html')
        with open(hp, 'w', encoding='utf-8') as f:
            f.write(''.join(html))
        png = os.path.join(tmp, 'sheet.png')
        subprocess.run([CHROME, '--headless=new', '--disable-gpu', '--hide-scrollbars', '--default-background-color=00000000',
                        f'--window-size={cols * PX},{rows * PX}', f'--screenshot={png}', 'file://' + hp],
                       check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=120)
        from PIL import Image
        im = Image.open(png).convert('RGBA')
        if sheet:
            bg = Image.new('RGBA', im.size, (30, 26, 22, 255))
            bg.alpha_composite(im)
            bg.save(sheet)
        os.makedirs(OUT, exist_ok=True)
        meta = clean_meta(open(META_SRC, encoding='utf-8').read())
        for i, n in enumerate(names):
            x, y = (i % cols) * PX, (i // cols) * PX
            dst = os.path.join(OUT, n + '.png')
            im.crop((x, y, x + PX, y + PX)).save(dst, optimize=True)
            mp = dst + '.meta'
            if not os.path.exists(mp):
                open(mp, 'w', encoding='utf-8').write(meta.replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
    print('đã ghi %d icon vào %s' % (len(names), OUT))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--only', default='')
    ap.add_argument('--sheet', default='')
    a = ap.parse_args()
    names = [n for n in a.only.split(',') if n] or list(G)
    bad = [n for n in names if n not in G]
    if bad:
        sys.exit('không có icon: ' + ', '.join(bad))
    render(names, a.sheet or None)


if __name__ == '__main__':
    main()
