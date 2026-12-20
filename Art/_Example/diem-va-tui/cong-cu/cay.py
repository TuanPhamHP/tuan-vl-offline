# Đặt tranh cây lên khung chung 512x512, neo giữa đáy, chiều cao theo giai đoạn để giữ tỉ lệ giữa các giai đoạn
from PIL import Image
T='/mnt/project-files/diem-va-tui/tranh'
H={1:0.24,2:0.52,3:0.92,4:0.92}
names=[f'cay_ho_lo_3_q{q}' for q in range(5)]+['cay_mam_1']+[f'cay_{k}_{s}' for k in ['bo_de_binh_dan','ho_lo','bo_de_vang'] for s in [2,3,4]]+['cay_bo_de_vang_1']
for n in names:
    im=Image.open(f'{T}/{n}.png'); bb=im.split()[3].point(lambda v:255 if v>24 else 0).getbbox(); im=im.crop(bb)
    st=3 if '_q' in n else int(n[-1]); h=H[st]*(1.0 if 'vang' in n else 0.94)*512*0.96
    s=h/im.height; w=im.width*s
    if w>512*0.96: s=512*0.96/im.width
    im=im.resize((round(im.width*s),round(im.height*s)),Image.LANCZOS)
    c=Image.new('RGBA',(512,512),(0,0,0,0)); c.paste(im,((512-im.width)//2,512-int(512*0.03)-im.height),im)
    c.save(f'{T}/{n}.png'); c.resize((128,128),Image.LANCZOS).save(f'{T}/{n}_s.png'); print(n,im.size)
