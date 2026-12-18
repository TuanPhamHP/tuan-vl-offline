# Thiết kế giao diện: chiêu thức

Đọc [README.md](README.md) trước. Hệ thống võ công (phái, nhánh, chiêu, tầng chiêu, ngũ hành) ở [../vo-cong.md](../vo-cong.md); hiệu ứng chiêu 3D ở [../trinh-dien-chien-dau.md](../trinh-dien-chien-dau.md). File này chỉ nói phần hiển thị.

**Trạng thái: mới ghi hiện trạng, chưa thiết kế.** Thiết kế ở đợt D3 (thanh kỹ năng, HUD) và D4 (bảng Võ công). Chưa có quyết định nào riêng cho mảng này ngoài phần chung ở README.md.

## 1. Hiện trạng trong code

- Bản web cũ: icon võ công là SVG dựng bằng code trong `src/ui/skill-icons.ts` (`skillIcon`): nền trời đêm có tinh vân màu hệ, hoa văn ngũ hành theo `SkillDef.elem`, lớp năng lượng theo `SkillDef.kind`, hình chính theo `SkillDef.icon` trong bảng `GLYPH`, khung vàng góc mây cuộn. Chiêu mới cần thêm một hình vào `GLYPH`; thiếu thì dùng icon nét cũ trong `src/ui/icons.ts`. Bản Unity không port bộ dựng SVG này; icon là sprite trong `Assets/Game/Art/Icons/` (claude.unity.md mục Giao diện, tầng 4).
- Bản web cũ: bảng Võ công là `p_skills` trong `src/ui/panels.ts`; thanh kỹ năng và cụm chiêu vòng cung trên điện thoại ở `hud.ts` và `style.css` (`data-slot`). Bản Unity: bảng Võ công là `Assets/UI/Panels/skills.uxml` cùng `Runtime/UI/Panels/SkillsPanel.cs`, thanh kỹ năng nằm trong `Assets/UI/Hud.uxml`, cụm vòng cung trên màn cảm ứng là kiểu USS dưới lớp `.touch`.

## 2. Hướng đi đã biết

- Màu ngũ hành dùng token `--kim`, `--moc`, `--thuy`, `--hoa`, `--tho` ở README.md mục 3; màu khung theo màu nhấn của phái.
- **Ra chiêu bằng hai ô chuột và phím tắt** (chủ dự án chốt 18/12/2026, theo VL2; luật ở [../vo-cong.md](../vo-cong.md) mục 7): bỏ thanh kỹ năng 9 ô. Góc dưới màn hình có 2 ô chiêu cho chuột trái và chuột phải; bấm một ô mở bảng chọn nhanh các chiêu chủ động đã học; di chuột lên chiêu rồi bấm phím (Q, W, E, R, A, S, D, F, Z, X, C…) để gán phím tắt, ký tự hiện ở góc icon; khi đánh, bấm phím tắt thì chiêu nạp vào ô chuột tương ứng. Tụ khí của Võ Tông (Thiếu Lâm) hiện thành các hạt quanh nhân vật, tối đa 18 ([../mon-phai/thieu-lam.md](../mon-phai/thieu-lam.md) mục 6.1). Thiết kế hình hai ô, bảng chọn nhanh và bố trí trên màn cảm ứng chưa làm (mục 3). Đã code bản chức năng: đi bằng phím mũi tên và chuột (WASD nhường cho phím tắt chiêu), thuốc ở phím 1, 2, auto ở Space, bảng Nhân vật chuyển từ C sang F3; bấm quái bằng chuột trái là đánh lặp bằng chiêu ô trái (chờ hồi chiêu thì đánh đòn thường), chuột phải tung chiêu ô phải lên quái dưới con trỏ; chiêu quanh thân bấm phím là dùng luôn. Hai ô và phím lưu theo nhân vật (save bản 10).
- **Icon chiêu là tranh raster PNG 128 × 128 px** (chủ dự án chốt 18/12/2026, theo quyết định chung "hình là tranh 2D vẽ chi tiết" ở README.md mục 1). Bộ icon SVG dựng bằng code của bản web không port. Tranh đặt ở `Assets/Game/Art/Icons/`, tên tệp theo id chiêu; nội dung hình (nền trời đêm, tinh vân màu hệ, hoa văn ngũ hành, khung vàng góc mây cuộn) giữ như mô tả hiện trạng ở mục 1 để chiêu cũ và chiêu mới cùng một kiểu.

## 3. Chưa chốt

1. ~~Icon chiêu chuyển sang tranh raster hay giữ kiểu SVG dựng bằng code.~~ Đã chốt 18/12/2026: tranh raster PNG 128 × 128 px (mục 2).
2. Tên chiêu và mô tả chiêu có theo giọng vui như đồ không (đề xuất: không, chiêu giữ giọng kiếm hiệp nghiêm túc như vo-cong.md).
3. Bố cục bảng Võ công khi có ba tầng chiêu và 11 nhánh (đợt 1b, 1c).
4. Hình hai ô chuột và bảng chọn nhanh. Bản Unity đang có bản chức năng do agent code dựng (vòng 2 của kế hoạch Võ Đang, 18/12/2026; `Hud.cs`): hai nút chữ "Chuột trái", "Chuột phải" kèm tên chiêu, phím và hồi chiêu, nút nhỏ "Đổi"; bảng chọn là danh sách chữ, dòng nào có phím thì ghi phím và ô nó nạp vào. Chưa có icon, khung, hiệu ứng nạp chiêu.
5. Bố trí trên màn cảm ứng. Bản chức năng tạm: chạm ô chuột là tung chiêu ở ô đó, nút "Đổi" mở bảng chọn, chạm quái là đánh bằng chiêu ô trái; không có phím tắt.
