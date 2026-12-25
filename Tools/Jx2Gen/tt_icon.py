# Vẽ icon 36×36 cho ngoại trang không có icon ở pak nào (thời trang đợt 2, docs/thiet-ke/thoi-trang.md mục 15: 75 món, ví dụ Kim Lũ
# Quán, Tam Thanh Quán, các bộ Huệ Lan, Hạc Quy, Bạch Lộ): dựng từ chính mảnh hình của món (lưới .mesh KSword3D, texture từng lớp mtl theo
# thứ tự tập mặt), tô bằng phần mềm (không cần Unity, không cần numpy), nhìn chếch từ trước, ánh sáng khuếch tán một hướng, khử răng cưa
# bằng vẽ gấp ba rồi thu nhỏ. Mảnh đầu bỏ tập mặt người (texture m1_fa_…, f2_fa_…) để icon chỉ có nón. gen_items.py gọi icon(...)
import io, math, struct
from PIL import Image

YAW, PITCH = math.radians(-28), math.radians(12)
LIGHT = (-0.45, 0.6, -0.66)   # từ trước, trên, bên trái (hệ tọa độ gốc: mặt nhân vật hướng −z)


def _mesh(d):
    u = lambda i: struct.unpack_from('<i', d, 0x90 + 4 * i)[0]
    nv, nf, pos, uv, fac, sub = u(0), u(1), u(3), u(6), u(9), u(10)
    P = [struct.unpack_from('<3f', d, pos + 12 * i) for i in range(nv)]
    UV = [struct.unpack_from('<2f', d, uv + 12 * i) for i in range(nv)] if uv else [(0.0, 0.0)] * nv
    T = struct.unpack_from('<%di' % (nf * 3), d, fac)
    S = struct.unpack_from('<%di' % nf, d, sub) if sub else (0,) * nf
    return P, UV, T, S


def _tex(packs, path):
    d = packs.read(path) if path else None
    if not d: return None
    try: im = Image.open(io.BytesIO(d)).convert('RGB')
    except Exception: return None
    return im.width, im.height, im.load()


def icon(packs, mesh_path, texs, head=False, size=36, ss=3):
    """Ảnh RGBA size×size của mảnh; None khi không đọc được lưới hay không có tam giác nào để vẽ"""
    d = packs.read(mesh_path)
    if not d: return None
    try: P, UV, T, S = _mesh(d)
    except struct.error: return None
    tx = [_tex(packs, t) for t in texs] or [None]
    main = next((t for t in tx if t), None)
    skip = set(i for i, t in enumerate(texs) if head and ('_fa_' in t.lower()))
    cy, sy, cp, sp = math.cos(YAW), math.sin(YAW), math.cos(PITCH), math.sin(PITCH)

    def rot(v):
        x, y, z = v
        x, z = x * cy + z * sy, -x * sy + z * cy
        y, z = y * cp - z * sp, y * sp + z * cp
        return x, y, z
    R = [rot(v) for v in P]
    tris = [f for f in range(len(S)) if S[f] not in skip and max(T[f * 3:f * 3 + 3]) < len(P) and min(T[f * 3:f * 3 + 3]) >= 0]
    if not tris: return None
    used = set(i for f in tris for i in T[f * 3:f * 3 + 3])
    if head:
        # mảnh đầu gồm cả tóc dài tới lưng: khung chỉ lấy phần từ cằm trở lên (đáy tập mặt người, không có thì nửa trên của mảnh)
        fv = set(i for f in range(len(S)) if S[f] in skip for i in T[f * 3:f * 3 + 3] if 0 <= i < len(P))
        top = max(P[i][1] for i in used)
        bot = min(P[i][1] for i in fv) if fv else top - 0.5 * (top - min(P[i][1] for i in used))
        used = set(i for i in used if P[i][1] >= bot) or used
    xs = [R[i][0] for i in used]; ys = [R[i][1] for i in used]
    W = size * ss; span = max(max(xs) - min(xs), max(ys) - min(ys)) or 1
    k = W * 0.9 / span; ox = W / 2 - k * (max(xs) + min(xs)) / 2; oy = W / 2 + k * (max(ys) + min(ys)) / 2
    SP = [(ox + k * x, oy - k * y, z) for x, y, z in R]
    zb = [1e30] * (W * W); px = [(0, 0, 0, 0)] * (W * W)
    ln = math.sqrt(sum(c * c for c in LIGHT)); L = [c / ln for c in LIGHT]
    for f in tris:
        a, b, c = T[f * 3:f * 3 + 3]
        t = tx[S[f]] if S[f] < len(tx) and tx[S[f]] else main
        # pháp tuyến mặt (hai mặt) cho độ sáng
        ux, uy, uz = (R[b][i] - R[a][i] for i in range(3)); vx, vy, vz = (R[c][i] - R[a][i] for i in range(3))
        nx, ny, nz = uy * vz - uz * vy, uz * vx - ux * vz, ux * vy - uy * vx
        nl = math.sqrt(nx * nx + ny * ny + nz * nz) or 1
        sh = 0.55 + 0.5 * abs(nx * L[0] + ny * L[1] + nz * L[2]) / nl
        (x0, y0, z0), (x1, y1, z1), (x2, y2, z2) = SP[a], SP[b], SP[c]
        den = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2)
        if abs(den) < 1e-9: continue
        for py in range(max(0, int(min(y0, y1, y2))), min(W - 1, int(max(y0, y1, y2)) + 1) + 1):
            for qx in range(max(0, int(min(x0, x1, x2))), min(W - 1, int(max(x0, x1, x2)) + 1) + 1):
                X, Y = qx + 0.5, py + 0.5
                w0 = ((y1 - y2) * (X - x2) + (x2 - x1) * (Y - y2)) / den
                w1 = ((y2 - y0) * (X - x2) + (x0 - x2) * (Y - y2)) / den
                w2 = 1 - w0 - w1
                if w0 < 0 or w1 < 0 or w2 < 0: continue
                z = w0 * z0 + w1 * z1 + w2 * z2; o = py * W + qx
                if z >= zb[o]: continue
                zb[o] = z
                if t:
                    tw, th, tp = t
                    u = w0 * UV[a][0] + w1 * UV[b][0] + w2 * UV[c][0]; v = w0 * UV[a][1] + w1 * UV[b][1] + w2 * UV[c][1]
                    r, g, bl = tp[int((u % 1) * tw) % tw, int((v % 1) * th) % th]
                else: r, g, bl = 170, 170, 170
                px[o] = (min(255, int(r * sh)), min(255, int(g * sh)), min(255, int(bl * sh)), 255)
    im = Image.new('RGBA', (W, W)); im.putdata(px)
    return im.resize((size, size), Image.LANCZOS)
