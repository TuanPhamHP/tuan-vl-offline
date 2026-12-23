// Sinh bởi python3 -I Tools/Jx2Gen/gen_emo.py, đừng sửa tay. Biểu cảm chat của client JX2 (cấu hình 02a39b43): mã gõ, tên, khung trên
// atlas Ui/Jx2/emo.png (gốc dưới trái như GlyphRect của TextCore). Chèn vào chữ ở Runtime/UI/Emo.cs; bot giang hồ chọn mã theo ý câu.
namespace LacKiem.Data
{
    /// <summary>Một biểu cảm: số mục gốc của JX2, mã gõ, tên, khung trên atlas</summary>
    public sealed class EmoDef { public int Id; public string Code, Name; public int X, Y, W, H; }

    public static class Jx2Emo
    {
        public const int ATLAS = 256;
        public static readonly EmoDef[] ALL =
        {
            new EmoDef { Id = 1, Code = ":)", Name = "Cười khẽ", X = 2, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 2, Code = ":D", Name = "Cười lớn", X = 26, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 3, Code = ":o", Name = "Giật mình", X = 50, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 4, Code = ":(", Name = "Buồn khóc", X = 74, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 5, Code = ":L", Name = "Đau khổ", X = 98, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 6, Code = ":B", Name = "Mắc cỡ", X = 122, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 7, Code = ":@", Name = "Phẫn nộ", X = 146, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 8, Code = ":0", Name = "Mỹ nữ", X = 170, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 9, Code = ":$", Name = "Giật mình", X = 194, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 10, Code = "@@", Name = "Ngất đi", X = 218, Y = 234, W = 20, H = 20 },
            new EmoDef { Id = 11, Code = ":H", Name = "Lạnh", X = 2, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 12, Code = "^^", Name = "Mồ hôi", X = 26, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 13, Code = ":P", Name = "Mặt quỷ", X = 50, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 14, Code = ":M", Name = "Buồn bã", X = 74, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 15, Code = ":S", Name = "Không lời", X = 98, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 16, Code = ":T", Name = "Khinh miệt", X = 122, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 17, Code = ":Z", Name = "Suy nghĩ", X = 146, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 18, Code = ":F", Name = "Uy hiếp", X = 170, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 19, Code = ":<", Name = "Chán nản", X = 194, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 20, Code = ":\\", Name = "Bị đánh bại", X = 218, Y = 210, W = 20, H = 20 },
            new EmoDef { Id = 21, Code = ":E", Name = "Cười xấu", X = 2, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 22, Code = ":!", Name = "Bảo mật", X = 26, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 23, Code = ":I", Name = "Nghe tôi nói", X = 50, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 24, Code = "^m^", Name = "Hey Hey", X = 74, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 25, Code = "^0^", Name = "Thân mật 1", X = 98, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 26, Code = "^o^", Name = "Thân mật 2", X = 122, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 27, Code = ":U", Name = "Nước dãi", X = 146, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 28, Code = ":-", Name = "Ngủ", X = 170, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 29, Code = ":K", Name = "Khốc", X = 194, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 30, Code = ":W", Name = "Bị đánh", X = 218, Y = 186, W = 20, H = 20 },
            new EmoDef { Id = 31, Code = "(dz)", Name = "Đao", X = 2, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 32, Code = "(dh)", Name = "Điện thoại", X = 26, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 33, Code = "(dd)", Name = "Run rẩy", X = 50, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 34, Code = "(gz)", Name = "Vỗ tay", X = 74, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 35, Code = "(K)", Name = "Kiss", X = 98, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 36, Code = "(qd)", Name = "Đánh", X = 122, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 37, Code = "(shan)", Name = "Người nhấp nháy", X = 146, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 38, Code = "(sx)", Name = "Đau lòng", X = 170, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 39, Code = "(:Z)", Name = "Ngủ", X = 194, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 40, Code = "(:=)", Name = "Phun", X = 218, Y = 162, W = 20, H = 20 },
            new EmoDef { Id = 41, Code = "(ws)", Name = "Bắt tay", X = 2, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 42, Code = "(bye)", Name = "88", X = 26, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 43, Code = "(zt)", Name = "Đầu heo", X = 50, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 44, Code = "(xy)", Name = "Mưa", X = 74, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 45, Code = "(wh)", Name = "Dấu hỏi", X = 98, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 46, Code = "(sd)", Name = "Sấm", X = 122, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 47, Code = "(gt)", Name = "Cảm thán", X = 146, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 48, Code = "(qt)", Name = "Nắm đấm", X = 170, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 49, Code = "(dm)", Name = "Ngón cái", X = 194, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 50, Code = "(hx)", Name = "Trái tim", X = 218, Y = 138, W = 20, H = 20 },
            new EmoDef { Id = 51, Code = "(gw1)", Name = "Cống hoàn 1", X = 2, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 52, Code = "(gw2)", Name = "Cống hoàn 2", X = 26, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 53, Code = "(gw3)", Name = "Cống hoàn 3", X = 50, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 54, Code = "(gw4)", Name = "Cống hoàn 4", X = 74, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 55, Code = "(gw5)", Name = "Cống hoàn 5", X = 98, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 56, Code = "(jt)", Name = "Hủ rượu", X = 122, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 57, Code = "(xm)", Name = "Ngón út", X = 146, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 58, Code = "(xh)", Name = "Hoa tươi", X = 170, Y = 114, W = 20, H = 20 },
            new EmoDef { Id = 59, Code = "(gg)", Name = "Ca Ca", X = 199, Y = 117, W = 9, H = 14 },
            new EmoDef { Id = 60, Code = "(mm)", Name = "Đẹp", X = 223, Y = 117, W = 9, H = 14 },
            new EmoDef { Id = 61, Code = "(tb)", Name = "Tiền đồng", X = 4, Y = 94, W = 16, H = 13 },
            new EmoDef { Id = 62, Code = "(yz)", Name = "Bạc", X = 30, Y = 93, W = 11, H = 14 },
            new EmoDef { Id = 63, Code = "(jz)", Name = "Vàng", X = 50, Y = 94, W = 19, H = 12 },
            new EmoDef { Id = 64, Code = "(bl)", Name = "Khóm", X = 74, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 65, Code = "(bz)", Name = "Bánh bao", X = 98, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 66, Code = "(hz)", Name = "Lạnh~", X = 122, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 67, Code = "(kl)", Name = "Đầu lâu", X = 146, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 68, Code = "(pg)", Name = "Táo", X = 170, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 69, Code = "(tl)", Name = "Thái Dương", X = 194, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 70, Code = "(sl)", Name = "Chiến thắng", X = 218, Y = 90, W = 20, H = 20 },
            new EmoDef { Id = 71, Code = "(xg)", Name = "Dưa hấu", X = 2, Y = 66, W = 20, H = 20 },
            new EmoDef { Id = 72, Code = "(xj)", Name = "Chuối", X = 26, Y = 66, W = 20, H = 20 },
            new EmoDef { Id = 73, Code = "(db)", Name = "Bánh bao", X = 50, Y = 66, W = 20, H = 20 },
            new EmoDef { Id = 74, Code = "(yl)", Name = "Mặt trăng", X = 74, Y = 66, W = 20, H = 20 },
            new EmoDef { Id = 143, Code = "(sy)", Name = "Tiền lẻ", X = 96, Y = 64, W = 24, H = 24 },
            new EmoDef { Id = 158, Code = "(gold_star)", Name = "Sao Vàng", X = 124, Y = 69, W = 15, H = 15 },
            new EmoDef { Id = 159, Code = "(sliver_star)", Name = "Sao Bạc", X = 148, Y = 69, W = 15, H = 15 },
        };

        /// <summary>Icon tiền nén vàng, nén bạc, đồng xu (giao diện chung JX2) theo thứ tự Economy.COIN_VANG, COIN_BAC, COIN_DONG</summary>
        public static readonly EmoDef[] COINS =
        {
            new EmoDef { Id = 0, Code = "vang", Name = "Vàng", X = 169, Y = 69, W = 21, H = 14 },
            new EmoDef { Id = 1, Code = "bac", Name = "Bạc", X = 194, Y = 70, W = 19, H = 12 },
            new EmoDef { Id = 2, Code = "dong", Name = "Đồng", X = 222, Y = 70, W = 12, H = 12 },
        };
    }
}
