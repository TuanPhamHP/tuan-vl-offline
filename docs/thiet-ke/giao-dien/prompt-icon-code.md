# Prompt cho agent thiết kế: thay mọi icon game đang tự vẽ bằng code

Viết ngày 28/12/2026 theo yêu cầu của chủ dự án: "thống kê toàn bộ các icon mà code tự vẽ (ví dụ icon tab chỉ số, danh vọng… trong chi tiết nhân vật) ở toàn bộ game để agent design thiết kế lại cho đúng phong cách". Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Nhiều icon trong game không phải tranh vẽ mà do code tự dựng: một bộ 70 ấn tròn viết bằng SVG trong script, các hình tạm vẽ bằng Painter2D, dấu chấm, tam giác, ký tự Unicode. Chúng lệch phong cách với tranh của bạn, và có chỗ dùng sai nghĩa. Việc của bạn: thiết kế lại toàn bộ cho đúng phong cách, giao tranh thật để agent code thay vào. Agent code đã rà toàn bộ mã nguồn ngày 28/12/2026; danh sách dưới đây là đủ, chỗ nào bạn thấy thiếu thì ghi thêm.

## Quy tắc chung

- **Đọc trước** `docs/thiet-ke/giao-dien/README.md` (phong cách Cyberpunk cộng Tiên Hiệp, token màu, component) và `docs/thiet-ke/giao-dien/prompt-icon.md` (quy cách icon HUD, icon chiêu đã chốt 18/12/2026: PNG 128 × 128 có alpha, chủ thể trong vòng tròn 108 px, không chữ, không khung).
- **Ưu tiên tranh client JX2.** Client đã bung ở `~/personal/jx2-assets` (`ui`, `spr`, `image`). Icon nào client có (tab nhân vật, dấu bản đồ, nút đóng, ổ khóa, dấu tích, icon chiêu) thì dùng tranh client, ghi rõ đường dẫn gốc; chỉ vẽ mới khi client không có.
- **Nút kiếm hiệp.** Nút là ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có ấn; không làm hộp chữ phẳng. Không có hiệu ứng lửa hay lóe sáng chạy quanh khung.
- **Đọc được ở cỡ nhỏ.** Ấn hiện từ 26 px (tab trong chi tiết nhân vật) tới 46 px (hộp thoại NPC); dấu trong ô đồ chỉ 10 tới 14 px. Một chủ thể rõ, tương phản cao, không chi tiết li ti.
- **Giữ tên tệp** của icon đang có để game nhận ngay mà không phải sửa code; icon mới thì đặt tên chữ thường không dấu, nối bằng gạch dưới, ghi vào bảng bàn giao.
- **Bốn cỡ màn**, điện thoại trước: điện thoại ngang, cầm dọc, màn 16:9 nhỏ, máy tính.
- **Duyệt.** Điểm cần chủ dự án quyết thì hỏi gọn, tối đa bốn câu một lượt; chỉ dựng trang artifact khi chủ dự án yêu cầu.
- **Ảnh hiện trạng.** Bảng 70 ấn: `Art/_Example/icon-code/uiicons-hien-tai.png` (mỗi ấn ghi tên tệp và chữ nút đang dùng nó). Cảnh trong game chụp bằng DevShot (`Tools/WebBuild/unity-bw.sh 1200 -executeMethod LacKiem.EditorTools.FxShotRun.Run -lk-slot 9 -lk-hud <tệp.png> -lk-panel <bảng> -logFile <log>`; bảng Nhân vật là `char`, tab con mở bằng `char_tab_<tab>`). DevShot chạy bản HEAD của cây chung; trước khi mở Unity xem luật RAM, CPU trong `CLAUDE.md`.

## Đầu ra

- Thiết kế ghi vào tệp mảng mới `docs/thiet-ke/giao-dien/icon-code.md` (thêm một dòng vào bảng tệp của README): bộ ấn mới, bảng tên tệp, chỗ dùng, quyết định tách hay gộp nghĩa.
- Tranh vào `Art/_Example/icon-code/` (bản gốc, bảng xem chung), bản giao cho game theo đường dẫn ở từng nhóm dưới đây. Chép tranh vào `Assets/` xong thì chạy `chmod -R u+w` trên thư mục đó (tệp chỉ đọc làm Unity treo cứng).
- Mở PR vào `main`, rồi viết prompt cho agent code theo mục cuối.

## 1. Bộ 70 ấn tròn của nút và tab (nhóm chính)

- **Chỗ trong code:** `Assets/Game/Runtime/UI/UiIcons.cs` nạp `Assets/Game/Art/Ui/Resources/Ui/Icons/<tên>.png` (128 px). Tranh đang có là SVG agent code viết tay trong `Tools/UiIcons/ui_icons.py` (ấn tròn nền ngọc theo năm tông: ngọc là hành động thường, lam là di chuyển và xem, son là bỏ, phá, đóng, tím là võ công và tu luyện, hổ phách là tiền và mua bán; vòng vàng bốn mây cuộn; hình vàng kem).
- **Hiện ở đâu:** gần như mọi nút có chữ. `Ui.Btn`, `GearUi.BtnMain/Sub/Danger`, nút HUD tự gắn ấn theo chữ trên nút (`UiIcons.For`, 119 luật khớp phần đầu chữ); ngoài ra gọi thẳng theo tên ở hộp thoại NPC (`NpcSheet`, mỗi dịch vụ một ấn 36 tới 46 px), các tab của chi tiết nhân vật (`CharPanel`), hàng nút Túi đồ, Kinh mạch, Mật tịch, Chân Võ, Dung Luyện, Sự kiện, Thủ khố, Cài đặt.
- **Danh sách** (tên tệp: chữ nút đang dùng):
  - Tiền, mua bán: `gui_tien` gửi; `rut_tien` rút; `gui_het` gửi hết; `rut_het` rút hết; `tien` (chưa có luật); `mua` mua, Ngự Các, cửa hàng, Chiết Xung Xã; `ban` bán; `ban_nhanh` bán nhanh, bán hàng loạt; `giao_dich` giao dịch.
  - Rương, đồ: `mo_trang` mở trang; `mo` mở; `mo_het` mở hết; `phan_giai` phân giải, tách; `phan_giai_nhanh` phân giải hàng loạt; `sua` sửa; `ren` sửa và cường hóa, chế tạo, thử chế; `cuong_hoa` cường hóa, nâng; `kham` khảm; `mac` mặc; `qua` lấy đồ, nhận thưởng, nhận hết, Phúc Lợi; `dung` dùng; `uong` uống; `trong` trồng.
  - Sách, võ công: `mang` mang, mật tịch; `cat` cất; `luyen_ky` luyện kỹ, tọa thiền; `xep_chieu` xếp chiêu; `bai_su` bái sư và tên mười phái; `theo` theo, võ công, gia nhập.
  - Di chuyển: `di_toi` đi tới, tới nơi; `than_hanh` thần hành, bản đồ; `ve_thanh` về thành; `vao` vào, đăng nhập, báo danh, đầu thú, phó bản, Tàng Kiếm; `thoat` thoát, đăng xuất, rời khỏi; `truoc` trở lại; `sau` trang sau; `len_ngua` lên ngựa, xuống ngựa, chiến mã.
  - Nhiệm vụ: `nhan` nhận; `tra` trả; `bo` bỏ, tháo; `ke_lai` kể lại; `nop` nộp, đưa; `hoi_sinh` hồi sinh.
  - Chọn, xác nhận: `xac_nhan` xác nhận, đồng ý, bật; `dong` xóa, đóng, thôi; `chon`; `chon_het`; `bo_chon`; `tat_ca`; `them` dấu cộng; `bot` dấu trừ; `x2`; `dung_lai` dừng, tắt; `choi` chơi; `ngau_nhien`; `doi` đổi, trò khác, đồng bộ; `dem_lai`; `luu` lưu, dữ liệu.
  - Nhân vật, tổ đội: `tao_moi` tạo; `goi` gọi, bổ sung đội; `nam`; `nu`; `dau` (Tủ áo).
  - Mục menu, tab: `nhan_vat`; `nhiem_vu`; `tui` túi đồ, tủ áo; `loi_dai`; `auto`; `cai_dat`; `hien_thi` hiển thị.
- **Vấn đề agent code thấy**, bạn xem và quyết:
  - Hình kiểu vector phẳng, cùng một khuôn cho mọi nghĩa, lệch với bộ icon HUD bạn đã vẽ (`Assets/Game/Art/Icons/Resources/Icons/Hud/`).
  - **Tab chi tiết nhân vật mượn ấn sai nghĩa** (chính ví dụ chủ dự án nêu): Tiềm năng dùng `them` (dấu cộng), Chỉ số và nút Thuộc tính trên chân dung dùng `hien_thi` (con mắt), Danh vọng dùng `bai_su` (lư hương bái sư), Văn Sức dùng `kham`, Ngoại trang dùng `mac` (`CharPanel.cs`, mảng `S_TABS` và `FlyBtn`). Cần ấn riêng cho từng tab.
  - **Một ấn gánh nhiều nghĩa:** `vao` (đăng nhập, báo danh, đầu thú, vào phó bản), `bai_su` (cả mười tên phái, trong khi HUD đã có `an_thieulam`), `doi` (đổi và đồng bộ), `mua` (mua, Ngự Các, cửa hàng), `qua` (nhận thưởng, Phúc Lợi), `than_hanh` (thần hành và bản đồ), `dong` (xóa và đóng), `cuong_hoa` (cả nút Chân Võ Mật Tịch). Đề xuất tách ấn nào, đặt tên tệp gì.
- **Cần làm:** vẽ lại bộ ấn theo đúng phong cách (giữ ý ấn tròn và năm tông màu nếu bạn thấy hợp, hoặc đề xuất khuôn khác), vẽ thêm ấn cho các nghĩa tách ra (ít nhất năm tab của chi tiết nhân vật; ấn mười phái; đồng bộ; Ngự Các; Phúc Lợi; bản đồ; báo danh, phó bản).
- **Tệp giao:** `Assets/Game/Art/Ui/Resources/Ui/Icons/<tên>.png`, 128 × 128, ấn tròn tự chứa nền (khác icon HUD, ấn này là cả cái nút tròn).

## 2. Hình tạm của HUD còn vẽ bằng Painter2D

- **Chỗ trong code:** `Assets/Game/Runtime/UI/HudArt.cs` (lớp `HudIcon`). Có tranh `Icons/Hud/<tên>.png` theo bảng `IconArt.HUD` thì dùng tranh, thiếu thì tự vẽ. Các kiểu sau chưa có tranh nên đang tự vẽ:
  - `mob`: khung mục tiêu, nút chọn quái gần nhất (`HudLayout.cs` dòng 159).
  - `up`, `down`: mũi tên gập mở bảng nhiệm vụ và cột menu.
  - `talk`: nút mở khung chat và nút nói chuyện nhanh với NPC (đã có tranh `tro_chuyen.png` nhưng hai nút này chưa dùng; bạn quyết dùng chung hay vẽ hai icon khác nhau).
  - `menu`: nút ☰ mở lưới menu.
  - `person`: chân dung dự phòng ở khung người chơi khi chưa dựng được chân dung.
  - `padlock`: ổ khóa trên ô đồ bị khóa, mốc Phúc Lợi chưa mở (`GearUi.cs`, `WelfarePanel.cs`).
  - `check`: dấu đã nhận ở ô quà, mốc Năng động (`GiftUi.cs`, `WelfarePanel.NangDong.cs`).
  - `hp`, `mp`: bình nhanh dự phòng khi chưa có tranh thuốc (thuốc đã có tranh nên hiếm gặp).
  - Vòng quét hồi chiêu `cd`: giữ bằng code, không cần tranh.
- **Cần làm:** vẽ đủ các icon trên cùng họ với icon HUD hiện có.
- **Tệp giao:** `Assets/Game/Art/Icons/Resources/Icons/Hud/<tên>.png`, quy cách như `prompt-icon.md` mục 1; ghi tên tệp ứng với từng kiểu (ví dụ `muc_tieu`, `thu_gon`, `mo_rong`, `chat`, `menu`, `chan_dung`, `o_khoa`, `da_nhan`) để agent code thêm vào `IconArt.HUD`.

## 3. Dấu nhỏ trong ô đồ, thẻ đồ, cửa hàng

- **Tam giác** xanh hướng lên (mạnh hơn đồ đang mặc), đỏ hướng xuống (yếu hơn): ở góc ô đồ và cạnh dòng chỉ số trên thẻ đồ (`GearUi.cs` dòng 220 tới 242, 618). Vẽ bằng Painter2D vì font game không có ký tự ▲ ▼.
- **Dấu "!"** ở góc ô đồ chưa có hiệu lực (sai loại vũ khí, hỏng), chữ đỏ.
- **Vòng lỗ khảm** đá quý: vòng liền là lỗ trống, vòng đứt nét 12 đoạn là lỗ chưa đục (`GearUi.cs` dòng 353).
- **Chấm đồng xu** trên ô món sẽ đi theo nút Bán hết, tam giác xanh trên món mạnh hơn (`NpcSheet.Shop.cs` dòng 309, `MerchantPanel.cs`).
- **Tiền thường không có icon ở quầy trả bằng tiền** (quầy chiến mã Dương Môn): `ShopPanel.cs` dòng 395 vẽ chấm tròn màu. Hành trang đã có tranh vàng, bạc ở chân bảng; xem có dùng lại được không, hay cần bộ icon Đồng, Bạc, Vàng riêng.
- **Cần làm:** bộ sprite dấu nhỏ (mạnh hơn, yếu hơn, chưa hiệu lực, lỗ khảm trống, lỗ chưa đục, sẽ bán), đọc được ở 10 tới 14 px; icon tiền thường nếu cần.
- **Tệp giao:** đề xuất thư mục `Assets/Game/Art/Ui/Resources/Ui/Dau/`, PNG nền trong, cỡ gốc 32 hay 48 px.

## 4. Ký tự Unicode đang làm icon

Font Oswald của game thiếu nhiều ký tự (emoji 🔒 có thể hiện thành ô vuông). Các chỗ đang dùng:
- ✕: nút hủy chiêu đang niệm (`HudCast.cs` dòng 46), nút đóng ở Tiểu Thế Giới (`TheLucView.Panels.cs` dòng 97), dòng "✕ Đã hỏng", "✕ Sai loại vũ khí" trên thẻ đồ (`GearUi.cs` dòng 527).
- ◆ ◇: dấu huyệt đã mở, chưa mở ở dòng Kinh mạch trên HUD (`HudKinhMach.cs` dòng 55).
- 🔒: phòng chưa mở ở Tiểu Thế Giới (`TheLucView.Rooms.cs` dòng 227).
- ☰: nút chọn bố cục menu dọc, ngang ở Cài đặt (`HudLayout.cs` dòng 1041).
- ← →: dấu chuột trái, phải trên ô chiêu khi gán phím (`Hud.cs` dòng 490).
- ✓: dấu đã nhận ở Sự kiện tháng (`HudSuKien.cs` dòng 310).
- ▶ →: mũi tên "cấp cũ sang cấp mới" ở bảng Văn Sức (`VanSucPanel.cs` dòng 370, 410), mũi tên ở Sự kiện (`HudSuKien.cs` dòng 119).
- **Cần làm:** chọn ký tự nào thay bằng sprite (đề xuất: đóng, ổ khóa nhỏ, huyệt mở và chưa mở, chuột trái và phải, dấu tích, mũi tên nâng cấp), giao chung bộ với mục 3.

## 5. Dấu trên bản đồ khu vực và bản đồ nhỏ

- **Chỗ trong code:** `Assets/Game/Runtime/UI/Panels/MapPanel.cs` (hàm `Dot` dòng 490, nhãn dòng 421) và bản đồ nhỏ trên HUD. Mọi dấu là chấm tròn màu: người chơi (xanh ngọc, 12 px), vật nhiệm vụ (vàng, 8 px), NPC, bãi quái, boss, cổng; không có hướng nhìn của người chơi, không phân biệt NPC có việc.
- **Cần làm:** bộ dấu bản đồ: người chơi có mũi tên hướng, đồng đội, NPC thường, NPC có việc mới (!) và chờ trả (?), bãi quái, boss, cổng, xa phu, vật nhiệm vụ. Client JX2 có dấu bản đồ nhỏ; ưu tiên lấy từ đó.
- **Tệp giao:** đề xuất `Assets/Game/Art/Ui/Resources/Ui/BanDo/`, PNG nền trong 32 px.

## 6. Hình khác do code vẽ (ưu tiên thấp, bạn quyết có thay không)

- **Thanh tụ khí Võ Tông** (`HudQi.cs`): tràng hạt trên cụm chiêu, chip số ô trên nút, vành đếm ngược, vòng chấm đang vận; agent code vẽ theo `vo-tong.md` mục 3. Có thể thay bằng tranh hạt, vành.
- **Chấm đỏ báo việc** trên icon menu (`HudLayout.MenuDot`): chấm tròn đỏ.
- **Bóng người dự phòng** ở bảng Nhân vật và màn chọn nhân vật khi không dựng được hình 3D (`CharPanel.DrawFigure`): hiếm gặp.

## 7. Icon chiêu còn thiếu tranh (hiện chữ viết tắt tên chiêu)

- Ô chiêu thiếu tranh `Icons/Skills/<id>.png` thì hiện hai chữ đầu tên chiêu (`Hud.cs` dòng 485, `HudLayout.cs` dòng 589).
- Chiêu chủ động thiếu 14: jx175 Thất Bảo Quyền Pháp, jx192 Long Trảo Thủ (Thiếu Lâm); jx289 Thái Ất Bút Pháp (Võ Đang); jx523 Vô Tướng Thần Công (Tử 2), jx525 Thiên Âm Trấn Hồn Khúc (Tử 1) (Nga Mi); jx334 Thông Tý Quyền Pháp (Cái Bang); jx1861 Kiếm Thủ Không Minh, jx1900 Vạn Kiếm Hóa Vũ Trận (Côn Lôn); jx1118 Quang Minh Bút Pháp Thường, jx1119 Kim Tỏa Trận, jx1120 Huyền Thủy Trận, jx1121 Bàn Mộc Trận, jx1122 Nghiệp Hỏa Trận, jx1123 Thổ Lao Trận (Minh Giáo).
- Tâm pháp thiếu 72 (Minh Giáo 10, Thiếu Lâm 9, Ngũ Độc 8, Võ Đang 7, Cái Bang 7, Dương Gia 7, Nga Mi 6, Đường Môn 6, Côn Lôn 6, Thúy Yên 6).
- **Cần làm:** đối chiếu icon client (`JX2_ICON` trong `Assets/Game/Core/Data/SkillsJx2.cs` là tên icon gốc của từng chiêu); chiêu nào client có thì ghi đường dẫn để agent code xuất, chiêu nào không có thì vẽ theo `prompt-icon.md` mục 2.

## Bàn giao cho agent code

Viết prompt cho agent code gồm:
- Bảng tên tệp mới, chỗ dùng và kiểu nào ứng với tệp nào (mục 2: thêm vào `IconArt.HUD`; mục 1: luật mới trong `UiIcons.For` hay tên truyền thẳng ở `CharPanel.S_TABS`, `FlyBtn`, `NpcSheet`).
- Ký tự nào đổi sang sprite, dấu nào đổi sang tranh (mục 3 tới 5), kèm đường dẫn.
- Nhắc: `Tools/UiIcons/ui_icons.py` chạy lại sẽ **ghi đè** mọi tệp trong `Ui/Icons/` (cả lúc chỉ xin `--sheet`); khi tranh mới vào thì agent code phải bỏ script này hoặc cho nó bỏ qua tệp đã có tranh vẽ.
- Danh sách icon chiêu lấy từ client (mục 7) để agent code xuất bằng công cụ trong `Tools/Jx2Gen`.
