// Giá đồ trên Chợ (sạp bot, sạp ủy thác, đấu giá, bot hỏi mua) theo giá người chơi VLTK2 VNG, và phân bố mức cường hóa của đồ bot bày
// bán (chủ dự án giao 28/12/2026, docs/thiet-ke/gia-cho-cuong-hoa.md). Chỉ có số liệu; cách tính ở Game.GiangHo.Trade.cs (MarketPrice).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class GiaCho
    {
        /// <summary>Vàng của game ra đồng</summary>
        public static double Vang(double v) => v * Economy.DONG_PER_VANG;
        /// <summary>
        /// Giá Chợ = giá VNG ÷ 10 (CHO_K), chủ dự án chốt 16:20 ngày 28/12/2026: thu nhập của game (tiền NPC, quái, nhiệm vụ theo quy đổi
        /// HanhCuoc.JX, 1 vàng JX2 bằng 100 bạc) thấp hơn VNG khoảng 10 lần. Các bảng dưới ghi giá VNG (vàng); FromVng ra đồng của game. Sức
        /// mua đấu giá của bot cũng chia CHO_K. Món Ngự Các vẫn theo 1 linh thạch = 1 vàng (GiangHo.LT_BAC, chủ dự án chốt 24/12/2026)
        /// </summary>
        public const double CHO_K = 0.1;
        public static double FromVng(double vangVng) => vangVng * CHO_K * Economy.DONG_PER_VANG;

        /// <summary>
        /// Món bộ Tàng Kiếm 5x theo lưu phái (Dương Định, bộ Dương Uy…) theo ô, tính bằng vàng VNG (trên Chợ chia CHO_K, vũ khí 500 vàng): chủ dự án nêu đồ Tàng Kiếm ở chợ VNG 3.000 tới
        /// 5.000 vàng; thứ tự đắt rẻ theo cửa hàng Tàng Kiếm 5x của VNG ngày 25/10/2021 (nón, vũ khí 5.000 vàng và 1.000 xu; quần 8.000 vàng và
        /// 1.000 xu; áo, ngọc bội 2.500 vàng và 500 xu, món khóa) [Đ: chia lại vào khoảng 3.000 tới 5.000]
        /// </summary>
        public static readonly Dictionary<string, double> TK5_VANG = new Dictionary<string, double>
        {
            ["weapon"] = 5000, ["pants"] = 4500, ["helm"] = 4000, ["armor"] = 3500, ["pendant"] = 3000, ["ring"] = 3000,
        };
        /// <summary>Ô không có trong bảng (giày, ô lạ) lấy giá này</summary>
        public const double TK5_OTHER = 3000;
        /// <summary>Bộ Tàng Kiếm 7x đắt hơn bộ 5x chừng này lần [Đ: VNG không có giá]</summary>
        public const double TK7_K = 1.5;
        /// <summary>Đồ quý của boss Tàng Kiếm (bộ tím cấp 70: Tổng Quản khố, Trang Chủ mão…) bằng chừng này phần món bộ 5x cùng ô [Đ]</summary>
        public const double GOOD_K = 0.5;
        /// <summary>
        /// Món Thần binh sinh ngẫu nhiên (phẩm 4, lô Thần binh mỗi tuần của đấu giá, thần binh rơi ở Tàng Kiếm) bằng RAND_Q4_K phần món bộ 5x
        /// cùng ô, nhân theo cấp món chia RAND_LVL (kẹp RAND_LVL_MIN..RAND_LVL_MAX) [Đ: cùng phẩm với đồ Tàng Kiếm]. Phẩm 3 trở xuống là bậc
        /// riêng của game, VNG không có, nên giữ công thức cũ theo giá thương nhân (GiangHo.PRICE_K)
        /// </summary>
        public const double RAND_Q4_K = 0.4, RAND_LVL = 50, RAND_LVL_MIN = 0.4, RAND_LVL_MAX = 2.4;

        /* ---------- Giá chủ dự án đặt ngày 28/12/2026 lúc 17:05, tính thẳng bằng vàng của game (không chia CHO_K) ---------- */
        /// <summary>
        /// Tàng Kiếm Hoàng Kim (Tàng Kiếm vàng cấp 80: Tử Kim mão, Kim Lũ Thường, Ô kim phục, Kim ấn, Kỳ Thạch, Bảo Châu; TangKiem.HK_DROP): chủ
        /// dự án đặt 2.000 tới 6.000 vàng một món, chia theo ô, vũ khí và quần ở đầu cao [Đ: số từng ô]
        /// </summary>
        public static readonly Dictionary<string, double> HK_GAME = new Dictionary<string, double>
        {
            ["weapon"] = 6000, ["pants"] = 5500, ["helm"] = 4500, ["armor"] = 4000, ["ring"] = 2500, ["pendant"] = 2500,
        };
        public const double HK_GAME_OTHER = 2500;
        /// <summary>
        /// Bộ Lương Sơn (VNG: nhận ở Vượt Ải Lương Sơn Bạc, tin 18/02/2012): Cửu Châu (mã bộ 178..197, vũ khí và hai trang sức theo lưu phái),
        /// Long Đằng Tứ Hải và Phụng Vũ Cửu Thiên (mã bộ 198, 200, nón, áo, quần). Chủ dự án đặt 2.000 tới 3.000 vàng một món, chia theo ô [Đ: số
        /// từng ô, thứ tự theo phần vàng của công thức nâng cấp Cửu Châu VNG: vũ khí, nón, áo và trang sức, quần]. Giá theo mã bộ, không theo
        /// phẩm cấp
        /// </summary>
        public const double LS_SET_MIN = 178, LS_SET_MAX = 200;
        public static readonly Dictionary<string, double> LS_GAME = new Dictionary<string, double>
        {
            ["weapon"] = 3000, ["helm"] = 2600, ["armor"] = 2300, ["ring"] = 2200, ["pendant"] = 2200, ["pants"] = 2000,
        };
        public const double LS_GAME_OTHER = 2200;
        /// <summary>
        /// Trang sức Thái Hư Huyễn màu tím (Huyễn Ngọc, Huyễn Đái, Huyễn Hoàn, Huyễn Bội, Huyễn Giới, Huyễn Đại, Huyễn Thạch; mã bộ 500107..500113;
        /// VNG đổi bằng 8 mảnh Thái Hư Bát Quái, mỗi ngày một món): chủ dự án đặt 600 vàng
        /// </summary>
        public const double THAI_HU_MIN = 500107, THAI_HU_MAX = 500113, THAI_HU_GAME = 600;
        /// <summary>Cửu Thiên Huyền (bản nâng của Thái Hư Huyễn, mã bộ 500117..500123): chủ dự án đặt 1.000 tới 1.500 vàng [Đ: 1.200]</summary>
        public const double CTH_MIN = 500117, CTH_MAX = 500123, CTH_GAME = 1200;
        /// <summary>Món thuộc bộ Lương Sơn (Cửu Châu, Long Đằng, Phụng Vũ) theo mã bộ</summary>
        public static bool IsLs(double set) => set >= LS_SET_MIN && set <= LS_SET_MAX;
        public static bool IsThaiHu(double set) => set >= THAI_HU_MIN && set <= THAI_HU_MAX;
        public static bool IsCth(double set) => set >= CTH_MIN && set <= CTH_MAX;
        static double BySlot(Dictionary<string, double> tbl, string slot, double other) => slot != null && tbl.TryGetValue(slot, out var v) ? v : other;
        /// <summary>
        /// Giá Chợ (vàng của game, chưa tính cường hóa) của món chủ dự án đặt giá thẳng: Tàng Kiếm Hoàng Kim, bộ Lương Sơn, Thái Hư Huyễn, Cửu
        /// Thiên Huyền; 0 là món khác
        /// </summary>
        public static double GameVangOf(Item it, ItemTpl t)
        {
            if (it == null || t == null) return 0;
            if (IsHk(t.Id)) return BySlot(HK_GAME, it.Slot, HK_GAME_OTHER);
            if (IsLs(t.Set)) return BySlot(LS_GAME, it.Slot, LS_GAME_OTHER);
            if (IsThaiHu(t.Set)) return THAI_HU_GAME;
            if (IsCth(t.Set)) return CTH_GAME;
            return 0;
        }

        /// <summary>Giá món bộ 5x theo ô (vàng)</summary>
        public static double Tk5(string slot) => slot != null && TK5_VANG.TryGetValue(slot, out var v) ? v : TK5_OTHER;

        /// <summary>
        /// Bậc bộ Tàng Kiếm theo lưu phái của mã bộ (TangKiem.TkSet: lưu phái × 100000 + bậc × 10000 + dáng × 100 + 1): 5, 7, hay 0 khi không
        /// phải bộ Tàng Kiếm
        /// </summary>
        public static int TkBac(double set)
        {
            if (!(set > 0) || set != Math.Floor(set)) return 0;
            long s = (long)set; if (s % 100 != 1) return 0;
            int bac = (int)(s / 10000 % 10), route = (int)(s / 100000);
            return (bac == 5 || bac == 7) && Array.IndexOf(TangKiem.TK_ROUTES, route) >= 0 ? bac : 0;
        }
        /// <summary>Mẫu là Tàng Kiếm vàng (TangKiem.HK_DROP, kể cả dáng nữ _97)</summary>
        public static bool IsHk(string tpl)
        {
            if (tpl == null) return false;
            foreach (var d in TangKiem.HK_DROP) if (d.Tpl == tpl || TangKiem.HkTpl(d.Tpl, "nu") == tpl) return true;
            return false;
        }
        /// <summary>Mẫu là đồ quý của boss Tàng Kiếm (TangKiem.BOSS_GOOD_TPL, kể cả dáng nữ _93)</summary>
        public static bool IsGood(string tpl)
        {
            if (tpl == null) return false;
            foreach (var kv in TangKiem.BOSS_GOOD_TPL) if (kv.Value == tpl || TangKiem.GoodTpl(kv.Key, "nu") == tpl) return true;
            return false;
        }

        /// <summary>
        /// Giá Chợ của món Kim Xà (vàng của game): bằng giá Túi Trang Bị Kim Xà ở Ngự Các (150 xu như VNG, tức 300 linh thạch) theo 1 linh thạch =
        /// 1 vàng, như món Ngự Các bày cùng chợ, nên không chia CHO_K (túi và món ra từ túi cùng giá) [Đ]
        /// </summary>
        public static double KxVang() => Shops.LsTOf(KimXa.BAG) * GiangHo.LT_BAC / Economy.BAC_PER_VANG;
        /// <summary>
        /// Giá VNG (vàng, chưa tính cường hóa; trên Chợ chia CHO_K) của đồ Tàng Kiếm 5x, 7x, đồ quý boss Tàng Kiếm, Thần binh ngẫu nhiên; 0 là món
        /// không có giá VNG (đồ ngẫu nhiên phẩm 3 trở xuống, Kim Xà) hay có giá chủ dự án đặt thẳng (GameVangOf, xét trước)
        /// </summary>
        public static double VangOf(Item it, ItemTpl t)
        {
            if (it == null || KimXa.Is(it)) return 0;
            if (t != null)
            {
                int bac = TkBac(t.Set); if (bac > 0) return Tk5(it.Slot) * (bac == 7 ? TK7_K : 1);
                if (IsGood(t.Id)) return Tk5(it.Slot) * GOOD_K;
            }
            if (it.Q >= 4) return Tk5(it.Slot) * RAND_Q4_K * Math.Max(RAND_LVL_MIN, Math.Min(RAND_LVL_MAX, it.Lvl / RAND_LVL));
            return 0;
        }

        /// <summary>
        /// Hệ số giá theo mức cường hóa 0..20 [Đ]: +1..+6 rẻ (lên được bằng tiền, tinh thiết); +7 bằng khoảng giá Thiên Thạch linh thạch (800
        /// xu, lên thẳng +7) trên món Tàng Kiếm 4.000 vàng nên nhân 1,4; +10 cần thêm Định Hồn và vài chục lần thử nên nhân 2,5; từ +11 mỗi
        /// cấp đắt hơn hẳn theo tỉ lệ thành công VNG (25, 20, 15, 6, 3%)
        /// </summary>
        public static readonly double[] PLUS_K = { 1, 1.02, 1.04, 1.06, 1.09, 1.12, 1.16, 1.4, 1.6, 1.85, 2.5, 3.2, 4.2, 5.5, 7.5, 10, 12, 14, 17, 20, 25 };
        public static double PlusK(double plus)
        {
            if (!(plus > 0)) return 1;
            int p = (int)Math.Min(PLUS_K.Length - 1, Math.Floor(plus));
            return PLUS_K[p];
        }

        /// <summary>
        /// Phân bố mức cường hóa của đồ bot bày bán (sạp bot, sạp ủy thác, đấu giá, món bot khoe trong chat), phần trăm theo mức 0..13 [Đ:
        /// VNG không công bố; theo luật VNG thất bại từ +1 tới +15 là về +0 nên mỗi cấp trên +6 hiếm hơn hẳn]: 70% không cường hóa, 25% ở
        /// +1..+6, +7 trở lên 5%, +10 trở lên 0,5%, cao nhất +13. Trước 28/12/2026: sạp bot 30% ở +1..+6, sạp ủy thác 40% ở +1..+8, đấu giá
        /// 50% ở +7..+10
        /// </summary>
        public static readonly double[] PLUS_P = { 70, 6, 5, 5, 4, 3, 2, 3, 1, 0.5, 0.3, 0.12, 0.06, 0.02 };
        static double[] plusCum;
        /// <summary>Mức cường hóa ứng với số ngẫu nhiên u trong [0, 1) theo PLUS_P (một lần rút)</summary>
        public static double RollPlus(double u)
        {
            if (plusCum == null)
            {
                var c = new double[PLUS_P.Length]; double sum = 0, tot = 0;
                foreach (var p in PLUS_P) tot += p;
                for (int i = 0; i < PLUS_P.Length; i++) { sum += PLUS_P[i]; c[i] = sum / tot; }
                plusCum = c;
            }
            for (int i = 0; i < plusCum.Length; i++) if (u < plusCum[i]) return i;
            return plusCum.Length - 1;
        }

        /// <summary>
        /// Sức mua của bot ở đấu giá (vàng VNG, chia CHO_K khi ra tiền game): cấp² × PURSE_K × (0,5 + máu buôn bán) [Đ: người chơi VNG cấp 80 có vài nghìn vàng, một lượt
        /// Tàng Kiếm ra 120 tới 1.000 vàng mỗi ải]. Chỉ để bot ra giá lô đồ, món Ngự Các; bot thắng lô không trừ ví (lô bot với bot là ảo), ví
        /// thật (GhBot.Money) vẫn là giới hạn khi bot mua của người chơi, nên người chơi không bán được đồ Tàng Kiếm cho bot với giá VNG
        /// </summary>
        public const double PURSE_K = 1;
        public static double Purse(double lvl, double trade) => FromVng(Math.Floor(Math.Max(1, lvl) * Math.Max(1, lvl) * PURSE_K * (0.5 + trade)));
        /// <summary>
        /// Sức mua theo giá lô (chủ dự án 28/12/2026 17:05: lô đắt cũng phải có bot trả giá): giá thị trường của lô × (PURSE_LOT_MIN + PURSE_LOT_K
        /// × máu buôn bán), tức 0,6 tới 1,4 lần [Đ]; bot máu buôn bán thấp không với tới khởi điểm (từ 0,7 lần), bot buôn bán tranh tới giá cao
        /// </summary>
        public const double PURSE_LOT_MIN = 0.6, PURSE_LOT_K = 0.8;
        public static double PurseLot(double market, double trade) => Math.Floor(Math.Max(0, market) * (PURSE_LOT_MIN + PURSE_LOT_K * trade));

        /// <summary>
        /// Thông báo hệ thống bot cường hóa (Game.GhSys): thành công ở mức 10..15 theo trọng số ENH_OK_W (engine chỉ báo toàn server từ +10;
        /// cấp cao hiếm hơn theo tỉ lệ VNG) [Đ]; thất bại thì món về +0, hay +7, +10 khi đã định hồn, theo trọng số ENH_FAIL_W
        /// </summary>
        public static readonly double[] ENH_OK_W = { 50, 25, 13, 8, 3, 1 };
        public static readonly (double To, double W)[] ENH_FAIL_W = { (0, 40), (7, 35), (10, 25) };
        /// <summary>Mức thành công của thông báo ứng với u trong [0, 1)</summary>
        public static double SysOk(double u)
        {
            double tot = 0; foreach (var w in ENH_OK_W) tot += w;
            double acc = 0; for (int i = 0; i < ENH_OK_W.Length; i++) { acc += ENH_OK_W[i] / tot; if (u < acc) return 10 + i; }
            return 10 + ENH_OK_W.Length - 1;
        }
        /// <summary>Mức món rớt về trong thông báo thất bại ứng với u trong [0, 1)</summary>
        public static double SysFail(double u)
        {
            double tot = 0; foreach (var w in ENH_FAIL_W) tot += w.W;
            double acc = 0; foreach (var w in ENH_FAIL_W) { acc += w.W / tot; if (u < acc) return w.To; }
            return ENH_FAIL_W[ENH_FAIL_W.Length - 1].To;
        }
    }
}
