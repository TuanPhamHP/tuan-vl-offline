# Prompt cho agent code: hiệu ứng chiêu Võ Đang Đạo Gia, hai ô chuột, chữ trên đầu

Dán nguyên phần dưới cho agent code ở máy local (repo Unity `~/personal/LacKiem`).

---

Việc: dựng phần hình cho 20 chiêu Võ Đang Đạo Gia, hình hai ô chuột + bảng chọn nhanh + bố trí cảm ứng, và chữ trên đầu nhân vật, theo thiết kế đã được chủ dự án duyệt ngày 18/12/2026. Kéo `main` mới nhất (có PR thiết kế hiệu ứng Võ Đang) trước khi làm.

## Đọc trước

1. `CLAUDE.md`, `claude.unity.md` (quy tắc Unity, UI Toolkit, bẫy tệp chỉ đọc).
2. `docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md`: nguồn chính. Mục 2 là hệ thống chung (màu, vòng bùa, bốn pha và cue, không che nhân vật, hình lên tầng, texture), mục 3 từng chiêu, mục 4 bị động, mục 5 chữ trên đầu, mục 6 ghi chú cho bạn.
3. `docs/thiet-ke/giao-dien/chieu-thuc.md` mục 4: hai ô chuột, bảng chọn nhanh, cảm ứng; mockup `docs/thiet-ke/giao-dien/mau/vo-dang/hud-o-chuot.png`.
4. Storyboard `docs/thiet-ke/giao-dien/mau/vo-dang/storyboard/<id>.png` (12 chiêu, đúng tỉ lệ lưới 2:1, có thước 1 ô).
5. `docs/thiet-ke/trinh-dien-chien-dau.md` mục 4, 6.6, 7, 8, 10.2, 14 (Director, cue P0–P4, ngân sách, Feedback).
6. `docs/thiet-ke/mon-phai/vo-dang.md` mục 4 (số liệu, tầng chiêu có tên), `docs/thiet-ke/vo-cong.md` mục 7 (luật ô chuột).

## Ràng buộc

- Không đổi số liệu chiêu, tên chiêu, mốc ra đòn hay logic sim. Hình đọc thời điểm từ cue, không cứng hóa số giây.
- Không đổi save. Bộ chiêu cảm ứng lưu trong file cài đặt.
- Thân hiệu ứng trộn thường màu hệ (= `SkillDef.Color`) + viền tối; chỉ quầng, tia lửa cộng sáng. Vùng lớn chỉ đặc ở vành ngoài.
- Pool sprite và hạt; không Instantiate/Destroy mỗi đòn. Tôn trọng ngân sách theo mức đồ họa; mức Thấp chỉ giữ Phát chiêu + Trúng bản rút gọn.
- Rung qua `Feedback(cue)`, lấy max, trần 1,2; hit-stop chỉ đòn mạnh hoặc chí mạng như từng chiêu ghi.
- Texture ở `Assets/Game/Art/Fx/VoDang/` (12 PNG trắng xám, cạnh lũy thừa 2). Nếu bạn nạp qua `Resources` thì được chuyển thư mục (git mv, giữ .meta) như đã làm với icon, rồi báo lại. Sau khi chép hay chuyển tệp vào `Assets/`, chạy `chmod -R u+w` thư mục đó.
- Chỗ phải lệch thiết kế (hiệu năng, cơ chế chưa có) thì báo lại chủ dự án, không tự đổi thiết kế. Không tự vẽ hình mới ngoài tài liệu; thiếu thì ghi vào mục "Chưa chốt" của file thiết kế.

## Thứ tự làm (mỗi bước một commit, chờ duyệt kế hoạch trước khi code)

1. **Nền chung:** nhập texture (import: alpha, không nén mất alpha, wrap Clamp, `mai_rua` Repeat; `hat`, `net_bua` là lưới ô, xem bảng ô ở mục 2.6), bảng màu hệ (thân, viền, quầng) lấy thân từ `SkillDef.Color`, bộ dựng vòng bùa linh quang dùng chung (mục 2.2), hình mặc định bốn pha (mục 2.3) và hình lên tầng mặc định (mục 2.5).
2. **Chữ trên đầu** (mục 5): "Tầng 2", "Tầng 3" kèm tên tầng; chữ trạng thái Trói, Chậm, Khóa tay, Giảm công, Đánh ngã, Choáng với màu ở bảng; số sát thương pha 60% trắng với màu thân của hệ (Vô giữ trắng, chí mạng giữ vàng to). Kiểm sự kiện sát thương có báo khắc hệ không; có thì thêm chữ nhỏ "Khắc".
3. **Chiêu theo nhóm**, soi bằng phòng thử chiêu, so với storyboard:
   - a. Đạn: Kiếm Pháp, Tích Dương, Tam Thanh (gồm Đẩu Chuyển Tinh Hà, Nhất Kiếm Hóa Tam Thanh), Thiên Thanh.
   - b. Vùng nhỏ, khống chế: Triền Mộng, Lạc Sương, Thần Môn, Địa Ninh.
   - c. Cận chiến và lướt: Thái Thanh (vẽ theo ±66° của sim, xem mục 6), Ngự Kiếm.
   - d. Vùng lớn: Bát Quái, Thái Cực (chưa có hệ khắc thì dùng màu Vô), Chân Vũ, Huyền Vũ (tường 5 ô vẽ qua tâm vùng tạm).
   - e. Vô Ngã (khiên duy trì) và 5 bị động.
4. **Hai ô chuột và bảng chọn nhanh** (`Runtime/UI/Hud.cs`, `HudLayout.cs`, USS): khung tròn tint, nhãn Trái/Phải, chip phím, cấp chiêu, hồi chiêu (quạt 62% + số giây + vòng `--ac2`), thiếu nội lực, chưa học, ô trống, chớp khi nạp phím (thay viền trắng 0,4 s hiện nay); bảng chọn lưới 5 cột thay danh sách chữ trong `RefreshPicker`.
5. **Cảm ứng:** 1 ô to + 6 ô cung theo số trong chieu-thuc.md mục 4, chạm là tung, giữ 0,4 s mở bảng chọn cho ô đó, bỏ chip "Đổi".

## Kiểm tra

- Biên dịch Unity không lỗi, Console sạch khi vào map và tung đủ 15 chiêu ở phòng thử chiêu.
- Test sim và test chế độ chơi như `claude.unity.md` (không được đổi kết quả sim vì chỉ đụng phần hình).
- Chụp mỗi chiêu một ảnh ở mốc Trúng, góc máy game, nền cỏ ban ngày, mức Cao và mức Thấp; gửi chủ dự án so với storyboard.
- Đo FPS trận đông (7 quái, tung chiêu liên tục) trước và sau ở mức Trung bình; báo số.

Lập kế hoạch theo các bước trên, liệt kê tệp sẽ sửa và chỗ nào thấy phải lệch thiết kế, rồi chờ duyệt.
