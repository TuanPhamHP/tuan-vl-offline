# ĐÃ BỎ (chủ dự án 22/12/2026 thấy xấu, quay lại hiệu ứng gốc to gấp đôi): gen_fx.py không gọi tệp này nữa, giữ lại để tham khảo.
# Hiệu ứng chiêu dựng lại theo kiểu Võ Lâm 2 bản mobile (chủ dự án chọn 22/12/2026, đối chiếu video hướng dẫn Dương Gia cung):
# mũi tên là vệt sáng dài trắng có quầng màu, trúng thì nổ sao bốn cánh kèm quầng sáng trên đất. Client PC không có tranh của bản
# mobile, nên tranh ở đây vẽ bằng code (tex_m/), phần tử và track viết theo định dạng .fxt của gen_fx.py để Jx2FxImport nhập chung.
# gen_fx.py gọi apply(OUT) sau khi sinh bảng gốc: hiệu ứng ở đây thay đúng vai (fly, hit, vanish) của chiêu có trong OVERRIDES.
# Chạy riêng để sinh lại: python3 -I Tools/Jx2Gen/fx_mobile.py [thư mục fx_unity]
import os, sys, math
from PIL import Image

# ---------- Tranh ----------

def _arrow(path, w=64, h=512):
    """Vệt mũi tên dọc: đầu (mép trên) sáng nhất, có mũi nhọn, đuôi mờ dần; lõi trắng mảnh, quầng rộng mờ hai bên"""
    im = Image.new('RGBA', (w, h)); px = im.load(); cx = (w - 1) / 2
    for y in range(h):
        t = y / (h - 1)                      # 0 ở đầu, 1 ở cuối đuôi
        along = 1.0 if t < 0.08 else max(0.0, 1 - (t - 0.08) / 0.92) ** 1.6
        head = max(0.0, 1 - y / 40.0)        # mũi nhọn: rộng dần từ đỉnh xuống 40 điểm ảnh
        for x in range(w):
            d = abs(x - cx)
            core = math.exp(-(d / (1.6 + 5 * (1 - head) * (y < 40))) ** 2)
            glow = 0.45 * math.exp(-(d / 11.0) ** 2)
            tip = 1.0 if (y < 40 and d < (y / 40.0) * 9) else 0.0
            a = min(1.0, (core + glow) * along + tip * 0.9)
            px[x, y] = (255, 255, 255, int(255 * a))
    im.save(path)


def _glow(path, n=128):
    im = Image.new('RGBA', (n, n)); px = im.load(); c = (n - 1) / 2
    for y in range(n):
        for x in range(n):
            r = math.hypot(x - c, y - c) / c
            px[x, y] = (255, 255, 255, int(255 * max(0.0, 1 - r) ** 2.2))
    im.save(path)


def _star(path, n=256):
    """Sao bốn cánh: hai vệt mảnh chéo vuông góc giảm dần ra hai đầu, giữa là quầng tròn"""
    im = Image.new('RGBA', (n, n)); px = im.load(); c = (n - 1) / 2
    for y in range(n):
        for x in range(n):
            dx, dy = (x - c) / c, (y - c) / c
            ray = max(math.exp(-(dy / 0.025) ** 2) * max(0.0, 1 - abs(dx)) ** 1.5,
                      math.exp(-(dx / 0.025) ** 2) * max(0.0, 1 - abs(dy)) ** 1.5)
            core = max(0.0, 1 - math.hypot(dx, dy) / 0.35) ** 2
            px[x, y] = (255, 255, 255, int(255 * min(1.0, ray + core)))
    im.save(path)


def _ring(path, n=256):
    im = Image.new('RGBA', (n, n)); px = im.load(); c = (n - 1) / 2
    for y in range(n):
        for x in range(n):
            r = math.hypot(x - c, y - c) / c
            px[x, y] = (255, 255, 255, int(255 * math.exp(-((r - 0.82) / 0.09) ** 2) * (r <= 1)))
    im.save(path)


# ---------- Phần tử ----------
# el: loại (2 tứ giác dựng, 1 nằm đất, 5 luôn quay về máy quay), cộng sáng, cỡ W×H (cm), số khung 1; track: (ms, ...)

def _el(kind, w, h, tex, pos, col, scl, rot=((0, 0),)):
    L = ['el %d 1 0 %g %g 0 16 0 4 0 1 1 1 1000 0 0 %s -' % (kind, w, h, tex)]
    L.append('tr pos %d %s' % (len(pos), ' '.join('%g %g %g %g' % p for p in pos)))
    L.append('tr rot %d %s' % (len(rot), ' '.join('%g %g' % r for r in rot)))
    L.append('tr color %d %s' % (len(col), ' '.join('%g %g %g %g %g' % c for c in col)))
    L.append('tr scale %d %s' % (len(scl), ' '.join('%g %g %g %g' % s for s in scl)))
    L.append('tr visible 1 0 1')
    L.append('tr pivot 1 0 0 0 0')
    return L


def _arrow_fx(name, bundle, tex, rgb, length, width):
    """Đạn bay (lặp): trục +Y là hướng bay (Jx2FxView đặt nằm theo hướng bay); đầu mũi tên ở gốc đạn"""
    r, g, b = rgb
    L = ['fx %s 400 0 %d' % (name, bundle)]
    y = 10 - length / 2
    L += _el(2, width, length, tex['arrow'], [(0, 0, y, 0)], [(0, 255, 255, 255, 255)], [(0, 1, 1, 1)])               # lõi trắng
    L += _el(2, width * 3.2, length * 1.1, tex['arrow'], [(0, 0, y - 10, 0)], [(0, r, g, b, 150), (200, r, g, b, 110), (400, r, g, b, 150)], [(0, 1, 1, 1)])  # quầng màu
    L += _el(5, width * 4, width * 4, tex['glow'], [(0, 0, 10, 0)], [(0, r, g, b, 200), (200, 255, 255, 255, 230), (400, r, g, b, 200)], [(0, 1, 1, 1), (200, 1.25, 1.25, 1), (400, 1, 1, 1)])  # chớp ở mũi
    return L


def _burst_fx(name, bundle, tex, rgb, size, ms, ground=True):
    """Nổ khi trúng: sao bốn cánh trắng to dần rồi tắt, quầng màu, vòng sóng trên đất (cỡ theo size cm)"""
    r, g, b = rgb
    L = ['fx %s %d 0 %d' % (name, ms, bundle)]
    k = ms / 600.0
    L += _el(5, size, size, tex['star'], [(0, 0, 70, 0)], [(0, 255, 255, 255, 255), (int(180 * k), 255, 255, 255, 220), (int(420 * k), 255, 255, 255, 0)],
             [(0, 0.35, 0.35, 1), (int(120 * k), 1.0, 1.0, 1), (int(420 * k), 1.25, 1.25, 1)], [(0, 0), (int(420 * k), 0.25)])
    L += _el(5, size * 0.75, size * 0.75, tex['star'], [(0, 0, 70, 0)], [(0, r, g, b, 230), (int(300 * k), r, g, b, 120), (int(500 * k), r, g, b, 0)],
             [(0, 0.5, 0.5, 1), (int(300 * k), 1.1, 1.1, 1)], [(0, 0.785), (int(500 * k), 1.1)])
    L += _el(5, size * 0.9, size * 0.9, tex['glow'], [(0, 0, 60, 0)], [(0, r, g, b, 255), (int(250 * k), r, g, b, 200), (ms, r, g, b, 0)],
             [(0, 0.4, 0.4, 1), (int(150 * k), 1.0, 1.0, 1), (ms, 1.2, 1.2, 1)])
    if ground:
        L += _el(1, size * 1.1, size * 1.1, tex['glow'], [(0, 0, 2, 0)], [(0, r, g, b, 230), (int(300 * k), r, g, b, 160), (ms, r, g, b, 0)],
                 [(0, 0.5, 0.5, 1), (ms, 1.3, 1.3, 1)])
        L += _el(1, size, size, tex['ring'], [(0, 0, 3, 0)], [(0, 255, 255, 255, 220), (int(400 * k), r, g, b, 120), (ms, r, g, b, 0)],
                 [(0, 0.3, 0.3, 1), (ms, 1.6, 1.6, 1)])
    return L


GOLD, WHITE, CYAN, VIOLET = (255, 196, 60), (235, 245, 255), (110, 230, 255), (190, 150, 255)

# chiêu → {vai: (hàm, tham số)}; vai hit/vanish đều là chỗ trúng (Jx2FxView lấy hit, rồi target, rồi vanish)
OVERRIDES = {
    # Dương Gia Toái Kim Tiễn: mũi tên vàng trắng, trúng nổ sao vàng lớn
    'jx741': {'fly': ('arrow', GOLD, 280, 24), 'hit': ('burst', GOLD, 340, 700, True)},
    # Dương Gia Liên Xạ Thuật: loạt mũi tên trắng quầng xanh, trúng chớp sao trắng tím nhỏ
    'jx735': {'fly': ('arrow', CYAN, 240, 18), 'hit': ('burst', VIOLET, 140, 380, False)},
    # Lưu Quang Tuyệt Ảnh Tiễn: mũi tên dài trắng quầng xanh lam, trúng chớp sao trắng xanh
    'jx744': {'fly': ('arrow', CYAN, 380, 24), 'hit': ('burst', CYAN, 200, 520, True)},
}


def apply(out):
    tdir = os.path.join(out, 'tex_m'); os.makedirs(tdir, exist_ok=True)
    tex = {k: os.path.join(tdir, k + '.png') for k in ('arrow', 'glow', 'star', 'ring')}
    makers = {'arrow': _arrow, 'glow': _glow, 'star': _star, 'ring': _ring}
    for k, p in tex.items():
        if not os.path.exists(p): makers[k](p)
    tpath = os.path.join(out, 'table.tsv')
    rows = [l.rstrip('\n').split('\t') for l in open(tpath, encoding='utf-8') if l.strip()]
    bundle_of = {}
    for r in rows: bundle_of.setdefault(r[0], r[5])
    keep = [r for r in rows if not (r[0] in OVERRIDES and (r[1] in OVERRIDES[r[0]] or (r[1] in ('hit', 'vanish', 'target') and 'hit' in OVERRIDES[r[0]])))]
    added = 0
    for sk, roles in OVERRIDES.items():
        b = int(bundle_of.get(sk, 0))
        for role, spec in roles.items():
            name = 'fxm_%s_%s' % (sk, role)
            if spec[0] == 'arrow': L = _arrow_fx(name, b, tex, spec[1], spec[2], spec[3])
            else: L = _burst_fx(name, b, tex, spec[1], spec[2], spec[3], spec[4])
            open(os.path.join(out, 'fx', name + '.fxt'), 'w', encoding='utf-8').write('\n'.join(L) + '\n')
            keep.append([sk, role, name, '0', '0', str(b)]); added += 1
    with open(tpath, 'w', encoding='utf-8') as fh:
        for r in keep: fh.write('\t'.join(r) + '\n')
    print('hiệu ứng kiểu mobile: %d chiêu, %d hiệu ứng thay vai gốc' % (len(OVERRIDES), added))


if __name__ == '__main__':
    apply(sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets/fx_unity'))
