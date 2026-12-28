// Mười sáu việc thế giới nhỏ của JX2 (vòng A11, docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 2, chủ dự án giao 28/12/2026). Theo server JX2
// offline: bảng thưởng settings/task/task_award.txt (mỗi dòng có cột ReputeNum là một việc, cộng 155 danh vọng), điều kiện task_condition.txt,
// vật cần task_entity.txt, lời task_talk.txt và script NPC dùng CTask (script/中原二区/襄阳/npc/古默.lua, 韩义.lua, 时迁.lua; 中原一区/汴京府东/npc/
// 汴京府东村长.lua, 小虎.lua, 冷大夫.lua, 何秀姑.lua, 二混.lua, 何硕举.lua; 野猪林/npc/官差.lua, 王伦.lua; 二龙山/npc/shanzhai_wusong_ljy.lua;
// 梁山泊/npc/shanzhai_songjiang_ljy.lua; 丐帮/npc/丐帮帮主.lua). Bảng task_award.txt cho thẳng kinh nghiệm, tiền, danh vọng (không qua
// GivePlayerAward), nên mỗi việc ở đây cộng đúng các dòng của nó: Xp là tổng ExpNum, Gold là tổng MoneyNum (đồng như các chuỗi JX2 khác), danh
// vọng cố định (FameFix, không qua Points.SplitQuestFame). QuestsJx2 nối QUESTS, NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham chiếu
// Quests, World hay QuestsJx2 trong phần khởi tạo.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2ViecNho
    {
        /// <summary>Tên chuỗi trong sổ nhiệm vụ, theo task_event.txt (EventID 1, 3, 4, 5)</summary>
        public const string ARC_CO_MAC = "Cổ Mặc ở Tương Dương", ARC_NU_PHUC = "Hàng hóa tiệm Nữ phục", ARC_TIEU_SU = "Bảo đao của Tiêu sư", ARC_LUC_LAM = "Lục Lâm hảo hán";
        /// <summary>Id 16 việc, theo thứ tự task_award.txt</summary>
        public static readonly string[] IDS =
        {
            "vn_comac1", "vn_comac2", "vn_nuphuc", "vn_tieusu", "vn_bk1", "vn_bk2", "vn_bk3", "vn_tt1",
            "vn_tt2", "vn_tt3", "vn_votong", "vn_tg1", "vn_tg2", "vn_tg3", "vn_sontrai", "vn_tg4",
        };
        /// <summary>Tổng danh vọng của 16 việc (cột ReputeNum của task_award.txt)</summary>
        public const double FAME_SUM = 155;

        // NPC có sẵn ở Tương Dương (bảng tìm đường): Cổ Mặc 古默, Hàn Nghĩa 韩义 (Hàn tổng quản), Chủ tiệm y phục nữ, Xa phu phía nam, Thái thú 襄阳太守
        // (Tư Mã Thái Thú của lời thoại), Tiêu sư 镖师, Chủ tiệm vũ khí, Thiên Túc Minh (Thời Thiên 时迁 lấy tên giả); Tống Giang ở Lương Sơn Bạc
        // (QuestsJx2PhamTrongYem), Long Tại Thiên ở Cái Bang
        const string CO_MAC = "jx350_32", HAN_NGHIA = "jx350_31", NU_PHUC = "jx350_04", XA_PHU = "jx350_09", THAI_THU = "jx350_22", TIEU_SU = "jx350_29",
            VU_KHI = "jx350_00", THOI_THIEN = "jx350_33", TONG_GIANG = "jx208_tonggiang", LONG = "jx209_longtaithien";
        /// <summary>
        /// NPC dựng thêm (NPCS): năm người ở Đông Biện Kinh (汴京府东) đứng theo npc_pos_info.txt, đổi bằng npc_spot.py (Thôn trưởng 218,179, Hổ con
        /// 216,178, Hà Tú Cô 217,177, Lãnh đại phu 231,181, Hà Thạc Cử 196,185); Võ Tòng ở Nhị Long sơn (server không đặt chỗ, đứng cạnh lối vào)
        /// </summary>
        public const string THON_TRUONG = "jx205_thontruong", HO_CON = "jx205_hocon", HA_TU_CO = "jx205_hatuco", LANH = "jx205_lanhdaiphu",
            HA_THAC = "jx205_hathaccu", VO_TONG = "jx207_votong";
        /// <summary>Vật phẩm nhiệm vụ bán ở Ngự Các khóa (Shops.NGU_CAC_QUEST): Cát Cánh 1/2/2, Xạ hương 1/2/4, Túy Mộng Tửu 1/1/13 của JX2</summary>
        public const string CAT_CANH = "cat_canh", XA_HUONG = "xa_huong", TUY_MONG = "tuy_mong_tuu";
        /// <summary>Ô atlas goods-icons của ba món (dải 710 tới 719 của vòng này)</summary>
        public const int CELL = 710;

        // Bãi quái: Đông Biện Kinh jx205 Sói xám jxm_331, Lưu Manh jxm_46, Côn đồ jxm_48; Hạnh Hoa thôn jx202 Heo rừng jxm_210; Nhị Long sơn jx207 Hổ
        // jxm_28, Sói điên jxm_19; Dã Trư lâm jx217 Quan sai jxm_523, Vương Luân jxm_525; Lương Sơn Bạc jx208 Sơn tặc jxm_50, Cao Cầu jxm_528;
        // Phục Ngưu sơn jx311 Kim đao binh jxm_121
        const string DBK = "jx205", HHT = "jx202", NLS = "jx207", DTL = "jx217", LSB = "jx208", PNS = "jx311";

        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Give(string npc, string item, double need, string say = null) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Người server bắt đánh (bước elite): hiện ra ở bãi mob, cao hơn bãi 2 cấp</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        /// <summary>Một việc: lvl là điều kiện cấp (task_condition.txt, [Đ] ở tài liệu khi server khóa bằng cấp 99, 100), xp, gold, fame là tổng các dòng task_award.txt của việc</summary>
        static QuestDef Q(string id, string arc, string after, string giver, string to, string name, double lvl, double xp, double gold, double fame, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = arc, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, Xp = xp, Gold = gold, FameFix = fame, Text = text, Done = done, Steps = steps };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Cổ Mặc ở Tương Dương (EventID 1) ----------
            // Nhiệm vụ 1 Cổ Mặc: Cát cánh, Hoàng liên, Xạ hương (task_entity 1/2/2, 1/2/3, 1/2/4, mỗi thứ 1); 200 đồng, 200 kinh nghiệm, 20 danh vọng.
            // Server đòi cấp 100 [Đ: cấp 20]
            Q("vn_comac1", ARC_CO_MAC, null, CO_MAC, null, "Thảo dược cho phụ thân", 20, 200, 200, 20,
                "Bệnh cũ của gia phụ lại tái phát, lại ngay lúc chiến tranh nên dược liệu không đủ để chữa trị! Đơn thuốc này cần Cát cánh, Hoàng liên, Xạ hương. Vị hiệp sĩ này có thể giúp ta tìm được không?",
                "Thật đa tạ, ta phải sắc thuốc cho cha đây. Nhưng thời thế loạn lạc, gia cảnh lại khó khăn, ta chẳng biết phải làm sao nữa.", new List<QuestStep>
            {
                Give(CO_MAC, CAT_CANH, 1), Give(CO_MAC, QuestsJx2KiemMon.HOANG_LIEN, 1), Give(CO_MAC, XA_HUONG, 1, "Bạn đã đưa đủ ba vị thảo dược cho Cổ Mặc."),
            }),
            // Nhiệm vụ 2 Cổ Mặc và hai việc Hàn tổng quản (韩义.lua): xin Hàn tổng quản nhận Cổ Mặc làm gia đinh, đoạt lại Thanh Hoa Từ Khí bị thổ phỉ Phục
            // Ngưu Sơn cướp, về báo Hàn tổng quản rồi Cổ Mặc; 10 danh vọng. Server không có kinh nghiệm, không có bước hạ thổ phỉ (thiếu trigger) [Đ]
            Q("vn_comac2", ARC_CO_MAC, "vn_comac1", CO_MAC, null, "Việc làm cho Cổ Mặc", 40, 0, 0, 10,
                "Hàn tổng quản ở phủ Tư Mã Thái Thú hiện đang tuyển gia đinh, ta vốn không nhà không cửa, ngươi có thể hỏi thăm giúp ta không? Nếu được nhận vào thì nửa đời sau không phải lo nghĩ.",
                "Thật tốt quá, ngươi đã nhiều lần ra tay giúp đỡ, ơn này ghi lòng tạc dạ. Ta không biết nhiều về bọn giặc cỏ đó nhưng trong thành có Trương Ảnh biết bọn này, ngươi đến đó hỏi xem.", new List<QuestStep>
            {
                Talk(HAN_NGHIA, "Hàn tổng quản: triều đình đang cắt bớt bổng lộc, ta còn muốn giảm nô gia. Nếu ngươi giúp được Thái Thú thì may ra còn cơ hội. Thái Thú mua một cỗ Thanh Hoa Từ Khí vận chuyển về gần đến Tương Dương thì bị bọn thổ phỉ ở Phục Ngưu Sơn cướp đi."),
                Boss(PNS, "jxm_121", "Thủ lĩnh thổ phỉ", "Đã hạ thủ lĩnh thổ phỉ, đoạt lại Thanh Hoa Từ Khí. Đem về cho Hàn tổng quản."),
                Talk(HAN_NGHIA, "Hàn tổng quản: quả là có bản lĩnh! Không ngờ bọn chúng cũng bị ngươi hạ gục. Bằng hữu ngươi nhất định sẽ được nhận vào phủ làm việc."),
            }),
            // ---------- Hàng hóa tiệm Nữ phục (EventID 3, cấp 8) ----------
            // Năm việc nối nhau: hỏi Xa phu, hỏi Thái Thú thủ lệnh, đưa Thái Thú 5 lượng, báo Xa phu, báo Chủ tiệm; 4 × 50 + 200 kinh nghiệm, 800 đồng, 15
            // danh vọng. Bước nộp 5 lượng bỏ như các bước nộp tiền của chuỗi nhập môn [Đ]
            Q("vn_nuphuc", ARC_NU_PHUC, null, NU_PHUC, null, "Hàng hóa tiệm Nữ phục", 8, 400, 800, 15,
                "Gần đây buôn bán rất phát đạt. Ta là phận nữ nhi không tiện đi xa lấy hàng. Có thể giúp ta đến hỏi Xa phu ở Nam môn xem y có thể chở số quần áo ta đặt mua về không?",
                "Xa phu Nam môn nói ngày mai có thể xuất phát đi lấy hàng, ta chỉ cần chuẩn bị đủ tiền là được. Xin đa tạ! Đây là phần thưởng của ngươi.", new List<QuestStep>
            {
                Talk(XA_PHU, "Xa phu: lúc trước thì được nhưng giờ thì hơi khó! Gần đây khắp nơi loạn lạc, Thái Thú hạ lệnh không có thủ lệnh của ông ta thì không ai được ra khỏi thành."),
                Talk(THAI_THU, "Thái Thú: muốn lệnh bài ra thành cũng được nhưng phải nộp 5 lượng bạc! Mộc bài của ta dùng sam mộc đỏ điêu khắc bảy lần bảy bốn mươi chín ngày, chống được nước và lửa. [Bạn nộp đủ tiền] Đây là lệnh bài ra thành, hãy nhận lấy."),
                Talk(XA_PHU, "Xa phu: có cái này thì ta an tâm rời thành mà không sợ bị vệ binh bắt lại. Ngươi về báo với Chủ tiệm Nữ phục ngày mai ta xuất phát."),
            }),
            // ---------- Bảo đao của Tiêu sư (EventID 4, cấp 10) ----------
            // Hỏi Chủ tiệm vũ khí, tìm 10 Nanh heo rừng (2/1/7) mài Dã Ngân Phấn, báo Tiêu sư; 50 + 50 + 350 kinh nghiệm, 800 đồng, 20 danh vọng. Server tìm ở
            // Nam Biện Kinh; Nam Biện Kinh của game không có heo rừng nên lấy ở Hạnh Hoa thôn [Đ]
            Q("vn_tieusu", ARC_TIEU_SU, null, TIEU_SU, null, "Bảo đao của Tiêu sư", 10, 450, 800, 20,
                "Nghe nói hiện nay Lưu Khấu lộng hành thủ đoạn vô cùng tàn nhẫn, ta và thủ hạ sao dám ra khỏi thành! Mấy hôm trước có nhờ Chủ tiệm vũ khí làm một thanh Lượng Ngân Bảo Đao, hiện giờ vẫn chưa xong. Có thanh đao này thì ta yên tâm chuyển tiêu.",
                "À! Thế thì hay quá! Ngươi vất vả nhiều rồi, đây là phần thưởng của ngươi.", new List<QuestStep>
            {
                Talk(VU_KHI, "Chủ tiệm vũ khí: mạ bạc lưỡi đao này cần Dã Ngân Phấn, mà Dã Ngân Phấn phải mài từ nanh heo rừng. Xem ra ngươi cũng có chút bản lĩnh, hãy tìm 10 nanh heo rừng về đây!"),
                Collect(HHT, "jxm_210", "Nanh heo rừng", 10, 0.5),
                Talk(VU_KHI, "Chủ tiệm vũ khí: không ngờ trẻ tuổi như ngươi lại có bản lĩnh hơn người. Ngươi hãy về báo với Tiêu sư vài ngày sau lại lấy đao!"),
            }),
            // ---------- Lục Lâm hảo hán (EventID 5) ----------
            // Biện Kinh Đông trưởng thôn 1: 5 Răng sói xám (2/1/3) ở ruộng dưa; 193 đồng, 300 kinh nghiệm, 5 danh vọng, Phong thư 2/0/18. Server cấp 99 [Đ: cấp 10]
            Q("vn_bk1", ARC_LUC_LAM, null, THON_TRUONG, null, "Sói xám ruộng dưa", 10, 300, 193, 5,
                "Từ khi những người đại hiệp như ngươi xuất hiện, quái trong thôn ngày một nhiều. Gần ruộng dưa xuất hiện nhiều tiểu thổ lang quậy phá, ngươi mau đến đó trừ khử chúng và mang 5 cái răng sói xám về!",
                "Bằng hữu quả nhiên thân thủ bất phàm! Nhớ năm xưa Thời Thiên còn ở trong thôn, mấy tên lưu manh không dám gây sự, tiếc rằng anh ấy lấy cắp Ngự Thư Bính nên bị đuổi khỏi thôn. Gần đây có người thấy anh ta ở Tương Dương, nếu ngươi có ba phong thư của dân làng thì dễ gặp hơn. Đây là một phong.", new List<QuestStep>
            {
                Collect(DBK, "jxm_331", "Răng sói xám", 5, 0.5),
            }),
            // Biện Kinh Dược Dẫn 1–3 (小虎.lua, 冷大夫.lua): mời Lãnh đại phu, 3 Xạ hương của bọn lưu manh, mang thuốc về; 195 đồng, 300 kinh nghiệm, 5 danh vọng,
            // Phong thư 2/0/23. Server cấp 99 [Đ: cấp 10]; ba việc của thôn nối nhau vì việc của game chỉ có một việc đứng trước [Đ]
            Q("vn_bk2", ARC_LUC_LAM, "vn_bk1", HO_CON, null, "Thuốc cho mẫu thân Hổ con", 10, 300, 195, 5,
                "Hu hu! Mẫu thân ngã bệnh rồi, ngươi giúp ta tìm đại phu được không? Nghe nói Lãnh đại phu đang ở hướng đông suối thác hái thuốc.",
                "Xin đa tạ! Lúc trước trong thôn có vị đại hiệp tên Thời Thiên cũng tốt bụng như ngài. Khi Thời Thiên thúc đi có để lại một bức thư, nói đợi cháu lớn lên tìm được hai bức còn lại thì lên Tương Dương tìm ông ta học võ. Giờ giao bức thư lại cho hiệp sĩ.", new List<QuestStep>
            {
                Talk(LANH, "Lãnh đại phu: mẹ cậu ta làm việc quá độ nên khí huyết không lưu thông. Thuốc ta có nhưng thiếu một vị: Xạ hương trên người bọn lưu manh, ngươi đi lấy 3 cái là đủ."),
                Collect(DBK, "jxm_46", "Xạ hương", 3, 0.5),
                Talk(LANH, "Lãnh đại phu: tốt lắm! Ngươi mang gói thuốc này về cho Hổ con, chỉ cần mẹ hắn uống đúng liều lượng, ba ngày là khỏi!"),
            }),
            // Biện Kinh Đông Thư sinh 1–4 (何秀姑.lua, 二混.lua, 何硕举.lua): tìm Hà Thạc Cử ở chỗ Nhị Hỗn, giáo huấn Nhị Hỗn, 5 Tú Hoa hài (2/1/11) của bọn
            // côn đồ, về báo Hà Tú Cô; 100 + 193 + 250 đồng, 150 + 300 + 400 kinh nghiệm, 5 danh vọng, Phong thư 2/0/22. Server cấp 99 [Đ: cấp 10]
            Q("vn_bk3", ARC_LUC_LAM, "vn_bk2", HA_TU_CO, null, "Huynh trưởng của Hà Tú Cô", 10, 850, 543, 5,
                "Nhị Hỗn thường tụ tập mấy tên lưu manh quấy nhiễu lương dân. Ca ca Hà Thạc Cử đến cãi lý giờ vẫn chưa về, ta rất lo lắng. Nhị Hỗn ở gần mấy căn nhà phía dưới, phiền bằng hữu đến đó xem thử!",
                "Xin đa tạ! Có chút lễ vật xin nhận cho. Thời Thiên năm xưa ở trong thôn, nay nghe nói xuất hiện ở Tương Dương phủ. Anh ta đang mang tội không dễ lộ diện, ngươi đã có đủ ba phong thư của dân làng, mang lên Tương Dương tìm anh ta thử xem.", new List<QuestStep>
            {
                Boss(DBK, "jxm_46", "Nhị Hỗn", "Nhị Hỗn: đại hiệp xin tha mạng! Hà Thạc Cử nào? Tên đó ta trốn hắn còn không kịp, sao lại đem giấu? Có thể anh ta bị lạc đường, bằng hữu đến chỗ khác tìm thử!"),
                Talk(HA_THAC, "Hà Thạc Cử: ta vốn đi gặp Nhị Hỗn, không may giữa đường gặp bọn côn đồ bắt đến đây. Bằng hữu dạy chúng một bài học, nhân tiện đem 5 Tú Hoa hài về!"),
                Collect(DBK, "jxm_48", "Tú Hoa hài", 5, 0.5),
                Talk(HA_THAC, "Hà Thạc Cử: đã trừng trị bọn côn đồ. Về báo cho Hà Tú Cô rằng ca ca làm mọi chuyện đều đáng làm, đừng quá lo lắng!"),
            }),
            // Thời Thiên Tương Dương (1): đưa ba phong thư, 3 Hổ bì (2/2/16) ở Nhị Long sơn; 300 đồng, 500 kinh nghiệm, 5 danh vọng. Server không đặt cấp mà đòi
            // ba phong thư của ba việc trên (game: nối sau việc thứ ba) [Đ: cấp 20, Hổ của Nhị Long sơn cấp 24]
            Q("vn_tt1", ARC_LUC_LAM, "vn_bk3", THOI_THIEN, null, "Thư của dân làng", 20, 500, 300, 5,
                "Ta là Thiên Túc Minh, sao ai cũng nhầm lẫn vậy nhỉ? [Bạn đưa ba phong thư của dân làng] Ở đây không tiện. Gần đây ở Nhị Long sơn xuất hiện không ít bạch hổ, ngươi giúp ta đến đó giết chúng lấy 3 tấm hổ bì nhé!",
                "Tốt quá, hổ bì đã đủ. Đến cấp 25 quay lại nhé!", new List<QuestStep>
            {
                Collect(NLS, "jxm_28", "Hổ bì", 3, 0.3),
            }),
            // Thời Thiên Tương Dương (2): 3 Mật thư (2/0/19) của Quan sai ở Dã Trư lâm (官差.lua rơi 30%); 450 đồng, 700 kinh nghiệm, 5 danh vọng; cấp 25
            Q("vn_tt2", ARC_LUC_LAM, "vn_tt1", THOI_THIEN, null, "Mật thư của Quan sai", 25, 700, 450, 5,
                "Ngươi đến đúng lúc lắm, ta vừa nhận được tin có một số quan sai sắp đi qua Dã Trư lâm, chúng mang theo mật thư của triều đình. Ngươi đến Dã Trư lâm đánh bại quan sai, lấy 3 mật thư.",
                "Ngươi khá lắm, ta có việc phải làm rồi, đến cấp 30 quay lại nhé!", new List<QuestStep>
            {
                Collect(DTL, "jxm_523", "Mật thư", 3, 0.3),
            }),
            // Thời Thiên Tương Dương (3): Không Không Diệu Thủ của Vương Luân ở Dã Trư lâm (王伦.lua rơi 50%); 600 đồng, 1.000 kinh nghiệm, 5 danh vọng; cấp 30
            Q("vn_tt3", ARC_LUC_LAM, "vn_tt2", THOI_THIEN, null, "Không Không Diệu Thủ", 30, 1000, 600, 5,
                "Lần trước gặp bọn thị vệ mang đao, vật phòng thân Không Không Diệu Thủ của ta bị cướp mất. Ta đã điều tra ra đó chính là Vương Luân, hiện ở Dã Trư lâm, nhưng ta không tiện lộ diện. Thuộc hạ của hắn cũng rất lợi hại, ngươi nhớ cẩn thận.",
                "Tốt lắm! Thời Thiên ta không nhìn lầm người. Tấm bản đồ Sơn Hà Xã Tắc đã xuất hiện rồi, thiên hạ bắt đầu dậy sóng. Ta có một huynh đệ ở Nhị Long sơn chuyên cướp của người giàu chia cho người nghèo, nếu ngươi có hứng thú thì nên đến đó một chuyến.", new List<QuestStep>
            {
                Collect(DTL, "jxm_525", "Không Không Diệu Thủ", 1, 0.5),
            }),
            // Võ Tòng_Nhị Long sơn: hạ Lương Trung Thư lấy Trung Thư Lệnh (2/0/24); 300 đồng, 500 kinh nghiệm, 10 danh vọng [Đ: cấp 30 như việc trước]
            Q("vn_votong", ARC_LUC_LAM, "vn_tt3", VO_TONG, null, "Trung Thư Lệnh", 30, 500, 300, 10,
                "Ngươi được Thời Thiên đặc cách đến? Hiện nay dưới chân núi có một đám quan binh. Đánh giặc trước tiên phải bắt tướng, chỉ cần ngươi đánh bại tên thủ lĩnh Lương Trung Thư, lấy được Trung Thư Lệnh thì không cần đánh chúng cũng tự bại.",
                "Đa tạ ngươi! Nể mặt Thời Thiên ta không thể từ chối, nhưng Nhị Long sơn đang khó khăn, chi bằng ngươi lên Lương Sơn Bạc cùng các huynh đệ truy tìm tấm bản đồ Sơn Hà Xã Tắc. Thủ lĩnh Tống Giang đại ca là người có tình có nghĩa.", new List<QuestStep>
            {
                Boss(NLS, "jxm_19", "Lương Trung Thư", "Đã đánh bại Lương Trung Thư, lấy được Trung Thư Lệnh. Về báo Võ Tòng."),
            }),
            // Tống Giang_Thủy Bạc (1): đầu quan sai (2/0/20) ở Dã Trư lâm; 300 đồng, 500 kinh nghiệm, 10 danh vọng
            Q("vn_tg1", ARC_LUC_LAM, "vn_votong", TONG_GIANG, null, "Lễ ra mắt Lương Sơn", 30, 500, 300, 10,
                "Từ lâu đã nghe danh Võ Nhị Lang. Quốc có quốc pháp, gia có gia quy, Lương Sơn cũng không nằm ngoại lệ. Hãy đến Dã Trư lâm lấy được đầu của quan sai mới có thể gia nhập.",
                "Khá lắm, từ nay chúng ta là huynh đệ hảo hán một nhà. Trước tiên hãy học thuộc khẩu hiệu: Thay trời hành đạo!", new List<QuestStep>
            {
                Collect(DTL, "jxm_523", "Đầu quan sai", 1, 1),
            }),
            // Tống Giang_Thủy Bạc (2): trừ tên giặc cỏ mạo danh Tống Giang, lấy bài phù (2/0/27, 2/0/28); 300 đồng, 500 kinh nghiệm, 10 danh vọng
            Q("vn_tg2", ARC_LUC_LAM, "vn_tg1", TONG_GIANG, null, "Kẻ mạo danh Tống Giang", 30, 500, 300, 10,
                "Gần đây có một tên giặc cỏ dám mạo muội tên của ta để làm chuyện đồi bại, ngươi đi khử trừ tên này lấy tấm bài phù rồi quay lại gặp ta!",
                "Tên này đáng phải chết! Ngươi làm khá lắm, đây là phần thưởng. Đến cấp 35 quay lại tìm ta, ta còn có việc nhờ ngươi.", new List<QuestStep>
            {
                Boss(LSB, "jxm_50", "Giặc cỏ mạo danh", "Đã trừ tên giặc cỏ mạo danh Tống Giang, lấy được bài phù."),
            }),
            // Tống Giang_Thủy Bạc (3): đến Cái Bang nhờ Long Tại Thiên viện trợ; 300 đồng, 500 kinh nghiệm, 10 danh vọng. Server cấp 99, Tống Giang dặn cấp 35
            // [Đ: cấp 35]; server trả ở Tống Giang sau việc Long Tại Thiên, game trả khi tới Long Tại Thiên (việc đưa tin) [Đ]
            Q("vn_tg3", ARC_LUC_LAM, "vn_tg2", TONG_GIANG, LONG, "Viện binh Cái Bang", 35, 500, 300, 10,
                "Ta vừa nhận được tin, triều đình chuẩn bị binh mã tiêu diệt Lương Sơn. Cái Bang và Lương Sơn kết tình giao hữu, môi hở răng lạnh. Ngươi đến đó gặp Long Tại Thiên bang chủ xem có cách nào trợ giúp không?",
                "Máu chảy ruột mềm, ta nhất định sẽ ra tay giúp sức. Nhưng Cái Bang ta sắp cử hành Hiên Viên đại hội, còn nhiều việc phải làm.", new List<QuestStep>()),
            // Sơn trại Long Tại Thiên (丐帮帮主.lua): 10 Túy Mộng Tửu cho Hiên Viên đại hội; 300 đồng, 500 kinh nghiệm, 10 danh vọng; về báo Tống Giang
            Q("vn_sontrai", ARC_LUC_LAM, "vn_tg3", LONG, TONG_GIANG, "Hiên Viên đại hội", 35, 500, 300, 10,
                "Hãy giúp ta tìm 10 bình Túy Mộng Tửu để tổ chức đại hội! Cử hành xong ta sẽ giúp sức cho Tống đại ca!",
                "Cái Bang quả là nghĩa khí hơn người, được sự trợ giúp của họ thì yên tâm rồi. Quân triều đình đã kéo đến chân núi, dẫn đầu là Cao Cầu.", new List<QuestStep>
            {
                Give(LONG, TUY_MONG, 10, "Long Tại Thiên: bằng hữu quả nhiên trọng chữ tín. Cứ trở về nói với Tống đầu lĩnh, cử hành xong Hiên Viên đại hội, Cái Bang ta sẽ đến ngay!"),
            }),
            // Tống Giang_Thủy Bạc (4): đánh bại Cao Cầu đoạt cờ lệnh (2/0/25); 300 đồng, 500 kinh nghiệm, 10 danh vọng. Việc (5) gặp Lý Sư Sư không có danh vọng, không làm
            Q("vn_tg4", ARC_LUC_LAM, "vn_sontrai", TONG_GIANG, null, "Cờ lệnh của Cao Cầu", 35, 500, 300, 10,
                "Dẫn đầu đám quân triều đình là Cao Cầu, chỉ cần ngươi đánh bại hắn đoạt được cờ lệnh là quân binh ắt tự bại!",
                "Ngươi vất vả quá. Lương Sơn chúng ta cướp của người giàu chia cho người nghèo, đừng quên câu khẩu hiệu: Thay trời hành đạo!", new List<QuestStep>
            {
                Collect(LSB, "jxm_528", "Cờ lệnh", 1, 1),
            }),
        };

        /// <summary>NPC dựng thêm; model chép của NPC có sẵn cùng dáng (không cần nhập model mới)</summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = THON_TRUONG, Name = "Thôn trưởng", Role = null, Map = DBK, X = 100.5, Y = 82.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011a:60", Scale = 0.92 } }, // 村长
            new NpcDef { Id = HO_CON, Name = "Hổ con", Role = null, Map = DBK, X = 90.5, Y = 82.5, Look = new Look { Body = "human", Model = "jx2:passby_019_019_019a:60", Scale = 1 } }, // 小虎子
            new NpcDef { Id = HA_TU_CO, Name = "Hà Tú Cô", Role = null, Map = DBK, X = 88.5, Y = 76.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_005_005_005a:60", Scale = 1 } }, // 何秀姑
            new NpcDef { Id = LANH, Name = "Lãnh đại phu", Role = null, Map = DBK, X = 146.5, Y = 60.5, Look = new Look { Body = "human", Model = "jx2:passby_051_051_051a:60", Scale = 1 } }, // 冷大夫
            new NpcDef { Id = HA_THAC, Name = "Hà Thạc Cử", Role = null, Map = DBK, X = 74.5, Y = 173.5, Look = new Look { Body = "human", Model = "jx2:passby_065_065_065a:60", Scale = 1 } }, // 何硕举
            new NpcDef { Id = VO_TONG, Name = "Võ Tòng", Role = null, Map = NLS, X = 150.5, Y = 55.5, Look = new Look { Body = "human", Model = "jx2:enemy_027_027_027a:70", Scale = 1 } }, // 武松 (山寨)
        };
    }
}
