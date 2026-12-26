// Sinh bởi Tools/Jx2Gen/gen_sukien.py, đừng sửa tay. Nguồn: monthly_head.lua, activity_item.txt của server JX2 (docs/thiet-ke/su-kien-thang.md).
namespace LacKiem.Data
{
    public static partial class SuKienThang
    {
        /// <summary>Mười hai bộ áo theo tháng dương lịch: tháng, tên sự kiện, sáu món (nguyên liệu 1, 2, 3, bánh A, B, C): khóa, tên, lời dẫn, ô atlas</summary>
        public static readonly SktMonth[] MONTHS =
        {
            new SktMonth(1, "Vui Tết Đoàn Viên", new[]
            {
                new SktItem("skt_55", "Lá Dong", "Dùng để chế tạo Bánh Tét và Bánh Chưng.", 168),
                new SktItem("skt_56", "Gạo nếp", "Dùng để chế tạo Bánh Tét và Bánh Chưng.", 169),
                new SktItem("skt_57", "Đậu Xanh Thịt Heo", "Dùng để chế tạo Bánh Chưng Thập Cẩm.", 170),
                new SktItem("skt_58", "Bánh Tét", "Nâng cấp từ Gạo Nếp và Lá Dong.", 171),
                new SktItem("skt_59", "Bánh Chưng", "Nâng cấp từ Gạo Nếp và Lá Dong.", 172),
                new SktItem("skt_60", "Bánh Chưng Thập Cẩm", "Nâng cấp từ Bánh Tét, Bánh Chưng và Đậu Xanh Thịt Heo.", 173),
            }),
            new SktMonth(2, "Phúc Lộc Đầu Xuân", new[]
            {
                new SktItem("skt_74", "Trái cây", "Dùng để chê tạo Mâm Ngũ Quả và Câu Đối Đỏ.", 174),
                new SktItem("skt_75", "Bút Nghiên Giấy Mực", "Dùng để chê tạo Mâm Ngũ Quả và Câu Đối Đỏ.", 175),
                new SktItem("skt_76", "Hồng bao", "Dùng để chế tạo Lì Xì Đại Cát.", 176),
                new SktItem("skt_77", "Mâm Ngũ Quả", "Mâm Ngũ Quả.", 177),
                new SktItem("skt_78", "Câu Đối Đỏ", "Câu Đối Đỏ.", 178),
                new SktItem("skt_79", "Lì Xì Đại Cát", "Lì Xì Đại Cát.", 179),
            }),
            new SktMonth(3, "Quốc Sắc Thiên Hương", new[]
            {
                new SktItem("skt_80", "Hổ Phách", "Dùng để chế tạo Nước Hoa Khô và Nước Hoa Tinh Chất.", 180),
                new SktItem("skt_81", "Túi Xạ Hương", "Dùng để chế tạo Nước Hoa Khô và Nước Hoa Tinh Chất.", 181),
                new SktItem("skt_82", "Phụng Huyết Hương", "Dùng để chế tạo Quốc Sắc Thiên Hương.", 182),
                new SktItem("skt_83", "Nước Hoa Khô", "Dùng Túi Xạ Hương và Hổ Phách chế tạo ra.", 183),
                new SktItem("skt_84", "Nước Hoa Tinh Chất", "Dùng Túi Xạ Hương và Hổ Phách chế tạo ra.", 184),
                new SktItem("skt_85", "Quốc Sắc Thiên Hương", "Dùng Nước Hoa Khô và Nước Hoa Tinh Chất và Phụng Huyết Hương chế tạo ra.", 185),
            }),
            new SktMonth(4, "Đại Lễ Pháo Hoa", new[]
            {
                new SktItem("skt_1", "Ngòi Pháo", "Dùng để chế tạo Pháo Hoa Huy Hoàng và Pháo Hoa Rực Rỡ.", 186),
                new SktItem("skt_2", "Ống Phóng", "Dùng để chế tạo Pháo Hoa Huy Hoàng và Pháo Hoa Rực Rỡ.", 187),
                new SktItem("skt_3", "Thuốc Nổ", "Dùng để chế tạo Pháo Hoa Đại Lễ.", 188),
                new SktItem("skt_4", "Pháo Hoa Huy Hoàng", "Dùng Ngòi Pháo và ống Phóng chế tạo ra.", 189),
                new SktItem("skt_5", "Pháo Hoa Rực Rỡ", "Dùng Ngòi Pháo và ống Phóng chế tạo ra.", 190),
                new SktItem("skt_6", "Pháo Hoa Đại Lễ", "Dùng Pháo Hoa Huy Hoàng, Pháo Hoa Rực Rỡ và Thuốc Nổ chế tạo ra.", 191),
            }),
            new SktMonth(5, "Giải Nhiệt Ngày Hè", new[]
            {
                new SktItem("skt_7", "Các loại đậu", "Dùng để nấu Chè ba màu và Chè Thập Cẩm.", 192),
                new SktItem("skt_8", "Đường Phèn", "Dùng để nấu Chè ba màu và Chè Thập Cẩm.", 193),
                new SktItem("skt_9", "Hạt Sen", "Dùng để nấu Chè Sen.", 194),
                new SktItem("skt_10", "Chè ba màu", "Dùng Đường Phèn và các loại Đậu chế tạo ra.", 195),
                new SktItem("skt_11", "Chè Thập Cẩm", "Dùng Đường Phèn và các loại Đậu chế tạo ra.", 196),
                new SktItem("skt_12", "Chè Sen", "Dùng Canh Tam Sắc, Canh Thập Cẩm và Hạt Sen chế tạo ra.", 197),
            }),
            new SktMonth(6, "Trở Về Tuổi Thơ", new[]
            {
                new SktItem("skt_13", "Diều Giấy", "Dùng để chế tạo Hộp Đồ Chơi Nhỏ và Hộp Đồ Chơi Lớn.", 198),
                new SktItem("skt_14", "Con Quay", "Dùng để chế tạo Hộp Đồ Chơi Nhỏ và Hộp Đồ Chơi Lớn.", 199),
                new SktItem("skt_15", "Robot", "Dùng để chế tạo Thùng Đồ Chơi.", 200),
                new SktItem("skt_16", "Hộp Đồ Chơi Nhỏ", "Hộp đồ chơi xinh xắn.", 201),
                new SktItem("skt_17", "Hộp Đồ Chơi Lớn", "Hộp Đồ Chơi Lớn.", 202),
                new SktItem("skt_18", "Thùng Đồ Chơi", "Thùng đồ chơi chứa đầy đồ chơi.", 203),
            }),
            new SktMonth(7, "Tuổi Học Trò", new[]
            {
                new SktItem("skt_19", "Bút Mực", "Dùng để chế tạo Kỷ Yếu và Lưu Bút.", 204),
                new SktItem("skt_20", "Tập Vở", "Dùng để chế tạo Kỷ Yếu và Lưu Bút.", 205),
                new SktItem("skt_21", "Hoa Phụng Hoàng", "Dùng để chế tạo Sổ Tay Kỷ Niệm.", 206),
                new SktItem("skt_22", "Kỷ Yếu", "Kỷ Yếu.", 207),
                new SktItem("skt_23", "Lưu Bút", "Lưu Bút.", 208),
                new SktItem("skt_24", "Sổ Tay Kỷ Niệm", "Sổ Tay Kỷ Niệm.", 209),
            }),
            new SktMonth(8, "Thất Tịch Cầu Duyên", new[]
            {
                new SktItem("skt_25", "Nước Mắt Chức Nữ", "Dùng để chế tạo hộp quà Ngưu Lang và hộp quà Chức Nữ.", 210),
                new SktItem("skt_26", "Đóa Hoa Ngưu Lang", "Dùng để chế tạo hộp quà Ngưu Lang và hộp quà Chức Nữ.", 211),
                new SktItem("skt_27", "Cầu Ô Thước", "Dùng để chế tạo hộp quà Uyên Ường.", 212),
                new SktItem("skt_28", "Hộp Quà Ngưu Lang", "Hộp quà Ngưu Lang, dùng đóa hoa ngưu lang và nước mắt chức nữ để tạo ra.", 213),
                new SktItem("skt_29", "Hộp Quà Chức Nữ", "Hộp quà Chức Nữ, dùng đóa hoa Ngưu Lang và nước mắt Chức Nữ để tạo ra.", 214),
                new SktItem("skt_30", "Hộp Quà Uyên Ương", "Hộp quà Uyên Ương, dùng hộp quà Ngưu Lang, hộp quà Chức Nữ và cầu ô thước để chế tạo ra.", 215),
            }),
            new SktMonth(9, "Vui Hội Đêm Trăng", new[]
            {
                new SktItem("skt_31", "Bột mì", "Dùng để chế tạo Bánh Trung Thu Thường và Bánh Trung Thu Đặc Biệt.", 216),
                new SktItem("skt_32", "Nhân Bánh", "Dùng để chế tạo Bánh Trung Thu Thường và Bánh Trung Thu Đặc Biệt.", 217),
                new SktItem("skt_33", "Nhân Bánh Thập Cẩm", "Dùng để chế bánh thập cẩm.", 218),
                new SktItem("skt_34", "Bánh trung thu", "Nâng cấp từ Bột Mì và Nhân Bánh.", 219),
                new SktItem("skt_35", "Bánh đặc biệt", "Nâng cấp từ Bột Mì và Nhân Bánh.", 220),
                new SktItem("skt_36", "Bánh thập cẩm", "Nâng cấp từ Bánh Trung Thu Thường, Bánh Trung Thu Đặc Biệt và Nhân Bánh Thập Cẩm.", 221),
            }),
            new SktMonth(10, "Quốc Sắc Thiên Hương", new[]
            {
                new SktItem("skt_37", "Xạ hương", "Dùng để chế tạo Nước Hoa Thường và Nước Hoa Khô.", 222),
                new SktItem("skt_38", "Túi Thơm", "Dùng để chế tạo Nước Hoa Thường và Nước Hoa Khô.", 223),
                new SktItem("skt_39", "Túi Thơm Đặc Biệt", "Dùng để chế tạo Nước Hoa Nồng Nàn.", 224),
                new SktItem("skt_40", "Nước hoa thường", "Dùng Xạ Hương và Túi Thơm chế tạo ra.", 225),
                new SktItem("skt_41", "Nước Hoa Khô", "Dùng Xạ Hương và Túi Thơm chế tạo ra.", 226),
                new SktItem("skt_42", "Nước Hoa Nồng Nàn", "Dùng Nước Hoa Thường, Nước Hoa Khô và Túi Thơm Đặc Biệt chế tạo ra.", 227),
            }),
            new SktMonth(11, "Tôn Sư Trọng Đạo", new[]
            {
                new SktItem("skt_43", "Túi Quà", "Dùng để chế tạo Hộp Quà Bạc và Hộp Quà Bạch Kim.", 228),
                new SktItem("skt_44", "Giấy Bạc", "Dùng để chế tạo Hộp Quà Bạc và Hộp Quà Bạch Kim.", 229),
                new SktItem("skt_45", "Thiệp Tôn Sư", "Dùng để chế tạo Hộp Quà Tôn Sư.", 230),
                new SktItem("skt_46", "Hộp Quà Bạc", "Dùng Túi Quà và Giấy Bạc tạo ra.", 231),
                new SktItem("skt_47", "Hộp Quà Bạch Kim", "Dùng Túi Quà và Giấy Bạc tạo ra.", 232),
                new SktItem("skt_48", "Hộp Quà Tôn sư", "Dùng Hộp Quà Bạc, Hộp Quà Bạch Kim và Thiệp Tôn Sư tạo ra.", 233),
            }),
            new SktMonth(12, "Giáng Sinh An Lành", new[]
            {
                new SktItem("skt_49", "Cây thông giáo hội", "Dùng để chế tạo Cây Thông An Lành và Cây Thông ấm áp.", 234),
                new SktItem("skt_50", "Vật Trang Trí", "Dùng để chế tạo Cây Thông An Lành và Cây Thông ấm áp.", 235),
                new SktItem("skt_51", "Ngôi Sao Giáng Sinh", "Dùng để chế tạo Cây Thông Giáng Sinh.", 236),
                new SktItem("skt_52", "Cây Thông An Lành", "Dùng Cây Thông và Vật Trang Trí tạo ra.", 237),
                new SktItem("skt_53", "Cây Thông ấm áp", "Dùng Cây Thông và Vật Trang Trí tạo ra.", 238),
                new SktItem("skt_54", "Cây Thông Giáng Sinh", "Dùng Cây Thông An Lành, Cây Thông ấm áp và Ngôi Sao Giáng Sinh tạo ra.", 239),
            }),
        };
    }
}
