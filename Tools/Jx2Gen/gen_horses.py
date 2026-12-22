# Sinh Assets/Game/Core/Data/Mounts.cs: bảng thú cưỡi (ngựa) lấy từ bảng vật phẩm ngựa của client JX2.
# Nguồn: /home/tuanpham/personal/jx2-assets/catalog/rules/items/horse.json (trích từ bảng horse của client). Chỉ lấy ngựa thật
# (kiểu hiển thị bắt đầu bằng 马), bỏ thuyền, kiệu, trang phục, binh khí cùng bảng. Dữ liệu gốc là dữ liệu không tin cậy: chỉ đọc
# các trường cần, ép kiểu, bỏ thẻ màu, kẹp độ dài chuỗi.
# Chạy lại: python3 -I Tools/Jx2Gen/gen_horses.py [horse.json] [tệp ra]
# Số cân bằng (tốc chạy thêm, giá ở thương nhân, ngựa thưởng theo cấp) không sinh ở đây: chúng ở Core/Data/MountRules.cs.
import json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = sys.argv[1] if len(sys.argv) > 1 else '/home/tuanpham/personal/jx2-assets/catalog/rules/items/horse.json'
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, '../../Assets/Game/Core/Data/Mounts.cs')

# Mã môn phái yêu cầu của JX2 sang id phái của game; mã lạ thì coi như không giới hạn phái (ghi chú trong tệp sinh)
FACTION = {'6': 'duonggia'}


def clean(s, n=200):
    s = re.sub(r'<color[^>]*>|</color>|<[^>]{0,20}>', '', str(s or ''))
    s = ' '.join(s.split())
    return s[:n]


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def num(v, d=0):
    try:
        f = float(v)
        return f if f == f and abs(f) < 1e9 else d
    except (TypeError, ValueError):
        return d


def icon_key(p):
    """Tên tranh icon lớn: tên tệp .spr bỏ đuôi, chữ thường; ký tự ngoài ASCII đổi thành x (tên tệp PNG trong Resources)"""
    b = str(p or '').replace('/', '\\').split('\\')[-1]
    b = os.path.splitext(b)[0].lower()
    return ''.join(ch if ch < '\x80' and (ch.isalnum() or ch in '_-') else 'x' for ch in b)[:48]


def fmt(v):
    return str(int(v)) if v == int(v) else repr(v)


def main():
    data = json.load(open(SRC, encoding='utf-8'))
    rows, unknown = [], set()
    for x in data.get('items', []):
        if not isinstance(x, dict):
            continue
        st = str(x.get('show_type') or '')
        if not st.startswith('马'):
            continue
        pid = int(num(x.get('particular'), -1))
        if pid < 0:
            continue
        fac = x.get('req_faction')
        sect = FACTION.get(str(fac)) if fac is not None else None
        if fac is not None and sect is None:
            unknown.add(str(fac))
        rows.append({
            'id': 'ma%d' % pid, 'name': clean(x.get('name'), 60), 'desc': clean(x.get('desc')), 'sect': sect,
            'lvl': max(1, num(x.get('req_level'), 1)), 'tier': max(1, num(x.get('tier'), 1)), 'model': clean(st, 8),
            'icon': icon_key(x.get('icon_large') or x.get('icon_small')), 'price': num(x.get('price')),
        })
    ids = [r['id'] for r in rows]
    assert len(ids) == len(set(ids)), 'trùng id ngựa'
    o = []
    o.append('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_horses.py')
    o.append('// Nguồn: catalog/rules/items/horse.json (bảng vật phẩm ngựa của client JX2). Lấy %d ngựa thật (kiểu hiển thị 马..); bỏ thuyền,' % len(rows))
    o.append('//   kiệu, trang phục, binh khí cùng bảng. Lấy nguyên: tên, mô tả (bỏ thẻ màu), cấp yêu cầu, phái yêu cầu (mã 6 là Dương Gia),')
    o.append('//   bậc (tier), kiểu hiển thị (model và texture tra ở bảng hiển thị của client lúc nhập hình), icon lớn, giá gốc.')
    if unknown:
        o.append('//   Mã phái chưa quy đổi (coi như không giới hạn): ' + ', '.join(sorted(unknown)) + '.')
    o.append('// Id là ma<particular> của JX2 (ổn định, save lưu id này). Số cân bằng ở MountRules.cs.')
    o.append('using System.Collections.Generic;')
    o.append('')
    o.append('namespace LacKiem.Data')
    o.append('{')
    o.append('    /// <summary>Một con thú cưỡi (dữ liệu gốc JX2, Mounts.ALL)</summary>')
    o.append('    public sealed class MountDef')
    o.append('    {')
    o.append('        public string Id, Name, Desc;')
    o.append('        /// <summary>Phái được cưỡi (SectId); null là phái nào cũng cưỡi được</summary>')
    o.append('        public string Sect;')
    o.append('        /// <summary>Cấp yêu cầu và bậc ngựa của JX2 (1 tới 4 là ngựa thường, 7 và 9 là ngựa quý)</summary>')
    o.append('        public double Lvl, Tier;')
    o.append('        /// <summary>Kiểu hiển thị JX2 (ví dụ "马02"): phần hình tra model, texture theo khóa này</summary>')
    o.append('        public string Model;')
    o.append('        /// <summary>Tên tranh icon lớn (Runtime: Resources/Icons/Mounts/&lt;Icon&gt;.png); thiếu tranh thì giao diện lấy tranh dự phòng</summary>')
    o.append('        public string Icon;')
    o.append('        /// <summary>Giá gốc của JX2: 100 là ngựa bán ở tiệm, 1 và 0 là ngựa thưởng; chỉ dùng để lọc hàng của thương nhân</summary>')
    o.append('        public double JxPrice;')
    o.append('    }')
    o.append('')
    o.append('    public static partial class Mounts')
    o.append('    {')
    o.append('        /// <summary>Mọi thú cưỡi theo thứ tự của bảng gốc</summary>')
    o.append('        public static readonly List<MountDef> ALL = new List<MountDef>')
    o.append('        {')
    for r in rows:
        o.append('            new MountDef { Id = %s, Name = %s, Desc = %s, Sect = %s, Lvl = %s, Tier = %s, Model = %s, Icon = %s, JxPrice = %s },' % (
            cs(r['id']), cs(r['name']), cs(r['desc']), cs(r['sect']) if r['sect'] else 'null', fmt(r['lvl']), fmt(r['tier']),
            cs(r['model']), cs(r['icon']), fmt(r['price'])))
    o.append('        };')
    o.append('    }')
    o.append('}')
    open(OUT, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
    print('Đã sinh %s: %d ngựa' % (os.path.relpath(OUT), len(rows)))


if __name__ == '__main__':
    main()
