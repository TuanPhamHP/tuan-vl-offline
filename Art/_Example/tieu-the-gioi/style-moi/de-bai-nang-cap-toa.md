# Đề bài cho agent code: nâng cấp từng tòa ở Tiểu Thế Giới

Chủ dự án chốt 27/12/2026: mỗi khu trên đảo có cấp riêng, nâng ở thẻ Nâng cấp trong màn của khu. Phần luật và số chưa có. Việc của bạn ở bước này là **đề xuất luật để chủ dự án duyệt, chưa code**.

## Tám khu có cấp

Linh điền, Linh súc viên, Tổ Linh Thú, Đan phòng, Khí Phường, Mỏ linh khoáng, Kho, Bến Hư Không. Điện Lõi giữ cấp Lõi như hiện có.

## Cần đề xuất

1. Mỗi khu có tối đa mấy cấp, có bị cấp Lõi hay cảnh chặn không.
2. Mỗi cấp cho được gì. Viết được thành một dòng trước và sau để hiện trên màn.
3. Tốn gì. Màn hiện nguyên khí cộng tối đa 4 loại vật liệu bằng hình.
4. Nâng xong ngay hay mất mấy ngày; nếu mất ngày thì khu có ngừng chạy không.
5. Tranh có 3 dáng cho mỗi tòa: đổi dáng ở cấp nào.
6. Đan phòng đã có nâng lò (`TlUpgradeFurnace`, `FURNACES`), Khí Phường có 4 lò mở theo cảnh (`FORGES`): gộp vào cấp tòa hay để riêng. Bên thiết kế nghiêng về gộp nâng lò vào cấp Đan phòng để người chơi khỏi thấy hai kiểu nâng ở một khu.
7. Ruộng, chỗ nuôi, số linh thú đang mở theo cảnh: giữ, hay chuyển một phần sang cấp khu.
8. Save cũ vào thì mỗi khu ở cấp mấy, để không ai mất thứ đang có.

## Ràng buộc

- Đọc `docs/thiet-ke/tieu-the-gioi.md` và phần thiết kế `docs/thiet-ke/giao-dien/tieu-the-gioi.md` trước.
- Không làm yếu nhân vật hay đảo của save đang chơi.
- Duyệt xong thì ghi luật vào `docs/thiet-ke/tieu-the-gioi.md`, rồi chờ bản thiết kế map mới mới làm giao diện.
