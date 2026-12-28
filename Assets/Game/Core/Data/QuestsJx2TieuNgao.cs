// Chuỗi phụ tuyến JX2 "Tiếu Ngạo" (笑傲) của bảng việc thế giới mới, việc 1 tới 13 (docs/thiet-ke/nhiem-vu-tieu-ngao.md, chủ dự án giao 28/12/2026).
// Theo server JX2 offline: settings/gtask/gtask_main.txt dòng 3 tới 15 (người giao, người nhận trả, điều kiện, thưởng), gtask_condition.txt
// (30001 cấp 80, 30003 tới 30008, 30122, 30128, 30134, 30135), gtask_prize.txt (30019 tới 30032 kinh nghiệm), gtask_dialog.txt (lời thoại),
// gtask_tsdl.txt (rơi Thanh Lang Vương Nha, Thổ Lang Vương Nha 100%, Ác Là Huyết, Mật Cóc Độc 80%), settings/trigger/kill.txt dòng 185 tới 187
// (hạ 10 Sói xám, 10 Sói xanh thì Thổ Lang Vương, Thanh Lang Vương hiện; Bao trưởng lão), script/task/global_task/trigger.lua, task/item/
// 清灵散.lua, 引魂铃.lua (dùng Thanh Linh Tán, Dẫn Hồn Linh), task/npc/百姓李华.lua, 百姓小翠.lua; NPC dựng ở script/global/autoexec.lua hàm
// dialog_npc_create (dòng 2169 tới 2290). Việc 14 trở đi cần map 6009 tới 6018 (Đại hội võ lâm, Hắc Mộc Nhai, Mai Trang) game chưa có nên chưa làm.
// Kinh nghiệm đúng số Exp của gtask_prize (gf_Modify('Exp') cộng thẳng, không nhân), không danh vọng (FameFix 0), tiền 0. QuestsJx2 nối QUESTS,
// NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham chiếu Quests, World hay QuestsJx2 trong phần khởi tạo.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2TieuNgao
    {
        public const string ARC = "Tiếu Ngạo";
        public const string FIRST = "tng1", LAST = "tng13";
        /// <summary>Cấp nhận (gtask_condition 30001: Lv 80); các việc sau chỉ cần việc trước đã trả (ExTask 30002)</summary>
        public const double LVL = 80;
        /// <summary>
        /// NPC có sẵn: Chủ tửu lâu ở Phụng Tường (người giao việc 1, server cho mọi Chủ tửu lầu của bảy thành giao, lời thoại nhắc Phượng Tường phủ),
        /// Nhạc Bất Quần ở Hoa Sơn (Jx2Maps, AddNpc 502, 1682, 3102), Bách Hiểu Sinh ở Biện Kinh, Bạch Doanh Doanh ở Ngũ Độc giáo (QuestsJx2TrinhQuanChi),
        /// Tử Hạc Chân Nhân ở Võ Đang (QuestsJx2KiemMon), Thợ rèn Lưu ở Tương Dương
        /// </summary>
        public const string CHU_TUU = "jx500_00", NBQ = "jx502_nbq", BHS = "jx200_50", BACH = "jx407_bachdoanhdoanh", THCN = "jx312_thcn", LUU = "jx350_18";
        /// <summary>NPC dựng thêm (NPCS): Bao trưởng lão ở Hắc Phong động (215, 1748, 3066), Lý Lão (507, 1686, 3322), Tiểu Thúy (507, 1706, 3384),
        /// Lý Hoa (507, 1632, 3374) ở Long Môn trấn</summary>
        public const string BAO = "jx215_baotl", LY_LAO = "jx507_lylao", TIEU_THUY = "jx507_tieuthuy", LY_HOA = "jx507_lyhoa";
        /// <summary>Ngọc Linh tán 1/0/14 và Lộ thủy 2/0/351 của việc 10: server bán ở tiệm thuốc, game bán ở Ngự Các khóa 1 linh thạch khóa như món
        /// nhiệm vụ khác (Shops.NGU_CAC_QUEST) [Đ]</summary>
        public const string NGOC_LINH = "ngoc_linh_tan", LO_THUY = "lo_thuy";
        // Quái (Jx2Npcs): Bắc Tuyền Châu jx108 Sói xám jxm_331 (小土狼), Sói xanh jxm_332 (小青狼); Bạch Thủy động 2 jx417 ác là jxm_1111 (啼血鸦);
        // Vân Mộng Trạch jx151 Cóc jxm_32 (毒蟾蜍); Hắc Phong động jx215 Thương Tà jxm_127 (黑风剑客) làm mẫu cho Bao trưởng lão [Đ]
        const string BAC_TC = "jx108", BACH_THUY_2 = "jx417", VAN_MONG = "jx151", HAC_PHONG = "jx215", LONG_MON = "jx507";

        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Kill(string map, string mob, double need, string say) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        static QuestStep Give(string npc, string item, double need, string say) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        /// <summary>Thủ lĩnh hiện ra cạnh `near` (bãi quái mob, hay NPC đứng ở map đó), dùng hình của quái mob</summary>
        static QuestStep Boss(string map, string mob, string name, string near, string say) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = near, Need = 1, Say = say };
        /// <summary>Tới nơi: vật đặt cạnh NPC `near` của map (dùng Thanh Linh Tán, Dẫn Hồn Linh khi vào Long Môn trấn)</summary>
        static QuestStep Reach(string map, string obj, string near, string say) => new QuestStep { Kind = "reach", Map = map, Obj = obj, Near = near, Need = 1, Say = say };
        /// <summary>Một việc của bảng gtask: kinh nghiệm đúng số server, không danh vọng, không tiền; cấp nhận 80 cho cả chuỗi</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double xp, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = LVL, Xp = xp, Gold = 0, FameFix = 0, Text = text, Done = done, Steps = steps };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // Việc 1 (Chủ tửu lầu → Nhạc Bất Quần): prize 30001 & 30019, 3.000.000 kinh nghiệm
            Q("tng1", null, CHU_TUU, NBQ, "Tìm kỳ dược kháng độc", 3000000,
                "Thật xin lỗi khách quan, rau thịt có ngay nhưng rượu ngon thì hết rồi. Rượu tốt của tiểu điếm đều làm ở Long Môn trấn lân cận, mấy ngày nay họ bỗng không giao hàng nữa, khách đến dùng cơm đều nói bá tánh cả Long Môn trấn bị trúng độc. Giờ không ai dám bén mạng tới đó. Nghe nói phái Hoa Sơn có một loại kỳ dược chống bách độc, thiếu hiệp nên tìm chưởng môn Hoa Sơn Nhạc Bất Quần hỏi thăm trước đã.",
                "Thiếu hiệp đến Hoa Sơn có việc gì sao? Bá tánh Long Môn trấn trúng kỳ độc của tà phái ư? Thân là nhân sĩ võ lâm, ta sao có thể làm ngơ. Kỳ dược thiếu hiệp cần tìm chính là Thanh Linh Tán do Hoa Sơn đặc chế, nhưng dược liệu hiện không đủ.",
                new List<QuestStep>()),
            // Việc 2 (Nhạc Bất Quần): điều kiện 30003 Thanh Lang Vương Nha, 30004 Thổ Lang Vương Nha; trigger 1246, 1247 hạ 10 Sói xám, 10 Sói xanh
            // thì vua sói hiện (trigger.lua xiaotulang, xiaoqinglang), nanh rơi 100% (gtask_tsdl); prize 30020, 6.000.000 kinh nghiệm
            Q("tng2", "tng1", NBQ, null, "Thu thập nguyên liệu chế dược", 6000000,
                "Thiếu hiệp giúp ta tìm Thanh Lang Vương Nha và Thổ Lang Vương Nha làm dược liệu chế thuốc. Chỉ cần tới Bắc Tuyền Châu tiêu diệt 10 Sói xanh và 10 Sói xám thì Thanh Lang Vương và Thổ Lang Vương sẽ xuất hiện. Ta chờ tin tốt từ thiếu hiệp.",
                "Thiếu hiệp quả nhiên thân thủ bất phàm, thu thập dược liệu nhanh như thế. Ta lập tức đi chế dược đây.", new List<QuestStep>
            {
                Kill(BAC_TC, "jxm_332", 10, "Đã hạ 10 Sói xanh, trong bầy vang lên tiếng tru của Thanh Lang Vương."),
                Boss(BAC_TC, "jxm_332", "Thanh Lang Vương", "jxm_332", "Thanh Lang Vương gục xuống, thu được Thanh Lang Vương Nha."),
                Kill(BAC_TC, "jxm_331", 10, "Đã hạ 10 Sói xám, Thổ Lang Vương đã đánh hơi thấy thiếu hiệp."),
                Boss(BAC_TC, "jxm_331", "Thổ Lang Vương", "jxm_331", "Thổ Lang Vương gục xuống, thu được Thổ Lang Vương Nha. Mang hai chiếc nanh về cho Nhạc Bất Quần."),
            }),
            // Việc 3 (Nhạc Bất Quần → Bách Hiểu Sinh): action 30002 tặng Thanh Linh Tán; điều kiện 30134 (biến 2958 = 3): dùng Thanh Linh Tán
            // (清灵散.lua), gặp Lý Hoa (百姓李华.lua) rồi Tiểu Thúy (百姓小翠.lua) ở Long Môn trấn; prize 30021, 3.000.000 kinh nghiệm
            Q("tng3", "tng2", NBQ, BHS, "Tìm hiểu tình hình bá tánh", 3000000,
                "Đây chính là Thanh Linh Tán. Vào Long Môn trấn thì thiếu hiệp hãy dùng ngay để phòng thân. Nếu phát hiện sự tình nghiêm trọng, thiếu hiệp có thể tới Biện Kinh tìm Bách Hiểu Sinh cầu trợ.",
                "Đúng thế, xin hỏi thiếu hiệp tìm ta có việc chi? Có việc gì cứ nói, nếu là việc trong khả năng của ta, ta sẽ hết lòng giúp đỡ.", new List<QuestStep>
            {
                Reach(LONG_MON, "Long Môn trấn", LY_HOA, "Đã dùng Thanh Linh Tán do Nhạc Bất Quần luyện chế, bách độc bất xâm. Hỏi thăm bá tánh trong trấn xem sao."),
                Talk(LY_HOA, "Bá tánh Lý Hoa: Nhật Nguyệt Thần Giáo, nhất thống giang hồ, nhật xuất đông phương, nhất thế bất bại. Vị đại ca này nói gì vậy, tới hỏi vị đại tỷ kia xem sao."),
                Talk(TIEU_THUY, "Bá tánh Tiểu Thúy: Nhật Nguyệt Thần Giáo, nhất thống giang hồ, nhật xuất đông phương, nhất thế bất bại. Có phải mọi người đã trúng độc của Nhật Nguyệt Thần Giáo không? Cả Long Môn trấn không ai nói rõ được, Nhạc chưởng môn có dặn Bách Hiểu Sinh ở Biện Kinh học thức uyên bác, hẳn sẽ biết điều gì đó."),
            }),
            // Việc 4 (Bách Hiểu Sinh → Bạch Doanh Doanh): điều kiện 30128 (việc 3 đã xong); prize 30023, 3.000.000 kinh nghiệm
            Q("tng4", "tng3", BHS, BACH, "Thỉnh giáo Bạch Doanh Doanh", 3000000,
                "Thì ra bá tánh nơi ấy quả thật đã trúng độc. Chỉ là độc dược thế gian đa dạng phức tạp. Bạch Doanh Doanh của Ngũ Độc giáo tinh thông thế gian kỳ độc, thiếu hiệp có thể đến thỉnh giáo cô ta, ta tin thiếu hiệp sẽ tìm được đáp án cần biết.",
                "Hahaha, thiếu hiệp đến Ngũ Độc giáo tìm ta có việc chi? Phải chăng muốn nếm thử độc dược mới ta vừa tinh chế?",
                new List<QuestStep>()),
            // Việc 5 (Bạch Doanh Doanh): action 30003 tặng Thanh Phong Bình; điều kiện 30005 (10 Ác Là Huyết, rơi 80% từ ác là ở Bạch Thủy động
            // tầng 2) và 30122 (Thanh Phong Bình trả lại); prize 30024, 6.000.000 kinh nghiệm
            Q("tng5", "tng4", BACH, null, "Thu thập nguyên liệu độc dược", 6000000,
                "Muốn nhận được sự giúp đỡ của ta còn phải xem bản lĩnh của các hạ đã. Ta đang cần huyết ác là làm nguyên liệu luyện độc dược mới, đây là Thanh Phong Bình dùng để chứa huyết. Thiếu hiệp hãy nhanh chóng đến Bạch Thủy động tầng 2 tiêu diệt ác là, trích lấy 10 giọt huyết tươi mang về đây.",
                "Hahaha, đây quả là nguyên liệu quý hiếm. Những bá tánh kia nhất định đã bị Nhật Nguyệt Thần Giáo bắt uống Tam Thi Não Thần Đơn, thuốc này khiến con người thần trí bất tỉnh, hoàn toàn nghe theo lệnh của chúng. Còn thứ chúng dùng để sai khiến họ chính là Dẫn Hồn Linh, uy lực vô cùng đáng sợ.", new List<QuestStep>
            {
                Collect(BACH_THUY_2, "jxm_1111", "Ác Là Huyết", 10, 0.8, "Thanh Phong Bình đã đầy 10 giọt huyết ác là. Mang về cho Bạch Doanh Doanh."),
            }),
            // Việc 6 (Bạch Doanh Doanh → Tử Hạc Chân Nhân): prize 30025, 3.000.000 kinh nghiệm
            Q("tng6", "tng5", BACH, THCN, "Thăm hỏi Tử Hạc Chân Nhân", 3000000,
                "Muốn giải cứu những bá tánh này, trước tiên phải tiêu hủy Dẫn Hồn Linh của Nhật Nguyệt Thần Giáo. Tiếc là năng lực ta có hạn, không tra được Dẫn Hồn Linh đang ở đâu. Nghe đồn Tử Hạc Chân Nhân của Võ Đang từng chứng kiến uy lực của Dẫn Hồn Linh, các hạ đến hỏi thăm ông ta xem sao.",
                "À, Dẫn Hồn Linh là một tà vật vô cùng nguy hiểm, phải chăng lại có người bị chúng hãm hại?",
                new List<QuestStep>()),
            // Việc 7 (Tử Hạc Chân Nhân → Bao trưởng lão): prize 30026, 3.000.000 kinh nghiệm
            Q("tng7", "tng6", THCN, BAO, "Thỉnh giáo Tử Hạc Chân Nhân", 3000000,
                "Lại là bọn Nhật Nguyệt Thần Giáo. Trước đây ta từng giao đấu với Bao trưởng lão của chúng, biết hắn chính là người canh giữ Dẫn Hồn Linh. Hắn võ công cao cường, tính tình cao ngạo, quanh năm ở Hắc Phong động. Muốn đoạt Dẫn Hồn Linh quả thật không phải việc dễ. Tự cổ thiếu niên xuất anh hùng, ta mong các hạ bình an trở về.",
                "Tiểu tử từ đâu xuất hiện mà khẩu khí to thế, cả gan ra lệnh cho lão phu à?",
                new List<QuestStep>()),
            // Việc 8 (Bao trưởng lão → Tử Hạc Chân Nhân): action 30108 (trigger 1248), 30118 (ChangeNpc: Bao trưởng lão hóa quái); điều kiện 30034
            // hạ Bao trưởng lão; prize 30027, 7.500.000 kinh nghiệm. Hắn hiện ra đánh nhau ngay cạnh chỗ đứng, NPC vẫn đứng đó như server dựng lại khi chết
            Q("tng8", "tng7", BAO, THCN, "Đoạt lấy Dẫn Hồn Linh", 7500000,
                "Giáo đồ Nhật Nguyệt Thần Giáo hãm hại bá tánh lương thiện ư? Nhật Nguyệt Thần Giáo đâu phải cái tên để ngươi to tiếng xúc phạm, hãy xem ta trừng trị ngươi thế nào!",
                "A, thiếu hiệp đã quay về rồi, đã đoạt được Dẫn Hồn Linh chưa? Tên Bao trưởng lão quả thật đáng chết, thiếu hiệp đã trừ hại cho dân, ta phải cảm tạ mới phải.", new List<QuestStep>
            {
                Boss(HAC_PHONG, "jxm_127", "Bao trưởng lão", BAO, "Bao trưởng lão gục xuống, đoạt được Dẫn Hồn Linh. Mang về cho Tử Hạc Chân Nhân tìm cách tiêu hủy."),
            }),
            // Việc 9 (Tử Hạc Chân Nhân → Thợ rèn Lưu): prize 30028, 3.000.000 kinh nghiệm
            Q("tng9", "tng8", THCN, LUU, "Hỏi cách Tiêu Linh", 3000000,
                "Dẫn Hồn Linh này không phải một chiếc chuông thông thường, mà được rèn từ một loại nguyên liệu huyền bí cổ đại. Các hạ có thể đến tìm vị thợ rèn thủ công đệ nhất Tương Dương hỏi thăm, có thể ông ta biết được manh mối. Chúc thiếu hiệp thuận lợi tiêu hủy Dẫn Hồn Linh, hẹn ngày gặp lại.",
                "Ồ, chiếc chuông này chính là một báu vật đấy, nó được rèn từ kim loại nghìn năm quý hiếm, dùng lực mạnh bao nhiêu cũng không thể phá hủy. Thì ra là tà vật của Nhật Nguyệt Thần Giáo, được rồi, để ta thử xem sao.",
                new List<QuestStep>()),
            // Việc 10 (Thợ rèn Lưu): điều kiện 30006 (1 Ngọc Linh tán 1/0/14), 30007 (1 Lộ thủy 2/0/351), 30008 (10 Mật Cóc Độc rơi 80% từ Cóc độc ở
            // Vân Mộng Trạch); prize 30029, 6.000.000 kinh nghiệm
            Q("tng10", "tng9", LUU, null, "Thu thập nguyên liệu Tiêu Linh", 6000000,
                "Loại kim loại này trên đời chỉ có một thứ dung dịch gọi là Tán Hóa Tiêu Linh Dịch mới làm tan chảy được. Muốn điều chế dung dịch này cần Ngọc Linh Tán, Lộ Thủy và Mật Cóc làm nguyên liệu. Ngọc Linh Tán và Lộ Thủy thì mua được, còn Mật Cóc phải đến Vân Mộng Trạch tiêu diệt cóc độc mà lấy, cần 10 cái.",
                "Nguyên liệu đã đủ cả. Loại dung dịch này điều chế cần một khoảng thời gian.", new List<QuestStep>
            {
                Give(LUU, NGOC_LINH, 1, "Ngọc Linh Tán này đúng là thuốc tốt của Bách Thảo đường."),
                Give(LUU, LO_THUY, 1, "Lộ Thủy hứng từ sương sớm, trong vắt. Giờ chỉ còn thiếu Mật Cóc."),
                Collect(VAN_MONG, "jxm_32", "Mật Cóc Độc", 10, 0.8, "Đã đủ 10 Mật Cóc Độc. Mang về cho Thợ rèn Lưu."),
            }),
            // Việc 11 (Thợ rèn Lưu → Thợ rèn Lưu): không có điều kiện; lời thoại hẹn ba canh giờ nhưng server không kiểm thời gian nên nhận rồi trả
            // ngay [Đ]; không có bước nên ghi người nhận trả như việc đưa thư; prize 30030, 3.000.000 kinh nghiệm
            Q("tng11", "tng10", LUU, LUU, "Luyện chế dung dịch", 3000000,
                "Loại dung dịch này điều chế cần một khoảng thời gian, thiếu hiệp hãy nghỉ ngơi trước rồi quay lại nhận nhé.",
                "Thiếu hiệp, dung dịch đã điều chế hoàn tất, hãy nhận lấy.",
                new List<QuestStep>()),
            // Việc 12 (Thợ rèn Lưu → Lý Lão): action 30005 tặng Tán Hóa Tiêu Linh Tán; điều kiện 30135 (biến 2959 = 2): vào Long Môn trấn dùng Dẫn Hồn
            // Linh cùng Tán Hóa Tiêu Linh Dịch (引魂铃.lua) rồi gặp Lý Lão; prize 30031, 3.000.000 kinh nghiệm
            Q("tng12", "tng11", LUU, LY_LAO, "Giải cứu bá tánh", 3000000,
                "Tán Hóa Tiêu Linh Dịch đây. Thiếu hiệp hãy nhanh chóng lên đường đến Long Môn trấn tiêu hủy Dẫn Hồn Linh, chậm trễ thêm một giây thì bá tánh phải chịu khổ thêm một giây.",
                "Ôi đầu ta đau quá, ta đã nhớ ra rồi. Trước đây Bao trưởng lão của Nhật Nguyệt Thần Giáo dẫn theo một nhóm giáo đồ đến đây ép chúng tôi uống một loại thuốc viên, bảo rằng uống rồi sẽ thành giáo đồ của Nhật Nguyệt Thần Giáo, làm việc cho Đông Phương giáo chủ.", new List<QuestStep>
            {
                Reach(LONG_MON, "Long Môn trấn", LY_LAO, "Đã dùng Dẫn Hồn Linh cùng Tán Hóa Tiêu Linh Dịch, chiếc chuông tan chảy. Tới xem Lý Lão đã tỉnh lại chưa."),
            }),
            // Việc 13 (Lý Lão → Nhạc Bất Quần): prize 30032, 3.000.000 kinh nghiệm. Việc 14 (Bẩm báo tình hình, Nhạc Bất Quần → Vô Danh Tăng ở map
            // 6012) trở đi chưa làm
            Q("tng13", "tng12", LY_LAO, NBQ, "Tìm rõ nội tình", 3000000,
                "Đa tạ đại hiệp, nếu không có ngài, chúng tôi nhất định đã bị Đông Phương Bất Bại hành hạ đến chết. Bá tánh vùng tây bắc rất hiếu khách, lúc nào cũng hoan nghênh ngài quay lại. Nhạc chưởng môn có dặn xong việc thì quay về bàn kế đối phó Nhật Nguyệt Thần Giáo, thiếu hiệp đi đường cẩn thận.",
                "Thiếu hiệp quay về rồi, bá tánh Long Môn trấn thế nào rồi? Không ngờ thiếu hiệp đơn thương độc mã giải cứu bá tánh khỏi khổ ải, tại hạ thật khâm phục. Những năm gần đây hào kiệt khắp nơi vây đánh Hắc Mộc Nhai thảo phạt Đông Phương Bất Bại, nhưng hắn đã luyện được Quỳ Hoa Bảo Điển, võ công cái thế, thiếu hiệp chớ lỗ mãng hành sự.",
                new List<QuestStep>()),
        };

        /// <summary>NPC dựng thêm: tên theo CreateNpc của server, chỗ đứng đổi bằng npc_spot.py --cell, model gần nghĩa theo mẫu (res_type trong npcs.txt)</summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = BAO, Name = "Bao trưởng lão", Role = null, Map = HAC_PHONG, X = 150.5, Y = 120.5, Look = new Look { Body = "human", Model = Jx2Npcs.BP_QDPHO_DL, Scale = 1 }, Hint = "Nhật Nguyệt Thần Giáo" }, // 鲍长老 → 蚩火大长老
            new NpcDef { Id = LY_LAO, Name = "Lý Lão", Role = null, Map = LONG_MON, X = 145.5, Y = 167.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011e:60", Scale = 0.92 } }, // 李老 → 老年男
            new NpcDef { Id = TIEU_THUY, Name = "Tiểu Thúy", Role = null, Map = LONG_MON, X = 173.5, Y = 181.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_074_074_074a:60", Scale = 1 }, Hint = "Bá tánh" }, // 百姓小翠 → 民家少女
            new NpcDef { Id = LY_HOA, Name = "Lý Hoa", Role = null, Map = LONG_MON, X = 144.5, Y = 203.5, Look = new Look { Body = "human", Model = "jx2:passby_014_014d_014d:60", Scale = 1 }, Hint = "Bá tánh" }, // 百姓李华 → 辽难民 (mượn 普通少年男1)
        };
    }
}
