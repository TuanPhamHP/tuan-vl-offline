# Dựng mockup tấm hội thoại NPC: python3 -I build.py   (ra mockup/hoi-thoai-npc.html, mở kèm ?man=ngang|nho|doc|pc&mau=sugia|nhieuviec|thoren|baisu)
import base64, io, json, os
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/'
R = H + '../../../../'
UI = R + 'Assets/Game/Art/Ui/Resources/Ui/'
PACK = R + 'Assets/Game/Art/Items/Pack/'
FONT = R + 'Assets/Game/Fonts/Resources/Fonts/'
o = {}


def put(k, im, q=90):
    b = io.BytesIO()
    im.save(b, 'WEBP', quality=q)
    o[k] = 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()


for n in ('mep_tam', 'quai_keo', 'nen_hang'):
    put(n, Image.open(H + '../ui/' + n + '.png'), 96)
put('nut_vang', Image.open(UI + 'PhucLoi/nut_vang.png'), 94)
put('khung_chan_dung', Image.open(UI + 'Hud/khung_chan_dung.png'))
for n in 'nhan tra dong mua ren sua phan_giai bai_su truoc sau len_ngua'.split():
    put('i_' + n, Image.open(UI + 'Icons/' + n + '.png'))
for n in 't7_sword t7_armor t7_helm t7_pants t7_ring t7_saber giay_giam_dinh'.split():
    put(n, Image.open(PACK + n + '_s.png'))
# Nền cảnh: ảnh hiện trạng, bỏ hai dải đen, che hộp thoại cũ bằng nền gạch soi gương
g = Image.open(H + '../hien-trang-hoi-thoai.png').convert('RGB')
x0, y0, x1, y1 = 1036, 268, 1834, 842
vien = g.crop((845, 330, 1036, 842))
vien2 = Image.new('RGB', (191, y1 - y0))
vien2.paste(vien.crop((0, 0, 191, 330 - y0)).transpose(Image.FLIP_TOP_BOTTOM), (0, 0))
vien2.paste(vien, (0, 330 - y0))
vien = vien2
for i in range(5):
    v = vien.transpose(Image.FLIP_LEFT_RIGHT) if i % 2 == 0 else vien
    g.paste(v.crop((0, 0, min(191, x1 - x0 - i * 191), y1 - y0)), (x0 + i * 191, y0))
canh = g.crop((186, 0, 2682, 1320))
canh.thumbnail((1500, 1500))
put('canh', canh, 82)
# Chân dung giữ chỗ: một NPC trong ảnh chụp game
a = Image.open(H + '../hien-trang-hoi-thoai.png').convert('RGB').crop((486, 172, 556, 242)).resize((240, 240), Image.LANCZOS)
put('npc', a)
css = ''
for w in (600, 700):
    for s, u in (('latin', 'U+0000-00FF,U+2000-206F'), ('vietnamese', 'U+0102-0103,U+0110-0111,U+0128-0129,U+0168-0169,U+01A0-01A1,U+01AF-01B0,U+0300-0309,U+0323,U+1EA0-1EF9,U+20AB')):
        f = base64.b64encode(open(f'{FONT}Oswald-{w}-{s}.ttf', 'rb').read()).decode()
        css += f"@font-face{{font-family:Oswald;font-weight:{w};src:url(data:font/ttf;base64,{f});unicode-range:{u}}}\n"
t = open(H + 'mockup.tpl.html', encoding='utf8').read()
open(H + '../mockup/hoi-thoai-npc.html', 'w', encoding='utf8').write(t.replace('/*FONT*/', css).replace('/*IMG*/', json.dumps(o)))
