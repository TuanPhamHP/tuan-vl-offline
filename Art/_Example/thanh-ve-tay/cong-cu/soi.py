# Ảnh soi: tranh cũ (trái) và tranh mới (phải) cạnh nhau trên nền xanh xám, kèm hình thoi vùng chiếm
#   python3 -I soi.py TownAtlas.cs thu-muc-atlas-cu thu-muc-moi ra.png ten1 ten2 ...
import sys, os, json, re
from PIL import Image, ImageDraw
cs, atl, new, outp, *names = sys.argv[1:]
txt = open(cs, encoding='utf-8').read(); meta = json.load(open(os.path.join(new, 'khop.json')))
tiles = []
for n in names:
    m = re.search(r'P\("' + n + r'", (\d+), (\d+), (\d+), (\d+), (\d+), (\d+), (\d+)', txt); t, x, y, w, h, ax, ay = map(int, m.groups())
    old = Image.open(os.path.join(atl, f'thanh_{t}.png')).convert('RGBA').crop((x, y, x + w, y + h))
    nw = Image.open(os.path.join(new, n + '.png')).convert('RGBA'); M = meta[n]
    Hm = max(old.height, nw.height); c = Image.new('RGBA', (2 * w + 30, Hm + 10), (84, 104, 92, 255)); d = ImageDraw.Draw(c)
    for ox, im, Ax, Ay in ((0, old, ax, ay), (w + 30, nw, M['Ax'], M['Ay'])):
        oy = Hm - im.height
        Ax2, Ay2 = ox + Ax, oy + Ay; Fw, Fh = M['Fw'], M['Fh']
        pts = [(Ax2, Ay2), (Ax2 + Fw * 32, Ay2 + Fw * 16), (Ax2 + (Fw - Fh) * 32, Ay2 + (Fw + Fh) * 16), (Ax2 - Fh * 32, Ay2 + Fh * 16)]
        d.polygon(pts, fill=(60, 70, 60, 255)); c.alpha_composite(im, (ox, oy)); d.line(pts + [pts[0]], fill=(255, 230, 0, 255), width=1)
    tiles.append(c)
W = max(t.width for t in tiles); H = sum(t.height for t in tiles)
o = Image.new('RGB', (W, H), (50, 60, 55)); y = 0
for t in tiles: o.paste(t, (0, y), t); y += t.height
o.save(outp)
