// Đá quý (宝石) theo server JX2 (docs/thiet-ke/da-quy.md; tra cứu ở research/da-quy của jx2-combat-formula). Chủ dự án chốt 26/12/2026: đục
// lỗ tốn đủ 4 loại đá như engine; bật tháo đá bằng Vật phẩm Xu (server đã khóa ở NPC); bật Rương May Mắn Đá Quý; nâng đồ đã khảm thì chép
// lỗ và đá sang món mới. Bảng 36 viên và mẫu có lỗ ở GemData.cs (sinh bởi Tools/Jx2Gen/gen_gem.py); luật chạy ở Sim/Game.Gem.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một viên đá: loại (1 Huyết Trích, 2 Nguyệt Bạch, 3 Hổ Phách, 4 Hắc Diệu), cấp, tên, hiệu ứng theo 4 ô, số Xu khi tháo, ô atlas</summary>
    public sealed class GemDef
    {
        public readonly int Type, Lv, Remove, Cell; public readonly string Name; public readonly string[] Magic; public readonly double[] Raw;
        /// <summary>Hiệu ứng đã quy đổi theo ô (dựng một lần, CalcStats đọc mỗi lần không cấp phát)</summary>
        internal Affix[][] Live;
        public GemDef(int type, int lv, string name, string[] magic, double[] raw, int remove, int cell)
        {
            Type = type; Lv = lv; Name = name; Magic = magic; Raw = raw; Remove = remove; Cell = cell;
        }
        /// <summary>Mã trên món: loại × 100 + cấp (Item.Gem)</summary>
        public double P => Type * 100 + Lv;
        public string Key => Gem.Key(Type, Lv);
    }

    public static partial class Gem
    {
        /// <summary>Vai NPC Hoàn Nhan Hy Y ở Tương Dương (imp_npc_gem.lua: map 350 (1381, 3017), mẫu Gem_Npc)</summary>
        public const string ROLE = "daquy";
        /// <summary>Lỗ tối đa trên một món; trị của lỗ trong Item.Gem: 0 chưa đục, 1 đã đục còn trống, loại × 100 + cấp là đá đang khảm</summary>
        public const int MAX_HOLE = 3;
        public const double HOLE_NONE = 0, HOLE_EMPTY = 1;
        /// <summary>Tên 4 ô thuộc tính (item_gem.txt): Mũ, Áo quần, Trang sức, Vũ khí</summary>
        public static readonly string[] PART_NAME = { "Mũ", "Áo quần", "Trang sức", "Vũ khí" };
        /// <summary>Ô thuộc tính của một ô trang bị (engine 0xd41d6c): mũ 0; áo, quần 1; trang sức 2; vũ khí 3; ô khác không có lỗ (−1)</summary>
        public static int PartOf(string slot) => slot == "helm" ? 0 : slot == "armor" || slot == "pants" ? 1 : slot == "ring" || slot == "pendant" ? 2 : slot == "weapon" ? 3 : -1;
        /// <summary>Cấp ghép tối đa (G_MAX_GEM_LEVEL của Cẩm Nang): 4 viên cấp n − 1 ra 1 viên cấp n</summary>
        public const int COMPOSE_MAX = 6, COMPOSE_NEED = 4;
        /// <summary>Phí ghép mỗi viên ra theo cấp ra 1..6 (g_tComposeConsume, vàng JX2)</summary>
        public static readonly double[] COMPOSE_GOLD = { 0, 0, 1, 4, 20, 100, 1000 };

        /// <summary>Khóa món hàng của viên loại t cấp lv</summary>
        public static string Key(int t, int lv) => "dq_" + t + "_" + lv;
        static Dictionary<string, GemDef> byKey; static Dictionary<double, GemDef> byP;
        public static GemDef Def(string key)
        {
            if (key == null) return null;
            if (byKey == null) { var d = new Dictionary<string, GemDef>(); foreach (var g in GEMS) d[g.Key] = g; byKey = d; }
            return byKey.TryGetValue(key, out var x) ? x : null;
        }
        public static GemDef DefP(double p)
        {
            if (byP == null) { var d = new Dictionary<double, GemDef>(); foreach (var g in GEMS) d[g.P] = g; byP = d; }
            return byP.TryGetValue(p, out var x) ? x : null;
        }

        /// <summary>Món có lỗ được không (mẫu nằm trong bảng đục lỗ)</summary>
        public static bool Holeable(Item it) => it?.T != null && HOLES.ContainsKey(it.T) && PartOf(it.Slot) >= 0;
        /// <summary>Số lỗ đã đục của món</summary>
        public static int Holes(Item it) { int n = 0; if (it?.Gem != null) foreach (var v in it.Gem) if (v >= HOLE_EMPTY) n++; return n; }
        /// <summary>Giá đục lỗ thứ k (1..3) của món: số viên mỗi loại và cấp đá; (0, 0) khi không có</summary>
        public static (double N, int Lv) HoleCost(Item it, int k)
        {
            if (it?.T == null || !HOLES.TryGetValue(it.T, out var s) || k < 1 || k > MAX_HOLE) return (0, 0);
            var p = s.Split(',')[k - 1].Split(':');
            return (double.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture), int.Parse(p[1]));
        }

        /// <summary>
        /// Hiệu ứng của viên g ở ô part theo khóa chỉ số game: cùng cách quy của châu Thương Hải (ThuongHai.KeysOf: điểm công ngoại, nội vào sát
        /// thương, điểm bạo kích, phòng bạo kích, bạo kích cộng thêm, giảm sát thương bạo kích theo engine; còn lại Jx2Attrs.MagicKey), trị thô
        /// chia 10. Độc sát của Hắc Diệu ở vũ khí là dòng kích hoạt khi đánh trúng, không cộng vào chỉ số (Procs dựng)
        /// </summary>
        public static Affix[] Live(GemDef g, int part)
        {
            if (g == null || part < 0 || part > 3) return NONE;
            if (g.Live == null) g.Live = new Affix[4][];
            if (g.Live[part] == null)
            {
                string m = g.Magic[part], j = "gem" + g.P + "_" + part;
                // Điểm công ngoại, nội tính vào Sát thương như Kim Xà (KimXa.ALIAS, chủ dự án 25/12/2026)
                g.Live[part] = m == "state_p_attack_point_add" || m == "state_m_attack_point_add"
                    ? new[] { new Affix { K = "dmg", V = Js.Round(g.Raw[part] / ThuongHai.RAW_DIV), J = j, L = 0 } }
                    : ThuongHai.GemVal(m, g.Raw[part], j).ToArray();
            }
            return g.Live[part];
        }
        static readonly Affix[] NONE = new Affix[0];
        /// <summary>Loại hiệu ứng độc sát khi đánh trúng (Hắc Diệu ở vũ khí) và thời gian hiệu quả (18 khung của item_attribute, 1 giây)</summary>
        public const string POISON = "state_poison_damage";
        public const double POISON_T = 1;
        /// <summary>
        /// Dòng kích hoạt khi đánh trúng của đá đang khảm trên món it (Game.CharProcs, mọi phe mặc đồ; vòng V4 docs/thiet-ke/co-che-lech-29-12.md):
        /// độc sát của Hắc Diệu ở vũ khí, xác suất 100%, 1 giây; điểm mỗi giây là trị bảng chia 10 như độc sát của Kim Xà, Thương Hải Châu (Buff mẫu,
        /// không qua kiểu poison theo phần công của dòng đồ). Nhiều viên trên cùng món cộng dồn thành một hiệu ứng [Đ, như châu cộng dồn các ô]
        /// </summary>
        public static void Procs(Item it, List<ProcLine> list)
        {
            if (it?.Gem == null) return; int part = PartOf(it.Slot); if (part < 0) return;
            double dps = 0;
            for (int i = 0; i < it.Gem.Count; i++)
            {
                if (!(it.Gem[i] > HOLE_EMPTY)) continue;
                var g = DefP(it.Gem[i]); if (g != null && g.Magic[part] == POISON) dps += g.Raw[part] / ThuongHai.RAW_DIV;
            }
            if (dps > 0) list.Add(new ProcLine { Id = "gem:poison", Chance = 1, Dur = POISON_T, Buff = new Buff { Name = "Độc sát", Dps = dps, Tick = 0.5, Color = "#7ad35a", Good = false } });
        }
        /// <summary>Chữ hiệu ứng của viên g ở ô part (thẻ món, thẻ đồ): tên chỉ số và trị, hay lời gốc khi game chưa có</summary>
        public static string Text(GemDef g, int part)
        {
            var l = Live(g, part);
            if (l.Length == 0) return g.Magic[part] == POISON ? $"Kèm theo độc sát: {Js.Grp(g.Raw[part] / ThuongHai.RAW_DIV)} (đánh trúng, {Js.Grp(POISON_T)} giây)" : g.Magic[part];
            var parts = new List<string>(); foreach (var a in l) parts.Add(Jx2Attrs.Text(a));
            return string.Join(", ", parts);
        }

        /* ---------- Rương May Mắn Đá Quý (vòng 2) ---------- */
        /// <summary>
        /// Rương May Mắn Đá Quý (lucky_box.txt, lb_define.lua, lb_head.lua): từ cấp LUCKY_LVL; mỗi ngày LUCKY_FREE_MAX lượt thường tốn
        /// LUCKY_FREE_COST Huân chương anh hùng, LUCKY_IB_MAX lượt loại hai tốn LUCKY_IB_COST; mỗi lượt ra một viên không khóa, cấp 4 trở lên báo
        /// toàn server. Trọng số mỗi loại theo cấp 1..6 (cấp 1 có hai ô trong bảng nên nhân đôi), 4 loại như nhau
        /// </summary>
        public const double LUCKY_LVL = 90, LUCKY_FREE_MAX = 8, LUCKY_IB_MAX = 40, LUCKY_FREE_COST = 2, LUCKY_IB_COST = 4, LUCKY_NEWS_LV = 4;
        public static readonly double[] LUCKY_FREE_W = { 0, 20000, 3750, 1000, 240, 8, 2 }, LUCKY_IB_W = { 0, 2000, 375, 100, 23, 1, 1 };
        /// <summary>Ngày (GMT+7) và số lượt thường, lượt loại hai đã quay hôm nay (c.Mats)</summary>
        public const string K_LB_DAY = "dq_lb_ngay", K_LB_FREE = "dq_lb_thuong", K_LB_IB = "dq_lb_loai2";
        /// <summary>Viên ra với số ngẫu nhiên r trong [0, 1): cấp theo trọng số, loại chia đều trong 4 loại</summary>
        public static GemDef LuckyRoll(bool ib, double r)
        {
            var w = ib ? LUCKY_IB_W : LUCKY_FREE_W; double sum = 0; for (int lv = 1; lv <= 6; lv++) sum += w[lv] * 4;
            double x = r * sum;
            for (int lv = 1; lv <= 6; lv++) for (int t = 1; t <= 4; t++) { if (x < w[lv]) return Def(Key(t, lv)); x -= w[lv]; }
            return Def(Key(4, 6));
        }

        /* ---------- Túi đá quý ---------- */
        /// <summary>
        /// Túi đá quý cấp 1..7 (other.txt 2,1,30998–31001, 31024, 31123, 31505): mở ra một viên cấp đó, loại ngẫu nhiên đều 4 loại, khóa (item_gem_pag.lua).
        /// Bảng tItem của script thiếu 31505 nên server mở túi cấp 7 bị lỗi; game theo lời dẫn "nhận được 1 Đá Quý Cấp 7 (Khóa) ngẫu nhiên" [Đ]
        /// </summary>
        public static string Pouch(int lv) => "tui_da_quy_" + lv;
        public const int POUCH_MAX = 7;
        /// <summary>Ô atlas của Túi Đá Quý Cấp 7 (gen_goods.py MC2_FIRST_CELL + 13, tranh 紫色高级包裹 của other.txt dòng 2912)</summary>
        public const int POUCH7_CELL = 578;
        public static int PouchLv(string id) { for (int k = 1; k <= POUCH_MAX; k++) if (id == Pouch(k)) return k; return 0; }

        /* ---------- Món hàng ---------- */
        static HashSet<string> all;
        public static bool IsGoods(string id) { if (id == null) return false; if (all == null) all = new HashSet<string>(LOOKS.Keys); return all.Contains(id); }
        /// <summary>Tên, lời dẫn (theo loại, GemTalk.LORE), ô atlas của 36 viên và 7 túi (dựng lười vì GEMS ở tệp sinh)</summary>
        public static Dictionary<string, GoodsLook> LOOKS => looks ??= BuildLooks();
        static Dictionary<string, GoodsLook> looks;
        static Dictionary<string, GoodsLook> BuildLooks()
        {
            var d = new Dictionary<string, GoodsLook>();
            foreach (var g in GEMS)
                d[g.Key] = new GoodsLook { Name = g.Name, Kind = "Đá quý", Desc = GemTalk.LORE[g.Type], Art = "jx2goods:" + g.Cell, Quality = g.Lv <= 2 ? 1 : g.Lv <= 4 ? 2 : g.Lv <= 6 ? 3 : 4 };
            for (int k = 1; k <= POUCH_MAX; k++)
                d[Pouch(k)] = new GoodsLook { Name = k == 6 ? "Bao Đá Quý Cấp 6" : "Túi Đá Quý Cấp " + k, Kind = "Túi", Desc = $"Túi đựng Đá Quý Cấp {k}, dùng sẽ nhận được 1 Đá Quý Cấp {k} (khóa) ngẫu nhiên.", Art = "jx2goods:" + (k == 7 ? POUCH7_CELL : GEMS.Length + 240 + k - 1), Quality = k <= 2 ? 2 : k <= 4 ? 3 : 4 };
            return d;
        }
        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải</summary>
        public static string UseLine(string id)
        {
            int pl = PouchLv(id); if (pl > 0) return $"Dùng: nhận 1 viên Đá Quý Cấp {pl} (khóa), loại ngẫu nhiên trong 4 loại.";
            var g = Def(id); if (g == null) return null;
            var parts = new List<string>(); for (int k = 0; k < 4; k++) parts.Add(PART_NAME[k] + ": " + Text(g, k));
            return "Khảm vào lỗ trang bị ở Hoàn Nhan Hy Y (Tương Dương). " + string.Join("; ", parts) + ".";
        }
    }
}
