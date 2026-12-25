"""Cắt lưới tranh Linh thú: cat-linh-thu.py <thư mục goc> <thư mục mảnh>.
Mỗi khối liền nhau về ô chứa tâm khối, nên phần lấn sang ô bên không bị xén."""
import sys,os,glob,numpy as np
from PIL import Image
from scipy import ndimage
G,O=sys.argv[1]+'/',sys.argv[2]+'/';os.makedirs(O,exist_ok=True)
K6='chan_dung dung di_0 di_1 lam luoi'.split()
def cat(f,cols,rows,names):
    A=np.array(Image.open(f).convert('RGBA'));H,W=A.shape[:2]
    m=A[...,3]>40;l,n=ndimage.label(m,np.ones((3,3)));sz=ndimage.sum(m,l,range(1,n+1));C=ndimage.center_of_mass(m,l,range(1,n+1))
    cell=np.full(n+1,-1)
    for i in range(n):
        if sz[i]>=25:cell[i+1]=min(rows-1,int(C[i][0]//(H/rows)))*cols+min(cols-1,int(C[i][1]//(W/cols)))
    own=cell[l]
    d,idx=ndimage.distance_transform_edt(own<0,return_indices=True)
    own=np.where(d<=14,own[idx[0],idx[1]],-1)   # quầng mờ sát hình giữ lại, bụi xa bỏ
    for i,k in enumerate(names):
        B=A.copy();B[...,3]=np.where(own==i,A[...,3],0);B[...,3][B[...,3]<6]=0
        q=Image.fromarray(B);b=q.getbbox();q=q.crop(b);q.info={};q.save(O+k+'.png');yield k,b,q.size
import json;J={}
for f in sorted(glob.glob(G+'luoi-2[1-9]-*.png')+glob.glob(G+'luoi-30-*.png')):
    s=os.path.basename(f).split('-')[2][:-4]
    for k,b,z in cat(f,3,2,[f'{s}_{x}' for x in K6]):J[k]=b
for f,ks in(('luoi-32-ky-nang-1',['trong','hai','nuoi']),('luoi-33-ky-nang-2',['phu','gac','khai'])):
    for k,b,z in cat(G+f+'.png',4,3,[f'kn_{j}_{c}' for j in ks for c in(5,10,15,20)]):J[k]=b
for k,b,z in cat(G+'luoi-34-hinh-nho.png',4,3,'huy_hieu_cap an_luoi zzz nut_cho_an nut_tu_cho_an may_len_cap do_trong do_hai do_nuoi do_phu do_gac do_khai'.split()):J[k]=b
for k,b,z in cat(G+'luoi-31-to-linh-thu.png',1,1,['toa_to_linh_thu']):J[k]=b
json.dump(J,open(O+'khung.json','w'));print(len(J),{k:(b[2]-b[0],b[3]-b[1]) for k,b in J.items() if not k.startswith('kn')})
