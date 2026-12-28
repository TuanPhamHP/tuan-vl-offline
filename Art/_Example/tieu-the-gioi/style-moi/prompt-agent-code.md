# Prompt cho agent code: Tiểu Thế Giới bản 2

Dán nguyên phần dưới cho agent code ở máy local.

---

Làm lại phần nhìn của Tiểu Thế Giới theo thiết kế chủ dự án đã duyệt ngày 28/12/2026: map 2D kéo và zoom, 17 màn khu, màn tính năng riêng, thoại cư dân và biển quảng cáo mới. Lập kế hoạch ngắn, chờ duyệt rồi mới code.

**Chuẩn bị**

1. Lấy `main` mới nhất (đã merge cả hai PR thiết kế bản 2, trong `Pack2/` phải có `toa_truong.png` và `bien_rong.png`), rồi `git lfs pull -I "Assets/Game/Art/TieuTheGioi/Pack2/*,Art/_Example/tieu-the-gioi/style-moi/**"`.
2. Đọc `docs/thiet-ke/giao-dien/tieu-the-gioi-2.md` (tất cả), `docs/thiet-ke/tieu-the-gioi.md` (luật), `Art/_Example/tieu-the-gioi/style-moi/thoai/quy-cach.md`, `style-moi/de-bai-nang-cap-toa.md`.
3. Xem ảnh `style-moi/mockup/` và `style-moi/man-khu/khu/`. Muốn soi một cảnh dựng từ dữ liệu: `python3 -m http.server` ở gốc repo, mở `Art/_Example/tieu-the-gioi/style-moi/cong-cu/xem-bo-tri.html?canh=cu&nguoi=12`. Xong thì tắt máy chủ.

**Trong kế hoạch phải có đề xuất luật cho chủ dự án duyệt** (chưa duyệt thì chưa code phần đó, phần khác vẫn làm):

- Nâng cấp từng tòa: trả lời 8 câu trong `de-bai-nang-cap-toa.md`, gồm dáng 1, 2, 3 đổi ở cấp nào.
- Mốc mở ruộng từ 24 tới 60 ô, kèm ảnh hưởng tới thu hoạch và số linh thú trồng.
- Cỡ đảo theo cảnh: thiết kế đề xuất cảnh 1, cảnh 2 tới 8, cảnh 9 tới 12.

Trong lúc chờ: ruộng giữ số ô hiện tại, mọi tòa dùng dáng 1, chưa hiện thẻ Nâng cấp mới. Nâng lò Đan phòng giữ như đang có.

**Phần 1: gói tranh** (`UI/TtgArt.cs`, `Editor/BuildWeb.cs` hàm `PackTtg`)

- `DIR` trỏ sang `Pack2/`. `bo-tri.json`, `thoai.json` cũng nằm trong gói, đọc bằng `TextAsset`; `PackTtg` hiện chỉ gom `*.png` nên phải thêm.
- Tách gói: một gói chung, một gói nền map, mỗi khu một gói nền (`nen_<id>_*`). Nền khu tải khi vào khu, ra khu thì giải phóng cả texture. Hai từ điển đệm trong `TtgArt` đang giữ mãi, cần cho phép bỏ theo nhóm. Đo xong thấy cách khác tốt hơn thì ghi vào kế hoạch.
- Khóa đổi tên và khóa bỏ: mục 10 của tài liệu. Xóa `SPARE` nếu không còn dùng.

**Phần 2: map tổng** (`UI/TheLucView.cs`, thay `World/TtgIsland.cs`)

- Dựng theo mục 2, 3, 4: nền 6 mảnh, vật rời từ `map.<cỡ>`, giữ thứ tự mảng.
- Kéo, zoom 1 tới 2,4 (cuộn chuột, chụm hai ngón), kéo quá 8 đơn vị không tính là bấm. Vùng bấm là đa giác `vung`.
- Nút "Tên khu" bật, tắt nhãn, nhớ lựa chọn trong cài đặt máy, không ghi vào save.
- Nhân vật chính không vào đảo nữa: bỏ hóa thân, joystick và camera của đảo. Thân thật và auto ở ngoài vẫn chạy như hiện nay, vẫn báo khi máu cạn.

**Phần 3: màn khu**

- Một lớp dùng chung cho 17 khu, đọc `khu[]`. Mỗi lúc chỉ một tầng trong bộ nhớ. Chuyển tầng bằng mây che, không phóng camera.
- Người, thú theo mục 5, đồ nghề theo mục 6. Linh thú đang giao việc nào thì đứng ở khu của việc đó, con nghỉ ở Tổ Linh Thú.
- Năm khu sinh hoạt mới và quán ăn không có nút vàng, không nâng cấp, tòa chỉ một dáng (vật không có trường `toa` thì tên tệp là đúng `t`).
- Biển quảng cáo (vật có `qc`) theo mục 9: viết câu `to` vào ô `o_chu`, bấm biển thì câu `nho` hiện trong bong bóng. Chữ nằm cùng lớp với biển để vật phía trước che được. Vùng bấm trên điện thoại không nhỏ hơn 44 điểm.
- Mưa (`mua`) chỉ vẽ trong màn khu.

**Phần 4: thoại** (thay `AMBIENT_TALK`, `AMBIENT_REPLY`, `AMBIENT_KID_TALK` trong `Core/Data/TheLuc.cs` và chỗ dùng trong `TheLucView.People.cs`)

- Đọc `thoai.json`. Chọn đoạn theo khu, vai đang có mặt, đêm, mưa. Nhịp ở mục 9. Vai đi tới đứng cạnh nhau, quay mặt vào nhau rồi mới nói.
- Dùng bộ ngẫu nhiên riêng của giao diện, không đụng RNG của luật.

**Phần 5: màn tính năng** (`TheLucView.Panels.cs`, `TheLucView.Rooms.cs`, `TtgUi`)

- Khuôn, màu, cỡ ở mục 8, số đo lấy từ `cong-cu/man.html` và `base.css`. Làm theo thứ tự: Điện Lõi, Đan phòng, Linh điền, Tổ Linh Thú, Linh súc viên, Mỏ, Kho, Bến Hư Không, Khí Phường.
- Giữ nguyên mọi lệnh và luật đang gọi, chỉ đổi phần nhìn. Thẻ chưa có mẫu riêng thì đặt nội dung cũ vào khuôn mới.
- Icon đồ JX2 vẫn lấy từ `ItemArt.Of`. Số trong ảnh mẫu là ví dụ, đọc số thật từ game.

**Phần 6: dọn**

- Khi không còn chỗ nào dùng: xóa `Pack/`, `TtgIsland.cs`, phần model NPC chỉ phục vụ đảo, và sửa đường dẫn `Pack` trong `TheLucTests.cs` (khoảng dòng 319), test `AMBIENT_*` (khoảng dòng 409). Tìm lại theo tên vì số dòng có thể đã đổi.
- Cập nhật dòng trạng thái ở đầu `tieu-the-gioi-2.md`.

**Kiểm tra**

- Test: mọi tên tranh trong `bo-tri.json` (gồm 3 dáng tòa, `vai`, nền khu, nền map) có tệp trong `Pack2/`; mỗi số từ 1 tới 30 trong `quang_cao` có đúng một biển trong `khu[]`, mọi loại biển có `qc` đều có `o_chu`; mọi vai trong `thoai.json` có trong `vai` hoặc là cây, tòa; mọi khóa tranh trong mã có tệp; save cũ nạp được, không mất gì.
- DevShot: map ba cỡ, có nhãn và không nhãn; đủ 17 khu, chữ trên 30 biển không tràn ô, không ngắt giữa chữ; 11 màn tính năng; cả khổ điện thoại ngang. So cạnh ảnh mẫu.
- Vào ra lần lượt 17 khu hai vòng: bộ nhớ texture phải về lại mức ban đầu, không tăng dần.
- Build web: báo dung lượng từng gói và tệp data chính (trần 25 MiB mỗi tệp). Báo FPS trong màn Khu dân cư, là khu đông vật nhất.
- Đang đứng trong đảo thì auto ngoài kia vẫn đánh, vẫn nhận đồ.
- Làm đúng mục "RAM và tiến trình ngầm" trong `CLAUDE.md`: một Unity mỗi lúc, xong thì dọn tiến trình.
- Không chạy sim, trừ khi luật ruộng hay nâng cấp được duyệt làm đổi thu hoạch và chủ dự án bảo chạy.

Chỗ nào phải lệch thiết kế thì báo lại, đừng tự đổi tên, câu thoại hay vẽ tranh thay.
