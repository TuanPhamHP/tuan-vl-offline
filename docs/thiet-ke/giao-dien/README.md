# Thiết kế giao diện: phần chung

Chốt với chủ dự án ngày 16/12/2026. Thư mục này là nguồn chuẩn về giao diện, tranh và chữ hiển thị trong game. Agent nào làm giao diện, tạo đồ, chiêu, dược phẩm, NPC mới, viết dữ liệu hiển thị hay vẽ tranh đều phải đọc file này và file của mảng mình trước khi làm.

| File | Nội dung | Trạng thái |
|---|---|---|
| [README.md](README.md) | Phần chung: phong cách, hệ thống bốn tầng, token, component, lộ trình | Chốt 16/12 |
| [trang-bi.md](trang-bi.md) | Thẻ đồ, so sánh, bảng Nhân vật, Túi đồ, tranh đồ, tên và lời dẫn của đồ, data hóa, bộ Tân Thủ | Chốt 16/12 |
| [chieu-thuc.md](chieu-thuc.md) | Icon võ công, hai ô chuột, bảng chọn nhanh, cảm ứng, bảng Võ công | Ô chuột chốt 18/12, bảng Võ công chưa thiết kế |
| [hieu-ung-vo-dang.md](hieu-ung-vo-dang.md) | Hiệu ứng 20 chiêu Võ Đang Đạo Gia, texture, chữ trên đầu | Chốt 18/12, Tục Gia làm sau |
| [duoc-pham-cua-hang.md](duoc-pham-cua-hang.md) | Dược phẩm, vật phẩm tiêu hao, cách bày bán ở cửa hàng | Dược phẩm chốt và đã code 16/12 (hình, tên, 12 tranh); cửa hàng chưa thiết kế |
| [nhan-vat.md](nhan-vat.md) | Nhân vật chibi người nam, nữ: thân, mặt, tóc, áo theo bậc, binh khí sát tay, NPC, quái hình người, màn tạo nhân vật | Chốt hệ thống và C0 16/12, chưa code |
| [npc.md](npc.md) | Ngoại hình NPC, hội thoại NPC dạng bottom sheet, ba cửa hàng trong tấm, lửa chạy quanh khung (mục 3) | Bố cục hội thoại đã ưng 25/12; cửa hàng, hiệu ứng chờ duyệt; ngoại hình mới ghi hiện trạng |
| [loi-thoai-npc.md](loi-thoai-npc.md) | Lời thoại NPC, lời rao cửa hàng, lời nhiệm vụ | Viết lại 25/12, chờ duyệt |
| [thanh-tri.md](thanh-tri.md) | Lạc Hà Trấn mới kiểu đô thị cao tầng Việt (không nước, gần như không cây): bố cục 72 × 72, vị trí NPC, công trình, tranh concept | Chốt 16/12, chưa code |
| [phuc-loi.md](phuc-loi.md) | Bảng Phúc Lợi (Quà Online): tab, dải mốc, thẻ theo cấp, trạng thái nhận, icon linh thạch khóa xanh trắng và thường đỏ, icon HUD; tab Năng động (mục 6b): khay quà, thẻ tuần, hai rương | Quà Online chốt 19/12, đã code; Năng động chốt bố cục 24/12, chưa code |
| [diem-va-tui.md](diem-va-tui.md) | Danh vọng, điểm sư môn, công trạng (tên bậc, icon, quân hiệu Tống và Liêu), 10 túi Yếu Quyết và Mật Tịch, cuộn Yếu Quyết ghép icon, icon Tục Gia, ba loại hạt giống và cây 4 giai đoạn, màn mở túi | Chốt hình 20/12, chưa code |
| [loi-dai.md](loi-dai.md) | Lôi đài tỉ thí: NPC Lôi Đài Chủ, chọn phe Tống Liêu, bảng Lôi đài, trong trận, kết quả, 40 đấu thủ AI, sàn đài 16 × 16 ô, ba khung cảnh | Chốt hình 20/12, chưa code |
| [tieu-the-gioi.md](tieu-the-gioi.md) | Tiểu Thế Giới (thay Thế Lực): đảo 72 × 72 chạy được, người và thú, bảng bên phải, nút hình, tên và lời dẫn, bảng tranh, gói tranh riêng | Chốt hình 24/12, tranh đã xuất, chưa gắn vào code |
| [linh-thu.md](linh-thu.md) | Linh thú thay Linh dân ở Tiểu Thế Giới: 10 loài, tên riêng, 24 kỹ năng bị động, câu bong bóng, bảng chữ thay thế, thẻ và danh sách, Tổ Linh Thú, tranh và cách ghép đồ nghề | Loài, tên loài, Tổ Linh Thú đã duyệt 25/12; tranh đã xuất; tên riêng, tên kỹ năng, mockup duyệt cùng PR; chưa gắn vào code |
| [tieu-the-gioi-2.md](tieu-the-gioi-2.md) | Tiểu Thế Giới bản 2: map kéo và zoom, 17 màn khu, màn tính năng riêng, ruộng 60 ô, nâng cấp tòa, 400 đoạn thoại, 30 biển quảng cáo, bảng tranh `Pack2` | Style, cấu trúc, nhịp thoại đã duyệt 28/12; đủ tranh; chưa gắn vào code |
| [the-gioi.md](the-gioi.md) | Bảng Thế Giới thay bảng Nhiệm vụ: tab Nhiệm vụ (Chính tuyến, Phụ tuyến, Hằng ngày), tab Hoạt động (Boss thế giới, Tàng Kiếm, Chiến trường), quà bằng hình, chữ, ba tranh đầu, icon HUD | Chốt bố cục 25/12, chưa code |
| [su-kien-thang.md](su-kien-thang.md) | Sự kiện tháng: lời thoại Liên Chi, hội thoại bốn ô, tab Sự Kiện ở bảng Thế Giới, tên và lời dẫn món đề xuất | Chờ duyệt, viết 26/12 |
| [to-doi.md](to-doi.md) | Bảng Tổ Đội (đội của tôi, mời người, lập nhanh), tab Tổ đội trên HUD, xếp lại HUD màn dọc và ngang cho hết đè nhau, icon chat và bảng Trò Chuyện toàn màn hình | Thiết kế 26/12, chưa code |
| [chien-dau-pk.md](chien-dau-pk.md) | Bảng Chiến Đấu (PK), năm icon chế độ, câu chữ | Thiết kế 26/12, chưa code |
| [da-quy.md](da-quy.md) | Đá quý: lời dẫn bốn loại đá, hội thoại Hoàn Nhan Hy Y (khảm, ghép, rương), dòng lỗ trên thẻ đồ | Chờ duyệt, viết 26/12 |
| [kinh-mach.md](kinh-mach.md) | Kinh mạch: bảng đồ thị 66 huyệt, hội thoại Nhạc Bất Quần (đột phá, ghép), tên và lời dẫn sáu món, câu báo toàn server | Chờ duyệt, viết 26/12 |
| [mat-tich.md](mat-tich.md) | Mật tịch: bảng Nhà Sưu Tầm và ba tiệm danh vọng, bảng Chân Võ, lời NPC, lời dẫn món | Chờ duyệt, viết 27/12 |
| [icon-code.md](icon-code.md) | Ấn tròn của nút và tab, icon HUD còn thiếu, ấn mười phái, icon tâm pháp: thay hình code tự vẽ | Tranh xong 28/12, chờ agent code nối |
| [danh-hieu.md](danh-hieu.md) | Danh hiệu nhân vật: tên, lời dẫn, năm nền khung, khung trên đầu, bảng Danh hiệu, thông báo, Thẻ Tiền Đồ | Nền khung duyệt 01/01/2027, tranh đã xuất, chờ agent code |

Đọc cùng: [../trang-bi.md](../trang-bi.md) (hệ thống trang bị), [../the-gioi.md](../the-gioi.md) (lore, giọng điệu ở mục 1, hình ảnh ở mục 9), [../kinh-te.md](../kinh-te.md) (cửa hàng, dược phẩm), [../vo-cong.md](../vo-cong.md) (chiêu, ngũ hành).

Ảnh mẫu, mockup HTML, file token và tranh gốc nằm ở `assets/example/` của repo web cũ (`~/personal/volam`); sang Unity chép vào `Art/_Example/` ở gốc repo, ngoài `Assets/` để Unity không nhập. Phần "chỗ trong code" của file này cập nhật sang Unity ngày 18/12/2026 theo `claude.unity.md` mục Giao diện; các quyết định thiết kế giữ nguyên. Spec kèm ảnh: Claude Doc "Spec UI: Thẻ đồ và bảng trang bị" (https://claude.ai/artifact/7MGfE5TEYqsiP9gM5dvtSp). Nếu thư mục này và spec khác nhau thì làm theo thư mục này.

## 1. Quyết định chung đã chốt

| Ngày | Quyết định |
|---|---|
| 16/12 | Phong cách: Cyberpunk cộng Tiên Hiệp. Nền tối trung tính chung cho mọi phái; màu nhấn (viền, tiêu đề, nút chính, quầng) đổi theo phái. Không dùng nền tím neon cố định. |
| 16/12 | Hình trong giao diện là **tranh 2D vẽ chi tiết** (raster), không vẽ bằng SVG hay khối hình bằng code. |
| 18/12 | Khung 9-slice cho USS: mỗi kiểu khung vẽ **một bản gốc trung tính (thang xám)**, tô màu theo phái bằng `-unity-background-image-tint-color` trong USS, không vẽ riêng từng phái. |
| 18/12 | Icon chiêu thức là **tranh raster PNG 128 × 128 px**, không dựng bằng SVG hay code ([chieu-thuc.md](chieu-thuc.md)). |
| 18/12 | Hiệu ứng chiêu: thân trộn thường màu hệ (= `Color` trong Skills.cs) + viền tối, chỉ quầng và tia lửa cộng sáng; dấu riêng Đạo Gia là vòng bùa linh quang lúc tụ khí; texture trắng xám dựng bằng code ([hieu-ung-vo-dang.md](hieu-ung-vo-dang.md)). Trên cảm ứng: 1 ô to + 6 ô cung, giữ 0,4 s để đổi chiêu, bỏ chip "Đổi". |
| 16/12 | Chia thiết kế theo mảng (trang bị, chiêu thức, dược phẩm và cửa hàng, nhân vật, NPC), mỗi mảng một file trong thư mục này. |

Giọng chữ trong giao diện theo mục 1 của the-gioi.md: kiếm hiệp là gốc, cyber chỉ đến từ linh thạch và linh quang, không chữ tiếng Anh trong game.

## 2. Hệ thống bốn tầng

Tầng dưới không biết tầng trên: đổi phái chỉ đổi tầng 1, thêm món đồ chỉ thêm tranh và dòng dữ liệu, không sửa component.

| Tầng | Gồm | Chỗ trong code |
|---|---|---|
| 1. Token | Màu, chữ, khoảng cách, góc vát, quầng | Biến USS trong `Assets/UI/Theme/tokens.uss`, đổi theme bằng lớp `.phai-<id>` trên phần tử gốc của `UIDocument` |
| 2. Component | Khung, nhãn, tab, ô, dấu trên ô, nút, thanh, dòng chỉ số, bảng tên | UXML template trong `Assets/UI/Components/` cộng lớp USS tiền tố `g-`; component có hành vi là `VisualElement` tùy biến (`[UxmlElement]`) trong `Runtime/UI` |
| 3. Màn hình | Thẻ đồ, so sánh, Nhân vật, Túi đồ, Rèn, Võ công, Nhiệm vụ, HUD… | `Assets/UI/Panels/<id>.uxml` cùng controller `Runtime/UI/Panels/<Id>Panel.cs`; HUD là `Assets/UI/Hud.uxml` (bản web: `p_<id>` trong `panels.ts`, `hud.ts`) |
| 4. Tranh | Tranh đồ, tranh vật phẩm; icon võ công và dược phẩm | Sprite trong `Assets/Game/Art/Items/`, `Assets/Game/Art/Icons/` ([trang-bi.md](trang-bi.md) mục 4); bản web dựng icon bằng SVG trong `skill-icons.ts`, không port |

## 3. Token (tầng 1)

Giá trị chuẩn nằm trong `tokens-v1.css` ở thư mục mẫu; chép sang `Assets/UI/Theme/tokens.uss` khi code, giữ nguyên tên biến (USS cũng khai biến dạng `--ten: giá trị;` và đọc bằng `var(--ten)`). Component mẫu ở `components-v1.css` chỉ để tham khảo hình, vì nhiều thuộc tính CSS không có trong USS (xem mục 4).

**Cố định, không đổi theo phái:**

| Nhóm | Biến | Giá trị |
|---|---|---|
| Nền | `--bg0` `--bg1` `--bg2` `--bg3` `--line` | #05090b, #071014, #0b1519, #111e23, #1d2a30. `--bg1` trùng nền tranh đồ |
| Chữ | `--tx1` đến `--tx4` | #f2f6f7, #c3ced3, #93a3ab, #5f6d73 |
| Phẩm chất (`Q_NAME`) | `--q0` đến `--q4` | Thường #b9b5cf, Tốt #53e08c, Hiếm #4fb2ff, Cực phẩm #bc72ff, Thần binh #ffc94d |
| Trạng thái | `--ok` `--ng` `--bon` `--aff` `--setc` `--lore` | đạt #6fe0a0, thiếu/lỗi #ff5a5a, thưởng và sửa chiêu #ffd35a, dòng thuộc tính #7fb8ff, thưởng bộ #53e08c, lời dẫn #c7b98f |
| Ngũ hành | `--kim` `--moc` `--thuy` `--hoa` `--tho` | Chỉ dùng cho icon chiêu, hiệu ứng, nhãn hệ; không làm màu khung |
| Chữ | `--f-disp`, `--f-body` | Phudu cho tiêu đề, tên, nút; Be Vietnam Pro cho nội dung. Cỡ `--fs-xs` đến `--fs-2xl` |
| Khối | `--cut`, `--cut-btn` | Góc vát khung 14 px, nút 8 px; góc mây cuộn ở bốn góc khung |

Màu phẩm chất **không đổi theo phái**, để người chơi nhận ra phẩm chất ở mọi theme. `Q_COLOR` trong `src/sim/items.ts` của bản web là bảng màu cũ, không port vào lõi Unity; giao diện dùng `--q0..q4`.

**Theo phái** (lớp `.phai-<id>`, bản web là `[data-phai=<id>]`): `--ac` nhấn chính, `--ac2` nhấn phụ và linh quang, `--acd` nền vùng, `--aura` độ mạnh quầng từ 0 đến 1.

| Phái | `--ac` | `--ac2` | `--acd` | `--aura` |
|---|---|---|---|---|
| Tân Thủ | #d9c49a | #a8865a | #3a2c1c | 0,18 (chưa có linh mạch nên gần như không quầng) |
| Thiếu Lâm | #f2c46a | #ff9b3a | #6a3e14 | 0,5 |
| Võ Đang | #dfe7ef | #7fb4e6 | #3a5470 | 0,45 |
| Nga Mi | #ffd6e4 | #ff8fb8 | #5c2a40 | 0,45 |
| Đường Môn | #e0b85a | #ffb13d | #1f3a32 | 0,45 |
| Ngũ Độc | #9be35f | #b07bff | #3b2a5c | 0,5 |

Phái mới thì thêm một dòng, lấy màu từ mục 9.5 của the-gioi.md. Trên màn hình cảm ứng (lớp `.touch` trên phần tử gốc, bản web là `html.touch`) các biến cỡ chữ và khoảng cách nhỏ lại một bậc.

## 4. Component dùng chung (tầng 2)

- **Khung:** bảng lớn, thẻ nổi (tooltip), thẻ nhỏ trong lưới. Góc vát, góc mây cuộn, quầng theo `--aura`. USS không có `clip-path`, `box-shadow`, gradient hay `calc()`, nên góc vát và góc mây cuộn là tranh khung 9-slice tô màu bằng `-unity-background-image-tint-color: var(--ac)`, còn quầng là một lớp 9-slice mờ sau khung với độ mờ đặt từ C# theo `--aura` (claude.unity.md mục Giao diện). Tranh khung và tranh quầng do agent thiết kế vẽ: mỗi kiểu khung một bản gốc thang xám, tô màu theo phái bằng tint (chốt 18/12/2026, mục 1).
- **Nhãn:** tiêu đề bảng, tab, chip (nhánh, bộ).
- **Ô:** đồ, chiêu, dược, trống. Viền và quầng màu phẩm chất.
- **Dấu trên ô:** ▲ mạnh hơn, ⚠ chưa có hiệu lực, ⊘ đồ nhánh khác, ◆ thuộc bộ, +n cường hóa.
- **Nút:** chính, phụ, nguy hiểm (bán, phân giải), vô hiệu.
- **Thanh:** máu, nội lực, độ bền, kinh nghiệm, tiến độ bộ.
- **Dòng:** nhãn: giá trị, chênh lệch ▲▼, điều kiện ✓✕, thuộc tính, thưởng bộ, sửa chiêu, lời dẫn in nghiêng.
- **Bảng tên:** tên màu phẩm chất kèm tên phẩm chất, quầng màu phẩm chất.

Giao diện chỉ đọc state và gọi lệnh của `Game`, theo quy tắc bắt buộc số 3 trong CLAUDE.md. Trạng thái gập, mở, tab lọc là state của giao diện, không lưu vào save.

## 5. Lộ trình

| Đợt | Nội dung | Phụ thuộc |
|---|---|---|
| D0 | Token và component, áp lên các bảng hiện có (chỉ đổi giao diện). Bản web đã làm 16/12 (token trong `src/ui/style.css`, `data-phai` trên `#ui`, mọi bảng dùng khung `.panel.v1`). Bản Unity làm lại: `tokens.uss`, lớp `.phai-<id>`, component khung, nút, tab, thẻ nhiệm vụ, công tắc, thanh kéo, ô chọn theo token. HUD, thanh kỹ năng, màn tạo nhân vật thuộc D3 và D5 | Tranh khung 9-slice thang xám (mục 1) |
| D1 | Thẻ đồ, so sánh hai thẻ, Nhân vật, Túi đồ; bộ Tân Thủ. Đã làm 16/12 ([trang-bi.md](trang-bi.md) mục 2), trừ khối Bộ đồ và sửa chiêu | Tên và tranh lớp nền cần mục 6.3 của [trang-bi.md](trang-bi.md) |
| D2 | Tranh đồ: lớp nền trước, catalog theo giai đoạn B và C của ../trang-bi.md. Đã có 9 tranh bộ Tân Thủ và 12 tranh dược phẩm (16/12). Chốt 7 bậc tranh và tên, đủ tên và lời dẫn cho mọi món lớp nền (16/12); còn 78 tranh bậc 2 đến 7 | Không |
| D3 | HUD và thanh kỹ năng ([chieu-thuc.md](chieu-thuc.md)) | D0 |
| D4 | Rèn, Cửa hàng ([duoc-pham-cua-hang.md](duoc-pham-cua-hang.md)), Võ công, Nhiệm vụ, Thần hành, Cài đặt | D0 |
| D5 | Màn tạo nhân vật ([nhan-vat.md](nhan-vat.md)) | Không (đã chốt người chibi 16/12) |

## 6. Chưa chốt (chung)

1. Đã chốt 16/12: người chibi nam, nữ ([nhan-vat.md](nhan-vat.md)).
2. Tên và lời dẫn vui cho vật phẩm tiêu hao ngoài dược phẩm ([duoc-pham-cua-hang.md](duoc-pham-cua-hang.md) mục 8; dược phẩm đã chốt dùng tên hài hước).
3. ~~Tranh khung 9-slice: vẽ một bản xám tô bằng tint hay vẽ riêng theo phái.~~ Đã chốt 18/12/2026: một bản gốc thang xám mỗi kiểu khung, tô bằng `-unity-background-image-tint-color` (mục 1). Còn mở: danh sách kiểu khung cụ thể (bảng lớn, thẻ nổi, thẻ nhỏ, nút, có thêm kiểu nào không), agent thiết kế đề xuất khi vẽ.
4. Icon ứng dụng của bản web (PWA, `docs/deploy-web.md` mục 6), thêm 29/12/2026: đang dùng lại icon bản web TS cũ (thanh kiếm vàng trên mặt trời đỏ, nền nâu đỏ) vì game chưa có logo riêng. Agent thiết kế vẽ icon chính thức hợp phong cách hiện tại, xuất một tranh vuông 1024 tràn viền có phần chính nằm trong đường tròn 80% ở giữa (vùng an toàn của icon maskable); agent code cắt ra `icon-192.png`, `icon-512.png` (góc bo), `icon-maskable-192.png`, `icon-maskable-512.png`, `apple-touch-icon.png` (180) trong `Assets/WebGLTemplates/LacKiem/`.
