# Icon tạm cho mockup (thay bằng icon thật khi vẽ xong)
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import sys
F = ImageFont.truetype('src/NotoSans-Bold.ttf', 30)
L = [('vt_thatbao','Thất\nBảo'),('vt_lahanquyen','La Hán\nQuyền'),('vt_cadiep','Ca\nDiệp'),('vt_lahancong','La Hán\nCông'),('vt_vida','Vi Đà'),('vt_vanthu','Văn\nThù'),('vt_huenhan','Huệ\nNhãn'),('vt_daitudi','Tu Di'),('vt_longho','Long\nHổ'),('vt_voanh','Vô\nẢnh'),('vt_nhulai','Như\nLai'),('vt_longtrao','Long\nTrảo'),('vt_lahantran','La Hán\nTrận')]
for id_, t in L:
    S = 128; im = Image.new('RGBA', (S, S), (0,0,0,0)); d = ImageDraw.Draw(im)
    for r in range(64, 0, -1):
        k = r/64; d.ellipse([64-r,64-r,64+r,64+r], fill=(int(40+150*(1-k)), int(18+70*(1-k)), int(8+10*(1-k)), 255))
    d.multiline_text((64,64), t, font=F, fill=(255,236,200), anchor='mm', align='center', stroke_width=3, stroke_fill=(60,24,6))
    im.save(f'src/{id_}.png')
