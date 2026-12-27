# Nhiệm vụ của thế giới mở rộng

Tài liệu này mô tả hệ thống nhiệm vụ nối thêm từ cấp 10, lấy cấu trúc của bộ tham chiếu (`docs/tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md`, `08-nhiem-vu-the-gioi.md`) làm chuẩn. Phần chung ở [the-gioi-v2.md](the-gioi-v2.md); hệ thống nhiều bước và chương 1 ở [nhiem-vu.md](nhiem-vu.md). Dữ liệu của đợt này là `QuestsV2.QUESTS` trong `Assets/Game/Core/Data/QuestsV2.cs` (45 nhiệm vụ) và các NPC trong `WorldV2.NPCS` (42 người).

## 1. Phân loại

| Loại | Mẫu ở bộ tham chiếu | Trong game này | Lặp | Trạng thái |
| --- | --- | --- | --- | --- |
| Tân thủ | Chuỗi cấp 1 tới 10 đi thăm các chủ tiệm | Chính tuyến chương 1 ở Lạc Hà Trấn (`main`, 26 hồi), giữ nguyên | Không | Đã có |
| Cốt truyện theo chuỗi | Ba bức thư, quỷ thành, chiến trường biên ải, các tuyến xa | Dòng `arc`: bảy chuỗi, nối bằng `After`, gom theo `Arc` | Không | **Đợt này** 33 nhiệm vụ |
| Thế giới theo thành | Việc ngắn ở từng thành, độc lập, thưởng ít | Dòng `world`: mỗi thành bốn việc, dẫn tới map hợp cấp của thành đó | Không | **Đợt này** 12 nhiệm vụ |
| Nhập môn | Gia nhập phái | Hồi "Chọn đường" của chương 1 | Không | Đã có |
| Truy nã | Sát thủ, săn mục tiêu | Bổ đầu Hàn Thiết ở Lạc Hà Trấn | Có | Đã có, chưa mở ở thành mới |
| Sư môn | Việc ngẫu nhiên của phái, đổi điểm sư môn | Việc của sứ giả môn phái ở chỗ đứng `su_gia` mỗi thành, gieo theo cấp (mục 6) | Có, 20 việc mỗi ngày | Đã có (19/12/2026); cửa hàng điểm sư môn để đợt sau |
| Thương hội | Giao vật liệu cho chủ thương hội | Việc của tiêu cục ở chỗ đứng `tieu_cuc`, trả bằng tiền và tinh thiết | Có | Để đợt sau |
| Sứ giả | Việc hằng ngày cấp cao trong một cảnh riêng | Việc hằng ngày của Tịch Phong từ cấp 60, mỗi ngày năm lần | Có | Để đợt sau |

Thưởng đặt sẵn trong dữ liệu. Việc thế giới cho 10% kinh nghiệm một cấp ở cấp nhận, nửa tiền của chuỗi và 3 bình thuốc. Việc trong chuỗi cho 25% (chỉ gặp người), 30% (thường), 40% (nhiều bước, có thủ lĩnh) hoặc 60% (có boss map), cùng tiền, tinh thiết, 10 bình thuốc như chính tuyến; việc cuối chuỗi và việc có boss thưởng thêm một món đồ phẩm 2 hoặc 3. Số kinh nghiệm tính bằng bản sao của `World.XpNeed` trong `QuestsV2.Need`, nên đổi đường cong ở `World.cs` thì phải sửa cả hai nơi.

## 2. Bảng đổi tên

Quy tắc ở `the-gioi-v2.md` mục 1: địa danh có thật, nhân vật lịch sử và nhân vật văn học cổ giữ tên; tên do game tham chiếu đặt riêng thì thay bằng tên của game này và gắn vào lore sẵn có.

**Giữ nguyên:** Biện Kinh, Thành Đô, Tuyền Châu, Tương Dương, Dương Châu, Đại Lý, Phượng Tường, các tên núi, ải, thôn có thật; Khấu Chuẩn, Phạm Trọng Yêm, Xa Thái Quân, Dương Nghiệp (nhân vật lịch sử và truyện Dương gia tướng); Tống Giang, Chu Quý (Thủy Hử); Thiên Sư Động trên Thanh Thành Sơn (địa danh đạo giáo có thật).

### 2.1 Tổ chức và thế lực

| Ở bộ tham chiếu | Trong game này | Ghi chú lore |
| --- | --- | --- |
| Mạng lưới bí mật phe chính, bốn liên lạc viên | **Tịch Phong** | "Tịch Phong" là tên cả đường dây đưa tin của Võ Lâm Minh; mỗi thành có một người, Sứ giả ở Lạc Hà Trấn là một mắt xích |
| Tà giáo lửa xuyên suốt cấp 28 tới 80 | **Tàn Liên**, dư đảng Huyết Liên Giáo | Sau chương 1 chúng mang mấy trang sổ bị xé của Tần Uyên chạy về tây nam, đem bán cho kẻ trả giá cao nhất; dấu hiệu là cánh sen khô |
| Cấp bậc tà giáo: ba bậc giáo đồ, đao khách, sứ giả, hộ pháp, trưởng lão, đại trưởng lão | Bạch Liên đồ, Hắc Liên đồ, Xích Liên đồ, Tàn Liên đao khách, Liên sứ, hộ pháp, Liên lão, Thủ tọa | Đợt này mới có đao khách (`liendao`) và một đàn chủ (`danchu`) |
| Bốn boss của tà giáo đặt theo một bộ tên Phật giáo | Tứ Liên sứ: Căn sứ, Diệp sứ, Hoa sứ, Tâm sứ | Đặt theo bốn phần của cây sen; để đợt sau |
| Tổ chức gián điệp Tây Hạ | **Thiết Diêu Ty** | Lấy ý từ đội kỵ binh Thiết Diêu Tử có thật của Tây Hạ; dấu hiệu là chim ưng sắt |
| Giáo phái của kẻ lạ mặt người Liêu | Gộp vào Tàn Liên | Mật sứ Liêu mang thư niêm sen khô, tức là Liêu đang mua sổ của Tàn Liên |
| Cướp biển gọi theo tên nước | Lãng khách Đông Doanh, hải khấu Đông Doanh | |
| Doanh trại phía Liêu | Kim Trướng Bộ | Để đợt sau |

### 2.2 Nhân vật

| Vai ở bộ tham chiếu | Trong game này | Ở đâu |
| --- | --- | --- |
| Ông lão dẫn tân thủ, người trao ba bức thư ở kinh thành | Sứ giả Tịch Phong (sẵn có) và **Tiên sinh Lục Vãn Chu**, người kể chuyện ở tửu lầu | Lạc Hà Trấn, Biện Kinh |
| Liên lạc viên ở cổng thôn ma, người điều phối tuyến Thục | **Thầy bói Cát Vô Ngôn** | Thành Đô |
| Liên lạc viên thử thách rồi kết nạp người chơi | **Thuyền nương Lam Thất Nương** | Tuyền Châu |
| Liên lạc viên ở Tương Dương | Thầy đồ Từ Mặc Hiên | Kế hoạch |
| Người nhận thư ở Tuyền Châu | **Đề cử Thạch Vọng Hải**, quan coi Thị bạc ty | Tuyền Châu |
| Ông lang bị bắt và cháu gái | Tang lão lang trung và **cô hái thuốc Tang Hạnh Nhi** | Biện Kinh |
| Kẻ lạ mặt người Liêu | **Hàn Nha Mật Sứ** (boss Hạnh Hoa Thôn) | Hạnh Hoa Thôn |
| Người báo tin ở Kiếm Môn Quan | **Giáo úy Mạnh Thiết Quan** | Thành Đô |
| Trùm gián điệp dưới cầu treo | **Đoạn Kiều Thiết Diêu** (boss Kiếm Các) | Kiếm Các |
| Kiếm khách chặn Thục đạo | **Cuồng kiếm Lệ Thu Hàn** (thủ lĩnh) | Kiếm Các |
| Nữ gián điệp ở sơn trang, hồ ly chín đuôi | Kim Tước phu nhân, Bạch Hồ nương tử | Kế hoạch |
| Chủ mưu trộm ngọc | **Tay buôn ngọc Kim Bất Hoán** (thủ lĩnh) | Long Tuyền Thôn |
| Kẻ bắt cóc và vợ chồng bị hại | Hải khấu của **Hắc Triều Thuyền Chủ**; vợ chồng **Tiêu đầu Viên Trấn Hải** | Đông Hải, Tuyền Châu |
| Ba đầu lĩnh hiện ra trong miếu | **Đầu lĩnh mạo danh** và **Giả Toàn Phong**: bọn giả danh hảo hán | Lương Sơn Bạc |
| Sư thái, tôn giả, chân nhân giữ ba thánh vật | **Sư thái Tĩnh Nguyệt** (Nga Mi), **Hòa thượng Giới Sân** (Thiếu Lâm), **Đạo trưởng Thanh Hư** (Võ Đang) | Thành Đô, Biện Kinh, Tuyền Châu |
| Tướng quỷ giữ thành, lão tổ cấp 90 | **Quỷ Soái Vô Diện**; lão tổ ở Thiên Sư Động chưa đặt tên | Phong Đô; kế hoạch |
| Tiểu nhị, khách giang hồ, thị lang mở tuyến biên ải | **Tiểu nhị A Tứ**, **Thị lang Đỗ Thủ Chính** | Biện Kinh |
| Người dẫn đường ở thảo nguyên | **Lái ngựa Hồ Bất Quy** | Biện Kinh |
| Phò mã người Hán bên Liêu | "Phò mã họ Mộc", chỉ xuất hiện qua một lá thư | Tích Tứ lang trong truyện Dương gia tướng |
| Thừa tướng giao việc dán chiếu thư | **Sư gia Thôi Văn Bút** | Biện Kinh |
| Nhà giàu phát chẩn, người làm thuê nhờ diệt thỏ | **Viên ngoại Phúc Mãn Đường**, **Tiểu nhị A Mãn** | Thành Đô |

### 2.3 Vật phẩm và boss

| Ở bộ tham chiếu | Trong game này |
| --- | --- |
| Rượu xương sói | Rượu thuốc xương sói đất (bước thu "Xương sói đất") |
| Vật dò đường bằng côn trùng | Hương dẫn lộ, chế từ "Trứng bọ giáp" |
| Bùa phá ma | Trấn Thi Phù |
| Kim đơn của ni cô, tràng hạt của tăng, linh phù của đạo sĩ | Tịnh Liên Đan, Bồ Đề Niệm Châu, Thái Ất Trấn Phù |
| Huy chương của tổ chức gián điệp | Thẻ bài Thiết Diêu |
| Bản đồ bày trận | Bản vẽ bố phòng |
| Thẻ gỗ, lệnh thông quan, quân phục | Thẻ gỗ doanh trại, Thẻ thông quan bằng xương, Quân phục Tống |
| Boss hổ vàng | Kim Tình Hổ Vương |
| Boss sâu chúa | Thiên Túc Trùng Mẫu |
| Các loại quỷ Phong Đô | Xích tiểu quỷ, Quỷ sai cầm chĩa, Lam trảo quỷ, Oán nữ, Ác quỷ sừng đỏ |
| Tên các hang | Xem `ban-do-v2.md` mục 3 |

## 3. Các chuỗi cốt truyện

Mạch chung: sau chương 1, mấy trang sổ bị xé của Tần Uyên (cách đúc Lõi Luân Hồi từ chân khí người sống) rơi vào tay dư đảng Tàn Liên. Chúng không đủ sức dùng nên đem bán. Người mua là hai nước ngoài ải và một kẻ muốn sống mãi. Tịch Phong lần theo từng trang, và người chơi là chân chạy mới của đường dây.

| Chuỗi | Cấp | Đi qua | Diễn biến | Cú lật |
| --- | --- | --- | --- | --- |
| **Lên kinh** | 10 | Lạc Hà Trấn, Biện Kinh, Hạnh Hoa Thôn | Sứ giả giao thư tiến cử; Lục Vãn Chu thử người bằng việc giữ hòm thư; trao ba phong thư | "Tịch Phong" không phải tên người mà là tên đường dây |
| **Ba phong thư: Thành Đô** | 12–38 | Hạnh Hoa Thôn, Thành Đô, Giang Tân Thôn, Kiếm Các | Rượu thuốc cho lính gác; nạn dân kể chuyện xác đi; bùa bị cắt; lập đàn siêu độ; cô dâu trong từ đường; kiếm khách chặn Thục đạo | Giang Tân Thôn là chỗ Tàn Liên thử thuật gọi xác bằng huyết liên thạch; kiếm khách không nhận tiền mà bị giữ người thân |
| **Ba phong thư: Biện Kinh** | 10–48 | Hạnh Hoa Thôn, ba thành, Kiếm Môn Quan, Kiếm Các | Lưu manh có người thuê; cứu ông lang, hạ mật sứ; báo tin ba thành; lính giữ ải là giả; ba thủ lĩnh; kẻ giữ cầu treo | Mật sứ Liêu mang thư niêm sen khô; lính trên ải mặc giáp của người đã chết; món hàng ở cầu treo là ba trang sổ của Tần Uyên |
| **Ba phong thư: Tuyền Châu** | 19–59 | Long Tuyền Thôn, Vân Mộng Trạch, Vũ Di Sơn, Đông Hải | Ngọc cống bị đập bán lẻ; thử thách cáo lửa và được kết nạp; thảo khấu chiếm lò kiếm; nửa tấm bản đồ; đào kho báu; cứu người ở bãi giam | Ngọc chỉ là vỏ, sắt Long Tuyền chảy ra biển mới là hàng thật; Tàn Liên cũng tìm kho báu vì cần tiền |
| **Quỷ thành** | 27–66 | Giang Tân Thôn, ba miếu ở ba thành, Nhị Long Sơn, Vũ Di Sơn, Phong Đô | Bùa cũ; luyện Tịnh Liên Đan; xin tràng hạt và lá phù; đi hai vòng thắp đèn trấn; hạ Quỷ Soái | Quỷ Soái không tự dậy; thẻ sen khô dưới ngai chỉ tới một lão tổ ở Thiên Sư Động, tức đích cuối của tuyến này còn ở đợt sau |
| **Khói lửa biên ải** | 42–62 | Nhị Long Sơn, Nhạn Môn Quan, Đại Thảo Nguyên | Quà ra mắt Thị lang; thu thẻ gỗ của lính đào ngũ; lấy thẻ thông quan và quân phục; thấy dân du mục chạy loạn; lá thư của phò mã họ Mộc | Lính bỏ ải vì lương bị cắt từ kinh thành; người viết thư xin hai bên đừng đánh là con trai Xa Thái Quân. Chuỗi dừng ở lời báo trước việc chọn phe |
| **Lương Sơn** | 35–46 | Biện Kinh, Lương Sơn Bạc | Cờ hiệu giả; đầu lĩnh trong miếu; thư tay của Đô giám | Bọn cướp mang cờ Lương Sơn do chính viên Đô giám vây trại thuê, để xin thêm quân và lương |

Ba nhánh của "Ba phong thư" nhận sau `lk2` và làm theo thứ tự nào cũng được. "Quỷ thành", "Khói lửa biên ải" và "Lương Sơn" không cần chuỗi nào trước, chỉ cần đủ cấp. Tống Giang không đứng trong game; Chủ quán Chu Quý ở Biện Kinh truyền lời thay.

## 4. Nhiệm vụ của đợt này

Cột "Thưởng" ghi kinh nghiệm kèm phần trăm của một cấp ở cấp nhận. Người giao cũng là người nhận trả. Bước "gặp" cần NPC đứng trong thành; bước ở map ngoài đặt quanh bãi quái có tên trong dữ liệu.

**Lên kinh**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `lk1` | Thư tiến cử | 10 | Sứ giả Tịch Phong | – | Gặp Vệ binh cổng nam ở Biện Kinh; Gặp Tiên sinh Lục Vãn Chu ở Biện Kinh | 10.316 kinh nghiệm (25%), 680 đồng |
| `lk2` | Ba phong thư | 10 | Tiên sinh Lục Vãn Chu | `lk1` | Hạ 15 Lưu manh ở Hạnh Hoa Thôn; Điều tra 2 Hòm thư bị cạy ở Hạnh Hoa Thôn | 12.380 kinh nghiệm (30%), 680 đồng |

**Ba phong thư: Thành Đô**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `td1` | Rượu xương sói | 12 | Tri phủ Phạm Trọng Yêm | `lk2` | Thu 10 Xương sói đất từ Sói đất ở Hạnh Hoa Thôn (rơi 35%); Gặp Dược sư Đường Tiểu Uyển ở Thành Đô | 21.540 kinh nghiệm (30%), 800 đồng |
| `td2` | Người từ Giang Tân | 21 | Thầy bói Cát Vô Ngôn | `td1` | Gặp Nạn dân Lão Trương ở Thành Đô; Tới Cổng thôn Giang Tân ở Giang Tân Thôn; Hạ 30 Hủ thi ở Giang Tân Thôn | 82.095 kinh nghiệm (30%), 1340 đồng |
| `td3` | Bùa rách | 27 | Thầy bói Cát Vô Ngôn | `td2` | Hạ 30 Hành thi ở Giang Tân Thôn; Thu 8 Bùa trấn thi rách từ Hành thi ở Giang Tân Thôn (rơi 30%); Điều tra 3 Giếng làng ở Giang Tân Thôn; Gặp Sư thái Tĩnh Nguyệt ở Thành Đô | 178.220 kinh nghiệm (40%), 1700 đồng |
| `td4` | Bàn siêu độ | 31 | Thầy bói Cát Vô Ngôn | `td3` | Thu 10 Tro cốt vô chủ từ Vong hồn ở Giang Tân Thôn (rơi 30%); Canh Bàn siêu độ qua 3 đợt Vong hồn; Hạ Vong hồn ông từ ở Giang Tân Thôn | 248.094 kinh nghiệm (40%), 1940 đồng |
| `td5` | Cô dâu không về | 37 | Thầy bói Cát Vô Ngôn | `td4` | Tới Từ đường họ Giang ở Giang Tân Thôn; Hạ Quỷ Tân Nương ở Giang Tân Thôn; Điều tra Kiệu hoa mục ở Giang Tân Thôn | 536.624 kinh nghiệm (60%), 2300 đồng, đồ phẩm 2 |
| `td6` | Cuồng kiếm trên Thục đạo | 38 | Tri phủ Phạm Trọng Yêm | `td5` | Hạ 30 Đao khách nón tre ở Kiếm Các Thục Đạo; Hạ 25 Cuồng kiếm khách ở Kiếm Các Thục Đạo; Hạ Cuồng kiếm Lệ Thu Hàn ở Kiếm Các Thục Đạo | 369.798 kinh nghiệm (40%), 2360 đồng, đồ phẩm 3 |

**Ba phong thư: Biện Kinh**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `bk1` | Lưu manh có chủ | 10 | Tể tướng Khấu Chuẩn | `lk2` | Gặp Xa Thái Quân ở Biện Kinh; Hạ 20 Côn đồ ở Hạnh Hoa Thôn; Thu 5 Tờ khai điểm chỉ từ Côn đồ ở Hạnh Hoa Thôn (rơi 35%) | 12.380 kinh nghiệm (30%), 680 đồng |
| `bk2` | Ông lang mất tích | 16 | Cô hái thuốc Tang Hạnh Nhi | `bk1` | Thu 8 Trứng bọ giáp từ Bọ giáp sắt ở Hạnh Hoa Thôn (rơi 35%); Điều tra 3 Vệt hương dẫn lộ ở Hạnh Hoa Thôn; Hạ Hàn Nha Mật Sứ ở Hạnh Hoa Thôn | 98.133 kinh nghiệm (60%), 1040 đồng, đồ phẩm 2 |
| `bk3` | Thư niêm sen khô | 20 | Tể tướng Khấu Chuẩn | `bk2` | Gặp Tiên sinh Lục Vãn Chu ở Biện Kinh; Gặp Thầy bói Cát Vô Ngôn ở Thành Đô; Gặp Thuyền nương Lam Thất Nương ở Tuyền Châu | 62.559 kinh nghiệm (25%), 1280 đồng |
| `bk4` | Ải có nội gian | 42 | Tể tướng Khấu Chuẩn | `bk3` | Hạ 30 Đao khách thuê ở Kiếm Môn Quan; Thu 8 Bản vẽ bố phòng từ Lính giả áo Tống ở Kiếm Môn Quan (rơi 30%); Gặp Giáo úy Mạnh Thiết Quan ở Thành Đô | 308.405 kinh nghiệm (30%), 2600 đồng |
| `bk5` | Ba thủ lĩnh | 47 | Tể tướng Khấu Chuẩn | `bk4` | Hạ Bách phu trưởng áo Tống ở Kiếm Môn Quan; Hạ Thủ lĩnh tử sĩ ở Kiếm Môn Quan; Hạ Thủ lĩnh đao khách hoang mạc ở Kiếm Môn Quan; Điều tra 2 Hòm lệnh tiễn ở Kiếm Môn Quan | 452.572 kinh nghiệm (40%), 2900 đồng |
| `bk6` | Cầu treo cuối đạo | 48 | Tể tướng Khấu Chuẩn | `bk5` | Thu 10 Thẻ bài Thiết Diêu từ Thiết Diêu thám tử ở Kiếm Các Thục Đạo (rơi 30%); Tới Cầu treo cuối đạo ở Kiếm Các Thục Đạo; Hạ Đoạn Kiều Thiết Diêu ở Kiếm Các Thục Đạo; Điều tra Ống đồng niêm sáp ở Kiếm Các Thục Đạo | 691.882 kinh nghiệm (60%), 2960 đồng, đồ phẩm 3 |

**Ba phong thư: Tuyền Châu**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `tc1` | Ngọc vỡ | 19 | Đề cử Thạch Vọng Hải | `lk2` | Thu 12 Mảnh ngọc vỡ từ Kẻ trộm ngọc ở Long Tuyền Thôn (rơi 35%); Hạ Tay buôn ngọc Kim Bất Hoán ở Long Tuyền Thôn; Điều tra Sổ sách buôn lậu ở Long Tuyền Thôn | 68.225 kinh nghiệm (30%), 1220 đồng |
| `tc2` | Thử gió | 20 | Thuyền nương Lam Thất Nương | `tc1` | Hạ 20 Cáo lửa ở Long Tuyền Thôn; Hạ Cáo già đuôi cháy ở Long Tuyền Thôn | 75.070 kinh nghiệm (30%), 1280 đồng |
| `tc3` | Lò kiếm bị chiếm | 24 | Đề cử Thạch Vọng Hải | `tc2` | Hạ 30 Thảo khấu ở Long Tuyền Thôn; Canh Kho sắt qua 3 đợt Thảo khấu; Hạ Thiết Tí Khấu Vương ở Long Tuyền Thôn | 207.762 kinh nghiệm (60%), 1520 đồng, đồ phẩm 2 |
| `tc4` | Nửa tấm bản đồ | 35 | Thuyền nương Lam Thất Nương | `tc3` | Hạ 25 Bọ cạp đầm ở Vân Mộng Trạch; Thu 6 Mảnh bản đồ ướt từ Thủy khấu ở Vân Mộng Trạch (rơi 25%); Điều tra 2 Thuyền nan mắc cạn ở Vân Mộng Trạch | 249.107 kinh nghiệm (30%), 2180 đồng |
| `tc5` | Kho báu Vũ Di | 42 | Thuyền nương Lam Thất Nương | `tc4` | Tới Gốc tùng ba ngọn ở Vũ Di Sơn; Điều tra 3 Hố đất mới lấp ở Vũ Di Sơn; Canh Rương đá qua 3 đợt Kẻ đào trộm | 411.207 kinh nghiệm (40%), 2600 đồng, đồ phẩm 3 |
| `tc6` | Sóng đen | 59 | Tiêu đầu Viên Trấn Hải | `tc5` | Hạ 40 Thủy tặc ở Đông Hải Hải Tân; Điều tra 3 Lồng tre trên bãi ở Đông Hải Hải Tân; Canh Bến thuyền con qua 4 đợt Thủy tặc; Hạ Lãng khách một tay ở Đông Hải Hải Tân | 533.395 kinh nghiệm (40%), 3620 đồng, đồ phẩm 3 |

**Quỷ thành**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `qt1` | Lời người chạy nạn | 27 | Nạn dân Lão Trương | – | Thu 10 Trấn Thi Phù cũ từ Hành thi ở Giang Tân Thôn (rơi 30%); Gặp Sư thái Tĩnh Nguyệt ở Thành Đô | 133.665 kinh nghiệm (30%), 1700 đồng |
| `qt2` | Tịnh Liên Đan | 37 | Sư thái Tĩnh Nguyệt | `qt1` | Thu 10 Đốm hồn hỏa từ Âm hồn ở Giang Tân Thôn (rơi 30%); Điều tra 4 Mộ phần vô chủ ở Giang Tân Thôn | 268.312 kinh nghiệm (30%), 2300 đồng |
| `qt3` | Tràng hạt và lá phù | 45 | Sư thái Tĩnh Nguyệt | `qt2` | Gặp Hòa thượng Giới Sân ở Biện Kinh; Hạ 30 Sói đói ở Nhị Long Sơn; Gặp Đạo trưởng Thanh Hư ở Tuyền Châu; Thu 8 Chu sa núi từ Kẻ đào trộm ở Vũ Di Sơn (rơi 30%); Gặp Đạo trưởng Thanh Hư ở Tuyền Châu | 432.988 kinh nghiệm (40%), 2780 đồng |
| `qt4` | Hai vòng quanh thành quỷ | 58 | Sư thái Tĩnh Nguyệt | `qt3` | Tới Cổng Quỷ Môn ở Phong Đô Quỷ Thành; Điều tra 4 Đèn trấn vòng một ở Phong Đô Quỷ Thành; Điều tra 4 Đèn trấn vòng hai ở Phong Đô Quỷ Thành; Canh Đàn trấn giữa chợ quỷ qua 4 đợt Quỷ sai cầm chĩa | 524.750 kinh nghiệm (40%), 3560 đồng |
| `qt5` | Quỷ Soái | 66 | Sư thái Tĩnh Nguyệt | `qt4` | Hạ Phó tướng sừng gãy ở Phong Đô Quỷ Thành; Hạ Quỷ Soái Vô Diện ở Phong Đô Quỷ Thành; Điều tra Ấn trấn dưới ngai ở Phong Đô Quỷ Thành | 1.079.049 kinh nghiệm (60%), 4040 đồng, đồ phẩm 3 |

**Khói lửa biên ải**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `ba1` | Rượu tiễn quân | 42 | Tiểu nhị A Tứ | – | Thu 5 Da hổ vàng từ Hổ vàng ở Nhị Long Sơn (rơi 25%); Gặp Thị lang Đỗ Thủ Chính ở Biện Kinh | 308.405 kinh nghiệm (30%), 2600 đồng |
| `ba2` | Thẻ gỗ doanh trại | 44 | Thị lang Đỗ Thủ Chính | `ba1` | Tới Cổng quân doanh ở Nhạn Môn Quan; Thu 10 Thẻ gỗ doanh trại từ Lính đào ngũ ở Nhạn Môn Quan (rơi 30%); Hạ 30 Liêu cung binh ở Nhạn Môn Quan | 320.079 kinh nghiệm (30%), 2720 đồng |
| `ba3` | Áo của hai bên | 48 | Xa Thái Quân | `ba2` | Thu 8 Thẻ thông quan bằng xương từ Liêu đao binh ở Nhạn Môn Quan (rơi 25%); Thu 8 Quân phục Tống từ Lính đào ngũ ở Nhạn Môn Quan (rơi 30%); Hạ Bách phu trưởng Liêu ở Nhạn Môn Quan | 461.255 kinh nghiệm (40%), 2960 đồng |
| `ba4` | Bên kia đồng cỏ | 57 | Lái ngựa Hồ Bất Quy | `ba3` | Hạ 40 Mã tặc ở Đại Thảo Nguyên; Tới Bãi chợ ngựa ở Đại Thảo Nguyên; Điều tra 3 Lều bỏ lại ở Đại Thảo Nguyên | 386.668 kinh nghiệm (30%), 3500 đồng |
| `ba5` | Trước giờ nổi trống | 62 | Lái ngựa Hồ Bất Quy | `ba4` | Hạ Sứ giả trướng vàng ở Đại Thảo Nguyên; Điều tra Bọc thư da dê ở Đại Thảo Nguyên; Gặp Xa Thái Quân ở Biện Kinh | 595.960 kinh nghiệm (40%), 3800 đồng, đồ phẩm 3 |

**Lương Sơn**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `ls1` | Cờ giả | 35 | Chủ quán Chu Quý | – | Hạ 30 Lâu la giả danh ở Lương Sơn Bạc; Thu 8 Cờ hiệu giả từ Lâu la giả danh ở Lương Sơn Bạc (rơi 30%) | 249.107 kinh nghiệm (30%), 2180 đồng |
| `ls2` | Đầu lĩnh trong miếu | 41 | Chủ quán Chu Quý | `ls1` | Tới Miếu hoang ven bạc ở Lương Sơn Bạc; Canh Miếu hoang qua 3 đợt Lâu la giả danh; Hạ Đầu lĩnh mạo danh ở Lương Sơn Bạc | 402.027 kinh nghiệm (40%), 2540 đồng |
| `ls3` | Kẻ thuê cờ | 46 | Chủ quán Chu Quý | `ls2` | Thu 6 Thư tay của Đô giám từ Mật thám ở Lương Sơn Bạc (rơi 25%); Hạ Giả Toàn Phong ở Lương Sơn Bạc | 664.689 kinh nghiệm (60%), 2840 đồng, đồ phẩm 2 |

**Nhiệm vụ thế giới**

| id | Tên | Cấp | Người giao | Sau | Các bước | Thưởng |
| --- | --- | --- | --- | --- | --- | --- |
| `w_bk1` | Dán cáo thị | 10 | Sư gia Thôi Văn Bút | – | Gặp Vệ binh cổng bắc ở Biện Kinh; Gặp Vệ binh cổng đông ở Biện Kinh; Gặp Vệ binh cổng nam ở Biện Kinh; Gặp Vệ binh cổng tây ở Biện Kinh | 4.127 kinh nghiệm (10%), 340 đồng |
| `w_bk2` | Giày thêu | 10 | Vệ binh cổng nam | – | Thu 10 Giày thêu từ Côn đồ ở Hạnh Hoa Thôn (rơi 40%) | 4.127 kinh nghiệm (10%), 340 đồng |
| `w_bk3` | Đuôi hổ cho Thái y viện | 42 | Sư gia Thôi Văn Bút | – | Thu 10 Đuôi hổ từ Hổ vàng ở Nhị Long Sơn (rơi 30%) | 102.802 kinh nghiệm (10%), 1300 đồng |
| `w_bk4` | Ngựa hay sói | 55 | Lái ngựa Hồ Bất Quy | – | Hạ 40 Sói thảo nguyên ở Đại Thảo Nguyên; Thu 8 Hàm thiếc ngựa từ Sói thảo nguyên ở Đại Thảo Nguyên (rơi 30%) | 123.918 kinh nghiệm (10%), 1690 đồng |
| `w_td1` | Phát chẩn | 12 | Viên ngoại Phúc Mãn Đường | – | Gặp Nạn dân Thím Lưu ở Thành Đô; Gặp Nạn dân A Ngưu ở Thành Đô; Gặp Nạn dân Lão Trương ở Thành Đô; Gặp Nạn dân Bà Tần ở Thành Đô | 7.180 kinh nghiệm (10%), 400 đồng |
| `w_td2` | Quán vắng | 22 | Tiểu nhị A Mãn | – | Thu 10 Móng hủ thi từ Hủ thi ở Giang Tân Thôn (rơi 35%) | 29.755 kinh nghiệm (10%), 700 đồng |
| `w_td3` | Đao mẻ nấu lại | 37 | Giáo úy Mạnh Thiết Quan | – | Thu 10 Lưỡi đại đao mẻ từ Đao khách nón tre ở Kiếm Các Thục Đạo (rơi 30%) | 89.437 kinh nghiệm (10%), 1150 đồng |
| `w_td4` | Tơ nhện Thanh Thành | 52 | Viên ngoại Phúc Mãn Đường | – | Hạ 40 Tà kiếm khách ở Thanh Thành Sơn; Thu 10 Tơ nhện rừng từ Nhện rừng trúc ở Thanh Thành Sơn (rơi 30%) | 121.805 kinh nghiệm (10%), 1600 đồng |
| `w_tc1` | Sắt Long Tuyền | 22 | Quản kho Kim Toán Bàn | – | Thu 10 Thỏi sắt Long Tuyền từ Thảo khấu ở Long Tuyền Thôn (rơi 35%) | 29.755 kinh nghiệm (10%), 700 đồng |
| `w_tc2` | Canh rắn | 33 | Bà bán canh Hải Tẩu | – | Thu 10 Thịt rắn nước từ Rắn nước đầm ở Vân Mộng Trạch (rơi 35%) | 72.075 kinh nghiệm (10%), 1030 đồng |
| `w_tc3` | Lông cáo bạc | 41 | Quản kho Kim Toán Bàn | – | Thu 10 Lông cáo bạc từ Cáo bạc ở Vũ Di Sơn (rơi 25%) | 100.507 kinh nghiệm (10%), 1270 đồng |
| `w_tc4` | Mai cua xanh | 52 | Bà bán canh Hải Tẩu | – | Hạ 40 Cua đá bãi triều ở Đông Hải Hải Tân; Thu 10 Mai cua xanh từ Cua đá bãi triều ở Đông Hải Hải Tân (rơi 30%) | 121.805 kinh nghiệm (10%), 1600 đồng |

### NPC của ba thành

| id | Tên | Thành | Chỗ đứng | Vai |
| --- | --- | --- | --- | --- |
| `bk_duocsu` | Dược sư Hồ Tế Sinh | Biện Kinh | `duoc_diem` | doctor: Mua thuốc |
| `bk_thoren` | Thợ rèn Lỗ Đại Chùy | Biện Kinh | `binh_khi` | smith: Cường hóa, phân giải |
| `bk_thuongnhan` | Thương nhân Tiền Vạn Quán | Biện Kinh | `tap_hoa` | merchant: Bán đồ |
| `bk_xaphu` | Xa phu Lão Mã | Biện Kinh | `xa_phu` | xaphu: Thần hành |
| `khauchuan` | Tể tướng Khấu Chuẩn | Biện Kinh | `nha_mon` | quest: Chuỗi Ba phong thư: Biện Kinh |
| `xathaiquan` | Xa Thái Quân | Biện Kinh | `vo_su` | quest: Chuỗi Khói lửa biên ải |
| `lucvanchu` | Tiên sinh Lục Vãn Chu | Biện Kinh | `tuu_lau` | quest: Liên lạc viên Tịch Phong |
| `thoivanbut` | Sư gia Thôi Văn Bút | Biện Kinh | `bang_cao_thi` | quest: Việc của phủ doãn |
| `bk_vb_bac` | Vệ binh cổng bắc | Biện Kinh | `cong_bac` | quest: Canh cổng |
| `bk_vb_nam` | Vệ binh cổng nam | Biện Kinh | `cong_nam` | quest: Canh cổng, dẹp côn đồ |
| `bk_vb_dong` | Vệ binh cổng đông | Biện Kinh | `cong_dong` | quest: Canh cổng |
| `bk_vb_tay` | Vệ binh cổng tây | Biện Kinh | `cong_tay` | quest: Canh cổng |
| `tanghanhnhi` | Cô hái thuốc Tang Hạnh Nhi | Biện Kinh | `hem_1` | quest: Tìm ông nội mất tích |
| `chuquy` | Chủ quán Chu Quý | Biện Kinh | `hem_2` | quest: Chuỗi Lương Sơn |
| `bk_tieunhi` | Tiểu nhị A Tứ | Biện Kinh | `quang_truong_1` | quest: Chuyện nghe ở tửu lầu |
| `thilang` | Thị lang Đỗ Thủ Chính | Biện Kinh | `quang_truong_2` | quest: Việc Binh bộ |
| `hobatquy` | Lái ngựa Hồ Bất Quy | Biện Kinh | `quang_truong_3` | quest: Chuyện bên kia ải |
| `gioisan` | Hòa thượng Giới Sân | Biện Kinh | `mieu` | quest: Tăng Thiếu Lâm vân du |
| `td_duocsu` | Dược sư Đường Tiểu Uyển | Thành Đô | `duoc_diem` | doctor: Mua thuốc |
| `td_thoren` | Thợ rèn Mạnh Hỏa Lô | Thành Đô | `binh_khi` | smith: Cường hóa, phân giải |
| `td_thuongnhan` | Thương nhân Cẩm Tứ Nương | Thành Đô | `tap_hoa` | merchant: Bán đồ |
| `td_xaphu` | Xa phu Thục Lão Tam | Thành Đô | `xa_phu` | xaphu: Thần hành |
| `phamtrongyem` | Tri phủ Phạm Trọng Yêm | Thành Đô | `nha_mon` | quest: Chuỗi Ba phong thư: Thành Đô |
| `catvongon` | Thầy bói Cát Vô Ngôn | Thành Đô | `quang_truong_1` | quest: Liên lạc viên Tịch Phong |
| `tinhnguyet` | Sư thái Tĩnh Nguyệt | Thành Đô | `mieu` | quest: Chuỗi Quỷ thành |
| `td_nd_nam` | Nạn dân Lão Trương | Thành Đô | `cong_nam` | quest: Người Giang Tân Thôn chạy nạn |
| `td_nd_bac` | Nạn dân Thím Lưu | Thành Đô | `cong_bac` | quest: Người chạy nạn |
| `td_nd_dong` | Nạn dân A Ngưu | Thành Đô | `cong_dong` | quest: Người chạy nạn |
| `td_nd_tay` | Nạn dân Bà Tần | Thành Đô | `cong_tay` | quest: Người chạy nạn |
| `phucvien` | Viên ngoại Phúc Mãn Đường | Thành Đô | `quang_truong_2` | quest: Việc thiện, việc buôn |
| `manhthietquan` | Giáo úy Mạnh Thiết Quan | Thành Đô | `vo_su` | quest: Người của ải Kiếm Môn |
| `td_tieunhi` | Tiểu nhị A Mãn | Thành Đô | `tuu_lau` | quest: Chuyện nghe ở tửu lầu |
| `tc_duocsu` | Dược sư Lâm Bạch Truật | Tuyền Châu | `duoc_diem` | doctor: Mua thuốc |
| `tc_thoren` | Thợ rèn Âu Thiết Mao | Tuyền Châu | `binh_khi` | smith: Cường hóa, phân giải |
| `tc_thuongnhan` | Thương nhân Bồ La Tân | Tuyền Châu | `tap_hoa` | merchant: Bán đồ |
| `tc_xaphu` | Xa phu Trần Thuận Phong | Tuyền Châu | `xa_phu` | xaphu: Thần hành |
| `thachvonghai` | Đề cử Thạch Vọng Hải | Tuyền Châu | `nha_mon` | quest: Chuỗi Ba phong thư: Tuyền Châu |
| `lamthatnuong` | Thuyền nương Lam Thất Nương | Tuyền Châu | `quang_truong_1` | quest: Liên lạc viên Tịch Phong |
| `thanhhu` | Đạo trưởng Thanh Hư | Tuyền Châu | `mieu` | quest: Đạo sĩ Võ Đang vân du |
| `vientranhai` | Tiêu đầu Viên Trấn Hải | Tuyền Châu | `tieu_cuc` | quest: Tiêu cục Trấn Hải |
| `kimtoanban` | Quản kho Kim Toán Bàn | Tuyền Châu | `thu_kho` | quest: Kho Thị bạc ty |
| `haitau` | Bà bán canh Hải Tẩu | Tuyền Châu | `quang_truong_2` | quest: Hàng canh đầu bến |

## 5. Để đợt sau

Các kiểu bước và hệ thống dưới đây có trong bộ tham chiếu nhưng lõi chưa hỗ trợ. Cột cuối ghi cách đưa vào lõi hiện nay và chỗ trong đợt này đang dùng cách thay thế.

| Kiểu bước, hệ thống | Mẫu ở bộ tham chiếu | Cách đưa vào lõi | Đang thay bằng |
| --- | --- | --- | --- |
| Đưa thư có hạn giờ | Đưa thư khẩn tới ba thành trong 15 phút | Thêm `QuestStep.Time` (giây, theo đồng hồ game); bắt đầu đếm khi vào bước, hết giờ thì lùi về bước trước. Auto ưu tiên bước có hạn | `bk3`: ba bước gặp người không hạn giờ |
| Hộ tống có hạn giờ | Đưa người bị bắt về trong 90 giây | Kiểu bước `escort`: một `Actor` đồng minh đi theo người chơi, xong khi cả hai tới điểm đích; `nhiem-vu.md` đã ghi lý do chưa làm (đường đi và auto dễ kẹt), nên chỉ làm hộ tống ngắn trong một map | `tc6`: mở lồng rồi canh bến |
| Gọi boss bằng vật phẩm | Dùng lông phượng giả gọi boss trong 20 phút | Kiểu bước `summon`: như `elite` nhưng chỉ hiện khi người chơi mang vật của bước `collect` trước đó và đứng ở điểm gọi; boss tự biến mất sau thời hạn | `bk6`: thu thẻ bài rồi tới cầu treo gặp boss map |
| Dò vị trí bằng vật phẩm | Vật dò tọa độ kẻ bắt cóc | Bước `interact` với vật đặt ở vị trí gieo theo `qrng`, minimap chỉ hiện hướng | `bk2`: ba vệt hương quanh hang boss |
| Đi quanh map nhiều vòng | Mang thánh vật đi quanh quỷ thành hai vòng | Kiểu bước `walk`: chuỗi điểm `reach` bắt buộc theo thứ tự | `qt4`: hai lượt thắp bốn ngọn đèn |
| Chọn phe | Vào phe Tống hoặc phe Liêu ở cuối chuỗi biên ải | Cần trường mới trong `Char` (phải tăng `SAVE_V`), hai nhiệm vụ loại trừ nhau và chiến trường riêng | `ba5`: bước gặp Xa Thái Quân chỉ báo trước |
| Chế đồ, nấu ăn | Tự làm bánh ngô, nộp món ăn | Chờ hệ thống kỹ năng sống; trước mắt dùng bước `collect` cộng `talk` với người chế | `td1`: thu xương rồi gặp dược sư |
| Mua và nộp | Mua kim đơn ở phái, mua món ăn ở năm thành | Kiểu bước `buy` đã phác ở `nhiem-vu.md` mục 4, dùng lệnh mua sẵn có | Chưa dùng |
| Danh vọng | Mỗi việc cộng danh vọng, đủ mốc mới nhận việc sau | Thêm bảng danh vọng theo thành và theo phái vào `Char` (tăng `SAVE_V`), `QuestDef.Rep` | Chưa dùng |
| Boss ở tọa độ ngẫu nhiên | Tướng quỷ, y sư điên hiện ở chỗ bất kỳ | `MapBoss` thêm danh sách điểm, mỗi lần hồi sinh gieo một điểm bằng RNG riêng | Chưa dùng |
| Trả lời câu hỏi | Gặp đại phu, trả lời câu hỏi kỹ năng sống | Hộp thoại chọn đáp án ở UI; auto chọn đáp án đúng có sẵn trong dữ liệu | Chưa dùng |
| Điều kiện trước theo chuỗi khác | Tuyến xa chỉ mở khi xong tuyến gần | `After` hiện chỉ nhận một id; đổi thành danh sách khi cần | Mỗi việc một `After` |
| Nhiệm vụ lặp | Thương hội, sứ giả | Xem mục 1; làm theo khuôn của nhiệm vụ sư môn ở mục 6 (trạng thái riêng trong `Char`, bộ đếm theo ngày GMT+7, RNG riêng) | Sư môn đã có, hai loại còn lại chưa có |

Việc cần phiên sau quyết: cho NPC dịch vụ (dược sư, thợ rèn) giao việc hay không (đợt này họ chỉ là người được gặp trong bước `talk`, mọi người giao đều có vai `quest`); có mở truy nã ở ba thành mới hay không; và đặt tên lão tổ ở Thiên Sư Động.

## 6. Nhiệm vụ sư môn

Chủ dự án duyệt ngày 19/12/2026. Đây là loại nhiệm vụ lặp lại đầu tiên của thế giới mở rộng, và nó chỉ dành cho nhân vật đã bái sư nhập môn. Số liệu nằm ở các hằng `SUMON_*` trong `Core/Data/Economy.cs`, lời thoại và tên vật phẩm ở `Core/Data/SectTasks.cs`, logic ở `Core/Sim/Game.SectTask.cs`.

### 6.1 Luật chơi

- **Người giao.** Mỗi thành có một sứ giả môn phái đứng ở chỗ `su_gia`, mang vai `sumon`: Mạc Thính Phong ở Biện Kinh (`bk_sugia`), Liễu Tàng Thư ở Thành Đô (`td_sugia`), Hàn Quy Phàm ở Tuyền Châu (`tc_sugia`). Sứ giả Tịch Phong ở Lạc Hà Trấn (vai `sect`) vẫn lo việc bái sư, và giao thêm việc sư môn cho người đã nhập môn. Bái sư hiện chỉ làm được ở Lạc Hà Trấn.
- **Một lúc một việc.** Khi nhận, game gieo một việc hợp cấp thuộc một trong ba loại: hạ một số quái của một loài, thu một số vật phẩm do một loài quái rơi, hoặc đưa thư cho một người ở thành khác.
- **Chọn đích.** Bãi quái lấy trong các map nhận thành đang đứng làm `Hub` (với Lạc Hà Trấn là các map chương 1), cấp bãi không cao hơn nhân vật quá 1 cấp và không thấp hơn quá 8 cấp. Quanh thành không có bãi hợp cấp thì lấy bãi hợp cấp ở map ngoài bất kỳ, rồi tới các bãi cao nhất mà chưa quá sức. Không còn bãi nào thì chỉ giao việc đưa thư. Boss không bao giờ là đích.
- **Tiến độ.** Việc hạ quái đếm mọi con đúng loài ở bất cứ map nào. Việc thu vật phẩm tung xúc xắc mỗi con, vật phẩm chỉ là bộ đếm nên không chiếm túi đồ. Việc đưa thư xong khi nói chuyện với người nhận bằng `Game.Talk`.
- **Trả việc.** Việc đủ số thì trả ở sứ giả môn phái của bất kỳ thành nào, không cần về thành đã nhận.
- **Bỏ việc.** Người chơi bỏ việc đang làm ở đâu cũng được. Chuỗi việc của vòng về 0, còn lượt trong ngày thì không mất vì lượt chỉ tính khi trả việc.
- **Vòng và trần ngày.** Trả đủ 10 việc liên tiếp là khép một vòng và chuỗi đếm lại từ đầu. Mỗi ngày trả được nhiều nhất 20 việc; ngày tính theo GMT+7 bằng `Economy.DayOf` trên đồng hồ `c.Epoch` của nhân vật, giống bộ đếm trọng thương trong ngày, nên sim vẫn tất định. Qua ngày thì bộ đếm trong ngày về 0, chuỗi của vòng và điểm giữ nguyên.

### 6.2 Số liệu

| Hằng | Giá trị | Ý nghĩa |
| --- | --- | --- |
| `SUMON_DAILY`, `SUMON_ROUND` | 20, 10 | Số việc trả được mỗi ngày, số việc liên tiếp của một vòng |
| `SUMON_XP` | 0,04 | Kinh nghiệm mỗi việc tới cấp 60, tính theo phần của `World.XpNeed(cấp)` lúc trả |
| `SUMON_XP_MIN` | 20.000 | Kinh nghiệm tối thiểu mỗi việc tới cấp 60 |
| `SUMON_HIGH_LVL`, `SUMON_XP_HIGH`, `SUMON_XP_LVL` | 60; 0,03; 500 | Trên cấp 60, mỗi việc được 3% một cấp cộng 500 × cấp |
| `SUMON_MONEY`, `SUMON_MONEY_LVL` | 30, 20 | Tiền mỗi việc bằng 30 cộng 20 nhân cấp, đơn vị Đồng |
| `SUMON_PTS` | 10 | Điểm sư môn mỗi việc |
| `SUMON_ROUND_XP`, `SUMON_ROUND_PTS`, `SUMON_ROUND_LST` | 3, 50, 1 | Việc khép vòng nhận gấp ba kinh nghiệm, thêm 50 điểm và 1 linh thạch |
| `SUMON_TALK_P`, `SUMON_COLLECT_P` | 0,2 và 0,35 | Tỉ lệ gieo việc đưa thư và việc thu vật phẩm, phần còn lại là hạ quái |
| `SUMON_KILL_MIN`, `SUMON_KILL_MAX` | 12, 18 | Số quái phải hạ |
| `SUMON_COLLECT_MIN`, `SUMON_COLLECT_MAX`, `SUMON_DROP` | 5, 8, 0,5 | Số vật phải thu và tỉ lệ rơi mỗi con |
| `SUMON_OVER`, `SUMON_BELOW` | 1, 8 | Khoảng cấp bãi hợp sức so với cấp nhân vật |

Chủ dự án đổi kinh nghiệm ngày 25/12/2026: tới cấp 60 giữ 4% một cấp nhưng không dưới 20.000, trên cấp 60 là 3% một cấp cộng 500 × cấp, việc khép vòng vẫn gấp ba và thêm 1 linh thạch. Một ngày làm đủ 20 việc (18 việc thường và 2 việc khép vòng) thì nhận 24 lần thưởng một việc, tới cấp 60 là khoảng 96% kinh nghiệm của một cấp, cùng 300 điểm sư môn và 2 linh thạch. Sim 64 giờ Dương Gia sau khi đổi: cấp 20 lúc 5,83 giờ thay vì 10,51 giờ, cấp 40 lúc 45,6 giờ thay vì 56,5 giờ. Đây là nguồn kinh nghiệm mới, nên việc đo lại nhịp độ và chỉnh `XP_MUL` ở mục 5 của `the-gioi-v2.md` phải tính cả nó.

### 6.3 Lời thoại và vật phẩm

Mỗi phái có bốn câu trong `SectTasks.LINES`: lời giao việc hạ quái, lời giao việc thu vật phẩm, lời giao thư và lời khen khi trả việc, viết theo giọng ở mục 1 của `the-gioi.md`. Phái mở sau này chưa có lời riêng thì dùng `SectTasks.COMMON`. Tên vật phẩm suy từ quái bằng `SectTasks.ItemOf`: xét từ trong tên quái trước (sói ra Nanh sói, sơn tặc và thổ phỉ ra Lệnh bài sơn tặc, quân binh ra Thẻ bài quân), rồi tới thân hình `Look.Body` (nhện ra Tơ nhện, rắn ra Nọc rắn, hồn ma ra Mảnh tàn hồn). Tên vật phẩm được chụp vào việc lúc nhận, nên đổi bảng sau này không làm đổi việc đang làm.

### 6.4 Save, auto và giao diện

- **Save bản 12.** `Char.Sumon` giữ điểm (`pts`), việc đang làm (`task`: `on`, `kind`, `map`, `mob`, `npc`, `item`, `hub`, `need`, `n`), ngày và số việc đã trả trong ngày (`day`, `today`), chuỗi của vòng (`streak`), số vòng và tổng số việc (`rounds`, `done`). `V11to12` cho save cũ bắt đầu với trạng thái trống. `FixSumon` sửa dữ liệu dị dạng mỗi lần nạp: trường sai kiểu về trống, việc đang làm mà thiếu đích thì coi như chưa nhận.
- **RNG riêng.** `smRng` gieo việc, `smDropRng` gieo vật phẩm rơi, cả hai tách khỏi RNG chiến đấu. Tách đôi để số quái đã hạ không làm lệch chuỗi việc.
- **Auto.** Công tắc `BotCfg.SectJobs` mặc định bật, đặt ở Cài đặt cạnh công tắc nhiệm vụ cốt truyện, thế giới. Thứ tự ưu tiên là nhiệm vụ chính tuyến, cốt truyện, thế giới, rồi việc sư môn, rồi truy nã. Đang ở thành thì auto trả việc, đưa thư và nhận việc mới luôn. Ngoài bãi, việc đủ số thì về trả ngay, còn đưa thư và nhận việc mới thì chờ lúc không còn bước nhiệm vụ nào làm được. Việc không nhích trong 900 giây auto rảnh tay thì auto bỏ việc và ghi nhật ký, bỏ đủ 3 lần thì thôi nhận trong phiên đó.
- **Tự làm việc sư môn** (chủ dự án 27/12/2026, `Bot.SectRun` trong `Core/Bot/Bot.SuMon.cs`). Tab Nhiệm vụ của bảng theo dõi có hàng số việc sư môn hôm nay và nút Bắt đầu, Dừng (`App.ToggleSect`), theo đúng kiểu tự làm truy nã: auto chỉ làm việc sư môn, nhận ở sứ giả, làm, trả rồi nhận tiếp tới khi hết lượt trong ngày, và không làm nhiệm vụ khác, không đụng tới đồ, không đi boss thế giới. Gặp việc không làm được (việc không nhích 900 giây, không tới được người nhận thư hay sứ giả, sứ giả không gieo được việc, không thần hành được, chết 3 lần liên tiếp) thì auto không bỏ việc mà dừng hẳn và ghi lý do vào nhật ký, để chuỗi của vòng không mất. Người chơi tự di chuyển thì dừng như truy nã, bật truy nã thì tắt chế độ này và ngược lại. Không lưu: tải lại game là tắt, như truy nã.
- **Giao diện.** Bảng của sứ giả có nút nhận, trả, bỏ việc cùng dòng chuỗi của vòng, số việc còn lại hôm nay và điểm. Bảng theo dõi có dòng "Sư môn", sổ nhiệm vụ có mục "Sư môn" với nút "Tới nơi" (`App.GoSectTask`). Điểm sư môn hiện ở bảng Nhân vật. Dấu trên đầu NPC đi qua `Game.NpcMark`: sứ giả hiện "!" khi còn việc để nhận và "?" khi việc đã đủ số, người nhận thư hiện "?".

### 6.5 Để đợt sau

- Cửa hàng sư môn đổi điểm lấy vật phẩm; hiện điểm chỉ tích lũy.
- Loại việc riêng của từng phái, chẳng hạn Thiếu Lâm hộ pháp, Đường Môn thử cơ quan, Ngũ Độc bắt cổ trùng.
- Đất môn phái và sứ giả riêng của từng phái; hiện một sứ giả lo việc cho cả năm phái và lời thoại đổi theo phái của nhân vật.
- Bái sư ở sứ giả của ba thành mới.
- Thưởng đồ hoặc linh thạch khi khép vòng, và việc sư môn có hạn giờ.
