# Cắt tranh gốc: python3 -I cong-cu/cat.py (chạy ở Art/_Example/the-gioi)
from PIL import Image
g = Image.open('goc/tranh-dau.png').convert('RGB')
for n, a, b in (('boss', 0, 335), ('tang_kiem', 342, 680), ('chien_truong', 687, 1024)):
    g.crop((0, a, 1024, b)).save(f'tranh/{n}.png')
