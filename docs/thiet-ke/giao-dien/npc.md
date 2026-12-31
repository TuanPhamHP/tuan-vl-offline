# Thiết kế giao diện: NPC

Đọc [README.md](README.md) trước. Lore NPC, thế lực và ba cửa hàng ở [../the-gioi.md](../the-gioi.md) mục 5; trang phục NPC theo phái ở mục 9.5; nhiệm vụ và người giao ở [../nhiem-vu.md](../nhiem-vu.md). File này nói phần hiển thị của NPC.

**Trạng thái: hội thoại NPC đã thiết kế ở mục 3 (25/12/2026), chờ duyệt; ngoại hình NPC mới ghi hiện trạng.** Hiện trạng dưới đây là của bản web cũ; phần kỹ thuật cập nhật sang Unity ngày 18/12/2026.

## 1. Hiện trạng

- NPC khai báo trong `NPCS` ở `Assets/Game/Core/Data/World.cs`. Bản web cũ vẽ NPC hình người thành muông thú chibi 3D; bản Unity vẽ người chibi 2,5D, mỗi NPC chọn bộ tranh qua `Look.rig`, áo và mũ theo phái của NPC (the-gioi.md mục 9.5).
- Bảng của từng NPC, ở bản web là `p_<id>` trong `src/ui/panels.ts`, sang Unity là `Assets/UI/Panels/<id>.uxml` cùng controller `Runtime/UI/Panels/<Id>Panel.cs` (ví dụ `p_elder`, `p_sect`, `p_doctor`, `p_smith`, `p_merchant`, `p_bounty`). Bước nhiệm vụ "gặp người" hiện nút "Kể lại sự việc" ở đầu bảng (`questTalk`).

## 2. Hướng đi đã biết

- Hội thoại NPC là tấm trượt từ đáy, khung sơn mài đỏ vàng chung cho mọi phái (mục 3). Bảng lớn mở ra từ hội thoại (cửa hàng, rương, lò rèn) vẫn theo khung ở README.md mục 4.
- Thoại ngắn, giọng giang hồ, không tiếng Anh (the-gioi.md mục 1).

## 3. Hội thoại NPC dạng bottom sheet

Thiết kế ngày 25/12/2026, **chờ chủ dự án duyệt**. Thay hộp nổi giữa màn (`npcBox` trong `Runtime/UI/Hud.cs`) cho mọi NPC. Chữ trên nút, điều kiện, số liệu vẫn do code sinh như cũ. Câu thoại viết lại cho hài ở [loi-thoai-npc.md](loi-thoai-npc.md). Chủ dự án đã xem đợt 1 và ưng bố cục; cửa hàng (mục 3.7), hiệu ứng khung (mục 3.8) và lời thoại mới bổ sung theo góp ý cùng ngày.

Mẫu ở `Art/_Example/npc/mockup/`:

| Ảnh | Nội dung |
|---|---|
| `giai-phau.jpg` | Số đo từng phần, điện thoại ngang |
| `ngang-sugia.jpg` | Sứ giả môn phái như ảnh hiện trạng |
| `ngang-nhieuviec.jpg` | NPC trả và giao bốn việc, lời giao dài |
| `ngang-thoren.jpg` | Thợ rèn, 12 nút |
| `ngang-baisu.jpg` | Bái sư chia trang |
| `nho-*.jpg` | Hai mẫu nặng nhất trên màn 1334 × 750 (16:9 nhỏ) |
| `doc-nhieuviec.jpg` | Cầm dọc |
| `pc-sugia.jpg`, `pc-thoren.jpg` | Máy tính 1600 × 900 |
| `*-sumon.jpg`, `*-thuoc.jpg`, `*-taphoa.jpg` | Ba cửa hàng ở bốn cỡ màn |
| `ngang-*-hieu-ung.jpg` | Một khung hình của lửa và lóe sáng |
| `hoi-thoai-npc.html` | **Mẫu chạy được**: mở bằng trình duyệt, đổi cảnh, màn, hiệu ứng; bấm mua, vuốt đóng |

Trong mẫu có ba thứ giữ chỗ: chân dung cắt từ ảnh chụp game; tên đồ ở thợ rèn là đồ lớp nền; bốn việc của Triệu Diên Niên lấy câu có thật nhưng ghép lại để thử trường hợp nặng. HUD phía sau trên mẫu máy tính, màn nhỏ và màn dọc là ảnh điện thoại phóng lên, không phải bố cục HUD thật.

**Đơn vị**: mọi số dưới đây là đơn vị tờ của `PanelHost`, 1 đơn vị = 0,8 px CSS. Máy tính ở Cỡ giao diện mặc định 0,8 cũng ra 0,8 px, nên dùng chung một bộ hằng số.

### 3.1. Giải phẫu tấm

Từ trên xuống: mép tấm và quai kéo, phần đầu, vùng cuộn, dải dịch vụ đứng yên, khoảng chừa đáy.

| | Điện thoại ngang | Cầm dọc | Máy tính |
|---|---|---|---|
| Cỡ màn (đơn vị) | 2868 × 1320 còn 1040 × 550 sau dải đen của trình duyệt; 1334 × 750 là 834 × 469 | 550 × 1040 | 2000 × 1125 |
| Rộng | hết màn, tối đa 1180 rồi căn giữa | hết màn | 1040, căn giữa |
| Cao | theo nội dung, tối đa 76% màn | tối đa 70% | tối đa 60% |

- Tấm luôn dính đáy. Trần 76% để thanh HP, MP và tên map còn thấy. Trong một lần mở, tấm chỉ cao thêm khi nội dung dài ra, không thấp xuống, để nút khỏi chạy dưới ngón tay.
- **Nền** `#17100c` đặc, không trong suốt. Dải dịch vụ và phần chừa đáy `#0f0a08`, kẻ trên 1 đơn vị vàng `#c9a24a` 40%. Máy tính thêm viền trái, phải vàng 60%.
- **Mép trên** `mep_tam` cao 40, nhô lên khỏi thân tấm 22, thò ra mỗi bên 6. **Có quai kéo**: `quai_keo` 92 × 33 giữa mép, nhô 19. Vùng kéo là cả mép và phần đầu, trừ nút đóng.
- **Phần đầu** cao 66, đứng yên khi cuộn. Tên 22 đậm `#ffe6a8`; vai trò (`Hint`) 14 `#bfb4a0` cùng dòng, cách tên 12, không có thì bỏ trống; hết chỗ thì cắt vai trò bằng dấu ba chấm, không cắt tên.
- **Chân dung: có.** Khung `Hud/khung_chan_dung` 92 × 85, vòng ảnh 60, cách trái 44, nhô lên 34 trên thân tấm. Ảnh chụp bán thân từ model NPC trong game theo cách `Portrait3D`, chụp một lần khi mở rồi giữ. Không vẽ tranh 2D từng người. Chưa có model hay chưa tải xong thì đặt ấn icon của nút đầu tiên vào vòng.
- **Nút đóng** góc phải: ấn `dong` 42, vùng chạm 56. Máy tính là nút ấn kèm chữ "Đóng [Esc]" cao 32.
- **Vùng cuộn** lề trái phải 14, khoảng cách giữa các hàng 6. Cuộn dọc, thanh cuộn rộng 5 `#c9a24a` 70%, chỉ hiện khi tràn.
- **Nút chính cuộn theo nội dung**, vì mỗi nút đi với lời giao của nó. Việc trả xếp trước việc nhận, nên nút quan trọng nhất luôn thấy ngay khi mở. **Dải dịch vụ cố định ở đáy.**

### 3.2. Thứ bậc nút

**Mức 1a, hàng việc.** Việc có lời thoại: nhận việc, trả việc, kể lại, nhận thưởng, báo danh, nhận và trả truy nã.

- Hàng nền `nen_hang` (góc hiện 14), cao tối thiểu 80. Lời giao bên trái cỡ 15 (máy tính 16) `#efe6d4`, tối đa bốn dòng rồi hàng cao thêm.
- Nút `UiArt.Gold` bên phải, rộng 320 (màn hẹp dưới 900 đơn vị: 304, máy tính 360), **vùng chạm cao 64 = 51 px CSS**, thân vàng nhìn thấy khoảng 49. Chữ 15 đậm `#4a2a0c`, xuống tối đa hai dòng; vẫn tràn thì hạ còn 13. Ấn 40 ở đầu trái, chữ chừa trái 54, phải 46.
- Một lời đi với hai nút thì hai nút xếp chồng, cách 4. Cầm dọc thì nút xuống dưới lời, rộng hết hàng.

**Mức 1b, thao tác đồ và lựa chọn.** Nhiều nút cùng kiểu: tách, nâng, chế, mua phù, bái sư, chọn ải, chọn bản, đổi thưởng.

- Cả hàng là một nút, cao tối thiểu 60 (48 px CSS), lưới hai cột (cầm dọc một cột), cách 6.
- Trái: tranh món 44 viền màu phẩm chất; không gắn với món nào thì ấn 40. Giữa: chữ nút 15 đậm, dưới là giá hay điều kiện 13 `#bfb4a0`. Phải: ấn 28 của thao tác, chỉ khi bên trái là tranh món.
- Không đủ điều kiện: cả hàng mờ 55%, dòng dưới là lý do màu `#ff8a7a` không mờ. Chạm vẫn hiện lý do như hiện nay.

**Mức 2, dịch vụ.** Mua hàng, sửa đồ, cửa hàng sư môn, chiến mã, mở rương, thần hành: nút mở bảng lớn hay làm ngay một việc không cần lời.

- Ô rộng 124 (màn hẹp 112, thấp nhất 88), cao tối thiểu 84, cách 6, căn giữa. Ấn 46, chữ 13 (máy tính 14) đậm, tối đa hai dòng. Không viền, không hộp nền; bấm thì ấn thu 0,94 trong 80 ms.
- Không đủ một hàng thì xuống hàng hai. NPC không có dịch vụ thì bỏ cả dải.
- NPC chỉ có dịch vụ (Dược sư, Xa phu, Thủ khố) thì lời chào nằm ở vùng cuộn, tấm chỉ cao khoảng 230.

**Mức 3, phụ.**

- Trang trước, trang sau: ấn 40, vùng chạm 56, giữa là "Trang 1/4" cỡ 16; hết trang thì ấn mờ 30%. Đứng cuối danh sách, cuộn theo.
- "Bỏ việc": viền đỏ `#8a3a30`, nền trong, cao 48, chữ 14, đứng dưới nút chính của việc đó. Vẫn hỏi lại một lần như hiện nay.
- Dòng tin không đi với nút nào: 14 `#cfc3ae`; lý do không làm được: `#ff8a7a`.
- `SECT_PAGE` đổi từ 5 thành 6 cho đầy lưới hai cột ba hàng. Đây là số ô trên một trang, không phải số cân bằng.

### 3.3. Lớp và che phủ

Từ dưới lên: cảnh, HUD, màn tối và tấm NPC, bảng lớn, hộp xác nhận, thông báo hệ thống (toast, băng chữ), hộp trọng thương.

- Lớp mới `npcLayer` nằm trong `root`, đặt sau `hud`, nên che mọi phần HUD kể cả cụm chiêu và joystick. Hiện toast và băng chữ nằm trong `hud`, phải chuyển lên lớp trên cùng.
- **Màn tối** đen 45%, nhạt hơn 55% của bảng lớn để còn theo dõi máu và quái.
- Chạm vùng tối: đóng tấm và nuốt luôn lần chạm đó. Nút HUD phía sau không nhận, nhân vật không đi, không đánh. Mở tấm thì nhả joystick (`StickUp`). Phím chiêu, WASD trên máy tính vẫn chạy.
- Ba cửa hàng ở mục 3.7 mở ngay trong tấm. Mở bảng lớn khác từ tấm hay bằng phím tắt: tấm đóng, đóng bảng không mở lại tấm.

### 3.4. Chuyển động và cách đóng

| Lúc | Thời lượng | Đường cong |
|---|---|---|
| Mở: tấm trượt từ dưới đáy lên | 220 ms | EaseOutCubic |
| Màn tối hiện | 160 ms | tuyến tính |
| Đóng: tấm trượt xuống, màn tối tan | 160 ms | EaseInCubic |
| Kéo chưa đủ, tấm về chỗ | 160 ms | EaseOutCubic |
| Tấm cao thêm | 120 ms | EaseOutCubic |
| Đóng để mở bảng lớn | 0 | |

- Đóng bằng: nút đóng, chạm vùng tối, vuốt xuống, Esc.
- Vuốt xuống từ quai hay phần đầu thì tấm theo ngón tay. Thả khi đã kéo quá 25% chiều cao tấm, hoặc nhanh hơn 800 đơn vị mỗi giây, thì đóng. Vuốt trong vùng cuộn chỉ cuộn.
- Nút không nhận chạm trong 150 ms đầu, để cú chạm vào NPC không trúng nút vừa trượt lên.
- Dữ liệu đổi (`g.Rev`) thì vẽ lại nội dung, giữ vị trí cuộn, không chạy lại hiệu ứng.
- **Bị đánh**: giữ tấm, vì màn tối đủ nhạt để thấy. Trọng thương hoặc đổi map: đóng ngay.
- **Đi xa NPC**: đã đứng gần rồi ra khỏi tầm `NearNpc` quá 0,5 giây thì đóng. Mở từ xa thì vẫn hiện câu "Đứng xa quá, lại gần để nói chuyện." với nút "Đi tới" ở hàng việc.

### 3.5. Lề an toàn

- Nền và mép tấm phủ tới sát mép màn. Chỉ nội dung né tai thỏ: lề trái và phải của phần đầu, vùng cuộn, dải dịch vụ cộng thêm lề an toàn mỗi bên.
- Đáy chừa `max(lề an toàn đáy, 26)` trên cảm ứng (26 đơn vị = 21 px, vừa thanh vuốt iPhone), 8 trên máy tính. Phải có số tối thiểu vì trên bản web `Screen.safeArea` trả về cả canvas, không báo thanh vuốt.
- Trên Safari iPhone cầm ngang, trình duyệt tự chừa hai dải đen hai bên nên tấm không tới mép kính. Đây là hiện trạng của cả game, không sửa trong việc này.

### 3.6. Tranh và icon

Bản dùng trong game ở `Assets/Game/Art/Ui/Resources/Ui/Npc/`, nạp bằng `ItemArt.UiPiece("Npc/<tên>")`. Bản mẫu và ảnh gốc ở `Art/_Example/npc/ui/`, `goc/`; cắt bằng `cong-cu/cat.py`; `hieu_ung` vẽ bằng `cong-cu/hieu-ung.py`.

| Tệp | Cỡ px | Cạnh không giãn (trái, phải, trên, dưới) | Cỡ hiện (đơn vị) |
|---|---|---|---|
| `mep_tam.png` | 292 × 123 | 130, 130, 0, 0 | cao 40, đầu mây 43, `unitySliceScale` 0,33 |
| `quai_keo.png` | 466 × 168 | không cắt | 92 × 33 |
| `nen_hang.png` | 124 × 124 | 46, 46, 46, 46 | góc 14, `unitySliceScale` 0,304 |
| `hieu_ung.png` | 512 × 192 | không cắt, bốn loại hình ở mục 3.8 | theo mục 3.8 |
| `PhucLoi/nut_vang.png` (có sẵn) | 593 × 231 | 80, 80, 0, 0 | cao 64 |
| `Hud/khung_chan_dung.png` (có sẵn) | | không cắt | 92 × 85 |

Icon dùng bộ ấn có sẵn, **không vẽ thêm**. Vài chữ nút chưa có luật trong `UiIcons.RULES` nên đang ra icon dự phòng. Thêm vào cuối bảng:

| Chữ đầu nút | Icon |
|---|---|
| nâng | `cuong_hoa` |
| tách | `phan_giai` |
| chế, thử chế | `ren` |
| đưa | `nop` |
| báo danh, ta muốn báo danh, bản, đầu thú, tên các ải Tàng Kiếm | `vao` |
| cửa hàng, chiết xung xã | `mua` |
| chiến mã | `len_ngua` |
| gia nhập | `theo` |
| bổ sung đội | `goi` |

### 3.7. Cửa hàng trong tấm

Cửa hàng sư môn, dược phẩm, tạp hóa không mở bảng riêng nữa. Bấm nút dịch vụ thì **tấm cao lên thành quầy hàng**, vẫn là NPC đó đứng bán. Các quầy trang bị NPC khác và quầy đổi thưởng (`NpcShopPanel`) dùng chung bố cục của cửa hàng sư môn.

**Khung chung**

| | Điện thoại ngang | Màn hẹp dưới 900 | Cầm dọc | Máy tính |
|---|---|---|---|---|
| Cao | 92% màn | 92% | 86% | 560 cố định |
| Rộng | như tấm | như tấm | như tấm | 1180 |
| Thẻ chi tiết | phải, rộng 316 | phải, rộng 262 | dưới quầy, rộng hết | phải, rộng 316 |

- Phần đầu: tên, lời rao 14 `#f1dfb0` ngay dưới tên (cầm dọc 13, tối đa hai dòng, bỏ vai trò), túi tiền bên phải, ấn `truoc` quay lại hội thoại, ấn `dong` đóng cả tấm. Esc cũng quay lại hội thoại trước, bấm lần nữa mới đóng.
- Quầy bên trái cuộn dọc, tab và nút bán hết đứng yên. Mở quầy thì chọn sẵn món đầu tiên.
- Thẻ chi tiết nền `nen_hang`: tranh 88 (hẹp 68, dọc 72), tên 19 màu phẩm chất, các dòng số liệu, lời dẫn, nút `UiArt.Gold` ở đáy thẻ. Nội dung lấy từ thẻ đang có (`GearUi.Card`, `PotCard`), dài thì cuộn trong thẻ, nút luôn thấy.
- Không mua được thì nút mờ 55%, lý do đỏ trong thẻ, chạm vẫn báo lý do. Mua hay bán xong: vẽ lại quầy, giữ món đang chọn và vị trí cuộn; lời rao đổi theo `loi-thoai-npc.md` mục 2.

**Cửa hàng sư môn**

- Vai trò cạnh tên thay bằng "Điểm sư môn {n}". Quầy đổi Ma Tinh thì là "Ma Tinh {n}", dòng hướng dẫn cũ đưa xuống đầu quầy.
- Ba tab cao 44 theo `Jx2Shops.SectShop`: Giang hồ tân thủ, Võ lâm cao thủ, Tuyệt thế cao thủ. Cửa hàng chỉ có một quầy thì bỏ hàng tab. Mở thì đứng ở tab cao nhất đã đủ điểm.
- Thẻ hàng cao tối thiểu 84, ba cột (màn hẹp và cầm dọc hai cột): tranh 56, tên 14 đậm tối đa hai dòng, giá 12,5 `#ffe6a8` (thiếu tiền thì `#ff8a7a`), điều kiện (chưa đủ thì `#ff8a7a`). Món đang chọn viền vàng `#e8c46a`, nền `#32170f`.

**Dược phẩm**

- Hai kệ: Thuốc sinh lực, Thuốc nội lực, mỗi kệ sáu bình theo phẩm. Bình 84 (hẹp 66, dọc 70) đứng trên ván kệ đỏ `#5e1a14` viền vàng; giá in trên ván, vạch dưới giá là màu phẩm.
- Thẻ chi tiết thêm hàng chọn số 1, 5, 10 (ô 44 × 40), nút ghi "Mua {n}". Số đã chọn giữ nguyên khi đổi bình.

**Tạp hóa**

- Hiện trong code tiệm này **chỉ mua lại đồ của người chơi**, nên mẫu là quầy bán đồ. Hàng bán ra của "Tạp Hóa Lạc Hà" (kinh-te.md) chưa có dữ liệu, chưa thiết kế.
- Lưới ô 62, giá bán 12 dưới ô. Chấm đồng xu ở góc là món sẽ đi theo nút bán hết; tam giác xanh là món mạnh hơn đồ đang mặc. Hai dấu này đọc từ đúng luật `MerchantPanel` đang dùng, không thêm luật mới.
- Hàng dưới: bốn nút lọc phẩm (Thường, Tốt, Hiếm, Cực phẩm trở xuống) và nút vàng "Bán {n} món, được {tiền}". Đổi lọc thì chấm đồng xu đổi ngay, thấy trước món nào sẽ mất.

Trong mẫu, tên và tranh món ở quầy sư môn và túi đồ là đồ lớp nền giữ chỗ, vì dữ liệu JX2 không nằm trong repo. Giá, điều kiện điểm, tên và số của thuốc lấy từ code; giá bán đồ trong túi là số ví dụ.

### 3.8. Hiệu ứng khung

**Bỏ hẳn (chủ dự án 26/12/2026):** cả lửa chạy quanh khung lẫn lóe sáng đều không làm ở đợt nào, không có nút tắt "Hiệu ứng khung"; Phần 5 của prompt (`FrameFx.cs`) bỏ, tranh `Ui/Npc/hieu_ung.png` không dùng. Phần dưới giữ để tra cứu.

Chuyển động thật, vẽ mỗi khung hình. Mẫu chạy được ở `hoi-thoai-npc.html`; phần `// Hiệu ứng khung` trong `cong-cu/mockup.tpl.html` là bản tham chiếu, chép công thức sang C#.

**Lửa chạy quanh khung.** Mỗi đầu lửa là một dải ngọn lửa bám viền, đậm ở đầu, nhỏ dần về đuôi, chạy vòng khép kín theo chiều kim đồng hồ.

| Khung | Số đầu | Tốc độ (đơn vị/giây) | Dài đuôi | Cách nhau | Ngọn cao nhất |
|---|---|---|---|---|---|
| Tấm | 2, đối nhau | 430 | 300 | 10 | 30 |
| Hàng việc đầu tiên | 1 | 330 | 200 | 8 | 21 |
| Thẻ chi tiết ở cửa hàng | 1 | 300 | 190 | 8 | 21 |

- Ngọn lửa luôn bốc lên trời, ngả ngược chiều chạy, hơi hắt ra ngoài khung. Cao thấp, nghiêng, khung hình của từng ngọn lấy theo số thứ tự trên viền, nên không đều như răng lược. Cạnh đáy còn 60% chiều cao để không che chữ dịch vụ.
- Đầu lửa có một quầng cam. Tàn lửa sinh mỗi 55 ms, bay lên 26 đến 72 đơn vị mỗi giây, sống 0,6 đến 1 giây.
- Tối đa hai khung có lửa cùng lúc: tấm, cộng hàng việc đầu tiên hoặc thẻ chi tiết. NPC không có việc thì chỉ tấm có lửa.

**Lóe sáng.**

- Vệt sáng chạy theo viền, nhanh gấp 1,5 lần lửa; đi qua góc nào thì góc đó lóe sao 0,45 giây.
- Vệt chéo quét qua mặt nút vàng, 3,4 giây một lượt, quét trong 1,3 giây, trắng 40%, nằm dưới chữ.
- Mở tấm: viên ngọc ở quai kéo lóe sau 0,2 giây. Mua hay bán xong: nút lóe và bắn 26 tàn lửa trong 0,8 giây.

**Tranh** `hieu_ung.png` 512 × 192, trộn alpha thường (UI Toolkit không cộng sáng). Hàng trên: tám khung ngọn lửa 64 × 128, chân lửa ở đáy ô, chạy 15 khung mỗi giây. Hàng dưới, từ y = 128: sao 64 × 64 ở x 0, quầng 64 × 64 ở x 64, vệt sáng 128 × 64 ở x 128, tàn lửa 64 × 64 ở x 256.

**Giới hạn.** Mọi vị trí là hàm của thời gian, không giữ danh sách hạt, không cấp phát mỗi khung. Khoảng 170 hình một khung, một tranh, một lượt vẽ. Mức đồ họa Thấp: bỏ lửa, giữ lóe sáng. Dừng khi tab ẩn hay tấm đóng. Cài đặt thêm một nút tắt "Hiệu ứng khung". Lớp hiệu ứng không nhận chạm.

### 3.9. Prompt cho agent code

Bản để dán ở `Art/_Example/npc/prompt-agent-code.md`, nội dung như sau.

> Thay hộp thoại NPC bằng tấm trượt từ đáy (bottom sheet), đưa cửa hàng sư môn, dược phẩm, tạp hóa vào trong tấm, thêm lửa chạy quanh khung và thay lời thoại, theo thiết kế chủ dự án đã duyệt. Lập kế hoạch ngắn, chờ duyệt rồi mới code.
>
> **Chuẩn bị**
>
> 1. Merge `main` (đã có PR thiết kế hội thoại NPC) vào nhánh đang làm, rồi `git lfs pull`. Chạy `chmod -R u+w Assets/Game/Art/Ui/Resources/Ui/Npc`, vì tệp chỉ đọc làm Unity treo khi nhập.
> 2. Đọc `docs/thiet-ke/giao-dien/npc.md` mục 3 (mọi số đo, màu, thời lượng), `loi-thoai-npc.md`, và xem ảnh trong `Art/_Example/npc/mockup/`, bắt đầu từ `giai-phau.jpg`. Mở `hoi-thoai-npc.html` trong trình duyệt để xem hiệu ứng chạy thật.
> 3. Tên hàm dưới đây lấy từ `main` ngày 25/12/2026. Nhánh local mới hơn thì theo nhánh local.
>
> **Phần 1: khung tấm** (tệp mới `Runtime/UI/NpcSheet.cs`)
>
> - Dựng lớp `npcLayer` trong `root`, sau `hud`: màn tối, tấm, mép, quai, phần đầu, vùng cuộn, dải dịch vụ, chừa đáy. Bỏ `npcBox` trong `Hud.cs`. `OpenNpc`, `CloseNpc` giữ tên và chữ ký vì nhiều chỗ đang gọi.
> - Hằng số để đầu tệp, theo đơn vị tờ: `MAX_W 1180`, `PC_W 1040`, `MAX_H 0.76 / 0.70 / 0.60` (ngang, dọc, máy tính), `DIM 0.45`, `HEAD_H 66`, `EDGE_H 40`, `ROW_H 80`, `GOLD_H 64`, `GOLD_W 320 / 304 / 360`, `NARROW 900`, `CHOICE_H 60`, `SVC_W 124`, `SVC_H 84`, `CLOSE_HIT 56`, `GAP 6`, `PAD 14`, `BOTTOM_MIN 26 / 8`, `OPEN_MS 220`, `CLOSE_MS 160`, `DRAG_CLOSE 0.25`, `FLING 800`, `TAP_LOCK_MS 150`, `FAR_S 0.5`.
> - `FitRoot` đang áp lề an toàn lên `hud`. `npcLayer` phủ cả màn, tự cộng lề an toàn vào lề nội dung.
> - Chuyển toast và băng chữ lên lớp trên cùng. Thứ tự lớp ở mục 3.3.
> - Chân dung: tách phần chụp của `Portrait3D` để chụp được model NPC, chụp một lần khi mở rồi nhả máy quay. Dữ liệu model chưa tải xong thì hiện ấn dự phòng, có thì thay.
>
> **Phần 2: nội dung** (`RenderNpc`, `SectTaskBox`, `SectPager`)
>
> - Giữ nguyên mọi điều kiện, lệnh, chữ trên nút. Chỉ thay `Btn`, `UiArt.Gold`, `Say` bằng bốn hàm bày: hàng việc (lời kèm nút), hàng lựa chọn (tranh, chữ, giá, lý do, thao tác), ô dịch vụ, dòng tin. Phân mức theo mục 3.2.
> - Câu `Say` đứng ngay trước hay sau một nút và nói về nút đó thì đưa vào cùng hàng. Việc trả đứng trước việc nhận.
> - `UiArt.Gold` hiện không xuống dòng; thêm tham số cho chữ hai dòng, không đổi các chỗ đang gọi.
> - `SECT_PAGE` thành 6. Thêm luật icon ở mục 3.6 vào cuối `UiIcons.RULES`.
> - Khi `g.Rev` đổi thì vẽ lại nội dung nhưng giữ vị trí cuộn và chiều cao tấm.
>
> **Phần 3: thao tác**
>
> - Chuyển động, vuốt, khóa chạm 150 ms, tự đóng khi đi xa, đổi map, trọng thương theo mục 3.4. Thời gian chạy theo giờ thật, không theo nhịp sim.
> - Chạm vùng tối phải nuốt sự kiện. Kiểm rằng `App` không nhận thành lệnh đi hay đánh. Mở tấm thì gọi `StickUp()`.
> - Esc giữ thứ tự hiện có trong `App.cs`.
>
> **Phần 4: cửa hàng trong tấm** (mục 3.7)
>
> - Tấm có hai trạng thái: hội thoại và quầy hàng. Chuyển phần dựng nội dung của `NpcShopPanel`, `DoctorPanel`, `MerchantPanel` sang bố cục mới; giữ nguyên mọi lệnh mua, bán, đổi, điều kiện, luật lọc và luật "mạnh hơn đồ mặc" đang có.
> - Nơi khác đang mở ba bảng này (phím tắt, auto, `DevShot` với `shop-npc:<id>`, `shop-doctor`, `shop-merchant`) vẫn phải chạy: mở tấm ở thẳng trạng thái quầy hàng, không có NPC thì ẩn nút quay lại.
> - `GearUi.Card` và `PotCard` dùng lại phần dòng số liệu, bỏ khung ngoài vì thẻ đã có khung.
>
> **Phần 5: hiệu ứng khung** (tệp mới `Runtime/UI/FrameFx.cs`, mục 3.8)
>
> - Một `VisualElement` phủ lên tấm, thò ra ngoài 56 đơn vị, `pickingMode = Ignore`, vẽ bằng `generateVisualContent`: một `MeshGenerationContext.Allocate` cho mọi hình, tranh `Ui/Npc/hieu_ung`. Cấp mảng đỉnh một lần. `MarkDirtyRepaint` bằng `schedule.Execute(...).Every(16)` như `PouchOpen.cs`.
> - Chép công thức `vien`, `lua`, `sang` từ `mockup.tpl.html`. Ngẫu nhiên lấy từ hàm băm theo số thứ tự, không gọi bộ ngẫu nhiên của sim.
> - Lửa của hàng việc cắt theo vùng cuộn. Vệt quét nút vàng nằm trong nút, dưới chữ.
> - Mức đồ họa Thấp bỏ lửa; thêm nút tắt trong Cài đặt; dừng khi tấm đóng hay tab ẩn.
>
> **Phần 6: lời thoại**
>
> - Thay câu theo từng bảng trong `loi-thoai-npc.md`. Giữ chỗ `{ }`, tên nhiệm vụ, chữ trên nút, số liệu. Lời rao cửa hàng để ở `Core/Data/NpcTalk.cs`.
>
> **Phần 7: tranh trên bản web**
>
> - `nut_vang.png` đang bị hạ còn 256 px, nút rộng 320 đơn vị trên màn dpr 3 sẽ mờ. Nâng lên 512 ở cả hai nơi: `BuildWeb.MaxFor` và mục WebGL trong tệp `.meta`, vì `Apply` bỏ qua tệp đã ghi đè cỡ nhỏ hơn. Bốn tranh `Ui/Npc/` đã để sẵn 512 trong `.meta`. Báo dung lượng web tăng thêm.
>
> **Kiểm tra**
>
> - Test EditMode hiện có phải xanh. Test nào so nguyên câu cũ thì đổi theo câu mới. Trong `Core/` chỉ đổi chữ và thêm `NpcTalk.cs`, không đổi logic, không đổi save.
> - `FxShotRun` với `-lk-panel talk:jx100_23,talk:jx200_27,talk:jx350_18,talk:jx350_htl` (Sứ giả môn phái, Triệu Diên Niên, Thợ rèn Lưu, Học trò Thợ rèn Lưu), kèm `-lk-hud <tệp.png>`, ở bốn cỡ:
>   - Điện thoại ngang `-lk-res 2868x1320 -lk-dpr 3`.
>   - Màn nhỏ `-lk-res 1334x750 -lk-dpr 2`.
>   - Cầm dọc `-lk-res 1320x2496 -lk-dpr 3`.
>   - Máy tính `-lk-desk -lk-res 1600x900 -lk-dpr 1`.
> - Chụp thêm ba cửa hàng ở bốn cỡ: `shop-npc:<id cửa hàng sư môn>`, `shop-doctor`, `shop-merchant`.
> - Đo FPS lúc mở tấm có lửa và lúc tắt hiệu ứng, cả máy tính lẫn bản web trên điện thoại. Tụt quá 5% thì giảm số ngọn lửa trước, rồi báo lại.
> - Chụp thêm nhân vật chưa nhập môn cấp 10 ở `talk:jx100_23` để soi trang bái sư. DevShot chưa có cảnh này thì thêm.
> - Soi: tấm che hết cụm chiêu và joystick; thanh HP còn thấy; chữ nút không quá hai dòng, không đè mây vàng; toast nổi trên tấm; nút cuối cuộn tới được, không nằm dưới thanh vuốt.
> - Thử tay: vuốt đóng, chạm vùng tối (nhân vật đứng yên), nhận việc liên tiếp (tấm không nhấp nháy, không nhảy cuộn), bị quái đánh khi đang mở.
>
> **Báo lại**: ảnh bốn cỡ, chỗ nào phải lệch thiết kế và vì sao, rồi ghi vào `npc.md` thành mục 3.10 "Khi code". Đừng tự viết thêm hay sửa câu thoại, chữ nút; thiếu câu nào thì ghi vào mục 4.

### 3.10. Khi code

Vòng V1 (khung tấm, nội dung, thao tác) và V2 (lời thoại, tranh web) làm ngày 26/12/2026; Phần 4 (cửa hàng trong tấm) để đợt sau, Phần 5 bỏ hẳn.

**Quyết định của chủ dự án trong lúc code**

- 26/12/2026: bỏ lửa chạy quanh khung vì thấy xấu, rồi bỏ luôn lóe sáng; toàn bộ mục 3.8 không làm ở đợt nào, không thêm nút tắt trong Cài đặt, `hieu_ung.png` không dùng (vẫn nằm trong `Resources/Ui/Npc`, xóa được khi chắc không cần).

**Chỗ trong code**

- `Runtime/UI/NpcSheet.cs`: lớp bày tấm, số đo ở đầu tệp theo đơn vị tờ, bốn hàm bày `Task(lời).Gold(chữ, lệnh)` (kèm `.Drop` cho nút bỏ việc), `Choice`, `Svc`, `Info`. `Hud.RenderNpc` giữ biến `body` (vùng cuộn) và hàm `Say` (dòng tin) để phần của phiên khác cắm vào được (`TntNpcBox(g, n, body, Say)` của Thái Nhất Tháp đã chuyển sang `npcSheet.Task`, `npcSheet.Choice`).
- Lớp trong gốc cây giao diện theo thứ tự `overlay`, `hud` (gồm bảng lớn), `npc`, `top` (toast, băng chữ). Lớp `top` lùi theo lề an toàn như `hud`.
- Chân dung: `Runtime/World/PortraitCam.cs` tách phần chụp của `Portrait3D` (máy quay, RenderTexture, khung hình); `NpcPortrait` dựng model JX2 của NPC ở chỗ khuất, bật máy quay một khung rồi hủy model. Góc 3/4 (`Yaw` 200), khung bán thân (`Fill` 0,46, `Center` 0,78), nền `#2a1c14`.
- `CloseNpc()` vẫn là đóng ngay (đổi map, trọng thương, mở bảng lớn từ tấm); `DismissNpc()` là đóng có hiệu ứng, Esc trong `App.cs` gọi hàm này, giữ nguyên thứ tự xét Esc.
- DevShot: `talk:<id>` chụp thành `<tệp>_talk_<id>.png`; `talk:<id>+` tạm đổi nhân vật thành chưa nhập môn cấp 10 (trang bái sư); `talk:<id>#` hiện kèm một toast.

**Lệch thiết kế và lý do**

- Màn tối: project ở không gian màu Linear nên UI Toolkit trộn màu tuyến tính, đen 45% chỉ tối chừng 20% so với mẫu trình duyệt. Tấm dùng độ đục 0,73 (quy đổi gamma 2,2) để cảnh tối đúng như mẫu. Màn tối 0,55 của bảng lớn (`PanelHost`) chưa quy đổi nên trông nhạt hơn màn tối của tấm, ngược với ý "nhạt hơn" ở mục 3.3; quy đổi cả hai cho thống nhất thì chủ dự án quyết.
- Việc mới: mọi việc NPC giao đều có lời trong hàng của nó (hộp cũ chỉ đọc lời ba việc đầu vì sợ dài quá màn); tấm có vùng cuộn và mẫu `ngang-nhieuviec` đọc đủ bốn lời. Dòng "Đang làm: …" đứng sau các việc mới như mẫu.
- Việc sư môn: nút "Bỏ việc đang làm" nằm trong hàng việc, dưới nút trả (mục 3.2), thay vì đứng cuối hộp sau dòng thưởng.
- Hàng việc không có lời (Kể lại sự việc, Nhận thư hằng ngày, Nhận Hỏa Phụng Linh, nhận, trả việc ngày tuần ở Vạn Kiếm Trũng, Đổi đội, Nhận thưởng vượt ải 7 lượt) chỉ có nút vàng dựng bên phải hàng; không viết thêm lời.
- Hàng lựa chọn có lý do (`…Why` của Game: "Không đủ tiền.", "Cần 3 Phi Yên Thạch.") in lý do đỏ ở dòng dưới như mục 3.2; hộp cũ chỉ đổi màu nút. Lựa chọn khóa theo cấp (mức Tàng Kiếm, bản Kiếm Đãng, ải Vạn Kiếm Trũng, Phạn Thiên Lâm) vẫn không bấm được như cũ, mờ 55%, không có dòng lý do vì chữ nút đã ghi cấp.
- Câu báo sau khi bấm (`npcSay`) là lý do không làm được thì in đỏ, lời NPC kể lại (Kể lại sự việc) giữ màu dòng tin.
- Trang trước, trang sau ở bảng bái sư dùng ấn `truoc`, `sau` (mục 3.2, mẫu `ngang-baisu`) thay mũi tên JX2 `btn_prev`, `btn_next` của hộp cũ.
- NPC không có model JX2 (máy chưa nhập, gói thiếu) thì chân dung luôn là ấn dự phòng, không dựng thân NPC chung để chụp.
- Đang mở tấm mà tới gần NPC (bấm Đi tới, hay tự đi) thì nội dung dựng lại ngay, không chờ dữ liệu đổi.
- Máy tính: nói chuyện với NPC khi đang mở bảng lớn thì đóng bảng đó, vì bảng lớn nằm trên tấm (mục 3.3) và tấm phủ màn tối lên cả màn.
- Thanh cuộn nổi trên lề phải của tấm, không chiếm chỗ của nội dung, để hiện hay ẩn không làm chữ xuống dòng khác đi.
- Toast giữ kiểu cũ (chữ viền tối, không nền, cách đáy lớp HUD 250), chỉ chuyển lên lớp trên cùng. Khi tấm mở, chữ toast nằm đè lên dòng chữ của tấm nên khó đọc; có thêm nền cho toast hay dời chỗ thì chủ dự án quyết (ảnh `talk_jx350_18#` trong DevShot).

**Vòng V3: cửa hàng trong tấm (Phần 4)**

- `Runtime/UI/NpcSheet.Shop.cs`: chế độ quầy hàng của tấm (số đo mục 3.7 ở đầu tệp) và lớp nền `SheetShop`. `NpcShopPanel`, `DoctorPanel`, `MerchantPanel` không còn là bảng lớn: chúng là quầy con của `SheetShop`, giữ nguyên lệnh mua, bán, điều kiện, luật lọc, luật "mạnh hơn đồ mặc". Mọi lời mở ba bảng cũ (nút trong tấm, phím tắt, DevShot `shop-npc:<id>`, `shop-doctor`, `shop-merchant`, dùng Cổ Linh Thạch, bàn đổi thưởng chiến trường) đi qua `PanelHost.Redirect` sang `Hud.OpenShop`: đang ở tấm của đúng NPC thì tấm cao lên thành quầy tại chỗ, không thì mở thẳng quầy; không có NPC trong map thì ẩn nút quay lại. Esc ở quầy có hội thoại thì quay lại hội thoại, bấm lần nữa mới đóng.
- Thẻ chi tiết dùng lại phần dòng số liệu của thẻ đồ và thẻ dược phẩm (`GearUi.CardBody`, `GearUi.PotBody`, kiểu dòng nhãn trái, số phải chữ 14), bỏ khung ngoài.
- Lời rao lấy từ `NpcTalk.cs`: chọn ngẫu nhiên lúc mở quầy, không lặp câu vừa hiện; câu theo tình huống (mua bán xong, thiếu tiền, thiếu điểm sư môn hay Ma Tinh, chọn món chưa mặc được, túi không còn gì bán, chọn món mạnh hơn đồ đang mặc) thay lời rao 4 giây rồi trở lại.
- Hội thoại Hắc Tổng Quản (Vạn Kiếm Trũng) có thêm ô dịch vụ "Tụ Bảo" mở thẻ Uẩn Linh của Tủ áo ở đúng mục Tụ Bảo (`TuAoPanel.WantSec`).
- Lệch thiết kế: cửa hàng sư môn có thêm tab thứ tư "Bộ 4, bộ 5" cho các món đổi Ma Tinh (quầy đổi Ma Tinh của mục 3.7, vai trò cạnh tên đổi thành "Ma Tinh {n}"); tên tab lấy từ dòng hướng dẫn cũ, chờ chủ dự án duyệt (mục 4). Các quầy trang bị NPC khác, bàn đổi thưởng, cửa hàng Cổ Linh Thạch chưa có lời rao nên dòng dưới tên để trống. Nút lọc của tiệm tạp hóa ghi tên phẩm như mẫu (Thường, Tốt, Hiếm, Cực phẩm), bỏ chữ "trở xuống" của bảng cũ; dòng "Bán hết đồ từ phẩm" ẩn ở màn hẹp và cầm dọc. Nút Mua thiếu tiền ghi "Mua {n}" mờ đi kèm lý do đỏ thay cho nút "Thiếu tiền" của bảng cũ. Dòng phụ dưới tên trong thẻ: hàng bày bán ghi loại và phẩm ("Kiếm, phẩm Thường"), món trong túi ghi phẩm và cấp ("Tốt, cấp 60").

**Vòng V2: lời thoại, tranh web**

- Câu ở [loi-thoai-npc.md](loi-thoai-npc.md) mục 3, 4, 5 đã thay đúng chỗ ghi ở cột đầu (Hud, hằng số trong `Core/Data`, `HanhCuocPanel`, `SmithPanel`, `SectTasks`, `QuestsJx2`), giữ chỗ `{ }`, tên nhiệm vụ, chữ trên nút, số liệu. Không thiếu câu nào.
- Lời rao mục 2 nằm ở `Core/Data/NpcTalk.cs` (`SU_MON`, `DUOC_PHAM`, `TAP_HOA`, chọn câu bằng `NpcTalk.Pick` với số ngẫu nhiên của giao diện). Cửa hàng trong tấm (Phần 4) chưa làm nên câu theo tình huống chưa dùng; riêng chủ tiệm tạp hóa hiện một câu mở của `TAP_HOA` làm lời chào trong tấm như mẫu `taphoa0`, chọn lại mỗi lần mở, không lặp câu vừa hiện.
- `PhucLoi/nut_vang.png` lên 512 trên bản web (`BuildWeb.MaxFor` và mục WebGL của `.meta`): bản web nặng thêm khoảng 35 KB (ASTC 6×6, 512 × 199 thay 256 × 100).

## 4. Chưa chốt

1. NPC chibi người hay muông thú (theo quyết định ở nhan-vat.md mục 2).
2. Mục 3: bố cục hội thoại đã ưng; cửa hàng (3.7), hiệu ứng (3.8), lời thoại mới chờ duyệt. Hai điểm cũ đã có đề xuất trong đó: màu nhấn của hội thoại dùng đỏ, vàng sơn mài cố định, không đổi theo phái (mục 3.1); chân dung có, chụp từ model NPC (mục 3.1).
3. Góc máy và ánh sáng khi chụp chân dung NPC: chưa thử trong Unity, agent code chụp vài NPC (người, bé, người đội nón) cho chủ dự án xem.
4. `Role`, `Hint` của nhiều NPC đang trống (Triệu Diên Niên, Học trò Thợ rèn Lưu), nên phần đầu chỉ có tên. Có viết thêm vai trò không thì chủ dự án quyết.
5. Hàng bán ra của Tạp Hóa Lạc Hà: chờ dữ liệu, rồi thêm tab "Mua" cạnh "Bán đồ" theo thẻ hàng của mục 3.7.
6. Tên tab thứ tư của cửa hàng sư môn (món bộ 4, bộ 5 đổi Ma Tinh): code tạm ghi "Bộ 4, bộ 5" (mục 3.10, vòng V3).
7. Lời rao cho các quầy trang bị NPC thường (Chủ tiệm vũ khí, y phục, trang sức), bàn đổi thưởng chiến trường, cửa hàng Cổ Linh Thạch, quầy Hỏa Phụng Tử: chưa có câu, dòng dưới tên đang để trống.
8. **Nhà Sưu Tầm Mật Tịch** (Phụng Tường phủ): đề xuất 27/12/2026, chờ duyệt cùng PR. Model thầy đồ `jx2:passby_075_075_075a:60` (đã có trong game, chưa thấy hình thật trên máy thiết kế), dự phòng thư sinh `jx2:passby_065_065_065a:60`. Lời mở đầu và bảng đổi ở [mat-tich.md](mat-tich.md).
9. **Quân Công Chương ở NPC báo danh chiến trường** (27/12/2026, [../mon-pho-ban.md](../mon-pho-ban.md) mục 2.2): agent code thêm một dòng "Nhận thưởng trận tới: không dùng Quân Công Chương." (hay "dùng 1 {món}, hết trận tự trừ.") và các ô chọn "Không dùng Quân Công Chương", "{món} (có n)" với dòng nhỏ "Công trạng ×…, kinh nghiệm ×…"; thiếu món thì ô mờ kèm câu server "Ngươi không mang theo … thì phải!". Hộp HUD Địa Huyền Cung thêm câu "Bảo Rương Thiên Âm Tinh Lực: mở tốn 20 Tinh Lực (đang có …)." và nhật ký "Xuất hiện Bảo Rương Thiên Âm Tinh Lực: mỗi người mở một lần, tốn 20 điểm Tinh Lực.". Chờ agent thiết kế viết lại.
10. **Thế Lực Ba Phe** (27/12/2026, [../the-luc-ba-phe.md](../the-luc-ba-phe.md)): sáu NPC ở Đại Lý phủ. Lời chào, câu gia nhập, rời, thưởng danh vọng, câu "Ngươi đã gia nhập thế lực khác…", lời thoại chuỗi 313–317, tiến độ "Đánh bại %d/100 Bộ Tộc Phản Loạn", "Thu thập %d/10 …", nút "Ghép Hào Hiệp Giới" lấy nguyên văn server. Các câu sau agent code tự viết, chờ agent thiết kế viết lại:
    - Dòng gợi ý dưới tên NPC (`Hint`): "Thế lực Đại Lý", "Thế lực Thổ Phồn", "Thế lực Tây Hạ", "Quốc Vương Thổ Phồn", "Quốc Vương Tây Hạ", "Công Chúa Tây Hạ".
    - Hộp thoại NPC gia nhập: "Danh vọng thế lực <tên>: <mức>, <n> điểm, mức sau từ <n>."; tên tiệm kèm dấu hai chấm; nút "Đổi <món>", "Đổi 10 <món>", dòng phụ "<mức> có thể đổi. Trả <món trả>."; dòng phụ của nút thưởng "Từ <n> danh vọng thế lực."
    - Dòng gợi ý từng bước chuỗi (`HpStep.Hint` trong `BaPhe.STEPS`): "Gặp Tán Phổ Kham Bố Quốc Vương", "Đánh bại Bộ Tộc Phản Loạn ở Quỳnh Kết", "Thu thập Bích Ngọc Linh Lung của Nhân Kiếm Diệp Mộng ở Vạn Kiếm Trũng", "Thu thập Tiên Ngọc Linh Hoàn ở Thái Hư Cổ Thụ", "Về gặp Tán Phổ Kham Bố Quốc Vương"; dòng theo dõi "Thế Lực Ba Phe · <bước>", "Đã xong, về gặp <người> ở Đại Lý phủ"; hàng việc "Thế Lực Ba Phe: <bước>. <gợi ý>.", "Nộp n Thiên Môn Kim Lệnh để coi như xong <bước>."
    - Nhật ký: "Đã rời thế lực <vùng>.", "Nhận được n danh vọng thế lực <tên> (đang có n).", "Danh vọng thế lực <tên> lên mức <mức>.", "<tiệm>: đổi được <món>.", "Đã xong đoạn chuỗi Thế Lực Ba Phe của Tán Phổ Kham Bố Quốc Vương.", "Ghép trang bị Hào Hiệp: nhận được <món>."
    - Thẻ món (`BaPhe.UseLine`): dòng công dụng của Võ Lâm Minh Tín Vật, Thư Biểu Dương, phối phương, Lưu Li Kim, Linh Thiết, Linh Ngọc, Lôi Viêm Thạch, Bích Ngọc Linh Lung, Tiên Ngọc Linh Hoàn; nhãn "Hào Hiệp" trên thẻ trang bị Hào Hiệp.
    - Ba NPC chưa có model đúng mẫu server (Đoạn Hòa Huyền 张择端, Lý Đức Dực Quốc Vương 大理二皇子, Lý Nguyên Trân Công Chúa 西洋贵妇): client có, chờ nhập bằng `gen_npcs.py` và Unity.
11. **Bát Quái** (27/12/2026, [../bat-quai.md](../bat-quai.md)): Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu) và Công Dã binh, khí, cụ (Tương Dương, Dương Châu, Đại Lý). Câu agent code tự viết hay rút gọn từ server, chờ viết lại:
    - Dòng gợi ý dưới tên (`Hint`): "Kích hoạt trang bị Bát Quái", "Tụ Linh Đỉnh, Linh thạch (Khảm)".
    - Công Dã (`BatQuaiTalk.CD_SAY`, `CD_DINH`): lời chào rút gọn của `gongyeshijia.lua`, câu trước nút "Nhận Tụ Linh Đỉnh", dòng "Tụ Linh Đỉnh của ngươi đang giữ lượt Linh thạch (Khảm) cấp n: x…".
    - Công Dã vòng 3 (`CD_BAO_DIEN`, `CD_ADD_NONE`, `CD_ADD`, `CD_SUIT_NONE`, `CD_DEPOSE`): nút "Lãnh Bát Quái Bảo Điển"; dòng "Vật thêm vào: 2 Xích Thiết Tinh, giá trị 1000." kèm câu giải thích rút gọn từ `how_jihuo_bagua2`, `how_jihuo_bagua3`; nút "Thêm 1 <món> (đặt/có)" với dòng phụ "Giá trị 500 mỗi món, tổng không quá 7000.", nút "Bỏ hết vật thêm vào"; nút "Hợp thành <bộ>" với dòng phụ bốn món, trung bình cấp quẻ, khoảng cấp dòng bộ; nút "Tách <bộ> (n món)" với dòng phụ tỉ lệ mất món; câu khi chưa đủ món của bộ nào (tự viết).
    - Công Dã vòng 4 (`CD_RUT`, `CD_RUT_NONE`, `CD_DRILL_NONE`, `CD_MAKE`, `CD_MAKE_NONE`): câu rút gọn từ `how_get_lingshi`, `how_chouqu`, `hechenglingshi`, câu chưa đủ viên cho phối phương nào (tự viết); nút "Rút Linh thạch (Khảm) từ <món>" với dòng phụ "dòng k <thuộc tính> cấp n (<Nguyên Thạch>); … Mỗi viên thành công x%, phí y; rút được dù một dòng thì trang bị mất."; nút "Dùng Thiên Cơ đồ để giữ lại trang bị" bật tắt; nút "Lấy hào k khỏi <món>" với dòng phụ Âm, Dương, cấp, linh khí, tỉ lệ, phí; nút "Hợp thành <viên tạo ra>" với dòng phụ công thức "2 viên Linh thạch (Khảm) thuộc tính bất kỳ (vị trí tương ứng bất kỳ, cấp 3) → …".
    - Chủ tiệm tạp hóa (`TH_NT`): câu rút gọn lời `yuanshihuode` của Công Dã; chín nút "Mua 1 <Nguyên Thạch> (<giá>)".
    - Thần Du Chân Nhân (`BatQuaiTalk.TD_SAY`, `TD_NONE`): lời `choose_lingqi`, `mianfei_jihuo` đổi "Thái Hư Bát Quái Bài" thành "Vòng Thái Hư Bát Quái"; nút "Kích hoạt <ô>: <tên món>", dòng phụ "Quẻ ☲ Ly cấp n, linh khí 120. Tốn 9 Vòng Thái Hư Bát Quái - Ly và 5 Thần Mộc Bát Quái." hay "Chưa thành trang bị Bát Quái: linh khí x/120, k/3 hào.".
    - Lý do từ chối, nhật ký trong `Game.BatQuai.cs` (giữ câu server khi có: "Ngươi không mặc nó trên người!", "Trang bị trên người ngươi đã kích hoạt rồi.", "Hiện tại ngươi không có … để ở chỗ ta.", "Bạn không đủ số lần ngẫu nhiên để đổi lấy loại đá bạn cần…").
12. **Hoạt động thế lực ngoài thành của Thế Lực Ba Phe** (27/12/2026, [../the-luc-ba-phe.md](../the-luc-ba-phe.md) mục 10): Người Truyền Đạo, người giao Trí Đoạt Kinh Thư, người phát thưởng độ cống hiến ở Thiên Long Tự, Quỳnh Kết, Hưng Khánh. Lời NPC chép nguyên script server; câu agent code tự viết chờ agent thiết kế duyệt:
    - Dòng gợi ý dưới tên NPC (`Hint`): "Người Truyền Đạo", "Trí Đoạt Kinh Thư", "Độ cống hiến thế lực".
    - Người giao việc: nút "Nhận nhiệm vụ [Trí đoạt kinh thư] (tiêu hao 5 điểm tinh lực)" với dòng phụ "Tinh lực n/n."; "Bỏ qua nhiệm vụ [Trí đoạt kinh thư] (3 Thiên Kiêu Lệnh, 5 tinh lực)" với dòng phụ "Hoàn thành ngay và nhận thưởng như khi hỏi nhầm hai lần."; dòng phụ của nút hủy "Kim Cang Kinh đang có bị thu lại, tinh lực đã tiêu không hoàn lại."
    - Người Truyền Đạo: dòng việc "Trong chín Người Truyền Đạo có ba người giữ Kim Cang Kinh. Hỏi nhầm người thì mất nửa sinh lực và quân sĩ kéo tới." với nút "Đoạt kinh thư"; dòng tiến độ "Kim Cang Kinh n/3 ở <bản đồ>, hỏi nhầm n lần".
    - Người phát thưởng: câu "Độ cống hiến hiện tại: n." nối sau lời chào; dòng phụ "Thưởng theo mức cao nhất đạt được: 5.000, 2.100, 1.500, 1.200, 900 điểm."
    - Chủ tiệm vũ khí: nút "Tách <món Linh Đồ> lấy 1 Linh Thiết", dòng phụ "Trang bị bị tiêu hủy, không tốn tiền."; nhật ký "<món> đã bị tách: nhận được 1 Linh Thiết."
    - Bảng theo dõi: "Thế Lực Ba Phe · Trí Đoạt Kinh Thư" với "Đã đủ, về gặp <người giao việc> ở <bản đồ>"; "Thế Lực Ba Phe · Quân Đoàn ở <bản đồ>" với "Giữ <chủ tướng> tới khi tan để nhận thưởng · còn m:ss" hay "Hạ <chủ tướng> để nhận thưởng · còn m:ss".
    - Thẻ món Kim Cang Kinh (`BaPheHd.UseLine`): "Vật nhiệm vụ Trí Đoạt Kinh Thư: đủ 3 quyển thì về trả ở người giao việc của thế lực."
    - Nhật ký trao thưởng: "<nguồn>: nhận được <món>.", "<nguồn>: nhận được n kinh nghiệm.", "Đã đủ: về gặp <người giao việc> ở <bản đồ> trả việc.", "Nhận được Kim Cang Kinh (n/3)."
    - Bốn NPC và ba phó tướng Quân Đoàn chưa có model đúng mẫu server (Đại Lý Truyền Đạo 中年男, Đoạn Khinh Hầu 大理三皇子, Đạt Tây Ông Tắc 藏剑阁总管30, Lý Kế Minh 金骑兵; phó tướng 蚩火大长老, 恶僧, 野利霸岩): client có, chờ nhập bằng `gen_npcs.py` và Unity. Có thêm thẻ Quân Đoàn ở tab Hoạt động bảng Thế Giới không thì chủ dự án quyết (không phải phó bản).
