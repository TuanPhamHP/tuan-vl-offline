"""Cắt tờ C1 đến C3 vào cat/"""
import sys; sys.path.insert(0,'/tmp/w/k')
from ghep import key,G,Image,np
from scipy import ndimage as nd
O=G[:-4]+'cat/'
def hong(im,ng): # nền hồng bị ám bóng trong khe: đổi thành bóng xám trong suốt, nhạt thì chỉ khử hồng
    A=np.asarray(im).astype(float).copy(); R,g,B=A[...,0],A[...,1],A[...,2]; q=np.minimum(R,B)-g; m=(B>R*ng)&(q>12)&(A[...,3]>0)&~((g>95)&(R>190)&(B<R*.92)); d=m&(q>55)
    d=nd.binary_dilation(d,iterations=1)&m; A[m,0]-=q[m]; A[m,2]-=q[m]; A[d]=(58,48,40,95); return A.clip(0,255).astype('uint8')
def lam(f,c,r,ns,nen=(146,172,116)):
    ns=ns.split(); im=key(G+f+'.png'); A=hong(im,.6 if f=='C2' else .86); lb,n=nd.label(nd.binary_dilation(A[...,3]>40,iterations=2)); H,W=lb.shape; o={}
    for i,s in enumerate(nd.find_objects(lb),1):
        if (lb[s]==i).sum()<60: continue
        o.setdefault((int((s[0].start+s[0].stop)/2*r/H),int((s[1].start+s[1].stop)/2*c/W)),[]).append(i)
    w=300; M=Image.new('RGB',(c*w,r*w),nen); assert len(o)==len(ns),(len(o),len(ns))
    for k,n in enumerate(ns):
        B=A.copy(); B[~np.isin(lb,o[(k//c,k%c)])]=0; q=Image.fromarray(B); q=q.crop(q.getbbox()); q.save(O+n+'.png'); print(n,q.size,len(o[(k//c,k%c)]))
        q=q.copy(); q.thumbnail((w-10,w-10)); M.paste(q,(k%c*w+5,k//c*w+5),q)
    M.save(f'/tmp/w/c/{f}.jpg',quality=90)
if __name__=='__main__':
    lam('C1',3,2,'toa_truong toa_benh_xa toa_van_phong toa_vo_duong toa_quan_an toa_dien_loi_lon')
    lam('C2',5,4,'trau_cau_truot trau_xich_du trau_bap_benh trau_ho_cat trau_ngua_go trau_cong trau_nghe truong_ban truong_bang truong_trong vo_moc_nhan vo_coc_mai vo_gia_vu_khi vo_bia benh_gia_thuoc benh_giuong benh_tu phong_ban phong_ke phong_ghe')
    lam('C3',4,3,'bien_rong bien_phuon bien_tron bien_gap bien_den bien_mui_ten bien_chao bien_bua bien_dan bien_ho bien_meo bien_sam')
