# Sinh dữ liệu Thương Hải Châu (沧海遗珠, mã server left_pearl; docs/thiet-ke/thuong-hai-chau.md) cho game:
#   Assets/Game/Core/Data/ThuongHaiData.cs   châu (tên, loại, cấp, dòng chính, nhóm dòng phụ, Vạn Tượng, tranh), dòng (loại hiệu ứng, trị
#                                            theo cấp hay khởi đầu;mức tăng), nhóm dòng phụ, bảng giám định, tôi luyện, tách, bộ châu
# Nguồn: bảng thô của source server JX2 offline settings/item/left_pearl.txt, left_pearl/*.txt, item_attribute.txt (mã GBK, chữ Việt
# TCVN3, giải mã bằng jxmap.tcvn3 của jx2-assets). Không dùng bản client ở catalog/rules/tables/srv: bản đó mới hơn và khác số (tôi
# luyện lần 1 tốn 20 thay vì 10, tối đa 30, 40 lần ở cấp 5–7), chủ dự án chốt bám server. Server không có châu Vạn Tượng (561–720 chỉ có
# trong bảng giám định), nên bỏ các dòng giám định trỏ tới châu không có. Bộ sinh chỉ chép số thô (trị gấp 10 lần số hiện); luật đổi
# sang chỉ số game, chọn dòng có tác dụng nằm ở Data/ThuongHai.cs. Bỏ cấp 8 (không có châu cấp 8, script giám định chỉ nhận 1–7).
#   Jx2Data/pearl-icons.png                  atlas icon ICON điểm ảnh, ICON_COLS ô mỗi hàng, hàng 0 ở trên cùng (khớp ThuongHai.Cell): ô
#                                            (loại − 1) × 7 + (cấp − 1) là châu, 140 + (cấp − 1) viên chưa giám định, 147 Bột Trân Châu, 148
#                                            Tráp. Tranh lớn 120 điểm ảnh của client (\image\item\canghaiyizhu\<loại><cấp>a0.spr) thu về ICON;
#                                            như mọi tranh JX2, atlas nằm ngoài git, BuildWeb chép sang StreamingAssets
# Chạy: python3 -I Tools/Jx2Gen/gen_left_pearl.py [thư mục server JX2 offline] [thư mục jx2-assets]
import os
import sys

SERVER = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
ASSETS = sys.argv[2] if len(sys.argv) > 2 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'ThuongHaiData.cs')
ITEM = os.path.join(SERVER, 'settings', 'item')
sys.path.insert(0, os.path.join(ASSETS, 'tools', 'map'))
from jxmap import tcvn3  # noqa: E402
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from linename import atk_pct  # noqa: E402
PEARL, ATTR, GROUP, IDENT, QUENCH, QMAX, DISASM, SUIT, IA = (
    'left_pearl.txt', 'left_pearl/left_pearl_attr.txt', 'left_pearl/left_pearl_attr_group.txt', 'left_pearl/left_pearl_identify.txt',
    'left_pearl/left_pearl_quench.txt', 'left_pearl/left_pearl_quenchmaxnum.txt', 'left_pearl/left_pearl_disassembly.txt',
    'left_pearl/left_pearl_suit.txt', 'item_attribute.txt')
LV = 7


def dec(b):
    """Một dòng bảng server: chữ Hán mã GBK, chữ Việt mã TCVN3 (đoạn byte cao dính chữ cái Latinh là TCVN3)"""
    out, i, n = [], 0, len(b)
    isl = lambda x: x and (65 <= x[0] <= 90 or 97 <= x[0] <= 122)
    while i < n:
        if b[i] < 0x80:
            out.append(chr(b[i])); i += 1; continue
        j = i
        while j < n and b[j] >= 0x80: j += 1
        run = b[i:j]
        if isl(b[i - 1:i]) or isl(b[j:j + 1]): out.append(tcvn3(run))
        else:
            try: out.append(run.decode('gbk'))
            except UnicodeDecodeError: out.append(tcvn3(run))
        i = j
    return ''.join(out)


def table(name):
    """Bảng server: hàng tiêu đề và các hàng dữ liệu (bỏ hàng trống)"""
    lines = open(os.path.join(ITEM, name), 'rb').read().split(b'\n')
    head = dec(lines[0].rstrip(b'\r')).split('\t')
    return head, [dec(ln.rstrip(b'\r')).split('\t') for ln in lines[1:] if ln.strip()]


def col(head, *names, default=None):
    """Chỉ số cột theo tên (khớp đầu chuỗi)"""
    for nm in names:
        for i, h in enumerate(head):
            if h.strip().startswith(nm): return i
    if default is None: raise KeyError(names)
    return default


def q(s):
    return '"' + (s or '').replace('\\', '\\\\').replace('"', '\\"').strip() + '"'


def num(s):
    s = (s or '').strip()
    try:
        v = float(s)
    except ValueError:
        return None
    return int(v) if v == int(v) else v


def fmt(v):
    return repr(v) if isinstance(v, float) else str(v)


# ---- châu: phân loại chi tiết (particular), tên, dòng chính, nhóm dòng phụ, Vạn Tượng, loại, tranh, lời dẫn, cấp ----
head, rows = table(PEARL)
C_P, C_CAT = col(head, 'Phân loại chi tiết'), col(head, 'Phân loại:')
C_SMALL, C_LARGE, C_DESC, C_LV = col(head, 'Hiện hình nhỏ'), col(head, 'Hiện hình lớn'), col(head, 'Thuyết minh'), col(head, 'Cấp')
pearls = []
for c in rows:
    if len(c) <= C_LV or num(c[C_P]) is None or num(c[C_LV]) is None: continue
    lv = int(num(c[C_LV]))
    if lv < 1 or lv > LV: continue
    pearls.append(dict(p=int(num(c[C_P])), name=c[0].strip(), main=int(num(c[8]) or 0), group=int(num(c[9]) or 0), wild=False,
                       cat=int(num(c[C_CAT]) or 0), small=c[C_SMALL].strip(), large=c[C_LARGE].strip(), desc=c[C_DESC].strip(), lv=lv))
have = {p['p'] for p in pearls}

# ---- dòng: mã, loại hiệu ứng, kiểu sự kiện (0 thường, 5 khi đánh trúng), chữ, trị từng cấp 1–7 (dòng chính một số; dòng phụ "a;b") ----
head, rows = table(ATTR)
attrs = []
for c in rows:
    if num(c[0]) is None or len(c) < 4 + 3 * LV: continue
    # dòng sự kiện hạ địch (25, 26: "state_npc_event_2_magic|state_npc_event_2_magic|state_none") ghi "mã|mã|trị", chữ dùng /v3:
    # trị là phần cuối
    vals = [c[4 + 3 * i].strip().split('|')[-1] for i in range(LV)]
    prob = [num(c[5 + 3 * i]) or 0 for i in range(LV)]
    tim = [num(c[6 + 3 * i]) or 0 for i in range(LV)]
    sub = any(';' in v for v in vals)
    if sub:
        a, b = (float(x) for x in vals[0].split(';')[:2])
        vals = None
    else:
        vals = [num(v) or 0 for v in vals]; a = b = 0
    attrs.append(dict(id=int(num(c[0])), magic=c[1].strip(), evt=int(num(c[2]) or 0), desc=c[3].strip(), vals=vals, a=a, b=b,
                      prob=prob, time=tim))

# ---- nhóm dòng phụ: nhóm, dòng, trọng số xuất hiện, trọng số được tôi luyện ----
head, rows = table(GROUP)
groups = [(int(num(c[0])), int(num(c[1])), int(num(c[2]) or 0), int(num(c[3]) or 0)) for c in rows if num(c[0]) is not None and num(c[1]) is not None]

# ---- giám định: cấp, phân loại chi tiết, loại, trọng số ----
head, rows = table(IDENT)
ident = [(int(num(c[0])), int(num(c[5])), int(num(c[2])), int(num(c[6]) or 0)) for c in rows if num(c[0]) is not None and num(c[5]) is not None]
ident = [x for x in ident if 1 <= x[0] <= LV and x[1] in have]

# ---- tôi luyện: lần thứ n, theo cấp 1–7 (tiền, bột, tỉ lệ phần vạn); số lần tối đa theo cấp ----
head, rows = table(QUENCH)
quench = []
for c in rows:
    if num(c[0]) is None: continue
    n = int(num(c[0])); row = []
    for lv in range(LV):
        money, need, rate = c[1 + 3 * lv], c[2 + 3 * lv], c[3 + 3 * lv]
        dust = int(need.split(';')[3]) if need.count(';') >= 3 else 0
        row.append((num(money) or 0, dust, num(rate) or 0))
    quench.append((n, row))
head, rows = table(QMAX)
qmax = {int(num(c[0])): int(num(c[1])) for c in rows if num(c[0]) is not None}
head, rows = table(DISASM)
disasm = {}
for c in rows:
    if num(c[0]) is None: continue
    if int(num(c[0])) == 0: disasm[int(num(c[1]))] = int(num(c[2]))

# ---- bộ: mã, tên, thứ tự loại ở 7 ô, cấp bộ, dòng 1, 2 (mã item_attribute, cấp dòng) ----
ihead, irows = table(IA)
I_T = [col(ihead, 'Loại hình thuộc tính %d' % k) for k in (1, 2, 3)]
I_V = [col(ihead, 'Trị số thuộc tính %d' % k) for k in (1, 2, 3)]
I_D = col(ihead, 'Miêu tả')
ia = {c[0].strip(): c for c in irows if c and c[0].strip().isdigit()}
head, rows = table(SUIT)
S_ROUTE = [(i, int(h[len('AttrID3_'):])) for i, h in enumerate(head) if h.startswith('AttrID3_')]
suits = []
for c in rows:
    if num(c[0]) is None or num(c[3]) is None: continue
    lv = int(num(c[3]))
    if lv < 1 or lv > LV: continue
    perm = [int(x) for x in c[2].split(',') if x.strip()]
    lines = []
    # dòng chung (AttrID1, AttrID2) và dòng riêng từng lưu phái (AttrID3_<mã lưu phái JX2>, chỉ bộ cấp cao có)
    for k, route in [(5, 0), (7, 0)] + S_ROUTE:
        if k + 1 >= len(c): continue
        aid, alv = c[k].strip(), num(c[k + 1])
        r = ia.get(aid)
        if not r or alv is None: continue
        # một dòng bộ có tới 3 thuộc tính (Vị Ương: Sức mạnh và Gân cốt cùng một mã item_attribute)
        for ti, vi in zip(I_T, I_V):
            m = r[ti].strip() if ti < len(r) else ''
            # bỏ ô loại hiệu ứng trống hay lệch cột (một hàng của Túy Điệp ghi số vào cột loại)
            if not m or not m[0].isalpha(): continue
            ab = (r[vi] if vi < len(r) else '').split(';')
            a = float(ab[0]) if ab and ab[0].strip() else 0; b = float(ab[1]) if len(ab) > 1 and ab[1].strip() else 0
            lines.append((m, a, b, int(alv), r[I_D].strip() if I_D < len(r) else '', route))
    suits.append(dict(id=int(num(c[0])), name=c[1].strip(), perm=perm, lv=lv, lines=lines))

# ---- chiêu theo cột của settings/skill/skills.txt (chiêu có lưu phái): Style1 8 hỗ trợ tấn công, 10 hỗ trợ phòng thủ (dòng kéo dài hỗ trợ
# của người thi triển cộng vào thời gian, engine SO2GameSvrD); Type 0 là chiêu được tấn công phạm vi (state_spatter chỉ chạy với Type 0) ----
sk_lines = open(os.path.join(SERVER, 'settings', 'skill', 'skills.txt'), 'rb').read().split(b'\n')
sk_head = sk_lines[0].rstrip(b'\r').decode('ascii', 'replace').split('\t')
K_ID, K_ROUTE, K_TYPE, K_STYLE, K_RETR = (sk_head.index(h) for h in ('ID', 'Route', 'Type', 'Style1', 'Retrusive'))
assist_atk, assist_def, spatter, retrusive = [], [], [], []
for ln in sk_lines[1:]:
    c = ln.rstrip(b'\r').split(b'\t')
    if len(c) <= max(K_ID, K_ROUTE, K_TYPE, K_STYLE, K_RETR) or num(c[K_ID].decode('ascii', 'replace')) is None: continue
    route = num(c[K_ROUTE].decode('ascii', 'replace'))
    sid = int(num(c[K_ID].decode('ascii')))
    # cột Retrusive (thọ thương khi trúng đòn): chiêu có lưu phái và đòn thường 1–17
    if c[K_RETR].strip() not in (b'', b'0') and ((route and route > 0) or sid <= 17): retrusive.append(sid)
    if not route or route <= 0: continue
    ty, st = c[K_TYPE].strip(), c[K_STYLE].strip()
    if st == b'8': assist_atk.append(sid)
    elif st == b'10': assist_def.append(sid)
    if ty == b'0': spatter.append(sid)

out = ['// TỆP SINH, đừng sửa tay: python3 -I Tools/Jx2Gen/gen_left_pearl.py (bảng server JX2 left_pearl, item_attribute). Trị số thô, gấp 10 lần',
       '// số hiện; luật đổi sang chỉ số game ở ThuongHai.cs (docs/thiet-ke/thuong-hai-chau.md)',
       'namespace LacKiem.Data', '{', '    public static partial class ThuongHai', '    {']
out.append('        /// <summary>Châu (bảng left_pearl.txt): phân loại chi tiết, tên, loại 1–20, cấp, dòng chính, nhóm dòng phụ, Vạn Tượng, tranh nhỏ, lớn, lời dẫn</summary>')
out.append('        public static readonly LpPearl[] PEARLS =\n        {')
for p in sorted(pearls, key=lambda x: x['p']):
    out.append('            new LpPearl(%d, %s, %d, %d, %d, %d, %s, %s, %s, %s),' % (p['p'], q(p['name']), p['cat'], p['lv'], p['main'], p['group'],
                                                                            'true' if p['wild'] else 'false', q(p['small']), q(p['large']), q(p['desc'])))
out.append('        };')
out.append('        /// <summary>Dòng (left_pearl_attr.txt): mã, loại hiệu ứng, kiểu sự kiện (0 thường, 5 khi đánh trúng), chữ; dòng chính có trị từng cấp,')
out.append('        /// dòng phụ có trị khởi đầu A và mức tăng mỗi lần tôi luyện B; xác suất, thời gian (giây × 18) của dòng kích hoạt</summary>')
out.append('        public static readonly LpAttr[] ATTRS =\n        {')
for a in sorted(attrs, key=lambda x: x['id']):
    vals = 'null' if a['vals'] is None else 'new double[] { %s }' % ', '.join(fmt(v) for v in a['vals'])
    out.append('            new LpAttr(%d, %s, %d, %s, %s, %s, %s, new double[] { %s }, new double[] { %s }),' % (
        a['id'], q(a['magic']), a['evt'], q(a['desc']), vals, fmt(a['a']), fmt(a['b']), ', '.join(fmt(v) for v in a['prob']), ', '.join(fmt(v) for v in a['time'])))
out.append('        };')
out.append('        /// <summary>Nhóm dòng phụ (left_pearl_attr_group.txt): nhóm, dòng, trọng số xuất hiện, trọng số được tôi luyện</summary>')
out.append('        public static readonly LpGroupLine[] GROUPS =\n        {')
for g in groups:
    out.append('            new LpGroupLine(%d, %d, %d, %d),' % g)
out.append('        };')
out.append('        /// <summary>Giám định (left_pearl_identify.txt): cấp viên chưa giám định, châu ra (phân loại chi tiết), loại, trọng số</summary>')
out.append('        public static readonly LpIdentify[] IDENTIFY =\n        {')
for x in ident:
    out.append('            new LpIdentify(%d, %d, %d, %d),' % x)
out.append('        };')
out.append('        /// <summary>Tôi luyện (left_pearl_quench.txt): QUENCH[lần − 1, cấp − 1] = (tiền theo bảng, Bột Trân Châu, tỉ lệ phần vạn)</summary>')
nq = max(n for n, _ in quench)
out.append('        public static readonly double[,,] QUENCH = new double[%d, %d, 3]\n        {' % (nq, LV))
for n, row in sorted(quench):
    out.append('            { %s },' % ', '.join('{ %s, %s, %s }' % (fmt(m), fmt(d), fmt(r)) for m, d, r in row))
out.append('        };')
out.append('        /// <summary>Số lần tôi luyện tối đa theo cấp 1–7 (left_pearl_quenchmaxnum.txt)</summary>')
out.append('        public static readonly int[] QUENCH_MAX = { %s };' % ', '.join(str(qmax.get(lv, 0)) for lv in range(1, LV + 1)))
out.append('        /// <summary>Bột Trân Châu khi tách châu cấp 1–7 (left_pearl_disassembly.txt; số lần tôi luyện không đổi số bột)</summary>')
out.append('        public static readonly int[] DISASM = { %s };' % ', '.join(str(disasm.get(lv, 0)) for lv in range(1, LV + 1)))
out.append('        /// <summary>Bộ châu (left_pearl_suit.txt, dòng ở item_attribute.txt): mã, tên, loại châu theo ô 1–7, cấp bộ, các dòng (loại hiệu ứng, a, b, cấp dòng, chữ, mã lưu phái JX2 nếu là dòng riêng)</summary>')
out.append('        public static readonly LpSuit[] SUITS =\n        {')
for s in suits:
    lines = ', '.join('new LpSuitLine(%s, %s, %s, %d, %s%s)' % (q(m), fmt(a), fmt(b), lv, q(d), ', %d' % rt if rt else '') for m, a, b, lv, d, rt in s['lines'])
    out.append('            new LpSuit(%d, %s, new[] { %s }, %d, new[] { %s }),' % (s['id'], q(s['name']), ', '.join(str(x) for x in s['perm']), s['lv'], lines))
out.append('        };')
out.append('        /// <summary>Mã chiêu JX2 (chiêu game "jx" + mã) có lưu phái theo skills.txt: Style1 8 là hỗ trợ tấn công, 10 là hỗ trợ phòng thủ, Type 0 là chiêu được tấn công phạm vi</summary>')
out.append('        public static readonly int[] ASSIST_ATK = { %s };' % ', '.join(str(x) for x in sorted(assist_atk)))
out.append('        public static readonly int[] ASSIST_DEF = { %s };' % ', '.join(str(x) for x in sorted(assist_def)))
out.append('        public static readonly int[] SPATTER_SKILLS = { %s };' % ', '.join(str(x) for x in sorted(spatter)))
out.append('        /// <summary>Mã chiêu JX2 có cột Retrusive khác 0 của skills.txt (chiêu có lưu phái và đòn thường 1–17): trúng đòn có thể thọ thương (Game.Hurt)</summary>')
out.append('        public static readonly int[] RETRUSIVE_SKILLS = { %s };' % ', '.join(str(x) for x in sorted(retrusive)))
out += ['    }', '}', '']
open(OUT, 'w', encoding='utf-8').write(atk_pct('\n'.join(out)))
print('châu %d (Vạn Tượng %d), dòng %d, nhóm %d, giám định %d, tôi luyện %d lần, bộ %d dòng (%d bộ), chiêu hỗ trợ %d + %d, phạm vi %d, thọ thương %d' % (
    len(pearls), sum(1 for p in pearls if p['wild']), len(attrs), len(groups), len(ident), nq, len(suits), len({s['id'] for s in suits}),
    len(assist_atk), len(assist_def), len(spatter), len(retrusive)))


# ---------------- atlas icon (Jx2Data/pearl-icons.png) ----------------
ICON, ICON_COLS = 80, 8
# chữ Hán đầu tên tranh theo loại 1–20 (thứ tự loại của left_pearl.txt: Nhật, Nguyệt, Tinh, Thần, Thiên, Địa, Sơn, Hải, Phong, Vụ, Xuân, Hạ,
# Thu, Đông, Thủy, Thạch, Vân, Vũ, Tuyết, Sương)
CAT_HAN = '日月星辰天地山海风雾春夏秋冬水石云雨雪霜'
ATLAS = os.path.join(REPO, 'Jx2Data', 'pearl-icons.png')


def atlas():
    from PIL import Image
    from jxpak import Packs
    from spr import Spr
    P = Packs()
    cells = [(i, r'\image\item\canghaiyizhu\%s%da0.spr' % (CAT_HAN[i // LV], i % LV + 1)) for i in range(20 * LV)]
    cells += [(140 + k, r'\image\item\canghaiyizhu\珍珠%da0.spr' % (k + 1)) for k in range(LV)]
    cells += [(147, r'\image\item\canghaiyizhu\珍珠粉末a0.spr'), (148, r'\image\item\other\翡翠玉匣.spr')]
    rows = (max(i for i, _ in cells) + ICON_COLS) // ICON_COLS
    img = Image.new('RGBA', (ICON_COLS * ICON, rows * ICON))
    for i, path in cells:
        f = P.find(path)
        if not f:
            sys.exit('thiếu tranh %s (ô %d)' % (path, i))
        im = Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA')
        if im.size != (ICON, ICON):
            im.thumbnail((ICON, ICON), Image.LANCZOS)
        img.paste(im, (i % ICON_COLS * ICON + (ICON - im.width) // 2, i // ICON_COLS * ICON + (ICON - im.height) // 2))
    os.makedirs(os.path.dirname(ATLAS), exist_ok=True)
    img.save(ATLAS, optimize=True)
    print('atlas %d icon: %s (%dx%d)' % (len(cells), os.path.relpath(ATLAS, REPO), img.width, img.height))


atlas()
