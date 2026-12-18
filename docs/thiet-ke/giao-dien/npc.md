# Thiết kế giao diện: NPC

Đọc [README.md](README.md) trước. Lore NPC, thế lực và ba cửa hàng ở [../the-gioi.md](../the-gioi.md) mục 5; trang phục NPC theo phái ở mục 9.5; nhiệm vụ và người giao ở [../nhiem-vu.md](../nhiem-vu.md). File này nói phần hiển thị của NPC.

**Trạng thái: mới ghi hiện trạng, chưa thiết kế.** Hiện trạng dưới đây là của bản web cũ; phần kỹ thuật cập nhật sang Unity ngày 18/12/2026.

## 1. Hiện trạng

- NPC khai báo trong `NPCS` ở `Assets/Game/Core/Data/World.cs`. Bản web cũ vẽ NPC hình người thành muông thú chibi 3D; bản Unity vẽ người chibi 2,5D, mỗi NPC chọn bộ tranh qua `Look.rig`, áo và mũ theo phái của NPC (the-gioi.md mục 9.5).
- Bảng của từng NPC, ở bản web là `p_<id>` trong `src/ui/panels.ts`, sang Unity là `Assets/UI/Panels/<id>.uxml` cùng controller `Runtime/UI/Panels/<Id>Panel.cs` (ví dụ `p_elder`, `p_sect`, `p_doctor`, `p_smith`, `p_merchant`, `p_bounty`). Bước nhiệm vụ "gặp người" hiện nút "Kể lại sự việc" ở đầu bảng (`questTalk`).

## 2. Hướng đi đã biết

- Bảng NPC dùng khung, nhãn, nút chung ở README.md mục 4; màu nhấn theo phái của người chơi, không theo phái của NPC (chưa chốt, xem mục 3).
- Thoại ngắn, giọng giang hồ, không tiếng Anh (the-gioi.md mục 1).

## 3. Chưa chốt

1. Bảng NPC lấy màu nhấn theo phái người chơi hay theo phái của NPC.
2. Có chân dung NPC trong bảng hội thoại không, và vẽ bằng tranh 2D hay chụp từ con rối 3D.
3. NPC chibi người hay muông thú (theo quyết định ở nhan-vat.md mục 2).
