// Chữ của bảng Nhà Sưu Tầm Mật Tịch (MatTichPanel) và bảng Chân Võ (ChanVoPanel) theo docs/thiet-ke/giao-dien/mat-tich.md mục 1.3 (agent
// thiết kế, 27/12/2026) và các nhãn của mẫu Art/_Example/mat-tich/mockup/mat-tich.html. Lý do khác giữ câu của Game.MtTradeWhy, Game.Cv…Why;
// tên món đọc từ ItemLooks, số đọc từ MatTichNguon, ChanVoData
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class MatTichTalk
    {
        /* ---------- Mục 1.3: bảng Nhà Sưu Tầm ---------- */
        public const string RANDOM_NOTE = "Ra cuốn của phái nào là do tay ngươi. Lão chỉ đưa sách, không nhận lại.";
        public const string READY = "Đủ cả rồi, đổi được ngay.";
        /// <summary>Mua mảnh, đủ tiền; {0} số mảnh mua được</summary>
        public const string BUY_CAN = "Mua được {0} mảnh.";
        /// <summary>Chưa chọn đủ sách nộp; {0} số cuốn còn thiếu</summary>
        public const string PICK_MORE = "Chọn thêm {0} cuốn để nộp.";
        /// <summary>Thiếu nguyên liệu; {0} số thiếu, {1} tên món (thiếu tiền thì {0} là số tiền, {1} rỗng)</summary>
        public const string SHORT = "Thiếu {0} {1}.", SHORT_MONEY = "Thiếu {0}.";
        public const string GIVE_NOTE = "Sách nộp là mất, yếu quyết khảm trong đó cũng đi theo.";
        /// <summary>Vừa đổi xong; {0} tên cuốn</summary>
        public const string GOT = "Vừa nhận {0}.";

        /* ---------- Mục 1.3: bảng Chân Võ ---------- */
        public const string L8_NOTE = "Tầng này không luyện được. Cứ mỗi tầng trước đạt tối đa thì nó tự lên một cấp.";
        public const string TRAIN_NOTE = "Gieo thấp hơn thì giữ cấp cũ. Trượt đủ số lần thì chắc lên một cấp.";
        /// <summary>Đang tu luyện; {0} điểm đã nạp, {1} điểm mỗi lần gieo</summary>
        public const string FEEDING = "Đang nạp {0}/{1}, đầy thì gieo một lần";
        public const string LAYER_FULL = "Tầng này tối đa rồi.";
        public const string SPLIT_ASK = "Tách là mất hẳn cuốn này. Bấm lần nữa để tách.";
        /// <summary>Tách, chưa đủ cấp; {0} cấp đang có, {1} cấp phải tới</summary>
        public const string SPLIT_LOW = "Mới cấp {0}, phải tới {1} mới tách được";
        /// <summary>Chép vào Kỷ Yếu; {0} tên cuốn đang mang</summary>
        public const string RECORD = "Chép cả tám tầng của {0} đang mang. Chép xong, tám tầng của cuốn về 0.";
        public const string APPLY_NOTE = "Chép vào được Chân Quyển cấp 99 đã thăng hoa cùng hệ phái, kể cả cao cấp và siêu cấp. Tám tầng đang có của cuốn bị thay.";

        /* ---------- Nhãn của mẫu: bảng Nhà Sưu Tầm ---------- */
        public const string TITLE_DV = "Nâng cấp mật tịch";
        public const string OWN = "Đúng hệ phái", RANDOM = "Ngẫu nhiên", MONEY = "Tiền", PER_PIECE = "Mỗi mảnh";
        public const string OUT_RANDOM = "Hệ phái nào tùy vận may, cấp 1";
        /// <summary>Dòng nhỏ dưới cuốn nhận đúng hệ phái; {0} tên hệ phái (không có thì dùng OUT_OWN0)</summary>
        public const string OUT_OWN = "Đúng hệ phái {0}, cấp 1", OUT_OWN0 = "Đúng hệ phái, cấp 1";
        /// <summary>Cuốn nhận hệ phái ngẫu nhiên; {0} tên nhóm sách</summary>
        public const string OUT_ONE = "1 cuốn {0}";
        public const string GIVE_SO = "Sách sơ cấp trong hành trang";
        /// <summary>Đầu lưới sách nộp cùng hệ phái; {0} tên nhóm sách</summary>
        public const string GIVE_SAME = "{0} cùng hệ phái trong hành trang";
        /// <summary>{0} số đã chọn, {1} số cần</summary>
        public const string PICKED = "Đã chọn {0}/{1}";
        public const string GIVE_NONE = "Chưa có cuốn nào nộp được trong hành trang.";
        /// <summary>Dòng nhỏ của ô sách nộp; {0} cấp, {1} thành, phần sau có khi cuốn đã khảm yếu quyết ({0} số yếu quyết)</summary>
        public const string BOOK_LINE = "Cấp {0} · {1} thành", BOOK_JUE = " · {0} yếu quyết";
        /// <summary>Thanh danh vọng: {0} tên mốc, {1} số điểm của mốc</summary>
        public const string DV_MARK = "{0} ở mốc {1}.";
        public const string BTN_TRADE = "Đổi", BTN_BUY1 = "Mua 1", BTN_BUY10 = "Mua 10";

        /* ---------- Nhãn của mẫu: bảng Chân Võ ---------- */
        public const string TITLE_CV = "Chân Võ Mật Tịch", TITLE_CV_SHORT = "Chân Võ";
        public static readonly string[] CV_TABS = { "Tám tầng", "Kỷ Yếu", "Tách sách", "Tiệm Tinh Hoa" };
        public const string NOW = "Hiện tại", MAX = "Tối đa", COST = "Mỗi lần tốn", FAILS = "Đã trượt liền", FIRST = "Lần đầu", FIRST_OK = "chắc chắn thành";
        /// <summary>{0} điểm lịch luyện</summary>
        public const string COST_LL = "{0} lịch luyện";
        /// <summary>{0} số lần trượt liền, {1} ngưỡng bảo hiểm</summary>
        public const string FAILS_N = "{0}/{1} lần";
        public const string NOT_YET = "Chưa luyện", NONE = "Chưa có", L8_ALL = "Khi đủ bảy tầng";
        /// <summary>{0} số tầng đã tối đa, {1} số tầng luyện được</summary>
        public const string L8_COUNT = "Đã tối đa {0}/{1} tầng";
        /// <summary>Nhãn dưới tâm vòng; {0} cấp tầng 8, {1} cấp tối đa</summary>
        public const string L8_TAG = "Tầng 8 · {0}/{1}";
        /// <summary>Tiêu đề chi tiết một tầng; {0} số tầng</summary>
        public const string LAYER = "Tầng {0}";
        /// <summary>{0} lịch luyện hiện có, {1} trần</summary>
        public const string LL = "Lịch luyện {0}/{1}";
        public const string TV = "Tu vi {0}";
        /// <summary>{0} tu vi đổi một lịch luyện</summary>
        public const string LL_RATE = "{0} tu vi đổi 1 lịch luyện";
        public const string ASCEND = "Thăng hoa", ASC_ROUTE = "Hệ phái Chân Võ", ASC_KEEP = "Bốn dòng, phụ lục, yếu quyết", ASC_KEEP_V = "giữ nguyên";
        /// <summary>Cuốn đang mang; {0} cấp, {1} cấp tối đa</summary>
        public const string WORN = "Đang mang · cấp {0}/{1}";
        public const string NO_BOOK = "Ô Mật tịch đang trống";
        public const string RECORD_TITLE = "Chép sang Kỷ Yếu";
        /// <summary>Tách được; {0} cấp, {1} số Tinh Hoa</summary>
        public const string SPLIT_OK = "Cấp {0}, tách ra {1} Tinh Hoa";
        public const string SPLIT_LOSE_CV = "Mất Chân Võ đã luyện", SPLIT_LOSE_JUE = "Mất {0} yếu quyết đã khảm";
        /// <summary>{0}, {1}, {2}: Tinh Hoa của Chân Quyển thường, cao cấp, siêu cấp</summary>
        public const string SPLIT_FOOT = "Chân Quyển thường ra {0}, cao cấp {1}, siêu cấp {2} Tinh Hoa. Cuốn đang mang phải cất trước.";
        public const string SPLIT_NONE = "Không có Chân Quyển nào trong hành trang.";
        /// <summary>{0} số đang có</summary>
        public const string HAVE = "Đang có {0}";
        public const string BTN_TRAIN = "Tu luyện", BTN_STOP = "Thôi luyện", BTN_FULL = "Đổi đầy", BTN_RECORD = "Chép ra", BTN_APPLY = "Chép vào cuốn";
        public const string BTN_SPLIT = "Tách", BTN_SPLIT_ARM = "Tách thật";
        /// <summary>{0} số Hồn Thạch</summary>
        public const string BTN_HON = "Hồn Thạch {0}";

        /// <summary>Tên ngắn của món nộp trong dòng giá rút gọn (mẫu: "2 Kim Lệnh", "50 mảnh", "10 + 10 lệnh")</summary>
        static readonly Dictionary<string, string> SHORT_NAME = new Dictionary<string, string>
        {
            [TrangBiBo.KIM] = "Kim Lệnh", [TrangBiBo.CANG] = "Thiên Cang", [WorldBoss.MANH_MAT_TICH] = "mảnh", [MatTichNguon.MANH90] = "mảnh",
            [MatTichNguon.MANH99] = "mảnh", [VanSuc.HAO_HIEP] = "Hào Hiệp Lệnh", [MatTichNguon.PHIEU] = "phiếu",
        };
        /// <summary>Tên dòng của món mua theo mảnh trong danh sách (mẫu rút "Mảnh Mật Tịch Siêu Cấp 90" cho vừa dòng)</summary>
        static readonly Dictionary<string, string> ROW_GOODS = new Dictionary<string, string>
        {
            [MatTichNguon.MANH90] = "Mảnh Siêu Cấp 90", [MatTichNguon.MANH99] = "Mảnh Mật Tịch 99",
        };

        /// <summary>Tên dòng của đường đổi: món mua theo mảnh, "Mật tịch trung cấp", còn lại tên nhóm sách nhận</summary>
        public static string RowName(MtTrade t) =>
            t.OutGoods != null ? (ROW_GOODS.TryGetValue(t.OutGoods, out var n) ? n : ItemLooks.Goods(t.OutGoods)?.Name ?? t.OutGoods)
            : t.OutGrp == "trung" ? "Mật tịch trung cấp" : Jx2Books.GrpName(t.OutGrp);

        /// <summary>
        /// Giá rút gọn của một đường đổi theo mẫu: hai loại lệnh thì "5 + 5 lệnh", sách cộng Hào Hiệp Lệnh thì "5 cuốn + 400 lệnh", còn lại nối
        /// các món và số cuốn nộp bằng dấu cộng. Tiền không ghi ở đây (giao diện ghi kèm cho đường mua mảnh)
        /// </summary>
        public static string Price(MtTrade t)
        {
            double cang = 0, kim = 0, hhl = 0;
            foreach (var (id, n) in t.Mats) { if (id == TrangBiBo.CANG) cang = n; else if (id == TrangBiBo.KIM) kim = n; else if (id == VanSuc.HAO_HIEP) hhl = n; }
            if (cang > 0 && kim > 0 && t.Mats.Length == 2) return Js.Grp(cang) + " + " + Js.Grp(kim) + " lệnh";
            if (t.InN > 0 && hhl > 0) return Js.Grp(t.InN) + " cuốn + " + Js.Grp(hhl) + " lệnh";
            var parts = new List<string>();
            foreach (var (id, n) in t.Mats) parts.Add(Js.Grp(n) + " " + (SHORT_NAME.TryGetValue(id, out var s) ? s : ItemLooks.Goods(id)?.Name ?? id));
            if (t.InN > 0) parts.Add(Js.Grp(t.InN) + " cuốn " + Jx2Books.GrpName(t.InGrp));
            return string.Join(" + ", parts);
        }
    }
}
