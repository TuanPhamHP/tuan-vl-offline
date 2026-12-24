// Icon gốc JX2 của món hàng chưa có tranh vẽ riêng (Bánh Ngô, Linh Phù Chỉ, Chu Sa, Rương Đưa Thư, Tiêu Kiếp Tán): atlas Jx2Data/goods-icons.png do
// Tools/Jx2Gen/gen_goods.py sinh, nằm ngoài git như mọi tranh JX2. GoodsLook.Art = "jx2goods:<ô>", ô theo thứ tự GOODS của script.
namespace LacKiem.Data
{
    public static class Jx2Goods
    {
        /// <summary>Tên tệp trong StreamingAssets (bản web) và trong Jx2Data (Editor, bản máy tính)</summary>
        public const string ICONS = "jx2-goods-icons.png", SRC_ICONS = "goods-icons.png";
        /// <summary>Cỡ ô (điểm ảnh) và số ô mỗi hàng, khớp ICON, COLS của gen_goods.py</summary>
        public const int ICON = 80, COLS = 8;
        public const string PREFIX = "jx2goods:";
        public static bool Is(string art) => art != null && art.StartsWith(PREFIX);
        /// <summary>Số ô của tranh "jx2goods:&lt;ô&gt;"; tranh khác trả −1</summary>
        public static int Cell(string art) => Is(art) && int.TryParse(art.Substring(PREFIX.Length), out int i) ? i : -1;
    }
}
