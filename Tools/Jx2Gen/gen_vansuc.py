# Sinh dữ liệu Văn Sức (纹饰, trang bị ngũ hành JX2, docs/thiet-ke/van-suc.md) cho game:
#   Assets/Game/Core/Data/VanSucData.cs   món Văn Sức (mã mẫu, ô, tên, lời dẫn, cấp món, hệ, mã bộ), ba nhóm dòng của script tạo món
#                                         (tỉ trọng theo phần mũ, áo, quần, trang sức; mã dòng theo cấp món 1–4), hiệu ứng của các mã dòng,
#                                         bộ năm món, bảng cường hóa +0…+15, bảng phẩm chất, khắc bản (để vòng C dùng), bảng chế
#                                         khắc bản cấp 3 từ bốn Văn Sức cùng ô (vòng E3), bảng tách Văn Sức và phần hoàn trả theo cấp
#                                         cường hóa (vòng F2), dòng kích hoạt khi đánh trúng, bị đánh trúng (vòng F3)
# Tệp này lên git để lõi game chạy được cả khi máy không có Jx2Data; tên, icon của món vẫn có trong mẫu Jx2Data/items.tsv (gen_items.py).
# Nguồn: bảng và script RỜI của server JX2 offline (extract/server, không dùng pak_settings_s): settings/item/armory.txt,
# item_attribute.txt, suit_attribute.txt, enhance/armory_level.txt, enhance/armory_quality.txt, enhance/cut_block_level.txt,
# equip_recycle.txt, equip_recycle_enhance.txt, settings/skill/special_state_config.txt và
# script/isolate/functions/armory/item/armory_head.lua (g_tMagicAttribute, g_tItem, g_tItem_NB, g_tArmory). Chữ trong bảng giải mã từng ô
# (TCVN3 hay GBK) bằng tools/rules/common.py của jx2-assets; script đọc bytes, bỏ chú thích "--" rồi giải mã từng dòng.
# Chạy: python3 -I Tools/Jx2Gen/gen_vansuc.py [thư mục server] [thư mục jx2-assets]
import os
import re
import sys

SRV = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
ROOT = sys.argv[2] if len(sys.argv) > 2 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'VanSucData.cs')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'rules'))
from common import rows, smart  # noqa: E402
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from linename import atk_pct  # noqa: E402

ITEM = os.path.join(SRV, 'settings', 'item')
HEAD = os.path.join(SRV, 'script', 'isolate', 'functions', 'armory', 'item', 'armory_head.lua')
# detail JX2 → ô của game (ngọc bội 117 chung ô trang sức với 115: mặc vào ô trang sức nào trống trước)
SLOT = {116: 'vs_mu', 113: 'vs_ao', 114: 'vs_quan', 115: 'vs_tsuc', 117: 'vs_tsuc'}
ELEM = {1: 'kim', 2: 'moc', 3: 'thuy', 4: 'hoa', 5: 'tho'}


def clean(s):
    return (s or '').replace('\t', ' ').replace('\n', ' ').replace('\r', ' ').strip()


def cap(s):
    # chữ hoa có dấu mất khi giải mã TCVN3 ("ám Kim Thiên Văn", "Khắc Bản Vỡ Cấp 1 (áo)"): viết hoa chữ đầu và chữ ngay sau "("
    s = clean(s)
    s = s[:1].upper() + s[1:]
    return re.sub(r'\((\w)', lambda m: '(' + m.group(1).upper(), s)


def q(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def fnum(x):
    return str(int(x)) if float(x).is_integer() else repr(float(x))


def num(s):
    s = (s or '').strip()
    return int(s) if re.fullmatch(r'-?\d+', s) else 0


# ---------- Script armory_head.lua: bộ đọc bảng Lua tối giản (chỉ hàm tạo bảng, chuỗi, số, tên) ----------

def lua_text(path):
    out = []
    for ln in open(path, 'rb').read().replace(b'\r\n', b'\n').split(b'\n'):
        i = ln.find(b'--')
        if i >= 0: ln = ln[:i]
        out.append(smart(ln)[0])
    return '\n'.join(out)


TOK = re.compile(r'\s*(?:(\d+(?:\.\d+)?)|"((?:[^"\\]|\\.)*)"|([A-Za-z_]\w*)|(.))', re.S)


def tokens(s):
    for m in TOK.finditer(s):
        if m.group(1) is not None: yield ('num', float(m.group(1)) if '.' in m.group(1) else int(m.group(1)))
        elif m.group(2) is not None: yield ('str', m.group(2))
        elif m.group(3) is not None: yield ('id', m.group(3))
        elif m.group(4) is not None and not m.group(4).isspace(): yield ('op', m.group(4))


def parse_table(toks, i):
    """toks[i] là '{': trả (bảng, chỉ số sau '}'); bảng là dict, khóa vị trí đếm từ 1 như Lua"""
    assert toks[i] == ('op', '{'), toks[i]
    i += 1; t = {}; pos = 1
    while toks[i] != ('op', '}'):
        if toks[i] == ('op', '['):
            k, i = parse_value(toks, i + 1); assert toks[i] == ('op', ']'); assert toks[i + 1] == ('op', '='); v, i = parse_value(toks, i + 2); t[k] = v
        elif toks[i][0] == 'id' and toks[i + 1] == ('op', '='):
            k = toks[i][1]; v, i = parse_value(toks, i + 2); t[k] = v
        else:
            v, i = parse_value(toks, i); t[pos] = v; pos += 1
        if toks[i] in (('op', ','), ('op', ';')): i += 1
    return t, i + 1


def parse_value(toks, i):
    k, v = toks[i]
    if (k, v) == ('op', '{'): return parse_table(toks, i)
    if (k, v) == ('op', '-') and toks[i + 1][0] == 'num': return -toks[i + 1][1], i + 2
    if k in ('num', 'str', 'id'): return v, i + 1
    raise ValueError('không đọc được %r ở %d' % (toks[i], i))


def lua_global(text, name):
    m = re.search(r'^%s\s*=\s*\{' % re.escape(name), text, re.M)
    toks = list(tokens(text[m.end() - 1:]))
    return parse_table(toks, 0)[0]


def arr(t):
    return [t[k] for k in sorted(k for k in t if isinstance(k, int))]


lua = lua_text(HEAD)
magic = lua_global(lua, 'g_tMagicAttribute')
part_index = {int(k): int(v) for k, v in magic['tPartIndex'].items()}
# Ba nhóm dòng: mỗi lựa chọn {4 tỉ trọng mũ/áo/quần/trang sức, {mô tả, {mã cấp 1, cấp dòng}, {cấp 2}, {cấp 3}, {cấp 4}}}
lines = []
for zone in sorted(magic['tMagicInfo']):
    for no in sorted(magic['tMagicInfo'][zone]):
        o = magic['tMagicInfo'][zone][no]; w = [int(x) for x in arr(o)[:4]]; info = arr(o)[4]; info = arr(info)
        desc = clean(info[0]); per = [arr(x) for x in info[1:]]
        lines.append(dict(zone=zone, no=no, w=w, desc=desc, ids=[str(int(p[0])) for p in per], lvs=[int(p[1]) for p in per]))

# Khắc bản: g_tItem (Vỡ, hệ và dòng ngẫu nhiên) và g_tItem_NB (Linh Hoạt, Hoàn Mỹ: chọn hệ, từng dòng; cấp 4 chọn bộ)
plates = []
for p, o in sorted(lua_global(lua, 'g_tItem').items()):
    a = arr(o)
    plates.append(dict(g=a[1], d=a[2], p=a[3], name=cap(a[0]), det=a[4], lvl=a[5], kind='vo', q=0, lines=None, suits=None))
for p, o in sorted(lua_global(lua, 'g_tItem_NB').items()):
    a = arr(o); nm = cap(a[0])
    kind = 'linhhoat' if 'Linh Hoạt' in nm else 'hoanmy' if 'Hoàn Mỹ' in nm else 'vo'
    plates.append(dict(g=a[1], d=a[2], p=a[3], name=nm, det=a[8], lvl=a[4], kind=kind, q=a[6], plus=a[5],
                       lines=[[int(x) for x in arr(z)] for z in arr(a[7])], suits=[int(x) for x in arr(a[9])] if len(a) > 9 else None))

# g_tArmory: danh sách món theo ô, cấp (cấp 4 thêm tầng bộ) mà khắc bản rút ra; chỉ dùng để kiểm bảng món
script_pieces = set()


def walk(v):
    # lá là {tỉ trọng, {tên, genre, detail, particular, ...}}; cấp 4 có thêm tầng bộ (1 Long Văn, 2 Phượng Văn)
    a = arr(v)
    if len(a) >= 2 and isinstance(a[1], dict) and arr(a[1]) and isinstance(arr(a[1])[0], str):
        info = arr(a[1]); script_pieces.add('%d_%d' % (int(info[2]), int(info[3]))); return
    for x in v.values():
        if isinstance(x, dict): walk(x)


walk(lua_global(lua, 'g_tArmory'))

# ---------- Bảng món armory.txt ----------
tab = rows(os.path.join(ITEM, 'armory.txt'))
head = tab[0]
C_NAME, C_DET, C_PART, C_ELEM, C_SUIT, C_DESC, C_LVL, C_TRADE = 0, 2, 3, 6, 13, 20, 24, 25
assert head[C_LVL] == 'Cấp' and head[C_SUIT] == 'Số trang bị' and head[C_ELEM] == 'Ngũ hành', head
pieces = []
for c in tab[1:]:
    if not c[C_PART].strip().isdigit(): continue
    det = int(c[C_DET])
    pieces.append(dict(id='%d_%s' % (det, c[C_PART].strip()), slot=SLOT[det], det=det, name=cap(c[C_NAME]), desc=cap(c[C_DESC]),
                       lvl=num(c[C_LVL]), elem=ELEM[num(c[C_ELEM])], suit=num(c[C_SUIT]), trade=num(c[C_TRADE])))
miss = sorted(script_pieces - {p['id'] for p in pieces})
assert not miss, 'g_tArmory có món không có trong armory.txt: %s' % miss

# ---------- Dòng thuộc tính (item_attribute.txt) và bộ (suit_attribute.txt) ----------
st = rows(os.path.join(ITEM, 'suit_attribute.txt'))
suits = []
need_suit = {p['suit'] for p in pieces if p['suit']}
for c in st[1:]:
    if num(c[0]) not in need_suit: continue
    ids = []; lvs = []
    for k in range(8):
        a = c[2 + 2 * k].strip() if len(c) > 2 + 2 * k else ''
        if a and a != '0': ids.append(a); lvs.append(max(1, num(c[3 + 2 * k])))
    suits.append(dict(id=num(c[0]), name=cap(c[1]), ids=ids, lvs=lvs))
assert {s['id'] for s in suits} == need_suit, 'thiếu bộ trong suit_attribute.txt'

need_attr = set(i for l in lines for i in l['ids']) | set(i for s in suits for i in s['ids'])
at = rows(os.path.join(ITEM, 'item_attribute.txt'))
attrs = {}
for c in at[1:]:
    if c[0] not in need_attr: continue
    effs = []
    for trig, mg, val in ((9, 10, 11), (13, 14, 15), (17, 18, 19)):
        m = c[mg].strip() if len(c) > mg else ''
        if not m: continue
        v = (c[val] if len(c) > val else '0').split(';') + ['0']
        effs.append((m, float(v[0] or 0), float(v[1] or 0), num(c[trig])))
    attrs[c[0]] = dict(desc=clean(c[20]).replace('<enter>', ', '), effs=effs)
miss = sorted(need_attr - set(attrs))
assert not miss, 'item_attribute.txt thiếu mã dòng: %s' % miss

# ---------- Cường hóa (armory_level.txt) và phẩm chất (armory_quality.txt) ----------
lv = rows(os.path.join(ITEM, 'enhance', 'armory_level.txt'))
lh = lv[0]; L = {k: lh.index(k) for k in lh}
enhance = []
for c in lv[1:]:
    enhance.append(dict(lv=num(c[L['EnhanceLevel']]), rate=num(c[L['SuccessProbability']]), luukim=num(c[L['Stuff_1_Count']]) if num(c[L['Stuff_1_Need']]) else 0,
                        stone=num(c[L['Stuff_3_Count']]) if num(c[L['Stuff_3_Need']]) else 0, need=num(c[L['Stuff_3_Need']]),
                        fast=[num(c[L['Fastness_%d' % k]]) for k in range(1, 7)],
                        f1=num(c[L['Fail_1_Level']]), k1=num(c[L['Fail_1_Item']]), f2=num(c[L['Fail_2_Level']]), k2=num(c[L['Fail_2_Item']]),
                        confirm=num(c[L['NeedConfirm']])))
assert [e['lv'] for e in enhance] == list(range(16)), 'bảng cường hóa phải đủ +0…+15'
ql = rows(os.path.join(ITEM, 'enhance', 'armory_quality.txt'))
qh = ql[0]
quality = [(num(c[qh.index('ProbabilityAdd')]), num(c[qh.index('AttributeLevelAdd')])) for c in ql[1:]]
assert len(quality) == 4

# ---------- Chế khắc bản (enhance/cut_block_level.txt): món chính và ba nguyên liệu cùng detail ra một khắc bản cấp 3 ----------
cb = rows(os.path.join(ITEM, 'enhance', 'cut_block_level.txt'))
CB = {k: i for i, k in enumerate(cb[0])}
cuts = []
for c in cb[1:]:
    gdp = c[CB['Item_GDP']].split(';')
    if gdp[0].strip() != '0': continue  # dòng 0 là dòng mẫu (2;1;-1, không có thưởng)
    det = int(gdp[1]); stuff = 0
    for k in (1, 2, 3):
        if not num(c[CB['Stuff_%d_Need' % k]]): continue
        sg = c[CB['Stuff_%d_GDP' % k]].split(';')
        assert sg[0].strip() == '0' and int(sg[1]) == det, 'nguyên liệu khác ô ở dòng %s' % c[0]
        stuff += num(c[CB['Stuff_%d_Count' % k]])
    aw = [int(x) for x in c[CB['AwardItem']].split(';')]
    assert any((p['g'], p['d'], p['p']) == tuple(aw) for p in plates), 'khắc bản thưởng %s không có trong armory_head.lua' % aw
    cuts.append(dict(det=det, main=num(c[CB['Item_Count']]), stuff=stuff, base=num(c[CB['SuccessProbability']]), add=num(c[CB['ProbabilityAdd']]),
                     award=aw[2], n=num(c[CB['AwardCount']])))
assert sorted(x['det'] for x in cuts) == [113, 114, 115, 116, 117], 'bảng chế khắc bản phải đủ năm ô'

# ---------- Tách Văn Sức (equip_recycle.txt nhóm "Hoa văn", equip_recycle_enhance.txt) ----------
# Cột nD, nP ghi khoảng "a;b"; nhóm không có đạo cụ nhận cố định (gG1 trống), hoàn trả theo cấp cường hóa ở bảng EnhanceType của nhóm
LUU_KIM_GDP, THIEN_VAN_GDP = (2, 1, 31096), (2, 201, 13)
rc = rows(os.path.join(ITEM, 'equip_recycle.txt'))
RC = {k: i for i, k in enumerate(rc[0])}


def span(x):
    a = [int(v) for v in x.split(';')]
    return a[0], a[-1]


recycle = None
for c in rc[1:]:
    if not c[RC['ID']].strip().isdigit() or c[RC['nG']].strip() != '0': continue
    dlo, dhi = span(c[RC['nD']])
    if dlo < 113 or dhi > 117: continue
    assert recycle is None, 'bảng tách có hai nhóm Văn Sức'
    assert not c[RC['gG1']].strip() and not num(c[RC['CoinCost']]) and not num(c[RC['cNum']]), 'nhóm Văn Sức có tiền, tiêu hao hay đạo cụ cố định'
    plo, phi = span(c[RC['nP']])
    recycle = dict(dlo=dlo, dhi=dhi, plo=plo, phi=phi, cfm=num(c[RC['NeedCfm']]), et=num(c[RC['EnhanceType']]))
assert recycle and recycle['dlo'] == 113 and recycle['dhi'] == 117, 'thiếu nhóm Hoa văn trong equip_recycle.txt'
re_ = rows(os.path.join(ITEM, 'equip_recycle_enhance.txt'))
RE = {k: i for i, k in enumerate(re_[0])}
back = {}
for c in re_[1:]:
    if num(c[RE['EnhanceType']]) != recycle['et'] or not c[RE['Enhance']].strip().isdigit(): continue
    got = {}
    for k in (1, 2, 3):
        g = c[RE['gG%d' % k]].strip() if len(c) > RE['gG%d' % k] else ''
        if not g: continue
        gdp = (int(g), int(c[RE['gD%d' % k]]), int(c[RE['gP%d' % k]]))
        assert gdp in (LUU_KIM_GDP, THIEN_VAN_GDP), 'hoàn trả món lạ %s' % (gdp,)
        assert num(c[RE['gBind%d' % k]]) == 1, 'món hoàn trả không khóa'
        got[gdp] = num(c[RE['gNum%d' % k]])
    back[num(c[RE['Enhance']])] = (got.get(LUU_KIM_GDP, 0), got.get(THIEN_VAN_GDP, 0))
assert sorted(back) == list(range(16)), 'bảng hoàn trả phải đủ +0…+15'

# ---------- Dòng kích hoạt (settings/skill/special_state_config.txt) ----------
# Trị của state_be_attacked_2_magic, state_npc_event_2_magic trong item_attribute gấp 10 lần số engine; 16 bit thấp của số engine là
# số dòng trạng thái đặc biệt (16 bit cao tăng theo cấp dòng, cột Enhance của dòng hiệu ứng là 1 nên game không dùng). Dòng trạng thái:
# kiểu sự kiện, thời gian (khung, 18 khung một giây), imme_effect_interval (giãn cách, khung), hiệu ứng điểm công, thủ mọi hệ với trị và
# xác suất (phần trăm) mỗi lần sự kiện xảy ra
ss = rows(os.path.join(SRV, 'settings', 'skill', 'special_state_config.txt'))
SS = {k: i for i, k in enumerate(ss[0])}
state = {num(c[0]): c for c in ss[1:] if c[0].strip().isdigit()}
EVENT = {'be_attacked_2_magic': 'hurt', 'attack_2_magic': 'hit'}
TRIG_MAGIC = ('state_element_all_defend_point_add', 'state_element_all_attack_point_add')
trigs = {}
for k, a in attrs.items():
    for m, x, y, t in a['effs']:
        if not m.endswith('_2_magic'): continue
        v = int(x); assert v % 10 == 0, 'trị kích hoạt %s không chia hết cho 10' % k
        sid = (v // 10) & 0xffff; r = state.get(sid)
        assert r is not None, 'mã dòng %s trỏ tới trạng thái %d không có' % (k, sid)
        ev = EVENT.get(r[SS['EventType']].strip())
        if ev is None: continue
        cd = 0; eff = None
        for n in range(3):
            at = r[SS['Attribute_%d' % n]].strip() if len(r) > SS['Attribute_%d' % n] else ''
            if at == 'imme_effect_interval': cd = num(r[SS['Value_%d' % n]])
            elif at in TRIG_MAGIC:
                assert num(r[SS['Enhance_%d' % n]]) == 1, 'trạng thái %d: hiệu ứng có Enhance khác 1' % sid
                eff = (at, num(r[SS['Value_%d' % n]]), num(r[SS['Probability_%d' % n]]))
        if eff is None: continue
        trigs[k] = dict(sid=sid, on=ev, magic=eff[0], v=eff[1], prob=eff[2], time=num(r[SS['Time']]), cd=cd)
assert len(trigs) == 8, 'Văn Sức có 8 mã dòng kích hoạt (2.23, 2.24 ở cấp món 1–4), thấy %d' % len(trigs)

# ---------- Ghi C# ----------
with open(OUT, 'w', encoding='utf-8') as fh:
    w = lambda s: fh.write(atk_pct(s))
    w('// Sinh bởi Tools/Jx2Gen/gen_vansuc.py, đừng sửa tay. Nguồn: bảng armory, item_attribute, suit_attribute, armory_level, armory_quality,\n')
    w('// cut_block_level, equip_recycle, equip_recycle_enhance, special_state_config và script armory_head.lua của server JX2 offline\n')
    w('// (docs/thiet-ke/van-suc.md).\n')
    w('using System.Collections.Generic;\n\nnamespace LacKiem.Data\n{\n    public static partial class VanSuc\n    {\n')
    w('        /// <summary>Món Văn Sức (armory.txt): mã mẫu, ô, detail, tên, lời dẫn, cấp món 1–6, hệ, mã bộ (0 là không thuộc bộ)</summary>\n')
    w('        public static readonly VsPiece[] PIECES =\n        {\n')
    for p in pieces:
        w('            new VsPiece(%s, %s, %d, %s, %s, %d, %s, %d),\n' % (q(p['id']), q(p['slot']), p['det'], q(p['name']), q(p['desc']), p['lvl'], q(p['elem']), p['suit']))
    w('        };\n')
    w('        /// <summary>Phần của món theo detail (g_tMagicAttribute.tPartIndex): 1 mũ, 2 áo, 3 quần, 4 trang sức; chọn cột tỉ trọng của dòng</summary>\n')
    w('        public static readonly Dictionary<int, int> PART = new Dictionary<int, int> { %s };\n' % ', '.join('[%d] = %d' % kv for kv in sorted(part_index.items())))
    w('        /// <summary>Ba nhóm dòng (g_tMagicAttribute.tMagicInfo): nhóm, thứ tự, tỉ trọng mũ/áo/quần/trang sức, mô tả, mã dòng và cấp dòng gốc theo cấp món 1–4</summary>\n')
    w('        public static readonly VsLine[] LINES =\n        {\n')
    for l in lines:
        w('            new VsLine(%d, %d, new[] { %s }, %s, new[] { %s }, new[] { %s }),\n' % (l['zone'], l['no'], ', '.join(map(str, l['w'])), q(l['desc']),
                                                                                         ', '.join(q(i) for i in l['ids']), ', '.join(map(str, l['lvs']))))
    w('        };\n')
    w('        /// <summary>Hiệu ứng của các mã dòng mà Văn Sức dùng (item_attribute.txt): mô tả, tới 3 hiệu ứng (loại, a, b, điều kiện phát sinh); trị ở cấp n là a + (n − 1)·b</summary>\n')
    w('        public static readonly Dictionary<string, VsAttr> ATTRS = new Dictionary<string, VsAttr>\n        {\n')
    for k in sorted(attrs, key=int):
        a = attrs[k]
        w('            [%s] = new VsAttr(%s, %s),\n' % (q(k), q(a['desc']), ', '.join('new VsEff(%s, %s, %s, %d)' % (q(m), fnum(x), fnum(y), t) for m, x, y, t in a['effs'])))
    w('        };\n')
    w('        /// <summary>Bộ năm món (suit_attribute.txt): mã bộ, tên, mã dòng thưởng và cấp dòng</summary>\n')
    w('        public static readonly VsSuit[] SUITS =\n        {\n')
    for s in suits:
        w('            new VsSuit(%d, %s, new[] { %s }, new[] { %s }),\n' % (s['id'], q(s['name']), ', '.join(q(i) for i in s['ids']), ', '.join(map(str, s['lvs']))))
    w('        };\n')
    w('        /// <summary>\n        /// Cường hóa (armory_level.txt), chỉ số là cấp cường hóa +0…+15: tỉ lệ thành công (%), số Lưu Kim, số Thiên Văn Thạch, đá (0 không cần,\n')
    w('        /// 1 nên có, 2 tùy chọn), kháng hệ của món theo cấp món 1–6, hỏng không đá (cấp về, giữ món), hỏng có đá (cấp về, giữ món), phải\n')
    w('        /// xác nhận khi không dùng đủ đá (NeedConfirm)\n        /// </summary>\n')
    w('        public static readonly VsEnhance[] ENHANCE =\n        {\n')
    for e in enhance:
        w('            new VsEnhance(%d, %d, %d, %d, %d, new double[] { %s }, %d, %s, %d, %s%s),\n' % (e['lv'], e['rate'], e['luukim'], e['stone'], e['need'], ', '.join(map(str, e['fast'])),
                                                                                         e['f1'], 'true' if e['k1'] else 'false', e['f2'], 'true' if e['k2'] else 'false',
                                                                                         ', true' if e['confirm'] else ''))
    w('        };\n')
    w('        /// <summary>Phẩm chất 0–3 (armory_quality.txt): xác suất cộng thêm mỗi món góp khi nâng phẩm chất (%), cấp dòng cộng thêm</summary>\n')
    w('        public static readonly double[] QUALITY_PROB = { %s };\n' % ', '.join(str(x) for x, _ in quality))
    w('        public static readonly int[] QUALITY_LV = { %s };\n' % ', '.join(str(y) for _, y in quality))
    w('        /// <summary>\n        /// Khắc bản (g_tItem, g_tItem_NB): mã vật phẩm g, d, p, tên, detail ô, cấp món, loại (vo ngẫu nhiên; linhhoat, hoanmy chọn hệ và dòng),\n')
    w('        /// phẩm chất ra, cấp cường hóa ra, các lựa chọn của ba nhóm dòng (null là rút theo tỉ trọng), các bộ được chọn (cấp 4)\n        /// </summary>\n')
    w('        public static readonly VsPlate[] PLATES =\n        {\n')
    for p in plates:
        ls = 'null' if p['lines'] is None else 'new[] { %s }' % ', '.join('new[] { %s }' % ', '.join(map(str, z)) for z in p['lines'])
        ss = 'null' if not p['suits'] else 'new[] { %s }' % ', '.join(map(str, p['suits']))
        w('            new VsPlate(%d, %d, %d, %s, %d, %d, %s, %d, %d, %s, %s),\n' % (p['g'], p['d'], p['p'], q(p['name']), p['det'], p['lvl'], q(p['kind']), p['q'], p.get('plus', 0), ls, ss))
    w('        };\n')
    w('        /// <summary>\n        /// Chế khắc bản (enhance/cut_block_level.txt): detail ô, số món chính, số nguyên liệu cùng ô, tỉ lệ gốc (%), tỉ lệ cộng mỗi nguyên liệu\n')
    w('        /// (%), mã P của khắc bản ra (vật phẩm 2/1/P, có trong PLATES), số khắc bản ra\n        /// </summary>\n')
    w('        public static readonly VsCut[] CUTS =\n        {\n')
    for x in cuts:
        w('            new VsCut(%d, %d, %d, %d, %d, %d, %d),\n' % (x['det'], x['main'], x['stuff'], x['base'], x['add'], x['award'], x['n']))
    w('        };\n')
    w('        /// <summary>Tách Văn Sức (equip_recycle.txt nhóm "Hoa văn"): khoảng detail, khoảng particular (cấp món 1–2), phải xác nhận hai lần</summary>\n')
    w('        public static readonly VsRecycle RECYCLE = new VsRecycle(%d, %d, %d, %d, %s);\n' % (recycle['dlo'], recycle['dhi'], recycle['plo'], recycle['phi'],
                                                                                              'true' if recycle['cfm'] else 'false'))
    w('        /// <summary>Hoàn trả khi tách theo cấp cường hóa +0…+15 (equip_recycle_enhance.txt): số Lưu Kim, số Thiên Văn Thạch, đều khóa</summary>\n')
    w('        public static readonly VsBack[] RECYCLE_BACK =\n        {\n')
    for k in range(16):
        w('            new VsBack(%d, %d, %d),\n' % (k, back[k][0], back[k][1]))
    w('        };\n')
    w('        /// <summary>\n        /// Dòng kích hoạt theo mã dòng (special_state_config.txt): số dòng trạng thái, khi nào kích ("hurt" bị đánh trúng, "hit" đánh\n')
    w('        /// trúng), hiệu ứng, trị (điểm), xác suất (%), thời gian (khung), giãn cách (khung)\n        /// </summary>\n')
    w('        public static readonly Dictionary<string, VsTrig> TRIGS = new Dictionary<string, VsTrig>\n        {\n')
    for k in sorted(trigs, key=int):
        t = trigs[k]
        w('            [%s] = new VsTrig(%d, %s, %s, %d, %d, %d, %d),\n' % (q(k), t['sid'], q(t['on']), q(t['magic']), t['v'], t['prob'], t['time'], t['cd']))
    w('        };\n    }\n}\n')

cnt = {}
for p in pieces: cnt[p['lvl']] = cnt.get(p['lvl'], 0) + 1
print('Văn Sức: %d món (theo cấp %s, giao dịch được %d), %d dòng trong 3 nhóm, %d mã dòng, %d bộ, %d khắc bản, %d dòng chế khắc bản, %d dòng kích hoạt -> %s' % (
    len(pieces), dict(sorted(cnt.items())), sum(1 for p in pieces if p['trade'] == 0), len(lines), len(attrs), len(suits), len(plates), len(cuts), len(trigs),
    os.path.relpath(OUT, REPO)))
