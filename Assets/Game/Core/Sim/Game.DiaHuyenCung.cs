// Địa Huyền Cung (Data/DiaHuyenCung.cs; docs/thiet-ke/dia-huyen-cung.md): vào ở Vân Hi Hòa (Phượng Tường); cửa, Tiền Điện, Trung Điện, Hậu Điện
// (thường) hay năm kẻ địch cùng lúc (Thiên Kiêu), rồi hậu trường Mộ Hậu Chủ Sứ; thua chỉ theo hạn của pha; rương, lật bài, nhiệm vụ ngày.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Phần riêng của Địa Huyền Cung trong DungeonState</summary>
    public sealed class DhcState
    {
        public int Mode = DiaHuyenCung.NORMAL, Routes;
        /// <summary>
        /// Pha: "prep" cửa (đội trưởng nói với Lâu La), "run" Lâu La chạy, "open" mở màn ải 1, "fight" đánh, "after" sau ải 1, 2 (nói với Liễu Hiên),
        /// "talk" Cung Chủ nói chuyện (ải 3), "wait" hậu trường chờ, "end" hậu trường kết thúc; T là giây của pha
        /// </summary>
        public string Phase = "prep"; public double PhaseLeft = DiaHuyenCung.S0, T;
        /// <summary>NPC: Lâu La, boss chính, Liễu Hiên, Lưu Như Phong, Thám Tử Tuần Tra</summary>
        public double ScoutId, BossId, LhId, LnpId, TtId;
        /// <summary>Ải 1: sự kiện (1, 2, 3), cờ thưởng thêm; ải 2: người đã cứu, đã chết, đã thả, lúc thả kế</summary>
        public int Ev, Flag, Saved, Died, Released; public double RunAt;
        /// <summary>Quái, vật gọi thêm; loại; giây sống; sinh lực của người chạy (vật nên giữ riêng)</summary>
        public readonly List<double> Adds = new List<double>();
        public readonly Dictionary<double, int> Kind = new Dictionary<double, int>();
        public readonly Dictionary<double, double> Life = new Dictionary<double, double>();
        public readonly Dictionary<double, double> RunHp = new Dictionary<double, double>();
        /// <summary>Nhịp hiệu ứng, nhịp con tin; bản Thiên Kiêu, hậu trường: số kẻ địch đã hạ, bậc boss hậu trường</summary>
        public double Tick, Tick2; public int Kills, Tier;
        /// <summary>Lần cuối mỗi người giẫm bẫy</summary>
        public readonly Dictionary<double, double> TrapAt = new Dictionary<double, double>();
        /// <summary>Rương: Đồng, Bạc, Mật Rương; bảng; Kim Rương (1, 2), đã mở, lá miễn phí còn, lá trả phí đã lật</summary>
        public readonly List<double> Chests = new List<double>();
        public readonly Dictionary<double, string> ChestTable = new Dictionary<double, string>();
        public double KimId; public int KimN; public bool KimOpened; public int FreeLeft, PaidUsed;
    }

    public partial class Game
    {
        public bool InDhc => Dungeon != null && Dungeon.Id == DiaHuyenCung.ID;
        Rng dhcRng;
        Rng DhcRng => dhcRng ?? (dhcRng = new Rng(0x7a1d + nid));
        readonly Dictionary<string, MobDef> dhcDefs = new Dictionary<string, MobDef>();
        Actor DhcMob(DungeonState d, string key, string name, double[] at, bool prop = false) => DunMob(d, dhcDefs, "dhc", DiaHuyenCungGen.MOBS[key], name ?? DiaHuyenCung.Shown(key), at[0], at[1], prop);
        static double[] DhcPt(double[] a, int i) => new[] { a[i * 2], a[i * 2 + 1] };
        public bool DhcIsProp(Actor m) => InDhc && m != null && Dungeon.Props.Contains(m.Id);

        /* ---------------- Vào ---------------- */

        /// <summary>
        /// Vì sao chưa vào được (entrynpc.lua dòng 65 tới 163); null là vào được: đứng gần Vân Hi Hòa, đội từ 4 người thuộc 3 lưu phái trở lên (tính cả
        /// bot), ai cũng cấp 80 tới 99 và đã vào lưu phái; vé tkl: đội trưởng 8 Thiên Kiêu Lệnh, không thì 20 tinh lực của người chơi
        /// </summary>
        public string DhcWhy(bool tkl)
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(DiaHuyenCung.NPC_ID)) return "Phải đứng gần Côn Lôn Phái Vân Hi Hòa.";
            if (Allies.Count + 1 < DiaHuyenCung.PARTY_MIN) return $"Cần tổ đội từ {DiaHuyenCung.PARTY_MIN} người (tính cả đồng đội).";
            if (YvRoutes() < DiaHuyenCung.ROUTES) return $"Đội cần từ {DiaHuyenCung.ROUTES} lưu phái khác nhau, hiện có {YvRoutes()}.";
            bool bad(double l) => l < DiaHuyenCung.LVL_MIN || l > DiaHuyenCung.LVL_MAX;
            if (bad(C.Lvl) || Allies.Exists(a => bad(a.Lvl))) return $"Mọi người trong đội phải từ cấp {Js.Grp(DiaHuyenCung.LVL_MIN)} tới {Js.Grp(DiaHuyenCung.LVL_MAX)}.";
            if (string.IsNullOrEmpty(C.Sect) || C.Sect == "tanthu") return "Phải gia nhập môn phái mới vào được.";
            if (tkl) return TklHave() < DiaHuyenCung.TKL ? $"Thiên Kiêu Lệnh mang theo trên người không đủ {Js.Grp(DiaHuyenCung.TKL)}!" : null;
            return TinhLucWhy(DiaHuyenCung.ENERGY);
        }

        public bool EnterDhc(bool tkl)
        {
            var why = DhcWhy(tkl); if (why != null) { Log(why, "bad"); return false; }
            if (tkl) { TklPay(DiaHuyenCung.TKL); DhcScore(DiaHuyenCung.TKL); } else TinhLucUse(DiaHuyenCung.ENERGY);
            int mode = tkl ? DiaHuyenCung.THIEN_KIEU : DiaHuyenCung.NORMAL;
            var d = new DungeonState { Id = DiaHuyenCung.ID, Stage = 0, Lvl = 80, MobLvl = 80, Back = DiaHuyenCungGen.TOWN, BackAt = new Pt(DiaHuyenCungGen.EXIT[0], DiaHuyenCungGen.EXIT[1]), Dhc = new DhcState { Mode = mode, Routes = YvRoutes() } };
            Stop(); Channel = null;
            Dungeon = null; Enter(DiaHuyenCungGen.MAP, new Pt(DiaHuyenCungGen.ENTRY[0], DiaHuyenCungGen.ENTRY[1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            Log($"Vào {DiaHuyenCung.NAME} bản {DiaHuyenCung.ModeName(mode)}. Đội có {d.Dhc.Routes} lưu phái.", "quest");
            if (tkl) DhcStageX(d); else DhcPrep(d);
            return true;
        }
        void DhcScore(double n) => C.Mats[DiaHuyenCung.K_SCORE] = Math.Max(0, C.Mats[DiaHuyenCung.K_SCORE]) + n;

        /* ---------------- Dọn, đặt người ---------------- */

        void DhcRemove(DungeonState d, double id)
        {
            Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); d.Props.Remove(id);
            var v = d.Dhc; v.Adds.Remove(id); v.Kind.Remove(id); v.Life.Remove(id); v.Chests.Remove(id); v.ChestTable.Remove(id); v.RunHp.Remove(id);
        }
        void DhcClear(DungeonState d, bool keepChests)
        {
            var v = d.Dhc; var keep = new HashSet<double>();
            if (keepChests) { foreach (var c in v.Chests) keep.Add(c); if (v.KimId != 0) keep.Add(v.KimId); }
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && !keep.Contains(m.Id));
            d.Mine.RemoveWhere(id => !keep.Contains(id)); d.Props.RemoveWhere(id => !keep.Contains(id));
            v.Adds.Clear(); v.Kind.Clear(); v.Life.Clear(); v.RunHp.Clear(); v.TrapAt.Clear();
            if (!keepChests) { v.Chests.Clear(); v.ChestTable.Clear(); v.KimId = 0; v.KimOpened = false; v.FreeLeft = v.PaidUsed = 0; }
            v.ScoutId = v.BossId = v.LhId = v.LnpId = v.TtId = 0; d.BossId = 0; d.BossUp = false;
            Zones.RemoveAll(z => !z.Friendly);
        }
        void DhcMoveTeam(double[] at)
        {
            var all = new List<Actor> { Player }; all.AddRange(Allies);
            foreach (var a in all)
            {
                var p = PathFind.NearestFree(Map, new Pt(at[0] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)), at[1] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)))) ?? new Pt(at[0], at[1]);
                a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>();
                if (a == Player) { Order = null; Queued = null; }
            }
        }
        /// <summary>Hồi sinh, hồi đầy cả đội (reviveAll lúc qua ải; bản Thiên Kiêu mỗi 15 giây kèm vô địch)</summary>
        void DhcReviveAll(double inv)
        {
            var all = new List<Actor> { Player }; all.AddRange(Allies);
            foreach (var a in all)
            {
                if (a.Hp <= 0 || a.State == "dead") { a.State = "idle"; a.StateT = 0; }
                a.Hp = a.St.HpMax; a.Mp = a.St.MpMax;
                if (inv > 0) AddBuff(a, new Buff { Id = "dhc_vodich", Name = "Vô địch", T = inv, Dur = inv, Good = true, Inv = true, Color = "#ffe6a8" });
            }
            Rev++;
        }
        static double[] DhcReset(int st) => DhcPt(DiaHuyenCungGen.RESET, Math.Min(3, st));

        /* ---------------- Các pha ---------------- */

        /// <summary>Cửa (stage0.lua): Lâu La Thám Tử đứng chờ 120 giây</summary>
        void DhcPrep(DungeonState d)
        {
            var v = d.Dhc; d.Stage = 0; DhcClear(d, false);
            v.Phase = "prep"; v.PhaseLeft = DiaHuyenCung.S0; v.T = 0;
            v.ScoutId = DhcMob(d, "Tuần La Lâu Địa", "Lâu La Thám Tử", DiaHuyenCungGen.ST0_SCOUT, true).Id;
            Log($"Đội trưởng nói với Lâu La Thám Tử \"{DiaHuyenCung.SAY_S0}\" để vào Tiền Điện (tối đa {Js.Grp(DiaHuyenCung.S0)} giây).", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        /// <summary>Vì sao đội trưởng chưa nói được với NPC của pha; null là được (Lâu La ở cửa, Liễu Hiên sau ải 1, 2, Cung Chủ ở Hậu Điện, Thám Tử ở hậu trường)</summary>
        public string DhcTalkWhy()
        {
            if (!InDhc) return "Đang không ở trong Địa Huyền Cung.";
            var d = Dungeon; var v = d.Dhc; if (Dead) return "Đang trọng thương.";
            double id = v.Phase == "prep" ? v.ScoutId : v.Phase == "after" ? v.LhId : v.Phase == "talk" ? v.BossId : v.Phase == "wait" ? v.TtId : 0;
            if (id == 0) return v.Phase == "fight" ? "Đang chiến đấu." : "Không có ai để nói chuyện.";
            var m = MobAlive(id); if (m == null || Dist(Player.X, Player.Y, m.X, m.Y) > 3) return "Đứng gần NPC mới nói chuyện được.";
            if (v.Phase == "wait")
            {
                if (v.Kills >= DiaHuyenCung.XX_MAX) return "Đã truy đủ bốn kẻ chủ mưu.";
                // Không lấy Thiên Âm Mật Rương thì không gọi được boss sau (stagexx.lua perStart)
                foreach (var c in v.Chests) { var cm = MobAlive(c); if (cm != null && v.ChestTable[c].StartsWith("DHC_mat", StringComparison.Ordinal)) return $"Mở {cm.Name} trước đã."; }
                if (TklHave() < DiaHuyenCung.XX_TKL) return $"Mang theo trên người Thiên Kiêu Lệnh không đủ {Js.Grp(DiaHuyenCung.XX_TKL)}!";
            }
            return null;
        }
        /// <summary>Đội trưởng nói với NPC của pha: cửa thì Lâu La chạy rồi sang Tiền Điện; sau ải 1 thì sang Trung Điện; sau ải 2 thì sang Hậu Điện; Cung Chủ thì mở trận; hậu trường thì truy Mộ Hậu Chủ Sứ</summary>
        public bool DhcTalk()
        {
            var why = DhcTalkWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Dhc;
            switch (v.Phase)
            {
                case "prep":
                {
                    Log($"Bạn: {DiaHuyenCung.SAY_S0}", "chat-me");
                    var s = MobAlive(v.ScoutId); double[] at = { s.X, s.Y }; DhcRemove(d, v.ScoutId);
                    var e = DhcMob(d, "Tuần La Lâu Địa", "Lâu La Thám Tử", at); v.ScoutId = e.Id; DhcGo(e, DiaHuyenCungGen.ST0_RUN);
                    v.Phase = "run"; v.PhaseLeft = DiaHuyenCung.SCOUT_RUN; v.T = 0; break;
                }
                case "after":
                    Log(d.Stage == 1 ? $"Bạn: {DiaHuyenCung.SAY_S1}" : "Bạn: Đi thôi.", "chat-me");
                    if (d.Stage == 1) DhcStage2(d); else DhcStage3(d);
                    break;
                case "talk": Log($"Bạn: {DiaHuyenCung.SAY_S3}", "chat-me"); DhcFight3(d); break;
                case "wait": DhcChallenge(d); break;
            }
            Emit(new QuestEvent()); Rev++; return true;
        }
        void DhcGo(Actor m, double[] at)
        {
            var dst = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]);
            var path = PathFind.FindPath(Map, new Pt(m.X, m.Y), dst);
            if (path.Count > 0) { m.Path = path; m.State = "move"; m.StateT = 0; }
            m.Home = dst;
        }

        /// <summary>Tiền Điện: mở màn 10 giây (giây 1 Pháp Sư hiện, giây 6 bốc sự kiện), đánh 450 giây</summary>
        void DhcStage1(DungeonState d)
        {
            var v = d.Dhc; d.Stage = 1; DhcClear(d, false);
            v.Phase = "open"; v.PhaseLeft = DiaHuyenCung.S1_OPEN; v.T = 0; v.Ev = 0; v.Flag = 0;
            Log($"{DiaHuyenCung.STAGE_NAME[1]}: Thiên Âm Pháp Sư sắp xuất hiện!", "quest");
        }
        /// <summary>Trung Điện (stage2.lua): đánh 600 giây ngay; Ngục Tốt cùng bốn Tuyền Cứ; người chạy; Hàn Băng, Liệt Hỏa Trận</summary>
        void DhcStage2(DungeonState d)
        {
            var v = d.Dhc; d.Stage = 2; DhcClear(d, false);
            DhcMoveTeam(DhcReset(2));
            v.Phase = "fight"; v.PhaseLeft = DiaHuyenCung.S2_FIGHT; v.T = 0; v.Saved = v.Died = v.Released = 0; v.RunAt = 0;
            var b = DhcMob(d, "Thiên Âm Ngục Tốt Địa", "Đầu Sỏ Ngục Tốt Thiên Âm", DiaHuyenCungGen.ST2_BOSS); v.BossId = b.Id; d.BossId = b.Id; d.BossUp = true;
            for (int i = 0; i < 4; i++) { var t = DhcMob(d, "Tuyền Cứ Địa", "Tuyền Cứ", DhcPt(DiaHuyenCungGen.ST2_TC, i)); v.Adds.Add(t.Id); v.Kind[t.Id] = 20; }
            Log($"{DiaHuyenCung.STAGE_NAME[2]}: Đầu Sỏ Ngục Tốt Thiên Âm và bốn Tuyền Cứ! Hộ tống nhân sĩ bị giam cầm chạy ra.", "bad");
        }
        /// <summary>Hậu Điện (stage3.lua): Cung Chủ ở dạng nói chuyện 120 giây, con tin quanh nó; Liễu Hiên ngã ở giây 4</summary>
        void DhcStage3(DungeonState d)
        {
            var v = d.Dhc; d.Stage = 3;
            var keep = new List<double>(); foreach (var id in v.Adds) if (v.Kind.TryGetValue(id, out var k) && k == 30) keep.Add(id);
            foreach (var id in new List<double>(v.Adds)) if (!keep.Contains(id)) DhcRemove(d, id);
            foreach (var c in new List<double>(v.Chests)) DhcRemove(d, c); if (v.LhId != 0) DhcRemove(d, v.LhId);
            DhcMoveTeam(DhcReset(3));
            // Võ Lâm Tinh Anh đã cứu đi theo đội
            foreach (var id in keep) { var a = MobAlive(id); if (a != null) { var p = PathFind.NearestFree(Map, new Pt(DiaHuyenCungGen.RESET[6] + DhcRng.Range(-2, 2), DiaHuyenCungGen.RESET[7] + DhcRng.Range(-2, 2))); if (p != null) { a.X = a.Px = p.X; a.Y = a.Py = p.Y; } } }
            v.Phase = "talk"; v.PhaseLeft = DiaHuyenCung.S3_TALK; v.T = 0; v.Tick2 = 0;
            v.BossId = DhcMob(d, "Địa Huyền Cung Cung Chủ Địa", "Cung Chủ Địa Huyền Cung", DiaHuyenCungGen.ST3_BOSS, true).Id;
            v.LhId = DhcMob(d, "Liễu Hiên Địa", "Nga My Liễu Hiên", DhcPt(DiaHuyenCungGen.RESET, 3), true).Id;
            int n = Math.Max(0, DiaHuyenCung.HOSTAGE_BASE - v.Died - v.Saved); double r = 5.0 / 3;
            for (int i = 0; i < n; i++)
            {
                var h = DhcMob(d, "Giam Cầm Nhân Sĩ Địa" + (i % 10 + 1), "Đệ tử bị giam cầm", new[] { DiaHuyenCungGen.ST3_BOSS[0] + DhcRng.Range(-r, r), DiaHuyenCungGen.ST3_BOSS[1] + DhcRng.Range(-r, r) }, true);
                v.Adds.Add(h.Id); v.Kind[h.Id] = 31;
            }
            Log($"{DiaHuyenCung.STAGE_NAME[3]}: Cung Chủ Địa Huyền Cung cùng {n} đệ tử bị giam cầm. Đội trưởng nói \"{DiaHuyenCung.SAY_S3}\" để ra tay (hay chờ hết {Js.Grp(DiaHuyenCung.S3_TALK)} giây).", "quest");
        }
        /// <summary>Hậu Điện mở trận: Cung Chủ thành địch, đi tới chỗ tung Cửu Long Hội Tụ; con tin gục thì hóa Cương Thi</summary>
        void DhcFight3(DungeonState d)
        {
            var v = d.Dhc; var c = MobAlive(v.BossId); double[] at = c != null ? new[] { c.X, c.Y } : DiaHuyenCungGen.ST3_BOSS;
            if (c != null) DhcRemove(d, c.Id);
            var b = DhcMob(d, "Địa Huyền Cung Cung Chủ Địa", "Cung Chủ Địa Huyền Cung", at); v.BossId = b.Id; d.BossId = b.Id; d.BossUp = true; DhcGo(b, DiaHuyenCungGen.ST3_GO);
            v.Phase = "fight"; v.PhaseLeft = DiaHuyenCung.S3_FIGHT; v.T = 0; v.Tick2 = 0;
            Log("Cung Chủ Địa Huyền Cung ra tay!", "bad");
        }
        /// <summary>Bản Thiên Kiêu (stagex.lua): năm kẻ địch cùng lúc, Thiên thần hạ phàm 10 phút, mỗi 15 giây hồi sinh kèm vô địch</summary>
        void DhcStageX(DungeonState d)
        {
            var v = d.Dhc; d.Stage = DiaHuyenCung.ST_X; DhcClear(d, false); DhcMoveTeam(DhcReset(3));
            v.Phase = "fight"; v.PhaseLeft = DiaHuyenCung.SX_FIGHT; v.T = 0; v.Kills = 0; v.Tick = 0;
            string[] keys = { "Địa Huyền Cung Cung Chủ Địa", "Thiên Âm Pháp Sư Địa", "Thiên Âm Ngục Tốt Địa", "Người gỗ1", "Người gỗ1" };
            string[] names = { "Cung Chủ Địa Huyền Cung", "Thiên Âm Thầy Mo", "Đầu Sỏ Ngục Tốt Thiên Âm", "Tinh Anh Địa Huyền Cung", "Tinh Anh Địa Huyền Cung" };
            for (int i = 0; i < 5; i++) { var m = DhcMob(d, keys[i], names[i], DhcPt(DiaHuyenCungGen.STX, i)); v.Adds.Add(m.Id); v.Kind[m.Id] = i == 0 ? 40 : 41; if (i == 0) { v.BossId = m.Id; d.BossId = m.Id; d.BossUp = true; } }
            DhcGod();
            Log("Năm kẻ địch cùng lúc! Cả đội nhận Thiên thần hạ phàm.", "bad");
        }
        void DhcGod()
        {
            var all = new List<Actor> { Player }; all.AddRange(Allies);
            foreach (var a in all) { a.Buffs.RemoveAll(b => b.Id == "dhc_than"); AddBuff(a, new Buff { Id = "dhc_than", Name = "Thiên thần hạ phàm", T = DiaHuyenCung.GOD_T, Dur = DiaHuyenCung.GOD_T, Good = true, AtkP = LuongSon.GOD_ATK, Dr = 1 - 1 / (1 + LuongSon.GOD_HP), Immune = 1, Color = "#ffe6a8" }); }
            Refresh();
        }
        /// <summary>Hậu trường (stagexx.lua): Thám Tử Tuần Tra chờ 180 giây mỗi lần</summary>
        void DhcStageXX(DungeonState d, bool first)
        {
            var v = d.Dhc; if (first) { d.Stage = DiaHuyenCung.ST_XX; v.Kills = 0; }
            if (v.TtId == 0 || MobAlive(v.TtId) == null) v.TtId = DhcMob(d, "Minh Giáo Thám Tự Địa", "Thám Tử Tuần Tra", DiaHuyenCungGen.SXX_SCOUT, true).Id;
            v.Phase = "wait"; v.PhaseLeft = DiaHuyenCung.XX_WAIT; v.T = 0; d.BossUp = false; d.BossId = 0; v.BossId = 0;
            Log($"{DiaHuyenCung.STAGE_NAME[5]}: nói với Thám Tử Tuần Tra \"{DiaHuyenCung.SAY_XX}\" ({Js.Grp(DiaHuyenCung.XX_TKL)} Thiên Kiêu Lệnh mỗi lần, tối đa {DiaHuyenCung.XX_MAX} kẻ).", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        /// <summary>"Truy tìm Kẻ Chủ Mưu": trả 2 Thiên Kiêu Lệnh, bốc boss theo bậc (bossMod dưới 50, bossMod2 từ 50); ra bậc 4 thì bộ đếm về 0</summary>
        void DhcChallenge(DungeonState d)
        {
            var v = d.Dhc; TklPay(DiaHuyenCung.XX_TKL); DhcScore(DiaHuyenCung.XX_TKL);
            var w = C.Mats[DiaHuyenCung.K_SCORE] >= DiaHuyenCung.SCORE_HIGH ? DiaHuyenCung.XX_W2 : DiaHuyenCung.XX_W;
            double sum = 0; for (int t = 1; t <= 4; t++) foreach (var x in w[t]) sum += x;
            double r = DhcRng.Next() * sum; int tier = 1, idx = 0;
            for (int t = 1; t <= 4 && r >= 0; t++) for (int i = 0; i < w[t].Length; i++) { if (r < w[t][i]) { tier = t; idx = i; r = -1; break; } r -= w[t][i]; }
            if (tier == 4) C.Mats[DiaHuyenCung.K_SCORE] = 0;
            var key = DiaHuyenCung.XX_BOSS[tier][idx]; var b = DhcMob(d, key, null, DiaHuyenCungGen.SXX_BOSS); v.BossId = b.Id; v.Tier = tier; d.BossId = b.Id; d.BossUp = true;
            v.Phase = "fight"; v.PhaseLeft = DiaHuyenCung.XX_FIGHT; v.T = 0;
            Log($"Bạn: {DiaHuyenCung.SAY_XX}.", "chat-me"); Log($"{b.Name} xuất hiện!", "bad");
        }

        /* ---------------- Nhịp ---------------- */

        void TickDhc(DungeonState d, double dt)
        {
            var v = d.Dhc ??= new DhcState();
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            v.PhaseLeft -= dt; v.T += dt;
            if (v.Life.Count > 0) foreach (var id in new List<double>(v.Life.Keys)) { v.Life[id] -= dt; if (v.Life[id] <= 0) DhcRemove(d, id); }
            DhcTraps(d);
            if (Dungeon != d) return;
            switch (v.Phase)
            {
                case "prep": case "after": case "wait":
                    if (v.PhaseLeft <= 0) { if (d.Stage == 1 && v.Phase == "after") { DhcStage2(d); return; } LeaveDungeon("Quá giờ, Địa Huyền Cung đóng lại, cả đội được đưa về thành."); }
                    return;
                case "end":
                    if (v.PhaseLeft <= 0) LeaveDungeon($"Đã rời {DiaHuyenCung.NAME}.");
                    return;
                case "run":
                    if (v.PhaseLeft <= 0 || MobAlive(v.ScoutId) == null) { if (MobAlive(v.ScoutId) != null) DhcRemove(d, v.ScoutId); DhcStage1(d); }
                    return;
                case "talk":
                    // Giây 4 Cung Chủ tung Cửu Long Hội Tụ, Liễu Hiên ngã; giây 6 Liễu Hiên biến mất; hết 120 giây thì tự ra tay
                    if (v.LhId != 0 && v.T >= 6) { DhcRemove(d, v.LhId); v.LhId = 0; Log("Cung Chủ tung Cửu Long Hội Tụ, Nga My Liễu Hiên ngã xuống!", "bad"); }
                    if (v.PhaseLeft <= 0) DhcFight3(d);
                    return;
            }
            BossAura(d.Mine, dt);
            if (v.Phase == "open") { DhcOpen1(d); if (v.PhaseLeft <= 0) { v.Phase = "fight"; v.PhaseLeft = DiaHuyenCung.S1_FIGHT; v.T = 10; } return; }
            // Đánh: hết hạn thì đóng phó bản (hậu trường thì sang pha kết thúc)
            if (v.PhaseLeft <= 0)
            {
                if (d.Stage == DiaHuyenCung.ST_XX) { v.Phase = "end"; v.PhaseLeft = DiaHuyenCung.XX_END; return; }
                LeaveDungeon("Hết thời gian vượt ải, Địa Huyền Cung đóng lại, cả đội được đưa về thành."); return;
            }
            switch (d.Stage)
            {
                case 1: DhcSt1(d, dt); break;
                case 2: DhcSt2(d, dt); break;
                case 3: DhcSt3(d, dt); break;
                case DiaHuyenCung.ST_X: DhcStX(d, dt); break;
                case DiaHuyenCung.ST_XX: DhcStXX(d); break;
            }
        }

        /// <summary>Hai dải bẫy: giẫm thì về chỗ đặt lại của ải; bẫy 2 sau Trung Điện thì sang Hậu Điện</summary>
        void DhcTraps(DungeonState d)
        {
            var v = d.Dhc; var p = Player; if (Dead) return;
            foreach (var (tr, n) in new[] { (DiaHuyenCungGen.TRAP1, 1), (DiaHuyenCungGen.TRAP2, 2) })
                for (int i = 0; i + 1 < tr.Length; i += 2)
                {
                    if (Dist(p.X, p.Y, tr[i], tr[i + 1]) > 0.7) continue;
                    if (v.TrapAt.TryGetValue(p.Id, out var at) && v.T - at < 1 && v.T >= at) return;
                    v.TrapAt[p.Id] = v.T;
                    if (n == 2 && d.Stage == 2 && v.Phase == "after") { DhcStage3(d); return; }
                    if (v.Phase == "fight" || v.Phase == "open") { DhcMoveTeam(DhcReset(d.Stage)); Log("Không được rời điện khi đang chiến đấu.", "bad"); }
                    return;
                }
        }

        /* ---------------- Ải 1: Tiền Điện ---------------- */

        void DhcOpen1(DungeonState d)
        {
            var v = d.Dhc;
            if (v.BossId == 0 && v.T >= 1)
            {
                var b = DhcMob(d, "Thiên Âm Pháp Sư Địa", "Thiên Âm Thầy Mo", DiaHuyenCungGen.ST1_BOSS); v.BossId = b.Id; d.BossId = b.Id; d.BossUp = true; DhcGo(b, DiaHuyenCungGen.ST1_GO);
                Log("Thiên Âm Thầy Mo xuất hiện!", "bad");
            }
            if (v.Ev == 0 && v.T >= DiaHuyenCung.EV_T)
            {
                double r = DhcRng.Next(); var ev = DiaHuyenCungGen.ST1_EV;
                if (r < DiaHuyenCung.EV1_P)
                {
                    v.Ev = 1; v.Flag = 10;
                    var a = DhcMob(d, "Thiên Quân Địa", "Thiên Quân", DhcPt(ev, 0)); v.Adds.Add(a.Id); v.Kind[a.Id] = 11;
                    var b = DhcMob(d, "Vạn Mã Địa", "Vạn Mã", DhcPt(ev, 1)); v.Adds.Add(b.Id); v.Kind[b.Id] = 12;
                    Log("Thiên Quân và Vạn Mã tới tiếp viện! Hạ cả hai trước Thầy Mo để có thưởng thêm.", "bad");
                }
                else if (r < DiaHuyenCung.EV1_P + DiaHuyenCung.EV2_P)
                {
                    v.Ev = 2; v.Flag = 20;
                    var a = DhcMob(d, "Nam Cung Vãn Vãn Địa", "Nam Cung Vãn Vãn", DhcPt(ev, 2)); v.Adds.Add(a.Id); v.Kind[a.Id] = 13;
                    var b = DhcMob(d, "Nam Cung Tử Quyên Địa", "Nam Cung Tử Quyên", DhcPt(ev, 3)); v.Adds.Add(b.Id); v.Kind[b.Id] = 13;
                    Log("Nam Cung tỷ muội chặn đường! Đánh bại cả hai trước Thầy Mo để có thưởng thêm.", "bad");
                }
                else
                {
                    // Lâm Xung phe người chơi: đứng làm vật nên không gục [Đ]; giữ được thì có thưởng thêm
                    v.Ev = 3; v.Flag = 32;
                    var a = DhcMob(d, "Lâm Xung Địa", "Báo Tử Đầu Lâm Xung", DhcPt(ev, 4), true); v.Adds.Add(a.Id); v.Kind[a.Id] = 14;
                    Log("Báo Tử Đầu Lâm Xung tới trợ giúp! Hộ giá ông tới khi hạ Thầy Mo.", "quest");
                }
            }
        }
        void DhcSt1(DungeonState d, double dt)
        {
            var v = d.Dhc; DhcOpen1(d);
            // Kẻ địch sự kiện gục thì cờ +1
            foreach (var id in new List<double>(v.Adds)) if (v.Kind.TryGetValue(id, out var k) && k >= 11 && k <= 13 && MobAlive(id) == null) { v.Flag++; DhcRemove(d, id); }
            DhcEventAuras(d, dt);
            if (v.BossId != 0 && MobAlive(v.BossId) == null)
            {
                // Thưởng thêm: hàng đơn vị của cờ là n, mỗi người cấp² × 30 / 2 × n
                int n = v.Flag % 10;
                if (n > 0) { double bx = C.Lvl * C.Lvl * DiaHuyenCung.EV_BONUS_K * n; GainXp(bx); Log($"Thưởng thêm sự kiện: {Js.Grp(bx)} kinh nghiệm.", "good"); }
                DhcPass(d, 1);
            }
        }
        /// <summary>Thiên Quân (1526): đồng minh tầm 15 hồi 1% sinh lực mỗi 8 khung; Vạn Mã (1527): +100 hộ giáp</summary>
        void DhcEventAuras(DungeonState d, double dt)
        {
            var v = d.Dhc; if ((v.Tick += dt) < 1) return; v.Tick = 0;
            foreach (var id in v.Adds)
            {
                if (!v.Kind.TryGetValue(id, out var k) || (k != 11 && k != 12)) continue; var src = MobAlive(id); if (src == null) continue;
                foreach (var m in Mobs)
                {
                    if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id) || Dist(m.X, m.Y, src.X, src.Y) > DiaHuyenCung.EV_R) continue;
                    if (k == 11) m.Hp = Math.Min(m.St.HpMax, m.Hp + m.St.HpMax * DiaHuyenCung.EV_HEAL);
                    else AddBuff(m, new Buff { Id = "dhc_phongngu", Name = "Vòng sáng phòng ngự", T = 1.5, Dur = 1.5, Good = true, Pdef = DiaHuyenCung.EV_ARMOR, Mdef = DiaHuyenCung.EV_ARMOR, Src = m.Id });
                }
            }
        }

        /* ---------------- Ải 2: Trung Điện ---------------- */

        void DhcSt2(DungeonState d, double dt)
        {
            var v = d.Dhc; var g = DiaHuyenCungGen.ST2_RUN_TO;
            // Giây 0, 8, …, 112: một nhân sĩ bị giam cầm chạy ra (đứng làm vật, sống 16 giây)
            if (v.Released < DiaHuyenCung.RUN_N && v.T >= v.RunAt)
            {
                v.RunAt += DiaHuyenCung.RUN_GAP; v.Released++;
                var r = DhcMob(d, "Giam Cầm Địa" + ((v.Released - 1) % 10 + 1), "Nhân sĩ võ lâm bị giam cầm", DiaHuyenCungGen.ST2_RUN_FROM, true);
                r.Path = PathFind.FindPath(Map, new Pt(r.X, r.Y), PathFind.NearestFree(Map, new Pt(g[0], g[1])) ?? new Pt(g[0], g[1]));
                v.Adds.Add(r.Id); v.Kind[r.Id] = 21; v.Life[r.Id] = DiaHuyenCung.RUN_LIFE; v.RunHp[r.Id] = DiaHuyenCungGen.MOBS["Giam Cầm Địa1"].Hp;
            }
            double step = DiaHuyenCung.RUN_SPEED * dt;
            foreach (var id in new List<double>(v.Adds))
            {
                if (!v.Kind.TryGetValue(id, out var k) || k != 21) continue; var r = MobAlive(id); if (r == null) continue;
                // Đi theo đường tới cuối điện (vật không tự đi)
                while (step > 0 && r.Path != null && r.Path.Count > 0) { var q = r.Path[0]; double dx = q.X - r.X, dy = q.Y - r.Y, l = Math.Sqrt(dx * dx + dy * dy); if (l <= step) { r.X = r.Px = q.X; r.Y = r.Py = q.Y; r.Path.RemoveAt(0); break; } r.X += dx / l * step; r.Y += dy / l * step; r.Px = r.X; r.Py = r.Y; break; }
                if (Dist(r.X, r.Y, g[0], g[1]) <= DiaHuyenCung.RUN_REACH) { v.Saved++; DhcRemove(d, id); Log($"Cứu được một nhân sĩ ({v.Saved}).", "good"); continue; }
                // Boss, quái đi lại đứng sát thì người chạy gục; Tuyền Cứ, trận đứng yên chỉ tỏa vòng sáng [Đ]
                bool hit = v.RunHp.TryGetValue(id, out var rh) && rh <= 0;
                if (!hit) foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id) && !(v.Kind.TryGetValue(m.Id, out var mk) && mk >= 20 && mk <= 23) && Dist(m.X, m.Y, r.X, r.Y) <= DiaHuyenCung.RUN_BLOCK) { hit = true; break; }
                if (hit) { v.Died++; DhcRemove(d, id); Log("Một nhân sĩ bị giết.", "bad"); }
            }
            // Hàn Băng Trận (giây 25, 85), Liệt Hỏa Trận (giây 55) ở một trong vài chỗ, sống 15 giây
            foreach (var (ats, key, pts, kind) in new[] { (DiaHuyenCung.ICE_AT, "Hàn Băng Trận Địa", DiaHuyenCungGen.ST2_ICE, 22), (DiaHuyenCung.FIRE_AT, "Liệt Hỏa Trận Địa", DiaHuyenCungGen.ST2_FIRE, 23) })
                foreach (var at in ats)
                    if (v.T - dt < at && v.T >= at)
                    {
                        int i = (int)DhcRng.Int(0, pts.Length / 2 - 1); var t = DhcMob(d, key, kind == 22 ? "Hàn Băng Trận" : "Liệt Hỏa Trận", DhcPt(pts, i));
                        v.Adds.Add(t.Id); v.Kind[t.Id] = kind; v.Life[t.Id] = DiaHuyenCung.TRAN_LIFE; Log($"{t.Name} hiện ra!", "bad");
                    }
            if ((v.Tick += dt) >= 1)
            {
                v.Tick = 0;
                foreach (var id in v.Adds)
                {
                    if (!v.Kind.TryGetValue(id, out var k)) continue; var src = MobAlive(id); if (src == null) continue;
                    if (k == 20)
                    {
                        // Tuyền Cứ: người chơi quanh nó mất 600 phòng; người chạy (NPC phe ta) mất 3.000 sinh lực mỗi giây
                        foreach (var rid in new List<double>(v.RunHp.Keys)) { var r = MobAlive(rid); if (r != null && Dist(r.X, r.Y, src.X, src.Y) <= DiaHuyenCung.TC_R) v.RunHp[rid] -= DiaHuyenCung.TC_DMG; }
                        foreach (var a in DhcTeam()) if (Dist(a.X, a.Y, src.X, src.Y) <= DiaHuyenCung.TC_R) AddBuff(a, new Buff { Id = "dhc_tuyencu", Name = "Tuyền Cư Sát Thương", T = 1.5, Dur = 1.5, Good = false, Pdef = -DiaHuyenCung.TC_DEF, Mdef = -DiaHuyenCung.TC_DEF, Color = "#c8a06a" });
                    }
                    else if (k == 22) { foreach (var a in DhcTeam()) if (Dist(a.X, a.Y, src.X, src.Y) <= DiaHuyenCung.ICE_R) AddBuff(a, new Buff { Id = "dhc_bangsuong", Name = "Băng Sương", T = 1.5, Dur = 1.5, Good = false, Slow = DiaHuyenCung.ICE_SLOW, Color = "#bfe8ff" }); }
                    else if (k == 23) { foreach (var a in DhcTeam()) if (Dist(a.X, a.Y, src.X, src.Y) <= DiaHuyenCung.FIRE_R) ApplyDamage(a, DiaHuyenCung.FIRE_DMG, false, src.Id, true); Emit(new FxEvent { Fx = "nova", X = src.X, Y = src.Y, Dir = 0, R = DiaHuyenCung.FIRE_R, Color = "#ff7a2a" }); }
                }
            }
            if (v.BossId != 0 && MobAlive(v.BossId) == null) DhcPass(d, 2);
        }
        List<Actor> DhcTeam() { var l = new List<Actor>(); if (!Dead) l.Add(Player); foreach (var a in Allies) if (a.Hp > 0) l.Add(a); return l; }

        /* ---------------- Ải 3: Hậu Điện ---------------- */

        void DhcSt3(DungeonState d, double dt)
        {
            var v = d.Dhc;
            // Con tin máu 1.000 bị chiêu vùng của Cung Chủ đánh gục, hóa Cương Thi phe địch [Đ: mỗi 3 giây hai người]
            if ((v.Tick2 += dt) >= DiaHuyenCung.HOSTAGE_GAP)
            {
                v.Tick2 = 0; int left = DiaHuyenCung.HOSTAGE_PER;
                foreach (var id in new List<double>(v.Adds))
                {
                    if (left <= 0) break; if (!v.Kind.TryGetValue(id, out var k) || k != 31) continue; var h = MobAlive(id); if (h == null) continue;
                    double[] at = { h.X, h.Y }; DhcRemove(d, id); left--;
                    var z = DhcMob(d, "Cương Thi Địa" + (1 + (int)DhcRng.Int(0, 2)), "Cương Thi", at); v.Adds.Add(z.Id); v.Kind[z.Id] = 32;
                }
                if (left < DiaHuyenCung.HOSTAGE_PER) Log("Đệ tử bị giam cầm gục ngã, hóa Cương Thi!", "bad");
            }
            DhcAllies(d, dt);
            if (v.BossId != 0 && MobAlive(v.BossId) == null) { DhcTaskAdd(0, "Địa Huyền Cung Cung Chủ Địa"); DhcPass(d, 3); }
        }
        /// <summary>Võ Lâm Tinh Anh (đứng làm vật) đánh kẻ địch gần nhất mỗi 1,5 giây với lực đánh của mẫu [Đ]</summary>
        void DhcAllies(DungeonState d, double dt)
        {
            var v = d.Dhc; if ((v.Tick += dt) < DiaHuyenCung.ALLY_GAP) return; v.Tick = 0;
            foreach (var id in v.Adds)
            {
                if (!v.Kind.TryGetValue(id, out var k) || k != 30) continue; var a = MobAlive(id); if (a == null) continue;
                Actor tg = null; double bd = DiaHuyenCung.ALLY_R;
                foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, a.X, a.Y); if (q <= bd) { bd = q; tg = m; } }
                if (tg == null) continue;
                var t = DiaHuyenCungGen.MOBS[DhcKeyOf(a) ?? "Võ Lâm Nhân Sĩ Địa1"];
                ApplyDamage(tg, DhcRng.Range(t.AtkMin, t.AtkMax), false, Player.Id, false);
            }
        }

        /* ---------------- Bản Thiên Kiêu, hậu trường ---------------- */

        void DhcStX(DungeonState d, double dt)
        {
            var v = d.Dhc;
            if ((v.Tick += dt) >= DiaHuyenCung.GOD_REVIVE) { v.Tick = 0; bool any = Dead || Allies.Exists(a => a.Hp <= 0); DhcReviveAll(any ? DiaHuyenCung.GOD_INV : 0); DhcGod(); }
            foreach (var id in new List<double>(v.Adds))
            {
                if (!v.Kind.TryGetValue(id, out var k) || (k != 40 && k != 41) || MobAlive(id) != null) continue;
                var bm = Mobs.Find(m => m.Id == id); string key = bm?.Def?.Id; double x = bm?.X ?? DiaHuyenCungGen.STX[0], y = bm?.Y ?? DiaHuyenCungGen.STX[1];
                DhcRemove(d, id); v.Kills++;
                if (k == 40) { DhcTaskAdd(0, "Địa Huyền Cung Cung Chủ Địa"); DhcKim(d, 1, x, y); DhcJingli(d, x, y); }
                DhcTaskAdd(2, bm?.Def != null ? DhcKeyOf(bm) : null);
                // Thứ tự chết: thứ 1, 3 cho Rương Đồng và 4 Rương Bạc bảng 1, 2 cùng kinh nghiệm 2,0, 2,5 triệu; thứ 5 cho 3,0 triệu
                if (v.Kills == 1 || v.Kills == 3 || v.Kills == 5)
                {
                    int tier = v.Kills == 1 ? 1 : v.Kills == 3 ? 2 : 3; DhcXp(DiaHuyenCung.XP[tier]);
                    if (tier < 3) { DhcChest(d, "tongbaoxiang", "Rương Đồng", "DHC_tong" + tier, x, y); for (int i = 0; i < DiaHuyenCung.YIN_N; i++) DhcChest(d, "yinbaoxiang", "Rương Bạc", "DHC_yin", x, y); }
                }
                if (v.Kills >= 5) { d.BossUp = false; DhcReviveAll(0); DhcStageXX(d, true); return; }
                d.BossId = MobAlive(v.BossId) != null ? v.BossId : 0;
            }
        }
        void DhcStXX(DungeonState d)
        {
            var v = d.Dhc; if (v.BossId == 0 || MobAlive(v.BossId) != null) return;
            var bm = Mobs.Find(m => m.Id == v.BossId); double x = bm?.X ?? DiaHuyenCungGen.SXX_BOSS[0], y = bm?.Y ?? DiaHuyenCungGen.SXX_BOSS[1];
            DhcTaskAdd(2, bm != null ? DhcKeyOf(bm) : null);
            v.Kills++; DhcXp(DiaHuyenCung.XP_XX[Math.Min(4, v.Kills)]);
            // Mỗi boss: Thiên Âm Mật Rương theo bậc (của người trả lệnh); boss 1-3: 4 Rương Bạc, Rương Đồng 4-6; boss 4: Kim Rương 2
            DhcChest(d, "IBbaoxiang", DiaHuyenCung.XX_CHEST[v.Tier], "DHC_mat" + v.Tier, x, y);
            if (v.Kills < DiaHuyenCung.XX_MAX) { DhcChest(d, "tongbaoxiang", "Rương Đồng", "DHC_tong" + (3 + v.Kills), x, y); for (int i = 0; i < DiaHuyenCung.YIN_N; i++) DhcChest(d, "yinbaoxiang", "Rương Bạc", "DHC_yin", x, y); }
            else { DhcKim(d, 2, x, y); DhcTaskAdd(1, null); }
            DhcJingli(d, x, y); DhcRemove(d, v.BossId); v.BossId = 0; DhcReviveAll(0);
            if (v.Kills >= DiaHuyenCung.XX_MAX) { v.Phase = "end"; v.PhaseLeft = DiaHuyenCung.XX_END; v.T = 0; d.BossUp = false; Log("Đã truy đủ bốn kẻ chủ mưu! Mở rương rồi rời Địa Huyền Cung.", "quest"); Emit(new QuestEvent()); Rev++; }
            else DhcStageXX(d, false);
        }
        /// <summary>Khóa mẫu (tên mẫu npcs.txt) của quái phó bản từ MobDef.Id "dhc_&lt;dòng&gt;"</summary>
        static string DhcKeyOf(Actor m)
        {
            var id = m.Def?.Id; if (id == null || !id.StartsWith("dhc_", StringComparison.Ordinal)) return null;
            var s = id.Substring(4); int k = s.IndexOf('_'); if (!int.TryParse(k >= 0 ? s.Substring(0, k) : s, out var row)) return null;
            foreach (var kv in DiaHuyenCungGen.MOBS) if (kv.Value.Row == row) return kv.Key;
            return null;
        }

        /* ---------------- Qua ải, thưởng ---------------- */

        void DhcXp(double jx2)
        {
            double xp = WorldBoss.Xp(jx2 * (1 + VanKiemTrungCards.ROUTE_XP_ADD[Math.Max(0, Math.Min(7, Dungeon.Dhc.Routes - 1))]), C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Nhận {Js.Grp(xp)} kinh nghiệm ({Dungeon.Dhc.Routes} lưu phái).", "good");
        }
        /// <summary>Qua ải st (1, 2, 3): hồi sinh cả đội, kinh nghiệm; ải 1, 2: Rương Đồng và 4 Rương Bạc, sang pha sau ải với Liễu Hiên; ải 3: Kim Rương 1 rồi hậu trường</summary>
        void DhcPass(DungeonState d, int st)
        {
            var v = d.Dhc; var bm = Mobs.Find(m => m.Id == v.BossId); double x = bm?.X ?? DhcReset(st)[0], y = bm?.Y ?? DhcReset(st)[1];
            DhcTaskAdd(2, bm != null ? DhcKeyOf(bm) : null);
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua)
            SktGive(SuKienThang.SRC_DUN, "Qua ải Địa Huyền Cung");
            // Dọn quái (ClearMapNpc), giữ Võ Lâm Tinh Anh đã cứu
            foreach (var id in new List<double>(v.Adds)) if (!v.Kind.TryGetValue(id, out var k) || k != 30) DhcRemove(d, id);
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; }
            d.BossUp = false; d.BossId = 0; v.BossId = 0;
            DhcReviveAll(0);
            Log($"Vượt ải {DiaHuyenCung.STAGE_NAME[st]}!", "good"); DhcXp(DiaHuyenCung.XP[st]);
            DhcJingli(d, x, y);
            if (st == 3) { DhcKim(d, 1, x, y); DhcStageXX(d, true); return; }
            DhcChest(d, "tongbaoxiang", "Rương Đồng", "DHC_tong" + st, x, y); for (int i = 0; i < DiaHuyenCung.YIN_N; i++) DhcChest(d, "yinbaoxiang", "Rương Bạc", "DHC_yin", x, y);
            v.Phase = "after"; v.PhaseLeft = st == 1 ? DiaHuyenCung.S1_AFTER : DiaHuyenCung.S2_AFTER; v.T = 0;
            v.LhId = DhcMob(d, "Liễu Hiên Địa", "Nga My Liễu Hiên", st == 1 ? DiaHuyenCungGen.ST1_LH : DiaHuyenCungGen.ST2_LH, true).Id;
            if (st == 2) for (int i = 0; i < v.Saved; i++) { var a = DhcMob(d, "Võ Lâm Nhân Sĩ Địa" + (i % 10 + 1), "Võ Lâm Tinh Anh", new[] { DiaHuyenCungGen.ST2_ALLY[0] + DhcRng.Range(-1.5, 1.5), DiaHuyenCungGen.ST2_ALLY[1] + DhcRng.Range(-1.5, 1.5) }, true); v.Adds.Add(a.Id); v.Kind[a.Id] = 30; }
            Log(st == 1 ? $"Nga My Liễu Hiên: Đội trưởng nói với ta \"{DiaHuyenCung.SAY_S1}\" để vào Trung Điện. Mở rương trước khi đi." : $"Đã cứu {v.Saved} nhân sĩ, họ theo đội vào Hậu Điện. Nói với Liễu Hiên hay đi qua lối bẫy để vào Hậu Điện.", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        void DhcChest(DungeonState d, string key, string name, string table, double x, double y)
        {
            if (!DiaHuyenCungCardsGen.TABLES.ContainsKey(table)) return;
            double r = 5.0 / 3; var m = DhcMob(d, key, name, new[] { x + DhcRng.Range(-r, r), y + DhcRng.Range(-r, r) }, true);
            d.Dhc.Chests.Add(m.Id); d.Dhc.ChestTable[m.Id] = table;
        }
        void DhcKim(DungeonState d, int n, double x, double y)
        {
            var m = DhcMob(d, "jinbaoxiang", "Kim Rương", new[] { x, y }, true); d.Dhc.KimId = m.Id; d.Dhc.KimN = n; d.Dhc.KimOpened = false;
            Log($"Xuất hiện Kim Rương: một lá miễn phí, tối đa 8 lá trả phí ({Js.Grp(DiaHuyenCung.PAID_TKL)} Thiên Kiêu Lệnh mỗi lá).", "quest");
        }
        /// <summary>Bảo Rương Thiên Âm Tinh Lực (stage giveAward, npcMod "天阴精力箱"): một rương cạnh xác boss, sống DiaHuyenCung.JINGLI_LIFE giây</summary>
        void DhcJingli(DungeonState d, double x, double y)
        {
            double r = 5.0 / 3; var m = DhcMob(d, DiaHuyenCung.JINGLI_KEY, DiaHuyenCung.JINGLI_NAME, new[] { x + DhcRng.Range(-r, r), y + DhcRng.Range(-r, r) }, true);
            d.Dhc.Chests.Add(m.Id); d.Dhc.ChestTable[m.Id] = DiaHuyenCung.JINGLI_TABLE; d.Dhc.Life[m.Id] = DiaHuyenCung.JINGLI_LIFE;
            Log($"Xuất hiện {DiaHuyenCung.JINGLI_NAME}: mỗi người mở một lần, tốn {Js.Grp(DiaHuyenCung.JINGLI_ENERGY)} điểm Tinh Lực.", "quest");
        }
        public Actor DhcNearChest()
        {
            if (!InDhc) return null; var v = Dungeon.Dhc; Actor best = null; double bd = 2.5;
            var ids = new List<double>(v.Chests); if (v.KimId != 0 && !v.KimOpened) ids.Add(v.KimId);
            foreach (var id in ids) { var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        public string DhcChestWhy(double id)
        {
            if (!InDhc) return "Đang không ở trong Địa Huyền Cung.";
            var m = MobAlive(id); if (m == null) return "Rương đã bị mở.";
            if (Dist(m.X, m.Y, Player.X, Player.Y) > 2.5) return "Đứng gần rương hơn mới mở được.";
            if (Dead) return "Đang trọng thương.";
            if (m.Name == "Rương Bạc" && TklHave() < DiaHuyenCung.YIN_TKL) return $"Mở Rương Bạc cần {Js.Grp(DiaHuyenCung.YIN_TKL)} Thiên Kiêu Lệnh!";
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            // box1.lua (ensure_openBox): cần một ô trống rồi mới trừ 20 tinh lực; thiếu thì "Tinh Lực không đủ, không thể mở Rương Thiên Âm Tinh Lực."
            if (Dungeon.Dhc.ChestTable.TryGetValue(id, out var tb) && tb == DiaHuyenCung.JINGLI_TABLE && TinhLucWhy(DiaHuyenCung.JINGLI_ENERGY) is string tw)
                return "Tinh Lực không đủ, không thể mở Rương Thiên Âm Tinh Lực. " + tw;
            return null;
        }
        public bool DhcChestOpen(double id)
        {
            var why = DhcChestWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Dhc; var m = MobAlive(id);
            if (id == v.KimId) { v.KimOpened = true; v.FreeLeft = 1; v.PaidUsed = 0; DhcRemove(d, id); v.KimId = id; Log("Đã mở Kim Rương.", "quest"); Rev++; return true; }
            if (m.Name == "Rương Bạc") { TklPay(DiaHuyenCung.YIN_TKL); DhcScore(DiaHuyenCung.YIN_TKL); }
            if (v.ChestTable[id] == DiaHuyenCung.JINGLI_TABLE) TinhLucUse(DiaHuyenCung.JINGLI_ENERGY);
            var t = v.ChestTable[id]; string nm = m.Name; DhcRemove(d, id); DhcGive(t, nm); Rev++; return true;
        }
        void DhcGive(string table, string from) => DunGive(DunRoll(DiaHuyenCungCardsGen.TABLES[table], DhcRng), from, DiaHuyenCung.NAME, DiaHuyenCungCardsGen.TABLES, DhcRng);
        public string DhcFlipWhy(bool paid)
        {
            if (!InDhc || !Dungeon.Dhc.KimOpened) return "Chưa mở Kim Rương.";
            var v = Dungeon.Dhc; if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            if (!paid) return v.FreeLeft > 0 ? null : "Đã lật lá miễn phí.";
            if (v.PaidUsed >= DiaHuyenCung.CARDS) return "Đã lật hết 8 lá trả phí.";
            return TklHave() < DiaHuyenCung.PAID_TKL ? $"Mỗi lá trả phí cần {Js.Grp(DiaHuyenCung.PAID_TKL)} Thiên Kiêu Lệnh!" : null;
        }
        public bool DhcFlip(bool paid)
        {
            var why = DhcFlipWhy(paid); if (why != null) { Log(why, "bad"); return false; }
            var v = Dungeon.Dhc; if (paid) { TklPay(DiaHuyenCung.PAID_TKL); DhcScore(DiaHuyenCung.PAID_TKL); v.PaidUsed++; } else v.FreeLeft--;
            DhcGive((paid ? "DHC_jin_IB" : "DHC_jin_free") + v.KimN, paid ? "Lá trả phí" : "Lá miễn phí"); Rev++; return true;
        }
        /// <summary>"Hôm nay đến đây": rời phó bản ở hậu trường (đứng gần Thám Tử, không đang đánh)</summary>
        public string DhcLeaveWhy()
        {
            if (!InDhc) return "Đang không ở trong Địa Huyền Cung.";
            var d = Dungeon; var v = d.Dhc; if (d.Stage != DiaHuyenCung.ST_XX || v.Phase == "fight") return "Chỉ về được ở hậu trường khi không đang đánh.";
            var t = MobAlive(v.TtId); if (t == null || Dist(Player.X, Player.Y, t.X, t.Y) > 3) return "Đứng gần Thám Tử Tuần Tra mới nói chuyện được.";
            return null;
        }
        public bool DhcLeave() { var why = DhcLeaveWhy(); if (why != null) { Log(why, "bad"); return false; } LeaveDungeon($"Rời {DiaHuyenCung.NAME}."); return true; }

        /* ---------------- Nhiệm vụ ngày (daily_task.lua) ---------------- */

        static string DhcTk(int i, string f) => DiaHuyenCung.K_TASK + i + "_" + f;
        bool DhcTaskToday(int i) => C.Mats[DhcTk(i, "ngay")] == Economy.DayOf(C.Epoch);
        public bool DhcTaskHeld(int i) => DhcTaskToday(i) && C.Mats[DhcTk(i, "giu")] == 1;
        public bool DhcTaskMet(int i) => DhcTaskHeld(i) && C.Mats[DhcTk(i, "xong")] == 1;
        public bool DhcTaskDone(int i) => DhcTaskToday(i) && C.Mats[DhcTk(i, "giu")] == 2;
        /// <summary>Kẻ địch chỉ định của việc 3 (chỉ số trong DiaHuyenCung.TASK_BOSS)</summary>
        public int DhcTaskBoss => (int)Math.Max(0, C.Mats[DhcTk(2, "boss")]);
        public string DhcTaskWhy(int i)
        {
            if (!NearNpc(DiaHuyenCung.NPC_ID)) return "Phải đứng gần Côn Lôn Phái Vân Hi Hòa.";
            if (DhcTaskHeld(i)) return "Đang làm việc này.";
            if (DhcTaskDone(i)) return "Hôm nay đã trả việc này.";
            return null;
        }
        public bool DhcTaskTake(int i)
        {
            var why = DhcTaskWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[DhcTk(i, "ngay")] = Economy.DayOf(C.Epoch); C.Mats[DhcTk(i, "giu")] = 1; C.Mats[DhcTk(i, "xong")] = 0;
            if (i == 2)
            {
                var w = DiaHuyenCung.TASK_BOSS_W; double sum = 0; foreach (var x in w) sum += x; double r = DhcRng.Next() * sum; int k = 0;
                for (; k < w.Length - 1; k++) { if (r < w[k]) break; r -= w[k]; }
                C.Mats[DhcTk(2, "boss")] = k;
            }
            Log($"Nhận việc {DiaHuyenCung.TASK_NAME[i]}: {(i == 2 ? $"hạ {DiaHuyenCung.Shown(DiaHuyenCung.TASK_BOSS[DhcTaskBoss])}." : DiaHuyenCung.TASK_SAY[i])}", "quest"); Rev++; return true;
        }
        void DhcTaskAdd(int i, string key)
        {
            if (!DhcTaskHeld(i) || DhcTaskMet(i)) return;
            if (i == 2 && key != DiaHuyenCung.TASK_BOSS[DhcTaskBoss]) return;
            C.Mats[DhcTk(i, "xong")] = 1; Log($"Việc {DiaHuyenCung.TASK_NAME[i]} đã xong, về Vân Hi Hòa trả việc.", "quest");
        }
        public string DhcTaskClaimWhy(int i)
        {
            if (!NearNpc(DiaHuyenCung.NPC_ID)) return "Phải đứng gần Côn Lôn Phái Vân Hi Hòa.";
            if (!DhcTaskHeld(i)) return "Chưa nhận việc này.";
            return DhcTaskMet(i) ? null : "Chưa xong việc.";
        }
        /// <summary>Trả việc i: 1 Huân chương anh hùng, 3, 4, 6 triệu kinh nghiệm JX2, chân khí 100, 200, 300 (Data/KinhMach.cs), một món rút ở bảng tự do</summary>
        public bool DhcTaskClaim(int i)
        {
            var why = DhcTaskClaimWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[DhcTk(i, "giu")] = 2;
            double xp = WorldBoss.Xp(DiaHuyenCung.TASK_XP[i], C.Lvl, C.Rebirth); GainXp(xp);
            string hc = VanSuc.HUAN_CHUONG; C.Mats[hc] = Math.Max(0, C.Mats[hc]) + 1;
            Log($"Trả việc {DiaHuyenCung.TASK_NAME[i]}: {Js.Grp(xp)} kinh nghiệm, 1 Huân chương anh hùng.", "good");
            KmGainQi(KinhMach.QI_DAILY[i + 1], "Việc " + DiaHuyenCung.TASK_NAME[i]);
            // Dung Luyện, nguồn tạm (dung-luyen.md mục 3.5): một lần rút thưởng miễn phí Ly Đảo
            DlDungeonDraw("Việc " + DiaHuyenCung.TASK_NAME[i]);
            DhcGive("DHC_daily" + (i + 1), "Thưởng việc " + DiaHuyenCung.TASK_NAME[i]);
            // Tụ Bảo Trai: đại phá được 1 Huyền Thạch khóa (tubaotrai_main.lua dixuangong 2dapo)
            if (TuBaoTrai.DhcStone(i)) TbtStone("Việc " + DiaHuyenCung.TASK_NAME[i]);
            Rev++; return true;
        }

        Pt DhcGoal(DungeonState d)
        {
            var v = d.Dhc;
            if (v.Phase != "fight" && v.Phase != "open")
            {
                double id = v.Phase == "prep" ? v.ScoutId : v.Phase == "after" ? v.LhId : v.Phase == "talk" ? v.BossId : v.Phase == "wait" ? v.TtId : 0;
                var n = MobAlive(id); return n == null ? null : new Pt(n.X, n.Y);
            }
            var b = MobAlive(d.BossId); if (b != null) return new Pt(b.X, b.Y);
            Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q < bd) { bd = q; best = m; } }
            return best == null ? null : new Pt(best.X, best.Y);
        }
    }
}
