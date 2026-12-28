// Chuỗi nhập môn của bảy phái gốc JX2 (nhiệm vụ phái N3, docs/thiet-ke/nhiem-vu-tay-bac-phai.md mục 3, chủ dự án giao 28/12/2026). Theo server
// JX2 offline: script/task/faction/faction_main_{sl,wd,em,gb,tm,wp,ym}.lua (biến 1001 tới 1005, 1032; mỗi phái một chuỗi, xong thì
// ModifyReputation(10, 0) và tặng áo, mũ phái), NPC ở script/中原*/…/npc, 西南区/五毒教/npc; chỗ đứng theo bảng NPC của client (Jx2Npcs.TOWN).
// Server dùng chuỗi này để bái sư; game bái sư ở Sứ giả môn phái (tt6), nên chuỗi mở khi đã ở đúng phái (QuestDef.Sect) như lễ nhập môn [Đ].
// Danh vọng 10 cố định (FameFix); server không cho kinh nghiệm mà tặng áo, mũ phái, ở đây thay bằng thưởng chung của việc JX2 (Xp để 0 cho
// Quests tự đặt) [Đ]. QuestsJx2 nối QUESTS, NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham chiếu Quests, World hay QuestsJx2.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2NhapMon
    {
        public const string ARC = "Nhập môn";
        public const double LVL = 10, FAME = 10;
        // NPC có sẵn: Thiếu Lâm Phương Trượng, Hồng Thất, Long Tại Thiên (QuestsJx2PhamTrongYem), Tử Hạc Chân Nhân (QuestsJx2KiemMon), Đường Xuân
        // (QuestsJx2HaHauCam), Bạch Doanh Doanh (QuestsJx2TrinhQuanChi), Xa Thái Quân (QuestsJx2ThienMonTran); Nạn dân Giáp, Ất, Bính, Đinh ở Thành
        // Đô, Chu Thiện Nhân ở Thành Đô, Triệu Phổ, Cấm quân ở Biện Kinh (bảng tìm đường), Mộc Quế Anh sư phụ Dương Gia ở Thiên Ba Dương phủ, Mã Tịnh Sinh, Tống Nguyên An, Đường Thiên Tiếu là sư phụ có sẵn (TranPhai)
        const string PHUONG_TRUONG = "jx204_phuongtruong", HONG_THAT = "jx209_hongthat", LONG = "jx209_longtaithien", THCN = "jx312_thcn",
            DUONG_XUAN = "jx305_duongxuan", BACH = "jx407_bachdoanhdoanh", XA = "jx219_xathaiquan", TRIEU_PHO = "jx200_33", CAM_QUAN = "jx200_35",
            MQA = "jx219_sp18", CHU_THIEN = "jx300_36", TONG_NGUYEN = "jx209_sp12", MA_TINH = "jx209_sp11", DUONG_THIEN = "jx305_sp6", ND_GIAP = "jx300_31", ND_AT = "jx300_32", ND_BINH = "jx300_33", ND_DINH = "jx300_34";
        /// <summary>NPC dựng thêm (NPCS), chỗ đứng theo Jx2Npcs.TOWN đổi bằng npc_spot.py --cell</summary>
        public const string HUYEN_MINH = "jx204_huyenminh", HOA_CONG = "jx204_hoacong", HUONG_KHACH = "jx204_huongkhach", TRUONG_NGO = "jx312_truongngo",
            CHAN_NHU = "jx303_channhu", VUU_TRI_VI = "jx209_vuutrivi", TRAN_CHUNG = "jx209_tranchung", DUONG_VAN = "jx305_duongvan",
            CAU_SACH = "jx407_causach", PHUONG_VIEN = "jx407_phuongvien", TAY_DO = "jx407_taydo";

        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Give(string npc, string item, double need, string say = null) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestDef Q(string id, string sect, string giver, string to, string name, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, Sect = sect, Name = name, Giver = giver, To = to, Lvl = LVL, FameFix = FAME, Text = text, Done = done, Steps = steps };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // faction_main_sl.lua (biến 1001): Huyền Từ → Huyền Minh → Hỏa Công Đầu tẩy trần (bố thí 50 đồng) → Huyền Minh → Hương Khách dưới chân núi
            // đòi 3 bánh ngô đổi cháo Lạp Bát → Huyền Minh → Phương Trượng
            Q("nm_thieulam", "thieulam", PHUONG_TRUONG, null, "Nhập môn Thiếu Lâm",
                "Xin thí chủ tẩy trần trước sau đó quay lại tìm bần tăng. Mọi việc thí chủ có thể hỏi Huyền Minh.",
                "Thí chủ đã tẩy trần, dâng cháo Lạp Bát, tâm thành đáng quý. Từ nay là đệ tử Thiếu Lâm, có thể bái sư học nghệ!", new List<QuestStep>
            {
                Talk(HUYEN_MINH, "Huyền Minh: trước tự có con suối nhỏ, mời thí chủ đến đó tìm Hỏa Công Đầu để tẩy trần, sau đó hãy quay lại tìm ta."),
                Talk(HOA_CONG, "Hỏa Công Đầu: xin thí chủ bố thí tiền nhang đèn rồi hãy tẩy trần tịnh thân. Tẩy trần xong rồi, đi tìm Huyền Minh!"),
                Talk(HUYEN_MINH, "Huyền Minh: hãy xuống chân núi tìm Hương Khách xin 1 chén cháo Lạp Bát!"),
                Talk(HUONG_KHACH, "Hương Khách: cháo Lạp Bát thì có, nhưng thí chủ làm giúp ta 3 cái bánh ngô để đổi."),
                Give(HUONG_KHACH, "banh_ngo", 3, "Bạn đã lấy được cháo Lạp Bát, có thể quay về tìm Huyền Minh!"),
                Talk(HUYEN_MINH, "Huyền Minh bảo bạn tìm Phương Trượng để gia nhập Thiếu Lâm!"),
            }),
            // faction_main_wd.lua (biến 1002): Tử Hạc Chân Nhân → Trương Ngọ Dương; bái sư cần 1 Hiệp Thiếu Kiếm và 1 bình Thiêu tửu → Chưởng môn
            Q("nm_vodang", "vodang", THCN, null, "Nhập môn Võ Đang",
                "Muốn vào Võ Đang, ngươi đi gặp Trương Ngọ Dương xin nhập môn.",
                "Ngươi đã bái sư, từ nay là đệ tử Võ Đang, có thể bái sư học nghệ!", new List<QuestStep>
            {
                Talk(TRUONG_NGO, "Trương Ngọ Dương: muốn bái sư thì mang lễ vật đến đây, một bình Thiêu tửu là đủ tấm lòng."),
                Give(TRUONG_NGO, "thieu_tuu", 1, "Bạn đã bái sư, có thể quay về tìm Chưởng môn!"),
            }),
            // faction_main_em.lua (biến 1003): Chân Như Sư Thái → Chu Thiện Nhân ở Thành Đô → báo bốn nạn dân ở cổng thành → Chu Thiện Nhân → giáo huấn
            // Lưu Manh ở Tây Thành Đô (二混.lua) lấy 2 bình Thiêu tửu → Chu Thiện Nhân → Chân Như Sư Thái
            Q("nm_ngami", "ngami", CHAN_NHU, null, "Nhập môn Nga Mi",
                "Nga Mi lấy từ bi làm gốc. Mau đi Thành Đô giúp Chu Thiện Nhân!",
                "Ngươi giúp người không cầu báo đáp, đúng là tâm tính của đệ tử Nga Mi. Từ nay có thể bái sư học nghệ!", new List<QuestStep>
            {
                Talk(CHU_THIEN, "Chu Thiện Nhân: hãy thông báo cho Nạn dân Giáp, Ất, Bính, Đinh ở cổng thành đến nhận cứu tế!"),
                Talk(ND_GIAP, "Bạn đã báo tin cho Nạn dân Giáp!"),
                Talk(ND_AT, "Bạn đã báo tin cho Nạn dân Ất!"),
                Talk(ND_BINH, "Bạn đã báo tin cho Nạn dân Bính!"),
                Talk(ND_DINH, "Bạn đã báo tin cho Nạn dân Đinh! Về báo Chu Thiện Nhân."),
                Talk(CHU_THIEN, "Chu Thiện Nhân: bạn hãy giáo huấn Lưu Manh ở Tây Thành Đô, lấy 2 bình Thiêu tửu!"),
                Boss("jx301", "jxm_46", "Lưu Manh Nhị Hỗn", "Lưu Manh chịu thua, trả lại 2 bình Thiêu tửu. Về báo Chu Thiện Nhân."),
                Talk(CHU_THIEN, "Chu Thiện Nhân bảo bạn đến gặp Chân Như Sư Thái!"),
            }),
            // faction_main_gb.lua (biến 1004): Long Tại Thiên nhờ phân phát 6 bình Thiêu tửu (Nhập Bang tửu) cho Hồng Thất, Vưu Tri Vị, Tống Nguyên An,
            // Mã Tịnh Sinh, Trần Chung Hạc và Bang chủ
            Q("nm_caibang", "caibang", LONG, null, "Nhập môn Cái Bang",
                "Long Tại Thiên nhờ bạn tìm 6 bình Thiêu tửu phân phát cho các đệ tử Cái Bang!",
                "Rượu nhập bang đã dâng đủ. Từ nay ngươi là huynh đệ Cái Bang, có thể bái sư học nghệ!", new List<QuestStep>
            {
                Give(HONG_THAT, "thieu_tuu", 1, "Bạn đã dâng Nhập Bang tửu cho Hồng Thất!"),
                Give(VUU_TRI_VI, "thieu_tuu", 1, "Bạn đã dâng Nhập Bang tửu cho Vưu Tri Vị!"),
                Give(TONG_NGUYEN, "thieu_tuu", 1, "Bạn đã dâng Nhập Bang tửu cho Tống Nguyên An!"),
                Give(MA_TINH, "thieu_tuu", 1, "Bạn đã dâng Nhập Bang tửu cho Mã Tịnh Sinh!"),
                Give(TRAN_CHUNG, "thieu_tuu", 1, "Bạn đã dâng Nhập Bang tửu cho Trần Chung Hạc!"),
                Give(LONG, "thieu_tuu", 1, "Bạn đã dâng Nhập Bang tửu cho Bang chủ Long Tại Thiên!"),
            }),
            // faction_main_tm.lua (biến 1005): Đường Thiên Tiếu → Tổng quản Dược phòng Đường Xuân đòi 5 Răng sói xám → Đường Vân chỉ cách dùng Hóa Cốt
            // Phấn, đào bẫy dưới chân núi (196,187) → Đường Vân → Đường Môn Lão Lão. Lão Lão không có trong bảng NPC của client nên trả ở Đường
            // Thiên Tiếu [Đ]; tỉ lệ rơi răng sói không có trong kill.txt, đặt 30% [Đ]
            Q("nm_duongmon", "duongmon", DUONG_THIEN, null, "Nhập môn Đường Môn",
                "Muốn vào Đường Môn phải qua thử thách. Đi tìm Tổng quản Dược phòng Đường Xuân!",
                "Đào bẫy, dùng độc đều đã thạo. Từ nay ngươi là người Đường Môn, có thể bái sư học nghệ!", new List<QuestStep>
            {
                Talk(DUONG_XUAN, "Đường Xuân: dược phòng đang thiếu răng sói, ngươi đi lấy 5 Răng sói xám về đây."),
                Collect("jx305", "jxm_331", "Răng sói xám", 5, 0.3, "Đã có 5 Răng sói xám. Mang về cho Đường Xuân."),
                Talk(DUONG_XUAN, "Đường Xuân: tốt lắm. Đi tìm Đường Vân hỏi cách dùng Hóa Cốt Phấn!"),
                Talk(DUONG_VAN, "Đường Vân: đây là Hóa Cốt Phấn. Đến chân núi đào một cái bẫy rồi rắc phấn vào!"),
                Look("jx305", "Bẫy dưới chân núi", 1, "jxm_331", "Bạn đã đào một cái bẫy! Quay về phục mệnh Đường Vân."),
                Talk(DUONG_VAN, "Đường Vân: làm khá lắm. Về gặp Đường Thiên Tiếu phục mệnh."),
            }),
            // faction_main_wp.lua: Thủ tọa Quỷ Sư Câu Sách → Phương Viên Quỷ Sư → Vưu Dung Quỷ Sư (nộp 100 đồng) → Tây Đồ Quỷ Sư → Câu Sách → Bạch Doanh
            // Doanh. Vưu Dung không có trong bảng NPC của client nên bỏ bước đó [Đ]
            Q("nm_ngudoc", "ngudoc", CAU_SACH, BACH, "Nhập môn Ngũ Độc",
                "Muốn vào Ngũ Độc giáo, trước hết qua phòng bên cạnh tìm Phương Viên Quỷ Sư.",
                "Các vị Quỷ Sư đều đã gật đầu. Từ nay ngươi là người Ngũ Độc giáo, có thể bái sư học nghệ!", new List<QuestStep>
            {
                Talk(PHUONG_VIEN, "Phương Viên Quỷ Sư: ngươi đi tìm Tây Đồ Quỷ Sư."),
                Talk(TAY_DO, "Tây Đồ Quỷ Sư: được rồi, về báo với Thủ tọa Quỷ Sư Câu Sách."),
                Talk(CAU_SACH, "Câu Sách: đến tìm Bạch Doanh Doanh xin gia nhập Ngũ Độc giáo."),
            }),
            // faction_main_ym.lua (biến 1032): Mộc Quế Anh → Triệu Phổ ở Biện Kinh → Cấm quân ở cổng Hoàng cung → Triệu Phổ → Mộc Quế Anh (làm 5 cuộn
            // băng bằng kỹ năng sống, game chưa có món này nên bỏ [Đ]) → Xa Thái Quân
            Q("nm_duonggia", "duonggia", MQA, XA, "Nhập môn Dương Môn",
                "Muốn vào Dương Môn, ngươi đi Biện Kinh tìm Triệu Phổ.",
                "Dương Môn trung liệt, đời đời giữ nước. Từ nay ngươi là người Dương Môn, có thể bái sư học nghệ!", new List<QuestStep>
            {
                Talk(TRIEU_PHO, "Triệu Phổ bảo bạn đến cổng Hoàng cung tìm Cấm quân."),
                Talk(CAM_QUAN, "Cấm quân bảo bạn đi tìm Triệu Phổ."),
                Talk(TRIEU_PHO, "Triệu Phổ bảo bạn đi tìm Mộc Quế Anh."),
                Talk(MQA, "Mộc Quế Anh: bây giờ có thể gặp Xa Thái Quân."),
            }),
        };

        /// <summary>NPC dựng thêm: tên Việt theo lời thoại server, model theo Jx2Npcs.NPC_BY_NAME của tên Hán</summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = HUYEN_MINH, Name = "Huyền Minh", Role = null, Map = "jx204", X = 179.5, Y = 187.5, Look = new Look { Body = "human", Model = "jx2:passby_024_024c_024c:60", Scale = 1 } }, // 玄明
            new NpcDef { Id = HOA_CONG, Name = "Hỏa Công Đầu", Role = null, Map = "jx204", X = 175.5, Y = 264.5, Look = new Look { Body = "human", Model = "jx2:passby_024_024d_024d:60", Scale = 1 } }, // 伙工头
            new NpcDef { Id = HUONG_KHACH, Name = "Hương Khách", Role = null, Map = "jx204", X = 250.5, Y = 265.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011e:60", Scale = 0.92 } }, // 拜山香客
            new NpcDef { Id = TRUONG_NGO, Name = "Trương Ngọ Dương", Role = null, Map = "jx312", X = 265.5, Y = 153.5, Look = new Look { Body = "human", Model = "jx2:passby_031_031d_031d:60", Scale = 1 } }, // 张午阳
            new NpcDef { Id = CHAN_NHU, Name = "Chân Như Sư Thái", Role = null, Map = "jx303", X = 146.5, Y = 185.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_027_027a_027a:60", Scale = 1 } }, // 真如师太
            new NpcDef { Id = VUU_TRI_VI, Name = "Vưu Tri Vị", Role = null, Map = "jx209", X = 123.5, Y = 142.5, Look = new Look { Body = "human", Model = "jx2:passby_001_001_001b:60", Scale = 1 } }, // 尤知味
            new NpcDef { Id = TRAN_CHUNG, Name = "Trần Chung Hạc", Role = null, Map = "jx209", X = 101.5, Y = 138.5, Look = new Look { Body = "human", Model = "jx2:passby_029_029c_029c:60", Scale = 1 } }, // 陈钟鹤
            new NpcDef { Id = DUONG_VAN, Name = "Đường Vân", Role = null, Map = "jx305", X = 100.5, Y = 125.5, Look = new Look { Body = "human", Model = "jx2:passby_085_085_085a:60", Scale = 1 } }, // 唐云
            new NpcDef { Id = CAU_SACH, Name = "Câu Sách", Role = null, Map = "jx407", X = 123.5, Y = 145.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 勾册
            new NpcDef { Id = PHUONG_VIEN, Name = "Phương Viên", Role = null, Map = "jx407", X = 123.5, Y = 161.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 方猿
            new NpcDef { Id = TAY_DO, Name = "Tây Đồ", Role = null, Map = "jx407", X = 173.5, Y = 175.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 西图
        };
    }
}
