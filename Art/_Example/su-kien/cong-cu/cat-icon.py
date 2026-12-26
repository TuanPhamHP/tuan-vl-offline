# Cắt 72 icon 12 tháng, Hộp Quà, Tiêu Dao Ngọc, điểm Phong Hoa từ goc/icon-1..6.png, goc/tien-hiep.png ra tranh/icon/<khóa món>.png (256 px) và <khóa>_s.png (128 px): python3 -I cat-icon.py
import os, re
import numpy as np
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/../'; O = H + 'tranh/icon/'; os.makedirs(O, exist_ok=True)
D = open(H + '../../../Assets/Game/Core/Data/SuKienThangData.cs', encoding='utf8').read()
K = re.findall(r'SktItem\("(\w+)"', D); assert len(K) == 72
# Mép các ô đo theo kênh trong suốt (tờ 3 có nền đen nên đo theo độ sáng)
C = [([(31, 310), (343, 623), (657, 938), (971, 1251)], [(26, 300), (331, 601), (632, 925)]),
     ([(21, 313), (336, 629), (652, 944), (968, 1259)], [(19, 305), (328, 616), (639, 931)]),
     ([(17, 309), (335, 627), (654, 946), (972, 1264)], [(18, 307), (329, 618), (642, 937)]),
     ([(21, 310), (337, 627), (655, 944), (972, 1261)], [(19, 306), (331, 620), (646, 935)]),
     ([(25, 311), (340, 626), (655, 941), (970, 1257)], [(20, 307), (331, 618), (644, 934)]),
     ([(22, 377), (401, 756), (780, 1134), (1158, 1514)], [(31, 415), (443, 821)])]
def mem(n):   # làm mờ dần 7% mép để ô vuông xanh đen của tranh không lộ cạnh trên nền ô đồ
    w = n.width; e = np.minimum(np.arange(w), np.arange(w)[::-1]) / (w * .07); m = np.clip(np.minimum.outer(e, e), 0, 1); m = m * m * (3 - 2 * m); n.putalpha(Image.fromarray((m * 255).astype('uint8'))); return n
def luu(q, d):
    s = max(q.size); n = Image.new('RGB', (s, s), q.getpixel((4, 4))); n.paste(q, ((s - q.width) // 2, (s - q.height) // 2)); n = mem(n.resize((256, 256), Image.LANCZOS)); n.save(O + d + '.png'); n.resize((128, 128), Image.LANCZOS).save(O + d + '_s.png')
def o(im, x, y, d): luu(im.crop((x[0] + 7, y[0] + 7, x[1] - 7, y[1] - 7)), d)
i = 0
for t, (X, Y) in enumerate(C, 1):
    im = Image.open(H + f'goc/icon-{t}.png').convert('RGBA'); n = Image.new('RGBA', im.size, (6, 10, 24, 255)); n.alpha_composite(im); im = n.convert('RGB')
    for y in Y:
        for x in X:
            if i < 66: o(im, x, y, K[i])
            elif i == 66: o(im, x, y, 'diem_phong_hoa')
            i += 1
im = Image.open(H + 'goc/tien-hiep.png').convert('RGB')   # tháng 12, hộp, ngọc
for j, d in enumerate(['hop_qua_su_kien', 'tieu_dao_ngoc'] + K[66:]):
    x, y = (128, 384, 640, 896)[j % 4], (581, 859)[j // 4]; r = (126, 137)[j // 4]; luu(im.crop((x - 116, y - r, x + 116, y + r)), d)
print(len(os.listdir(O)), 'tệp')
W = Image.new('RGB', (560 + 6 * 48, 12 * 92), '#1a1008')
for j, k in enumerate(K):
    p = Image.open(O + k + '.png'); r, c = divmod(j, 6)
    for z, x, y in ((86, c * 90, r * 92), (44, 560 + c * 48, r * 92 + 20)): v = p.resize((z, z), Image.LANCZOS); W.paste(v, (x, y), v)
W.save(H + 'mockup/icon-12-thang.jpg', quality=90)
