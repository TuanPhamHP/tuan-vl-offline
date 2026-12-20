# Ghép đài lên ba phông để soi: python3 -I cong-cu/ghep-canh.py
from PIL import Image
dai = Image.open('mockup/dai-ghep.png').convert('RGBA')
for nm in ('san_thuong', 'san_da', 'bien_may'):
    bg = Image.open(f'tranh/phong_{nm}.png').convert('RGBA').resize((1920, 1080), Image.LANCZOS)
    d = dai.resize((int(dai.width * 0.62), int(dai.height * 0.62)), Image.LANCZOS)
    bg.alpha_composite(d, ((1920 - d.width) // 2, 1080 - d.height - 20))
    bg.convert('RGB').save(f'mockup/canh-{nm}.png')
