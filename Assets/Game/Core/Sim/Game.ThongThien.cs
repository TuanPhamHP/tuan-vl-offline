// Hồn Đoạn Thông Thiên Đỉnh (Data/ThongThien.cs, ThongThienGen.cs, ThongThienCardsGen.cs; docs/thiet-ke/thong-thien-thai-hu.md) chạy trên khung
// phó bản chung (Sim/Game.Dungeon.cs) với DungeonState.Id = ThongThien.ID. Bảy ải nối nhau trên map 6019: chuẩn bị (đội trưởng nói với Nhậm
// Doanh Doanh mở ải, có thể trả 2 Thông Thiên Lệnh để cả đội nhận Thiên thần hạ phàm), đánh 5 phút theo kịch bản (Game.ThongThien.Stages.cs);
// qua ải 1 tới 6 thì kinh nghiệm và Bảo Rương Thông Thiên (đội trưởng mở: mỗi người một lá miễn phí, thêm tối đa 8 lá trả phí 2 lệnh mỗi lá),
// phải mở rương mới mở được ải kế. Ải 7 là Thông Thiên Lão Tổ, bộ đếm chắc ra đủ 600 thì thay bằng ải ẩn. Gục khi đang đánh thì về khu của Ngô
// Nhân Đạo, quay lại trận tốn 1 lệnh. NPC phe ta đứng làm vật [Đ]; chiêu riêng của boss làm theo kịch bản script, đòn thường theo AI quái chung.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Phần riêng của Thông Thiên Đỉnh trong DungeonState: giây còn lại của cả phó bản và của pha ("prep", "fight", "end"), giây đã đánh của ải,
    /// số lưu phái lúc vào, lần thua của ải, ải đang mở bằng gian lận; Nhậm Doanh Doanh (NPC mở ải), Ngô Nhân Đạo; đang ở khu hồi sinh; rương và lật
    /// bài; quái của ải theo vai (Role), quái không giết được, quái đi đường (Walk), quái có hạn sống; số riêng của từng ải
    /// </summary>
    public sealed class TtdState
    {
        public double MissionLeft = ThongThien.MISSION;
        public string Phase = "prep"; public double PhaseLeft = ThongThien.PREP;
        public double T; public int Routes, Fails; public bool God;
        public double GuideId, WrdId; public bool InDeath;
        public double ChestId; public int ChestStage; public bool CardsOpen; public int CardStage, FreeLeft, PaidUsed;
        public readonly Dictionary<double, string> Role = new Dictionary<double, string>();
        public readonly HashSet<double> Unkill = new HashSet<double>();
        public readonly Dictionary<double, double[]> Walk = new Dictionary<double, double[]>();
        public readonly List<double> Allies = new List<double>();
        /// <summary>Mốc kế tiếp của các nhịp lặp (A, B, C), bậc kịch bản đã chạy, boss chính và phụ</summary>
        public double NextA, NextB, NextC; public int Step; public double BossId, Boss2Id, Boss3Id;
        /// <summary>Sinh lực của Nhậm Doanh Doanh ở ải 5, 7, 8 (vật, tính riêng theo kịch bản); 0 là ải không theo dõi</summary>
        public double NddHp;
        /// <summary>Ải 2: sinh lực Phá Quân ở lần vô địch trước, giây vô địch còn lại và sinh lực giữ; Sát Phá Lang đã ra, cấp la hét; người dính la hét</summary>
        public double PqLast, PqInv, PqHold; public bool Merged; public int Scream;
        public readonly Dictionary<double, (double Pct, double Left)> Dot = new Dictionary<double, (double, double)>();
        /// <summary>Ải 4, 7: vùng mất phần trăm sinh lực (tâm x, y, bán kính, phần trăm mỗi giây, giây còn lại)</summary>
        public readonly List<double[]> PctZones = new List<double[]>();
        /// <summary>Ải 5: thứ tự kích hoạt Ma Kiếm, số thanh đã kích hoạt, id từng thanh theo chỉ số</summary>
        public int[] Order; public int Woke; public double[] SwordIds;
        /// <summary>Ải 6: trưởng lão gục trước (0, 1; -1 là chưa) và giây đã đếm</summary>
        public int ElderDown = -1; public double ElderT;
        public double TickT;
        /// <summary>Ải 1: số đồng đội đang gục (gục thêm thì Tiêu Dương hồi máu)</summary>
        public int Downs;
    }

    public partial class Game
    {
        /// <summary>Đang ở trong Thông Thiên Đỉnh</summary>
        public bool InTtd => Dungeon != null && Dungeon.Id == ThongThien.ID;
        Rng ttdRng;
        /// <summary>RNG riêng của Thông Thiên Đỉnh (chọn người, hoa, thứ tự kiếm, lá bài)</summary>
        Rng TtdRng => ttdRng ?? (ttdRng = new Rng(0x7d07 + nid));
        /// <summary>Số lá miễn phí liên tiếp không ra đồ trong phiên chơi và các mốc chắc ra đồ đã dùng (biến tạm của server, không lưu)</summary>
        int ttdNoEq; readonly HashSet<int> ttdEqUsed = new HashSet<int>();

        /// <summary>Số Thông Thiên Lệnh đang có (cả bản khóa)</summary>
        public double TtlHave() => GoodsAll(ThongThien.TTL);
        /// <summary>Bộ đếm chắc ra (task 3080)</summary>
        public double TtdSpecial => Math.Max(0, C.Mats[ThongThien.K_SPECIAL]);
        void TtdSpecialAdd(double n) => C.Mats[ThongThien.K_SPECIAL] = TtdSpecial + n;

        /* ---------------- Vào phó bản ---------------- */

        /// <summary>Vì sao chưa vào được (qrs_check); null là vào được: đứng gần Nhậm Doanh Doanh, đội từ 5 người thuộc 5 lưu phái, ai cũng cấp 80, đã vào lưu phái</summary>
        public string TtdWhy()
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(ThongThien.NPC_ID)) return "Phải đứng gần Thánh Nữ Nhậm Doanh Doanh.";
            if (Allies.Count + 1 < ThongThien.PARTY_MIN) return $"Tổ đội đủ {ThongThien.PARTY_MIN} thành viên mới có thể vào.";
            if (C.Sect == "tanthu" || Skills.NeedBranch(C.Sect, C.Branch)) return "Chưa gia nhập hệ phái.";
            if (YvRoutes() < ThongThien.ROUTES) return $"Hệ phái trong tổ đội không đủ {ThongThien.ROUTES} (đang có {YvRoutes()}).";
            if (C.Lvl < ThongThien.ENTER_LVL || Allies.Exists(a => a.Lvl < ThongThien.ENTER_LVL)) return $"Thành viên chưa đạt cấp độ {Js.Grp(ThongThien.ENTER_LVL)}.";
            return null;
        }

        /// <summary>Vào (enter): cả đội tới điểm vào của map 6019, Ngô Nhân Đạo đứng ở khu hồi sinh, bước chuẩn bị ải 1</summary>
        public bool EnterTtd()
        {
            var why = TtdWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = new DungeonState { Id = ThongThien.ID, Stage = 1, Lvl = 80, MobLvl = 80, Back = ThongThienGen.TOWN, BackAt = new Pt(ThongThienGen.EXIT[0], ThongThienGen.EXIT[1]), Ttd = new TtdState { Routes = YvRoutes() } };
            Stop(); Channel = null;
            Dungeon = null; Enter(ThongThienGen.MAP, new Pt(ThongThienGen.ENTRY[0], ThongThienGen.ENTRY[1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } TtdPlace(a, ThongThienGen.ENTRY, true); }
            d.Ttd.WrdId = TtdProp(d, "Ngô Nhân Đạo", "Ngô Nhân Đạo", ThongThienGen.WRD[0], ThongThienGen.WRD[1]).Id;
            Log($"Vào {ThongThien.NAME}. Phó bản tối đa {Js.Grp(ThongThien.MISSION / 60)} phút.", "quest");
            TtdPrep(d, 1);
            return true;
        }

        /* ---------------- Dựng NPC ---------------- */

        readonly Dictionary<string, MobDef> ttdDefs = new Dictionary<string, MobDef>();
        /// <summary>Quái mẫu key (ThongThienGen.MOBS) mang tên name ở (x, y), chỉ số tuyệt đối của mẫu; role là vai trong kịch bản</summary>
        Actor TtdSpawn(DungeonState d, string key, string name, double x, double y, string role = null)
        {
            var m = DunMob(d, ttdDefs, "ttd", ThongThienGen.MOBS[key], name, x, y, false);
            if (role != null) d.Ttd.Role[m.Id] = role;
            return m;
        }
        /// <summary>NPC phe ta, vật (Nhậm Doanh Doanh, Hướng Vấn Thiên, Ngô Nhân Đạo, Thần Giáo Tinh Anh, kiếm chưa kích hoạt, lò, rương)</summary>
        Actor TtdProp(DungeonState d, string key, string name, double x, double y) => DunMob(d, ttdDefs, "ttd", ThongThienGen.MOBS[key], name, x, y, true);
        /// <summary>Quái này là vật, NPC phe ta hay quái không giết được (auto và đồng đội không nhắm)</summary>
        public bool TtdIsProp(Actor m) => InTtd && m != null && (Dungeon.Props.Contains(m.Id) || Dungeon.Ttd.Unkill.Contains(m.Id));
        static double[] TtdAt(double[] arr, int i) => new[] { arr[i * 2], arr[i * 2 + 1] };

        /// <summary>Đặt một người cạnh at; revive: gục thì đứng dậy đủ máu</summary>
        void TtdPlace(Actor a, double[] at, bool revive)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)), at[1] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)))) ?? new Pt(at[0], at[1]);
            a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>();
            if (revive && (a.Hp <= 0 || a.State == "dead")) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; }
            if (a == Player) { Order = null; Queued = null; }
        }
        void TtdMoveTeam(double[] at, bool revive) { TtdPlace(Player, at, revive); foreach (var a in Allies) TtdPlace(a, at, revive); }
        void TtdRemove(DungeonState d, double id)
        {
            Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); d.Props.Remove(id);
            var v = d.Ttd; v.Role.Remove(id); v.Unkill.Remove(id); v.Walk.Remove(id); v.Allies.Remove(id);
        }
        /// <summary>Dọn quái của ải (giữ Ngô Nhân Đạo và rương)</summary>
        void TtdClear(DungeonState d)
        {
            var v = d.Ttd; var keep = new HashSet<double> { v.WrdId, v.ChestId };
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && !keep.Contains(m.Id));
            d.Mine.RemoveWhere(id => !keep.Contains(id)); d.Props.RemoveWhere(id => !keep.Contains(id));
            v.Role.Clear(); v.Unkill.Clear(); v.Walk.Clear(); v.Allies.Clear(); v.Dot.Clear(); v.PctZones.Clear();
            v.GuideId = 0; v.BossId = v.Boss2Id = v.Boss3Id = 0; d.BossId = 0; d.BossUp = false;
        }
        /// <summary>Người của đội đang ở trong trận (còn sống, không ở khu hồi sinh)</summary>
        List<Actor> TtdTeam()
        {
            var l = new List<Actor>(); var v = Dungeon.Ttd;
            if (!Dead && !v.InDeath) l.Add(Player);
            foreach (var a in Allies) if (a.Hp > 0 && !TtdNearDeath(a)) l.Add(a);
            return l;
        }

        /* ---------------- Nhịp ải ---------------- */

        /// <summary>Bước chuẩn bị của ải st: dọn quái, Nhậm Doanh Doanh đứng ở chỗ của ải (ải 1 có Hướng Vấn Thiên), người gục hay ở xa về chỗ chờ</summary>
        void TtdPrep(DungeonState d, int st, double[] at = null)
        {
            var v = d.Ttd; d.Stage = st; d.Done = false;
            TtdClear(d);
            v.Phase = "prep"; v.PhaseLeft = st >= ThongThien.LAST ? ThongThien.PREP7 : ThongThien.PREP; v.T = 0; v.God = false; v.Step = 0; v.NddHp = 0;
            var g = TtdAt(ThongThienGen.PREP, st - 1);
            v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", g[0], g[1]).Id;
            if (st == 1) v.Allies.Add(TtdProp(d, "Thông Thiên Hướng Vấn Thiên", "Hướng Vấn Thiên", g[0] + 1.5, g[1]).Id);
            var z = at ?? g;
            if (Dead || v.InDeath || Dist(Player.X, Player.Y, z[0], z[1]) > 25) TtdPlace(Player, z, true);
            foreach (var a in Allies) if (a.Hp <= 0 || Dist(a.X, a.Y, z[0], z[1]) > 25) TtdPlace(a, z, true);
            v.InDeath = false;
            Log($"Ải {st}: {ThongThien.STAGE_NAME[st]}. Đội trưởng hãy đối thoại với Nhậm Doanh Doanh mở ải (tối đa {Js.Grp(v.PhaseLeft / 60)} phút).", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Ải sắp mở là ải ẩn: bước chuẩn bị ải 7 khi bộ đếm chắc ra đã đủ (ttd_checkConsume)</summary>
        public bool TtdHiddenNext => InTtd && Dungeon.Stage == ThongThien.LAST && TtdSpecial >= ThongThien.SPECIAL_MAX;

        /// <summary>Vì sao chưa mở ải được (god: hình thức gian lận); null là được: đang chuẩn bị, còn sống, đứng gần Nhậm Doanh Doanh, đã mở rương ải trước</summary>
        public string TtdOpenWhy(bool god)
        {
            var d = Dungeon; if (!InTtd) return "Đang không ở trong Thông Thiên Đỉnh.";
            var v = d.Ttd; if (v.Phase != "prep") return "Ải đang diễn ra.";
            if (Dead) return "Đang trọng thương.";
            if (v.ChestId != 0 && MobAlive(v.ChestId) != null) return ThongThien.SAY_CHEST;
            var gd = MobAlive(v.GuideId); if (gd == null || Dist(Player.X, Player.Y, gd.X, gd.Y) > ThongThien.NEAR) return "Đứng gần Nhậm Doanh Doanh mới mở ải được.";
            if (god && !TtdHiddenNext && TtlHave() < ThongThien.GOD_TTL) return "Thông Thiên Lệnh Bài của các hạ không đủ!";
            return null;
        }

        /// <summary>
        /// Đội trưởng mở ải (gotoOne … gotoSeven): gian lận thì trả 2 Thông Thiên Lệnh, bộ đếm +2, cả đội nhận Thiên thần hạ phàm 5 phút; ở ải 7
        /// với bộ đếm đủ thì mở ải ẩn, luôn có Thiên thần hạ phàm. Lá bài của ải trước khép lại; cả đội tới đầu ải, đánh 5 phút
        /// </summary>
        public bool TtdOpen(bool god)
        {
            var why = TtdOpenWhy(god); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ttd;
            if (TtdHiddenNext) { d.Stage = ThongThien.HIDDEN; god = true; }
            else if (god) { TakeGoods(ThongThien.TTL, ThongThien.GOD_TTL); TtdSpecialAdd(ThongThien.GOD_TTL); }
            v.CardsOpen = false; v.FreeLeft = 0;
            TtdClear(d);
            v.Phase = "fight"; v.PhaseLeft = ThongThien.FIGHT; v.T = 0; v.God = god; v.Step = 0; v.NextA = v.NextB = v.NextC = 0; v.Downs = 0;
            TtdMoveTeam(TtdAt(ThongThienGen.START, d.Stage - 1), true);
            Log($"Bạn: Mở ải thứ {Math.Min(d.Stage, ThongThien.LAST)}: {ThongThien.STAGE_NAME[d.Stage]}{(god && d.Stage != ThongThien.HIDDEN ? " (hình thức gian lận)" : "")}.", "chat-me");
            if (god) TtdGod();
            TtdStageStart(d);
            Log($"Ải {Math.Min(d.Stage, ThongThien.LAST)} bắt đầu, {Js.Grp(ThongThien.FIGHT / 60)} phút để vượt ải.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Thiên thần hạ phàm 5 phút lên cả đội (ttd_addGodState)</summary>
        void TtdGod()
        {
            var all = new List<Actor> { Player }; all.AddRange(Allies);
            foreach (var a in all)
            {
                a.Buffs.RemoveAll(b => b.Id == "ttd_than");
                AddBuff(a, new Buff { Id = "ttd_than", Name = "Thiên thần hạ phàm", T = ThongThien.GOD_T, Dur = ThongThien.GOD_T, Good = true, AtkP = ThongThien.GOD_ATK, Dr = 1 - 1 / (1 + ThongThien.GOD_HP), Pdef = ThongThien.GOD_DEF, Mdef = ThongThien.GOD_DEF, Immune = 1, Color = "#ffe6a8" });
            }
            Refresh();
            Log("Cả đội nhận Thiên thần hạ phàm: sinh lực tối đa tăng 400%, miễn dịch trạng thái, ngoại công, nội công tăng 300%, ngoại phòng, nội phòng tăng 1500 điểm, duy trì 5 phút.", "good");
        }
        void TtdGodOff()
        {
            Player.Buffs.RemoveAll(b => b.Id == "ttd_than"); foreach (var a in Allies) a.Buffs.RemoveAll(b => b.Id == "ttd_than");
        }

        /// <summary>Mỗi nhịp ở Thông Thiên Đỉnh (TickDungeon gọi): 150 phút; vật đầy máu; chuẩn bị, kết cục quá giờ thì đóng; đánh thì chạy kịch bản, xét thua</summary>
        void TickTtd(DungeonState d, double dt)
        {
            var v = d.Ttd ??= new TtdState();
            v.MissionLeft -= dt;
            if (v.MissionLeft <= 0) { LeaveDungeon($"Trong {Js.Grp(ThongThien.MISSION / 60)} phút không vượt qua Thông Thiên Đỉnh, cửa ải đóng lại."); return; }
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            foreach (var id in v.Unkill) { var um = MobAlive(id); if (um != null) um.Hp = um.St.HpMax; }
            if (v.Phase != "fight")
            {
                v.PhaseLeft -= dt;
                if (v.PhaseLeft <= 0) LeaveDungeon(v.Phase == "end" ? "Thời gian kết thúc, hãy rời khỏi Thông Thiên Đỉnh!" : "Vượt ải thất bại! Đội trưởng thao tác quá giờ, phó bản đóng lại.");
                return;
            }
            v.PhaseLeft -= dt; v.T += dt;
            TtdStage(d, dt);
            if (Dungeon != d || v.Phase != "fight") return;
            if (v.NddHp != 0 && v.NddHp <= 1) { TtdFail(d, "Nhậm Doanh Doanh đã chết"); return; }
            bool wiped = (Dead || v.InDeath) && !Allies.Exists(a => a.Hp > 0 && !TtdNearDeath(a));
            if (v.PhaseLeft <= 0 || wiped) TtdFail(d, v.PhaseLeft <= 0 ? "hết giờ" : "cả đội đã gục");
        }

        /// <summary>
        /// Qua ải st (ttd_passStage): dọn quái, hồi sinh cả đội, bỏ Thiên thần hạ phàm, cả đội về chỗ đặt lại; ải 1 tới 6 nhận kinh nghiệm, Bảo Rương
        /// rồi sang chuẩn bị ải kế; ải 7, ải ẩn sang kết cục (kinh nghiệm, rương của ải đó, nhiệm vụ ngày tuần), ải ẩn thì bộ đếm về 0
        /// </summary>
        void TtdPass(DungeonState d)
        {
            var v = d.Ttd; int st = d.Stage; d.Done = true;
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; }
            v.Fails = 0; TtdGodOff();
            SktGive(SuKienThang.SRC_DUN, "Qua ải Thông Thiên Đỉnh");
            double xp = WorldBoss.Xp(ThongThien.STAGE_XP[st], C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Vượt ải {Math.Min(st, ThongThien.LAST)} {ThongThien.STAGE_NAME[st]} thành công! Nhận {Js.Grp(xp)} kinh nghiệm.", "good");
            var at = TtdAt(ThongThienGen.RESET, st - 1);
            if (st >= ThongThien.LAST)
            {
                if (st == ThongThien.HIDDEN && TtdSpecial >= ThongThien.SPECIAL_MAX) C.Mats[ThongThien.K_SPECIAL] = 0;
                TtdTaskAdd();
                Log(st == ThongThien.HIDDEN ? $"Chúc mừng {C.Name} cùng tổ đội đánh lùi, đập tan âm mưu của Thông Thiên Lão Tổ tại cửa ải che giấu Thông Thiên Đỉnh."
                    : $"Chúc mừng {C.Name} cùng tổ đội đánh bại Tà Nhậm Ngã Hành ở ải thứ 7 Thông Thiên Đỉnh, vạch trần dã tâm Thông Thiên Lão Tổ.", "ht");
                TtdClear(d);
                v.Phase = "end"; v.PhaseLeft = ThongThien.END; v.InDeath = false;
                var eq = ThongThienGen.END_QRS; v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", eq[0], eq[1]).Id;
                TtdProp(d, "Thông Thiên Hướng Vấn Thiên", "Hướng Vấn Thiên", ThongThienGen.HVT[0], ThongThienGen.HVT[1]);
                TtdProp(d, "Thông Thiên Nhậm Ngã Hành B", "Nhậm Ngã Hành", ThongThienGen.NNH_B[0], ThongThienGen.NNH_B[1]);
                TtdMoveTeam(ThongThienGen.END_TEAM, true);
                TtdChestSpawn(d, st);
                Log("Việc này đã kết thúc. Đội trưởng mở Bảo Rương Thông Thiên để lật bài, rồi nói với Nhậm Doanh Doanh để rời ải.", "quest");
                Emit(new QuestEvent()); Rev++; return;
            }
            TtdPrep(d, st + 1, at);
            TtdMoveTeam(at, true);
            TtdChestSpawn(d, st);
            Log(ThongThien.SAY_CHEST, "quest");
        }

        /// <summary>Vượt ải thất bại (hết giờ, cả đội gục, Nhậm Doanh Doanh chết): về chỗ thua của ải, bước chuẩn bị của chính ải đó, không mất gì</summary>
        void TtdFail(DungeonState d, string why)
        {
            var v = d.Ttd; v.Fails++; TtdGodOff();
            int st = d.Stage == ThongThien.HIDDEN ? ThongThien.LAST : d.Stage;
            Log($"Vượt ải thất bại ({why}). Chuẩn bị đánh lại ải {st}.", "bad");
            var at = TtdAt(ThongThienGen.FAIL, d.Stage - 1);
            TtdPrep(d, st, at); TtdMoveTeam(at, true);
        }

        /* ---------------- Khu hồi sinh, Ngô Nhân Đạo ---------------- */

        static bool TtdNearDeath(Actor a) => Math.Sqrt((a.X - ThongThienGen.DEATH[0]) * (a.X - ThongThienGen.DEATH[0]) + (a.Y - ThongThienGen.DEATH[1]) * (a.Y - ThongThienGen.DEATH[1])) <= 6;
        /// <summary>Người chơi đang đứng ở khu của Ngô Nhân Đạo</summary>
        public bool TtdAtDeath => InTtd && TtdNearDeath(Player);

        /// <summary>Gục (Revive gọi): đang đánh thì đứng dậy ở khu hồi sinh (SetTempRevPos); ngoài lúc đánh thì ở chỗ chờ của pha</summary>
        void TtdRevive()
        {
            var d = Dungeon; var v = d.Ttd;
            if (v.Phase != "fight") { var g = MobAlive(v.GuideId); TtdPlace(Player, g != null ? new[] { g.X, g.Y } : ThongThienGen.ENTRY, true); Rev++; return; }
            TtdPlace(Player, ThongThienGen.DEATH, true); v.InDeath = true;
            if (d.Stage == 1) TtdSt1Heal(d);
            Log($"Hồi sinh ở chỗ Ngô Nhân Đạo. Muốn quay lại trận thì nói với ông ({Js.Grp(ThongThien.BACK_TTL)} Thông Thiên Lệnh).", "info");
            Rev++;
        }
        /// <summary>Vì sao chưa quay lại trận được (wrd_goto); null là được: đang đánh, đứng gần Ngô Nhân Đạo, có 1 Thông Thiên Lệnh</summary>
        public string TtdBackWhy()
        {
            var d = Dungeon; if (!InTtd) return "Đang không ở trong Thông Thiên Đỉnh.";
            if (d.Ttd.Phase != "fight") return "Ải chưa bắt đầu, không cần quay lại trận.";
            if (Dead) return "Đang trọng thương.";
            var w = MobAlive(d.Ttd.WrdId); if (w == null || Dist(Player.X, Player.Y, w.X, w.Y) > ThongThien.NEAR) return "Đứng gần Ngô Nhân Đạo mới quay lại trận được.";
            if (TtlHave() < ThongThien.BACK_TTL) return "Các hạ không đủ Thông Thiên Lệnh Bài!";
            return null;
        }
        /// <summary>Quay về chiến trường: trả 1 Thông Thiên Lệnh (bộ đếm +1), hồi đầy, tới đầu ải; ải đang gian lận thì nhận lại Thiên thần hạ phàm</summary>
        public bool TtdBack()
        {
            var why = TtdBackWhy(); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(ThongThien.TTL, ThongThien.BACK_TTL); TtdSpecialAdd(ThongThien.BACK_TTL);
            var d = Dungeon; TtdPlace(Player, TtdAt(ThongThienGen.START, d.Stage - 1), true); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; d.Ttd.InDeath = false;
            if (d.Ttd.God) { Player.Buffs.RemoveAll(b => b.Id == "ttd_than"); AddBuff(Player, new Buff { Id = "ttd_than", Name = "Thiên thần hạ phàm", T = ThongThien.GOD_T, Dur = ThongThien.GOD_T, Good = true, AtkP = ThongThien.GOD_ATK, Dr = 1 - 1 / (1 + ThongThien.GOD_HP), Pdef = ThongThien.GOD_DEF, Mdef = ThongThien.GOD_DEF, Immune = 1, Color = "#ffe6a8" }); Refresh(); }
            Log($"Đã trả {Js.Grp(ThongThien.BACK_TTL)} Thông Thiên Lệnh, quay lại trận.", "info");
            Rev++; return true;
        }
        /// <summary>Lời gợi ý của Ngô Nhân Đạo theo ải đang mở</summary>
        public string TtdHint => InTtd ? ThongThien.HINT[Math.Min(ThongThien.HINT.Length - 1, Dungeon.Stage)] : ThongThien.HINT[0];

        /* ---------------- Rương, lật bài ---------------- */

        void TtdChestSpawn(DungeonState d, int st)
        {
            var v = d.Ttd; var c = TtdAt(ThongThienGen.CHEST, st - 1);
            var m = TtdProp(d, "Bảo rương Tài nguyên", ThongThien.STAGE_NAME[st].Split(',')[0] + " Bảo Rương", c[0], c[1]);
            v.ChestId = m.Id; v.ChestStage = st;
        }
        /// <summary>Bảo Rương Thông Thiên chưa mở gần người chơi (trong NEAR ô); null khi không có</summary>
        public Actor TtdNearChest()
        {
            if (!InTtd) return null; var v = Dungeon.Ttd; var m = MobAlive(v.ChestId);
            return m != null && Dist(m.X, m.Y, Player.X, Player.Y) <= ThongThien.NEAR ? m : null;
        }
        /// <summary>Vì sao chưa mở được rương; null là được: còn rương, đứng gần, còn sống (chỉ đội trưởng mở, người chơi là đội trưởng)</summary>
        public string TtdChestWhy()
        {
            if (!InTtd) return "Đang không ở trong Thông Thiên Đỉnh.";
            var m = MobAlive(Dungeon.Ttd.ChestId); if (m == null) return "Rương đã bị mở.";
            if (Dist(m.X, m.Y, Player.X, Player.Y) > ThongThien.NEAR) return "Đứng gần rương hơn mới mở được.";
            return Dead ? "Đang trọng thương." : null;
        }
        /// <summary>Đội trưởng mở rương (main của head.lua): rương biến mất, mở lật bài của ải đó tới khi mở ải kế hay rời phó bản</summary>
        public bool TtdChest()
        {
            var why = TtdChestWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ttd;
            TtdRemove(d, v.ChestId); v.ChestId = 0;
            v.CardsOpen = true; v.CardStage = v.ChestStage; v.FreeLeft = 1; v.PaidUsed = 0;
            Log($"Đã mở Bảo Rương: lật một lá miễn phí, thêm tối đa {ThongThien.PAID_MAX} lá trả phí ({Js.Grp(ThongThien.PAID_TTL)} Thông Thiên Lệnh mỗi lá).", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Vì sao chưa lật được lá (paid: lá trả phí); null là được</summary>
        public string TtdFlipWhy(bool paid)
        {
            if (!InTtd || !Dungeon.Ttd.CardsOpen) return "Đội trưởng chưa mở Bảo Rương.";
            var v = Dungeon.Ttd;
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            if (!paid) return v.FreeLeft > 0 ? null : "Đã lật lá miễn phí.";
            if (v.PaidUsed >= ThongThien.PAID_MAX) return $"Đã lật hết {ThongThien.PAID_MAX} lá trả phí.";
            return TtlHave() < ThongThien.PAID_TTL ? "Số lượng Thông Thiên Lệnh trên người các hạ không đủ" : null;
        }
        /// <summary>
        /// Lật một lá (ttd_CallBack_Stage, MissionAward_RandAward): lá trả phí tốn 2 Thông Thiên Lệnh, bộ đếm +2 (đủ 600 thì ra Thiên Môn Kim Lệnh,
        /// bộ đếm về 0), đếm việc lật bài thu phí chung với Vạn Kiếm Trũng; lá miễn phí theo nhóm đồ, Cổ Linh Thạch, tạp vật
        /// </summary>
        public bool TtdFlip(bool paid)
        {
            var why = TtdFlipWhy(paid); if (why != null) { Log(why, "bad"); return false; }
            var v = Dungeon.Ttd; var t = ThongThienCardsGen.TABLES;
            if (paid)
            {
                TakeGoods(ThongThien.TTL, ThongThien.PAID_TTL); v.PaidUsed++; VktTaskAdd(true);
                double cur = TtdSpecial + ThongThien.SPECIAL_CARD;
                if (cur >= ThongThien.SPECIAL_MAX) { C.Mats[ThongThien.K_SPECIAL] = 0; TtdGive(TtdRoll(t["TTD_kim"]), "Lá trả phí"); }
                else
                {
                    C.Mats[ThongThien.K_SPECIAL] = cur;
                    var c = TtdRoll(t["TTD_ib"]); if (c?.Sub == "TTD_kim") C.Mats[ThongThien.K_SPECIAL] = 0;
                    TtdGive(c, "Lá trả phí");
                }
            }
            else { v.FreeLeft--; TtdFreeCard(v.CardStage); }
            Rev++; return true;
        }
        /// <summary>Lá miễn phí (_MissionAward_FreeRandAward): mốc chắc ra đồ, nhóm đồ 10%, Cổ Linh Thạch (trần ngày), còn lại tạp vật</summary>
        void TtdFreeCard(int st)
        {
            var t = ThongThienCardsGen.TABLES; int round = ttdNoEq;
            bool mark = Array.IndexOf(ThongThien.EQ_ROUND, round) >= 0, forced = mark && !ttdEqUsed.Contains(round);
            double r = mark ? ThongThienCardsGen.RATE_MAX : TtdRng.Next() * ThongThienCardsGen.RATE_MAX;
            if (forced || r < ThongThien.EQ_RATE)
            {
                if (forced) ttdEqUsed.Add(round);
                TtdGive(TtdRoll(t["TTD_eq" + Math.Max(1, Math.Min(8, st))]), "Lá miễn phí"); return;
            }
            ttdNoEq = Math.Min(23, ttdNoEq + 1);
            if (ClCardP(ThongThien.DaibiRate(st) / ThongThienCardsGen.RATE_MAX) > 0) return;
            TtdGive(TtdRoll(t["TTD_khac"]), "Lá miễn phí");
        }
        /// <summary>Rút một dòng trên 10.000 như _MA_RandSelectItem: tổng trọng số dưới 10.000 thì phần dư là không ra gì (null)</summary>
        DunCard TtdRoll(DunCard[] tb)
        {
            double x = TtdRng.Next() * ThongThienCardsGen.RATE_MAX;
            foreach (var c in tb) { if (x < c.W) return c; x -= c.W; }
            return null;
        }
        void TtdGive(DunCard c, string from)
        {
            if (c == null) { Log($"{from}: lá trống, không ra gì.", "info"); return; }
            // Nhóm đồ của lá miễn phí rút trong bảng đồ cũng theo trên 10.000 (bảng sư môn bộ 5 tổng 9.734)
            if (c.Sub != null && c.Sub != "TTD_kim" && ThongThienCardsGen.TABLES.TryGetValue(c.Sub, out var sub)) { TtdGive(TtdRoll(sub), from); return; }
            DunGive(c, from, ThongThien.NAME, ThongThienCardsGen.TABLES, TtdRng);
        }

        /// <summary>Vì sao chưa rời phó bản được; null là được: đứng gần Nhậm Doanh Doanh lúc chuẩn bị hay kết cục, hoặc gần Ngô Nhân Đạo</summary>
        public string TtdLeaveWhy()
        {
            if (!InTtd) return "Đang không ở trong Thông Thiên Đỉnh.";
            var v = Dungeon.Ttd;
            var w = MobAlive(v.WrdId); if (w != null && Dist(Player.X, Player.Y, w.X, w.Y) <= ThongThien.NEAR) return null;
            if (v.Phase == "fight") return "Đang vượt ải, nói với Ngô Nhân Đạo ở khu hồi sinh nếu muốn rời đi.";
            if (v.Phase == "end" && v.ChestId != 0 && MobAlive(v.ChestId) != null) return "Mở Bảo Rương Thông Thiên mới có thể rời ải.";
            var g = MobAlive(v.GuideId); if (g == null || Dist(Player.X, Player.Y, g.X, g.Y) > ThongThien.NEAR) return "Đứng gần Nhậm Doanh Doanh mới rời ải được.";
            return null;
        }
        public bool TtdLeave() { var why = TtdLeaveWhy(); if (why != null) { Log(why, "bad"); return false; } LeaveDungeon($"Rời {ThongThien.NAME}."); return true; }

        /* ---------------- Nhiệm vụ ngày, tuần ở Nhậm Doanh Doanh (gtask 83, 84) ---------------- */

        static string TtdTk(int i, string f) => "ttd_nv" + i + "_" + f;
        double TtdPeriod(int i) { double day = Economy.DayOf(C.Epoch); return ThongThien.TASKS[i].Weekly ? NangDong.WeekOf(day) : day; }
        public bool TtdTaskHeld(int i) => C.Mats[TtdTk(i, "giu")] == 1;
        public double TtdTaskN(int i) => TtdTaskHeld(i) ? Math.Max(0, C.Mats[TtdTk(i, "n")]) : 0;
        public bool TtdTaskDone(int i) => !TtdTaskHeld(i) && C.Mats[TtdTk(i, "ky")] == TtdPeriod(i);
        public string TtdTaskWhy(int i)
        {
            if (i < 0 || i >= ThongThien.TASKS.Length) return "Không có nhiệm vụ này.";
            if (!NearNpc(ThongThien.NPC_ID)) return "Phải đứng gần Thánh Nữ Nhậm Doanh Doanh.";
            if (C.Lvl < ThongThien.TASK_LVL) return $"Cấp {Js.Grp(ThongThien.TASK_LVL)} trở lên mới nhận được.";
            if (TtdTaskHeld(i)) return "Đang làm nhiệm vụ này.";
            if (TtdTaskDone(i)) return "Các hạ đã làm nhiệm vụ này rồi.";
            return null;
        }
        public bool TtdTaskTake(int i)
        {
            var why = TtdTaskWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[TtdTk(i, "giu")] = 1; C.Mats[TtdTk(i, "n")] = 0;
            Log($"Nhận nhiệm vụ {ThongThien.TASKS[i].Task}.", "quest"); Rev++; return true;
        }
        /// <summary>Thông quan (vượt ải 7 hay ải ẩn, ttd_DailyWeeklyTask(1)): đếm việc đang giữ</summary>
        void TtdTaskAdd()
        {
            for (int i = 0; i < ThongThien.TASKS.Length; i++)
            {
                if (!TtdTaskHeld(i)) continue; var t = ThongThien.TASKS[i]; double n = TtdTaskN(i);
                if (n >= t.Times) continue;
                C.Mats[TtdTk(i, "n")] = n + 1;
                Log($"Nhiệm vụ {t.Task}: {Js.Grp(n + 1)}/{Js.Grp(t.Times)} lần{(n + 1 >= t.Times ? " (hoàn thành), về Nhậm Doanh Doanh trả nhiệm vụ" : "")}.", "quest");
            }
        }
        public string TtdTaskClaimWhy(int i)
        {
            if (i < 0 || i >= ThongThien.TASKS.Length) return "Không có nhiệm vụ này.";
            if (!NearNpc(ThongThien.NPC_ID)) return "Phải đứng gần Thánh Nữ Nhậm Doanh Doanh.";
            if (!TtdTaskHeld(i)) return "Chưa nhận nhiệm vụ này.";
            return TtdTaskN(i) < ThongThien.TASKS[i].Times ? "Nhiệm vụ chưa hoàn thành." : null;
        }
        /// <summary>Trả nhiệm vụ i (gtask_prize): kinh nghiệm quy theo cấp, Cổ Linh Thạch, Cổ Linh Ngọc</summary>
        public bool TtdTaskClaim(int i)
        {
            var why = TtdTaskClaimWhy(i); if (why != null) { Log(why, "bad"); return false; }
            var t = ThongThien.TASKS[i];
            C.Mats[TtdTk(i, "giu")] = 0; C.Mats[TtdTk(i, "n")] = 0; C.Mats[TtdTk(i, "ky")] = TtdPeriod(i);
            double xp = WorldBoss.Xp(t.Xp, C.Lvl, C.Rebirth); GainXp(xp);
            if (t.CoLinh > 0) { var k = Shops.MatKey(TrangBiBo.CO_LINH, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + t.CoLinh; }
            string ng = ThoiTrang.CO_LINH_NGOC; if (t.Ngoc > 0) C.Mats[ng] = Math.Max(0, C.Mats[ng]) + t.Ngoc;
            Log($"Trả nhiệm vụ {t.Task}: {Js.Grp(xp)} kinh nghiệm{(t.CoLinh > 0 ? ", " + Js.Grp(t.CoLinh) + " Cổ Linh Thạch" : "")}{(t.Ngoc > 0 ? ", " + Js.Grp(t.Ngoc) + " Cổ Linh Ngọc" : "")}.", "good");
            Rev++; return true;
        }
        /// <summary>Có việc đã đủ số chờ trả ở Nhậm Doanh Doanh</summary>
        public bool TtdTaskMet() { for (int i = 0; i < ThongThien.TASKS.Length; i++) if (TtdTaskHeld(i) && TtdTaskN(i) >= ThongThien.TASKS[i].Times) return true; return false; }

        /// <summary>Đích của auto: chuẩn bị thì Nhậm Doanh Doanh (hay rương chưa mở), đánh thì boss hay quái gần nhất (bỏ vật, quái không giết được), khu hồi sinh thì null</summary>
        Pt TtdGoal(DungeonState d)
        {
            var v = d.Ttd; if (v.InDeath) return null;
            if (v.Phase != "fight")
            {
                var ch = MobAlive(v.ChestId); if (ch != null) return new Pt(ch.X, ch.Y);
                var g = MobAlive(v.GuideId); return g == null || v.Phase == "end" ? null : new Pt(g.X, g.Y);
            }
            var p = Player; Actor best = null; double bd = double.MaxValue;
            // Ải 3, 7: hoa ưu tiên (hoa Ngạc Mộng phá trước khi hóa Mộng, Huyết Tường Vi giết trước khi tới Nhậm Doanh Doanh)
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id) || v.Unkill.Contains(m.Id)) continue;
                v.Role.TryGetValue(m.Id, out var role);
                if (role == "rose_p") continue;
                double q = Dist(m.X, m.Y, p.X, p.Y) - (role == "flower" || role == "rose_r" ? 30 : 0);
                if (q < bd) { bd = q; best = m; }
            }
            if (best == null) { var b = MobAlive(d.BossId); if (b != null && !v.Unkill.Contains(b.Id)) return new Pt(b.X, b.Y); }
            return best == null ? null : new Pt(best.X, best.Y);
        }
    }
}
