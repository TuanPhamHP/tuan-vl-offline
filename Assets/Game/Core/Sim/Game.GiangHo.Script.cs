// Bot ảo thực hơn (chủ dự án chốt 28/12/2026, docs/thiet-ke/giang-ho.md mục 14), hiện thân: kịch bản rẻ thay cho AI. Bot làm nhiệm vụ đi tới
// đúng NPC đứng quay mặt nói chuyện, tới đúng bãi của bước đánh quái hay đứng điều tra; trồng cây rồi đứng chăm; treo máy ngồi yên hay đánh
// quanh bãi; tụ tập đứng vòng quay vào giữa; đi đường vào một cổng ra cổng khác. Bot mới tới vào map qua cổng hay xa phu, đổi việc thì đi ra
// cổng gần nhất rồi mới biến (G4). Đường đi tìm một lần theo mốc, bot nghĩ lệch nhịp nhau (0,5–2 giây). Dáng (ngồi, nói chuyện, động tác JX2,
// cưỡi ngựa, khinh công) chỉ là dữ liệu để WorldView vẽ.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Động tác JX2 bot dùng (Hero3D phát clip tên này lặp lại khi đứng yên): hái thuốc (chăm cây, điều tra), vẫy tay, chắp tay chào</summary>
        public const string CLIP_HAI = "clip:采药", CLIP_VAY = "clip:招手", CLIP_VAI = "clip:作揖";
        /// <summary>Ngựa thường bot cưỡi (Mounts): bốn con Ký dưới cấp 50, bốn con Tông mã từ cấp 50; con nào cố định theo bot</summary>
        static readonly string[] MOUNT_LO = { "ma1", "ma2", "ma3", "ma4" }, MOUNT_HI = { "ma5", "ma6", "ma7", "ma8" };

        /* ---------------- Dáng cho WorldView ---------------- */

        /// <summary>Bot hiện thân đang ngồi (treo máy trong thành, ngồi nghỉ); chỉ khi đứng yên</summary>
        public bool PcSitting(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Sit && a.State == "idle" && Mounts.RideOf(s.C) == null;
        /// <summary>Bot hiện thân đang đứng nói chuyện với NPC; chỉ khi đứng yên</summary>
        public bool PcTalking(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Talk && a.State == "idle";
        /// <summary>Động tác JX2 bot đang làm khi đứng yên (CLIP_*); null là không</summary>
        public string PcClip(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Emote != null && a.State == "idle" ? s.Emote : null;
        /// <summary>Thú cưỡi bot đang cưỡi (id Mounts); null là đi bộ</summary>
        public string PcRide(Actor a) => pcs.TryGetValue(a.Id, out var s) ? s.Ride ?? Mounts.RideOf(s.C)?.Id : null;
        /// <summary>Kịch bản bot đang diễn ("vao", "npc", "dieutra", "cay", "treo", "tutap", "didung"; null là đi dạo, đánh quái) để test, soi</summary>
        public string PcJob(Actor a) => pcs.TryGetValue(a.Id, out var s) ? s.Job : null;
        /// <summary>Bot đang đi ra cổng, xa phu để rời map</summary>
        public bool PcLeaving(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Leave;
        /// <summary>Bot giang hồ của một bot hiện thân</summary>
        public GhLive PcBot(Actor a) => pcs.TryGetValue(a.Id, out var s) ? s.G : null;

        /// <summary>Bot đang hiện thân mà bận (đánh nhau với người chơi, hôi trái, thu cây, đi ra cổng): không rủ đi tụ tập</summary>
        bool PcBusy(GhLive g)
        {
            foreach (var a in Pcs) { var s = pcs[a.Id]; if (s.G == g) return s.Hostile || s.Engaged || s.Rob != null || s.Tree != null || s.Leave; }
            return false;
        }

        static void PcPoseOff(PcState s) { s.Sit = false; s.Talk = false; s.Emote = null; s.EmoteT = 0; }

        void PcEmote(Actor a, PcState s, string clip, double secs, double fx, double fy)
        {
            s.Emote = clip; s.EmoteT = secs; a.Dir = JsMath.Atan2(fy - a.Y, fx - a.X);
        }

        /* ---------------- Lối ra vào (G4) ---------------- */

        /// <summary>Lối ra vào của map đang đứng: cổng chuyển map (To là map bên kia) hay chỗ Xa phu (To null)</summary>
        sealed class GhGate { public double X, Y; public string To; }
        List<GhGate> ghGates; string ghGatesMap;

        List<GhGate> Gates()
        {
            if (ghGates != null && ghGatesMap == Map.Def.Id) return ghGates;
            ghGatesMap = Map.Def.Id; ghGates = new List<GhGate>();
            if (Map.Portals != null)
                foreach (var o in Map.Portals) { var q = PathFind.NearestFree(Map, new Pt(o.X, o.Y)); if (q != null) ghGates.Add(new GhGate { X = q.X, Y = q.Y, To = o.To }); }
            foreach (var n in World.NpcsOf(Map.Def.Id))
                if (n.Role == "xaphu") { var q = PathFind.NearestFree(Map, new Pt(n.X + 1, n.Y + 0.6)); if (q != null) ghGates.Add(new GhGate { X = q.X, Y = q.Y }); }
            return ghGates;
        }

        /// <summary>Lối vào cho bot mới tới: cách người chơi GATE_NEAR..PC_FAR − 4 ô, gần người chơi trước (có lúc lối gần thứ hai); null là không có</summary>
        GhGate PcGateIn()
        {
            GhGate best = null, second = null; double bd = 1e9, sd = 1e9; var p = Player;
            foreach (var x in Gates())
            {
                double d = Dist(x.X, x.Y, p.X, p.Y); if (d < GiangHo.GATE_NEAR || d > GiangHo.PC_FAR - 4) continue;
                if (d < bd) { second = best; sd = bd; best = x; bd = d; } else if (d < sd) { second = x; sd = d; }
            }
            return second != null && GhNextA() < 0.35 ? second : best;
        }

        /// <summary>Bắt đầu đi ra lối gần nhất để rời map; false là không có lối, đường không tới hay quá dài (biến tại chỗ như cũ)</summary>
        bool PcLeaveStart(Actor a, PcState s)
        {
            GhGate best = null; double bd = 1e9;
            foreach (var x in Gates()) { double d = Dist(a.X, a.Y, x.X, x.Y); if (d < bd) { bd = d; best = x; } }
            if (best == null) return false;
            var path = bd < 0.8 ? new List<Pt>() : PathFind.FindPath(Map, new Pt(a.X, a.Y), new Pt(best.X, best.Y));
            if (bd >= 0.8 && (path.Count == 0 || path.Count > GiangHo.PC_LEAVE_PATH)) return false;
            PcPoseOff(s); s.Job = null; s.Leave = true; s.LeaveT = GiangHo.PC_LEAVE_S; s.Gx = best.X; s.Gy = best.Y; s.Arrive = false;
            a.Target = 0; s.Pend = null; s.Tree = null; s.Care = null; s.SideTo = null;
            if (a.State == "cast") { a.State = "idle"; a.StateT = 0; }
            a.Path = path; PcMaybeRide(a, s, path);
            return true;
        }

        /// <summary>Đang đi ra lối: tới nơi hay hết giờ thì biến</summary>
        void PcLeaveTick(Actor a, PcState s, double dt)
        {
            s.LeaveT -= dt;
            if (s.LeaveT > 0 && PcMove(a, s, dt, PcThink(s))) return;
            PcRemove(a, s);
        }

        /// <summary>Việc của bot lại ở map này (đang đi ra lối thì thôi): đứng lại, dựng lại kịch bản</summary>
        void PcLeaveCancel(Actor a, PcState s)
        {
            s.Leave = false; s.Ride = null; a.Path = new List<Pt>(); s.KAct = null;
            if (a.State == "move") { a.State = "idle"; a.StateT = 0; }
        }

        /* ---------------- Đi lại: đường tìm một lần, cưỡi ngựa, khinh công ---------------- */

        /// <summary>Tới lượt nghĩ của bot (lệch nhịp PC_THINK_MIN..PC_THINK_MAX giây giữa các bot)</summary>
        bool PcThink(PcState s)
        {
            if (ghClock < s.NextAt) return false;
            s.NextAt = ghClock + GiangHo.PC_THINK_MIN + GhNextA() * (GiangHo.PC_THINK_MAX - GiangHo.PC_THINK_MIN);
            return true;
        }

        static double PathLen(Actor a, List<Pt> path)
        {
            double l = 0, x = a.X, y = a.Y;
            foreach (var q in path) { l += Math.Sqrt((q.X - x) * (q.X - x) + (q.Y - y) * (q.Y - y)); x = q.X; y = q.Y; }
            return l;
        }

        /// <summary>Bắt đầu kịch bản job đi tới goal (tìm đường một lần); false là không tới được (bỏ kịch bản)</summary>
        bool PcGoJob(Actor a, PcState s, string job, Pt goal)
        {
            if (goal == null) { s.Job = null; return false; }
            s.Job = job; s.Gx = goal.X; s.Gy = goal.Y; s.Arrive = false; PcPoseOff(s);
            if (Dist(a.X, a.Y, goal.X, goal.Y) < 0.6) { a.Path = new List<Pt>(); return true; }
            var path = PathFind.FindPath(Map, new Pt(a.X, a.Y), goal);
            if (path.Count == 0) { s.Job = null; return false; }
            a.Path = path; PcMaybeRide(a, s, path);
            return true;
        }

        /// <summary>Đặt bot thẳng vào chỗ làm việc (bot đã ở sẵn lúc người chơi vào map)</summary>
        void PcPlace(Actor a, PcState s)
        {
            a.X = a.Px = s.Gx; a.Y = a.Py = s.Gy; a.Path = new List<Pt>(); s.Ride = null;
            if (s.Job == "vao") s.Job = null;
        }

        /// <summary>
        /// Đi theo đường đã tìm (cưỡi ngựa thì nhanh hơn, lượt nghĩ thì có thể khinh công). true là còn đang đi; tới nơi thì xuống ngựa, trả false.
        /// Đường mất giữa chừng (bị chặn, vừa đánh quái) thì tới lượt nghĩ mới tìm lại; không tìm được thì coi như tới
        /// </summary>
        bool PcMove(Actor a, PcState s, double dt, bool think)
        {
            if (a.Path.Count == 0)
            {
                if (Dist(a.X, a.Y, s.Gx, s.Gy) < 1.2) { if (a.State == "move") { a.State = "idle"; a.StateT = 0; } s.Ride = null; return false; }
                if (!think) return true;
                var path = PathFind.FindPath(Map, new Pt(a.X, a.Y), new Pt(s.Gx, s.Gy));
                if (path.Count == 0) { s.Gx = a.X; s.Gy = a.Y; s.Ride = null; if (a.State == "move") { a.State = "idle"; a.StateT = 0; } return false; }
                a.Path = path;
            }
            Follow(a, dt * (s.Ride != null ? 1 + GiangHo.RIDE_SPEED : 1));
            if (a.Path.Count == 0 && Dist(a.X, a.Y, s.Gx, s.Gy) < 1.2) { a.State = "idle"; a.StateT = 0; s.Ride = null; return false; }
            if (think) PcTryLeap(a, s);
            return true;
        }

        /// <summary>Đường dài từ RIDE_D ô, bot từ cấp RIDE_LVL thì RIDE_P phần lên ngựa (tối đa RIDE_MAX bot cưỡi cùng lúc)</summary>
        void PcMaybeRide(Actor a, PcState s, List<Pt> path)
        {
            s.Ride = null;
            // Đang cưỡi ngựa của nhân vật (chiến mã Dương Gia) thì không đổi sang ngựa đi đường
            if (s.G.S.Lvl < GiangHo.RIDE_LVL || path.Count < 2 || PathLen(a, path) < GiangHo.RIDE_D || Mounts.RideOf(s.C) != null) return;
            int n = 0; foreach (var x in pcs.Values) if (x.Ride != null) n++;
            if (n >= GiangHo.RIDE_MAX || GhNextA() >= GiangHo.RIDE_P) return;
            var ids = s.G.S.Lvl >= 50 ? MOUNT_HI : MOUNT_LO;
            s.Ride = ids[(int)(GiangHo.DayRoll(s.G.Def, 0, 61) * ids.Length) % ids.Length];
        }

        /// <summary>
        /// Khinh công trên đường đi bộ: đoạn còn lại từ LEAP_D ô, bot từ cấp 10, hết giãn cách, LEAP_P phần mỗi lượt nghĩ: nhảy tới điểm xa nhất
        /// của đường trong tầm khinh công mà đường thẳng thoáng (số liệu như người chơi, Skills.QG_*)
        /// </summary>
        void PcTryLeap(Actor a, PcState s)
        {
            if (s.Ride != null || Mounts.RideOf(s.C) != null || s.G.S.Lvl < 10 || ghClock < s.LeapAt || a.Path.Count < 2 || GhNextA() >= GiangHo.LEAP_P || PathLen(a, a.Path) < GiangHo.LEAP_D) return;
            int k = -1;
            for (int i = 0; i < a.Path.Count; i++)
            {
                var q = a.Path[i]; double d = Dist(a.X, a.Y, q.X, q.Y); if (d > Skills.QG_RANGE) break;
                if (d >= 3 && ClearLine(a.X, a.Y, q.X, q.Y, 0.3)) k = i;
            }
            if (k < 0) return;
            var t = a.Path[k]; double dd = Dist(a.X, a.Y, t.X, t.Y), move = Skills.QG_RISE + dd / Skills.QG_SPEED;
            s.Leap = new LeapRun
            {
                X0 = a.X, Y0 = a.Y, X1 = t.X, Y1 = t.Y, Move = move, Land = Math.Max(Skills.QG_RISE, move - Skills.QG_SLIDE),
                Dur = move + (dd < Skills.QG_SHORT ? Skills.QG_STIFF_SHORT : Skills.QG_STIFF),
            };
            a.Path.RemoveRange(0, k + 1); a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X); a.State = "leap"; a.StateT = 0;
            s.LeapAt = ghClock + s.Leap.Dur + GiangHo.LEAP_CD;
        }

        /// <summary>Mỗi nhịp khi đang khinh công: đứng QG_RISE giây, bay đều tới mốc Move, đứng tới Dur thì đi tiếp đường cũ</summary>
        void PcLeapStep(Actor a, PcState s, double dt)
        {
            var l = s.Leap; l.T += dt;
            double k = l.Move > Skills.QG_RISE ? Math.Max(0, Math.Min(1, (l.T - Skills.QG_RISE) / (l.Move - Skills.QG_RISE))) : 1;
            double nx = l.X0 + (l.X1 - l.X0) * k, ny = l.Y0 + (l.Y1 - l.Y0) * k;
            a.Moved += JsMath.Hypot(nx - a.X, ny - a.Y); a.X = nx; a.Y = ny;
            if (a.State != "leap") { a.State = "leap"; a.StateT = l.T; }
            if (l.T < l.Dur - 1e-9) return;
            s.Leap = null; a.State = a.Path.Count > 0 ? "move" : "idle"; a.StateT = 0;
        }

        /// <summary>Điểm trống ngẫu nhiên trong r ô quanh (x, y); null là không có</summary>
        Pt PcFreeNear(double x, double y, double r)
        {
            double an = GhNextA() * 6.28, rr = GhNextA() * r;
            return PathFind.NearestFree(Map, new Pt(x + JsMath.Cos(an) * rr, y + JsMath.Sin(an) * rr));
        }

        /* ---------------- Kịch bản theo việc ---------------- */

        bool PcJobStale(GhLive g, PcState s) => s.KAct != g.Act || s.KQ != g.Q || (g.Q != null && s.KStep != g.Q.Step) || s.KMeet != g.Meet;

        /// <summary>Dựng kịch bản theo việc hiện tại của bot ở tầng thế giới (gọi khi vừa hiện thân và mỗi khi việc, bước, hội đổi)</summary>
        void PcJobBuild(Actor a, PcState s)
        {
            var g = s.G; s.KAct = g.Act; s.KQ = g.Q; s.KStep = g.Q?.Step ?? 0; s.KMeet = g.Meet;
            PcPoseOff(s); s.Job = null; s.Arrive = false; s.Care = null; s.Face = false; s.Looks = 0; s.Grab = false; s.GrabObj = null;
            if (a.State == "move") { a.State = "idle"; a.StateT = 0; }
            a.Path = new List<Pt>();
            bool town = Map.Def.Town == true;
            switch (g.Act)
            {
                case "nhiemvu": PcQuestJob(a, s); break;
                case "trongcay": if (town) PcGoJob(a, s, "cay", PcFreeNear(s.Ax, s.Ay, GiangHo.CAY_R)); break;
                case "treomay":
                    if (town) PcGoJob(a, s, "treo", PcFreeNear(Map.Entry.X, Map.Entry.Y, 8));
                    else { s.Job = "treo"; s.Gx = a.X; s.Gy = a.Y; }
                    break;
                case "tutap":
                    {
                        var m = g.Meet; var c = town && m != null && m.Map == Map.Def.Id ? PcMeetCenter(m) : null; if (c == null) break;
                        int i = Math.Max(0, m.Who.IndexOf(g)), n = Math.Max(3, m.Who.Count);
                        double an = i * 6.283 / n + (GiangHo.Hash(m.Key) % 628) / 100.0;
                        var q = PathFind.NearestFree(Map, new Pt(c.X + JsMath.Cos(an) * GiangHo.TUTAP_R, c.Y + JsMath.Sin(an) * GiangHo.TUTAP_R));
                        s.Fx = c.X; s.Fy = c.Y; PcGoJob(a, s, "tutap", q);
                        break;
                    }
                case "didung":
                    {
                        // Ra một lối khác, cách chỗ đang đứng ít nhất 10 ô (vào cổng này, ra cổng kia): lối trong tầm nhìn quanh người chơi trước để
                        // người chơi thấy bot đi qua hết; không có thì lối xa nhất (đi khuất quá PC_FAR ô thì coi như đã qua, PcSync)
                        var gs = Gates(); var far = new List<GhGate>(); GhGate fx = null; double fd = 0;
                        foreach (var x in gs)
                        {
                            double d = Dist(x.X, x.Y, a.X, a.Y); if (d < 10) continue;
                            if (Dist(x.X, x.Y, Player.X, Player.Y) <= GiangHo.PC_FAR - 4) far.Add(x);
                            if (d > fd) { fd = d; fx = x; }
                        }
                        var e = far.Count > 0 ? far[(int)(GhNextA() * far.Count)] : fx; if (e == null) break;
                        g.To = e.To;
                        if (PcGoJob(a, s, "didung", new Pt(e.X, e.Y)) && GhChatK > 0 && GhNextA() < 0.12 && Dist(a.X, a.Y, Player.X, Player.Y) < GiangHo.LN_R)
                            GhSay(g, "ln", "di_ngang", 2 + GhNextA() * 3);
                        break;
                    }
            }
        }

        /// <summary>
        /// Kịch bản của bước nhiệm vụ: bước ở NPC (nhận, trả, gặp người, nộp, chọn) thì tới đứng quay mặt vào NPC; tới nơi, điều tra thì tới chỗ của
        /// bước (bãi `near`, hang boss, cạnh NPC, cổng vào) đứng điều tra; hạ quái, thu vật, thủ lĩnh, canh giữ thì mốc là bãi của quái bước đó,
        /// còn xa thì đi tới bãi trước rồi đánh như luyện công
        /// </summary>
        void PcQuestJob(Actor a, PcState s)
        {
            var g = s.G; var npcId = GhQuestNpc(g);
            if (npcId != null)
            {
                var n = World.Npc(npcId); if (n == null || n.Map != Map.Def.Id) return;
                double an = JsMath.Atan2(a.Y - n.Y, a.X - n.X) + (GhNextA() - 0.5) * 1.6, r = 1.5 + GhNextA() * 0.7;
                var q = PathFind.NearestFree(Map, new Pt(n.X + JsMath.Cos(an) * r, n.Y + JsMath.Sin(an) * r));
                s.Fx = n.X; s.Fy = n.Y; PcGoJob(a, s, "npc", q);
                return;
            }
            var st = GhQuestStep(g); if (st == null) return;
            // Làm cùng bước với người chơi (G2): có lúc giành vật, thủ lĩnh của người chơi như tranh quái
            s.Grab = PcSameStep(s) && GhNextA() < GhGrabP;
            if (s.Grab && PcStartGrab(a, s)) return;
            if (st.Kind == "reach" || st.Kind == "interact")
            {
                var b = PcStepBase(st); s.Ax = b.X; s.Ay = b.Y;
                PcGoJob(a, s, "dieutra", PcFreeNear(b.X, b.Y, 2.5));
                return;
            }
            string mob = st.Kind == "elite" ? st.Mob ?? st.Near : st.Mob;
            // Bãi của quái bước này gần người chơi nhất (map có nhiều bãi cùng loại quái)
            Camp cp = null; double cd = double.MaxValue;
            if (mob != null) foreach (var x in Map.Camps) { if (x.Mob != mob) continue; double d = Dist(x.X, x.Y, Player.X, Player.Y); if (d < cd) { cd = d; cp = x; } }
            if (cp == null) return;
            s.Ax = cp.X; s.Ay = cp.Y;
            if (Dist(a.X, a.Y, cp.X, cp.Y) > GiangHo.PC_ENGAGE + 3) PcGoJob(a, s, "vao", PcFreeNear(cp.X, cp.Y, cp.R + 1));
        }

        /// <summary>Bắt đầu đi giành vật của người chơi ở bước bot đang làm (G2); false là không có vật nào</summary>
        bool PcStartGrab(Actor a, PcState s)
        {
            var o = PcGrabObj(s); if (o == null) return false;
            s.GrabObj = o; s.Ax = o.X; s.Ay = o.Y;
            if (PcGoJob(a, s, "gianh", new Pt(o.X, o.Y))) return true;
            s.GrabObj = null; return false;
        }

        /// <summary>Chỗ của bước tới nơi, điều tra (như PlaceObj của nhiệm vụ người chơi): chỗ đứng có tên trong thành, hang boss, cạnh NPC, bãi `near`, cổng vào</summary>
        Pt PcStepBase(QuestStep st)
        {
            var m = Map;
            if (m.Def.Town == true && !string.IsNullOrEmpty(st.Near)) { var sp = Towns.Of(m.Def.Id)?.Spot(st.Near); if (sp != null) return sp; }
            if (st.Near == "boss" && m.Boss != null) return m.Boss;
            if (!string.IsNullOrEmpty(st.Near) && World.Npc(st.Near) is NpcDef nn && nn.Map == m.Def.Id) return new Pt(nn.X, nn.Y);
            if (!string.IsNullOrEmpty(st.Near)) { var cp = m.Camps.Find(x => x.Mob == st.Near); if (cp != null) return new Pt(cp.X, cp.Y); }
            return m.Entry;
        }

        /// <summary>Tâm vòng tụ tập: điểm vào thành, hay trước mặt NPC mốc 2,6 ô về phía điểm vào thành (vòng không đè lên NPC)</summary>
        Pt PcMeetCenter(GhMeet m)
        {
            var e = Map.Entry;
            if (m.Key == "entry") return PathFind.NearestFree(Map, new Pt(e.X + 1.5, e.Y + 1.5));
            var n = World.Npc(m.Key); if (n == null || n.Map != Map.Def.Id) return null;
            double dx = e.X - n.X, dy = e.Y - n.Y, d = Math.Sqrt(dx * dx + dy * dy);
            if (d < 1e-6) { dx = 1; dy = 0; d = 1; }
            return PathFind.NearestFree(Map, new Pt(n.X + dx / d * 2.6, n.Y + dy / d * 2.6));
        }

        /// <summary>
        /// Mỗi nhịp, sau phần đánh nhau và thu cây: chạy kịch bản của việc. true là kịch bản đã lo nhịp này; false là để phần đi dạo, đánh quái cũ
        /// lo (việc đánh quái, hay ở map ngoài đang bị quái đánh thì đánh trả rồi làm tiếp)
        /// </summary>
        bool PcScript(Actor a, PcState s, double dt)
        {
            var g = s.G;
            if (s.G.Stall || WbHolds(g)) return false;
            if (PcJobStale(g, s)) PcJobBuild(a, s);
            bool think = PcThink(s), town = Map.Def.Town == true;
            if (s.EmoteT > 0 && (s.EmoteT -= dt) <= 0) s.Emote = null;
            if (!town && s.Job != null && s.Job != "treo") { if ((think || Tr(a.Flash)) && (s.Hunted = Tr(a.Flash) || PcHunted(a))) s.ScanAt = 0; if (s.Hunted) return false; }
            // Bot đã quyết giành mà vật của người chơi mới hiện (người chơi vừa tới, vật vừa hiện lại): đi giành
            if (think && s.Grab && s.GrabObj == null && g.Act == "nhiemvu" && (s.Job == null || s.Job == "dieutra") && PcStartGrab(a, s)) return true;
            switch (s.Job)
            {
                case "gianh": return PcGrabTick(a, s, dt, think);
                case "vao": if (PcMove(a, s, dt, think)) return true; s.Job = null; return false;
                case "npc": return PcAtNpc(a, s, dt, think);
                case "dieutra": return PcLook(a, s, dt, think);
                case "cay": return PcTend(a, s, dt, think);
                case "treo": return town && PcSitDown(a, s, dt, think);
                case "tutap": return PcMeetTick(a, s, dt, think);
                case "didung": return PcCross(a, s, dt, think);
            }
            // Dạo thành: tới gần người chơi lần đầu có lúc vẫy tay chào
            if (town && think && !s.Waved && a.State == "idle" && Dist(a.X, a.Y, Player.X, Player.Y) < GiangHo.CHAO_R)
            {
                s.Waved = true;
                if (GhNextA() < GiangHo.CHAO_P) PcEmote(a, s, CLIP_VAY, 2.2, Player.X, Player.Y);
            }
            return false;
        }

        /// <summary>Có quái nào đang đánh bot này không</summary>
        bool PcHunted(Actor a)
        {
            foreach (var m in Mobs) if (m.Hp > 0 && m.Target == a.Id && m.Kind != "pc") return true;
            return false;
        }

        bool NearMe(Actor a, double r) => Dist(a.X, a.Y, Player.X, Player.Y) < r;

        /// <summary>Đứng ở NPC: tới nơi thì quay mặt vào NPC, nói chuyện NPC_STAY_MIN..MAX giây (có lúc than trên kênh Lân cận), rồi đứng chờ</summary>
        bool PcAtNpc(Actor a, PcState s, double dt, bool think)
        {
            if (PcMove(a, s, dt, think)) return true;
            if (!s.Arrive)
            {
                s.Arrive = true; s.JobT = GiangHo.NPC_STAY_MIN + GhNextA() * (GiangHo.NPC_STAY_MAX - GiangHo.NPC_STAY_MIN);
                a.Dir = JsMath.Atan2(s.Fy - a.Y, s.Fx - a.X); s.Talk = true;
                if (GhChatK > 0 && GhNextA() < 0.15 && NearMe(a, GiangHo.LN_R)) GhSay(s.G, "ln", "nv_lam", 1 + GhNextA() * 3);
            }
            // Nói chuyện xong thì sang bước sau sớm (đi tới NPC kế, ra bãi): bot hiện thân làm việc theo đúng nhịp người thật, không đứng chờ hết giờ
            if (s.JobT > 0 && (s.JobT -= dt) <= 0) { s.Talk = false; PcQuestHurry(s); }
            return true;
        }

        /// <summary>Bot hiện thân xong việc ở bước nhiệm vụ đang làm (nói chuyện xong, điều tra đủ chỗ): giai đoạn ở tầng thế giới còn tối đa vài giây</summary>
        void PcQuestHurry(PcState s)
        {
            var q = s.G.Q; if (s.G.Act != "nhiemvu" || q == null || q != s.KQ || q.Step != s.KStep) return;
            q.T = Math.Min(q.T, 1 + GhNextA() * 4);
        }

        /// <summary>Điều tra: tới chỗ thì làm động tác tìm kiếm LOOK_STAY_MIN..MAX giây, rồi sang một chỗ khác quanh mốc của bước</summary>
        bool PcLook(Actor a, PcState s, double dt, bool think)
        {
            if (PcMove(a, s, dt, think)) return true;
            if (!s.Arrive)
            {
                s.Arrive = true; s.JobT = GiangHo.LOOK_STAY_MIN + GhNextA() * (GiangHo.LOOK_STAY_MAX - GiangHo.LOOK_STAY_MIN);
                PcEmote(a, s, CLIP_HAI, s.JobT, s.Ax, s.Ay);
                if (GhChatK > 0 && GhNextA() < 0.08 && NearMe(a, GiangHo.LN_R)) GhSay(s.G, "ln", "nv_lam", 1 + GhNextA() * 3);
                return true;
            }
            s.JobT -= dt;
            if (s.JobT <= 0 && think)
            {
                // Điều tra đủ vài chỗ thì sang bước sau sớm như người thật
                s.Emote = null; if (++s.Looks >= 3) PcQuestHurry(s);
                if (!PcGoJob(a, s, "dieutra", PcFreeNear(s.Ax, s.Ay, 3))) { s.Job = "dieutra"; s.Arrive = false; s.Gx = a.X; s.Gy = a.Y; }
            }
            return true;
        }

        /// <summary>
        /// Trồng cây: tới chỗ thì trồng (PcPlant, giữ trần TREE_MAX cây mỗi thành); không trồng được thì chăm cây cũ của mình, không có thì thôi
        /// (dạo thành như cũ). Đứng cạnh cây quay mặt vào cây, mỗi CAY_CARE_MIN..MAX giây làm động tác chăm một lúc; chín thì GhTreeTick cho ra thu
        /// </summary>
        bool PcTend(Actor a, PcState s, double dt, bool think)
        {
            if (PcMove(a, s, dt, think)) return true;
            var t = s.Care; string here = Map.Def.Id;
            if (t != null && (t.P.Done > 0 || t.P.Map != here)) { t = s.Care = null; s.Arrive = false; }
            if (t == null)
            {
                if (!think) return true;
                int n0 = GhTrees.Count;
                if (PcPlant(a, s) && GhTrees.Count > n0) t = GhTrees[GhTrees.Count - 1];
                else t = GhTrees.Find(x => x.Owner == s.G.Def.Id && x.P.Done == 0 && x.P.Map == here);
                // Chỗ này không trồng được (sát NPC, cây khác, người chơi): thử chỗ khác vài lần rồi mới thôi
                if (t == null && ++s.Looks < 4 && PcGoJob(a, s, "cay", PcFreeNear(s.Ax, s.Ay, GiangHo.CAY_R))) return true;
                if (t == null) { s.Job = null; return false; }
                s.Care = t;
                if (Dist(a.X, a.Y, t.P.X, t.P.Y) > 1.8) { PcGoJob(a, s, "cay", PcFreeNear(t.P.X, t.P.Y, 1.2)); return true; }
                s.JobT = 2 + GhNextA() * 4; a.Dir = JsMath.Atan2(t.P.Y - a.Y, t.P.X - a.X);
                return true;
            }
            s.JobT -= dt;
            if (s.JobT <= 0 && think)
            {
                PcEmote(a, s, CLIP_HAI, 3 + GhNextA() * 3, t.P.X, t.P.Y);
                s.JobT = GiangHo.CAY_CARE_MIN + GhNextA() * (GiangHo.CAY_CARE_MAX - GiangHo.CAY_CARE_MIN);
                if (GhChatK > 0 && GhNextA() < 0.15 && NearMe(a, GiangHo.LN_R)) GhSay(s.G, "ln", "cay_cham", 0.5 + GhNextA());
            }
            return true;
        }

        /// <summary>Treo máy trong thành: tới chỗ thì ngồi yên suốt lượt treo</summary>
        bool PcSitDown(Actor a, PcState s, double dt, bool think)
        {
            if (PcMove(a, s, dt, think)) return true;
            if (!s.Arrive)
            {
                s.Arrive = true; s.Sit = true;
                if (GhChatK > 0 && GhNextA() < 0.1 && NearMe(a, GiangHo.LN_R)) GhSay(s.G, "ln", "treo", 1 + GhNextA() * 2);
            }
            return true;
        }

        /// <summary>Tụ tập: tới ô của mình trong vòng thì quay vào giữa, có lúc chắp tay, vẫy tay; cả hội nói một câu Lân cận mỗi TUTAP_TALK_MIN..MAX giây</summary>
        bool PcMeetTick(Actor a, PcState s, double dt, bool think)
        {
            if (PcMove(a, s, dt, think)) return true;
            if (!s.Arrive)
            {
                s.Arrive = true; a.Dir = JsMath.Atan2(s.Fy - a.Y, s.Fx - a.X);
                if (GhNextA() < 0.3) PcEmote(a, s, GhNextA() < 0.5 ? CLIP_VAI : CLIP_VAY, 2, s.Fx, s.Fy);
            }
            var m = s.G.Meet;
            if (think && m != null && ghClock >= m.TalkAt)
            {
                m.TalkAt = ghClock + GiangHo.TUTAP_TALK_MIN + GhNextA() * (GiangHo.TUTAP_TALK_MAX - GiangHo.TUTAP_TALK_MIN);
                int here = 0; foreach (var x in m.Who) { var o = PcOfBot(x); if (o != null && pcs[o.Id].Arrive) here++; }
                if (GhChatK > 0 && here >= 2 && NearMe(a, GiangHo.LN_R + 4)) GhSay(s.G, "ln", "tutap", 0.3 + GhNextA());
            }
            return true;
        }

        /// <summary>Đi đường: đi tới lối ra đã chọn, tới nơi thì sang map bên kia (biến khỏi map này)</summary>
        bool PcCross(Actor a, PcState s, double dt, bool think)
        {
            if (PcMove(a, s, dt, think)) return true;
            GhTripDone(s.G, s.G.To); PcRemove(a, s);
            return true;
        }
    }
}
