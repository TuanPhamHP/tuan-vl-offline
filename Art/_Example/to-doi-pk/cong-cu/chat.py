# khung chat thật ở màn ngang: cắt từ ảnh chụp của chủ dự án, bù cỏ vào vùng map chưa tải (đen)
import sys
import numpy as np
from PIL import Image
im=Image.open(sys.argv[1]).convert('RGB');k=im.width/2576
X0,Y0,X1,Y1=815,891,1566,1168
c=np.asarray(im.crop([round(v*k) for v in(X0,Y0,X1,Y1)]).resize((X1-X0,Y1-Y0))).astype(float)
n=Image.open('/tmp/td/ngang.jpg').convert('RGB');f=n.width/2576
b=np.asarray(n.crop([round(v*f) for v in(X0,Y0,X1,Y1)]).resize((X1-X0,Y1-Y0))).astype(float)
dx,dy=993-X0+1,1027-Y0+1
a=np.full(b.shape[:2],1.0);a[:100,:]=.42;a[100:,:]=.6                       # hộp tin nền đen mờ
lum=c.max(2)/255
m=np.zeros(b.shape[:2],bool);m[:dy,:dx]=1
out=c.copy();r=c+b*(a*(1-np.clip(lum*1.5,0,1)))[...,None];out[m]=r[m]
L=lambda y:y-Y0
# hàng tin đầu bị dòng trạng thái đè: chép tên người gửi và mũi tên từ hàng dưới
out[L(891):L(923),38:264]=out[L(923):L(955),38:264]
out[L(891):L(918),0:38]=out[L(921):L(948),0:38][::-1]
Image.fromarray(out.clip(0,255).astype('uint8')).save('/tmp/td/chat.png')
