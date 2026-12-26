// Sinh bởi Tools/Jx2Gen/gen_sukien.py, đừng sửa tay. Nguồn: monthly_head.lua, activity_item.txt của server JX2 (docs/thiet-ke/su-kien-thang.md).
namespace LacKiem.Data
{
    public static partial class SuKienThang
    {
        /// <summary>Mười hai bộ áo theo tháng dương lịch: tháng, tên sự kiện, sáu món (nguyên liệu 1, 2, 3, bánh A, B, C): khóa, tên, lời dẫn (thiết kế mục 5), ô atlas</summary>
        public static readonly SktMonth[] MONTHS =
        {
            new SktMonth(1, "Vui Tết Đoàn Viên", new[]
            {
                new SktItem("skt_55", "Lá Dong Dỏng", "Cao ráo, thon thả, đi đứng thướt tha. Gói bánh thì rách, đi thi hoa hậu thì đậu.", 168),
                new SktItem("skt_56", "Gạo Nếp Nhăn", "Ngâm lâu quá nên nhăn. Bà bán gạo bảo đó là dấu vết thời gian, tính thêm hai đồng.", 169),
                new SktItem("skt_57", "Đất Lành Heo Đậu", "Đất lành chim đậu, riêng chỗ này heo đậu. Đậu nằm dưới, heo nằm trên, cả hai đều không tự nguyện.", 170),
                new SktItem("skt_58", "Bánh Tét Quần", "Ăn một khoanh, khen ngon. Ăn hết đòn, nghe cái roạt sau lưng, từ đó đi đâu cũng đi lùi.", 171),
                new SktItem("skt_59", "Bánh Chưng Hửng", "Luộc mười hai canh giờ, bóc ra toàn lá là lá. Cả nhà nhìn nhau, đúng như tên bánh.", 172),
                new SktItem("skt_60", "Bánh Chưng Diện", "Nhân mười món, buộc lạt điều, thắt nơ đỏ. Đi chúc Tết mà bánh mặc đẹp hơn người xách.", 173),
            }),
            new SktMonth(2, "Phúc Lộc Đầu Xuân", new[]
            {
                new SktItem("skt_74", "Trái Cây Trái Nết", "Quả cam thì chua, quả chanh lại ngọt. Dạy mãi không được, đành đem đi chưng.", 174),
                new SktItem("skt_75", "Bút Sa Gà Chết", "Ký nhầm một nét là mất một con gà. Cả làng ăn chay ba tháng nay vì một ông hay ký.", 175),
                new SktItem("skt_76", "Hồng Bao Giờ Có", "Hỏi trong bao bao giờ có tiền. Bao bảo: đọc lại tên ta đi.", 176),
                new SktItem("skt_77", "Mâm Quả Tang", "Mâm năm quả còn bốn. Người đứng cạnh phồng má, lắc đầu lia lịa, nhất định không mở miệng.", 177),
                new SktItem("skt_78", "Câu Đối Phó", "Vế trên viết cả đêm, vế dưới ghi: như trên. Treo lên nhìn vẫn rất cân.", 178),
                new SktItem("skt_79", "Lì Xì Mẹ Giữ", "Mẹ bảo giữ hộ tới khi lớn. Năm nay ba mươi tám tuổi, mẹ nhìn một lượt rồi bảo còn bé.", 179),
            }),
            new SktMonth(3, "Quốc Sắc Thiên Hương", new[]
            {
                new SktItem("skt_80", "Hổ Phách Lối", "Làm nhựa cây ngàn năm, mới hóa ngọc hôm qua. Hôm nay gặp sỏi đã không thèm chào.", 180),
                new SktItem("skt_81", "Túi Xạ Lánh", "Đeo vào là đi chợ rất thoáng. Quanh người ba trượng không một bóng ai.", 181),
                new SktItem("skt_82", "Phụng Phịu Hương", "Xin phượng hoàng chút hương, nó dỗi ba ngày không gáy. Mùi thơm, thoảng chút hờn.", 182),
                new SktItem("skt_83", "Nước Hoa Khô Khan", "Xịt vào là ăn nói nhạt hẳn. Khen người ta đẹp mà nghe như đọc sổ nợ.", 183),
                new SktItem("skt_84", "Nước Hoa Tinh Tướng", "Có một giọt mà nằm trong lọ, lọ trong hộp, hộp trong rương. Muốn ngửi phải xin hẹn trước.", 184),
                new SktItem("skt_85", "Quốc Sắc Hắt Xì", "Đi tới đâu hoa nở tới đó, người hắt xì tới đó. Chim sa cá lặn, lặn để né mùi.", 185),
            }),
            new SktMonth(4, "Đại Lễ Pháo Hoa", new[]
            {
                new SktItem("skt_1", "Ngòi Chưa Kịp Chạy", "Người bán dặn đếm tới ba mới nổ. Người mua kể lại là nó nổ ở hai.", 186),
                new SktItem("skt_2", "Ống Phóng Đại", "Người bán thề bắn cao tới mặt trăng. Bắn thử thì cao tới nóc bếp, mà là bếp thấp.", 187),
                new SktItem("skt_3", "Thuốc Nổ Trọc Đầu", "Dặn đứng xa mười bước mà người đo chân ngắn. Từ đó đỡ hẳn tiền gội đầu.", 188),
                new SktItem("skt_4", "Pháo Hoa Mắt", "Xem phát đầu thấy ba mặt trăng. Xem phát thứ hai thì cúi chào cái cột đình.", 189),
                new SktItem("skt_5", "Pháo Bay Nhầm Nhà", "Nhắm thẳng lên trời, giữa đường rẽ trái. Hàng xóm đang ngủ thì thấy trời sáng trong bếp.", 190),
                new SktItem("skt_6", "Đại Pháo Cụt Mày", "Cả thành đứng dậy vỗ tay. Người châm ngòi cúi chào, hai hàng lông mày đã đi chào từ trước.", 191),
            }),
            new SktMonth(5, "Giải Nhiệt Ngày Hè", new[]
            {
                new SktItem("skt_7", "Đậu Vớt", "Rớt xuống ao, vớt lên vẫn tính là đậu. Cả họ mở tiệc ba ngày, dặn nhau đừng hỏi điểm.", 192),
                new SktItem("skt_8", "Đường Dài Ngựa Liếm", "Đường dài mới biết ngựa hay. Đường phèn mới biết ngựa hay liếm.", 193),
                new SktItem("skt_9", "Hạt Sen Hầu Mèo", "Làm sen cả đời, tưởng hóa hạt là được yên. Sáng ra mèo vẫn gọi dậy mở cửa.", 194),
                new SktItem("skt_10", "Chè Ba Phải", "Hỏi ngọt không thì gật, hỏi nhạt không cũng gật. Khuấy lên thì màu nào cũng đúng.", 195),
                new SktItem("skt_11", "Chè Dọn Bếp", "Trong bếp còn gì cho hết vào nồi. Bếp sạch bong, khách múc trúng cái nắp vung.", 196),
                new SktItem("skt_12", "Chè Quên Trả Thù", "Ghé ăn một bát rồi đi trả thù. Tới bát thứ sáu thì kẻ thù trả tiền giúp.", 197),
            }),
            new SktMonth(6, "Trở Về Tuổi Thơ", new[]
            {
                new SktItem("skt_13", "Diều Hâm", "Gió thổi đông thì bay tây, lặng gió lại vọt lên. Diều hâu gặp cũng nhường đường.", 198),
                new SktItem("skt_14", "Con Quay Xe", "Đang thắng thì quay đầu chạy về nhà. Hỏi vì sao, nó quay thêm vòng nữa.", 199),
                new SktItem("skt_15", "Sắt Vụn Thành Tinh", "Mua ở hàng đồng nát ba đồng, đem về biết kêu bíp. Hôm sau nó bíp đòi lương.", 200),
                new SktItem("skt_16", "Hộp Dỗ Trẻ Con", "Đưa ra là nín khóc. Cất đi là khóc to gấp đôi, nên người bán khuyên mua hai hộp.", 201),
                new SktItem("skt_17", "Hộp Dỗ Người Lớn", "Mua cho con mà con chưa được sờ. Bố đang kiểm tra an toàn, tuần này là tuần thứ ba.", 202),
                new SktItem("skt_18", "Thùng Trẻ Trâu", "Mở nắp là trẻ lại sáu mươi tuổi. Có trưởng lão chơi tới tối, về khóc đòi mẹ bế.", 203),
            }),
            new SktMonth(7, "Tuổi Học Trò", new[]
            {
                new SktItem("skt_19", "Bút Chép Phạt", "Viết mòn ba ngòi mà chỉ thuộc đúng một câu: con hứa lần sau không thế nữa.", 204),
                new SktItem("skt_20", "Tập Vở Kịch", "Thầy hỏi bài đâu, trò ôm bụng ngã lăn ra. Vở thì trắng tinh, kịch thì xuất sắc.", 205),
                new SktItem("skt_21", "Hoa Phượng Rớt Môn", "Hoa rớt một cánh, trò rớt một môn. Cuối mùa cây trụi lủi, trò xin học lại từ đầu.", 206),
                new SktItem("skt_22", "Kỷ Yếu Bóng Vía", "Tranh vẽ cả lớp ba mươi người, đếm ra ba mươi mốt. Ai cũng tưởng đó là bạn của người bên cạnh.", 207),
                new SktItem("skt_23", "Lưu Bút Đòi Nợ", "Trang nào cũng ghi mãi không quên bạn. Dòng dưới ghi luôn số tiền.", 208),
                new SktItem("skt_24", "Sổ Tay Mách Lẻo", "Ghi đủ ai ngủ gật, ai trèo tường, ai chép bài. Trang cuối ghi tên người đang đọc trộm.", 209),
            }),
            new SktMonth(8, "Thất Tịch Cầu Duyên", new[]
            {
                new SktItem("skt_25", "Nước Mắt Cá Sấu", "Nhãn đề nước mắt Chức Nữ. Ngửi thấy tanh, soi kỹ thấy trong lọ có cái răng.", 210),
                new SktItem("skt_26", "Hoa Trâu Ăn Dở", "Hái tặng nàng một bó, trâu ăn giúp một nửa. Trâu khen ngọt, nàng chưa khen gì.", 211),
                new SktItem("skt_27", "Cầu Quạ Kêu Ca", "Quạ khiêng cầu một đêm, than từ đầu cầu sang cuối cầu. Con nào cũng bảo mình khiêng chỗ nặng nhất.", 212),
                new SktItem("skt_28", "Quà Cày Ba Vụ", "Ngưu Lang cày ba vụ mới mua nổi. Vụ thứ tư cày trả nợ con trâu.", 213),
                new SktItem("skt_29", "Quà Gì Cũng Được", "Hỏi thích quà gì, nàng bảo gì cũng được. Mở ra, nàng bảo gì cũng được trừ cái này.", 214),
                new SktItem("skt_30", "Cơm Chó Uyên Ương", "Đôi uyên ương đút nhau ăn giữa chợ. Người độc thân đi ngang, chưa ăn gì mà no tới tối.", 215),
            }),
            new SktMonth(9, "Vui Hội Đêm Trăng", new[]
            {
                new SktItem("skt_31", "Bột Mì Nhân", "Thoa một lớp là trắng như mỹ nhân. Gặp mưa thì mỹ nhân thành bánh.", 216),
                new SktItem("skt_32", "Nhân Lúc Vắng Người", "Nhân lúc vắng người, nếm một thìa. Nhân lúc vẫn còn vắng, nếm hết nồi.", 217),
                new SktItem("skt_33", "Nhân Vô Thập Toàn", "Công thức mười vị, mẻ nào cũng thiếu một. Người xưa đã dặn trước rồi mà.", 218),
                new SktItem("skt_34", "Bánh Trung Bình", "Không ngon không dở, không to không nhỏ. Ăn xong không nhớ là đã ăn chưa.", 219),
                new SktItem("skt_35", "Bánh Đặc Như Gạch", "Đặc biệt ở chỗ rất đặc. Rơi trúng chân thì bánh không sao, chân nghỉ ba hôm.", 220),
                new SktItem("skt_36", "Bánh Thập Thò", "Trứng muối thập thò ngoài vỏ. Cắt tám miếng, tám người cùng nhìn đúng một miếng.", 221),
            }),
            new SktMonth(10, "Quốc Sắc Thiên Hương", new[]
            {
                new SktItem("skt_37", "Xạ Thủ Nhắm Mũi", "Bách phát bách trúng, cách ba dãy phố vẫn trúng mũi. Chưa có ai né kịp.", 222),
                new SktItem("skt_38", "Túi Thơm Quỹ Đen", "Lớp ngoài đựng hương, lớp trong đựng tiền. Vợ khen thơm, rồi khen luôn số tiền.", 223),
                new SktItem("skt_39", "Túi Thơm Vịt Quay", "Thêu đôi uyên ương suốt ba tháng. Đeo ra chợ, ai cũng hỏi vịt quay bao nhiêu một con.", 224),
                new SktItem("skt_40", "Nước Hoa Thường Thôi", "Hỏi thơm không, bảo thường thôi. Hỏi đắt không, bảo thường thôi, bán con trâu là đủ.", 225),
                new SktItem("skt_41", "Nước Hoa Khô Mực", "Lọ đẹp, nắp đẹp, mở ra thèm rượu. Đi dự tiệc, cả bàn hỏi ai đang nướng mực.", 226),
                new SktItem("skt_42", "Nước Hoa Nồng Nặc", "Người còn ở đầu phố, mùi đã vào nhà, ngồi uống với chủ được hai chén trà.", 227),
            }),
            new SktMonth(11, "Tôn Sư Trọng Đạo", new[]
            {
                new SktItem("skt_43", "Túi Quà Có Lòng", "Của ít lòng nhiều. Mở ra thấy của ít thật, ít tới mức chỉ còn lòng.", 228),
                new SktItem("skt_44", "Giấy Bạc Tình", "Mới gói thì lấp lánh thề thốt. Gói xong là bong, dán lại thì bảo hết duyên.", 229),
                new SktItem("skt_45", "Thiệp Sai Chính Tả", "Viết lời cảm ơn thầy dạy chữ. Thầy khoanh đỏ ba lỗi, cho bốn điểm, hẹn gặp phụ huynh.", 230),
                new SktItem("skt_46", "Quà Xin Qua Môn", "Kèm lời nhắn: con không có ý gì đâu ạ. Thầy đáp: thầy cũng vậy, mai thi lại.", 231),
                new SktItem("skt_47", "Hộp Soi Ngủ Gật", "Bóng như gương, thầy đặt ngay trên bàn. Từ đó hàng cuối không còn ai ngủ ngon.", 232),
                new SktItem("skt_48", "Thầy Không Nhận Đâu", "Thầy xua tay ba lần. Tới lần thứ tư thì không thấy hộp đâu, cũng không thấy thầy đâu.", 233),
            }),
            new SktMonth(12, "Giáng Sinh An Lành", new[]
            {
                new SktItem("skt_49", "Thông Cảm", "Cây hơi trụi, lá hơi vàng, dáng hơi nghiêng. Khách hỏi gì, người bán cũng chỉ đọc tên cây.", 234),
                new SktItem("skt_50", "Quả Châu Cắn Dở", "Tròn đỏ y như quả táo. Trên quả có dấu răng, trong đám đông có người đang che miệng.", 235),
                new SktItem("skt_51", "Sao Quả Tạ", "Treo trên ngọn cây thì rất đẹp. Rơi trúng đầu ai thì người đó hiểu vì sao có tên này.", 236),
                new SktItem("skt_52", "Thông Báo Nghỉ Lễ", "Dựng cây này trước cửa là khỏi cần nói. Sư phụ dựng từ mùng một, tới giờ chưa ai phải học.", 237),
                new SktItem("skt_53", "Thông Nóng Tính", "Treo nến cho ấm. Lúc đầu ấm, lúc sau nóng, lúc sau nữa thì cả xóm đi xách nước.", 238),
                new SktItem("skt_54", "Thông Minh Đột Xuất", "Treo trăm ngọn đèn, sáng dạ hơn cả người dựng. Hỏi gì cũng im, trông rất hiểu biết.", 239),
            }),
        };
    }
}
