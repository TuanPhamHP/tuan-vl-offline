# Sinh Assets/Game/Core/Data/ChuyenSinhTrangGen.cs: bộ ngoại trang chuyển sinh của bản KSG (thời trang đợt 2, docs/thiet-ke/thoi-trang.md
# mục 15, vòng T6) từ ~/personal/jx2offline_tuan/extract/server/script/ksgvn/define/define_reborn.lua:
#   g_tbRebornCoats[tầng][hướng] (tầng 6–10 thêm [dáng]): ba món { 0, detail, particular, số, trạng thái, cấp dòng 1, mã dòng 1, ... }; tầng
#   1–5 particular cộng dáng − 1 (lib_reborn.lua KsgReborn:ReceiveCoat), tầng 6–10 ghi riêng từng dáng
#   g_tbRebornCixiuCfg[tầng 9, 10][hướng]: ba uẩn linh 0/148/id, 0/149/id + 4, 0/150/id kèm bộ (dòng ở settings/item/item_inhesion_attr.txt)
#   tbRemoveCoatP của KsgReborn:ReceiveCoat: particular các bộ chuyển sinh đời cũ bị xóa khi nhận bộ mới
# Chỉ dáng 1 (nam tiêu chuẩn), 3 (nữ gợi cảm) như mọi đồ của game. Chạy: python3 -I Tools/Jx2Gen/gen_cstrang.py
import os, re, sys
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'ChuyenSinhTrangGen.cs')
src = open(os.path.join(SRV, 'script/ksgvn/define/define_reborn.lua'), 'rb').read().decode('latin-1')
ROUTE = {'LONGTU': 1, 'HOTU': 2, 'UNGTU': 3, 'PHUNGTU': 4}
BODY = {'BODY_NAM_TIEUCHUAN': 1, 'BODY_NAM_KHOINGO': 2, 'BODY_NU_GOICAM': 3, 'BODY_NU_KIEUNU': 4}

body = src[src.index('g_tbRebornCoats = {'):]
body = body[:body.index('\n}') + 2]
coats = []
for lm in re.finditer(r'\n    \[(\d+)\] = \{(.*?)\n    \},?', body, re.S):
    tang = int(lm.group(1)); blk = lm.group(2)
    for rm in re.finditer(r'\[REBORN_ROUTE_(\w+)\] = (\{.*?\n        \}|\{[^\n]*\}),?', blk, re.S):
        route = ROUTE[rm.group(1)]; rb = rm.group(2)
        per = re.findall(r'\[(BODY_\w+)\] = (\{.*?\} \}),?', rb) or [('ALL', rb)]
        for bk, items in per:
            b = BODY.get(bk, 0)
            for it in re.findall(r'\{ *0, *(\d+), *(\d+), *(\d+), *(\d+), *([-\d, ]+?) *\}', items):
                det, par, rest = int(it[0]), int(it[1]), [int(x) for x in it[4].split(',') if x.strip()]
                lines = ['%d:%d' % (rest[i + 1], rest[i]) for i in range(0, len(rest) - 1, 2) if rest[i] > 0 and rest[i + 1] > 0]
                for bb in ((1, 3) if b == 0 else (b,)):
                    if bb not in (1, 3): continue
                    coats.append((tang, route, bb, '%d_%d' % (det, par + (bb - 1) if b == 0 else par), ','.join(lines)))
cix = {}
cb = src[src.index('g_tbRebornCixiuCfg = {'):]
cb = cb[:cb.index('\n}') + 2]
for lm in re.finditer(r'\[(\d+)\] = \{(.*?)\}', cb, re.S):
    for rm in re.finditer(r'\[REBORN_ROUTE_(\w+)\] = (\d+)', lm.group(2)): cix[(int(lm.group(1)), ROUTE[rm.group(1)])] = int(rm.group(2))
lib = open(os.path.join(SRV, 'script/ksgvn/libs/lib_reborn.lua'), 'rb').read().decode('latin-1')
rem = lib[lib.index('local tbRemoveCoatP = {'):]
rem = [int(x) for x in re.findall(r'\[\d+\] = (\d+) \+ nBodyIndex', rem[:rem.index('}')])]
assert len(coats) == 10 * 4 * 2 * 3, len(coats)
assert len(cix) == 8 and len(rem) == 9
with open(OUT, 'w', encoding='utf-8') as fh:
    fh.write('// Sinh bởi Tools/Jx2Gen/gen_cstrang.py từ script/ksgvn/define/define_reborn.lua và libs/lib_reborn.lua của server JX2, đừng sửa tay.\n')
    fh.write('namespace LacKiem.Data\n{\n    public static partial class ChuyenSinhTrang\n    {\n')
    fh.write('        /// <summary>g_tbRebornCoats: tầng 1–10, hướng (1 Long Tử, 2 Hổ Tử, 3 Ưng Tử, 4 Phụng Tử), dáng 1/3, mã mẫu ngoại trang, dòng "mã:cấp" (item_attribute)</summary>\n')
    fh.write('        public static readonly (int Tang, int Route, int Body, string T, string Lines)[] COATS =\n        {\n')
    for c in sorted(coats):
        fh.write('            (%d, %d, %d, "%s", "%s"),\n' % c)
    fh.write('        };\n')
    fh.write('        /// <summary>g_tbRebornCixiuCfg: tầng 9, 10 kèm ba uẩn linh 148/id, 149/id + 4, 150/id theo hướng</summary>\n')
    fh.write('        public static readonly (int Tang, int Route, int Id)[] CIXIU =\n        {\n')
    for (t, r), i in sorted(cix.items()): fh.write('            (%d, %d, %d),\n' % (t, r, i))
    fh.write('        };\n')
    fh.write('        /// <summary>tbRemoveCoatP: particular (cộng dáng − 1) các bộ chuyển sinh đời cũ, xóa khi nhận bộ mới</summary>\n')
    fh.write('        public static readonly int[] OLD_P = { %s };\n' % ', '.join(map(str, rem)))
    fh.write('    }\n}\n')
print('bộ ngoại trang chuyển sinh: %d món, %d bộ uẩn linh, %d mã bộ cũ → %s' % (len(coats), len(cix), len(rem), os.path.relpath(OUT, REPO)))
