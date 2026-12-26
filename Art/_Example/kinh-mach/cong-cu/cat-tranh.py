# Cắt ảnh vẽ gộp thành ba tranh: python3 -I cat-tranh.py (cần pillow, numpy, opencv-python-headless)
import os
import cv2, numpy as np
from PIL import Image, ImageDraw
T = os.path.dirname(os.path.abspath(__file__)) + '/../tranh/'
g = Image.open(T + 'chan-khi-goc.png').convert('RGB')
# Xóa mặt trăng ở hình 1, nó nằm sát hạt cảnh giới nên trông như một hạt thừa
m = np.zeros((1024, 1024), 'uint8'); cv2.circle(m, (131, 75), 30, 255, -1); g = Image.fromarray(cv2.inpaint(np.array(g), m, 9, cv2.INPAINT_TELEA))
for ten, cx in (('thien_1', 256), ('thien_2', 769)):  # hình tròn, ngoài vòng trong suốt
    r = 246; o = g.crop((cx - r, 254 - r, cx + r, 254 + r)).convert('RGBA')
    m = Image.new('L', (r * 8, r * 8)); ImageDraw.Draw(m).ellipse((0, 0, r * 8 - 1, r * 8 - 1), fill=255)
    o.putalpha(m.resize(o.size, Image.LANCZOS)); o.resize((512, 512), Image.LANCZOS).save(T + ten + '.png')
g.crop((36, 536, 476, 976)).resize((256, 256), Image.LANCZOS).save(T + 'chan_khi.png')
g.crop((536, 528, 996, 988)).resize((256, 256), Image.LANCZOS).save(T + 'chan_khi_sen.png')
