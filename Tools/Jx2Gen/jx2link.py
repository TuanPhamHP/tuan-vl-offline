# Bước "link" của jx2world.py: nối cổng giữa các map, chọn điểm vào, cấp và bãi quái, thành gần nhất, NPC thành; sinh C#.
# Chạy qua: python3 -I Tools/Jx2Gen/jx2world.py link [--batch 1|2|3]
# Đợt k gồm các nhóm map của đợt 1..k (BATCH trong jx2world.py). Báo cáo cổng chưa nối ở Jx2Data/work/link-report.json.
import os, re, json, math, random, collections, glob

import jx2world as W

ROOT = W.ROOT
CORE = os.path.join(ROOT, 'Assets', 'Game', 'Core', 'Data')
CAMP_R = 6.8                 # World.CAMP_R
CAMP_SIZE = 6                # World.CAMP_SIZE
# Ngưỡng độ che (phần trăm) thử lần lượt khi chọn tâm bãi (camp_spots): lấy ngưỡng nhỏ nhất còn đủ chỗ
OCC_STEPS = (12, 25, 40, 60)
# Map có ít ô đi được hơn chừng này thì không đưa vào game
FREE_MIN = 150
REGION_VI = {'江南区': 'Giang Nam', '中原一区': 'Trung Nguyên', '中原二区': 'Trung Nguyên', '西南区': 'Tây Nam', '西北区': 'Tây Bắc',
             '北区': 'phương Bắc', '世界地图': 'bí cảnh', '战场': 'chiến trường', '三国势力': 'biên cương'}
# Thành chính mặc định của từng nhóm khi không đi tới thành nào qua cổng
GROUP_CITY = {'江南区': 100, '中原一区': 200, '中原二区': 300, '西南区': 400, '西北区': 500, '北区': 200, '世界地图': 100, '战场': 200, '三国势力': 400}
SECT_MAPS = {'少林', '武当', '峨嵋', '丐帮', '唐门', '五毒教', '天波杨府', '明教', '翠烟', '昆仑'}
SKIP_SORT = ('箱子', '草药', '宝箱', '矿', '木材', '采集')
PLACEHOLDER = {(1, 5), (8, 10), (1, 10), (10, 20), (20, 30), (10, 15), (5, 5)}
# Map không có quái dã ngoại trên server JX2 (chủ dự án chốt 25/12/2026, docs/thiet-ke/quai-map-jx2.md): Thiên Môn trận 605–607 là chiến
# trường (606 là map của newresourcebattle), NpcSort chỉ có thỏ, heo đặt thử; Thế Ngoại Đào Viên 8901 có bốn tên quái không có trong bảng
# đổi tên lẫn npcs.txt của server. Các map này giữ lưới, cổng nhưng không có bãi, và mang Kind 'phu' như bí cảnh, chiến trường
NO_MOBS = {605, 606, 607, 8901}
# Map là phó bản dù không có quái thường (đáng lẽ thành phố yên tĩnh theo luật chung): id → thành gần (chỗ ra). 427 Địa Huyền Cung (gen_dhc.py),
# 6019 Thông Thiên Huyễn Cảnh (gen_ttd.py, Hồn Đoạn Thông Thiên Đỉnh)
DUNGEON_MAPS = {427: 500, 6019: 500}
# Map tĩnh của server dùng chung địa hình với một map đã có (catalog gộp đường dẫn nên geo chỉ có map kia): id → (map gốc, tên, thành gần).
# 8011 Vạn Linh Đài (gen_hoaphung.py) chung địa hình 华山之巅 với 6067 Hoa Sơn Điện; không có cổng, vào qua Yêu Hồ ở Côn Lôn, ra qua Hỏa Phụng Tử
ALIAS_MAPS = {8011: (6067, 'Vạn Linh Đài', 509)}
# Vùng Tây Bắc: mọi map đều chép cùng một mẫu (15,15), (20,20) dù là vùng cấp cao của game gốc
PLACEHOLDER_GROUP = {'西北区': {(15, 15), (20, 20)}}
# Sàn cấp của map không rõ cấp theo vùng (vùng Tây Nam của game gốc gần như toàn số mẫu)
REGION_FLOOR = {'江南区': 10, '中原一区': 15, '中原二区': 25, '西南区': 35, '西北区': 45, '北区': 50}
# Quái dự phòng khi chưa có bảng quái JX2 (Jx2Npcs.MOB_BY_NAME): chọn quái sẵn có gần dáng nhất theo chữ trong tên gốc
FALLBACK = [
    ('箭', 'khaucung'), ('弩', 'lieucung'), ('弓', 'cungthu'),
    ('辽', 'lieudao'), ('宋', 'quanbinh'), ('官兵', 'quanbinh'), ('捕快', 'quanbinh'), ('官差', 'quanbinh'), ('恶吏', 'quanbinh'),
    ('卫', 'quanbinh'), ('兵马', 'quanbinh'), ('叛军', 'quanbinh'), ('西夏', 'dieutham'), ('一品堂', 'mattham'), ('密探', 'mattham'),
    ('倭', 'langkhach'), ('海盗', 'haikhau'), ('水族', 'cuada'), ('鳄', 'rannuoc'),
    ('鬼', 'xichquy'), ('魂', 'vonghon'), ('骷髅', 'huthi'), ('尸', 'huthi'), ('药人', 'hanhthi'), ('傀儡', 'hanhthi'),
    ('蛇', 'ran'), ('蟒', 'ran'), ('蜥', 'ranluc'), ('蜘蛛', 'nhen'), ('蛛', 'nhen'), ('蝎', 'bocap'),
    ('蜂', 'bogiap'), ('甲虫', 'bogiap'), ('虫', 'trunggiap'), ('蚊', 'trunggiap'), ('蜈蚣', 'trunggiap'), ('蟾', 'trunggiap'),
    ('狼', 'soi'), ('虎', 'ho'), ('熊', 'gau'), ('猪', 'lonloi'), ('象', 'lonloi'), ('牦牛', 'lonloi'), ('狐', 'caolua'),
    ('兔', 'heo'), ('猿', 'soi'), ('猴', 'soi'), ('猩', 'gau'), ('雕', 'soi'), ('鹰', 'soi'), ('鸦', 'uhon'), ('蝠', 'uhon'), ('杜鹃', 'uhon'),
    ('雪怪', 'gau'), ('冰', 'bangkiem'), ('石', 'cuongthi'), ('木人', 'cuongthi'), ('铜人', 'cuongthi'), ('树', 'cuongthi'), ('草', 'cuongthi'),
    ('麒麟', 'ho'), ('龙', 'ho'), ('机关', 'cuongthi'),
    ('仙子', 'bangkiem'), ('女', 'bangkiem'), ('妇', 'bangkiem'), ('姬', 'bangkiem'), ('河东狮', 'bangkiem'),
    ('僧', 'tadao'), ('天阴', 'hophap'), ('蚩火', 'giaodo'), ('教', 'giaodo'), ('坛', 'giaodo'), ('明教', 'giaodo'),
    ('剑', 'kiemcuong'), ('枪', 'lieuthuong'), ('刀', 'thaokhau'), ('杀手', 'mattham'), ('刺客', 'mattham'),
    ('流氓', 'luumanh'), ('无赖', 'condo'), ('混混', 'luumanh'), ('小偷', 'tromngoc'), ('飞贼', 'tromngoc'), ('盗', 'trommo'),
    ('贼', 'thaokhau'), ('寇', 'thaokhau'), ('匪', 'thaokhau'),
]
FALLBACK_DEFAULT = 'sontac'
# Vai NPC theo tên gốc (tiếng Trung): bán thuốc, bán đồ, rèn, xa phu, bái sư và sư môn, truy nã, lôi đài, trùng sinh (tạm: Bách Hiểu Sinh)
# Hành Cước Thương Nhân (行脚商人) đổi Lệnh bài sư môn lấy yếu quyết (Mật Tịch đợt MT4, Core/Data/HanhCuoc.cs), không bán đồ
ROLE_KEYS = [(('擂台老板',), 'arena'), (('百晓生',), 'rebirth'), (('药店', '药师', '大夫', '郎中', '药铺'), 'doctor'), (('武器店', '铁匠'), 'smith'),
             (('行脚商人',), 'hanhcuoc'), (('杂货', '货郎'), 'merchant'), (('车夫', '船夫', '驿站'), 'xaphu'), (('门派传送人', '门派接引人'), 'sect'), (('捕头',), 'bounty')]
HINT = {'doctor': 'Mua thuốc', 'merchant': 'Bán đồ', 'smith': 'Cường hóa, phân giải', 'xaphu': 'Thần hành, bản đồ', 'sect': 'Bái sư, việc sư môn', 'box': 'Rương chứa đồ',
        'bounty': 'Truy nã quái, truy nã sát thủ', 'arena': 'Lôi đài tỉ thí', 'rebirth': 'Trùng sinh', 'dangian': 'Trò chơi dân gian có thưởng',
        'hanhcuoc': 'Đổi yếu quyết (từ 18 giờ)', 'yqshop': 'Bán yếu quyết của môn phái',
        'daquy': 'Đục lỗ, khảm đá, ghép đá', 'kinhmach': 'Đột phá cảnh giới kinh mạch',
        'thandu': 'Kích hoạt trang bị Bát Quái', 'congda': 'Tụ Linh Đỉnh, Hào Thạch'}
# Tên Việt riêng theo tên gốc, thay tên dịch trong bảng NPC (bản Việt JX2 gọi 行脚商人 là Hành Cước Thương Nhân)
NAME_FIX = {'行脚商人': 'Hành Cước Thương Nhân'}
# Chủ quầy yếu quyết của bốn hệ phái mới, buysell 48, 112, 116, 120 (map phái JX2, tên gốc, tên Việt, thành đứng thay): đất Đường Môn (305), Thúy Yên (404) trong game là map
# có quái, NPC không nạp ở đó, nên chủ quầy đứng ở thành gần đất phái nhất (Thành Đô, Đại Lý); id NPC vẫn theo map phái (HanhCuoc.SHOP)
YQ_SHOP = [(305, '唐天海', 'Đường Thiên Hải', 300), (509, '梅不容', 'Mai Bất Dung', None), (152, '方七佛', 'Phương Thất Phật', None),
           (404, '和谐', 'Hà Hài', 400)]
LOOK = {'doctor': ('#9fc2a0', '#3f6a55', '#f0ead8', 'long', None), 'merchant': ('#a8452f', '#4b1f1a', '#e8c46a', 'straw', None),
        'smith': ('#8a5430', '#33201a', '#b9b2a4', 'band', 'hammer'), 'xaphu': ('#7a6a4a', '#3a3020', '#c9a24a', 'straw', None),
        'sect': ('#3a3f4a', '#a8323a', '#e8c46a', 'official', None), 'bounty': ('#2e3640', '#7c2a22', '#c9a24a', 'official', 'blade'),
        'arena': ('#b8362a', '#27407c', '#e8c56a', 'official', None), 'rebirth': ('#2b3142', '#5a4fcf', '#9ff0ff', 'topknot', None),
        None: ('#6a5a48', '#3a3028', '#c8b090', 'band', None)}
# Thành không có bảng NPC (Phụng Tường, đất môn phái…): dựng tối thiểu các vai này quanh điểm vào
MIN_ROLES = [('xaphu', 'Xa phu'), ('doctor', 'Chủ tiệm thuốc'), ('merchant', 'Chủ tiệm tạp hóa'), ('smith', 'Chủ tiệm vũ khí'), ('bounty', 'Bộ đầu'),
             ('sect', 'Sứ giả môn phái'), ('dangian', 'Trò chơi dân gian')]
# Vai dựng thêm có model JX2 riêng (khóa Look.Model, tỉ lệ): NPC trò chơi dân gian là ông lão nhà nông 农家老头 (chủ dự án 22/12/2026; model
# gánh hàng 076 đã là Thương nhân du phương nên không dùng lại)
ROLE_MODEL = {'dangian': ('jx2:passby_071_071_071a:60', 1.0)}


# NPC thành mà vai, lời gợi ý là hằng số C# của tính năng khác (không phải chuỗi vai của bộ sinh): (map, tên Trung của bảng NPC) →
# (biểu thức Role, Hint). Trác Thiên Hành ở Tương Dương mở Chân Võ Mật Tịch (commit 4ab2808, docs/thiet-ke/mat-tich-day-du.md mục 11);
# trước 27/12/2026 dòng này sửa tay trong Jx2Maps.cs nên mỗi lần chạy link lại mất
NPC_ROLE_CS = {(350, '卓天行'): ('ChanVoData.ROLE', 'Chân Võ Mật Tịch'),
               # Lễ quan Tuyền Châu đổi Võ Lâm Bảo Hạp (docs/thiet-ke/ngoi-sao-bao-hap.md)
               (100, '礼官'): ('NgoiSao.ROLE', 'Võ Lâm Bảo Hạp')}
ROLE_NAME = {'doctor': 'Chủ tiệm thuốc', 'merchant': 'Chủ tiệm tạp hóa', 'smith': 'Thợ rèn', 'xaphu': 'Xa phu', 'sect': 'Sứ giả môn phái',
             'bounty': 'Bộ đầu', 'arena': 'Chủ lôi đài', 'rebirth': 'Bách Hiểu Sinh'}
CITY_ZH = ('泉州', '汴京', '成都', '扬州', '襄阳', '大理', '凤翔')


def strip_city(n):
    n = n.replace('(', '').replace(')', '').replace('（', '').replace('）', '').strip()
    for c in CITY_ZH:
        if n.startswith(c) and len(n) > len(c) + 1:
            n = n[len(c):]
    return n


def role_of(nm):
    for keys, r in ROLE_KEYS:
        if any(k in nm for k in keys):
            return r
    return None


def free_spot(m, at, used):
    """Ô đi được gần (x, y) nhất mà chưa NPC nào đứng (mỗi NPC một ô, để chạm vào đúng người)"""
    cx, cy = int(at[0]), int(at[1])
    best, bd = None, None
    for r in range(0, 40):
        if best is not None and (r - 1.5) ** 2 > bd:
            break
        for j in range(cy - r, cy + r + 1):
            for i in (range(cx - r, cx + r + 1) if j in (cy - r, cy + r) else (cx - r, cx + r)):
                if not m.free(i, j) or (i, j) in used:
                    continue
                d = (i + .5 - at[0]) ** 2 + (j + .5 - at[1]) ** 2
                if bd is None or d < bd:
                    bd, best = d, (i + .5, j + .5)
    if best is not None:
        used.add((int(best[0]), int(best[1])))
    return best


def center_spot(m, used, others, gap=1.6):
    """Ô giữa thành: gần trọng tâm vùng đi tới được từ chỗ vào thành nhất, đi tới được, chưa ai đứng, cách NPC khác ít nhất gap ô
    (Trò chơi dân gian đứng giữa thành, chủ dự án 22/12/2026)"""
    dist = bfs_dist(m, m.entry[0], m.entry[1])
    n = m.n
    cells = [k for k in range(n * n) if dist[k] >= 0]
    if not cells:
        return None
    cx = sum(k % n + .5 for k in cells) / len(cells)
    cy = sum(k // n + .5 for k in cells) / len(cells)
    best, bd = None, None
    for k in cells:
        i, j = k % n, k // n
        if (i, j) in used or any((i + .5 - ox) ** 2 + (j + .5 - oy) ** 2 < gap * gap for ox, oy in others):
            continue
        d = (i + .5 - cx) ** 2 + (j + .5 - cy) ** 2
        if bd is None or d < bd:
            bd, best = d, (i + .5, j + .5)
    if best is not None:
        used.add((int(best[0]), int(best[1])))
    return best


def norm_name(s):
    t = s
    for a, b in zip('123456789', '一二三四五六七八九'):
        t = t.replace(a, b)
    return t.replace('府', '').replace('层', '')


def vi_name(s):
    s = re.sub(r'\s*[_-]\s*(\d+)$', r' \1', s.strip())
    return s[:1].upper() + s[1:] if s else s


class NpcTables:
    """Bảng của agent NPC trong Jx2Npcs.cs (đọc như văn bản, không sửa): tên quái gốc -> Id, quái boss, NPC đặt sẵn từng map, loại NPC,
    và mẫu, cấp server của từng loại NpcSort theo map (SORTS: (map, tên gốc) -> (Id, cấp mẫu npcs.txt, 0 là không rõ))"""

    def __init__(s):
        s.mob, s.boss, s.town, s.kind, s.sort = {}, set(), {}, {}, {}
        f = os.path.join(CORE, 'Jx2Npcs.cs')
        if not os.path.exists(f):
            return
        src = open(f, encoding='utf8').read()
        world = open(os.path.join(CORE, 'World.cs'), encoding='utf8').read()
        if 'Jx2Npcs.MOBS' not in world:
            return
        def block(head):
            i = src.find(head)
            if i < 0:
                return ''
            return src[i:src.index('\n        };', i)]
        s.mob = dict(re.findall(r'\["([^"]+)"\]\s*=\s*"([^"]+)"', block('MOB_BY_NAME')))
        for mid, body in re.findall(r'\[(\d+)\] = new\[\] \{(.*?)\},\n', block('Dictionary<int, Jx2Sort[]> SORTS')):
            for src_, mob, lv in re.findall(r'Src = "([^"]*)", Mob = "([^"]+)", Lo = \d+, Hi = \d+, Number = \d+, Lvl = (\d+)', body):
                s.sort[(int(mid), src_)] = (mob, int(lv))
        for line in block('List<MobDef> MOBS').split('\n'):
            m = re.search(r'Id = "([^"]+)"', line)
            if m and 'Boss = true' in line:
                s.boss.add(m.group(1))
        for mid, body in re.findall(r'\[(\d+)\] = new\[\] \{(.*?)\},\n', block('Dictionary<int, Jx2NpcSpot[]> TOWN')):
            s.town[int(mid)] = [(n, int(x), int(y)) for n, x, y in re.findall(r'Name = "([^"]+)", X = (\d+), Y = (\d+)', body)]
        for n, body in re.findall(r'\["([^"]+)"\] = new Jx2NpcKind \{ (.*?) \}', block('Dictionary<string, Jx2NpcKind> NPC_BY_NAME')):
            g = lambda k: (re.search(k + r' = "([^"]*)"', body) or [None, None])[1]
            sc = re.search(r'Scale = ([0-9.]+)', body)
            s.kind[n] = {'name': g('Name'), 'model': g('Model'), 'role': g('Role'), 'scale': float(sc.group(1)) if sc else 1.0,
                         'female': 'Female = true' in body}


def existing_mobs():
    ids = set()
    for fn in ('World.cs', 'WorldV2.cs'):
        src = open(os.path.join(CORE, fn), encoding='utf8').read()
        ids |= set(re.findall(r'Id = "([a-z_0-9]+)"', src))
        ids |= set(re.findall(r'[MX]\("([a-z_0-9]+)",', src))
    return ids


def resolve_mob(name, table, have):
    if name in table.mob:
        return table.mob[name]
    for k, v in FALLBACK:
        if k in name and v in have:
            return v
    return FALLBACK_DEFAULT


class Map:
    def __init__(s, d):
        s.d = d
        s.id = d['id']
        s.n = d['n']
        s.g = W.unpack_bits(d['bits'], s.n)
        s.portals = []           # dict(x, y, r, to, tx, ty)
        s.links = []             # (cụm trap, id đích)
        s.camps = []
        s.boss = None
        s.bosspt = None
        s.entry = None
        s.hub = None
        nomob = not any(x['num'] > 0 and not x['name'].startswith(SKIP_SORT) for x in d['sorts'])
        # Map không có quái là đất yên (an toàn, có NPC); riêng đợt 3 (chiến trường, phụ bản, bản đồ sự kiện) thì không tính là thành,
        # để bảng Thần hành không đầy "thành" lạ: chúng nằm dưới thành gần nhất như map ngoài, kiểu 'phu'
        s.town = s.id in W.CITIES or (nomob and batch_of(d['group']) < 3)
        last = d['path'].split('\\')[-1]
        s.short = norm_name(last)
        s.kind = 'thanh' if s.id in W.CITIES else ('phu' if batch_of(d['group']) == 3 else ('phai' if last in SECT_MAPS else
                 ('dong' if re.search('洞|层|塔|密室|迷宫|墓|秘', last) else 'ngoai')))
        # Map server không có quái dã ngoại (chiến trường, map sự kiện) xếp như bí cảnh: không có bãi thường, quái do sự kiện gọi ra
        if s.id in NO_MOBS:
            s.kind = 'phu'
        if s.id in DUNGEON_MAPS:
            s.town = False; s.kind = 'phu'

    def free(s, x, y):
        i, j = int(x), int(y)
        return 0 <= i < s.n and 0 <= j < s.n and not s.g[j * s.n + i]


def bfs_dist(m, sx, sy):
    n = m.n
    dist = [-1] * (n * n)
    k0 = int(sy) * n + int(sx)
    if m.g[k0]:
        return dist
    dist[k0] = 0
    q = collections.deque([k0])
    g = m.g
    while q:
        k = q.popleft()
        x = k % n
        dk = dist[k] + 1
        for j in ((k + 1) if x + 1 < n else -1, (k - 1) if x > 0 else -1, k + n if k + n < n * n else -1, k - n if k >= n else -1):
            if j >= 0 and not g[j] and dist[j] < 0:
                dist[j] = dk
                q.append(j)
    return dist


def landing(m, cx, cy, r):
    """Chỗ tới cạnh một cổng: ô trống cách tâm cổng r+2 tới r+6, chỗ thoáng nhất, gần nhất"""
    best, bs = None, None
    for j in range(int(cy - r - 7), int(cy + r + 8)):
        for i in range(int(cx - r - 7), int(cx + r + 8)):
            if not m.free(i, j):
                continue
            d = math.hypot(i + .5 - cx, j + .5 - cy)
            if d < r + 2 or d > r + 6:
                continue
            sc = W.openness(m.g, m.n, i, j, 2) * 10 - d
            if bs is None or sc > bs:
                bs, best = sc, (i + .5, j + .5)
    return best or W.nearest_free(m.g, m.n, cx, cy, r + 1.5)


def cmd_link(a):
    groups = [g for b in range(1, a.batch + 1) for g in W.BATCH[b]]
    T = W.Tables()
    maps = {}
    for f in glob.glob(os.path.join(W.WORK, 'geo', '*.json')):
        d = W.jload(f)
        # Map quá nhỏ (mảnh lỗi) thì bỏ. Ngưỡng cũ 400 tính cả vùng đen ngoài ảnh; sau khi cắt vùng ngoài (jx2world.clip_reach, 26/12/2026) mật thất
        # của phái (Mộc nhân hạng 209 ô, U Nan Quật 194 ô) và mái Tử Cấm (Thiên ngoại phi tiên 168 ô) còn dưới 400 dù đúng cỡ phòng
        if d['group'] not in groups or d['free'] < FREE_MIN:
            continue
        if not os.path.exists(os.path.join(W.OUT, 'jxm-%d.json' % d['id'])):
            print('  chưa có hình, bỏ qua:', d['id'], d['name'])
            continue
        maps[d['id']] = Map(d)
    for aid, (src, name, _) in ALIAS_MAPS.items():
        if src in maps:
            maps[aid] = Map(dict(maps[src].d, id=aid, name=name, traps=[]))
    print('%d map trong đợt %d' % (len(maps), a.batch))
    NT = NpcTables()
    C = W.Catalog()
    canon = lambda i: C.canon.get(C.maps.get(i, {}).get('path'), i)
    by_short = collections.defaultdict(list)
    for m in maps.values():
        by_short[m.short].append(m)
    report = {'unresolved': [], 'outside': [], 'noreverse': [], 'mobs': {}}

    # ----- 1. đích của từng cụm trap -----
    navs = collections.defaultdict(list)
    for e in T.nav:
        if e['type'] == 3 and e['src'] is not None and e['script']:
            navs[(canon(e['src']), e['script'])].append(canon(e['dst']))
    for m in maps.values():
        # gộp các cụm cùng script ở gần nhau
        cl = []
        for t in m.d['traps']:
            for c in cl:
                if c['script'] == t['script'] and math.hypot(c['x'] - t['x'], c['y'] - t['y']) < 8:
                    w1, w2 = c['cells'], t['cells']
                    c['x'] = (c['x'] * w1 + t['x'] * w2) / (w1 + w2); c['y'] = (c['y'] * w1 + t['y'] * w2) / (w1 + w2)
                    c['ext'] = max(c['ext'], t['ext']) + 1; c['cells'] = w1 + w2
                    break
            else:
                cl.append(dict(t))
        for t in cl:
            sc = (t['script'] or '').lower()
            dst = None
            for k in (sc, sc.lstrip('\\')):
                if (m.id, k) in navs:
                    dst = navs[(m.id, k)][0]
                    break
            if dst is None and sc:
                tok = re.search(r'to([^\\]+?)\.lua$', sc)
                if tok:
                    tk = norm_name(tok.group(1))
                    cand = by_short.get(tk) or [x for x in maps.values() if x.short.startswith(tk) or tk.startswith(x.short)]
                    if not cand:
                        cand = [x for x in maps.values() if tk in x.short]
                    if cand:
                        cand.sort(key=lambda x: (x.d['group'] != m.d['group'], x.id))
                        dst = cand[0].id
            if dst is None:
                report['unresolved'].append({'map': m.id, 'name': m.d['name'], 'script': t['script']})
                continue
            if dst not in maps or dst == m.id:
                report['outside'].append({'map': m.id, 'name': m.d['name'], 'to': dst, 'script': t['script']})
                continue
            m.links.append((t, dst))

    # ----- 2. điểm vào -----
    for m in maps.values():
        p = m.d.get('enter')
        e = W.nearest_free(m.g, m.n, p[0], p[1]) if p else None
        if e is None:
            # chỗ thoáng nhất gần tâm khối ô đi được
            xs = [k % m.n for k in range(m.n * m.n) if not m.g[k]]
            ys = [k // m.n for k in range(m.n * m.n) if not m.g[k]]
            e = W.nearest_free(m.g, m.n, sum(xs) / len(xs), sum(ys) / len(ys))
        m.entry = e

    # ----- 3. cổng: tâm cổng ở ô trống gần cụm trap nhất, chỗ tới cạnh cổng ngược chiều bên kia -----
    for m in maps.values():
        m.gates = []                          # (cụm, đích, tâm, bán kính)
        for t, dst in m.links:
            at = W.nearest_free(m.g, m.n, t['x'], t['y'])
            if at is not None:
                m.gates.append((t, dst, at, min(5.0, max(2.5, t['ext'] * 0.8 + 1))))
    def clear_of(B, p):
        return p is not None and all(math.hypot(p[0] - c[0], p[1] - c[1]) > r + 1.5 for _, _, c, r in B.gates)
    for m in maps.values():
        for t, dst, at, r in m.gates:
            B = maps[dst]
            back = [(u, c, br) for u, d2, c, br in B.gates if d2 == m.id]
            to = None
            if back:
                u, c, br = max(back, key=lambda v: v[0]['cells'])
                to = landing(B, c[0], c[1], br)
                if not clear_of(B, to):
                    to = None
            else:
                report['noreverse'].append({'map': m.id, 'to': dst})
            if to is None:
                to = B.entry
                if not clear_of(B, to):
                    to = next((q for q in (W.nearest_free(B.g, B.n, B.entry[0] + dx, B.entry[1] + dy) for dx, dy in
                                           ((6, 0), (-6, 0), (0, 6), (0, -6), (9, 9), (-9, -9), (9, -9), (-9, 9))) if clear_of(B, q)), B.entry)
            m.portals.append({'x': at[0], 'y': at[1], 'r': r, 'to': dst, 'tx': to[0], 'ty': to[1]})
    # map không có điểm vào trong bảng: lấy chỗ tới của cổng đầu tiên dẫn vào
    for m in maps.values():
        if m.d.get('enter'):
            continue
        inc = [p for o in maps.values() for p in o.portals if p['to'] == m.id]
        if inc:
            m.entry = (inc[0]['tx'], inc[0]['ty'])
    # Thành: tới bằng Thần hành thì đứng cạnh xa phu (giữa thành), không ở cổng. Điểm vào nào rơi trong vùng cổng (điểm vào của server
    # thường đặt sát cổng thành) thì dời ra chỗ trống gần nhất ngoài mọi vùng cổng, không thì vừa tới đã bị đưa sang map khác
    for m in maps.values():
        if m.id in W.CITIES:
            xs = [(X, Y) for nm, X, Y in NT.town.get(m.id, []) if '车夫' in nm]
            if xs:
                geo = W.Geo(m.d['pw'], m.d['ph'])
                p = W.cell_sim(geo, m.d['rect'], xs[0][0], xs[0][1])
                q = W.nearest_free(m.g, m.n, p[0] + 2, p[1] + 2, 1.5)
                if q:
                    m.entry = q
        if not clear_of(m, m.entry):
            best = None
            for r in range(1, 30):
                for dy in range(-r, r + 1):
                    for dx in (-r, r) if abs(dy) != r else range(-r, r + 1):
                        q = (int(m.entry[0]) + dx + .5, int(m.entry[1]) + dy + .5)
                        if m.free(*q) and clear_of(m, q) and W.openness(m.g, m.n, q[0], q[1], 1) >= 7:
                            best = q; break
                    if best: break
                if best: break
            if best:
                m.entry = best

    # ----- 4. thành gần nhất theo số lần qua cổng -----
    adj = collections.defaultdict(set)
    for m in maps.values():
        for p in m.portals:
            adj[m.id].add(p['to']); adj[p['to']].add(m.id)
    hop = {}
    for c in W.CITIES:
        if c not in maps:
            continue
        dq = collections.deque([(c, 0)]); seen = {c}
        while dq:
            u, h = dq.popleft()
            if u not in hop or h < hop[u][0] or (h == hop[u][0] and c < hop[u][1]):
                hop[u] = (h, c)
            for v in adj[u]:
                if v not in seen:
                    seen.add(v); dq.append((v, h + 1))
    for m in maps.values():
        if m.town:
            m.hub = m.id
        elif m.id in DUNGEON_MAPS:
            m.hub = DUNGEON_MAPS[m.id]
        elif m.id in ALIAS_MAPS:
            m.hub = ALIAS_MAPS[m.id][2]
        elif m.id in hop:
            m.hub = hop[m.id][1]
        else:
            m.hub = GROUP_CITY.get(m.d['group'], 100) if GROUP_CITY.get(m.d['group'], 100) in maps else min(c for c in W.CITIES if c in maps)

    # ----- 5. cấp quái -----
    # Nguồn chuẩn là cấp của mẫu npcs.txt phía server: gen_npcs.py nối tên NpcSort sang mẫu qua npc_replace_name của server và ghi cấp mẫu
    # vào Jx2Npcs.SORTS (Jx2Sort.Lvl). Loại nào của map chưa rõ cấp (mẫu thiếu cấp, mẫu sự kiện cấp 1) lấy trung vị cấp server các loại khác
    # cùng map. Level trong NpcSort của ini client chỉ là số của trình sửa map ((1,5), (8,10), (12,15)…, chỉ khớp mẫu server ở 16/212 dòng),
    # nên chỉ dùng khi cả map không nối được mẫu nào, kèm lan cấp từ map kề và sàn theo vùng như cũ. Map trong NO_MOBS không có bãi.
    have = existing_mobs()
    print('bảng của agent NPC: %d tên quái, %d boss, %d map có NPC đặt sẵn, %d loại NPC, %d loại NpcSort có mẫu theo map' % (
        len(NT.mob), len(NT.boss), len(NT.town), len(NT.kind), len(NT.sort)))
    lvl = {}
    raw = {}
    for m in maps.values():
        if m.town:
            continue
        ss = [dict(x) for x in m.d['sorts'] if x['num'] > 0 and not x['name'].startswith(SKIP_SORT)]
        if m.id in NO_MOBS:
            ss = []
        raw[m.id] = ss
        if not ss:
            continue
        for x in ss:
            mob, lv = NT.sort.get((m.id, x['name']), (None, 0))
            x['mob'] = mob or resolve_mob(x['name'], NT, have)
            x['lv'] = lv or None
        known = sorted(x['lv'] for x in ss if x['lv'])
        if known:
            mid_lv = known[len(known) // 2]
            for x in ss:
                if not x['lv']:
                    x['lv'] = mid_lv
            lvl[m.id] = ('server', None)
            continue
        # Cấp trong NpcSort của nhiều map chỉ là số mẫu của trình sửa map ((1,5), (8,10), (1,10), (10,20)…): coi là thiếu cấp
        placeholder = all((x['lo'], x['hi']) in PLACEHOLDER for x in ss) or \
            all((x['lo'], x['hi']) in PLACEHOLDER_GROUP.get(m.d['group'], ()) for x in ss)
        if not placeholder:
            lvl[m.id] = ('sort', None)
        elif m.kind == 'phai':
            lvl[m.id] = ('fix', 15)
        else:
            lvl[m.id] = ('need', None)
    # map không rõ cấp: cấp cao nhất của map ngoài (không tính thành, đất môn phái) nối với nó, hang cộng 4; không thấp hơn sàn của vùng
    def base_of(mid):
        k, v = lvl.get(mid, (None, None))
        if k == 'server':
            return min(x['lv'] for x in raw[mid])
        if k == 'sort':
            return min(x['lo'] for x in raw[mid])
        return v if k == 'fix' else None
    # lan theo lớp: mỗi lớp chỉ đọc cấp của các lớp trước, nên hai hang nối nhau không đẩy cấp nhau lên mãi
    for _ in range(10):
        layer = {}
        for mid, (k, v) in lvl.items():
            if k != 'need':
                continue
            nb = [base_of(o) for o in adj[mid] if o in maps and not maps[o].town and maps[o].kind != 'phai' and base_of(o) is not None]
            if nb:
                layer[mid] = max(nb) + (4 if maps[mid].kind == 'dong' else 0)
        if not layer:
            break
        for mid, v in layer.items():
            lvl[mid] = ('fix', max(v, REGION_FLOOR.get(maps[mid].d['group'], 40)))
    for mid, (k, v) in list(lvl.items()):
        if k == 'need':
            lvl[mid] = ('fix', REGION_FLOOR.get(maps[mid].d['group'], 40) + (4 if maps[mid].kind == 'dong' else 0))

    # ----- 6. bãi quái -----
    for m in maps.values():
        if m.town or not raw.get(m.id):
            continue
        ss = raw[m.id]
        k, base = lvl[m.id]
        # cấp từng loại: mẫu server thì đúng cấp mẫu (JX2 mỗi mẫu một cấp); không thì theo bảng gốc, hoặc dồn về cấp của khu (base .. base+8)
        # theo thứ tự cấp gốc
        lo_all = min(x['lo'] for x in ss); hi_all = max(x['hi'] for x in ss)
        sorts = []
        for x in ss:
            if k == 'server':
                lo = hi = x['lv']
            elif k == 'sort':
                lo, hi = x['lo'], x['hi']
            else:
                f0 = (x['lo'] - lo_all) / max(1, hi_all - lo_all)
                f1 = (x['hi'] - lo_all) / max(1, hi_all - lo_all)
                lo, hi = base + round(f0 * 8), base + round(f1 * 8)
            lo, hi = max(1, min(lo, 125)), max(1, min(max(hi, lo), 125))
            sorts.append({'name': x['name'], 'lo': lo, 'hi': hi, 'num': x['num'], 'mob': x['mob']})
            report['mobs'][x['name']] = sorts[-1]['mob']
        # quái boss (MobDef.Boss của agent NPC) không vào bãi: một con mỗi map, đứng ở chỗ xa điểm vào nhất. Cấp boss là cấp mẫu server của
        # chính boss đó (Đầu Mục Ngưng Nguyệt Cung cấp 85 dù quái thường cấp 95); map không nối được mẫu thì boss cao hơn bãi cao nhất 2 cấp
        bosses = [x for x in sorts if x['mob'] in NT.boss]
        sorts = [x for x in sorts if x['mob'] not in NT.boss]
        m.boss = (bosses[0]['mob'], bosses[0]['hi'], k == 'server') if bosses else None
        if not sorts:
            m.camps = []
            continue
        total = max(6, min(36, m.d['free'] // 700))
        wsum = sum(min(x['num'], 150) for x in sorts)
        alloc = [max(1, round(total * min(x['num'], 150) / wsum)) for x in sorts]
        camps = []
        for x, c in zip(sorts, alloc):
            for i in range(c):
                lv = x['lo'] + round((x['hi'] - x['lo']) * (i / max(1, c - 1))) if c > 1 else round((x['lo'] + x['hi']) / 2)
                camps.append((lv, x['name'], x['mob']))
        camps.sort(key=lambda t: t[0])
        spots = camp_spots(m, len(camps) + (1 if m.boss else 0), random.Random(m.id * 7919))
        # chỗ gần điểm vào (theo đường đi) nhận bãi cấp thấp
        dist = bfs_dist(m, m.entry[0], m.entry[1])
        spots.sort(key=lambda p: dist[int(p[1]) * m.n + int(p[0])] if dist[int(p[1]) * m.n + int(p[0])] >= 0 else 10 ** 9)
        m.bosspt = spots.pop() if m.boss and len(spots) > len(camps) else None
        if m.bosspt is None:
            m.boss = None
        m.camps = [(lv, nm, mob, p[0], p[1]) for (lv, nm, mob), p in zip(camps, spots)]

    # ----- 7. NPC: chỗ đứng theo bảng NPC đặt sẵn của client (Jx2Npcs.TOWN), tên, model, vai theo Jx2Npcs.NPC_BY_NAME -----
    npcs = []
    for m in sorted(maps.values(), key=lambda x: x.id):
        if not m.town:
            continue                # NPC chỉ đứng trong thành (World.NpcsOf là NPC thành; ngoài bãi đi bằng Thần hành)
        rect = m.d['rect']
        geo = W.Geo(m.d['pw'], m.d['ph'])
        vi_tab = {}
        for q in m.d['npcs']:
            vi_tab[strip_city(q['zh'])] = q['vi']
        used = set()
        k = 0
        for nm, X, Y in NT.town.get(m.id, []):
            kd = NT.kind.get(nm, {})
            role = role_of(nm) or kd.get('role')
            name = NAME_FIX.get(nm) or kd.get('name') or vi_tab.get(strip_city(nm)) or (ROLE_NAME.get(role) if role else None)
            if not name:
                continue            # chưa có tên Việt, không vai: không hiện chữ Hán
            if role and not m.town and role not in ('xaphu',):
                role = None         # NPC ngoài bãi chỉ đứng cảnh (trừ thuyền phu, xa phu: mở bản đồ)
            at = W.cell_sim(geo, rect, X, Y)
            p = free_spot(m, at, used)
            if p is None:
                continue
            npcs.append({'id': 'jx%d_%02d' % (m.id, k), 'name': name, 'zh': nm, 'role': role, 'map': m.id, 'x': p[0], 'y': p[1],
                         'model': kd.get('model'), 'scale': kd.get('scale', 1.0), 'female': kd.get('female', False)})
            k += 1
        if not m.town:
            continue
        have_roles = {n['role'] for n in npcs if n['map'] == m.id}
        miss = [(r, nm) for r, nm in MIN_ROLES if r not in have_roles]
        if m.id not in W.CITIES:
            miss = [(r, nm) for r, nm in miss if r == 'xaphu']
        for i, (r, nm) in enumerate(miss):
            if r == 'dangian':
                p = center_spot(m, used, [(q['x'], q['y']) for q in npcs if q['map'] == m.id])
            else:
                p = free_spot(m, (m.entry[0] + 3 + 2.5 * (i % 3), m.entry[1] - 3 - 2.5 * (i // 3)), used)
            if p is None:
                continue
            md, sc = ROLE_MODEL.get(r, (None, 1.0))
            npcs.append({'id': 'jx%d_%02d' % (m.id, k), 'name': nm, 'zh': '', 'role': r, 'map': m.id, 'x': p[0], 'y': p[1],
                         'model': md, 'scale': sc, 'female': False})
            k += 1

    # ----- 7a. Chủ quầy yếu quyết của hệ phái mới: ở đất môn phái (vòng trên chỉ dựng NPC thành) hoặc ở thành đứng thay -----
    for mid, zh, vi, town in YQ_SHOP:
        at = town or mid
        m = maps.get(at)
        spot = next(((X, Y) for nm, X, Y in NT.town.get(mid, []) if nm == zh), None)
        if m is None or spot is None:
            print('  thiếu chủ quầy yếu quyết', mid, zh); continue
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == at}
        if town:
            p = free_spot(m, (m.entry[0] - 4, m.entry[1] + 4), used)
        else:
            geo = W.Geo(m.d['pw'], m.d['ph'])
            p = free_spot(m, W.cell_sim(geo, m.d['rect'], spot[0], spot[1]), used)
        if p is None:
            print('  không có chỗ đứng cho', vi); continue
        kd = NT.kind.get(zh, {})
        npcs.append({'id': 'jx%d_yq' % mid, 'name': vi, 'zh': zh, 'role': 'yqshop', 'map': at, 'x': p[0], 'y': p[1],
                     'model': kd.get('model'), 'scale': kd.get('scale', 1.0), 'female': kd.get('female', False)})

    # ----- 7b. Tàng Kiếm Sơn Trang: Sứ giả ở 5 thành, điểm quái các ải (Core/Data/TangKiemGen.cs) -----
    tangkiem(maps, npcs)

    # ----- 8. cấp mỗi thành (để đưa save cũ về thành hợp cấp) -----
    town_lvl = {}
    for c in W.CITIES:
        if c not in maps:
            continue
        ls = sorted(min(x[0] for x in m.camps) for m in maps.values() if not m.town and m.hub == c and m.camps and m.kind != 'phu')
        town_lvl[c] = ls[len(ls) // 4] if ls else 999
    write_cs(maps, npcs, town_lvl, a.batch)
    W.jdump(report, os.path.join(W.WORK, 'link-report.json'))
    nport = sum(len(m.portals) for m in maps.values())
    print('cổng đã nối %d; chưa phân giải %d; dẫn ra ngoài đợt %d; không có cổng ngược %d; bãi quái %d; NPC %d' % (
        nport, len(report['unresolved']), len(report['outside']), len(report['noreverse']), sum(len(m.camps) for m in maps.values()), len(npcs)))
    for c, l in sorted(town_lvl.items()):
        print('  thành %d %s: cấp %s' % (c, maps[c].d['name'], l))
    rows = []
    for m in sorted(maps.values(), key=lambda x: x.id):
        lv = '%d-%d' % (min(c[0] for c in m.camps), max(c[0] for c in m.camps)) if m.camps else '-'
        rows.append('%d\t%s\t%s\thub %d\t%s\t%s\tbãi %d\tcổng %s' % (m.id, vi_name(m.d['name']), m.kind, m.hub, lvl.get(m.id, ('town',))[0], lv, len(m.camps),
                    ','.join(str(p['to']) for p in m.portals)))
    with open(os.path.join(W.WORK, 'link-maps.tsv'), 'w', encoding='utf8') as f:
        f.write('\n'.join(rows) + '\n')


def camp_spots(m, want, rnd):
    """Tâm bãi: ô có vòng bán kính 4 (rồi 3, 2) trống hết, cách nhau, xa điểm vào và cổng; ưu tiên gần điểm nhiệm vụ sát thủ của server
    (zone.pts, bảng killer_pos: chỗ mục tiêu nhiệm vụ đứng giữa vùng quái), vì server không cho toạ độ bãi quái thật"""
    n, g = m.n, m.g
    # bảng tổng tiền tố số ô chặn
    S = [0] * ((n + 1) * (n + 1))
    for y in range(n):
        row = 0
        for x in range(n):
            row += g[y * n + x]
            S[(y + 1) * (n + 1) + x + 1] = S[y * (n + 1) + x + 1] + row

    def box(x, y, r):
        x0, y0, x1, y1 = x - r, y - r, x + r + 1, y + r + 1
        if x0 < 0 or y0 < 0 or x1 > n or y1 > n:
            return 1
        return S[y1 * (n + 1) + x1] - S[y0 * (n + 1) + x1] - S[y1 * (n + 1) + x0] + S[y0 * (n + 1) + x0]
    avoid = [(m.entry[0], m.entry[1])] + [(p['x'], p['y']) for p in m.portals]
    for r in (4, 3, 2):
        cand = [(x, y) for y in range(n) for x in range(n) if not g[y * n + x] and box(x, y, r) == 0]
        if len(cand) >= want * 3 or r == 2:
            break
    cand = [c for c in cand if all(math.hypot(c[0] + .5 - a[0], c[1] + .5 - a[1]) > CAMP_R + 6 for a in avoid)]
    # Bãi ở chỗ thoáng, nhìn thấy mặt đất: độ che trung bình (W.occ_grid, phần trăm ô bị tán cây, mái nhà, tường phủ) trong vòng 2 ô quanh tâm
    # không quá ngưỡng nhỏ nhất còn đủ want × 3 chỗ. Trước đây rừng ngoài tường (Mộ Tuyết sơn trang) trống hẳn ô chặn nên được chọn trước,
    # quái đứng lẫn trong rừng (chủ dự án báo 26/12/2026)
    occ = W.occ_grid(m.id, n)
    if occ is not None and cand:
        def occ_avg(x, y):
            t = c = 0
            for j in range(max(0, y - 2), min(n, y + 3)):
                for i in range(max(0, x - 2), min(n, x + 3)):
                    t += occ[j * n + i]; c += 1
            return t / max(1, c)
        oa = {c: occ_avg(*c) for c in cand}
        for T in OCC_STEPS:
            c2 = [c for c in cand if oa[c] <= T]
            if len(c2) >= want * 3:
                cand = c2
                break
    zone =[(int(p[0]), int(p[1])) for p in ((m.d.get('zone') or {}).get('pts') or [])]
    cs = set(cand)
    pri = []
    for zx, zy in zone:
        best = min(((abs(x - zx) + abs(y - zy), (x, y)) for x, y in cand if abs(x - zx) < 8 and abs(y - zy) < 8), default=None)
        if best:
            pri.append(best[1])
    rnd.shuffle(cand)
    order = pri + [c for c in cand if c not in set(pri)]
    pts = []
    minD = CAMP_R * 3.2
    while minD > CAMP_R * 1.0:
        pts = []
        cell = collections.defaultdict(list)
        cs_ = minD
        for x, y in order:
            gx, gy = int(x // cs_), int(y // cs_)
            ok = True
            for j in (gy - 1, gy, gy + 1):
                for i in (gx - 1, gx, gx + 1):
                    for (px, py) in cell.get((i, j), ()):
                        if (px - x) ** 2 + (py - y) ** 2 < minD * minD:
                            ok = False; break
                    if not ok: break
                if not ok: break
            if ok:
                pts.append((x + .5, y + .5)); cell[(gx, gy)].append((x, y))
                if len(pts) >= want:
                    break
        if len(pts) >= want:
            break
        minD -= 1.0
    return pts


def cs_str(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


# Tàng Kiếm Sơn Trang (chủ dự án 22/12/2026; luật ở báo cáo phó bản, script server 藏剑山庄): Sứ giả Tàng Kiếm (mẫu Vương An Thạch)
# đứng ở 5 thành theo global/autoexec.lua (Addcangjian, ô 32 mps như bảng NPC); điểm quái mỗi ải từ settings/藏剑山庄/spawner/
# cangjian_spawner.txt (cột MapID là số ải; SortID từ 10000 là quái đặt sẵn khi bắt đầu ải, nhỏ hơn là điểm sinh lại mỗi SpawnPeriod
# chu kỳ 14 giây, giữ Limit con, tối đa SpawnerCount lần). Ải dùng map mẫu 901..909 (bản sao riêng của game là chính map đó)
TK_SERVER = '/home/tuanpham/personal/jx2offline_tuan/extract/server/settings'
TK_SUGIA = [(300, 1776, 3703), (200, 1229, 2762), (100, 1510, 3106), (350, 1395, 2851), (150, 1745, 3119)]
TK_STAGE_MAP = {1: 901, 2: 902, 3: 903, 4: 904, 5: 905, 8: 908, 9: 909}
# Tên quái trong bảng sinh (mã TCVN3 của client VNG) → id loại quái của game (Core/Data/TangKiem.cs)
TK_KIND = {'Chã canh': 'tk_cho', 'Gia \xaeinh': 'tk_giadinh', 'Gi\xb8o \xaeÇu': 'tk_giaodau', '§Ö tö cao cÊp': 'tk_detu',
           'R\xad¬ng th\xadêng': 'tk_ruong'}
# Chỗ boss mỗi ải (TKH, TKS); ải 2 Tổng quản nội viện đứng sẵn ở đó để nói chuyện trước khi đánh
TK_BOSS = {1: (1587, 3238), 2: (1657, 3133), 3: (1629, 3147), 4: (1869, 2895), 5: (1602, 3193)}
# Ải 3: 8 chỗ Lão bộc xuất hiện (ACT3_ODDER_POS của TKS); điểm sinh Lão bộc trong bảng sinh không dùng (script tự gọi theo số Gia đinh)
TK_POS = {3: [(1587, 3134), (1609, 3111), (1631, 3088), (1660, 3092), (1684, 3113), (1681, 3132), (1664, 3153), (1644, 3174)],
          # Ải 4: 9 lư hương trên 9 ô Cửu Cung (ACT4_SWITCH_POS)
          4: [(1796, 2912), (1810, 2955), (1856, 2977), (1761, 2949), (1770, 2999), (1818, 3009), (1714, 2998), (1741, 3032), (1772, 3064)],
          # Ải 5: 5 chỗ cắm kiếm lúc đầu (ACT5_SWORD_PICKPOS) rồi 5 kiếm đài theo thứ tự Kim, Mộc, Thủy, Hỏa, Thổ (ACT5_SWORD_DROPPOS)
          5: [(1710, 3317), (1673, 3343), (1678, 3407), (1718, 3420), (1728, 3363),
              (1632, 3193), (1610, 3164), (1583, 3170), (1574, 3203), (1600, 3225)]}


def tk_spawner_rows():
    """Các dòng của cangjian_spawner.txt (cột 2 là số ải, 3 và 4 là ô thế giới, 5 tên quái); None khi không có bảng"""
    path = None
    for r, ds, fs in os.walk(TK_SERVER):
        if 'cangjian_spawner.txt' in fs: path = os.path.join(r, 'cangjian_spawner.txt'); break
    if path is None:
        return None
    rows = [l.split('\t') for l in open(path, 'rb').read().decode('latin-1').splitlines()[1:] if l.strip()]
    # Dòng quái đặt sẵn (SortID từ 10000) chỉ có 7 cột, không có chu kỳ sinh, số lần
    return [r for r in rows if len(r) >= 6 and r[2].isdigit()]


def tk_points(stage):
    """Ô thế giới (X, Y) theo bảng gốc của mọi điểm quái, chỗ boss, chỗ vật luật của một ải (jx2world.keep_court chọn sân theo chúng)"""
    rows = tk_spawner_rows() or []
    pts = [(int(r[3]), int(r[4])) for r in rows if int(r[2]) == stage]
    if stage in TK_BOSS: pts.append(TK_BOSS[stage])
    return pts + list(TK_POS.get(stage, []))


def tk_spot(m, geo, X, Y):
    """
    Chỗ của một điểm server trên map ải Tàng Kiếm: đúng tọa độ server (cell_sim) khi ô đó đi được (lưới map ải theo jx2world.SERVER_GRID mở
    mọi ô có điểm server mà ô server trống, chủ dự án chốt 25/12/2026), không thì ô đi được gần nhất (điểm server đặt trên ô chặn của chính
    server, như một chỗ Lão bộc ải 3, một kiếm đài ải 5)
    """
    p = W.cell_sim(geo, m.d['rect'], X, Y)
    return (round(p[0], 2), round(p[1], 2)) if m.free(int(p[0]), int(p[1])) else free_spot(m, p, set())


def tangkiem(maps, npcs):
    rows = tk_spawner_rows()
    if rows is None:
        print('  Tàng Kiếm: không thấy cangjian_spawner.txt, bỏ qua'); return
    # Sứ giả ở thành: model mẫu Vương An Thạch (Jx2Npcs.TK_SUGIA do gen_npcs.py sinh)
    npc_cs = open(os.path.join(CORE, 'Jx2Npcs.cs'), encoding='utf8').read()
    mm = re.search(r'TK_SUGIA = "([^"]+)"', npc_cs); model = mm.group(1) if mm else None
    for mid, X, Y in TK_SUGIA:
        m = maps.get(mid)
        if m is None: continue
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == mid}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], X, Y), used)
        if p is None: continue
        k = sum(1 for q in npcs if q['map'] == mid)
        npcs.append({'id': 'jx%d_tk' % mid, 'name': 'Sứ giả Tàng Kiếm', 'zh': '藏剑使者', 'role': 'tangkiem', 'map': mid, 'x': p[0], 'y': p[1],
                     'model': model, 'scale': 1.0, 'female': False})
    # Học trò Thợ rèn Lưu (autoexec.lua AddLiuTudi: mẫu Thiếu niên trong thôn 村中少年, Tương Dương 350 (1410, 2925), cạnh Sứ giả Tàng Kiếm):
    # nâng trang bị sư môn bộ 3 lên bộ 4 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5)
    m = maps.get(350)
    if m is not None:
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 350}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], 1410, 2925), used)
        if p is not None:
            npcs.append({'id': 'jx350_htl', 'name': 'Học trò Thợ rèn Lưu', 'zh': '刘铁匠弟子', 'role': 'hoctroluu', 'map': 350, 'x': p[0], 'y': p[1],
                         'model': 'jx2:passby_072_072_072a:60', 'scale': 1.0, 'female': False})
        # Thần Binh Các trưởng lão (online_activites/shimen_tier4/npc/spwan.lua: mẫu Tô Thức 苏轼, Tương Dương 350 (1470, 2811)): đổi Võ Lâm
        # Hoàng Kim Lệnh lấy trang bị Sư Môn Hoàng Kim bộ 4 (docs/thiet-ke/chia-khoa-vang.md mục 3). Lưới passby 010 của 苏轼 dùng chất liệu 010e
        # chưa nhập, tạm dùng bản 010b cùng lưới (Bách Hiểu Sinh)
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 350}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], 1470, 2811), used)
        if p is not None:
            npcs.append({'id': 'jx350_tbc', 'name': 'Thần Binh Các trưởng lão', 'zh': '神兵阁长老', 'role': 'thanbinhcac', 'map': 350, 'x': p[0], 'y': p[1],
                         'model': 'jx2:passby_010_010_010b:60', 'scale': 1.0, 'female': False})
    # Hỏa Phụng Tử (huofengtask/server_start.lua: mẫu Côn Lôn Tân Phó Chưởng Môn 昆仑副掌门新, Tuyền Châu 100 (1451, 2821)): nâng Lôi Hổ lên Hỏa
    # Phụng, vũ khí Hỏa Phụng (vòng 5 phần 3). Model theo Jx2Npcs.HPT_NPC (PETS của gen_npcs.py)
    mh = re.search(r'HPT_NPC = "([^"]+)"', npc_cs); hpt_model = mh.group(1) if mh else 'jx2:passby_460_460_460_460:60'
    m = maps.get(100)
    if m is not None:
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 100}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], 1451, 2821), used)
        if p is not None:
            npcs.append({'id': 'jx100_hpt', 'name': 'Hỏa Phụng Tử', 'zh': '火凤子', 'role': 'hoaphungtu', 'map': 100, 'x': p[0], 'y': p[1],
                         'model': hpt_model, 'scale': 1.0, 'female': False})
    # Đặc sứ Võ Lâm (autoexec.lua: mẫu Võ Lâm Minh Chủ1 职能武林盟主1, Dương Châu 150 (1705, 3173)): báo danh thí luyện boss sư môn
    # (Data/BossSuMon.cs). Model theo Jx2Npcs.BSM_DACSU (PETS của gen_npcs.py)
    md = re.search(r'BSM_DACSU = "([^"]+)"', npc_cs); ds_model = md.group(1) if md else None
    m = maps.get(150)
    if m is not None:
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 150}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], 1705, 3173), used)
        if p is not None:
            npcs.append({'id': 'jx150_dsvl', 'name': 'Đặc sứ Võ Lâm', 'zh': '武林盟主特使', 'role': 'dacsuvolam', 'map': 150, 'x': p[0], 'y': p[1],
                         'model': ds_model, 'scale': 1.0, 'female': False})
    # Mười bốn sư phụ lưu phái ở bảy map phái (Data/TranPhai.cs: ghép tàn quyển thành sách trấn phái), chỗ đứng theo Jx2Npcs.TOWN, tên Việt theo
    # geo; model theo NPC_BY_NAME, bốn người bảng TEMP không có mẫu thì dùng mẫu chức vị của phái (Jx2Npcs.SP_*)
    NTb = NpcTables()
    sp_over = {}
    for zh, const in (('唐天嘯', 'SP_DUONGMON'), ('代剑洲', 'SP_VODANG'), ('吴言', 'SP_NGUDOC'), ('柳新竹', 'SP_NGUDOC')):
        mm = re.search(const + r' = "([^"]+)"', npc_cs); sp_over[zh] = mm.group(1) if mm else None
    SU_PHU = [(204, '玄悲', 2, 'Huyền Bi'), (204, '玄苦', 4, 'Huyền Khổ'), (204, '玄晦', 3, 'Huyền Hối'), (305, '唐天嘯', 6, 'Đường Thiên Tiếu'),
              (303, '慧心师太', 8, 'Tuệ Tâm sư thái'), (303, '慧音师太', 9, 'Huệ Âm sư thái'), (209, '马靖生', 11, 'Mã Tịnh Sinh'),
              (209, '宋元安', 12, 'Tống Nguyên An'), (312, '俞振生', 14, 'Du Chấn Sinh'), (312, '代剑洲', 15, 'Đại Kiếm Châu'),
              (219, '杨宗保', 17, 'Dương Tông Bảo'), (219, '穆桂英', 18, 'Mộc Quế Anh'), (407, '吴言', 20, 'Ngô Ngôn'), (407, '柳新竹', 21, 'Liễu Tân Trúc')]
    for mid, zh, route, vi in SU_PHU:
        m = maps.get(mid)
        spot = next(((x, y) for n, x, y in NTb.town.get(mid, []) if n == zh), None)
        if m is None or spot is None:
            continue
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == mid}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], spot[0], spot[1]), used)
        if p is None:
            continue
        kd = NTb.kind.get(zh, {})
        npcs.append({'id': 'jx%d_sp%d' % (mid, route), 'name': vi, 'zh': zh, 'role': 'suphu', 'map': mid, 'x': p[0], 'y': p[1],
                     'model': sp_over.get(zh) or kd.get('model'), 'scale': kd.get('scale', 1.0), 'female': kd.get('female', False) or '师太' in zh})
    # Hắc Tổng Quản Nhật Nguyệt Thần Giáo (autoexec.lua new_task_npc_create2: mẫu Thần giáo Hắc Tổng Quản, Phượng Tường 500 (1699, 3059)): lối vào
    # Vạn Kiếm Trũng (Data/VanKiemTrung.cs). Model theo kiểu hiển thị 管家 của mẫu (vkt_models.tsv)
    vk_model = None
    vk_tsv = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'vkt_models.tsv')
    if os.path.exists(vk_tsv):
        for ln in open(vk_tsv, encoding='utf8'):
            c = ln.rstrip('\n').split('\t')
            if c[0] == '管家' and len(c) > 1 and c[1]: vk_model = c[1]
    m = maps.get(500)
    if m is not None:
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 500}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], 1699, 3059), used)
        if p is not None:
            npcs.append({'id': 'jx500_vkt', 'name': 'Hắc Tổng Quản', 'zh': '神教黑总管', 'role': 'vkt', 'map': 500, 'x': p[0], 'y': p[1],
                         'model': vk_model, 'scale': 1.0, 'female': False})
    # Tiên Phong Dương Tôn Bảo (bản Thường) và Mộc Quế Anh (bản Anh Hùng) ở bốn thành (autoexec.lua dòng 2774 tới 2795; mẫu TYT_XianfengYZB,
    # TYT_XianfengMGY): lối vào Thái Nhất Tháp (Data/ThaiNhatThap.cs). Model theo kiểu hiển thị của mẫu (tnt_models.tsv)
    tn_model = {}
    tn_tsv = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'tnt_models.tsv')
    if os.path.exists(tn_tsv):
        for ln in open(tn_tsv, encoding='utf8'):
            c = ln.rstrip('\n').split('\t')
            if len(c) > 1 and c[1]: tn_model[c[0]] = c[1]
    # Thần Hành Thái Bảo Đới Tông ở Tuyền Châu, Biện Kinh, Thành Đô (autoexec.lua dòng 1877 tới 1888): lối vào Lương Sơn (Data/LuongSon.cs)
    ls_model = None
    ls_tsv = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'ls_models.tsv')
    if os.path.exists(ls_tsv):
        for ln in open(ls_tsv, encoding='utf8'):
            c = ln.rstrip('\n').split('\t')
            if c[0] == '神行太保戴宗' and len(c) > 1 and c[1]: ls_model = c[1]
    # Côn Lôn Phái Vân Hi Hòa ở Phượng Tường (autoexec.lua dòng 2729 tới 2732, mẫu KLyunxihe): lối vào Địa Huyền Cung (Data/DiaHuyenCung.cs)
    dh_model = None
    dh_tsv = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'dhc_models.tsv')
    if os.path.exists(dh_tsv):
        for ln in open(dh_tsv, encoding='utf8'):
            c = ln.rstrip('\n').split('\t')
            if c[0] == '昆仑首席标准男' and len(c) > 1 and c[1]: dh_model = c[1]
    m = maps.get(500)
    if m is not None:
        import gen_dhc
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 500}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], gen_dhc.NPC_IN[0], gen_dhc.NPC_IN[1]), used)
        if p is not None:
            npcs.append({'id': 'jx500_dhc', 'name': 'Côn Lôn Phái Vân Hi Hòa', 'zh': '昆仑派云熙和', 'role': 'dhc', 'map': 500, 'x': p[0], 'y': p[1],
                         'model': dh_model, 'scale': 1.0, 'female': False})
    # Thánh Nữ Nhậm Doanh Doanh ở Phượng Tường (autoexec.lua new_ttd_npc_create, mẫu 任盈盈): lối vào Hồn Đoạn Thông Thiên Đỉnh (Data/ThongThien.cs).
    # Model theo kiểu hiển thị của mẫu (ttd_models.tsv)
    tt_model = None
    tt_tsv = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'ttd_models.tsv')
    if os.path.exists(tt_tsv):
        for ln in open(tt_tsv, encoding='utf8'):
            c = ln.rstrip('\n').split('\t')
            if c[0] == '任盈盈' and len(c) > 1 and c[1]: tt_model = c[1]
    m = maps.get(500)
    if m is not None:
        import gen_ttd
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == 500}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], gen_ttd.NPC_IN[0], gen_ttd.NPC_IN[1]), used)
        if p is not None:
            npcs.append({'id': 'jx500_ttd', 'name': 'Thánh Nữ Nhậm Doanh Doanh', 'zh': '任盈盈', 'role': 'ttd', 'map': 500, 'x': p[0], 'y': p[1],
                         'model': tt_model, 'scale': 1.0, 'female': True})
    import gen_liangshan
    for mid, (at, _) in gen_liangshan.TOWNS.items():
        m = maps.get(mid)
        if m is None: continue
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == mid}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], at[0], at[1]), used)
        if p is not None:
            npcs.append({'id': 'jx%d_ls' % mid, 'name': 'Thần Hành Thái Bảo Đới Tông', 'zh': '神行太保戴宗', 'role': 'ls', 'map': mid, 'x': p[0], 'y': p[1],
                         'model': ls_model, 'scale': 1.0, 'female': False})
    import gen_taiyi
    for mid, (yzb, mgy, _) in gen_taiyi.TOWNS.items():
        m = maps.get(mid)
        if m is None: continue
        geo = W.Geo(m.d['pw'], m.d['ph'])
        for key, (vi, zh, kind), at in (('yzb', ('Tiên Phong Dương Tôn Bảo', '先锋杨宗保', '太一伴随杨宗保'), yzb), ('mgy', ('Tiên Phong Mộc Quế Anh', '先锋穆桂英', '太一伴随穆桂英'), mgy)):
            used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == mid}
            p = free_spot(m, W.cell_sim(geo, m.d['rect'], at[0], at[1]), used)
            if p is not None:
                npcs.append({'id': 'jx%d_tnt_%s' % (mid, key), 'name': vi, 'zh': zh, 'role': 'tnt', 'map': mid, 'x': p[0], 'y': p[1],
                             'model': tn_model.get(kind), 'scale': 1.0, 'female': key == 'mgy'})
    # Chuỗi Hỏa Phụng (gen_hoaphung.py, Data/HoaPhung.cs): ba Đệ Tử Côn Lôn (329, 328, 512; autoexec.lua dòng 1332 tới 1356), Hỏa Long Đỉnh (329),
    # Yêu Hồ và năm thạch trụ ở Côn Lôn (autoexec.lua dòng 1022 tới 1027), Hỏa Phụng Tử ở Vạn Linh Đài (server_start.lua dòng 14, 15). Model theo
    # hp_models.tsv; Hỏa Phụng Tử dùng model của bản ở Tuyền Châu
    import gen_hoaphung
    for nid, vi, role, mid, X, Y, tpl in gen_hoaphung.NPCS:
        m = maps.get(mid)
        if m is None: continue
        geo = W.Geo(m.d['pw'], m.d['ph'])
        used = {(int(q['x']), int(q['y'])) for q in npcs if q['map'] == mid}
        p = free_spot(m, W.cell_sim(geo, m.d['rect'], X, Y), used)
        if p is None: continue
        md, sc = (hpt_model, 1.0) if role == 'hoaphungvld' else gen_hoaphung.model_of(tpl)
        npcs.append({'id': nid, 'name': vi, 'zh': gen_hoaphung.catalog().get(tpl, {}).get('res_type') or tpl, 'role': role, 'map': mid, 'x': p[0], 'y': p[1],
                     'model': md, 'scale': sc, 'female': False})
    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/jx2world.py link --batch 3 (Tools/Jx2Gen/jx2link.py, hàm tangkiem).',
         '// Điểm quái các ải Tàng Kiếm Sơn Trang từ settings/藏剑山庄/spawner/cangjian_spawner.txt của server JX2, đổi ra ô sim của map ải.',
         'namespace LacKiem.Data', '{',
         '    /// <summary>Một điểm quái của ải: loại (TangKiem.MOBS), ô sim; Placed là quái đặt sẵn, còn lại sinh lại mỗi Period chu kỳ, tối đa Max lần</summary>',
         '    public sealed class TkSpawn { public string Kind; public double X, Y; public bool Placed; public double Period, Max; }', '',
         '    public static class TangKiemGen', '    {',
         '        /// <summary>Số ải → map JX2 của ải</summary>',
         '        public static readonly System.Collections.Generic.Dictionary<int, string> MAP = new System.Collections.Generic.Dictionary<int, string> { %s };' % ', '.join('[%d] = "jx%d"' % (s, mid) for s, mid in TK_STAGE_MAP.items()),
         '        /// <summary>Số ải → điểm vào (ô sim; chỗ Sứ giả đứng đầu ải) và chỗ boss xuất hiện</summary>']
    entry, boss, spawns, pos, traps = {}, {}, {}, {}, {}
    for st, mid in TK_STAGE_MAP.items():
        m = maps.get(mid)
        if m is None: continue
        geo = W.Geo(m.d['pw'], m.d['ph'])
        if m.entry: entry[st] = m.entry
        if st in TK_BOSS:
            b = tk_spot(m, geo, *TK_BOSS[st])
            if b: boss[st] = b
        out = []
        for r in rows:
            if int(r[2]) != st: continue
            kind = TK_KIND.get(r[5].strip())
            if kind is None: continue
            p = tk_spot(m, geo, int(r[3]), int(r[4]))
            if p is None: continue
            placed = int(r[0]) >= 10000
            out.append('new TkSpawn { Kind = "%s", X = %.1f, Y = %.1f, Placed = %s, Period = %s, Max = %s }' % (
                kind, p[0], p[1], 'true' if placed else 'false', (r[8] if len(r) > 8 else '') or '0', (r[11] if len(r) > 11 else '') or '0'))
        spawns[st] = out
        if st in TK_POS:
            pos[st] = [p for p in (tk_spot(m, geo, X, Y) for X, Y in TK_POS[st]) if p]
        # Luống hoa ải 3: cụm trap của map ải gọi script Sứ giả Tàng Kiếm (ACT3_Trap: giẫm lên là đếm), ô sim và bán kính; trap ải 1
        # (ACT1_Trap, mai phục ở cổng) đã bị tắt trong script gốc nên không lấy
        tr = [t for t in m.d['traps'] if '藏剑使者' in (t.get('script') or '')]
        if tr and st == 3: traps[st] = [(t['x'], t['y'], t['ext']) for t in tr]
    L.append('        public static readonly System.Collections.Generic.Dictionary<int, double[]> ENTRY = new System.Collections.Generic.Dictionary<int, double[]> { %s };' % ', '.join('[%d] = new[] { %.1f, %.1f }' % (s, e[0], e[1]) for s, e in entry.items()))
    L.append('        public static readonly System.Collections.Generic.Dictionary<int, double[]> BOSS = new System.Collections.Generic.Dictionary<int, double[]> { %s };' % ', '.join('[%d] = new[] { %.1f, %.1f }' % (s, e[0], e[1]) for s, e in boss.items()))
    L.append('        /// <summary>Số ải → các chỗ quái do luật ải gọi ra (ải 3: 8 chỗ Lão bộc), mỗi chỗ hai số x, y</summary>')
    L.append('        public static readonly System.Collections.Generic.Dictionary<int, double[]> POS = new System.Collections.Generic.Dictionary<int, double[]> { %s };' % ', '.join('[%d] = new[] { %s }' % (s, ', '.join('%.1f, %.1f' % p for p in ps)) for s, ps in pos.items()))
    L.append('        /// <summary>Số ải → luống hoa (giẫm lên là đếm), mỗi luống ba số x, y, bán kính</summary>')
    L.append('        public static readonly System.Collections.Generic.Dictionary<int, double[]> TRAP = new System.Collections.Generic.Dictionary<int, double[]> { %s };' % ', '.join('[%d] = new[] { %s }' % (s, ', '.join('%.2f, %.2f, %.2f' % t for t in ts)) for s, ts in traps.items()))
    L.append('        public static readonly System.Collections.Generic.Dictionary<int, TkSpawn[]> SPAWN = new System.Collections.Generic.Dictionary<int, TkSpawn[]>')
    L.append('        {')
    for st, out in spawns.items():
        if out: L.append('            [%d] = new[] { %s },' % (st, ', '.join(out)))
    L += ['        };', '    }', '}', '']
    with open(os.path.join(CORE, 'TangKiemGen.cs'), 'w', encoding='utf8') as f: f.write('\n'.join(L))
    print('  Tàng Kiếm: %d Sứ giả, điểm quái %s' % (len(TK_SUGIA), ', '.join('ải %d: %d' % (s, len(o)) for s, o in spawns.items())))


def write_cs(maps, npcs, town_lvl, batch):
    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/jx2world.py link --batch %d (quy đổi tọa độ ở đầu jx2world.py).' % batch,
         '// Nguồn: map gốc của client JX2 offline (region, bảng tìm đường, bảng NPC, điểm vào, điểm nhiệm vụ sát thủ của server làm gợi ý chỗ đặt bãi);',
         '// mẫu và cấp quái theo npcs.txt của server qua npc_replace_name (Jx2Npcs.SORTS, Tools/Jx2Gen/gen_npcs.py).',
         'using System;', 'using System.Collections.Generic;', 'using LacKiem.Core;', '', 'namespace LacKiem.Data', '{',
         '    /// <summary>Cổng chuyển map của map JX2: đứng trong bán kính R quanh (X, Y) thì sang map To tại (Tx, Ty)</summary>',
         '    public sealed class Jx2Portal { public double X, Y, R; public string To; public double Tx, Ty; }', '',
         '    /// <summary>',
         '    /// Một map tĩnh lấy từ JX2: lưới ô chặn N×N (Jx2Grids, nén theo đoạn), điểm vào, cổng, tâm bãi quái (CampXY, cùng thứ tự MapDef.Camps)',
         '    /// và tên gốc của quái từng bãi (CampSrc, để tra lại khi bảng quái JX2 đổi); Ppu và OffY để lớp hình đặt ảnh gốc.',
         '    /// </summary>',
         '    public sealed class Jx2Map',
         '    {',
         '        public string Id; public int Jx, N; public double Ppu, OffY, EntryX, EntryY; public Jx2Portal[] Portals;',
         '        public double[] CampXY; public string[] CampSrc;',
         '        /// <summary>Chỗ đứng của boss map (MapDef.Boss); NaN là map không có boss</summary>',
         '        public double BossX = double.NaN, BossY = double.NaN;',
         '        /// <summary>Vùng của game gốc (江南区…) và số đợt dựng</summary>',
         '        public string Region; public int Batch;',
         '        /// <summary>Lưới ô chặn: 1 là chặn. Giải từ chuỗi các độ dài đoạn xen kẽ (đoạn chặn trước), mỗi độ dài là số nguyên 7 bit nối tiếp</summary>',
         '        public byte[] Block()',
         '        {',
         '            var b = Convert.FromBase64String(Jx2Grids.Of(Id)); var r = new byte[N * N]; int p = 0, k = 0; byte v = 1;',
         '            while (p < b.Length)',
         '            {',
         '                int run = 0, sh = 0; byte c;',
         '                do { c = b[p++]; run |= (c & 0x7f) << sh; sh += 7; } while ((c & 0x80) != 0 && p < b.Length);',
         '                for (int i = 0; i < run && k < r.Length; i++) r[k++] = v;',
         '                v ^= 1;',
         '            }',
         '            while (k < r.Length) r[k++] = 1;',
         '            return r;',
         '        }',
         '    }', '',
         '    public static class Jx2Maps',
         '    {',
         '        /// <summary>Thành xuất phát của nhân vật mới (Tuyền Châu, cạnh hai bãi cấp 1 tới 10 của game gốc)</summary>',
         '        public const string START = "jx100";',
         '        public static bool Has(string id) => id != null && ALL.ContainsKey(id);', '',
         '        /// <summary>Thành chính và cấp bãi thấp quanh thành đó (phần tư dưới của cấp bãi đầu các map nhận thành làm Hub), tăng dần</summary>',
         '        public static readonly (string Id, double Lvl)[] TOWNS =', '        {']
    for c, l in sorted(town_lvl.items(), key=lambda t: (t[1], t[0])):
        L.append('            ("jx%d", %d),' % (c, min(l, 999)))
    L += ['        };',
          '        /// <summary>Thành hợp cấp: thành có cấp bãi thấp nhất không quá cấp nhân vật, cao nhất trong số đó; không có thì START</summary>',
          '        public static string TownFor(double lvl) { string r = START; double best = double.NegativeInfinity; foreach (var t in TOWNS) if (t.Lvl <= lvl && t.Lvl > best) { best = t.Lvl; r = t.Id; } return r; }', '',
          '        public static readonly Dictionary<string, Jx2Map> ALL = new Dictionary<string, Jx2Map>', '        {']
    defs = []
    for m in sorted(maps.values(), key=lambda x: x.id):
        ps = ', '.join('new Jx2Portal { X = %.1f, Y = %.1f, R = %.1f, To = "jx%d", Tx = %.1f, Ty = %.1f }' % (p['x'], p['y'], p['r'], p['to'], p['tx'], p['ty']) for p in m.portals)
        xy = ', '.join('%.1f, %.1f' % (c[3], c[4]) for c in m.camps)
        src = ', '.join(cs_str(c[1]) for c in m.camps)
        L.append('            ["jx%d"] = new Jx2Map { Id = "jx%d", Jx = %d, N = %d, Ppu = %d, OffY = %r, EntryX = %.1f, EntryY = %.1f, Region = %s, Batch = %d,' % (
            m.id, m.id, ALIAS_MAPS[m.id][0] if m.id in ALIAS_MAPS else m.id, m.n, W.PPU, m.d['offy'], m.entry[0], m.entry[1], cs_str(m.d['group']), batch_of(m.d['group'])))
        L.append('                Portals = new Jx2Portal[] { %s },' % ps)
        bp = (', BossX = %.1f, BossY = %.1f' % m.bosspt) if m.boss and m.bosspt else ''
        L.append('                CampXY = new double[] { %s }, CampSrc = new string[] { %s }%s },' % (xy, src, bp))
        reg = REGION_VI.get(m.d['group'], '')
        name = vi_name(m.d['name'])
        where = '' if m.d['group'] == '世界地图' else ' vùng %s' % reg
        if not m.town and not m.camps:
            desc = '%s%s, không có quái thường.' % ({'dong': 'Hang động', 'phai': 'Đất môn phái', 'phu': 'Bí cảnh', 'ngoai': 'Dã ngoại'}[m.kind], where)
            camps = 'new List<CampDef>()'
            lo, hi = 1, 125
        elif m.town:
            desc = ('Thành thị vùng %s.' % reg) if m.kind == 'thanh' else ('Đất %s vùng %s, không có quái.' % ('môn phái' if m.kind == 'phai' else 'yên tĩnh', reg))
            camps = 'new List<CampDef>()'
            lo, hi = 1, 125
        else:
            lo, hi = min(c[0] for c in m.camps), max(c[0] for c in m.camps)
            kind_vi = {'dong': 'Hang động', 'phai': 'Đất môn phái', 'ngoai': 'Dã ngoại', 'phu': 'Bí cảnh'}[m.kind]
            desc = '%s%s, quái cấp %d đến %d.' % (kind_vi, where, lo, hi)
            camps = 'new List<CampDef> { %s }' % ', '.join('new CampDef { Mob = "%s", Lvl = %d }' % (c[2], c[0]) for c in m.camps)
        theme = 'town' if m.town else ('grave' if m.kind == 'dong' else 'bamboo')
        boss = (', Boss = new MapBoss { Mob = "%s", Lvl = %d, Respawn = 180 }' % (m.boss[0], m.boss[1] if m.boss[2] else max(m.boss[1], hi + 2))) if m.boss and m.bosspt else ''
        defs.append('            new MapDef { Id = "jx%d", Name = %s, Desc = %s, Min = %d, Max = %d, Size = %d, Seed = %d, Theme = "%s", %sKind = "%s", Hub = "jx%d", Camps = %s%s },' % (
            m.id, cs_str(name), cs_str(desc), lo, hi, m.n, m.id, theme, 'Town = true, ' if m.town else '', m.kind, m.hub, camps, boss))
    L += ['        };', '',
          '        /// <summary>MapDef của các map JX2; World.MAPS nối thêm (không qua World.Enlarge: cỡ do dữ liệu quyết định)</summary>',
          '        public static readonly List<MapDef> MAPS = new List<MapDef>', '        {'] + defs + ['        };', '']
    L += ['        static Look Np(string c1, string c2, string c3, string hat, string weapon) => new Look { Body = "human", C1 = c1, C2 = c2, C3 = c3, Hat = hat, Weapon = weapon, Hair = "#2a2420" };', '',
          '        /// <summary>',
          '        /// NPC các thành JX2 (bảng NPC của server: tên, chỗ đứng; thành thiếu bảng thì dựng tối thiểu xa phu, thuốc, tạp hóa, rèn, truy nã quanh',
          '        /// điểm vào). Vai theo tên gốc: bán thuốc, bán đồ, rèn, xa phu, sứ giả môn phái (bái sư và sư môn), bộ đầu (truy nã), chủ lôi đài,',
          '        /// Bách Hiểu Sinh (trùng sinh, tạm). NPC khác chỉ đứng cho có thành. Hình tạm theo vai, chờ bảng hình NPC JX2.',
          '        /// </summary>',
          '        public static readonly List<NpcDef> NPCS = new List<NpcDef>', '        {']
    for q in npcs:
        role = 'Arena.ROLE' if q['role'] == 'arena' else (cs_str(q['role']) if q['role'] else 'null')
        hint = HINT.get(q['role'])
        ov = NPC_ROLE_CS.get((q['map'], q['zh']))
        if ov:
            role, hint = ov
        if q.get('model'):
            look = 'new Look { Body = "human"%s, Model = %s, Scale = %s }' % (', Female = true' if q['female'] else '', cs_str(q['model']), ('%.2f' % q['scale']).rstrip('0').rstrip('.'))
        else:
            lk = LOOK.get(q['role'], LOOK[None])
            look = 'Np("%s", "%s", "%s", %s, %s)' % (lk[0], lk[1], lk[2], cs_str(lk[3]) if lk[3] else 'null', cs_str(lk[4]) if lk[4] else 'null')
        L.append('            new NpcDef { Id = "%s", Name = %s, Role = %s, Map = "jx%d", X = %.1f, Y = %.1f, Look = %s%s }, // %s' % (
            q['id'], cs_str(q['name']), role, q['map'], q['x'], q['y'], look, (', Hint = %s' % cs_str(hint)) if hint else '', q['zh']))
    L += ['        };', '    }', '}', '']
    with open(os.path.join(CORE, 'Jx2Maps.cs'), 'w', encoding='utf8') as f:
        f.write('\n'.join(L))
    G = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/jx2world.py link (lưới ô chặn của map JX2, nén theo đoạn, base64).',
         'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{', '    public static class Jx2Grids', '    {',
         '        public static string Of(string id) => G.TryGetValue(id, out var s) ? s : "";',
         '        static readonly Dictionary<string, string> G = new Dictionary<string, string>', '        {']
    for m in sorted(maps.values(), key=lambda x: x.id):
        G.append('            ["jx%d"] = "%s",' % (m.id, W.rle(m.g)))
    G += ['        };', '    }', '}', '']
    with open(os.path.join(CORE, 'Jx2Grids.cs'), 'w', encoding='utf8') as f:
        f.write('\n'.join(G))
    meta = os.path.join(CORE, 'Jx2Grids.cs.meta')
    if not os.path.exists(meta):
        import uuid
        with open(meta, 'w') as f:
            f.write('fileFormatVersion: 2\nguid: %s\n' % uuid.uuid4().hex)


def batch_of(group):
    for b, gs in W.BATCH.items():
        if group in gs:
            return b
    return 3
