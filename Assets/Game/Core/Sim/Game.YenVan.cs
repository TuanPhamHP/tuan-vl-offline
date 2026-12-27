// Kiếm Đãng Yến Vân (Data/YenVan.cs, docs/thiet-ke/kiem-dang-yen-van.md) chạy trên khung phó bản chung (Sim/Game.Dungeon.cs) với
// DungeonState.Id = YenVan.ID; Tàng Kiếm chạy y như cũ. Vòng A3: vào phó bản ở Yến Vân Hoa Thánh Lạc Phi (Thành Đô), điều kiện đội, lượt
// ngày. Vòng A4: nhịp ải như script server, chuẩn bị (đội trưởng nói với NPC dẫn đường để mở ải, quá 5 phút thì đóng phó bản), chiến đấu
// (5 phút, bẫy chặn hai đầu khu, thua thì về bước chuẩn bị của chính ải đó), qua ải (thời gian lật bài rồi tự sang ải kế); gục thì hồi sinh
// ở khu chết, quay lại trận tốn 2 Thiên Kiêu Lệnh; cả phó bản tối đa 60 phút. Vòng A6 tới A10: kịch bản chiêu từng boss chạy bằng bộ chạy
// chung ở Game.YenVan.Script.cs (pha, mốc giây, mốc máu theo Data/YenVanScript.cs). Vòng A11 tới A13: thưởng qua ải, lật bài
// (Game.YenVan.Reward.cs), giao diện lật bài (Runtime/UI/HudYenVan.cs).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Phần riêng của Kiếm Đãng Yến Vân trong DungeonState: độ khó (YenVan.NORMAL, HERO), chế độ Sao chép, giây còn lại của cả phó bản
    /// (YenVan.MISSION), pha của ải ("prep" chuẩn bị, "fight" chiến đấu, "flip" qua ải và lật bài) và giây còn lại của pha, số lưu phái của
    /// đội lúc vào (hệ số kinh nghiệm); NPC dẫn đường, Thanh Thanh Cô Nương (quái làm vật), boss đang sống và pha kế tiếp của kịch bản ải
    /// (NextBoss: chỉ số pha trong YenVanScript.STAGES); người chơi đang ở khu chết sau khi gục trong trận; số lần thua của ải đang đánh
    /// </summary>
    public sealed class YvState
    {
        public int Mode = YenVan.NORMAL; public bool Copy;
        public double MissionLeft = YenVan.MISSION;
        public string Phase = "prep"; public double PhaseLeft = YenVan.PREP;
        public int Routes;
        public double GuideId, JjgId; public readonly List<double> Bosses = new List<double>(); public int NextBoss;
        public bool InDeath; public int Fails;
        /// <summary>Kịch bản boss của trận đang đánh (Game.YenVan.Script.cs); null ngoài lúc chiến đấu</summary>
        public YvRun Run;
        /// <summary>Giao diện lật bài của lần qua ải vừa rồi (Game.YenVan.Reward.cs); null ngoài lúc qua ải</summary>
        public YvFlip Flip;
    }

    public partial class Game
    {
        /// <summary>Đang ở trong Kiếm Đãng Yến Vân</summary>
        public bool InYenVan => Dungeon != null && Dungeon.Id == YenVan.ID;

        /// <summary>Map của ải đang đứng: Kiếm Đãng cả năm ải chung một map (mẫu 8013), Tàng Kiếm mỗi ải một map</summary>
        static string DunMap(DungeonState d) => d.Id == MatThat.ID ? MatThatGen.ROOM[d.Mt.Fi] : d.Id == SatThu.STD_ID ? MatThatGen.STD_MAP : d.Id == YenVan.ID ? YenVanGen.MAP : d.Id == VanKiemTrung.ID ? VanKiemTrungGen.MAP : d.Id == ThaiNhatThap.ID ? ThaiNhatThapGen.MAP : d.Id == LuongSon.ID ? LuongSonGen.MAP : d.Id == DiaHuyenCung.ID ? DiaHuyenCungGen.MAP : d.Id == ThongThien.ID ? ThongThienGen.MAP : d.Id == ThaiHu.ID ? ThaiHuGen.MAP : TangKiemGen.MAP[d.Stage];
        /// <summary>Ải cuối của phó bản (Kiếm Đãng: ải 5, Sao chép là ải riêng; Tàng Kiếm: ải cuối đang mở)</summary>
        static int DunLast(DungeonState d) => d.Id == YenVan.ID ? (d.Yv != null && d.Yv.Copy ? YenVan.COPY_STAGE : YenVan.LAST) : d.Id == VanKiemTrung.ID ? VanKiemTrungCards.STAGES : d.Id == ThaiNhatThap.ID || d.Id == LuongSon.ID ? 6 : d.Id == DiaHuyenCung.ID ? DiaHuyenCung.ST_XX : d.Id == ThongThien.ID ? ThongThien.HIDDEN : d.Id == ThaiHu.ID ? 8 : TangKiem.LAST_STAGE;

        /* ---------------- Vòng A3: vào phó bản ---------------- */

        /// <summary>Số lượt đã vào hôm nay (GMT+7), tính chung mọi chế độ</summary>
        public double YenVanToday => C.Mats[YenVan.K_DAY] == Economy.DayOf(C.Epoch) ? C.Mats[YenVan.K_N] : 0;

        /// <summary>Lưu phái của người chơi hay một đồng đội: nhánh JX2 (phái chưa chọn nhánh, Tân Thủ thì null: chưa vào lưu phái)</summary>
        static string RouteOf(string sect, string branch)
        {
            if (string.IsNullOrEmpty(sect) || sect == "tanthu" || Skills.NeedBranch(sect, branch)) return null;
            return string.IsNullOrEmpty(branch) ? sect : sect + "/" + branch;
        }

        /// <summary>Số lưu phái khác nhau trong đội, tính người chơi và đồng đội bot (chủ dự án chốt: theo nhánh JX2 của từng người)</summary>
        public int YvRoutes()
        {
            var h = new HashSet<string>(); var r = RouteOf(C.Sect, C.Branch); if (r != null) h.Add(r);
            foreach (var a in Allies) { var b = AllyDef(a); var ra = b == null ? null : RouteOf(b.Sect, b.Branch); if (ra != null) h.Add(ra); }
            return h.Count;
        }

        /// <summary>
        /// Lý do không vào được Kiếm Đãng Yến Vân độ khó mode; null là vào được. Điều kiện (head.lua tOptions, chủ dự án chốt 25/12/2026): đứng
        /// cạnh Lạc Phi ở Thành Đô, đội 4 tới 8 người, ai cũng đã vào lưu phái, từ 4 lưu phái khác nhau, mọi người đủ cấp (Thường 95, Anh Hùng
        /// 100), còn lượt trong ngày
        /// </summary>
        public string YenVanWhy(int mode)
        {
            if (mode != YenVan.NORMAL && mode != YenVan.HERO) return "Không có độ khó này.";
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null) return "Đang thử võ công, kết thúc thử rồi hãy vào.";
            if (Duel != null || Bf != null) return "Đang bận việc khác.";
            var n = World.Npc(YenVan.NPC_ID);
            if (n == null || Map.Def.Id != n.Map || Dist(Player.X, Player.Y, n.X, n.Y) > YenVan.NEAR + 2) return "Phải tới gặp Yến Vân Hoa Thánh Lạc Phi ở Thành Đô.";
            int size = Allies.Count + 1;
            if (size < YenVan.PARTY_MIN) return $"Phải tổ đội vào, đội từ {YenVan.PARTY_MIN} người (gõ \"pt đi yến vân\" để lập đội).";
            if (size > YenVan.PARTY_MAX) return $"Đội tối đa {YenVan.PARTY_MAX} người.";
            if (RouteOf(C.Sect, C.Branch) == null) return "Phải gia nhập lưu phái mới vào được.";
            foreach (var a in Allies) { var b = AllyDef(a); if (b == null || RouteOf(b.Sect, b.Branch) == null) return $"{a.Name} chưa gia nhập lưu phái."; }
            int routes = YvRoutes(); if (routes < YenVan.ROUTE_MIN) return $"Trong đội phải có {YenVan.ROUTE_MIN} lưu phái trở lên (đang có {routes}).";
            double need = YenVan.LvlOf(mode);
            if (C.Lvl < need) return $"Bản {YenVan.ModeName(mode)} cần cấp {Js.Grp(need)} trở lên.";
            foreach (var a in Allies) if (a.Lvl < need) return $"{a.Name} chưa tới cấp {Js.Grp(need)} để vào bản {YenVan.ModeName(mode)}.";
            if (YenVanToday >= YenVan.DAY_MAX) return $"Hôm nay đã vào {YenVan.NAME} {YenVan.DAY_MAX} lần, mai hãy quay lại.";
            return null;
        }

        /// <summary>Vào Kiếm Đãng Yến Vân độ khó mode cùng cả đội: tính một lượt, đưa cả đội vào khu ải 1 của map 8013, bắt đầu bước chuẩn bị</summary>
        public bool EnterYenVan(int mode)
        {
            var why = YenVanWhy(mode); if (why != null) { Log(why, "bad"); return false; }
            double day = Economy.DayOf(C.Epoch);
            if (C.Mats[YenVan.K_DAY] != day) { C.Mats[YenVan.K_DAY] = day; C.Mats[YenVan.K_N] = 0; }
            C.Mats[YenVan.K_N] = C.Mats[YenVan.K_N] + 1;
            var d = new DungeonState { Id = YenVan.ID, Stage = 1, Lvl = WorldBoss.LVL, MobLvl = WorldBoss.LVL, Back = YenVanGen.TOWN, BackAt = new Pt(YenVanGen.EXIT[0], YenVanGen.EXIT[1]), Yv = new YvState { Mode = mode, Routes = YvRoutes() } };
            Stop(); Channel = null;
            Dungeon = null; Enter(YenVanGen.MAP, new Pt(YenVanGen.ZONE[0][0], YenVanGen.ZONE[0][1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            d.Yv.JjgId = YvProp(d, "jjg", YenVanGen.NPC["jjg:0"]).Id;
            Log($"Vào {YenVan.NAME} bản {YenVan.ModeName(mode)}, lượt {Js.Grp(C.Mats[YenVan.K_N])}/{YenVan.DAY_MAX} hôm nay. Đội có {d.Yv.Routes} lưu phái; cả phó bản tối đa {Js.Grp(YenVan.MISSION / 60)} phút.", "quest");
            YvPrep(d, 1);
            return true;
        }

        /* ---------------- Vòng A4: nhịp ải ---------------- */

        readonly Dictionary<string, MobDef> yvDefs = new Dictionary<string, MobDef>();
        /// <summary>
        /// MobDef của một mẫu NPC phó bản (khóa YenVanGen.MOBS) cho nhân vật npc (khóa YenVan.NPC): tên hiển thị của nhân vật, hệ theo cột hệ công
        /// của server (1 Kim … 5 Thổ), tốc chạy đổi như gen_npcs.py, model và tỉ lệ dáng của client; chỉ số tuyệt đối gán lúc dựng (YvSpawn)
        /// </summary>
        MobDef YvDef(string key, string npc)
        {
            if (yvDefs.TryGetValue(key, out var def)) return def;
            var t = YenVanGen.MOBS[key]; bool prop = t.Kind != 0;
            def = new MobDef
            {
                // Model của client (vòng A5, YenVanGen do gen_yenvan.py sinh): người là thân "human", vật, quạ, kiến là "beast"; boss to gấp 1,3 như boss map
                Id = "yv_" + t.Row, Name = YenVan.NPC.TryGetValue(npc, out var nm) ? nm : key,
                Look = new Look { Body = prop || t.Res == "黑鸦" || t.Res == "黑蚁" ? "beast" : "human", Model = t.Model, Scale = Math.Min(1.8, t.Hk * (t.Boss == 2 && !prop ? 1.3 : 1)) },
                Hp = 1, Atk = prop ? 0 : 1, Spd = prop ? 0 : Math.Min(4.5, 2.2 + 0.08 * t.Spd), Range = 1.3, AtkCd = prop ? 99 : 1.1, Xp = 0,
                Aggro = prop ? 0 : 12, Elem = t.AtkSeries >= 1 && t.AtkSeries <= 5 ? Attrs.ELEMS[t.AtkSeries - 1] : "vo", Boss = !prop && t.Boss == 2,
                EleAtk = t.EleAtk, EleDef = t.EleDef, CritPt = t.CritPt, CritDmg = t.CritDmg, AntiCrit = t.AntiCrit, AntiCritD = t.AntiCritD,
                PhaDich = t.PhaDich, VoCu = t.VoCu, Recover = t.Recover, FastRec = t.FastRec,
            };
            yvDefs[key] = def; return def;
        }

        /// <summary>Dựng nhân vật npc của phó bản ở chỗ at với chỉ số tuyệt đối của mẫu server (độ khó của phó bản); ghi vào quái của phó bản</summary>
        Actor YvSpawn(DungeonState d, string npc, double[] at)
        {
            var key = YenVan.MobKey(npc, d.Yv.Mode, d.Yv.Copy); var t = YenVanGen.MOBS[key];
            var p = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]);
            var m = MkMob(YvDef(key, npc), WorldBoss.LVL, p.X, p.Y, false, false); var st = m.St;
            if (t.Kind == 0)
            {
                st.HpMax = Math.Round(t.Hp * YenVan.HP_K); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
                st.Pdef = st.Mdef = t.Def; st.PdefP = st.MdefP = t.DefP / 100; st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
                // Vòng sáng 1336 của mẫu (Game.ThaiNhatThap.Stages.cs NpcAuraOn): miễn khống chế, Boss tiêu phòng quanh mình
                if (t.Aura > 0) NpcAuraOn(m, t.Aura);
            }
            d.Mine.Add(m.Id); return m;
        }

        /// <summary>NPC phe ta, vật của phó bản (dẫn đường, Thanh Thanh Cô Nương): quái làm vật, không nhận đòn, đồng đội và auto không đánh</summary>
        Actor YvProp(DungeonState d, string npc, double[] at)
        {
            var key = YenVan.MobKey(npc, d.Yv.Mode, d.Yv.Copy); var t = YenVanGen.MOBS[key];
            var def = YvDef(key, npc);
            if (def.Atk > 0) { def = YvPropDef(key, npc, def); }
            var p = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]);
            var m = MkMob(def, WorldBoss.LVL, p.X, p.Y, false, false); m.Dir = 0.6;
            d.Props.Add(m.Id); d.Mine.Add(m.Id); return m;
        }
        /// <summary>Bản làm vật của nhân vật phe ta có mẫu đánh được (Thanh Diên, Đường Lộng Nguyệt… là NPC phe ta, đứng làm vật ở bước chuẩn bị)</summary>
        MobDef YvPropDef(string key, string npc, MobDef src)
        {
            string k = key + "#vat"; if (yvDefs.TryGetValue(k, out var def)) return def;
            def = new MobDef { Id = src.Id + "_vat", Name = src.Name, Look = src.Look, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
            yvDefs[k] = def; return def;
        }
        /// <summary>Quái này là NPC phe ta, vật của Kiếm Đãng (giao diện vẽ tên không cấp, không thanh máu)</summary>
        public bool YvIsNpc(Actor m) => InYenVan && m != null && Dungeon.Props.Contains(m.Id);

        /// <summary>Pha chuẩn bị của ải st: dọn boss của ải, dựng NPC dẫn đường, đưa người ở khu chết, người gục về khu ải, đặt 5 phút</summary>
        void YvPrep(DungeonState d, int st)
        {
            var y = d.Yv; d.Stage = st; d.Done = false; d.BossUp = false; d.BossId = 0; y.Flip = null;
            YvRunEnd(d); YvClearMobs(d);
            y.Phase = "prep"; y.PhaseLeft = YenVan.PREP; y.NextBoss = 0;
            string g = YenVan.GUIDE[st]; var gp = YenVanGen.NPC.TryGetValue(g + ":0" + st + "_1", out var q) ? q : YenVanGen.ZONE[st - 1];
            y.GuideId = YvProp(d, g, gp).Id;
            // Người ở khu chết, người gục được kéo về khu ải (đồng đội dậy đủ máu)
            var z = YenVanGen.ZONE[st - 1];
            if (Dead || y.InDeath || Dist(Player.X, Player.Y, z[0], z[1]) > 30) YvPlace(Player, z, true);
            foreach (var a in Allies) { if (a.Hp <= 0 || Dist(a.X, a.Y, z[0], z[1]) > 30) YvPlace(a, z, true); }
            y.InDeath = false;
            Log($"Ải {st} {YenVan.STAGE_NAME[st]}: đội trưởng nói chuyện với {YenVan.NPC[g]} để mở ải (tối đa {Js.Grp(YenVan.PREP / 60)} phút).", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Đặt một người (người chơi, đồng đội) cạnh chỗ at; revive: gục thì đứng dậy đủ máu</summary>
        void YvPlace(Actor a, double[] at, bool revive)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)), at[1] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)))) ?? new Pt(at[0], at[1]);
            a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>();
            if (revive && (a.Hp <= 0 || a.State == "dead")) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; }
            if (a == Player) { Order = null; Queued = null; }
        }

        /// <summary>Dọn boss, quái gọi và NPC dẫn đường của ải (giữ Thanh Thanh Cô Nương)</summary>
        void YvClearMobs(DungeonState d)
        {
            var y = d.Yv;
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && m.Id != y.JjgId);
            d.Mine.RemoveWhere(id => id != y.JjgId); d.Props.RemoveWhere(id => id != y.JjgId); y.Bosses.Clear(); y.GuideId = 0;
        }

        /// <summary>Vì sao chưa mở ải được; null là mở được: đang ở bước chuẩn bị, còn sống, đứng gần NPC dẫn đường</summary>
        public string YvOpenWhy()
        {
            var d = Dungeon; if (d == null || d.Id != YenVan.ID) return "Đang không ở trong Kiếm Đãng Yến Vân.";
            if (d.Yv.Phase != "prep") return "Ải đang diễn ra.";
            if (Dead) return "Đang trọng thương.";
            var g = MobAlive(d.Yv.GuideId); if (g == null || Dist(Player.X, Player.Y, g.X, g.Y) > YenVan.NEAR) return $"Đứng gần {YenVan.NPC[YenVan.GUIDE[d.Stage]]} mới mở ải được.";
            return null;
        }

        /// <summary>Đội trưởng mở ải: sang pha chiến đấu 5 phút, boss đầu của ải ra ở chỗ chiến đấu của server</summary>
        public bool YvOpen()
        {
            var why = YvOpenWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var y = d.Yv;
            y.Phase = "fight"; y.PhaseLeft = YenVan.FIGHT; y.NextBoss = 0; y.Run = new YvRun();
            Log(y.Copy ? "Bạn: Mở hình thức Sao chép." : $"Bạn: Mở ải {d.Stage}.", "chat-me");
            YvNextPhase(d);
            // Sao chép (vòng A15, Game.YenVan.Copy.cs): cả đội mang Chân Thiên Thần hạ phàm 5 phút
            if (y.Copy) YvGodOn(d);
            Log($"Ải {d.Stage} {YenVan.STAGE_NAME[d.Stage]} bắt đầu, {Js.Grp(YenVan.FIGHT / 60)} phút để vượt ải.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Người chơi đang đứng ở khu chết (vòng YenVan.DEATH_R ô quanh chỗ hồi sinh)</summary>
        public bool YvAtDeath => InYenVan && Dist(Player.X, Player.Y, YenVanGen.DEATH[0], YenVanGen.DEATH[1]) <= YenVan.DEATH_R;

        /// <summary>Gục trong phó bản (Revive gọi thay cho hồi sinh tại chỗ hay về thành): đứng dậy đủ máu ở khu chết cạnh Thanh Thanh Cô Nương</summary>
        void YvRevive()
        {
            var d = Dungeon;
            // Ngoài lúc chiến đấu (chuẩn bị, qua ải) thì đứng dậy ngay ở khu ải
            if (d.Yv.Phase != "fight") { YvPlace(Player, YenVanGen.ZONE[Math.Min(d.Stage, YenVanGen.ZONE.Length) - 1], true); Rev++; return; }
            YvPlace(Player, YenVanGen.DEATH, true); d.Yv.InDeath = true;
            Log($"Hồi sinh ở khu chết. Muốn quay lại trận thì nói với Thanh Thanh Cô Nương ({Js.Grp(YenVan.BACK_COST)} Thiên Kiêu Lệnh).", "info");
            Rev++;
        }
        /// <summary>Người này đứng ở khu chết</summary>
        static bool YvNearDeath(Actor a) => Math.Sqrt((a.X - YenVanGen.DEATH[0]) * (a.X - YenVanGen.DEATH[0]) + (a.Y - YenVanGen.DEATH[1]) * (a.Y - YenVanGen.DEATH[1])) <= YenVan.DEATH_R;

        /// <summary>Vì sao chưa quay lại trận được; null là được: ải đang đánh, đứng ở khu chết gần Thanh Thanh Cô Nương, đủ 2 Thiên Kiêu Lệnh</summary>
        public string YvBackWhy()
        {
            var d = Dungeon; if (d == null || d.Id != YenVan.ID) return "Đang không ở trong Kiếm Đãng Yến Vân.";
            if (d.Yv.Phase != "fight") return "Ải chưa bắt đầu, không cần quay lại trận.";
            if (Dead) return "Đang trọng thương.";
            var j = MobAlive(d.Yv.JjgId); if (j == null || Dist(Player.X, Player.Y, j.X, j.Y) > YenVan.NEAR) return "Đứng gần Thanh Thanh Cô Nương mới quay lại trận được.";
            if (TklHave() < YenVan.BACK_COST) return "Thiên Kiêu Lệnh mang theo trên người không đủ!";
            return null;
        }

        /// <summary>Quay lại trận (jjg_npc.lua JJG_Back2Fight): trả 2 Thiên Kiêu Lệnh (lệnh khóa trước), đầy máu, đứng giữa khu ải</summary>
        public bool YvBack()
        {
            var why = YvBackWhy(); if (why != null) { Log(why, "bad"); return false; }
            var m = C.Mats; string lk = Shops.LOCK + ThuongHai.TKL;
            for (int i = 0; i < YenVan.BACK_COST; i++) { if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[ThuongHai.TKL] = m[ThuongHai.TKL] - 1; }
            var d = Dungeon; YvPlace(Player, YenVanGen.TRAP_RESET[d.Stage], true); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; d.Yv.InDeath = false;
            Log($"Đã trả {Js.Grp(YenVan.BACK_COST)} Thiên Kiêu Lệnh, quay lại trận.", "info");
            Rev++; return true;
        }

        /// <summary>
        /// Mỗi nhịp khi đang ở Kiếm Đãng (TickDungeon gọi sau khi xét đổi map): đếm 60 phút của cả phó bản; vật đứng yên đầy máu; theo pha:
        /// chuẩn bị quá 5 phút thì đóng phó bản; chiến đấu xét bẫy, boss gục, thua; qua ải hết giờ lật bài thì sang ải kế, ải cuối thì về thành
        /// </summary>
        void TickYv(DungeonState d, double dt)
        {
            var y = d.Yv ??= new YvState();
            y.MissionLeft -= dt;
            if (y.MissionLeft <= 0) { LeaveDungeon($"Hết {Js.Grp(YenVan.MISSION / 60)} phút, {YenVan.NAME} đóng lại, cả đội được đưa về thành."); return; }
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            y.PhaseLeft -= dt;
            if (y.Phase == "prep")
            {
                if (y.PhaseLeft <= 0) { LeaveDungeon("Đội trưởng thao tác quá giờ, phó bản đóng lại, cả đội được đưa về thành."); return; }
                // NPC dẫn đường mất (không nên có) thì dựng lại để đội trưởng còn mở được ải
                if (MobAlive(y.GuideId) == null) { string g = YenVan.GUIDE[d.Stage]; y.GuideId = YvProp(d, g, YenVanGen.NPC.TryGetValue(g + ":0" + d.Stage + "_1", out var q) ? q : YenVanGen.ZONE[d.Stage - 1]).Id; }
                return;
            }
            if (y.Phase == "flip")
            {
                if (y.PhaseLeft > 0) return;
                if (d.Stage < DunLast(d)) YvPrep(d, d.Stage + 1);
                else LeaveDungeon($"Đã vượt qua {YenVan.NAME}, cả đội được đưa về thành.");
                return;
            }
            // Chiến đấu: bẫy chặn hai đầu khu đẩy người về giữa khu
            if (YenVanGen.TRAP.TryGetValue(d.Stage, out var tr) && YenVanGen.TRAP_RESET.TryGetValue(d.Stage, out var rs))
            {
                if (!Dead && !y.InDeath && YvOnTrap(tr, Player)) { YvPlace(Player, rs, false); Log("Không được rời khu ải khi đang chiến đấu.", "bad"); }
                foreach (var a in Allies) if (a.Hp > 0 && YvOnTrap(tr, a)) YvPlace(a, rs, false);
            }
            // Vòng sáng Boss tiêu phòng của mẫu mang chiêu 1336 (chủ dự án chốt 25/12/2026 làm đúng server)
            BossAura(d.Mine, dt);
            // Kịch bản boss theo mốc giây, mốc máu (Game.YenVan.Script.cs)
            YvScriptTick(d, dt); if (Dungeon != d || y.Phase != "fight") return;
            YvGodTick();
            // Hạ hết boss của pha: sang pha kế (ải 3 có bốn pha); hết pha thì qua ải
            y.Bosses.RemoveAll(id => MobAlive(id) == null);
            if (y.Bosses.Count == 0 && !YvNextPhase(d)) { YvClear(d); return; }
            if (y.Bosses.Count > 0 && (MobAlive(d.BossId) == null)) d.BossId = y.Bosses[0];
            // Thua: hết 5 phút, hay cả đội đã gục hoặc đứng ở khu chết
            // Đồng đội dậy cạnh người chơi sau Bots.REVIVE giây (như ở bãi; bot không trả lệnh quay lại trận [Đ]), đứng ở khu chết thì không tính
            bool wiped = (Dead || y.InDeath) && !Allies.Exists(a => a.Hp > 0 && !YvNearDeath(a));
            if (y.PhaseLeft <= 0 || wiped) YvFail(d, y.PhaseLeft <= 0 ? "hết giờ" : "cả đội đã gục");
        }

        /// <summary>Người này đứng sát một bẫy chặn khu (đoạn thẳng x1, y1, x2, y2 của YenVanGen.TRAP) trong chừng YV_TRAP_R ô</summary>
        static bool YvOnTrap(double[] tr, Actor a)
        {
            for (int i = 0; i + 3 < tr.Length; i += 4)
            {
                double x1 = tr[i], y1 = tr[i + 1], dx = tr[i + 2] - x1, dy = tr[i + 3] - y1, l2 = dx * dx + dy * dy;
                double t = l2 > 0 ? Math.Max(0, Math.Min(1, ((a.X - x1) * dx + (a.Y - y1) * dy) / l2)) : 0;
                double ex = x1 + t * dx - a.X, ey = y1 + t * dy - a.Y;
                if (ex * ex + ey * ey < YV_TRAP_R * YV_TRAP_R) return true;
            }
            return false;
        }
        /// <summary>Giẫm gần bẫy chặn khu trong chừng này ô thì bị đẩy về giữa khu [Đ]</summary>
        const double YV_TRAP_R = 1.2;

        /// <summary>Qua ải: dọn quái còn lại, pha lật bài (15 giây, ải cuối 5 phút), đánh dấu Done cho lá trả phí; thưởng qua ải, mở giao diện lật bài</summary>
        void YvClear(DungeonState d)
        {
            var y = d.Yv; d.Done = true; d.BossUp = false; d.BossId = 0;
            YvRunEnd(d);
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua)
            SktGive(SuKienThang.SRC_DUN, "Qua ải Kiếm Đãng Yến Vân");
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; }
            y.Phase = "flip"; y.PhaseLeft = d.Stage >= DunLast(d) ? YenVan.FLIP_T_LAST : YenVan.FLIP_T; y.Fails = 0;
            Log($"Vượt ải {d.Stage} {YenVan.STAGE_NAME[d.Stage]} thành công!", "good");
            // Thưởng qua ải (vòng A11) và giao diện lật bài (vòng A12, Game.YenVan.Reward.cs)
            YvReward(d); YvFlipStart(d);
            Log(d.Stage < DunLast(d) ? $"Sau {Js.Grp(y.PhaseLeft)} giây cả đội sang ải {d.Stage + 1} {YenVan.STAGE_NAME[d.Stage + 1]}." : $"Đã qua ải cuối, cả đội về thành sau {Js.Grp(y.PhaseLeft / 60)} phút.", "info");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Vượt ải thất bại (hết 5 phút, cả đội gục): dọn boss, hồi sinh cả đội, về bước chuẩn bị của chính ải đó, không mất lượt</summary>
        void YvFail(DungeonState d, string why)
        {
            d.Yv.Fails++;
            Log($"Vượt ải thất bại ({why}). Chuẩn bị đánh lại ải {d.Stage}.", "bad");
            YvPrep(d, d.Stage);
        }

        /// <summary>Đích của auto: bước chuẩn bị là NPC dẫn đường, chiến đấu là Hộ Tống gần boss nhất khi có (Dục Hỏa Trùng Sinh) rồi boss gần nhất, ở khu chết hay qua ải thì null (đứng yên)</summary>
        Pt YvGoal(DungeonState d)
        {
            var y = d.Yv; if (y == null) return null;
            if (y.Phase == "prep") { var g = MobAlive(y.GuideId); return g == null ? null : new Pt(g.X, g.Y); }
            if (y.Phase != "fight" || y.InDeath) return null;
            if (y.Run != null && y.Run.Escorts.ContainsKey(d.BossId)) { var e = MobAlive(d.BossId); if (e != null) return new Pt(e.X, e.Y); }
            Actor best = null; double bd = double.MaxValue;
            foreach (var id in y.Bosses) { var b = MobAlive(id); if (b == null) continue; double q = Dist(b.X, b.Y, Player.X, Player.Y); if (q < bd) { bd = q; best = b; } }
            return best == null ? null : new Pt(best.X, best.Y);
        }
    }
}
