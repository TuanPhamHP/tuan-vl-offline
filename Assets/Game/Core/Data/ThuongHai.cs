// Thương Hải Châu (沧海遗珠, mã server left_pearl): hệ trang bị 7 ô châu của JX2, docs/thiet-ke/thuong-hai-chau.md. Bảng châu, dòng, nhóm
// dòng phụ, giám định, tôi luyện, tách, bộ ở ThuongHaiData.cs (sinh bởi Tools/Jx2Gen/gen_left_pearl.py từ bảng thô của source server);
// tệp này là kiểu dữ liệu và luật: đổi trị số sang chỉ số game, sinh châu, giám định, tôi luyện, tách, bộ, điều kiện mở và đeo.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    /// <summary>Một viên châu: phân loại chi tiết JX2 (mã viên), tên "Loại-Tên", loại 1–20, cấp 1–7, dòng chính, nhóm dòng phụ, Vạn Tượng, tranh nhỏ, lớn, lời dẫn</summary>
    public sealed class LpPearl
    {
        public readonly int P, Cat, Lv, Main, Group;
        public readonly bool Wild;
        public readonly string Name, Small, Large, Desc;
        public LpPearl(int p, string name, int cat, int lv, int main, int group, bool wild, string small, string large, string desc)
        {
            P = p; Name = name; Cat = cat; Lv = lv; Main = main; Group = group; Wild = wild; Small = small; Large = large; Desc = desc;
        }
    }

    /// <summary>
    /// Một dòng: mã, loại hiệu ứng JX2, kiểu sự kiện (0 thường, 5 khi đánh trúng), chữ; dòng chính có trị từng cấp (Vals), dòng phụ có trị khởi
    /// đầu A và mức tăng mỗi lần tôi luyện trúng B (Vals null); xác suất và thời gian của dòng kích hoạt
    /// </summary>
    public sealed class LpAttr
    {
        public readonly int Id, Evt;
        public readonly string Magic, Desc;
        public readonly double[] Vals, Prob, Time;
        public readonly double A, B;
        public LpAttr(int id, string magic, int evt, string desc, double[] vals, double a, double b, double[] prob, double[] time)
        {
            Id = id; Magic = magic; Evt = evt; Desc = desc; Vals = vals; A = a; B = b; Prob = prob; Time = time;
        }
        public bool Sub => Vals == null;
    }

    /// <summary>Một dòng của nhóm dòng phụ: nhóm, mã dòng, trọng số xuất hiện, trọng số được tôi luyện</summary>
    public readonly struct LpGroupLine
    {
        public readonly int Group, Attr, Appear, Quench;
        public LpGroupLine(int group, int attr, int appear, int quench) { Group = group; Attr = attr; Appear = appear; Quench = quench; }
    }

    /// <summary>Một dòng bảng giám định: cấp viên chưa giám định, viên ra (mã viên), loại, trọng số</summary>
    public readonly struct LpIdentify
    {
        public readonly int Lv, P, Cat, Weight;
        public LpIdentify(int lv, int p, int cat, int weight) { Lv = lv; P = p; Cat = cat; Weight = weight; }
    }

    /// <summary>
    /// Một dòng bộ: loại hiệu ứng, trị a, b (trị ở cấp dòng n là a + (n − 1)·b, hiện chia 10), cấp dòng, chữ, mã lưu phái JX2 (0 là dòng
    /// chung; khác 0 là dòng riêng của lưu phái đó, cột AttrID3_&lt;mã&gt; của left_pearl_suit.txt, nhánh game theo Jx2Books.BranchOf)
    /// </summary>
    public sealed class LpSuitLine
    {
        public readonly string Magic, Desc;
        public readonly double A, B;
        public readonly int Lv, Route;
        public LpSuitLine(string magic, double a, double b, int lv, string desc, int route = 0) { Magic = magic; A = a; B = b; Lv = lv; Desc = desc; Route = route; }
    }

    /// <summary>Một bậc bộ châu: mã bộ, tên, loại châu theo ô 1–7, cấp bộ (bằng cấp châu thấp nhất), các dòng</summary>
    public sealed class LpSuit
    {
        public readonly int Id, Lv;
        public readonly string Name;
        public readonly int[] Perm;
        public readonly LpSuitLine[] Lines;
        public LpSuit(int id, string name, int[] perm, int lv, LpSuitLine[] lines) { Id = id; Name = name; Perm = perm; Lv = lv; Lines = lines; }
    }

    public static partial class ThuongHai
    {
        /// <summary>7 ô châu (khóa "1" … "7" trong Char.Pearls), Tráp 60 ô (Char.PearlBag)</summary>
        public const int SLOTS = 7, BAG_MAX = 60;
        /// <summary>Ô của món châu (Item.Slot), ngoài Items.SLOTS để đồ rơi thường không sinh ra châu</summary>
        public const string SLOT = "pearl";
        /// <summary>Trị số trong bảng gấp 10 lần số hiện (Vọng Thư bảng 50 hiện +5; khớp trang VNG), như Kim Xà</summary>
        public const double RAW_DIV = 10;
        /// <summary>Số dòng phụ theo cấp 1–7 (g_tLevelAttrCount của left_pearl.lua; VNG ghi cấp 4 có 2 dòng, theo script là 1)</summary>
        public static readonly int[] SUB_COUNT = { 0, 0, 1, 1, 2, 3, 4 };
        /// <summary>Tôi luyện từ cấp châu này (QuenchLeftPearl: "Thương Hải Châu cấp này không thể Tôi Luyện")</summary>
        public const int QUENCH_MIN_LV = 3;
        /// <summary>
        /// Điều kiện mở tính năng: cấp này (bản Trung Quốc mở bằng nhiệm vụ cấp 100) hoặc đã trùng sinh (VNG "chuyển sinh 1 trở lên"); script
        /// server chỉ đòi đã vào phái, xét riêng khi đeo
        /// </summary>
        public const double OPEN_LV = 100;
        /// <summary>Bột Trân Châu (2,102,215), món ở Char.Mats</summary>
        public const string DUST = "bot_tran_chau";
        /// <summary>
        /// Lật bài phó bản Kiếm Đãng Yên Vân (bảng CustomAward của server, pak_settings_s/12f480c7.txt, nhóm ở d8af9141.txt; phiên Văn Sức tìm
        /// ra): phần trăm ra viên chưa giám định cấp 1, 2, 3… của một lá. Lá miễn phí bản Thường (JD_free1) và Anh Hùng (YXJD_free1) cho viên
        /// khóa; lá trả phí 2 Thiên Kiêu Lệnh (JD_IB1, YXJD_IB1, hai bản như nhau) cho viên không khóa. Phần còn lại của lá là món khác
        /// </summary>
        public static readonly double[] CARD_FREE = { 10, 8, 4 }, CARD_FREE_HERO = { 22, 10, 5, 0.5 }, CARD_PAID = { 15, 15, 31.489, 5, 2.2, 0.2, 0.08 };
        /// <summary>
        /// Phần món khác của lá miễn phí JD_free1 và lá trả phí JD_IB1 (tên JX2, món game, số lượng, phần trăm; cộng với CARD_FREE, CARD_PAID
        /// đủ 100%): món game chưa có (Id null) thì lá đó chỉ báo tên, không nhận gì. Món của lá miễn phí đều khóa như bảng. Id mở đầu
        /// MonPhoBan.POT_ID là bình thuốc (Thiên Môn Hồng, Lam Dược quy về bình bậc 2)
        /// </summary>
        public static readonly (string Name, string Id, double N, double Pct)[] CARD_FREE_GOODS =
        {
            ("Tu Chân Yếu Quyết", Jx2Books.K_TU_CHAN, 1, 2), ("Tứ Linh Quy Nguyên Đơn", KinhMach.TU_LINH, 1, 2), ("Bồi Nguyên Đơn", KinhMach.BOI_NGUYEN, 1, 2),
            ("Thiên Môn Hồng Dược", MonPhoBan.POT_ID + "hp:1", 5, 8), ("Thiên Môn Lam Dược", MonPhoBan.POT_ID + "mp:1", 5, 8), ("Bạch Câu Hoàn", Economy.PILL, 1, 3),
            ("Tẩy Tâm Thạch Khoáng", MonPhoBan.KHOANG_TTT, 1, 4), ("Luyện Lô Thiết Khoáng", MonPhoBan.KHOANG_LLT, 1, 4), ("Thiết Tinh Cấp 1", VanKiemTrungCards.TT1, 1, 4), ("Thiết Tinh Cấp 2", VanSuc.THIET_TINH_2, 1, 2),
            ("Thiết Tinh Cấp 3", VanKiemTrungCards.TT3, 1, 6), ("Huy chương anh hùng", VanSuc.HUAN_CHUONG, 1, 12), ("Huy chương anh hùng", VanSuc.HUAN_CHUONG, 2, 6), ("Thái Nhất Đồng Quyển", "thai_nhat_dong_quyen", 1, 11),
            ("Đồng Tế Chi Nguyện", "dong_te_chi_nguyen", 1, 4),
        };
        public static readonly (string Name, string Id, double N, double Pct)[] CARD_PAID_GOODS =
        {
            ("Đại Bạch Câu hoàn", Economy.PILL_DAI, 1, 6), ("Bạch Câu Tiên đơn", MonPhoBan.BACH_CAU_TIEN, 1, 2), ("Đại Nhân sâm", "dai_nhan_sam", 1, 3),
            ("Huy chương anh hùng", VanSuc.HUAN_CHUONG, 1, 5), ("Huy chương anh hùng", VanSuc.HUAN_CHUONG, 2, 2), ("Thái Nhất Thiết Quyển", "thai_nhat_thiet_quyen", 1, 2), ("Túi Đá Quý Cấp 3", "tui_da_quy_3", 1, 2),
            ("Lưu Kim", VanSuc.LUU_KIM, 1, 5), ("Thiên Văn Thạch", VanSuc.THIEN_VAN, 1, 4), ("Cổ Kim Thạch", "co_kim_thach", 1, 0.03), ("Điểm Tinh Ngọc-Nhỏ", MonDe.DIEM_TINH_NGOC, 1, 0.001),
        };
        /// <summary>
        /// Thiên Kiêu Lệnh (2,97,236, món ở Char.Mats; khóa có tiền tố Shops.LOCK): lật lá trả phí tốn TKL_COST lệnh một lá, mỗi lần lật có
        /// PAID_MAX lá trả phí (Kiếm Đãng head.lua tCostItem {2, 97, 236, 2}, JDYY_MakeRequireTable 8 mục), mỗi lá cần 1 ô túi; giá Ngự Các
        /// TKL_XU xu một lệnh
        /// </summary>
        public const string TKL = "thien_kieu_lenh";
        public const double TKL_COST = 2, TKL_XU = 20;
        public const int PAID_MAX = 8;
        /// <summary>
        /// Một lá theo bảng (châu pearls, món khác goods: CARD_FREE và CARD_FREE_GOODS, CARD_PAID và CARD_PAID_GOODS): cấp viên chưa giám
        /// định (lv &gt; 0), hoặc thứ tự món khác (goods ≥ 0); gieo rng một lần
        /// </summary>
        public static void Card(double[] pearls, (string Name, string Id, double N, double Pct)[] goods, Rng rng, out int lv, out int gi)
        {
            double x = rng.Next() * 100; lv = 0; gi = -1;
            for (int i = 0; i < pearls.Length; i++) { x -= pearls[i]; if (x < 0) { lv = i + 1; return; } }
            for (int i = 0; i < goods.Length; i++) { x -= goods[i].Pct; if (x < 0) { gi = i; return; } }
            gi = goods.Length - 1;
        }
        /// <summary>
        /// Nguồn châu: theo server chỉ có lật bài qua ải Kiếm Đãng Yến Vân (CARD_FREE, CARD_PAID; lá tạm sau mỗi ải Tàng Kiếm đã bỏ). Nguồn
        /// riêng của game [Đ]: trùm từ BOSS_LV bị hạ có BOSS_P ra một viên không khóa, cấp theo DROP_W (cấp 4/5/6/7 theo thứ tự của Bách Bảo
        /// Rương server KSG 1,5 / 0,75 / 0,25 / 0,07)
        /// </summary>
        public const double BOSS_P = 0.25, BOSS_LV = 100;
        public static readonly double[] DROP_W = { 12, 6, 3, 1.5, 0.75, 0.25, 0.07 };
        /// <summary>Tên 20 loại theo chữ Hán trong tên tranh (cột Phân loại của left_pearl.txt)</summary>
        public static readonly string[] CAT_NAME = { "", "Nhật", "Nguyệt", "Tinh", "Thần", "Thiên", "Địa", "Sơn", "Hải", "Phong", "Vụ", "Xuân", "Hạ", "Thu", "Đông", "Thủy", "Thạch", "Vân", "Vũ", "Tuyết", "Sương" };

        // ---------------- tra bảng ----------------
        static Dictionary<int, LpPearl> byP;
        static Dictionary<int, LpAttr> byA;
        static Dictionary<int, List<LpGroupLine>> byG;
        static void Index()
        {
            if (byP != null) return;
            var p = new Dictionary<int, LpPearl>(); foreach (var x in PEARLS) p[x.P] = x;
            var a = new Dictionary<int, LpAttr>(); foreach (var x in ATTRS) a[x.Id] = x;
            var g = new Dictionary<int, List<LpGroupLine>>();
            foreach (var x in GROUPS) { if (!g.TryGetValue(x.Group, out var l)) g[x.Group] = l = new List<LpGroupLine>(); l.Add(x); }
            byA = a; byG = g; byP = p;
        }
        public static LpPearl Pearl(int p) { Index(); return byP.TryGetValue(p, out var x) ? x : null; }
        public static LpAttr Attr(int id) { Index(); return byA.TryGetValue(id, out var x) ? x : null; }
        public static List<LpGroupLine> Group(int id) { Index(); return byG.TryGetValue(id, out var x) ? x : new List<LpGroupLine>(); }
        /// <summary>Mã mẫu của món châu (Item.T): "lp" + mã viên</summary>
        public static string Tid(int p) => "lp" + p;
        /// <summary>Viên của món châu; null nếu món không phải châu</summary>
        public static LpPearl Of(Item it)
        {
            if (it?.T == null || it.Slot != SLOT || !it.T.StartsWith("lp") || !int.TryParse(it.T.Substring(2), out var p)) return null;
            return Pearl(p);
        }
        public static bool Is(Item it) => Of(it) != null;
        /// <summary>Tên hiện của món châu như script ("%s(cấp %d)")</summary>
        public static string Title(LpPearl p) => p.Name + "(cấp " + p.Lv + ")";

        // ---------------- trị số sang chỉ số game ----------------
        /// <summary>
        /// Loại hiệu ứng của châu mà Jx2Attrs.MAGIC chưa có nhưng game đã có chỉ số tương ứng, xét trước MAGIC và chỉ áp cho châu (như
        /// KimXa.ALIAS): hộ giáp (Ngự Kình) cộng cả hộ giáp ngoại, nội công (lô 14 chiêu JX2), tốc chạy, tỷ lệ xuất chiêu (xác suất lên tầng như
        /// Khởi Vũ), bỏ qua giảm thọ thương (Stats.IgnHalf), điểm công ngũ hành. Mỗi khóa: tên khóa, hệ số, có phải phần trăm
        /// </summary>
        static readonly Dictionary<string, (string K, double M, bool Pct)[]> ALIAS = new Dictionary<string, (string, double, bool)[]>
        {
            ["state_armor_add"] = new[] { ("parmor", 1.0, false), ("marmor", 1.0, false) },
            ["state_move_speed_percent_add"] = new[] { ("speed", 1.0, true) },
            ["state_cast_technique_rate"] = new[] { ("tierP", 1.0, true) },
            ["state_ignore_enemy_half_damage"] = new[] { ("ignHalf", 1.0, true) },
            // Bạo kích theo engine (SO2GameSvrD): Điểm Bạo Kích cộng thẳng vào xác suất bạo kích (mỗi điểm 1%, Jx2Attrs.MAGIC của đồ thường đang
            // quy sang sát thương chí mạng), phòng thủ bạo kích trừ vào xác suất đó; bạo kích cộng thêm cộng vào phần thêm của đòn bạo kích
            // (10% gốc), giảm sát thương bạo kích trừ vào phần đó
            ["state_critical_point_increase"] = new[] { ("crit", 1.0, true) }, ["state_def_critical_point_increase"] = new[] { ("critDef", 1.0, true) },
            ["state_critical_damage_increase"] = new[] { ("critD", 1.0, true) }, ["state_def_critical_damage_increase"] = new[] { ("critDRes", 1.0, true) },
            ["state_destiny_attack_point_add"] = new[] { ("phaDich", 1.0, false) }, ["state_destiny_armor_point_add"] = new[] { ("voCu", 1.0, false) },
            ["state_attack_buff_time"] = new[] { ("atkBuffT", 1.0, true) }, ["state_defence_buff_time"] = new[] { ("defBuffT", 1.0, true) },
            // miễn dịch phá phòng (state_ignore_ignore_defence) đi Jx2Attrs.MAGIC dùng chung từ 29/12/2026
            ["state_spatter"] = new[] { ("spatter", 1.0, true) },
            // điểm công ngũ hành như Văn Sức (VanSuc.ELE_KEY; Chars.CalcStats cộng vào Stats.EleAtk)
            ["state_element_metal_attack_point_add"] = new[] { ("ea_kim", 1.0, false) }, ["state_element_wood_attack_point_add"] = new[] { ("ea_moc", 1.0, false) },
            ["state_element_water_attack_point_add"] = new[] { ("ea_thuy", 1.0, false) }, ["state_element_fire_attack_point_add"] = new[] { ("ea_hoa", 1.0, false) },
            ["state_element_earth_attack_point_add"] = new[] { ("ea_tho", 1.0, false) }, ["state_element_all_attack_point_add"] = new[] { ("ea_all", 1.0, false) },
        };
        /// <summary>
        /// Dòng sự kiện hạ địch theo mã dòng (25, 26: loại "state_npc_event_2_magic|…|state_none", engine gọi hiệu ứng 920…1280 khi hạ đối
        /// phương, trị là phần cuối, chữ /v3): hồi sinh lực, nội lực như dòng đồ state_add_life_immd, state_add_neili_immd
        /// </summary>
        static readonly Dictionary<int, (string K, double M, bool Pct)[]> BY_ID = new Dictionary<int, (string, double, bool)[]>
        {
            [25] = new[] { ("killHp", 1.0, false) }, [26] = new[] { ("killMp", 1.0, false) },
        };
        /// <summary>Tiền tố khóa của dòng kích hoạt khi đánh trúng: không cộng vào chỉ số, Procs dựng thành tăng sức xấu gắn lên đối phương</summary>
        public const string PROC_K = "lpp_";
        /// <summary>
        /// Dòng kích hoạt khi đánh trúng (kiểu sự kiện 5) theo loại hiệu ứng: khóa lưu trên món (đánh dấu dòng kích hoạt, giữ trị đã quy) cho điểm
        /// ngoại phòng, nội phòng, phần trăm phòng thủ trang bị ngoại, nội, xuyên hộ giáp (Buff.ArmorDec; hộ giáp chỉ trừ ở đòn giữa người với
        /// người), độc sát (điểm mỗi giây). Kiểu hiệu ứng khi kích không theo khóa này mà theo loại hiệu ứng của dòng (Procs)
        /// </summary>
        /// <remarks>
        /// Dòng 18, 20, 60, 61 (state_*_parmor_per_dec) trước 29/12/2026 lưu khóa lpp_pdefR, lpp_mdefR và giảm tỉ lệ phòng; nay giảm phần trăm điểm
        /// phòng đúng loại như dòng đồ cùng magic (docs/thiet-ke/co-che-lech-29-12.md mục 1). Món cũ giữ khóa cũ, không cần đổi
        /// </remarks>
        static readonly Dictionary<string, (string K, double M, bool Pct)[]> PROC = new Dictionary<string, (string, double, bool)[]>
        {
            ["state_physical_def_point_dec"] = new[] { (PROC_K + "pdef", 1.0, false) }, ["state_neili_defence_point_dec"] = new[] { (PROC_K + "mdef", 1.0, false) },
            ["state_physical_parmor_per_dec"] = new[] { (PROC_K + "pdefP", 1.0, true) }, ["state_magic_parmor_per_dec"] = new[] { (PROC_K + "mdefP", 1.0, true) },
            ["state_armor_dec"] = new[] { (PROC_K + "armor", 1.0, false) }, ["state_poison_damage"] = new[] { (PROC_K + "poison", 1.0, false) },
        };
        static readonly (string K, double M, bool Pct)[] NONE = new (string, double, bool)[0];
        /// <summary>Loại hiệu ứng sang các khóa chỉ số game (ALIAS rồi Jx2Attrs.MagicKey, cùng đường với dòng đồ JX2); rỗng nếu game chưa có</summary>
        static (string K, double M, bool Pct)[] KeysOf(string magic)
        {
            if (magic != null && ALIAS.TryGetValue(magic, out var al)) return al;
            if (!Jx2Attrs.MagicKey(magic, out var key, out var m) || !Jx2Attrs.CURVE.TryGetValue(key, out var d)) return NONE;
            return new[] { (key, m, d.Pct) };
        }
        /// <summary>Khóa của dòng a: kích hoạt khi đánh trúng theo PROC, dòng sự kiện hạ địch theo BY_ID, dòng thường theo loại hiệu ứng</summary>
        static (string K, double M, bool Pct)[] KeysOf(LpAttr a)
        {
            if (a == null) return NONE;
            if (a.Evt == 5) return PROC.TryGetValue(a.Magic, out var pr) ? pr : NONE;
            if (a.Evt != 0) return NONE;
            return BY_ID.TryGetValue(a.Id, out var k) ? k : KeysOf(a.Magic);
        }
        /// <summary>Dòng có tác dụng trong game: loại hiệu ứng (hay kiểu kích hoạt khi đánh trúng) game đã có</summary>
        public static bool Live(LpAttr a) => KeysOf(a).Length > 0;
        /// <summary>Hiệu ứng của một dòng phát sinh khi mặc (loại hiệu ứng magic, trị thô raw) theo cùng cách quy của châu; Đá quý dùng (Data/Gem.cs)</summary>
        internal static List<Affix> GemVal(string magic, double raw, string j) => Val(KeysOf(magic), raw, j, 0);
        /// <summary>
        /// Hiệu ứng của trị thô raw: chia 10, nhân hệ số của loại hiệu ứng, khóa phần trăm chia thêm 100; J giữ mã dòng, L số lần tôi luyện
        /// trúng. Một loại hiệu ứng có thể ra nhiều khóa (hộ giáp ra ngoại và nội), cùng J
        /// </summary>
        static List<Affix> Val((string K, double M, bool Pct)[] keys, double raw, string j, double l)
        {
            var r = new List<Affix>();
            foreach (var (key, m, pct) in keys)
            {
                double v = raw / RAW_DIV * m;
                r.Add(new Affix { K = key, V = pct ? Math.Round(v / 100, 4) : Js.Round(v), J = j, L = l });
            }
            return r;
        }
        /// <summary>Dòng chính của viên p (J = "m" + mã dòng)</summary>
        public static List<Affix> Main(LpPearl p)
        {
            var a = Attr(p.Main); if (a?.Vals == null || p.Lv < 1 || p.Lv > a.Vals.Length) return new List<Affix>();
            return Val(KeysOf(a), a.Vals[p.Lv - 1], "m" + a.Id, 0);
        }
        /// <summary>Dòng phụ a sau n lần tôi luyện trúng (J = "s" + mã dòng): trị khởi đầu + n × mức tăng</summary>
        public static List<Affix> Sub(LpAttr a, double n) => a == null ? new List<Affix>() : Val(KeysOf(a), a.A + n * a.B, "s" + a.Id, n);
        /// <summary>Viên có thể ra khi giám định: dòng chính có tác dụng trong game (cùng cách Kim Xà bỏ dòng chưa có)</summary>
        public static bool MainLive(LpPearl p) => p != null && Live(Attr(p.Main)) && Main(p).Count > 0;

        // ---------------- sinh, giám định ----------------
        /// <summary>
        /// Món châu p mới: dòng chính theo cấp, SUB_COUNT dòng phụ rút theo trọng số xuất hiện của nhóm (init_left_pearl: không lặp trong một
        /// viên; dòng game chưa có không rút); chưa tôi luyện (Plus 0). Viên từ loại chưa giám định có khóa thì châu cũng khóa
        /// </summary>
        public static Item Make(LpPearl p, double id, Rng rng, bool bind)
        {
            var it = new Item { Id = id, Slot = SLOT, T = Tid(p.P), Lvl = p.Lv, Q = Math.Min(4, Math.Max(0, p.Lv - 3)), Name = Title(p), Affix = new List<Affix>() };
            if (bind) it.Bind = true;
            it.Affix.AddRange(Main(p));
            var pool = new List<LpGroupLine>(); foreach (var g in Group(p.Group)) if (g.Appear > 0 && Live(Attr(g.Attr))) pool.Add(g);
            int n = p.Lv >= 1 && p.Lv <= SUB_COUNT.Length ? SUB_COUNT[p.Lv - 1] : 0;
            for (int k = 0; k < n && pool.Count > 0; k++)
            {
                double sum = 0; foreach (var g in pool) sum += g.Appear;
                double x = rng.Next() * sum; int at = pool.Count - 1;
                for (int i = 0; i < pool.Count; i++) { x -= pool[i].Appear; if (x < 0) { at = i; break; } }
                it.Affix.AddRange(Sub(Attr(pool[at].Attr), 0));
                pool.RemoveAt(at);
            }
            return it;
        }
        /// <summary>Giám định một viên cấp lv (left_pearl_identify.txt): rút viên theo trọng số, bỏ viên có dòng chính game chưa có (trọng số chia lại)</summary>
        public static LpPearl Identify(int lv, Rng rng)
        {
            double sum = 0; foreach (var x in IDENTIFY) if (x.Lv == lv && MainLive(Pearl(x.P))) sum += x.Weight;
            if (!(sum > 0)) return null;
            double r = rng.Next() * sum; LpPearl pick = null;
            foreach (var x in IDENTIFY)
            {
                if (x.Lv != lv || !MainLive(Pearl(x.P))) continue;
                pick = Pearl(x.P); r -= x.Weight; if (r < 0) break;
            }
            return pick;
        }
        /// <summary>Viên chưa giám định cấp lv (món ở Char.Mats): loại khóa và không khóa (2,102,208…214 và 219…225)</summary>
        public static string Unid(int lv, bool bind) => "thc_" + lv + (bind ? "_k" : "");
        /// <summary>Món châu xếp chồng đang có để hiện trong Hành trang: viên chưa giám định cấp 1–7 (thường rồi khóa), Bột Trân Châu</summary>
        public static List<string> BagOwned(JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            for (int lv = 1; lv <= 7; lv++) foreach (var b in new[] { false, true }) if (mats[Unid(lv, b)] >= 1) r.Add(Unid(lv, b));
            if (mats[DUST] >= 1) r.Add(DUST);
            return r;
        }
        /// <summary>Cấp viên chưa giám định theo trọng số rơi DROP_W</summary>
        public static int DropLv(Rng rng)
        {
            double sum = 0; foreach (var w in DROP_W) sum += w;
            double x = rng.Next() * sum;
            for (int i = 0; i < DROP_W.Length; i++) { x -= DROP_W[i]; if (x < 0) return i + 1; }
            return 1;
        }

        // ---------------- tôi luyện, tách ----------------
        /// <summary>Số lần tôi luyện tối đa của châu cấp lv (left_pearl_quenchmaxnum.txt)</summary>
        public static int QuenchMax(int lv) => lv >= 1 && lv <= QUENCH_MAX.Length ? QUENCH_MAX[lv - 1] : 0;
        /// <summary>
        /// Chi phí lần tôi luyện kế tiếp của món (lần thứ Plus + 1): tiền (vàng theo bảng MoneyNeed, VNG ghi "10n vàng"), Bột Trân Châu, tỉ lệ
        /// thành công (phần); false nếu châu dưới cấp QUENCH_MIN_LV hoặc đã đủ số lần
        /// </summary>
        public static bool QuenchCost(Item it, out double vang, out double dust, out double rate)
        {
            vang = dust = rate = 0; var p = Of(it); if (p == null || p.Lv < QUENCH_MIN_LV) return false;
            int n = (int)it.Plus + 1; if (n > QuenchMax(p.Lv) || n > QUENCH.GetLength(0)) return false;
            vang = QUENCH[n - 1, p.Lv - 1, 0]; dust = QUENCH[n - 1, p.Lv - 1, 1]; rate = QUENCH[n - 1, p.Lv - 1, 2] / 10000;
            return true;
        }
        /// <summary>
        /// Tôi luyện một lần (đã trừ chi phí): số lần tăng dù thành công hay thất bại; thành công thì chọn một dòng phụ đang có theo trọng số
        /// tôi luyện của nhóm ("淬炼成功 随机强化某条已有副属性") và cộng mức tăng; không thêm dòng mới. Trả true khi thành công
        /// </summary>
        public static bool Quench(Item it, Rng rng)
        {
            var p = Of(it); if (!QuenchCost(it, out _, out _, out var rate)) return false;
            it.Plus++;
            if (!(rate >= 1 || rng.Chance(rate))) return false;
            // dòng phụ đang có, mỗi mã dòng một lần (dòng hộ giáp ra hai khóa cùng mã)
            var subs = new List<string>(); var w = new List<double>(); double sum = 0;
            foreach (var f in it.Affix)
            {
                if (f.J == null || !f.J.StartsWith("s") || subs.Contains(f.J) || !int.TryParse(f.J.Substring(1), out var aid)) continue;
                double q = 1; foreach (var g in Group(p.Group)) if (g.Attr == aid) { q = g.Quench; break; }
                if (!(q > 0)) continue;
                subs.Add(f.J); w.Add(q); sum += q;
            }
            if (subs.Count == 0) return true;
            double x = rng.Next() * sum; string pick = subs[subs.Count - 1];
            for (int k = 0; k < subs.Count; k++) { x -= w[k]; if (x < 0) { pick = subs[k]; break; } }
            int at = it.Affix.FindIndex(f => f.J == pick); double n = (it.Affix[at].L ?? 0) + 1;
            int.TryParse(pick.Substring(1), out var id);
            it.Affix.RemoveAll(f => f.J == pick); it.Affix.InsertRange(Math.Min(at, it.Affix.Count), Sub(Attr(id), n));
            return true;
        }
        /// <summary>Bột Trân Châu khi tách châu cấp lv (left_pearl_disassembly.txt; số lần tôi luyện không đổi số bột)</summary>
        public static int DustOf(int lv) => lv >= 1 && lv <= DISASM.Length ? DISASM[lv - 1] : 0;
        /// <summary>Viên chưa giám định tách được: cấp 1–3 (left_pearl_disassembly_whitelist.txt: 2,102,208–210 và 219–221)</summary>
        public static bool UnidSplit(int lv) => lv >= 1 && lv <= 3;

        // ---------------- bộ ----------------
        /// <summary>
        /// Bộ đang bật của 7 ô: châu phải đúng loại và đúng thứ tự ô 1 → 7 (SuitPermutation), cấp bộ bằng cấp châu thấp nhất; null khi không
        /// bộ nào khớp. Dòng thứ 3 theo hệ phái (cấp 6–7) chưa làm
        /// </summary>
        public static LpSuit Suit(JsMap<Item> pearls)
        {
            if (pearls == null) return null;
            var cats = new int[SLOTS]; int low = 99;
            for (int i = 0; i < SLOTS; i++) { var p = Of(pearls[(i + 1).ToString()]); if (p == null) return null; cats[i] = p.Cat; low = Math.Min(low, p.Lv); }
            foreach (var s in SUITS)
            {
                if (s.Lv != low || s.Perm.Length != SLOTS) continue;
                bool ok = true; for (int i = 0; i < SLOTS && ok; i++) ok = s.Perm[i] == cats[i];
                if (ok) return s;
            }
            return null;
        }
        /// <summary>Dòng của bộ s theo khóa chỉ số game (J = "b" + mã bộ); dòng game chưa có thì bỏ</summary>
        public static List<Affix> SuitAffixes(LpSuit s, string branch = null)
        {
            var r = new List<Affix>(); if (s == null) return r;
            foreach (var l in s.Lines) if (OnRoute(l, branch)) r.AddRange(Val(KeysOf(l.Magic), l.A + (l.Lv - 1) * l.B, "b" + s.Id, l.Lv));
            return r;
        }
        /// <summary>Kiểu hỗ trợ của chiêu id theo cột Style1 của skills.txt: 8 hỗ trợ tấn công, 10 hỗ trợ phòng thủ, 0 chiêu khác</summary>
        public static int AssistOf(string id)
        {
            if (assist == null)
            {
                var m = new Dictionary<string, int>();
                foreach (var x in ASSIST_ATK) m["jx" + x] = 8;
                foreach (var x in ASSIST_DEF) m["jx" + x] = 10;
                assist = m;
            }
            return id != null && assist.TryGetValue(id, out var k) ? k : 0;
        }
        static Dictionary<string, int> assist;
        /// <summary>Chiêu id được tấn công phạm vi (cột Type 0 của skills.txt: đòn thường biến thể Thất Bảo, Thái Ất, Thông Tý, Quang Minh)</summary>
        public static bool Spatters(string id)
        {
            if (spatter == null) { var h = new HashSet<string>(); foreach (var x in SPATTER_SKILLS) h.Add("jx" + x); spatter = h; }
            return id != null && spatter.Contains(id);
        }
        static HashSet<string> spatter;
        /// <summary>Hệ số thời gian tăng sức của chiêu sd do người thi triển st tung (engine: thời gian gốc × (100 + phần kéo dài theo Style1)/100)</summary>
        public static double BuffTimeK(SkillDef sd, Stats st)
        {
            if (sd == null || st == null) return 1;
            int k = AssistOf(sd.Id);
            return k == 8 ? 1 + st.AtkBuffT : k == 10 ? 1 + st.DefBuffT : 1;
        }
        /// <summary>Hai loại dòng bộ riêng của lưu phái có cơ chế: giảm chờ một chiêu (khung, 18 khung một giây), tăng sát thương một chiêu (%)</summary>
        public const string SPEC_CD = "state_skill_cast_interval_dec_spec_6", SPEC_DMG = "state_attack_add_spec";
        /// <summary>
        /// Giải dòng chỉnh chiêu: trị bảng chia RAW_DIV ra số gói, 16 bit cao là mã chiêu JX2 (chiêu game "jx" + mã), 16 bit thấp là trị (Kim
        /// Cang Bất Hoại: 32778800 / 10 = 50 · 65536 + 1080, giảm chờ 1080 khung = 60 giây). false khi loại khác hay game không có chiêu
        /// </summary>
        public static bool SkillLine(LpSuitLine l, out string id, out double v)
        {
            id = null; v = 0;
            if (l == null || (l.Magic != SPEC_CD && l.Magic != SPEC_DMG)) return false;
            long pk = (long)Math.Round(l.A / RAW_DIV); id = "jx" + (pk >> 16); v = pk & 0xFFFF;
            return Skills.SKILL[id] != null && v > 0;
        }
        /// <summary>Dòng bộ có tác dụng với nhánh branch: dòng chung luôn có, dòng riêng chỉ khi nhánh đúng lưu phái của dòng</summary>
        public static bool OnRoute(LpSuitLine l, string branch) => l.Route == 0 || (branch != null && Jx2Books.BranchOf(l.Route) == branch);

        // ---------------- điều kiện ----------------
        /// <summary>Tính năng mở: cấp OPEN_LV hoặc đã trùng sinh (docs/thiet-ke/thuong-hai-chau.md mục 4)</summary>
        public static bool Open(Char c) => c != null && (c.Lvl >= OPEN_LV || c.Rebirth >= 1);
        /// <summary>Châu đang đeo có tác dụng: tính năng mở và đã vào hệ phái (CanEquipLeftPearl)</summary>
        public static bool Usable(Char c) => Open(c) && c.Sect != "tanthu";
        /// <summary>Lý do chưa dùng được (null là dùng được), chữ theo JX2</summary>
        public static string Why(Char c)
        {
            if (c == null) return "";
            if (c.Sect == "tanthu") return "Chưa gia nhập môn phái không thể dùng Thương Hải Châu";
            if (!Open(c)) return "Cần đạt cấp " + OPEN_LV + " hoặc đã trùng sinh mới mở được Thương Hải Châu";
            return null;
        }
        /// <summary>Hiệu ứng của 7 ô châu và bộ đang bật (Chars.CalcStats cộng như dòng đồ); châu chưa dùng được thì rỗng</summary>
        public static List<Affix> Affixes(Char c)
        {
            var r = new List<Affix>(); if (c?.Pearls == null || !Usable(c)) return r;
            foreach (var kv in c.Pearls)
            {
                if (!Is(kv.Value) || kv.Value.Affix == null) continue;
                foreach (var f in kv.Value.Affix) if (f.K == null || !f.K.StartsWith(PROC_K, StringComparison.Ordinal)) r.Add(f);
            }
            r.AddRange(SuitAffixes(Suit(c.Pearls), c.Branch));
            return r;
        }
        /// <summary>Xác suất (phần) và số giây của dòng kích hoạt a ở cấp châu lv: bảng ghi phần vạn và khung (18 khung một giây)</summary>
        public static void ProcAt(LpAttr a, int lv, out double chance, out double dur)
        {
            int i = Math.Max(0, Math.Min((a?.Prob?.Length ?? 1) - 1, lv - 1));
            chance = a?.Prob != null && a.Prob.Length > 0 ? Math.Min(1, a.Prob[i] / 10000) : 0;
            dur = a?.Time != null && a.Time.Length > 0 ? a.Time[i] / 18 : 0;
        }
        /// <summary>
        /// Kiểu giảm phòng của Game.ApplyProc (Jx2Attrs.ProcKind): dòng châu có loại hiệu ứng ra một trong các kiểu này thì kích qua ApplyProc như
        /// dòng đồ cùng magic (cùng trường Buff, cùng tên "Giảm ngoại phòng"), không dựng Buff mẫu
        /// </summary>
        static readonly HashSet<string> DEF_KINDS = new HashSet<string> { "pdefrdown", "mdefrdown", "pdefdown", "mdefdown", "pdefptdown", "mdefptdown" };
        /// <summary>
        /// Dòng kích hoạt khi đánh trúng của 7 ô châu (Game.BuildProcs gom cùng dòng đồ): các dòng cùng kiểu cộng dồn trị thành một tăng sức xấu
        /// gắn lên đối phương, xác suất và số giây lấy lớn nhất. Châu chưa dùng được thì không có. Giảm phòng lấy kiểu theo loại hiệu ứng của dòng
        /// (Jx2Attrs.ProcKind, không theo khóa lưu, nên châu lưu khóa cũ lpp_pdefR vẫn đúng) và ra ProcLine có Kind cho ApplyProc dựng Buff như
        /// dòng đồ: phần trăm phòng thủ trang bị (dòng 18, 20, 60, 61) là Buff.PdefP, MdefP, điểm phòng (17, 19) là Buff.Pdef, Mdef. Độc sát giữ
        /// Buff mẫu theo điểm mỗi giây (kiểu poison của ApplyProc tính theo phần công), xuyên hộ giáp giữ Buff mẫu (Jx2Attrs chưa có kiểu này)
        /// </summary>
        public static void Procs(Char c, List<ProcLine> list)
        {
            if (c?.Pearls == null || !Usable(c)) return;
            Dictionary<string, (double V, double P, double T)> sum = null;
            foreach (var kv in c.Pearls)
            {
                var it = kv.Value; if (!Is(it) || it.Affix == null) continue;
                foreach (var f in it.Affix)
                {
                    if (f.K == null || !f.K.StartsWith(PROC_K, StringComparison.Ordinal)) continue;
                    if (f.J == null || f.J.Length < 2 || !int.TryParse(f.J.Substring(1), out var id)) continue;
                    var a = Attr(id); ProcAt(a, (int)it.Lvl, out var pc, out var dur); if (!(pc > 0) || !(dur > 0)) continue;
                    // khóa gom: kiểu giảm phòng của ApplyProc khi loại hiệu ứng của dòng có, không thì khóa lưu (độc sát, xuyên giáp)
                    string kind = Jx2Attrs.ProcKind(a?.Magic), k = kind != null && DEF_KINDS.Contains(kind) ? kind : f.K;
                    if (sum == null) sum = new Dictionary<string, (double, double, double)>();
                    sum.TryGetValue(k, out var x);
                    sum[k] = (x.V + Math.Abs(f.V), Math.Max(x.P, pc), Math.Max(x.T, dur));
                }
            }
            if (sum == null) return;
            foreach (var kv in sum)
            {
                if (DEF_KINDS.Contains(kv.Key)) { list.Add(new ProcLine { Kind = kv.Key, Id = "lp:" + kv.Key, V = kv.Value.V, Chance = kv.Value.P, Dur = kv.Value.T }); continue; }
                var b = new Buff { Good = false };
                switch (kv.Key.Substring(PROC_K.Length))
                {
                    case "armor": b.Name = "Xuyên giáp"; b.ArmorDec = kv.Value.V; break;
                    case "poison": b.Name = "Độc sát"; b.Dps = kv.Value.V; b.Tick = 0.5; b.Color = "#7ad35a"; break;
                    default: continue;
                }
                list.Add(new ProcLine { Id = "lp:" + kv.Key, Chance = kv.Value.P, Dur = kv.Value.T, Buff = b });
            }
        }

        // ---------------- hiển thị ----------------
        /// <summary>Một dòng của món châu để hiện: chữ JX2 của dòng (/v1 là chỗ trị), trị hiện (trị bảng chia 10), dòng chính hay phụ, số lần tôi luyện trúng</summary>
        public struct LpLine { public string Desc; public double V; public bool Main; public double Hits; }
        /// <summary>Các dòng của món châu theo thứ tự trên món (dòng chính trước), mỗi mã dòng một lần dù ra nhiều khóa chỉ số</summary>
        public static List<LpLine> LinesOf(Item it)
        {
            var r = new List<LpLine>(); var p = Of(it); if (p == null || it.Affix == null) return r;
            var seen = new HashSet<string>();
            foreach (var f in it.Affix)
            {
                if (f.J == null || f.J.Length < 2 || !seen.Add(f.J) || !int.TryParse(f.J.Substring(1), out var id)) continue;
                var a = Attr(id); if (a == null) continue;
                bool main = f.J[0] == 'm'; double hits = f.L ?? 0;
                double raw = main ? (a.Vals != null && p.Lv <= a.Vals.Length ? a.Vals[p.Lv - 1] : 0) : a.A + hits * a.B;
                // dòng kích hoạt khi đánh trúng ghi thêm xác suất như dòng đồ JX2 (Jx2Attrs.RowText)
                string desc = a.Desc;
                if (a.Evt == 5) { ProcAt(a, p.Lv, out var pc, out _); if (pc > 0 && pc < 1) desc += " (xác suất " + Js.Fixed(pc * 100, 1).Replace('.', ',').Replace(",0", "") + "%)"; }
                r.Add(new LpLine { Desc = desc, V = raw / RAW_DIV, Main = main, Hits = hits });
            }
            return r;
        }
        /// <summary>Chữ đủ của một dòng: thay /v1 (bảng dòng châu; /v3 ở dòng sự kiện hạ địch) hay /1 (item_attribute) bằng trị đã định dạng; chữ không có chỗ trị thì giữ nguyên</summary>
        public static string Fill(string desc, string num) =>
            desc == null ? "" : desc.Contains("/v1") ? desc.Replace("/v1", num) : desc.Contains("/v3") ? desc.Replace("/v3", num)
            : desc.Contains("/1") ? desc.Replace("/1", num) : desc;
        /// <summary>Một dòng bộ để hiện: chữ, trị (dòng chung), có trị không, có tác dụng trong game không, dòng riêng lưu phái</summary>
        public struct LpSuitText { public string Desc; public double V; public bool HasV, Live, Route; }
        /// <summary>
        /// Các dòng của một bậc bộ để hiện với nhánh branch: dòng chung (trị ở cấp dòng), rồi dòng riêng của đúng lưu phái (một hàng
        /// item_attribute có thể ra hai loại hiệu ứng cùng chữ, gộp làm một; có tác dụng khi game giải được ít nhất một loại)
        /// </summary>
        public static List<LpSuitText> SuitTexts(LpSuit s, string branch)
        {
            var r = new List<LpSuitText>(); if (s == null) return r;
            foreach (var l in s.Lines)
            {
                if (l.Route != 0) continue;
                r.Add(new LpSuitText { Desc = l.Desc, V = (l.A + (l.Lv - 1) * l.B) / RAW_DIV, HasV = true, Live = KeysOf(l.Magic).Length > 0 });
            }
            foreach (var l in s.Lines)
            {
                if (l.Route == 0 || !OnRoute(l, branch)) continue;
                bool live = SkillLine(l, out _, out _); int at = r.FindIndex(x => x.Route && x.Desc == l.Desc);
                if (at >= 0) { var x = r[at]; x.Live |= live; r[at] = x; continue; }
                r.Add(new LpSuitText { Desc = l.Desc, Live = live, Route = true });
            }
            return r;
        }
        /// <summary>Bậc lv của bộ mã id (null nếu không có)</summary>
        public static LpSuit SuitAt(int id, int lv) { foreach (var s in SUITS) if (s.Id == id && s.Lv == lv) return s; return null; }
        /// <summary>Mã các bộ theo thứ tự bảng (25 bộ, bậc cấp 1 đại diện cho tên và thứ tự loại)</summary>
        public static List<LpSuit> SuitList() { var r = new List<LpSuit>(); foreach (var s in SUITS) if (s.Lv == 1) r.Add(s); return r; }

        /// <summary>Ô tranh trong atlas Jx2Data/pearl-icons.png (gen_left_pearl.py): châu theo (loại, cấp), viên chưa giám định, Bột Trân Châu, Tráp</summary>
        public const int ICON = 80, ICON_COLS = 8;
        public static int Cell(LpPearl p) => (p.Cat - 1) * 7 + (p.Lv - 1);
        public static int CellUnid(int lv) => 140 + (lv - 1);
        public const int CELL_DUST = 147, CELL_BOX = 148;
        /// <summary>Tên tệp atlas trong StreamingAssets (bản web) và trong Jx2Data (Editor, bản máy tính); tiền tố tranh "lp:&lt;ô&gt;"</summary>
        public const string ICONS = "jx2-pearl-icons.png", SRC_ICONS = "pearl-icons.png", ART = "lp:";
        /// <summary>Ô của tranh "lp:&lt;ô&gt;"; tranh khác trả −1</summary>
        public static int ArtCell(string art) => art != null && art.StartsWith(ART, StringComparison.Ordinal) && int.TryParse(art.Substring(ART.Length), out var i) ? i : -1;
        /// <summary>Ô tranh của món châu; món khác trả −1</summary>
        public static int CellOf(Item it) { var p = Of(it); return p == null ? -1 : Cell(p); }
        /// <summary>Thẻ món xếp chồng của Thương Hải Châu (ItemLooks.Goods hỏi tới khi id không có trong GOODS_LOOKS): tên, lời dẫn nguyên của JX2</summary>
        public static GoodsLook Look(string id)
        {
            if (id == DUST)
                return new GoodsLook { Name = "Bột Trân Châu", Kind = "Nguyên liệu", Desc = "Bột nhận được khi tách Thương Hải Châu, nguyên liệu không thể thiếu khi tôi luyện Thương Hải Châu.", Art = ART + CELL_DUST, Quality = 1 };
            if (id == null || !id.StartsWith("thc_")) return null;
            var parts = id.Substring(4).Split('_');
            if (!int.TryParse(parts[0], out var lv) || lv < 1 || lv > 7) return null;
            return new GoodsLook
            {
                Name = "Thương Hải Châu Cấp " + lv + " (Chưa giám định)", Kind = parts.Length > 1 ? "Thương Hải Châu (khóa)" : "Thương Hải Châu",
                Desc = "Thương Hải Châu chưa giám định. Vào hệ thống Thương Hải Châu giám định, nhận 1 Thương Hải Châu Cấp " + lv + " ngẫu nhiên.",
                Art = ART + CellUnid(lv), Quality = Math.Min(4, Math.Max(0, lv - 3)),
            };
        }
    }
}
