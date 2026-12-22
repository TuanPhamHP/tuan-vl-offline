// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_horses.py
// Nguồn: catalog/rules/items/horse.json (bảng vật phẩm ngựa của client JX2). Lấy 81 ngựa thật (kiểu hiển thị 马..); bỏ thuyền,
//   kiệu, trang phục, binh khí cùng bảng. Lấy nguyên: tên, mô tả (bỏ thẻ màu), cấp yêu cầu, phái yêu cầu (mã 6 là Dương Gia),
//   bậc (tier), kiểu hiển thị (model và texture tra ở bảng hiển thị của client lúc nhập hình), icon lớn, giá gốc.
// Id là ma<particular> của JX2 (ổn định, save lưu id này). Số cân bằng ở MountRules.cs.
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>Một con thú cưỡi (dữ liệu gốc JX2, Mounts.ALL)</summary>
    public sealed class MountDef
    {
        public string Id, Name, Desc;
        /// <summary>Phái được cưỡi (SectId); null là phái nào cũng cưỡi được</summary>
        public string Sect;
        /// <summary>Cấp yêu cầu và bậc ngựa của JX2 (1 tới 4 là ngựa thường, 7 và 9 là ngựa quý)</summary>
        public double Lvl, Tier;
        /// <summary>Kiểu hiển thị JX2 (ví dụ "马02"): phần hình tra model, texture theo khóa này</summary>
        public string Model;
        /// <summary>Tên tranh icon lớn (Runtime: Resources/Icons/Mounts/&lt;Icon&gt;.png); thiếu tranh thì giao diện lấy tranh dự phòng</summary>
        public string Icon;
        /// <summary>Giá gốc của JX2: 100 là ngựa bán ở tiệm, 1 và 0 là ngựa thưởng; chỉ dùng để lọc hàng của thương nhân</summary>
        public double JxPrice;
    }

    public static partial class Mounts
    {
        /// <summary>Mọi thú cưỡi theo thứ tự của bảng gốc</summary>
        public static readonly List<MountDef> ALL = new List<MountDef>
        {
            new MountDef { Id = "ma10", Name = "Chiến mã sơ cấp_Dương Môn", Desc = "Loại chiến mã thông thường binh sĩ Dương gia thường sử dụng", Sect = "duonggia", Lvl = 10, Tier = 1, Model = "马02", Icon = "horse_07a0", JxPrice = 1 },
            new MountDef { Id = "ma22", Name = "Chiến mã cao cấp_Dương Môn", Desc = "Chiến mã cao cấp chuyên dụng của Dương Gia Tướng", Sect = "duonggia", Lvl = 30, Tier = 1, Model = "马04", Icon = "horse_09a0", JxPrice = 1 },
            new MountDef { Id = "ma23", Name = "Tướng quân chiến mã", Desc = "Tướng quân của Dương Gia thường cưỡi khi xuất chinh.", Sect = "duonggia", Lvl = 60, Tier = 3, Model = "马07", Icon = "horse_07a0", JxPrice = 1 },
            new MountDef { Id = "ma24", Name = "Nguyên soái chiến mã", Desc = "Loại ngựa chuyên dụng của Thống soái Dương Gia.", Sect = "duonggia", Lvl = 75, Tier = 4, Model = "马04", Icon = "horse_09a0", JxPrice = 1 },
            new MountDef { Id = "ma38", Name = "Lưu Vân Kỳ Lân Thú", Desc = "Chiến mã cao cấp Dương Môn, thân thể to lớn như thể có vòng mây quấn quanh, tung hoành trận mạc vô địch thủ, nghìn dặm truy phong", Sect = "duonggia", Lvl = 60, Tier = 4, Model = "马19", Icon = "horse_10a0", JxPrice = 1 },
            new MountDef { Id = "ma1", Name = "Xích Ký", Desc = "Loại ngựa thông thường, nhân sĩ Võ Lâm thường sử dụng.", Sect = null, Lvl = 1, Tier = 1, Model = "马02", Icon = "horse_07a0", JxPrice = 100 },
            new MountDef { Id = "ma2", Name = "Hoàng Ký", Desc = "Loại ngựa thông thường, nhân sĩ Võ Lâm thường sử dụng.", Sect = null, Lvl = 1, Tier = 1, Model = "马03", Icon = "horse_08a0", JxPrice = 100 },
            new MountDef { Id = "ma3", Name = "Hắc Ký", Desc = "Loại ngựa thông thường, nhân sĩ Võ Lâm thường sử dụng.", Sect = null, Lvl = 1, Tier = 1, Model = "马05", Icon = "horse_10a0", JxPrice = 100 },
            new MountDef { Id = "ma4", Name = "Bạch Ký", Desc = "Loại ngựa thông thường, nhân sĩ Võ Lâm thường sử dụng.", Sect = null, Lvl = 1, Tier = 1, Model = "马04", Icon = "horse_09a0", JxPrice = 100 },
            new MountDef { Id = "ma5", Name = "Hồng Tông mã", Desc = "Loại ngựa chuyên dùng trong chiến đấu", Sect = null, Lvl = 1, Tier = 2, Model = "马02", Icon = "horse_07a0", JxPrice = 100 },
            new MountDef { Id = "ma6", Name = "Hoàng Tông mã", Desc = "Loại ngựa chuyên dùng trong chiến đấu", Sect = null, Lvl = 1, Tier = 2, Model = "马03", Icon = "horse_08a0", JxPrice = 100 },
            new MountDef { Id = "ma7", Name = "Hắc Tông mã", Desc = "Loại ngựa chuyên dùng trong chiến đấu", Sect = null, Lvl = 1, Tier = 2, Model = "马05", Icon = "horse_10a0", JxPrice = 100 },
            new MountDef { Id = "ma8", Name = "Bạch Tông mã", Desc = "Loại ngựa chuyên dùng trong chiến đấu", Sect = null, Lvl = 1, Tier = 2, Model = "马04", Icon = "horse_09a0", JxPrice = 100 },
            new MountDef { Id = "ma9", Name = "Xích Thố", Desc = "Lữ Bố đã từng cưỡi.", Sect = null, Lvl = 1, Tier = 3, Model = "马07", Icon = "horse_07a0", JxPrice = 100 },
            new MountDef { Id = "ma11", Name = "Trảo Hoàng Phi Điện", Desc = "Tào Tháo đã từng cưỡi đi săn cùng Hán Hiến Đế.", Sect = null, Lvl = 1, Tier = 3, Model = "马08", Icon = "horse_08a0", JxPrice = 100 },
            new MountDef { Id = "ma12", Name = "Hốt Lôi Bác", Desc = "Các kỵ sĩ thường sử dụng, có thể chạy ròng rã 3 ngày không mệt mỏi.", Sect = null, Lvl = 1, Tier = 3, Model = "马10", Icon = "horse_10a0", JxPrice = 100 },
            new MountDef { Id = "ma13", Name = "Bộ Cảnh", Desc = "Loại ngựa tốt có nguồn gốc từ Mông Cổ, tốc độ như gió.", Sect = null, Lvl = 1, Tier = 3, Model = "马09", Icon = "horse_09a0", JxPrice = 100 },
            new MountDef { Id = "ma14", Name = "Tuyệt Địa", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương.", Sect = null, Lvl = 1, Tier = 4, Model = "马08", Icon = "horse_01a0", JxPrice = 100 },
            new MountDef { Id = "ma15", Name = "Phiêu Vũ", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương.", Sect = null, Lvl = 1, Tier = 4, Model = "马11", Icon = "horse_09a0", JxPrice = 100 },
            new MountDef { Id = "ma16", Name = "Bôn Tiêu", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương", Sect = null, Lvl = 1, Tier = 4, Model = "马14", Icon = "horse_07a0", JxPrice = 100 },
            new MountDef { Id = "ma17", Name = "Việt ảnh", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương.", Sect = null, Lvl = 1, Tier = 4, Model = "马08", Icon = "horse_01a0", JxPrice = 100 },
            new MountDef { Id = "ma18", Name = "Du Huy", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương.", Sect = null, Lvl = 1, Tier = 4, Model = "马09", Icon = "horse_01a0", JxPrice = 100 },
            new MountDef { Id = "ma19", Name = "Siêu Quang", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương.", Sect = null, Lvl = 1, Tier = 4, Model = "马13", Icon = "horse_10a0", JxPrice = 100 },
            new MountDef { Id = "ma20", Name = "Đằng Vụ", Desc = "Một trong 8 con tuấn mã của Chu Mục Vương.", Sect = null, Lvl = 1, Tier = 4, Model = "马12", Icon = "horse_08a0", JxPrice = 100 },
            new MountDef { Id = "ma34", Name = "Bạch Mã", Desc = "Bạch mã của tướng quân có chức vị trong Dương Gia tướng khi xuất chinh thường cưỡi", Sect = "duonggia", Lvl = 60, Tier = 3, Model = "马09", Icon = "horse_09a0", JxPrice = 1 },
            new MountDef { Id = "ma36", Name = "Vạn Lý Yên Vân Tráo", Desc = "Vạn Lý Yên Vân Tráo là thú cưỡi của Lý Nguyên Bá, con trai thứ ba của Lý Uyên. Mình đen giống như đám mấy đen quấn quanh người, có tốc độ và vẻ đẹp của gió.", Sect = null, Lvl = 80, Tier = 4, Model = "马19", Icon = "horse_10a0", JxPrice = 1 },
            new MountDef { Id = "ma37", Name = "Thích Tuyết Ô Truy", Desc = "Con ngựa nổi tiếng, hí ra lửa, mình đen móng trắng, thân hình tựa mây tuyết, cao ba tấc, dài một trượng, có sự uy nghiêm của Bá Vương giá lạnh.", Sect = null, Lvl = 60, Tier = 4, Model = "马19", Icon = "horse_10a0", JxPrice = 1 },
            new MountDef { Id = "ma39", Name = "Phù Dực", Desc = "Đại Uyển Thần Câu cao chín thước, dài mười trượng hơn, thân có kim cửu hoa giáp, chạy nhanh như gió.", Sect = null, Lvl = 1, Tier = 4, Model = "马20", Icon = "horse_10a0", JxPrice = 1 },
            new MountDef { Id = "ma40", Name = "Bạch Nghĩa", Desc = "Bắc Cương Thần Câu, cao chín thước, trắng như tuyết, lông thưa như con Kì Lân, tốc độ phi như tên bắn.", Sect = null, Lvl = 1, Tier = 4, Model = "马21", Icon = "horse_10a0", JxPrice = 1 },
            new MountDef { Id = "ma49", Name = "Bạch Nghĩa", Desc = "Bắc Cương Thần Câu, cao chín thước, trắng như tuyết, lông thưa như con Kì Lân, tốc độ phi như tên bắn.", Sect = null, Lvl = 1, Tier = 4, Model = "马21", Icon = "zhuanshenghorse3a0", JxPrice = 1 },
            new MountDef { Id = "ma50", Name = "Hiệp Dực", Desc = "Con ngựa nổi tiếng, hí ra lửa, mình đen móng trắng, thân hình tựa mây tuyết, cao ba tấc, dài một trượng, có sự uy nghiêm của Bá Vương giá lạnh.", Sect = null, Lvl = 1, Tier = 4, Model = "马22", Icon = "zhuanshenghorse2a0", JxPrice = 1 },
            new MountDef { Id = "ma51", Name = "Chiến Mã Nguyên Soái cao cấp", Desc = "Vua ban tặng thu cưỡi màu trắng cho chủ tướng Dương Gia", Sect = "duonggia", Lvl = 1, Tier = 4, Model = "马21", Icon = "zhuanshenghorse3a0", JxPrice = 1 },
            new MountDef { Id = "ma52", Name = "Chiến Mã Nguyên Soái cao cấp", Desc = "Vua ban tặng thu cưỡi màu đen cho chủ tướng Dương Gia", Sect = "duonggia", Lvl = 1, Tier = 4, Model = "马22", Icon = "zhuanshenghorse2a0", JxPrice = 1 },
            new MountDef { Id = "ma30015", Name = "Ô Vân Đạp Tuyết", Desc = "Ô Vân Đạp Tuyết, thân đen vó bạc, di chuyển tựa Tuyết Điểu Xuyên Vân, nhân vật sau khi chuyển sinh có thể cưỡi", Sect = null, Lvl = 110, Tier = 4, Model = "马19", Icon = "mahei", JxPrice = 0 },
            new MountDef { Id = "ma30016", Name = "Độc Giác Thú", Desc = "Độc Giác Thú, thần thú xinh đẹp thuần khiết, nhân vật sau khi chuyển sinh có thể cưỡi", Sect = null, Lvl = 110, Tier = 4, Model = "马20", Icon = "mabai", JxPrice = 0 },
            new MountDef { Id = "ma30031", Name = "Ô Vân Đạp Tuyết Bảo Bảo", Desc = "Ô Vân Đạp Tuyết Bảo Bảo", Sect = null, Lvl = 10, Tier = 4, Model = "马19", Icon = "mahei", JxPrice = 0 },
            new MountDef { Id = "ma30032", Name = "Độc Giác Thú Bảo Bảo", Desc = "Độc Giác Thú Bảo Bảo", Sect = null, Lvl = 10, Tier = 4, Model = "马20", Icon = "mabai", JxPrice = 0 },
            new MountDef { Id = "ma107", Name = "Thiên Lý Truy Phong(đỏ)", Desc = "Tần Thủy Hoàng Ngự Hạ Thần Cẩu Chi Thủ, chạy như gió đuổi.", Sect = null, Lvl = 10, Tier = 7, Model = "马24", Icon = "xxxxxxxa0", JxPrice = 0 },
            new MountDef { Id = "ma108", Name = "Thiên Lý Truy Phong(vàng)", Desc = "Tần Thủy Hoàng Ngự Hạ Thần Cẩu Chi Thủ, chạy như gió đuổi.", Sect = null, Lvl = 10, Tier = 7, Model = "马25", Icon = "xxxxxxxa0", JxPrice = 0 },
            new MountDef { Id = "ma109", Name = "Thiên Lý Truy Phong(đen)", Desc = "Tần Thủy Hoàng Ngự Hạ Thần Cẩu Chi Thủ, chạy như gió đuổi.", Sect = null, Lvl = 10, Tier = 7, Model = "马26", Icon = "xxxxxxxa0", JxPrice = 0 },
            new MountDef { Id = "ma103", Name = "Hổ Vằn", Desc = "Triệu hồi thú cưỡi Tuần Lộc", Sect = null, Lvl = 10, Tier = 7, Model = "马21", Icon = "horse_09a0", JxPrice = 0 },
            new MountDef { Id = "ma104", Name = "Vua Thú Vằn Trắng", Desc = "Triệu hồi thú cưỡi Kim Ngưu", Sect = null, Lvl = 10, Tier = 7, Model = "马22", Icon = "horse_10a0", JxPrice = 0 },
            new MountDef { Id = "ma110", Name = "Thiên Lý Truy Phong (Trắng)", Desc = "Tần Thủy Hoàng Ngự Hạ Thần Cẩu Chi Thủ, chạy như gió đuổi.", Sect = null, Lvl = 10, Tier = 7, Model = "马27", Icon = "xxxxxxxa0", JxPrice = 0 },
            new MountDef { Id = "ma111", Name = "Thanh Sương", Desc = "Ngựa quý Tây Vực, lông như sương tuyết.", Sect = null, Lvl = 10, Tier = 7, Model = "马30a", Icon = "x1a0", JxPrice = 0 },
            new MountDef { Id = "ma112", Name = "Thanh Sương (Đỏ)", Desc = "Ngựa quý Tây Vực, lông như sương tuyết.", Sect = null, Lvl = 10, Tier = 7, Model = "马28b", Icon = "x1a0", JxPrice = 0 },
            new MountDef { Id = "ma113", Name = "Thanh Sương (Lục)", Desc = "Ngựa quý Tây Vực, lông như sương tuyết.", Sect = null, Lvl = 10, Tier = 7, Model = "马28c", Icon = "x1a0", JxPrice = 0 },
            new MountDef { Id = "ma114", Name = "Kim Huy", Desc = "Ngựa quý Tây Vực, lông như ánh mặt trời.", Sect = null, Lvl = 10, Tier = 7, Model = "马29a", Icon = "x2a0", JxPrice = 0 },
            new MountDef { Id = "ma115", Name = "Kim Huy (Đỏ)", Desc = "Ngựa quý Tây Vực, lông như ánh mặt trời.", Sect = null, Lvl = 10, Tier = 7, Model = "马29b", Icon = "x2a0", JxPrice = 0 },
            new MountDef { Id = "ma116", Name = "Kim Huy (Lam)", Desc = "Ngựa quý Tây Vực, lông như ánh mặt trời.", Sect = null, Lvl = 10, Tier = 7, Model = "马29c", Icon = "x2a0", JxPrice = 0 },
            new MountDef { Id = "ma117", Name = "Lưu Quang", Desc = "Ngựa quý Tây Vực, tốc độ như chớp giật.", Sect = null, Lvl = 10, Tier = 7, Model = "马28a", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma118", Name = "Lưu Quang (Lam)", Desc = "Ngựa quý Tây Vực, tốc độ như chớp giật.", Sect = null, Lvl = 10, Tier = 7, Model = "马30b", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma119", Name = "Lưu Quang (Lục)", Desc = "Ngựa quý Tây Vực, tốc độ như chớp giật.", Sect = null, Lvl = 10, Tier = 7, Model = "马30c", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma121", Name = "Dương Sa", Desc = "Tiếng kêu tha thiết, vang vọng trời cao.", Sect = "duonggia", Lvl = 10, Tier = 7, Model = "马31a", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma122", Name = "Ngự Phong", Desc = "Ngân nga sáo thổi, rì rầm gió reo.", Sect = "duonggia", Lvl = 10, Tier = 7, Model = "马31b", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma123", Name = "Truy Điện", Desc = "Sấm chớp vụt qua, lục lạc liên hồi, nghìn dặm như mơ.", Sect = "duonggia", Lvl = 10, Tier = 7, Model = "马31c", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma124", Name = "Lưu Tinh", Desc = "ánh sao đầy đồng, yên bạc lấp lánh.", Sect = "duonggia", Lvl = 10, Tier = 7, Model = "马32a", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma125", Name = "Cô Nguyệt", Desc = "Nghìn dặm một mình, cưỡi gió đón trăng.", Sect = "duonggia", Lvl = 10, Tier = 7, Model = "马32b", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma126", Name = "Nhiếp Vân", Desc = "Yên bạc dây vàng, tiếng hí xung thiên.", Sect = "duonggia", Lvl = 10, Tier = 7, Model = "马32c", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma142", Name = "Chiếu Dạ Ngọc Sư Tử", Desc = "Bắc Cương Thần Câu, cao chín thước, trắng như tuyết, lông thưa như con Kì Lân, tốc độ phi như tên bắn.", Sect = null, Lvl = 10, Tier = 7, Model = "马20", Icon = "sizia0", JxPrice = 0 },
            new MountDef { Id = "ma143", Name = "Dương Môn Chiếu Dạ Ngọc Sư Tử", Desc = "Bắc Cương Thần Câu, cao chín thước, trắng như tuyết, lông thưa như con Kì Lân, tốc độ phi như tên bắn.", Sect = "duonggia", Lvl = 10, Tier = 4, Model = "马20", Icon = "sizia0", JxPrice = 0 },
            new MountDef { Id = "ma30114", Name = "Ô Vân Đạp Tuyết-Đẹp", Desc = "Ô Vân Đạp Tuyết, thân đen vó bạc, di chuyển tựa Tuyết Điểu Xuyên Vân, nhân vật sau khi chuyển sinh có thể cưỡi", Sect = null, Lvl = 110, Tier = 4, Model = "马19", Icon = "mahei", JxPrice = 0 },
            new MountDef { Id = "ma30115", Name = "Thú Một Sừng-Đẹp", Desc = "Độc Giác Thú, thần thú xinh đẹp thuần khiết, nhân vật sau khi chuyển sinh có thể cưỡi", Sect = null, Lvl = 110, Tier = 4, Model = "马20", Icon = "mabai", JxPrice = 0 },
            new MountDef { Id = "ma30130", Name = "Bé Ô Vân Đạp Tuyết-Đẹp", Desc = "Ô Vân Đạp Tuyết Bảo Bảo", Sect = null, Lvl = 10, Tier = 4, Model = "马19", Icon = "mahei", JxPrice = 0 },
            new MountDef { Id = "ma30131", Name = "Bé Thú Một Sừng-Đẹp", Desc = "Độc Giác Thú Bảo Bảo", Sect = null, Lvl = 10, Tier = 4, Model = "马20", Icon = "mabai", JxPrice = 0 },
            new MountDef { Id = "ma30201", Name = "Thiên Lý Truy Phong-Đẹp (Trắng)", Desc = "Tần Thủy Hoàng Ngự Hạ Thần Cẩu Chi Thủ, chạy như gió đuổi.", Sect = null, Lvl = 10, Tier = 7, Model = "马27", Icon = "xxxxxxxa0", JxPrice = 0 },
            new MountDef { Id = "ma30204", Name = "Lưu Quang-Đẹp", Desc = "Ngựa quý Tây Vực, tốc độ như chớp giật.", Sect = null, Lvl = 10, Tier = 7, Model = "马28a", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma30206", Name = "Lưu Quang-Đẹp (Lục)", Desc = "Ngựa quý Tây Vực, tốc độ như chớp giật.", Sect = null, Lvl = 10, Tier = 7, Model = "马30c", Icon = "x3a0", JxPrice = 0 },
            new MountDef { Id = "ma30208", Name = "Kim Huy (Đẹp)", Desc = "Ngựa quý Tây Vực, lông như ánh mặt trời.", Sect = null, Lvl = 10, Tier = 7, Model = "马29a", Icon = "x2a0", JxPrice = 0 },
            new MountDef { Id = "ma30209", Name = "Thanh Sương-Đẹp (Lục)", Desc = "Ngựa quý Tây Vực, lông như sương tuyết.", Sect = null, Lvl = 10, Tier = 7, Model = "马28c", Icon = "x1a0", JxPrice = 0 },
            new MountDef { Id = "ma245", Name = "Bão Nguyệt", Desc = "Ngựa quý của thiên tử, tên gọi là Bão Nguyệt.", Sect = null, Lvl = 10, Tier = 9, Model = "马17", Icon = "xxa0", JxPrice = 0 },
            new MountDef { Id = "ma246", Name = "Bão Nguyệt, độc quyền Dương Môn", Desc = "Ngựa quý của thiên tử, tên gọi là Bão Nguyệt. (Dành riêng cho Dương Môn)", Sect = "duonggia", Lvl = 10, Tier = 9, Model = "马17", Icon = "xxa0", JxPrice = 0 },
            new MountDef { Id = "ma247", Name = "Long Tương", Desc = "Ngựa nổi tiếng dũng mãnh, biệt hiệu là Long Tương.", Sect = null, Lvl = 10, Tier = 9, Model = "马15", Icon = "xxa0", JxPrice = 0 },
            new MountDef { Id = "ma248", Name = "Sư Tử Thông", Desc = "Ngựa quý của Đại Uyển, có biệt hiệu là Sư Tử Thông.", Sect = null, Lvl = 10, Tier = 9, Model = "马16", Icon = "xxxa0", JxPrice = 0 },
            new MountDef { Id = "ma249", Name = "Xích Long Câu", Desc = "Thân thể cường tráng, động tác nhanh nhẹn, gọi là Xích Long Câu.", Sect = null, Lvl = 10, Tier = 9, Model = "马18", Icon = "xxxa0", JxPrice = 0 },
            new MountDef { Id = "ma250", Name = "Long Tương (Dành riêng cho Dương Môn)", Desc = "Ngựa nổi tiếng dũng mãnh, biệt hiệu là Long Tương.(Dương Môn sử dụng có thể dùng kỹ năng)", Sect = "duonggia", Lvl = 10, Tier = 9, Model = "马15", Icon = "xxa0", JxPrice = 0 },
            new MountDef { Id = "ma251", Name = "Sư Tử Thông (Dành riêng cho Dương Môn)", Desc = "Ngựa quý của Đại Uyển, có biệt hiệu là Sư Tử Thông. (Dương Môn sử dụng có thể dùng kỹ năng)", Sect = "duonggia", Lvl = 10, Tier = 9, Model = "马16", Icon = "xxxa0", JxPrice = 0 },
            new MountDef { Id = "ma252", Name = "Xích Long Câu (Dành riêng cho Dương Môn)", Desc = "Thân thể cường tráng, động tác nhanh nhẹn, gọi là Xích Long Câu. (Dương Môn sử dụng có thể dùng kỹ năng)", Sect = "duonggia", Lvl = 10, Tier = 9, Model = "马18", Icon = "xxxa0", JxPrice = 0 },
            new MountDef { Id = "ma30247", Name = "Bão Nguyệt (Đẹp)", Desc = "Ngựa quý của thiên tử, tên gọi là Bão Nguyệt.", Sect = null, Lvl = 10, Tier = 9, Model = "马17", Icon = "xxa0", JxPrice = 0 },
            new MountDef { Id = "ma30248", Name = "Long Tương (Đẹp)", Desc = "Ngựa nổi tiếng dũng mãnh, biệt hiệu là Long Tương.", Sect = null, Lvl = 10, Tier = 9, Model = "马15", Icon = "xxa0", JxPrice = 0 },
            new MountDef { Id = "ma30249", Name = "Sư Tử Thông (Đẹp)", Desc = "Ngựa quý của Đại Uyển, có biệt hiệu là Sư Tử Thông.", Sect = null, Lvl = 10, Tier = 9, Model = "马16", Icon = "xxxa0", JxPrice = 0 },
            new MountDef { Id = "ma30250", Name = "Xích Long Câu (Đẹp)", Desc = "Thân thể cường tráng, động tác nhanh nhẹn, gọi là Xích Long Câu.", Sect = null, Lvl = 10, Tier = 9, Model = "马18", Icon = "xxxa0", JxPrice = 0 },
        };
    }
}
