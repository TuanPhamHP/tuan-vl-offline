# Sinh texture trắng xám cho hiệu ứng Võ Tông (RGBA: RGB = độ sáng, A = độ đặc). Game tô màu bằng tint.
# Chạy: python3 tex.py <thư mục ra>. Cùng cách với mau/vo-dang/cong-cu/tex.py, không dùng ảnh AI.
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops
OUT = sys.argv[1]
SS = 4

def canvas(w, h): return Image.new('L', (w*SS, h*SS), 0)
def fin(alpha, grey=None, blur=0):
    W, H = alpha.size
    if grey is None: grey = Image.new('L', (W, H), 255)
    if blur: alpha = alpha.filter(ImageFilter.GaussianBlur(blur*SS))
    a = alpha.resize((W//SS, H//SS), Image.LANCZOS); g = grey.resize((W//SS, H//SS), Image.LANCZOS)
    return Image.merge('RGBA', (g, g, g, a))
def glow(alpha, r, k=0.6):
    g = alpha.filter(ImageFilter.GaussianBlur(r*SS)).point(lambda v: int(v*k))
    return ImageChops.lighter(alpha, g)
def save(img, name): img.save(f'{OUT}/{name}', optimize=True); print(name, img.size)
def L(d, pts, w, fill=255): d.line([(x*SS, y*SS) for x, y in pts], fill=fill, width=max(1, int(w*SS)), joint='curve')
def C(d, cx, cy, r, w=None, fill=255):
    b = [(cx-r)*SS, (cy-r)*SS, (cx+r)*SS, (cy+r)*SS]
    if w: d.ellipse(b, outline=fill, width=int(w*SS))
    else: d.ellipse(b, fill=fill)
def P(d, pts, fill=255): d.polygon([(x*SS, y*SS) for x, y in pts], fill=fill)

# 1. hat_trang: một hạt tràng hạt linh thạch (tụ khí), cầu sáng có điểm bóng và vạch mạch nhỏ
def hat_trang():
    S = 128; a = canvas(S, S); g = canvas(S, S); d = ImageDraw.Draw(a); dg = ImageDraw.Draw(g); c = S/2
    C(d, c, c, 40)
    for r in range(40, 0, -1):  # độ sáng: tối ở mép, sáng ở tâm lệch trên trái
        v = int(150 + 105*(1 - r/40)); C(dg, c - (40-r)*0.25, c - (40-r)*0.25, r, fill=v)
    C(dg, c-14, c-16, 8, fill=255)
    L(dg, [(c-24, c+8), (c-6, c+8), (c-6, c+22), (c+16, c+22)], 2.5, fill=110)  # mạch gấp góc
    C(dg, c+16, c+22, 3, fill=110)
    halo = a.filter(ImageFilter.GaussianBlur(10*SS)).point(lambda v: int(v*.55))
    save(fin(ImageChops.lighter(a, halo), g), 'hat_trang.png')

# 2. vong_lua: vòng lửa trên mặt đất, lưỡi lửa hướng ra ngoài, lòng rỗng (Vô Ảnh Cước, Huệ Nhãn Chú)
def vong_lua():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a); c = S/2; rnd = random.Random(3)
    C(d, c, c, 200, 14)
    n = 36
    for i in range(n):
        t = i/n*2*math.pi + rnd.uniform(-.03, .03); h = rnd.uniform(28, 52); w = 2*math.pi/n*0.9
        base = 196
        pts = [(c+base*math.cos(t-w/2), c+base*math.sin(t-w/2)),
               (c+(base+h*.55)*math.cos(t-w/5), c+(base+h*.55)*math.sin(t-w/5)),
               (c+(base+h)*math.cos(t+w*.15), c+(base+h)*math.sin(t+w*.15)),
               (c+(base+h*.5)*math.cos(t+w/3), c+(base+h*.5)*math.sin(t+w/3)),
               (c+base*math.cos(t+w/2), c+base*math.sin(t+w/2))]
        P(d, pts, fill=int(rnd.uniform(170, 255)))
    C(d, c, c, 176, 3, fill=150)
    inner = canvas(S, S); di = ImageDraw.Draw(inner); C(di, c, c, 190, fill=18)
    inner = inner.filter(ImageFilter.GaussianBlur(20*SS))
    save(fin(ImageChops.lighter(glow(a, 6, .6), inner)), 'vong_lua.png')

# 3. vong_tran: vòng La Hán Trận, vành mảnh hai lớp, 18 dấu sen nhỏ (18 vị La Hán), lòng gần như trong suốt
def vong_tran():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a); c = S/2
    C(d, c, c, 240, 5); C(d, c, c, 226, 2)
    for i in range(18):
        t = i/18*2*math.pi - math.pi/2; x, y = c+233*math.cos(t), c+233*math.sin(t)
        C(d, x, y, 10, fill=0); C(d, x, y, 8, 2.2)
        for k in (-1, 0, 1):  # ba cánh sen nhỏ hướng vào tâm
            tt = t + math.pi + k*0.5
            L(d, [(x, y), (x+9*math.cos(tt), y+9*math.sin(tt))], 2)
    for i in range(72):  # vạch chia mảnh giữa hai vòng
        t = i/72*2*math.pi
        if i % 4 == 0: continue
        L(d, [(c+214*math.cos(t), c+214*math.sin(t)), (c+220*math.cos(t), c+220*math.sin(t))], 1.4, fill=170)
    for k in range(4):  # bốn nhánh mạch gấp góc chạy vào, dừng ở bán kính 150
        t = k/4*2*math.pi + math.pi/4; ux, uy = math.cos(t), math.sin(t); vx, vy = -uy, ux
        p0 = (c+ux*212, c+uy*212); p1 = (c+ux*186, c+uy*186); p2 = (p1[0]+vx*14, p1[1]+vy*14); p3 = (p2[0]-ux*30, p2[1]-uy*30)
        L(d, [p0, p1, p2, p3], 2, fill=150); C(d, p3[0], p3[1], 3, fill=150)
    inner = canvas(S, S); di = ImageDraw.Draw(inner); C(di, c, c, 220, fill=26)
    save(fin(ImageChops.lighter(glow(a, 3, .5), inner.filter(ImageFilter.GaussianBlur(30*SS)))), 'vong_tran.png')

# 4. cot_lua: cột lửa đứng, mép trên tơi thành lưỡi lửa (Đại Tu Di Chưởng). Dựng thẳng, quay về máy quay.
def cot_lua():
    W, H = 256, 512; a = canvas(W, H); d = ImageDraw.Draw(a); rnd = random.Random(5); c = W/2
    for i in range(60):
        x = c + rnd.gauss(0, 30); top = rnd.uniform(40, 200); w = rnd.uniform(10, 26)
        P(d, [(x-w, H-30), (x-w*.6, top+60), (x+rnd.uniform(-8, 8), top), (x+w*.6, top+60), (x+w, H-30)], fill=int(rnd.uniform(90, 200)))
    a = a.filter(ImageFilter.GaussianBlur(6*SS))
    core = canvas(W, H); dc = ImageDraw.Draw(core); P(dc, [(c-34, H-20), (c-14, 120), (c, 70), (c+14, 120), (c+34, H-20)], fill=255)
    core = core.filter(ImageFilter.GaussianBlur(10*SS))
    base = canvas(W, H); db = ImageDraw.Draw(base); db.ellipse([(c-110)*SS, (H-60)*SS, (c+110)*SS, (H-8)*SS], fill=200)
    base = base.filter(ImageFilter.GaussianBlur(8*SS))
    m = ImageChops.lighter(ImageChops.lighter(a, core), base)
    g = core.point(lambda v: 170 + int(v*85/255))
    save(fin(m, g), 'cot_lua.png')

# 5. vet_trao: ba vệt móng rồng cong song song (Long Trảo Thủ), đầu nhọn, gốc dày
def vet_trao():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a)
    for k, off in enumerate((-70, 0, 70)):
        pts = []
        for i in range(41):
            u = i/40; x = 90 + u*330; y = 256 + off + math.sin(u*math.pi)*(-60) + u*40
            pts.append((x, y))
        for i in range(len(pts)-1):
            u = i/40; w = 4 + 30*math.sin(min(1, u*1.25)*math.pi*0.5)*(1-u)**0.6
            L(d, [pts[i], pts[i+1]], w)
    save(fin(glow(a, 8, .55)), 'vet_trao.png')

# 6. xich_khoa: vòng xích khóa trên mục tiêu (Long Trảo Thủ: Trói), 12 mắt xích và 4 ổ khóa vuông
def xich_khoa():
    S = 256; a = canvas(S, S); d = ImageDraw.Draw(a); c = S/2
    for i in range(16):
        t = i/16*2*math.pi; x, y = c+96*math.cos(t), c+96*math.sin(t); ang = t + math.pi/2
        ux, uy = math.cos(ang), math.sin(ang); px, py = -uy, ux
        hw, hh = 16, 7 if i % 2 else 9
        q = [(x+ux*hw+px*hh, y+uy*hw+py*hh), (x-ux*hw+px*hh, y-uy*hw+py*hh), (x-ux*hw-px*hh, y-uy*hw-py*hh), (x+ux*hw-px*hh, y+uy*hw-py*hh), (x+ux*hw+px*hh, y+uy*hw+py*hh)]
        L(d, q, 5 if i % 2 else 3.5)
    for k in range(4):
        t = k/4*2*math.pi + math.pi/4; x, y = c+96*math.cos(t), c+96*math.sin(t)
        d.rectangle([(x-15)*SS, (y-13)*SS, (x+15)*SS, (y+15)*SS], fill=255)
        C(d, x, y-15, 10, 4); C(d, x, y+2, 4, fill=0)
    save(fin(glow(a, 4, .5)), 'xich_khoa.png')

# 7. vet_quyen: vệt quyền, cước ngắn (đầu tròn đặc như nắm tay, đuôi thon), nằm ngang hướng phải
def vet_quyen():
    W, H = 256, 128; a = canvas(W, H); d = ImageDraw.Draw(a)
    for i in range(80):
        u = i/79; x = 20 + u*200; r = 4 + 34*u**1.6
        C(d, x, H/2, r, fill=int(80 + 175*u))
    for k in (-1, 1):
        L(d, [(30, H/2+k*18), (170, H/2+k*30)], 2.5, fill=140)
    save(fin(glow(a, 5, .5)), 'vet_quyen.png')

# 8. phat_quang: quầng Phật quang tròn có tia (tay khi vận tụ khí, hông, chớp trúng đòn dùng sao.png của Võ Đang)
def phat_quang():
    S = 256; a = canvas(S, S); d = ImageDraw.Draw(a); c = S/2
    for i in range(24):
        t = i/24*2*math.pi; r2 = 120 if i % 2 == 0 else 92
        P(d, [(c+18*math.cos(t-.12), c+18*math.sin(t-.12)), (c+r2*math.cos(t), c+r2*math.sin(t)), (c+18*math.cos(t+.12), c+18*math.sin(t+.12))], fill=150 if i % 2 else 200)
    a = a.filter(ImageFilter.GaussianBlur(3*SS))
    core = canvas(S, S); dc = ImageDraw.Draw(core); C(dc, c, c, 40, fill=255); core = core.filter(ImageFilter.GaussianBlur(14*SS))
    save(fin(ImageChops.lighter(a, core)), 'phat_quang.png')

for f in (hat_trang, vong_lua, vong_tran, cot_lua, vet_trao, xich_khoa, vet_quyen, phat_quang): f()
