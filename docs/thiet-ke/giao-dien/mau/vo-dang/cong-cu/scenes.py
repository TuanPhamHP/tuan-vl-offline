import math, random, sys
# Chạy từ gốc repo: python3 docs/thiet-ke/giao-dien/mau/vo-dang/cong-cu/scenes.py
import os
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, *['..']*6))
sys.argv = [sys.argv[0], os.path.join(ROOT, 'Assets/Game/Art/Fx/Resources/Fx/VoDang'), os.path.join(HERE, '..', 'storyboard')]
exec(open(os.path.join(HERE, 'sb.py')).read())

def rune(fr, el, n=4, op=1.0, f=0.5, z=1.0, size=0.8):
    b, r, g = EL[el]; x, y = fr.P(f, 0, z); w = size*fr.kx*1.15
    fr.sprite(tex('phu_van.png'), x, y, w, w*0.95, tint=b, rim=r, op=op*(0.55 if n < 4 else 1))
    for i in range(n):
        fr.sprite(cell('net_bua.png', i, 2), x, y, w*0.8, tint=g, op=op*0.8, mode='a')
    fr.glowdot(x, y, w*0.25, g, op*0.5)
def shards(fr, x, y, el, n=8, R=30, seed=1, op=1):
    b, r, g = EL[el]; rnd = random.Random(seed)
    for i in range(n):
        a = rnd.uniform(0, 2*math.pi); d = rnd.uniform(.4, 1)*R
        fr.sprite(cell('hat.png', 6), x+math.cos(a)*d, y+math.sin(a)*d*0.8, R*0.35, rot=rnd.uniform(0, 6), tint=g, op=op, mode='a')
def hit(fr, f, sd, el, h=0.9, seed=2, n=5, part=0, size=1.0):
    b, r, g = EL[el]; x, y = fr.P(f, sd, h); rnd = random.Random(seed)
    fr.sprite(cell('hat.png', 11), x, y, 0.6*fr.kx*1.6*size, rot=rnd.uniform(-.5, .5), tint=b, rim=r)
    for i in range(n):
        a = rnd.uniform(0, 2*math.pi); d = rnd.uniform(.2, .6)*fr.kx*size
        fr.sprite(cell('hat.png', part), x+math.cos(a)*d, y+math.sin(a)*d, fr.kx*0.22*size, rot=a, tint=g, mode='a')
def bolt(fr, f0, f1, sd, z, el, width=0.3, op=1, tail=True, rot=0):
    b, r, g = EL[el]; x0, y0 = fr.P(f0, sd, z); x1, y1 = fr.P(f1, sd, z)
    L = math.hypot(x1-x0, y1-y0); ang = math.atan2(y1-y0, x1-x0)
    cx, cy = (x0+x1)/2, (y0+y1)/2
    fr.sprite(tex('kiem_khi.png'), cx, cy, L, width*fr.kx*1.6, rot=-ang, tint=b, rim=r, op=op)
    if tail: fr.sprite(tex('kiem_khi.png'), cx, cy, L*1.1, width*fr.kx*2.6, rot=-ang, tint=g, op=op*0.45, mode='a')
def label(fr, txt, x, y, col):
    im = fr.img(); d = ImageDraw.Draw(im)
    d.text((x, y), txt, font=font(15, True), fill=col, stroke_width=2, stroke_fill=(20, 20, 20), anchor='mm')
    fr.c = np.asarray(im).astype(float)/255
def mobs(fr, pts, h=1.5):
    for f, sd in pts: fr.actor(f, sd, h, body='#5a2e2a', trim='#8a4a3a', face=-1, mob=True)

# ---------- 1. Tích Dương Kiếm Khí ----------
def tichduong():
    K = 62; fs = []
    M = [(4.2, -0.2), (5.6, 0.3), (6.8, -0.1)]
    a = Frame(K); rune(a, 'hoa', 2); mobs(a, M)
    for i in range(10): a.glowdot(*a.P(0.5+random.uniform(-.3, .3), random.uniform(-.2, .2), 1.1+random.uniform(0, .5)), 3, '#ffd480', .8)
    a.actor(0, 0, pose='seal'); a.flush_actors(); a.sword(*a.P(-0.35, 0.1, 1.25), 200); fs.append(a)
    b = Frame(K); mobs(b, M); b.actor(0, 0, pose='forward'); b.flush_actors()
    shards(b, *b.P(0.5, 0, 1.0), 'hoa', 10, 26)
    bolt(b, 1.6, 3.4, 0, 0.9, 'hoa', 0.35); b.sword(*b.P(2.2, 0, 1.15), 0)
    for i in range(6): b.sprite(cell('hat.png', 10), *b.P(1.0-i*0.12, 0, 0.9+i*0.03), 18, tint='#9a9a9a', op=.25)
    fs.append(b)
    c = Frame(K)
    for f in (4.2, 5.6): c.on_ground(cell('hat.png', 10), f, 0, 0.6, tint='#2a1a10', op=.5)
    mobs(c, M); c.actor(0, 0); c.flush_actors()
    for f in [1.5+i*0.5 for i in range(10)]: c.sprite(cell('hat.png', 10), *c.P(f, 0, 0.9), 22, tint='#cfcfcf', op=.22)
    hit(c, 4.2, -0.2, 'hoa', part=4); hit(c, 5.6, 0.3, 'hoa', seed=4, part=4)
    bolt(c, 6.2, 8.0, 0, 0.9, 'hoa', 0.35, op=.9)
    fs.append(c)
    board('tichduong', 'Tích Dương Kiếm Khí', 'hoa', 'Hỏa · đạn xuyên cả hàng · thi triển 0,8 s, phát ở 0,36 s · tầm 7, bay 13 ô/s · luồng 1,6 × 0,3 ô',
      fs, [('1. Tụ khí · 0 → 0,36 s', 'Bùa Hỏa 2 nét trước ngực (vòng 0,8 ô, cao 1 ô); than hồng bốc lên; kiếm rút ra sau vai, mũi chĩa tới.'),
           ('2. Phát chiêu · 0,36 s', 'Bùa vỡ thành mảnh cộng sáng; luồng kiếm khí lõi vàng cam viền đỏ sẫm, đuôi lửa 1,2 ô; kiếm bay theo 2 ô rồi về.'),
           ('3. Trúng, dư âm · 0,6 → 1,0 s', 'Mỗi quái bị xuyên: nổ than 0,6 ô, vết cháy 0,5 ô mờ trong 0,5 s; khói xám nhạt dọc đường bay mờ trong 0,4 s.')], K)

# ---------- 2. Triền Mộng Kiếm Ý ----------
def trienmong():
    K = 60; T = 5.0; fs = []
    M = [(5.0, 0.0), (4.0, 1.0), (5.9, -0.9), (4.6, -1.3)]
    a = Frame(K); mobs(a, M); a.actor(0, 0, pose='forward'); a.flush_actors()
    a.sword(*a.P(3.0, 0, 1.6), -18); a.glowdot(*a.P(3.0, 0, 1.6), 6, '#d4ffb8')
    a.ring(T, 0, 2, 2, '#7fe08a', .5, rim='#1e5a2a'); fs.append(a)
    b = Frame(K); b.ring(T, 0, 2, 3, '#7fe08a', 1, rim='#1e5a2a')
    for k in range(6): b.on_ground(tex('day_leo.png'), T+math.cos(k)*1.0, math.sin(k)*1.0, 2.0, rot=k*1.047, tint='#7fe08a', rim='#1e5a2a')
    mobs(b, M); b.actor(0, 0); b.flush_actors(); b.sword(*b.P(T, 0, 0.35), 90)
    fs.append(b)
    c = Frame(K); c.ring(T, 0, 2, 1.5, '#7fe08a', .35)
    mobs(c, M); c.actor(0, 0); c.flush_actors()
    for f, sd in M:
        c.ring(f, sd, 0.32, 3, '#7fe08a', 1, rim='#1e5a2a', z=0.15); c.ring(f, sd, 0.3, 3, '#7fe08a', 1, rim='#1e5a2a', z=0.32)
        c.sprite(cell('hat.png', 2), *c.P(f+0.25, sd, 0.4), 14, tint='#7fe08a', rim='#1e5a2a')
    label(c, 'Chậm', *c.P(5.0, 0, 2.0), (108, 196, 255)); fs.append(c)
    board('trienmong', 'Triền Mộng Kiếm Ý', 'moc', 'Mộc · vùng chọn bán kính 2 · thi triển 0,2 s (tức thì), phát ở 0,09 s · tầm 7 · chậm 50 → 70% trong 8 s',
      fs, [('1. Phát · 0,09 s', 'Quá ngắn nên không có bùa: mũi kiếm lóe lục; kiếm vút tới tâm vùng. Vòng ngoài hiện mờ trước.'),
           ('2. Trói · 0,1 → 0,35 s', '6 dây leo linh quang bò xoắn từ chỗ kiếm cắm ra mép vòng bán kính 2 trong 0,25 s; vòng ngoài mảnh 0,08 ô.'),
           ('3. Dư âm · tới 8 s', 'Hai vòng dây quấn chân mỗi quái (cao 0,4 ô) giữ suốt thời gian chậm; nét dây trên đất tan sau 1,2 s.')], K)

# ---------- 3. Vô Ngã Tâm Pháp ----------
def vonga():
    K = 110; fs = []; O = 0.0
    def shell(fr, op, lay2=False):
        x, y = fr.P(0, 0, 0.0); H = 2.0*fr.kz; W = 1.4*fr.kx
        mask = Image.new('L', (FW, FH), 0); dm = ImageDraw.Draw(mask)
        dm.ellipse([x-W/2, y-H*0.98, x+W/2, y+H*0.06], fill=255)
        inner = Image.new('L', (FW, FH), 0); di = ImageDraw.Draw(inner)
        di.ellipse([x-W/2+W*0.14, y-H*0.98+H*0.1, x+W/2-W*0.14, y+H*0.06-H*0.07], fill=255)
        ring = Image.fromarray(np.clip(np.asarray(mask).astype(int) - (np.asarray(inner)*0.75).astype(int), 0, 255).astype('uint8')).filter(ImageFilter.GaussianBlur(6))
        hexes = tex('mai_rua.png').resize((128, 128)); tile = Image.new('RGBA', (FW, FH))
        for i in range(0, FW, 128):
            for j in range(0, FH, 128): tile.paste(hexes, (i, j))
        ta = np.asarray(tile).astype(float); ta[..., 3] *= np.asarray(ring).astype(float)/255*op
        fr.layer(Image.fromarray(ta.astype('uint8')), '#8fe3ff', 1, 'n')
        fr.draw(lambda d, k: d.ellipse([(x-W/2)*k, (y-H*0.98)*k, (x+W/2)*k, (y+H*0.06)*k], outline=255, width=int(3*k)), '#8fe3ff', op, rim='#2a4a58')
        if lay2: fr.draw(lambda d, k: d.ellipse([(x-W/2-6)*k, (y-H*0.98-6)*k, (x+W/2+6)*k, (y+H*0.06+6)*k], outline=255, width=int(2*k)), '#fff0c0', op)
    a = Frame(K, FW*0.5, FH*0.78); a.actor(0, 0, pose='seal'); a.flush_actors()
    for i in range(4):
        t = i/4*2*math.pi + 0.4; a.sprite(cell('net_bua.png', i, 2), *a.P(1.2*math.cos(t)*0.8, 1.2*math.sin(t), 0.9), 34, tint='#8fe3ff', rim='#2a4a58')
    a.sword(*a.P(-0.6, -0.4, 1.3), 160); a.ring(0, 0, 1.2, 1.5, '#8fe3ff', .5, z=0.9); fs.append(a)
    b = Frame(K, FW*0.5, FH*0.78); b.actor(0, 0); b.flush_actors(); shell(b, 0.7)
    for i in range(10): b.glowdot(*b.P(random.uniform(-.7, .7), random.uniform(-.4, .4), random.uniform(0, 1.6)), 3, '#ffffff', .7)
    fs.append(b)
    c = Frame(K, FW*0.5, FH*0.78); c.actor(0, 0); c.actor(1.3, 0.1, 1.5, body='#5a2e2a', trim='#8a4a3a', face=-1, mob=True, pose='forward'); c.flush_actors(); shell(c, 0.3)
    x, y = c.P(0.55, 0.05, 0.9); c.sprite(cell('hat.png', 12), x, y, 60, tint='#ffffff', rim='#2a4a58'); c.sprite(tex('sao.png'), x, y, 90, tint='#8fe3ff', op=.8, mode='a')
    for i in range(5): c.glowdot(x-12-i*9, y+random.uniform(-10, 10), 3, '#6cc4ff', .9)
    for i in range(3):
        t = i/3*2*math.pi; c.sprite(cell('hat.png', 6), *c.P(0.45*math.cos(t), 0.45*math.sin(t), 1.05), 16, tint='#8fe3ff', rim='#2a4a58')
    fs.append(c)
    board('vonga', 'Vô Ngã Tâm Pháp', 'vo', 'Tăng sức, khiên nội lực · thi triển 1,0 s, phát ở 0,45 s · duy trì 60 → 180 s · khiên cao 2 ô, rộng 1,4 ô',
      fs, [('1. Tụ khí · 0 → 0,45 s', 'Kết ấn trước bụng; 4 nét bùa viết quanh người thành vòng 1,2 ô xoay chậm; kiếm bay một vòng quanh người.'),
           ('2. Thành khiên · 0,45 → 0,7 s', 'Vỏ bầu dục ghép vảy lục giác mọc từ chân lên trong 0,25 s; viền đặc 35%, lõi trong suốt để thấy rõ nhân vật.'),
           ('3. Duy trì, chặn đòn', 'Khiên chỉ còn viền mảnh 15% và 3 phù văn ngang ngực. Bị đánh: vảy ở điểm trúng sáng 0,15 s, hạt lam bay vào ngực (nội lực bị trừ).')], K)

# ---------- 4. Thái Thanh Kiếm Khí ----------
def thaithanh():
    K = 62; fs = []; M = [(3.2, -1.4), (4.2, 0.4), (2.6, 1.6), (4.6, -2.6)]
    a = Frame(K); mobs(a, M); a.actor(0, 0, pose='up'); a.flush_actors(); a.sword(*a.P(0.1, 0, 2.3), -90)
    rune(a, 'kim', 1, f=0.4, z=1.3); fs.append(a)
    b = Frame(K); b.on_ground(tex('vet_chem.png'), 0, 0, 10.4, rot=math.radians(90), tint='#e8eef5', rim='#46505e')
    mobs(b, M); b.actor(0, 0, pose='forward'); b.flush_actors()
    for i in range(12):
        t = math.radians(-66 + i*12); b.sprite(cell('hat.png', 14), *b.P(5.1*math.cos(t), 5.1*math.sin(t)), 34, rot=-math.atan2(math.sin(t)*.5, math.cos(t)), tint='#fff3c4', mode='a')
    fs.append(b)
    c = Frame(K); c.on_ground(tex('vet_chem.png'), 0, 0, 10.4, rot=math.radians(90), tint='#e8eef5', op=.25)
    mobs(c, M); c.actor(0, 0); c.flush_actors()
    for i, (f, sd) in enumerate(M[:3]): hit(c, f, sd, 'kim', seed=i, part=1); label(c, 'Chậm', *c.P(f, sd, 2.0), (108, 196, 255))
    c.draw(lambda d, k: [d.line([(x*k, y*k) for x, y in [c.P(0, 0), c.P(5*math.cos(math.radians(t)), 5*math.sin(math.radians(t)))]], fill=255, width=k) for t in (-66, 66)], '#ffffff', .6)
    fs.append(c)
    board('thaithanh', 'Thái Thanh Kiếm Khí', 'kim', 'Kim · cận chiến quét quạt · thi triển 0,6 s, phát ở 0,27 s · tầm 5 · vẽ theo vùng trúng của sim ±66° (tài liệu ghi 90°)',
      fs, [('1. Tụ khí · 0 → 0,27 s', 'Kiếm vọt lên trên đầu; bùa Kim 1 nét ngang.'),
           ('2. Phát chiêu · 0,27 → 0,39 s', 'Vệt chém trăng khuyết quét trái sang phải trong 0,12 s, bán kính 5, dày 0,5 ô ở mép ngoài, mỏng về 0 ở gốc; 12 tia sắc ở mép.'),
           ('3. Trúng, dư âm · tới 0,7 s', 'Tia tóe trắng và vàng nhạt, vệt cắt 0,7 ô; dấu quạt mờ trên đất 0,3 s. Hai đường trắng mảnh chỉ để đánh dấu biên vùng trúng.')], K)

# ---------- 5. Lạc Sương Kiếm Ý ----------
def lacsuong():
    K = 58; T = 5.0; fs = []; M = [(5.0, 0.2), (4.0, -1.2), (6.0, 1.0), (5.6, -1.6)]
    a = Frame(K); mobs(a, M); a.actor(0, 0, pose='up'); a.flush_actors(); a.sword(*a.P(T, 0, 2.6), 90, L=60)
    for i in range(6): a.sprite(cell('hat.png', 10), *a.P(0.6, 0, 1.3+i*0.1), 22, tint='#dff4ff', op=.25)
    fs.append(a)
    b = Frame(K); b.ring(T, 0, 2.5, 7, '#6cc4ff', 1, rim='#173f6e'); b.on_ground(tex('vong.png'), T, 0, 5.2, tint='#dff4ff', op=.6, mode='a')
    for k in range(8):
        t = k/8*2*math.pi; x, y = b.P(T+2.5*math.cos(t), 2.5*math.sin(t), 0.2)
        b.sprite(cell('hat.png', 3), x, y, 22, 0.4*b.kz*1.3, tint='#dff4ff', rim='#173f6e', anchor=(0.5, 0.85))
    b.on_ground(cell('hat.png', 12), T, 0, 3.2, tint='#dff4ff', op=.2)
    mobs(b, M); b.actor(0, 0, pose='down'); b.flush_actors(); b.sword(*b.P(T, 0, 0.4), 90, L=60)
    fs.append(b)
    c = Frame(K); c.ring(T, 0, 2.5, 2, '#6cc4ff', .3)
    mobs(c, M); c.actor(0, 0); c.flush_actors()
    for f, sd in M:
        for dx in (-0.25, 0.25):
            x, y = c.P(f+dx*0.2, sd+dx, 0.9); c.sprite(cell('hat.png', 8), x, y, 20, tint='#dff4ff', rim='#173f6e')
        for i in range(3): c.glowdot(*c.P(f+random.uniform(-.3, .3), sd+random.uniform(-.3, .3), random.uniform(.2, 1.4)), 2.5, '#ffffff', .8)
    label(c, 'Khóa tay', *c.P(5.0, 0.2, 2.0), (185, 140, 255)); fs.append(c)
    board('lacsuong', 'Lạc Sương Kiếm Ý', 'thuy', 'Thủy · vùng chọn bán kính 2,5 · thi triển 0,4 s, phát ở 0,18 s · tầm 7 · khóa tay 8 s',
      fs, [('1. Tụ khí · 0 → 0,18 s', 'Không bùa (quá ngắn); mũi kiếm tỏa hơi lạnh; kiếm bay lên trên tâm vùng 2 ô.'),
           ('2. Phát chiêu · 0,18 → 0,4 s', 'Kiếm đâm xuống; vòng sương lan tới bán kính 2,5 trong 0,2 s: vành băng dày 0,3 ô, 8 mảnh băng cao 0,4 ô trồi rồi vỡ; lõi chỉ hoa văn 20%.'),
           ('3. Dư âm · tới 8 s', 'Hai cổ tay mỗi quái có bông tuyết nhỏ và hạt tuyết rơi chậm suốt thời gian khóa tay; hơi sương thấp tan sau 0,6 s.')], K)

# ---------- 6. Huyền Vũ Kiếm Trận ----------
def huyenvu():
    K = 62; T = 4.0; fs = []; M = [(6.2, -0.8), (6.6, 0.9), (7.2, 0.0)]
    def wall(fr, grow=1.0, op=1.0, turtle=0.25):
        half = 2.5*grow; H = 1.2
        # tấm vảy: hình chữ nhật đứng dọc trục s tại f = T
        dx, ds = 0.55, 0.835   # tường vuông góc hướng nhìn; vẽ chéo để thấy chiều dài
        x0, y0 = fr.P(T-dx*half, -ds*half, 0); x1, y1 = fr.P(T+dx*half, ds*half, 0); hz = H*fr.kz
        hx = tex('mai_rua.png').resize((48, 48)); tile = Image.new('RGBA', (FW, FH))
        for i in range(0, FW, 48):
            for j in range(0, FH, 48): tile.paste(hx, (i, j))
        m = Image.new('L', (FW, FH), 0); ImageDraw.Draw(m).polygon([(x0, y0), (x1, y1), (x1, y1-hz), (x0, y0-hz)], fill=int(255*0.55*op))
        ta = np.asarray(tile).astype(float); ta[..., 3] *= np.asarray(m).astype(float)/255
        fr.layer(Image.fromarray(ta.astype('uint8')), '#e0b85a', 1, rim='#563a12')
        fr.draw(lambda d, k: d.line([(x0*k, (y0-hz)*k), (x1*k, (y1-hz)*k)], fill=255, width=int(3*k)), '#fff0c0', .9*op)
        for i in range(9):
            t = -half + i*(2*half/8); x, y = fr.P(T+dx*t, ds*t, 0)
            fr.sprite(tex('kiem_khi.png'), x, y - hz/2, hz*1.15, 14, rot=math.pi/2, tint='#e0b85a', rim='#563a12', op=op)
        if turtle:
            x, y = fr.P(T, 0, H*0.55); fr.sprite(tex('huyen_vu.png'), x, y, 2.2*fr.kx*1.2, tint='#fff0c0', op=turtle)
    a = Frame(K); mobs(a, M); a.actor(0, 0, pose='down'); a.flush_actors()
    for i in range(3): a.on_ground(cell('net_bua.png', i, 2), 0.9, -0.5+i*0.5, 0.7, tint='#e0b85a', rim='#563a12')
    for i in range(6): a.sprite(cell('hat.png', 5), *a.P(0.9+random.uniform(-.4, .4), random.uniform(-.6, .6), random.uniform(.1, .5)), 12, tint='#a08050')
    fs.append(a)
    b = Frame(K); mobs(b, M); b.actor(0, 0); b.flush_actors(); wall(b, 0.75, 1.0, 0.3); b.sword(*b.P(T, 0, 0.5), 90)
    fs.append(b)
    c = Frame(K); c.actor(0, 0); c.actor(4.7, 0.6, 1.5, body='#5a2e2a', trim='#8a4a3a', face=-1, mob=True); mobs(c, [(6.6, -0.9), (7.1, 1.0)]); c.flush_actors(); wall(c, 1, 1, 0.1)
    x, y = c.P(T, 0.6, 0.6); c.sprite(tex('sao.png'), x, y, 80, tint='#fff0c0', mode='a'); c.ring(4.5, 0.6, 0.8, 3, '#e0b85a', .8, a0=-70, a1=70, z=0.3)
    fs.append(c)
    board('huyenvu', 'Huyền Vũ Kiếm Trận', 'tho', 'Thổ · tường dài 5 ô, cao 1,2 ô · thi triển 0,8 s, phát ở 0,36 s · tầm 8 · đứng 6 → 10 s',
      fs, [('1. Tụ khí · 0 → 0,36 s', 'Bùa Thổ 3 nét vẽ trên đất trước mặt; đá vụn nảy lên.'),
           ('2. Dựng tường · 0,36 → 0,66 s', 'Kiếm cắm xuống đích; tường mọc từ giữa ra hai đầu: 9 thanh kiếm khí dựng đứng xen vảy mai rùa đặc 50%; bóng Huyền Vũ mờ 25% rồi còn 10%.'),
           ('3. Quái chạm tường', 'Vảy ở chỗ chạm bừng sáng, sóng đẩy cung 1 ô, quái lùi 1 ô. Hết giờ: tường sụp từ hai đầu vào giữa 0,4 s thành đá vụn.')], K)

# ---------- 7. Ngự Kiếm Quyết ----------
def ngukiem():
    K = 56; D = 6.5; fs = []
    a = Frame(K); a.actor(0, 0, pose='seal'); a.flush_actors(); a.sword(*a.P(0.8, 0, 0.9), 0); a.ring(D, 0, 0.5, 1.5, '#8fe3ff', .5); fs.append(a)
    b = Frame(K); b.actor(0, 0, alpha=0.4); b.flush_actors()
    bolt(b, 0.2, D, 0, 0.8, 'vo', 0.25); shards(b, *b.P(0.1, 0, 0.9), 'vo', 8, 30, op=1); b.sword(*b.P(D-0.2, 0, 0.8), 0)
    fs.append(b)
    c = Frame(K); c.actor(D, 0); c.actor(0, 0, alpha=0.25); c.flush_actors()
    c.ring(D, 0, 1.0, 3, '#8fe3ff', 1, rim='#2a4a58'); c.on_ground(tex('vong.png'), D, 0, 2.2, tint='#ffffff', op=.6, mode='a')
    bolt(c, 0.3, D-0.4, 0, 0.8, 'vo', 0.12, op=.35); fs.append(c)
    board('ngukiem', 'Ngự Kiếm Quyết', 'vo', 'Lướt · thi triển 0,15 s, phát ở 0,07 s · tầm 6 → 9 (ví dụ 7 ô)',
      fs, [('1. Bấm · 0 → 0,07 s', 'Không tụ khí. Hai tay kết ấn, kiếm bay ra trước dẫn đường; điểm đến có vòng mờ.'),
           ('2. Lướt · 0,07 → 0,2 s', 'Nhân vật tan thành 5 đến 6 mảnh bùa; vệt sáng thẳng dày 0,25 ô nối điểm đi tới điểm đến, mờ trong 0,25 s.'),
           ('3. Đáp · 0,2 → 0,5 s', 'Kiếm cắm xuống, nhân vật hiện từ trên xuống trong 0,12 s, vòng sóng 1 ô; dư ảnh mờ 40% ở điểm đi tan trong 0,3 s.')], K)

# ---------- 8. Bát Quái Kiếm Khí ----------
def batquai():
    K = 44; T = 6.0; R = 4.5; fs = []
    M = [(6.0, 0.0), (4.4, 1.6), (7.4, -1.8), (5.2, -2.6), (7.8, 1.9)]
    a = Frame(K, FW*0.14); mobs(a, M); a.actor(0, 0, pose='seal'); a.flush_actors()
    x, y = a.P(0.5, 0, 1.0); a.sprite(tex('bat_quai.png'), x, y, 0.8*K*1.3, tint='#e0b85a', rim='#563a12'); fs.append(a)
    b = Frame(K, FW*0.14); b.on_ground(tex('bat_quai.png'), T, 0, 2*R, rot=0.3, tint='#e0b85a', rim='#563a12')
    b.on_ground(tex('thai_cuc.png'), T, 0, 0.8, tint='#e0b85a', op=.6)
    mobs(b, M); b.actor(0, 0); b.flush_actors()
    for k in range(8):
        t = k/8*2*math.pi + 0.3; x, y = b.P(T+(R-0.5)*math.cos(t), (R-0.5)*math.sin(t))
        b.sprite(tex('kiem_khi.png'), x, y-24, 50, 10, rot=math.pi/2, tint='#e0b85a', rim='#563a12')
    for f, sd in M:
        b.draw(lambda d, k, f=f, sd=sd: d.line([(p[0]*k, p[1]*k) for p in [b.P(f, sd), b.P(T+(f-T)*1.25, sd*1.25)]], fill=255, width=int(2*k)), '#fff0c0', .8)
    label(b, 'Trói', *b.P(6.0, 0, 2.1), (127, 224, 138)); fs.append(b)
    c = Frame(K, FW*0.14); c.on_ground(tex('bat_quai.png'), T, 0, 2*R, rot=0.55, tint='#fff0c0', rim='#563a12')
    c.on_ground(tex('vong.png'), T, 0, 2*R+0.4, tint='#fff0c0', op=.3, mode='a')
    mobs(c, M); c.actor(0, 0); c.flush_actors()
    for k in range(8):
        t = k/8*2*math.pi + 0.55
        bolt(c, 0, 0, 0, 0, 'tho', 0.01, op=0)
        x0, y0 = c.P(T+(R-0.6)*math.cos(t), (R-0.6)*math.sin(t), 0.5); x1, y1 = c.P(T+1.2*math.cos(t), 1.2*math.sin(t), 0.5)
        c.sprite(tex('kiem_khi.png'), (x0+x1)/2, (y0+y1)/2, math.hypot(x1-x0, y1-y0), 14, rot=-math.atan2(y1-y0, x1-x0), tint='#e0b85a', rim='#563a12')
    for i, (f, sd) in enumerate(M): hit(c, f, sd, 'tho', seed=i, part=5, size=.8)
    fs.append(c)
    board('batquai', 'Bát Quái Kiếm Khí', 'tho', 'Thổ · vùng chọn bán kính 3,5 → 4,5 (vẽ 4,5) · thi triển 1,2 s, phát ở 0,54 s · 4 nhịp mỗi 0,5 s · trói 1 s',
      fs, [('1. Tụ khí · 0 → 0,54 s', 'Bát quái nhỏ 0,8 ô thay bùa, xoay trước ngực; 8 quẻ sáng lần lượt.'),
           ('2. Mở trận · 0,54 → 0,8 s', 'Bát quái mở từ tâm trong 0,25 s rồi xoay 30°/s; vành quẻ dày 0,6 ô, tâm rỗng chỉ có thái cực 0,8 ô; 8 kiếm dựng ở 8 quẻ; xích ngắn trói 1 s.'),
           ('3. Mỗi nhịp · 0,64; 1,14; 1,64; 2,14 s', 'Vành bừng sáng, 8 kiếm khí từ 8 quẻ đâm vào giữa rồi rút; quái trúng tóe đá vụn. Hết: vành thu về tâm 0,3 s.')], K)

# ---------- 9. Vô Thượng Thái Cực Kiếm ----------
def thaicuc():
    K = 40; T = 6.5; R = 5.5; fs = []; el = 'hoa'   # ví dụ: mục tiêu hệ Kim -> Hỏa khắc
    M = [(6.5, 0.0), (4.0, 2.4), (8.6, -2.6), (5.0, -3.4), (9.2, 2.2), (3.6, -1.0)]
    a = Frame(K, FW*0.12); mobs(a, M); a.actor(0, 0, pose='seal'); a.flush_actors()
    a.ring(0, 0, 1.2, 3, EL[el][0], 1, rim=EL[el][1], z=0.05)
    x, y = a.P(0.55, 0, 1.0); a.sprite(tex('thai_cuc.png'), x, y, 0.8*K*1.4, tint=EL[el][0], rim=EL[el][1]); fs.append(a)
    b = Frame(K, FW*0.12); b.on_ground(tex('thai_cuc.png'), T, 0, 2*R, rot=-0.6, tint=EL[el][0], op=.55, rim=EL[el][1])
    for k in range(6):
        t0 = k/6*2*math.pi
        pts = [(T+(R-0.3)*(1-u)*math.cos(t0+u*2.2), (R-0.3)*(1-u)*math.sin(t0+u*2.2)) for u in np.linspace(0, .85, 30)]
        b.draw(lambda d, kk, pts=pts: d.line([(b.P(f, s_)[0]*kk, b.P(f, s_)[1]*kk) for f, s_ in pts], fill=255, width=int(3*kk)), EL[el][2], .8, 'a')
    Mi = [(T+(f-T)*0.6, sd*0.6) for f, sd in M]; mobs(b, Mi); b.actor(0, 0); b.flush_actors()
    fs.append(b)
    c = Frame(K, FW*0.12); c.on_ground(tex('thai_cuc.png'), T, 0, 2*R, rot=0.2, tint=EL[el][0], op=.7, rim=EL[el][1])
    c.on_ground(tex('vong.png'), T, 0, 2*R, tint=EL[el][2], op=.45, mode='a')
    mobs(c, Mi); c.actor(0, 0); c.flush_actors()
    x, y = c.P(T, 0, 0); c.sprite(tex('kiem_khi.png'), x, y-1.5*c.kz, 3*c.kz, 1.0*K*1.2, rot=math.pi/2, tint=EL[el][2], mode='a')
    c.sprite(tex('kiem_khi.png'), x, y-1.5*c.kz, 3*c.kz, 0.5*K, rot=math.pi/2, tint=EL[el][0], rim=EL[el][1])
    for k in range(16):
        t = k/16*2*math.pi; x0, y0 = c.P(T+1*math.cos(t), math.sin(t), 0.6); x1, y1 = c.P(T+(R-0.6)*math.cos(t), (R-0.6)*math.sin(t), 0.6)
        c.sprite(tex('kiem_khi.png'), (x0+x1)/2, (y0+y1)/2, math.hypot(x1-x0, y1-y0)*0.5, 8, rot=-math.atan2(y1-y0, x1-x0), tint=EL[el][2], op=.9, mode='a')
    for f, sd in Mi[:3]: c.sprite(cell('hat.png', 8), *c.P(f, sd, 1.75), 16, tint='#ffd35a', mode='a')
    fs.append(c)
    board('thaicuc', 'Vô Thượng Thái Cực Kiếm', 'hoa', 'Trấn phái · mang hệ khắc mục tiêu (ví dụ: quái hệ Kim nên đòn hệ Hỏa) · thi triển 1,0 s, phát ở 0,45 s · bán kính 4 → 6 (vẽ 5,5) · nhịp ở 0,55 và 1,15 s',
      fs, [('1. Tụ khí · 0 → 0,45 s', 'Kiếm vẽ vòng 1,2 ô quanh người; bùa là thái cực nhỏ: nửa dương màu hệ, nửa âm màu viền tối của hệ.'),
           ('2. Nhịp âm · 0,55 s', 'Thái cực lớn in trên đất (âm tô 15%, dương 8%, viền đôi, đường S); xoay ngược nhanh, xoắn ốc kéo quái vào tâm 2 ô.'),
           ('3. Nhịp dương · 1,15 s', 'Đường S bừng sáng; cột sáng tâm rộng 1 ô cao 3 ô; sóng nổ tới vành trong 0,2 s; 16 tia bắn tung. Rung 1,0, hit-stop 60 ms; Yếu Quyết choáng: sao quay trên đầu.')], K)

# ---------- 10. Thái Ất Tam Thanh Kiếm ----------
def tamthanh():
    K = 58; fs = []; M = [(4.0, -0.2), (5.2, 1.2), (6.0, -1.4)]
    a = Frame(K); mobs(a, M); a.actor(0, 0, pose='seal'); a.flush_actors()
    for i, (sd, z) in enumerate([(-0.45, 1.9), (0, 2.25), (0.45, 1.9)]): a.sword(*a.P(-0.3, sd, z), -90, L=48, tint='#e8eef5')
    rune(a, 'kim', 2, f=0.5); fs.append(a)
    b = Frame(K); mobs(b, M); b.actor(0, 0, pose='forward'); b.flush_actors()
    for t in (-0.175, 0, 0.175):
        f0, f1 = 2.0, 3.2; bolt(b, f0, f1, 0, 0.9, 'kim', 0.28, tail=True)
        b.c = b.c; x0, y0 = b.P(f0*math.cos(t), f0*math.sin(t), 0.9); x1, y1 = b.P(f1*math.cos(t), f1*math.sin(t), 0.9)
    b2 = Frame(K); mobs(b2, M); b2.actor(0, 0, pose='forward'); b2.flush_actors()
    for t in (-0.175, 0, 0.175):
        x0, y0 = b2.P(2.6*math.cos(t), 2.6*math.sin(t), 0.9); x1, y1 = b2.P(3.9*math.cos(t), 3.9*math.sin(t), 0.9)
        b2.sprite(tex('kiem_khi.png'), (x0+x1)/2, (y0+y1)/2, math.hypot(x1-x0, y1-y0), 0.28*K*1.6, rot=-math.atan2(y1-y0, x1-x0), tint='#e8eef5', rim='#46505e')
        b2.sprite(tex('kiem_khi.png'), (x0+x1)/2-20, (y0+y1)/2, math.hypot(x1-x0, y1-y0)*1.2, 0.28*K*2.4, rot=-math.atan2(y1-y0, x1-x0), tint='#fff3c4', op=.45, mode='a')
    fs.append(b2)
    c = Frame(K); mobs(c, M); c.actor(0, 0); c.flush_actors()
    # tầng 2: ba luồng quay về theo cung ngân hà
    for j, t in enumerate((-0.175, 0, 0.175)):
        pts = [(7.0+1.0*math.sin(u*math.pi)*(1+j*.3) - u*2.0, (j-1)*0.9*(1-u) + math.sin(u*math.pi)*(1.2+j*.4)) for u in np.linspace(0, 1, 30)]
        c.draw(lambda d, k, pts=pts: d.line([(c.P(f, s_, 0.9)[0]*k, c.P(f, s_, 0.9)[1]*k) for f, s_ in pts], fill=255, width=int(4*k)), '#e8eef5', .9, rim='#46505e')
        for f, s_ in pts[::4]: c.glowdot(*c.P(f, s_, 0.9), 2.5, '#fff3c4', .9)
    label(c, 'Tầng 2', *c.P(0, 0, 2.3), (255, 211, 90)); label(c, 'Đẩu Chuyển Tinh Hà', c.P(0, 0, 2.3)[0], c.P(0, 0, 2.3)[1]+18, (230, 220, 190))
    fs.append(c)
    board('tamthanh', 'Thái Ất Tam Thanh Kiếm', 'kim', 'Kim · 3 đạn xuyên, lệch 0,35 rad · thi triển 0,8 s, phát ở 0,36 s · tầm 7 · khung 3 là tầng 2',
      fs, [('1. Tụ khí · 0 → 0,36 s', 'Ba kiếm ảo hiện sau lưng xếp hình núi (kiếm giữa cao hơn), tượng Tam Thanh; bùa Kim 2 nét.'),
           ('2. Phát chiêu · 0,36 s', 'Ba kiếm khí bạc đặc dài 1,2 ô tỏa nhẹ, đuôi vàng nhạt cộng sáng.'),
           ('3. Tầng 2: Đẩu Chuyển Tinh Hà', 'Hết tầm, ba luồng quay ngược theo cung như dải ngân hà, đuôi rắc chấm sao, trúng lần hai. Tầng 3: ba luồng hợp thành kiếm lớn 2 ô giáng xuống, quái ngã.')], K)

# ---------- 11. Thần Môn Thập Tam Kiếm ----------
def thanmon():
    K = 100; T = 3.0; fs = []
    def scene(fr, n, last=False):
        fr.actor(T, 0, 1.5, body='#5a2e2a', trim='#8a4a3a', face=-1, mob=True); fr.actor(0, 0, pose='forward'); fr.flush_actors()
        cx, cy = fr.P(T, 0, 0.85)
        for i in range(n):
            a = math.radians(i*137.5); op = 0.35 + 0.65*(i+1)/n
            fr.sprite(cell('hat.png', 11), cx+math.cos(a)*10, cy+math.sin(a)*10, 0.8*fr.kx*1.5, rot=a, tint='#7fe08a', rim='#1e5a2a', op=op)
        if n: fr.sword(cx+math.cos(math.radians((n-1)*137.5))*40, cy+math.sin(math.radians((n-1)*137.5))*30, (n-1)*137.5+180, L=50)
        for i in range(n): fr.sprite(cell('hat.png', 2), cx+random.uniform(-40, 40), cy+random.uniform(-40, 40), 12, rot=random.uniform(0, 6), tint='#7fe08a')
    a = Frame(K, FW*0.2); a.actor(T, 0, 1.5, body='#5a2e2a', trim='#8a4a3a', face=-1, mob=True); a.actor(0, 0, pose='forward'); a.flush_actors()
    x, y = a.P(0.35, 0, 1.2)
    for i in range(13): t = i/13*2*math.pi; a.glowdot(x+math.cos(t)*22, y+math.sin(t)*14, 2.5, '#d4ffb8', 1)
    a.sword(x, y, -10, L=50); fs.append(a)
    b = Frame(K, FW*0.2); scene(b, 7); fs.append(b)
    c = Frame(K, FW*0.2); scene(c, 13)
    cx, cy = c.P(T, 0, 0.85); c.sprite(cell('hat.png', 11), cx, cy, 1.2*c.kx*1.5, rot=-0.6, tint='#d4ffb8', rim='#1e5a2a')
    hx, hy = c.P(T-0.25, 0.15, 0.72); c.glowdot(hx, hy, 4, '#7fe08a', 1); c.ring(T-0.25, 0.15, 0.12, 2, '#7fe08a', 1, z=0.72)
    label(c, 'Giảm công', *c.P(T, 0, 2.1), (185, 140, 255)); fs.append(c)
    board('thanmon', 'Thần Môn Thập Tam Kiếm', 'moc', 'Mộc · một mục tiêu · thi triển 0,5 s, phát ở 0,23 s · 13 nhát mỗi 0,1 s · giảm công 4 s',
      fs, [('1. Tụ khí · 0 → 0,23 s', 'Kiếm rung; 13 điểm sáng nhỏ quây quanh lưỡi.'),
           ('2. Nhát 1 → 7 · 0,33 → 0,93 s', 'Kiếm bay tới mục tiêu; mỗi 0,1 s một vệt chém mảnh 0,8 ô, nhát sau xoay 137,5° để rải đều; mỗi nhát 3 lá nhỏ.'),
           ('3. Nhát 13 · 1,53 s', 'Vệt chéo lớn 1,2 ô; dấu huyệt Thần Môn là chấm lục sáng ở cổ tay, nhấp nháy suốt 4 s. Rung 0,5 ở nhát cuối, không hit-stop từng nhát.')], K)

# ---------- 12. Chân Vũ Thất Tiệt Kiếm ----------
def chanvu():
    K = 36; T = 7.0; R = 6.0; fs = []
    DIP = [(-4.2, -1.4), (-2.6, -0.4), (-1.0, -0.2), (0.4, 0.4), (1.3, 1.9), (3.2, 2.5), (3.9, 0.6)]   # Dao Quang..Thiên Xu, f,s tương đối tâm
    DIP = list(reversed(DIP))
    M = [(7.0, 0.5), (4.2, 2.2), (9.6, -2.4), (5.4, -3.8), (10.2, 2.6), (3.0, -0.6), (8.4, 4.0)]
    def stars_ground(fr, op=1, lit=0):
        pts = [(T+f, s_) for f, s_ in DIP]
        fr.draw(lambda d, k: d.line([(fr.P(*p)[0]*k, fr.P(*p)[1]*k) for p in pts], fill=255, width=int(2*k)), '#c9f0ff', op*.8, rim='#2a4a58')
        for i, p in enumerate(pts):
            fr.ring(p[0], p[1], 0.45, 3 if i < lit else 2, '#c9f0ff', op, rim='#2a4a58')
    a = Frame(K, FW*0.1); a.ring(T, 0, R, 1.5, '#c9f0ff', .9, rim='#2a4a58'); mobs(a, M); a.actor(0, 0, pose='up'); a.flush_actors()
    a.sword(*a.P(0.1, 0, 4.2), -90, L=40)
    for i, (f, s_) in enumerate(DIP): a.glowdot(*a.P(0.2+f*0.25, s_*0.25, 4.8+s_*0.1), 3.5, '#ffffff', 1)
    fs.append(a)
    b = Frame(K, FW*0.1); b.ring(T, 0, R, 1.5, '#c9f0ff', .7); stars_ground(b, 1, 3); mobs(b, M); b.actor(0, 0); b.flush_actors()
    for i in range(3):
        f, s_ = DIP[i]; x, y = b.P(T+f, s_); op = 1 if i == 2 else 0.4
        b.sprite(tex('kiem_khi.png'), x, y-2*b.kz, 4*b.kz, 0.3*K*1.6, rot=math.pi/2, tint='#ffffff', op=op, mode='a')
        b.sprite(tex('sao.png'), x, y-0.3*b.kz, 1.2*K*1.8, tint='#c9f0ff', op=op, mode='a')
        b.on_ground(tex('vong.png'), T+f, s_, 3.0, tint='#c9f0ff', op=op, mode='a')
    fs.append(b)
    c = Frame(K, FW*0.1); c.ring(T, 0, R, 1.5, '#c9f0ff', .5); stars_ground(c, .6, 7)
    for i in range(30): c.glowdot(*c.P(T+random.uniform(-5, 5), random.uniform(-4, 4), random.uniform(0, 3)), 1.8, '#ffffff', .7)
    mobs(c, M); c.actor(0, 0); c.flush_actors()
    f, s_ = DIP[-1]; x, y = c.P(T+f, s_)
    c.sprite(tex('kiem_khi.png'), x, y-2*c.kz, 4*c.kz, 0.6*K*1.6, rot=math.pi/2, tint='#ffffff', mode='a')
    c.sprite(tex('sao.png'), x, y-0.4*c.kz, 2.4*K*1.8, tint='#ffd35a', mode='a'); c.on_ground(tex('vong.png'), T+f, s_, 3.6, tint='#fff0c0', mode='a')
    label(c, 'Tầng 2', *c.P(T+f, s_, 3.2), (255, 211, 90)); fs.append(c)
    board('chanvu', 'Chân Vũ Thất Tiệt Kiếm', 'vo', 'Vô · vùng chọn bán kính 6 · thi triển 1,5 s, phát ở 0,68 s · 7 nhịp mỗi 0,3 s (0,78 → 2,58 s) · khung 3 là sao cuối ở tầng 2',
      fs, [('1. Tụ khí · 0 → 0,68 s', 'Kiếm bay thẳng lên 3 ô; bảy sao hiện lần lượt trên đầu thành chòm Bắc Đẩu; vòng cảnh báo mảnh 0,06 ô bán kính 6.'),
           ('2. Sao thứ 3 · 1,38 s', 'Bắc Đẩu in trên đất (dấu sao 0,9 ô nối đường mảnh, tâm vùng trống). Mỗi nhịp một sao giáng: cột sáng 0,3 ô từ cao 4 ô, sao 1,2 ô, sóng 1,5 ô.'),
           ('3. Sao cuối, tầng 2 · 2,58 s', 'Dao Quang to gấp đôi, vành vàng, choáng 1 s; hạt sao rơi lấm tấm (Yếu Quyết chậm). Rung 1,0, hit-stop 70 ms. Tầng 3: bảy sao hợp thành kiếm lớn ở tâm.')], K)

random.seed(1)
for f in [tichduong, trienmong, vonga, thaithanh, lacsuong, huyenvu, ngukiem, batquai, thaicuc, tamthanh, thanmon, chanvu]:
    f()
