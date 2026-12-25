// Thái Nhất Tháp (Data/ThaiNhatThap.cs; docs/thiet-ke/thai-nhat-thap.md): vào ở Tiên Phong bốn thành, khu chuẩn bị đầu rồi sáu ải trên map 6075,
// mỗi ải ba pha chuẩn bị, đánh, khu kết thúc; khu chết và Thanh Thanh Cô Nương; rương, lật bài. Kịch bản từng ải ở Game.ThaiNhatThap.Stages.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Phần riêng của Thái Nhất Tháp trong DungeonState</summary>
    public sealed class TntState
    {
        public int Mode = ThaiNhatThap.NORMAL;
        public double MissionLeft = ThaiNhatThap.MISSION;
        /// <summary>"prep" chuẩn bị, "fight" đánh, "end" khu kết thúc; T là giây đã đánh của ải</summary>
        public string Phase = "prep"; public double PhaseLeft = ThaiNhatThap.PREP0, T;
        public int Routes, Fails;
        /// <summary>Mộc Quế Anh (nói chuyện mở ải, sang ải), Dương Tôn Bảo, Thanh Thanh Cô Nương; người chơi đang ở khu chết</summary>
        public double GuideId, Guide2Id, JjgId; public bool InDeath;
        /// <summary>Boss chính; boss phụ (ải 3 Dương Tôn Bảo, ải 6 bóng); boss đã gục, chờ thoại kết OutroWait giây rồi qua ải</summary>
        public double BossId, Boss2Id, OutroWait = -1; public bool Talked;
        /// <summary>Quái không giết được lúc này (boss tàng hình, trụ, vật bấm): luôn đầy máu, auto và đồng đội không nhắm</summary>
        public readonly HashSet<double> Unkill = new HashSet<double>();
        /// <summary>Quái gọi thêm và vật trong ải (Toái ảnh, Thôn Vân Thú nhỏ, Cột Thu Lôi, Con Rối, Mị Ma, nấm, Phong Bạo, Lửa trại, Liệt Hỏa, Anh Hồn)</summary>
        public readonly List<double> Adds = new List<double>();
        /// <summary>Giây sống còn lại của quái có hạn; loại của vật (màu nấm, chỉ số vòng tuần tra); điểm đang đi tới của Phong Bạo</summary>
        public readonly Dictionary<double, double> Life = new Dictionary<double, double>();
        public readonly Dictionary<double, int> Kind = new Dictionary<double, int>(), Step = new Dictionary<double, int>();
        /// <summary>Bộ đếm, mốc của kịch bản ải (nghĩa theo từng ải, Game.ThaiNhatThap.Stages.cs)</summary>
        public int Mark, Wave; public double A = -1, B = -1, C = -1, Cycle; public bool Flag, Flag2;
        /// <summary>Người đã nhặt Cột Thu Lôi đợt này (id actor); bom chờ nổ (id người mang, giây còn lại); lần cuối mỗi người giẫm bẫy ải 6</summary>
        public readonly HashSet<double> Picked = new HashSet<double>();
        public readonly Dictionary<double, double> Bombs = new Dictionary<double, double>(), TrapAt = new Dictionary<double, double>();
        /// <summary>Ải 4: khiên của Tịch Tà còn bao nhiêu, máu boss nhịp trước (khiên hút phần mất); ải 6: thứ tự chỗ Liệt Hỏa</summary>
        public double Shield, LastHp; public int[] Perm; public int PermAt;
        /// <summary>Lưu Kim Phong Bạo (vòng, điểm đang tới, x, y), Lửa trại và Liệt Hỏa (x, y), giây đã sống của Thôn Vân Thú nhỏ</summary>
        public readonly List<double[]> Storms = new List<double[]>(), Fires = new List<double[]>();
        public readonly Dictionary<double, double> Born = new Dictionary<double, double>();
        /// <summary>Ải 5: Ngưng Băng Quyết của người chơi (số viên) và giây hồi còn lại</summary>
        public int Nbq; public double NbqCd;
        /// <summary>Rương của khu kết thúc; Kim Rương đã mở, lá miễn phí còn, lá trả phí đã lật</summary>
        public readonly List<double> Chests = new List<double>(); public double KimId; public bool KimOpened; public int FreeLeft, PaidUsed;
    }

    public partial class Game
    {
        /// <summary>Đang ở trong Thái Nhất Tháp</summary>
        public bool InTnt => Dungeon != null && Dungeon.Id == ThaiNhatThap.ID;
        Rng tntRng;
        /// <summary>RNG riêng của Thái Nhất Tháp (chọn người, chỗ, rương, lá bài)</summary>
        Rng TntRng => tntRng ?? (tntRng = new Rng(0x7a19 + nid));

        /* ---------------- Vào phó bản ---------------- */

        /// <summary>Số lượt đã vào hôm nay (GMT+7), gộp hai bản</summary>
        public double TntToday => C.Mats[ThaiNhatThap.K_DAY] == Economy.DayOf(C.Epoch) ? C.Mats[ThaiNhatThap.K_N] : 0;
        /// <summary>Tiên Phong của bản mode ở thành đang đứng; null khi thành này không có</summary>
        static string TntNpcId(string map, int mode) => map + (mode == ThaiNhatThap.HERO ? "_tnt_mgy" : "_tnt_yzb");

        /// <summary>
        /// Vì sao chưa vào được bản mode; null là vào được (tyfunctions.lua dòng 858 tới 950): đứng gần Tiên Phong của bản đó, ai trong đội cũng
        /// từ cấp 90 và đã vào lưu phái; bản Thường đội 1 tới 8 người; bản Anh Hùng 4 tới 8 người thuộc 4 lưu phái trở lên, chỉ thứ Tư, thứ
        /// Bảy, Chủ nhật; chưa đủ 16 lượt hôm nay; vé tkl: đội trưởng 4 Thiên Kiêu Lệnh, không thì 20 tinh lực của người chơi
        /// </summary>
        public string TntWhy(int mode, bool tkl)
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(TntNpcId(Map.Def.Id, mode))) return mode == ThaiNhatThap.HERO ? "Phải đứng gần Tiên Phong Mộc Quế Anh." : "Phải đứng gần Tiên Phong Dương Tôn Bảo.";
            if (C.Lvl < ThaiNhatThap.ENTER_LVL || Allies.Exists(a => a.Lvl < ThaiNhatThap.ENTER_LVL)) return $"Mọi người trong đội phải từ cấp {Js.Num(ThaiNhatThap.ENTER_LVL)}.";
            if (string.IsNullOrEmpty(C.Sect) || C.Sect == "tanthu") return "Phải gia nhập môn phái mới vào được.";
            if (mode == ThaiNhatThap.HERO)
            {
                if (Allies.Count + 1 < ThaiNhatThap.HERO_MIN) return $"Bản Anh Hùng cần đội {ThaiNhatThap.HERO_MIN} tới {ThaiNhatThap.PARTY_MAX} người (tính cả đồng đội).";
                if (YvRoutes() < ThaiNhatThap.HERO_ROUTES) return $"Bản Anh Hùng cần từ {ThaiNhatThap.HERO_ROUTES} lưu phái khác nhau, đội có {YvRoutes()}.";
                if (!ThaiNhatThap.HeroDay(Economy.DayOf(C.Epoch))) return "Bản Anh Hùng chỉ mở thứ Tư, thứ Bảy, Chủ nhật.";
            }
            if (TntToday >= ThaiNhatThap.DAY_MAX) return $"Hôm nay đã vào đủ {Js.Num(ThaiNhatThap.DAY_MAX)} lượt.";
            if (tkl) return TklHave() < ThaiNhatThap.TKL ? $"Thiên Kiêu Lệnh mang theo trên người không đủ {Js.Num(ThaiNhatThap.TKL)}!" : null;
            return TinhLucWhy(ThaiNhatThap.ENERGY);
        }

        /// <summary>Vào bản mode: trả vé, tính một lượt, cả đội sang map 6075 ở khu chuẩn bị đầu; Thanh Thanh Cô Nương đứng ở khu chết</summary>
        public bool EnterTnt(int mode, bool tkl)
        {
            var why = TntWhy(mode, tkl); if (why != null) { Log(why, "bad"); return false; }
            if (tkl) TklPay(ThaiNhatThap.TKL); else TinhLucUse(ThaiNhatThap.ENERGY);
            double day = Economy.DayOf(C.Epoch);
            if (C.Mats[ThaiNhatThap.K_DAY] != day) { C.Mats[ThaiNhatThap.K_DAY] = day; C.Mats[ThaiNhatThap.K_N] = 0; }
            C.Mats[ThaiNhatThap.K_N] = C.Mats[ThaiNhatThap.K_N] + 1;
            string town = Map.Def.Id; var ex = ThaiNhatThapGen.TOWNS.TryGetValue(town, out var tp) ? new Pt(tp[4], tp[5]) : new Pt(Player.X, Player.Y);
            var d = new DungeonState { Id = ThaiNhatThap.ID, Stage = 0, Lvl = 80, MobLvl = 80, Back = town, BackAt = ex, Tnt = new TntState { Mode = mode, Routes = YvRoutes() } };
            Stop(); Channel = null;
            Dungeon = null; Enter(ThaiNhatThapGen.MAP, new Pt(ThaiNhatThapGen.ENTRY[0], ThaiNhatThapGen.ENTRY[1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            d.Tnt.JjgId = TntProp(d, ThaiNhatThap.M_JJG, ThaiNhatThap.N_JJG, ThaiNhatThapGen.JJG).Id;
            Log($"Vào {ThaiNhatThap.NAME} bản {ThaiNhatThap.ModeName(mode)} (lượt {Js.Num(C.Mats[ThaiNhatThap.K_N])}/{Js.Num(ThaiNhatThap.DAY_MAX)} hôm nay). Đội có {d.Tnt.Routes} lưu phái; cả phó bản tối đa {Js.Num(ThaiNhatThap.MISSION / 60)} phút.", "quest");
            TntPrep(d, 0);
            return true;
        }

        /* ---------------- Dựng NPC ---------------- */

        readonly Dictionary<string, MobDef> tntDefs = new Dictionary<string, MobDef>();
        /// <summary>MobDef của mẫu key (ThaiNhatThapGen.MOBS) với tên hiện name; prop là vật, NPC phe ta (không đánh, không đi)</summary>
        MobDef TntDef(string key, string name, bool prop)
        {
            string k = key + "|" + name + (prop ? "#vat" : ""); if (tntDefs.TryGetValue(k, out var def)) return def;
            var t = ThaiNhatThapGen.MOBS[key];
            bool beast = t.Res.Contains("兽") || t.Res.Contains("蘑菇") || t.Res == "避雷针" || t.Res == "荒火鎏金刀";
            def = new MobDef
            {
                Id = "tnt_" + t.Row + (prop ? "_vat" : ""), Name = name,
                Look = new Look { Body = beast ? "beast" : "human", Model = t.Model, Scale = Math.Min(1.8, t.Hk * (t.Boss == 2 && !prop ? 1.2 : 1)) },
                Hp = 1, Atk = prop ? 0 : 1, Spd = prop || t.Spd <= 0 ? 0 : Math.Min(4.5, 2.2 + 0.08 * t.Spd), Range = 1.3, AtkCd = prop ? 99 : 1.1, Xp = 0,
                Aggro = prop ? 0 : 14, Elem = t.AtkSeries >= 1 && t.AtkSeries <= 5 ? Attrs.ELEMS[t.AtkSeries - 1] : "vo", Boss = !prop && t.Boss == 2,
                EleAtk = t.EleAtk, EleDef = t.EleDef, CritPt = t.CritPt, CritDmg = t.CritDmg, AntiCrit = t.AntiCrit, AntiCritD = t.AntiCritD,
                PhaDich = t.PhaDich, VoCu = t.VoCu, Recover = t.Recover, FastRec = t.FastRec,
            };
            tntDefs[k] = def; return def;
        }
        /// <summary>Dựng quái mẫu key tên name ở (x, y) với chỉ số tuyệt đối của mẫu (thủ ngoại, thủ nội riêng; mẫu mang vòng sáng 1336 thì miễn khống chế)</summary>
        Actor TntSpawn(DungeonState d, string key, string name, double x, double y)
        {
            var t = ThaiNhatThapGen.MOBS[key];
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(TntDef(key, name, false), d.MobLvl, p.X, p.Y, false, false); var st = m.St;
            st.HpMax = Math.Max(1, t.Hp); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = t.Def; st.PdefP = Math.Min(0.99, t.DefP / 100); st.Mdef = t.MDef; st.MdefP = Math.Min(0.99, t.MDefP / 100); st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
            // Vòng sáng 1336 (NPC光环持续.lua): miễn trạng thái khống chế, miễn đẩy lùi; tỏa Boss tiêu phòng quanh mình (Game.BossAura)
            if (t.Aura > 0) NpcAuraOn(m);
            d.Mine.Add(m.Id); return m;
        }
        /// <summary>NPC phe ta, vật (Tiên Phong, Thanh Thanh, rương, Cột Thu Lôi, nấm): không nhận đòn, không ai đánh</summary>
        Actor TntProp(DungeonState d, string key, string name, double[] at)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]);
            var m = MkMob(TntDef(key, name, true), d.MobLvl, p.X, p.Y, false, false); m.Dir = 0.6;
            d.Props.Add(m.Id); d.Mine.Add(m.Id); return m;
        }
        /// <summary>Quái này là vật, NPC phe ta hay quái không giết được lúc này của Thái Nhất Tháp</summary>
        public bool TntIsProp(Actor m) => InTnt && m != null && (Dungeon.Props.Contains(m.Id) || Dungeon.Tnt.Unkill.Contains(m.Id));
        /// <summary>Xóa một quái của ải khỏi map và mọi danh sách</summary>
        void TntRemove(DungeonState d, double id)
        {
            Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); d.Props.Remove(id);
            var v = d.Tnt; v.Adds.Remove(id); v.Life.Remove(id); v.Kind.Remove(id); v.Step.Remove(id); v.Unkill.Remove(id); v.Chests.Remove(id); v.Born.Remove(id);
        }
        /// <summary>Dọn quái của ải (giữ Thanh Thanh Cô Nương; keepChests: giữ rương)</summary>
        void TntClearMobs(DungeonState d, bool keepChests)
        {
            var v = d.Tnt; var keep = new HashSet<double> { v.JjgId };
            if (keepChests) { foreach (var c in v.Chests) keep.Add(c); if (v.KimId != 0) keep.Add(v.KimId); }
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && !keep.Contains(m.Id));
            d.Mine.RemoveWhere(id => !keep.Contains(id)); d.Props.RemoveWhere(id => !keep.Contains(id));
            v.Adds.Clear(); v.Life.Clear(); v.Kind.Clear(); v.Step.Clear(); v.Unkill.Clear(); v.Picked.Clear(); v.Bombs.Clear(); v.TrapAt.Clear();
            v.Storms.Clear(); v.Fires.Clear(); v.Born.Clear();
            if (!keepChests) { v.Chests.Clear(); v.KimId = 0; v.KimOpened = false; v.FreeLeft = 0; v.PaidUsed = 0; }
            v.BossId = v.Boss2Id = 0; v.GuideId = v.Guide2Id = 0;
            Zones.RemoveAll(z => !z.Friendly);
        }
        /// <summary>Đặt một người cạnh chỗ at; revive: gục thì đứng dậy đủ máu</summary>
        void TntPlace(Actor a, double[] at, bool revive)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)), at[1] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)))) ?? new Pt(at[0], at[1]);
            a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>();
            if (revive && (a.Hp <= 0 || a.State == "dead")) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; }
            if (a == Player) { Order = null; Queued = null; }
        }
        /// <summary>Dời cả đội tới at (server SetPos cả đội khi đổi pha), người gục đứng dậy</summary>
        void TntMoveTeam(double[] at)
        {
            TntPlace(Player, at, true); foreach (var a in Allies) TntPlace(a, at, true);
            Dungeon.Tnt.InDeath = false;
        }
        static double[] TntStart(int st) => st <= 0 ? ThaiNhatThapGen.ENTRY : ThaiNhatThapGen.START[st];

        /* ---------------- Nhịp ải ---------------- */

        /// <summary>
        /// Bước chuẩn bị của ải st (0 là khu chuẩn bị đầu): dọn ải, dời cả đội tới đầu ải, dựng Mộc Quế Anh (nói chuyện) và Dương Tôn Bảo; tối đa 5
        /// phút, quá giờ thì đóng phó bản
        /// </summary>
        void TntPrep(DungeonState d, int st)
        {
            var v = d.Tnt; d.Stage = st; d.Done = false; d.BossUp = false; d.BossId = 0;
            TntClearMobs(d, false);
            v.Phase = "prep"; v.PhaseLeft = st == 0 ? ThaiNhatThap.PREP0 : ThaiNhatThap.PREP; v.T = 0; v.OutroWait = -1; v.Talked = false;
            v.Mark = 0; v.Wave = 0; v.A = v.B = v.C = -1; v.Cycle = 0; v.Flag = v.Flag2 = false; v.Shield = 0; v.LastHp = 0; v.Perm = null; v.PermAt = 0; v.Nbq = 0; v.NbqCd = 0;
            if (st == 0) { v.GuideId = TntProp(d, ThaiNhatThap.M_GUIDE_MGY, ThaiNhatThap.N_MGY, ThaiNhatThapGen.PREP0_MGY).Id; v.Guide2Id = TntProp(d, ThaiNhatThap.M_GUIDE_YZB, ThaiNhatThap.N_YZB, ThaiNhatThapGen.PREP0_YZB).Id; }
            else
            {
                // Ải 1, 2, 4, 5, 6: hai người đánh cùng (mẫu TaiyiBS, đứng làm vật [Đ]); ải 3: Tiên Phong đứng ở khu chuẩn bị
                bool st3 = st == 3;
                v.GuideId = TntProp(d, st3 ? ThaiNhatThap.M_GUIDE_MGY : ThaiNhatThap.M_ALLY_MGY, ThaiNhatThap.N_MGY, ThaiNhatThapGen.ALLY_MGY[st]).Id;
                v.Guide2Id = TntProp(d, st3 ? ThaiNhatThap.M_GUIDE_YZB : ThaiNhatThap.M_ALLY_YZB, ThaiNhatThap.N_YZB, ThaiNhatThapGen.ALLY_YZB[st]).Id;
            }
            TntMoveTeam(TntStart(st));
            if (st == 0) Log($"{ThaiNhatThap.NAME}: đội trưởng nói với Mộc Quế Anh để vào Phạn Thiên Lâm (tối đa {Js.Num(ThaiNhatThap.PREP0 / 60)} phút).", "quest");
            else Log($"Ải {st} {ThaiNhatThap.STAGE_NAME[st]}: {ThaiNhatThap.SAY_OPEN} (tối đa {Js.Num(ThaiNhatThap.PREP / 60)} phút).", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Vì sao chưa mở ải (hay vào ải 1 ở khu chuẩn bị đầu) được; null là được: đang chuẩn bị, còn sống, đứng gần Mộc Quế Anh</summary>
        public string TntOpenWhy()
        {
            if (!InTnt) return "Đang không ở trong Thái Nhất Tháp.";
            var v = Dungeon.Tnt; if (v.Phase != "prep") return "Ải đang diễn ra.";
            if (Dead) return "Đang trọng thương.";
            var g = MobAlive(v.GuideId); if (g == null || Dist(Player.X, Player.Y, g.X, g.Y) > ThaiNhatThap.NEAR) return "Đứng gần Mộc Quế Anh mới nói chuyện được.";
            return null;
        }
        /// <summary>Đội trưởng nói với Mộc Quế Anh: ở khu chuẩn bị đầu thì sang ải 1; ở ải thì mở trận 5 phút, thoại mở màn rồi đánh theo kịch bản</summary>
        public bool TntOpen()
        {
            var why = TntOpenWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Tnt;
            if (d.Stage == 0) { TntPrep(d, 1); return true; }
            v.Phase = "fight"; v.PhaseLeft = ThaiNhatThap.FIGHT; v.T = 0;
            Log($"Bạn: Mở ải.", "chat-me");
            Log($"Ải {d.Stage} {ThaiNhatThap.STAGE_NAME[d.Stage]} bắt đầu, {Js.Num(ThaiNhatThap.FIGHT / 60)} phút để vượt ải.", "quest");
            TntStageStart(d);
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>
        /// Mỗi nhịp khi đang ở Thái Nhất Tháp (TickDungeon gọi): đếm 120 phút; vật, quái không giết được luôn đầy máu; chuẩn bị, khu kết thúc quá
        /// giờ thì đóng phó bản; đánh: kịch bản ải, vòng sáng Boss tiêu phòng, boss gục thì thoại kết rồi qua ải, hết 5 phút mà boss còn thì thua
        /// </summary>
        void TickTnt(DungeonState d, double dt)
        {
            var v = d.Tnt ??= new TntState();
            v.MissionLeft -= dt;
            if (v.MissionLeft <= 0) { LeaveDungeon("Kết thúc ải! Hết thời gian của Thái Nhất Tháp, cả đội được đưa về thành."); return; }
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            foreach (var id in v.Unkill) { var um = MobAlive(id); if (um != null) um.Hp = um.St.HpMax; }
            if (v.NbqCd > 0) v.NbqCd = Math.Max(0, v.NbqCd - dt);
            if (v.Phase == "prep" || v.Phase == "end")
            {
                v.PhaseLeft -= dt;
                if (v.PhaseLeft <= 0) { LeaveDungeon(v.Phase == "prep" ? "Đội trưởng thao tác quá giờ, phó bản đóng lại, cả đội được đưa về thành." : $"Đã rời {ThaiNhatThap.NAME}, cả đội được đưa về thành."); return; }
                if (MobAlive(v.GuideId) == null && v.Phase == "prep") v.GuideId = TntProp(d, d.Stage == 3 || d.Stage == 0 ? ThaiNhatThap.M_GUIDE_MGY : ThaiNhatThap.M_ALLY_MGY, ThaiNhatThap.N_MGY, d.Stage == 0 ? ThaiNhatThapGen.PREP0_MGY : ThaiNhatThapGen.ALLY_MGY[d.Stage]).Id;
                return;
            }
            v.PhaseLeft -= dt; v.T += dt;
            BossAura(d.Mine, dt);
            if (v.OutroWait >= 0)
            {
                if ((v.OutroWait -= dt) <= 0) { v.OutroWait = -1; TntPass(d); }
                return;
            }
            TntLife(d, dt);
            TntStage(d, dt);
            if (Dungeon != d || v.Phase != "fight" || v.OutroWait >= 0) return;
            if (v.PhaseLeft <= 0) TntFail(d);
        }

        /// <summary>Quái có hạn hết giờ thì biến mất (Cột Thu Lôi 10 giây, Con Rối 7 giây…)</summary>
        void TntLife(DungeonState d, double dt)
        {
            var v = d.Tnt; if (v.Life.Count == 0) return;
            foreach (var id in new List<double>(v.Life.Keys))
            {
                v.Life[id] -= dt;
                if (v.Life[id] <= 0) TntRemove(d, id);
            }
        }

        /// <summary>Boss của ải đã gục: dọn quái gọi thêm, thoại kết OUTRO_T giây rồi qua ải (Game.ThaiNhatThap.Stages.cs gọi)</summary>
        void TntBossDown(DungeonState d)
        {
            var v = d.Tnt; if (v.OutroWait >= 0) return;
            foreach (var id in new List<double>(v.Adds)) TntRemove(d, id);
            Zones.RemoveAll(z => !z.Friendly);
            d.BossUp = false; v.OutroWait = ThaiNhatThap.OUTRO_T[d.Stage];
            if (v.OutroWait <= 0) { v.OutroWait = -1; TntPass(d); }
        }

        /// <summary>
        /// Qua ải (TY_StagePassed): hồi sinh cả đội, dọn quái, kinh nghiệm theo bảng nhân hệ số lưu phái; ải 5 thu Ngưng Băng Quyết, gieo Hoang Hỏa
        /// Lưu Kim 1%; khu kết thúc 5 phút có rương (ải 1, 2, 4, 5: 1 Rương Đồng + 4 Rương Bạc; ải 3, 6: Kim Rương)
        /// </summary>
        void TntPass(DungeonState d)
        {
            var v = d.Tnt; int st = d.Stage; d.Done = true; d.BossUp = false; d.BossId = 0;
            TntClearMobs(d, false);
            bool hero = v.Mode == ThaiNhatThap.HERO;
            double jx2 = (hero ? ThaiNhatThapCardsGen.XP_HERO : ThaiNhatThapCardsGen.XP_NORMAL)[st] * (1 + VanKiemTrungCards.ROUTE_XP_ADD[Math.Max(0, Math.Min(7, v.Routes - 1))]);
            double xp = WorldBoss.Xp(jx2, C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Vượt ải {st} {ThaiNhatThap.STAGE_NAME[st]} thành công! Nhận {Js.Num(xp)} kinh nghiệm ({v.Routes} lưu phái).", "good");
            if (st == 5)
            {
                v.Nbq = 0;
                if (TntRng.Chance(ThaiNhatThap.HHLJ_P))
                {
                    C.Mats[ThaiNhatThap.HHLJ] = Math.Max(0, C.Mats[ThaiNhatThap.HHLJ]) + 1;
                    Emit(new LootEvent { Kind = "item", Text = "Hoang Hỏa Lưu Kim", N = 1, Q = 4 });
                    Log("Nhận được 1 Hoang Hỏa Lưu Kim!", "good"); Log($"Người chơi {C.Name} vượt ải Nghiệp Nhẫn của {ThaiNhatThap.NAME} nhận được Hoang Hỏa Lưu Kim!", "ht");
                }
            }
            v.Phase = "end"; v.PhaseLeft = ThaiNhatThap.END; v.Fails = 0;
            if (st != 4) TntMoveTeam(ThaiNhatThapGen.END[st]);
            else { if (Dead) TntPlace(Player, ThaiNhatThapGen.START[4], true); foreach (var a in Allies) if (a.Hp <= 0) TntPlace(a, ThaiNhatThapGen.START[4], true); v.InDeath = false; }
            v.GuideId = TntProp(d, ThaiNhatThap.M_GUIDE_MGY, ThaiNhatThap.N_MGY, ThaiNhatThapGen.END_MGY[st]).Id;
            v.Guide2Id = TntProp(d, ThaiNhatThap.M_GUIDE_YZB, ThaiNhatThap.N_YZB, ThaiNhatThapGen.END_YZB[st]).Id;
            var c = ThaiNhatThapGen.CHEST[st];
            if (st == 3 || st == 6)
            {
                var kim = MkMob(VanKiemTrung.ChestMob("tnt_kim_ruong", "Kim Rương", "jx2:passby_dc_zuanshi_box_zuanshi_box_baoxiang:135", 1.1), 1, c[0], c[1], false, false);
                d.Props.Add(kim.Id); d.Mine.Add(kim.Id); v.KimId = kim.Id;
                Log("Xuất hiện Kim Rương: mở rương để cả đội lật bài (mỗi người một lá miễn phí, tối đa 8 lá trả phí 1 Thiên Kiêu Lệnh mỗi lá).", "quest");
            }
            else
            {
                double r = ThaiNhatThap.CHEST_SPREAD;
                var tong = VanKiemTrung.ChestMob("tnt_ruong_dong_" + st, "Rương Đồng", Jx2Npcs.TK_RUONG, 0.7);
                var yin = VanKiemTrung.ChestMob("tnt_ruong_bac_" + st, "Rương Bạc", Jx2Npcs.TK_RUONG, 0.8);
                for (int i = 0; i < 5; i++)
                {
                    var at = PathFind.NearestFree(Map, new Pt(c[0] + TntRng.Range(-r, r), c[1] + TntRng.Range(-r, r))) ?? new Pt(c[0], c[1]);
                    var m = MkMob(i == 0 ? tong : yin, 1, at.X, at.Y, false, false); m.Dir = 0.6;
                    d.Props.Add(m.Id); d.Mine.Add(m.Id); v.Chests.Add(m.Id);
                }
                Log("Xuất hiện 1 Rương Đồng (miễn phí) và 4 Rương Bạc (1 Thiên Kiêu Lệnh mỗi rương); sang ải kế thì rương biến mất.", "quest");
            }
            Log(st < 6 ? ThaiNhatThap.SAY_NEXT : $"Đã vượt qua {ThaiNhatThap.NAME}! Đội trưởng nói với Mộc Quế Anh để rời ải.", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Vượt ải thất bại (hết 5 phút mà boss còn): dọn ải, hồi sinh và hồi đầy cả đội, về bước chuẩn bị của chính ải đó; không mất lượt</summary>
        void TntFail(DungeonState d)
        {
            d.Tnt.Fails++;
            Log($"Vượt ải thất bại (hết giờ). Chuẩn bị đánh lại ải {d.Stage}.", "bad");
            TntPrep(d, d.Stage);
            Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; }
        }

        /// <summary>Vì sao chưa sang ải kế (hay rời phó bản sau ải 6) được; null là được: ở khu kết thúc, còn sống, đứng gần Mộc Quế Anh</summary>
        public string TntNextWhy()
        {
            if (!InTnt) return "Đang không ở trong Thái Nhất Tháp.";
            var v = Dungeon.Tnt; if (v.Phase != "end") return "Chưa vượt ải.";
            if (Dead) return "Đang trọng thương.";
            var g = MobAlive(v.GuideId); if (g == null || Dist(Player.X, Player.Y, g.X, g.Y) > ThaiNhatThap.NEAR) return "Đứng gần Mộc Quế Anh mới nói chuyện được.";
            return null;
        }
        /// <summary>Đội trưởng nói với Mộc Quế Anh ở khu kết thúc: sang bước chuẩn bị của ải kế (rương còn lại biến mất), sau ải 6 thì rời phó bản</summary>
        public bool TntNext()
        {
            var why = TntNextWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon;
            if (d.Stage >= 6) { LeaveDungeon($"Rời {ThaiNhatThap.NAME}."); return true; }
            if (d.Stage == 3) Log("Bạn: Tôi muốn tham gia Thái Nhất Tháp.", "chat-me");
            TntPrep(d, d.Stage + 1); return true;
        }

        /* ---------------- Khu chết ---------------- */

        static bool TntNearDeath(Actor a) => Math.Sqrt((a.X - ThaiNhatThapGen.DEATH[0]) * (a.X - ThaiNhatThapGen.DEATH[0]) + (a.Y - ThaiNhatThapGen.DEATH[1]) * (a.Y - ThaiNhatThapGen.DEATH[1])) <= ThaiNhatThap.DEATH_R;
        /// <summary>Người chơi đang đứng ở khu chết</summary>
        public bool TntAtDeath => InTnt && TntNearDeath(Player);
        /// <summary>Gục trong phó bản (Revive gọi): hồi sinh ở khu chết (SetTempRevPos) lúc đánh; ngoài lúc đánh thì đứng dậy ở chỗ của pha</summary>
        void TntRevive()
        {
            var d = Dungeon; var v = d.Tnt;
            if (v.Phase != "fight") { TntPlace(Player, v.Phase == "end" && d.Stage != 4 ? ThaiNhatThapGen.END[d.Stage] : TntStart(d.Stage), true); Rev++; return; }
            TntPlace(Player, ThaiNhatThapGen.DEATH, true); v.InDeath = true;
            Log($"Hồi sinh ở khu chết. Muốn quay lại trận thì nói với Thanh Thanh Cô Nương ({Js.Num(ThaiNhatThap.BACK_TKL)} Thiên Kiêu Lệnh).", "info");
            Rev++;
        }
        /// <summary>Vì sao chưa quay lại trận được; null là được: ải đang đánh, đứng gần Thanh Thanh Cô Nương, đủ 1 Thiên Kiêu Lệnh</summary>
        public string TntBackWhy()
        {
            if (!InTnt) return "Đang không ở trong Thái Nhất Tháp.";
            var v = Dungeon.Tnt; if (v.Phase != "fight") return "Ải chưa bắt đầu, không cần quay lại trận.";
            if (Dead) return "Đang trọng thương.";
            var j = MobAlive(v.JjgId); if (j == null || Dist(Player.X, Player.Y, j.X, j.Y) > ThaiNhatThap.NEAR) return "Đứng gần Thanh Thanh Cô Nương mới quay lại trận được.";
            if (TklHave() < ThaiNhatThap.BACK_TKL) return "Mang theo trên người Thiên Kiêu Lệnh không đủ!";
            return null;
        }
        /// <summary>"Ta muốn quay lại chiến trường" (jjg_npc.lua): trả 1 Thiên Kiêu Lệnh, hồi đầy, về đầu ải đang đánh</summary>
        public bool TntBack()
        {
            var why = TntBackWhy(); if (why != null) { Log(why, "bad"); return false; }
            TklPay(ThaiNhatThap.BACK_TKL);
            var d = Dungeon; TntPlace(Player, ThaiNhatThapGen.START[d.Stage], true); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; d.Tnt.InDeath = false;
            Log($"Đã trả {Js.Num(ThaiNhatThap.BACK_TKL)} Thiên Kiêu Lệnh, quay lại trận.", "info");
            Rev++; return true;
        }
        /// <summary>Vì sao chưa rời ải ở Thanh Thanh Cô Nương được; null là được: đứng gần nàng</summary>
        public string TntLeaveWhy()
        {
            if (!InTnt) return "Đang không ở trong Thái Nhất Tháp.";
            var j = MobAlive(Dungeon.Tnt.JjgId); if (j == null || Dist(Player.X, Player.Y, j.X, j.Y) > ThaiNhatThap.NEAR) return "Đứng gần Thanh Thanh Cô Nương mới rời ải được.";
            return null;
        }
        public bool TntLeave() { var why = TntLeaveWhy(); if (why != null) { Log(why, "bad"); return false; } LeaveDungeon($"Rời {ThaiNhatThap.NAME}."); return true; }

        /* ---------------- Rương, lật bài ---------------- */

        /// <summary>Rương chưa mở (Đồng, Bạc, Kim) gần người chơi nhất trong 2,5 ô; null khi không có</summary>
        public Actor TntNearChest()
        {
            if (!InTnt) return null; var v = Dungeon.Tnt; Actor best = null; double bd = 2.5;
            var ids = new List<double>(v.Chests); if (v.KimId != 0 && !v.KimOpened) ids.Add(v.KimId);
            foreach (var id in ids) { var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        static bool TntIsYin(Actor m) => m?.Def?.Id != null && m.Def.Id.StartsWith("tnt_ruong_bac", StringComparison.Ordinal);
        /// <summary>Bảng của rương, lá ở ải st (Thường TY_…, Anh Hùng YXTY_…): kind "tong", "yin", "free", "ib"</summary>
        static string TntTable(int mode, int st, string kind)
        {
            bool h = mode == ThaiNhatThap.HERO; int tier = st <= 1 ? 1 : st == 2 ? 2 : 3; int jin = st <= 3 ? 1 : 2;
            switch (kind)
            {
                case "tong": return (h ? "YXTY_tong" : "TY_tong") + tier;
                case "yin": return h ? "YXTY_yin" : "TY_yin";
                case "free": return h ? "YXTY_jin" + jin + "_free" : "TY_free" + jin;
                default: return h ? "YXTY_jin" + jin + "_IB" : "TY_IB" + jin;
            }
        }
        /// <summary>Vì sao chưa mở rương id được; null là được: đứng gần, còn sống, Rương Bạc đủ 1 Thiên Kiêu Lệnh, hành trang còn chỗ</summary>
        public string TntChestWhy(double id)
        {
            if (!InTnt) return "Đang không ở trong Thái Nhất Tháp.";
            var m = MobAlive(id); if (m == null) return "Rương đã bị mở.";
            if (Dist(m.X, m.Y, Player.X, Player.Y) > 2.5) return "Đứng gần rương hơn mới mở được.";
            if (Dead) return "Đang trọng thương.";
            if (TntIsYin(m) && TklHave() < 1) return "Mang theo trên người Thiên Kiêu Lệnh không đủ!";
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Mở rương id (boxes.lua): Rương Đồng miễn phí, Rương Bạc 1 Thiên Kiêu Lệnh, mỗi rương rút một món; Kim Rương mở lật bài cho cả đội</summary>
        public bool TntChest(double id)
        {
            var why = TntChestWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Tnt; var m = MobAlive(id);
            if (id == v.KimId)
            {
                v.KimOpened = true; v.FreeLeft = 1; v.PaidUsed = 0; TntRemove(d, id); v.KimId = id;
                Log("Đã mở Kim Rương: lật một lá miễn phí, thêm tối đa 8 lá trả phí (1 Thiên Kiêu Lệnh mỗi lá).", "quest"); Rev++; return true;
            }
            bool yin = TntIsYin(m);
            if (yin) TklPay(1);
            var t = TntTable(v.Mode, d.Stage, yin ? "yin" : "tong");
            TntRemove(d, id);
            TntGive(TntRoll(t), m.Name, 0);
            Rev++; return true;
        }
        /// <summary>Vì sao chưa lật được lá (paid: lá trả phí); null là được: đã mở Kim Rương, còn lá miễn phí, hay chưa đủ 8 lá trả phí và đủ 1 Thiên Kiêu Lệnh</summary>
        public string TntFlipWhy(bool paid)
        {
            if (!InTnt || !Dungeon.Tnt.KimOpened || Dungeon.Tnt.Phase != "end") return "Chưa mở Kim Rương.";
            var v = Dungeon.Tnt;
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            if (!paid) return v.FreeLeft > 0 ? null : "Đã lật lá miễn phí.";
            if (v.PaidUsed >= 8) return "Đã lật hết 8 lá trả phí.";
            return TklHave() < 1 ? "Mang theo trên người Thiên Kiêu Lệnh không đủ!" : null;
        }
        /// <summary>Lật một lá của Kim Rương: miễn phí theo bảng free, trả phí 1 Thiên Kiêu Lệnh theo bảng IB của ải</summary>
        public bool TntFlip(bool paid)
        {
            var why = TntFlipWhy(paid); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Tnt;
            if (paid) { TklPay(1); v.PaidUsed++; } else v.FreeLeft--;
            TntGive(TntRoll(TntTable(v.Mode, d.Stage, paid ? "ib" : "free")), paid ? "Lá trả phí" : "Lá miễn phí", 0);
            Rev++; return true;
        }

        TntCard TntRoll(string table)
        {
            var t = ThaiNhatThapCardsGen.TABLES[table]; double sum = 0; foreach (var c in t) sum += c.W;
            double x = TntRng.Next() * sum;
            foreach (var c in t) { if (x < c.W) return c; x -= c.W; }
            return t[t.Length - 1];
        }
        /// <summary>Trao một dòng thưởng: món hàng của game, món đồ items.tsv, rút tiếp trong nhóm con, hay báo tên khi game chưa có món đó</summary>
        void TntGive(TntCard c, string from, int depth)
        {
            if (c.Sub != null && depth < 3) { TntGive(TntRoll(c.Sub), from, depth + 1); return; }
            if (c.Tpl != null && Jx2Items.Get(c.Tpl) != null)
            {
                var it = Items.FromTpl(Jx2Items.Get(c.Tpl), C.NextId++, C.Sect); if (c.Bind) it.Bind = true; C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
            }
            else if (c.Id != null)
            {
                var k = Shops.MatKey(c.Id, c.Bind); C.Mats[k] = Math.Max(0, C.Mats[k]) + c.N;
                var look = ItemLooks.Goods(c.Id); string nm = look?.Name ?? c.Name;
                Emit(new LootEvent { Kind = "item", Text = nm, N = c.N, Q = look?.Quality ?? 2 });
                Log($"{from}: nhận được {Js.Num(c.N)} {nm}{(c.Bind ? " (khóa)" : "")}.", "good");
            }
            else Log($"{from}: {c.Name} ×{Js.Num(c.N)} (món này game chưa có).", "info");
            if (c.Global) Log($"Người chơi {C.Name} vượt ải {ThaiNhatThap.NAME} nhận được {c.Name}!", "ht");
        }

        /* ---------------- Ngưng Băng Quyết (ải 5) ---------------- */

        /// <summary>Vì sao chưa dùng được Ngưng Băng Quyết; null là được: đang đánh ải 5, còn viên, hết hồi</summary>
        public string TntNbqWhy()
        {
            if (!InTnt || Dungeon.Stage != 5 || Dungeon.Tnt.Phase != "fight") return "Chỉ dùng được ở ải Nghiệp Nhẫn của Thái Nhất Tháp.";
            var v = Dungeon.Tnt; if (v.Nbq <= 0) return "Không có Ngưng Băng Quyết.";
            if (Dead) return "Đang trọng thương.";
            return v.NbqCd > 0 ? $"Còn {Js.Num(Math.Ceiling(v.NbqCd))} giây mới dùng lại được." : null;
        }
        /// <summary>Dùng Ngưng Băng Quyết (ningbingjue_item.lua): vô địch 4 giây, hồi 8 giây</summary>
        public bool TntNbq()
        {
            var why = TntNbqWhy(); if (why != null) { Log(why, "bad"); return false; }
            var v = Dungeon.Tnt; v.NbqCd = ThaiNhatThap.NBQ_CD;
            AddBuff(Player, new Buff { Id = "tnt_nbq", Name = "Ngưng Băng Quyết", T = ThaiNhatThap.NBQ_INV, Dur = ThaiNhatThap.NBQ_INV, Good = true, Inv = true, Color = "#9ad8ff" });
            Emit(new FxEvent { Fx = "nova", X = Player.X, Y = Player.Y, Dir = 0, R = 1.2, Color = "#9ad8ff" });
            Rev++; return true;
        }

        /// <summary>Đích của auto: chuẩn bị, khu kết thúc thì Mộc Quế Anh; đánh thì boss hay quái gần nhất (bỏ quái không giết được); ở khu chết thì null</summary>
        Pt TntGoal(DungeonState d)
        {
            var v = d.Tnt; if (v.InDeath) return null;
            if (v.Phase != "fight") { var g = MobAlive(v.GuideId); return g == null ? null : new Pt(g.X, g.Y); }
            var b = MobAlive(v.BossId); if (b != null && !v.Unkill.Contains(b.Id)) return new Pt(b.X, b.Y);
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id) || v.Unkill.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, p.X, p.Y); if (q < bd) { bd = q; best = m; } }
            return best == null ? null : new Pt(best.X, best.Y);
        }
    }
}
