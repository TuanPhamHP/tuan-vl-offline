import numpy as np
from PIL import Image
from scipy import ndimage
G='/mnt/project-files/tieu-the-gioi/goc/';O='/tmp/w/s/'
def cut(src,cols,rows,names):
    A=np.array(Image.open(G+src).convert('RGBA'));H,W=A.shape[:2]
    m=A[...,3]>40;print(src,W,H,'dac',m.mean().round(2))
    ml=m.copy()
    for k in range(1,cols):
        x=int(W*k/cols);r=range(x-22,x+23)
        for j in range(rows):
            y0,y1=int(H*j/rows),int(H*(j+1)/rows);c=min(r,key=lambda q:(m[y0:y1,q].sum(),abs(q-x)));ml[y0:y1,c]=0
    for k in range(1,rows):
        y=int(H*k/rows);r=range(y-22,y+23)
        for j in range(cols):
            x0,x1=int(W*j/cols),int(W*(j+1)/cols);c=min(r,key=lambda q:(m[q,x0:x1].sum(),abs(q-y)));ml[c,x0:x1]=0
    m=ml;lab,n=ndimage.label(m);C=ndimage.center_of_mass(m,lab,range(1,n+1));cells={}
    for i,(cy,cx) in enumerate(C):
        cells.setdefault(int(cy//(H/rows))*cols+int(cx//(W/cols)),[]).append(i+1)
    for k,nm in enumerate(names):
        B=A.copy();B[...,3]=np.where(np.isin(lab,cells[k]),B[...,3],0);q=Image.fromarray(B);q=q.crop(q.getbbox());q.save(O+nm+'.png')
        if q.width>W/cols*1.05 or q.height>H/rows*1.05: print('  tran',nm,q.size)
def sq(src,cols,rows,names):
    im=Image.open(G+src).convert('RGBA');A=np.array(im)[...,3].astype(int);im=im.convert('RGB');print(np.array(im)[2:4,300:330:9]);W,H=im.size
    def runs(v,n):
        d=v<128;L=[];s=None
        for i,x in enumerate(list(~d)+[False]):
            if x and s is None:s=i
            if not x and s is not None:
                if i-s>60:L.append((s,i))
                s=None
        print(src,L);return L if len(L)==n else [(int(i*len(v)/n)+4,int((i+1)*len(v)/n)-4) for i in range(n)]
    X=runs(np.percentile(A,90,axis=0),cols);Y=runs(np.percentile(A,90,axis=1),rows)
    for k,nm in enumerate(names):
        x=X[k%cols];y=Y[k//cols];im.crop((x[0]+2,y[0]+2,x[1]-2,y[1]-2)).resize((256,256),Image.LANCZOS).save(O+nm+'.png')
cut('luoi-04-toa-2.png',2,2,['t_dan_phong','t_kho','t_dien_loi','t_uy_thac'])
sq('luoi-05-than-thong.png',4,3,'tt_kim_cuong tt_pha_quan tt_hoi_tam tt_thien_nhan tt_luu_van tt_truy_phong tt_hoi_xuan tt_linh_tuyen tt_hap_huyet tt_phan_chan tt_bat_diet tt_co_duyen'.split())
sq('luoi-06-canh.png',4,3,['canh_%02d'%i for i in range(1,13)])
cut('luoi-07-dan.png',4,4,'dan_ngo_dao_1 dan_ngo_dao_2 dan_ngo_dao_3 dan_tu_vi dan_huyet_khi dan_nguyen_khi dan_duong_huyet dan_tu_linh dan_kim_cot dan_ho_tam dan_long_luc dan_than_niem dan_hoi_khi tien_nguyen_khi tien_ban_nguyen tui_hat'.split())
CR='thanh_linh_thao tu_linh_hoa truc_co_qua huyet_sam kim_cot_thao long_nha_qua sen_thuc_khuya nam_nghi_nhieu bo_de_biet_tuot'.split()
cut('luoi-08-duoc-khoang.png',6,3,['duoc_'+c for c in CR]+'khoang_1 khoang_2 khoang_3 khoang_4 sv_ke_noan sv_loc_nhung sv_linh_phi sv_len_may sv_da_trau'.split())
cut('luoi-09-cay.png',6,3,[f'cay_{c}_{i}' for c in CR for i in(1,2)])
cut('luoi-10-nut.png',4,4,['n_'+x for x in 'thu gieo bon nho nang luyen ngo hoa lo ren dao kho ban uong tui cong'.split()])
cut('luoi-11-thu.png',4,4,[f'th_{a}_{i}' for a in 'linh_ke bach_loc cuu_may trau_li meo cho tho hac'.split() for i in(0,1)])
cut('luoi-12-vach.png',2,3,'v_trai v_phai v_goc v_thac v_may v_ve_tinh'.split())

q=Image.open(O+'v_ve_tinh.png');A=np.array(q);l,n=ndimage.label(A[...,3]>40);z=ndimage.sum(A[...,3]>40,l,range(1,n+1));k=int(np.argmax(z))+1;ys=np.where((l==k).any(1))[0];A[:ys[0]-2]=0;q=Image.fromarray(A);q.crop(q.getbbox()).save(O+'v_ve_tinh.png')
