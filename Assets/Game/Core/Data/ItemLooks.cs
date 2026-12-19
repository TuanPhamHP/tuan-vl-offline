// Port của src/data/item-looks.ts (sim/items.ts dùng BASE_LOOKS cho tên đồ). Bảng sinh từ literal của bản web.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public class ItemLook
    {
        public string Name;
        public string Desc;
        public string Art;
    }

    /// <summary>
    /// Dữ liệu hiển thị của một món hàng cửa hàng linh thạch (docs/thiet-ke/giao-dien/vat-pham-linh-thach.md mục 4): tên hiển thị,
    /// tên món trong hệ thống (cột "Món", hiện ở dòng "Loại" khi tên hiển thị là tên hài), lời dẫn, id tranh, phẩm chất 0..4.
    /// NoGrade: món "Thần binh màu", dùng màu --q4 nhưng không hiện nhãn "Thần binh" (quy tắc 11.26 của trang-bi.md).
    /// </summary>
    public class GoodsLook
    {
        public string Name, Kind, Desc, Art;
        public int Quality;
        public bool NoGrade;
    }

    /// <summary>
    /// Tên riêng, lời dẫn và tranh của đồ lớp nền (đồ sinh ngẫu nhiên), theo khóa `t&lt;bậc tranh&gt;_&lt;loại vũ khí hoặc ô&gt;`
    /// (docs/thiet-ke/giao-dien/trang-bi.md mục 5 và 6). Bậc tranh là lookTier trong sim/items.ts: 7 bậc theo tên bậc, mỗi bậc
    /// 10 cấp (t1 cấp 1 đến 9, t7 từ cấp 60). Tên và lời dẫn không đổi theo phẩm chất; phẩm chất chỉ đổi màu.
    /// Chỉ có các dòng chủ dự án đã duyệt. Khóa chưa có dòng thì món giữ tên ghép cũ; dòng chưa có `art` thì hiện icon ô cũ.
    /// </summary>
    public static class ItemLooks
    {
        /// <summary>Vũ khí phái đầu tiên, nhận lúc bái sư (cấp 10); đồ phái cấp dưới 10 hiếm gặp nên dùng chung dòng này. Các khóa của BASE_LOOKS trỏ chung object như bản web.</summary>
        static readonly JsMap<ItemLook> FIRST = new JsMap<ItemLook>
        {
            ["staff"] = new ItemLook { Name = "Cán Chổi Quét Chùa", Desc = "Tiểu sa di quét sân ba năm mới được tháo chổi ra làm côn. Lá trong sân chùa thì vẫn rụng đều." },
            ["whisk"] = new ItemLook { Name = "Phất Trần Đuổi Muỗi", Desc = "Lông đuôi ngựa buộc vào cán tre, vốn để phẩy bụi bàn thờ. Muỗi Nga Mi Sơn thì không sợ nó lắm." },
            ["crossbow"] = new ItemLook { Name = "Nỏ Bắn Chim Sẻ", Desc = "Trẻ con Thục Trung đứa nào cũng có một cái. Bắn chim sẻ thì trượt, bắn mông bạn cùng xóm thì rất trúng." },
            ["gu_blade"] = new ItemLook { Name = "Liềm Cắt Cỏ Độc", Desc = "Ở Vạn Độc Cốc, cắt cỏ cũng phải cẩn thận vì cỏ có thể cắn lại. Liềm này đã bị cắn ba lần." },
        };

        public static readonly JsMap<ItemLook> BASE_LOOKS = new JsMap<ItemLook>
        {
            // Bậc 1, cấp 1 đến 9: bộ Tân Thủ (mục 6)
            ["t1_short_staff"] = new ItemLook { Name = "Gậy Đuổi Gà", Desc = "Bà con trong thôn vẫn dùng để lùa gà về chuồng. Đập người thì hơi đau, đập gà thì gà chạy.", Art = "t1_short_staff" },
            ["t1_sword"] = new ItemLook { Name = "Kiếm Ghẻ", Desc = "Gỉ nhiều hơn sắt. Thợ rèn thề chém được đậu phụ, miễn là đậu phụ để qua đêm.", Art = "t1_sword" },
            ["t1_bow"] = new ItemLook { Name = "Cung Bắn Ruồi", Desc = "Cung tên thường dùng để bắn... ruồi. Một tên trúng, một tên trượt. :D", Art = "t1_bow" },
            ["t1_saber"] = new ItemLook { Name = "Đao Thái Hành", Desc = "Mượn tạm trong bếp quán trọ đầu làng. Chủ quán vẫn đang đi tìm.", Art = "t1_saber" },
            ["t1_helm"] = new ItemLook { Name = "Khăn Lau Mồ Hôi", Desc = "Buộc lên trán cho ra dáng cao thủ. Thật ra để mồ hôi khỏi chảy vào mắt lúc bị heo rừng đuổi.", Art = "t1_helm" },
            ["t1_armor"] = new ItemLook { Name = "Áo Vá Chín Chỗ", Desc = "Mỗi miếng vá là một lần ngã. Chủ cũ chưa kịp vá chỗ thứ mười đã bỏ nghề về quê cấy lúa.", Art = "t1_armor" },
            ["t1_boots"] = new ItemLook { Name = "Hài Chạy Làng", Desc = "Đế khâu mười lớp, chuyên dùng khi đánh không lại. Chạy nhanh hơn đi bộ, chậm hơn ngựa.", Art = "t1_boots" },
            ["t1_pendant"] = new ItemLook { Name = "Đá Cuội Tự Xưng Ngọc", Desc = "Nhặt dưới suối, người bán thề là ngọc bội gia truyền. Linh khí bên trong: không có. Lòng tin: đầy ắp.", Art = "t1_pendant" },
            ["t1_ring"] = new ItemLook { Name = "Nhẫn Đồng Hàng Chợ", Desc = "Mua một tặng một ở chợ phiên. Đeo lâu ngón tay xanh lè, coi như có chút ngũ hành Mộc.", Art = "t1_ring" },
            ["t1_staff"] = FIRST["staff"], ["t1_whisk"] = FIRST["whisk"], ["t1_crossbow"] = FIRST["crossbow"], ["t1_gu_blade"] = FIRST["gu_blade"],

            // Bậc 2, cấp 10 đến 19: Hắc Phong Lĩnh, vừa bái sư (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t2_staff"] = FIRST["staff"],
            ["t2_whisk"] = FIRST["whisk"],
            ["t2_crossbow"] = FIRST["crossbow"],
            ["t2_gu_blade"] = FIRST["gu_blade"],
            ["t2_sword"] = new ItemLook { Name = "Kiếm Mượn Chưa Trả", Desc = "Mượn của sư huynh ba ngày, nay đã ba tháng. Gặp lần nào sư huynh cũng hỏi thăm thanh kiếm trước, hỏi thăm người sau." },
            ["t2_short_staff"] = new ItemLook { Name = "Gậy Chăn Vịt", Desc = "Thằng bé chăn vịt đầu làng đổi lấy hai cái bánh bao. Vịt thì vẫn nghe tiếng nó hơn nghe tiếng gậy." },
            ["t2_bow"] = new ItemLook { Name = "Cung Phỉ Bỏ Lại", Desc = "Lột từ tay phỉ cung thủ Hắc Phong Lĩnh. Hắn bảo bắn trượt là tại cung, giờ tới lượt bạn thử xem." },
            ["t2_saber"] = new ItemLook { Name = "Đao Mổ Heo", Desc = "Lão đồ tể trong trấn dùng suốt mùa heo rừng tràn về. Rửa ba nước rồi vẫn còn thơm mùi lòng nướng." },
            ["t2_helm"] = new ItemLook { Name = "Nón Buộc Ba Quai", Desc = "Gió Hắc Phong Lĩnh mạnh tới mức phải buộc ba lớp quai. Đội vào khỏi lo bay nón, chỉ lo hơi khó thở." },
            ["t2_armor"] = new ItemLook { Name = "Áo Sói Gặm Dở", Desc = "Sói Hắc Phong Lĩnh gặm dở một vạt rồi bỏ đi. Chắc nó chê vải nhuộm chàm, hoặc chê người mặc." },
            ["t2_boots"] = new ItemLook { Name = "Giày Đinh Leo Đèo", Desc = "Đế đóng đinh sắt để bám dốc đèo. Lên dốc thì vững, xuống dốc thì lốp cốp như ngựa thồ." },
            ["t2_pendant"] = new ItemLook { Name = "Bùa Bình Thường", Desc = "Thầy đồ say rượu định viết chữ Bình An, lỡ tay viết thành Bình Thường. Đeo vào thì đúng là chẳng có gì lạ." },
            ["t2_ring"] = new ItemLook { Name = "Nhẫn Mếu", Desc = "Thổ phỉ đeo cho ra vẻ hung dữ, đầu lâu đúc bằng thiếc. Trời mưa thì đầu lâu nhỏ nước như đang khóc." },

            // Bậc 3, cấp 20 đến 29: Cổ Mộ Hoang (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t3_staff"] = new ItemLook { Name = "Đòn Gánh Nước Chùa", Desc = "Chú tiểu gánh nước lên núi mỗi sáng bằng cây đòn này. Đánh thổ phỉ cũng đau, chỉ thấy thiêu thiếu hai cái thùng." },
            ["t3_whisk"] = new ItemLook { Name = "Phất Trần Lông Gà", Desc = "Hết lông đuôi ngựa, sư tỷ nhổ tạm lông gà nhét vào. Phẩy một cái sạch bụi, phẩy hai cái bay luôn mấy sợi lông." },
            ["t3_crossbow"] = new ItemLook { Name = "Nỏ Thổ Phỉ Sửa Lại", Desc = "Nhặt từ tay thổ phỉ Hắc Phong Lĩnh, thợ rèn Thiết Ngưu sửa lại. Ông bảo bắn được, chứ không bảo bắn trúng." },
            ["t3_gu_blade"] = new ItemLook { Name = "Đao Mổ Cóc", Desc = "Đao nhỏ dùng mổ cóc lấy nhựa độc. Cóc thì không vui, chủ đao cũng không vui lắm vì ngứa tay ba ngày." },
            ["t3_sword"] = new ItemLook { Name = "Kiếm Gỗ Đào Trừ Tà", Desc = "Thầy pháp dưới trấn bán kèm lá bùa, thề cương thi thấy là chạy. Cương thi Cổ Mộ Hoang chưa nghe lời thề ấy." },
            ["t3_short_staff"] = new ItemLook { Name = "Gậy Dọa Ma", Desc = "Ông canh mộ gõ gậy suốt đêm để dọa ma. Ma chưa thấy sợ, ông thì đã xin nghỉ việc từ hôm qua." },
            ["t3_bow"] = new ItemLook { Name = "Cung Bắn Đại", Desc = "Cổ Mộ tối om, thấy gì động là bắn. Trúng ma thì ít, trúng bia mộ thì nhiều, nên phải thắp nhang xin lỗi." },
            ["t3_saber"] = new ItemLook { Name = "Đao Chém Gió", Desc = "Chủ cũ kể đao này từng chém bay đầu Thi Vương. Thi Vương vẫn còn nguyên đầu, câu chuyện thì mỗi ngày một dài." },
            ["t3_helm"] = new ItemLook { Name = "Nón Bù Nhìn", Desc = "Lấy từ con bù nhìn ở ruộng cạnh nghĩa địa. Quạ thì hết sợ, cương thi thì tưởng là đồng bọn." },
            ["t3_armor"] = new ItemLook { Name = "Áo Chẽn Da Hơi Chật", Desc = "May cho người gầy hơn, mặc vào phải hóp bụng suốt trận. Được cái đứng yên thì trông rất oai." },
            ["t3_boots"] = new ItemLook { Name = "Hài Nhón Gót", Desc = "Qua nghĩa địa phải nhón gót cho người dưới mộ khỏi thức. Họ vẫn thức, nhưng ít ra cũng không trách." },
            ["t3_pendant"] = new ItemLook { Name = "Tỏi Hộ Mệnh", Desc = "Một tép tỏi xâu dây đỏ, nghe đồn trừ tà. Cương thi chưa thấy chạy, chỉ thấy bằng hữu đứng xa ba bước." },
            ["t3_ring"] = new ItemLook { Name = "Nhẫn Ma Đòi", Desc = "Nhặt trong mộ hoang, đeo vào đêm nào cũng mơ có người đòi lại. Sáng ra nhẫn vẫn còn, chỉ có giấc ngủ là mất." },

            // Bậc 4, cấp 30 đến 39: Hàn Băng Cốc (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t4_staff"] = new ItemLook { Name = "Côn Tay Đồng Nhân", Desc = "Gãy ra từ tay một pho tượng Đồng Nhân Trận. Tượng vẫn đứng luyện tiếp, chỉ là hơi thiếu tay." },
            ["t4_whisk"] = new ItemLook { Name = "Phất Trần Mây Phủ", Desc = "Treo trên đỉnh Nga Mi mười năm, sợi nào cũng ướt mây. Phẩy nhẹ thì mát, phẩy mạnh thì người đối diện hắt hơi." },
            ["t4_crossbow"] = new ItemLook { Name = "Nỏ Đường Gia F1", Desc = "Hàng thử của Đường Gia Bảo, bị loại vì lên dây kêu to quá. Kẻ địch nghe từ xa, nhưng nghe thấy chưa chắc đã tránh kịp." },
            ["t4_gu_blade"] = new ItemLook { Name = "Đao Hết Rượu", Desc = "Ngâm trong vò rượu rắn ba năm cho có khí thế. Rượu thì sư huynh lỡ uống mất, may mà đao vẫn còn." },
            ["t4_sword"] = new ItemLook { Name = "Kiếm Xách Ấm", Desc = "Rơi ở Hàn Băng Cốc một đêm, sáng ra phải đun nước sôi mới rút khỏi vỏ. Từ đó chủ cũ đi đâu cũng xách ấm." },
            ["t4_short_staff"] = new ItemLook { Name = "Gậy Bỏ Cuộc", Desc = "Khách leo Hàn Băng Cốc bỏ lại sau lần trượt chân thứ tám. Gậy không gãy, chỉ có lòng người là gãy." },
            ["t4_bow"] = new ItemLook { Name = "Cung Cho Có", Desc = "Băng Cung toàn dùng kiếm, cây cung này chỉ treo ở cổng cho đúng tên. Treo hai mươi năm chưa ai lên dây." },
            ["t4_saber"] = new ItemLook { Name = "Đao Nấu Cơm", Desc = "Dân Hàn Băng Cốc dùng để chẻ băng lấy nước nấu cơm. Chẻ băng quen tay rồi, chẻ kẻ cướp cũng không khác mấy." },
            ["t4_helm"] = new ItemLook { Name = "Mũ Chặt Chém", Desc = "Mua ở cửa Hàn Băng Cốc với giá gấp ba ngoài trấn. Người bán bảo rét thì phải chịu, hoặc là chịu giá." },
            ["t4_armor"] = new ItemLook { Name = "Lụa Bố Đời", Desc = "Thương nhân Chu Phúc thề là lụa Đông Đô. Giặt một lần mới biết là vải bố, được cái mặc vẫn ấm." },
            ["t4_boots"] = new ItemLook { Name = "Hài Ngã Đẹp", Desc = "Đế quấn dây gai cho khỏi trượt trên băng. Ngã thì vẫn ngã, nhưng ngã có tư thế hơn." },
            ["t4_pendant"] = new ItemLook { Name = "Ngọc Lạnh Lùng", Desc = "Cục băng Hàn Băng Cốc bọc bạc, ba mùa hè chưa tan. Người ta đồn là ngọc, nó cũng chẳng buồn cãi." },
            ["t4_ring"] = new ItemLook { Name = "Nhẫn Tình Tan", Desc = "Hà hơi vào là đóng một lớp sương. Đệ tử Băng Cung dùng để viết thư tình, viết xong thì chữ tan." },

            // Bậc 5, cấp 40 đến 49: cuối Hàn Băng Cốc, đầu Huyết Liên Đàn; chưa có linh mạch (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t5_staff"] = new ItemLook { Name = "Côn Gõ Mõ", Desc = "Một đầu gõ mõ tụng kinh, một đầu gõ kẻ xấu. Sư phụ chỉ dặn một câu: đừng cầm nhầm đầu." },
            ["t5_whisk"] = new ItemLook { Name = "Phất Trần Tiễn Khách", Desc = "Sư thái phẩy một cái là khách lạ tự xuống núi. Ba mươi năm chưa ai hiểu vì sao, chỉ biết là rất hiệu quả." },
            ["t5_crossbow"] = new ItemLook { Name = "Nỏ Bảo Hành", Desc = "Đường Gia Bảo bảo hành ba năm, hỏng một ly đổi cả cây. Chưa ai đổi được, vì đường lên Đường Gia Bảo dài hơn ba năm." },
            ["t5_gu_blade"] = new ItemLook { Name = "Đao Ngủ Đông", Desc = "Cổ trùng trong rãnh đao ngủ đông từ lúc lên Hàn Băng Cốc. Chủ đao gọi mãi không dậy, đành tự chém lấy." },
            ["t5_sword"] = new ItemLook { Name = "Kiếm Thong Thả", Desc = "Múa chậm như Thái Cực, đánh cũng chậm như Thái Cực. Kẻ địch đứng xem hết bài mới nhớ ra là đang đánh nhau." },
            ["t5_short_staff"] = new ItemLook { Name = "Gậy Lão Tân Thủ", Desc = "Bốn mươi cấp vẫn chưa chịu bái sư. Sứ giả Tịch Phong lần nào gặp cũng thở dài, rồi kiên nhẫn giới thiệu lại từ đầu." },
            ["t5_bow"] = new ItemLook { Name = "Cung Tự Học", Desc = "Không thầy dạy nên học bắn bằng cách nhìn người khác bắn trượt. Ba năm sau trượt cũng rất có phong cách." },
            ["t5_saber"] = new ItemLook { Name = "Đao Trả Góp", Desc = "Mua của Chu Phúc, trả góp ba mươi kỳ. Mới trả được hai kỳ đao đã mẻ, còn nợ thì vẫn sắc như mới." },
            ["t5_helm"] = new ItemLook { Name = "Mũ Giả Điếc", Desc = "Che kín hai tai cho khỏi rét, khỏi nghe luôn tiếng sư phụ gọi. Đội vào là được yên thân cả buổi chiều." },
            ["t5_armor"] = new ItemLook { Name = "Áo Mẹ Dặn", Desc = "Mẹ khâu thêm lớp bông bên trong, dặn đi đâu cũng phải mặc. Giang hồ cười chê, nhưng mẹ thì không bao giờ sai." },
            ["t5_boots"] = new ItemLook { Name = "Hài Hữu Ngân", Desc = "Sách võ dạy đạp tuyết vô ngân, đi không để dấu. Đôi này để dấu sâu ba tấc, ai đuổi theo cũng rất tiện." },
            ["t5_pendant"] = new ItemLook { Name = "Ngọc Cầm Đồ", Desc = "Ba đời cầm đồ rồi chuộc lại, lần nào tiệm cũng định giá thấp hơn lần trước. Chủ nhân đành giữ luôn cho đỡ buồn." },
            ["t5_ring"] = new ItemLook { Name = "Nhẫn Cưới Hụt", Desc = "Định cầu hôn bằng chiếc nhẫn này, nhưng người ta đã bái sư Nga Mi. Giờ đeo để nhớ, và để đấm cho đau." },

            // Bậc 6, cấp 50 đến 59: Huyết Liên Đàn; linh mạch bắt đầu có trên đồ (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t6_staff"] = new ItemLook { Name = "Côn Hỏi Thăm", Desc = "Gõ đầu hộ pháp Huyết Liên nhiều tới mức mẻ cả đầu côn. Đầu hộ pháp thì khỏi phải kể." },
            ["t6_whisk"] = new ItemLook { Name = "Phất Trần Mách Lẻo", Desc = "Bện từ dây đàn linh thạch cũ của Nga Mi, phẩy lên còn ngân khe khẽ. Sư thái nghe là biết ai lấy trộm đàn." },
            ["t6_crossbow"] = new ItemLook { Name = "Nỏ Đòi Khen", Desc = "Báng khắc linh mạch, lên dây xong tự kêu tách một tiếng như đòi khen. Đường Môn gọi đó là tiện lợi." },
            ["t6_gu_blade"] = new ItemLook { Name = "Đao Đừng Hỏi", Desc = "Sống đao có rãnh nhỏ cho cổ trùng làm tổ, đêm nào cũng sáng xanh lấm tấm. Đừng hỏi chúng ăn gì." },
            ["t6_sword"] = new ItemLook { Name = "Kiếm Chữ Nhất", Desc = "Mũi kiếm khắc linh mạch, vạch lên không trung được một nét sáng. Đệ tử mới vẽ được chữ Nhất, còn bị chê nét run." },
            ["t6_short_staff"] = new ItemLook { Name = "Gậy Chìa Khóa", Desc = "Giáo đồ Huyết Liên dùng để chèn cửa đá cho khỏi sập. Từ ngày mất gậy, cả đàn ra vào phải gõ cửa." },
            ["t6_bow"] = new ItemLook { Name = "Cung Màu Gỗ", Desc = "Gỗ cây phong trong rừng lá đỏ, vân đỏ như sen máu. Người bán thề đó là màu gỗ, không phải màu gì khác." },
            ["t6_saber"] = new ItemLook { Name = "Đao Sạch Sẽ", Desc = "Thu từ giáo đồ Huyết Liên, đã rửa bảy lần nước sông Lạc Hà. Sông vốn quen đỏ rồi, chẳng ai để ý." },
            ["t6_helm"] = new ItemLook { Name = "Mũ Coong", Desc = "Dày hai đốt ngón tay, bị gõ trúng chỉ nghe coong một tiếng. Tiếng ấy vang trong đầu tới tận tối." },
            ["t6_armor"] = new ItemLook { Name = "Giáp Báo Động", Desc = "Từng vảy sắt khâu bằng tay, đi một bước kêu lẻng xẻng một tiếng. Muốn đánh lén thì xin cởi ra trước." },
            ["t6_boots"] = new ItemLook { Name = "Ủng Mặc Kệ", Desc = "Lá rụng trong rừng ngập tới đầu gối, không có ủng thì chẳng biết dưới chân là gì. Có ủng rồi cũng chẳng muốn biết." },
            ["t6_pendant"] = new ItemLook { Name = "Bùa Về Nhà", Desc = "Dân Lạc Hà khắc sen trắng tặng người đi phá Huyết Liên Đàn. Sen trắng hay sen đỏ, miễn người đeo về được." },
            ["t6_ring"] = new ItemLook { Name = "Nhẫn Kiểm Định", Desc = "Lột từ ngón tay hộ pháp Huyết Liên. Thợ rèn Thiết Ngưu gõ thử ba lần, bảo là ngọc đỏ thường, không phải thứ kia." },

            // Bậc 7, từ cấp 60: chương 2, linh quang (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t7_staff"] = new ItemLook { Name = "Côn Soi Ếch", Desc = "Thân côn quấn tràng hạt linh thạch, vung lên là Phật quang sáng rực. Phương trượng dặn đừng mang đi soi ếch." },
            ["t7_whisk"] = new ItemLook { Name = "Phất Trần Đèn Hội", Desc = "Nghìn sợi linh thạch kéo mảnh như tơ, phẩy một cái thành dải sáng. Sư thái nhắc đây là phất trần, không phải đèn hội." },
            ["t7_crossbow"] = new ItemLook { Name = "Nỏ Họ Đường", Desc = "Hàng thật Đường Gia Bảo, linh quang chạy dọc dây như nước. Hàng giả ngoài chợ Đông Đô thì khắc chữ Đướng." },
            ["t7_gu_blade"] = new ItemLook { Name = "Đao Cho Thuê", Desc = "Nghìn con cổ trùng ở trong lưỡi đao, vung lên là cả đàn sáng xanh. Tiền nhà trả bằng linh thạch vụn, chưa trễ ngày nào." },
            ["t7_sword"] = new ItemLook { Name = "Kiếm Đỡ Tốn Dầu", Desc = "Linh mạch nghìn nét chạy dọc lưỡi, rút ra là sáng cả con hẻm. Từ ngày có kiếm, chủ nhân chưa mua dầu đèn lần nào." },
            ["t7_short_staff"] = new ItemLook { Name = "Gậy Chưa Có Phép", Desc = "Đầu gậy khắc một vòng linh mạch, đi phố đêm Đông Đô khỏi cần đèn. Lính tuần thì hay hỏi giấy phép." },
            ["t7_bow"] = new ItemLook { Name = "Cung Mất Mặt", Desc = "Dây cung kéo từ sợi linh thạch, bắn đêm để lại một vệt sáng dài. Bắn trượt thì cả phố cùng thấy." },
            ["t7_saber"] = new ItemLook { Name = "Đao Gọi Món", Desc = "Thợ Đông Đô khắc linh mạch dọc sống đao, sáng như biển hiệu tửu lâu. Đã có người đứng trước đao để gọi món." },
            ["t7_helm"] = new ItemLook { Name = "Mũ Sáng Dạ", Desc = "Vành mũ khắc linh mạch Thiên Cơ, đội vào ai cũng thấy đầu óc sáng ra. Theo nghĩa đen, đi đêm nhìn rõ từ đầu phố." },
            ["t7_armor"] = new ItemLook { Name = "Giáp Bị Trả Giá", Desc = "Từng vảy khắc linh mạch, chân khí chạy qua là ánh vàng từ cổ tới chóp đuôi. Đứng giữa chợ đêm bị hỏi giá mấy lần." },
            ["t7_boots"] = new ItemLook { Name = "Hài Dẫn Đường", Desc = "Đế khắc linh mạch, mỗi bước để lại một dấu chân sáng mờ. Tiện cho bằng hữu đi theo, càng tiện cho kẻ thù." },
            ["t7_pendant"] = new ItemLook { Name = "Ngọc Thật Đấy", Desc = "Lần này là linh thạch thật, linh quang không lẫn đi đâu được. Người bán vẫn là người bán cũ, lần này khỏi cần thề." },
            ["t7_ring"] = new ItemLook { Name = "Nhẫn Thất Linh", Desc = "Sợi linh mạch nhỏ như sợi tóc quấn bảy vòng quanh nhẫn. Đeo vào thấy ngón tay hơi ấm, còn túi tiền thì lạnh hẳn." },
        };

        /// <summary>
        /// Hàng của Linh Phường, Thiên Khố và hai icon tiền, khóa là id tranh (vat-pham-linh-thach.md mục 4). Tên và lời dẫn chép nguyên
        /// từ tài liệu thiết kế, đừng sửa ở đây. Chỉ là dữ liệu hiển thị; món nào bán ở đâu, giá bao nhiêu thì ở Data/Shops.cs.
        /// </summary>
        public static readonly JsMap<GoodsLook> GOODS_LOOKS = new JsMap<GoodsLook>
        {
            ["tu_chan_yeu_quyet"] = new GoodsLook { Name = "Tu Chân Yếu Quyết", Kind = "Tu Chân Yếu Quyết", Desc = "Tâm đắc của tiền bối chép tay. Chữ xấu tới mức đọc hết một cuốn đã là một lần tu luyện.", Art = "tu_chan_yeu_quyet", Quality = 1 },
            ["tieu_nhan_sam"] = new GoodsLook { Name = "Tiểu Nhân Sâm", Kind = "Tiểu Nhân Sâm", Desc = "Sâm non còn ngái ngủ. Ăn vào luyện công nhanh gấp đôi, nó thì ngủ tiếp trong bụng bạn.", Art = "tieu_nhan_sam", Quality = 1 },
            ["dai_nhan_sam"] = new GoodsLook { Name = "Đại Nhân Sâm", Kind = "Đại Nhân Sâm", Desc = "Sâm già ngồi thiền trăm năm, tự thấy mình đắc đạo. Ăn vào luyện nhanh gấp bốn, kèm cảm giác bị phán xét.", Art = "dai_nhan_sam", Quality = 2 },
            ["vo_ngan_thuy"] = new GoodsLook { Name = "Vô Ngấn Thủy", Kind = "Vô Ngấn Thủy", Desc = "Nước suối nửa đen như mực, nửa đỏ như máu. Rửa Yếu Quyết sạch tới mức nó quên luôn mình từng tồn tại.", Art = "vo_ngan_thuy", Quality = 3 },
            ["nu_oa_tinh_thach"] = new GoodsLook { Name = "Nữ Oa Tinh Thạch", Kind = "Nữ Oa Tinh Thạch", Desc = "Tương truyền là đá vá trời còn sót lại. Tháo Yếu Quyết thì êm, còn vá trời thì chưa ai dám thử.", Art = "nu_oa_tinh_thach", Quality = 4, NoGrade = true },
            ["manh_mat_tich"] = new GoodsLook { Name = "Bí Kíp Gói Xôi", Kind = "Mảnh mật tịch", Desc = "Một trang bí kíp bị xé ra gói xôi. Vết mỡ che mất đúng chiêu cuối.", Art = "manh_mat_tich", Quality = 1 },
            ["loi_tai_thiet"] = new GoodsLook { Name = "Lõi Tái Thiết", Kind = "Lõi Tái Thiết", Desc = "Tám múi ngọc tự rời ra rồi ghép lại. Dùng để tẩy tiềm năng, xong lại tự hỏi sao lúc đầu cộng như thế.", Art = "loi_tai_thiet", Quality = 2 },
            ["bua_x2_kn"] = new GoodsLook { Name = "Bùa Học Vẹt", Kind = "Bùa nhân đôi kinh nghiệm 1 giờ", Desc = "Dán lên trán thì đánh một con nhớ bằng hai. Hết một canh giờ là quên sạch, kể cả tên mình.", Art = "bua_x2_kn", Quality = 1 },
            ["bua_may_man"] = new GoodsLook { Name = "Bùa Mèo Vẫy", Kind = "Bùa May Mắn tạm thời", Desc = "Túi bùa có móng mèo vàng vẫy vẫy. Đeo vào thì đồ rơi nhiều hơn, mèo nhà bên thì xui hơn.", Art = "bua_may_man", Quality = 1 },
            ["da_cuong_hoa_cao"] = new GoodsLook { Name = "Đá Mẻ Búa", Kind = "Đá cường hóa bậc cao", Desc = "Linh thạch nung chảy rồi đông lại trong khuôn sắt. Thợ rèn gõ ba ngày không mẻ, đầu búa thì mẻ.", Art = "da_cuong_hoa_cao", Quality = 2 },
            ["bua_bao_ho"] = new GoodsLook { Name = "Bùa Khỏi Khóc", Kind = "Bùa bảo hộ cường hóa", Desc = "Dán lên đồ trước khi cường hóa: thất bại thì đồ không vỡ, chỉ thợ rèn vỡ mộng.", Art = "bua_bao_ho", Quality = 2 },
            ["giay_giam_dinh"] = new GoodsLook { Name = "Kính Lúp Thầy Bói", Kind = "Giấy giám định cao cấp", Desc = "Soi một lượt là biết đồ thật hay đồ chợ. Thầy bói đầu trấn mượn mãi không trả.", Art = "giay_giam_dinh", Quality = 2 },
            ["mo_rong_tui"] = new GoodsLook { Name = "Túi Không Đáy Lắm", Kind = "Mở rộng túi", Desc = "Khâu thêm một ngăn bên hông. Nhét được nhiều hơn, còn tìm đồ thì lâu hơn hẳn.", Art = "mo_rong_tui", Quality = 1 },
            ["mo_rong_ruong"] = new GoodsLook { Name = "Rương Đẻ Ngăn", Kind = "Mở rộng rương", Desc = "Mở nắp ra thì thấy thêm một ngăn kéo. Chẳng ai biết nó mọc ra từ lúc nào.", Art = "mo_rong_ruong", Quality = 1 },
            ["ngu_hanh_kim"] = new GoodsLook { Name = "Kim Thạch Chói Mắt", Kind = "Ngũ hành thạch hệ Kim", Desc = "Đặt dưới nắng trưa là cả trấn phải nheo mắt. Người bán đeo khăn bịt mắt từ sáng.", Art = "ngu_hanh_kim", Quality = 3 },
            ["ngu_hanh_moc"] = new GoodsLook { Name = "Mộc Thạch Nảy Mầm", Kind = "Ngũ hành thạch hệ Mộc", Desc = "Để quên trong túi ba ngày là mọc rễ ra ngoài. Tưới thêm thì thành chậu cảnh.", Art = "ngu_hanh_moc", Quality = 3 },
            ["ngu_hanh_thuy"] = new GoodsLook { Name = "Thủy Thạch Ướt Túi", Kind = "Ngũ hành thạch hệ Thủy", Desc = "Lúc nào cũng rịn nước, nên cất riêng xa giấy bùa. Mùa hè thì đem ra chườm trán.", Art = "ngu_hanh_thuy", Quality = 3 },
            ["ngu_hanh_hoa"] = new GoodsLook { Name = "Hỏa Thạch Bỏng Tay", Kind = "Ngũ hành thạch hệ Hỏa", Desc = "Cầm một lúc thì ấm tay, cầm lâu nữa thì phải gọi đại phu.", Art = "ngu_hanh_hoa", Quality = 3 },
            ["ngu_hanh_tho"] = new GoodsLook { Name = "Thổ Thạch Nặng Nề", Kind = "Ngũ hành thạch hệ Thổ", Desc = "Nhỏ bằng nắm tay mà nặng như bao gạo. Ai cầm lên cũng tưởng mình vừa yếu đi.", Art = "ngu_hanh_tho", Quality = 3 },
            ["manh_loi_luan_hoi"] = new GoodsLook { Name = "Mảnh Lõi Luân Hồi", Kind = "Mảnh Lõi Luân Hồi", Desc = "Một mảnh vỡ chứa cả dải sao thu nhỏ. Gom đủ mười mảnh mới ghép thành lõi, gom chín thì ngồi khóc.", Art = "manh_loi_luan_hoi", Quality = 3 },
            ["loi_luan_hoi"] = new GoodsLook { Name = "Lõi Luân Hồi", Kind = "Lõi Luân Hồi", Desc = "Trong lõi là một vòng sinh tử xoay mãi. Người dùng để trùng sinh, người không dùng thì ngắm cả đêm.", Art = "loi_luan_hoi", Quality = 4, NoGrade = true },
            ["linh_thach"] = new GoodsLook { Name = "Linh thạch", Kind = "Linh thạch (tiền)", Desc = "Linh thạch nguyên khối, sáng tới mức cất trong túi thì túi cũng phát sáng.", Art = "linh_thach", Quality = 2 },
            ["linh_thach_khoa"] = new GoodsLook { Name = "Linh thạch khóa", Kind = "Linh thạch khóa (tiền)", Desc = "Linh thạch đã bị Linh Phường đóng đai. Vẫn quý, chỉ là không chịu theo ai khác.", Art = "linh_thach_khoa", Quality = 1 },
            // Đan ủy thác (chủ dự án thêm 19/12/2026): tên, lời dẫn, tranh của agent thiết kế. Dòng công dụng nằm ở Shops.UseLine
            ["bach_cau_hoan"] = new GoodsLook { Name = "Bạch Câu Hoàn", Kind = "Bạch Câu Hoàn", Desc = "Uống xong ngủ một giấc, tỉnh dậy thì ngựa trắng đã chạy qua khe cửa tám lần. Người ngủ, kiếm vẫn tự luyện.", Art = "bach_cau_hoan", Quality = 2 },
            ["dai_bach_cau_hoan"] = new GoodsLook { Name = "Đại Bạch Câu Hoàn", Kind = "Đại Bạch Câu Hoàn", Desc = "Ngựa trắng phi nước đại, tám giờ ngủ học bằng mười hai giờ thức. Tỉnh dậy chỉ thấy mình giỏi hơn mà không nhớ vì sao.", Art = "dai_bach_cau_hoan", Quality = 3 },
        };

        /// <summary>
        /// Bìa mật tịch theo bậc (mục 4 của vat-pham-linh-thach.md, bậc ở mục 2 của mat-tich.md): chỉ số là bậc 0..4, tranh mat_tich_&lt;bậc&gt;.
        /// Tên và lời dẫn của từng cuốn thuộc dữ liệu mật tịch của nhánh; Name ở đây chỉ là nhãn hệ thống ghép từ tên bậc, không có lời dẫn.
        /// </summary>
        public static readonly GoodsLook[] MAT_TICH_LOOKS =
        {
            new GoodsLook { Name = "Mật tịch Môn Phái", Kind = "Mật tịch", Art = "mat_tich_0", Quality = 0 },
            new GoodsLook { Name = "Mật tịch Trung Cấp", Kind = "Mật tịch", Art = "mat_tich_1", Quality = 1 },
            new GoodsLook { Name = "Mật tịch Cao Cấp", Kind = "Mật tịch", Art = "mat_tich_2", Quality = 2 },
            new GoodsLook { Name = "Mật tịch Siêu Cấp", Kind = "Mật tịch", Art = "mat_tich_3", Quality = 3 },
            new GoodsLook { Name = "Mật Tịch 99", Kind = "Mật tịch", Art = "mat_tich_4", Quality = 4 },
        };

        /// <summary>Id tranh bìa mật tịch theo bậc 0..4; bậc lạ trả null</summary>
        public static string MatTichArt(int tier) => tier >= 0 && tier < MAT_TICH_LOOKS.Length ? MAT_TICH_LOOKS[tier].Art : null;

        /// <summary>Dữ liệu hiển thị của một món hàng theo id tranh: tra GOODS_LOOKS rồi tới bìa mật tịch; không có thì null</summary>
        public static GoodsLook Goods(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var g = GOODS_LOOKS[id]; if (g != null) return g;
            foreach (var m in MAT_TICH_LOOKS) if (m.Art == id) return m;
            return null;
        }
    }
}
