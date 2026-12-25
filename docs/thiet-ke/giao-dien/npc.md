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

Thiết kế ngày 25/12/2026, **chờ chủ dự án duyệt**. Thay hộp nổi giữa màn (`npcBox` trong `Runtime/UI/Hud.cs`) cho mọi NPC. Chỉ đổi khung và cách bày: chữ trên nút, câu thoại, điều kiện, số liệu vẫn do code sinh như cũ.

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
- Mở bảng lớn từ tấm hay bằng phím tắt: tấm đóng. Đóng bảng không mở lại tấm.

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

Bản dùng trong game ở `Assets/Game/Art/Ui/Resources/Ui/Npc/`, nạp bằng `ItemArt.UiPiece("Npc/<tên>")`. Bản mẫu và ảnh gốc ở `Art/_Example/npc/ui/`, `goc/`; cắt bằng `cong-cu/cat.py`.

| Tệp | Cỡ px | Cạnh không giãn (trái, phải, trên, dưới) | Cỡ hiện (đơn vị) |
|---|---|---|---|
| `mep_tam.png` | 292 × 123 | 130, 130, 0, 0 | cao 40, đầu mây 43, `unitySliceScale` 0,33 |
| `quai_keo.png` | 466 × 168 | không cắt | 92 × 33 |
| `nen_hang.png` | 124 × 124 | 46, 46, 46, 46 | góc 14, `unitySliceScale` 0,304 |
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

### 3.7. Prompt cho agent code

Bản để dán ở `Art/_Example/npc/prompt-agent-code.md`, nội dung như sau.

> Thay hộp thoại NPC bằng tấm trượt từ đáy (bottom sheet) theo thiết kế chủ dự án đã duyệt. Lập kế hoạch ngắn, chờ duyệt rồi mới code.
>
> **Chuẩn bị**
>
> 1. Merge `main` (đã có PR thiết kế hội thoại NPC) vào nhánh đang làm, rồi `git lfs pull`. Chạy `chmod -R u+w Assets/Game/Art/Ui/Resources/Ui/Npc`, vì tệp chỉ đọc làm Unity treo khi nhập.
> 2. Đọc `docs/thiet-ke/giao-dien/npc.md` mục 3 (mọi số đo, màu, thời lượng) và xem ảnh trong `Art/_Example/npc/mockup/`, bắt đầu từ `giai-phau.jpg`.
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
> - Giữ nguyên mọi điều kiện, câu, lệnh. Chỉ thay `Btn`, `UiArt.Gold`, `Say` bằng bốn hàm bày: hàng việc (lời kèm nút), hàng lựa chọn (tranh, chữ, giá, lý do, thao tác), ô dịch vụ, dòng tin. Phân mức theo mục 3.2.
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
> **Phần 4: tranh trên bản web**
>
> - `nut_vang.png` đang bị hạ còn 256 px, nút rộng 320 đơn vị trên màn dpr 3 sẽ mờ. Nâng lên 512 ở cả hai nơi: `BuildWeb.MaxFor` và mục WebGL trong tệp `.meta`, vì `Apply` bỏ qua tệp đã ghi đè cỡ nhỏ hơn. Ba tranh `Ui/Npc/` đã để sẵn 512 trong `.meta`. Báo dung lượng web tăng thêm.
>
> **Kiểm tra**
>
> - Test EditMode hiện có phải xanh. Không đụng `Core/`, không đổi save.
> - `FxShotRun` với `-lk-panel talk:jx100_23,talk:jx200_27,talk:jx350_18,talk:jx350_htl` (Sứ giả môn phái, Triệu Diên Niên, Thợ rèn Lưu, Học trò Thợ rèn Lưu), kèm `-lk-hud <tệp.png>`, ở bốn cỡ:
>   - Điện thoại ngang `-lk-res 2868x1320 -lk-dpr 3`.
>   - Màn nhỏ `-lk-res 1334x750 -lk-dpr 2`.
>   - Cầm dọc `-lk-res 1320x2496 -lk-dpr 3`.
>   - Máy tính `-lk-desk -lk-res 1600x900 -lk-dpr 1`.
> - Chụp thêm nhân vật chưa nhập môn cấp 10 ở `talk:jx100_23` để soi trang bái sư. DevShot chưa có cảnh này thì thêm.
> - Soi: tấm che hết cụm chiêu và joystick; thanh HP còn thấy; chữ nút không quá hai dòng, không đè mây vàng; toast nổi trên tấm; nút cuối cuộn tới được, không nằm dưới thanh vuốt.
> - Thử tay: vuốt đóng, chạm vùng tối (nhân vật đứng yên), nhận việc liên tiếp (tấm không nhấp nháy, không nhảy cuộn), bị quái đánh khi đang mở.
>
> **Báo lại**: ảnh bốn cỡ, chỗ nào phải lệch thiết kế và vì sao, rồi ghi vào `npc.md` thành mục 3.8 "Khi code". Đừng tự đổi câu thoại hay chữ nút.

## 4. Chưa chốt

1. NPC chibi người hay muông thú (theo quyết định ở nhan-vat.md mục 2).
2. Mục 3 chờ duyệt. Hai điểm cũ đã có đề xuất trong đó: màu nhấn của hội thoại dùng đỏ, vàng sơn mài cố định, không đổi theo phái (mục 3.1); chân dung có, chụp từ model NPC (mục 3.1).
3. Góc máy và ánh sáng khi chụp chân dung NPC: chưa thử trong Unity, agent code chụp vài NPC (người, bé, người đội nón) cho chủ dự án xem.
4. `Role`, `Hint` của nhiều NPC đang trống (Triệu Diên Niên, Học trò Thợ rèn Lưu), nên phần đầu chỉ có tên. Có viết thêm vai trò không thì chủ dự án quyết.
