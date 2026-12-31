// Trồng cây (Core/Data/Plants.cs, docs/thiet-ke/trong-cay.md): trồng trong thành bằng hạt trong hành trang, cây lớn theo giờ thật,
// thu khi chín. Thưởng ba lớp: cố định, ngẫu nhiên, theo mốc. Gieo bằng plantRng riêng. Auto và sim không trồng, không thu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Kết quả một lần thu, để giao diện báo</summary>
    public class PlantHarvest
    {
        public string Kind;
        public double Xp, Fame, Sumon, Merit, Money, Iron, LsK;
        /// <summary>Phần trăm kinh nghiệm của cấp đã gieo cho cây này (PlantDef.XpPctMin..XpPctMax), đã gộp vào Xp</summary>
        public double XpPct;
        /// <summary>Túi nhận được (thưởng ngẫu nhiên và các mốc)</summary>
        public List<string> Pouches = new List<string>();
        /// <summary>Số trái rơi ra đất</summary>
        public int Fruits;
    }

    /// <summary>
    /// Kẻ hôi trái đang chạy trên map (không lưu, đổi map là mất). State: 0 chạy tới trái, 1 cúi nhặt, 2 ôm trái chạy, 3 bỏ chạy tay
    /// không. Không phải Actor: không đánh, không bị đánh, không chắn đường.
    /// </summary>
    public class Robber
    {
        public double Id, X, Y, Px, Py, Dir, T, Target, TreeX, TreeY, HomeX, HomeY;
        public int State; public bool Moving;
        public Drop Carry; public List<Pt> Path = new List<Pt>();
    }

    public partial class Game
    {
        readonly Rng plantRng;
        public PlantHarvest LastHarvest;
        /// <summary>Kẻ hôi trái trên map đang đứng; renderer chỉ đọc</summary>
        public readonly List<Robber> Robbers = new List<Robber>();
        /// <summary>
        /// Trạng thái cây trong phiên (không lưu): 0 đã thấy lúc chưa chín, 1 trái đã rơi lúc chín, 2 chín khi không có mặt (trái rơi
        /// lúc thu như cũ, không bị cướp). robDue là giờ đồng hồ game mà kẻ hôi trái của cây sẽ tới.
        /// </summary>
        readonly Dictionary<PlantT, int> plantLive = new Dictionary<PlantT, int>();
        readonly Dictionary<PlantT, double> robDue = new Dictionary<PlantT, double>();
        readonly List<PlantT> robNow = new List<PlantT>();
        readonly List<string> robWho = new List<string>();

        void PlantDay() { var m = C.Mats; double day = Economy.DayOf(C.Epoch); if (m[Plants.K_DAY] == day) return; m[Plants.K_DAY] = day; m[Plants.K_ALL] = 0; foreach (var d in Plants.ALL) { m[Plants.KPlanted(d.Id)] = 0; m[Plants.KHarvested(d.Id)] = 0; } }
        /// <summary>Số cây loại này còn trồng được hôm nay, và số đã thu hôm nay</summary>
        public double PlantLeft(string kind) { var d = Plants.Of(kind); if (d == null) return 0; var m = C.Mats; return Math.Max(0, d.DayCap - (m[Plants.K_DAY] == Economy.DayOf(C.Epoch) ? m[Plants.KPlanted(kind)] : 0)); }
        public double PlantHarvested(string kind) { var m = C.Mats; return m[Plants.K_DAY] == Economy.DayOf(C.Epoch) ? m[Plants.KHarvested(kind)] : 0; }
        public double SeedHave(string seed) => GoodsHave(seed, false) + GoodsHave(seed, true);

        /// <summary>Giai đoạn của cây: 1 mới gieo, 2 cây non, 3 có trái (chín), 4 đã thu</summary>
        public int PlantStage(PlantT p)
        {
            if (p.Done > 0) return 4; var d = Plants.Of(p.Kind); double k = (C.Epoch - p.At) / 1000 / d.Grow;
            return k >= 1 ? 3 : k >= 0.35 ? 2 : 1;
        }
        /// <summary>Giây còn lại tới lúc chín (0 là đã chín)</summary>
        public double PlantLeftSec(PlantT p) { var d = Plants.Of(p.Kind); return Math.Max(0, d.Grow - (C.Epoch - p.At) / 1000); }

        /// <summary>Vì sao chưa trồng được loại cây này ở chỗ đang đứng; null là trồng được</summary>
        public string PlantWhy(string kind)
        {
            var c = C; var d = Plants.Of(kind); if (d == null) return "Không có loại cây này.";
            string name = ItemLooks.GOODS_LOOKS[d.Seed].Name;
            if (Dead) return "Đang trọng thương."; if (Testing != null) return "Đang thử võ công."; if (Duel != null || InArena) return "Đang ở trên lôi đài.";
            if (!Town) return "Chỉ trồng được trong thành.";
            if (c.Lvl < d.MinLvl) return "Cần cấp " + Js.Grp(d.MinLvl) + ".";
            if (d.NeedSect && c.Sect == "tanthu") return "Cần vào phái trước.";
            if (SeedHave(d.Seed) < 1) return "Không có hạt " + name + ".";
            if (c.Plants.Exists(x => x.Kind == kind)) return "Đang trồng một cây " + name + " rồi, thu xong mới trồng tiếp.";
            if (PlantLeft(kind) < 1) return "Hôm nay đã trồng đủ " + Js.Grp(d.DayCap) + " cây " + name + ".";
            var p = Player;
            foreach (var n in World.NpcsOf(Map.Def.Id)) if (Dist(n.X, n.Y, p.X, p.Y) < 1.6) return "Đứng sát người khác quá, lùi ra một chút rồi trồng.";
            foreach (var x in c.Plants) if (x.Map == Map.Def.Id && Dist(x.X, x.Y, p.X, p.Y) < 2) return "Chỗ này sát cây khác quá.";
            return null;
        }

        /// <summary>Trồng một cây ở chỗ đang đứng: trừ một hạt (hạt khóa trước), tính vào số cây trong ngày</summary>
        public bool Plant(string kind)
        {
            if (PlantWhy(kind) != null) return false;
            var c = C; var d = Plants.Of(kind); var m = c.Mats; PlantDay();
            string lk = Shops.MatKey(d.Seed, true), fk = Shops.MatKey(d.Seed, false); if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
            m[Plants.KPlanted(kind)] = m[Plants.KPlanted(kind)] + 1;
            // Hồ Lô Hên Xui gieo thưởng ngay lúc trồng, để lúc có trái quả mang màu của dòng trúng
            c.Plants.Add(new PlantT { Kind = kind, Map = Map.Def.Id, X = Player.X, Y = Player.Y, At = c.Epoch, Roll = kind == "ho_lo" ? Plants.Roll(d.Loot, plantRng) : -1, Done = 0 });
            Log("Đã gieo " + ItemLooks.GOODS_LOOKS[d.Seed].Name + ". " + Js.Num(Math.Round(d.Grow / 6) / 10).Replace('.', ',') + " phút nữa thì chín.", "good");
            Rev++; return true;
        }

        /// <summary>Cây đã chín gần người chơi nhất trong tầm thu (map đang đứng); không có thì null</summary>
        public PlantT RipeNear()
        {
            PlantT best = null; double bd = Plants.REACH; var p = Player;
            foreach (var x in C.Plants) { if (x.Map != Map.Def.Id || PlantStage(x) != 3) continue; double dd = Dist(x.X, x.Y, p.X, p.Y); if (dd <= bd) { bd = dd; best = x; } }
            return best;
        }

        void Give(PlantHarvest r, PlantLoot l)
        {
            var c = C;
            if (l.Money > 0) { double v = Js.Round(Plants.MoneyAt(c.Lvl) * l.Money); c.Money += v; r.Money += v; }
            if (l.Iron > 0) { double v = Js.Round(Plants.IronAt(c.Lvl) * l.Iron); c.Iron += v; r.Iron += v; }
            if (l.LsK > 0) { c.LsK += l.LsK; r.LsK += l.LsK; }
            if (l.Pouch != null) { c.Mats[l.Pouch] = c.Mats[l.Pouch] + 1; r.Pouches.Add(l.Pouch); }
        }
        void Give(PlantHarvest r, PlantMark k)
        {
            var c = C;
            if (k.LsK > 0) { c.LsK += k.LsK; r.LsK += k.LsK; }
            if (k.Pouch != null) { c.Mats[k.Pouch] = c.Mats[k.Pouch] + 1; r.Pouches.Add(k.Pouch); }
            if (k.Fame > 0) { GainFame(k.Fame); r.Fame += k.Fame; }
            if (k.Sumon > 0 && c.Sect != "tanthu") { GainSumon(k.Sumon); r.Sumon += k.Sumon; }
            if (k.Merit > 0 && !string.IsNullOrEmpty(c.Side)) { GainMerit(k.Merit); r.Merit += k.Merit; }
        }

        /// <summary>
        /// Thu cây đã chín đang đứng gần: thưởng cố định (kinh nghiệm, danh vọng, điểm sư môn khi đã vào phái, công trạng khi đã chọn
        /// phe), thưởng ngẫu nhiên (một dòng của bảng gieo; Bồ Đề Rụng Vàng còn rơi trái ra đất), rồi các mốc: mốc trong ngày của loại
        /// cây, mốc trọn ngày khi cả ba loại đủ số, mốc tích lũy trọn đời.
        /// </summary>
        public PlantHarvest Harvest()
        {
            var c = C; var x = RipeNear(); if (x == null || Dead || Duel != null) return null;
            var d = Plants.Of(x.Kind); var m = c.Mats; PlantDay(); var r = new PlantHarvest { Kind = x.Kind };
            x.Done = c.Epoch;
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua): cây Bồ Đề Rụng Vàng (Bát Nhã lớn của server) 5, cây khác 2
            SktGive(d.Seed == "hat_bo_de_vang" ? SuKienThang.SRC_PLANT_BIG : SuKienThang.SRC_PLANT_SMALL, "Thu hoạch cây");
            // Cố định
            r.Xp = c.Lvl >= World.LEVEL_MAX ? 0 : Js.Round(d.Xp * c.Lvl);
            // Thêm phần trăm kinh nghiệm của cấp đang đứng (chủ dự án chốt 31/12/2026), gieo một số nguyên trong khoảng của loại cây
            if (c.Lvl < World.LEVEL_MAX && d.XpPctMax > 0)
            {
                r.XpPct = d.XpPctMax > d.XpPctMin ? plantRng.Int(d.XpPctMin, d.XpPctMax) : d.XpPctMin;
                r.Xp += Js.Round(World.XpNeed(c.Lvl, c.Rebirth) * r.XpPct / 100);
            }
            GainFame(d.Fame); r.Fame += d.Fame;
            if (d.Sumon > 0 && c.Sect != "tanthu") { GainSumon(d.Sumon); r.Sumon += d.Sumon; }
            if (d.Merit > 0 && !string.IsNullOrEmpty(c.Side)) { GainMerit(d.Merit); r.Merit += d.Merit; }
            // Ngẫu nhiên
            int row = x.Roll >= 0 && x.Roll < d.Loot.Length ? (int)x.Roll : Plants.Roll(d.Loot, plantRng); Give(r, d.Loot[row]);
            // Trái đã rơi lúc cây chín (người chơi có mặt) thì không rơi lần nữa
            if (!(plantLive.TryGetValue(x, out int live) && live == 1)) r.Fruits = DropFruits(x, d);
            // Vòng Thái Hư Bát Quái: cây Bồ Đề là cây Thái Hư Bát Nhã của JX2 (online/plant; RNG riêng của Bát Quái, Game.BatQuai.Rut.cs)
            string vong = BqTreeVong(d);
            plantLive.Remove(x); robDue.Remove(x);
            // Mốc
            string hk = Plants.KHarvested(x.Kind); m[hk] = m[hk] + 1; m[Plants.K_LIFE] = m[Plants.K_LIFE] + 1;
            foreach (var k in d.Marks) if (m[hk] == k.At) { Give(r, k); Log("Đạt mốc " + Js.Grp(k.At) + " cây " + ItemLooks.GOODS_LOOKS[d.Seed].Name + " trong ngày.", "good"); }
            bool all = true; foreach (var o in Plants.ALL) if (m[Plants.KHarvested(o.Id)] < o.DayCap) all = false;
            if (all && m[Plants.K_ALL] < 1) { m[Plants.K_ALL] = 1; Give(r, Plants.DAY_ALL); Log("Thu đủ cây của cả ba loại trong ngày.", "good"); }
            foreach (var k in Plants.LIFE) if (m[Plants.K_LIFE] == k.At) { Give(r, k); Log("Đã thu tổng cộng " + Js.Grp(k.At) + " cây.", "good"); }
            string got = Js.Grp(r.Xp) + " kinh nghiệm" + (r.XpPct > 0 ? " (gồm " + Js.Num(r.XpPct) + "% kinh nghiệm cấp)" : "") + ", " + Js.Grp(r.Fame) + " danh vọng" + (r.Sumon > 0 ? ", " + Js.Grp(r.Sumon) + " điểm sư môn" : "") + (r.Merit > 0 ? ", " + Js.Grp(r.Merit) + " công trạng" : "")
                + (r.Money > 0 ? ", " + Economy.Money(r.Money) : "") + (r.Iron > 0 ? ", " + Js.Grp(r.Iron) + " tinh thiết" : "") + (r.LsK > 0 ? ", " + Js.Grp(r.LsK) + " linh thạch khóa" : "");
            foreach (var pid in r.Pouches) got += ", " + Pouches.Look(pid).Name;
            Log("Thu " + ItemLooks.GOODS_LOOKS[d.Seed].Name + ": " + got + "." + (r.Fruits > 0 ? " Trái rụng quanh gốc, nhặt kẻo người khác lấy." : ""), "good");
            if (vong != null) Log("Cây Thái Hư kết linh khí: nhận " + vong + ".", "good");
            LastHarvest = r; if (r.Xp > 0) GainXp(r.Xp);
            NdAdd(NangDong.CAY); Emit(new QuestEvent()); Rev++; return r;
        }

        /// <summary>Rải trái quanh gốc, mỗi trái gieo theo Plants.FRUIT; trả số trái đã rơi</summary>
        int DropFruits(PlantT x, PlantDef d)
        {
            int n = 0; var c = C;
            for (int i = 0; i < d.Fruits; i++)
            {
                var f = Plants.FRUIT[Plants.Roll(Plants.FRUIT, plantRng)]; double a = i * 2 * Math.PI / d.Fruits + plantRng.Range(-0.3, 0.3), rr = plantRng.Range(1, 1.8);
                var at = PathFind.NearestFree(Map, new Pt(x.X + JsMath.Cos(a) * rr, x.Y + JsMath.Sin(a) * rr)); if (at == null) continue;
                Drops.Add(new Drop { Id = nid++, X = at.X, Y = at.Y, Money = f.Money > 0 ? Js.Round(Plants.MoneyAt(c.Lvl) * f.Money) : (double?)null, LsK = f.LsK > 0 ? f.LsK : (double?)null, Art = Plants.FRUIT_ART, T = Plants.FRUIT_LIFE });
                n++;
            }
            return n;
        }

        /// <summary>
        /// Dọn cây đã thu sau Plants.HARVESTED giây. Cây có trái rơi chín lúc người chơi đang ở map đó thì trái rơi ngay và hẹn giờ kẻ
        /// hôi trái; cây đã chín sẵn khi mới thấy (tắt game, ở map khác) thì giữ luật cũ, trái rơi lúc thu.
        /// </summary>
        void TickPlants()
        {
            var c = C; double now = c.Epoch; int n = c.Plants.RemoveAll(x => x.Done > 0 && now - x.Done > Plants.HARVESTED * 1000);
            if (n > 0) Rev++;
            foreach (var x in c.Plants)
            {
                if (x.Done > 0) continue; var d = Plants.Of(x.Kind); if (d == null || d.Fruits <= 0) continue;
                bool ripe = PlantStage(x) == 3, here = x.Map == Map.Def.Id;
                if (!plantLive.TryGetValue(x, out int live)) { plantLive[x] = ripe ? 2 : 0; continue; }
                if (live != 0 || !ripe) continue;
                if (!here || Testing != null || Duel != null) { plantLive[x] = 2; continue; }
                plantLive[x] = 1; robDue[x] = c.Clock + Plants.ROB_DELAY;
                if (DropFruits(x, d) > 0) Log(ItemLooks.GOODS_LOOKS[d.Seed].Name + " đã chín, trái rụng quanh gốc. Nhặt nhanh kẻo có kẻ tới hôi.", "good");
                Rev++;
            }
        }

        bool FruitAt(double id, out Drop drop) { foreach (var d in Drops) if (d.Id == id && d.Art == Plants.FRUIT_ART) { drop = d; return true; } drop = null; return false; }

        /// <summary>Trái còn nằm đất gần kẻ hôi trái nhất mà chưa tên nào nhắm; hết thì null</summary>
        Drop FreeFruit(Robber r)
        {
            Drop best = null; double bd = 1e9;
            foreach (var d in Drops)
            {
                if (d.Art != Plants.FRUIT_ART || Dist(d.X, d.Y, r.TreeX, r.TreeY) > 4) continue;
                bool taken = false; foreach (var o in Robbers) if (o != r && o.State <= 1 && o.Target == d.Id) taken = true;
                foreach (var ps in pcs.Values) if (ps.Rob != null && ps.Rob != r && ps.Rob.State <= 1 && ps.Rob.Target == d.Id) taken = true;
                double dd = Dist(d.X, d.Y, r.X, r.Y); if (!taken && dd < bd) { bd = dd; best = d; }
            }
            return best;
        }

        void RobGo(Robber r, double x, double y) { r.Path = PathFind.FindPath(Map, new Pt(r.X, r.Y), new Pt(x, y)); }

        /// <summary>Kẻ hôi trái: sinh ra theo hẹn giờ của cây, chạy tới trái, nhặt, ôm chạy; người chơi áp sát thì đánh rơi và bỏ chạy</summary>
        void TickRobbers(double dt)
        {
            var c = C; var p = Player;
            if (robDue.Count > 0)
            {
                robNow.Clear(); foreach (var kv in robDue) if (c.Clock >= kv.Value) robNow.Add(kv.Key);
                foreach (var x in robNow)
                {
                    robDue.Remove(x); if (x.Map != Map.Def.Id) continue;
                    int n = (int)plantRng.Int(Plants.ROB_MIN, Plants.ROB_MAX); double a0 = plantRng.Range(0, 2 * Math.PI); robWho.Clear();
                    for (int i = 0; i < n; i++)
                    {
                        double a = a0 + i * 2 * Math.PI / n + plantRng.Range(-0.4, 0.4);
                        var at = PathFind.NearestFree(Map, new Pt(x.X + JsMath.Cos(a) * Plants.ROB_FROM, x.Y + JsMath.Sin(a) * Plants.ROB_FROM)); if (at == null) continue;
                        // Giang hồ bật thì kẻ hôi trái là bot đang online (Game.GiangHo.Tree.cs), hết người mới tới kẻ vô danh
                        if (GhRobber(x, at, robWho)) continue;
                        Robbers.Add(new Robber { Id = nid++, X = at.X, Y = at.Y, Px = at.X, Py = at.Y, HomeX = at.X, HomeY = at.Y, TreeX = x.X, TreeY = x.Y, Dir = Math.Atan2(x.Y - at.Y, x.X - at.X), Target = -1 });
                    }
                    if (n > 0) Log(robWho.Count > 0 ? string.Join(", ", robWho) + " tới hôi trái! Lại gần là chúng bỏ chạy." : "Có kẻ tới hôi trái! Lại gần là chúng bỏ chạy.", "bad");
                }
            }
            for (int i = Robbers.Count - 1; i >= 0; i--)
            {
                var r = Robbers[i]; int ev = RobStep(r, dt, out _, out bool dropped);
                if (dropped) Log("Kẻ hôi trái hoảng hốt đánh rơi trái.", "good");
                if (ev == 0) continue;
                if (ev == 2) Log("Một kẻ hôi trái đã ôm mất một trái.", "bad");
                Robbers.RemoveAt(i);
            }
        }

        /// <summary>
        /// Một nhịp của kẻ hôi trái (vô danh, hay bot giang hồ đang hôi): chạy tới trái, cúi nhặt, ôm chạy; người chơi áp sát thì đánh rơi trái
        /// và bỏ chạy tay không. scared: vừa bị đuổi; dropped: vừa đánh rơi trái. Trả 0 còn đang chạy, 1 đi mất tay không, 2 ôm được trái đi mất
        /// </summary>
        int RobStep(Robber r, double dt, out bool scared, out bool dropped)
        {
            var p = Player; r.Px = r.X; r.Py = r.Y; r.Moving = false; scared = false; dropped = false;
            bool near = !Dead && Dist(p.X, p.Y, r.X, r.Y) < Plants.ROB_SCARE;
            if (near && r.State < 3)
            {
                // Bị áp sát: đang ôm trái thì đánh rơi lại tại chỗ, rồi bỏ chạy tay không
                if (r.Carry != null) { var d = r.Carry; r.Carry = null; d.X = r.X; d.Y = r.Y; d.T = Plants.FRUIT_LIFE; Drops.Add(d); dropped = true; }
                scared = true; r.State = 3; RobGo(r, r.HomeX, r.HomeY);
            }
            if (r.State == 0)
            {
                if (!FruitAt(r.Target, out var tg))
                {
                    tg = FreeFruit(r);
                    if (tg == null) { r.State = 3; RobGo(r, r.HomeX, r.HomeY); } else { r.Target = tg.Id; RobGo(r, tg.X, tg.Y); }
                }
                if (tg != null && Dist(tg.X, tg.Y, r.X, r.Y) < 0.45) { r.State = 1; r.T = Plants.ROB_GRAB; r.Path.Clear(); }
            }
            else if (r.State == 1)
            {
                r.T -= dt;
                if (!FruitAt(r.Target, out var tg)) r.State = 0;
                else if (r.T <= 0) { Drops.Remove(tg); r.Carry = tg; r.State = 2; RobGo(r, r.HomeX, r.HomeY); }
            }
            if (r.State != 1 && r.Path.Count > 0)
            {
                double left = Plants.ROB_SPEED * (r.State >= 2 ? 1.15 : 1) * dt;
                while (left > 0 && r.Path.Count > 0)
                {
                    var w = r.Path[0]; double dx = w.X - r.X, dy = w.Y - r.Y, dd = Math.Sqrt(dx * dx + dy * dy);
                    if (dd <= left) { r.X = w.X; r.Y = w.Y; left -= dd; r.Path.RemoveAt(0); }
                    else { r.X += dx / dd * left; r.Y += dy / dd * left; left = 0; }
                    if (dd > 1e-6) r.Dir = Math.Atan2(dy, dx);
                }
                r.Moving = true;
            }
            if (r.State >= 2 && (r.Path.Count == 0 || Dist(r.X, r.Y, r.TreeX, r.TreeY) >= Plants.ROB_AWAY)) return r.Carry != null ? 2 : 1;
            return 0;
        }
    }
}
