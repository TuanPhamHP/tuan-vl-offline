// Lời rao của ba cửa hàng mở trong tấm hội thoại NPC (docs/thiet-ke/giao-dien/loi-thoai-npc.md mục 2): cửa hàng sư môn, dược phẩm,
// tạp hóa. Chỉ dữ liệu và hàm thuần; chọn ngẫu nhiên dùng số ngẫu nhiên của giao diện truyền vào, không gọi bộ ngẫu nhiên của sim.
namespace LacKiem.Data
{
    /// <summary>Lời một cửa hàng: ba câu lúc mở và câu theo tình huống (null là cửa hàng đó không có tình huống này)</summary>
    public sealed class ShopTalk
    {
        /// <summary>Câu lúc mở cửa hàng, chọn ngẫu nhiên một câu, không lặp câu vừa hiện</summary>
        public string[] Open;
        /// <summary>Mua hoặc bán xong</summary>
        public string Done;
        /// <summary>Thiếu tiền</summary>
        public string NoMoney;
        /// <summary>Thiếu điểm sư môn, Ma Tinh</summary>
        public string NoPoint;
        /// <summary>Chưa mặc được (cấp, giới tính, hệ phái)</summary>
        public string NoWear;
        /// <summary>Không có gì để bán</summary>
        public string Empty;
        /// <summary>Bán món đang mạnh hơn đồ mặc</summary>
        public string Better;
    }

    public static class NpcTalk
    {
        /// <summary>Câu theo tình huống thay lời rao trong chừng này giây rồi trở lại</summary>
        public const double SAY_S = 4;

        public static readonly ShopTalk SU_MON = new ShopTalk
        {
            Open = new[]
            {
                "Hàng sư môn, bền ba đời. Đời nào hỏng thì tính đời đó.",
                "Đồng môn thì không nói thách. Ta nói giá thật, nghe xong mới sốc.",
                "Mặc đồ này ra đường, ai cũng biết phái nào. Bị đuổi cũng biết phái nào.",
            },
            Done = "Của thiếu hiệp đây. Mặc hỏng thì về, mặc đẹp thì bảo là mua ở đây.",
            NoMoney = "Tiền chưa đủ. Sư môn cho nợ tình, không cho nợ bạc.",
            NoPoint = "Món này đòi thêm công lao. Làm việc sư môn đi rồi nó tự hiền lại.",
            NoWear = "Cầm về ngắm thì được, mặc thì chưa vừa.",
        };

        public static readonly ShopTalk DUOC_PHAM = new ShopTalk
        {
            Open = new[]
            {
                "Thuốc đắng dã tật. Thuốc của ta đắng tới mức bệnh tự bỏ đi.",
                "Mua phòng khi cần. Lúc cần mà chạy về mua thì ta bán cho người khác rồi.",
                "Ta khâu vết thương rất đẹp, nhưng khuyên thiếu hiệp đừng sưu tập.",
            },
            Done = "Gói kỹ rồi đấy. Uống trước khi ngã, sau khi ngã khó uống lắm.",
            NoMoney = "Thiếu tiền à? Hít một hơi miễn phí nhé, ngoài cửa ấy.",
        };

        public static readonly ShopTalk TAP_HOA = new ShopTalk
        {
            Open = new[]
            {
                "Đồ cũ, đồ mẻ, đồ không biết của ai, ta mua tất. Đừng nói là của ai.",
                "Rao bán rẻ hai mươi năm nay. Người rẻ là ta, còn hàng thì tùy.",
                "Bày ra đây xem nào. Ta định giá bằng mắt, mắt trái hơi mờ.",
            },
            Done = "Chốt! Ta lỗ nặng vụ này. Vụ nào ta cũng lỗ nặng.",
            Empty = "Túi sạch hơn mặt ta. Đi nhặt thêm rồi quay lại.",
            Better = "Món này ngon hơn món đang mặc đấy. Bán thì ta mừng, thiếu hiệp nghĩ kỹ.",
        };

        /// <summary>Chọn số thứ tự câu mở trong n câu theo r ∈ [0, 1) của giao diện, không trùng câu vừa hiện last (−1 là chưa hiện câu nào)</summary>
        public static int Pick(int n, int last, double r)
        {
            if (n <= 1) return 0;
            int k = (int)System.Math.Floor(r * (last >= 0 && last < n ? n - 1 : n));
            if (k < 0) k = 0;
            return last >= 0 && last < n && k >= last ? k + 1 : k;
        }
    }
}
