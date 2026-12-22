# Chuyển hiệu ứng chiêu JX2 đã giải (jx2-assets/fx/<tên>/effect.json, tools/fx/fx3e.py) sang dạng văn bản gọn cho bộ nhập Unity
# (Assets/Game/Editor/Jx2/Jx2FxImport.cs) và lập bảng nối id chiêu của game với hiệu ứng.
# Chạy: python3 -I Tools/Jx2Gen/gen_fx.py [thư mục jx2-assets]   → ghi <jx2-assets>/fx_unity/{table.tsv, fx/<n>.fxt, list.tsv}
import sys, os, json, re, csv, glob, unicodedata
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'fx_unity')

def norm(s):
    s = unicodedata.normalize('NFD', s.lower()); s = ''.join(c for c in s if unicodedata.category(c) != 'Mn').replace('đ', 'd')
    return re.sub(r'[^a-z0-9]', '', s)

# id chiêu của game → id JX2
game = {}
src = open(os.path.join(REPO, 'Assets/Game/Core/Data/SkillsJx2.cs'), encoding='utf-8').read()
for m in re.finditer(r'new SkillDef \{ Id = "jx(\d+)"', src): game['jx' + m.group(1)] = int(m.group(1))
# Võ Tông, Đạo Gia làm tay (vt_*, dg_*) đã thay bằng chiêu sinh từ JX2 (save bản 17): mọi chiêu game đều có id jx<id JX2>
byjx = {}
for g, j in game.items(): byjx.setdefault(j, []).append(g)
# Hiệu ứng của nhiều chiêu nằm ở chiêu con (NextSkillID, các dòng "<tên> (chiêu)", "(Tử)"): gán chúng về chiêu chính của game
allsk = {}
for f in glob.glob(os.path.join(ROOT, 'catalog/rules/skills', '[0-9]*.json')):
    for s2 in json.load(open(f, encoding='utf-8'))['skills']: allsk[s2['id']] = s2
byname = {}
for s2 in allsk.values(): byname.setdefault(norm(s2['name'].split('(')[0]), []).append(s2['id'])
# Chiêu con lần theo mô hình chiêu (Tools/Jx2Gen/jx2skill.py): chuỗi NextSkillID, chiêu đi kèm khi xung kích (FollowingSkillID),
# chiêu con khi đạn tan, va chạm, chiêu của thú nuôi (Linh Điêu), chiêu lan tỏa, chiêu của trận kỳ (missle_param2)
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2skill as J  # noqa: E402
DB = J.Db(os.path.join(ROOT, 'catalog/rules/skills'))
def kids(x):
    s2 = DB.get(x); out = []
    if not s2: return out
    lv = int(s2.get('MaxLevel') or 10)
    for k in ('NextSkillID', 'FollowingSkillID'):
        if s2.get(k): out.append(int(s2[k]))
    for k2, _, _ in J.extra_nodes(DB, s2, 0, lv): out.append(k2['id'])
    mi = J.missile(s2, lv)
    if mi and mi.get('param2') and J.code_skill(mi['param2']): out.append(J.code_skill(mi['param2']))
    return out
child = {}
for j in list(byjx):
    seen_c, todo = set(), [j]
    route = allsk[j].get('Route') if j in allsk else None
    # Cùng tên chỉ tính trong cùng hệ phái (tên trùng giữa các phái, ví dụ chiêu con của Võ Đang lọt vào Liên Xạ Thuật của Dương Gia)
    if j in allsk: todo += [x for x in byname.get(norm(allsk[j]['name'].split('(')[0]), []) if allsk[x].get('Route') == route]
    while todo:
        x = todo.pop()
        if x in seen_c or x not in allsk or len(seen_c) > 60: continue
        # Chiêu con khác hệ phái (trừ chiêu chung route 0, 99) là nối nhầm: bỏ
        if x != j and route not in (None, 0, 99) and allsk[x].get('Route') not in (route, 0, 99): continue
        seen_c.add(x)
        todo += kids(x)
    for x in seen_c - {j}:
        if x not in byjx: child.setdefault(x, set()).add(j)
for x, parents in child.items():
    for j in parents: byjx.setdefault(x, []).extend(g for g in byjx[j] if g not in byjx.get(x, []))

ROLE = [('LauncherBurstSFX', 'burst'), ('PersistSFX', 'persist'), ('TargetSFX', 'target'), ('.FlySFX', 'fly'), ('.CollisionSFX', 'hit'), ('.VanishSFX', 'vanish')]
rows = []; need = {}
for r in csv.DictReader(open(os.path.join(ROOT, 'catalog/fx/index.tsv'), encoding='utf-8'), delimiter='\t'):
    if r['found'] != '1' or not r['path'].lower().endswith('.3e'): continue
    try: sid = int(r['skill_id'])
    except ValueError: continue
    if sid not in byjx: continue
    role = next((v for k, v in ROLE if k in r['slot']), None)
    if not role: continue
    need.setdefault(r['path'].lower(), None)
    wait = float(r['waittime_frames']) if r['waittime_frames'] not in ('', '-1') else 0
    for g in byjx[sid]: rows.append((g, role, r['path'].lower(), max(0, wait) / 18.0, r['pos'] or '0'))

# effect.json theo đường dẫn nguồn
src2dir = {}
for f in glob.glob(os.path.join(ROOT, 'fx', '*', 'effect.json')):
    try: d = json.load(open(f, encoding='utf-8'))
    except Exception: continue
    src2dir[d['source'].lower()] = (f, d)

os.makedirs(os.path.join(OUT, 'fx'), exist_ok=True)
# Xóa .fxt của lần sinh trước: số hiệu fxNNNN đổi khi bộ chiêu đổi, tệp cũ còn lại thì bộ nhập Unity gói cả hiệu ứng không ai dùng
for old in glob.glob(os.path.join(OUT, 'fx', '*.fxt')): os.remove(old)
ids = {}; tex = set(); meshes = set(); nel = 0; bundles = {}; texout = {}
from PIL import Image
os.makedirs(os.path.join(OUT, 'tex'), exist_ok=True)
def texture(sheet, cols, rows):
    # Thu atlas còn một nửa mỗi chiều (ô vẫn chia đều theo cols, rows) để gói web nhẹ; atlas nhỏ giữ nguyên
    if sheet in texout: return texout[sheet]
    o = os.path.join(OUT, 'tex', os.path.basename(sheet))
    if not os.path.exists(o):
        im = Image.open(sheet).convert('RGBA'); w, h = im.size
        if max(w, h) > 256:
            cw, ch = max(1, (w // cols) // 2), max(1, (h // rows) // 2); im = im.resize((cw * cols, ch * rows), Image.BILINEAR)
        im.save(o)
    texout[sheet] = o; return o

def num(x): return ('%.5g' % x)
for i, p in enumerate(sorted(need)):
    if p not in src2dir: continue
    f, d = src2dir[p]; name = 'fx%04d' % i; ids[p] = name
    folder = p.split('\\')[-2]; b = bundles.setdefault(folder, len(bundles))
    L = ['fx %s %s %s %d' % (name, num(d['duration_ms']), num(d.get('spin_rad_per_s', 0)), b)]
    for e in d['elements']:
        t = e.get('texture') or {}; sheet = t.get('sheet')
        if not sheet: continue      # không có texture thì không vẽ được
        sheet = os.path.join(ROOT, 'fx', sheet)
        if not os.path.exists(sheet): continue
        sheet = texture(sheet, t.get('cols') or 1, t.get('rows') or 1); tex.add(sheet)
        mesh = '-'
        if e['type'] == 6:
            mf = (e.get('mesh') or {}).get('file')
            if not mf: continue
            mesh = os.path.join(ROOT, mf); meshes.add(mesh)
        w, h, dd = e['size']
        fi = e.get('frame_interval_ms') or 1
        if e['frame_mul'] <= 0: fi = d['duration_ms'] / max(1, t.get('frames') or 1)
        L.append(' '.join(['el', str(e['type']), '1' if e['blend'] == 'additive' else '0', '1' if e.get('x2') else '0', num(w), num(h), num(dd),
                           str(e.get('segments') or 16), '1' if e.get('radial_uv') else '0', str(e.get('rings') or 4), '1' if e['has_pivot'] else '0',
                           str(t.get('frames') or 1), str(t.get('cols') or 1), str(t.get('rows') or 1), num(fi), str(e['frame_start']), str(e['bright']), sheet, mesh]))
        for k in ('pos', 'rot', 'color', 'scale', 'visible', 'pivot'):
            keys = e['tracks'].get(k) or []
            L.append('tr %s %d %s' % (k, len(keys), ' '.join(num(v) for key in keys for v in key)))
        nel += 1
    open(os.path.join(OUT, 'fx', name + '.fxt'), 'w', encoding='utf-8').write('\n'.join(L) + '\n')
seen = set()
with open(os.path.join(OUT, 'table.tsv'), 'w', encoding='utf-8') as fh:
    for g, role, p, delay, pos in rows:
        if p not in ids or (g, role, p) in seen: continue
        seen.add((g, role, p)); fh.write('\t'.join([g, role, ids[p], num(delay), pos, str(bundles[p.split('\\')[-2]])]) + '\n')
with open(os.path.join(OUT, 'list.tsv'), 'w', encoding='utf-8') as fh:
    for p, n in sorted(ids.items(), key=lambda x: x[1]): fh.write(n + '\t' + p + '\n')
sz = sum(os.path.getsize(t) for t in tex if os.path.exists(t))
print('chiêu game có id JX2: %d; chiêu có hiệu ứng: %d; hiệu ứng: %d; phần tử: %d; atlas: %d (%.1f MB PNG); mesh: %d' %
      (len(game), len({g for g, *_ in seen}), len(ids), nel, len(tex), sz / 1e6, len(meshes)))
import collections
print(collections.Counter(r for _, r, _ in seen)); print('gói:', {v: k for k, v in bundles.items()})
# Hiệu ứng dựng lại theo kiểu bản mobile (Tools/Jx2Gen/fx_mobile.py) đã bỏ: chủ dự án 22/12/2026 chọn quay lại hiệu ứng gốc của client PC
