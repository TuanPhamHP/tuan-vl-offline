# Prompt cho agent thiết kế: icon chiêu thức và icon HUD

Viết ngày 18/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở repo `TuanPhamHP/tuan-vl-offline` (thư mục `~/personal/LacKiem`). HUD mới theo bố cục game điện thoại đang dùng **icon tạm vẽ bằng code**. Việc của bạn: vẽ bộ tranh icon thật để thay vào.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/README.md`: phong cách Cyberpunk cộng Tiên Hiệp, token màu (mục 3), quyết định "hình là tranh 2D raster".
- `docs/thiet-ke/giao-dien/chieu-thuc.md`: icon chiêu là PNG 128 × 128, chốt 18/12/2026.
- `docs/thiet-ke/the-gioi.md`: giọng, linh thạch và linh quang (mục 1, 9).
- `docs/thiet-ke/vo-cong.md`, `docs/thiet-ke/mon-phai/*.md`: ý nghĩa từng chiêu.
- Dữ liệu chiêu thật lấy ở `Assets/Game/Core/Data/Skills.cs`: Id, Name, Sect, Elem, Kind. Danh sách chiêu đang được làm lại theo từng phái, nên luôn lấy danh sách từ tệp này lúc vẽ, đừng dựa vào bảng cũ.

## 1. Quy cách chung

- PNG 8 bit có kênh alpha, kích thước đúng 128 × 128.
- Mỗi icon một tệp. Đặt tên theo id, chữ thường, không dấu, không khoảng trắng.
- Hiện trên nút **tròn**: chủ thể nằm gọn trong vòng tròn đường kính 108 px ở giữa. Bốn góc có thể bị cắt.
- Viền và vòng hồi chiêu do game vẽ, **không vẽ khung, không viết chữ, không đánh số** trong tranh.
- Phải đọc được ở cỡ 56 px trên điện thoại: một chủ thể rõ, tương phản cao, không chi tiết li ti.
- Không có chữ tiếng Anh hay bất kỳ chữ nào trong tranh.
- Sau khi chép tệp vào `Assets/` phải chạy `chmod -R u+w` trên thư mục đó. Tệp chỉ đọc làm Unity treo cứng (xem bẫy trong `claude.unity.md`).

## 2. Icon chiêu thức

**Đường dẫn:** `Assets/Game/Art/Icons/Resources/Icons/Skills/<id chiêu>.png`.

Quy tắc hình, để chiêu cũ và chiêu mới cùng một kiểu:
- **Nền** đặc, kín cả ô: trời đêm có tinh vân. Màu tinh vân theo ngũ hành `Elem`:
  - kim: vàng kim, trắng bạc
  - mộc: xanh lục ngọc
  - thủy: lam băng
  - hỏa: đỏ cam
  - thổ: nâu vàng đất
  - vô (không hệ): tím nhạt, trắng ngà
- **Chủ thể** ở giữa, theo tên và ý nghĩa của chiêu. Chủ thể là binh khí, thủ ấn, linh thú, hiện tượng (sóng khí, kiếm trận, cánh sen, độc cổ…), có ánh linh quang mạch in mảnh đúng chất cyber của dự án.
- **Loại chiêu `Kind` thể hiện bằng bố cục:**
  - `strike` (đòn cận chiến): vệt chém chéo
  - `bolt` (phóng xa): vật bay có vệt sáng
  - `nova`, `blast` (diện rộng): vòng sóng tỏa
  - `dash` (lướt): vệt chuyển động ngang
  - `buff` (tăng lực): quầng bao quanh
  - `heal` (hồi máu): ánh sáng dịu, hoa sen
  - `summon` (triệu hồi): sinh vật nhỏ
  - `passive` (nội công): biểu tượng tĩnh như ấn, ngọc, sách, vòng thái cực; mờ hơn chiêu chủ động
- **Cùng một phái** dùng chung một sắc phụ: Thiếu Lâm cam, Võ Đang lam nhạt, Nga Mi hồng, Đường Môn vàng hổ phách, Ngũ Độc tím, Tân Thủ nâu đồng (`--ac2` trong README mục 3).

**Làm trước:** Tân Thủ (`tt1`, `tt2`) và phái Võ Đang (khoảng 20 chiêu `dg_*`, vừa làm lại theo kiểu mới). Các phái khác làm khi tài liệu môn phái của phái đó đã chốt.

## 3. Icon tính năng trên HUD

> **Đã thay (20/12/2026):** quy cách icon HUD mới (vẽ màu đầy đủ theo kiểu icon Phúc Lợi, đặt trên đế tròn chung) ở [hud.md](hud.md). Phần dưới chỉ còn để tra cứu bộ cũ.

**Đường dẫn:** `Assets/Game/Art/Icons/Resources/Icons/Hud/<tên>.png`.

Quy cách:
- Nền trong suốt; một biểu tượng dạng huy hiệu kim loại tối có viền linh quang màu trung tính, để game tự tô màu nhấn theo phái.
- Cùng độ dày nét, cùng góc nhìn chính diện.

| Tên tệp | Ý nghĩa | Gợi ý hình |
| --- | --- | --- |
| `tui_do` | Túi đồ | túi vải buộc dây có viên linh thạch |
| `nhan_vat` | Nhân vật | bóng người tiên hiệp đứng nghiêng |
| `vo_cong` | Võ công | quyển bí kíp mở có kiếm |
| `nhiem_vu` | Nhiệm vụ | cuộn giấy niêm phong |
| `ban_do` | Bản đồ | la bàn phong thủy |
| `cai_dat` | Cài đặt | bánh xe pháp luân |
| `auto` | Tự động | hai kiếm bắt chéo quanh vòng xoáy |
| `khoa` | Khóa mục tiêu | vòng ngắm có bốn mũi |
| `danh_thuong` | Nút đánh thường (nền dùng chung khi phái chưa có icon riêng) | nắm tay và vệt chém |
| `nhat` | Nhặt đồ | bàn tay nắm linh thạch |

## 4. Mẫu prompt tạo ảnh

Viết bằng tiếng Anh. Thay phần trong ngoặc nhọn; tạo 3–4 bản mỗi icon rồi chọn bản đọc rõ nhất ở cỡ nhỏ.

```
Game skill icon, square 1:1, xianxia fantasy with subtle cyber spirit-circuit glow, {chủ thể bằng tiếng Anh, ví dụ: a translucent crystal sword splitting into a ring of seven flying swords}, centered composition that fits inside a circle, dark night sky nebula background in {màu theo ngũ hành}, thin glowing {màu phái} circuit-like light lines, painterly hand-painted 2D game art, high contrast, readable at small size, no text, no letters, no frame, no border
```

Icon HUD:

```
Game UI icon, square 1:1, emblem of {chủ thể}, dark forged metal with thin neutral glowing circuit-line accents, xianxia style, flat front view, bold readable silhouette, transparent background, no text, no frame
```

## 5. Quy trình

1. Đề xuất 3 icon mẫu trước (`tt1`, `dg_kiemphap`, `tui_do`) để chủ dự án duyệt phong cách.
2. Duyệt xong mới vẽ cả lượt. Ghi công cụ tạo ảnh và ngày tạo vào `Assets/Game/Art/Icons/NGUON.txt`.
3. Mở PR vào `main` của `tuan-vl-offline`. Agent code sẽ nối tranh vào HUD: icon chiêu tra theo id, thiếu tranh thì giữ hình tạm vẽ bằng code.
