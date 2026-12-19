# Sinh tranh nền 2D kiểu vẽ tay dạng SVG lặp liền mép, rồi rasterize ra PNG cho Unity.
#
#   python3 -I scripts/nen-svg.py            # sinh SVG và PNG (cần /usr/bin/google-chrome)
#   python3 -I scripts/nen-svg.py --svg      # chỉ sinh SVG
#   python3 -I scripts/nen-svg.py cat bun    # chỉ sinh các tranh nêu tên (thêm --svg được)
#
# SVG: Assets/Game/Art/Ground/Svg~/<tên>.svg (thư mục có dấu ~ nên Unity bỏ qua, không vào build).
# PNG: Assets/Game/Art/Ground/Resources/Ground/ve_<tên>.png, cạnh SIZE px; GroundTable tra theo tên "ve_<tên>".
# Liền mép: nhiễu feTurbulence có stitchTiles, nét vẽ (cỏ, sỏi, đá) vẽ một lần trong <defs> rồi đặt 9 bản lệch ±SIZE.
# Tất định: mỗi tranh một hạt giống theo tên, sửa bảng màu hay mật độ rồi chạy lại là ra cùng kết quả.
# Rasterize bằng Chrome headless qua DevTools (ống nối --remote-debugging-pipe), không cần thư viện ngoài.
import base64, json, math, os, random, subprocess, sys, tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SVG_DIR = os.path.join(ROOT, 'Assets/Game/Art/Ground/Svg~')
PNG_DIR = os.path.join(ROOT, 'Assets/Game/Art/Ground/Resources/Ground')
CHROME = '/usr/bin/google-chrome'
S = 1024


def f(v):
    return ('%.2f' % v).rstrip('0').rstrip('.')


def rgb(h):
    h = h.lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def shade(h, k):
    """Sáng lên (k > 0) hoặc tối đi (k < 0) theo tỉ lệ"""
    r, g, b = rgb(h)
    if k >= 0:
        r, g, b = (c + (255 - c) * k for c in (r, g, b))
    else:
        r, g, b = (c * (1 + k) for c in (r, g, b))
    return '#%02x%02x%02x' % tuple(int(max(0, min(255, round(c)))) for c in (r, g, b))


class Tile:
    """Một ô tranh: nền màu, các lớp nhiễu loang, các nét vẽ lặp liền mép"""

    def __init__(self, name, base):
        self.name, self.base = name, base
        self.rng = random.Random('lackiem-nen-' + name)
        self.defs, self.layers, self.els = [], [], []
        self.grads = {}

    def rnd(self, a, b):
        return self.rng.uniform(a, b)

    def pick(self, items):
        """items: [(giá trị, trọng số)]"""
        t = self.rng.uniform(0, sum(w for _, w in items))
        for v, w in items:
            t -= w
            if t <= 0:
                return v
        return items[-1][0]

    def xy(self):
        return self.rnd(0, S), self.rnd(0, S)

    def blotch(self, col, freq, octaves=3, k=2.6, off=-1.1, opacity=1.0):
        """Mảng loang màu col theo nhiễu khâu mép: alpha = k × nhiễu + off (kẹp 0..1)"""
        i = len(self.defs)
        r, g, b = (c / 255 for c in rgb(col))
        self.defs.append(
            f'<filter id="n{i}" x="0" y="0" width="{S}" height="{S}" filterUnits="userSpaceOnUse" color-interpolation-filters="sRGB">'
            f'<feTurbulence type="fractalNoise" baseFrequency="{freq}" numOctaves="{octaves}" seed="{self.rng.randint(1, 9999)}" stitchTiles="stitch"/>'
            f'<feColorMatrix type="matrix" values="0 0 0 0 {f(r)} 0 0 0 0 {f(g)} 0 0 0 0 {f(b)} {k} 0 0 0 {off}"/></filter>')
        self.layers.append(f'<rect width="{S}" height="{S}" filter="url(#n{i})" opacity="{f(opacity)}"/>')

    def grain(self, opacity=0.07):
        """Hạt mịn sáng tối để mặt tranh không phẳng lì"""
        self.blotch('#000000', 0.55, 1, 1.6, -0.75, opacity)
        self.blotch('#ffffff', 0.6, 1, 1.6, -0.8, opacity * 0.8)

    def grad(self, col):
        """Gradient chéo sáng trên trái, tối dưới phải cho đá, sỏi"""
        if col not in self.grads:
            gid = 'g%d' % len(self.grads)
            self.grads[col] = gid
            self.defs.append(f'<linearGradient id="{gid}" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="{shade(col, 0.16)}"/>'
                             f'<stop offset="0.55" stop-color="{col}"/><stop offset="1" stop-color="{shade(col, -0.2)}"/></linearGradient>')
        return self.grads[col]

    def add(self, s):
        self.els.append(s)

    def svg(self):
        uses = ''.join(f'<use href="#e" x="{dx}" y="{dy}"/>' for dx in (-S, 0, S) for dy in (-S, 0, S))
        return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{S}" height="{S}" viewBox="0 0 {S} {S}">'
                f'<defs>{"".join(self.defs)}<g id="e">{"".join(self.els)}</g></defs>'
                f'<rect width="{S}" height="{S}" fill="{self.base}"/>{"".join(self.layers)}{uses}</svg>')


''' ---------- Nét vẽ ---------- '''


def blades(t, n, cols, lmin, lmax, wmin, wmax, op=0.92):
    """Lá cỏ rời: nét cong ngắn, hướng ngẫu nhiên (nhìn từ trên xuống nên không có chiều lên)"""
    for _ in range(n):
        x, y = t.xy(); a = t.rnd(0, math.tau); L = t.rnd(lmin, lmax); bend = t.rnd(-0.35, 0.35) * L
        ex, ey = x + math.cos(a) * L, y + math.sin(a) * L
        cx, cy = (x + ex) / 2 - math.sin(a) * bend, (y + ey) / 2 + math.cos(a) * bend
        t.add(f'<path d="M{f(x)} {f(y)}Q{f(cx)} {f(cy)} {f(ex)} {f(ey)}" stroke="{t.pick(cols)}" stroke-width="{f(t.rnd(wmin, wmax))}" '
              f'stroke-linecap="round" fill="none" opacity="{f(op)}"/>')


def tufts(t, n, cols, lmin, lmax, w):
    """Khóm cỏ: 4 đến 7 lá tỏa từ một gốc, gốc tối hơn"""
    for _ in range(n):
        x, y = t.xy(); a0 = t.rnd(0, math.tau); k = t.rng.randint(4, 7)
        t.add(f'<circle cx="{f(x)}" cy="{f(y)}" r="{f(lmin * 0.45)}" fill="{shade(cols[0][0], -0.25)}" opacity="0.45"/>')
        for i in range(k):
            a = a0 + (i - k / 2) * t.rnd(0.35, 0.6); L = t.rnd(lmin, lmax); bend = t.rnd(-0.3, 0.3) * L
            ex, ey = x + math.cos(a) * L, y + math.sin(a) * L
            cx, cy = (x + ex) / 2 - math.sin(a) * bend, (y + ey) / 2 + math.cos(a) * bend
            t.add(f'<path d="M{f(x)} {f(y)}Q{f(cx)} {f(cy)} {f(ex)} {f(ey)}" stroke="{t.pick(cols)}" stroke-width="{f(w)}" stroke-linecap="round" fill="none"/>')


def flowers(t, n, petal, center, r):
    for _ in range(n):
        x, y = t.xy(); a0 = t.rnd(0, math.tau)
        for i in range(5):
            a = a0 + i * math.tau / 5
            t.add(f'<circle cx="{f(x + math.cos(a) * r)}" cy="{f(y + math.sin(a) * r)}" r="{f(r * 0.75)}" fill="{petal}"/>')
        t.add(f'<circle cx="{f(x)}" cy="{f(y)}" r="{f(r * 0.6)}" fill="{center}"/>')


def pebbles(t, n, cols, rmin, rmax, hl=0.32, sh=0.38):
    """Sỏi, viên đất: bóng lệch dưới phải, thân gradient, đốm sáng trên trái"""
    for _ in range(n):
        x, y = t.xy(); rx = t.rnd(rmin, rmax); ry = rx * t.rnd(0.55, 0.9); a = t.rnd(0, 180); c = t.pick(cols)
        tr = f'transform="translate({f(x)} {f(y)}) rotate({f(a)})"'
        t.add(f'<g {tr}><ellipse cx="{f(rx * 0.12)}" cy="{f(ry * 0.28)}" rx="{f(rx)}" ry="{f(ry)}" fill="#000" opacity="{f(sh)}"/>'
              f'<ellipse rx="{f(rx)}" ry="{f(ry)}" fill="url(#{t.grad(c)})"/>'
              f'<ellipse cx="{f(-rx * 0.28)}" cy="{f(-ry * 0.3)}" rx="{f(rx * 0.42)}" ry="{f(ry * 0.32)}" fill="#fff" opacity="{f(hl)}"/></g>')


def speckles(t, n, cols, rmin, rmax, op=0.5):
    for _ in range(n):
        x, y = t.xy()
        t.add(f'<circle cx="{f(x)}" cy="{f(y)}" r="{f(t.rnd(rmin, rmax))}" fill="{t.pick(cols)}" opacity="{f(op)}"/>')


def cracks(t, n, col, wmin, wmax, segs, seg_len, edge=None):
    """Vết nứt: đường gấp khúc đi ngẫu nhiên, có khi rẽ nhánh; edge là viền sáng lệch một chút"""
    for _ in range(n):
        x, y = t.xy(); a = t.rnd(0, math.tau); pts = [(x, y)]
        for _ in range(t.rng.randint(*segs)):
            a += t.rnd(-0.7, 0.7); L = t.rnd(*seg_len); x += math.cos(a) * L; y += math.sin(a) * L; pts.append((x, y))
        d = 'M' + 'L'.join(f'{f(px)} {f(py)}' for px, py in pts); w = t.rnd(wmin, wmax)
        if edge:
            t.add(f'<path d="{d}" transform="translate(1.2 1.6)" stroke="{edge}" stroke-width="{f(w)}" fill="none" stroke-linejoin="round" stroke-linecap="round" opacity="0.5"/>')
        t.add(f'<path d="{d}" stroke="{col}" stroke-width="{f(w)}" fill="none" stroke-linejoin="round" stroke-linecap="round"/>')


def leaves(t, n, cols, lmin, lmax):
    """Lá rụng: hình hạt thóc có gân giữa"""
    for _ in range(n):
        x, y = t.xy(); L = t.rnd(lmin, lmax); W = L * t.rnd(0.35, 0.5); a = t.rnd(0, 360); c = t.pick(cols)
        t.add(f'<g transform="translate({f(x)} {f(y)}) rotate({f(a)})"><path d="M{f(-L)} 0Q0 {f(-W * 1.6)} {f(L)} 0Q0 {f(W * 1.6)} {f(-L)} 0Z" '
              f'fill="{c}" stroke="{shade(c, -0.3)}" stroke-width="1"/><path d="M{f(-L * 0.8)} 0L{f(L * 0.8)} 0" stroke="{shade(c, -0.35)}" stroke-width="1"/></g>')


def cobbles(t, cell, cols):
    """Đá cuội lát: lưới lệch ngẫu nhiên, mỗi viên một khối bo tròn; cell chia hết S nên lặp liền mép"""
    for gy in range(S // cell):
        for gx in range(S // cell):
            x = (gx + 0.5) * cell + t.rnd(-0.12, 0.12) * cell; y = (gy + 0.5) * cell + t.rnd(-0.12, 0.12) * cell
            w = cell * t.rnd(0.74, 0.9); h = cell * t.rnd(0.7, 0.88); a = t.rnd(-12, 12); c = t.pick(cols); r = min(w, h) * 0.38
            t.add(f'<g transform="translate({f(x)} {f(y)}) rotate({f(a)})"><rect x="{f(-w / 2 + 2)}" y="{f(-h / 2 + 3.5)}" width="{f(w)}" height="{f(h)}" rx="{f(r)}" fill="#000" opacity="0.4"/>'
                  f'<rect x="{f(-w / 2)}" y="{f(-h / 2)}" width="{f(w)}" height="{f(h)}" rx="{f(r)}" fill="url(#{t.grad(c)})"/>'
                  f'<rect x="{f(-w / 2 + 3)}" y="{f(-h / 2 + 2)}" width="{f(w * 0.55)}" height="{f(h * 0.3)}" rx="{f(r * 0.6)}" fill="#fff" opacity="0.13"/></g>')


def slabs(t, rowh, wmin, wmax, gap, cols, crack_col):
    """Đá tấm lát kiểu xây gạch: mỗi hàng chia đủ S, lệch đầu hàng ngẫu nhiên"""
    for row in range(S // rowh):
        y = row * rowh; ws = []
        while S - sum(ws) > wmax:
            ws.append(t.rnd(wmin, wmax))
        rest = S - sum(ws)
        if rest < wmin:
            ws[-1] += rest
        else:
            ws.append(rest)
        x = t.rnd(0, S)
        for w in ws:
            c = t.pick(cols)
            t.add(f'<rect x="{f(x + gap / 2 + 1.5)}" y="{f(y + gap / 2 + 2.5)}" width="{f(w - gap)}" height="{f(rowh - gap)}" rx="7" fill="#000" opacity="0.35"/>'
                  f'<rect x="{f(x + gap / 2)}" y="{f(y + gap / 2)}" width="{f(w - gap)}" height="{f(rowh - gap)}" rx="7" fill="url(#{t.grad(c)})"/>'
                  f'<path d="M{f(x + gap / 2 + 6)} {f(y + gap / 2 + 2)}H{f(x + w - gap / 2 - 6)}" stroke="#fff" stroke-width="2" opacity="0.18"/>')
            if t.rng.random() < 0.28:
                cx, cy = x + t.rnd(0.2, 0.8) * w, y + t.rnd(0.25, 0.75) * rowh; a = t.rnd(0, math.tau); pts = [(cx, cy)]
                for _ in range(t.rng.randint(2, 4)):
                    a += t.rnd(-0.6, 0.6); cx += math.cos(a) * t.rnd(10, 24); cy += math.sin(a) * t.rnd(6, 14); pts.append((cx, cy))
                t.add(f'<path d="M{"L".join(f"{f(px)} {f(py)}" for px, py in pts)}" stroke="{crack_col}" stroke-width="1.6" fill="none" opacity="0.7"/>')
            x += w


''' ---------- Bảng tranh ---------- '''


def leaves_up(t, n, tones, lmin, lmax, wmin, wmax, spread=0.3, lean=0.0):
    """
    Thảm lá cỏ nhìn nghiêng kiểu tranh isometric: mỗi lá là một hình đặc nhọn đầu, có viền tối mảnh nên nét căng khi thu nhỏ.
    Tranh dán lên mặt đất theo tọa độ sim (u = x, v = y), nên hướng "lên trên màn hình" là hướng (−1, +1) của SVG; lá chĩa quanh
    hướng đó, và vẽ dài, mảnh vì phép chiếu 2:1 nén chiều đứng còn một nửa (góc xòe trên màn hình cũng rộng gấp đôi góc vẽ). Vẽ theo thứ tự từ xa tới gần (x − y tăng dần) để lá
    gần đè lên gốc lá xa. lean khác 0 thì mọi lá cùng uốn về một phía (cỏ rạp theo gió).
    """
    up = math.atan2(1, -1)
    items = []
    for _ in range(n):
        x, y = t.xy(); a = up + t.rnd(-spread, spread); L = t.rnd(lmin, lmax); w = t.rnd(wmin, wmax); bend = (t.rnd(-0.28, 0.28) + lean) * L
        items.append((x - y, x, y, a, L, w, bend, t.pick(tones)))
    items.sort(key=lambda it: it[0])
    for _, x, y, a, L, w, bend, c in items:
        ca, sa = math.cos(a), math.sin(a)
        ex, ey = x + ca * L, y + sa * L
        mx, my = x + ca * L * 0.5 - sa * bend, y + sa * L * 0.5 + ca * bend
        px, py = -sa * w / 2, ca * w / 2
        t.add(f'<path d="M{f(x - px)} {f(y - py)}Q{f(mx - px * 0.8)} {f(my - py * 0.8)} {f(ex)} {f(ey)}Q{f(mx + px * 0.8)} {f(my + py * 0.8)} {f(x + px)} {f(y + py)}Z" '
              f'fill="{c}" stroke="{shade(c, -0.24)}" stroke-width="0.9" stroke-linejoin="round"/>')


def co_a():
    # Thảm cỏ lá dày, xanh sẫm ngả ô liu, lấy màu từ mẫu cỏ chủ dự án gửi 18/12/2026 (#4b602a tới #667a42). Bản trước là nét cỏ
    # mảnh rải thưa trên nền loang: thu nhỏ trên điện thoại thành một mảng nhòe. Bản này lá to, đặc, có viền, phủ kín nền; lặp mỗi
    # 4 ô (GroundTable) nên một ô sim khoảng 256 điểm ảnh tranh.
    t = Tile('co_a', '#465c28')
    t.blotch('#33461c', 0.012, 2, 2.6, -1.3, 0.5); t.blotch('#6a8440', 0.009, 2, 2.4, -1.2, 0.45)
    tones = [('#3b4f22', 2), ('#4b602a', 4), ('#536e2e', 5), ('#5f7b36', 5), ('#6d8a42', 3.5), ('#80994f', 2), ('#98ad66', 0.8)]
    leaves_up(t, 9000, tones, 46, 80, 5, 8)
    # vài mảng đất nhỏ và hoa dại lấm tấm cho đỡ đều
    speckles(t, 160, [('#6b6238', 2), ('#7a6a3c', 1)], 2.5, 5, 0.55)
    flowers(t, 16, '#e9e6d2', '#d8b24a', 3.2)
    return t


def co_b():
    t = Tile('co_b', '#8b8a3c')
    t.blotch('#b3a85a', 0.0035, 3, 2.4, -1.0, 0.55); t.blotch('#5f6427', 0.005, 3, 2.6, -1.1, 0.5); t.blotch('#a07a4a', 0.009, 2, 3.0, -1.7, 0.3)
    g = [('#5d6226', 3), ('#8d8a3e', 4), ('#b6ab5c', 3), ('#cfc178', 1)]
    blades(t, 2400, g, 9, 20, 2.2, 3.2); tufts(t, 200, g, 12, 22, 2.6); speckles(t, 300, [('#6a5a3a', 1)], 1, 2, 0.4)
    t.grain(); return t


def duong():
    t = Tile('duong', '#a7865c')
    t.blotch('#c4a67a', 0.004, 3, 2.4, -1.0, 0.6); t.blotch('#7f6244', 0.006, 3, 2.6, -1.2, 0.5)
    speckles(t, 900, [('#6a523c', 1), ('#c9b08c', 1)], 0.8, 1.8, 0.5)
    pebbles(t, 160, [('#8f7558', 3), ('#b39a7c', 2), ('#6f5a44', 1)], 3, 8)
    blades(t, 90, [('#5f8f2b', 1), ('#86b445', 1)], 6, 12, 1.8, 2.4, 0.8)
    t.grain(); return t


def datkho():
    t = Tile('datkho', '#c2a271')
    t.blotch('#d8bd8c', 0.004, 3, 2.4, -1.0, 0.6); t.blotch('#9a7b52', 0.006, 3, 2.6, -1.2, 0.45)
    cracks(t, 70, '#7d5f3e', 1.6, 2.8, (5, 10), (14, 30), '#e2caa0')
    speckles(t, 600, [('#8a6c48', 1), ('#e0c89c', 1)], 0.8, 1.6, 0.5); pebbles(t, 50, [('#a88a62', 2), ('#8a6e4c', 1)], 3, 6)
    t.grain(); return t


def dat():
    t = Tile('dat', '#6c4f35')
    t.blotch('#8a6a48', 0.004, 3, 2.4, -1.0, 0.6); t.blotch('#4c3624', 0.006, 3, 2.6, -1.1, 0.55)
    pebbles(t, 220, [('#5a412b', 2), ('#7d5e40', 2), ('#93745a', 1)], 4, 10, 0.22, 0.45)
    speckles(t, 800, [('#3e2c1c', 1), ('#9a7a58', 1)], 0.8, 1.8, 0.5)
    t.grain(); return t


def soi():
    t = Tile('soi', '#7d766a')
    t.blotch('#5d574e', 0.006, 3, 2.6, -1.1, 0.5)
    pebbles(t, 1500, [('#9a9384', 3), ('#b5ad9c', 2), ('#857d70', 2), ('#a08a72', 1), ('#6f6a62', 1)], 4, 10)
    speckles(t, 500, [('#4f4a42', 1)], 0.8, 1.6, 0.5)
    t.grain(); return t


def reu():
    t = Tile('reu', '#4f5b2b')
    t.blotch('#718236', 0.004, 3, 2.4, -1.0, 0.6); t.blotch('#36401d', 0.006, 3, 2.6, -1.1, 0.5)
    blades(t, 1200, [('#3f4a20', 2), ('#6b7b34', 2), ('#8a9a44', 1)], 6, 12, 1.6, 2.4)
    leaves(t, 420, [('#9a7a34', 3), ('#b8863a', 2), ('#7a5a2a', 2), ('#b0603a', 1), ('#c9a050', 1)], 7, 13)
    t.grain(); return t


def dacuoi():
    t = Tile('dacuoi', '#4f4b44')
    t.blotch('#3c3934', 0.01, 2, 2.6, -1.1, 0.5)
    cobbles(t, 128, [('#8d887d', 3), ('#a39d8f', 3), ('#7c776e', 2), ('#b1a998', 1), ('#968c7c', 2)])
    t.blotch('#2e2b26', 0.005, 3, 2.2, -1.2, 0.25)
    t.grain(); return t


def dalat():
    t = Tile('dalat', '#5a554d')
    slabs(t, 128, 150, 260, 7, [('#b0a998', 3), ('#a39c8b', 3), ('#bdb5a2', 2), ('#998f7e', 2)], '#6e675b')
    t.blotch('#5a5040', 0.004, 3, 2.2, -1.2, 0.25)
    t.grain(); return t


def tuyet():
    t = Tile('tuyet', '#e9eff7')
    t.blotch('#c3d2e6', 0.004, 3, 2.4, -1.0, 0.7); t.blotch('#ffffff', 0.006, 3, 2.4, -1.0, 0.6)
    pebbles(t, 80, [('#c8d6e8', 1)], 6, 16, 0.5, 0.12)
    speckles(t, 500, [('#ffffff', 2), ('#d8f0ff', 1)], 0.8, 1.8, 0.9)
    t.grain(0.04); return t


''' ---------- Tranh của các bộ hình map ngoài đợt thế giới mở rộng (MapDef.Skin, 19/12/2026) ---------- '''


def ripples(t, n, col, hi, lmin, lmax, amp, w, ang=0.0, op=0.55):
    # Gợn cát, vệt gió: nét lượn sóng ngắn cùng chạy theo một hướng (ang, radian), nét tối kèm nét sáng lệch một chút
    for _ in range(n):
        x, y = t.xy(); L = t.rnd(lmin, lmax); a = ang + t.rnd(-0.12, 0.12); k = t.rng.randint(2, 4); ph = t.rnd(0, math.tau); A = amp * t.rnd(0.6, 1.2)
        ca, sa = math.cos(a), math.sin(a); pts = []
        for i in range(k * 6 + 1):
            u = i / (k * 6); d = (u - 0.5) * L; o = math.sin(u * k * math.pi + ph) * A * math.sin(u * math.pi)
            pts.append((x + ca * d - sa * o, y + sa * d + ca * o))
        d = 'M' + 'L'.join(f'{f(px)} {f(py)}' for px, py in pts); ww = w * t.rnd(0.7, 1.3)
        if hi:
            t.add(f'<path d="{d}" transform="translate({f(-sa * ww * 1.1)} {f(ca * ww * 1.1)})" stroke="{hi}" stroke-width="{f(ww)}" fill="none" stroke-linecap="round" stroke-linejoin="round" opacity="{f(op)}"/>')
        t.add(f'<path d="{d}" stroke="{col}" stroke-width="{f(ww)}" fill="none" stroke-linecap="round" stroke-linejoin="round" opacity="{f(op)}"/>')


def shells(t, n, cols, r):
    # Vỏ sò hình quạt: năm múi xòe từ một gốc, viền sẫm mảnh, bóng lệch dưới phải
    for _ in range(n):
        x, y = t.xy(); a0 = t.rnd(0, 360); c = t.pick(cols); R = r * t.rnd(0.75, 1.3); pts = []
        for i in range(7):
            a = math.radians(-60 + i * 20); rr = R * (1.0 if i % 2 == 0 else 0.9)
            pts.append((math.sin(a) * rr, -math.cos(a) * rr))
        d = 'M0 ' + f(R * 0.25) + 'L' + 'L'.join(f'{f(px)} {f(py)}' for px, py in pts) + 'Z'
        ribs = ''.join(f'<path d="M0 {f(R * 0.2)}L{f(px * 0.92)} {f(py * 0.92)}" stroke="{shade(c, -0.28)}" stroke-width="0.9"/>' for px, py in pts[1:-1])
        t.add(f'<g transform="translate({f(x)} {f(y)}) rotate({f(a0)})"><path d="{d}" transform="translate(1.5 2.2)" fill="#000" opacity="0.28"/>'
              f'<path d="{d}" fill="{c}" stroke="{shade(c, -0.35)}" stroke-width="1.1" stroke-linejoin="round"/>{ribs}</g>')


def cat():
    # Bãi cát Đông Hải: cát vàng nhạt, gợn sóng cát chạy cùng hướng, vỏ sò, sỏi trắng lác đác
    t = Tile('cat', '#e9d6a4')
    t.blotch('#f6e9c2', 0.004, 3, 2.4, -1.0, 0.65); t.blotch('#d3ba84', 0.006, 3, 2.6, -1.2, 0.45)
    ripples(t, 230, '#c7ab74', '#fbf1d2', 90, 240, 7, 3.2, 0.5)
    speckles(t, 1100, [('#b89c68', 2), ('#fff8e0', 2), ('#a88a5c', 1)], 0.8, 1.7, 0.55)
    pebbles(t, 46, [('#f0ece0', 2), ('#cfc4ae', 2), ('#b6a58c', 1)], 3, 7, 0.4, 0.25)
    shells(t, 30, [('#fff4e4', 3), ('#f6cdb8', 2), ('#e8b8a8', 1), ('#f4e0a8', 1)], 8)
    t.grain(0.05); return t


def hoangtho():
    # Đất hoàng thổ biên ải: vàng đất tươi, nứt chân chim, cỏ khô lác đác, sỏi
    t = Tile('hoangtho', '#dcb665')
    t.blotch('#edd08a', 0.004, 3, 2.4, -1.0, 0.6); t.blotch('#bd9648', 0.006, 3, 2.6, -1.2, 0.45)
    cracks(t, 60, '#9a7434', 1.5, 2.6, (3, 6), (12, 26), '#f6e2a6')
    speckles(t, 700, [('#a07c38', 1), ('#f4dc9c', 1)], 0.8, 1.7, 0.5)
    pebbles(t, 60, [('#c9a45c', 2), ('#a98646', 1), ('#e2c888', 1)], 3, 7, 0.3, 0.3)
    tufts(t, 46, [('#a8913c', 2), ('#cdb85a', 2), ('#e0cf7c', 1)], 12, 24, 2.4)
    t.grain(0.06); return t


def co_thao():
    # Cỏ non dài rạp theo gió (thảo nguyên; cũng là cỏ xuân ở thôn): cùng cách vẽ co_a nhưng lá dài, sáng, mọi lá uốn về một phía
    t = Tile('co_thao', '#7ea83c')
    t.blotch('#5f8a2c', 0.012, 2, 2.6, -1.3, 0.45); t.blotch('#b4d060', 0.009, 2, 2.4, -1.2, 0.45)
    # vệt gió: nhiễu kéo dài theo một chiều
    t.blotch('#d6e07a', '0.002 0.012', 2, 2.8, -1.45, 0.4)
    tones = [('#5c8a2c', 2), ('#6f9c34', 4), ('#82ae3e', 5), ('#96be4a', 5), ('#aacb58', 3.5), ('#c0d66a', 2), ('#d8dc80', 1)]
    leaves_up(t, 8200, tones, 52, 92, 5, 8, 0.16, 0.2)
    flowers(t, 12, '#fff6d8', '#f0c040', 3.2); flowers(t, 8, '#f4d0e8', '#e8a030', 3)
    return t


def bun():
    # Bùn rêu đầm lầy: thảm rêu xanh ẩm, mảng bùn nâu, vũng nước nhỏ loang loáng, cỏ lác
    t = Tile('bun', '#557238')
    t.blotch('#7fa046', 0.005, 3, 2.4, -1.0, 0.6); t.blotch('#3d5628', 0.007, 3, 2.6, -1.15, 0.5); t.blotch('#6a5636', 0.006, 2, 3.0, -1.6, 0.55)
    # đám rêu: cụm chấm tròn sáng dần
    for _ in range(230):
        x, y = t.xy(); c = t.pick([('#6f9440', 3), ('#86a84c', 3), ('#9cba5a', 2), ('#4c6c30', 2)]); R = t.rnd(9, 22)
        for _ in range(t.rng.randint(5, 9)):
            a = t.rnd(0, math.tau); d = t.rnd(0, R); r = t.rnd(3.5, 7.5)
            t.add(f'<circle cx="{f(x + math.cos(a) * d)}" cy="{f(y + math.sin(a) * d)}" r="{f(r)}" fill="{c}" stroke="{shade(c, -0.25)}" stroke-width="0.8"/>')
            t.add(f'<circle cx="{f(x + math.cos(a) * d - r * 0.3)}" cy="{f(y + math.sin(a) * d - r * 0.3)}" r="{f(r * 0.4)}" fill="{shade(c, 0.3)}" opacity="0.7"/>')
    # vũng nước nhỏ: viền bùn sẫm, mặt nước xanh ngọc, vệt sáng
    for _ in range(14):
        x, y = t.xy(); a = t.rnd(0, 180); n = 9; rr = t.rnd(22, 44); pts = []
        for i in range(n):
            an = i * math.tau / n; k = t.rnd(0.7, 1.15)
            pts.append((math.cos(an) * rr * k, math.sin(an) * rr * 0.62 * k))
        # đường cong khép kín qua trung điểm các cạnh (mép vũng tròn mềm, không đều)
        mid = [((pts[i][0] + pts[(i + 1) % n][0]) / 2, (pts[i][1] + pts[(i + 1) % n][1]) / 2) for i in range(n)]
        d = f'M{f(mid[-1][0])} {f(mid[-1][1])}' + ''.join(f'Q{f(pts[i][0])} {f(pts[i][1])} {f(mid[i][0])} {f(mid[i][1])}' for i in range(n)) + 'Z'
        t.add(f'<g transform="translate({f(x)} {f(y)}) rotate({f(a)})"><path d="{d}" fill="#4a4026" opacity="0.55" transform="scale(1.12)"/>'
              f'<path d="{d}" fill="#5c9e8c"/><path d="{d}" fill="#4a8a80" transform="translate(2 2.5) scale(0.78)"/>'
              f'<ellipse cx="{f(-rr * 0.3)}" cy="{f(-rr * 0.2)}" rx="{f(rr * 0.26)}" ry="{f(rr * 0.07)}" fill="#e0f6ea" opacity="0.6"/></g>')
    tufts(t, 150, [('#3f5e26', 2), ('#6a8e38', 3), ('#8eb04a', 2), ('#b0c860', 1)], 12, 26, 2.6)
    speckles(t, 400, [('#3a2e1c', 1), ('#a8c060', 1)], 0.8, 1.8, 0.5)
    t.grain(0.05); return t


def daxam():
    # Nền đá xám xanh của quỷ thành: đá tấm cũ lát lệch, nứt vỡ, mạch đá mọc rêu, vụn đá
    t = Tile('daxam', '#4a5460')
    slabs(t, 128, 120, 250, 8, [('#93a0b0', 3), ('#a4b0be', 3), ('#8492a2', 2), ('#b2bcc8', 1.5), ('#7a8898', 1.5)], '#48525e')
    cracks(t, 46, '#3e4854', 1.6, 3.0, (5, 10), (18, 36), '#c6d0da')
    pebbles(t, 110, [('#8a96a6', 2), ('#a8b4c0', 2), ('#6c7888', 1)], 3, 8, 0.3, 0.4)
    t.blotch('#5c7a5a', 0.008, 2, 3.0, -1.7, 0.4); t.blotch('#2e3844', 0.005, 3, 2.2, -1.2, 0.22)
    t.grain(0.06); return t


def luong():
    # Luống đất mới cày ở ruộng ven thôn: các luống chạy song song (chu kỳ chia hết S nên liền mép), sườn sáng sườn tối, mạ non mọc theo hàng
    t = Tile('luong', '#8f6b42')
    t.blotch('#a8845a', 0.005, 3, 2.4, -1.0, 0.5); t.blotch('#6c4e30', 0.007, 3, 2.6, -1.2, 0.4)
    P = 64
    for i in range(S // P):
        y0 = i * P; k1, k2 = t.rng.randint(2, 4), t.rng.randint(5, 8); p1, p2 = t.rnd(0, math.tau), t.rnd(0, math.tau)

        def wave(off, amp=1.0):
            return [(x, y0 + off + amp * (math.sin(x / S * math.tau * k1 + p1) * 3.2 + math.sin(x / S * math.tau * k2 + p2) * 1.6)) for x in range(-S, 2 * S + 1, 32)]

        def band(o0, o1, col, op):
            a, b = wave(o0), wave(o1)
            d = 'M' + 'L'.join(f'{f(px)} {f(py)}' for px, py in a) + 'L' + 'L'.join(f'{f(px)} {f(py)}' for px, py in reversed(b)) + 'Z'
            t.layers.append(f'<path d="{d}" fill="{col}" opacity="{f(op)}"/>')

        band(4, 18, '#5a3f26', 0.75)     # rãnh tối
        band(18, 30, '#735434', 0.6)     # sườn khuất nắng
        band(34, 54, '#b08c5e', 0.6)     # lưng luống đón nắng
        band(40, 47, '#c8a674', 0.6)
    # rãnh ở mép trên và dưới ô tranh cũng liền vì luống lặp theo chu kỳ P; mạ non theo hàng trên lưng luống
    for i in range(S // P):
        x = t.rnd(0, 40)
        while x < S:
            y = i * P + 44 + t.rnd(-3, 3); c = t.pick([('#6fa83a', 3), ('#8cc04a', 3), ('#a8d060', 1)]); L = t.rnd(9, 15)
            for a in (-0.9, -0.25, 0.4, 1.0):
                aa = math.atan2(1, -1) + a + t.rnd(-0.15, 0.15)
                t.add(f'<path d="M{f(x)} {f(y)}L{f(x + math.cos(aa) * L)} {f(y + math.sin(aa) * L)}" stroke="{c}" stroke-width="3" stroke-linecap="round"/>')
            t.add(f'<circle cx="{f(x)}" cy="{f(y)}" r="2.6" fill="{shade(c, -0.35)}"/>')
            x += t.rnd(34, 52)
    pebbles(t, 110, [('#7a5a3a', 2), ('#a07c54', 2), ('#5e452c', 1)], 3, 7, 0.22, 0.4)
    speckles(t, 700, [('#4e3822', 1), ('#b8966a', 1)], 0.8, 1.8, 0.5)
    t.grain(0.06); return t


TILES = [co_a, co_b, duong, datkho, dat, soi, reu, dacuoi, dalat, tuyet, cat, hoangtho, co_thao, bun, daxam, luong]


''' ---------- Rasterize bằng Chrome ---------- '''


def raster(svgs):
    """svgs: {tên: chuỗi SVG} → {tên: bytes PNG} cạnh S, qua Chrome headless (ống nối DevTools)"""
    prof = tempfile.mkdtemp(prefix='nen-svg-')
    cr, cw = os.pipe(); rr, rw = os.pipe()

    def pre():
        os.dup2(cr, 3); os.dup2(rw, 4)

    p = subprocess.Popen([CHROME, '--headless=new', '--disable-gpu', '--no-first-run', '--remote-debugging-pipe', '--user-data-dir=' + prof, 'about:blank'],
                         pass_fds=(3, 4), preexec_fn=pre, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    os.close(cr); os.close(rw)
    wf, rf = os.fdopen(cw, 'wb', buffering=0), os.fdopen(rr, 'rb', buffering=0)
    st = {'buf': b'', 'id': 0}

    def call(method, params=None, sid=None):
        st['id'] += 1; i = st['id']
        m = {'id': i, 'method': method, 'params': params or {}}
        if sid:
            m['sessionId'] = sid
        wf.write(json.dumps(m).encode() + b'\0')
        while True:
            while b'\0' not in st['buf']:
                ch = rf.read(1 << 20)
                if not ch:
                    raise SystemExit('Chrome đóng ống DevTools')
                st['buf'] += ch
            msg, st['buf'] = st['buf'].split(b'\0', 1); r = json.loads(msg)
            if r.get('id') == i:
                if 'error' in r:
                    raise SystemExit(str(r['error']))
                return r['result']

    out = {}
    try:
        tid = call('Target.createTarget', {'url': 'about:blank'})['targetId']
        sid = call('Target.attachToTarget', {'targetId': tid, 'flatten': True})['sessionId']
        for name, svg in svgs.items():
            url = 'data:image/svg+xml;base64,' + base64.b64encode(svg.encode()).decode()
            js = ('(async () => { const im = new Image(); im.src = %s; await im.decode(); const c = document.createElement("canvas"); '
                  'c.width = c.height = %d; c.getContext("2d").drawImage(im, 0, 0, %d, %d); return c.toDataURL("image/png"); })()') % (json.dumps(url), S, S, S)
            r = call('Runtime.evaluate', {'expression': js, 'awaitPromise': True, 'returnByValue': True}, sid)
            out[name] = base64.b64decode(r['result']['value'].split(',', 1)[1])
        call('Browser.close')
    finally:
        try:
            p.wait(timeout=10)
        except subprocess.TimeoutExpired:
            p.terminate()
    return out


def main():
    os.makedirs(SVG_DIR, exist_ok=True)
    svgs = {}
    # tham số không có dấu -- là tên tranh cần sinh (bỏ trống là sinh hết); rasterize bằng Chrome khá nặng nên chỉ chạy tranh vừa sửa
    only = [a for a in sys.argv[1:] if not a.startswith('--')]
    la = [a for a in only if a not in [fn.__name__ for fn in TILES]]
    if la:
        raise SystemExit('Không có tranh: ' + ', '.join(la))
    for fn in TILES:
        if only and fn.__name__ not in only:
            continue
        t = fn(); svgs[t.name] = t.svg()
        with open(os.path.join(SVG_DIR, t.name + '.svg'), 'w', encoding='utf-8') as fo:
            fo.write(svgs[t.name])
        print(f'{t.name}.svg  {len(svgs[t.name]) // 1024} KB')
    if '--svg' in sys.argv:
        return
    for name, png in raster(svgs).items():
        path = os.path.join(PNG_DIR, 've_' + name + '.png')
        with open(path, 'wb') as fo:
            fo.write(png)
        print(f've_{name}.png  {len(png) // 1024} KB')


if __name__ == '__main__':
    main()
