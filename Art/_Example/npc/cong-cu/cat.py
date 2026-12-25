# Cắt goc/manh-tam.png thành ba mảnh của tấm hội thoại NPC: python3 -I cat.py
# mep_tam: 9 phần giãn ngang; nen_hang: 9 phần giãn cả hai chiều (bỏ mây hai đầu vì hàng cao thấp khác nhau); quai_keo: ảnh thường
import os
import numpy as np
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/../'
g = np.asarray(Image.open(H + 'goc/manh-tam.png').convert('RGBA'))


def luu(ten, a):
    Image.fromarray(a).save(H + 'ui/' + ten + '.png')
    print(ten, a.shape[1], 'x', a.shape[0])


# Mép trên: hai đầu mây 130 px, đoạn giữa phẳng rút còn 32 px
m = g[117:240, 7:1529]
trai = m[:, :130]
giua = np.repeat(m[:, 126:130].mean(1, keepdims=True).astype('uint8'), 32, 1)
luu('mep_tam', np.concatenate([trai, giua, trai[:, ::-1]], 1))

luu('quai_keo', g[392:560, 535:1001])

# Nền hàng: góc 46 px đối xứng qua đường chéo, cạnh bên là cạnh trên xoay 90 độ (bỏ mây hai đầu của tranh gốc)
C, N = 46, 32
p = g[758:906, 20:1518]
goc = p[:C, :C].copy()
y, x = np.mgrid[:C, :C]
goc[y > x] = goc.transpose(1, 0, 2)[y > x]
canh = p[:C, 700:701]
tren = np.repeat(canh, N, 1)
ben = np.repeat(canh.transpose(1, 0, 2), N, 0)
long_ = np.repeat(np.repeat(p[70:71, 700:701], N, 0), N, 1)
nua = np.concatenate([np.concatenate([goc, tren, goc[:, ::-1]], 1), np.concatenate([ben, long_, ben[:, ::-1]], 1)], 0)
luu('nen_hang', np.concatenate([nua, nua[:C][::-1]], 0))
