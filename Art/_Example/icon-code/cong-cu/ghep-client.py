# Ấn mười phái, icon tâm pháp và icon chiêu còn thiếu, dựng từ tranh client JX2 (chủ dự án chốt giữ 28/12/2026, giao-dien/icon-code.md
# mục 4). Tranh ra nằm NGOÀI git như mọi tranh JX2, nên chạy trên máy có client:
#   python3 -I Art/_Example/icon-code/cong-cu/ghep-client.py [thư mục jx2-assets] [--ra=<thư mục thử>]
# Ghi: Ui/Icons/phai_<phái>.png (10), Icons/Skills/jx<id>.png (tâm pháp ghép huy hiệu hệ phái với viền theo bậc; chiêu mượn icon).
# Không đè icon chiêu đã có. Ghi thẳng vào Assets thì kèm .meta khi chưa có (gitignore như tranh). Cần Pillow.
# Chạy một lần ở cây chung ~/personal/LacKiem với python3 -I -B (khỏi ghi __pycache__ vào jx2-assets), rồi kiểm git status không có tệp mới.
import os, re, sys, uuid
from PIL import Image

thamso = [a for a in sys.argv[1:] if not a.startswith('--')]
RA = next((a[5:] for a in sys.argv if a.startswith('--ra=')), None)
CLIENT = thamso[0] if thamso else os.path.expanduser('~/personal/jx2-assets')
DAY = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(DAY, '..', '..', '..', '..'))
DE = os.path.join(DAY, '..', 'de')
sys.path.insert(0, os.path.join(CLIENT, 'tools', 'map'))
from jxpak import Packs  # noqa: E402
from spr import Spr  # noqa: E402

RES = os.path.join(REPO, 'Assets', 'Game', 'Art')
AN = os.path.join(RA, 'Icons') if RA else os.path.join(RES, 'Ui', 'Resources', 'Ui', 'Icons')
CHIEU = os.path.join(RA, 'Skills') if RA else os.path.join(RES, 'Icons', 'Resources', 'Icons', 'Skills')
MAU_META = os.path.join(RES, 'Ui', 'Resources', 'Ui', 'Icons', 'bai_su.png.meta')

# Tệp huy hiệu \UImage\流派标记\80x80\ đã băm tên trong raw/uimage/
PHAI = dict(thieulam='3b9b1b2e', vodang='e353a87e', ngami='8d187ca4', caibang='defb1b82', duongmon='6ef8e891', ngudoc='e3b86fc9',
            duonggia='9959254d', conlon='6037c1cd', minhgiao='0b4747d4', thuyyen='871c9dc9')
NHANH = dict(votong='d29817c0', jx2='04f62c9b', jx3='3b9b1b2e', daogia='e353a87e', jx15='52c65190', jx8='706015c0', jx9='8d187ca4',
             jx6='6ef8e891', jx31='a44d6ed7', jx20='603c5c6e', jx21='e3b86fc9', jx11='8c285083', jx12='defb1b82', jx17='9959254d',
             jx18='004e9bef', jx23='6037c1cd', jx32='978e0114', jx25='0b4747d4', jx26='668a3342', jx27='378b7b1f', jx29='0f912aad',
             jx30='871c9dc9')
NGOAI_BAC = {'jx429', 'jx430', 'jx431', 'jx435', 'jx363', 'jx1206'}
# Chiêu chủ động thiếu icon: mượn icon của chiêu gốc
MUON = dict(jx1119='jx1085', jx1120='jx1087', jx1121='jx1089', jx1122='jx1092', jx1123='jx1093', jx1118='jx1084', jx523='jx53',
            jx525='jx102', jx192='jx43', jx334='jx105', jx175='jxb4', jx289='jxb15', jx1861='jx1896', jx1900='jx1896')


def huy_hieu(ma):
    for goc, _, tep in os.walk(os.path.join(CLIENT, 'raw', 'uimage')):
        for t in tep:
            if t.lower().startswith(ma):
                im = Spr(open(os.path.join(goc, t), 'rb').read()).image(0, full=True).convert('RGBA')
                return im.crop(im.getbbox())
    raise SystemExit('Không thấy huy hiệu ' + ma)


def luu(im, png):
    # Kèm .meta khi ghi vào Assets mà chưa có: kiểu nhập như các ấn khác (sprite một ảnh, mipmap, alpha trong suốt), guid mới, để
    # bản sao LacKiem-b của unity-bw.sh khỏi nhập lại với guid khác mỗi lần rsync xóa meta Unity tự sinh
    im.save(png)
    mp = png + '.meta'
    if RA or os.path.exists(mp): return
    m = re.sub(r'(?m)^guid: \w+', 'guid: ' + uuid.uuid4().hex, open(MAU_META, encoding='utf-8').read())
    open(mp, 'w', encoding='utf-8').write(re.sub(r'(?m)^(\s*spriteID: )\w+', r'\1', m))


def giua(im, canh, k):
    s = canh * k / max(im.size)
    im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    o = Image.new('RGBA', (canh, canh)); o.paste(im, ((canh - im.width) // 2, (canh - im.height) // 2))
    return o


def main():
    os.makedirs(AN, exist_ok=True); os.makedirs(CHIEU, exist_ok=True)
    for p, ma in PHAI.items():
        luu(giua(huy_hieu(ma), 128, 0.98), os.path.join(AN, 'phai_%s.png' % p))
    src = open(os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'SkillsJx2.cs'), encoding='utf-8').read()
    i = src.index('JX2_ICON = new'); bang = dict(re.findall(r'\["(jx\w+)"\] = "([^"]+)"', src[i:src.index('};', i)]))
    packs = Packs(); hh, dem, muon, thieu = {}, 0, 0, []
    co = lambda s: os.path.exists(os.path.join(CHIEU, s + '.png')) and not RA
    for m in re.finditer(r'new SkillDef \{ Id = "(\w+)", Sect = "\w+", Branch = "(\w+)"[^\n]*?Name = "([^"]+)", Kind = "passive"', src):
        sid, nhanh, ten = m.groups()
        ten_icon = bang.get(sid)
        if co(sid) or nhanh not in NHANH or (ten_icon and packs.find('\\uimage\\技能图标\\' + ten_icon)):
            continue
        bac = 'ngoai_bac' if sid in NGOAI_BAC else 'bi_dien' if 'Bí Điển' in ten else 'vo_song' if 'Vô Song' in ten else 'tam_phap'
        if nhanh not in hh: hh[nhanh] = giua(huy_hieu(NHANH[nhanh]), 360, 0.74)
        im = Image.open(os.path.join(DE, 'tam_nen_%s.png' % bac)).convert('RGBA')
        im.alpha_composite(hh[nhanh]); im.alpha_composite(Image.open(os.path.join(DE, 'tam_vien_%s.png' % bac)).convert('RGBA'))
        luu(im.resize((128, 128), Image.LANCZOS), os.path.join(CHIEU, sid + '.png')); dem += 1
    for sid, goc in MUON.items():
        if co(sid): continue
        f = bang.get(goc) and packs.find('\\uimage\\技能图标\\' + bang[goc])
        if not f: thieu.append(sid + ' <- ' + goc); continue
        luu(Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA'), os.path.join(CHIEU, sid + '.png')); muon += 1
    print('10 ấn phái, %d tâm pháp, %d chiêu mượn icon' % (dem, muon))
    if thieu: print('Không tìm được icon gốc:', ', '.join(thieu))


if __name__ == '__main__':
    main()
