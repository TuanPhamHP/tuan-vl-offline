"""Chỉnh chỗ đặt trong Pack2/bo-tri.json của Tiểu Thế Giới bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 4, mục 11, Chưa chốt điểm 7, 8, bảng điểm lệch dòng 17 tới 19).

bo-tri.json do cong-cu/xuat-moi.py của agent thiết kế sinh ra; tệp này ghi lại phần agent code dời chỗ (không thêm tranh, không
đổi chữ) để chạy lại được sau mỗi lần xuất lại gói tranh:

    python3 -I Tools/Ttg/chinh_bo_tri.py [vào.json] [ra.json]        (mặc định đọc, ghi đè Pack2/bo-tri.json)

1. Vật dời chỗ (VAT): mỗi dòng là (khu, tên tranh, x, y cũ) → (x, y, rộng mới). Vật cũ tìm theo tên và chỗ cũ; đã ở chỗ mới thì bỏ
   qua, nên chạy lại không dời hai lần. Vật dời được chèn lại theo chân y vì mảng vật đã xếp từ sau ra trước.
2. Ruộng: 10 luống × 6 ô trên lưới luống của thiết kế (luống (a, b) cách nhau bước U theo hàng, V theo cột), thứ tự mở để luống mới
   luôn liền cạnh cụm luống đã mở. Màn Linh điền bỏ chỗ luống (1, 0) cũ dưới biển "Linh Phì Hảo Hạng", thêm luống (1, 3) phía trước.
   Map cỡ 3 chỉ vẽ 8 luống (48 ô): hai chỗ luống còn lại của thiết kế nằm đè lên biển đã nướng vào nền map_3.
3. Điểm đứng (cho_dung): bỏ điểm nằm sau, dưới vật ở chỗ mới; thêm điểm lưới vào chỗ vật cũ để lại nếu là đất trống.
"""
import json, os, struct, sys

GOC = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
PACK = os.path.join(GOC, 'Assets', 'Game', 'Art', 'TieuTheGioi', 'Pack2')

# (khu, tranh, x cũ, y cũ, x mới, y mới, rộng mới hoặc None giữ nguyên)
VAT = [
    # Bến Hư Không: cầu tàu ra mép vách đá, thuyền neo cạnh cầu tàu ngoài mép đảo (thuyền không quá 1,5 lần cỡ tranh gốc), biển
    # "Mua Một Tặng Hư Không" đứng ở đầu cầu tàu phía đất liền
    ('ben', 'khu_ben_1', 1180.4, 496.8, 520, 1050, None),
    ('ben', 'thuyen', 526.1, 860.3, 345, 1082, 234),
    ('ben', 'bien_rong', 998.7, 776.7, 760, 990, None),
    # Linh điền: biển "Linh Phì Hảo Hạng" ra góc trước bên phải ruộng, không đè ô; bụi cây nhường chỗ luống phía trước
    ('ruong', 'bien_rong', 2141.4, 841.5, 1865, 1118, 210),
    ('ruong', 'bui', 1447.3, 1242.3, 1560, 1228, None),
    # Phố ẩm thực: hai biển "Ăn No Mới Trả Tiền", "Cháo Ngon Nhất Đảo" chồng lên nhau
    ('an', 'bien_rong', 610.6, 855.3, 540, 850, None),
    # Bãi luyện công: "Cho Thuê Mộc Nhân" chồng lên "Dạy Bay Cấp Tốc", dời ra cạnh hai mộc nhân
    ('vo', 'bien_rong', 695.0, 678.2, 2140, 900, 260),
    # Đan phòng: đèn đá đứng sau biển, ló lên trên mái biển
    ('dan', 'den_da', 561.9, 636.6, 820, 620, None),
    # Khí Phường: cây che gần hết biển gỗ bên lối đi
    ('khi', 'cay_tron', 1216.6, 1108.9, 1070, 1090, None),
    # Vườn dạo, Trường làng: cột đèn đứng sau tháp, sau mái trường, ló lên như mọc trên mái
    ('vuon', 'den', 1872.1, 480.7, 2000, 560, None),
    ('truong', 'den', 1581.0, 314.3, 1990, 880, None),
    # Bệnh xá: biển chữ A che giá thuốc
    ('benh', 'bien_gap', 1414.7, 988.2, 1700, 1000, None),
    # Bãi Trẻ Trâu: biển "Cấm Húc Bờ Rào" khuất sau hố cát, đứng cạnh cổng
    ('trau', 'bien_gap', 1360.6, 565.9, 1330, 478, None),
    # Mỏ: biển gỗ lệch, đèn đá bên phải che một góc; đặt giữa hai đèn
    ('mo', 'cq_bien_ten', 1281.6, 1017.3, 1219, 1017.3, None),
    # Khu dân cư: biển "Nhận Hát Ru" che mặt trước một nhà
    ('cu', 'bien_rong', 1822.3, 918.4, 2000, 960, None),
]

# Lưới luống của thiết kế (suy từ bố trí gốc): ô đầu luống (0, 0), bước ô theo hai trục, bước luống U, V, chân cây so với chân ô
LUOI = {
    'khu': dict(x0=1638.5, y0=520.9, w=172.1, du=(90.0, 45.0), dv=(-90.0, 45.0), dcay=(0.0, -35.1), U=(344.1, 172.1), V=(-244.9, 122.4)),
    'map': dict(x0=1413.2, y0=931.0, w=34.6, du=(18.1, 9.05), dv=(-18.1, 9.05), dcay=(0.0, -7.1), U=(69.2, 34.6), V=(-49.25, 24.6)),
}
# Thứ tự luống: giữa, xuống trái, rồi cột phải; luống thứ 9, 10 của màn khu là (1, 3) và (1, 0)
RUONG_KHU = [(0, 0), (0, 1), (-1, 1), (0, 2), (-1, 2), (0, 3), (1, 1), (1, 2), (1, 3), (1, 0)]
RUONG_MAP = [(0, 0), (0, 1), (-1, 1), (0, 2), (-1, 2), (0, 3), (1, 1), (1, 2)]
MAP_SO_O = {'1': 6, '2': 36, '3': 48}


def mang(L, thu_tu):
    out = []
    for li, (a, b) in enumerate(thu_tu):
        for k in range(6):
            i, j = k % 3, k // 3
            x = L['x0'] + a * L['U'][0] + b * L['V'][0] + i * L['du'][0] + j * L['dv'][0]
            y = L['y0'] + a * L['U'][1] + b * L['V'][1] + i * L['du'][1] + j * L['dv'][1]
            out.append([li * 6 + k + 1, round(x, 1), round(y, 1), L['w'], round(x + L['dcay'][0], 1), round(y + L['dcay'][1], 1)])
    return out


def co_anh(ten):
    with open(os.path.join(PACK, ten + '.png'), 'rb') as f:
        h = f.read(24)
    return struct.unpack('>II', h[16:24])


def khung(v):
    """Vùng người đứng vào thì khuất sau vật: rộng 0,9 vật, từ 0,85 chiều cao lên tới 12 điểm dưới chân"""
    ten = 'loi_12' if v['t'] == 'loi' else v['t'] + ('_3' if v.get('toa') else '')
    w0, h0 = co_anh(ten)
    w = v.get('w') or v['h'] * w0 / h0
    h = w * h0 / w0
    return (v['x'] - w * 0.45, v['y'] - h * 0.85, v['x'] + w * 0.45, v['y'] + 12)


def trong(p, r):
    return r[0] <= p[0] <= r[2] and r[1] <= p[1] <= r[3]


def tren_o(p, ruong):
    """Điểm nằm trên một ô ruộng (mặt ô hình thoi rộng w, cao 0,6w tính cả bờ, nới 10%)"""
    for _, x, y, w, _, _ in ruong or []:
        if abs(p[0] - x) / (w * 0.55) + abs(p[1] - (y - w * 0.3)) / (w * 0.33) <= 1:
            return True
    return False


def nen_khu(kid):
    from PIL import Image
    im = Image.new('RGB', (1792, 888))
    for x in (0, 1):
        im.paste(Image.open(os.path.join(PACK, 'nen_%s_%d.png' % (kid, x))).convert('RGB'), (x * 896, 0))
    return im.resize((2688, 1328), Image.BILINEAR).load()


def la_dat(px, x, y):
    """Cỏ hay lối đi của nền (không phải trời, mây mép đảo)"""
    if not (0 <= x < 2688 and 0 <= y < 1328):
        return False
    r, g, b = px[int(x), int(y)]
    return g - b >= 45 or (r - b >= 50 and r >= 180)


def buoc_luoi(P):
    """Bước lưới điểm đứng (sx, sy): điểm nằm ở (i·sx, j·sy) với i + j chẵn"""
    from collections import Counter
    # láng giềng chéo gần nhất của từng điểm (cả hai thành phần khác 0)
    c = Counter()
    for p in P:
        best = None
        for q in P:
            dx, dy = abs(q[0] - p[0]), abs(q[1] - p[1])
            if dx > 1 and dy > 1 and (best is None or dx * dx + dy * dy < best[0] * best[0] + best[1] * best[1]):
                best = (dx, dy)
        if best:
            c[(round(best[0], 1), round(best[1], 1))] += 1
    return c.most_common(1)[0][0]


def chinh(J):
    bao = []
    moi_theo_khu, cu_theo_khu = {}, {}
    for kid, t, x0, y0, x, y, w in VAT:
        k = next(s for s in J['khu'] if s['id'] == kid)
        da = [v for v in k['vat'] if v['t'] == t and abs(v['x'] - x) < 0.05 and abs(v['y'] - y) < 0.05]
        idx = [i for i, v in enumerate(k['vat']) if v['t'] == t and abs(v['x'] - x0) < 0.05 and abs(v['y'] - y0) < 0.05]
        if not idx:
            if not da:
                raise SystemExit('Không thấy %s ở (%s, %s) trong khu %s' % (t, x0, y0, kid))
            continue
        v = k['vat'].pop(idx[0])
        cu_theo_khu.setdefault(kid, []).append(dict(v))
        v['x'], v['y'] = float(x), float(y)
        if w:
            v['w'] = float(w)
        j = 0
        while j < len(k['vat']) and k['vat'][j]['y'] <= v['y']:
            j += 1
        k['vat'].insert(j, v)
        moi_theo_khu.setdefault(kid, []).append(v)
        bao.append('%s: %s (%s, %s) → (%s, %s)%s' % (kid, t, x0, y0, x, y, ' rộng %s' % w if w else ''))
    # Ruộng
    k = next(s for s in J['khu'] if s['id'] == 'ruong')
    k['ruong'] = mang(LUOI['khu'], RUONG_KHU)
    m = mang(LUOI['map'], RUONG_MAP)
    for c, n in MAP_SO_O.items():
        J['map'][c]['ruong'] = m[:n]
    bao.append('ruộng: màn Linh điền %d ô, map %s ô' % (len(k['ruong']), ', '.join('cỡ %s %d' % (c, n) for c, n in MAP_SO_O.items())))
    # Điểm đứng
    for kid, moi in moi_theo_khu.items():
        k = next(s for s in J['khu'] if s['id'] == kid)
        P = [tuple(p) for p in k['cho_dung']]
        sx, sy = buoc_luoi(P)
        bo = [p for p in P if any(trong(p, khung(v)) for v in moi)]
        P = [p for p in P if p not in bo]
        px = nen_khu(kid)
        goc = P[0]
        them = []
        # Linh điền: chỗ vật cũ nằm trong vùng ruộng (luống 10, lối giữa các luống), không thêm điểm đứng
        for v in (cu_theo_khu[kid] if kid != 'ruong' else []):
            r = khung(v)
            for i in range(int((r[0] - goc[0]) / sx) - 2, int((r[2] - goc[0]) / sx) + 3):
                for j in range(int((r[1] - goc[1]) / sy) - 2, int((r[3] - goc[1]) / sy) + 3):
                    if (i + j) % 2:
                        continue
                    p = (round(goc[0] + i * sx, 1), round(goc[1] + j * sy, 1))
                    if not trong(p, r) or any(trong(p, khung(w)) for w in k['vat']) or tren_o(p, k.get('ruong')):
                        continue
                    if not all(la_dat(px, p[0] + dx, p[1] + dy) for dx, dy in ((0, 0), (-30, 0), (30, 0), (0, -15), (0, 15))):
                        continue
                    if any(abs(p[0] - q[0]) < sx * 0.6 and abs(p[1] - q[1]) < sy * 0.6 for q in P + them):
                        continue
                    them.append(p)
        k['cho_dung'] = [list(p) for p in P + them]
        bao.append('%s: điểm đứng bỏ %d, thêm %d, còn %d' % (kid, len(bo), len(them), len(k['cho_dung'])))
    return bao


def main():
    vao = sys.argv[1] if len(sys.argv) > 1 else os.path.join(PACK, 'bo-tri.json')
    ra = sys.argv[2] if len(sys.argv) > 2 else vao
    with open(vao, encoding='utf8') as f:
        J = json.load(f)
    for d in chinh(J):
        print(d)
    with open(ra, 'w', encoding='utf8') as f:
        f.write(json.dumps(J, ensure_ascii=False, separators=(',', ':')))


if __name__ == '__main__':
    main()
