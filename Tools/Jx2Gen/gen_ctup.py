# Sinh Assets/Game/Core/Data/TrangBiBoCtGen.cs: công thức nâng đồ chiến trường còn dùng của server JX2 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md
# vòng 5 phần 3) từ hai bảng đã trích ở ~/personal/jx2-combat-formula/research/trang-bi-bo/res-chientruong/:
#   ct_up_costs.tsv  giá theo công thức và nhóm ô (nguyên liệu, vàng, tỉ lệ, cường hóa cần, cường hóa ra)
#   ct_up_pairs.tsv  cặp món gốc → món ra (mã game "chi tiết_đặc thù", phe, lưu phái của món ra)
# Chỉ lấy cặp có cả hai món trong Jx2Data/items.tsv (game chỉ có dáng 1, 3) và dòng giá mà mọi nguyên liệu đều có trong game. Cách trả bằng Lôi Hổ
# Tinh Phách của 35, 36 có từ khi có Vạn Kiếm Trũng; 39b (Hàn Tinh Thiết, Thiên Ma Tà Tinh), 40 (Hoang Hỏa Chi Tâm) từ khi có chuỗi Hỏa Phụng.
# Chạy: python3 -I Tools/Jx2Gen/gen_ctup.py
import csv
import os

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RES = os.path.expanduser('~/personal/jx2-combat-formula/research/trang-bi-bo/res-chientruong')
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'TrangBiBoCtGen.cs')

# Mã nguyên liệu server → khóa món hàng của game (task707 là điểm tích lũy chiến trường)
MAT = {
    '2,95,204': 'thien_cang_lenh', '2,1,30370': 'thien_mon_kim_lenh', '2,1,504': 'nu_oa_tinh_thach', '2,1,1009': 'thien_thach_tinh_thach',
    '2,1,30130': 'phi_yen_thach', '2,0,1084': 'thien_quai_thach', '2,1,1067': 'dinh_hon_tttt', '2,1,30229': 'bk_hong_bao',
    '2,1,30230': 'vat_pham_xu', '2,1,30499': 'huan_chuong_anh_hung', '2,1,1006': 'cuu_thien_vo_cuc_don', '2,1,30769': 'hoa_phung_linh',
    '2,1,30687': 'thai_nhat_lenh', '2,1,30770': 'hoa_phung_tinh_hoa', 'task707': 'diem_tich_luy', '2,1,30614': 'loi_ho_tinh_phach',
    '2,0,30073': 'han_tinh_thiet', '2,0,30074': 'thien_ma_ta_tinh', '2,0,30082': 'hoang_hoa_chi_tam',
}
KEEP = {'8', '9', '17', '18', '19', '25', '26', '27', '28', '29', '30', '35', '36', '37', '38', '39', '39b', '40'}


def rows(name):
    with open(os.path.join(RES, name), encoding='utf-8') as f:
        lines = [l for l in f if not l.startswith('#')]
    return list(csv.DictReader(lines, delimiter='\t'))


def num(s):
    s = (s or '').strip().replace('+', '')
    digits = ''.join(ch for ch in s if ch.isdigit() or ch == '.')
    return float(digits) if digits else 0.0


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def fmt(v):
    return str(int(v)) if v == int(v) else repr(v)


def main():
    costs, groups = [], set()
    for r in rows('ct_up_costs.tsv'):
        if r['recipe'] not in KEEP:
            continue
        mats = []
        ok = True
        for part in r['materials'].split(';'):
            if not part.strip():
                continue
            k, n = part.rsplit(':', 1)
            if k.strip() not in MAT:
                ok = False
                break
            mats.append('%s:%s' % (MAT[k.strip()], fmt(float(n))))
        if not ok:
            continue
        need = r['need_plus'].strip()
        plus = 0.0 if not need or 'không' in need.split('(')[0] and not any(ch.isdigit() for ch in need.split('(')[0]) else num(need.split('(')[0])
        costs.append((r['recipe'], r['slot_group'], plus, ';'.join(mats), num(r['vang']), num(r['rate_pct']) or 100, num(r['result_plus'])))
        groups.add((r['recipe'], r['slot_group']))
    ids = set()
    with open(os.path.join(REPO, 'Jx2Data', 'items.tsv'), encoding='utf-8') as f:
        for l in f:
            if not l.startswith('#'):
                ids.add(l.split('\t', 1)[0])
    pairs = []
    for r in rows('ct_up_pairs.tsv'):
        if r['recipe'] not in KEEP or (r['recipe'], r['cost_key']) not in groups:
            continue
        to = r['to_gid']
        fr = r['from_gid'] if r['from_gid'] in ids else ''
        if to not in ids or (r['from_gid'] and not fr):
            continue
        side = 'tong' if r['side'] == 'Tống' else 'lieu' if r['side'] == 'Liêu' else ''
        route = (r['route'] or '').split(' ')[0]   # cột lưu phái ghi "14 Võ Đang Đạo gia": giữ số
        pairs.append('%s|%s|%s|%s|%s|%s' % (r['recipe'], r['cost_key'], fr, to, side, route))
    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_ctup.py (bảng trích ở research/trang-bi-bo/res-chientruong: ct_up_costs.tsv,',
         '// ct_up_pairs.tsv). Công thức nâng đồ chiến trường còn dùng trên server JX2; luật dùng ở Core/Data/TrangBiBoCt.cs, Core/Sim/Game.TrangBiBo.Ct.cs.',
         'namespace LacKiem.Data', '{',
         '    /// <summary>Giá một công thức theo nhóm ô: cường hóa cần (0 là không cần), nguyên liệu "khóa:số;…", vàng JX2, tỉ lệ phần trăm, cường hóa món ra</summary>',
         '    public sealed class CtUpCost { public string Recipe, Group, Mats; public double NeedPlus, Vang, Rate, ResultPlus; }', '',
         '    public static class TrangBiBoCtGen', '    {',
         '        public static readonly CtUpCost[] COSTS =', '        {']
    for c in costs:
        L.append('            new CtUpCost { Recipe = %s, Group = %s, NeedPlus = %s, Mats = %s, Vang = %s, Rate = %s, ResultPlus = %s },'
                 % (cs(c[0]), cs(c[1]), fmt(c[2]), cs(c[3]), fmt(c[4]), fmt(c[5]), fmt(c[6])))
    L += ['        };', '        /// <summary>Cặp món "công thức|nhóm ô|món gốc|món ra|phe món ra|lưu phái món ra" (món gốc trống là đổi bằng nguyên liệu)</summary>',
          '        public static readonly string[] PAIRS =', '        {']
    for i in range(0, len(pairs), 6):
        L.append('            ' + ' '.join(cs(p) + ',' for p in pairs[i:i + 6]))
    L += ['        };', '    }', '}', '']
    with open(OUT, 'w', encoding='utf-8') as f:
        f.write('\n'.join(L))
    print('đã ghi %d dòng giá, %d cặp: %s' % (len(costs), len(pairs), os.path.relpath(OUT, REPO)))


if __name__ == '__main__':
    main()
