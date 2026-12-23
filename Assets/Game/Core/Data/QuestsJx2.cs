// Nhiệm vụ của thế giới JX2 (chủ dự án 23/12/2026: người mới vào không thấy việc gì để làm). Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World
// trong phần khởi tạo. Chuỗi Tân thủ theo Arc 0 của docs/tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md: Dã Tẩu ở Tuyền Châu giao, cấp 1 đến 10,
// NPC và bãi quái đều có sẵn ở Tuyền Châu (jx100), Tây Tuyền Châu (jx105), Bắc Tuyền Châu (jx108). Việc dẹp quái ở bãi hợp cấp chỉ đường
// luyện, rồi bước "luyện tới cấp N" như JX2. Tiếp theo là Arc 1 (Ba bức thư của Triệu Diên Niên): Đưa thư cấp 10 mang Bánh Ngô (Ngự Các
// khóa, 1 linh thạch khóa) tới Biện Kinh, thư cho Vương Nghiệp Vĩ và Khấu Chuẩn, nhánh 1C của Vương Nghiệp Vĩ ở Tuyền Châu (cấp 10–20).
// Nhánh 1B của Khấu Chuẩn (Biện Kinh → Trường Ca Môn ở Dương Châu, cấp 12–30). JX2 có NPC ngoài thành (Diêu Lập Thành, Chương Vĩ Cương,
// Tiêu Hàn, Cửu Vĩ Ngân Hồ…) thì ở đây là thủ lĩnh hiện ra ở bãi; NPC thành mà dữ liệu chưa có (Tử Hạc Chân Nhân, Công Tôn Thư) thì Hạ Hầu
// Cầm giao thay; thư cho Phạm Trọng Yêm (Thành Đô) chờ có NPC.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2
    {
        /// <summary>Người giao chuỗi Tân thủ: Dã Tẩu ở Tuyền Châu</summary>
        public const string GIVER = "jx100_00";
        /// <summary>Việc đầu của chuỗi Tân thủ: nhân vật mới nhận luôn lúc vào game (Game.StartNewbie)</summary>
        public const string FIRST = "tt1";
        public const string ARC = "Tân thủ Tuyền Châu", ARC1 = "Ba bức thư của Triệu Diên Niên";
        /// <summary>Thưởng (chủ dự án chốt 23/12/2026): việc đưa thư được LETTER_XP kinh nghiệm một cấp, tiền mọi việc gấp GOLD_K công thức chung</summary>
        public const double LETTER_XP = 0.25, GOLD_K = 3;
        /// <summary>Triệu Diên Niên (Biện Kinh), Vương Nghiệp Vĩ, Hạ Kiệt, Chu Bân Cử, Chung Phóng (Tuyền Châu), Khấu Chuẩn (Biện Kinh)</summary>
        const string TRIEU = "jx200_27", VUONG = "jx100_33", HA_KIET = "jx100_37", CHU_BAN = "jx100_41", CHUNG = "jx100_38", KHAU = "jx200_36";
        /// <summary>Hạ Hầu Cầm ở Dương Châu: người của Trường Ca Môn</summary>
        const string HA_HAU = "jx150_22";

        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        /// <summary>Nộp need món hàng item (c.Mats) cho NPC</summary>
        static QuestStep Give(string npc, string item, double need, string say = null) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        /// <summary>Luyện tới cấp lvl; map là nơi gợi ý luyện</summary>
        static QuestStep Level(double lvl, string map, string say = null) => new QuestStep { Kind = "level", Map = map, Need = lvl, Say = say };
        /// <summary>Việc của Arc 1; to là NPC nhận trả khi khác người giao (đưa thư)</summary>
        static QuestDef Thu(string id, string after, string giver, string to, string name, double lvl, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC1, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, Text = text, Done = done, Steps = steps, ItemQ = itemQ };
        /// <summary>Việc của chuỗi Tân thủ; thưởng để trống (Xp = 0) thì Quests tự đặt theo cấp như chính tuyến</summary>
        static QuestDef TanThu(string id, string after, string name, double lvl, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = GIVER, Lvl = lvl, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            TanThu("tt1", null, "Thăm hỏi", 1,
                "Mới tới Tuyền Châu thì phải biết chỗ mua sắm. Lão tặng thiếu hiệp cuốn Giang Hồ Chỉ Nam, cứ theo đó mà chào các chủ tiệm trong thành.",
                "Biết chỗ mua sắm rồi thì ra ngoài thành rèn luyện được. Chút quà này thiếu hiệp cầm lấy.", new List<QuestStep>
            {
                Talk("jx100_01", "Binh khí trong tiệm đều rèn kỹ. Lên cấp thì ghé lại xem món mới."),
                Talk("jx100_04", "Áo vải bền, mặc lâu không rách. Thiếu hiệp cần thì cứ ghé."),
                Talk("jx100_05", "Y phục nữ ở đây may theo kiểu Giang Nam, giang hồ ai cũng khen."),
                Talk("jx100_06", "Nhẫn, dây chuyền, ngọc bội đủ cả. Đeo vào thêm sức, thêm may."),
                Talk("jx100_02", "Mất máu thì uống thuốc, đừng cố. Tiệm ta lúc nào cũng có sẵn."),
                Talk("jx100_03", "Lặt vặt gì cũng có. Túi đầy thì mang đồ thừa tới đây bán."),
            }, 1),
            TanThu("tt2", "tt1", "Cách chiến đấu", 1,
                "Muốn đi xa thì phải biết đánh. Thiếu hiệp hỏi chuyện Vệ binh, Võ sư, Thủ khố, rồi ra Tây Tuyền Châu bắt vài con thỏ hoang thử tay.",
                "Ra tay được rồi đấy. Đường còn dài, cứ từ từ mà đi.", new List<QuestStep>
            {
                Talk("jx100_31", "Ra cổng tây là Tây Tuyền Châu, cổng bắc là Bắc Tuyền Châu. Thỏ hoang ngoài đó hiền, hợp cho người mới tập."),
                Talk("jx100_27", "Thấy quái thì ra tay trước, máu xuống nửa thì uống thuốc. Bấm Space là tự đánh, tự nhặt đồ."),
                Talk("jx100_08", "Đồ chưa dùng tới thì gửi ở rương của ta, đi xa không lo đầy túi."),
                Kill("jx105", "jxm_328", 15, "Thỏ hoang chạy tán loạn. Tay đã quen kiếm hơn một chút."),
                Level(6, "jx105", "Đã lên cấp 6, đủ sức đi xa hơn."),
            }),
            TanThu("tt3", "tt2", "Giao lưu", 3,
                "Đi giang hồ phải có bạn. Thiếu hiệp ghé tửu lâu và tiêu cục làm quen, nghe họ kể chuyện ngoài thành.",
                "Đường bắc yên rồi, tửu lâu lại đông khách. Thiếu hiệp bắt đầu có chút tiếng tăm rồi đấy.", new List<QuestStep>
            {
                Talk("jx100_39", "Tin giang hồ đều qua tửu lâu. Dạo này bọn lưu manh ở Bắc Tuyền Châu chặn đường khách tới quán ta."),
                Talk("jx100_34", "Tiêu cục cần người có gan. Dẹp được bọn lưu manh thì ta nhớ mặt thiếu hiệp."),
                Kill("jx108", "jxm_46", 20, "Bọn lưu manh bỏ chạy về phía rừng, đường bắc thông rồi."),
            }, 1),
            TanThu("tt4", "tt3", "Kiến thức môn phái", 5,
                "Trước khi bái sư nên biết các phái ra sao. Bách Hiểu Sinh biết hết chuyện thiên hạ, hỏi hắn rồi gặp Sứ giả môn phái.",
                "Biết người biết ta. Giờ chỉ còn luyện cho đủ sức.", new List<QuestStep>
            {
                Talk("jx100_40", "Mỗi phái một đường võ, có phái đánh gần, có phái đánh xa, có phái chữa thương. Tới cấp 10 thì gặp Sứ giả môn phái mà chọn."),
                Talk("jx100_23", "Tới cấp 10 thiếu hiệp quay lại, ta đưa tới phái mình chọn."),
                Kill("jx105", "jxm_328", 30, "Thỏ trắng ở Tây Tuyền Châu đã thưa hẳn. Tay kiếm vững hơn nhiều rồi."),
                Level(9, "jx105", "Đã lên cấp 9."),
            }),
            TanThu("tt5", "tt4", "Câu chuyện năm xưa", 7,
                "Năm xưa lão cũng từng cầm kiếm. Thỏ xám phá ruộng ở Tây Tuyền Châu, sói xám kéo về Bắc Tuyền Châu, thiếu hiệp dẹp chúng rồi về đây nghe lão kể chuyện.",
                "Năm ấy lão đi khắp giang hồ, giờ chỉ còn cái chân đau. Thiếu hiệp đủ sức rồi, đi tìm sư môn đi.", new List<QuestStep>
            {
                Kill("jx105", "jxm_329", 20, "Thỏ xám nhanh hơn thỏ trắng nhiều, đánh trúng được là đã khá."),
                Kill("jx108", "jxm_331", 20, "Bắc Tuyền Châu yên ắng trở lại."),
                Level(10, "jx108", "Đã lên cấp 10, đủ tuổi bái sư."),
            }, 2),
            TanThu("tt6", "tt5", "Chọn đường", 7,
                "Muốn đi xa phải có sư môn. Luyện tới cấp 10 rồi gặp Sứ giả môn phái trong thành mà bái sư một nơi hợp với mình.",
                "Có sư môn rồi thì đường giang hồ bớt cô độc. Bộ đầu trong thành treo truy nã, sứ giả môn phái có việc sư môn mỗi ngày, cứ thế mà luyện.", new List<QuestStep>
            {
                new QuestStep { Kind = "sect", Need = 1 },
            }),
            TanThu("tt7", "tt6", "Đưa thư", 10,
                "Lão có phong thư gửi Triệu Diên Niên ở Biện Kinh. Lão ấy mê bánh ngô của tửu lâu Tuyền Châu, thiếu hiệp mua một cái ở Ngự Các mang theo làm quà. Xa phu trong thành chở thiếu hiệp tới Biện Kinh.",
                "Dã Tẩu vẫn khỏe chứ? Lão phu đang cần người tin được. Có mấy bức thư phải đưa đi gấp, thiếu hiệp giúp lão phu.", new List<QuestStep>
            {
                Give(TRIEU, "banh_ngo", 1, "Bánh ngô Tuyền Châu! Lâu lắm mới được ăn lại. Thư của Dã Tẩu đây à, để lão phu đọc."),
            }, 1).With(TRIEU),

            // Arc 1: Triệu Diên Niên giao thư (nhận ở Biện Kinh, trả ở người nhận thư)
            Thu("b1", "tt7", TRIEU, VUONG, "Thư gửi Vương Nghiệp Vĩ", 10,
                "Vương Nghiệp Vĩ ở Tuyền Châu buôn ngọc, nghe nói gần đây gặp chuyện. Thiếu hiệp đưa thư này cho hắn, nhân tiện xem có giúp được gì.",
                "Thư của Triệu đại nhân? Đúng lúc lắm, ta đang rối như tơ vò.", new List<QuestStep>()),
            Thu("b2", "tt7", TRIEU, KHAU, "Thư gửi Khấu Chuẩn", 10,
                "Khấu Chuẩn đại nhân ở ngay Biện Kinh. Thư này nói về bọn gian tế phương bắc, thiếu hiệp đưa tận tay, đừng để ai thấy.",
                "Gian tế Liêu cài vào tận kinh thành rồi sao... Ta đang thiếu người tin được, thiếu hiệp giúp ta một tay.", new List<QuestStep>()),

            // Nhánh 1C: Vương Nghiệp Vĩ ở Tuyền Châu (vụ trộm ngọc, bắt cóc)
            Thu("v1", "b1", VUONG, null, "Ngọc bị trộm", 10,
                "Lô ngọc chở từ Đông Hải bị cướp ở Bắc Tuyền Châu. Bọn Thiết Giáp đập vỡ ngọc rồi giấu mảnh trong người, thiếu hiệp thu lại giúp ta 20 mảnh.",
                "Ngọc vỡ cũng còn mài lại được. Nhưng kẻ đứng sau vụ cướp thì vẫn nhởn nhơ.", new List<QuestStep>
            {
                Collect("jx108", "jxm_26", "Ngọc khí vỡ", 20, 0.5, "Đủ 20 mảnh ngọc vỡ, mảnh nào cũng còn dấu ấn của Vương gia."),
            }),
            Thu("v2", "v1", VUONG, null, "Kẻ chủ mưu", 11,
                "Bọn cướp khai kẻ cầm đầu tên Diêu Lập Thành, hay lảng vảng quanh bãi Thiết Giáp phía bắc. Thiếu hiệp hạ hắn, lấy lại sổ sách.",
                "Sổ sách ghi rõ cả, có kẻ trong thành bán tin cho hắn. Hạ Kiệt bên kia cũng đang khổ vì bọn này, thiếu hiệp ghé xem.", new List<QuestStep>
            {
                Boss("jx108", "jxm_26", "Diêu Lập Thành", "Diêu Lập Thành gục xuống, trong áo rơi ra cuốn sổ ghi các chuyến hàng."),
            }, 1),
            Thu("v3", "v2", HA_KIET, null, "Nỗi khổ của Hạ Kiệt", 16,
                "Bọn lưu manh, côn đồ chặn đường hái thuốc, mẹ già ta ốm mà không có thuốc. Thiếu hiệp dẹp bọn chúng, tiện lấy ít lông Thanh Lang làm thuốc dẫn.",
                "Mẹ ta uống thuốc đã đỡ nhiều. Ơn này Hạ Kiệt ghi nhớ.", new List<QuestStep>
            {
                Kill("jx108", "jxm_46", 10, "Bọn lưu manh ở Bắc Tuyền Châu chạy mất dép."),
                Kill("jx105", "jxm_48", 10, "Côn đồ ở Tây Tuyền Châu không dám ra chặn đường nữa."),
                Collect("jx108", "jxm_332", "Lông Thanh Lang", 10, 0.4, "Đủ lông Thanh Lang làm thuốc dẫn."),
            }),
            Thu("v4", "v3", CHU_BAN, null, "Bùa trấn trạch", 18,
                "Nhà Chung Phóng mấy đêm nay có chuyện lạ, ta phải vẽ bùa trấn trạch. Thiếu hiệp kiếm giúp lông lợn rừng làm bút, Linh Phù Chỉ và Chu Sa thì Ngự Các có bán.",
                "Bùa vẽ xong rồi. Nhưng ta e chuyện nhà Chung Phóng không phải do ma quỷ.", new List<QuestStep>
            {
                Collect("jx105", "jxm_210", "Lông lợn rừng", 10, 0.4, "Lông lợn rừng cứng, làm bút vẽ bùa là hợp."),
                Give(CHU_BAN, "linh_phu_chi", 5, "Giấy tốt đấy."),
                Give(CHU_BAN, "chu_sa", 3, "Chu sa đỏ tươi, bùa này linh lắm."),
            }),
            Thu("v5", "v4", CHUNG, null, "Cứu Chung phu nhân", 20,
                "Vợ ta bị bắt cóc rồi! Kẻ bắt là Chương Vĩ Cương, tay chân của đám cướp ngọc, đang trốn ở bãi côn đồ Tây Tuyền Châu. Xin thiếu hiệp cứu nàng.",
                "Phu nhân về rồi! Đại ân của thiếu hiệp, Chung gia xin khắc cốt ghi tâm.", new List<QuestStep>
            {
                Boss("jx105", "jxm_48", "Chương Vĩ Cương", "Chương Vĩ Cương ngã gục. Chung phu nhân được cởi trói, run rẩy theo thiếu hiệp về thành."),
            }, 2),

            // Nhánh 1B: Khấu Chuẩn ở Biện Kinh (gian tế Liêu, Thiên Âm Giáo) → Trường Ca Môn ở Dương Châu
            Thu("k1", "b2", KHAU, null, "Bách Thảo Ông mất tích", 12,
                "Bách Thảo Ông hái thuốc ở Hạnh Hoa thôn đã ba ngày không về, ta e có người Liêu nhúng tay. Thiếu hiệp dọn đường vào rừng, lấy tổ ong vàng làm thuốc dò dấu vết.",
                "Theo mùi tổ ong thì dấu chân dẫn vào bãi Thiết Giáp. Có kẻ lạ mặt nói giọng phương bắc lảng vảng ở đó.", new List<QuestStep>
            {
                Kill("jx202", "jxm_210", 15, "Heo rừng chặn lối mòn đã dẹp xong."),
                Collect("jx202", "jxm_15", "Tổ ong vàng", 5, 0.4, "Đủ tổ ong, mùi mật dẫn về phía bắc làng."),
            }),
            Thu("k2", "k1", KHAU, null, "Người Liêu bí ẩn", 17,
                "Kẻ lạ mặt tên Tiêu Hàn, người Liêu, giam Bách Thảo Ông ở bãi Thiết Giáp làng Hạnh Hoa. Thiếu hiệp hạ hắn, cứu ông lão về.",
                "Trong người Tiêu Hàn có mật thư của Thiên Âm Giáo. Bọn Liêu cài người vào tận Trung Nguyên rồi.", new List<QuestStep>
            {
                Boss("jx202", "jxm_26", "Tiêu Hàn", "Tiêu Hàn gục xuống. Bách Thảo Ông được cởi trói, trong áo Tiêu Hàn rơi ra một phong mật thư."),
            }, 1),
            Thu("k3", "k2", KHAU, TRIEU, "Mật thư Thiên Âm", 17,
                "Mật thư này phải tới tay Triệu Diên Niên ngay. Thiếu hiệp đi một mình, đừng để ai biết.",
                "Thiên Âm Giáo muốn khuấy loạn Trung Nguyên. Lão phu phải báo gấp cho người của Trường Ca Môn.", new List<QuestStep>()),
            Thu("k4", "k3", TRIEU, HA_HAU, "Thư khẩn tới Dương Châu", 17,
                "Hạ Hầu Cầm ở Dương Châu là người của Trường Ca Môn. Thiếu hiệp mang thư khẩn này tới, sự thái khẩn cấp lắm.",
                "Triệu đại nhân gửi thư khẩn? Ta biết rồi. Nhưng Trường Ca Môn không giao việc cho người chưa thử qua.", new List<QuestStep>()),
            Thu("k5", "k4", HA_HAU, null, "Thử thách Trường Ca Môn", 18,
                "Hồ Ly ở Long Tuyền Thôn hay mê hoặc người qua đường. Thiếu hiệp diệt 20 con, ta sẽ tin thiếu hiệp.",
                "Gan dạ, ra tay dứt khoát. Từ nay thiếu hiệp là người của Trường Ca Môn, ta giao thư cho các liên lạc khác qua thiếu hiệp.", new List<QuestStep>
            {
                Kill("jx106", "jxm_17", 20, "Long Tuyền Thôn yên ắng, không còn tiếng hồ ly kêu đêm."),
            }, 1),
            Thu("k6", "k5", HA_HAU, null, "Hổ cốt cho Võ Đang", 21,
                "Tử Hạc Chân Nhân ở Võ Đang cần hổ cốt luyện thuốc cho đệ tử bị thương vì Thiên Âm Giáo. Hổ ở chân núi Thiếu Lâm nhiều, thiếu hiệp lấy giúp 10 bộ.",
                "Hổ cốt đã gửi lên Võ Đang. Chân Nhân nhắn lại: Thiên Âm Giáo có người ở Mộ Tuyết sơn trang.", new List<QuestStep>
            {
                Collect("jx204", "jxm_28", "Hổ cốt", 10, 0.4, "Đủ 10 bộ hổ cốt."),
            }),
            Thu("k7", "k6", HA_HAU, null, "Mộ Tuyết sơn trang", 25,
                "Mộ Tuyết sơn trang đóng cửa với người lạ, kiếm khách gác cổng mang lệnh bài. Thiếu hiệp đoạt lấy lệnh bài, dọn bọn thương khách canh trong trang.",
                "Có lệnh bài rồi, đường vào sơn trang đã mở. Gia đinh trong trang khai chủ nhân thường lui tới Thất Tinh động.", new List<QuestStep>
            {
                Collect("jx326", "jxm_513", "Lệnh bài Mộ Tuyết", 1, 0.1, "Lấy được lệnh bài của Mộ Tuyết sơn trang."),
                Kill("jx326", "jxm_514", 15, "Bọn thương khách canh trang đã dọn xong."),
            }),
            Thu("k8", "k7", HA_HAU, null, "Cửu Vĩ Ngân Hồ", 28,
                "Ở Thất Tinh động có ả Cửu Vĩ Ngân Hồ, người của Thiên Âm Giáo, chuyên dụ người vào động. Thiếu hiệp hạ ả, xem ả giấu gì.",
                "Cửu Vĩ Ngân Hồ chết rồi, nhưng thư của ả gửi cho Cửu Đầu Kim Phụng ở Mộ Tuyết sơn trang.", new List<QuestStep>
            {
                Boss("jx324", "jxm_135", "Cửu Vĩ Ngân Hồ", "Cửu Vĩ Ngân Hồ ngã xuống, để lại một phong thư niêm sáp đỏ."),
            }, 1),
            Thu("k9", "k8", HA_HAU, null, "Cửu Đầu Kim Phụng", 30,
                "Cửu Đầu Kim Phụng là kẻ cầm đầu ở Mộ Tuyết sơn trang. Hạ hắn thì mạng lưới của Thiên Âm Giáo ở Giang Nam tan nát.",
                "Thư trong người Kim Phụng gửi cho Thác Bạt Kỳ ở Kiếm Môn quan, Tây Hạ cũng nhúng tay. Thiếu hiệp nghỉ ngơi, luyện thêm rồi lên đường.", new List<QuestStep>
            {
                Boss("jx326", "jxm_514", "Cửu Đầu Kim Phụng", "Cửu Đầu Kim Phụng gục ngã. Trong áo hắn có thư gửi Thác Bạt Kỳ ở Kiếm Môn quan."),
            }, 2),
        };

        /// <summary>Đặt NPC nhận trả cho việc của chuỗi Tân thủ (Đưa thư trả ở Triệu Diên Niên)</summary>
        static QuestDef With(this QuestDef q, string to) { q.To = to; return q; }
    }
}
