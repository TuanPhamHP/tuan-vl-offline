# VLTK2 Reference Pack — tài liệu mô tả cho agent

Bộ tài liệu tham chiếu game **Võ Lâm Truyền Kỳ 2** (剑侠情缘网络版贰, Kingsoft 2005, VNG phát hành tại VN). Dùng làm nguồn cảm hứng thiết kế cho game kiếm hiệp offline chạy local (web-app).

> ⚠️ **Bản quyền:** Tên chiêu, tên quái, tên NPC và cốt truyện thuộc Kingsoft/VNG. Agent chỉ dùng bộ tài liệu này để **tham khảo cấu trúc, nhịp độ và cơ chế**. Khi sinh nội dung cho game thật, phải **đổi tên và viết lại** (xem mục "Quy tắc cho agent"). Hình ảnh/sprite gốc tuyệt đối không dùng.

## Danh sách file

| File | Nội dung |
|---|---|
| `00-README.md` | File này: quy ước, độ tin cậy, quy tắc cho agent |
| `01-boi-canh-the-gioi.md` | Thời đại, phe phái, thế lực phản diện, NPC lịch sử |
| `02-mon-phai-vo-dang.md` | Võ Đang: Đạo Gia (kiếm) và Tục Gia (bút) |
| `03-mon-phai-cai-bang.md` | Cái Bang: Tịnh Y (hộ uyển) và Ô Y (côn) |
| `04-mon-phai-nga-my.md` | Nga My: Phật Gia (kiếm) và Tục Gia (đàn) |
| `05-ban-do.md` | Thành thị, đồ thị kết nối map, map luyện công theo cấp, lore vùng |
| `06-quai-vat.md` | Toàn bộ quái thường + boss: cấp, hệ, map, tạo hình đề xuất |
| `07-nhiem-vu-chinh-tuyen.md` | Tuyến cốt truyện: 3 bức thư, Phong Đô, Thiên Môn Trận, Đại Lý (Trịnh Quán Chi), Tây Bắc |
| `08-nhiem-vu-the-gioi.md` | Nhiệm vụ thế giới, nhiệm vụ phụ theo thành, nhiệm vụ lặp |

## Thẻ độ tin cậy

Mọi dữ kiện trong bộ tài liệu được gắn một trong các thẻ sau:

| Thẻ | Ý nghĩa | Agent được làm gì |
|---|---|---|
| `[nguồn]` | Có trong tài liệu gốc (VNG, 17173, Sina, 52pk…) | Dùng như dữ kiện |
| `[nguồn-CN]` | Có trong nguồn Trung Quốc, có thể khác bản VN | Dùng, nhưng coi là có thể lệch phiên bản |
| `[người chơi]` | Từ bài viết/diễn đàn người chơi | Dùng tham khảo, không coi là chuẩn |
| `[suy luận]` | Tác giả bộ tài liệu suy ra từ dữ kiện khác | Có thể dùng, nên kiểm lại |
| `[đề xuất]` | Thiết kế mới cho game của mình, không có trong game gốc | Tự do chỉnh sửa |
| `?` / `chưa rõ` | Không có dữ liệu | Agent tự thiết kế, đánh dấu là giả định |

## Quy ước dữ liệu

- **Tên:** tên tiếng Việt theo VNG nếu có; nếu không, phiên âm Hán Việt từ tên gốc và ghi kèm chữ Hán để truy vết.
- **Cấp:** 1–99. Bảng quái gốc không có dữ liệu cấp 71–80.
- **Ngũ hành:** `Kim | Mộc | Thủy | Hỏa | Thổ | Âm | Vô`. Tương khắc: Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim. Hệ **Âm** chỉ mất máu khi bị chiêu hồi máu hoặc chiêu chuyển thuộc tính `[nguồn]`.
- **Tọa độ:** dạng `(x/y)` theo bản đồ trong game gốc, chỉ để tham khảo bố cục.
- **Màu tên quái:** trắng = cấp gần người chơi; đỏ = cấp cao hơn hẳn; xanh = tiểu thủ lĩnh (boss xanh); vàng kim = boss Hoàng Kim `[nguồn]`.

## Quy tắc cho agent

1. **Không sao chép nguyên tên** khi sinh nội dung game. Giữ vai trò và cơ chế, đổi tên (ví dụ "Xi Hỏa Giáo" → một tà giáo khác tên, cùng cấu trúc cấp bậc).
2. **Không bịa số liệu gốc.** Chỗ nào ghi `?` thì khi thiết kế phải đánh dấu là `[đề xuất]`.
3. Khi hai nguồn lệch nhau (ví dụ cấp quái giữa bản 2005 và 2013), ưu tiên nguồn mới hơn và ghi chú.
4. Dữ liệu dạng bảng trong các file có thể parse trực tiếp thành seed (JSON/YAML). Cột `id` dùng snake_case không dấu.

## Nguồn chính

- VNG – Cẩm nang VLTK2: volam2.vnggames.com/cam-nang (môn phái, nhiệm vụ tân thủ, thế giới, hoàng kim)
- 17173 – Chuyên trang JX2: bảng quái theo cấp (2013), yếu quyết, lộ trình map
- Sina Games – Chuyên trang JX2 (2005–2007): môn phái, cân bằng 2007, quy luật quái, nhiệm vụ
- 52pk, Baidu Tieba/Zhidao, Sina Blog, diễn đàn VN: hướng dẫn nhiệm vụ của người chơi
- Wiki VLTK2 tiếng Việt (Fandom): thành thị, ngoại thành
