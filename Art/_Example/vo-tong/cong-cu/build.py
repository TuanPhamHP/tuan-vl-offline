# Ghép mockup: thay {{tên tệp}} bằng data URI, tìm tệp trong các thư mục truyền vào
import sys, re, base64, os
tpl, out, *dirs = sys.argv[1:]
html = open(tpl, encoding='utf-8').read()
def uri(m):
    n = m.group(1)
    for d in dirs:
        p = os.path.join(d, n)
        if os.path.exists(p):
            t = 'font/ttf' if n.endswith('.ttf') else ('image/jpeg' if n.endswith('.jpg') else 'image/png')
            return f'data:{t};base64,' + base64.b64encode(open(p,'rb').read()).decode()
    raise SystemExit('thiếu ' + n)
open(out, 'w', encoding='utf-8').write(re.sub(r'\{\{([^}]+)\}\}', uri, html))
