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
        /// <summary>Id chiêu có icon ghép vào tâm tranh (Yếu Quyết: cuộn giấy theo phẩm chất cộng icon chiêu); thường để trống</summary>
        public string Icon;
        public int Quality;
        public bool NoGrade;
    }

    /// <summary>
    /// Tên riêng, lời dẫn và tranh của đồ lớp nền (đồ sinh ngẫu nhiên), theo khóa `t&lt;bậc tranh&gt;_&lt;loại vũ khí hoặc ô&gt;`
    /// (docs/thiet-ke/giao-dien/trang-bi.md mục 5 và 6). Bậc tranh là lookTier trong sim/items.ts: 7 bậc theo tên bậc, mỗi bậc
    /// 10 cấp (t1 cấp 1 đến 9, t7 từ cấp 60). Tên và lời dẫn không đổi theo phẩm chất; phẩm chất chỉ đổi màu.
    /// Chỉ có các dòng chủ dự án đã duyệt. Khóa chưa có dòng thì món giữ tên ghép cũ; dòng chưa có `art` thì hiện icon ô cũ.
    /// Từ 19/12/2026 đủ tranh 7 bậc × 15 món (docs/thiet-ke/giao-dien/tranh-trang-bi.md). Ô quần (`pants`) có trong Items.SLOTS từ
    /// 19/12/2026 nên quần rơi như mọi ô khác; Trảo (`claw`) mới là dữ liệu hiển thị, chưa phái nào rơi.
    /// </summary>
    public static class ItemLooks
    {
        /// <summary>Vũ khí phái đầu tiên, nhận lúc bái sư (cấp 10); đồ phái cấp dưới 10 hiếm gặp nên dùng chung dòng này. Các khóa của BASE_LOOKS trỏ chung object như bản web. Tranh là tranh bậc 2 (bậc 1 của bốn vũ khí phái và Trảo dùng chung tranh bậc 2).</summary>
        static readonly JsMap<ItemLook> FIRST = new JsMap<ItemLook>
        {
            ["staff"] = new ItemLook { Name = "Cán Chổi Quét Chùa", Desc = "Tiểu sa di quét sân ba năm mới được tháo chổi ra làm côn. Lá trong sân chùa thì vẫn rụng đều.", Art = "t2_staff" },
            ["whisk"] = new ItemLook { Name = "Phất Trần Đuổi Muỗi", Desc = "Lông đuôi ngựa buộc vào cán tre, vốn để phẩy bụi bàn thờ. Muỗi Nga Mi Sơn thì không sợ nó lắm.", Art = "t2_whisk" },
            ["crossbow"] = new ItemLook { Name = "Nỏ Bắn Chim Sẻ", Desc = "Trẻ con Thục Trung đứa nào cũng có một cái. Bắn chim sẻ thì trượt, bắn mông bạn cùng xóm thì rất trúng.", Art = "t2_crossbow" },
            ["gu_blade"] = new ItemLook { Name = "Liềm Cắt Cỏ Độc", Desc = "Ở Vạn Độc Cốc, cắt cỏ cũng phải cẩn thận vì cỏ có thể cắn lại. Liềm này đã bị cắn ba lần.", Art = "t2_gu_blade" },
            // Trảo bậc 2; bậc 1 dùng chung dòng này (tranh-trang-bi.md mục 9)
            ["claw"] = new ItemLook { Name = "Trảo Gãi Lưng", Desc = "Thợ rèn đầu trấn làm để gãi lưng cho lão chủ quán. Chủ quán khen êm, phỉ Hắc Phong Lĩnh thì chê đau.", Art = "t2_claw" },
            // Bao Tay bậc 2 của Võ Tông; bậc 1 dùng chung dòng này (vo-tong.md mục 6.2)
            ["gauntlet"] = new ItemLook { Name = "Bao Tay Nhào Bột", Desc = "Bà bán bánh bao đầu trấn khâu cho chồng nhào bột. Chồng lên chùa đi tu, mang theo đôi này đấm cọc gỗ thay bột.", Art = "t2_gauntlet" },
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
            ["t1_pants"] = new ItemLook { Name = "Quần Lội Ruộng", Desc = "Xắn sẵn tới gối vì chủ cũ vừa cấy xong là đi đánh nhau. Bùn ở gấu quần đã khô thành giáp.", Art = "t1_pants" },
            ["t1_boots"] = new ItemLook { Name = "Hài Chạy Làng", Desc = "Đế khâu mười lớp, chuyên dùng khi đánh không lại. Chạy nhanh hơn đi bộ, chậm hơn ngựa.", Art = "t1_boots" },
            ["t1_pendant"] = new ItemLook { Name = "Đá Cuội Tự Xưng Ngọc", Desc = "Nhặt dưới suối, người bán thề là ngọc bội gia truyền. Linh khí bên trong: không có. Lòng tin: đầy ắp.", Art = "t1_pendant" },
            ["t1_ring"] = new ItemLook { Name = "Nhẫn Đồng Hàng Chợ", Desc = "Mua một tặng một ở chợ phiên. Đeo lâu ngón tay xanh lè, coi như có chút ngũ hành Mộc.", Art = "t1_ring" },
            ["t1_staff"] = FIRST["staff"], ["t1_whisk"] = FIRST["whisk"], ["t1_crossbow"] = FIRST["crossbow"], ["t1_gu_blade"] = FIRST["gu_blade"], ["t1_claw"] = FIRST["claw"], ["t1_gauntlet"] = FIRST["gauntlet"],

            // Bậc 2, cấp 10 đến 19: Hắc Phong Lĩnh, vừa bái sư (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t2_staff"] = FIRST["staff"],
            ["t2_whisk"] = FIRST["whisk"],
            ["t2_crossbow"] = FIRST["crossbow"],
            ["t2_gu_blade"] = FIRST["gu_blade"],
            ["t2_sword"] = new ItemLook { Name = "Kiếm Mượn Chưa Trả", Desc = "Mượn của sư huynh ba ngày, nay đã ba tháng. Gặp lần nào sư huynh cũng hỏi thăm thanh kiếm trước, hỏi thăm người sau.", Art = "t2_sword" },
            ["t2_short_staff"] = new ItemLook { Name = "Gậy Chăn Vịt", Desc = "Thằng bé chăn vịt đầu làng đổi lấy hai cái bánh bao. Vịt thì vẫn nghe tiếng nó hơn nghe tiếng gậy.", Art = "t2_short_staff" },
            ["t2_bow"] = new ItemLook { Name = "Cung Phỉ Bỏ Lại", Desc = "Lột từ tay phỉ cung thủ Hắc Phong Lĩnh. Hắn bảo bắn trượt là tại cung, giờ tới lượt bạn thử xem.", Art = "t2_bow" },
            ["t2_saber"] = new ItemLook { Name = "Đao Mổ Heo", Desc = "Lão đồ tể trong trấn dùng suốt mùa heo rừng tràn về. Rửa ba nước rồi vẫn còn thơm mùi lòng nướng.", Art = "t2_saber" },
            ["t2_claw"] = FIRST["claw"],
            ["t2_gauntlet"] = FIRST["gauntlet"],
            ["t2_helm"] = new ItemLook { Name = "Nón Buộc Ba Quai", Desc = "Gió Hắc Phong Lĩnh mạnh tới mức phải buộc ba lớp quai. Đội vào khỏi lo bay nón, chỉ lo hơi khó thở.", Art = "t2_helm" },
            ["t2_armor"] = new ItemLook { Name = "Áo Sói Gặm Dở", Desc = "Sói Hắc Phong Lĩnh gặm dở một vạt rồi bỏ đi. Chắc nó chê vải nhuộm chàm, hoặc chê người mặc.", Art = "t2_armor" },
            ["t2_pants"] = new ItemLook { Name = "Quần Căng Buồm", Desc = "Gió Hắc Phong Lĩnh lùa vào ống quần phồng như hai cánh buồm. Đi ngược gió thì đứng yên tại chỗ.", Art = "t2_pants" },
            ["t2_boots"] = new ItemLook { Name = "Giày Đinh Leo Đèo", Desc = "Đế đóng đinh sắt để bám dốc đèo. Lên dốc thì vững, xuống dốc thì lốp cốp như ngựa thồ.", Art = "t2_boots" },
            ["t2_pendant"] = new ItemLook { Name = "Bùa Bình Thường", Desc = "Thầy đồ say rượu định viết chữ Bình An, lỡ tay viết thành Bình Thường. Đeo vào thì đúng là chẳng có gì lạ.", Art = "t2_pendant" },
            ["t2_ring"] = new ItemLook { Name = "Nhẫn Mếu", Desc = "Thổ phỉ đeo cho ra vẻ hung dữ, đầu lâu đúc bằng thiếc. Trời mưa thì đầu lâu nhỏ nước như đang khóc.", Art = "t2_ring" },

            // Bậc 3, cấp 20 đến 29: Cổ Mộ Hoang (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t3_staff"] = new ItemLook { Name = "Đòn Gánh Nước Chùa", Desc = "Chú tiểu gánh nước lên núi mỗi sáng bằng cây đòn này. Đánh thổ phỉ cũng đau, chỉ thấy thiêu thiếu hai cái thùng.", Art = "t3_staff" },
            ["t3_whisk"] = new ItemLook { Name = "Phất Trần Lông Gà", Desc = "Hết lông đuôi ngựa, sư tỷ nhổ tạm lông gà nhét vào. Phẩy một cái sạch bụi, phẩy hai cái bay luôn mấy sợi lông.", Art = "t3_whisk" },
            ["t3_crossbow"] = new ItemLook { Name = "Nỏ Thổ Phỉ Sửa Lại", Desc = "Nhặt từ tay thổ phỉ Hắc Phong Lĩnh, thợ rèn Thiết Ngưu sửa lại. Ông bảo bắn được, chứ không bảo bắn trúng.", Art = "t3_crossbow" },
            ["t3_gu_blade"] = new ItemLook { Name = "Đao Mổ Cóc", Desc = "Đao nhỏ dùng mổ cóc lấy nhựa độc. Cóc thì không vui, chủ đao cũng không vui lắm vì ngứa tay ba ngày.", Art = "t3_gu_blade" },
            ["t3_sword"] = new ItemLook { Name = "Kiếm Gỗ Đào Trừ Tà", Desc = "Thầy pháp dưới trấn bán kèm lá bùa, thề cương thi thấy là chạy. Cương thi Cổ Mộ Hoang chưa nghe lời thề ấy.", Art = "t3_sword" },
            ["t3_short_staff"] = new ItemLook { Name = "Gậy Dọa Ma", Desc = "Ông canh mộ gõ gậy suốt đêm để dọa ma. Ma chưa thấy sợ, ông thì đã xin nghỉ việc từ hôm qua.", Art = "t3_short_staff" },
            ["t3_bow"] = new ItemLook { Name = "Cung Bắn Đại", Desc = "Cổ Mộ tối om, thấy gì động là bắn. Trúng ma thì ít, trúng bia mộ thì nhiều, nên phải thắp nhang xin lỗi.", Art = "t3_bow" },
            ["t3_saber"] = new ItemLook { Name = "Đao Chém Gió", Desc = "Chủ cũ kể đao này từng chém bay đầu Thi Vương. Thi Vương vẫn còn nguyên đầu, câu chuyện thì mỗi ngày một dài.", Art = "t3_saber" },
            ["t3_claw"] = new ItemLook { Name = "Trảo Moi Gạch", Desc = "Đạo tặc Cổ Mộ dùng để moi gạch tìm vàng. Vàng chưa thấy, chỉ moi ra toàn hàng xóm đang ngủ.", Art = "t3_claw" },
            ["t3_gauntlet"] = new ItemLook { Name = "Bao Tay Gõ Mõ", Desc = "Tiểu sa di đeo vào cho khỏi đau tay lúc gõ mõ. Gõ hăng quá, mõ vỡ trước khi tụng hết một quyển kinh.", Art = "t3_gauntlet" },
            ["t3_helm"] = new ItemLook { Name = "Nón Bù Nhìn", Desc = "Lấy từ con bù nhìn ở ruộng cạnh nghĩa địa. Quạ thì hết sợ, cương thi thì tưởng là đồng bọn.", Art = "t3_helm" },
            ["t3_armor"] = new ItemLook { Name = "Áo Chẽn Da Hơi Chật", Desc = "May cho người gầy hơn, mặc vào phải hóp bụng suốt trận. Được cái đứng yên thì trông rất oai.", Art = "t3_armor" },
            ["t3_pants"] = new ItemLook { Name = "Quần Rón Rén", Desc = "Vải mềm, gối độn bông, bước qua nghĩa địa không một tiếng sột soạt. Chỉ tiếng tim đập là không che được.", Art = "t3_pants" },
            ["t3_boots"] = new ItemLook { Name = "Hài Nhón Gót", Desc = "Qua nghĩa địa phải nhón gót cho người dưới mộ khỏi thức. Họ vẫn thức, nhưng ít ra cũng không trách.", Art = "t3_boots" },
            ["t3_pendant"] = new ItemLook { Name = "Tỏi Hộ Mệnh", Desc = "Một tép tỏi xâu dây đỏ, nghe đồn trừ tà. Cương thi chưa thấy chạy, chỉ thấy bằng hữu đứng xa ba bước.", Art = "t3_pendant" },
            ["t3_ring"] = new ItemLook { Name = "Nhẫn Ma Đòi", Desc = "Nhặt trong mộ hoang, đeo vào đêm nào cũng mơ có người đòi lại. Sáng ra nhẫn vẫn còn, chỉ có giấc ngủ là mất.", Art = "t3_ring" },

            // Bậc 4, cấp 30 đến 39: Hàn Băng Cốc (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t4_staff"] = new ItemLook { Name = "Côn Tay Đồng Nhân", Desc = "Gãy ra từ tay một pho tượng Đồng Nhân Trận. Tượng vẫn đứng luyện tiếp, chỉ là hơi thiếu tay.", Art = "t4_staff" },
            ["t4_whisk"] = new ItemLook { Name = "Phất Trần Mây Phủ", Desc = "Treo trên đỉnh Nga Mi mười năm, sợi nào cũng ướt mây. Phẩy nhẹ thì mát, phẩy mạnh thì người đối diện hắt hơi.", Art = "t4_whisk" },
            ["t4_crossbow"] = new ItemLook { Name = "Nỏ Đường Gia F1", Desc = "Hàng thử của Đường Gia Bảo, bị loại vì lên dây kêu to quá. Kẻ địch nghe từ xa, nhưng nghe thấy chưa chắc đã tránh kịp.", Art = "t4_crossbow" },
            ["t4_gu_blade"] = new ItemLook { Name = "Đao Hết Rượu", Desc = "Ngâm trong vò rượu rắn ba năm cho có khí thế. Rượu thì sư huynh lỡ uống mất, may mà đao vẫn còn.", Art = "t4_gu_blade" },
            ["t4_sword"] = new ItemLook { Name = "Kiếm Xách Ấm", Desc = "Rơi ở Hàn Băng Cốc một đêm, sáng ra phải đun nước sôi mới rút khỏi vỏ. Từ đó chủ cũ đi đâu cũng xách ấm.", Art = "t4_sword" },
            ["t4_short_staff"] = new ItemLook { Name = "Gậy Bỏ Cuộc", Desc = "Khách leo Hàn Băng Cốc bỏ lại sau lần trượt chân thứ tám. Gậy không gãy, chỉ có lòng người là gãy.", Art = "t4_short_staff" },
            ["t4_bow"] = new ItemLook { Name = "Cung Cho Có", Desc = "Băng Cung toàn dùng kiếm, cây cung này chỉ treo ở cổng cho đúng tên. Treo hai mươi năm chưa ai lên dây.", Art = "t4_bow" },
            ["t4_saber"] = new ItemLook { Name = "Đao Nấu Cơm", Desc = "Dân Hàn Băng Cốc dùng để chẻ băng lấy nước nấu cơm. Chẻ băng quen tay rồi, chẻ kẻ cướp cũng không khác mấy.", Art = "t4_saber" },
            ["t4_claw"] = new ItemLook { Name = "Trảo Gấu Câu Cá", Desc = "Rèn theo móng gấu tuyết Hàn Băng Cốc, chuyên vớt cá dưới lớp băng. Gấu thật thì vẫn câu giỏi hơn.", Art = "t4_claw" },
            ["t4_gauntlet"] = new ItemLook { Name = "Bao Tay Ôm Băng", Desc = "Lót lông gấu tuyết Hàn Băng Cốc, đấm vào băng không buốt tay. Đấm vào gấu thì gấu buốt.", Art = "t4_gauntlet" },
            ["t4_helm"] = new ItemLook { Name = "Mũ Chặt Chém", Desc = "Mua ở cửa Hàn Băng Cốc với giá gấp ba ngoài trấn. Người bán bảo rét thì phải chịu, hoặc là chịu giá.", Art = "t4_helm" },
            ["t4_armor"] = new ItemLook { Name = "Lụa Bố Đời", Desc = "Thương nhân Chu Phúc thề là lụa Đông Đô. Giặt một lần mới biết là vải bố, được cái mặc vẫn ấm.", Art = "t4_armor" },
            ["t4_pants"] = new ItemLook { Name = "Quần Ngồi Băng", Desc = "Lót lông gấu ở mông, ngồi thiền trên băng cả ngày không lạnh. Đứng dậy thì băng dính theo một mảng.", Art = "t4_pants" },
            ["t4_boots"] = new ItemLook { Name = "Hài Ngã Đẹp", Desc = "Đế quấn dây gai cho khỏi trượt trên băng. Ngã thì vẫn ngã, nhưng ngã có tư thế hơn.", Art = "t4_boots" },
            ["t4_pendant"] = new ItemLook { Name = "Ngọc Lạnh Lùng", Desc = "Cục băng Hàn Băng Cốc bọc bạc, ba mùa hè chưa tan. Người ta đồn là ngọc, nó cũng chẳng buồn cãi.", Art = "t4_pendant" },
            ["t4_ring"] = new ItemLook { Name = "Nhẫn Tình Tan", Desc = "Hà hơi vào là đóng một lớp sương. Đệ tử Băng Cung dùng để viết thư tình, viết xong thì chữ tan.", Art = "t4_ring" },

            // Bậc 5, cấp 40 đến 49: cuối Hàn Băng Cốc, đầu Huyết Liên Đàn; chưa có linh mạch (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t5_staff"] = new ItemLook { Name = "Côn Gõ Mõ", Desc = "Một đầu gõ mõ tụng kinh, một đầu gõ kẻ xấu. Sư phụ chỉ dặn một câu: đừng cầm nhầm đầu.", Art = "t5_staff" },
            ["t5_whisk"] = new ItemLook { Name = "Phất Trần Tiễn Khách", Desc = "Sư thái phẩy một cái là khách lạ tự xuống núi. Ba mươi năm chưa ai hiểu vì sao, chỉ biết là rất hiệu quả.", Art = "t5_whisk" },
            ["t5_crossbow"] = new ItemLook { Name = "Nỏ Bảo Hành", Desc = "Đường Gia Bảo bảo hành ba năm, hỏng một ly đổi cả cây. Chưa ai đổi được, vì đường lên Đường Gia Bảo dài hơn ba năm.", Art = "t5_crossbow" },
            ["t5_gu_blade"] = new ItemLook { Name = "Đao Ngủ Đông", Desc = "Cổ trùng trong rãnh đao ngủ đông từ lúc lên Hàn Băng Cốc. Chủ đao gọi mãi không dậy, đành tự chém lấy.", Art = "t5_gu_blade" },
            ["t5_sword"] = new ItemLook { Name = "Kiếm Thong Thả", Desc = "Múa chậm như Thái Cực, đánh cũng chậm như Thái Cực. Kẻ địch đứng xem hết bài mới nhớ ra là đang đánh nhau.", Art = "t5_sword" },
            ["t5_short_staff"] = new ItemLook { Name = "Gậy Lão Tân Thủ", Desc = "Bốn mươi cấp vẫn chưa chịu bái sư. Sứ giả Tịch Phong lần nào gặp cũng thở dài, rồi kiên nhẫn giới thiệu lại từ đầu.", Art = "t5_short_staff" },
            ["t5_bow"] = new ItemLook { Name = "Cung Tự Học", Desc = "Không thầy dạy nên học bắn bằng cách nhìn người khác bắn trượt. Ba năm sau trượt cũng rất có phong cách.", Art = "t5_bow" },
            ["t5_saber"] = new ItemLook { Name = "Đao Trả Góp", Desc = "Mua của Chu Phúc, trả góp ba mươi kỳ. Mới trả được hai kỳ đao đã mẻ, còn nợ thì vẫn sắc như mới.", Art = "t5_saber" },
            ["t5_claw"] = new ItemLook { Name = "Trảo Hổ Hóa Mèo", Desc = "Đúc theo móng hổ nhưng thợ rèn lỡ tay làm nhỏ. Giơ lên dọa người, người ta tưởng mèo cào.", Art = "t5_claw" },
            ["t5_gauntlet"] = new ItemLook { Name = "Quyền Hổ Vồ Hụt", Desc = "Đúc đầu hổ trên đốt ngón. Hổ thật thấy là bỏ chạy, tưởng họ hàng bị nhốt trong nắm đấm.", Art = "t5_gauntlet" },
            ["t5_helm"] = new ItemLook { Name = "Mũ Giả Điếc", Desc = "Che kín hai tai cho khỏi rét, khỏi nghe luôn tiếng sư phụ gọi. Đội vào là được yên thân cả buổi chiều.", Art = "t5_helm" },
            ["t5_armor"] = new ItemLook { Name = "Áo Mẹ Dặn", Desc = "Mẹ khâu thêm lớp bông bên trong, dặn đi đâu cũng phải mặc. Giang hồ cười chê, nhưng mẹ thì không bao giờ sai.", Art = "t5_armor" },
            ["t5_pants"] = new ItemLook { Name = "Quần Mẹ May Rộng", Desc = "Mẹ may rộng hai tấc để năm sau còn mặc vừa. Năm sau vẫn rộng, vì luyện công gầy đi.", Art = "t5_pants" },
            ["t5_boots"] = new ItemLook { Name = "Hài Hữu Ngân", Desc = "Sách võ dạy đạp tuyết vô ngân, đi không để dấu. Đôi này để dấu sâu ba tấc, ai đuổi theo cũng rất tiện.", Art = "t5_boots" },
            ["t5_pendant"] = new ItemLook { Name = "Ngọc Cầm Đồ", Desc = "Ba đời cầm đồ rồi chuộc lại, lần nào tiệm cũng định giá thấp hơn lần trước. Chủ nhân đành giữ luôn cho đỡ buồn.", Art = "t5_pendant" },
            ["t5_ring"] = new ItemLook { Name = "Nhẫn Cưới Hụt", Desc = "Định cầu hôn bằng chiếc nhẫn này, nhưng người ta đã bái sư Nga Mi. Giờ đeo để nhớ, và để đấm cho đau.", Art = "t5_ring" },

            // Bậc 6, cấp 50 đến 59: Huyết Liên Đàn; linh mạch bắt đầu có trên đồ (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t6_staff"] = new ItemLook { Name = "Côn Hỏi Thăm", Desc = "Gõ đầu hộ pháp Huyết Liên nhiều tới mức mẻ cả đầu côn. Đầu hộ pháp thì khỏi phải kể.", Art = "t6_staff" },
            ["t6_whisk"] = new ItemLook { Name = "Phất Trần Mách Lẻo", Desc = "Bện từ dây đàn linh thạch cũ của Nga Mi, phẩy lên còn ngân khe khẽ. Sư thái nghe là biết ai lấy trộm đàn.", Art = "t6_whisk" },
            ["t6_crossbow"] = new ItemLook { Name = "Nỏ Đòi Khen", Desc = "Báng khắc linh mạch, lên dây xong tự kêu tách một tiếng như đòi khen. Đường Môn gọi đó là tiện lợi.", Art = "t6_crossbow" },
            ["t6_gu_blade"] = new ItemLook { Name = "Đao Đừng Hỏi", Desc = "Sống đao có rãnh nhỏ cho cổ trùng làm tổ, đêm nào cũng sáng xanh lấm tấm. Đừng hỏi chúng ăn gì.", Art = "t6_gu_blade" },
            ["t6_sword"] = new ItemLook { Name = "Kiếm Chữ Nhất", Desc = "Mũi kiếm khắc linh mạch, vạch lên không trung được một nét sáng. Đệ tử mới vẽ được chữ Nhất, còn bị chê nét run.", Art = "t6_sword" },
            ["t6_short_staff"] = new ItemLook { Name = "Gậy Chìa Khóa", Desc = "Giáo đồ Huyết Liên dùng để chèn cửa đá cho khỏi sập. Từ ngày mất gậy, cả đàn ra vào phải gõ cửa.", Art = "t6_short_staff" },
            ["t6_bow"] = new ItemLook { Name = "Cung Màu Gỗ", Desc = "Gỗ cây phong trong rừng lá đỏ, vân đỏ như sen máu. Người bán thề đó là màu gỗ, không phải màu gì khác.", Art = "t6_bow" },
            ["t6_saber"] = new ItemLook { Name = "Đao Sạch Sẽ", Desc = "Thu từ giáo đồ Huyết Liên, đã rửa bảy lần nước sông Lạc Hà. Sông vốn quen đỏ rồi, chẳng ai để ý.", Art = "t6_saber" },
            ["t6_claw"] = new ItemLook { Name = "Trảo Gõ Cửa Đá", Desc = "Hộ pháp Huyết Liên gõ cửa đá bằng móng sắt này. Gõ ba tiếng là cửa mở, gõ bốn tiếng là cửa vỡ.", Art = "t6_claw" },
            ["t6_gauntlet"] = new ItemLook { Name = "Bao Tay Niệm Phật", Desc = "Linh mạch kỳ lân chạy dọc ngón, đấm xong tự niệm một câu A Di Đà Phật. Quái nghe được câu đó thì đã muộn.", Art = "t6_gauntlet" },
            ["t6_helm"] = new ItemLook { Name = "Mũ Coong", Desc = "Dày hai đốt ngón tay, bị gõ trúng chỉ nghe coong một tiếng. Tiếng ấy vang trong đầu tới tận tối.", Art = "t6_helm" },
            ["t6_armor"] = new ItemLook { Name = "Giáp Báo Động", Desc = "Từng vảy sắt khâu bằng tay, đi một bước kêu lẻng xẻng một tiếng. Muốn đánh lén thì xin cởi ra trước.", Art = "t6_armor" },
            ["t6_pants"] = new ItemLook { Name = "Quần Lẻng Xẻng", Desc = "Vảy sắt khâu kín hai ống, đi đâu cũng lẻng xẻng như gánh hàng rong. Mặc chung với Giáp Báo Động thì cả xóm biết.", Art = "t6_pants" },
            ["t6_boots"] = new ItemLook { Name = "Ủng Mặc Kệ", Desc = "Lá rụng trong rừng ngập tới đầu gối, không có ủng thì chẳng biết dưới chân là gì. Có ủng rồi cũng chẳng muốn biết.", Art = "t6_boots" },
            ["t6_pendant"] = new ItemLook { Name = "Bùa Về Nhà", Desc = "Dân Lạc Hà khắc sen trắng tặng người đi phá Huyết Liên Đàn. Sen trắng hay sen đỏ, miễn người đeo về được.", Art = "t6_pendant" },
            ["t6_ring"] = new ItemLook { Name = "Nhẫn Kiểm Định", Desc = "Lột từ ngón tay hộ pháp Huyết Liên. Thợ rèn Thiết Ngưu gõ thử ba lần, bảo là ngọc đỏ thường, không phải thứ kia.", Art = "t6_ring" },

            // Bậc 7, từ cấp 60: chương 2, linh quang (bảng hỏi vòng 1 và 2, 16/12/2026)
            ["t7_staff"] = new ItemLook { Name = "Côn Soi Ếch", Desc = "Thân côn quấn tràng hạt linh thạch, vung lên là Phật quang sáng rực. Phương trượng dặn đừng mang đi soi ếch.", Art = "t7_staff" },
            ["t7_whisk"] = new ItemLook { Name = "Phất Trần Đèn Hội", Desc = "Nghìn sợi linh thạch kéo mảnh như tơ, phẩy một cái thành dải sáng. Sư thái nhắc đây là phất trần, không phải đèn hội.", Art = "t7_whisk" },
            ["t7_crossbow"] = new ItemLook { Name = "Nỏ Họ Đường", Desc = "Hàng thật Đường Gia Bảo, linh quang chạy dọc dây như nước. Hàng giả ngoài chợ Đông Đô thì khắc chữ Đướng.", Art = "t7_crossbow" },
            ["t7_gu_blade"] = new ItemLook { Name = "Đao Cho Thuê", Desc = "Nghìn con cổ trùng ở trong lưỡi đao, vung lên là cả đàn sáng xanh. Tiền nhà trả bằng linh thạch vụn, chưa trễ ngày nào.", Art = "t7_gu_blade" },
            ["t7_sword"] = new ItemLook { Name = "Kiếm Đỡ Tốn Dầu", Desc = "Linh mạch nghìn nét chạy dọc lưỡi, rút ra là sáng cả con hẻm. Từ ngày có kiếm, chủ nhân chưa mua dầu đèn lần nào.", Art = "t7_sword" },
            ["t7_short_staff"] = new ItemLook { Name = "Gậy Chưa Có Phép", Desc = "Đầu gậy khắc một vòng linh mạch, đi phố đêm Đông Đô khỏi cần đèn. Lính tuần thì hay hỏi giấy phép.", Art = "t7_short_staff" },
            ["t7_bow"] = new ItemLook { Name = "Cung Mất Mặt", Desc = "Dây cung kéo từ sợi linh thạch, bắn đêm để lại một vệt sáng dài. Bắn trượt thì cả phố cùng thấy.", Art = "t7_bow" },
            ["t7_saber"] = new ItemLook { Name = "Đao Gọi Món", Desc = "Thợ Đông Đô khắc linh mạch dọc sống đao, sáng như biển hiệu tửu lâu. Đã có người đứng trước đao để gọi món.", Art = "t7_saber" },
            ["t7_claw"] = new ItemLook { Name = "Trảo Rồng Gãi Ngứa", Desc = "Đúc theo móng rồng, linh quang chạy tới tận đầu móng. Rồng thật mà thấy chắc cũng xin mượn gãi lưng.", Art = "t7_claw" },
            ["t7_gauntlet"] = new ItemLook { Name = "Long Quyền Bóp Trán", Desc = "Đúc theo vuốt rồng mà gập lại thành nắm đấm, linh hạch rực trên mu tay. Rồng nhìn thấy chỉ biết bóp trán: móng để vuốt, ai lại đem đi đấm.", Art = "t7_gauntlet" },
            ["t7_helm"] = new ItemLook { Name = "Mũ Sáng Dạ", Desc = "Vành mũ khắc linh mạch Thiên Cơ, đội vào ai cũng thấy đầu óc sáng ra. Theo nghĩa đen, đi đêm nhìn rõ từ đầu phố.", Art = "t7_helm" },
            ["t7_armor"] = new ItemLook { Name = "Giáp Bị Trả Giá", Desc = "Từng vảy khắc linh mạch, chân khí chạy qua là ánh vàng từ cổ tới chóp đuôi. Đứng giữa chợ đêm bị hỏi giá mấy lần.", Art = "t7_armor" },
            ["t7_pants"] = new ItemLook { Name = "Quần Khỏi Thắp Đèn", Desc = "Linh mạch chạy dọc hai ống như rồng uốn khúc. Đi đêm Đông Đô khỏi cần đèn, chỉ cần đừng ngồi xổm.", Art = "t7_pants" },
            ["t7_boots"] = new ItemLook { Name = "Hài Dẫn Đường", Desc = "Đế khắc linh mạch, mỗi bước để lại một dấu chân sáng mờ. Tiện cho bằng hữu đi theo, càng tiện cho kẻ thù.", Art = "t7_boots" },
            ["t7_pendant"] = new ItemLook { Name = "Ngọc Thật Đấy", Desc = "Lần này là linh thạch thật, linh quang không lẫn đi đâu được. Người bán vẫn là người bán cũ, lần này khỏi cần thề.", Art = "t7_pendant" },
            ["t7_ring"] = new ItemLook { Name = "Nhẫn Thất Linh", Desc = "Sợi linh mạch nhỏ như sợi tóc quấn bảy vòng quanh nhẫn. Đeo vào thấy ngón tay hơi ấm, còn túi tiền thì lạnh hẳn.", Art = "t7_ring" },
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
            // Thẻ Tiền Đồ: danh hiệu Phá Gia Chi Bảo (Data/DanhHieu.cs; tên, lời dẫn, tranh của agent thiết kế, docs/thiet-ke/giao-dien/danh-hieu.md)
            ["the_tien_do"] = new GoodsLook { Name = "Thẻ Tiền Đồ", Kind = "Danh hiệu", Desc = "Ai cầm cũng khen tiền đồ rạng rỡ. Dùng xong tiền hết, đồ chẳng thấy, được mỗi cái danh.", Art = "the_tien_do", Quality = 3 },
            ["anh_hung_thiep"] = new GoodsLook { Name = "Anh Hùng Thiếp", Kind = "Thiệp mời", Desc = "Thư Tàng Kiếm sơn trang mời quần hùng thiên hạ. Mực son còn thơm, còn chữ ký trang chủ thì rõ ràng là gia đinh ký hộ.", Art = "anh_hung_thiep", Quality = 2 },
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
            // Hạt giống của ba loại cây (docs/thiet-ke/giao-dien/diem-va-tui.md mục 6; phẩm chất chủ dự án chốt 20/12/2026). Luật ở Data/Plants.cs
            ["hat_bo_de_binh_dan"] = new GoodsLook { Name = "Bồ Đề Bình Dân", Kind = "Hạt giống", Desc = "Cây thì to mà trái bé tí, được cái giá rẻ. Ngồi dưới gốc ngộ đạo thì chỉ ngộ ra là đau lưng.", Art = "hat_bo_de_binh_dan", Quality = 0 },
            ["hat_ho_lo"] = new GoodsLook { Name = "Hồ Lô Hên Xui", Kind = "Hạt giống", Desc = "Mỗi quả một màu, mỗi màu một số phận. Mở trúng quả rỗng thì vẫn còn cái gáo múc nước.", Art = "hat_ho_lo", Quality = 1 },
            ["hat_bo_de_vang"] = new GoodsLook { Name = "Bồ Đề Rụng Vàng", Kind = "Hạt giống", Desc = "Trái chín rụng lộp độp như mưa vàng. Hàng xóm nghe tiếng là xách rổ chạy tới trước cả chủ.", Art = "hat_bo_de_vang", Quality = 2 },
            // Đan ủy thác (chủ dự án thêm 19/12/2026): tên, lời dẫn, tranh của agent thiết kế. Dòng công dụng nằm ở Shops.UseLine
            ["bach_cau_hoan"] = new GoodsLook { Name = "Bạch Câu Hoàn", Kind = "Bạch Câu Hoàn", Desc = "Uống xong ngủ một giấc, tỉnh dậy thì ngựa trắng đã chạy qua khe cửa tám lần. Người ngủ, kiếm vẫn tự luyện.", Art = "bach_cau_hoan", Quality = 2 },
            ["dai_bach_cau_hoan"] = new GoodsLook { Name = "Đại Bạch Câu Hoàn", Kind = "Đại Bạch Câu Hoàn", Desc = "Ngựa trắng phi nước đại, tám giờ ngủ học bằng mười hai giờ thức. Tỉnh dậy chỉ thấy mình giỏi hơn mà không nhớ vì sao.", Art = "dai_bach_cau_hoan", Quality = 3 },
            // Vật phẩm nhiệm vụ JX2 làm từ kỹ năng sống (game chưa có kỹ năng sống): bán ở Ngự Các khóa giá 1 linh thạch khóa (chủ dự án
            // 23/12/2026, Shops.NGU_CAC_QUEST). Tên theo JX2; lời dẫn là chữ tạm của agent code; tranh là icon gốc JX2 (Jx2Goods, ô theo
            // Tools/Jx2Gen/gen_goods.py) cho tới khi agent thiết kế vẽ tranh riêng
            ["banh_ngo"] = new GoodsLook { Name = "Bánh Ngô", Kind = "Vật phẩm nhiệm vụ", Desc = "Bánh ngô nướng than của tửu lâu Tuyền Châu. Đem làm quà thì quan lớn cũng gật gù.", Art = "jx2goods:0", Quality = 0 },
            ["linh_phu_chi"] = new GoodsLook { Name = "Linh Phù Chỉ", Kind = "Vật phẩm nhiệm vụ", Desc = "Giấy vàng để vẽ bùa. Thầy bùa bảo giấy tốt thì bùa linh, giấy dỏm thì ma cười.", Art = "jx2goods:1", Quality = 0 },
            ["chu_sa"] = new GoodsLook { Name = "Chu Sa", Kind = "Vật phẩm nhiệm vụ", Desc = "Bột đỏ mài từ đá thần sa, pha mực vẽ bùa. Dính tay thì ba ngày chưa rửa sạch.", Art = "jx2goods:2", Quality = 0 },
            // Chuỗi Phạm Trọng Yêm (Data/QuestsJx2PhamTrongYem.cs): Thiêu tửu 2/1/12 và Măng xào 1/1/6 của JX2, tên và lời dẫn nguyên văn server
            // (other.txt, usable); tranh lớn của client ở ô 630, 631 (gen_goods.py khối PTY)
            ["thieu_tuu"] = new GoodsLook { Name = "Thiêu tửu", Kind = "Vật phẩm nhiệm vụ", Desc = "Loại rượu bình dân, rất dễ mua.", Art = "jx2goods:630", Quality = 0 },
            ["mang_xao"] = new GoodsLook { Name = "Măng xào", Kind = "Vật phẩm nhiệm vụ", Desc = "Nếu nấu kỹ, mùi vị sẽ rất ngon.", Art = "jx2goods:631", Quality = 0 },
            // Chuỗi Kiếm Môn quan (Data/QuestsJx2KiemMon.cs): tên, lời dẫn, tranh lấy nguyên của server (usable.txt, other.txt; ô 620 tới 624)
            [QuestsJx2KiemMon.HOANG_LIEN] = new GoodsLook { Name = "Hoàng Liên", Kind = "Vật phẩm nhiệm vụ", Desc = "Thảo dược thường gặp có tính hàn, vị đắng, có tác dụng thanh nhiệt giải độc.", Art = "jx2goods:620", Quality = 0 },
            [QuestsJx2KiemMon.NHIEU_MINH_DAU] = new GoodsLook { Name = "Nhiễu Minh Đậu", Kind = "Vật phẩm nhiệm vụ", Desc = "Sử dụng nhanh chóng phục hồi sức khỏe.", Art = "jx2goods:621", Quality = 0 },
            [QuestsJx2KiemMon.BICH_HUYET_SA] = new GoodsLook { Name = "Bích Huyết Sa", Kind = "Vật phẩm nhiệm vụ", Desc = "Được tạo nên từ Linh Huyết của các tiên nhân mang linh lực vô song, dùng chế tạo các loại đạo phù.", Art = "jx2goods:622", Quality = 0 },
            [QuestsJx2KiemMon.HAC_KHUYEN] = new GoodsLook { Name = "Hắc Khuyển Linh Huyết", Kind = "Vật phẩm nhiệm vụ", Desc = "Linh huyết của hắc cẩu mới sinh, có thể trừ tà đuổi yêu, dùng chế tạo đạo phù.", Art = "jx2goods:623", Quality = 0 },
            [QuestsJx2KiemMon.HUYEN_HAC] = new GoodsLook { Name = "Huyền Hạc Linh Huyết", Kind = "Vật phẩm nhiệm vụ", Desc = "Lấy từ máu tươi của bạch hạc ngàn năm biến hóa thành hắc hạc, dùng chế tạo các loại đạo phù thần kỳ.", Art = "jx2goods:624", Quality = 0 },
            // Chuỗi Phong Đô Quỷ Thành (Data/QuestsJx2PhongDo.cs): tên, lời dẫn, tranh lấy nguyên của server (other.txt dòng 13, 8, 5; weapon.txt dòng 125; ô 685
            // tới 688). Server bán ở tiệm phái, tiệm vũ khí; game bán ở Ngự Các khóa
            [QuestsJx2PhongDo.PHA_MA_CHU] = new GoodsLook { Name = "Phá Ma Chú", Kind = "Vật phẩm nhiệm vụ", Desc = "Có thể qua lại giữa 2 thế giới Âm Dương.", Art = "jx2goods:685", Quality = 0 },
            [QuestsJx2PhongDo.XA_LOI] = new GoodsLook { Name = "Xá Lợi Kim Đơn", Kind = "Vật phẩm nhiệm vụ", Desc = "Được làm từ cốt phật, có thể hồi sinh bất tử.", Art = "jx2goods:686", Quality = 0 },
            [QuestsJx2PhongDo.THIEN_PHAT] = new GoodsLook { Name = "Thiên Phật Châu", Kind = "Vật phẩm nhiệm vụ", Desc = "Có thể làm thay đổi thuộc tính ngũ hành.", Art = "jx2goods:687", Quality = 0 },
            [QuestsJx2PhongDo.CHIET_XUNG] = new GoodsLook { Name = "Chiết Xung Bút", Kind = "Vật phẩm nhiệm vụ", Desc = "Các thích khách thường sử dụng.", Art = "jx2goods:688", Quality = 0 },
            // Chuỗi Tây Bắc (Data/QuestsJx2TayBac.cs, việc xb39): Lãnh trùng tơ 2/9/4, Da Sư tử 2/2/47 Đường Thiên Thiên đòi để làm đồ cải trang Dược Vương; tên,
            // lời dẫn, tranh lấy nguyên của server (other.txt, orsilk_004, orskin_008; ô 700, 701). Đồ kỹ năng sống, game bán ở Ngự Các khóa
            [QuestsJx2TayBac.LANH_TRUNG_TO] = new GoodsLook { Name = "Lãnh trùng tơ", Kind = "Vật phẩm nhiệm vụ", Desc = "Có thể dệt thành trang phục.", Art = "jx2goods:700", Quality = 0 },
            [QuestsJx2TayBac.DA_SU_TU] = new GoodsLook { Name = "Da Sư tử", Kind = "Vật phẩm nhiệm vụ", Desc = "Một trong 4 tứ linh, dùng làm nguyên liệu phòng hộ cực kỳ quý hiếm.", Art = "jx2goods:701", Quality = 0 },
            // Chuỗi Tiếu Ngạo việc 10 (Data/QuestsJx2TieuNgao.cs): Ngọc Linh tán 1/0/14 (usable.txt dòng 62), Lộ thủy 2/0/351 (quest.txt dòng 333), tên,
            // lời dẫn, tranh của server (ô 720, 721). Server bán ở tiệm thuốc; game bán ở Ngự Các khóa
            [QuestsJx2TieuNgao.NGOC_LINH] = new GoodsLook { Name = "Ngọc Linh Tán", Kind = "Vật phẩm nhiệm vụ", Desc = "Thuốc hay do Bách Thảo đường chế, có thể trị thương phục hồi nội lực.", Art = "jx2goods:720", Quality = 0 },
            [QuestsJx2TieuNgao.LO_THUY] = new GoodsLook { Name = "Lộ Thủy", Kind = "Vật phẩm nhiệm vụ", Desc = "Thu thập từ giọt sương đọng lại trên lá cây vào sáng sớm.", Art = "jx2goods:721", Quality = 0 },
            // Chuỗi nhập môn Dương Môn (Data/QuestsJx2NhapMon.cs): Băng 1/0/1 của kỹ năng sống (usable.txt), lời dẫn, tranh của server (ô 722); Mộc Quế
            // Anh đòi 5 cuộn, game bán ở Ngự Các khóa
            [QuestsJx2NhapMon.CUON_BANG] = new GoodsLook { Name = "Cuộn Băng", Kind = "Vật phẩm nhiệm vụ", Desc = "Làm từ vải thô, dùng băng bó vết thương cầm máu.", Art = "jx2goods:722", Quality = 0 },
            // Việc thế giới nhỏ (Data/QuestsJx2ViecNho.cs): Cát Cánh 1/2/2, Xạ hương 1/2/4, Túy Mộng Tửu 1/1/13 của JX2, tên, lời dẫn, tranh lấy nguyên
            // của server (usable.txt; ô 710 tới 712). Server bán ở tiệm thuốc, tửu lâu; game bán ở Ngự Các khóa
            [QuestsJx2ViecNho.CAT_CANH] = new GoodsLook { Name = "Cát Cánh", Kind = "Vật phẩm nhiệm vụ", Desc = "Thảo dược thường gặp, có tác dụng thông phổi, tan hàn, kháng viêm.", Art = "jx2goods:710", Quality = 0 },
            [QuestsJx2ViecNho.XA_HUONG] = new GoodsLook { Name = "Xạ hương", Kind = "Vật phẩm nhiệm vụ", Desc = "Túi hương của Hùng xạ, rất hiệu nghiệm khi giải độc, khai thông kinh mạch, kháng viêm, sát trùng, cầm máu, giảm đau.", Art = "jx2goods:711", Quality = 0 },
            [QuestsJx2ViecNho.TUY_MONG] = new GoodsLook { Name = "Túy Mộng Tửu", Kind = "Vật phẩm nhiệm vụ", Desc = "Giang Nam danh tửu, say đắm lòng người.", Art = "jx2goods:712", Quality = 0 },
            // Hoạt động cuối tuần An Bang Định Quốc (Data/CuoiTuan.cs): bảy nguyên liệu quân dụng 2/0/307 tới 313, tên, lời dẫn, tranh của server
            // (quest.txt dòng 289 tới 295; ô 689 tới 695); rơi khi đánh quái tối thứ 6, thứ 7, nộp cho Đại sứ hoạt động cuối tuần đổi điểm công lao
            [CuoiTuan.QD[0]] = new GoodsLook { Name = "Khoáng thạch quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:689", Quality = 0 },
            [CuoiTuan.QD[1]] = new GoodsLook { Name = "Gỗ quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:690", Quality = 0 },
            [CuoiTuan.QD[2]] = new GoodsLook { Name = "Lúa mạch quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:691", Quality = 0 },
            [CuoiTuan.QD[3]] = new GoodsLook { Name = "Thuộc da quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:692", Quality = 0 },
            [CuoiTuan.QD[4]] = new GoodsLook { Name = "Tơ tằm quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:693", Quality = 0 },
            [CuoiTuan.QD[5]] = new GoodsLook { Name = "Dược thảo quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:694", Quality = 0 },
            [CuoiTuan.QD[6]] = new GoodsLook { Name = "Linh huyết quân dụng", Kind = "Nguyên liệu quân dụng", Desc = "Nguyên liệu đang cần để chế tạo binh khí.", Art = "jx2goods:695", Quality = 0 },
            // Thưởng đủ 10 lần đưa thư trong ngày (Data/DuaThu.cs); tên của chủ dự án, lời dẫn tạm, tranh là icon Bảo rương Thần bí của JX2
            // Tên, lời dẫn, tranh lấy nguyên của JX2 (vật phẩm 2/0/141 "Tiêu Kiếp tán", tranh rich_006a0.spr)
            // Hai rương Năng động tuần (Phúc Lợi): tên, lời dẫn, tranh của agent thiết kế ở giao-dien/phuc-loi.md mục 6b; tên ruong_ngu_cac chủ
            // dự án chọn 24/12/2026
            ["ruong_the_gioi"] = new GoodsLook { Name = "Rương Nhà Người Ta", Kind = "Rương", Desc = "Bí kíp bên trong lúc nào cũng của phái khác. Đồ nhà người ta bao giờ cũng xịn hơn, nên mang bán.", Art = "ruong_the_gioi", Quality = 2 },
            ["ruong_ngu_cac"] = new GoodsLook { Name = "Hộp Mù Ngự Các", Kind = "Rương", Desc = "Không ra thuốc ngủ thì cũng ra hạt giống. Siêng cả tuần chỉ để được Ngự Các cho phép lười.", Art = "ruong_ngu_cac", Quality = 2 },
            // Kim Xà (docs/thiet-ke/kim-xa.md): lời dẫn, tranh của JX2 (vật phẩm 2/1/30544 "Túi Trang Bị Kim Xà Cuồng Vũ", tranh 礼盒_80.spr);
            // tên rút gọn cho vừa luật tên món hàng 2 đến 4 chữ, thêm dấu chấm cuối lời dẫn
            [KimXa.BAG] = new GoodsLook { Name = "Túi Kim Xà", Kind = "Túi", Desc = "Mở ra có thể nhận được huy chương, phi phong, giày 1-3 sao và bộ trang bị ngũ hành 3 sao.", Art = "jx2goods:7", Quality = 2 },
            ["tieu_kiep_tan"] = new GoodsLook { Name = "Tiêu Kiếp Tán", Kind = "Dược phẩm", Desc = "Cách chế luyện chỉ được ghi chép trong các sách cổ, giúp rửa bớt nghiệp chướng.", Art = "jx2goods:4", Quality = 1 },
            ["ruong_dua_thu"] = new GoodsLook { Name = "Rương Đưa Thư", Kind = "Rương", Desc = "Dã Tẩu gói quà cảm ơn người đưa thư chăm chỉ. Lắc nghe lục cục, chẳng biết bên trong có gì.", Art = "jx2goods:3", Quality = 2 },
            // Văn Sức (docs/thiet-ke/van-suc.md vòng C): khắc bản cấp 1–4 năm ô, Lưu Kim (2/1/31096), Thiên Văn Thạch (2/201/13). Tên theo
            // armory_head.lua (VanSuc.PLATES), lời dẫn và tranh lấy nguyên cột "Thuyết minh", "Hiện hình lớn" của other.txt, plate_item.txt của
            // server (viết hoa chữ sau dấu mở ngoặc như tên, thêm dấu chấm cuối). Lời dẫn khắc bản dài hơn luật 120 ký tự: ShopTests cho riêng
            // món Văn Sức giữ chữ JX2. Khắc bản Linh Hoạt cấp 2 và Hoàn Mỹ cấp 3 dùng chung tranh như server. Id theo VanSuc.PlateId
            ["kb_vo1_dau"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 1 (Đầu)", Kind = "Khắc bản", Desc = "Khắc bản phần đầu phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 1 (Đầu) với thuộc tính ngẫu nhiên).", Art = "jx2goods:8", Quality = 1 },
            ["kb_vo1_ao"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 1 (Áo)", Kind = "Khắc bản", Desc = "Khắc bản áo phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 1 (Áo) với thuộc tính ngẫu nhiên).", Art = "jx2goods:9", Quality = 1 },
            ["kb_vo1_quan"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 1 (Quần)", Kind = "Khắc bản", Desc = "Khắc bản quần phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 1 (Quần) với thuộc tính ngẫu nhiên).", Art = "jx2goods:10", Quality = 1 },
            ["kb_vo1_nhan"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 1 (Nhẫn)", Kind = "Khắc bản", Desc = "Khắc bản nhẫn phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 1 (Nhẫn) với thuộc tính ngẫu nhiên).", Art = "jx2goods:11", Quality = 1 },
            ["kb_vo1_boi"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 1 (Ngọc Bội)", Kind = "Khắc bản", Desc = "Khắc bản ngọc bội phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 1 (Ngọc Bội) với thuộc tính ngẫu nhiên).", Art = "jx2goods:12", Quality = 1 },
            ["kb_vo2_dau"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 2 (Đầu)", Kind = "Khắc bản", Desc = "Khắc bản phần đầu phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 2 (Đầu) với thuộc tính ngẫu nhiên).", Art = "jx2goods:13", Quality = 1 },
            ["kb_vo2_ao"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 2 (Áo)", Kind = "Khắc bản", Desc = "Khắc bản áo phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 2 (Áo) với thuộc tính ngẫu nhiên).", Art = "jx2goods:14", Quality = 1 },
            ["kb_vo2_quan"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 2 (Quần)", Kind = "Khắc bản", Desc = "Khắc bản quần phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 2 (Quần) với thuộc tính ngẫu nhiên).", Art = "jx2goods:15", Quality = 1 },
            ["kb_vo2_nhan"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 2 (Nhẫn)", Kind = "Khắc bản", Desc = "Khắc bản nhẫn phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 2 (Nhẫn) với thuộc tính ngẫu nhiên).", Art = "jx2goods:16", Quality = 1 },
            ["kb_vo2_boi"] = new GoodsLook { Name = "Khắc Bản Vỡ Cấp 2 (Ngọc Bội)", Kind = "Khắc bản", Desc = "Khắc bản ngọc bội phổ biến, hoa văn không tinh xảo (Chuột phải dùng nhận 1 Hoa Văn Vỡ Cấp 2 (Ngọc Bội) với thuộc tính ngẫu nhiên).", Art = "jx2goods:17", Quality = 1 },
            ["kb_lh2_dau"] = new GoodsLook { Name = "Khắc Bản Linh Hoạt Cấp 2 (Đầu)", Kind = "Khắc bản", Desc = "Khắc bản phần đầu được tạo ra sau khi bậc thầy chế nón Minh Sư Phó mơ thấy được Chức Nữ truyền thụ (Chuột phải dùng nhận 1 Hoa Văn Cấp 2 (Đầu) với thuộc tính chỉ định).", Art = "jx2goods:18", Quality = 3 },
            ["kb_lh2_ao"] = new GoodsLook { Name = "Khắc Bản Linh Hoạt Cấp 2 (Áo)", Kind = "Khắc bản", Desc = "Khắc bản áo được tạo ra sau khi bậc thầy may áo Cẩm Nương mơ thấy được Chức Nữ truyền thụ (Chuột phải dùng nhận 1 Hoa Văn Cấp 2 (Áo) với thuộc tính chỉ định).", Art = "jx2goods:19", Quality = 3 },
            ["kb_lh2_quan"] = new GoodsLook { Name = "Khắc Bản Linh Hoạt Cấp 2 (Quần)", Kind = "Khắc bản", Desc = "Khắc bản quần được tạo ra sau khi bậc thầy may quần Tử Quyên mơ thấy được Chức Nữ truyền thụ (Chuột phải dùng nhận 1 Hoa Văn Cấp 2 (Quần) với thuộc tính chỉ định).", Art = "jx2goods:20", Quality = 3 },
            ["kb_lh2_nhan"] = new GoodsLook { Name = "Khắc Bản Linh Hoạt Cấp 2 (Nhẫn)", Kind = "Khắc bản", Desc = "Khắc bản nhẫn được tạo ra sau khi thợ rèn Lưu mơ thấy được Chức Nữ truyền thụ (Chuột phải dùng nhận 1 Hoa Văn Cấp 2 (Nhẫn) với thuộc tính chỉ định).", Art = "jx2goods:21", Quality = 3 },
            // other.txt ghi tên "Khắc Bản Biến Đổi Cấp 1 (Ngọc Bội)" và chép lời dẫn của khắc bản nhẫn: tên theo armory_head.lua, lời dẫn đổi nhẫn thành ngọc bội
            ["kb_lh2_boi"] = new GoodsLook { Name = "Khắc Bản Linh Hoạt Cấp 2 (Trang Sức)", Kind = "Khắc bản", Desc = "Khắc bản ngọc bội được tạo ra sau khi thợ rèn Lưu mơ thấy được Chức Nữ truyền thụ (Chuột phải dùng nhận 1 Hoa Văn Cấp 2 (Ngọc Bội) với thuộc tính chỉ định).", Art = "jx2goods:22", Quality = 3 },
            ["kb_hm3_dau"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 3 (Đầu)", Kind = "Khắc bản", Desc = "Khắc Bản Đầu được kết hợp từ tinh hoa của Hoa Văn, vô cùng tinh xảo (Nhấp phải dùng, nhận 1 Hoa Văn Hoàn Mỹ Cấp 3 thuộc tính tự chọn).", Art = "jx2goods:18", Quality = 3 },
            ["kb_hm3_ao"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 3 (Áo)", Kind = "Khắc bản", Desc = "Khắc Bản Áo được kết hợp từ tinh hoa của Hoa Văn, vô cùng tinh xảo (Nhấp phải dùng, nhận 1 Hoa Văn Hoàn Mỹ Cấp 3 thuộc tính tự chọn).", Art = "jx2goods:19", Quality = 3 },
            ["kb_hm3_quan"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 3 (Quần)", Kind = "Khắc bản", Desc = "Khắc Bản Quần được kết hợp từ tinh hoa của Hoa Văn, vô cùng tinh xảo (Nhấp phải dùng, nhận 1 Hoa Văn Hoàn Mỹ Cấp 3 thuộc tính tự chọn).", Art = "jx2goods:20", Quality = 3 },
            ["kb_hm3_nhan"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 3 (Nhẫn)", Kind = "Khắc bản", Desc = "Khắc Bản Nhẫn được kết hợp từ tinh hoa của Hoa Văn, vô cùng tinh xảo (Nhấp phải dùng, nhận 1 Hoa Văn Hoàn Mỹ Cấp 3 thuộc tính tự chọn).", Art = "jx2goods:21", Quality = 3 },
            ["kb_hm3_boi"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 3 (Ngọc Bội)", Kind = "Khắc bản", Desc = "Khắc Bản Ngọc Bội được kết hợp từ tinh hoa của Hoa Văn, vô cùng tinh xảo (Nhấp phải dùng, nhận 1 Hoa Văn Hoàn Mỹ Cấp 3 thuộc tính tự chọn).", Art = "jx2goods:22", Quality = 3 },
            ["kb_hm4_dau"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 4 (Đầu)", Kind = "Khắc bản", Desc = "Khắc bản phần đầu được đúc kết từ tinh hoa Văn Sức, hoa văn rất tinh tế (Chuột phải dùng nhận 1 Văn Sức Hoàn Mỹ Cấp 4 với thuộc tính tự chọn).", Art = "jx2goods:23", Quality = 3 },
            ["kb_hm4_ao"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 4 (Áo)", Kind = "Khắc bản", Desc = "Khắc bản áo được đúc kết từ tinh hoa Văn Sức, hoa văn rất tinh tế (Chuột phải dùng nhận 1 Văn Sức Hoàn Mỹ Cấp 4 với thuộc tính tự chọn).", Art = "jx2goods:24", Quality = 3 },
            ["kb_hm4_quan"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 4 (Quần)", Kind = "Khắc bản", Desc = "Khắc bản quần được đúc kết từ tinh hoa Văn Sức, hoa văn rất tinh tế (Chuột phải dùng nhận 1 Văn Sức Hoàn Mỹ Cấp 4 với thuộc tính tự chọn).", Art = "jx2goods:25", Quality = 3 },
            ["kb_hm4_nhan"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 4 (Nhẫn)", Kind = "Khắc bản", Desc = "Khắc bản nhẫn được đúc kết từ tinh hoa Văn Sức, hoa văn rất tinh tế (Chuột phải dùng nhận 1 Văn Sức Hoàn Mỹ Cấp 4 với thuộc tính tự chọn).", Art = "jx2goods:26", Quality = 3 },
            ["kb_hm4_boi"] = new GoodsLook { Name = "Khắc Bản Hoàn Mỹ Cấp 4 (Ngọc Bội)", Kind = "Khắc bản", Desc = "Khắc bản ngọc bội được đúc kết từ tinh hoa Văn Sức, hoa văn rất tinh tế (Chuột phải dùng nhận 1 Văn Sức Hoàn Mỹ Cấp 4 với thuộc tính tự chọn).", Art = "jx2goods:27", Quality = 3 },
            [VanSuc.LUU_KIM] = new GoodsLook { Name = "Lưu Kim", Kind = "Nguyên liệu", Desc = "Một loại thuộc Kim thần kỳ, có thể dùng để cường hóa Văn Sức.", Art = "jx2goods:28", Quality = 2 },
            [VanSuc.THIEN_VAN] = new GoodsLook { Name = "Thiên Văn Thạch", Kind = "Nguyên liệu", Desc = "Đá thạch phát ra ánh sáng thần bí, là nguyên liệu để hỗ trợ cường hóa Văn Sức.", Art = "jx2goods:29", Quality = 3 },
            [ThuongHai.TKL] = new GoodsLook { Name = "Thiên Kiêu Lệnh", Kind = "Lệnh bài", Desc = "Lệnh bài con cưng của trời, dùng để nhận thêm cơ hội lật thẻ và sử dụng dịch vụ tăng giá trị. (Cửa hàng có bán)", Art = "jx2goods:30", Quality = 3 },
            // Kiếm Đãng Yến Vân vòng A14: Thái Nhất Đồng Quyển 2/1/31066, Thiết Quyển 2/1/31067, tên và lời dẫn nguyên cột "Thuyết minh" của other.txt
            // (thêm dấu chấm cuối), icon gốc ô 42, 43 của atlas món hàng; phẩm chất theo cột "Cấp" (1, 2) như Lưu Kim, Thiên Văn Thạch
            [VanSuc.DONG_QUYEN] = new GoodsLook { Name = "Thái Nhất Đồng Quyển", Kind = "Tiền tệ", Desc = "Vật Chiết Xung Xã đánh rơi khi tập kích Thiên Âm Giáo, đem đến trả cho Hoa Thánh Lạc Phi ắt được hậu tạ (Có thể dùng để đổi Hoa Văn Cấp 1).", Art = "jx2goods:42", Quality = 2 },
            [VanSuc.THIET_QUYEN] = new GoodsLook { Name = "Thái Nhất Thiết Quyển", Kind = "Tiền tệ", Desc = "Vật Chiết Xung Xã đánh rơi khi tập kích Thiên Âm Giáo, đem đến trả cho Hoa Thánh Lạc Phi ắt được hậu tạ (Có thể dùng để đổi Hoa Văn Cấp 2).", Art = "jx2goods:43", Quality = 3 },
            // Phụ liệu tiệm Chiết Xung Xã (vòng A14b), ô 44–51: tên, lời dẫn theo cột "Thuyết minh" của other.txt. Bỏ phần chữ màu ghi nguồn nhận của
            // bốn đồ Đôn Hoàng (Thiên Môn Trận, chiến trường liên server, Tử Quang Các, yến tiệc bang hội game chưa có) và câu "trong ngự các có bán"
            // của Huân chương anh hùng (Ngự Các game không bán); sửa "Chứng mình" thành "Chứng minh" [Đ]
            [VanSuc.HAO_HIEP] = new GoodsLook { Name = "Hào Hiệp Lệnh", Kind = "Nguyên liệu", Desc = "Nguyên liệu chế tạo trang bị Hào Hiệp.", Art = "jx2goods:44", Quality = 2 },
            [VanSuc.HUAN_CHUONG] = new GoodsLook { Name = "Huân chương anh hùng", Kind = "Tín vật", Desc = "Huy chương dùng để tặng cho anh hùng chiến đấu, có thể đổi các loại trang bị mạnh mẽ.", Art = "jx2goods:45", Quality = 2 },
            [VanSuc.DH_HUYEN_THIET] = new GoodsLook { Name = "Đôn Hoàng Huyền Thiết", Kind = "Nguyên liệu", Desc = "Đôn Hoàng Huyền Thiết, loại khoáng thạch thần kỳ ở Đôn Hoàng Thịnh.", Art = "jx2goods:46", Quality = 3 },
            [VanSuc.DH_HO_PHACH] = new GoodsLook { Name = "Đôn Hoàng Hổ Phách", Kind = "Nguyên liệu", Desc = "Đôn Hoàng Hổ Phách, loại bảo thạch thần kỳ ở Đôn Hoàng Thịnh.", Art = "jx2goods:47", Quality = 3 },
            [VanSuc.DH_HUYEN_TINH] = new GoodsLook { Name = "Đôn Hoàng Huyền Tinh", Kind = "Nguyên liệu", Desc = "Đôn Hoàng Huyền Tinh, loại khoáng thạch thần kỳ ở Đôn Hoàng Thịnh.", Art = "jx2goods:48", Quality = 3 },
            [VanSuc.DH_MA_NAO] = new GoodsLook { Name = "Đôn Hoàng Mã Não", Kind = "Nguyên liệu", Desc = "Đôn Hoàng Mã Não, loại bảo thạch thần kỳ ở Đôn Hoàng Thịnh.", Art = "jx2goods:49", Quality = 3 },
            [VanSuc.THIET_TINH_2] = new GoodsLook { Name = "Thiết Tinh cấp 2", Kind = "Nguyên liệu", Desc = "Thiết Tinh cấp 2, có thể dưỡng thành trang bị cung cấp một số kinh nghiệm.", Art = "jx2goods:50", Quality = 2 },
            [VanSuc.HIEP_NGHIA] = new GoodsLook { Name = "Hiệp Nghĩa Chi Chứng", Kind = "Tín vật", Desc = "Chứng minh vinh dự do ba nước tây vực dành cho sau khi chống Thiên Âm Giáo.", Art = "jx2goods:51", Quality = 1 },
            // Hai rương của chế độ Sao chép Kiếm Đãng Yến Vân (2/1/31124, 2/1/31130), ô 52, 53: chỉ có thẻ, lệnh mở rương do vòng Sao chép làm.
            // Tên giữ nguyên của other.txt (sáu, năm chữ, miễn luật 2 đến 4 chữ qua JX2_LONG_NAME); lời dẫn sửa "Đảng" thành "Đãng" [Đ]
            ["bao_ruong_kd_ib"] = new GoodsLook { Name = "Bảo rương IB Kiếm Đãng Thường", Kind = "Bảo rương", Desc = "Thường Kiếm Đãng IB Bảo rương, chuột phải để mở.", Art = "jx2goods:52", Quality = 3 },
            ["bao_ruong_kd"] = new GoodsLook { Name = "Bảo rương Kiếm Đãng Thường", Kind = "Bảo rương", Desc = "Thường Kiếm Đãng Bảo rương, chuột phải để mở.", Art = "jx2goods:53", Quality = 2 },
            // Thiết Tinh cấp 1, cấp 3 (2/1/30533, 2/1/30535), ô 54, 55: tên, lời dẫn của other.txt; công dụng (thức ăn dưỡng thành Kim Xà) chưa có trong game
            [VanKiemTrungCards.TT1] = new GoodsLook { Name = "Thiết Tinh cấp 1", Kind = "Nguyên liệu", Desc = "Thiết Tinh cấp 1, có thể dưỡng thành trang bị cung cấp số lượng nhỏ kinh nghiệm.", Art = "jx2goods:54", Quality = 1 },
            [VanKiemTrungCards.TT3] = new GoodsLook { Name = "Thiết Tinh cấp 3", Kind = "Nguyên liệu", Desc = "Thiết Tinh cấp 3, có thể dưỡng thành trang bị cung cấp số lượng lớn kinh nghiệm.", Art = "jx2goods:55", Quality = 3 },
            // Ma Tinh (2/1/30497), ô 56: tên, loại, lời dẫn của other.txt; thưởng 7 lượt Tàng Kiếm, đổi sư môn bộ 4, 5 (TrangBiBo)
            [TrangBiBo.MA_TINH] = new GoodsLook { Name = "Ma Tinh", Kind = "Thần bí", Desc = "Ma khí ngưng kết thành tinh thể, vô cùng quý hiếm.", Art = "jx2goods:56", Quality = 2 },
            // Hoàng Kim Đại Hồng Bao (2/1/538 trống, 2/1/539 đầy), ô 57, 58: lời dẫn, loại của other.txt; bản đầy other.txt gọi "Đại hồng bao hoàng kim",
            // ở đây dùng tên trong lời dẫn và lời NPC nâng sư môn [Đ]
            [TrangBiBo.HB_TRONG] = new GoodsLook { Name = "Hoàng Kim Đại Hồng Bao (trống)", Kind = "Hỉ sự", Desc = "Hoàng Kim Đại Hồng Bao, hiện đang trống. Có thể chứa 999 vàng.", Art = "jx2goods:57", Quality = 2 },
            // Cổ Linh Thạch (2/1/30368), Thái Nhất Lệnh (2/1/30687), ô 59, 60: tên, loại, lời dẫn của other.txt (bỏ câu "nhấn chuột phải sử dụng")
            [TrangBiBo.CO_LINH] = new GoodsLook { Name = "Cổ Linh Thạch", Kind = "Thần bí", Desc = "Có thể đổi nhiều loại đạo cụ.", Art = "jx2goods:59", Quality = 3 },
            [TrangBiBo.THAI_NHAT] = new GoodsLook { Name = "Thái Nhất Lệnh", Kind = "Thần bí", Desc = "Lệnh bài do Thái Nhất Huyền Thiết chế tạo, là tài liệu tất yếu để nâng cấp trang bị quý hiếm.", Art = "jx2goods:60", Quality = 3 },
            // Thiên Cang Lệnh (2/95/204), Thiên Môn Kim Lệnh (2/1/30370), Hỏa Phụng Linh (2/1/30769), ô 61 tới 63: tên, loại, lời dẫn của other.txt,
            // bỏ câu chỉ chỗ đổi game chưa có (Đới Tông Lương Sơn) và câu "nhấn chuột phải"
            [TrangBiBo.CANG] = new GoodsLook { Name = "Thiên Cang Lệnh", Kind = "Thần bí", Desc = "Lệnh bài tượng trưng sự uy nghiêm, dùng nâng cấp trang bị chiến trường.", Art = "jx2goods:61", Quality = 3 },
            [TrangBiBo.KIM] = new GoodsLook { Name = "Thiên Môn Kim Lệnh", Kind = "Thần bí", Desc = "Có thể đổi trang bị, đạo cụ quý hiếm trên giang hồ.", Art = "jx2goods:62", Quality = 3 },
            [TrangBiBo.HPL] = new GoodsLook { Name = "Hỏa Phụng Linh", Kind = "Thần bí", Desc = "Lông vũ trên thân của Hỏa Phụng, có xác suất nâng cấp trang bị Lôi Hổ thành trang bị Hỏa Phụng.", Art = "jx2goods:63", Quality = 4 },
            // Nguyên liệu nâng đồ chiến trường (vòng 5 phần 3), ô 64 tới 74: tên, loại, lời dẫn của other.txt, quest.txt; bỏ phần tác dụng game chưa có
            // (Cửu Thiên Vô Cực Đơn lên cấp 73, Định Hồn giữ cường hóa) và câu "chuột phải"; Bạch Kim bản trống ghi "(trống)" như Hoàng Kim [Đ]
            [TrangBiBoCt.TTTT] = new GoodsLook { Name = "Thiên Thạch Tinh Thạch", Kind = "Thần bí", Desc = "Công Thâu Ban dùng liệt hỏa luyện thành tinh thạch, nguyên liệu để đúc thần khí.", Art = "jx2goods:64", Quality = 2 },
            [TrangBiBoCt.TUI_TTTT] = new GoodsLook { Name = "Túi Thiên Thạch Tinh Thạch", Kind = "Thần bí", Desc = "Một bao Thiên Thạch Tinh Thạch, mở ra được 8 viên.", Art = "jx2goods:65", Quality = 2 },
            [TrangBiBoCt.CUU_THIEN] = new GoodsLook { Name = "Cửu Thiên Vô Cực Đơn", Kind = "Thần bí", Desc = "Thần dược, đạt được võ học tuyệt thế trong nháy mắt.", Art = "jx2goods:66", Quality = 4 },
            [TrangBiBoCt.BKHB_TRONG] = new GoodsLook { Name = "Bạch Kim Đại Hồng Bao (trống)", Kind = "Thần bí", Desc = "Dùng để chứa 4000 vàng.", Art = "jx2goods:67", Quality = 2 },
            [TrangBiBoCt.BKHB] = new GoodsLook { Name = "Bạch Kim Hồng Bao", Kind = "Thần bí", Desc = "Có chứa 4000 vàng bên trong.", Art = "jx2goods:68", Quality = 3 },
            [TrangBiBoCt.DINH_HON] = new GoodsLook { Name = "Định Hồn Thiên Thạch Thần Thạch", Kind = "Thần bí", Desc = "Tinh hoa Thiên Thạch được rèn bởi Mạc Binh.", Art = "jx2goods:69", Quality = 3 },
            [TrangBiBoCt.NGAN_PHIEU] = new GoodsLook { Name = "Hoàng Kim Đại Ngân Phiếu", Kind = "Thần bí", Desc = "Hoàng Kim Đại Ngân Phiếu có thể đổi 1000 xu.", Art = "jx2goods:70", Quality = 3 },
            [TrangBiBoCt.XU] = new GoodsLook { Name = "Vật phẩm Xu", Kind = "Thần bí", Desc = "Loại tiền tệ thông hành đặc thù của Võ Lâm Truyền Kỳ 2.", Art = "jx2goods:71", Quality = 2 },
            [TrangBiBoCt.PHI_YEN] = new GoodsLook { Name = "Phi Yên Thạch", Kind = "Thần bí", Desc = "Viên đá được rút ra từ vũ khí bộ Phi Yên.", Art = "jx2goods:72", Quality = 3 },
            [TrangBiBoCt.THIEN_QUAI] = new GoodsLook { Name = "Thiên Quái Thạch", Kind = "Thần bí", Desc = "Vật phẩm cực kỳ quý, có thể dùng để thăng cấp trang bị Tướng Quân, Nguyên Soái.", Art = "jx2goods:73", Quality = 3 },
            [TrangBiBoCt.TINH_HOA] = new GoodsLook { Name = "Hỏa Phụng Tinh Hoa", Kind = "Thần bí", Desc = "Tinh hoa do phượng hoàng sau khi tự thiêu để lại, có thể dùng để đổi vũ khí Hỏa Phụng.", Art = "jx2goods:74", Quality = 4 },
            [TrangBiBo.HB_DAY] = new GoodsLook { Name = "Hoàng Kim Đại Hồng Bao", Kind = "Hỉ sự", Desc = "Hoàng Kim Đại Hồng Bao, trong có chứa 999 vàng.", Art = "jx2goods:58", Quality = 3 },
            // Boss sư môn (Data/BossSuMon.cs): bảy Túi tùy thân 2/1/958-964, chung tranh coll_038a0 (other.txt dòng 820-826)
            ["tui_thanh_thu"] = new GoodsLook { Name = "Túi tùy thân của Thanh Thư", Kind = "Thần bí", Desc = "Lễ vật của Thanh Thư dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            ["tui_huyen_chan"] = new GoodsLook { Name = "Túi tùy thân của Huyền Chân", Kind = "Thần bí", Desc = "Lễ vật của Huyền Chân dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            ["tui_duong_dien_duc"] = new GoodsLook { Name = "Túi tùy thân của Dương Diên Đức", Kind = "Thần bí", Desc = "Lễ vật của Dương Diên Đức dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            ["tui_duong_hy"] = new GoodsLook { Name = "Túi tùy thân của Đường Hỷ", Kind = "Thần bí", Desc = "Lễ vật của Đường Hỷ dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            ["tui_hoang_chinh_nhat"] = new GoodsLook { Name = "Túi tùy thân của Hoàng Chính Nhất", Kind = "Thần bí", Desc = "Lễ vật của Hoàng Chính Nhất dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            ["tui_co_mac"] = new GoodsLook { Name = "Túi tùy thân của Cổ Mặc", Kind = "Thần bí", Desc = "Lễ vật của Cổ Mặc dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            ["tui_tue_minh"] = new GoodsLook { Name = "Túi tùy thân của Huệ Minh", Kind = "Thần bí", Desc = "Lễ vật của Huệ Minh dành cho người mạnh nhất trong đợt thí luyện.", Art = "jx2goods:75", Quality = 3 },
            // Boss sư môn (Data/BossSuMon.cs): 42 tàn quyển trấn phái 2/1/916-957 (other.txt dòng 778-819, chung tranh coll_105a0) ô 76,
            // Sổ tay chế tạo vũ khí 2/0/397 (quest.txt dòng 379, tranh secr_037a0) ô 77; tên, lời dẫn giữ nguyên chữ JX2
            ["tan_quyen_916"] = new GoodsLook { Name = "Dịch Cân Kinh-thượng", Kind = "Thần bí", Desc = "Thiếu Lâm Tục Gia Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_917"] = new GoodsLook { Name = "Dịch Cân Kinh-trung", Kind = "Thần bí", Desc = "Thiếu Lâm Tục Gia Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_918"] = new GoodsLook { Name = "Dịch Cân Kinh-hạ", Kind = "Thần bí", Desc = "Thiếu Lâm Tục Gia Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_919"] = new GoodsLook { Name = "Như Lai Thần Chưởng-thượng", Kind = "Thần bí", Desc = "Thiếu Lâm Võ Tăng Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_920"] = new GoodsLook { Name = "Như Lai Thần Chưởng-trung", Kind = "Thần bí", Desc = "Thiếu Lâm Võ Tăng Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_921"] = new GoodsLook { Name = "Như Lai Thần Chưởng-hạ", Kind = "Thần bí", Desc = "Thiếu Lâm Võ Tăng Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_922"] = new GoodsLook { Name = "Tẩy Tủy Kinh-thượng", Kind = "Thần bí", Desc = "Thiếu Lâm Thiền Tăng Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_923"] = new GoodsLook { Name = "Tẩy Tủy Kinh-trung", Kind = "Thần bí", Desc = "Thiếu Lâm Thiền Tăng Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_924"] = new GoodsLook { Name = "Tẩy Tủy Kinh-hạ", Kind = "Thần bí", Desc = "Thiếu Lâm Thiền Tăng Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_925"] = new GoodsLook { Name = "Hấp Tinh Trận-thượng", Kind = "Thần bí", Desc = "Đường Môn Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_926"] = new GoodsLook { Name = "Hấp Tinh Trận-trung", Kind = "Thần bí", Desc = "Đường Môn Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_927"] = new GoodsLook { Name = "Hấp Tinh Trận-hạ", Kind = "Thần bí", Desc = "Đường Môn Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_928"] = new GoodsLook { Name = "Vạn Tướng Thần Công-thượng", Kind = "Thần bí", Desc = "Nga My Phật Gia Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_929"] = new GoodsLook { Name = "Vạn Tướng Thần Công-trung", Kind = "Thần bí", Desc = "Nga My Phật Gia Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_930"] = new GoodsLook { Name = "Vạn Tướng Thần Công-hạ", Kind = "Thần bí", Desc = "Nga My Phật Gia Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_931"] = new GoodsLook { Name = "Thiên Âm Trấn Hồn Khúc-thượng", Kind = "Thần bí", Desc = "Nga My Tục Gia Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_932"] = new GoodsLook { Name = "Thiên Âm Trấn Hồn Khúc-trung", Kind = "Thần bí", Desc = "Nga My Tục Gia Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_933"] = new GoodsLook { Name = "Thiên Âm Trấn Hồn Khúc-hạ", Kind = "Thần bí", Desc = "Nga My Tục Gia Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_934"] = new GoodsLook { Name = "Giáng Long Thập Bát Chưởng-thượng", Kind = "Thần bí", Desc = "Cái Bang Tĩnh y Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_935"] = new GoodsLook { Name = "Giáng Long Thập Bát Chưởng-trung", Kind = "Thần bí", Desc = "Cái Bang Tĩnh y Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_936"] = new GoodsLook { Name = "Giáng Long Thập Bát Chưởng-hạ", Kind = "Thần bí", Desc = "Cái Bang Tĩnh y Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_937"] = new GoodsLook { Name = "Đả Cẩu Côn Trận-thượng", Kind = "Thần bí", Desc = "Cái Bang Ô Y Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_938"] = new GoodsLook { Name = "Đả Cẩu Côn Trận-trung", Kind = "Thần bí", Desc = "Cái Bang Ô Y Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_939"] = new GoodsLook { Name = "Đả Cẩu Côn Trận-hạ", Kind = "Thần bí", Desc = "Cái Bang Ô Y Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_940"] = new GoodsLook { Name = "Vô Thượng Thái Cực Kiếm-thượng", Kind = "Thần bí", Desc = "Võ Đang Đạo Gia Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_941"] = new GoodsLook { Name = "Vô Thượng Thái Cực Kiếm-trung", Kind = "Thần bí", Desc = "Võ Đang Đạo Gia Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_942"] = new GoodsLook { Name = "Vô Thượng Thái Cực Kiếm-hạ", Kind = "Thần bí", Desc = "Võ Đang Đạo Gia Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_943"] = new GoodsLook { Name = "Thái Cực Thần Công-thượng", Kind = "Thần bí", Desc = "Võ Đang Tục Gia Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_944"] = new GoodsLook { Name = "Thái Cực Thần Công-trung", Kind = "Thần bí", Desc = "Võ Đang Tục Gia Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_945"] = new GoodsLook { Name = "Thái Cực Thần Công-hạ", Kind = "Thần bí", Desc = "Võ Đang Tục Gia Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_946"] = new GoodsLook { Name = "Liên Hoàn Toàn Long Thương-thượng", Kind = "Thần bí", Desc = "Dương Môn Thương Kỵ Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_947"] = new GoodsLook { Name = "Liên Hoàn Toàn Long Thương-trung", Kind = "Thần bí", Desc = "Dương Môn Thương Kỵ Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_948"] = new GoodsLook { Name = "Liên Hoàn Toàn Long Thương-hạ", Kind = "Thần bí", Desc = "Dương Môn Thương Kỵ Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_949"] = new GoodsLook { Name = "Bá Vương Tường Phụng Tiễn-thượng", Kind = "Thần bí", Desc = "Dương Môn Cung Kỵ Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_950"] = new GoodsLook { Name = "Bá Vương Tường Phụng Tiễn-trung", Kind = "Thần bí", Desc = "Dương Môn Cung Kỵ Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_951"] = new GoodsLook { Name = "Bá Vương Tường Phụng Tiễn-hạ", Kind = "Thần bí", Desc = "Dương Môn Cung Kỵ Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_952"] = new GoodsLook { Name = "Vô ảnh Ma Cổ-thượng", Kind = "Thần bí", Desc = "Ngũ Độc Cổ Sư Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_953"] = new GoodsLook { Name = "Vô ảnh Ma Cổ-trung", Kind = "Thần bí", Desc = "Ngũ Độc Cổ Sư Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_954"] = new GoodsLook { Name = "Vô ảnh Ma Cổ-hạ", Kind = "Thần bí", Desc = "Ngũ Độc Cổ Sư Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_955"] = new GoodsLook { Name = "Vô Thiên Ma Công-thượng", Kind = "Thần bí", Desc = "Ngũ Độc Tà Hiệp Mật tịch trấn phái_thượng.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_956"] = new GoodsLook { Name = "Vô Thiên Ma Công-trung", Kind = "Thần bí", Desc = "Ngũ Độc Tà Hiệp Mật tịch trấn phái_trung.", Art = "jx2goods:76", Quality = 4 },
            ["tan_quyen_957"] = new GoodsLook { Name = "Vô Thiên Ma Công-hạ", Kind = "Thần bí", Desc = "Ngũ Độc Tà Hiệp Mật tịch trấn phái_hạ.", Art = "jx2goods:76", Quality = 4 },
            [BossSuMon.SO_TAY] = new GoodsLook { Name = "Sổ tay chế tạo vũ khí", Kind = "Thần bí", Desc = "Ghi lại phương pháp chế tạo vũ khí thượng đẳng.", Art = "jx2goods:77", Quality = 3 },
            // Kích hoạt vũ khí cấp 76 (Data/WeaponKf.cs): 12 hộp chưa giám định 2/1/375-386 ô 78 tới 89 (other.txt 534-545, loại là cột binh khí),
            // Thiên thạch 2/2/8 ô 90, Giám định phù cấp 7 2/5/7 ô 91, Bàn Long bích 2/1/1000 ô 92, Tẩy Tủy đơn 2/0/136 ô 93; tên, lời dẫn của JX2 (bỏ ghi chú
            // nội bộ trong ngoặc của Thiên thạch, chữ màu của Bàn Long bích, Tẩy Tủy đơn)
            ["hop_vk76_375"] = new GoodsLook { Name = "Vạn Nhẫn chưa giám định", Kind = "Hộ thủ", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:78", Quality = 3 },
            ["hop_vk76_376"] = new GoodsLook { Name = "Hỏa Tinh chưa giám định", Kind = "Trường kiếm", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:79", Quality = 3 },
            ["hop_vk76_377"] = new GoodsLook { Name = "Liệt Diệm chưa giám định", Kind = "Côn", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:80", Quality = 3 },
            ["hop_vk76_378"] = new GoodsLook { Name = "Mãn Thiên Hoa Vũ chưa giám định", Kind = "Ám khí", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:81", Quality = 3 },
            ["hop_vk76_379"] = new GoodsLook { Name = "Cổ Đính chưa giám định", Kind = "Đơn đao", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:82", Quality = 3 },
            ["hop_vk76_380"] = new GoodsLook { Name = "Hi Nhân Cầm chưa giám định", Kind = "Cầm", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:83", Quality = 3 },
            ["hop_vk76_381"] = new GoodsLook { Name = "Thần Hành chưa giám định", Kind = "Bút", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:84", Quality = 3 },
            ["hop_vk76_382"] = new GoodsLook { Name = "A La Hán Trượng chưa giám định", Kind = "Tích trượng", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:85", Quality = 3 },
            ["hop_vk76_383"] = new GoodsLook { Name = "Đại Hào Lôi Thương chưa giám định", Kind = "Thương", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:86", Quality = 3 },
            ["hop_vk76_384"] = new GoodsLook { Name = "Thần Cung chưa giám định", Kind = "Cung", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:87", Quality = 3 },
            ["hop_vk76_385"] = new GoodsLook { Name = "Mãnh Hổ chưa giám định", Kind = "Trảo", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:88", Quality = 3 },
            ["hop_vk76_386"] = new GoodsLook { Name = "Lăng Phong chưa giám định", Kind = "Song đao", Desc = "Thần binh lợi khí, thế gian hiếm thấy.", Art = "jx2goods:89", Quality = 3 },
            [WeaponKf.THIEN_THACH] = new GoodsLook { Name = "Thiên thạch", Kind = "Thần bí", Desc = "Cuối năm ất Dậu, Xích tinh rơi ở Tây Bắc, Công Thâu Ban dùng liệt hỏa luyện thành tinh thạch, nguyên liệu để đúc thần khí.", Art = "jx2goods:90", Quality = 2 },
            [WeaponKf.PHU] = new GoodsLook { Name = "Giám định phù cấp 7", Kind = "Phù Chỉ", Desc = "Có thể giám định trang bị và vũ khí cấp 7 trở xuống.", Art = "jx2goods:91", Quality = 2 },
            [WeaponKf.BAN_LONG] = new GoodsLook { Name = "Bàn Long bích", Kind = "Thần bí", Desc = "Trên có khắc hoa văn hình Rồng. Nhấp chuột phải để đổi 35 tiền Vàng.", Art = "jx2goods:92", Quality = 3 },
            [WeaponKf.TAY_TUY] = new GoodsLook { Name = "Tẩy Tủy đơn", Kind = "Dược phẩm", Desc = "Giúp hồi phục gân cốt, phân phối lại 5 điểm tiềm năng tùy ý.", Art = "jx2goods:93", Quality = 3 },
            // Tinh lực (Data/TinhLuc.cs): Tinh Lực Hoàn 2/1/30555 ô 102, Tiểu Tinh Lực Hoàn 2/1/30556 ô 103 (other.txt 1913, 1914)
            [TinhLuc.HOAN] = new GoodsLook { Name = "Tinh Lực Hoàn", Kind = "Thần bí", Desc = "Sau khi sử dụng sẽ khôi phục 100 điểm Tinh Lực của nhân vật, không thể vượt quá giới hạn.", Art = "jx2goods:102", Quality = 3 },
            [TinhLuc.TIEU_HOAN] = new GoodsLook { Name = "Tiểu Tinh Lực Hoàn", Kind = "Thần bí", Desc = "Sau khi sử dụng sẽ khôi phục 20 điểm Tinh Lực của nhân vật, không thể vượt quá giới hạn.", Art = "jx2goods:103", Quality = 2 },
            // Lôi Hổ Tinh Phách 2/1/30614 ô 104 (other.txt 1972): Rương Bạc, lá trả phí Vạn Kiếm Trũng; nâng Thương Ưng lên Lôi Hổ (công thức 35, 36 cách 2)
            [TrangBiBoCt.LHTP] = new GoodsLook { Name = "Lôi Hổ Tinh Phách", Kind = "Thần bí", Desc = "Lôi Hổ Tứ Linh Thần Thú có thể lấy ra tinh hoa.", Art = "jx2goods:104", Quality = 4 },
            // Thái Nhất Tháp (Data/ThaiNhatThap.cs): Hoang Hỏa Lưu Kim 2/0/30072 (quest.txt), Ngưng Băng Quyết 2/95/1510 (other.txt), ô 105, 106
            [ThaiNhatThap.HHLJ] = new GoodsLook { Name = "Hoang Hỏa Lưu Kim", Kind = "Thần bí", Desc = "Trong Vạn Linh Đài sử dụng đạo cụ Hoang Hỏa Lưu Kim có thể triệu hồi Boss Hoang Hỏa Lưu Kim (Chân thân).", Art = "jx2goods:105", Quality = 4 },
            [ThaiNhatThap.NBQ] = new GoodsLook { Name = "Ngưng Băng Quyết", Kind = "Thần bí", Desc = "Tinh phách của hàn băng ngàn năm, có thể chống đỡ Hoang Hỏa Chi Cầu của Hoang Hỏa Lưu Kim trong Thái Nhất Tháp, chỉ được dùng trong Thái Nhất Tháp.", Art = "jx2goods:106", Quality = 3 },
            // Chuỗi Hỏa Phụng (Data/HoaPhung.cs): món nhiệm vụ 2/0/30073 tới 30082 (quest.txt dòng 1559 tới 1568), ô 115 tới 124
            [HoaPhung.HTT] = new GoodsLook { Name = "Hàn Tinh Thiết", Kind = "Nhiệm vụ", Desc = "Bảo vật mang theo trên người của Lâm Xung.", Art = "jx2goods:115", Quality = 3 },
            [HoaPhung.TMTT] = new GoodsLook { Name = "Thiên Ma Tà Tinh", Kind = "Nhiệm vụ", Desc = "Bảo vật mang theo trên người của Địa Huyền Cung Chủ.", Art = "jx2goods:116", Quality = 3 },
            [HoaPhung.HUYET_HON] = new GoodsLook { Name = "Huyết Hồn", Kind = "Nhiệm vụ", Desc = "Máu của Huyết Cô Lâu.", Art = "jx2goods:117", Quality = 2 },
            [HoaPhung.HDT] = new GoodsLook { Name = "Hỏa Diệm Thạch", Kind = "Nhiệm vụ", Desc = "Nguyên liệu để châm Hỏa Long Đỉnh.", Art = "jx2goods:118", Quality = 3 },
            [HoaPhung.MKTP] = new GoodsLook { Name = "Ma Kiếm Tinh Phách", Kind = "Nhiệm vụ", Desc = "Hồn phách của Ma Kiếm Nô.", Art = "jx2goods:119", Quality = 3 },
            [HoaPhung.CHAU[0]] = new GoodsLook { Name = "Phong Linh Châu", Kind = "Nhiệm vụ", Desc = "Bảo vật của Boss thế giới mang theo.", Art = "jx2goods:120", Quality = 3 },
            [HoaPhung.CHAU[1]] = new GoodsLook { Name = "Hỏa Linh Châu", Kind = "Nhiệm vụ", Desc = "Bảo vật của Boss thế giới mang theo.", Art = "jx2goods:121", Quality = 3 },
            [HoaPhung.CHAU[2]] = new GoodsLook { Name = "Lôi Linh Châu", Kind = "Nhiệm vụ", Desc = "Bảo vật của Boss thế giới mang theo.", Art = "jx2goods:122", Quality = 3 },
            [HoaPhung.CHAU[3]] = new GoodsLook { Name = "Điện Linh Châu", Kind = "Nhiệm vụ", Desc = "Bảo vật của Boss thế giới mang theo.", Art = "jx2goods:123", Quality = 3 },
            [HoaPhung.HHCT] = new GoodsLook { Name = "Hoang Hỏa Chi Tâm", Kind = "Nhiệm vụ", Desc = "Bảo vật của Hoang Hỏa Lưu Kim (Chân thân) mang theo.", Art = "jx2goods:124", Quality = 4 },
        };
        /// <summary>Món hàng thời trang (Data/ThoiTrang.LOOKS: tủ áo, Vé Tiếu Y, gói ngoại trang) ghép vào GOODS_LOOKS ngay sau khi dựng bảng</summary>
        internal static readonly bool TtLooks = AddLooks(ThoiTrang.LOOKS);
        /// <summary>Vật phẩm danh vọng ba phe (Data/DanhVong.LOOKS)</summary>
        internal static readonly bool DvLooks = AddLooks(DanhVong.LOOKS);
        /// <summary>Món bảng thưởng phó bản (Data/MonPhoBan.LOOKS) ghép vào GOODS_LOOKS</summary>
        internal static readonly bool MpbLooks = AddLooks(MonPhoBan.LOOKS);
        /// <summary>Túi thuốc 100 bình, Bao Cửu Chuyển ở Ngự Các (Data/PotBags.LOOKS)</summary>
        internal static readonly bool PbLooks = AddLooks(PotBags.LOOKS);
        /// <summary>Lặt vặt nhóm B: thuốc tăng tiềm năng, bánh ít, Quân Công, Mảnh Thú Cưỡi, phù chỉ, Nguyên Thạch (Data/LatVat.LOOKS)</summary>
        internal static readonly bool LvLooks = AddLooks(LatVat.LOOKS);
        /// <summary>Tu Luyện Châu: chuyển môn phái (Data/ChuyenPhai.LOOKS)</summary>
        internal static readonly bool CpLooks = AddLooks(ChuyenPhai.LOOKS);

        /// <summary>Túi Quà Võ Lâm (Data/TuiQua.LOOKS)</summary>
        internal static readonly bool TqLooks = AddLooks(TuiQua.LOOKS);
        /// <summary>Sự kiện tháng: hộp, Tiêu Dao Ngọc, 72 món của 12 tháng (Data/SuKienThang.LOOKS)</summary>
        internal static readonly bool SktLooks = AddLooks(SuKienThang.LOOKS);
        /// <summary>Đá quý: 36 viên và 6 túi (Data/Gem.LOOKS)</summary>
        internal static readonly bool GemLooks = AddLooks(Gem.LOOKS);
        /// <summary>Kinh mạch: Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn, Kinh Mạch Đồng Nhân (Data/KinhMach.LOOKS)</summary>
        internal static readonly bool KmLooks = AddLooks(KinhMach.LOOKS);
        /// <summary>Món lẻ của bảng thưởng: Tiểu Bạch Câu Hoàn, hai Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim (Data/MonThuong.LOOKS)</summary>
        internal static readonly bool MtgLooks = AddLooks(MonThuong.LOOKS);
        /// <summary>Cường Hóa Quyển 12–15 (Data/ChiaVang.LOOKS); Lương Sơn tín vật, Xuyên Vân Tiễn, túi chìa khóa vàng Lương Sơn (Data/HoangKimGoi.LOOKS)</summary>
        internal static readonly bool CkvLooks = AddLooks(ChiaVang.LOOKS), HgLooks = AddLooks(HoangKimGoi.LOOKS);
        /// <summary>Mật tịch vòng M3: Túi mật tịch sư môn cao cấp, Phiếu Đổi Mật Tịch Siêu Cấp, Mảnh Mật Tịch Siêu Cấp 90; vòng M7: Mảnh Mật Tịch 99 (Data/MatTichNguon.LOOKS)</summary>
        internal static readonly bool MtLooks = AddLooks(MatTichNguon.LOOKS);
        /// <summary>Dung Luyện: nguyên liệu, đá tăng bậc, Dung Luyện Thạch, Vẩy Kỳ Lân (Data/DungLuyen.LOOKS)</summary>
        internal static readonly bool DlLooks = AddLooks(DungLuyen.LOOKS);
        /// <summary>Thông Thiên Lệnh, nguyên liệu nâng trang sức Thái Hư (Data/ThaiHu.LOOKS)</summary>
        internal static readonly bool ThuLooks = AddLooks(ThaiHu.LOOKS);
        /// <summary>Chân Võ Mật Tịch: Chân Quyển Tinh Hoa, Quán Thông Quyển, Chân Võ Thủ Ký, Chân Võ Hồn Thạch (Data/ChanVo.LOOKS)</summary>
        internal static readonly bool CvLooks = AddLooks(ChanVoData.LOOKS);
        /// <summary>Sát khí: Đấu hồn, Nghịch Lân (Data/SatKhi.LOOKS)</summary>
        internal static readonly bool SkLooks = AddLooks(SatKhi.LOOKS);
        /// <summary>Phiếu Đổi Ngoại Trang của thẻ Phong Hoa trong Tủ áo (Data/PhongHoa.LOOKS)</summary>
        internal static readonly bool PhLooks = AddLooks(PhongHoa.LOOKS);
        /// <summary>Thế Lực Ba Phe, trang sức Hào Hiệp: Lưu Li Kim, Linh Thiết, Linh Ngọc, Lôi Viêm Thạch, phối phương, vật nhiệm vụ 315, 316, vật phẩm danh vọng thế lực (Data/BaPhe.LOOKS)</summary>
        internal static readonly bool BpLooks = AddLooks(BaPhe.LOOKS);
        /// <summary>Bát Quái: Tụ Linh Đỉnh, tám Vòng Thái Hư, Thần Mộc, Tử Kim, Linh Thạch bao cấp 7 (Data/BatQuai.LOOKS); Linh thạch (Khảm), phôi dựng theo khóa ở Goods</summary>
        internal static readonly bool BqLooks = AddLooks(BatQuai.LOOKS);
        /// <summary>Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp và ba chìa khóa (Data/NgoiSao.LOOKS)</summary>
        internal static readonly bool NsLooks = AddLooks(NgoiSao.LOOKS);
        /// <summary>Hoạt động thế lực ngoài thành: Kim Cang Kinh của Trí Đoạt Kinh Thư (Data/BaPheHd.LOOKS)</summary>
        internal static readonly bool BpHdLooks = AddLooks(BaPheHd.LOOKS);
        /// <summary>Thưởng nhiệm vụ Võ Lâm Sứ Giả: Võ Lâm Hoàng Kim Lệnh, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch (Data/SuGia.LOOKS)</summary>
        internal static readonly bool SgLooks = AddLooks(SuGia.LOOKS);
        /// <summary>Mật thất sư môn: 21 tín vật, Sư môn mật thất lệnh (Data/MatThat.LOOKS); sát thủ: Mặt nạ, Sát Thủ Lệnh, Tàng Bảo Đồ, Pháo hoa, mảnh mật tịch (Data/SatThu.LOOKS)</summary>
        internal static readonly bool MtsLooks = AddLooks(MatThat.LOOKS), StLooks = AddLooks(SatThu.LOOKS);
        /// <summary>Boss Hoàng Kim, Thần Tài Bảo Rương: Lương Sơn Mật Bảo Rương, Chìa khóa vàng Lương Sơn, Mộc Rương, Tàng, Kim, Bạch Kim, Thần Tài Bảo Rương (Data/HoangKim.LOOKS)</summary>
        internal static readonly bool HkLooks = AddLooks(HoangKim.LOOKS);
        /// <summary>Bát Quái vòng 3, 4: Xích Thiết Tinh, Nguyệt Hoa, Nguyên Thạch, Thiên Cơ Toàn, Thiên Cơ đồ, Bảo Điển, Túi Bảo Thạch, Vạn Bảo đồ (Data/BatQuaiBo.cs); tấm phối phương dựng theo khóa</summary>
        internal static readonly bool BqLooks34 = AddLooks(BatQuai.LOOKS34);
        /// <summary>Tam Thanh Hoàn, Lục Thần Hoàn và bản Cường, Tiên Đơn, Tiểu: đan ủy thác đổi điểm sư môn, danh vọng (Data/UyThac.LOOKS)</summary>
        internal static readonly bool UtLooks = AddLooks(UyThac.LOOKS);
        /// <summary>Món dễ còn lại của bảng thưởng: Võ Lâm Bảo Điển, Điểm Tinh Ngọc-Nhỏ (Data/MonDe.LOOKS)</summary>
        internal static readonly bool MdLooks = AddLooks(MonDe.LOOKS);
        /// <summary>Tụ Bảo Trai: Huyền Thạch (Data/TuBaoTrai.LOOKS)</summary>
        internal static readonly bool TbtLooks = AddLooks(TuBaoTrai.LOOKS);
        /// <summary>Tiên Thiên Thái Dịch Hỗn Nguyên Công: Thái Dịch Hỗn Nguyên Công Đồ, Thái Dịch Hỗn Nguyên Phổ, Thái Dịch Đồ hộp, rương (Data/ThaiDich.LOOKS)</summary>
        internal static readonly bool TdLooks = AddLooks(ThaiDich.LOOKS);
        static bool AddLooks(System.Collections.Generic.Dictionary<string, GoodsLook> d) { foreach (var kv in d) GOODS_LOOKS[kv.Key] = kv.Value; return true; }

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

        /// <summary>Món của GOODS_LOOKS giữ nguyên tên dài của JX2 (hai rương Sao chép Kiếm Đãng Yến Vân), ShopTests miễn luật tên 2 đến 4 chữ</summary>
        public static readonly string[] JX2_LONG_NAME = { ThaiNhatThap.NBQ, "bao_ruong_kd_ib", "bao_ruong_kd", TrangBiBo.HB_TRONG, TrangBiBo.HB_DAY, TrangBiBoCt.TUI_TTTT, TrangBiBoCt.CUU_THIEN, TrangBiBoCt.BKHB_TRONG, TrangBiBoCt.DINH_HON, TrangBiBoCt.NGAN_PHIEU,
            // Túi tùy thân của bảy boss sư môn, tàn quyển trấn phái, Sổ tay chế tạo vũ khí: tên, lời dẫn nguyên của other.txt, quest.txt
            "tui_thanh_thu", "tui_huyen_chan", "tui_duong_dien_duc", "tui_duong_hy", "tui_hoang_chinh_nhat", "tui_co_mac", "tui_tue_minh", BossSuMon.SO_TAY,
            // Hộp vũ khí cấp 76 chưa giám định, Thiên thạch (lời dẫn dài), Giám định phù cấp 7: tên, lời dẫn nguyên của JX2
            "hop_vk76_375", "hop_vk76_376", "hop_vk76_377", "hop_vk76_378", "hop_vk76_379", "hop_vk76_380", "hop_vk76_381", "hop_vk76_382", "hop_vk76_383", "hop_vk76_384",
            "hop_vk76_385", "hop_vk76_386", WeaponKf.THIEN_THACH, WeaponKf.PHU,
            // Túi Quà Võ Lâm: lời dẫn ba câu của other.txt
            TuiQua.ID,
            // Mật tịch vòng M3: tên dài của other.txt và VNG
            MatTichNguon.TUI, MatTichNguon.PHIEU, MatTichNguon.MANH90, MatTichNguon.MANH99 };

        /// <summary>Dữ liệu hiển thị của một món hàng theo id tranh: tra GOODS_LOOKS rồi tới bìa mật tịch; không có thì null</summary>
        static readonly System.Collections.Generic.Dictionary<string, GoodsLook> horseLooks = new System.Collections.Generic.Dictionary<string, GoodsLook>();
        public static GoodsLook Goods(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var g = GOODS_LOOKS[id]; if (g != null) return g;
            // Thương Hải Châu chưa giám định, Bột Trân Châu (Data/ThuongHai): tên, lời dẫn nguyên của JX2
            var lp = ThuongHai.Look(id); if (lp != null) return lp;
            // Món thưởng boss thế giới game chưa có (Data/WorldBoss): tên, lời dẫn, icon gốc JX2
            var wb = WorldBoss.Look(id); if (wb != null) return wb;
            // Món rơi của boss Lan Hoa game chưa có (Data/LanHoa)
            var lh = LanHoa.Look(id); if (lh != null) return lh;
            // Ngựa bán ở Ngự Các (Data/Mounts): thẻ dựng từ bảng ngựa; Art "ngua:<id>" để ItemArt lấy icon ở Resources/Icons/Mounts
            var md = Mounts.Get(id);
            if (md != null)
            {
                if (!horseLooks.TryGetValue(id, out g)) horseLooks[id] = g = new GoodsLook { Name = md.Name, Kind = "Ngựa", Desc = md.Desc, Art = "ngua:" + id, Quality = (int)System.Math.Min(4, System.Math.Max(1, md.Tier)) };
                return g;
            }
            foreach (var m in MAT_TICH_LOOKS) if (m.Art == id) return m;
            // Lệnh bài sư môn JX2 (Data/HanhCuoc.cs)
            var lb = HanhCuoc.Look(id); if (lb != null) return lb;
            // Đan Thế Lực lấy ra túi (Data/TheLuc.cs)
            var tl = TheLuc.Look(id); if (tl != null) return tl;
            // Linh thạch (Khảm) (khóa ht_…), phôi Thiên Địa Huyền Hoàng ở Ngự Các (Data/BatQuai.cs)
            var bq = BatQuai.Look(id); if (bq != null) return bq;
            return Pouches.Look(id);
        }
    }
}
