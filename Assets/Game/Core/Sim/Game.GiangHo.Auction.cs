// Đấu giá giang hồ (chủ dự án duyệt 24/12/2026, docs/thiet-ke/giang-ho.md mục 11c): cả ngày, mỗi 15 phút giờ thật một phiên, mỗi phiên
// AUC_LOTS lô đấu cùng lúc và hết đúng mốc. Chỉ bot treo, người chơi mua. Lô và người để ý sinh cố định theo số phiên (không lưu); bot ra
// giá vào giờ cố định trong phiên, nên trạng thái một lô tính lại được bất cứ lúc nào từ đầu phiên, cộng các lượt trả giá của người chơi
// (lưu ở GhWorld.Auc). Trả giá thì tiền bị giữ, bị vượt thì trả lại; tắt game giữa phiên thì mở lại mới chốt, cùng kết quả.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using static LacKiem.Data.GiangHo;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Một lô của phiên: đồ (It) hoặc món Ngự Các (Goods × N); giá khởi điểm, mua đứt, giá thị trường (đồng); bot treo. Price, Lead
        /// (id bot, AUC_ME là người chơi, null là chưa ai), Bids, Closed (đã mua đứt) là trạng thái tính tới lúc hỏi
        /// </summary>
        public sealed class AucLot
        {
            public double S, N, Start, Buyout, Market, L; public int I; public Item It; public string Goods, Seller;
            public double Price; public string Lead; public int Bids; public bool Closed;
            /// <summary>Lô Cực phẩm, Thần binh tới lượt của ngày, tuần (AucRare, AucGod): bot rao trước phiên</summary>
            public bool Hot;
            internal List<AucTry> Tries;
        }
        /// <summary>Một lần bot ra giá: giây kể từ đầu phiên, giá tối đa bot chịu trả, số bước đẩy mỗi lần</summary>
        internal struct AucTry { public double T, Max, Mul; public string Bot; }
        public const string AUC_ME = "me";

        readonly Dictionary<double, AucLot[]> aucCache = new Dictionary<double, AucLot[]>();
        static List<string> aucGoods;
        static readonly Dictionary<double, int[]> aucRare = new Dictionary<double, int[]>();
        double aucT, aucSeen = -1, aucRao = -1; int aucSig;
        /// <summary>Có tin đấu giá người chơi chưa xem (bị vượt giá, phiên đã chốt); bảng Chợ mở tab Đấu giá thì xóa</summary>
        bool aucNews;
        /// <summary>Lô đã có bot nhắn Mật (mỗi lô mỗi loại câu một lần, theo "phiên:lô:loại")</summary>
        readonly HashSet<string> aucTalked = new HashSet<string>();
        /// <summary>Lô và giá đang được nói tới, để {mon}, {gia}, {gio} trong câu bot khớp với sàn; null là không nói về đấu giá</summary>
        AucLot ghLot; double ghLotPrice, ghLotAt;

        /// <summary>Đấu giá dùng được: giang hồ đang bật, không trong Thử võ công</summary>
        public bool AucOn => GhOn && Gh.Count > 0 && Testing == null && C.Gh != null;
        /// <summary>Số phiên chứa thời điểm này (ms giờ thật): phiên 0 bắt đầu lúc 0 giờ ngày 0 theo GMT+7</summary>
        public static double AucSlotOf(double ms) => Math.Floor((ms + Economy.TZ_OFFSET_H * 3600e3) / (AUC_SLOT_S * 1000));
        /// <summary>Lúc phiên s bắt đầu (ms giờ thật)</summary>
        public static double AucStartMs(double s) => s * AUC_SLOT_S * 1000 - Economy.TZ_OFFSET_H * 3600e3;
        /// <summary>Phiên đang chạy</summary>
        public double AucSlot => AucSlotOf(C.Epoch);
        /// <summary>Số giây còn lại của phiên đang chạy</summary>
        public double AucLeft => Math.Max(0, (AucStartMs(AucSlot + 1) - C.Epoch) / 1000);

        /// <summary>Chấm đỏ trên icon Chợ: có tin đấu giá chưa xem, hay hòm đấu giá còn món</summary>
        public bool AucAttention => AucOn && (aucNews || (C.Gh.AucBoxes?.Count ?? 0) > 0);
        /// <summary>Người chơi đã mở tab Đấu giá: thôi báo tin cũ</summary>
        public void AucSeen() { aucNews = false; }
        /// <summary>Giờ phút theo GMT+7 của một thời điểm (ms), như "14:45"</summary>
        public static string AucHourMin(double ms)
        {
            double m = Math.Floor((ms + Economy.TZ_OFFSET_H * 3600e3) / 60000) % 1440;
            return ((int)(m / 60)).ToString("00") + ":" + ((int)(m % 60)).ToString("00");
        }

        /// <summary>Bot nói về một lô (đặt lô, giá cho chỗ trống của câu rồi trả lại như cũ)</summary>
        void AucSay(GhLive g, string chan, string sit, AucLot lot, double price, double delay)
        {
            ghLot = lot; ghLotPrice = price; ghLotAt = AucStartMs(lot.S);
            GhSay(g, chan, sit, delay, null, chan == "mat");
            ghLot = null;
        }

        /// <summary>Món Ngự Các lên sàn được: như chợ ủy thác, bỏ ngựa</summary>
        static List<string> AucGoodsIds()
        {
            if (aucGoods != null) return aucGoods;
            aucGoods = new List<string>();
            foreach (var id in OffGoodsIds()) if (Mounts.Get(id) == null) aucGoods.Add(id);
            return aucGoods;
        }

        /// <summary>Những phiên trong ngày có một món Cực phẩm (AUC_RARE_DAY số khác nhau, cố định theo ngày)</summary>
        static int[] AucRareSlots(double day)
        {
            if (aucRare.TryGetValue(day, out var r)) return r;
            var rng = new Rng(Mix(Hash("dau_gia_cp"), (uint)(long)day)); var list = new List<int>();
            while (list.Count < AUC_RARE_DAY) { int k = (int)(rng.Next() * AUC_PER_DAY); if (!list.Contains(k)) list.Add(k); }
            if (aucRare.Count > 16) aucRare.Clear();
            return aucRare[day] = list.ToArray();
        }

        /// <summary>Phiên này có món Thần binh không: mỗi tuần (7 ngày tính từ ngày 0) AUC_GOD_WEEK phiên cố định</summary>
        public static bool AucGod(double s)
        {
            double per = AUC_PER_DAY * 7, week = Math.Floor(s / per);
            for (int k = 0; k < AUC_GOD_WEEK; k++) if (Mix(Mix(Hash("dau_gia_tb"), (uint)(long)week), (uint)k) % (uint)per == (uint)(s - week * per)) return true;
            return false;
        }

        /// <summary>Phiên này có món Cực phẩm không</summary>
        public static bool AucRare(double s)
        {
            double day = Math.Floor(s / AUC_PER_DAY); int slot = (int)(s - day * AUC_PER_DAY);
            return Array.IndexOf(AucRareSlots(day), slot) >= 0;
        }

        static List<BranchDef> StallBranches()
        {
            if (stallBranches == null) { stallBranches = new List<BranchDef>(); foreach (var b in Skills.BRANCHES) if (Array.IndexOf(Skills.OPEN, b.Sect) >= 0 && !Skills.CLOSED_BRANCHES.Contains(b.Id)) stallBranches.Add(b); }
            return stallBranches;
        }

        /// <summary>
        /// Sinh các lô của phiên s (cố định theo số phiên và cấp lvl dùng để sinh đồ). Chủ dự án 28/12/2026: AUC_LOTS lô gồm đồ quý (Thần binh,
        /// Cực phẩm nếu tới lượt, rồi món bộ Tàng Kiếm phẩm Thần binh, Tàng Kiếm vàng, Kim Xà đã mở, tổng AUC_GEAR_MIN..MAX), Túi Yếu Quyết,
        /// Mảnh Bạch Kim, còn lại món Ngự Các; khởi điểm AUC_START_MIN..MAX lần giá thị trường. Mỗi lô một bot buôn bán treo. Người để ý mỗi
        /// lô sinh bằng RNG riêng của lô, nên ví, cấp bot đổi không làm lệch hàng
        /// </summary>
        AucLot[] AucMake(double s, double lvl)
        {
            var rng = new Rng(Mix(Hash("dau_gia"), (uint)(long)s));
            var lots = new List<AucLot>();
            if (AucGod(s)) { var l = AucGear(rng, s, lots.Count, 4, lvl); l.Hot = true; lots.Add(l); }
            if (AucRare(s)) { var l = AucGear(rng, s, lots.Count, 3, lvl); l.Hot = true; lots.Add(l); }
            int gearN = AUC_GEAR_MIN + (int)(rng.Next() * (AUC_GEAR_MAX - AUC_GEAR_MIN + 1));
            while (lots.Count < gearN) lots.Add(AucSpecial(rng, s, lots.Count, lvl));
            int yqN = AUC_YQ_MIN + (int)(rng.Next() * (AUC_YQ_MAX - AUC_YQ_MIN + 1));
            for (int k = 0; k < yqN; k++) { var l = AucPouch(rng, s, lots.Count); if (l != null) lots.Add(l); }
            int bkN = AUC_BK_MIN + (int)(rng.Next() * (AUC_BK_MAX - AUC_BK_MIN + 1));
            for (int k = 0; k < bkN; k++)
            {
                double n = 1 + Math.Floor(rng.Next() * AUC_BK_N);
                lots.Add(AucGoodsLot(rng, s, lots.Count, MonThuong.MANH_BACH_KIM, n, AUC_BK_LST * n * LT_BAC * Economy.DONG_PER_BAC));
            }
            var all = AucGoodsIds(); var pool = new List<string>(all);
            while (lots.Count < AUC_LOTS && all.Count > 0)
            {
                if (pool.Count == 0) pool.AddRange(all);
                int k = (int)(rng.Next() * pool.Count); var id = pool[k]; pool.RemoveAt(k);
                double lsT = Shops.LsTOf(id), n = lsT >= OFF_PRICY ? 1 : 1 + Math.Floor(rng.Next() * AUC_GOODS_N);
                lots.Add(AucGoodsLot(rng, s, lots.Count, id, n, lsT * LT_BAC * Economy.DONG_PER_BAC * n));
            }
            var sellers = new List<GhDef>(); foreach (var d in GiangHo.ALL) if (d.Trade >= STALL_TRADE) sellers.Add(d);
            foreach (var lot in lots)
            {
                lot.L = lvl;
                lot.Seller = sellers.Count > 0 ? sellers[(int)(rng.Next() * sellers.Count)].Id : null;
                lot.Tries = AucPlan(lot);
            }
            return lots.ToArray();
        }

        /// <summary>
        /// Khởi điểm của một lô: AUC_START_MIN..AUC_START_MAX lần giá thị trường (chủ dự án 28/12/2026), làm tròn kiểu người bán rồi kẹp lại theo
        /// bạc vì NicePrice làm tròn số lớn khá thô (từng ra 136%)
        /// </summary>
        static double AucStartOf(Rng rng, double market)
        {
            double p = NicePrice(market * (AUC_START_MIN + rng.Next() * (AUC_START_MAX - AUC_START_MIN))), b = Economy.DONG_PER_BAC;
            double lo = Math.Ceiling(market * AUC_START_MIN / b) * b, hi = Math.Floor(market * AUC_START_MAX / b) * b;
            return hi >= lo ? Math.Max(lo, Math.Min(hi, p)) : p;
        }
        /// <summary>Mã đồ tạm của lô i phiên s (đổi sang C.NextId lúc chốt); dải riêng 8e6.. như trước</summary>
        static double AucItemId(double s, int i) => 8e6 + (s % 1e4) * AUC_LOTS + i;

        AucLot AucGoodsLot(Rng rng, double s, int i, string id, double n, double market)
        {
            double start = AucStartOf(rng, market);
            return new AucLot { S = s, I = i, Goods = id, N = n, Market = market, Start = start, Buyout = NicePrice(start * AUC_BUYOUT_GOODS) };
        }

        AucLot AucItemLot(Rng rng, double s, int i, Item it, double market)
        {
            double start = AucStartOf(rng, market);
            return new AucLot { S = s, I = i, It = it, N = 1, Market = market, Start = start, Buyout = NicePrice(start * AUC_BUYOUT_GEAR) };
        }

        AucLot AucGear(Rng rng, double s, int i, double q, double lvl)
        {
            var branches = StallBranches(); var mine = string.IsNullOrEmpty(C.Branch) ? null : Skills.Branch(C.Sect, C.Branch);
            double il = Math.Min(Bots.LVL_MAX, Math.Max(1, Math.Floor(lvl) + AUC_LVL_MIN + Math.Floor(rng.Next() * (AUC_LVL_MAX - AUC_LVL_MIN + 1))));
            bool fit = mine != null && rng.Next() < 0.5;
            var br = fit ? mine : branches[(int)(rng.Next() * branches.Count)];
            string gender = fit ? (C.Gender ?? "nam") : rng.Next() < 0.5 ? "nam" : "nu";
            var it = Items.MakeItem(rng, AucItemId(s, i), br.Sect, il, q);
            Items.ApplyJx2(it, gender, br.Id, true);
            it.Plus = GiaCho.RollPlus(it, rng.Next());
            return AucItemLot(rng, s, i, it, MarketPrice(it));
        }

        /// <summary>
        /// Một lô đồ quý (chủ dự án 28/12/2026): món bộ Tàng Kiếm theo lưu phái phẩm Thần binh (TangKiem.TkPieces, bộ 7x từ cấp RUONG_7X_LVL),
        /// Tàng Kiếm vàng (TangKiem.HK_DROP, phẩm HK_Q) hay món Kim Xà đã mở (KimXa.Make; giá thị trường theo giá Túi Trang Bị Kim Xà ở Ngự
        /// Các). Một nửa hợp nhánh, giới tính người chơi. Thiếu dữ liệu mẫu (bảng đồ JX2 chưa nạp, lưu phái không có bộ) thì ra món Thần binh thường
        /// </summary>
        AucLot AucSpecial(Rng rng, double s, int i, double lvl)
        {
            double r = rng.Next(), u = rng.Next(), v = rng.Next(), w = rng.Next();
            var mine = string.IsNullOrEmpty(C.Branch) ? null : Skills.Branch(C.Sect, C.Branch); var branches = StallBranches();
            bool fit = mine != null && u < 0.5;
            var br = fit ? mine : branches[(int)(v * branches.Count)];
            string gender = fit ? (C.Gender ?? "nam") : w < 0.5 ? "nam" : "nu";
            double id = AucItemId(s, i);
            if (r < AUC_W_SET)
            {
                // Chỉ món Tàng Kiếm mà server cho giao dịch (TrangBiBo.NoTrade; chủ dự án 18:05 28/12/2026)
                var tk = TangKiem.TkPieces(TangKiem.TkRoute(br.Id), lvl >= TangKiem.RUONG_7X_LVL ? 7 : 5, gender).FindAll(t => !TrangBiBo.NoTrade(t));
                if (tk.Count > 0)
                {
                    var it = Items.FromTpl(tk[(int)(rng.Next() * tk.Count)], id, br.Sect, TangKiem.TB_Q);
                    it.Plus = GiaCho.RollPlus(it, rng.Next());
                    return AucItemLot(rng, s, i, it, MarketPrice(it));
                }
            }
            else if (r < AUC_W_SET + AUC_W_HK)
            {
                var t = Jx2Items.Get(TangKiem.HkTpl(TangKiem.HkAny(rng.Next()), gender));
                if (t != null && !TrangBiBo.NoTrade(t)) { var it = Items.FromTpl(t, id, br.Sect, TangKiem.HK_Q); it.Plus = GiaCho.RollPlus(it, rng.Next()); return AucItemLot(rng, s, i, it, MarketPrice(it)); }
            }
            else if (r < AUC_W_SET + AUC_W_HK + AUC_W_BO)
            {
                // Món theo bộ giao dịch được (TrangBiBo.MarketPool): đúng màu của bộ, không khóa, giá theo GiaCho.VangOf (MarketPrice)
                var pool = TrangBiBo.MarketPool(lvl + AUC_LVL_MAX, gender == "nu" ? 2 : 1, br.Id);
                if (pool.Count > 0)
                {
                    var it = Items.FromTpl(pool[(int)(rng.Next() * pool.Count)], id, br.Sect);
                    it.Plus = GiaCho.RollPlus(it, rng.Next());
                    return AucItemLot(rng, s, i, it, MarketPrice(it));
                }
            }
            if (r >= AUC_W_SET + AUC_W_HK && KimXa.PIECES.Length > 0)
            {
                // Giá thị trường của Kim Xà theo giá Túi Trang Bị Kim Xà ở Ngự Các (GiaCho.KxVang)
                var it = KimXa.Make(KimXa.PIECES[(int)(rng.Next() * KimXa.PIECES.Length)], id, rng);
                return AucItemLot(rng, s, i, it, MarketPrice(it));
            }
            return AucGear(rng, s, i, 4, lvl);
        }

        /// <summary>Một lô Túi Yếu Quyết (túi khóa nhánh của phái bái sư được, phẩm 2..4): một nửa đúng nhánh người chơi, 1..AUC_YQ_N túi</summary>
        AucLot AucPouch(Rng rng, double s, int i)
        {
            double qr = rng.Next(), u = rng.Next(), v = rng.Next(), n = 1 + Math.Floor(rng.Next() * AUC_YQ_N);
            int q = qr < 0.5 ? 2 : qr < 0.85 ? 3 : 4;
            var branches = StallBranches(); if (branches.Count == 0) return null;
            string br = !string.IsNullOrEmpty(C.Branch) && u < 0.5 ? C.Branch : branches[(int)(v * branches.Count)].Id;
            string id = Pouches.LockedId(Pouches.YQ, br, q); if (Pouches.POUCH[id] == null) return null;
            return AucGoodsLot(rng, s, i, id, n, AUC_YQ_LST[q] * n * LT_BAC * Economy.DONG_PER_BAC);
        }

        /// <summary>Người để ý lô và giờ ra giá của họ (sắp theo giờ): giá tối đa theo máu buôn bán, cay cú, không quá sức mua đấu giá lúc sinh</summary>
        List<AucTry> AucPlan(AucLot lot)
        {
            var rng = new Rng(Mix(Mix(Hash("dau_gia_bot"), (uint)(long)lot.S), (uint)lot.I));
            bool gear = lot.It != null;
            int n = gear ? AUC_BID_GEAR_MIN + (int)(rng.Next() * (AUC_BID_GEAR_MAX - AUC_BID_GEAR_MIN + 1)) : (int)(rng.Next() * (AUC_BID_GOODS_MAX + 1));
            var tries = new List<AucTry>(); var used = new HashSet<string>(); AucTry best = default; int got = 0;
            // Mỗi vòng bốc luôn rút đủ số ngẫu nhiên trước khi lọc, để người bị loại (lệch cấp, thiếu tiền) không làm lệch giờ của người sau
            for (int k = 0; k < 40 && got < n; k++)
            {
                var d = GiangHo.ALL[(int)(rng.Next() * GiangHo.ALL.Count)];
                double u = rng.Next(), m = 1 + Math.Floor(rng.Next() * 3);
                if (d.Id == lot.Seller || !used.Add(d.Id)) continue;
                var live = GhById(d.Id); if (live == null) continue;
                if (gear && Math.Abs(live.S.Lvl - lot.It.Lvl) > AUC_LVL_GAP) continue;
                // Đồ có dòng ngẫu nhiên: bot trả theo hạng của món với nhánh mình (GhGearWant, bộ não đồ); không dùng được thì chỉ bot buôn bán trả thấp
                double gw = gear ? GhGearWant(live, lot.It) : 1; if (gw <= 0) continue;
                // Sức mua ở đấu giá theo cấp và máu buôn bán (GiaCho.Purse) hay theo giá lô (GiaCho.PurseLot), không nhỏ hơn ví thật; bot thắng lô không trừ ví
                double purse = Math.Max(live.S.Money, Math.Max(GiaCho.Purse(live.S.Lvl, d.Trade), GiaCho.PurseLot(lot.Market, d.Trade)));
                double max = Math.Min(purse, lot.Market * gw * (AUC_WANT_MIN + (AUC_WANT_MAX - AUC_WANT_MIN) * (0.5 * d.Trade + 0.5 * u) + AUC_SALTY_K * d.Salty));
                max = Math.Floor(max / Economy.DONG_PER_BAC) * Economy.DONG_PER_BAC;
                if (max < lot.Start) continue;
                got++;
                for (int j = 0; j < m; j++)
                {
                    var t = new AucTry { T = 20 + rng.Next() * (AUC_SLOT_S - 60), Max = max, Mul = 1 + Math.Floor(rng.Next() * 3), Bot = d.Id };
                    tries.Add(t); if (t.Max > best.Max) best = t;
                }
            }
            // Rình phút chót: người trả cao nhất có lúc vào lại trong AUC_SNIPE_S giây cuối
            if (tries.Count > 0 && rng.Next() < AUC_SNIPE_P) tries.Add(new AucTry { T = AUC_SLOT_S - 1 - rng.Next() * (AUC_SNIPE_S - 1), Max = best.Max, Mul = 1, Bot = best.Bot });
            tries.Sort((a, b) => a.T.CompareTo(b.T));
            return tries;
        }

        /// <summary>Bước giá kế tiếp: AUC_STEP giá đang có, làm tròn lên bạc, ít nhất 1 bạc</summary>
        public static double AucStep(double price) => Math.Max(1, Math.Ceiling(price * AUC_STEP / Economy.DONG_PER_BAC)) * Economy.DONG_PER_BAC;

        /// <summary>Cấp dùng để sinh lô của phiên s: theo lượt trả giá đã lưu nếu có (để mở lại game vẫn đúng món), không thì cấp hiện tại</summary>
        double AucLvlFor(double s)
        {
            var bids = C.Gh?.Auc; if (bids != null) foreach (var b in bids) if (b.S == s) return b.L;
            return Math.Floor(C.Lvl);
        }

        AucLot[] AucGet(double s)
        {
            if (!aucCache.TryGetValue(s, out var lots)) { lots = AucMake(s, AucLvlFor(s)); aucCache[s] = lots; }
            return lots;
        }

        /// <summary>
        /// Tính trạng thái lô từ đầu phiên tới thời điểm ms: bot ra giá theo giờ đã định, chen các lượt của người chơi theo lúc trả. Bot chỉ
        /// ra giá khi chưa dẫn và giá kế tiếp không quá giá tối đa của nó. apply thì trả lại tiền các lượt của người chơi đã bị vượt (chỉ gọi
        /// từ nhịp sim); trả về lượt của người chơi đang dẫn (null nếu không dẫn)
        /// </summary>
        AucBid AucRun(AucLot lot, double ms, bool apply, bool quiet = false)
        {
            double now = Math.Min(AUC_SLOT_S, (ms - AucStartMs(lot.S)) / 1000);
            lot.Price = lot.Start; lot.Lead = null; lot.Bids = 0; lot.Closed = false;
            var mine = new List<AucBid>();
            if (C.Gh?.Auc != null) foreach (var b in C.Gh.Auc) if (b.S == lot.S && b.I == lot.I) mine.Add(b);
            mine.Sort((a, b) => a.T.CompareTo(b.T));
            AucBid cur = null; int ti = 0, mi = 0; var tries = lot.Tries;
            while (!lot.Closed)
            {
                double tt = ti < tries.Count ? tries[ti].T : double.MaxValue, mt = mi < mine.Count ? (mine[mi].T - AucStartMs(lot.S)) / 1000 : double.MaxValue;
                if (Math.Min(tt, mt) > now) break;
                if (tt <= mt)
                {
                    var tr = tries[ti++]; if (lot.Lead == tr.Bot) continue;
                    double need = lot.Lead == null ? lot.Start : lot.Price + AucStep(lot.Price); if (need > tr.Max) continue;
                    if (cur != null) { AucOutbid(cur, tr.Bot, lot, apply, quiet); cur = null; }
                    lot.Price = lot.Lead == null ? lot.Start : Math.Min(tr.Max, lot.Price + AucStep(lot.Price) * tr.Mul);
                    lot.Lead = tr.Bot; lot.Bids++;
                }
                else
                {
                    var b = mine[mi++]; cur = b; lot.Price = b.Amt; lot.Lead = AUC_ME; lot.Bids++; if (b.Buy) lot.Closed = true;
                }
            }
            return cur;
        }

        void AucOutbid(AucBid b, string bot, AucLot lot, bool apply, bool quiet)
        {
            if (!apply || b.Back) return;
            b.Back = true; C.Money += b.Amt; Rev++;
            if (b.Done || quiet) return;
            aucNews = true;
            var by = GhById(bot);
            Log($"{by?.Def.Name ?? "Có người"} vừa trả giá cao hơn bạn ở món {AucName(lot)}, trả lại {Economy.Money(b.Amt)}.", "bad");
            // Bot vượt giá có lúc nhắn Mật cà khịa (bot cay cú hay nói hơn), mỗi lô một lần
            if (by != null && GhChatK > 0 && aucTalked.Add(lot.S + ":" + lot.I + ":vuot") && GhNext() < AUC_TAUNT_P + AUC_TAUNT_SALTY * by.Def.Salty)
            {
                AucSay(by, "mat", "dg_vuot", lot, lot.Price, 3 + GhNext() * 5); GhMet(by, "tranh đấu giá với bạn");
            }
        }

        /// <summary>Tên lô như hiện trong bảng: tên món (kèm cường hóa) hay tên món hàng × số cái</summary>
        public static string AucName(AucLot lot)
        {
            if (lot.It != null) return Items.ItemName(lot.It) + Items.PlusTag(lot.It);
            string n = ItemLooks.Goods(lot.Goods)?.Name ?? lot.Goods; return lot.N > 1 ? n + " × " + Js.Num(lot.N) : n;
        }

        /* ---------------- Lệnh công khai ---------------- */

        /// <summary>Các lô của phiên đang chạy, trạng thái tính tới giờ này; rỗng khi đấu giá chưa mở</summary>
        public AucLot[] AucLots()
        {
            if (!AucOn) return new AucLot[0];
            var lots = AucGet(AucSlot); foreach (var l in lots) AucRun(l, C.Epoch, false);
            return lots;
        }

        /// <summary>Giá thấp nhất người chơi trả được cho lô i lúc này</summary>
        public double AucMin(int i)
        {
            var lots = AucLots(); if (i < 0 || i >= lots.Length) return 0;
            var l = lots[i]; return l.Lead == null ? l.Start : l.Price + AucStep(l.Price);
        }

        /// <summary>Lý do không trả được giá amt (đồng) cho lô i; null là trả được</summary>
        public string AucBidWhy(int i, double amt)
        {
            if (!AucOn) return "Đấu giá chưa mở.";
            var lots = AucLots(); if (i < 0 || i >= lots.Length) return "Không có món này.";
            var l = lots[i];
            if (l.Closed) return "Món này đã được mua đứt.";
            if (l.Lead == AUC_ME) return "Bạn đang dẫn giá.";
            if (AucLeft <= 0) return "Phiên đã hết giờ.";
            if (amt < AucMin(i)) return "Phải trả ít nhất " + Economy.Money(AucMin(i)) + ".";
            if (C.Money < amt) return "Không đủ tiền.";
            return null;
        }

        /// <summary>Trả giá amt (đồng) cho lô i: tiền bị giữ tới khi phiên chốt hay có người trả cao hơn</summary>
        public bool AucBid(int i, double amt)
        {
            if (AucBidWhy(i, amt) != null) return false;
            var l = AucLots()[i]; var was = l.Lead != null && l.Lead != AUC_ME ? GhById(l.Lead) : null;
            C.Money -= amt;
            (C.Gh.Auc ??= new List<AucBid>()).Add(new AucBid { S = l.S, I = l.I, Amt = amt, T = C.Epoch, L = l.L });
            // Bot vừa bị người chơi vượt giá: bot cay cú có lúc nhắn Mật, mỗi lô một lần
            if (was != null && GhChatK > 0 && aucTalked.Add(l.S + ":" + l.I + ":cay") && GhNext() < AUC_CAY_SALTY * was.Def.Salty)
            {
                AucSay(was, "mat", "dg_cay", l, amt, 2 + GhNext() * 4); GhMet(was, "tranh đấu giá với bạn");
            }
            Log($"Đã trả {Economy.Money(amt)} cho {AucName(l)}, tiền được giữ tới khi phiên chốt.", "info"); Rev++;
            return true;
        }

        /// <summary>Lý do không mua đứt được lô i; null là mua được</summary>
        public string AucBuyWhy(int i)
        {
            if (!AucOn) return "Đấu giá chưa mở.";
            var lots = AucLots(); if (i < 0 || i >= lots.Length) return "Không có món này.";
            var l = lots[i];
            if (l.Closed) return "Món này đã được mua đứt.";
            if (AucLeft <= 0) return "Phiên đã hết giờ.";
            if (l.Price >= l.Buyout * AUC_BUY_LOCK) return "Giá đã sát giá mua đứt, chỉ còn đấu tiếp.";
            double held = l.Lead == AUC_ME ? AucRun(l, C.Epoch, false)?.Amt ?? 0 : 0;
            if (C.Money + held < l.Buyout) return "Không đủ tiền.";
            return null;
        }

        /// <summary>Mua đứt lô i: trả lại phần đang giữ (nếu đang dẫn), trả giá mua đứt, nhận món ngay</summary>
        public bool AucBuy(int i)
        {
            if (AucBuyWhy(i) != null) return false;
            var l = AucLots()[i];
            var cur = l.Lead == AUC_ME ? AucRun(l, C.Epoch, false) : null;
            if (cur != null && !cur.Back) { cur.Back = true; C.Money += cur.Amt; }
            C.Money -= l.Buyout;
            (C.Gh.Auc ??= new List<AucBid>()).Add(new AucBid { S = l.S, I = l.I, Amt = l.Buyout, T = C.Epoch, L = l.L, Buy = true });
            AucSettle(l.S, l.I); Rev++;
            return true;
        }

        /// <summary>Lượt trả giá của người chơi, mới trước (để xem ở mục Tôi trả giá)</summary>
        public List<AucBid> AucMine()
        {
            var r = new List<AucBid>(); if (C.Gh?.Auc != null) r.AddRange(C.Gh.Auc);
            r.Sort((a, b) => b.T.CompareTo(a.T)); return r;
        }

        /// <summary>Lô của một lượt trả giá (sinh lại theo phiên và cấp đã lưu), trạng thái tính tới giờ này; null nếu không còn</summary>
        public AucLot AucLotOf(AucBid b)
        {
            if (!AucOn) return null;
            var lots = AucGet(b.S); if (b.I < 0 || b.I >= lots.Length) return null;
            var l = lots[(int)b.I]; AucRun(l, C.Epoch, false); return l;
        }

        /// <summary>Hòm đấu giá (món đã thắng mà túi đầy)</summary>
        public List<AucBox> AucBoxList => C.Gh?.AucBoxes ?? new List<AucBox>();

        public string AucTakeWhy(int k)
        {
            var box = C.Gh?.AucBoxes; if (box == null || k < 0 || k >= box.Count) return "Không có món này.";
            if (box[k].It != null && Chars.BagFull(C)) return "Túi đồ đã đầy.";
            return null;
        }

        /// <summary>Lấy món k trong hòm vào túi</summary>
        public bool AucTake(int k)
        {
            if (AucTakeWhy(k) != null) return false;
            var e = C.Gh.AucBoxes[k]; C.Gh.AucBoxes.RemoveAt(k);
            if (e.It != null) C.Bag.Add(e.It); else { var key = Shops.MatKey(e.Goods, false); C.Mats[key] = C.Mats[key] + e.N; }
            Rev++; return true;
        }

        /* ---------------- Nhịp sim ---------------- */

        /// <summary>
        /// Mỗi giây (gọi từ GhTick): chốt lô của các phiên đã qua có lượt của người chơi, trả lại tiền lượt bị vượt ở phiên đang chạy, tăng
        /// g.Rev khi giá trên sàn đổi hay sang phiên mới; bỏ lượt đã xong quá AUC_KEEP phiên
        /// </summary>
        void AucTick(double dt)
        {
            aucT += dt; if (aucT < 1) return; aucT = 0;
            if (!AucOn) return;
            double s = AucSlot;
            if (s != aucSeen)
            {
                aucSeen = s; Rev++;
                var old = new List<double>(); foreach (var k in aucCache.Keys) if (k < s - 1) old.Add(k);
                foreach (var k in old) aucCache.Remove(k);
                if (aucTalked.Count > 200) aucTalked.Clear();
            }
            // Phiên sau có món quý: AUC_RAO_S giây trước khi mở, bot treo (hay một bot buôn bán đang online) rao trên kênh Rao bán
            if (aucRao != s && AucLeft <= AUC_RAO_S && (AucRare(s + 1) || AucGod(s + 1)))
            {
                aucRao = s;
                if (GhChatK > 0)
                    foreach (var l in AucGet(s + 1))
                    {
                        if (l.It == null || !l.Hot) continue;
                        var by = GhById(l.Seller); if (by == null || !by.On) by = GhPick(b => b.Def.Trade >= STALL_TRADE ? 1 : 0);
                        if (by != null) AucSay(by, "rb", "dg_rao", l, l.Start, GhNext() * 20);
                    }
            }
            var bids = C.Gh.Auc;
            if (bids != null)
            {
                for (int i = 0; i < bids.Count; i++) { var b = bids[i]; if (!b.Done && b.S < s) AucSettle(b.S, (int)b.I); }
                bids.RemoveAll(b => b.Done && b.S < s - AUC_KEEP);
            }
            int sig = 0; foreach (var l in AucGet(s)) { AucRun(l, C.Epoch, true); sig = sig * 31 + l.Bids; }
            if (sig != aucSig) { aucSig = sig; Rev++; }
        }

        /// <summary>
        /// Chốt lô i của phiên s: tính tới cuối phiên (trả lại tiền các lượt bị vượt); người chơi dẫn thì nhận món (túi, túi đầy thì hòm),
        /// tiền đã giữ trả cho bot treo sau khi trừ phí, thuế vào quỹ giang hồ
        /// </summary>
        void AucSettle(double s, int i)
        {
            var lots = AucGet(s); if (i < 0 || i >= lots.Length) return;
            var l = lots[i]; var cur = AucRun(l, AucStartMs(s + 1), true, true);
            bool done = true; if (C.Gh.Auc != null) foreach (var b in C.Gh.Auc) if (b.S == s && b.I == i && !b.Done) done = false;
            if (done) return;
            aucNews = true;
            if (cur != null)
            {
                double fee = NicePrice(l.Start * AUC_FEE), tax = Math.Floor(cur.Amt * AUC_TAX);
                C.Gh.Fund += fee + tax;
                var seller = GhById(l.Seller); if (seller != null) seller.S.Money += Math.Max(0, cur.Amt - fee - tax);
                string name = AucName(l); bool boxed = false;
                if (l.It != null)
                {
                    var it = l.It; it.Id = C.NextId++; l.It = null; aucCache.Remove(s);
                    if (Chars.BagFull(C)) { (C.Gh.AucBoxes ??= new List<AucBox>()).Add(new AucBox { It = it }); boxed = true; } else C.Bag.Add(it);
                }
                else { var key = Shops.MatKey(l.Goods, false); C.Mats[key] = C.Mats[key] + l.N; }
                Log($"Đấu giá: bạn đã có {name} với giá {Economy.Money(cur.Amt)}" + (boxed ? ", túi đầy nên món nằm trong hòm đấu giá." : "."), "good");
            }
            else Log($"Đấu giá: phiên đã chốt, {AucName(l)} về tay {GhById(l.Lead ?? "")?.Def.Name ?? "người khác"}.", "info");
            if (C.Gh.Auc != null) foreach (var b in C.Gh.Auc) if (b.S == s && b.I == i) b.Done = true;
            Rev++;
        }
    }
}
