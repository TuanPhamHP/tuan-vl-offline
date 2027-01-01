// Danh hiệu của nhân vật (docs/thiet-ke/giao-dien/prompt-danh-hieu.md là luật, docs/thiet-ke/giao-dien/danh-hieu.md là chữ, tranh, bảng; chủ dự án
// giao 01/01/2027). Mỗi danh hiệu hai dòng tác dụng: dòng khi đeo, dòng khi không đeo. Mỗi lúc đeo một danh hiệu; dòng khi không đeo của mọi danh
// hiệu đã có, trừ cái đang đeo, cộng dồn (Chars.CalcStats), nên có càng nhiều danh hiệu càng mạnh. Năm cấp mỗi danh hiệu, lên cấp khi đạt mốc
// (Game.DanhHieu.cs). Bốn danh hiệu tự mở theo bộ đếm, một danh hiệu nhận bằng Thẻ Tiền Đồ bán ở Ngự Các.
// Lưu ở c.Mats, không tăng SAVE_V: khóa Key của danh hiệu là cấp đã đạt (0 là chưa có), K_DEO là id danh hiệu đang đeo (0 là không đeo), K_FAIL đếm
// lần cường hóa thất bại, K_THE đếm Thẻ Tiền Đồ đã dùng, cả hai tính từ khi có tính năng. Tử trận, giờ auto, quái đã hạ đọc c.Stat nên tính từ đầu.
// Nền khung ở Resources/Ui/DanhHieu/khung_<id>.png, chỗ đặt chữ ở FRAMES.
using System;
using LacKiem.Core;
using LacKiem.Sim;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    public sealed class DhDef
    {
        public int Id;
        /// <summary>Tên, lời dẫn, câu cách kiếm, đơn vị của bộ đếm (danh-hieu.md mục 1 và 4)</summary>
        public string Name, Desc, How, Unit;
        /// <summary>Mốc của năm cấp theo đơn vị bộ đếm</summary>
        public double[] Need;
        /// <summary>Tên chỉ số của hai dòng ("Sinh lực", "Ngoại công, nội công"), trị là phần trăm hay điểm</summary>
        public string Stat;
        public bool Pct;
        /// <summary>Trị dòng khi đeo, khi không đeo theo cấp (phân số với dòng phần trăm)</summary>
        public double[] Wear, Have;
        /// <summary>Dòng dựng sẵn theo cấp cho CalcStats (một hay hai khóa cùng trị), không cấp phát lúc tính</summary>
        public Affix[][] WearLive, HaveLive;
        /// <summary>Khóa c.Mats giữ cấp đã đạt</summary>
        public string Key;
        /// <summary>Hệ số xác suất người chơi ảo có danh hiệu này (nhân BOT_P của hạng)</summary>
        public double BotK;
    }

    /// <summary>Chỗ đặt chữ trên nền khung, đo ở cỡ gấp 4 (chữ 56 px): cỡ tranh, tâm ngang của chữ, đường chân chữ (danh-hieu.md mục 2)</summary>
    public struct DhFrame { public double W, H, Cx, Chan; }

    public static class DanhHieu
    {
        public const string K_DEO = "dh_deo", K_FAIL = "dh_cuong_hoa_hong", K_THE = "dh_the";
        /// <summary>Thẻ Tiền Đồ: món Ngự Các thường, mỗi thẻ cộng 1 vào bộ đếm của Phá Gia Chi Bảo</summary>
        public const string THE = "the_tien_do";
        /// <summary>Giá Thẻ Tiền Đồ, linh thạch thường, không bán ở Ngự Các khóa (chủ dự án chốt 01/01/2027)</summary>
        public const double THE_LS = 1000;
        public const int HANH_TAU = 1, TREO_MAY = 2, THAN_KE = 3, PHA_GIA = 4, THAT_BAI = 5, MAX_LV = 5;
        /// <summary>
        /// Thẻ tên trên đầu chỉ hiện danh hiệu của người chơi và SHOW_TOP bot đầu bảng xếp hạng lực chiến (chủ dự án 01/01/2027: tối đa 11 khung
        /// cho đỡ rối mắt; tác dụng của danh hiệu vẫn có ở mọi bot); danh sách làm mới mỗi SHOW_REFRESH giây
        /// </summary>
        public const int SHOW_TOP = 10;
        public const double SHOW_REFRESH = 5;
        /// <summary>Cỡ chữ mà FRAMES đo (gấp 4 cỡ 14 trên đầu nhân vật)</summary>
        public const double FRAME_FS = 56;

        static DhDef D(int id, string name, string desc, string how, string unit, double[] need, string stat, bool pct, string[] keys, double[] wear, double[] have, double botK = 1)
        {
            var d = new DhDef { Id = id, Name = name, Desc = desc, How = how, Unit = unit, Need = need, Stat = stat, Pct = pct, Wear = wear, Have = have, Key = "dh_" + id, BotK = botK };
            d.WearLive = Live(keys, wear); d.HaveLive = Live(keys, have);
            return d;
        }
        static Affix[][] Live(string[] keys, double[] v)
        {
            var r = new Affix[v.Length][];
            for (int l = 0; l < v.Length; l++) { r[l] = new Affix[keys.Length]; for (int i = 0; i < keys.Length; i++) r[l][i] = new Affix { K = keys[i], V = v[l] }; }
            return r;
        }

        /// <summary>Mọi danh hiệu theo thứ tự id. Mốc, số tác dụng chủ dự án duyệt 01/01/2027 (prompt-danh-hieu.md); tên, lời dẫn của agent thiết kế</summary>
        public static readonly DhDef[] ALL =
        {
            D(HANH_TAU, "Hành Tẩu Giang Hồ", "Người ta hành tẩu giang hồ. Ngươi thì giang hồ cho ăn hành, tẩu không kịp.", "Tử trận đủ số lần.", "lần tử trận",
                new double[] { 100, 300, 700, 1500, 3000 }, "Sinh lực", true, new[] { "hpP" },
                new[] { 0.08, 0.10, 0.12, 0.15, 0.20 }, new[] { 0.02, 0.025, 0.03, 0.04, 0.05 }),
            D(TREO_MAY, "Thánh Treo Máy", "Đứng im bảy ngày bảy đêm, dân làng tưởng tượng thánh, kéo tới thắp nhang. Thánh ngáy một tiếng, coi như đã nhận lễ.", "Bật auto đủ số giờ.", "giờ auto",
                new double[] { 168, 300, 500, 800, 1200 }, "Hồi sinh lực mỗi 10 giây", true, new[] { "hpRegP" },
                new[] { 0.015, 0.02, 0.025, 0.03, 0.04 }, new[] { 0.005, 0.006, 0.008, 0.01, 0.012 }),
            D(THAN_KE, "Thần Kê Diệu Toán", "Bấm đốt tay là biết gà nấp bụi nào. Tính trăm con trúng cả trăm, chỉ tính sai mỗi lượng muối.", "Hạ đủ số quái.", "quái đã hạ",
                new double[] { 50000, 150000, 300000, 600000, 1000000 }, "Ngoại công, nội công", true, new[] { "patkP", "matkP" },
                new[] { 0.06, 0.07, 0.08, 0.10, 0.12 }, new[] { 0.015, 0.02, 0.025, 0.03, 0.04 }),
            // Người chơi ảo ít nạp hơn nên danh hiệu nạp hiếm hơn [Đ]
            D(PHA_GIA, "Phá Gia Chi Bảo", "Nhà người ta có truyền gia chi bảo. Nhà ngươi có ngươi.", "Dùng Thẻ Tiền Đồ, mua ở Ngự Các.", "thẻ đã dùng",
                new double[] { 1, 3, 6, 10, 15 }, "Tất cả thuộc tính", false, new[] { "allPot5" },
                new double[] { 40, 55, 70, 85, 100 }, new double[] { 10, 14, 18, 22, 25 }, 0.6),
            D(THAT_BAI, "Thất Bại Là Mẹ", "Người ta bảo thất bại là mẹ thành công. Ngươi gặp mẹ cả trăm lần rồi, mặt con thì chưa thấy.", "Cường hóa thất bại đủ số lần.", "lần thất bại",
                new double[] { 100, 300, 600, 1000, 2000 }, "Chí mạng", true, new[] { "crit" },
                new[] { 0.03, 0.035, 0.04, 0.05, 0.06 }, new[] { 0.01, 0.012, 0.015, 0.018, 0.02 }),
        };

        /// <summary>Chỗ đặt chữ trên năm nền khung theo id (Art/_Example/danh-hieu/cong-cu/khung.json)</summary>
        public static readonly DhFrame[] FRAMES =
        {
            default,
            new DhFrame { W = 667, H = 250, Cx = 336, Chan = 199 },
            new DhFrame { W = 570, H = 204, Cx = 288, Chan = 161 },
            new DhFrame { W = 668, H = 258, Cx = 335, Chan = 197 },
            new DhFrame { W = 611, H = 209, Cx = 302, Chan = 163 },
            new DhFrame { W = 497, H = 198, Cx = 243, Chan = 142.5 },
        };

        public static DhDef Of(int id) => id >= 1 && id <= ALL.Length ? ALL[id - 1] : null;
        /// <summary>Cấp đã đạt của danh hiệu, 0 là chưa có</summary>
        public static int Lv(Char c, DhDef d) => c?.Mats == null || d == null ? 0 : (int)Math.Max(0, Math.Min(MAX_LV, c.Mats[d.Key]));
        public static bool Has(Char c, DhDef d) => Lv(c, d) > 0;
        /// <summary>Danh hiệu đang đeo, null khi không đeo (id lạ hay danh hiệu chưa có cũng coi là không đeo)</summary>
        public static DhDef Worn(Char c)
        {
            if (c?.Mats == null) return null; var d = Of((int)c.Mats[K_DEO]);
            return Has(c, d) ? d : null;
        }
        /// <summary>Số danh hiệu đã có</summary>
        public static int Count(Char c) { int n = 0; foreach (var d in ALL) if (Has(c, d)) n++; return n; }

        /// <summary>Bộ đếm của danh hiệu theo đơn vị của nó: tử trận, giờ auto (làm tròn xuống), quái đã hạ, thẻ đã dùng, lần cường hóa thất bại</summary>
        public static double Progress(Char c, DhDef d)
        {
            if (c == null || d == null) return 0;
            switch (d.Id)
            {
                case HANH_TAU: return c.Stat?.Deaths ?? 0;
                case TREO_MAY: return Math.Floor((c.Stat?.BotTime ?? 0) / 3600);
                case THAN_KE: return c.Stat?.Kills ?? 0;
                case PHA_GIA: return c.Mats == null ? 0 : Math.Max(0, c.Mats[K_THE]);
                case THAT_BAI: return c.Mats == null ? 0 : Math.Max(0, c.Mats[K_FAIL]);
                default: return 0;
            }
        }
        /// <summary>Cấp ứng với bộ đếm n: số mốc đã đạt</summary>
        public static int LevelAt(DhDef d, double n) { int l = 0; while (l < d.Need.Length && n >= d.Need[l]) l++; return l; }

        /// <summary>Trị một dòng ở cấp lv (1..5) thành chữ: "+8%", "+40"</summary>
        public static string Val(DhDef d, bool wear, int lv)
        {
            double v = (wear ? d.Wear : d.Have)[Math.Max(1, Math.Min(MAX_LV, lv)) - 1];
            return d.Pct ? Js.Fixed(v * 100, 1).Replace(".0", "").Replace('.', ',') + "%" : Js.Grp(v);
        }
        /// <summary>Chữ một dòng: "Sinh lực +8%"</summary>
        public static string Line(DhDef d, bool wear, int lv) => d.Stat + " +" + Val(d, wear, lv);

        /// <summary>Tổng dòng khi không đeo đang cộng dồn của c theo từng danh hiệu (chỉ số trùng nhau thì không gộp vì mỗi danh hiệu một loại chỉ số)</summary>
        public static int HaveSum(Char c, DhDef[] outDefs, int[] outLv)
        {
            var w = Worn(c); int n = 0;
            foreach (var d in ALL) { int l = Lv(c, d); if (l <= 0 || d == w) continue; outDefs[n] = d; outLv[n] = l; n++; }
            return n;
        }

        /* ---------------- Người chơi ảo ---------------- */

        /// <summary>Xác suất có mỗi danh hiệu theo hạng đấu thủ (FighterBuild.TIERS: Luyện Tay Chân, Kỳ Phùng, Liều Mạng) [Đ]</summary>
        public static readonly double[] BOT_P = { 0.3, 0.55, 0.8 };
        /// <summary>Cấp danh hiệu thấp nhất, cao nhất theo hạng [Đ]; cấp cao nhất còn kẹp theo cấp nhân vật (BotLvCap)</summary>
        public static readonly int[] BOT_LV_MIN = { 1, 1, 2 }, BOT_LV_MAX = { 2, 3, 5 };
        /// <summary>Người chơi ảo từ cấp này mới có danh hiệu (cấp bái sư)</summary>
        public const double BOT_FROM = 10;
        /// <summary>Cấp danh hiệu cao nhất người chơi ảo cấp lvl có được: 1 dưới cấp 25, thêm 1 mỗi 25 cấp [Đ]</summary>
        public static int BotLvCap(double lvl) => (int)Math.Max(1, Math.Min(MAX_LV, 1 + Math.Floor(lvl / 25)));

        /// <summary>
        /// Danh hiệu của người chơi ảo (Chars.BuildFighter) theo hạng, gieo bằng RNG riêng từ hạt của đấu thủ nên cùng đấu thủ thì cùng danh hiệu
        /// và không lệch chuỗi ngẫu nhiên khác; đeo một cái trong số đã có. Tác dụng y hệt người chơi vì cùng cộng trong CalcStats
        /// </summary>
        public static void GiveBot(Char c, int tier, uint seed)
        {
            if (c?.Mats == null || c.Lvl < BOT_FROM) return;
            tier = Math.Max(0, Math.Min(BOT_P.Length - 1, tier));
            var rng = new Rng(seed ^ 0xd4a11e5u); int cap = Math.Min(BOT_LV_MAX[tier], BotLvCap(c.Lvl)), lo = Math.Min(BOT_LV_MIN[tier], cap), got = 0, pick = 0;
            foreach (var d in ALL)
            {
                if (rng.Next() >= BOT_P[tier] * d.BotK) continue;
                int l = lo + (int)Math.Floor(rng.Next() * (cap - lo + 1)); c.Mats[d.Key] = Math.Min(cap, l); got++;
                // Chọn đều một trong các danh hiệu đã có để đeo (reservoir)
                if (rng.Next() * got < 1) pick = d.Id;
            }
            if (pick > 0) c.Mats[K_DEO] = pick;
        }
    }
}
