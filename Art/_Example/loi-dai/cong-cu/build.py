# Dựng mockup một file: python3 -I cong-cu/build.py (chạy ở Art/_Example/loi-dai)
# {{img:đường|cỡ}} -> WebP base64 (đường tương đối thư mục này, hoặc /Assets/... tính từ gốc repo); {{font:tệp}} lấy từ npm @fontsource/oswald
import re, base64, io, os, sys
from PIL import Image
FONT = os.environ.get('OSWALD', '/tmp/font/package/files/')
ROOT = os.path.abspath('../../..')
src = open('cong-cu/mockup.tpl.html', encoding='utf-8').read()
def rep(m):
    kind, p = m.group(1), m.group(2)
    if kind == 'font':
        return 'data:font/woff2;base64,' + base64.b64encode(open(FONT + p, 'rb').read()).decode()
    p, _, mx = p.partition('|'); mx = int(mx or 300)
    path = ROOT + p if p.startswith('/') else p
    im = Image.open(path)
    if max(im.size) > mx: im.thumbnail((mx, mx), Image.LANCZOS)
    b = io.BytesIO(); im.save(b, 'WEBP', quality=80, method=6)
    return 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()
out = re.sub(r'\{\{(img|font):([^}]+)\}\}', rep, src)
open('mockup/loi-dai.html', 'w', encoding='utf-8').write(out)
print(len(out) // 1024, 'KB')
