// Nhiệm vụ sư môn (docs/thiet-ke/nhiem-vu-v2.md mục 6): việc lặp lại của sứ giả môn phái ở mỗi thành, chỉ dành cho người đã nhập môn.
// Mỗi lúc một việc, gieo lúc nhận theo cấp nhân vật: hạ quái, thu vật phẩm quái rơi, hoặc đưa thư cho một người ở thành khác.
// Số liệu ở Data/Economy.cs (SUMON_*), lời và tên vật phẩm ở Data/SectTasks.cs. Gieo việc và vật rơi dùng RNG riêng, không đụng RNG chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Thưởng của việc sư môn đang làm nếu trả lúc này; Round là việc khép vòng (kinh nghiệm và điểm đã gồm phần thưởng vòng)</summary>
    public class SectTaskReward
    {
        public double Xp, Money, Pts, LsT, TuVi;
        public bool Round;
    }

    public partial class Game
    {
        /** RNG riêng của nhiệm vụ sư môn: gieo việc lúc nhận, và vật phẩm rơi của việc thu vật phẩm (tách đôi để số quái đã hạ không làm lệch chuỗi việc) */
        readonly Rng smRng, smDropRng;

        /// <summary>Trạng thái nhiệm vụ sư môn của nhân vật; save thiếu thì dựng mới</summary>
        public SectWork Sumon { get { var s = C.Sumon ?? (C.Sumon = Chars.NewSumon()); if (s.Task == null) s.Task = Chars.NewSectTask(); return s; } }
        /// <summary>Việc sư môn đang làm; null khi chưa nhận</summary>
        public SectTask SectTaskNow { get { var t = Sumon.Task; return t.On ? t : null; } }
        /// <summary>Đã nhập môn thì mới làm được việc sư môn</summary>
        public bool SectTaskOpen => C.Sect != "tanthu";
        /// <summary>Việc đang làm đã đủ số, chờ trả ở một sứ giả môn phái</summary>
        public bool SectTaskReady { get { var t = Sumon.Task; return t.On && t.N >= t.Need; } }
        /// <summary>Số việc sư môn còn trả được hôm nay (ngày GMT+7 theo đồng hồ của nhân vật)</summary>
        public double SectTaskLeft { get { SumonDay(); return Math.Max(0, Economy.SUMON_DAILY - Sumon.Today); } }
        /// <summary>Qua ngày thì bộ đếm trong ngày về 0; chuỗi việc của vòng giữ nguyên</summary>
        void SumonDay()
        {
            var s = Sumon; double day = Economy.DayOf(C.Epoch); if (s.Day == day) return;
            s.Day = day; if (s.Today != 0) { s.Today = 0; Rev++; }
        }
        /// <summary>Sứ giả môn phái của thành gần map `map` nhất (mặc định map đang đứng): thành của map, không có thì Lạc Hà Trấn, rồi thành đầu tiên có sứ giả</summary>
        public NpcDef SectEnvoy(string map = null)
        {
            string hub = World.HubOf(map ?? Map.Def.Id);
            foreach (var n in World.NpcsOf(hub)) if (SectTasks.IsEnvoy(n)) return n;
            foreach (var n in World.NpcsOf(World.HOME)) if (SectTasks.IsEnvoy(n)) return n;
            foreach (var m in World.MAPS) if (m.Town == true && World.Open(m.Id)) foreach (var n in World.NpcsOf(m.Id)) if (SectTasks.IsEnvoy(n)) return n;
            return null;
        }
        /// <summary>Đang đứng sát một sứ giả môn phái của thành hiện tại</summary>
        public bool NearEnvoy()
        {
            foreach (var n in World.NpcsOf(Map.Def.Id)) if (SectTasks.IsEnvoy(n) && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6) return true;
            return false;
        }
        /// <summary>Nhận được việc sư môn lúc này (chưa xét chỗ đứng): đã nhập môn, không có việc đang làm, còn lượt trong ngày</summary>
        public bool CanAcceptSectTask() => SectTaskOpen && !Sumon.Task.On && SectTaskLeft > 0;

        /// <summary>Các cặp (map, loại quái) có bãi trong khoảng cấp [lo, hi], mỗi cặp một lần, theo thứ tự khai; boss không tính</summary>
        static List<(MapDef m, CampDef cp)> SectCamps(List<MapDef> maps, double lo, double hi)
        {
            var r = new List<(MapDef, CampDef)>(); var seen = new HashSet<string>();
            foreach (var m in maps)
            {
                if (m.Town == true || m.Camps == null || !World.Open(m.Id)) continue;
                foreach (var cp in m.Camps)
                {
                    if (cp.Lvl > hi || cp.Lvl < lo) continue; var d = World.MOBS[cp.Mob]; if (d == null || d.Boss == true) continue;
                    if (seen.Add(m.Id + "/" + cp.Mob)) r.Add((m, cp));
                }
            }
            return r;
        }
        /// <summary>
        /// Gieo một việc cho thành `hub`: bãi hợp cấp quanh thành đó (map nhận thành làm Hub; Lạc Hà Trấn là các map chương 1), không có thì
        /// bãi hợp cấp ở map ngoài bất kỳ, không nữa thì các bãi cao nhất mà chưa quá sức. Không còn bãi nào thì chỉ đưa thư.
        /// </summary>
        bool RollSectTask(string hub)
        {
            var c = C; var t = Sumon.Task; var rng = smRng; double hi = c.Lvl + Economy.SUMON_OVER, lo = c.Lvl - Economy.SUMON_BELOW;
            var cands = SectCamps(World.WildOf(hub), lo, hi);
            if (cands.Count == 0) cands = SectCamps(World.MAPS, lo, hi);
            if (cands.Count == 0)
            {
                cands = SectCamps(World.MAPS, double.NegativeInfinity, hi); double top = double.NegativeInfinity;
                foreach (var x in cands) top = Math.Max(top, x.cp.Lvl);
                cands = cands.FindAll(x => x.cp.Lvl >= top - Economy.SUMON_BELOW);
            }
            var towns = new List<MapDef>();
            foreach (var m in World.MAPS) if (m.Town == true && m.Id != hub && World.Open(m.Id) && World.NpcsOf(m.Id).Count > 0) towns.Add(m);
            double roll = rng.Next();
            if (towns.Count > 0 && (cands.Count == 0 || roll < Economy.SUMON_TALK_P))
            {
                // NPC danh vọng ba phe, Nhà Sưu Tầm Mật Tịch, Công Dã, Thần Du Chân Nhân, Võ Lâm Sứ Giả, NPC dựng thêm cho nhiệm vụ JX2 (QuestsJx2.NPCS) không nhận thư sư môn (thêm sau, để chuỗi ngẫu nhiên của sim giữ như trước)
                var town = rng.Pick(towns); var pool = World.NpcsOf(town.Id); if (pool.Exists(BatQuai.IsNpc)) pool = pool.FindAll(x => !BatQuai.IsNpc(x)); if (town.Id == DanhVong.NPC_MAP) pool = pool.FindAll(x => !DanhVong.IsNpc(x.Id) && !BaPhe.IsNpc(x.Id)); if (town.Id == MatTichNguon.NPC_MAP) pool = pool.FindAll(x => x.Id != MatTichNguon.NPC_ID); pool = pool.FindAll(x => !SuGia.IsNpc(x.Id) && !QuestsJx2.IsNpc(x.Id)); var npc = rng.Pick(pool);
                t.Kind = "talk"; t.Map = town.Id; t.Npc = npc.Id; t.Mob = ""; t.Item = ""; t.Need = 1;
            }
            else if (cands.Count > 0)
            {
                var (m, cp) = rng.Pick(cands); bool collect = roll < Economy.SUMON_TALK_P + Economy.SUMON_COLLECT_P;
                t.Kind = collect ? "collect" : "kill"; t.Map = m.Id; t.Mob = cp.Mob; t.Npc = ""; t.Item = collect ? SectTasks.ItemOf(World.MOBS[cp.Mob]) : "";
                t.Need = collect ? rng.Int(Economy.SUMON_COLLECT_MIN, Economy.SUMON_COLLECT_MAX) : rng.Int(Economy.SUMON_KILL_MIN, Economy.SUMON_KILL_MAX);
            }
            else return false;
            t.On = true; t.N = 0; t.Hub = hub; return true;
        }

        /// <summary>Nhận một việc sư môn ở sứ giả môn phái của thành đang đứng; việc được gieo theo cấp và theo thành này</summary>
        public bool AcceptSectTask()
        {
            if (Dead || !CanAcceptSectTask() || !NearEnvoy()) return false;
            if (!RollSectTask(Map.Def.Id)) { Log("Sư môn chưa có việc nào hợp sức ngươi lúc này.", "quest"); return false; }
            Log("Nhận việc sư môn: " + SectTaskLabel() + ".", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>
        /// Thưởng nếu trả việc lúc này: theo cấp hiện tại; việc thứ SUMON_ROUND liên tiếp khép vòng thì kinh nghiệm nhân lên, thêm điểm. Đã dùng Sư
        /// Môn Lệnh Kỳ hôm nay thì điểm sư môn nhân 3 (factiontasklink_temp.lua dòng 587 tới 598, Game.MonThuong.cs)
        /// </summary>
        public SectTaskReward SectTaskReward()
        {
            var c = C; bool round = Sumon.Streak + 1 >= Economy.SUMON_ROUND;
            return new SectTaskReward { Xp = Economy.SumonXp(c.Lvl, c.Rebirth, round), Money = Economy.SumonMoney(c.Lvl), Pts = Economy.SumonPts(round) * SmLenhKyMul, LsT = round ? Economy.SUMON_ROUND_LST : 0, TuVi = Economy.SUMON_TUVI, Round = round };
        }
        /// <summary>Trả việc sư môn đã đủ số ở sứ giả môn phái của bất kỳ thành nào</summary>
        public bool TurnInSectTask()
        {
            var c = C; var s = Sumon; var t = s.Task; if (Dead || !SectTaskReady || !NearEnvoy()) return false;
            SumonDay(); var r = SectTaskReward();
            t.On = false; s.Today++; s.Done++; s.Streak = r.Round ? 0 : s.Streak + 1; if (r.Round) s.Rounds++;
            c.Money += r.Money; c.LsT += r.LsT; GainSumon(r.Pts); if (r.Round) GainFame(Economy.SUMON_ROUND_FAME);
            double tuvi = Math.Max(0, Math.Min(TuViMax - c.TuVi, r.TuVi)); c.TuVi += tuvi;
            Log("Trả việc sư môn: " + Js.Grp(r.Xp) + " kinh nghiệm, " + Economy.Money(r.Money) + ", " + Js.Grp(r.Pts) + " điểm sư môn" + (tuvi > 0 ? ", " + Js.Grp(tuvi) + " điểm luyện" : "") + "."
                + (r.Round ? " Khép một vòng " + Js.Grp(Economy.SUMON_ROUND) + " việc, sư môn thưởng thêm, được " + Js.Grp(Economy.SUMON_ROUND_FAME) + " danh vọng và " + Js.Grp(r.LsT) + " linh thạch." : ""), "quest");
            RewardXp(r.Xp); SumonBookEvent(); NdAdd(NangDong.SUMON);
            // Phần thưởng đặc biệt của việc sư môn: mật tịch sơ cấp, phổ thông cao (task_head.lua PayAward; Sim/Game.MatTichNguon.cs)
            MtSectRoll();
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua)
            SktGive(SuKienThang.SRC_SECT, "Trả việc sư môn");
            // Túi Quà Võ Lâm mỗi việc (Game.TuiQua.cs, chủ dự án chốt 30/12/2026)
            TqGive(TuiQua.SECT_N, "Trả việc sư môn");
            // Bát Quái: lần thứ 5 trong ngày được 1 phối phương vào Tụ Linh Đỉnh (factiontasklink_temp.lua; RNG riêng, Game.BatQuai.Rut.cs)
            BqSectPf();
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Bỏ việc sư môn đang làm (ở đâu cũng bỏ được): chuỗi việc của vòng về 0, lượt trong ngày không mất</summary>
        public bool AbandonSectTask()
        {
            var s = Sumon; var t = s.Task; if (!t.On) return false;
            t.On = false; s.Streak = 0; Log("Bỏ việc sư môn đang làm, chuỗi việc của vòng tính lại từ đầu.", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Mô tả ngắn việc đang làm ("Hạ 15 Sơn tặc ở Hắc Phong Lĩnh"); rỗng khi chưa nhận</summary>
        public string SectTaskLabel()
        {
            var t = Sumon.Task; if (!t.On) return "";
            string map = World.MAP[t.Map]?.Name ?? t.Map, mob = World.MOBS[t.Mob]?.Name ?? t.Mob;
            if (t.Kind == "talk") return "Đưa thư cho " + Quests.NpcName(t.Npc) + " ở " + map;
            if (t.Kind == "collect") return "Thu " + Js.Grp(t.Need) + " " + t.Item + " từ " + mob + " ở " + map;
            return "Hạ " + Js.Grp(t.Need) + " " + mob + " ở " + map;
        }
        /// <summary>Lời sứ giả theo phái của nhân vật: lời giao việc đang làm, hoặc lời khen khi việc đã đủ số; rỗng khi chưa nhận</summary>
        public string SectTaskSay()
        {
            var t = Sumon.Task; if (!t.On) return ""; var l = SectTasks.LinesOf(C.Sect);
            if (t.N >= t.Need) return l.Done;
            string s = t.Kind == "talk" ? l.Talk : t.Kind == "collect" ? l.Collect : l.Kill;
            return SectTasks.Fill(s, t.Need, World.MOBS[t.Mob]?.Name, t.Item, World.MAP[t.Map]?.Name ?? t.Map, Quests.NpcName(t.Npc));
        }
        /// <summary>
        /// Nơi cần tới của việc sư môn: chưa nhận hoặc đã đủ số thì là sứ giả môn phái gần nhất; đưa thư là người nhận ở thành của họ;
        /// hạ quái, thu vật phẩm là map của bãi. Chưa nhập môn thì null.
        /// </summary>
        public QuestSpot SectTaskWhere()
        {
            if (!SectTaskOpen) return null; var t = Sumon.Task;
            if (!t.On || t.N >= t.Need) { var e = SectEnvoy(); return e == null ? null : new QuestSpot { Map = e.Map ?? World.HOME, Npc = e.Id }; }
            if (t.Kind == "talk") { var n = World.Npc(t.Npc); return n == null ? null : new QuestSpot { Map = n.Map ?? World.HOME, Npc = n.Id }; }
            return World.MAP.Has(t.Map) ? new QuestSpot { Map = t.Map } : null;
        }

        /// <summary>Việc đưa thư đang chờ NPC này</summary>
        bool SectTalkWaiting(string npc) { var t = C.Sumon?.Task; return t != null && t.On && t.Kind == "talk" && t.Npc == npc && t.N < t.Need; }
        /// <summary>Đưa thư tận tay (gọi từ Talk khi đã đứng sát NPC); trả về lời người nhận, rỗng khi không có thư cho người này</summary>
        string SectTalk(string npc)
        {
            if (!SectTalkWaiting(npc)) return ""; var t = Sumon.Task; t.N = t.Need;
            Log(Quests.NpcName(npc) + ": \"" + SectTasks.TALK_REPLY + "\"", "quest"); Log("Đã đưa thư, về gặp sứ giả môn phái ở thành nào cũng được.", "quest");
            Emit(new QuestEvent()); Rev++; return SectTasks.TALK_REPLY;
        }
        /// <summary>Hạ một con quái: việc hạ quái đếm mọi con đúng loại, việc thu vật phẩm tung xúc xắc bằng RNG riêng</summary>
        void SectKill(MobDef d)
        {
            var t = C.Sumon?.Task; if (t == null || !t.On || t.Mob != d.Id || t.N >= t.Need || (t.Kind != "kill" && t.Kind != "collect")) return;
            if (t.Kind == "collect") { if (!smDropRng.Chance(Economy.SUMON_DROP)) return; Log("Nhặt được " + t.Item + " (" + Js.Grp(t.N + 1) + "/" + Js.Grp(t.Need) + ").", "quest"); }
            t.N++; Emit(new QuestEvent()); Rev++;
            if (t.N >= t.Need) Log("Xong việc sư môn, về gặp sứ giả môn phái ở thành nào cũng được.", "quest");
        }
        /// <summary>Dấu trên đầu NPC của việc sư môn: '?' người nhận thư hoặc sứ giả khi việc đã đủ số, '!' sứ giả khi còn việc để nhận</summary>
        string SectMark(NpcDef n)
        {
            if (n == null || !SectTaskOpen) return ""; var t = Sumon.Task;
            if (t.On) return SectTalkWaiting(n.Id) || (t.N >= t.Need && SectTasks.IsEnvoy(n)) ? "?" : "";
            return SectTasks.IsEnvoy(n) && SectTaskLeft > 0 ? "!" : "";
        }
    }
}
