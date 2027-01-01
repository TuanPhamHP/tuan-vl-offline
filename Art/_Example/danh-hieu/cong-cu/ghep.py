# Ghép nền khung từ goc/luoi-khung.png (GPT Flare, nền trong suốt): python3 -I ghep.py → ../khung/khung_<id>.png (cỡ ×4) và ../khung/goc2x/ (gấp đôi).
# Mỗi khung: hai thanh trên dưới lấy đoạn giữa của tranh, bốn góc lấy góc dưới (góc trên lật từ góc dưới), hình nhân vật và món đồ cắt theo đa giác,
# rồi tấm nền tối phủ lên sau chữ. Làm ở cỡ gấp đôi, thu một nửa ở cuối. Cần pngquant để tệp dưới 40 KB.
import os, subprocess
from PIL import Image, ImageChops, ImageDraw, ImageFilter
H=os.path.dirname(os.path.abspath(__file__))+'/'; O=H+'../khung/'; os.makedirs(O+'goc2x',exist_ok=True)
S=Image.open(H+'../goc/luoi-khung.png').convert('RGBA'); CAO=136; PY=52; PH=80  # cao tranh, mép trên tấm biển, cao tấm biển (cỡ ×4)
# w bề ngang; x hai đầu; tr,du thanh trên/dưới (y0,y1,x0,x1); nho phần nhô trên thanh; giua nửa dưới; goc bề ngang góc; m,p nhân vật, món đồ: (đa giác, y chạm thanh, tỉ lệ); c màu chỉ; duoi bề dày chừa dưới
K={1:dict(w=452,x=(52,972),tr=(150,181,290,710),du=(277,298,225,800),nho=0,giua=228,goc=170,c='#9ccf4a',duoi=22,
  m=([(75,138),(50,140),(50,95),(80,95),(110,8),(160,8),(278,60),(276,88),(245,145),(240,174),(150,184),(105,168),(100,140)],176,.84),
  p=([(765,140),(860,66),(982,90),(982,168),(880,168),(850,192),(770,184)],172,.84)),
2:dict(w=374,x=(47,975),tr=(437,463,350,674),du=(563,583,300,730),nho=20,giua=516,goc=170,c='#a9c4f5',duoi=22,
  m=([(52,335),(120,328),(248,350),(276,420),(270,455),(190,492),(120,472),(90,455),(85,400),(52,388)],468,.84),
  p=([(845,326),(980,326),(980,395),(965,440),(945,485),(860,490),(850,460),(830,440),(830,405),(850,395)],470,.74)),
3:dict(w=438,x=(50,975),tr=(745,769,320,780),du=(855,899,124,900),nho=0,giua=822,goc=60,c='#d98d5a',duoi=33,day=33,le=40,
  m=([(52,605),(170,608),(175,660),(278,682),(282,712),(245,778),(215,790),(212,830),(110,830),(90,790),(70,755),(75,722),(52,712)],778,.74),
  p=([(798,735),(890,663),(935,668),(980,663),(980,722),(968,755),(920,762),(890,787),(850,784),(795,762)],772,.84)),
4:dict(w=385,x=(48,976),tr=(1052,1095,310,714),du=(1187,1207,245,780),nho=32,giua=1142,goc=150,c='#ffd877',duoi=22,
  m=([(54,1000),(65,960),(100,925),(215,932),(225,975),(250,1020),(237,1060),(205,1103),(180,1102),(150,1087),(85,1062),(70,1032),(54,1030)],1082,.84),
  p=([(758,1005),(880,950),(970,950),(970,1055),(945,1087),(790,1090),(758,1050)],1080,.74)),
5:dict(w=352,x=(42,982),tr=(1333,1360,330,690),du=(1460,1484,280,740),nho=0,giua=1418,goc=150,c='#aab4c0',duoi=24,
  m=([(40,1228),(262,1232),(264,1320),(235,1352),(60,1364),(40,1332)],1364,.8),
  p=([(733,1352),(850,1303),(885,1298),(920,1248),(980,1246),(980,1290),(925,1337),(870,1380),(840,1382),(830,1362),(760,1372)],1360,.8))}
def cat(poly,k):
    m=Image.new('L',S.size,0); ImageDraw.Draw(m).polygon(poly,fill=255); m=m.filter(ImageFilter.GaussianBlur(1.2))
    a=Image.new('RGBA',S.size); a.paste(S,(0,0),m); bb=(min(p[0] for p in poly),min(p[1] for p in poly),max(p[0] for p in poly),max(p[1] for p in poly)); a=a.crop(bb)
    return a.resize((round(a.width*k),round(a.height*k)),Image.LANCZOS),bb
for i,d in K.items():
    W,T,B=2*d['w'],2*PY,2*(PY+PH); c=Image.new('RGBA',(W,2*CAO)); n=B-T
    def dan(im,x,y): t=Image.new('RGBA',c.size); t.paste(im,(x,y)); c.alpha_composite(t)
    # thanh trên, thanh dưới: cắt đoạn giữa, thiếu thì kéo ngang
    for (y0,y1,x0,x1),y,nho in ((d['tr'],T,d['nho']),(d['du'],0,0)):
        can=W-2*(d.get('le',62) if not y else 62); cao=y1-y0+nho if y else d.get('day',y1-y0); mid=(x0+x1)//2; r=min((x1-x0)//2,can//2); s=S.crop((mid-r,y0-nho,mid+r,y1)).resize((can,cao),Image.LANCZOS)
        dan(s,(W-can)//2,y-nho if y else B-cao)
    # bốn góc
    y1=d['du'][1]; k=(n/2)/(y1-d['giua']); g=d['goc']
    for trai in (1,0):
        x=d['x'][0] if trai else d['x'][1]-g; q=S.crop((x,d['giua'],x+g,y1)); q=q.resize((round(g*k*.8),n//2),Image.LANCZOS)
        r=Image.linear_gradient('L').rotate(90).resize((q.width,1)).point(lambda v:min(255,int(v*3))).resize(q.size)
        r=r if not trai else r.transpose(Image.FLIP_LEFT_RIGHT); r=r if r.getpixel((1 if trai else r.width-2,1))>128 else r.transpose(Image.FLIP_LEFT_RIGHT); q.putalpha(ImageChops.multiply(q.getchannel('A'),r))
        X=3 if trai else W-3-q.width; dan(q,X,T+n//2); dan(q.transpose(Image.FLIP_TOP_BOTTOM),X,T)
    for (poly,cham,ti),trai in ((d['m'],1),(d['p'],0)):
        a,bb=cat(poly,ti); dan(a,2 if trai else W-2-a.width,round(T+24-(cham-bb[1])*ti))
    # tấm nền tối sau chữ: viền đen mờ, ruột gần đen, chỉ mảnh màu khung
    box=(26,T+24,W-27,B-d['duoi']); z=Image.new('RGBA',c.size); D=ImageDraw.Draw(z); D.rounded_rectangle((box[0]-4,box[1]-4,box[2]+4,box[3]+4),22,fill=(0,0,0,170)); z=z.filter(ImageFilter.GaussianBlur(3)); z.putalpha(Image.composite(z.getchannel('A'),Image.new('L',c.size,0),c.getchannel('A'))); c.alpha_composite(z)
    z=Image.new('RGBA',c.size); D=ImageDraw.Draw(z); D.rounded_rectangle(box,18,fill=(14,13,15,255),outline=d['c'],width=3); D.rounded_rectangle((box[0]+3,box[1]+3,box[2]-3,box[3]-3),15,outline=(0,0,0,255),width=3); c.alpha_composite(z)
    c.save(O+f'goc2x/khung_{i}.png'); e=c.resize((d['w'],CAO),Image.LANCZOS).filter(ImageFilter.UnsharpMask(.8,60,0)); e.save(O+f'khung_{i}.png',optimize=True); subprocess.run(['pngquant','--force','--skip-if-larger','--speed','1','--quality','70-98','--output',O+f'khung_{i}.png',O+f'khung_{i}.png']); print(i,e.size,os.path.getsize(O+f'khung_{i}.png')//1024,'KB')
