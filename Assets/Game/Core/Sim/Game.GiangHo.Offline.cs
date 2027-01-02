// Sạp ủy thác offline (chủ dự án 24/12/2026, docs/thiet-ke/giang-ho.md mục 12): mỗi thành trong GiangHo.OFF_TOWNS có 30 tới 50 chủ sạp
// không bao giờ online, chỉ ngồi bày bán thành hàng lối quanh quảng trường giữa thành, chừa lối đủ hai người đi qua. Hồ sơ, chỗ ngồi và hàng
// mỗi ngày đều cố định theo thành, số thứ tự và ngày (không lưu), save chỉ giữ món người chơi đã mua (GhWorld.Off). Hàng hầu hết là đồ cấp
// cao bậc Hiếm trở lên và món mua bằng linh thạch ở Ngự Các; có món bị người khác mua mất trong ngày. Tiền bán được vào quỹ giang hồ
// (GhWorld.Fund), sang ngày thì quỹ nâng cường hóa, phẩm chất đồ cho các bot chăm cày, hiếu chiến (GhBot.Plus, Gear; PcChar đọc). Chủ sạp
// dùng chung bảng Sạp hàng với bot online (id "uy_<thành>_<số>"), không mặc cả, không thu mua, bị nhắn Mật thì tự trả lời.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using static LacKiem.Data.GiangHo;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Chủ sạp ủy thác ở thành đang đứng (đứng yên, Kind "off"); rỗng ở map khác hay khi giang hồ chưa bật</summary>
        public List<Actor> Offs = new List<Actor>();
        /// <summary>Trần số chủ sạp ủy thác dựng model cùng lúc (Runtime đặt theo mức đồ họa); người xa hơn trong khung nhìn không vẽ</summary>
        public int OffViewCap = 36;
        readonly Dictionary<double, GhLive> offOf = new Dictionary<double, GhLive>();
        readonly Dictionary<double, Char> offChar = new Dictionary<double, Char>();
        readonly Dictionary<string, GhLive> offById = new Dictionary<string, GhLive>();
        string offMap;
        static readonly Dictionary<string, List<Pt>> offSpots = new Dictionary<string, List<Pt>>();
        static readonly Dictionary<string, GhDef> offDefs = new Dictionary<string, GhDef>();

        /// <summary>Id là chủ sạp ủy thác (không phải bot online)</summary>
        public static bool IsOff(string id) => id != null && id.StartsWith("uy_");
        static string OffId(string map, int i) => "uy_" + map + "_" + i;

        /// <summary>Số sạp ủy thác của thành (cố định theo thành); 0 nếu thành không có chợ ủy thác</summary>
        public static int OffCount(string map) => Array.IndexOf(OFF_TOWNS, map) < 0 ? 0 : OFF_MIN + (int)(Mix(Hash(map), 77) % (uint)(OFF_MAX - OFF_MIN + 1));

        /// <summary>Hồ sơ chủ sạp i của thành (cố định): tên không trùng trong thành, phái, nhánh, giới tính</summary>
        public static GhDef OffDef(string map, int i)
        {
            var id = OffId(map, i); if (offDefs.TryGetValue(id, out var d)) return d;
            var used = new HashSet<string>(); for (int k = 0; k < i; k++) used.Add(OffDef(map, k).Name);
            uint h = Hash(id); double R(int salt) => (Mix(h, (uint)salt) & 0xffffff) / (double)0x1000000;
            string name = null;
            for (int t = 0; name == null || used.Contains(name); t++)
            {
                bool gamer = R(1 + t * 10) < 0.35;
                name = gamer ? GiangHoTalk.OFF_GAMER[(int)(R(2 + t * 10) * GiangHoTalk.OFF_GAMER.Length)] + (t > 0 ? (t + 1).ToString() : "")
                    : GiangHoTalk.OFF_TITLE[(int)(R(3 + t * 10) * GiangHoTalk.OFF_TITLE.Length)] + " " + GiangHoTalk.OFF_NICK[(int)(R(4 + t * 10) * GiangHoTalk.OFF_NICK.Length)];
            }
            var brs = new List<BranchDef>(); foreach (var b in Skills.BRANCHES) if (Array.IndexOf(Skills.OPEN, b.Sect) >= 0 && !Skills.CLOSED_BRANCHES.Contains(b.Id)) brs.Add(b);
            var br = brs[(int)(R(5) * brs.Count)];
            d = new GhDef { Id = id, Name = name, Sect = br.Sect, Branch = br.Id, Female = R(6) < 0.5, Trade = 0.5, Kind = 3 };
            offDefs[id] = d; return d;
        }

        /// <summary>
        /// Chỗ ngồi các sạp ủy thác của thành (tính một lần mỗi thành): quảng trường là điểm thoáng nhất trong OFF_SEEK ô quanh giữa đám NPC,
        /// các sạp xếp lưới cách nhau OFF_STEP ô quanh đó, gần quảng trường trước; ô sạp và tám ô quanh phải trống, tránh NPC, điểm vào thành
        /// </summary>
        static List<Pt> OffSpots(MapRt m)
        {
            string id = m.Def.Id; if (offSpots.TryGetValue(id, out var r)) return r;
            r = new List<Pt>(); offSpots[id] = r; int need = OffCount(id); if (need == 0) return r;
            bool Clear(double x, double y) { for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (PathFind.Blocked(m, x + dx, y + dy)) return false; return true; }
            var npcs = World.NpcsOf(id);
            double cx = m.Entry.X, cy = m.Entry.Y;
            if (npcs.Count > 0) { cx = 0; cy = 0; foreach (var n in npcs) { cx += n.X; cy += n.Y; } cx /= npcs.Count; cy /= npcs.Count; }
            int Dens(double px, double py) { int n = 0; for (int j = -15; j <= 15; j += 3) for (int i = -15; i <= 15; i += 3) if (i * i + j * j <= 225 && Clear(px + i, py + j)) n++; return n; }
            double bx = Math.Floor(cx) + 0.5, by = Math.Floor(cy) + 0.5; int best = -1;
            for (int j = -(int)OFF_SEEK; j <= OFF_SEEK; j += 2) for (int i = -(int)OFF_SEEK; i <= OFF_SEEK; i += 2)
            {
                double x = Math.Floor(cx) + i + 0.5, y = Math.Floor(cy) + j + 0.5; if (!Clear(x, y)) continue;
                int d = Dens(x, y); if (d > best) { best = d; bx = x; by = y; }
            }
            var cand = new List<(Pt p, double d)>();
            for (double rad = OFF_R; cand.Count < need && rad <= OFF_R * 4; rad += OFF_STEP * 2)
            {
                cand.Clear(); int k = (int)Math.Ceiling(rad / OFF_STEP);
                for (int j = -k; j <= k; j++) for (int i = -k; i <= k; i++)
                {
                    double x = bx + i * OFF_STEP, y = by + j * OFF_STEP, dd = JsMath.Hypot(x - bx, y - by);
                    if (dd > rad || !Clear(x, y) || JsMath.Hypot(x - m.Entry.X, y - m.Entry.Y) < OFF_ENTRY_GAP) continue;
                    bool near = false; foreach (var n in npcs) if (JsMath.Hypot(n.X - x, n.Y - y) < OFF_NPC_GAP) { near = true; break; }
                    if (m.Portals != null) foreach (var pt in m.Portals) if (JsMath.Hypot(pt.X - x, pt.Y - y) < OFF_NPC_GAP + 1) { near = true; break; }
                    if (!near) cand.Add((new Pt(x, y), dd));
                }
            }
            cand.Sort((a, b) => a.d != b.d ? a.d.CompareTo(b.d) : a.p.Y != b.p.Y ? a.p.Y.CompareTo(b.p.Y) : a.p.X.CompareTo(b.p.X));
            for (int i = 0; i < cand.Count && r.Count < need; i++) r.Add(cand[i].p);
            return r;
        }

        /// <summary>Vào map (hay bật giang hồ): dựng các chủ sạp ủy thác của thành này, bỏ của thành cũ</summary>
        void OffSync()
        {
            string here = Map?.Def?.Id;
            bool want = Gh.Count > 0 && Duel == null && Dungeon == null && Testing == null && !InArena && OffCount(here) > 0;
            if (!want) { if (Offs.Count > 0) OffClear(); offMap = null; return; }
            if (offMap == here && Offs.Count > 0) return;
            OffClear(); offMap = here;
            var spots = OffSpots(Map);
            for (int i = 0; i < spots.Count; i++)
            {
                var d = OffDef(here, i); var at = spots[i];
                double lv = 50 + Math.Floor(((Mix(Hash(d.Id), 9) & 0xffff) / 65536.0) * 60);
                var g = new GhLive { Def = d, S = OffBot(d.Id), On = true, Stall = true, Act = "uy_thac" }; g.S.Lvl = lv;
                var signs = OffShop(d.Id) ? GiangHoTalk.OFF_SIGN_SHOP : GiangHoTalk.OFF_SIGN;
                g.Sign = signs[(int)(Mix(Hash(d.Id), 13) % (uint)signs.Length)];
                var a = new Actor
                {
                    Id = nid++, Kind = "off", Name = d.Name, Lvl = lv, X = at.X, Y = at.Y, Px = at.X, Py = at.Y, Dir = 0.78, R = 0.3, Hp = 1,
                    St = new Stats { HpMax = 1 }, Buffs = new List<Buff>(), State = "idle", Path = new List<Pt>(),
                };
                Offs.Add(a); offOf[a.Id] = g; offById[d.Id] = g;
            }
        }

        void OffClear() { Offs.Clear(); offOf.Clear(); offChar.Clear(); offById.Clear(); }

        /// <summary>Bản ghi món đã mua ở sạp ủy thác này (tạo mới khi chưa có; chỉ lưu khi có món đã mua)</summary>
        GhBot OffBot(string id)
        {
            var w = C.Gh; w.Off ??= new List<GhBot>();
            foreach (var b in w.Off) if (b != null && b.Id == id) return b;
            return new GhBot { Id = id, Map = "", Sold = new List<double>(), Bought = new List<double>() };
        }

        /// <summary>Chủ sạp ủy thác có id này ở thành đang đứng; null nếu không có</summary>
        GhLive OffById(string id) => id != null && offById.TryGetValue(id, out var g) ? g : null;
        /// <summary>Chủ sạp ủy thác của một actor (Kind "off"); null nếu không phải</summary>
        public GhDef OffDefOf(Actor a) => a != null && offOf.TryGetValue(a.Id, out var g) ? g.Def : null;
        /// <summary>Bảng hiệu của chủ sạp ủy thác; null nếu không phải</summary>
        public string OffSign(Actor a) => a != null && offOf.TryGetValue(a.Id, out var g) ? g.Sign : null;
        /// <summary>Nhân vật thật của chủ sạp ủy thác (renderer dựng model theo đồ, giới tính), dựng lần đầu khi cần</summary>
        public Char OffChar(Actor a)
        {
            if (!offOf.TryGetValue(a.Id, out var g)) return null;
            if (!offChar.TryGetValue(a.Id, out var c))
            {
                // Ngồi thiền bày sạp thì cất binh khí (model JX2 ngồi mà cầm binh khí thì binh khí chĩa ngang ra)
                offChar[a.Id] = c = PcChar(g.Def, a.Lvl, null); c.Equip.Delete("weapon"); a.Look = Chars.LookOf(c);
            }
            return c;
        }

        /* ---------------- Hàng mỗi ngày ---------------- */

        /// <summary>Chủ sạp này là tiệm Ngự Các (cố định theo người): ít đồ, nhiều món Ngự Các</summary>
        public static bool OffShop(string id) => (Mix(Hash(id), 17) & 0xffff) / 65536.0 < OFF_SHOP_P;

        static List<string> offGoods;
        /// <summary>
        /// Món Ngự Các chợ ủy thác bày được: mọi món Ngự Các đang bán (cả ngựa), trừ vật phẩm nhiệm vụ chỉ có ở Ngự Các khóa, Chân Võ Hồn
        /// Thạch (Data/ChanVo.cs), Ma Đao Thạch (MonPhoBan.MDT), Quân Công (Data/LatVat.cs), món Bát Quái (Data/BatQuai.cs; phôi là món đồ, không phải
        /// món hàng) và túi Yếu Quyết (Shops.NGU_CAC_YQ; đấu giá có lô túi riêng, AucPouch), các nhóm thêm sau; để hàng chợ, đấu giá của save cũ
        /// không đổi [Đ]
        /// </summary>
        public static List<string> OffGoodsIds()
        {
            if (offGoods != null) return offGoods;
            offGoods = new List<string>();
            // Đấu hồn là hàng hiếm, sạp ủy thác của người chơi ảo không bày (Data/SatKhi.cs) [Đ]; Thông Thiên Lệnh là món IB của phó bản, cũng không bày [Đ]
            foreach (var id in Shops.NGU_CAC_GOODS) if (Shops.LsTOf(id) > 0 && ItemLooks.Goods(id) != null && Array.IndexOf(Shops.NGU_CAC_QUEST, id) < 0 && id != ChanVoData.HON_THACH && MonPhoBan.MdtLv(id) == 0 && id != SatKhi.DAU_HON && !LatVat.IsGoods(id)
                && !BatQuai.IsGoods(id) && !BatQuai.IsPhoi(id) && id != ThongThien.TTL && !Pouches.IsPouch(id)) offGoods.Add(id);
            return offGoods;
        }

        /// <summary>Hôm nay sạp ủy thác i của thành có được một món Cực phẩm không: OFF_RARE_DAY sạp theo số cố định của ngày</summary>
        static bool OffRare(string map, int i, double day)
        {
            uint mine = Mix(Mix(Hash(OffId(map, i)), (uint)(long)day), 31); int ahead = 0, n = OffCount(map);
            for (int k = 0; k < n; k++) if (k != i && Mix(Mix(Hash(OffId(map, k)), (uint)(long)day), 31) < mine) ahead++;
            return ahead < OFF_RARE_DAY;
        }

        /// <summary>
        /// Hàng sạp ủy thác theo chủ sạp và ngày (cố định): OFF_ITEMS món đồ cấp cao (bậc Hiếm, có lúc Tốt, có sạp có một món Cực phẩm), một
        /// nửa hợp giới tính và nhánh người chơi; 1..OFF_GOODS món hàng Ngự Các; không thu mua
        /// </summary>
        StallCache OffMake(GhLive g, double day)
        {
            var d = g.Def; var parts = d.Id.Split('_'); string map = parts.Length >= 3 ? parts[1] : ""; int idx = parts.Length >= 3 && int.TryParse(parts[2], out var ii) ? ii : 0;
            var rng = new Rng(Mix(Hash(d.Id), (uint)(long)day ^ 0x5a5au));
            if (stallBranches == null) { stallBranches = new List<BranchDef>(); foreach (var b in Skills.BRANCHES) if (Array.IndexOf(Skills.OPEN, b.Sect) >= 0 && !Skills.CLOSED_BRANCHES.Contains(b.Id)) stallBranches.Add(b); }
            var mine = string.IsNullOrEmpty(C.Branch) ? null : Skills.Branch(C.Sect, C.Branch);
            int rareAt = OffRare(map, idx, day) ? (int)(rng.Next() * OFF_ITEMS) : -1;
            var sc = new StallCache { Day = day, Wares = new List<StallWare>(), Buys = new List<StallOrder>() };
            bool shop = OffShop(d.Id); int nItems = shop ? OFF_SHOP_ITEMS : OFF_ITEMS;
            if (rareAt >= nItems) rareAt = nItems - 1;
            for (int i = 0; i < nItems; i++)
            {
                double il = Math.Min(Bots.LVL_MAX, Math.Max(1, Math.Floor(C.Lvl) + OFF_LVL_MIN + Math.Floor(rng.Next() * (OFF_LVL_MAX - OFF_LVL_MIN + 1))));
                double q = i == rareAt ? 3 : rng.Next() < OFF_HIEM_P ? 2 : 1;
                bool fit = mine != null && rng.Next() < 0.5;
                var br = fit ? mine : stallBranches[(int)(rng.Next() * stallBranches.Count)];
                string gender = fit ? (C.Gender ?? "nam") : rng.Next() < 0.5 ? "nam" : "nu";
                var it = Items.MakeItem(rng, 7.5e6 + i, br.Sect, il, q);
                Items.ApplyJx2(it, gender, br.Id, true);
                it.Plus = GiaCho.RollPlus(it, rng.Next());
                sc.Wares.Add(new StallWare { It = it, N = 1, Price = NicePrice(StallPrice(it, d) * OFF_PRICE_K) });
            }
            // Món Ngự Các khác nhau: bốc không lặp trong danh sách, giá theo linh thạch Ngự Các
            var pool = new List<string>(OffGoodsIds());
            int goods = shop ? OFF_SHOP_GOODS_MIN + (int)(rng.Next() * (OFF_SHOP_GOODS_MAX - OFF_SHOP_GOODS_MIN + 1)) : OFF_GOODS_MIN + (int)(rng.Next() * (OFF_GOODS_MAX - OFF_GOODS_MIN + 1));
            for (int i = 0; i < goods && pool.Count > 0; i++)
            {
                int k = (int)(rng.Next() * pool.Count); var id = pool[k]; pool.RemoveAt(k);
                double lsT = Shops.LsTOf(id), n = Mounts.Get(id) != null ? 1 : lsT >= OFF_PRICY ? 1 + Math.Floor(rng.Next() * 2) : 2 + Math.Floor(rng.Next() * 7);
                sc.Wares.Add(new StallWare { Goods = id, N = n, Price = NicePrice(lsT * OFF_LT_BAC * Economy.DONG_PER_BAC * (0.9 + rng.Next() * 0.25)) });
            }
            return sc;
        }

        /// <summary>
        /// Số cái của món i đã bị người khác mua tính tới lúc này trong ngày (cố định theo sạp, ngày, món, cái): mỗi cái có OFF_SELL_P phần bị
        /// mua (Cực phẩm OFF_SELL_RARE) vào một giờ cố định trong ngày
        /// </summary>
        double OffSoldToOthers(string id, double day, int i, StallWare w)
        {
            double frac = (C.Epoch / 86400e3 + 7.0 / 24) - day, n = 0; bool rare = w.It != null && w.It.Q >= 3;
            for (int u = 0; u < w.N; u++)
            {
                uint h = Mix(Mix(Hash(id), (uint)(long)day), (uint)(1000 + i * 37 + u));
                double p = (h & 0xffff) / 65536.0, at = 0.05 + ((h >> 16) & 0xffff) / 65536.0 * 0.9;
                if (p < (rare ? OFF_SELL_RARE : OFF_SELL_P) && frac >= at) n++;
            }
            return n;
        }

        /// <summary>Người chơi mua ở sạp ủy thác: ghi món đã mua vào save, tiền vào quỹ giang hồ</summary>
        void OffBought(GhLive g, int i, double price)
        {
            var w = C.Gh; w.Off ??= new List<GhBot>(); if (!w.Off.Contains(g.S)) w.Off.Add(g.S);
            w.Fund += price;
        }

        /* ---------------- Quỹ giang hồ ---------------- */

        /// <summary>Quỹ giang hồ đang có (đồng)</summary>
        public double GhFund => C.Gh?.Fund ?? 0;

        /// <summary>
        /// Sang ngày: cộng tiền các sạp ủy thác của mọi thành bán cho người khác trong những ngày đã qua (theo kỳ vọng: số sạp × số món × phần
        /// bị mua × giá một món đồ Hiếm cấp người chơi + 6 ở sạp ủy thác), rồi dùng quỹ nâng đồ cho các bot chăm cày, hiếu chiến; bỏ bản ghi
        /// món đã mua của ngày cũ
        /// </summary>
        void OffNewDay(double day)
        {
            var w = C.Gh; if (w == null) return;
            if (!(w.FundDay > 0)) { w.FundDay = day; return; }
            if (day <= w.FundDay) return;
            double days = Math.Min(OFF_DAYS_MAX, day - w.FundDay);
            int vendors = 0; foreach (var t in OFF_TOWNS) vendors += OffCount(t);
            w.Fund += Math.Floor(days * vendors * OFF_ITEMS * OFF_SELL_P * OffTypicalPrice());
            w.FundDay = day;
            w.Off?.RemoveAll(b => b == null || b.StallDay < day);
            FundSpend();
        }

        /// <summary>Giá một món đồ Hiếm cấp người chơi + 6 ở sạp ủy thác (để ước lượng tiền bán cho người khác)</summary>
        double OffTypicalPrice()
        {
            var it = Items.MakeItem(new Rng(0x0ff), 1, C.Sect, Math.Min(Bots.LVL_MAX, Math.Floor(C.Lvl) + 6), 2);
            return NicePrice(Items.SellPrice(it) * PRICE_K * 1.2 * OFF_PRICE_K);
        }

        /// <summary>Giá lần nâng kế của bot: cường hóa thêm một cấp, đổi bộ đồ lên bậc kế; vô cùng khi đã tối đa</summary>
        static (double plus, double gear) FundCost(GhBot s)
        {
            double lk = Math.Max(1, Math.Floor(s.Lvl) / 10) / FUND_SPEED;
            double plus = s.Plus >= FUND_PLUS_MAX ? double.MaxValue : FUND_PLUS_COST * (s.Plus + 1) * (s.Plus + 1) * lk;
            double gear = s.Gear >= FUND_GEAR_COST.Length ? double.MaxValue : FUND_GEAR_COST[(int)s.Gear] * lk;
            return (plus, gear);
        }

        /// <summary>Tiêu quỹ: FUND_TOP bot chăm cày cộng hiếu chiến nhất, mỗi lần mua lần nâng rẻ nhất trong số đó tới khi quỹ không đủ</summary>
        void FundSpend()
        {
            var w = C.Gh; if (w == null || !(w.Fund > 0) || Gh.Count == 0) return;
            var top = new List<GhLive>(Gh);
            top.Sort((a, b) => { double x = a.Def.Grind + a.Def.War, y = b.Def.Grind + b.Def.War; return x != y ? y.CompareTo(x) : string.CompareOrdinal(a.Def.Id, b.Def.Id); });
            if (top.Count > FUND_TOP) top.RemoveRange(FUND_TOP, top.Count - FUND_TOP);
            int told = 0;
            for (int guard = 0; guard < 2000; guard++)
            {
                GhLive pick = null; double cost = double.MaxValue; bool gear = false;
                foreach (var g in top) { var (p, q) = FundCost(g.S); if (p < cost) { cost = p; pick = g; gear = false; } if (q < cost) { cost = q; pick = g; gear = true; } }
                if (pick == null || cost > w.Fund) break;
                w.Fund -= cost;
                if (gear) pick.S.Gear++; else pick.S.Plus++;
                // Thông báo hệ thống tối đa FUND_NEWS lần mỗi lần tiêu quỹ, để kênh Thế giới không bị dồn tin lúc sang ngày
                if ((!gear && pick.S.Plus >= 8 || gear) && told < FUND_NEWS) { GhSysUp(pick, gear); told++; }
            }
        }

        /// <summary>Thông báo hệ thống khi quỹ nâng đồ cho bot: cường hóa từ +8, đổi bộ đồ lên bậc Hiếm, Cực phẩm</summary>
        void GhSysUp(GhLive g, bool gear)
        {
            if (GhChatK <= 0) return;
            string text = gear ? $"{g.Def.Name} vừa sắm trọn bộ đồ {Items.Q_NAME[(int)Math.Min(Items.Q_NAME.Length - 1, PC_GEAR_Q + g.S.Gear)]}!"
                : $"{g.Def.Name} cường hóa trang bị lên +{Js.Grp(g.S.Plus)} thành công!";
            ghQ.Add(new GhMsg { At = ghClock + GhNext() * 60, Who = g, Chan = "ht", Text = text, Tag = "ht_ok" });
        }
    }
}
