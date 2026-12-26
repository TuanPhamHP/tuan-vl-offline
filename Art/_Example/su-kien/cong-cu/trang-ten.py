# Trang xem tên, lời dẫn 74 món kèm icon và lời của từng tháng: python3 -I trang-ten.py <tệp html ra>
import base64, html, io, os, sys
H = os.path.dirname(os.path.abspath(__file__)) + '/'; sys.path.insert(0, H)
from PIL import Image
import importlib, chu, mon
TH = importlib.import_module('tai-lieu').TH
def uri(p, z, q=84):
    im = Image.open(H + '../tranh/' + p); im = im.resize((z, z * im.height // im.width), Image.LANCZOS); b = io.BytesIO(); im.save(b, 'WEBP', quality=q); return 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()
e = html.escape
def the(k, cu, m, c): return f'<li><img class="q{c}" src="{uri("icon/" + k + ".png", 128)}" alt=""><div><h3>{e(m[0])}</h3><small>{e(cu)}</small><p>{e(m[1])}</p></div></li>'
than = '<section><h2>Dùng quanh năm</h2><ul>' + the('hop_qua_su_kien', 'Hộp Quà Sự Kiện', mon.HOP, 3) + the('tieu_dao_ngoc', 'Tiêu Dao Ngọc', mon.TDN, 2) + '</ul></section>'
for i in [11] + list(range(11)):
    t = TH[i]; than += f'<section id="thang-{t[0]}"><div class="nen" style="background-image:url({uri(f"su_kien_{t[0]:02d}.png", 1024, 78)})"><h2>Tháng {t[0]}. {e(t[1])}</h2></div><p class="dan">{e(chu.DAN[i])}</p><p class="noi"><b>Liên Chi:</b> {e(chu.LOI[i])}</p><ul>' + ''.join(the(k, n, mon.D[i][j], (2, 2, 2, 3, 3, 4)[j]) for j, (k, n) in enumerate(t[2])) + '</ul></section>'
nav = ''.join(f'<a href="#thang-{m}">{m}</a>' for m in [12] + list(range(1, 12)))
open(sys.argv[1], 'w', encoding='utf8').write('''<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><title>Tên và mô tả vật phẩm sự kiện tháng</title><meta name="claude:search" content="Danh sách tên hài và mô tả của 74 vật phẩm sự kiện tháng trong một game kiếm hiệp, kèm icon tiên hiệp, tên gốc, ảnh nền và lời thoại của 12 tháng."><meta name="viewport" content="width=device-width,initial-scale=1">
<link href="https://fonts.googleapis.com/css2?family=Oswald:wght@500;600&family=Be+Vietnam+Pro:wght@400;600&display=swap" rel="stylesheet"><style>
:root{color-scheme:dark}*{box-sizing:border-box;min-width:0}html{scroll-padding-top:64px}body{margin:0;background:#1a0b08;color:#f3e6cf;font:16px/1.55 'Be Vietnam Pro',system-ui,sans-serif}
header,section{max-width:1100px;margin:0 auto;padding:20px 16px}h1,h2,h3,nav{font-family:Oswald,'Arial Narrow',sans-serif;line-height:1.2}h1{font-size:32px;margin:0;color:#ffe3a0}header p{margin:8px 0 0;max-width:65ch}
nav{position:sticky;top:0;z-index:2;background:#7d1510;display:flex;gap:2px;overflow-x:auto;padding:0 12px}nav a{flex:none;min-width:44px;line-height:48px;text-align:center;color:#ffe9b8;text-decoration:none;font-size:18px}nav a:hover,nav a:focus-visible{background:#a3241a}
.nen{background:center 30%/cover;aspect-ratio:3/1;min-height:150px;width:100%;display:flex;align-items:flex-end}h2{margin:0;font-size:26px;color:#fff3d0}.nen h2{width:100%;padding:44px 16px 10px;background:linear-gradient(transparent,#1a0b08);text-shadow:0 1px 4px #000}
.dan{font-size:17px;margin:12px 0 8px;max-width:70ch}.noi{margin:0 0 14px;color:#e6c98f;max-width:70ch}ul{list-style:none;margin:12px 0 0;padding:0;display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,330px),1fr));gap:18px 26px}
li{display:flex;gap:14px}img{width:84px;height:84px;flex:none;border:2px solid;border-radius:6px;background:#060a18}.q2{border-color:#4fb2ff}.q3{border-color:#bc72ff}.q4{border-color:#ffc94d}h3{margin:0;font-size:20px;font-weight:600;color:#ffe3a0}small{font-size:13px;color:#b9a184}li p{margin:3px 0 0;font-size:15px}
</style></head><body><header><h1>Tên và mô tả vật phẩm sự kiện</h1><p>74 món, chữ vàng là tên mới, dòng nhỏ là tên gốc của server. Bấm số để tới tháng.</p></header><nav aria-label="Tháng">''' + nav + '</nav>' + than + '</body></html>')
