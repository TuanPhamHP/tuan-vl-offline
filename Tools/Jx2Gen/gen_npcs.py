#!/usr/bin/env python3
# Sinh dữ liệu quái và NPC gốc JX2 cho game, dùng chung cho mọi map JX2.
# Chạy: python3 -I Tools/Jx2Gen/gen_npcs.py   (từ gốc repo; cần ~/personal/jx2-assets/raw đã bung và catalog/rules/npc/npcs.json)
# Ra:  Assets/Game/Core/Data/Jx2Npcs.cs     MobDef mọi quái có trong NpcSort của các tệp \maps\<đường dẫn>.ini, bảng tra tên tiếng Trung,
#                                           NPC đặt sẵn trong thành (bảng tìm đường của client), loại NPC thành (tên Việt, model, vai)
#      Tools/Jx2Gen/npc_models.tsv          danh sách model cần nhập (Editor/Jx2/Jx2NpcImport.cs đọc), mỗi dòng một model
#
# Nguồn (chỉ đọc như dữ liệu):
#   \maps\<p>.ini [NpcSortN] Name, Level "a,b", Number    quái của map (tên mẫu tiếng Trung)
#   shiina 346017f3 (name → temp)                         \settings\npc\npc_replace_name_old.txt: tên NpcSort → temp tiếng Trung
#   shiina a3cdd0c6 (name → temp)                         \settings\npc\npc_replace_name_new.txt (TCVN3, cùng thứ tự dòng): temp là tên
#                                                         mẫu npcs.txt server. Hai bảng này là cách server nối tên quái của map sang mẫu
#   64d8690e (人物显示类型) và c8f8f9d8 (Npc显示类型)      kiểu hiển thị → thư mục, độ cao tên, tỉ lệ model %, mesh, mtl, ani
#   e18b7ce5 ([map] Ncn, Npos)                            NPC đặt sẵn từng map theo bảng tìm đường, tọa độ ô 32 mps
#   catalog/rules/npc/npcs.json                           mẫu NPC phía server (tên Việt, cấp, hạng boss, AI, tốc chạy, ngũ hành)
#   catalog/rules/npc/npc_wuxing.json                     điểm công, thủ ngũ hành của mẫu server (MobDef.EleAtk, EleDef)
# Đặt quái vào bãi và NPC vào thành là việc của Tools/Jx2Gen/jx2world.py link (đọc các bảng ở đây, sinh Jx2Maps.cs).
#
# Quy ước Id cố định (agent map tham chiếu): quái "jxm_<số dòng mẫu trong npcs.txt server>" (cột row của npcs.json); tên không nối được
# sang mẫu server thì "jxm_x<crc32 tên GBK, 8 hex>". Mẫu của một tên NpcSort lấy theo bảng đổi tên của server (server_template, gỡ trùng
# theo từng map, nên một tên có thể ứng hai mẫu ở hai map: SORTS ghi mẫu theo map, MOB_BY_NAME là mẫu của đa số map). Tên không có trong
# bảng đổi tên thì đoán như cũ: mẫu chiến đấu (kind 0) cùng kiểu hiển thị, hạng hợp với số lượng (bãi đông lấy hạng 0, bãi một hai con lấy
# hạng cao), rồi cấp gần cấp của map nhất. Jx2Sort.Lvl là cấp của mẫu server (cột level), jx2link.py lấy làm cấp bãi.
# Look.Model của model JX2: "jx2:<khóa model>:<tỉ lệ %>" (tỉ lệ là cột 缩放比例, nhân vật chính 60). Look.Scale = độ cao tên / 130
# (độ cao tên của nhân vật chính), kẹp 0,5 đến 1,8: dùng cho bán kính va chạm và hình dự phòng khi máy chưa nhập model.
import sys, os, json, re, zlib, base64, statistics, struct

JX = os.path.expanduser('~/personal/jx2-assets')
sys.path.insert(0, os.path.join(JX, 'tools/map'))
import jxpak  # noqa: E402
from jxmap import tcvn3  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT_CS = os.path.join(ROOT, 'Assets/Game/Core/Data/Jx2Npcs.cs')
OUT_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/npc_models.tsv')
P = jxpak.Packs()

def raw_id(fid):
    f = P.files.get(fid)
    if not f: raise SystemExit('thiếu tệp ' + fid)
    return open(f, 'rb').read()

def table(b):
    return [l.split('\t') for l in b.decode('gb18030', 'replace').replace('\r', '').split('\n') if l]

def ini(b):
    out, sec = {}, None
    for ln in b.decode('gbk', 'replace').splitlines():
        ln = ln.strip()
        if not ln or ln.startswith(';'): continue
        if ln.startswith('['): sec = ln.strip('[]').lower(); out[sec] = {}
        elif '=' in ln and sec is not None:
            k, v = ln.split('=', 1); out[sec][k.strip().lower()] = v.strip()
    return out

def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'

def num(x):
    s = ('%.3f' % x).rstrip('0').rstrip('.')
    return s if s else '0'

# ---------- bảng hiển thị ----------
kinds = {r[0]: r for r in table(raw_id('64d8690e'))[1:] if r and r[0]}
reses = {r[0]: r for r in table(raw_id('c8f8f9d8'))[1:] if r and r[0]}
DISP = {}
for n, r in kinds.items():
    if len(r) < 6 or n not in reses: continue
    m = reses[n]
    if len(m) < 4 or not m[1] or not r[2]: continue
    DISP[n] = {'dir': r[2], 'height': r[4], 'scale': r[5], 'mesh': m[1], 'mtl': m[2], 'ani': m[3]}
TEMP = {r[0]: r[1] for r in table(raw_id('346017f3'))[1:] if len(r) > 1}
SERVER = json.load(open(os.path.join(JX, 'catalog/rules/npc/npcs.json')))['npcs']
# Điểm công, thủ ngũ hành của mẫu server (settings/npc_wuxing.txt, khóa theo tên mẫu cột 0 của npcs.txt), thứ tự Attrs.ELEMS
WX_COLS = (('Công-Kim', 'Công-Mộc', 'Công-Thủy', 'Công-Hỏa', 'Công-Thổ'), ('Phòng-Kim', 'Phòng-Mộc', 'Phòng-Thủy', 'Phòng-Hỏa', 'Phòng-Thổ'))
WUXING = {r['Tên mô phỏng']: r for r in json.load(open(os.path.join(JX, 'catalog/rules/npc/npc_wuxing.json')))['rows']}
def wuxing(s):
    r = WUXING.get(s['name']) if s else None
    if not r: return None, None
    v = [[float(r.get(c) or 0) for c in cols] for cols in WX_COLS]
    return tuple(x if any(x) else None for x in v)
# Bạo kích, Phá Địch, Vô Cụ của mẫu server (docs/thiet-ke/thuong-hai-chau.md mục 7): cột Bạo kích, Bạo thương, Chống bạo kích, Chống bạo
# thương của npcs.txt (trị thật, engine SO2GameSvrD đặt thẳng vào ô thuộc tính) cộng các dòng NPC_INIT của script khởi tạo (cột InitScript,
# settings/static_script/npc/init/*.lua của source server: Phá Địch, Vô Cụ chỉ có ở đây)
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
CRIT_COLS = (('CritPt', 'crit'), ('CritDmg', 'crit_damage'), ('AntiCrit', 'anti_crit'), ('AntiCritD', 'anti_crit_damage'))
INIT_KEYS = {'state_critical_point_increase': 'CritPt', 'state_critical_damage_increase': 'CritDmg', 'state_def_critical_point_increase': 'AntiCrit',
             'state_def_critical_damage_increase': 'AntiCritD', 'state_destiny_attack_point_add': 'PhaDich', 'state_destiny_armor_point_add': 'VoCu'}
INIT_CACHE = {}
def npc_init(path):
    """Các dòng NPC_INIT của script khởi tạo (bỏ phần chú thích --), cộng theo loại hiệu ứng; {} nếu không có tệp"""
    if not path: return {}
    if path in INIT_CACHE: return INIT_CACHE[path]
    f = os.path.join(SRV, path.replace('\\', '/').lstrip('/'))
    out = {}
    if os.path.exists(f):
        for ln in open(f, encoding='gbk', errors='replace'):
            m = re.search(r'\{\s*"(state_[a-z_]+)"\s*,\s*(-?\d+)', ln.split('--')[0])
            if m: out[m.group(1)] = out.get(m.group(1), 0) + int(m.group(2))
    INIT_CACHE[path] = out
    return out
# Thọ thương của quái (engine SO2GameSvrD DoHurt): thời gian gốc là cột recover_time của mẫu (khung, 18 khung một giây; trống là 17 như mẫu
# người), giảm thời gian trúng thương theo chiêu bị động của quái (cột skill1..4 của npcs.txt): 635 BOSS Bị động miễn dịch 50 → 100,
# 619 NPC Giảm giật lùi 5 → 100, 860 Kỳ Môn Độn (Tử) 100 (trị thật, cấp 1 → cấp tối đa của skills.txt)
FAST_REC = {635: (50, 100, 20), 619: (5, 100, 20), 860: (100, 100, 1)}
def hurt_stats(s):
    rec = s.get('recover_time') if s else None
    fr = 0.0
    for i in (1, 2, 3, 4):
        sk = s.get('skill%d' % i) if s else None
        try: sk = int(sk)
        except (TypeError, ValueError): continue
        if sk not in FAST_REC: continue
        lo, hi, mx = FAST_REC[sk]; lv = int(s.get('skill%d_level' % i) or 1)
        fr = max(fr, lo + (hi - lo) * (min(mx, lv) - 1) / max(1, mx - 1))
    return {'Recover': 17.0 if rec is None else float(rec), 'FastRec': round(fr, 2)}
def crit_stats(s):
    r = {k: 0.0 for k in ('CritPt', 'CritDmg', 'AntiCrit', 'AntiCritD', 'PhaDich', 'VoCu')}
    if not s: return r
    for k, c in CRIT_COLS: r[k] += float(s.get(c) or 0)
    for mg, v in npc_init(s.get('init_script')).items():
        if mg in INIT_KEYS: r[INIT_KEYS[mg]] += v
    return r
BY_RES = {}
for s in SERVER: BY_RES.setdefault(s.get('res_type'), []).append(s)
BY_NAME = {}
for s in SERVER:
    if s.get('name'): BY_NAME.setdefault(s['name'].strip(), []).append(s)

# Bảng đổi tên NPC của server: dòng i của npc_replace_name_old.txt (tên NpcSort, temp tiếng Trung) ứng dòng i của _new.txt (tên hiện, tên
# mẫu npcs.txt, mã TCVN3). Một tên có thể có vài dòng (野猪 có 小野猪 ở dòng 76 và 野猪 ở dòng 459; 石人, 树怪 có thêm bản ZM_ cho Chân Ma
# Thiên Môn Trận), gỡ ở server_template.
def rows_of(fid):
    return [l.rstrip(b'\r').split(b'\t') for l in raw_id(fid).split(b'\n')]
REPL = {}
for i, (a, b) in enumerate(zip(rows_of('346017f3'), rows_of('a3cdd0c6'))):
    if i == 0 or len(a) < 2 or len(b) < 2: continue
    REPL.setdefault(a[0].decode('gb18030', 'replace').strip(), []).append((i, a[1].decode('gb18030', 'replace').strip(), tcvn3(b[1]).strip()))
# Cùng tiền tố với jx2link.SKIP_SORT: rương, dược thảo, mỏ, gỗ không phải quái, không tính vào cấp của map
SKIP_SORT = ('箱子', '草药', '宝箱', '矿', '木材', '采集')

def srv_cands(n):
    """Tên đã sửa chữ và mọi cặp (dòng bảng đổi tên, temp tiếng Trung, mẫu npcs.txt) của một tên NpcSort.
    Map 513, 514 viết nhầm 兵马佣 cho 兵马俑 (tượng binh mã): sửa chữ trước khi tra"""
    k = n.replace('佣', '俑')
    out = []
    for i, ct, vt in REPL.get(k, []):
        rows = [s for s in BY_NAME.get(vt, []) if s.get('kind') == 0 and s.get('level')] or BY_NAME.get(vt, [])
        out += [(i, ct, s) for s in rows]
    return k, out

def srv_level(s):
    """Cấp mẫu server dùng cho bãi: cột level; mẫu sự kiện (cấp 1 trở xuống mà hạng từ 1, như Hồi Phong trại) coi là không rõ (0)"""
    if not s: return 0
    lv = s.get('level') or 0
    return 0 if lv <= 1 and (s.get('boss') or 0) >= 1 else lv

def server_template(n, ctx):
    """Mẫu npcs.txt mà server dùng cho tên NpcSort n trên một map có cấp giữa ctx (None là không rõ); None khi bảng đổi tên không có.
    Nhiều dòng bảng đổi tên: dòng đồng nhất (temp trùng tên) trước, không có thì dòng có mẫu cấp gần ctx, không có ctx thì dòng sau cùng.
    Nhiều dòng npcs.txt cùng tên mẫu: dòng có res_type trùng temp tiếng Trung, rồi dòng có cấp gần ctx, rồi dòng đầu."""
    k, cs = srv_cands(n)
    if not cs: return None
    reps = sorted({c[0] for c in cs})
    pool = cs
    if len(reps) > 1:
        ident = [c for c in cs if c[1] == k]
        if ident: pool = ident
        elif ctx:
            best = min(cs, key=lambda c: (abs(srv_level(c[2]) - ctx), -c[0]))[0]
            pool = [c for c in cs if c[0] == best]
        else: pool = [c for c in cs if c[0] == reps[-1]]
    if len({c[2]['row'] for c in pool}) > 1:
        same = [c for c in pool if c[2].get('res_type') == c[1]]
        if len({c[2]['row'] for c in same}) == 1: pool = same
        elif ctx: pool = [min(pool, key=lambda c: abs(srv_level(c[2]) - ctx))]
    return pool[0][2]

# ---------- quái của mọi map ----------
maplist = {}
for ln in (P.read('\\maps\\map_list.ini') or b'').split(b'\n'):
    m = re.match(rb'^\s*(\d+)=(.+?)\s*$', ln)
    if m: maplist[int(m.group(1))] = m.group(2).decode('gbk', 'replace')
SORTS = {}     # id map JX2 → [(tên, lo, hi, number)]
OCC = {}       # tên → [(map, lo, hi, number)]
for mid in sorted(maplist):
    b = P.read('\\maps\\%s.ini' % maplist[mid])
    if not b: continue
    rows = []
    for k, v in ini(b).items():
        if not k.startswith('npcsort'): continue
        n = v.get('name'); lv = v.get('level') or ''
        if not n or n.lower() == 'null': continue
        try: lo, hi = [int(x) for x in lv.split(',')[:2]]
        except ValueError: lo = hi = 1
        try: cnt = int(v.get('number') or 1)
        except ValueError: cnt = 1
        rows.append((n, lo, hi, cnt)); OCC.setdefault(n, []).append((mid, lo, hi, cnt))
    if rows: SORTS[mid] = rows

# Tên Việt cho các tên không nối được sang mẫu server (dịch tay, đa số ở phụ bản)
MOB_VI = {
    '树怪': 'Thụ quái', '石人': 'Thạch nhân', '血蝠': 'Huyết bức', '江湖混混': 'Côn đồ giang hồ', '蜀山巨猿': 'Cự viên Thục Sơn',
    '天阴教杀手': 'Sát thủ Thiên Âm giáo', '天阴教密探': 'Mật thám Thiên Âm giáo', '江湖混混头目': 'Đầu mục côn đồ giang hồ',
    '蜀山巨猿头目': 'Đầu mục cự viên Thục Sơn', '天阴教杀手头目': 'Đầu mục sát thủ Thiên Âm', '天阴教密探头目': 'Đầu mục mật thám Thiên Âm',
    '凝月仙子': 'Ngưng Nguyệt tiên tử', '凝月使': 'Ngưng Nguyệt sứ', '天阴刺客': 'Thích khách Thiên Âm', '石精': 'Thạch tinh', '狐精': 'Hồ tinh',
    '凝月仙子头目': 'Đầu mục Ngưng Nguyệt tiên tử', '凝月使头目': 'Đầu mục Ngưng Nguyệt sứ', '天阴刺客头目': 'Đầu mục thích khách Thiên Âm',
    '石精头目': 'Đầu mục thạch tinh', '狐精头目': 'Đầu mục hồ tinh', '千年树人': 'Thiên niên thụ nhân', '空手兵马佣': 'Binh mã dũng tay không',
    '持剑兵马佣': 'Binh mã dũng cầm kiếm', '辰坛教众': 'Giáo chúng Thần Đàn', '辰坛术士': 'Thuật sĩ Thần Đàn', '白灵寺僧人': 'Tăng nhân Bạch Linh Tự',
    '皇族叛军': 'Phản quân hoàng tộc', '皇族将领': 'Tướng lĩnh hoàng tộc', '长毛象': 'Trường mao tượng', '魔化辽兵': 'Liêu binh ma hóa',
    '魔化宋兵': 'Tống binh ma hóa', '月坛教众': 'Giáo chúng Nguyệt Đàn', '月坛术士': 'Thuật sĩ Nguyệt Đàn', '野人': 'Dã nhân', '苍鹰': 'Thương ưng',
    '高原牦牛': 'Mao ngưu cao nguyên', '叛乱部族': 'Bộ tộc phản loạn', '星坛教众': 'Giáo chúng Tinh Đàn', '星坛术士': 'Thuật sĩ Tinh Đàn',
    '卫戍叛军': 'Phản quân vệ thú', '卫戍首领': 'Thủ lĩnh vệ thú', '质子叛军': 'Phản quân chất tử', '质子将领': 'Tướng lĩnh chất tử',
    '日坛护法': 'Hộ pháp Nhật Đàn', '月坛护法': 'Hộ pháp Nguyệt Đàn', '星坛护法': 'Hộ pháp Tinh Đàn', '辰坛护法': 'Hộ pháp Thần Đàn',
    '流亡恶徒': 'Ác đồ lưu vong', '江湖宵小': 'Tiểu nhân giang hồ', '崖上山贼': 'Sơn tặc trên vách', '花宗门人': 'Môn nhân Hoa Tông',
    '天阴护莲人': 'Hộ liên nhân Thiên Âm', '铁头机关兽': 'Cơ quan thú đầu sắt', '杜鹃': 'Đỗ quyên', '金身圣徒': 'Thánh đồ kim thân',
}
ELEM = {1: 'kim', 2: 'moc', 3: 'thuy', 4: 'hoa', 5: 'tho'}

def gbk_crc(n):
    return '%08x' % (zlib.crc32(n.encode('gb18030', 'replace')) & 0xffffffff)

def ascii_key(s):
    s = s.lower()
    return s if re.fullmatch(r'[a-z0-9_]+', s) else 'u' + gbk_crc(s)

def is_human(dn):
    """Hình người cho hình dự phòng (máy chưa nhập model JX2): lưới đứng thẳng, cao trên 1 m và cao hơn 1,25 lần bề dài"""
    if not dn: return False
    d = P.read(DISP[dn]['dir'].rstrip('\\') + '\\' + DISP[dn]['mesh'])
    if not d or len(d) < 0x120: return False
    u = lambda i: struct.unpack_from('<i', d, 0x90 + 4 * i)[0]
    nv, pos = u(0), u(3)
    if nv <= 0 or pos + 12 * nv > len(d): return False
    ps = [struct.unpack_from('<3f', d, pos + 12 * i) for i in range(nv)]
    h = max(p[1] for p in ps) - min(p[1] for p in ps); z = max(p[2] for p in ps) - min(p[2] for p in ps)
    return h > 100 and h > 1.25 * z

# Tên không có kiểu hiển thị riêng (quái phụ bản, NPC có tên người): chữ khóa trong tên → kiểu hiển thị gần nghĩa, xét theo thứ tự
NEAR = [('头目', None), ('杀手', '天阴杀手'), ('刺客', '刺客1'), ('密探', '刺客2'), ('护莲', '天阴杀手'), ('僧', '少林僧人'), ('术士', '外族术士'),
        ('将领', '西夏将领1'), ('首领', '西夏将领2'), ('叛军', '叛军卫兵'), ('部族', '鹰戈部落武师'), ('兵马佣', '宋刀兵'), ('辽兵', '金刀兵'),
        ('宋兵', '宋刀兵'), ('护法', '明教护法'), ('教众', '蚩火教徒'), ('门人', '武当门人'), ('恶徒', '山贼'), ('宵小', '暗贼'), ('山贼', '山贼'),
        ('机关', '机关人1'), ('圣徒', '明教护法'), ('杜鹃', '小鹰'), ('鹰', '大鹰'), ('象', '野毛象'), ('牦牛', '野牦牛'), ('野人', '巨猿'),
        ('巨猿', '巨猿'), ('树', '树怪1'), ('石', '石人1'), ('狐', '妖狐1'), ('蝠', '吸血蝙蝠'), ('仙子', '仙女1'), ('凝月使', '红袍使者1'),
        ('药', '中原药店掌柜'), ('船', '中原马车船夫'), ('渔', '渔民'), ('主教', '书生'), ('史官', '书生'), ('书', '书生'), ('童', '童女1'),
        ('少女', '民家少女'), ('姑娘', '民家少女'), ('女', '民家少女'),
        ('使者', '中年瘦官吏1'), ('大使', '中年瘦官吏1'), ('特使', '中年瘦官吏1'), ('接引人', '中年瘦官吏1'), ('推广员', '中年瘦官吏1'),
        ('传送人', '中年瘦官吏1'), ('指挥使', '中年瘦官吏1'), ('侍郞', '中年瘦官吏1'), ('尊者', '中年瘦官吏1'), ('太守', '中年瘦官吏1'), ('官', '中年瘦官吏1'),
        ('商', '中原当铺老板'), ('老板', '中原当铺老板')]
# Tên người không có chữ khóa: chữ hay gặp trong tên nữ thì dáng thiếu nữ, còn lại dáng hiệp khách
FEM_CH = '莎汐宁晴蓉琴巧馨婷娟娜丽芳燕霞瑶琳兰梅雪月娥妹姐嫣玉凤莲'

def disp_of(*names, npc=False):
    """Kiểu hiển thị có model cho một loạt tên ứng viên; trả (tên hiển thị, có phải đoán gần nghĩa không)"""
    names = [n for n in names if n]
    for n in names:
        if n in DISP: return n, False
    for n in names:
        b = re.sub(r'(头目|头领|[0-9]+)$', '', n)
        for k in sorted(DISP):
            if k.startswith(b) and re.fullmatch(r'[0-9]+', k[len(b):] or '0'): return k, True
    best = None
    for n in names:
        for k in DISP:
            if len(k) >= 2 and k in n and (best is None or len(k) > len(best)): best = k
    if best: return best, True
    for n in names:
        hit = sorted((k for k in DISP if len(n) >= 2 and n in k), key=lambda k: (len(k), k))
        if hit: return hit[0], True
    for n in names:
        for kw, d in NEAR:
            if d and kw in n and d in DISP: return d, True
    if npc:
        d = '民家少女' if any(c in FEM_CH for c in names[0]) else '江湖豪杰'
        if d in DISP: return d, True
    return None, False

# ---------- model ----------
MODELS = {}    # khóa → thông tin model
def tex_from_mtl(d, mtl_bytes):
    out = []
    i = 0
    while True:
        i = mtl_bytes.find(b'*MAP_DIFFUSE', i)
        if i < 0: break
        name = mtl_bytes[i + 20:i + 276].split(b'\0')[0].decode('gb18030', 'ignore').replace('/', '\\').split('\\')[-1]
        i += 12
        hit = None
        for c in (d + '\\Texture\\' + name, d + '\\' + name, d + '\\tex\\' + name):
            if P.find(c): hit = c; break
        out.append(hit or '')
    return out

def model_of(dn):
    """Khóa model của kiểu hiển thị dn (tạo khi chưa có); None khi thiếu lưới"""
    e = DISP[dn]; d = e['dir'].rstrip('\\')
    mesh = d + '\\' + e['mesh']
    if not P.find(mesh): return None
    mb = os.path.splitext(e['mesh'])[0]; dnum = d.split('\\')[-1]
    def first(cands):
        for c in cands:
            if c and P.find(d + '\\' + c): return c
        return None
    letters = 'abcdefgh'
    ani = first([e['ani']] + [mb + l + '.ani' for l in letters] + [dnum + l + '.ani' for l in letters])
    mtl = first([e['mtl']] + [mb + l + '.mtl' for l in letters] + [dnum + l + '.mtl' for l in letters])
    texs = tex_from_mtl(d, P.read(d + '\\' + mtl)) if mtl else []
    if not any(texs):
        # mtl thiếu hoặc không trỏ được: thử tên texture quen thuộc theo chữ cái biến thể
        lt = (os.path.splitext(e['mtl'])[0][-1:] or 'a').lower()
        # số theo tên lưới (七彩貂: thư mục 235, lưới mon_mod220, texture mon_tex220f; mtl chỉ ghi *MAP_OPACITY)
        mnum = ''.join(ch for ch in mb if ch.isdigit()) or dnum
        for c in ('mon_tex%s%s.tga' % (dnum, lt), 'npc_tex%s%s.tga' % (dnum, lt), 'mon_tex%s%s.tga' % (mnum, lt), 'npc_tex%s%s.tga' % (mnum, lt),
                  'mon_tex%sa.tga' % dnum, 'npc_tex%sa.tga' % dnum):
            if P.find(d + '\\Texture\\' + c): texs = [d + '\\Texture\\' + c]; break
    if not ani: return None
    tb = os.path.splitext(mtl or e['mtl'] or 'x')[0].lower(); ab = os.path.splitext(ani)[0].lower()
    key = ascii_key('_'.join(d.split('\\')[2:]) + '_' + mb + '_' + tb + ('' if ab[:-1] == tb[:-1] and ab[-1:] in 'abcdefgh' else '_' + ab))
    if key not in MODELS:
        MODELS[key] = {'key': key, 'mesh': mesh, 'ani': d + '\\' + ani, 'mtl': d + '\\' + mtl if mtl else '', 'tex': texs,
                       'names': [], 'first': 10 ** 9, 'kind': ''}
    if dn not in MODELS[key]['names']: MODELS[key]['names'].append(dn)
    return key

def look_model(dn):
    k = model_of(dn) if dn else None
    if not k: return None, 1.0
    e = DISP[dn]
    try: sc = int(e['scale'])
    except ValueError: sc = 60
    try: h = int(e['height'])
    except ValueError: h = 130
    return 'jx2:%s:%d' % (k, sc), max(0.5, min(1.8, h / 130))

# ---------- quái ----------
def pick_template(cands, target, rare):
    if not cands: return None
    fight = [s for s in cands if s.get('kind') == 0 and s.get('level')] or cands
    def tier(s): return s.get('boss') or 0
    def score(s):
        t = tier(s)
        want = 1 if rare else 0
        return (0 if (t >= 1) == (want == 1) else 1, abs((s.get('level') or target) - target), s['row'])
    return min(fight, key=score)

# Cấp giữa của từng map: trung vị cấp mẫu server của các tên chỉ ứng đúng một mẫu (dùng để gỡ trùng theo map)
CTX = {}
for mp, rows in SORTS.items():
    sure = []
    for n, lo, hi, cnt in rows:
        if cnt <= 0 or n.startswith(SKIP_SORT): continue
        k, cs_ = srv_cands(n)
        if len({c[2]['row'] for c in cs_}) == 1 and srv_level(cs_[0][2]): sure.append(srv_level(cs_[0][2]))
    CTX[mp] = sorted(sure)[len(sure) // 2] if sure else None
PICK = {(o[0], n): server_template(n, CTX.get(o[0])) for n, occ in OCC.items() for o in occ}   # (map, tên) → mẫu server hoặc None

def mob_def(mid, s, n, temp, rare, occ):
    """MobDef của mẫu s (None là chưa nối được mẫu server) cho tên NpcSort n; occ là các lần xuất hiện (map, lo, hi, number) ứng mẫu này"""
    dn, guess = disp_of(s.get('res_type') if s else None, temp, n)
    model, scale = look_model(dn)
    # Tên mẫu server đôi khi có số thứ tự ở cuối (Thiên Binh1): bỏ số
    name = re.sub(r'\s*\d+$', '', ((s['name'] if s else None) or '').strip()) or MOB_VI.get(n) or n
    tier = (s.get('boss') or 0) if s else (1 if rare else 0)
    boss = rare and tier >= 1 or (not s and rare)
    ms = (s.get('move_speed') or 8) if s else 8
    ai = (s.get('ai_type') or 5) if s else 5
    ai = ai if isinstance(ai, int) else int(str(ai).split('=')[0] or 5)
    iv = (s.get('attack_interval') or 27) if s else 27
    ser = (s.get('def_series') or 0) if s else 0
    pa = s.get('phys_attack') if s else 0; ma = s.get('magic_attack') if s else 0
    hi = lambda v: (v[-1] if isinstance(v, list) and v else v) or 0
    human = is_human(dn)
    look = {'Body': 'human' if human else 'beast', 'Model': model, 'Scale': round(scale, 2)}
    if boss: look['Scale'] = round(min(1.8, scale * 1.3), 2)
    st = dict(Id=mid, Name=name, Look=look,
              # Chỉ số là hệ số nhân đường cong quái của game ở cấp bãi (World.MobHp, MobAtk, MobXp); boss theo mức boss cũ của game
              Hp=12 if boss else (1.6 if tier >= 1 else 1), Atk=1.5 if boss else (1.15 if tier >= 1 else 1), Xp=14 if boss else (1.6 if tier >= 1 else 1),
              # Tốc chạy gốc 5 đến 20 đổi sang ô mỗi giây; khung mỗi đòn (18 khung một giây) đổi sang giây, nén vào dải của game
              Spd=round(max(2.2, min(3.8, 2.2 + 0.08 * ms)), 2), Range=1.3 if human else 1.2,
              AtkCd=round(max(1.1, min(1.9, iv / 18 * 0.75)), 2),
              # AI 2 (phản công bị động), 4 (nhặt đồ bỏ chạy) không chủ động đánh; còn lại chủ động trong tầm
              Aggro=0 if ai in (2, 4) else (6 if boss else 4.5), Elem=ELEM.get(ser, 'vo'),
              Dmg='noi' if hi(ma) > hi(pa) else None, Boss=boss)
    st['EleAtk'], st['EleDef'] = wuxing(s)
    st.update(crit_stats(s)); st.update(hurt_stats(s))
    MOB_INFO[mid] = dict(st=st, src=n, temp=temp, disp=dn, guess=guess, row=s['row'] if s else None, lvl=s.get('level') if s else None)
    MOBS.append(st)
    if model:
        k = model.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], min(o[0] for o in occ)); MODELS[k]['kind'] = 'mob'

MOBS = []; MOB_BY_NAME = {}; MOB_INFO = {}; SORT_ID = {}
for n in sorted(OCC, key=lambda x: (min(o[0] for o in OCC[x]), x)):
    occ_all = OCC[n]
    temp = TEMP.get(n, n)
    guess_s = None
    if any(PICK[(o[0], n)] is None for o in occ_all):
        # Tên không có trong bảng đổi tên: đoán mẫu cùng kiểu hiển thị, cấp đích là cấp giữa của các map (map không rõ thì cấp giữa NpcSort)
        ctxs = [CTX[o[0]] for o in occ_all if CTX.get(o[0])]
        target = statistics.median(ctxs) if ctxs else statistics.median([(o[1] + o[2]) / 2 for o in occ_all])
        cands = BY_RES.get(temp, []) + ([] if temp == n else BY_RES.get(n, []))
        guess_s = pick_template(cands, target, max(o[3] for o in occ_all) <= 2)
    by_id = {}
    for o in occ_all:
        s = PICK[(o[0], n)] or guess_s
        i = 'jxm_%d' % s['row'] if s else 'jxm_x' + gbk_crc(n)
        SORT_ID[(o[0], n)] = i
        by_id.setdefault(i, (s, []))[1].append(o)
    # Bảng chung theo tên: mẫu của đa số map (bằng nhau thì map nhỏ nhất)
    MOB_BY_NAME[n] = max(by_id, key=lambda i: (len(by_id[i][1]), -min(o[0] for o in by_id[i][1])))
    for mid, (s, occ) in by_id.items():
        if mid in MOB_INFO: continue
        rare = max(o[3] for o in occ) <= 2
        mob_def(mid, s, n, temp, rare, occ)

# ---------- NPC thành ----------
TOWN = {}; cur = None
for ln in raw_id('e18b7ce5').decode('gb18030', 'replace').replace('\r', '').split('\n'):
    ln = ln.strip()
    m = re.match(r'^\[(\d+)\]$', ln)
    if m: cur = int(m.group(1)); TOWN[cur] = {}; continue
    m = re.match(r'^(\d+)(cn|py|pos)=(.*)$', ln)
    if m and cur is not None: TOWN[cur].setdefault(int(m.group(1)), {})[m.group(2)] = m.group(3).strip()

# Vai chức năng đoán theo tên (và kiểu hiển thị): thầy thuốc, thợ rèn, thương nhân, xa phu, sứ giả bái sư, bổ đầu
ROLE_RULES = [('doctor', ['药店', '药师', '大夫', '郎中', '药铺']), ('smith', ['武器店', '铁匠']), ('merchant', ['杂货', '行脚商人', '货郎']),
              ('xaphu', ['车夫', '船夫', '驿站']), ('sect', ['门派传送人', '门派接引人']), ('bounty', ['捕头', '捕快']),
              ('box', ['物品保管人'])]
# Tên Việt: tên nghề chung (mọi thành) và tên riêng ở Tuyền Châu; tên khác chưa dịch (Name null, đừng hiện chữ Hán trong game)
NPC_VI_BASE = {
    '武器店老板': 'Chủ tiệm vũ khí', '药店老板': 'Chủ tiệm thuốc', '杂货店老板': 'Chủ tiệm tạp hóa', '男装店老板': 'Chủ tiệm y phục nam',
    '女装店老板': 'Chủ tiệm y phục nữ', '饰品店老板': 'Chủ tiệm trang sức', '钱庄老板': 'Chủ tiền trang', '物品保管人': 'Thủ khố',
    '车夫': 'Xa phu', '船夫': 'Thuyền phu', '店铺管理人': 'Quản lý cửa hiệu', '擂台老板': 'Chủ lôi đài', '帮派介绍人': 'Người giới thiệu bang phái',
    '门派传送人': 'Sứ giả môn phái', '门派接引人': 'Sứ giả môn phái', '捕头': 'Bộ đầu', '城门卫兵': 'Vệ binh cổng thành', '衙役': 'Nha dịch',
    '镖师': 'Tiêu sư', '武师': 'Võ sư', '酒楼老板': 'Chủ tửu lâu', '礼官': 'Lễ quan', '游戏推广员': 'Người dẫn đường', '行脚商人': 'Thương nhân du phương',
    '商会老板': 'Chủ thương hội', '百晓生': 'Bách Hiểu Sinh', '藏剑使者': 'Tàng Kiếm sứ giả', '渔父': 'Lão ngư', '幼童': 'Đứa trẻ', '野叟': 'Dã Tẩu',
    '藏剑剑僮': 'Tàng Kiếm kiếm đồng', '百花使者': 'Bách Hoa sứ giả', '兵马指挥使': 'Binh mã chỉ huy sứ', '秘境接引人': 'Người dẫn đường bí cảnh',
    '山河幻境接引人': 'Người dẫn đường Sơn Hà Huyễn Cảnh', '麒麟斋比武特使': 'Đặc sứ tỉ võ Kỳ Lân Trai', '疯癫的商人': 'Thương nhân điên',
}
NPC_VI_NAME = {
    '林药师': 'Lâm dược sư', '李丰收': 'Lý Phong Thu', '代志强': 'Đại Chí Cường', '泉州太守': 'Thái thú Tuyền Châu', '罗莎': 'La Sa',
    '王业伟': 'Vương Nghiệp Vĩ', '威尔逊主教': 'Giáo sĩ Uy Nhĩ Tốn', '夏杰': 'Hạ Kiệt', '钟放': 'Chung Phóng', '周斌举': 'Chu Bân Cử',
    '杨宗保': 'Dương Tông Bảo', '穆桂英': 'Mộc Quế Anh', '隐居的大宋史官': 'Sử quan Đại Tống ẩn cư', '封印的藏书阁': 'Tàng Thư Các bị phong ấn',
    '苏羽馨': 'Tô Vũ Hinh',
    # Văn Sức (docs/thiet-ke/van-suc.md vòng C): hai NPC của Võ Lâm Minh
    '天工巧手刘诗英': 'Thiên Công Xảo Thủ Lưu Thi Anh', '武林盟长老百晓生': 'Võ Lâm Minh trưởng lão Bách Hiểu Sinh',
}
# Vai riêng của hệ thống game theo tên NPC, ghi bằng hằng C# thay cho chuỗi (Văn Sức: Core/Data/VanSucSource.cs)
ROLE_CONST = {'天工巧手刘诗英': 'VanSuc.ROLE', '武林盟长老百晓生': 'VanSuc.GUIDE_ROLE'}
DIR_VI = {'北': 'phía bắc', '东': 'phía đông', '西': 'phía tây', '南': 'phía nam'}

def npc_base(n):
    return n[:-1] if len(n) > 2 and n[-1] in '东西南北甲乙丙丁1234' else n

def npc_vi(n):
    if n in NPC_VI_NAME: return NPC_VI_NAME[n]
    if n in NPC_VI_BASE: return NPC_VI_BASE[n]
    b = npc_base(n)
    if b in NPC_VI_BASE: return NPC_VI_BASE[b] + (' ' + DIR_VI[n[-1]] if n[-1] in DIR_VI else '')
    return None

# Tiệm y phục, trang sức có cửa hàng riêng của JX2 (Data/Jx2Shops): không đoán vai thợ rèn dù mượn model của tiệm vũ khí
SHOP_ONLY = ('装店', '饰品店')

def npc_role(n, temp):
    for role, keys in ROLE_RULES:
        if any(k in n for k in keys): return role
    if any(k in n for k in SHOP_ONLY): return None
    for role, keys in ROLE_RULES:
        if role in ('smith',) and temp and any(k in temp for k in keys): return role
    return None

NPC_BY_NAME = {}
for mid in sorted(TOWN):
    for i in sorted(TOWN[mid]):
        n = TOWN[mid][i].get('cn')
        if not n or n in NPC_BY_NAME: continue
        b = npc_base(n); temp = TEMP.get(n) or TEMP.get(b) or n
        dn, guess = disp_of(temp, n, b, npc=True)
        model, scale = look_model(dn)
        if model:
            k = model.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], mid); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        fem = any(c in (n + (dn or '')) for c in '女娘婆姑妇') or '仙子' in n
        NPC_BY_NAME[n] = dict(name=npc_vi(n), model=model, scale=round(scale, 2), role=npc_role(n, dn), disp=dn, guess=guess, female=fem)


# ---------- ghi ----------
def look_cs(l, fem=None):
    parts = ['Body = %s' % cs(l['Body'])]
    if fem: parts.append('Female = true')
    if l.get('Model'): parts.append('Model = %s' % cs(l['Model']))
    parts.append('Scale = %s' % num(l['Scale']))
    return 'new Look { ' + ', '.join(parts) + ' }'

# ---------- thú nuôi, phó bản ----------
# Model không có trong NpcSort hay bảng tìm đường: Linh Điêu của Thúy Yên Linh Nữ là chồn bảy màu 七彩貂 (chủ dự án chọn 22/12/2026);
# Sứ giả Tàng Kiếm (mẫu Vương An Thạch) và quái, boss của Tàng Kiếm Sơn Trang (bản cấp 50). Đưa vào gói của map đầu (Tuyền Châu, 100)
PETS = {'PET_LINHDIEU': '七彩貂', 'TK_SUGIA': '王安石', 'TK_CHO': '看门狗50', 'TK_GIADINH': '护院家丁50', 'TK_TONGQUAN': '藏剑山庄外院总管50',
        # Tàng Kiếm ải 2 (Giáo đầu, Tổng quản nội viện) và ải 3 (Lão bộc là 老女仆, Đại tiểu thư)
        'TK_GIAODAU': '山庄教头50', 'TK_NOIQUAN': '山庄内院总管50', 'TK_LAOBOC': '老女仆50', 'TK_TIEUTHU': '大小姐50',
        # Ải 4 (Đệ tử, Đại trang chủ), ải 5 (Trưởng lão Tàng Kiếm Các, kiếm đài, năm Bảo vệ ngũ hành), bảo rương các ải
        # (剑台 kiếm đài là lưới tĩnh không xương, bộ nhập NPC chưa nhận nên không lấy)
        'TK_DETU': '高级山庄弟子50', 'TK_TRANGCHU': '大庄主50', 'TK_TRUONGLAO': '藏剑阁总管50',
        'TK_KIM': '金剑50', 'TK_MOC': '木剑50', 'TK_THUY': '水剑50', 'TK_HOA': '火剑50', 'TK_THO': '土剑50', 'TK_RUONG': '战场宝箱',
        # Boss sư môn (script/task/faction_boss, docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5): Thanh Thư, Huyền Chân, Dương Diên Đức,
        # Tuệ Minh, Đường Hỷ, Hoàng Chính Nhất, Cổ Mặc và Túi cao thủ; Hỏa Phụng Tử ở Tuyền Châu (mẫu Côn Lôn Tân Phó Chưởng Môn)
        'BSM_THANHTHU': '青书', 'BSM_HUYENCHAN': '玄真', 'BSM_DUONGDIENDUC': '杨延德', 'BSM_TUEMINH': '慧明', 'BSM_DUONGHY': '唐喜',
        'BSM_HOANGCHINHNHAT': '黄正一', 'BSM_COMAC': '古墨', 'BSM_TUI': '高手的包裹', 'HPT_NPC': '昆仑副掌门新',
        # Đặc sứ Võ Lâm ở Dương Châu (báo danh boss sư môn, autoexec.lua: mẫu Võ Lâm Minh Chủ1)
        'BSM_DACSU': '职能武林盟主1',
        # Sư phụ lưu phái ghép sách trấn phái (Data/TranPhai.cs): bảng TEMP của client không có mẫu hiển thị cho Đường Thiên Tiếu, Đại Kiếm Châu,
        # Ngô Ngôn, Liễu Tân Trúc (disp_of rơi về 江湖豪杰), nên dùng mẫu chức vị của đúng phái như các sư phụ khác (Du Chấn Sinh mang 031b 武当副掌门) [Đ]
        'SP_DUONGMON': '唐门副门主', 'SP_VODANG': '武当护法', 'SP_NGUDOC': '五毒护法',
        # NPC danh vọng ở Đại Lý phủ (docs/thiet-ke/danh-vong.md vòng D4): Thiên Khải là mẫu 天王副帮主 (lưới passby 023a, texture 023b),
        # Trư Tiểu Bạch là 小白公猪 (enemy 222); đưa vào gói của map 400 như các NPC khác của Đại Lý phủ
        'DV_THIENKHAI': '天王副帮主', 'DV_TRUTIEUBACH': '小白公猪',
        # Boss Lan Hoa (Data/LanHoa.cs, docs/thiet-ke/boss-lan-hoa.md): mẫu lanhua_viet mang NpcResType 师门秘室杨门弓骑守卫9 (enemy 206), ra ở map 606
        'LH_LANHOA': '师门秘室杨门弓骑守卫9',
        # Thế lực ba phe (docs/thiet-ke/the-luc-ba-phe.md mục 7 và 10): kiểu hiển thị (res_type npcs.json) của mẫu server. Ở Đại Lý phủ: Đoạn Hòa
        # Huyền 张择端 (passby 010a), Lý Đức Dực 大理二皇子 (enemy 170a), Lý Nguyên Trân 西洋贵妇 (passby 107). Phó tướng Quân Đoàn: Chấp Sự Thiên
        # Long Tự 蚩火大长老 (enemy 173b), Chấp Sự Hóa Sinh Tự 恶僧 (enemy 028b), Tây Hạ Chinh Nam Quân Sĩ 野利霸岩 (enemy 041b). Ở bản đồ thế lực:
        # Đại Lý Truyền Đạo 中年男 (passby 010g), Đoạn Khinh Hầu 大理三皇子 (enemy 170b), Đạt Tây Ông Tắc 藏剑阁总管30 (enemy 140b), Lý Kế Minh 金骑兵
        # (enemy 064b). Bốn model 028b, 041b, 140b, 064b đã có trong danh sách nhờ map khác, giữ nguyên map đầu của chúng
        'BP_DHH': '张择端', 'BP_LDD': '大理二皇子', 'BP_LNT': '西洋贵妇',
        'BP_QDPHO_DL': '蚩火大长老', 'BP_QDPHO_TP': '恶僧', 'BP_QDPHO_TH': '野利霸岩',
        'BP_TD_DL': '中年男', 'BP_KT_DL': '大理三皇子', 'BP_KT_TP': '藏剑阁总管30', 'BP_GX_TH': '金骑兵'}
# Map gốc đặt model vào gói (mặc định 100, Tuyền Châu)
PET_MAP = {'DV_THIENKHAI': 400, 'DV_TRUTIEUBACH': 400, 'LH_LANHOA': 606, 'BP_DHH': 400, 'BP_LDD': 400, 'BP_LNT': 400,
           'BP_QDPHO_DL': 6000, 'BP_QDPHO_TP': 6100, 'BP_QDPHO_TH': 6200, 'BP_TD_DL': 6000, 'BP_KT_DL': 6000, 'BP_KT_TP': 6100, 'BP_GX_TH': 6200}
# Chuỗi Kiếm Môn quan của Công Tôn Thư (Data/QuestsJx2KiemMon.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 8): Công Tôn Thư 公孙书 không có kiểu hiển thị
# riêng, bảng đổi tên npc_replace_name của server nối sang mẫu 程颐 (lưới passby 010, ani, mtl 010c); đưa vào gói Tương Dương (350)
PETS['KM_CONGTONTHU'] = '程颐'; PET_MAP['KM_CONGTONTHU'] = 350
# Chuỗi cốt truyện Thiên Môn Trận (Data/QuestsJx2ThienMonTran.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 11): mẫu server của Dương Nghiệp (杨业, bảng
# mẫu nối sang kiểu hiển thị 杨业) và Tống quân trưởng hộ vệ (宋军护卫队长 nối sang 天王副帮主) chưa có model trong game; đưa vào gói Nhạn Môn quan (604)
PETS['TMT_DUONGNGHIEP'] = '杨业'; PET_MAP['TMT_DUONGNGHIEP'] = 604
PETS['TMT_HOVE'] = '天王副帮主'; PET_MAP['TMT_HOVE'] = 604
PET_LOOK = {}
for const, dn in PETS.items():
    m, _ = look_model(dn)
    if not m: raise SystemExit('thiếu model thú nuôi ' + dn)
    k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], PET_MAP.get(const, 100)); MODELS[k]['kind'] = MODELS[k]['kind'] or 'pet'
    PET_LOOK[const] = (m, dn)

# ---------- Kiếm Đãng Yến Vân ----------
# Vòng A5 (docs/thiet-ke/kiem-dang-yen-van.md): model các mẫu NPC của phó bản (cột Res của Assets/Game/Core/Data/YenVanGen.cs, do gen_yenvan.py
# sinh) vào danh sách nhập, gói của map 8013 Trụy Long Sơn nếu chưa map nào dùng; ghi Tools/Jx2Gen/yenvan_models.tsv (kiểu hiển thị server →
# Look.Model, tỉ lệ dáng, kiểu hiển thị dùng, có đoán gần nghĩa không) để gen_yenvan.py chạy lại gắn model. Không đổi Jx2Npcs.cs.
# Thứ tự chạy: gen_yenvan.py, gen_npcs.py, gen_yenvan.py. Kiểu hiển thị là người tàng hình (隐形人…) thì thay theo YV_SUB [Đ]
YV_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/YenVanGen.cs')
YV_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/yenvan_models.tsv')
YV_SUB = {'隐形人7': '金剑50', '隐形人阿亮2': None}   # Bát Vân Kiếm dùng kiếm của Tàng Kiếm; Hỏa Thần Chi Ảnh là đống lửa, vẽ bằng hiệu ứng
if os.path.exists(YV_GEN):
    yv_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(YV_GEN, encoding='utf8').read()))):
        dn, guess = (YV_SUB[res], True) if res in YV_SUB else disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 8013); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        yv_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(YV_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in yv_rows: fh.write('\t'.join(r) + '\n')

# Vạn Kiếm Trũng (gen_vkt.py): model các mẫu NPC của phó bản (cột Res của Assets/Game/Core/Data/VanKiemTrungGen.cs) vào danh sách nhập, gói
# của map 6020 nếu chưa map nào dùng; ghi Tools/Jx2Gen/vkt_models.tsv như yenvan_models.tsv. Thứ tự chạy: gen_vkt.py, gen_npcs.py, gen_vkt.py
VKT_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/VanKiemTrungGen.cs')
VKT_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/vkt_models.tsv')
if os.path.exists(VKT_GEN):
    vk_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(VKT_GEN, encoding='utf8').read()))):
        dn, guess = disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 6020); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        vk_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(VKT_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in vk_rows: fh.write('\t'.join(r) + '\n')

# Thái Nhất Tháp (gen_taiyi.py): model các mẫu NPC của phó bản (cột Res của Assets/Game/Core/Data/ThaiNhatThapGen.cs) vào danh sách nhập, gói
# của map 6075 nếu chưa map nào dùng; ghi Tools/Jx2Gen/tnt_models.tsv như vkt_models.tsv. Thứ tự chạy: gen_taiyi.py, gen_npcs.py, gen_taiyi.py,
# rồi jx2world.py link (Tiên Phong ở bốn thành lấy model ở đây). Lửa trại, Liệt Hỏa, Lưu Kim Phong Bạo là người tàng hình, vẽ bằng hiệu ứng
TNT_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/ThaiNhatThapGen.cs')
TNT_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/tnt_models.tsv')
TNT_SUB = {'隐形人阿亮2': None, '隐形的女王': None}
if os.path.exists(TNT_GEN):
    tn_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(TNT_GEN, encoding='utf8').read()))):
        dn, guess = (TNT_SUB[res], True) if res in TNT_SUB else disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 6075); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        tn_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(TNT_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in tn_rows: fh.write('\t'.join(r) + '\n')

# Lương Sơn (gen_liangshan.py): model các mẫu NPC của phó bản (cột Res của Assets/Game/Core/Data/LuongSonGen.cs) vào danh sách nhập, gói của
# map 6007; ghi Tools/Jx2Gen/ls_models.tsv như vkt_models.tsv. Thứ tự chạy: gen_liangshan.py, gen_npcs.py, gen_liangshan.py, rồi jx2world.py link
# (Đới Tông ở ba thành lấy model ở đây). Lỗ Tuần Nghĩa (res 宋江) bản đầu của catalog thiếu lưới nên dùng bản \image\passby\082 (ls_rules.md mục 4.3)
LS_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/LuongSonGen.cs')
LS_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/ls_models.tsv')
if os.path.exists(LS_GEN):
    ls_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(LS_GEN, encoding='utf8').read()))):
        dn, guess = disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 6007); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        ls_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(LS_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in ls_rows: fh.write('\t'.join(r) + '\n')

# Địa Huyền Cung (gen_dhc.py): model các mẫu NPC của phó bản (cột Res của Assets/Game/Core/Data/DiaHuyenCungGen.cs), gói của map 427; ghi
# Tools/Jx2Gen/dhc_models.tsv như vkt_models.tsv. Thứ tự chạy: gen_dhc.py, gen_npcs.py, gen_dhc.py, rồi jx2world.py link (Vân Hi Hòa lấy model ở đây)
DHC_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/DiaHuyenCungGen.cs')
DHC_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/dhc_models.tsv')
if os.path.exists(DHC_GEN):
    dh_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(DHC_GEN, encoding='utf8').read()))):
        dn, guess = disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 427); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        dh_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(DHC_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in dh_rows: fh.write('\t'.join(r) + '\n')

# Hồn Đoạn Thông Thiên Đỉnh (gen_ttd.py): model các mẫu NPC của phó bản (cột Res của Assets/Game/Core/Data/ThongThienGen.cs), gói của map 6019;
# ghi Tools/Jx2Gen/ttd_models.tsv như dhc_models.tsv. Thứ tự chạy: gen_ttd.py, gen_npcs.py, gen_ttd.py, rồi jx2world.py link (Nhậm Doanh Doanh ở
# Phượng Tường lấy model ở đây)
TTD_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/ThongThienGen.cs')
TTD_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/ttd_models.tsv')
if os.path.exists(TTD_GEN):
    tt_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(TTD_GEN, encoding='utf8').read()))):
        dn, guess = disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 6019); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        tt_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(TTD_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in tt_rows: fh.write('\t'.join(r) + '\n')

# Thái Hư Huyễn Cảnh (gen_thaihu.py): model chín mẫu quái (cột Res của Assets/Game/Core/Data/ThaiHuGen.cs), gói của map 1010; ghi
# Tools/Jx2Gen/thaihu_models.tsv như dhc_models.tsv. Thứ tự chạy: gen_thaihu.py, gen_npcs.py, gen_thaihu.py
THU_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/ThaiHuGen.cs')
THU_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/thaihu_models.tsv')
if os.path.exists(THU_GEN):
    th_rows = []
    for res in sorted(set(re.findall(r'Res = "([^"]+)"', open(THU_GEN, encoding='utf8').read()))):
        dn, guess = disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 1010); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        th_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(THU_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in th_rows: fh.write('\t'.join(r) + '\n')

# Chuỗi Hỏa Phụng (gen_hoaphung.py): model các mẫu NPC của chuỗi (HoaPhungGen.RES: Đông Trấn mộ Tướng quân, Đệ Tử Côn Lôn, Hỏa Long Đỉnh, Yêu Hồ,
# thạch trụ); ghi Tools/Jx2Gen/hp_models.tsv như dhc_models.tsv. Thứ tự chạy: gen_hoaphung.py, gen_npcs.py, gen_hoaphung.py, rồi jx2world.py link
HP_GEN = os.path.join(ROOT, 'Assets/Game/Core/Data/HoaPhungGen.cs')
HP_TSV = os.path.join(ROOT, 'Tools/Jx2Gen/hp_models.tsv')
if os.path.exists(HP_GEN):
    hp_rows = []
    hp_src = open(HP_GEN, encoding='utf8').read()
    hp_res = set(re.findall(r'Res = "([^"]+)"', hp_src))
    mr = re.search(r'RES = \{([^}]*)\}', hp_src)
    if mr:
        hp_res |= set(re.findall(r'"([^"]+)"', mr.group(1)))
    for res in sorted(hp_res):
        dn, guess = disp_of(res, npc=True)
        m, hk = look_model(dn) if dn else (None, 1.0)
        if m:
            k = m.split(':')[1]; MODELS[k]['first'] = min(MODELS[k]['first'], 514); MODELS[k]['kind'] = MODELS[k]['kind'] or 'npc'
        hp_rows.append((res, m or '', num(hk), dn or '', '1' if guess else '0'))
    with open(HP_TSV, 'w', encoding='utf8') as fh:
        fh.write('# kiểu hiển thị server\tLook.Model\ttỉ lệ dáng\tkiểu hiển thị dùng\tđoán gần nghĩa\n')
        for r in hp_rows: fh.write('\t'.join(r) + '\n')

L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_npcs.py (nguồn và quy ước ghi ở đầu script đó).',
     '// Quái và NPC gốc của client JX2 offline; số liệu chiến đấu là hệ số nhân đường cong quái sẵn có của game (World.MobHp, MobAtk, MobXp).',
     'using System.Collections.Generic;', 'using LacKiem.Core;', '', 'namespace LacKiem.Data', '{',
     '    /// <summary>Một loại NPC thành của JX2: tên Việt (null là chưa dịch, đừng hiện tên Hán), Look.Model, vai chức năng đoán theo tên (null là đứng cảnh)</summary>',
     '    public sealed class Jx2NpcKind { public string Name; public string Model; public double Scale; public string Role; public bool Female; }', '',
     '    /// <summary>Một NPC đặt sẵn trong bảng tìm đường của client: tên tiếng Trung (khóa NPC_BY_NAME), tọa độ ô 32 mps của map gốc</summary>',
     '    public sealed class Jx2NpcSpot { public string Name; public int X, Y; }', '',
     '    /// <summary>',
     '    /// Một loại quái trong NpcSort của map gốc: tên gốc tiếng Trung, Id MobDef (mẫu server của map này), cấp thấp, cấp cao trong ini client',
     '    /// (số của trình sửa map, không dùng làm cấp), số lượng tối đa, cấp của mẫu npcs.txt server (0 là không rõ; jx2link.py lấy làm cấp bãi)',
     '    /// </summary>',
     '    public sealed class Jx2Sort { public string Src, Mob; public int Lo, Hi, Number, Lvl; }', '',
     '    public static class Jx2Npcs', '    {',
     '        /// <summary>Tiền tố Look.Model của model JX2: "jx2:&lt;khóa model&gt;:&lt;tỉ lệ %&gt;" (tỉ lệ của nhân vật chính là 60)</summary>',
     '        public const string MODEL = "jx2:";', '']
for const, (m, dn) in PET_LOOK.items():
    L += ['        /// <summary>Look.Model của %s (%s): thú nuôi, NPC, quái riêng của phó bản</summary>' % (const, dn), '        public const string %s = %s;' % (const, cs(m)), '']
L += [
     '        /// <summary>MobDef của mọi quái có trong NpcSort của các map gốc (World.MOBS nối thêm). Id "jxm_&lt;dòng mẫu server&gt;"</summary>',
     '        public static readonly List<MobDef> MOBS = new List<MobDef>', '        {']
for st in MOBS:
    inf = MOB_INFO[st['Id']]
    f = ['Id = %s' % cs(st['Id']), 'Name = %s' % cs(st['Name']), 'Look = ' + look_cs(st['Look']), 'Hp = %s' % num(st['Hp']), 'Atk = %s' % num(st['Atk']),
         'Spd = %s' % num(st['Spd']), 'Range = %s' % num(st['Range']), 'AtkCd = %s' % num(st['AtkCd']), 'Xp = %s' % num(st['Xp']), 'Aggro = %s' % num(st['Aggro']),
         'Elem = %s' % cs(st['Elem'])]
    if st['Dmg']: f.append('Dmg = %s' % cs(st['Dmg']))
    if st['Boss']: f.append('Boss = true')
    for k in ('EleAtk', 'EleDef'):
        if st[k]: f.append('%s = new double[] { %s }' % (k, ', '.join(num(x) for x in st[k])))
    for k in ('CritPt', 'CritDmg', 'AntiCrit', 'AntiCritD', 'PhaDich', 'VoCu', 'FastRec'):
        if st[k]: f.append('%s = %s' % (k, num(st[k])))
    if st['Recover'] != 17: f.append('Recover = %s' % num(st['Recover']))
    note = '%s → %s%s' % (inf['src'], inf['disp'] or 'không có model', ' (gần nghĩa)' if inf['guess'] else '')
    L.append('            new MobDef { %s }, // %s' % (', '.join(f), note))
L += ['        };', '',
      '        /// <summary>Tên quái tiếng Trung trong NpcSort của map gốc → Id MobDef</summary>',
      '        public static readonly Dictionary<string, string> MOB_BY_NAME = new Dictionary<string, string>', '        {']
for n in sorted(MOB_BY_NAME, key=lambda x: (MOB_BY_NAME[x], x)): L.append('            [%s] = %s,' % (cs(n), cs(MOB_BY_NAME[n])))
L += ['        };', '',
      '        /// <summary>Quái của từng map gốc (id map JX2) theo NpcSort, giữ thứ tự trong tệp ini; mẫu và cấp theo server (Tools/Jx2Gen/gen_npcs.py)</summary>',
      '        public static readonly Dictionary<int, Jx2Sort[]> SORTS = new Dictionary<int, Jx2Sort[]>', '        {']
for mid in sorted(SORTS):
    L.append('            [%d] = new[] { %s },' % (mid, ', '.join('new Jx2Sort { Src = %s, Mob = %s, Lo = %d, Hi = %d, Number = %d, Lvl = %d }' % (
        cs(n), cs(SORT_ID[(mid, n)]), lo, hi, c, srv_level(PICK[(mid, n)])) for n, lo, hi, c in SORTS[mid])))
L += ['        };', '',
      '        /// <summary>NPC thành theo tên tiếng Trung: tên Việt, model, vai đoán theo tên</summary>',
      '        public static readonly Dictionary<string, Jx2NpcKind> NPC_BY_NAME = new Dictionary<string, Jx2NpcKind>', '        {']
for n, v in NPC_BY_NAME.items():
    f = ['Name = %s' % (cs(v['name']) if v['name'] else 'null')]
    if v['model']: f.append('Model = %s' % cs(v['model']))
    f.append('Scale = %s' % num(v['scale']))
    if n in ROLE_CONST: f.append('Role = %s' % ROLE_CONST[n])
    elif v['role']: f.append('Role = %s' % cs(v['role']))
    if v['female']: f.append('Female = true')
    L.append('            [%s] = new Jx2NpcKind { %s }, // %s%s' % (cs(n), ', '.join(f), v['disp'] or 'không có model', ' (gần nghĩa)' if v['guess'] else ''))
L += ['        };', '',
      '        /// <summary>',
      '        /// NPC đặt sẵn từng map gốc theo bảng tìm đường của client. Đổi ra ô game: x mps = X·32, y mps = Y·32; px = x mps − origin_mps.x,',
      '        /// py = (y mps − origin_mps.y) / 2 (map.json của jxmap.py export), rồi công thức sim của Tools/Jx2Gen/gen_maps.py.',
      '        /// </summary>',
      '        public static readonly Dictionary<int, Jx2NpcSpot[]> TOWN = new Dictionary<int, Jx2NpcSpot[]>', '        {']
for mid in sorted(TOWN):
    sp = []
    for i in sorted(TOWN[mid]):
        e = TOWN[mid][i]
        if not e.get('cn') or not e.get('pos'): continue
        try: x, y = [int(v) for v in e['pos'].split(',')]
        except ValueError: continue
        sp.append('new Jx2NpcSpot { Name = %s, X = %d, Y = %d }' % (cs(e['cn']), x, y))
    if sp: L.append('            [%d] = new[] { %s },' % (mid, ', '.join(sp)))
L += ['        };', '    }', '}', '']
open(OUT_CS, 'w', encoding='utf8').write('\n'.join(L))

# Danh sách model: khóa, lưới, ani, mtl, texture (;), map JX2 đầu tiên dùng (để chia gói), loại, tên hiển thị
with open(OUT_TSV, 'w', encoding='utf8') as fh:
    fh.write('# khóa\tlưới\tani\tmtl\ttexture\tmap đầu\tloại\tkiểu hiển thị\n')
    for m in sorted(MODELS.values(), key=lambda m: (m['first'], m['key'])):
        fh.write('\t'.join([m['key'], m['mesh'], m['ani'], m['mtl'], ';'.join(m['tex']), str(m['first']), m['kind'], ','.join(m['names'])]) + '\n')

nm = sum(1 for s in MOBS if s['Look'].get('Model'))
print('quái: %d tên, %d MobDef (%d có model, %d boss), %d map có NpcSort' % (len(MOB_BY_NAME), len(MOBS), nm, sum(1 for s in MOBS if s['Boss']), len(SORTS)))
print('NPC thành: %d tên (%d có model, %d có tên Việt, %d có vai), %d map' % (
    len(NPC_BY_NAME), sum(1 for v in NPC_BY_NAME.values() if v['model']), sum(1 for v in NPC_BY_NAME.values() if v['name']),
    sum(1 for v in NPC_BY_NAME.values() if v['role']), len(TOWN)))
print('model cần nhập: %d (thiếu texture %d)' % (len(MODELS), sum(1 for m in MODELS.values() if not any(m['tex']))))
