# Ghép icon chiêu vào đĩa trống giữa cuộn Yếu Quyết (bản minh họa cho agent code)
import sys
from PIL import Image, ImageDraw
T='/mnt/project-files/diem-va-tui/tranh'; I='/mnt/project-files/diem-va-tui/icon'
D=float(sys.argv[1]) if len(sys.argv)>1 else 0.34
row=Image.new('RGBA',(5*260,260),(7,16,20,255))
icons=['tg_thattinh','tg_thieuduong','tg_tananh','tg_thaicuc','tg_thuongthanh']
for q in range(5):
    sc=Image.open(f'{T}/cuon_yeu_quyet_{q}.png').convert('RGBA')
    d=int(512*D); ic=Image.open(f'{I}/{icons[q]}.png').convert('RGBA').resize((d,d),Image.LANCZOS)
    m=Image.new('L',(d,d),0); ImageDraw.Draw(m).ellipse((0,0,d-1,d-1),fill=255)
    sc.paste(ic,((512-d)//2,(512-d)//2),m)
    sc.save(f'/mnt/project-files/diem-va-tui/tranh/vd_yq_{q}.png')
    row.paste(sc.resize((256,256),Image.LANCZOS),(q*260+2,2),sc.resize((256,256),Image.LANCZOS))
row.save('/mnt/project-files/diem-va-tui/soi-ghep-yq.png')
