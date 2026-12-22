# Cấp học chiêu thật của JX2: đọc bảng SKILLS trong script sư phụ phía server (chỉ đọc, coi là dữ liệu), ghi ra
# jx2-assets/catalog/rules/skill-learn.json để gen_skills.py dùng. Chạy lại: python3 -I Tools/Jx2Gen/jx2learn.py [thư mục script] [tệp ra]
#
# Định dạng trong script sư phụ (script/<khu>/<phái>/npc/<tên sư phụ>.lua, mã GBK):
#   SKILLS = { [id] = { levelless = {số mốc, số chiêu cần trước, quan hệ, id1, cấp1, id2, cấp2, ...},
#                       [1] = {cấp chiêu, cấp nhân vật, kinh nghiệm, cống hiến sư môn}, [2] = ..., ... }, ... }
#   Giữa hai mốc, cấp nhân vật nội suy thẳng theo cấp chiêu; mốc cuối là cấp cao nhất sư phụ dạy. Quan hệ 1 là cần đủ mọi chiêu
#   trước, 0 là cần một trong số đó (Đạt Ma Võ Kinh: Nhiên Mộc đao pháp hoặc Vô Thường côn pháp).
# Nhậm Hiệp (route 31) không có script sư phụ trong bản server này: cấp học suy theo bậc ghi ở mô tả chiêu (cấp thấp, trung cấp,
# cao cấp, trấn phái) và mốc của các hệ phái làm cùng đợt (Huyết Nhân, Kiếm Tôn), ghi 'guess' trong tệp ra.
import json, os, re, sys

SRC = '/home/tuanpham/personal/jx2offline_tuan/extract/server/script'
OUT = '/home/tuanpham/personal/jx2-assets/catalog/rules/skill-learn.json'

# Nhậm Hiệp: [id, mốc (cấp chiêu, cấp nhân vật)..., chiêu cần trước (id, cấp)...]
ROUTE31 = {
    1872: ([(1, 10), (2, 11), (3, 13), (10, 27)], []),          # Mị Ảnh Tâm Pháp: tâm pháp nhập môn, như Hàn Băng Tâm Pháp
    1873: ([(1, 10), (2, 12), (7, 22)], [(1872, 1)]),           # Linh Lung Thích (cấp thấp)
    1874: ([(1, 10), (2, 12), (7, 22)], [(1872, 1)]),           # Linh Tê Truy Mệnh (cấp thấp)
    1875: ([(1, 10), (2, 13), (7, 28)], [(1873, 1)]),           # Sát Ý (cấp thấp)
    1876: ([(1, 20), (2, 22), (7, 32)], [(1873, 1)]),           # Bích Lạc Nhẫn (trung cấp)
    1877: ([(1, 20), (2, 23), (7, 35)], [(1874, 1)]),           # Kinh Hồng Đoạn (trung cấp)
    1878: ([(1, 30), (2, 32), (7, 42)], [(1876, 1)]),           # Thê Phong Đoạt (trung cấp)
    1879: ([(1, 30), (2, 33), (7, 45)], [(1875, 1)]),           # Hỗn Độn Đấu Phách (trung cấp)
    1880: ([(1, 40), (2, 42), (7, 52)], [(1878, 1)]),           # Toái Mộng Băng (cao cấp)
    1881: ([(1, 40), (2, 43), (7, 55)], [(1877, 1)]),           # Lưu Tinh Cản Nguyệt (cao cấp)
    1882: ([(1, 50), (2, 53), (5, 62), (6, 66), (7, 70)], [(1880, 1), (1881, 1)]),   # Yên Vũ Mê Li (võ công cấp 55)
    1883: ([(1, 80), (2, 81), (3, 82), (4, 83), (5, 84)], [(1882, 7), (1879, 7), (1878, 7)]),   # Thiên Ảnh Tuyệt Sát (trấn phái)
}
ROUTE31_ANY = {1882: True}


def parse_file(t):
    m = re.search(r'^SKILLS\s*=\s*\{', t, re.M)
    if not m: return {}
    out = {}
    for sm in re.finditer(r'\[(\d+)\]\s*=\s*\{(.*?)\n\s*\}\s*,', t[m.end():], re.S):
        sid = int(sm.group(1)); blk = sm.group(2)
        lm = re.search(r'levelless\s*=\s*\{([^}]*)\}', blk)
        kps = [[int(x) for x in re.findall(r'-?\d+', k.group(2))] for k in re.finditer(r'\[(\d+)\]\s*=\s*\{([^}]*)\}', blk)]
        if not kps: continue
        ll = [int(x) for x in re.findall(r'-?\d+', lm.group(1))] if lm else [len(kps), 0, 0]
        n, rel = (ll[1] if len(ll) > 1 else 0), (ll[2] if len(ll) > 2 else 0)
        req = [(ll[3 + 2 * i], ll[4 + 2 * i]) for i in range(n) if 4 + 2 * i < len(ll) and ll[3 + 2 * i] > 0]
        out[sid] = {'kp': [[k[0], k[1]] for k in kps], 'cost': [[k[0], k[2] if len(k) > 2 else 0, k[3] if len(k) > 3 else 0] for k in kps],
                    'req': req, 'any': rel == 0 and len(req) > 1}
    return out


def main(src=None, out=None):
    src = src or SRC; out = out or OUT
    root = src.encode('utf-8')
    res = {}
    for dp, dn, fn in os.walk(root):
        if b'lifeskill' in dp: continue
        for f in sorted(fn):
            if not f.endswith(b'.lua'): continue
            p = os.path.join(dp, f)
            b = open(p, 'rb').read()
            if not re.search(rb'^SKILLS\s*=\s*\{', b, re.M): continue
            rel = p[len(root):].decode('gbk', 'replace').lstrip('/')
            for sid, v in parse_file(b.decode('gbk', 'replace')).items():
                if sid in res: continue
                v['src'] = rel; res[sid] = v
    for sid, (kp, req) in ROUTE31.items():
        res.setdefault(sid, {'kp': [list(x) for x in kp], 'cost': [], 'req': req, 'any': ROUTE31_ANY.get(sid, False), 'src': 'suy ra (Nhậm Hiệp không có script sư phụ)', 'guess': True})
    os.makedirs(os.path.dirname(out), exist_ok=True)
    json.dump({'_': 'Cấp học chiêu JX2 theo script sư phụ phía server (Tools/Jx2Gen/jx2learn.py). kp: [cấp chiêu, cấp nhân vật]; cost: [cấp chiêu, kinh nghiệm, cống hiến sư môn]; req: chiêu cần trước [id, cấp]; any: chỉ cần một trong số đó',
               'skills': {str(k): res[k] for k in sorted(res)}}, open(out, 'w', encoding='utf-8'), ensure_ascii=False, indent=0)
    print('%d chiêu có cấp học, ghi %s' % (len(res), out))


def load(path=None):
    """id chiêu → bản ghi; đọc tệp đã trích (không có thì trích thẳng từ script)"""
    path = path or OUT
    if not os.path.exists(path): main(out=path)
    return {int(k): v for k, v in json.load(open(path, encoding='utf-8'))['skills'].items()}


def levels(rec, maxlv, top=125, floor=10):
    """Cấp nhân vật cần cho từng cấp chiêu 1..maxlv: nội suy thẳng giữa các mốc; quá mốc cuối (JX2 luyện thêm bằng cách khác)
    thì mỗi cấp chiêu thêm min(3, phần còn lại tới cấp top chia đều); không dưới cấp bái sư floor"""
    kp = sorted((int(a), int(b)) for a, b in rec['kp'])
    # bỏ mốc trùng cấp chiêu (vài chiêu một cấp ghi hai mốc giống nhau)
    pts = []
    for a, b in kp:
        if pts and pts[-1][0] == a: pts[-1] = (a, max(pts[-1][1], b))
        else: pts.append((a, b))
    out = []
    for k in range(1, maxlv + 1):
        if k <= pts[0][0]: v = pts[0][1]
        elif k <= pts[-1][0]:
            for (a, b), (c, d) in zip(pts, pts[1:]):
                if a <= k <= c: v = b + (d - b) * (k - a) / float(c - a); break
        else:
            la, lb = pts[-1]
            step = min(3.0, (top - lb) / float(max(1, maxlv - la)))
            v = lb + step * (k - la)
        out.append(int(min(top, max(floor, int(v + 0.5)))))
    for i in range(1, len(out)): out[i] = max(out[i], out[i - 1])
    return out


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else None, sys.argv[2] if len(sys.argv) > 2 else None)
