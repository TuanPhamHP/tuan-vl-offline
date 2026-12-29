// Kim Xà: trang bị dưỡng thành JX2 (áo choàng, huy chương, giày), docs/thiet-ke/kim-xa.md, chủ dự án duyệt 24/12/2026 (trang duyệt
// "Duyệt Kim Xà cấp 1"). Bảng món và nhóm dòng ở KimXaData.cs (sinh bởi Tools/Jx2Gen/gen_kimxa.py); tệp này là kiểu dữ liệu, ô, túi
// Ngự Các và cách rút dòng. Bậc 1 tới 7 sao (chủ dự án chốt 26/12/2026 mở rộng từ 1 sao). Cách rút dòng, cấp dưỡng thành, nuôi, tinh luyện dùng
// chung cho mọi món dưỡng thành của server (KimXa.Dt: Kim Xà, trang sức Hào Hiệp, bảng DUONG_THANH; docs/thiet-ke/duong-thanh.md, 29/12/2026).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một món Kim Xà: mã mẫu JX2 (detail_particular), ô, tên, lời dẫn, phòng thủ, độ bền, số sao, cấp yêu cầu, mã bảng dưỡng thành</summary>
    public sealed class KxPiece
    {
        public readonly string Id, Slot, Name, Desc;
        public readonly double PDef, MDef, Dur, Star, Lvl;
        public readonly int Grow, Unlock, Exp;
        public KxPiece(string id, string slot, string name, string desc, double pdef, double mdef, double dur, double star, double lvl, int grow, int unlock, int exp)
        {
            Id = id; Slot = slot; Name = name; Desc = desc; PDef = pdef; MDef = mdef; Dur = dur; Star = star; Lvl = lvl; Grow = grow; Unlock = unlock; Exp = exp;
        }
    }

    /// <summary>Bảng kinh nghiệm dưỡng thành (equip_feed_exp): kinh nghiệm lên từng cấp (LvUp[0] là cấp 1), kinh nghiệm khi làm thức ăn theo cấp, theo cường hóa</summary>
    public sealed class KxExp
    {
        public readonly double[] LvUp, Feed, FeedEnh;
        public KxExp(double[] lvUp, double[] feed, double[] feedEnh) { LvUp = lvUp; Feed = feed; FeedEnh = feedEnh; }
    }

    /// <summary>Một dòng hiện: nhóm rút dòng, cấp dòng tăng Step mỗi LvUp cấp dưỡng thành</summary>
    public readonly struct KxGrow
    {
        public readonly int Group, Step, LvUp;
        public KxGrow(int group, int step, int lvUp) { Group = group; Step = step; LvUp = lvUp; }
    }

    /// <summary>Một dòng ẩn: mở ở cấp dưỡng thành Lv, rút từ nhóm Group</summary>
    public readonly struct KxUnlock
    {
        public readonly int Lv, Group;
        public KxUnlock(int lv, int group) { Lv = lv; Group = group; }
    }

    /// <summary>
    /// Một dòng của nhóm: mã dòng JX2, loại hiệu ứng, trị a, b (trị ở cấp dòng n là a + (n − 1)·b, hiện chia 10), trọng số, nhóm xung đột, hạng, cấp
    /// dòng. Cột cấp dòng ghi khoảng "a;b" (nhóm 73 tới 77 của Nhẫn Hào Hiệp (Phế)) thì Lv là a, LvHi là b, rút đều một cấp khi sinh món [Đ];
    /// còn lại LvHi bằng Lv
    /// </summary>
    /// <remarks>
    /// Vòng V4 (docs/thiet-ke/co-che-lech-29-12.md mục 2.3): cột thêm của hàng item_attribute, chỉ dòng cần mới ghi (Extra). Trig là điều kiện phát
    /// sinh của hiệu ứng 1 (0 khi mặc; 2 hạ địch, lên bản thân; 3 bị đánh trúng, lên bản thân; 5 đánh trúng, lên địch), Trig2, Trig3 của hiệu ứng 2,
    /// 3 (trống thì như hiệu ứng 1); Prob xác suất phần nghìn (0 là bảng để trống), Time thời gian hiệu quả theo khung ở cấp 1 (mọi dòng dưỡng thành
    /// ghi bằng nhau các cấp [Đ]); M2, A2, B2 và M3, A3, B3 là hiệu ứng 2, 3; Ev là mã bảng sự kiện special_state_config (dòng
    /// state_npc_event_2_magic: 16 bit thấp của trị gói chia 10), trị của nó ở hiệu ứng 2 state_none; Desc là lời gốc (/1, /2, /3 là chỗ số)
    /// </remarks>
    public sealed class KxLine
    {
        public readonly int Group, Rate, Conflict, Lv, LvHi;
        public readonly string Id, Magic, Grade;
        public readonly double A, B;
        public readonly int Trig, Trig2, Trig3, Prob, Time, Ev;
        public readonly string M2, M3, Desc;
        public readonly double A2, B2, A3, B3;
        /// <summary>Dòng có cột thêm: phát sinh khác lúc mặc (trừ hồi khi hạ địch), có hiệu ứng thứ hai, hay là dòng sự kiện</summary>
        public readonly bool Extra;
        /// <summary>Bộ đệm của KimXa.Has (0 chưa tính, 1 có tác dụng, 2 không): chỉ đọc bảng tĩnh nên tính một lần, Roll duyệt cả LINES mỗi lần rút</summary>
        internal int HasC;
        public KxLine(int group, string id, string magic, double a, double b, int rate, int conflict, string grade, int lv, int lvHi = 0,
            int trig = 0, int prob = 0, int time = 0, string m2 = null, double a2 = 0, double b2 = 0, int trig2 = -1,
            string m3 = null, double a3 = 0, double b3 = 0, int trig3 = -1, int ev = 0, string desc = null)
        {
            Group = group; Id = id; Magic = magic; A = a; B = b; Rate = rate; Conflict = conflict; Grade = grade; Lv = lv; LvHi = Math.Max(lv, lvHi);
            Trig = trig; Prob = prob; Time = time; M2 = m2; A2 = a2; B2 = b2; Trig2 = trig2 < 0 ? trig : trig2;
            M3 = m3; A3 = a3; B3 = b3; Trig3 = trig3 < 0 ? trig : trig3; Ev = ev; Desc = desc;
            Extra = (trig != 0 && trig != 2) || m2 != null || ev != 0;
        }
        /// <summary>Loại hiệu ứng, điều kiện phát sinh của hiệu ứng i (0, 1, 2); null là dòng không có hiệu ứng đó</summary>
        public string MagicAt(int i) => i == 0 ? Magic : i == 1 ? M2 : i == 2 ? M3 : null;
        public int TrigAt(int i) => i == 0 ? Trig : i == 1 ? Trig2 : Trig3;
        /// <summary>Trị bảng (chưa chia 10) của hiệu ứng i ở cấp dòng n: a + (n − 1)·b</summary>
        public double RawAt(int i, int n) => i == 0 ? A + (n - 1) * B : i == 1 ? A2 + (n - 1) * B2 : A3 + (n - 1) * B3;
    }

    /// <summary>Một dòng equip_evolution: loại (JingLian là tinh luyện), mã món, khóa món hàng vật liệu, số viên, phí đồng JX2</summary>
    public sealed class KxEvo
    {
        public readonly string Type, Piece, Mat;
        public readonly double N, Money;
        public KxEvo(string type, string piece, string mat, double n, double money) { Type = type; Piece = piece; Mat = mat; N = n; Money = money; }
    }

    public static partial class KimXa
    {
        /// <summary>Ba ô Kim Xà, ngoài Items.SLOTS để đồ rơi ngẫu nhiên không sinh ra Kim Xà</summary>
        public static readonly string[] SLOTS = { "cape", "badge", "foot" };
        /// <summary>Túi Kim Xà (vật phẩm 2/1/30544 "Túi Trang Bị Kim Xà Cuồng Vũ" của JX2), bán ở Ngự Các giá BAG_XU xu như VNG lúc ra mắt (trang duyệt KX-6)</summary>
        public const string BAG = "tui_kim_xa";
        public const double BAG_XU = 150;
        /// <summary>Tỉ lệ bậc của Túi Kim Xà theo rương JX2 (particular, trọng số phần trăm): 1, 2, 3 sao 30 mỗi bậc, 3 sao ngũ hành Kim, Mộc, Thủy, Hỏa, Thổ 1 mỗi hệ, Âm 5</summary>
        public static readonly (int P, double W)[] BAG_W = { (1, 30), (2, 30), (3, 30), (4, 1), (5, 1), (6, 1), (7, 1), (8, 1), (9, 5) };
        /// <summary>Cấp yêu cầu từ 100 trở lên là trùng sinh × 100 + cấp như mọi cấp yêu cầu JX2 (590: trùng sinh 5 cấp 90)</summary>
        public static bool LvlOk(double need, double lvl, double rebirth) => need >= 100 ? rebirth * 100 + lvl >= need : lvl >= need;
        public static string LvlWhy(double need) => need >= 100 ? $"Cần trùng sinh {Js.Grp(System.Math.Floor(need / 100))} cấp {Js.Grp(need % 100)}." : "Cần đạt cấp " + Js.Grp(need) + ".";
        /// <summary>Trị số trong bảng item_attribute của dòng dưỡng thành gấp 10 lần số hiện (Sinh lực "2500;200" hiện +250, khớp tooltip VNG)</summary>
        public const double RAW_DIV = 10;

        static Dictionary<string, KxPiece> byId, dtById;
        /// <summary>Món Kim Xà hay trang sức Hào Hiệp theo mã mẫu (ô riêng, cấp yêu cầu theo bảng dưỡng thành); null là không phải</summary>
        public static KxPiece Piece(string t)
        {
            if (t == null) return null;
            if (byId == null) { var d = new Dictionary<string, KxPiece>(); foreach (var p in PIECES) d[p.Id] = p; foreach (var p in HAO_HIEP) d[p.Id] = p; byId = d; }
            return byId.TryGetValue(t, out var x) ? x : null;
        }
        /// <summary>
        /// Món dưỡng thành bất kỳ theo mã mẫu (docs/thiet-ke/duong-thanh.md): Kim Xà, trang sức Hào Hiệp và các món dưỡng thành khác (DUONG_THANH:
        /// Thiên Hạ Vô Song, Linh Đồ, Hào Hiệp, Ẩm Huyết…). Dòng hiện, dòng ẩn, cấp dưỡng thành, nuôi, tinh luyện đi qua bảng này; null là không phải
        /// </summary>
        public static KxPiece Dt(string t)
        {
            if (t == null) return null;
            if (dtById == null)
            {
                var d = new Dictionary<string, KxPiece>();
                foreach (var p in DUONG_THANH) d[p.Id] = p; foreach (var p in PIECES) d[p.Id] = p; foreach (var p in HAO_HIEP) d[p.Id] = p;
                dtById = d;
            }
            return dtById.TryGetValue(t, out var x) ? x : null;
        }
        /// <summary>Món dưỡng thành (Kim Xà, Hào Hiệp hay họ món khác): dòng trong Affix, Hide là dòng dưỡng thành, không phải dòng ngẫu nhiên JX2</summary>
        public static bool IsDt(Item it) => it != null && Dt(it.T) != null;
        /// <summary>Món dưỡng thành là trang sức Hào Hiệp (Hào Hiệp Giới, Bội; docs/thiet-ke/the-luc-ba-phe.md mục 5), không phải Kim Xà</summary>
        public static bool IsHaoHiep(KxPiece p) => p != null && Array.IndexOf(HAO_HIEP, p) >= 0;
        /// <summary>Món dưỡng thành thuộc bảng DUONG_THANH (đồ mặc JX2 thường có thêm dòng dưỡng thành), không phải Kim Xà hay trang sức Hào Hiệp</summary>
        public static bool IsOther(KxPiece p) => p != null && Array.IndexOf(DUONG_THANH, p) >= 0;
        /// <summary>Món là Kim Xà (theo mã mẫu)</summary>
        public static bool Is(Item it) => it != null && Piece(it.T) != null;
        public static bool IsSlot(string s) => Array.IndexOf(SLOTS, s) >= 0;

        /// <summary>
        /// Loại hiệu ứng riêng của Kim Xà quy sang khóa chỉ số của game, xét trước Jx2Attrs.MAGIC (chủ dự án 25/12/2026: điểm tổng lực công
        /// kích ngoại công, nội công tính vào Sát thương). Chỉ áp cho Kim Xà để dòng cùng loại trên đồ thường không đổi. Kéo dài hỗ trợ tấn
        /// công, phòng thủ, tấn công phạm vi theo công thức engine (docs/thiet-ke/thuong-hai-chau.md mục 7); thể lực đi qua Jx2Attrs.MAGIC chung. Tăng
        /// sát thương bạo kích (dòng hiện của trang sức Hào Hiệp) là Sát thương chí mạng phần trăm như ThuongHai.MAGIC
        /// </summary>
        static readonly Dictionary<string, (string K, double M)> ALIAS = new Dictionary<string, (string, double)>
        {
            ["state_p_attack_point_add"] = ("dmg", 1), ["state_m_attack_point_add"] = ("dmg", 1),
            ["state_critical_damage_increase"] = ("critD", 1),
            ["state_attack_buff_time"] = ("atkBuffT", 1), ["state_defence_buff_time"] = ("defBuffT", 1), ["state_spatter"] = ("spatter", 1),
        };
        static bool KeyOf(string magic, out string key, out double m)
        {
            if (magic != null && ALIAS.TryGetValue(magic, out var a)) { key = a.K; m = a.M; return true; }
            return Jx2Attrs.MagicKey(magic, out key, out m);
        }

        /* ---------- Dòng kích hoạt (vòng V4, docs/thiet-ke/co-che-lech-29-12.md mục 2.3) ---------- */
        /// <summary>Hiệu ứng phát sinh khi hạ địch (điều kiện 2) mà lõi đã tính: hồi sinh lực, nội lực (Stats.KillHp, KillMp), như Jx2Attrs</summary>
        static readonly HashSet<string> ON_KILL = new HashSet<string> { "state_add_life_immd", "state_add_neili_immd" };
        /// <summary>Tiền tố khóa của dòng tự tăng khi bị đánh trúng (điều kiện 3, lên bản thân): không cộng vào chỉ số, chỉ kích qua Game.CharProcs</summary>
        public const string HURT_K = "procs_";
        /// <summary>
        /// Hiệu ứng khi bị đánh trúng, lên bản thân (điều kiện 3; 13473, 613, 14586) sang khóa: tăng né tránh theo điểm (Buff.DodgePt, như Tứ Linh),
        /// tăng tốc chạy theo phần trăm (Buff.Speed)
        /// </summary>
        static readonly Dictionary<string, string> HURT = new Dictionary<string, string>
        {
            ["state_dodge_point_increase"] = HURT_K + "dodge", ["state_move_speed_percent_add"] = HURT_K + "speed",
        };
        /// <summary>Tiền tố khóa của dòng sự kiện (state_npc_event_2_magic) mà game nối được: "proc_ev" + mã bảng sự kiện</summary>
        public const string EV_K = "proc_ev";
        /// <summary>
        /// Mã bảng sự kiện settings/skill/special_state_config.txt (mục 2.1) mà game có cơ chế, theo hàng của server [S]: kiểu Game.ApplyProc, trị cố định
        /// (hút sinh lực, nội lực thì trị theo dòng), số giây hiệu lực (Time khung / 18), giãn cách (imme_effect_interval khung / 18). Mọi mã là
        /// attack_2_magic (đánh trúng, lên địch). Hút (55, 57, 66–68) có Enhance 2: trị lấy theo dòng (state_none / 10), luôn kích; khống chế, làm
        /// chậm (58–64) có Enhance 4: xác suất lấy theo dòng ("/2% tỉ lệ", state_none / 10 phần trăm [Đ]); tê liệt, ngủ, loạn tính là choáng như
        /// Jx2Attrs.PROC; chậm đòn 59 bỏ phần giảm tốc thi triển đi kèm (game chỉ có Buff.AtkSlow) [Đ]; mỗi chiêu một lần
        /// (imme_effect_times_per_skill) không làm [Đ]. Mã chưa có cơ chế không ở đây nên dòng không được rút: 56 hút thể lực (actor khác người chơi
        /// không có thể lực), 65 miễn tiêu hao theo số lần (state_cost_free 3), 77 không có trong bảng của server (trang sức Hào Hiệp 14096, 14097) [Đ]
        /// </summary>
        static readonly Dictionary<int, (string Kind, double V, double Dur, double Cd)> EVENTS = new Dictionary<int, (string, double, double, double)>
        {
            [55] = ("lifesuck", 0, 0, 2), [57] = ("manasuck", 0, 0, 2),
            [58] = ("slow", 0.3, 3, 0), [59] = ("atkslow", 0.3, 3, 0), [60] = ("root", 3, 3, 0),
            [61] = ("stun", 3, 3, 0), [62] = ("stun", 3, 3, 0), [63] = ("stun", 3, 3, 0), [64] = ("stun", 3, 3, 0),
            [66] = ("lifesuck", 0, 0, 1), [67] = ("lifesuck", 0, 0, 1), [68] = ("lifesuck", 0, 0, 1),
        };
        static bool Suck(string kind) => kind == "lifesuck" || kind == "manasuck";
        /// <summary>Mã bảng sự kiện ev có cơ chế trong game</summary>
        public static bool EventLive(int ev) => EVENTS.ContainsKey(ev);

        /// <summary>
        /// Khóa của hiệu ứng i (0, 1, 2) của dòng l theo điều kiện phát sinh (mục 2.3 b): khi mặc qua ALIAS rồi Jx2Attrs.MagicKey; hạ địch chỉ loại
        /// ON_KILL; đánh trúng lên địch là "proc_" + Jx2Attrs.ProcKind (cùng kiểu, cùng lớp phòng với dòng đồ cùng magic), thời gian 0 thì không có tác
        /// dụng như server (13252, 13254); bị đánh trúng lên bản thân theo HURT; dòng sự kiện là EV_K + mã khi mã có cơ chế (chỉ hiệu ứng 1). False là
        /// game chưa có
        /// </summary>
        static bool KeyOf(KxLine l, int i, out string key, out double m)
        {
            key = null; m = 1;
            string mg = l?.MagicAt(i); if (mg == null) return false;
            if (l.Ev != 0) { if (i != 0 || !EVENTS.ContainsKey(l.Ev)) return false; key = EV_K + l.Ev; return true; }
            switch (l.TrigAt(i))
            {
                case 0: return KeyOf(mg, out key, out m);
                case 2: return ON_KILL.Contains(mg) && KeyOf(mg, out key, out m);
                case 5: { var kind = Jx2Attrs.ProcKind(mg); if (kind == null || l.Time <= 0) return false; key = "proc_" + kind; return true; }
                case 3: return l.Time > 0 && HURT.TryGetValue(mg, out key);
                default: return false;
            }
        }
        /// <summary>Dòng l cộng vào chỉ số khi mặc (Chars.CalcStats): phát sinh khi mặc hay hồi khi hạ địch, không phải dòng sự kiện</summary>
        public static bool Worn(KxLine l) => l == null || (l.Ev == 0 && (l.Trig == 0 || l.Trig == 2));
        /// <summary>
        /// Hiệu ứng thứ i (1, 2) khi mặc của dòng l ở cấp dòng n (dòng "Nội ngoại phòng +x%", "Công kích +x%" ra cả ngoại lẫn nội; trước V4 chỉ hiệu ứng
        /// 1 có tác dụng): khóa và trị như Effect. False khi dòng không có hiệu ứng đó, game chưa có, phát sinh khác lúc mặc, hay cùng khóa với một hiệu
        /// ứng trước của dòng ("Nội ngoại công +x": điểm công ngoại và nội cùng vào Sát thương, tính một lần [Đ]). Không cấp phát (CalcStats gọi)
        /// </summary>
        public static bool WornAt(KxLine l, int i, int n, out string key, out double v)
        {
            key = null; v = 0;
            if (l == null || i <= 0 || i > 2 || l.Ev != 0 || l.MagicAt(i) == null) return false;
            int t = l.TrigAt(i); if (t != 0 && t != 2) return false;
            if (!KeyOf(l, i, out key, out var m) || !Jx2Attrs.CURVE.TryGetValue(key, out var d)) return false;
            for (int j = 0; j < i; j++) if (KeyOf(l, j, out var kj, out _) && kj == key) return false;
            v = l.RawAt(i, n) / RAW_DIV * m;
            v = d.Pct ? Math.Round(v / 100, 4) : Js.Round(v);
            return true;
        }
        /// <summary>
        /// Trị của hiệu ứng kích hoạt i của dòng l ở cấp dòng n, theo đơn vị của kiểu (mục 2.3 c): giảm phòng phần trăm, giảm tỉ lệ phòng là trị / 10 /
        /// 100 (phần); giảm điểm phòng trị / 10 (điểm); độc sát, cổ độc trị / 10 điểm (Buff mẫu như châu, không qua kiểu poison của ApplyProc tính theo
        /// phần công [Đ, giống châu]); choáng, định thân là số giây; tăng né khi bị đánh trị / 10 điểm, tốc chạy trị / 10 / 100; dòng sự kiện là trị
        /// state_none / 10 (sinh lực, nội lực hút, hay phần trăm xác suất)
        /// </summary>
        static double ProcV(KxLine l, int i, int n)
        {
            if (l.Ev != 0) return Math.Round(l.RawAt(1, n) / RAW_DIV, 2);
            string mg = l.MagicAt(i); double raw = l.RawAt(i, n);
            if (l.TrigAt(i) == 3) return HURT.TryGetValue(mg, out var hk) && hk == HURT_K + "speed" ? Math.Round(raw / RAW_DIV / 100, 4) : Js.Round(raw / RAW_DIV);
            var kind = Jx2Attrs.ProcKind(mg);
            if (kind == "poison") return Math.Round(raw / RAW_DIV, 2);
            if (kind == "stun" || kind == "root") return Math.Round(l.Time / 18.0, 2);
            return Jx2Attrs.CURVE.TryGetValue("proc_" + kind, out var d) && d.Pct ? Math.Round(raw / RAW_DIV / 100, 4) : Math.Round(raw / RAW_DIV, 2);
        }
        /// <summary>Dòng l có tác dụng trong game (bỏ qua trọng số): hiệu ứng 1 giải được khóa, dòng khi mặc thì khóa phải có trong Jx2Attrs.CURVE</summary>
        static bool Has(KxLine l)
        {
            if (l.HasC == 0)
            {
                // Dòng khi mặc, hồi khi hạ địch: khóa phải có trong CURVE như trước V4; dòng kích hoạt, dòng sự kiện thì giải được khóa là đủ
                bool ok = KeyOf(l, 0, out var key, out _) && (!Worn(l) || Jx2Attrs.CURVE.ContainsKey(key));
                l.HasC = ok ? 1 : 2;
            }
            return l.HasC == 1;
        }

        /// <summary>
        /// Dòng kích hoạt của món dưỡng thành it (Game.CharProcs gọi thay Jx2Attrs.AddProcs với món này, nên dòng có hàng trong attrs.tsv như 251, 444,
        /// 13320 không tính hai lần): dòng hiện và dòng ẩn đã mở. Mỗi hiệu ứng điều kiện 5 ra một ProcLine "hit" lên địch, điều kiện 3 ra "hurt" lên
        /// bản thân, dòng sự kiện ra theo EVENTS; Id "kx:" + mã dòng + ":" + số thứ tự hiệu ứng, nên mỗi dòng một hiệu ứng riêng, không cộng dồn nhiều
        /// món như châu [Đ]. Kiểu, trị lấy theo dòng và cấp dòng chứ không theo khóa lưu, nên món cũ đã rút 13473 (lưu khóa dodgeR) tự thành dòng
        /// kích hoạt khi bị đánh. Dòng không thuộc bảng dưỡng thành đi đường dòng đồ (Jx2Attrs.AddProc)
        /// </summary>
        public static void Procs(Item it, List<ProcLine> list)
        {
            if (it == null) return;
            if (it.Affix != null) for (int i = 0; i < it.Affix.Count; i++) AddProcs(it.Affix[i], list);
            if (it.Hide != null) for (int i = 0; i < it.Hide.Count; i++) if (Unlocked(it, i)) AddProcs(it.Hide[i], list);
        }
        static void AddProcs(Affix f, List<ProcLine> list)
        {
            if (f == null) return;
            var l = LineOf(f.J); if (l == null) { Jx2Attrs.AddProc(f, list); return; }
            if (!l.Extra) return;
            int n = (int)(f.L ?? 1);
            double chance = l.Prob > 0 ? Math.Min(1, l.Prob / 1000.0) : 1, dur = l.Time / 18.0;
            if (l.Ev != 0)
            {
                if (!EVENTS.TryGetValue(l.Ev, out var e)) return;
                double x = ProcV(l, 0, n); bool suck = Suck(e.Kind);
                list.Add(new ProcLine { Kind = e.Kind, Id = "kx:" + l.Id + ":ev", V = suck ? x : e.V, Chance = suck ? 1 : Math.Min(1, x / 100), Dur = e.Dur, Cd = e.Cd });
                return;
            }
            for (int i = 0; i < 3; i++)
            {
                int t = l.TrigAt(i); if ((t != 5 && t != 3) || !KeyOf(l, i, out var key, out _)) continue;
                double v = ProcV(l, i, n); string id = "kx:" + l.Id + ":" + i;
                if (t == 3)
                {
                    var b = new Buff { Good = true, Color = "#7fc8ff" };
                    if (key == HURT_K + "speed") { b.Name = "Tốc chạy"; b.Speed = v; } else { b.Name = "Né tránh"; b.DodgePt = v; }
                    list.Add(new ProcLine { Id = id, On = "hurt", Self = true, Chance = chance, Dur = dur, Buff = b });
                    continue;
                }
                string kind = key.Substring(5);
                if (kind == "poison")
                {
                    // Cổ độc phát mỗi 3 giây và không gây tử vong như độc cổ của chiêu (jx2skill.py: Dps chia 3, Buff.NoKill) [Đ: cùng magic cùng đường]
                    bool gu = l.MagicAt(i) == "state_gu_poison_damage";
                    var b = new Buff { Good = false, Name = gu ? "Cổ độc" : "Độc sát", Dps = gu ? Math.Round(v / 3, 2) : v, Tick = 0.5, Color = "#7ad35a" };
                    if (gu) b.NoKill = true;
                    list.Add(new ProcLine { Id = id, Chance = chance, Dur = dur, Buff = b });
                    continue;
                }
                list.Add(new ProcLine { Kind = kind, Id = id, V = v, Chance = chance, Dur = dur });
            }
        }

        /// <summary>
        /// Chữ của một dòng dưỡng thành (thẻ đồ, nhật ký mở dòng ẩn, tinh luyện): dòng có lời gốc (Desc) in lời server, /1, /2, /3 thay bằng trị bảng
        /// chia 10; dòng kích hoạt ghi thêm xác suất (khi dưới 100%) và giây hiệu lực như dòng đồ (Jx2Attrs.RowText); dòng hút có giãn cách thì ghi
        /// giãn cách; dòng game chưa có cơ chế ghi "(chưa có tác dụng)". Dòng không có lời gốc in như dòng đồ (Jx2Attrs.Lines)
        /// </summary>
        public static string LineText(Affix a)
        {
            var l = LineOf(a?.J);
            if (l?.Desc == null) return a == null ? "" : Jx2Attrs.Lines(new[] { a })[0];
            int n = (int)(a.L ?? 1); string s = l.Desc;
            for (int i = 0; i < 3; i++)
            {
                string ph = "/" + (i + 1); int at = s.IndexOf(ph, StringComparison.Ordinal); if (at < 0) continue;
                string v = Num(l.RawAt(i, n) / RAW_DIV);
                if (at > 0 && char.IsLetter(s[at - 1])) v = " " + v;
                s = s.Substring(0, at) + v + s.Substring(at + ph.Length);
            }
            bool live = Has(l);
            if (live && l.Ev == 0 && (l.Trig == 5 || l.Trig == 3))
            {
                var parts = new List<string>();
                if (l.Prob > 0 && l.Prob < 1000) parts.Add("xác suất " + Num(l.Prob / 10.0) + "%");
                if (l.Time > 0) parts.Add(Num(Math.Round(l.Time / 18.0, 1)) + " giây");
                if (parts.Count > 0) s += " (" + string.Join(", ", parts) + ")";
            }
            else if (live && l.Ev != 0 && EVENTS.TryGetValue(l.Ev, out var e) && e.Cd > 0 && s.IndexOf("giây", StringComparison.Ordinal) < 0)
                s += " (giãn cách " + Num(e.Cd) + " giây)";
            if (!live) s += " (chưa có tác dụng)";
            return s;
        }
        /// <summary>Chữ của các dòng dưỡng thành trong danh sách (LineText từng dòng)</summary>
        public static List<string> LineTexts(IList<Affix> list)
        {
            var r = new List<string>(); if (list == null) return r;
            foreach (var a in list) r.Add(LineText(a));
            return r;
        }
        /// <summary>Số hiện cho người chơi: số nguyên có dấu chấm hàng nghìn, số lẻ một chữ số sau dấu phẩy</summary>
        static string Num(double v) => Math.Floor(v) == v ? Js.Grp(v) : Js.Fixed(v, 1).Replace('.', ',').Replace(",0", "");

        /// <summary>Cấp dòng của dòng hiện thứ i ở cấp dưỡng thành feed: tăng Step mỗi LvUp cấp (equip_feed_grow)</summary>
        public static int GrowLv(KxGrow g, double feed) => 1 + (int)Math.Floor(Math.Max(0, feed - 1) / Math.Max(1, g.LvUp)) * g.Step;
        /// <summary>
        /// Cấp dòng hiện của dòng l: cấp dòng trong nhóm (AttrLv) cộng phần tăng theo dưỡng thành. Dòng hiện Kim Xà đều có AttrLv 1 nên bằng
        /// GrowLv; dòng hiện trang sức Hào Hiệp có AttrLv 3 tới 11 theo trọng số và GrowStep 0 (equip_feed_grow 41, attr_group 99, 100)
        /// </summary>
        public static int GrowLv(KxLine l, KxGrow g, double feed) => (l?.Lv ?? 1) - 1 + GrowLv(g, feed);
        /// <summary>Cấp dòng của dòng l lúc rút: Lv, hay một cấp đều trong khoảng Lv tới LvHi khi cột cấp ghi khoảng (không tốn RNG khi không có khoảng)</summary>
        static int RollLv(KxLine l, Rng rng) => l == null ? 1 : l.LvHi > l.Lv ? l.Lv + (int)rng.Int(0, l.LvHi - l.Lv) : l.Lv;

        /// <summary>
        /// Hiệu ứng của dòng l ở cấp dòng n theo khóa chỉ số của game (ALIAS rồi Jx2Attrs.MagicKey): trị (a + (n − 1)·b) / 10 nhân hệ số của loại
        /// hiệu ứng, khóa phần trăm chia thêm 100. Loại hiệu ứng game chưa có thì null (dòng đó không được rút, trang duyệt KX-5). Dòng kích hoạt,
        /// dòng sự kiện (vòng V4) ra khóa theo điều kiện phát sinh (KeyOf: "proc_" + kiểu, HURT_K, EV_K), trị theo đơn vị của kiểu (ProcV); khóa
        /// này chỉ đánh dấu dòng, chỉ số không cộng nó (Chars.CalcStats bỏ dòng có Worn false) và Procs dựng hiệu ứng lại theo dòng
        /// </summary>
        public static Affix Effect(KxLine l, int n)
        {
            if (l == null || !KeyOf(l, 0, out var key, out var m)) return null;
            if (!Worn(l)) return new Affix { K = key, V = ProcV(l, 0, n), J = l.Id, L = n };
            if (!Jx2Attrs.CURVE.TryGetValue(key, out var d)) return null;
            double v = (l.A + (n - 1) * l.B) / RAW_DIV * m;
            v = d.Pct ? Math.Round(v / 100, 4) : Js.Round(v);
            return new Affix { K = key, V = v, J = l.Id, L = n };
        }
        /// <summary>
        /// Dòng có tác dụng trong game (được rút). Từ V4 gồm cả dòng kích hoạt khi đánh trúng (độc sát, cổ độc, giảm phòng, giảm điểm phòng), khi bị
        /// đánh (né, tốc chạy) và dòng sự kiện có cơ chế (EVENTS); dòng điều kiện 5 thời gian 0 và mã sự kiện chưa có cơ chế vẫn không được rút
        /// </summary>
        public static bool Live(KxLine l) => l.Rate > 0 && Has(l);

        /// <summary>Rút một dòng của nhóm theo trọng số, bỏ dòng game chưa có và dòng trùng nhóm xung đột với các dòng đã rút</summary>
        public static KxLine Roll(int group, Rng rng, HashSet<int> taken)
        {
            double sum = 0;
            foreach (var l in LINES) if (l.Group == group && Live(l) && !taken.Contains(l.Conflict)) sum += l.Rate;
            if (!(sum > 0)) return null;
            double x = rng.Next() * sum; KxLine pick = null;
            foreach (var l in LINES)
            {
                if (l.Group != group || !Live(l) || taken.Contains(l.Conflict)) continue;
                pick = l; x -= l.Rate; if (x < 0) break;
            }
            if (pick != null) taken.Add(pick.Conflict);
            return pick;
        }

        static Dictionary<string, KxLine> lineById;
        /// <summary>Dòng JX2 (mã dòng) của một hiệu ứng trên món: dòng đầu tiên cùng mã trong LINES (bảng tra dựng một lần, CalcStats gọi mỗi dòng)</summary>
        public static KxLine LineOf(string id)
        {
            if (id == null) return null;
            if (lineById == null) { var d = new Dictionary<string, KxLine>(); foreach (var l in LINES) if (!d.ContainsKey(l.Id)) d[l.Id] = l; lineById = d; }
            return lineById.TryGetValue(id, out var x) ? x : null;
        }
        /// <summary>
        /// Dòng JX2 mã id trong các nhóm mà món p dùng (bảng phát triển, mở khóa): cùng mã dòng có thể nằm ở nhiều nhóm với nhóm xung đột khác
        /// nhau; không thấy thì dòng đầu tiên cùng mã (LineOf)
        /// </summary>
        public static KxLine LineOf(KxPiece p, string id)
        {
            if (id == null) return null;
            if (p != null)
                foreach (var l in LINES)
                {
                    if (l.Id != id) continue;
                    if (GROW.TryGetValue(p.Grow, out var gs)) foreach (var g in gs) if (g.Group == l.Group) return l;
                    if (UNLOCK.TryGetValue(p.Unlock, out var us)) foreach (var u in us) if (u.Group == l.Group) return l;
                }
            return LineOf(id);
        }

        /// <summary>
        /// Món Kim Xà p mới (cấp dưỡng thành 1): phòng thủ, độ bền theo bảng; dòng hiện theo bảng phát triển, dòng ẩn theo bảng mở khóa
        /// rút ngay khi sinh (chưa có tác dụng tới khi mở, như tooltip VNG). Một nhóm xung đột chỉ ra một lần trên cả bốn dòng
        /// </summary>
        public static Item Make(KxPiece p, double id, Rng rng)
        {
            var it = new Item
            {
                Id = id, Slot = p.Slot, T = p.Id, Lvl = p.Lvl, Q = 1, Name = p.Name, Affix = new List<Affix>(), Hide = new List<Affix>(),
                Dur = p.Dur, DurMax = p.Dur, PDef = p.PDef, MDef = p.MDef,
            };
            RollLines(it, p, rng);
            return it;
        }
        /// <summary>
        /// Rút dòng dưỡng thành cho món it theo món p (cấp dưỡng thành 1), thay Affix và Hide: dòng hiện theo bảng phát triển (cấp dòng của nhóm cộng
        /// phần tăng theo dưỡng thành), dòng ẩn theo bảng mở khóa (rút ngay, mở khi đủ cấp). Một nhóm xung đột chỉ ra một lần trên mọi dòng của món.
        /// Kim Xà (Make), trang sức Hào Hiệp và món dưỡng thành khác (Items.Fit, Backfill) dùng chung
        /// </summary>
        public static void RollLines(Item it, KxPiece p, Rng rng)
        {
            it.Affix = new List<Affix>(); it.Hide = new List<Affix>();
            var taken = new HashSet<int>();
            if (GROW.TryGetValue(p.Grow, out var gs))
                foreach (var g in gs) { var l = Roll(g.Group, rng, taken); var a = Effect(l, RollLv(l, rng) - 1 + GrowLv(g, 1)); if (a != null) it.Affix.Add(a); }
            if (UNLOCK.TryGetValue(p.Unlock, out var us))
                foreach (var u in us) { var l = Roll(u.Group, rng, taken); var a = Effect(l, RollLv(l, rng)); if (a != null) it.Hide.Add(a); }
        }
        /// <summary>RNG riêng của một món dưỡng thành sinh qua mẫu JX2 (Items.Fit, Backfill): gieo theo id món như dòng ngẫu nhiên của đồ JX2</summary>
        public static Rng ItemRng(Item it) => new Rng(it.Id * 7907 + 211);
        /// <summary>
        /// Rút bù dòng dưỡng thành một lần cho món cũ (docs/thiet-ke/duong-thanh.md mục 4): món của bảng DUONG_THANH mà chưa có Hide (null; món sinh
        /// sau đợt này luôn có Hide, có khi rỗng) thì rút dòng như món mới bằng RNG riêng theo id món, bỏ dòng ngẫu nhiên cũ (server không có dòng đó
        /// trên món dưỡng thành) [Đ]; cấp dưỡng thành, cường hóa, đá quý, khóa giữ nguyên. Kim Xà, trang sức Hào Hiệp không đụng. Trả true khi đã rút
        /// </summary>
        public static bool Backfill(Item it)
        {
            if (it == null || it.Hide != null) return false;
            var p = Dt(it.T); if (!IsOther(p)) return false;
            RollLines(it, p, ItemRng(it));
            return true;
        }

        /* ---------- Dưỡng thành (vòng 2) ---------- */
        /// <summary>
        /// Thức ăn Thiết Tinh cấp 1, 2, 3 (VanKiemTrungCards.TT1, VanSuc.THIET_TINH_2, VanKiemTrungCards.TT3): bảng kinh nghiệm 5, 6, 7 ("Thực phẩm
        /// 1, 2, 3 sao" của equip_feed_exp) cho 200, 400, 1.000 kinh nghiệm mỗi viên
        /// </summary>
        public static readonly (string Id, int Exp)[] FOODS = { ("thiet_tinh_cap_1", 5), ("thiet_tinh_cap_2", 6), ("thiet_tinh_cap_3", 7) };
        public static double FoodExp(string goods) { foreach (var f in FOODS) if (f.Id == goods && EXP.TryGetValue(f.Exp, out var e) && e.Feed.Length > 0) return e.Feed[0]; return 0; }
        /// <summary>Cấp dưỡng thành của món (1 khi chưa nuôi) và cấp tối đa theo bảng kinh nghiệm của bậc</summary>
        public static double FeedLv(Item it) => it?.Fl ?? 1;
        /// <summary>
        /// Cấp tối đa: 1 cộng số cấp kế có kinh nghiệm lên cấp dương liền nhau. Ô trống sau cấp cuối của bảng Kim Xà và ô 0 của bảng "Không kinh
        /// nghiệm" (equip_feed_exp 12, trang sức Hào Hiệp) đều đọc ra 0 như engine, nên món đó dừng ở cấp 1 [Đ, docs/thiet-ke/the-luc-ba-phe.md mục 5]
        /// </summary>
        public static double MaxLv(KxPiece p)
        {
            if (p == null || !EXP.TryGetValue(p.Exp, out var e)) return 1;
            int n = 1; while (n < e.LvUp.Length && e.LvUp[n] > 0) n++;
            return n;
        }
        /// <summary>Kinh nghiệm cần để lên cấp kế từ cấp lv; 0 khi đã tối đa</summary>
        public static double NeedExp(KxPiece p, double lv) => p != null && EXP.TryGetValue(p.Exp, out var e) && lv < e.LvUp.Length ? e.LvUp[(int)lv] : 0;
        /// <summary>Kinh nghiệm món it cho khi làm thức ăn: theo cấp dưỡng thành của nó, cộng theo cường hóa (equip_feed_exp FeedExpLv, FeedExpEnhance)</summary>
        public static double ItemFoodExp(Item it)
        {
            var p = Dt(it?.T); if (p == null || !EXP.TryGetValue(p.Exp, out var e) || e.Feed.Length == 0) return 0;
            int lv = (int)Math.Min(e.Feed.Length, Math.Max(1, FeedLv(it))); double v = e.Feed[lv - 1];
            int pl = (int)Math.Max(0, it.Plus); if (pl > 0 && pl <= e.FeedEnh.Length) v += e.FeedEnh[pl - 1];
            return v;
        }
        /// <summary>Phí nuôi (đồng JX2): kinh nghiệm nhận × hệ số theo số sao của món được nuôi (FEED_FEE)</summary>
        public static double FeedFee(KxPiece p, double exp) => exp * (p != null && p.Star >= 1 && p.Star < FEED_FEE.Length ? FEED_FEE[(int)p.Star] : 1);
        /// <summary>Dòng ẩn thứ i của món đã mở chưa (cấp dưỡng thành từ cấp mở trở lên)</summary>
        public static bool Unlocked(Item it, int i) { double lv = UnlockLv(it, i); return lv > 0 && FeedLv(it) >= lv; }
        /// <summary>Tính lại trị các dòng hiện theo cấp dưỡng thành (cấp dòng theo bảng phát triển), giữ dòng JX2 đã rút</summary>
        public static void Regrow(Item it)
        {
            var p = Dt(it?.T); if (p == null || it.Affix == null || !GROW.TryGetValue(p.Grow, out var gs)) return;
            for (int i = 0; i < it.Affix.Count && i < gs.Length; i++)
            {
                // Dòng không tăng theo dưỡng thành (GrowStep 0, trang sức Hào Hiệp) giữ nguyên cấp đã rút
                if (gs[i].Step <= 0) continue;
                var a = Effect(LineOf(it.Affix[i].J), GrowLv(gs[i], FeedLv(it))); if (a != null) it.Affix[i] = a;
            }
        }

        /// <summary>Cấp dưỡng thành mở dòng ẩn thứ i của món (bảng mở khóa); 0 khi không có</summary>
        public static double UnlockLv(Item it, int i)
        {
            var p = Dt(it?.T); if (p == null || !UNLOCK.TryGetValue(p.Unlock, out var us) || i < 0 || i >= us.Length) return 0;
            return us[i].Lv;
        }

        /* ---------- Tinh luyện, mở khoáng, Băng Tinh Thạch (vòng 3) ---------- */
        /// <summary>Tinh luyện của món (EVO): vật liệu, số viên, phí đồng JX2; null khi món không có</summary>
        public static KxEvo Refine(KxPiece p)
        {
            if (p == null) return null;
            foreach (var e in EVO) if (e.Piece == p.Id) return e;
            return null;
        }
        /// <summary>
        /// Tinh luyện (equip_feed_npc.lua, khung EquipEvolution 3 của client; tin VNG 6366, 6505): rút lại mọi dòng ẩn trong một lần, cấp dòng
        /// theo dòng vừa rút như lúc sinh món. Dòng hiện, cấp dưỡng thành, cường hóa giữ nguyên; nhóm xung đột của dòng hiện không ra lại. Rút
        /// cả dòng chưa mở [Đ: ảnh VNG chỉ có món cấp tối đa]. Trả danh sách dòng mới, chưa gán vào món
        /// </summary>
        public static List<Affix> RollHide(Item it, Rng rng)
        {
            var p = Dt(it?.T); var res = new List<Affix>();
            if (p == null || !UNLOCK.TryGetValue(p.Unlock, out var us)) return res;
            var taken = new HashSet<int>();
            // Món dưỡng thành khác tra dòng trong đúng nhóm của món (mã dòng của chúng có cả ở nhóm Kim Xà với nhóm xung đột khác); Kim Xà, Hào
            // Hiệp giữ cách tra cũ để kết quả tinh luyện không đổi
            bool own = IsOther(p);
            if (it.Affix != null) foreach (var a in it.Affix) { var l = own ? LineOf(p, a.J) : LineOf(a.J); if (l != null) taken.Add(l.Conflict); }
            foreach (var u in us) { var l = Roll(u.Group, rng, taken); var a = Effect(l, RollLv(l, rng)); if (a != null) res.Add(a); }
            return res;
        }
        /// <summary>
        /// Khoáng (item_xixinshi_park.lua, item_lianlutie_park.lua): khoáng, dụng cụ mở, bốn cấp đá ra theo ORE_W. Một khoáng cộng một dụng cụ ra
        /// một viên, không khóa như server
        /// </summary>
        public static readonly (string Ore, string Tool, string[] Out)[] ORES =
        {
            (MonPhoBan.KHOANG_TTT, MonPhoBan.BI_NGAN_TOAN, new[] { MonPhoBan.Ttt(1), MonPhoBan.Ttt(2), MonPhoBan.Ttt(3), MonPhoBan.Ttt(4) }),
            (MonPhoBan.KHOANG_LLT, MonPhoBan.BI_NGAN_CHUY, new[] { MonPhoBan.Llt(1), MonPhoBan.Llt(2), MonPhoBan.Llt(3), MonPhoBan.Llt(4) }),
        };
        /// <summary>Trọng số cấp 1, 2, 3, 4 của đá ra khi mở khoáng (gf_SumRandBase 50, 30, 15, 5)</summary>
        public static readonly double[] ORE_W = { 50, 30, 15, 5 };
        public static int OreOf(string id) { for (int i = 0; i < ORES.Length; i++) if (ORES[i].Ore == id) return i; return -1; }
        /// <summary>Đá ra với số ngẫu nhiên r trong [0, 1)</summary>
        public static string OreRoll(int ore, double r)
        {
            double sum = 0; foreach (var w in ORE_W) sum += w;
            double x = r * sum; var outs = ORES[ore].Out;
            for (int i = 0; i < outs.Length; i++) { if (x < ORE_W[i]) return outs[i]; x -= ORE_W[i]; }
            return outs[outs.Length - 1];
        }
        /// <summary>
        /// Ghép bằng Băng Tinh Thạch (bingjingshi.lua): 4 viên cấp dưới cộng số Băng Tinh Thạch ra 1 viên cấp trên, chắc chắn, không tốn tiền,
        /// món ra khóa; chỉ tới cấp 4
        /// </summary>
        public static readonly (string Out, string In, double InN, double Bang)[] COMBINE =
        {
            (MonPhoBan.Ttt(2), MonPhoBan.Ttt(1), 4, 1), (MonPhoBan.Llt(2), MonPhoBan.Llt(1), 4, 2),
            (MonPhoBan.Ttt(3), MonPhoBan.Ttt(2), 4, 1), (MonPhoBan.Llt(3), MonPhoBan.Llt(2), 4, 2),
            (MonPhoBan.Ttt(4), MonPhoBan.Ttt(3), 4, 3), (MonPhoBan.Llt(4), MonPhoBan.Llt(3), 4, 3),
        };
        /// <summary>
        /// Bí Ngân Toản, Bí Ngân Chùy đổi bằng Huân chương anh hùng (cửa hàng 3029, equip_shop_exchange 30220, 30221: 4 Huân chương mỗi món), game
        /// đổi ở Ngũ Hành Tôn Giả [Đ: server mở cửa hàng khi dùng Huân chương]
        /// </summary>
        public static readonly (string Id, double Hc)[] HC_TOOLS = { (MonPhoBan.BI_NGAN_TOAN, 4), (MonPhoBan.BI_NGAN_CHUY, 4) };
        /* ---------- Cường hóa (vòng 4) ---------- */
        /// <summary>
        /// Bảng cường hóa Kim Xà (enhance/cape_enhance.txt, badge_enhance.txt, foot_enhance.txt giống nhau; engine xếp detail 152, 153, 154 vào ba
        /// bảng này): lên +k cộng phòng ngoại, nội Def (giống Items.ENH_ARMOR 15 cấp đầu nên chỉ cần tăng it.Plus), tỉ lệ thành công Odd (%,
        /// rand(100) &lt; Odd), mỗi lần một viên Mat, phí NeedFee × (cấp hiện tại + 1) đồng JX2. Tối đa +15
        /// </summary>
        public static readonly (double Def, double Odd, string Mat, double Fee)[] ENH =
        {
            (2, 100, MonPhoBan.MANH_TT, 80), (3, 70, MonPhoBan.MANH_TT, 80), (3, 60, MonPhoBan.MANH_TT, 80), (6, 50, MonPhoBan.MANH_TT, 80),
            (8, 40, WeaponKf.THIEN_THACH, 80), (12, 30, WeaponKf.THIEN_THACH, 80), (16, 30, WeaponKf.THIEN_THACH, 80),
            (5, 30, TrangBiBoCt.TTTT, 100), (5, 70, TrangBiBoCt.TTTT, 100), (5, 20, TrangBiBoCt.TTTT, 100), (4, 20, TrangBiBoCt.TTTT, 100),
            (4, 20, TrangBiBoCt.TTTT, 100), (4, 10, TrangBiBoCt.TTTT, 100), (3, 5, TrangBiBoCt.TTTT, 100), (3, 1, TrangBiBoCt.TTTT, 100),
        };
        public static int EnhMax => ENH.Length;
        /// <summary>
        /// Hệ số L của công thức phí engine (NeedFee × (cấp + 1) × L, nhân thêm L khi L &gt; 3): cột "Đánh giá đẳng cấp" của Kim Xà ghi "1;8" tới
        /// "1;12", đọc như số nguyên ra 1 [Đ]
        /// </summary>
        public const double ENH_L = 1;
        /// <summary>Phí lên cấp kế tiếp từ cấp plus, đồng JX2</summary>
        public static double EnhFee(double plus) => plus < 0 || plus >= ENH.Length ? 0 : ENH[(int)plus].Fee * (plus + 1) * ENH_L * (ENH_L > 3 ? ENH_L : 1);
        /// <summary>Cờ định hồn (Item.Dh): Định Hồn Thiên Thạch Thần Thạch 2/1/1067 giữ +7 (DING7), Đại Định Hồn 2/1/1113 giữ +10 (DING10)</summary>
        public const double DH7 = 1, DH10 = 2;
        public static bool HasDh(Item it, double f) => it?.Dh != null && ((int)it.Dh.Value & (int)f) != 0;
        /// <summary>Cấp sau khi cường hóa thất bại từ cấp plus (engine 0x8510d9): về +10 nếu đã định hồn +10 và đang từ +10, về +7 nếu định hồn +7 và từ +7, còn lại về +0</summary>
        public static double EnhFailTo(Item it, double plus) => HasDh(it, DH10) && plus >= 10 ? 10 : HasDh(it, DH7) && plus >= 7 ? 7 : 0;

        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine) của nguyên liệu vòng 3; null khi không phải</summary>
        public static string UseLine(string id)
        {
            int l = MonPhoBan.LltLv(id), t = MonPhoBan.TttLv(id), o = OreOf(id);
            if (l > 0) return $"Tinh luyện trang bị dưỡng thành {Js.Grp(l)} sao ở Ngũ Hành Tôn Giả (Thành Đô): rút lại mọi thuộc tính mở khóa, xem rồi giữ mới hay giữ cũ.";
            if (t > 0) return "Trùng luyện trang bị dưỡng thành đang tạm đóng (theo server); ghép lên cấp cao bằng Băng Tinh Thạch ở Ngũ Hành Tôn Giả.";
            if (o >= 0) return $"Dùng (cần 1 {ItemLooks.Goods(ORES[o].Tool)?.Name}): ra 1 viên cấp 1, 2, 3, 4 theo tỉ lệ 50, 30, 15, 5%, không khóa.";
            foreach (var h in HC_TOOLS) if (h.Id == id) return $"Tự dùng khi mở khoáng. Đổi ở Ngũ Hành Tôn Giả, mỗi món {Js.Grp(h.Hc)} Huân chương anh hùng.";
            if (id == MonPhoBan.BANG_TINH) return "Ở Ngũ Hành Tôn Giả: ghép 4 viên Luyện Lô Thiết, Tẩy Tâm Thạch cấp dưới thành 1 viên cấp trên (tới cấp 4), món ra khóa.";
            // Vòng 4: cường hóa Kim Xà ở Thợ rèn Lưu
            if (id == MonPhoBan.MANH_TT) return "Cường hóa trang bị dưỡng thành lên +1 tới +4 ở Thợ rèn Lưu (Tương Dương), mỗi lần 1 mảnh.";
            if (id == MonPhoBan.HOP_MANH_TT) return $"Dùng: nhận {Js.Grp(MonPhoBan.HOP_MANH_N)} Mảnh Thiên thạch.";
            if (id == MonPhoBan.BAO_MANH_TT) return $"Dùng: nhận {Js.Grp(MonPhoBan.BAO_MANH_N)} Mảnh Thiên thạch.";
            if (id == MonPhoBan.DAI_DINH_HON) return "Định hồn trang bị ở Thợ rèn, trang bị dưỡng thành thì ở Thợ rèn Lưu: cường hóa từ +10 trở lên thất bại thì về +10 thay vì về +0.";
            if (id == TrangBiBoCt.DINH_HON) return "Định hồn trang bị ở Thợ rèn, trang bị dưỡng thành thì ở Thợ rèn Lưu: cường hóa từ +7 trở lên thất bại thì về +7 thay vì về +0.";
            return null;
        }
    }
}
