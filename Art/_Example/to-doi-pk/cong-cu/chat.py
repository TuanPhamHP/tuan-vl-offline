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
# 26/12: còn bốn kênh trên một hàng, sát nhau; bỏ hàng tab thứ hai
im=Image.fromarray(out.clip(0,255).astype('uint8'))
P=lambda x,y,x2,y2:im.crop((x-X0,y-Y0,x2-X0,y2-Y0))
tab=[P(817,994,968,1038),P(972,994,1122,1038),P(1282,994,1434,1038),P(972,1045,1122,1089)]
num=P(1521,1038,1565,1098).resize((33,44));thanh=P(815,1100,1566,1168)
r=Image.new('RGB',(im.width,im.height-51))
nen=Image.fromarray(b.clip(0,255).astype('uint8'));r.paste(nen.crop((0,0)+r.size))
r.paste(im.crop((0,0,im.width,101)),(0,0))
for i,x in enumerate(tab): r.paste(x,(2+i*154,103))
r.paste(num,(im.width-36,103));r.paste(thanh,(0,r.height-thanh.height))
out=np.asarray(r)
Image.fromarray(out.clip(0,255).astype('uint8')).save('/tmp/td/chat.png')
