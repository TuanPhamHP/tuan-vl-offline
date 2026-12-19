// Port của src/sim/game.ts, phần lệnh công khai (người chơi và bot dùng chung) và thử võ công.
using System;
using System.Collections.Generic;
using System.Reflection;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ================= Lệnh: người chơi và bot dùng chung ================= */
        public bool MoveTo(double x, double y)
        {
            if (Dead) return false; Order = null; Channel = null; NpcGoal = null;
            var path = PathFind.FindPath(Map, new Pt(Player.X, Player.Y), new Pt(x, y)); Player.Path = path; return path.Count > 0;
        }
        static readonly double[] NUDGE_K = { 0.9, 0.5 };
        static double JsSign(double x) => double.IsNaN(x) ? double.NaN : x > 0 ? 1 : x < 0 ? -1 : x;
        /** Đi thẳng theo hướng (WASD) */
        public void Nudge(double dx, double dy)
        {
            var p = Player; if (Dead) return; Order = null; Channel = null; NpcGoal = null; double l = JsMath.Hypot(dx, dy); if (!Tr(l)) return;
            foreach (var k in NUDGE_K) { var t = new Pt(p.X + dx / l * k, p.Y + dy / l * k); if (!Blocked(t.X, t.Y)) { p.Path = new List<Pt> { t }; return; } }
            var tx = new Pt(p.X + JsSign(dx) * 0.4, p.Y); var ty = new Pt(p.X, p.Y + JsSign(dy) * 0.4);
            if (Tr(dx) && !Blocked(tx.X, tx.Y)) p.Path = new List<Pt> { tx }; else if (Tr(dy) && !Blocked(ty.X, ty.Y)) p.Path = new List<Pt> { ty };
        }
        /** Tung chiêu quanh thân (nova, buff, hồi máu, triệu hồi). Đang dở đòn thì xếp hàng. */
        public void Use(string id) { if (Dead || CanCast(id) != "ok") return; Channel = null; if (Player.State == "cast") Queued = id; else Cast(id); }
        public void Stop() { Player.Path = new List<Pt>(); Order = null; Queued = null; NpcGoal = null; }
        /// <summary>Đánh một mục tiêu bằng chiêu skill (mặc định đòn thường); lặp lại thì sau đó đánh bằng main (mặc định đòn thường)</summary>
        public void Attack(double target, string skill = null, bool repeat = true, string main = null) { if (Dead) return; skill = skill ?? main ?? BasicId; if (skill == null) return; Channel = null; NpcGoal = null; Order = new Order { Target = target, Skill = skill, Repeat = repeat, Main = main }; }
        /// <summary>Đòn thường của bộ chiêu đang dùng; null khi phái có nhánh mà chưa chọn nhánh</summary>
        public string BasicId => Skills.Basic(C.Sect, C.Branch)?.Id;
        /// <summary>Bộ chiêu đang dùng (theo nhánh, hoặc bộ cũ của phái chưa làm lại); phần tử đầu là đòn thường</summary>
        public List<SkillDef> MySkills => Skills.Of(C.Sect, C.Branch);
        /// <summary>Chạy tới một NPC của thành đang đứng; NPC ở thành khác thì không làm gì (phải Thần hành tới thành đó trước)</summary>
        public void GoNpc(string id) { var n = NpcHere(id); if (n == null || Dead) return; MoveTo(n.X, n.Y); NpcGoal = id; }
        /// <summary>role: NpcDef.Role</summary>
        public bool Near(string role)
        {
            foreach (var n in World.NpcsOf(Map.Def.Id)) if (n.Role == role && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6) return true;
            return false;
        }
        public Actor NearestMob(double max = 9)
        {
            double b = max; Actor r = null;
            foreach (var m in Mobs) if (m.Hp > 0 && m.Returning != true) { double d = Dist(m.X, m.Y, Player.X, Player.Y) - (Tr(m.Target) ? 2 : 0); if (d < b) { b = d; r = m; } }
            return r;
        }

        /**
         * Uống thuốc. Không chỉ định phẩm cấp thì tự chọn bình nhỏ nhất đủ bù lượng đã mất (potPick).
         * Thường, Tốt hồi lượng cố định; từ Hiếm hồi theo phần trăm lượng tối đa và có thêm phần hồi dần, từ Cực phẩm giải trạng thái xấu, Tiên phẩm có tác dụng thêm (POTS trong economy.ts).
         */
        /// <summary>k: PotKind ('hp' | 'mp')</summary>
        public bool UsePot(string k, int? tier = null)
        {
            var c = C; var p = Player; bool hp = k == "hp"; if (Dead || (hp ? HpCd : MpCd) > 0) return false;
            double max = hp ? p.St.HpMax : p.St.MpMax, cur = hp ? p.Hp : p.Mp; if (cur >= max) return false;
            var row = c.Pots[k]; IReadOnlyList<double> ro = row;
            int t = tier.HasValue ? (tier.Value >= 0 && tier.Value < ro.Count && row[tier.Value] > 0 ? tier.Value : -1) : Economy.PotPick(ro, max - cur, k, max); if (t < 0) return false;
            var d = Economy.POTS[k][t]; var a = Economy.PotAmount(d, max); row[t]--;
            if (hp) { HpCd = HpCdMax = d.Cd; HealPlayer(a.Now); } else { MpCd = MpCdMax = d.Cd; p.Mp = Math.Min(max, p.Mp + a.Now); }
            if (d.Cleanse == true && p.Buffs.Exists(b => !b.Good)) p.Buffs = p.Buffs.FindAll(b => b.Good);
            if (Tr(a.Hot) || Tr(d.Dr) || Tr(d.Haste))
                AddBuff(p, new Buff { Id = "thuoc-" + k, Name = d.Name, T = Economy.POT_HOT, Dur = Economy.POT_HOT, Good = true, HpRegenP = hp ? a.Hot / Economy.POT_HOT / max : (double?)null, MpRegenP = hp ? (double?)null : a.Hot / Economy.POT_HOT / max, Dr = d.Dr, Haste = d.Haste, Color = hp ? "#ff7a6a" : "#7ab8ff" });
            Rev++; return true;
        }
        /** Thần hành tới mọi map, không giới hạn cấp (chủ dự án bỏ ngày 18/12/2026; bản web chỉ cho tới map có Min − 2 ≤ cấp). Bot vẫn tự chọn bãi theo cấp quái. */
        public bool CanTravel(string id) => id != null && World.MAP.Has(id);
        /** Phí thần hành: chỉ tính khi nhảy thẳng từ bãi này sang bãi khác */
        public double TravelFee(string id) => Town || World.IsTown(id) ? 0 : Economy.TRAVEL_FEE;
        public bool Travel(string id)
        {
            if (Dead || id == Map.Def.Id || !CanTravel(id)) return false;
            double fee = TravelFee(id); if (C.Money < fee) return false;
            C.Money -= fee; Stop(); Channel = new TravelChannel { Map = id, T = 2.2 }; Rev++; return true;
        }
        public void Revive(bool here)
        {
            if (!Dead) return; var c = C; double cost = ReviveCost();
            if (here && c.Money >= cost) { c.Money -= cost; var p = Player; p.State = "idle"; p.Hp = p.St.HpMax * 0.6; p.Mp = p.St.MpMax * 0.6; Rev++; return; }
            // Về thành gần nhất của map đang đứng (MapDef.Hub); đang ở thành thì hồi sinh ngay tại thành đó
            Player.Hp = 0; Enter(World.HubOf(Map.Def.Id)); Player.Hp = Player.St.HpMax;
        }
        /** Giá cố định, gấp đôi theo số lần chết trong ngày (GMT+7) */
        public double ReviveCost() => Economy.ReviveCost(C.Daily.Deaths);

        /** Đủ điều kiện trùng sinh: cấp, tiền, linh thạch thường, Lõi Luân Hồi. Xem docs/thiet-ke/vo-cong.md mục 3 */
        public bool CanRebirth() { var c = C; var k = Economy.RebirthCost(c.Rebirth); return c.Lvl >= Economy.REBIRTH_LEVEL && c.Money >= k.Money && c.LsT >= k.LsT && c.Mats["loiLuanHoi"] >= k.Core; }
        /** Trùng sinh: về cấp 10, tiềm năng trả lại theo công thức mới; giữ võ công, đồ, tiền, nhiệm vụ */
        public bool Rebirth()
        {
            var c = C; if (Dead || !Near("rebirth") || !CanRebirth()) return false;
            var k = Economy.RebirthCost(c.Rebirth); c.Money -= k.Money; c.LsT -= k.LsT; c.Mats["loiLuanHoi"] = c.Mats["loiLuanHoi"] - k.Core;
            c.Rebirth++; c.Lvl = Economy.REBIRTH_START; c.Xp = 0; c.Attr = Chars.EmptyAttr(); c.AttrPts = Chars.TotalPotential(Economy.REBIRTH_START, c.Rebirth);
            Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax;
            Emit(new RebirthEvent { N = c.Rebirth }); Log("Trùng sinh lần " + Js.Num(c.Rebirth) + ". Về cấp " + Js.Num(Economy.REBIRTH_START) + ", mỗi cấp nhận " + Js.Num(Attrs.PotPerLevel(c.Rebirth)) + " điểm tiềm năng.", "good");
            Rev++; return true;
        }
        /** Bái sư được không: đang là Tân Thủ, đủ cấp, đúng giới tính phái nhận */
        public bool CanJoin(string id) { var c = C; var sd = Skills.SECTS[id]; return id != "tanthu" && c.Sect == "tanthu" && c.Lvl >= Skills.SECT_JOIN_LVL && (string.IsNullOrEmpty(sd.Gender) || sd.Gender == c.Gender); }
        /**
         * Bái sư nhập môn ở Sứ giả các phái: đổi phái (và chọn nhánh nếu phái có nhánh), bỏ chiêu Tân Thủ và hoàn điểm võ công,
         * học đòn thường, tẩy tiềm năng miễn phí một lần, nhận một vũ khí của phái. Phái có nhánh mà không nêu nhánh thì vào nhánh đầu.
         */
        public bool JoinSect(string id, string branch = null)
        {
            var c = C; if (Dead || !Near("sect") || !CanJoin(id)) return false;
            var bs = Skills.BranchesOf(id); if (bs.Count > 0) { branch = branch ?? bs[0].Id; if (Skills.Branch(id, branch) == null) return false; } else branch = "";
            double spent = 0; foreach (var kv in c.Skills) spent += Skills.SKILL[kv.Key]?.Sect == "tanthu" ? kv.Value : 0;
            c.Sect = id; c.Branch = branch; c.Skills = new JsMap<double> { [Skills.Basic(id, branch).Id] = 1 }; c.SkillPts += Math.Max(0, spent - 1); c.Hotbar = Chars.NewHotbar();
            c.Attr = Chars.EmptyAttr(); c.AttrPts = Chars.TotalPotential(c.Lvl, c.Rebirth);
            if (c.Bag.Count < Chars.BAG_MAX) { var it = Items.MakeItem(Rng, c.NextId++, id, c.Lvl, 1, "weapon", wpnRng); c.Bag.Add(it); Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); }
            foreach (var qid in c.Quests.Keys()) if (Qstep(qid)?.Kind == "sect") Advance(qid);
            Player.Look = Chars.LookOf(c); Order = null; Queued = null; Refresh();
            var bn = Skills.Branch(id, branch)?.Name;
            Emit(new SectEvent { Id = id }); Log("Bái sư nhập môn " + Skills.SECTS[id].Name + (bn != null ? ", theo nhánh " + bn : "") + ". Tiềm năng được trả lại để cộng theo đường của phái.", "good");
            return true;
        }
        /**
         * Chọn nhánh miễn phí khi đã ở phái có nhánh mà nhánh còn trống (save cũ của phái đã làm lại theo nhánh).
         * Làm được ở bất cứ đâu; học đòn thường của nhánh. Đổi nhánh khi đã có nhánh thì làm sau (gặp sứ giả, tốn bạc).
         */
        public bool ChooseBranch(string branch)
        {
            var c = C; if (Dead || !Skills.NeedBranch(c.Sect, c.Branch) || Skills.Branch(c.Sect, branch) == null) return false;
            c.Branch = branch; var b = Skills.Basic(c.Sect, branch); if (!Tr(c.Skills[b.Id])) c.Skills[b.Id] = 1; c.Hotbar = Chars.NewHotbar();
            Player.Look = Chars.LookOf(c); Order = null; Queued = null; Cds = new JsMap<double>(); Refresh();
            Emit(new SectEvent { Id = c.Sect }); Log("Theo nhánh " + Skills.Branch(c.Sect, branch).Name + " của " + Skills.SECTS[c.Sect].Name + ".", "good");
            return true;
        }
        /* ---------- Hai ô chuột và phím tắt (vo-cong.md mục 7) ---------- */
        /// <summary>Phím gán được cho chiêu, theo VL2; tránh các phím mở bảng (F3, K, M, B, J, O)</summary>
        public static readonly string[] HOTKEYS = { "Q", "W", "E", "R", "A", "S", "D", "F", "Z", "X", "C" };
        Hotbar Hb => C.Hotbar ?? (C.Hotbar = Chars.NewHotbar());

        /* ---------- Bộ chiêu (cụm chiêu trên màn hình): BAR_SETS bộ, mỗi bộ BAR_SLOTS ô ---------- */
        /// <summary>Các bộ chiêu, sửa cho đủ hình dạng (save cũ, dữ liệu thiếu)</summary>
        List<List<string>> Bar
        {
            get
            {
                var h = Hb; if (h.Sets == null) h.Sets = Chars.NewSets();
                while (h.Sets.Count < Chars.BAR_SETS) h.Sets.Add(new List<string>());
                foreach (var l in h.Sets) { if (l == null) continue; while (l.Count < Chars.BAR_SLOTS) l.Add(""); }
                for (int i = 0; i < h.Sets.Count; i++) if (h.Sets[i] == null) { var l = new List<string>(); for (int j = 0; j < Chars.BAR_SLOTS; j++) l.Add(""); h.Sets[i] = l; }
                return h.Sets;
            }
        }
        /// <summary>Bộ chiêu đang dùng (0 là bộ đầu)</summary>
        public int BarSet { get { double v = Hb.Set; return Tr(v) && v >= 0 && v < Chars.BAR_SETS ? (int)v : 0; } }
        /// <summary>Đổi bộ chiêu đang dùng</summary>
        public void SetBar(int set) { if (set < 0 || set >= Chars.BAR_SETS || set == BarSet) return; Hb.Set = set; Rev++; }
        /// <summary>Chiêu ở một ô của bộ (mặc định bộ đang dùng); null là ô trống hoặc chiêu không còn dùng được</summary>
        public string BarSkill(int slot, int set = -1)
        {
            if (set < 0) set = BarSet; if (set >= Chars.BAR_SETS || slot < 0 || slot >= Chars.BAR_SLOTS) return null;
            var id = Bar[set][slot]; return !string.IsNullOrEmpty(id) && Slottable(id) && id != BasicId ? id : null;
        }
        /// <summary>Đặt chiêu vào một ô (id null là bỏ trống). Trong một bộ mỗi chiêu chỉ ở một ô: ô cũ của chiêu đó thành trống</summary>
        public void SetBarSlot(int set, int slot, string id)
        {
            if (set < 0 || set >= Chars.BAR_SETS || slot < 0 || slot >= Chars.BAR_SLOTS) return;
            if (id != null && (!Slottable(id) || id == BasicId)) return;
            var l = Bar[set];
            if (id != null) for (int i = 0; i < l.Count; i++) if (l[i] == id) l[i] = "";
            l[slot] = id ?? ""; Rev++;
        }
        /// <summary>
        /// Xếp các chiêu chủ động đã học mà chưa nằm ở ô nào vào ô trống đầu tiên, từ bộ đầu (vừa học chiêu mới, vào Thử võ công, đổi
        /// nhánh). Đòn thường không xếp: nó ở nút đánh chính.
        /// </summary>
        public void BarFill()
        {
            var bar = Bar; var basic = BasicId; bool any = false;
            foreach (var s in MySkills)
            {
                if (s.Kind == "passive" || s.Id == basic || !Slottable(s.Id)) continue;
                bool has = false; foreach (var l in bar) if (l.Contains(s.Id)) { has = true; break; }
                if (has) continue;
                for (int i = 0; i < Chars.BAR_SETS && !has; i++)
                    for (int j = 0; j < Chars.BAR_SLOTS; j++)
                        if (BarSkill(j, i) == null) { bar[i][j] = s.Id; has = true; any = true; break; }
            }
            if (any) Rev++;
        }
        /// <summary>Chiêu đặt được vào ô chuột, gán được phím: chiêu chủ động đã học của bộ chiêu đang dùng</summary>
        public bool Slottable(string id) { var s = id == null ? null : Skills.SKILL[id]; return s != null && s.Kind != "passive" && Tr(SkillLv(id)) && Skills.InUse(s, C.Sect, C.Branch); }
        /// <summary>Chiêu đang ở ô chuột ('L' | 'R'); ô trái trống thì là đòn thường, ô phải trống là null</summary>
        public string SlotSkill(string m) { var id = m == "L" ? Hb.L : Hb.R; return Slottable(id) ? id : m == "L" ? BasicId : null; }
        public void SetSlot(string m, string id) { if (id != null && !Slottable(id)) return; if (m == "L") Hb.L = id ?? ""; else Hb.R = id ?? ""; Rev++; }
        /// <summary>Gán phím cho chiêu, nạp vào ô m khi bấm. Mỗi chiêu một phím, mỗi phím một chiêu</summary>
        public void BindKey(string key, string id, string m)
        {
            if (Array.IndexOf(HOTKEYS, key) < 0 || !Slottable(id) || (m != "L" && m != "R")) return;
            foreach (var k in Hb.Keys.Keys()) if (Hb.Keys[k]?.S == id) Hb.Keys.Delete(k);
            Hb.Keys[key] = new HotKey { S = id, M = m }; Rev++;
        }
        public void UnbindKey(string key) { if (Hb.Keys.Has(key)) { Hb.Keys.Delete(key); Rev++; } }
        /// <summary>Phím đang gán cho chiêu (null nếu chưa gán)</summary>
        public string KeyFor(string id) { foreach (var kv in Hb.Keys) if (kv.Value?.S == id) return kv.Key; return null; }
        /// <summary>Chiêu và ô của một phím tắt; null nếu phím trống hoặc chiêu không còn dùng được</summary>
        public HotKey HotKeyOf(string key) { var h = Hb.Keys.TryGet(key, out var v) ? v : null; return h != null && Slottable(h.S) ? h : null; }

        /// <summary>k: AttrId</summary>
        public void AddAttr(string k, double n = 1) { var c = C; n = Math.Min(n, c.AttrPts); if (n <= 0) return; c.Attr[k] += n; c.AttrPts -= n; Refresh(); }
        public bool Learn(string id)
        {
            var c = C; var sd = Skills.SKILL[id]; if (sd == null) return false; double lv = c.Skills[id];
            if (Skills.IsNew(sd))
            {
                if (LearnWhy(id) != null) return false; var k = LearnCost(id);
                c.Xp -= k.Xp; c.Money -= k.Money; c.Skills[id] = lv + 1; Refresh(); if (!Tr(lv)) BarFill(); return true;
            }
            if (!Tr(c.SkillPts) || lv >= Skills.SKILL_MAX || c.Lvl < sd.Unlock + lv * 2 - (Tr(lv) ? 1 : 0)) return false;
            c.Skills[id] = lv + 1; c.SkillPts--; Refresh(); if (!Tr(lv)) BarFill(); return true;
        }
        public bool CanLearn(string id)
        {
            var sd = Skills.SKILL[id]; if (sd == null) return false; if (Skills.IsNew(sd)) return LearnWhy(id) == null;
            var c = C; double lv = c.Skills[id]; return c.SkillPts > 0 && lv < Skills.SKILL_MAX && c.Lvl >= sd.Unlock + lv * 2 - (Tr(lv) ? 1 : 0);
        }
        /// <summary>Kinh nghiệm và tiền để học hoặc lên cấp kế tiếp của chiêu kiểu mới (học là miễn phí)</summary>
        public (double Xp, double Money) LearnCost(string id)
        {
            var c = C; var sd = Skills.SKILL[id]; double k = c.Skills[id] + 1;
            double xpNeed = c.Lvl >= World.LEVEL_MAX ? 0 : World.XpNeed(c.Lvl, c.Rebirth);
            return Economy.SkillUpCost(k, Skills.NeedLvl(sd, k), xpNeed);
        }
        /// <summary>Vì sao chưa học hoặc lên cấp được chiêu kiểu mới: null là được; 'max' | 'branch' | 'lvl' | 'xp' | 'money'</summary>
        public string LearnWhy(string id)
        {
            var c = C; var sd = Skills.SKILL[id]; double lv = c.Skills[id];
            if (lv >= Skills.MaxLv(sd)) return "max";
            if (sd.Sect != c.Sect || sd.Branch != c.Branch) return "branch";
            if (c.Lvl < Skills.NeedLvl(sd, lv + 1)) return "lvl";
            var k = LearnCost(id); if (c.Xp < k.Xp) return "xp"; if (c.Money < k.Money) return "money";
            return null;
        }

        public void Equip(Item it) { var c = C; int i = c.Bag.IndexOf(it); if (i < 0 || !Chars.CanEquip(c, it)) return; c.Bag.RemoveAt(i); var old = c.Equip[it.Slot]; if (old != null) c.Bag.Add(old); c.Equip[it.Slot] = it; Refresh(); Player.Look = Chars.LookOf(c); }
        /// <summary>s: Slot</summary>
        public void Unequip(string s) { var c = C; var it = c.Equip[s]; if (it == null || c.Bag.Count >= Chars.BAG_MAX) return; c.Equip.Delete(s); c.Bag.Add(it); Refresh(); Player.Look = Chars.LookOf(c); }
        /** Sửa đầy độ bền ở thợ rèn */
        public bool Repair(Item it)
        {
            var c = C; double k = Items.RepairCost(it); if (!Near("smith") || !Tr(k) || c.Money < k) return false;
            bool broken = it.Dur <= 0; c.Money -= k; it.Dur = it.DurMax; if (broken) Refresh(); Rev++; return true;
        }
        public double RepairAll() { double n = 0; foreach (var it in C.Equip.Values()) if (it != null && Tr(Items.RepairCost(it)) && Repair(it)) n++; return n; }
        public bool Sell(Item it) { int i = C.Bag.IndexOf(it); if (i < 0 || !Near("merchant")) return false; C.Bag.RemoveAt(i); C.Money += Items.SellPrice(it); Rev++; return true; }
        /** Phân giải làm được ở mọi nơi để bot không phải chạy về quá nhiều */
        public bool Dismantle(Item it) { int i = C.Bag.IndexOf(it); if (i < 0) return false; C.Bag.RemoveAt(i); C.Iron += Items.IronYield(it); Rev++; return true; }
        /// <summary>'ok' | 'fail' | 'no'</summary>
        public string Enhance(Item it)
        {
            var c = C; if (!Near("smith") || it.Plus >= Items.PLUS_MAX) return "no"; var e = Items.EnhanceCost(it); if (c.Money < e.Money || c.Iron < e.Iron) return "no";
            c.Money -= e.Money; c.Iron -= e.Iron; bool ok = Rng.Chance(e.Rate); if (ok) it.Plus++; else if (it.Plus >= 6) it.Plus--;
            Emit(new EnhanceEvent { Ok = ok, Plus = it.Plus }); Log(ok ? Items.ItemName(it) + " lên +" + Js.Num(it.Plus) + "." : "Cường hóa " + Items.ItemName(it) + " thất bại, còn +" + Js.Num(it.Plus) + ".", ok ? "good" : "bad"); Refresh(); return ok ? "ok" : "fail";
        }
        /** Đổi tiền thường lấy linh thạch khóa ở chỗ thương nhân, giá rất cao */
        public double BuyStone(double n)
        {
            var c = C; if (!Near("merchant")) return 0; n = Math.Min(n, Math.Floor(c.Money / Economy.LSK_PRICE)); if (n <= 0) return 0;
            c.Money -= n * Economy.LSK_PRICE; c.LsK += n; Rev++; return n;
        }
        /** Mua n bình phẩm cấp t ở Dược sư; trả về số bình mua được */
        public double BuyPot(string k, double n, int t)
        {
            var c = C; var P = Economy.POTS[k]; var d = P != null && t >= 0 && t < P.Length ? P[t] : null; if (d == null || !Near("doctor")) return 0; n = Math.Min(Math.Min(n, Math.Floor(c.Money / d.Price)), 999); if (n <= 0) return 0;
            c.Money -= n * d.Price; c.Pots[k][t] += n; Rev++; return n;
        }

        /* ---------------- Lấy đồ để thử giao diện (nút "Lấy đồ" ở Túi đồ) ---------------- */
        /// <summary>
        /// Cho vào túi mỗi món lớp nền đã có tranh một chiếc (phẩm chất xoay vòng để thấy đủ màu) và 5 bình mỗi loại thuốc có tranh.
        /// Chỉ để thử giao diện, bot và sim không gọi. RNG riêng theo c.NextId để không lệch chuỗi ngẫu nhiên của chiến đấu.
        /// Trả số món đã cho.
        /// </summary>
        public int TestKit()
        {
            var c = C; var rng = new Rng((int)(c.NextId * 7919 + 17)); int n = 0, q = 0;
            foreach (var kv in ItemLooks.BASE_LOOKS)
            {
                if (string.IsNullOrEmpty(kv.Value?.Art)) continue;
                if (c.Bag.Count >= Chars.BAG_MAX) { Log("Túi đầy, không nhận thêm được đồ thử.", "bad"); break; }
                // Khóa dạng t<bậc>_<loại vũ khí hoặc ô>; bậc n ứng với cấp (n − 1) × 10, thấp nhất cấp 1
                var key = kv.Key; int us = key.IndexOf('_');
                double tier = double.Parse(key.Substring(1, us - 1), System.Globalization.CultureInfo.InvariantCulture);
                string rest = key.Substring(us + 1);
                bool weapon = Equipment.WEAPON_TYPES.Has(rest);
                var it = Items.MakeItem(rng, c.NextId++, c.Sect, Math.Max(1, (tier - 1) * 10), q % 5, weapon ? "weapon" : rest, null);
                if (weapon) { it.WeaponType = rest; it.Name = Items.ItemLook(it)?.Name ?? it.Name; }
                c.Bag.Add(it); n++; q++;
            }
            foreach (var kv in Economy.POTS)
                for (int t = 0; t < kv.Value.Length; t++)
                    if (!string.IsNullOrEmpty(kv.Value[t].Art)) c.Pots[kv.Key][t] += 5;
            Log("Nhận đồ thử: " + Js.Num(n) + " món đã có tranh, mỗi loại thuốc có tranh 5 bình.", "good");
            Rev++; return n;
        }

        /* ---------------- Thử võ công (mở từ Cài đặt, không lưu) ---------------- */
        /** Bản chụp nhân vật lúc bắt đầu thử; null khi không thử. App không ghi save khi đang thử */
        // Bản web giữ chuỗi JSON.stringify(c); ở đây giữ bản sao sâu (Json.DeepClone), cùng ý nghĩa
        public Char Testing = null;
        /// <summary>
        /// Thử mọi chiêu của một phái (và nhánh, nếu phái có nhánh; bỏ trống là nhánh đầu): cấp ít nhất 60, mọi chiêu ở cấp tối đa,
        /// không tốn nội lực, không hồi chiêu; gọi hình nhân nếu chưa có
        /// </summary>
        public void StartTest(string sect, string branch = null)
        {
            var c = C; if (Dead) return;
            var bs = Skills.BranchesOf(sect); branch = bs.Count == 0 ? "" : Skills.Branch(sect, branch) != null ? branch : bs[0].Id;
            if (Testing == null) Testing = global::LacKiem.Save.Json.DeepClone(c);
            c.Sect = sect; c.Branch = branch; c.Lvl = Math.Max(Testing.Lvl, 60);
            var sk = new JsMap<double>(); foreach (var s in Skills.Of(sect, branch)) sk[s.Id] = Skills.MaxLv(s); c.Skills = sk; c.Hotbar = Chars.NewHotbar();
            // Vũ khí đúng loại của nhánh đang thử (chủ dự án 19/12/2026): đang cầm sai loại hoặc tay không thì cầm tạm một món phẩm Tốt
            // cùng cấp; món cũ nằm trong bản chụp, thoát thử là trả lại. RNG riêng để không làm lệch chuỗi ngẫu nhiên của chiến đấu
            var wts = Chars.WeaponTypesOf(c); var cur = c.Equip["weapon"]; bool fit = false;
            if (cur != null) for (int i = 0; i < wts.Count; i++) if (wts[i] == cur.WeaponType) { fit = true; break; }
            if (wts.Count > 0 && !fit) c.Equip["weapon"] = Items.MakeItem(new Rng(0x7e57), c.NextId++, sect, c.Lvl, 2, "weapon", null, wts[0]);
            Cds = new JsMap<double>(); Order = null; Queued = null; Player.Look = Chars.LookOf(c); Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax;
            if (!Mobs.Exists(m => m.Def?.Id == "honhan" && m.Hp > 0)) CallDummies();
            BarFill();
            var bn = Skills.Branch(sect, branch)?.Name;
            Log("Thử võ công " + Skills.SECTS[sect].Name + (bn != null ? " " + bn : "") + ": mọi chiêu ở cấp tối đa, không tốn nội lực, không hồi chiêu. Không lưu gì.", "good");
            Emit(new SectEvent { Id = sect }); Rev++;
        }
        /** Bảy hình nhân trước mặt: một ở giữa, sáu xếp vòng quanh, để chiêu đánh lan trúng nhiều con */
        public void CallDummies()
        {
            if (Testing == null) return; var p = Player; double cx = p.X + JsMath.Cos(p.Dir) * 4, cy = p.Y + JsMath.Sin(p.Dir) * 4;
            for (int i = 0; i < 7; i++)
            {
                double a = ((double)i / 6) * Math.PI * 2, r = i != 0 ? 1.8 : 0; var q = PathFind.NearestFree(Map, new Pt(cx + JsMath.Cos(a) * r, cy + JsMath.Sin(a) * r)); if (q == null) continue;
                MkMob(World.MOBS["honhan"], C.Lvl, q.X, q.Y, false);
            }
            Rev++;
        }
        /** Thoát thử: nhân vật trở lại đúng như lúc bắt đầu, về chỗ cũ */
        public void EndTest()
        {
            if (Testing == null) return; var c0 = Testing; var c = C; Testing = null;
            // for (const k of Object.keys(c)) delete c[k]; Object.assign(c, c0): chép mọi trường của bản chụp vào chính đối tượng c
            AssignAll(c, c0);
            Cds = new JsMap<double>(); Enter(c0.Map, new Pt(c0.X, c0.Y)); Refresh();
            Log("Thoát thử võ công, nhân vật trở lại như cũ.", "info"); Emit(new SectEvent { Id = c0.Sect }); Rev++;
        }
        static void AssignAll(Char dst, Char src)
        {
            var t = typeof(Char);
            foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Instance)) if (!f.IsInitOnly) f.SetValue(dst, f.GetValue(src));
            foreach (var pr in t.GetProperties(BindingFlags.Public | BindingFlags.Instance)) if (pr.CanRead && pr.CanWrite && pr.GetIndexParameters().Length == 0) pr.SetValue(dst, pr.GetValue(src));
        }
    }
}
