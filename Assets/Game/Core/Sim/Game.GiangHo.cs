// Giang hồ 100 người chơi ảo, tầng thế giới (docs/thiet-ke/giang-ho.md, vòng 1): lịch online theo giờ thật, việc đang làm, lên cấp và
// kiếm tiền theo xác suất, chat kênh Thế giới, Rao bán, thông báo hệ thống có lời đáp. Bot chưa hiện thân trên map (vòng 2).
// Chỉ chạy khi GhOn (Runtime bật); sim và test để tắt nên chuỗi ngẫu nhiên của trận đấu và mốc sim không đổi. Ngẫu nhiên dùng ghRng riêng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Bật giang hồ 100 bot (Runtime bật khi vào game; sim, test để tắt)</summary>
        public bool GhOn;
        /// <summary>Hệ số tần suất chat của bot (cài đặt người chơi): 1 là mặc định, 0 là tắt chat (bot vẫn online, lên cấp)</summary>
        public double GhChatK = 1;
        /// <summary>
        /// Đo thời gian xử lý bot (bench BotAoBench trong Tools/Tests, mục 14 của giang-ho.md): bật thì cộng dồn số tick Stopwatch của GhStep
        /// (gồm cả PcSync) ở ô 0, PcSync ở ô 1, TickPcs ở ô 2; số lần gọi ở GhProfN. Tắt (mặc định) thì không đo
        /// </summary>
        public bool GhProfOn; public readonly long[] GhProf = new long[3]; public readonly long[] GhProfN = new long[3];

        /// <summary>Một bot trong phiên: hồ sơ lưu (S), đang online, việc đang làm và giờ đổi việc, vừa quay lại sau khi bỏ game</summary>
        public sealed class GhLive
        {
            public GhDef Def; public GhBot S; public bool On, Back; public string Act; public double ActT;
            /// <summary>Đang ngồi bày sạp (vòng 4), bảng hiệu; phần mặc cả cho người chơi và giờ hết (theo đồng hồ giang hồ)</summary>
            public bool Stall; public string Sign; public double Disc, DiscT;
            /// <summary>Mẫu câu bot vừa dùng (tránh lặp theo từng bot)</summary>
            public readonly List<string> Used = new List<string>();
            /// <summary>Lần cuối bot tự nói mở chuyện, lần cuối bot nói bất kỳ câu nào (đồng hồ giang hồ; hội thoại có mạch, Game.GiangHo.Talk.cs)</summary>
            public double LastSelf = -1e9, LastSay = -1e9;
            /// <summary>Bot ảo thực hơn (Game.GiangHo.Act.cs): việc nhiệm vụ đang làm; hội tụ tập đang đứng; đi đường thì map sẽ tới</summary>
            public GhQuest Q; public GhMeet Meet; public string To;
        }
        /// <summary>Cả dàn bot theo thứ tự GiangHo.ALL; rỗng khi chưa bật giang hồ</summary>
        public readonly List<GhLive> Gh = new List<GhLive>();

        /// <summary>Một tin chờ gửi: Who null là thông báo hệ thống về người chơi; To là bot bị nói tới (cãi lại được); Depth là lượt trong chuỗi đáp</summary>
        /// <summary>
        /// Một tin chờ gửi: Who null là thông báo hệ thống; To là bot bị nói tới (cãi lại được); Depth là lượt trong chuỗi đáp. Hội thoại có mạch
        /// (Game.GiangHo.Talk.cs): Topic, Act là chủ đề và lượt; Kind là nguồn câu; LineTinh là tính cách câu mẫu dành cho; Parent là câu được
        /// đáp, Row là dòng của nó trong GhTrace; Spont là câu tự nói; Choc là câu chọc phái; Ctx, N là chỗ trống của sự kiện; Subj, SubjSect,
        /// SubjMe là người của sự kiện (SubjMe: người chơi)
        /// </summary>
        sealed class GhMsg
        {
            public double At; public GhLive Who, To; public string Chan, Text, Tag; public int Depth;
            public string Topic, Act, Kind, LineTinh, Scene, SubjSect, Y; public GhMsg Parent; public int Row = -1; public bool Spont, Choc, SubjMe;
            public Dictionary<string, string> Ctx; public double N = -1; public GhLive Subj;
        }
        /// <summary>Câu người chơi vừa gõ (bong bóng trên đầu) và giây còn hiện</summary>
        string meSay; double meSayT;
        /// <summary>Bong bóng chat trên đầu người chơi; null khi không có</summary>
        public string MeBubble => meSayT > 0 ? meSay : null;
        readonly List<GhMsg> ghQ = new List<GhMsg>();
        readonly Dictionary<string, Queue<string>> ghRecent = new Dictionary<string, Queue<string>>();
        Rng ghRng; double ghClock, ghStepT, ghItemId = 9e6; Item ghItem; GhLive ghTarget;
        List<MapDef> ghFieldMaps, ghTowns;

        Rng GhR => ghRng ??= new Rng(0x6a1 + Math.Floor(C.Epoch / 1000) % 1e7);
        /// <summary>
        /// Ngẫu nhiên của chat (chủ dự án 26/12/2026, hội thoại có mạch): trong lúc ghép câu, chọn người đáp, diễn cảnh (ghTalking &gt; 0) thì
        /// GhNext lấy từ ghTalkRng riêng, nên sửa kho câu hay luật hội thoại không làm lệch chuỗi ngẫu nhiên của tầng thế giới (online, việc,
        /// sạp, PK)
        /// </summary>
        Rng ghTalkRng; int ghTalking;
        Rng GhTR => ghTalkRng ??= new Rng(0x7a1c + Math.Floor(C.Epoch / 1000) % 1e7);
        double GhNext() => ghTalking > 0 ? GhTR.Next() : GhR.Next();
        /// <summary>
        /// Ngẫu nhiên của bot ảo thực hơn (mục 14: việc mới, kịch bản hiện thân, dáng): RNG riêng nữa, nên thêm việc mới không làm lệch chuỗi
        /// ngẫu nhiên của lịch online, sạp, PK đã có (trong lúc ghép câu vẫn lấy từ ghTalkRng như GhNext)
        /// </summary>
        Rng ghActRng;
        Rng GhAR => ghActRng ??= new Rng(0x5c3d + Math.Floor(C.Epoch / 1000) % 1e7);
        double GhNextA() => ghTalking > 0 ? GhTR.Next() : GhAR.Next();

        /// <summary>Đồng hồ giang hồ (giây chơi từ lúc mở game; giờ tan hội tụ tập, lần nghĩ của bot tính theo đồng hồ này)</summary>
        public double GhClockNow => ghClock;

        /// <summary>Số bot đang online</summary>
        public int GhOnline() { int n = 0; foreach (var g in Gh) if (g.On) n++; return n; }
        /// <summary>Cấp (đã làm tròn xuống) của bot giang hồ có id này; null khi giang hồ chưa bật</summary>
        public double? GhLvl(string id) { foreach (var g in Gh) if (g.Def.Id == id) return Math.Floor(g.S.Lvl); return null; }

        /// <summary>Mỗi nhịp: cập nhật tầng thế giới mỗi GiangHo.TICK giây, gieo chat, gửi tin đã tới giờ</summary>
        void GhTick(double dt)
        {
            if (Testing != null) return;
            if (Gh.Count == 0) GhInit();
            ghClock += dt; ghStepT += dt; if (meSayT > 0) meSayT -= dt;
            // Ngồi đại lao: chạy mỗi nhịp, trước TickPlayer, để lệnh đi, đánh ra giữa hai nhịp không kịp chạy
            PkJailTick(dt);
            if (ghStepT >= GiangHo.TICK)
            {
                long t0 = GhProfOn ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
                GhStep(ghStepT); ghStepT = 0;
                if (GhProfOn) { GhProf[0] += System.Diagnostics.Stopwatch.GetTimestamp() - t0; GhProfN[0]++; }
            }
            ghTalking++; try { GhChatTick(dt); } finally { ghTalking--; }
            PalTick(dt); GhTreeTick(); OffSync(); AucTick(dt);
            ghTalking++;
            try { for (int i = 0; i < ghQ.Count;) { if (ghQ[i].At <= ghClock) { var m = ghQ[i]; ghQ.RemoveAt(i); GhSend(m); } else i++; } }
            finally { ghTalking--; }
        }

        /* ---------------- Tầng thế giới ---------------- */

        void GhInit()
        {
            var w = C.Gh ??= new GhWorld { T = C.Epoch, Day = Economy.DayOf(C.Epoch), Bots = new List<GhBot>() };
            var have = new Dictionary<string, GhBot>();
            foreach (var b in w.Bots ?? new List<GhBot>()) if (b?.Id != null && !have.ContainsKey(b.Id)) have[b.Id] = b;
            var list = new List<GhBot>();
            foreach (var d in GiangHo.ALL) { if (!have.TryGetValue(d.Id, out var s)) s = GhNew(d); list.Add(s); Gh.Add(new GhLive { Def = d, S = s }); }
            w.Bots = list;
            // Lâu không mở game: bot vẫn lên cấp, kiếm tiền theo lịch online của từng giờ đã qua
            double gapH = Math.Min(GiangHo.CATCH_MAX_H, Math.Max(0, (C.Epoch - w.T) / 3600e3));
            if (gapH >= 1) GhCatch(w.T, gapH);
            w.T = C.Epoch; OffNewDay(Economy.DayOf(C.Epoch));
            // Gieo lại cấp một lần theo cấp người chơi lúc này, sau bước chạy bù để cấp rơi đúng khoảng LVL_LO..LVL_HI (GiangHo.K_GIEO)
            if (C.Mats != null && C.Mats[GiangHo.K_GIEO] < 1)
            {
                foreach (var g in Gh) { g.S.Lvl = GhSeedLvl(g.Def); g.S.Money = Math.Max(g.S.Money, GhSeedMoney(g.Def, g.S.Lvl)); }
                C.Mats[GiangHo.K_GIEO] = 1;
            }
            // Trùng sinh riêng và phe cố định của bot (chủ dự án chốt 02/01/2027): thế giới cũ gieo một lần (GiangHo.K_TS)
            if (C.Mats != null && C.Mats[GiangHo.K_TS] < 1)
            {
                foreach (var g in Gh) { g.S.Rebirth = GhSeedRb(g.Def); g.S.Side = GiangHo.SideOf(g.Def); }
                C.Mats[GiangHo.K_TS] = 1;
            }
            // Nạp ví lên mức gốc theo giá Chợ một lần (GiangHo.K_VI)
            if (C.Mats != null && C.Mats[GiangHo.K_VI] < 1)
            {
                foreach (var g in Gh) g.S.Money = Math.Max(g.S.Money, GhSeedMoney(g.Def, g.S.Lvl));
                C.Mats[GiangHo.K_VI] = 1;
            }
            // Lúc mở game: ai đang online thì đã online sẵn (không chào hàng loạt)
            foreach (var g in Gh) { g.On = !GhAway(g, C.Epoch) && GhNext() < GiangHo.OnlineP(g.Def, C.Epoch); if (g.On) GhPickAct(g); }
        }

        /// <summary>Hồ sơ mới: cấp theo người chơi (GhSeedLvl), tiền theo cấp và máu buôn bán</summary>
        GhBot GhNew(GhDef d)
        {
            double lvl = GhSeedLvl(d);
            return new GhBot { Id = d.Id, Lvl = lvl, Money = GhSeedMoney(d, lvl), Map = World.HOME, Rebirth = GhSeedRb(d), Side = GiangHo.SideOf(d) };
        }
        /// <summary>Số lần trùng sinh gieo của bot d: số lần của người chơi cộng GiangHo.RB_LO..RB_HI, cố định theo bot, không âm</summary>
        double GhSeedRb(GhDef d) => Math.Max(0, C.Rebirth + Math.Floor(GiangHo.RB_LO + GiangHo.DayRoll(d, 0, 29) * (GiangHo.RB_HI - GiangHo.RB_LO + 1)));
        /// <summary>Cấp gieo của bot d: cấp người chơi cộng GiangHo.LVL_LO..LVL_HI, cố định theo bot</summary>
        double GhSeedLvl(GhDef d) => Math.Max(1, Math.Min(Bots.LVL_MAX, Math.Floor(C.Lvl + GiangHo.LVL_LO + GiangHo.DayRoll(d, 0, 12) * (GiangHo.LVL_HI - GiangHo.LVL_LO))));
        /// <summary>Mức ví gốc của bot d ở cấp lvl: sức mua ở đấu giá (GiangHo.WALLET_INCOME, WALLET_CAP)</summary>
        static double GhSeedMoney(GhDef d, double lvl) => GiaCho.Purse(Math.Floor(lvl), d.Trade);

        static bool GhAway(GhLive g, double now) => g.S.Quit > now;

        /// <summary>
        /// Lên cấp, kiếm tiền sau chừng này giờ online (ví theo giá Chợ: GiangHo.WALLET_INCOME, WALLET_CAP). Kinh nghiệm mỗi cấp nhân
        /// World.RebirthXpK theo số lần trùng sinh như người chơi nên bot trùng sinh nhiều lên chậm hơn; tới cấp trùng sinh như người chơi
        /// (Economy.RebirthLevel: lần đầu 115, mỗi lần sau thêm 1, tối đa 125) thì trùng sinh về cấp Economy.REBIRTH_START (chủ dự án chốt
        /// 02/01/2027, trùng sinh vô hạn như người chơi)
        /// </summary>
        static void GhGrow(GhLive g, double hours)
        {
            var d = g.Def; var s = g.S;
            s.Lvl = Math.Min(Bots.LVL_MAX, s.Lvl + GiangHo.LvlPerHour(s.Lvl) * GiangHo.LVL_SPEED * d.Rate * (0.6 + 0.8 * d.Grind) * hours / World.RebirthXpK(s.Rebirth));
            if (s.Lvl >= Economy.RebirthLevel(s.Rebirth)) { s.Rebirth++; s.Lvl = Economy.REBIRTH_START; }
            double purse = GhSeedMoney(d, s.Lvl);
            if (s.Money < purse * GiangHo.WALLET_CAP) s.Money += Math.Floor(purse * GiangHo.WALLET_INCOME * hours);
        }

        void GhCatch(double t0, double hours)
        {
            for (int h = 0; h < hours; h++)
            {
                double t = t0 + h * 3600e3, day = Economy.DayOf(t);
                if (day != C.Gh.Day) GhNewDay(day, t);
                foreach (var g in Gh) { if (g.S.Quit > 0 && g.S.Quit <= t) { g.S.Quit = 0; g.Back = true; } if (!GhAway(g, t)) GhGrow(g, GiangHo.OnlineP(g.Def, t)); }
            }
        }

        /// <summary>Qua ngày mới: vài bot bỏ game vài ngày (cố định theo bot và ngày)</summary>
        void GhNewDay(double day, double now)
        {
            C.Gh.Day = day; OffNewDay(day);
            foreach (var g in Gh)
            {
                if (GhAway(g, now) || GiangHo.DayRoll(g.Def, day, 21) >= GiangHo.QUIT_P) continue;
                g.S.Quit = now + (GiangHo.QUIT_MIN + GiangHo.DayRoll(g.Def, day, 22) * (GiangHo.QUIT_MAX - GiangHo.QUIT_MIN)) * 86400e3;
                if (g.On) GhLogout(g, false);
            }
        }

        /// <summary>
        /// Mỗi GiangHo.TICK giây: bot online có thể thoát (theo độ dài lần chơi), bot offline có thể vào (sao cho phần trăm online tiến về
        /// OnlineP của giờ đó), bot online lên cấp và đổi việc
        /// </summary>
        void GhStep(double dt)
        {
            var w = C.Gh; double now = C.Epoch, day = Economy.DayOf(now);
            if (day != w.Day) GhNewDay(day, now);
            foreach (var g in Gh)
            {
                var d = g.Def;
                if (g.S.Quit > 0 && g.S.Quit <= now) { g.S.Quit = 0; g.Back = true; }
                if (GhAway(g, now)) continue;
                double p = GiangHo.OnlineP(d, now), len = GiangHo.SESSION_MIN[d.Kind] * 60;
                if (g.On)
                {
                    // Đang đánh boss thế giới (đám đông, Game.WorldBoss.Crowd.cs) thì ở lại tới khi xong đợt
                    if (!WbHolds(g) && GhNext() < 1 - Math.Exp(-dt / len)) { GhLogout(g, true); continue; }
                    double before = g.S.Lvl; GhGrow(g, dt / 3600);
                    if (Math.Floor(g.S.Lvl / 10) > Math.Floor(before / 10) && g.S.Lvl >= 20) GhSys(g, "lvl");
                    // Làm nhiệm vụ: qua từng bước theo thời gian, map đổi theo bước (Game.GiangHo.Act.cs)
                    if (g.Q != null) { if (g.Act == "nhiemvu") GhQuestTick(g, dt); else g.Q = null; }
                    // Việc đã bị đổi từ chỗ khác (đội bot, hôi trái, test): rời hội tụ tập cũ
                    if (g.Meet != null && g.Act != "tutap") { g.Meet.Who.Remove(g); g.Meet = null; }
                    g.ActT -= dt; if (g.ActT <= 0) GhPickAct(g);
                }
                else if (p > 0 && GhNext() < 1 - Math.Exp(-dt * p / ((1 - p) * len))) GhLogin(g);
            }
            w.T = now;
            GhMeetStep();
            GhPartyStep(dt); PcSync(); MyStallTick(dt); GhOfferTick(dt); GhBossTick();
        }

        void GhLogin(GhLive g)
        {
            g.On = true; GhPickAct(g); PalOnline(g);
            if (g.Back) { g.Back = false; if (GhNext() < 0.8) GhSay(g, "tg", "back"); }
            else if (GhNext() < 0.1 + g.Def.Fun * 0.2) GhSay(g, "tg", "on");
        }

        void GhLogout(GhLive g, bool say)
        {
            if (say && g.Def.Kind != 3 && GhNext() < 0.08 + g.Def.Fun * 0.15) GhSay(g, "tg", "off");
            GhActEnd(g); g.On = false; g.Act = null; g.Stall = false;
        }

        /// <summary>Map luyện công (có bãi quái) và thành của thế giới đang mở, theo thứ tự cấp</summary>
        void GhMaps()
        {
            if (ghFieldMaps != null) return;
            ghFieldMaps = new List<MapDef>(); ghTowns = new List<MapDef>();
            foreach (var m in World.MAPS)
            {
                if (!World.Open(m.Id)) continue;
                if (m.Town == true) ghTowns.Add(m); else if (m.Camps != null && m.Camps.Count > 0) ghFieldMaps.Add(m);
            }
            ghFieldMaps.Sort((a, b) => a.Min != b.Min ? a.Min.CompareTo(b.Min) : string.CompareOrdinal(a.Id, b.Id));
        }

        /// <summary>Map luyện công hợp cấp (ngẫu nhiên trong các map gần cấp nhất); null nếu thế giới không có map nào</summary>
        MapDef GhFieldFor(double lvl)
        {
            GhMaps(); if (ghFieldMaps.Count == 0) return null;
            var fit = ghFieldMaps.FindAll(m => m.Min <= lvl + 2 && lvl <= m.Max + 5);
            if (fit.Count == 0) { MapDef best = null; double bd = double.MaxValue; foreach (var m in ghFieldMaps) { double dd = Math.Abs(m.Min - lvl); if (dd < bd) { bd = dd; best = m; } } return best; }
            return fit[(int)(GhNext() * fit.Count)];
        }

        /// <summary>
        /// Chọn việc: luyện công ở map hợp cấp, ngồi thành (bày bán, tán gẫu), đi phó bản (từ cấp 30); treo máy thì luôn luyện công. Có
        /// GiangHo.PICK_HERE phần chọn đúng map người chơi đang đứng (map luyện công hợp cấp, hoặc thành) để người chơi thấy người qua lại
        /// </summary>
        void GhPickAct(GhLive g)
        {
            var d = g.Def; double lv = g.S.Lvl, r = GhNext();
            GhMaps(); var here = Map?.Def;
            GhActEnd(g);
            string act = d.Kind == 3 ? "luyen" : r < 0.15 + d.Trade * 0.3 ? "thanh" : lv >= 30 && r < GiangHo.PHOBAN_P + d.Trade * 0.3 ? "phoban" : "luyen";
            bool fieldHere = here != null && here.Town != true && World.Open(here.Id) && here.Min <= lv + 3 && lv <= here.Max + 8;
            // Bot máu buôn bán đi dạo thành thì có lúc ngồi bày sạp, ngồi lâu gấp STALL_STAY lần, và hay chọn thành người chơi đang đứng hơn
            bool stall = act == "thanh" && d.Trade >= GiangHo.STALL_TRADE && GhNext() < GiangHo.STALL_P;
            if (act == "luyen") { var m = fieldHere && GhNext() < GiangHo.PICK_HERE ? here : GhFieldFor(lv); g.S.Map = m?.Id ?? World.HOME; }
            else if (act == "thanh")
                g.S.Map = here != null && here.Town == true && GhNext() < (stall ? GiangHo.PICK_HERE_STALL : GiangHo.PICK_HERE_TOWN) ? here.Id
                    : ghTowns.Count > 0 ? ghTowns[(int)(GhNext() * Math.Min(ghTowns.Count, 3))].Id : World.HOME;
            g.Act = act; g.ActT = GiangHo.ACT_MIN * 60 * (0.5 + GhNext());
            g.Stall = stall;
            if (g.Stall) { g.ActT *= GiangHo.STALL_STAY; g.Sign = GiangHoTalk.SIGN[(int)(GiangHo.DayRoll(d, Economy.DayOf(C.Epoch), 43) * GiangHoTalk.SIGN.Length)]; }
            // Bot ảo thực hơn (mục 14): phần trước đây là luyện công chia thêm làm nhiệm vụ, treo máy, đi đường, trồng cây, tụ tập (GhPickNew);
            // kiểu lịch treo máy chủ yếu treo máy. Chọn bằng RNG riêng (GhNextA) sau các lượt rút cũ, nên chuỗi ngẫu nhiên của lịch online, sạp,
            // phó bản không đổi; không bắt đầu được việc mới thì giữ luyện công như trên
            if (act != "luyen") return;
            // Có cây chưa thu ở thành nào đó thì có lúc về chăm cây (G5)
            var own = GhTreeOf(d.Id);
            if (own != null && GhNextA() < GiangHo.CAY_BACK_P) { GhTreeCall(g, own.P.Map); g.ActT = GiangHo.CAY_MIN * 60 * (0.5 + GhNextA()); return; }
            string nw = d.Kind == 3 ? (GhNextA() < GiangHo.TREO_KIND3 ? "treomay" : "luyen") : GhPickNew(g);
            if (nw != "luyen" && GhStartNew(g, nw)) return;
            // Vẫn luyện công: map người chơi đang đứng hợp cấp thì thêm LUYEN_HERE phần luyện ngay đó (bãi người chơi đông như trước khi có việc mới)
            if (fieldHere && g.S.Map != here.Id && GhNextA() < GiangHo.LUYEN_HERE) g.S.Map = here.Id;
        }

        /* ---------------- Chat ---------------- */

        void GhChatTick(double dt)
        {
            if (GhChatK <= 0) return;
            int on = GhOnline(); if (on == 0) return;
            double perMin = GiangHo.WorldPerMin(on) * GhChatK;
            if (GhNext() < dt * perMin * GiangHoThoai.TALK_K / 60) GhTalkWorld();
            if (GhNext() < dt * perMin * GiangHo.RAO_K / 60) GhTalkRao();
            if (GhNext() < dt * GiangHo.SYS_PER_MIN * Math.Min(1, on / 50.0) * GhChatK / 60) GhSysRandom();
            // Bot hiện thân đứng gần người chơi tán gẫu trên kênh Lân cận (bong bóng trên đầu)
            if (Pcs.Count >= 2 && GhNext() < dt * GiangHo.LN_PER_MIN * GhChatK / 60) { var a = PcNear(null, GiangHo.LN_R); if (a != null) GhSay(pcs[a.Id].G, "ln", "ln_chem"); }
        }

        /// <summary>Bot hiện thân còn sống trong r ô quanh người chơi (ngẫu nhiên, khác not); null nếu không có</summary>
        Actor PcNear(GhLive not, double r)
        {
            int n = 0; foreach (var a in Pcs) if (a.Hp > 0 && pcs[a.Id].G != not && Dist(a.X, a.Y, Player.X, Player.Y) < r) n++;
            if (n == 0) return null;
            int k = (int)(GhNext() * n);
            foreach (var a in Pcs) if (a.Hp > 0 && pcs[a.Id].G != not && Dist(a.X, a.Y, Player.X, Player.Y) < r && k-- == 0) return a;
            return null;
        }

        /// <summary>Bot online ngẫu nhiên, nghiêng về bot hài hước; treo máy hiếm khi nói. null nếu không ai</summary>
        GhLive GhPick(Func<GhLive, double> weight, GhLive not = null)
        {
            double sum = 0; foreach (var g in Gh) if (g.On && g != not) sum += weight(g);
            if (sum <= 0) return null;
            double x = GhNext() * sum;
            foreach (var g in Gh) { if (!g.On || g == not) continue; x -= weight(g); if (x <= 0) return g; }
            return null;
        }

        static double GhTalky(GhLive g) => g.Def.Fun * (g.Def.Kind == 3 ? 0.08 : 1);

        /// <summary>Món trên sạp, đơn thu mua đang được rao (để {item}, {gia}, {goods} khớp với sạp); null là rao món sinh tạm</summary>
        StallWare ghWare; StallOrder ghBuy;

        void GhTalkRao()
        {
            var g = GhPick(b => (0.1 + b.Def.Trade) * (b.Stall ? 3 : 1)); if (g == null) return;
            bool sell = GhNext() < 0.7;
            if (g.Stall)
            {
                if (sell) { var ws = StallWares(g.Def.Id)?.FindAll(w => w.Left > 0); if (ws != null && ws.Count > 0) ghWare = ws[(int)(GhNext() * ws.Count)]; }
                else { var bs = StallBuys(g.Def.Id)?.FindAll(b => b.Left > 0); if (bs != null && bs.Count > 0) ghBuy = bs[(int)(GhNext() * bs.Count)]; }
            }
            GhSay(g, "rb", sell ? "rb_ban" : "rb_mua");
            ghWare = null; ghBuy = null;
        }

        /// <summary>
        /// Bot nói một câu theo tình huống trên kênh; delay là giây chờ trước khi gõ. Lời đáp (reply) cộng thêm thời gian gõ theo tốc độ gõ
        /// của bot, mang to là bot bị nói tới và depth là lượt trong chuỗi cãi nhau
        /// </summary>
        void GhSay(GhLive g, string chan, string sit, double delay = 0, string[] pool = null, bool reply = false, GhLive to = null, int depth = 0)
        {
            ghTalking++; try { GhSay0(g, chan, sit, delay, pool, reply, to, depth); } finally { ghTalking--; }
        }

        void GhSay0(GhLive g, string chan, string sit, double delay, string[] pool, bool reply, GhLive to, int depth)
        {
            // Hội thoại có mạch: tình huống gắn chủ đề thì lời đáp lấy câu cùng chủ đề (trừ chuỗi cãi nhau, kênh Mật)
            string topic = to == null && chan != "mat" && !GiangHoTalk.ARGUE.Contains(sit) && GiangHoThoai.SIT_TOPIC.TryGetValue(sit, out var tp0) ? tp0 : null;
            string tinh = GhTinh(g), kind = "cu", lineTinh = null, text = null;
            if (pool == null)
            {
                // Câu riêng của tính cách, hay câu mở cùng chủ đề trong kho mới theo tính cách người nói
                GhLine[] tp = null; GhLine picked = null;
                if (GiangHoThoaiGen.TINH.TryGetValue(tinh, out var td) && td.TryGetValue(sit, out var arr) && GhNext() < GiangHoThoai.TINH_P) { tp = arr; kind = "tinh"; }
                else if (topic != null && GiangHoThoai.SIT_USE_TOPIC.Contains(sit) && GhNext() < GiangHoThoai.TOPIC_MO_P) { tp = GhPoolFor(topic, "mo", tinh, false); kind = "chude"; }
                if (tp != null) text = GhComposeT(g, chan, sit, () => (picked = GhPickLine(tp, tinh))?.T);
                if (text != null) lineTinh = kind == "tinh" ? tinh : picked?.Tinh == null ? null : string.Join(",", picked.Tinh);
                else kind = "cu";
            }
            if (text == null)
            {
                pool = pool ?? (GiangHoTalk.SAY.TryGetValue(sit, out var p) ? p : null) ?? (GiangHoTalk.REPLY.TryGetValue(sit, out var q) ? q : null);
                if (pool == null) return;
                text = GhCompose(g, chan, sit, pool); if (text == null) return;
            }
            string fix = null;
            if (GhNext() < GiangHo.TYPO_P && g.Def.Type != 0) text = GiangHoTalk.Typo(text, GhNext, out fix);
            double at = ghClock + delay + (reply ? text.Length / g.Def.Cps : 0);
            ghQ.Add(new GhMsg
            {
                At = at, Who = g, Chan = chan, Text = text, Tag = sit, To = to, Depth = reply ? Math.Max(1, depth) : 0,
                Topic = topic, Act = topic != null ? "mo" : null, Kind = kind, LineTinh = lineTinh, N = ghN, Ctx = ghCtx,
            });
            if (fix != null) ghQ.Add(new GhMsg { At = at + 1.5 + GhNext() * 2.5, Who = g, Chan = chan, Text = "*" + fix, Depth = 1 });
        }

        /// <summary>
        /// Ghép câu: chọn mẫu bot chưa dùng gần đây, chọn nhánh, điền chỗ trống, thêm chửi thề viết tắt (bot cay cú), đuôi câu (bot hài hước),
        /// áp kiểu gõ; câu trùng một câu gần đây của kênh hay chứa từ cấm thì thử lại. null nếu không ghép được
        /// </summary>
        string GhCompose(GhLive g, string chan, string sit, string[] pool) => GhComposeT(g, chan, sit, () => pool[(int)(GhNext() * pool.Length)]);

        /// <summary>Như GhCompose, mẫu lấy từ hàm bốc (kho mới bốc theo tính cách; cảnh đưa đúng một mẫu)</summary>
        string GhComposeT(GhLive g, string chan, string sit, Func<string> pick, bool hardTpl = false)
        {
            var d = g.Def;
            if (!ghRecent.TryGetValue(chan, out var recent)) ghRecent[chan] = recent = new Queue<string>();
            for (int tries = 0; tries < 8; tries++)
            {
                ghTenPick = null; ghSect2Pick = null;
                var tpl = pick(); if (tpl == null) continue;
                if (tries < 5 && g.Used.Contains(tpl)) continue;
                // Mẫu vừa có người khác dùng trên kênh thì thử mẫu khác (hai người liền nhau nói cùng một mẫu nghe như máy)
                if ((hardTpl || tries < 5) && GhTplRecent(chan, tpl)) continue;
                var s = GiangHoTalk.Fill(GiangHoTalk.Expand(tpl, GhNext), k => GhVal(g, k));
                if (s == null) continue;
                bool salty = sit == "cay" || sit == "khia" || sit == "khia_fail";
                // Tốt bụng, gà mờ, thầy bói, con buôn không chửi thề (giữ giọng của tính cách)
                if (salty && GiangHoThoai.Swears(GhTinh(g)) && GhNext() < d.Salty * 0.6)
                    s = GhNext() < 0.5 ? GiangHoTalk.SWEAR_PRE[(int)(GhNext() * GiangHoTalk.SWEAR_PRE.Length)] + " " + s
                                       : s + " " + GiangHoTalk.SWEAR_POST[(int)(GhNext() * GiangHoTalk.SWEAR_POST.Length)];
                s = GiangHoTalk.Style(s, d.Type, GhNext);
                if (sit == "cay" && d.Salty > 0.7 && GhNext() < 0.35) s = s.ToUpperInvariant();
                // Biểu cảm JX2 theo ý câu (gắn sau cùng để kiểu gõ không đổi hoa thường của mã), không thì đuôi câu chữ
                bool dg = sit.StartsWith("dg_");
                if (GiangHoTalk.EMO.TryGetValue(sit, out var em) && GhNext() < (dg ? GiangHo.AUC_EMO_P : 0.2 + d.Fun * 0.4))
                {
                    var e = em[(int)(GhNext() * em.Length)]; s += " " + e;
                    if ((sit == "cay" || sit == "cai" || sit == "ks_bi") && d.Salty > 0.6 && GhNext() < 0.35) s += " " + e;
                    // Câu đấu giá: có lúc thêm một mã khác cho vui
                    if (dg && GhNext() < GiangHo.AUC_EMO2_P + 0.3 * d.Fun) { var e2 = em[(int)(GhNext() * em.Length)]; if (e2 != e) s += " " + e2; }
                    if (sit == "dg_rao" && GhNext() < GiangHo.AUC_RAO_PRE_P) s = GiangHoTalk.DG_RAO_PRE[(int)(GhNext() * GiangHoTalk.DG_RAO_PRE.Length)] + " " + s;
                }
                else if (GhNext() < d.Fun * 0.25 && !sit.StartsWith("rb")) s += " " + GiangHoTalk.TAIL[(int)(GhNext() * GiangHoTalk.TAIL.Length)];
                if (!GiangHoTalk.Clean(s)) continue;
                var key = ChatCmd.Fold(s);
                if (recent.Contains(key)) continue;
                recent.Enqueue(key); while (recent.Count > GiangHo.RECENT) recent.Dequeue();
                GhTplNote(chan, tpl);
                g.Used.Add(tpl); while (g.Used.Count > 6) g.Used.RemoveAt(0);
                return s;
            }
            return null;
        }

        /// <summary>Giá trị một chỗ trống trong mẫu câu; null là không điền được (chọn mẫu khác)</summary>
        string GhVal(GhLive g, string k)
        {
            if (GhValX(g, k, out var xv)) return xv;
            var d = g.Def; double lv = Math.Floor(g.S.Lvl);
            switch (k)
            {
                case "map": { var m = World.Open(g.S.Map) && World.MAP[g.S.Map]?.Town != true ? World.MAP[g.S.Map] : GhFieldFor(lv); return m?.Name; }
                case "boss": return GhBoss(lv);
                case "lvl": return Js.Num(lv);
                case "n": return Js.Num(ghN >= 0 ? ghN : 10 + Math.Floor(GhNext() * 6));
                case "cho": return g.Stall && World.MAP.Has(g.S.Map ?? "") ? World.MAP[g.S.Map].Name : null;
                case "ten": { var o = ghTarget != null && ghTarget != g ? ghTarget : GhPick(b => 1, g); return o?.Def.Name; }
                case "name": return d.Name;
                // Việc nhiệm vụ bot đang làm, NPC của bước (câu nv_lam)
                case "quest": return g.Q?.Def.Name;
                case "npc": { var id = GhQuestNpc(g); return id != null ? World.Npc(id)?.Name : null; }
                case "me": return C.Name;
                case "sect": return Skills.SECTS[d.Sect]?.Name;
                case "sect2":
                {
                    if (ghPty?.NeedSect != null) return Skills.SECTS[ghPty.NeedSect]?.Name;
                    var js = Skills.OPEN; if (js.Length < 2) return null;
                    string s; do s = js[(int)(GhNext() * js.Length)]; while (s == d.Sect);
                    return Skills.SECTS[s]?.Name;
                }
                case "tier": return Js.Num(ghPty != null ? ghPty.Tier : TangKiem.DefaultTier(lv));
                case "goods": return ghBuy != null ? (ghBuy.Goods == "iron" ? "tinh thiết" : ItemLooks.Goods(ghBuy.Goods)?.Name) : GiangHoTalk.GOODS[(int)(GhNext() * GiangHoTalk.GOODS.Length)];
                case "item":
                    // Bot đang bày sạp rao đúng món trên sạp (giá cùng giá sạp), bot khác rao món sinh tạm
                    if (ghWare != null) return ghWare.It != null ? Items.ItemName(ghWare.It) + Items.PlusTag(ghWare.It) : ItemLooks.Goods(ghWare.Goods)?.Name;
                    ghItem = GhMakeItem(g); return ghItem == null ? null : Items.ItemName(ghItem) + Items.PlusTag(ghItem);
                // Đấu giá: lô đang được nói tới, giá của câu, giờ mở phiên của lô
                case "mon": return ghLot != null ? AucName(ghLot) : null;
                case "gio": return ghLot != null ? AucHourMin(ghLotAt) : null;
                case "gia":
                    if (ghLot != null) return GiangHoTalk.Price(ghLotPrice, d.Type);
                    if (ghWare != null) return GiangHoTalk.Price(ghWare.Price, d.Type);
                    return ghItem == null ? null : GiangHoTalk.Price(Math.Max(Economy.DONG_PER_BAC, Items.SellPrice(ghItem) * GiangHo.PRICE_K * (0.7 + d.Trade * 0.9)), d.Type);
            }
            return null;
        }

        /// <summary>Món đồ hợp cấp, phái, giới tính của bot (để rao bán, khoe); RNG riêng nên không đụng chuỗi đồ rơi</summary>
        Item GhMakeItem(GhLive g)
        {
            var d = g.Def; double lv = Math.Max(1, Math.Floor(g.S.Lvl)), r = GhNext();
            double q = r < 0.03 ? 4 : r < 0.25 ? 3 : r < 0.7 ? 2 : 1;
            var it = Items.MakeItem(ghTalking > 0 ? GhTR : GhR, ghItemId++, d.Sect, lv, q);
            Items.ApplyJx2(it, d.Female ? "nu" : "nam", d.Branch, true);
            it.Plus = GiaCho.RollPlus(it, GhNext());
            return it;
        }

        /// <summary>Tên một boss map gần cấp bot</summary>
        string GhBoss(double lv)
        {
            GhMaps(); var fit = ghFieldMaps.FindAll(m => m.Boss != null && Math.Abs(m.Boss.Lvl - lv) <= 15);
            if (fit.Count == 0) fit = ghFieldMaps.FindAll(m => m.Boss != null);
            if (fit.Count == 0) return null;
            var b = fit[(int)(GhNext() * fit.Count)].Boss;
            return World.MOBS.Has(b.Mob) ? World.MOBS[b.Mob].Name : null;
        }

        /// <summary>Thông báo hệ thống do bot gây ra: mốc cấp, cường hóa, qua ải cuối Tàng Kiếm; bot khác có thể vào chúc hay cà khịa</summary>
        void GhSys(GhLive g, string kind) { ghTalking++; try { GhSys0(g, kind); } finally { ghTalking--; } }

        void GhSys0(GhLive g, string kind)
        {
            if (GhChatK <= 0) return;
            string[] pool; string tag = "ht_ok";
            switch (kind)
            {
                case "lvl": pool = GiangHoTalk.SYS_LVL; break;
                case "tk": pool = GiangHoTalk.SYS_TK; break;
                case "enh_ok": pool = GiangHoTalk.SYS_ENH_OK; break;
                default: pool = GiangHoTalk.SYS_ENH_FAIL; tag = "ht_fail"; break;
            }
            // Cấp đích +10..+15 (engine chỉ báo toàn server từ +10), cấp cao hiếm hơn; thất bại thì món rớt về +0, hay +7, +10 khi đã định hồn
            // (GiaCho.SysOk, SysFail; về +10 chỉ khi cấp đích từ +11)
            double n = GiaCho.SysOk(GhNext()), m = GiaCho.SysFail(GhNext()); if (m >= n) m = 7;
            // Tên món không kèm số cường hóa cũ (câu đã nói +n, rớt về +m)
            var text = GiangHoTalk.Fill(pool[(int)(GhNext() * pool.Length)], k => k == "n" ? Js.Num(n) : k == "m" ? Js.Num(m)
                : k == "item" ? Items.ItemName(GhMakeItem(g)) : GhVal(g, k));
            if (text == null) return;
            // Hội thoại có mạch: thông báo gắn chủ đề, bot khác đáp bằng câu ai_* của chủ đề (người của sự kiện là bot g)
            string topic = kind == "lvl" ? "caycap" : kind == "tk" ? "phoban" : "cuonghoa";
            double nn = kind == "lvl" ? Math.Floor(g.S.Lvl) : kind == "tk" ? 5 : n;
            GhSysTopic(text, topic, tag == "ht_fail" ? "ai_fail" : "ai_ok", nn, g);
        }

        void GhSysRandom()
        {
            var g = GhPick(b => b.S.Lvl >= 30 ? 1 : 0); if (g == null) return;
            double r = GhNext();
            // Qua ải cuối Tàng Kiếm do đội bot thật báo (Game.GiangHo.Party.cs), ở đây chỉ còn cường hóa
            GhSys(g, r < 0.5 ? "enh_ok" : "enh_fail");
        }

        /// <summary>Gửi tin ra nhật ký (tone là kênh: tg Thế giới, rb Rao bán, ht Hệ thống), rồi có thể hẹn một bot khác đáp</summary>
        void GhSend(GhMsg m)
        {
            // Trần cứng mỗi phút của kênh Thế giới (chủ dự án 26/12/2026: tối đa 20 câu): quá thì bỏ câu của bot
            if (m.Who != null && m.Chan == "tg" && GhSentLast("tg") >= GiangHoThoai.CAP_HARD) return;
            Log(m.Chan == "ht" || m.Who == null ? m.Text : m.Who.Def.Name + ": " + m.Text, m.Chan);
            if (m.Who != null && m.Chan != "rb" && m.Chan != "ht") PcSaid(m.Who, m.Text);
            GhNoteSent(m); GhTraceAdd(m);
            if (m.Topic != null && m.Act != null) { GhTopicReply(m); return; }
            if (m.Tag == null) return;
            string chan = m.Chan == "ht" ? "tg" : m.Chan;
            double wait = GiangHo.REPLY_MIN + GhNext() * (GiangHo.REPLY_MAX - GiangHo.REPLY_MIN);
            // Cãi nhau: người bị cà khịa (To) có thể cãi lại, đổi lượt, càng về sau càng dễ bỏ; lượt cuối là câu bỏ đi
            if (m.To != null && GiangHoTalk.ARGUE.Contains(m.Tag))
            {
                if (m.Depth >= GiangHoTalk.ARGUE_MAX || !m.To.On || m.Who == null) return;
                if (GhNext() >= (0.75 - 0.1 * m.Depth) * (0.35 + m.To.Def.Salty)) return;
                bool end = m.Depth >= GiangHoTalk.ARGUE_MAX - 1 || GhNext() < 0.12 + 0.1 * m.Depth;
                ghTarget = m.Who;
                GhSay(m.To, chan, end ? "cai_end" : "cai", wait * 0.6, null, true, end ? null : m.Who, m.Depth + 1);
                ghTarget = null;
                return;
            }
            // Người ngoài đáp câu gốc (chỉ câu tự nói hay thông báo, không đáp lời đáp); kênh Lân cận thì người đáp phải đứng gần
            if (m.Depth > 0 || !GiangHoTalk.REPLY_OF.TryGetValue(m.Tag, out var sits) || GhNext() >= GiangHo.REPLY_P) return;
            GhLive by;
            if (chan == "ln") { var a = PcNear(m.Who, GiangHo.LN_R); by = a == null ? null : pcs[a.Id].G; }
            else by = GhPick(GhTalky, m.Who);
            if (by == null) return;
            var sit = sits[(int)(GhNext() * sits.Length)];
            ghTarget = m.Who;
            GhSay(by, chan, sit, wait, null, true, GiangHoTalk.ARGUE.Contains(sit) ? m.Who : null, 1);
            ghTarget = null;
        }

        /* ---------------- Người chơi nói, sự kiện của người chơi ---------------- */

        /// <summary>Câu người chơi gõ không phải lệnh (Game.Chat): hiện bong bóng, bot được nhắc tên thì đáp, không thì có lúc vài bot đáp theo ý câu</summary>
        void GhHear(string text) { ghTalking++; try { GhHear0(text); } finally { ghTalking--; } }

        void GhHear0(string text)
        {
            meSay = text; meSayT = GiangHo.BUBBLE_S + text.Length * GiangHo.BUBBLE_PER_CHAR;
            if (Gh.Count == 0) return;
            // Vừa có tin tuyển đội Tàng Kiếm mà người chơi gõ "+1", "cho vào"… thì xin vào đội đó
            if (GhTryJoin(text) || GhChatK <= 0) return;
            string sit = GhIntent(text), t = " " + ChatCmd.Fold(text) + " ";
            // Bot được nhắc tên (tên dài nhất khớp trọn chữ) đáp riêng
            GhLive named = null; int best = 0;
            foreach (var g in Gh) { if (!g.On) continue; var fn = ChatCmd.Fold(g.Def.Name); if (fn.Length > best && t.Contains(" " + fn + " ")) { named = g; best = fn.Length; } }
            if (named != null) { GhMet(named, "trò chuyện"); if (sit == "rep_bot") GhBargain(named, "tg"); else GhSay(named, "tg", sit ?? "rep_ten", 1 + GhNext() * 3, null, true); return; }
            // Hội thoại có mạch: câu có chữ khớp chủ đề hay nhắc tên phái thì bot đáp đúng chủ đề đó
            if ((sit == null || sit == "rep_hoi") && GhHearTopic(text, sit == "rep_hoi")) return;
            if (sit == "rep_bot") sit = "rep_ban";
            if (sit == null) { if (GhNext() < 0.25) { var by = GhPick(GhTalky); if (by != null) GhSay(by, "tg", "rep", 2 + GhNext() * 4, null, true); } return; }
            Func<GhLive, double> w = sit == "rep_chui" ? (Func<GhLive, double>)(b => b.Def.Salty * b.Def.Salty) : sit == "rep_ban" || sit == "rep_mua" ? (b => b.Def.Trade) : (Func<GhLive, double>)GhTalky;
            int n = sit == "rep_chao" && GhNext() < 0.4 ? 2 : 1; GhLive last = null;
            for (int i = 0; i < n; i++) { var by = GhPick(w, last); if (by == null) break; GhSay(by, "tg", sit, 1.5 + GhNext() * 4 + i * 2, null, true); last = by; }
        }

        /// <summary>Ý của câu người chơi: chào, chửi, cảm ơn, rủ đội, bán, mua, hỏi; null là chuyện phiếm</summary>
        static string GhIntent(string text)
        {
            var low = (text ?? "").ToLowerInvariant(); var t = " " + ChatCmd.Fold(text) + " ";
            bool has(params string[] ws) { foreach (var w in ws) if (t.Contains(" " + w + " ")) return true; return false; }
            if (has("bot", "bot di", "bot chut", "giam gia", "re hon", "mac ca", "bot gia")) return "rep_bot";
            if (has("chao", "hello", "hi", "alo", "xin chao", "hey")) return "rep_chao";
            if (has("ga", "ngu", "noob", "dot", "non", "kem", "vl", "vcl", "dm")) return "rep_chui";
            if (has("cam on", "thanks", "thank", "tks", "thx")) return "rep_camon";
            if (has("pt", "to doi", "tk", "tang kiem", "di cung", "nhom", "party")) return "rep_pt";
            if (low.Contains("bán") || has("ban do", "can ban", "xa kho")) return "rep_ban";
            if (has("mua", "can mua", "thu mua")) return "rep_mua";
            if (low.Contains("?") || has("sao", "lam sao", "o dau", "the nao", "la gi", "cach", "hoi")) return "rep_hoi";
            return null;
        }

        /// <summary>Nhắn riêng "@tên nội dung": bot (tên dài nhất khớp phần đầu) đáp trên kênh Mật; true nếu câu là nhắn riêng</summary>
        bool GhWhisper(string text) { ghTalking++; try { return GhWhisper0(text); } finally { ghTalking--; } }

        bool GhWhisper0(string text)
        {
            if (Gh.Count == 0 || text.Length < 2 || text[0] != '@') return false;
            var t = ChatCmd.Fold(text.Substring(1)); GhLive to = null; int best = 0;
            foreach (var g in Gh) { var fn = ChatCmd.Fold(g.Def.Name); if (fn.Length > best && (t == fn || t.StartsWith(fn + " "))) { to = g; best = fn.Length; } }
            // Chủ sạp ủy thác ở thành này: tự trả lời rằng đang ủy thác
            foreach (var g in offById.Values) { var fn = ChatCmd.Fold(g.Def.Name); if (fn.Length > best && (t == fn || t.StartsWith(fn + " "))) { to = g; best = fn.Length; } }
            if (to == null) { Log("Không có ai tên như vậy trong giang hồ.", "info"); return true; }
            if (IsOff(to.Def.Id))
            {
                var ws = text.Substring(1).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); int sk = to.Def.Name.Split(' ').Length;
                Log($"Gửi {to.Def.Name}: {(ws.Length > sk ? string.Join(" ", ws, sk, ws.Length - sk) : "")}", "mat");
                Log($"{to.Def.Name}: {GiangHoTalk.OFF_REPLY[0]}", "mat"); return true;
            }
            // Nội dung là các chữ sau tên (tên có bao nhiêu chữ thì bỏ bấy nhiêu chữ đầu)
            var words = text.Substring(1).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int skip = to.Def.Name.Split(' ').Length;
            string msg = words.Length > skip ? string.Join(" ", words, skip, words.Length - skip) : "";
            Log($"Gửi {to.Def.Name}: {msg}", "mat");
            if (!to.On) { Log($"{to.Def.Name} không online.", "info"); return true; }
            // Người đang hỏi mua đồ của mình thì câu nhắn lại là câu trả lời giao dịch, không bao giờ bị lờ
            if (Offer != null && Offer.Bot == to.Def.Id) { GhFrChat(to); GhMet(to, "nhắn riêng"); GhTradeReply(to, msg); return true; }
            if (GhNext() < 0.12 + to.Def.Fun * 0.05 && !IsPal(to)) return true;  // có lúc lờ đi như người thật (hảo hữu thì luôn đáp)
            GhFrChat(to); GhMet(to, "nhắn riêng");
            var why = GhIntent(msg);
            if (why == "rep_bot") GhBargain(to, "mat"); else GhSay(to, "mat", why ?? "rep_mat", 1.5 + GhNext() * 4, null, true);
            return true;
        }

        /// <summary>
        /// Sự kiện của người chơi: chết (bot đứng gần có lúc cười trên kênh Lân cận), lên cấp mốc 10, hạ trùm, cường hóa từ +12 (thông báo hệ
        /// thống, bot chúc hay cà khịa). Cường hóa: n là cấp mới khi thành công, cấp đích khi thất bại; m là cấp của món sau khi thất bại
        /// </summary>
        void GhReact(string kind, string what = null, double n = 0, double m = 0) { ghTalking++; try { GhReact0(kind, what, n, m); } finally { ghTalking--; } }

        void GhReact0(string kind, string what, double n, double m)
        {
            if (Gh.Count == 0 || GhChatK <= 0) return;
            string text = null, tag = "ht_me_ok", topic = null;
            switch (kind)
            {
                case "chet":
                    {
                        var a = PcNear(null, GiangHo.LN_R);
                        if (a != null && GhNext() < 0.35 + pcs[a.Id].G.Def.Fun * 0.4) GhSay(pcs[a.Id].G, "ln", "cuoi_chet", 1 + GhNext() * 2, null, true);
                        return;
                    }
                case "lvl": if (n < 20 || n % 10 != 0) return; text = $"Chúc mừng {C.Name} đạt cấp {Js.Grp(n)}!"; topic = "caycap"; break;
                case "boss": text = $"{C.Name} đã hạ {what}!"; topic = "bossmap"; break;
                case "enh_ok": if (n < 12) return; text = $"{C.Name} cường hóa {what} lên +{Js.Grp(n)} thành công!"; topic = "cuonghoa"; break;
                case "enh_fail": if (n < 12) return; text = m < n - 1 ? $"{C.Name} cường hóa {what} lên +{Js.Grp(n)} thất bại, món đồ rớt về +{Js.Grp(m)}." : $"{C.Name} cường hóa {what} lên +{Js.Grp(n)} thất bại, món đồ vẫn giữ +{Js.Grp(m)}."; tag = "ht_me_fail"; topic = "cuonghoa"; break;
                default: return;
            }
            // Hội thoại có mạch: bot đáp bằng câu ai_* của chủ đề, rồi mạch kênh Thế giới sang chủ đề đó
            GhSysTopic(text, topic, tag == "ht_me_fail" ? "ai_fail" : "ai_ok", kind == "enh_fail" ? n : kind == "boss" ? -1 : n, null, kind == "boss" ? what : null);
        }

        /// <summary>Bot vừa nói (Thế giới, Lân cận, Mật): bot đang hiện thân thì hiện bong bóng trên đầu</summary>
        void PcSaid(GhLive g, string text)
        {
            foreach (var kv in pcs) if (kv.Value.G == g) { kv.Value.Bubble = text; kv.Value.BubbleT = GiangHo.BUBBLE_S + text.Length * GiangHo.BUBBLE_PER_CHAR; return; }
        }

        /// <summary>Lệnh chat "online": số người online, mười hai người cấp cao nhất kèm phái, cấp, nơi đang ở</summary>
        void GhList()
        {
            if (Gh.Count == 0) { Log("Giang hồ chưa mở.", "info"); return; }
            var on = Gh.FindAll(g => g.On);
            on.Sort((a, b) => b.S.Lvl != a.S.Lvl ? b.S.Lvl.CompareTo(a.S.Lvl) : string.CompareOrdinal(a.Def.Id, b.Def.Id));
            Log($"Đang online {on.Count}/{Gh.Count} người.", "info");
            for (int i = 0; i < on.Count && i < 12; i++)
            {
                var g = on[i]; var map = World.MAP.Has(g.S.Map ?? "") ? World.MAP[g.S.Map].Name : "";
                string act = GhActName(g);
                Log($"  {g.Def.Name}: {Skills.SECTS[g.Def.Sect].Name}, cấp {Js.Grp(Math.Floor(g.S.Lvl))}, {act}{(g.Act == "phoban" || map == "" ? "" : " ở " + map)}", "info");
            }
        }
    }
}
