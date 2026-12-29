// Lương Sơn Quần Hùng Hội (Data/LuongSon.cs; docs/thiet-ke/luong-son.md): vào ở Đới Tông ba thành; ải 1 tới 4 (thường) hay ải 5 (Thiên Kiêu), rồi
// Tụ Nghĩa Đường; hai ải ẩn thay ải 2, 3, 4; mỗi ải chờ, đánh, qua ải; rương, Rương Hảo Hán, Kim Rương lật bài; nhiệm vụ ngày ở Đới Tông.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Phần riêng của Lương Sơn trong DungeonState</summary>
    public sealed class LsState
    {
        public int Mode = LuongSon.NORMAL, Routes;
        public double MissionLeft = 4 * 3600;
        /// <summary>"wait" chờ (đội trưởng nói với NPC chờ), "hunt" săn ở ải 3, "fight" đánh, "pass" qua ải; T là giây của pha</summary>
        public string Phase = "wait"; public double PhaseLeft = LuongSon.WAIT_MAX, T;
        /// <summary>Ải ẩn đang thay ải nào (2, 3, 4); 0 là không</summary>
        public int Replaced;
        /// <summary>Boss đã gặp ở lượt này (id 1..18), boss chính đang đánh và hộ vệ; ải 5 bốn boss; số boss đã hạ ở ải 5, 6</summary>
        public readonly HashSet<int> Seen = new HashSet<int>();
        public readonly List<double> Bosses = new List<double>(), Guards = new List<double>();
        public readonly Dictionary<double, int> BossOf = new Dictionary<double, int>();
        public int Kills;
        /// <summary>NPC chờ, NPC chờ thứ hai, Đới Tông qua ải</summary>
        public double WaitId, Wait2Id, PassId;
        /// <summary>Quái gọi thêm, vật (đợt quái, rương hiệu ứng, thú săn, trợ thủ, công tắc, cơ quan, tượng); giây sống; loại</summary>
        public readonly List<double> Adds = new List<double>();
        public readonly Dictionary<double, double> Life = new Dictionary<double, double>();
        public readonly Dictionary<double, int> Kind = new Dictionary<double, int>();
        /// <summary>Mốc đợt kế (quái, rương hiệu ứng, thú, đối thủ, công tắc), nhịp hiệu ứng</summary>
        public double WaveAt, BuffAt, RivalAt, SwitchAt, Tick;
        /// <summary>Ải 2: trợ thủ đang đứng, giây hồi; ải 3: điểm đội, điểm đối thủ, đã săn xong, đã học Khí Ngưng Thần Công, giây hồi</summary>
        public double HelperId, HelperCd, QiCd; public int Score, Rival, HelperType = -1; public bool HuntDone, Qi;
        /// <summary>Ải 4: lần làm mới này đã bật cơ quan chưa, loại đang đứng</summary>
        public bool SwitchUsed; public int MachineType = -1;
        /// <summary>Ải ẩn Oẳn tù tì: số thắng, thua của người chơi; số người thắng của đội</summary>
        public int RpsWin, RpsLose, RpsTeamWin; public bool RpsDone;
        /// <summary>Lần cuối mỗi người bị bẫy đưa về</summary>
        public readonly Dictionary<double, double> TrapAt = new Dictionary<double, double>();
        /// <summary>Rương: Đồng, Bạc, Hảo Hán chưa mở; bảng của Rương Đồng, Hảo Hán; Kim Rương (bảng 1 hay 2), đã mở, lá miễn phí còn, lá trả phí đã lật</summary>
        public readonly List<double> Chests = new List<double>();
        public readonly Dictionary<double, string> ChestTable = new Dictionary<double, string>();
        public double KimId; public int KimN; public bool KimOpened; public int FreeLeft, PaidUsed;
    }

    public partial class Game
    {
        public bool InLs => Dungeon != null && Dungeon.Id == LuongSon.ID;
        Rng lsRng;
        Rng LsRng => lsRng ?? (lsRng = new Rng(0x7a1b + nid));
        readonly Dictionary<string, MobDef> lsDefs = new Dictionary<string, MobDef>();
        Actor LsMob(DungeonState d, string key, string name, double x, double y, bool prop = false) => DunMob(d, lsDefs, "ls", LuongSonGen.MOBS[key], name ?? key, x, y, prop);
        /// <summary>Điểm POS (đếm từ 1; 10 BOSS, 11, 12 WAIT, 13 PASS, 14..17 công tắc ải 4) của ải st (ải ẩn dùng ải bị thay)</summary>
        static double[] LsPos(int st, int pos) { var a = LuongSonGen.POS[st]; int i = pos - 1; return new[] { a[i * 2], a[i * 2 + 1] }; }
        int LsBase(DungeonState d) => d.Stage >= LuongSon.HIDE_RPS ? d.Ls.Replaced : d.Stage;
        public bool LsIsProp(Actor m) => InLs && m != null && Dungeon.Props.Contains(m.Id);

        /* ---------------- Vào ---------------- */

        public double LsToday => C.Mats[LuongSon.K_DAY] == Economy.DayOf(C.Epoch) ? C.Mats[LuongSon.K_N] : 0;

        /// <summary>
        /// Vì sao chưa vào được (entrynpc_.lua dòng 237 tới 345); null là vào được: đứng gần Đới Tông, đội từ 2 người (tính cả bot), ai cũng cấp 90 và đã
        /// vào lưu phái, chưa đủ 32 lượt hôm nay; vé tkl: đội trưởng 4 Thiên Kiêu Lệnh (sang thẳng ải 5), không thì 20 tinh lực của người chơi
        /// </summary>
        public string LsWhy(bool tkl)
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(Map.Def.Id + "_ls")) return "Phải đứng gần Thần Hành Thái Bảo Đới Tông.";
            if (Allies.Count + 1 < LuongSon.PARTY_MIN) return $"Cần tổ đội từ {LuongSon.PARTY_MIN} người (tính cả đồng đội).";
            if (C.Lvl < LuongSon.ENTER_LVL || Allies.Exists(a => a.Lvl < LuongSon.ENTER_LVL)) return $"Mọi người trong đội phải từ cấp {Js.Grp(LuongSon.ENTER_LVL)}.";
            if (string.IsNullOrEmpty(C.Sect) || C.Sect == "tanthu") return "Phải gia nhập môn phái mới vào được.";
            if (LsToday >= LuongSon.DAY_MAX) return $"Hôm nay đã vào đủ {Js.Grp(LuongSon.DAY_MAX)} lượt.";
            if (tkl) return TklHave() < LuongSon.TKL ? $"Thiên Kiêu Lệnh mang theo trên người không đủ {Js.Grp(LuongSon.TKL)}!" : null;
            return TinhLucWhy(LuongSon.ENERGY);
        }

        public bool EnterLs(bool tkl)
        {
            var why = LsWhy(tkl); if (why != null) { Log(why, "bad"); return false; }
            if (tkl) { TklPay(LuongSon.TKL); C.Mats[LuongSon.K_JUYI] = Math.Max(0, C.Mats[LuongSon.K_JUYI]) + LuongSon.JUYI_ENTER; } else TinhLucUse(LuongSon.ENERGY);
            double day = Economy.DayOf(C.Epoch);
            if (C.Mats[LuongSon.K_DAY] != day) { C.Mats[LuongSon.K_DAY] = day; C.Mats[LuongSon.K_N] = 0; }
            C.Mats[LuongSon.K_N] = C.Mats[LuongSon.K_N] + 1;
            string town = Map.Def.Id; var ex = LuongSonGen.TOWNS.TryGetValue(town, out var tp) ? new Pt(tp[2], tp[3]) : new Pt(Player.X, Player.Y);
            int mode = tkl ? LuongSon.THIEN_KIEU : LuongSon.NORMAL;
            var d = new DungeonState { Id = LuongSon.ID, Stage = 0, Lvl = 85, MobLvl = 85, Back = town, BackAt = ex, Ls = new LsState { Mode = mode, Routes = YvRoutes() } };
            Stop(); Channel = null;
            Dungeon = null; Enter(LuongSonGen.MAP, new Pt(LuongSonGen.ENTRY[0], LuongSonGen.ENTRY[1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            Log($"Vào {LuongSon.NAME} bản {LuongSon.ModeName(mode)} (lượt {Js.Grp(C.Mats[LuongSon.K_N])}/{Js.Grp(LuongSon.DAY_MAX)} hôm nay). Đội có {d.Ls.Routes} lưu phái.", "quest");
            LsWait(d, tkl ? 5 : 1);
            return true;
        }

        /* ---------------- Dọn, đặt người ---------------- */

        void LsRemove(DungeonState d, double id)
        {
            Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); d.Props.Remove(id);
            var v = d.Ls; v.Adds.Remove(id); v.Life.Remove(id); v.Kind.Remove(id); v.Bosses.Remove(id); v.Guards.Remove(id); v.BossOf.Remove(id); v.Chests.Remove(id); v.ChestTable.Remove(id);
        }
        /// <summary>Dọn quái của ải (giữ rương khi keepChests)</summary>
        void LsClear(DungeonState d, bool keepChests)
        {
            var v = d.Ls; var keep = new HashSet<double>();
            if (keepChests) { foreach (var c in v.Chests) keep.Add(c); if (v.KimId != 0) keep.Add(v.KimId); }
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && !keep.Contains(m.Id));
            d.Mine.RemoveWhere(id => !keep.Contains(id)); d.Props.RemoveWhere(id => !keep.Contains(id));
            v.Adds.Clear(); v.Life.Clear(); v.Kind.Clear(); v.Bosses.Clear(); v.Guards.Clear(); v.BossOf.Clear(); v.TrapAt.Clear();
            if (!keepChests) { v.Chests.Clear(); v.ChestTable.Clear(); v.KimId = 0; v.KimOpened = false; v.FreeLeft = v.PaidUsed = 0; }
            v.WaitId = v.Wait2Id = v.PassId = v.HelperId = 0; v.MachineType = -1;
            Zones.RemoveAll(z => !z.Friendly);
        }
        void LsPlace(Actor a, double[] at, bool revive)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)), at[1] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)))) ?? new Pt(at[0], at[1]);
            a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>();
            if (revive && (a.Hp <= 0 || a.State == "dead")) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; }
            if (a == Player) { Order = null; Queued = null; }
        }
        void LsMoveTeam(double[] at, bool revive) { LsPlace(Player, at, revive); foreach (var a in Allies) LsPlace(a, at, revive); }
        /// <summary>Hồi sinh, hồi đầy cả đội tại chỗ (Tụ Nghĩa sau mỗi boss, ải 5 mỗi 30 giây)</summary>
        void LsReviveAll(double inv)
        {
            var all = new List<Actor> { Player }; all.AddRange(Allies);
            foreach (var a in all)
            {
                if (a.Hp <= 0 || a.State == "dead") { a.State = "idle"; a.StateT = 0; }
                a.Hp = a.St.HpMax; a.Mp = a.St.MpMax;
                if (inv > 0) AddBuff(a, new Buff { Id = "ls_vodich", Name = "Vô địch", T = inv, Dur = inv, Good = true, Inv = true, Color = "#ffe6a8" });
            }
            Rev++;
        }

        /* ---------------- Nhịp ải ---------------- */

        /// <summary>Bước chờ của ải st: dọn ải, dựng NPC chờ; đội đứng ở chỗ của ải (Tụ Nghĩa giữ chỗ khi chờ boss kế)</summary>
        void LsWait(DungeonState d, int st)
        {
            var v = d.Ls; bool again = d.Stage == st && st == 6;
            d.Stage = st; d.Done = false; d.BossUp = false; d.BossId = 0;
            LsClear(d, again);
            if (!again) v.Kills = 0;
            v.Phase = "wait"; v.PhaseLeft = LuongSon.WAIT_MAX; v.T = 0;
            var S = LuongSonGen.SETS; int b = LsBase(d);
            switch (st)
            {
                case 1: v.WaitId = LsMob(d, S["st1_wait"][0], null, LsPos(1, 11)[0], LsPos(1, 11)[1], true).Id; v.Wait2Id = LsMob(d, S["st1_wait"][1], null, LsPos(1, 12)[0], LsPos(1, 12)[1], true).Id; break;
                case 2: v.WaitId = LsMob(d, S["lo_tuan_nghia"][0], null, LsPos(2, 11)[0], LsPos(2, 11)[1], true).Id; break;
                case 3: v.WaitId = LsMob(d, S["st3_wait"][0], null, LsPos(3, 11)[0], LsPos(3, 11)[1], true).Id; v.Wait2Id = LsMob(d, S["st3_wait"][1], "Tiểu Lý Quảng Hoa Vinh", LsPos(3, 12)[0], LsPos(3, 12)[1], true).Id; v.HuntDone = false; v.Qi = false; v.Score = v.Rival = 0; break;
                case 4: v.WaitId = LsMob(d, S["thang_long"][0], null, LsPos(4, 11)[0], LsPos(4, 11)[1], true).Id; break;
                case 5: v.WaitId = LsMob(d, S["doi_tong"][0], null, LuongSonGen.ST5_WAIT[0], LuongSonGen.ST5_WAIT[1], true).Id; break;
                case 6:
                    v.WaitId = LsMob(d, S["doi_tong"][0], null, LuongSonGen.ST6_WAIT[0], LuongSonGen.ST6_WAIT[1], true).Id;
                    // 18 tượng hảo hán (trừ boss đã gặp ở Tụ Nghĩa)
                    var t6 = LuongSonGen.ST6_STATUE;
                    for (int i = 1; i <= 18; i++) { var sm = LsMob(d, LuongSonGen.BOSS[i], null, t6[(i - 1) * 2], t6[(i - 1) * 2 + 1], true); v.Adds.Add(sm.Id); v.Kind[sm.Id] = 60 + i; }
                    break;
                case LuongSon.HIDE_RPS: v.WaitId = LsMob(d, S["nap_na"][0], "Nạp Na", LsPos(b, 10)[0], LsPos(b, 10)[1], true).Id; v.RpsWin = v.RpsLose = v.RpsTeamWin = 0; v.RpsDone = false; break;
                case LuongSon.HIDE_KNIGHT: v.WaitId = LsMob(d, S["doi_tong"][0], null, LsPos(b, 11)[0], LsPos(b, 11)[1], true).Id; break;
            }
            if (!again) LsMoveTeam(st == 5 ? LuongSonGen.ST5_START : st == 6 ? LuongSonGen.ST6_WAIT : st == 1 ? LuongSonGen.ENTRY : LsPos(b, 13), true);
            Log(st == 6 ? $"{LuongSon.STAGE_NAME[6]}: nói với Đới Tông để tiếp nhận khiêu chiến ({Js.Grp(LuongSon.ST6_TKL)} Thiên Kiêu Lệnh mỗi boss, tối đa {LuongSon.ST6_MAX} boss)."
                : $"Ải {LuongSon.STAGE_NAME[st]}: đội trưởng nói với {MobAlive(v.WaitId)?.Name} để bắt đầu (tối đa {Js.Grp(LuongSon.WAIT_MAX / 60)} phút).", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Vì sao đội trưởng chưa bắt đầu ải được; null là được: đang chờ, còn sống, đứng gần NPC chờ (ải 6 còn đủ lệnh)</summary>
        public string LsStartWhy()
        {
            if (!InLs) return "Đang không ở trong Lương Sơn.";
            var d = Dungeon; var v = d.Ls; if (v.Phase != "wait") return "Ải đang diễn ra.";
            if (Dead) return "Đang trọng thương.";
            var w = MobAlive(v.WaitId); var w2 = MobAlive(v.Wait2Id);
            if ((w == null || Dist(Player.X, Player.Y, w.X, w.Y) > 3) && (w2 == null || Dist(Player.X, Player.Y, w2.X, w2.Y) > 3)) return "Đứng gần NPC của ải mới nói chuyện được.";
            if (d.Stage == 6)
            {
                if (v.Kills >= LuongSon.ST6_MAX) return "Đã khiêu chiến đủ 4 vị hảo hán.";
                if (TklHave() < LuongSon.ST6_TKL) return "Mang theo trên người Thiên Kiêu Lệnh không đủ!";
            }
            return null;
        }
        /// <summary>"Ta chấp nhận khiêu chiến": ải 3 chưa săn thì bắt đầu săn; còn lại mở trận (ải 6 trả 1 Thiên Kiêu Lệnh mỗi boss)</summary>
        public bool LsStart()
        {
            var why = LsStartWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ls; int st = d.Stage, b = LsBase(d);
            if (st == 3 && !v.HuntDone) { LsHuntStart(d); return true; }
            if (st == 6) { TklPay(LuongSon.ST6_TKL); C.Mats[LuongSon.K_JUYI] = Math.Max(0, C.Mats[LuongSon.K_JUYI]) + LuongSon.JUYI_BOSS; }
            Log($"Bạn: {LuongSon.SAY_ACCEPT}.", "chat-me");
            v.Phase = "fight"; v.PhaseLeft = st == LuongSon.HIDE_RPS ? LuongSon.RPS_T : st == LuongSon.HIDE_KNIGHT ? LuongSon.KNIGHT_T : LuongSon.FIGHT_MAX; v.T = 0;
            v.WaveAt = 0; v.BuffAt = 0; v.SwitchAt = 0; v.SwitchUsed = false;
            var S = LuongSonGen.SETS;
            switch (st)
            {
                case 1: case 2: case 3: case 4: case 6:
                {
                    var at = st == 6 ? LuongSonGen.ST6_BOSS : LsPos(st, 10);
                    if (st != 6) LsMoveTeam(at, false);
                    var boss = LsSpawnBoss(d, st == 6 ? (C.Mats[LuongSon.K_JUYI] >= LuongSon.JUYI_HIGH ? 2 : 3) : 1, at);
                    // Ải 1: hai NPC chờ ra đánh (tFightModel) [suy luận]
                    if (st == 1) { foreach (var id in new[] { v.WaitId, v.Wait2Id }) { var w = MobAlive(id); if (w == null) continue; var key = w.Def.Name == "Trương Thanh vướn rau" ? S["st1_wait"][0] : S["st1_wait"][1]; double x = w.X, y = w.Y; LsRemove(d, id); var f = LsMob(d, key, null, x, y); v.Adds.Add(f.Id); } v.WaitId = v.Wait2Id = 0; }
                    if (st == 6) { foreach (var id in new List<double>(v.Adds)) if (v.Kind.TryGetValue(id, out var k) && k == 60 + v.BossOf[boss.Id]) LsRemove(d, id); }
                    Log($"{boss.Name} xuất hiện!", "bad");
                    break;
                }
                case 5:
                    for (int i = 0; i < 4; i++) LsSpawnBoss(d, 1, LsPos(4, LuongSon.MACHINE_POS[i]));
                    LsGod(LuongSon.GOD_T); v.Tick = 0;
                    Log("Bốn vị hảo hán cùng xuất hiện! Cả đội nhận Thiên thần hạ phàm.", "bad"); break;
                case LuongSon.HIDE_RPS: Log("Nạp Na: Chơi oẳn tù tì với ta! Mỗi người tới hai thắng hay hai thua.", "chat"); LsRpsAllies(d); break;
                case LuongSon.HIDE_KNIGHT:
                    for (int i = 0; i < 4; i++) { var p = LsPos(b, LuongSon.KNIGHT_POS[i]); var k = LsMob(d, S["hiep_si"][i], null, p[0], p[1]); v.Adds.Add(k.Id); }
                    Log("Bốn hiệp sĩ cùng Bang chúng vây đánh! Cầm cự 3 phút.", "bad"); break;
            }
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>
        /// Chọn và dựng boss theo BossRate[rate] (tmission.lua dòng 54 tới 98): bốc nhóm theo trọng số, trong nhóm bốc đều boss chưa gặp ở lượt
        /// này, nhóm đã gặp hết thì lùi xuống nhóm sau; boss cùng hai hộ vệ lệch ±3 ô thế giới. Bốc trúng nhóm 1 ở Tụ Nghĩa thì bộ đếm về 0
        /// </summary>
        Actor LsSpawnBoss(DungeonState d, int rate, double[] at)
        {
            var v = d.Ls; var w = LuongSon.BOSS_RATE[rate]; double sum = 0; foreach (var x in w) sum += x;
            double r = LsRng.Next() * sum; int grp = 5; for (int i = 0; i < 5; i++) { if (r < w[i]) { grp = i + 1; break; } r -= w[i]; }
            int id = 0;
            for (int tries = 0; tries < 5 && id == 0; tries++)
            {
                var c = new List<int>(); for (int i = 1; i <= 18; i++) if (LuongSonGen.BOSS_GROUP[i] == grp && !v.Seen.Contains(i)) c.Add(i);
                if (c.Count > 0) id = c[(int)LsRng.Int(0, c.Count - 1)]; else grp = grp % 5 + 1;
            }
            if (id == 0) id = 7 + (int)LsRng.Int(0, 11);
            v.Seen.Add(id); if (rate == 2 && LuongSonGen.BOSS_GROUP[id] == 1) C.Mats[LuongSon.K_JUYI] = 0;
            var b = LsMob(d, LuongSonGen.BOSS[id], null, at[0], at[1]); v.Bosses.Add(b.Id); v.BossOf[b.Id] = id;
            for (int i = 0; i < 2; i++) { var g = LsMob(d, LuongSonGen.GUARD[id][i], null, at[0] + (i == 0 ? -LuongSon.GUARD_OFF : LuongSon.GUARD_OFF), at[1] + LuongSon.GUARD_OFF); v.Guards.Add(g.Id); }
            d.BossId = b.Id; d.BossUp = true;
            return b;
        }
        /// <summary>Thiên thần hạ phàm (ải 5): công ngoại, nội +700%, sinh lực tối đa +300% (game chưa có buff sinh lực tối đa, quy ra giảm 75% sát thương nhận [Đ]), miễn trạng thái bất lợi</summary>
        void LsGod(double t)
        {
            var all = new List<Actor> { Player }; all.AddRange(Allies);
            foreach (var a in all) { a.Buffs.RemoveAll(b => b.Id == "ls_than"); AddBuff(a, new Buff { Id = "ls_than", Name = "Thiên thần hạ phàm", T = t, Dur = t, Good = true, AtkP = LuongSon.GOD_ATK, Dr = 1 - 1 / (1 + LuongSon.GOD_HP), Immune = 1, Color = "#ffe6a8" }); }
            Refresh();
        }

        /// <summary>Mỗi nhịp ở Lương Sơn (TickDungeon gọi): trần của pha, bẫy, cả đội gục; kịch bản ải (Game.LuongSon.Stages.cs)</summary>
        void TickLs(DungeonState d, double dt)
        {
            var v = d.Ls ??= new LsState();
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            v.PhaseLeft -= dt; v.T += dt;
            if (v.HelperCd > 0) v.HelperCd = Math.Max(0, v.HelperCd - dt);
            if (v.QiCd > 0) v.QiCd = Math.Max(0, v.QiCd - dt);
            if (v.Life.Count > 0) foreach (var id in new List<double>(v.Life.Keys)) { v.Life[id] -= dt; if (v.Life[id] <= 0) LsRemove(d, id); }
            if (v.Phase == "wait" || v.Phase == "pass")
            {
                if (v.PhaseLeft <= 0) { LeaveDungeon(v.Phase == "wait" ? "Quá giờ chờ, Lương Sơn đóng lại, cả đội được đưa về thành." : $"Đã rời {LuongSon.NAME}, cả đội được đưa về thành."); return; }
                return;
            }
            if (v.PhaseLeft <= 0)
            {
                if (v.Phase == "hunt") { LsHuntEnd(d); return; }
                if (d.Stage == LuongSon.HIDE_RPS || d.Stage == LuongSon.HIDE_KNIGHT) { LsPass(d, 0); return; }
                LeaveDungeon("Hết thời gian vượt ải, Lương Sơn đóng lại, cả đội được đưa về thành."); return;
            }
            BossAura(d.Mine, dt);
            LsTraps(d);
            // Cả đội gục là đóng phó bản (stagebase.lua dòng 214 tới 232); ải 5 không có điều kiện này
            if (d.Stage != 5 && Dead && !Allies.Exists(a => a.Hp > 0)) { LeaveDungeon("Cả đội đã gục, Lương Sơn đóng lại."); return; }
            if (v.Phase == "hunt") { LsHunt(d, dt); return; }
            LsStage(d, dt);
        }

        /// <summary>Bẫy: lúc đánh, giẫm bẫy 1 tới 9 thì bị đưa về chỗ boss của ải; bẫy 10 ngoài ải 5 thì đưa về đầu đường (head.lua dòng 524 tới 542)</summary>
        void LsTraps(DungeonState d)
        {
            var v = d.Ls; var tr = LuongSonGen.TRAPS; int b = LsBase(d);
            var who = new List<Actor>(); if (!Dead) who.Add(Player); foreach (var a in Allies) if (a.Hp > 0) who.Add(a);
            foreach (var a in who)
                for (int i = 0; i + 3 < tr.Length; i += 4)
                {
                    if (Dist(a.X, a.Y, tr[i + 1], tr[i + 2]) > tr[i + 3]) continue;
                    if (v.TrapAt.TryGetValue(a.Id, out var at) && v.T - at < 1) break;
                    v.TrapAt[a.Id] = v.T;
                    if ((int)tr[i] == 10) { if (d.Stage != 5) { LsPlace(a, LuongSonGen.TRAP10_BACK, false); if (a == Player) Log("Không biết đường đi.", "bad"); } }
                    else { LsPlace(a, d.Stage == 6 ? LuongSonGen.ST6_BOSS : d.Stage == 5 ? LuongSonGen.ST5_START : LsPos(b, 10), false); if (a == Player) Log("Không được rời khu ải khi đang chiến đấu.", "bad"); }
                    break;
                }
        }

        /// <summary>
        /// Qua ải (OnBossDeath, stagebase.lua dòng 234 tới 274) hay hạ một boss ở ải 5, 6 (k là thứ tự boss, 0 là ải thường): kinh nghiệm nhân hệ
        /// số lưu phái; rương cạnh chỗ boss; nhiệm vụ ngày; ải 1 tới 4 và ải ẩn sang pha qua ải với Đới Tông
        /// </summary>
        void LsPass(DungeonState d, int k, double x = double.NaN, double y = double.NaN)
        {
            var v = d.Ls; int st = d.Stage, b = LsBase(d);
            double cx = double.IsNaN(x) ? (st == 6 ? LuongSonGen.ST6_BOSS[0] : LsPos(Math.Max(1, b), 10)[0]) : x, cy = double.IsNaN(y) ? (st == 6 ? LuongSonGen.ST6_BOSS[1] : LsPos(Math.Max(1, b), 10)[1]) : y;
            double jx2 = st == 6 ? (k >= 4 ? LuongSon.XP_TN_LAST : LuongSon.XP_TN) : st == 5 ? LuongSon.XP[Math.Min(4, k)] : LuongSon.XP[Math.Min(4, b)];
            double xp = WorldBoss.Xp(jx2 * (1 + VanKiemTrungCards.ROUTE_XP_ADD[Math.Max(0, Math.Min(7, v.Routes - 1))]), C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Vượt ải {LuongSon.STAGE_NAME[st]}{(k > 0 ? $" (boss thứ {k})" : "")}! Nhận {Js.Grp(xp)} kinh nghiệm ({v.Routes} lưu phái).", "good");
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua)
            SktGive(SuKienThang.SRC_DUN, "Vượt ải " + LuongSon.STAGE_NAME[st]);
            // Rương: ải 1, 2, 3 (và ải ẩn thay 2, 3): Rương Đồng theo ải, 4 Rương Bạc; ải 4: Kim Rương 1; ải 5 boss 1-3 như ải 1-3, boss 4 Kim Rương 1;
            // Tụ Nghĩa boss 1-3: Rương Hảo Hán, 4 Rương Bạc, Rương Đồng 4-6; boss 4: Kim Rương 2 và Rương Hảo Hán
            int tier = st == 5 ? k : st == 6 ? 0 : b;
            if (st == 6)
            {
                int grp = LuongSonGen.BOSS_GROUP[v.BossOf.TryGetValue(d.BossId, out var bid) ? bid : 7];
                LsChest(d, "IBbaoxiang", "Rương Hảo Hán", LuongSon.HAOHAN[grp], cx, cy);
                // Boss nhóm 4: Túi mật tịch sư môn cao cấp 2,8% (box.lua tClause4), gieo riêng ngoài bảng thẻ (Sim/Game.MatTichNguon.cs)
                MtLsRoll(grp);
                // Tẩy Trần Đan 4% (nhóm 4), 5% (nhóm 5) theo box.lua, gieo riêng (Sim/Game.KinhMach.cs)
                KmLsRoll(grp);
                if (k < 4) { LsChest(d, "tongbaoxiang", "Rương Đồng", "LS_tong" + (3 + k), cx, cy); for (int i = 0; i < LuongSon.YIN_N; i++) LsChest(d, "yinbaoxiang", "Rương Bạc", "LS_yin", cx, cy); }
                else LsKim(d, 2, cx, cy);
            }
            else if (tier >= 1 && tier <= 3) { LsChest(d, "tongbaoxiang", "Rương Đồng", "LS_tong" + tier, cx, cy); for (int i = 0; i < LuongSon.YIN_N; i++) LsChest(d, "yinbaoxiang", "Rương Bạc", "LS_yin", cx, cy); }
            else if (tier == 4) LsKim(d, 1, cx, cy);
            // Nhiệm vụ ngày: qua ải 4 hay đủ 4 boss ải 5 (việc 1); boss 4 Tụ Nghĩa (việc 2)
            if (st == 4 || b == 4 && st >= LuongSon.HIDE_RPS || st == 5 && k >= 4) LsTaskAdd(0, 0);
            if (st == 6 && k >= 4) LsTaskAdd(1, 0);
            if (st == 5 && k < 4 || st == 6 && k < 4) { Emit(new QuestEvent()); Rev++; return; }
            // Sang pha qua ải: dọn quái (giữ rương), Đới Tông qua ải
            foreach (var id in new List<double>(v.Adds)) if (!v.Kind.TryGetValue(id, out var kk) || kk < 60) LsRemove(d, id);
            foreach (var id in new List<double>(v.Guards)) LsRemove(d, id);
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; }
            d.Done = true; d.BossUp = false; d.BossId = 0;
            v.Phase = "pass"; v.PhaseLeft = LuongSon.PASS_MAX; v.T = 0;
            if (st != 6) v.PassId = LsMob(d, LuongSonGen.SETS["doi_tong"][0], null, st == 5 ? LsPos(4, 13)[0] : LsPos(b, 13)[0], st == 5 ? LsPos(4, 13)[1] : LsPos(b, 13)[1], true).Id;
            Log(st == 6 ? "Đã khiêu chiến đủ 4 vị hảo hán. Nói với Đới Tông để về." : $"Đội trưởng nói với Đới Tông \"{LuongSon.SAY_NEXT}\"; mở rương trước khi đi.", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        /// <summary>Đặt một rương mẫu key tên name rút bảng table, lệch ±5 ô thế giới quanh (x, y)</summary>
        void LsChest(DungeonState d, string key, string name, string table, double x, double y)
        {
            double r = 5.0 / 3; var m = LsMob(d, key, name, x + LsRng.Range(-r, r), y + LsRng.Range(-r, r), true);
            d.Ls.Chests.Add(m.Id); d.Ls.ChestTable[m.Id] = table;
        }
        void LsKim(DungeonState d, int n, double x, double y)
        {
            var m = LsMob(d, "jinbaoxiang", "Kim Rương", x, y, true); d.Ls.KimId = m.Id; d.Ls.KimN = n; d.Ls.KimOpened = false;
            Log("Xuất hiện Kim Rương: mở rương để lật một lá miễn phí, thêm tối đa 8 lá trả phí (1 Thiên Kiêu Lệnh mỗi lá).", "quest");
        }

        /// <summary>Vì sao chưa sang ải kế được; null là được: ở pha qua ải, đứng gần Đới Tông</summary>
        public string LsNextWhy()
        {
            if (!InLs) return "Đang không ở trong Lương Sơn.";
            var d = Dungeon; var v = d.Ls; if (v.Phase != "pass") return "Chưa vượt ải.";
            if (d.Stage == 6) return "Tụ Nghĩa Đường là ải cuối.";
            var p = MobAlive(v.PassId); if (p == null || Dist(Player.X, Player.Y, p.X, p.Y) > 3) return "Đứng gần Đới Tông mới nói chuyện được.";
            return null;
        }
        /// <summary>
        /// "Tiến vào cửa ải tiếp theo" (head.lua dòng 481 tới 516): thường 1 → 2 → 3 → 4 → 6, Thiên Kiêu 5 → 6; sang ải 2, 3, 4 thì 9% thay bằng một
        /// trong hai ải ẩn; rương còn lại biến mất
        /// </summary>
        public bool LsNext()
        {
            var why = LsNextWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ls; int b = LsBase(d);
            int next = d.Stage == 5 || b == 4 ? 6 : b + 1;
            v.Replaced = 0;
            if (next >= 2 && next <= 4 && LsRng.Chance(LuongSon.HIDE_P)) { v.Replaced = next; next = LsRng.Chance(0.5) ? LuongSon.HIDE_RPS : LuongSon.HIDE_KNIGHT; Log($"Đới Tông: Hôm nay có chuyện lạ, ải {LuongSon.STAGE_NAME[v.Replaced]} đổi thành {LuongSon.STAGE_NAME[next]}!", "quest"); }
            Log($"Bạn: {LuongSon.SAY_NEXT}.", "chat-me");
            LsWait(d, next); return true;
        }
        /// <summary>Vì sao chưa về được: Tụ Nghĩa Đường, đứng gần Đới Tông, không đang đánh</summary>
        public string LsLeaveWhy()
        {
            if (!InLs) return "Đang không ở trong Lương Sơn.";
            var d = Dungeon; var v = d.Ls; if (d.Stage != 6 || v.Phase == "fight") return "Chỉ về được ở Tụ Nghĩa Đường khi không đang khiêu chiến.";
            var w = MobAlive(v.WaitId); if (w == null || Dist(Player.X, Player.Y, w.X, w.Y) > 3) return "Đứng gần Đới Tông mới nói chuyện được.";
            return null;
        }
        /// <summary>"Không chơi nữa, ta muốn về nhà" (stage_6.lua preClose)</summary>
        public bool LsLeave() { var why = LsLeaveWhy(); if (why != null) { Log(why, "bad"); return false; } LeaveDungeon($"Rời {LuongSon.NAME}."); return true; }

        /* ---------------- Rương, lật bài ---------------- */

        public Actor LsNearChest()
        {
            if (!InLs) return null; var v = Dungeon.Ls; Actor best = null; double bd = 2.5;
            var ids = new List<double>(v.Chests); if (v.KimId != 0 && !v.KimOpened) ids.Add(v.KimId);
            foreach (var id in ids) { var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        public string LsChestWhy(double id)
        {
            if (!InLs) return "Đang không ở trong Lương Sơn.";
            var m = MobAlive(id); if (m == null) return "Rương đã bị mở.";
            if (Dist(m.X, m.Y, Player.X, Player.Y) > 2.5) return "Đứng gần rương hơn mới mở được.";
            if (Dead) return "Đang trọng thương.";
            if (m.Name == "Rương Bạc" && TklHave() < LuongSon.YIN_TKL) return $"Mở Rương Bạc cần {Js.Grp(LuongSon.YIN_TKL)} Thiên Kiêu Lệnh!";
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Mở rương: Rương Đồng miễn phí, Rương Bạc 2 Thiên Kiêu Lệnh, Rương Hảo Hán của người trả lệnh gọi boss; Kim Rương mở lật bài</summary>
        public bool LsChestOpen(double id)
        {
            var why = LsChestWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ls; var m = MobAlive(id);
            if (id == v.KimId) { v.KimOpened = true; v.FreeLeft = 1; v.PaidUsed = 0; LsRemove(d, id); v.KimId = id; Log("Đã mở Kim Rương: lật một lá miễn phí, thêm tối đa 8 lá trả phí.", "quest"); Rev++; return true; }
            if (m.Name == "Rương Bạc") { TklPay(LuongSon.YIN_TKL); C.Mats[LuongSon.K_JUYI] = Math.Max(0, C.Mats[LuongSon.K_JUYI]) + LuongSon.JUYI_YIN; }
            var t = v.ChestTable[id]; string nm = m.Name; LsRemove(d, id);
            LsGive(t, nm); Rev++; return true;
        }
        void LsGive(string table, string from) => DunGive(DunRoll(LuongSonCardsGen.TABLES[table], LsRng), from, LuongSon.NAME, LuongSonCardsGen.TABLES, LsRng);
        public string LsFlipWhy(bool paid)
        {
            if (!InLs || !Dungeon.Ls.KimOpened) return "Chưa mở Kim Rương.";
            var v = Dungeon.Ls; if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            if (!paid) return v.FreeLeft > 0 ? null : "Đã lật lá miễn phí.";
            if (v.PaidUsed >= LuongSon.CARDS) return "Đã lật hết 8 lá trả phí.";
            return TklHave() < LuongSon.PAID_TKL ? "Mang theo trên người Thiên Kiêu Lệnh không đủ!" : null;
        }
        public bool LsFlip(bool paid)
        {
            var why = LsFlipWhy(paid); if (why != null) { Log(why, "bad"); return false; }
            var v = Dungeon.Ls; if (paid) { TklPay(LuongSon.PAID_TKL); v.PaidUsed++; } else v.FreeLeft--;
            LsGive((paid ? "LS_jin_IB" : "LS_jin_free") + v.KimN, paid ? "Lá trả phí" : "Lá miễn phí"); Rev++; return true;
        }

        /* ---------------- Nhiệm vụ ngày (daily_tasks.lua) ---------------- */

        static string LsTk(int i, string f) => LuongSon.K_TASK + i + "_" + f;
        bool LsTaskToday(int i) => C.Mats[LsTk(i, "ngay")] == Economy.DayOf(C.Epoch);
        /// <summary>Đã nhận việc i hôm nay (chưa trả); đã đạt; đã trả</summary>
        public bool LsTaskHeld(int i) => LsTaskToday(i) && C.Mats[LsTk(i, "giu")] == 1;
        public bool LsTaskMet(int i) => LsTaskHeld(i) && C.Mats[LsTk(i, "xong")] == 1;
        public bool LsTaskDone(int i) => LsTaskToday(i) && C.Mats[LsTk(i, "giu")] == 2;
        /// <summary>Boss chỉ định của việc 3 (id 1..18, bốc đều trong 12 boss nhóm 4, 5 lúc nhận)</summary>
        public int LsTaskBoss => (int)Math.Max(0, C.Mats[LsTk(2, "boss")]);
        public string LsTaskWhy(int i)
        {
            if (!NearNpc(Map.Def.Id + "_ls")) return "Phải đứng gần Thần Hành Thái Bảo Đới Tông.";
            if (LsTaskHeld(i)) return "Đang làm việc này.";
            if (LsTaskDone(i)) return "Hôm nay đã trả việc này.";
            return null;
        }
        public bool LsTaskTake(int i)
        {
            var why = LsTaskWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[LsTk(i, "ngay")] = Economy.DayOf(C.Epoch); C.Mats[LsTk(i, "giu")] = 1; C.Mats[LsTk(i, "xong")] = 0;
            if (i == 2) C.Mats[LsTk(2, "boss")] = 7 + (int)LsRng.Int(0, 11);
            Log($"Nhận việc {LuongSon.TASK_NAME[i]}: {(i == 2 ? $"hạ {LuongSonGen.BOSS[LsTaskBoss]}." : LuongSon.TASK_SAY[i])}", "quest"); Rev++; return true;
        }
        /// <summary>Đánh dấu việc i đạt (bossId: boss vừa hạ, cho việc 3)</summary>
        void LsTaskAdd(int i, int bossId)
        {
            if (!LsTaskHeld(i) || LsTaskMet(i)) return;
            if (i == 2 && bossId != LsTaskBoss) return;
            C.Mats[LsTk(i, "xong")] = 1; Log($"Việc {LuongSon.TASK_NAME[i]} đã xong, về Đới Tông trả việc.", "quest");
        }
        public string LsTaskClaimWhy(int i)
        {
            if (!NearNpc(Map.Def.Id + "_ls")) return "Phải đứng gần Thần Hành Thái Bảo Đới Tông.";
            if (!LsTaskHeld(i)) return "Chưa nhận việc này.";
            return LsTaskMet(i) ? null : "Chưa xong việc.";
        }
        /// <summary>Trả việc i: kinh nghiệm cố định 3, 4, 6 triệu JX2, 1 Huân chương anh hùng, chân khí 100, 200, 300 (Data/KinhMach.cs), một món rút ở bảng tự do</summary>
        public bool LsTaskClaim(int i)
        {
            var why = LsTaskClaimWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[LsTk(i, "giu")] = 2;
            double xp = WorldBoss.Xp(LuongSon.TASK_XP[i], C.Lvl, C.Rebirth); GainXp(xp);
            string hc = VanSuc.HUAN_CHUONG; C.Mats[hc] = Math.Max(0, C.Mats[hc]) + 1;
            Log($"Trả việc {LuongSon.TASK_NAME[i]}: {Js.Grp(xp)} kinh nghiệm, 1 Huân chương anh hùng.", "good");
            KmGainQi(KinhMach.QI_DAILY[i + 1], "Việc " + LuongSon.TASK_NAME[i]);
            // Dung Luyện, nguồn tạm (dung-luyen.md mục 3.5): một lần rút thưởng miễn phí Ly Đảo
            DlDungeonDraw("Việc " + LuongSon.TASK_NAME[i]);
            LsGive("LS_daily" + (i + 1), "Thưởng việc " + LuongSon.TASK_NAME[i]);
            // Thần Tài Bảo Rương: trả việc ngày Lương Sơn được 1 Mộc Rương (award.lua vaf_liangshan_daily_task, get_award_woodenbox)
            TtbGive(1, "Việc " + LuongSon.TASK_NAME[i]);
            // Tụ Bảo Trai: khiêu chiến sơ diễn, trung dũng được 1 Huyền Thạch khóa (tubaotrai_main.lua liangshan 1chuyan, 2zhongyong)
            if (TuBaoTrai.LsStone(i)) TbtStone("Việc " + LuongSon.TASK_NAME[i]);
            Rev++; return true;
        }

        /// <summary>Đích của auto: chờ thì NPC chờ, đánh thì boss hay quái gần nhất, qua ải thì Đới Tông</summary>
        Pt LsGoal(DungeonState d)
        {
            var v = d.Ls;
            if (v.Phase == "wait") { var w = MobAlive(v.WaitId); return w == null ? null : new Pt(w.X, w.Y); }
            if (v.Phase == "pass") { var p = MobAlive(v.PassId); return p == null ? null : new Pt(p.X, p.Y); }
            var b = MobAlive(d.BossId); if (b != null) return new Pt(b.X, b.Y);
            Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q < bd) { bd = q; best = m; } }
            return best == null ? null : new Pt(best.X, best.Y);
        }
    }
}
