# Sinh Assets/Game/Core/Data/HoaPhungGen.cs cho chuỗi nhiệm vụ Hỏa Phụng (gtask 258 tới 270) và Vạn Linh Đài (docs/thiet-ke/hoa-phung.md;
# research/van-linh-dai/vld_rules.md, vld_spawns.tsv):
#  - tọa độ server (script/task/huofengtask/server_start.lua, npc_enter_wanlingtai.lua, npc_update_huofeng_lv3.lua, global/autoexec.lua) đổi ra ô
#    sim bằng jx2world.cell_sim: Đông Trấn mộ Tướng quân ở Hoàng Lăng mộ thất tầng 2 (514), điểm vào Vạn Linh Đài (8011, dùng chung địa hình và
#    lưới của 6067 Hoa Sơn Điện: jx2link.ALIAS_MAPS), chỗ về Côn Lôn (509) khi rời Vạn Linh Đài;
#  - chỉ số mẫu "Trấn mộ lãnh quân" (npcs.json, cùng luật gen_yenvan.py); boss Hoang Hỏa Lưu Kim (Chân thân) dùng mẫu TYT_HHHLJ của ThaiNhatThapGen;
#  - model các mẫu đọc từ Tools/Jx2Gen/hp_models.tsv do gen_npcs.py ghi (NPC Đệ Tử Côn Lôn, Hỏa Long Đỉnh, Yêu Hồ, thạch trụ do jx2link.py dựng).
# Chạy: python3 -I Tools/Jx2Gen/gen_hoaphung.py; khi thêm mẫu mới thì chạy gen_npcs.py rồi chạy lại script này, rồi jx2world.py link --batch 3
import functools
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
import gen_yenvan as GY  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'HoaPhungGen.cs')
MODELS_TSV = os.path.join(W.ROOT, 'Tools', 'Jx2Gen', 'hp_models.tsv')
DTMTQ = (514, 1803, 2983)                     # Đông Trấn mộ Tướng quân (autoexec.lua dòng 1349 tới 1352)
VLD_ENTRY = (6067, 1554, 3222)                # điểm vào Vạn Linh Đài (npc_enter_wanlingtai.lua dòng 59 tới 62), lưới của 6067
VLD_BACK = (509, 1586, 3117)                  # chỗ về Côn Lôn khi rời Vạn Linh Đài (npc_update_huofeng_lv3.lua dòng 67 tới 70)
# NPC jx2link.py dựng (tên Việt, vai, map, X, Y, mẫu server); thứ tự giữ ổn định cho id
NPCS = [
    ('jx329_dtcl', 'Đệ Tử Côn Lôn', 'detuconlon', 329, 1731, 3429, 'Côn Luân Nam đệ tử'),
    ('jx328_dtcl', 'Đệ Tử Côn Lôn', 'detuconlon', 328, 1711, 3258, 'Côn Luân Nam đệ tử'),
    ('jx512_dtcl', 'Đệ Tử Côn Lôn', 'detuconlon', 512, 2061, 3404, 'Côn Luân Nam đệ tử'),
    ('jx329_hld', 'Hỏa Long Đỉnh', 'hoalongdinh', 329, 1753, 3438, 'Lò nướng bánh'),
    ('jx509_yeuho', 'Yêu Hồ', 'yeuho', 509, 1581, 3109, 'Hồ Yêu'),
    ('jx509_tru1', 'Thiên Nguyên Pháp Trận Thạch Trụ', None, 509, 1577, 3098, 'tianyuanshizhu'),
    ('jx509_tru2', 'Thiên Nguyên Pháp Trận Thạch Trụ', None, 509, 1587, 3099, 'tianyuanshizhu'),
    ('jx509_tru3', 'Thiên Nguyên Pháp Trận Thạch Trụ', None, 509, 1589, 3115, 'tianyuanshizhu'),
    ('jx509_tru4', 'Thiên Nguyên Pháp Trận Thạch Trụ', None, 509, 1580, 3120, 'tianyuanshizhu'),
    ('jx509_tru5', 'Thiên Nguyên Pháp Trận Thạch Trụ', None, 509, 1572, 3112, 'tianyuanshizhu'),
    ('jx8011_hpt', 'Hỏa Phụng Tử', 'hoaphungvld', 8011, 1552, 3211, 'Côn Lôn Tân Phó Chưởng Môn'),
    # Ngũ Hành Tôn Giả ở Thành Đô: dưỡng thành Kim Xà (script/equip_feed/equip_feed_npc.lua, docs/thiet-ke/kim-xa.md vòng 2)
    ('jx300_nhtg', 'Ngũ Hành Tôn Giả', 'nguhanhtongia', 300, 1921, 3576, 'Côn Lôn Tân Chưởng Môn'),
    # Liên Chi ở Biện Kinh: Sự kiện tháng (script/ksgvn/autoexec/autoload_npc.lua dòng 6, mẫu Chủ quản Hỏa Khí phòng; docs/thiet-ke/su-kien-thang.md)
    ('jx200_lienchi', 'Liên Chi', 'lienchi', 200, 1332, 2794, 'Chủ quản Hỏa Khí phòng'),
    # Hoàn Nhan Hy Y ở Tương Dương: đục lỗ, khảm, tháo, ghép đá quý (settings/static_script/gem/imp_npc_gem.lua dòng 6, mẫu Gem_Npc; docs/thiet-ke/da-quy.md)
    ('jx350_hnhy', 'Hoàn Nhan Hy Y', 'daquy', 350, 1381, 3017, 'Gem_Npc'),
    # Nhạc Bất Quần ở Hoa Sơn: đột phá cảnh giới Kinh mạch (岳不群.lua, research/kinh-mach/kinh-mach.md mục 1.2; Data/KinhMach.cs)
    ('jx502_nbq', 'Nhạc Bất Quần', 'kinhmach', 502, 1682, 3102, 'Nhạc Bất Quần'),
    # Bát Quái (docs/thiet-ke/bat-quai.md; global/autoexec.lua dòng 769 tới 773, 1362 tới 1366): Thần Du Chân Nhân ở Biện Kinh, Thành Đô, Tuyền Châu
    # (mẫu Võ Đang chưởng môn) kích hoạt món Bát Quái; Công Dã binh, khí, cụ ở Tương Dương, Dương Châu, Đại Lý (mẫu Chủ Vũ khí Trung Nguyên) tặng Tụ Linh Đỉnh
    ('jx200_tdcn', 'Thần Du Chân Nhân', 'thandu', 200, 1151, 2850, 'Võ Đang  chưởng môn'),
    ('jx300_tdcn', 'Thần Du Chân Nhân', 'thandu', 300, 1975, 3552, 'Võ Đang  chưởng môn'),
    ('jx100_tdcn', 'Thần Du Chân Nhân', 'thandu', 100, 1379, 2858, 'Võ Đang  chưởng môn'),
    ('jx350_cdb', 'Công Dã binh', 'congda', 350, 1399, 2997, 'Chủ Vũ khí Trung Nguyên'),
    ('jx150_cdk', 'Công Dã khí', 'congda', 150, 1647, 3149, 'Chủ Vũ khí Trung Nguyên'),
    ('jx400_cdc', 'Công Dã cụ', 'congda', 400, 1493, 3053, 'Chủ Vũ khí Trung Nguyên'),
]
NAMES = ['Trấn mộ lãnh quân', 'Côn Luân Nam đệ tử', 'Lò nướng bánh', 'Hồ Yêu', 'tianyuanshizhu', 'Côn Lôn Tân Chưởng Môn', 'Chủ quản Hỏa Khí phòng', 'Gem_Npc', 'Nhạc Bất Quần',
         'Võ Đang  chưởng môn', 'Chủ Vũ khí Trung Nguyên']


@functools.lru_cache(maxsize=None)
def catalog():
    cat = json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npcs.json')))['npcs']
    by_name = {}
    for s in cat:
        by_name.setdefault(s['name'], s)
    return by_name


@functools.lru_cache(maxsize=None)
def models():
    r = {}
    if os.path.exists(MODELS_TSV):
        for ln in open(MODELS_TSV, encoding='utf8'):
            if ln.startswith('#') or not ln.strip():
                continue
            c = ln.rstrip('\n').split('\t')
            r[c[0]] = (c[1], float(c[2] or 1))
    return r


def model_of(name):
    """Look.Model, tỉ lệ dáng của mẫu name theo hp_models.tsv (None khi chưa có)"""
    s = catalog().get(name)
    md = models().get((s or {}).get('res_type') or '')
    return (md[0], md[1]) if md and md[0] else (None, 1.0)


def main():
    def spot(mid, X, Y):
        d, m, geo = GY.geo_of(mid)
        dist = L.bfs_dist(m, int(d['enter'][0]), int(d['enter'][1])) if d.get('enter') else None
        return GY.reach_spot(m, dist, W.cell_sim(geo, d['rect'], X, Y))
    by_name = catalog()
    mds = models()
    wx = {r['Tên mô phỏng']: r for r in json.load(open(os.path.join(GY.JX, 'catalog/rules/npc/npc_wuxing.json')))['rows']}
    P = lambda p: '{ %s, %s }' % (GY.num(p[0]), GY.num(p[1]))  # noqa: E731
    dt, ve, vb = spot(*DTMTQ), spot(*VLD_ENTRY), spot(*VLD_BACK)
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_hoaphung.py',
           '// Chuỗi Hỏa Phụng và Vạn Linh Đài: tọa độ server đổi ra ô sim (jx2world.cell_sim; Vạn Linh Đài 8011 dùng lưới 6067), chỉ số mẫu Đông Trấn mộ',
           '// Tướng quân (cùng luật gen_yenvan.py).',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class HoaPhungGen', '    {',
           '        /// <summary>Map của Đông Trấn mộ Tướng quân (Hoàng Lăng mộ thất tầng 2), Vạn Linh Đài, Côn Lôn</summary>',
           '        public const string DTMTQ_MAP = "jx514", VLD_MAP = "jx8011", KL_MAP = "jx509";',
           '        /// <summary>Đông Trấn mộ Tướng quân %s; điểm vào Vạn Linh Đài %s; chỗ về Côn Lôn %s</summary>' % (DTMTQ[1:], VLD_ENTRY[1:], VLD_BACK[1:]),
           '        public static readonly double[] DTMTQ = %s, VLD_ENTRY = %s, VLD_BACK = %s;' % (P(dt), P(ve), P(vb)),
           '        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>', '        {']
    for name in NAMES[:1]:
        s = by_name.get(name)
        if not s:
            sys.exit('thiếu mẫu %s trong catalog' % name)
        st = GY.stats(s, wx)
        pa, ma = s.get('phys_attack') or [0, 0], s.get('magic_attack') or [0, 0]
        f = ['Key = "%s"' % s['name'], 'Row = %d' % (s['row'] + 1), 'Kind = %d' % int(s.get('kind') or 0), 'Boss = %d' % int(s.get('boss') or 0),
             'Res = "%s"' % (s.get('res_type') or ''), 'Hp = %s' % GY.num(s.get('life') or 0),
             'AtkMin = %s' % GY.num(max(pa[0], ma[0])), 'AtkMax = %s' % GY.num(max(pa[1], ma[1])),
             'Def = %s' % GY.num(s.get('phys_defence') or 0), 'DefP = %s' % GY.num(s.get('phys_defence_pct') or 0),
             'Dodge = %s' % GY.num(s.get('dodge') or 0), 'Acc = %s' % GY.num(s.get('hit') or 0), 'Spd = %s' % GY.num(s.get('move_speed') or 0),
             'AtkSeries = %d' % int(s.get('atk_series') or 0), 'DefSeries = %d' % int(s.get('def_series') or 0)]
        for k in ('CritPt', 'CritDmg', 'AntiCrit', 'AntiCritD', 'PhaDich', 'VoCu', 'Recover', 'FastRec'):
            f.append('%s = %s' % (k, GY.num(st[k])))
        for k in ('EleAtk', 'EleDef'):
            if st[k] and any(st[k]):
                f.append('%s = new double[] { %s }' % (k, ', '.join(GY.num(x) for x in st[k])))
        f.append('Init = "%s"' % (s.get('init_script') or '').split('\\')[-1])
        f.append('MDef = %s' % GY.num(s.get('magic_defence') or 0)); f.append('MDefP = %s' % GY.num(s.get('magic_defence_pct') or 0))
        aura = GY.aura_of(s)
        if aura:
            f.append('Aura = %d' % aura)
        md = mds.get(s.get('res_type') or '')
        if md and md[0]:
            f.append('Model = "%s"' % md[0])
            if md[1] != 1:
                f.append('Hk = %s' % GY.num(md[1]))
        out.append('            ["%s"] = new YvMob { %s },' % (s['name'], ', '.join(f)))
    out += ['        };', '        /// <summary>Kiểu hiển thị server của các mẫu NPC chuỗi (gen_npcs.py đọc để ghi hp_models.tsv)</summary>',
            '        public static readonly string[] RES = { %s };' % ', '.join('"%s"' % (by_name[n].get('res_type') or '') for n in NAMES if n in by_name),
            '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('Đông Trấn', dt, 'vào Vạn Linh Đài', ve, 'về Côn Lôn', vb)
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
