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
        /// <summary>
        /// Lvl là mức Tàng Kiếm (30, 40, 50, 60), mốc tính thưởng; MobLvl là cấp quái, boss của ải (TangKiem.MobLvl: mức, hoặc cấp cao nhất
        /// trong đội lúc vào ải nếu cao hơn)
        /// </summary>
        public string Id; public int Stage; public double Lvl, MobLvl;
        /// <summary>Công của trùm lúc mới ra: cả đội gục thì trùm trở về công này (bỏ cuồng bạo theo mốc máu)</summary>
        public double BossPatk, BossMatk;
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
        /// <summary>Ải 4: màu của 9 lư hương (0..2), id quái lư hương đang đứng (0 là đã vỡ), giây còn lại để phá nốt màu đang phá dở (0 là không), màu đã phá hết</summary>
        public int[] CenserColor; public double[] CenserIds; public double[] ColorT; public bool[] ColorDone; internal double CenserT;
        /// <summary>Ải 4: màu auto bám để phá (màu có ba lư hương đứng gần nhau nhất), giữ tới khi phá hết màu đó</summary>
        public int FocusColor = -1;
        /// <summary>
        /// Ải 5: hệ của kiếm ở 5 chỗ cắm (0..4), id quái kiếm (0 là đã rút), thứ tự hệ đã rút, Bảo vệ ngũ hành còn sống, kiếm đài đã hiện (id quái),
        /// đài đã cắm, đài đã cắm sai một lần, số kiếm đã cắm đúng, quy luật đã chốt (-1 là chưa)
        /// </summary>
        public int[] SwordElem; public double[] SwordIds; public List<int> PullOrder = new List<int>(); public int Guards; public double[] AltarIds;
        public bool[] AltarDone, AltarWrong; public int Placed, Rule = -1;
        /// <summary>Quái đứng làm vật (kiếm, kiếm đài): không chết, đồng đội và auto không đánh</summary>
        internal HashSet<double> Props = new HashSet<double>();
        /// <summary>Phần riêng của Kiếm Đãng Yến Vân (Id là YenVan.ID; Sim/Game.YenVan.cs); null ở Tàng Kiếm</summary>
        public YvState Yv;
        /// <summary>Phần riêng của Vạn Kiếm Trũng (Id là VanKiemTrung.ID; Sim/Game.VanKiemTrung.cs); null ở phó bản khác</summary>
        public VktState Vkt;
        /// <summary>Phần riêng của Thái Nhất Tháp (Id là ThaiNhatThap.ID; Sim/Game.ThaiNhatThap.cs); null ở phó bản khác</summary>
        public TntState Tnt;
        /// <summary>Phần riêng của Lương Sơn (Id là LuongSon.ID; Sim/Game.LuongSon.cs); null ở phó bản khác</summary>
        public LsState Ls;
        /// <summary>Phần riêng của Địa Huyền Cung (Id là DiaHuyenCung.ID; Sim/Game.DiaHuyenCung.cs); null ở phó bản khác</summary>
        public DhcState Dhc;
        /// <summary>Phần riêng của Mật thất sư môn (Id là MatThat.ID; Sim/Game.MatThat.cs); null ở phó bản khác</summary>
        public MtState Mt;
        /// <summary>Phần riêng của Sát Thủ Đường (Id là SatThu.STD_ID; Sim/Game.SatThuDuong.cs); null ở phó bản khác</summary>
        public StdState Std;
        /// <summary>Phần riêng của Hồn Đoạn Thông Thiên Đỉnh (Id là ThongThien.ID; Sim/Game.ThongThien.cs); null ở phó bản khác</summary>
        public TtdState Ttd;
        /// <summary>Phần riêng của Thái Hư Huyễn Cảnh (Id là ThaiHu.ID; Sim/Game.ThaiHu.cs); null ở phó bản khác</summary>
        public ThuState Thu;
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
        public double TangKiemToday => Math.Min(C.Daily.Tk, TangKiem.DAILY_MAX);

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
            if (C.Lvl < tier) return $"{TangKiem.TierName(tier)} cần cấp {Js.Grp(tier)} trở lên.";
            foreach (var a in Allies) if (a.Lvl < tier) return $"{a.Name} chưa tới cấp {Js.Grp(tier)} để vào {TangKiem.TierName(tier)}.";
            if (C.Daily.Tk >= TangKiem.DAILY_MAX) return $"Hôm nay đã vượt ải {TangKiem.DAILY_MAX} lượt, mai hãy quay lại.";
            if (C.Daily.Tk >= TangKiem.FREE_DAILY && TicketCount() < 1) return $"Từ lượt thứ {TangKiem.FREE_DAILY + 1} trong ngày cần một Tàng Kiếm Anh Hùng Thiếp (bán ở Ngự Các).";
            return null;
        }

        /// <summary>Vào ải 1 Tàng Kiếm Sơn Trang mức tier (0 là mức mặc định) cùng cả đội</summary>
        public bool EnterTangKiem(double tier = 0)
        {
            if (tier <= 0) tier = TangKiem.DefaultTier(C.Lvl);
            var why = TangKiemWhy(tier); if (why != null) { Log(why, "bad"); return false; }
            // Hết lượt miễn phí trong ngày (TangKiem.FREE_DAILY): nộp một thiếp, thiếp khóa trước
            if (C.Daily.Tk >= TangKiem.FREE_DAILY)
            {
                var m = C.Mats; string lk = Shops.MatKey(TangKiem.TICKET, true), fk = Shops.MatKey(TangKiem.TICKET, false);
                if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
                Log("Đã nộp một Tàng Kiếm Anh Hùng Thiếp.", "info");
            }
            C.Daily.Tk++; NdAdd(NangDong.TANG_KIEM);
            var d = new DungeonState { Id = "tangkiem", Stage = 1, Lvl = tier, Back = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y) };
            Stop(); Channel = null;
            EnterStage(d, 1);
            Log($"Lượt thứ {Js.Grp(C.Daily.Tk)}/{TangKiem.DAILY_MAX} hôm nay. Giới hạn 30 phút mỗi ải.", "info");
            return true;
        }

        /// <summary>Đưa cả đội vào map của ải st, dựng quái, đặt lại đồng hồ</summary>
        void EnterStage(DungeonState d, int st)
        {
            d.Stage = st;
            // Cấp quái theo cấp người chơi lúc vào ải nếu cao hơn mức (người cấp cao vào mức thấp không đánh dễ); đồng đội bot không tính
            d.MobLvl = TangKiem.MobLvl(d.Lvl, C.Lvl);
            var e = TangKiemGen.ENTRY.TryGetValue(st, out var ep) ? new Pt(ep[0], ep[1]) : null;
            Dungeon = null; Enter(TangKiemGen.MAP[st], e); Dungeon = d;
            // Sang ải mới: đồng đội đứng dậy đủ máu; trạng thái của ải trước (lư hương, độc, rương) gỡ khỏi cả đội
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            foreach (var a in PartyActors()) a.Buffs.RemoveAll(b => b.Id != null && b.Id.StartsWith("tk_"));
            StartStage(d);
            Log($"Vào {TangKiem.TierName(d.Lvl)}, ải {st} {TangKiem.STAGE_NAME[st]}: {StageGoal(st)}", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        static string StageGoal(int st) => st == 1 ? $"đánh bại {TangKiem.ST1_KILLS} Gia đinh để gọi Tổng quản ngoại viện."
            : st == 2 ? "nói chuyện với Tổng quản nội viện, rồi đánh bại ông ta."
            : st == 3 ? $"đánh bại {TangKiem.LAOBOC_N} Lão bộc (cứ {TangKiem.LAOBOC_PER} Gia đinh gọi một Lão bộc), rồi đánh bại Đại tiểu thư. Đừng giẫm lên luống hoa."
            : st == 4 ? $"phá lư hương: phá một cái thì trong {Js.Grp(TangKiem.CENSER_LIMIT)} giây phải phá nốt hai cái cùng màu, không thì cả màu hồi sinh. Phá hết một màu thì Đại trang chủ ra."
            : st == 5 ? "rút năm thanh kiếm (người đủ tiềm năng của hệ mới rút được), hạ Bảo vệ ngũ hành, rồi cắm kiếm vào kiếm đài theo đúng một quy luật ngũ hành."
            : "";

        void StartStage(DungeonState d)
        {
            d.Left = TangKiem.STAGE_CYCLES * TangKiem.CYCLE; d.Kills = d.DogKills = d.GiaDinh = 0; d.BossUp = d.BossRage = d.Done = false; d.BossId = 0; d.NextKnock = 95;
            d.NextStep = 0; d.Ask = null; d.Search = false; d.GiaoDau = 0; d.Found = null; d.LaoBocCalled = d.LaoBoc = d.LaoBocPeak = d.Flower = 0;
            d.AngryAt = (int)DunRng.Int(TangKiem.ANGRY_LO, TangKiem.ANGRY_HI);
            d.Points.Clear(); d.Mine.Clear(); d.Counted.Clear(); d.LaoBocIds.Clear(); d.Props.Clear();
            if (d.Stage == 4) StartSt4(d);
            if (d.Stage == 5) StartSt5(d);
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
            var def = TangKiem.MOBS[kind];
            var m = MkMob(def, d.MobLvl > 0 ? d.MobLvl : d.Lvl, at.X, at.Y, false, false);
            // Độ cứng của ải (TangKiem.MOB_*, BOSS_*); vật, lư hương, bảo rương (công 0) giữ nguyên
            if (def.Atk > 0)
            {
                bool boss = def.Boss == true;
                double hk = boss ? TangKiem.BOSS_HP_K.GetValueOrDefault(d.Stage, 1) : TangKiem.MOB_HP_K, ak = boss ? TangKiem.BOSS_ATK_K.GetValueOrDefault(d.Stage, 1) : TangKiem.MOB_ATK_K;
                if (boss)
                {
                    hk *= TangKiem.BOSS_HP_X; ak *= TangKiem.BOSS_ATK_X;
                    m.St.Pdef = Math.Round(m.St.Pdef * TangKiem.BOSS_DEF_X); m.St.Mdef = Math.Round(m.St.Mdef * TangKiem.BOSS_DEF_X);
                    m.St.Haste = (1 + m.St.Haste) * TangKiem.BOSS_SPD_X - 1;
                }
                hpK *= hk; m.St.Patk *= ak / hk; m.St.Matk *= ak / hk;
            }
            if (hpK != 1) { m.St.HpMax = Js.Round(m.St.HpMax * hpK); m.Hp = m.St.HpMax; m.St.Patk *= hpK; m.St.Matk *= hpK; }
            d.Mine.Add(m.Id); return m;
        }

        /// <summary>Đích của ải cho auto: trùm khi đã ra, không thì quái của ải còn sống gần người chơi nhất; null khi không ở phó bản</summary>
        public Pt DungeonGoal()
        {
            var d = Dungeon; if (d == null || d.Done) return null;
            if (d.Id == YenVan.ID) return YvGoal(d);
            if (d.Id == VanKiemTrung.ID) return VktGoal(d);
            if (d.Id == ThaiNhatThap.ID) return TntGoal(d);
            if (d.Id == LuongSon.ID) return LsGoal(d);
            if (d.Id == DiaHuyenCung.ID) return DhcGoal(d);
            if (d.Id == MatThat.ID) return MtGoal(d);
            if (d.Id == SatThu.STD_ID) return StdGoal(d);
            if (d.Id == ThongThien.ID) return TtdGoal(d);
            if (d.Id == ThaiHu.ID) return ThuGoal(d);
            var p = Player; Actor best = null; double bd = double.MaxValue;
            if (d.Stage == 5 && !d.BossUp && d.Guards == 0) { var tp = St5Goal(d); if (tp != null) return tp; }
            // Ải 4: bám một màu (FocusColor) tới khi phá hết, rồi tới màu đang phá dở; chỉ nhắm lư hương còn lại của màu đó (gần nhất)
            if (d.Stage == 4 && !d.BossUp)
                for (int k = -1; k < 3; k++)
                {
                    int col = k < 0 ? d.FocusColor : k;
                    if (col < 0 || d.ColorDone[col] || (k >= 0 && d.ColorT[col] <= 0)) continue;
                    Actor bc = null; double bq = double.MaxValue;
                    for (int i = 0; i < d.CenserIds.Length; i++)
                    {
                        var cm = d.CenserColor[i] == col ? MobAlive(d.CenserIds[i]) : null; if (cm == null) continue;
                        double q = Dist(cm.X, cm.Y, p.X, p.Y); if (q < bq) { bq = q; bc = cm; }
                    }
                    if (bc != null) return new Pt(bc.X, bc.Y);
                }
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue;
                if (d.BossUp && m.Id == d.BossId) return new Pt(m.X, m.Y);
                // Ải 4: ưu tiên lư hương của màu đang phá dở (kẻo cả màu hồi sinh), rồi tới lư hương bất kỳ
                if (d.Stage == 4 && !d.BossUp && m.Def.Id == "tk_luhuong")
                {
                    int ci = Array.IndexOf(d.CenserIds, m.Id), col = ci >= 0 ? d.CenserColor[ci] : -1;
                    double k = col >= 0 && d.ColorT[col] > 0 ? 0.1 : 0.5, q4 = Dist(m.X, m.Y, p.X, p.Y) * k;
                    if (q4 < bd) { bd = q4; best = m; }
                    continue;
                }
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
            // Kiếm Đãng tự sang ải kế sau giờ lật bài (Game.YenVan.cs), không chọn
            var d = Dungeon; if (d == null || d.Id == YenVan.ID || d.Id == VanKiemTrung.ID || d.Id == ThaiNhatThap.ID || d.Id == LuongSon.ID || d.Id == DiaHuyenCung.ID || d.Id == MatThat.ID || d.Id == SatThu.STD_ID || !d.Done || d.Stage >= DunLast(d)) return false;
            Stop(); EnterStage(d, d.Stage + 1); return true;
        }

        /// <summary>Đang chờ chọn sang ải kế (đã qua ải và còn ải đang mở)</summary>
        public bool CanNextStage => Dungeon != null && Dungeon.Id != YenVan.ID && Dungeon.Id != VanKiemTrung.ID && Dungeon.Id != ThaiNhatThap.ID && Dungeon.Id != LuongSon.ID && Dungeon.Id != DiaHuyenCung.ID && Dungeon.Id != MatThat.ID && Dungeon.Id != SatThu.STD_ID && Dungeon.Id != ThongThien.ID && Dungeon.Id != ThaiHu.ID && Dungeon.Done && Dungeon.Stage < DunLast(Dungeon);

        /// <summary>Rời phó bản: cả đội về chỗ cũ ở thành</summary>
        public void LeaveDungeon(string why = null)
        {
            var d = Dungeon; if (d == null) return;
            // Kiếm Đãng Yến Vân: bỏ trạng thái kịch bản, Chân Thiên Thần của Sao chép trên cả đội (Game.YenVan.Script.cs YvRunEnd)
            if (d.Id == YenVan.ID && d.Yv != null) YvRunEnd(d);
            Dungeon = null;
            if (why != null) Log(why, "info");
            if (Map.Def.Id == DunMap(d)) { Stop(); Enter(d.Back, d.BackAt); }
            Emit(new QuestEvent()); Rev++;
        }

        void TickDungeon(double dt)
        {
            var d = Dungeon; if (d == null) return;
            // Đổi map (về thành, hồi sinh ở thành, thần hành) là ra khỏi phó bản
            if (Map.Def.Id != DunMap(d)) { if (d.Id == YenVan.ID && d.Yv != null) YvRunEnd(d); if (d.Id == SatThu.STD_ID) StdClear(d); Dungeon = null; Log($"Đã rời {(d.Id == MatThat.ID ? MatThat.NAME : d.Id == SatThu.STD_ID ? SatThu.STD_NAME : d.Id == YenVan.ID ? YenVan.NAME : d.Id == VanKiemTrung.ID ? VanKiemTrung.NAME : d.Id == ThaiNhatThap.ID ? ThaiNhatThap.NAME : d.Id == LuongSon.ID ? LuongSon.NAME : d.Id == DiaHuyenCung.ID ? DiaHuyenCung.NAME : d.Id == ThongThien.ID ? ThongThien.NAME : d.Id == ThaiHu.ID ? ThaiHu.NAME : TangKiem.NAME)}.", "info"); Emit(new QuestEvent()); Rev++; return; }
            // Kiếm Đãng Yến Vân có nhịp riêng (Game.YenVan.cs)
            if (d.Id == YenVan.ID) { TickYv(d, dt); return; }
            // Vạn Kiếm Trũng có nhịp riêng (Game.VanKiemTrung.cs)
            if (d.Id == VanKiemTrung.ID) { TickVkt(d, dt); return; }
            // Thái Nhất Tháp có nhịp riêng (Game.ThaiNhatThap.cs)
            if (d.Id == ThaiNhatThap.ID) { TickTnt(d, dt); return; }
            // Lương Sơn có nhịp riêng (Game.LuongSon.cs)
            if (d.Id == LuongSon.ID) { TickLs(d, dt); return; }
            if (d.Id == DiaHuyenCung.ID) { TickDhc(d, dt); return; }
            // Mật thất sư môn, Sát Thủ Đường có nhịp riêng (Game.MatThat.cs, Game.SatThuDuong.cs)
            if (d.Id == MatThat.ID) { TickMt(d, dt); return; }
            if (d.Id == SatThu.STD_ID) { TickStd(d, dt); return; }
            if (d.Id == ThongThien.ID) { TickTtd(d, dt); return; }
            if (d.Id == ThaiHu.ID) { TickThu(d, dt); return; }
            d.Left -= dt;
            if (d.Done) { if (d.Left <= 0) LeaveDungeon($"Rời {TangKiem.NAME}."); return; }
            if (d.Left <= 0) { LeaveDungeon($"Hết giờ vượt ải {TangKiem.STAGE_NAME[d.Stage]}, cả đội bị đưa về thành."); return; }
            if (d.Ask != null && (d.AskT -= dt) <= 0) DungeonChoose("search");
            if (d.Stage == 3) TickFlower(d);
            if (d.Stage == 4) TickSt4(d, dt);
            BossReset(d);
            // Vật trong ải (kiếm, kiếm đài) không bao giờ vỡ
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            // Đếm quái của ải vừa gục; duyệt theo chỉ số vì quái gọi thêm, boss được thêm vào Mobs ngay trong vòng
            for (int i = 0, n = Mobs.Count; i < n; i++)
            {
                var m = Mobs[i];
                if (m.Hp > 0 || !d.Mine.Contains(m.Id) || !d.Counted.Add(m.Id)) continue;
                d.Kills++;
                if (m.Id == d.BossId) { StageClear(d); return; }
                if (m.Def.Id == "tk_ruong") { OpenChest(d, m); continue; }
                if (d.Stage == 1) KillSt1(d, m);
                else if (d.Stage == 2) KillSt2(d, m);
                else if (d.Stage == 3) KillSt3(d, m);
                else if (d.Stage == 4) KillSt4(d, m);
                else if (d.Stage == 5) KillSt5(d, m);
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
        /// <summary>
        /// Cả đội gục cùng lúc (người chơi và mọi đồng đội): trùm về chỗ xuất hiện, hồi đầy máu, bỏ mục tiêu, gỡ trạng thái, chạy lại kịch
        /// bản theo mốc máu. Như JX2: không hạ trùm bằng cách hồi sinh tại chỗ rồi đánh tiếp
        /// </summary>
        void BossReset(DungeonState d)
        {
            if (!d.BossUp) return;
            // Sát thương lặt vặt còn rơi sau khi hồi (vùng độc của đồng đội) không làm hồi lại lần nữa
            var b = MobAlive(d.BossId); if (b == null || b.Hp >= b.St.HpMax * 0.995) return;
            if (!Dead && Player.Hp > 0) return;
            foreach (var a in Allies) if (a.Hp > 0) return;
            var bp = TangKiemGen.BOSS.TryGetValue(d.Stage, out var q) ? q : new[] { b.Home.X, b.Home.Y };
            var at = PathFind.NearestFree(Map, new Pt(bp[0], bp[1])) ?? new Pt(b.X, b.Y);
            b.X = b.Px = at.X; b.Y = b.Py = at.Y; b.Hp = b.St.HpMax; b.Target = 0; b.Path = new List<Pt>(); b.Buffs.Clear(); b.State = "idle"; b.StateT = 0;
            // Cuồng bạo theo mốc máu hết theo; Tổng quản phẫn nộ (ải 1, giết quá nhiều quái) vẫn giữ
            double rk = d.BossRage ? 3 : 1; b.St.Patk = d.BossPatk * rk; b.St.Matk = d.BossMatk * rk;
            d.NextStep = 0; d.NextKnock = 95; d.ChaosT = TangKiem.CHAOS_EVERY;
            Log($"Cả đội gục: {b.Name} trở về chỗ cũ, hồi phục toàn bộ sinh lực.", "bad");
        }

        void SpawnBoss(DungeonState d)
        {
            if (d.BossUp) return;
            var bp = TangKiemGen.BOSS.TryGetValue(d.Stage, out var b) ? b : new[] { Player.X, Player.Y };
            var boss = DunSpawn(d, TangKiem.BOSS[d.Stage], bp[0], bp[1]);
            d.BossUp = true; d.BossId = boss.Id; d.KillsAtBoss = d.Kills; d.BossPatk = boss.St.Patk; d.BossMatk = boss.St.Matk; d.ChaosT = TangKiem.CHAOS_EVERY; d.NextStep = 0;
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
                        double a = i * Math.PI * 2 / TangKiem.SUMMON_N + b.Id; var m = DunSpawn(d, d.Stage >= 4 ? "tk_detu" : "tk_giadinh", b.X + Math.Cos(a) * 1.6, b.Y + Math.Sin(a) * 1.6);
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
                case "blast":
                    Emit(new FxEvent { Fx = "nova", X = b.X, Y = b.Y, Dir = 0, R = r + 1, Color = "#ffe08a" });
                    foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < r + 1 + a.R) Hit(b, a, TangKiem.BLAST_K);
                    break;
                case "poison":
                    Emit(new FxEvent { Fx = "poison", X = b.X, Y = b.Y, Dir = 0, R = r, Color = "#7ad04a" });
                    foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < r + a.R)
                            AddBuff(a, new Buff { Id = "tk_poison", Name = "Trúng độc", T = TangKiem.POISON_DUR, Dur = TangKiem.POISON_DUR, Dps = a.St.HpMax * TangKiem.POISON_P, Src = b.Id, Tick = 0.5, Good = false });
                    break;
                case "pull":
                    foreach (var a in PartyActors()) if (a.Hp > 0) { double dd = Dist(a.X, a.Y, b.X, b.Y); if (dd > 1.2 && dd < 10) Knock(a, b.X - a.X, b.Y - a.Y, dd - 1); }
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

        /* ---------- Ải 4 Liên Hoàn Sào: lư hương ba màu ---------- */
        void StartSt4(DungeonState d)
        {
            var pp = TangKiemGen.POS.TryGetValue(4, out var a) ? a : new double[0]; int n = pp.Length / 2;
            d.CenserColor = new int[n]; d.CenserIds = new double[n]; d.ColorT = new double[3]; d.ColorDone = new bool[3]; d.CenserT = 0;
            var cols = new List<int>(); for (int i = 0; i < n; i++) cols.Add(i % 3);
            for (int i = n - 1; i > 0; i--) { int j = (int)DunRng.Int(0, i); var t = cols[i]; cols[i] = cols[j]; cols[j] = t; }
            for (int i = 0; i < n; i++) { d.CenserColor[i] = cols[i]; d.CenserIds[i] = SpawnCenser(d, i); }
            // Màu cho auto bám: tổng khoảng cách giữa ba lư hương cùng màu nhỏ nhất (đi một vòng phá hết trong hạn TangKiem.CENSER_LIMIT dễ nhất)
            double bs = double.MaxValue; d.FocusColor = -1;
            for (int col = 0; col < 3; col++)
            {
                double sum = 0;
                for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++)
                        if (d.CenserColor[i] == col && d.CenserColor[j] == col) sum += Dist(pp[i * 2], pp[i * 2 + 1], pp[j * 2], pp[j * 2 + 1]);
                if (sum < bs) { bs = sum; d.FocusColor = col; }
            }
        }

        double SpawnCenser(DungeonState d, int i)
        {
            var pp = TangKiemGen.POS[4]; var m = DunSpawn(d, "tk_luhuong", pp[i * 2], pp[i * 2 + 1]);
            m.Name = "Lư hương " + TangKiem.CENSER[d.CenserColor[i]]; return m.Id;
        }

        /// <summary>Lư hương còn lại của màu col</summary>
        public int CenserLeft(int col) { var d = Dungeon; int n = 0; if (d?.CenserIds == null) return 0; for (int i = 0; i < d.CenserIds.Length; i++) if (d.CenserColor[i] == col && MobAlive(d.CenserIds[i]) != null) n++; return n; }

        void TickSt4(DungeonState d, double dt)
        {
            // Màu đang phá dở: hết giờ thì cả màu hồi sinh
            for (int col = 0; col < 3; col++)
            {
                if (d.ColorT[col] <= 0 || (d.ColorT[col] -= dt) > 0) continue;
                d.ColorT[col] = 0;
                for (int i = 0; i < d.CenserIds.Length; i++) if (d.CenserColor[i] == col && MobAlive(d.CenserIds[i]) == null) d.CenserIds[i] = SpawnCenser(d, i);
                Log($"Kỳ Thạch cảm ứng: Lư hương {TangKiem.CENSER[col]} bị phá hoại đã tự động trùng sinh!", "bad"); Rev++;
            }
            // Trạng thái xấu toàn đội của các màu còn lư hương; lúc vào ải ra ngay một lượt
            if ((d.CenserT -= dt) > 0) return;
            d.CenserT = TangKiem.CENSER_EVERY;
            for (int col = 0; col < 3; col++)
            {
                int left = CenserLeft(col); if (left == 0) continue;
                double dur = left * TangKiem.CENSER_DUR; string fx = TangKiem.CENSER_FX[col];
                foreach (var a in PartyActors())
                {
                    if (a.Hp <= 0 || !DunRng.Chance(TangKiem.CENSER_P)) continue;
                    var b = new Buff { Id = "tk_censer" + col, Name = fx == "slow" ? "Chậm" : fx == "stun" ? "Tê liệt" : "Ngủ say", T = dur, Dur = dur, Good = false, Color = "#a080e0" };
                    // lư hương tê liệt mang Buff.Palsy như state_paralysis (người mang ra đòn mất Jx2Combat.PALSY_LOSE phần đòn)
                    if (fx == "slow") b.Slow = TangKiem.CENSER_SLOW; else { b.Stun = true; if (fx == "stun") b.Palsy = true; }
                    AddBuff(a, b);
                }
            }
        }

        void KillSt4(DungeonState d, Actor m)
        {
            int i = Array.IndexOf(d.CenserIds, m.Id); if (i < 0) return;
            int col = d.CenserColor[i]; d.CenserIds[i] = 0; int left = CenserLeft(col);
            if (left == 0)
            {
                d.ColorT[col] = 0; d.ColorDone[col] = true;
                Log($"Đánh ầm một tiếng, Lư hương {TangKiem.CENSER[col]} đã bị phá hỏng hoàn toàn, không thể trùng sinh nữa!", "good");
                if (!d.BossUp) SpawnBoss(d);
            }
            else if (d.ColorT[col] <= 0) { d.ColorT[col] = TangKiem.CENSER_LIMIT; Log($"Trong {Js.Grp(TangKiem.CENSER_LIMIT)} giây hãy phá nốt {left} Lư hương {TangKiem.CENSER[col]}, bằng không chúng sẽ trùng sinh!", "quest"); }
            Rev++;
        }

        /* ---------- Ải 5 Tàng Kiếm Các: rút kiếm, hạ hộ vệ, cắm kiếm theo ngũ hành ---------- */
        void StartSt5(DungeonState d)
        {
            d.SwordElem = new int[5]; d.SwordIds = new double[5]; d.AltarIds = new double[5]; d.AltarDone = new bool[5]; d.AltarWrong = new bool[5];
            d.PullOrder.Clear(); d.Guards = 0; d.Placed = 0; d.Rule = -1;
            var els = new List<int> { 0, 1, 2, 3, 4 };
            for (int i = 4; i > 0; i--) { int j = (int)DunRng.Int(0, i); var t = els[i]; els[i] = els[j]; els[j] = t; }
            var pp = TangKiemGen.POS[5];
            for (int i = 0; i < 5; i++)
            {
                d.SwordElem[i] = els[i]; var m = DunSpawn(d, "tk_kiem", pp[i * 2], pp[i * 2 + 1]); m.Name = TangKiem.ELEM_NAME[els[i]] + " kiếm";
                d.SwordIds[i] = m.Id; d.Props.Add(m.Id);
            }
        }

        /// <summary>Người trong đội rút được kiếm hệ el (đủ tiềm năng của hệ), người chơi trước; null là không ai đủ</summary>
        Actor PullerOf(DungeonState d, int el)
        {
            int k = Array.IndexOf(Attrs.ATTR_IDS, TangKiem.PULL_ATTR[el]); double need = TangKiem.PullNeed(d.Lvl);
            foreach (var a in PartyActors()) if (a.Hp > 0 && a.St.Pts != null && k >= 0 && a.St.Pts[k] >= need) return a;
            return null;
        }

        /// <summary>Lý do không rút được kiếm ở chỗ i (null là rút được)</summary>
        public string TkPullWhy(int i)
        {
            var d = Dungeon; if (d == null || d.Stage != 5 || d.SwordIds == null || i < 0 || i >= 5) return "Không có kiếm để rút.";
            if (d.SwordIds[i] == 0) return "Thanh kiếm này đã được rút.";
            var s = MobAlive(d.SwordIds[i]); var p = Player;
            if (s == null || Dist(s.X, s.Y, p.X, p.Y) > TangKiem.NEAR) return "Phải đứng sát thanh kiếm.";
            return null;
        }

        /// <summary>Người trong đội đủ tiềm năng rút kiếm ở chỗ i (null là không ai, phải cưỡng rút); HUD hiện</summary>
        public Actor TkPuller(int i) { var d = Dungeon; return d?.SwordElem == null || i < 0 || i >= 5 ? null : PullerOf(d, d.SwordElem[i]); }

        /// <summary>
        /// Rút kiếm ở chỗ i: ghi thứ tự, gọi Bảo vệ ngũ hành cùng hệ và Đệ tử sơn trang. Không ai trong đội đủ tiềm năng của hệ thì cưỡng
        /// rút: Bảo vệ ngũ hành nổi giận, máu và công gấp TangKiem.FORCE_K [thêm của game: tiềm năng chính các phái chỉ là Sức Mạnh, Nội Công,
        /// bắt buộc đủ tiềm năng như JX2 thì kiếm Mộc, Hỏa, Thổ không ai rút được]
        /// </summary>
        public bool TkPull(int i)
        {
            var why = TkPullWhy(i); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; int el = d.SwordElem[i]; var s = MobAlive(d.SwordIds[i]); var who = PullerOf(d, el);
            d.Props.Remove(s.Id); s.Hp = 0; s.State = "dead"; s.StateT = 0; d.Counted.Add(s.Id); d.SwordIds[i] = 0; d.PullOrder.Add(el);
            if (who != null) Log($"{who.Name} rút {TangKiem.ELEM_NAME[el]} kiếm ra! ({d.PullOrder.Count}/5)", "quest");
            else Log($"Không ai đủ {Attrs.ATTRS[TangKiem.PULL_ATTR[el]].Name} {Js.Grp(TangKiem.PullNeed(d.Lvl))}: cưỡng rút {TangKiem.ELEM_NAME[el]} kiếm, Bảo vệ ngũ hành nổi giận! ({d.PullOrder.Count}/5)", "bad");
            SpawnGuards(d, el, s.X, s.Y, who == null ? TangKiem.FORCE_K : 1);
            Emit(new QuestEvent()); Rev++; return true;
        }

        void SpawnGuards(DungeonState d, int el, double x, double y, double hpK = 1)
        {
            var g = DunSpawn(d, "tk_bv" + el, x, y, hpK); d.Guards++; g.Target = Player.Id;
            if (hpK != 1) { g.St.Patk *= TangKiem.FORCE_ATK / hpK; g.St.Matk *= TangKiem.FORCE_ATK / hpK; }
            for (int k = 0; k < TangKiem.GUARD_DETU; k++) { double a = k * Math.PI * 2 / TangKiem.GUARD_DETU; var m = DunSpawn(d, "tk_detu", x + Math.Cos(a) * 2, y + Math.Sin(a) * 2); m.Target = Player.Id; }
        }

        void KillSt5(DungeonState d, Actor m)
        {
            if (!m.Def.Id.StartsWith("tk_bv")) return;
            d.Guards--;
            if (d.Guards > 0 || d.PullOrder.Count < 5 || d.AltarIds[0] != 0) return;
            // Hạ đủ năm Bảo vệ ngũ hành: năm kiếm đài hiện ra (Kim, Mộc, Thủy, Hỏa, Thổ)
            var pp = TangKiemGen.POS[5];
            for (int j = 0; j < 5; j++)
            {
                var a = DunSpawn(d, "tk_kiemdai", pp[10 + j * 2], pp[10 + j * 2 + 1]); a.Name = "Kiếm đài " + TangKiem.ELEM_NAME[j];
                d.AltarIds[j] = a.Id; d.Props.Add(a.Id);
            }
            Log("Tàng Kiếm Các đại viện vọng đến tiếng chạy nặng nề của guồng quay: năm kiếm đài đã hiện ra.", "quest"); Rev++;
        }

        /// <summary>Hệ của thanh kiếm sắp cắm (theo thứ tự đã rút); -1 là đã cắm hết hoặc chưa tới lúc</summary>
        public int TkNextSword() { var d = Dungeon; return d == null || d.Stage != 5 || d.AltarIds == null || d.AltarIds[0] == 0 || d.Placed >= 5 ? -1 : d.PullOrder[d.Placed]; }

        /// <summary>Kiếm đài đúng cho thanh sắp cắm theo quy luật đã chốt (chưa chốt thì Tương Thế); auto dùng</summary>
        public int TkNextAltar() { int s = TkNextSword(); return s < 0 ? -1 : TangKiem.RULES[Dungeon.Rule < 0 ? 0 : Dungeon.Rule][s]; }

        /// <summary>Cắm thanh kiếm kế tiếp vào kiếm đài j (phải đứng sát đài)</summary>
        public bool TkPlace(int j)
        {
            var d = Dungeon; int s = TkNextSword();
            if (s < 0 || j < 0 || j >= 5) { Log("Chưa có kiếm để cắm.", "bad"); return false; }
            if (d.AltarDone[j]) { Log("Kiếm đài này đã có kiếm.", "bad"); return false; }
            var alt = MobAlive(d.AltarIds[j]); var p = Player;
            if (alt == null || Dist(alt.X, alt.Y, p.X, p.Y) > TangKiem.NEAR) { Log("Phải đứng sát kiếm đài.", "bad"); return false; }
            // Cặp (kiếm, đài) phải thuộc quy luật đã chốt; chưa chốt thì thuộc một trong năm quy luật, lần cắm đúng đầu tiên chốt quy luật
            int rule = -1;
            if (d.Rule >= 0) { if (TangKiem.RULES[d.Rule][s] == j) rule = d.Rule; }
            else for (int r = 0; r < TangKiem.RULES.Length && rule < 0; r++) if (TangKiem.RULES[r][s] == j) rule = r;
            if (rule < 0)
            {
                Log("Cắm kiếm xuống phát hiện một luồng sức mạnh dội ra, khó lòng địch nổi!", "bad");
                if (!d.AltarWrong[j]) { d.AltarWrong[j] = true; SpawnGuards(d, s, alt.X, alt.Y); }
                Rev++; return false;
            }
            d.Rule = rule; d.AltarDone[j] = true; d.Placed++;
            Log($"Cắm {TangKiem.ELEM_NAME[s]} kiếm vào Kiếm đài {TangKiem.ELEM_NAME[j]}. ({d.Placed}/5)", "quest");
            if (d.Placed >= 5 && !d.BossUp) { Log("Trưởng lão Tàng Kiếm Các: " + TangKiem.RULE_WORD[d.Rule], "quest"); SpawnBoss(d); }
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Vật gần người chơi nhất có thể tương tác ở ải 5: "sword" (chỗ kiếm) hoặc "altar" (kiếm đài); kind null là không có</summary>
        public int TkNear(out string kind)
        {
            kind = null; var d = Dungeon; if (d == null || d.Id == YenVan.ID || d.Stage != 5 || d.BossUp || d.SwordIds == null) return -1; var p = Player;
            for (int i = 0; i < 5; i++) { var s = d.SwordIds[i] != 0 ? MobAlive(d.SwordIds[i]) : null; if (s != null && Dist(s.X, s.Y, p.X, p.Y) <= TangKiem.NEAR) { kind = "sword"; return i; } }
            if (TkNextSword() >= 0)
                for (int j = 0; j < 5; j++) { var a = d.AltarDone[j] ? null : MobAlive(d.AltarIds[j]); if (a != null && Dist(a.X, a.Y, p.X, p.Y) <= TangKiem.NEAR) { kind = "altar"; return j; } }
            return -1;
        }

        /// <summary>Đích ải 5 cho auto khi không còn hộ vệ: kiếm chưa rút có người rút được, rồi kiếm đài đúng cho thanh kế tiếp</summary>
        Pt St5Goal(DungeonState d)
        {
            var p = Player; Actor best = null; double bd = double.MaxValue;
            for (int i = 0; i < 5; i++)
            {
                var s = d.SwordIds[i] != 0 ? MobAlive(d.SwordIds[i]) : null; if (s == null) continue;
                // Kiếm có người đủ tiềm năng rút trước, kiếm phải cưỡng rút để sau
                double q = Dist(s.X, s.Y, p.X, p.Y) + (PullerOf(d, d.SwordElem[i]) == null ? 1000 : 0); if (q < bd) { bd = q; best = s; }
            }
            if (best != null) return new Pt(best.X, best.Y);
            int j = TkNextAltar(); var alt = j >= 0 ? MobAlive(d.AltarIds[j]) : null;
            return alt == null ? null : new Pt(alt.X, alt.Y);
        }

        /// <summary>Auto ở ải 5: đứng sát kiếm thì rút, sát kiếm đài đúng thì cắm (lệnh công khai như người chơi bấm)</summary>
        public bool TkAuto()
        {
            int k = TkNear(out var kind); if (kind == null) return false;
            if (kind == "sword") return TkPullWhy(k) == null && TkPull(k);
            return k == TkNextAltar() && TkPlace(k);
        }

        /// <summary>Quái đứng làm vật trong ải (kiếm, kiếm đài): đồng đội và auto không đánh</summary>
        public bool IsProp(Actor m) => (Dungeon != null && Dungeon.Props.Contains(m.Id)) || (Wb != null && WbIsBox(m)) || (Bsm != null && BsmIsChest(m)) || HkIsBox(m) || VktIsProp(m) || TntIsProp(m) || LsIsProp(m) || DhcIsProp(m) || StdIsProp(m) || TtdIsProp(m) || ThuIsProp(m);

        /* ---------- Bảo rương ngẫu nhiên ---------- */
        /// <summary>Rương vỡ: quay một hiệu ứng, áp cho người đánh rương đầu tiên (tiền, kinh nghiệm vào người chơi)</summary>
        void OpenChest(DungeonState d, Actor chest)
        {
            var who = Tr(chest.Target) ? Actor(chest.Target) : null; if (who == null || who.Hp <= 0 || (who != Player && who.Kind != "ally")) who = Player;
            string fx = TangKiem.CHEST[(int)DunRng.Int(0, TangKiem.CHEST.Length - 1)];
            double xp = World.MobXpAt(d.Lvl) * TangKiem.CHEST_XP, dur = TangKiem.CHEST_BUFF;
            Buff B(string name, bool good, double t) => new Buff { Id = "tk_chest_" + fx, Name = name, T = t, Dur = t, Good = good, Color = good ? "#ffd27a" : "#a080e0", Src = chest.Id };
            string what; bool bad = false;
            switch (fx)
            {
                case "money": { double v = Js.Round(xp * TangKiem.CHEST_MONEY * DunRng.Range(0.8, 1.2)); C.Money += v; what = "nhặt được " + Economy.Money(v); break; }
                case "xp": { double v = Js.Round(xp * DunRng.Range(0.8, 1.2)); GainXp(v); what = "được " + Js.Grp(v) + " kinh nghiệm"; break; }
                case "xp2": { double v = Js.Round(xp * 2); GainXp(v); what = "được gấp đôi kinh nghiệm: " + Js.Grp(v); break; }
                case "bleed": { var b = B("Mất máu", false, 15); b.Dps = who.St.HpMax * 0.02; b.Tick = 0.5; AddBuff(who, b); what = "trúng bẫy, mất máu 15 giây"; bad = true; break; }
                case "drain": who.Mp = Math.Max(0, who.Mp - who.St.MpMax * 0.5); what = "bị hút mất nửa nội lực"; bad = true; break;
                case "dodge": { var b = B("Né tránh", true, 30); b.Dodge = 0.5; AddBuff(who, b); what = "né tránh tăng 50% trong 30 giây"; break; }
                case "heal": who.Hp = Math.Min(who.St.HpMax, who.Hp + who.St.HpMax * 0.25); what = "hồi 25% sinh lực"; break;
                case "mana": GainMp(who, who.St.MpMax * 0.35); what = "hồi 35% nội lực"; break;
                case "acc": { var b = B("Chính xác", true, dur); b.AccP = 0.5; AddBuff(who, b); what = "chính xác tăng 50% trong 60 giây"; break; }
                case "crit": { var b = B("Chí mạng", true, dur); b.Crit = 0.25; AddBuff(who, b); what = "chí mạng tăng 25% trong 60 giây"; break; }
                case "haste": { var b = B("Tốc đánh", true, dur); b.Haste = 0.25; AddBuff(who, b); what = "tốc đánh tăng 25% trong 60 giây"; break; }
                case "slowatk": { var b = B("Tay chậm", false, dur); b.Haste = -0.3; AddBuff(who, b); what = "tốc đánh giảm 30% trong 60 giây"; bad = true; break; }
                case "speed": { var b = B("Chân nhanh", true, dur); b.Speed = 0.5; AddBuff(who, b); what = "tốc chạy tăng 50% trong 60 giây"; break; }
                case "slow": { var b = B("Chân chậm", false, dur); b.Slow = 0.5; AddBuff(who, b); what = "tốc chạy giảm 50% trong 60 giây"; bad = true; break; }
                case "atk": { var b = B("Khí lực", true, dur); b.AtkP = 0.25; AddBuff(who, b); what = "công tăng 25% trong 60 giây"; break; }
                case "weak": { var b = B("Suy yếu", false, dur); b.AtkP = -0.25; AddBuff(who, b); what = "công giảm 25% trong 60 giây"; bad = true; break; }
                default:
                    {
                        double t = fx == "sleep" ? 20 : fx == "stun" ? 10 : 15;
                        string nm = fx == "chaos" ? "Hỗn loạn" : fx == "para" ? "Tê liệt" : fx == "sleep" ? "Ngủ say" : "Choáng";
                        var b = B(nm, false, t); b.Stun = true; if (fx == "para") b.Palsy = true; AddBuff(who, b);
                        what = nm.ToLowerInvariant() + " " + Js.Grp(t) + " giây"; bad = true; break;
                    }
            }
            Log($"{who.Name} đập vỡ bảo rương: {what}.", bad ? "bad" : "good");
            Rev++;
        }

        /* ---------- Điểm tích lũy, đổi Bội ---------- */
        /// <summary>Điểm tích lũy Tàng Kiếm đang có</summary>
        public double TkScore => C.Mats == null ? 0 : Math.Max(0, C.Mats[TangKiem.K_DIEM]);
        /// <summary>Bội bậc bac (5, 7) của lưu phái người chơi đổi được ở Sứ giả; null khi lưu phái không có bộ</summary>
        public ItemTpl TkBoiTpl(int bac) => TangKiem.TkPieces(TangKiem.TkRoute(C.Branch), bac, C.Gender).Find(t => t.Slot == "ring");
        /// <summary>Vì sao chưa đổi được Bội bậc bac; null là được: gần Sứ giả, đã vào lưu phái có bộ, đủ điểm, túi còn chỗ</summary>
        public string TkBoiWhy(int bac)
        {
            if (!Near(TangKiem.ROLE)) return "Phải đứng gần Sứ giả Tàng Kiếm.";
            if (string.IsNullOrEmpty(C.Sect) || C.Sect == "tanthu") return "Ngươi chưa gia nhập môn phái, không thể nhận phần thưởng!";
            if (TkBoiTpl(bac) == null) return "Tại hạ hình như không thấy lưu phái các hạ đã học, nên không có trang bị nào dành cho các hạ đổi.";
            if (TkScore < TangKiem.BoiCost(bac)) return $"Điểm tích lũy của bạn không đủ (cần {Js.Grp(TangKiem.BoiCost(bac))}, đang có {Js.Grp(TkScore)}).";
            if (Chars.BagFull(C)) return "Túi đã đầy.";
            return null;
        }
        /// <summary>Đổi Bội bậc bac (GS_TaskReward_1, 2): trừ điểm, Bội vào túi</summary>
        public bool TkBoi(int bac)
        {
            var why = TkBoiWhy(bac); if (why != null) { Log(why, "bad"); return false; }
            var t = TkBoiTpl(bac); C.Mats[TangKiem.K_DIEM] = TkScore - TangKiem.BoiCost(bac);
            var it = Items.FromTpl(t, C.NextId++, C.Sect); it.Q = TangKiem.RUONG_Q; C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Đổi {Js.Grp(TangKiem.BoiCost(bac))} điểm tích lũy Tàng Kiếm lấy {Items.ItemName(it)}.", "good"); Rev++; return true;
        }

        /* ---------- Thưởng 7 lượt ---------- */
        /// <summary>Đủ 7 lượt hôm nay và chưa nhận thưởng</summary>
        public bool CanClaimSeven => C.Daily.Tk >= TangKiem.DAILY_MAX && C.Daily.Tk < TangKiem.SEVEN_DONE;

        /// <summary>Nhận thưởng tham gia 7 lượt ở Sứ giả Tàng Kiếm (mỗi ngày một lần)</summary>
        public bool ClaimSeven()
        {
            if (!CanClaimSeven) { Log(C.Daily.Tk >= TangKiem.SEVEN_DONE ? "Hôm nay đã nhận thưởng 7 lượt." : $"Vào đủ {TangKiem.DAILY_MAX} lượt trong ngày mới nhận được thưởng.", "bad"); return false; }
            C.Daily.Tk = TangKiem.SEVEN_DONE;
            double xp = Js.Round(World.MobXpAt(TangKiem.DefaultTier(C.Lvl)) * TangKiem.SEVEN_XP); GainXp(xp);
            C.LsK += TangKiem.SEVEN_LSK; var k = Shops.MatKey(TangKiem.TICKET, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + TangKiem.SEVEN_TICKET;
            // 10 Ma Tinh không khóa như server (TrangBiBo.SEVEN_MA_TINH), đổi sư môn bộ 4, 5 ở Sứ giả môn phái
            C.Mats[TrangBiBo.MA_TINH] = Math.Max(0, C.Mats[TrangBiBo.MA_TINH]) + TrangBiBo.SEVEN_MA_TINH;
            Log($"Thưởng vượt Tàng Kiếm 7 lượt: {Js.Grp(xp)} kinh nghiệm, {Js.Grp(TangKiem.SEVEN_LSK)} linh thạch khóa, {Js.Grp(TangKiem.SEVEN_TICKET)} Anh Hùng Thiếp, {Js.Grp(TrangBiBo.SEVEN_MA_TINH)} Ma Tinh.", "good");
            Rev++; return true;
        }

        /// <summary>Người chơi và đồng đội</summary>
        IEnumerable<Actor> PartyActors() { yield return Player; foreach (var a in Allies) yield return a; }

        void StageClear(DungeonState d)
        {
            d.Done = true; d.BossUp = false;
            bool more = d.Stage < TangKiem.LAST_STAGE; d.Left = more ? TangKiem.NEXT_WAIT : TangKiem.DONE_WAIT;
            // Dọn quái còn lại của ải
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; d.Counted.Add(m.Id); }
            double xp = Js.Round(World.MobXpAt(d.Lvl) * (TangKiem.STAGE_XP.TryGetValue(d.Stage, out var k) ? k : 40));
            GainXp(xp);
            Log($"Qua ải {d.Stage} {TangKiem.STAGE_NAME[d.Stage]}! Được {Js.Grp(xp)} kinh nghiệm.", "good");
            // Điểm tích lũy Tàng Kiếm (TB_StoreScore), đổi Bội ở Sứ giả
            double sc = TangKiem.StageScore(d.Lvl, d.Stage);
            if (sc > 0) { C.Mats[TangKiem.K_DIEM] = Math.Max(0, C.Mats[TangKiem.K_DIEM]) + sc; Log($"Điểm tích lũy Tàng Kiếm +{Js.Grp(sc)} (đang có {Js.Grp(C.Mats[TangKiem.K_DIEM])}).", "info"); }
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua)
            SktGive(SuKienThang.SRC_DUN, "Qua ải " + TangKiem.STAGE_NAME[d.Stage]);
            // Thưởng boss (chủ dự án 27/12/2026): chắc chắn một món thần binh hay bộ Tàng Kiếm theo lưu phái; bộ tím đúng mẫu server vẫn có tỉ lệ ở mức
            // cao nhất (người chơi từ cấp 70); boss từ ải TangKiem.BOSS_HK_STAGE có TangKiem.BOSS_HK_P một món Tàng Kiếm vàng, trùm ải 5 quay thêm bảng
            // vàng của server; linh thạch
            // thường theo ải. Không còn món ngẫu nhiên phẩm thường
            string good = "Đồ quý của " + TangKiem.MOBS[TangKiem.BOSS[d.Stage]].Name;
            if (TangKiem.GoodOn(d.Lvl, C.Lvl) && DunRng.Chance(TangKiem.BossGoodP(C.Lvl))) GiveTkTpl(Jx2Items.Get(TangKiem.GoodTpl(d.Stage, C.Gender)), TangKiem.GOOD_Q, good);
            TkLootItem(d, good);
            if (d.Stage >= TangKiem.BOSS_HK_STAGE && DunRng.Chance(TangKiem.BOSS_HK_P)) GiveHk(TangKiem.HkTpl(TangKiem.HkAny(DunRng.Next()), C.Gender), d.Stage);
            if (TangKiem.HkOn(d.Stage, d.Lvl, C.Lvl)) { var hk = TangKiem.HkRoll(DunRng.Next(), C.Lvl); if (hk != null) GiveHk(TangKiem.HkTpl(hk, C.Gender)); }
            double lst = TangKiem.STAGE_LST.TryGetValue(d.Stage, out var lv0) ? lv0 : 0;
            if (lst > 0) { C.LsT += lst; Emit(new LootEvent { Kind = "stone", Text = Js.Grp(lst) + " linh thạch", N = lst, Q = 4 }); Log($"{good}: nhận {Js.Grp(lst)} linh thạch.", "good"); }
            Log(more ? $"Chọn \"Sang ải {d.Stage + 1}\" (hoặc gõ \"tiếp\") để vào {TangKiem.STAGE_NAME[d.Stage + 1]}; sau {Js.Grp(TangKiem.NEXT_WAIT)} giây không chọn thì cả đội về thành."
                     : $"Các ải sau chưa mở. Cả đội sẽ về thành sau {Js.Grp(TangKiem.DONE_WAIT)} giây (gõ \"ra\" để về ngay).", "info");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>
        /// Một món rơi của Tàng Kiếm (quái hay boss): bộ Tàng Kiếm theo lưu phái (TangKiem.TB_SET_P khi lưu phái có bộ ở mức này) hay thần binh phẩm
        /// TangKiem.TB_Q ở ô ngẫu nhiên
        /// </summary>
        void TkLootItem(DungeonState d, string from)
        {
            var pick = TkPiece(d);
            if (pick != null && DunRng.Chance(TangKiem.TB_SET_P)) GiveTkTpl(pick, TangKiem.RUONG_Q, from);
            else GiveDunItem(d, TangKiem.TB_Q, null, from);
        }
        /// <summary>Quái trong Tàng Kiếm gục (Game.KillMob thay phần rơi đồ thường): quái thường, tinh anh có tỉ lệ rơi một món của TkLootItem</summary>
        void TkMobLoot(Actor m)
        {
            var d = Dungeon; if (d == null || d.Id != "tangkiem" || m.Def?.Boss == true || IsProp(m)) return;
            if (DunRng.Chance(m.Elite == true ? TangKiem.ELITE_ITEM_P : TangKiem.MOB_ITEM_P)) TkLootItem(d, m.Name);
        }
        /// <summary>Thưởng một món trang bị phẩm q vào túi (ô slot, null là ô ngẫu nhiên); túi đầy thì báo mất</summary>
        void GiveDunItem(DungeonState d, double q, string slot, string from)
        {
            if (Chars.BagFull(C)) { Log($"{from}: túi đã đầy, không nhận được đồ.", "bad"); return; }
            slot = slot ?? Items.SLOTS[(int)DunRng.Int(0, Items.SLOTS.Length - 1)];
            var wts = slot == "weapon" ? Chars.WeaponTypesOf(C) : null;
            var it = NewItem(DunRng, C.NextId++, C.Sect, d.Lvl, q, slot, null, wts != null && wts.Count > 0 ? wts[0] : null); C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
        }

        /// <summary>
        /// Một mẫu bộ Tàng Kiếm 5x theo lưu phái người chơi từ mức TangKiem.RUONG_5X_TIER (mức cao nhất, từ cấp RUONG_7X_LVL: 7x), ô ngẫu nhiên trong các ô
        /// của bộ, vũ khí đúng loại của nhánh khi bộ có hai loại (Thiếu Lâm tục gia: Đao, Côn); null khi mức thấp hơn hay lưu phái không có bộ
        /// </summary>
        ItemTpl TkPiece(DungeonState d)
        {
            int route = d.Lvl >= TangKiem.RUONG_5X_TIER ? TangKiem.TkRoute(C.Branch) : 0;
            int bac = d.Lvl >= TangKiem.TIERS[TangKiem.TIERS.Length - 1] && C.Lvl >= TangKiem.RUONG_7X_LVL ? 7 : 5;
            var ps = TangKiem.TkPieces(route, bac, C.Gender);
            if (ps.Count == 0) return null;
            var slots = new List<string>(); foreach (var t in ps) if (!slots.Contains(t.Slot)) slots.Add(t.Slot);
            string slot = slots[(int)DunRng.Int(0, slots.Count - 1)];
            var wts = Chars.WeaponTypesOf(C); ItemTpl pick = null;
            bool Fit(ItemTpl t) { for (int i = 0; i < wts.Count; i++) if (wts[i] == t.WType) return true; return false; }
            foreach (var t in ps) if (t.Slot == slot && (pick == null || slot == "weapon" && Fit(t) && !Fit(pick))) pick = t;
            return pick;
        }

        /// <summary>Một món đúng mẫu Tàng Kiếm (đồ quý boss, rương tinh chế) phẩm q vào túi; túi đầy thì báo mất</summary>
        void GiveTkTpl(ItemTpl t, double q, string from)
        {
            if (t == null) return;
            if (Chars.BagFull(C)) { Log($"{from}: túi đã đầy, không nhận được {t.Name}.", "bad"); return; }
            var it = Items.FromTpl(t, C.NextId++, C.Sect); it.Q = q; C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
        }

        /// <summary>Một món Tàng Kiếm vàng (mẫu tpl) vào túi, phẩm TangKiem.HK_Q, báo toàn server như món vàng của server; túi đầy thì báo mất</summary>
        void GiveHk(string tpl, int stage = TangKiem.HK_STAGE)
        {
            var t = Jx2Items.Get(tpl); if (t == null) return;
            string who = TangKiem.MOBS[TangKiem.BOSS[stage]].Name;
            if (Chars.BagFull(C)) { Log($"{who} rơi {t.Name} nhưng túi đã đầy, không nhận được.", "bad"); return; }
            var it = Items.FromTpl(t, C.NextId++, C.Sect); it.Q = TangKiem.HK_Q; C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Người chơi {C.Name} hạ {who} ở Tàng Kiếm Sơn Trang, nhận được {Items.ItemName(it)}!", "ht");
        }
    }
}
