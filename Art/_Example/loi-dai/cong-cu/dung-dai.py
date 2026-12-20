# Dựng sàn lôi đài 16 x 16 ô từ vật liệu phẳng, đúng quy cách 2,5D (ô 128 x 64, 1 đơn vị cao 88 px)
# python3 -I cong-cu/dung-dai.py  (chạy ở Art/_Example/loi-dai)
import numpy as np
from PIL import Image, ImageEnhance

T = 'tranh/'
N = 16               # số ô mỗi cạnh
TW, TH = 128, 64     # ô ở 2 lần zoom 1
CAO = 70             # cao sàn khoảng 0,8 đơn vị đứng
NT = 10              # thảm 10 x 10 ô

W, H = N * TW, N * TH          # hình thoi mặt sàn 2048 x 1024
L = int(round(W / 2 ** 0.5))   # cạnh hình vuông nhìn từ trên trước khi xoay

def iso(top):
    """Hình vuông nhìn thẳng từ trên -> hình thoi 2:1."""
    r = top.rotate(45, Image.BICUBIC, expand=True)
    return r.resize((W, H), Image.LANCZOS)

# Mặt sàn: ván gỗ lặp 4 x 4, thảm giữa
van = Image.open(T + 'vl_van_go.png').convert('RGBA').resize((L // 4 + 1, L // 4 + 1), Image.LANCZOS)
top = Image.new('RGBA', (L, L))
for i in range(4):
    for j in range(4):
        top.paste(van, (i * (L // 4), j * (L // 4)))
tham = Image.open(T + 'vl_tham.png').convert('RGBA')
s = L * NT // N
top.alpha_composite(tham.resize((s, s), Image.LANCZOS), ((L - s) // 2, (L - s) // 2))
mat = iso(top)
# Ô ván lặp riêng (cho bên code ghép theo ô) và tấm thảm riêng
iso(van.resize((L // N, L // N), Image.LANCZOS).resize((256, 256))).resize((TW, TH), Image.LANCZOS).save(T + 'o_van_go.png')
tham_iso = tham.rotate(45, Image.BICUBIC, expand=True)
tham_iso.resize((NT * TW, NT * TH), Image.LANCZOS).save(T + 'tam_tham.png')

# Mép đài: mặt tây nam (trái) sáng, mặt đông nam (phải) tối hơn
mep = Image.open(T + 'vl_mep_dai.png').convert('RGBA')
mep = mep.resize((int(mep.width * CAO / mep.height), CAO), Image.LANCZOS)
dai = Image.new('RGBA', (W // 2, CAO))
x = 0
while x < W // 2:
    dai.paste(mep, (x, 0)); x += mep.width

def shear(strip, k):
    """Nghiêng dải theo dốc 2:1: mỗi cột lệch k * x / 2 điểm ảnh."""
    w, h = strip.size
    out = Image.new('RGBA', (w, h + w // 2))
    a = np.array(strip); o = np.array(out)
    for cx in range(w):
        dy = cx // 2 if k > 0 else (w - cx) // 2
        o[dy:dy + h, cx] = a[:, cx]
    return Image.fromarray(o)

trai = shear(dai, 1)
phai = ImageEnhance.Brightness(shear(dai, -1)).enhance(0.72)

PAD_T, PAD_X = 420, 120
cv = Image.new('RGBA', (W + 2 * PAD_X, H + CAO + PAD_T + 40))
ox, oy = PAD_X, PAD_T

# Khán đài sau lưng (cạnh tây bắc và đông bắc), vẽ trước
kd = Image.open(T + 'khan_dai.png').convert('RGBA')
kd = kd.resize((W // 2 + 60, int(kd.height * (W // 2 + 60) / kd.width)), Image.LANCZOS)
kl = kd.transpose(Image.FLIP_LEFT_RIGHT)
cv.alpha_composite(kl, (ox - 70, oy + H // 2 - kl.height + 10))
cv.alpha_composite(kd, (ox + W // 2 + 10, oy + H // 2 - kd.height + 10))

# Sàn
cv.alpha_composite(trai, (ox, oy + H // 2))
cv.alpha_composite(phai, (ox + W // 2, oy + H // 2))
cv.alpha_composite(mat, (ox, oy))

# Cột cờ bốn góc (Tống tây và nam, Liêu bắc và đông), trống trận góc đông
def dat(im, cx, by, h):
    im = im.resize((int(im.width * h / im.height), h), Image.LANCZOS)
    cv.alpha_composite(im, (int(cx - im.width * 0.12), int(by - im.height)))
ct = Image.open(T + 'cot_co_tong.png').convert('RGBA'); cl = Image.open(T + 'cot_co_lieu.png').convert('RGBA')
dat(cl, ox + W / 2, oy + 30, 320)
dat(ct, ox + 50, oy + H / 2 + 6, 320)
tr = Image.open(T + 'trong_tran.png').convert('RGBA').resize((150, 163), Image.LANCZOS)
cv.alpha_composite(tr, (ox + W - 330, oy + H // 2 - 120))
dat(cl, ox + W - 60, oy + H / 2 + 6, 320)
dat(ct, ox + W / 2, oy + H - 20, 320)

mat.save(T + 'mat_dai_16.png')
trai.save(T + 'mep_tay_nam.png'); phai.save(T + 'mep_dong_nam.png')
cv.save('mockup/dai-ghep.png')
print(cv.size)
