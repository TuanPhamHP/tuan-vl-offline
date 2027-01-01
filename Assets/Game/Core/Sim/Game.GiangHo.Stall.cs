// Giang hồ 100 bot, vòng 4 (docs/thiet-ke/giang-ho.md): sạp hàng. Bot máu buôn bán đi dạo thành thì có lúc ngồi bày sạp quanh điểm vào
// thành, có bảng hiệu. Hàng mỗi ngày sinh cố định theo bot và ngày (đồ JX2 hợp cấp bot, một nửa hợp giới tính và nhánh người chơi; món
// hàng; đơn thu mua), save chỉ giữ món đã bán, số đã thu (GhBot.Sold, Bought), nên nạp lại trong ngày vẫn đúng hàng. Cả giang hồ mỗi ngày
// chỉ GiangHo.RARE_PER_DAY món Cực phẩm. Mua phải đứng gần bot, bán cho đơn thu mua thì ở mọi nơi; tiền đi qua ví của bot. Mặc cả qua chat
// (bớt đi…).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Một món trên sạp: đồ (It) hoặc món hàng (Goods, mỗi lần mua một cái); N là số bày lúc đầu ngày, Left là số còn; Price là giá mỗi lần mua (đồng, chưa trừ mặc cả)</summary>
        public sealed class StallWare { public Item It; public string Goods; public double N, Left, Price; }
        /// <summary>Đơn thu mua: món hàng (Goods, "iron" là tinh thiết), giá mỗi cái (đồng), số cần lúc đầu ngày, số còn cần</summary>
        public sealed class StallOrder { public string Goods; public double Price, N, Left; }
        sealed class StallCache { public double Day; public List<StallWare> Wares; public List<StallOrder> Buys; }
        readonly Dictionary<string, StallCache> stalls = new Dictionary<string, StallCache>();
        static List<BranchDef> stallBranches;
        /// <summary>Phần trăm giảm (đặt khi mặc cả được) cho chỗ trống {n} của câu nói; âm là không đặt</summary>
        double ghN = -1;

        public GhLive GhById(string id) { if (id == null) return null; if (IsOff(id)) return OffById(id); foreach (var g in Gh) if (g.Def.Id == id) return g; return null; }

        /// <summary>Bot đang online, đang bày sạp</summary>
        public bool StallOpen(string botId) { var g = GhById(botId); return g != null && g.On && g.Stall; }
        /// <summary>Bảng hiệu sạp của bot; null nếu không bày</summary>
        public string StallSign(string botId) { var g = GhById(botId); return g != null && g.On && g.Stall ? g.Sign : null; }
        /// <summary>Bảng hiệu sạp của một bot hiện thân (Hud vẽ trên đầu); null nếu không bày</summary>
        public string PcSign(Actor a) => pcs.TryGetValue(a.Id, out var s) ? (s.G.On && s.G.Stall ? s.G.Sign : null) : OffSign(a);
        /// <summary>Id bot giang hồ của một bot hiện thân (cả chủ sạp ủy thác)</summary>
        public string PcBotId(Actor a) => pcs.TryGetValue(a.Id, out var s) ? s.G.Def.Id : OffDefOf(a)?.Id;
        /// <summary>Bot hiện thân (hay chủ sạp ủy thác) của bot có id này trên map đang đứng; null nếu không có</summary>
        public Actor StallActor(string botId)
        {
            if (IsOff(botId)) { foreach (var a in Offs) if (offOf[a.Id].Def.Id == botId) return a; return null; }
            foreach (var a in Pcs) if (pcs[a.Id].G.Def.Id == botId) return a; return null;
        }
        /// <summary>Bot đang bày sạp ở map người chơi đang đứng</summary>
        public List<GhLive> StallsHere() { var r = new List<GhLive>(); foreach (var g in Gh) if (g.On && g.Stall && g.S.Map == Map.Def.Id) r.Add(g); return r; }
        /// <summary>Sạp đang bày gần người chơi (trong STALL_R ô); null nếu không có</summary>
        public Actor StallNear()
        {
            Actor best = null; double bd = GiangHo.STALL_R;
            foreach (var a in Pcs) { if (a.Hp <= 0 || !pcs[a.Id].G.Stall) continue; double d = Dist(a.X, a.Y, Player.X, Player.Y); if (d < bd) { bd = d; best = a; } }
            foreach (var a in Offs) { double d = Dist(a.X, a.Y, Player.X, Player.Y); if (d < bd) { bd = d; best = a; } }
            return best;
        }

        /// <summary>Hàng trên sạp hôm nay; null nếu bot không có trong giang hồ</summary>
        public List<StallWare> StallWares(string botId) => StallGet(botId)?.Wares;
        /// <summary>Đơn thu mua của sạp hôm nay; null nếu bot không có trong giang hồ</summary>
        public List<StallOrder> StallBuys(string botId) => StallGet(botId)?.Buys;

        StallCache StallGet(string id)
        {
            var g = GhById(id); if (g == null) return null;
            double day = Economy.DayOf(C.Epoch); var s = g.S;
            if (s.StallDay != day) { s.StallDay = day; s.StallLvl = Math.Max(1, Math.Floor(s.Lvl)); s.Sold = new List<double>(); s.Bought = new List<double>(); }
            if (s.StallLvl <= 0) s.StallLvl = Math.Max(1, Math.Floor(s.Lvl));
            bool off = IsOff(id);
            if (!stalls.TryGetValue(id, out var sc) || sc.Day != day) { sc = off ? OffMake(g, day) : StallMake(g, day); stalls[id] = sc; }
            for (int i = 0; i < sc.Wares.Count; i++)
            {
                int n = 0; if (s.Sold != null) foreach (var k in s.Sold) if (k == i) n++;
                // Sạp ủy thác: thêm phần người khác đã mua mất tới giờ này (món đồ người chơi đã mua thì không tính lần nữa)
                double others = off ? OffSoldToOthers(id, day, i, sc.Wares[i]) : 0;
                double used = sc.Wares[i].It != null ? Math.Max(n, others) : n + others;
                sc.Wares[i].Left = Math.Max(0, sc.Wares[i].N - used);
            }
            for (int i = 0; i < sc.Buys.Count; i++) sc.Buys[i].Left = Math.Max(0, sc.Buys[i].N - (s.Bought != null && i < s.Bought.Count ? s.Bought[i] : 0));
            return sc;
        }

        /// <summary>Hôm nay bot này có được bày một món Cực phẩm không: xếp các bot buôn bán theo số cố định của ngày, RARE_PER_DAY bot đầu được</summary>
        public static bool RareToday(GhDef d, double day)
        {
            double mine = GiangHo.DayRoll(d, day, 31); int ahead = 0;
            foreach (var o in GiangHo.ALL) if (o != d && o.Trade >= GiangHo.STALL_TRADE && GiangHo.DayRoll(o, day, 31) < mine) ahead++;
            return d.Trade >= GiangHo.STALL_TRADE && ahead < GiangHo.RARE_PER_DAY;
        }

        /// <summary>Sinh hàng của sạp theo bot và ngày (cố định): đồ JX2 quanh cấp bot (nửa hợp giới tính, nhánh người chơi), món hàng, đơn thu mua</summary>
        StallCache StallMake(GhLive g, double day)
        {
            var d = g.Def; double lv = g.S.StallLvl;
            var rng = new Rng(GiangHo.Mix(GiangHo.Hash(d.Id), (uint)(long)day));
            if (stallBranches == null) { stallBranches = new List<BranchDef>(); foreach (var b in Skills.BRANCHES) if (Array.IndexOf(Skills.JOINABLE, b.Sect) >= 0) stallBranches.Add(b); }
            var mine = string.IsNullOrEmpty(C.Branch) ? null : Skills.Branch(C.Sect, C.Branch);
            int rareAt = RareToday(d, day) ? (int)(rng.Next() * GiangHo.STALL_ITEMS) : -1;
            var sc = new StallCache { Day = day, Wares = new List<StallWare>(), Buys = new List<StallOrder>() };
            for (int i = 0; i < GiangHo.STALL_ITEMS; i++)
            {
                double il = Math.Max(1, lv + Math.Floor(rng.Next() * 6) - 4), q = i == rareAt ? 3 : rng.Next() < 0.5 ? 1 : 2;
                bool fit = mine != null && rng.Next() < 0.5;
                var br = fit ? mine : stallBranches[(int)(rng.Next() * stallBranches.Count)];
                string gender = fit ? (C.Gender ?? "nam") : rng.Next() < 0.5 ? "nam" : "nu";
                var it = Items.MakeItem(rng, 7e6 + i, br.Sect, il, q);
                Items.ApplyJx2(it, gender, br.Id, true);
                it.Plus = GiaCho.RollPlus(it, rng.Next());
                sc.Wares.Add(new StallWare { It = it, N = 1, Price = StallPrice(it, d) });
            }
            int goods = (int)(rng.Next() * (GiangHo.STALL_GOODS + 1));
            for (int i = 0; i < goods; i++)
            {
                var (id, bac) = GiangHo.STALL_GOODS_LIST[(int)(rng.Next() * GiangHo.STALL_GOODS_LIST.Length)];
                if (sc.Wares.Exists(w => w.Goods == id)) continue;
                sc.Wares.Add(new StallWare { Goods = id, N = 1 + Math.Floor(rng.Next() * 4), Price = NicePrice(bac * Economy.DONG_PER_BAC * (0.85 + d.Trade * 0.3)) });
            }
            // Đơn thu mua: STALL_BUYS_K tới STALL_BUYS_K × STALL_BUYS dòng, không trùng món (trùng thì bốc lại, tối đa số món có thể thu)
            int lo = GiangHo.STALL_BUYS_K, buys = lo + (int)(rng.Next() * (lo * GiangHo.STALL_BUYS - lo + 1));
            buys = Math.Min(buys, GiangHo.STALL_GOODS_LIST.Length + 1);
            // Số lượng mỗi đơn nhân GiangHo.STALL_BUY_QTY_K (chủ dự án 01/01/2027), số lần gieo giữ nguyên
            if (rng.Next() < 0.5) sc.Buys.Add(new StallOrder { Goods = "iron", Price = GiangHo.IRON_BUY, N = GiangHo.IRON_BUY_N * GiangHo.STALL_BUY_QTY_K });
            for (int tries = 0; sc.Buys.Count < buys && tries < buys * 8; tries++)
            {
                var (id, bac) = GiangHo.STALL_GOODS_LIST[(int)(rng.Next() * GiangHo.STALL_GOODS_LIST.Length)];
                if (sc.Buys.Exists(b => b.Goods == id)) continue;
                sc.Buys.Add(new StallOrder { Goods = id, Price = NicePrice(bac * Economy.DONG_PER_BAC * GiangHo.BUY_K), N = (3 + Math.Floor(rng.Next() * 8)) * GiangHo.STALL_BUY_QTY_K });
            }
            return sc;
        }

        /// <summary>
        /// Giá đồ trên sạp: giá thị trường chưa tính cường hóa (MarketBase, bằng 1,2 phần giá bot buôn bán trung bình) theo máu buôn bán 0,8 tới
        /// 1,6 phần, nhân hệ số cường hóa GiaCho.PlusK
        /// </summary>
        static double StallPrice(Item it, GhDef d)
            => NicePrice(MarketBase(it) / 1.2 * (0.8 + d.Trade * 0.8) * GiaCho.PlusK(Items.PlusOf(it)));

        /// <summary>
        /// Làm tròn giá kiểu người bán: từ 10 vàng thì tròn vàng, từ 1 vàng tròn 100 bạc (món Ngự Các giá theo 1 linh thạch = 1 vàng), từ 100
        /// bạc tròn 10 bạc, dưới thì tròn 1 bạc (ít nhất 1 bạc)
        /// </summary>
        static double NicePrice(double dong)
        {
            double bac = dong / Economy.DONG_PER_BAC, vang = Economy.BAC_PER_VANG;
            bac = bac >= 10 * vang ? Math.Ceiling(bac / vang) * vang : bac >= vang ? Math.Ceiling(bac / 100) * 100 : bac >= 100 ? Math.Ceiling(bac / 10) * 10 : Math.Max(1, Math.Ceiling(bac));
            return bac * Economy.DONG_PER_BAC;
        }

        /// <summary>Giá bot đang lấy của người chơi cho món này (đã trừ mặc cả còn hiệu lực)</summary>
        public double StallPriceNow(string botId, StallWare w)
        {
            var g = GhById(botId); double k = g != null && g.DiscT > ghClock ? 1 - g.Disc : 1;
            return Math.Max(1, Js.Round(w.Price * k));
        }
        /// <summary>Phần mặc cả còn hiệu lực với bot này (0..1), 0 nếu không có</summary>
        public double StallDiscount(string botId) { var g = GhById(botId); return g != null && g.DiscT > ghClock ? g.Disc : 0; }

        string StallWhere(GhLive g)
        {
            if (g == null || !g.On) return "Người này đã thoát game.";
            if (!g.Stall) return "Sạp đã dọn.";
            var a = StallActor(g.Def.Id); if (a == null) return "Sạp không ở gần đây.";
            if (Dist(a.X, a.Y, Player.X, Player.Y) > GiangHo.STALL_R + 0.5) return "Lại gần sạp mới mua bán được.";
            return null;
        }

        /// <summary>Lý do không mua được món i của sạp; null là mua được</summary>
        public string StallBuyWhy(string botId, int i)
        {
            var g = GhById(botId); var why = StallWhere(g); if (why != null) return why;
            var ws = StallWares(botId); if (ws == null || i < 0 || i >= ws.Count) return "Không có món này.";
            var w = ws[i]; if (w.Left <= 0) return "Món này đã bán.";
            if (C.Money < StallPriceNow(botId, w)) return "Không đủ tiền.";
            if (w.It != null && Chars.BagFull(C)) return "Túi đồ đã đầy.";
            // Ngựa (chợ ủy thác bày hàng Ngự Các, cả mục Bách Thú): mỗi con một lần, có con chỉ một phái cưỡi được
            var md = w.Goods != null ? Mounts.Get(w.Goods) : null;
            if (md != null && HasMount(w.Goods)) return "Đã có " + md.Name + ".";
            if (md != null && md.Sect != null && md.Sect != C.Sect) return md.Name + " chỉ " + (Skills.SECTS[md.Sect]?.Name ?? md.Sect) + " cưỡi được.";
            return null;
        }

        /// <summary>Mua món i (đồ hay một cái món hàng) của sạp: trả tiền vào ví bot, món vào túi; bot cảm ơn trên kênh Lân cận</summary>
        public bool StallBuy(string botId, int i)
        {
            if (StallBuyWhy(botId, i) != null) return false;
            var g = GhById(botId); var w = StallWares(botId)[i]; double price = StallPriceNow(botId, w);
            bool off = IsOff(botId);
            C.Money -= price; g.S.Sold.Add(i); if (off) OffBought(g, i, price); else g.S.Money += price;
            string name;
            if (w.It != null) { var it = w.It; it.Id = C.NextId++; C.Bag.Add(it); name = Items.ItemName(it) + Items.PlusTag(it); w.It = null; stalls.Remove(botId); }
            else if (Mounts.Get(w.Goods) != null) { GainMount(w.Goods, false); name = "ngựa " + (ItemLooks.Goods(w.Goods)?.Name ?? w.Goods); }
            else { var key = Shops.MatKey(w.Goods, false); C.Mats[key] = C.Mats[key] + 1; name = ItemLooks.Goods(w.Goods)?.Name ?? w.Goods; }
            Log($"Đã mua {name} ở sạp {g.Def.Name}.", "good"); Rev++; NdAdd(NangDong.MUA);
            if (off) return true;
            GhFr(g, GiangHo.FR_STALL); GhMet(g, "bán cho bạn ở sạp");
            if (GhChatK > 0 && GhNext() < 0.7) GhSay(g, "ln", "cam_on_mua", 0.5, null, true);
            return true;
        }

        /// <summary>Số món hàng (hay tinh thiết) người chơi đang có, để bán cho đơn thu mua (món khóa không bán được)</summary>
        public double StallOwned(string goods) => goods == "iron" ? C.Iron : C.Mats[Shops.MatKey(goods, false)];

        /// <summary>
        /// Lý do không bán được cho đơn thu mua i; null là bán được (ít nhất một cái). Bán ở mọi nơi, chỉ cần bot còn online và còn bày sạp
        /// (chủ dự án 30/12/2026; trước phải đứng trong STALL_R ô quanh sạp)
        /// </summary>
        public string StallSellWhy(string botId, int i)
        {
            var g = GhById(botId);
            if (g == null || !g.On) return "Người này đã thoát game.";
            if (!g.Stall) return "Sạp đã dọn.";
            var bs = StallBuys(botId); if (bs == null || i < 0 || i >= bs.Count) return "Không có đơn này.";
            var b = bs[i]; if (b.Left <= 0) return "Đã thu đủ.";
            if (StallOwned(b.Goods) < 1) return "Bạn không có món này.";
            if (g.S.Money < b.Price) return g.Def.Name + " hết tiền rồi.";
            return null;
        }

        /// <summary>Bán tối đa n cái cho đơn thu mua i (bớt theo số đang có, số còn cần, tiền trong ví bot); trả số đã bán</summary>
        public double StallSell(string botId, int i, double n)
        {
            if (StallSellWhy(botId, i) != null) return 0;
            var g = GhById(botId); var b = StallBuys(botId)[i];
            n = Math.Floor(Math.Min(Math.Min(n, StallOwned(b.Goods)), Math.Min(b.Left, g.S.Money / b.Price))); if (n < 1) return 0;
            double pay = n * b.Price;
            if (b.Goods == "iron") C.Iron -= n; else { var key = Shops.MatKey(b.Goods, false); C.Mats[key] = C.Mats[key] - n; }
            C.Money += pay; g.S.Money -= pay;
            while (g.S.Bought.Count <= i) g.S.Bought.Add(0);
            g.S.Bought[i] += n;
            Log($"Đã bán {Js.Grp(n)} {(b.Goods == "iron" ? "tinh thiết" : ItemLooks.Goods(b.Goods)?.Name ?? b.Goods)} cho {g.Def.Name}.", "good"); Rev++; NdAdd(NangDong.BAN);
            GhFr(g, GiangHo.FR_STALL); GhMet(g, "thu mua của bạn");
            // Cảm ơn trên kênh Lân cận chỉ khi đứng cạnh sạp; bán từ xa thì thôi
            if (GhChatK > 0 && StallWhere(g) == null && GhNext() < 0.6) GhSay(g, "ln", "cam_on_ban", 0.5, null, true);
            return n;
        }

        /// <summary>Người chơi mặc cả (chat có "bớt", "giảm giá"…): bot đang bày sạp có lúc bớt DISC_MIN..DISC_MAX trong DISC_S giây, bot cay cú hay từ chối</summary>
        void GhBargain(GhLive g, string chan)
        {
            double wait = 1.5 + GhNext() * 3;
            if (!g.Stall) { GhSay(g, chan, chan == "mat" ? "rep_mat" : "rep", wait, null, true); return; }
            if (g.DiscT > ghClock || GhNext() >= 0.35 + (1 - g.Def.Salty) * 0.35) { GhSay(g, chan, "bot_khong", wait, null, true); return; }
            g.Disc = GiangHo.DISC_MIN + GhNext() * (GiangHo.DISC_MAX - GiangHo.DISC_MIN); g.DiscT = ghClock + GiangHo.DISC_S;
            ghN = Math.Round(g.Disc * 100); GhSay(g, chan, "bot_ok", wait, null, true); ghN = -1; Rev++;
        }
    }
}
