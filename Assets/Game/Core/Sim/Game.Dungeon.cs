// Phó bản Tàng Kiếm Sơn Trang (Data/TangKiem.cs, TangKiemGen.cs; chủ dự án 22/12/2026). Vào ở Sứ giả Tàng Kiếm hoặc chat "đi tàng kiếm":
// đội từ 5 người, 5 hệ phái, cấp 50; mỗi ngày 7 lượt, lượt đầu miễn phí, sau đó tốn một Anh Hùng Thiếp. Ải dùng chính map mẫu JX2
// (jx901…), mỗi lần vào dựng lại quái từ đầu. Đã mở ải 1 Sơn Môn, 2 Đại Viện, 3 Hậu Hoa Viên; qua ải thì chọn sang ải kế hay về thành.
// Trong ải chết không mất kinh nghiệm, hồi sinh tại chỗ miễn phí; về thành, đổi map, hết 30 phút là ra khỏi phó bản. Không lưu: thoát
// game giữa ải thì lần sau vào lại ở thành (lượt đã tính).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Trạng thái một lượt phó bản đang chạy</summary>
    public sealed class DungeonState
    {
        /// <summary>Lvl là mức Tàng Kiếm (30, 40, 50, 60): cấp của mọi quái, boss trong ải và mốc tính thưởng</summary>
        public string Id; public int Stage; public double Lvl;
        /// <summary>Giây còn lại của ải; qua ải rồi thì là giây chờ chọn sang ải kế (hết thì về thành)</summary>
        public double Left;
        /// <summary>Quái đã hạ trong ải, Chó canh, Gia đinh (kể cả phẫn nộ)</summary>
        public int Kills, DogKills, GiaDinh, AngryAt, KillsAtBoss;
        public bool BossUp, BossRage, Done;
        public double BossId, ChaosT; public int NextKnock;
        /// <summary>Chiêu theo mốc máu kế tiếp của boss (TangKiem.BOSS_STEPS)</summary>
        public int NextStep;
        /// <summary>Ải 2: đang chờ đội trưởng chọn ("noiquan") và giây còn lại; đang tìm kiếm; số Giáo đầu đã hạ, mốc bắt đầu rơi, mốc chắc chắn ra</summary>
        public string Ask; public double AskT; public bool Search; public int GiaoDau, SearchAt, SureAt;
        /// <summary>Ải 2: thanh kiếm đã tìm được ("dulong", "bichtam")</summary>
        public string Found;
        /// <summary>Ải 3: Lão bộc đã gọi ra, đã hạ, nhiều nhất từng đứng cùng lúc; số lần giẫm luống hoa</summary>
        public int LaoBocCalled, LaoBoc, LaoBocPeak, Flower;
        public string Back; public Pt BackAt;
        internal List<DungeonPoint> Points = new List<DungeonPoint>();
        internal HashSet<double> Mine = new HashSet<double>(), Counted = new HashSet<double>(), LaoBocIds = new HashSet<double>();
        internal int[] LaoBocOrder; internal bool InFlower;
    }
    sealed class DungeonPoint { public TkSpawn S; public double Mob; public double Wait; public int Count; }

    public partial class Game
    {
        /// <summary>Phó bản đang chạy; null khi không ở trong phó bản</summary>
        public DungeonState Dungeon;
        Rng dunRng;
        Rng DunRng => dunRng ?? (dunRng = new Rng(0xd06e + nid));

        /// <summary>Số Anh Hùng Thiếp đang có (cả bản khóa)</summary>
        public double TicketCount() => Math.Max(0, C.Mats[Shops.MatKey(TangKiem.TICKET, true)]) + Math.Max(0, C.Mats[Shops.MatKey(TangKiem.TICKET, false)]);
        /// <summary>Số lượt Tàng Kiếm đã vào hôm nay</summary>
        public double TangKiemToday => C.Daily.Tk;

        /// <summary>Lý do không vào được Tàng Kiếm mức tier (TangKiem.TIERS; 0 là mức mặc định theo cấp người chơi); null là vào được</summary>
        public string TangKiemWhy(double tier = 0)
        {
            if (tier <= 0) tier = TangKiem.DefaultTier(C.Lvl);
            if (!TangKiem.IsTier(tier)) return "Chỉ có Tàng Kiếm 30, 40, 50 và 60.";
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null) return "Đang thử võ công, kết thúc thử rồi hãy vào.";
            if (!Town || Duel != null) return "Phải đứng trong thành mới vào được.";
            if (Allies.Count + 1 < TangKiem.MIN_PARTY) return $"Cần đội từ {TangKiem.MIN_PARTY} người (gõ \"pt đi tàng kiếm\" để lập đội).";
            var sects = new HashSet<string>(); if (C.Sect != "tanthu") sects.Add(C.Sect);
            foreach (var a in Allies) sects.Add(AllyDef(a).Sect);
            if (sects.Count < TangKiem.MIN_SECTS) return $"Đội cần đủ {TangKiem.MIN_SECTS} hệ phái khác nhau (đang có {sects.Count}).";
            if (C.Lvl < tier) return $"{TangKiem.TierName(tier)} cần cấp {Js.Num(tier)} trở lên.";
            foreach (var a in Allies) if (a.Lvl < tier) return $"{a.Name} chưa tới cấp {Js.Num(tier)} để vào {TangKiem.TierName(tier)}.";
            if (C.Daily.Tk >= TangKiem.DAILY_MAX) return $"Hôm nay đã vượt ải {TangKiem.DAILY_MAX} lượt, mai hãy quay lại.";
            if (C.Daily.Tk >= 1 && TicketCount() < 1) return "Lượt thứ hai trở đi trong ngày cần một Tàng Kiếm Anh Hùng Thiếp (bán ở Ngự Các).";
            return null;
        }

        /// <summary>Vào ải 1 Tàng Kiếm Sơn Trang mức tier (0 là mức mặc định) cùng cả đội</summary>
        public bool EnterTangKiem(double tier = 0)
        {
            if (tier <= 0) tier = TangKiem.DefaultTier(C.Lvl);
            var why = TangKiemWhy(tier); if (why != null) { Log(why, "bad"); return false; }
            // Lượt thứ hai trở đi trong ngày: nộp một thiếp, thiếp khóa trước
            if (C.Daily.Tk >= 1)
            {
                var m = C.Mats; string lk = Shops.MatKey(TangKiem.TICKET, true), fk = Shops.MatKey(TangKiem.TICKET, false);
                if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
                Log("Đã nộp một Tàng Kiếm Anh Hùng Thiếp.", "info");
            }
            C.Daily.Tk++;
            var d = new DungeonState { Id = "tangkiem", Stage = 1, Lvl = tier, Back = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y) };
            Stop(); Channel = null;
            EnterStage(d, 1);
            Log($"Lượt thứ {Js.Num(C.Daily.Tk)}/{TangKiem.DAILY_MAX} hôm nay. Giới hạn 30 phút mỗi ải.", "info");
            return true;
        }

        /// <summary>Đưa cả đội vào map của ải st, dựng quái, đặt lại đồng hồ</summary>
        void EnterStage(DungeonState d, int st)
        {
            d.Stage = st;
            var e = TangKiemGen.ENTRY.TryGetValue(st, out var ep) ? new Pt(ep[0], ep[1]) : null;
            Dungeon = null; Enter(TangKiemGen.MAP[st], e); Dungeon = d;
            // Sang ải mới: đồng đội đứng dậy đủ máu
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            StartStage(d);
            Log($"Vào {TangKiem.TierName(d.Lvl)}, ải {st} {TangKiem.STAGE_NAME[st]}: {StageGoal(st)}", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        static string StageGoal(int st) => st == 1 ? $"đánh bại {TangKiem.ST1_KILLS} Gia đinh để gọi Tổng quản ngoại viện."
            : st == 2 ? "nói chuyện với Tổng quản nội viện, rồi đánh bại ông ta."
            : st == 3 ? $"đánh bại {TangKiem.LAOBOC_N} Lão bộc (cứ {TangKiem.LAOBOC_PER} Gia đinh gọi một Lão bộc), rồi đánh bại Đại tiểu thư. Đừng giẫm lên luống hoa."
            : "";

        void StartStage(DungeonState d)
        {
            d.Left = TangKiem.STAGE_CYCLES * TangKiem.CYCLE; d.Kills = d.DogKills = d.GiaDinh = 0; d.BossUp = d.BossRage = d.Done = false; d.BossId = 0; d.NextKnock = 95;
            d.NextStep = 0; d.Ask = null; d.Search = false; d.GiaoDau = 0; d.Found = null; d.LaoBocCalled = d.LaoBoc = d.LaoBocPeak = d.Flower = 0;
            d.AngryAt = (int)DunRng.Int(TangKiem.ANGRY_LO, TangKiem.ANGRY_HI);
            d.Points.Clear(); d.Mine.Clear(); d.Counted.Clear(); d.LaoBocIds.Clear();
            if (d.Stage == 2) { d.Ask = "noiquan"; d.AskT = TangKiem.ASK_WAIT; Log($"Tổng quản nội viện: {TangKiem.NOIQUAN_SAY}", "quest"); }
            if (d.Stage == 3)
            {
                int n = TangKiemGen.POS.TryGetValue(3, out var pp) ? pp.Length / 2 : 0; d.LaoBocOrder = new int[n];
                for (int i = 0; i < n; i++) d.LaoBocOrder[i] = i;
                for (int i = n - 1; i > 0; i--) { int j = (int)DunRng.Int(0, i); var t = d.LaoBocOrder[i]; d.LaoBocOrder[i] = d.LaoBocOrder[j]; d.LaoBocOrder[j] = t; }
                d.InFlower = false; TangKiemGen.TRAP.TryGetValue(3, out var tr);
                // Luống hoa trong lưới ô của map là ô chặn; đổi thành 2: đi lên được (va chạm chỉ chặn ô 1) nhưng A* vẫn đi vòng, nên chỉ
                // người chơi tự bước vào mới giẫm, auto tìm đường không giẫm
                if (tr != null)
                    for (int i = 0; i < tr.Length / 3; i++)
                    {
                        double x = tr[i * 3], y = tr[i * 3 + 1], r = tr[i * 3 + 2]; int mn = Map.N;
                        for (int yy = Math.Max(0, (int)(y - r)); yy <= Math.Min(mn - 1, (int)(y + r)); yy++)
                            for (int xx = Math.Max(0, (int)(x - r)); xx <= Math.Min(mn - 1, (int)(x + r)); xx++)
                                if (Dist(xx + 0.5, yy + 0.5, x, y) < r && Map.Block[yy * mn + xx] == 1) Map.Block[yy * mn + xx] = 2;
                    }
            }
            if (!TangKiemGen.SPAWN.TryGetValue(d.Stage, out var pts)) return;
            foreach (var s in pts)
            {
                if (s.Placed) { DunSpawn(d, s.Kind, s.X, s.Y); continue; }
                var p = new DungeonPoint { S = s }; d.Points.Add(p); p.Mob = DunSpawn(d, s.Kind, s.X, s.Y).Id; p.Count = 1;
            }
        }

        Actor DunSpawn(DungeonState d, string kind, double x, double y, double hpK = 1)
        {
            var at = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(TangKiem.MOBS[kind], d.Lvl, at.X, at.Y, false);
            if (hpK != 1) { m.St.HpMax = Js.Round(m.St.HpMax * hpK); m.Hp = m.St.HpMax; m.St.Patk *= hpK; m.St.Matk *= hpK; }
            d.Mine.Add(m.Id); return m;
        }

        /// <summary>Đích của ải cho auto: trùm khi đã ra, không thì quái của ải còn sống gần người chơi nhất; null khi không ở phó bản</summary>
        public Pt DungeonGoal()
        {
            var d = Dungeon; if (d == null || d.Done) return null;
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || !d.Mine.Contains(m.Id)) continue;
                if (d.BossUp && m.Id == d.BossId) return new Pt(m.X, m.Y);
                // Ải 2 đang tìm kiếm: ưu tiên Giáo đầu; ải 3: ưu tiên Lão bộc
                double q = Dist(m.X, m.Y, p.X, p.Y) * (d.Search && m.Def.Id == "tk_giaodau" || d.LaoBocIds.Contains(m.Id) ? 0.4 : 1);
                if (q < bd) { bd = q; best = m; }
            }
            return best == null ? null : new Pt(best.X, best.Y);
        }

        /// <summary>Ải 2: đội trưởng chọn lời đáp Tổng quản nội viện: "fight" đánh ngay, "search" đi tìm kiếm</summary>
        public bool DungeonChoose(string opt)
        {
            var d = Dungeon; if (d == null || d.Ask != "noiquan" || (opt != "fight" && opt != "search")) return false;
            d.Ask = null;
            if (opt == "fight") { Log($"Bạn: {TangKiem.OPT_FIGHT}", "chat-me"); SpawnBoss(d); }
            else
            {
                d.Search = true; d.SearchAt = (int)DunRng.Int(TangKiem.SEARCH_LO, TangKiem.SEARCH_HI); d.SureAt = d.SearchAt + (int)DunRng.Int(TangKiem.SURE_LO, TangKiem.SURE_HI);
                Log("Tổng quản nội viện: Kẻ trộm hẳn trà trộn trong đám Giáo đầu. Tìm được thanh kiếm thì ta tin các vị.", "quest");
            }
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Qua ải rồi: sang ải kế (cả đội)</summary>
        public bool NextStage()
        {
            var d = Dungeon; if (d == null || !d.Done || d.Stage >= TangKiem.LAST_STAGE) return false;
            Stop(); EnterStage(d, d.Stage + 1); return true;
        }

        /// <summary>Đang chờ chọn sang ải kế (đã qua ải và còn ải đang mở)</summary>
        public bool CanNextStage => Dungeon != null && Dungeon.Done && Dungeon.Stage < TangKiem.LAST_STAGE;

        /// <summary>Rời phó bản: cả đội về chỗ cũ ở thành</summary>
        public void LeaveDungeon(string why = null)
        {
            var d = Dungeon; if (d == null) return; Dungeon = null;
            if (why != null) Log(why, "info");
            if (Map.Def.Id == TangKiemGen.MAP[d.Stage]) { Stop(); Enter(d.Back, d.BackAt); }
            Emit(new QuestEvent()); Rev++;
        }

        void TickDungeon(double dt)
        {
            var d = Dungeon; if (d == null) return;
            // Đổi map (về thành, hồi sinh ở thành, thần hành) là ra khỏi phó bản
            if (Map.Def.Id != TangKiemGen.MAP[d.Stage]) { Dungeon = null; Log($"Đã rời {TangKiem.NAME}.", "info"); Emit(new QuestEvent()); Rev++; return; }
            d.Left -= dt;
            if (d.Done) { if (d.Left <= 0) LeaveDungeon($"Rời {TangKiem.NAME}."); return; }
            if (d.Left <= 0) { LeaveDungeon($"Hết giờ vượt ải {TangKiem.STAGE_NAME[d.Stage]}, cả đội bị đưa về thành."); return; }
            if (d.Ask != null && (d.AskT -= dt) <= 0) DungeonChoose("search");
            if (d.Stage == 3) TickFlower(d);
            // Đếm quái của ải vừa gục; duyệt theo chỉ số vì quái gọi thêm, boss được thêm vào Mobs ngay trong vòng
            for (int i = 0, n = Mobs.Count; i < n; i++)
            {
                var m = Mobs[i];
                if (m.Hp > 0 || !d.Mine.Contains(m.Id) || !d.Counted.Add(m.Id)) continue;
                d.Kills++;
                if (m.Id == d.BossId) { StageClear(d); return; }
                if (d.Stage == 1) KillSt1(d, m);
                else if (d.Stage == 2) KillSt2(d, m);
                else if (d.Stage == 3) KillSt3(d, m);
            }
            // Điểm sinh lại: mỗi điểm giữ một con, con cũ gục thì Period chu kỳ sau sinh con mới, tối đa Max lần. Boss ải 3 ra thì thôi sinh
            if (!(d.Stage == 3 && d.BossUp))
                foreach (var p in d.Points)
                {
                    var cur = MobAlive(p.Mob); if (cur != null) continue;
                    if (p.Count >= p.S.Max) continue;
                    if (p.Wait <= 0) p.Wait = Math.Max(1, p.S.Period) * TangKiem.CYCLE;
                    p.Wait -= dt;
                    if (p.Wait <= 0) { p.Mob = DunSpawn(d, p.S.Kind, p.S.X, p.S.Y).Id; p.Count++; p.Wait = 0; }
                }
            if (d.Stage == 3 && d.LaoBocIds.Count > 0)
            {
                int alive = 0; foreach (var id in d.LaoBocIds) if (MobAlive(id) != null) alive++;
                d.LaoBocPeak = Math.Max(d.LaoBocPeak, alive);
            }
            if (d.BossUp) TickBoss(d, dt);
        }

        void KillSt1(DungeonState d, Actor m)
        {
            if (m.Def.Id == "tk_cho")
            {
                d.DogKills++;
                if (d.DogKills == d.AngryAt && DunRng.Chance(TangKiem.ANGRY_P)) { DunSpawn(d, "tk_giadinh_no", m.X, m.Y); Log("Một Gia đinh phẫn nộ lao ra!", "bad"); }
            }
            if ((m.Def.Id == "tk_giadinh" || m.Def.Id == "tk_giadinh_no") && ++d.GiaDinh >= TangKiem.ST1_KILLS && !d.BossUp) SpawnBoss(d);
        }

        /// <summary>Ải 2 đang tìm kiếm: Giáo đầu gục thì có thể rơi Du Long kiếm (hoặc Bích Tàm kiếm); tìm được là Tổng quản nội viện ra mặt</summary>
        void KillSt2(DungeonState d, Actor m)
        {
            if (m.Def.Id != "tk_giaodau" || !d.Search || d.Found != null) return;
            d.GiaoDau++;
            if (d.GiaoDau <= d.SearchAt) return;
            if (d.GiaoDau >= d.SureAt || DunRng.Chance(TangKiem.DULONG_P)) d.Found = "dulong";
            else if (DunRng.Chance(TangKiem.BICHTAM_P)) d.Found = "bichtam";
            if (d.Found == null) return;
            Log(d.Found == "dulong" ? "Giáo đầu đánh rơi một thanh hắc kiếm: Thiên Cương Du Long kiếm!" : "Giáo đầu đánh rơi một thanh lục kiếm: Bích Tàm kiếm.", "good");
            Log(d.Found == "dulong" ? "Tổng quản nội viện: Nước rút đá lộ, hóa ra kẻ trộm là người nhà. Đa tạ, nhưng muốn qua đại viện vẫn phải thắng ta!"
                                    : "Tổng quản nội viện: Kiếm tặc to gan! Thanh này cũng của sơn trang. Muốn qua đại viện thì đấu với ta một trận!", "quest");
            SpawnBoss(d);
        }

        /// <summary>Ải 3: cứ LAOBOC_PER Gia đinh gục thì một Lão bộc xuất hiện; hạ đủ LAOBOC_N Lão bộc thì Đại tiểu thư ra</summary>
        void KillSt3(DungeonState d, Actor m)
        {
            if (d.LaoBocIds.Contains(m.Id))
            {
                if (++d.LaoBoc >= TangKiem.LAOBOC_N && !d.BossUp) SpawnBoss(d);
                return;
            }
            if (m.Def.Id != "tk_giadinh" || d.BossUp) return;
            d.GiaDinh++;
            if (d.GiaDinh % TangKiem.LAOBOC_PER != 0 || d.LaoBocCalled >= TangKiem.LAOBOC_N || d.LaoBocOrder.Length == 0) return;
            var pp = TangKiemGen.POS[3]; int k = d.LaoBocOrder[d.LaoBocCalled % d.LaoBocOrder.Length];
            var lb = DunSpawn(d, "tk_laoboc", pp[k * 2], pp[k * 2 + 1]); d.LaoBocIds.Add(lb.Id); d.LaoBocCalled++;
            Log("Lão bộc: Người đâu! Có kẻ xâm nhập hậu viện trộm đồ!", "bad");
        }

        /// <summary>
        /// Ải 3: người chơi bước vào vườn hoa là một lần giẫm; đứng trong vườn không tính thêm, các luống chồng nhau tính là một vườn
        /// </summary>
        void TickFlower(DungeonState d)
        {
            if (d.BossUp || !TangKiemGen.TRAP.TryGetValue(3, out var tr)) return;
            var p = Player; if (p.Hp <= 0) return;
            bool inside = false;
            for (int i = 0; i < tr.Length / 3 && !inside; i++) inside = Dist(p.X, p.Y, tr[i * 3], tr[i * 3 + 1]) < tr[i * 3 + 2];
            if (inside && !d.InFlower)
            {
                d.Flower++;
                Log(d.Flower >= TangKiem.FLOWER_RAGE ? $"Bạn lại giẫm lên vườn hoa ({d.Flower} lần). Đại tiểu thư sẽ nổi giận!" : $"Bạn đã giẫm lên vườn hoa {d.Flower}/{TangKiem.FLOWER_RAGE}.", "bad");
                Rev++;
            }
            d.InFlower = inside;
        }

        /// <summary>Boss của ải xuất hiện ở chỗ của nó trong ải</summary>
        void SpawnBoss(DungeonState d)
        {
            if (d.BossUp) return;
            var bp = TangKiemGen.BOSS.TryGetValue(d.Stage, out var b) ? b : new[] { Player.X, Player.Y };
            var boss = DunSpawn(d, TangKiem.BOSS[d.Stage], bp[0], bp[1]);
            d.BossUp = true; d.BossId = boss.Id; d.KillsAtBoss = d.Kills; d.ChaosT = TangKiem.CHAOS_EVERY; d.NextStep = 0;
            Log($"{boss.Name}: {TangKiem.BOSS_SHOUT[boss.Def.Id]}", "bad");
            if (d.Stage == 3)
            {
                // Dọn Gia đinh còn lại; giẫm hoa nhiều thì Đại tiểu thư phẫn nộ; nhiều Lão bộc từng đứng cùng lúc thì nghi trượng ra theo
                foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && m.Def.Id == "tk_giadinh") { m.Hp = 0; m.State = "dead"; m.StateT = 0; d.Counted.Add(m.Id); }
                if (d.Flower >= TangKiem.FLOWER_RAGE)
                {
                    double k = 1 + Math.Sqrt(d.Flower); boss.St.HpMax = Js.Round(boss.St.HpMax * k); boss.Hp = boss.St.HpMax; boss.St.Patk *= k; boss.St.Matk *= k;
                    Log("Đại tiểu thư phẫn nộ: vườn hoa của nàng bị giẫm nát!", "bad");
                }
                if (d.LaoBocPeak >= TangKiem.NGHI_ALIVE && DunRng.Chance(TangKiem.NGHI_P)) { DunSpawn(d, "tk_nghitruong", bp[0] + 1.5, bp[1]); Log("Hậu Hoa Viên nghi trượng hộ giá Đại tiểu thư!", "bad"); }
            }
            Emit(new QuestEvent()); Rev++;
        }

        void TickBoss(DungeonState d, double dt)
        {
            var b = MobAlive(d.BossId); if (b == null) return;
            if (d.Stage == 1) { TickBoss1(d, b, dt); return; }
            if (!TangKiem.BOSS_STEPS.TryGetValue(b.Def.Id, out var steps)) return;
            double pct = b.Hp / b.St.HpMax * 100;
            while (d.NextStep < steps.Length && pct <= steps[d.NextStep].Pct)
            {
                var s = steps[d.NextStep++];
                if (s.Shout != null) Log($"{b.Name}: {s.Shout}", "bad");
                BossAct(d, b, s.Act);
            }
        }

        /// <summary>Một chiêu theo mốc máu của boss ải 2, 3</summary>
        void BossAct(DungeonState d, Actor b, string act)
        {
            double r = TangKiem.AOE_R;
            switch (act)
            {
                case "summon":
                    for (int i = 0; i < TangKiem.SUMMON_N; i++)
                    {
                        double a = i * Math.PI * 2 / TangKiem.SUMMON_N + b.Id; var m = DunSpawn(d, "tk_giadinh", b.X + Math.Cos(a) * 1.6, b.Y + Math.Sin(a) * 1.6);
                        m.Target = b.Target; d.Counted.Add(m.Id); // quái gọi ra không tính vào số Gia đinh của ải
                    }
                    break;
                case "knock":
                    Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = r, Color = "#ffb0d0" });
                    foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < r + a.R) Knock(a, a.X - b.X, a.Y - b.Y, TangKiem.KNOCK);
                    break;
                case "stun": case "root": case "sleep":
                    {
                        double dur = act == "stun" ? TangKiem.STUN_DUR : act == "root" ? TangKiem.ROOT_DUR : TangKiem.SLEEP_DUR;
                        Emit(new FxEvent { Fx = "quake", X = b.X, Y = b.Y, Dir = 0, R = r, Color = act == "root" ? "#7ad07a" : "#c04aff" });
                        foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < r + a.R)
                                AddBuff(a, new Buff { Id = "tk_" + act, Name = act == "root" ? "Định thân" : act == "sleep" ? "Ngủ say" : "Choáng", T = dur, Dur = dur, Stun = act != "root" ? true : (bool?)null, Root = act == "root" ? true : (bool?)null, Src = b.Id, Good = false });
                        break;
                    }
                case "rage":
                    b.St.Patk *= TangKiem.RAGE_K; b.St.Matk *= TangKiem.RAGE_K; Log(b.Name + " cuồng bạo!", "bad");
                    break;
            }
        }

        /// <summary>Tổng quản ngoại viện: phẫn nộ khi đội giết quá nhiều sau khi nó ra, hỗn loạn diện rộng định kỳ, đánh lui ở mỗi mốc 5% máu</summary>
        void TickBoss1(DungeonState d, Actor b, double dt)
        {
            if (!d.BossRage && d.Kills >= d.KillsAtBoss + TangKiem.BOSS_RAGE_KILLS)
            {
                d.BossRage = true;
                if (DunRng.Chance(TangKiem.BOSS_RAGE_P)) { double k = b.Hp / b.St.HpMax; b.St.HpMax *= 3; b.Hp = b.St.HpMax * k; b.St.Patk *= 3; b.St.Matk *= 3; Log(b.Name + " nổi giận!", "bad"); }
            }
            if (!Tr(b.Target)) return;
            d.ChaosT -= dt;
            if (d.ChaosT <= 0)
            {
                d.ChaosT = TangKiem.CHAOS_EVERY;
                Emit(new FxEvent { Fx = "quake", X = b.X, Y = b.Y, Dir = 0, R = TangKiem.CHAOS_R, Color = "#c04aff" });
                foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < TangKiem.CHAOS_R + a.R)
                        AddBuff(a, new Buff { Id = "tk_chaos", Name = "Hỗn loạn", T = TangKiem.CHAOS_DUR, Dur = TangKiem.CHAOS_DUR, Stun = true, Src = b.Id, Good = false });
            }
            double pct = b.Hp / b.St.HpMax * 100;
            if (d.NextKnock >= 5 && pct <= d.NextKnock)
            {
                // Hô ở mốc đầu và mỗi 25% để nhật ký không ngập (đòn đánh lui vẫn ra ở mọi mốc 5%)
                if (d.NextKnock == 95 || d.NextKnock % 25 == 0) Log($"{b.Name}: {TangKiem.KNOCK_SHOUT}", "bad");
                while (d.NextKnock >= 5 && pct <= d.NextKnock) d.NextKnock -= 5;
                Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = TangKiem.KNOCK_R, Color = "#ffcf5c" });
                foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < TangKiem.KNOCK_R + a.R) Knock(a, a.X - b.X, a.Y - b.Y, TangKiem.KNOCK);
            }
        }

        /// <summary>Người chơi và đồng đội</summary>
        IEnumerable<Actor> PartyActors() { yield return Player; foreach (var a in Allies) yield return a; }

        void StageClear(DungeonState d)
        {
            d.Done = true; d.BossUp = false;
            bool more = d.Stage < TangKiem.LAST_STAGE; d.Left = more ? TangKiem.NEXT_WAIT : TangKiem.DONE_WAIT;
            // Dọn quái còn lại của ải
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; d.Counted.Add(m.Id); }
            double xp = Js.Round(World.MobXp(d.Lvl) * (TangKiem.STAGE_XP.TryGetValue(d.Stage, out var k) ? k : 40));
            GainXp(xp);
            Log($"Qua ải {d.Stage} {TangKiem.STAGE_NAME[d.Stage]}! Được {Js.Num(xp)} kinh nghiệm.", "good");
            // Đồ quý của boss, rồi Rương tinh chế: trang bị đúng phái của người chơi
            if (DunRng.Chance(TangKiem.BossGoodP(d.Lvl))) GiveDunItem(d, 3, TangKiem.BOSS_GOOD_SLOT[d.Stage], "Đồ quý của " + TangKiem.MOBS[TangKiem.BOSS[d.Stage]].Name);
            GiveDunItem(d, TangKiem.RUONG_Q, null, "Rương tinh chế");
            if (DunRng.Chance(TangKiem.RUONG_P2)) GiveDunItem(d, TangKiem.RUONG_Q, null, "Rương tinh chế");
            Log(more ? $"Chọn \"Sang ải {d.Stage + 1}\" (hoặc gõ \"tiếp\") để vào {TangKiem.STAGE_NAME[d.Stage + 1]}; sau {Js.Num(TangKiem.NEXT_WAIT)} giây không chọn thì cả đội về thành."
                     : $"Các ải sau chưa mở. Cả đội sẽ về thành sau {Js.Num(TangKiem.DONE_WAIT)} giây (gõ \"ra\" để về ngay).", "info");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Thưởng một món trang bị phẩm q vào túi (ô slot, null là ô ngẫu nhiên); túi đầy thì báo mất</summary>
        void GiveDunItem(DungeonState d, double q, string slot, string from)
        {
            if (C.Bag.Count >= Chars.BAG_MAX) { Log($"{from}: túi đã đầy, không nhận được đồ.", "bad"); return; }
            slot = slot ?? Items.SLOTS[(int)DunRng.Int(0, Items.SLOTS.Length - 1)];
            var wts = slot == "weapon" ? Chars.WeaponTypesOf(C) : null;
            var it = NewItem(DunRng, C.NextId++, C.Sect, d.Lvl, q, slot, null, wts != null && wts.Count > 0 ? wts[0] : null); C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
        }
    }
}
