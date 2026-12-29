# Sinh Assets/Game/Core/Data/SkillModsGen.cs: bảng chỉnh chiêu của server JX2 cho dòng đồ, dòng bộ loại chỉnh chiêu (docs/thiet-ke/
# trang-bi-su-mon-chien-truong.md mục 10.2). Luật quy đổi ở Data/SkillMods.cs.
#   ADJUST  bảng settings/skill/skill_adjust.txt (dòng state_skill_adjust trỏ tới: trị bảng chia 10 là cột ID): mã, các chiêu JX2,
#           kiểu (0 hiệu ứng trạng thái của chiêu, 1 thông số chiêu, 2 sát thương), tên thông số, trị cộng thẳng, phần trăm
#   PARENT  chiêu con JX2 → chiêu gốc (game gộp chiêu con vào chiêu gốc, như JueSkill của yếu quyết): chiêu con có tên "<tên gốc> (...)"
#           trong skills.txt, cùng lưu phái; so bằng byte gốc của cột Name nên không vướng lỗi giải mã TCVN3/GBK. Chỉ ghi chiêu con mà
#           skill_adjust.txt hay dòng *_spec của Jx2Data/attrs.tsv nhắc tới
# Chạy: python3 -I Tools/Jx2Gen/gen_skill_mods.py [thư mục server]
import os
import sys

SERVER = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'SkillModsGen.cs')
ATTRS = os.path.join(REPO, 'Jx2Data', 'attrs.tsv')


def num(s):
    s = (s or '').strip()
    try:
        return float(s)
    except ValueError:
        return None


def fmt(v):
    return 'double.NaN' if v is None else (str(int(v)) if v == int(v) else repr(v))


def main():
    # ---- skill_adjust.txt ----
    adjust = []
    with open(os.path.join(SERVER, 'settings', 'skill', 'skill_adjust.txt'), 'rb') as f:
        lines = f.read().replace(b'\r\n', b'\n').split(b'\n')
    head = lines[0].decode('ascii').split('\t')
    I = {h: head.index(h) for h in ('ID', 'SkillID', 'AttriType', 'AttriContent', 'AdjustValue', 'AdjustPercent')}
    for ln in lines[1:]:
        c = ln.decode('ascii').split('\t')
        if len(c) <= I['AdjustPercent'] or num(c[I['ID']]) is None:
            continue
        sk = [int(x) for x in c[I['SkillID']].split(';') if x.strip()]
        adjust.append((int(num(c[I['ID']])), sk, int(num(c[I['AttriType']]) or 0), c[I['AttriContent']].strip(),
                       num(c[I['AdjustValue']]), num(c[I['AdjustPercent']])))

    # ---- chiêu JX2 được nhắc tới: mọi chiêu của skill_adjust, mọi chiêu của dòng *_spec trong attrs.tsv ----
    want = set()
    for a in adjust:
        want.update(a[1])
    with open(ATTRS, encoding='utf-8') as f:
        for ln in f:
            if ln.startswith('#'):
                continue
            c = ln.rstrip('\n').split('\t')
            for mi, ai in ((1, 2), (18, 19), (21, 22)):
                if len(c) > ai and c[mi].endswith(('_spec', '_spec_1', '_spec_2', '_spec_3', '_spec_4', '_spec_5', '_spec_6')):
                    v = num(c[ai])
                    if v:
                        want.add(int(round(v / 10)) >> 16)

    # ---- skills.txt: tên gốc (byte) và lưu phái ----
    with open(os.path.join(SERVER, 'settings', 'skill', 'skills.txt'), 'rb') as f:
        sk_lines = f.read().split(b'\n')
    sh = sk_lines[0].rstrip(b'\r').decode('ascii', 'replace').split('\t')
    K_ID, K_NAME, K_ROUTE = sh.index('ID'), sh.index('Name'), sh.index('Route')
    name, route, by_name = {}, {}, {}
    for ln in sk_lines[1:]:
        c = ln.rstrip(b'\r').split(b'\t')
        if len(c) <= max(K_ID, K_NAME, K_ROUTE):
            continue
        sid = num(c[K_ID].decode('ascii', 'replace'))
        if sid is None:
            continue
        sid = int(sid)
        name[sid] = c[K_NAME].strip()
        route[sid] = c[K_ROUTE].strip()
        by_name.setdefault((name[sid], route[sid]), []).append(sid)
    parent = {}
    for sid in sorted(want):
        n = name.get(sid)
        if n is None or b' (' not in n:
            continue
        base = n.split(b' (')[0].strip()
        cands = by_name.get((base, route[sid]), [])
        if cands:
            parent[sid] = min(cands)

    out = ['// TỆP SINH, đừng sửa tay: python3 -I Tools/Jx2Gen/gen_skill_mods.py (settings/skill/skill_adjust.txt, skills.txt của server JX2).',
           '// Luật quy đổi sang số liệu chiêu của game ở SkillMods.cs (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.2)',
           'namespace LacKiem.Data', '{', '    public static partial class SkillMods', '    {',
           '        /// <summary>Bảng skill_adjust.txt: mã, chiêu JX2, kiểu (0 trạng thái, 1 thông số chiêu, 2 sát thương), thông số, trị cộng thẳng,',
           '        /// phần trăm (NaN là ô trống)</summary>',
           '        static readonly AdjustRow[] ADJUST =', '        {']
    for a in adjust:
        out.append('            new AdjustRow(%d, new[] { %s }, %d, "%s", %s, %s),' % (a[0], ', '.join(str(x) for x in a[1]), a[2], a[3], fmt(a[4]), fmt(a[5])))
    out.append('        };')
    out.append('        /// <summary>Chiêu con JX2 → chiêu gốc cùng tên, cùng lưu phái (chỉ chiêu con mà bảng chỉnh chiêu nhắc tới)</summary>')
    out.append('        static readonly int[][] PARENT =')
    out.append('        {')
    items = ['new[] { %d, %d }' % (k, v) for k, v in sorted(parent.items())]
    for i in range(0, len(items), 8):
        out.append('            ' + ', '.join(items[i:i + 8]) + ',')
    out.append('        };')
    out += ['    }', '}', '']
    with open(OUT, 'w', encoding='utf-8') as f:
        f.write('\n'.join(out))
    print('ADJUST', len(adjust), 'PARENT', len(parent), '->', OUT)


main()
