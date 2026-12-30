"""Cắt tờ tranh việc Giao hàng: cat6.py <tờ gốc png> <thư mục cat>. Nền hồng #ff00ff, lưới 3 cột 2 hàng, ô cuối trống"""
import sys
import numpy as np
from PIL import Image
from scipy import ndimage as nd
a=np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(float);R,g,B=a[...,0],a[...,1],a[...,2]
# độ hồng: 1 là nền, 0 là hình; chỉ xét quanh vùng nền chắc chắn (kể cả lỗ đồng tiền, lòng quai) để không đụng màu trong hình
k=np.clip((np.minimum(R,B)-g)/250,0,1);sd=nd.binary_dilation((R>215)&(B>215)&(g<70),iterations=4);k[~sd]=0;k[k<.06]=0;al=1-k
o=np.stack([np.where(al>.02,(a[...,i]-k*c)/np.maximum(al,.02),0) for i,c in enumerate((255,0,255))],-1).clip(0,255)
q=np.clip(np.minimum(o[...,0],o[...,2])-o[...,1],0,None)*sd;o[...,0]-=q;o[...,2]-=q # khử viền hồng
im=np.dstack([o,al*255]).clip(0,255).astype('uint8');H,W=al.shape
TEN={(0,0):'do_giao',(0,1):'kn_giao_5',(0,2):'kn_giao_10',(1,0):'kn_giao_15',(1,1):'kn_giao_20'}
for (r,c),n in TEN.items():
    q=im[r*H//2:(r+1)*H//2,c*W//3:(c+1)*W//3].copy();lb,_=nd.label(q[...,3]>40);sz=np.bincount(lb.ravel());sz[0]=0
    q[~nd.binary_dilation(sz[lb]>150,iterations=2)]=0;q=Image.fromarray(q);q=q.crop(q.getbbox());q.save(sys.argv[2]+'/'+n+'.png');print(n,q.size)
