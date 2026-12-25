// Chuỗi nhiệm vụ Hỏa Phụng (gtask 258 tới 270) và Vạn Linh Đài (map 8011) theo server JX2 (research/van-linh-dai/vld_rules.md;
// docs/thiet-ke/hoa-phung.md). Hỏa Phụng Tử ở Tuyền Châu giao gần hết chuỗi; Đệ Tử Côn Lôn ở Thiên sư bí cảnh giao bước 263, 264; Yêu Hồ ở Côn Lôn
// nhận Tứ Linh Châu ở bước cuối, và cho vào Vạn Linh Đài (1 Thiên Kiêu Lệnh mỗi người trong đội). Xong chuỗi thì ở Vạn Linh Đài nâng vũ khí Hỏa
// Phụng (công thức 39, 40) và gọi boss Hoang Hỏa Lưu Kim (Chân thân) bằng món Hoang Hỏa Lưu Kim, mỗi tuần một lần, được Hoang Hỏa Chi Tâm.
// Tọa độ, mẫu ở HoaPhungGen.cs; luật chạy ở Sim/Game.HoaPhung.cs.
namespace LacKiem.Data
{
    /// <summary>Một bước của chuỗi (một gtask): người giao, người nhận trả, việc phải làm, lời thoại, thưởng</summary>
    public sealed class HpStep
    {
        public int Id;
        public string Name;
        /// <summary>Vai NPC giao và nhận trả (HoaPhung.R_*)</summary>
        public string Giver, To;
        /// <summary>
        /// Việc: "kill" hạ Need con Mob (và Need2 con Mob2); "item" có Need món Item (rơi từ quái Src với tỉ lệ Rate khi đang làm bước, tới khi đủ);
        /// "talk" tới gặp người nhận; "nang" nâng vũ khí Hỏa Phụng cấp 1 lên cấp 2 ở Hỏa Long Đỉnh; "chien" hạ Need người phe địch ở chiến trường;
        /// "tnt" hạ Hoang Hỏa Lưu Kim ở ải 5 Thái Nhất Tháp bản Anh Hùng; "chau" có đủ bốn Linh Châu
        /// </summary>
        public string Kind;
        public string Mob, Mob2, Item, Src;
        public double Need, Need2, Rate = 1;
        /// <summary>Món nộp được trả lại khi trả việc (259, 261: giữ để nâng ở Hỏa Long Đỉnh)</summary>
        public bool Back;
        /// <summary>Kinh nghiệm JX2 khi trả; vàng phải nộp khi trả; Thiên Kiêu Lệnh để bỏ qua việc (0 là không bỏ qua được)</summary>
        public double Xp, Gold, Skip;
        /// <summary>Lời khi nhận, khi trả (gtask_dialog.txt): dòng "Ta: …" là lời người chơi, còn lại là lời NPC; {sex} là cách gọi người chơi</summary>
        public string[] Get, Done;
        /// <summary>Dòng ngắn cho bảng theo dõi</summary>
        public string Hint;
    }

    public static class HoaPhung
    {
        /* ---------- NPC ---------- */
        /// <summary>Vai: Hỏa Phụng Tử Tuyền Châu (jx100_hpt), Đệ Tử Côn Lôn (329, 328, 512), Hỏa Long Đỉnh (329), Yêu Hồ (509), Hỏa Phụng Tử Vạn Linh Đài</summary>
        public const string R_HPT = "hoaphungtu", R_DTCL = "detuconlon", R_HLD = "hoalongdinh", R_YH = "yeuho", R_VLD = "hoaphungvld";
        public const string HPT = "jx100_hpt", DTCL = "jx329_dtcl", HLD = "jx329_hld", YH = "jx509_yeuho", VLD_HPT = "jx8011_hpt";
        /// <summary>Vai NPC đứng ngoài thành như server (hang Thiên sư bí cảnh, Quỷ Môn Hồi Lang, Cổ Dương động 2, Vạn Linh Đài)</summary>
        public static bool Wild(string role) => role == R_DTCL || role == R_HLD || role == R_VLD;

        /* ---------- Món (quest.txt dòng 1558 tới 1568; xếp chồng 1000, không giao dịch) ---------- */
        public const string HTT = "han_tinh_thiet", TMTT = "thien_ma_ta_tinh", HUYET_HON = "huyet_hon", HDT = "hoa_diem_thach", MKTP = "ma_kiem_tinh_phach",
            HHCT = "hoang_hoa_chi_tam";
        /// <summary>Phong, Hỏa, Lôi, Điện Linh Châu và boss thế giới rơi ra (gtask_tsdl.txt dòng 43 tới 46)</summary>
        public static readonly string[] CHAU = { "phong_linh_chau", "hoa_linh_chau", "loi_linh_chau", "dien_linh_chau" };
        public static readonly string[] CHAU_BOSS = { "wb_hl", "wb_clbz", "wb_tj", "wb_mw" };

        /* ---------- Nhận chuỗi (gtask_condition.txt dòng 277, 296, 298) ---------- */
        /// <summary>Cấp 90 trùng sinh 7 (so trùng sinh × 100 + cấp), công trạng 800.000, mang theo 1 Hoang Hỏa Lưu Kim (chỉ kiểm, không xóa)</summary>
        public const double LVL = 90, REBIRTH = 7, MERIT = 800000;

        /* ---------- Trạng thái lưu ở c.Mats ---------- */
        /// <summary>Bước đang làm (0 là không), bước cuối đã trả (0 là chưa trả bước nào), bộ đếm việc, cờ việc đạt</summary>
        public const string K_HELD = "hp_nv", K_DONE = "hp_xong", K_N = "hp_n", K_N2 = "hp_n2", K_MET = "hp_dat";
        public const int FIRST = 258, LAST = 270;
        public static bool Finished(double done) => done >= LAST;

        /* ---------- Đông Trấn mộ Tướng quân (autoexec.lua dòng 1349 tới 1352) ---------- */
        public const string DTMTQ_NAME = "Đông Trấn mộ Tướng quân", K_DTMTQ_AT = "hp_dtmtq_t";
        /// <summary>Cấp 90 (mẫu Trấn mộ lãnh quân, id quái "hp_1440"), hồi sinh 30 phút (cột hồi sinh 32.400 khung của mẫu)</summary>
        public const double DTMTQ_LVL = 90, DTMTQ_RESPAWN = 1800;

        /* ---------- Vạn Linh Đài ---------- */
        /// <summary>Vào: đội trưởng nộp 1 Thiên Kiêu Lệnh cho mỗi người trong đội (tính cả đồng đội; npc_enter_wanlingtai.lua dòng 44 tới 53)</summary>
        public const double VLD_TKL = 1;
        /// <summary>Boss Hoang Hỏa Lưu Kim (Chân thân): mẫu TYT_HHHLJ, ±5 ô thế giới quanh người gọi, sống 5 phút; mỗi tuần một con chết cho người gọi</summary>
        public const string BOSS_KEY = "TYT_HHHLJ", BOSS_NAME = "Hoang Hỏa Lưu Kim (Chân thân)", K_WEEK = "hp_tuan", K_WEEK_N = "hp_tuan_n";
        public const double BOSS_LVL = 80, BOSS_LIFE = 300, BOSS_OFF = 5.0 / 3, BOSS_WEEKLY = 1, BOSS_HHCT = 1;

        public static readonly HpStep[] STEPS =
        {
            new HpStep { Id = 258, Name = "Tiêu diệt Đạo Mộ Nhân", Giver = R_HPT, To = R_HPT, Kind = "kill", Mob = "jxm_1424", Need = 100, Xp = 1000000,
                Hint = "Hạ Kẻ đào mộ ở Tần Lăng",
                Get = new[] { "Ta: Bái kiến Hỏa phu nhân, ta đã lấy được Hoang Hỏa Lưu Kim rồi, nhờ Hỏa phu nhân hãy giúp ta nâng cấp vũ khí Hỏa Phụng.",
                    "{Sex} quả nhiên thân thủ bất phàm. Hoang Hỏa Lưu Kim này có linh tính, chỉ đi theo đại hiệp có quân hàm Tướng Quân hoặc Nguyên Soái, nó sẽ giúp đại hiệp một tay.",
                    "Ta: Đa tạ Hỏa phu nhân nhắc nhở. Bây giờ có thể chế tạo trang bị chưa?",
                    "Đâu có dễ dàng như thế, còn cần phải thu thập thêm nguyên liệu khác. Ngươi hãy vào Tần Lăng đánh bại Đạo Mộ Nhân, tìm cách thăm dò tung tích của Hàn Tinh Thiết." },
                Done = new[] { "{Sex} quay về rồi à, biết được tung tích của Hàn Tinh Thiết chưa?" } },
            new HpStep { Id = 259, Name = "Thu thập Hàn Tinh Thiết", Giver = R_HPT, To = R_HPT, Kind = "item", Item = HTT, Src = "ls_2015", Need = 6, Back = true, Xp = 2000000,
                Hint = "Đoạt Hàn Tinh Thiết của Lâm Xung ở Lương Sơn",
                Get = new[] { "Ta: Biết rồi, Hàn Tinh Thiết đã bị Lâm Xung ở Lương Sơn cướp đi.",
                    "Ta cũng biết mọi người đều thèm muốn bảo vật. {Sex} nếu muốn chế tạo vũ khí thì hãy lên Lương Sơn tìm Lâm Xung, đoạt về 6 Hàn Tinh Thiết.",
                    "Ta: Được, ta nhất định sẽ lấy về." },
                Done = new[] { "Ta: Hỏa phu nhân, ta đã lấy được Hàn Tinh Thiết rồi." } },
            new HpStep { Id = 260, Name = "Tiêu diệt Đông Trấn Mộ Tướng Quân", Giver = R_HPT, To = R_HPT, Kind = "kill", Mob = "hp_1440", Need = 1, Xp = 3000000,
                Hint = "Hạ Đông Trấn mộ Tướng quân ở Hoàng Lăng mộ thất tầng 2",
                Get = new[] { "Quá tốt rồi, nhưng chưa hết đâu, ngươi còn phải lấy thêm Thiên Ma Tà Tinh. Tương truyền Thiên Ma Tà Tinh ở trong tay Đông Trấn Mộ Tướng Quân tại Hoàng Lăng Mộ Thất 2. {Sex} đồng ý tiếp tục khiêu chiến không?",
                    "Ta: Đồng ý, chế tạo vũ khí cao cấp luôn là ước mơ của ta, ta nhất định sẽ không từ bỏ.", "Rất tốt, ta sẽ đợi tin tốt của ngươi." },
                Done = new[] { "Ta: Hỏa phu nhân, ta quay về rồi." } },
            new HpStep { Id = 261, Name = "Đoạt Thiên Ma Tà Tinh", Giver = R_HPT, To = R_HPT, Kind = "item", Item = TMTT, Src = "dhc_2841", Need = 6, Rate = 0.4, Back = true, Xp = 4000000,
                Hint = "Đoạt Thiên Ma Tà Tinh của Cung Chủ Địa Huyền Cung",
                Get = new[] { "Lấy được Thiên Ma Tà Tinh không?", "Ta: Không, Thiên Ma Tà Tinh đã bị Địa Huyền Cung Chủ đoạt mất rồi.",
                    "Thì ra là vậy. Địa Huyền Cung Chủ võ công cao cường, {sex} phải cẩn thận đấy.", "Ta: Được, ta sẽ tùy cơ ứng biến." },
                Done = new[] { "Ta: Hỏa phu nhân, Thiên Ma Tà Tinh đã ở trong tay." } },
            new HpStep { Id = 262, Name = "Tìm Đệ Tử Côn Lôn", Giver = R_HPT, To = R_DTCL, Kind = "talk", Xp = 5000000,
                Hint = "Tìm Đệ Tử Côn Lôn ở Thiên sư bí cảnh",
                Get = new[] { "Quá tốt rồi, ta còn cần thêm Hỏa Diệm Thạch để nhóm Hỏa Long Đỉnh chế tạo vũ khí. Hỏa Diệm Thạch do Đệ Tử Côn Lôn bảo quản, ngươi hãy vào Thiên Sư Bí Cảnh tìm xem.",
                    "Ta: Được, ta sẽ đi ngay." },
                Done = new[] { "Ta: Bái kiến đại ca." } },
            new HpStep { Id = 263, Name = "Thu thập Huyết Hồn", Giver = R_DTCL, To = R_DTCL, Kind = "item", Item = HUYET_HON, Src = "jxm_203", Need = 100, Rate = 0.25, Gold = 1000, Xp = 6000000,
                Hint = "Thu Huyết Hồn của Huyết Cô Lâu ở Thiên sư bí cảnh, mang 1.000 vàng",
                Get = new[] { "Chắc hẳn {sex} đã nghe nói về Hỏa Diệm Thạch?",
                    "Ta: Đại ca quả nhiên liệu việc như thần, tại hạ đang có ý mượn Hỏa Diệm Thạch để dùng, không biết như thế có được không?",
                    "Ha ha, ngày nào cũng có nhiều người đến đây mượn, ta không cho ngươi mượn không đâu. Ta đang nghiên cứu một số thuốc, cần Huyết Hồn của Huyết Cô Lâu làm nguyên liệu. Ngươi hãy giúp ta vào Thiên Sư Bí Cảnh tiêu diệt Huyết Cô Lâu, thu thập 100 Huyết Hồn về đây. Đồng thời phải đưa cho ta 1.000 vàng, như thế ta mới cho ngươi mượn Hỏa Diệm Thạch.",
                    "Ta: Đa tạ đại ca, tại hạ nhất định sẽ mang Huyết Hồn về đây." },
                Done = new[] { "Ta: Đại ca, đây là Huyết Hồn và vàng của người." } },
            new HpStep { Id = 264, Name = "Thăng cấp vũ khí", Giver = R_DTCL, To = R_HPT, Kind = "nang", Xp = 7000000,
                Hint = "Nâng vũ khí Hỏa Phụng cấp 1 lên cấp 2 ở Hỏa Long Đỉnh",
                Get = new[] { "{Sex} quả nhiên lợi hại. Ngươi hãy mang Hỏa Diệm Thạch vào Thiên Sư Bí Cảnh, nộp cho Hỏa Long Đỉnh, rồi làm theo hướng dẫn của Hỏa Long Đỉnh.",
                    "Cho ngươi Hỏa Diệm Thạch, chúc ngươi thành công." },
                Done = new[] { "{Sex} quay về rồi à, thế nào? Nâng cấp vũ khí thành công không?" } },
            new HpStep { Id = 265, Name = "Huyết tế 1", Giver = R_HPT, To = R_HPT, Kind = "chien", Need = 40, Skip = 100, Xp = 8000000,
                Hint = "Hạ người phe địch ở chiến trường Nhạn Môn Quan",
                Get = new[] { "Ta: Đa tạ Hỏa phu nhân đã hướng dẫn, tại hạ đã nâng cấp vũ khí lên cấp 2 rồi.",
                    "{Sex} quả nhiên võ công cao cường. Ta muốn xem thử vũ khí mới luyện thành của ngươi lợi hại thế nào. Bây giờ ngươi hãy vào Tống Liêu chiến trường chính tiêu diệt 1 Tướng quân và 40 người chơi phe địch.",
                    "Ta: Được, ta sẽ đi ngay." },
                Done = new[] { "Ta: Hỏa phu nhân, ta đã trở về rồi, sức mạnh của vũ khí này thật mạnh mẽ." } },
            new HpStep { Id = 266, Name = "Tu luyện linh khí", Giver = R_HPT, To = R_HPT, Kind = "kill", Mob = "jxm_343", Need = 100, Mob2 = "jxm_339", Need2 = 100, Xp = 9000000,
                Hint = "Hạ Cầm Tiên Tử (Vương Mẫu động 2), Kiếm tiên Tử (Vương Mẫu động 3)",
                Get = new[] { "Để ta xem thử. Lực tấn công của vũ khí này đúng là rất mạnh, nhưng vẫn thiếu linh khí, nếu bổ sung thêm linh khí sẽ càng mạnh hơn nữa. Ngươi hãy vào Vương Mẫu Động 2 tiêu diệt 100 Cầm Tiên Tử, vào Vương Mẫu Động 3 tiêu diệt 100 Kiếm Tiên Tử, tu luyện linh khí của vũ khí.",
                    "Ta: Đa tạ Hỏa phu nhân đã chỉ bảo." },
                Done = new[] { "Ta: Hỏa phu nhân, ta quay về rồi." } },
            new HpStep { Id = 267, Name = "Thu thập Ma Kiếm Tinh Phách", Giver = R_HPT, To = R_HPT, Kind = "item", Item = MKTP, Src = "vkt_2527", Need = 6, Rate = 0.4, Xp = 10000000,
                Hint = "Thu Ma Kiếm Tinh Phách của Ma Kiếm Nô ở Vạn Kiếm Trũng",
                Get = new[] { "Được rồi. Vũ khí đã tràn đầy linh khí, bây giờ có thể nâng lên cấp cao hơn rồi.", "Ta: Thì ra là vậy, vũ khí của ta còn có thể nâng lên 1 cấp nữa sao?",
                    "Đúng vậy. Bây giờ ngươi hãy vào Vạn Kiếm Trũng đánh bại Ma Kiếm Nô, từ trên người nó thu thập 6 Ma Kiếm Tinh Phách.", "Ta: Quá tốt rồi, ta nhất định sẽ lấy được Ma Kiếm Tinh Phách." },
                Done = new[] { "Ta: Hỏa phu nhân, ta lấy được Ma Kiếm Tinh Phách rồi." } },
            new HpStep { Id = 268, Name = "Tiêu diệt Hoang Hỏa Lưu Kim", Giver = R_HPT, To = R_HPT, Kind = "tnt", Xp = 11000000,
                Hint = "Hạ Hoang Hỏa Lưu Kim ở ải 5 Thái Nhất Tháp bản Anh Hùng",
                Get = new[] { "Rất tốt, ta đã giúp ngươi truyền Ma Kiếm Tinh Phách vào trong vũ khí. Tiếp theo ngươi hãy đi Thái Nhất Tháp anh hùng, tiêu diệt Boss Hoang Hỏa Lưu Kim, xem thử uy lực của vũ khí.",
                    "Ta: Được, tại hạ đi ngay." },
                Done = new[] { "Ta: Hỏa phu nhân, vũ khí đã được truyền Ma Kiếm Tinh Phách vào quả nhiên là phi thường." } },
            new HpStep { Id = 269, Name = "Huyết tế 2", Giver = R_HPT, To = R_HPT, Kind = "chien", Need = 100, Skip = 250, Xp = 12000000,
                Hint = "Hạ người phe địch ở chiến trường Nhạn Môn Quan",
                Get = new[] { "Quá tốt rồi, vậy ngươi hãy tiếp tục vào Tống Liêu chiến trường chính để tu luyện linh khí của vũ khí. Lần này ngươi phải tiêu diệt 1 Nguyên soái và 100 thành viên phe địch.",
                    "Ta: Thôi được, tại hạ xuất phát đây." },
                Done = new[] { "Ta: Hỏa phu nhân, ta về rồi. Vũ khí này mạnh quá, tiêu diệt 100 kẻ thù là việc dễ quá." } },
            new HpStep { Id = 270, Name = "Thu thập Tứ Linh Châu", Giver = R_HPT, To = R_YH, Kind = "chau", Need = 1, Xp = 13000000,
                Hint = "Thu Tứ Linh Châu của bốn boss thế giới, giao cho Yêu Hồ ở Côn Lôn",
                Get = new[] { "Đương nhiên rồi. Nếu ngươi muốn tu luyện vũ khí tốt hơn thì hãy đi khiêu chiến tứ đại Boss Hoàng Kim, họ là Đào Hoa Đảo Chủ Hoàng Long, Tây Vực Thương Lang Bá Vương, Ngọc Sơn Chi Linh Thiên Cửu, U Trạch Chi Ảnh Minh Võ. Từ trên người họ thu thập Tứ Linh Châu: Phong, Hỏa, Lôi, Điện.",
                    "Sau đó mang Tứ Linh Châu giao cho Yêu Hồ, là có thể vào Vạn Linh Đài. Ta sẽ đợi ngươi ở đó để hướng dẫn cách nâng cấp vũ khí Hỏa Phụng cấp 2.",
                    "Ta: Đa tạ Hỏa phu nhân, xem ra không đơn giản nhưng ta nhất định sẽ lấy được Tứ Linh Châu." },
                Done = new[] { "Ta: Yêu Hồ, ta đã giao Tứ Linh Châu cho ngươi rồi, bây giờ ta có thể vào Vạn Linh Đài không?",
                    "Đa tạ, Tứ Linh Châu mà ta thích nhất đây rồi. Chúc mừng ngươi đã vượt qua chuỗi khiêu chiến. Sau này muốn vào Vạn Linh Đài chỉ cần nộp Thiên Kiêu Lệnh cho ta là được, chúc ngươi nâng cấp vũ khí thành công.",
                    "Ta: Đa tạ, hôm nay đúng là ngày tốt, cuối cùng ta cũng có thể chế tạo vũ khí mạnh mẽ hơn rồi." } },
        };
        public static HpStep Step(double id) { foreach (var s in STEPS) if (s.Id == id) return s; return null; }

        /* ---------- Lời NPC (npc_enter_wanlingtai.lua, npc_update_huofeng_lv2.lua, npc_update_huofeng_lv3.lua) ---------- */
        public const string SAY_YH = "Muốn vào Vạn Linh Đài thì phải hoàn thành nhiệm vụ sử thi vũ khí Hỏa Phụng. Vào rồi thì người cầm Hoang Hỏa Lưu Kim có thể gọi Hoang Hỏa Lưu Kim (Chân thân) ra quyết đấu.";
        public const string SAY_HLD = "Phải đang mặc vũ khí Hỏa Phụng cấp 1 từ +7 trở lên, mang Hỏa Diệm Thạch, nộp 6 Hàn Tinh Thiết, 6 Thiên Ma Tà Tinh, 10 Thiên Cang Lệnh, 20 Thiên Môn Kim Lệnh mới nhóm được lửa nâng vũ khí.";
        public const string SAY_VLD = "Vạn Linh Đài là nơi Hoang Hỏa Lưu Kim ẩn thân. Hoang Hỏa Chi Tâm lấy được khi hạ Hoang Hỏa Lưu Kim (Chân thân), mỗi tuần một lần; Hoang Hỏa Lưu Kim có ở ải 5 Thái Nhất Tháp.";
        /// <summary>Cách gọi người chơi thay cho &lt;sex&gt; của lời thoại server</summary>
        public static string Sex(bool female, bool cap) => cap ? (female ? "Nữ hiệp" : "Đại hiệp") : (female ? "nữ hiệp" : "đại hiệp");
    }
}
