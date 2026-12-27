# Bảng rà soát chiêu: so bộ chiêu trong game (SkillsJx2.cs sinh từ JX2; bản trước khi sửa và chiêu làm tay cũ để đối chiếu) với dữ liệu JX2 (mô hình ở
# jx2skill.py), kèm động tác (catalog/player_anis.tsv) và hiệu ứng gốc (fx_unity/table.tsv). Ghi jx2-assets/catalog/rules/ra-soat-chieu.md.
# Chạy: python3 -I Tools/Jx2Gen/ra_soat.py [--old <SkillsJx2.cs trước khi sửa>] [--fx-old <table.tsv trước khi sửa>] [--hand-old <Skills.cs còn vt_, dg_>] [--extra <.md>] [--out <tệp .md>]
import os, re, sys, collections, argparse

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import jx2skill as J  # noqa: E402

JX = '/home/tuanpham/personal/jx2-assets'
REPO = os.path.normpath(os.path.join(HERE, '../..'))
ap = argparse.ArgumentParser()
ap.add_argument('--old'); ap.add_argument('--fx-old'); ap.add_argument('--hand-old', help='Skills.cs còn chiêu làm tay vt_*, dg_* (so với chiêu JX2 thay thế)'); ap.add_argument('--extra', help='tệp Markdown chèn sau phần Cơ chế (kết quả kiểm bằng ảnh, sim)'); ap.add_argument('--out', default=os.path.join(JX, 'catalog/rules/ra-soat-chieu.md'))
A = ap.parse_args()
sys.argv = sys.argv[:1]          # gen_skills đọc sys.argv lúc nạp
import gen_skills as GS  # noqa: E402


def split_top(body):
    """Tách 'K = v, K2 = new X { ... }, ...' ở mức ngoài cùng"""
    out, depth, cur, q = [], 0, '', False
    for ch in body:
        if ch == '"': q = not q
        if not q:
            if ch in '{[(': depth += 1
            elif ch in '}])': depth -= 1
            elif ch == ',' and depth == 0: out.append(cur.strip()); cur = ''; continue
        cur += ch
    if cur.strip(): out.append(cur.strip())
    d = {}
    for p in out:
        if ' = ' in p:
            k, v = p.split(' = ', 1); d[k.strip()] = v.strip()
    return d


def parse_defs(path):
    src = open(path, encoding='utf-8').read()
    out = {}
    for m in re.finditer(r'new SkillDef \{ (Id = "[^"]+".*?) \}\)?,\n', src):
        d = split_top(m.group(1)); out[d['Id'].strip('"')] = d
    return out, src


def inner(v):
    m = re.match(r'new \w+(?:<\w+>)? \{ (.*) \}$', v or '')
    return split_top(m.group(1)) if m else {}


def fnum(v, default=None):
    try: return float(v)
    except (TypeError, ValueError): return default


def nbeats(d):
    v = d.get('Beats')
    return len(re.findall(r'new Beat\(', v)) if v else 1


def desc_debuff(d, key='Debuff'):
    b = inner(d.get(key))
    if not b: return ''
    parts = []
    for k, v in b.items():
        if k in ('Good',): continue
        parts.append(k if v == 'true' else '%s %s' % (k, v))
    return ', '.join(parts)


# ---------------- Dữ liệu ----------------
NEW, newsrc = parse_defs(os.path.join(REPO, 'Assets/Game/Core/Data/SkillsJx2.cs'))
OLD, _ = parse_defs(A.old) if A.old else ({}, '')
HANDD, _ = parse_defs(os.path.join(REPO, 'Assets/Game/Core/Data/Skills.cs'))
NOTES = GS.main(write=False)
DB = GS.DB
LEARN = GS.LEARN
# Võ Tông, Đạo Gia: so chiêu JX2 sinh mới với chiêu làm tay cũ cùng tên (bảng LEGACY của gen_skills, dùng chung với SaveFile.V16to17)
HANDOLD, _ = parse_defs(A.hand_old) if A.hand_old else ({}, '')
for hid, j in GS.LEGACY.items():
    if hid in HANDOLD: OLD.setdefault('jx%d' % j, HANDOLD[hid])


def learn_note(gid):
    """Ghi chú cấp học theo script sư phụ JX2: mốc cấp chiêu @ cấp nhân vật, chiêu phải học trước"""
    rec = LEARN.get(int(gid[2:])) if gid[2:].isdigit() else None
    if not rec: return None
    kp = ', '.join('%d@%d' % (a, b) for a, b in rec['kp'])
    req = (' hoặc ' if rec.get('any') else ' và ').join('jx%d cấp %d' % (a, b) for a, b in rec['req'])
    return 'cấp học %s%s%s' % (kp, '; học trước ' + req if req else '', ' (suy ra)' if rec.get('guess') else '')


def ani_table(src, name):
    i = src.index(name); j = src.index('};', i)
    return {m.group(1): re.findall(r'"([^"]+)"', m.group(2)) for m in re.finditer(r'\["(\w+)"\] = new\[\] \{([^}]*)\}', src[i:j])}


ANI = ani_table(newsrc, 'JX2_ANI ='); ANIH = ani_table(newsrc, 'JX2_ANI_HORSE =')
HAVE = collections.defaultdict(set)
for l in open(os.path.join(JX, 'catalog/player_anis.tsv'), encoding='utf-8'):
    f = l.rstrip('\n').split('\t'); HAVE[f[0]].add(f[1])


def fx_table(path):
    t = collections.defaultdict(set)
    if path and os.path.exists(path):
        for l in open(path, encoding='utf-8'):
            f = l.rstrip('\n').split('\t')
            if len(f) > 1: t[f[0]].add(f[1])
    return t


FX = fx_table(os.path.join(JX, 'fx_unity/table.tsv')); FXOLD = fx_table(A.fx_old)
ROLE_VI = {'burst': 'ra chiêu', 'persist': 'bám người', 'fly': 'đạn bay', 'hit': 'trúng', 'target': 'đích', 'vanish': 'tan'}
CAT = collections.OrderedDict([
    ('kind', 'Loại chiêu (Kind) sai'), ('hits', 'Số nhát, nhịp gây sát thương sai'), ('time', 'Thời gian ra đòn, mốc trúng sai'),
    ('geo', 'Tầm, bán kính sai'), ('state', 'Trạng thái kèm theo thiếu hoặc sai'), ('buff', 'Tăng sức (buff) giả hoặc sai'),
    ('zone', 'Thiếu vùng gây sát thương theo nhịp'), ('cd', 'Hồi chiêu sai (chiêu sát khí, bẫy, vùng chồng nhau)'),
    ('util', 'Chiêu tiện ích JX2 bị gán tác dụng giả'), ('fxold', 'Hình cũ dựng bằng code chồng lên hiệu ứng JX2'),
    ('fxmiss', 'Thiếu hiệu ứng gốc JX2'), ('ani', 'Thiếu động tác JX2'), ('hand', 'Chiêu làm tay không có trong JX2 (đã bỏ)'), ('old', 'Chiêu kiểu cũ không có trong JX2 (đã bỏ)'),
])
COUNT = collections.Counter(); FIXED = collections.Counter()


def ani_status(gid, horse):
    names = (ANIH.get(gid) or []) if horse else (ANI.get(gid) or [])
    m = any(n in HAVE['MA_STD'] for n in names); f = any(n in HAVE['FM_SEX'] for n in names)
    return names, m, f


def compare(gid, s, sect):
    """Các mục sai của một chiêu sinh từ JX2: so bản cũ (OLD) với bản mới (NEW) và dữ liệu JX2; trả [(nhóm, mô tả sai, sửa, đã sửa)]"""
    n = NEW.get(gid) or {}; o = OLD.get(gid) or {}
    rows = []
    def add(cat, wrong, fix, done=True):
        rows.append((cat, wrong, fix, done)); COUNT[cat] += 1
        if done: FIXED[cat] += 1
    jmax = max(2, min(20, int(s.get('MaxLevel') or 10)))
    M = J.model(DB, s, jmax)
    kind_n = (n.get('Kind') or '').strip('"'); kind_o = (o.get('Kind') or '').strip('"')
    util = 'utility' in (n.get('Tags') or '')
    hits = M.get('hits_raw') or []
    if o:
        if util and kind_o != 'passive':
            add('util', 'đang là %s với tác dụng giả (%s)' % (kind_o, desc_debuff(o, 'Buff') or 'hệ số tạm'), 'giữ làm bị động không tác dụng (chưa có cơ chế: %s)' % (M['name']))
        elif kind_o != kind_n:
            add('kind', 'loại %s' % kind_o, 'thành %s (UseRange %s, đạn %s, mục tiêu %s)' % (kind_n, M.get('use'), 'bay' if M.get('fly') else 'đứng yên' if M.get('static') else '-', {0: 'bản thân', 1: 'hướng', 2: 'kẻ địch'}.get(M.get('tt'), '-')))
        bo, bn = nbeats(o), nbeats(n)
        tk_o, tk_n = fnum(o.get('Ticks')), fnum(n.get('Ticks'))
        if kind_n not in ('passive', 'buff', 'heal') and (bo != bn or tk_o != tk_n):
            jx = len(hits)
            a = ('%d nhát' % bo) + (' / vùng %g nhịp' % tk_o if tk_o else '')
            b = ('%d nhát' % bn) + (' / vùng %g nhịp mỗi %s giây' % (tk_n, n.get('Every')) if tk_n else '')
            add('zone' if tk_n and not tk_o else 'hits', a, '%s (JX2: %d nhịp trúng một mục tiêu%s)' % (b, jx, ', thức 1 rồi chiêu con' if any(t > 0 for t, _ in hits[1:]) else ''))
        co, cn = fnum(o.get('Cast')), fnum(n.get('Cast'))
        io, inn = fnum(o.get('Impact'), 0.45), fnum(n.get('Impact'), 0.45)
        if kind_n not in ('passive',) and co is not None and cn is not None and (abs(co - cn) > 0.05 or abs(io - inn) > 0.05):
            add('time', 'ra đòn %g giây, trúng ở %d%%' % (co, round(io * 100)), '%g giây, trúng ở %d%% (BurstTime %s khung, nhát đầu khung %s)' % (cn, round(inn * 100), M.get('burst'), round(hits[0][0]) if hits else '-'))
        ro, rn = fnum(o.get('Range')), fnum(n.get('Range')); rao, ran = fnum(o.get('Radius')), fnum(n.get('Radius'))
        if kind_n not in ('passive', 'buff', 'heal') and ((ro is not None and rn is not None and abs(ro - rn) > 0.3) or (rao is not None and ran is not None and abs(rao - ran) > 0.3)):
            add('geo', 'tầm %s, bán kính %s' % (o.get('Range'), o.get('Radius')), 'tầm %s, bán kính %s (UseRange %s, DamageRange %s)' % (n.get('Range'), n.get('Radius'), M.get('use'), (M.get('rad') and round(M['rad'] * 2 * J.UNIT / J.CELL)) or '-'))
        do, dn = desc_debuff(o), desc_debuff(n)
        if do != dn and kind_n not in ('passive',):
            add('state', 'hiệu ứng xấu: %s' % (do or 'không có'), '%s (JX2: %s)' % (dn or 'bỏ', ', '.join(sorted(set(M.get('raw_bad') or []))) or 'không có'))
        bo2, bn2 = desc_debuff(o, 'Buff'), desc_debuff(n, 'Buff')
        if bo2 != bn2 and kind_n in ('buff', 'heal'):
            add('buff', 'tăng sức: %s' % (bo2 or 'không có'), '%s (JX2: %s)' % (bn2 or 'không có', ', '.join(sorted(set(M.get('raw_good') or []))) or '-'))
        cdo, cdn = fnum(o.get('Cd')), fnum(n.get('Cd'))
        if cdo is not None and cdn is not None and abs(cdo - cdn) > 0.5 and kind_n != 'passive':
            add('cd', 'hồi chiêu %g giây' % cdo, '%g giây' % cdn)
    # Động tác
    horse = 'Horse = 2' in (n.get('Horse') and 'Horse = %s' % n.get('Horse') or '')
    if kind_n != 'passive':
        names, m, f = ani_status(gid, horse)
        if not names or (not m and not f):
            add('ani', 'không có clip %s trong bộ đã nướng' % ('/'.join(names) if names else '(bảng chiêu không ghi động tác)'), 'chưa sửa: dùng động tác đánh chung theo vũ khí', False)
    # Hiệu ứng
    if kind_n != 'passive':
        roles = FX.get(gid) or set(); old_roles = FXOLD.get(gid) or set()
        if not roles:
            add('fxmiss', 'không có hiệu ứng JX2 nào nối với chiêu', 'chưa sửa: bảng chiêu client không ghi SFX cho chiêu và chiêu con; dùng hình dựng bằng code', False)
        else:
            had_cast = bool(old_roles & {'burst', 'persist'}); had_hit = bool(old_roles & {'hit', 'target', 'vanish'})
            if not (had_cast and had_hit) or tk_n_or_hits(n):
                add('fxold', 'hình cũ còn vẽ ở pha %s' % ', '.join(x for x, c in (('tụ khí/phát', not had_cast), ('trúng/nổ', not had_hit), ('vùng', bool(fnum(n.get('Ticks'))))) if c or x == 'trúng/nổ'),
                    'SkillFx bỏ mọi hình cũ của chiêu JX2 có hiệu ứng gốc (JxOwn); vùng phát lại hiệu ứng gốc mỗi nhịp (Jx2FxView)')
    return rows, M


def tk_n_or_hits(n):
    return True     # mọi chiêu có hiệu ứng JX2 trước đây đều còn chớp nổ cũ ở mỗi nhát trúng (SkillFx.Hit)


def fmt_row(gid, name, rows, notes):
    if not rows and not notes: return ['| %s | %s | không | — | đúng |' % (gid, name)]
    out = []
    for i, (cat, wrong, fix, done) in enumerate(rows):
        out.append('| %s | %s | %s: %s | %s | %s |' % (gid if i == 0 else '', name if i == 0 else '', CAT[cat], wrong, fix, 'đã sửa' if done else 'chưa'))
    if notes:
        out.append('| %s | %s | ghi chú quy đổi | %s | — | — |' % ('' if rows else gid, '' if rows else name, '; '.join(notes)))
    return out


# ---------------- Ghi ----------------
L = []
L.append('# Rà soát chiêu các phái so với JX2')
L.append('')
L.append('Ngày 21/12/2026. Sinh bằng `python3 -I Tools/Jx2Gen/ra_soat.py` (repo LacKiem) từ `SkillsJx2.cs` mới, bản trước khi sửa, mô hình chiêu `Tools/Jx2Gen/jx2skill.py`, '
         '`catalog/player_anis.tsv` (động tác đã nướng) và `fx_unity/table.tsv` (hiệu ứng gốc đã nối). Cột "đã sửa" là đã sửa trong bộ sinh hoặc lõi; '
         '"chưa" là còn thiếu tài nguyên hoặc chờ chủ dự án quyết. Cách đọc dữ liệu JX2 và chỗ suy đoán ghi ở đầu `jx2skill.py`; mỗi ghi chú quy đổi '
         'có nhãn [C] (đọc thẳng), [Đ] (suy đoán), [quy đổi] (đổi cho hợp lõi game), [chỉnh tay] (bảng OVR trong `gen_skills.py`).')
L.append('')
body = []
ORDER = [2, 3, 4, 14, 15, 8, 9, 6, 31, 20, 21, 11, 12, 17, 18, 23, 32, 25, 26, 27, 29, 30]
per_route = []
for r in ORDER:
    d = DB.route[r]
    body.append('## Route %d: %s' % (r, d['route_name']))
    body.append('')
    inv = {('jx%d' % j): h for h, j in GS.LEGACY.items()}
    if r in (4, 14):
        body.append('Chiêu làm tay %s đã thay bằng chiêu sinh từ JX2 như mọi hệ phái (chủ dự án chốt 21/12/2026): cột "mục sai" so với chiêu làm tay cùng tên; '
                    'bỏ tụ khí, chuỗi liên chiêu, niệm ấn 2,4 giây. Save bản 17 đổi id, giữ cấp đã học.' % ('vt_*' if r == 4 else 'dg_*'))
        body.append('')
    body.append('| id | tên | mục sai | sửa thế nào | đã sửa/chưa |')
    body.append('|---|---|---|---|---|')
    n_sk = 0; n_err = 0
    for s in d['skills']:
        if s['id'] not in LEARN or '(bỏ)' in s['name']: continue
        gid = 'jx%d' % s['id']; n_sk += 1
        rows, M = compare(gid, s, None)
        notes = list(NOTES.get(gid) or [])
        if r in (4, 14) and gid in inv: notes.insert(0, 'thay %s' % inv[gid])
        ln = learn_note(gid)
        if ln: notes.append(ln)
        n_err += len(rows)
        body += fmt_row(gid, s['name'], rows, notes)
    hidden = [x for x in d['skills'] if x.get('is_main') and x['id'] not in LEARN and '(bỏ)' not in x['name'] and '(chiêu' not in x['name']]
    if hidden:
        body.append('')
        body.append('Ẩn khỏi bộ chiêu tới khi có hệ thống Mật Tịch (sư phụ không dạy): ' + ', '.join('%s %s' % ('jx%d' % x['id'], x['name']) for x in hidden) + '.')
    body.append('')
    per_route.append((r, d['route_name'], n_sk, n_err))
# Chiêu kiểu cũ
body.append('## Chiêu đã bỏ')
body.append('')
body.append('| id | tên | lý do | thay bằng | save |')
body.append('|---|---|---|---|---|')
SUGG = {'nm': 'Nga My Phật gia (jx8) hoặc Tục gia (jx9)', 'dm': 'Đường Môn Ám Khí (jx6) hoặc Nhậm Hiệp (jx31)', 'nd': 'Ngũ Độc Tà Hiệp (jx20) hoặc Cổ Sư (jx21)'}
for hid, hd in HANDOLD.items():
    if re.match(r'(nm|dm|nd)\d$', hid):
        COUNT['old'] += 1; FIXED['old'] += 1
        body.append('| %s | %s | bộ chiêu kiểu cũ, không có trong JX2 | bộ chiêu %s | bản 17 bỏ chiêu, trả điểm võ công (trừ tầng 1 đòn thường); nhân vật chọn nhánh miễn phí |' % (hid, (hd.get('Name') or '').strip('"'), SUGG[hid[:2]]))
    elif re.match(r'(vt|dg)_', hid) and hid not in GS.LEGACY:
        COUNT['hand'] += 1; FIXED['hand'] += 1
        body.append('| %s | %s | chiêu làm tay không có trong JX2 | — | bản 17 bỏ chiêu (và Yếu Quyết của nó) |' % (hid, (hd.get('Name') or '').strip('"')))
body.append('| tt1, tt2 | Quyền Cước, Tảo Địa Cước | Tân Thủ, không thuộc JX2: giữ (đòn của nhân vật chưa nhập môn) | — | — |')
body.append('')
# Tóm tắt
L.append('## Tóm tắt')
L.append('')
L.append('| Route | Hệ phái | Số chiêu chính đã rà | Số mục sai |')
L.append('|---|---|---|---|')
tot_sk = tot_err = 0
for r, nm, n_sk, n_err in per_route:
    L.append('| %d | %s | %d | %d |' % (r, nm, n_sk, n_err)); tot_sk += n_sk; tot_err += n_err
L.append('| | Tổng | %d | %d |' % (tot_sk, tot_err))
L.append('')
L.append('| Loại lỗi | Số mục | Đã sửa |')
L.append('|---|---|---|')
for k, v in CAT.items():
    L.append('| %s | %d | %d |' % (v, COUNT[k], FIXED[k]))
L.append('')
L.append('## Cơ chế và quy đổi')
L.append('')
L.append('- Nhịp gây sát thương: thức 1 đánh `skill_missle_num` nhát cách nhau `MissleGenerateData` khung từ `MissleWaitTime`; chiêu con `NextSkillID` bắt đầu sau `skill_nextskill_wait_time` khung tính từ lúc tung chiêu cha. Khớp mô tả client ("Thức thứ 1 … tấn công [=skill_missle_num] lần, Thức thứ 2 …") và độ dài động tác: Khu Xà Côn Pháp nhát ở khung 2, 6, 15 trong động tác 21 khung (1,2 giây); Đả Cẩu Bổng Pháp khung 4, 9, 14, 19, 26 trong 33 khung (1,8 giây); Giáng Long 17 chưởng ở khung 3..67 rồi rồng ở khung 72 trong 90 khung (5 giây).')
L.append('- Thời gian ra đòn = `skill_burst_time` (hoặc `BurstTime`) / 18, kẹp 0,5..5 giây, kéo dài nếu nhát cuối muộn hơn; mốc trúng (`Impact`) = khung nhát đầu / tổng khung. Chiêu sinh từ JX2 không nhân `CHANT_DMG` nữa (mốc trúng không phải niệm ấn).')
L.append('- Hệ số (đợt 2, chủ dự án chốt 21/12/2026): cộng đủ từng nhát như JX2, mỗi nhịp mang đúng hệ số nhát đó (bỏ nguyên tắc "tổng một lần tung = thức 1" và phép nhân giữ sát thương mỗi giây). Quy đổi X% × 1,5 + Z × 3 / 800: đòn thường JX2 (100% mỗi 17 khung) bằng đúng sát thương mỗi giây của đòn thường trong lõi (0,95 ÷ ATK_SPEED mỗi 1,5 giây); quy đổi cũ 0,5 làm hầu hết chiêu yếu hơn đòn thường. Trần mỗi nhát 24 (cấp cao nhất 30), sàn cả lần tung 1,2; vùng theo nhịp kẹp 6 mỗi nhịp, cả vùng cộng đủ.')
L.append('- Cấp học: bảng `SKILLS` trong script sư phụ phía server (21 tệp `script/<khu>/<phái>/npc/*.lua`, mã GBK, chỉ đọc), trích ra `catalog/rules/skill-learn.json` bằng `Tools/Jx2Gen/jx2learn.py`: mỗi chiêu có các mốc [cấp chiêu, cấp nhân vật, kinh nghiệm, cống hiến sư môn] và chiêu phải học trước (quan hệ và/hoặc). `SkillDef.Lv` giữ cấp nhân vật cho từng cấp chiêu (nội suy giữa mốc; quá mốc cuối sư phụ dạy, như trấn phái cấp 6 đến 20, mỗi cấp chiêu thêm tối đa 3 cấp tới 125), `SkillDef.Req`/`ReqAny` là chiêu học trước (lý do "req" ở `LearnWhy`). Kinh nghiệm, cống hiến sư môn của JX2 chưa dùng (game giữ giá học theo `Economy.SkillUpCost`). Nhậm Hiệp không có script sư phụ trong bản server này: cấp học suy theo bậc ghi ở mô tả chiêu và mốc của Huyết Nhân, Kiếm Tôn (ghi "suy ra").')
L.append('- Bộ chiêu chính = đúng các chiêu sư phụ dạy: biến thể Mật Tịch (bản Mật Tịch, bản nâng, Vô Song: 3 chiêu mỗi hệ phái) và chiêu con lọt vào danh sách (Bá Vương Tường Phụng Tiễn Vũ Mao 556) ẩn tới khi có hệ thống Mật Tịch. Võ Tông, Đạo Gia sinh như mọi hệ phái (id nhánh giữ `votong`, `daogia`), bộ kiểu cũ nm, dm, nd bỏ hẳn; save bản 17 đổi id và trả điểm.')
L.append('- Vùng: đạn đứng yên sống ít nhất hai lần `missle_damage_interval` (Bất Động Minh Vương Chú 2 nhịp mỗi 3 giây, Ngũ Lôi Chính Pháp Phù 7 nhịp, khói độc 15 nhịp), trận kỳ Minh Giáo (đạn loại 4, mỗi `Param1` khung phát chiêu con ghi ở `missle_param2`), bẫy Đường Môn (đặt dưới chân mục tiêu, hồi chiêu tối thiểu 6 giây), dòng nhịp dài hơn khoảng 4 giây (cầm khúc Nga My Tục gia, vũ đạo Thúy Yên, chiêu sát khí kéo dài) thành vùng quanh thân, hồi chiêu không ngắn hơn thời gian vùng.')
L.append('- Trạng thái: `skill_effect_persist_time` là giây; xác suất từ `probability_factor_x` hoặc `common_probability`; choáng, ngủ, hỗn loạn, tê liệt, mê hoặc, áp chế thành Stun; định thân thành Root; làm chậm thành Slow; giảm tốc đánh, tốc xuất chiêu thành AtkSlow; giảm công, giảm phòng, giảm né thành AtkP, DefP, Dodge âm; độc, chảy máu, mất máu theo giây thành Dps. Lõi chỉ có một xác suất cho cả hiệu ứng xấu: khống chế dưới 20% đi kèm hiệu ứng luôn dính thì bỏ khống chế (ghi ở dòng chiêu).')
L.append('- Lõi (Game.Combat.cs): đẩy lùi và kéo về dùng chung cho đòn cận chiến, quanh thân, nổ vùng, lướt (`PushPull`); lướt không sát thương vẫn gây hiệu ứng xấu (Mê Tung Thuấn Bộ định thân); chiêu hồi máu không có sát thương không chạm quái; hiệu ứng xấu có xác suất của đạn, vùng còn lại sau khi đòn đã dứt gieo mỗi lần trúng (`procRng`).')
L.append('- Chiêu sát khí (tốn `cost_momentum`): `SkillDef.Sk` theo từng cấp (bảng `LvTab["Sk"]`), không hồi chiêu (lõi giữ tối thiểu 1 giây), không nội lực; luật tích, tiêu ở `Sim/Game.SatKhi.cs` (docs/thiet-ke/sat-khi.md).')
L.append('- Hiệu ứng: `SkillFx` không vẽ hình dựng bằng code ở mọi pha (tụ khí, phát, trúng, dư âm, vùng) của chiêu sinh từ JX2 đã có hiệu ứng gốc; `Jx2FxView` phát lại hiệu ứng gốc ở mỗi nhịp của vùng. `gen_fx.py` lần thêm chiêu con theo mô hình chiêu (xung kích, thú nuôi, lan tỏa, trận kỳ).')
L.append('')
if A.extra and os.path.exists(A.extra): L += open(A.extra, encoding='utf-8').read().rstrip('\n').split('\n') + ['']
open(A.out, 'w', encoding='utf-8').write('\n'.join(L + body) + '\n')
print('ghi %s: %d chiêu, %d mục' % (A.out, tot_sk, tot_err))
for k, v in CAT.items(): print('  %-60s %4d  đã sửa %d' % (v, COUNT[k], FIXED[k]))
