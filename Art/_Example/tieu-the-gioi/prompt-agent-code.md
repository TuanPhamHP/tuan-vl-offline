# Prompt cho agent code: Tiểu Thế Giới, phần nhìn

Dán từ đây xuống.

---

Việc: thay toàn bộ phần nhìn của Tiểu Thế Giới theo thiết kế chủ dự án đã duyệt ngày 24/12/2026. Logic vòng 1–4 đã có trong `Assets/Game/Core/Data/TheLuc.cs` và lõi thì giữ, không viết lại, không đổi luật hay số.

## Đọc trước

1. `CLAUDE.md`
2. `docs/thiet-ke/tieu-the-gioi.md`: luật
3. `docs/thiet-ke/giao-dien/tieu-the-gioi.md`: thiết kế, nguồn chính của việc này
4. `docs/thiet-ke/giao-dien/thanh-ve-tay.md`, `hud.md`
5. Mockup `Art/_Example/tieu-the-gioi/mockup/`, bảng tranh `Art/_Example/tieu-the-gioi/bang-tranh.tsv`

Kiểm lại hiện trạng code trước, vì mô tả dưới đây dựa trên bản ngày 24/12. Lập kế hoạch cho vòng 0 và vòng 1, chờ chủ dự án duyệt rồi mới code. Mỗi vòng xong thì báo và chờ duyệt.

## Quy tắc

- Máy chỉ chạy một Unity mỗi lúc, luôn trong `systemd-run` giới hạn RAM như CLAUDE.md. Có agent khác sửa cùng repo: chỉ commit tệp của mình.
- Cấm dùng hình dựng tạm: mọi tệp trong `Resources/Ui/TheLuc`, `gen_art.py`, `gen_son_mon.py`. Thiếu tranh thì báo, không tự vẽ, không tự đặt tên hay viết lời dẫn.
- Icon món đồ luôn lấy từ `ItemArt.Of(it, small)`.
- Lõi (`Core`) không phụ thuộc phần nhìn. Kết quả sim không được đổi vì việc này.
- Lệch thiết kế vì hiệu năng hay kỹ thuật thì hỏi, đừng tự đổi.

## Tranh và nơi đặt

| Tranh | Chỗ | Cách nạp |
|---|---|---|
| 171 tệp trong `Assets/Game/Art/TieuTheGioi/Pack/` | giữ nguyên chỗ, không chuyển vào `Resources` | AssetBundle riêng, tên đề xuất `tranh-ttg`, làm giống gói `tranh-do` (`PackItems`, `ItemArt.Load`), tải khi vào đảo lần đầu |
| `tieu_the_gioi.png` | `Assets/Game/Art/Icons/Resources/Icons/Hud/` | như icon HUD khác, thay icon Thế Lực |
| Nền, nhà, cây, đèn của đảo | atlas thành đang có | như `Towns2.cs`, `TownAtlas.cs` |
| Người trên đảo | `Jx2NpcKit`, khóa ở mục 3 của tài liệu | như NPC trong thành |

Tranh dự trữ ở mục 7 của tài liệu thì bỏ khỏi gói cho tới khi có hệ thống dùng nó.

## Các vòng

Theo thứ tự 5 vòng ở mục 9 của tài liệu luật; vì logic vòng 1–4 đã có nên các vòng đó chỉ thay phần nhìn. Thêm vòng 0 làm nền.

**Vòng 0: gói tranh và khung chung.**
Gói `tranh-ttg` cùng màn chờ tải; khung bảng bên phải (640 và 1.010), nút hình 92, thẻ tab hình, ô có viền phẩm; `TheLucArt` đọc từ gói mới.
Kiểm: build web, ghi cỡ thật của gói và của tệp data chính (trần 25 MiB). Mất mạng lúc tải gói thì có báo và nút thử lại.

**Vòng 1: đảo và Lõi.**
- Đảo 72 × 72 theo mục 2: nền, 8 tòa, 24 ô ruộng, chuồng, mép đảo, trời, 4 cỡ đất.
- Hóa thân: gợi ý là đảo chỉ là cảnh ở phía Runtime với một người đi riêng, sim của thân thật vẫn chạy ngoài map và không biết tới đảo. Rời đảo thì máy quay về thân thật. Lõi không đổi, save không đổi.
- HUD trong đảo, chạm tòa để tự chạy tới, báo máu thân thật thấp, hộp khi thân thật chết.
- Điện Lõi ba thẻ Nâng Lõi, Luyện hóa, Tiềm năng; thần thông và khai ngộ; màn mở lần đầu; icon HUD.

Kiểm: `nang`, `luyen`, `tiem`, `than`, `ngo`, `mocanh`, `chay`, `dao-1`, `dao-4`. Vào đảo 5 phút trong lúc auto: thân thật vẫn đánh, lên kinh nghiệm, nhặt đồ như khi không vào.

**Vòng 2: linh dân và cư dân.**
Bảng Linh dân cư, thẻ hóa sinh, giao việc; model NPC trên đảo; mật độ theo bảng ở mục 3; bong bóng thoại; tâm nguyện.
Trước khi gắn, chụp một tấm lưới tất cả khóa NPC ở mục 3 cho chủ dự án xem.
Kiểm: `dancu`; đảo Vô Cực đủ 48 người, đo FPS và báo số.

**Vòng 3: ruộng, thú, đan phòng, kho.**
Bảng ô ruộng, cây ba giai đoạn (`cay_mam`, `_1`, `_2`), chuồng, bốn nhóm đan, kho.
Kiểm: `plot`, `dan`, `kho`; đủ 7 cây, 14 đan có hình.

**Vòng 4: mỏ và Khí Phường.**
Nếu phần này đang dở chưa commit thì xong logic trước rồi mới thay hình. Hàng "Có thể ra một trong các mẫu" cần hàm liệt kê ứng viên dùng chung phép lọc với `Jx2Items.Pick`; tách phép lọc ra, không chép lại, và không đổi kết quả của `Pick`.
Kiểm: `mo`, `khi`; món ra lò phải nằm trong hàng mẫu đã hiện, thử 200 lần bằng test.

**Vòng 5: phần còn lại của mục 9.**
Khách hư không, ủy thác, thiên tượng, thông báo. Sau đó xóa `Resources/Ui/TheLuc` cùng hai script vẽ tạm, tìm trong code không còn chỗ nào nạp `Ui/TheLuc`.
Kiểm: build web, ghi tệp data chính bớt bao nhiêu.

## Hỏi chủ dự án trước vòng 4

Mục 9 của tài liệu thiết kế: ô "Giày" ở Khí Phường ra trang sức; kiếm, song đao, thiền trượng khoảng cấp 11–45 lấy mẫu JX2 cấp 10 vì `Pick` bỏ mẫu có K trên 1,25. Kiểm lại hai điều này trong game rồi hỏi, đừng tự sửa.

## Kiểm mỗi vòng

1. Test và sim theo CLAUDE.md, mốc sim giữ nguyên.
2. Chụp màn ở 2682 × 1320, đặt cạnh mockup cùng tên; chữ không tràn, không nhỏ hơn 17 đơn vị.
3. Console không lỗi, không có tranh thiếu.
4. Cập nhật dòng Trạng thái của `docs/thiet-ke/giao-dien/tieu-the-gioi.md`.
