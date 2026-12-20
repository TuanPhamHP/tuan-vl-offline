# Cắt, tách nền tranh gốc Lôi đài: python3 -I cong-cu/xu-ly.py (chạy ở Art/_Example/loi-dai)
# goc/*.png (Flare) -> tranh/*.png (PNG nền trong suốt) và ui/*.png
import numpy as np
from PIL import Image
from scipy import ndimage

G, T, U = 'goc/', 'tranh/', 'ui/'

def trim(im, pad=4):
    a = np.array(im)[:, :, 3]
    ys, xs = np.where(a > 12)
    return im.crop((max(xs.min()-pad, 0), max(ys.min()-pad, 0), min(xs.max()+1+pad, im.width), min(ys.max()+1+pad, im.height)))

def green_key(im):
    """Xóa nền xanh #00ff00, khử viền xanh."""
    a = np.array(im.convert('RGB')).astype(float)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    d = g - np.maximum(r, b)
    al = np.clip(1 - (d - 40) / 90, 0, 1)
    g2 = np.minimum(g, np.maximum(r, b) + 12)  # khử tràn màu xanh
    out = np.dstack([r, np.where(d > 0, g2, g), b, al * 255]).astype(np.uint8)
    return Image.fromarray(out, 'RGBA')

def flat_key(im, tol=26):
    """Xóa nền phẳng bằng cách lan vùng từ mép ảnh."""
    a = np.array(im.convert('RGB')).astype(int)
    ref = np.median(np.concatenate([a[0], a[:, 0], a[:, -1]]), axis=0)
    near = np.abs(a - ref).max(-1) < tol
    lab, _ = ndimage.label(near)
    edge = set(np.unique(np.concatenate([lab[0], lab[:, 0], lab[:, -1]]))) - {0}
    bg = np.isin(lab, list(edge))
    al = ndimage.gaussian_filter((~bg).astype(float), 0.8)
    return Image.fromarray(np.dstack([a, al * 255]).astype(np.uint8), 'RGBA')

def cells2x2(im):
    """Gom khối theo trọng tâm vào 4 ô."""
    arr = np.array(im); H, W = arr.shape[:2]; A = arr[..., 3] > 24
    lab, n = ndimage.label(ndimage.binary_dilation(A, iterations=3))
    cms = ndimage.center_of_mass(A, lab, range(1, n+1)); sz = ndimage.sum(A, lab, range(1, n+1))
    res = []
    for q in range(4):
        ks = [i+1 for i, (cy, cx) in enumerate(cms) if sz[i] > 60 and int(cy // (H/2)) == q//2 and int(cx // (W/2)) == q % 2]
        m = np.isin(lab, ks) & A
        c = arr.copy(); c[~m] = 0
        res.append(trim(Image.fromarray(c)))
    return res

def square(im, n):
    s = int(max(im.size) * 1.06)
    o = Image.new('RGBA', (s, s)); o.paste(im, ((s - im.width)//2, (s - im.height)//2))
    return o.resize((n, n), Image.LANCZOS)

# 1. Cờ, icon, trống trận
co_tong, co_lieu, icon, trong = cells2x2(green_key(Image.open(G + '04-co-icon.png')))
for nm, im in (('cot_co_tong', co_tong), ('cot_co_lieu', co_lieu), ('trong_tran', trong)):
    im.save(T + nm + '.png')
square(icon, 512).save(U + 'loi_dai.png'); square(icon, 128).save(U + 'loi_dai_s.png')
square(co_tong, 512).save(U + 'co_tong_the.png'); square(co_lieu, 512).save(U + 'co_lieu_the.png')

# 2. Khán đài (Flare trả nền trong suốt), bản lật gương cho cạnh còn lại
kd = trim(Image.open(G + '03-khan-dai.png').convert('RGBA'))
kd.save(T + 'khan_dai.png'); kd.transpose(Image.FLIP_LEFT_RIGHT).save(T + 'khan_dai_lat.png')

# 3. NPC: tờ xoay giữ nguyên làm concept; chân dung tách nền
Image.open(G + '05-npc-xoay.png').convert('RGB').save(T + 'npc_trinh_bat_thien_concept.png')
cd = flat_key(Image.open(G + '06-npc-chan-dung.png'), 22)
cd.save(T + 'npc_trinh_bat_thien_chan_dung.png')
cd.resize((256, 256), Image.LANCZOS).save(T + 'npc_trinh_bat_thien_chan_dung_s.png')

# 4. Vật liệu sàn: 4 ô phẳng nhìn thẳng
vl = Image.open(G + '02-vat-lieu.png').convert('RGBA')
boxes = {'van_go': (8, 8, 500, 504), 'tham': (526, 8, 1016, 504), 'mep_dai': (0, 590, 508, 1024), 'bac_len': (518, 590, 1024, 1024)}
for nm, bx in boxes.items():
    trim(vl.crop(bx), 0).save(T + 'vl_' + nm + '.png')

# 5. Phông ba khung cảnh
for src, nm in (('07-canh-san-thuong', 'phong_san_thuong'), ('08-canh-san-da', 'phong_san_da'), ('09-canh-bien-may', 'phong_bien_may')):
    Image.open(G + src + '.png').convert('RGB').save(T + nm + '.png')
print('xong')
