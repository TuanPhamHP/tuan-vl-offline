// Bộ chạy kịch bản boss của Kiếm Đãng Yến Vân (vòng A6 tới A10, docs/thiet-ke/kiem-dang-yen-van.md mục 6): đọc YenVanScript.STAGES (pha, vòng,
// bước theo mốc giây hay mốc máu) cho cả năm ải, không có vòng lặp riêng cho từng ải. Hành động dựng bằng cơ chế sẵn có của game: vùng địch báo
// trước (Zone, auto né được), trạng thái (Buff: trói, choáng, phong chiêu, chậm, vô địch, mất phần trăm sinh lực), gọi quái (Hộ Tống Hắc Dầu,
// Quạ Đen, Kiến Đen, bản sao thủ tọa), vật bấm là quái làm vật như kiếm của Tàng Kiếm (Hắc Quan, Bát Vân Kiếm, Kim Bài, hoa hồng), nối Hắc Quan
// là kênh đứng yên như mở rương vàng của boss thế giới. Đồng đội bot tự né vùng chết người, tự tới vật bấm khi cần (YvAllyHold, gọi ở
// TickAllies). Chiêu id server game chưa có thì quy về các cơ chế này, ghi [Đ] ở YenVanScript và tài liệu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một vật bấm của ải: loại ("hacquan", "kiem", "kimbai", "hoado", "hoalam", "hoavang"), giây còn sống, người đã nhận (id, 0 là chưa)</summary>
    public sealed class YvProp { public string Kind; public double Left, Taken; }

    /// <summary>
    /// Trạng thái chạy kịch bản trong một trận: pha (chỉ số trong YenVanScript.STAGES), giây của vòng, giây của cả trận, đang giữ vòng (Dục Hỏa
    /// Trùng Sinh); bước theo giây đã chạy trong vòng, bước theo máu đã chạy trong trận (khóa pha × 100 + bước); việc hẹn giờ; vật bấm; quái gọi
    /// và giây còn sống; boss của pha sau đang đứng làm NPC (khóa YenVan.NPC); dấu Lục Đạo (id người, giây còn); giây Xử Quyết đánh (âm là không
    /// có); mức Tiêu Diệt; Hộ Tống và giờ tới Dương Viêm, đường đi của Hộ Tống; vùng chết người (đồng đội né); việc của đồng đội (đích, vật, giây
    /// còn được đi), đồng đội đang nối Hắc Quan; kênh Hắc Quan của người chơi
    /// </summary>
    public sealed class YvRun
    {
        public int Phase; public double T, FightT; public bool Hold;
        public readonly HashSet<int> Fired = new HashSet<int>(), HpFired = new HashSet<int>();
        public readonly List<(double At, string Act, double Arg)> Later = new List<(double, string, double)>();
        public readonly Dictionary<double, YvProp> Props = new Dictionary<double, YvProp>();
        public readonly Dictionary<double, double> Summons = new Dictionary<double, double>(), LucDao = new Dictionary<double, double>(), LucDaoT = new Dictionary<double, double>();
        public readonly Dictionary<string, double> Stand = new Dictionary<string, double>();
        public double XuQuyetAt = -1, TieuDiet, TieuDietT;
        public readonly Dictionary<double, double> Escorts = new Dictionary<double, double>();
        public readonly Dictionary<double, List<Pt>> EscortPath = new Dictionary<double, List<Pt>>();
        public readonly HashSet<double> Danger = new HashSet<double>();
        public readonly Dictionary<double, (double X, double Y, double Prop, double Left)> AllyGoal = new Dictionary<double, (double, double, double, double)>();
        public readonly Dictionary<double, (double Prop, double Left)> AllyChan = new Dictionary<double, (double, double)>();
        public double ChanProp, ChanLeft;
    }

    public partial class Game
    {
        Rng yvRng;
        /// <summary>RNG riêng của kịch bản Kiếm Đãng (chọn người, chọn điểm), không đụng chuỗi ngẫu nhiên của trận đấu</summary>
        Rng YvRng => yvRng ??= new Rng(0x9a7d);
        readonly Dictionary<string, SkillDef> yvSkills = new Dictionary<string, SkillDef>();

        double YvDmg(string act) => Dungeon?.Yv?.Mode == YenVan.HERO ? YenVanScript.DMG[act].Hero : YenVanScript.DMG[act].Normal;

        /// <summary>
        /// Chiêu của boss dưới dạng SkillDef cho Hit, Zone (kèm trạng thái xấu debuff), hệ theo hệ công của người tung (cột hệ công của mẫu server);
        /// sát thương nằm ở hệ số của vùng (YvCoef)
        /// </summary>
        SkillDef YvSkill(string act, Actor owner, Buff debuff = null)
        {
            string k = act + (Dungeon?.Yv?.Mode == YenVan.HERO ? "#h" : "#n"); if (yvSkills.TryGetValue(k, out var sd)) return sd;
            sd = new SkillDef { Id = "yv_" + act, Name = YenVanScript.NAME.TryGetValue(act, out var n) ? n : act, Kind = "blast", Coef = 0, Debuff = debuff, Elem = owner?.Def?.Elem ?? "vo" };
            yvSkills[k] = sd; return sd;
        }
        /// <summary>
        /// Hệ số đòn của chiêu act khi owner tung: sát thương server là điểm cộng thẳng (damage_factor_z, không có phần theo lực đánh) mà đòn quái
        /// của game không cộng điểm thẳng, nên quy ra hệ số trên lực đánh trung bình của người tung (trị số gieo quanh đúng con số server) [Đ]
        /// </summary>
        double YvCoef(Actor owner, string act) => YenVanScript.DMG.ContainsKey(act) ? YvDmg(act) / Math.Max(1, owner.St.Patk) : 0;

        /// <summary>Người của đội đang ở trong trận (người chơi, đồng đội còn sống, không đứng ở khu chết)</summary>
        List<Actor> YvTeam()
        {
            var l = new List<Actor>(); var y = Dungeon.Yv;
            if (!Dead && !y.InDeath) l.Add(Player);
            foreach (var a in Allies) if (a.Hp > 0 && !YvNearDeath(a)) l.Add(a);
            return l;
        }
        /// <summary>Tối đa n người ngẫu nhiên của đội trong trận (gieo bằng RNG riêng)</summary>
        List<Actor> YvPick(int n)
        {
            var l = YvTeam(); var r = YvRng;
            for (int i = l.Count - 1; i > 0; i--) { int j = (int)r.Int(0, i); var t = l[i]; l[i] = l[j]; l[j] = t; }
            if (l.Count > n) l.RemoveRange(n, l.Count - n);
            return l;
        }
        /// <summary>Chọn k điểm khác nhau trong bảng điểm của ải (YenVanGen.POINTS, như floyd_m4n của server); far: chỉ lấy điểm cách (fx, fy) hơn far ô</summary>
        List<Pt> YvPoints(string key, int k, double far = 0, double fx = 0, double fy = 0)
        {
            var a = YenVanGen.POINTS[key]; var idx = new List<int>();
            for (int i = 0; i < a.Length / 2; i++) if (far <= 0 || Math.Sqrt((a[i * 2] - fx) * (a[i * 2] - fx) + (a[i * 2 + 1] - fy) * (a[i * 2 + 1] - fy)) > far) idx.Add(i);
            var r = YvRng; for (int i = idx.Count - 1; i > 0; i--) { int j = (int)r.Int(0, i); var t = idx[i]; idx[i] = idx[j]; idx[j] = t; }
            var l = new List<Pt>(); for (int i = 0; i < Math.Min(k, idx.Count); i++) l.Add(new Pt(a[idx[i] * 2], a[idx[i] * 2 + 1]));
            return l;
        }

        /// <summary>Vùng địch của chiêu act: báo trước delay giây, đứng dur giây, đánh mỗi every giây; danger là vùng đồng đội phải né</summary>
        Zone YvZone(Actor owner, double x, double y, double r, double delay, double dur, double every, string act, Buff debuff, string fx, string color, bool danger)
        {
            var z = new Zone { Id = nid++, X = x, Y = y, R = r, T = -delay, Dur = dur, Every = every, Next = 0, Owner = owner.Id, Skill = YvSkill(act, owner, debuff), Coef = YvCoef(owner, act), Fx = fx, Color = color, Friendly = false };
            Zones.Add(z); if (danger) Dungeon.Yv.Run.Danger.Add(z.Id);
            return z;
        }

        /// <summary>Đòn theo phần sinh lực tối đa (Không Thiền, Xử Quyết: imme_life_percent_damage): bỏ qua phòng thủ, vô địch thì không mất</summary>
        void YvPct(Actor src, Actor a, double pct) { if (a.Hp > 0) ApplyDamage(a, a.St.HpMax * pct, false, src.Id, false); }

        /// <summary>
        /// Dấu Lôi Hống (2119 雷吼子子): người đang mang dấu do chính boss này đặt mà trúng đòn kế tiếp của boss thì mất thêm phần sinh lực tối đa
        /// (25% Thường, 40% Anh Hùng), dấu mất. ApplyDamage gọi cho đòn không phải độc; trả lượng cộng thêm
        /// </summary>
        double YvMarkHit(Actor a, double src)
        {
            var bs = a.Buffs; int i = bs.FindIndex(b => b.Id == "yv_loihong" && b.Src == src); if (i < 0) return 0;
            bs.RemoveAt(i); if (a == Player) Rev++;
            Emit(new FxEvent { Fx = "thunder", X = a.X, Y = a.Y, Dir = 0, R = 1, Color = "#9ad0ff" });
            return a.St.HpMax * (Dungeon.Yv.Mode == YenVan.HERO ? YenVanScript.LOIHONG_H : YenVanScript.LOIHONG_N);
        }

        /// <summary>Nhân vật npc (khóa YenVan.NPC) đang là boss sống của ải; null khi không có</summary>
        Actor YvBoss(string npc)
        {
            var y = Dungeon.Yv; var id = YvDef(YenVan.MobKey(npc, y.Mode, y.Copy), npc).Id;
            foreach (var b in y.Bosses) { var m = MobAlive(b); if (m != null && m.Def.Id == id) return m; }
            return null;
        }

        /// <summary>
        /// Bản sao MobDef của mẫu key mang tên name (null là giữ tên); walker là Hộ Tống: không tự gây hấn (Aggro 0), đi thẳng về boss theo bộ
        /// chạy. YvDef chỉ đặt các trường chép ở đây
        /// </summary>
        MobDef YvDerive(string key, string name, bool walker)
        {
            var src = YvDef(key, key); string k = key + "#" + (name ?? "") + (walker ? "#di" : ""); if (yvDefs.TryGetValue(k, out var def)) return def;
            def = new MobDef
            {
                Id = src.Id + (walker ? "_di" : "") + (name != null ? "_" + Js.Num(yvDefs.Count) : ""), Name = name ?? src.Name, Look = src.Look, Hp = src.Hp, Atk = src.Atk, Spd = src.Spd, Range = src.Range,
                AtkCd = src.AtkCd, Xp = 0, Aggro = walker ? 0 : src.Aggro, Elem = src.Elem, Boss = src.Boss, EleAtk = src.EleAtk, EleDef = src.EleDef, CritPt = src.CritPt, CritDmg = src.CritDmg,
                AntiCrit = src.AntiCrit, AntiCritD = src.AntiCritD, PhaDich = src.PhaDich, VoCu = src.VoCu, Recover = src.Recover, FastRec = src.FastRec,
            };
            yvDefs[k] = def; return def;
        }

        /// <summary>Gọi quái theo mẫu key (YenVanGen.MOBS) với chỉ số tuyệt đối của mẫu; walker là Hộ Tống đi về boss</summary>
        Actor YvSpawnKey(DungeonState d, string key, double x, double y, bool walker = false)
        {
            var t = YenVanGen.MOBS[key]; string name = key.EndsWith("-Thường") ? key.Substring(0, key.Length - 7) : null;
            var def = walker || name != null ? YvDerive(key, name, walker) : YvDef(key, key);
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(def, WorldBoss.LVL, p.X, p.Y, false, false); var st = m.St;
            st.HpMax = Math.Round(t.Hp * YenVan.HP_K); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = st.Mdef = t.Def; st.PdefP = st.MdefP = t.DefP / 100; st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
            if (walker) st.Speed = YenVanScript.HSY_SPD;
            if (t.Aura > 0) NpcAuraOn(m, t.Aura);
            d.Mine.Add(m.Id); return m;
        }

        /// <summary>Đặt một vật bấm (quái làm vật theo mẫu key, tên hiện name) sống life giây</summary>
        void YvPropAdd(DungeonState d, string key, string name, string kind, double x, double y, double life)
        {
            var def = YvDerive(key, name, false);
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(def, WorldBoss.LVL, p.X, p.Y, false, false); m.Dir = 0.6;
            d.Props.Add(m.Id); d.Mine.Add(m.Id); d.Yv.Run.Props[m.Id] = new YvProp { Kind = kind, Left = life };
        }
        void YvPropRemove(DungeonState d, double id)
        {
            var run = d.Yv.Run; run.Props.Remove(id); d.Props.Remove(id); d.Mine.Remove(id); Mobs.RemoveAll(m => m.Id == id);
            foreach (var k in new List<double>(run.AllyGoal.Keys)) if (run.AllyGoal[k].Prop == id) run.AllyGoal.Remove(k);
        }
        void YvMobRemove(DungeonState d, double id) { Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); }

        /* ---------------- Pha và vòng ---------------- */

        /// <summary>
        /// Sang pha kế của ải: dựng boss của pha ở chỗ chiến đấu của server, chạy hành động mở pha; false khi hết pha. Lúc vào pha đầu, boss của
        /// pha sau đứng sẵn làm NPC phe ta (ải 3: Phương Thắng, Tô Y Y là NPC trò chuyện tới khi tới lượt, JDYY_SetNpcType2Talk)
        /// </summary>
        bool YvNextPhase(DungeonState d)
        {
            var y = d.Yv; var run = y.Run ??= new YvRun();
            if (!YenVanScript.STAGES.TryGetValue(d.Stage, out var phases)) return false;
            int next = y.NextBoss; if (next >= phases.Length) return false;
            y.NextBoss = next + 1; run.Phase = next; run.T = 0; run.Fired.Clear(); run.Hold = false;
            var ph = phases[next]; string pos = (y.Copy ? "06" : "0" + d.Stage) + "_2_2";
            double[] At(string npc) => YenVanGen.NPC.TryGetValue(npc + ":" + pos, out var q) ? q : YenVanGen.TRAP_RESET[d.Stage];
            foreach (var npc in ph.Bosses)
            {
                if (run.Stand.TryGetValue(npc, out var sid)) { run.Stand.Remove(npc); d.Props.Remove(sid); YvMobRemove(d, sid); }
                var b = YvSpawn(d, npc, At(npc)); y.Bosses.Add(b.Id); d.BossUp = true; d.BossId = b.Id;
            }
            if (next == 0)
                for (int i = 1; i < phases.Length; i++)
                    foreach (var npc in phases[i].Bosses)
                        if (Array.IndexOf(ph.Bosses, npc) < 0 && !run.Stand.ContainsKey(npc)) run.Stand[npc] = YvProp(d, npc, At(npc)).Id;
            if (ph.Start != null) YvAct(d, ph.Start, ph.Bosses[0], 0);
            return true;
        }

        /// <summary>
        /// Bộ chạy mỗi nhịp lúc chiến đấu (TickYv gọi): tiến giây của vòng (trừ khi đang giữ vòng), chạy bước tới mốc giây và bước tới mốc máu,
        /// hết vòng thì chạy lại; việc hẹn giờ; vật bấm, quái gọi, dấu, Hộ Tống, Tiêu Diệt, đồng đội (YvTickRun)
        /// </summary>
        void YvScriptTick(DungeonState d, double dt)
        {
            var y = d.Yv; var run = y.Run; if (run == null || !YenVanScript.STAGES.TryGetValue(d.Stage, out var phases)) return;
            var ph = phases[Math.Min(run.Phase, phases.Length - 1)];
            run.FightT += dt; if (!run.Hold) run.T += dt;
            for (int i = 0; i < ph.Steps.Length; i++)
            {
                var s = ph.Steps[i];
                if (s.At >= 0 && !run.Hold && run.T >= s.At && run.Fired.Add(i)) YvStepRun(d, s);
                if (s.Hp >= 0 && !run.HpFired.Contains(run.Phase * 100 + i)) { var b = YvBoss(s.Who); if (b != null && b.Hp < b.St.HpMax * s.Hp) { run.HpFired.Add(run.Phase * 100 + i); YvStepRun(d, s); } }
                if (Dungeon != d || y.Phase != "fight") return;
            }
            if (!run.Hold && run.T >= ph.Loop) { run.T = 0; run.Fired.Clear(); }
            for (int i = 0; i < run.Later.Count;)
            {
                if (run.FightT < run.Later[i].At) { i++; continue; }
                var l = run.Later[i]; run.Later.RemoveAt(i); YvAct(d, l.Act, null, l.Arg);
                if (Dungeon != d || y.Phase != "fight") return;
            }
            // Boss không bị kéo về chỗ sinh (khu ải đã có bẫy chặn hai đầu); boss bị đưa đi (Dục Hỏa, Không Thiền) thì chỗ mới là chỗ của nó
            foreach (var id in y.Bosses) { var m = MobAlive(id); if (m != null && Dist(m.X, m.Y, m.Home.X, m.Home.Y) > 8) m.Home = new Pt(m.X, m.Y); }
            YvTickRun(d, dt);
        }

        void YvStepRun(DungeonState d, YvStep s)
        {
            if (s.Act == "say") { if (s.Say != null && YenVan.NPC.TryGetValue(s.Who, out var nm)) Log($"{nm}: {s.Say}", "quest"); return; }
            if (s.Who != null && YvBoss(s.Who) == null) return;
            if (s.Say != null && YenVan.NPC.TryGetValue(s.Who, out var who)) Log($"{who}: {s.Say}", "bad");
            YvAct(d, s.Act, s.Who, 0);
        }
        void YvLater(double after, string act, double arg = 0) => Dungeon.Yv.Run.Later.Add((Dungeon.Yv.Run.FightT + after, act, arg));

        /* ---------------- Hành động ---------------- */

        /// <summary>Một hành động của kịch bản (khóa YvStep.Act hay việc hẹn giờ) do who tung (khóa YenVan.NPC; null là boss đầu còn sống của pha)</summary>
        void YvAct(DungeonState d, string act, string who, double arg)
        {
            var y = d.Yv; var run = y.Run; bool hero = y.Mode == YenVan.HERO;
            var b = who != null ? YvBoss(who) : null;
            if (b == null) foreach (var id in y.Bosses) { b = MobAlive(id); if (b != null) break; }
            if (b == null && act != "hoathanh") return;
            string nm = YenVanScript.NAME.TryGetValue(act, out var n) ? n : act;
            switch (act)
            {
                /* ---- Ải 1, Hỏa Thần Chúc Dung (tstage01.lua) ---- */
                case "hoaquyen":
                    // 1785: tối đa 4 người; đạn bay tới người, game vẽ thành vùng báo trước ở chỗ người đó [Đ]
                    foreach (var t in YvPick(4)) YvZone(b, t.X, t.Y, YenVanScript.BOLT_R, YenVanScript.BOLT_DELAY, 0.05, 1, act, null, "fire", "#ff7a2a", false);
                    break;
                case "daiviem":
                    YvZone(b, b.X, b.Y, YenVanScript.DAIVIEM_R, YenVanScript.DAIVIEM_DELAY, YenVanScript.DAIVIEM_T, YenVanScript.DAIVIEM_EVERY, act, null, "fire", "#ff5a1a", true);
                    break;
                case "batrihoa":
                    foreach (var p in YvPoints("1:BZH", 3)) YvZone(b, p.X, p.Y, YenVanScript.BATRIHOA_R, YenVanScript.BATRIHOA_DELAY, 0.05, 1, act, null, "fire", "#ff3a0a", true);
                    break;
                case "duchoa":
                    {
                        // Không ra từ giây 240 của trận (server: mv_04 ≥ 240). Boss về giữa khu, định thân và vô địch; 3 Hộ Tống ở 3 trong 8 điểm đi về boss
                        if (run.FightT >= 240) break;
                        var c = YenVanGen.POINTS["1:CENTER"]; var at = PathFind.NearestFree(Map, new Pt(c[0], c[1])) ?? new Pt(c[0], c[1]);
                        b.X = b.Px = at.X; b.Y = b.Py = at.Y; b.Path = new List<Pt>(); b.Home = new Pt(at.X, at.Y);
                        AddBuff(b, new Buff { Id = "yv_duchoa", Name = nm, T = 300, Dur = 300, Root = true, Inv = true, Good = true, Color = "#ff7a2a" });
                        Log("Thanh Diên: Đừng để Hộ Tống đến gần Chúc Dung, mau diệt chúng!", "quest");
                        run.Hold = true; run.Escorts.Clear(); run.EscortPath.Clear();
                        // Điểm ra trên bệ đá đã kéo về mép bệ (YenVanGen.POINTS); điểm sát boss thì bỏ. Đi theo đường đi được, tốc độ chỉnh để tới boss
                        // sau quãng chim bay chia YenVanScript.HSY_SPD giây như khi đi thẳng trên bệ ở server [Đ]
                        foreach (var p in YvPoints("1:YHCS", 3, YenVanScript.DUCHOA_FAR, b.X, b.Y))
                        {
                            var e = YvSpawnKey(d, YenVan.MobKey("hsy", y.Mode), p.X, p.Y, true); run.Escorts[e.Id] = YenVanScript.DUONGVIEM_FIRST;
                            var path = PathFind.FindPath(Map, new Pt(e.X, e.Y), new Pt(b.X, b.Y)); run.EscortPath[e.Id] = path;
                            double len = 0, px = e.X, py = e.Y; foreach (var q in path) { len += Dist(px, py, q.X, q.Y); px = q.X; py = q.Y; }
                            e.St.Speed = YenVanScript.HSY_SPD * Math.Max(1, len / Math.Max(1, Dist(e.X, e.Y, b.X, b.Y)));
                        }
                    }
                    break;

                /* ---- Ải 2, Thuấn Thần Dạ Oanh (tstage02.lua) ---- */
                case "loihong":
                    {
                        // 2105: tối đa 8 người; trúng thì mang dấu 10 giây, đòn kế tiếp của Dạ Oanh mất thêm phần sinh lực (YvMarkHit)
                        Log("Đường Lộng Nguyệt: Mau tránh đạn!", "quest");
                        var mark = new Buff { Id = "yv_loihong", Name = "Lôi Hống", Dur = 10, Good = false, Color = "#9ad0ff" };
                        foreach (var t in YvPick(8)) YvZone(b, t.X, t.Y, YenVanScript.BOLT_R, YenVanScript.BOLT_DELAY, 0.05, 1, act, mark, "thunder", "#9ad0ff", false);
                    }
                    break;
                case "khongthien":
                    Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = 2, Color = "#5a5a8a" });
                    YvLater(YenVanScript.KHONGTHIEN_LEAVE, "khongthien_di"); YvLater(YenVanScript.KHONGTHIEN_BACK, "khongthien_ve");
                    break;
                case "khongthien_di":
                    // Biến đi (state_dispear): ẩn, vô địch, không đánh [Đ: choáng thay cho rời map]; 9 Quạ Đen Thị Huyết ra quanh khu, sống 20 giây
                    AddBuff(b, new Buff { Id = "yv_khongthien", Name = "Không Thiền", T = YenVanScript.KHONGTHIEN_BACK - YenVanScript.KHONGTHIEN_LEAVE + 0.2, Dur = 3, Stealth = true, Inv = true, Stun = true, Good = true });
                    b.Target = 0;
                    foreach (var p in YvPoints("2:HY", 9)) { var q = YvSpawnKey(d, hero ? "Quạ Đen Thị Huyết" : "Quạ Đen Thị Huyết-Thường", p.X, p.Y); run.Summons[q.Id] = YenVanScript.QUA_LIFE; }
                    break;
                case "khongthien_ve":
                    {
                        // Hiện lại cạnh một người ngẫu nhiên: trói 3 giây, mất 35% (Thường) / 50% (Anh Hùng) sinh lực tối đa, nhắm người đó trước
                        b.Buffs.RemoveAll(x => x.Id == "yv_khongthien");
                        var ts = YvPick(1); if (ts.Count == 0) break; var t = ts[0];
                        var at = PathFind.NearestFree(Map, new Pt(t.X + 0.7, t.Y + 0.7)) ?? new Pt(t.X, t.Y);
                        b.X = b.Px = at.X; b.Y = b.Py = at.Y; b.Path = new List<Pt>(); b.Home = new Pt(at.X, at.Y); b.Target = t.Id;
                        AddBuff(t, new Buff { Id = "yv_khongthien_troi", Name = "Không Thiền", T = 3, Dur = 3, Root = true, Good = false, Src = b.Id });
                        YvPct(b, t, hero ? YenVanScript.KHONGTHIEN_H : YenVanScript.KHONGTHIEN_N);
                        Emit(new FxEvent { Fx = "nova", X = b.X, Y = b.Y, Dir = 0, R = 1.5, Color = "#7a6aff" });
                    }
                    break;
                case "hacquan":
                    {
                        // Một Hắc Quan cho mỗi người còn trong trận (sống 15 giây); 8 người dính Thương Hỏa (phong chiêu 5 phút), lửa cháy ở chỗ họ và 5 điểm
                        Log("Đường Lộng Nguyệt: Mau liên kết với Hắc Quan để giải trừ trạng thái Thương Hỏa!", "quest");
                        var team = YvTeam();
                        foreach (var p in YvPoints("2:HG", team.Count)) YvPropAdd(d, "Hắc Quan", "Hắc Quan", "hacquan", p.X, p.Y, YenVanScript.HACQUAN_LIFE);
                        var burn = new Buff { Id = "yv_thuonghoa", Name = "Thương Hỏa", Dur = YenVanScript.THUONGHOA_BURN, Slow = 0.5, Good = false };
                        foreach (var t in YvPick(8))
                        {
                            AddBuff(t, new Buff { Id = "yv_phong", Name = "Thương Hỏa", T = YenVanScript.THUONGHOA_T, Dur = YenVanScript.THUONGHOA_T, Silence = true, Good = false, Src = b.Id, Color = "#5aa0ff" });
                            YvZone(b, t.X, t.Y, YenVanScript.THUONGHOA_R, 0.5, YenVanScript.THUONGHOA_BURN, 1, "thuonghoa", burn, "fire", "#5aa0ff", true);
                        }
                        foreach (var p in YvPoints("2:CH", 5)) YvZone(b, p.X, p.Y, YenVanScript.THUONGHOA_R, 0.5, YenVanScript.THUONGHOA_BURN, 1, "thuonghoa", burn, "fire", "#5aa0ff", true);
                    }
                    break;

                /* ---- Ải 3, Thiên Thủ (tstage03.lua) ---- */
                case "troi":
                    AddBuff(b, new Buff { Id = "yv_troi", Name = "Định thân", T = 300, Dur = 300, Root = true, Good = true });
                    break;
                case "docdiem":
                    // 1792 quanh Tô Tuệ Nhàn 3 giây, kéo mọi người trong trận về sát nàng
                    YvZone(b, b.X, b.Y, YenVanScript.DOCDIEM_R, 0.2, YenVanScript.DOCDIEM_T, 1, act, null, "poison", "#7ad04a", false);
                    foreach (var t in YvTeam())
                    {
                        var at = PathFind.NearestFree(Map, new Pt(b.X + YvRng.Range(-1, 1), b.Y + YvRng.Range(-1, 1))) ?? new Pt(b.X, b.Y);
                        t.X = t.Px = at.X; t.Y = t.Py = at.Y; t.Path = new List<Pt>(); if (t == Player) { Order = null; Queued = null; }
                    }
                    break;
                case "yenvu":
                    foreach (var t in YvPick(3)) YvZone(b, t.X, t.Y, YenVanScript.YENVU_R, YenVanScript.YENVU_DELAY, YenVanScript.YENVU_T, 1, act, null, "poison", "#a0d06a", true);
                    break;
                case "thaptu":
                    foreach (var t in YvPick(3)) YvZone(b, t.X, t.Y, YenVanScript.THAPTU_R, YenVanScript.THAPTU_DELAY, YenVanScript.THAPTU_T, 1, act, null, "quake", "#c0a0ff", true);
                    break;
                case "tuquang":
                    // 5 Kiến Đen định thân ở 5 trong 9 điểm, sống 8 giây, mỗi con phóng Tử Quang quanh mình
                    foreach (var p in YvPoints("3:HY", 5))
                    {
                        var k = YvSpawnKey(d, "Kiến Đen", p.X, p.Y);
                        AddBuff(k, new Buff { Id = "yv_troi", Name = "Định thân", T = 300, Dur = 300, Root = true, Good = true }); run.Summons[k.Id] = YenVanScript.KIEN_LIFE;
                        YvZone(k, k.X, k.Y, YenVanScript.TUQUANG_R, YenVanScript.TUQUANG_DELAY, 0.05, 1, act, null, "nova", "#d0a0ff", true);
                    }
                    break;
                case "banghoan":
                    {
                        var stun = new Buff { Id = "yv_banghoan", Name = "Băng Hoàn", Dur = YenVanScript.BANGHOAN_STUN, Stun = true, Good = false };
                        foreach (var t in YvTeam()) YvZone(b, t.X, t.Y, YenVanScript.BANGHOAN_R, YenVanScript.BANGHOAN_DELAY, 0.05, 1, act, stun, "ice", "#9ad8ff", true);
                    }
                    break;
                case "tieudiet":
                    // Hạ đủ Tô Tuệ Nhàn và Phương Thắng ở pha 3: Tô Y Y vào trận, mọi người trong trận mất 2% (Thường) / 3,3% (Anh Hùng) sinh lực tối
                    // đa mỗi giây, 5 giây sau và cứ 15 giây một lần tăng thêm 1%
                    run.TieuDiet = hero ? YenVanScript.TIEUDIET_H : YenVanScript.TIEUDIET_N; run.TieuDietT = YenVanScript.TIEUDIET_FIRST;
                    Log("Niết Bàn Tôn Giả Tô Y Y bước vào trận. Tiêu Diệt: mỗi giây mất sinh lực, càng lâu càng nặng!", "bad");
                    YvTieuDiet(d);
                    break;

                /* ---- Ải 4, Vô Lượng Minh Vương Sa La (tstage04.lua) ---- */
                case "lucdao":
                    foreach (var t in YvPick(5)) { run.LucDao[t.Id] = YenVanScript.LUCDAO_T; run.LucDaoT[t.Id] = YenVanScript.LUCDAO_EVERY; }
                    Log($"{b.Name} tung {nm}: người mang dấu đứng xa đồng đội ra!", "bad");
                    break;
                case "huyettri":
                    { var ts = YvPick(1); if (ts.Count == 0) break; for (int i = 0; i < YenVanScript.HUYETTRI_N; i++) YvLater(i, "huyettri_no", ts[0].Id); }
                    break;
                case "huyettri_no":
                    { var t = Actor(arg); if (t != null && t.Hp > 0) YvZone(b, t.X, t.Y, YenVanScript.HUYETTRI_R, 1, 0.05, 1, "huyettri", null, "blood", "#c02020", true); }
                    break;
                case "thienma":
                    YvZone(b, b.X, b.Y, YenVanScript.THIENMA_R, YenVanScript.THIENMA_DELAY, 0.05, 1, act, null, "nova", "#ffe08a", true);
                    break;
                case "baoluan_niem":
                    Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = 3, Color = "#ffd75a" });
                    AddBuff(b, new Buff { Id = "yv_niem", Name = "Thiên Vũ Bảo Luân", T = 5, Dur = 5, Root = true, Good = true });
                    break;
                case "baoluan":
                    {
                        int k = 0;
                        foreach (var t in YvPick(8))
                        {
                            AddBuff(t, new Buff { Id = "yv_baoluan", Name = nm, T = YenVanScript.BAOLUAN_T, Dur = YenVanScript.BAOLUAN_T, AtkP = -(hero ? YenVanScript.BAOLUAN_H : YenVanScript.BAOLUAN_N), Slow = YenVanScript.BAOLUAN_SLOW, Good = false, Src = b.Id, Color = "#ffd75a" });
                            k++;
                        }
                        // Bát Vân Kiếm: tối đa 4 thanh ở 4 trong 8 điểm, bấm thì gỡ Thiên Vũ Bảo Luân, mỗi thanh bấm được nhiều lần tới khi hết giờ
                        foreach (var p in YvPoints("4:BYJ", Math.Min(4, k))) YvPropAdd(d, "Bát Vân Kiếm", "Bát Vân Kiếm", "kiem", p.X, p.Y, YenVanScript.KIEM_LIFE);
                        if (k > 0) Log("Bát Vân Kiếm xuất hiện: bấm vào kiếm để gỡ Thiên Vũ Bảo Luân.", "quest");
                    }
                    break;

                /* ---- Ải 5, Hồng Ấn Giáo Chủ (tstage05.lua) ---- */
                case "tuvong":
                    foreach (var t in YvTeam())
                        AddBuff(t, new Buff { Id = "yv_tuvong", Name = nm, T = YenVanScript.TUVONG_T, Dur = YenVanScript.TUVONG_T, DpsHpP = hero ? YenVanScript.TUVONG_H : YenVanScript.TUVONG_N, Good = false, Src = b.Id, Color = "#ff4040" });
                    YvLater(YenVanScript.TUVONG_T, "xuquyet");
                    break;
                case "xuquyet":
                    {
                        // Xử Quyết đánh sau XUQUYET_DELAY giây [Đ]; Kim Bài hiện cùng lúc, mỗi người một tấm (sống 7 giây), cầm thì vô địch 10 giây; hoa 5 giây sau
                        run.XuQuyetAt = run.FightT + YenVanScript.XUQUYET_DELAY;
                        Log($"{b.Name} chuẩn bị Xử Quyết! Mau cầm Kim Bài.", "bad");
                        foreach (var p in YvPoints("5:JP", YvTeam().Count)) YvPropAdd(d, "Lệnh bài tổng quản ngoại viện", "Kim Bài", "kimbai", p.X, p.Y, YenVanScript.KIMBAI_LIFE);
                        YvLater(YenVanScript.XUQUYET_DELAY, "xuquyet_no"); YvLater(5, "hoathanh");
                    }
                    break;
                case "xuquyet_no":
                    {
                        // Đạn tan khi chạm người đầu tiên: người gần boss nhất trong XUQUYET_R ô mất 150% sinh lực tối đa, cầm Kim Bài thì vô địch
                        run.XuQuyetAt = -1; Actor v = null; double vd = YenVanScript.XUQUYET_R;
                        foreach (var t in YvTeam()) { double q = Dist(t.X, t.Y, b.X, b.Y); if (q < vd) { vd = q; v = t; } }
                        Emit(new FxEvent { Fx = "nova", X = v?.X ?? b.X, Y = v?.Y ?? b.Y, Dir = 0, R = 1.5, Color = "#ff2020" });
                        if (v != null) YvPct(b, v, YenVanScript.XUQUYET);
                    }
                    break;
                case "hoathanh":
                    {
                        string[] kinds = { "hoado", "hoalam", "hoavang", "hoado", "hoalam", "hoavang" };
                        string[] keys = { "Hoa Thánh-Hoa Hồng Đỏ", "Hoa Thánh-Hoa Hồng Lam", "Hoa Thánh-Hoa Hồng Vàng" };
                        var pts = YvPoints("5:FOL", kinds.Length);
                        for (int i = 0; i < pts.Count; i++) YvPropAdd(d, keys[i % 3], null, kinds[i], pts[i].X, pts[i].Y, YenVanScript.HOA_LIFE);
                        Log("Hoa Thánh Chúc Phúc: bấm hoa hồng để tăng sát thương 10 giây.", "quest");
                    }
                    break;
                case "kimo":
                    for (int i = 0; i < YenVanScript.KIMO_N; i++) YvLater(i * YenVanScript.KIMO_EVERY, "kimo_lan");
                    break;
                case "kimo_lan":
                    // Mỗi lần nhắm một người, rơi ở chỗ người đó sau 1 giây [Đ: server nhắm mọi người trong 8 ô thế giới, game chọn một người mỗi lần]
                    { var ts = YvPick(1); if (ts.Count > 0) YvZone(b, ts[0].X, ts[0].Y, YenVanScript.KIMO_R, 1, 0.05, 1, "kimo", null, "fire", "#ffd040", true); }
                    break;
                case "tamma":
                    {
                        // 8 trong 15 bản sao thủ tọa hiện ở chỗ của mình, sống 15 giây
                        var all = YenVanGen.POINTS["5:XM"]; var idx = new List<int>(); for (int i = 0; i < YenVanGen.XM_MOB.Length && i < all.Length / 2; i++) idx.Add(i);
                        for (int i = idx.Count - 1; i > 0; i--) { int j = (int)YvRng.Int(0, i); var t = idx[i]; idx[i] = idx[j]; idx[j] = t; }
                        for (int i = 0; i < Math.Min((int)YenVanScript.TAMMA_N, idx.Count); i++)
                        { var m = YvSpawnKey(d, YenVanGen.XM_MOB[idx[i]], all[idx[i] * 2], all[idx[i] * 2 + 1]); run.Summons[m.Id] = YenVanScript.TAMMA_LIFE; }
                        Log($"{b.Name} tung {nm}: tám bản sao thủ tọa các phái hiện ra!", "bad");
                    }
                    break;
            }
        }

        /// <summary>Gắn lại Tiêu Diệt lên mọi người trong trận với mức hiện tại (server RemoveState rồi CastState mới)</summary>
        void YvTieuDiet(DungeonState d)
        {
            var run = d.Yv.Run;
            foreach (var t in YvTeam()) AddBuff(t, new Buff { Id = "yv_tieudiet", Name = "Tiêu Diệt", T = 300, Dur = 300, DpsHpP = run.TieuDiet, Good = false, Color = "#c04aff" });
        }

        /// <summary>Hết trận (qua ải, thua): bỏ trạng thái của kịch bản trên cả đội, vùng của boss, việc của đồng đội</summary>
        void YvRunEnd(DungeonState d)
        {
            var y = d.Yv; YvGodOff(); if (y.Run == null) return;
            Zones.RemoveAll(z => !z.Friendly && d.Mine.Contains(z.Owner));
            Player.Buffs.RemoveAll(b => b.Id != null && b.Id.StartsWith("yv_"));
            foreach (var a in Allies) a.Buffs.RemoveAll(b => b.Id != null && b.Id.StartsWith("yv_"));
            y.Run = null; Rev++;
        }

        /* ---------------- Mỗi nhịp: vật bấm, quái gọi, dấu, Hộ Tống, Tiêu Diệt, đồng đội ---------------- */

        void YvTickRun(DungeonState d, double dt)
        {
            var y = d.Yv; var run = y.Run; bool hero = y.Mode == YenVan.HERO;
            foreach (var kv in new List<KeyValuePair<double, YvProp>>(run.Props)) { kv.Value.Left -= dt; if (kv.Value.Left <= 0 || MobAlive(kv.Key) == null) YvPropRemove(d, kv.Key); }
            foreach (var id in new List<double>(run.Summons.Keys)) { run.Summons[id] -= dt; if (run.Summons[id] <= 0 || MobAlive(id) == null) { run.Summons.Remove(id); YvMobRemove(d, id); } }
            if (run.Danger.Count > 0) run.Danger.RemoveWhere(id => !Zones.Exists(z => z.Id == id));
            // Lục Đạo Luân Hồi (state_diffuse_skill_effect lan chiêu 1801 cấp 10 / 20 từ người mang dấu): cứ LUCDAO_EVERY giây người đứng gần
            // người mang dấu trúng đòn và bị chậm
            if (run.LucDao.Count > 0)
            {
                var slow = new Buff { Id = "yv_lucdao", Name = "Lục Đạo Luân Hồi", Dur = 3, Slow = hero ? YenVanScript.LUCDAO_SLOW_H : YenVanScript.LUCDAO_SLOW_N, Good = false };
                var boss = YvBoss("sl");
                foreach (var id in new List<double>(run.LucDao.Keys))
                {
                    run.LucDao[id] -= dt; var src = Actor(id);
                    if (run.LucDao[id] <= 0 || src == null || src.Hp <= 0) { run.LucDao.Remove(id); run.LucDaoT.Remove(id); continue; }
                    if ((run.LucDaoT[id] -= dt) > 0) continue;
                    run.LucDaoT[id] += YenVanScript.LUCDAO_EVERY;
                    Emit(new FxEvent { Fx = "nova", X = src.X, Y = src.Y, Dir = 0, R = YenVanScript.LUCDAO_R, Color = "#b04aff" });
                    if (boss != null) foreach (var t in YvTeam()) if (t != src && Dist(t.X, t.Y, src.X, src.Y) < YenVanScript.LUCDAO_R) Hit(boss, t, YvCoef(boss, "lucdao"), YvSkill("lucdao", boss, slow));
                }
            }
            YvEscorts(d, dt);
            // Tiêu Diệt tăng dần
            if (run.TieuDiet > 0 && (run.TieuDietT -= dt) <= 0) { run.TieuDietT = YenVanScript.TIEUDIET_EVERY; run.TieuDiet += YenVanScript.TIEUDIET_STEP; YvTieuDiet(d); }
            // Kênh Hắc Quan của người chơi: chết, rời trận hay vật hết thì hủy; đủ giờ thì gỡ Thương Hỏa
            if (run.ChanProp != 0)
            {
                if (Dead || y.InDeath || !run.Props.ContainsKey(run.ChanProp)) { run.ChanProp = 0; Player.Buffs.RemoveAll(x => x.Id == "yv_kenh"); }
                else if ((run.ChanLeft -= dt) <= 0) { var id = run.ChanProp; run.ChanProp = 0; Player.Buffs.RemoveAll(x => x.Id == "yv_kenh"); YvUseDone(d, Player, id); }
            }
            foreach (var aid in new List<double>(run.AllyChan.Keys))
            {
                var c = run.AllyChan[aid]; var a = Allies.Find(x => x.Id == aid);
                if (a == null || a.Hp <= 0 || !run.Props.ContainsKey(c.Prop)) { run.AllyChan.Remove(aid); a?.Buffs.RemoveAll(x => x.Id == "yv_kenh"); continue; }
                c.Left -= dt; if (c.Left > 0) { run.AllyChan[aid] = c; continue; }
                run.AllyChan.Remove(aid); a.Buffs.RemoveAll(x => x.Id == "yv_kenh"); YvUseDone(d, a, c.Prop);
            }
            YvAllyAssist(d, dt);
        }

        /// <summary>
        /// Dục Hỏa Trùng Sinh: Hộ Tống đi về Chúc Dung theo đường riêng (không gây hấn, không bị kéo về chỗ sinh), cứ 8 giây tung Dương Viêm ở
        /// chỗ mình; chạm boss thì biến mất và boss hồi 5% (Thường) / 15% (Anh Hùng) sinh lực tối đa. Hết Hộ Tống thì boss mất vô địch, vòng chạy
        /// lại từ đầu. Đội tập trung đánh Hộ Tống gần boss nhất
        /// </summary>
        void YvEscorts(DungeonState d, double dt)
        {
            var run = d.Yv.Run; if (run.Escorts.Count == 0) return; bool hero = d.Yv.Mode == YenVan.HERO;
            var zr = YvBoss("zr"); Actor near = null; double nd = double.MaxValue;
            foreach (var id in new List<double>(run.Escorts.Keys))
            {
                var e = MobAlive(id); if (e == null) { run.Escorts.Remove(id); run.EscortPath.Remove(id); continue; }
                if ((run.Escorts[id] -= dt) <= 0)
                {
                    run.Escorts[id] = YenVanScript.DUONGVIEM_EVERY;
                    YvZone(e, e.X, e.Y, YenVanScript.DUONGVIEM_R, 1, 0.05, 1, "duongviem", null, "fire", "#ffa040", true);
                }
                e.Target = 0; e.Home = new Pt(e.X, e.Y);
                if (zr == null) continue;
                double q = Dist(e.X, e.Y, zr.X, zr.Y);
                if (q <= YenVanScript.DUCHOA_TOUCH)
                {
                    run.Escorts.Remove(id); run.EscortPath.Remove(id); YvMobRemove(d, id);
                    zr.Hp = Math.Min(zr.St.HpMax, zr.Hp + zr.St.HpMax * (hero ? YenVanScript.DUCHOA_H : YenVanScript.DUCHOA_N));
                    Log($"{zr.Name}: Nghiệp Hỏa Phần Thiên!", "bad"); Emit(new FxEvent { Fx = "nova", X = zr.X, Y = zr.Y, Dir = 0, R = 2, Color = "#ff7a2a" });
                    continue;
                }
                // Đi theo đường riêng, trả lại đường rỗng cho AI quái (AI quái chỉ tự đi khi có đường)
                if (!HasStun(e) && !HasRoot(e))
                {
                    var path = run.EscortPath[id]; if (path.Count == 0) path = run.EscortPath[id] = PathFind.FindPath(Map, new Pt(e.X, e.Y), new Pt(zr.X, zr.Y));
                    if (path.Count > 0) { e.Path = path; Follow(e, dt); run.EscortPath[id] = e.Path; e.State = "move"; }
                    e.Path = new List<Pt>();
                }
                if (q < nd) { nd = q; near = e; }
            }
            if (run.Escorts.Count == 0 && zr != null) { zr.Buffs.RemoveAll(x => x.Id == "yv_duchoa"); run.Hold = false; run.T = 0; run.Fired.Clear(); d.BossId = zr.Id; Rev++; }
            else if (near != null) d.BossId = near.Id;
        }

        /* ---------------- Vật bấm ---------------- */

        /// <summary>Người a có cần vật loại kind không: Hắc Quan khi mang Thương Hỏa, kiếm khi mang Bảo Luân, Kim Bài khi Xử Quyết sắp đánh mà chưa vô địch, hoa khi chưa có phúc</summary>
        static bool YvNeed(Actor a, string kind, YvRun run)
        {
            if (kind == "hacquan") return a.Buffs.Exists(b => b.Id == "yv_phong");
            if (kind == "kiem") return a.Buffs.Exists(b => b.Id == "yv_baoluan");
            if (kind == "kimbai") return run.XuQuyetAt >= 0 && !a.Buffs.Exists(b => b.Inv == true);
            return kind.StartsWith("hoa") && !a.Buffs.Exists(b => b.Id == "yv_hoa");
        }

        /// <summary>Vì sao người chơi chưa bấm được vật id; null là bấm được</summary>
        public string YvUseWhy(double id)
        {
            var d = Dungeon; var run = d?.Yv?.Run; if (run == null || !run.Props.TryGetValue(id, out var pr)) return "Không có vật này.";
            if (Dead || d.Yv.InDeath) return "Đang không ở trong trận.";
            var m = MobAlive(id); if (m == null || Dist(Player.X, Player.Y, m.X, m.Y) > YenVanScript.USE_R) return "Quá xa!";
            if (run.ChanProp != 0) return "Đang nối Hắc Quan.";
            if (pr.Taken != 0 && pr.Taken != Player.Id && pr.Kind != "kiem") return pr.Kind == "hacquan" ? "Hắc Quan đã bị khóa!" : "Đã có người lấy.";
            if (pr.Kind == "hacquan" && !YvNeed(Player, "hacquan", run)) return "Không mang Thương Hỏa, không cần nối Hắc Quan.";
            if (pr.Kind == "kiem" && !YvNeed(Player, "kiem", run)) return "Không mang Thiên Vũ Bảo Luân.";
            return null;
        }

        /// <summary>
        /// Người chơi bấm vật id (tstage02 ClickHeiGuan, tstage05 NpcMain): Hắc Quan thì khóa quan rồi đứng yên nối 1,5 giây, xong thì gỡ Thương
        /// Hỏa; Bát Vân Kiếm gỡ Bảo Luân; Kim Bài vô địch 10 giây; hoa tăng sát thương 10 giây
        /// </summary>
        public bool YvUse(double id)
        {
            var why = YvUseWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var run = d.Yv.Run; var pr = run.Props[id];
            if (pr.Kind == "hacquan")
            {
                pr.Taken = Player.Id; run.ChanProp = id; run.ChanLeft = YenVanScript.HACQUAN_CHANNEL; Stop();
                AddBuff(Player, new Buff { Id = "yv_kenh", Name = "Nối Hắc Quan", T = YenVanScript.HACQUAN_CHANNEL + 0.5, Dur = YenVanScript.HACQUAN_CHANNEL + 0.5, Root = true, Good = true, Color = "#5aa0ff" });
                Log("Đang nối Hắc Quan…", "info"); Rev++; return true;
            }
            YvUseDone(d, Player, id); return true;
        }

        /// <summary>Loại của vật bấm id ("hacquan", "kiem", "kimbai", "hoado"…); null khi không phải vật bấm của trận</summary>
        public string YvPropKind(double id) => Dungeon?.Yv?.Run != null && Dungeon.Yv.Run.Props.TryGetValue(id, out var pr) ? pr.Kind : null;

        /// <summary>Người chơi đang nối Hắc Quan</summary>
        public bool YvChanneling => Dungeon?.Yv?.Run != null && Dungeon.Yv.Run.ChanProp != 0;

        /// <summary>Hiệu quả của vật bấm id lên người a</summary>
        void YvUseDone(DungeonState d, Actor a, double id)
        {
            var run = d.Yv.Run; if (!run.Props.TryGetValue(id, out var pr)) return; bool hero = d.Yv.Mode == YenVan.HERO;
            switch (pr.Kind)
            {
                case "hacquan": a.Buffs.RemoveAll(b => b.Id == "yv_phong"); YvPropRemove(d, id); if (a == Player) Log("Đã giải trừ Thương Hỏa.", "good"); break;
                case "kiem": a.Buffs.RemoveAll(b => b.Id == "yv_baoluan"); if (a == Player) Log("Bát Vân Kiếm gỡ Thiên Vũ Bảo Luân.", "good"); break;
                case "kimbai":
                    AddBuff(a, new Buff { Id = "yv_kimbai", Name = "Kim Bài", T = YenVanScript.KIMBAI_INV, Dur = YenVanScript.KIMBAI_INV, Inv = true, Good = true, Color = "#ffd75a" });
                    YvPropRemove(d, id); if (a == Player) Log($"Cầm Kim Bài: vô địch {Js.Num(YenVanScript.KIMBAI_INV)} giây.", "good"); break;
                default:
                    {
                        double k = pr.Kind == "hoavang" ? (hero ? YenVanScript.HOA_VANG_H : YenVanScript.HOA_VANG_N) : (hero ? YenVanScript.HOA_H : YenVanScript.HOA_N);
                        AddBuff(a, new Buff { Id = "yv_hoa", Name = "Hoa Thánh Chúc Phúc", T = YenVanScript.HOA_T, Dur = YenVanScript.HOA_T, AtkP = k, Good = true, Color = pr.Kind == "hoado" ? "#ff6060" : pr.Kind == "hoalam" ? "#60a0ff" : "#ffe060" });
                        YvPropRemove(d, id); if (a == Player) Log($"Hoa Thánh Chúc Phúc: tăng {Js.Num(k * 100)}% sát thương trong {Js.Num(YenVanScript.HOA_T)} giây.", "good");
                    }
                    break;
            }
            Rev++;
        }

        /// <summary>Vật bấm người chơi nên tới bấm (cho auto, giao diện): Kim Bài khi Xử Quyết sắp đánh, Hắc Quan, Bát Vân Kiếm, rồi hoa gần; null khi không có</summary>
        public Actor YvWantProp()
        {
            var d = Dungeon; var run = d?.Yv?.Run; if (run == null || d.Yv.Phase != "fight" || Dead || d.Yv.InDeath || run.ChanProp != 0) return null;
            foreach (var kind in new[] { "kimbai", "hacquan", "kiem", "hoa" })
            {
                Actor best = null; double bd = kind == "hoa" ? YenVanScript.HOA_NEAR : 60;
                foreach (var kv in run.Props)
                {
                    var pr = kv.Value; bool fit = kind == "hoa" ? pr.Kind.StartsWith("hoa") : pr.Kind == kind;
                    if (!fit || (pr.Taken != 0 && pr.Taken != Player.Id && pr.Kind != "kiem") || !YvNeed(Player, pr.Kind, run)) continue;
                    var m = MobAlive(kv.Key); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y);
                    if (q < bd) { bd = q; best = m; }
                }
                if (best != null) return best;
            }
            return null;
        }

        /* ---------------- Đồng đội ---------------- */

        /// <summary>
        /// Giao việc cho đồng đội bot mỗi nhịp [Đ: đồng đội biết các việc cơ bản của bản Thường]: đứng trong vùng chết người đang báo hay đang cháy
        /// thì ra khỏi vùng; Xử Quyết sắp đánh thì tới Kim Bài gần nhất còn trống; mang Thương Hỏa thì tới Hắc Quan còn trống; mang Bảo Luân thì
        /// tới Bát Vân Kiếm; mang dấu Lục Đạo thì đứng xa đồng đội
        /// </summary>
        void YvAllyAssist(DungeonState d, double dt)
        {
            var run = d.Yv.Run;
            foreach (var a in Allies)
            {
                if (a.Hp <= 0 || run.AllyChan.ContainsKey(a.Id)) { if (a.Hp <= 0) run.AllyGoal.Remove(a.Id); continue; }
                if (run.AllyGoal.TryGetValue(a.Id, out var g))
                {
                    g.Left -= dt;
                    // việc tới vật thì làm tới khi xong, việc né thì xong khi đã ra khỏi vùng
                    if (g.Left > 0 && (g.Prop != 0 ? run.Props.ContainsKey(g.Prop) : YvInDanger(a, run) != null)) { run.AllyGoal[a.Id] = g; continue; }
                    run.AllyGoal.Remove(a.Id);
                }
                bool urgent = run.XuQuyetAt >= 0 && YvNeed(a, "kimbai", run);
                var dz = urgent ? null : YvInDanger(a, run);
                if (dz != null)
                {
                    double ang = Dist(a.X, a.Y, dz.X, dz.Y) < 0.1 ? YvRng.Range(0, 6.28) : Math.Atan2(a.Y - dz.Y, a.X - dz.X);
                    for (int i = 0; i < 6; i++)
                    {
                        double o = ang + (i % 2 == 0 ? 1 : -1) * (i / 2) * 0.7, tx = dz.X + Math.Cos(o) * (dz.R + 1.2), ty = dz.Y + Math.Sin(o) * (dz.R + 1.2);
                        if (PathFind.Blocked(Map, tx, ty)) continue;
                        run.AllyGoal[a.Id] = (tx, ty, 0, 2.5); break;
                    }
                    if (run.AllyGoal.ContainsKey(a.Id)) continue;
                }
                foreach (var kind in new[] { "kimbai", "hacquan", "kiem" })
                {
                    if (!YvNeed(a, kind, run)) continue;
                    double best = 0, bd = 60;
                    foreach (var kv in run.Props)
                    {
                        if (kv.Value.Kind != kind || (kv.Value.Taken != 0 && kv.Value.Taken != a.Id && kind != "kiem")) continue;
                        var m = MobAlive(kv.Key); if (m == null) continue; double q = Dist(a.X, a.Y, m.X, m.Y); if (q < bd) { bd = q; best = kv.Key; }
                    }
                    if (best == 0) continue;
                    var pm = MobAlive(best); if (kind != "kiem") run.Props[best].Taken = a.Id;
                    run.AllyGoal[a.Id] = (pm.X, pm.Y, best, run.Props[best].Left + 0.5); break;
                }
                if (run.AllyGoal.ContainsKey(a.Id) || !run.LucDao.ContainsKey(a.Id)) continue;
                // Mang dấu Lục Đạo: tránh xa người gần nhất
                Actor nb = null; double ndist = YenVanScript.LUCDAO_R + 0.5;
                foreach (var t in YvTeam()) { if (t == a) continue; double q = Dist(a.X, a.Y, t.X, t.Y); if (q < ndist) { ndist = q; nb = t; } }
                if (nb != null)
                {
                    double ang = Math.Atan2(a.Y - nb.Y, a.X - nb.X), tx = a.X + Math.Cos(ang) * 3, ty = a.Y + Math.Sin(ang) * 3;
                    if (!PathFind.Blocked(Map, tx, ty)) run.AllyGoal[a.Id] = (tx, ty, 0, 1.5);
                }
            }
        }
        /// <summary>Vùng chết người mà người a đang đứng trong (thêm 0,4 ô lề); null khi không có</summary>
        Zone YvInDanger(Actor a, YvRun run)
        {
            if (run.Danger.Count == 0) return null;
            foreach (var z in Zones) if (run.Danger.Contains(z.Id) && z.T < z.Dur && Dist(a.X, a.Y, z.X, z.Y) < z.R + 0.4) return z;
            return null;
        }

        /// <summary>
        /// Đồng đội có việc của Kiếm Đãng (TickAllies gọi sau khi xong đòn đang ra, trước khi chọn mục tiêu): đi tới đích; tới vật thì bấm (Hắc
        /// Quan thì đứng nối); true là nhịp này đã điều khiển đồng đội
        /// </summary>
        bool YvAllyHold(Actor a, double dt)
        {
            var d = Dungeon; var run = d?.Yv?.Run; if (run == null || d.Yv.Phase != "fight") return false;
            if (run.AllyChan.ContainsKey(a.Id)) return true;
            if (!run.AllyGoal.TryGetValue(a.Id, out var g)) return false;
            if (HasRoot(a)) return true;
            double dist = Dist(a.X, a.Y, g.X, g.Y);
            if (g.Prop != 0 && dist <= YenVanScript.USE_R * 0.8)
            {
                run.AllyGoal.Remove(a.Id); a.Path = new List<Pt>(); if (a.State == "move") a.State = "idle";
                if (run.Props.TryGetValue(g.Prop, out var pr) && pr.Kind == "hacquan")
                {
                    run.AllyChan[a.Id] = (g.Prop, YenVanScript.HACQUAN_CHANNEL);
                    AddBuff(a, new Buff { Id = "yv_kenh", Name = "Nối Hắc Quan", T = YenVanScript.HACQUAN_CHANNEL + 0.5, Dur = YenVanScript.HACQUAN_CHANNEL + 0.5, Root = true, Good = true, Color = "#5aa0ff" });
                }
                else YvUseDone(d, a, g.Prop);
                return true;
            }
            if (g.Prop == 0 && dist < 0.3) { run.AllyGoal.Remove(a.Id); return false; }
            Chase(a, g.X, g.Y, 0.2, dt); a.State = "move";
            return true;
        }

        /// <summary>Người chơi mang dấu Lục Đạo mà có người đứng gần: chỗ nên chạy ra (xa người gần nhất 3 ô, cho auto); null khi không cần</summary>
        public Pt YvSpreadTo()
        {
            var run = Dungeon?.Yv?.Run; if (run == null || Dead || !run.LucDao.ContainsKey(Player.Id)) return null;
            var p = Player; Actor nb = null; double nd = YenVanScript.LUCDAO_R + 0.5;
            foreach (var t in YvTeam()) { if (t == p) continue; double q = Dist(p.X, p.Y, t.X, t.Y); if (q < nd) { nd = q; nb = t; } }
            if (nb == null) return null;
            double ang = Math.Atan2(p.Y - nb.Y, p.X - nb.X);
            for (int i = 0; i < 6; i++)
            {
                double o = ang + (i % 2 == 0 ? 1 : -1) * (i / 2) * 0.7, tx = p.X + Math.Cos(o) * 3, ty = p.Y + Math.Sin(o) * 3;
                if (!PathFind.Blocked(Map, tx, ty)) return new Pt(tx, ty);
            }
            return null;
        }

        /// <summary>Kiếm Đãng đang trong trận (khu ải có bẫy chặn hai đầu): đồng đội không dịch chuyển về người chơi</summary>
        bool YvArena => Dungeon != null && Dungeon.Yv != null && Dungeon.Yv.Phase == "fight";
        /// <summary>Kiếm Đãng đang đánh mà người chơi ở khu chết: đồng đội tự đánh boss, không chạy theo người chơi vào khu chết</summary>
        bool YvAllyAlone => Dungeon != null && Dungeon.Yv != null && Dungeon.Yv.Phase == "fight" && (Dungeon.Yv.InDeath || Dead);
    }
}
