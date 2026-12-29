// Chân Võ Mật Tịch (真武秘籍) theo JX2, vòng "Chân Võ" của docs/thiet-ke/mat-tich-day-du.md (mục 11). Chỉ dữ liệu và hàm thuần; luật chạy ở
// Sim/Game.ChanVo.cs, chỉ số ở Sim/Chars.ChanVo.cs. Bằng chứng server ở ~/personal/lackiem-scratch-backup/mat-tich/chan-vo.md:
//  - 8 tầng của 22 hệ phái: settings/item/book_appendix.txt bản pak f928bd86 (NeedExp 150–1.000) [Đ], bảng máy đọc book_appendix.tsv;
//  - thăng hoa: script/misc/book_appendix/item_wuzhitianshu.lua, head.lua (g_tItemExchange, g_Route2AppID);
//  - lịch luyện: callback.lua (300 tu vi một điểm, giữ tối đa 5.000, task 3409);
//  - gieo cấp, bảo hiểm, tầng 8: SO2GameSvrD hàm 0xd8fff4, 0xd8fb5c, 0xd90140 (chan-vo.md mục 3.4–3.6);
//  - tách sách: settings/item/equip_recycle.txt nhóm 10; tiệm 3072: equip_shop_goods.txt, equip_shop_exchange.txt.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một tầng Chân Võ của một hệ phái (một dòng item_attribute): mã dòng, magic, mã chiêu (16 bit cao; với state_skill_adjust_2 là chỉ số
    /// bảng chỉnh chiêu của engine), trị 16 bit thấp đã chia 10, khoảng cấp Lo–Hi của cột Rate, điểm lịch luyện mỗi lần gieo (NeedExp), tên
    /// chiêu theo item_attribute; tham số thứ hai (Magic2, Skill2, Low2) khi dòng có hai hiệu ứng
    /// </summary>
    public sealed class CvLayer
    {
        public int Attr; public string Magic; public int Skill, Low, Lo, Hi, Need; public string SkName; public string Magic2; public int Skill2, Low2;
    }
    /// <summary>Bảng tám tầng của một AppendixID (1–22) và hệ phái (Route) của nó</summary>
    public sealed class CvApp { public int Id, Route; public string Name; public CvLayer[] L; }

    public static class ChanVoData
    {
        /// <summary>Số tầng; tầng 1–7 luyện được, tầng 8 tự đặt theo số tầng 1–7 đã tối đa</summary>
        public const int LAYERS = 8, TRAIN = 7;

        /* ---------- Món (khóa c.Mats, không đổi cấu trúc save) ---------- */
        /// <summary>Chân Quyển Tinh Hoa 2/114/117, Quán Thông Quyển 2/114/118, Chân Võ Thủ Ký 2/114/120, Chân Võ Hồn Thạch 2/114/143</summary>
        public const string TINH_HOA = "chan_quyen_tinh_hoa", QUAN_THONG = "quan_thong_quyen", THU_KY = "chan_vo_thu_ky", HON_THACH = "chan_vo_hon_thach";
        public static bool IsGoods(string id) => id == TINH_HOA || id == QUAN_THONG || id == THU_KY || id == HON_THACH;
        /// <summary>Ô đầu của bốn món trong atlas Jx2Goods (Tools/Jx2Gen/gen_goods.py, AT 311–314)</summary>
        public const int FIRST_CELL = 311;
        /// <summary>Tên, loại theo other.txt server, lời dẫn của agent thiết kế (giao-dien/mat-tich.md mục 1.2), công dụng ở UseLine; tranh lớn client \image\item\zwmj\ (Tinh Hoa 武学真传, Quán Thông 无字天书, Thủ Ký 真武手记) và 4级怒涛石 (Hồn Thạch)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [TINH_HOA] = new GoodsLook { Name = "Chân Quyển Tinh Hoa", Kind = "Thần bí", Desc = "Tinh hoa của một cuốn sách quý, lấy ra bằng cách hủy luôn cuốn sách quý đó.", Art = "jx2goods:" + FIRST_CELL, Quality = 3 },
            [QUAN_THONG] = new GoodsLook { Name = "Quán Thông Quyển", Kind = "Thần bí", Desc = "Đọc xong là quán thông tất cả. Trong sách không có chữ nào nên đọc rất nhanh.", Art = "jx2goods:" + (FIRST_CELL + 1), Quality = 4 },
            [THU_KY] = new GoodsLook { Name = "Chân Võ Thủ Ký", Kind = "Thần bí", Desc = "Chép tay trọn bộ Chân Võ. Chép xong thì bản gốc trắng trơn, người chép thì tê tay.", Art = "jx2goods:" + (FIRST_CELL + 2), Quality = 4 },
            [HON_THACH] = new GoodsLook { Name = "Chân Võ Hồn Thạch", Kind = "Thần bí", Desc = "Trong đá có hồn một vị cao thủ. Hồn không dạy gì, chỉ giục ngươi luyện tiếp.", Art = "jx2goods:" + (FIRST_CELL + 3), Quality = 3 },
        };
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id) =>
            id == TINH_HOA ? "Đổi ở Cửa Hàng Chân Võ Tinh Hoa: " + Js.Grp(QT_COST) + " cái một Quán Thông Quyển, " + Js.Grp(TK_COST) + " cái một Chân Võ Thủ Ký. Có được khi tách Chân Quyển cấp 99 ở Trác Thiên Hành (Tương Dương)." :
            id == QUAN_THONG ? "Dùng: thăng hoa Sư Môn Chân Quyển (thường, cao cấp, siêu cấp) cấp 99 đang mang thành Chân Võ Mật Tịch theo hệ phái của ngươi." :
            id == THU_KY ? "Dùng: chép Chân Võ của cuốn đang mang sang Kỷ Yếu lưu phái, tầng của cuốn về 0; Kỷ Yếu chép vào Chân Quyển cấp 99 đã thăng hoa cùng hệ phái (kể cả cao cấp, siêu cấp)." :
            id == HON_THACH ? "Dùng: cộng " + Js.Grp(HON_LL) + " lịch luyện khi lịch luyện chưa đầy " + Js.Grp(LL_MAX) + "." : null;

        /* ---------- Kỷ Yếu 2/114/121–142 (head.lua g_tItemExchange) ---------- */
        public const int KY_FIRST = 121, KY_LAST = 142;
        /// <summary>
        /// Mã Kỷ Yếu của cuốn: theo Chân Quyển thường cùng hệ phái (204–223 → 121–140, 231 → 141, 235 → 142); bản cao cấp, siêu cấp dùng chung
        /// Kỷ Yếu của bản thường, nên Kỷ Yếu mang tiến độ từ cuốn thường sang cuốn cao cấp, siêu cấp. 0 khi cuốn không thăng hoa được
        /// </summary>
        public static int KyOf(BookDef d)
        {
            if (!Ascendable(d)) return 0;
            foreach (var x in Jx2Books.BOOKS)
                if (x.Grp == "chan" && x.Route == d.Route) return x.Id <= 223 ? KY_FIRST + x.Id - 204 : x.Id == 231 ? 141 : x.Id == 235 ? 142 : 0;
            return 0;
        }
        /// <summary>
        /// Tên Kỷ Yếu "Chân Võ-&lt;tên Chân Quyển&gt; Kỷ Yếu" theo cuốn ghép cặp. Server ghi lệch tên 122, 123 (Tiềm Long Túc Diệt, Vô Trần Bồ Đề đổi
        /// chỗ nhau trong head.lua dòng 8–9); game đặt tên theo cuốn ghép thật để khỏi nhầm [Đ]
        /// </summary>
        public static string KyName(int ky)
        {
            int n = ky <= 140 ? 204 + ky - KY_FIRST : ky == 141 ? 231 : ky == 142 ? 235 : 0;
            var d = Jx2Books.Book(n); if (d == null) return "Chân Võ Kỷ Yếu";
            string nm = d.Name.EndsWith(" Chân Quyển", StringComparison.Ordinal) ? d.Name.Substring(0, d.Name.Length - " Chân Quyển".Length) : d.Name;
            return "Chân Võ-" + nm + " Kỷ Yếu";
        }
        /// <summary>Lời dẫn chung của mọi Kỷ Yếu, hiện dưới tên ở tab Kỷ Yếu (giao-dien/mat-tich.md mục 1.2)</summary>
        public const string KY_DESC = "Kỷ yếu nào cũng để kỷ niệm. Riêng cuốn này phải giữ kỹ, công tu luyện nằm cả trong đó.";
        /// <summary>Bản sao Chân Võ (Kỷ Yếu chép cả subdata: tầng, bộ đếm trượt, điểm đang nạp)</summary>
        public static ChanVo Clone(ChanVo v) => new ChanVo { App = v.App, Route = v.Route, L = new List<double>(v.L), F = new List<double>(v.F), Layer = v.Layer, Pts = v.Pts };

        /* ---------- NPC Trác Thiên Hành (Tương Dương, đã đặt ở Data/Jx2Maps.cs) ---------- */
        public const string ROLE = "tracthienhanh", NPC_ID = "jx350_13", NPC_MAP = "jx350", NPC_NAME = "Trác Thiên Hành";
        /// <summary>Lời NPC (giao-dien/mat-tich.md mục 1.1); luật đầy đủ ở BOOK_INTRO_MSG của 卓天行.lua dòng 152–157</summary>
        public const string SAY = "Chân Quyển luyện tới cấp 99 là hết chỗ luyện, còn người luyện thì chưa hết tham. Mang Quán Thông Quyển tới đây, ta chỉ cho cách luyện thêm tám tầng nữa.";

        /* ---------- Số liệu ---------- */
        /// <summary>Tu vi đổi một lịch luyện (POPUR2POPUR2), lịch luyện giữ tối đa (MaxPopur2Count, server 5.000; VNG 6.000) [Đ]</summary>
        public const double LL_RATE = 300, LL_MAX = 5000;
        /// <summary>Chân Võ Hồn Thạch cộng 500 lịch luyện (simple_item.lua), Ngự Các 900 xu (ib.txt)</summary>
        public const double HON_LL = 500, HON_XU = 900;
        /// <summary>Tiệm 3072: 30 Tinh Hoa một Quán Thông Quyển (đổi 32109), 10 Tinh Hoa một Chân Võ Thủ Ký (đổi 32110)</summary>
        public const double QT_COST = 30, TK_COST = 10;
        /// <summary>Tọa thiền luyện Chân Võ: mỗi khung engine (18 khung một giây, TimeUsePerPoint = 0 ở player_setting.ini) nạp 1 lịch luyện</summary>
        public const double FPS = 18;
        /// <summary>Tinh Hoa khi tách (equip_recycle.txt nhóm 10): Chân Quyển 10, cao cấp 20, siêu cấp 30; sách khác 0</summary>
        public static double SplitOf(BookDef d) => d == null ? 0 : d.Grp == "chan" ? 10 : d.Grp == "cao" ? 20 : d.Grp == "sieu" ? 30 : 0;
        /// <summary>Cuốn thăng hoa được (g_tItemExchange): Chân Quyển 204–223, 231, 235 và cao cấp, siêu cấp 30001–30044</summary>
        public static bool Ascendable(BookDef d) => d != null && (d.Grp == "chan" || d.Grp == "cao" || d.Grp == "sieu");

        /// <summary>Hệ phái JX2 (route) của nhánh game: "votong" 4, "daogia" 14, "jxN" là N; không có là 0</summary>
        public static int RouteOf(string branch)
        {
            if (string.IsNullOrEmpty(branch)) return 0;
            if (branch == "votong") return 4; if (branch == "daogia") return 14;
            return branch.StartsWith("jx", StringComparison.Ordinal) && int.TryParse(branch.Substring(2), out var n) ? n : 0;
        }
        public static CvApp App(int id) => id >= 1 && id <= APPS.Length ? APPS[id - 1] : null;
        /// <summary>AppendixID theo hệ phái (g_Route2AppID của head.lua dòng 76–99); null là hệ phái không có Chân Võ</summary>
        public static CvApp AppOfRoute(int route) { foreach (var a in APPS) if (a.Route == route) return a; return null; }

        /// <summary>Hiệu lực một tham số: trunc(trị 16 bit thấp đã chia 10 × cấp / 100) (GS 0xd8e6da)</summary>
        public static double Effect(int low, double lv) => lv <= 0 ? 0 : Math.Truncate(low * lv / 100.0);

        /// <summary>Chân Võ mới ở cấp 0 mọi tầng (AddSubData lúc thăng hoa)</summary>
        public static ChanVo New(CvApp a) => new ChanVo { App = a.Id, Route = a.Route, L = new List<double>(new double[LAYERS]), F = new List<double>(new double[TRAIN]), Layer = 0, Pts = 0 };

        /// <summary>Điểm lịch luyện cho lần gieo tới của tầng n (1–7): NeedExp khi tầng chưa tối đa, 0 khi đã tối đa (GS 0xd8fad4)</summary>
        public static double Need(CvApp a, ChanVo cv, int n) => a == null || n < 1 || n > TRAIN ? 0 : cv.L[n - 1] >= a.L[n - 1].Hi ? 0 : a.L[n - 1].Need;

        /* ---------- Gieo cấp ---------- */
        /// <summary>Bảng trọng số GS 0x151fe80: T[k] = (1 + 2 + … + (k + 1))², k = 0..99</summary>
        static readonly long[] T = MakeT();
        static long[] MakeT() { var t = new long[100]; for (int k = 0; k < 100; k++) { long s = (long)(k + 1) * (k + 2) / 2; t[k] = s * s; } return t; }

        /// <summary>
        /// Gieo một cấp trong [lo, hi] (GS 0xd8fff4): n = hi − lo + 1, q = floor(T[n − 1] / 10000), tổng = q·n + T[n − 1]; rút r trong [1, tổng],
        /// tìm k nhỏ nhất có T[k] + (k + 1)·q ≥ r, ra hi − k. Xác suất ra v tỉ lệ (hi − v + 1)³ + q: lệch mạnh về số thấp
        /// </summary>
        public static int Roll(int lo, int hi, Rng r)
        {
            int n = hi - lo + 1; if (n <= 1) return lo; if (n > 100) n = 100;
            long q = T[n - 1] / 10000, tot = q * n + T[n - 1];
            long x = 1 + (long)Math.Floor(r.Next() * tot); if (x > tot) x = tot;
            for (int k = 0; k < n; k++) if (T[k] + (k + 1) * q >= x) return hi - k;
            return lo;
        }
        /// <summary>Bậc màu của cấp v (GS 0xd9021c): (v − lo) × 3 / (hi − lo) + 1, v = 0 coi như lo; 1 đồng, 2 bạc, 3 vàng, 4 dung nham (tối đa)</summary>
        public static int Grade(int lo, int hi, double v) { int x = v <= 0 ? lo : (int)v; return hi <= lo ? 4 : (x - lo) * 3 / (hi - lo) + 1; }
        public static string GradeName(int g) => g switch { 1 => "Hoàng Đồng", 2 => "Bạch Ngân", 3 => "Hoàng Kim", 4 => "Xích Hồng Dung Nham", _ => "Đá" };
        static readonly int[] PITY = { 3, 23, 74, 0 };
        /// <summary>Số lần trượt liền thì lần đó ép lên cấp hiện tại + 1 (GS 0xd90140): x = 3 × P[bậc màu], ngưỡng = max(2, ceil(3x / (hi − lo)))</summary>
        public static int Pity(int lo, int hi, double cur)
        {
            int g = Grade(lo, hi, cur); int x = 3 * PITY[Math.Max(0, Math.Min(3, g - 1))], d = Math.Max(1, hi - lo);
            return Math.Max(2, (3 * x + d - 1) / d);
        }

        /// <summary>Kết quả một lần gieo: cấp vừa gieo, cấp trước, có lên cấp không, có phải lần bảo hiểm không, cấp tầng 8 mới (0 là không đổi)</summary>
        public struct Gieo { public int Got, Old; public bool Up, Pity; public int L8; }

        /// <summary>
        /// Một lần gieo tầng n (1–7) của cv (GS 0xd8fb5c, 0xd8e884): tầng chưa luyện thì nhận luôn; ra cấp cao hơn thì nhận, bộ đếm trượt về 0;
        /// không cao hơn thì giữ cấp cũ, bộ đếm +1, đủ ngưỡng Pity thì ép lên cấp cũ + 1. Sau đó tầng 8 bằng số tầng 1–7 đã tối đa nếu lớn hơn cấp
        /// đang có. Gọi khi đã đủ điểm (Need &gt; 0)
        /// </summary>
        public static Gieo Feed(CvApp a, ChanVo cv, int n, Rng r)
        {
            var ly = a.L[n - 1]; int i = n - 1, cur = (int)cv.L[i];
            var res = new Gieo { Old = cur, Got = Roll(ly.Lo, ly.Hi, r) };
            if (cur == 0 || res.Got > cur) { cv.L[i] = res.Got; cv.F[i] = 0; res.Up = true; }
            else
            {
                cv.F[i] += 1;
                if (cv.F[i] >= Pity(ly.Lo, ly.Hi, cur)) { cv.L[i] = cur + 1; cv.F[i] = 0; res.Up = true; res.Pity = true; }
            }
            int m = MaxCount(a, cv);
            if (m > cv.L[TRAIN]) { cv.L[TRAIN] = m; res.L8 = m; }
            return res;
        }
        /// <summary>Số tầng 1–7 đã đạt cấp tối đa</summary>
        public static int MaxCount(CvApp a, ChanVo cv) { int m = 0; for (int i = 0; i < TRAIN; i++) if (cv.L[i] >= a.L[i].Hi) m++; return m; }

        /* ---------- Tác dụng ---------- */
        /// <summary>
        /// Magic của tầng 1, 2, 3, 7, 8 → khóa chỉ số của Chars.Pct và số chia (phần trăm ghi dạng phần như ThuongHai.ALIAS): phòng thủ bạo kích
        /// critDef, giảm sát thương bạo kích critDRes, công % patkP, matkP, điểm sát thương dmg, Vô Cụ voCu, bạo kích cộng thêm critD
        /// </summary>
        public static readonly Dictionary<string, (string K, double Div)> STAT = new Dictionary<string, (string, double)>
        {
            ["state_def_critical_point_increase"] = ("critDef", 100), ["state_def_critical_damage_increase"] = ("critDRes", 100),
            ["state_p_attack_percent_add"] = ("patkP", 100), ["state_m_attack_percent_add"] = ("matkP", 100), ["state_damage_point"] = ("dmg", 1),
            ["state_destiny_armor_point_add"] = ("voCu", 1), ["state_critical_damage_increase"] = ("critD", 100),
        };
        /// <summary>Magic chỉnh chiêu của tầng 4–6 có cơ chế trong game (Game.CvMods, nối vào JueMod của yếu quyết)</summary>
        public static bool SkillMagic(string m) => m == "state_attack_add_spec" || m == "state_persist_time_add_spec" || m == "state_skill_cast_interval_dec_spec_1"
            || m == "state_sub1_rate_add_spec" || m == "state_sub2_rate_add_spec";
        /// <summary>Tầng có tác dụng trong game không: tầng chỉ số luôn có; tầng chỉnh chiêu cần chiêu jx&lt;mã&gt; có trong bảng chiêu</summary>
        public static bool Live(CvLayer ly) => STAT.ContainsKey(ly.Magic) || (SkillMagic(ly.Magic) && ly.Skill > 0 && Skills.SKILL["jx" + ly.Skill] != null);
        /// <summary>Tên hiệu ứng state_skill_adjust_2 theo chỉ số bảng chỉnh chiêu (chan-vo.md bảng 1.4)</summary>
        static string AdjName(int idx) => idx == 27 ? "Xuyên Tâm Thích" : idx == 105 ? "Phong Cổ (mất máu mỗi giây)" : idx == 106 ? "Vạn Cổ Thực Thiên (mất máu mỗi giây)" : idx == 107 ? "Thi Độc Thuật (độc vụ)" : "Chiêu hệ phái";
        static string SkName(int id, string fb) => Skills.SKILL["jx" + id]?.Name ?? fb ?? ("chiêu " + id);

        /// <summary>Chữ tác dụng của tầng ly ở cấp lv (lv ≤ 0 thì ghi khoảng theo cấp tối thiểu và tối đa)</summary>
        public static string Text(CvLayer ly, double lv)
        {
            string V(int low) => lv > 0 ? Js.Num(Effect(low, lv)) : Js.Num(Effect(low, ly.Lo)) + "–" + Js.Num(Effect(low, ly.Hi));
            string sk = ly.Skill > 0 ? SkName(ly.Skill, ly.SkName) : null;
            switch (ly.Magic)
            {
                case "state_def_critical_point_increase": return "Phòng thủ bạo kích +" + V(ly.Low) + "%";
                case "state_def_critical_damage_increase": return "Giảm sát thương bạo kích +" + V(ly.Low) + "%";
                case "state_p_attack_percent_add": return "Công kích ngoại công +" + V(ly.Low) + "%";
                case "state_m_attack_percent_add": return "Công kích nội công +" + V(ly.Low) + "%";
                case "state_damage_point": return "Sát thương +" + V(ly.Low) + " điểm";
                case "state_destiny_armor_point_add": return "Vô Cụ +" + V(ly.Low);
                case "state_critical_damage_increase": return "Bạo kích cộng thêm +" + V(ly.Low) + "%";
                case "state_attack_add_spec":
                    return sk + (ly.Magic2 == "state_attack_add_spec" && ly.Skill2 > 0 && ly.Skill2 != ly.Skill ? " và " + SkName(ly.Skill2, null) : "") + " sát thương +" + V(ly.Low) + "%";
                case "state_persist_time_add_spec": return sk + " thời gian duy trì +" + V(ly.Low) + "%";
                case "state_skill_cast_interval_dec_spec_1":
                    {
                        string s(double f) => (Math.Round(f / FPS * 10) / 10).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                        return sk + " giãn cách −" + (lv > 0 ? s(Effect(ly.Low, lv)) : s(Effect(ly.Low, ly.Lo)) + "–" + s(Effect(ly.Low, ly.Hi))) + " giây";
                    }
                case "state_sub1_rate_add_spec": return sk + " tỉ lệ xuất chiêu phụ +" + V(ly.Low) + "%";
                case "state_skill_adjust_2": return AdjName(ly.Skill) + " +" + V(ly.Low) + "%";
            }
            return ly.Magic;
        }

        /// <summary>Tên ngắn của tầng (nhãn dưới ấn ở vòng tám tầng, giao-dien/mat-tich.md mục 3.1): tên chỉ số hay tên chiêu, không kèm trị</summary>
        public static string Label(CvLayer ly)
        {
            switch (ly.Magic)
            {
                case "state_def_critical_point_increase": return "Phòng thủ bạo kích";
                case "state_def_critical_damage_increase": return "Giảm sát thương bạo kích";
                case "state_p_attack_percent_add": return "Công kích ngoại công";
                case "state_m_attack_percent_add": return "Công kích nội công";
                case "state_damage_point": return "Sát thương";
                case "state_destiny_armor_point_add": return "Vô Cụ";
                case "state_critical_damage_increase": return "Bạo kích cộng thêm";
                case "state_skill_adjust_2": { var a = AdjName(ly.Skill); int k = a.IndexOf(" (", StringComparison.Ordinal); return k > 0 ? a.Substring(0, k) : a; }
            }
            return ly.Skill > 0 ? SkName(ly.Skill, ly.SkName) : ly.Magic;
        }

        /* ---------- Bảng tám tầng (book_appendix.txt bản pak, sinh từ book_appendix.tsv) ---------- */
        static CvLayer Ly(int attr, string magic, int skill, int low, int lo, int hi, int need, string sk = null, string m2 = null, int s2 = 0, int l2 = 0) =>
            new CvLayer { Attr = attr, Magic = magic, Skill = skill, Low = low, Lo = lo, Hi = hi, Need = need, SkName = sk, Magic2 = m2, Skill2 = s2, Low2 = l2 };
        public static readonly CvApp[] APPS =
        {
            new CvApp { Id = 1, Route = 2, Name = "Thiếu Lâm tục gia", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14028, "state_attack_add_spec", 28, 100, 10, 30, 500, "Vô Thường côn pháp"),
                Ly(14029, "state_attack_add_spec", 24, 100, 10, 30, 600, "Trảm Ma đao pháp"),
                Ly(14030, "state_attack_add_spec", 31, 100, 1, 20, 700, "Đạt Ma Võ Kinh"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 2, Route = 3, Name = "Thiếu Lâm thiền tăng", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14031, "state_attack_add_spec", 46, 100, 30, 50, 500, "Phục Hổ Khí Công"),
                Ly(14032, "state_attack_add_spec", 52, 100, 10, 30, 600, "Cà Sa Phục Ma thần công"),
                Ly(14033, "state_attack_add_spec", 56, 100, 1, 20, 700, "Đại Lực Kim Cang Chỉ"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 3, Route = 4, Name = "Thiếu Lâm võ tăng", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14034, "state_attack_add_spec", 36, 100, 30, 50, 500, "Ca Diệp Thối"),
                Ly(14035, "state_attack_add_spec", 39, 100, 10, 30, 600, "Văn Thù Xuất Vân Thối"),
                Ly(14036, "state_attack_add_spec", 42, 50, 1, 20, 700, "Vô ảnh Cước"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 4, Route = 6, Name = "Đường Môn", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14037, "state_skill_adjust_2", 27, 100, 30, 50, 500),
                Ly(14038, "state_attack_add_spec", 65, 100, 10, 30, 600, "Truy Tâm Tiễn"),
                Ly(14039, "state_attack_add_spec", 70, 100, 1, 20, 700, "Bạo Vũ Lê Hoa Châm"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 5, Route = 8, Name = "Nga My phật gia", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14088, "state_attack_add_spec", 78, 100, 50, 100, 500, "Ngọc Nữ kiếm pháp"),
                Ly(14089, "state_sub1_rate_add_spec", 85, 100, 1, 10, 600, "Bất Diệt Tâm Pháp", "state_sub2_rate_add_spec", 85, 100),
                Ly(14090, "state_persist_time_add_spec", 81, 200, 15, 35, 700, "Liên Hoa Tâm Kinh"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 6, Route = 9, Name = "Nga My tục gia", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14091, "state_attack_add_spec", 91, 100, 30, 50, 500, "Tùy ý Khúc"),
                Ly(14092, "state_persist_time_add_spec", 95, 200, 30, 50, 600, "Tĩnh Dạ Tư"),
                Ly(14093, "state_attack_add_spec", 101, 100, 1, 20, 700, "Mê Tâm Phiêu Hương Khúc"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 7, Route = 11, Name = "Cái Bang tĩnh y", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14043, "state_attack_add_spec", 334, 100, 30, 50, 500, "Thông Tý Quyền pháp"),
                Ly(14044, "state_attack_add_spec", 107, 100, 30, 50, 600, "Bá Vương Quyền"),
                Ly(14045, "state_attack_add_spec", 112, 100, 1, 20, 700, "Túy Quyền"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 8, Route = 12, Name = "Cái Bang ô y", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14046, "state_attack_add_spec", 116, 100, 30, 50, 500, "Khu Xà Côn Pháp"),
                Ly(14047, "state_persist_time_add_spec", 121, 200, 10, 30, 600, "Bá Vương Tạ Giáp"),
                Ly(14048, "state_attack_add_spec", 123, 100, 1, 20, 700, "Đả Cẩu Bổng Pháp"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 9, Route = 14, Name = "Võ Đang đạo gia", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14049, "state_attack_add_spec", 127, 100, 30, 50, 500, "Lưu Quang Kiếm Pháp"),
                Ly(14050, "state_attack_add_spec", 140, 100, 10, 30, 600, "Thái ất Tam Thanh kiếm"),
                Ly(14051, "state_attack_add_spec", 136, 100, 1, 20, 700, "Tích Dương Kiếm Khí"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 10, Route = 15, Name = "Võ Đang tục gia", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14052, "state_attack_add_spec", 153, 100, 30, 50, 500, "Thiếu Dương quyết"),
                Ly(14053, "state_attack_add_spec", 154, 100, 10, 30, 600, "Thiếu Âm Quyết"),
                Ly(14054, "state_attack_add_spec", 158, 100, 1, 20, 700, "Thượng Thanh Vô Cực Công"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 11, Route = 17, Name = "Dương Gia thương kỵ", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14055, "state_attack_add_spec", 722, 100, 30, 50, 500, "Dương Gia Phá Phong Thương"),
                Ly(14056, "state_attack_add_spec", 724, 100, 10, 30, 600, "Dương Gia Bôn Lang Thương"),
                Ly(14057, "state_attack_add_spec", 731, 100, 1, 20, 700, "Bích Nguyệt Phi Tinh Thương"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 12, Route = 18, Name = "Dương Gia cung kỵ", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14058, "state_attack_add_spec", 737, 100, 30, 50, 500, "Dương Gia Hồi Long Tiễn"),
                Ly(14059, "state_attack_add_spec", 741, 100, 10, 30, 600, "Dương Gia Toái Kim Tiễn"),
                Ly(14060, "state_attack_add_spec", 744, 100, 1, 20, 700, "Lưu Quang Tuyệt ảnh Tiễn"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 13, Route = 20, Name = "Ngũ Độc tà hiệp", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14061, "state_attack_add_spec", 369, 100, 30, 50, 500, "Thi Bộc Đại Pháp"),
                Ly(14062, "state_attack_add_spec", 372, 100, 10, 30, 600, "Vạn Độc Đoạt Mệnh Đao"),
                Ly(14063, "state_skill_adjust_2", 107, 100, 1, 20, 700),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 14, Route = 21, Name = "Ngũ Độc cổ sư", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14064, "state_skill_adjust_2", 105, 100, 30, 50, 500),
                Ly(14065, "state_attack_add_spec", 353, 100, 10, 30, 600, "Cuồng Phong Trảo"),
                Ly(14066, "state_skill_adjust_2", 106, 100, 1, 20, 700),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 15, Route = 23, Name = "Côn Lôn thiên sư", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14067, "state_attack_add_spec", 1020, 100, 30, 50, 500, "Thiên Lôi Phù"),
                Ly(14069, "state_attack_add_spec", 1030, 100, 1, 20, 600, "Vạn Lôi Toái Tinh Phù"),
                Ly(14068, "state_attack_add_spec", 1023, 100, 10, 30, 700, "Cuồng Lôi Phù"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 16, Route = 25, Name = "Minh Giáo thánh chiến", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14070, "state_attack_add_spec", 1056, 100, 30, 50, 500, "Liệt Dượng Trảm"),
                Ly(14071, "state_skill_cast_interval_dec_spec_1", 1061, 900, 1, 10, 600, "Chích Phong Tuyền", "state_none", 0, 50),
                Ly(14072, "state_attack_add_spec", 1062, 100, 1, 20, 700, "Bá Hoàng Đoạn"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 17, Route = 26, Name = "Minh Giáo trận binh", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14073, "state_attack_add_spec", 1118, 100, 30, 50, 500, "Quang Minh Bút Pháp Thường"),
                Ly(14074, "state_skill_cast_interval_dec_spec_1", 1088, 900, 1, 10, 600, "Phong Binh Lệnh", "state_none", 0, 50),
                Ly(14075, "state_attack_add_spec", 1094, 100, 1, 20, 700, "Ngũ Linh Tán Nguyên"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 18, Route = 27, Name = "Minh Giáo huyết nhân", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14026, "state_m_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14076, "state_attack_add_spec", 1132, 100, 30, 50, 500, "Đoạn Cốt Trảo"),
                Ly(14077, "state_persist_time_add_spec", 1139, 200, 30, 50, 600, "Truy Hồn ấn"),
                Ly(14078, "state_attack_add_spec", 1140, 100, 1, 20, 700, "Thí Cảnh Trảo"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 19, Route = 29, Name = "Thúy Yên vũ tiên", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14079, "state_attack_add_spec", 1167, 100, 10, 30, 500, "Linh Miêu Vận"),
                Ly(14080, "state_persist_time_add_spec", 1171, 200, 30, 50, 600, "Thu Nguyệt Phú"),
                Ly(14081, "state_attack_add_spec", 1176, 50, 1, 20, 700, "Mộng Xà"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 20, Route = 30, Name = "Thúy Yên linh nữ", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14082, "state_attack_add_spec", 1219, 100, 30, 50, 500, "Lạc Hoa Quyết", "state_attack_add_spec", 1231, 100),
                Ly(14083, "state_attack_add_spec", 1245, 100, 10, 30, 600, "Bách Điệp Nghênh Hương Quyết (Điêu)"),
                Ly(14084, "state_attack_add_spec", 1247, 100, 1, 20, 700, "Ngọc Long Xuyên Nguyệt Quyết (Điêu)"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 21, Route = 31, Name = "Đường Môn nhậm hiệp", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14025, "state_p_attack_percent_add", 0, 100, 1, 15, 400),
                Ly(14040, "state_attack_add_spec", 1873, 100, 10, 30, 500, "Linh Lung Thích"),
                Ly(14041, "state_persist_time_add_spec", 1881, 200, 30, 50, 600, "Lưu Tinh Cản Nguyệt"),
                Ly(14042, "state_attack_add_spec", 1882, 100, 1, 20, 700, "Yên Vũ Mê Li"),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
            new CvApp { Id = 22, Route = 32, Name = "Côn Lôn kiếm tôn", L = new[] {
                Ly(14094, "state_def_critical_point_increase", 0, 25, 1, 100, 150),
                Ly(14095, "state_def_critical_damage_increase", 0, 50, 1, 100, 150),
                Ly(14027, "state_damage_point", 0, 1000, 5, 20, 400),
                Ly(14085, "state_attack_add_spec", 1886, 100, 30, 50, 500, "Tàn Vân Kiếm Canh", "state_attack_add_spec", 1833, 100),
                Ly(14086, "state_attack_add_spec", 1892, 100, 10, 30, 600, "Bạo Lôi Kiếm Canh", "state_attack_add_spec", 1850, 100),
                Ly(14087, "state_attack_add_spec", 1856, 100, 1, 20, 700, "Hồi Phong Kiếm Canh (Linh Kiếm)", "state_attack_add_spec", 1856, 100),
                Ly(14161, "state_destiny_armor_point_add", 0, 200, 1, 100, 1000),
                Ly(14162, "state_critical_damage_increase", 0, 2000, 1, 7, 100000000) } },
        };
    }
}
