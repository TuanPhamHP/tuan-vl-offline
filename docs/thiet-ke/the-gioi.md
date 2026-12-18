# Thế giới Lạc Hà Kiếm Ký

Bản 1, chủ dự án chốt theo đề xuất ngày 15/12/2026 (mục 10). Những gì đã có trong game (6 map, quái, NPC Lạc Hà Trấn, 13 nhiệm vụ chương 1) giữ nguyên; tài liệu này giải thích chúng và nối chúng vào một thế giới chung. Chữ mới trong game phải khớp tài liệu này.

Đọc cùng: [vo-cong.md](vo-cong.md) (môn phái, nhánh, chiêu) và [kinh-te.md](kinh-te.md) (tiền tệ, cửa hàng).

Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: đường dẫn code theo `claude.unity.md`; chỗ nào ghi "đã làm", "đã có trong code" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port.

**Giang hồ chibi người (chốt 16/12/2026, thay bản muông thú 15/12).** Ở bản 3D, người chơi, NPC và quái hình người là người chibi khoảng 2,5 đầu, binh khí lơ lửng sát bàn tay phải. Người chơi chọn Nam hoặc Nữ, kiểu tóc, màu tóc. Quái dạng thú (heo, sói, gấu tuyết, hổ, rắn, nhện, bọ cạp, hồn ma) vẫn là thú. Thiết kế hình ở [giao-dien/nhan-vat.md](giao-dien/nhan-vat.md). Tên người, phái, cốt truyện giữ nguyên. Bản 2D vẫn vẽ người bằng khối ghép.

## 1. Giọng điệu

Kiếm hiệp là gốc, cyber là điểm xuyết. Người chơi phải thấy trước hết một giang hồ quen thuộc (núi, chùa, quán trọ, sông, kiếm), rồi mới nhận ra trong đó có ánh sáng lạ và những cỗ máy không nên có.

Bốn quy tắc khi viết và vẽ:

1. Mọi thứ mang màu cyber đều đến từ **linh thạch** và **linh quang** (mục 2). Không có điện lưới, súng, máy tính.
2. Gọi công nghệ bằng từ Hán Việt hoặc thuần Việt: linh mạch, truyền âm, cơ quan, trận pháp. Không đưa chữ tiếng Anh vào thoại. Tên nhánh đã chốt trong vo-cong.md (Nano Cổ, Phù Mã, Quá Tải...) giữ nguyên, coi như tên riêng.
3. Linh quang là màu nhấn, chiếm ít diện tích: đường viền, hoa văn, lưỡi kiếm, đèn. Nền vẫn là gỗ, vải, đá, sơn mài.
4. Thoại ngắn, giọng giang hồ, không giảng giải. Cái lạ của thế giới để người chơi tự nhìn ra.

## 2. Bối cảnh: Tinh Vẫn và linh thạch

Ba trăm năm trước, một ngôi sao rơi xuống vùng núi Tây Vực. Sử sách gọi đêm ấy là **Tinh Vẫn**. Chỗ sao rơi thành một hố sâu không đáy, nay gọi là **Tinh Khư**. Bụi sao theo gió bay khắp thiên hạ, theo sông trôi xuống đồng bằng. Có một con sông đỏ rực suốt bảy ngày như ráng chiều rơi xuống nước, người ta gọi nó là sông Lạc Hà. Thị trấn mọc lên bên bến sông ấy cũng mang tên Lạc Hà.

Bụi sao lắng xuống đất, lâu dần kết thành **linh thạch**: thứ đá trong như ngọc, giữ được chân khí và dẫn chân khí đi như nước chảy trong mương. Khi chân khí chạy qua, linh thạch phát ra **linh quang**, thứ ánh sáng lạnh, rõ màu, không khói. Ánh đèn neon trên biển hiệu ở các thành lớn, sợi sáng trên lưỡi kiếm của cao thủ, đàn cổ trùng phát sáng của Ngũ Độc, tất cả đều là linh quang.

Người học võ phát hiện rằng khắc linh thạch thành đường mảnh (gọi là **linh mạch**) lên vũ khí, áo giáp hay da thịt thì chân khí đi nhanh và xa hơn. Từ đó võ công thay đổi: kiếm khí bay xa hơn, ám khí tự tìm đường, trận pháp đứng được cả ngày. Thợ khéo dùng linh thạch làm cơ quan biết tự chạy, gọi chung là **Thiên Cơ thuật**.

Linh thạch có hai loại, khớp với tiền tệ trong game. **Linh thạch khóa** là loại vụn, đã ngấm chân khí của người dùng nên không bán lại được. **Linh thạch thường** là loại nguyên khối, đổi chác khắp thiên hạ.

Ở những sinh vật cực mạnh, chân khí dồn lâu năm có khi kết thành một khối tinh thể ngay trong cơ thể. Khi chúng chết, khối ấy rơi ra, gọi là **Lõi Luân Hồi**. Đây là vật liệu để trùng sinh (mục 5.3).

## 3. Dòng thời gian

| Thời điểm | Sự kiện |
|---|---|
| 300 năm trước | Tinh Vẫn. Sao rơi xuống Tây Vực thành Tinh Khư, sông Lạc Hà đỏ bảy ngày |
| 300 đến 240 năm trước | Linh thạch được tìm ra. Các phái bắt đầu khắc linh mạch lên binh khí |
| khoảng 200 năm trước | Đường Môn dựng Thiên Cơ thuật thành nghề. Lưu Quang Các dựng Truyền Âm Đài đầu tiên |
| 160 đến 140 năm trước | **Loạn Linh Thạch**: các phái tranh mỏ, giết nhau khắp nơi. Triều đình lập Thiết Vệ Quân để dẹp loạn |
| 140 năm trước | **Minh ước Linh Thạch**: tám phái ký ước, lập Võ Lâm Minh, chia mỏ, cấm độc chiếm. Minh Giáo không ký |
| 30 năm trước | Đệ tử Băng Cung là Tần Uyên trộm Hàn Phách thuật, bị trục xuất |
| 20 năm trước | Dịch Lục Ôn ở Nam Cương. Nga Mi xuống núi chữa bệnh, Ngũ Độc bị nghi là thủ phạm |
| Nay | Người quanh Lạc Hà mất tích. Bắt đầu chương 1 |

## 4. Địa lý

Sông Lạc Hà chảy từ Tây Vực về biển Đông, chia thiên hạ làm hai bờ. Lạc Hà Trấn nằm ở khúc giữa, nơi đường bộ bắc nam cắt đường sông, nên khách giang hồ phái nào cũng đi qua.

| Vùng | Hướng so với trấn | Ai ở đó | Map |
|---|---|---|---|
| Lạc Hà Trấn và rừng trúc, đèo, nghĩa địa quanh trấn | giữa | dân trấn, sơn tặc, thổ phỉ | Có: Lạc Hà Trấn, Thanh Trúc Lâm, Hắc Phong Lĩnh, Cổ Mộ Hoang |
| Hàn Băng Cốc | tây bắc | Băng Cung | Có |
| Rừng lá đỏ phía đông nam | đông nam | Huyết Liên Giáo | Có: Huyết Liên Đàn |
| Tung Sơn | bắc | Thiếu Lâm | Chưa |
| Võ Đang Sơn, thượng nguồn Lạc Hà | tây | Võ Đang | Chưa |
| Nga Mi Sơn | tây nam | Nga Mi | Chưa |
| Thục Trung, Đường Gia Bảo | tây nam | Đường Môn | Chưa |
| Nam Cương, Vạn Độc Cốc | nam | Ngũ Độc | Chưa |
| Đông Đô, kinh thành ven biển | đông | triều đình, Cái Bang, Lưu Quang Các | Chưa |
| Côn Lôn Sơn và Tinh Khư | viễn tây | Côn Lôn | Chưa |
| Sa mạc, Quang Minh Đỉnh | tây, sau Côn Lôn | Minh Giáo | Chưa |
| Bắc Ải | biên giới bắc | Thiết Vệ Quân | Chưa |

Đông Đô là nơi linh quang dày nhất: phố đêm sáng đèn neon, Truyền Âm Đài cao hơn tháp chùa. Đây là chỗ chất cyber đậm nhất của thế giới, còn núi và rừng thì gần như giang hồ cổ.

## 5. Thế lực ngoài môn phái

### 5.1 Võ Lâm Minh và Sứ giả Tịch Phong

Võ Lâm Minh ra đời từ Minh ước Linh Thạch, gồm tám phái: Thiếu Lâm, Võ Đang, Nga Mi, Đường Môn, Ngũ Độc, Cái Bang, Côn Lôn, Lưu Quang Các. Minh giữ luật chia mỏ, phân xử tranh chấp giữa các phái, và cử sứ giả đi các trấn tìm người có căn cốt cho các phái thành viên.

**Sứ giả Tịch Phong** là sứ giả của Minh ở Lạc Hà Trấn. Ông từng là đệ tử Côn Lôn, rời phái sau một trận ở Tinh Khư mà ông không bao giờ kể. Ông không thuộc phái nào nên giới thiệu phái nào cũng công bằng, và đó là lý do Minh tin ông. Gần đây ông ở lại trấn lâu hơn thường lệ vì chuyện người mất tích.

Minh Giáo không trong Minh, Thiết Vệ Quân là quân triều đình. Khi hai phái này mở ở đợt 3 và đợt 4, mỗi phái có một người tuyển riêng đến trấn thay vì đi qua Tịch Phong (đã chốt).

### 5.2 Lạc Hà Trấn

| NPC | Việc trong game | Lai lịch |
|---|---|---|
| Trưởng trấn Lâm Bá | Nhiệm vụ chính | Cựu lính Thiết Vệ Quân, về hưu làm trưởng trấn. Cẩn thận, không tin giang hồ nhưng cần họ |
| Sứ giả Tịch Phong | Bái sư nhập môn | Xem 5.1 |
| Thợ rèn Thiết Ngưu | Cường hóa, phân giải | Học Thiên Cơ thuật ba năm ở Đường Gia Bảo rồi bỏ về vì nhớ nhà. Cường hóa chính là khắc thêm linh mạch vào đồ |
| Dược sư Tố Vân | Bán thuốc | Tục gia đệ tử Nga Mi, từng theo sư phụ chữa dịch Lục Ôn |
| Thương nhân Chu Phúc | Bán đồ, sau này là Tạp Hóa Lạc Hà | Buôn hàng Đông Đô, biết giá mọi thứ, nói chuyện gì cũng quay về tiền |
| Bổ đầu Hàn Thiết | Truy nã | Bổ đầu của quan phủ, thiếu người nên treo thưởng cho giang hồ |
| Đạo nhân Huyền Cơ | Trùng sinh | Xem 5.3 |

### 5.3 Huyền Cơ Quán và Luân Hồi

Đạo nhân Huyền Cơ thuộc Huyền Cơ Quán, một đạo quán nhỏ chuyên nghiên cứu Lõi Luân Hồi. Dùng Lõi đúng cách, người ta đưa kinh mạch về trạng thái thời trẻ mà vẫn giữ được võ công đã luyện. Đó là trùng sinh trong game: về cấp 10, giữ võ công, có thêm tiềm năng.

Lõi chỉ kết ở sinh vật cực mạnh, nên trùng sinh vừa đắt vừa phải săn boss. Huyền Cơ là hình ảnh đối lập với Huyết Liên Giáo Chủ, kẻ muốn có Lõi bằng đường tắt (5.5).

### 5.4 Ba cửa hàng

Khớp với mục cửa hàng trong kinh-te.md:

- **Tạp Hóa Lạc Hà** (tiền thường): tiệm của Chu Phúc, bán đồ thường ngày.
- **Linh Phường** (linh thạch khóa): xưởng khắc linh mạch do Lưu Quang Các mở ở các trấn. Họ nhận linh thạch vụn của người chơi để đổi lấy đồ đã khắc sẵn.
- **Thiên Khố** (linh thạch thường): kho hàng hiếm không rõ chủ, mỗi ngày bày một ít món khác nhau, có cả mảnh Lõi Luân Hồi. Ai đứng sau Thiên Khố là một bí ẩn để dành cho cốt truyện sau.

### 5.5 Băng Cung và Huyết Liên Giáo

**Băng Cung** ở Hàn Băng Cốc, sống khép kín, giỏi **Hàn Phách thuật**: dùng hàn khí và linh thạch giữ thân thể người chết không mục, vốn để giữ di hài tổ sư. Cung chủ hiện nay là **Bạch Sương**.

**Huyết Liên Giáo** do **Tần Uyên** lập. Ba mươi năm trước, Tần Uyên là đệ tử Băng Cung, trộm Hàn Phách thuật rồi bị trục xuất. Hắn tin rằng có thể làm ra Lõi Luân Hồi mà không cần săn quái mạnh, bằng cách rút chân khí của nhiều người sống dồn vào một viên linh thạch nhuộm máu, gọi là **huyết liên thạch**. Cánh sen đỏ trong miệng cương thi ở Cổ Mộ Hoang chính là mảnh huyết liên thạch, dùng để điều khiển xác. Người dân Lạc Hà bị bắt là nguyên liệu.

Sơn tặc ở Thanh Trúc Lâm và thổ phỉ ở Hắc Phong Lĩnh chỉ là kẻ làm thuê cho Huyết Liên, không biết mình đang chở người đi đâu.

## 6. Mười môn phái

Mỗi phái gồm: sơn môn, tôn chỉ, người đứng đầu, chất cyber riêng, nhánh (theo vo-cong.md), giới hạn nhận đệ tử, và một câu Sứ giả dùng để giới thiệu. Câu giới thiệu của năm phái đang có đã nằm trên bảng bái sư trong game (`pitch` trong `Assets/Game/Core/Data/Skills.cs`). Từ 15/12/2026 nhân vật chọn loài thay cho giới tính, nên phái nào cũng nhận mọi loài; các dòng Nhận dưới đây chỉ còn ghi điều kiện khác.

### Thiếu Lâm

Làm lại ngày 18/12/2026 theo mô tả của chủ dự án; chi tiết nhánh và chiêu ở [mon-phai/thieu-lam.md](mon-phai/thieu-lam.md).

- **Sơn môn:** Thiếu Lâm Tự trên Tung Sơn, phía bắc. Đạt Ma Sư Tổ khai sáng.
- **Tôn chỉ:** "Dùng võ cảm hóa, từ bi phổ độ." Lấy thủ làm công, khống chế đối phương thay vì tận diệt.
- **Đứng đầu:** Phương trượng Huệ Quang.
- **Danh tiếng:** được xưng là thiên hạ đệ nhất môn phái, trụ cột của chính phái.
- **Chất cyber:** tràng hạt linh thạch tụ Phật quang. Trong chùa có Đồng Nhân Trận, những pho tượng đồng chạy bằng linh thạch để luyện đệ tử.
- **Nhánh:** Tục Gia (đao, côn; đỡ đòn, gom quái), Thiền Tông (thiền trượng; Phật quang tầm xa, khống chế), Võ Tông (bao tay; quyền nhanh tích Tụ Khí rồi xả).
- **Nhận:** nam và nữ. Đệ tử chia hai dòng: xuất gia tu trong chùa, tục gia hành tẩu giang hồ.
- **Sứ giả nói:** "Thiếu Lâm dạy người ta đứng vững trước. Ai muốn che cho người khác thì lên Tung Sơn."

### Võ Đang

- **Sơn môn:** Võ Đang Sơn ở thượng nguồn Lạc Hà, gần trấn nhất.
- **Tôn chỉ:** "Nhu thắng cương, tĩnh chế động." Đệ tử sống thanh đạm, hành hiệp trượng nghĩa; nhập môn không bắt buộc xuất gia.
- **Đứng đầu:** Chưởng môn Thanh Hư chân nhân. Tổ sư Trương Tam Phong; phái thờ Huyền Thiên Thượng Đế. Giang hồ nói "Bắc tôn Thiếu Lâm, Nam sùng Võ Đang".
- **Chất cyber:** Võ Đang coi phù chú là một thứ ngôn ngữ. Đạo sĩ viết bùa bằng linh quang lên không trung, từng nét là một lệnh cho chân khí, gọi là Phù Mã. Kiếm khí đổi hệ ngũ hành theo bùa đã viết.
- **Nhánh** (làm lại 18/12/2026, chi tiết ở [mon-phai/vo-dang.md](mon-phai/vo-dang.md)): Đạo Gia (kiếm; vai Ẩn; kiếm khí đủ năm hệ, khống chế, khiên nội lực), Tục Gia (bút; vai Hiệp; ẩn thân, ra sau lưng, liên kích). Sư phụ nhánh là đạo trưởng Du Chấn Sinh (Đạo Gia) và đạo trưởng Đại Kiếm Châu (Tục Gia).
- **Nhận:** nam và nữ.
- **Sứ giả nói:** "Võ Đang không vội. Ai chịu ngồi yên học một nét bùa mười ngày thì sau này một nét đánh bằng mười người."

### Nga Mi

- **Sơn môn:** Nga Mi Sơn, tây nam, quanh năm mây phủ.
- **Tôn chỉ:** "Cứu một người là cứu một đời." Võ công mềm bên ngoài, cứng bên trong; trong phái nhiều người giỏi y thuật và cầm luật.
- **Đứng đầu:** Tĩnh Nguyệt sư thái. Phái do một nữ nhân sáng lập, về sau tổ sư quy y cửa Phật; chưởng môn thường là ni cô.
- **Chất cyber:** đàn có dây bằng linh thạch kéo sợi, tiếng đàn mang chân khí đi chữa thương hoặc làm loạn tâm trí. Kiếm Phật Gia có linh mạch hồng.
- **Nhánh** (làm lại 18/12/2026, chi tiết ở [mon-phai/nga-mi.md](mon-phai/nga-mi.md)): Phật Gia (kiếm; vai Ẩn; hồi máu, tăng sức, hồi sinh), Tục Gia (đàn; vai Hiệp; tấu khúc làm suy yếu diện rộng). Sư phụ nhánh là Tuệ Tâm sư thái (Phật Gia) và Huệ Âm sư thái (Tục Gia).
- **Nhận:** nam và nữ, tục gia và xuất gia.
- **Sứ giả nói:** "Hai mươi năm trước Nam Cương có dịch, người xuống núi đầu tiên là Nga Mi. Họ cứu người trước, hỏi chuyện sau."

### Đường Môn

- **Sơn môn:** Đường Gia Bảo ở Thục Trung, tây nam.
- **Tôn chỉ:** "Một mũi châm, một lời hứa." Đường Môn nhận việc thì làm đến cùng.
- **Đứng đầu:** Môn chủ Đường Khiêm.
- **Chất cyber:** chủ của Thiên Cơ thuật. Châm từ trường tự tìm mục tiêu, bẫy cơ quan, tháp nỏ tự bắn. Nhánh Hư Ảnh dùng linh quang dựng ảo ảnh của chính mình để đánh lạc hướng.
- **Nhánh:** Từ Châm (bắn xa, bẫy, tháp cơ quan), Hư Ảnh (song chủy, ẩn thân, áp sát).
- **Nhận:** mọi loài. Người ngoài họ Đường vào được, nhưng chỉ người họ Đường được học tầng sâu nhất của Thiên Cơ thuật. Đây là móc cho cốt truyện phái sau này.
- **Sứ giả nói:** "Đường Môn bán cơ quan cho cả triều đình. Họ không thích người, chỉ thích việc được làm cho đúng."

### Ngũ Độc

- **Sơn môn:** Vạn Độc Cốc ở Nam Cương.
- **Tôn chỉ:** "Độc không ác, người dùng mới ác."
- **Đứng đầu:** Giáo chủ Diệp Lam.
- **Chất cyber:** nuôi cổ trùng bằng linh thạch, nhỏ như bụi, bay thành đàn phát ánh xanh lục. Một con không làm gì được, nghìn con thì ăn mòn cả giáp sắt.
- **Nhánh:** Nano Cổ (nuôi đàn cổ nhiều bậc), Huyết Mạch (song đao, nguyền rủa, hút máu).
- **Nhận:** mọi loài.
- **Quá khứ:** dịch Lục Ôn hai mươi năm trước bắt đầu từ một ổ cổ bị trộm khỏi Vạn Độc Cốc. Ngũ Độc bị cả giang hồ nghi, đến nay vẫn chưa ai tìm ra kẻ trộm.
- **Sứ giả nói:** "Người ta sợ Ngũ Độc, nhưng chưa từng thấy Ngũ Độc thất hứa. Vào đó rồi thì đừng sợ côn trùng."

### Cái Bang (đợt 1c)

- **Sơn môn:** không có núi. Tổng đà nằm dưới gầm cầu lớn nhất Đông Đô.
- **Tôn chỉ:** "Thiên hạ ăn mày là một nhà." Có cơm cùng ăn, tuyệt đối không giấu riêng; nghĩa khí đặt lên hàng đầu. Được gọi là thiên hạ đệ nhất bang; hai tuyệt kỹ trấn bang là Giáng Long Thập Bát Chưởng và Đả Cẩu Bổng Pháp.
- **Đứng đầu:** Bang chủ Thạch Lão Cửu.
- **Chất cyber:** sống nhờ ánh sáng của người giàu. Đệ tử câu trộm linh mạch từ đèn phố Đông Đô, cuốn dây linh thạch quanh côn đánh xẹt tia lửa. Tai mắt khắp mọi con phố.
- **Nhánh** (làm lại 18/12/2026, chi tiết ở [mon-phai/cai-bang.md](mon-phai/cai-bang.md)): Tịnh Y (hộ uyển; vai Sĩ; quyền chưởng, choáng, khóa, say), Ô Y (côn; vai Hiệp; phá giáp, cướp chiêu, cướp đồ). Sư phụ nhánh là Mã Tịnh Sinh, Hộ Côn trưởng lão (Tịnh Y) và Tống Nguyên An, Trì Bát trưởng lão (Ô Y). Đệ tử ngủ được ở bất cứ đâu.
- **Nhận:** nam và nữ.
- **Sứ giả nói:** "Muốn biết chuyện gì xảy ra ở Đông Đô hôm qua, hỏi Cái Bang. Muốn biết chuyện ngày mai, cũng hỏi Cái Bang."

### Côn Lôn (đợt 3)

- **Sơn môn:** Côn Lôn Sơn ở viễn tây, ngay bờ Tinh Khư.
- **Tôn chỉ:** "Giữ cửa trời."
- **Đứng đầu:** Chưởng môn Cố Thiên Hành.
- **Chất cyber:** sống cạnh mỏ linh thạch thô lớn nhất thiên hạ. Kiếm dẫn sét từ đá thô, bùa phong ấn những con thú biến dị bò lên từ Tinh Khư.
- **Nhánh:** Lôi Điện (gọi sét đánh lan), Phong Tỏa (phong ấn, sát thương tầm trung).
- **Nhận:** mọi loài.
- **Sứ giả nói (Tịch Phong là cựu đệ tử nên nói ít):** "Côn Lôn lạnh lắm. Ai lên đó cũng phải học cách nhìn xuống hố mà không bước vào."

### Minh Giáo (đợt 3)

- **Sơn môn:** Quang Minh Đỉnh giữa sa mạc phía tây.
- **Tôn chỉ:** "Đốt mình soi đường cho người."
- **Đứng đầu:** Giáo chủ Phương Diễm.
- **Chất cyber:** thờ Minh Hỏa, ngọn lửa cháy suốt ba trăm năm từ một mảnh thiên thạch. Đệ tử dẫn lửa vào đao, dựng trận pháp bằng linh quang, và biết đốt chính chân khí của mình khi sắp chết để đánh đòn cuối.
- **Nhánh:** Viêm Nhận (đao lửa), Ma Trận (trận pháp diện rộng), Quá Tải (càng ít máu càng mạnh).
- **Nhận:** mọi loài.
- **Vì sao bị gọi là tà:** Minh Giáo nhận cả người có tội, từng dẫn dân nghèo nổi dậy chống thuế linh thạch, và không ký Minh ước. Chính phái nghi họ, triều đình truy họ.
- **Người tuyển:** sứ giả riêng của Minh Giáo, không qua Tịch Phong.

### Thiết Vệ Quân (đợt 4)

- **Sơn môn:** Bắc Ải, thành biên giới phía bắc.
- **Tôn chỉ:** "Thành còn, người còn."
- **Đứng đầu:** Đại tướng Mạnh Kiên Thành.
- **Chất cyber:** giáp cơ quan mua của Đường Môn, thương xung kích có linh thạch đẩy, cung ngắm bằng linh quang. Kỷ luật quân ngũ thay cho giới luật môn phái.
- **Nhánh:** Xung Kích (trường thương, chịu đòn), Thiện Xạ (cung, bắn tỉa).
- **Nhận:** mọi loài. Vào phái là nhập ngũ.
- **Người tuyển:** một quân quan đến trấn chiêu mộ, không qua Tịch Phong.

### Lưu Quang Các (đợt 4)

- **Sơn môn:** lầu các nhiều tầng ở cảng Lưu Quang, cửa biển phía đông.
- **Tôn chỉ:** "Tin tức như nước sông, ai cũng phải uống."
- **Đứng đầu:** Các chủ Liễu Như Âm.
- **Chất cyber:** giữ mạng Truyền Âm Đài, những tháp linh thạch cộng hưởng chuyển lời đi khắp thiên hạ trong một đêm. Là nhạc sư, ca kỹ, và người buôn tin. Quạt phát sóng nhiễu làm rối chân khí đối thủ, sáo gọi chim ảo ảnh.
- **Nhánh:** Nhiễu Sóng (quạt, tăng sức đồng đội, khóa chiêu địch), Linh Điểu (sáo, chim ảo ảnh cùng đánh).
- **Nhận:** mọi loài.
- **Sứ giả nói:** "Lưu Quang Các bán tin cho mọi người, kể cả kẻ thù của mình. Vì thế ai cũng cần họ còn sống."

## 7. Quan hệ giang hồ

Danh tiếng chia ba phe. Đây chỉ là cách giang hồ nhìn nhau, không phải chuyện tốt xấu: phái nào người chơi cũng vào được và đều là phe chính diện của cốt truyện.

- **Chính phái:** Thiếu Lâm, Võ Đang, Nga Mi, Cái Bang, Côn Lôn.
- **Trung lập:** Đường Môn, Lưu Quang Các, Thiết Vệ Quân (người của triều đình).
- **Bị gọi là tà phái:** Ngũ Độc, Minh Giáo.

| Phái | Thân với | Kỵ với | Vì sao |
|---|---|---|---|
| Thiếu Lâm | Võ Đang, Cái Bang | Minh Giáo | Ba trụ cột của Minh. Coi Minh Giáo là mầm loạn |
| Võ Đang | Thiếu Lâm, Lưu Quang Các | Minh Giáo | Thân Lưu Quang Các vì cùng nghiên cứu linh quang (bùa và sóng) |
| Nga Mi | Võ Đang, Côn Lôn | Ngũ Độc | Nga Mi chữa dịch Lục Ôn, đến giờ vẫn tin Ngũ Độc có lỗi |
| Đường Môn | Thiết Vệ Quân | Ngũ Độc | Bán cơ quan cho quân đội. Với Ngũ Độc là kình địch truyền đời ở tây nam, tranh nhau nghề độc và nghề ám khí |
| Ngũ Độc | Minh Giáo | Nga Mi, Đường Môn | Cùng bị gọi là tà nên dựa vào nhau |
| Cái Bang | Thiếu Lâm, Minh Giáo | Lưu Quang Các | Thân Minh Giáo vì cùng đứng về phía người nghèo. Tranh với Lưu Quang Các xem ai nắm tin tức thiên hạ |
| Côn Lôn | Nga Mi | Minh Giáo | Minh Giáo muốn lấy lửa từ Tinh Khư, Côn Lôn giữ cửa |
| Minh Giáo | Cái Bang, Ngũ Độc | Côn Lôn, Thiết Vệ Quân, Thiếu Lâm | Bị triều đình truy, bị chính phái nghi |
| Thiết Vệ Quân | Đường Môn | Minh Giáo | Coi Minh Giáo là giặc |
| Lưu Quang Các | Võ Đang | Cái Bang | Buôn tin, không đứng hẳn về ai |

Chung một kẻ thù: cả mười phái đều chống Huyết Liên Giáo. Băng Cung đứng ngoài mọi phe, nhưng sau chương 1 thì nợ người chơi một ân.

Những móc dùng được cho gameplay sau này, chưa làm:

- Danh vọng với từng phái: làm việc cho phái thân thì tăng, cho phái kỵ thì giảm.
- Nhiệm vụ phái ở cấp 20, gắn với lúc chọn nhánh, kể chuyện riêng của phái (ví dụ ai trộm ổ cổ gây dịch Lục Ôn).
- Sự kiện tranh mỏ linh thạch giữa các phái, chạy theo ngày GMT+7 như các bộ đếm hằng ngày.

## 8. Cốt truyện

### Chương 1 (đã có, cấp 1 đến 60)

Heo rừng bị thứ gì đó xua ra khỏi Thanh Trúc Lâm (q1). Trong rừng có sơn tặc bắt người, trên người chúng khắc bông sen máu (q2). Trại chủ Độc Nhãn khai người bị đưa qua Hắc Phong Lĩnh, giao cho bọn áo đỏ (q3). Người chơi đủ lớn để rời trấn, Tịch Phong giới thiệu sư môn (q3b). Qua đèo, sói bị cho uống thuốc, thổ phỉ áp tải người, Huyết Nha Lang Vương canh lối (q4 đến q6). Cổ Mộ Hoang đầy cương thi ngậm cánh sen đỏ, Thi Vương là vật thí nghiệm dùng bí thuật Băng Cung (q7, q8). Băng Cung đóng cửa vì chính họ cũng mất người, Cung chủ Bạch Sương nhận ra Tần Uyên (q9, q10). Người chơi phá Huyết Liên Đàn, cứu người, hạ Tần Uyên ở đài sen (q11, q12).

Lore thêm vào chương 1 mà không đổi nhiệm vụ (đã đưa vào game): lời kết của q12 nhắc rằng trong đài sen không có viên huyết liên thạch nào thành Lõi. Tần Uyên đã thất bại, nhưng sổ ghi chép của hắn bị xé mất mấy trang. Đây là mồi cho hướng B ở chương 2.

### Chương 2 (đợt 2, cấp 60 đến 125)

Ba hướng. Đã chốt hướng A làm mạch chính và lấy B làm cú lật giữa chương; C để dành làm sự kiện ngắn:

- **A. Tinh Khư thức tỉnh (mạch chính).** Tinh Khư rung lên, thú biến dị tràn khỏi Côn Lôn, linh thạch ở nhiều nơi tự phát sáng. Người chơi đi từ Đông Đô về viễn tây. Boss cấp 100 trở lên là những sinh vật đã kết Lõi tự nhiên, khớp với việc Lõi Luân Hồi chỉ rơi từ boss mạnh.
- **B. Kẻ đứng sau Huyết Liên.** Những trang sổ bị xé dẫn tới một đại quan ở Đông Đô, người đã cấp tiền cho Tần Uyên vì muốn sống mãi. Kéo Thiết Vệ Quân và triều đình vào truyện.
- **C. Truyền Âm Đài bị chiếm.** Tin giả lan khắp giang hồ, các phái nghi nhau. Hợp làm sự kiện ngắn hơn là cả một chương.

Map cho hướng A cộng B, mỗi map rộng gấp đôi map hiện nay:

| Cấp | Map | Ghi chú |
|---|---|---|
| 60 đến 72 | Ngoại thành Đông Đô | Phố đêm đèn neon, Cái Bang, manh mối về đại quan |
| 70 đến 82 | Thục Đạo cơ quan | Hẻm núi đầy cơ quan Đường Môn bị ai đó chiếm |
| 80 đến 92 | Nam Cương chướng khí | Rừng độc, cổ trùng phát điên vì linh thạch rung |
| 90 đến 104 | Bắc Ải tuyết nguyên | Thiết Vệ Quân giữ thành trước thú biến dị |
| 100 đến 114 | Sa mạc Minh Hỏa | Minh Giáo, boss đầu tiên rơi Lõi |
| 110 đến 125 | Bờ Tinh Khư | Côn Lôn, boss cuối chương |

## 9. Định hướng hình ảnh nhân vật

Chốt 16/12/2026: người chơi, NPC và quái hình người là **người chibi** (thay bản muông thú chốt 15/12/2026). Hình dáng, mặt, tóc, áo, NPC, quái: [giao-dien/nhan-vat.md](giao-dien/nhan-vat.md). Bản Unity vẽ người chibi bằng tranh tách lớp uốn theo xương 2D ([nhan-vat-25d.md](nhan-vat-25d.md)). Bản web cũ còn renderer 3D điêu khắc SDF và renderer 2D khối ghép theo phái (`?2d`); cả hai không port, model người dựng bằng AI ở `assets/nguoi/` của repo web cũng không dùng.

### 9.1 Dáng chibi người

1. **Chibi 2,5 đầu.** Đầu chiếm khoảng 40% chiều cao; cả người cao khoảng 1,25 m trong game, bằng con thú cũ, nên tỉ lệ cảnh không đổi.
2. **Mặt đáng yêu.** Mắt to, lòng nâu, hai đốm sáng; má hồng; miệng cười nhỏ. Không vẽ mặt dữ, kể cả phản diện: cái ác nằm ở màu áo và đồ.
3. **Nam hoặc Nữ.** Cùng khung xương, khác tỉ lệ (nam vai rộng hơn, nữ eo thon hơn), mặc chung bộ áo. Phái nào cũng nhận cả hai.
4. **Đọc được từ xa.** Ở mức thu phóng mặc định nhân vật cao khoảng 25 đến 30 điểm ảnh; nhận ra bằng khối tóc, màu áo, binh khí (9.4) và màu linh quang (9.3), không bằng nét mặt.

### 9.1a Muông thú (cất lại)

Bộ Chibi Species v1 (cáo, mèo, gấu trúc, thỏ, hổ) không còn dùng cho nhân vật. Nó là hình 3D dựng bằng code ở `src/gfx/chibi.ts` của bản web cũ, không port sang Unity; linh thú, thú cưỡi sau này nếu dùng muông thú thì vẽ lại thành tranh 2,5D.

### 9.2 Áo theo trang bị

Áo đi theo đồ đang mặc, không theo phái: mặc cùng bậc áo thì trông giống nhau. Bậc áo tính theo cấp món áo: chưa mặc là bậc 0, cấp 1 đến 15 là bậc 1, mỗi 15 cấp lên một bậc, từ cấp 61 là bậc 5. Bậc áo này là `gearTier` (bậc hình dáng), khác bậc tiến trình trang bị `equipmentTier` có 15 bậc ([trang-bi.md](trang-bi.md) mục 3.3); có thêm bậc hình dáng cho cấp 61 tới 125 hay không còn chờ chốt (trang-bi.md 11.19). Tranh và tên đồ lớp nền dùng bậc riêng (`lookTier`, 7 bậc mỗi bậc 10 cấp), không đổi bậc áo. Áo mặc theo từng lớp, bậc sau giữ các lớp của bậc trước; hình cụ thể trên người chibi ở [giao-dien/nhan-vat.md](giao-dien/nhan-vat.md) mục 4:

| Bậc | Tên | Lớp chính (bản muông thú cũ) |
|---|---|---|
| 0 | Áo vải thô | khăn quàng cổ, đuôi khăn rủ trước ngực |
| 1 | Áo vải nhuộm chàm | thêm áo khoác phủ lưng, viền màu ở mép |
| 2 | Áo chẽn da | thêm đai quấn bụng và tấm yên da giữa lưng |
| 3 | Áo lụa giang hồ | thêm hai miếng giáp vai ở chân trước |
| 4 | Giáp vảy | thêm giáp vảy giữa lưng và ống giáp chân trước |
| 5 | Giáp Thiên Cơ | giáp đổi sang ánh vàng |

Giày cho xà cạp quấn ống chân. Ngọc bội đeo dưới khăn quàng. NPC mặc áo dài (quan, đạo sĩ) có vạt dài tới mắt cá.

Ba lớp vật liệu: da và tóc là nền; vải và da của áo là màu chính; kim loại, gỗ, sơn mài là chi tiết nhỏ; linh mạch là đường sáng mảnh nằm trên cùng.

### 9.3 Linh quang là phần thưởng

Tân Thủ không có linh mạch. Bái sư xong, một vòng linh mạch màu phái sáng lên quanh khăn quàng (đã có trong game). Lên tầng chiêu và trùng sinh thì linh mạch sáng thêm và chạy dần xuống sống lưng tới chóp đuôi (làm cùng đợt 1b). Người chơi nhìn nhân vật của mình là thấy mình đã đi bao xa.

### 9.4 Binh khí bay

Nhân vật không nắm chặt binh khí: binh khí lơ lửng sát lòng bàn tay phải, cách vài phân, nhấp nhô theo nhịp thở, xoay theo cử động của tay (chốt 16/12/2026). Ra đòn thì tay vung, binh khí bay theo hướng vung rồi về lại tay. Binh khí to dần theo bậc đồ, sáng dần theo phẩm chất; đường linh quang trên lưỡi mang màu phái. Trong các mục dưới, chữ "thú", "con thú" của bản cũ đọc là nhân vật, "vai" đọc là bàn tay phải.

Ba quy tắc chung:

1. Mỗi nhân vật chỉ một binh khí bay. Song chủy và song đao tính là một cặp, mỗi tay một chiếc.
2. Lúc nghỉ, binh khí không che mặt: ở cạnh tay phải, thấp hơn cằm. Chỉ khi ra đòn mới bay ra trước mặt.
3. Động tác của binh khí ăn khớp với tay: vung tay thì binh khí bổ theo, bắt ấn thì binh khí vọt lên rồi phóng đi, xoay người thì binh khí xoay theo.

**Đang có trong game bản web** (renderer 3D, chưa port; bản Unity vẽ binh khí bay bằng tranh theo cùng mô tả). Binh khí bay của người chơi theo loại vũ khí của món đang cầm (`WEAPON_TYPES[...].look` trong `Assets/Game/Core/Data/Equipment.cs`, đọc ở `LookOf`); chưa cầm gì, hoặc loại chưa có hình, thì dùng vũ khí của phái. Đoản côn, côn, kiếm, phất trần, cổ đao, đao (từ 16/12/2026, mặt lưỡi quay ra trước) và đao, rìu, búa của quái đều bay cạnh vai. Đánh thường thì vọt lên rồi bổ xuống phía trước, tung chiêu thì vọt cao rồi phóng thẳng tới. Nỏ cũng nằm cạnh vai, nhưng khi bắn thì xoay mũi chĩa thẳng về trước chứ không bổ xuống. Cung (từ 16/12/2026, cả của Phỉ cung thủ) dựng dọc cạnh vai, lưng cung quay ra ngoài để không che mặt. Còn thiếu: trảo của cương thi đang bay như một vũ khí thường thay vì gắn vào chân; Ổ Cổ và Châm Từ Trường chưa có hình. Showcase (`?showcase`) của bản web chọn binh khí theo loại vũ khí; bản Unity chưa có trang soi tương đương.

**Thiết kế cho các nhánh mới** (đợt 1c trở đi, vũ khí theo mục 1 của vo-cong.md):

| Vũ khí | Nhánh | Lúc nghỉ | Lúc ra đòn |
|---|---|---|---|
| Đao, côn | Tục Gia | dựng dọc cạnh vai | quét ngang hoặc bổ xuống theo cú vồ |
| Thiền trượng | Thiền Tông | dựng dọc cạnh vai, vòng đồng trên đầu trượng khẽ rung | cắm xuống đất trước mặt, sóng Phật quang tỏa ra từ chỗ cắm |
| Bao tay, hộ uyển | Võ Tông, Tịnh Y (Cái Bang) | không bay: bọc hai bàn chân trước như bao móng sắt | thú tự vồ, cào liên hoàn bằng hai chân trước |
| Trảo | Quá Tải | không bay: móng linh quang mọc dài ở hai chân trước | như găng, nhưng móng sáng dần khi máu càng ít |
| Kiếm | Đạo Gia, Phật Gia (Nga Mi), Côn Lôn | chếch sau vai, mũi lên | chém tới; kiếm khí phóng ra từ mũi; hộ thân thì kiếm xoay vòng quanh người |
| Bút | Tục Gia (Võ Đang) | cạnh vai, ngòi bút sáng | bay ra trước mặt vẽ nét bùa linh quang trong không trung, rồi bùa bay tới mục tiêu |
| Đàn | Tục Gia (Nga Mi) | nằm ngang trên lưng như một tấm yên | dây tự rung, sóng âm tỏa thành vòng; hồi máu thì đàn bay lên trên đầu |
| Phất trần | Nga Mi bản cũ (không còn nhánh nào dùng) | cạnh vai | quất tới, sợi phất trần tỏa sáng |
| Châm Từ Trường | Từ Châm | các kim châm lơ lửng thành vòng quanh thân, giữ bằng từ trường | kim châm phóng tới mục tiêu và để lại vệt điện từ; cách dựng tháp cơ quan làm ở đợt 1c |
| Song chủy | Hư Ảnh | một cặp bay hai bên sườn | cùng lao tới cắt chéo; ẩn thân thì mờ đi cùng nhân vật |
| Song đao | Huyết Mạch | một cặp bay hai bên sườn, lưỡi đỏ | xoay cắt quanh mục tiêu, vệt máu sáng theo lưỡi |
| Ổ Cổ | Nano Cổ | pháp cụ chứa cổ trùng, không cầm như binh khí: ổ cổ phát sáng hoặc một bầy đốm xanh lục bay quanh như đom đóm | bầy tách ra lao vào mục tiêu; bậc cổ cao thì bầy đông và sáng hơn |
| Côn quấn linh thạch | Ô Y (Cái Bang) | như côn, quấn dây linh thạch | đập xuống, chớp điện vàng lan ra |
| Đao và bùa | Phong Tỏa | đao cạnh vai, vài lá bùa giấy bay vòng quanh | bùa dán lên mục tiêu, đao chém theo |
| Trường đao | Viêm Nhận | nằm ngang dọc thân, lưỡi bốc lửa | lao tới trước nhân vật khi càn lướt |
| Pháp khí | Ma Trận | quả cầu đồng xoay trên đầu | rơi xuống đất mở trận pháp linh quang |
| Trường thương | Xung Kích | nằm ngang dọc thân, mũi hướng trước | lao trước nhân vật như mũi giáo khi xung phong |
| Cung | Thiện Xạ | dựng dọc cạnh vai | bay ra trước mặt, dây tự kéo, tên linh quang |
| Quạt | Nhiễu Sóng | gập lại cạnh vai | xòe tròn trước ngực, phẩy ra sóng nhiễu |
| Sáo | Linh Điểu | nằm ngang cạnh đầu | chim ảo ảnh bay ra từ lỗ sáo |

Ngày 16/12/2026 chủ dự án chốt Nano Cổ dùng Ổ Cổ (không dùng Trảo, Trảo thuộc Quá Tải) và Từ Châm dùng Châm Từ Trường (không dùng nỏ hay ống phóng cổ tay); id loại vũ khí ở [trang-bi.md](trang-bi.md) mục 3.4. Ổ Cổ và Châm Từ Trường vẫn chiếm ô vũ khí như mọi binh khí khác. Nỏ hiện là vũ khí nhập môn của Đường Môn. Binh khí bay đã vẽ theo loại vũ khí của món đang cầm (16/12/2026).

### 9.5 Phái nhìn qua NPC

Phái của người chơi chỉ thể hiện qua binh khí bay và màu linh quang. Áo và mũ theo phái trong bảng dưới dành cho NPC của phái (sứ giả, chưởng môn, đệ tử trong cốt truyện), mặc trên người chibi.

| Phái | Khối hình nhận diện trên người chibi | Màu vải (đang dùng trong game) | Linh quang | Đầu | Binh khí bay |
|---|---|---|---|---|---|
| Tân Thủ | áo vải thô ngắn, túi đeo chéo, xà cạp | #8a7a62, #4a3e30 | không có | không mũ | đoản côn gỗ |
| Thiếu Lâm | cà sa vắt qua lưng, tràng hạt to quanh cổ | #c8782a, #7d2a1c | vàng kim | đầu cạo, có giới ba | đao, côn, thiền trượng, bao tay |
| Võ Đang | đạo bào xẻ tà, dải lụa bay sau | #e9e4d4, #27405c | lam nhạt | búi tóc cài trâm | kiếm, bút |
| Nga Mi | áo nhiều lớp mỏng, khăn voan phủ sau đầu | #d9a7b8, #8e3f5c | trắng hồng | trâm ngọc | đàn, kiếm |
| Đường Môn | áo bó, áo choàng ngắn, mặt nạ che nửa mõm, đai nhiều túi | #2f4a44, #171f22 | vàng hổ phách | mặt nạ | nỏ, song chủy |
| Ngũ Độc | áo chàm, vòng bạc ở cổ chân | #54347a, #25163a | xanh lục | mũ sừng bạc | bầy cổ trùng, song đao |
| Cái Bang | áo vá nhiều mảnh, túi vải đeo sườn | nâu vá, gợi ý #7a6a4a, #3a3226 | vàng điện | khăn quấn đầu | hộ uyển, côn |
| Côn Lôn | áo lông trắng bạc, choàng xanh đá | gợi ý #dfe3ea, #3a4a6a | xanh điện | mũ lông | kiếm, đao và bùa |
| Minh Giáo | áo đỏ cam, vòng đồng ở cổ chân | gợi ý #b33a1f, #2a1410 | cam lửa | khăn trùm đầu | trường đao, pháp khí, trảo |
| Thiết Vệ Quân | giáp vảy sắt phủ lưng, choàng đỏ sẫm | gợi ý #5a5f66, #2a2e33 | đỏ tín hiệu | mũ trụ có chóp | trường thương, cung |
| Lưu Quang Các | áo lụa xanh đêm có hoa văn, khoác mỏng | gợi ý #1f2a44, #d9c3a0 | hồng tím và xanh cyan | trâm sóng | quạt, sáo |

Năm phái đang có giữ màu vải hiện tại. Màu của năm phái sau là gợi ý, chốt khi làm đợt 3 và đợt 4.

### 9.6 Bản 2D và model người

Bản 2D giữ nguyên: người bằng khối ghép, màu áo, mũ, râu theo phái. Khi làm lại model người, các quy tắc cũ vẫn áp dụng: tỉ lệ khoảng 6,5 đầu, nam và nữ dùng chung bộ đồ, khác ở dáng và kiểu tóc, trang phục kín đáo, thực dụng.

## 10. Đã chốt (15/12/2026)

Chủ dự án chốt cả bảy điểm theo đề xuất:

1. Bối cảnh chung: Tinh Vẫn, linh thạch, linh quang làm nguồn của mọi thứ cyber (mục 2).
2. Tên người giữ như tài liệu: Tần Uyên, Bạch Sương, người đứng đầu mười phái, lai lịch NPC trong trấn.
3. Giới hạn giới tính: bỏ. Nhân vật chọn loài thay cho giới tính, phái nào cũng nhận mọi loài.
4. Minh Giáo và Thiết Vệ Quân có người tuyển riêng đến trấn, không qua Sứ giả Tịch Phong. Làm khi mở hai phái này ở đợt 3 và đợt 4.
5. Chương 2 đi theo hướng A làm mạch chính, B làm cú lật giữa chương (mục 8). Làm ở đợt 2.
6. Câu giới thiệu của Sứ giả cho năm phái đang có và lời kết mới của q12 đã đưa vào game.
7. Linh mạch sáng dần theo tiến độ là một tính năng hình ảnh. Bản 3D đã có phần đầu (mục 9.3): Tân Thủ không có linh mạch, bái sư xong thì vòng linh mạch màu phái hiện lên. Phần sáng thêm theo tầng chiêu và trùng sinh làm cùng đợt 1b, khi có tầng chiêu.
