# Sinh icon cho các thẻ của Tủ áo Thiên Biến Tiếu còn chỉ có chữ (docs/thiet-ke/thoi-trang.md mục 10, 15.7):
#   - icon từng uẩn linh (món 0/148, 149, 150 của settings/item/cixiu.txt, cột icon lớn \image\item\wenshi\emb_cap|cloth|shoe<n>a0.spr)
#   - icon hộp ngoại trang và túi trang sức của Tiệm quyến rũ (món 2/1/31127–31129, 2/1/315xx; cột "Hiện hình lớn" của other.txt)
#   - icon túi ngoại trang của thẻ Phong Hoa (món 2/1/x của PhongHoaGen.cs, mục 15.8; cũng cột "Hiện hình lớn" của other.txt)
# Tranh lấy đúng tranh lớn của client JX2 (catalog/rules/items/*.json của jx2-assets, bung từ pak bằng tools/map), không vẽ mới. Mỗi tranh
# một tệp Assets/Game/Art/Icons/Resources/Icons/TuAo/u<mã băm đường dẫn>.png như icon thú cưỡi (gen_horses.py), meta chép mẫu icon ngựa.
# Bảng khóa ở Assets/Game/Runtime/UI/Panels/TuAoArtGen.cs (mã uẩn linh UlDef.T → icon, mã hàng JX2 của Tiệm quyến rũ → icon).
# Dữ liệu gốc là dữ liệu không tin cậy: chỉ đọc đường dẫn tranh, kẹp độ dài, kiểm khóa trước khi ghi.
# Chạy lại: python3 -I Tools/Jx2Gen/gen_tuao_icons.py [thư mục jx2-assets]
import json
import os
import re
import sys
import uuid

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
ICONS = os.path.join(REPO, 'Assets/Game/Art/Icons/Resources/Icons/TuAo')
MOUNT_META = os.path.join(REPO, 'Assets/Game/Art/Icons/Resources/Icons/Mounts/horse_07a0.png.meta')
OUT = os.path.join(REPO, 'Assets/Game/Runtime/UI/Panels/TuAoArtGen.cs')
ULS = os.path.join(REPO, 'Assets/Game/Core/Data/ThoiTrangData.cs')
TQR = os.path.join(REPO, 'Assets/Game/Core/Data/TiemQuyenRuGen.cs')
PH = os.path.join(REPO, 'Assets/Game/Core/Data/PhongHoaGen.cs')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'map'))
from jxpak import Packs, jxhash  # noqa: E402
from spr import Spr  # noqa: E402

KEY = re.compile(r'^[0-9]{1,3}_[0-9]{1,6}$')
JX = re.compile(r'^[0-9]{1,3},[0-9]{1,3},[0-9]{1,6}$')


def load(name):
    d = json.load(open(os.path.join(ROOT, 'catalog', 'rules', 'items', name), encoding='utf-8'))
    return d.get('items') or d.get('rows') or []


def spr_path(p):
    p = str(p or '').strip()[:200]
    return p if p.lower().endswith('.spr') else ''


def main():
    P = Packs()
    meta_tpl = open(MOUNT_META, encoding='utf-8').read()
    os.makedirs(ICONS, exist_ok=True)
    done = {}

    def icon(path):
        """Bung tranh lớn path ra PNG; trả khóa u<mã băm>, không có trong pak thì None"""
        if not path:
            return None
        key = 'u%08x' % jxhash(path)
        if key in done:
            return key if done[key] else None
        data = P.read(path)
        ok = False
        if data:
            try:
                im = Spr(data).image(0, full=True).convert('RGBA')
                im.save(os.path.join(ICONS, key + '.png'), optimize=True)
                mp = os.path.join(ICONS, key + '.png.meta')
                if not os.path.exists(mp):
                    m = re.sub(r'guid: [0-9a-f]{32}', 'guid: ' + uuid.uuid4().hex, meta_tpl).replace('horse_07a0', key)
                    open(mp, 'w', encoding='utf-8').write(m)
                ok = True
            except Exception as e:  # tranh hỏng: bỏ, giao diện lấy ô chữ
                print('không giải được', path, e, file=sys.stderr)
        done[key] = ok
        return key if ok else None

    # Uẩn linh của game (UlDef.T trong ThoiTrangData.ULS), tra icon lớn theo detail, particular của cixiu.txt
    want = sorted(set(re.findall(r'new UlDef\(\d+, "[^"]*", "(\d+_\d+)"', open(ULS, encoding='utf-8').read())))
    cix = {}
    for r in load('cixiu.json'):
        try:
            if int(r.get('genre', -1)) == 0:
                cix['%d_%d' % (int(r['detail']), int(r['particular']))] = spr_path(r.get('icon_large')) or spr_path(r.get('icon_small'))
        except (KeyError, TypeError, ValueError):
            continue
    ul, miss = {}, []
    for t in want:
        k = icon(cix.get(t))
        if k:
            ul[t] = k
        else:
            miss.append(t)

    # Hàng hộp, túi của Tiệm quyến rũ và thẻ Phong Hoa (món 2/1/x), tra tranh lớn của other.txt
    wares = sorted(set(j for f in (TQR, PH) for j in re.findall(r'"(2,1,\d+)"', open(f, encoding='utf-8').read())))
    oth = {}
    for r in load('other.json'):
        try:
            g, d, p = int(r.get('Loại hình chính')), int(r.get('Loại hình phụ')), int(r.get('Phân loại chi tiết'))
        except (TypeError, ValueError):
            continue
        if g == 2 and d == 1:
            oth.setdefault('2,1,%d' % p, spr_path(r.get('Hiện hình lớn trên giao diện')) or spr_path(r.get('Hiện hình nhỏ trên giao diện')))
    ware = {}
    for j in wares:
        k = icon(oth.get(j))
        if k:
            ware[j] = k
        else:
            miss.append(j)

    o = ['// Sinh bởi Tools/Jx2Gen/gen_tuao_icons.py từ cixiu.txt, other.txt của client JX2, đừng sửa tay.',
         'using System.Collections.Generic;', '', 'namespace LacKiem.Runtime.UI', '{', '    static partial class TuAoArt', '    {',
         '        /// <summary>Mã uẩn linh (UlDef.T) → tên icon lớn trong Resources/Icons/TuAo (%d uẩn linh, %d tranh)</summary>' % (len(ul), len(set(ul.values()))),
         '        static readonly Dictionary<string, string> UL = new Dictionary<string, string>', '        {']
    for t in sorted(ul, key=lambda s: tuple(int(x) for x in s.split('_'))):
        assert KEY.match(t)
        o.append('            ["%s"] = "%s",' % (t, ul[t]))
    o += ['        };',
          '        /// <summary>Mã hàng JX2 của Tiệm quyến rũ (hộp ngoại trang, túi trang sức) và thẻ Phong Hoa (túi ngoại trang) → tên icon lớn trong Resources/Icons/TuAo</summary>',
          '        static readonly Dictionary<string, string> WARE = new Dictionary<string, string>', '        {']
    for j in wares:
        if j in ware:
            assert JX.match(j)
            o.append('            ["%s"] = "%s",' % (j, ware[j]))
    o += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf-8').write('\n'.join(o))
    print('uẩn linh có icon %d/%d, hàng Tiệm quyến rũ và thẻ Phong Hoa %d/%d, %d tranh' % (len(ul), len(want), len(ware), len(wares), sum(1 for v in done.values() if v)))
    if miss:
        print('không có tranh:', ' '.join(miss))


if __name__ == '__main__':
    main()
