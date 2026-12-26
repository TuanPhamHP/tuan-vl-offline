#!/usr/bin/env python3
# Hình trang sức đeo hông (thời trang đợt 2 vòng T10, docs/thiet-ke/thoi-trang.md mục 15): giải các tệp hiệu ứng .3e mà món detail 119 đầu-vai,
# 120 lưng-eo, 121 chân dùng, hạ cỡ sprite, ghi dạng văn bản gọn cho bộ nhập Unity riêng (Assets/Game/Editor/Jx2/Jx2TrangSucImport.cs), tách
# khỏi bảng hiệu ứng chiêu (gen_fx.py, fx_unity/).
# Chạy: python3 -I Tools/Jx2Gen/gen_trangsuc_fx.py [thư mục jx2-assets]
# Ra:  <jx2-assets>/ts_unity/fx/<hiệu ứng>.fxt, tex/*.png, list.tsv   hiệu ứng đã hạ cỡ cho bộ nhập Unity (không lên git)
#      Assets/Game/Core/Data/TrangSucHinhGen.cs                        bảng id món → chỗ gắn (xương, 9 số Trans, hiệu ứng), TrangSuc.HINH
#
# Nguồn (chỉ đọc như dữ liệu):
#   server settings/item/ornament.txt          cột 2 detail, 3 particular, 7 "Hiệu ứng" (các EffectID cách nhau bởi ;, 0 là ô trống), 16 dáng
#   client raw/<pak>/4a4cb0bb.txt, fddb46aa.txt bảng gắn hiệu ứng vào xương: mục [Cap_n] (119), [Cloth_n] (120), [Foot_n] (121) có SoltName
#                                              (tên xương), Trans (9 số), EffectName (tệp .3e); bản shiina đứng trước các bản khác như trang_suc.py
#   tệp .3e                                    giải bằng jx2-assets/tools/fx/fx3e.py export (effect.json, sprite ghép thành tấm atlas PNG)
# Thứ tự 9 số Trans: 3 tỉ lệ, 3 góc xoay tính bằng nửa vòng (π rad), 3 dời (cm) [Đ]; gốc đặt ở chỗ của xương nhưng xoay theo khung của người
# (TrangSucView). Hai món đối xứng (vai trái, vai phải) có góc đầu bù nhau thành 1 (−0,17 và 1,17) và đổi dấu dời x (−6 và 6); đã kiểm bằng
# DevShot (cánh xòe cân sau lưng, sáo, búp bê treo sau lưng).
# Dáng: chỉ món dáng 1, 3 và món dùng chung (cột dáng trống) như gen_items.py. Tên hiệu ứng "ts_<md5 đường dẫn .3e, 10 hex>" cố định qua các
# lần sinh; mỗi hiệu ứng một AssetBundle nhỏ ở bản web (BuildWeb.PackTrangSuc) nên mặc món nào chỉ tải đúng hình món đó.
import sys, os, re, json, glob, hashlib, importlib.util, collections

ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT_CS = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'TrangSucHinhGen.cs')
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
OUT = os.path.join(ROOT, 'ts_unity')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'rules'))
from common import rows  # noqa: E402
spec = importlib.util.spec_from_file_location('fx3e', os.path.join(ROOT, 'tools', 'fx', 'fx3e.py'))
fx3e = importlib.util.module_from_spec(spec); spec.loader.exec_module(fx3e)

PFX = {119: 'Cap', 120: 'Cloth', 121: 'Foot'}
PART = {119: 'dau', 120: 'lung', 121: 'chan'}
# Cạnh dài nhất của một ô sprite sau khi hạ cỡ (điểm ảnh); atlas nào vẫn quá MAX_SHEET mỗi chiều thì hạ tiếp theo tỉ lệ
CELL_MAX = 128
MAX_SHEET = 1024

# ---------- bảng gắn hiệu ứng ----------
SEC = {}
for f in ('shiina/4a4cb0bb.txt', 'update_c/fddb46aa.txt', 'shiina/fddb46aa.txt', 'settings/fddb46aa.txt'):
    p = os.path.join(ROOT, 'raw', f)
    if not os.path.exists(p): continue
    cur = None
    for ln in open(p, 'rb').read().decode('gb18030', 'ignore').splitlines():
        s = ln.strip()
        m = re.match(r'\[(\w+)\]', s)
        if m: cur = m.group(1); SEC.setdefault(cur, {}); continue
        if cur and '=' in s and not s.startswith(';'):
            k, v = s.split('=', 1)
            if k.strip() not in SEC[cur]: SEC[cur][k.strip()] = v.strip()

NUM = re.compile(r'[-+]?(\d+\.?\d*|\.\d+)([eE][-+]?\d+)?')
def atof(x):
    # Như atof của C: lấy phần số dài nhất ở đầu ("1.6260.0f" là 1,626 ở vài mục Cap của bảng client)
    m = NUM.match(x.strip())
    return float(m.group(0)) if m else 0.0
def trans(s):
    v = [atof(x) for x in s.split(',')]
    return v[:9] if len(v) >= 9 else None

# ---------- món ----------
items = []          # (id, phần, [(xương, trans, đường dẫn .3e)])
seen = set(); miss_sec = miss_fx = 0
for r in rows(os.path.join(SRV, 'settings', 'item', 'ornament.txt'))[2:]:
    if len(r) < 23 or not r[2].strip().isdigit() or int(r[2]) not in PFX or not r[3].strip().isdigit(): continue
    det, par = int(r[2]), int(r[3]); body = int(r[16]) if r[16].strip().isdigit() else 0
    iid = '%d_%d' % (det, par)
    if body not in (0, 1, 3) or iid in seen: continue
    seen.add(iid)
    att = []
    for e in r[7].strip().split(';'):
        e = e.strip()
        if not e or e == '0': continue
        s = SEC.get('%s_%s' % (PFX[det], e))
        if not s or not s.get('EffectName') or not s.get('SoltName'): miss_sec += 1; continue
        t = trans(s.get('Trans', ''))
        if t is None: miss_sec += 1; continue
        path = fx3e.norm(s['EffectName'])
        att.append((s['SoltName'].strip(), t, path))
    items.append((iid, PART[det], att))

# ---------- giải .3e ----------
os.makedirs(os.path.join(OUT, 'fx'), exist_ok=True); os.makedirs(os.path.join(OUT, 'tex'), exist_ok=True)
for old in glob.glob(os.path.join(OUT, 'fx', '*.fxt')) + glob.glob(os.path.join(OUT, 'tex', '*.png')): os.remove(old)
paths = []
for _, part, att in items:
    for _, _, p in att:
        if p not in paths: paths.append(p)
paths.sort()
loaded = {}; bad = {}
def fxname(p): return 'ts_' + hashlib.md5(p.encode('utf-8')).hexdigest()[:10]
for p in paths:
    # Đã giải ở lần chạy trước (effect.json và mọi tấm atlas còn đủ) thì đọc lại, khỏi giải lần nữa
    d = os.path.join(ROOT, 'fx', fxname(p)); j = os.path.join(d, 'effect.json')
    if os.path.exists(j):
        fx = json.load(open(j, encoding='utf-8'))
        if fx.get('source') == p and all(os.path.exists(os.path.join(ROOT, 'fx', (e.get('texture') or {}).get('sheet') or 'x'))
                                         for e in fx['elements'] if (e.get('texture') or {}).get('sheet')):
            loaded[p] = fx; continue
    try:
        d, fx = fx3e.export(p, fxname(p), want_preview=False)
        loaded[p] = fx
    except Exception as ex:
        bad[p] = str(ex)

from PIL import Image
texout = {}
def texture(sheet, cols, rows_):
    """Hạ cỡ atlas: mỗi ô tối đa CELL_MAX ở cạnh dài, cả tấm tối đa MAX_SHEET; ô chia đều theo cols, rows nên giữ nguyên lưới"""
    if sheet in texout: return texout[sheet]
    o = os.path.join(OUT, 'tex', os.path.basename(sheet))
    im = Image.open(sheet).convert('RGBA'); w, h = im.size
    cw, ch = max(1, w // cols), max(1, h // rows_)
    k = min(1.0, CELL_MAX / max(cw, ch), MAX_SHEET / max(cw * cols, ch * rows_))
    nw, nh = max(1, int(round(cw * k))), max(1, int(round(ch * k)))
    if (nw, nh) != (cw, ch): im = im.resize((nw * cols, nh * rows_), Image.LANCZOS)
    else: im = im.crop((0, 0, cw * cols, ch * rows_))
    im.save(o, optimize=True)
    texout[sheet] = o; return o

def num(x): return ('%.5g' % x)
ids = {}; nel = 0; tex_used = set(); meshes = set()
for p in paths:
    if p not in loaded: continue
    fx = loaded[p]; name = fxname(p)
    L = ['fx %s %s %s 0' % (name, num(fx['duration_ms']), num(fx.get('spin_rad_per_s', 0)))]
    n = 0
    for e in fx['elements']:
        t = e.get('texture') or {}; sheet = t.get('sheet')
        if not sheet: continue
        sheet = os.path.join(ROOT, 'fx', sheet)
        if not os.path.exists(sheet): continue
        sheet = texture(sheet, t.get('cols') or 1, t.get('rows') or 1); tex_used.add(sheet)
        mesh = '-'
        if e['type'] == 6:
            mf = (e.get('mesh') or {}).get('file')
            if not mf: continue
            mesh = os.path.join(ROOT, mf); meshes.add(mesh)
        w, h, dd = e['size']
        fi = e.get('frame_interval_ms') or 1
        if e['frame_mul'] <= 0: fi = fx['duration_ms'] / max(1, t.get('frames') or 1)
        L.append(' '.join(['el', str(e['type']), '1' if e['blend'] == 'additive' else '0', '1' if e.get('x2') else '0', num(w), num(h), num(dd),
                           str(e.get('segments') or 16), '1' if e.get('radial_uv') else '0', str(e.get('rings') or 4), '1' if e['has_pivot'] else '0',
                           str(t.get('frames') or 1), str(t.get('cols') or 1), str(t.get('rows') or 1), num(fi), str(e['frame_start']), str(e['bright']), sheet, mesh]))
        for k in ('pos', 'rot', 'color', 'scale', 'visible', 'pivot'):
            keys = e['tracks'].get(k) or []
            L.append('tr %s %d %s' % (k, len(keys), ' '.join(num(v) for key in keys for v in key)))
        n += 1
    if n == 0: continue
    nel += n
    ids[p] = name
    open(os.path.join(OUT, 'fx', name + '.fxt'), 'w', encoding='utf-8').write('\n'.join(L) + '\n')

# Bảng C#: id món → chỗ gắn; món không có hiệu ứng nào giải được thì không có dòng (không hiện hình)
def cs(x): return '"' + x.replace('\\', '\\\\').replace('"', '\\"') + '"'
shown = collections.Counter(); total = collections.Counter(); bones = collections.Counter()
L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_trangsuc_fx.py (docs/thiet-ke/thoi-trang.md mục 15, vòng T10).',
     '// Nguồn: settings/item/ornament.txt của server JX2 (cột Hiệu ứng), bảng gắn hiệu ứng client 4a4cb0bb/fddb46aa (SoltName, Trans, EffectName).',
     'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{', '    public static partial class TrangSuc', '    {',
     '        /// <summary>Hình trang sức trên người: id món (detail_particular) → các hiệu ứng .3e gắn xương (Runtime/World/Fx/TrangSucView vẽ)</summary>',
     '        public static readonly Dictionary<string, TsGan[]> HINH = new Dictionary<string, TsGan[]>', '        {']
for iid, part, att in items:
    total[part] += 1
    cells = [(b, t, ids[p]) for b, t, p in att if p in ids]
    if not cells: continue
    shown[part] += 1
    for b, _, _ in cells: bones[b] += 1
    L.append('            [%s] = new[] { %s },' % (cs(iid), ', '.join('new TsGan(%s, %s, %s)' % (cs(b), cs(n), ', '.join(num(v) for v in t)) for b, t, n in cells)))
L += ['        };', '    }', '}', '']
open(OUT_CS, 'w', encoding='utf-8').write('\n'.join(L))
with open(os.path.join(OUT, 'list.tsv'), 'w', encoding='utf-8') as fh:
    for p, n in sorted(ids.items(), key=lambda x: x[1]): fh.write(n + '\t' + p + '\n')

raw = sum(os.path.getsize(os.path.join(ROOT, 'fx', '_tex', os.path.basename(t))) for t in tex_used if os.path.exists(os.path.join(ROOT, 'fx', '_tex', os.path.basename(t))))
small = sum(os.path.getsize(t) for t in tex_used)
px = sum(Image.open(t).size[0] * Image.open(t).size[1] for t in tex_used)
print('món: %d (%s); có hình: %s' % (len(items), dict(total), dict(shown)))
print('tệp .3e: %d, giải được %d, lỗi %d; hiệu ứng có phần tử vẽ được: %d, phần tử %d, lưới %d' % (len(paths), len(loaded), len(bad), len(ids), nel, len(meshes)))
print('atlas: %d, PNG thô %.1f MiB, sau hạ cỡ %.1f MiB, %.1f triệu điểm ảnh (ASTC 6x6 ước %.1f MiB)' % (len(tex_used), raw / 2**20, small / 2**20, px / 1e6, px * 16 / 36 / 2**20))
print('thiếu mục gắn: %d; xương: %s' % (miss_sec, bones.most_common()))
for p, e in sorted(bad.items())[:20]: print('  lỗi', p, e)
