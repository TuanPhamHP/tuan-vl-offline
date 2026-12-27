# Cắt tranh đầu thẻ Lan Hoa, Anh Tử và Boss sư môn: python3 -I cong-cu/cat-boss.py (chạy ở Art/_Example/the-gioi)
from PIL import Image
CAT = {'goc/tranh-boss-lan-hoa-su-mon.png': (('lan_hoa_2', 0, 328), ('boss_su_mon', 336, 679), ('lan_hoa', 687, 1024))}
for goc, dai in CAT.items():
    g = Image.open(goc).convert('RGB')
    for n, a, b in dai:
        g.crop((0, a, 1024, b)).save(f'tranh/{n}.png')
