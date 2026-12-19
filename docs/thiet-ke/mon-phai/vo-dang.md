# Võ Đang

**Đã chốt ngày 18/12/2026.** Chủ dự án duyệt qua phiếu duyệt (artifact "Duyệt Võ Đang") hai vòng, mọi mục đã duyệt. Yếu Quyết khảm vào phụ lục mật tịch và có tác dụng theo dòng hỗ trợ ([../mat-tich.md](../mat-tich.md)); cột "Yếu Quyết" dưới đây là mức ở 100% hỗ trợ. Đang code theo kế hoạch 16 vòng (vo-cong.md mục 2): vòng 1 đã nhập đủ 20 chiêu Đạo Gia vào `Assets/Game/Core/Data/Skills.cs` (id `dg_*`, nhánh `daogia`); chiêu cần cơ chế chưa có ghi "Tạm" trong mô tả và chạy như kiểu gần nhất. Tục Gia chưa code.

Mô tả không có số liệu từng cấp có nguồn tin cậy, nên mọi số ở đây là số mình dựng theo thang của Thiếu Lâm, chốt bằng sim. Vài số trong mô tả là của VL2 bản CN (lá chắn Vô Ngã Tâm Pháp, Võ Đang Kiếm Kinh); mình giữ tỉ lệ, quy về thang của game.

## 1. Định vị

- **Sơn môn:** Võ Đang Sơn ở thượng nguồn Lạc Hà, gần trấn nhất. Thánh địa Đạo giáo của võ lâm, ngang hàng Thiếu Lâm: "Bắc tôn Thiếu Lâm, Nam sùng Võ Đang". Thờ Huyền Thiên Thượng Đế, tổ sư là Trương Tam Phong.
- **Đứng đầu:** Chưởng môn Thanh Hư chân nhân.
- **Tôn chỉ:** "Nhu thắng cương, tĩnh chế động." Đệ tử sống thanh đạm, đi khắp nơi hành hiệp trượng nghĩa. Nhập môn không bắt buộc xuất gia; đệ tử tục gia cũng học được tinh hoa tâm pháp.
- **Nhận:** nam và nữ.
- **Hai nhánh:** Tục Gia đóng vai Hiệp, Đạo Gia đóng vai Ẩn. Người chơi quen gọi Võ Đang Bút và Võ Đang Kiếm. Đạo Gia học kiếm pháp với đạo trưởng Du Chấn Sinh, Tục Gia học bút pháp với đạo trưởng Đại Kiếm Châu; hai người là sư phụ nhánh ở Võ Đang Sơn khi có map sơn môn.
- **Ngũ hành:** phái mang hệ Thổ. Tục Gia đánh hệ Thổ. Đạo Gia là ngoại lệ đã chốt: mỗi chiêu một hệ trong Kim, Mộc, Thủy, Hỏa, Thổ, Vô; auto chọn chiêu khắc hệ quái.
- **Màu linh quang:** lam nhạt, token Võ Đang ở [../giao-dien/README.md](../giao-dien/README.md) mục 3.
- **Chất cyber:** chỉ ở hình ảnh. Đạo sĩ viết bùa bằng linh quang lên không trung, từng nét là một lệnh cho chân khí; kiếm khí của Đạo Gia đổi màu theo hệ của bùa. Bút của Tục Gia để lại nét linh quang lam khi điểm huyệt.

**Vai trò:**

- **Đạo Gia:** sát thương nội công chủ lực, đánh xa, AoE ngũ hành, nhiều chiêu làm chậm và khóa, có khiên nội lực và dịch chuyển. Lối chơi đòi thao tác cao nhất, đổi lại là điểm tấn công mạnh nhất.
- **Tục Gia:** sát thủ ngoại công dồn sát thương một mục tiêu, cận chiến. Ẩn thân, nhảy tới sát mục tiêu, chuỗi liên kích và đòn áp sát cực mạnh; né tránh và chí mạng cao, thân pháp nhanh nhất game.

**Điểm mạnh:** Đạo Gia đánh nhóm bằng đủ năm hệ nên map nào cũng có hệ khắc, khống chế từ xa, khiên nội lực, và là điểm tấn công mạnh nhất trên chiến trường khi giao tranh. Tục Gia hạ boss và quái tinh anh nhanh, ít bị đánh trúng; khi giao tranh thì đến đi không để lại dấu vết, sở trường điểm huyệt đánh vào sơ hở của đối thủ.

**Điểm yếu:** Đạo Gia thi triển chậm; một mình đánh quái rất lâu, đi tổ đội có Nga Mi kèm thì mới nhanh; máu mỏng nếu hết nội lực cho khiên. Tục Gia phòng thủ yếu, rất tốn nội lực, đánh bầy quái chậm, tầm đánh của hai chiêu bùng nổ chính (Thất Tinh Quyết, Thượng Thanh Vô Cực Công) ngắn nên lệch một thân người cũng hụt; gặp phái có đòn không né được thì rất thiệt.

Định vị giữ cả phần giao tranh và tổ đội vì sau này có bot giả lập người chơi để PK và tổ đội AI (chủ dự án ghi ở vòng 1).

## 2. Hai nhánh

| Nhánh | Vũ khí | Loại đòn | Tầm | Lối chơi | Tiềm năng gợi ý (auto dùng) |
|---|---|---|---|---|---|
| **Đạo Gia** | Kiếm `sword` | nội, mỗi chiêu một hệ | xa | Kiếm khí ngũ hành, khống chế, khiên nội lực, dịch chuyển | Nội Năng 3, Cảm Biến 1, Thể Chất 1 |
| **Tục Gia** | Bút `brush` (mới) | ngoại, hệ Thổ | cận chiến | Ẩn thân, áp sát, liên kích, đòn áp sát cực mạnh | Cảm Biến 3, Phản Xạ 1, Cơ Lực 1 |

- Tiềm năng VL2 quy về game như Thiếu Lâm: Nội Công là Nội Năng, Linh Hoạt là Cảm Biến, Thân Pháp là Phản Xạ, Sức Mạnh là Cơ Lực, Gân Cốt là Thể Chất. Trong VL2, uy lực chiêu của Tục Gia theo Linh Hoạt; ở game này Võ Đang Bút Pháp cộng ngoại công theo Cảm Biến để giữ điều đó.
- Bút (`brush`) là loại vũ khí mới, thay cho "bút, chờ thiết kế" của nhánh Phù Mã cũ. Quà bái sư là vũ khí phổ thông đúng loại của nhánh.
- Tài nguyên: chỉ có sinh lực và nội lực, không có thanh riêng. Đạo Gia biến nội lực thành khiên (Vô Ngã Tâm Pháp).

## 3. Quy ước riêng

- **Hệ của Đạo Gia:** mỗi chiêu ghi hệ ở bảng. Vạn Kiếm Quy Tông (trấn phái, trước 19/12/2026 tên là Vô Thượng Thái Cực Kiếm) gây sát thương hệ Vô, mười thanh kiếm mang năm màu ngũ hành chỉ là hình.
- **Lên tầng theo "Chiêu 1", "Chiêu 2" của VL2:** chiêu nào có tên chiêu thức đặc biệt thì hiệu ứng lên tầng 2, tầng 3 mang tên đó; Yếu Quyết "+10% Chiêu 1" là +10% tỉ lệ lên tầng 2 của riêng chiêu đó (vẫn trong trần chung 35%). Chiêu không ghi thì dùng mặc định theo kiểu.
- **Không xét sau lưng** (chủ dự án chốt): Thiếu Âm Quyết chỉ cần áp sát mục tiêu; Thê Vân Tung vẫn nhảy ra sau lưng cho đẹp nhưng sim không xét hướng quay mặt.
- **Ẩn thân** (Tàn Ảnh Quyết, chốt): quái mất dấu và đứng tại chỗ, không về chỗ sinh (tránh bẫy "canh giữ và quái mất dấu" ở CLAUDE.md); boss mất dấu tối đa 2 giây.
- Mọi số là số khởi điểm, chốt bằng sim.

## 4. Đạo Gia

Kiếm, nội công, đánh xa. 20 chiêu: 15 chủ động, 5 bị động (lệch khung: chủ dự án chọn mỗi hệ hai chiêu, và thêm bị động tăng nội lực ở vòng 1). Đặc trưng của nhánh là nội lực cực nhiều và chuyển sát thương nhận vào thành tiêu hao nội lực qua Vô Ngã Tâm Pháp. Mỗi hệ giữ chiêu trung cấp và cao cấp của VL2; năm chiêu sơ cấp (Lưu Quang, Vị Ương, Nhu Vân, Liệt Diệm, Bôn Lôi Kiếm Pháp) bỏ.

| Cấp | Chiêu | Hệ | Kiểu | Nhãn | Cơ chế |
|---|---|---|---|---|---|
| 10 | Võ Đang Kiếm Pháp | Vô | bolt | single | Đòn thường. Kiếm khí cơ bản bay thẳng vào mục tiêu |
| 10 | Tích Dương Kiếm Khí | Hỏa | bolt | aoe | Kiếm khí bắn thẳng, trúng cả hàng |
| 12 | Võ Đang Kiếm Kinh | | bị động | buff | Tâm pháp nhập môn: tăng nội lực tối đa, hồi nội lực |
| 15 | Triền Mộng Kiếm Ý | Mộc | blast | control | Vòng trói từ trên trời giáng xuống quấn chân mục tiêu và quái quanh nó, tốc chạy giảm mạnh; chiêu xuất nhanh, niệm 0,8 giây (chủ dự án đổi 19/12/2026) |
| 20 | Vô Ngã Tâm Pháp | | buff | defense | Dồn nội khí thành tấm chắn: sát thương nhận vào trừ vào nội lực trước |
| 25 | Thái Thanh Kiếm Khí | Kim | bolt | aoe, control | Ném hai đường kiếm khí vòng cung nằm ngang, chém xuyên mọi kẻ địch trên đường bay 7 ô; choáng 2 giây, đẩy lùi 5 ô (chủ dự án đổi 19/12/2026) |
| 25 | Thái Hư Chân Khí | | bị động | buff, defense | Nội lực tối đa tăng mạnh, Khí Hải cho nhiều nội lực hơn, khiên Vô Ngã chặn nhiều hơn |
| 30 | Lạc Sương Kiếm Ý | Thủy | blast | control | Vòng trói từ trên trời giáng xuống khóa tay quái trong vùng: ra đòn thưa hẳn; chiêu xuất nhanh, niệm 0,8 giây (chủ dự án đổi 19/12/2026) |
| 35 | Chính Lưỡng Nghi Kiếm Pháp | | bị động | buff | Tăng nội công và tốc độ thi triển |
| 40 | Huyền Vũ Kiếm Trận | Thổ | trap | control, defense | Dựng tường khí chặn đường; quái chạm tường bị đẩy lùi và nhận sát thương |
| 45 | Ngự Kiếm Quyết | | dash | mobility | Dịch chuyển tức thì tới điểm chọn, không niệm (chủ dự án sửa lại 18/12/2026) |
| 50 | Ngũ Hành Kiếm Ý | | bị động | buff | Đánh liên tiếp bằng nhiều hệ khác nhau thì sát thương tăng dần |
| 55 | Bát Quái Kiếm Khí | Thổ | blast | burst, control | Kiếm khí đánh vào một điểm rồi nổ 8 lần liên tiếp, khóa chân; dồn sát thương nhanh vào một chỗ (chủ dự án sửa 18/12/2026, trước là vùng rộng) |
| 60 | Vạn Kiếm Quy Tông | Vô | blast | aoe, control | Trấn phái (chủ dự án đổi 19/12/2026, id vẫn là `dg_thaicuc`). Triệu hồi 10 thanh kiếm năm màu ngũ hành lao tới kẻ địch quanh điểm nhắm; mỗi thanh chém qua lại 3 lượt rồi tan, mỗi lượt gây sát thương trong 2 ô và làm chậm |
| 70 | Thái Ất Tam Thanh Kiếm | Kim | bolt | aoe | Ba luồng kiếm khí xuyên thấu |
| 80 | Thần Môn Thập Tam Kiếm | Mộc | strike | single, control | Chớp mắt chém 13 kiếm vào huyệt Thần Môn, mục tiêu tạm mất sức đánh |
| 90 | Địa Ninh Huyền Âm Kiếm | Thủy | blast | aoe | Nổ ở điểm nhắm rồi tỏa 6 luồng kiếm thủy chia đều 360 độ, mỗi luồng bay 7 ô tính từ tâm nổ, xuyên thấu, gây sát thương và làm chậm (chủ dự án đổi 19/12/2026) |
| 95 | Thiên Thanh Thuần Dương Kiếm | Hỏa | bolt | aoe | Năm ngọn lửa kiếm nối nhau lao theo một đường thẳng, xuyên thấu, rồi một dải lửa rộng quét dọc đường đó (chủ dự án đổi 19/12/2026 theo video mẫu) |
| 100 | Huyền Thiên Hộ Thể | | bị động | defense | Tăng phòng thủ; khi khiên Vô Ngã đang bật thì chịu đòn tốt hơn |
| 110 | Chân Vũ Thất Tiệt Kiếm | Vô | blast | aoe | AoE rất rộng theo hình Thất Tinh, bảy sao lần lượt giáng xuống |

| Chiêu | Nội lực | Hồi chiêu | Thi triển | Tầm, bán kính | Sát thương, hiệu ứng | Yếu Quyết |
|---|---|---|---|---|---|---|
| Võ Đang Kiếm Pháp | 0 | 0 | theo tốc đánh | tầm 6 | 90% → 165% | Nội công cơ bản +8% |
| Tích Dương Kiếm Khí | 18 → 45 | 4 → 3 | 2,4 giây, phát ở 2 giây | tầm tung 7, kiếm bay 14 ô (gấp đôi tầm tung, chủ dự án đổi 19/12/2026), xuyên cả hàng | 150% → 300% | Thi triển nhanh hơn 25% |
| Võ Đang Kiếm Kinh | | | | | Nội lực tối đa +3% → +15%; hồi nội lực +0,3 → +1,5 mỗi giây | Nội lực dưới 30% thì hồi nội lực gấp đôi |
| Triền Mộng Kiếm Ý | 20 → 50 | 15 → 12 | 1 giây, phát ở 0,8 giây | tầm 7; bán kính 2 | 80% → 160%; tốc chạy giảm 50% → 70% trong 8 giây | Thời gian +60%, nội lực −40% |
| Vô Ngã Tâm Pháp | 30 → 60 | 30 → 20 | 1,0 | | 60 → 180 giây: sát thương nhận vào trừ vào nội lực trước, 1 nội lực chặn 3 → 5 sát thương; nội lực dưới 10% thì khiên tắt | Khi khiên bật: mỗi nội lực chặn thêm 1 sát thương, thời gian hiệu ứng xấu trên mình giảm 30%; thi triển nhanh hơn 60% |
| Thái Thanh Kiếm Khí | 25 → 60 | 15 → 10 | 0,5 giây, phát ở 0,4 giây | tầm 7, bay 7 ô, rộng 1,5 ô mỗi bên | 2 đường, mỗi đường 90% → 180%; choáng 2 giây; đường sau đẩy lùi 5 ô (boss không choáng, không bị đẩy) | Hồi chiêu −5 giây |
| Thái Hư Chân Khí | | | | | Nội lực tối đa +10% → +50%; mỗi điểm Khí Hải cho thêm 1 → 3 nội lực; khiên Vô Ngã mỗi nội lực chặn thêm 0,2 → 1 sát thương | Khi khiên Vô Ngã chặn đòn, 10% sát thương chặn được hoàn lại thành nội lực |
| Lạc Sương Kiếm Ý | 20 → 50 | 15 → 12 | 1 giây, phát ở 0,8 giây | tầm 7; bán kính 2,5 | 100% → 200%; tốc ra đòn của quái giảm 30% → 50% trong 8 giây | Thời gian +60%, nội lực −40% |
| Chính Lưỡng Nghi Kiếm Pháp | | | | | Nội công +3% → +15%; +20 → +200 điểm tốc độ xuất chiêu | Nội công thêm 5% |
| Huyền Vũ Kiếm Trận | 40 → 90 | 60 → 40 | 0,8 | tầm 8; tường dài 5 ô | Tường đứng 6 → 10 giây, quái không đi qua; quái chạm tường bị đẩy lùi 1 ô và nhận 80% → 160% (mỗi quái tối đa một lần mỗi giây) | Nội lực −40%, hồi chiêu −15 giây |
| Ngự Kiếm Quyết | 20 → 40 | 30 → 20 | tức thì (0,15) | tầm 6 → 9 | Dịch chuyển tới điểm chọn, xuyên tường Huyền Vũ | Hồi chiêu −12 giây |
| Ngũ Hành Kiếm Ý | | | | | Mỗi hệ khác nhau đã trúng mục tiêu trong 8 giây gần nhất cho thêm 2% → 5% sát thương, tối đa 5 hệ | Đủ 5 hệ thì chiêu kế tiếp không tốn nội lực |
| Bát Quái Kiếm Khí | 50 → 110 | 12 → 9 | 2,4 (niệm) | tầm 8; bán kính 1,2 | Trói 1 giây; nổ 8 lần mỗi 0,1 giây, mỗi lần 50% → 100% (nhân thêm `CHANT_DMG`) | +10% tỉ lệ lên tầng 2 |
| Vạn Kiếm Quy Tông | 100 → 180 (cấp 30: 210) | 30 → 20 (cấp 30: 18) | 2,4 giây, phát ở 2 giây | tầm 8; tìm địch trong 6 ô quanh điểm nhắm; mỗi lần đâm trúng trong 2 ô | 10 thanh kiếm × 3 lượt chém cách nhau 0,2 giây, mỗi lượt 30% → 55% (cấp 30: 70%); làm chậm bước chạy 10% → 62% (cấp 30: 90%) trong 3 giây | Chưa chốt lại sau khi đổi chiêu |
| Thái Ất Tam Thanh Kiếm | 40 → 90 | 6 → 4 | 0,8 | tầm 7; quạt hẹp, xuyên | 3 luồng, mỗi luồng 120% → 230% | +10% tỉ lệ lên tầng 2 |
| Thần Môn Thập Tam Kiếm | 45 → 95 | 10 → 7 | 0,5 | tầm 6 | 13 kiếm, mỗi kiếm 25% → 45%; mục tiêu giảm 20% → 30% công trong 4 giây | +10% tỉ lệ lên tầng 2 |
| Địa Ninh Huyền Âm Kiếm | 45 → 100 | 8 → 6 | 2,4 giây, phát ở 2 giây | tầm 8; nổ bán kính 2,5; 6 luồng kiếm bay 7 ô | 220% → 420%, mỗi quái nhận tối đa một đòn (vụ nổ hoặc một luồng kiếm); làm chậm bước chạy 30% → 50% trong 3 giây | +10% tỉ lệ lên tầng 2 |
| Thiên Thanh Thuần Dương Kiếm | 50 → 110 | 8 → 6 | 2,4 giây, phát ở 2 giây | tầm 8; đường thẳng dài 9,2 ô | 5 ngọn lửa, mỗi ngọn 30% → 55%, cách nhau 0,08 giây; dải lửa cuối gấp 2,5 lần một ngọn, rộng gấp đôi; tất cả xuyên thấu | +10% tỉ lệ lên tầng 2 |
| Huyền Thiên Hộ Thể | | | | | Ngoại phòng, nội phòng +5% → +20%; khi Vô Ngã Tâm Pháp đang bật, sát thương nhận vào giảm thêm 3% → 12% | Sinh lực dưới 30% thì tự dùng Ngự Kiếm Quyết ra xa 5 ô, mỗi 60 giây một lần |
| Chân Vũ Thất Tiệt Kiếm | 120 → 200 | 30 → 22 | 2,4 giây, phát ở 2 giây | tầm 8; bán kính 6 | 7 sao, mỗi sao 300% → 500%, hai sao cách nhau 0,15 giây (chủ dự án đổi 19/12/2026, trước là 0,3) | Khi bảy sao xuất hiện, kẻ địch trong vùng giảm 50% tốc chạy |

**Lên tầng ghi đè** (tên lấy từ chiêu thức đặc biệt của VL2):

- Thái Ất Tam Thanh Kiếm: tầng 2 **Đẩu Chuyển Tinh Hà**, ba luồng quay ngược lại trúng thêm một lần; tầng 3 **Nhất Kiếm Hóa Tam Thanh**, đánh ngã 1 giây.
- Thần Môn Thập Tam Kiếm: tầng 2 giảm thêm 20% ngoại công mục tiêu trong 5 giây; tầng 3 giảm 40% ngoại công và lan sang quái trong 2 ô.
- Địa Ninh Huyền Âm Kiếm: làm chậm đã là tác dụng thường của chiêu từ 19/12/2026 (30% → 50% trong 3 giây); tác dụng riêng của tầng 3 chờ chốt lại. Phần "không bị né" của bản thiết kế cũ chưa làm.
- Chân Vũ Thất Tiệt Kiếm: tầng 2 choáng 1 giây, tầng 3 choáng 2 giây.
- Vô Ngã Tâm Pháp: tầng 2 mỗi nội lực chặn thêm 0,5 sát thương, tầng 3 thêm 1 (theo bản CN 2021).

**Auto:**

- Vô Ngã Tâm Pháp luôn bật. Giữ khoảng cách khoảng 6 ô.
- Chọn chiêu khắc hệ quái (Kim đánh Mộc, Mộc đánh Thổ, Thủy đánh Hỏa, Hỏa đánh Kim, Thổ đánh Thủy), tránh hệ bị khắc; không có hệ khắc thì dùng Vô hệ và chiêu mạnh nhất đang sẵn.
- Quái cận chiến lao tới: Triền Mộng Kiếm Ý, rồi Huyền Vũ Kiếm Trận chắn giữa mình và nhóm quái; quái đang đánh mình: Lạc Sương Kiếm Ý.
- Bị vây và sinh lực dưới 50%: Ngự Kiếm Quyết ra xa.
- Từ 3 quái tụ một chỗ: Bát Quái Kiếm Khí, Thiên Thanh Thuần Dương Kiếm, Chân Vũ Thất Tiệt Kiếm, Vạn Kiếm Quy Tông. Boss: Lạc Sương Kiếm Ý, Thần Môn Thập Tam Kiếm, rồi chiêu khắc hệ.

**Hình ảnh:** kiếm có linh mạch lam; kiếm khí đổi màu theo hệ (Kim trắng bạc, Mộc lục, Thủy lam, Hỏa đỏ cam, Thổ vàng đất, Vô lam nhạt). Huyền Vũ Kiếm Trận là bức tường kiếm khí có hình rùa rắn mờ. Bát Quái Kiếm Khí và Vô Thượng Thái Cực Kiếm in hình bát quái, thái cực xoay trên đất. Chân Vũ Thất Tiệt Kiếm là bảy ngôi sao theo hình Bắc Đẩu giáng xuống.

## 5. Tục Gia

Bút, ngoại công, hệ Thổ, cận chiến. 13 chiêu: 11 chủ động, 2 bị động (như VL2, chủ dự án chọn). Combo chuẩn: Tàn Ảnh Quyết ẩn thân, Thê Vân Tung áp sát, Thiếu Âm Quyết, rồi Thất Tinh Quyết hoặc Thượng Thanh Vô Cực Công.

| Cấp | Chiêu | Kiểu | Nhãn | Cơ chế |
|---|---|---|---|---|
| 10 | Thái Ất Tiêu Dao Công | strike | single | Đòn thường. Liên kích một mục tiêu |
| 10 | Thê Vân Tung | dash | mobility | Khinh công độc môn: nhảy nhanh tới sát mục tiêu, đáp sau lưng nó |
| 12 | Võ Đang Kỳ Kinh | bị động | buff | Tâm pháp nhập môn: tăng chiến ý, tức sát thương chí mạng và né tránh; tăng hiệu quả tiềm năng |
| 15 | Võ Đang Bút Pháp | bị động | buff | Tăng ngoại công khi cầm bút, ngoại công theo Cảm Biến, kháng khống chế |
| 15 | Thiếu Dương Quyết | bolt | single | Bút phong đánh xa, uy lực thấp |
| 20 | Thất Tinh Quyết | strike | single | Ba thức nối nhau, mỗi thức nhiều nhát trong chớp mắt |
| 25 | Lục Khí Hóa Ngọc Công | buff | defense, cleanse | Giải độc, hóa giải một phần sát thương nhận vào |
| 30 | Thiếu Âm Quyết | strike | single, execute | Cần áp sát mục tiêu, uy lực cực lớn |
| 40 | Bắc Đẩu Thất Tinh Trận | buff | buff, party | Hào quang tăng công cho mình và đồng đội |
| 45 | Tàn Ảnh Quyết | buff | stealth | Biến mất khỏi tầm nhìn, hiện ra thì gây trọng thương |
| 55 | Càn Khôn Quyết | dash | single, mobility, control | Áp sát trong chớp mắt rồi tung liên chiêu, ngắt chiêu |
| 60 | Thái Cực Thần Công | buff | buff | Trấn phái. Vận Thái Cực, tăng toàn diện năng lực chiến đấu |
| 80 | Thượng Thanh Vô Cực Công | strike | single, aoe | Liên kích, bút phong lan ra phía sau mục tiêu |

| Chiêu | Nội lực | Hồi chiêu | Tầm | Sát thương, hiệu ứng | Yếu Quyết |
|---|---|---|---|---|---|
| Thái Ất Tiêu Dao Công | 0 | 0 | 1,8 | 2 nhịp, mỗi nhịp 55% → 95% | Tốc độ đòn thường +50% |
| Thê Vân Tung | 15 → 30 | 10 → 6 | 6 → 8 | Nhảy tới sát mục tiêu; đòn kế trong 2 giây +20% → +40% sát thương | Trong lúc nhảy và 1 giây sau, phòng thủ +50% |
| Võ Đang Kỳ Kinh | | | | Sát thương chí mạng +5% → +25%; +20 → +200 điểm né tránh; hiệu quả tiềm năng +2% → +15% | Né thành công thì đòn kế tiếp +30% sát thương |
| Võ Đang Bút Pháp | | | | Ngoại công khi cầm bút +1% → +20%; mỗi điểm Cảm Biến thêm 0,1 → 0,5 ngoại công; +20 → +200 điểm kháng khống chế | Đánh trúng có 12% cơ hội làm choáng 1 giây, mỗi mục tiêu tối đa một lần mỗi 3 giây; boss chỉ chậm |
| Thiếu Dương Quyết | 10 → 25 | 2 → 1 | 6 | 90% → 170% | +10% tỉ lệ lên tầng 2; sát thương +10%; tốc độ xuất chiêu +10% |
| Thất Tinh Quyết | mỗi thức 15 → 35 | 8 → 5, tính từ thức cuối | 1,8 | Thức 1: 3 nhát, thức 2: 4 nhát, thức 3: 5 nhát; mỗi nhát 50% → 95%; thức sau phải tung trong 2 giây sau thức trước | Ba thức lần lượt +5%, +8%, +12% sát thương |
| Lục Khí Hóa Ngọc Công | 20 → 40 | 60 | | Giải độc; 20 giây hóa giải 10% → 25% sát thương nhận vào | Giải cả chảy máu, thiêu đốt; 8 giây sau đó miễn độc |
| Thiếu Âm Quyết | 30 → 70 | 25 → 20 | 1,8 | Cần áp sát mục tiêu; 500% → 1.000% | Tầm thêm 1,5 ô; hậu chiêu còn một phần tư |
| Bắc Đẩu Thất Tinh Trận | 30 → 60 | 30 | bán kính 6 | Hào quang 300 giây, không bị giải: mình và đồng đội trong vùng ngoại công, nội công +3% → +10% | Bán kính gấp đôi; nội lực −50% |
| Tàn Ảnh Quyết | 30 → 60 | 45 → 30 | | Ẩn thân 4 → 8 giây, đi chậm 20%; quái mất dấu; hiện ra bằng một đòn đánh thì đòn đó +50% → +100% sát thương | Hồi chiêu −15 giây |
| Càn Khôn Quyết | 30 → 70 | 25 → 15 | lướt 6 | 4 nhát, mỗi nhát 80% → 160%; 50% cơ hội ngắt chiêu mục tiêu | Hồi chiêu −8 giây; +25% cơ hội ngắt chiêu |
| Thái Cực Thần Công | 60 → 120 (cấp 30: 150) | 90 → 60 (cấp 30: 50) | | 20 → 30 giây (cấp 30: 40): ngoại công +15% → +30% (cấp 30: +40%), né tránh +10% → +20%, chí mạng +10% → +20%; mỗi lần né thành công hồi 2% sinh lực | Hết thời gian thì hồi 20% nội lực |
| Thượng Thanh Vô Cực Công | 40 → 90 | 10 → 7 | 1,8 | 4 nhịp, mỗi nhịp 120% → 230%; bút phong xuyên ra phía sau mục tiêu 3 ô, trúng cả quái đứng sau | +10% tỉ lệ lên tầng 2 |

**Ghi chú:**

- Thái Cực Thần Công trong VL2 là tâm pháp bị động; chuyển thành trạng thái bật có thời hạn vì trấn phái bắt buộc chủ động.
- Yếu Quyết của VL2 dùng số công kích tuyệt đối (+150, +300, +500); mình quy thành phần trăm sát thương.
- Thiếu Âm Quyết trong VL2 hồi 35 giây, bản CN 2021 hạ còn 20 giây; mình lấy 25 → 20.
- Tục Gia đánh bầy quái chậm vì gần như chỉ có chiêu một mục tiêu; sim soi nhịp lên cấp của nhánh này.

**Auto:**

- Bắc Đẩu Thất Tinh Trận luôn bật.
- Mở trận: Tàn Ảnh Quyết khi đang sẵn, Thê Vân Tung áp sát mục tiêu, Thiếu Âm Quyết, rồi Thất Tinh Quyết đủ ba thức hoặc Thượng Thanh Vô Cực Công.
- Mục tiêu đang vận công: Càn Khôn Quyết để ngắt. Mục tiêu xa hơn 2 ô: Càn Khôn Quyết hoặc Thê Vân Tung.
- Trúng độc, hoặc sinh lực dưới 60% khi đánh boss: Lục Khí Hóa Ngọc Công. Đánh boss: Thái Cực Thần Công.
- Nội lực dưới 25%: chỉ dùng Thái Ất Tiêu Dao Công cho tới khi hồi.

**Hình ảnh:** bút kim loại đầu có linh thạch lam, mỗi nhát điểm huyệt để lại nét chữ linh quang tan nhanh. Tàn Ảnh Quyết làm thân người nhòe thành vệt mực rồi biến mất. Thất Tinh Quyết vẽ bảy điểm sáng theo hình Bắc Đẩu trên người mục tiêu. Bắc Đẩu Thất Tinh Trận là bảy ngôi sao nhỏ xoay quanh chân.

## 6. Cân bằng và sim

- Mốc nhịp lên cấp (chủ dự án chốt): chậm như Thiếu Lâm, mỗi nhánh tới cấp 60 trong khoảng 70 đến 80 giờ sim. Bản cũ Võ Đang chết 17 lần trong 64 giờ, nhiều nhất năm phái; sim soi số lần chết.
- Đạo Gia cần sim đếm số lần dùng chiêu theo hệ để kiểm auto có chọn đúng hệ khắc.
- Huyền Vũ Kiếm Trận đã là tường thật trong sim (18/12/2026): đoạn thẳng dài 5 ô vuông góc hướng ra chiêu (`SkillDef.Wall`, `Zone.Wall`); quái vào dải tường (`WALL_HALF`) bị đẩy ra về phía nó đang đứng nên không đi xuyên qua được, mỗi quái nhận sát thương tối đa một lần mỗi giây. A\* của quái chưa biết tường: quái cứ lao vào rồi bị đẩy lại, không đi vòng.
- Niệm ấn (chủ dự án chốt 18/12/2026): mọi chiêu có hồi chiêu thi triển 2,4 giây, phát ở 83%; để bù, hệ số sát thương các chiêu này nhân `CHANT_DMG` = 1,1 lúc nạp bảng (`Skills.CHANT_DMG` trong `Assets/Game/Core/Data/Skills.cs`), nên số trong bảng mục 4 là số trước khi nhân. Auto vẫn phải niệm, không có luật bỏ niệm khi bị áp sát; về sau Yếu Quyết tăng tốc xuất chiêu. Sim 7 giờ: trước khi niệm cấp 18, chết 9 lần, xong q4b ở 4,68 giờ; sau khi niệm và nhân 1,1 cấp 16, chết 10 lần, q4b (Thổ phỉ tinh anh) chưa xong ở 7 giờ.
- Huyền Vũ Kiếm Trận chặn đường thật (chủ dự án chốt): A\* của quái phải tính tường, và quái kẹt sau tường không được làm auto chờ mãi (xem bẫy "quái gần nhưng phải đi vòng xa" ở CLAUDE.md).

## 7. Chưa chốt

1. Danh sách ưu tiên khảm Yếu Quyết cho auto của từng nhánh ([../mat-tich.md](../mat-tich.md) mục 8).
