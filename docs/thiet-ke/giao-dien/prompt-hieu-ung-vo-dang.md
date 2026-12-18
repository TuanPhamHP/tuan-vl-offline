# Prompt cho agent thiết kế: hình ảnh chiêu thức Võ Đang

Viết ngày 18/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code đang đưa phái Võ Đang vào game theo kế hoạch 16 vòng. Hai vòng đầu đã xong phần chạy: nhánh Đạo Gia đủ 20 chiêu (id `dg_*`), hai ô chiêu chuột trái, chuột phải và phím tắt kiểu VL2. Phần hình thì chưa có gì: vùng chiêu là đĩa tô màu, đạn là chấm tròn, hai ô chuột chỉ có chữ. Agent code sẽ dựng hiệu ứng bằng Particle System của Unity cộng texture sprite: vòng 3 làm hiệu ứng chung theo màu hệ, vòng 11 làm hiệu ứng riêng từng chiêu. Việc của bạn là thiết kế để agent code dựng theo. Bạn không viết code và không đổi số liệu, tên chiêu.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/README.md`: phong cách Cyberpunk cộng Tiên Hiệp, token màu theo phái (mục 3, Võ Đang lam nhạt), hình là tranh 2D raster.
- `docs/thiet-ke/giao-dien/chieu-thuc.md`: hiện trạng và các điểm chưa chốt của mảng chiêu thức (mục 3, điểm 4 và 5 là hai ô chuột, màn cảm ứng).
- `docs/thiet-ke/giao-dien/prompt-icon.md`: icon chiêu đã có prompt riêng. Ở đây chỉ dùng icon, không vẽ lại.
- `docs/thiet-ke/mon-phai/vo-dang.md`: mục 1 (chất cyber chỉ ở hình ảnh: bùa viết bằng linh quang, kiếm khí đổi màu theo hệ), mục 4 (Đạo Gia, kể cả đoạn "Hình ảnh" và các tên lên tầng), mục 5 (Tục Gia).
- `docs/thiet-ke/the-gioi.md` mục 9: định hướng hình ảnh.
- `docs/thiet-ke/trinh-dien-chien-dau.md`: mục 4 (ba pha của một đòn: tiền chiêu, phát chiêu, hậu chiêu), mục 7 (cue hiệu ứng, ưu tiên, không che nhân vật), mục 8 (rung màn hình, phản hồi trúng đòn).
- `docs/thiet-ke/do-hoa-2-5d.md`: góc nhìn isometric 2:1, lớp vẽ.
- Số liệu thật của từng chiêu ở `Assets/Game/Core/Data/Skills.cs`: hệ (`Elem`), kiểu (`Kind`), thời gian thi triển (`Cast`), tầm, bán kính, số nhịp (`Ticks`, `Every`), số luồng (`Count`). Số trong `Hi` là ở cấp 20. Lấy số từ tệp này, đừng đoán.

**Quy ước đo:** một ô của bản đồ bằng một đơn vị của sim; nhân vật cao khoảng 1,7 ô. Mốc trúng của người chơi là 45% thời gian thi triển. Binh khí của nhân vật không cầm trên tay mà bay lơ lửng cạnh vai (ngự binh khí); khi ra đòn, binh khí bay đi theo chiêu.

## 1. Hiệu ứng 20 chiêu Đạo Gia (làm trước)

Với mỗi chiêu chủ động (15 chiêu), ghi các mục sau:
- **Hệ và màu.** Kiếm khí đổi màu theo hệ: Kim trắng bạc, Mộc lục, Thủy lam, Hỏa đỏ cam, Thổ vàng đất, Vô lam nhạt. Lấy mã màu từ token ở README mục 3 hoặc đề xuất token mới cho từng hệ.
- **Bốn pha:**
  - tụ khí, từ lúc bấm tới mốc trúng;
  - phát chiêu, đúng mốc trúng;
  - trúng, trên mỗi kẻ địch;
  - dư âm hoặc vùng kéo dài.
  Mỗi pha ghi hình dạng, kích thước theo ô, thời lượng, chuyển động và quỹ đạo của kiếm bay.
- **Lên tầng.** Tầng 2 và tầng 3 khác tầng 1 thế nào. Chiêu có tên lên tầng riêng thì vẽ theo tên đó: Thái Ất Tam Thanh Kiếm có Đẩu Chuyển Tinh Hà và Nhất Kiếm Hóa Tam Thanh; Thần Môn, Địa Ninh, Chân Vũ, Vô Ngã cũng có phần lên tầng ghi đè ở vo-dang.md mục 4.
- **Phản hồi.** Mức rung màn hình và hit-stop gợi ý, theo thang ở trinh-dien-chien-dau.md mục 8.
- **Dáng nhân vật gợi ý.** Ví dụ: kết ấn tụ khí, vung tay phóng, xoay người chém. Agent code ghép từ bộ clip Quaternius Universal Animation Library, nên chỉ cần tả dáng, không cần làm animation.

Với 5 chiêu bị động, chỉ cần hình nhỏ nếu chiêu đó có lúc "kích hoạt". Ví dụ Ngũ Hành Kiếm Ý đếm số hệ đã trúng, cần một dấu hiệu nhỏ quanh nhân vật.

Ràng buộc để hiệu ứng đọc được trong game:
- Nhìn rõ ở góc isometric, trên nền cỏ ban ngày.
- Thân hiệu ứng (kiếm, bát quái, tường, ngôi sao) dùng màu đặc. Chỉ tia lửa và quầng mới cộng sáng, vì cộng sáng trên nền sáng bị chìm.
- Không che nhân vật. Vùng lớn (Chân Vũ bán kính 6, Thái Cực tới 6) phải mỏng ở giữa để vẫn thấy quái.
- Ít lớp: game chạy trên điện thoại, hiệu ứng có ngân sách theo mức đồ họa.

**Ảnh mẫu.** Vẽ storyboard ba khung (tụ khí, phát chiêu, dư âm) cho các chiêu nổi bật:
- Tích Dương Kiếm Khí, Thái Thanh Kiếm Khí, Triền Mộng Kiếm Ý, Lạc Sương Kiếm Ý;
- Vô Ngã Tâm Pháp (khiên nội lực), Huyền Vũ Kiếm Trận (tường kiếm khí có hình rùa rắn mờ), Ngự Kiếm Quyết (dịch chuyển);
- Bát Quái Kiếm Khí (bát quái xoay trên đất), Vô Thượng Thái Cực Kiếm (thái cực âm dương, nhịp hút rồi nhịp nổ);
- Thái Ất Tam Thanh Kiếm, Thần Môn Thập Tam Kiếm, Chân Vũ Thất Tiệt Kiếm (bảy sao Bắc Đẩu giáng xuống).

Các chiêu còn lại chỉ cần mô tả chữ.

**Texture cho hiệu ứng** (nếu thiết kế cần):
- PNG có kênh alpha, cạnh là lũy thừa của 2 (256 hoặc 512).
- Vẽ trắng xám để game tô theo màu hệ, trừ khi hình bắt buộc nhiều màu.
- Đặt ở `Assets/Game/Art/Fx/VoDang/<tên>.png`.
- Danh sách gợi ý: vệt chém trăng khuyết, vòng bát quái, thái cực, ngôi sao, nét bùa linh quang, vảy mai rùa, tia kiếm khí.
- Chép tệp vào `Assets/` xong thì chạy `chmod -R u+w` trên thư mục đó, vì tệp chỉ đọc làm Unity treo (bẫy trong `claude.unity.md`).

**Nguồn.** Tự vẽ hoặc tự tạo; lấy cảm hứng từ VL2 nhưng không chép sprite, tranh của VL2. Tài nguyên ngoài chỉ dùng loại CC0 hoặc CC BY, có ghi nguồn.

## 2. Hai ô chuột và bảng chọn nhanh

Luật đã chốt nằm ở `vo-cong.md` mục 7. Bản chức năng hiện có do agent code dựng nằm ở `Assets/Game/Runtime/UI/Hud.cs` (`BuildSkills`, `RefreshPicker`) và được tả ở chieu-thuc.md mục 2. HUD đang được làm lại theo bố cục game điện thoại ở phiên khác, nên đọc `Hud.cs` hiện tại để thiết kế khớp. Cần thiết kế:
- **Ô chuột trái, chuột phải:** icon chiêu, nhãn trái và phải, phím tắt ở góc icon, vòng hồi chiêu, trạng thái thiếu nội lực, ô trống, hiệu ứng khi một chiêu vừa được nạp vào ô bằng phím tắt.
- **Bảng chọn nhanh:** lưới icon các chiêu chủ động đã học, phím đã gán và ô chuột mà phím đó nạp vào, trạng thái trỏ chuột (lúc này bấm phím là gán).
- **Màn cảm ứng:** không có chuột phải, cũng không có phím. Bố trí tạm hiện tại là chạm ô thì tung chiêu ở ô đó, nút "Đổi" mở bảng chọn. Đề xuất bố trí chính thức.

Sản phẩm: mockup PNG kèm thông số (cỡ theo đơn vị panel, token màu, trạng thái).

## 3. Chữ trên đầu nhân vật

- "Tầng 2", "Tầng 3" khi chiêu lên tầng.
- Chữ trạng thái khi quái dính hiệu ứng: Trói, Chậm, Khóa tay (giảm tốc ra đòn), Giảm công, Đánh ngã, Choáng.
- Gợi ý màu số sát thương theo hệ của chiêu, nếu thấy cần.

## 4. Tục Gia (làm sau, khi Đạo Gia đã duyệt)

Gồm hình bút bay (loại vũ khí mới `brush`: cần cả tranh 2D của món đồ lẫn hình nhỏ trên nhân vật, theo `trang-bi.md` và `giao-dien/trang-bi.md`) và hiệu ứng 11 chiêu chủ động Tục Gia, theo cùng quy cách mục 1. Chất riêng của nhánh: nét chữ linh quang tan nhanh khi điểm huyệt, bảy điểm Bắc Đẩu trên người mục tiêu, thân người nhòe thành vệt mực khi ẩn thân (vo-dang.md mục 5).

## 5. Quy trình

1. Đề xuất cho chủ dự án duyệt. Nếu tiện, dùng một trang duyệt có nút Duyệt và Cần sửa cho từng chiêu.
2. Ghi bản đã duyệt vào `docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md` (tệp mới, phần hai ô chuột thì ghi vào `chieu-thuc.md`). Ảnh mẫu đặt ở `docs/thiet-ke/giao-dien/mau/vo-dang/`; ảnh mẫu chỉ để tham khảo, build không dùng.
3. Mở PR vào `main`.
4. Viết prompt cho agent code nêu tệp nào cần đọc và thứ tự làm.

Agent code đang làm song song vòng 3 (hiệu ứng chung theo màu hệ, chưa riêng từng chiêu); bản thiết kế của bạn dùng ở vòng 11.
