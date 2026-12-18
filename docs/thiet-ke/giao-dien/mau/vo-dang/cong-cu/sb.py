# Storyboard ba khung cho hiệu ứng Võ Đang, vẽ đúng tỉ lệ trên lưới isometric 2:1.
# Trục: f là hướng ra chiêu (sang phải màn hình), s là trục ngang mặt đất (xuống màn hình), z là độ cao (ô).
import math, random, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
TEX = sys.argv[1]; OUT = sys.argv[2]
FW, FH = 560, 430           # cỡ một khung
FONT = '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'
FONTB = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
def font(sz, b=False): return ImageFont.truetype(FONTB if b else FONT, sz)
EL = {'kim': ('#e8eef5', '#46505e', '#fff3c4'), 'moc': ('#7fe08a', '#1e5a2a', '#d4ffb8'), 'thuy': ('#6cc4ff', '#173f6e', '#dff4ff'),
      'hoa': ('#ff8a4a', '#6e1f0c', '#ffd480'), 'tho': ('#e0b85a', '#563a12', '#fff0c0'), 'vo': ('#a9dbe8', '#2a4a58', '#ffffff')}
def rgb(h): h = h.lstrip('#'); return np.array([int(h[i:i+2], 16) for i in (0, 2, 4)], float)/255
_tc = {}
def tex(name):
    if name not in _tc: _tc[name] = Image.open(f'{TEX}/{name}').convert('RGBA')
    return _tc[name]
def cell(name, i, n=4):
    t = tex(name); c = t.width//n
    return t.crop(((i % n)*c, (i//n)*c, (i % n)*c+c, (i//n)*c+c))

class Frame:
    def __init__(s, kx, ox=None, oy=None):
        s.kx = kx; s.ky = kx/2; s.kz = kx*math.sqrt(2)*0.6875   # một ô đứng = 0,6875 bề ngang ô
        s.ox = ox if ox is not None else FW*0.22; s.oy = oy if oy is not None else FH*0.62
        s.c = np.zeros((FH, FW, 3)); s.ground(); s.over = []   # nhân vật vẽ sau lớp đất
    def P(s, f, sd, z=0): return (s.ox + s.kx*f, s.oy + s.ky*sd - s.kz*z)
    def ground(s):
        rnd = np.random.default_rng(5)
        n = rnd.normal(0, 1, (FH//6+1, FW//6+1)); n = np.kron(n, np.ones((6, 6)))[:FH, :FW]
        s.c = rgb('#6d9748') + n[..., None]*0.018
        im = Image.fromarray((np.clip(s.c, 0, 1)*255).astype('uint8')); d = ImageDraw.Draw(im)
        r2 = math.sqrt(2)
        for k in range(-40, 41):
            d.line([s.P(k*r2+60, -60), s.P(k*r2-60, 60)], fill=(92, 130, 62), width=1)   # x = hằng
            d.line([s.P(-60, k*r2-60), s.P(60, k*r2+60)], fill=(92, 130, 62), width=1)   # y = hằng
        s.c = np.asarray(im).astype(float)/255
    # ---- trộn ----
    def blend(s, rgba, mode='n', op=1.0):
        a = rgba[..., 3:4]*op; col = rgba[..., :3]
        if mode == 'n': s.c = s.c*(1-a) + col*a
        else: s.c = np.clip(s.c + col*a, 0, 1)
    def layer(s, img, tint, op=1.0, mode='n', rim=None, rimw=2):
        """img: ảnh RGBA cỡ khung, trắng xám; tô theo tint"""
        arr = np.asarray(img).astype(float)/255
        g = arr[..., :3].mean(axis=2, keepdims=True); a = arr[..., 3:4]
        if rim:
            al = Image.fromarray((a[..., 0]*255).astype('uint8')).filter(ImageFilter.MaxFilter(rimw*2+1)).filter(ImageFilter.GaussianBlur(1))
            ra = np.asarray(al).astype(float)[..., None]/255
            s.blend(np.concatenate([np.broadcast_to(rgb(rim), ra.shape[:2]+(3,)), ra], 2), 'n', op*0.85)
        col = np.clip(g*rgb(tint)*1.05 + (g > .9)*0.15, 0, 1)
        s.blend(np.concatenate([col, a], 2), mode, op)
    # ---- đặt texture ----
    def on_ground(s, t, f, sd, size, rot=0, tint='#ffffff', op=1, mode='n', rim=None, sx=1, sy=1):
        """texture phẳng nằm trên đất, tâm (f, sd), cạnh 'size' ô"""
        tw, th = t.size; cr, sn = math.cos(rot), math.sin(rot)
        # (X, Y) -> (u, v): f = (X-ox)/kx - cf ; s = (Y-oy)/ky - cs ; lu = f cos + s sin ; lv = -f sin + s cos
        A = cr/s.kx; B = sn/s.ky; Cc = -(s.ox/s.kx + f)*cr - (s.oy/s.ky + sd)*sn
        D = -sn/s.kx; E = cr/s.ky; F = (s.ox/s.kx + f)*sn - (s.oy/s.ky + sd)*cr
        ku, kv = tw/(size*sx), th/(size*sy)
        img = t.transform((FW, FH), Image.AFFINE, (A*ku, B*ku, Cc*ku + tw/2, D*kv, E*kv, F*kv + th/2), Image.BILINEAR)
        s.layer(img, tint, op, mode, rim)
    def sprite(s, t, x, y, w, h=None, rot=0, tint='#ffffff', op=1, mode='n', rim=None, anchor=(0.5, 0.5)):
        """texture đứng trên màn hình, (x, y) điểm ảnh, w rộng điểm ảnh"""
        h = h or w*t.height/t.width
        im = t.resize((max(1, int(w)), max(1, int(h))), Image.LANCZOS)
        if rot: im = im.rotate(math.degrees(rot), expand=True, resample=Image.BICUBIC)
        full = Image.new('RGBA', (FW, FH), (0, 0, 0, 0))
        full.paste(im, (int(x - im.width*anchor[0]), int(y - im.height*anchor[1])), im)
        s.layer(full, tint, op, mode, rim)
    def draw(s, fn, tint, op=1, mode='n', rim=None, blur=0):
        """vẽ hình tự do (fn nhận ImageDraw trên ảnh L) rồi tô"""
        a = Image.new('L', (FW*2, FH*2), 0); fn(ImageDraw.Draw(a), 2)
        a = a.resize((FW, FH), Image.LANCZOS)
        if blur: a = a.filter(ImageFilter.GaussianBlur(blur))
        img = Image.merge('RGBA', (a.point(lambda v: 255),)*3 + (a,))
        s.layer(img, tint, op, mode, rim)
    def ring(s, f, sd, r, w, tint, op=1, mode='n', rim=None, a0=0, a1=360, z=0):
        def fn(d, k):
            pts = [s.P(f + r*math.cos(math.radians(t)), sd + r*math.sin(math.radians(t)), z) for t in np.linspace(a0, a1, 120)]
            d.line([(x*k, y*k) for x, y in pts], fill=255, width=max(1, int(w*k)), joint='curve')
        s.draw(fn, tint, op, mode, rim)
    def glowdot(s, x, y, r, tint, op=1):
        s.sprite(cell('hat.png', 0), x, y, r*2.6, tint=tint, op=op, mode='a')
        s.sprite(tex('sao.png'), x, y, r*4, tint=tint, op=op*0.5, mode='a')
    # ---- nhân vật (dáng khối đơn giản, cao 1,7 ô) ----
    def actor(s, f, sd, h=1.7, body='#24324a', trim='#7fb4e6', face=1, mob=False, pose=None, alpha=1.0):
        s.over.append((f, sd, h, body, trim, face, mob, pose, alpha))
    def flush_actors(s):
        im = Image.fromarray((np.clip(s.c, 0, 1)*255).astype('uint8')).convert('RGBA')
        for f, sd, h, body, trim, face, mob, pose, alpha in sorted(s.over, key=lambda o: o[1]):
            lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
            x, y = s.P(f, sd); H = h*s.kz; w = H*0.32
            d.ellipse([x-w*0.9, y-w*0.28, x+w*0.9, y+w*0.28], fill=(20, 35, 15, 110))
            bc = tuple(int(v*255) for v in rgb(body)); tc = tuple(int(v*255) for v in rgb(trim))
            # chân, thân (áo dài), đầu
            d.polygon([(x-w*0.55, y), (x+w*0.55, y), (x+w*0.42, y-H*0.62), (x-w*0.42, y-H*0.62)], fill=bc)
            d.polygon([(x-w*0.5, y-H*0.58), (x+w*0.5, y-H*0.58), (x+w*0.36, y-H*0.84), (x-w*0.36, y-H*0.84)], fill=bc)
            d.line([(x, y-H*0.84), (x, y-H*0.05)], fill=tc, width=max(1, int(w*0.12)))
            d.line([(x-w*0.45, y-H*0.58), (x+w*0.45, y-H*0.58)], fill=tc, width=max(1, int(w*0.1)))
            hr = H*0.085
            d.ellipse([x-hr, y-H*0.84-2*hr, x+hr, y-H*0.84], fill=(236, 205, 170) if not mob else (120, 60, 50))
            if not mob: d.ellipse([x-hr*1.05, y-H*0.84-2.15*hr, x+hr*1.05, y-H*0.84-1.1*hr], fill=(30, 26, 30))
            # tay phải theo dáng
            ax, ay = x + face*w*0.4, y-H*0.78
            hand = {'forward': (ax+face*w*1.1, ay+H*0.02), 'up': (ax+face*w*0.3, ay-H*0.3), 'down': (ax+face*w*0.7, ay+H*0.35),
                    'seal': (x+face*w*0.15, y-H*0.62), None: (ax+face*w*0.15, ay+H*0.32)}[pose]
            d.line([(ax, ay), hand], fill=bc, width=max(2, int(w*0.28)))
            if mob:
                d.polygon([(x-w*0.2, y-H*1.0), (x-w*0.05, y-H*1.12), (x, y-H*0.98)], fill=(90, 40, 35))
            if alpha < 1: lay.putalpha(lay.split()[3].point(lambda v: int(v*alpha)))
            im = Image.alpha_composite(im, lay)
        s.c = np.asarray(im.convert('RGB')).astype(float)/255; s.over = []
    def sword(s, x, y, ang, L=None, tint='#dfe7ef', op=1):
        """binh khí bay: kiếm nhỏ, ang theo màn hình (độ), L điểm ảnh"""
        L = L or s.kz*0.75
        def fn(d, k):
            ca, sa = math.cos(math.radians(ang)), math.sin(math.radians(ang))
            p = lambda u, v: ((x + u*ca - v*sa)*k, (y + u*sa + v*ca)*k)
            d.polygon([p(-L*0.35, -2.2), p(L*0.55, -2.2), p(L*0.65, 0), p(L*0.55, 2.2), p(-L*0.35, 2.2)], fill=255)
            d.line([p(-L*0.35, -6), p(-L*0.35, 6)], fill=255, width=int(3*k))
            d.line([p(-L*0.35, 0), p(-L*0.5, 0)], fill=180, width=int(3*k))
        s.draw(fn, tint, op, 'n', rim='#1c2630', )
    def img(s): return Image.fromarray((np.clip(s.c, 0, 1)*255).astype('uint8'))

def board(sid, title, elem, sub, frames, caps, scale_kx):
    """ghép 3 khung, tiêu đề, chú thích, thước 1 ô"""
    pad = 14; top = 64; capH = 74
    W = FW*3 + pad*4; H = top + FH + capH + pad
    out = Image.new('RGB', (W, H), (11, 21, 25)); d = ImageDraw.Draw(out)
    col = tuple(int(v*255) for v in rgb(EL[elem][0] if elem in EL else '#f2f6ff'))
    d.rectangle([pad, 20, pad+18, 38], fill=col, outline=(0, 0, 0))
    d.text((pad+28, 14), title, font=font(24, True), fill=(242, 246, 247))
    d.text((pad+28, 44), sub, font=font(14), fill=(147, 163, 171))
    for i, (fr, cap) in enumerate(zip(frames, caps)):
        x = pad + i*(FW+pad); out.paste(fr.img(), (x, top))
        dd = ImageDraw.Draw(out)
        # thước 1 ô
        k = fr.kx*math.sqrt(2)   # 1 ô dọc theo f ở hướng này là kx... (f tính bằng ô)
        k = fr.kx
        dd.line([(x+12, top+FH-16), (x+12+k, top+FH-16)], fill=(255, 255, 255), width=3)
        dd.text((x+16+k, top+FH-26), '1 ô', font=font(13), fill=(255, 255, 255))
        dd.text((x, top+FH+8), cap[0], font=font(16, True), fill=(156, 200, 240))
        yy = top+FH+30
        for line in wrap(cap[1], 66):
            dd.text((x, yy), line, font=font(13), fill=(195, 206, 211)); yy += 17
    out.save(f'{OUT}/{sid}.png', optimize=True); print(sid)

def wrap(t, n):
    w = t.split(); lines = []; cur = ''
    for x in w:
        if len(cur)+len(x)+1 > n: lines.append(cur); cur = x
        else: cur = (cur+' '+x).strip()
    if cur: lines.append(cur)
    return lines[:3]
