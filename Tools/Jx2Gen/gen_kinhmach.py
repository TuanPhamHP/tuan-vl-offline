#!/usr/bin/env python3
"""Sinh Assets/Game/Core/Data/KinhMachData.cs: 66 huyệt Kinh mạch JX2 (mạch, tên, vị trí trên bảng, huyệt trước, chân khí mỗi tầng,
thuộc tính và trị tầng 1..6, kỹ năng huyệt cuối mạch).

Nguồn: bảng trích ~/personal/jx2-combat-formula/research/kinh-mach/huyet-vi.tsv (từ settings/player/meridian/meridian_node.txt,
meridian_connection.txt, meridian_attrib.txt của server JX2 offline; chuỗi TCVN3 đã giải); lời dẫn 66 huyệt Art/_Example/kinh-mach/mo-ta-huyet.tsv
và đường nối vuông góc Art/_Example/kinh-mach/duong-noi.json của agent thiết kế (docs/thiet-ke/giao-dien/kinh-mach.md mục 1.6, 2.3).
Chạy: python3 -I Tools/Jx2Gen/gen_kinhmach.py
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from linename import atk_pct  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.expanduser('~/personal/jx2-combat-formula/research/kinh-mach/huyet-vi.tsv')
OUT = os.path.join(ROOT, 'Assets/Game/Core/Data/KinhMachData.cs')
DESC = os.path.join(ROOT, 'Art/_Example/kinh-mach/mo-ta-huyet.tsv')
CONN = os.path.join(ROOT, 'Art/_Example/kinh-mach/duong-noi.json')
MACH = ['Nhậm Mạch', 'Đốc Mạch', 'Đới Mạch', 'Xung Mạch']


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def nums(s):
    return [float(x) for x in s.split('/')] if s and s.strip() else []


def attr(field, vals):
    """'199 state_x: mô tả %d' → (magic, mô tả, kỹ năng, trị); None khi trống"""
    if not field or not field.strip():
        return None
    m = re.match(r'(\d+)\s*([A-Za-z0-9_]*)\s*:\s*(.*)$', field.strip())
    if not m:
        raise SystemExit('không đọc được thuộc tính: ' + field)
    magic, desc = m.group(2), m.group(3).strip()
    skill = 0
    if magic == 'SKILL_ATTR':
        sm = re.search(r'kỹ năng (\d+) ([^,]+)', desc)
        skill, desc = int(sm.group(1)), sm.group(2).strip()
    elif magic == 'state_npc_event_2_magic':
        desc = desc.split(' — ')[0].strip()
    elif magic == 'DUMMY_ATTR' or magic == '':
        pass
    v = nums(vals)
    return magic, desc, skill, v


def main():
    rows = [ln.rstrip('\n').split('\t') for ln in open(SRC, encoding='utf8')][1:]
    ndesc = {int(a): b.strip() for a, b in (ln.rstrip('\n').split('\t', 1) for ln in open(DESC, encoding='utf8') if ln.strip())}
    out = []
    for f in rows:
        if len(f) < 14:
            continue
        nid = int(f[0]); mach = MACH.index(f[1]); x, y = (int(v) for v in f[3].split(';'))
        pre = [] if f[5].strip() in ('', '-') else [int(v) for v in f[5].split(',')]
        qi = nums(f[7]); assert len(qi) == 6, f
        attrs = [a for a in (attr(f[10], f[11]), attr(f[12], f[13])) if a and a[0] != 'DUMMY_ATTR' and a[0] != '']
        parts = []
        for magic, desc, skill, v in attrs:
            vv = v if len(v) == 6 else (v + [0] * 6)[:6]
            parts.append('new KmAttr { Magic = %s, Desc = %s, Skill = %d, V = new double[] { %s } }' % (
                cs(magic), cs(desc), skill, ', '.join('%g' % x for x in vv)))
        out.append('            new KmNode { Id = %d, Mach = %d, Name = %s, X = %d, Y = %d, Pre = new int[] { %s }, Qi = new double[] { %s }, Attrs = new KmAttr[] { %s }, Desc = %s },' % (
            nid, mach, cs(f[2]), x, y, ', '.join(str(p) for p in pre), ', '.join('%g' % q for q in qi), ', '.join(parts), cs(ndesc[nid])))
    assert len(out) == 66 and len(ndesc) == 66, (len(out), len(ndesc))
    # Đường nối: mỗi cặp huyệt trước → huyệt sau phải khớp đúng một dòng của duong-noi.json
    noi = json.load(open(CONN, encoding='utf8'))['noi']
    pairs = {(int(p), int(f[0])) for f in rows if len(f) >= 14 and f[5].strip() not in ('', '-') for p in f[5].split(',')}
    got = {(int(a[0]), int(a[1])) for a in noi}
    assert got == pairs, ('đường nối lệch huyệt trước', sorted(pairs - got), sorted(got - pairs))
    conns = ['            new KmConn { From = %d, To = %d, Kind = "%s", Mark = %d },' % (a[0], a[1], a[2], a[3] if len(a) > 3 else 0) for a in noi]
    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_kinhmach.py (bảng trích ở research/kinh-mach/huyet-vi.tsv, từ',
         '// settings/player/meridian/*.txt của server JX2 offline). Luật dùng ở Core/Data/KinhMach.cs, Core/Sim/Game.KinhMach.cs.',
         'namespace LacKiem.Data', '{', '    public static partial class KinhMach', '    {',
         '        /// <summary>66 huyệt: mạch (0 Nhậm, 1 Đốc, 2 Đới, 3 Xung), tên, ô trên bảng, huyệt trước nối vào, chân khí mỗi tầng 1..6, thuộc tính</summary>',
         '        public static readonly KmNode[] NODES =', '        {'] + out + ['        };', '',
         '        /// <summary>Đường nối vẽ trên bảng: huyệt trước, huyệt sau, kiểu (T thẳng, ND, DN, NDN, DND), mốc (cột hay hàng chỗ rẽ)</summary>',
         '        public static readonly KmConn[] CONNS =', '        {'] + conns + ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write(atk_pct('\n'.join(L)))
    print('ghi', OUT, len(out), 'huyệt')


if __name__ == '__main__':
    main()
