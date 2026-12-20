# Cắt toàn bộ lưới đợt điểm và túi
import subprocess, os, shutil
from PIL import Image
G='/mnt/project-files/diem-va-tui/goc'; T='/mnt/project-files/diem-va-tui/tranh'; I='/mnt/project-files/diem-va-tui/icon'
os.makedirs(T,exist_ok=True); os.makedirs(I,exist_ok=True)
CAT='/home/user/tuan-vl-offline/Art/_Example/items/cong-cu/cat3.py'
lu = {
 'luoi-00-mau1.png':'tui_yeu_quyet_4,tui_mat_tich_2,danh_vong,-',
 'luoi-00-mau2.png':'cay_bo_de_binh_dan_3,cay_ho_lo_3,cay_bo_de_vang_3,trai_bo_de_vang',
 'luoi-01-tui-yq.png':'tui_yeu_quyet_0,tui_yeu_quyet_1,tui_yeu_quyet_2,tui_yeu_quyet_3',
 'luoi-02-tui-mt.png':'tui_mat_tich_0,tui_mat_tich_1,tui_mat_tich_3,tui_mat_tich_4',
 'luoi-03-icon-hat.png':'su_mon,cong_trang,hat_bo_de_binh_dan,hat_ho_lo',
 'luoi-04-hat-cuon.png':'hat_bo_de_vang,cuon_yeu_quyet_0,cuon_yeu_quyet_1,cuon_yeu_quyet_2',
 'luoi-05-cuon-bia.png':'cuon_yeu_quyet_3,cuon_yeu_quyet_4,mt_tu_tieu_kiem_pho,mt_phan_quan_but_pho',
 'luoi-06-tong.png':'quan_hieu_tong_1,quan_hieu_tong_2,quan_hieu_tong_3,quan_hieu_tong_4',
 'luoi-07-lieu.png':'quan_hieu_lieu_1,quan_hieu_lieu_2,quan_hieu_lieu_3,quan_hieu_lieu_4',
 'luoi-08-quanhieu-cao.png':'quan_hieu_tong_5,quan_hieu_tong_6,quan_hieu_lieu_5,quan_hieu_lieu_6',
 'luoi-09-cay-a.png':'cay_mam_1,cay_bo_de_binh_dan_2,cay_bo_de_binh_dan_4,cay_ho_lo_2',
 'luoi-10-cay-b.png':'cay_ho_lo_4,cay_bo_de_vang_1,cay_bo_de_vang_2,cay_bo_de_vang_4',
}
for f,n in lu.items():
    print(subprocess.run(['python3','-I',CAT,f'{G}/{f}',n,T],capture_output=True,text=True).stdout.strip())
ic = {
 'luoi-11-tucgia-1.png':['tg_tieudao','-','-','tg_butphap'],
 'luoi-12-tucgia-2.png':['tg_thieuduong','tg_thattinh','tg_luckhi','tg_thieuam'],
 'luoi-13-tucgia-3.png':['tg_bacdau','tg_tananh','tg_cankhon','tg_thaicuc'],
 'luoi-14-tucgia-4.png':['tg_thuongthanh','tg_thevan','tg_kykinh','-'],
}
for f,ns in ic.items():
    im=Image.open(f'{G}/{f}').convert('RGBA'); W,H=im.size
    for q,n in enumerate(ns):
        if n=='-': continue
        x,y=(q%2)*W//2,(q//2)*H//2
        im.crop((x,y,x+W//2,y+H//2)).resize((128,128),Image.LANCZOS).save(f'{I}/{n}.png',optimize=True)
print(sorted(os.listdir(I)))
