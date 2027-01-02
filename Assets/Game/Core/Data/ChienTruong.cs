// Chiến trường Tống Liêu, trận chính Nhạn Môn Quan (docs/thiet-ke/chien-truong.md, chủ dự án duyệt 24/12/2026). Số gốc lấy từ script
// server JX2 (script/newbattles/mainbattle, bản đồ 884 "Nhạn Môn Rực Lửa"), thu về trận 15 phút, phe người chơi 20 người (người chơi và
// 19 bot), phe địch 25 bot, 3 trận mỗi ngày tự mở. Từ 02/01/2027 trận đánh trên bản đồ Thiên Môn Trận (jx6006, chủ dự án chốt), luật giữ
// nguyên; chỗ đứng hai phe, thôn giữa và mục tiêu trận (ChienTruongMuc) đặt lại theo địa hình bản đồ đó.
using System;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ChienTruong
    {
        /// <summary>
        /// Mã trận Nhạn Môn Quan theo bản đồ JX2 884: bước nhiệm vụ thắng trận (QuestStep.Map để trống), thành báo danh (MapDef.Hub). Save cũ
        /// đứng ở map này thì về thành
        /// </summary>
        public const string MAP = "jx884";
        /// <summary>Bản đồ đánh trận: dùng chung bản đồ Thiên Môn Trận (chủ dự án chốt 02/01/2027, trước là jx884)</summary>
        public const string FIELD = ThienMonTran.MAP;
        /// <summary>Cấp vào trận và phải đã vào phái (JX2 mở menu chiến trường từ cấp 40)</summary>
        public const double LVL = 40;
        /// <summary>Số trận mỗi ngày (giờ Việt Nam), đếm trong Char.Mats bằng K_DAY, K_N</summary>
        public const int DAILY = 3;
        public const string K_DAY = "ct_ngay", K_N = "ct_luot";
        /// <summary>Char.Mats: 1 khi đang trong trận Nhạn Môn Quan, để save thoát giữa trận về đúng thành báo danh (bản đồ trận dùng chung với Thiên Môn Trận)</summary>
        public const string K_IN = "ct_dang_tran";
        /// <summary>Chuẩn bị và giao chiến (giây): JX2 15 phút và 45 phút, ở đây 1 phút và 14 phút (chủ dự án chốt 29/12/2026, trước 19 phút)</summary>
        public const double READY = 60, FIGHT = 14 * 60;
        /// <summary>Số bot phe người chơi (cộng người chơi là 20) và phe địch</summary>
        public const int ALLY_N = 19, FOE_N = 25;
        /// <summary>
        /// Cấp bot so với người chơi khi chưa có thế giới giang hồ: phe ta trừ 3 tới cộng 1, phe địch trừ 1 tới cộng 3 (phe địch vừa đông vừa nhỉnh
        /// cấp). Có thế giới giang hồ thì bot mang cấp, trùng sinh, phe riêng (Game.BfBegin, chủ dự án chốt 02/01/2027)
        /// </summary>
        public const double ALLY_LV_LO = -3, ALLY_LV_HI = 1, FOE_LV_LO = -1, FOE_LV_HI = 3;
        /// <summary>Giây chờ hồi sinh ở hậu doanh (script JX2 không ghi, engine quyết định; số tự chọn đã duyệt)</summary>
        public const double REVIVE = 10;
        /// <summary>Bán kính vùng hòa bình quanh chỗ đứng của mỗi phe (hậu doanh JX2 là vùng SetFightState(0)): trong vùng không ai đánh được ai</summary>
        public const double PEACE_R = 6;
        /// <summary>Tầm bot thấy địch để lao vào (ô); ngoài tầm thì tiến về phía hậu doanh địch</summary>
        public const double SEE = 16;
        /// <summary>Bot dưới mức máu này (phần) thì rút về hậu doanh hồi máu, đầy thì ra trận lại</summary>
        public const double RETREAT_AT = 0.25, BACK_AT = 0.95;
        /// <summary>Hồi máu, nội lực mỗi giây (phần) khi đứng trong vùng hòa bình</summary>
        public const double CAMP_REGEN = 0.12;
        /// <summary>
        /// Đòn và độc giữa người với người trong trận (người chơi, đồng đội, bot địch) nhân hệ số này. Chủ dự án 24/12/2026: đúng 1 như PK
        /// giang hồ, đánh thật vì phòng thủ hai bên đã giảm (bản duyệt đầu là 10%, dùng chung hệ số PK cũ)
        /// </summary>
        public const double PVP_DMG = 1;

        /// <summary>
        /// Chỗ đứng của mỗi phe trên bản đồ jx6006 [Đ]: bãi trống ngay ngoài lối ra doanh trại Thiên Môn Trận (doanh trại gốc của bản đồ cách lối
        /// ra 120 tới 200 ô đường đi nên không dùng), Liêu là điểm đối xứng của Tống qua tâm bản đồ rồi dời vào ô trống gần nhất; hai chỗ cách
        /// nhau 130 ô đường đi (jx884 cũ 141 ô đường chim bay)
        /// </summary>
        public static readonly Pt CAMP_TONG = new Pt(140.5, 88.5), CAMP_LIEU = new Pt(156.5, 218.5);
        /// <summary>
        /// Thôn giữa, nơi bot không thấy địch thì tiến qua [Đ]: tâm vòng tường giữa, cũng là tâm của Thiên Môn Trận (ThienMonTran.MID). Mỗi phe vào
        /// qua một hành lang riêng, cách chỗ đứng 65 ô đường đi (69 khi ngự đạo phe đó còn chặn). Đã thử đặt ở giữa đường vòng phía tây nhưng lối
        /// vào từ phía Liêu là khe hẹp giữ rất dễ, bộ đo nghiêng hẳn về Liêu
        /// </summary>
        public static readonly Pt MID = new Pt(148.5, 153.5);

        /* ---------- Điểm và thưởng (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 3.2; chủ dự án 25/12/2026: theo server, không chia 10) ---------- */
        /// <summary>
        /// Điểm cá nhân khi hạ một người phe địch, theo quân hàm người bị hạ 1…6 (mainbattle_head.lua tKillPlayerPoint, battlepoint_head.lua
        /// tBPEven); bot chưa có quân hàm tính như Binh sĩ (playerdeath.lua: quân hàm 0 coi là 1). Mỗi điểm cá nhân cộng cùng lúc vào điểm trận,
        /// công trạng và điểm tích lũy (functions.lua BT_AddPersonalPoint); bị hạ thì mất ⌈điểm của mình / 3⌉ điểm trận, điểm tích lũy và một
        /// phần ba số đó công trạng (BT_DecPersonalPoint)
        /// </summary>
        public static readonly double[] KILL_PT = { 1, 2, 3, 6, 10, 15 };
        /// <summary>
        /// Điểm liên kích cộng thêm vào mạng thứ n hạ liên tục chưa gục (chủ dự án chốt 30/12/2026, thay nửa số mạng của server): mạng đầu không
        /// thêm, từ mạng thứ hai thêm đúng n (mạng liên kích 4 được KILL_PT + 4). Áp cho mọi người trong trận, cả bot hai phe [Đ]
        /// </summary>
        public static double SeriesPt(int n) => n >= 2 ? n : 0;
        /// <summary>Trần điểm cá nhân mỗi trận (mainbattle/mission/mission_head.lua POINT_LIMITED)</summary>
        public const double PT_CAP = 1000;
        /// <summary>Điểm thắng, hòa, thua cuối trận (mission_head.lua WINNER_BONUS, DRAW_BONUS, LOSER_BONUS)</summary>
        public const double WIN_PT = 600, DRAW_PT = 400, LOSE_PT = 200;
        /// <summary>
        /// Hệ số tích cực (phần trăm, trần 100): vào trận 20 (head.lua ACTIVITY_ADJUSTOR), hạ một người phe địch thêm 20, bị hạ thêm 10
        /// (battleactivity_head.lua tBAEven BA_MAIN_KILL_PLAYER, BA_MAIN_DEATH)
        /// </summary>
        public const double ACT_START = 20, ACT_KILL = 20, ACT_DEATH = 10, ACT_MAX = 100;
        /// <summary>Hệ số tích cực theo hệ phái (tBAFactionAdjustment): Nga My Phật Gia (route 8) nhân 2, Ngũ Độc Tà Hiệp (route 20) nhân 1,5</summary>
        public static double ActK(string branch) => branch == "jx8" ? 2 : branch == "jx20" ? 1.5 : 1;
        /// <summary>Hệ số cân bằng: tổng người hai phe chia hai lần người phe mình, tối đa 3 (functions.lua BT_EndBattle)</summary>
        public const double BAL_MAX = 3;
        /// <summary>Công trạng cuối trận gấp MERIT_K lần điểm thắng thua cộng điểm công cộng, phần đó tối đa PT_CAP (BT_EndBattle, hệ số VNG mặc định 0)</summary>
        public const double MERIT_K = 3;
        /// <summary>Kinh nghiệm cuối trận nhân theo quân hàm 1…6 (BT_EndBattle tExpX)</summary>
        public static readonly double[] XP_RANK = { 1, 1, 1.5, 2, 2, 3 };
        /// <summary>
        /// Kinh nghiệm cuối trận, phần của một cấp (World.XpNeed) khi tích cực 100, cân bằng 1, quân hàm Binh sĩ [Đ]: server tính theo bình
        /// phương cấp với bảng kinh nghiệm JX2 (cấp 70 được hơn hai cấp, cấp 90 được 4,6% một cấp) nên không quy đổi thẳng được; giữ mức chủ dự án
        /// duyệt 24/12/2026 (khoảng 30 phút luyện công) với tỉ lệ thắng, hòa, thua 35 : 30 : 25 của EXP_AWARD_WIN, DRAW, LOSE. Nhận ở FULL_TIMES
        /// lượt đầu mỗi ngày (trước 01/01/2027 chỉ trận đầu)
        /// </summary>
        public const double XP_WIN = 0.35, XP_DRAW = 0.30, XP_LOSE = 0.25;
        /// <summary>
        /// Chủ dự án 01/01/2027: FULL_TIMES lượt đầu mỗi ngày (bằng DAILY, tức mọi lượt) nhận đủ thưởng ngang nhau: kinh nghiệm trận cộng phần
        /// 5.000.000 kinh nghiệm JX2, linh thạch theo hạng, Túi Quà Võ Lâm (TuiQua.CT_N). Trước đó kinh nghiệm chỉ lượt đầu, linh thạch hai lượt đầu,
        /// Túi Quà 15, 15, 10. Lượt đếm lúc vào trận (K_N); trận vào hôm trước mà xong sau nửa đêm vẫn nhận đủ
        /// </summary>
        public const int FULL_TIMES = 3;
        /// <summary>
        /// Huân chương anh hùng (2,1,30499, VanSuc.HUAN_CHUONG) khi nhận thưởng trận không dùng Quân Công Chương: thắng 1, hòa hay thua 0, không khóa
        /// (sign_up_npc.lua tYinXiongXunZhang[0] = {0, 1}); dùng loại k thì thua k, thắng k + 1 (LatVat.QC_HC_LOSE, QC_HC_WIN). Thưởng thêm KSG
        /// (LatVat.KSG_HC, khóa) trao riêng ở Game.EndBattle

        /// </summary>
        public const double HC_WIN = 1, HC_LOSE = 0;
        /// <summary>Số Huân chương anh hùng theo kết quả trận (1 thắng, 0 hòa, −1 thua)</summary>
        public static double HuanChuong(int res) => res > 0 ? HC_WIN : HC_LOSE;
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) đã nhận kinh nghiệm chiến trường</summary>
        public const string K_XP = "ct_kn";
        /// <summary>
        /// Linh thạch theo hạng điểm cá nhân lúc hết trận chính (Game.BfRank, xếp chung hai phe; chủ dự án chốt 29/12/2026): hạng 1 RANK_LST_1,
        /// hạng 2–5 RANK_LST_5, hạng 6–10 RANK_LST_10; FULL_TIMES lượt đầu trong ngày (lượt đếm lúc vào trận, K_N; trước 01/01/2027 hai lượt)
        /// </summary>
        public const double RANK_LST_1 = 50, RANK_LST_5 = 30, RANK_LST_10 = 15;
        public static double RankLsT(int rank) => rank == 1 ? RANK_LST_1 : rank >= 2 && rank <= 5 ? RANK_LST_5 : rank >= 6 && rank <= 10 ? RANK_LST_10 : 0;
        /// <summary>
        /// Kinh nghiệm JX2 thưởng thêm ở lần nhận thưởng đầu tiên trong ngày của trận chính (sign_up_npc.lua get_all_award: nGetExpAwardCount &lt; 1
        /// thì ModifyExp(5000000) sau phần kinh nghiệm trận); quy theo cấp bằng WorldBoss.Xp, không nhân Quân Công Chương như server (chủ dự án chốt
        /// 27/12/2026). Game chỉ có trận chính nên mọi trận đều tính
        /// </summary>
        public const double XP_DAY_JX2 = 5000000;
        /// <summary>Chủ dự án 28/12/2026: kinh nghiệm của lần nhận thưởng đầu tiên trong ngày (đã gồm XP_DAY_JX2) không dưới chừng này</summary>
        public const double XP_DAY_MIN = 5000000;

        /// <summary>Thưởng cuối trận của một người (BT_EndBattle)</summary>
        public sealed class EndAward { public double Result, Public, Pts, Merit, Xp; }
        /// <summary>
        /// Tính thưởng cuối trận theo BT_EndBattle: điểm công cộng phe chia đều số người, nhân tích cực rồi nhân cân bằng; điểm thắng thua nhân
        /// tích cực rồi nhân cân bằng; điểm tích lũy là tổng hai phần, không cho điểm trận vượt PT_CAP; công trạng MERIT_K × min(PT_CAP, tổng);
        /// kinh nghiệm (phần của một cấp) theo kết quả × tích cực × cân bằng × hệ số quân hàm. res: 1 thắng, 0 hòa, −1 thua
        /// </summary>
        public static EndAward Award(int res, double act, double pubSide, int mineN, int foeN, double pts, int rank)
        {
            double a = Math.Min(ACT_MAX, act) / 100, x = Math.Min(BAL_MAX, (mineN + foeN) / (2.0 * mineN));
            double pub = Math.Floor(Math.Floor(Math.Floor(pubSide / mineN) * a) * x);
            double result = Math.Floor(Math.Floor((res > 0 ? WIN_PT : res < 0 ? LOSE_PT : DRAW_PT) * a) * x);
            double sum = result + pub, got = Math.Max(0, Math.Min(sum, PT_CAP - pts));
            double xp = (res > 0 ? XP_WIN : res < 0 ? XP_LOSE : XP_DRAW) * a * x * XP_RANK[Math.Max(0, Math.Min(XP_RANK.Length, rank) - 1)];
            return new EndAward { Result = result, Public = pub, Pts = got, Merit = MERIT_K * Math.Min(PT_CAP, sum), Xp = xp };
        }

        /// <summary>
        /// Đổi trang bị chiến trường ở NPC báo danh (newbattles/battleaward.lua tEquipInfo, BTA_CheckCondition): mỗi món cần quân hàm (bậc server),
        /// điểm tích lũy, vàng và Nữ Oa Tinh Thạch, đúng phe; bậc theo cột ltier của items.tsv (Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái)
        /// </summary>
        public sealed class AwardTier { public double LTier, Rank, Pts, Vang, NuOa, Hc; public string Branch; }
        public static readonly AwardTier[] AWARD =
        {
            new AwardTier { LTier = 1, Rank = 3, Pts = 15000, Vang = 500, NuOa = 1 },
            new AwardTier { LTier = 2, Rank = 4, Pts = 30000, Vang = 1300, NuOa = 4 },
            new AwardTier { LTier = 3, Rank = 5, Pts = 60000, Vang = 2500, NuOa = 10 },
            new AwardTier { LTier = 4, Rank = 6, Pts = 100000, Vang = 4000, NuOa = 20 },
            // Lôi Hổ Dũng Sĩ (bậc 11, nhánh DũngSĩ): cửa hàng 3029 mở bằng Huân chương anh hùng (item_yx_shop.lua), mỗi món 180 Huân chương và
            // 4.444 vàng (equip_shop_exchange 30881, VMoney 1;44440000), không cần quân hàm để đổi; mặc cần 120.000 công trạng [Đ: bày ở bàn đổi thưởng]
            new AwardTier { LTier = 11, Branch = "DũngSĩ", Vang = 4444, Hc = 180 },
        };
        public static AwardTier AwardOf(ItemTpl t) => t == null ? null : Array.Find(AWARD, a => a.LTier == t.LTier && (a.Branch == null || a.Branch == t.LBranch));
        /// <summary>Giá vàng JX2 quy sang Đồng như cửa hàng NPC (Pay(vàng × 10.000) đồng JX2, đồng JX2 × HanhCuoc.JX)</summary>
        public static double AwardMoney(AwardTier a) => a.Vang * 10000 * HanhCuoc.JX;
        /// <summary>Mã "NPC" của bàn đổi thưởng mở bằng lệnh chat (không cần đứng gần ai); ở NPC báo danh cũng đổi được</summary>
        public const string AWARD_NPC = "ct_doi";
        /// <summary>
        /// NPC báo danh ở Biện Kinh theo server (script 中原一区/汴京/npc): Triệu Diên Niên nhận phe Tống (赵延年.lua, g_nNpcCamp = SONG_ID,
        /// bản Việt gọi là Tiểu Phương), Tiêu Viễn Lâu nhận phe Liêu (萧远楼.lua, LIAO_ID, bản Việt gọi Tiểu Ngọc); tên, model, chỗ đứng đã có
        /// trong Jx2Maps (jx200_27, jx200_28). Báo danh, chọn phe lần đầu và đổi thưởng chiến trường (battleaward.lua) ở hai NPC này
        /// </summary>
        public const string SIGNUP_TONG = "jx200_27", SIGNUP_LIEU = "jx200_28";
        /// <summary>NPC báo danh của phe (chưa chọn phe thì NPC phe Tống)</summary>
        public static string SignupOf(string side) => side == Points.SIDE_LIEU ? SIGNUP_LIEU : SIGNUP_TONG;
        /// <summary>Phe mà NPC báo danh nhận; null nếu không phải NPC báo danh</summary>
        public static string CampOfNpc(string npcId) => npcId == SIGNUP_TONG ? Points.SIDE_TONG : npcId == SIGNUP_LIEU ? Points.SIDE_LIEU : null;

        public static Pt CampOf(string side) => side == Points.SIDE_LIEU ? CAMP_LIEU : CAMP_TONG;
        public static string Other(string side) => side == Points.SIDE_LIEU ? Points.SIDE_TONG : Points.SIDE_LIEU;
    }
}
