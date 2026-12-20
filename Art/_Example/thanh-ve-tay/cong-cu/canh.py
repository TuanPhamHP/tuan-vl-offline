# Ghép thử một đoạn phố: nền ô (tranh nền nhìn từ trên chiếu sang 2:1), công trình theo vùng chiếm, vật nhỏ theo điểm gốc.
# Chỉ để soi tranh, không phải bố cục thành thật (bố cục ở Core/Data/Towns2.cs).
#   python3 -I canh.py thu-muc-tranh-moi thu-muc-nen ra.png [tỉ lệ]
import sys, os, json
from PIL import Image, ImageDraw
src, gdir, outp = sys.argv[1:4]; K = float(sys.argv[4]) if len(sys.argv) > 4 else 1.0
M = json.load(open(os.path.join(src, 'khop.json')))
N = 26                          # vùng N × N ô
P = 256                         # điểm ảnh tranh nền trên mỗi ô (tranh nền 1024 = 4 ô)
def iso(x, y): return ((x - y) * 32, (x + y) * 16)
OX, OY = N * 32 + 40, 260       # gốc màn hình của ô (0,0)
W, H = N * 64 + 80, N * 32 + 360
canvas = Image.new('RGBA', (W, H), (40, 36, 30, 255))
def ground(tex, x0, y0, x1, y1):
    t = Image.open(os.path.join(gdir, tex + '.png')).convert('RGBA')
    tw = int((x1 - x0) * P); th = int((y1 - y0) * P)
    big = Image.new('RGBA', (tw, th))
    for i in range(0, tw, t.width):
        for j in range(0, th, t.height): big.paste(t, (i, j))
    # ra (sx,sy) -> vào (X,Y): u=(sx'/32+sy'/16)/2, v=(sy'/16-sx'/32)/2 với sx'=sx-OX-iso(x0,y0)
    bx, by = iso(x0, y0); bx += OX; by += OY
    a, b = P / 64, P / 32
    img = big.transform((W, H), Image.AFFINE, (a, b, -a * bx - b * by, -a, b, a * bx - b * by), Image.BILINEAR)
    m = Image.new('L', (W, H), 0); d = ImageDraw.Draw(m)
    pts = [iso(x0, y0), iso(x1, y0), iso(x1, y1), iso(x0, y1)]; d.polygon([(px + OX, py + OY) for px, py in pts], fill=255)
    canvas.paste(img, (0, 0), m)
ground('thanh_dalat', 0, 0, N, N)
ground('thanh_duong', 0, 5, 26, 7)
ground('thanh_duong', 4, 7, 6, 26)
ground('thanh_dat', 7, 8, 19, 17)
ground('thanh_co', 19, 14, 26, 19)
ground('thanh_co', 0, 23, 6, 26)
items = []
def bld(n, x0, y0):
    d = M[n]; items.append((x0 + d['Fw'] + y0 + d['Fh'], n, x0, y0))
def prop(n, x, y):
    items.append((x + y, n, x, y))
for n, x, y in [('nha_a', 1, 1), ('day_a', 6, 1), ('tuulau', 13, 0), ('nha_c', 20, 1),
                ('nha_e', 0, 8), ('nha_f', 0, 13), ('kho', 0, 18),
                ('mieu', 20, 8), ('dinh', 21, 15), ('day_b', 7, 19), ('nha_b', 14, 19), ('thap', 22, 20)]: bld(n, x, y)
for n, x, y in [('hoa_dao', 5.6, 5.4), ('hoa_dao', 19.4, 5.6), ('hoa_dao', 18.5, 17.6), ('hoa_dao', 4.6, 17.8),
                ('den_da', 6.3, 7.4), ('den_da', 18.6, 7.4), ('bon_hoa', 9, 17.6), ('bon_hoa', 15, 17.6), ('bon_hoa', 4.4, 12.5),
                ('den', 5.2, 9.5), ('den', 5.2, 14.5), ('den', 19.6, 14.4), ('sap_a', 9, 9.5), ('sap_b', 12, 9.5), ('sap_a', 15, 9.5),
                ('sap_b', 10.5, 12.8), ('sap_a', 13.5, 12.8), ('xe', 16.5, 14.5), ('gieng', 8, 15), ('co_do', 12.6, 5.6), ('co_xanh', 19.8, 7.6),
                ('bui', 3.6, 6.2), ('bui', 20.5, 14.2), ('chau_b', 5.3, 4.6), ('chau_a', 12.6, 4.6), ('lu', 13.2, 5.4), ('thung', 4.6, 21.5),
                ('sutu_s', 19.2, 12.4), ('bang', 6.4, 5.6), ('cay_tron', 25, 15.5), ('bon_go', 19.6, 4.6), ('ghe', 17.5, 16.2)]: prop(n, x, y)
for _, n, x, y in sorted(items):
    d = M[n]; im = Image.open(os.path.join(src, n + '.png')).convert('RGBA')
    sx, sy = iso(x, y); canvas.alpha_composite(im, (int(sx + OX - d['Ax']), int(sy + OY - d['Ay'])))
canvas = canvas.crop((0, 120, W, H - 60))
if K != 1: canvas = canvas.resize((int(canvas.width * K), int(canvas.height * K)), Image.LANCZOS)
canvas.convert('RGB').save(outp)
print(canvas.size)
