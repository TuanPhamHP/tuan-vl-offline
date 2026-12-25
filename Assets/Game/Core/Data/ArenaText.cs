// Chữ hiển thị của Lôi đài tỉ thí, chép nguyên từ docs/thiet-ke/giao-dien/loi-dai.md (chủ dự án duyệt 20/12/2026). Chỗ {0}, {1} là số
// hoặc tên do code điền từ dữ liệu; không viết số cứng vào chữ.
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một đấu thủ máy: tên và biệt hiệu</summary>
    public class ArenaFighter
    {
        public string Name, Nick;
    }

    public static class ArenaText
    {
        public const string NPC_NAME = "Trình Bất Thiên", NPC_TITLE = "Lôi Đài Chủ", MENU = "Lôi Đài", PANEL = "Lôi Đài Tỉ Thí";
        public const string NPC_LORE = "Ký tên làm chứng hòa ước Thiền Uyên, từ đó mặc áo hai màu cho khỏi ai bảo thiên vị. Tên \"Bất Thiên\" tự đặt để nhắc mình, thợ giặt thì nhắc chuyện khác.";

        /* ---- Thoại của NPC theo trạng thái (mục 2) ---- */
        public const string HI_NONE = "Hòa ước ký rồi, đao kiếm cất kho. Muốn lập công thì lên đài mà đánh, đánh xong ai về nhà nấy.";
        public const string HI_TONG = "Người của Đại Tống tới rồi. Đài sạch, thảm mới, đối thủ đang khởi động.";
        public const string HI_LIEU = "Dũng sĩ Đại Liêu tới rồi. Đài này không có sân nhà sân khách, cứ đánh cho đẹp.";
        /// <summary>{0} cấp hiện tại, {1} cấp cần</summary>
        public const string LOW_LVL = "Cấp {0} mà đòi lên đài? Luyện tới cấp {1} rồi hẵng tới, lão không muốn khiêng người xuống.";
        /// <summary>{0} danh vọng cần</summary>
        public const string LOW_FAME = "Giang hồ còn chưa ai biết tên ngươi. Có {0} danh vọng rồi hẵng tới, kẻo thắng xong không ai tin.";
        /// <summary>{0} số trận có thưởng mỗi ngày</summary>
        public const string DAY_DONE = "Hôm nay đủ {0} trận rồi, quân lương hết. Muốn đánh nữa thì cứ lên, nhưng không ai ghi công đâu.";

        /* ---- Chọn phe (mục 4) ---- */
        public const string SIDE_TITLE = "Đầu quân";
        public const string SIDE_SUB = "Hòa ước cấm đánh nhau ngoài chiến trường, chứ không cấm tranh công trên đài. Chọn phe để bắt đầu tích công trạng.";
        public const string SIDE_WARN = "Chọn rồi không đổi được.";
        public const string SIDE_ASK_BODY = "Đã chọn thì không đổi được về sau.", SIDE_YES = "Đầu quân", SIDE_NO = "Nghĩ lại";
        public static string SideFull(string side) => side == Points.SIDE_TONG ? "Đại Tống" : side == Points.SIDE_LIEU ? "Đại Liêu" : "";
        public static string SideIntro(string side) => side == Points.SIDE_TONG ? "Giữ biên ải cho triều đình. Lập công thì được khắc tên lên hổ phù."
            : "Dũng sĩ thảo nguyên, gió bắc làm chứng. Lập công thì được khắc tên lên lang phù.";

        /* ---- Bảng (mục 5): lời trên thẻ ba mức, theo thứ tự Arena.TIERS ---- */
        public static readonly string[] TIER_DESC =
        {
            "Đối thủ yếu hơn ngươi một chút. Đánh cho nóng người.", "Ngang tài ngang sức. Thắng hay thua là do chiêu thức.", "Đối thủ mạnh hơn hẳn. Thắng được thì kể cả năm.",
        };
        public const string NO_QUOTA = "Hết lượt có thưởng, đánh tiếp không được công trạng", TOP_RANK = "Đã là Nguyên Soái";
        public const string LOCKED_BTN = "Chưa đủ điều kiện", NOT_JOINED = "Chưa đầu quân";

        /* ---- Trong trận và kết quả (mục 6) ---- */
        public const string QUIT_ASK = "Bỏ cuộc tính là thua. Xuống đài?", QUIT_YES = "Xuống đài", QUIT_NO = "Đánh tiếp";
        /// <summary>Lời kết quả theo lý do (DuelState.Over); {0} là tên đối thủ. Chọn ngẫu nhiên một dòng</summary>
        public static readonly JsMap<string[]> RESULT = new JsMap<string[]>
        {
            ["win"] = new[] { "Đối thủ nằm im, trọng tài giơ cờ về phía ngươi.", "Khán đài ảnh ảo vỗ tay rào rào, tuy không ai là người thật.", "{0} xin tái đấu hôm khác, giọng hơi run." },
            ["ko"] = new[] { "Ngươi nằm trên thảm ngắm cờ bay. Đứng dậy còn kịp ăn trưa.", "Thua trận chứ không thua người. Ít ra lần này nhớ tên đối thủ." },
            ["time"] = new[] { "Hết giờ mà đối thủ vẫn đứng. Luật đài tính là thua, lão cũng tiếc." },
            ["quit"] = new[] { "Xuống đài đúng lúc cũng là một loại võ công." },
        };
        public static string ResultTitle(string why) => why == "win" ? "THẮNG" : why == "time" ? "HẾT GIỜ" : why == "quit" || why == "left" ? "BỎ CUỘC" : "THUA";
        public const string NO_CREDIT = "Hôm nay hết lượt ghi công.";
        /// <summary>{0} số trận, {1} danh vọng được</summary>
        public const string DAY_BONUS = "Đủ {0} trận hôm nay, giang hồ bắt đầu bàn tán. +{1} danh vọng";
        /// <summary>{0} quân hàm mới</summary>
        public const string PROMOTED = "Thăng chức: {0}";
        public const string AGAIN = "Đấu tiếp", LEAVE = "Rời đài";

        /* ---- 40 đấu thủ, mỗi phái 8 (mục 3) ---- */
        static ArenaFighter F(string name, string nick) => new ArenaFighter { Name = name, Nick = nick };
        public static readonly JsMap<ArenaFighter[]> FIGHTERS = new JsMap<ArenaFighter[]>
        {
            ["thieulam"] = new[] { F("Tuệ Cứng", "Thiết Đầu"), F("Giác Đói", "Ăn Chay Lỡ Miệng"), F("Huyền Thạch", "Kim Cương Mỏi Gối"), F("Tịnh Mộng", "La Hán Ngủ Gật"), F("Viên Lùi", "Mộc Nhân Đánh Ngược"), F("Không Trống", "Tụng Kinh Lạc Nhịp"), F("Phương Côn", "Gậy Gãy Ba Khúc"), F("Trí Leo", "Leo Bậc Không Thở") },
            ["vodang"] = new[] { F("Vân Lạc Đường", "Bán Tiên"), F("Chu Viên Viên", "Thái Cực Xoay Mãi"), F("Thanh Hư Tử", "Phất Trần Rụng Lông"), F("Lý Mộc Phong", "Kiếm Gỗ Nhà Làm"), F("Hà Thanh Phong", "Đạo Bào Mặc Ngược"), F("Cát Hồng Lô", "Luyện Đan Cháy Nồi"), F("Mạc Phiêu Vân", "Bước Mây Hụt Chân"), F("Từ Tĩnh Tọa", "Ngồi Thiền Quên Dậy") },
            ["ngami"] = new[] { F("Tô Tú Khanh", "Kiếm Múa Như Thêu"), F("Liễu Tiếu Tiếu", "Cười Một Cái Đối Thủ Ngã"), F("Diệp Cầm Âm", "Đàn Lệch Dây"), F("Diệu Châu", "Phật Châu Đứt Chỉ"), F("Bạch Ngọc Kha", "Áo Trắng Không Dính Bụi"), F("Hoa Trâm Trâm", "Trâm Cài Rơi Mất"), F("Vân Thảo Nhi", "Hái Thuốc Lạc Núi"), F("Tĩnh Âm", "Niệm Phật Rất To") },
            ["duongmon"] = new[] { F("Đường Bát Phát", "Ném Trượt"), F("Đường Minh", "Ám Khí Lộ Liễu"), F("Đường Độn", "Phi Đao Chưa Mài"), F("Đường Bất Cẩn", "Bẫy Nhà Mình Dẫm"), F("Đường Đa Bảo", "Mười Tám Túi Áo"), F("Đường Lệch", "Bắn Đâu Trúng Đó Trừ Đích"), F("Đường Vô Diện", "Mặt Nạ Quên Tháo"), F("Đường Cót", "Cơ Quan Kêu Cót Két") },
            ["ngudoc"] = new[] { F("Lam Tiểu Độc", "Quên Thuốc Giải"), F("Hà Xà Xà", "Rắn Cưng Hay Cắn Chủ"), F("Phượng Bếp", "Nấu Canh Bỏ Nhầm Độc"), F("Mộc Thiềm", "Cóc Nhà Đi Lạc"), F("Lam Bách Túc", "Rết Đếm Chân Chưa Xong"), F("Kim Địch", "Sáo Gọi Trùng Lạc Điệu"), F("Hạt Tử Nương", "Bò Cạp Mặc Váy"), F("A Nhẹ", "Độc Nhẹ Như Không") },
        };
    }
}
