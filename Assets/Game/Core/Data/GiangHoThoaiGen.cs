// Sinh bởi Tools/GiangHo/gen_thoai.py từ docs/thiet-ke/giang-ho-hoi-thoai.md mục 6. Đừng sửa tay: sửa tài liệu rồi chạy lại
// python3 -I Tools/GiangHo/gen_thoai.py.
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class GiangHoThoaiGen
    {
        static GhLine L(string t, params string[] tinh) => new GhLine(t, tinh.Length == 0 ? null : tinh);
        static GhLine LY(string y, string t, params string[] tinh) => new GhLine(t, tinh.Length == 0 ? null : tinh, y);

        /// <summary>Tên chủ đề theo id</summary>
        public static readonly Dictionary<string, string> CHUDE_TEN = new Dictionary<string, string>
        {
            ["chao"] = "Chào hỏi, vào game",
            ["hoiduong"] = "Hỏi đường, hỏi cách chơi",
            ["khoe"] = "Khoe đồ, khoe cấp",
            ["xin"] = "Xin đồ, mượn tiền",
            ["lag"] = "Lag, rớt mạng",
            ["phoban"] = "Phó bản, đi đội",
            ["bosstg"] = "Boss thế giới",
            ["bossmap"] = "Boss map, hạ trùm",
            ["pk"] = "PK, Đồ sát",
            ["chet"] = "Chết, bị quái vây",
            ["loidai"] = "Lôi đài",
            ["chientruong"] = "Chiến trường Nhạn Môn Quan",
            ["cuonghoa"] = "Cường hóa, đập đồ",
            ["daquy"] = "Đá quý",
            ["sukien"] = "Sự kiện, Hộp Hên Xui",
            ["dem"] = "Ban đêm, cú đêm",
            ["caycap"] = "Cày cấp, kinh nghiệm",
            ["tien"] = "Tiền, giá cả, chợ, đấu giá",
            ["ngua"] = "Thú cưỡi, thời trang",
            ["phai"] = "Bàn chuyện phái mạnh yếu",
            ["doithuong"] = "Đời thường",
            ["chung"] = "Câu dự phòng cho mọi chủ đề",
        };
        /// <summary>Câu theo chủ đề, rồi theo lượt (mo, hoi, dap, hua, khia, cai, chot, ai_ok, ai_khia, ai_fail)</summary>
        public static readonly Dictionary<string, Dictionary<string, GhLine[]>> CHUDE = new Dictionary<string, Dictionary<string, GhLine[]>>
        {
            ["chao"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    L("[alo|hello|chào] ae, hôm nay đánh đâu đây"),
                    L("vừa vào game, ai cho xin cái pt"),
                    L("điểm danh phát, ai còn sống không"),
                    L("chào các anh chị, em mới vào ạ", "gamo"),
                    L("tui vào rồi, server có thể yên tâm sập", "tauhai"),
                    L("ông đây online rồi, tụi nhỏ cẩn thận", "laolang"),
                    L("anh vào rồi, hôm nay ai cần gì cứ nói", "daigia"),
                    L("vào được game rồi, mất có [ba|bốn] lần đăng nhập", "thanhlag"),
                    L("vừa vào, có drama gì mới không ae", "hong"),
                    L("tao vào rồi, đứa nào hôm qua giết tao ra đây", "tretrau"),
                    L("chào mọi người, ai cần đi cùng thì gọi mình nhé", "totbung"),
                    L("chào cả nhà, sạp em mở cửa rồi, ghé ủng hộ", "conbuon"),
                    L("hôm nay ngày hoàng đạo, ae vào đập đồ đi", "thayboi"),
                    L("lại vào, hôm qua cay quá không ngủ được", "caycu"),
                    L("chào ae, nhìn cái áo mới của anh trước đã", "khoedo"),
                },
                ["hua"] = new[]
                {
                    L("chào {ten}"),
                    L("[hello|hi|chào] {ten}, lâu rồi không thấy"),
                    L("vào đi, đang đông vui"),
                    L("chào {ten}, cần gì cứ nhắn mình", "totbung"),
                    L("{ten} vào rồi, cả server vỗ tay", "tauhai"),
                    L("{ten} vào rồi kìa, hôm qua có chuyện gì kể nghe", "hong"),
                    L("chào {goi} {ten} ạ", "gamo"),
                    L("{ten} lại vào à, cày được bao nhiêu rồi", "laolang"),
                    L("{ten} ơi ghé sạp em đi, hàng mới về", "conbuon"),
                    L("{ten} vào đúng giờ đẹp, hôm nay làm gì cũng hên", "thayboi"),
                },
                ["khia"] = new[]
                {
                    L("vào làm gì, lại chết cho xem", "caycu"),
                    L("{ten} vào rồi à, chuẩn bị nằm đi", "tretrau"),
                    L("vào muộn thế, boss người ta đánh xong rồi", "laolang"),
                    L("vào rồi thì đi sắm đồ đi {ten}, nhìn nghèo quá", "daigia"),
                    L("lại là {ten}, server hết người rồi à"),
                },
                ["cai"] = new[]
                {
                    L("chào mà cũng bị cà khịa, game này lạ thật"),
                    L("nói ai nằm đấy, ra Tuyền Châu nói chuyện", "tretrau"),
                    L("đang yên đang lành, ai mượn", "caycu"),
                },
                ["chot"] = new[]
                {
                    L("thôi chào nhau xong rồi thì đi cày đi ae"),
                    L("chào hỏi xong rồi, giải tán, ai về bãi nấy", "tauhai"),
                },
            },
            ["hoiduong"] = new Dictionary<string, GhLine[]>
            {
                ["hoi"] = new[]
                {
                    LY("duong", "em hỏi ngu tí, đi {map} kiểu gì ạ", "gamo"),
                    LY("manh", "các bác ơi {phai} cộng tiềm năng gì ạ", "gamo"),
                    LY("duong", "cấp {lvl} nên luyện ở đâu ạ", "gamo"),
                    LY("thuoc", "mua thuốc ở đâu vậy ạ, em hết bình rồi", "gamo"),
                    LY("manh", "sao em đánh mãi con quái không chết thế ạ", "gamo"),
                    LY("auto", "auto bật ở đâu ạ, em bấm mãi", "gamo"),
                    LY("duong", "ai biết xa phu ở {thanh} đứng đâu không"),
                    LY("duong", "ai chỉ đường lên {map} với, lạc nãy giờ"),
                    LY("lag", "ae cho hỏi, tôi đứng im mà sao nhân vật cứ chạy", "thanhlag"),
                },
                ["dap"] = new[]
                {
                    LY("duong", "ra xa phu chọn {map} là tới, không mất bao nhiêu đâu", "totbung"),
                    LY("manh", "dồn vào tiềm năng chính của nhánh trước, phụ cộng sau cũng được", "totbung"),
                    LY("thuoc", "thuốc mua ở dược điếm trong thành, nhớ mua dư vài bình", "totbung"),
                    L("cần thì nhắn mình, mình dẫn đi một vòng", "totbung"),
                    L("hồi ông chơi chả ai chỉ, tự mò hết, giờ tụi nhỏ sướng", "laolang"),
                    L("đọc bảng nhiệm vụ đi, cái gì cũng hỏi", "laolang"),
                    LY("duong", "cấp {lvl} thì ra {map}, đừng hỏi lại lần hai", "laolang"),
                    LY("duong", "đi thẳng, gặp con heo thì rẽ trái, gặp con heo thứ hai là lạc rồi đấy", "tauhai"),
                    LY("manh", "muốn mạnh thì cộng hết vào đẹp trai, tui cộng rồi mà chưa thấy mạnh", "tauhai"),
                    LY("duong", "hỏi xa phu ấy, mà nãy tui thấy có đứa bị pk ở đó đấy", "hong"),
                    LY("thuoc", "muốn nhanh thì mua ở sạp em, rẻ hơn Ngự Các", "conbuon"),
                    LY("manh", "lên Ngự Các mua đồ xịn, tiền là giải quyết được hết", "daigia"),
                    LY("duong", "đi hướng đông nam, giờ này hướng đó vượng", "thayboi"),
                    L("tự tìm hiểu đi, tôi cũng đang lạc đây", "caycu"),
                    LY("duong", "chỉ thì chỉ nhưng tôi lag, chưa chắc tới đâu", "thanhlag"),
                    LY("duong", "hỏi tao làm gì, tao chỉ biết đường ra bãi pk", "tretrau"),
                    LY("duong", "mở bản đồ thế giới ra xem, có ghi hết"),
                    LY("duong", "cấp {lvl} thì {map} hợp đấy"),
                    LY("thuoc", "thuốc bán ở dược điếm trong thành ấy, ra mua dư vài bình"),
                    LY("auto", "tự đánh tay đi, auto làm gì cho hư người", "laolang"),
                    LY("auto", "auto ở trong tim mỗi người, tìm kỹ là thấy", "tauhai"),
                    LY("auto", "mở bảng Auto ra, bật lên là nhân vật tự đánh", "totbung"),
                    LY("lag", "nhân vật muốn tự do, cứ để nó đi", "tauhai"),
                    LY("lag", "chắc lag đấy, đứng yên tí là hết"),
                    LY("manh", "đánh không chết thì về luyện thêm, hỏi gì", "laolang"),
                    LY("manh", "cộng tiềm năng chính của nhánh, đồ đập lên một chút là đánh được"),
                    LY("auto", "bật auto trong bảng Auto ấy, nó tự đánh tự nhặt"),
                    LY("thuoc", "thuốc bán ở dược điếm, còn thuốc chữa nghèo thì chưa ai bán", "tauhai"),
                    LY("thuoc", "em cũng đang tìm chỗ mua thuốc ạ", "gamo"),
                    L("muốn biết gì thì hỏi Bách Hiểu Sinh, đừng hỏi ông", "laolang"),
                    L("hỏi Bách Hiểu Sinh ấy, ông ấy biết tuốt, trừ chỗ bán bánh bao", "tauhai"),
                },
                ["hua"] = new[]
                {
                    L("dạ em cảm ơn ạ, để em thử", "gamo"),
                    L("em hiểu rồi ạ, à mà chưa hiểu lắm", "gamo"),
                    L("chuẩn, {toi} cũng đi đường đó"),
                    L("có gì không hiểu cứ hỏi tiếp nhé", "totbung"),
                },
                ["khia"] = new[]
                {
                    L("câu này hôm qua hỏi rồi mà", "laolang"),
                    L("hỏi ngu thế, gà [vl|vãi]", "tretrau"),
                    L("hỏi gì hỏi lắm thế, game có hướng dẫn mà", "caycu"),
                    L("hỏi đường trong game mà cũng lạc, ngoài đời chắc khổ lắm", "tauhai"),
                },
                ["cai"] = new[]
                {
                    L("em mới chơi mà, hỏi tí cũng bị mắng", "gamo"),
                    L("ai sinh ra đã biết đường đâu"),
                    L("người ta hỏi thì chỉ, mắng làm gì", "totbung"),
                },
                ["chot"] = new[]
                {
                    L("tóm lại cứ đi theo đám đông, đám đông đi đâu mình đi đó, chết thì chết chung", "tauhai"),
                    L("thôi để mình dẫn đi, ai muốn theo thì vào đội", "totbung"),
                },
                ["mo"] = new[]
                {
                    L("Khấu Chuẩn giao em nhiều việc quá, em làm không kịp ạ", "gamo"),
                },
            },
            ["khoe"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("do", "vừa ra {item}, đẹp không ae", "khoedo"),
                    L("cấp {lvl} rồi nhé, đứa nào theo kịp không", "khoedo"),
                    LY("dap", "đập +{n} ăn ngay phát đầu, nhân phẩm là có thật", "khoedo"),
                    LY("do", "áo mới, ai đi qua {thanh} nhớ ngắm", "khoedo"),
                    L("solo boss {boss} một mình, không tốn bình nào", "khoedo"),
                    L("mua nguyên bộ đồ mới, hết có [vài|mấy] vàng, rẻ", "daigia"),
                    L("vừa quét sạch sạp ở {thanh}, ai cần thì xin anh", "daigia"),
                    L("lực chiến tao giờ top server rồi, đứa nào solo không", "tretrau"),
                    L("hồi ông +12 thì tụi bây còn chưa tạo nhân vật", "laolang"),
                    L("một ngày lên [2|3] cấp, cày không biết mệt"),
                    LY("do", "nhặt được {item} ở {map}, may thế"),
                    L("tui vừa khoe đồ với con heo ở {map}, nó chết vì ganh tị", "tauhai"),
                    LY("do", "ra được {item} đúng lúc rớt mạng, vào lại vẫn còn, mừng muốn khóc", "thanhlag"),
                    L("em vừa lên cấp {lvl} ạ, vui quá", "gamo"),
                    L("vừa bán được món đồ ế cả tuần, khoe tí", "conbuon"),
                },
                ["hua"] = new[]
                {
                    L("gg {ten}"),
                    L("[đỉnh|ghê] vậy {ten}"),
                    L("chúc mừng {ten} nhé", "totbung"),
                    L("cho xin tí vía {ten} ơi", "hong"),
                    L("oa {goi} {ten} giỏi thế", "gamo"),
                    LY("do", "đồ đẹp đấy, bán không {ten}, em trả giá cao", "conbuon"),
                    LY("dap", "hôm nay {ten} có sao chiếu mệnh, nên đập thêm phát nữa", "thayboi"),
                    L("khao đi {ten}, không khao là xui ba đời", "tauhai"),
                    LY("dap", "+{n} thật à, cho xin vía", "hong"),
                },
                ["khia"] = new[]
                {
                    L("khoe ít thôi, tí hỏng cho xem", "caycu"),
                    L("may thôi, hôm sau tạch", "caycu"),
                    L("cái đó mà cũng khoe, hồi xưa ông vứt ngoài đường", "laolang"),
                    LY("do", "món đó anh có ba cái trong kho, chưa thèm mặc", "daigia"),
                    LY("do", "đồ xịn mà người gà thì cũng thế thôi", "tretrau"),
                    L("khoe xong nhớ đứng xa mấy đứa Đồ sát ra nhé", "tauhai"),
                    LY("dap", "+{n} mà khoe, anh đập +15 rồi đây này", "khoedo"),
                    L("thế mà cũng khoe"),
                },
                ["cai"] = new[]
                {
                    L("ghen tị thì nói thẳng đi", "khoedo"),
                    L("có giỏi thì khoe cái của mình ra xem", "khoedo"),
                    L("cay thì cày đi, khoe thì có làm sao"),
                    L("nói nhiều thế, ra đây solo", "tretrau"),
                },
                ["chot"] = new[]
                {
                    L("thôi khoe thì khoe, nhưng đừng khoe trước mặt Đồ sát", "tauhai"),
                    L("ok mày nhất, mày nhất được chưa"),
                    L("rồi rồi, đồ đẹp, người xấu, cân bằng", "laolang"),
                },
            },
            ["xin"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("binh", "anh chị nào dư bình máu cho em xin vài bình ạ", "gamo"),
                    LY("do", "ai cho em xin bộ đồ cũ với ạ, em nghèo quá", "gamo"),
                    LY("tien", "hết tiền mua thuốc, ai cho mượn vài bạc", "caycu"),
                    LY("tien", "cho tui xin một vàng, mai trả hai vàng, ngày kia trốn", "tauhai"),
                    LY("tien", "ai cho mượn tí linh thạch, máy tôi lag không bán được đồ", "thanhlag"),
                    LY("via", "ai cho xin vía với, mai tui đập đồ", "hong"),
                    LY("binh", "cho xin bình máu đi, mai tao trả gấp đôi", "tretrau"),
                    LY("tien", "ai cho em ứng trước ít tiền nhập hàng không, lãi chia đôi", "conbuon"),
                    LY("tien", "ai cho mượn ít bạc không, mai trả"),
                    LY("pt", "xin một chân đi Tàng Kiếm, hứa không chết"),
                },
                ["hua"] = new[]
                {
                    LY("binh", "qua đây mình cho mấy bình", "totbung"),
                    L("xin gì cứ nói, anh cho", "daigia"),
                    LY("tien", "chuyển [5|10] vàng rồi đó, khỏi trả", "daigia"),
                    LY("tien", "cho mượn thì được, lãi một ngày một phần mười nhé", "conbuon"),
                    L("{toi} cũng nghèo, đứng chung hàng với {ten}"),
                    LY("do", "đồ cũ anh vứt đầy kho, qua lấy", "daigia"),
                    LY("via", "vía đây, cầm lấy mà đập", "hong"),
                    LY("via", "vía phải xin đúng giờ mới linh, con xin sai giờ rồi", "thayboi"),
                    LY("pt", "vào đội mình nè, chết thì mình kéo dậy", "totbung"),
                },
                ["khia"] = new[]
                {
                    L("tự cày đi, ai cho không ai bao giờ", "laolang"),
                    LY("tien", "hôm qua mượn chưa trả mà", "caycu"),
                    L("xin thì có, cho thì không", "tauhai"),
                    LY("tien", "không có tiền thì bán đồ đi, sạp em thu mua", "conbuon"),
                    LY("tien", "lại là {ten}, tháng này mượn [3|4] lần rồi"),
                    LY("pt", "chân thì có, hứa không chết thì chưa chắc"),
                },
                ["cai"] = new[]
                {
                    LY("tien", "mượn có tí mà nói như mượn cả gia tài"),
                    L("em xin thôi mà, không cho thì thôi ạ", "gamo"),
                    L("không cho thì thôi, nói nhiều", "tretrau"),
                },
                ["chot"] = new[]
                {
                    L("thôi ai có lòng thì cho, ai không có thì cho lời khuyên, rẻ hơn", "tauhai"),
                    L("thôi được rồi, anh bao hết", "daigia"),
                },
            },
            ["lag"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    L("lag quá ae, đánh một chiêu mất ba giây", "thanhlag"),
                    L("vừa rớt mạng giữa Tàng Kiếm, đội tưởng tôi bỏ đi", "thanhlag"),
                    L("nhân vật tôi đứng im giữa {map} mà quái vẫn đánh, lag [vl|vãi]", "thanhlag"),
                    L("mạng nhà tôi chạy bằng bồ câu đưa thư", "thanhlag"),
                    L("bấm chiêu từ hôm qua giờ mới ra", "thanhlag"),
                    L("lag chết ở {map}, mất nửa cấp, cay", "caycu"),
                    L("lag tới mức con heo đi giật lùi", "tauhai"),
                    L("ae có lag không hay mình tui", "hong"),
                    L("server hôm nay sao giật thế"),
                    L("vừa giật cái, thấy mình nằm dưới đất rồi"),
                },
                ["hoi"] = new[]
                {
                    LY("het", "ae có cách nào hết lag không", "thanhlag"),
                    LY("dong", "lag thế này có phải do đông người không ae"),
                },
                ["dap"] = new[]
                {
                    LY("het", "rút dây mạng ra là hết lag, vì hết vào được game", "tauhai"),
                    LY("het", "tắt bớt mấy cái đang tải đi, đỡ hơn đấy", "totbung"),
                    L("hồi xưa ông chơi mạng chập chờn còn chẳng kêu", "laolang"),
                    LY("het", "mạng lag là do hướng đặt máy, quay về hướng tây thử xem", "thayboi"),
                    LY("het", "đổi mạng xịn đi, có bao nhiêu đâu", "daigia"),
                    LY("het", "tắt bớt cái gì đang chạy đi, đỡ được tí"),
                    LY("dong", "đông người thì giật thôi, đợi tí là hết"),
                },
                ["hua"] = new[]
                {
                    L("{toi} cũng lag, tưởng mình {toi}"),
                    L("đúng rồi, nãy tôi cũng đứng hình", "thanhlag"),
                    L("lag đúng lúc boss tung chiêu, chịu", "caycu"),
                },
                ["khia"] = new[]
                {
                    L("lag hay gà thì tự biết", "laolang"),
                    L("gà thì đổ tại lag", "tretrau"),
                    L("{ten} lag từ lúc tạo nhân vật rồi", "tauhai"),
                    L("lần nào chết cũng lag nhỉ"),
                },
                ["cai"] = new[]
                {
                    L("lag thật mà, không tin qua nhà tôi xem", "thanhlag"),
                    L("chết vì lag cũng là chết, nói gì nữa", "caycu"),
                    L("ai bảo gà, mạng nhà {toi} lag thì {toi} nói lag"),
                },
                ["chot"] = new[]
                {
                    L("thôi ae, lag thì đứng im cho cái lag nó đi qua", "tauhai"),
                    L("thôi tôi out đây, lag quá, mai vào lại", "thanhlag"),
                },
            },
            ["phoban"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("ai", "vừa qua ải [2|3|4] Tàng Kiếm, mệt"),
                    LY("ai", "đội Tàng Kiếm gà quá, chết ở ải 2 mười lần", "caycu"),
                    LY("ai", "Tàng Kiếm giờ dễ, hồi xưa ải 1 đã chết cả đội", "laolang"),
                    LY("ru", "ai cần đi Tàng Kiếm {tier} thì vào đội mình, mình dẫn", "totbung"),
                    LY("ai", "đi Tàng Kiếm, tui phụ trách nằm đất cho đội đỡ cô đơn", "tauhai"),
                    LY("ai", "rớt mạng ở ải 4, vào lại đội đã qua ải 5", "thanhlag"),
                    LY("ai", "nghe nói có đội vừa qua ải 5 trong 15 phút, thật không ae", "hong"),
                    LY("ai", "một mình gánh cả đội Tàng Kiếm, anh mệt quá", "khoedo"),
                    LY("ru", "Vạn Kiếm Trũng ai đi không, thiếu người"),
                    LY("so", "em sợ đi phó bản, sợ làm cả đội chết", "gamo"),
                    LY("ru", "Tống Giang ở Lương Sơn vừa giao việc, ai đi Lương Sơn không"),
                },
                ["hoi"] = new[]
                {
                    LY("hoa", "Tàng Kiếm ải 3 giẫm hoa có sao không ạ", "gamo"),
                    LY("vao", "Tàng Kiếm vào ở đâu ạ, em tìm mãi không thấy sứ giả", "gamo"),
                    LY("luhuong", "ải 4 lư hương đánh màu nào trước ae"),
                    LY("kiem", "ải 5 rút kiếm cần tiềm năng gì vậy"),
                    LY("thiep", "Anh Hùng Thiếp mua ở đâu thế"),
                    LY("thap", "Thái Nhất Tháp tầng trên khó [vl|thật], ai có kinh nghiệm không"),
                    LY("roi", "Địa Huyền Cung hôm nay rơi đồ gì không ae"),
                },
                ["dap"] = new[]
                {
                    LY("hoa", "đừng giẫm luống hoa, giẫm nhiều là trùm cộng máu đấy", "totbung"),
                    LY("luhuong", "ải 4 phá hết một màu lư hương rồi mới sang màu khác", "totbung"),
                    LY("kiem", "rút kiếm thì nhìn hệ kiếm, đủ tiềm năng thì rút, không thì để người khác", "laolang"),
                    LY("kiem", "kiếm hệ nào thì cần tiềm năng hệ đó, không đủ thì để người khác rút"),
                    LY("kiem", "rút được hay không thì kéo thử, kéo không lên là biết", "tauhai"),
                    LY("hoa", "ải 3 thấy hoa thì hái tặng crush, trùm nổi giận là đúng bài", "tauhai"),
                    L("vào ải nhớ bước chân trái trước, chân phải vào là chết cả đội", "thayboi"),
                    LY("thiep", "Anh Hùng Thiếp bán ở Ngự Các"),
                    LY("vao", "sứ giả Tàng Kiếm đứng trong thành, đủ đội 5 người là vào được", "totbung"),
                    LY("vao", "tìm Sứ giả Tàng Kiếm ấy, đứng to thế mà không thấy", "laolang"),
                    LY("vao", "Sứ giả Tàng Kiếm đứng trong thành, lập đội 5 người rồi tới nói chuyện"),
                    LY("luhuong", "màu nào đẹp thì đánh trước, tui toàn đánh vậy", "tauhai"),
                    LY("luhuong", "phá hết một màu rồi mới sang màu khác, phá dở dang là cả đội dính"),
                    LY("hoa", "đừng giẫm luống hoa, giẫm nhiều là trùm lên máu"),
                    LY("thap", "mang đủ thuốc, đi đủ đội, đừng hỏi nhiều", "laolang"),
                    LY("thap", "tầng trên đánh chậm thôi, đừng kéo nhiều quái một lúc", "totbung"),
                    LY("thap", "đi đông vào, tầng trên quái đánh đau"),
                    LY("roi", "rơi toàn đồ không cần, như mọi ngày"),
                    LY("roi", "rơi nước mắt", "tauhai"),
                },
                ["hua"] = new[]
                {
                    LY("ai", "{toi} cũng vừa đi về, ải 2 ức chế thật"),
                    LY("ai", "đội tôi cũng gà, chắc server này chung số phận", "caycu"),
                    LY("ai", "lần sau rủ mình, mình đi cùng", "totbung"),
                    LY("ru", "cho {toi} một chân"),
                    LY("ru", "em đi với được không ạ", "gamo"),
                    LY("ru", "đội đủ mạnh chưa mà rủ", "laolang"),
                    LY("so", "đi với mình, mình lo cho", "totbung"),
                },
                ["khia"] = new[]
                {
                    LY("ai", "đội chết ở ải 2 thì đừng gọi là đi Tàng Kiếm", "laolang"),
                    LY("ai", "đội gà thì đi bao nhiêu chẳng chết", "tretrau"),
                    LY("ai", "chắc {ten} là người chết nhiều nhất đội"),
                    L("{ten} đi phó bản để ngắm cảnh hả", "tauhai"),
                    LY("ru", "đội toàn gà thì rủ làm gì", "tretrau"),
                    LY("so", "sợ thì ở nhà trồng cây"),
                },
                ["cai"] = new[]
                {
                    LY("ai", "không chết thì sao biết đường mà qua"),
                    LY("ai", "chết vì đồng đội, không phải vì tôi", "caycu"),
                    LY("ai", "không có anh thì cả đội còn chết sớm hơn", "khoedo"),
                },
                ["chot"] = new[]
                {
                    L("tóm lại phó bản dễ, chỉ có đồng đội là khó", "tauhai"),
                    L("thôi tối nay lập đội đi chung, ai đi thì báo", "totbung"),
                },
                ["ai_ok"] = new[]
                {
                    L("gg đội {ai}, qua ải 5 rồi"),
                    L("đội {ai} qua Tàng Kiếm rồi kìa, rơi gì kể nghe", "hong"),
                    L("đội {goi} {ai} giỏi thế, cho em theo với", "gamo"),
                },
                ["ai_khia"] = new[]
                {
                    L("qua ải 5 thì có gì đâu mà lên hệ thống", "caycu"),
                    L("đội đó chắc đánh mức thấp", "laolang"),
                    L("qua ải mà cũng khoe, tao qua ngày mấy lần", "tretrau"),
                },
            },
            ["bosstg"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("ra", "boss thế giới sắp ra rồi ae, chuẩn bị đi"),
                    LY("ra", "{wb} ra rồi kìa, lên lẹ"),
                    L("nghe nói {wb} hôm nay rơi rương vàng, thật không", "hong"),
                    LY("hop", "đánh {wb} cả đợt mà không được hộp nào, ức", "caycu"),
                    LY("ra", "boss thế giới để anh, ai muốn hộp thì đứng sau anh", "daigia"),
                    L("tới chỗ {wb} thì boss chạy mất rồi, lag", "thanhlag"),
                    L("tui tới đánh {wb} ba nhát, nó chưa kịp biết tui là ai thì tui chết", "tauhai"),
                    L("{wb} ngày xưa khó hơn nhiều, giờ ai cũng đánh được", "laolang"),
                    L("đánh boss chán rồi, tao đi chém mấy đứa đứng đánh boss", "tretrau"),
                    L("muốn ra rương vàng thì đứng hướng đông của boss", "thayboi"),
                    LY("ra", "[hai rưỡi|chín rưỡi] có boss, ai đi không"),
                },
                ["hoi"] = new[]
                {
                    LY("o", "boss thế giới ra ở đâu vậy ạ", "gamo"),
                    LY("dau", "{wb} đánh có đau không ae"),
                },
                ["dap"] = new[]
                {
                    LY("o", "nhìn thông báo hệ thống là biết chỗ, ra sớm đứng đợi", "totbung"),
                    LY("o", "hệ thống báo chỗ ra đấy, để ý kênh hệ thống"),
                    LY("dau", "đứng xa ra, đứng gần là nằm luôn", "laolang"),
                    LY("dau", "đau, nhưng không đau bằng không được hộp", "tauhai"),
                    LY("dau", "đau lắm, nhớ mang nhiều bình"),
                },
                ["hua"] = new[]
                {
                    LY("ra", "đang chạy tới đây"),
                    LY("ra", "đợi mình với, đi chung cho vui", "totbung"),
                    LY("ra", "đông thế này chắc lag cả map", "hong"),
                    LY("hop", "{toi} cũng trắng tay, đợt sau gỡ"),
                },
                ["khia"] = new[]
                {
                    LY("ra", "tới đó tao chém hết", "tretrau"),
                    L("đánh boss mà đứng như trời trồng thì được gì", "laolang"),
                    LY("hop", "hộp nhỏ ai thèm, anh chờ rương vàng", "daigia"),
                    LY("hop", "không được hộp thì được kinh nghiệm sống", "tauhai"),
                },
                ["cai"] = new[]
                {
                    L("đứng như trời trồng vẫn được hộp đấy, đố biết sao"),
                    LY("hop", "được hộp là được, đẹp hay không kệ", "caycu"),
                },
                ["chot"] = new[]
                {
                    L("boss đi rồi, ai được rương vàng thì khao, ai không được thì khao luôn cho đỡ buồn", "tauhai"),
                    L("thôi xong đợt rồi, đợt sau đi tiếp"),
                },
            },
            ["bossmap"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("ra", "boss {boss} vừa ra ở {map}, ai lên không"),
                    LY("vs", "canh {boss} cả tiếng, đi vệ sinh về thì đứa khác hốt", "caycu"),
                    LY("solo", "vừa solo {boss}, nhẹ nhàng", "khoedo"),
                    L("{boss} nhìn tui một cái rồi bỏ chạy, chắc nó sợ", "tauhai"),
                    L("ai vừa hốt {boss} vậy, khai ra", "hong"),
                    L("{boss} rơi đồ gì không ae"),
                },
                ["hoi"] = new[]
                {
                    L("{boss} khó không ae, đi một mình được không"),
                },
                ["dap"] = new[]
                {
                    L("đi một mình hơi khó, rủ thêm người"),
                    L("đi đông vào, nó đánh lan đấy", "totbung"),
                    L("anh đi một mình được, còn chú thì không", "khoedo"),
                },
                ["hua"] = new[]
                {
                    LY("ra", "{toi} cũng đang canh {boss}"),
                    LY("solo", "solo thật à, quay lại cho xem với", "hong"),
                },
                ["khia"] = new[]
                {
                    LY("ra", "{boss} mà cũng phải đi đông, gà thế", "laolang"),
                    LY("vs", "canh boss mà đi vệ sinh, đáng đời"),
                    LY("solo", "solo được thì giỏi, khoe làm gì", "caycu"),
                },
                ["cai"] = new[]
                {
                    LY("vs", "đi vệ sinh là nhu cầu, boss thì không"),
                },
                ["chot"] = new[]
                {
                    LY("vs", "boss thì ra lại, cơ hội đi vệ sinh thì không", "tauhai"),
                },
                ["ai_ok"] = new[]
                {
                    L("gg {ai}, hạ {boss} rồi à"),
                    L("{ai} hạ boss rồi, chúc mừng nhé", "totbung"),
                    L("{ai} hốt {boss} rồi kìa ae, có đồ gì không", "hong"),
                    L("{ai} ơi đồ boss bán không, em trả cao", "conbuon"),
                    L("{ai} hôm nay vượng khí, hạ boss là phải", "thayboi"),
                    L("{goi} {ai} giỏi thế, chỉ em đánh boss với", "gamo"),
                },
                ["ai_khia"] = new[]
                {
                    L("{ai} hốt boss của tôi đấy à", "caycu"),
                    L("hạ có con {boss} mà cũng lên hệ thống", "laolang"),
                    L("{ai} ra đây, đồ boss nộp lại", "tretrau"),
                    L("{boss} đấy anh để dành cho {ai} đấy", "daigia"),
                },
            },
            ["pk"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("solo", "đứa nào ở {map} ra solo không", "tretrau"),
                    LY("chem", "vừa chém [2|3] đứa ở {map}, gà quá", "tretrau"),
                    LY("chem", "bật Đồ sát rồi, gặp ai chém người đó", "tretrau"),
                    LY("bi", "đứa nào vừa giết tôi ở {map}, ra mặt", "caycu"),
                    LY("bi", "đang luyện công thì bị chém, chơi bẩn", "caycu"),
                    LY("bi", "ai vừa bị Đồ sát ở {map} đó, tui thấy hết rồi", "hong"),
                    LY("bi", "bị pk ba lần, giờ tui đi đâu cũng đi giữa đám đông", "tauhai"),
                    L("pk giờ toàn đánh hội đồng, hồi xưa solo mới là cao thủ", "laolang"),
                    LY("bi", "ai bị pk ở {map} thì qua đây mình đứng cùng", "totbung"),
                    LY("bi", "bị chém lúc đang lag, chết không kịp hiểu", "thanhlag"),
                    LY("bi", "tên đỏ ở {map} kìa ae, tránh ra"),
                    LY("diem", "điểm pk 8 rồi, giờ vào thành không được, ai mua hộ Tiêu Kiếp Tán với"),
                },
                ["hoi"] = new[]
                {
                    LY("dosat", "Đồ sát là gì vậy ạ, sao người ta đánh em", "gamo"),
                    LY("xoa", "điểm pk xóa thế nào ae"),
                    LY("xoa", "Tiêu Kiếp Tán mua ở đâu thế ae"),
                    LY("cho", "đứa nào biết chỗ nào nhiều người để pk không", "tretrau"),
                    LY("drama", "ai biết vụ hôm qua ở {map} không, kể tui nghe", "hong"),
                },
                ["dap"] = new[]
                {
                    LY("xoa", "tới Bộ đầu Biện Kinh đầu thú, ngồi đại lao là hết", "totbung"),
                    LY("cho", "chỗ nào có tên đỏ là chỗ đó đông, đông xác", "tauhai"),
                    LY("xoa", "mua Tiêu Kiếp Tán ở Ngự Các mục Bảo Đường, mỗi viên trừ một điểm"),
                    LY("xoa", "xóa làm gì, để đỏ cho người ta sợ", "tretrau"),
                    LY("dosat", "Đồ sát là đứa đánh mọi người, đứng xa ra là được", "laolang"),
                    LY("xoa", "tới Bộ đầu Biện Kinh đầu thú, nhớ mang theo gối", "tauhai"),
                    LY("dosat", "tên đỏ là Đồ sát đấy, gặp thì chạy vào thành", "totbung"),
                    LY("dosat", "Đồ sát là chế độ đánh mọi người, tên đỏ đấy, gặp thì tránh"),
                    LY("dosat", "Đồ sát là người đã chọn con đường cô đơn, đánh ai cũng được, không ai chơi cùng", "tauhai"),
                    LY("cho", "ra {map} ấy, giờ này đông người"),
                    LY("cho", "đi tìm người mà chém thì đừng hỏi ông", "laolang"),
                    LY("drama", "nghe nói có đứa tên đỏ chém cả bãi"),
                    LY("drama", "vụ đó tui có mặt, tui là người nằm", "tauhai"),
                },
                ["hua"] = new[]
                {
                    LY("bi", "{toi} cũng vừa bị chém ở đó"),
                    LY("bi", "thằng tên đỏ đó giết tôi hai lần rồi", "caycu"),
                    L("có ai quay lại cảnh đó không, tui muốn xem", "hong"),
                    LY("chem", "chém ai thế, kể nghe", "hong"),
                    LY("solo", "ai nhận lời thì báo, tui ra xem", "hong"),
                    LY("diem", "tới Bộ đầu Biện Kinh đầu thú đi, ngồi đại lao là sạch", "totbung"),
                },
                ["khia"] = new[]
                {
                    LY("bi", "bị giết thì về luyện thêm đi", "tretrau"),
                    LY("bi", "đứng giữa bãi mà bị chém thì trách ai", "laolang"),
                    LY("bi", "{ten} chết nhiều quá, chắc được miễn phí một suất hồi sinh", "tauhai"),
                    LY("bi", "gà thì đừng ra ngoài thành"),
                    LY("chem", "chém người luyện công thì giỏi gì", "caycu"),
                    LY("chem", "chém mấy đứa gà mà cũng khoe", "laolang"),
                    LY("chem", "gặp đúng người là biết tay"),
                    LY("solo", "solo thì solo, sợ gì", "caycu"),
                    LY("solo", "chưa đủ tuổi solo với ông đâu", "laolang"),
                    LY("diem", "đỏ tới 8 điểm thì chịu rồi, đừng mong ai mua hộ"),
                },
                ["cai"] = new[]
                {
                    LY("bi", "đánh lén thì giỏi, solo xem nào", "caycu"),
                    L("ra đây, nói nhiều thế", "tretrau"),
                    LY("bi", "lag nên mới chết, không thì còn lâu", "thanhlag"),
                    LY("chem", "hội đồng mà cũng khoe"),
                },
                ["chot"] = new[]
                {
                    L("thôi ae, oán oán tương báo bao giờ mới xong, đi cày đi", "tauhai"),
                    L("ai muốn đi bãi an toàn thì vào đội mình", "totbung"),
                    L("hẹn mai, nhớ mang nhiều bình vào", "tretrau"),
                },
            },
            ["chet"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    L("lại chết, mất [nửa|một phần ba] cấp", "caycu"),
                    L("đi {map} một mình bị quái vây chết", "caycu"),
                    L("chết vì lag, đứng dậy thì quái vẫn đứng đó cười", "thanhlag"),
                    L("tui vừa chết kiểu rất đẹp, quái cũng phải vỗ tay", "tauhai"),
                    L("em chết hoài ở {map}, có ai đi cùng em không ạ", "gamo"),
                    L("chết vì đồ quá xịn, quái ganh tị", "khoedo"),
                    L("ai vừa chết ở {map} không, thấy xác nằm la liệt", "hong"),
                    L("hôm nay hạn tam tai, ra đường là chết", "thayboi"),
                    L("hết thuốc giữa bãi, chết như ngóe"),
                },
                ["hua"] = new[]
                {
                    L("{toi} cũng vừa nằm ở đó"),
                    L("lần sau mang thêm bình nhé {ten}", "totbung"),
                    L("cần ai đi cùng thì gọi mình", "totbung"),
                    L("chết là giải hạn, chết xong là hên", "thayboi"),
                },
                ["khia"] = new[]
                {
                    L("chết mà cũng lên kênh thế giới báo", "laolang"),
                    L("gà", "tretrau"),
                    L("{ten} chết nhiều tới mức quái quen mặt rồi", "tauhai"),
                    L("ai bảo đi một mình"),
                },
                ["cai"] = new[]
                {
                    L("lần đầu đi bãi đó, ai biết"),
                    L("cười đi, mai tới lượt", "caycu"),
                },
                ["chot"] = new[]
                {
                    L("thôi chết là chuyện thường, sống mới là chuyện lạ", "tauhai"),
                },
            },
            ["loidai"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("solo", "lên lôi đài với tao không, ai thua mất bình", "tretrau"),
                    LY("thua", "thua lôi đài vì đối thủ uống bình đúng lúc, cay", "caycu"),
                    LY("thang", "thắng [5|7] trận lôi đài liền, mời người tiếp theo", "khoedo"),
                    L("lôi đài bây giờ toàn đứa chạy vòng vòng, hồi xưa đứng đánh", "laolang"),
                    L("lên lôi đài, tui chưa đánh đã xin hàng, đối thủ tưởng tui có âm mưu", "tauhai"),
                    L("có ai xem trận lôi đài vừa rồi không, hay [vl|vãi]", "hong"),
                    L("lên lôi đài thì lag, xuống lôi đài thì hết lag, lạ ghê", "thanhlag"),
                    L("lôi đài hôm nay đông thế"),
                },
                ["hoi"] = new[]
                {
                    LY("binh", "lôi đài uống được mấy bình vậy ae"),
                    LY("mat", "lên lôi đài có mất gì không ạ", "gamo"),
                },
                ["dap"] = new[]
                {
                    LY("binh", "ba bình thôi, uống khôn vào"),
                    LY("mat", "thua chỉ mất mặt thôi, không mất đồ đâu", "totbung"),
                    LY("mat", "lôi đài thua không mất gì đâu, mất mặt thôi"),
                },
                ["hua"] = new[]
                {
                    LY("thua", "{toi} cũng thua trận vừa rồi"),
                    L("đông thật, xếp hàng mãi mới tới lượt"),
                    L("trận nào hay nhớ gọi tui", "hong"),
                    LY("thang", "thắng liền thế à, khoe bảng đi", "hong"),
                },
                ["khia"] = new[]
                {
                    LY("thua", "thua thì về luyện, lôi đài không có chỗ cho gà", "tretrau"),
                    LY("thang", "thắng mấy con gà thì khoe làm gì"),
                },
                ["cai"] = new[]
                {
                    LY("thang", "gà thì lên đây đánh với anh xem", "khoedo"),
                    LY("thang", "thắng là thắng, gà hay không ai biết"),
                },
                ["chot"] = new[]
                {
                    L("lôi đài là nơi kết bạn, kết xong rồi đánh nhau", "tauhai"),
                },
            },
            ["chientruong"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("ru", "Nhạn Môn Quan đông không ae, đi chiến trường không"),
                    LY("solo", "phe Liêu đâu ra đây, tao đứng đầu cầu", "tretrau"),
                    LY("thua", "phe mình thua vì đứa nào cứ đứng nhặt đồ", "caycu"),
                    L("chiến trường giờ không ai giữ đội hình, tụi nhỏ toàn chạy lung tung", "laolang"),
                    L("vào chiến trường tui chạy nhầm sang phe bên kia, họ tưởng tui là gián điệp", "tauhai"),
                    L("nghe nói phe Tống thắng liền [3|4] trận rồi", "hong"),
                    LY("thang", "vừa đứng đầu bảng điểm chiến trường", "khoedo"),
                    LY("ru", "ai vào chiến trường lần đầu thì đi sau mình", "totbung"),
                },
                ["hoi"] = new[]
                {
                    LY("o", "chiến trường vào ở đâu ạ", "gamo"),
                    LY("dong", "hôm nay phe nào đông hơn ae"),
                },
                ["dap"] = new[]
                {
                    LY("o", "ra Nhạn Môn Quan, tới giờ là vào"),
                    LY("dong", "phe nào đông thì không biết, phe nào thắng thì biết sau"),
                    LY("dong", "phe nào có ông thì phe đó đông", "laolang"),
                },
                ["hua"] = new[]
                {
                    LY("ru", "{toi} phe Tống, đi chung không"),
                    LY("thua", "phe nào cũng có đứa đứng nhặt đồ"),
                    LY("thang", "đứng đầu bảng thật à, khoe ảnh đi", "hong"),
                },
                ["khia"] = new[]
                {
                    L("phe Liêu hôm nay ngủ hết rồi à"),
                    L("phe mày toàn gà, sang phe tao đi", "tretrau"),
                    LY("thang", "đứng đầu nhờ đồng đội thôi", "caycu"),
                    LY("solo", "hô to thế, lát gặp Liêu thật thì chạy", "laolang"),
                },
                ["cai"] = new[]
                {
                    L("phe nào thắng thì biết, đừng nói trước"),
                },
                ["chot"] = new[]
                {
                    L("Tống hay Liêu không quan trọng, quan trọng là về được nhà", "tauhai"),
                },
            },
            ["cuonghoa"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("tach", "đập +{n} tạch [3|4] lần liền, bỏ game", "caycu"),
                    LY("tach", "vừa tụt từ +{n} xuống, mất cả tháng cày", "caycu"),
                    LY("tach", "đập đồ toàn tạch, chắc thợ rèn ghét tôi", "caycu"),
                    LY("meo", "muốn đập +12 thì đập lúc ba giờ sáng, quay mặt về hướng bắc", "thayboi"),
                    LY("meo", "hôm nay mệnh Kim, đập vũ khí là ăn", "thayboi"),
                    LY("meo", "trước khi đập nhớ thắp nhang cho thợ rèn", "thayboi"),
                    LY("an", "+{n} ăn ngay phát đầu, nhân phẩm vô cực", "khoedo"),
                    LY("tach", "đập đồ tạch, tui chuyển sang nghề bán sắt vụn", "tauhai"),
                    LY("giau", "đập hỏng thì mua cái khác đập tiếp, có gì đâu", "daigia"),
                    LY("tach", "cường hóa là gì vậy ạ, em đập thử bị tụt", "gamo"),
                    LY("via", "ai vừa lên +12 trên hệ thống vậy, xin vía", "hong"),
                    LY("meo", "đập đồ phải có kinh nghiệm, cứ bấm bừa thì tạch là đúng", "laolang"),
                    L("đang đập thì lag, không biết ăn hay tạch, hồi hộp", "thanhlag"),
                    LY("tach", "tuần này đập đồ toàn tạch, chắc hệ thống ghét {toi}"),
                },
                ["hoi"] = new[]
                {
                    LY("tile", "ae đập từ +9 lên +10 dễ không"),
                    LY("mat", "đập tạch có mất đồ không ạ", "gamo"),
                },
                ["dap"] = new[]
                {
                    LY("mat", "tạch chỉ tụt cấp cường hóa thôi, không mất đồ", "totbung"),
                    LY("mat", "không mất đồ, chỉ mất niềm tin vào cuộc sống", "tauhai"),
                    LY("tile", "tỉ lệ thì trời biết, nhưng đập sau khi ăn sáng thì cao hơn", "thayboi"),
                    LY("tile", "tỉ lệ thấp, đừng đập lúc đang cay", "laolang"),
                    LY("tile", "tỉ lệ năm mươi năm mươi, ăn hoặc không ăn", "tauhai"),
                    LY("tile", "càng lên cao càng khó, đập +10 trở lên là cầu trời"),
                    LY("mat", "tạch là về +0, nhớ định hồn trước rồi hẵng đập"),
                },
                ["hua"] = new[]
                {
                    LY("tach", "{toi} cũng vừa tạch, đứng chung hội nhé"),
                    LY("tach", "tạch [5|6] lần rồi, tôi hiểu cảm giác", "caycu"),
                    LY("tach", "tạch là do sai giờ, lần sau hỏi thầy", "thayboi"),
                    LY("tach", "hôm nay ai cũng tạch, chắc hệ thống đang đói", "hong"),
                    LY("an", "xin vía phát", "hong"),
                    LY("an", "+{n} đẹp đấy, gg"),
                    LY("meo", "dạ để em thử ạ", "gamo"),
                    LY("meo", "thật không thầy, tui thử luôn", "hong"),
                    LY("giau", "anh cho em xin cái hỏng ạ", "gamo"),
                    LY("via", "vía anh đây, cầm lấy", "khoedo"),
                },
                ["khia"] = new[]
                {
                    LY("tach", "đập mà không tính giờ, tạch là đúng", "laolang"),
                    LY("tach", "đập +{n} mà cũng than, anh đập chơi chơi", "daigia"),
                    LY("tach", "tạch nhiều thế, thợ rèn sắp mua được nhà rồi", "tauhai"),
                    L("gà mà đòi đập +12", "tretrau"),
                    L("nhân phẩm có hạn, đập ít thôi"),
                    LY("an", "may thôi, lần sau tạch", "caycu"),
                    LY("meo", "mê tín vừa thôi", "laolang"),
                    LY("meo", "làm theo rồi vẫn tạch đây này", "caycu"),
                    LY("giau", "giàu thì nói làm gì", "caycu"),
                    LY("via", "vía người khác không đập hộ được đâu", "laolang"),
                },
                ["cai"] = new[]
                {
                    LY("tach", "đập thử đi rồi nói", "caycu"),
                    LY("meo", "không tin thì thôi, mai tạch đừng kêu thầy", "thayboi"),
                    LY("tach", "tạch đâu phải do {toi} muốn"),
                },
                ["chot"] = new[]
                {
                    L("thôi để đồ +0 cho an toàn, không tạch được nữa", "tauhai"),
                    L("thầy nói rồi, mai ngày tốt, giờ đi ngủ", "thayboi"),
                },
                ["ai_ok"] = new[]
                {
                    L("gg {ai}, +{n} rồi kìa"),
                    L("chúc mừng {ai}, +{n} đẹp quá", "totbung"),
                    L("{ai} lên +{n} rồi kìa ae, xin vía", "hong"),
                    L("{ai} đập đúng giờ hoàng đạo đấy, thầy nói rồi", "thayboi"),
                    L("{ai} ơi món +{n} đó bán không, giá tốt", "conbuon"),
                    L("oa {goi} {ai} giỏi thế, chỉ em với", "gamo"),
                },
                ["ai_khia"] = new[]
                {
                    L("{ai} may thôi, lần sau tạch", "caycu"),
                    L("+{n} mà cũng lên hệ thống", "laolang"),
                    L("+{n} à, anh có cái +{n} để làm móc treo áo", "daigia"),
                    L("đồ +{n} mà người gà thì cũng vậy", "tretrau"),
                },
                ["ai_fail"] = new[]
                {
                    L("chia buồn {ai}, đập lại đi"),
                    L("{ai} đừng buồn, đập lại là ăn", "totbung"),
                    L("{ai} đập sai giờ rồi, hỏi thầy trước có phải hơn không", "thayboi"),
                    L("{ai} tạch kìa ae, ôi nhân phẩm", "hong"),
                    L("{ai} vừa góp tiền cho thợ rèn mua nhà", "tauhai"),
                    L("{ai} cũng tạch à, chào mừng vào hội", "caycu"),
                    L("{ai} tạch kìa ae, gà quá", "tretrau"),
                    L("đập kiểu {ai} thì tạch là đúng", "laolang"),
                },
            },
            ["daquy"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("khoe", "khảm được viên đá cấp [3|4] rồi ae"),
                    LY("tach", "khảm đè nhầm lỗ, viên đá cũ bay mất, cay", "caycu"),
                    LY("ton", "đục một cái lỗ tốn đủ bốn loại đá, nghèo luôn", "caycu"),
                    LY("khoe", "mua nguyên túi đá quý, khảm kín lỗ", "daigia"),
                    LY("meo", "đá đỏ hợp mệnh Hỏa, mệnh Thủy thì khảm đá xanh", "thayboi"),
                    LY("mua", "thu mua đá quý giá cao, ai bán nhắn em", "conbuon"),
                    LY("khoe", "áo anh giờ kín lỗ đá, nhìn lấp lánh", "khoedo"),
                    LY("khoe", "tui khảm đá vào cái quần, giờ đi đâu cũng lấp lánh", "tauhai"),
                    LY("ton", "ghép bốn viên mới ra một viên cấp trên, tốn [vl|thật]"),
                    L("nghe nói Hoàn Nhan Hy Y từng đục lỗ trên cả cái nồi", "hong"),
                },
                ["hoi"] = new[]
                {
                    LY("lo", "đá quý khảm vào đâu vậy ạ, em có mấy viên", "gamo"),
                    LY("o", "Hoàn Nhan Hy Y đứng đâu vậy ae"),
                    LY("lo", "món nào mới đục lỗ được vậy"),
                },
                ["dap"] = new[]
                {
                    LY("o", "Hoàn Nhan Hy Y ở Tương Dương, đục lỗ khảm đá ở đó"),
                    LY("lo", "món nào có trong bảng đục lỗ mới đục được, xem thẻ đồ ấy"),
                    LY("lo", "món có lỗ mới khảm được, không có lỗ thì khảm vào mắt à", "laolang"),
                    LY("lo", "nhìn thẻ đồ có khối Đá quý là biết, khảm đè thì mất viên cũ đấy", "totbung"),
                },
                ["hua"] = new[]
                {
                    LY("ton", "{toi} cũng đang gom đá"),
                    LY("khoe", "đá nhìn đẹp thật, khoe ảnh đi", "hong"),
                    LY("tach", "{toi} cũng từng khảm đè mất viên cấp cao, đau lòng"),
                    LY("ton", "đá đắt thật, gom mãi chưa đủ"),
                    LY("mua", "em cũng thu, trả cao hơn", "conbuon"),
                    LY("meo", "dạ mệnh em là gì ạ", "gamo"),
                },
                ["khia"] = new[]
                {
                    LY("khoe", "đá cấp thấp thế mà cũng khoe", "daigia"),
                    LY("khoe", "khảm đá trước khi có đồ xịn là phí", "laolang"),
                    LY("meo", "đá là đá, mệnh gì ở đây", "laolang"),
                },
                ["cai"] = new[]
                {
                    L("đá nào cũng là đá, có còn hơn không"),
                },
                ["chot"] = new[]
                {
                    L("thôi để dành đá xây nhà", "tauhai"),
                },
            },
            ["sukien"] = new Dictionary<string, GhLine[]>
            {
                ["hoi"] = new[]
                {
                    LY("banh", "sự kiện tháng này ra bánh gì vậy ae"),
                    LY("banh", "bánh sự kiện ăn được không ạ", "gamo"),
                    LY("banh", "bánh sự kiện dùng làm gì vậy ạ", "gamo"),
                    LY("hop", "Hộp Hên Xui mở cái một hay mở cả chồng thì hên hơn ae"),
                },
                ["mo"] = new[]
                {
                    LY("xui", "mở [10|20] Hộp Hên Xui, ra toàn đồ xui", "caycu"),
                    LY("hen", "mở Hộp Hên Xui ra đồ xịn ngay phát đầu", "khoedo"),
                    LY("meo", "mở hộp phải xoa tay ba lần, thầy thử rồi", "thayboi"),
                    LY("xui", "Hộp Hên Xui đúng tên thật, tui xui", "tauhai"),
                    L("ai mở hộp ra đồ hiếm chưa, khoe đi", "hong"),
                    LY("hen", "anh mở một trăm hộp, ra một đống, ai xin không", "daigia"),
                },
                ["dap"] = new[]
                {
                    LY("banh", "dùng ra phần thưởng, gom đủ thì đổi"),
                    LY("hop", "mở kiểu gì cũng xui như nhau, đừng hy vọng"),
                    LY("hop", "mở cái một, mỗi cái một lời cầu", "thayboi"),
                    LY("hop", "mở cả chồng cho xui một lần rồi thôi", "tauhai"),
                },
                ["hua"] = new[]
                {
                    LY("xui", "{toi} cũng mở toàn đồ xui"),
                    LY("hen", "xin vía mở hộp", "hong"),
                    LY("meo", "dạ em xoa rồi ạ, vẫn xui", "gamo"),
                },
                ["khia"] = new[]
                {
                    LY("xui", "mở hộp mà mong ra đồ xịn, ngây thơ"),
                    LY("hen", "hên một lần thôi", "caycu"),
                },
                ["cai"] = new[]
                {
                    LY("xui", "không mở sao biết hên hay xui"),
                },
                ["chot"] = new[]
                {
                    L("hộp hên xui, mở ra thì xui, không mở thì hên", "tauhai"),
                },
            },
            ["dem"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    L("[hai|ba] giờ sáng rồi mà server vẫn có người"),
                    L("đêm khuya mạng mượt hẳn, giờ mới là giờ chơi", "thanhlag"),
                    L("thức đêm cày mà vẫn bị pk, đời", "caycu"),
                    L("ai còn thức thì điểm danh, ai ngủ rồi thì thôi khỏi", "tauhai"),
                    L("đêm rồi mà kênh thế giới vẫn đông", "hong"),
                    L("tụi nhỏ ngủ hết rồi, giờ là giờ của người lớn", "laolang"),
                    L("khuya rồi, ae nhớ ngủ sớm mai còn đi làm", "totbung"),
                    L("em thức đêm cày, mai mẹ em mắng mất", "gamo"),
                    L("đêm rồi mấy đứa luyện công ngủ gật, đi chém thôi", "tretrau"),
                    L("đêm nay ai đi Tàng Kiếm không, vắng người đỡ tranh"),
                },
                ["hoi"] = new[]
                {
                    L("ae còn ai thức không"),
                },
                ["dap"] = new[]
                {
                    L("còn tui, tui là cú đêm chuyên nghiệp", "tauhai"),
                    L("còn đây, chưa ngủ được"),
                },
                ["hua"] = new[]
                {
                    L("{toi} cũng chưa ngủ"),
                },
                ["khia"] = new[]
                {
                    L("thức đêm cày mà vẫn chưa lên cấp", "laolang"),
                    L("còn thức à, mai lại ngủ gật"),
                },
                ["cai"] = new[]
                {
                    L("ngủ thì ai cày cho"),
                },
                ["chot"] = new[]
                {
                    L("thôi đi ngủ đi ae, mai cày tiếp", "totbung"),
                    L("ngủ ngon ae, mơ thấy +15 nhé", "tauhai"),
                },
            },
            ["caycap"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("cay", "cày {map} cả buổi mới lên nửa cấp"),
                    LY("chet", "chết một phát mất sạch kinh nghiệm cả buổi", "caycu"),
                    L("cấp {lvl} giờ dễ, hồi xưa cày cả tháng", "laolang"),
                    LY("nhanh", "một ngày lên [2|3] cấp, ai bằng", "khoedo"),
                    LY("cay", "treo máy cả đêm, sáng dậy thấy nhân vật đứng ngắm tường", "thanhlag"),
                    LY("cay", "tui cày ở {map}, giờ quái quen mặt chào tui luôn", "tauhai"),
                    L("cấp {lvl} rồi mà em vẫn chưa biết đánh ạ", "gamo"),
                    LY("ru", "ai cần đi cày chung ở {map} thì vào đội mình", "totbung"),
                    LY("solo", "cày chán rồi, cho tao đứa nào solo", "tretrau"),
                    LY("cay", "cấp càng cao càng lâu lên, nản"),
                    LY("viec", "Khấu Chuẩn giao việc nhiều tới mức tui tưởng ông ấy là sếp tui", "tauhai"),
                },
                ["hoi"] = new[]
                {
                    L("cấp {lvl} cày đâu nhanh nhất ae"),
                },
                ["dap"] = new[]
                {
                    L("ra {map}, quái đông, ít người"),
                    L("cày chăm vào, hỏi nhiều không lên cấp được đâu", "laolang"),
                    L("cày ở nhà, ngủ một giấc dậy là xong", "tauhai"),
                },
                ["hua"] = new[]
                {
                    LY("cay", "{toi} cũng đang cày ở đó"),
                    LY("chet", "{toi} cũng vừa mất nửa cấp vì chết"),
                    LY("nhanh", "cày gì mà nhanh thế, chỉ với", "hong"),
                    LY("ru", "cho {toi} một chân"),
                    LY("viec", "{toi} cũng đang chạy việc cho Khấu Chuẩn đây"),
                },
                ["khia"] = new[]
                {
                    LY("cay", "cấp {lvl} mà than, chưa thấy gì", "laolang"),
                    LY("cay", "cày cả ngày mà vẫn cấp thấp thế", "tretrau"),
                    LY("nhanh", "chắc không ngủ", "caycu"),
                    LY("solo", "cày chưa xong đã đòi solo", "laolang"),
                    LY("viec", "việc nhiều thì làm, kêu ca gì", "laolang"),
                },
                ["cai"] = new[]
                {
                    LY("cay", "cày bao lâu thì kệ {toi}"),
                },
                ["chot"] = new[]
                {
                    L("cày cấp như trồng cây, ngồi nhìn thì không lớn", "tauhai"),
                },
                ["ai_ok"] = new[]
                {
                    L("gg {ai}, cấp {n} rồi à"),
                    L("chúc mừng {ai} lên cấp {n}", "totbung"),
                    L("{ai} lên cấp {n} kìa, cày gì mà nhanh thế", "hong"),
                    L("{goi} {ai} cấp {n} rồi, chỉ em cách cày với", "gamo"),
                    L("{ai} lên cấp đúng giờ đẹp, sau này đập đồ ăn", "thayboi"),
                },
                ["ai_khia"] = new[]
                {
                    L("cấp {n} mà cũng thông báo", "laolang"),
                    L("cấp {n} thôi mà, tao {lvl} rồi", "tretrau"),
                    L("{ai} cày ngày cày đêm à, không ngủ à", "caycu"),
                    L("cấp {n}, anh lên cái vèo", "daigia"),
                },
            },
            ["tien"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("gia", "giá tinh thiết hôm nay xuống rồi ae, ai bán nhanh tay", "conbuon"),
                    LY("gia", "đồ ở chợ {thanh} rẻ hơn chỗ khác, ai buôn thì đi", "conbuon"),
                    LY("daugia", "đấu giá phiên sau có món ngon, ae chuẩn bị ví", "conbuon"),
                    LY("daugia", "anh vừa vét sạch phiên đấu giá, ai cần thì ra giá", "daigia"),
                    LY("giau", "tiền không thành vấn đề, vấn đề là không có gì để mua", "daigia"),
                    LY("daugia", "đấu giá bị đứa nào vượt giá phút cuối, cay", "caycu"),
                    LY("ngheo", "ví tui mỏng tới mức gió thổi bay", "tauhai"),
                    LY("daugia", "ai mua món Thần binh trên đấu giá vậy, giàu thế", "hong"),
                    L("hồi xưa một vàng mua được cả bộ đồ", "laolang"),
                    LY("gia", "Ngự Các giờ bán gì cũng đắt"),
                },
                ["hoi"] = new[]
                {
                    LY("ban", "em có mấy món đồ không dùng, bán ở đâu ạ", "gamo"),
                    LY("gia", "Nữ Oa Tinh Thạch giờ giá bao nhiêu vậy ae"),
                    LY("ban", "bán đồ cho thương nhân hay bày sạp lời hơn ạ", "gamo"),
                    LY("gia", "tinh thiết giờ giá bao nhiêu một khối ae", "conbuon"),
                    LY("do", "đồ xịn nhất cấp {lvl} là gì, anh mua luôn", "daigia"),
                },
                ["dap"] = new[]
                {
                    LY("ban", "bày sạp lời hơn, nhưng phải ngồi chờ", "conbuon"),
                    LY("ban", "món nào không dùng thì bán cho thương nhân, đỡ mất công", "totbung"),
                    LY("ban", "bán cho thương nhân thì nhanh, bày sạp thì lời hơn"),
                    LY("gia", "giá bao nhiêu anh mua hết", "daigia"),
                    LY("do", "đồ xịn sạp em có đủ, ghé xem đi", "conbuon"),
                    LY("do", "đồ xịn không bằng tay xịn", "laolang"),
                    LY("do", "xem ở bảng Chợ, đồ xịn có cả đấy"),
                    LY("gia", "giá lên xuống theo giờ, hỏi em lúc nào em báo lúc đó", "conbuon"),
                    L("xem ở bảng Chợ ấy, có giá hết"),
                },
                ["hua"] = new[]
                {
                    LY("gia", "{toi} cũng thấy giá dạo này lên"),
                    LY("gia", "giá này ai bán thì nhắn em, em thu hết", "conbuon"),
                    LY("ngheo", "{toi} cũng nghèo, ví toàn bụi"),
                    LY("daugia", "phiên sau có gì hay báo tui", "hong"),
                    LY("giau", "cho em xin ít ạ", "gamo"),
                },
                ["khia"] = new[]
                {
                    LY("daugia", "nghèo thì đừng đi đấu giá", "daigia"),
                    LY("gia", "không biết buôn thì đừng than", "conbuon"),
                    LY("giau", "{ten} giàu tới mức mua cả Ngự Các", "tauhai"),
                    LY("ngheo", "nghèo thì đi cày đi chú em", "daigia"),
                },
                ["cai"] = new[]
                {
                    L("nghèo nhưng có nghĩa khí"),
                    LY("giau", "giàu thì giỏi lắm à", "caycu"),
                },
                ["chot"] = new[]
                {
                    L("thôi ae, tiền nhiều để làm gì, để đập đồ tạch chứ gì", "tauhai"),
                    L("mua bán vui vẻ, ai cần gì ghé sạp em", "conbuon"),
                },
            },
            ["ngua"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("khoe", "con ngựa mới của anh đẹp không ae", "khoedo"),
                    LY("khoe", "thời trang mới mặc vào, đứng giữa thành ai cũng nhìn", "khoedo"),
                    LY("khoe", "mua luôn [2|3] con ngựa, mỗi ngày cưỡi một con", "daigia"),
                    LY("cham", "ngựa tui chạy chậm tới mức tui xuống đẩy", "tauhai"),
                    LY("cham", "ngựa đi được nửa đường hết thể lực, phải đi bộ", "caycu"),
                    LY("khoe", "ai mặc bộ thời trang hồng ở {thanh} vậy, nổi thế", "hong"),
                    L("cưỡi ngựa lag, ngựa đi trước người đi sau", "thanhlag"),
                    L("con ngựa trắng kia đẹp nhỉ"),
                },
                ["hoi"] = new[]
                {
                    LY("mua", "thú cưỡi mua ở đâu ạ, đi bộ mỏi chân quá", "gamo"),
                    LY("nhanh", "ngựa nào chạy nhanh nhất vậy ae"),
                },
                ["dap"] = new[]
                {
                    LY("nhanh", "con đắt nhất là nhanh nhất", "daigia"),
                    LY("mua", "mua ở Ngự Các, nhớ cho ăn cho đủ", "totbung"),
                    LY("mua", "thú cưỡi bán ở Ngự Các ấy"),
                    LY("nhanh", "ngựa nào cũng nhanh hơn đi bộ"),
                    LY("nhanh", "ngựa nhanh nhất là ngựa của người khác", "tauhai"),
                },
                ["hua"] = new[]
                {
                    L("{toi} cũng thích con đó"),
                    LY("cham", "ngựa {toi} cũng thế, cho ăn hoài vẫn chậm"),
                    LY("khoe", "đẹp thật, mua ở đâu thế"),
                },
                ["khia"] = new[]
                {
                    LY("khoe", "ngựa xịn mà cưỡi không biết đường thì cũng thế", "laolang"),
                    LY("khoe", "mặc đẹp mà đánh gà"),
                    LY("cham", "bán đi mua con khác", "daigia"),
                },
                ["cai"] = new[]
                {
                    LY("khoe", "đẹp là được, đánh gà kệ anh", "khoedo"),
                },
                ["chot"] = new[]
                {
                    L("thôi đi bộ cho khỏe, ngựa để làm cảnh", "tauhai"),
                },
            },
            ["phai"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    L("phái nào giờ mạnh nhất vậy ae"),
                    L("{phai} là phái mạnh nhất, ai cãi ông nghe", "laolang"),
                    L("{phai} mà gặp {phai2} thì {phai2} chỉ có chạy", "tretrau"),
                    L("{phai} bị chê yếu mãi, có ai chơi thử chưa mà chê", "caycu"),
                    L("chọn phái theo tên cho đẹp, mạnh yếu tính sau", "tauhai"),
                    L("em nên vào phái nào ạ, em thích đánh xa", "gamo"),
                    L("nghe nói {phai2} sắp được tăng sức mạnh, thật không ae", "hong"),
                    L("{phai} mà cao thủ như anh thì phái nào cũng thua", "khoedo"),
                    L("phái nào cũng có cái hay, đừng chê nhau", "totbung"),
                    L("đố ae {phai} với {phai2} phái nào đánh boss nhanh hơn"),
                },
                ["hoi"] = new[]
                {
                    L("{phai2} cộng điểm thế nào cho mạnh ae"),
                },
                ["dap"] = new[]
                {
                    L("cộng theo tiềm năng chính, đừng sáng tạo", "laolang"),
                    L("cộng hết vào may mắn, rồi cầu nguyện", "tauhai"),
                    L("tùy nhánh, mỗi nhánh một kiểu"),
                },
                ["hua"] = new[]
                {
                    L("{phai} cũng được, chủ yếu ở người chơi"),
                },
                ["khia"] = new[]
                {
                    L("phái mạnh mà người chơi gà thì cũng vậy", "laolang"),
                    L("tùy người, có người chơi phái nào cũng gà"),
                },
                ["cai"] = new[]
                {
                    L("mạnh yếu ra lôi đài là biết"),
                },
                ["chot"] = new[]
                {
                    L("phái nào cũng mạnh, chỉ có tui là yếu", "tauhai"),
                    L("thôi phái nào cũng vui, quan trọng là chơi cùng nhau", "totbung"),
                },
            },
            ["doithuong"] = new Dictionary<string, GhLine[]>
            {
                ["mo"] = new[]
                {
                    LY("an", "ăn tối xong lên game, ăn no quá đánh không nổi", "tauhai"),
                    L("mất điện, đang chơi bằng điện thoại, lag gấp đôi", "thanhlag"),
                    L("em vừa đi học về ạ", "gamo"),
                    L("đi làm cả ngày mệt, vào game lại bị pk", "caycu"),
                    LY("an", "ae ăn gì chưa, kể nghe với", "hong"),
                    L("trời mưa, ae ở nhà cày cho vui", "totbung"),
                    L("ông chơi game này từ hồi tụi bây chưa đi học", "laolang"),
                    LY("an", "vừa đi ăn nhà hàng về, lên game khoe tí", "daigia"),
                    L("vừa đi chợ thật về, giờ đi chợ trong game", "conbuon"),
                    L("mai thi mà tao vẫn ngồi đây, đỉnh chưa", "tretrau"),
                    L("nay cuối tuần, cày cả ngày thôi"),
                    L("ngoài trời nắng quá, ở nhà chơi game là đúng"),
                },
                ["hoi"] = new[]
                {
                    L("ae ăn gì tối nay vậy"),
                },
                ["dap"] = new[]
                {
                    L("ăn mì gói, giống tiền trong ví", "tauhai"),
                    L("tui ăn bún, mà sao hỏi vậy, có kèo à", "hong"),
                    L("ăn cơm rồi, giờ cày"),
                },
                ["hua"] = new[]
                {
                    LY("an", "{toi} cũng vừa ăn xong"),
                    L("{toi} cũng thế"),
                    L("đời game thủ là vậy", "tauhai"),
                    L("kể tiếp đi", "hong"),
                },
                ["khia"] = new[]
                {
                    LY("an", "hỏi ăn gì làm gì, lo cày đi", "laolang"),
                    L("chuyện đời thì để ngoài đời kể", "laolang"),
                },
                ["cai"] = new[]
                {
                    L("hỏi thăm nhau tí cũng không được à"),
                },
                ["chot"] = new[]
                {
                    L("thôi ăn no rồi đi đánh boss cho tiêu cơm", "tauhai"),
                },
            },
            ["chung"] = new Dictionary<string, GhLine[]>
            {
                ["hua"] = new[]
                {
                    L("chuẩn"),
                    L("nghe hợp lý đấy"),
                    L("đồng ý"),
                    L("thế à"),
                    L("{ten} nói đúng [đấy|rồi]"),
                    L("nghe xong tui thấy đời đẹp hẳn", "tauhai"),
                    L("hay đấy, kể tiếp đi", "hong"),
                    L("dạ đúng rồi ạ", "gamo"),
                    L("ừ, có gì cứ nói", "totbung"),
                },
                ["khia"] = new[]
                {
                    L("ai hỏi"),
                    L("nói như đúng rồi"),
                    L("xàm"),
                    L("tụi nhỏ bây giờ nói gì cũng tự tin", "laolang"),
                    L("nói nhiều thế, gà", "tretrau"),
                    L("thật không đấy", "caycu"),
                },
                ["cai"] = new[]
                {
                    L("nói gì nói lại xem"),
                    L("gà còn to mồm"),
                    L("thích thì nhích"),
                    L("ai cần mày khen"),
                    L("cãi cùn"),
                    L("trẻ trâu à"),
                    L("ra đây solo"),
                    L("để xem ai gà"),
                    L("ra Tuyền Châu nói chuyện"),
                },
                ["chot"] = new[]
                {
                    L("thôi không chấp"),
                    L("thôi bỏ đi"),
                    L("ok mày nhất"),
                    L("cãi với trẻ con mệt"),
                    L("out đây, không rảnh"),
                    L("nói chuyện với đầu gối còn hơn"),
                    L("thôi hòa, ai về nhà nấy", "tauhai"),
                },
            },
        };
        /// <summary>Câu theo phái, rồi theo loại (tuhao, choc, khen, benh, bi_choc)</summary>
        public static readonly Dictionary<string, Dictionary<string, GhLine[]>> PHAI = new Dictionary<string, Dictionary<string, GhLine[]>>
        {
            ["thieulam"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("thiên hạ công phu xuất Thiếu Lâm, nghe câu đó chưa"),
                    L("Thiếu Lâm lấy thủ làm công, đứng trước cho ae đánh sau"),
                    L("Võ Tông một tay đấm boss, một tay lần tràng hạt"),
                    L("Thiếu Lâm là Thái Sơn Bắc Đẩu, phái khác đứng sau xếp hàng"),
                    L("ăn chay mà đứng đỡ đòn cả buổi không ngã, ai làm được"),
                    L("Huyền Khổ đại sư dạy Võ Tông, đấm một quyền là mộc nhân xin nghỉ hưu"),
                    L("phương trượng Huyền Từ niệm một câu, cả Tung Sơn im phăng phắc"),
                },
                ["choc"] = new[]
                {
                    L("Thiếu Lâm đứng đỡ đòn thì giỏi, đánh thì thôi"),
                    L("sư mà cũng đi pk à, Phật tổ đang nhìn đấy"),
                    L("Tục Gia đánh cả buổi con quái vẫn còn nửa máu"),
                    L("{biet} đứng giữa nắng Tuyền Châu chói mắt quá"),
                    L("sư ăn chay mà sao đánh mặn thế"),
                    L("Thiếu Lâm cũng biết than à, tưởng chỉ biết niệm Phật"),
                    L("{biet} lại đi giảng đạo rồi"),
                    L("Huyền Bi đại sư dạy Tục Gia chỉ biết thủ, chắc ngày xưa bị đánh nhiều quá"),
                    L("phương trượng Huyền Từ ăn chay cả đời, nhìn đệ tử đi đánh heo chắc buồn lắm"),
                    L("Huyền Hối đại sư dạy Thiền Tăng đánh nhẹ như gãi lưng"),
                },
                ["khen"] = new[]
                {
                    L("có sư Thiếu Lâm đứng trước là yên tâm"),
                    L("Thiếu Lâm gom quái thì không ai bằng"),
                    L("Võ Tông đấm boss nhìn sướng mắt"),
                    L("đệ tử Huyền Khổ đại sư đấm đau thật"),
                },
                ["benh"] = new[]
                {
                    L("đừng có trêu sư, sư mà nổi giận thì cả bãi nằm"),
                    L("chọc Thiếu Lâm là chọc cả anh em chính phái đấy nhé"),
                    L("{ten} chọc sư làm gì, lúc nằm ai đứng trước đỡ cho"),
                },
                ["bi_choc"] = new[]
                {
                    L("A Di Đà Phật, thí chủ nói vậy là tạo nghiệp"),
                    L("sư ăn chay nhưng đấm mặn, ra đây"),
                    L("bần tăng không chấp, nhưng nắm đấm thì có chấp"),
                    L("chọc nhiều quá sư cho đi gặp Phật sớm"),
                    L("đầu trọc nhưng không rỗng, thí chủ thì chưa chắc"),
                    L("nói nữa bần tăng mách Huyền Khổ đại sư, đại sư không niệm kinh đâu, đại sư đấm"),
                },
            },
            ["vodang"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("Bắc tôn Thiếu Lâm, Nam sùng Võ Đang, nhớ chưa"),
                    L("kiếm Võ Đang đủ hệ, muốn ăn hệ nào cũng có"),
                    L("nhu thắng cương, đứng xa đánh vẫn đau"),
                    L("Võ Đang là phái nội công mạnh nhất, sách ghi thế"),
                    L("Tục Gia cầm bút đánh nhau, vừa đánh vừa viết sổ tội cho đối thủ"),
                    L("Du Chấn Sinh đạo trưởng dạy kiếm, một chiêu nhiều hệ, quái không biết né hệ nào"),
                    L("Tử Hạc Chân Nhân nhìn qua là biết đệ tử nào có căn cơ"),
                },
                ["choc"] = new[]
                {
                    L("{biet} lại đi giảng đạo à"),
                    L("Võ Đang bút thì bị bỏ quên, kiếm thì bị ghét"),
                    L("Võ Đang múa kiếm đẹp lắm, đánh trúng không thì chưa biết"),
                    L("đạo sĩ thì về núi luyện đan, xuống đây làm gì"),
                    L("Võ Đang nói nhu thắng cương, mà thua thì cương lắm"),
                    L("Tục Gia cầm bút đi đánh nhau à, về viết thư pháp đi"),
                    L("Tử Hạc Chân Nhân nhận đệ tử dễ quá, nhận cả {ten}"),
                    L("Đại Kiếm Châu tên là kiếm mà dạy cầm bút, Võ Đang đặt tên khó hiểu thật"),
                    L("đệ tử Du Chấn Sinh múa kiếm đẹp, nhưng toàn chém gió"),
                },
                ["khen"] = new[]
                {
                    L("Võ Đang đánh xa mà đau thật"),
                    L("có đạo sĩ trong đội là boss xuống máu nhanh hẳn"),
                },
                ["benh"] = new[]
                {
                    L("trêu Võ Đang thì coi chừng ăn kiếm khí vào mặt"),
                    L("Võ Đang là anh em, ai chọc là chọc cả {toi}"),
                },
                ["bi_choc"] = new[]
                {
                    L("vô lượng thiên tôn, nói nữa bần đạo vẽ bùa cho câm luôn"),
                    L("tĩnh chế động, để xem ai nói được lâu hơn"),
                    L("mũi trâu nhưng kiếm sắc, thử không"),
                    L("đạo sĩ không cãi, đạo sĩ ra lôi đài"),
                    L("bút này viết tên {ten} vào sổ rồi đấy"),
                    L("nói nữa bần đạo dắt {ten} lên gặp Tử Hạc Chân Nhân nghe giảng đạo ba ngày"),
                },
            },
            ["ngami"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("đội nào cũng cần Nga Mi, không tin bỏ ra mà đi"),
                    L("Phật Gia hồi máu cả đội, không có chúng {toi} thì nằm hết"),
                    L("tiếng đàn Nga Mi làm cả bãi quái rối loạn"),
                    L("đỡ gạt giỏi nhất giang hồ, đánh mãi không trúng đâu"),
                    L("Nga Mi cứu người trước, hỏi chuyện sau"),
                    L("Chân Như Sư Thái dạy rồi, cứu người trước, mắng người sau"),
                },
                ["choc"] = new[]
                {
                    L("Nga Mi chỉ biết buff, đánh thì để người khác"),
                    L("Nga Mi đánh con quái lâu như đọc kinh"),
                    L("Tục Gia đàn hay thật, quái nghe xong buồn ngủ"),
                    L("{biet} đâu rồi, cả đội đang chờ máu"),
                    L("Nga Mi đi một mình thì đánh nhau với con heo cả buổi"),
                    L("hội buff máu lại đứng sau lưng người ta rồi"),
                    L("Chân Như Sư Thái mà thấy đệ tử đứng buff cho Đồ sát chắc ngất"),
                    L("học trò Tuệ Tâm sư thái gảy đàn làm cả bãi quái ngủ, đội mình cũng ngủ"),
                },
                ["khen"] = new[]
                {
                    L("có Nga Mi trong đội là sống dai hẳn"),
                    L("Nga Mi buff cho cái là đánh boss sướng tay"),
                    L("tiếng đàn Nga Mi nghe mà quái cũng đứng im"),
                    L("học trò Chân Như Sư Thái hồi máu không trượt phát nào"),
                },
                ["benh"] = new[]
                {
                    L("đừng trêu Nga Mi, mai bị thương không ai hồi cho đâu"),
                    L("chọc Nga Mi rồi lúc nằm đừng kêu ai cứu"),
                },
                ["bi_choc"] = new[]
                {
                    L("chọc nữa đi, lần sau nằm đó tự đứng dậy nhé"),
                    L("buff cho cả server mà còn bị chê, bạc bẽo"),
                    L("A Di Đà Phật, bần ni nhớ tên {ten} rồi đấy"),
                    L("đàn này gảy cho người nghe, không gảy cho người chê"),
                    L("chọc nữa đi, mai bần ni nhờ Tuệ Tâm sư thái gảy cho {ten} một khúc ru ngủ ba ngày"),
                },
            },
            ["duongmon"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("Đường Môn đứng xa ba mươi bước vẫn trúng đầu"),
                    L("Nhậm Hiệp nhất kích tất sát, chưa kịp thấy đã nằm"),
                    L("chính hay tà gì kệ, Đường Môn lấy máu trả máu"),
                    L("Thiên Thủ Như Lai, một tay một nghìn mũi châm"),
                    L("bẫy Đường Môn đặt rồi thì quái tự bước vào"),
                    L("Đường Môn Lão Lão nói rồi, ai chọc Đường Môn thì ghi tên vào sổ"),
                    L("Đường Thiên Tiếu dạy đặt bẫy, bẫy xong mới cười, nên mới tên là Thiên Tiếu"),
                },
                ["choc"] = new[]
                {
                    L("Đường Môn bắn lén thì giỏi, đứng trước mặt thì chạy"),
                    L("máu giấy mà to mồm, gió thổi là bay"),
                    L("đặt bẫy cả buổi bẫy được con thỏ"),
                    L("{biet} mà cũng biết đi theo đội à, tưởng chỉ biết đứng xa"),
                    L("Đường Môn nói chuyện phải đứng xa ba mươi bước mới dám nói"),
                    L("Đường Môn không chính không tà, tóm lại là không ai rủ"),
                    L("Đường Lộng Nguyệt bị phụ tình nên dạy đệ tử lạnh lùng, giờ cả nhánh không ai có người yêu"),
                    L("Đường Thiên Tiếu cười cả ngày mà đệ tử thì mặt lạnh như tiền"),
                },
                ["khen"] = new[]
                {
                    L("Đường Môn bắn boss từ xa, an toàn mà đau"),
                    L("có Nhậm Hiệp là boss chưa kịp đánh đã nằm"),
                    L("học trò Đường Lộng Nguyệt ra tay là boss chưa kịp đau đã nằm"),
                },
                ["benh"] = new[]
                {
                    L("trêu Đường Môn thì đêm ngủ nhớ khóa cửa"),
                    L("Đường Môn là bạn làm ăn, chọc là {toi} tính sổ"),
                },
                ["bi_choc"] = new[]
                {
                    L("nói nữa đi, kim của {toi} không cần nhìn mặt"),
                    L("chưa thấy mũi châm thì chưa biết sợ"),
                    L("Đường Môn không cãi, Đường Môn ghi sổ"),
                    L("đứng xa là chiến thuật, đứng gần mới là liều"),
                    L("nói nữa {toi} mách Đường Môn Lão Lão, bà ấy không cần nhìn mặt cũng ném trúng"),
                },
            },
            ["ngudoc"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("độc không ác, người dùng mới ác"),
                    L("Cổ Sư thả cổ một cái, cả bãi ngồi gãi"),
                    L("Tà Hiệp gọi cương thi đánh hộ, mình đứng uống trà"),
                    L("đánh tiêu hao không ai bằng Ngũ Độc"),
                    L("tiếng xấu thì kệ, boss vẫn chết vì độc của Ngũ Độc"),
                    L("giáo chủ Bạch Doanh Doanh muốn Ngũ Độc hòa vào võ lâm, nên {toi} mới đứng đây nói chuyện tử tế"),
                    L("Ngô Ngôn sư phụ dạy Tà Hiệp, gọi cương thi còn nhanh hơn gọi xa phu"),
                },
                ["choc"] = new[]
                {
                    L("Ngũ Độc nuôi sâu nhiều thế, nhà có ai dám tới chơi không"),
                    L("đứng gần Ngũ Độc là ngứa cả người"),
                    L("{biet} lại thả cổ bừa bãi rồi"),
                    L("Ngũ Độc chơi bẩn nhất giang hồ, ai cũng biết"),
                    L("tà phái mà cũng đòi đi Tàng Kiếm à"),
                    L("cương thi của Tà Hiệp còn đánh hay hơn chủ"),
                    L("Liễu Tân Trúc dạy Cổ Sư nuôi cổ, nghe tên tưởng dạy cắm hoa"),
                    L("giáo chủ Bạch Doanh Doanh tên nghe hiền thế mà đệ tử toàn thả độc"),
                },
                ["khen"] = new[]
                {
                    L("Ngũ Độc thả độc lan cả bãi, nhìn đã mắt"),
                    L("có Cổ Sư thì boss mòn dần, đội đỡ mệt"),
                    L("học trò Liễu Tân Trúc thả cổ đều tay thật"),
                },
                ["benh"] = new[]
                {
                    L("chọc Ngũ Độc thì tối nay ngủ chung với rết"),
                    L("Ngũ Độc là người nhà, ai nói xấu là {toi} nhớ"),
                },
                ["bi_choc"] = new[]
                {
                    L("nói tiếp đi, tối nay trong chăn có quà"),
                    L("Ngũ Độc bẩn nhưng thắng, còn {ten} sạch mà nằm"),
                    L("con cổ của {toi} đói rồi đấy"),
                    L("tà gì mà tà, chỉ là hơi độc thôi"),
                    L("nói nữa {toi} báo giáo chủ Bạch Doanh Doanh, giáo chủ hiền nhưng con cổ của giáo chủ thì không"),
                },
            },
            ["caibang"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("thiên hạ đệ nhất bang, có ăn mày là có Cái Bang"),
                    L("Cái Bang ngủ đâu cũng hồi máu, phái khác làm được không"),
                    L("Giáng Long Thập Bát Chưởng, nghe tên đã thấy đau"),
                    L("có cơm thì cùng ăn, Cái Bang không giấu riêng"),
                    L("tai mắt Cái Bang khắp thiên hạ, chuyện gì cũng biết"),
                    L("Long Tại Thiên nhận đệ tử không hỏi tiền, chỉ hỏi có bát chưa"),
                    L("Mã Tịnh Sinh trưởng lão dạy chưởng, một chưởng là cả bãi rung"),
                },
                ["choc"] = new[]
                {
                    L("Cái Bang ăn mày mà giàu hơn cả {toi}"),
                    L("{biet} mà mặc đồ xịn thế, ăn xin ở đâu vậy"),
                    L("Tĩnh Y với Ô Y còn chưa thống nhất áo sạch hay áo bẩn"),
                    L("Cái Bang đánh nhau xong ngủ luôn ngoài bãi à"),
                    L("đả cẩu bổng mà gặp chó thật thì chạy"),
                    L("Cái Bang xin cơm cả ngày, rảnh đâu mà cày"),
                    L("Mã Tịnh Sinh tên có chữ tịnh mà đệ tử ăn ở bẩn thế"),
                    L("Tống Nguyên An dạy Ô Y, áo bẩn từ thầy tới trò"),
                    L("Long Tại Thiên tên nghe như rồng, đệ tử thì nằm vệ đường"),
                },
                ["khen"] = new[]
                {
                    L("Cái Bang chưởng đánh đau thật, đứng gần là rung"),
                    L("có Cái Bang là có tin tức, đi đâu cũng không lạc"),
                    L("học trò Mã Tịnh Sinh đánh chưởng đau thật"),
                },
                ["benh"] = new[]
                {
                    L("đừng chọc Cái Bang, tai mắt khắp thiên hạ đấy"),
                    L("Cái Bang là anh em, chọc thì cả bang tới nhà"),
                },
                ["bi_choc"] = new[]
                {
                    L("ăn mày nhưng có nghĩa khí, hơn khối người"),
                    L("chọc nữa đi, bang chủ đang đọc kênh thế giới"),
                    L("cho xin miếng cơm thì thôi, chọc thì ăn gậy"),
                    L("bát {toi} rỗng nhưng nắm đấm đầy"),
                    L("nói nữa {toi} gọi Tống Nguyên An trưởng lão tới, trưởng lão mang theo côn chứ không mang bát"),
                },
            },
            ["duonggia"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("Dương gia tướng tận trung báo quốc, phái khác chơi game"),
                    L("Thương Kỵ xông giữa trận Liêu không chớp mắt"),
                    L("Cung Kỵ bắn một mũi giữa vạn quân vẫn trúng tướng"),
                    L("Dương Gia là để PK, ai cũng biết"),
                    L("ra Nhạn Môn Quan hỏi phe Liêu sợ ai"),
                    L("Xa Thái Quân trăm tuổi vẫn cầm thương, phái khác có ai bằng"),
                    L("Mục Quế Anh dạy Cung Kỵ, bắn một mũi giữa vạn quân trúng tướng Liêu"),
                    L("Dương Tôn Bảo dạy Thương Kỵ, xông trận không cần nhìn đường"),
                },
                ["choc"] = new[]
                {
                    L("Dương Gia rời ngựa ra là như cá lên cạn"),
                    L("{biet} đi đâu cũng hô báo quốc, đi đánh con heo cũng hô"),
                    L("Dương Gia cưỡi ngựa vào thành, chắn hết đường"),
                    L("kỵ binh mà ngựa chạy còn chậm hơn xa phu"),
                    L("lính Dương phủ đứng gác cả ngày, rảnh đâu mà cày"),
                    L("Xa Thái Quân trăm tuổi còn ra trận, đệ tử thì ngủ trong thành"),
                    L("Dương Tôn Bảo dạy xông trận, đệ tử xông nhầm vào quái cấp cao"),
                },
                ["khen"] = new[]
                {
                    L("có Dương Gia ở chiến trường là phe mình yên tâm"),
                    L("Dương Gia xông trận nhìn oai thật"),
                    L("quân của Xa Thái Quân giữ Nhạn Môn Quan chắc thật"),
                },
                ["benh"] = new[]
                {
                    L("trêu Dương phủ là trêu cả triều đình đấy nhé"),
                    L("Dương Gia giữ Nhạn Môn Quan cho mà chơi, chọc gì"),
                },
                ["bi_choc"] = new[]
                {
                    L("ra Nhạn Môn Quan rồi nói chuyện"),
                    L("ngựa của {toi} giẫm qua thì đừng kêu"),
                    L("Dương phủ không chấp, Dương phủ ghi vào quân lệnh"),
                    L("nói nữa {toi} báo Xa Thái Quân đấy"),
                    L("nói nữa {toi} báo Mục Quế Anh, một mũi tên từ Biện Kinh bay tới tận chỗ {ten}"),
                },
            },
            ["conlon"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("Côn Lôn hàng yêu trừ ma, thay trời hành đạo"),
                    L("Thiên Sư vẽ một lá bùa, sét đánh cả bãi"),
                    L("Kiếm Tôn ra mặt là có giặc, giặc nhìn thấy là chạy"),
                    L("Côn Lôn không cần đồng minh, một mình cũng đủ"),
                    L("Tần Bất Tri sư phụ gọi sét không cần nhìn trời"),
                    L("Vân Hi Hòa dạy Kiếm Tôn, ra mặt là giặc tự lui"),
                },
                ["choc"] = new[]
                {
                    L("Côn Lôn không có minh hữu là có lý do đấy"),
                    L("{biet} mà sét toàn đánh trượt"),
                    L("Côn Lôn ở xa quá, xuống núi lạc đường à"),
                    L("hội vẽ bùa lại đi trừ ma, ma ở đâu ra mà trừ hoài"),
                    L("Côn Lôn xuống thành nhìn cái gì cũng lạ"),
                    L("Tần Bất Tri tên là không biết, hỏi gì đệ tử cũng không biết"),
                    L("Vân Hi Hòa ở tận Phượng Tường, đệ tử đi học kiếm chắc mỏi chân"),
                },
                ["khen"] = new[]
                {
                    L("Thiên Sư sét đánh lan nhìn sướng mắt"),
                    L("Kiếm Tôn đứng giữ chiến trường chắc chắn thật"),
                },
                ["benh"] = new[]
                {
                    L("chọc Côn Lôn thì coi chừng bị dán bùa lên trán"),
                    L("Côn Lôn ít bạn nhưng có {toi}, chọc thử xem"),
                },
                ["bi_choc"] = new[]
                {
                    L("lá bùa này viết tên {ten} đấy"),
                    L("sét không có mắt, đứng gần là trúng"),
                    L("không có minh hữu thì sao, có sét là đủ"),
                    L("bần đạo không cãi, bần đạo gọi sét"),
                    L("nói nữa {toi} nhờ Tần Bất Tri sư phụ gọi một tia sét, sư phụ không biết {ten} là ai nhưng sét thì biết"),
                },
            },
            ["minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("Minh Giáo nhận người mọi nghề, miễn có chí là được"),
                    L("Huyết Nhân càng ít máu càng đánh đau"),
                    L("Trận Binh vẽ trận, cả đội đối phương đứng im"),
                    L("thiên hạ gọi ma giáo, chúng {toi} gọi là thánh hỏa"),
                    L("Thánh Chiến một đao chém cả hàng"),
                    L("giáo chủ Phương Lạp nói rồi, thánh hỏa không tắt thì Minh Giáo không lùi"),
                    L("Vương Dần dạy Trận Binh, vẽ một trận là cả đội đối phương đứng im như tượng"),
                },
                ["choc"] = new[]
                {
                    L("{biet} lại vào thành phá à"),
                    L("Minh Giáo đốt lửa cả ngày, không sợ cháy nhà à"),
                    L("Huyết Nhân thấy máu mình thì mạnh, thấy máu người thì ngất"),
                    L("tà giáo mà cũng xếp hàng mua thuốc như ai"),
                    L("Minh Giáo bị cả giang hồ ghét mà vẫn sống, lì thật"),
                    L("Phương Thất Phật giữ tiệm sư môn, bán đồ còn đắt hơn Ngự Các"),
                    L("Tư Hành Phương dạy Huyết Nhân không uống bình, đệ tử nằm đầy đường"),
                    L("giáo chủ Phương Lạp mà biết đệ tử xếp hàng mua thuốc chắc buồn lắm"),
                },
                ["khen"] = new[]
                {
                    L("Minh Giáo vào trận là đông vui hẳn"),
                    L("Thánh Chiến chém một đao là cả bãi nằm"),
                    L("học trò Lợi Thiên Nhuận chém một đao là cả hàng quái nằm"),
                },
                ["benh"] = new[]
                {
                    L("ai bảo Minh Giáo là ma, ma gì mà nghĩa khí thế"),
                    L("Minh Giáo là bạn, chọc là chọc cả {toi}"),
                },
                ["bi_choc"] = new[]
                {
                    L("ma giáo thì sao, ma giáo vẫn hạ boss trước {ten}"),
                    L("thánh hỏa chưa tắt thì Minh Giáo chưa thua"),
                    L("gọi ma giáo nữa đi, ma giáo ghi nhớ"),
                    L("chính phái chỉ giỏi họp, Minh Giáo giỏi đánh"),
                    L("nói nữa {toi} báo giáo chủ Phương Lạp, giáo chủ không giận đâu, giáo chủ đốt"),
                },
            },
            ["thuyyen"] = new Dictionary<string, GhLine[]>
            {
                ["tuhao"] = new[]
                {
                    L("Thúy Yên là hoa hồng có gai, ngắm thì được, chạm thì chết"),
                    L("Vũ Tiên múa một điệu, cả đội đối phương mềm nhũn"),
                    L("Linh Nữ có con điêu đánh hộ, khỏi cần ai buff"),
                    L("Thúy Yên không cần đồng minh, chỉ cần quạt"),
                    L("chưởng môn Sài Hoàng Nhi nói rồi, Thúy Yên không cần ai thương hại"),
                    L("Chu Tử Văn dạy Vũ Tiên, múa một điệu là đối phương quên cả đánh"),
                },
                ["choc"] = new[]
                {
                    L("Thúy Yên múa đẹp thật, nhưng đây là bãi quái không phải sân khấu"),
                    L("{biet} lại đi biểu diễn rồi"),
                    L("Thúy Yên nhớ dai thật, chuyện từ đời nào còn nhắc"),
                    L("múa xong một điệu thì quái chết vì mỏi mắt"),
                    L("con điêu của Linh Nữ ăn hết kinh nghiệm của chủ"),
                    L("Hồ Man Thành dạy Linh Nữ nuôi điêu, con điêu ăn khỏe hơn cả đệ tử"),
                    L("Thúy Yên từ hồi nhị tổ đuổi hết nam đệ tử thì giận dai tới giờ"),
                },
                ["khen"] = new[]
                {
                    L("Thúy Yên buff cho đội đánh sướng thật"),
                    L("Vũ Tiên múa một cái là đối phương yếu hẳn"),
                },
                ["benh"] = new[]
                {
                    L("trêu Thúy Yên thì chuẩn bị ăn quạt vào mặt"),
                    L("Thúy Yên là bạn, chọc nữa là {toi} vào cuộc"),
                },
                ["bi_choc"] = new[]
                {
                    L("hoa hồng có gai, nhớ chưa"),
                    L("quạt này đánh người, không chỉ để múa"),
                    L("nói nữa đi, điệu múa tiếp theo dành cho {ten}"),
                    L("Thúy Yên nhớ dai lắm đấy, nhớ cả tên {ten}"),
                    L("nói nữa {toi} báo chưởng môn Sài Hoàng Nhi, chưởng môn đã ghét nhà Tống thì ghét thêm {ten} cũng được"),
                },
            },
        };
        /// <summary>Câu riêng của cặp phái "nói&gt;bị nói", rồi theo loại (khia, than)</summary>
        public static readonly Dictionary<string, Dictionary<string, GhLine[]>> CAP = new Dictionary<string, Dictionary<string, GhLine[]>>
        {
            ["thieulam>vodang"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Bắc tôn Thiếu Lâm đứng trước, Võ Đang đứng sau, thứ tự rõ rồi"),
                    L("Võ Đang múa kiếm xong chưa, Thiếu Lâm đánh xong boss rồi"),
                },
            },
            ["vodang>thieulam"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Thiếu Lâm đứng trước để đỡ đòn hộ Võ Đang thôi"),
                    L("đầu trọc lóa quá, đạo sĩ nhìn không rõ quái"),
                },
            },
            ["vodang>conlon"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Côn Lôn cũng vẽ bùa à, tưởng chỉ Võ Đang mới biết"),
                    L("đạo nào chính tông thì Võ Đang biết, Côn Lôn cứ đứng xem"),
                },
            },
            ["conlon>vodang"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Võ Đang vẽ bùa nhìn như học trò tập viết"),
                    L("Côn Lôn vẽ bùa gọi sét, Võ Đang vẽ bùa đuổi muỗi"),
                },
            },
            ["ngami>thuyyen"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Thúy Yên múa xong nhớ để Nga Mi hồi máu cho, mỏi chân đấy"),
                    L("so buff thì Thúy Yên còn phải học Nga Mi dài dài"),
                },
            },
            ["thuyyen>ngami"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Nga Mi buff người ta mãi, không có thời gian sống cho mình à"),
                    L("so ai đẹp thì Thúy Yên, so ai buff thì nhường Nga Mi"),
                },
            },
            ["ngami>ngudoc"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Ngũ Độc thả độc tới đâu Nga Mi phải đi giải tới đó"),
                    L("độc gì thì độc, Nga Mi hồi máu nhanh hơn"),
                },
            },
            ["ngudoc>ngami"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Nga Mi hồi máu nhanh thế nào cũng không bằng độc ngấm"),
                    L("Nga Mi giải độc giỏi thế, chắc mua thuốc giải của Ngũ Độc"),
                },
            },
            ["duongmon>ngudoc"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("độc của Ngũ Độc chưa đủ để Đường Môn bỏ nghề"),
                    L("Đường Môn tẩm độc lên châm còn đều tay hơn Ngũ Độc thả cổ"),
                },
            },
            ["ngudoc>duongmon"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Đường Môn tẩm độc lên châm mà độc ấy mua của ai, nhớ chưa"),
                    L("châm Đường Môn bay xa thật, mà trúng thì toàn nhờ độc Ngũ Độc"),
                },
            },
            ["duonggia>minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Minh Giáo ở yên đấy, quân Dương phủ đang để mắt"),
                    L("ma giáo vào thành thì nhớ trình giấy với lính Dương phủ"),
                },
            },
            ["minhgiao>duonggia"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Dương phủ lo giữ Nhạn Môn Quan đi, để mắt tới Minh Giáo làm gì"),
                    L("lính Dương phủ đuổi Minh Giáo cả đời chưa kịp"),
                },
            },
            ["duonggia>thuyyen"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Thúy Yên ghét triều đình mà sao vẫn đi chợ Biện Kinh"),
                    L("quạt Thúy Yên mà gặp thương Dương phủ thì cũng phải gấp lại"),
                },
            },
            ["thuyyen>duonggia"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("lính Dương phủ đứng gác thì được, đứng gần Thúy Yên thì run"),
                    L("Dương phủ xuống ngựa đi, đứng trên đó Thúy Yên múa không ai xem"),
                },
            },
            ["conlon>minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Quang Minh Đỉnh nằm trên núi Côn Lôn mà, ở nhờ thì nói nhỏ thôi"),
                    L("Côn Lôn trừ ma mấy trăm năm, Minh Giáo vẫn chưa hết ma"),
                },
            },
            ["minhgiao>conlon"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("núi rộng thế mà Côn Lôn đòi giữ cả, keo"),
                    L("Côn Lôn giữ cửa trời, Minh Giáo giữ lửa, xem ai lạnh hơn"),
                },
            },
            ["caibang>ngudoc"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("rắn Ngũ Độc nuôi béo thế, Cái Bang xin một con nấu cháo"),
                    L("Cái Bang bắt rắn từ đời ông tổ, sợ gì rắn Ngũ Độc"),
                },
            },
            ["ngudoc>caibang"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Cái Bang mà ăn rắn của Ngũ Độc thì đêm đó biết tay"),
                    L("Cái Bang ăn gì cũng được, ăn độc thì chưa chắc"),
                },
            },
            ["thieulam>minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("ma giáo mau quay đầu là bờ, chùa vẫn mở cửa"),
                    L("Minh Giáo đốt lửa cả ngày, để sư niệm kinh cho mát"),
                },
            },
            ["minhgiao>thieulam"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("sư ơi về chùa gõ mõ đi, giang hồ để Minh Giáo lo"),
                    L("quay đầu thì thấy bờ toàn sư đứng chắn, ai dám quay"),
                },
            },
            ["ngudoc>thuyyen"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("mấy cô múa quạt Điểm Thương xuống chợ Đại Lý đông quá"),
                    L("Thúy Yên múa đẹp, nhưng cổ trùng không biết xem múa"),
                },
            },
            ["thuyyen>ngudoc"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("hội nuôi rắn Miêu Lĩnh lên chợ Đại Lý là chợ vắng hẳn"),
                    L("cổ trùng mà bay vào quạt Thúy Yên thì thành bụi"),
                },
            },
            ["caibang>caibang"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Tĩnh Y với Ô Y cãi chuyện áo sạch áo bẩn tới bao giờ"),
                    L("áo bẩn mới là ăn mày thật, áo sạch là ăn mày đi thuê"),
                },
            },
            ["vodang>vodang"] = new Dictionary<string, GhLine[]>
            {
                ["khia"] = new[]
                {
                    L("Tục Gia cầm bút đi đánh nhau à, về viết thư pháp đi"),
                    L("Đạo Gia được chiều quá, Tục Gia Võ Đang ai còn nhớ"),
                },
            },
            ["thieulam>caibang"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("Cái Bang với Thiếu Lâm là anh em, có cơm chia nhau"),
                    L("sư đứng trước, Cái Bang đấm sau, đội nào cũng sợ"),
                },
            },
            ["caibang>thieulam"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("sư Thiếu Lâm ăn chay, Cái Bang ăn tất, đi cùng không tranh phần"),
                    L("có sư đỡ đòn là Cái Bang đấm thả cửa"),
                },
            },
            ["ngami>caibang"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("Cái Bang xông lên đi, Nga Mi buff sau lưng"),
                    L("Cái Bang cứ đánh, nằm thì Nga Mi kéo dậy"),
                },
            },
            ["ngami>duonggia"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("Dương Gia xông trận đi, Nga Mi theo sau hồi máu"),
                    L("ngựa Dương phủ chạy nhanh quá, Nga Mi buff không kịp"),
                },
            },
            ["caibang>minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("Minh Giáo với Cái Bang cùng người nghèo cả, đi chung đi"),
                    L("có cơm thì Cái Bang chia cho Minh Giáo một bát"),
                },
            },
            ["minhgiao>ngudoc"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("cùng bị gọi tà, đi chung cho có bạn"),
                    L("Ngũ Độc thả độc, Minh Giáo đốt lửa, đội này ai dám lại gần"),
                },
            },
            ["ngudoc>minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("Minh Giáo cần độc thì cứ nói, người nhà cả"),
                    L("chính phái ghét cả hai, thôi mình chơi với nhau"),
                },
            },
            ["duongmon>duonggia"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("Dương phủ cần ám khí cứ đặt, Đường Môn giao tận nơi"),
                    L("làm ăn với Dương phủ sòng phẳng, Đường Môn thích"),
                },
            },
            ["duonggia>duongmon"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("châm Đường Môn bán cho quân Dương phủ dùng tốt thật"),
                    L("Đường Môn đứng sau, Dương Gia đứng trước, chiến trường yên tâm"),
                },
            },
            ["thuyyen>minhgiao"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("cùng không ưa triều đình, coi như cùng phe"),
                    L("Minh Giáo đốt lửa, Thúy Yên múa quạt, quạt cho lửa to thêm"),
                },
            },
            ["thieulam>ngami"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("cùng cửa Phật cả, Nga Mi buff cho sư đứng trước nhé"),
                    L("Thiếu Lâm đỡ đòn, Nga Mi hồi máu, cặp này đi đâu cũng sống"),
                },
            },
            ["ngami>thieulam"] = new Dictionary<string, GhLine[]>
            {
                ["than"] = new[]
                {
                    L("sư đứng trước đi, Nga Mi lo phía sau"),
                    L("A Di Đà Phật, sư nằm thì Nga Mi kéo dậy"),
                },
            },
        };
        /// <summary>Câu riêng của tính cách cho các tình huống cũ của giang hồ</summary>
        public static readonly Dictionary<string, Dictionary<string, GhLine[]>> TINH = new Dictionary<string, Dictionary<string, GhLine[]>>
        {
            ["tauhai"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("tui vào rồi, mọi người cứ bình tĩnh, đừng xin chữ ký"),
                    L("lên game xem hôm nay ai chết trước tui"),
                },
                ["off"] = new[]
                {
                    L("tui out đây, ai nhớ tui thì cứ nhớ"),
                    L("đi ngủ đây, mơ thấy +15 thì báo ae"),
                },
                ["back"] = new[]
                {
                    L("tui quay lại rồi, ai nhớ tui giơ tay, không ai à, thôi"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào {me}, hôm nay {me} đẹp trai hơn hôm qua một chút"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói hay đấy, nói lại chậm chậm cho tui ghi"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hỏi tui là đúng người sai chỗ rồi {me}"),
                },
                ["rep_ten"] = new[]
                {
                    L("ai gọi tui đó, có khao không"),
                },
                ["rep_mat"] = new[]
                {
                    L("{me} nhắn riêng là có chuyện tình cảm hả"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} nằm đẹp đấy, xin một tấm ảnh"),
                    L("{me} ơi đất có mát không"),
                },
                ["ks_bi"] = new[]
                {
                    L("{me} ăn con quái của tui, tui ăn gì đây"),
                },
                ["ks_cuop"] = new[]
                {
                    L("con quái tự lao vào tui mà {me}, tui vô tội"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} ơi đứng yên cho tui tập chiêu"),
                },
                ["pk_thang"] = new[]
                {
                    L("{me} nằm đó nghỉ tí, tui đi kể cho cả server"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} đánh đau thế, tui về mách mẹ"),
                },
                ["an_ui"] = new[]
                {
                    L("thôi đừng buồn, buồn thì cũng mất máu thôi"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi hòa, tui đi ăn đây"),
                },
            },
            ["caycu"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("lại vào, mong hôm nay không bị ai cướp quái"),
                    L("vào game, mà biết thế nào cũng cay"),
                },
                ["off"] = new[]
                {
                    L("out, cay quá chơi không nổi"),
                    L("thôi nghỉ, càng chơi càng cay"),
                },
                ["back"] = new[]
                {
                    L("nghỉ mấy hôm cho hết cay, giờ vào cay tiếp"),
                },
                ["rep_chao"] = new[]
                {
                    L("ừ chào {me}, có gì nói nhanh"),
                },
                ["rep_chui"] = new[]
                {
                    L("nói ai đấy {me}, nói lại xem"),
                    L("{me} gà mà to mồm thế"),
                },
                ["rep_hoi"] = new[]
                {
                    L("tự tìm hiểu đi {me}, tôi cũng đang cay đây"),
                },
                ["rep_ten"] = new[]
                {
                    L("gọi gì, đang cay"),
                },
                ["rep_mat"] = new[]
                {
                    L("gì thế {me}, nói nhanh"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} cũng nằm à, mừng vì không phải mình tôi"),
                },
                ["ks_bi"] = new[]
                {
                    L("{me} ks quái của tôi, nhớ mặt rồi đấy"),
                    L("con đó tôi đánh nửa máu rồi {me}"),
                },
                ["ks_cuop"] = new[]
                {
                    L("ai bảo {me} đánh chậm"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} hôm qua cười tôi đúng không, giờ tới lượt"),
                },
                ["pk_thang"] = new[]
                {
                    L("nằm đi {me}, cho bớt cười"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} đợi đấy, tôi quay lại ngay"),
                    L("chơi bẩn thế {me}, đánh lúc người ta đang lag"),
                },
                ["an_ui"] = new[]
                {
                    L("tôi cũng thế, game này chuyên làm người ta cay"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi không thèm cãi, cay thêm"),
                },
            },
            ["khoedo"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("anh vào rồi, ai muốn ngắm đồ thì ra {thanh}"),
                    L("lên game mặc bộ mới đi dạo một vòng"),
                },
                ["off"] = new[]
                {
                    L("anh out đây, đồ đẹp thế này phải đi ngủ sớm giữ dáng"),
                    L("offline thôi, mai khoe tiếp"),
                },
                ["back"] = new[]
                {
                    L("anh quay lại rồi, đồ vẫn đẹp như xưa"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào {me}, thấy áo anh chưa"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói thế vì chưa thấy đồ anh thôi"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hỏi anh là đúng, đồ anh thế này thì biết hết"),
                },
                ["rep_ten"] = new[]
                {
                    L("gọi anh à, muốn xem đồ hả"),
                },
                ["rep_mat"] = new[]
                {
                    L("{me} nhắn riêng hỏi đồ anh mua ở đâu chứ gì"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} chết vì đồ xấu đấy, sắm đồ đi"),
                },
                ["ks_bi"] = new[]
                {
                    L("{me} cướp quái của người mặc đồ đẹp nhất bãi à"),
                },
                ["ks_cuop"] = new[]
                {
                    L("đồ anh xịn quá, quái tự chết, {me} thông cảm"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} xem đồ anh có đẹp không trước khi nằm"),
                },
                ["pk_thang"] = new[]
                {
                    L("đồ xịn thì thắng thôi {me}"),
                },
                ["pk_thua"] = new[]
                {
                    L("thua vì {me} gặp may, đồ anh vẫn đẹp hơn"),
                },
                ["an_ui"] = new[]
                {
                    L("thôi sắm đồ mới là hết buồn"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi anh đi khoe chỗ khác"),
                },
            },
            ["thanhlag"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("vào được rồi, lần thứ [ba|tư] mới vào được"),
                    L("lên game, mong hôm nay đỡ lag"),
                },
                ["off"] = new[]
                {
                    L("out đây, lag quá"),
                    L("rớt mạng mãi, thôi đi ngủ"),
                },
                ["back"] = new[]
                {
                    L("mạng nhà sửa xong rồi, quay lại đây"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào {me}, mà chữ tôi tới chậm đấy"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói gì tôi lag chưa đọc được, chắc là khen"),
                },
                ["rep_hoi"] = new[]
                {
                    L("tôi lag nên chưa đi tới đó bao giờ {me}"),
                },
                ["rep_ten"] = new[]
                {
                    L("hả, gọi tôi à, nãy lag không thấy"),
                },
                ["rep_mat"] = new[]
                {
                    L("{me} nhắn gì, tin tới chậm quá"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} cũng lag à, nằm chung đi"),
                },
                ["ks_bi"] = new[]
                {
                    L("lag một cái quái đã về tay {me}, đời"),
                },
                ["ks_cuop"] = new[]
                {
                    L("tôi lag, bấm nhầm vào quái của {me}, xin lỗi"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} đứng im đấy, đừng chạy, tôi lag đuổi không kịp"),
                },
                ["pk_thang"] = new[]
                {
                    L("thắng mà không biết thắng lúc nào, lag ghê"),
                },
                ["pk_thua"] = new[]
                {
                    L("thua vì lag thôi {me}, không phải vì {me} giỏi"),
                },
                ["an_ui"] = new[]
                {
                    L("chắc tại lag, đừng buồn"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi tôi lag rồi, không cãi được nữa"),
                },
            },
            ["gamo"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("chào các anh chị, em vào rồi ạ"),
                    L("em lên game rồi, hôm nay em đi đâu ạ"),
                },
                ["off"] = new[]
                {
                    L("em off đây ạ, em đi học bài"),
                    L("em đi ngủ ạ, chúc các anh chị chơi vui"),
                },
                ["back"] = new[]
                {
                    L("em quay lại rồi ạ, mấy hôm em quên mật khẩu"),
                },
                ["rep_chao"] = new[]
                {
                    L("dạ chào {goi} {me} ạ"),
                },
                ["rep_chui"] = new[]
                {
                    L("em xin lỗi {goi} {me}, em gà thật ạ"),
                },
                ["rep_hoi"] = new[]
                {
                    L("em cũng không biết ạ, em cũng đang hỏi"),
                },
                ["rep_ten"] = new[]
                {
                    L("dạ em đây ạ"),
                },
                ["rep_mat"] = new[]
                {
                    L("dạ {goi} {me} nhắn em ạ"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{goi} {me} cũng chết ạ, em tưởng chỉ em chết"),
                },
                ["ks_bi"] = new[]
                {
                    L("dạ con đó em đánh nãy giờ mà {goi} {me}"),
                },
                ["ks_cuop"] = new[]
                {
                    L("em xin lỗi, em tưởng quái không có ai đánh ạ"),
                },
                ["pk_gay"] = new[]
                {
                    L("em xin lỗi {goi} {me}, em lỡ tay ạ"),
                },
                ["pk_thang"] = new[]
                {
                    L("ơ em thắng ạ, em cũng không biết sao"),
                },
                ["pk_thua"] = new[]
                {
                    L("{goi} {me} đánh em làm gì ạ"),
                },
                ["an_ui"] = new[]
                {
                    L("không sao đâu ạ, em chết suốt"),
                },
                ["cai_end"] = new[]
                {
                    L("dạ thôi em không cãi nữa ạ"),
                },
            },
            ["daigia"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("anh vào rồi, hôm nay ai cần gì anh bao"),
                    L("lên game xem có gì đáng tiền để mua"),
                },
                ["off"] = new[]
                {
                    L("anh out, mai anh mua tiếp"),
                    L("offline đây, ví vẫn còn dày"),
                },
                ["back"] = new[]
                {
                    L("anh đi du lịch về, giờ vào mua sắm"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào {me}, cần gì cứ nói, anh cho"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói hay đấy, bao nhiêu thì im được"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hỏi anh làm gì, mua là xong {me}"),
                },
                ["rep_ten"] = new[]
                {
                    L("gọi anh có việc gì, xin tiền hả"),
                },
                ["rep_mat"] = new[]
                {
                    L("{me} nhắn riêng anh là muốn bán gì cho anh chứ gì"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} nghèo nên chết đấy, sắm đồ đi"),
                },
                ["ks_bi"] = new[]
                {
                    L("con quái đó anh mua rồi đấy {me}"),
                },
                ["ks_cuop"] = new[]
                {
                    L("quái thì anh không tiếc, {me} lấy lại đi"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} nằm xuống đi, anh trả tiền thuốc"),
                },
                ["pk_thang"] = new[]
                {
                    L("thắng là do đồ đắt tiền, {me} cố lên"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} đợi đấy, anh mua đồ mới rồi quay lại"),
                },
                ["an_ui"] = new[]
                {
                    L("buồn thì đi mua sắm, anh hay làm thế"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi anh không cãi với người nghèo"),
                },
            },
            ["laolang"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("ông đây online rồi, tụi nhỏ ngồi ngay ngắn"),
                    L("vào xem tụi nhỏ dạo này chơi có ra gì không"),
                },
                ["off"] = new[]
                {
                    L("ông out đây, tụi bây cày đi"),
                    L("thôi ông đi ngủ, người già cần giữ sức"),
                },
                ["back"] = new[]
                {
                    L("ông quay lại rồi, tụi nhỏ nhớ ông chưa"),
                },
                ["rep_chao"] = new[]
                {
                    L("ừ chào {me}, mới chơi à"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói chuyện với người đi trước thế à"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hồi ông chơi chả ai hỏi như {me}, tự mò hết"),
                },
                ["rep_ten"] = new[]
                {
                    L("gọi ông có việc gì"),
                },
                ["rep_mat"] = new[]
                {
                    L("nói đi {me}, ông nghe"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} chết kiểu đó hồi xưa ông thấy nhiều rồi"),
                },
                ["ks_bi"] = new[]
                {
                    L("tụi nhỏ bây giờ ks không biết xấu hổ à {me}"),
                },
                ["ks_cuop"] = new[]
                {
                    L("quái không ghi tên ai cả {me}, ông dạy cho"),
                },
                ["pk_gay"] = new[]
                {
                    L("lại đây {me}, ông dạy cho bài học"),
                },
                ["pk_thang"] = new[]
                {
                    L("về luyện thêm vài năm nữa {me}"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} được đấy, nhưng ông chưa nghiêm túc"),
                },
                ["an_ui"] = new[]
                {
                    L("chết là chuyện thường, ông chết còn nhiều hơn"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi, cãi với tụi nhỏ mất giá"),
                },
            },
            ["tretrau"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("tao vào rồi, đứa nào solo không"),
                    L("lên game, hôm nay chém mười đứa"),
                },
                ["off"] = new[]
                {
                    L("tao out, mai chém tiếp"),
                    L("mẹ gọi, tao off"),
                },
                ["back"] = new[]
                {
                    L("tao quay lại rồi, mấy đứa hôm trước đâu"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào cái gì, ra solo đi {me}"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói lại xem, ra Tuyền Châu"),
                    L("gà mà to mồm, {me} cấp mấy"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hỏi gì, tự đi mà tìm {me}"),
                },
                ["rep_ten"] = new[]
                {
                    L("gọi tao à, muốn solo hả"),
                },
                ["rep_mat"] = new[]
                {
                    L("gì {me}, solo à"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} gà vãi"),
                },
                ["ks_bi"] = new[]
                {
                    L("{me} cướp quái của tao à, ra đây"),
                },
                ["ks_cuop"] = new[]
                {
                    L("quái của tao rồi {me}, có ý kiến gì"),
                },
                ["pk_gay"] = new[]
                {
                    L("nộp mạng đi {me}"),
                    L("{me} đứng im cho tao chém"),
                },
                ["pk_thang"] = new[]
                {
                    L("ez, về luyện đi {me}"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} chơi hack à, đợi đấy"),
                },
                ["an_ui"] = new[]
                {
                    L("gà thì chịu, luyện đi"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi tao đi chém đứa khác"),
                },
            },
            ["totbung"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("chào mọi người, ai cần giúp gì cứ nhắn mình nhé"),
                    L("mình vào rồi, ai đi chung thì gọi"),
                },
                ["off"] = new[]
                {
                    L("mình off đây, chúc ae chơi vui"),
                    L("mình đi ngủ, mai gặp lại ae"),
                },
                ["back"] = new[]
                {
                    L("mình quay lại rồi, mấy hôm bận quá"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào {me}, cần gì cứ nói mình"),
                },
                ["rep_chui"] = new[]
                {
                    L("bình tĩnh {me}, có gì từ từ nói"),
                },
                ["rep_hoi"] = new[]
                {
                    L("để mình chỉ {me}, xa phu trong thành đưa đi được hết"),
                },
                ["rep_ten"] = new[]
                {
                    L("mình đây, {me} cần gì"),
                },
                ["rep_mat"] = new[]
                {
                    L("mình đây {me}, có gì cứ hỏi"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} có sao không, cần mình kéo dậy không"),
                    L("{me} mang thêm bình đi, bãi này quái đánh đau"),
                },
                ["ks_bi"] = new[]
                {
                    L("không sao {me}, quái còn nhiều mà"),
                },
                ["ks_cuop"] = new[]
                {
                    L("xin lỗi {me} nhé, mình không để ý"),
                },
                ["pk_gay"] = new[]
                {
                    L("xin lỗi {me}, mình phải đánh trả thôi"),
                },
                ["pk_thang"] = new[]
                {
                    L("{me} không sao chứ, mình không muốn thế đâu"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} đánh hay đấy, lần sau đánh nhẹ tay nhé"),
                },
                ["an_ui"] = new[]
                {
                    L("không sao đâu, chết thì đứng dậy đi tiếp"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi mình không cãi nữa, ai cũng có lý"),
                },
            },
            ["conbuon"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("chào cả nhà, sạp em mở cửa rồi"),
                    L("lên game xem giá hôm nay thế nào"),
                },
                ["off"] = new[]
                {
                    L("em dọn sạp đây, mai bán tiếp"),
                    L("off thôi, hôm nay lãi được tí"),
                },
                ["back"] = new[]
                {
                    L("em quay lại rồi, hàng mới về nhiều"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào đại hiệp {me}, mua gì không"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói thế thì em tăng giá đấy"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hỏi đường thì miễn phí, hỏi giá thì có tính tiền nhé {me}"),
                },
                ["rep_ten"] = new[]
                {
                    L("em đây, {me} mua gì"),
                },
                ["rep_mat"] = new[]
                {
                    L("{me} nhắn em là muốn mua hàng phải không"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} chết rồi, đồ rơi ra có bán không"),
                },
                ["ks_bi"] = new[]
                {
                    L("con quái đó rơi đồ là của em đấy {me}"),
                },
                ["ks_cuop"] = new[]
                {
                    L("quái chết thì đồ chia đôi nhé {me}"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} chạy đi, đồ rơi ra em nhặt hộ"),
                },
                ["pk_thang"] = new[]
                {
                    L("đồ {me} rơi ra em mua lại giá rẻ nhé"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} giết em làm gì, em đang buôn mà"),
                },
                ["an_ui"] = new[]
                {
                    L("thôi bán đồ cũ đi lấy tiền mua thuốc, em thu giá tốt"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi em không cãi, cãi không ra tiền"),
                },
            },
            ["thayboi"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("thầy vào rồi, ai cần xem giờ đập đồ thì hỏi"),
                    L("hôm nay sao tốt, thầy lên game"),
                },
                ["off"] = new[]
                {
                    L("thầy out đây, giờ này xấu, không nên chơi"),
                    L("giờ hắc đạo rồi, thầy đi ngủ"),
                },
                ["back"] = new[]
                {
                    L("thầy đi xem bói ngoài đời về, giờ xem trong game"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào con {me}, mặt con hôm nay có sao chiếu"),
                },
                ["rep_chui"] = new[]
                {
                    L("{me} nói vậy là tổn phúc đấy con"),
                },
                ["rep_hoi"] = new[]
                {
                    L("hướng đó hôm nay xấu, con đi hướng ngược lại"),
                },
                ["rep_ten"] = new[]
                {
                    L("thầy nghe đây, con muốn xem gì"),
                },
                ["rep_mat"] = new[]
                {
                    L("con {me} muốn xem quẻ gì"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("{me} chết vì sai hướng, thầy nói rồi"),
                },
                ["ks_bi"] = new[]
                {
                    L("quái đó có duyên với thầy, {me} cướp là phạm"),
                },
                ["ks_cuop"] = new[]
                {
                    L("số con quái đó là chết dưới tay thầy, {me} đừng buồn"),
                },
                ["pk_gay"] = new[]
                {
                    L("quẻ hôm nay bảo con {me} sẽ nằm"),
                },
                ["pk_thang"] = new[]
                {
                    L("thầy đoán trước rồi, con {me} nằm là đúng quẻ"),
                },
                ["pk_thua"] = new[]
                {
                    L("hôm nay thầy phạm sao xấu, {me} gặp may thôi"),
                },
                ["an_ui"] = new[]
                {
                    L("hạn qua rồi, mai là hên"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi, nói nữa tổn khí"),
                },
            },
            ["hong"] = new Dictionary<string, GhLine[]>
            {
                ["on"] = new[]
                {
                    L("tui vào rồi, có drama gì mới không"),
                    L("lên hóng tí, hôm nay ai giết ai"),
                },
                ["off"] = new[]
                {
                    L("tui out đây, mai hóng tiếp"),
                    L("đi ngủ đây, có gì hay nhớ kể tui"),
                },
                ["back"] = new[]
                {
                    L("mấy hôm không vào, ae kể lại hết đi"),
                },
                ["rep_chao"] = new[]
                {
                    L("chào {me}, {me} có chuyện gì hay không"),
                },
                ["rep_chui"] = new[]
                {
                    L("ồ {me} cãi nhau à, cho tui hóng với"),
                },
                ["rep_hoi"] = new[]
                {
                    L("tui không biết, nhưng {me} hỏi xong nhớ kể tui nghe"),
                },
                ["rep_ten"] = new[]
                {
                    L("gì thế, có chuyện gì hay à"),
                },
                ["rep_mat"] = new[]
                {
                    L("{me} nhắn riêng là có bí mật gì à"),
                },
                ["cuoi_chet"] = new[]
                {
                    L("ai giết {me} vậy, kể nghe"),
                },
                ["ks_bi"] = new[]
                {
                    L("{me} cướp quái của tui, để tui lên kênh thế giới kể"),
                },
                ["ks_cuop"] = new[]
                {
                    L("ơ con đó của {me} à, tui không để ý"),
                },
                ["pk_gay"] = new[]
                {
                    L("{me} ơi tui đánh cho có chuyện để kể thôi"),
                },
                ["pk_thang"] = new[]
                {
                    L("tui thắng {me} rồi, để tui đi kể cả server"),
                },
                ["pk_thua"] = new[]
                {
                    L("{me} giết tui, chuyện này tui sẽ kể"),
                },
                ["an_ui"] = new[]
                {
                    L("thôi đừng buồn, kể tui nghe chuyện gì đi"),
                },
                ["cai_end"] = new[]
                {
                    L("thôi không cãi nữa, đi hóng chỗ khác"),
                },
            },
        };
        /// <summary>Cảnh dựng sẵn nhiều lượt: id, tên, chủ đề, điều kiện vai, các câu "vai:câu"</summary>
        public static readonly GhCanh[] CANH =
        {
            new GhCanh("lam_dang", "Bắc tôn Nam sùng", "phai", "A=thieulam B=vodang", new[] { "A:Bắc tôn Thiếu Lâm, Nam sùng Võ Đang, ae nhớ thứ tự nhé, Thiếu Lâm đứng trước", "B:đứng trước để đỡ đòn hộ Võ Đang chứ gì", "A:đỡ đòn mà vẫn sống, còn đạo sĩ đứng sau thì nằm trước", "B:tại đầu {A} lóa quá, bần đạo nhìn không rõ quái", "C:hai phái cãi nhau từ hồi khai server tới giờ, đi Tàng Kiếm không thì bảo" }),
            new GhCanh("lam_dang_chay", "Sư và đạo sĩ đi ăn", "doithuong", "A=thieulam B=vodang", new[] { "B:{A} ơi tối nay đi ăn không, Võ Đang mời", "A:bần tăng ăn chay", "B:Võ Đang cũng ăn chay, gọi hai đĩa rau", "A:thế thì đi, nhưng ai trả tiền", "B:vô lượng thiên tôn, chuyện tiền bạc là chuyện thế tục", "A:A Di Đà Phật, vậy là không ai trả" }),
            new GhCanh("nm_buff", "Nga Mi không đánh heo", "phai", "A=ngami B@tretrau,caycu,laolang", new[] { "B:Nga Mi đánh con heo cả buổi chưa chết à", "A:Nga Mi không đánh heo, Nga Mi cứu người", "B:cứu ai, có thấy ai đâu", "A:lát nữa {B} nằm thì biết ai cần cứu", "C:{B} nằm ở {map} ba lần rồi, toàn {A} kéo dậy đấy", "B:...thôi cảm ơn chị {A}" }),
            new GhCanh("dm_nd", "Hai nhà Tây Nam", "phai", "A=duongmon B=ngudoc", new[] { "A:nghe nói Ngũ Độc tẩm độc là học lỏm của Đường Môn đấy", "B:ngược lại, Đường Môn mua độc của Ngũ Độc mãi không trả tiền", "A:trả bằng châm rồi mà, đầy người {B} đấy", "B:tối nay về nhớ kiểm tra chăn, có quà", "C:hai nhà Tây Nam cãi nhau thì cả đất Thục mất ngủ" }),
            new GhCanh("cb_ao", "Áo sạch áo bẩn", "phai", "A=caibang/jx11 B=caibang/jx12", new[] { "A:Tĩnh Y áo sạch đánh đẹp, Ô Y áo bẩn đánh bẩn", "B:áo bẩn mới là ăn mày thật, áo sạch là ăn mày đi thuê", "A:thuê gì, áo này xin được ở Biện Kinh đấy", "B:xin của nhà giàu thì còn gì là ăn mày", "C:Cái Bang cãi nhau cũng phải chia đôi bát à", "A:thôi hai nhà chung một bát, đi xin cơm đi" }),
            new GhCanh("dg_lieu", "Đầu cầu Nhạn Môn", "chientruong", "A=duonggia C@tauhai", new[] { "A:phe Liêu đâu, ra Nhạn Môn Quan nói chuyện", "B:hôm nay phe Liêu toàn người quen của {toi} đấy {A} ơi", "A:người quen thì lát gặp ở chiến trường chào một tiếng rồi đánh", "C:tui vào phe nào cũng chạy, phe nào thắng tui theo", "A:loại như {C} Dương phủ gọi là kỵ binh hai mang" }),
            new GhCanh("mg_vao_thanh", "Ma giáo vào thành", "phai", "A=minhgiao B=thieulam AB=T", new[] { "B:ma giáo lại vào thành, ae giữ túi tiền", "A:ma giáo vào thành mua thuốc như ai, chính phái mua hết rồi à", "B:mua thuốc để đi phá ai đấy", "A:để đi Tàng Kiếm, mời {B} vào đội cho biết ma giáo đánh thế nào", "B:...đội còn chỗ không", "C:chính tà gì, có boss thì cùng một đội cả" }),
            new GhCanh("cl_mg_nui", "Hàng xóm tranh núi", "phai", "A=conlon B=minhgiao C@hong", new[] { "A:Quang Minh Đỉnh nằm trên núi Côn Lôn đấy, ở nhờ thì nói nhỏ thôi", "B:núi rộng thế mà Côn Lôn đòi giữ cả, keo", "A:giữ để ma không thoát, mà nhìn {B} thì thấy thoát một con rồi", "B:ma này hạ boss trước {A} đấy", "C:hàng xóm cãi nhau, tui ngồi hóng" }),
            new GhCanh("vd_cl_dao", "Hai nhà đạo sĩ", "phai", "A=vodang B=conlon", new[] { "A:Côn Lôn cũng vẽ bùa à, tưởng chỉ Võ Đang mới biết", "B:Côn Lôn vẽ bùa gọi sét, Võ Đang vẽ bùa đuổi muỗi", "A:muỗi thì đầy trên núi Côn Lôn nhỉ", "B:Côn Lôn lạnh lắm, muỗi chết hết rồi, chỉ còn đạo sĩ Võ Đang đi lạc", "C:hai đạo sĩ cãi nhau thì ai làm phép cho đội" }),
            new GhCanh("ty_nm_dep", "Thi văn nghệ", "phai", "A=thuyyen B=ngami C@tauhai", new[] { "A:Thúy Yên với Nga Mi đứng cạnh nhau thì quái không biết nhìn ai", "B:quái nhìn Nga Mi vì Nga Mi đang buff cho đội", "A:Thúy Yên múa một điệu là quái đứng im", "B:Nga Mi gảy một khúc là quái ngủ luôn", "C:hai phái thi văn nghệ, tui làm giám khảo, quái làm khán giả" }),
            new GhCanh("cb_nd_ran", "Cháo rắn", "phai", "A=caibang B=ngudoc", new[] { "A:rắn của Ngũ Độc béo thế, Cái Bang xin một con nấu cháo được không", "B:ăn thử đi, đảm bảo ngủ một giấc ba ngày", "A:Cái Bang ngủ ở đâu cũng hồi máu, sợ gì", "B:hồi máu thì được, hồi trí khôn thì chưa chắc" }),
            new GhCanh("thay_gio", "Sai giờ", "cuonghoa", "A@thayboi B@caycu", new[] { "B:đập +{n} tạch bốn lần liền, bỏ game đây", "A:con đập lúc mấy giờ", "B:lúc nãy chứ mấy giờ", "A:đó, sai giờ, phải đập lúc ba giờ sáng, quay mặt về hướng bắc", "B:lần trước thầy bảo hướng nam", "A:lần trước khác, sao dời rồi", "C:thế thầy đập được bao nhiêu rồi", "A:thầy chưa đập bao giờ, thầy chỉ xem cho người khác" }),
            new GhCanh("lag_xua", "Hồi xưa", "lag", "A@thanhlag B@laolang C@tauhai", new[] { "A:lag quá ae, đánh một chiêu ba giây mới ra", "B:lag hay gà", "A:lag thật mà, nhân vật tôi đang đứng giữa {map} nhìn trời", "B:hồi xưa ông chơi mạng chập chờn còn chẳng kêu", "A:hồi xưa làm gì có game này", "C:hồi xưa ông ấy chơi ô ăn quan" }),
            new GhCanh("hoi_cap", "Hỏi lần hai", "hoiduong", "A@gamo B@totbung C@laolang", new[] { "A:các anh chị ơi cấp {lvl} em nên luyện ở đâu ạ", "B:ra {map} đi em, quái dễ, có gì gọi mình", "C:câu này hôm qua hỏi rồi", "A:dạ hôm qua em hỏi cấp khác ạ", "C:...ừ thì đi đi" }),
            new GhCanh("xin_binh", "Một trăm bình", "xin", "A@gamo B@daigia C@hong", new[] { "A:anh chị nào dư bình máu cho em xin vài bình ạ", "B:bao nhiêu", "A:dạ vài bình thôi ạ", "B:anh gửi rồi đấy, một trăm bình, uống dần", "A:em cảm ơn {goiB}, em sẽ nhớ tên {goiB} suốt đời", "C:{goiB} {B} ơi tui cũng nghèo" }),
            new GhCanh("ks_heo", "Nửa con heo", "caycap", "A@caycu B@tretrau C@tauhai", new[] { "A:{B} ks quái của tôi ở {map} ba lần rồi đấy", "B:quái có ghi tên mày không", "A:tôi đánh nó nửa máu rồi", "B:thì nửa còn lại tao đánh, công bằng", "A:công bằng chỗ nào, kinh nghiệm thì mày ăn hết", "C:thôi chia nhau, mỗi người một nửa con heo" }),
            new GhCanh("wb_lag", "Đánh kiếp sau", "bosstg", "B@daigia C@thanhlag wb", new[] { "A:{wb} ra rồi ae, lên lẹ", "B:anh tới rồi, ai muốn hộp thì đứng sau anh", "C:tôi đang chạy, mà lag nên chạy tại chỗ", "A:{C} tới nơi chắc boss đã đầu thai", "C:thì tôi đánh kiếp sau của nó" }),
            new GhCanh("wb_xep_hang", "Xếp hàng đánh boss", "bosstg", "A@laolang B@gamo C@tretrau wb", new[] { "A:đánh {wb} thì đứng sau lưng boss, tụi nhỏ nhớ chưa", "B:dạ sau lưng là phía nào ạ", "A:phía không có mặt", "C:tao đứng trước mặt nó cho nó sợ", "A:ừ, {C} đứng trước, ae đứng sau, {C} nằm thì ae biết boss đánh đau cỡ nào" }),
            new GhCanh("dem_cu", "Cú đêm", "dem", "B@tauhai C@totbung dem", new[] { "A:ba giờ sáng rồi mà server vẫn còn người", "B:cú đêm điểm danh, tui có mặt", "C:ae ngủ đi, mai còn đi làm", "B:mai tui nghỉ, nghỉ vì thức đêm", "A:nghe hợp lý [vl|vãi]" }),
            new GhCanh("dem_ma", "Chuyện ma lúc nửa đêm", "dem", "A@hong B@thayboi C@tauhai dem", new[] { "A:nửa đêm mà tui thấy có người đứng im ở góc Tuyền Châu cả tiếng", "B:giờ này là giờ âm, đừng nhìn lâu", "A:người đó tên đỏ", "C:đó không phải ma, đó là Đồ sát treo máy", "B:Đồ sát treo máy còn đáng sợ hơn ma" }),
            new GhCanh("khoe_ao", "Ba cái áo", "khoe", "A@khoedo B@daigia C@gamo", new[] { "A:áo mới, ae ra {thanh} ngắm", "B:áo đó anh có ba cái, cái nào cũng mặc một lần", "A:mặc một lần rồi vứt à", "B:không, tặng mấy đứa đứng xin", "C:{goiB} ơi còn cái nào không ạ" }),
            new GhCanh("khoe_cap", "Chuyện cấp không quan trọng", "khoe", "A@khoedo B@laolang C@hong", new[] { "A:cấp {lvl} rồi, đứa nào theo kịp", "B:cấp đó ông lên từ tết năm ngoái", "A:thế giờ ông cấp mấy", "B:...chuyện cấp không quan trọng", "C:ông ấy nghỉ game một năm, giờ mới quay lại" }),
            new GhCanh("pk_hen", "Hẹn giờ", "pk", "A@tretrau B@caycu C@hong", new[] { "B:đứa nào vừa giết tôi ở {map}, ra mặt", "A:tao đây, sao", "B:đợi đấy, tôi về mua bình rồi quay lại", "A:mua nhiều vào, lần trước uống ba bình vẫn nằm", "C:hai ông hẹn giờ đi, tui rủ ae ra xem" }),
            new GhCanh("chet_ho", "Hô trên kênh", "chet", "A@caycu B@tauhai", new[] { "A:lại chết, quái ở {map} đánh đau [vl|thật]", "B:tại quái biết {A} hôm nay hết thuốc", "A:sao nó biết", "B:tại {A} hô trên kênh thế giới cả buổi" }),
            new GhCanh("tl_heo", "Niệm kinh trước khi đấm", "phai", "A=thieulam", new[] { "A:ăn chay cả tuần, nhìn con heo ở {map} mà thèm", "B:sư mà thèm thịt là phá giới đấy", "A:không, thèm đánh nó thôi", "C:quái cũng là sinh linh đấy sư ơi", "A:A Di Đà Phật, vậy để bần tăng niệm kinh cho nó trước khi đấm" }),
            new GhCanh("dm_ban", "Bắn cảnh cáo", "phai", "A=duongmon", new[] { "A:Đường Môn bắn trăm phát trúng trăm", "B:thế sao nãy con thỏ ở {map} còn chạy", "A:bắn cảnh cáo", "B:cảnh cáo [chín|mười] phát liền", "A:con thỏ đó cứng đầu" }),
            new GhCanh("nd_sinh_nhat", "Sinh nhật con cổ", "phai", "A=ngudoc", new[] { "A:hôm nay sinh nhật con cổ của {toi}, ai qua chơi không", "B:sinh nhật con sâu à", "A:cổ trùng, không phải sâu, nó nghe thấy là buồn đấy", "B:nó buồn thì sao", "A:thì nó tới thăm {B} tối nay", "B:thôi chúc mừng sinh nhật cổ" }),
            new GhCanh("cl_xuong_nui", "Đổi bùa lấy hàng", "tien", "A=conlon B@conbuon", new[] { "A:Côn Lôn mới xuống núi, Biện Kinh đông quá", "B:đạo hữu mua gì không, em bán rẻ cho người mới", "A:bần đạo không có tiền, bần đạo có bùa", "B:bùa đổi được không", "A:đổi được, bùa gọi sét, đánh vào ai thì tùy", "B:thôi em tặng luôn" }),
            new GhCanh("mg_huyet", "Mạnh quá nên nằm", "phai", "A=minhgiao/jx27 C@tauhai", new[] { "A:Huyết Nhân càng ít máu càng mạnh, nên {toi} không uống bình", "B:thế sao nãy nằm ở {map}", "A:mạnh quá nên nằm nghỉ", "C:mạnh tới mức không đứng dậy nổi" }),
            new GhCanh("ty_dieu", "Con điêu ăn gì", "phai", "A=thuyyen/jx30", new[] { "A:con điêu của Linh Nữ đánh hộ cả buổi, mình chỉ đứng thổi tiêu", "B:thế đội chia kinh nghiệm cho con điêu à", "A:con điêu không cần, nó chỉ cần ăn", "B:ăn gì", "A:ăn người hay chọc Thúy Yên" }),
            new GhCanh("tk_so_chet", "Không có mặt mũi để mất", "phoban", "A@totbung B@gamo C@laolang", new[] { "A:ai đi Tàng Kiếm {tier} vào đội mình, mình dẫn", "B:em đi được không ạ, em sợ chết", "A:trong ải chết thì hồi sinh tại chỗ, không mất gì đâu", "C:không mất kinh nghiệm nhưng mất mặt", "B:em không có mặt mũi gì để mất ạ" }),
            new GhCanh("tk_hoa", "Hoa ải 3", "phoban", "B@tauhai", new[] { "A:ải 3 đứa nào giẫm luống hoa vậy, trùm lên máu kìa", "B:tui hái hoa tặng trùm, ai ngờ trùm giận", "A:giẫm từ ba lần là trùm cộng máu đấy", "B:tui chỉ giẫm hai lần, lần ba là gió thổi" }),
            new GhCanh("hop_tay_trai", "Tay trái tài lộc", "sukien", "A@caycu B@khoedo C@thayboi", new[] { "A:mở hai mươi Hộp Hên Xui ra toàn đồ xui", "B:anh mở một hộp ra đồ hiếm luôn", "A:sao số {B} đỏ thế", "C:tại {B} mở bằng tay trái, tay trái là tay tài lộc", "A:thôi để tôi thử tay trái", "A:vẫn xui" }),
            new GhCanh("dau_gia_phut_cuoi", "Phút cuối", "tien", "A@daigia B@caycu C@conbuon", new[] { "B:đấu giá phút cuối bị đứa nào vượt giá, cay", "A:anh đấy", "B:giàu thế mua làm gì", "A:mua để không ai có", "C:{goiA} {A} ơi bán lại cho em, em lời chút đỉnh" }),
            new GhCanh("hong_nghi", "Nằm nghỉ có trả phí", "pk", "A@hong", new[] { "A:ae ơi nãy ai giết ai ở {map} vậy, tui tới muộn", "B:{C} bị Đồ sát chém đấy", "C:không phải bị chém, {toi} nằm nghỉ", "A:nằm nghỉ mà mất kinh nghiệm à", "C:nghỉ có trả phí" }),
            new GhCanh("lao_di_bo", "Đợi ông đi bộ tới", "doithuong", "A@laolang B@tretrau", new[] { "A:hồi xưa ông chơi game này chưa có ngựa, đi bộ từ Biện Kinh tới Thành Đô", "B:xưa rồi ông ơi", "A:xưa nhưng còn đánh được mày", "B:ra lôi đài", "A:ra thì ra, nhưng đợi ông đi bộ tới" }),
            new GhCanh("loidai_binh", "Ba bình", "loidai", "A@caycu B@khoedo", new[] { "A:thua lôi đài vì {B} uống bình đúng lúc", "B:uống bình đúng lúc là kỹ năng", "A:tôi cũng uống mà", "B:{A} uống lúc đã nằm", "C:uống bình sau khi nằm là để hồi sinh trong lòng" }),
            new GhCanh("ct_nham_phe", "Đầu bếp phe Liêu", "chientruong", "A@tauhai", new[] { "A:vào chiến trường tui chạy nhầm sang phe Liêu, họ tưởng tui là gián điệp", "B:rồi sao", "A:tui khai là đi lạc, họ cho tui làm đầu bếp", "B:thế phe Tống thắng không", "A:thắng, nhờ đồ ăn tui nấu cho phe Liêu" }),
            new GhCanh("nm_cuu", "Đợi chút", "chet", "A=ngami B@caycu,thanhlag", new[] { "B:lại chết ở {map}, chẳng ai cứu", "A:gọi Nga Mi đi, Nga Mi cứu người trước hỏi chuyện sau", "B:thế {A} tới đi", "A:đợi chút, đang buff cho đội khác", "B:thế là chết thêm lần nữa" }),
            new GhCanh("cb_ngu_duong", "Ngủ giữa đường", "doithuong", "A=caibang", new[] { "A:Cái Bang ngủ đâu cũng hồi máu, nên {toi} ngủ giữa đường Tuyền Châu", "B:thế ngựa người ta giẫm thì sao", "A:thì hồi máu tiếp", "C:lần sau ngủ ở vệ đường giùm cái, chắn lối" }),
            new GhCanh("dg_ty_cho", "Chợ của ai", "phai", "A=duonggia B=thuyyen C@hong", new[] { "A:Thúy Yên ghét triều đình mà sao vẫn đi chợ Biện Kinh", "B:chợ là của dân, không phải của triều đình", "A:lính Dương phủ gác cổng chợ đấy", "B:gác cho kỹ, Thúy Yên mua xong còn mang hàng về", "C:cãi nhau xong ai trả tiền hàng" }),
            new GhCanh("nm_nd_giai", "Ăn ý", "phai", "A=ngami B=ngudoc", new[] { "B:Ngũ Độc thả độc tới đâu là bãi đó sạch quái", "A:rồi Nga Mi phải đi giải độc cho người đi ngang", "B:người đi ngang thì tự mua thuốc giải", "A:mua ở đâu, ở chỗ Ngũ Độc chứ đâu, đúng là làm ăn", "C:một bên thả độc một bên giải độc, ăn ý quá còn gì" }),
            new GhCanh("vd_but", "Đơn xin vào đội", "phai", "A=vodang/jx15 B=vodang/daogia", new[] { "A:Võ Đang Tục Gia cầm bút đây, ai còn nhớ không", "B:nhớ chứ, hôm qua thấy {A} viết đơn xin vào đội", "A:viết rồi nhưng không ai duyệt", "B:tại chữ xấu" }),
            new GhCanh("tl_nm_phat", "Cùng cửa Phật", "phai", "A=thieulam B=ngami", new[] { "A:Thiếu Lâm với Nga Mi cùng cửa Phật, đi chung đi", "B:đi thì đi, sư đứng trước, Nga Mi buff sau", "A:lỡ sư nằm thì sao", "B:thì Nga Mi đọc kinh siêu độ" }),
            new GhCanh("dm_dg_hang", "Quân lệnh không phải vàng", "tien", "A=duongmon B=duonggia", new[] { "B:Dương phủ cần thêm ám khí cho chiến trường, Đường Môn có hàng không", "A:có, trả tiền trước, giao sau", "B:quân lệnh đấy, trả sau được không", "A:Đường Môn không nhận quân lệnh, chỉ nhận vàng" }),
            new GhCanh("mg_tl_bo", "Quay đầu là bờ", "phai", "A=minhgiao B=thieulam", new[] { "B:ma giáo mau quay đầu là bờ, chùa vẫn mở cửa", "A:quay đầu rồi, thấy bờ toàn sư đứng chắn", "B:sư đứng đó để đón", "A:đón kiểu gì mà tay cầm côn" }),
            new GhCanh("tl_dau_phu", "Đậu phụ", "doithuong", "A=thieulam B=thieulam", new[] { "A:sư huynh ơi, hôm nay ăn chay món gì", "B:đậu phụ, như hôm qua, như mười năm trước", "A:mai có đổi món không", "B:mai đậu phụ chiên" }),
            new GhCanh("muon_tien", "Mai trả hai vàng", "xin", "A@tauhai B@conbuon", new[] { "A:cho tui mượn một vàng, mai trả hai vàng", "B:mai trả thật không", "A:thật, mai tui trả hai vàng, ngày kia tui mượn ba vàng", "B:thôi khỏi" }),
            new GhCanh("nham_kenh", "Nhầm kênh", "doithuong", "A@gamo C@tauhai", new[] { "A:mẹ ơi con ăn cơm rồi", "B:nhầm kênh rồi em ơi", "A:dạ em nhầm, em xin lỗi ạ", "C:không sao, giờ cả server biết em ăn cơm rồi" }),
            new GhCanh("tk_rot_mang", "Xem thông báo", "phoban", "A@thanhlag", new[] { "A:rớt mạng giữa ải 4, vào lại thì đội qua ải 5 rồi", "B:thế được thưởng không", "A:được, được xem thông báo đội qua ải" }),
            new GhCanh("heo_chao", "Con heo đầu đàn", "caycap", "A@tauhai", new[] { "A:tui cày ở {map} lâu tới mức con heo đầu đàn chào tui mỗi sáng", "B:rồi sao còn đánh nó", "A:nó chào tui, tui chào lại bằng chiêu" }),
            new GhCanh("thay_pk", "Đoán được mà không né được", "pk", "A@thayboi", new[] { "A:hôm nay ra đường gặp tên đỏ, thầy đoán trước rồi", "B:đoán trước sao không né", "A:đoán được chứ đâu có né được" }),
            new GhCanh("chon_phai", "Chọn phái", "phai", "A@gamo BC=T,G", new[] { "A:em nên vào phái nào ạ", "B:vào {phaiB} đi, mạnh nhất server", "C:vào {phaiC}, {phaiB} gà lắm", "B:{phaiC} mà cũng nói người khác gà", "A:thôi em tạo hai nhân vật chơi cả hai ạ" }),
            new GhCanh("dg_ngua", "Lính gác cũng là Dương phủ", "ngua", "A=duonggia", new[] { "A:Dương Gia xuống ngựa là mất nửa sức mạnh", "B:thế sao không cưỡi ngựa vào thành", "A:cưỡi rồi, bị lính gác bảo dắt bộ", "B:lính gác là ai", "A:cũng là Dương phủ" }),
            new GhCanh("cl_ty_co_don", "Hội không có minh hữu", "phai", "A=conlon B=thuyyen", new[] { "A:nghe nói Côn Lôn với Thúy Yên là hai phái không có minh hữu", "B:thế là hai phái có chung một điểm", "A:vậy kết minh đi", "B:kết minh rồi thì không còn là phái không có minh hữu nữa", "A:...thôi giữ nguyên cho đúng lore" }),
            new GhCanh("nd_ty_cho", "Chợ Đại Lý", "phai", "A=ngudoc B=thuyyen", new[] { "A:Đại Lý dạo này đông người lạ quá", "B:người lạ là ai", "A:mấy cô múa quạt ở Điểm Thương xuống chợ", "B:còn mấy người nuôi rắn ở Miêu Lĩnh lên chợ thì sao", "A:thì chợ có cả rắn lẫn quạt, vui" }),
            new GhCanh("cb_dg_luong", "Quân lương", "chientruong", "A=caibang B=duonggia", new[] { "B:Nhạn Môn Quan thiếu người, Cái Bang có đi không", "A:có, Cái Bang đi đâu cũng có, miễn là có cơm", "B:quân lương có đủ", "A:vậy cả bang đi luôn" }),
            new GhCanh("vd_ty_mua", "Múa kiếm múa quạt", "phai", "A=vodang B=thuyyen", new[] { "A:Võ Đang múa kiếm cũng đẹp chẳng kém Thúy Yên múa quạt", "B:Võ Đang múa kiếm để đánh, Thúy Yên múa quạt để thắng", "A:thắng ai", "B:thắng người vừa nói câu đó" }),
            new GhCanh("daigia_dap", "Nghèo mới đáng sợ", "cuonghoa", "A@daigia B@caycu", new[] { "A:đập +{n} tạch, mua cái mới đập tiếp", "B:giàu thì nói làm gì", "A:nói để ae biết tạch không đáng sợ", "B:tạch không đáng sợ, nghèo mới đáng sợ" }),
            new GhCanh("dap_cung", "Đập chung một lò", "cuonghoa", "A@caycu B@hong C@thayboi", new[] { "A:tạch nữa rồi, thợ rèn ở {thanh} chắc ghét tôi", "B:thợ rèn đó hôm nay ai đập cũng tạch, tui ngồi đếm được [7|8] người rồi", "C:lò đó hôm nay phạm sát, sang thành khác mà đập", "A:thành khác cũng thợ rèn đó thôi", "C:thì đổi mặt, đội nón vào" }),
            new GhCanh("da_khamde", "Khảm đè", "daquy", "A@gamo B@laolang C@tauhai", new[] { "A:em khảm viên mới vào lỗ cũ, viên cũ đâu mất rồi ạ", "B:khảm đè thì viên cũ mất, ai bảo không đọc", "A:dạ viên cũ cấp cao hơn ạ", "C:thôi coi như cúng cho cái áo" }),
            new GhCanh("ngua_day", "Xuống đẩy ngựa", "ngua", "A@tauhai B@daigia", new[] { "A:ngựa tui chạy chậm tới mức tui xuống đẩy", "B:bán đi, anh mua con mới cho", "A:bán thì ai mua", "B:anh mua, mua về cho đứng làm cảnh" }),
            new GhCanh("ct_doi_hinh", "Đội hình", "chientruong", "A@laolang B@tretrau C@totbung", new[] { "A:vào chiến trường nhớ giữ đội hình, đừng chạy lung tung", "B:đội hình gì, gặp là chém", "A:gặp là chém nên lần trước phe mình thua", "C:thôi ai mới vào thì đi sau mình, mình dẫn", "B:tao đi trước, ai theo thì theo" }),
            new GhCanh("hoi_auto", "Bấm Alt", "hoiduong", "A@gamo B@tauhai C@totbung", new[] { "A:auto bật ở đâu ạ, em bấm mãi không thấy", "B:em bấm Alt với F4 cùng lúc", "C:đừng nghe {B}, bấm vậy là thoát game đấy", "A:dạ em bấm rồi ạ", "C:...em vào lại đi, mình chỉ cho" }),
            new GhCanh("loidai_chay", "Chạy vòng vòng", "loidai", "A@laolang B@thanhlag", new[] { "A:lôi đài giờ toàn đứa chạy vòng vòng, hồi xưa đứng đánh", "B:tôi không chạy, tôi lag nên nhân vật tự chạy", "A:thế sao thắng", "B:đối thủ đuổi theo mệt quá bỏ cuộc" }),
            new GhCanh("nd_tl_cam_hoa", "Cảm hóa", "phai", "A=thieulam B=ngudoc", new[] { "A:Ngũ Độc quay đầu đi, Thiếu Lâm cảm hóa cho", "B:cảm hóa thế nào", "A:niệm kinh cho nghe ba ngày ba đêm", "B:thế thì cổ trùng của {toi} cũng thành Phật mất" }),
            new GhCanh("tk_ai_ganh", "Ai gánh", "phoban", "A@khoedo B@caycu C@tauhai", new[] { "A:vừa qua ải 5, một mình anh gánh cả đội", "B:gánh gì, {A} chết ở ải 4 hai lần", "A:chết là chiến thuật, nằm cho trùm mất tập trung", "C:chiến thuật này tui dùng từ hồi tạo nhân vật" }),
            new GhCanh("doi_mua", "Mưa thì cày", "doithuong", "A@totbung B@thanhlag C@tauhai", new[] { "A:trời mưa, ae ở nhà cày cho vui", "B:mưa thì mạng nhà tôi lag gấp đôi", "C:mưa thì quái cũng ướt, đánh dễ trượt", "A:...nghe chẳng hợp lý gì mà vui" }),
            new GhCanh("dem_ngu_gat", "Ngủ gật giữa bãi", "dem", "A@caycu B@tretrau dem", new[] { "A:ngủ gật giữa bãi, tỉnh dậy thấy mình nằm ở thành", "B:tao đấy", "A:nửa đêm cũng không tha à", "B:nửa đêm mới dễ, ai cũng ngủ gật" }),
            new GhCanh("xin_via", "Xin vía", "cuonghoa", "A@hong B@khoedo C@thayboi", new[] { "A:ai vừa lên +12 trên hệ thống vậy, cho xin vía", "B:anh đây, vía đây, lấy đi", "C:vía người khác cho thì phải trả lễ, không là phản tác dụng", "A:trả lễ thế nào thầy", "C:chuyển cho thầy một vàng" }),
            new GhCanh("xa_thai_quan", "Bà đỡ đội nón sắt", "phai", "A=duonggia B@tretrau,caycu C@tauhai", new[] { "B:Dương phủ toàn người già, chưởng môn trăm tuổi", "A:Xa Thái Quân trăm tuổi vẫn cầm thương ra trận, {B} cấp mấy rồi", "B:...cấp {lvl}", "A:Xa Thái Quân lên cấp đó từ lúc còn chưa biết đi", "C:Xa Thái Quân sinh ra đã cầm thương, bà đỡ còn phải đội nón sắt" }),
            new GhCanh("tan_bat_tri", "Sư phụ Bất Tri", "hoiduong", "A=conlon B@gamo", new[] { "B:{goiA} ơi Thiên Sư học ở đâu ạ", "A:tìm Tần Bất Tri sư phụ", "B:dạ sư phụ ở đâu ạ", "A:không biết", "B:thế sao {goiA} học được", "A:thì vì thế sư phụ mới tên là Bất Tri" }),
            new GhCanh("phuong_that_phat", "Tiệm sư môn", "tien", "A=minhgiao B@conbuon", new[] { "B:tiệm sư môn Minh Giáo bán đắt thế, em mở sạp ngay cạnh bán rẻ hơn được không", "A:Phương Thất Phật giữ tiệm, mở sạp cạnh thì coi chừng bị đốt sạp", "B:thế em bán giá bằng Phương Thất Phật", "A:thì không ai mua", "C:tóm lại Minh Giáo độc quyền" }),
            new GhCanh("huyen_kho", "Đấm cho khổ", "phai", "A=thieulam/votong B@tretrau C@hong", new[] { "B:Võ Tông đấm yếu xìu", "A:Huyền Khổ đại sư dạy rồi, đấm là phải đấm cho khổ", "B:khổ ai", "A:khổ người bị đấm, ra đây", "C:lại có người sắp được độ hóa bằng nắm đấm" }),
            new GhCanh("tu_hac", "Nước cũng có lúc sôi", "phai", "A=vodang B=thieulam", new[] { "A:Tử Hạc Chân Nhân dạy đệ tử Võ Đang phải tĩnh như nước", "B:thế sao {A} cãi trên kênh thế giới cả buổi", "A:nước cũng có lúc sôi", "B:A Di Đà Phật, sôi thì cho sư xin ít nấu mì chay" }),
            new GhCanh("long_nguyet", "Độc thân là kỹ năng bị động", "phai", "A=duongmon/jx31 B@tauhai", new[] { "B:nghe nói Nhậm Hiệp Đường Môn toàn người lạnh lùng", "A:sư phụ Đường Lộng Nguyệt dạy rồi, tình cảm làm tay run, tay run thì trượt", "B:thế {A} có người yêu chưa", "A:chưa, tay chưa trượt phát nào", "B:tui hiểu rồi, độc thân là kỹ năng bị động của Nhậm Hiệp" }),
            new GhCanh("que_anh", "Tên mục chưa", "phai", "A=duonggia/jx18 B=thuyyen", new[] { "B:Cung Kỵ bắn từ xa thế, có dám lại gần không", "A:Mục Quế Anh dạy rồi, cung gỗ mục tên tre mục vẫn lấy đầu tướng giữa vạn quân", "B:thế tên của {A} mục chưa", "A:chưa, mới mua ở Ngự Các", "B:hèn gì bắn trượt" }),
            new GhCanh("hoang_nhi", "Đường vòng", "phai", "A=thuyyen B=duonggia", new[] { "A:chưởng môn Sài Hoàng Nhi dặn, thấy lính nhà Tống thì đi đường vòng", "B:thế sao {A} đứng chắn đường lính Dương phủ", "A:vì đây là đường vòng" }),
            new GhCanh("bat_vang", "Bát vàng", "phai", "A=caibang B@daigia C@hong", new[] { "B:Cái Bang nhận đệ tử có cần tiền không", "A:Long Tại Thiên nhận đệ tử chỉ hỏi một câu, có bát chưa", "B:{toi} có bát vàng được không", "A:được, bát vàng thì vào thẳng chức trưởng lão", "C:Cái Bang cũng biết làm ăn ghê" }),
            new GhCanh("bach_hieu_sinh", "Biết tuốt", "hoiduong", "A@gamo B@laolang C@tauhai", new[] { "A:em hỏi Bách Hiểu Sinh mà ông ấy không biết đường tới {map} ạ", "B:Bách Hiểu Sinh biết chuyện thiên hạ, không biết đường, đường thì hỏi xa phu", "C:Bách Hiểu Sinh biết tuốt nhưng không biết mình đang đứng ở đâu", "A:dạ giống em ạ" }),
            new GhCanh("khau_chuan", "Việc nước, việc đưa thư", "caycap", "A@caycu B@totbung C@tauhai", new[] { "A:Khấu Chuẩn giao việc gì mà nhiều thế, chạy đi chạy lại cả buổi", "B:Khấu Chuẩn làm quan to mà, việc nước nhiều", "A:việc nước thì liên quan gì tới việc tôi đi đưa thư", "C:ông ấy nhờ ae đưa thư để tiết kiệm tiền xa phu" }),
            new GhCanh("hoan_nhan", "Loại con chưa có", "daquy", "A@caycu B@thayboi", new[] { "A:Hoàn Nhan Hy Y đục lỗ thì luôn thành, mà sao đá tôi khảm vào nhìn vẫn xấu", "B:tại con khảm viên màu không hợp mệnh", "A:đá có bốn loại, mệnh tôi hợp loại nào", "B:loại con chưa có" }),
            new GhCanh("tong_giang", "Toàn người nóng tính", "phoban", "A@totbung B@tretrau C@tauhai", new[] { "A:Tống Giang ở Lương Sơn đang cần người, ai đi cùng mình không", "B:đi đánh Lương Sơn à", "A:không, đi giúp Tống Giang", "B:thế không đánh ai à, chán", "C:tới Lương Sơn kiểu gì cũng có đánh, ở đó toàn người nóng tính" }),
            new GhCanh("chan_nhu", "Con cổ cũng được hồi máu", "phai", "A=ngami B=ngudoc", new[] { "B:Nga Mi có hồi máu cho cả Ngũ Độc không", "A:Chân Như Sư Thái dạy cứu người không phân biệt phái", "B:thế hồi cho {toi} đi", "A:hồi rồi, nhưng {B} đứng xa ra, con cổ trên vai {B} cũng được hồi máu đấy" }),
            new GhCanh("huyen_tu_phuong_lap", "Cãi hộ chưởng môn", "phai", "A=thieulam B=minhgiao", new[] { "A:phương trượng Huyền Từ nói Minh Giáo chỉ cần quay đầu là bờ", "B:giáo chủ Phương Lạp nói bờ đó toàn sư đứng cầm côn", "A:sư cầm côn để đỡ người qua sông", "B:đỡ kiểu gì mà gõ vào đầu", "C:hai vị chưởng môn chưa gặp nhau mà đệ tử đã cãi hộ rồi" }),
        };
    }
}
