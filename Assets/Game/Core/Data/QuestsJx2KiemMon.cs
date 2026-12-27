// Chuỗi nhiệm vụ JX2 "Kiếm Môn quan" của Công Tôn Thư (vòng A1, nhiem-vu-jx2.md mục 8, chủ dự án giao 28/12/2026). Theo server JX2 offline:
// script/task/world/lizhi_襄阳/task_main.lua bước 25 tới 61 của biến TASK_XYTY (140), hai nhánh TASK_XY_ONE (141, Tổng binh Tương Dương) và
// TASK_XY_TWO (144, Tử Hạc Chân Nhân); NPC ở script/中原二区/{襄阳,剑门关,剑阁蜀道,伏牛山,武当,唐门,龙虎洞一层}/npc/; quái của bước ở
// settings/trigger/kill.txt dòng 518 tới 532; chỗ đứng NPC theo settings/task/task_info.txt và npc_pos_info.txt.
// Mỗi lần server gọi GivePlayerAward là một lần trả việc ở đây: kinh nghiệm = Exp_Award_List × 2 cộng world_task_exp.ini
// [bianjing_kouzhun_xiangyang]; danh vọng = Reputation_Award_List × 4, cố định (QuestDef.FameFix, không qua Points.SplitQuestFame);
// tiền 0 vì GivePlayerAward của server tắt Earn. QuestsJx2 nối QUESTS, NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham chiếu Quests,
// World hay QuestsJx2 trong phần khởi tạo.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2KiemMon
    {
        public const string ARC = "Công Tôn Thư: Kiếm Môn quan";
        /// <summary>Việc đầu: nối sau k9 (Cửu Đầu Kim Phụng) của nhánh 1B, mật thư trong người Kim Phụng gửi Thác Bạt Kỳ</summary>
        public const string FIRST = "km1", AFTER = "k9", LAST = "km22";
        /// <summary>
        /// NPC dựng thêm (QuestsJx2.NPCS): Công Tôn Thư ở Tương Dương (191,182 theo task_info), Thác Bạt Kỳ ở Kiếm Môn quan (164,187), Tử Hạc Chân Nhân
        /// ở Võ Đang (229,207), Độc Si ở Đường Môn (198,174), Lạc Phách Sơn tặc ở Phục Ngưu sơn (169,166). Tổng binh Tương Dương (襄阳郡守) có sẵn
        /// </summary>
        public const string CTT = "jx350_ctt", TBK = "jx310_tbk", THCN = "jx312_thcn", DOC_SI = "jx305_docsi", LPST = "jx311_lpst";
        /// <summary>Tổng binh Tương Dương (bảng tìm đường)</summary>
        const string TONG_BINH = "jx350_26";
        /// <summary>Vật phẩm kỹ năng sống của chuỗi (server: Sinh hoạt), bán ở Ngự Các khóa như Bánh Ngô (Shops.NGU_CAC_QUEST)</summary>
        public const string HOANG_LIEN = "hoang_lien", NHIEU_MINH_DAU = "nhieu_minh_dau", HAC_KHUYEN = "hac_khuyen_linh_huyet", HUYEN_HAC = "huyen_hac_linh_huyet", BICH_HUYET_SA = "bich_huyet_sa";

        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Thủ lĩnh hiện ra ở bãi `mob` (cao hơn bãi 2 cấp); bãi không có loại quái đó trên map thì hiện ở cửa map theo cấp nhân vật</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestStep Give(string npc, string item, double need, string say = null) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        /// <summary>
        /// Một lần trả việc ứng với một lần GivePlayerAward của server: xp, fame đúng số server; lvl là cấp bảng thưởng của lần đó (thấp nhất 30,
        /// vì chuỗi nối sau k9 cấp 30); itemQ khi server tặng trang bị
        /// </summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double lvl, double xp, double fame, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, Xp = xp, Gold = 0, FameFix = fame, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        // Quái của bước (Jx2Npcs): Kiếm Môn quan jx310 Tống đao binh jxm_116 (宋刀兵), Tống thương quân jxm_115 (宋军死士, server gọi Tống quân tử
        // sĩ), Đao Khách jxm_67; Kiếm Các Thục đạo jx309 Đao Tuyệt jxm_131, Kiếm Cuồng jxm_129; Trúc Ty động 1 jx317 Nữ kiếm khách jxm_336 (server
        // Nữ Hiệp Khách); Phục Ngưu sơn jx311 Kim đao binh jxm_121, Kim thương quân jxm_120, Kim tiễn binh jxm_122 (辽刀兵, 辽枪兵, 辽箭兵, server
        // gọi Liêu đao binh, Liêu thương quân, Liêu tiễn binh), Tà Tăng jxm_85, Pháp Sư Tây Hạ jxm_728; Long Hổ động 1 jx322
        const string KMQ = "jx310", KCTD = "jx309", PNS = "jx311", TTD = "jx317", LHD = "jx322";

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // Bước 25: mật hàm của Cửu Đầu Kim Phụng tới tay Thác Bạt Kỳ (task_25_01: Level_26 normal). Server không có người giao (mật hàm rơi từ Kim
            // Phụng); k9 trả ở Công Tôn Thư nên ông giao tiếp (trước đây là Hạ Hầu Cầm, người trả k9 cũ)
            Q("km1", AFTER, CTT, TBK, "Mật hàm gửi Thác Bạt Kỳ", 30, 23138, 12,
                "Mật hàm trong người Cửu Đầu Kim Phụng gửi Thác Bạt Kỳ ở Kiếm Môn Quan. Thiếu hiệp đã có mật thư, sao vẫn chưa đến Kiếm Môn Quan đưa cho Thác Bạt Kỳ?",
                "Ngươi là người Mộ Tuyết sơn trang ư? Sao không thấy Cửu Đầu Kim Phụng? [Thác Bạt Kỳ nhận mật hàm] Quân đội đã chuẩn bị sẵn sàng ở Kiếm Môn Quan chờ hiệu lệnh tập kích thành Tương Dương, ngươi mau về bẩm báo với trang chủ chuẩn bị phối hợp tác chiến.",
                new List<QuestStep>()),
            // Bước 26 tới 28: đội tiên phong Tây Hạ giả quân Tống (kill.txt 521, 522: 20 Tống đao binh, 20 Tống quân tử sĩ); task_28_01: Level_26 hard
            Q("km2", "km1", TBK, CTT, "Tiên phong Tây Hạ", 30, 25299, 20,
                "Quân đội đã chuẩn bị sẵn sàng ở Kiếm Môn Quan chờ hiệu lệnh tập kích thành Tương Dương. [Không xong rồi, quân đội Tây Hạ đã tiến vào Kiếm Môn Quan, cần phải tiêu diệt đội quân tiên phong trước.]",
                "Không nên hốt hoảng, từ từ nói. Tương Dương thành là yếu điểm, nếu bị công phá thì hậu quả không thể lường được. Khá lắm!", new List<QuestStep>
            {
                Kill(KMQ, "jxm_116", 20),
                Kill(KMQ, "jxm_115", 20, "Đội quân tiên phong đã bị tiêu diệt gần hết, quân Tây Hạ tạm thời không dám tiến đánh Tương Dương. Về bẩm báo với Công Tôn Thư tiền bối trước!"),
            }),
            // Bước 29, 30: Bố Trận đồ (kill.txt 523: quái Kiếm Môn quan rơi 5%); task_30_01: Level_28 easy
            Q("km3", "km2", CTT, null, "Bố Trận đồ Tây Hạ", 30, 30859, 4,
                "Việc đánh giặc trước giờ đều qua bố trận, nếu chúng ta có được bản đồ bày binh bố trận của địch thì phần thắng sẽ cao hơn. Thiếu hiệp đồng ý đến Kiếm Môn Quan tìm Bố Trận đồ của người Tây Hạ không?",
                "[Công Tôn Thư nghiên cứu kỹ Bố Trận đồ] Quân đội Tây Hạ chủ yếu là bộ binh, dùng thuật hóa trang để dễ trà trộn nhưng tốc độ di chuyển hơi chậm.", new List<QuestStep>
            {
                Collect(KMQ, "jxm_116", "Bố Trận đồ Tây Hạ", 1, 0.05, "Lấy được Bố Trận đồ của quân Tây Hạ. Về bẩm báo Công Tôn Thư."),
            }),
            // Bước 31, 32: ba tướng lĩnh của ba đại doanh (剑门关西夏将领, mẫu server cấp 40); task_32_01: Level_28 hell, trang sức Level_30
            Q("km4", "km3", CTT, null, "Ba tướng lĩnh Tây Hạ", 30, 43033, 28,
                "Bên trong Bố Trận đồ vẽ ra 3 đại doanh lớn trong Kiếm Môn Quan, mỗi đại doanh đều có tướng lĩnh thống soái. Nếu có thể tập kích giết chết tướng lĩnh quân đội, Tây Hạ lập tức đại loạn.",
                "Ta thấy thiếu hiệp đi hơi lâu có chút lo lắng, nhưng thiếu hiệp bình an trở về là tốt rồi. [Công Tôn Thư đọc thư] Không xong rồi, người Tây Hạ đã huy động cả Nhất Phẩm đường.", new List<QuestStep>
            {
                Boss(KMQ, "jxm_67", "Tây Hạ Tướng Lĩnh"),
                Boss(KMQ, "jxm_67", "Tây Hạ Tướng Lĩnh"),
                Boss(KMQ, "jxm_67", "Tây Hạ Tướng Lĩnh", "Đã hạ cả 3 tướng lĩnh Tây Hạ, trên người họ có mấy bức thư. Về bẩm báo Công Tôn Thư."),
            }, 1),
            // Bước 33, 34: 10 Nhất Phẩm bài (kill.txt 525: quái Kiếm Các Thục đạo rơi 25%); task_34_01: Level_30 easy
            Q("km5", "km4", CTT, null, "Nhất Phẩm bài", 30, 26029, 4,
                "Trong thư ghi bọn Nhất Phẩm đường tập kết ở Kiếm Các Thục Đạo, công việc họ chuyên ám sát tướng lĩnh, trộm cắp văn thư. Thiếu hiệp đánh bại bọn chúng lấy được tín vật sẽ có lúc hữu dụng.",
                "Thiếu hiệp về rồi à? Có thu được gì không? [Xem danh bài thành viên Nhất Phẩm đường] Khá lắm!", new List<QuestStep>
            {
                Collect(KCTD, "jxm_131", "Nhất Phẩm bài", 10, 0.25, "Đã thu thập đủ 10 Nhất Phẩm bài. Về bẩm báo Công Tôn Thư."),
            }),
            // Bước 35: dò Thác Bạt Kỳ (task_35_01: Level_30 easy)
            Q("km6", "km5", CTT, TBK, "Thử Thác Bạt Kỳ", 30, 26029, 4,
                "Ngươi tiếp tục đi Kiếm Môn Quan tìm Thác Bạt Kỳ, xem hắn có phản ứng gì không?",
                "Ngươi đến làm gì nữa? [Thấy Nhất Phẩm bài] Là... đại nhân đó sao, tiểu nhân không biết, xin thứ tội! Tiểu nhân sẽ cho người điều tra vụ này, giờ đại nhân về Kiếm Các Thục Đạo nói giúp với Gia Luật Bá Nham gia hạn thêm vài ngày.",
                new List<QuestStep>()),
            // Bước 36, 37: Gia Luật Bá Nham (野利霸岩, mẫu server cấp 32) ở Kiếm Các Thục đạo (188,200); task_37_01: Level_30 hell
            Q("km7", "km6", TBK, CTT, "Gia Luật Bá Nham", 30, 42170, 28,
                "Tiểu nhân biết lỗi! Mong tiền bối nói giúp vài câu trước Gia Luật Kim Cang đại nhân. [Thì ra Gia Luật Bá Nham là một trong Thập đại kim cang của Nhất Phẩm đường, đang làm đốc quân ở Kiếm Các Thục Đạo.]",
                "Ta thấy khí sắc thiếu hiệp không được tốt, có phải bị người Nhất Phẩm đường đả thương? Là ta phải chúc mừng thiếu hiệp mới đúng vì đã lập được công lớn. [Công Tôn Thư xem qua chiếc bình sứ] Bên trong bình chứa một số dược liệu, nhất thời ta không biết chúng là gì.", new List<QuestStep>
            {
                Boss(KCTD, "jxm_131", "Gia Luật Bá Nham", "Gia Luật Bá Nham gục ngã, trên người hắn có một chiếc bình sứ. Về bẩm báo Công Tôn Thư."),
            }),
            // Bước 38: bình sứ tới Độc Si ở Đường Môn (task_38_01: Level_30 easy)
            Q("km8", "km7", CTT, DOC_SI, "Bình sứ bí ẩn", 30, 26029, 4,
                "Bên trong bình chứa một số dược liệu, nhất thời ta không biết chúng là gì, ngươi thử đến Đường Môn hỏi Độc Si xem.",
                "Ngươi là ai? Độc dược gì nữa đây? Đưa ta xem! [Độc Si xem ngửi xong liền lấy nút chai đậy lại] Đây là Bi Tô Thanh Phong, loại độc vô sắc vô vị của Nhất Phẩm đường, ai trúng phải trong 12 canh giờ không thể cử động. Ta có cách giải!",
                new List<QuestStep>()),
            // Bước 39, 40: thuốc giải tạm (kill.txt 526: Nữ Hiệp Khách rơi Mê hồn hương 25%; Hoàng liên, Nhiễu minh đậu từ kỹ năng canh tác); task_40_01: Level_30 easy
            Q("km9", "km8", DOC_SI, null, "Thuốc giải của Độc Si", 30, 26029, 4,
                "Hãy vào Trúc Ty động tìm Nữ Kiếm khách lấy 10 Mê hồn hương, tìm thêm 10 Hoàng liên, 5 phần Nhiễu minh đậu. [Độc Si mở bình ra hít mạnh một cái... Xem ra hắn ta bị điên rồi, mau giúp tìm thuốc giải thôi.]",
                "Khụ... Khụ! Bi Tô Thanh Phong quả nhiên lợi hại, tay chân ta phải qua 12 canh giờ mới có thể cử động. Lần này lão phu sơ ý đánh giá thấp loại độc dược này, hy vọng sẽ tìm ra phương thuốc giải độc.", new List<QuestStep>
            {
                Collect(TTD, "jxm_336", "Mê hồn hương", 10, 0.25, "Thu thập đủ Mê hồn hương."),
                Give(DOC_SI, HOANG_LIEN, 10, "[Độc Si dùng số Hoàng liên bạn mang đến]"),
                Give(DOC_SI, NHIEU_MINH_DAU, 5, "[Độc Si dùng số thuốc bạn mang đến]"),
            }),
            // Bước 41, 42: thuốc giải trên người thích khách Nhất Phẩm đường (kill.txt 525: 20%); task_42_01: Level_30 easy
            Q("km10", "km9", DOC_SI, CTT, "Thuốc giải Bi Tô Thanh Phong", 30, 26029, 4,
                "Ngươi thử đến Nhất Phẩm đường xem người bỏ độc có mang thuốc giải không? Thuốc giải chắc chắn ở trên người bỏ độc, hãy mau đến Kiếm Các Thục Đạo nghĩ cách đánh bại Đao Tuyệt, Kiếm Cuồng.",
                "Thiếu hiệp tìm được thuốc giải chưa? Loại độc lợi hại như vậy, nếu người Tây Hạ dùng chúng làm vũ khí thì thật nguy hiểm, xem ra ngươi phải mau chóng tìm ra thuốc giải.", new List<QuestStep>
            {
                Collect(KCTD, "jxm_129", "Thuốc giải Bi Tô Thanh Phong", 5, 0.2, "Lấy được 5 phần thuốc giải từ thích khách Nhất Phẩm đường. Về bẩm báo Công Tôn Thư."),
            }),
            // Bước 43, 44: phá 5 rương độc dược (kill.txt 527, mẫu Rương độc dược cấp 34); task_44_01: Level_30 easy, quần Level_33
            Q("km11", "km10", CTT, null, "Rương độc dược", 30, 26029, 4,
                "Nếu dùng độc làm vũ khí thì cần phải tích trữ nhiều. Thiếu hiệp đến Kiếm Các Thục Đạo tìm nơi cất giấu độc dược, phá hủy chúng!",
                "Thiếu hiệp đã hóa giải được cuộc tấn công của Tây Hạ, Trường Ca Môn chúng ta không biết cảm kích ra sao. [Mang công văn Liêu Quốc giao cho Công Tôn Thư] Đúng như thiếu hiệp dự đoán, cuộc tấn công lần này do nước Liêu khiêu khích, họ dùng thủ đoạn khuyên phục Tây Hạ bao quanh Kiếm Các với ý đồ công đánh thành Tương Dương.", new List<QuestStep>
            {
                Look(KCTD, "Rương độc dược", 5, "jxm_131", "Đã phá hủy 5 rương độc dược, trong kho có công văn của Liêu Quốc. Về bẩm báo Công Tôn Thư."),
            }, 1),
            // Bước 45: dò la ở Phục Ngưu sơn (task_45_01: Level_32 easy)
            Q("km12", "km11", CTT, LPST, "Lạc Phách Sơn tặc", 32, 36002, 4,
                "Thiếu hiệp giúp ta đến Phục Ngưu sơn dò la được không? Hãy tìm đám Sơn tặc ở đó dò la tin tức.",
                "Xin tha mạng! Không phải ngươi định truy giết ta à? Tiểu nhân vốn là nông dân, do thu hoạch không tốt nên cùng một số huynh đệ lên Phục Ngưu sơn làm giặc cỏ. Công việc chỉ giúp quét dọn, nào ngờ có đám quân sĩ nước Liêu ập đến, các anh em khác đã chết trong trận loạn chiến đó, riêng tiểu nhân may mắn thoát chết.",
                new List<QuestStep>()),
            // Bước 46 tới 49: báo thù cho huynh đệ sơn trại (kill.txt 528 tới 530: 15 mỗi loại); task_49_01: Level_32 easy
            Q("km13", "km12", LPST, null, "Báo thù cho sơn trại", 32, 36002, 4,
                "Chỉ cần thiếu hiệp giúp tiểu nhân giết mấy tên Liêu binh trả thù cho các huynh đệ, ta sẽ không giấu giếm bất cứ chuyện gì.",
                "Đa tạ thiếu hiệp đã giúp đỡ! Xin hỏi thiếu hiệp đã gặp qua đám cao thủ Tà tăng chưa? Xem cách ăn mặc của họ giống Tà tăng của Hoàng giáo, có lẽ từ bên Tây Hạ qua. Vừa nãy họ niệm chú lên người mấy huynh đệ. Thiếu hiệp ra tay cứu họ được không?", new List<QuestStep>
            {
                Kill(PNS, "jxm_121", 15),
                Kill(PNS, "jxm_120", 15),
                Kill(PNS, "jxm_122", 15),
            }),
            // Bước 50: hỏi kế Tử Hạc Chân Nhân ở Võ Đang (task_50_01: Level_32 easy)
            Q("km14", "km13", LPST, THCN, "Tà tăng Tây Hạ", 32, 36002, 4,
                "Phục Ngưu sơn có đám tà tăng Tây Hạ dùng tà pháp hại người. Ở đây cách Võ Đang không xa, thiếu hiệp hãy đến Võ Đang gặp Tử Hạc Chân Nhân xem có cách gì phá giải không.",
                "Sao ngươi u sầu vậy? Thiên Nhãn Châu màu trắng tương ứng với Tức pháp, màu đen tương ứng với Chu pháp, màu vàng tương ứng với Tăng pháp, màu đỏ tương ứng với Hoài pháp. Tăng nhân Tây Hạ dùng Chu pháp, tất nhiên họ sẽ mang theo Thiên Nhãn Châu.",
                new List<QuestStep>()),
            // Bước 51, 52: 10 Hắc sắc Thiên Nhãn Châu (kill.txt 531: Tà Tăng rơi 20%), 5 Hắc Khuyển Linh Huyết (kỹ năng sống); task_52_01: Level_32 easy
            Q("km15", "km14", THCN, null, "Hắc sắc Thiên Nhãn Châu", 32, 36002, 4,
                "Ngươi tìm một ít Thiên Nhãn Châu màu đen về, nhớ thu thập thêm Hắc Khuyển Linh Huyết, ta sẽ có cách.",
                "[Tử Hạc Chân Nhân cầm vật phẩm trong tay niệm chú] Đây là Thiên Linh Phá Tà Châu, ngươi đem cho hắn uống là có thể giải trừ tà ma.", new List<QuestStep>
            {
                Collect(PNS, "jxm_85", "Hắc sắc Thiên Nhãn Châu", 10, 0.2, "Đã thu thập đủ Hắc sắc Thiên Nhãn Châu."),
                Give(THCN, HAC_KHUYEN, 5, "Ngươi đợi ta một lát."),
            }),
            // Bước 53: Thiên Linh Phá Tà Châu cứu huynh đệ sơn tặc (task_53_01: Level_32 hard, trang sức Level_35)
            Q("km16", "km15", THCN, LPST, "Thiên Linh Phá Tà Châu", 32, 43592, 20,
                "Đem Thiên Linh Phá Tà Châu cho Lạc Phách Sơn tặc để giải cứu huynh đệ hắn.",
                "Thiếu hiệp về rồi ư? Huynh đệ của ta xem như được cứu rồi. [Lạc Phách Sơn tặc uống thuốc] Đại ơn đại đức của thiếu hiệp không biết lấy gì đền đáp. Lúc nãy tiểu nhân nghe đám Tà tăng có nhắc bày bố trận pháp trong Kiếm Môn Quan, đại nhân nhớ thận trọng! Đây có tấm bản đồ Phục Ngưu sơn và tình hình binh lực quân Liêu, tặng đại nhân xem như đền ơn cứu mạng.",
                new List<QuestStep>(), 1),
            // Bước 54: bản đồ về Công Tôn Thư (không có thưởng), chia binh hai đường; nhánh một bước 1 ở Tổng binh (one task_01_01: Level_34 easy)
            Q("km17", "km16", LPST, TONG_BINH, "Binh phân lưỡng lộ", 34, 30614, 4,
                "Mang bản đồ Phục Ngưu sơn cho Công Tôn Thư.",
                "Công việc bề bộn, tiếp đón không được chu đáo! Thì ra là người của Công Tôn tiên sinh. Mấy ngày gần đây tình hình ngoài ải khác thường, thì ra là quân Liêu đang điều động binh mã. Thật đa tạ thiếu hiệp và Công Tôn tiên sinh đã vất vả.", new List<QuestStep>
            {
                Talk(CTT, "[Công Tôn Thư xem qua bản đồ] Xem ra nước Liêu và Tây Hạ đã chuẩn bị sẵn, nhưng trước giờ tà không thể thắng chánh. Chỉ còn cách chia binh hai đường cùng tiến đánh. Ngươi mau tìm Tổng binh Tương Dương thương thuyết tiến đánh doanh trại Liêu quân trước. Còn về trận pháp phải nhờ Tử Hạc Chân Nhân chỉ cách phá giải."),
            }),
            // Nhánh một của Tổng binh: đốt hai lầu canh (193,190; 169,178), đốt lương thảo, quân nhu (192,167) bằng thuốc nổ (Item_hy.lua); rồi nhánh hai
            // bước 1 ở Tử Hạc Chân Nhân (two_01_01: Level_36 easy). Server làm hai nhánh song song, ở đây nối tiếp
            Q("km18", "km17", TONG_BINH, THCN, "Dã hỏa liệu nguyên", 36, 40221, 8,
                "Ta đã nghiên cứu kỹ sơ đồ! Liêu quân ở Phục Ngưu Sơn chia làm 2 nhánh, mỗi bên đều có Lầu canh. Thiếu hiệp tìm cách xâm nhập vào đốt 2 lầu canh của chúng. Thừa lúc Liêu quân hoảng loạn ta sẽ đưa binh xông vào, nhất định sẽ chiếm được hai doanh trại của chúng.",
                "Ngươi phá giải bùa chú chưa? Hừm! Bọn chúng dám dùng pháp thuật đồ sát sinh linh!", new List<QuestStep>
            {
                Look(PNS, "Lầu canh quân Liêu", 2, "jxm_122", "Đã đốt 2 lầu canh của quân Liêu. Về báo cho Tổng binh Tương Dương."),
                Talk(TONG_BINH, "Thiếu hiệp tuổi trẻ tài cao! Phá được 2 Lầu canh khiến nhuệ khí địch quân giảm sút rất nhiều! Quân Liêu thế lực tuy mạnh nhưng binh pháp rất kém, lương thảo nuôi quân chúng không biết bảo quản. Chi bằng ta cướp sạch lương thảo thì không cần đánh chúng cũng thất bại rồi."),
                Look(PNS, "Lương thảo quân Liêu", 1, "jxm_121", "Lương thảo và quân nhu của quân Liêu đã cháy rụi. Trận pháp của Tà tăng thì phải nhờ Tử Hạc Chân Nhân."),
            }),
            // Nhánh hai bước 2: 10 Huyền Hạc Linh Huyết, 10 Bích Huyết Sa (kỹ năng sống) đổi Phá Chú thủy (two_02_01: Level_36 easy)
            Q("km19", "km18", THCN, null, "Phá Chú thủy", 36, 40221, 8,
                "[Bùa chú đã hóa giải, nhưng Tà tăng Tây Hạ lại dùng trận pháp công đánh Kiếm Môn Quan] Ngươi mau giúp ta tìm 10 Huyền Hạc Linh Huyết, 10 Bích Huyết Sa, ta sẽ có cách phá giải.",
                "[Tử Hạc Chân Nhân lấy một chiếc bình bằng đồng bỏ thuốc vào trong niệm chú] Ta đã chuẩn bị Phá Chú thủy, chỉ cần ngươi dùng chúng tưới vào người chủ trì trận pháp là được.", new List<QuestStep>
            {
                Give(THCN, HUYEN_HAC, 10, "Tìm được rồi ư?"),
                Give(THCN, BICH_HUYET_SA, 10),
            }),
            // Nhánh hai bước 3: 3 Pháp Sư Tây Hạ (180,196; 169,193; 181,187); hai nhánh xong thì về Công Tôn Thư, bước 56 (task_56_01: Level_32 hell
            // trang sức Level_40 và Level_36 hell quần Level_41, gộp một lần trả)
            Q("km20", "km19", THCN, CTT, "Phục Ngưu sơn đấu pháp", 36, 103559, 60,
                "Trận pháp bố trí xong sẽ có Võ tăng hộ giá, ngươi phải hết sức cẩn thận! Mang Phá Chú thủy tiêu diệt 3 Pháp Sư Tây Hạ.",
                "Thiếu hiệp đã đẩy lui được binh lính nước Liêu và Tây Hạ, đúng là phúc của muôn dân. Khá lắm! Thiếu hiệp quả có khí phách hiệp khách, mỗ đây rất muốn kết giao một người như vậy.", new List<QuestStep>
            {
                Kill(PNS, "jxm_728", 3, "Rắc Phá Chú thủy lên thi thể Pháp Sư Tây Hạ, trận pháp đã phá. Về bẩm báo Công Tôn Thư."),
            }, 1),
            // Bước 57: mảnh Sơn Hà Xã Tắc (task_57_01: Level_40 easy)
            Q("km21", "km20", CTT, LPST, "Mảnh Sơn Hà Xã Tắc", 40, 46973, 8,
                "Thiếu hiệp còn phát hiện gì thêm ở Phục Ngưu sơn không? [Mật hàm báo cho tiền tuyến Nhất Phẩm đường và Thiên Âm giáo: bọn họ vì mảnh Sơn Hà Xã Tắc mà đến Phục Ngưu sơn] Nếu đã vậy thiếu hiệp đồng ý đến Phục Ngưu sơn dò la thêm một lần không? Không chừng biết được tung tích của bản đồ Sơn Hà Xã Tắc.",
                "Ân nhân tìm ta có chuyện gì? [Hỏi về mảnh bản đồ Sơn Hà Xã Tắc] Nhớ ra rồi, đó là món bảo bối của trại chủ ta. Từ lúc có nó ông ta tỏ thái độ nóng nảy với các huynh đệ, thường la mắng đánh đập. Hơn nữa bản đồ xuất hiện thì Liêu binh và Tăng nhân Tây Hạ cũng kéo đến, xem ra đây không phải vật cát tường.",
                new List<QuestStep>()),
            // Bước 58, 59: Đầu lĩnh Sơn tặc (伏牛山大王, mẫu server cấp 32) ở Long Hổ động 1 (187,207), rơi mật hàm Lương Sơn; task_59_01: Level_40 hell,
            // áo Level_45. Bãi Lưu Khấu của Long Hổ động 1 là cấp 59, nên thủ lĩnh hiện ra ở cửa động theo cấp nhân vật (khuôn Sơn tặc jxm_50)
            Q("km22", "km21", LPST, CTT, "Long Hổ thôn sơn hà", 40, 73928, 32,
                "Nghe nói trại chủ đang trốn trong Long Hổ động, đại nhân thử đến đó tìm xem!",
                "Thiếu hiệp tìm ra tung tích mảnh Sơn Hà Xã Tắc chưa? [Công Tôn Thư xem qua bức mật hàm của Lương Sơn] Ta tạm thời giữ lại bức thư. Thiếu hiệp cố gắng thêm.", new List<QuestStep>
            {
                Boss(LHD, "jxm_50", "Đầu lĩnh Sơn tặc", "Đầu lĩnh Sơn tặc gục ngã, trên người hắn có bức mật hàm của Lương Sơn. Về bẩm báo Công Tôn Thư."),
            }, 1),
        };

        /// <summary>
        /// NPC của chuỗi dựng thêm (vào QuestsJx2.NPCS): tên Việt theo lời thoại server, chỗ đứng đổi bằng Tools/Jx2Gen/npc_spot.py, model theo bảng
        /// đổi tên npc_replace_name của server (Jx2Npcs.NPC_BY_NAME đã có kiểu hiển thị của bốn người; Công Tôn Thư mang mẫu 程颐, Jx2Npcs.KM_CONGTONTHU)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = CTT, Name = "Công Tôn Thư", Role = null, Map = "jx350", X = 168.5, Y = 127.5, Look = new Look { Body = "human", Model = Jx2Npcs.KM_CONGTONTHU, Scale = 1 } }, // 公孙书 → 程颐
            new NpcDef { Id = TBK, Name = "Thác Bạt Kỳ", Role = null, Map = KMQ, X = 106.5, Y = 183.5, Look = new Look { Body = "human", Model = "jx2:passby_093_093_093a:60", Scale = 1 } }, // 拓跋其 → 北方男性1
            new NpcDef { Id = THCN, Name = "Tử Hạc Chân Nhân", Role = null, Map = "jx312", X = 242.5, Y = 181.5, Look = new Look { Body = "human", Model = "jx2:passby_031_031a_031a:60", Scale = 1 } }, // 紫鹤真人 → 武当掌门
            new NpcDef { Id = DOC_SI, Name = "Độc Si", Role = null, Map = "jx305", X = 111.5, Y = 111.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011d:60", Scale = 0.92 } }, // 毒痴 → 司马光
            new NpcDef { Id = LPST, Name = "Lạc Phách Sơn tặc", Role = null, Map = PNS, X = 61.5, Y = 127.5, Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017e:60", Scale = 1 } }, // 落魄的山贼 → 西夏将领2
        };
    }
}
