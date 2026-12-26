// Chữ của Đá quý theo docs/thiet-ke/giao-dien/da-quy.md (chủ dự án duyệt 26/12/2026): lời dẫn bốn loại đá, lời Hoàn Nhan Hy Y, nhãn và câu
// của hội thoại, khối "Đá quý" trên thẻ đồ. Số liệu ở Gem.cs; UI chỉ ghép số vào các câu này
namespace LacKiem.Data
{
    public static class GemTalk
    {
        /// <summary>Lời dẫn theo loại đá (mục 1.1), loại 1..4, dùng chung mọi cấp</summary>
        public static readonly string[] LORE =
        {
            null,
            "Truyền rằng thấm một giọt máu anh hùng nên mới đỏ. Anh hùng đó đứt tay lúc gọt xoài.",
            "Trắng đúng màu trăng, đêm rằm đánh rơi là khỏi tìm. Người bán toàn hẹn giao hàng đêm rằm.",
            "Hồn cọp nhập vào đá, đêm nào cũng nghe gầm gừ. Áp tai vào kỹ thì ra là ngáy.",
            "Mài bóng làm gương, soi vào tối om. Chủ cũ khen gương này chưa chê ai bao giờ.",
        };
        /// <summary>Tên ngắn của loại đá trên nhãn, cột, câu thiếu đá (loại 1..4)</summary>
        public static readonly string[] TYPE = { null, "Huyết Trích", "Nguyệt Bạch", "Hổ Phách", "Hắc Diệu" };
        public static string Short(int type, int lv) => TYPE[type] + " " + lv;

        /* ---------- Mục 1.2: lời Hoàn Nhan Hy Y ---------- */
        public const string SAY_OPEN = "Ta là Hoàn Nhan Hy Y, từng đặt ra chữ viết cho cả một nước. Giờ ta đục lỗ, ít nét hơn mà đông khách hơn.";
        public const string SAY_NONE = "Đồ này mà ta đục thì thành cái rổ. Kiếm món nào chịu được đục rồi hẵng tới.";
        public const string SAY_REN = "Bốn viên nhỏ vào, một viên to ra. Ba viên kia đi đâu, ta hỏi mà viên to không chịu khai.";
        public const string SAY_MO = "Rương này may mắn thật. Mở cả năm rồi mà chưa ai bê được nó về.";
        /// <summary>Vai trò cạnh tên (Jx2Maps, Hint của NPC jx350_hnhy)</summary>
        public const string HINT = "Đục lỗ, khảm đá, ghép đá";

        /* ---------- Mục 2.1: ba ô ở dải đáy ---------- */
        public const int Z_KHAM = 0, Z_GHEP = 1, Z_RUONG = 2;
        public static readonly (string Text, string Icon)[] ZONES = { ("Khảm đá", "kham"), ("Ghép đá", "ren"), ("Rương May Mắn", "mo") };

        /* ---------- Mục 2.2: Khảm đá ---------- */
        public const string WORN = "Đang mặc", BAG = "Hành trang";
        public const string NONE_SETS = "Bộ có lỗ: Chiến Cuồng, Hỏa Phụng, Thanh Long, Thương Ưng, Hào Hiệp, Linh Đồ, vũ khí trấn phái.";
        public const string NONE_NOTE = "Mặc vào hoặc để trong hành trang là hiện ở đây.";
        /// <summary>Đầu khối lỗ: "{ô} · đã đục {n}/3 lỗ", thêm " · khóa" khi món đã khóa</summary>
        public const string HOLES_HEAD = "{0} · đã đục {1}/3 lỗ", HOLES_LOCK = " · khóa";
        /// <summary>Thẻ lỗ: dòng 1, dòng 2 theo trạng thái</summary>
        public const string H_EMPTY = "Lỗ trống", H_EMPTY_S = "Chạm để khảm", H_NEXT = "Chưa đục", H_NEXT_S = "Chạm để đục", H_LATER = "Chưa đục", H_LATER_S = "Đục lỗ {0} trước",
            H_NEVER = "Không đục được";
        /// <summary>Thao tác đục lỗ</summary>
        public const string DUC_LINE = "Đục lỗ {0} tốn đủ cả bốn loại.", DUC_OK = "Đục là ăn chắc, không hỏng bao giờ.", DUC_LACK = "Thiếu {0}.", DUC_BTN = "Đục lỗ {0}";
        /// <summary>Thao tác khảm, thay, tháo</summary>
        public const string KHAM_LOCK = "Khảm xong là món khóa.", KHAM_SWAP = "Thay thì mất {0} đang khảm. Muốn giữ thì tháo trước.",
            KHAM_ARM = "Thay thì {0} vỡ luôn, không trả lại. Bấm lần nữa để thay.", KHAM_BTN = "Khảm", THAO_BTN = "Tháo", THAY_BTN = "Thay", THAY_ARM_BTN = "Thay thật",
            KHAM_EMPTY_COL = "Chưa có";
        public const string LATER = "Lỗ {0} đục xong mới tới lỗ {1}.";
        public const string NO_GEM = "Chưa có viên nào để khảm. Ghép đá, mở rương hay mở Túi Đá Quý đều ra đá.";

        /* ---------- Mục 2.3: Ghép đá ---------- */
        public const string GHEP_FEE = "Phí mỗi viên {0}. Ghép là ăn chắc.", GHEP_LV1 = "Cấp 1 là nhỏ nhất rồi, nhặt chứ không ghép.", GHEP_LACK = "Thiếu {0} {1}.",
            GHEP_MONEY = "Cần {0} phí ghép.", GHEP_ONE = "Ghép 1", GHEP_ALL = "Ghép hết {0}";

        /* ---------- Mục 2.4: Rương May Mắn ---------- */
        public const string LB_FREE = "Lượt thường", LB_IB = "Lượt cay cú", LB_LINE = "còn {0}/{1} hôm nay · mỗi lượt {2}", LB_HAVE = "đang có {0}", LB_RATE = "Cấp {0}",
            LB_BTN = "Mở {0}";

        /* ---------- Mục 3: thẻ đồ ---------- */
        public const string CARD_TITLE = "Đá quý", CARD_COUNT = "{0}/3 viên", CARD_NONE = "chưa đục lỗ", CARD_EMPTY = "Lỗ trống", CARD_NEVER = "Chưa đục";
    }
}
