// Hội thoại giang hồ có mạch (docs/thiet-ke/giang-ho-hoi-thoai.md mục 5, chủ dự án giao 26/12/2026): mỗi kênh giữ một chủ đề đang nói,
// câu tự nói hay nói tiếp chủ đề đó, lời đáp lấy câu cùng chủ đề và đúng lượt đáp (hỏi thì đáp, kể thì phụ họa hay cà khịa, bị chọc thì
// cãi), quan hệ phái của hai người đổi giọng (thù thì chọc phái, thân thì khen, có người bênh), cảnh dựng sẵn nhiều lượt chen giữa câu lẻ,
// sự kiện thật của người chơi và bot gắn chủ đề. Dữ liệu ở Data/GiangHoThoai.cs, GiangHoThoaiGen.cs. Chỉ chạy khi GhOn; ngẫu nhiên bằng
// ghRng của giang hồ nên chuỗi ngẫu nhiên chiến đấu và mốc sim không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một câu đã gửi của hội thoại giang hồ, để test soi (chỉ ghi khi Game.GhTraceOn). Parent: Idx của câu được đáp (-1 là câu mở); Bot: id
    /// bot nói (null là thông báo hệ thống); Kind: nguồn câu (chude, phai, cap, tinh, canh, benh, cu); LineTinh: các tính cách câu mẫu dành
    /// cho (null là câu chung); Spont: câu tự nói mở chuyện; Choc: câu chọc phái người được đáp
    /// </summary>
    public sealed class GhTraceRow
    {
        public int Idx, Parent = -1; public double At;
        public string Chan, Bot, Tinh, Sect, Branch, Topic, Act, Kind, LineTinh, Scene, To, Text; public bool Spont, Choc;
    }

    public partial class Game
    {
        /// <summary>Ghi mọi câu hội thoại vào GhTrace (test bật)</summary>
        public bool GhTraceOn;
        public readonly List<GhTraceRow> GhTrace = new List<GhTraceRow>();

        /// <summary>Mạch của một kênh: chủ đề đang nói, sống tới lúc nào (đồng hồ giang hồ), ai nói câu cuối</summary>
        sealed class GhThread { public string Topic; public double Until; public GhLive Last; }
        readonly Dictionary<string, GhThread> ghThreads = new Dictionary<string, GhThread>();
        /// <summary>Giờ gửi các câu của bot theo kênh (đếm trần mỗi phút)</summary>
        readonly Dictionary<string, Queue<double>> ghSent = new Dictionary<string, Queue<double>>();
        /// <summary>Cảnh đang diễn: người đóng, giờ xong</summary>
        sealed class GhSceneRun { public GhCanh Def; public double End; public readonly List<GhLive> Cast = new List<GhLive>(); }
        GhSceneRun ghScene;
        readonly Queue<string> ghSceneRecent = new Queue<string>();
        /// <summary>Giá trị chỗ trống đặt tạm khi ghép câu của cảnh, của sự kiện (tên vai, {ai}, {boss})</summary>
        Dictionary<string, string> ghCtx;
        /// <summary>Đang đáp người chơi: {ten}, {goi}, {phai2}, {biet} lấy theo người chơi</summary>
        bool ghToMe;
        /// <summary>Trong một lần ghép câu: người được nói tới bốc ngẫu nhiên ({ten} khi không đáp ai), phái bốc ngẫu nhiên ({phai2})</summary>
        GhLive ghTenPick; string ghSect2Pick;
        /// <summary>Mạch kênh đang giữ chủ đề của một sự kiện tới lúc này (câu chủ đề khác không đổi được mạch)</summary>
        readonly Dictionary<string, double> ghHold = new Dictionary<string, double>();
        const double EVENT_HOLD = 60;
        /// <summary>Mẫu câu vừa dùng trên mỗi kênh (TPL_RECENT mẫu gần nhất)</summary>
        readonly Dictionary<string, Queue<string>> ghTplRecent = new Dictionary<string, Queue<string>>();
        const int TPL_RECENT = 60;
        bool GhTplRecent(string chan, string tpl) => ghTplRecent.TryGetValue(chan, out var q) && q.Contains(tpl);
        void GhTplNote(string chan, string tpl)
        {
            if (!ghTplRecent.TryGetValue(chan, out var q)) ghTplRecent[chan] = q = new Queue<string>();
            q.Enqueue(tpl); while (q.Count > TPL_RECENT) q.Dequeue();
        }
        /// <summary>Người vừa nói trong 25 giây được chọn đáp ít hơn, để kênh có nhiều giọng</summary>
        double GhFresh(GhLive b) => ghClock - b.LastSay < 25 ? 0.35 : 1;

        /// <summary>Tính cách cố định của bot (Data/GiangHoThoai.TinhOf)</summary>
        public static string GhTinh(GhLive g) => GiangHoThoai.TinhOf(g?.Def).Id;
        /// <summary>Chủ đề đang sống của kênh (tg, ln); null khi kênh không có mạch</summary>
        public string GhTopicOf(string chan) => ghThreads.TryGetValue(chan, out var t) && t.Until > ghClock ? t.Topic : null;
        GhThread GhThreadOf(string chan) { if (!ghThreads.TryGetValue(chan, out var t)) ghThreads[chan] = t = new GhThread(); return t; }

        /// <summary>Số câu của bot đã gửi trên kênh trong 60 giây gần nhất</summary>
        int GhSentLast(string chan)
        {
            if (!ghSent.TryGetValue(chan, out var q)) return 0;
            while (q.Count > 0 && q.Peek() < ghClock - 60) q.Dequeue();
            return q.Count;
        }
        int GhPending(string chan) { int n = 0; foreach (var m in ghQ) if (m.Chan == chan && m.Who != null) n++; return n; }
        /// <summary>Kênh Thế giới còn chỗ cho một câu nữa trong trần cứng</summary>
        bool GhRoom(string chan) => chan != "tg" || GhSentLast(chan) + GhPending(chan) < GiangHoThoai.CAP_HARD;

        int GhMinute() => (int)(((Math.Floor(C.Epoch / 60000) + 420) % 1440 + 1440) % 1440);
        bool GhWbLive() => Wb != null && Wb.Status == "live" && C.Epoch >= Wb.Start && C.Epoch < Wb.End;
        bool GhInScene(GhLive b) => ghScene != null && ghScene.End > ghClock && ghScene.Cast.Contains(b);
        bool GhCanSelf(GhLive b) => ghClock - b.LastSelf >= GiangHoThoai.SELF_CD && !GhInScene(b);

        /* ---------------- Câu tự nói ---------------- */

        /// <summary>
        /// Kênh Thế giới cần một câu tự nói: có lúc mở một cảnh; mạch còn sống thì KEEP_P phần nói tiếp chủ đề đó (người khác nói); không thì
        /// mở chủ đề mới theo tính cách người nói và ngữ cảnh (giờ, boss thế giới, cấp)
        /// </summary>
        void GhTalkWorld()
        {
            const string chan = "tg";
            if (GhSentLast(chan) + GhPending(chan) >= GiangHoThoai.CAP_SOFT) return;
            bool sceneOn = ghScene != null && ghScene.End > ghClock;
            if (!sceneOn && GhNext() < GiangHoThoai.SCENE_P && GhSceneStart(chan)) return;
            if (sceneOn && GhNext() < 0.5) return;
            var th = GhThreadOf(chan);
            string topic = th.Topic != null && th.Until > ghClock && GiangHoThoai.TOPIC_W.ContainsKey(th.Topic) && GhNext() < GiangHoThoai.KEEP_P ? th.Topic : null;
            var g = GhPick(b => GhCanSelf(b) ? GhTalky(b) * GhFresh(b) * (topic != null ? GiangHoThoai.TinhOf(b.Def).TopicW(topic) : 1) : 0, topic != null ? th.Last : null);
            if (g == null) return;
            topic = topic ?? GhPickTopic(g);
            if (topic == null) return;
            g.LastSelf = ghClock;
            GhSayTopic(g, chan, topic, GhOpenAct(g, topic), 0, null, null, 0, null, "chude", true);
        }

        /// <summary>Chủ đề mới cho bot: trọng số gốc × tính cách × ngữ cảnh</summary>
        string GhPickTopic(GhLive g)
        {
            var t = GiangHoThoai.TinhOf(g.Def); int min = GhMinute(); bool wb = GhWbLive(); double lv = g.S.Lvl, sum = 0;
            foreach (var kv in GiangHoThoai.TOPIC_W) sum += kv.Value * t.TopicW(kv.Key) * GiangHoThoai.TopicCtx(kv.Key, min, wb, lv);
            if (sum <= 0) return null;
            double x = GhNext() * sum; string last = null;
            foreach (var kv in GiangHoThoai.TOPIC_W)
            {
                double w = kv.Value * t.TopicW(kv.Key) * GiangHoThoai.TopicCtx(kv.Key, min, wb, lv); if (w <= 0) continue;
                last = kv.Key; x -= w; if (x <= 0) return kv.Key;
            }
            return last;
        }

        /// <summary>Lượt mở chuyện: kể (mo) hay hỏi (hoi); gà mờ, người cấp thấp hay hỏi hơn</summary>
        string GhOpenAct(GhLive g, string topic)
        {
            string p = GhTinh(g);
            bool hoi = GhPoolFor(topic, "hoi", p, false) != null, mo = GhPoolFor(topic, "mo", p, false) != null;
            if (!hoi) return "mo"; if (!mo) return "hoi";
            double ph = p == "gamo" ? 0.55 : g.S.Lvl < 30 ? 0.3 : 0.18;
            return GhNext() < ph ? "hoi" : "mo";
        }

        /// <summary>Câu của chủ đề cho lượt này mà tính cách p nói được; thiếu thì lấy ở nhóm chung (nếu cho phép); null là không có</summary>
        static GhLine[] GhPoolFor(string topic, string act, string p, bool chung = true, string y = null, bool reply = false)
        {
            if (topic != null && GiangHoThoaiGen.CHUDE.TryGetValue(topic, out var d) && d.TryGetValue(act, out var a))
            {
                // Lời đáp: câu gắn ý chỉ dùng khi câu được đáp cùng ý; câu được đáp không có ý thì chỉ lấy câu không gắn ý
                if (y != null || reply) { var f = Array.FindAll(a, l => l.Y == null || l.Y == y); if (GhAny(f, p)) return f; }
                else if (GhAny(a, p)) return a;
            }
            if (chung && GiangHoThoaiGen.CHUDE.TryGetValue("chung", out var c) && c.TryGetValue(act, out var b) && GhAny(b, p)) return b;
            return null;
        }
        static bool GhAny(GhLine[] pool, string p) { foreach (var l in pool) if (l.For(p)) return true; return false; }

        /// <summary>Bốc một câu: câu riêng của tính cách nặng gấp ba câu chung, câu của tính cách khác không bốc</summary>
        GhLine GhPickLine(GhLine[] pool, string p)
        {
            double sum = 0; foreach (var l in pool) sum += l.Tinh == null ? 1 : l.For(p) ? 3 : 0;
            if (sum <= 0) return null;
            double x = GhNext() * sum; GhLine last = null;
            foreach (var l in pool)
            {
                double w = l.Tinh == null ? 1 : l.For(p) ? 3 : 0; if (w <= 0) continue;
                last = l; x -= w; if (x < 0) return l;
            }
            return last;
        }

        /// <summary>
        /// Bot nói một câu của kho mới theo chủ đề và lượt (hay của pool cho sẵn: câu phái, cặp phái, bênh); parent là câu được đáp (cộng thời
        /// gian gõ), to là người có thể cãi lại. Trả tin đã xếp hàng, null nếu không ghép được câu
        /// </summary>
        GhMsg GhSayTopic(GhLive g, string chan, string topic, string act, double delay, GhMsg parent, GhLive to, int depth, GhLine[] pool = null,
            string kind = "chude", bool spont = false)
        {
            string p = GhTinh(g);
            pool = pool ?? GhPoolFor(topic, act, p);
            if (pool == null) return null;
            GhLine picked = null; string emo = GiangHoThoai.EmoKey(topic, act, p); var use = pool;
            // Câu tự nói không lặp mẫu vừa có người dùng trên kênh (lời đáp thì nới, để chuỗi đáp không đứt)
            var text = GhComposeT(g, chan, emo, () => (picked = GhPickLine(use, p))?.T, spont);
            if (text == null && kind == "chude" && !spont)
            {
                // Câu của chủ đề vừa nói cả rồi: lấy câu chung cùng lượt
                var fb = GhPoolFor(null, act, p);
                if (fb != null && fb != pool) { use = fb; text = GhComposeT(g, chan, emo, () => (picked = GhPickLine(use, p))?.T); }
            }
            if (text == null) return null;
            double at = ghClock + delay + (parent != null || depth > 0 ? text.Length / g.Def.Cps : 0);
            var m = new GhMsg
            {
                At = at, Who = g, Chan = chan, Text = text, Topic = topic, Act = act, Kind = kind, Parent = parent, To = to, Depth = depth, Spont = spont,
                LineTinh = picked?.Tinh == null ? null : string.Join(",", picked.Tinh), N = ghN, Ctx = ghCtx, Y = picked?.Y,
            };
            ghQ.Add(m); return m;
        }

        /* ---------------- Lời đáp ---------------- */

        /// <summary>Câu có chủ đề vừa gửi: hẹn lời đáp cùng chủ đề, đúng lượt đáp</summary>
        void GhTopicReply(GhMsg m)
        {
            string chan = m.Chan == "ht" ? "tg" : m.Chan;
            if (chan != "tg" && chan != "ln") return;
            double wait = GiangHo.REPLY_MIN + GhNext() * (GiangHo.REPLY_MAX - GiangHo.REPLY_MIN);
            if (m.Who == null) { GhEventReply(m, chan, wait); return; }
            switch (m.Act)
            {
                case "khia": case "cai": case "ai_khia": GhArgue(m, chan, wait); return;
                case "hoi": GhAnswer(m, chan, wait); return;
                case "dap":
                    // Người hỏi cảm ơn (gà mờ hay cảm ơn hơn)
                    if (m.To != null && m.To.On && m.Depth <= 2 && GhRoom(chan) && GhNext() < GiangHoThoai.CAMON_P * (GhTinh(m.To) == "gamo" ? 1.6 : 1))
                        GhReplyAs(m.To, m, chan, "hua", wait * 0.6, null, m.Depth + 1);
                    return;
                case "hua":
                    if (m.Depth <= 1 && GhRoom(chan) && GhNext() < GiangHoThoai.CHEN_P * 0.6)
                    {
                        var by = GhPickReplier(m, chan, m.Who, m.To);
                        if (by != null) GhReplyAs(by, m, chan, "chot", wait, null, m.Depth + 1);
                    }
                    return;
                case "mo": GhRespond(m, chan, wait); return;
            }
        }

        /// <summary>Người đáp câu kể (mo): phụ họa hay cà khịa theo tính cách và quan hệ phái; có lúc người thứ ba chen</summary>
        void GhRespond(GhMsg m, string chan, double wait)
        {
            double p = GiangHo.REPLY_P * (m.Scene != null ? 0.4 : 1);
            if (m.Depth > 0 || GhNext() >= p || !GhRoom(chan)) return;
            var by = GhPickReplier(m, chan, m.Who, null); if (by == null) return;
            var r = GhDecide(by, m.Who.Def.Sect, m.Who.Def.Branch);
            GhReplyAs(by, m, chan, r.act, wait, r.pool, 1, r.kind, r.choc);
            if (GhNext() >= GiangHoThoai.CHEN_P || !GhRoom(chan)) return;
            var c = GhPickReplier(m, chan, m.Who, by); if (c == null) return;
            var r2 = GhDecide(c, m.Who.Def.Sect, m.Who.Def.Branch);
            if (r2.act == "khia") GhReplyAs(c, m, chan, "khia", wait + 4 + GhNext() * 5, r2.pool, 1, r2.kind, r2.choc);
            else GhReplyAs(c, m, chan, GhNext() < 0.4 ? "chot" : "hua", wait + 4 + GhNext() * 5, null, 1);
        }

        /// <summary>Người đáp câu hỏi: tốt bụng, lão làng hay đáp; lão làng, trẻ trâu, cay cú có lúc chê câu hỏi</summary>
        void GhAnswer(GhMsg m, string chan, double wait)
        {
            if (m.Depth > 0 || GhNext() >= GiangHoThoai.HOI_REPLY_P || !GhRoom(chan)) return;
            GhLive by;
            if (chan == "ln") by = GhPickReplier(m, chan, m.Who, null);
            // Chỉ người có câu đáp hợp ý câu hỏi (theo tính cách) mới đáp; không ai thì thôi
            else by = GhPick(b => GhInScene(b) || GhPoolFor(m.Topic, "dap", GhTinh(b), false, m.Y, true) == null ? 0
                : GhTalky(b) * GhFresh(b) * GhAnswerW(GhTinh(b)) * GiangHoThoai.ReplyW(GiangHoThoai.Rel(b.Def, m.Who.Def)), m.Who);
            if (by == null) return;
            string tb = GhTinh(by);
            // Câu hỏi có ý (đường đi, mua thuốc…) thì chỉ đáp bằng câu cùng ý hay câu đáp không gắn ý của chủ đề
            var pool = GhPoolFor(m.Topic, "dap", tb, false, m.Y, true);
            if (pool == null || ((tb == "laolang" || tb == "tretrau" || tb == "caycu") && GhNext() < 0.3)) GhReplyAs(by, m, chan, "khia", wait, null, 1);
            else GhReplyAs(by, m, chan, "dap", wait, pool, 1, "chude", false, m.Who);
        }
        static double GhAnswerW(string tinh) => tinh == "totbung" ? 3 : tinh == "laolang" ? 2 : tinh == "tauhai" ? 1.3 : tinh == "gamo" ? 0.3 : 1;

        /// <summary>
        /// Cãi nhau: người bị chọc (To) cãi lại cùng chủ đề, đổi lượt tối đa ARGUE_MAX lượt (phái thù thêm một lượt), càng về sau càng dễ bỏ,
        /// lượt cuối là câu chốt. Bị chọc phái thì cãi bằng câu bi_choc của phái mình; có lúc người phái thân với người bị chọc đứng ra bênh
        /// </summary>
        void GhArgue(GhMsg m, string chan, double wait)
        {
            if (m.Choc && m.Depth <= 1 && GhNext() < GiangHoThoai.BENH_P) GhBenh(m, chan, wait);
            var to = m.To; if (to == null || !to.On) return;
            char rel = GiangHoThoai.Rel(to.Def, m.Who.Def);
            int max = GiangHoTalk.ARGUE_MAX + (rel == 'T' ? 1 : 0);
            if (m.Depth >= max || !GhRoom(chan)) return;
            double hot = rel == 'T' ? 0.15 : rel == 'G' ? 0.08 : 0;
            if (GhNext() >= (0.75 - 0.1 * m.Depth) * (0.35 + to.Def.Salty) + hot) return;
            bool end = m.Depth >= max - 1 || GhNext() < 0.12 + 0.1 * m.Depth;
            GhLine[] pool = null; string kind = "chude";
            if (!end && m.Choc && GiangHoThoaiGen.PHAI.TryGetValue(to.Def.Sect, out var ph) && ph.TryGetValue("bi_choc", out var bc) && GhNext() < 0.7) { pool = bc; kind = "phai"; }
            // Lượt cãi đầu lấy câu cãi của chủ đề; từ lượt sau chủ yếu câu cãi chung (câu cãi của chủ đề viết để đáp câu chọc đầu tiên)
            else if (!end && GhNext() < (m.Depth >= 2 ? 0.7 : 0.3)) pool = GhPoolFor(null, "cai", GhTinh(to));
            GhReplyAs(to, m, chan, end ? "chot" : "cai", wait * 0.6, pool, m.Depth + 1, kind, false, end ? null : m.Who);
        }

        /// <summary>Người phái huynh đệ, đồng minh, đồng môn với người bị chọc đứng ra bênh, nhắm vào người chọc (người chọc có thể cãi lại)</summary>
        void GhBenh(GhMsg m, string chan, double wait)
        {
            var x = m.To; var taunter = m.Who; if (x == null || !GhRoom(chan)) return;
            if (!GiangHoThoaiGen.PHAI.TryGetValue(x.Def.Sect, out var ph) || !ph.TryGetValue("benh", out var pool)) return;
            var by = GhPick(b => b == x || b == taunter || GhInScene(b) ? 0 : "HMD".IndexOf(GiangHoThoai.Rel(b.Def, x.Def)) >= 0 ? GhTalky(b) : 0, null);
            if (by == null) return;
            GhReplyAs(by, m, chan, "khia", wait + 3 + GhNext() * 4, pool, m.Depth + 1, "benh", false, taunter);
        }

        /// <summary>
        /// Thông báo hệ thống (người chơi hay bot lên cấp mốc, hạ trùm, cường hóa, qua ải): một hai bot đáp bằng câu ai_* của chủ đề; chúc
        /// hay cà khịa theo tính cách và quan hệ giữa phái bot với phái người của sự kiện
        /// </summary>
        void GhEventReply(GhMsg m, string chan, double wait)
        {
            int n = 1 + (GhNext() < 0.35 ? 1 : 0); GhLive last = null;
            for (int i = 0; i < n; i++)
            {
                // Sự kiện của người chơi gần như luôn có người đáp
                if ((i == 0 && GhNext() >= (m.SubjMe ? 0.9 : GiangHo.REPLY_P + 0.2)) || !GhRoom(chan)) break;
                var by = GhPick(b => b == m.Subj || b == last || GhInScene(b) ? 0
                    : GhTalky(b) * GhFresh(b) * (m.SubjSect == null ? 1 : GiangHoThoai.ReplyW(GiangHoThoai.RelSect(b.Def.Sect, m.SubjSect))), null);
                if (by == null) break;
                string act = m.Act;
                if (act == "ai_ok" && GhNext() < GiangHoThoai.KhiaP(GiangHoThoai.TinhOf(by.Def), GiangHoThoai.RelSect(by.Def.Sect, m.SubjSect))) act = "ai_khia";
                GhReplyAs(by, m, chan, act, wait + i * (3 + GhNext() * 4), null, 1, "chude", false, act == "ai_khia" ? m.Subj : null);
                last = by;
            }
        }

        /// <summary>
        /// Quyết định lời đáp của by cho người phái toSect: cà khịa với xác suất của tính cách cộng theo quan hệ; đã cà khịa thì theo quan hệ
        /// có phần dùng câu chọc riêng của phái người kia (hay của cặp phái); phụ họa người phái thân thì có phần khen phái người đó
        /// </summary>
        (string act, GhLine[] pool, string kind, bool choc) GhDecide(GhLive by, string toSect, string toBranch)
        {
            char rel = GiangHoThoai.Rel(by.Def.Sect, by.Def.Branch, toSect, toBranch);
            if (GhNext() < GiangHoThoai.KhiaP(GiangHoThoai.TinhOf(by.Def), rel))
            {
                if (toSect != null && GhNext() < GiangHoThoai.ChocP(rel))
                {
                    if (GiangHoThoaiGen.CAP.TryGetValue(by.Def.Sect + ">" + toSect, out var cp) && cp.TryGetValue("khia", out var ck) && GhNext() < 0.5) return ("khia", ck, "cap", true);
                    if (GiangHoThoaiGen.PHAI.TryGetValue(toSect, out var ph) && ph.TryGetValue("choc", out var pc)) return ("khia", pc, "phai", true);
                }
                return ("khia", null, "chude", false);
            }
            if ((rel == 'H' || rel == 'M') && toSect != null && GhNext() < GiangHoThoai.KHEN_P)
            {
                if (GiangHoThoaiGen.CAP.TryGetValue(by.Def.Sect + ">" + toSect, out var cp) && cp.TryGetValue("than", out var ct) && GhNext() < 0.5) return ("hua", ct, "cap", false);
                if (GiangHoThoaiGen.PHAI.TryGetValue(toSect, out var ph) && ph.TryGetValue("khen", out var pk)) return ("hua", pk, "phai", false);
            }
            return ("hua", null, "chude", false);
        }

        /// <summary>Quyết định lời đáp của by cho câu kể của to, không gửi gì (test soi giọng theo quan hệ phái): lượt, nguồn câu, có chọc phái không</summary>
        public (string act, string kind, bool choc) GhDecideFor(GhLive by, GhLive to)
        {
            var r = GhDecide(by, to.Def.Sect, to.Def.Branch); return (r.act, r.kind, r.choc);
        }

        /// <summary>Người đáp: kênh Lân cận lấy bot đứng gần; kênh Thế giới bốc theo độ hài hước nhân hệ số quan hệ với người nói</summary>
        GhLive GhPickReplier(GhMsg m, string chan, GhLive notA, GhLive notB)
        {
            if (chan == "ln") { var a = PcNear(notA, GiangHo.LN_R); var g = a == null ? null : pcs[a.Id].G; return g == notB ? null : g; }
            var sd = m.Who?.Def;
            return GhPick(b => b == notB || GhInScene(b) ? 0 : GhTalky(b) * GhFresh(b) * (sd == null ? 1 : GiangHoThoai.ReplyW(GiangHoThoai.Rel(b.Def, sd))), notA);
        }

        /// <summary>by đáp câu parent (cùng chủ đề): chỗ trống {ten}, {goi}, {biet} theo người nói câu parent (hay người của sự kiện)</summary>
        GhMsg GhReplyAs(GhLive by, GhMsg parent, string chan, string act, double delay, GhLine[] pool, int depth, string kind = "chude", bool choc = false, GhLive to = null)
        {
            var oT = ghTarget; var oC = ghCtx; var oN = ghN; var oMe = ghToMe;
            ghTarget = parent.Who ?? parent.Subj; ghCtx = parent.Ctx; ghN = parent.N; ghToMe = parent.Who == null && parent.SubjMe;
            if (to == null && (act == "khia" || act == "cai")) to = parent.Who;
            // Câu được đáp có ý (thua lôi đài, tạch đồ, rủ đi đội…): lời đáp lấy câu cùng ý hay câu không gắn ý, thiếu thì câu chung
            if (pool == null && parent.Topic != null) pool = GhPoolFor(parent.Topic, act, GhTinh(by), true, parent.Y, true);
            var m = GhSayTopic(by, chan, parent.Topic, act, delay, parent, to, depth, pool, kind);
            if (m != null) { m.Choc = choc; m.Subj = parent.Subj; m.SubjSect = parent.SubjSect; m.SubjMe = parent.SubjMe; if (m.Y == null) m.Y = parent.Y; }
            ghTarget = oT; ghCtx = oC; ghN = oN; ghToMe = oMe;
            return m;
        }

        /* ---------------- Cảnh dựng sẵn ---------------- */

        /// <summary>Thử mở một cảnh hợp ngữ cảnh, chưa diễn gần đây, đủ bot online cho mọi vai; true nếu đã mở</summary>
        bool GhSceneStart(string chan)
        {
            if (GhSentLast(chan) + GhPending(chan) > GiangHoThoai.CAP_SOFT - 4) return false;
            var on = new List<GhLive>(); foreach (var b in Gh) if (b.On && b.Def.Kind != 3) on.Add(b);
            if (on.Count < 2) return false;
            int min = GhMinute(); bool night = GiangHoThoai.IsNight(min / 60), wb = GhWbLive();
            var all = GiangHoThoaiGen.CANH; var w = new double[all.Length]; double sum = 0;
            for (int i = 0; i < all.Length; i++)
            {
                var c = all[i];
                if (ghSceneRecent.Contains(c.Id) || (c.Dem && !night) || (c.Wb && !wb) || (c.ChuDe == "dem" && !night)) continue;
                // Cảnh cần vai thuộc phái, nhánh tạm đóng (Skills.CLOSED_SECTS, CLOSED_BRANCHES): không bot nào đóng được nên bỏ
                bool shut = false; foreach (var kv in c.Sect) if (Skills.Closed(kv.Value)) shut = true; foreach (var kv in c.Branch) if (Skills.Closed(null, kv.Value)) shut = true;
                if (shut) continue;
                w[i] = Math.Max(0.15, GiangHoThoai.TopicCtx(c.ChuDe, min, wb, 50)); sum += w[i];
            }
            for (int tries = 0; tries < 6 && sum > 0; tries++)
            {
                double x = GhNext() * sum; int k = -1;
                for (int i = 0; i < all.Length; i++) { if (w[i] <= 0) continue; k = i; x -= w[i]; if (x <= 0) break; }
                if (k < 0) break;
                var cast = GhCast(all[k], on);
                if (cast != null) { GhSceneRun1(all[k], cast, chan); return true; }
                sum -= w[k]; w[k] = 0;
            }
            return false;
        }

        /// <summary>Bốc bot cho từng vai theo điều kiện (phái, nhánh, tính cách, quan hệ giữa hai vai); vai nhiều điều kiện bốc trước</summary>
        Dictionary<char, GhLive> GhCast(GhCanh c, List<GhLive> on)
        {
            var roles = new List<char>(c.Roles);
            int Score(char r) => (c.Sect.ContainsKey(r) ? 2 : 0) + (c.Branch.ContainsKey(r) ? 2 : 0) + (c.Tinh.ContainsKey(r) ? 1 : 0);
            roles.Sort((a, b) => Score(b) != Score(a) ? Score(b).CompareTo(Score(a)) : a.CompareTo(b));
            for (int attempt = 0; attempt < 4; attempt++)
            {
                var order = new List<GhLive>(on);
                for (int i = order.Count - 1; i > 0; i--) { int j = (int)(GhNext() * (i + 1)); var t = order[i]; order[i] = order[j]; order[j] = t; }
                var cast = new Dictionary<char, GhLive>(); bool ok = true;
                foreach (char r in roles)
                {
                    GhLive pick = null;
                    foreach (var b in order)
                    {
                        if (cast.ContainsValue(b) || GhInScene(b)) continue;
                        if (c.Sect.TryGetValue(r, out var s) && b.Def.Sect != s) continue;
                        if (c.Branch.TryGetValue(r, out var br) && b.Def.Branch != br) continue;
                        if (c.Tinh.TryGetValue(r, out var ts) && Array.IndexOf(ts, GhTinh(b)) < 0) continue;
                        bool relOk = true;
                        foreach (var (x, y, rels) in c.Rel)
                        {
                            GhLive o = x == r && cast.TryGetValue(y, out var oy) ? oy : y == r && cast.TryGetValue(x, out var ox) ? ox : null;
                            if (o != null && rels.IndexOf(GiangHoThoai.Rel(b.Def, o.Def)) < 0) { relOk = false; break; }
                        }
                        if (relOk) { pick = b; break; }
                    }
                    if (pick == null) { ok = false; break; }
                    cast[r] = pick;
                }
                if (ok) return cast;
            }
            return null;
        }

        /// <summary>Xếp các câu của cảnh: câu sau cách câu trước SCENE_GAP_MIN..MAX giây cộng thời gian gõ; câu cuối người ngoài có thể đáp</summary>
        void GhSceneRun1(GhCanh c, Dictionary<char, GhLive> cast, string chan)
        {
            var run = new GhSceneRun { Def = c }; foreach (var kv in cast) run.Cast.Add(kv.Value);
            ghSceneRecent.Enqueue(c.Id);
            while (ghSceneRecent.Count > Math.Min(GiangHoThoai.SCENE_RECENT, GiangHoThoaiGen.CANH.Length / 2)) ghSceneRecent.Dequeue();
            var ctx = new Dictionary<string, string>();
            foreach (var kv in cast)
            {
                string r = kv.Key.ToString(); var d = kv.Value.Def;
                ctx[r] = d.Name; ctx["phai" + r] = Skills.SECTS[d.Sect]?.Name; ctx["goi" + r] = d.Female ? "chị" : "anh";
                var bs = GiangHoThoai.BIET.TryGetValue(d.Sect, out var bb) ? bb : null; ctx["biet" + r] = bs == null ? Skills.SECTS[d.Sect]?.Name : bs[(int)(GhNext() * bs.Length)];
            }
            var oT = ghTarget; var oC = ghCtx; ghCtx = ctx;
            double t = 0.3; GhMsg prev = null; GhLive prevWho = null;
            for (int i = 0; i < c.Loi.Length; i++)
            {
                var (role, tpl) = c.Loi[i]; var g = cast[role]; bool last = i == c.Loi.Length - 1;
                ghTarget = prevWho != null && prevWho != g ? prevWho : null;
                string emo = i == 0 ? GiangHoThoai.EmoKey(c.ChuDe, "mo", GhTinh(g)) : last ? "cai_end" : "dap";
                var text = GhComposeT(g, chan, emo, () => tpl);
                if (text == null) break;
                if (i > 0) t += GiangHoThoai.SCENE_GAP_MIN + GhNext() * (GiangHoThoai.SCENE_GAP_MAX - GiangHoThoai.SCENE_GAP_MIN) + text.Length / g.Def.Cps;
                var m = new GhMsg { At = ghClock + t, Who = g, Chan = chan, Text = text, Topic = c.ChuDe, Act = last ? "mo" : "canh", Kind = "canh", Scene = c.Id, Parent = prev, Depth = last ? 0 : 1 };
                ghQ.Add(m); prev = m; prevWho = g;
            }
            ghTarget = oT; ghCtx = oC;
            run.End = ghClock + t + 4; ghScene = run;
        }

        /* ---------------- Người chơi nói, sự kiện ---------------- */

        /// <summary>
        /// Người chơi gõ câu có chữ khớp chủ đề (đập đồ, lag, boss, pk…) hay nhắc tên phái: một hai bot đáp bằng câu của chủ đề đó; nhắc phái
        /// thì người phái đó tự hào, người phái thù, ganh chọc, người phái thân khen. true nếu đã xử lý
        /// </summary>
        bool GhHearTopic(string text, bool ask)
        {
            string sect = GiangHoThoai.SectOfText(text), topic = GiangHoThoai.TopicOfText(text);
            if (topic == "bossmap" && GhWbLive()) topic = "bosstg";
            if (sect == null && topic == null) return false;
            const string chan = "tg";
            int n = GhNext() < 0.3 ? 2 : 1; GhLive last = null;
            var oMe = ghToMe; var oC = ghCtx; ghToMe = true;
            for (int i = 0; i < n && GhRoom(chan); i++)
            {
                double delay = 1.5 + GhNext() * 4 + i * 3;
                if (sect != null)
                {
                    var by = GhPick(b => b == last || GhInScene(b) ? 0 : GhTalky(b) * (b.Def.Sect == sect ? 2.5 : GiangHoThoai.ReplyW(GiangHoThoai.RelSect(b.Def.Sect, sect))), null);
                    if (by == null) break;
                    char rel = GiangHoThoai.RelSect(by.Def.Sect, sect);
                    string kind = by.Def.Sect == sect ? "tuhao" : rel == 'T' || rel == 'G' ? "choc" : (rel == 'H' || rel == 'M') && GhNext() < 0.7 ? "khen"
                        : GhNext() < GiangHoThoai.TinhOf(by.Def).Khia ? "choc" : "khen";
                    if (!GiangHoThoaiGen.PHAI.TryGetValue(sect, out var ph) || !ph.TryGetValue(kind, out var pool)) break;
                    var bs = GiangHoThoai.BIET[sect];
                    ghCtx = new Dictionary<string, string> { ["biet"] = bs[(int)(GhNext() * bs.Length)], ["phai2"] = Skills.SECTS[sect]?.Name };
                    var m = GhSayTopic(by, chan, "phai", kind == "choc" ? "khia" : "hua", delay, null, null, 1, pool, "phai");
                    if (m != null) m.Choc = kind == "choc";
                    ghCtx = oC; last = by;
                }
                else
                {
                    var by = GhPick(b => b == last || GhInScene(b) ? 0 : GhTalky(b) * GiangHoThoai.TinhOf(b.Def).TopicW(topic)
                        * GiangHoThoai.ReplyW(GiangHoThoai.RelSect(b.Def.Sect, C.Sect)), null);
                    if (by == null) break;
                    string act = ask ? "dap" : GhDecide(by, C.Sect, C.Branch).act;
                    GhSayTopic(by, chan, topic, act, delay, null, null, 1);
                    last = by;
                }
            }
            ghToMe = oMe; ghCtx = oC;
            return true;
        }

        /// <summary>Thông báo hệ thống có chủ đề (sự kiện của người chơi: subj null; của bot: subj): lời đáp theo GhEventReply</summary>
        void GhSysTopic(string text, string topic, string act, double n, GhLive subj, string what = null)
        {
            var ctx = new Dictionary<string, string> { ["ai"] = subj?.Def.Name ?? C.Name };
            if (what != null) ctx["boss"] = what;
            ghQ.Add(new GhMsg
            {
                At = ghClock + 0.3, Chan = "ht", Text = text, Topic = topic, Act = act, Kind = "ht", N = n, Ctx = ctx, Subj = subj,
                SubjSect = subj?.Def.Sect ?? C.Sect, SubjMe = subj == null,
            });
        }

        /* ---------------- Chỗ trống, nhật ký ---------------- */

        /// <summary>Chỗ trống của kho mới ({toi}, {ban}, {goi}, {ten}, {phai}, {phai2}, {biet}, {ai}, {wb}, {thanh}, tên vai); false là để GhVal cũ điền</summary>
        bool GhValX(GhLive g, string k, out string v)
        {
            v = null;
            if (ghCtx != null && ghCtx.TryGetValue(k, out v)) return true;
            var t = GiangHoThoai.TinhOf(g.Def);
            switch (k)
            {
                case "toi": v = g.Def.Female ? t.ToiNu : t.Toi; return true;
                case "ban": v = GhTargetFemale(g) ? t.BanNu : t.Ban; return true;
                case "goi": v = GhTargetFemale(g) ? "chị" : "anh"; return true;
                case "ten": v = ghToMe ? C.Name : GhTargetLive(g)?.Def.Name; return true;
                case "phai": v = Skills.SECTS[g.Def.Sect]?.Name; return true;
                case "phai2": { var s = GhTargetSect(g); v = s == null ? null : Skills.SECTS[s]?.Name; return true; }
                case "biet":
                {
                    var s = GhTargetSect(g);
                    v = s != null && GiangHoThoai.BIET.TryGetValue(s, out var bs) ? bs[(int)(GhNext() * bs.Length)] : null; return true;
                }
                case "ai": return true;
                case "wb":
                {
                    if (GhWbLive() && Wb.Boss != null) { v = Wb.Boss.Name; return true; }
                    var bs = WorldBoss.BOSSES; v = bs.Length == 0 ? null : bs[(int)(GhNext() * bs.Length)].Name; return true;
                }
                case "thanh":
                {
                    var here = World.MAP.Has(g.S.Map ?? "") ? World.MAP[g.S.Map] : null;
                    if (here != null && here.Town == true) { v = here.Name; return true; }
                    var ts = GiangHo.OFF_TOWNS; var id = ts[(int)(GhNext() * ts.Length)];
                    v = World.MAP.Has(id) ? World.MAP[id].Name : null; return true;
                }
            }
            return false;
        }

        /// <summary>Người được nói tới: người đang được đáp, không thì một người online bốc một lần cho cả câu</summary>
        GhLive GhTargetLive(GhLive g)
        {
            if (ghTarget != null && ghTarget != g) return ghTarget;
            return ghTenPick = ghTenPick ?? GhPick(b => 1, g);
        }
        bool GhTargetFemale(GhLive g) => ghToMe ? C.Gender == "nu" : GhTargetLive(g)?.Def.Female == true;

        /// <summary>Phái người được nói tới; câu tự nói không đáp ai thì một phái khác phái người nói, bốc một lần cho cả câu</summary>
        string GhTargetSect(GhLive g)
        {
            if (ghToMe && Array.IndexOf(GiangHoThoai.SECTS, C.Sect) >= 0) return C.Sect;
            if (ghTarget != null && ghTarget != g) return ghTarget.Def.Sect;
            if (ghTenPick != null) return ghTenPick.Def.Sect;
            if (ghSect2Pick == null)
            {
                // Hay nhắc phái thù, phái ganh với phái mình
                var ss = GiangHoThoai.SECTS; double sum = 0;
                foreach (var s in ss) sum += GiangHoThoai.RivalW(GiangHoThoai.RelSect(g.Def.Sect, s));
                double x = GhNext() * sum;
                foreach (var s in ss) { double w = GiangHoThoai.RivalW(GiangHoThoai.RelSect(g.Def.Sect, s)); if (w <= 0) continue; ghSect2Pick = s; x -= w; if (x < 0) break; }
            }
            return ghSect2Pick;
        }

        /// <summary>Ghi câu vừa gửi vào GhTrace (khi bật)</summary>
        void GhTraceAdd(GhMsg m)
        {
            if (!GhTraceOn) return;
            var w = m.Who;
            m.Row = GhTrace.Count;
            GhTrace.Add(new GhTraceRow
            {
                Idx = m.Row, Parent = m.Parent?.Row ?? -1, At = ghClock, Chan = m.Chan, Bot = w?.Def.Id, Tinh = w == null ? null : GhTinh(w),
                Sect = w?.Def.Sect, Branch = w?.Def.Branch, Topic = m.Topic, Act = m.Act, Kind = m.Kind, LineTinh = m.LineTinh, Scene = m.Scene,
                To = m.To?.Def.Id, Text = m.Text, Spont = m.Spont, Choc = m.Choc,
            });
        }

        /// <summary>Câu của bot vừa gửi: đếm trần mỗi phút, mạch kênh sang chủ đề của câu</summary>
        void GhNoteSent(GhMsg m)
        {
            string chan = m.Chan == "ht" ? "tg" : m.Chan;
            if (m.Who != null)
            {
                if (!ghSent.TryGetValue(chan, out var q)) ghSent[chan] = q = new Queue<double>();
                q.Enqueue(ghClock); m.Who.LastSay = ghClock;
            }
            if (m.Topic != null && (chan == "tg" || chan == "ln"))
            {
                // Thông báo hệ thống của sự kiện giữ mạch EVENT_HOLD giây: câu chủ đề khác chen vào (cảnh, câu đáp chuyện cũ) không cướp mạch
                var th = GhThreadOf(chan);
                if (m.Who == null) ghHold[chan] = ghClock + EVENT_HOLD;
                else if (ghHold.TryGetValue(chan, out var hold) && hold > ghClock && m.Topic != th.Topic) return;
                th.Topic = m.Topic; th.Until = ghClock + GiangHoThoai.TOPIC_TTL; th.Last = m.Who;
            }
        }
    }
}
