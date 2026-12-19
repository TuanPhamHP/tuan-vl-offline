# Bảng soi: ô 128 px và 56 px có viền màu phẩm chất --q0..q4.
# Dùng: python3 -I bang-soi.py ra.png thu-muc-tranh id:phẩm id:phẩm ...
import sys, os
from PIL import Image, ImageDraw
# đối số: tệp ra, rồi các cặp id:phẩm
cols=[(185,181,207),(83,224,140),(79,178,255),(188,114,255),(255,201,77)]
src=sys.argv[2]; items=[a.split(':') for a in sys.argv[3:]]
C=7; R=(len(items)+C-1)//C; cw,ch=225,215
S=Image.new('RGB',(C*cw+20,R*ch+20),(18,24,30)); d=ImageDraw.Draw(S)
for i,(n,q) in enumerate(items):
    x,y=20+(i%C)*cw,20+(i//C)*ch
    d.rectangle((x,y,x+136,y+136),fill=(28,36,44),outline=cols[int(q)],width=2)
    t=Image.open(os.path.join(src, f'{n}_s.png')); S.paste(t,(x+4,y+4),t)
    d.rectangle((x+142,y+80,x+142+60,y+80+60),fill=(28,36,44),outline=cols[int(q)],width=2)
    s=t.resize((56,56),Image.LANCZOS); S.paste(s,(x+144,y+82),s)
    d.text((x,y+144),n,fill=(220,220,220))
S.save(sys.argv[1])
