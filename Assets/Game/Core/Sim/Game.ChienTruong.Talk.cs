// Kênh chiến trường Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C4, chủ dự án giao 28/12/2026): mỗi phe một bot chỉ huy hô lệnh
// theo diễn biến thật của trận (khai chiến, giữ hay lấy lại thôn giữa, đẩy lên, bị đè, rút, dồn kẻ đang liên trảm, cuối trận), bot hai phe
// cà khịa nhau khi có chuyện (liên trảm, hạ người chơi, chỉ huy gục, chiếm hay mất thôn giữa, sắp hết giờ, hết trận), cùng thông báo hệ
// thống và lời NPC chép đúng script server. Lệnh của chỉ huy phe người chơi đi kênh phe, chỉ huy phe địch chỉ hô to trên kênh chung như
// server có kênh riêng mỗi phe (Data/ChienTruongTalk.cs). Chỉ đọc state trận, ngẫu nhiên bằng Rng riêng (bft.R) nên chuỗi ngẫu nhiên của
// trận không đổi; có trần tần suất cho màn hình điện thoại. Bật theo giang hồ (GhOn, tần suất GhChatK) nên sim và test để tắt, test bật
// riêng bằng BfTalkOn. Chỉ trận Nhạn Môn Quan, không chạy ở Thiên Môn Trận hay lôi đài nhiều người.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một câu đã gửi trên kênh chiến trường, để test soi (chỉ ghi khi Game.BfTalkTraceOn). At: giây của bộ đếm kênh; Chan: CH_ALL, CH_SIDE;
    /// Who: tên người nói (null là thông báo hệ thống); Mine: người nói thuộc phe người chơi; Cmd: người nói là chỉ huy; Kind: "he" hệ thống,
    /// "npc" lời NPC, "lenh" lệnh chỉ huy, "ho" chỉ huy phe địch hô to, "cuu" kêu cứu, "khia" cà khịa; Key: loại câu; Force: câu hết trận, không
    /// tính trần
    /// </summary>
    public sealed class BfTalkRow
    {
        public double At; public string Chan, Who, Kind, Key, Text; public bool Bot, Mine, Cmd, Force;
    }

    public partial class Game
    {
        /// <summary>Bật kênh chiến trường: null theo giang hồ (GhOn, tần suất theo GhChatK), true bật với tần suất mặc định, false tắt</summary>
        public bool? BfTalkOn;
        /// <summary>Nhân xác suất bot nói (test dồn câu để soi trần); trần tần suất không đổi theo số này</summary>
        public double BfTalkRate = 1;
        /// <summary>Ghi mọi câu của kênh chiến trường vào BfTalkTrace (test bật)</summary>
        public bool BfTalkTraceOn;
        public readonly List<BfTalkRow> BfTalkTrace = new List<BfTalkRow>();
        /// <summary>Số câu của bot đã bị bỏ vì trần tần suất</summary>
        public int BfTalkDropped { get; private set; }

        /// <summary>Một người nói được: bot chiến trường có hồ sơ giang hồ, phe, lần nói cuối</summary>
        sealed class BfSpeaker { public Actor A; public GhDef D; public bool Mine; public double Last = -1e9; }
        /// <summary>Một câu chờ gửi: tới giờ Due, kênh, loại, người nói; Force là câu hết trận (không tính trần)</summary>
        sealed class BfLine { public double Due; public string Chan, Kind, Key, Text; public BfSpeaker Who; public bool Force; }
        sealed class BfTalkState
        {
            public Rng R; public double T, TickT, LastBot = -1e9, ScoreT, CallAt = -1e9, MidAt, CmdLastMine = -1e9, CmdLastFoe = -1e9;
            public readonly List<BfSpeaker> People = new List<BfSpeaker>();
            public BfSpeaker CmdMine, CmdFoe;
            public readonly Dictionary<string, double> OrderAt = new Dictionary<string, double>();
            public readonly Queue<double> Sent = new Queue<double>(), SentKhia = new Queue<double>();
            public double CmdDownMine = -1e9, CmdDownFoe = -1e9;
            public readonly List<BfLine> Q = new List<BfLine>();
            public readonly Queue<string> Recent = new Queue<string>();
            /// <summary>Số thứ tự lệnh chỉ huy đã hô của phe ta [0], phe địch [1]; bậc tướng, chủ hỏa pháo, tướng còn sống đã thấy (cà khịa mục tiêu trận)</summary>
            public readonly int[] Seq = new int[2], StageSeen = new int[2];
            public readonly string[] CannonSeen = new string[3]; public bool CannonInit;
            public readonly Dictionary<double, bool> GenAlive = new Dictionary<double, bool>();
            public int Mid, MidNew;
            public bool Guard, Half, Started, Last, Ranked;
            public readonly Dictionary<double, string> Bub = new Dictionary<double, string>();
            public readonly Dictionary<double, double> BubT = new Dictionary<double, double>();
        }
        BfTalkState bft;

        bool BfTalkLive => Bf != null && Bf.Tmt == null && Bf.Qhc == null && (BfTalkOn ?? GhOn);
        /// <summary>Hệ số tần suất: bật riêng thì 1, theo giang hồ thì theo cài đặt chat của người chơi</summary>
        double BfTalkK => BfTalkOn == true ? 1 : Math.Max(0, GhChatK);
        /// <summary>Trần câu của bot trong 60 giây (khia: trần riêng của cà khịa, để luôn chừa chỗ cho lệnh, kêu cứu), thu nhỏ theo cài đặt chat</summary>
        int BfTalkCap(bool khia)
        {
            int cap = khia ? ChienTruongTalk.KHIA_CAP : ChienTruongTalk.CAP_MIN; double k = BfTalkK;
            return k >= 1 ? cap : Math.Max(1, (int)Math.Ceiling(cap * k));
        }
        bool BfP(BfTalkState s, double p) => s.R.Next() < Math.Min(1, p * BfTalkRate * BfTalkK);

        /// <summary>Câu vừa nói của người a trong trận (bong bóng trên đầu); null nếu không có</summary>
        public string BfBubble(Actor a) => bft != null && a != null && bft.BubT.TryGetValue(a.Id, out var t) && t > bft.T && bft.Bub.TryGetValue(a.Id, out var b) ? b : null;

        static Dictionary<string, GhDef> bfGhIdx;
        static GhDef BfGhDef(string id)
        {
            if (bfGhIdx == null) { var m = new Dictionary<string, GhDef>(); foreach (var d in GiangHo.ALL) m[d.Id] = d; bfGhIdx = m; }
            return id != null && bfGhIdx.TryGetValue(id, out var r) ? r : null;
        }

        /// <summary>Dựng kênh khi trận bắt đầu chạy: danh sách người nói hai phe, chỉ huy mỗi phe (hiếu chiến, chăm cày, cấp cao nhất; không chọn người treo máy)</summary>
        void BfTalkInit()
        {
            var s = bft = new BfTalkState { R = new Rng(0x7c4c + Math.Floor(C.Clock * 20) % 1e7 + nid) };
            foreach (var a in Allies) BfTalkAdd(s, a, true);
            foreach (var a in bfFoes) BfTalkAdd(s, a, false);
            s.CmdMine = BfTalkBoss(s, true); s.CmdFoe = BfTalkBoss(s, false);
        }
        void BfTalkAdd(BfTalkState s, Actor a, bool mine)
        {
            if (!ally.TryGetValue(a.Id, out var st) || st.BfBuff || st.Def?.Id == null || !st.Def.Id.StartsWith("ct_", StringComparison.Ordinal)) return;
            var d = BfGhDef(st.Def.Id.Substring(3)); if (d == null) return;
            s.People.Add(new BfSpeaker { A = a, D = d, Mine = mine });
        }
        static BfSpeaker BfTalkBoss(BfTalkState s, bool mine)
        {
            BfSpeaker best = null; double bs = double.MinValue;
            foreach (var p in s.People)
            {
                if (p.Mine != mine) continue;
                double sc = p.D.War * 0.6 + p.D.Grind * 0.4 + p.A.Lvl / 100 - (p.D.Kind == 3 ? 1 : 0);
                if (sc > bs) { bs = sc; best = p; }
            }
            return best;
        }
        static BfSpeaker BfSpk(BfTalkState s, double id) { foreach (var p in s.People) if (p.A.Id == id) return p; return null; }

        /// <summary>Một bot của phe để cà khịa: hay nói (hài hước, cay cú, hiếu chiến) thì dễ được chọn, vừa nói thì ít, người treo máy rất ít</summary>
        BfSpeaker BfTalkWho(BfTalkState s, bool mine, BfSpeaker not = null, Func<BfSpeaker, bool> where = null)
        {
            double w(BfSpeaker p) => p.Mine != mine || p == not || (where != null && !where(p)) ? 0
                : (0.3 + p.D.Fun + 0.8 * p.D.Salty + 0.5 * p.D.War) * (s.T - p.Last < 20 ? 0.3 : 1) * (p.D.Kind == 3 ? 0.15 : 1);
            double sum = 0; foreach (var p in s.People) sum += w(p);
            if (sum <= 0) return null;
            double x = s.R.Next() * sum; BfSpeaker last = null;
            foreach (var p in s.People) { double v = w(p); if (v <= 0) continue; last = p; x -= v; if (x <= 0) return p; }
            return last;
        }

        /// <summary>Mỗi nhịp trận (Game.ChienTruong.cs TickBattle): gửi câu tới giờ, mỗi TICK giây soi state trận để hô và cà khịa</summary>
        void BfTalkTick(double dt)
        {
            if (!BfTalkLive) return;
            if (bft == null) BfTalkInit();
            var s = bft; s.T += dt;
            BfTalkSend(s);
            s.TickT += dt; if (s.TickT < ChienTruongTalk.TICK) return; s.TickT = 0;
            if (Bf.Phase == "ready") BfTalkReady(s); else BfTalkFight(s);
        }

        /// <summary>Lúc chuẩn bị: Binh sĩ gác cổng nói (soldier_npc.lua), giữa giờ thông báo số người (timer.lua), chỉ huy dặn dò</summary>
        void BfTalkReady(BfTalkState s)
        {
            if (!s.Guard && Bf.T >= 3) { s.Guard = true; BfNpcSay(s, ChienTruongTalk.NPC_GUARD, ChienTruongTalk.NPC_GUARD_SAY); }
            if (!s.Half && Bf.T >= BfReadyT / 2)
            {
                s.Half = true;
                int mineN = Allies.Count + 1, foeN = bfFoes.Count; bool tong = Bf.Side != Points.SIDE_LIEU;
                BfSys(s, "he", ChienTruongTalk.SYS_READY.Replace("{t}", Js.Grp(Math.Ceiling(BfReadyT - Bf.T)) + " giây")
                    .Replace("{a}", (tong ? mineN : foeN).ToString()).Replace("{b}", (tong ? foeN : mineN).ToString()));
                BfOrder(s, true, "chuan_bi", null, 0, 1.5, true);
            }
        }

        void BfTalkFight(BfTalkState s)
        {
            if (!s.Started)
            {
                s.Started = true;
                BfSys(s, "he", ChienTruongTalk.SYS_START);
                BfNpcSay(s, Bf.Side == Points.SIDE_LIEU ? ChienTruongTalk.MARSHAL_LIEU : ChienTruongTalk.MARSHAL_TONG, ChienTruongTalk.MARSHAL_SAY);
                BfOrder(s, true, "khai", null, 0, 2, true); BfOrder(s, false, "khai", null, 0, 4, true);
                return;
            }
            s.ScoreT += ChienTruongTalk.TICK;
            if (s.ScoreT >= ChienTruongTalk.SCORE_EVERY) { s.ScoreT = 0; BfSys(s, "he", BfScoreText(ChienTruongTalk.SYS_SCORE)); }
            if (!s.Ranked && Bf.T >= ChienTruongTalk.RANK_AT) { s.Ranked = true; BfTalkRank(s); }
            BfTalkMid(s); BfTalkCmd(s); BfTalkObj(s); BfTalkClock(s);
        }

        /// <summary>Thay {a} {b} bằng điểm công cộng phe Tống, phe Liêu</summary>
        string BfScoreText(string tpl)
        {
            bool tong = Bf.Side != Points.SIDE_LIEU;
            return tpl.Replace("{a}", Js.Grp(tong ? Bf.PubMine : Bf.PubTheirs)).Replace("{b}", Js.Grp(tong ? Bf.PubTheirs : Bf.PubMine));
        }

        /// <summary>Bảng điểm cá nhân RANK_N người đầu cả hai phe (BT_ShowBattleRank)</summary>
        void BfTalkRank(BfTalkState s)
        {
            var list = new List<(string name, string side, double pts)> { (Player.Name, Bf.Side, Bf.Pts) };
            foreach (var p in s.People) if (Bf.BotPts.TryGetValue(p.A.Id, out var v)) list.Add((p.A.Name, p.Mine ? Bf.Side : Bf.Foe, v));
            list.Sort((x, y) => x.pts != y.pts ? y.pts.CompareTo(x.pts) : string.CompareOrdinal(x.name, y.name));
            if (list.Count == 0 || !(list[0].pts > 0)) return;
            var parts = new List<string>();
            for (int i = 0; i < list.Count && i < ChienTruongTalk.RANK_N; i++) parts.Add($"thứ {i + 1}: ({Points.SideName(list[i].side)}) {list[i].name} {Js.Grp(list[i].pts)} điểm");
            BfSys(s, "he", ChienTruongTalk.SYS_RANK.Replace("{n}", parts.Count.ToString()).Replace("{list}", string.Join(", ", parts)));
        }

        /// <summary>Thôn giữa đổi chủ (giữ trạng thái mới HOLD_STABLE giây): chỉ huy hô, hai phe cà khịa; bị đông hơn ở thôn giữa thì kêu cứu</summary>
        void BfTalkMid(BfTalkState s)
        {
            int m = BfMidState(out int ours, out int theirs);
            if (m != s.MidNew) { s.MidNew = m; s.MidAt = s.T; }
            if (s.MidNew != s.Mid && s.T - s.MidAt >= ChienTruongTalk.HOLD_STABLE)
            {
                int was = s.Mid; s.Mid = s.MidNew;
                if (s.Mid == 1 || s.Mid == 2)
                {
                    bool ourMid = s.Mid == 1;
                    BfOrder(s, true, ourMid ? "giu" : "lay_lai", null, 0, 1.5, false);
                    BfOrder(s, false, ourMid ? "lay_lai" : "giu", null, 0, 3, false);
                    // Phe vừa chiếm chọc, phe vừa mất (từ chỗ đang giữ) chống chế
                    var w = BfTalkWho(s, ourMid);
                    if (w != null && BfP(s, ChienTruongTalk.P_MID))
                    {
                        BfKhia(s, w, "chiem_thon", null, 0, 2);
                        var l = (was == 1 || was == 2) ? BfTalkWho(s, !ourMid) : null;
                        if (l != null && BfP(s, ChienTruongTalk.P_REPLY)) BfKhia(s, l, "mat_thon", null, 0, 5);
                    }
                }
            }
            // Kêu cứu trên kênh phe: phe mình còn người ở thôn giữa nhưng phe kia đông hơn rõ
            if (m == 3 && ours > 0 && theirs >= ours + ChienTruongTalk.CALL_DIFF && s.T - s.CallAt >= ChienTruongTalk.ORDER_CD)
            {
                s.CallAt = s.T;
                var mid = ChienTruong.MID;
                var w = BfTalkWho(s, true, s.CmdMine, p => p.A.Hp > 0 && Dist(p.A.X, p.A.Y, mid.X, mid.Y) < BfAi.HOLD_R);
                // Chỉ nói số người còn lại khi đã ít (mẫu có {n} bị bỏ khi n là 0)
                if (w != null && BfP(s, ChienTruongTalk.P_CALL)) BfQueue(s, w, ChienTruongTalk.CH_SIDE, "cuu", "cuu", ChienTruongTalk.CALL, null, ours <= ChienTruongTalk.CALL_FEW ? ours : 0, 1, false);
            }
        }

        /// <summary>
        /// Chỉ huy hô lệnh của sim (Game.ChienTruong.Lenh.cs, chủ dự án chốt 28/12/2026: lệnh của chỉ huy là tín hiệu cho cả phe): mỗi lệnh mới của
        /// phe ta hô trên kênh phe, của phe địch có lúc hô to trên kênh chung. Sim đã giãn cách lệnh nên hô ngay, không chờ ORDER_GAP
        /// </summary>
        void BfTalkCmd(BfTalkState s)
        {
            for (int i = 0; i < 2; i++)
            {
                bool mine = i == 0; var c = BfCmdOf(mine); if (c == null || c.Seq == s.Seq[i]) continue;
                s.Seq[i] = c.Seq;
                string key = c.Kind, ten = null; int n = 0; var t = c.Target != 0 ? Actor(c.Target) : null;
                switch (key)
                {
                    case "danh_tuong": ten = t?.Name; break;
                    case "giu_tuong": ten = Actor(c.GuardT)?.Name; break;
                    case "phao": ten = Actor(c.ObjT)?.Name; break;
                    case "don": ten = t?.Name; n = Bf.Series.TryGetValue(c.Target, out var sn) ? sn : 0; break;
                    case "rut": n = c.Down.Count; break;
                    case "day": n = BfOutN(!mine); break;
                    case "cuoi_thua": case "cuoi_thang": case "cuoi_hoa": n = (int)Math.Abs(Math.Round(Bf.PubMine - Bf.PubTheirs)); break;
                }
                BfOrder(s, mine, key, ten, n, 1.5, true);
            }
        }

        /// <summary>Cà khịa mục tiêu trận: tướng một phe ra thì phe kia chọc, tướng gục thì phe kia khoe, hỏa pháo đổi chủ thì phe chiếm khoe</summary>
        void BfTalkObj(BfTalkState s)
        {
            var b = Bf;
            for (int si = 0; si < 2; si++)
            {
                if (b.Stage[si] <= s.StageSeen[si]) continue;
                s.StageSeen[si] = b.Stage[si]; string side = si == 0 ? Points.SIDE_TONG : Points.SIDE_LIEU;
                var w = BfTalkWho(s, side != b.Side); if (w != null && BfP(s, ChienTruongTalk.P_MID)) BfKhia(s, w, "tuong_ra", null, 0, 2);
            }
            for (int i = 0; i < 3; i++)
            {
                string cs = BfCannonSide(i);
                if (!s.CannonInit) { s.CannonSeen[i] = cs; continue; }
                if (cs == s.CannonSeen[i]) continue; s.CannonSeen[i] = cs;
                if (cs == null) continue;
                var w = BfTalkWho(s, cs == b.Side); if (w != null && BfP(s, ChienTruongTalk.P_MID)) BfKhia(s, w, "chiem_phao", null, 0, 1.5);
            }
            s.CannonInit = true;
            foreach (var n in BfNpcs)
            {
                if (n.K.Type < ChienTruongMuc.PIONEER || n.K.Type > ChienTruongMuc.MARSHAL) continue;
                bool alive = n.A.Hp > 0;
                if (s.GenAlive.TryGetValue(n.A.Id, out var was) && was && !alive)
                {
                    var w = BfTalkWho(s, n.Side != b.Side); if (w != null && BfP(s, ChienTruongTalk.P_CMD_DOWN)) BfKhia(s, w, "ha_tuong", n.A.Name, 0, 1.5);
                }
                s.GenAlive[n.A.Id] = alive;
            }
        }
        /// <summary>Số người còn sống của phe đang đứng ngoài vùng hòa bình (mine: phe người chơi)</summary>
        int BfOutN(bool mine)
        {
            int n = 0;
            if (mine) { if (!Dead && !BfSafe(Player)) n++; foreach (var a in Allies) if (a.Hp > 0 && !BfSafe(a)) n++; }
            else foreach (var a in bfFoes) if (a.Hp > 0 && !BfSafe(a)) n++;
            return n;
        }

        /// <summary>Cuối trận: còn LAST giây thì phe đang thắng chọc, phe đang thua chống chế (lệnh ba phút cuối là lệnh của sim, BfTalkCmd)</summary>
        void BfTalkClock(BfTalkState s)
        {
            double left = BattleLeft; int diff = (int)Math.Round(Bf.PubMine - Bf.PubTheirs), ad = Math.Abs(diff);
            if (!s.Last && left <= ChienTruongTalk.LAST)
            {
                s.Last = true; if (diff == 0) return;
                bool lead = diff > 0; var w = BfTalkWho(s, lead);
                if (w == null || !BfP(s, 1)) return;
                BfKhia(s, w, "het_gio_thang", null, ad, 1);
                var l = BfTalkWho(s, !lead);
                if (l != null && BfP(s, ChienTruongTalk.P_REPLY)) BfKhia(s, l, "het_gio_thua", null, 0, 4);
            }
        }

        /// <summary>
        /// Một người vừa gục dưới tay người phe kia (Game.ChienTruong.cs BfDown, sau khi tính liên trảm n của người hạ): người hạ chạm mốc liên
        /// trảm thì khoe, phe kia cay (lệnh dồn kẻ liên trảm là lệnh của sim, BfTalkCmd); bot phe địch hạ người chơi thì chọc; chỉ huy gục thì phe
        /// kia cà khịa. Chỉ đọc
        /// </summary>
        void BfTalkDown(Actor v, double kid, int n)
        {
            var s = bft; if (s == null || !BfTalkLive) return;
            bool byMe = kid == Player.Id; var killer = byMe ? null : BfSpk(s, kid);
            if (Array.IndexOf(ChienTruongTalk.STREAKS, n) >= 0)
            {
                if (byMe)
                {
                    var w = BfTalkWho(s, false);
                    if (w != null && BfP(s, ChienTruongTalk.P_BOAST)) BfKhia(s, w, "me_lien_tram", Player.Name, n, 1.5);
                }
                else if (killer != null)
                {
                    // Mốc đầu (3 mạng) hay gặp nên khoe ít hơn
                    if (BfP(s, n == ChienTruongTalk.STREAKS[0] ? ChienTruongTalk.P_BOAST * 0.6 : ChienTruongTalk.P_BOAST))
                    {
                        BfKhia(s, killer, "lien_tram", null, n, 1);
                        var r = BfTalkWho(s, !killer.Mine, killer);
                        if (r != null && BfP(s, ChienTruongTalk.P_REPLY)) BfKhia(s, r, "lien_tram_cay", killer.A.Name, n, 4);
                    }
                }
            }
            if (v == Player && killer != null && !killer.Mine && BfP(s, ChienTruongTalk.P_TAUNT_ME)) BfKhia(s, killer, "chet_me", Player.Name, 0, 1.2);
            // Chỉ huy gục: phe kia cà khịa, mỗi chỉ huy cách nhau ít nhất CMD_DOWN_CD giây
            var vs = BfSpk(s, v.Id);
            if (vs != null && (vs == s.CmdMine || vs == s.CmdFoe) && s.T - (vs.Mine ? s.CmdDownMine : s.CmdDownFoe) >= ChienTruongTalk.CMD_DOWN_CD)
            {
                if (vs.Mine) s.CmdDownMine = s.T; else s.CmdDownFoe = s.T;
                var w = BfTalkWho(s, !vs.Mine);
                if (w != null && BfP(s, ChienTruongTalk.P_CMD_DOWN)) BfKhia(s, w, "ha_chi_huy", vs.A.Name, 0, 1.5);
            }
        }

        /// <summary>Hết trận (EndBattle, trước khi dọn trận): thông báo của server, bên thắng chọc, bên thua chống chế (không tính trần, gửi ngay)</summary>
        void BfTalkEnd(int r)
        {
            var s = bft; if (s == null || !BfTalkLive) return;
            BfSys(s, "he", ChienTruongTalk.SYS_END);
            BfSys(s, "he", r == 0 ? ChienTruongTalk.SYS_DRAW : (r > 0 ? Bf.Side : Bf.Foe) == Points.SIDE_LIEU ? ChienTruongTalk.SYS_WIN_LIEU : ChienTruongTalk.SYS_WIN_TONG);
            int ad = (int)Math.Abs(Math.Round(Bf.PubMine - Bf.PubTheirs));
            var w = BfTalkWho(s, r >= 0);
            if (w != null && BfP(s, 1)) BfKhiaNow(s, w, r == 0 ? "ket_hoa" : "ket_thang", ad);
            var l = BfTalkWho(s, r < 0, w);
            if (l != null && BfP(s, ChienTruongTalk.P_REPLY)) BfKhiaNow(s, l, r == 0 ? "ket_hoa" : "ket_thua", ad);
        }

        /* ---------------- Ghép và gửi câu ---------------- */

        /// <summary>
        /// Lệnh của chỉ huy một phe: mỗi loại lệnh cách nhau ORDER_CD giây, hai lệnh cách nhau ORDER_GAP giây (urgent bỏ qua khoảng này). Chỉ huy
        /// phe người chơi nói trên kênh phe; chỉ huy phe địch nói trên kênh phe của nó (người chơi không đọc được), có lúc hô to trên kênh chung
        /// </summary>
        void BfOrder(BfTalkState s, bool mine, string key, string ten, int n, double delay, bool urgent)
        {
            var cmd = mine ? s.CmdMine : s.CmdFoe; if (cmd == null) return;
            string ok = (mine ? "m:" : "f:") + key;
            if (s.OrderAt.TryGetValue(ok, out var at) && s.T - at < ChienTruongTalk.ORDER_CD) return;
            if (!urgent && s.T - (mine ? s.CmdLastMine : s.CmdLastFoe) < ChienTruongTalk.ORDER_GAP) return;
            s.OrderAt[ok] = s.T; if (mine) s.CmdLastMine = s.T; else s.CmdLastFoe = s.T;
            if (mine) { if (ChienTruongTalk.ORDER.TryGetValue(key, out var pool) && BfP(s, 1)) BfQueue(s, cmd, ChienTruongTalk.CH_SIDE, "lenh", key, pool, ten, n, delay, true); }
            else if (ChienTruongTalk.SHOUT.TryGetValue(key, out var sp) && BfP(s, ChienTruongTalk.P_SHOUT)) BfQueue(s, cmd, ChienTruongTalk.CH_ALL, "ho", key, sp, ten, n, delay, true);
        }

        void BfKhia(BfTalkState s, BfSpeaker p, string key, string ten, int n, double delay)
        {
            if (ChienTruongTalk.KHIA.TryGetValue(key, out var pool)) BfQueue(s, p, ChienTruongTalk.CH_ALL, "khia", key, pool, ten, n, delay, false);
        }
        void BfKhiaNow(BfTalkState s, BfSpeaker p, string key, int n)
        {
            if (!ChienTruongTalk.KHIA.TryGetValue(key, out var pool)) return;
            var txt = BfCompose(s, p, pool, null, n, false);
            if (txt != null) BfTalkPost(s, new BfLine { Due = s.T, Chan = ChienTruongTalk.CH_ALL, Kind = "khia", Key = key, Text = txt, Who = p, Force = true });
        }

        /// <summary>Ghép câu ngay rồi hẹn gửi sau delay giây cộng thời gian gõ của người nói</summary>
        void BfQueue(BfTalkState s, BfSpeaker p, string chan, string kind, string key, string[] pool, string ten, int n, double delay, bool order)
        {
            var txt = BfCompose(s, p, pool, ten, n, order); if (txt == null) return;
            double type = Math.Min(6, txt.Length / Math.Max(4, p.D.Cps));
            s.Q.Add(new BfLine { Due = s.T + delay + type, Chan = chan, Kind = kind, Key = key, Text = txt, Who = p });
        }

        /// <summary>
        /// Ghép câu: mẫu chưa dùng gần đây, chọn nhánh, điền chỗ trống; bot cay cú có thể chửi thề viết tắt đầu câu cà khịa, bot hài hước thêm
        /// đuôi cười; kiểu gõ theo hồ sơ (lệnh không gõ vừa không dấu vừa viết tắt); câu chứa từ cấm thì thử mẫu khác. null nếu không ghép được
        /// </summary>
        string BfCompose(BfTalkState s, BfSpeaker p, string[] pool, string ten, int n, bool order)
        {
            string phe = Points.SideName(p.Mine ? Bf.Side : Bf.Foe), phe2 = Points.SideName(p.Mine ? Bf.Foe : Bf.Side);
            // Tên người được nói tới giữ nguyên chữ hoa, dấu: điền ký tự giữ chỗ, áp kiểu gõ xong mới thay bằng tên
            const string NAME = "\u00a7";
            string val(string k) => k == "ten" ? (ten == null ? null : NAME) : k == "n" ? (n > 0 ? n.ToString() : null) : k == "phe" ? phe : k == "phe2" ? phe2 : null;
            for (int tries = 0; tries < 6; tries++)
            {
                var tpl = pool[(int)(s.R.Next() * pool.Length)];
                if (tries < 5 && s.Recent.Contains(tpl)) continue;
                var txt = GiangHoTalk.Fill(GiangHoTalk.Expand(tpl, s.R.Next), val); if (txt == null) continue;
                if (!order && p.D.Salty >= ChienTruongTalk.SALTY_AT && s.R.Next() < ChienTruongTalk.P_SWEAR)
                    txt = GiangHoTalk.SWEAR_PRE[(int)(s.R.Next() * GiangHoTalk.SWEAR_PRE.Length)] + " " + (txt.StartsWith(NAME, StringComparison.Ordinal) ? txt : char.ToLowerInvariant(txt[0]) + txt.Substring(1));
                if (p.D.Fun >= ChienTruongTalk.FUN_AT && !txt.EndsWith(")", StringComparison.Ordinal) && s.R.Next() < ChienTruongTalk.P_TAIL)
                    txt += " " + GiangHoTalk.TAIL[(int)(s.R.Next() * GiangHoTalk.TAIL.Length)];
                txt = GiangHoTalk.Style(txt, order ? Math.Min(p.D.Type, 2) : p.D.Type, s.R.Next);
                if (ten != null) txt = txt.Replace(NAME, ten);
                if (!GiangHoTalk.Clean(txt)) continue;
                s.Recent.Enqueue(tpl); while (s.Recent.Count > 16) s.Recent.Dequeue();
                return txt;
            }
            return null;
        }

        /// <summary>
        /// Gửi câu tới giờ: trong 60 giây đã đủ trần mọi câu của bot, hay đủ trần riêng của cà khịa, thì bỏ; chưa đủ GAP giây từ câu trước thì chờ,
        /// chờ quá WAIT_MAX giây thì bỏ
        /// </summary>
        void BfTalkSend(BfTalkState s)
        {
            for (int i = 0; i < s.Q.Count;)
            {
                var m = s.Q[i];
                if (m.Due > s.T) { i++; continue; }
                while (s.Sent.Count > 0 && s.Sent.Peek() <= s.T - 60) s.Sent.Dequeue();
                while (s.SentKhia.Count > 0 && s.SentKhia.Peek() <= s.T - 60) s.SentKhia.Dequeue();
                bool khia = m.Kind == "khia";
                if (s.Sent.Count >= BfTalkCap(false) || (khia && s.SentKhia.Count >= BfTalkCap(true))) { s.Q.RemoveAt(i); BfTalkDropped++; continue; }
                if (s.T - s.LastBot < ChienTruongTalk.GAP) { if (s.T - m.Due > ChienTruongTalk.WAIT_MAX) { s.Q.RemoveAt(i); BfTalkDropped++; } else i++; continue; }
                s.Q.RemoveAt(i); BfTalkPost(s, m);
            }
        }

        void BfTalkPost(BfTalkState s, BfLine m)
        {
            var p = m.Who; bool cmd = p == s.CmdMine || p == s.CmdFoe;
            Log(p.A.Name + (cmd ? ChienTruongTalk.CMD_TAG : "") + ": " + m.Text, m.Chan);
            p.Last = s.T;
            if (!m.Force) { s.Sent.Enqueue(s.T); if (m.Kind == "khia") s.SentKhia.Enqueue(s.T); s.LastBot = s.T; }
            s.Bub[p.A.Id] = m.Text; s.BubT[p.A.Id] = s.T + ChienTruongTalk.BUBBLE_S + m.Text.Length * ChienTruongTalk.BUBBLE_PER_CHAR;
            if (BfTalkTraceOn) BfTalkTrace.Add(new BfTalkRow { At = s.T, Chan = m.Chan, Who = p.A.Name, Kind = m.Kind, Key = m.Key, Text = m.Text, Bot = true, Mine = p.Mine, Cmd = cmd, Force = m.Force });
        }

        /// <summary>Thông báo hệ thống của server trên kênh chung (không tên người nói, không tính trần)</summary>
        void BfSys(BfTalkState s, string kind, string text)
        {
            Log(text, ChienTruongTalk.CH_ALL);
            if (BfTalkTraceOn) BfTalkTrace.Add(new BfTalkRow { At = s.T, Chan = ChienTruongTalk.CH_ALL, Kind = kind, Key = kind, Text = text });
        }
        /// <summary>Lời NPC của phe người chơi trên kênh phe (không tính trần)</summary>
        void BfNpcSay(BfTalkState s, string name, string text)
        {
            Log(name + ": " + text, ChienTruongTalk.CH_SIDE);
            if (BfTalkTraceOn) BfTalkTrace.Add(new BfTalkRow { At = s.T, Chan = ChienTruongTalk.CH_SIDE, Who = name, Kind = "npc", Key = "npc", Text = text, Mine = true });
        }
    }
}
