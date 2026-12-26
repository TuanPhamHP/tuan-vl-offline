# Prompt cho agent thiết kế: Đá quý (lời dẫn đá, hội thoại Hoàn Nhan Hy Y, thẻ đồ)

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa làm xong vòng 1 của hệ Đá quý (commit 9dd7c41) theo luật server JX2 offline. Luật, số liệu, tên đá và tranh đá đã chốt; phần chữ còn thiếu và cách trình bày hiện là chữ chức năng của agent code. Việc của bạn là thiết kế phần đó để agent code dựng lại. Bạn không viết code, không đổi số liệu hay luật.

**Hệ Đá quý là gì.** Đọc `docs/thiet-ke/da-quy.md` trước. Tóm tắt:
- Bốn loại đá: Huyết Trích Thạch, Nguyệt Bạch Thạch, Hổ Phách Thạch, Hắc Diệu Thạch, mỗi loại cấp 1 tới 9. Đá cho thuộc tính khác nhau theo ô của món: Mũ, Áo quần, Trang sức, Vũ khí (bảng ở mục 2 của tài liệu).
- Ở NPC Hoàn Nhan Hy Y (Tương Dương):
  - đục lỗ trang bị, tối đa 3 lỗ, mỗi lần tốn đủ bốn loại đá;
  - khảm mỗi lỗ một viên, khảm đè thì viên cũ mất, món bị khóa;
  - tháo đá bằng Vật phẩm Xu;
  - ghép 4 viên thành 1 viên cấp trên, tới cấp 6, tốn vàng.
- Túi Đá Quý cấp 1 tới 6 mở ra một viên ngẫu nhiên.
- Chỉ một số bộ đồ có lỗ: Chiến Cuồng, Hỏa Phụng, Thanh Long, Thương Ưng, Hào Hiệp, Linh Đồ, vũ khí trấn phái…

**Cần làm:**
1. **Lời dẫn cho 4 loại đá.** Server không có lời dẫn cho đá. Viết mỗi loại một câu vui về xuất xứ, hợp lore (`docs/thiet-ke/the-gioi.md`), có thể dùng chung cho mọi cấp của loại đó. Lời dẫn hiện tại tạm là "Đá quý cấp n, khảm vào trang bị đã đục lỗ ở Hoàn Nhan Hy Y (Tương Dương)." (`Assets/Game/Core/Data/Gem.cs`, `BuildLooks`). Tên đá giữ chữ server.
2. **Lời thoại Hoàn Nhan Hy Y.** Một câu giới thiệu của NPC thay câu chức năng ở `Assets/Game/Runtime/UI/HudGem.cs` (`GemNpcBox`).
3. **Bố cục hội thoại Hoàn Nhan Hy Y** theo khuôn bottom sheet của `docs/thiet-ke/giao-dien/npc.md`. Hiện mỗi món có lỗ một dòng trạng thái ba lỗ, rồi các nút: đục lỗ kế tiếp (kèm giá), khảm hay thay đá (tối đa 4 viên gợi ý), tháo đá (kèm số Xu); cuối là các nút ghép đá theo loại và cấp. Khi có nhiều món và nhiều loại đá thì nút rất dài. Đề xuất cách chọn món rồi mới hiện thao tác, cách hiện ba lỗ bằng icon (chưa đục, trống, đá đang khảm), cách hiện giá đục lỗ bằng bốn icon đá kèm số viên.
4. **Thẻ đồ.** Hiện thẻ đồ có mỗi lỗ đã đục một dòng "Lỗ n: <tên đá>: <thuộc tính>" (`Assets/Game/Runtime/UI/Panels/GearUi.cs`). Đề xuất trình bày (icon đá nhỏ, màu theo loại) theo `docs/thiet-ke/giao-dien/trang-bi.md`.

**Đọc trước:** `docs/thiet-ke/giao-dien/README.md`, `npc.md`, `trang-bi.md`; ghi nhớ về nút của chủ dự án: nút kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon, không làm hộp chữ phẳng. Icon đá là tranh client JX2 ở atlas `jx2goods` ô 240 tới 275.

**Giao nộp.** Ghi thiết kế vào `docs/thiet-ke/giao-dien/da-quy.md` (tệp mảng mới, có mục "Chưa chốt"), mockup vào `Art/_Example/da-quy/`. Rồi viết prompt để chủ dự án giao lại cho agent code (`docs/thiet-ke/giao-dien/prompt-*.md`), nêu rõ tệp code cần sửa và chữ nào thay chữ nào.
