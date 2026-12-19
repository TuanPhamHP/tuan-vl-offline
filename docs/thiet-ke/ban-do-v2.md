# Bản đồ thế giới mở rộng

Tài liệu này là kế hoạch map cho cấp 1 tới 99, lấy cấu trúc và nhịp độ của bộ tham chiếu (`docs/tham-khao/vltk2/05-ban-do.md`) làm chuẩn. Phần chung và hợp đồng dữ liệu nằm ở [the-gioi-v2.md](the-gioi-v2.md); quái ở [quai-vat-v2.md](quai-vat-v2.md); nhiệm vụ ở [nhiem-vu-v2.md](nhiem-vu-v2.md). Dữ liệu của đợt này nằm trong `Assets/Game/Core/Data/WorldV2.cs`.

Đợt 19/12/2026 dựng 3 thành thị và 14 map dã ngoại (cột "Trạng thái" ghi **Đợt này**). Mọi dòng ghi "Kế hoạch" mới chỉ là thiết kế, chưa có dữ liệu.

## 1. Quy luật phân bố

Bốn quy luật dưới đây học từ bộ tham chiếu và áp cho mọi map, kể cả map làm sau.

1. **Càng xa thành càng mạnh.** Mỗi thành có một vòng map sát cổng cho cấp thấp, rồi tới các map phải đi qua map khác mới tới. Trong một map, bãi quái xếp theo cấp tăng dần từ cửa vào ra xa, và hang boss nằm ở điểm xa nhất.
2. **Hang luôn mạnh hơn mặt đất cùng vùng.** Cửa hang đặt trong map mặt đất, và tầng một của hang bắt đầu ở khoảng cấp cao nhất của map đó.
3. **Mỗi tầng hang đổi chủ đề.** Một hang hai hoặc ba tầng kể một câu chuyện ngắn: tầng trên là kẻ canh cửa, tầng giữa là thứ bị canh, tầng cuối là kẻ đứng sau. Mỗi tầng đổi nhóm quái, đổi màu nền và có một boss hoặc một cảnh kết.
4. **Mỗi dải cấp có ít nhất hai lựa chọn.** Người chơi ở cấp nào cũng có hai map hợp cấp thuộc hai thành khác nhau, để nhiệm vụ thế giới của các thành không dồn vào một chỗ.

Vệ binh cổng thành là người chỉ đường: đợt sau, nói chuyện với vệ binh sẽ hiện danh sách map hợp cấp của thành đó.

## 2. Bảy thành thị

Bộ tham chiếu có tám thành, trong đó Hưng Khánh là kinh đô Tây Hạ. Game này dùng bảy thành làm nơi dừng chân, còn Hưng Khánh chỉ là map thù địch ở cuối tuyến Tây Bắc.

| id | Thành | Vùng | Nét riêng để vẽ | Map dẫn tới | Trạng thái |
| --- | --- | --- | --- | --- | --- |
| `bienkinh` | Biện Kinh | Trung Nguyên, kinh đô | Ngự đạo bắc nam rất rộng, phủ quan lớn phía bắc, tửu lầu hai tầng, cờ đỏ, sư tử đá | Hạnh Hoa Thôn, Lương Sơn Bạc, Nhị Long Sơn, Nhạn Môn Quan, Đại Thảo Nguyên; về sau thêm Tung Sơn | **Đợt này** |
| `thanhdo` | Thành Đô | Đất Thục, tây nam | Nhiều cây và trúc, mái cong đậm, chùa ở góc đông, sạp gấm | Giang Tân Thôn, Kiếm Các Thục Đạo, Kiếm Môn Quan, Thanh Thành Sơn, Phong Đô Quỷ Thành; về sau thêm Nga Mi Sơn, Đường Gia Bảo | **Đợt này** |
| `tuyenchau` | Tuyền Châu | Bờ biển đông nam | Bến thuyền và kho hàng phía đông nam, sạp chợ dày, tháp đá, thương nhân ngoại quốc | Long Tuyền Thôn, Vân Mộng Trạch, Vũ Di Sơn, Đông Hải Hải Tân; về sau thêm Vạn Độc Cốc, Lạc Anh Đảo | **Đợt này** |
| `tuongduong` | Tương Dương | Kinh Sở, giữa sông Hán | Thành lũy dày, hào nước, cầu đá, chợ binh khí | Võ Đang Sơn, Linh Bảo Sơn, Vũ Lăng Sơn, Miêu Lĩnh | Kế hoạch |
| `duongchau` | Dương Châu | Giang Nam sông nước | Kênh chạy trong thành, cầu vòm, liễu, thuyền hoa, lầu ca | Vân Mộng Trạch (cửa thứ hai), Hạnh Hoa Thôn (cửa thứ hai), tổng đà Cái Bang | Kế hoạch |
| `daily` | Đại Lý | Tây nam xa | Tường trắng, tháp ba ngọn, núi tuyết phía sau, hồ phía trước | Điểm Thương Sơn, Thiên Tầm Tháp, rừng Tây Song Bản Nạp, hang của Tàn Liên | Kế hoạch |
| `phuongtuong` | Phượng Tường | Tây bắc | Thành đất vàng, lạc đà, chợ phiên Tây Vực, gió cát | Hoa Sơn, Long Môn Trấn, lăng Tần Thủy Hoàng, Bách Thảo Cốc, sa mạc | Kế hoạch |

Lạc Hà Trấn giữ vai thị trấn khởi đầu (cấp 1 tới 10) và là thành gần nhất của năm map chương 1. Mỗi thành là một `TownDef` cạnh 72 ô có đủ các chỗ đứng trong `Towns.SPOT_KEYS`; bố cục từng thành do phần thành thị khai ở `Towns2.cs`.

## 3. Toàn bộ map theo vùng

Cột "Thành" là thành gần nhất (`Hub`), nơi người chơi về trả việc và hồi sinh. Tên hang và tên địa danh do game tham chiếu tự đặt đã đổi; địa danh có thật thì giữ.

### 3.1 Vùng Lạc Hà (chương 1, đã có từ trước)

| Map | Cấp | Chủ đề | Trạng thái |
| --- | --- | --- | --- |
| Lạc Hà Trấn | 1–60 | Thị trấn bên sông | Đã có |
| Thanh Trúc Lâm | 1–10 | Rừng trúc, heo rừng, rắn, sơn tặc | Đã có |
| Hắc Phong Lĩnh | 10–21 | Đèo gió, sói, thổ phỉ | Đã có |
| Cổ Mộ Hoang | 20–32 | Nghĩa địa, cương thi, u hồn | Đã có |
| Hàn Băng Cốc | 31–44 | Thung lũng tuyết, Băng Cung | Đã có |
| Huyết Liên Đàn | 43–60 | Rừng lá đỏ, tổng đàn Huyết Liên | Đã có |

### 3.2 Trung Nguyên (Biện Kinh)

| Map | Loại | Cấp | Chủ đề quái | Trạng thái |
| --- | --- | --- | --- | --- |
| Hạnh Hoa Thôn | thôn | 8–18 | Lưu manh, côn đồ, sói đất, bọ giáp sắt, lợn lòi; mật sứ nước Liêu trốn trong cối xay | **Đợt này** |
| Lương Sơn Bạc | dã ngoại | 34–47 | Lâu la giả danh hảo hán, quan binh vây trại, cảm tử quân, mật thám | **Đợt này** |
| Nhị Long Sơn | dã ngoại | 38–48 | Sói đói, thợ săn lậu, hổ vàng | **Đợt này** |
| Nhạn Môn Quan | biên ải | 42–52 | Lính đào ngũ, cung binh, đao binh, thương binh nước Liêu | **Đợt này** |
| Đại Thảo Nguyên | dã ngoại | 55–64 | Sói thảo nguyên, mã tặc, cung thủ và võ sĩ du mục | **Đợt này** |
| Tung Sơn (đất Thiếu Lâm) | đất phái | 10–22 | Heo rừng, hổ, võ tăng tập sự | Kế hoạch |
| Mộc Nhân Hạng, 2 tầng | hang | 33–51 | Tầng 1 người gỗ, tầng 2 người đồng và cơ quan | Kế hoạch |
| Tam Trùng Động, 3 tầng | hang | 34–43 | Tầng 1 nha lại ăn hối lộ, tầng 2 khách giang hồ trốn nợ, tầng 3 dơi và một đao vương | Kế hoạch |
| Hắc Phong Trại | hang | 55–59 | Sào huyệt sơn trại cuối Lương Sơn Bạc, toàn hệ Hỏa | Kế hoạch |
| Kim Trướng Bộ | dã ngoại | 62–64 | Doanh trại phía Liêu, cửa vào chiến trường | Kế hoạch |
| Chiến trường Thiên Môn | đặc biệt | 60+ | Chiến trường Tống–Liêu, vào sau khi chọn phe | Kế hoạch |

### 3.3 Đất Thục (Thành Đô)

| Map | Loại | Cấp | Chủ đề quái | Trạng thái |
| --- | --- | --- | --- | --- |
| Giang Tân Thôn | thôn hoang | 21–40 | Hủ thi, hành thi, vong hồn, âm hồn; cửa ngõ vào Phong Đô | **Đợt này** |
| Kiếm Các Thục Đạo | dã ngoại | 36–42 | Đao khách nón tre, sói núi, cuồng kiếm khách, thám tử Thiết Diêu | **Đợt này** |
| Kiếm Môn Quan | biên ải | 39–49 | Đao khách thuê, lính giả áo Tống, tử sĩ, đao khách hoang mạc | **Đợt này** |
| Thanh Thành Sơn | dã ngoại | 50–61 | Tà kiếm khách, nhện rừng, đạo sĩ lạc đạo, trùng giáp | **Đợt này** |
| Phong Đô Quỷ Thành | đặc biệt | 53–68 | Tiểu quỷ, quỷ sai, lam trảo quỷ, oán nữ, ác quỷ | **Đợt này** |
| Nga Mi Sơn (đất Nga Mi) | đất phái | 10–25 | Bọ giáp, sói núi, nữ kiếm khách lạc đường | Kế hoạch |
| Hàn Ngọc Động, 2 tầng | hang | 29–69 | Tầng 1 thú tuyết và cáo linh, tầng 2 băng quái và nữ tu giữ động | Kế hoạch |
| Đường Gia Bảo (đất Đường Môn) | đất phái | 10–20 | Rắn tên, sói đất | Kế hoạch |
| Thiên Châm Động, 2 tầng | hang | 32–45 | Sát thủ ám khí, tầng 2 là sát thủ ẩn dưới đất và trên mái | Kế hoạch |
| Ô Mông Bộ | dã ngoại | 21–30 | Bộ tộc tây nam | Kế hoạch |
| Huyễn Ảnh Động | hang | 40–49 | Ảo ảnh võ giả cầm đao, cầm kiếm; cửa ở Kiếm Các | Kế hoạch |
| Tàng Tuyết Sơn Trang | cốt truyện | 45–50 | Sào huyệt gián điệp sau Kiếm Môn Quan, vào bằng mật khẩu | Kế hoạch |
| Phục Ngưu Sơn và Hổ Cứ Động, 2 tầng | dã ngoại, hang | 45–59 | Tà tăng, lính Liêu lạc ngũ, gấu xám, lưu khấu | Kế hoạch |
| Trấn Ma Quật, 2 tầng | hang | 44–48 | Dưới Phong Đô: tầng 1 khô lâu cầm đao, cầm thương, tầng 2 oan hồn | Kế hoạch |
| Thiên Sư Động, 2 tầng | hang | 50–70, boss 90 | Trên Thanh Thành Sơn: thụ yêu, trùng quái, người đá, kỳ lân lửa; lão tổ đứng sau Phong Đô ở tầng dưới | Kế hoạch |

### 3.4 Đông nam (Tuyền Châu, Dương Châu)

| Map | Loại | Cấp | Chủ đề quái | Trạng thái |
| --- | --- | --- | --- | --- |
| Long Tuyền Thôn | thôn | 18–27 | Cáo lửa, kẻ trộm ngọc, thảo khấu chiếm lò kiếm | **Đợt này** |
| Vân Mộng Trạch | đầm lầy | 33–40 | Rắn nước, thủy khấu, bọ cạp đầm, đao khách Tàn Liên | **Đợt này** |
| Vũ Di Sơn | dã ngoại | 40–46 | Cáo bạc, rắn lục, kẻ đào trộm, trà tặc | **Đợt này** |
| Đông Hải Hải Tân | bờ biển | 52–66 | Cua đá, thủy tặc, lãng khách và hải khấu Đông Doanh | **Đợt này** |
| Vạn Độc Cốc (đất Ngũ Độc) | đất phái | 10–20 | Rết, muỗi độc | Kế hoạch |
| Mê Cung Nhập Môn, 2 tầng | hang | 18–36 | Nhện độc, cây ăn thịt, thằn lằn độc | Kế hoạch |
| Tổng đà Cái Bang và rừng lợn lòi | đất phái | 10–25 | Kẻ trộm vặt, phi tặc | Kế hoạch |
| Phá Y Động | hang | 30–37 | Sói đói, nhện, rắn hổ mang | Kế hoạch |
| Lạc Anh Đảo | đảo | 64–68 | Ong độc, bọ giáp vàng | Kế hoạch |

### 3.5 Kinh Sở (Tương Dương)

| Map | Loại | Cấp | Chủ đề quái | Trạng thái |
| --- | --- | --- | --- | --- |
| Võ Đang Sơn (đất Võ Đang) | đất phái | 10–22 | Heo rừng, kiếm khách, đao hiệp | Kế hoạch |
| Bắc Đẩu Động, 2 tầng | hang | 31–58 | Quạ đen, kiếm khách sát khí, nữ kiếm hào; tầng 2 là hồn kiếm | Kế hoạch |
| Linh Bảo Sơn | dã ngoại | 14–25 | Heo rừng, hổ, kẻ săn hổ | Kế hoạch |
| Vũ Lăng Sơn và chân núi | dã ngoại | 28–40 | Lần đầu gặp đông Tàn Liên: bạch đồ, hắc đồ, xích đồ | Kế hoạch |
| Miêu Lĩnh và Động Én Đá, 2 tầng | dã ngoại, hang | 32–60 | Lính tuần trại, bò lông dài, hộ ấn, phu nhân, thổ ty | Kế hoạch |
| Khô Liên Động, 2 tầng | hang | 50–68 | Cứ điểm Tàn Liên: liên sứ, dơi độc, hộ pháp | Kế hoạch |

### 3.6 Tây nam xa (Đại Lý)

| Map | Loại | Cấp | Chủ đề quái | Trạng thái |
| --- | --- | --- | --- | --- |
| Điểm Thương Sơn | dã ngoại | 48–55 | Liên sứ, giáo đồ cuồng | Kế hoạch |
| Song Lưu Động, 2 tầng | hang | 48–52 | Thương thủ giáp bạc, tầng 2 là giáo đồ Tàn Liên | Kế hoạch |
| Ưng Sào Động | hang | 52–58 | Hang chim thú, boss gọi ra bằng vật phẩm | Kế hoạch |
| Liên Tâm Động, 2 tầng | hang | 64–70 | Tổng đàn Tàn Liên: người bị luyện độc, liên lão, thủ tọa | Kế hoạch |
| Rừng Tây Song Bản Nạp, bắc và nam | cốt truyện | 70–80 | Rừng nhiệt đới, boss cuối tuyến Đại Lý | Kế hoạch |

### 3.7 Tây bắc (Phượng Tường) và cuối game

| Map | Loại | Cấp | Chủ đề quái | Trạng thái |
| --- | --- | --- | --- | --- |
| Bắc Phượng Tường | dã ngoại | 68–72 | Vũ nữ Ba Tư, nữ chiến binh Tây Vực | Kế hoạch |
| Ngoài lăng Tần Thủy Hoàng và trong lăng | dã ngoại, hang | 85–90 | Kẻ trộm mộ, tượng binh mã sống dậy, tướng giữ mộ | Kế hoạch |
| Bách Thảo Cốc | dã ngoại | 90–94 | Võ sĩ và dũng sĩ Tây Hạ, lão y sư điên | Kế hoạch |
| Sa mạc mê cung | cốt truyện | 80+ | Tìm ảo ảnh theo chú ngữ | Kế hoạch |
| Dao Trì Động, 3 tầng | hang | 84–99 | Tiên nữ cầm tiêu, tỳ bà, dù, đàn, sáo, kiếm | Kế hoạch |
| Thiên Nhai Hải Giác | dã ngoại | 96 | Thiên binh | Kế hoạch |

Bộ tham chiếu không có quái cấp 71 tới 80. Game này lấp khoảng đó bằng tuyến Tinh Khư của chương 2 trong `the-gioi.md` (Thục đạo cơ quan, Nam Cương chướng khí), làm sau khi xong các vùng trên.

## 4. Mười bảy map của đợt này

### 4.1 Hình ảnh từng map (cho phần vẽ)

`Theme` quyết định cách `MapGen` rải vật cản; `Skin` là bộ hình vẽ đè lên. Bảng dưới mô tả thứ làm mỗi map khác các map cùng `Theme`.

| Map | `Theme` / `Skin` | Nền | Cây và vật | Điểm nhấn riêng | Màu sương |
| --- | --- | --- | --- | --- | --- |
| Hạnh Hoa Thôn | bamboo / thon | Đất nâu, bờ ruộng, lối đất nện | Cây hạnh nở hoa hồng trắng, hàng rào tre, đống rơm | Cối xay nước bỏ hoang ở chỗ boss, quán nước đầu thôn | Hồng nhạt buổi sớm |
| Long Tuyền Thôn | bamboo / thon | Đất đen lẫn xỉ sắt, suối cạn lát đá | Trúc, bễ lò, đống than, giá phơi kiếm | Lò kiếm có ống khói ở chỗ boss, bánh xe nước | Xám khói, ánh cam từ lò |
| Giang Tân Thôn | grave / thon_hoang | Đất xám, cỏ úa, vũng nước đọng | Nhà sập mái, cổng làng dán bùa vàng rách, giếng đá, mộ mới đắp | Từ đường treo lụa đỏ mục ở chỗ boss, bến đò gãy | Xanh rêu lạnh |
| Vân Mộng Trạch | bamboo / dam_lay | Bùn sẫm, vệt nước, lối đất hẹp | Lau sậy, rễ cây ngập, thuyền nan mục | Đàn tế trên cọc gỗ ở chỗ boss, đom đóm xanh | Vàng lục đục |
| Lương Sơn Bạc | bamboo / dam_lay | Bãi cát ven nước, lau trắng | Lau sậy cao, cọc rào quân doanh, thuyền nhỏ | Miếu hoang ven bạc, cờ vàng giả cắm lệch | Trắng bạc như hơi nước |
| Kiếm Các Thục Đạo | ridge / nui_da | Đá xám xanh, đường lát gỗ sát vách | Tùng mọc ngang vách, lan can dây xích | Cầu treo xích sắt ở chỗ boss, bia đá khắc chữ | Lam nhạt, mây dưới chân |
| Nhị Long Sơn | ridge / nui_da | Đất đỏ, đá cuội, lối mòn thợ săn | Thông, bẫy thú, giá phơi da | Hang hổ có xương thú, lều thợ săn lậu | Vàng chiều |
| Kiếm Môn Quan | ridge / bien_ai | Đất nện, đá tảng, vệt bánh xe | Tường ải, chòi canh, cọc rào nhọn, xe lương đổ | Cổng ải hai vách dựng đứng, cờ Tống treo ngược | Nâu bụi |
| Vũ Di Sơn | ridge / nui_da | Đá đỏ son, nương trà bậc thang | Bụi trà, tùng, suối chín khúc | Gốc tùng ba ngọn, hố đào dở | Trắng sữa |
| Nhạn Môn Quan | ridge / bien_ai | Đất vàng khô, tuyết vụn trong khe | Tường ải đổ, lều quân, giá giáo, đống lửa tàn | Cổng quân doanh bỏ ngỏ, bên kia là cờ lam lục của Liêu | Xám gió bấc |
| Thanh Thành Sơn | bamboo / chưa có | Rêu xanh, bậc đá | Trúc cao, cổ thụ, tơ nhện giăng | Đạo quán bỏ hoang, cửa Thiên Sư Động bị lấp | Lục đậm |
| Đông Hải Hải Tân | bamboo / bo_bien | Cát trắng, vệt sóng, đá ngầm | Dừa nước, lưới phơi, xác thuyền | Bãi giam có lồng tre, thuyền đen neo ngoài xa | Lam sáng, bọt trắng |
| Phong Đô Quỷ Thành | grave / quy_thanh | Đá đen lát phố, vệt tro giấy | Cột đèn hồn xanh, sạp chợ không người, bia đá | Cổng Quỷ Môn không cánh, ngai dưới chân tượng | Tím đen, đèn xanh |
| Đại Thảo Nguyên | ridge / thao_nguyen | Cỏ vàng lục trải rộng, ít vật cản | Lều tròn, cọc buộc ngựa, đống phân khô | Trướng vàng ở chỗ boss, bãi chợ ngựa | Vàng nhạt, trời rất rộng |

### 4.2 Bãi quái

Mỗi dòng "bãi" trong dữ liệu được `World.Enlarge` lặp ba lần liền nhau, nên trong game mỗi map có 27 tới 30 bãi, mỗi bãi 6 con.

| Map | Bãi (quái và cấp, từ cửa vào ra xa) | Boss |
| --- | --- | --- |
| Hạnh Hoa Thôn | Lưu manh 8, Lưu manh 9, Côn đồ 10, Sói đất 11, Bọ giáp sắt 12, Sói đất 13, Côn đồ 14, Lợn lòi 15, Bọ giáp sắt 16, Lợn lòi 17 | Hàn Nha Mật Sứ 19, hồi sinh 150 giây |
| Long Tuyền Thôn | Cáo lửa 18, Cáo lửa 19, Kẻ trộm ngọc 20, Cáo lửa 21, Kẻ trộm ngọc 22, Thảo khấu 23, Thảo khấu cung thủ 24, Thảo khấu 25, Thảo khấu cung thủ 26, Thảo khấu 27 | Thiết Tí Khấu Vương 28, hồi sinh 170 giây |
| Giang Tân Thôn | Hủ thi 21, Hủ thi 23, Hủ thi 25, Hành thi 27, Hành thi 29, Vong hồn 31, Hành thi 33, Vong hồn 35, Âm hồn 37, Âm hồn 39 | Quỷ Tân Nương 41, hồi sinh 220 giây |
| Vân Mộng Trạch | Rắn nước đầm 33, Rắn nước đầm 34, Thủy khấu 35, Bọ cạp đầm 36, Thủy khấu 37, Bọ cạp đầm 38, Tàn Liên đao khách 38, Tàn Liên đao khách 39, Tàn Liên đao khách 40 | Chướng Khí Đàn Chủ 42, hồi sinh 200 giây |
| Lương Sơn Bạc | Lâu la giả danh 34, Lâu la giả danh 36, Lâu la giả danh 38, Quan binh 40, Quan binh 42, Quan binh 44, Cảm tử quân 45, Mật thám 46, Cảm tử quân 47 | Giả Toàn Phong 49, hồi sinh 210 giây |
| Kiếm Các Thục Đạo | Đao khách nón tre 36, Sói núi Thục 36, Đao khách nón tre 37, Cuồng kiếm khách 38, Sói núi Thục 38, Cuồng kiếm khách 39, Đao khách nón tre 40, Thiết Diêu thám tử 41, Cuồng kiếm khách 41, Thiết Diêu thám tử 42 | Đoạn Kiều Thiết Diêu 44, hồi sinh 200 giây |
| Nhị Long Sơn | Sói đói 38, Sói đói 39, Thợ săn lậu cầm cung 41, Sói đói 42, Hổ vàng 43, Thợ săn lậu cầm cung 44, Hổ vàng 45, Thợ săn lậu cầm chĩa 46, Thợ săn lậu cầm chĩa 47, Hổ vàng 48 | Kim Tình Hổ Vương 50, hồi sinh 210 giây |
| Kiếm Môn Quan | Đao khách thuê 39, Đao khách thuê 40, Đao khách thuê 41, Lính giả áo Tống 43, Lính giả áo Tống 44, Tử sĩ khăn đỏ 45, Lính giả áo Tống 45, Tử sĩ khăn đỏ 46, Đao khách hoang mạc 48, Đao khách hoang mạc 49 | Thiết Diêu Thống Lĩnh 51, hồi sinh 220 giây |
| Vũ Di Sơn | Cáo bạc 40, Rắn lục núi 41, Cáo bạc 42, Kẻ đào trộm 42, Rắn lục núi 43, Kẻ đào trộm 44, Trà tặc 44, Trà tặc 45, Trà tặc 46 | Ngân Sương Hồ Chúa 48, hồi sinh 200 giây |
| Nhạn Môn Quan | Liêu cung binh 42, Lính đào ngũ 43, Liêu đao binh 44, Lính đào ngũ 45, Liêu đao binh 46, Liêu cung binh 47, Liêu đao binh 48, Liêu thương binh 49, Liêu thương binh 50, Liêu thương binh 52 | Thiết Lang Tiên Phong 54, hồi sinh 240 giây |
| Thanh Thành Sơn | Tà kiếm khách 50, Tà kiếm khách 51, Nhện rừng trúc 52, Tà kiếm khách 53, Nhện rừng trúc 54, Đạo sĩ lạc đạo 55, Nhện rừng trúc 56, Đạo sĩ lạc đạo 57, Trùng giáp 59, Trùng giáp 61 | Thiên Túc Trùng Mẫu 63, hồi sinh 260 giây |
| Đông Hải Hải Tân | Cua đá bãi triều 52, Cua đá bãi triều 54, Thủy tặc 55, Thủy tặc 56, Cua đá bãi triều 57, Thủy tặc 58, Lãng khách Đông Doanh 60, Lãng khách Đông Doanh 62, Hải khấu Đông Doanh 64, Hải khấu Đông Doanh 66 | Hắc Triều Thuyền Chủ 68, hồi sinh 280 giây |
| Phong Đô Quỷ Thành | Xích tiểu quỷ 53, Quỷ sai cầm chĩa 54, Xích tiểu quỷ 56, Quỷ sai cầm chĩa 58, Lam trảo quỷ 60, Lam trảo quỷ 62, Oán nữ 64, Oán nữ 66, Ác quỷ sừng đỏ 67, Ác quỷ sừng đỏ 68 | Quỷ Soái Vô Diện 70, hồi sinh 300 giây |
| Đại Thảo Nguyên | Sói thảo nguyên 55, Sói thảo nguyên 56, Mã tặc 57, Sói thảo nguyên 58, Mã tặc 59, Cung thủ du mục 60, Cung thủ du mục 61, Võ sĩ du mục 62, Võ sĩ du mục 63, Võ sĩ du mục 64 | Kim Trướng Lang Tướng 66, hồi sinh 280 giây |

## 5. Chưa chốt và để đợt sau

- **Đông Đô và Biện Kinh.** `the-gioi.md` mục 4 gọi kinh thành là Đông Đô ở ven biển; đợt này dùng Biện Kinh theo khung Bắc Tống. Đề xuất coi "Đông Đô" là cách giang hồ gọi Biện Kinh (trong sử, Biện Kinh có tên Đông Kinh) và bỏ chữ "ven biển". Chủ dự án cần chốt.
- **Đồ thị cửa nối map.** Hiện mọi map đi bằng Thần hành. Khi có cửa nối, thứ tự "sát cổng, rồi xa dần" ở mục 3 là thứ tự nối: ví dụ Biện Kinh nối cổng nam với Hạnh Hoa Thôn, cổng đông với Nhị Long Sơn rồi Lương Sơn Bạc, cổng bắc với Nhạn Môn Quan rồi Đại Thảo Nguyên.
- **Hang nhiều tầng** cần `Kind = "dong"` và cửa hang đặt trong map mặt đất.
- **Thanh Thành Sơn chưa có `Skin`**, đang dùng hình rừng trúc mặc định.
- **Dải cấp lệch.** Kiếm Các (36–42), Vũ Di (40–46) hẹp nên bãi tăng cấp chậm; Giang Tân (21–40) rộng nên mỗi bãi cách nhau hai cấp.
