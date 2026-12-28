// Giang hồ 100 bot, vòng 8 (docs/thiet-ke/giang-ho.md mục 10; luật cây ở docs/thiet-ke/trong-cay.md): cây của bot và bot hôi trái. Bot
// hiện thân dạo thành có lúc trồng cây ở chỗ đang đứng (chỉ trong phiên, rời map là mất). Bồ Đề Rụng Vàng của bot chín thì rụng trái, chủ
// cây ra nhặt; người chơi nhặt trước được (hôi trái, tối đa GiangHo.LOOT_DAY trái mỗi ngày) nhưng chủ cây giận. Kẻ hôi trái cây của người
// chơi (Game.Plant.cs) là bot giang hồ đang online khi có người, chạy bằng đúng luật của kẻ hôi trái vô danh (RobStep).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Cây của một bot. P dùng chung kiểu PlantT với cây người chơi (At theo đồng hồ giờ thật của game) nên PlantStage, PlantView, Hud đọc
    /// như nhau. Ripe: đã chín (trái đã rụng); Taken: chủ cây đang ra thu; PickAt: giờ (đồng hồ giang hồ) chủ cây ra thu
    /// </summary>
    public sealed class GhTree
    {
        public PlantT P; public string Owner, OwnerName;
        public bool Ripe, Taken; public double PickAt;
        /// <summary>
        /// Cây sống lâu ở tầng thế giới (vòng 2, G5): lúc chủ cây ra thu khi cây chín ở thành người chơi không đứng (đồng hồ giang hồ, 0 là chưa
        /// hẹn); đã gọi chủ cây tới thu khi cây chín ở thành người chơi đang đứng
        /// </summary>
        public double OffAt; public bool Called;
    }

    public partial class Game
    {
        /// <summary>
        /// Cây của bot ở mọi thành (vòng 2, G5: cây sống lâu ở tầng thế giới trong phiên, rời map không mất); renderer chỉ đọc và chỉ vẽ cây có
        /// P.Map là map đang đứng
        /// </summary>
        public readonly List<GhTree> GhTrees = new List<GhTree>();
        /// <summary>Trái đã báo "hôi đủ rồi" (báo một lần mỗi trái); giờ chủ cây được giận tiếp theo bot</summary>
        readonly HashSet<double> lootWarned = new HashSet<double>();
        readonly Dictionary<string, double> lootSaid = new Dictionary<string, double>();

        /// <summary>Bot hiện thân này đang hôi trái cây của người chơi</summary>
        public bool PcRobbing(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Rob != null;

        /// <summary>Số trái của người khác còn hôi được hôm nay</summary>
        public double GhLootLeft()
        {
            var m = C.Mats; return Math.Max(0, GiangHo.LOOT_DAY - (m[GiangHo.K_LOOT_DAY] == Economy.DayOf(C.Epoch) ? m[GiangHo.K_LOOT] : 0));
        }

        /// <summary>Bot trồng cây ở chỗ đang đứng (thành, cấp 10, chưa có cây, map chưa đủ TREE_MAX cây, không sát NPC, cây khác, người chơi)</summary>
        bool PcPlant(Actor a, PcState s)
        {
            var g = s.G; string here = Map.Def.Id; if (g.S.Lvl < 10 || Map.Def.Town != true) return false;
            int n = 0;
            foreach (var t in GhTrees)
            {
                if (t.P.Done > 0) continue; if (t.Owner == g.Def.Id) return false;
                if (t.P.Map == here) { n++; if (Dist(t.P.X, t.P.Y, a.X, a.Y) < 2) return false; }
            }
            if (n >= GiangHo.TREE_MAX || Dist(a.X, a.Y, Player.X, Player.Y) < 1.2) return false;
            foreach (var q in World.NpcsOf(here)) if (Dist(q.X, q.Y, a.X, a.Y) < 1.6) return false;
            foreach (var x in C.Plants) if (x.Map == here && Dist(x.X, x.Y, a.X, a.Y) < 2) return false;
            // Cấp 30 và đã vào phái thì hay trồng Bồ Đề Rụng Vàng (loại có trái rụng)
            double r = GhNext(); string kind = g.S.Lvl >= 30 && g.Def.Sect != "tanthu" && r < 0.5 ? "bo_de_vang" : r < 0.75 ? "ho_lo" : "bo_de_binh_dan";
            var d = Plants.Of(kind);
            GhTrees.Add(new GhTree
            {
                P = new PlantT { Kind = kind, Map = here, X = a.X, Y = a.Y, At = C.Epoch, Roll = kind == "ho_lo" ? Plants.Roll(d.Loot, GhR) : -1 },
                Owner = g.Def.Id, OwnerName = g.Def.Name,
            });
            if (a.State == "move") { a.State = "idle"; a.StateT = 0; }
            a.Path = new List<Pt>();
            if (GhChatK > 0 && GhNext() < 0.3) GhSay(g, "ln", "cay_trong", 0.5);
            Rev++; return true;
        }

        /// <summary>
        /// Mỗi nhịp: bỏ cây đã thu quá Plants.HARVESTED giây (ở mọi thành; cây đang lớn vẫn giữ khi người chơi rời map, G5). Cây ở map đang đứng:
        /// vừa chín thì rụng trái (Bồ Đề Rụng Vàng); tới giờ thì chủ cây đang hiện thân ra nhặt trái, thu cây; chủ cây online mà chưa ở đây thì
        /// một lần gọi chủ cây tới thu (vào qua cổng), chờ thêm TREE_CALL_WAIT giây; không ai tới thì cây coi như đã thu. Cây ở thành khác: chín
        /// thì TREE_OFF_MIN..MAX giây sau chủ cây (nếu online) ra thu, chủ cây offline quá TREE_OFF_WAIT giây thì cây coi như bỏ
        /// </summary>
        void GhTreeTick()
        {
            if (GhTrees.Count == 0) return;
            double now = C.Epoch; string here = Map.Def.Id;
            if (GhTrees.RemoveAll(t => t.P.Done > 0 && now - t.P.Done > Plants.HARVESTED * 1000) > 0) Rev++;
            foreach (var t in GhTrees)
            {
                if (t.P.Done > 0) continue; var d = Plants.Of(t.P.Kind);
                if (t.P.Map != here)
                {
                    if (PlantStage(t.P) < 3) continue;
                    if (t.OffAt <= 0) { t.OffAt = ghClock + GiangHo.TREE_OFF_MIN + GhNextA() * (GiangHo.TREE_OFF_MAX - GiangHo.TREE_OFF_MIN); continue; }
                    if (ghClock < t.OffAt) continue;
                    var og = GhById(t.Owner);
                    if (og != null && og.On || ghClock >= t.OffAt + GiangHo.TREE_OFF_WAIT) { t.P.Done = now; Rev++; }
                    continue;
                }
                if (!t.Ripe)
                {
                    if (PlantStage(t.P) < 3) continue;
                    t.Ripe = true; t.PickAt = ghClock + GiangHo.TREE_PICK; Rev++;
                    if (d.Fruits > 0 && GhFruits(t, d) > 0 && Dist(t.P.X, t.P.Y, Player.X, Player.Y) < GiangHo.LN_R + 8)
                        Log($"{ItemLooks.GOODS_LOOKS[d.Seed].Name} của {t.OwnerName} đã chín, trái rụng quanh gốc.", "info");
                    continue;
                }
                if (t.Taken || ghClock < t.PickAt) continue;
                var g = GhById(t.Owner); var a = PcOfBot(g);
                var s = a != null ? pcs[a.Id] : null;
                if (s != null && a.Hp > 0 && !s.Hostile && s.Rob == null && s.Tree == null && !s.Leave) { s.Tree = t; t.Taken = true; continue; }
                // Chủ cây online, rảnh mà chưa hiện thân ở đây: gọi tới thu một lần (G5)
                if (!t.Called && a == null && g != null && GhMeetFree(g)) { t.Called = true; GhTreeCall(g, here); t.PickAt = ghClock + GiangHo.TREE_CALL_WAIT; continue; }
                if (ghClock >= t.PickAt + 40) { t.P.Done = now; Rev++; }
            }
        }

        /// <summary>Chủ cây sang thành có cây của mình để chăm, thu (việc trồng cây ở đúng thành đó)</summary>
        void GhTreeCall(GhLive g, string town)
        {
            GhActEnd(g); g.Act = "trongcay"; g.Stall = false; g.S.Map = town; g.ActT = Math.Max(g.ActT, GiangHo.CAY_MIN * 60 * 0.5);
        }

        /// <summary>Cây chưa thu của bot (ở bất kỳ thành nào); null là không có</summary>
        public GhTree GhTreeOf(string owner) => GhTrees.Find(t => t.Owner == owner && t.P.Done == 0);

        /// <summary>Rải trái của cây bot quanh gốc (giống cây người chơi nhưng gieo bằng ghRng), trái mang id chủ cây; trả số trái đã rơi</summary>
        int GhFruits(GhTree t, PlantDef d)
        {
            int n = 0;
            for (int i = 0; i < d.Fruits; i++)
            {
                var f = Plants.FRUIT[Plants.Roll(Plants.FRUIT, GhR)]; double an = i * 2 * Math.PI / d.Fruits + (GhNext() - 0.5) * 0.6, rr = 1 + GhNext() * 0.8;
                var at = PathFind.NearestFree(Map, new Pt(t.P.X + JsMath.Cos(an) * rr, t.P.Y + JsMath.Sin(an) * rr)); if (at == null) continue;
                Drops.Add(new Drop { Id = nid++, X = at.X, Y = at.Y, Money = f.Money > 0 ? Js.Round(Plants.MoneyAt(C.Lvl) * f.Money) : (double?)null, LsK = f.LsK > 0 ? f.LsK : (double?)null, Art = Plants.FRUIT_ART, T = Plants.FRUIT_LIFE, Owner = t.Owner });
                n++;
            }
            return n;
        }

        /// <summary>Chủ cây ra thu: nhặt từng trái của mình còn nằm đất, rồi tới gốc thu cây; không đi tới được thì thôi</summary>
        void PcHarvest(Actor a, PcState s, double dt)
        {
            var t = s.Tree;
            if (t.P.Done > 0 || t.P.Map != Map.Def.Id) { s.Tree = null; return; }
            Drop best = null; double bd = double.MaxValue;
            foreach (var d in Drops) if (d.Owner == s.G.Def.Id && d.T > 0) { double dd = Dist(d.X, d.Y, a.X, a.Y); if (dd < bd) { bd = dd; best = d; } }
            double tx = best?.X ?? t.P.X, ty = best?.Y ?? t.P.Y;
            if (Dist(a.X, a.Y, tx, ty) <= (best != null ? 0.45 : 1.2))
            {
                a.Path = new List<Pt>(); if (a.State != "idle") { a.State = "idle"; a.StateT = 0; }
                if (best != null) { Drops.Remove(best); return; }
                t.P.Done = C.Epoch; s.Tree = null; s.Idle = 3 + GhNext() * 5; Rev++;
                if (GhChatK > 0 && GhNext() < 0.35) GhSay(s.G, "ln", "cay_thu", 0.4);
                return;
            }
            if (a.Path.Count == 0 || s.Think <= 0)
            {
                var path = PathFind.FindPath(Map, new Pt(a.X, a.Y), new Pt(tx, ty));
                if (path.Count == 0) { s.Tree = null; t.P.Done = C.Epoch; Rev++; return; }
                a.Path = path; s.Think = 0.7;
            }
            Follow(a, dt); a.State = a.Path.Count > 0 ? "move" : "idle";
        }

        /// <summary>
        /// Người chơi chạm trái của cây bot (Pick): hôi quá LOOT_DAY trái hôm nay thì không nhặt (báo một lần mỗi trái). Chủ cây đang hiện thân
        /// gần đó thì giận, thân thiện giảm LOOT_FR mỗi trái; chủ cây là hảo hữu thì chỉ nói vui. false là không cho nhặt
        /// </summary>
        bool GhFruitPick(Drop d)
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            if (m[GiangHo.K_LOOT_DAY] != day) { m[GiangHo.K_LOOT_DAY] = day; m[GiangHo.K_LOOT] = 0; }
            if (m[GiangHo.K_LOOT] >= GiangHo.LOOT_DAY)
            {
                if (lootWarned.Add(d.Id)) Log($"Hôm nay đã hôi đủ {Js.Grp(GiangHo.LOOT_DAY)} trái của người khác, để phần người ta.", "info");
                return false;
            }
            m[GiangHo.K_LOOT] = m[GiangHo.K_LOOT] + 1;
            var g = GhById(d.Owner); if (g == null) return true;
            GhMet(g, "bị bạn hôi trái");
            var a = PcOfBot(g); if (a == null || a.Hp <= 0 || Dist(a.X, a.Y, Player.X, Player.Y) > GiangHo.LN_R) return true;
            if (IsPal(g)) { if (GhChatK > 0 && GhNext() < 0.3) GhSay(g, "ln", "hoi_ban", 0.8, null, true); return true; }
            GhFr(g, -GiangHo.LOOT_FR);
            if (GhChatK > 0 && (!lootSaid.TryGetValue(g.Def.Id, out double t) || ghClock >= t)) { lootSaid[g.Def.Id] = ghClock + 8; GhSay(g, "ln", "hoi_bi", 0.6, null, true); }
            return true;
        }

        /* ---------------- Bot hôi trái cây của người chơi ---------------- */

        static double RobW(GhLive g) => (0.2 + g.Def.Salty * 0.5 + g.Def.War * 0.3 + g.Def.Fun * 0.2) * (IsPal(g) ? 0.3 : 1);

        /// <summary>
        /// Cho một bot giang hồ đi hôi trái cây x (Game.Plant.cs gọi lúc kẻ hôi trái tới): bot đang hiện thân ở map này, rảnh, trong 30 ô quanh
        /// cây thì chạy từ chỗ đang đứng; không có thì một bot online rảnh (không ngồi sạp, không đi phó bản, không trong đội nào) tới thành, xuất
        /// hiện ở at. Thêm tên vào who; false là không có ai, dùng kẻ vô danh như cũ
        /// </summary>
        bool GhRobber(PlantT x, Pt at, List<string> who)
        {
            if (!GhOn || Gh.Count == 0 || Testing != null) return false;
            Actor pick = null; double sum = 0;
            foreach (var a in Pcs)
            {
                var s = pcs[a.Id];
                if (a.Hp <= 0 || s.Hostile || s.Engaged || s.Rob != null || s.Tree != null || s.G.Stall || s.Leave || s.Leap != null || Dist(a.X, a.Y, x.X, x.Y) > 30) continue;
                double w = RobW(s.G); sum += w; if (GhNext() * sum < w) pick = a;
            }
            Pt from;
            if (pick != null) from = new Pt(pick.X, pick.Y);
            else
            {
                // Đủ trần: mời một người dạo vu vơ, luyện công đi ngay để nhường chỗ cho kẻ hôi trái (việc với cây của người chơi, mức ưu tiên cao)
                if (Pcs.Count >= GhViewCap && !PcEvict(GiangHo.PRIO_TALK, true, GiangHo.PRIO_JOB)) return false;
                var g = GhPick(b => !b.Stall && b.Act != "phoban" && b.S.Lvl >= 10 && !GhInParty(b) && GhPartyOf(b) == null && PcOfBot(b) == null ? RobW(b) : 0);
                if (g == null) return false;
                GhActEnd(g); g.S.Map = Map.Def.Id; g.Act = "thanh";
                int before = Pcs.Count; PcSpawn(g, at); if (Pcs.Count == before) return false;
                pick = Pcs[Pcs.Count - 1]; from = at;
            }
            var ps = pcs[pick.Id]; ps.G.ActT = Math.Max(ps.G.ActT, 180);
            // Bỏ việc đang làm (nhiệm vụ, tụ tập…) để đi hôi, xong thì ở lại thành như người đi dạo (mục 14)
            if (ps.G.Act != "thanh") { GhActEnd(ps.G); ps.G.Act = "thanh"; ps.G.Stall = false; }
            ps.G.S.Map = Map.Def.Id; PcPoseOff(ps); ps.Job = null; ps.Ride = null;
            ps.Rob = new Robber { Id = pick.Id, X = from.X, Y = from.Y, Px = from.X, Py = from.Y, HomeX = from.X, HomeY = from.Y, TreeX = x.X, TreeY = x.Y, Dir = Math.Atan2(x.Y - from.Y, x.X - from.X), Target = -1 };
            pick.Path = new List<Pt>(); ps.Pend = null; if (pick.State == "cast") { pick.State = "idle"; pick.StateT = 0; }
            who.Add(ps.G.Def.Name); GhMet(ps.G, "hôi trái của bạn");
            if (who.Count == 1 && GhChatK > 0 && GhNext() < 0.6) GhSay(ps.G, "ln", "hoi_den", 0.4, null, true);
            return true;
        }

        /// <summary>Bot đang hôi trái: chạy theo luật kẻ hôi trái (RobStep), vị trí chép sang nhân vật; bị đuổi thì nói, ôm được trái thì khoe</summary>
        void PcRob(Actor a, PcState s, double dt)
        {
            var r = s.Rob; int ev = RobStep(r, dt, out bool scared, out bool dropped);
            a.X = r.X; a.Y = r.Y; a.Dir = r.Dir;
            string st = r.Moving ? "move" : "idle"; if (a.State != st) { a.State = st; a.StateT = 0; }
            var g = s.G;
            if (scared)
            {
                GhFr(g, -GiangHo.ROB_FR);
                if (GhChatK > 0 && GhNext() < 0.7) GhSay(g, "ln", "hoi_chay", 0.2, null, true);
            }
            if (dropped) Log($"{g.Def.Name} hoảng hốt đánh rơi trái.", "good");
            if (ev == 0) return;
            if (ev == 2)
            {
                Log($"{g.Def.Name} đã ôm mất một trái.", "bad");
                if (GhChatK > 0 && GhNext() < 0.6) GhSay(g, "ln", "hoi_duoc", 0.5, null, true);
            }
            // Xong việc thì ở lại thành như người đi dạo
            s.Rob = null; s.Ax = a.X; s.Ay = a.Y; s.Idle = 2 + GhNext() * 4; a.Path = new List<Pt>();
        }
    }
}
