// Chuỗi nhiệm vụ JX2 "Tây Bắc" (西北区), đoạn 01 tới 28 (docs/thiet-ke/nhiem-vu-tay-bac-phai.md, chủ dự án giao 28/12/2026). Theo server JX2
// offline: script/task/world/xibei/task_main.lua (biến TASK_XB_ID 2030 bước 0 tới 39 cho đoạn chung 01 tới 08; TASK_XB_ID_01 2031 bước 1 tới
// 68 cho nhánh 1, đoạn 09 tới 23; TASK_XB_ID_02 2032 bước 1 tới 21 cho nhánh 2, đoạn 24 tới 28), NPC ở script/中原一区/汴京/npc/寇准.lua (nhận khi
// cấp từ 70), script/西北区/*/npc/, script/中原二区/{鬼门回廊,天师秘境}/npc/, chỗ đứng trong script/global/autoexec.lua dòng 1265 tới 1358; quái
// của bước ở settings/trigger/kill.txt dòng 1220 tới 1241, tỉ lệ rơi ở xibei/task_trigger.lua (g_probability 5, 10, 15 phần trăm); đồ tặng ở
// xibei/task_award.lua (give_zb_award, give_ss_award, give_wp_award).
// Mỗi lần task_main.lua gọi GivePlayerAward("Award_XB_nn", "Easy") ở một NPC là một lần trả việc ở đây: kinh nghiệm = Exp_Award_List × 2 cộng
// world_task_exp.ini [xibei] của mọi lần GivePlayerExp từ lần trả trước tới lần này (kể cả các lần gặp người không có GivePlayerAward); danh vọng
// = Reputation_Award_List × 4, cố định (QuestDef.FameFix); tiền 0 vì GivePlayerAward tắt Earn. Bảy lần GivePlayerAward nằm trong OnDeath của
// thủ lĩnh (兵马俑统领, 爪王, 镇墓兽, 镇墓将军, 独行老驼 qua Viên Phi Vân, 娃娃杀手, 西夏法王): danh vọng cộng ngay khi hạ (QuestStep.Fame),
// kinh nghiệm cộng vào lần trả kế tiếp (nhiem-vu-jx2.md mục 6). Sau đoạn 08 hai nhánh chạy song song như server: nhánh 1 nhận ở Thác Bạt Hoằng,
// nhánh 2 ở Âu Dương Họa; Tôn Phương Nhân chỉ đưa phương thuốc giả (bước 50 sang 51) khi nhánh 2 đã xong (QuestDef.After2). QuestsJx2 nối QUESTS,
// NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham chiếu Quests, World hay QuestsJx2 trong phần khởi tạo.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2TayBac
    {
        public const string ARC = "Tây Bắc";
        public const string FIRST = "xb1", LAST = "xb48";
        /// <summary>Việc cuối của đoạn chung (01 tới 08), đầu và cuối nhánh 1 (đoạn 09 tới 23), đầu và cuối nhánh 2 (đoạn 24 tới 28)</summary>
        public const string COMMON_LAST = "xb17", B1_FIRST = "xb18", B1_LAST = "xb48", B2_FIRST = "xb49", B2_LAST = "xb57";
        /// <summary>Cấp nhận việc đầu (寇准.lua: nXbValue == 0 and nLevel >= 70)</summary>
        public const double LVL = 70;
        /// <summary>
        /// NPC dựng thêm (QuestsJx2.NPCS): Âu Dương Họa ở Phụng Tường phủ (AddNpc 500, 1727, 3262, mẫu 张择端), Tiểu nhị (507, 1660, 3293, mẫu 吐蕃小二)
        /// và Tôn Nhị Liên (507, 1649, 3293, mẫu 普通少年男1) ở quán trọ Long Môn trấn
        /// </summary>
        public const string ADH = "jx500_adh", TIEU_NHI = "jx507_tn", TNL = "jx507_tnl";
        /// <summary>Xa Luân Bá Vương ở Long Môn trấn (507, 1791, 3173), Diệp Lão ở Phụng Tường phủ (500, 1808, 3125, mẫu 北方老人2), Diệp Tử Thu ở Côn
        /// Lôn (509, 1551, 3214, mẫu 昆仑男弟子)</summary>
        public const string XLBV = "jx507_xlbv", DIEP_LAO = "jx500_diep", DTT = "jx509_dtt";
        /// <summary>Triệu Tử Bình ở Côn Lôn (509, 1432, 3305, mẫu 昆仑男弟子)</summary>
        public const string TTB = "jx509_ttb";
        /// <summary>Thác Bạt Hoằng (500, 1808, 2994, mẫu 北方男性3), Tư Mã Minh Phong (500, 1600, 3157, mẫu 明教教主 司马鸣风) ở Phụng Tường phủ</summary>
        public const string TBH = "jx500_tbh", TMMP = "jx500_tmmp";
        /// <summary>Bộ đầu Phụng Tường (捕头, bảng tìm đường)</summary>
        const string BO_DAU = "jx500_16";
        /// <summary>Khấu Chuẩn, Bách Hiểu Sinh ở Biện Kinh (bảng tìm đường)</summary>
        const string KHAU = "jx200_36", BHS = "jx200_50";
        // Quái của bước (Jx2Npcs): Bắc Phụng Tường jx504 Yêu cơ Ba Tư dựng bằng mẫu Tả hộ pháp jxm_86, Tây Vực Hàn Phụ bằng mẫu Hồng bào sứ giả jxm_89
        // (npc_replace_name); Long Môn trấn jx507 Nhất Phẩm Đường Mật Sứ jxm_1421, Cao thủ quan ngoại jxm_1422; Nam Phụng Tường jx501 Tây Bắc Tráng
        // Hán jxm_1419
        // Cổ Dương động 1 jx511: Âm Nhật Sứ, Minh Nguyệt Sứ (kill.txt 1224, 1225) dựng bằng mẫu Hữu hộ pháp jxm_90, Hắc bào sứ giả jxm_91 như cặp
        // Tả hộ pháp, Hồng bào sứ giả ở Bắc Phụng Tường [Đ]; Quang Minh đỉnh jx508 Nam đệ tử jxm_94
        const string BPT = "jx504", LMT = "jx507", NPT = "jx501", CDD = "jx511", QMD = "jx508";
        // Map của hai nhánh: Tần Lăng jx503, Dược Vương cốc jx505, Mê cung sa mạc jx506, Dược Vương động jx510, Cổ Dương động 2 jx512, Hoàng Lăng mộ
        // thất tầng 1 jx513 và tầng 2 jx514, Quỷ Môn Hồi Lang jx328, Thiên sư bí cảnh jx329 (天师秘境)
        const string TL = "jx503", DVC = "jx505", MCSM = "jx506", DVD = "jx510", CDD2 = "jx512", HL1 = "jx513", HL2 = "jx514", QMHL = "jx328", TSBC = "jx329";
        /// <summary>
        /// NPC dựng thêm cho hai nhánh (autoexec.lua AddXiBei, đổi bằng npc_spot.py --cell): Ân Minh ở Quang Minh đỉnh (508, 1691, 2962), Thương nhân Ba
        /// Tư (500, 1686, 3252), Đường Hồ Lô (500, 1675, 3168), Tôn Phương Nhân (500, 1807, 3045), Liễu Tùng Vân (500, 1717, 2986), Đường Thiên Thiên
        /// (500, 1768, 3256) ở Phụng Tường phủ
        /// </summary>
        public const string AN_MINH = "jx508_anminh", BA_TU = "jx500_batu", DHL = "jx500_dhl", TPN = "jx500_tpn", LTV = "jx500_ltv", DTTH = "jx500_dtth";
        /// <summary>
        /// Lưu Tam ở Dược Vương cốc (505, 1482, 2996), Dược thất thủ vệ ở Dược Vương động (510, 1571, 2856), Thủ mộ nhân ở Hoàng Lăng tầng 1 (513, 1591,
        /// 3178), Thủ mộ Tướng quân ở tầng 2 (514, 1725, 2866 theo bảng NPC client), Ngũ Hành Trận Sứ (506, 1325, 2715) và Bạch Thiên Thành (506, 1552,
        /// 2665) ở Mê cung sa mạc
        /// </summary>
        public const string LUU_TAM = "jx505_luutam", DTTV = "jx510_dttv", TMN = "jx513_tmn", TMTQ = "jx514_tmtq", NHTS = "jx506_nhts", BTT = "jx506_btt";
        /// <summary>Đệ Tử Côn Lôn ở Quỷ Môn Hồi Lang, Thiên sư bí cảnh, Cổ Dương động 2 (đã có ở Jx2Maps, dùng chung với chuỗi Hỏa Phụng)</summary>
        const string DTCL_QM = "jx328_dtcl", DTCL_TS = "jx329_dtcl", DTCL_CD = "jx512_dtcl";
        /// <summary>Vật phẩm kỹ năng sống Đường Thiên Thiên đòi (other.txt 2/9/4, 2/2/47): game chưa có kỹ năng sống nên bán ở Ngự Các khóa (Shops.NGU_CAC_QUEST)</summary>
        public const string LANH_TRUNG_TO = "lanh_trung_to", DA_SU_TU = "da_su_tu";
        /// <summary>Đồ tặng (xibei_task_award.lua tZbAward, tSsAward, tWqAwardOne, tWqAwardTwo): vũ khí dòng Phong theo đường tu luyện (Award 11),
        /// quần Chỉ Trần Trang (26), áo Thừa Ảnh Y (34), mũ Khinh Vân Thúc (44), vũ khí dòng Tinh (49), trang sức Đằng Giao Bích (59), Khởi Phượng Ngọc
        /// (64); bản nam, bản nữ của game</summary>
        public static readonly string[] TPL_VK1 = { "3_2510", "8_2510", "0_2510", "1_2510", "2_2510", "10_2510", "0_2511", "5_2510", "2_2511", "9_2510", "6_2510", "4_2510", "7_2510", "11_2510" };
        public static readonly string[] TPL_QUAN = { "101_2600", "101_2601", "101_2602", "101_2603" }, TPL_AO = { "100_2604", "100_2605", "100_2606", "100_2607" },
            TPL_MU = { "103_2608", "103_2609", "103_2610", "103_2611" }, TPL_DGB = { "102_2612" }, TPL_KPN = { "102_2613" },
            TPL_VK = { "3_2520", "8_2520", "0_2520", "1_2520", "2_2520", "10_2520", "0_2521", "5_2520", "2_2521", "9_2520", "6_2520", "4_2520", "7_2520", "11_2520" };
        /// <summary>Bách Thảo mật tịch, server tặng ở lần trả cuối nhánh 1 (AddItem(0,107,156))</summary>
        public const double BOOK_BACH_THAO = 156;

        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Thủ lĩnh hiện ra ở bãi `mob` (cao hơn bãi 2 cấp)</summary>
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestStep Boss(string map, string mob, string name, string say = null, double fame = 0) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say, Fame = fame };
        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Give(string npc, string item, double need, string say = null) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        /// <summary>Một lần trả việc ứng với một lần GivePlayerAward của server: xp, fame đúng số server; cấp nhận 70 cho cả đoạn</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double xp, double fame, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = LVL, Xp = xp, Gold = 0, FameFix = fame, Text = text, Done = done, Steps = steps };

        /// <summary>Thêm cấp nhận riêng (bước server có kiểm cấp: Liễu Tùng Vân 72, Diệp Tử Thu 85), việc nhánh kia phải xong, đồ tặng, mật tịch tặng</summary>
        static QuestDef With(QuestDef q, double lvl = 0, string after2 = null, string[] tpl = null, double book = 0)
        {
            if (lvl > 0) q.Lvl = lvl; q.After2 = after2; q.Tpl = tpl; if (book > 0) q.Book = book; return q;
        }

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // Bước 0, 1 ở Khấu Chuẩn, bước 2 ở Bách Hiểu Sinh: Award_XB_01 (25.000 × 2, danh vọng 2,5 × 4) cộng xixiafengbo 816.000
            Q("xb1", null, KHAU, BHS, "Tây Hạ ám dũng", 866000, 10,
                "Gần đây ta nhận được tin báo, Tây Hạ đang liên hệ mật thiết với nước Liêu. Tây Hạ đã âm thầm điều động thành viên Nhất Phẩm Đường ở Trung Nguyên đối phó với đại Tống. Trường Ca Môn ắt đã nắm thông tin về động thái của Tây Hạ, ngươi hãy tới gặp Bách Hiểu Sinh ở Biện Kinh, hỏi xem Trường Ca Môn có thể giúp được gì không.",
                "Chuyện này Trường Ca Môn ta cũng có nghe qua, và ở Phụng Tường dò thám được có người Tây Hạ đang ẩn nấp. Đại Tống gặp nạn, Trường Ca Môn ta lẽ nào lại ngồi yên? Âu Dương Họa đang ở Phụng Tường, thiếu hiệp mang chỉ thị của ta đến gặp ông ấy.",
                new List<QuestStep>()),
            // Bước 3, 4 ở Âu Dương Họa: một bộ y phục Yêu cơ Ba Tư và một bộ của Tây Vực Hàn Phụ ở Bắc Phụng Tường (kill.txt 1220, 1221, rơi 5%);
            // Award_XB_02 (50.000 × 2, 5 × 4) cộng fengxiang 816.000 (lúc nhận ở Âu Dương Họa) và bosihua 1.632.000
            Q("xb2", "xb1", BHS, ADH, "Giai nhân Tây Vực", 2548000, 20,
                "Âu Dương Họa đang ở Phụng Tường, mau đi tìm ông ta. [Âu Dương Họa mải vẽ tranh, muốn xem phục sức của thiếu nữ Tây Vực] Ngươi đến phía Bắc thành lấy bộ y phục của người đẹp Ba Tư và người đàn bà Tây Vực, ta sẽ vẽ nên bức tranh giai nhân tuyệt đẹp.",
                "Tuyệt, thiếu nữ Tây Vực quả nhiên là khác với thiếu nữ Trung Nguyên. [Đọc thư chỉ thị của Trường Ca Môn] Chuyện đại sự này liên quan đến giang sơn xã tắc của Đại Tống, sao ngươi không nói sớm? Gần Long Môn trấn gần đây có sự xuất hiện của người Tây Hạ, ta nghi ngờ là Nhất Phẩm Đường Mật Sứ đang hoạt động.", new List<QuestStep>
            {
                Collect(BPT, "jxm_86", "Y phục Yêu cơ Ba Tư", 1, 0.05),
                Collect(BPT, "jxm_89", "Y phục Tây Vực Hàn Phụ", 1, 0.05, "Đã có đủ hai bộ y phục. Mang về Phụng Tường cho Âu Dương Họa."),
            }),
            // Bước 4, 5: Nhất Phẩm Đường lệnh bài từ Nhất Phẩm Đường Mật Sứ ở Long Môn trấn (kill.txt 1222, rơi 5%); Award_XB_03 (62.500 × 2, 6 × 4)
            // cộng yipintang 1.632.000
            Q("xb3", "xb2", ADH, null, "Nhất Phẩm Đường lệnh bài", 1757000, 24,
                "Long Môn trấn là một thị trấn nhỏ ở phía Tây, ra khỏi Tây thành là thấy. Ngươi đến đó điều tra xem có hành tung của nhân sĩ Nhất Phẩm Đường không, xem có thể thu được chứng cứ nào không. Phải cẩn thận, ta đợi tin nhé!",
                "Không ngoài dự kiến, quả thực là người của Tây Hạ Nhất Phẩm Đường, Nhất Phẩm Đường Mật Sứ chuyên thu thập tình báo trong âm thầm. Mật thám Tôn Nhị Liên ta phái đi hiện ở Long Môn trấn, không biết hắn có phát hiện gì mới không?", new List<QuestStep>
            {
                Collect(LMT, "jxm_1421", "Nhất Phẩm Đường lệnh bài", 1, 0.05, "Tìm được Nhất Phẩm Đường lệnh bài trên người Mật Sứ. Về Phụng Tường báo cho Âu Dương Họa."),
            }),
            // Bước 5 tới 8: Tôn Nhị Liên say mèm ở quán trọ Long Môn, tiểu nhị cần 10 thuốc tỉnh rượu từ Tây Bắc Tráng Hán ở Nam Phụng Tường (kill.txt
            // 1223, rơi 15%); Award_XB_04 (75.000 × 2, 7,5 × 4) cộng longmenkezhan 729.600, mizui 729.600, xingjiuyao 2.188.800
            Q("xb4", "xb3", ADH, TIEU_NHI, "Tình khốn khách sạn", 3798000, 30,
                "Tôn Nhị Liên được phái đến quán trọ Long Môn ở Long Môn trấn để thu thập tình báo, hắn nhất định có thêm thông tin.",
                "Đủ thuốc tỉnh rượu rồi, để tiểu nhị đỡ khách quan dậy cho uống. Khách quan đợi một lát, xem anh ta tỉnh chưa.", new List<QuestStep>
            {
                Talk(TNL, "Tôn Nhị Liên say mèm, nói không ra lời. Tìm tiểu nhị quán trọ hỏi cách giải rượu."),
                Talk(TIEU_NHI, "Tiểu nhị: thuốc tỉnh rượu trong quán hết rồi, khách quan đến phủ nam tìm Tây Bắc tráng sĩ lấy 10 phần thuốc tỉnh rượu đưa cho ta."),
                Collect(NPT, "jxm_1419", "Thuốc tỉnh rượu", 10, 0.15, "Đã có 10 phần thuốc tỉnh rượu. Mang về quán trọ Long Môn cho tiểu nhị."),
            }),
            // Bước 8 tới 10: Tôn Nhị Liên tỉnh mà vẫn ngẩn ngơ, tiểu nhị kể bệnh tương tư; Award_XB_05 (25.000 × 2, 2,5 × 4) cộng wujikeshi 729.600
            Q("xb5", "xb4", TIEU_NHI, null, "Tương tư vô phương", 779600, 10,
                "Đã sai tiểu nhị cho Tôn Nhị Liên uống thuốc tỉnh rượu, hãy xem anh ta tỉnh chưa.",
                "Tôn Nhị Liên mắc bệnh tương tư bà chủ quán, ngày ngày uống rượu giải sầu. Khách quan đi hỏi Âu Dương Họa xem bệnh tương tư phải chữa thế nào.", new List<QuestStep>
            {
                Talk(TNL, "Tôn Nhị Liên tỉnh rồi mà vẫn ngẩn ngơ, hỏi gì cũng không đáp. Hỏi tiểu nhị xem anh ta bị gì."),
            }),
            // Bước 10 tới 14: Âu Dương Họa bảo xin vật tùy thân của bà chủ quán, tiểu nhị chỉ chỗ Xuân Thập Tam Nương ở đông bắc Long Môn trấn, hạ
            // bà ta (春十三娘.lua OnDeath, bước 12 sang 13) rồi đem chiếc yếm cho Tôn Nhị Liên; Award_XB_06 (500.000 × 2, 25 × 4) cộng laobanniang
            // 2.016.000 (lúc tiểu nhị chỉ chỗ bà chủ) và dudou 672.000
            Q("xb6", "xb5", TIEU_NHI, TNL, "Xuân Thập Tam Nương", 3688000, 100,
                "Đi hỏi Âu Dương Họa, bệnh tương tư của Tôn Nhị Liên phải chữa thế nào.",
                "[Tôn Nhị Liên ôm chiếc yếm, tỉnh hẳn] Đa tạ thiếu hiệp! Ta nghe được ở quán, Nhất Phẩm Đường đang chiêu mộ cao thủ quan ngoại ở Long Môn trấn, chắc chắn có âm mưu. Thiếu hiệp đi điều tra xem bọn cao thủ ấy có manh mối gì không.", new List<QuestStep>
            {
                Talk(ADH, "Âu Dương Họa: tâm bệnh phải dùng tâm dược, xin được vật tùy thân của bà chủ quán thì Tôn Nhị Liên sẽ tỉnh. Quay lại Long Môn trấn hỏi tiểu nhị tung tích bà chủ."),
                Talk(TIEU_NHI, "Tiểu nhị: bà chủ Xuân Thập Tam Nương ở phía đông bắc Long Môn trấn, tính khí dữ dằn lắm."),
                Boss(LMT, "jxm_1422", "Xuân Thập Tam Nương", "Xin đắc tội với cô nương. Mau đem chiếc yếm giao cho Tôn Nhị Liên để giải nỗi sầu tương tư."),
            }),
            // Bước 14, 15: thư mời của Nhất Phẩm Đường từ Cao thủ quan ngoại ở Long Môn trấn (kill.txt 1241, rơi 5%); Award_XB_07 (62.500 × 2, 6 × 4)
            // cộng yipintangzhuangda 672.000
            Q("xb7", "xb6", TNL, null, "Cao thủ quan ngoại", 797000, 24,
                "Đi đến Long Môn trấn, điều tra cao thủ quan ngoại xem có manh mối về Nhất Phẩm Đường không.",
                "Thư mời của Nhất Phẩm Đường! Bọn chúng chiêu binh mãi mã khắp quan ngoại, Nhất Phẩm Đường sắp có âm mưu lớn. Thiếu hiệp mau về Phụng Tường báo cho Âu Dương Họa biết.", new List<QuestStep>
            {
                Collect(LMT, "jxm_1422", "Thư mời Nhất Phẩm Đường", 1, 0.05, "Lấy được thư mời của Nhất Phẩm Đường. Về báo cho Tôn Nhị Liên."),
            }),
            // Bước 15, 16 ở Âu Dương Họa: Award_XB_08 (25.000 × 2, 2,5 × 4) cộng qianru 672.000
            Q("xb8", "xb7", TNL, ADH, "Chiêu binh mãi mã", 722000, 10,
                "Biết Nhất Phẩm Đường sắp có âm mưu lớn, hãy mau về Phụng Tường báo cho Âu Dương Họa biết.",
                "Nhất Phẩm Đường chiêu mộ cao thủ quan ngoại, ắt muốn tiềm nhập Trung Nguyên. Việc này phải tìm người trong giới lục lâm Tây Bắc hỏi cho rõ, thiếu hiệp đi tìm Xa Luân Bá Vương!",
                new List<QuestStep>()),
            // Bước 16 tới 20 (đoạn 05): Xa Luân Bá Vương nhận lời giới thiệu vào Nhất Phẩm Đường nếu cứu được Sát Thủ Oa Oa khỏi tay Lục Phiến Môn; Âu
            // Dương Họa chỉ sang Bách Hiểu Sinh, Bách Hiểu Sinh đưa Pháo hiệu Lục Phiến Môn để gặp bộ khoái Viên Phi Vân ở Bắc Phụng Tường (Map_Data
            // của task_head.lua, 12 chỗ quanh 160–197, 176–196); Award_XB_09 (25.000 × 2, 2,5 × 4) cộng jiaoruyipintang, citanjimi,
            // bukuaiyuanyunfei, haoxi (mỗi khóa 672.000)
            Q("xb9", "xb8", ADH, DIEP_LAO, "Trần Thương ám độ", 2738000, 10,
                "Muốn biết Nhất Phẩm Đường tiềm nhập Trung Nguyên ra sao, phải có người lẫn vào trong chúng. Xa Luân Bá Vương ở Long Môn trấn là người của giới lục lâm Tây Bắc, thiếu hiệp đi tìm hắn.",
                "Viên bộ khoái đã dặn rồi phải không? Đạn khói lão có đây, khách quan cứ cầm lấy. Chỉ xin khách quan giúp lão một việc nhỏ: con trai lão là Diệp Tử Thu đang tu luyện trên Côn Lôn, đã lâu chưa về nhà.", new List<QuestStep>
            {
                Talk(XLBV, "Xa Luân Bá Vương: muốn vào Nhất Phẩm Đường thì cứu Sát Thủ Oa Oa ra khỏi nhà lao Lục Phiến Môn trước đã. Về Phụng Tường tìm Âu Dương Họa hỏi vị trí nhà lao Lục Phiến Môn."),
                Talk(ADH, "Âu Dương Họa: nhà lao Lục Phiến Môn canh giữ cẩn mật, Bách Hiểu Sinh quen biết rộng, hãy đến Biện Kinh nhờ ông ấy giúp đỡ."),
                Talk(BHS, "Bách Hiểu Sinh: bộ khoái Viên Phi Vân của Lục Phiến Môn là người quen cũ, cầm Pháo hiệu Lục Phiến Môn đến Bắc Phụng Tường đốt lên là gặp được hắn."),
                Look(BPT, "Pháo hiệu Lục Phiến Môn", 1, "jxm_86", "Viên Phi Vân: Sát Thủ Oa Oa sắp bị giải qua Bắc Phụng Tường, muốn cướp ngục thì cần đạn khói. Đến Phụng Tường tìm thương nhân Diệp Lão mua đạn khói."),
            }),
            // Bước 20 tới 22: Diệp Lão gửi thư và gói đồ cho con trai Diệp Tử Thu ở Côn Lôn; Award_XB_10 (25.000 × 2, 2,5 × 4) cộng jiashu 672.000
            Q("xb10", "xb9", DIEP_LAO, DTT, "Gia thư", 722000, 10,
                "Mang thư và gói đồ cho Diệp Tử Thu con trai Diệp Lão đang tu luyện trên Côn Lôn phái.",
                "Thư của cha ta? Đa tạ thiếu hiệp đường xa mang tới. Phiền thiếu hiệp báo cho cha ta biết, chờ làm xong việc ta sẽ về nhà một chuyến.",
                new List<QuestStep>()),
            // Bước 22 tới 25: Diệp Lão đưa Yên Mạc Đạn, cướp ngục ở chỗ Viên Phi Vân (đánh bại Viên Bộ Đầu, task_005_08), cứu Sát Thủ Oa Oa rồi về
            // Xa Luân Bá Vương phục mệnh; Award_XB_11 (750.000 × 2, 25 × 4) cộng yanwudan 672.000, jieqiu 1.344.000, vũ khí dòng Phong (give_wp_award(11))
            With(Q("xb11", "xb10", DTT, XLBV, "Kiếp tù", 3516000, 100,
                "Giúp Diệp Tử Thu báo cho Diệp Lão, chờ làm xong việc sẽ về nhà một chuyến.",
                "Sát Thủ Oa Oa đã ra khỏi nhà lao rồi à? Khá lắm, ta không nhìn lầm người. Ngươi nghỉ ngơi một chút, ta còn việc thứ hai giao cho ngươi.", new List<QuestStep>
            {
                Talk(DIEP_LAO, "Diệp Lão: đa tạ khách quan báo tin. Đây là Yên Mạc Đạn, theo bản đồ mà Viên Bộ Đầu giao cho đi cướp ngục."),
                Boss(BPT, "jxm_89", "Viên Bộ Đầu", "A?! Là đạn khói! Có người cướp ngục! Đã cứu Sát Thủ Oa Oa, tìm Xa Luân Bá Vương phục mệnh."),
            }), tpl: TPL_VK1),
            // Bước 25 tới 29 (đoạn 06): Xa Luân Bá Vương muốn biết chuyện Trường Sinh Bất Lão đơn, Diệp Tử Thu chỉ sang sư huynh Triệu Tử Bình, Triệu Tử
            // Bình cần 10 lưu huỳnh của Âm Nhật Sứ ở Cổ Dương động 1 (kill.txt 1224, rơi 15%); Award_XB_12 (100.000 × 2, 10 × 4) cộng diergekaoyan
            // 735.840, jiazhuangrumen 735.840, anrishi 2.208.000
            Q("xb12", "xb11", XLBV, TTB, "Trường sinh bất lão đơn", 3879680, 40,
                "Nghe nói Côn Lôn phái đang luyện Trường Sinh Bất Lão đơn, Nhất Phẩm Đường rất muốn có thứ này. Ngươi tìm Diệp Tử Thu thám thính tình hình Trường Sinh Bất Lão đơn.",
                "Đủ 10 lưu huỳnh rồi. Lò đơn còn thiếu tiêu thạch, phải có cả hai mới luyện được.", new List<QuestStep>
            {
                Talk(DTT, "Diệp Tử Thu: việc luyện đơn do sư huynh Triệu Tử Bình trông coi. Tìm Triệu Tử Bình hỏi về việc gia nhập Côn Lôn phái và việc chế luyện đơn dược."),
                Talk(TTB, "Triệu Tử Bình: muốn giúp luyện đơn thì đến Tầng 1 Cổ Dương động, lấy 10 lưu huỳnh từ tay Âm Nhật Sứ."),
                Collect(CDD, "jxm_90", "Lưu huỳnh", 10, 0.15, "Đã có 10 lưu huỳnh. Mang về Côn Lôn cho Triệu Tử Bình."),
            }),
            // Bước 29, 30: 10 tiêu thạch của Minh Nguyệt Sứ (kill.txt 1225, rơi 15%); Award_XB_13 (100.000 × 2, 10 × 4) cộng mingyueshi 2.208.000
            Q("xb13", "xb12", TTB, null, "Tiêu thạch Cổ Dương", 2408000, 40,
                "Đến tầng 1 Cổ Dương động, lấy 10 Tiêu thạch từ tay Minh Nguyệt Sứ.",
                "Lưu huỳnh, tiêu thạch đủ cả. Đan dược này thực ra chẳng phải trường sinh bất tử gì, chỉ là thứ thuốc kích thích sức lực trong chốc lát. Ngươi đến báo với Xa Luân Bá Vương về Trường sinh bất tử đơn.", new List<QuestStep>
            {
                Collect(CDD, "jxm_91", "Tiêu thạch", 10, 0.15, "Đã có 10 tiêu thạch. Mang về Côn Lôn cho Triệu Tử Bình."),
            }),
            // Bước 30, 31: báo Xa Luân Bá Vương; Award_XB_14 (25.000 × 2, 2,5 × 4) cộng busidan 735.840
            Q("xb14", "xb13", TTB, XLBV, "Bất tử kim đơn", 785840, 10,
                "Đến báo với Xa Luân Bá Vương về Trường sinh bất tử đơn.",
                "Hóa ra chỉ là thuốc lừa người! Khá lắm, ngươi làm việc chu đáo. Nghỉ ngơi đi, ta sẽ giao thử thách cuối cùng để ngươi được nhận vào Nhất Phẩm Đường.",
                new List<QuestStep>()),
            // Bước 31 tới 34 (đoạn 07): đánh bại Di Tu Đại Hán ở Quang Minh đỉnh (虬须大汉.lua, bước 32 sang 33), về Xa Luân Bá Vương; Award_XB_15
            // (750.000 × 2, 25 × 4) cộng disanjianshi 1.471.680
            Q("xb15", "xb14", XLBV, null, "Di Tu Đại Hán", 2971680, 100,
                "Di Tu Đại Hán đang ở Quang Minh đỉnh, hãy đến đó đánh bại hắn để có cách gia nhập Nhất Phẩm Đường.",
                "Đánh bại được Di Tu Đại Hán, ngươi đủ tư cách vào Nhất Phẩm Đường rồi. Nghe nói Viên bộ khoái lần trước bị thương nặng, ngươi đến nha môn phủ Phụng Tường hỏi thăm xem sao.", new List<QuestStep>
            {
                Boss(QMD, "jxm_94", "Di Tu Đại Hán", "Đã đánh bại Di Tu Đại Hán. Về Long Môn trấn báo cho Xa Luân Bá Vương."),
            }),
            // Bước 34 tới 36: Bộ đầu nha môn Phụng Tường đưa thuốc của Lục Phiến Môn, đem cho Viên Phi Vân ở Bắc Phụng Tường (Map_Data, như xb9);
            // Award_XB_16 (25.000 × 2, 2,5 × 4) cộng tiexueernv 735.840; trả ở Xa Luân Bá Vương, người kế tiếp của server [Đ]
            Q("xb16", "xb15", XLBV, XLBV, "Thiết huyết nhi nữ", 785840, 10,
                "Đến nha môn phủ Phụng Tường hỏi thăm thương tích của Viên Bộ khoái.",
                "Ngươi về rồi à. Từ nay ngươi là người của Nhất Phẩm Đường, bắt đầu hành động đi!", new List<QuestStep>
            {
                Talk(BO_DAU, "Bộ đầu: Viên bộ khoái bị thương vẫn chưa về nha môn. Đây là thuốc của Lục Phiến Môn, phiền thiếu hiệp mang đến Bắc Phụng Tường cho hắn."),
                Look(BPT, "Thuốc của Lục Phiến Môn", 1, "jxm_86", "Viên Phi Vân nhận thuốc: đa tạ thiếu hiệp. Ngươi đến chỗ Xa Luân Bá Vương, bắt đầu hành động gián điệp của mình tại Nhất Phẩm Đường!"),
            }),
            // Bước 36 tới 39 (đoạn 08): Xa Luân Bá Vương sai hỏi Thác Bạt Hoằng việc điều tra Quang Minh đỉnh, Thác Bạt Hoằng nhờ đem Mật dược Nhất Phẩm
            // Đường cho Tư Mã Minh Phong; Award_XB_17 (50.000 × 2, 2,5 × 4) cộng xixiayongshi, dishou (mỗi khóa 685.440). Bước 39 rẽ sang hai nhánh
            // chạy song song: nhánh 1 (TASK_XB_ID_01) từ xb18 ở Thác Bạt Hoằng, nhánh 2 (TASK_XB_ID_02) từ xb49 ở Âu Dương Họa
            Q("xb17", "xb16", XLBV, TMMP, "Kỳ phùng địch thủ", 1470880, 10,
                "Đến Phụng Tường, hỏi Thác Bạt Hoằng về tiến triển nhiệm vụ điều tra ở Quang Minh đỉnh.",
                "Mật dược của Nhất Phẩm Đường? Thác Bạt Hoằng có lòng rồi. Thiếu hiệp chuyển lời đến Thác Bạt Hoằng giúp ta, đồng thời có thể tìm Âu Dương Họa tiền bối hỏi thăm về ta.", new List<QuestStep>
            {
                Talk(TBH, "Thác Bạt Hoằng: ngươi giúp ta đem Mật dược Nhất Phẩm Đường đến cho Tư Mã Minh Phong, đồng thời chiêm ngưỡng phong thái của vị đại hiệp này."),
            }),
            /* ---------------- Nhánh 1 (TASK_XB_ID_01), đoạn 09 tới 23: Thác Bạt Hoằng, Minh giáo, Tần Lăng, Dược Vương, Ngũ Hành Sứ ---------------- */

            // Đoạn 09 Quang Minh tả sứ. Bước 39 sang 1 ở Thác Bạt Hoằng (mingjiao 685.440), bước 1 sang 2 ở Ân Minh: Award_XB_18 (25.000 × 2, 2,5 × 4)
            // cộng putaomeijiu 685.440
            Q("xb18", "xb17", TBH, AN_MINH, "Quang Minh tả sứ", 1420880, 10,
                "Lần này Minh giáo trùng hưng Quang Minh đỉnh, Lý Nguyên Khánh nghi Minh giáo còn âm mưu khác. Người phụ trách xây dựng là Quang Minh tả sứ Ân Minh. Ngươi thay ta đến Quang Minh đỉnh, nghe nói Ân Minh hảo rượu, hãy bắt tay từ đây.",
                "Thiếu hiệp đoán hay lắm, ta chính là Ân Minh. Rượu nho Ba Tư ở Phụng Tường màu đỏ như máu, uống ngàn ly không say, tiếc là ta kẹt công vụ không đi mua được, đành ngồi đây nhìn rượu than thở.",
                new List<QuestStep>()),
            // Bước 2 sang 3 ở Thương nhân Ba Tư, 10 Rượu nho Bồ Đào từ Tây Bắc Yên Hán ở Nam Phụng Tường (kill.txt 1226, rơi 15%), bước 3 sang 4 ở Ân Minh:
            // Award_XB_19 (87.500 × 2, 9 × 4) cộng xibeiyanhan 2.056.800
            Q("xb19", "xb18", AN_MINH, null, "Rượu nho Ba Tư", 2231800, 36,
                "Rượu nho Ba Tư chỉ có ở chỗ thương nhân Ba Tư trong Phụng Tường phủ, mỗi lần chỉ có lượng hạn chế. Thiếu hiệp giúp ta mang về vài vò.",
                "Đúng là rượu nho Ba Tư, vị chua này mới là tinh túy. Không giấu ngươi, Si Hỏa giáo xưa nay không thiện chí với võ lâm Trung Nguyên, ta e trong đám đệ tử trên Quang Minh đỉnh có gian tế của chúng.", new List<QuestStep>
            {
                Talk(BA_TU, "Thương nhân Ba Tư: rượu Bồ Đào cất 12 năm của ta đã bị Tây Bắc Yên Hán mua hết rồi. Họ đi về phía nam Phụng Tường phủ, thiếu hiệp cứ đến đó xem họ có chịu nhượng lại không."),
                Collect(NPT, "jxm_1420", "Rượu nho Bồ Đào", 10, 0.15, "Đã có 10 vò rượu nho. Mang về Quang Minh đỉnh cho Ân Minh."),
            }),
            // Lệnh bài Si Hỏa giáo từ Gian tế Minh giáo ở Quang Minh đỉnh (kill.txt 1227, rơi 5%), bước 4 sang 5 ở Ân Minh: Award_XB_20 (100.000 × 2,
            // 10 × 4) cộng mingjiaojianxi 2.056.800
            Q("xb20", "xb19", AN_MINH, null, "Lệnh bài Si Hỏa giáo", 2256800, 40,
                "Ta dám khẳng định trong giáo có gian tế, các đệ tử trên Quang Minh đỉnh đều có kẻ ẩn nấp. Thiếu hiệp giúp ta điều tra đệ tử Minh giáo xem có manh mối của gian tế không.",
                "Ra là Si Hỏa giáo đang gây chuyện. Nơi này cách tổng đàn rất xa, nếu chúng xúi giục đệ tử tạo phản thì Quang Minh đỉnh nguy mất. Ta đã biết một số đệ tử có ý tạo phản.", new List<QuestStep>
            {
                Collect(QMD, "jxm_94", "Lệnh bài Si Hỏa giáo", 1, 0.05, "Tìm được lệnh bài Si Hỏa giáo trên người gian tế. Đưa cho Ân Minh xem."),
            }),
            // Hạ 30 Đệ tử Minh giáo (明教叛徒, kill.txt 1228), bước 6 sang 7 ở Ân Minh: Award_XB_21 (125.000 × 2, 12,5 × 4) cộng mingjiaopanduan 2.056.800
            Q("xb21", "xb20", AN_MINH, null, "Vị vũ trù mâu", 2306800, 50,
                "Ta cần ổn định lòng quân trong phân đà. Thiếu hiệp giúp ta tìm đệ tử Minh giáo trên Quang Minh đỉnh, hạ 30 tên để ngăn hành động của chúng, ta đi lo phòng bị.",
                "Đa tạ thiếu hiệp ra tay giúp Minh giáo thoát nguy. Bổn giáo không được Trung Nguyên chấp nhận, lập phân đà nơi hoang vắng này chỉ để giữ lực lượng tự vệ, khi nào rảnh ta sẽ uống với ngươi.", new List<QuestStep>
            {
                Kill(QMD, "jxm_95", 30, "Đã hạ 30 đệ tử Minh giáo phản loạn. Về báo cho Ân Minh."),
            }),
            // Bước 7 sang 8 ở Thác Bạt Hoằng: Award_XB_22 (25.000 × 2, 2,5 × 4) cộng qianyinhouguo 685.440
            Q("xb22", "xb21", AN_MINH, TBH, "Hồi báo Minh giáo", 735440, 10,
                "Về gặp Thác Bạt Hoằng báo cáo tình hình Minh giáo ở Quang Minh đỉnh.",
                "Minh giáo lập phân đà chỉ để tự vệ thì chuyện này xem như xong. Ngươi đến báo cho Xa Luân Bá Vương, ta rút khỏi chuyện này để chuẩn bị cuộc chiến với Tư Mã Minh Phong.",
                new List<QuestStep>()),
            // Đoạn 11 Đế vương chi mộ. Bước 8 sang 9 ở Xa Luân Bá Vương, bước 9 sang 10 ở Âu Dương Họa: Award_XB_23 (25.000 × 2, 2,5 × 4) cộng huangling
            // 8.750.000
            Q("xb23", "xb22", TBH, ADH, "Đế vương chi mộ", 8800000, 10,
                "Ngươi đến báo cho Xa Luân Bá Vương chuyện Minh giáo ở Quang Minh đỉnh.",
                "Tần Lăng là nơi cất giữ bí mật về Bản đồ Sơn Hà Xã Tắc, hèn chi thám tử của ta đều mất tích. Ta e thám tử đã bị Ám sát sứ của Nhất Phẩm Đường giết hại, thiếu hiệp đến Tần Lăng điều tra hành tung của chúng.", new List<QuestStep>
            {
                Talk(XLBV, "Xa Luân Bá Vương: phía đông Bắc Phụng Tường là Tần Lăng, tương truyền trong mộ có kho báu. Người trộm mộ mang theo Mặt nạ tơ vàng, ngươi tìm cách mang về 10 cái. (Nhất Phẩm Đường lại có âm mưu ở Tần Lăng, nên hỏi Âu Dương tiền bối trước đã.)"),
            }),
            // Hạ 30 Nhất Phẩm Đường Ám sát sứ ở Tần Lăng (kill.txt 1229, xong thì có Thư hàm mật thám Đại Tống), bước 11 sang 12 ở Âu Dương Họa:
            // Award_XB_24 (125.000 × 2, 12,5 × 4) cộng daomu 875.000
            Q("xb24", "xb23", ADH, null, "Ám sát sứ Tần Lăng", 1125000, 50,
                "Đến Tần Lăng hạ 30 Ám sát sứ của Nhất Phẩm Đường, xem trên người chúng có tin của thám tử Đại Tống không.",
                "Thư hàm này nói Nhất Phẩm Đường đã nắm được manh mối Bản đồ Sơn Hà Xã Tắc trong lăng. Trong lăng khói độc mù mịt, cần Mặt nạ tơ vàng để vào. Ngươi cứ làm việc Xa Luân Bá Vương giao, lấy mặt nạ dùng khi vào mộ, ta đi hỏi cao nhân trộm mộ.", new List<QuestStep>
            {
                Kill(TL, "jxm_1423", 30, "Đã hạ 30 Ám sát sứ, tìm được Thư hàm mật thám Đại Tống. Về Phụng Tường cho Âu Dương Họa xem."),
            }),
            // 10 Mặt nạ tơ vàng từ Kẻ đào mộ ở Tần Lăng (kill.txt 1230, rơi 15%), bước 12 sang 13 ở Xa Luân Bá Vương: Award_XB_25 (125.000 × 2, 12,5 × 4)
            // cộng jinsimianzhao 175.000
            Q("xb25", "xb24", ADH, XLBV, "Mặt nạ tơ vàng", 425000, 50,
                "Đến Tần Lăng hạ Kẻ đào mộ lấy 10 Mặt nạ tơ vàng cho Xa Luân Bá Vương, xem bước tiếp theo của hắn.",
                "Rất tốt. Trong mộ quá nguy hiểm nên giao cho Đoạn Tý và Tàn Thoái trong Thập đại Kim Cang đi làm. Ngươi đem 2 mặt nạ đến Tần Lăng cho chúng, chúng đợi ngoài lăng rồi.", new List<QuestStep>
            {
                Collect(TL, "jxm_1424", "Mặt nạ tơ vàng", 10, 0.15, "Đã có 10 Mặt nạ tơ vàng. Mang về Long Môn trấn cho Xa Luân Bá Vương."),
            }),
            // Đoạn 12 Đoạn Tý Tàn Thoái. Hạ Đoạn Tý, Tàn Thoái ở Tần Lăng (断臂.lua, 残腿.lua, bước 13 sang 14), bước 14 sang 15 ở Xa Luân Bá Vương:
            // Award_XB_26 (750.000 × 2, 25 × 4) cộng huanglingwai 5.250.000, quần Chỉ Trần Trang (give_zb_award(26))
            With(Q("xb26", "xb25", XLBV, null, "Đoạn Tý Tàn Thoái", 6750000, 100,
                "(Nếu Thập đại Kim Cang vào mộ ắt lấy được bản đồ. Chi bằng đến Tần Lăng hạ Đoạn Tý và Tàn Thoái, rồi nói chúng không chịu đeo mặt nạ nên trúng độc.)",
                "Sao? Chúng không đeo mặt nạ mà vào mộ? Đáng chết, đã dặn rồi mà vẫn chứng nào tật nấy. Ngươi không có lỗi. Mặt nạ này đem cho Thác Bạt Hoằng, để hắn phái người khác vào mộ.", new List<QuestStep>
            {
                Boss(TL, "jxm_1423", "Đoạn Tý", "Đã hạ Đoạn Tý, lấy được Nhất Phẩm Kim Cang Lệnh. Còn Tàn Thoái."),
                Boss(TL, "jxm_1423", "Tàn Thoái", "Đã hạ Tàn Thoái. Về Long Môn trấn báo cho Xa Luân Bá Vương."),
            }), tpl: TPL_QUAN),
            // Đoạn 13 Âm tuyệt cổ mộ. Bước 15 sang 16 ở Thác Bạt Hoằng, bước 16 sang 17 ở Tư Mã Minh Phong: Award_XB_27 (25.000 × 2, 2,5 × 4) cộng
            // lianggemianzhao 175.000
            Q("xb27", "xb26", XLBV, TMMP, "Tâm sự Tư Mã Minh Phong", 225000, 10,
                "Giao Mặt nạ tơ vàng cho Thác Bạt Hoằng.",
                "Tử Quân vợ ta vào Tần Lăng đã 18 năm chưa rõ sống chết. Nếu thiếu hiệp vào được mộ, chỉ nhờ ngươi điều tra tin của nàng, dù sống hay chết cũng báo cho ta biết.", new List<QuestStep>
            {
                Talk(TBH, "Thác Bạt Hoằng: Tư Mã Minh Phong cứ canh cánh chuyện Tần Lăng nên không tập trung đấu võ. Ngươi đem một mặt nạ cho hắn để hắn giải xong tâm nguyện mà quyết đấu với ta."),
            }),
            // Bước 17 sang 18 ở Âu Dương Họa (daomushijia 7.000.000), 18 sang 19 ở Liễu Tùng Vân (cấp 72), hạ 25 Võ vệ, 25 Hộ vệ tượng binh mã ở Hoàng
            // Lăng tầng 1 (kill.txt 1231, 1232), Thống lĩnh tượng binh mã hiện ra, hạ thì có Mô Kim Phù (兵马俑统领.lua: Award_XB_29, 1.000.000 × 2, 25 × 4),
            // bước 20 sang 21 ở Liễu Tùng Vân: Award_XB_28 (250.000 × 2, 12,5 × 4) cộng mojinfu 1.750.000
            With(Q("xb28", "xb27", TMMP, LTV, "Thống lĩnh tượng binh mã", 11250000, 50,
                "Nhờ thiếu hiệp vào mộ tìm tin của Tử Quân. (Âu Dương Họa từng dặn trước khi vào mộ hãy đến tìm ông ấy.)",
                "Mô Kim Phù! Ngươi hạ được Thống lĩnh tượng binh mã rồi sao? Muốn xuống tầng 2 còn phải phá phong thủy trận, cần Đoạn Thủy Chử và La Canh, mà hai thứ ấy lần trước ta bị người Tây Hạ cướp mất ở Dược Vương cốc.", new List<QuestStep>
            {
                Talk(ADH, "Âu Dương Họa: tượng binh mã trong mộ đã sống lại, ắt là sức mạnh của Bản đồ Sơn Hà Xã Tắc. Ở Phụng Tường có Liễu Tùng Vân hành nghề trộm mộ, tinh thông cơ quan, ngươi đi hỏi hắn."),
                Talk(LTV, "Liễu Tùng Vân: Tần Lăng chia hai tầng. Cổng xuống tầng 2 do Thống lĩnh tượng binh mã trấn giữ, phải hạ 25 Võ vệ và 25 Hộ vệ tượng binh mã ở tầng 1 thì hắn mới xuất hiện."),
                Kill(HL1, "jxm_361", 25, "Đã hạ 25 Võ vệ tượng binh mã."),
                Kill(HL1, "jxm_360", 25, "Đã hạ 25 Hộ vệ tượng binh mã. Thống lĩnh tượng binh mã sắp xuất hiện."),
                Boss(HL1, "jxm_361", "Thống lĩnh tượng binh mã", "Đã hạ Thống lĩnh tượng binh mã, nhận được Mô Kim Phù. Về Phụng Tường giao cho Liễu Tùng Vân.", 100),
            }), lvl: 72),
            // Đoạn 14 Nhập mộ chi tranh. 4 Đoạn Thủy Chử từ Tây Hạ Võ Sĩ (kill.txt 1233, rơi 10%), 1 La Canh từ Tây Hạ Dũng Sĩ (1234, rơi 5%) ở Dược Vương
            // cốc, bước 21 sang 22 ở Liễu Tùng Vân: Award_XB_30 (150.000 × 2, 12,5 × 4) cộng rumujiguan 1.050.000
            Q("xb29", "xb28", LTV, null, "Nhập mộ chi tranh", 1350000, 50,
                "Người qua lại ở Dược Vương cốc là võ sĩ, dũng sĩ Tây Hạ giả dạng. Thiếu hiệp lấy lại 4 Đoạn Thủy Chử và 1 La Canh từ tay chúng.",
                "Dùng La Canh tìm huyệt phong thủy, dùng Phá Phong Chùy đóng Đoạn Thủy Chử vào thì phá được phong thủy trận, mở mật đạo của trấn mộ linh vật. Người Tây Hạ cướp cả Phá Phong Chùy, chẳng lẽ Nhất Phẩm Đường đã tìm được đường vào mộ?", new List<QuestStep>
            {
                Collect(DVC, "jxm_1425", "Đoạn Thủy Chử", 4, 0.10, "Đã có 4 Đoạn Thủy Chử."),
                Collect(DVC, "jxm_1426", "La Canh", 1, 0.05, "Đã có La Canh. Về Phụng Tường cho Liễu Tùng Vân."),
            }),
            // Đoạn 15 Cổ mộ phong vân. Bước 22 sang 23 ở Thác Bạt Hoằng (pofengchui 3.500.000); hạ Trảo Vương ở Hoàng Lăng tầng 1 (爪王.lua, Award_XB_31,
            // 500.000 × 2, 25 × 4), phá 4 Phong thủy huyệt (pofengchui.lua), Thủ mộ nhân gọi Trấn mộ thú (fengshuixue 3.500.000), hạ (镇墓兽.lua,
            // Award_XB_32, 500.000 × 2, 25 × 4); hạ bốn Trấn mộ Tướng quân ở tầng 2 (镇墓将军*.lua, Award_XB_33 khi đủ bốn, 500.000 × 2, 25 × 4), Thủ mộ
            // Tướng quân đánh thức Quỷ tướng quân, hạ thì có Mặc đẩu, Ngọc bội; bước 28 sang 29 ở Tư Mã Minh Phong: Award_XB_34 (1.250.000 × 2, 25 × 4)
            // cộng guijiangjun 5.000.000, áo Thừa Ảnh Y (give_zb_award(34))
            With(Q("xb30", "xb29", LTV, TMMP, "Cổ mộ phong vân", 17500000, 100,
                "(Hết cướp La Canh, Đoạn Thủy Chử lại đoạt Phá Phong Chùy, Thập đại Kim Cang cũng hành động rồi. Hay là về hỏi Thác Bạt Hoằng xem sao.)",
                "Mặc đẩu và Ngọc bội này là của Tử Quân... Cuối cùng ta cũng biết được tin của nàng. Đa tạ thiếu hiệp, ta đã nguôi lòng, sẽ đến tỉ võ với Thác Bạt Hoằng đúng hẹn.", new List<QuestStep>
            {
                Talk(TBH, "Thác Bạt Hoằng: ta đã giao việc vào Hoàng Lăng cho Trảo Vương. Vật ta cần ở trong rương tại tầng 2, người giữ rương là Quỷ tướng quân. Ta thăng ngươi làm Nhất Phẩm Đường Hổ Dực, Kim Cang thấy danh hiệu này sẽ hợp tác. (Phải chặn Trảo Vương trước.)"),
                Boss(HL1, "jxm_361", "Trảo Vương", "Đã hạ Trảo Vương, lấy được Phá Phong Chùy, mật hàm của Tây Hạ Pháp Vương và Phi Thường đạo phù. Dùng La Canh tìm 4 Phong thủy huyệt ở tầng 1.", 100),
                Look(HL1, "Phong thủy huyệt", 4, "jxm_360", "Đã phá xong 4 Phong thủy huyệt. Đến cửa xuống tầng 2 tìm Thủ mộ nhân."),
                Talk(TMN, "Thủ mộ nhân: Trấn mộ linh thú đã xuất hiện, mau tiêu diệt! (Một con vật thật lớn hiện ra, chắc là Trấn mộ thú mà Liễu tiền bối đã nói.)"),
                Boss(HL1, "jxm_360", "Trấn mộ thú", "Đã hạ Trấn mộ thú, mật đạo xuống tầng 2 đã mở. Theo mật hàm của Tây Hạ Pháp Vương, phải hạ bốn Trấn mộ Tướng quân.", 100),
                Boss(HL2, "jxm_359", "Đông Trấn mộ Tướng quân", "Đã hạ Đông Trấn mộ Tướng quân."),
                Boss(HL2, "jxm_358", "Tây Trấn mộ Tướng quân", "Đã hạ Tây Trấn mộ Tướng quân."),
                Boss(HL2, "jxm_359", "Nam Trấn mộ Tướng quân", "Đã hạ Nam Trấn mộ Tướng quân."),
                Boss(HL2, "jxm_358", "Bắc Trấn mộ Tướng quân", "Đã hạ đủ bốn Trấn mộ Tướng quân. Tìm Thủ mộ Tướng quân ở tầng 2 để đánh thức Quỷ tướng quân.", 100),
                Talk(TMTQ, "Thủ mộ Tướng quân: Quỷ tướng quân đã xuất hiện, mau đánh! (Chắc là Quỷ tướng quân mà mật thư Tây Hạ đã nhắc tới, đánh bại nó thì lấy được vật trong bảo rương.)"),
                Boss(HL2, "jxm_358", "Quỷ tướng quân", "Đã hạ Quỷ tướng quân, trong bảo rương có Mặc đẩu và Ngọc bội. Mang về Phụng Tường cho Tư Mã Minh Phong."),
            }), tpl: TPL_AO),
            // Đoạn 16 Dược nhân kinh hiện. Bước 29 sang 30 ở Thác Bạt Hoằng, bước 30 sang 31 ở Xa Luân Bá Vương: Award_XB_35 (25.000 × 2, 2,5 × 4) cộng
            // yaowang 100.000 (khóa yaowang khai hai lần trong world_task_exp.ini, 100.000 rồi 5.000.000; lần này lấy dòng đầu, lần ở xb40 lấy dòng sau,
            // theo thứ tự dòng khớp thứ tự gọi [Đ])
            Q("xb31", "xb30", TMMP, XLBV, "Dược nhân kinh hiện", 150000, 10,
                "Về báo cho Thác Bạt Hoằng biết Tư Mã Minh Phong đã đồng ý tỉ võ.",
                "Người của ta dò được Dược Vương gần đây đã luyện thành Bất tử Dược nhân: thân cường tráng, không biết đau, bị thương tự lành. Pháp Vương đang thương lượng với Dược Vương để tăng sức mạnh cho quân Tây Hạ.", new List<QuestStep>
            {
                Talk(TBH, "Thác Bạt Hoằng: có thật thế không? Tư Mã Minh Phong cuối cùng cũng chịu quyết đấu! Ngươi về hồi báo Xa Luân Bá Vương tình hình lăng mộ, chuyện còn lại để ta lo."),
            }),
            // Bước 31 sang 32 ở Âu Dương Họa, hạ 30 Dược Nhân ở Dược Vương động (kill.txt 1235), bước 33 sang 34 ở Âu Dương Họa: Award_XB_36 (125.000 × 2,
            // 12,5 × 4) cộng yaoren 1.000.000
            Q("xb32", "xb31", XLBV, ADH, "Bất tử dược nhân", 1500000, 50,
                "(Nếu quân Tây Hạ có Dược nhân thì Đại Tống gặp họa lớn. Phải tìm Âu Dương Họa tiền bối thương lượng.)",
                "Nguy to, Dược Vương đã chế Dược nhân cho người Tây Hạ nên mới nhiều vô số như thế. Muốn diệt Dược nhân phải biết cách chế tạo. Ngươi đến quanh Dược Vương cốc dò xem có ai hiểu rõ nội tình không.", new List<QuestStep>
            {
                Talk(ADH, "Âu Dương Họa: Dược nhân là tâm đắc nhất của Dược Vương. Nếu người Tây Hạ có được thì hậu quả khó lường. Ngươi đến Dược Vương động hạ bớt Dược nhân để trì hoãn kế hoạch của chúng."),
                Kill(DVD, "jxm_1427", 30, "Đã hạ 30 Dược nhân, chúng không ngừng hồi sinh. Về báo cho Âu Dương Họa."),
            }),
            // Đoạn 17 Kỳ dị chi thảo. Bước 34 sang 35 ở Lưu Tam (Dược Vương cốc), 20 Ô Mộc ngàn năm từ Thiên niên thụ nhân ở Dược Vương động (kill.txt
            // 1236, rơi 15%), bước 35 sang 36 ở Lưu Tam: Award_XB_37 (300.000 × 2, 12,5 × 4) cộng yaowanggu 1.200.000
            Q("xb33", "xb32", ADH, LUU_TAM, "Ô Mộc ngàn năm", 1800000, 50,
                "Đến quanh Dược Vương cốc thám thính xem có ai hiểu rõ chuyện Dược nhân.",
                "Đúng rồi, lần trước hoảng loạn ta vô tình ngắt được một cây Dược Nhân Thảo, tặng cho thiếu hiệp. Thứ cỏ ấy được bọn Đại dược nhân canh giữ, chính nó làm Dược nhân khó diệt như thế.", new List<QuestStep>
            {
                Talk(LUU_TAM, "Lưu Tam: lần trước ta vào động trộm gỗ trên người Thụ nhân thì bị Dược nhân bắt, suýt bị Dược Vương làm thành Dược nhân. Thiếu hiệp vào động lấy hộ ta 20 cây Ô Mộc ngàn năm, ta sẽ kể chuyện Dược nhân."),
                Collect(DVD, "jxm_xd9bed232", "Ô Mộc ngàn năm", 20, 0.15, "Đã có 20 cây Ô Mộc ngàn năm. Mang ra Dược Vương cốc cho Lưu Tam."),
            }),
            // Bước 36 sang 37: nhổ một cây Dược Nhân Thảo trong Dược Vương động (药人草, task_017_03_1), bước 37 sang 38 ở Âu Dương Họa: Award_XB_38
            // (125.000 × 2, 12,5 × 4) cộng yaorencao 500.000
            Q("xb34", "xb33", LUU_TAM, ADH, "Dược Nhân Thảo", 750000, 50,
                "Đến Dược Vương động thử tiêu hủy một cây Dược Nhân Thảo.",
                "Có loại cỏ kỳ dị đến vậy sao? Ta đã tìm được người rất hiểu thảo dược: Tôn Phương Nhân, hậu nhân của Tôn Tư Mạc, được giang hồ gọi là Thần Y. Ngươi đến hỏi ông ấy cách diệt cỏ này.", new List<QuestStep>
            {
                Look(DVD, "Dược Nhân Thảo", 1, "jxm_1427", "Dược Nhân Thảo vừa nhổ lại mọc cây khác, không dễ gì phá hủy. Đem cây cỏ Lưu Tam tặng về cho Âu Dương tiền bối xem."),
            }),
            // Đoạn 18 Chỉ hàn liệt dương. Bước 38 sang 39 ở Tôn Phương Nhân, 10 tàn quyển Thiên Kim Dực Phương từ Sa Mạc Hành Nhân ở Mê cung sa mạc
            // (kill.txt 1237, rơi 10%), bước 39 sang 40 ở Tôn Phương Nhân: Award_XB_39 (125.000 × 2, 12,5 × 4) cộng qianjinyifang 500.000
            Q("xb35", "xb34", ADH, TPN, "Thiên Kim Dực Phương", 750000, 50,
                "Tìm Tôn Phương Nhân ở Phụng Tường hỏi cách tiêu diệt Dược Nhân Thảo.",
                "Cỏ này cực hàn, gặp dược thảo cực nhiệt sẽ héo. Dực Phương có ghi, sâu trong sa mạc có Tích Dương Căn. Ngươi hái 10 Tích Dương Căn đem về, đây là dụng cụ hái thuốc của ta.", new List<QuestStep>
            {
                Talk(TPN, "Tôn Phương Nhân: 'Thiên Kim Yếu Phương' chỉ ghi dược lý, cách diệt nằm trong 'Thiên Kim Dực Phương'. Không may lần trước đi sa mạc hái thuốc, sách bị Hành giả sa mạc trộm mất, chia thành 10 tàn quyển."),
                Collect(MCSM, "jxm_1429", "Tàn quyển Thiên Kim Dực Phương", 10, 0.10, "Đã đủ 10 tàn quyển. Mang về Phụng Tường cho Tôn Phương Nhân."),
            }),
            // 10 Tích Dương Căn hái ở Mê cung sa mạc (灰, 黄, 红烈阳根, task_018_05_0), bước 40 sang 41 ở Tôn Phương Nhân: Award_XB_40 (75.000 × 2, 7,5 × 4)
            // cộng lieyanggen 300.000
            Q("xb36", "xb35", TPN, null, "Tích Dương Căn", 450000, 30,
                "Đến Mê cung sa mạc hái 10 Tích Dương Căn. Phải chú ý màu sắc của rễ, dùng đúng dụng cụ mới hái được.",
                "Đúng là Tích Dương Căn. Đây là Tích Dương Thủy, tinh hoa của nó, đổ lên Dược Nhân Thảo thì thân rễ sẽ hỏng, diệt được tận gốc. Đa tạ ngươi tìm lại Thiên Kim Dực Phương cho ta.", new List<QuestStep>
            {
                Look(MCSM, "Tích Dương Căn", 10, "jxm_1429", "Đã hái đủ 10 Tích Dương Căn. Mang về cho Tôn Phương Nhân."),
            }),
            // Bước 41 sang 42: đổ Tích Dương Thủy lên năm cây Dược Nhân Thảo, mỗi cây gọi ra một Dược nhân thủ lĩnh (药人首领.lua, đủ năm con), bước 42
            // sang 43 ở Âu Dương Họa: Award_XB_41 (250.000 × 2, 12,5 × 4) cộng qingchuyaorencao 1.000.000
            Q("xb37", "xb36", TPN, ADH, "Chỉ hàn liệt dương", 1500000, 50,
                "Cầm Tích Dương Thủy đến Dược Vương động diệt 5 cây Dược Nhân Thảo. Dược nhân thủ lĩnh canh cỏ sẽ xông ra, phải hạ cả chúng.",
                "Diệt được Dược Nhân Thảo rồi! Dược Vương bị Tây Hạ mua về thì càng nguy hiểm. Cách tốt nhất là ám sát hắn trong mật động. Canh giữ Dược nhân bị cỏ làm mờ thần trí, không phân biệt được dung mạo, chỉ cần cải trang giống Dược Vương là lừa được.", new List<QuestStep>
            {
                Boss(DVD, "jxm_1427", "Dược nhân thủ lĩnh", "Đổ Tích Dương Thủy, cây Dược Nhân Thảo thứ nhất đã héo."),
                Boss(DVD, "jxm_1427", "Dược nhân thủ lĩnh", "Cây Dược Nhân Thảo thứ hai đã héo."),
                Boss(DVD, "jxm_1427", "Dược nhân thủ lĩnh", "Cây Dược Nhân Thảo thứ ba đã héo."),
                Boss(DVD, "jxm_1427", "Dược nhân thủ lĩnh", "Cây Dược Nhân Thảo thứ tư đã héo."),
                Boss(DVD, "jxm_1427", "Dược nhân thủ lĩnh", "Đã diệt 5 cây Dược Nhân Thảo. Về Phụng Tường báo cho Âu Dương Họa."),
            }),
            // Đoạn 19 Phó chư đông lưu. Bước 43 sang 44 ở Lưu Tam, bước 44 sang 45 ở Âu Dương Họa (vẽ chân dung): Award_XB_42 (25.000 × 2, 2,5 × 4) cộng
            // yaowanghuaxiang 100.000
            Q("xb38", "xb37", ADH, null, "Dung mạo Dược Vương", 150000, 10,
                "Ngươi nhờ Lưu Tam tả lại dung mạo Dược Vương, rồi quay lại đây ta vẽ chân dung. Ta quen một cao thủ cải trang ở Phụng Tường phủ.",
                "Một canh giờ sau... Chân dung xong rồi. Ngươi đem chân dung Dược Vương đi tìm Đường Thiên Thiên, cô ấy sẽ làm đồ cải trang giống như thật.", new List<QuestStep>
            {
                Talk(LUU_TAM, "Lưu Tam: Dược Vương râu tóc bạc trắng mà vô cùng khỏe, đầu như đầu báo, da dẻ như người trẻ tuổi, sau lưng đeo một bình hồ lô thuốc lớn. Thiếu hiệp phải cẩn thận."),
            }),
            // Bước 45 sang 46 ở Đường Thiên Thiên, nộp 100 Lãnh trùng tơ (2/9/4) và 100 Da Sư tử (2/2/47), bước 46 sang 47 ở Đường Thiên Thiên: Award_XB_43
            // (250.000 × 2, 12,5 × 4) cộng yaowangyirongzhuang 1.000.000. Hai món là đồ kỹ năng sống, game bán ở Ngự Các khóa [Đ]
            Q("xb39", "xb38", ADH, DTTH, "Đồ cải trang Dược Vương", 1500000, 50,
                "Đem chân dung Dược Vương đến Đường Thiên Thiên ở Phụng Tường nhờ làm đồ cải trang.",
                "Xong rồi, bộ đồ cải trang Dược Vương này canh giữ trong Dược Vương động không nhận ra đâu. Thuật cải trang của Đường môn ta, thiếu hiệp cứ yên tâm.", new List<QuestStep>
            {
                Talk(DTTH, "Đường Thiên Thiên: hóa ra là bằng hữu của Âu Dương bá bá. Làm một bộ đồ cải trang thì không khó, thiếu hiệp mang đến cho ta 100 Lãnh trùng tơ và 100 Da Sư tử."),
                Give(DTTH, LANH_TRUNG_TO, 100),
                Give(DTTH, DA_SU_TU, 100),
            }),
            // Bước 47 sang 48: mặc đồ cải trang gặp Dược thất thủ vệ, Dược Vương hiện ra (药王.lua), bước 48 sang 49 ở Âu Dương Họa: Award_XB_44
            // (1.250.000 × 2, 25 × 4) cộng yaowang 5.000.000, mũ Khinh Vân Thúc (give_zb_award(44))
            With(Q("xb40", "xb39", DTTH, ADH, "Phó chư đông lưu", 7500000, 100,
                "Mặc đồ cải trang vào Dược Vương động, lừa Dược thất thủ vệ để tiếp cận Dược Vương.",
                "Tuyệt kế! Dược Vương đã chết, trên người hắn có thư của Pháp Vương và Phương thuốc Dược nhân. Ngươi tìm Tôn Phương Nhân hỏi xem phương thuốc này có làm giả được không.", new List<QuestStep>
            {
                Talk(DTTV, "Dược thất thủ vệ: Ngươi là ai? (Ta là Dược Vương, không nhận ra sao?) Ai làm ồn bên ngoài đó!? (Không thể đánh lừa được nữa, đành xông lên trừ khử Dược Vương.)"),
                Boss(DVD, "jxm_1427", "Dược Vương", "Đã hạ Dược Vương, lấy được thư của Pháp Vương và Phương thuốc Dược nhân. Về báo cho Âu Dương Họa."),
            }), tpl: TPL_MU),
            // Bước 49 sang 50 ở Tôn Phương Nhân: Award_XB_45 (25.000 × 2, 2,5 × 4) cộng zhuanyan 100.000
            Q("xb41", "xb40", ADH, TPN, "Phương thuốc giả", 150000, 10,
                "Tìm Tôn Phương Nhân hỏi xem Phương thuốc Dược nhân có thể làm giả hay không.",
                "Làm một phương thuốc giả, ngoài nhìn như thật mà chế ra chỉ là Dược nhân vô dụng, việc này cần thời gian. Thiếu hiệp cứ đi làm việc khác, có tiến triển ta sẽ báo cho Âu Dương Họa.",
                new List<QuestStep>()),
            // Đoạn 20 Binh bất yếm trá. Bước 50 sang 51 ở Tôn Phương Nhân, chỉ khi nhánh 2 đã xong (孙方仁.lua: nStep_XBTask_02 == 21), bước 51 sang 52 ở
            // Xa Luân Bá Vương: Award_XB_46 (25.000 × 2, 2,5 × 4) cộng wawashashou 100.000
            With(Q("xb42", "xb41", TPN, XLBV, "Binh bất yếm trá", 150000, 10,
                "Phương thuốc Dược nhân giả đã xong, chế theo nó chỉ ra Dược nhân vô dụng. Thiếu hiệp đem giao cho Xa Luân Bá Vương.",
                "Đây là Phương thuốc Dược nhân, từ nay Tây Hạ vô địch thiên hạ! Pháp Vương đã nhờ Phi Thường Đạo Nhân thu phục Cổ Dương Thú, ta phái Sát Thủ Oa Oa đi bàn bạc mà chưa có tin. (Không hay rồi, Phi Thường Đạo Nhân đã bị ta hạ, nếu Oa Oa phát hiện thì thân phận bại lộ.)",
                new List<QuestStep>()), after2: B2_LAST),
            // Bước 52 sang 53 ở Bộ đầu Phụng Tường; hạ Độc Hành lão xà ở Mê cung sa mạc, Viên Phi Vân hiện ra đưa mê dược (独行老驼.lua: Award_XB_47,
            // 1.000.000 × 2, 25 × 4); bước 54 sang 55 ở Đường Hồ Lô; 10 kẹo hồ lô từ Tầm Bảo Nhân (kill.txt 1238, rơi 15%; game lấy Đoạt Bảo Nhân của Mê
            // cung sa mạc [Đ]) thành kẹo hồ lô mê; dùng ở Cổ Dương động 1 gọi Sát Thủ Oa Oa, hạ (娃娃杀手.lua: Award_XB_48, 375.000 × 2, 12,5 × 4); bước 56
            // sang 57 ở Xa Luân Bá Vương: Award_XB_49 (1.250.000 × 2, 25 × 4) cộng jisha 5.000.000, vũ khí dòng Tinh (give_wp_award(49))
            With(Q("xb43", "xb42", XLBV, null, "Sát Thủ Oa Oa", 10250000, 100,
                "(Phải trừ khử Sát Thủ Oa Oa trước khi hắn tới Cổ Dương động. Đến nha môn Phụng Tường hỏi hành tung của Viên Phi Vân.)",
                "Sát Thủ Oa Oa hình dáng như trẻ con mà võ công chỉ kém Thác Bạt Hoằng. Lần này thất bại, chỉ sợ hắn trốn đi đâu rồi. Thác Bạt Hoằng nhận lệnh mua chuộc Tư Mã Minh Phong mà lại bị hắn xúi giục, ngươi đem thuốc Dược nhân này đến chỗ Thác Bạt Hoằng.", new List<QuestStep>
            {
                Talk(BO_DAU, "Bộ đầu: đại đạo Độc Hành lão xà trốn vào Mê cung sa mạc, Viên Bộ khoái cũng vào sa mạc truy bắt. Lão xà tài nghệ cao cường, dùng toàn binh khí kỳ quái, ngươi muốn tìm Viên Bộ khoái thì phải cẩn thận tên đạo tặc này."),
                Boss(MCSM, "jxm_1429", "Độc Hành lão xà", "Viên Phi Vân xuất hiện: Sát Thủ Oa Oa mê đồ ngọt, trộn mê dược này vào kẹo hồ lô thì hắn ắt mắc bẫy. Đến Phụng Tường tìm Đường Hồ Lô mua kẹo.", 100),
                Talk(DHL, "Đường Hồ Lô: kẹo hồ lô của ta là số một Đại Tống, nhưng hôm nay đã bán hết cho đám người tìm kho báu sa mạc rồi. Bọn họ đi chưa lâu, chắc chưa vào sâu trong sa mạc đâu."),
                Collect(MCSM, "jxm_1430", "Kẹo hồ lô", 10, 0.15, "Đã có 10 xâu kẹo hồ lô, trộn mê dược thành kẹo hồ lô mê. Đến Cổ Dương động tầng 1 dụ Sát Thủ Oa Oa."),
                Boss(CDD, "jxm_90", "Sát Thủ Oa Oa", "Đã hạ Sát Thủ Oa Oa, lấy được lệnh bài của hắn. Về Long Môn trấn tìm Xa Luân Bá Vương che giấu chuyện này.", 50),
            }), tpl: TPL_VK),
            // Đoạn 21 Kiếm bạt nỗ trương. Bước 57 sang 58 ở Thác Bạt Hoằng: Award_XB_50 (25.000 × 2, 2,5 × 4) cộng panzhe 100.000
            Q("xb44", "xb43", XLBV, TBH, "Kiếm bạt nỗ trương", 150000, 10,
                "Đem thuốc Dược nhân đến chỗ Thác Bạt Hoằng, tìm cách che giấu thân phận để dò thêm tin của Nhất Phẩm Đường.",
                "Nhất Phẩm Đường bành trướng thế lực, ta chẳng còn lòng nào ở lại. Đây là Nhất Phẩm Thác Bạt Lệnh, ngươi đến Mê cung sa mạc xuất trình với Ngũ Hành Trận Sứ để dẫn Ngũ Hành Sứ ra, hạ chúng thì kẻ nội ứng sẽ bị vạch mặt.",
                new List<QuestStep>()),
            // Bước 58 sang 59: Ngũ Hành Trận Sứ gọi năm Ngũ Hành Sứ Kim, Mộc, Thủy, Hỏa, Thổ (五行使*.lua, đủ năm con), bước 59 sang 60 ở Thác Bạt Hoằng:
            // Award_XB_51 (1.250.000 × 2, 25 × 4) cộng wuxingzhen 5.000.000
            Q("xb45", "xb44", TBH, null, "Ngũ Hành Sứ", 7500000, 100,
                "Đến Mê cung sa mạc tìm Ngũ Hành Trận Sứ, xuất trình Thác Bạt Lệnh để dẫn Ngũ Hành Sứ ra rồi hạ chúng.",
                "Ha ha, lâu rồi ta không được thoải mái như hôm nay. Kẻ làm nội ứng chắc đã bị vạch trần, Xa Luân Bá Vương lần này phải gánh trách nhiệm. Đã đến lúc ngươi quyết chiến một trận với hắn.", new List<QuestStep>
            {
                Talk(NHTS, "Ngũ Hành Trận Sứ: (Ta là người khiêu chiến, đây là Thác Bạt Lệnh.) Quả là gan dạ! Ngũ Hành Sứ sẽ ra gặp ngươi."),
                Boss(MCSM, "jxm_1430", "Kim Hành Sứ", "Đã hạ Kim Hành Sứ."),
                Boss(MCSM, "jxm_1430", "Mộc Hành Sứ", "Đã hạ Mộc Hành Sứ."),
                Boss(MCSM, "jxm_1430", "Thủy Hành Sứ", "Đã hạ Thủy Hành Sứ."),
                Boss(MCSM, "jxm_1430", "Hỏa Hành Sứ", "Đã hạ Hỏa Hành Sứ."),
                Boss(MCSM, "jxm_1430", "Thổ Hành Sứ", "Đã hạ đủ năm Ngũ Hành Sứ. Về Phụng Tường báo cho Thác Bạt Hoằng."),
            }),
            // Đoạn 22 Đại mạc huyễn tượng. Bước 60 sang 61: quyết đấu Xa Luân Bá Vương ở Long Môn trấn (ChangeNpcToFight, 车轮霸王.lua), bước 61 sang 62 ở
            // Âu Dương Họa: Award_XB_52 (1.250.000 × 2, 25 × 4) cộng poxiangzhifa 5.000.000
            Q("xb46", "xb45", TBH, ADH, "Quyết chiến Xa Luân Bá Vương", 7500000, 100,
                "Kẻ nội ứng đã bị vạch trần. Đến Long Môn trấn quyết chiến một trận với Xa Luân Bá Vương.",
                "Xa Luân Bá Vương nói Nhất Phẩm Đường đã phái Tây Hạ Pháp Vương dùng ảo giác sa mạc hại người? Đệ tử Côn Lôn có lẽ biết bí mật này, ngươi đến Côn Lôn hỏi Diệp Tử Thu.", new List<QuestStep>
            {
                Boss(LMT, "jxm_1422", "Xa Luân Bá Vương", "Xa Luân Bá Vương bại trận: ngươi... ngươi là gián điệp của Đại Tống! Ảo giác sa mạc của Pháp Vương sẽ chôn vùi các ngươi! Về Phụng Tường báo cho Âu Dương Họa."),
            }),
            // Đoạn 23 Hoàng sa lạc mạc. Bước 62 sang 63 ở Diệp Tử Thu (Phong yêu tháp, lời nguyền phong ấn); hạ Tây Hạ Pháp Vương ở Dược Vương cốc (西夏法王.lua:
            // Award_XB_53, 1.250.000 × 2, danh vọng 0) lấy pháp khí; Bạch Thiên Thành chỉ chỗ ảo giác, hạ và phong ấn (幻象原形.lua, bước 64 sang 65), bước
            // 65 sang 66 ở Bạch Thiên Thành: Award_XB_54 (2.500.000 × 2, danh vọng 0) cộng fengyao 10.000.000
            Q("xb47", "xb46", ADH, BTT, "Đại mạc huyễn tượng", 17500000, 0,
                "Đến Côn Lôn hỏi Diệp Tử Thu về ảo giác sa mạc.",
                "Đa tạ thiếu hiệp đã phong ấn ảo giác, người qua sa mạc từ nay được yên. Sau này muốn đến cuối sa mạc cứ tìm ta, ta dẫn đường. Phong yêu tháp này phiền ngươi mang về Côn Lôn cho Diệp thiếu hiệp.", new List<QuestStep>
            {
                Talk(DTT, "Diệp Tử Thu: ảo giác sa mạc do Tây Hạ Pháp Vương khống chế. Đây là Phong yêu tháp, phải đoạt pháp khí phong ấn của Pháp Vương rồi đọc đúng lời nguyền thì mới thu được ảo giác."),
                Boss(DVC, "jxm_1426", "Tây Hạ Pháp Vương", "Đã hạ Tây Hạ Pháp Vương, đoạt được pháp khí phong ấn. Đến Mê cung sa mạc nhờ Bạch Thiên Thành tìm ảo giác."),
                Talk(BTT, "Bạch Thiên Thành: ảo giác sa mạc làm người bị thương sao? Lần trước ta gặp nó ở sâu trong mê cung, thiếu hiệp đến đó kiểm tra xem."),
                Boss(MCSM, "jxm_1429", "Ảo giác sa mạc", "Đã hạ ảo giác, đọc lời nguyền thu nó vào Phong yêu tháp. Đem pháp khí trả cho Bạch Thiên Thành."),
            }),
            // Bước 66 sang 67 ở Diệp Tử Thu, bước 67 sang 68 ở Âu Dương Họa: Award_XB_55 (5.000.000 × 2, 25 × 4) cộng qixia 20.000.000, Bách Thảo mật tịch
            // (AddItem(0,107,156)). Bước kế (đoạn 29 Kiêu hùng chi yến) cần ải Long Môn yến của northwest_mission, chưa làm
            With(Q("xb48", "xb47", BTT, ADH, "Hoàng sa lạc mạc", 30000000, 100,
                "Mang Phong yêu tháp về Côn Lôn cho Diệp Tử Thu.",
                "Nhất Phẩm Đường có đến báo thù ta cũng không lo, ta đã kết được nhiều bạn tốt. Nhìn thấy thiếu hiệp đầy nhiệt huyết thế này, ta thật vui mừng. Đại Tống tuy nguy nan, nhưng lúc nào cũng còn hy vọng. Cuốn mật tịch này ngươi cầm lấy.", new List<QuestStep>
            {
                Talk(DTT, "Diệp Tử Thu: ảo giác đã bị phong ấn trong tháp, đa tạ thiếu hiệp. Hết lòng vì võ lâm là trách nhiệm của ta. Ngươi về nói chuyện này cho Âu Dương tiền bối biết."),
            }), book: BOOK_BACH_THAO),

            /* ---------------- Nhánh 2 (TASK_XB_ID_02), đoạn 24 tới 28: Côn Lôn nhập thế, Phi Thường Đạo Nhân, Cổ Dương Thú ---------------- */

            // Đoạn 24 Quỷ môn oan hồn. Bước 0 sang 1 ở Âu Dương Họa (trigger TALK_XB_OUYANGHUA, mở cùng lúc với nhánh 1 sau đoạn 08), bước 1 sang 2 ở Đệ Tử
            // Côn Lôn (Quỷ Môn Hồi Lang, nhận Tỏa Hồn Tôn), bước 2 sang 3 ở Diệp Tử Thu: Award_XB_56 (25.000 × 2, 2,5 × 4) cộng jiuren 100.000. Server
            // giới hạn giờ mang Tỏa Hồn Tôn (Suohunzun_OnTimer), ở đây bỏ [Đ]
            Q("xb49", "xb17", ADH, DTT, "Quỷ môn oan hồn", 150000, 10,
                "Tư Mã Minh Phong là nhân vật gây chấn động võ lâm năm xưa. Gần đây đệ tử Côn Lôn lại xuống Trung Nguyên, Quỷ Môn Hồi Lang là nơi oan hồn tụ tập, chắc đã xảy ra chuyện. Thiếu hiệp đến đó tìm hiểu xem.",
                "Ra vậy, may mà không bị thương nặng. Quỷ Môn Hồi Lang gần đây liên tục có chuyện bất thường. Đây là Côn Lôn Tiên Đơn, phiền thiếu hiệp đem cho các đệ tử đang bị thương ở đó.", new List<QuestStep>
            {
                Talk(DTCL_QM, "Đệ Tử Côn Lôn: ta bị oan hồn đả thương. Đại sư huynh Diệp Tử Thu dặn đem Tỏa Hồn Tôn này về Côn Lôn, phiền các hạ mang giúp."),
            }),
            // Bước 3 sang 4 ở Đệ Tử Côn Lôn (Quỷ Môn Hồi Lang, nhận Cô Hồn Tôn), dùng Cô Hồn Tôn gọi Oán Hồn Chi Vương, hạ (怨魂之王.lua, bước 4 sang 5),
            // bước 5 sang 6 ở Đệ Tử Côn Lôn: Award_XB_57 (750.000 × 2, 25 × 4) cộng fuming 3.000.000
            Q("xb50", "xb49", DTT, DTCL_QM, "Oán Hồn Chi Vương", 4500000, 100,
                "Đưa Côn Lôn Tiên Đơn cho đệ tử Côn Lôn đang bị thương ở Quỷ Môn Hồi Lang.",
                "Đa tạ các hạ. Đây là đạo phù rơi ra từ Oán Hồn Chi Vương, phiền các hạ đem về cho Diệp sư huynh và kể lại chuyện này.", new List<QuestStep>
            {
                Talk(DTCL_QM, "Đệ Tử Côn Lôn: Diệp sư huynh nói oan hồn trong Tỏa Hồn Tôn chỉ là du hồn bị tà lực khống chế. Dùng Cô Hồn Tôn này dụ Oán Hồn Chi Vương ra mà diệt."),
                Boss(QMHL, "jxm_348", "Oán Hồn Chi Vương", "Đã hạ Oán Hồn Chi Vương, nhặt được một đạo phù. Về báo cho đệ tử Côn Lôn."),
            }),
            // Đoạn 25 Bí cảnh khô lâu. Bước 6 sang 7 ở Diệp Tử Thu, 7 sang 8 ở Đệ Tử Côn Lôn (Thiên sư bí cảnh, nhận Trảm yêu phù và tà chú giải phong ấn),
            // hạ Cô Lâu Vương (骷髅王.lua, bước 8 sang 9), bước 9 sang 10 ở Đệ Tử Côn Lôn: Award_XB_58 (25.000 × 2, 2,5 × 4) cộng jiefengzhouyu 100.000
            Q("xb51", "xb50", DTCL_QM, DTCL_TS, "Bí cảnh khô lâu", 150000, 10,
                "Đưa đạo phù cho Diệp Tử Thu ở Côn Lôn, đồng thời báo chuyện Oán Hồn Chi Vương.",
                "Cô Lâu Vương đã bị diệt, Thiên sư bí cảnh tạm yên. Ta sẽ truyền lại tình hình cho Diệp sư huynh, các hạ ở lại nhớ cẩn trọng.", new List<QuestStep>
            {
                Talk(DTT, "Diệp Tử Thu: đạo phù này của Phi Thường Đạo Nhân, sư bá của ta, bị đuổi khỏi môn phái hai mươi năm trước. Một sư đệ đến Thiên sư bí cảnh đã mất liên lạc, phiền thiếu hiệp đi tìm."),
                Talk(DTCL_TS, "Đệ Tử Côn Lôn: Phi Thường Đạo Nhân đã giải phong ấn cho Cô Lâu Vương. Đây là Trảm yêu phù, đọc đúng tà chú giải phong ấn rồi diệt hắn."),
                Boss(TSBC, "jxm_203", "Cô Lâu Vương", "Đã hạ Cô Lâu Vương. Về báo cho đệ tử Côn Lôn."),
            }),
            // Bước 10 sang 11 ở Diệp Tử Thu: Award_XB_59 (750.000 × 2, 25 × 4) cộng fuhui 3.000.000, trang sức Đằng Giao Bích (give_ss_award(59))
            With(Q("xb52", "xb51", DTCL_TS, DTT, "Côn Lôn nhập thế", 4500000, 100,
                "Đem chuyện Cô Lâu Vương ở Thiên sư bí cảnh báo lại với Diệp Tử Thu.",
                "Sư phụ ta quyết tâm thanh lý môn hộ, chỉ e Phi Thường Đạo Nhân sắp thu phục được Cổ Dương Thú. Phái ta xuống núi là để trừ ma, không tranh với các phái Trung Nguyên. Phiền thiếu hiệp nói rõ với Âu Dương tiền bối mục đích nhập thế của Côn Lôn.",
                new List<QuestStep>()), tpl: TPL_DGB),
            // Đoạn 26 Phi Thường Đạo Nhân. Bước 11 sang 12 ở Âu Dương Họa, bước 12 sang 13 ở Diệp Lão: Award_XB_60 (25.000 × 2, 2,5 × 4) cộng zaihuiyenao
            // 100.000
            Q("xb53", "xb52", DTT, DIEP_LAO, "Tái hội Diệp lão", 150000, 10,
                "Nói rõ mục đích nhập thế của Côn Lôn với Âu Dương tiền bối, rồi thay Diệp Tử Thu đến vấn an Diệp lão.",
                "Cái gì? Nó phải đến Cổ Dương động thật sao? Cổ Dương động từ lâu đã là nơi chết người. Lão chỉ có một đứa con, xin thiếu hiệp đến giúp Tử Thu một tay.", new List<QuestStep>
            {
                Talk(ADH, "Âu Dương Họa: đệ tử Côn Lôn đặt việc trảm yêu trừ ma lên đầu, mong các phái Trung Nguyên đừng làm khó họ. Tiện đường thì thay Diệp Tử Thu ghé thăm Diệp lão."),
            }),
            // Bước 13 sang 14 ở Diệp Tử Thu (cấp 85, task_026_03_0), hạ Phi Thường Đạo Nhân ở Cổ Dương động 1 (非常道人.lua, bước 14 sang 15), bước 15 sang
            // 16 ở Diệp Tử Thu: Award_XB_61 (750.000 × 2, 25 × 4) cộng feichangdaoren 3.000.000
            With(Q("xb54", "xb53", DIEP_LAO, DTT, "Phi Thường Đạo Nhân", 4500000, 100,
                "Nhận lời Diệp lão, đến Côn Lôn giúp Diệp Tử Thu.",
                "Trong động không thấy Cổ Dương Thú, chỉ có bức thư Tây Hạ trên người Phi Thường Đạo Nhân: Cổ Dương Thú đã được cho uống thuốc tới ngày thứ 46. Phải đến tầng 2 Cổ Dương động trước khi nó xông ra.", new List<QuestStep>
            {
                Talk(DTT, "Diệp Tử Thu: Cổ Dương Thú là có thật, sư phụ từng muốn thu phục nhưng thấy nó quá hung dữ. Phi Thường Đạo Nhân đang ở tầng 1 Cổ Dương động, thiếu hiệp giúp ta hạ hắn."),
                Boss(CDD, "jxm_91", "Phi Thường Đạo Nhân", "Đã hạ Phi Thường Đạo Nhân, lấy được mảnh Hỏa luyện kim đơn và mật thư Tây Hạ. Về Côn Lôn báo cho Diệp Tử Thu."),
            }), lvl: 85),
            // Đoạn 27 Cổ Dương dị thú. 10 Hỏa Hồ Vĩ từ Xích Luyện Hỏa Hồ, 10 Ly Long Tu từ Liệt Nham Ly Long ở Cổ Dương động 2 (kill.txt 1240, 1239, rơi
            // 10%), bước 16 sang 17 ở Diệp Tử Thu: Award_XB_62 (250.000 × 2, 12,5 × 4) cộng guyangdong 1.000.000
            Q("xb55", "xb54", DTT, null, "Cổ Dương dị thú", 1500000, 50,
                "Đến tầng 2 Cổ Dương động tìm 10 Ly Long Tu và 10 Hỏa Hồ Vĩ để chế Tỏa yêu phù.",
                "Đủ rồi. Đây là Tỏa yêu phù và Đào Mộc Kiếm. Đến tầng 2 Cổ Dương động tìm đệ tử Côn Lôn, đưa Đào Mộc Kiếm và hỏi chỗ của Cổ Dương Thú.", new List<QuestStep>
            {
                Collect(CDD2, "jxm_157", "Hỏa Hồ Vĩ", 10, 0.10, "Đã có 10 Hỏa Hồ Vĩ."),
                Collect(CDD2, "jxm_154", "Ly Long Tu", 10, 0.10, "Đã có 10 Ly Long Tu. Về Côn Lôn cho Diệp Tử Thu."),
            }),
            // Bước 17: đưa Đào Mộc Kiếm cho Đệ Tử Côn Lôn ở Cổ Dương động 2, Cổ Dương Thú hiện ra, hạ (古阳兽.lua, bước 17 sang 18), bước 18 sang 19 ở Diệp
            // Tử Thu: Award_XB_63 (1.000.000 × 2, 25 × 4) cộng guyangshou 4.000.000
            Q("xb56", "xb55", DTT, null, "Cổ Dương Thú", 6000000, 100,
                "Đến tầng 2 Cổ Dương động tìm đệ tử Côn Lôn, đưa Đào Mộc Kiếm, hỏi chỗ của Cổ Dương Thú rồi hạ nó.",
                "Những người bị nhốt trong Cổ Dương Thú được nó nuôi dưỡng, uy lực có khi còn hơn cả nó. Đây là Tụ Linh Thất Thủ, trích máu khai phong, dùng Huyết Hồn Tinh Phách dụ dị vật bên trong ra mà diệt.", new List<QuestStep>
            {
                Talk(DTCL_CD, "Đệ Tử Côn Lôn: ra là bằng hữu của đại sư huynh. Cổ Dương Thú đã bị ta phong ấn nhưng ta cũng bị thương, phong ấn không giữ được lâu. Ngươi đến đúng lúc, giờ ta giải trừ phong ấn, ngươi phải cẩn thận."),
                Boss(CDD2, "jxm_154", "Cổ Dương Thú", "Đã hạ Cổ Dương Thú. Về Côn Lôn báo cho Diệp Tử Thu."),
            }),
            // Đoạn 28 Song sinh ngọc bội. Dùng Tụ Linh Thất Thủ ở Cổ Dương động 2 gọi Huyết Ma Nhân, hạ (血魔人.lua, bước 19 sang 20), bước 20 sang 21 ở Diệp
            // Tử Thu: Award_XB_64 (1.250.000 × 2, 25 × 4) cộng yezhiqiu 5.000.000, trang sức Khởi Phượng Ngọc (give_ss_award(64))
            With(Q("xb57", "xb56", DTT, null, "Song sinh ngọc bội", 7500000, 100,
                "Đến tầng 2 Cổ Dương động, dùng Tụ Linh Thất Thủ dụ dị vật bên trong Cổ Dương Thú ra rồi tiêu diệt.",
                "Mảnh ngọc bội này lấy từ Huyết Ma Nhân sao? Nó khớp với nửa mảnh của ta... Thì ra ta còn một người huynh trưởng mà phụ thân chưa từng nhắc tới. Sự việc đã kết thúc, ta phải về thăm phụ thân. Đa tạ thiếu hiệp.", new List<QuestStep>
            {
                Boss(CDD2, "jxm_157", "Huyết Ma Nhân", "Đã hạ Huyết Ma Nhân, trên người hắn có nửa mảnh ngọc bội. Về Côn Lôn đưa cho Diệp Tử Thu."),
            }), tpl: TPL_KPN),
        };

        /// <summary>
        /// NPC của chuỗi dựng thêm (vào QuestsJx2.NPCS): tên Việt theo autoexec.lua, chỗ đứng đổi bằng Tools/Jx2Gen/npc_spot.py --cell, model theo mẫu
        /// của AddNpc (张择端 đã có ở BP_DHH; 吐蕃小二 chưa có nên mượn 中原酒店小二, 北方老人2 mượn model Dã Tẩu [Đ]; 普通少年男1 như Tưởng Duy)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = ADH, Name = "Âu Dương Họa", Role = null, Map = "jx500", X = 192.5, Y = 214.5, Look = new Look { Body = "human", Model = Jx2Npcs.BP_DHH, Scale = 1 } }, // 欧阳画 → 张择端
            new NpcDef { Id = TIEU_NHI, Name = "Tiểu nhị", Role = null, Map = LMT, X = 127.5, Y = 166.5, Look = new Look { Body = "human", Model = "jx2:passby_002_002_002a:60", Scale = 1 }, Hint = "Quán trọ Long Môn" }, // 店小二 → 吐蕃小二 (mượn 中原酒店小二)
            new NpcDef { Id = XLBV, Name = "Xa Luân Bá Vương", Role = null, Map = LMT, X = 130.5, Y = 83.5, Look = new Look { Body = "human", Model = "jx2:enemy_102_102_102a:60", Scale = 1.08 } }, // 车轮霸王
            new NpcDef { Id = DIEP_LAO, Name = "Diệp Lão", Role = null, Map = "jx500", X = 173.5, Y = 141.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011a:60", Scale = 0.92 }, Hint = "Thương nhân" }, // 叶老 → 北方老人2 (mượn 谪臣 như Dã Tẩu)
            new NpcDef { Id = DTT, Name = "Diệp Tử Thu", Role = null, Map = "jx509", X = 133.5, Y = 102.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 叶子秋 → 昆仑男弟子 (như 昆仑弟子)
            new NpcDef { Id = TTB, Name = "Triệu Tử Bình", Role = null, Map = "jx509", X = 136.5, Y = 175.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 赵子平 → 昆仑男弟子 (như 昆仑弟子)
            new NpcDef { Id = TBH, Name = "Thác Bạt Hoằng", Role = null, Map = "jx500", X = 130.5, Y = 97.5, Look = new Look { Body = "human", Model = "jx2:passby_095_095_095a:60", Scale = 1 } }, // 拓拔弘 → 北方男性3
            new NpcDef { Id = TMMP, Name = "Tư Mã Minh Phong", Role = null, Map = "jx500", X = 115.5, Y = 221.5, Look = new Look { Body = "human", Model = "jx2:passby_491_491_491_491:70", Scale = 1.08 } }, // 司马鸣风
            new NpcDef { Id = TNL, Name = "Tôn Nhị Liên", Role = null, Map = LMT, X = 123.5, Y = 170.5, Look = new Look { Body = "human", Model = "jx2:passby_014_014d_014d:60", Scale = 1 } }, // 孙二琏 → 普通少年男1
            // Hai nhánh (đoạn 09 tới 28): mẫu theo AddNpc của autoexec.lua, model theo Tools/Jx2Gen/npc_models.tsv (đã nhập); mẫu chưa có kiểu hiển thị
            // riêng thì mượn kiểu gần nghĩa [Đ]: 游方大夫 (Tôn Phương Nhân) mượn chủ tiệm thuốc, 糖葫芦 (Đường Hồ Lô) mượn 江湖豪杰 như Jx2Npcs.NPC_BY_NAME
            new NpcDef { Id = AN_MINH, Name = "Ân Minh", Role = null, Map = QMD, X = 101.5, Y = 83.5, Look = new Look { Body = "human", Model = "jx2:passby_044_044_044a:60", Scale = 1 }, Hint = "Quang Minh tả sứ" }, // 殷铭 → 明教护法
            new NpcDef { Id = BA_TU, Name = "Thương nhân Ba Tư", Role = null, Map = "jx500", X = 175.5, Y = 224.5, Look = new Look { Body = "human", Model = "jx2:passby_108_108_108a:60", Scale = 1 } }, // 波斯商人
            new NpcDef { Id = DHL, Name = "Đường Hồ Lô", Role = null, Map = "jx500", X = 143.5, Y = 200.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Bán kẹo hồ lô" }, // 唐葫芦 → 糖葫芦 (mượn 江湖豪杰)
            new NpcDef { Id = TPN, Name = "Tôn Phương Nhân", Role = null, Map = "jx500", X = 146.5, Y = 114.5, Look = new Look { Body = "human", Model = "jx2:passby_001_001_001a:60", Scale = 1 }, Hint = "Thần y" }, // 孙方仁 → 游方大夫 (mượn chủ tiệm thuốc)
            new NpcDef { Id = LTV, Name = "Liễu Tùng Vân", Role = null, Map = "jx500", X = 97.5, Y = 125.5, Look = new Look { Body = "human", Model = "jx2:passby_086_086_086a:60", Scale = 1 } }, // 柳纵云 → 唐门门人新
            new NpcDef { Id = DTTH, Name = "Đường Thiên Thiên", Role = null, Map = "jx500", X = 204.5, Y = 198.5, Look = new Look { Body = "human", Model = "jx2:passby_085_085_085a:60", Scale = 1 }, Hint = "Thuật cải trang" }, // 唐芊芊 → 火器房主管
            new NpcDef { Id = LUU_TAM, Name = "Lưu Tam", Role = null, Map = DVC, X = 192.5, Y = 153.5, Look = new Look { Body = "human", Model = "jx2:passby_072_072_072a:60", Scale = 1 } }, // 刘三 → 村中少年
            new NpcDef { Id = DTTV, Name = "Dược thất thủ vệ", Role = null, Map = DVD, X = 159.5, Y = 61.5, Look = new Look { Body = "human", Model = "jx2:enemy_306_306_306_306b:75", Scale = 1 } }, // 药室看守人
            new NpcDef { Id = TMN, Name = "Thủ mộ nhân", Role = null, Map = HL1, X = 273.5, Y = 300.5, Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083d:70", Scale = 1.15 } }, // 守墓人
            new NpcDef { Id = TMTQ, Name = "Thủ mộ Tướng quân", Role = null, Map = HL2, X = 161.5, Y = 98.5, Look = new Look { Body = "human", Model = "jx2:enemy_316_316_316_316c:80", Scale = 1.5 } }, // 守墓将军
            new NpcDef { Id = NHTS, Name = "Ngũ Hành Trận Sứ", Role = null, Map = MCSM, X = 78.5, Y = 133.5, Look = new Look { Body = "human", Model = "jx2:passby_110_110_110_110:70", Scale = 1.08 } }, // 五行阵使
            new NpcDef { Id = BTT, Name = "Bạch Thiên Thành", Role = null, Map = MCSM, X = 137.5, Y = 41.5, Look = new Look { Body = "human", Model = "jx2:passby_104_104_104a:60", Scale = 1 } }, // 白天成 → 西北男性
        };
    }
}
