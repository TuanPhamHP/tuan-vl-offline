# Thiết kế giao diện: chiêu thức

Đọc [README.md](README.md) trước. Hệ thống võ công (phái, nhánh, chiêu, tầng chiêu, ngũ hành) ở [../vo-cong.md](../vo-cong.md); hiệu ứng chiêu 3D ở [../trinh-dien-chien-dau.md](../trinh-dien-chien-dau.md). File này chỉ nói phần hiển thị.

**Trạng thái: mới ghi hiện trạng, chưa thiết kế.** Thiết kế ở đợt D3 (thanh kỹ năng, HUD) và D4 (bảng Võ công). Chưa có quyết định nào riêng cho mảng này ngoài phần chung ở README.md.

## 1. Hiện trạng trong code

- Bản web cũ: icon võ công là SVG dựng bằng code trong `src/ui/skill-icons.ts` (`skillIcon`): nền trời đêm có tinh vân màu hệ, hoa văn ngũ hành theo `SkillDef.elem`, lớp năng lượng theo `SkillDef.kind`, hình chính theo `SkillDef.icon` trong bảng `GLYPH`, khung vàng góc mây cuộn. Chiêu mới cần thêm một hình vào `GLYPH`; thiếu thì dùng icon nét cũ trong `src/ui/icons.ts`. Bản Unity không port bộ dựng SVG này; icon là sprite trong `Assets/Game/Art/Icons/` (claude.unity.md mục Giao diện, tầng 4).
- Bản web cũ: bảng Võ công là `p_skills` trong `src/ui/panels.ts`; thanh kỹ năng và cụm chiêu vòng cung trên điện thoại ở `hud.ts` và `style.css` (`data-slot`). Bản Unity: bảng Võ công là `Assets/UI/Panels/skills.uxml` cùng `Runtime/UI/Panels/SkillsPanel.cs`, thanh kỹ năng nằm trong `Assets/UI/Hud.uxml`, cụm vòng cung trên màn cảm ứng là kiểu USS dưới lớp `.touch`.

## 2. Hướng đi đã biết

- Màu ngũ hành dùng token `--kim`, `--moc`, `--thuy`, `--hoa`, `--tho` ở README.md mục 3; màu khung theo màu nhấn của phái.
- **Ra chiêu bằng hai ô chuột và phím tắt** (chủ dự án chốt 18/12/2026, theo VL2; luật ở [../vo-cong.md](../vo-cong.md) mục 7): bỏ thanh kỹ năng 9 ô. Góc dưới màn hình có 2 ô chiêu cho chuột trái và chuột phải; bấm một ô mở bảng chọn nhanh các chiêu chủ động đã học; di chuột lên chiêu rồi bấm phím (Q, W, E, R, A, S, D, F, Z, X, C…) để gán phím tắt, ký tự hiện ở góc icon; khi đánh, bấm phím tắt thì chiêu nạp vào ô chuột tương ứng. Tụ khí của Võ Tông (Thiếu Lâm) hiện thành các hạt quanh nhân vật, tối đa 18 ([../mon-phai/thieu-lam.md](../mon-phai/thieu-lam.md) mục 6.1). Thiết kế hình hai ô, bảng chọn nhanh và bố trí trên màn cảm ứng ở mục 4. Đã code bản chức năng: đi bằng phím mũi tên và chuột (WASD nhường cho phím tắt chiêu), thuốc ở phím 1, 2, auto ở Space, bảng Nhân vật chuyển từ C sang F3; bấm quái bằng chuột trái là đánh lặp bằng chiêu ô trái (chờ hồi chiêu thì đánh đòn thường), chuột phải tung chiêu ô phải lên quái dưới con trỏ; chiêu quanh thân bấm phím là dùng luôn. Hai ô và phím lưu theo nhân vật (save bản 10).
- **Icon chiêu là tranh raster PNG 128 × 128 px** (chủ dự án chốt 18/12/2026, theo quyết định chung "hình là tranh 2D vẽ chi tiết" ở README.md mục 1). Bộ icon SVG dựng bằng code của bản web không port. Tranh đặt ở `Assets/Game/Art/Icons/`, tên tệp theo id chiêu; nội dung hình (nền trời đêm, tinh vân màu hệ, hoa văn ngũ hành, khung vàng góc mây cuộn) giữ như mô tả hiện trạng ở mục 1 để chiêu cũ và chiêu mới cùng một kiểu.

## 3. Chưa chốt

1. ~~Icon chiêu chuyển sang tranh raster hay giữ kiểu SVG dựng bằng code.~~ Đã chốt 18/12/2026: tranh raster PNG 128 × 128 px (mục 2).
2. Tên chiêu và mô tả chiêu có theo giọng vui như đồ không (đề xuất: không, chiêu giữ giọng kiếm hiệp nghiêm túc như vo-cong.md).
3. Bố cục bảng Võ công khi có ba tầng chiêu và 11 nhánh (đợt 1b, 1c).
4. ~~Hình hai ô chuột, bảng chọn nhanh, bố trí cảm ứng.~~ Đã chốt 18/12/2026 (mục 4).

## 4. Hai ô chuột, bảng chọn nhanh, cảm ứng (chốt 18/12/2026)

Mockup: [mau/vo-dang/hud-o-chuot.png](mau/vo-dang/hud-o-chuot.png) (dựng bằng `mau/vo-dang/cong-cu/hud-mockup.py`, icon thật). Hình khớp cụm chiêu đang làm ở `Runtime/UI/HudLayout.cs` (bản local của chủ dự án): ô trái nút tròn to ở góc (1,45u), ô phải nhỏ (0,8u) ở 158°, bán kính 1,38u; cung tối đa 5 chiêu từ 185° bước −25°, bán kính 2,45u; u = 62 px trên máy tính. Hiệu ứng chiêu Võ Đang ở [hieu-ung-vo-dang.md](hieu-ung-vo-dang.md).

### 4.1. Ô chuột trái, chuột phải

- Icon PNG 128 cắt tròn vùng 108 px. Khung là tranh vòng tròn 9-slice thang xám tô bằng tint: ô trái viền 3 px màu --ac của phái, ô phải 2 px màu hệ của chiêu.
- Nhãn "Trái", "Phải" ở góc trên trái (chỉ khi dùng chuột). Phím tắt vừa nạp chiêu này hiện ở góc trên phải, chip nền --bg0, chữ --bon vàng.
- Hồi chiêu: quạt tối 62% quét theo chiều kim đồng hồ từ 12 giờ, số giây ở giữa (dưới 1 giây thì một chữ số lẻ), cộng vòng mảnh --ac2 ở mép chạy theo tiến độ. Hồi xong: viền chớp sáng 0,25 giây.
- Thiếu nội lực: icon tô xám #7f8a93 qua tint, giọt nội lực gạch chéo nhỏ ở góc dưới phải. Chưa học: mờ 38% và ổ khóa nhỏ.
- Ô trống: vòng nét đứt màu --ac 35%, dấu cộng ở giữa.
- Vừa nạp chiêu bằng phím tắt: icon mới phóng từ 0,8 lên 1 trong 0,15 giây, vòng sáng --ac2 nở từ 1,0 tới 1,25 lần đường kính rồi tan trong 0,3 giây, chip phím sáng 0,6 giây. Thay cho viền trắng 0,4 giây hiện nay.
- Cấp chiêu giữ ở góc dưới phải như hiện tại.

### 4.2. Bảng chọn nhanh

- Khung .panel.v1 nhỏ neo phía trên ô vừa bấm, tiêu đề "Chiêu cho chuột trái" hoặc "…chuột phải", một dòng hướng dẫn.
- Lưới icon 5 cột, ô 56 px (chuột) hoặc 64 px (cảm ứng), cách 8 px, xếp theo cấp mở. Chỉ chiêu chủ động đã học.
- Trên mỗi ô: chip phím đã gán ở góc trên phải; mũi tên nhỏ ◂ hoặc ▸ ở góc dưới trái cho biết phím đó nạp vào ô trái hay phải; chiêu quanh thân dùng ngay thì thay mũi tên bằng chấm tròn. Chiêu đang ở ô này: viền --ac 2 px và dấu ✓.
- Trỏ chuột vào một ô: ô nhô 1,08 lần, viền --ac2; dòng thông tin cố định ở đáy bảng hiện tên chiêu, hệ, nội lực, hồi chiêu; dòng "Bấm phím để gán, Delete để xóa" sáng lên. Đây là trạng thái bấm phím là gán.
- Vừa gán phím: chip mới nảy 1,3 rồi về 1 trong 0,2 giây; nếu phím đó đang ở chiêu khác thì chip cũ mờ đi cùng lúc.

### 4.3. Màn cảm ứng: bố trí chính thức

Đề xuất: trên cảm ứng không còn khái niệm chuột trái, phải. Ô to ở góc là chiêu chính, ô phải thành ô đầu của cung, tổng 1 ô to và 6 ô cung, chạm là tung. Giữ 0,4 giây vào ô nào thì bảng chọn mở cho ô đó (vòng tiến độ chạy quanh ô khi đang giữ). Chip Đổi 11 px khó chạm nên bỏ. Phương án thứ ba cần lưu thêm bộ chiêu cảm ứng trong file cài đặt (không đụng save).

**Đã chốt (18/12/2026):** Giữ một ô to và cung chiêu; giữ một ô 0,4 giây để đổi chiêu ô đó; bỏ chip Đổi.

Chi tiết cảm ứng đã chốt: ô to 1,5u ở góc (u = max(64, touchSize)); cung 6 ô 0,82u, bán kính 2,35u, từ 185° bước −22°; ô phải cũ thành ô đầu cung. Chạm là tung. Giữ 0,4 giây: vòng vàng `--bon` chạy quanh ô, đủ vòng thì rung nhẹ và mở bảng chọn (ô 64 px) cho đúng ô đó. Bộ chiêu cảm ứng lưu trong file cài đặt, không đụng save.

Cách dựng trong Unity (gợi ý, agent code được đổi): khung tròn là một tranh vòng 9-slice thang xám tô bằng `-unity-background-image-tint-color`; quạt hồi chiêu và vòng giữ vẽ bằng `Painter2D` (Arc + Fill/Stroke) trong `generateVisualContent`.
