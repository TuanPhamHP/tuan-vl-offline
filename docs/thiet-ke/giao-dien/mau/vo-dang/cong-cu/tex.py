# Sinh bộ texture trắng xám cho hiệu ứng Võ Đang (RGBA, RGB = độ sáng, A = độ đặc)
import math, random, sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops
OUT = sys.argv[1]
SS = 4  # vẽ ở 4 lần rồi thu nhỏ để mịn cạnh

def canvas(w, h):
    return Image.new('L', (w*SS, h*SS), 0)

def fin(alpha, grey=None, w=None, h=None, blur=0):
    """alpha, grey ở cỡ SS; trả RGBA cỡ thật"""
    W, H = alpha.size
    if grey is None: grey = Image.new('L', (W, H), 255)
    if blur: alpha = alpha.filter(ImageFilter.GaussianBlur(blur*SS))
    a = alpha.resize((W//SS, H//SS), Image.LANCZOS)
    g = grey.resize((W//SS, H//SS), Image.LANCZOS)
    return Image.merge('RGBA', (g, g, g, a))

def glow(alpha, r, k=0.6):
    """thêm quầng mềm bao quanh nét"""
    g = alpha.filter(ImageFilter.GaussianBlur(r*SS)).point(lambda v: int(v*k))
    return ImageChops.lighter(alpha, g)

def save(img, name):
    img.save(f'{OUT}/{name}', optimize=True)
    print(name, img.size)

def L(d, pts, w, fill=255):
    d.line([(x*SS, y*SS) for x, y in pts], fill=fill, width=int(w*SS), joint='curve')

def C(d, cx, cy, r, w=None, fill=255):
    b = [(cx-r)*SS, (cy-r)*SS, (cx+r)*SS, (cy+r)*SS]
    if w: d.ellipse(b, outline=fill, width=int(w*SS))
    else: d.ellipse(b, fill=fill)

# 1. phu_van: vòng bùa linh quang, nét mạch in gấp góc vuông
def phu_van():
    S = 256; a = canvas(S, S); d = ImageDraw.Draw(a); c = S/2
    C(d, c, c, 118, 4); C(d, c, c, 104, 1.6)
    rnd = random.Random(7)
    for i in range(48):  # vạch chia
        t = i/48*2*math.pi; r1, r2 = (104, 112) if i % 6 else (98, 116)
        L(d, [(c+r1*math.cos(t), c+r1*math.sin(t)), (c+r2*math.cos(t), c+r2*math.sin(t))], 2 if i % 6 else 3)
    for k in range(8):  # 8 nhánh mạch gấp góc
        t = k/8*2*math.pi + math.pi/8
        ux, uy = math.cos(t), math.sin(t); vx, vy = -uy, ux
        r0 = 34; r1 = rnd.uniform(56, 70); off = rnd.choice([-1, 1])*rnd.uniform(10, 18)
        p0 = (c+ux*r0, c+uy*r0); p1 = (c+ux*r1, c+uy*r1); p2 = (p1[0]+vx*off, p1[1]+vy*off)
        p3 = (p2[0]+ux*(92-r1), p2[1]+uy*(92-r1))
        L(d, [p0, p1, p2, p3], 3)
        C(d, p3[0], p3[1], 5)
        d.rectangle([(p0[0]-4)*SS, (p0[1]-4)*SS, (p0[0]+4)*SS, (p0[1]+4)*SS], fill=255)
    C(d, c, c, 30, 3)
    # lõi: hai hình vuông lồng chéo (bát giác ấn), chấm giữa
    for rot in (0, math.pi/4):
        q = [(c+20*math.cos(rot+k*math.pi/2+math.pi/4), c+20*math.sin(rot+k*math.pi/2+math.pi/4)) for k in range(5)]
        L(d, q, 3)
    C(d, c, c, 6)
    save(fin(glow(a, 4, .5)), 'phu_van.png')

# 2. net_bua: 4 nét bùa rời, lưới 2x2
def net_bua():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a)
    strokes = [
        [(40, 70), (200, 70), (200, 130), (120, 130), (120, 200)],
        [(60, 50), (60, 190), (140, 190), (140, 110), (210, 110)],
        [(40, 128), (100, 128), (100, 60), (180, 60), (180, 196), (220, 196)],
        [(128, 36), (128, 100), (60, 100), (60, 170), (200, 170), (200, 220)]]
    for i, st in enumerate(strokes):
        ox, oy = (i % 2)*256, (i//2)*256
        pts = [(ox+x, oy+y) for x, y in st]
        L(d, pts, 9)
        x, y = pts[-1]; C(d, x, y, 10)
        x, y = pts[0]; d.rectangle([(x-8)*SS, (y-8)*SS, (x+8)*SS, (y+8)*SS], fill=255)
    save(fin(glow(a, 5, .55)), 'net_bua.png')

# 3. kiem_khi: thân luồng kiếm khí, mũi bên phải
def kiem_khi():
    W, H = 512, 128; a = canvas(W, H); g = canvas(W, H)
    da, dg = ImageDraw.Draw(a), ImageDraw.Draw(g)
    cy = H/2
    def blade(scale, fill, dd):
        pts = []
        for i in range(0, 101):
            x = 20 + i/100*450
            t = i/100
            hw = (t**1.6)*30*scale if t < .82 else 30*scale*max(0.0,1-(t-.82)/.18)**0.8
            pts.append((x, cy-hw))
        pts += [(510, cy)]
        pts += [(x, 2*cy-y) for x, y in reversed(pts[:-1])]
        dd.polygon([(x*SS, y*SS) for x, y in pts], fill=fill)
    blade(1.0, 255, da); blade(1.0, 150, dg); blade(.45, 255, dg)
    a = glow(a, 6, .45)
    save(fin(a, g.filter(ImageFilter.GaussianBlur(3*SS))), 'kiem_khi.png')

# 4. vet_chem: trăng khuyết, đuôi mờ dần theo cung
def vet_chem():
    S = 512; c = S/2; a = Image.new('L', (S*SS, S*SS)); px = a.load()
    import numpy as np
    yy, xx = np.mgrid[0:S*SS, 0:S*SS] / SS
    r = np.hypot(xx-c, yy-c); r2 = np.hypot(xx-c, yy-(c+60))
    ang = (np.degrees(np.arctan2(yy-c, xx-c)) + 360) % 360   # 180..360 là nửa trên
    band = (r < 240) & (r2 > 228)
    t = np.clip((ang-190)/150, 0, 1)                         # 0 đuôi, 1 đầu
    v = band * (t**1.3) * (ang > 185) * (ang < 355)
    edge = np.clip((240-r)/6, 0, 1)
    arr = (np.clip(v*edge, 0, 1)*255).astype('uint8')
    a = Image.fromarray(arr)
    grey = Image.fromarray((np.clip(.6+.4*t, 0, 1)*255).astype('uint8'))
    save(fin(glow(a, 5, .4), grey), 'vet_chem.png')

# 5. bat_quai: vành 8 quẻ (Hậu thiên), tâm rỗng
def bat_quai():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a); c = S/2
    C(d, c, c, 250, 6); C(d, c, c, 236, 2); C(d, c, c, 150, 3); C(d, c, c, 140, 1.5)
    # quẻ theo thứ tự Ly, Khôn, Đoài, Càn, Khảm, Cấn, Chấn, Tốn (1 = hào liền), hào trong cùng trước
    gua = [(1,0,1),(0,0,0),(1,1,0),(1,1,1),(0,1,0),(0,0,1),(1,0,0),(0,1,1)]
    for k, g in enumerate(gua):
        t = -math.pi/2 + k*math.pi/4
        ux, uy = math.cos(t), math.sin(t); vx, vy = -uy, ux
        for j, yang in enumerate(g):
            r = 168 + j*22; half = 46 - j*0 + (j*8)
            p = (c+ux*r, c+uy*r)
            seg = [(-half, half)] if yang else [(-half, -10), (10, half)]
            for s0, s1 in seg:
                L(d, [(p[0]+vx*s0, p[1]+vy*s0), (p[0]+vx*s1, p[1]+vy*s1)], 11)
        # vạch ngăn giữa các quẻ
        t2 = t + math.pi/8
        L(d, [(c+150*math.cos(t2), c+150*math.sin(t2)), (c+236*math.cos(t2), c+236*math.sin(t2))], 2)
    save(fin(glow(a, 5, .5)), 'bat_quai.png')

# 6. thai_cuc: dương trắng, âm xám đậm, nét viền trắng; độ đặc nền 50% để game nhân thêm
def thai_cuc():
    S = 512; c = S/2; R = 240
    import numpy as np
    yy, xx = np.mgrid[0:S*SS, 0:S*SS] / SS
    x, y = xx-c, yy-c; r = np.hypot(x, y)
    inside = r < R
    top = np.hypot(x, y+R/2) < R/2; bot = np.hypot(x, y-R/2) < R/2
    yang = ((x > 0) | top) & ~bot & inside
    eye_y = np.hypot(x, y+R/2) < R*.13; eye_d = np.hypot(x, y-R/2) < R*.13
    yang = (yang & ~eye_y) | eye_d
    grey = np.where(yang, 255, 70)
    alpha = np.where(inside, 0.5, 0.0)
    # nét: viền ngoài đôi, đường chữ S, viền mắt
    line = (np.abs(r-R) < 5) | (np.abs(r-(R-16)) < 2.2)
    sline = ((np.abs(np.hypot(x, y+R/2)-R/2) < 3) & (x < 0)) | ((np.abs(np.hypot(x, y-R/2)-R/2) < 3) & (x > 0))
    eyes = (np.abs(np.hypot(x, y+R/2)-R*.13) < 3) | (np.abs(np.hypot(x, y-R/2)-R*.13) < 3)
    ln = line | sline | eyes
    grey = np.where(ln, 255, grey); alpha = np.where(ln, 1.0, alpha)
    a = Image.fromarray((alpha*255).astype('uint8')); g = Image.fromarray(grey.astype('uint8'))
    save(fin(a, g), 'thai_cuc.png')

# 7. sao: sao bốn cánh có quầng
def sao():
    S = 256; c = S/2
    import numpy as np
    yy, xx = np.mgrid[0:S*SS, 0:S*SS] / SS
    x, y = np.abs(xx-c), np.abs(yy-c)
    star = np.clip(1 - (np.sqrt(x)+np.sqrt(y))/np.sqrt(112), 0, 1)**0.6
    star2 = np.clip(1 - (np.sqrt(np.abs(x-y)/1.41)+np.sqrt((x+y)/1.41))/np.sqrt(70), 0, 1)**0.8*.6
    halo = np.exp(-((xx-c)**2+(yy-c)**2)/(2*34**2))*.55
    v = np.clip(np.maximum(np.maximum(star, star2), halo), 0, 1)
    save(fin(Image.fromarray((v*255).astype('uint8'))), 'sao.png')

# 8. mai_rua: vảy lục giác lặp được (khít theo hai trục)
def mai_rua():
    S = 256; a = canvas(S, S); d = ImageDraw.Draw(a)
    g = Image.new('L', a.size, 0); dg = ImageDraw.Draw(g)
    nx, ny = 4, 2                        # 4 cột, 2 hàng đôi trên 256
    px, py = S/nx, S/ny                  # chu kỳ ngang, dọc
    r = px/math.sqrt(3)                  # bán kính đỉnh
    sy = py/(3*r)                        # ép dọc cho khít
    def hexpts(cx, cy, rr):
        return [((cx+rr*math.cos(math.pi/6+k*math.pi/3))*SS, (cy+rr*math.sin(math.pi/6+k*math.pi/3)*sy)*SS) for k in range(6)]
    for j in range(-1, ny*2+2):
        for i in range(-1, nx+2):
            cx = i*px + (px/2 if j % 2 else 0); cy = j*py/2
            d.polygon(hexpts(cx, cy, r*.93), fill=70)
            d.polygon(hexpts(cx, cy, r), outline=255, width=int(5*SS))
            d.polygon(hexpts(cx, cy, r*.62), outline=150, width=int(2*SS))
            dg.polygon(hexpts(cx, cy, r), fill=255)
    save(fin(a, g), 'mai_rua.png')

# 9. huyen_vu: rùa có rắn quấn, nét mảnh
def huyen_vu():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a)
    cx, cy = 256, 280
    d.ellipse([(cx-150)*SS, (cy-95)*SS, (cx+150)*SS, (cy+95)*SS], outline=255, width=6*SS)   # mai
    for k in range(6):
        t = k/6*2*math.pi
        L(d, [(cx+60*math.cos(t), cy+40*math.sin(t)), (cx+128*math.cos(t), cy+80*math.sin(t))], 3)
    pts = [(cx+60*math.cos(k/6*2*math.pi), cy+40*math.sin(k/6*2*math.pi)) for k in range(7)]
    L(d, pts, 3)
    # đầu rùa, chân
    C(d, cx+190, cy-20, 26, 5)
    L(d, [(cx+150, cy-10), (cx+168, cy-16)], 5)
    for sx, sy_ in [(-110, 80), (100, 80), (-130, -70), (110, -75)]:
        d.ellipse([(cx+sx-22)*SS, (cy+sy_-14)*SS, (cx+sx+22)*SS, (cy+sy_+14)*SS], outline=255, width=4*SS)
    # rắn: dải sin quấn quanh mai, ngóc đầu phía trên
    sp = []
    for i in range(141):
        t = i/140
        ang = math.pi*(.9 + 2.2*t)
        rr = 175 - 20*math.sin(t*math.pi)
        sp.append((cx + rr*math.cos(ang), cy - 20 + 0.62*rr*math.sin(ang) - 70*t*t))
    L(d, sp, 9)
    hx, hy = sp[-1]
    d.polygon([((hx-6)*SS, (hy+14)*SS), ((hx+34)*SS, (hy-10)*SS), ((hx-4)*SS, (hy-20)*SS)], fill=255)
    save(fin(glow(a, 6, .5)), 'huyen_vu.png')

# 10. day_leo: dây leo có lá và nút mạch
def day_leo():
    W, H = 512, 128; a = canvas(W, H); d = ImageDraw.Draw(a); cy = H/2
    pts = [(x, cy + 22*math.sin(x/512*4*math.pi)) for x in range(8, 505, 4)]
    for i in range(len(pts)-1):
        w = 9 - 6*i/len(pts)
        L(d, [pts[i], pts[i+1]], w)
    for k in range(1, 9):
        x = k*56; y = cy + 22*math.sin(x/512*4*math.pi); s = 1 if k % 2 else -1
        lx, ly = x+14, y - s*26
        leaf = [(x, y), (lx-10, ly+s*6), (lx+12, ly - s*4), (x+6, y)]
        d.polygon([(px*SS, py*SS) for px, py in leaf], fill=255)
        if k % 3 == 0:
            d.rectangle([(x-5)*SS, (y+s*16-5)*SS, (x+5)*SS, (y+s*16+5)*SS], outline=255, width=2*SS)
    save(fin(glow(a, 4, .5)), 'day_leo.png')

# 11. hat: 16 hạt, lưới 4x4 ô 128
def hat():
    S = 512; a = canvas(S, S); d = ImageDraw.Draw(a); rnd = random.Random(3)
    def cell(i): return (i % 4)*128 + 64, (i//4)*128 + 64
    # 0 chấm mềm
    x, y = cell(0); C(d, x, y, 30)
    # 1 tia thẳng
    x, y = cell(1); d.polygon([((x-56)*SS, y*SS), (x*SS, (y-6)*SS), ((x+56)*SS, y*SS), (x*SS, (y+6)*SS)], fill=255)
    # 2 lá
    x, y = cell(2); d.polygon([((x-40)*SS, (y+30)*SS), ((x-20)*SS, (y-20)*SS), ((x+40)*SS, (y-36)*SS), ((x+16)*SS, (y+20)*SS)], fill=255)
    L(d, [(x-40, y+30), (x+30, y-28)], 2, fill=120)
    # 3 tinh thể băng
    x, y = cell(3); d.polygon([(x*SS, (y-52)*SS), ((x+16)*SS, (y-6)*SS), (x*SS, (y+52)*SS), ((x-16)*SS, (y-6)*SS)], fill=255)
    L(d, [(x, y-52), (x, y+52)], 2, fill=150)
    # 4 than hồng (đa giác méo)
    x, y = cell(4); d.polygon([((x+rnd.uniform(18, 30)*math.cos(k)) * SS, (y+rnd.uniform(18, 30)*math.sin(k))*SS) for k in [i*0.9 for i in range(7)]], fill=255)
    # 5 đá vụn
    x, y = cell(5); d.polygon([((x-30)*SS, (y+18)*SS), ((x-12)*SS, (y-28)*SS), ((x+30)*SS, (y-14)*SS), ((x+24)*SS, (y+26)*SS)], fill=200)
    L(d, [(x-12, y-28), (x+4, y+4), (x+24, y+26)], 2, fill=255)
    # 6 mảnh bùa
    x, y = cell(6); L(d, [(x-40, y-30), (x+20, y-30), (x+20, y+10), (x-20, y+10), (x-20, y+40)], 7)
    # 7 giọt
    x, y = cell(7); C(d, x, y+14, 24); d.polygon([((x-22)*SS, (y+8)*SS), (x*SS, (y-46)*SS), ((x+22)*SS, (y+8)*SS)], fill=255)
    # 8 sao nhỏ 4 cánh
    x, y = cell(8)
    d.polygon([(x*SS, (y-50)*SS), ((x+8)*SS, (y-8)*SS), ((x+50)*SS, y*SS), ((x+8)*SS, (y+8)*SS), (x*SS, (y+50)*SS), ((x-8)*SS, (y+8)*SS), ((x-50)*SS, y*SS), ((x-8)*SS, (y-8)*SS)], fill=255)
    # 9 vòng nhỏ
    x, y = cell(9); C(d, x, y, 44, 6)
    # 10 khói (đốm mềm chồng)
    x, y = cell(10)
    for k in range(6): C(d, x+rnd.uniform(-22, 22), y+rnd.uniform(-18, 18), rnd.uniform(16, 26), fill=150)
    # 11 vệt cắt ngắn
    x, y = cell(11); d.polygon([((x-54)*SS, (y+20)*SS), ((x+54)*SS, (y-20)*SS), ((x+50)*SS, (y-14)*SS), ((x-46)*SS, (y+24)*SS)], fill=255)
    # 12 mảnh lục giác
    x, y = cell(12); d.polygon([((x+40*math.cos(math.pi/6+k*math.pi/3))*SS, (y+40*math.sin(math.pi/6+k*math.pi/3))*SS) for k in range(6)], outline=255, width=6*SS)
    # 13 chấm đôi
    x, y = cell(13); C(d, x-16, y, 14); C(d, x+20, y-6, 8)
    # 14 tia lửa dài
    x, y = cell(14); d.polygon([((x-58)*SS, (y+8)*SS), ((x+58)*SS, (y-3)*SS), ((x+58)*SS, (y+3)*SS)], fill=255)
    # 15 lục giác vỡ
    x, y = cell(15)
    hp = [(x+40*math.cos(math.pi/6+k*math.pi/3), y+40*math.sin(math.pi/6+k*math.pi/3)) for k in range(6)]
    L(d, hp[:4], 6); L(d, [hp[4], hp[5]], 6)
    al = glow(a, 3, .5)
    # hạt mềm (0, 10) làm mờ riêng
    save(fin(al), 'hat.png')

# 12. vong: vòng mảnh mềm
def vong():
    S = 256; c = S/2
    import numpy as np
    yy, xx = np.mgrid[0:S*SS, 0:S*SS] / SS
    r = np.hypot(xx-c, yy-c)
    v = np.exp(-((r-118)**2)/(2*3.0**2)) + 0.35*np.exp(-((r-118)**2)/(2*9.0**2))
    save(fin(Image.fromarray((np.clip(v, 0, 1)*255).astype('uint8'))), 'vong.png')

for f in [phu_van, net_bua, kiem_khi, vet_chem, bat_quai, thai_cuc, sao, mai_rua, huyen_vu, day_leo, hat, vong]:
    f()
