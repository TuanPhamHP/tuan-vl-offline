// Sát Thủ Đường (Data/SatThu.cs; script/task/killer_hall/; docs/thiet-ke/mat-that-sat-thu.md): vào ở Nam nhân thần bí (Trúc Ty động 2) trong hai
// đợt mỗi ngày, cấp 79, chiêu cao cấp cấp 7, 8 vàng; đội đi cùng. Trong đường: Hương chủ, Phó Đường chủ mỗi 5 phút, Lý Đại Chủy mỗi 15 phút ở các
// phòng; hạ thì rơi bảo rương và gọi bầy Kim bài sát thủ; mở rương được kinh nghiệm (giảm dần theo số lần mở trong đợt), Lý Đại Chủy có mảnh mật
// tịch. Hết giờ đánh thì quái tan, 3 phút sau đưa về Thành Đô; gục thì về Đường Môn như server. Đường Minh Đức giao nhiệm vụ mở rương.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Phần riêng của Sát Thủ Đường trong DungeonState</summary>
    public sealed class StdState
    {
        /// <summary>Khóa đợt (ngày × 2 + đợt), pha ("ready", "play", "end")</summary>
        public double Slot; public string Phase;
        /// <summary>Mốc (ms) lần ra kế tiếp của Hương chủ, Phó Đường chủ, Lý Đại Chủy</summary>
        public double[] Next = new double[4];
        /// <summary>Quái của đường: id → loại (SatThu.HC…KB) và mốc hết hạn (đồng hồ c.Clock)</summary>
        public readonly Dictionary<double, int> Kind = new Dictionary<double, int>();
        public readonly Dictionary<double, double> Life = new Dictionary<double, double>();
        /// <summary>Bảo rương còn đóng: id quái làm vật → loại boss</summary>
        public readonly Dictionary<double, int> Chest = new Dictionary<double, int>();
    }

    public partial class Game
    {
        public bool InStd => Dungeon != null && Dungeon.Id == SatThu.STD_ID;

        /// <summary>Đợt Sát Thủ Đường đang mở lúc này: khóa đợt và pha; khóa −1 khi đóng</summary>
        public double StdSlotNow(out string phase)
        {
            int i = SatThu.StdSlot(SatThu.DayMin(C.Epoch), out phase);
            return i < 0 ? -1 : Economy.DayOf(C.Epoch) * 2 + i;
        }
        /// <summary>Phút trong ngày (GMT+7) đợt kế tiếp bắt đầu đánh (để báo giờ)</summary>
        public double StdNextStart()
        {
            double m = SatThu.DayMin(C.Epoch);
            foreach (var s in SatThu.STD_START) if (s + SatThu.STD_PLAY > m) return s;
            return SatThu.STD_START[0];
        }

        /// <summary>Lý do chưa vào được Sát Thủ Đường; null là vào được</summary>
        public string StdWhy()
        {
            var c = C;
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(SatThu.NPC_STD)) return "Phải đứng gần Nam nhân thần bí ở Trúc Ty động 2.";
            var slot = StdSlotNow(out var ph);
            if (slot < 0 || ph == "end") return "Tạm thời không cho ai vào Sát Thủ Đường, kể cả đệ tử của bổn đường! Mở lúc 12:20 tới 13:30 và 20:50 tới 22:00.";
            if (c.Lvl < SatThu.STD_LVL) return $"Đại hiệp không đủ cấp để tham gia, cần cấp {Js.Grp(SatThu.STD_LVL)}.";
            var (sk, lv) = SatThu.TopSkill(ChanVoData.RouteOf(c.Branch)); if (sk != null && SkillLv(sk) < lv) return "Đại hiệp võ công quá yếu nên không thể tham gia vượt ải!";
            if (c.Money < TrangBiBo.Money(SatThu.STD_VANG)) return $"Đại hiệp không mang đủ tiền để tham gia, cần {Js.Grp(SatThu.STD_VANG)} vàng.";
            foreach (var a in Allies) if (a.Lvl < SatThu.STD_LVL) return $"{a.Name} không đủ cấp để tham gia.";
            return null;
        }
        /// <summary>Vào Sát Thủ Đường cùng đội (single_man_enter, transmit_team): trả 8 vàng, 30% vào ở cửa, 70% vào thẳng một phòng</summary>
        public bool EnterStd()
        {
            var why = StdWhy(); if (why != null) { Log(why, "bad"); return false; }
            var c = C; var slot = StdSlotNow(out var ph); c.Money -= TrangBiBo.Money(SatThu.STD_VANG);
            if (c.Mats[SatThu.K_STD_SLOT] != slot) { c.Mats[SatThu.K_STD_SLOT] = slot; c.Mats[SatThu.K_STD_OPEN] = 0; c.Mats[SatThu.K_DMD_N] = 0; }
            var r = StRngX; int n = MatThatGen.STD_IN.Length / 2; int k = r.Chance(0.3) ? (int)r.Int(0, 2) : (int)r.Int(3, n - 1);
            var d = new DungeonState { Id = SatThu.STD_ID, Stage = 1, Back = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y) };
            d.Std = new StdState { Slot = slot, Phase = ph };
            Stop(); Channel = null;
            Dungeon = null; Enter(MatThatGen.STD_MAP, new Pt(MatThatGen.STD_IN[k * 2], MatThatGen.STD_IN[k * 2 + 1])); Dungeon = d;
            Log("Vì mang mặt nạ nên chẳng ai nhận ra ngươi. Ở đây thật giả trà trộn, không dễ dàng tin được.", "quest");
            if (ph == "ready") Log($"Sát thủ sẽ xuất hiện lúc {Clock24(StdNextStart())}.", "info");
            Emit(new QuestEvent()); Rev++; return true;
        }
        static string Clock24(double min) => $"{(int)(min / 60):00}:{(int)(min % 60):00}";

        /// <summary>Rời Sát Thủ Đường về một trong bốn chỗ ở Thành Đô (go_out)</summary>
        public void StdLeave()
        {
            if (!InStd) return; var r = StRngX; int k = (int)r.Int(0, MatThatGen.STD_OUT.Length / 2 - 1);
            var d = Dungeon; StdClear(d); Dungeon = null; Stop(); Enter(MatThatGen.STD_EXIT_MAP, new Pt(MatThatGen.STD_OUT[k * 2], MatThatGen.STD_OUT[k * 2 + 1]));
            Log("Mở đường máu, rời khỏi Sát Thủ Đường.", "info"); Emit(new QuestEvent()); Rev++;
        }
        /// <summary>Gục trong đường: về Đường Môn (SetTempRevPos 305) như server, đứng dậy đủ máu</summary>
        void StdRevive()
        {
            var d = Dungeon; StdClear(d); Dungeon = null; Player.Hp = 0; Enter(SatThu.DEATH_MAP); var p = Player; p.State = "idle"; p.StateT = 0; p.Hp = p.St.HpMax; p.Mp = p.St.MpMax;
            Log("Hồi sinh ở Đường Môn.", "info"); Emit(new QuestEvent()); Rev++;
        }
        void StdClear(DungeonState d)
        {
            if (d?.Std == null) return;
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id)); foreach (var id in d.Mine) stMobs.Remove(id);
            d.Mine.Clear(); d.Counted.Clear(); d.Props.Clear(); d.Std.Kind.Clear(); d.Std.Life.Clear(); d.Std.Chest.Clear();
        }

        /// <summary>Gọi một loại boss (MS_CreateBoss): một con ở một phòng ngẫu nhiên của loại đó, sống theo SatThu.BOSS_LIFE</summary>
        void StdBoss(DungeonState d, int type)
        {
            var pos = type == SatThu.HC ? MatThatGen.STD_HC : type == SatThu.PDC ? MatThatGen.STD_PDC : MatThatGen.STD_LDC;
            int n = pos.Length / 2, k = (int)StRngX.Int(0, n - 1);
            var m = StSpawn(d, SatThu.BOSS_KEY[type], pos[k * 2], pos[k * 2 + 1], SatThu.BOSS_NAME[type]);
            d.Std.Kind[m.Id] = type; d.Std.Life[m.Id] = C.Clock + SatThu.BOSS_LIFE[type];
            Log(SatThu.BOSS_NAME[type] + " đã xuất hiện.", "quest");
        }

        /// <summary>Nhịp của đường: pha theo giờ; lúc đánh gọi boss theo chu kỳ, đếm quái gục (rương, bầy sát thủ, kinh nghiệm), quái hết hạn tan</summary>
        void TickStd(DungeonState d, double dt)
        {
            var s = d.Std; var c = C; double slot = StdSlotNow(out var ph);
            if (slot != s.Slot || ph == null)
            {
                // Hết đợt: đưa ra Thành Đô
                StdLeave(); return;
            }
            if (ph != s.Phase)
            {
                if (ph == "play") { Log("Các vị đại hiệp chú ý: sát thủ của Sát Thủ Đường đã xuất hiện.", "quest"); for (int t = 1; t <= 3; t++) s.Next[t] = 0; }
                if (ph == "end")
                {
                    // Hết giờ đánh: quái tan, rương còn lại mất; 3 phút sau đưa ra (MS_ProcessStartedTimer, MS_ProcessEndingTimer)
                    Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id)); s.Kind.Clear(); s.Life.Clear();
                    Log("Mặt nạ này đã bị họ phát hiện rồi! Trong 3 phút phải rời khỏi Sát Thủ Đường.", "bad");
                }
                s.Phase = ph; Emit(new QuestEvent()); Rev++;
            }
            if (ph != "play") return;
            for (int t = 1; t <= 3; t++)
                if (c.Epoch >= s.Next[t])
                {
                    for (int i = 0; i < (t == SatThu.LDC ? Math.Max(1, SatThu.STD_TEAM / 8) : (int)Math.Ceiling(SatThu.STD_TEAM / 8.0)); i++) StdBoss(d, t);
                    s.Next[t] = c.Epoch + SatThu.BOSS_GAP[t] * 60e3;
                }
            // Quái gục
            for (int i = 0, n = Mobs.Count; i < n; i++)
            {
                var m = Mobs[i];
                if (m.Hp > 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id) || !d.Counted.Add(m.Id)) continue;
                stMobs.Remove(m.Id); s.Life.Remove(m.Id); if (!s.Kind.TryGetValue(m.Id, out int t)) continue; s.Kind.Remove(m.Id);
                if (t == SatThu.KB)
                {
                    double xp = MatThat.Xp(SatThu.KB_XP, c.Lvl, c.Rebirth); GainXp(xp);
                    if (StRngX.Chance(SatThu.KB_MANH_P)) StGive(SatThu.MANH, 1, m.Name + " rơi");
                    continue;
                }
                // Boss: bảo rương ở chỗ gục và một bầy Kim bài sát thủ
                var box = StdChest(d, t, m.X, m.Y);
                for (int k = 0; k < SatThu.KillersOf(t); k++)
                {
                    var kb = StSpawn(d, SatThu.BOSS_KEY[SatThu.KB], m.X + StRngX.Range(-2, 2), m.Y + StRngX.Range(-2, 2), SatThu.BOSS_NAME[SatThu.KB]);
                    s.Kind[kb.Id] = SatThu.KB; s.Life[kb.Id] = c.Clock + SatThu.BOSS_LIFE[SatThu.KB];
                }
                Log($"Đã hạ {m.Name}, rơi {box.Name}. Một bầy Kim bài sát thủ xông ra!", "good");
            }
            if (s.Life.Count > 0)
            {
                List<double> gone = null;
                foreach (var kv in s.Life) if (kv.Value <= c.Clock) (gone ??= new List<double>()).Add(kv.Key);
                if (gone != null) foreach (var id in gone) { Mobs.RemoveAll(x => x.Id == id); s.Life.Remove(id); s.Kind.Remove(id); stMobs.Remove(id); d.Mine.Remove(id); }
            }
        }

        static readonly MobDef[] stdChestDef = new MobDef[4];
        /// <summary>Bảo rương (mẫu Rương tiền) ở chỗ boss gục: quái làm vật, không đánh được, mở bằng StdOpen</summary>
        Actor StdChest(DungeonState d, int type, double x, double y)
        {
            string nm = type == SatThu.HC ? "Hương chủ Bảo rương" : type == SatThu.PDC ? "Phó Đường Chủ Bảo Rương" : "Lý Đại Chủy Bảo Rương";
            var def = stdChestDef[type] ??= new MobDef { Id = "std_ruong" + type, Name = nm, Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.9 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(def, 1, p.X, p.Y, false, false); m.Dir = 0.6;
            d.Props.Add(m.Id); d.Mine.Add(m.Id); d.Std.Chest[m.Id] = type; return m;
        }
        /// <summary>Bảo rương còn đóng gần người chơi nhất trong r ô; null khi không có</summary>
        public Actor StdNearChest(double r = 3)
        {
            if (!InStd) return null; var d = Dungeon; Actor best = null; double bd = r;
            foreach (var kv in d.Std.Chest) { var m = MobAlive(kv.Key); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        /// <summary>Lý do chưa mở được rương id; null là mở được: đứng gần (10 ô thế giới), còn sống, đã luyện chiêu cao cấp</summary>
        public string StdOpenWhy(double id)
        {
            if (!InStd || !Dungeon.Std.Chest.ContainsKey(id)) return "Không có rương này.";
            if (Dead) return "Đang trọng thương.";
            var m = MobAlive(id); if (m == null || Dist(m.X, m.Y, Player.X, Player.Y) > 10.0 / 3 + 0.5) return "Bạn đứng cách rương quá xa.";
            var (sk, lv) = SatThu.TopSkill(ChanVoData.RouteOf(C.Branch)); if (sk != null && SkillLv(sk) < lv) return "Võ công của bạn còn kém quá, không thể mở rương.";
            return null;
        }
        /// <summary>
        /// Mở bảo rương (KH_Give_Award): kinh nghiệm theo loại giảm theo số lần đã mở trong đợt; linh thạch phối phương vào Tụ Linh Đỉnh (KH_LingShiPF_Award:
        /// 7 rương đầu của đợt luôn được, sau đó tỉ lệ theo loại rương giảm dần, cấp 1–5 hay từ cấp 80 là 2–5; Game.BatQuai.Rut.cs BqStdPf); nhiệm vụ mở
        /// rương của Đường Minh Đức ghi loại rương; rương Lý Đại Chủy 20% một Mảnh mật tịch thất lạc, 1% mười mảnh
        /// </summary>
        public bool StdOpen(double id)
        {
            if (StdOpenWhy(id) != null) return false;
            var d = Dungeon; var c = C; int t = d.Std.Chest[id]; d.Std.Chest.Remove(id); d.Props.Remove(id); d.Mine.Remove(id); Mobs.RemoveAll(m => m.Id == id);
            double opened = c.Mats[SatThu.K_STD_OPEN]; c.Mats[SatThu.K_STD_OPEN] = opened + 1;
            double xp = MatThat.Xp(SatThu.BOX_XP[t] * SatThu.BoxDecay(opened + 1), c.Lvl, c.Rebirth); GainXp(xp);
            Log($"Mở bảo rương: nhận {Js.Grp(xp)} kinh nghiệm.", "good");
            // Linh thạch phối phương: server đọc số rương đã mở trước khi cộng (nGotAwardTime), nên truyền opened
            BqStdPf(t, opened);
            if (c.Mats[SatThu.K_DMD] >= 1) { c.Mats[SatThu.K_DMD] = 2; c.Mats[SatThu.K_DMD_BOX] = (double)((long)c.Mats[SatThu.K_DMD_BOX] | (1L << (t - 1))); Log("Hoàn thành nhiệm vụ mở rương!", "quest"); }
            if (t == SatThu.LDC)
            {
                var r = StRngX;
                if (r.Chance(SatThu.LDC_MANH_P)) StGive(SatThu.MANH, 1, "Nhận được");
                if (r.Chance(SatThu.LDC_MANH10_P)) StGive(SatThu.MANH, 10, "Nhận được");
            }
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Đích của auto trong đường: rương mở được gần nhất, không thì boss, Kim bài sát thủ gần nhất; ngoài lúc đánh thì null</summary>
        Pt StdGoal(DungeonState d)
        {
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var kv in d.Std.Chest) { var m = MobAlive(kv.Key); if (m == null) continue; double q = Dist(m.X, m.Y, p.X, p.Y) * 0.5; if (q < bd) { bd = q; best = m; } }
            if (best != null && StdOpenWhy(best.Id) != "Võ công của bạn còn kém quá, không thể mở rương.") return new Pt(best.X, best.Y);
            best = null; bd = double.MaxValue;
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue;
                double q = Dist(m.X, m.Y, p.X, p.Y) * (d.Std.Kind.TryGetValue(m.Id, out int t) && t != SatThu.KB ? 0.6 : 1); if (q < bd) { bd = q; best = m; }
            }
            return best == null ? null : new Pt(best.X, best.Y);
        }
        bool StdIsProp(Actor m) => InStd && Dungeon.Props.Contains(m.Id);

        /* ---------------- Đường Minh Đức: nhiệm vụ mở rương ---------------- */

        public double DmdState => C.Mats[SatThu.K_DMD];
        public double DmdDone => C.Mats[SatThu.K_DMD_N];
        public string DmdAcceptWhy()
        {
            var c = C;
            if (!NearNpc(SatThu.NPC_DMD)) return "Phải đứng gần Đường Minh Đức.";
            if (c.Lvl < SatThu.DMD_LVL) return $"Đẳng cấp {Js.Grp(SatThu.DMD_LVL)} trở lên mới có thể nhận nhiệm vụ này!";
            var (sk, lv) = SatThu.TopSkill(ChanVoData.RouteOf(c.Branch)); if (sk != null && SkillLv(sk) < lv) return "Phải học đầy đủ võ công cấp 55 mới có thể nhận nhiệm vụ này!";
            if (DmdState >= 1) return "Các hạ đang thực hiện nhiệm vụ nên không thể nhận thêm nhiệm vụ mới!";
            return null;
        }
        public bool DmdAccept()
        {
            if (DmdAcceptWhy() != null) return false;
            C.Mats[SatThu.K_DMD] = 1; C.Mats[SatThu.K_DMD_BOX] = 0;
            Log("Đường Minh Đức: Đã nhận nhiệm vụ mở rương, khi nào thực hiện xong hãy tìm ta để trả nhiệm vụ!", "quest"); Rev++; return true;
        }
        /// <summary>Lý do chưa trả được (big: 3 Mặt nạ và 99 Vật phẩm Xu, gấp đôi kinh nghiệm); null là trả được</summary>
        public string DmdTurnInWhy(bool big)
        {
            if (!NearNpc(SatThu.NPC_DMD)) return "Phải đứng gần Đường Minh Đức.";
            if (GoodsAll(SatThu.MAT_NA) < (big ? 3 : 1)) return big ? "Trả nhiệm vụ này cần có 3 mặt nạ Sát Thủ Đường." : "Các hạ không mang theo Mặt nạ Sát Thủ Đường nên không thể trả nhiệm vụ!";
            if (big && GoodsAll(TrangBiBoCt.XU) < SatThu.DMD_XU) return "Các hạ không mang theo đủ Xu vật phẩm nên không thể trả nhiệm vụ!";
            if (DmdDone >= SatThu.DMD_MAX) return "Mỗi đợt Sát Thủ Đường chỉ cho phép hoàn thành nhiệm vụ mở rương 4 lần.";
            if (DmdState < 2) return "Các hạ chưa hoàn thành nhiệm vụ sao lại đến tìm ta đòi phần thưởng!";
            return null;
        }
        /// <summary>Trả nhiệm vụ mở rương: kinh nghiệm theo từng loại rương đã mở (5, 7,5, 10 triệu; gấp đôi khi trả bằng 3 mặt nạ và 99 Xu). Trái cây, Huân chương dũng sĩ game chưa có công dụng nên bỏ [Đ]</summary>
        public bool DmdTurnIn(bool big)
        {
            if (DmdTurnInWhy(big) != null) return false;
            var c = C; TakeGoods(SatThu.MAT_NA, big ? 3 : 1); if (big) TakeGoods(TrangBiBoCt.XU, SatThu.DMD_XU);
            long bits = (long)c.Mats[SatThu.K_DMD_BOX]; double xp = 0;
            for (int t = 1; t <= 3; t++) if ((bits & (1L << (t - 1))) != 0) xp += MatThat.Xp(SatThu.DMD_XP[t] * (big ? 2 : 1), c.Lvl, c.Rebirth);
            GainXp(xp); c.Mats[SatThu.K_DMD] = 0; c.Mats[SatThu.K_DMD_BOX] = 0; c.Mats[SatThu.K_DMD_N] = DmdDone + 1;
            Log($"Đường Minh Đức: đa tạ. Nhận {Js.Grp(xp)} kinh nghiệm.", "good"); Rev++; return true;
        }
    }
}
