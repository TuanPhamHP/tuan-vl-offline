# Icon thay hình code tự vẽ

Trả lời đề bài [prompt-icon-code.md](prompt-icon-code.md) (28/12/2026). Tranh gốc, bảng xem chung và công cụ ở `Art/_Example/icon-code/`.

**Trạng thái (28/12/2026):** chủ dự án tự vẽ năm tờ bằng GPT theo prompt, agent thiết kế cắt và ghép. Tranh đã đặt vào `Assets/`. Chưa mở Unity để soi trong game.

## 1. Quyết định

| Việc | Chốt |
|---|---|
| Style | Cùng chất icon HUD: vàng cổ chạm khắc, sơn mài, lụa, ngọc lam. Không kiểu hoạt hình viền dày |
| Trùng hình | Mỗi tính năng chỉ có một hình. Đã có icon HUD thì ấn lấy đúng tranh đó đặt lên đế |
| Mười phái, tâm pháp | Giữ huy hiệu hệ phái của client, tâm pháp phân bậc bằng viền |
| Dấu nhỏ ô đồ, ký tự Unicode, dấu bản đồ | **Chưa cần sửa**, giữ như code đang vẽ (mục 5) |

## 2. Khuôn ấn

Ấn tròn 128 px tự chứa nền: đế tráng men viền vàng dựng từ `Ui/Hud/de_icon`, vật thể vẽ màu hoặc phù hiệu vàng nổi ở giữa. Tông nền theo nghĩa:

| Tông | Nghĩa |
|---|---|
| Ngọc | hành động thường |
| Lam | di chuyển, xem, chuyển trang |
| Son | bỏ, đóng, dừng, thoát |
| Tím | võ công, tu luyện, phó bản |
| Hổ phách | tiền, mua, rương, nhân vật |
| Khói | rèn, cài đặt, Phúc Lợi (tranh nhiều màu, cần nền trầm) |

**Huy hiệu góc** tạo biến thể từ cùng một hình: mũi tên xuống là gửi hoặc cất, lên là rút, mũi tên đôi là hết; bốn quả trám là hàng loạt; cộng là nhận hoặc tạo; tích là trả; gạch chéo là bỏ; hai mũi tên vòng là ngẫu nhiên.

## 3. Bộ ấn (`Ui/Icons/`)

Xem `Art/_Example/icon-code/bang-an.png`. **70 tên cũ giữ nguyên**, tranh mới đã thay tại chỗ. **14 tên mới trong git:**

| Tên | Dùng ở | Trước đây mượn |
|---|---|---|
| `tiem_nang` | tab và nút Tiềm năng | `them` |
| `chi_so` | tab Chỉ số, nút Thuộc tính | `hien_thi` |
| `danh_vong` | tab Danh vọng | `bai_su` |
| `van_suc` | tab Văn Sức | `kham` |
| `ngoai_trang` | tab Ngoại trang | `mac` |
| `chan_vo` | nút Chân Võ Mật Tịch | `cuong_hoa`, `doi` |
| `vo_cong` | Võ công | `theo` |
| `ngu_cac` | Ngự Các | `mua` |
| `phuc_loi` | Phúc Lợi | `qua` |
| `ban_do` | bản đồ | `than_hanh` |
| `bao_danh` | báo danh | `vao` |
| `pho_ban` | vào phó bản, đầu thú, Tàng Kiếm | `vao` |
| `dong_bo` | đồng bộ | `doi` |
| `xoa` | xóa | `dong` |

## 4. Tranh từ client (ngoài git)

`Art/_Example/icon-code/cong-cu/ghep-client.py` dựng trên máy có `~/personal/jx2-assets`:

- **Mười ấn phái** `Ui/Icons/phai_<id phái>.png`: huy hiệu ở `\UImage\流派标记\80x80\`. Đã thêm vào `.gitignore`.
- **72 tâm pháp** `Icons/Skills/jx<id>.png`: huy hiệu của hệ phái cộng viền. Tâm pháp viền bạc, Vô Song viền tím, Bí Điển viền vàng, sáu món ngoài ba bậc (jx363, jx429, jx430, jx431, jx435, jx1206) viền đồng.
- **14 chiêu chủ động** mượn icon chiêu gốc:

| Chiêu | Lấy từ |
|---|---|
| jx1119, jx1120, jx1121, jx1122, jx1123 | jx1085, jx1087, jx1089, jx1092, jx1093 (cùng tên trận) |
| jx1118 | jx1084 |
| jx523, jx525 | jx53, jx102 |
| jx192, jx334 | jx43, jx105 |
| jx175, jx289 | jxb4, jxb15 (đòn quyền, đòn bút) |
| jx1861, jx1900 | jx1896 (jx1900 không có tranh cùng tên, tạm dùng chung) |

## 5. HUD (`Icons/Hud/`)

| Tệp | Kiểu trong `HudIcon` | Hình |
|---|---|---|
| `muc_tieu` | `mob` | đầu sói |
| `thu_gon`, `mo_rong` | `up`, `down` | mũi nhọn vàng |
| `noi_chuyen` | nút nói với NPC | ông lão râu bạc |
| `tro_chuyen` (đã có) | nút mở chat | bong bóng đỏ |
| `chan_dung` | `person` | nửa người hiệp khách |
| `da_nhan` | `check` | dấu tích ngọc |

Giữ code vẽ: `menu` (☰), `close`, `padlock`, `hp`, `mp`, vòng quét `cd`; tam giác mạnh yếu, dấu "!", vòng lỗ khảm, chấm đồng xu, ký tự Unicode, dấu bản đồ; tràng hạt Võ Tông, chấm đỏ, bóng người dự phòng ở bảng Nhân vật.

## 6. Làm lại, thêm ấn

- `python3 Art/_Example/icon-code/cong-cu/xuat.py` cắt `goc/`, chỉnh màu, ghép và ghi thẳng vào `Assets/`. Thêm ấn: thêm một dòng vào bảng `AN`.
- Vẽ tờ mới: dùng prompt và ảnh dẫn `Art/_Example/icon-code/prompt-ve-tranh.md`, `mau-style-icon.png` (tờ 6, 7 cho dấu nhỏ và bản đồ đã soạn sẵn, chưa vẽ).
- `Tools/UiIcons/ui_icons.py` chạy lại sẽ ghi đè tranh vẽ. Không chạy cho tới khi agent code khóa phần ghi tệp.

## 7. Chưa chốt

- Ở 26 px, `loi_dai`, `ngu_cac` hơi rối vì giữ nguyên tranh HUD cho người chơi nhận ra.
- Icon riêng cho jx1900.
- `FALLBACK` của `UiIcons` là `dau`, trùng ấn phần Đầu của Tủ áo: nút chưa có luật sẽ hiện nón lá.
