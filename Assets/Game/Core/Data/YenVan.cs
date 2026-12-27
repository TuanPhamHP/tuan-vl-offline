// Kiếm Đãng Yến Vân (剑荡燕云) theo script server JX2 script/missions/jiandangyanyun/ (docs/thiet-ke/kiem-dang-yen-van.md; chủ dự án chọn làm
// 25/12/2026). Phó bản đội 4 tới 8 người, từ 4 lưu phái, 5 lượt mỗi ngày; năm ải trên một map (mẫu 8013 Trụy Long Sơn), mỗi ải chuẩn bị
// 5 phút, đánh 5 phút, thua thì đánh lại; qua ải thì kinh nghiệm, danh vọng Chiết Xung Xã, lật bài. Tọa độ và chỉ số mẫu NPC ở YenVanGen.cs
// (tệp sinh); luật chạy ở Sim/Game.YenVan.cs trên khung phó bản chung (Sim/Game.Dungeon.cs).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class YenVan
    {
        /// <summary>Id phó bản trong DungeonState, tên hiển thị</summary>
        public const string ID = "yenvan", NAME = "Kiếm Đãng Yến Vân";
        /// <summary>Độ khó (head.lua eDifType): 1 Thường, 2 Anh Hùng; Sao chép (mv_03) là cờ riêng của bản Thường</summary>
        public const int NORMAL = 1, HERO = 2;
        public static string ModeName(int mode, bool copy = false) => copy ? "Sao chép" : mode == HERO ? "Anh Hùng" : "Thường";

        /* ---------- Vào phó bản (head.lua tOptions, jdyyfunctions.lua JDYY_EnterCondCheck) ---------- */
        /// <summary>Mỗi người 5 lượt mỗi ngày, tính chung Thường, Anh Hùng, Sao chép (task 3465, xóa mỗi ngày; chủ dự án chốt)</summary>
        public const int DAY_MAX = 5;
        /// <summary>Đội 4 tới 8 người, từ 4 lưu phái (nhánh) khác nhau; ai cũng đã vào lưu phái (chủ dự án chốt, tính cả đồng đội bot)</summary>
        public const int PARTY_MIN = 4, PARTY_MAX = 8, ROUTE_MIN = 4;
        /// <summary>
        /// Cấp vào: bản Thường từ cấp 95, Anh Hùng từ cấp 100, không đòi chuyển sinh hay trùng sinh, như bản Trung lúc ra mắt 2013 (chủ dự án
        /// chốt 25/12/2026; server VN đòi Chuyển Sinh 7 cấp 90, game chưa có đường tới mức đó); mọi người trong đội, kể cả đồng đội bot
        /// </summary>
        public const double NORMAL_LVL = 95, HERO_LVL = 100;
        public static double LvlOf(int mode) => mode == HERO ? HERO_LVL : NORMAL_LVL;
        /// <summary>Vai của Yến Vân Hoa Thánh Lạc Phi (NpcDef.Role) và id NPC ở Thành Đô</summary>
        public const string ROLE = "yenvan", NPC_ID = "jx300_yenvan";
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) và số lượt đã vào trong ngày đó</summary>
        public const string K_DAY = "yv_ngay", K_N = "yv_luot";

        /* ---------- Nhịp (head.lua tPhaseDriver, stage/*.lua) ---------- */
        /// <summary>Chuẩn bị tối đa 5 phút (đội trưởng bấm Mở ải), chiến đấu tối đa 5 phút, cả phó bản tối đa 60 phút</summary>
        public const double PREP = 300, FIGHT = 300, MISSION = 3600;
        /// <summary>Thời gian lật bài sau mỗi ải: 15 giây, ải cuối 5 phút (thanh giờ của script)</summary>
        public const double FLIP_T = 15, FLIP_T_LAST = 300;
        /// <summary>Quay lại trận từ khu chết tốn 2 Thiên Kiêu Lệnh (jjg_npc.lua JJG_Back2Fight); mở Sao chép tốn 10 lệnh (tstage01.lua)</summary>
        public const double BACK_COST = 2, COPY_COST = 10;
        /// <summary>Số ải đánh boss (Sao chép là ải 6, nhảy thẳng từ bước chuẩn bị ải 1)</summary>
        public const int LAST = 5, COPY_STAGE = 6;
        /// <summary>Tên ải (mission.lua), chỉ số 1 tới 6</summary>
        public static readonly string[] STAGE_NAME = { "", "Nghiệp Hỏa Phần Thiên", "Xuất Thần Nhập Quỷ", "Thiên Thủ", "Thiên Vũ", "Hồng Liên Thất Sát", "Hình thức Sao chép" };

        /// <summary>
        /// Hệ số sinh lực của boss và quái gọi trong phó bản: chủ dự án chốt giữ đúng máu server (1) cho cả bản Thường và Anh Hùng; phó bản là
        /// nội dung cho nhân vật có đồ tốt, Kim Xà, Văn Sức, Thương Hải Châu mạnh (đội người chơi + 7 bot cấp 95 tới 100 đồ trung bình chưa qua,
        /// docs/thiet-ke/kiem-dang-yen-van.md mục 9). Để static cho công cụ đo đổi được
        /// </summary>
        public static double HP_K = 1;
        /// <summary>Đứng trong chừng này ô mới nói chuyện được với NPC dẫn đường, Thanh Thanh Cô Nương; khu chết là vòng chừng này ô quanh chỗ hồi sinh</summary>
        public const double NEAR = 4, DEATH_R = 8;

        /* ---------- Lạc Phi ở Thành Đô (luofei_npc.lua) ---------- */
        /// <summary>Lời chào và điều kiện của Lạc Phi (lời chào của server; điều kiện theo luật của game, chủ dự án chốt 25/12/2026)</summary>
        public const string NPC_SAY = "Lên Trụy Long Sơn cùng Thiên Âm Giáo quyết chiến sinh tử! Phần sinh nhờ các vị, phần tử để bên kia lo.";
        public const string COND_SAY = "Phải tổ đội vào, đội 4 tới 8 người, trong đội phải có 4 lưu phái trở lên, ai cũng đã vào lưu phái. Bản Thường cần cấp 95, bản Anh Hùng cần cấp 100, mọi người trong đội đều phải đủ. Đội có 5, 6, 7 lưu phái thì kinh nghiệm gấp 1,2, 1,4, 1,6 lần, đủ 8 lưu phái thì gấp đôi. Mỗi người mỗi ngày vào được 5 lần, tính chung bản Thường, Anh Hùng và hình thức Sao chép.";
        /// <summary>Yến Vân Hoa Thánh Lạc Phi ở Thành Đô (global/autoexec.lua AddJDYYNpc), ghép vào World.NPCS như NPC Văn Sức; model 洛飞 của client</summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC_ID, Name = "Yến Vân Hoa Thánh Lạc Phi", Role = ROLE, Map = YenVanGen.TOWN, X = YenVanGen.LAC_PHI[0], Y = YenVanGen.LAC_PHI[1], Look = new Look { Body = "human", Female = true, Model = "jx2:passby_430_430_430_430:60", Scale = 1 }, Hint = NAME },
        };

        /* ---------- NPC (head.lua tNpcs, tNpcs_NORMAL, tNpcs_CHEAT) ---------- */
        /// <summary>Khóa nhân vật của tNpcPos (YenVanGen.NPC) → tên hiển thị</summary>
        public static readonly Dictionary<string, string> NPC = new Dictionary<string, string>
        {
            ["jjg"] = "Thanh Thanh Cô Nương", ["qy"] = "Thanh Diên", ["smr"] = "Người thần bí", ["zr"] = "Hỏa Thần Chúc Dung",
            ["hsy"] = "Hộ Tống Hắc Dầu Thiên Âm Giáo", ["tny"] = "Đường Lộng Nguyệt", ["yy"] = "Thuấn Thần Dạ Oanh", ["lwq"] = "Lạc Hà Tiên Tử Lăng Uyển Thu",
            ["syy"] = "Niết Bàn Tôn Giả Tô Y Y", ["shx"] = "Tô Tuệ Nhàn", ["fj"] = "Phương Thắng", ["smmf"] = "Tư Mã Minh Phong", ["tbh"] = "Thác Bạt Hoằng",
            ["sl"] = "Vô Lượng Minh Vương Sa La", ["lf"] = "Hoa Thánh Lạc Phi", ["hy"] = "Hồng Ấn Giáo Chủ",
        };
        /// <summary>NPC dẫn đường của từng ải (đội trưởng nói chuyện để mở ải), chỉ số 1 tới 6</summary>
        public static readonly string[] GUIDE = { "", "qy", "tny", "lwq", "smmf", "lf", "lf" };
        /// <summary>Khóa nhân vật → mẫu npcs.txt (YenVanGen.MOBS) theo độ khó: Anh Hùng, Thường, Sao chép</summary>
        public static string MobKey(string npc, int mode, bool copy = false)
        {
            string hero = npc switch
            {
                "jjg" => "Thanh Thanh Cô Nương", "qy" => "Thanh Diên", "smr" => "Yến Vân Hoàn Nhan A Cốt Đả", "zr" => "Hỏa Thần Chúc Dung", "hsy" => "Hộ Tống Hắc Dầu Thiên Âm Giáo",
                "tny" => "Yến Vân Đường Lộng Nguyệt", "yy" => "Thuấn Thần Dạ Oanh", "lwq" => "Lạc Hà Tiên Tử Lăng Uyển Thu", "syy" => "Niết Bàn Tôn Giả Tô Y Y",
                "shx" => "Tô Tuệ Nhàn", "fj" => "Phương Thắng", "smmf" => "Tư Mã Minh Phong", "tbh" => "Thác Bạt Hoằng ", "sl" => "Vô Lượng Minh Vương Sa La",
                "lf" => "Hoa Thánh Lạc Phi", "hy" => "Hồng ấn Giáo Chủ", _ => null,
            };
            if (hero == null || mode == HERO) return hero;
            // Bản Thường, Sao chép: boss và quái gọi có mẫu riêng (tNpcs_NORMAL, tNpcs_CHEAT); NPC phe ta dùng chung mẫu
            string tail = copy ? "-Sao chép" : "-Thường", name = npc == "hy" ? "Hồng Ấn Giáo Chủ" : hero;
            return YenVanGen.MOBS.ContainsKey(name + tail) ? name + tail : hero;
        }
        /// <summary>Boss của từng ải (khóa nhân vật), chỉ số 1 tới 6; ải 3 đánh lần lượt Tô Tuệ Nhàn, Phương Thắng rồi Tô Y Y</summary>
        public static readonly string[][] BOSSES =
        {
            new string[0], new[] { "zr" }, new[] { "yy" }, new[] { "shx", "fj", "syy" }, new[] { "sl" }, new[] { "hy" }, new[] { "zr", "yy", "syy", "sl", "hy" },
        };

        /* ---------- Thưởng (head.lua tExp, jdyyfunctions.lua JDYY_GiveExpEtc) ---------- */
        /// <summary>Kinh nghiệm JX2 khi qua ải 1 tới 5 (chỉ số 1 tới 5) bản Thường, Anh Hùng; Sao chép một lần cho cả năm boss</summary>
        public static readonly double[] XP_NORMAL = { 0, 2000000, 2200000, 3000000, 3300000, 3600000 }, XP_HERO = { 0, 3000000, 3300000, 3900000, 4200000, 4500000 };
        public const double XP_COPY = 14100000;
        /// <summary>Hệ số kinh nghiệm theo số lưu phái trong đội (tMultiExp): 1 tới 4 lưu phái nhân 1, 5 nhân 1,2, 6 nhân 1,4, 7 nhân 1,6, 8 nhân 2</summary>
        public static double RouteK(int routes) => routes >= 8 ? 2 : routes == 7 ? 1.6 : routes == 6 ? 1.4 : routes == 5 ? 1.2 : 1;
        /// <summary>Kinh nghiệm JX2 quy sang thang game theo cùng phần trăm một cấp như boss thế giới (chủ dự án chốt; WorldBoss.Xp)</summary>
        public static double Xp(double jx2, double lvl, double rebirth) => WorldBoss.Xp(jx2, lvl, rebirth);

        /* ---------- Danh vọng Chiết Xung Xã (danh vọng 6 của server, AddPop(6, …)) ---------- */
        /// <summary>
        /// Danh vọng tách riêng khỏi c.Fame (chủ dự án chốt theo server), lưu ở c.Mats[K_FAME], không tăng SAVE_V. Lần đầu đọc thì chép từ c.Fame
        /// để người chơi cũ giữ mức tiệm đã mở (K_FAME_INIT đánh dấu đã chép)
        /// </summary>
        public const string K_FAME = "danh_vong_cxx", K_FAME_INIT = "danh_vong_cxx_chep";
        /// <summary>+4 mỗi ải boss qua được (Thường hay Anh Hùng), +10 khi xong Sao chép</summary>
        public const double FAME_STAGE = 4, FAME_COPY = 10;
        /// <summary>Mốc danh vọng và tên mức (luofei_npc.lua, tiệm 3079)</summary>
        public static readonly double[] FAME_TIER = { 0, 2000, 6000, 12000, 20000, 40000 };
        public static readonly string[] FAME_NAME = { "Sơ xuất mao lư", "Bộc lộ tài năng", "Danh tiếng thước khởi", "Công danh lớn lao", "Cựu phụ thịnh danh", "Vạn người ngưỡng mộ" };
        public static string FameName(double v) { int k = 0; for (int i = 0; i < FAME_TIER.Length; i++) if (v >= FAME_TIER[i]) k = i; return FAME_NAME[k]; }

        /* ---------- Lật bài (docs/thiet-ke/kiem-dang-yen-van.md mục 5) ---------- */
        /// <summary>Số lá mỗi hàng của giao diện lật bài: 8 lá miễn phí (mã 0 tới 7), 8 lá trả phí (mã 8 tới 15) như MA_Mission_OpenUI của server</summary>
        public const int CARDS = 8;
        /// <summary>
        /// Mỗi ải qua được, mỗi người lật một lá miễn phí. Bản Thường không có trần (tối đa 5 lượt × 5 ải mỗi ngày); bản Anh Hùng mỗi boss mỗi
        /// người 10 lá mỗi ngày theo GMT+7 (Economy.DayOf), như hỏi đáp 52pk (chủ dự án chốt 25/12/2026, không theo tuần như chuyên đề xoyo)
        /// </summary>
        public const int HERO_FREE_DAY = 10;
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) của bộ đếm lá miễn phí Anh Hùng, số lá đã lật của boss ải i ("yv_la_anh_hung_&lt;i&gt;")</summary>
        public const string K_HERO_DAY = "yv_la_ngay", K_HERO_FLIP = "yv_la_anh_hung_";
        /// <summary>
        /// Món khác của lá miễn phí Anh Hùng YXJD_free1 (tên JX2, món game, số lượng, phần trăm; cộng ThuongHai.CARD_FREE_HERO đủ 100%). Món
        /// game chưa có (Id null) thì lá chỉ báo tên như lá Tàng Kiếm của phiên Thương Hải Châu; chốt ở vòng A12, A14
        /// </summary>
        public static readonly (string Name, string Id, double N, double Pct)[] CARD_FREE_HERO_GOODS =
        {
            ("Tu Chân Yếu Quyết", Jx2Books.K_TU_CHAN, 1, 4), ("Tứ Linh Quy Nguyên Đơn", KinhMach.TU_LINH, 1, 4), ("Bồi Nguyên Đơn", KinhMach.BOI_NGUYEN, 1, 4), ("Lưu Kim", VanSuc.LUU_KIM, 1, 0.1),
            ("Bạch Câu Hoàn", Economy.PILL, 1, 4), ("Thảo Phạt Lệnh", null, 1, 4), ("Huyền Thạch", null, 1, 4), ("Thiết Tinh Cấp 1", VanKiemTrungCards.TT1, 1, 5), ("Thiết Tinh Cấp 2", VanSuc.THIET_TINH_2, 1, 2),
            ("Thiết Tinh Cấp 3", VanKiemTrungCards.TT3, 1, 5.4), ("Huy chương anh hùng", VanSuc.HUAN_CHUONG, 1, 11), ("Huy chương anh hùng", VanSuc.HUAN_CHUONG, 2, 5), ("Thái Nhất Đồng Quyển", "thai_nhat_dong_quyen", 1, 8),
            ("Đồng Tế Chi Nguyện", "dong_te_chi_nguyen", 2, 2),
        };
        /// <summary>Lá trả phí Anh Hùng YXJD_IB1 giống JD_IB1 (ThuongHai.CARD_PAID_GOODS) trừ Túi Đá Quý cấp 3 thay bằng Đá quý cấp 4 (2,1,31001)</summary>
        public const string HERO_PAID_SWAP = "Đá quý cấp 4";
        static (string Name, string Id, double N, double Pct)[] paidHero;
        /// <summary>Bảng món khác của lá trả phí bản Anh Hùng (YXJD_IB1): JD_IB1 với dòng Túi Đá Quý Cấp 3 đổi thành Đá quý cấp 4 (2,1,31001, túi đá quý cấp 4 của Data/Gem.cs)</summary>
        public static (string Name, string Id, double N, double Pct)[] PaidGoodsHero()
        {
            if (paidHero != null) return paidHero;
            var r = ((string Name, string Id, double N, double Pct)[])ThuongHai.CARD_PAID_GOODS.Clone();
            for (int i = 0; i < r.Length; i++) if (r[i].Name == "Túi Đá Quý Cấp 3") r[i] = (HERO_PAID_SWAP, Gem.Pouch(4), 1, r[i].Pct);
            return paidHero = r;
        }

        /* ---------- Sao chép (vòng A15; tstage01.lua JumpToStage(6), tstage06.lua, head.lua tGodStates, JDYY_GivePrizeZuoBi) ---------- */
        /// <summary>Mỗi thành viên phải chừa chừng này ô túi mới mở được Sao chép (gf_Judge_Room_Weight(2, 100); 100 sức lực game không có)</summary>
        public const int COPY_BAG = 2;
        /// <summary>Chân Thiên Thần hạ phàm: 5 phút, sinh lực tăng tối đa 10 lần (state_life_max_percent_add 1000), bạo kích +10, sát thương bạo kích +50, phòng thủ bạo kích +10, giảm thương bạo kích +10 (điểm server, mỗi điểm 1%), miễn dịch</summary>
        public const string GOD_NAME = "Chân Thiên Thần hạ phàm";
        public const double GOD_T = 300, GOD_HP_K = 10, GOD_CRIT = 0.10, GOD_CRITD = 0.5, GOD_CRITDEF = 0.10, GOD_CRITDRES = 0.10;
        /// <summary>Bảo rương IB Kiếm Đãng Thường (2,1,31124, mở ra một lá JD_IB1) và Bảo rương Kiếm Đãng Thường (2,1,31130, một lá JD_free1), món ở Char.Mats; thẻ món nhập ở vòng A14</summary>
        public const string CHEST_IB = "bao_ruong_kd_ib", CHEST = "bao_ruong_kd";
        /// <summary>Qua Sao chép đội trưởng nhận 5 rương IB và 5 rương thường (thành viên 5 rương thường)</summary>
        public const double COPY_CHEST_IB = 5, COPY_CHEST = 5;
        /// <summary>Dòng công dụng của hai rương trên thẻ món</summary>
        public static string ChestLine(string id) => id == CHEST_IB ? "Dùng: mở ra một lần quay bảng lá trả phí Kiếm Đãng Yến Vân bản Thường (JD_IB1). Nhận khi qua hình thức Sao chép."
            : id == CHEST ? "Dùng: mở ra một lần quay bảng lá miễn phí Kiếm Đãng Yến Vân bản Thường (JD_free1), món ra khóa. Nhận khi qua hình thức Sao chép." : null;
    }
}
