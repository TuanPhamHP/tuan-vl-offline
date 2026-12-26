import sys
from PIL import Image,ImageDraw,ImageFont
O=sys.argv[1]
# khung bảng trong sân khấu: cắt bỏ nền để ảnh gọn
def cat(n):
    i=Image.open(f'/tmp/td/s-{n}.png').convert('RGB');v=n.split('-')[0]
    B={'desk':(420,210,2780,1594),'land':(254,56,1858,920),'port':(16,154,960,1960)}
    return i.crop(B[v]) if v in B else i
def rows(R,o,w=2400):
    ims=[]
    for r in R:
        I=[cat(n) if isinstance(n,str) else n for n in r];h=min(i.height for i in I);I=[i.resize((i.width*h//i.height,h)) for i in I]
        W=sum(i.width for i in I)+24*(len(I)-1);c=Image.new('RGB',(W,h),'#1c2224');x=0
        for i in I:c.paste(i,(x,0));x+=i.width+24
        ims.append(c.resize((w,h*w//W),Image.LANCZOS))
    c=Image.new('RGB',(w+48,sum(i.height+24 for i in ims)+24),'#1c2224');y=24
    for i in ims:c.paste(i,(24,y));y+=i.height+24
    c.save(f'{O}/{o}',quality=88)
rows([['hdoc0','hdoc1','hdoc2','cdoc']],'hud-doc.jpg');rows([['hngang2'],['hngang0'],['cngang']],'hud-ngang.jpg',2000)
rows([['desk-doi','desk-moi'],['desk-lap','desk-kick'],['land-doi','land-moi','land-lap']],'to-doi-ngang.jpg');rows([['port-doi','port-moi','port-lap','port-ko']],'to-doi-doc.jpg')
rows([['desk-pk1','desk-pk4'],['land-pk0','land-pk1','land-pk4']],'pk-ngang.jpg');rows([['port-pk0','port-pk1','port-pk4']],'pk-doc.jpg')
h=lambda v,k:Image.open(f'/tmp/td/h-{v}-{k}.png').convert('RGB');K='vkt dhc tnt ls yenvan'.split()
rows([[h('port',k) for k in K],[h('land',k) for k in K[:3]],[h('land',k) for k in K[3:]]],'pho-ban.jpg')
