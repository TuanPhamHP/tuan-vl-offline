from PIL import Image, ImageDraw, ImageFont
import os
T='/mnt/project-files/diem-va-tui/tranh'; I='/mnt/project-files/diem-va-tui/icon'
rows=[[f'danh_vong','su_mon','cong_trang','trai_bo_de_vang','hat_bo_de_binh_dan','hat_ho_lo','hat_bo_de_vang'],
 [f'tui_yeu_quyet_{i}' for i in range(5)]+[f'tui_mat_tich_{i}' for i in range(5)],
 [f'cuon_yeu_quyet_{i}' for i in range(5)]+['mt_tu_tieu_kiem_pho','mt_phan_quan_but_pho'],
 [f'quan_hieu_tong_{i}' for i in range(1,7)]+[f'quan_hieu_lieu_{i}' for i in range(1,7)],
 ['cay_mam_1']+[f'cay_bo_de_binh_dan_{s}' for s in (2,3,4)]+[f'cay_ho_lo_{s}' for s in (2,3,4)]+[f'cay_bo_de_vang_{s}' for s in (1,2,3,4)],
 sorted(f[:-4] for f in os.listdir(I))]
C=110; im=Image.new('RGB',(13*C+20,len(rows)*(C+26)+20),(7,16,20)); d=ImageDraw.Draw(im)
f=ImageFont.load_default()
for r,row in enumerate(rows):
    for c,n in enumerate(row):
        p=f'{I}/{n}.png' if n.startswith('tg_') else f'{T}/{n}_s.png'
        a=Image.open(p).convert('RGBA').resize((100,100),Image.LANCZOS)
        x,y=10+c*C,10+r*(C+26); im.paste(a,(x,y),a)
        s=Image.open(p).convert('RGBA').resize((20,20),Image.LANCZOS); im.paste(s,(x+84,y+100),s)
        d.text((x,y+102),n.replace('quan_hieu_','qh_').replace('cuon_yeu_quyet','cuon')[:14],fill=(150,165,170),font=f)
im.save('/mnt/project-files/diem-va-tui/bang-soi.png')
