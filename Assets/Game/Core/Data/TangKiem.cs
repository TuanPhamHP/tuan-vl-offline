// Tàng Kiếm Sơn Trang (藏剑山庄) theo script server JX2 (báo cáo phó bản 22/12/2026; chủ dự án chốt làm từ ải 1). Điểm quái từng ải ở
// TangKiemGen.cs (sinh từ cangjian_spawner.txt); luật chạy ở Sim/Game.Dungeon.cs. Đội 5 người trở lên, 5 hệ phái, cấp 50, mỗi ải 30 phút.
// Đã mở ải 1 Sơn Môn, 2 Đại Viện, 3 Hậu Hoa Viên; 7 lượt mỗi ngày, từ lượt 2 tốn Anh Hùng Thiếp.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class TangKiem
    {
        /// <summary>Vai NPC Sứ giả Tàng Kiếm (5 thành, Tools/Jx2Gen/jx2link.py) và lời giới thiệu</summary>
        public const string ROLE = "tangkiem", NAME = "Tàng Kiếm Sơn Trang";
        public const string NPC_SAY = "Tàng Kiếm Sơn Trang bảy ải, ải nào cũng có cao thủ canh. Đội từ năm người, đủ năm hệ phái, ai cũng đủ cấp của mức 30, 40, 50 hay 60. Trang có tên Tàng Kiếm mà ai vào cũng thấy kiếm chĩa ra.";
        /// <summary>Điều kiện vào (TKH GS_EnterCheck): tối thiểu số người, số hệ phái khác nhau (không tính Tân Thủ)</summary>
        public const int MIN_PARTY = 5, MIN_SECTS = 5;
        /// <summary>
        /// Các mức (chủ dự án chốt 22/12/2026): đội chọn ở Sứ giả, ai cũng phải đủ cấp của mức; quái, boss đúng cấp mức (mẫu "Gia đinh30",
        /// "Gia đinh40"… của JX2), thưởng tính theo cấp mức. Người cấp cao vào mức thấp được. 7 lượt mỗi ngày dùng chung cho mọi mức
        /// </summary>
        public static readonly double[] TIERS = { 30, 40, 50, 60 };
        public const double MIN_LVL = 30;
        /// <summary>Mức mặc định khi chat không nói mức: cấp người chơi làm tròn xuống chục, kẹp trong các mức</summary>
        public static double DefaultTier(double lvl) => System.Math.Max(TIERS[0], System.Math.Min(TIERS[TIERS.Length - 1], System.Math.Floor(lvl / 10) * 10));
        public static bool IsTier(double t) => System.Array.IndexOf(TIERS, t) >= 0;
        /// <summary>Tên mức hiển thị</summary>
        public static string TierName(double t) => "Tàng Kiếm " + (int)t;
        /// <summary>Một chu kỳ timer 14 giây; mỗi ải 128 chu kỳ (khoảng 30 phút), hết giờ là cả đội về thành</summary>
        public const double CYCLE = 14, STAGE_CYCLES = 128;
        /// <summary>Qua ải xong: chờ chừng này giây để chọn sang ải kế hay về thành, hết giờ thì về thành; ải cuối đang mở chỉ chờ DONE_WAIT</summary>
        public const double NEXT_WAIT = 90, DONE_WAIT = 45;
        /// <summary>Ải cuối đang làm (Tử Trúc Lâm, Kiếm Chủng chưa mở)</summary>
        public const int LAST_STAGE = 5;
        /// <summary>Mỗi ngày (GMT+7) vào được chừng này lượt; FREE_DAILY lượt đầu miễn phí, sau đó mỗi lượt nộp một Anh Hùng Thiếp (TKH GS_RECORD_CHANCE)</summary>
        public const int DAILY_MAX = 7;
        /// <summary>Lượt miễn phí mỗi ngày, không cần Anh Hùng Thiếp (chủ dự án 27/12/2026 nâng từ 1 lên 3)</summary>
        public const int FREE_DAILY = 3;

        /* ---------- Rơi đồ (chủ dự án chốt 27/12/2026) ---------- */
        /// <summary>
        /// Quái và boss trong Tàng Kiếm không rơi đồ thường, tiền, thuốc, tinh thiết, linh thạch khóa (Game.KillMob bỏ qua). Quái thường MOB_ITEM_P,
        /// tinh anh ELITE_ITEM_P rơi một món: thần binh (phẩm TB_Q, ô ngẫu nhiên) hay một món bộ Tàng Kiếm theo lưu phái, mỗi bên một nửa khi lưu phái
        /// có bộ. Boss ải chắc chắn một món như vậy, boss từ ải BOSS_HK_STAGE BOSS_HK_P một món Tàng Kiếm vàng (chủ dự án 28/12/2026: 5% từ ải 3, trước
        /// là 2% mọi ải; trùm ải 5 vẫn quay thêm bảng HK_DROP), và linh thạch thường theo ải (STAGE_LST) một lần khi hạ
        /// </summary>
        public const double MOB_ITEM_P = 0.02, ELITE_ITEM_P = 0.10, BOSS_HK_P = 0.05, TB_Q = 4, TB_SET_P = 0.5;
        public const int BOSS_HK_STAGE = 3;
        /// <summary>Linh thạch thường khi hạ boss ải 1..5: 1, 3, 5, 7, 7</summary>
        public static readonly Dictionary<int, double> STAGE_LST = new Dictionary<int, double> { [1] = 1, [2] = 3, [3] = 5, [4] = 7, [5] = 7 };
        /// <summary>Một món Tàng Kiếm vàng theo trọng số mức 80 của HK_DROP, không xét mức và cấp (r trong [0, 1))</summary>
        public static string HkAny(double r)
        {
            double s = 0; foreach (var d in HK_DROP) s += d.P80;
            double acc = 0; foreach (var d in HK_DROP) { acc += d.P80 / s; if (r < acc) return d.Tpl; }
            return HK_DROP[HK_DROP.Length - 1].Tpl;
        }
        /// <summary>Tàng Kiếm Anh Hùng Thiếp: món ở c.Mats (bán ở Ngự Các, Shops.cs)</summary>
        public const string TICKET = "anh_hung_thiep";
        /// <summary>Tên ải</summary>
        public static readonly Dictionary<int, string> STAGE_NAME = new Dictionary<int, string> { [1] = "Sơn Môn", [2] = "Đại Viện", [3] = "Hậu Hoa Viên", [4] = "Liên Hoàn Sào", [5] = "Tàng Kiếm Các", [8] = "Tử Trúc Lâm", [9] = "Kiếm Chủng" };
        /// <summary>Ải 1: giết đủ chừng này Gia đinh thì Tổng quản ngoại viện xuất hiện</summary>
        public const int ST1_KILLS = 25;
        /// <summary>Gia đinh phẫn nộ: khi số Chó canh đã giết bằng một số ngẫu nhiên ANGRY_LO..ANGRY_HI, ANGRY_P gọi ra một con (máu, công gấp 6)</summary>
        public const int ANGRY_LO = 5, ANGRY_HI = 10; public const double ANGRY_P = 0.2;
        /// <summary>Tổng quản phẫn nộ: sau khi boss ra, giết thêm BOSS_RAGE_KILLS quái thì BOSS_RAGE_P boss được máu, công gấp 3</summary>
        public const int BOSS_RAGE_KILLS = 120; public const double BOSS_RAGE_P = 0.75;
        /// <summary>
        /// Chiêu của Tổng quản ngoại viện (BOSSINI): mỗi 100 khung (18 khung mỗi giây) hỗn loạn diện rộng; mỗi 5% máu từ 95% xuống 5% đánh lui
        /// diện rộng. Hỗn loạn quy về choáng CHAOS_DUR giây [ước lượng]; bán kính, quãng lùi [ước lượng]
        /// </summary>
        public const double CHAOS_EVERY = 100 / 18.0, CHAOS_R = 4, CHAOS_DUR = 2, KNOCK_R = 4, KNOCK = 2.4;
        /// <summary>
        /// Thưởng qua ải: kinh nghiệm bằng chừng này lần kinh nghiệm một quái cùng cấp [quy đổi; JX2 ải 1 15.000, ải 2 và 3 20.000 ở cấp 50, nên
        /// ải 2, 3 gấp 4/3 ải 1]
        /// </summary>
        public static readonly Dictionary<int, double> STAGE_XP = new Dictionary<int, double> { [1] = 60, [2] = 80, [3] = 80, [4] = 120, [5] = 160 };
        /// <summary>Đồ quý của boss (tBOSS_GOOD_DROP): tỉ lệ rơi theo cấp quái 50..70, 80, 90</summary>
        public static double BossGoodP(double lvl) => lvl >= 90 ? 0.016 : lvl >= 80 ? 0.012 : 0.01;
        /// <summary>Ô của đồ quý từng ải: Tổng Quản khố (quần), Tổng Quản Ngoại trang (áo), Tiểu Thư Giới Chỉ (nhẫn), Trang Chủ mão (mũ), Trưởng Lão Chỉ Hoàn (nhẫn)</summary>
        public static readonly Dictionary<int, string> BOSS_GOOD_SLOT = new Dictionary<int, string> { [1] = "pants", [2] = "armor", [3] = "ring", [4] = "helm", [5] = "ring" };
        /// <summary>
        /// Tàng Kiếm vàng (bộ Hoàng Kim cấp 80) của trùm (tBOSS_GOOD_DROP mức 80, 90): Trưởng lão Tàng Kiếm Các (ải 5) Kim ấn, Kỳ Thạch mỗi món
        /// 0,4% (mức 90 0,5%); Cửu Tuyệt Kiếm Ma (ải 7) Tử Kim mão 0,6%, Kim Lũ Thường 1%, Ô kim phục 0,6%, Bảo Châu 0,15%. Ải 7 chưa mở nên phần
        /// của Cửu Tuyệt Kiếm Ma dồn về trùm ải 5 [Đ]. Server tra mức theo cấp thấp nhất của đội (phải từ 80); mức của game chỉ tới 60, nên đòi
        /// mức cao nhất và người chơi từ cấp HK_LVL [Đ]. Quay một lần như server, trúng tối đa một món, phẩm vàng HK_Q, dáng theo giới (mẫu dáng
        /// 2, 4 chưa có). Chủ dự án 26/12/2026 tăng tỉ lệ rơi: mọi tỉ lệ nhân HK_MUL
        /// </summary>
        public const int HK_STAGE = 5;
        public const double HK_LVL = 80, HK_MUL = 5, HK_Q = 4;
        /// <summary>Mẫu (dáng nam, nữ đổi đuôi _95 thành _97), tỉ lệ ở mức 80, mức 90 trước khi nhân HK_MUL</summary>
        public static readonly (string Tpl, double P80, double P90)[] HK_DROP =
        {
            ("102_40", 0.004, 0.005), ("102_39", 0.004, 0.005),                                        // Kim ấn, Kỳ Thạch (Trưởng lão)
            ("103_95", 0.006, 0.006), ("100_95", 0.01, 0.01), ("101_95", 0.006, 0.006), ("102_38", 0.0015, 0.0015), // Tử Kim mão, Kim Lũ Thường, Ô kim phục, Bảo Châu (Cửu Tuyệt Kiếm Ma)
        };
        /// <summary>Mẫu đúng giới: mão, áo, hạ y dáng nữ là _97; trang sức dùng chung</summary>
        public static string HkTpl(string tpl, string gender) => gender == "nu" && tpl.EndsWith("_95") ? tpl.Substring(0, tpl.Length - 2) + "97" : tpl;
        /// <summary>Tổng tỉ lệ trúng một món Tàng Kiếm vàng ở cấp lvl (đã nhân HK_MUL); dưới HK_LVL là 0</summary>
        public static double HkTotal(double lvl) { double s = 0; foreach (var d in HK_DROP) s += HkP(d, lvl); return s; }
        static double HkP((string Tpl, double P80, double P90) d, double lvl) => lvl < HK_LVL ? 0 : (lvl >= 90 ? d.P90 : d.P80) * HK_MUL;
        /// <summary>Món trúng với số ngẫu nhiên r trong [0, 1) ở cấp lvl (mẫu dáng nam), không trúng thì null</summary>
        public static string HkRoll(double r, double lvl)
        {
            double acc = 0;
            foreach (var d in HK_DROP) { acc += HkP(d, lvl); if (r < acc) return d.Tpl; }
            return null;
        }
        /// <summary>Lượt này có quay Tàng Kiếm vàng không: trùm ải HK_STAGE, mức cao nhất, người chơi từ cấp HK_LVL</summary>
        public static bool HkOn(int stage, double tier, double lvl) => stage == HK_STAGE && tier >= TIERS[TIERS.Length - 1] && lvl >= HK_LVL;
        /// <summary>
        /// Phẩm của món bộ Tàng Kiếm theo lưu phái rơi ở Tàng Kiếm (trước là Rương tinh chế khi hạ boss, GT_Drop; từ 27/12/2026 là một nửa phần rơi của
        /// Game.TkLootItem) [bảng cangjian_gears.txt không có trong dữ liệu offline]
        /// </summary>
        public const double RUONG_Q = 2;

        /* ---------- Đồ Tàng Kiếm đúng mẫu server (research/tang-kiem/do-tang-kiem.md) ---------- */
        /// <summary>
        /// Đồ quý của boss đúng mẫu server (tGOOD_DROP_ITEM, bộ tím cấp 70): Tổng Quản khố (ải 1), Tổng Quản Ngoại trang (ải 2), Tiểu Thư Giới Chỉ
        /// (ải 3), Trang Chủ mão (ải 4), Trưởng Lão Chỉ Hoàn (ải 5), tỉ lệ BossGoodP theo cấp người chơi. Server chỉ phát khi cấp thấp nhất của đội
        /// từ 70; mức của game chỉ tới 60 nên đòi mức cao nhất và người chơi từ cấp GOOD_LVL [Đ]; ngoài điều kiện đó vẫn là món ngẫu nhiên phẩm 3
        /// theo ô như trước [Đ]. Mão, áo, hạ y dáng nữ đổi đuôi _91 thành _93
        /// </summary>
        public const double GOOD_LVL = 70, GOOD_Q = 3;
        public static readonly Dictionary<int, string> BOSS_GOOD_TPL = new Dictionary<int, string> { [1] = "101_91", [2] = "100_91", [3] = "102_36", [4] = "103_91", [5] = "102_37" };
        public static bool GoodOn(double tier, double lvl) => tier >= TIERS[TIERS.Length - 1] && lvl >= GOOD_LVL;
        public static string GoodTpl(int stage, string gender) { var t = BOSS_GOOD_TPL[stage]; return gender == "nu" && t.EndsWith("_91") ? t.Substring(0, t.Length - 2) + "93" : t; }

        /// <summary>
        /// Rương tinh chế ra bộ Tàng Kiếm theo lưu phái (GT_Drop, mở rương SG:1203-1304): từ mức RUONG_5X_TIER một món bộ 5x của lưu phái người
        /// chơi, ô ngẫu nhiên trong mão, áo, hạ y, Bội, vũ khí; mức cao nhất và người chơi từ cấp RUONG_7X_LVL thì bộ 7x [Đ] (server chọn bậc 5 hay 7
        /// theo bảng cangjian_gears.txt, bản offline không có). Mức 30, 40, người chưa vào lưu phái hay lưu phái không có bộ (8 lưu phái mới chưa
        /// rõ mã bộ theo lưu phái) vẫn ra món ngẫu nhiên như trước
        /// </summary>
        public const double RUONG_5X_TIER = 50, RUONG_7X_LVL = 70;
        /// <summary>14 lưu phái cũ có bộ 5x, 7x (mã lưu phái JX2; Jx2Books.BranchOf ra nhánh của game)</summary>
        public static readonly int[] TK_ROUTES = { 2, 3, 4, 6, 8, 9, 11, 12, 14, 15, 17, 18, 20, 21 };
        /// <summary>Mã bộ của bộ bậc bac (5, 7) lưu phái route dáng body: "&lt;lưu phái&gt;&lt;bậc&gt;0&lt;dáng&gt;01", ví dụ 250101</summary>
        public static double TkSet(int route, int bac, int body) => route * 100000 + bac * 10000 + body * 100 + 1;
        /// <summary>Lưu phái JX2 của nhánh game (0 khi không có bộ Tàng Kiếm)</summary>
        public static int TkRoute(string branch) { if (string.IsNullOrEmpty(branch)) return 0; foreach (var r in TK_ROUTES) if (Jx2Books.BranchOf(r) == branch) return r; return 0; }
        /// <summary>Các mẫu của bộ bac lưu phái route, dáng theo giới (không có dáng đó thì dáng còn lại: Thiếu Lâm chỉ nam, Nga Mi chỉ nữ)</summary>
        public static List<ItemTpl> TkPieces(int route, int bac, string gender)
        {
            var res = new List<ItemTpl>(); if (route <= 0) return res;
            foreach (int body in gender == "nu" ? new[] { 3, 1 } : new[] { 1, 3 })
            {
                double set = TkSet(route, bac, body);
                foreach (var t in Jx2Items.ALL) if (t.Set == set) res.Add(t);
                if (res.Count > 0) return res;
            }
            return res;
        }

        /// <summary>
        /// Điểm tích lũy Tàng Kiếm (TB_BONUS_SCORE, lưu ở c.Mats[K_DIEM]): mỗi ải qua được cộng như TB_StoreScore (task_head.lua 1661-1674): tổng điểm
        /// đội gom tới ải đó chia (số người × số ải), nhân (1,2 − thời gian đã dùng trên giới hạn ải) và (15 + 1,5 × ải) / 10. Tổng điểm đội là trị
        /// thưởng của boss từng ải đã qua (TB_BONUS_TABLE chia 100, hàng theo mức); điểm của quái thường lấy từ chỉ số ẩn của từng mẫu quái mà
        /// bản offline không có, nên chưa tính, thời gian đã dùng lấy nửa giới hạn và đội coi như đủ MIN_PARTY người [Đ: hướng cày lâu hơn]
        /// </summary>
        public const string K_DIEM = "tk_diem";
        /// <summary>Trị thưởng boss ải 1..5 theo mức 30..90 (TB_BONUS_TABLE, cột ải 6, 7 của server là 0)</summary>
        public static readonly double[][] BONUS =
        {
            new double[] { 1500, 3000, 4500, 6000, 7500 }, new double[] { 3000, 6000, 9000, 12000, 15000 }, new double[] { 25000, 32500, 42250, 54925, 71402 },
            new double[] { 50000, 65000, 85000, 108000, 150000 }, new double[] { 100000, 130000, 170000, 220000, 320000 },
            new double[] { 200000, 260000, 340000, 440000, 600000 }, new double[] { 300000, 390000, 510000, 660000, 900000 },
        };
        public const double SCORE_TIME = 0.5;
        /// <summary>Chủ dự án 28/12/2026: điểm tích lũy mỗi ải nhân SCORE_MUL</summary>
        public const double SCORE_MUL = 50;
        /// <summary>Điểm tích lũy mỗi người nhận khi qua ải stage ở mức tier (đã nhân SCORE_MUL)</summary>
        public static double StageScore(double tier, int stage)
        {
            int row = System.Math.Max(0, System.Math.Min(BONUS.Length - 1, (int)(tier / 10) - 3)); if (stage < 1 || stage > BONUS[row].Length) return 0;
            double total = 0; for (int k = 0; k < stage; k++) total += BONUS[row][k] / 100;
            return Js.Round(total / (MIN_PARTY * stage) * (1.2 - SCORE_TIME) * (15 + stage * 1.5) / 10) * SCORE_MUL;
        }
        /// <summary>Đổi điểm ở Sứ giả (GS_EnterTaskTalk_6): Bội 5x của lưu phái mình 100.000 điểm, Bội 7x 500.000; lưu phái 23, 29, 30 và lưu phái chưa có bộ bị từ chối</summary>
        public const double BOI_5X = 100000, BOI_7X = 500000;
        public static double BoiCost(int bac) => bac == 7 ? BOI_7X : BOI_5X;

        /// <summary>
        /// Mẫu Tàng Kiếm không rơi ngẫu nhiên (Jx2Items.Fits): bộ 5x, 7x của 14 lưu phái cũ, bộ 5x của 8 lưu phái mới (mã bộ 300089–300112), bộ
        /// tím, vàng (mão, áo, hạ y _91–_98, trang sức 102_36–40), Thiên Chi Tàng Kiếm (mã bộ 30031–30034, trang sức 102_30001–30012). Server chỉ có
        /// các nguồn riêng ở phó bản (quét droprate không có mẫu nào); chủ dự án duyệt bỏ khỏi bể rơi 26/12/2026
        /// </summary>
        public static bool IsTkTpl(ItemTpl t)
        {
            if (t?.Id == null) return false;
            double s = t.Set;
            if (s >= 300089 && s <= 300112 || s >= 30031 && s <= 30034) return true;
            if (s >= 200000 && s < 2200000)
            {
                long v = (long)s; int r = (int)(v / 100000), b = (int)(v / 10000 % 10), d = (int)(v / 100 % 10);
                if ((b == 5 || b == 7) && v % 100 == 1 && d >= 1 && d <= 4 && System.Array.IndexOf(TK_ROUTES, r) >= 0) return true;
            }
            int u = t.Id.IndexOf('_'); if (u <= 0 || !int.TryParse(t.Id.Substring(0, u), out var dd) || !int.TryParse(t.Id.Substring(u + 1), out var pp)) return false;
            if ((dd == 100 || dd == 101 || dd == 103) && pp >= 91 && pp <= 98) return true;
            return dd == 102 && (pp >= 36 && pp <= 40 || pp >= 30001 && pp <= 30012);
        }

        /* ---------- Ải 2 Đại Viện (TKS ACT2) ---------- */
        /// <summary>Lời Tổng quản nội viện khi đội vào ải, và hai lựa chọn của đội trưởng</summary>
        public const string NOIQUAN_SAY = "Các vị đến thật không đúng lúc. Thiên Cương Du Long kiếm của trang chủ vừa biến mất, lại đúng lúc các vị bước vào đại viện...";
        public const string OPT_FIGHT = "Sao lại nói hồ đồ vậy? Hãy xem đây!", OPT_SEARCH = "Nghe lời Tổng quản, đi tìm kiếm";
        /// <summary>Không chọn trong chừng này giây thì coi như nghe lời Tổng quản (đi tìm)</summary>
        public const double ASK_WAIT = 30;
        /// <summary>
        /// Tìm kiếm: sau một số ngẫu nhiên SEARCH_LO..SEARCH_HI Giáo đầu, mỗi con thêm DULONG_P rơi Du Long kiếm, không ra thì BICHTAM_P rơi Bích
        /// Tàm kiếm; giết thêm SURE_LO..SURE_HI con mà chưa thấy thì chắc chắn ra Du Long
        /// </summary>
        public const int SEARCH_LO = 10, SEARCH_HI = 15, SURE_LO = 15, SURE_HI = 20;
        public const double DULONG_P = 0.3, BICHTAM_P = 0.1;

        /* ---------- Ải 3 Hậu Hoa Viên (TKS ACT3) ---------- */
        /// <summary>Cứ LAOBOC_PER Gia đinh (tính tối đa LAOBOC_PER × LAOBOC_N con) gọi một Lão bộc ở một trong 8 chỗ; hạ đủ LAOBOC_N thì Đại tiểu thư ra</summary>
        public const int LAOBOC_PER = 2, LAOBOC_N = 8;
        /// <summary>Giẫm luống hoa từ FLOWER_RAGE lần trở lên thì lúc ra, Đại tiểu thư cộng thêm máu, công bằng gốc × căn bậc hai số lần giẫm</summary>
        public const int FLOWER_RAGE = 3;
        /// <summary>Hậu Hoa Viên nghi trượng: từng có NGHI_ALIVE Lão bộc đứng cùng lúc thì lúc boss ra, NGHI_P xuất hiện thêm nghi trượng (Lão bộc gấp 6)</summary>
        public const int NGHI_ALIVE = 6; public const double NGHI_P = 0.8;

        /* ---------- Ải 4 Liên Hoàn Sào (TKS ACT4) ---------- */
        /// <summary>Ba màu lư hương (mỗi màu 3 cái, xếp ngẫu nhiên trên 9 ô Cửu Cung) và trạng thái xấu toàn đội của từng màu: chậm, tê liệt, ngủ</summary>
        public static readonly string[] CENSER = { "Tử Thanh", "Thanh Lam", "Tử Lam" };
        public static readonly string[] CENSER_FX = { "slow", "stun", "sleep" };
        /// <summary>
        /// Cứ CENSER_EVERY giây, mỗi người có CENSER_P dính trạng thái của từng màu còn lư hương; thời gian bằng số lư hương màu đó còn lại
        /// × CENSER_DUR giây. Phá một cái thì trong CENSER_LIMIT giây phải phá nốt hai cái cùng màu, không thì cả màu hồi sinh. Phá hết một
        /// màu thì Đại trang chủ ra.
        /// [CENSER_LIMIT: JX2 cho 6 chu kỳ = 84 giây; ba lư hương cùng màu trên bản đồ của game cách nhau tới khoảng 150 ô đường đi (qua cầu),
        /// với tốc chạy của game 84 giây không kịp đi hết, nên quy đổi thành 150 giây]
        /// </summary>
        public const double CENSER_EVERY = 28, CENSER_P = 0.5, CENSER_DUR = 60 / 18.0, CENSER_LIMIT = 150, CENSER_SLOW = 0.5;

        /* ---------- Ải 5 Tàng Kiếm Các (TKS ACT5) ---------- */
        /// <summary>Ngũ hành theo thứ tự của script (1 Kim, 2 Mộc, 3 Thủy, 4 Hỏa, 5 Thổ), tên và tiềm năng cần để rút kiếm từng hệ</summary>
        public static readonly string[] ELEM_NAME = { "Kim", "Mộc", "Thủy", "Hỏa", "Thổ" };
        /// <summary>Kim cần Sức mạnh (Cơ Lực), Mộc Thân pháp (Phản Xạ), Thủy Nội công (Nội Năng), Hỏa Linh hoạt (Cảm Biến), Thổ Gân cốt (Thể Chất)</summary>
        public static readonly string[] PULL_ATTR = { "coluc", "phanxa", "noinang", "cambien", "thechat" };
        /// <summary>Điểm tiềm năng cần để rút kiếm theo mức [JX2: 150 khi đội dưới cấp 60, 200 ở 60–69; mức 30, 40 là quy đổi theo cấp]</summary>
        public static double PullNeed(double tier) => tier >= 60 ? 200 : tier >= 50 ? 150 : tier >= 40 ? 120 : 90;
        /// <summary>Mỗi lần rút kiếm (và lần cắm sai đầu tiên ở mỗi đài) gọi ra một Bảo vệ ngũ hành cùng chừng này Đệ tử sơn trang</summary>
        public const int GUARD_DETU = 10;
        /// <summary>Không ai đủ tiềm năng mà vẫn cưỡng rút kiếm: Bảo vệ ngũ hành máu gấp FORCE_K, công gấp FORCE_ATK [thêm của game]</summary>
        public const double FORCE_K = 2, FORCE_ATK = 1.25;
        /// <summary>Đứng cách vật (kiếm, kiếm đài) trong chừng này ô thì rút, cắm được</summary>
        public const double NEAR = 3;
        /// <summary>Năm quy luật cắm kiếm (ACT5_SWORD_SHAPE): RULES[r][kiếm] là hệ của kiếm đài đúng (chỉ số 0..4); lần cắm đúng đầu tiên chốt quy luật cho cả lượt</summary>
        public static readonly int[][] RULES =
        {
            new[] { 0, 1, 2, 3, 4 },   // Tương Thế: Kim quy Kim…
            new[] { 2, 3, 1, 4, 0 },   // Tương Sinh: Kim sinh Thủy, Mộc sinh Hỏa, Thủy sinh Mộc, Hỏa sinh Thổ, Thổ sinh Kim
            new[] { 1, 4, 3, 0, 2 },   // Tương Tử: Kim khắc Mộc, Mộc khắc Thổ, Thủy khắc Hỏa, Hỏa khắc Kim, Thổ khắc Thủy
            new[] { 3, 0, 4, 2, 1 },   // Tương Trì: Kim tùng Hỏa, Mộc tùng Kim, Thủy tùng Thổ, Hỏa tùng Thủy, Thổ tùng Mộc
            new[] { 4, 2, 0, 1, 3 },   // Tương Phá: Kim phá Thổ, Mộc phá Thủy, Thủy phá Kim, Hỏa phá Mộc, Thổ phá Hỏa
        };
        public static readonly string[] RULE_WORD =
        {
            "Kim quy Kim, Mộc quy Mộc, Thủy quy Thủy, Hỏa quy Hỏa, Thổ quy Thổ, đều là Tương Thế.",
            "Kim sinh Thủy, Thủy sinh Mộc, Mộc sinh Hỏa, Hỏa sinh Thổ, Thổ sinh Kim, đều là Tương Sinh.",
            "Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim, đều là Tương Tử.",
            "Kim tùng Hỏa, Hỏa tùng Thủy, Thủy tùng Thổ, Thổ tùng Mộc, Mộc tùng Kim, đều là Tương Trì.",
            "Kim phá Thổ, Thổ phá Hỏa, Hỏa phá Mộc, Mộc phá Thủy, Thủy phá Kim, đều là Tương Phá.",
        };

        /* ---------- Bảo rương ngẫu nhiên (TB_OpenCommonChest) ---------- */
        /// <summary>
        /// Đập vỡ rương thì quay một trong các hiệu ứng ngang nhau, áp cho người đánh rương đầu tiên (tiền, kinh nghiệm luôn vào người chơi).
        /// Kinh nghiệm, tiền tính theo kinh nghiệm một quái cùng cấp mức × CHEST_XP, × CHEST_MONEY [quy đổi từ bảng đội trưởng ải 1]
        /// </summary>
        public static readonly string[] CHEST = { "money", "money", "money", "xp", "xp", "xp2", "bleed", "drain", "dodge", "heal", "mana", "acc", "crit",
                                                  "haste", "slowatk", "speed", "slow", "atk", "weak", "chaos", "para", "sleep", "stun" };
        public const double CHEST_XP = 5, CHEST_MONEY = 0.5, CHEST_BUFF = 60;

        /* ---------- Thưởng 7 lượt (TKH:3549-3574) ---------- */
        /// <summary>Vào đủ 7 lượt trong ngày thì nhận ở Sứ giả một lần: kinh nghiệm × kinh nghiệm một quái cùng cấp mức mặc định, linh thạch khóa, Anh Hùng Thiếp; nhận xong đếm lượt đặt SEVEN_DONE (như CHANCE = 100 của JX2)</summary>
        public const double SEVEN_XP = 400, SEVEN_LSK = 20, SEVEN_TICKET = 1, SEVEN_DONE = 100;

        /* ---------- Chiêu boss theo mốc máu (BOSSINI) ---------- */
        /// <summary>Bán kính các chiêu diện rộng của boss ải 2, 3, số quái mỗi lần gọi, thời gian choáng, trói [ước lượng]</summary>
        public const double AOE_R = 4, SUMMON_N = 3, STUN_DUR = 2, ROOT_DUR = 3, SLEEP_DUR = 4, RAGE_K = 1.5;
        /// <summary>Kiếm khí, đánh toàn khu của boss ải 4, 5: sát thương bằng chừng này lần đòn thường; độc phạm vi: mất máu mỗi giây theo phần sinh lực tối đa trong POISON_DUR giây; kéo người về sát boss</summary>
        public const double BLAST_K = 1.6, POISON_P = 0.02, POISON_DUR = 6;

        /// <summary>Quái của các ải; cấp lấy theo cấp cao nhất trong đội làm tròn xuống chục, không dưới 50</summary>
        public static readonly Dictionary<string, MobDef> MOBS = new Dictionary<string, MobDef>
        {
            ["tk_cho"] = new MobDef { Id = "tk_cho", Name = "Chó canh", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_CHO, Scale = 0.85 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 5, Elem = "vo" },
            ["tk_giadinh"] = new MobDef { Id = "tk_giadinh", Name = "Gia đinh", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIADINH, Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 5, Elem = "vo" },
            ["tk_giadinh_no"] = new MobDef { Id = "tk_giadinh_no", Name = "Gia đinh phẫn nộ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIADINH, Scale = 1.25 }, Hp = 6, Atk = 6, Spd = 2.8, Range = 1.3, AtkCd = 1.1, Xp = 6, Aggro = 6, Elem = "vo" },
            ["tk_tongquan"] = new MobDef { Id = "tk_tongquan", Name = "Tổng quản ngoại viện", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TONGQUAN, Scale = 1.15 }, Hp = 20, Atk = 2.5, Spd = 2.6, Range = 1.5, AtkCd = 1.2, Xp = 25, Aggro = 8, Elem = "vo", Boss = true },
            // Ải 2 đến 5: máu quái thường theo tỉ lệ bảng quái JX2 bản cấp 70 so với Gia đinh; máu boss theo tỉ lệ bản cấp 50 so với Tổng
            // quản ngoại viện (các mức của game từ 30 tới 60), công boss theo bản cấp 80
            ["tk_giaodau"] = new MobDef { Id = "tk_giaodau", Name = "Giáo đầu", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIAODAU, Scale = 1.05 }, Hp = 1.12, Atk = 1.1, Spd = 2.6, Range = 1.4, AtkCd = 1.1, Xp = 1.1, Aggro = 5, Elem = "vo" },
            ["tk_laoboc"] = new MobDef { Id = "tk_laoboc", Name = "Lão bộc", Look = new Look { Body = "human", Model = Jx2Npcs.TK_LAOBOC, Scale = 1 }, Hp = 1.15, Atk = 1.35, Spd = 2.4, Range = 1.3, AtkCd = 1.1, Xp = 1.2, Aggro = 6, Elem = "vo" },
            ["tk_nghitruong"] = new MobDef { Id = "tk_nghitruong", Name = "Hậu Hoa Viên nghi trượng", Look = new Look { Body = "human", Model = Jx2Npcs.TK_LAOBOC, Scale = 1.25 }, Hp = 6.9, Atk = 8.1, Spd = 2.4, Range = 1.3, AtkCd = 1.1, Xp = 7, Aggro = 7, Elem = "vo" },
            ["tk_noiquan"] = new MobDef { Id = "tk_noiquan", Name = "Tổng quản nội viện", Look = new Look { Body = "human", Model = Jx2Npcs.TK_NOIQUAN, Scale = 1.15 }, Hp = 21.2, Atk = 2.6, Spd = 2.6, Range = 1.5, AtkCd = 1.2, Xp = 35, Aggro = 8, Elem = "vo", Boss = true },
            // Ải 4, 5: Đệ tử sơn trang, Bảo vệ ngũ hành (Kim kiếm công cao hơn các hệ khác; bảng gốc ghi gấp khoảng 8 lần, game hạ còn gấp đôi),
            // lư hương, kiếm, kiếm đài, bảo rương
            ["tk_detu"] = new MobDef { Id = "tk_detu", Name = "Đệ tử sơn trang", Look = new Look { Body = "human", Model = Jx2Npcs.TK_DETU, Scale = 1 }, Hp = 1.5, Atk = 1.35, Spd = 2.7, Range = 1.4, AtkCd = 1.1, Xp = 1.4, Aggro = 6, Elem = "vo" },
            ["tk_bv0"] = new MobDef { Id = "tk_bv0", Name = "Kim kiếm hộ vệ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_KIM, Scale = 1.1 }, Hp = 2, Atk = 3, Spd = 2.6, Range = 1.4, AtkCd = 1.2, Xp = 3, Aggro = 7, Elem = "kim" },
            ["tk_bv1"] = new MobDef { Id = "tk_bv1", Name = "Mộc kiếm hộ vệ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_MOC, Scale = 1.1 }, Hp = 2, Atk = 1.6, Spd = 2.6, Range = 1.4, AtkCd = 1.2, Xp = 3, Aggro = 7, Elem = "moc" },
            ["tk_bv2"] = new MobDef { Id = "tk_bv2", Name = "Thủy kiếm hộ vệ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_THUY, Scale = 1.1 }, Hp = 2, Atk = 1.6, Spd = 2.6, Range = 1.4, AtkCd = 1.2, Xp = 3, Aggro = 7, Elem = "thuy" },
            ["tk_bv3"] = new MobDef { Id = "tk_bv3", Name = "Hỏa kiếm hộ vệ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_HOA, Scale = 1.1 }, Hp = 2, Atk = 1.6, Spd = 2.6, Range = 1.4, AtkCd = 1.2, Xp = 3, Aggro = 7, Elem = "hoa" },
            ["tk_bv4"] = new MobDef { Id = "tk_bv4", Name = "Thổ kiếm hộ vệ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_THO, Scale = 1.1 }, Hp = 2, Atk = 1.6, Spd = 2.6, Range = 1.4, AtkCd = 1.2, Xp = 3, Aggro = 7, Elem = "tho" },
            ["tk_luhuong"] = new MobDef { Id = "tk_luhuong", Name = "Lư hương", Look = new Look { Body = "beast", C1 = "#8a6ad0", C2 = "#3a2a60", C3 = "#d0b0ff", Scale = 0.8 }, Hp = 0.12, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0.5, Aggro = 0, Elem = "vo" },
            // Kiếm cắm dùng hình kiếm linh của Bảo vệ ngũ hành; kiếm đài chưa có model (剑台 của JX2 là lưới tĩnh), vẽ bằng hình tạm
            ["tk_kiem"] = new MobDef { Id = "tk_kiem", Name = "Kiếm cắm", Look = new Look { Body = "human", Model = Jx2Npcs.TK_KIM, Scale = 0.8 }, Hp = 99, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" },
            ["tk_kiemdai"] = new MobDef { Id = "tk_kiemdai", Name = "Kiếm đài", Look = new Look { Body = "beast", C1 = "#c9a24a", C2 = "#6a5020", C3 = "#ffe6a8", Scale = 1.1 }, Hp = 99, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" },
            ["tk_ruong"] = new MobDef { Id = "tk_ruong", Name = "Bảo rương", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.9 }, Hp = 0.06, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" },
            ["tk_trangchu"] = new MobDef { Id = "tk_trangchu", Name = "Đại trang chủ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TRANGCHU, Scale = 1.15 }, Hp = 30.7, Atk = 3, Spd = 2.7, Range = 1.6, AtkCd = 1.1, Xp = 35, Aggro = 9, Elem = "vo", Boss = true },
            ["tk_truonglao"] = new MobDef { Id = "tk_truonglao", Name = "Trưởng lão Tàng Kiếm Các", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TRUONGLAO, Scale = 1.15 }, Hp = 38.8, Atk = 3.1, Spd = 2.6, Range = 1.6, AtkCd = 1.1, Xp = 40, Aggro = 9, Elem = "vo", Boss = true },
            ["tk_tieuthu"] = new MobDef { Id = "tk_tieuthu", Name = "Đại tiểu thư", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TIEUTHU, Scale = 1.1 }, Hp = 25, Atk = 2.9, Spd = 2.8, Range = 1.6, AtkCd = 1.1, Xp = 35, Aggro = 8, Elem = "vo", Boss = true },
        };
        /// <summary>
        /// Độ cứng (chủ dự án 23/12/2026: "quái, boss Tàng Kiếm quá yếu; boss ải 1 cùng cấp phải mất khoảng 1–3 phút dồn sát thương; solo
        /// 1–1 thì không cấp nào chưa chuyển sinh nhiều lần thắng được boss"): cấp quái, boss là cấp người chơi nếu cao hơn mức (MobLvl;
        /// thưởng vẫn theo mức; đồng đội bot không tính), máu, công nhân thêm MOB_* với quái thường, BOSS_* với trùm; cả đội gục cùng lúc thì
        /// trùm về chỗ và hồi đầy máu (Game.BossReset), nên không thể đánh dần bằng cách hồi sinh tại chỗ. Hệ số trùm theo ải, chỉnh theo đo:
        /// đội 5 người cùng cấp (người chơi và 4 bot) hạ trùm ải 1 trong khoảng 1–3 phút; trùm ải 4, 5 vốn nhiều máu, nhiều chiêu khống chế,
        /// diện rộng nên hệ số thấp hơn để đội vẫn qua được. Đổi sang thang JX2 (23/12/2026, Jx2Combat.MobAt, trùm sẵn × BOSS_HP 10,
        /// × BOSS_ATK 2,5): người chơi cấp 60 có 25.000–37.000 sinh lực nên trùm phải đánh đủ đau để hạ người đứng một mình; đo ở ải 1, cấp 60
        /// một mình vào mức 30: công × 6 thì Võ Đang gục 11 lần, Thiếu Lâm gục 20 lần trong 5 phút, trùm vẫn còn trên 95%; cả đội không ai gục
        /// </summary>
        public const double MOB_HP_K = 2, MOB_ATK_K = 1.4;
        public static readonly Dictionary<int, double> BOSS_HP_K = new Dictionary<int, double> { [1] = 8, [2] = 8, [3] = 8, [4] = 7, [5] = 8 };
        public static readonly Dictionary<int, double> BOSS_ATK_K = new Dictionary<int, double> { [1] = 6, [2] = 6, [3] = 6, [4] = 3, [5] = 3 };
        public static double MobLvl(double tier, double top) => System.Math.Max(tier, top);
        /// <summary>
        /// Tăng sức trùm Tàng Kiếm, nhân thêm trên BOSS_HP_K, BOSS_ATK_K (chủ dự án 26/12/2026): tốc đánh × BOSS_SPD_X, phòng thủ ngoại, nội
        /// × BOSS_DEF_X, máu × BOSS_HP_X, sát thương công kích × BOSS_ATK_X
        /// </summary>
        public const double BOSS_SPD_X = 2, BOSS_DEF_X = 2, BOSS_HP_X = 3, BOSS_ATK_X = 2;

        /// <summary>Boss từng ải</summary>
        public static readonly Dictionary<int, string> BOSS = new Dictionary<int, string> { [1] = "tk_tongquan", [2] = "tk_noiquan", [3] = "tk_tieuthu", [4] = "tk_trangchu", [5] = "tk_truonglao" };
        public static readonly Dictionary<string, string> BOSS_SHOUT = new Dictionary<string, string>
        {
            ["tk_tongquan"] = "Kẻ nào dám vào Tàng Kiếm sơn trang náo loạn vậy?",
            ["tk_noiquan"] = "Được, để ta xem các vị có bản lĩnh gì!",
            ["tk_tieuthu"] = "Các ngươi dám làm loạn hậu viện của ta sao?",
            ["tk_trangchu"] = "Tiếp tục thẳng tiến là cấm địa của bổn trang, các anh hùng hãy quay lại đi!",
            ["tk_truonglao"] = "Đã lâu không có ai dám qua đây. Tiểu tử! Để ta xem bản lĩnh của ngươi thế nào.",
        };
        public const string KNOCK_SHOUT = "Hự, cách sơn đả hổ! Lui!";

        /// <summary>
        /// Một chiêu boss ra khi máu xuống tới Pct %: "summon" gọi SUMMON_N quái thường của ải, "knock" đánh lui, "stun", "root", "sleep" (choáng
        /// dài), "rage" (công gấp RAGE_K), "blast" (kiếm khí diện rộng), "poison" (độc diện rộng), "pull" (kéo người về sát)
        /// </summary>
        public sealed class BossStep { public double Pct; public string Act, Shout; }
        static BossStep S(double pct, string act, string shout = null) => new BossStep { Pct = pct, Act = act, Shout = shout };
        /// <summary>Kịch bản theo mốc máu của boss ải 2, 3 (rút gọn từ BOSSINI bản cấp 80); boss ải 1 dùng hỗn loạn định kỳ và đánh lui mỗi 5% ở Game.Dungeon.cs</summary>
        public static readonly Dictionary<string, BossStep[]> BOSS_STEPS = new Dictionary<string, BossStep[]>
        {
            ["tk_noiquan"] = new[]
            {
                S(80, "summon", "Người đâu, ra đây!"), S(70, "summon"), S(60, "rage", "Đã hết ba chiêu rồi!"), S(58, "summon"), S(48, "summon"),
                S(40, "stun", "Nằm xuống cho ta!"), S(37, "summon"), S(27, "summon"), S(20, "summon"), S(10, "summon", "Người đâu, ra đây!"),
            },
            ["tk_tieuthu"] = new[]
            {
                S(98, "knock", "Cách xa ta ra một chút!"), S(94, "knock"), S(90, "knock"), S(86, "knock"), S(82, "knock"),
                S(78, "summon", "Mẹ ơi! Cứu con!"), S(70, "summon"), S(60, "summon"), S(55, "root", "Đứng yên đó!"), S(53, "summon"), S(48, "summon"),
                S(40, "summon", "Mẹ ơi! Cứu con!"), S(31, "summon"), S(30, "root"), S(20, "summon"), S(10, "summon"), S(9, "sleep", "Ta đánh mệt rồi..."),
            },
            ["tk_trangchu"] = new[]
            {
                S(99, "stun"), S(98, "summon", "Hộ vệ đâu!"), S(95, "root", "Khí tường!"), S(89, "root"), S(85, "root"), S(80, "root"),
                S(75, "knock"), S(70, "knock"), S(65, "knock"), S(59, "summon", "Hộ vệ đâu!"), S(55, "blast", "Loạn xạ kiếm khí!"), S(50, "blast"),
                S(45, "blast"), S(40, "blast"), S(35, "blast"), S(30, "rage", "Hiệp khách hành: mười bước giết một người, nghìn dặm chẳng lưu danh!"),
                S(29, "summon"), S(24, "blast"), S(18, "blast"), S(12, "blast"), S(10, "summon"), S(9, "pull", "Lại đây!"),
            },
            ["tk_truonglao"] = new[]
            {
                S(97, "stun", "Thiên canh hộ thể, đao kiếm bất xâm!"), S(92, "stun"), S(87, "stun"), S(82, "stun"),
                S(78, "blast", "Thiên Canh Sát Khí!"), S(72, "blast"), S(66, "blast"), S(58, "poison", "Thiên Canh độc vụ!"), S(52, "poison"), S(46, "poison"),
                S(40, "blast", "Thiên Canh Vô Địch Trảm!"), S(35, "sleep", "Thiên Canh Mê Hồn Đại Pháp!"), S(30, "sleep"), S(25, "sleep"), S(21, "sleep"),
                S(20, "rage"), S(14, "blast"), S(10, "blast"), S(6, "blast"), S(2, "blast"),
            },
        };
    }
}
