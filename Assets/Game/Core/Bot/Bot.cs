// Port của src/bot/bot.ts. Giữ thứ tự hàm và cấu trúc như bản gốc.
/**
 * Auto: đọc trạng thái Game và gọi đúng các lệnh mà người chơi có.
 * Mỗi 0,1 giây chạy think(): đi từ việc gấp nhất xuống việc ít gấp nhất, việc nào cần làm thì làm rồi thoát.
 * Bật auto là tự làm mọi nhiệm vụ: nhận, làm từng bước, trả; hết việc làm được thì truy nã, rồi luyện công.
 */
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Bot
{
    /// <summary>Đích ngoài bãi: map, loại quái cần đánh, hoặc điểm cần tới (vật nhiệm vụ)</summary>
    public class Goal
    {
        public string Map;
        public string Mob;
        public bool Boss;
        public Pt Pt;
        public string Label;
    }

    public class Session
    {
        public double T, Xp, Money, Kills, Deaths, Items;
        public double[] Best;
    }

    public class PerHourR { public double Xp, Money, Kills; }

    public class Bot
    {
        sealed class BanT { public double Pow, At; }
        sealed class TownTask { public string Npc; public string Label; public Action Act; }
        sealed class PotPlanR { public int Th, Tm; public double PrH, PrM, HaveH, HaveM; }

        static double TotalXp(Game g) { double s = g.C.Xp; for (double l = 1; l < g.C.Lvl; l++) s += World.XpNeed(l, g.C.Rebirth); return s; }
        const double RANGED = 4;
        static double Dist(double ax, double ay, double bx, double by) => JsMath.Hypot(ax - bx, ay - by);
        static T At<T>(List<T> a, int i) where T : class => i >= 0 && i < a.Count ? a[i] : null;

        public bool On = false; public string Status = "Đang tắt"; public double Paused = 0; public double Caution = 0;
        public Session Sess;
        double acc = 0; List<double> deathsAt = new List<double>(); double deadT = 0;
        double stuckT = 0; Pt lastPos = new Pt(0, 0); Dictionary<double, double> visited = new Dictionary<double, double>(); double kiteT = 0; bool resting = false;
        HashSet<double> skipDrop = new HashSet<double>(); double lootT = 0; double lootId = 0; double xp0 = 0; int roamCamp = -1; Dictionary<string, BanT> bossBan = new Dictionary<string, BanT>(); string townWhy = "";
        bool sectHint = false; double equipRev = -1; InsertionMap<double, double> mobBan = new InsertionMap<double, double>(); double chaseId = 0; double chaseT = 0; double hitHp = 0; double hitT = 0;

        public Game G;
        public Bot(Game g) { G = g; Sess = Fresh(); }
        public BotCfg Cfg => G.C.Bot;
        Session Fresh() => new Session { T = 0, Xp = 0, Money = 0, Kills = 0, Deaths = 0, Items = 0, Best = new double[] { 0, 0, 0, 0, 0 } };

        public void Attach(Game g) { G = g; if (g.C.BotOn) Start(); }
        public void Start()
        {
            On = true; G.C.BotOn = true; Paused = 0; Sess = Fresh(); xp0 = TotalXp(G); resting = false; stuckT = 0;
            Set("Bắt đầu"); G.Log("Bật auto.", "bot");
        }
        public void Stop() { On = false; G.C.BotOn = false; G.PickQ = 0; G.Stop(); Set("Đang tắt"); G.Log("Tắt auto.", "bot"); }
        /// <summary>Người chơi vừa điều khiển tay: nhường quyền vài giây rồi làm tiếp</summary>
        public void Yield(double sec = 4) { if (On) { Paused = sec; Set("Nhường tay lái"); } }
        public void ResetSession() { Sess = Fresh(); xp0 = TotalXp(G); }
        public PerHourR PerHour() { double h = Math.Max(Sess.T, 1) / 3600; return new PerHourR { Xp = Sess.Xp / h, Money = Sess.Money / h, Kills = Sess.Kills / h }; }

        public void OnEvent(GameEvent e)
        {
            if (!On) return; var s = Sess;
            if (e.T == "kill") s.Kills++;
            if (e is DeathEvent de)
            {
                s.Deaths++; deathsAt.Add(G.C.Clock); var ban = new BanT { Pow = Chars.CharPower(G.C) * 1.1, At = G.C.Clock + 1500 };
                if (G.Map.Def.Boss != null && de.By == World.MOBS[G.Map.Def.Boss.Mob].Name) bossBan[G.Map.Def.Boss.Mob] = ban;
                if (G.Qobjs.Exists(o => o.Kind == "elite" && o.Name == de.By)) bossBan[de.By] = ban;
            }
            if (e is LootEvent le)
            {
                if (le.Kind == "item") { s.Items++; s.Best[(int)le.Q]++; }
                if (le.Kind == "money") s.Money += le.N ?? 0;
            }
            if (e.T == "level") Caution = Math.Max(0, Caution - 1);
            if (e.T == "rebirth") xp0 = TotalXp(G) - Sess.Xp;
            if (e.T == "map") { visited.Clear(); roamCamp = -1; skipDrop.Clear(); mobBan.Clear(); }
        }
        void Set(string s) { Status = s; }

        public void Tick(double dt)
        {
            if (!On) return; var g = G;
            Sess.T += dt; g.C.Stat.BotTime += dt; Sess.Xp = TotalXp(g) - xp0;
            if (Paused > 0) { Paused -= dt; return; }
            acc += dt; if (acc < 0.1) return; double d = acc; acc = 0; kiteT -= d; Think(d);
        }

        void Think(double dt)
        {
            var g = G; var c = g.C; var p = g.Player; var f = Cfg; g.PickQ = f.PickQ;
            if (g.Dead) { OnDead(dt); return; }
            deadT = 0;
            if (p.Hp / p.St.HpMax < f.HpAt) g.UsePot("hp");
            if (p.Mp / p.St.MpMax < f.MpAt) g.UsePot("mp");
            if (g.Channel != null) { Set("Thần hành tới " + World.MAP[g.Channel.Map].Name); return; }
            if (Skills.NeedBranch(c.Sect, c.Branch)) g.ChooseBranch(PickBranch(c.Sect));
            Grow();
            if (c.Sect == "tanthu" && c.Lvl >= Skills.SECT_JOIN_LVL && string.IsNullOrEmpty(f.AutoSect) && !sectHint) { sectHint = true; g.Log("Đủ cấp bái sư. Gặp Sứ giả Tịch Phong trong trấn để chọn môn phái, hoặc chọn phái tự nhập trong Chỉnh auto.", "bot"); }
            if (g.Town) { DoTown(); return; }
            DoField(dt);
        }

        void OnDead(double dt)
        {
            var g = G; deadT += dt; Set("Trọng thương, chờ hồi sinh"); if (deadT < 2.5) return;
            deathsAt = deathsAt.FindAll(t => g.C.Clock - t < 420);
            if (deathsAt.Count >= 2 && Caution < 6) { Caution += 2; deathsAt = new List<double>(); g.Log("Chết liên tiếp, auto chuyển sang bãi dễ hơn.", "bot"); }
            g.Revive(Cfg.ReviveHere); deadT = 0; resting = false;
        }

        /// <summary>Nhánh auto chọn: nhánh đặt trong cấu hình nếu phái có nhánh đó, không thì nhánh đầu</summary>
        string PickBranch(string sect) { var b = Cfg.AutoBranch; return Skills.Branch(sect, b) != null ? b : Skills.BranchesOf(sect).Find(_ => true)?.Id; }

        /* ---------- Phát triển nhân vật ---------- */
        void Grow()
        {
            var g = G; var c = g.C; var f = Cfg;
            if (f.Attr && c.AttrPts > 0)
            {
                // Cộng theo tỉ lệ gợi ý của nhánh (hoặc phái), phần lẻ dồn vào tiềm năng chính
                var r = Skills.RatioOf(c.Sect, c.Branch); var ks = r.Keys(); double sum = 0; foreach (var k in ks) sum += r[k];
                while (c.AttrPts >= sum) foreach (var k in ks) g.AddAttr(k, r[k]);
                if (c.AttrPts > 0) g.AddAttr(Skills.MainOf(c.Sect, c.Branch), c.AttrPts);
            }
            if (f.SkillUp && !string.IsNullOrEmpty(c.Branch)) SkillUpNew();
            else if (f.SkillUp && c.SkillPts > 0)
            {
                // Mở chiêu mới trước, sau đó tâm pháp, chiêu chính, rồi tới các chiêu còn lại
                var ss = Skills.SectSkills(c.Sect);
                var order = ss.FindAll(s => !(c.Skills[s.Id] != 0));
                order.AddRange(new[] { At(ss, 5), At(ss, 0), At(ss, 4), At(ss, 3), At(ss, 1), At(ss, 2) });
                order = order.FindAll(s => s != null);
                foreach (var s in order) if (g.CanLearn(s.Id)) { g.Learn(s.Id); break; }
            }
            if (c.Bag.Count == 0) return;
            // Chỉ so đồ lại khi túi hoặc chỉ số đổi (g.rev tăng), không làm mỗi nhịp
            if (f.AutoEquip && g.Rev != equipRev)
            {
                equipRev = g.Rev;
                double now = Chars.CharPower(c); Item best = null; double bp = now + 1;
                foreach (var it in c.Bag)
                {
                    // So ở cùng mức cường hóa để không bỏ phí món tốt hơn mà chưa +
                    if (!Chars.CanEquip(c, it)) continue;
                    double w = Chars.PowerWith(c, it); if (w > bp) { bp = w; best = it; }
                }
                if (best != null) { g.Equip(best); g.Log("Mặc " + Items.ItemName(best) + " (" + Items.Q_NAME[(int)best.Q] + "), lực chiến " + Js.Num(now) + " lên " + Js.Num(Chars.CharPower(c)) + ".", "bot"); return; }
            }
            if (f.BreakQ > f.SellQ) { var it = c.Bag.Find(i => i.Q <= f.BreakQ && i.Q > f.SellQ); if (it != null) { g.Dismantle(it); return; } }
            if (c.Bag.Count >= Chars.BAG_MAX - 4 && f.BreakQ >= 0)
            {
                var l = c.Bag.FindAll(i => i.Q == 3); Js.Sort(l, (a, b) => a.Lvl - b.Lvl); var it = At(l, 0); if (it != null) g.Dismantle(it);
            }
        }

        /* ---------- Chọn mục tiêu dài hạn ---------- */
        double MaxLvl() => G.C.Lvl + Cfg.LvlOver - Caution;
        bool BossOk(string mob, double lvl)
        {
            var c = G.C; bossBan.TryGetValue(mob, out var b); if (c.Lvl < lvl - 1 + (c.Lvl < World.LEVEL_MAX ? Math.Min(2, Caution) : 0)) return false;
            return b == null || c.Clock > b.At || Chars.CharPower(c) >= b.Pow; // thua boss rồi thì đợi mạnh hơn 10% hoặc 25 phút sau mới thử lại
        }
        /// <summary>Nhiệm vụ đang làm, chính tuyến trước</summary>
        List<string> Active()
        {
            var ks = G.C.Quests.Keys();
            Js.Sort(ks, (a, b) => (Quests.QUEST[a].Line == "main" ? 0 : 1) - (Quests.QUEST[b].Line == "main" ? 0 : 1));
            return ks;
        }
        /// <summary>Bước nhiệm vụ làm được ngoài bãi; bước chưa đủ sức (boss, bãi quá cấp) thì bỏ qua, để truy nã hoặc luyện công trước</summary>
        Goal QuestGoal()
        {
            var g = G;
            foreach (var id in Active())
            {
                var s = g.Qstep(id); if (s == null || string.IsNullOrEmpty(s.Map)) continue; var m = World.MAP[s.Map]; string label = Quests.QUEST[id].Name + ": " + Quests.StepLabel(s);
                Func<string, bool> camps = mob => m.Camps.Exists(x => x.Mob == mob && x.Lvl <= MaxLvl() + 1);
                if (s.Kind == "kill" || s.Kind == "collect")
                {
                    if (World.MOBS[s.Mob].Boss == true) { if (BossOk(s.Mob, m.Boss.Lvl)) return new Goal { Map = s.Map, Mob = s.Mob, Boss = true, Label = label }; continue; }
                    if (camps(s.Mob)) return new Goal { Map = s.Map, Mob = s.Mob, Label = label }; continue;
                }
                if ((s.Kind == "defend" || s.Kind == "elite") && !camps(s.Mob)) continue;
                // Thủ lĩnh: thua rồi thì đợi mạnh hơn hoặc 25 phút sau mới thử lại, như boss
                if (s.Kind == "elite" && !BossOk(s.Obj, (m.Camps.Find(x => x.Mob == s.Mob)?.Lvl ?? 0) + 1)) continue;
                if (s.Near == "boss" && m.Boss != null && !BossOk(m.Boss.Mob, m.Boss.Lvl)) continue;
                var o = g.Map.Def.Id == s.Map ? g.Qobjs.Find(x => x.Quest == id) : null;
                return new Goal { Map = s.Map, Pt = o != null ? new Pt(o.X, o.Y) : null, Label = label };
            }
            return null;
        }
        Goal GoalOf()
        {
            var g = G; var c = g.C; var f = Cfg; var q = QuestGoal(); if (q != null) return q;
            if (c.Bounty.On && c.Bounty.N < c.Bounty.Need && World.MAP[c.Bounty.Map].Camps.Exists(x => x.Mob == c.Bounty.Mob && x.Lvl <= MaxLvl() + 1)) return new Goal { Map = c.Bounty.Map, Mob = c.Bounty.Mob, Label = "Truy nã " + World.MOBS[c.Bounty.Mob].Name };
            if (!string.IsNullOrEmpty(f.Map) && g.CanTravel(f.Map)) return new Goal { Map = f.Map, Label = "Luyện công ở " + World.MAP[f.Map].Name };
            MapDef m = null;
            for (int i = World.MAPS.Count - 1; i >= 0; i--) { var x = World.MAPS[i]; if (x.Town != true && x.Camps[0].Lvl <= MaxLvl() && g.CanTravel(x.Id)) { m = x; break; } }
            if (m == null) m = World.MAPS[1];
            return new Goal { Map = m.Id, Label = "Luyện công ở " + m.Name };
        }
        /// <summary>Việc nhiệm vụ cần làm trong trấn: trả, gặp người, nhận mới; null khi không có</summary>
        TownTask TownQuest()
        {
            var g = G;
            foreach (var id in Active()) if (g.QuestReady(id)) return new TownTask { Npc = Quests.QUEST[id].Giver, Label = "Trả nhiệm vụ " + Quests.QUEST[id].Name, Act = () => g.TurnIn(id) };
            foreach (var id in Active()) { var s = g.Qstep(id); if (s?.Kind == "talk") { var n = s.Npc; return new TownTask { Npc = n, Label = "Gặp " + Quests.NpcName(n), Act = () => g.Talk(n) }; } }
            var q = Quests.QUESTS.Find(x => g.CanAccept(x.Id)); if (q != null) return new TownTask { Npc = q.Giver, Label = "Nhận nhiệm vụ " + q.Name, Act = () => g.AcceptQuest(q.Id) };
            return null;
        }

        /**
         * Phẩm cấp thuốc auto mua theo sinh lực, nội lực tối đa và tiền: bậc phần trăm cao hơn chỉ mua khi một lần mua đủ số bình
         * tốn không quá 10% tiền đang có. Số bình đang có chỉ đếm bình còn đáng dùng (potUseful).
         */
        PotPlanR PotPlan()
        {
            var c = G.C; var st = G.Player.St; double budget = (c.Money * 0.1) / Math.Max(1, Cfg.PotBuy); int th = Economy.PotTierFor("hp", st.HpMax, budget), tm = Economy.PotTierFor("mp", st.MpMax, budget);
            Func<string, double, double> have = (k, max) => { IReadOnlyList<double> row = c.Pots[k]; double n = 0; for (int t = 0; t < row.Count; t++) n += Economy.PotUseful(k, t, max) ? row[t] : 0; return n; };
            return new PotPlanR { Th = th, Tm = tm, PrH = Economy.POTS["hp"][th].Price, PrM = Economy.POTS["mp"][tm].Price, HaveH = have("hp", st.HpMax), HaveM = have("mp", st.MpMax) };
        }
        string WhyTown()
        {
            var g = G; var c = g.C; var f = Cfg; var q = PotPlan();
            if (!string.IsNullOrEmpty(f.AutoSect) && g.CanJoin(f.AutoSect)) return "bái sư";
            if (q.HaveH <= f.PotMin && c.Money >= q.PrH * 8) return "hết " + Economy.POTS["hp"][q.Th].Name;
            if (q.HaveM <= 0 && f.MpAt > 0 && c.Money >= q.PrM * 12) return "hết " + Economy.POTS["mp"][q.Tm].Name;
            if (c.Bag.Count >= Chars.BAG_MAX - 1 && c.Bag.Exists(i => i.Q <= f.SellQ)) return "đầy túi";
            if (f.RepairAt > 0 && c.Equip.Values().Exists(i => i != null && i.Dur < i.DurMax * f.RepairAt && Items.RepairCost(i) <= c.Money)) return "sửa đồ";
            var tq = TownQuest(); if (tq != null) return tq.Label.Substring(0, 1).ToLowerInvariant() + tq.Label.Substring(1);
            if (c.Bounty.On && c.Bounty.N >= c.Bounty.Need) return "trả truy nã";
            if (!c.Bounty.On && c.Lvl >= 5 && QuestGoal() == null) return "nhận truy nã";
            return "";
        }

        /* ---------- Trong trấn ---------- */
        void DoTown()
        {
            var g = G; var c = g.C; var f = Cfg; var q = PotPlan(); double pr = q.PrH;
            Action<string, string, Action> at = (who, label, act) =>
            {
                var id = World.NPCS.Find(n => n.Role == who)?.Id ?? who; Set(label); if (g.NearNpc(id)) { act(); return; }
                if (g.NpcGoal == null) g.GoNpc(id);
            };
            // Đủ cấp và đã chọn phái tự nhập thì đi bái sư trước mọi việc khác
            if (!string.IsNullOrEmpty(f.AutoSect) && g.CanJoin(f.AutoSect)) { at("sect", "Bái sư nhập môn", () => g.JoinSect(f.AutoSect, Skills.BranchesOf(f.AutoSect).Count > 0 ? PickBranch(f.AutoSect) : null)); return; }
            var tq = TownQuest(); if (tq != null) { at(tq.Npc, tq.Label, tq.Act); return; }
            if (c.Lvl >= 5)
            {
                if (c.Bounty.On && c.Bounty.N >= c.Bounty.Need) { at("bounty", "Trả truy nã", () => g.TurnInBounty()); return; }
                if (!c.Bounty.On && QuestGoal() == null) { at("bounty", "Nhận truy nã", () => g.AcceptBounty()); return; }
            }
            var junk = c.Bag.FindAll(i => i.Q <= f.SellQ);
            if (junk.Count > 0)
            {
                at("merchant", "Bán đồ thừa", () => { double s = 0; double g0 = c.Money; foreach (var i in junk) { g.Sell(i); s++; } Sess.Money += c.Money - g0; g.Log("Bán " + Js.Num(s) + " món, được " + Js.Num(c.Money - g0) + " bạc.", "bot"); });
                return;
            }
            // Đã về trấn thì sửa luôn mọi món đã mòn mà đủ tiền sửa
            if (f.RepairAt > 0 && c.Equip.Values().Exists(i => i != null && i.Dur < i.DurMax * 0.95 && Items.RepairCost(i) <= c.Money))
            {
                at("smith", "Sửa đồ", () => { double m0 = c.Money; double n = g.RepairAll(); if (n != 0) g.Log("Sửa " + Js.Num(n) + " món, hết " + Js.Num(m0 - c.Money) + " đồng.", "bot"); });
                return;
            }
            // Mua khi thiếu một trong hai loại; whyTown về trấn vì hết thuốc nội lực thì ở đây cũng phải mua, không thì chạy qua lại mãi
            double wantH = f.PotBuy - q.HaveH, wantM = Math.Ceiling(f.PotBuy * 0.6) - q.HaveM;
            bool needH = wantH > f.PotBuy * 0.3 && c.Money >= pr * 3, needM = f.MpAt > 0 && q.HaveM <= 0 && c.Money >= q.PrM * 3;
            if (needH || needM) { at("doctor", "Mua thuốc", () => { if (needH) g.BuyPot("hp", wantH, q.Th); if (f.MpAt > 0) g.BuyPot("mp", Math.Max(0, wantM), q.Tm); }); return; }
            if (f.EnhanceTo > 0)
            {
                var list = c.Equip.Values().FindAll(i => i != null && i.Plus < f.EnhanceTo);
                Js.Sort(list, (a, b) => { double d = a.Plus - b.Plus; return d != 0 && !double.IsNaN(d) ? d : (a.Slot == "weapon" ? -1 : 1); });
                var it = list.Find(i => { var e = Items.EnhanceCost(i); return c.Iron >= e.Iron && c.Money - e.Money > pr * 25; });
                if (it != null) { at("smith", "Cường hóa " + Items.ItemName(it), () => g.Enhance(it)); return; }
            }
            var go = GoalOf(); Set("Lên đường: " + go.Label); if (!g.Travel(go.Map)) g.Travel(World.MAPS[1].Id);
        }

        /* ---------- Ngoài bãi ---------- */
        List<Actor> Attackers() { var g = G; var p = g.Player; return g.Mobs.FindAll(m => m.Hp > 0 && m.Target != 0 && m.Returning != true && Dist(m.X, m.Y, p.X, p.Y) < 10); }
        void DoField(double dt)
        {
            var g = G; var c = g.C; var p = g.Player; var f = Cfg; var go = GoalOf(); var at = Attackers();
            if (CheckStuck(dt)) return;
            if (f.Dodge && Dodge()) return;
            // Về thành hoặc đổi bãi khi đã rảnh tay
            if (at.Count == 0 || (Chars.PotTotal(c, "hp") == 0 && p.Hp < p.St.HpMax * 0.35))
            {
                var why = WhyTown(); if (why != "") { if (why != townWhy) g.Log("Về trấn: " + why + ".", "bot"); townWhy = why; Set("Về trấn: " + why); g.Travel("lacha"); return; }
                townWhy = "";
                if (g.Map.Def.Id != go.Map) { Set("Đổi bãi: " + go.Label); g.Travel(go.Map); return; }
            }
            if (Loot(dt, at.Count)) return;
            if (at.Count == 0)
            {
                double low = p.Hp / p.St.HpMax; if (!resting && (low < 0.35 || (Chars.PotTotal(c, "hp") == 0 && low < 0.6) || (Chars.PotTotal(c, "mp") == 0 && p.Mp < p.St.MpMax * 0.15))) resting = true;
                if (resting) { if (low > 0.9 && p.Mp > p.St.MpMax * 0.6) resting = false; else { g.Stop(); Set("Ngồi vận công hồi phục"); return; } }
            }
            else resting = false;
            if (Flee(go, at)) return;
            var t = PickTarget(go, at);
            if (t != null && t.Id != chaseId) { chaseId = t.Id; chaseT = 0; }
            else if (t != null && t.Target == 0) { chaseT += dt; if (chaseT > 14) { mobBan[t.Id] = g.C.Clock + 30; g.Stop(); return; } }
            if (t != null) { Set("Đánh " + t.Name + " cấp " + Js.Num(t.Lvl)); roamCamp = -1; if (!CheckNoDamage(t, dt)) Fight(t, at); return; }
            Roam(go);
        }

        /// <summary>Lỡ chạm boss chưa đủ sức đánh thì chạy khỏi lãnh địa của nó</summary>
        bool Flee(Goal go, List<Actor> at)
        {
            var g = G; var p = g.Player; var b = at.Find(m => m.Def.Boss == true && !Allowed(m, go)); if (b == null || p.State == "cast") return false;
            if (b.Hp < b.St.HpMax * 0.25 && p.Hp > p.St.HpMax * 0.5) return false;
            var pts = new List<Pt> { new Pt(g.Map.Entry.X, g.Map.Entry.Y) };
            foreach (var cp in g.Map.Camps) pts.Add(new Pt(cp.X, cp.Y));
            var cand = pts.FindAll(c => Dist(c.X, c.Y, b.Home.X, b.Home.Y) > 14);
            Js.Sort(cand, (a, c) => Dist(a.X, a.Y, p.X, p.Y) - Dist(c.X, c.Y, p.X, p.Y));
            var far = At(cand, 0) ?? new Pt(g.Map.Entry.X, g.Map.Entry.Y);
            Set("Tránh " + b.Name); if (g.Order != null || p.Path.Count == 0) g.MoveTo(far.X, far.Y); return true;
        }

        bool CheckStuck(double dt)
        {
            var g = G; var p = g.Player; bool want = p.Path.Count > 0 || g.Order != null;
            if (!want || p.State == "cast" || Dist(p.X, p.Y, lastPos.X, lastPos.Y) > 0.25) { lastPos = new Pt(p.X, p.Y); stuckT = 0; return false; }
            if (g.CombatT < 1) { stuckT = 0; return false; }
            stuckT += dt; if (stuckT < 3) return false; stuckT = 0;
            // Hướng thoát tính từ đồng hồ game, không dùng Math.random, để sim tất định
            g.Log("Bị kẹt, tìm đường khác.", "bot"); double a = (g.C.Clock * 7.13) % 6.28; g.MoveTo(p.X + JsMath.Cos(a) * 4, p.Y + JsMath.Sin(a) * 4); roamCamp = -1; Paused = 0.8; return true;
        }
        bool Dodge()
        {
            var g = G; var p = g.Player;
            foreach (var z in g.Zones)
            {
                if (z.Friendly || z.T < -1.4) continue; double dx = p.X - z.X, dy = p.Y - z.Y, d = JsMath.Hypot(dx, dy); if (d > z.R + 0.15) continue;
                double a0 = d > 0.1 ? JsMath.Atan2(dy, dx) : p.Dir + Math.PI;
                foreach (var o in new[] { 0, 0.5, -0.5, 1, -1, 1.6, -1.6 })
                {
                    double x = z.X + JsMath.Cos(a0 + o) * (z.R + 0.7), y = z.Y + JsMath.Sin(a0 + o) * (z.R + 0.7);
                    if (PathFind.Blocked(g.Map, x, y) || g.Zones.Exists(q => q != z && !q.Friendly && Dist(q.X, q.Y, x, y) < q.R)) continue;
                    g.MoveTo(x, y); Set("Né chiêu"); return true;
                }
            }
            return false;
        }
        bool Loot(double dt, int busy)
        {
            var g = G; var p = g.Player; var f = Cfg; bool full = g.C.Bag.Count >= Chars.BAG_MAX; double b = busy != 0 ? 2.2 : 10; Drop best = null;
            foreach (var d in g.Drops)
            {
                if (skipDrop.Contains(d.Id)) continue; if (d.Item != null && (full || d.Item.Q < f.PickQ)) continue; if (d.Item == null && !f.PickGold) continue;
                double k = Dist(d.X, d.Y, p.X, p.Y); if (k < b) { b = k; best = d; }
            }
            if (best == null) return false;
            if (lootId != best.Id) { lootId = best.Id; lootT = 0; } else if ((lootT += dt) > 6) { skipDrop.Add(best.Id); return false; }
            Set("Nhặt đồ"); if (g.Order != null || p.Path.Count == 0) g.MoveTo(best.X, best.Y); return true;
        }

        bool Allowed(Actor m, Goal go)
        {
            var f = Cfg;
            if (m.Returning == true || m.Hp <= 0) return false;
            if (m.Def.Boss == true) return (go.Boss && go.Mob == m.Def.Id) || (f.Boss && BossOk(m.Def.Id, m.Lvl));
            if (m.Elite == true && !f.Elite) return false;
            if (m.Elite == true && m.Lvl > G.C.Lvl + 1 - Caution) return false;
            if (!string.IsNullOrEmpty(go.Mob) && !go.Boss && m.Def.Id != go.Mob) return false;
            return m.Lvl <= MaxLvl() + (!string.IsNullOrEmpty(go.Mob) ? 1 : 0);
        }
        Actor PickTarget(Goal go, List<Actor> at)
        {
            var g = G; var p = g.Player; var f = Cfg; var cur = g.Order != null ? g.Mobs.Find(m => m.Id == g.Order.Target && m.Hp > 0 && m.Returning != true) : null;
            Func<Actor, double> d = m => Dist(m.X, m.Y, p.X, p.Y);
            if (at.Count > 0 && at.Count < f.Pull && p.Hp > p.St.HpMax * 0.65 && !at.Exists(m => m.Def.Boss == true || m.Elite == true))
            {
                var mores = g.Mobs.FindAll(m => m.Target == 0 && Allowed(m, go) && m.Def.Boss != true && m.Elite != true && d(m) < 5.5);
                Js.Sort(mores, (a, b) => d(a) - d(b)); var more = At(mores, 0); if (more != null) return more;
            }
            if (cur != null && cur.Target != 0) return cur;
            if (at.Count > 0) { Js.Sort(at, (a, b) => d(a) - d(b)); return at[0]; }
            // Đang đi tới vật nhiệm vụ: chỉ đánh quái đang đánh mình, không rẽ đi tìm quái khác
            if (go.Pt != null) return null;
            if (cur != null && d(cur) < 24 && !Banned(cur)) return cur;
            double bb = 11; Actor r = null;
            foreach (var m in g.Mobs)
            {
                if (!Allowed(m, go) || Banned(m)) continue;
                double k = d(m) - (m.Def.Boss == true ? 20 : 0); if (k < bb && (d(m) < 11 || m.Def.Boss == true)) { bb = k; r = m; }
            }
            // Gần theo đường chim bay nhưng phải vòng xa thì bỏ qua, để lúc khác tới bãi đó rồi đánh
            if (r != null && r.Def.Boss != true && !PathFind.ClearLine(g.Map, new Pt(p.X, p.Y), new Pt(r.X, r.Y)))
            {
                double l = 0; Pt q = new Pt(p.X, p.Y); foreach (var s in PathFind.FindPath(g.Map, new Pt(p.X, p.Y), new Pt(r.X, r.Y))) { l += Dist(s.X, s.Y, q.X, q.Y); q = s; }
                if (l == 0 || l > 17) { mobBan[r.Id] = g.C.Clock + 8; return null; }
            }
            return r;
        }
        bool Banned(Actor m) { if (!mobBan.TryGet(m.Id, out var t)) return false; if (t < G.C.Clock) { mobBan.Delete(m.Id); return false; } return true; }

        /// <summary>
        /// Học và lên cấp chiêu kiểu mới (tạm, chỉnh ở vòng cân bằng): học mọi chiêu vừa mở (miễn phí); lên cấp chiêu đang thấp nhất,
        /// chiêu chủ động trước bị động, khi đủ kinh nghiệm và tiền tốn không quá 30% số đang có. Mỗi lần gọi làm một việc.
        /// </summary>
        void SkillUpNew()
        {
            var g = G; var c = g.C; SkillDef best = null; double bs = 1e9;
            foreach (var s in g.MySkills)
            {
                if (g.LearnWhy(s.Id) != null) continue;
                double lv = c.Skills[s.Id]; if (lv == 0) { g.Learn(s.Id); return; }
                if (g.LearnCost(s.Id).Money > c.Money * 0.3) continue;
                double sc = lv * 10 + (s.Kind == "passive" ? 5 : 0); if (sc < bs) { bs = sc; best = s; }
            }
            if (best != null) g.Learn(best.Id);
        }

        /* ---------- Đánh ---------- */
        void Fight(Actor t, List<Actor> at)
        {
            var g = G; var p = g.Player; var f = Cfg; if (g.Queued != null || (p.State == "cast" && p.StateT < p.CastDur * 0.5)) return;
            if (!string.IsNullOrEmpty(g.C.Branch)) { FightNew(t, at); return; }
            var ss = Skills.SectSkills(g.C.Sect); double d = Dist(t.X, t.Y, p.X, p.Y);
            Func<double, double, double, int> near = (x, y, r) => g.Mobs.FindAll(m => m.Hp > 0 && m.Returning != true && Dist(m.X, m.Y, x, y) < r + m.R).Count;
            var melee = at.FindAll(m => string.IsNullOrEmpty(m.Def.Proj) && Dist(m.X, m.Y, p.X, p.Y) < 1.7);
            if (f.Kite && Skills.SECTS[g.C.Sect].Range > RANGED && melee.Count > 0 && kiteT <= 0 && p.Hp < p.St.HpMax * 0.6 && g.Pets.Count == 0)
            {
                var m = melee[0]; double a = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
                foreach (var o in new[] { 0, 0.7, -0.7, 1.3, -1.3 }) { double x = p.X + JsMath.Cos(a + o) * 3, y = p.Y + JsMath.Sin(a + o) * 3; if (!PathFind.Blocked(g.Map, x, y)) { g.MoveTo(x, y); kiteT = 3.2; return; } }
            }
            if (kiteT > 2.5) return;
            double pa = Skills.SECTS[g.C.Sect].Dmg == "noi" ? g.Player.St.Matk : g.Player.St.Patk; bool big = t.Def.Boss == true || t.Elite == true, tough = t.Hp > pa * 2.2;
            Func<string, bool> ok = id => !(f.Skills.TryGet(id, out var sk) && sk == false) && g.CanCast(id) == "ok";
            foreach (var i in new[] { 2, 1, 4, 3 }) // hộ thể, rồi các chiêu diện rộng
            {
                var s = At(ss, i); if (s == null || !ok(s.Id)) continue;
                if (s.Kind == "buff") { if ((at.Count > 0 || d < 6) && !p.Buffs.Exists(b => b.Id == s.Id)) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "summon") { if (g.Pets.Count == 0 && d < 8) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "heal") { if (p.Hp < p.St.HpMax * 0.72) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "nova") { int n = near(p.X, p.Y, s.Radius); if (n >= 2 || (n >= 1 && (big || tough))) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "bolt") { if (near(t.X, t.Y, 2) >= 2 || big || tough) { g.Attack(t.Id, s.Id); return; } continue; }
                if (near(t.X, t.Y, s.Radius) >= 2 || big || tough) { g.Attack(t.Id, s.Id); return; }
            }
            if (g.Order == null || g.Order.Target != t.Id) g.Attack(t.Id, ss[0].Id);
        }

        /// <summary>
        /// Đánh bằng bộ chiêu của nhánh (tạm, thay bằng auto đọc nhãn ở vòng auto của từng nhánh): duyệt chiêu chủ động từ chiêu mở
        /// muộn nhất về sớm nhất, luật theo kiểu chiêu như bộ cũ; lướt không gây sát thương (dịch chuyển) để dành chạy thoát.
        /// </summary>
        void FightNew(Actor t, List<Actor> at)
        {
            var g = G; var p = g.Player; var f = Cfg; var ss = g.MySkills; double d = Dist(t.X, t.Y, p.X, p.Y);
            Func<double, double, double, int> near = (x, y, r) => g.Mobs.FindAll(m => m.Hp > 0 && m.Returning != true && Dist(m.X, m.Y, x, y) < r + m.R).Count;
            var melee = at.FindAll(m => string.IsNullOrEmpty(m.Def.Proj) && Dist(m.X, m.Y, p.X, p.Y) < 1.7);
            if (f.Kite && Skills.RangeOf(g.C.Sect, g.C.Branch) > RANGED && melee.Count > 0 && kiteT <= 0 && p.Hp < p.St.HpMax * 0.6 && g.Pets.Count == 0)
            {
                var m = melee[0]; double a = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
                foreach (var o in new[] { 0, 0.7, -0.7, 1.3, -1.3 }) { double x = p.X + JsMath.Cos(a + o) * 3, y = p.Y + JsMath.Sin(a + o) * 3; if (!PathFind.Blocked(g.Map, x, y)) { g.MoveTo(x, y); kiteT = 3.2; return; } }
            }
            if (kiteT > 2.5) return;
            double pa = Skills.DmgOf(g.C.Sect, g.C.Branch) == "noi" ? p.St.Matk : p.St.Patk; bool big = t.Def.Boss == true || t.Elite == true, tough = t.Hp > pa * 2.2;
            for (int i = ss.Count - 1; i >= 1; i--)
            {
                var s0 = ss[i]; if (s0.Kind == "passive" || (f.Skills.TryGet(s0.Id, out var on) && on == false) || g.CanCast(s0.Id) != "ok") continue;
                var s = Skills.At(s0, g.SkillLv(s0.Id));
                if (s.Kind == "buff") { if ((at.Count > 0 || d < 6) && !p.Buffs.Exists(b => b.Id == s.Id)) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "dash" && s.Coef <= 0) continue;
                if (s.Kind == "nova") { int n = near(p.X, p.Y, s.Radius); if (n >= 2 || (n >= 1 && (big || tough))) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "bolt") { if (near(t.X, t.Y, 2) >= 2 || big || tough) { g.Attack(t.Id, s.Id); return; } continue; }
                if (near(t.X, t.Y, s.Radius) >= 2 || big || tough) { g.Attack(t.Id, s.Id); return; }
            }
            if (g.Order == null || g.Order.Target != t.Id) g.Attack(t.Id, ss[0].Id);
        }

        /// <summary>Đánh mãi không mất máu (bị vách che góc) thì áp sát rồi đánh lại</summary>
        bool CheckNoDamage(Actor t, double dt)
        {
            var g = G; if (Math.Abs(t.Hp - hitHp) > 0.5 || g.Player.State != "cast") { if (g.Player.State == "cast") hitT = 0; hitHp = t.Hp; return false; }
            if ((hitT += dt) < 4) return false; hitT = 0; g.MoveTo(t.X, t.Y); Paused = 1; return true;
        }

        void Roam(Goal go)
        {
            var g = G; var p = g.Player; var f = Cfg; var m = g.Map;
            if (go.Pt != null) { Set(go.Label); if (p.Path.Count == 0 && Dist(go.Pt.X, go.Pt.Y, p.X, p.Y) > 0.8) g.MoveTo(go.Pt.X, go.Pt.Y); return; }
            var b = m.Def.Boss;
            if (b != null && m.Boss != null && g.BossReadyIn(b.Mob) <= 0 && ((go.Boss && go.Mob == b.Mob) || (f.Boss && BossOk(b.Mob, b.Lvl)))) { Set("Tìm " + World.MOBS[b.Mob].Name); if (p.Path.Count == 0) g.MoveTo(m.Boss.X, m.Boss.Y); return; }
            if (roamCamp >= 0 && p.Path.Count > 0) { Set("Tới bãi " + World.MOBS[m.Camps[roamCamp].Mob].Name); return; }
            if (roamCamp >= 0) visited[roamCamp] = g.C.Clock;
            double mx = MaxLvl() + (!string.IsNullOrEmpty(go.Mob) && !go.Boss ? 1 : 0); int best = -1; double bs = -1e9; bool danger = b != null && m.Boss != null && g.BossReadyIn(b.Mob) <= 0 && !BossOk(b.Mob, b.Lvl);
            for (int i = 0; i < m.Camps.Count; i++)
            {
                var cp = m.Camps[i];
                if (!string.IsNullOrEmpty(go.Mob) && !go.Boss && cp.Mob != go.Mob) continue; if (cp.Lvl > mx) continue;
                if (danger && Dist(cp.X, cp.Y, m.Boss.X, m.Boss.Y) < 7) continue;
                double vis = visited.TryGetValue(i, out var vt) ? vt : -999;
                int ci = i;
                double s = cp.Lvl * 2.2 - Dist(cp.X, cp.Y, p.X, p.Y) * 0.35 - (g.C.Clock - vis < 25 ? 40 : 0) + (g.Mobs.Exists(q => q.Camp == ci && q.Hp > 0) ? 0 : -60);
                if (s > bs) { bs = s; best = i; }
            }
            if (best < 0) best = 0;
            roamCamp = best; var cpb = m.Camps[best]; Set("Tới bãi " + World.MOBS[cpb.Mob].Name); g.MoveTo(cpb.X, cpb.Y);
        }
    }
}
