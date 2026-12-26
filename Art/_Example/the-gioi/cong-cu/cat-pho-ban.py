# Cắt tranh đầu năm phó bản: python3 -I cong-cu/cat-pho-ban.py (chạy ở Art/_Example/the-gioi)
from PIL import Image
CAT = {
    'goc/tranh-pho-ban-1.png': (('pb_vkt', 0, 335), ('pb_dhc', 345, 679), ('pb_tnt', 689, 1024)),
    'goc/tranh-pho-ban-2.png': (('pb_ls', 0, 336), ('pb_yenvan', 344, 679), ('pb_yenvan_2', 687, 1024)),
}
for goc, dai in CAT.items():
    g = Image.open(goc).convert('RGB')
    for n, a, b in dai:
        g.crop((0, a, 1024, b)).save(f'tranh/{n}.png')
