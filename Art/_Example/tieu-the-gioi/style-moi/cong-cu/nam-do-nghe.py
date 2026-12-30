from PIL import Image
C='/mnt/project-files/tieu-the-gioi/style-moi/cat/'
T=dict(chuot=(.87,.62),trau=(.90,.63),meo=(.90,.61),rong=(.875,.525),ho=(.92,.56),gau=(.885,.56),soi=(.92,.60),cao=(.93,.63),rua=(.93,.62),coc=(.90,.52))
D=dict(trong=(.82,.62,1,.72,0),hai=(.20,.80,0,.42,0),nuoi=(.84,.12,1,.42,0),phu=(.68,.80,1,.45,0),gac=(.17,.68,0,.75,0),khai=(.46,.72,0,.62,-12),giao=(.30,.05,0,.38,0))
def ghep(k,v,h=170):
    q=Image.open(C+f'linhthu_{k}_lam.png').convert('RGBA');s=h/q.height;q=q.resize((round(q.width*s),h),1)
    gx,gy,lat,t,goc=D[v];o=Image.open(C+f'do_{v}.png').convert('RGBA');s=h*t/o.height;o=o.resize((round(o.width*s),round(o.height*s)),1)
    if lat:o=o.transpose(0);gx=1-gx
    c=Image.new('RGBA',(320,260));fx,fy=60+T[k][0]*q.width,60+T[k][1]*q.height
    L=Image.new('RGBA',c.size);L.paste(o,(round(fx-gx*o.width),round(fy-gy*o.height)));L=L.rotate(goc,center=(fx,fy),resample=3)
    c.alpha_composite(L);c.alpha_composite(q,(60,60));return c
if __name__=='__main__':
    S=Image.new('RGB',(2500,1470),(190,212,160))
    for i,k in enumerate(T):
        for j,v in enumerate(D):q=ghep(k,v,150);S.paste(q,(i*250-30,j*208-20),q)
    S.save('/tmp/w/nam2.png')
