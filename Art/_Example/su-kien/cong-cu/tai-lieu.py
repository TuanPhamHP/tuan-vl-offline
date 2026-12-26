# Cập nhật các bảng chữ của su-kien-thang.md theo chu.py, mon.py (chạy lại được nhiều lần): python3 -I tai-lieu.py
import os, re, sys
H = os.path.dirname(os.path.abspath(__file__)) + '/'; sys.path.insert(0, H)
import chu, mon
D = open(H + '../../../../Assets/Game/Core/Data/SuKienThangData.cs', encoding='utf8').read()
TH = [[int(m), n, re.findall(r'SktItem\("(\w+)", "([^"]*)"', b)] for m, n, b in re.findall(r'new SktMonth\((\d+), "([^"]*)", new\[\]\s*\{(.*?)\n            \}\)', D, re.S)]
assert all(len(x) == 6 for x in mon.D) and len(mon.D) == len(chu.LOI) == len(chu.PHU) == len(chu.DAN) == 12
assert max(map(len, chu.LOI)) <= 140 and max(map(len, chu.PHU)) <= 75 and max(len(y[1]) for x in mon.D for y in x) <= 100 and max(len(y[0]) for x in mon.D for y in x) <= 24
TEN = [mon.HOP[0], mon.TDN[0]] + [y[0] for x in mon.D for y in x]; assert len(set(TEN)) == 74 and all(2 <= len(x.split()) <= 4 for x in TEN)
def loi(): return '| Tháng | Sự kiện | Câu của Liên Chi |\n|---|---|---|\n' + '\n'.join(f'| {t[0]} | {t[1]} | {chu.LOI[i]} |' for i, t in enumerate(TH))
def phu(): return '| Tháng | Dòng nhỏ |\n|---|---|\n' + '\n'.join(f'| {t[0]} | {chu.PHU[i]} |' for i, t in enumerate(TH))
def dan(): return '| Tháng | Câu của tháng |\n|---|---|\n' + '\n'.join(f'| {t[0]} | {chu.DAN[i]} |' for i, t in enumerate(TH))
def vat():
    h = lambda k, n, m: f'| `{k}` | {n} | {m[0]} | {m[1]} |'
    return '\n'.join(['| Khóa | Tên server | Tên đề xuất | Lời dẫn đề xuất |', '|---|---|---|---|', h('hop_qua_su_kien', 'Hộp Quà Sự Kiện', mon.HOP), h('tieu_dao_ngoc', 'Tiêu Dao Ngọc', mon.TDN)] + [h(k, n, mon.D[i][j]) for i, t in enumerate(TH) for j, (k, n) in enumerate(t[2])])
if __name__ == '__main__':
    p = H + '../../../../docs/thiet-ke/giao-dien/su-kien-thang.md'; s = open(p, encoding='utf8').read()
    for moi in (loi(), dan(), phu(), vat()):
        dau = moi.split('\n')[0]; assert s.count(dau + '\n') == 1, dau
        s = re.sub(re.escape(dau) + r'\n(?:\|.*\n)+', lambda _: moi + '\n', s)
    assert '> ' + chu.CHUNG in s and '> ' + chu.THE in s
    open(p, 'w', encoding='utf8').write(s); print('xong', len(s))
