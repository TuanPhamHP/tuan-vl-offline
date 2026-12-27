# Thiết kế giao diện: lời thoại NPC

Đọc [npc.md](npc.md) mục 3 trước. Yêu cầu của chủ dự án ngày 25/12/2026: lời trong hội thoại NPC và cửa hàng phải thật buồn cười. **Chờ chủ dự án duyệt.**

Phạm vi: mọi câu NPC nói trong tấm hội thoại, lời rao ở cửa hàng, câu báo khi mua bán, lời việc sư môn, lời nhiệm vụ của `QuestsJx2`. Giữ nguyên: tên NPC, tên nhiệm vụ, chữ trên nút, dòng số liệu (số lượt, số điểm, thưởng), điều kiện. Chuỗi cũ `Quests.cs`, `QuestsV2.cs`, hội thoại giữa trận của Tàng Kiếm, Vạn Kiếm Trũng, Yến Vân không đổi.

## 1. Luật viết

- Mỗi câu một cú đùa, cú chốt nằm cuối. Đùa vào thói quen, túi tiền, tuổi già, đồ nghề của chính NPC; không chê người chơi nghèo hay yếu.
- **Việc cần làm phải còn nguyên**: đi đâu, gặp ai, hạ con gì, bao nhiêu. Đọc lướt vẫn biết làm gì.
- Lời giao, lời trả khoảng 180 ký tự trở xuống, câu kèm điều kiện tối đa 200, lời rao và câu báo tối đa 90.
- Không tiếng Anh, không tục. Chuyện buồn (mẹ ốm, vợ bị bắt) thì đùa vào người kể, không đùa vào nạn nhân.
- Chỗ `{ }` là dữ liệu, code điền như cũ.

## 2. Cửa hàng

Lời rao đứng dưới tên NPC. Mở cửa hàng thì chọn ngẫu nhiên một câu, không lặp câu vừa hiện. Câu theo tình huống thay lời rao trong 4 giây rồi trở lại. Dùng ngẫu nhiên của giao diện, không gọi bộ ngẫu nhiên của sim.

| Lúc | Cửa hàng sư môn | Dược phẩm | Tạp hóa |
|---|---|---|---|
| Mở, câu 1 | Hàng sư môn, bền ba đời. Đời nào hỏng thì tính đời đó. | Thuốc đắng dã tật. Thuốc của ta đắng tới mức bệnh tự bỏ đi. | Đồ cũ, đồ mẻ, đồ không biết của ai, ta mua tất. Đừng nói là của ai. |
| Mở, câu 2 | Đồng môn thì không nói thách. Ta nói giá thật, nghe xong mới sốc. | Mua phòng khi cần. Lúc cần mà chạy về mua thì ta bán cho người khác rồi. | Rao bán rẻ hai mươi năm nay. Người rẻ là ta, còn hàng thì tùy. |
| Mở, câu 3 | Mặc đồ này ra đường, ai cũng biết phái nào. Bị đuổi cũng biết phái nào. | Ta khâu vết thương rất đẹp, nhưng khuyên thiếu hiệp đừng sưu tập. | Bày ra đây xem nào. Ta định giá bằng mắt, mắt trái hơi mờ. |
| Mua hoặc bán xong | Của thiếu hiệp đây. Mặc hỏng thì về, mặc đẹp thì bảo là mua ở đây. | Gói kỹ rồi đấy. Uống trước khi ngã, sau khi ngã khó uống lắm. | Chốt! Ta lỗ nặng vụ này. Vụ nào ta cũng lỗ nặng. |
| Thiếu tiền | Tiền chưa đủ. Sư môn cho nợ tình, không cho nợ bạc. | Thiếu tiền à? Hít một hơi miễn phí nhé, ngoài cửa ấy. | |
| Thiếu điểm sư môn, Ma Tinh | Món này đòi thêm công lao. Làm việc sư môn đi rồi nó tự hiền lại. | | |
| Chưa mặc được (cấp, giới tính, hệ phái) | Cầm về ngắm thì được, mặc thì chưa vừa. | | |
| Không có gì để bán | | | Túi sạch hơn mặt ta. Đi nhặt thêm rồi quay lại. |
| Bán món đang mạnh hơn đồ mặc | | | Món này ngon hơn món đang mặc đấy. Bán thì ta mừng, thiếu hiệp nghĩ kỹ. |

Câu lý do chính xác ("Mua cần 150 điểm sư môn") vẫn hiện ở thẻ đồ; lời rao chỉ nói thêm.

## 3. Lời chào cố định trong tấm

| Chỗ trong code | Câu mới |
|---|---|
| `Hud`, đứng xa | Đứng xa thế, gào khản cổ mất. Lại gần đây mà nói. |
| `Hud`, bái sư, cấp chưa đủ | Tới cấp {10} mới bái sư được. Sư phụ nào cũng ngại dạy lại từ đầu. |
| `Hud`, đã nhập môn | Đã là đệ tử {phái}. Trốn học cũng vẫn là đệ tử {phái}. |
| `Hud`, xa phu | Muốn đi đâu cứ nói. Ngựa nhớ đường, lão chỉ ngồi cho oai. |
| `Hud`, rương, chưa đủ cấp | Tới cấp {n} mới thuê được rương. Giờ có gì đâu mà gửi. |
| `Hud`, đại lao | Ngồi yên đó. Còn {n} phút nữa mới mãn hạn. Cơm trưa có rau, tối cũng rau đó. |
| `Hud`, đầu thú | Ngươi mang {n} điểm PK. Đầu thú thì ngồi đại lao {n} phút, ra là sạch tội. Chiếu nằm tự mang. |
| `Hud`, chọn phe | Muốn ra trận Nhạn Môn Quan thì phải đứng về một phe. Đã gia nhập phe {phe} thì không đổi được nữa, có đứng giữa cũng bị cả hai bên đánh. |
| `Hud`, bí kiếp sai thành | Lão phu chỉ đổi bí kiếp ở Biện Kinh, Tương Dương, Thành Đô. Ở đây lão phu đang nghỉ mát. |
| `Hud`, yếu quyết | Yếu quyết bổn môn đây, cứ chọn. Đọc không hiểu là đúng rồi, ta cũng vậy. |
| `Hud`, Tàng Kiếm, thiếu người | Đi một mình thì cổng sơn trang cười cho. Gõ "pt" ở ô chat, hoặc bấm nút dưới để gọi đồng đạo. |
| `Hud`, bộ 3 chưa có | Trong hành trang chưa có trang bị sư môn bộ 3 nào nâng được. Cháu nhìn kỹ hai lần rồi. |
| `HanhCuocPanel.SAY` | Bí kiếp các phái bỗng dưng biến mất, Minh Chủ Kim Sơn sợ rơi vào tay kẻ xấu nên giao cho lão phu. Muốn đổi thì đưa Lệnh bài sư môn, đừng hỏi vì sao lão phu có. |
| `HanhCuocPanel.SAY_EARLY` | Đừng hỏi sao ta cứ bôn ba khắp nơi! Người ta gọi là tiêu diêu tự tại, chủ nợ gọi là bỏ trốn. |
| `VanSuc.NPC_SAY` | Văn Sức làm từ Chỉ Vàng, Ngân Ti, Ngọc Thạch, Mã Não, rập vào trang bị thì tăng chiến đấu lẫn phòng ngự ngũ hành. Kim đâm vào tay ta bảy lần mới ra một món, nên đừng trả giá. |
| `VanSuc.GUIDE_SAY` | Võ Lâm Minh tìm người luyện Văn Sức. Đủ cấp 90 thì lão gửi năm khắc bản và ít Lưu Kim, mang tới Lưu Thi Anh mà học. Lão học rồi, thêu ra con vịt. |
| `Folk.NPC_SAY` | Giang hồ mệt mỏi thì ghé lão chơi vài ván dân gian. Đặt chút Linh Thạch, thắng lão trả gấp đôi, thua thì lão an ủi miễn phí. |
| `TangKiem.NPC_SAY` | Tàng Kiếm Sơn Trang bảy ải, ải nào cũng có cao thủ canh. Đội từ năm người, đủ năm hệ phái, ai cũng đủ cấp của mức 30, 40, 50 hay 60. Trang có tên Tàng Kiếm mà ai vào cũng thấy kiếm chĩa ra. |
| `YenVan.NPC_SAY` | Lên Trụy Long Sơn cùng Thiên Âm Giáo quyết chiến sinh tử! Phần sinh nhờ các vị, phần tử để bên kia lo. |
| `VanKiemTrung.SAY_HTQ` | Lối vào ải Vạn Kiếm Trũng. Tổ đội càng nhiều lưu phái thì thưởng càng tốt, cãi nhau cũng càng vui. |
| `BossSuMon.SAY_INTRO` | Các đại môn phái đang chọn cao thủ để truyền tuyệt học và thần binh, nhờ ta tiến cử. Ta tiến cử chính mình ba lần, họ bảo tìm người khác. Thiếu hiệp nghe thử không? |
| `BossSuMon.SAY_INFO` | Từ khi Bộ Phi Yên đoạt Sinh Thần Cương, giang hồ loạn hết cả lên. Các phái vội chiêu mộ anh hào, truyền võ công, chế thần khí, và khóa cửa kho kỹ hơn. |
| `BossSuMon.SAY_PRIZE` | Mỗi ngày lúc 10:00 và 22:00, các vị cao thủ ra đứng ngoài môn phái chờ người tới đánh. Báo danh ở chỗ ta trước. Thắng thì nhận túi bảo bối có mật tịch và vật phẩm sư môn, thua thì nhận lời khuyên. |
| `BossSuMon.WHY_LVL` | Tư chất không tệ, nhưng còn non quá. Đến cấp 75 quay lại, ta vẫn ngồi đây, ghế này ta mua rồi. |
| `BossSuMon.WHY_SKILL` | Võ học bổn môn chưa tinh thông đã đòi gặp cao thủ. Về luyện đi, múa trước gương cũng tính. |
| `MatTichNguon.SAY` | Thời trẻ lão phu đi khắp võ lâm gom mật tịch, gom đủ rồi mới nhớ mình không biết võ. Ngươi có lệnh bài, mảnh sách hay sách cũ thì đưa đây, lão đổi cho cuốn luyện được. |
| `ChanVoData.SAY` | Chân Quyển luyện tới cấp 99 là hết chỗ luyện, còn người luyện thì chưa hết tham. Mang Quán Thông Quyển tới đây, ta chỉ cho cách luyện thêm tám tầng nữa. |
| `TranPhai.SAY_INTRO` | Luyện thức mà ra được Mật tịch trấn phái, sư phụ ghen tị thật đấy. Để ta đóng lại thành quyển, thành hay không còn xem vận may và hồ dán. |
| `TranPhai.SAY_FULL` | Đủ 3 tập Thượng, Trung, Hạ thì ta đóng thành một quyển hoàn chỉnh. Thiếu tập nào thì đọc như chuyện mất trang cuối. |
| `ArenaText.NPC_LORE` | Ký tên làm chứng hòa ước Thiền Uyên, từ đó mặc áo hai màu cho khỏi ai bảo thiên vị. Tên "Bất Thiên" tự đặt để nhắc mình, thợ giặt thì nhắc chuyện khác. |
| `SmithPanel` | Từ +2 trở đi có thể hỏng, chỉ mất tiền và tinh thiết. Từ +12 hỏng là tụt một bậc. Búa của ta không có lỗi, ta hỏi nó rồi. |

## 4. Việc sư môn (`SectTasks`)

| Câu | Lời mới |
|---|---|
| Chưa nhập môn | Việc sư môn chỉ giao cho đệ tử đã nhập môn. Tới cấp 10 thì bái sư đi, người ngoài mà sai vặt thì ta phải trả công. |
| Mời nhận việc | Sư môn đang cần người. Nhận thì làm cho trọn, bỏ dở là chuỗi công của vòng tính lại từ đầu, còn ta tính lại lòng tin. |
| Hết việc hôm nay | Hôm nay làm hết việc của cả môn phái rồi, sư huynh sư đệ ngồi chơi cả lũ. Nghỉ đi, mai quay lại. |
| `TALK_REPLY` | Thư của quý phái, ta nhận rồi. Về thưa lại mọi việc vẫn như đã hẹn, và chữ chưởng môn vẫn khó đọc như cũ. |

| Phái | Hạ quái (`Kill`) | Thu vật (`Collect`) | Đưa thư (`Talk`) | Trả việc (`Done`) |
|---|---|---|---|---|
| Thiếu Lâm | Phương trượng tụng kinh mà {mob} ở {map} gõ mõ lệch nhịp. Ngươi xuống núi hàng phục {n} tên, nhẹ tay nhưng dứt khoát. | Tàng Kinh Các cần vật chứng ghi sổ công đức. Mang về {n} {item} lấy từ {mob} ở {map}, đừng mang cả con. | Thư của Giới Luật Viện gửi {npc} ở {map}. Đừng mở, lần trước có chú tiểu mở ra, giờ vẫn đang quét sân. | A di đà Phật. Sổ công đức ghi thêm một dòng, bữa tối thêm một miếng đậu phụ. |
| Võ Đang | Thế ở {map} đang nghiêng vì {mob}. Ngươi tới dẹp {n} tên cho cân, đừng dẹp quá tay kẻo nghiêng sang bên kia. | Lò đan Tử Tiêu Cung thiếu vị dẫn. Lấy {n} {item} từ {mob} ở {map} về, nhanh kẻo sư thúc bỏ tạm củ gừng. | Thư chưởng môn gửi {npc} ở {map}. Đi nhẹ, nói ít, và đừng dừng lại đánh Thái Cực giữa đường. | Việc xong mà tâm không động, khá lắm. Ta thì động rồi, vì đợi lâu quá. |
| Nga Mi | Dân {map} kêu khổ vì {mob}. Kiếm Nga Mi đã ra khỏi vỏ thì hạ đủ {n} tên, chứ rút ra cất vào mãi mòn vỏ. | Dược phòng Kim Đỉnh cần {n} {item}. {mob} ở {map} có sẵn, chúng không cho thì ngươi thuyết phục bằng kiếm. | Thư tay của sư thái gửi {npc} ở {map}. Giữ cho khô, sư thái viết lại lần nữa là cả núi phải nín thở. | Làm gọn, không ồn ào. Sư thái gật đầu một cái, năm nay mới gật hai lần. |
| Đường Môn | Đường gia bảo ra giá: {n} đầu {mob} ở {map}. Phi đao nhớ nhặt về, xưởng đang tính tiền từng cái. | Xưởng cơ quan cần vật liệu. Mang về {n} {item} từ {mob} ở {map}, đừng làm trầy, thợ xưởng khóc đấy. | Bản vẽ cơ quan gửi {npc} ở {map}. Ống thư có khóa, bẻ sai nấc là cháy. Lông mày ta mất vì thế. | Đủ số, đúng hẹn. Đường Môn không thiếu công ai một phân, chỉ thiếu ngón tay của vài thợ. |
| Ngũ Độc | Giáo chủ có cổ mới muốn thử. {mob} ở {map} hợp làm mồi, hạ {n} tên rồi về kể chúng ngã kiểu gì, giáo chủ thích nghe. | Vạc luyện độc đang đói, réo cả đêm. Kiếm {n} {item} từ {mob} ở {map}, tươi thì nó chịu im. | Lọ thuốc giải gửi {npc} ở {map}. Đừng ngửi, đừng lắc, đừng hỏi giải cho cái gì. | Vạc sôi rồi, nghe như nó khen ngươi. Mà nó khen ai thì người đó nên rửa tay. |
| Phái khác | Sư môn có lệnh: {mob} đang quấy {map}, ngươi tới hạ {n} tên. Sư huynh ngươi định đi, nhưng tự nhiên đau bụng. | Sư môn cần {n} {item}, lấy từ {mob} ở {map}. Để làm gì thì ta cũng chưa được nghe. | Thư của sư môn gửi {npc} ở {map}, đưa tận tay. Bồ câu nhà ta xin nghỉ phép rồi. | Việc đã xong, sư môn ghi công. Mực hơi nhạt, nhưng ghi thật. |

## 5. Nhiệm vụ (`QuestsJx2`)

Ô "Gặp, làm xong bước" ghi theo thứ tự các bước có lời.

| Id, tên | Lời giao (`Text`) | Lời trả (`Done`) | Gặp, làm xong bước (`Say`) |
|---|---|---|---|
| tt1 Thăm hỏi | Mới tới Tuyền Châu thì phải biết chỗ tiêu tiền. Lão tặng cuốn Giang Hồ Chỉ Nam, cứ theo đó mà chào các chủ tiệm trong thành. Chào thôi, khỏi mua cũng được. | Biết chỗ mua sắm rồi thì ra ngoài thành kiếm tiền được. Chút quà này cầm lấy, lão mua ở đúng mấy tiệm đó. | 1. Binh khí tiệm ta rèn kỹ, chém đậu hũ ngọt lắm. Lên cấp thì ghé xem món mới. / 2. Áo vải bền, mặc lâu không rách. Ta mặc cái này từ hồi còn tóc. / 3. Y phục nữ may kiểu Giang Nam, giang hồ ai cũng khen. Chồng họ thì khen nhỏ hơn. / 4. Nhẫn, dây chuyền, ngọc bội đủ cả. Đeo hết một lượt thì đi đường kêu như gánh hàng rong. / 5. Mất máu thì uống thuốc, đừng cố. Người cố nhất đang nằm phòng trong. / 6. Lặt vặt gì cũng có. Túi đầy thì mang đồ thừa tới đây, ta giả vờ chê rồi mua. |
| tt2 Cách chiến đấu | Muốn đi xa thì phải biết đánh. Hỏi chuyện Vệ binh, Võ sư, Thủ khố rồi ra Tây Tuyền Châu thử tay với thỏ hoang. Thỏ thôi, nhưng đừng khinh. | Ra tay được rồi đấy. Đám thỏ chắc đang họp nhau bàn về thiếu hiệp. | 1. Cổng tây là Tây Tuyền Châu, cổng bắc là Bắc Tuyền Châu. Ta đứng đây mười năm, chỉ biết hai đường đó. / 2. Thấy quái thì ra tay trước, máu xuống nửa thì uống thuốc. Bấm Space là tự đánh, tự nhặt đồ, ta mà có phím đó thì đỡ khổ. / 3. Đồ chưa dùng tới thì gửi ở rương của ta. Ta không mở ra xem đâu, chỉ lắc nghe thử. / 4. Thỏ hoang chạy tán loạn, có con quay lại lườm. Tay đã quen kiếm hơn một chút. / 5. Đã lên cấp 6, đủ sức đi xa hơn và chạy nhanh hơn. |
| tt3 Giao lưu | Đi giang hồ phải có bạn, ít nhất để có người khiêng về. Ghé tửu lâu và tiêu cục làm quen, nghe họ kể chuyện ngoài thành. | Đường bắc yên rồi, tửu lâu lại đông khách. Thiếu hiệp bắt đầu có tiếng tăm, chủ yếu là do ông chủ quán hay kể quá. | 1. Tin giang hồ đều qua tửu lâu, rượu vào là tin ra. Dạo này bọn lưu manh ở Bắc Tuyền Châu chặn đường khách tới quán ta. / 2. Tiêu cục cần người có gan, tiền công thì bàn sau. Dẹp được bọn lưu manh thì ta nhớ mặt thiếu hiệp. / 3. Bọn lưu manh bỏ chạy về phía rừng, rơi lại bảy chiếc dép. Đường bắc thông rồi. |
| tt4 Kiến thức môn phái | Bái sư như lấy vợ gả chồng, phải hỏi trước. Bách Hiểu Sinh biết hết chuyện thiên hạ, hỏi hắn rồi gặp Sứ giả môn phái. | Biết người biết ta rồi. Giờ chỉ còn luyện cho đủ sức, phần đó lão không biết hộ được. | 1. Có phái đánh gần, có phái đánh xa, có phái chữa thương cho hai phái kia. Tới cấp 10 thì gặp Sứ giả môn phái mà chọn. / 2. Tới cấp 10 quay lại, ta đưa tới phái mình chọn. Chọn kỹ nhé, đồng phục không đổi trả. / 3. Thỏ trắng ở Tây Tuyền Châu thưa hẳn, cà rốt năm nay chắc được mùa. / 4. Đã lên cấp 9. Thỏ gặp là chào trước. |
| tt5 Câu chuyện năm xưa | Năm xưa lão cũng từng cầm kiếm. Dẹp thỏ xám phá ruộng ở Tây Tuyền Châu, sói xám ở Bắc Tuyền Châu, rồi về nghe lão kể. Chuyện dài đấy, mang theo nước. | Năm ấy lão đi khắp giang hồ, giờ chỉ còn cái chân đau báo mưa rất chuẩn. Thiếu hiệp đủ sức rồi, đi tìm sư môn đi. | 1. Thỏ xám nhanh hơn thỏ trắng nhiều, đánh trúng được là đã khá. Nó cũng công nhận thế. / 2. Bắc Tuyền Châu yên ắng trở lại, chỉ còn tiếng gió và tiếng bụng đói. / 3. Đã lên cấp 10, đủ tuổi bái sư, đủ tuổi bị sư phụ mắng. |
| tt6 Chọn đường | Muốn đi xa phải có sư môn chống lưng. Luyện tới cấp 10 rồi gặp Sứ giả môn phái trong thành mà bái sư, chọn phái nào cơm ngon ấy. | Có sư môn thì bớt cô độc, thêm người sai vặt. Bộ đầu có truy nã, sứ giả môn phái có việc sư môn mỗi ngày, cứ thế mà luyện. | |
| tt7 Đưa thư | Lão có thư gửi Triệu Diên Niên ở Biện Kinh. Lão ấy mê bánh ngô Tuyền Châu, mua một cái ở Ngự Các mang theo, không có bánh là lão ấy giả vờ không quen. Xa phu chở thiếu hiệp đi. | Dã Tẩu vẫn khỏe chứ? Vẫn kể chuyện năm xưa à? Tội thiếu hiệp. Lão phu có mấy bức thư phải đưa đi gấp, giúp lão phu một tay. | 1. Bánh ngô Tuyền Châu! Lâu lắm mới được ăn lại. Thư à, để đó, lão phu ăn xong đã. |
| b1 Thư gửi Vương Nghiệp Vĩ | Vương Nghiệp Vĩ ở Tuyền Châu buôn ngọc, nghe nói gần đây gặp chuyện. Đưa thư này cho hắn, xem có giúp được gì. Hắn khóc thì cứ để hắn khóc, khóc xong sẽ trả công. | Thư của Triệu đại nhân? Đúng lúc lắm, ta đang rối như tơ vò, mà tơ thì ta cũng mất luôn rồi. | |
| b2 Thư gửi Khấu Chuẩn | Khấu Chuẩn đại nhân ở ngay Biện Kinh. Thư nói về gian tế phương bắc, đưa tận tay, đừng để ai thấy. Đi rón rén quá thì cả phố lại thấy, nên cứ đi bình thường. | Gian tế Liêu cài vào tận kinh thành rồi sao... Hèn gì ông bán bánh cứ hỏi ta kho lương ở đâu. Thiếu hiệp giúp ta một tay. | |
| v1 Ngọc bị trộm | Lô ngọc từ Đông Hải bị cướp ở Bắc Tuyền Châu. Bọn Thiết Giáp đập vỡ rồi giấu mảnh trong người, đi đứng kêu lạo xạo. Thu lại giúp ta 20 mảnh. | Ngọc vỡ mài lại vẫn bán được, gọi là ngọc cổ. Nhưng kẻ đứng sau vụ cướp thì vẫn nhởn nhơ. | 1. Đủ 20 mảnh ngọc vỡ, mảnh nào cũng còn dấu ấn của Vương gia và dấu răng của bọn cướp. |
| v2 Kẻ chủ mưu | Kẻ cầm đầu tên Diêu Lập Thành, hay lảng vảng quanh bãi Thiết Giáp phía bắc. Hạ hắn, lấy lại sổ sách. Hắn cướp rất tệ nhưng ghi sổ rất kỹ. | Sổ ghi rõ cả, kể cả tiền trà nước cho kẻ bán tin trong thành. Hạ Kiệt bên kia cũng đang khổ vì bọn này, ghé xem giúp. | 1. Diêu Lập Thành gục xuống, trong áo rơi ra cuốn sổ. Trang cuối ghi: "Mai nghỉ". |
| v3 Nỗi khổ của Hạ Kiệt | Lưu manh, côn đồ chặn đường hái thuốc của mẹ già ta. Dẹp giúp bọn chúng, tiện lấy ít lông Thanh Lang làm thuốc dẫn. Ta đã xin sói, sói bảo không. | Mẹ ta uống thuốc đã đỡ, vừa dậy đã mắng ta gầy. Ơn này Hạ Kiệt ghi nhớ. | 1. Bọn lưu manh ở Bắc Tuyền Châu chạy mất dép, dép thứ tám. / 2. Côn đồ Tây Tuyền Châu không dám chặn đường nữa, có đứa còn chỉ đường giúp. / 3. Đủ lông Thanh Lang làm thuốc dẫn. Có con sói đang rất lạnh. |
| v4 Bùa trấn trạch | Nhà Chung Phóng mấy đêm nay có chuyện lạ, ta phải vẽ bùa. Kiếm giúp lông lợn rừng làm bút; Linh Phù Chỉ và Chu Sa thì Ngự Các có bán. Bùa ta linh lắm, trừ hôm mưa. | Bùa vẽ xong rồi, đẹp tới mức ma cũng muốn xin. Nhưng ta e chuyện nhà Chung Phóng không phải do ma quỷ. | 1. Lông lợn rừng cứng, làm bút vẽ bùa là hợp, chải đầu thì không. / 2. Giấy tốt đấy, ta suýt lấy gói xôi. / 3. Chu sa đỏ tươi, bùa này linh lắm. Đừng dây ra áo, giặt không đi. |
| v5 Cứu Chung phu nhân | Vợ ta bị bắt cóc rồi! Kẻ bắt là Chương Vĩ Cương, trốn ở bãi côn đồ Tây Tuyền Châu. Xin thiếu hiệp cứu nàng, ta ba ngày nay tự nấu cơm, cháy cả ba. | Phu nhân về rồi! Đại ân này Chung gia khắc cốt ghi tâm, cái bếp cũng xin cảm tạ. | 1. Chương Vĩ Cương ngã gục. Chung phu nhân tự cởi nốt nút dây, bảo mắng hắn hai ngày mệt quá, rồi theo thiếu hiệp về thành. |
| k1 Bách Thảo Ông mất tích | Bách Thảo Ông hái thuốc ở Hạnh Hoa thôn ba ngày chưa về, ta e người Liêu nhúng tay. Dọn đường vào rừng, lấy tổ ong vàng dò dấu vết. Lấy tổ thôi, ong thì xin để lại. | Theo mùi tổ ong thì dấu chân dẫn vào bãi Thiết Giáp. Có kẻ lạ mặt giọng phương bắc ở đó, mua rau mà không biết trả giá. | 1. Heo rừng chặn lối mòn đã dẹp xong, con cuối đi rất miễn cưỡng. / 2. Đủ tổ ong, mùi mật dẫn về phía bắc làng, ong cũng theo về phía bắc làng. |
| k2 Người Liêu bí ẩn | Kẻ lạ mặt tên Tiêu Hàn, người Liêu, giam Bách Thảo Ông ở bãi Thiết Giáp làng Hạnh Hoa. Hạ hắn, cứu ông lão về, thuốc ho của ta còn nằm trong gùi ông ấy. | Trong người Tiêu Hàn có mật thư của Thiên Âm Giáo, ngoài đề chữ "Mật" to tướng. Bọn Liêu cài người vào tận Trung Nguyên rồi. | 1. Tiêu Hàn gục xuống, trong áo rơi ra một phong mật thư. Bách Thảo Ông được cởi trói, câu đầu tiên là hỏi cái gùi. |
| k3 Mật thư Thiên Âm | Mật thư này phải tới tay Triệu Diên Niên ngay. Đi một mình, đừng để ai biết. Ta cũng coi như chưa biết. | Thiên Âm Giáo muốn khuấy loạn Trung Nguyên. Lão phu phải báo gấp cho Trường Ca Môn, tới mức bỏ dở cả bánh ngô. | |
| k4 Thư khẩn tới Dương Châu | Hạ Hầu Cầm ở Dương Châu là người của Trường Ca Môn. Mang thư khẩn này tới, khẩn lắm, lão phu viết ngoáy tới mức tự đọc không ra. | Triệu đại nhân gửi thư khẩn? Ta đọc ra được nửa, nửa kia đoán. Nhưng Trường Ca Môn không giao việc cho người chưa thử qua. | |
| k5 Thử thách Trường Ca Môn | Hồ Ly ở Long Tuyền Thôn hay mê hoặc người qua đường, người của ta đi ba người thì về hai rưỡi. Thiếu hiệp diệt 20 con, ta sẽ tin. | Gan dạ, dứt khoát, về còn nguyên. Từ nay thiếu hiệp là người của Trường Ca Môn, thư từ các liên lạc ta giao qua thiếu hiệp. | 1. Long Tuyền Thôn yên ắng, không còn tiếng hồ ly kêu đêm. Mấy ông trong thôn có vẻ hơi tiếc. |
| k6 Hổ cốt cho Võ Đang | Tử Hạc Chân Nhân ở Võ Đang cần hổ cốt luyện thuốc cho đệ tử bị thương. Hổ ở chân núi Thiếu Lâm nhiều, lấy giúp 10 bộ. Hổ thì không tự nguyện đâu. | Hổ cốt đã gửi lên Võ Đang. Chân Nhân khen đủ xương, rồi nhắn: Thiên Âm Giáo có người ở Mộ Tuyết sơn trang. | 1. Đủ 10 bộ hổ cốt. Gùi nặng quá, giờ đến lượt lưng thiếu hiệp cần thuốc. |
| k7 Mộ Tuyết sơn trang | Mộ Tuyết sơn trang không tiếp người lạ, kiếm khách gác cổng giữ lệnh bài. Đoạt lấy lệnh bài, dọn bọn thương khách canh trong trang. Gõ cửa lịch sự ta thử rồi, sưng tay. | Có lệnh bài rồi, đường vào sơn trang đã mở. Gia đinh khai chủ nhân thường lui tới Thất Tinh động, còn khai luôn cả giờ ngủ trưa. | 1. Lấy được lệnh bài của Mộ Tuyết sơn trang, mặt sau khắc: "Mất không cấp lại". / 2. Bọn thương khách canh trang đã dọn xong, sạch hơn cả quét sân. |
| k8 Cửu Vĩ Ngân Hồ | Ở Thất Tinh động có ả Cửu Vĩ Ngân Hồ của Thiên Âm Giáo, chuyên dụ người vào động. Hạ ả, xem ả giấu gì. Chín cái đuôi thì giấu được nhiều lắm. | Cửu Vĩ Ngân Hồ chết rồi, nhưng thư của ả gửi Cửu Đầu Kim Phụng ở Mộ Tuyết sơn trang. Một bên chín đuôi, một bên chín đầu, hợp nhau thật. | 1. Cửu Vĩ Ngân Hồ ngã xuống, để lại một phong thư niêm sáp đỏ, thơm hơn mức cần thiết. |
| k9 Cửu Đầu Kim Phụng | Cửu Đầu Kim Phụng cầm đầu ở Mộ Tuyết sơn trang. Hạ hắn thì mạng lưới của Thiên Âm Giáo ở Giang Nam tan nát. Yên tâm, ta hỏi kỹ rồi, hắn chỉ có một cái đầu. | Thư trong người Kim Phụng gửi Thác Bạt Kỳ ở Kiếm Môn quan, Tây Hạ cũng nhúng tay. Bọn này viết thư nhiều hơn đánh nhau. Nghỉ ngơi, luyện thêm rồi lên đường. | 1. Cửu Đầu Kim Phụng gục ngã, kiểm lại đúng một đầu. Trong áo hắn có thư gửi Thác Bạt Kỳ ở Kiếm Môn quan. |

## 6. Cho agent code

Prompt chung ở [npc.md](npc.md) mục 3.9. Riêng phần chữ: thay đúng chỗ ghi ở cột đầu, giữ `{ }`, giữ số và điều kiện lấy từ dữ liệu. Lời rao cửa hàng để ở một tệp dữ liệu mới `Core/Data/NpcTalk.cs`. Test nào đang so nguyên câu cũ thì cập nhật theo.

## 7. Chưa chốt

- **Chuỗi Phạm Trọng Yêm** (`Core/Data/QuestsJx2PhamTrongYem.cs`, b3 và p1 tới p15, agent code dựng 28/12/2026; bảng việc ở [../nhiem-vu-jx2.md](../nhiem-vu-jx2.md) mục 7). Lời giao, lời trả, lời gặp lấy theo lời thoại của server JX2 bản Việt (`script/task/world/lizhi_成都`, `lizhi_江津村`), chỉ sửa chính tả và ghép câu cho gọn, nên chưa theo luật viết ở mục 1 (chưa đùa, có câu dài quá 180 ký tự). Chữ agent code tự viết để nối các việc mà server không có lời: lời giao của p6 ("Trần đà chủ ở Kiếm Các Thục đạo…"), p9 ("Thí chủ quay về gặp Gia Cát Kỳ đi"), p13 ("Thí chủ mang mảnh đồng về tìm Gia Cát Kỳ"), lời kể khi xong bước thu vật phẩm, hái hoa, hạ thủ lĩnh (ví dụ "Đủ 10 Thổ Lang cốt…", "Trần Phi Dương buông kiếm, máu thấm vạt áo"), lời Gia Cát Kỳ khi nhận Măng xào. Agent thiết kế viết lại cho khớp giọng, giữ nguyên việc cần làm.
- Tên và lời dẫn của Thiêu tửu, Măng xào (`ItemLooks`) là nguyên văn server ("Loại rượu bình dân, rất dễ mua.", "Nếu nấu kỹ, mùi vị sẽ rất ngon."); tranh là icon client ở ô 630, 631 (`jx2goods`). Cần lời dẫn vui theo `trang-bi.md` mục 5 nếu muốn đồng bộ với Bánh Ngô, Linh Phù Chỉ, Chu Sa.
