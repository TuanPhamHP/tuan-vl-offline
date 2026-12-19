# Bảng soi theo bậc: lưới 5 cột, nhãn id + tên dưới mỗi tranh, ô 128 ở góc
import sys
from PIL import Image, ImageDraw, ImageFont
d_, items, out = sys.argv[1], [x.split('=') for x in sys.argv[2].split(';')], sys.argv[3]
C=5; R=(len(items)+C-1)//C; S=Image.new('RGB',(C*250+20, R*300+20),(14,20,24)); d=ImageDraw.Draw(S)
f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',15); f2=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',12)
for i,(k,name) in enumerate(items):
    x,y=20+(i%C)*250,20+(i//C)*300
    d.rectangle((x-4,y-4,x+224,y+224),fill=(24,32,38))
    im=Image.open(f'{d_}/{k}.png').convert('RGBA').resize((220,220),Image.LANCZOS); S.paste(im,(x,y),im)
    sm=Image.open(f'{d_}/{k}_s.png').convert('RGBA').resize((48,48),Image.LANCZOS)
    d.rectangle((x+170,y+170,x+222,y+222),fill=(30,40,48),outline=(90,110,120)); S.paste(sm,(x+172,y+172),sm)
    d.text((x,y+230),name,fill=(225,212,180),font=f); d.text((x,y+252),k,fill=(120,140,150),font=f2)
S.save(out)
