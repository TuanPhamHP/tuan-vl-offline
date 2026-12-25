# Prompt cho agent code: hội thoại NPC dạng bottom sheet

Dán nguyên phần dưới cho agent code ở máy local, sau khi PR thiết kế đã merge.

---

Thay hộp thoại NPC bằng tấm trượt từ đáy (bottom sheet) theo thiết kế chủ dự án đã duyệt. Lập kế hoạch ngắn, chờ duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` (đã có PR thiết kế hội thoại NPC) vào nhánh đang làm, rồi `git lfs pull`. Chạy `chmod -R u+w Assets/Game/Art/Ui/Resources/Ui/Npc`, vì tệp chỉ đọc làm Unity treo khi nhập.
2. Đọc `docs/thiet-ke/giao-dien/npc.md` mục 3 (mọi số đo, màu, thời lượng) và xem ảnh trong `Art/_Example/npc/mockup/`, bắt đầu từ `giai-phau.jpg`.
3. Tên hàm dưới đây lấy từ `main` ngày 25/12/2026. Nhánh local mới hơn thì theo nhánh local.

**Phần 1: khung tấm** (tệp mới `Runtime/UI/NpcSheet.cs`)

- Dựng lớp `npcLayer` trong `root`, sau `hud`: màn tối, tấm, mép, quai, phần đầu, vùng cuộn, dải dịch vụ, chừa đáy. Bỏ `npcBox` trong `Hud.cs`. `OpenNpc`, `CloseNpc` giữ tên và chữ ký vì nhiều chỗ đang gọi.
- Hằng số để đầu tệp, theo đơn vị tờ: `MAX_W 1180`, `PC_W 1040`, `MAX_H 0.76 / 0.70 / 0.60` (ngang, dọc, máy tính), `DIM 0.45`, `HEAD_H 66`, `EDGE_H 40`, `ROW_H 80`, `GOLD_H 64`, `GOLD_W 320 / 304 / 360`, `NARROW 900`, `CHOICE_H 60`, `SVC_W 124`, `SVC_H 84`, `CLOSE_HIT 56`, `GAP 6`, `PAD 14`, `BOTTOM_MIN 26 / 8`, `OPEN_MS 220`, `CLOSE_MS 160`, `DRAG_CLOSE 0.25`, `FLING 800`, `TAP_LOCK_MS 150`, `FAR_S 0.5`.
- `FitRoot` đang áp lề an toàn lên `hud`. `npcLayer` phủ cả màn, tự cộng lề an toàn vào lề nội dung.
- Chuyển toast và băng chữ lên lớp trên cùng. Thứ tự lớp ở mục 3.3.
- Chân dung: tách phần chụp của `Portrait3D` để chụp được model NPC, chụp một lần khi mở rồi nhả máy quay. Dữ liệu model chưa tải xong thì hiện ấn dự phòng, có thì thay.

**Phần 2: nội dung** (`RenderNpc`, `SectTaskBox`, `SectPager`)

- Giữ nguyên mọi điều kiện, câu, lệnh. Chỉ thay `Btn`, `UiArt.Gold`, `Say` bằng bốn hàm bày: hàng việc (lời kèm nút), hàng lựa chọn (tranh, chữ, giá, lý do, thao tác), ô dịch vụ, dòng tin. Phân mức theo mục 3.2.
- Câu `Say` đứng ngay trước hay sau một nút và nói về nút đó thì đưa vào cùng hàng. Việc trả đứng trước việc nhận.
- `UiArt.Gold` hiện không xuống dòng; thêm tham số cho chữ hai dòng, không đổi các chỗ đang gọi.
- `SECT_PAGE` thành 6. Thêm luật icon ở mục 3.6 vào cuối `UiIcons.RULES`.
- Khi `g.Rev` đổi thì vẽ lại nội dung nhưng giữ vị trí cuộn và chiều cao tấm.

**Phần 3: thao tác**

- Chuyển động, vuốt, khóa chạm 150 ms, tự đóng khi đi xa, đổi map, trọng thương theo mục 3.4. Thời gian chạy theo giờ thật, không theo nhịp sim.
- Chạm vùng tối phải nuốt sự kiện. Kiểm rằng `App` không nhận thành lệnh đi hay đánh. Mở tấm thì gọi `StickUp()`.
- Esc giữ thứ tự hiện có trong `App.cs`.

**Phần 4: tranh trên bản web**

- `nut_vang.png` đang bị hạ còn 256 px, nút rộng 320 đơn vị trên màn dpr 3 sẽ mờ. Nâng lên 512 ở cả hai nơi: `BuildWeb.MaxFor` và mục WebGL trong tệp `.meta`, vì `Apply` bỏ qua tệp đã ghi đè cỡ nhỏ hơn. Ba tranh `Ui/Npc/` đã để sẵn 512 trong `.meta`. Báo dung lượng web tăng thêm.

**Kiểm tra**

- Test EditMode hiện có phải xanh. Không đụng `Core/`, không đổi save.
- `FxShotRun` với `-lk-panel talk:jx100_23,talk:jx200_27,talk:jx350_18,talk:jx350_htl` (Sứ giả môn phái, Triệu Diên Niên, Thợ rèn Lưu, Học trò Thợ rèn Lưu), kèm `-lk-hud <tệp.png>`, ở bốn cỡ:
  - Điện thoại ngang `-lk-res 2868x1320 -lk-dpr 3`.
  - Màn nhỏ `-lk-res 1334x750 -lk-dpr 2`.
  - Cầm dọc `-lk-res 1320x2496 -lk-dpr 3`.
  - Máy tính `-lk-desk -lk-res 1600x900 -lk-dpr 1`.
- Chụp thêm nhân vật chưa nhập môn cấp 10 ở `talk:jx100_23` để soi trang bái sư. DevShot chưa có cảnh này thì thêm.
- Soi: tấm che hết cụm chiêu và joystick; thanh HP còn thấy; chữ nút không quá hai dòng, không đè mây vàng; toast nổi trên tấm; nút cuối cuộn tới được, không nằm dưới thanh vuốt.
- Thử tay: vuốt đóng, chạm vùng tối (nhân vật đứng yên), nhận việc liên tiếp (tấm không nhấp nháy, không nhảy cuộn), bị quái đánh khi đang mở.

**Báo lại**: ảnh bốn cỡ, chỗ nào phải lệch thiết kế và vì sao, rồi ghi vào `npc.md` thành mục 3.8 "Khi code". Đừng tự đổi câu thoại hay chữ nút.
