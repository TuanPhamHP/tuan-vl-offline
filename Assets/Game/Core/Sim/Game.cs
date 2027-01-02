// Port của src/sim/game.ts (phần đầu: trường, khởi tạo, vào map, sinh quái, vòng lặp, bùa, người chơi, di chuyển).
// Các phần sau ở Game.Combat.cs (võ công, đòn đánh, thưởng, quái, cổ trùng, đạn, vùng), Game.Commands.cs (lệnh, thử võ công),
// Game.Quest.cs (nhiệm vụ, truy nã). Thứ tự hàm giữ như bản gốc khi đọc lần lượt bốn tệp.
/**
 * Lõi mô phỏng. Không đụng DOM, không đọc đồng hồ hệ thống, chạy được trong Node.
 * Người chơi và bot cùng gọi các hàm ở mục "Lệnh"; không có đường tắt riêng cho bot.
 */
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Lệnh đánh đang theo: mục tiêu, chiêu, có lặp lại bằng đòn thường không</summary>
    public class Order
    {
        public double Target;
        public string Skill;
        public bool Repeat;
        /// <summary>Chiêu đánh lặp (ô chuột trái của người chơi): hồi chiêu xong thì dùng lại, lúc chờ thì đánh đòn thường; null là đòn thường</summary>
        public string Main;
    }

    /// <summary>Đang vận thần hành: map đích, giây còn lại</summary>
    public class TravelChannel
    {
        public string Map;
        public double T;
    }

    /// <summary>Nơi cần tới của một nhiệm vụ (Game.QuestWhere): map, và NPC cần gặp nếu có</summary>
    public class QuestSpot
    {
        public string Map, Npc;
    }

    /// <summary>Thưởng truy nã (kiểu trả về của bountyReward)</summary>
    public class BountyReward
    {
        public double Xp, Money, Iron, LsK;
        /// <summary>Lệnh lớn: hộp nguyên liệu sự kiện, linh thạch, điểm luyện, Điểm Tiếu Y (chủ dự án 27/12/2026)</summary>
        public double Boxes, LsT, TuVi, TieuY;
        /// <summary>Danh vọng: lệnh thường Economy.BOUNTY_FAME, lệnh lớn Economy.BOUNTY_BIG_FAME (chủ dự án chốt 29/12/2026)</summary>
        public double Fame;
        /// <summary>Túi Quà Võ Lâm: lệnh lớn TuiQua.BOUNTY_BIG_N, qua trần ngày của túi (chủ dự án chốt 30/12/2026)</summary>
        public double Tq;
    }

    public partial class Game
    {
        static double Dist(double ax, double ay, double bx, double by) => JsMath.Hypot(ax - bx, ay - by);
        /** Các ô đồ mòn khi bị đánh trúng */
        static readonly string[] WORN = { "helm", "armor", "pants", "boots", "pendant", "ring" };
        static readonly Dictionary<string, MapRt> mapCache = new Dictionary<string, MapRt>();
        static readonly List<string> mapOrder = new List<string>();
        /// <summary>Số map giữ trong bộ nhớ đệm: map JX2 tới 600 × 600 ô, mỗi map vài MB, giữ hết thì bản web phình theo số map đã đi qua</summary>
        const int MAP_CACHE = 12;
        public static MapRt GetMap(string id)
        {
            if (mapCache.TryGetValue(id, out var m)) return m;
            m = MapGen.GenMap(id == Arena.MAP ? Arena.MAP_DEF : World.MAP[id]); mapCache[id] = m; mapOrder.Add(id);
            // bỏ map cũ nhất (Game đang giữ map nào thì vẫn dùng được đối tượng đó, lần sau vào lại thì sinh lại, cùng kết quả)
            if (mapOrder.Count > MAP_CACHE) { mapCache.Remove(mapOrder[0]); mapOrder.RemoveAt(0); }
            return m;
        }

        /// <summary>Đòn đang ra: chiêu, mục tiêu hoặc điểm nhắm</summary>
        class Pending
        {
            public SkillDef Sd; public double Target; public double X, Y; public bool Fired;
            /// <summary>Đòn nhiều nhịp (SkillDef.Beats): nhịp kế tiếp chưa phát và hệ số nhân của nhịp đang phát</summary>
            public int Beat; public double K = 1;
            /// <summary>
            /// Nhịp của bản chiêu theo cấp lúc tung (Game.SkillAt: số mũi BeatN, mốc Beats.i.At); Sd là bản gốc mang đủ nhịp cấp cao nhất,
            /// trước đây vòng phát đọc Sd.Beats nên Liên Xạ Thuật cấp 1 bắn 7 mũi thay vì 3
            /// </summary>
            public Beat[] Beats;
            /// <summary>Góc lệch (radian) của mũi ở từng nhịp (SkillDef.Wobble), gieo một lần lúc tung; null là mọi mũi bay thẳng</summary>
            public double[] Dev;
            /// <summary>Tầng chiêu đã lên ở lần tung này (SkillDef.Ups); null là tầng 1</summary>
            public SkillUp Up;
            /// <summary>Hiệu ứng xấu có xác suất (Buff.Chance) có dính ở lần tung này không; ProcBase là lần gieo theo hiệu ứng gốc, nhịp không lên tầng của chiêu gieo tầng từng kích lấy lại</summary>
            public bool Proc = true, ProcBase = true;
            /// <summary>Xung kích (SkillDef.Rush): quãng còn phải lao (ô) theo hướng (Rx, Ry) đã chuẩn hóa, tốc độ RushV ô mỗi giây</summary>
            public double RushLeft, Rx, Ry, RushV;
            /// <summary>Quãng lùi của SkillDef.Hop: không dừng khi chạm kẻ địch như xung kích</summary>
            public bool Hop;
            /// <summary>Bẫy nhắm vào điểm (X, Y) hoặc mục tiêu: đặt đúng chỗ đó thay vì cạnh người theo hướng đang quay mặt</summary>
            public bool Aim;
        }
        /// <summary>Bẫy chờ đặt ở một điểm xa hơn tầm đặt (CastAt): nhân vật đi theo đường tới khi điểm vào tầm thì đặt</summary>
        sealed class TrapGo { public string Id; public double X, Y; }
        TrapGo trapGo;
        class RespawnAt { public double Camp; public double At; }

        public Char C;
        public MapRt Map; public Actor Player; public List<Actor> Mobs = new List<Actor>(); public List<Actor> Pets = new List<Actor>();
        public List<Drop> Drops = new List<Drop>(); public List<Projectile> Projs = new List<Projectile>(); public List<Zone> Zones = new List<Zone>();
        /** vật nhiệm vụ trên map hiện tại (tới nơi, điều tra, canh giữ) */
        public List<QObj> Qobjs = new List<QObj>();
        public List<GameEvent> Events = new List<GameEvent>(); public JsMap<double> Cds = new JsMap<double>(); public double HpCd = 0, MpCd = 0;
        /** thời gian chờ của bình vừa uống, để HUD vẽ vòng hồi */
        public double HpCdMax = 6, MpCdMax = 6;
        public Order Order = null;
        /** chiêu không cần mục tiêu, chờ dứt đòn hiện tại thì tung */
        public string Queued = null; public string NpcGoal = null; public TravelChannel Channel = null;
        /// <summary>Lệnh đánh đang bước sang tâm ô kề bên để nhìn thấy mục tiêu (chỉ trong phiên, không lưu); hết SideT giây thì thôi</summary>
        Pt sideTo; double sideT;
        /** tăng mỗi khi dữ liệu hiển thị trên panel đổi */
        public double Rev = 0, PickQ = 0, CombatT = 99; public string DeadBy = "";
        public readonly Rng Rng;
        double nid = 1; List<RespawnAt> respawn = new List<RespawnAt>(); Pending pend = null;
        /// <summary>
        /// Nhịp của chiêu rơi sau thời gian ra chiêu (Beat.At hoặc Impact lớn hơn 1: chiêu con JX2 chạy tiếp khi người đã tự do, chủ dự án
        /// 23/12/2026). T là số giây tính từ lúc bắt đầu ra chiêu, Dur là thời gian ra chiêu của lần tung đó
        /// </summary>
        sealed class Tail { public Pending Q; public double T, Dur; }
        List<Tail> tails = new List<Tail>();
        double bossId = 0;
        /** RNG riêng cho mòn đồ, để thêm độ bền không làm lệch chuỗi ngẫu nhiên của các đòn đánh */
        readonly Rng wearRng;
        /// <summary>Đồng hồ (C.Clock) lần cuối xét mòn vũ khí; mỗi Economy.WEAPON_WEAR_GAP giây xét nhiều nhất một lần</summary>
        double wpnWearAt = -1e9;
        /// <summary>RNG riêng của mòn ngựa (Game.MountWear.cs), không lệch chuỗi ngẫu nhiên của chiến đấu, mòn đồ</summary>
        readonly Rng horseRng;
        /** Gieo kháng khống chế (CcResist, Knock): RNG riêng để không lệch chuỗi chiến đấu; chỉ gieo khi mục tiêu có kháng */
        readonly Rng ccRng;
        /// <summary>Gieo phần sát thương có hiệu lực theo chênh cấp (Jx2Combat.LVL_PROB), tách khỏi Rng để không lệch chuỗi ngẫu nhiên chiến đấu</summary>
        readonly Rng lvRng;
        /// <summary>Gieo mũi chệch hướng (SkillDef.Wobble), RNG riêng để không lệch chuỗi ngẫu nhiên chiến đấu</summary>
        readonly Rng wobRng;
        /// <summary>Gieo lên tầng từng kích của chiêu nhiều kích (Skills.UpPerHit), mọi phe dùng chung; RNG riêng để không lệch chuỗi ngẫu nhiên chiến đấu</summary>
        readonly Rng kichRng;
        /** Gieo gãy khúc khi đang tấu mà trúng đòn (Skills.SONG_BREAK): RNG riêng */
        readonly Rng songRng;
        /// <summary>Lời nguyền của Tâm Cổ (Buff.Curse): xác suất mỗi giây và trạng thái rơi vào</summary>
        readonly Rng curseRng;
        /// <summary>Ngũ hành ngẫu nhiên mỗi đòn (Buff.RandElem: Huyễn Thần quyết cấp 1)</summary>
        readonly Rng elemRng;
        /// <summary>RNG riêng của dòng thuộc tính có xác suất (giảm nửa sát thương nhận), chỉ gieo khi có xác suất, không lệch chuỗi chiến đấu</summary>
        readonly Rng attrRng;
        /** Gieo loại vũ khí cho phái có nhiều loại nhập môn (Tân Thủ), tách khỏi RNG chiến đấu */
        readonly Rng wpnRng;
        /// <summary>RNG riêng của việc mở túi (Game.Pouch.cs)</summary>
        readonly Rng pouchRng;
        /// <summary>RNG riêng của mật tịch (sinh cuốn, lên cấp): tách khỏi chiến đấu để không lệch chuỗi ngẫu nhiên và mốc sim</summary>
        readonly Rng bookRng;
        /** RNG riêng cho vật phẩm nhiệm vụ rơi; id quái của đợt canh giữ đang đánh */
        readonly Rng qrng; List<double> wave = new List<double>();
        /** Canh giữ: giây cả đợt còn lại đều mất dấu người chơi, và nhịp gọi lại */
        double waveIdle = 0, waveCall = 0;

        // Điểm tạm cho ClearLine (không giữ lại điểm truyền vào), để vòng nóng không cấp phát
        readonly Pt sa = new Pt(), sb = new Pt();
        bool ClearLine(double ax, double ay, double bx, double by, double r = 0.28)
        {
            sa.X = ax; sa.Y = ay; sb.X = bx; sb.Y = by; return PathFind.ClearLine(Map, sa, sb, r);
        }
        bool Blocked(double x, double y) => PathFind.Blocked(Map, x, y);
        /// <summary>Giá trị truthy của số tùy chọn: undefined, 0, NaN là false</summary>
        static bool Tr(double? x) => x.HasValue && x.Value != 0 && !double.IsNaN(x.Value);
        static bool Tr(double x) => x != 0 && !double.IsNaN(x);

        /// <summary>Bản web mặc định seed = Math.random; ở đây bắt buộc truyền vào (quy ước mục 6)</summary>
        public Game(Char c, double seed)
        {
            C = c;
            int s = Js.ToInt32(seed);
            Rng = new Rng(seed); wearRng = new Rng(s ^ 0x5bd1e995); attrRng = new Rng(s ^ 0x2545f491); wpnRng = new Rng(s ^ 0x6a09e667); procRng = new Rng(s ^ 0x1f83d9ab); qiRng = new Rng(s ^ 0x5be0cd19); qrng = new Rng(s ^ 0x2f6b1c3d); smRng = new Rng(s ^ 0x3c6ef372); smDropRng = new Rng(s ^ 0x1f83d9ab); pouchRng = new Rng(s ^ 0x510e527f); duelRng = new Rng(s ^ 0x1b873593); plantRng = new Rng(s ^ 0x4cf5ad43); bookRng = new Rng(s ^ 0x7137449a); letterRng = new Rng(s ^ 0x2b8e3f1d); ccRng = new Rng(s ^ 0x9b05688c); songRng = new Rng(s ^ 0x5d6a3e1f); curseRng = new Rng(s ^ 0x7a3b9c51); elemRng = new Rng(s ^ 0x3f84d5b5); lvRng = new Rng(s ^ 0x6c8e9cf5); wobRng = new Rng(s ^ 0x1b0c3e7d); kichRng = new Rng(s ^ 0x2d4f8a1b); horseRng = new Rng(s ^ 0x4a7c15e3);
            // RNG riêng của nhiệm vụ Võ Lâm Sứ Giả (Game.SuGia.cs) và Thương Hội (Game.ThuongHoi.cs)
            sgRng = new Rng(s ^ 0x6d2b79f5); thRng = new Rng(s ^ 0x2c1b3c6d);
            // RNG riêng của Nga Mi buff (Game.NgaMi.cs): món rơi gieo theo Nga Mi, kiếm nhập môn
            nmRng = new Rng(s ^ 0x243f6a88);
            // Ba hạt riêng của bảng thưởng phó bản (bản f687d8d) là hạt cây Bồ Đề (Data/MonPhoBan.SEED_RENAME): gộp vào hạt Bồ Đề, giữ khóa
            if (c.Mats != null)
                foreach (var (o, nw) in MonPhoBan.SEED_RENAME)
                    foreach (bool lk in new[] { false, true })
                    {
                        string ko = Shops.MatKey(o, lk); double v = c.Mats[ko]; if (!(v > 0)) continue;
                        string kn = Shops.MatKey(nw, lk); c.Mats[kn] = Math.Max(0, c.Mats[kn]) + v; c.Mats.Delete(ko);
                    }
            // Nạp save đang ở trấn thì luôn về điểm tới: save cũ lưu tọa độ của trấn 36 × 36 (thanh-tri.md mục 6), mà SAVE_V không đổi
            // Save nhắc tới map không còn trong dữ liệu thì về Lạc Hà Trấn thay vì ném lỗi
            if (c.Map == null || !World.MAP.Has(c.Map)) c.Map = World.HOME;
            // Save ghi lúc đang đứng trên lôi đài: nạp lại thì về thành (map lôi đài chỉ vào qua StartDuel)
            if (c.Map == Arena.MAP) c.Map = World.HOME;
            // Phó bản không lưu: thoát game giữa ải thì lần sau vào lại ở thành
            if (TangKiemGen.MAP.ContainsValue(c.Map)) c.Map = World.HOME;
            // Kiếm Đãng Yến Vân không lưu: thoát game trong phó bản thì lần sau đứng ở Thành Đô (map 8013 chỉ vào qua Lạc Phi)
            if (c.Map == YenVanGen.MAP) c.Map = YenVanGen.TOWN;
            // Vạn Kiếm Trũng cũng vậy: lần sau đứng ở Phượng Tường (map 6020 chỉ vào qua Hắc Tổng Quản)
            if (c.Map == VanKiemTrungGen.MAP) c.Map = VanKiemTrungGen.TOWN;
            // Thái Nhất Tháp cũng vậy: lần sau đứng ở thành gần của map 6075 (MapDef.Hub)
            if (c.Map == ThaiNhatThapGen.MAP) c.Map = World.HubOf(ThaiNhatThapGen.MAP);
            if (c.Map == LuongSonGen.MAP) c.Map = World.HubOf(LuongSonGen.MAP);
            // Địa Huyền Cung: lần sau đứng ở Phượng Tường (map 427 chỉ vào qua Vân Hi Hòa)
            if (c.Map == DiaHuyenCungGen.MAP) c.Map = DiaHuyenCungGen.TOWN;
            // Chiến trường không lưu: thoát game giữa trận thì lần sau đứng ở thành gần chiến trường (trận đó tính thua, đã mất lượt). jx884 chỉ
            // còn ở save cũ; Nhạn Môn Quan giờ đánh trên bản đồ của Thiên Môn Trận, phân biệt bằng dấu ChienTruong.K_IN
            if (c.Map == ChienTruong.MAP) c.Map = World.HubOf(ChienTruong.MAP);
            if (c.Map == ThienMonTran.MAP) c.Map = World.HubOf(c.Mats[ChienTruong.K_IN] > 0 ? ChienTruong.MAP : ThienMonTran.MAP);
            c.Mats.Delete(ChienTruong.K_IN);
            // Save đứng ở map của thế giới cũ (World.JX2_ONLY đóng các map đó): về thành JX2 có bãi hợp cấp, đứng ở điểm vào của thành
            if (!World.Open(c.Map)) c.Map = World.TownFor(c.Lvl);
            // Đồ cũ chưa có mẫu JX2 đổi sang đồ JX2 cùng ô, cùng cấp (cần bảng mẫu đã nạp, Data/Jx2Items)
            ToJx2Items();
            ToJx2Base();
            // Món dưỡng thành ngoài Kim Xà sinh trước khi có dòng dưỡng thành: rút bù một lần (Game.KimXa.cs, docs/thiet-ke/duong-thanh.md)
            DtBackfill();
            ToJx2Pot();
            ToJx2PotB();
            // Nga Mi đi kèm (Game.NgaMi.cs): bù trường thiếu, trả đồ không thuộc chín ô của nó về Túi đồ
            NmShape();
            // Điểm tiềm năng theo luật trùng sinh vô hạn (02/01/2027): chỉnh một lần cho nhân vật, Nga Mi
            ToPotTs();
            // Chiêu trấn phái học quá cấp 10 (trước sách trấn phái) về cấp 10, trả lại kinh nghiệm, tiền (Sim/Game.TranPhai.cs)
            UltCap();
            // Sát khí: save đã học chiêu trấn phái trước khi có sát khí nhận 10 điểm như quà sư phụ (Sim/Game.SatKhi.cs)
            SkInit();
            StarterKit();
            SectWeaponFix();
            ToJx2Books();
            // Truy nã, việc sư môn nhắm quái đã bỏ khỏi dữ liệu thì hủy để nhận lại (Game.Quest.cs)
            DropStaleMobTasks();
            // Danh vọng Chiết Xung Xã tách khỏi danh vọng chung (Kiếm Đãng Yến Vân vòng A14): save cũ chép mức đã mở một lần (Game.VanSuc.cs)
            CxxFameInit();
            // Tọa thiền lúc ghi save (bản 32): Enter đứng dậy và xóa hai trường, nên đọc trước rồi ngồi lại sau (Game.UyThacMt.cs)
            double medOn = c.MedOn, medCv = c.MedCv;
            Enter(c.Map, World.MAP[c.Map]?.Town == true ? null : new Pt(c.X, c.Y));
            MedRestore(medOn, medCv);
            // Ngựa thưởng của phái mà save chưa có (save trước bản 16, hoặc vừa lên cấp lúc chạy bù): cấp lặng lẽ, không ghi nhật ký
            GrantMounts(false);
        }

        public void Emit(GameEvent e) { if (Events.Count < 600) Events.Add(e); }
        public void Log(string text, string tone = "info") { Emit(new LogEvent { Text = text, Tone = tone }); }
        public Actor Actor(double id)
        {
            if (id == Player.Id) return Player;
            foreach (var m in Mobs) if (m.Id == id) return m;
            foreach (var m in Pets) if (m.Id == id) return m;
            foreach (var m in Allies) if (m.Id == id) return m;
            foreach (var m in Pcs) if (m.Id == id) return m;
            // NPC phe người chơi ở chiến trường (Game.ChienTruong.Npc.cs) không nằm trong Mobs
            foreach (var m in BfNpcMine) if (m.Id == id) return m;
            return null;
        }
        public bool Dead => Player.State == "dead";
        public bool Town => Map.Def.Town == true;

        /* ---------------- Vào map ---------------- */
        public void Enter(string id, Pt at = null)
        {
            // Rời chiến trường bằng đường khác (thần hành, về thành): dọn trận trước khi đổi map
            if (Bf != null && id != BfMapId) BfClear();
            Map = GetMap(id); var c = C; c.Map = id;
            Robbers.Clear(); PcClear();
            var p = PathFind.NearestFree(Map, at ?? Map.Entry) ?? Map.Entry;
            Actor old = Player; var st = Chars.CalcStats(c); Look look = Chars.LookOf(c); BuildProcs();
            Player = new Actor
            {
                Id = nid++, Kind = "player", Name = c.Name, Lvl = c.Lvl, X = p.X, Y = p.Y, Px = p.X, Py = p.Y, Dir = 0.6, R = 0.3,
                Hp = old != null && old.Hp > 0 ? Math.Min(old.Hp, st.HpMax) : st.HpMax, Mp = old != null ? Math.Min(old.Mp, st.MpMax) : st.MpMax, St = st, Buffs = old?.Buffs ?? new List<Buff>(),
                State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0, Look = look, AtkCd = 0, Moved = 0,
            };
            Mobs = new List<Actor>(); Pets = new List<Actor>(); Drops = new List<Drop>(); Projs = new List<Projectile>(); Zones = new List<Zone>(); respawn = new List<RespawnAt>(); Order = null; Queued = null; atQ = null; pend = null; tails.Clear(); trapGo = null; Meditating = false; Channel = null; NpcGoal = null; bossId = 0; ResetQi(true); MountLeft = 0; MountTotal = 0;
            Leap = null; leapQ = null;
            // Đổi map thì bỏ khóa mục tiêu (Game.Lock.cs)
            LockTarget = 0;
            for (int i = 0; i < Map.Camps.Count; i++) for (int k = 0; k < World.CAMP_SIZE; k++) Spawn(i);
            PlaceAllies();
            Qobjs = new List<QObj>(); qGrab.Clear(); wave = new List<double>(); SyncQuest();
            Rev++; Emit(new MapEvent { Id = id });
        }

        static Stats CloneStats(Stats s) => new Stats
        {
            Patk = s.Patk, Matk = s.Matk, Pdef = s.Pdef, Mdef = s.Mdef, HpMax = s.HpMax, MpMax = s.MpMax,
            PatkMin = s.PatkMin, PatkMax = s.PatkMax, MatkMin = s.MatkMin, MatkMax = s.MatkMax, PdefP = s.PdefP, MdefP = s.MdefP, DodgeR = s.DodgeR, AccR = s.AccR,
            Crit = s.Crit, CritD = s.CritD, Haste = s.Haste, Speed = s.Speed, Cdr = s.Cdr, ResGain = s.ResGain, CcRes = s.CcRes, DotRed = s.DotRed, HealIn = s.HealIn, MpHealIn = s.MpHealIn, PotDur = s.PotDur,
            CcDur = s.CcDur, EffHit = s.EffHit, EffDur = s.EffDur, ResPen = s.ResPen,
            CcStun = s.CcStun, CcRoot = s.CcRoot, CcKnock = s.CcKnock, CcSlow = s.CcSlow, MpGuard = s.MpGuard, MpGuardK = s.MpGuardK,
            Res = s.Res, Tier2 = s.Tier2, Tier3 = s.Tier3, Drop = s.Drop, LuckGold = s.LuckGold, Stone = s.Stone, Qual = s.Qual,
            Leech = s.Leech, HpRegen = s.HpRegen, MpRegen = s.MpRegen, Dr = s.Dr, DotP = s.DotP, XpP = s.XpP, GoldP = s.GoldP,
            Thorns = s.Thorns, Pen = s.Pen, HalfDmg = s.HalfDmg, ManaCost = s.ManaCost, ManaLeech = s.ManaLeech, KillHp = s.KillHp, KillMp = s.KillMp, NpcP = s.NpcP, IgnHalf = s.IgnHalf,
            CritDef = s.CritDef, CritDRes = s.CritDRes, PhaDich = s.PhaDich, VoCu = s.VoCu, AtkBuffT = s.AtkBuffT, DefBuffT = s.DefBuffT, IgnIgnDef = s.IgnIgnDef, Spatter = s.Spatter, IgnDodge = s.IgnDodge,
            Recover = s.Recover, FastRec = s.FastRec, RetrRate = s.RetrRate, StaminaMax = s.StaminaMax,
        };
        static Look CloneLook(Look l) => new Look
        {
            Body = l.Body, C1 = l.C1, C2 = l.C2, C3 = l.C3, Scale = l.Scale, Hat = l.Hat, Female = l.Female, HairStyle = l.HairStyle,
            Weapon = l.Weapon, Hair = l.Hair, Skin = l.Skin, Tusk = l.Tusk, Stripes = l.Stripes, Bear = l.Bear, Beard = l.Beard,
            Gear = l.Gear, Model = l.Model, Aura = l.Aura, Species = l.Species, Fur = l.Fur, Rig = l.Rig,
        };

        /// <summary>{ ...l, scale }</summary>
        static Look ScaledLook(Look l, double scale) { var r = CloneLook(l); r.Scale = scale; return r; }

        /// <summary>scale: nhân độ cứng theo cấp (Data/MobScale); phó bản Tàng Kiếm tự chỉnh độ cứng riêng nên tắt</summary>
        Actor MkMob(MobDef def, double lvl, double x, double y, bool elite, bool scale = true)
        {
            // Thang số quái JX2 theo cấp (docs/thiet-ke/chien-dau-jx2.md mục 5): sinh lực, công min–max, chính xác, né, phòng điểm và phần
            // trăm; trùm, tinh anh nhân theo tỉ lệ của bảng JX2; Hp, Atk, PdefK, MdefK của MobDef là hệ số riêng của loài quái
            // Trùm: tỉ lệ trùm JX2 thay cho hệ số trùm cũ của MobDef (Hp 12, Atk 1,5 theo đường cong cũ), không nhân chồng
            var ms = Jx2Combat.MobAt(lvl); bool boss = def.Boss == true;
            // Độ cứng theo cấp (chủ dự án 25/12/2026): máu, lực tay, tốc đánh; tốc đánh giữ trong Stats.Haste của quái (TickMob chia nhịp đòn)
            double kHp = scale ? MobScale.K(MobScale.HP, lvl, boss) * MobScale.HP_ALL : 1, kAtk = scale ? MobScale.K(MobScale.ATK, lvl, boss) * MobScale.ATK_ALL : 1;
            double kSpd = scale ? MobScale.K(MobScale.SPD, lvl, boss) * MobScale.SPD_ALL : 1;
            double hp = ms.Hp * (boss ? Jx2Combat.BOSS_HP : def.Hp) * (elite ? Jx2Combat.ELITE_HP : 1) * kHp;
            double ak = (boss ? Jx2Combat.BOSS_ATK : def.Atk) * (elite ? Jx2Combat.ELITE_ATK : 1) * kAtk, aMin = Math.Max(1, Math.Round(ms.AtkMin * ak)), aMax = Math.Max(aMin + 1, Math.Round(ms.AtkMax * ak));
            double r = Math.Min(0.3, Attrs.BaseRes(lvl));
            var res = new JsMap<double>();
            foreach (var e in Attrs.ELEMS) res[e] = e == def.Elem ? r + Attrs.OWN_ELEM_RES : r;
            res["vo"] = 0;
            var st = new Stats
            {
                Patk = (aMin + aMax) / 2, Matk = (aMin + aMax) / 2, PatkMin = aMin, PatkMax = aMax, MatkMin = aMin, MatkMax = aMax,
                Pdef = Math.Round(ms.Pdef * (def.PdefK ?? 1)), Mdef = Math.Round(ms.Mdef * (def.MdefK ?? 1)), PdefP = ms.PdefP, MdefP = ms.MdefP, HpMax = Js.Round(hp), MpMax = 0,
                // Bạo kích theo mẫu server (MobDef.CritPt…, mỗi điểm 1%), Phá Địch, Vô Cụ của script khởi tạo
                DodgeR = ms.Dodge, AccR = ms.Acc * (boss ? 1.5 : 1), Crit = Jx2Combat.CRIT_BASE + def.CritPt / 100,
                CritD = Math.Min(Jx2Combat.CRIT_DMG_MAX, Jx2Combat.CRIT_DMG + def.CritDmg / 100), CritDef = def.AntiCrit / 100, CritDRes = def.AntiCritD / 100,
                PhaDich = def.PhaDich, VoCu = def.VoCu, Recover = def.Recover, FastRec = def.FastRec / 100, Haste = kSpd - 1, Speed = def.Spd, Cdr = 0, ResGain = 0,
                CcRes = 0, DotRed = 0, HealIn = 0, Res = res, Tier2 = 0, Tier3 = 0, Drop = 0, LuckGold = 0, Stone = 0, Qual = 0,
                Leech = 0, HpRegen = 0, MpRegen = 0, Dr = 0, DotP = 0, XpP = 0, GoldP = 0,
                // Điểm công, thủ ngũ hành của mẫu server (docs/thiet-ke/van-suc.md mục 3): Game.Hit tính cùng điểm Văn Sức của người chơi
                EleAtk = (double[])def.EleAtk?.Clone(), EleDef = (double[])def.EleDef?.Clone(),
            };
            var m = new Actor
            {
                Id = nid++, Kind = "mob", Name = elite ? def.Name + " tinh anh" : def.Name, Lvl = lvl, X = x, Y = y, Px = x, Py = y, Dir = Rng.Range(-3, 3), R = 0.32 * (def.Look.Scale ?? 1),
                Hp = st.HpMax, Mp = 0, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0,
                Look = elite ? ScaledLook(def.Look, (def.Look.Scale ?? 1) * 1.25) : def.Look,
                AtkCd = 0, Moved = 0, Def = def, Home = new Pt(x, y), Elite = elite, SpecialCd = 4, Repath = Rng.Next(),
            };
            Mobs.Add(m); return m;
        }
        void Spawn(int camp)
        {
            var cp = Map.Camps[camp];
            for (int i = 0; i < 12; i++)
            {
                double a = Rng.Range(0, 6.28), d = Math.Sqrt(Rng.Next()) * cp.R, x = cp.X + JsMath.Cos(a) * d, y = cp.Y + JsMath.Sin(a) * d;
                if (Blocked(x, y)) continue;
                var m = MkMob(World.MOBS[cp.Mob], cp.Lvl, x, y, Rng.Chance(0.045)); m.Camp = camp; return;
            }
        }
        public double BossReadyIn(string id) => Math.Max(0, C.BossAt[id] - C.Clock);

        /// <summary>Khung giờ vàng linh thạch lần trước báo (−2 là chưa xét lần nào)</summary>
        int stoneRush = -2;
        /// <summary>Đổi khung giờ vàng linh thạch (Economy.STONE_RUSH): vào khung thì báo tới mấy giờ, hết khung thì báo hết; mở game giữa khung cũng báo</summary>
        void StoneRushTick()
        {
            int r = Economy.StoneRushAt(C.Epoch); if (r == stoneRush) return;
            bool first = stoneRush == -2; stoneRush = r;
            if (r >= 0) Log($"Giờ vàng linh thạch: tới {Economy.STONE_RUSH[r].To:00}:00, quái rơi linh thạch khóa gấp {Js.Grp(Economy.STONE_RUSH_K)}.", "good");
            else if (!first) Log("Hết giờ vàng linh thạch.", "info");
        }

        /// <summary>
        /// Trừ hồi chiêu một nhịp, trừ chiêu hold đang ra đòn: giãn cách xuất chiêu tính từ lúc dứt động tác hoặc bị ngắt, hủy (chủ dự án
        /// 25/12/2026, mọi nhân vật dùng chiêu: người chơi, đồng đội, bot giang hồ, đấu thủ lôi đài, chiến trường, boss thế giới). Đặc chiêu
        /// của trùm thường vốn chỉ trừ khi không ra đòn (TickMob)
        /// </summary>
        static void CdTick(JsMap<double> cds, string hold, double dt)
        {
            if (cds == null || cds.Count == 0) return;
            foreach (var k in cds.Keys()) { if (k == hold) continue; cds[k] -= dt; if (cds[k] <= 0) cds.Delete(k); }
        }
        /// <summary>Chiêu a đang ra đòn (Actor.CastId) khi a ở trạng thái ra đòn, để CdTick giữ yên hồi chiêu của nó</summary>
        static string CastHold(Actor a) => a.State == "cast" ? a.CastId : null;

        /* ---------------- Vòng lặp ---------------- */
        public void Tick(double dt)
        {
            var c = C; var p = Player; c.Clock += dt; c.Stat.Time += dt; CombatT += dt; StaminaTick(dt); KmSkillTick(dt); LvTick(); DhTick();
            // Sát khí: nhịp online, xóa khi vào phó bản (Sim/Game.SatKhi.cs)
            SkTick(dt);
            c.Epoch += dt * 1000; double day = Economy.DayOf(c.Epoch); if (day != c.Daily.Day) { c.Daily.Day = day; c.Daily.Deaths = 0; c.Daily.Tk = 0; } if (day != Sumon.Day) SumonDay();
            // Tiêu Linh Thạch (Sim/Game.TieuLinhThach.cs): qua ngày, qua tháng thì quà đã đạt mà chưa nhận tự vào hành trang
            if (c.Tlt == null || c.Tlt.Day != day) TltRoll();
            StoneRushTick(); TlTick(dt); TtTick(); NsTick(dt);
            // Giãn cách xuất chiêu tính từ lúc dứt động tác hoặc bị ngắt, hủy (chủ dự án 25/12/2026): chiêu đang ra đòn chưa trừ hồi chiêu
            CdTick(Cds, p.State == "cast" && pend != null ? pend.Sd.Id : null, dt);
            HpCd = Math.Max(0, HpCd - dt); MpCd = Math.Max(0, MpCd - dt); TickPotCds(dt); TickQi(dt);
            if (Duel != null) TickDuel(dt);
            if (c.Plants != null && c.Plants.Count > 0) TickPlants();
            if (Robbers.Count > 0 || robDue.Count > 0) TickRobbers(dt);
            if (GhOn) GhTick(dt);
            // Boss thế giới (Sim/Game.WorldBoss.cs): chỉ khi App bật, sim và test không có
            if (WbOn) TickWb(dt);
            if (BsmOn) TickBsm(dt);
            // Boss Lan Hoa (Sim/Game.LanHoa.cs): chỉ khi App bật
            if (LhOn) TickLh(dt);
            // Quân sĩ Trí Đoạt Kinh Thư đứng 5 phút (Sim/Game.BaPheHd.cs)
            if (ktGuards.Count > 0) TickKt();
            // Quân Đoàn 21:15 ở một bản đồ thế lực (Sim/Game.BaPheHd.cs): chỉ khi App bật
            if (QdOn) TickQd();
            // Boss Hoàng Kim (Sim/Game.HoangKim.cs): chỉ khi App bật
            if (HkOn) TickHk(dt);
            TickHg();
            // Tinh lực hồi theo giờ thật, lần đầu có trần thì nạp đầy (Sim/Game.TinhLuc.cs)
            TlSync();
            // Thử võ công: đầy nội lực, không hồi chiêu, hình nhân tụt dưới 40% máu thì hồi đầy
            if (Testing != null) { p.Mp = p.St.MpMax; Cds = new JsMap<double>(); foreach (var m in Mobs) if (m.Def?.Id == "honhan" && m.Hp > 0 && m.Hp < m.St.HpMax * 0.4) m.Hp = m.St.HpMax; }
            // Bot giang hồ đang nằm trong Mobs (PK, Def là PkDef) đã PreTick ở vòng Mobs; tính lại là động tác, ra đòn của nó nhanh gấp đôi
            PreTick(p, dt); foreach (var a in Mobs) PreTick(a, dt); foreach (var a in Pets) PreTick(a, dt); foreach (var a in Allies) PreTick(a, dt); foreach (var a in Pcs) if (a.Def == null) PreTick(a, dt);
            if (p.State != "dead") TickPlayer(dt);
            if (Meditating) TickMeditate(dt);
            // Ngồi vận công hồi độ bền (Bổ Kim, Bổ Thạch; Sim/Game.MatTichChung.cs)
            if (p.Buffs.Count > 0 && p.State != "dead") TickRepair(dt);
            // Đang lên ngựa (Game.Mount.cs): đếm thanh tiến độ, di chuyển, ra chiêu, bị khống chế thì hủy
            if (MountLeft > 0) MountTick(dt);
            MountWearTick(dt);
            // Duyệt theo chỉ số trên mảng chụp lúc bắt đầu: quái gọi thêm trong vòng (boss gọi sói) vẫn được duyệt như for…of của JS
            { var mobs = Mobs; for (int i = 0; i < mobs.Count; i++) TickMob(mobs[i], dt); }
            TickLinhDieu(dt); TickVolley(dt);
            TickAllies(dt); TickPcs(dt); TickBotRush(dt);
            TickDungeon(dt); TickSatThu(dt); TickBattle(dt); TickHp(dt);
            // Thợ rèn Lưu ở Linh Bảo Sơn sau khi dùng Thiết chùy của Mạc Tam (Game.ThaiHu.cs)
            TickThuLuu();
            { var pets = Pets; for (int i = 0; i < pets.Count; i++) TickPet(pets[i], dt); }
            TickProj(dt); TickZones(dt); TickDrops(dt); TickQuest(dt);
            if (Mobs.Exists(m => m.State == "dead" && m.StateT > 1.1)) Mobs = Mobs.FindAll(m => !(m.State == "dead" && m.StateT > 1.1));
            TickLock();
            if (Pets.Count > 0) { foreach (var m in Pets) if (m.Hp <= 0) PetDied(m); Pets = Pets.FindAll(m => m.Hp > 0 && (m.Life ?? 0) > 0); }
            if (respawn.Count > 0)
            {
                var keep = new List<RespawnAt>();
                foreach (var r in respawn) { if (r.At > c.Clock) { keep.Add(r); continue; } Spawn((int)r.Camp); }
                respawn = keep;
            }
            var b = Map.Def.Boss;
            if (b != null && !Tr(bossId) && Map.Boss != null && BossReadyIn(b.Mob) <= 0)
            {
                var m = MkMob(World.MOBS[b.Mob], b.Lvl, Map.Boss.X, Map.Boss.Y, false); bossId = m.Id; Emit(new BossEvent { Name = m.Name });
            }
            // Cổng chuyển map của map JX2: bước vào vùng cổng thì sang map bên kia (không qua vận công thần hành, không mất phí).
            // Đang đi theo đường tới chỗ khác (điểm cuối ngoài vùng cổng) thì chỉ đi ngang qua, không chuyển map: auto và lệnh chạy tới
            // quái, NPC không lạc sang map khác; người chơi bấm vào cổng, đi phím hoặc cần điều khiển vào cổng thì vẫn sang
            if (Map.Portals != null && p.State != "dead" && Testing == null)
                foreach (var o in Map.Portals)
                {
                    if (JsMath.Hypot(p.X - o.X, p.Y - o.Y) >= o.R || !World.MAP.Has(o.To)) continue;
                    var end = p.Path.Count > 0 ? p.Path[p.Path.Count - 1] : null;
                    if (end != null && JsMath.Hypot(end.X - o.X, end.Y - o.Y) >= o.R) continue;
                    Enter(o.To, new Pt(o.Tx, o.Ty)); c = C; p = Player; break;
                }
            c.X = p.X; c.Y = p.Y;
        }
        /// <summary>1 cộng tổng giới hạn sinh lực tăng thêm (Buff.HpMaxP) của các tăng sức a đang mang</summary>
        static double HpBuffOf(Actor a)
        {
            double k = 1; var bs = a.Buffs; if (bs == null) return k;
            for (int i = 0; i < bs.Count; i++) if (bs[i].HpMaxP > 0 && bs[i].T > 0) k += bs[i].HpMaxP.Value;
            return k;
        }
        /// <summary>
        /// Sinh lực tối đa của a theo tăng sức tăng giới hạn sinh lực (Buff.HpMaxP, JX2 state_life_max_percent_add): nhân 1 + tổng lên bộ chỉ số
        /// (bản sao riêng của a lần đầu nhân, để không đổi bộ chỉ số dùng chung). Chỉ số bị dựng lại thì coi như chưa nhân. Sinh lực đang có giữ
        /// nguyên, giới hạn hạ thì kẹp xuống. Không có tăng sức nào như vậy thì không đụng tới chỉ số, sim giữ nguyên từng byte
        /// </summary>
        void HpBuffSync(Actor a)
        {
            if (a.St == null) return;
            if (a.HpBuffSt != a.St) a.HpBuffK = 1;
            double k = HpBuffOf(a); if (k == a.HpBuffK) return;
            if (a.HpBuffSt != a.St) a.St = a.St.Clone();
            a.St.HpMax = a.St.HpMax / a.HpBuffK * k; a.HpBuffK = k; a.HpBuffSt = a.St;
            if (a.Hp > a.St.HpMax) a.Hp = a.St.HpMax;
            if (a == Player) Rev++;
        }
        static void PreTick(Actor a, double dt) { a.Px = a.X; a.Py = a.Y; a.StateT += dt; if (Tr(a.Flash)) a.Flash = Math.Max(0, a.Flash.Value - dt); }

        void TickBuffs(Actor a, double dt)
        {
            // Giới hạn sinh lực theo tăng sức (Buff.HpMaxP): buff hết hay bị gỡ ở bất kỳ đâu, chỉ số bị dựng lại thì nhịp này tính lại
            if (a.HpBuffK != 1 || a.Buffs.Count > 0) HpBuffSync(a);
            if (a.Buffs.Count == 0) return;
            bool ended = false;
            var buffs = a.Buffs;
            for (int i = 0; i < buffs.Count; i++)
            {
                var b = buffs[i];
                double t0 = b.T ?? 0;
                b.T -= dt; if (b.T <= 0) ended = true;
                // Thuốc hồi dần: cộng đúng phần thời gian hiệu ứng còn chạy trong nhịp này, nên tổng hồi bằng tốc độ nhân giây hiệu lực
                if (Tr(b.HotHp) || Tr(b.HotMp))
                {
                    double run = Math.Max(0, Math.Min(dt, t0));
                    if (Tr(b.HotHp) && a.Hp > 0) a.Hp = Math.Min(a.St.HpMax, a.Hp + b.HotHp.Value * run);
                    if (Tr(b.HotMp)) GainMp(a, b.HotMp.Value * run);
                }
                if (Tr(b.Dps) || Tr(b.DpsHpP))
                {
                    b.Tick = (b.Tick ?? 0.5) - dt;
                    if (b.Tick <= 0) { b.Tick += 0.5; double v = DotTick(a, b); if (v > 0) { ApplyDamage(a, v, false, b.Src ?? 0, true); if (a.Hp <= 0) return; } }
                }
            }
            if (ended) a.Buffs = a.Buffs.FindAll(x => x.T > 0);
            // Tăng sức phát nhịp của người chơi (Vạn Tướng Thần Công): vô địch cho mình và đồng đội gần, vùng sát thương quanh thân
            if (a == Player) { BuffPulses(a, dt); FlagTick(a, dt); }
            // Lời nguyền (Buff.Curse: Tâm Cổ): mỗi giây gieo, trúng thì rơi vào một trạng thái ngẫu nhiên trong CurseDur giây; boss chỉ chảy máu
            List<Buff> cursed = null;
            foreach (var b in a.Buffs)
            {
                if (!(b.Curse > 0) || !(b.T > 0)) continue;
                b.CurseT = (b.CurseT ?? 1) - dt; if (b.CurseT > 0) continue; b.CurseT += 1;
                if (curseRng.Chance(b.Curse.Value)) (cursed ??= new List<Buff>()).Add(b);
            }
            if (cursed != null) foreach (var b in cursed)
                {
                    double d = b.CurseDur ?? 2; int k = a.Def?.Boss == true ? 3 : (int)curseRng.Int(0, 3);
                    var nb = new Buff { Id = b.Id + ":nguyen", Name = b.Name, T = d, Dur = d, Src = b.Src, Color = b.Color, Good = false };
                    if (k == 0) nb.Stun = true; else if (k == 1) { nb.Stun = true; nb.Sleep = true; } else if (k == 2) nb.Root = true; else nb.Bleed = true;
                    AddBuff(a, nb);
                }
        }
        /// <summary>
        /// Lượng máu một nhịp độc nửa giây của Buff b trên a: Dps (đã gồm phần theo lực đánh, tiềm năng, điểm cố định) cộng phần sinh lực tối đa
        /// (DpsHpP; boss nhận Skills.BOSS_HPP phần, bằng 0 nên chỉ người chơi và quái thường mất máu theo phần trăm); Huyết Cổ (NeedBleed) chỉ trừ khi a đang chảy máu, Truy Hồn ấn (MoveOnly) chỉ khi a đang
        /// di chuyển, độc cổ (NoKill) không hạ sinh lực dưới 1
        /// </summary>
        static double DotTick(Actor a, Buff b)
        {
            if (b.NeedBleed == true && !a.Buffs.Exists(x => x.Bleed == true)) return 0;
            if (b.MoveOnly == true && a.State != "move") return 0;
            double v = (b.Dps ?? 0) * 0.5;
            if (Tr(b.DpsHpP)) v += b.DpsHpP.Value * a.St.HpMax * 0.5 * (a.Def?.Boss == true ? Skills.BOSS_HPP : 1);
            if (b.NoKill == true) v = Math.Min(v, a.Hp - 1);
            return v;
        }
        /// <summary>
        /// Nhịp của tăng sức (Vạn Tướng Thần Công): cứ InvEvery giây gắn vô địch InvDur giây (kèm giảm InvMana tiêu hao nội lực) lên người chơi và
        /// đồng đội trong Skills.PULSE_R ô; cứ AuraEvery giây chiêu con Aura đánh mọi kẻ địch trong AuraR ô quanh người
        /// </summary>
        void BuffPulses(Actor p, double dt)
        {
            List<(Buff, bool)> due = null;
            foreach (var b in p.Buffs)
            {
                if (!(b.T > 0)) continue;
                if (b.InvEvery > 0) { b.PulseT = (b.PulseT ?? 0) - dt; if (b.PulseT <= 0) { b.PulseT += b.InvEvery.Value; (due ??= new List<(Buff, bool)>()).Add((b, true)); } }
                if (b.Aura != null && b.AuraEvery > 0) { b.AuraT = (b.AuraT ?? b.AuraEvery.Value) - dt; if (b.AuraT <= 0) { b.AuraT += b.AuraEvery.Value; (due ??= new List<(Buff, bool)>()).Add((b, false)); } }
            }
            if (due == null) return;
            foreach (var (b, inv) in due)
            {
                if (inv)
                {
                    double d = b.InvDur ?? 1;
                    Buff Mk() => new Buff { Id = b.Id + ":vodich", Name = "Vô địch", T = d, Dur = d, Good = true, Inv = true, ManaCost = b.InvMana, Color = b.Color };
                    AddBuff(p, Mk()); foreach (var al in Allies) if (al.Hp > 0 && Dist(al.X, al.Y, p.X, p.Y) <= Skills.PULSE_R) AddBuff(al, Mk());
                    continue;
                }
                var s0 = Skills.SKILL[b.Aura]; if (s0 == null) continue; string own = b.Id; var ss = Skills.At(s0, SkillLv(own)); double r = b.AuraR ?? 3;
                Emit(new FxEvent { Fx = ss.Fx, X = p.X, Y = p.Y, Dir = p.Dir, R = r, Color = b.Color, Skill = own });
                // chiêu con chỉ mang trạng thái (vùng bảo hộ của Kiếm Thủ Không Minh: kẻ địch giảm lực đánh) gắn thẳng, không qua đòn đánh có sàn 1 sát thương
                bool pure = !(ss.Coef > 0) && !Tr(ss.Flat) && !Tr(ss.FlatNpc) && !Tr(ss.HpPct) && ss.AttrK == null && ss.Debuff != null;
                foreach (var m in Mobs.FindAll(m => m.Hp > 0 && Dist(m.X, m.Y, p.X, p.Y) < r + m.R)) { if (pure) PutDebuff(p, m, ss, ss.Debuff, ss.Id, 1); else Hit(p, m, ss.Coef, ss); }
                if (Dead) return;
            }
        }
        /// <summary>
        /// Trận kỳ đeo sau lưng (SkillDef.Flags): đã tung Phụ Kỳ Lệnh và đã lập trận thì cứ Skills.FLAG_EVERY giây gắn tăng sức của chiêu cờ hệ đó
        /// (cấp bằng cấp trận) lên mình và đồng đội trong FlagR ô
        /// </summary>
        void FlagTick(Actor p, double dt)
        {
            if (!flagOn || flagDef == null || flagSkill == null) return;
            flagT -= dt; if (flagT > 0) return; flagT += Skills.FLAG_EVERY;
            var f0 = Skills.SKILL[flagDef.Flags[flagSkill]]; if (f0 == null) return; var fs = Skills.At(f0, Math.Max(1, SkillLv(flagSkill)));
            if (fs.Buff == null) return; double r = flagDef.FlagR ?? Skills.PULSE_R, d = Skills.FLAG_EVERY + 0.5;
            Buff Mk() { var nb = fs.Buff.Clone(); nb.Id = "tranky"; nb.Name = f0.Name; nb.T = d; nb.Dur = d; nb.Good = true; nb.Color = flagDef.Color; BuffAttr(nb, fs, p); return nb; }
            AddBuff(p, Mk()); foreach (var al in Allies) if (al.Hp > 0 && Dist(al.X, al.Y, p.X, p.Y) <= r) AddBuff(al, Mk());
        }
        /// <summary>Trận kỳ đang đeo (id chiêu cờ) cho giao diện; null khi chưa đeo</summary>
        public string FlagWorn => flagOn && flagDef != null && flagSkill != null ? flagDef.Flags[flagSkill] : null;
        enum ModK { AtkP, DefP, Haste, Crit, Dodge, Speed, Dr, HpRegenP, MpRegenP, Acc, MdefP, AccP, Thorns, Pen, HalfDmg, ManaCost, Pdef, Mdef, Dmg, CcStun, CcRoot, CcKnock, CcSlow, PdefR, MdefR, ArmorDec, Burst, PdefP, IgnDodge, PtPen }
        double Mod(Actor a, ModK k)
        {
            double s = 0; var bs = a.Buffs;
            for (int i = 0; i < bs.Count; i++)
            {
                var b = bs[i];
                double? v;
                switch (k)
                {
                    case ModK.AtkP: v = b.AtkP; break;
                    case ModK.DefP: v = b.DefP; break;
                    case ModK.Haste: v = b.Haste; break;
                    case ModK.Crit: v = b.Crit; break;
                    case ModK.Dodge: v = b.Dodge; break;
                    case ModK.Speed: v = b.Speed; break;
                    case ModK.Dr: v = b.Dr; break;
                    case ModK.HpRegenP: v = b.HpRegenP; break;
                    case ModK.Acc: v = b.Acc; break;
                    case ModK.MdefP: v = b.MdefP; break;
                    case ModK.AccP: v = b.AccP; break;
                    case ModK.Thorns: v = b.Thorns; break;
                    case ModK.Pen: v = b.Pen; break;
                    case ModK.HalfDmg: v = b.HalfDmg; break;
                    case ModK.ManaCost: v = b.ManaCost; break;
                    case ModK.Pdef: v = b.Pdef; break;
                    case ModK.Mdef: v = b.Mdef; break;
                    case ModK.Dmg: v = b.Dmg; break;
                    case ModK.CcStun: v = b.CcStun; break;
                    case ModK.CcRoot: v = b.CcRoot; break;
                    case ModK.CcKnock: v = b.CcKnock; break;
                    case ModK.CcSlow: v = b.CcSlow; break;
                    case ModK.PdefR: v = b.PdefR; break;
                    case ModK.MdefR: v = b.MdefR; break;
                    case ModK.ArmorDec: v = b.ArmorDec; break;
                    case ModK.Burst: v = b.Burst; break;
                    case ModK.PdefP: v = b.PdefP; break;
                    case ModK.IgnDodge: v = b.IgnDodge; break;
                    case ModK.PtPen: v = b.PtPen; break;
                    default: v = b.MpRegenP; break;
                }
                s += v ?? 0;
            }
            return s;
        }
        bool HasStun(Actor a) { foreach (var b in a.Buffs) if (b.Stun == true) return true; return false; }
        /// <summary>Định thân đứng yên tại chỗ; lưới nhốt (Buff.Cage) không tính, người trong lưới vẫn đi lại trong vòng</summary>
        bool HasRoot(Actor a) { foreach (var b in a.Buffs) if (b.Root == true && !Tr(b.Cage)) return true; return false; }
        Buff CageOf(Actor a) { foreach (var b in a.Buffs) if (b.Root == true && Tr(b.Cage) && b.T > 0) return b; return null; }
        /// <summary>
        /// Người bị nhốt cố bước ra khỏi lưới: mỗi nhịp đánh (1 giây chia tốc ra đòn) trừ lực đánh của họ vào độ bền lưới; hết độ bền thì lưới
        /// rách, người đó đi tiếp được
        /// </summary>
        void HitCage(Actor a, Buff b, double dt)
        {
            b.CageT = (b.CageT ?? 0) + dt * AtkRate(a); if (b.CageT < 1) return;
            b.CageT -= 1; b.CageHp = (b.CageHp ?? 0) - Math.Max(a.St.Patk, a.St.Matk);
            if (b.CageHp <= 0) { b.Root = false; b.T = 0; Rev++; }
        }
        double SpeedOf(Actor a)
        {
            double slow = 0; foreach (var b in a.Buffs) slow = Math.Max(slow, b.Slow ?? 0);
            // Tốc chạy của ngựa đang cưỡi đã cộng vào phần trăm tốc chạy trong Stats.Speed (Chars.CalcStats, như engine JX2)
            return a.St.Speed * (1 + Mod(a, ModK.Speed)) * (1 - slow);
        }
        /// <summary>
        /// Nhịp trôi hồi đòn của quái: 1 trừ mức giảm tốc ra đòn lớn nhất đang dính (Buff.AtkSlow). Chỉ kéo dài quãng nghỉ giữa hai
        /// đòn, không kéo dài cú vung 0,55 giây: Director phân biệt đặc chiêu boss bằng độ dài cú vung (BOSS_CAST)
        /// </summary>
        double AtkRate(Actor a)
        {
            // AtkSlow âm là tăng tốc ra đòn (Nguyệt Thực Khúc từ cấp 4 làm kẻ địch ra đòn nhanh hơn 50% để mất máu theo CastHurt nhiều hơn)
            double slow = 0, fast = 0; foreach (var b in a.Buffs) { double v = b.AtkSlow ?? 0; if (v > slow) slow = v; else if (v < fast) fast = v; }
            return (1 - Math.Min(0.9, slow)) * (1 - Math.Max(-1, fast));
        }

        Actor MobAlive(double id) { foreach (var m in Mobs) if (m.Id == id && m.Hp > 0) return m; return null; }
        static NpcDef NpcById(string id) => World.Npc(id);
        /// <summary>NPC đang đứng trên map hiện tại (chỉ gặp được NPC của thành mình đang ở); không thì null</summary>
        NpcDef NpcHere(string id) { var n = World.Npc(id); return n != null && n.Map == Map.Def.Id ? n : null; }

        void TickPlayer(double dt)
        {
            var p = Player; var c = C;
            TickBuffs(p, dt); if (Dead) { tails.Clear(); return; }
            if (tails.Count > 0) { TickTails(dt); if (Dead) return; }
            // Hồi khi nghỉ; Thiếu Lâm La Hán Công nhân thêm (restP)
            double rest = CombatT > 6 ? 0.02 * (1 + Pas("vt_lahancong", "restP")) : 0;
            p.Hp = Math.Min(p.St.HpMax, p.Hp + (p.St.HpRegen + p.St.HpMax * (Mod(p, ModK.HpRegenP) + rest)) * dt);
            // Bùa hồi nội lực mỗi giây của chiêu (Mod MpRegenP) nhân hồi phục nội lực nhận được (MpIn); hồi tự nhiên và hồi khi nghỉ thì không
            p.Mp = Math.Min(p.St.MpMax, p.Mp + (p.St.MpRegen + p.St.MpMax * (MpIn(p, Mod(p, ModK.MpRegenP)) + rest)) * dt);
            if (Channel != null)
            {
                if ((Channel.T -= dt) <= 0) { var m = Channel.Map; Enter(m); Log("Đã tới " + World.MAP[m].Name + "."); }
                return;
            }
            // Tăng sức bật tắt (La Hán Trận): trừ nội lực mỗi giây, hết thì tự tắt
            for (int i = 0; i < p.Buffs.Count; i++)
            {
                var tb = p.Buffs[i]; if (!Tr(tb.Drain)) continue;
                p.Mp -= tb.Drain.Value * dt;
                if (p.Mp <= 0) { p.Mp = 0; string off = tb.Name; p.Buffs = p.Buffs.FindAll(x => x != tb); Log(off + " tắt vì hết nội lực.", "info"); Rev++; break; }
            }
            // Khinh công đang bay hoặc đáp đất (Game.Leap.cs): không làm gì khác, dính khống chế giữa không trung vẫn bay hết cú nhảy
            if (Leap != null && LeapStep(p, dt)) return;
            // Cầm khúc ngồi tấu (Game.Song.cs): ngồi xuống rồi tấu từng nhịp, người đứng yên; lệnh khác hay bị khống chế thì dừng khúc
            if (Playing != null && SongTick(p)) return;
            if (HasStun(p)) { Gathering = false; return; }
            if (p.State == "cast")
            {
                if (pend != null && !pend.Fired && pend.RushLeft > 0 && RushStep(p, dt)) { pend.Fired = true; Resolve(pend); }
                if (pend != null && pend.Beats != null)
                {
                    // Đòn nhiều nhịp: mỗi nhịp phát ở mốc của nó, cùng mục tiêu và điểm nhắm
                    var bs = pend.Beats;
                    while (pend != null && pend.Beat < bs.Length && p.StateT >= p.CastDur * bs[pend.Beat].At) { pend.Fired = true; pend.K = bs[pend.Beat].K; pend.Beat++; Resolve(pend); if (Dead) return; }
                }
                else if (pend != null && !pend.Fired && p.StateT >= p.CastDur * (pend.Sd.Impact ?? 0.45)) { pend.Fired = true; Resolve(pend); }
                if (p.StateT < p.CastDur) return;
                // Nhịp còn lại sau động tác chạy tiếp khi người đã tự do (TickTails)
                if (pend != null && (pend.Beats != null ? pend.Beat < pend.Beats.Length && pend.Beats[pend.Beat].At > 1 - 1e-9 : !pend.Fired && (pend.Sd.Impact ?? 0.45) > 1 - 1e-9))
                    tails.Add(new Tail { Q = pend, T = p.StateT, Dur = p.CastDur });
                p.State = "idle"; p.StateT = 0; pend = null;
            }
            if (Gathering && GatherNext()) return;
            if (leapQ != null && LeapQueued()) return;
            if (Queued != null) { var q = Queued; Queued = null; var qr = Cast(q); if (qr == "ok" || qr == "hide") return; }
            if (atQ != null && AtQueued()) return;
            if (trapGo != null && TrapStep(p)) return;
            if (Order != null)
            {
                var t = MobAlive(Order.Target);
                if (t == null) Order = null;
                else
                {
                    var o = Order;
                    var r = Cast(o.Skill, t);
                    if (r == "ok") { sideTo = null; var nx = o.Main ?? BasicId; if (o.Repeat && nx != null) o.Skill = nx; else Order = null; return; }
                    // Vừa tàng hình (bước đầu của Tàn Ảnh Quyết): giữ chiêu này để lần sau hiện ra ra đòn
                    if (r == "hide") { sideTo = null; return; }
                    // Cưỡi ngự kiếm (không ra chiêu, kể cả đòn thường): bỏ lệnh đánh như server từ chối
                    if (r == "ride") { Order = null; return; }
                    // Chiêu sai trạng thái cưỡi (Horse 1 khi cưỡi, Horse 2 khi đi bộ hay ngựa không phải chiến mã Dương Môn) chuyển sang đòn thường
                    if ((r == "cd" || r == "mp" || r == "hp" || r == "silence" || r == "chain" || r == "horse" || r == "foot" || r == "warhorse" || r == "weapon" || r == "pet" || (r == "qi" && o.Skill != BasicId)) && BasicId != null) o.Skill = BasicId;
                    // Võ Tông hết ô giữa lệnh đánh: tự vận tụ khí tới đầy rồi đánh tiếp (bấm lại mục tiêu là thôi vận, đánh bằng ô đang có)
                    else if (r == "qi" && !Gathering) { var gs = GatherSkill; if (gs != null && Cast(gs.Id) == "ok") { Gathering = true; return; } }
                    // Đang múa thì không đánh được (Game.CanCast) nhưng đi được: lệnh đánh thành đi tới mục tiêu cho vùng múa trúng nó
                    if (r == "busy" && Dancing is string dz) { Chase(p, t.X, t.Y, Math.Max(0.8, SkillAt(dz).Radius * 0.6), dt); return; }
                    if (r == "far" && sideTo != null)
                    {
                        // Đang bước sang ô kề bên để đổi góc nhìn (xem dưới): đi hết bước đó rồi mới đuổi tiếp
                        sideT -= dt; if (!Step(p, sideTo.X, sideTo.Y, dt) || Dist(p.X, p.Y, sideTo.X, sideTo.Y) < 0.05 || sideT <= 0) sideTo = null;
                    }
                    else if (r == "far")
                    {
                        double x0 = p.X, y0 = p.Y; Chase(p, t.X, t.Y, CastRange(SkillAt(o.Skill)) * 0.85, dt);
                        // cast đòi tầm nhìn chặt hơn chase: mục tiêu đứng sát mép ô chặn thì chase coi là đã thấy mà cast thì không, hai bên
                        // đứng yên mãi (Đường Môn từng đứng 7 phút ở Huyết Liên Đàn; Nga Mi kẹt ở Cô đảo, Thánh Chiến kẹt khi bước về giữa ô rồi
                        // chase lại kéo ra chỗ cũ). Không nhúc nhích thì bước tới tâm ô của mình hoặc ô trống kề bên: ưu tiên chỗ nhìn thẳng
                        // được tới mục tiêu, rồi chỗ gần mục tiêu nhất; đi chéo không cắt góc ô chặn. Đi hết bước đó (sideTo) rồi mới đuổi tiếp
                        if (p.X == x0 && p.Y == y0) { var nb = SideSpot(p, t.X, t.Y); if (nb != null && Step(p, nb.X, nb.Y, dt)) { sideTo = nb; sideT = 0.8; } }
                    }
                }
            }
            else if (p.Path.Count > 0) Follow(p, dt);
            else if (p.State == "move") { p.State = "idle"; p.StateT = 0; }
            if (NpcGoal != null)
            {
                var n = NpcHere(NpcGoal);
                if (n == null) NpcGoal = null;
                else if (Dist(p.X, p.Y, n.X, n.Y) < 1.9) { p.Path = new List<Pt>(); p.Dir = JsMath.Atan2(n.Y - p.Y, n.X - p.X); NpcGoal = null; Emit(new NpcEvent { Id = n.Id }); }
                else if (p.Path.Count == 0) NpcGoal = null;
            }
        }

        /* ---------------- Di chuyển ---------------- */
        /// <summary>
        /// Chỗ bước sang khi đuổi mà không nhúc nhích (cast đòi tầm nhìn chặt hơn chase, xem lệnh đánh ở trên): tâm ô của mình hoặc ô trống
        /// kề bên, ưu tiên chỗ nhìn thẳng được tới (tx, ty), rồi chỗ gần nhất; đi chéo không cắt góc ô chặn. null nếu không có chỗ nào
        /// </summary>
        Pt SideSpot(Actor a, double tx, double ty)
        {
            double cx = Math.Floor(a.X) + 0.5, cy = Math.Floor(a.Y) + 0.5, bd = 1e9; Pt nb = null;
            if (Blocked(cx, cy)) { var f = PathFind.NearestFree(Map, new Pt(cx, cy)); if (f != null) { cx = f.X; cy = f.Y; } }
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
            {
                double x = cx + i, y = cy + j; if (Blocked(x, y) || (i != 0 && j != 0 && (Blocked(cx + i, cy) || Blocked(cx, cy + j))) || Dist(x, y, a.X, a.Y) < 0.05) continue;
                double dd = Dist(x, y, tx, ty) - (ClearLine(x, y, tx, ty, 0.05) ? 100 : 0); if (dd < bd) { bd = dd; nb = new Pt(x, y); }
            }
            return nb;
        }

        bool Step(Actor a, double tx, double ty, double dt)
        {
            double dx = tx - a.X, dy = ty - a.Y, d = JsMath.Hypot(dx, dy), v = SpeedOf(a) * dt;
            if (HasRoot(a)) return false;
            // lưới nhốt: bước nào đưa ra xa tâm lưới quá bán kính thì không đi, người đó đánh vào lưới
            var cage = CageOf(a);
            if (cage != null)
            {
                double nd = d <= v ? Dist(tx, ty, cage.CageX.Value, cage.CageY.Value) : Dist(a.X + dx / d * v, a.Y + dy / d * v, cage.CageX.Value, cage.CageY.Value);
                if (nd > cage.Cage.Value && nd > Dist(a.X, a.Y, cage.CageX.Value, cage.CageY.Value)) { HitCage(a, cage, dt); return false; }
            }
            if (a == Player) Walked(a);
            if (a.State != "move") { a.State = "move"; a.StateT = 0; }
            if (d > 0.02) a.Dir = JsMath.Atan2(dy, dx);
            if (d <= v) { a.X = tx; a.Y = ty; a.Moved += d; return true; }
            double nx = a.X + dx / d * v, ny = a.Y + dy / d * v;
            // Lỡ đứng trong ô chặn thì cho đi ra, không để kẹt vĩnh viễn
            if (!Blocked(nx, ny) || Blocked(a.X, a.Y)) { a.X = nx; a.Y = ny; a.Moved += v; return true; }
            if (!Blocked(nx, a.Y) && Math.Abs(dx) > 0.05) { a.X = nx; a.Moved += v; return true; }
            if (!Blocked(a.X, ny) && Math.Abs(dy) > 0.05) { a.Y = ny; a.Moved += v; return true; }
            return false;
        }
        /// <summary>
        /// Người chơi bước đi: tăng sức tan khi di chuyển (Buff.MoveDel: miễn dịch Tẩy Tủy Kinh, Độ Nguyên Quyết) mất, vùng bám người của chiêu
        /// dừng khi di chuyển (SkillDef.MoveStop) hết
        /// </summary>
        void Walked(Actor p)
        {
            if (p.Buffs.Count > 0 && p.Buffs.Exists(b => b.MoveDel == true)) { p.Buffs = p.Buffs.FindAll(b => b.MoveDel != true); Rev++; }
            for (int i = 0; i < Zones.Count; i++) { var z = Zones[i]; if (z.Owner == p.Id && Tr(z.Follow) && z.Skill?.MoveStop == true && z.T < z.Dur) z.T = z.Dur; }
        }
        void Follow(Actor a, double dt)
        {
            var t = a.Path[0]; if (!Step(a, t.X, t.Y, dt)) { a.Path = new List<Pt>(); return; }
            if (JsMath.Hypot(t.X - a.X, t.Y - a.Y) < 0.08) a.Path.RemoveAt(0);
        }
        // Bản web truyền thẳng actor làm đích của findPath, nên điểm cuối đường đi là chính actor và chạy theo vị trí sống của nó;
        // ở đây điểm cuối là bản chụp tọa độ lúc tìm đường (tìm lại mỗi 0,7 giây). Chưa khớp từng bit chỗ này.
        void Chase(Actor a, double tx, double ty, double range, double dt)
        {
            double d = Dist(a.X, a.Y, tx, ty); if (d <= range && ClearLine(a.X, a.Y, tx, ty, 0.1)) return;
            if (ClearLine(a.X, a.Y, tx, ty)) { a.Path = new List<Pt>(); Step(a, tx, ty, dt); return; }
            a.Repath = (a.Repath ?? 0) - dt;
            if (a.Repath <= 0 || a.Path.Count == 0) { a.Path = PathFind.FindPath(Map, new Pt(a.X, a.Y), new Pt(tx, ty)); a.Repath = 0.7; }
            if (a.Path.Count > 0) Follow(a, dt);
        }
    }
}
