# Sinh Assets/Game/Core/Data/WeaponKfGen.cs: ba bảng dòng thuộc tính của Kích hoạt vũ khí cấp 76 chưa giám định (docs/thiet-ke/boss-su-mon.md
# mục 6, script/item/weapon_kaifeng_head.lua SelectAttributeFile) đọc thẳng từ server JX2:
#   settings/item/weapon_kf_common.txt     mức 1, kích hoạt thường
#   settings/item/weapon_kf_skill.txt      mức 2, kích hoạt kỹ
#   settings/item/weapon_kf_dajiangshi.txt mức 3, kích hoạt cao cấp (Đại Tượng Sư)
# Cột: Index, AttributeID (mã dòng của item_attribute.txt, trùng id của Jx2Data/attrs.tsv), AttributeRate (trọng số), LevelRate1..7 (trọng số cấp
# dòng), AttributeType (0 chung, 1 chỉ ngoại công, 2 chỉ nội công), AttributeText. Dòng 1 là tên cột, dòng 2 là dòng hướng dẫn, dữ liệu từ dòng 3.
# Chạy: python3 -I Tools/Jx2Gen/gen_kf.py [thư mục server]
import os
import sys

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRV = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'WeaponKfGen.cs')
FILES = ['weapon_kf_common.txt', 'weapon_kf_skill.txt', 'weapon_kf_dajiangshi.txt']


def rows(name):
    lines = open(os.path.join(SRV, 'settings', 'item', name), 'rb').read().split(b'\n')
    out = []
    for l in lines[2:]:
        f = l.rstrip(b'\r').split(b'\t')
        if len(f) < 11 or not f[1].strip().isdigit():
            continue
        out.append([int(x) for x in f[1:11]])
    return out


def main():
    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_kf.py (settings/item/weapon_kf_common.txt, weapon_kf_skill.txt,',
         '// weapon_kf_dajiangshi.txt của server JX2). Luật Kích hoạt ở Core/Data/WeaponKf.cs, Core/Sim/Game.WeaponKf.cs.',
         'namespace LacKiem.Data', '{',
         '    public static class WeaponKfGen', '    {',
         '        /// <summary>',
         '        /// Ba bảng dòng theo mức kích hoạt (0 thường, 1 kỹ, 2 cao cấp); mỗi hàng { mã dòng (Jx2Attrs id), trọng số, trọng số cấp 1..7, hệ',
         '        /// (0 chung, 1 ngoại công, 2 nội công) }',
         '        /// </summary>',
         '        public static readonly int[][][] ROWS =', '        {']
    total = 0
    for name in FILES:
        rs = rows(name); total += len(rs)
        L.append('            // %s: %d hàng' % (name, len(rs)))
        L.append('            new[]')
        L.append('            {')
        for r in rs:
            L.append('                new[] { %s },' % ', '.join(str(v) for v in r))
        L.append('            },')
    L += ['        };', '    }', '}', '']
    with open(OUT, 'w', encoding='utf-8') as f:
        f.write('\n'.join(L))
    print('đã ghi %d hàng: %s' % (total, os.path.relpath(OUT, REPO)))


if __name__ == '__main__':
    main()
