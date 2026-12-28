// Nhiệm vụ của thế giới JX2 (chủ dự án 23/12/2026: người mới vào không thấy việc gì để làm). Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World
// trong phần khởi tạo. Chuỗi Tân thủ theo Arc 0 của docs/tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md: Dã Tẩu ở Tuyền Châu giao, cấp 1 đến 10,
// NPC và bãi quái đều có sẵn ở Tuyền Châu (jx100), Tây Tuyền Châu (jx105), Bắc Tuyền Châu (jx108). Việc dẹp quái ở bãi hợp cấp chỉ đường
// luyện, rồi bước "luyện tới cấp N" như JX2. Tiếp theo là Arc 1 (Ba bức thư của Triệu Diên Niên): Đưa thư cấp 10 mang Bánh Ngô (Ngự Các
// khóa, 1 linh thạch khóa) tới Biện Kinh, thư cho Vương Nghiệp Vĩ và Khấu Chuẩn, nhánh 1C của Vương Nghiệp Vĩ ở Tuyền Châu (cấp 10–20).
// Nhánh 1B của Khấu Chuẩn (Biện Kinh → Trường Ca Môn ở Dương Châu, cấp 12–30). JX2 có NPC ngoài thành (Diêu Lập Thành, Chương Vĩ Cương,
// Tiêu Hàn, Cửu Vĩ Ngân Hồ…) thì ở đây là thủ lĩnh hiện ra ở bãi. k6 tới k9 là việc của Công Tôn Thư (Tương Dương) và Tử Hạc Chân Nhân (Võ
// Đang) như server (lizhi_襄阳 bước 1 tới 24), hai NPC dựng ở QuestsJx2KiemMon.cs; thư cho Phạm Trọng Yêm (Thành Đô) và chuỗi của ông ở
// QuestsJx2PhamTrongYem.cs; chuỗi của Hạ Hầu Cầm ở Dương Châu ở QuestsJx2HaHauCam.cs.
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
        /// <summary>
        /// Người giao k6 tới k9 theo server (lizhi_襄阳/task_main.lua bước 1 tới 24 của biến 140, chủ dự án giao 28/12/2026): Công Tôn Thư ở Tương
        /// Dương giao bước 1 (hổ cốt), 9 (Mộ Tuyết sơn trang), 22 (Cửu Đầu Kim Phụng); Tử Hạc Chân Nhân ở Võ Đang giao bước 19 (Cửu Vĩ Ngân Hồ).
        /// Trước đây Hạ Hầu Cầm giao thay; save đang làm dở thì về trả ở người giao mới (Id, bước không đổi)
        /// </summary>
        const string CTT = QuestsJx2KiemMon.CTT, THCN = QuestsJx2KiemMon.THCN;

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
                "Mới tới Tuyền Châu thì phải biết chỗ tiêu tiền. Lão tặng cuốn Giang Hồ Chỉ Nam, cứ theo đó mà chào các chủ tiệm trong thành. Chào thôi, khỏi mua cũng được.",
                "Biết chỗ mua sắm rồi thì ra ngoài thành kiếm tiền được. Chút quà này cầm lấy, lão mua ở đúng mấy tiệm đó.", new List<QuestStep>
            {
                Talk("jx100_01", "Binh khí tiệm ta rèn kỹ, chém đậu hũ ngọt lắm. Lên cấp thì ghé xem món mới."),
                Talk("jx100_04", "Áo vải bền, mặc lâu không rách. Ta mặc cái này từ hồi còn tóc."),
                Talk("jx100_05", "Y phục nữ may kiểu Giang Nam, giang hồ ai cũng khen. Chồng họ thì khen nhỏ hơn."),
                Talk("jx100_06", "Nhẫn, dây chuyền, ngọc bội đủ cả. Đeo hết một lượt thì đi đường kêu như gánh hàng rong."),
                Talk("jx100_02", "Mất máu thì uống thuốc, đừng cố. Người cố nhất đang nằm phòng trong."),
                Talk("jx100_03", "Lặt vặt gì cũng có. Túi đầy thì mang đồ thừa tới đây, ta giả vờ chê rồi mua."),
            }, 1),
            TanThu("tt2", "tt1", "Cách chiến đấu", 1,
                "Muốn đi xa thì phải biết đánh. Hỏi chuyện Vệ binh, Võ sư, Thủ khố rồi ra Tây Tuyền Châu thử tay với thỏ hoang. Thỏ thôi, nhưng đừng khinh.",
                "Ra tay được rồi đấy. Đám thỏ chắc đang họp nhau bàn về thiếu hiệp.", new List<QuestStep>
            {
                Talk("jx100_31", "Cổng tây là Tây Tuyền Châu, cổng bắc là Bắc Tuyền Châu. Ta đứng đây mười năm, chỉ biết hai đường đó."),
                Talk("jx100_27", "Thấy quái thì ra tay trước, máu xuống nửa thì uống thuốc. Bấm Space là tự đánh, tự nhặt đồ, ta mà có phím đó thì đỡ khổ."),
                Talk("jx100_08", "Đồ chưa dùng tới thì gửi ở rương của ta. Ta không mở ra xem đâu, chỉ lắc nghe thử."),
                Kill("jx105", "jxm_328", 15, "Thỏ hoang chạy tán loạn, có con quay lại lườm. Tay đã quen kiếm hơn một chút."),
                Level(6, "jx105", "Đã lên cấp 6, đủ sức đi xa hơn và chạy nhanh hơn."),
            }),
            TanThu("tt3", "tt2", "Giao lưu", 3,
                "Đi giang hồ phải có bạn, ít nhất để có người khiêng về. Ghé tửu lâu và tiêu cục làm quen, nghe họ kể chuyện ngoài thành.",
                "Đường bắc yên rồi, tửu lâu lại đông khách. Thiếu hiệp bắt đầu có tiếng tăm, chủ yếu là do ông chủ quán hay kể quá.", new List<QuestStep>
            {
                Talk("jx100_39", "Tin giang hồ đều qua tửu lâu, rượu vào là tin ra. Dạo này bọn lưu manh ở Bắc Tuyền Châu chặn đường khách tới quán ta."),
                Talk("jx100_34", "Tiêu cục cần người có gan, tiền công thì bàn sau. Dẹp được bọn lưu manh thì ta nhớ mặt thiếu hiệp."),
                Kill("jx108", "jxm_46", 20, "Bọn lưu manh bỏ chạy về phía rừng, rơi lại bảy chiếc dép. Đường bắc thông rồi."),
            }, 1),
            TanThu("tt4", "tt3", "Kiến thức môn phái", 5,
                "Bái sư như lấy vợ gả chồng, phải hỏi trước. Bách Hiểu Sinh biết hết chuyện thiên hạ, hỏi hắn rồi gặp Sứ giả môn phái.",
                "Biết người biết ta rồi. Giờ chỉ còn luyện cho đủ sức, phần đó lão không biết hộ được.", new List<QuestStep>
            {
                Talk("jx100_40", "Có phái đánh gần, có phái đánh xa, có phái chữa thương cho hai phái kia. Tới cấp 10 thì gặp Sứ giả môn phái mà chọn."),
                Talk("jx100_23", "Tới cấp 10 quay lại, ta đưa tới phái mình chọn. Chọn kỹ nhé, đồng phục không đổi trả."),
                Kill("jx105", "jxm_328", 30, "Thỏ trắng ở Tây Tuyền Châu thưa hẳn, cà rốt năm nay chắc được mùa."),
                Level(9, "jx105", "Đã lên cấp 9. Thỏ gặp là chào trước."),
            }),
            TanThu("tt5", "tt4", "Câu chuyện năm xưa", 7,
                "Năm xưa lão cũng từng cầm kiếm. Dẹp thỏ xám phá ruộng ở Tây Tuyền Châu, sói xám ở Bắc Tuyền Châu, rồi về nghe lão kể. Chuyện dài đấy, mang theo nước.",
                "Năm ấy lão đi khắp giang hồ, giờ chỉ còn cái chân đau báo mưa rất chuẩn. Thiếu hiệp đủ sức rồi, đi tìm sư môn đi.", new List<QuestStep>
            {
                Kill("jx105", "jxm_329", 20, "Thỏ xám nhanh hơn thỏ trắng nhiều, đánh trúng được là đã khá. Nó cũng công nhận thế."),
                Kill("jx108", "jxm_331", 20, "Bắc Tuyền Châu yên ắng trở lại, chỉ còn tiếng gió và tiếng bụng đói."),
                Level(10, "jx108", "Đã lên cấp 10, đủ tuổi bái sư, đủ tuổi bị sư phụ mắng."),
            }, 2),
            TanThu("tt6", "tt5", "Chọn đường", 7,
                "Muốn đi xa phải có sư môn chống lưng. Luyện tới cấp 10 rồi gặp Sứ giả môn phái trong thành mà bái sư, chọn phái nào cơm ngon ấy.",
                "Có sư môn thì bớt cô độc, thêm người sai vặt. Bộ đầu có truy nã, sứ giả môn phái có việc sư môn mỗi ngày, cứ thế mà luyện.", new List<QuestStep>
            {
                new QuestStep { Kind = "sect", Need = 1 },
            }),
            TanThu("tt7", "tt6", "Đưa thư", 10,
                "Lão có thư gửi Triệu Diên Niên ở Biện Kinh. Lão ấy mê bánh ngô Tuyền Châu, mua một cái ở Ngự Các mang theo, không có bánh là lão ấy giả vờ không quen. Xa phu chở thiếu hiệp đi.",
                "Dã Tẩu vẫn khỏe chứ? Vẫn kể chuyện năm xưa à? Tội thiếu hiệp. Lão phu có mấy bức thư phải đưa đi gấp, giúp lão phu một tay.", new List<QuestStep>
            {
                Give(TRIEU, "banh_ngo", 1, "Bánh ngô Tuyền Châu! Lâu lắm mới được ăn lại. Thư à, để đó, lão phu ăn xong đã."),
            }, 1).With(TRIEU),

            // Arc 1: Triệu Diên Niên giao thư (nhận ở Biện Kinh, trả ở người nhận thư)
            Thu("b1", "tt7", TRIEU, VUONG, "Thư gửi Vương Nghiệp Vĩ", 10,
                "Vương Nghiệp Vĩ ở Tuyền Châu buôn ngọc, nghe nói gần đây gặp chuyện. Đưa thư này cho hắn, xem có giúp được gì. Hắn khóc thì cứ để hắn khóc, khóc xong sẽ trả công.",
                "Thư của Triệu đại nhân? Đúng lúc lắm, ta đang rối như tơ vò, mà tơ thì ta cũng mất luôn rồi.", new List<QuestStep>()),
            Thu("b2", "tt7", TRIEU, KHAU, "Thư gửi Khấu Chuẩn", 10,
                "Khấu Chuẩn đại nhân ở ngay Biện Kinh. Thư nói về gian tế phương bắc, đưa tận tay, đừng để ai thấy. Đi rón rén quá thì cả phố lại thấy, nên cứ đi bình thường.",
                "Gian tế Liêu cài vào tận kinh thành rồi sao... Hèn gì ông bán bánh cứ hỏi ta kho lương ở đâu. Thiếu hiệp giúp ta một tay.", new List<QuestStep>()),

            // Nhánh 1C: Vương Nghiệp Vĩ ở Tuyền Châu (vụ trộm ngọc, bắt cóc)
            Thu("v1", "b1", VUONG, null, "Ngọc bị trộm", 10,
                "Lô ngọc từ Đông Hải bị cướp ở Bắc Tuyền Châu. Bọn Thiết Giáp đập vỡ rồi giấu mảnh trong người, đi đứng kêu lạo xạo. Thu lại giúp ta 20 mảnh.",
                "Ngọc vỡ mài lại vẫn bán được, gọi là ngọc cổ. Nhưng kẻ đứng sau vụ cướp thì vẫn nhởn nhơ.", new List<QuestStep>
            {
                Collect("jx108", "jxm_26", "Ngọc khí vỡ", 20, 0.5, "Đủ 20 mảnh ngọc vỡ, mảnh nào cũng còn dấu ấn của Vương gia và dấu răng của bọn cướp."),
            }),
            Thu("v2", "v1", VUONG, null, "Kẻ chủ mưu", 11,
                "Kẻ cầm đầu tên Diêu Lập Thành, hay lảng vảng quanh bãi Thiết Giáp phía bắc. Hạ hắn, lấy lại sổ sách. Hắn cướp rất tệ nhưng ghi sổ rất kỹ.",
                "Sổ ghi rõ cả, kể cả tiền trà nước cho kẻ bán tin trong thành. Hạ Kiệt bên kia cũng đang khổ vì bọn này, ghé xem giúp.", new List<QuestStep>
            {
                Boss("jx108", "jxm_26", "Diêu Lập Thành", "Diêu Lập Thành gục xuống, trong áo rơi ra cuốn sổ. Trang cuối ghi: \"Mai nghỉ\"."),
            }, 1),
            Thu("v3", "v2", HA_KIET, null, "Nỗi khổ của Hạ Kiệt", 16,
                "Lưu manh, côn đồ chặn đường hái thuốc của mẹ già ta. Dẹp giúp bọn chúng, tiện lấy ít lông Thanh Lang làm thuốc dẫn. Ta đã xin sói, sói bảo không.",
                "Mẹ ta uống thuốc đã đỡ, vừa dậy đã mắng ta gầy. Ơn này Hạ Kiệt ghi nhớ.", new List<QuestStep>
            {
                Kill("jx108", "jxm_46", 10, "Bọn lưu manh ở Bắc Tuyền Châu chạy mất dép, dép thứ tám."),
                Kill("jx105", "jxm_48", 10, "Côn đồ Tây Tuyền Châu không dám chặn đường nữa, có đứa còn chỉ đường giúp."),
                Collect("jx108", "jxm_332", "Lông Thanh Lang", 10, 0.4, "Đủ lông Thanh Lang làm thuốc dẫn. Có con sói đang rất lạnh."),
            }),
            Thu("v4", "v3", CHU_BAN, null, "Bùa trấn trạch", 18,
                "Nhà Chung Phóng mấy đêm nay có chuyện lạ, ta phải vẽ bùa. Kiếm giúp lông lợn rừng làm bút; Linh Phù Chỉ và Chu Sa thì Ngự Các có bán. Bùa ta linh lắm, trừ hôm mưa.",
                "Bùa vẽ xong rồi, đẹp tới mức ma cũng muốn xin. Nhưng ta e chuyện nhà Chung Phóng không phải do ma quỷ.", new List<QuestStep>
            {
                Collect("jx105", "jxm_210", "Lông lợn rừng", 10, 0.4, "Lông lợn rừng cứng, làm bút vẽ bùa là hợp, chải đầu thì không."),
                Give(CHU_BAN, "linh_phu_chi", 5, "Giấy tốt đấy, ta suýt lấy gói xôi."),
                Give(CHU_BAN, "chu_sa", 3, "Chu sa đỏ tươi, bùa này linh lắm. Đừng dây ra áo, giặt không đi."),
            }),
            Thu("v5", "v4", CHUNG, null, "Cứu Chung phu nhân", 20,
                "Vợ ta bị bắt cóc rồi! Kẻ bắt là Chương Vĩ Cương, trốn ở bãi côn đồ Tây Tuyền Châu. Xin thiếu hiệp cứu nàng, ta ba ngày nay tự nấu cơm, cháy cả ba.",
                "Phu nhân về rồi! Đại ân này Chung gia khắc cốt ghi tâm, cái bếp cũng xin cảm tạ.", new List<QuestStep>
            {
                Boss("jx105", "jxm_48", "Chương Vĩ Cương", "Chương Vĩ Cương ngã gục. Chung phu nhân tự cởi nốt nút dây, bảo mắng hắn hai ngày mệt quá, rồi theo thiếu hiệp về thành."),
            }, 2),

            // Nhánh 1B: Khấu Chuẩn ở Biện Kinh (gian tế Liêu, Thiên Âm Giáo) → Trường Ca Môn ở Dương Châu
            Thu("k1", "b2", KHAU, null, "Bách Thảo Ông mất tích", 12,
                "Bách Thảo Ông hái thuốc ở Hạnh Hoa thôn ba ngày chưa về, ta e người Liêu nhúng tay. Dọn đường vào rừng, lấy tổ ong vàng dò dấu vết. Lấy tổ thôi, ong thì xin để lại.",
                "Theo mùi tổ ong thì dấu chân dẫn vào bãi Thiết Giáp. Có kẻ lạ mặt giọng phương bắc ở đó, mua rau mà không biết trả giá.", new List<QuestStep>
            {
                Kill("jx202", "jxm_210", 15, "Heo rừng chặn lối mòn đã dẹp xong, con cuối đi rất miễn cưỡng."),
                Collect("jx202", "jxm_15", "Tổ ong vàng", 5, 0.4, "Đủ tổ ong, mùi mật dẫn về phía bắc làng, ong cũng theo về phía bắc làng."),
            }),
            Thu("k2", "k1", KHAU, null, "Người Liêu bí ẩn", 17,
                "Kẻ lạ mặt tên Tiêu Hàn, người Liêu, giam Bách Thảo Ông ở bãi Thiết Giáp làng Hạnh Hoa. Hạ hắn, cứu ông lão về, thuốc ho của ta còn nằm trong gùi ông ấy.",
                "Trong người Tiêu Hàn có mật thư của Thiên Âm Giáo, ngoài đề chữ \"Mật\" to tướng. Bọn Liêu cài người vào tận Trung Nguyên rồi.", new List<QuestStep>
            {
                Boss("jx202", "jxm_26", "Tiêu Hàn", "Tiêu Hàn gục xuống, trong áo rơi ra một phong mật thư. Bách Thảo Ông được cởi trói, câu đầu tiên là hỏi cái gùi."),
            }, 1),
            Thu("k3", "k2", KHAU, TRIEU, "Mật thư Thiên Âm", 17,
                "Mật thư này phải tới tay Triệu Diên Niên ngay. Đi một mình, đừng để ai biết. Ta cũng coi như chưa biết.",
                "Thiên Âm Giáo muốn khuấy loạn Trung Nguyên. Lão phu phải báo gấp cho Trường Ca Môn, tới mức bỏ dở cả bánh ngô.", new List<QuestStep>()),
            Thu("k4", "k3", TRIEU, HA_HAU, "Thư khẩn tới Dương Châu", 17,
                "Hạ Hầu Cầm ở Dương Châu là người của Trường Ca Môn. Mang thư khẩn này tới, khẩn lắm, lão phu viết ngoáy tới mức tự đọc không ra.",
                "Triệu đại nhân gửi thư khẩn? Ta đọc ra được nửa, nửa kia đoán. Nhưng Trường Ca Môn không giao việc cho người chưa thử qua.", new List<QuestStep>()),
            Thu("k5", "k4", HA_HAU, null, "Thử thách Trường Ca Môn", 18,
                "Hồ Ly ở Long Tuyền Thôn hay mê hoặc người qua đường, người của ta đi ba người thì về hai rưỡi. Thiếu hiệp diệt 20 con, ta sẽ tin.",
                "Gan dạ, dứt khoát, về còn nguyên. Từ nay thiếu hiệp là người của Trường Ca Môn, thư từ các liên lạc ta giao qua thiếu hiệp.", new List<QuestStep>
            {
                Kill("jx106", "jxm_17", 20, "Long Tuyền Thôn yên ắng, không còn tiếng hồ ly kêu đêm. Mấy ông trong thôn có vẻ hơi tiếc."),
            }, 1),
            Thu("k6", "k5", CTT, null, "Hổ cốt cho Võ Đang", 21,
                "Tử Hạc Chân Nhân ở Võ Đang cần hổ cốt luyện thuốc cho đệ tử bị thương. Hổ ở chân núi Thiếu Lâm nhiều, lấy giúp 10 bộ. Hổ thì không tự nguyện đâu.",
                "Hổ cốt đã gửi lên Võ Đang. Chân Nhân khen đủ xương, rồi nhắn: Thiên Âm Giáo có người ở Mộ Tuyết sơn trang.", new List<QuestStep>
            {
                Collect("jx204", "jxm_28", "Hổ cốt", 10, 0.4, "Đủ 10 bộ hổ cốt. Gùi nặng quá, giờ đến lượt lưng thiếu hiệp cần thuốc."),
            }),
            Thu("k7", "k6", CTT, null, "Mộ Tuyết sơn trang", 25,
                "Mộ Tuyết sơn trang không tiếp người lạ, kiếm khách gác cổng giữ lệnh bài. Đoạt lấy lệnh bài, dọn bọn thương khách canh trong trang. Gõ cửa lịch sự ta thử rồi, sưng tay.",
                "Có lệnh bài rồi, đường vào sơn trang đã mở. Gia đinh khai chủ nhân thường lui tới Thất Tinh động, còn khai luôn cả giờ ngủ trưa.", new List<QuestStep>
            {
                Collect("jx326", "jxm_513", "Lệnh bài Mộ Tuyết", 1, 0.1, "Lấy được lệnh bài của Mộ Tuyết sơn trang, mặt sau khắc: \"Mất không cấp lại\"."),
                Kill("jx326", "jxm_514", 15, "Bọn thương khách canh trang đã dọn xong, sạch hơn cả quét sân."),
            }),
            Thu("k8", "k7", THCN, null, "Cửu Vĩ Ngân Hồ", 28,
                "Ở Thất Tinh động có ả Cửu Vĩ Ngân Hồ của Thiên Âm Giáo, chuyên dụ người vào động. Hạ ả, xem ả giấu gì. Chín cái đuôi thì giấu được nhiều lắm.",
                "Cửu Vĩ Ngân Hồ chết rồi, nhưng thư của ả gửi Cửu Đầu Kim Phụng ở Mộ Tuyết sơn trang. Một bên chín đuôi, một bên chín đầu, hợp nhau thật.", new List<QuestStep>
            {
                Boss("jx324", "jxm_135", "Cửu Vĩ Ngân Hồ", "Cửu Vĩ Ngân Hồ ngã xuống, để lại một phong thư niêm sáp đỏ, thơm hơn mức cần thiết."),
            }, 1),
            Thu("k9", "k8", CTT, null, "Cửu Đầu Kim Phụng", 30,
                "Cửu Đầu Kim Phụng cầm đầu ở Mộ Tuyết sơn trang. Hạ hắn thì mạng lưới của Thiên Âm Giáo ở Giang Nam tan nát. Yên tâm, ta hỏi kỹ rồi, hắn chỉ có một cái đầu.",
                "Thư trong người Kim Phụng gửi Thác Bạt Kỳ ở Kiếm Môn quan, Tây Hạ cũng nhúng tay. Bọn này viết thư nhiều hơn đánh nhau. Nghỉ ngơi, luyện thêm rồi lên đường.", new List<QuestStep>
            {
                Boss("jx326", "jxm_514", "Cửu Đầu Kim Phụng", "Cửu Đầu Kim Phụng gục ngã, kiểm lại đúng một đầu. Trong áo hắn có thư gửi Thác Bạt Kỳ ở Kiếm Môn quan."),
            }, 2),
        };

        /// <summary>
        /// NPC thành mà các chuỗi nhiệm vụ JX2 cần nhưng dữ liệu bản đồ (Jx2Maps, bảng tìm đường của client) không có: dựng theo mẫu server
        /// (tên, map, tọa độ đổi bằng Tools/Jx2Gen/npc_spot.py, model theo NpcResType qua PETS của gen_npcs.py; quy trình ở
        /// docs/thiet-ke/nhiem-vu-jx2.md mục 6). Không nhận thư sư môn (IsNpc, Game.SectTask), để chuỗi ngẫu nhiên của sim không đổi.
        /// World nối danh sách này vào cuối NPCS. Vòng A0 mới dựng khung, chưa có NPC nào
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>();
        /// <summary>NPC do danh sách NPCS dựng thêm</summary>
        public static bool IsNpc(string id) { foreach (var n in NPCS) if (n.Id == id) return true; return false; }
        /// <summary>
        /// Chuỗi dựng ở tệp riêng nối vào cuối QUESTS, NPCS (thứ tự các việc đã có giữ nguyên): Phạm Trọng Yêm (QuestsJx2PhamTrongYem), Kiếm Môn
        /// quan của Công Tôn Thư (QuestsJx2KiemMon), Trịnh Quán Chi (QuestsJx2TrinhQuanChi), Thiên Môn Trận (QuestsJx2ThienMonTran), Hạ Hầu Cầm
        /// (QuestsJx2HaHauCam)
        /// </summary>
        static QuestsJx2()
        {
            QUESTS.AddRange(QuestsJx2PhamTrongYem.QUESTS); NPCS.AddRange(QuestsJx2PhamTrongYem.NPCS);
            QUESTS.AddRange(QuestsJx2KiemMon.QUESTS); NPCS.AddRange(QuestsJx2KiemMon.NPCS);
            QUESTS.AddRange(QuestsJx2TrinhQuanChi.QUESTS); NPCS.AddRange(QuestsJx2TrinhQuanChi.NPCS);   // Trịnh Quán Chi, tuyến Tây Nam (nhiem-vu-jx2.md mục 9)
            QUESTS.AddRange(QuestsJx2ThienMonTran.QUESTS); NPCS.AddRange(QuestsJx2ThienMonTran.NPCS);   // Thiên Môn Trận cốt truyện (nhiem-vu-jx2.md mục 11)
            QUESTS.AddRange(QuestsJx2HaHauCam.QUESTS); NPCS.AddRange(QuestsJx2HaHauCam.NPCS);   // Hạ Hầu Cầm ở Dương Châu (nhiem-vu-jx2.md mục 10)
            QUESTS.AddRange(QuestsJx2PhongDo.QUESTS); NPCS.AddRange(QuestsJx2PhongDo.NPCS);   // Phong Đô Quỷ Thành (nhiem-vu-phong-do-cuoi-tuan.md phần A)
            QUESTS.AddRange(QuestsJx2TrinhQuanChi2.QUESTS); NPCS.AddRange(QuestsJx2TrinhQuanChi2.NPCS); // Trịnh Quán Chi đoạn 7 tới 13 (nhiem-vu-trinh-quan-chi-2.md)
            QUESTS.AddRange(QuestsJx2TayBac.QUESTS); NPCS.AddRange(QuestsJx2TayBac.NPCS);   // Tây Bắc (nhiem-vu-tay-bac-phai.md mục 2)
            QUESTS.AddRange(QuestsJx2NhapMon.QUESTS); NPCS.AddRange(QuestsJx2NhapMon.NPCS);   // Nhập môn bảy phái (nhiem-vu-tay-bac-phai.md mục 3)
            QUESTS.AddRange(QuestsJx2TieuNgao.QUESTS); NPCS.AddRange(QuestsJx2TieuNgao.NPCS);   // Tiếu Ngạo việc 1 tới 13 (nhiem-vu-tieu-ngao.md)
            QUESTS.AddRange(QuestsJx2ViecNho.QUESTS); NPCS.AddRange(QuestsJx2ViecNho.NPCS);   // Mười sáu việc thế giới nhỏ (nhiem-vu-quan-hung-viec-nho.md mục 2)
        }

        /// <summary>Đặt NPC nhận trả cho việc của chuỗi Tân thủ (Đưa thư trả ở Triệu Diên Niên)</summary>
        static QuestDef With(this QuestDef q, string to) { q.To = to; return q; }
    }
}
