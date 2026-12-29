// Mật thất sư môn (Data/MatThat.cs, MatThatGen.cs; docs/thiet-ke/mat-that-sat-thu.md): vào ở Tiếp dẫn sư môn của phái mình bằng một lệnh bài
// sư môn, một mình; chuẩn bị 5 phút (bấm bắt đầu cho nhanh), mỗi ải hạ đủ số thủ vệ trong giờ của ải (thủ vệ gục thì dựng lại), ải 9 hạ cao thủ;
// qua ải 4, 8, 9 nhận bảo rương và lưu tiến độ; gục thì tiếp ải bằng 2 Sư môn mật thất lệnh hoặc thua; hết giờ là thua. Tuần mới xóa tiến độ và
// số lần. Đổi tín vật lấy thuốc tiềm năng, trang bị sư môn bộ 4, 5 (cửa hàng "mt:"), tàn quyển trấn phái ở Tiếp dẫn sư môn.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Phần riêng của Mật thất sư môn trong DungeonState</summary>
    public sealed class MtState
    {
        /// <summary>Chỉ số phái (MatThat.FACTIONS), chỉ số bảng ải (MatThatGen.ROUTES), hệ phái JX2</summary>
        public int Fi, Ri, Route;
        /// <summary>Độ khó, ải sắp đánh hay đang đánh</summary>
        public int Diff, Stage;
        /// <summary>"prep" chuẩn bị (5 phút), "fight" đánh, "short" nghỉ 10 giây, "dead" gục chờ tiếp ải (30 giây), "end" chờ rời</summary>
        public string Phase = "prep";
        public double Left;
        /// <summary>Thủ vệ đã hạ, số phải hạ của ải</summary>
        public int Kills, Need;
        /// <summary>Vào bằng tiến độ lưu thì không ghi thời gian độ khó đó (TSK_ENTER_TYPE)</summary>
        public bool Loaded;
        /// <summary>Giây đã đánh của độ khó hiện tại (chỉ tính khi vào từ ải 1)</summary>
        public double CycleT;
        /// <summary>Lý do kết thúc (thua, qua hết), hiện ở hộp phó bản</summary>
        public string Note;
        /// <summary>Chỗ của từng thủ vệ: id quái đang đứng (0 là đã gục) và giây chờ dựng lại</summary>
        public double[] Slot; public double[] Wait;
        public double BossId;
    }

    public partial class Game
    {
        public bool InMatThat => Dungeon != null && Dungeon.Id == MatThat.ID;
        Rng mthRng;
        /// <summary>RNG riêng của mật thất (số tín vật ±1), không làm lệch chuỗi chiến đấu</summary>
        Rng MtRngX => mthRng ?? (mthRng = new Rng(0x3a71 + nid));

        /* ---------------- Tuần, tiến độ ---------------- */

        /// <summary>Qua tuần mới (NangDong.WeekOf theo ngày GMT+7) thì xóa số lần vào, số lần xóa tiến độ và tiến độ lưu (BR_WeeklyClear)</summary>
        void MtWeek()
        {
            var m = C.Mats; double w = NangDong.WeekOf(Economy.DayOf(C.Epoch));
            if (m[MatThat.K_WEEK] == w) return;
            m[MatThat.K_WEEK] = w; m[MatThat.K_ATTEND] = 0; m[MatThat.K_FAIL] = 0; m[MatThat.K_SAVE] = 0;
        }
        /// <summary>Số lần vào, số lần xóa tiến độ tuần này</summary>
        public double MtAttend { get { MtWeek(); return Math.Max(0, C.Mats[MatThat.K_ATTEND]); } }
        public double MtFails { get { MtWeek(); return Math.Max(0, C.Mats[MatThat.K_FAIL]); } }
        /// <summary>Tuần này còn nhận được bảo rương (số lần xóa tiến độ dưới MatThat.FAIL_MAX)</summary>
        public bool MtBoxOk => MtFails < MatThat.FAIL_MAX;
        /// <summary>Tiến độ lưu (độ khó, ải); (0, 0) khi không có</summary>
        public (int Diff, int Stage) MtSaved { get { MtWeek(); double r = C.Mats[MatThat.K_SAVE]; return r <= 0 ? (0, 0) : ((int)(r / 100), (int)(r % 100)); } }
        /// <summary>Thời gian tốt nhất (giây) qua độ khó diff, 0 là chưa có</summary>
        public double MtBest(int diff) => Math.Max(0, C.Mats[MatThat.K_BEST + diff]);
        public double MtLenhHave() => GoodsAll(MatThat.LENH);
        public double MtCardHave() { var k = HanhCuoc.CARD.TryGetValue(C.Sect ?? "", out var v) ? v.Key : null; return k == null ? 0 : GoodsAll(k); }

        /* ---------------- Điều kiện ---------------- */

        /// <summary>Phái người chơi có mật thất, đã chọn nhánh có bảng ải; trả lý do khi không</summary>
        string MtSectWhy()
        {
            var c = C;
            if (string.IsNullOrEmpty(c.Sect) || c.Sect == "tanthu") return "Hãy tìm một sư phụ học vài chiêu rồi hãy vào mật thất tu luyện.";
            if (MatThat.FactionIdx(c.Sect) < 0) return "Phái của ngươi không có sư môn mật thất.";
            if (MatThat.RouteIdx(c.Branch) < 0) return "Chọn nhánh võ công rồi hãy vào mật thất tu luyện.";
            return null;
        }
        /// <summary>
        /// Vào được ải của độ khó diff không (BR_EnterNextStageCheck, xét ở ải 1, 5, 9): đủ cấp của độ khó; độ khó 6, 7 cần mặc từ hai món sư
        /// môn bộ 3 hay bộ 4 hoặc ba món bộ 5 trở lên; độ khó 8, 9 cần mặc đủ sáu món sư môn bộ 4. Danh hiệu tướng quân, thành chủ, bộ Viêm Đế,
        /// Hoàng Đế, Thiên Địa Huyền Hoàng và tổng tiềm năng cộng thêm của hệ phái game chưa có nên chưa xét [Đ]. Null là vào được
        /// </summary>
        public string MtStageWhy(int diff)
        {
            var c = C; double need = MatThat.LvlNeed(diff);
            if (c.Lvl < need) return $"Độ khó {MatThat.DIFF_NAME[diff]} cần cấp {Js.Grp(need)} trở lên.";
            if (diff == 6 || diff == 7)
            {
                if (MtSetWorn(3) < 2 && MtSetWorn(4) < 2 && MtSetWorn(5) < 3) return $"Độ khó {MatThat.DIFF_NAME[diff]} cần mặc từ 2 món sư môn bộ 3 hay bộ 4, hoặc 3 món bộ 5 trở lên.";
            }
            else if (diff >= 8 && MtSetWorn(4) < 6) return $"Độ khó {MatThat.DIFF_NAME[diff]} cần mặc đủ 6 món trang bị sư môn bộ 4 của hệ phái.";
            return null;
        }
        /// <summary>Số món trang bị sư môn bộ gen của nhánh người chơi đang mặc</summary>
        int MtSetWorn(double gen)
        {
            int n = 0; var c = C; if (c.Equip == null) return 0;
            foreach (var kv in c.Equip) { var t = kv.Value == null ? null : Jx2Items.Get(kv.Value.T); if (t != null && t.Line == "sm" && t.LTier == gen && t.Branch == c.Branch) n++; }
            return n;
        }

        /// <summary>
        /// Lý do chưa vào được mật thất ở độ khó diff (load: đọc tiến độ lưu); null là vào được. Đứng gần Tiếp dẫn sư môn của phái mình, một
        /// mình, cấp 50, trị PK dưới 4; vào mới cần một lệnh bài sư môn và chọn độ khó tới mức cho phép theo cấp, đang có tiến độ lưu thì chỉ đọc
        /// tiến độ hoặc xóa
        /// </summary>
        public string MtWhy(int diff, bool load = false)
        {
            var c = C; MtWeek();
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            var sw = MtSectWhy(); if (sw != null) return sw;
            var f = MatThat.Faction(c.Sect);
            if (!NearNpc(f.Npc)) return "Phải đứng gần " + f.NpcName + " ở đất môn phái.";
            if ((c.Pk?.Pts ?? 0) >= MatThat.PK_MAX) return "Trị PK từ 4 trở lên, không thể vào mật thất.";
            if (c.Lvl < MatThat.ENTER_LVL) return "Đẳng cấp của ngươi quá thấp, không thể vào mật thất.";
            if (Allies.Count > 0) return "Mật thất chỉ cho một người vào tu luyện, hãy rời đội trước.";
            var sv = MtSaved;
            if (load)
            {
                if (sv.Diff <= 0) return "Lần trước ngươi không lưu tiến độ.";
                diff = sv.Diff;
            }
            else
            {
                if (sv.Diff > 0) return $"Đang lưu tiến độ ở {MatThat.DIFF_NAME[sv.Diff]} ải {sv.Stage}: đọc tiến độ để vào, hoặc xóa tiến độ rồi chọn lại độ khó.";
                if (diff < 1 || diff > MatThat.StartMax(c.Lvl)) return $"Cấp {Js.Grp(c.Lvl)} chỉ được bắt đầu từ độ khó 1 tới {Js.Grp(MatThat.StartMax(c.Lvl))}.";
                if (MtCardHave() < 1) return "Ngươi cần phải có lệnh bài sư môn mới có thể vào mật thất.";
            }
            return null;
        }

        /* ---------------- Vào, rời ---------------- */

        /// <summary>Vào mật thất ở độ khó diff (ải 1, tốn một lệnh bài sư môn)</summary>
        public bool EnterMatThat(int diff) => MtEnter(diff, false);
        /// <summary>Vào mật thất ở tiến độ lưu (không tốn lệnh bài, không ghi thời gian độ khó đó)</summary>
        public bool MtLoad() => MtEnter(0, true);

        bool MtEnter(int diff, bool load)
        {
            var why = MtWhy(diff, load); if (why != null) { Log(why, "bad"); return false; }
            var c = C; int fi = MatThat.FactionIdx(c.Sect), ri = MatThat.RouteIdx(c.Branch); int stage = 1;
            if (load) { var sv = MtSaved; diff = sv.Diff; stage = Math.Max(1, sv.Stage); }
            else { var k = HanhCuoc.CARD[c.Sect].Key; TakeGoods(k, 1); Log("Đã nộp một " + HanhCuoc.CARD[c.Sect].Name + ".", "info"); }
            c.Mats[MatThat.K_ATTEND] = MtAttend + 1;
            var d = new DungeonState { Id = MatThat.ID, Stage = stage, Back = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y) };
            d.Mt = new MtState { Fi = fi, Ri = ri, Route = MatThatGen.ROUTES[ri], Diff = diff, Stage = stage, Loaded = load, Phase = "prep", Left = MatThat.PREP };
            Stop(); Channel = null;
            Dungeon = null; Enter(MatThatGen.ROOM[fi], new Pt(MatThatGen.ENTRY[fi][0], MatThatGen.ENTRY[fi][1])); Dungeon = d;
            Log($"Vào {MatThat.FACTIONS[fi].Room} ({MatThat.NAME}): {MatThat.DIFF_NAME[diff]} ải {stage}. Chuẩn bị {Js.Grp(MatThat.PREP / 60)} phút, bấm bắt đầu vượt ải cho nhanh.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Rời mật thất (Tiếp dẫn đệ tử: "Ta muốn rời khỏi mật thất"): đang đánh thì tính như thua, không mất gì thêm</summary>
        public void MtLeave() { if (InMatThat) LeaveDungeon("Rời " + MatThat.FACTIONS[Dungeon.Mt.Fi].Room + "."); }

        /// <summary>Xóa tiến độ lưu (backroom_clear_record_confirm): tính một lần xóa trong tuần, từ lần thứ nhất rương không mở được nữa</summary>
        public bool MtClear()
        {
            MtWeek(); if (MtSaved.Diff <= 0 || Dungeon != null) return false;
            var m = C.Mats; m[MatThat.K_SAVE] = 0; m[MatThat.K_FAIL] = MtFails + 1;
            Log($"Đã xóa tiến độ, tuần này đã xóa {Js.Grp(MtFails)} lần. Có thể chọn lại độ khó để vượt ải.", "info"); Rev++; return true;
        }
        /// <summary>Lý do chưa tăng được số lần nhận thưởng; null là được (đã xóa tiến độ tuần này, có 50 Sư môn mật thất lệnh, đứng gần Tiếp dẫn)</summary>
        public string MtResetWhy()
        {
            MtWeek(); var f = MatThat.Faction(C.Sect);
            if (f == null || !NearNpc(f.Npc)) return "Phải đứng gần Tiếp dẫn sư môn của phái mình.";
            if (MtFails < MatThat.FAIL_MAX) return $"Xóa tiến độ trong tuần từ {Js.Grp(MatThat.FAIL_MAX)} lần trở lên mới cần dùng.";
            if (MtLenhHave() < MatThat.RESET_LENH) return $"Cần {Js.Grp(MatThat.RESET_LENH)} Sư môn mật thất lệnh.";
            return null;
        }
        /// <summary>Tăng một lần nhận bảo rương trong tuần (backroom_reset_award_num_confirm): trừ 50 lệnh, xóa số lần xóa và tiến độ lưu</summary>
        public bool MtReset()
        {
            if (MtResetWhy() != null) return false;
            TakeGoods(MatThat.LENH, MatThat.RESET_LENH); var m = C.Mats; m[MatThat.K_FAIL] = 0; m[MatThat.K_SAVE] = 0;
            Log("Đã tăng số lần nhận phần thưởng, tuần này có thể vào mật thất nhận bảo rương thêm một lần nữa.", "good"); Rev++; return true;
        }

        /* ---------------- Trong mật thất ---------------- */

        /// <summary>Lý do chưa bắt đầu ải được (Tiếp dẫn đệ tử "Bắt đầu vượt ải"); null là được: đang chuẩn bị hay nghỉ, đủ điều kiện độ khó</summary>
        public string MtStartWhy()
        {
            if (!InMatThat) return "Đang không ở trong mật thất.";
            var t = Dungeon.Mt; if (t.Phase != "prep" && t.Phase != "short") return "Ải đang diễn ra.";
            if (Dead) return "Đang trọng thương.";
            return MatThat.CheckAt(t.Stage) ? MtStageWhy(t.Diff) : null;
        }
        /// <summary>Bắt đầu ải sắp tới ngay (không chờ hết giờ chuẩn bị)</summary>
        public bool MtStart()
        {
            if (MtStartWhy() != null) return false;
            MtBegin(Dungeon); return true;
        }

        /// <summary>Lý do chưa tiếp ải được sau khi gục; null là được: đang chờ tiếp ải, có 2 Sư môn mật thất lệnh</summary>
        public string MtContinueWhy()
        {
            if (!InMatThat || Dungeon.Mt.Phase != "dead") return "Không có ải nào để tiếp.";
            if (MtLenhHave() < MatThat.REVIVE_LENH) return $"Cần có {Js.Grp(MatThat.REVIVE_LENH)} Sư môn mật thất lệnh mới có thể tiếp tục.";
            return null;
        }
        /// <summary>Tiếp ải (death_player.lua OnWant): đứng dậy đủ máu, trừ 2 lệnh; ải 1, 5, 9 thì chuẩn bị 5 phút, ải khác nghỉ 10 giây rồi đánh lại ải đó</summary>
        public bool MtContinue()
        {
            if (MtContinueWhy() != null) return false;
            var d = Dungeon; var t = d.Mt; TakeGoods(MatThat.LENH, MatThat.REVIVE_LENH);
            MtRestore(true);
            t.Phase = MatThat.CheckAt(t.Stage) ? "prep" : "short"; t.Left = t.Phase == "prep" ? MatThat.PREP : MatThat.SHORT;
            Log("Tiếp tục thành công!", "good"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Bỏ cuộc khi đang chờ tiếp ải: vượt ải thất bại</summary>
        public void MtGiveUp() { if (InMatThat && Dungeon.Mt.Phase == "dead") MtFail(Dungeon, "Bạn bị đánh ngã, vượt ải thất bại."); }

        /// <summary>Gục trong mật thất (Revive gọi): đang chờ tiếp ải thì tính như bỏ cuộc; đứng dậy đủ máu ở điểm vào</summary>
        void MtRevive()
        {
            var d = Dungeon; var t = d.Mt;
            if (t.Phase == "dead") MtFail(d, "Bạn bị đánh ngã, vượt ải thất bại.");
            MtRestore(true);
            var p = PathFind.NearestFree(Map, new Pt(MatThatGen.ENTRY[t.Fi][0], MatThatGen.ENTRY[t.Fi][1])); if (p != null) { Player.X = Player.Px = p.X; Player.Y = Player.Py = p.Y; Player.Path = new List<Pt>(); }
            Rev++;
        }

        /// <summary>Hồi đầy máu, nội lực, bỏ hồi chiêu (BR_RestorePlayer); revive là đứng dậy nếu đang gục</summary>
        void MtRestore(bool revive)
        {
            var p = Player;
            if (revive && (p.Hp <= 0 || p.State == "dead")) { p.State = "idle"; p.StateT = 0; }
            p.Hp = p.St.HpMax; p.Mp = p.St.MpMax; Cds = new JsMap<double>(); HpCd = 0; MpCd = 0; ClearPotCds(); Order = null; Queued = null;
        }

        /// <summary>Dọn quái của ải đang đứng</summary>
        void MtClearMobs(DungeonState d)
        {
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id)); d.Mine.Clear(); d.Counted.Clear(); d.Props.Clear();
            var t = d.Mt; t.BossId = 0; if (t.Slot != null) { Array.Clear(t.Slot, 0, t.Slot.Length); Array.Clear(t.Wait, 0, t.Wait.Length); }
        }

        /// <summary>Bắt đầu ải t.Stage (BR_NextStage, BR_InitStage): xét điều kiện ở ải 1, 5, 9; hồi đầy; dựng thủ vệ hay cao thủ; đặt giờ của ải</summary>
        void MtBegin(DungeonState d)
        {
            var t = d.Mt;
            if (MatThat.CheckAt(t.Stage)) { var w = MtStageWhy(t.Diff); if (w != null) { MtFail(d, "Hiện không đủ điều kiện để vào ải: " + w); return; } }
            MtClearMobs(d); MtRestore(false);
            if (t.Stage == 1) t.CycleT = 0;
            t.Kills = 0; t.Need = MatThat.StageNeed(t.Ri, t.Diff, t.Stage); t.Left = MatThat.StageTime(t.Ri, t.Diff, t.Stage); t.Phase = "fight"; t.Note = null;
            d.Stage = t.Stage;
            if (t.Stage >= MatThat.STAGES)
            {
                var b = MatThatGen.BOSS[t.Fi];
                var m = StSpawn(d, MatThat.BossKey(t.Route, t.Diff), b[0], b[1], MatThatGen.BOSS_NAME[t.Ri]); t.BossId = m.Id;
                t.Slot = new double[0]; t.Wait = new double[0];
            }
            else
            {
                int n = MatThat.StageCount(t.Ri, t.Diff, t.Stage); t.Slot = new double[n]; t.Wait = new double[n];
                for (int i = 0; i < n; i++) t.Slot[i] = MtGuard(d, i).Id;
            }
            Log($"{MatThat.DIFF_NAME[t.Diff]} ải {t.Stage} bắt đầu. Thời hạn {Js.Grp(t.Left / 60)} phút, số thủ vệ cần đánh bại để qua: {Js.Grp(t.Need)}.", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        Actor MtGuard(DungeonState d, int i)
        {
            var t = d.Mt; var g = MatThatGen.GUARD[t.Fi]; int k = i % (g.Length / 2);
            return StSpawn(d, MatThat.GuardKey(t.Route, t.Diff), g[k * 2], g[k * 2 + 1], MatThatGen.GUARD_NAME[t.Ri]);
        }

        /// <summary>Thua ải (hết giờ, gục không tiếp, không đủ điều kiện): dọn quái, chờ rời 2 phút</summary>
        void MtFail(DungeonState d, string why)
        {
            var t = d.Mt; MtClearMobs(d); t.Phase = "end"; t.Left = MatThat.END; t.Note = why;
            Log(why, "bad"); Emit(new QuestEvent()); Rev++;
        }

        /// <summary>
        /// Qua ải (BR_EndStage): cộng giờ của độ khó; ải 9 thì ghi thời gian tốt nhất (khi không vào bằng tiến độ) và sang độ khó kế; ải 4, 8, 9
        /// thì mở bảo rương (tuần này còn được mở) và lưu tiến độ ở ải kế; qua hết độ khó 9 thì xóa tiến độ, tính một lần xóa
        /// </summary>
        void MtStageClear(DungeonState d)
        {
            var t = d.Mt; var c = C; double used = MatThat.StageTime(t.Ri, t.Diff, t.Stage) - t.Left; t.CycleT += used;
            MtClearMobs(d);
            Log($"Bạn đã vượt qua {MatThat.DIFF_NAME[t.Diff]} ải {t.Stage}, thời gian {Js.Grp(Math.Round(used))} giây.", "good");
            int nd = t.Diff, ns = t.Stage + 1;
            if (t.Stage >= MatThat.STAGES)
            {
                nd = t.Diff + 1; ns = 1;
                if (!t.Loaded)
                {
                    double best = MtBest(t.Diff);
                    if (best <= 0 || t.CycleT < best) { c.Mats[MatThat.K_BEST + t.Diff] = Math.Round(t.CycleT); Log($"Chúc mừng, vượt {MatThat.DIFF_NAME[t.Diff]} nhanh nhất của bản thân: {Js.Grp(Math.Round(t.CycleT))} giây.", "good"); }
                }
                t.Loaded = false;
            }
            if (MatThat.BoxAt(t.Stage))
            {
                if (MtBoxOk) MtBox(t.Diff, t.Stage);
                else Log($"Số lần xóa tiến độ trong tuần đã từ {Js.Grp(MatThat.FAIL_MAX)} lần, không nhận được bảo rương.", "info");
                if (nd > MatThat.DIFFS) { c.Mats[MatThat.K_SAVE] = 0; c.Mats[MatThat.K_FAIL] = MtFails + 1; Log($"Đã xóa tiến độ, đây là lần xóa thứ {Js.Grp(MtFails)} trong tuần.", "info"); }
                else { c.Mats[MatThat.K_SAVE] = nd * 100 + ns; Log($"Tiến độ đã lưu: {MatThat.DIFF_NAME[nd]} ải {ns}.", "info"); }
            }
            if (nd > MatThat.DIFFS)
            {
                t.Phase = "end"; t.Left = MatThat.END; t.Note = "Chúc mừng bạn đã vượt qua toàn bộ khảo nghiệm, xứng đáng là đệ tử xuất sắc của " + Skills.SECTS[c.Sect]?.Name + ".";
                Log(t.Note, "good"); Emit(new QuestEvent()); Rev++; return;
            }
            bool pause = MatThat.PauseAfter(t.Stage);
            t.Diff = nd; t.Stage = ns; d.Stage = ns; t.Phase = pause ? "prep" : "short"; t.Left = pause ? MatThat.PREP : MatThat.SHORT;
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Bảo rương ải 4, 8, 9 (BR_GetBoxAward): tín vật theo bảng, kinh nghiệm, cống hiến sư môn</summary>
        void MtBox(int diff, int stage)
        {
            var c = C; var drop = MatThat.Drop(diff, stage); var parts = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                int n = drop[i]; if (n <= 0) continue;
                if (n >= 2) { double r = MtRngX.Next(); if (r < 0.3) n--; else if (r < 0.6) n++; }
                var id = MatThat.Totem(c.Sect, i + 1); if (id == null) continue;
                c.Mats[id] = Math.Max(0, c.Mats[id]) + n; var look = ItemLooks.Goods(id);
                Emit(new LootEvent { Kind = "item", Text = look.Name, N = n, Q = look.Quality }); parts.Add(Js.Grp(n) + " " + look.Name);
            }
            double xp = MatThat.Xp(MatThat.BOX_XP, c.Lvl, c.Rebirth); GainXp(xp); parts.Add(Js.Grp(xp) + " kinh nghiệm");
            if (Sumon.Pts > MatThat.SUMON_CAP) Log($"Điểm cống hiến sư môn đã quá {Js.Grp(MatThat.SUMON_CAP)}, mật thất không cộng thêm.", "info");
            else { GainSumon(MatThat.BOX_SUMON); parts.Add(Js.Grp(MatThat.BOX_SUMON) + " điểm cống hiến sư môn"); }
            Log($"Mở bảo rương {MatThat.DIFF_NAME[diff]} ải {stage}: {string.Join(", ", parts)}.", "good"); Rev++;
        }

        /// <summary>Nhịp của mật thất: giờ của pha; đang đánh thì đếm thủ vệ gục, dựng lại, gục là chờ tiếp ải, hết giờ là thua</summary>
        void TickMt(DungeonState d, double dt)
        {
            var t = d.Mt; t.Left -= dt;
            switch (t.Phase)
            {
                case "prep": case "short": if (t.Left <= 0) MtBegin(d); return;
                case "dead": if (t.Left <= 0) MtFail(d, "Bạn bị đánh ngã, quá giờ tiếp ải, vượt ải thất bại."); return;
                case "end": if (t.Left <= 0) LeaveDungeon("Đã đưa bạn ra khỏi " + MatThat.FACTIONS[t.Fi].Room + "."); return;
            }
            // Đang đánh
            if (Dead) { MtClearMobs(d); t.Phase = "dead"; t.Left = 30; Log($"Bạn bị đánh ngã. Tiếp ải cần {Js.Grp(MatThat.REVIVE_LENH)} Sư môn mật thất lệnh, còn 30 giây.", "bad"); Emit(new QuestEvent()); Rev++; return; }
            if (t.Left <= 0) { MtFail(d, "Vượt quá thời gian cho phép, vượt ải thất bại."); return; }
            for (int i = 0, n = Mobs.Count; i < n; i++)
            {
                var m = Mobs[i];
                if (m.Hp > 0 || !d.Mine.Contains(m.Id) || !d.Counted.Add(m.Id)) continue;
                t.Kills++;
                int si = Array.IndexOf(t.Slot, m.Id); if (si >= 0) { t.Slot[si] = 0; t.Wait[si] = MatThat.RESPAWN; }
                if (t.Kills >= t.Need || m.Id == t.BossId) { MtStageClear(d); return; }
            }
            for (int i = 0; i < t.Slot.Length; i++)
            {
                if (t.Slot[i] != 0 || (t.Wait[i] -= dt) > 0) continue;
                t.Slot[i] = MtGuard(d, i).Id;
            }
        }

        /// <summary>Đích của auto trong mật thất: cao thủ, không thì thủ vệ còn sống gần nhất; ngoài lúc đánh thì null</summary>
        Pt MtGoal(DungeonState d)
        {
            var t = d.Mt; if (t.Phase != "fight") return null;
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || !d.Mine.Contains(m.Id)) continue;
                double q = Dist(m.X, m.Y, p.X, p.Y); if (q < bd) { bd = q; best = m; }
            }
            return best == null ? null : new Pt(best.X, best.Y);
        }

        /* ---------------- Đổi phần thưởng ở Tiếp dẫn sư môn ---------------- */

        /// <summary>Lý do chưa đổi được ở Tiếp dẫn sư môn: đứng gần Tiếp dẫn của phái mình, đã vào lưu phái có mật thất</summary>
        string MtSwapWhy()
        {
            var sw = MtSectWhy(); if (sw != null) return sw;
            var f = MatThat.Faction(C.Sect); if (!NearNpc(f.Npc)) return "Phải đứng gần " + f.NpcName + ".";
            return null;
        }
        /// <summary>Lý do chưa đổi được n món thuốc tiềm năng thứ i (LatVat.TNT); null là được</summary>
        public string MtPotWhy(int i, double n = 1)
        {
            var w = MtSwapWhy(); if (w != null) return w;
            if (i < 0 || i >= LatVat.TNT.Length || !(n >= 1)) return "Không có món này.";
            var k = MatThat.Totem(C.Sect, 1); double need = MatThat.PotTotem(i) * n, vang = MatThat.PotVang(i) * n;
            if (GoodsAll(k) < need) return $"Cần {Js.Grp(need)} {ItemLooks.Goods(k).Name}.";
            if (C.Money < TrangBiBo.Money(vang)) return $"Vàng không đủ, cần {Js.Grp(vang)} vàng.";
            return null;
        }
        public bool MtPot(int i, double n = 1)
        {
            n = Math.Floor(n); if (MtPotWhy(i, n) != null) return false;
            var k = MatThat.Totem(C.Sect, 1); TakeGoods(k, MatThat.PotTotem(i) * n); C.Money -= TrangBiBo.Money(MatThat.PotVang(i) * n);
            var id = LatVat.TNT[i]; C.Mats[id] = Math.Max(0, C.Mats[id]) + n; var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = n, Q = look.Quality }); Log($"Đã đổi {Js.Grp(n)} {look.Name}.", "good"); Rev++; return true;
        }
        /// <summary>Lý do chưa đổi được n tín vật cấp tier (2, 3) lấy tín vật cấp 1 (1:1, 1:2); null là được</summary>
        public string MtDownWhy(int tier, double n = 1)
        {
            var w = MtSwapWhy(); if (w != null) return w;
            if (MatThat.DownRate(tier) <= 0 || !(n >= 1)) return "Không đổi được món này.";
            var k = MatThat.Totem(C.Sect, tier); if (GoodsAll(k) < n) return $"Ngươi không có đủ {ItemLooks.Goods(k).Name}.";
            return null;
        }
        public bool MtDown(int tier, double n = 1)
        {
            n = Math.Floor(n); if (MtDownWhy(tier, n) != null) return false;
            var k = MatThat.Totem(C.Sect, tier); var k1 = MatThat.Totem(C.Sect, 1); double got = n * MatThat.DownRate(tier);
            TakeGoods(k, n); C.Mats[k1] = Math.Max(0, C.Mats[k1]) + got;
            Log($"Bạn đổi {Js.Grp(n)} {ItemLooks.Goods(k).Name} lấy {Js.Grp(got)} {ItemLooks.Goods(k1).Name}.", "good"); Rev++; return true;
        }
        /// <summary>Lý do chưa đổi được tàn quyển trấn phái n (0 thượng, 1 trung, 2 hạ) bằng tín vật cấp 2; null là được</summary>
        public string MtTanWhy(int n)
        {
            var w = MtSwapWhy(); if (w != null) return w;
            int route = ChanVoData.RouteOf(C.Branch); if (n < 0 || n > 2 || BossSuMon.TanKey(route, n) == null) return "Hệ phái của ngươi không có mật tịch trấn phái để đổi.";
            var k = MatThat.Totem(C.Sect, 2); if (GoodsAll(k) < MatThat.TAN_NEED[n]) return $"Cần {Js.Grp(MatThat.TAN_NEED[n])} {ItemLooks.Goods(k).Name}.";
            return null;
        }
        public bool MtTan(int n)
        {
            if (MtTanWhy(n) != null) return false;
            var k = MatThat.Totem(C.Sect, 2); TakeGoods(k, MatThat.TAN_NEED[n]);
            var id = BossSuMon.TanKey(ChanVoData.RouteOf(C.Branch), n); C.Mats[id] = Math.Max(0, C.Mats[id]) + 1; var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = 1, Q = look?.Quality ?? 3 }); Log("Bạn nhận được " + (look?.Name ?? id) + ".", "good"); Rev++; return true;
        }

        /// <summary>Cửa hàng đổi trang bị sư môn bộ 4, 5 bằng tín vật ở Tiếp dẫn sư môn (id "mt:&lt;nhánh&gt;"): món của nhánh người chơi, hợp giới tính, dáng</summary>
        NpcShop mtShop; string mtShopKey;
        NpcShop MtShop()
        {
            var c = C; if (!Jx2Items.Loaded || MtSectWhy() != null) return null;
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; string key = c.Branch + sex;
            if (mtShop != null && mtShopKey == key) return mtShop;
            var w = new List<ShopWare>();
            foreach (var gen in new[] { 4.0, 5.0 })
                foreach (var t in Jx2Items.ALL)
                    if (t.Line == "sm" && t.LTier == gen && t.Branch == c.Branch && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body) && MatThat.EquipNeed((int)gen, t.Slot) > 0) w.Add(new ShopWare(t.Id, 0));
            mtShopKey = key; return mtShop = new NpcShop { Id = "mt:" + c.Branch, Name = "Đổi trang bị sư môn", Wares = w.ToArray() };
        }
        /// <summary>Tín vật cần để đổi mẫu t ở cửa hàng mật thất: (khóa, số); (null, 0) khi không phải món của cửa hàng này</summary>
        public (string Id, double N) MtWareCost(ItemTpl t)
        {
            if (t == null || t.Line != "sm") return (null, 0);
            int gen = (int)t.LTier; double n = MatThat.EquipNeed(gen, t.Slot); var k = MatThat.Totem(C.Sect, MatThat.EquipTier(gen));
            return n <= 0 || k == null ? (null, 0) : (k, n);
        }
        /// <summary>Chữ "Đổi cần …" của món ở cửa hàng mật thất của NPC npcId và đủ chưa; null khi NPC không phải Tiếp dẫn sư môn</summary>
        public (string Text, bool Ok)? MtWareText(string npcId, string tplId)
        {
            if (MatThat.FactionOfNpc(npcId) == null) return null;
            var (k, n) = MtWareCost(Jx2Items.Get(tplId)); if (k == null) return null;
            return (Js.Grp(n) + " " + ItemLooks.Goods(k).Name, GoodsAll(k) >= n);
        }

        /* ---------------- Mẫu NPC dùng chung (mật thất, Sát Thủ Đường, sát thủ) ---------------- */

        readonly Dictionary<string, MobDef> stDefs = new Dictionary<string, MobDef>();
        /// <summary>MobDef của mẫu key (MatThatGen.MOBS) mang tên hiện name: model theo kiểu hiển thị, tốc chạy, hệ, chỉ số phụ như mẫu server</summary>
        MobDef StDef(string key, string name)
        {
            string k = key + "|" + name; if (stDefs.TryGetValue(k, out var def)) return def;
            var t = MatThatGen.MOBS[key];
            def = new MobDef
            {
                Id = "st_" + t.Row, Name = name,
                Look = new Look { Body = "human", Model = t.Model, Scale = Math.Min(1.8, t.Hk * (t.Boss == 2 ? 1.3 : 1)) },
                Hp = 1, Atk = 1, Spd = Math.Min(4.5, 2.2 + 0.08 * t.Spd), Range = 1.3, AtkCd = 1.1, Xp = 0, Aggro = 12,
                Elem = t.AtkSeries >= 1 && t.AtkSeries <= 5 ? Attrs.ELEMS[t.AtkSeries - 1] : "vo", Boss = t.Boss == 2,
                EleAtk = t.EleAtk, EleDef = t.EleDef, CritPt = t.CritPt, CritDmg = t.CritDmg, AntiCrit = t.AntiCrit, AntiCritD = t.AntiCritD,
                PhaDich = t.PhaDich, VoCu = t.VoCu, Recover = t.Recover, FastRec = t.FastRec,
            };
            stDefs[k] = def; return def;
        }
        /// <summary>Dựng quái theo mẫu key ở (x, y) với chỉ số tuyệt đối của mẫu server; d khác null thì ghi vào quái của phó bản. Quái ghi vào stMobs: gục thì không kinh nghiệm, đồ rơi thường (Game.SatThu.cs StMobDie)</summary>
        Actor StSpawn(DungeonState d, string key, double x, double y, string name)
        {
            StSync(); var t = MatThatGen.MOBS[key]; double lv = MatThatGen.LVL.TryGetValue(key, out var l) ? Math.Max(1, l) : 1;
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(StDef(key, name), lv, p.X, p.Y, false, false); var st = m.St;
            st.HpMax = Math.Max(1, Math.Round(t.Hp)); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = Math.Max(t.AtkMin, t.AtkMax); st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = st.Mdef = t.Def; st.PdefP = st.MdefP = t.DefP / 100; st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
            d?.Mine.Add(m.Id); stMobs.Add(m.Id); return m;
        }
    }
}
