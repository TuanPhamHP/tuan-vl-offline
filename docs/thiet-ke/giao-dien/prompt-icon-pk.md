# Prompt cho agent thiết kế: icon nút chế độ PK

**Đã vẽ xong ngày 26/12/2026**, xem [chien-dau-pk.md](chien-dau-pk.md). Phần dưới giữ để tra cứu.

Viết ngày 24/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Người chơi có ba chế độ PK: Luyện công (không đánh được người), Chiến đấu (đánh được người đang Chiến đấu, Đồ sát, cừu nhân và kẻ đang đánh mình), Đồ sát (đánh được mọi người, giết người vô tội thì tên đỏ). Trước đây đổi chế độ chỉ qua một nút giấu trong hàng lệnh nhanh của khung chat, nên chủ dự án không tìm thấy. Agent code vừa đặt một nút chế độ PK thường trực trên HUD, ngay bên phải thẻ phái ở góc trên trái. Nút nằm trên đế tròn chung `de_icon`, cỡ 62 đơn vị mockup (nhỏ hơn icon hàng trên phải, cỡ 80), tên chế độ hiện bên dưới và đổi màu: Luyện công xanh lá, Chiến đấu vàng, Đồ sát đỏ. Bấm nút thì mở bảng Chiến đấu. Icon hiện là hình vẽ tạm bằng code (hai kiếm bắt chéo một màu). Việc của bạn là vẽ ba icon cho ba chế độ, cùng bộ với icon HUD đang có. Bạn không viết code.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/hud.md`: mục 1 (quy cách hình, danh sách icon), mục 3 (góc trên trái: khung người chơi, thẻ phái), mục 5 (nguồn tranh, cách cắt, câu lệnh mẫu).
- `docs/thiet-ke/giao-dien/README.md`: phong cách chung.
- Icon mẫu để so ở `Art/_Example/hud/icon/`, chuẩn là `phuc_loi`; icon vừa vẽ gần nhất là `cho` (`Art/_Example/hud/so-sanh-cho.png`).
- `docs/thiet-ke/giang-ho.md` mục 8 (luật PK).
- Nếu client JX2 có tranh nút chế độ PK (bộ tài nguyên đã bung ở `~/personal/jx2-assets`) thì xem để lấy ý; chủ dự án thích bám source offline khi hợp.

**Cần làm:**
1. Đề xuất ý hình cho ba chế độ để chủ dự án chọn. Ba icon phải phân biệt được ngay ở cỡ khoảng 60 điểm trên điện thoại, kể cả khi không đọc chữ bên dưới, và đọc ra mức nguy hiểm tăng dần. Agent code gợi ý, bạn không bắt buộc theo:
   - Luyện công: kiếm tra trong vỏ buộc dải lụa, hay đóa sen ngọc;
   - Chiến đấu: hai kiếm bắt chéo, lưỡi sáng;
   - Đồ sát: kiếm nhuốm đỏ trên nền khói đỏ, hay đầu lâu đỏ cài kiếm.
2. Vẽ theo đúng quy cách ở mục 1 của `hud.md`:
   - mỗi icon một vật thể màu đầy đủ, nền trong suốt, nhìn 3/4 hơi từ trên xuống;
   - không đĩa, không khung, không chữ trong tranh, vì game tự vẽ đế và tên chế độ;
   - cùng ánh sáng, độ đậm nét và tỉ lệ với các icon đã có. Nên đặt chung một lưới 2 × 2 theo câu lệnh mẫu ở mục 5 để ba icon cùng giọng.
3. Xuất `pk_luyen.png`, `pk_chien.png`, `pk_dosat.png` bản 512 px và bản `_s` 128 px vào `Art/_Example/hud/icon/`, rồi chép ba bản 128 px vào `Assets/Game/Art/Icons/Resources/Icons/Hud/` cùng tên. Code đã nối sẵn ba tên tệp này (`IconArt.HUD`), có tệp là game dùng tranh và bỏ hình tạm.
4. Cập nhật `hud.md`: thêm ba dòng vào bảng Danh sách ở mục 1, thêm nút PK vào phần góc trên trái ở mục 3, bỏ dòng "Nút chế độ PK" ở mục 6.
5. Mở PR vào `main` như các đợt trước.

Tân Thủ (chưa vào phái) được bảo hộ: nút hiện icon Luyện công, chữ "Bảo hộ". Không cần icon riêng.
