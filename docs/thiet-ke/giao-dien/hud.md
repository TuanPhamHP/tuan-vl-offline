# Thiết kế giao diện: HUD trong thành và icon HUD

Chủ dự án giao ngày 20/12/2026 và duyệt hệ thống cùng ngày. Hai việc:

1. Bộ icon HUD cũ (kim loại tối, viền lam, `prompt-icon.md` mục 3) không đồng bộ với icon Phúc Lợi, Lôi Đài và bị chê xấu. Icon Phúc Lợi (rương sơn mài đỏ vàng) là chuẩn mới; mọi icon HUD vẽ lại theo nó.
2. HUD khi đứng trong thành bị chê xấu. Chủ dự án tự vẽ mẫu mới (`Art/_Example/hud/mockup/mau-chu-du-an.png`); bố cục dưới đây bám mẫu đó, chỉnh cho khớp các tính năng game đang có.

File này thay mục 3 của `prompt-icon.md` (quy cách icon HUD). Đọc cùng [README.md](README.md) (token màu) và [phuc-loi.md](phuc-loi.md), [loi-dai.md](loi-dai.md) (hai icon mẫu).

**Phạm vi:** chỉ hình và cách bày. Không đổi luật, số liệu, phím tắt hay hành vi của nút. Số trong mockup (máu, tiền, tọa độ, nhiệm vụ) là số giữ chỗ.

Mockup: `Art/_Example/hud/mockup/hud-thanh.html` (mở bằng trình duyệt, tranh nhúng sẵn), ảnh chụp `mockup/hud-thanh.png` (1920 × 886, chụp ở tỉ lệ 2). Nền cảnh là ảnh chụp bản đang chạy, chỉ để soi HUD. So icon cũ và mới: `Art/_Example/hud/so-sanh-icon.png`.

## 1. Icon HUD

### Quy cách hình

- Mỗi icon là **một vật thể vẽ màu đầy đủ**: sơn mài đỏ, vàng kim đánh bóng, điểm linh thạch xanh ngọc, viền sáng ấm, nhìn 3/4 hơi từ trên xuống. Nền trong suốt. Không tự vẽ đĩa, khung hay chữ trong tranh.
- Game vẽ **một đế tròn chung** (`ui/de_icon.png`: đĩa kính khói tối, viền vàng mảnh) dưới mọi icon, nên cả hàng đều nhau. Icon đặt đè lên đế, to hơn đế một chút (vật thể được phép tràn viền đế khoảng 5%), như mẫu của chủ dự án.
- Tên dưới icon: chữ trắng ngà `#fff3d6` đậm, viền tối dày (`#2a1608`), cỡ 18 tới 20 đơn vị ở màn ngang.
- **Chấm đỏ** ở góc trên phải icon khi có việc chờ (quà nhận được, đồ mới): tròn 18 đơn vị, đỏ `#e0201a` có điểm sáng, viền trắng ngà 2. Game vẽ, không nằm trong tranh. Nút nào có chấm là việc của agent code (ví dụ Phúc Lợi khi có mốc chờ nhận, Lôi Đài khi còn lượt có thưởng trong ngày); không có điều kiện rõ thì không vẽ chấm.
- Không đổi màu theo phái. Màu nhấn phái chỉ dùng ở chỗ khác (thanh, khung bảng).

### Danh sách

Tranh ở `Art/_Example/hud/icon/`: `<tên>.png` 512 px và `<tên>_s.png` 128 px (vật thể nằm gọn, lề khoảng 4%). Mười icon trùng tên với bộ cũ đã được thay sẵn ở `Assets/Game/Art/Icons/Resources/Icons/Hud/<tên>.png` (bản 128 px), nên `IconArt.Hud` dùng được ngay.

| Tên tệp | Nút | Hình | Trạng thái |
| --- | --- | --- | --- |
| `tui_do` | Túi Đồ | túi gấm đỏ buộc dây vàng, linh thạch xanh ở miệng túi | thay sẵn trong Assets |
| `nhan_vat` | Nhân Vật | hiệp khách áo lam viền vàng cầm kiếm | thay sẵn |
| `vo_cong` | Võ Công | bí kíp mở trang vàng, kiếm đặt ngang | thay sẵn |
| `nhiem_vu` | Nhiệm Vụ | cuộn giấy đầu vàng, dải lụa và dấu niêm đỏ | thay sẵn |
| `the_gioi` | Thế Giới (thay nút Nhiệm Vụ) | hỗn thiên nghi vàng ôm quả cầu ngọc có núi sông, chân sơn mài đỏ | mới 25/12/2026, ở `Art/_Example/the-gioi/icon/`, cần nhập vào Assets; bảng ở [the-gioi.md](the-gioi.md) |
| `ban_do` | Bản Đồ | cuộn bản đồ mở nửa, núi sông và đường chấm đỏ | thay sẵn |
| `cai_dat` | Cài Đặt | pháp luân đồng vàng tám nan, ngọc xanh ở trục | thay sẵn |
| `auto` | Auto | hai kiếm chuôi vàng bắt chéo trên xoáy linh quang | thay sẵn |
| `khoa` | Khóa mục tiêu | vòng ngắm vàng bốn mũi, ngọc đỏ giữa | thay sẵn |
| `nhat` | Nhặt đồ | bàn tay tay áo đỏ đỡ linh thạch và hai đồng tiền | thay sẵn |
| `danh_thuong` | Nút đánh thường (nền chung khi phái chưa có icon riêng) | nắm tay găng vàng, vệt chém vàng | thay sẵn |
| `linh_phuong` | Linh Phường | quầy hàng mái ngói đỏ, linh thạch và đồng tiền lỗ vuông | mới, cần nhập vào Assets |
| `cho` | Chợ (thu mua, đấu giá) | búa đấu giá sơn mài đỏ đầu bịt vàng gõ lên đế tròn, một thỏi vàng bên phải | mới 24/12/2026, đã đặt vào Assets; so với cả hàng ở `Art/_Example/hud/so-sanh-cho.png` |
| `loi_dai` | Lôi Đài | lôi đài vuông thảm đỏ, kiếm giáo bắt chéo, cờ Tống Liêu | mới, thay icon đĩa vàng ở `Art/_Example/loi-dai/ui/loi_dai.png` |
| `pk_luyen`, `pk_chien1`, `pk_chien2`, `pk_chien3`, `pk_dosat` | nút chế độ PK | xem [chien-dau-pk.md](chien-dau-pk.md) mục 1 | mới 26/12/2026, đã đặt vào Assets |
| `to_doi` | bảng Tổ Đội | ba hiệp khách sau lá cờ đỏ | mới 26/12/2026, đã đặt vào Assets |
| `phuc_loi` | Phúc Lợi | giữ nguyên `Art/_Example/phuc-loi/tranh/phuc_loi.png` | đã có |

Icon `loi_dai` cũ có đĩa vàng riêng, đặt lên đế chung sẽ thành hai lớp đĩa, nên vẽ lại bản không đĩa. Bản cũ vẫn dùng được ở chỗ khác (thẻ trong bảng Lôi Đài).

## 2. Mảnh trang trí vàng

Tranh ở `Art/_Example/hud/ui/`, giữ nguyên tỉ lệ, nền trong suốt. Dùng như ảnh thường (không 9-slice), co theo cỡ ghi dưới.

| Tên tệp | Cỡ gốc | Dùng ở | Ghi chú |
| --- | --- | --- | --- |
| `khung_chan_dung.png` | 473 × 437 | khung chân dung | vòng vàng có mây cuộn trái dưới, phải trên; lòng trong suốt. Chân dung tròn nằm dưới khung, đường kính khoảng 65% bề ngang khung, tâm ở khoảng (51%, 50%) |
| `huy_hieu_cap.png` | 357 × 359 | huy hiệu cấp | đĩa vàng lòng men đỏ; số cấp chữ trắng ngà đậm, viền tối, đặt giữa |
| `goc_may.png` | 438 × 441 | bốn góc minimap | góc chữ L, mây cuộn ở góc dưới trái; ba góc còn lại xoay 90°, 180°, 270° |
| `vong_nut_danh.png` | 459 × 461 | viền nút đánh thường | vòng vàng dày chạm mây; lòng trong suốt, icon tròn đường kính khoảng 68% bề ngang vòng |
| `de_icon.png` | 354 × 353 | đế chung của mọi icon HUD, ô bình máu | |
| `vien_chieu.png` | 360 × 360 | viền nút chiêu | vòng vàng mảnh; icon chiêu tròn đường kính khoảng 88% bề ngang vòng, nằm dưới viền |
| `the_phai.png` | 545 × 190 | thẻ môn phái dưới thanh máu | đầu trái là ô tròn đặt ấn phái, thân nâu sẫm ghi tên phái, đuôi nhọn |
| `may_goc.png` | 455 × 387 | mây trang trí góc dưới phải (sau cụm chiêu), lật gương cho góc dưới trái | độ mờ 60 tới 95%, không nhận chạm |

Thanh máu, nội lực, kinh nghiệm, cột menu, ô nhật ký và nút bộ chiêu vẽ bằng code (màu ở mục 3), không cần tranh.

## 3. Bố cục màn ngang

Kích thước tính trên tờ 1920 × 886 của mockup; game co theo tỉ lệ màn như HUD hiện tại.

```
┌──────────────────────────────────────────────────────────────────────────┐
│(◯)Thiếu hiệp                       [PL•][LĐ•][LP][TĐ•][BĐ]  ┌ Lạc Hà Trấn ┐│
│ 30 ▰▰▰▰HP▰▰▰▰▶                                               │  minimap    ││
│    ▰▰▰MP▰▰▰▶                                                 └─────────────┘│
│    (ấn) Võ Đang ▶                                             4 bạc 79 đồng │
│┌──┐ [Chính tuyến] ...                                              (Khóa)   │
││NV│ Hạ ...: 4/10                                                   (Auto)   │
││NVật                                                          (c)           │
││VC│                                                       (c)    (c)       │
││CĐ│                                                    (c)   (c)  ( ĐÁNH )  │
│└˅─┘           [nhật ký một dòng ............ ˄]   (bình 84)      ① ② ③ ④  │
└──────────────────────────────────────────────────────────────────────────┘
```

**Góc trên trái: thông tin nhân vật**
- Chân dung tròn trong `khung_chan_dung` (khung rộng 168). Bấm mở Nhân Vật như hiện nay.
- Huy hiệu cấp (`huy_hieu_cap`, 50) đè góc dưới trái khung chân dung, số cấp cỡ 20.
- Tên nhân vật bên phải khung, cỡ 26, chữ trắng ngà viền tối.
- Thanh HP (rộng 290, cao 30) và MP (rộng 270): đầu trái thẳng có vạch vàng `#e3b65a` dày 3, đầu phải nhọn (mũi 16). HP chuyển `#ff8b6e` → `#d8342a` → `#8e1412` từ trên xuống; MP `#8ee8ff` → `#2a9ed8` → `#145a8e`. Nền phần trống `#2a1a12`. Chữ "HP"/"MP" bên trái, số "hiện tại / tối đa" giữa thanh, cỡ 17.
- Vạch kinh nghiệm mảnh (cao 5) dưới MP, vàng `#c88a2a` → `#ffe08a`. Mẫu của chủ dự án không có, giữ lại vì game đang hiện kinh nghiệm.
- `the_phai` (rộng 250) dưới các thanh: ấn phái trong ô tròn đầu trái, tên phái chữ `#ffe9b8` cỡ 22. Tân Thủ ghi "Tân Thủ". Ấn phái tạm dùng icon chiêu nội công đặc trưng của phái (mockup dùng `dg_thaicuc`); khi có huy hiệu phái riêng thì thay. **Đã bỏ ngày 25/12/2026** (chủ dự án): bảng tên không còn thẻ phái.
- Icon trạng thái (buff, debuff) giữ hàng nhỏ dưới khung người chơi.
- **Chủ dự án đổi ngày 25/12/2026.** Cả khung người chơi (chân dung, tên, HP, MP, nút PK) thu còn 70% số đo trên (`TOP_K` trong `Runtime/UI/HudTop.cs`); cột menu trái, hàng icon trạng thái và bảng nhiệm vụ dời lên ngay dưới khung. Nút chế độ PK nằm ngay sau thanh HP, cao bằng hai thanh HP và MP, tên chế độ dưới nút. Icon PK thay hai kiếm bắt chéo bằng đại đao dính máu vẽ bằng code (`HudIcon.Saber`): lưỡi tô màu chế độ (Luyện công xanh lục, ba phe Chiến đấu vàng, tím, lam, Đồ sát đỏ), số giọt máu 1, 2, 3 theo mức nguy hiểm. Có tranh `pk_*` của agent thiết kế thì tranh thay hình vẽ.

**Góc trên phải: hàng icon và minimap**
- Hàng 7 icon (từ 24/12/2026), từ trái sang: **Thế Lực, Phúc Lợi, Lôi Đài, Ngự Các, Chợ, Túi Đồ, Bản Đồ**. Mỗi nút rộng 104: đế 80, icon 76, tên dưới. Ngự Các dùng tranh `linh_phuong`. Mockup và sơ đồ trên vẽ từ lúc hàng còn 5 nút.
- Minimap vuông 216 × 190, viền vàng `#c99a3e` dày 2, bốn góc `goc_may` (70). Tên map ở đầu khung trên dải tối mờ hai đầu, tọa độ dưới tên. Chấm người chơi giữ như hiện nay. Bấm mở Bản Đồ.
- Tiền ngay dưới minimap, chữ vàng `#ffd75a` cỡ 18, hiển thị qua hàm tiền chung (không tự ghép chữ).

**Cột menu dọc bên trái**
- Khung dọc rộng 104, nền tối `rgba(28,18,12,.86)`, viền vàng `#c99a3e` dày 2, bo 14.
- Từ trên xuống: **Thế Giới, Nhân Vật, Võ Công, Cài Đặt** (Thế Giới thay Nhiệm Vụ từ 25/12/2026), mỗi nút cao 108 (đế 64, icon 68, tên cỡ 18). Đáy cột là mũi tên vàng gập cột lại (thu còn mũi tên).
- Bảng theo dõi nhiệm vụ đứng ngay bên phải cột (cách 12), nền tối mờ dần sang phải, vạch vàng bên trái; tiêu đề vàng `#ffd75a` cỡ 17, dòng bước cỡ 15, số tiến độ xanh ngọc `#7ff0c8`. Các tab Nhiệm vụ, Truy nã hiện có giữ ở đầu bảng này, thêm tab Tổ đội từ 26/12/2026 ([to-doi.md](to-doi.md) mục 2).

**Dưới phải: cụm chiêu**
- Nút đánh thường: `vong_nut_danh` 186 ở góc, icon tròn trong lòng (icon của chiêu đánh thường theo phái, thiếu thì `danh_thuong`).
- Chiêu: vòng tròn icon 84 dưới `vien_chieu` 96, xếp trên hai cung quanh nút đánh (cung trong bán kính 170, cung ngoài 290 tính từ tâm nút đánh). Tầng chiêu ở góc dưới phải chữ `#ffe9b8` cỡ 16. Đang hồi chiêu: phủ quạt tối 62% quay theo thời gian, số giây giữa nút cỡ 24.
- Auto: nút icon trên cung, phía trên phải cụm; đang bật thì đế sáng viền vàng. Khóa mục tiêu: nút nhỏ hơn (đế 64) ngay trên Auto.
- Ô bình máu: đế chung 84 với tranh bình đang chọn, số lượng góc dưới phải, đặt bên trái cung ngoài. Màn cảm ứng đổi từ 26/12/2026: xem mục 5.
- Bốn nút bộ chiêu 1 đến 4: tròn 28 dưới cụm, đang chọn thì viền `#ffd75a`, nền `#5a3a12`.
- `may_goc` sau cụm chiêu ở góc dưới phải, không nhận chạm.

**Giữa dưới: nhật ký một dòng**
- Thanh cao 58, rộng khoảng 1/3 màn, nền `rgba(18,11,7,.8)`, viền `#b8893a` dày 2, bo 12. Đầu trái là ô tròn icon nhỏ (`nhiem_vu_s`), giữa là dòng nhật ký mới nhất cỡ 19: nhãn kênh màu lam `#7fd8ff` ("[Hệ thống]", "[Chiến đấu]"), tên vật phẩm, số màu vàng `#ffd75a`. Đầu phải là nút mũi tên mở rộng.
- Mở rộng thì thành bảng nhật ký như hiện nay với các tab Tổng hợp, Chiến đấu, Hệ thống.
- Đây là nhật ký chơi đơn, không phải ô chat. Không có kênh "Thế Giới" như mẫu.

**Không đổi:** joystick dưới trái, mục tiêu giữa trên, nút nói chuyện nhanh với NPC cạnh cụm chiêu, tên trên đầu nhân vật.

## 4. Màn dọc và máy tính

- Máy tính (chuột, bàn phím): cùng bố cục; nhãn phím tắt nhỏ ở góc nút như hiện nay.
- Màn dọc (thiết kế lại 26/12/2026): mọi icon ẩn sau nút ☰, mặc định thu gọn, mở ra không có nền; bảng theo dõi có tab Tổ đội và mặc định còn một dòng. Màn cảm ứng dọc và ngang: hai ô bình nằm trên cung ngoài cùng của cụm chiêu, joystick to hơn 10%. Riêng màn dọc bỏ khung chat, thay bằng icon chat mở bảng Trò Chuyện toàn màn hình. Bảng xếp chỗ đầy đủ ở [to-doi.md](to-doi.md) mục 3, 3b, 3c, áp cả cho chỗ đè nhau ở màn ngang. Cụm chiêu thu nhỏ 85% như cũ.

## 5. Nguồn tranh

Vẽ bằng Figma AI (GPT Flare) ngày 20/12/2026, 5 ảnh lưới 2 × 2 ở `Art/_Example/hud/goc/` (khoảng 45 credit):

| Ảnh | Nội dung |
| --- | --- |
| `luoi-1.png` | tui_do, nhan_vat, vo_cong, nhiem_vu |
| `luoi-2.png` | ban_do, linh_phuong, cai_dat, loi_dai |
| `luoi-3.png` | auto, khoa, nhat, danh_thuong |
| `luoi-4.png` | khung_chan_dung, huy_hieu_cap, goc_may, vong_nut_danh |
| `luoi-5.png` | de_icon, vien_chieu, the_phai, may_goc |

Icon `cho` vẽ thêm ngày 24/12/2026 cùng model, 1 ảnh `luoi-6.png` (khoảng 9 credit): bốn biến thể búa đấu giá, dùng ô trên trái vì búa và thỏi vàng rõ nhất ở cỡ 80 và 48.

Năm icon PK và `to_doi` vẽ ngày 26/12/2026 cùng model, 1 ảnh lưới 3 × 2 `luoi-7.png` (khoảng 9 credit), cắt bằng `cong-cu/cat-3x2.py`.

Cắt: icon bằng `Art/_Example/vat-pham-linh-thach/cong-cu/cat-luoi.py`; mảnh giao diện bằng `cong-cu/cat-vung.py` (theo vùng liền, vì `the_phai` tràn qua ô lưới). Mockup ghép bằng `cong-cu/build.py` từ `cong-cu/mockup.tpl.html`.

Câu lệnh mẫu để vẽ thêm icon cùng kiểu (tiếng Anh, lưới 2 × 2):

```
Four separate mobile game HUD menu icons arranged in a 2x2 grid, each object centered in its own quadrant with generous empty space around it, transparent background. Consistent style for all four: richly hand-painted xianxia wuxia mobile game icon art, like a premium red lacquer and gold treasure chest icon: vivid saturated colors, deep red lacquer, polished gold trim and filigree, small glowing teal-cyan spirit crystals as accents, warm golden rim light, soft painterly shading, thick bold readable silhouette, slight 3/4 top-down view, same scale and line weight. Top-left: {…}. Top-right: {…}. Bottom-left: {…}. Bottom-right: {…}. No text, no letters, no frame, no circle or disc background.
```

## 6. Chưa chốt

- Mẫu của chủ dự án có **Hoạt Động, Shop, Quà, Bạn Bè**. Game chưa có hệ thống tương ứng (Bạn Bè cũng không hợp bản chơi đơn), nên chưa vẽ. Khi có tính năng thì vẽ thêm theo câu lệnh mẫu ở mục 5.
- Cảnh trấn trong mẫu (hoa đào, đèn lồng ấm, màu nắng chiều) là việc tranh map, không thuộc đợt này.
- Huy hiệu riêng cho từng phái (thay icon chiêu trên thẻ phái): chưa vẽ.
- **Sát khí** (agent code thêm ngày 27/12/2026, `docs/thiet-ke/sat-khi.md` mục 8; chờ agent thiết kế duyệt hình và chữ): ô số sát khí dùng tranh số của client JX2 (`\UImage\momentum_number`), máy tính đặt trên thanh chiêu canh phải, màn cảm ứng đặt ở góc trên trái nút đánh chính; chưa giải tranh thì vẽ số bằng chữ HUD trên nền tối. Chữ do agent code tự viết, cần viết lại cho khớp giọng game:
  - lời báo khi bấm chiêu: "Trị sát khí chưa đủ: {chiêu} cần {n} điểm, đang có {m}.", "Ở đây không dùng được chiêu trấn phái.";
  - nhật ký: "Học {chiêu}: sư phụ truyền cho 10 điểm sát khí. Trị sát khí hiện trên thanh kỹ năng, tung chiêu trấn phái là tiêu.", "Vào phó bản: trị sát khí về 0.", "{chiêu} luyện thành thạo, lên cấp {n}.", "Đã dùng {món}: trị sát khí {n}.";
  - lý do không dùng Đấu hồn, Nghịch Lân: "Chưa học chiêu trấn phái nên chưa có trị sát khí.", "Ở đây không có sát khí.", "Ở đây trị sát khí không tăng được." (câu đủ 10 điểm lấy nguyên lời server);
  - dòng công dụng trên thẻ món: "Dùng: trị sát khí thành 10. Chỉ dùng được khi đã học chiêu trấn phái và sát khí dưới 10.", "Dùng: trị sát khí cộng 1. …";
  - bảng Võ công: "Cấp 6 tới 10 luyện bằng số lần tung, mỗi lần tung được 1 điểm luyện. Điểm luyện {n}/100." và đuôi "Đã đủ điểm, lên cấp khi nhân vật đạt cấp {n}.";
  - Cài đặt, bảng Auto: công tắc "Dùng Đấu hồn khi đánh boss", dòng phụ "Sát khí thiếu cho chiêu trấn phái thì dùng một Đấu hồn trong hành trang".
- **Nút Bắt đầu, Dừng và tự làm việc sư môn ở bảng theo dõi** (agent code thêm ngày 27/12/2026 theo yêu cầu chủ dự án; chờ agent thiết kế duyệt chữ): nút Bắt đầu, Dừng của tab Truy nã to gấp 1,5 (cao 36, chữ 18, rộng tối thiểu 86 đơn vị panel để đổi chữ không xô hàng; chữ số lần hôm nay co lại, cắt bằng dấu ba chấm khi hàng hẹp). Tab Nhiệm vụ có thêm một hàng dưới các việc đang theo dõi, chỉ hiện khi đã nhập môn, gồm số việc sư môn hôm nay và nút Bắt đầu, Dừng cùng cỡ: bấm Bắt đầu thì auto chỉ làm việc sư môn (nhận ở sứ giả, làm, trả, nhận tiếp) tới khi hết lượt trong ngày hay gặp việc không làm được, tự di chuyển thì dừng như truy nã, và hai chế độ không chạy cùng lúc. Chữ do agent code tự viết, cần viết lại cho khớp giọng game:
  - hàng sư môn: "Việc sư môn hôm nay {n}/{20}", nút "Bắt đầu", "Dừng" (dùng lại chữ của tab Truy nã);
  - lời báo khi bấm Bắt đầu mà không được: "Chưa nhập môn nên chưa có việc sư môn.", "Hôm nay đã trả đủ {20} việc sư môn.";
  - nhật ký: "Bắt đầu tự làm việc sư môn.", "Dừng việc sư môn." (bấm Dừng), "Tự di chuyển nên dừng việc sư môn.", "Hôm nay đã trả đủ {20} việc sư môn. Dừng việc sư môn.", "Chết {3} lần liên tiếp khi làm việc sư môn, dừng việc sư môn.", "Dừng việc sư môn: không tới được người nhận thư.", "Dừng việc sư môn: làm mãi không nhích.", "Sứ giả chưa giao được việc sư môn nào hợp sức, dừng việc sư môn.", "Không thấy sứ giả môn phái nào tới được, dừng việc sư môn.", "Không thấy bãi quái của việc sư môn, dừng việc sư môn.", "Không thần hành được tới {map}, dừng việc sư môn.";
  - dòng trạng thái auto: "Việc sư môn" (lúc vừa bật).
- **Hàng ô phím tắt vật phẩm** (agent code thêm ngày 29/12/2026 theo yêu cầu chủ dự án, mục 8; chờ agent thiết kế duyệt hình và chữ): ô dùng lại ô dược phẩm, ô món hàng của Túi đồ, nhãn phím là chip phím tắt sẵn có của HUD; chưa có tranh khung riêng cho hàng ô như client JX2. Chữ do agent code tự viết, cần viết lại cho khớp giọng game:
  - tên ô thuốc nhanh: "Thuốc nhanh sinh lực", "Thuốc nhanh nội lực"; hai nút chọn trên thẻ bình: "Đúng bình này", "Thuốc nhanh sinh lực" (nội lực), câu thêm "Thuốc nhanh tự chọn bình hợp lượng đang thiếu như nút thuốc cũ.";
  - nút trên thẻ món: "Gán phím tắt", "Gán phím tắt (đang ở phím {phím})", lời dặn dưới hàng chọn ô: "Chọn ô để gán, ô tô đậm đang giữ món này và bấm lại là gỡ. Ô sẫm vừa đã có món khác. Cũng kéo được món từ hành trang thả vào hàng ô dưới khung chat; chuột phải lên ô là gỡ.";
  - lời báo: "Đã gán {món} vào phím {phím}.", "Đã gán {món} vào phím {phím}, thay {món cũ}.", "Đã gỡ {món} khỏi phím {phím}.", "Ô phím tắt {phím} còn trống: kéo món dùng được từ Túi đồ thả vào ô.", "Không còn {món} trong hành trang.", "{món} không gán vào ô phím tắt được, chỉ gán món dùng được bằng nút Dùng hay Uống.", "{món} không dùng từ ô phím tắt được.";
  - các lý do khác lấy nguyên lời của lệnh dùng món (uống thuốc, mở túi, dùng món hàng).
- **Ô vật phẩm, trang bị trong bộ chiêu** (agent code thêm ngày 29/12/2026 theo yêu cầu chủ dự án, mục 10; chờ agent thiết kế duyệt hình và chữ): ô món trên cụm chiêu dùng lại ô của Túi đồ đặt trong vòng viền chiêu, dấu đang mặc là chấm xanh và viền màu nhấn, ô trang bị đã mất ghi chữ trên nền ô trống; chưa có tranh riêng. Chữ do agent code tự viết, cần viết lại cho khớp giọng game:
  - tab bảng Bộ chiêu: "Chiêu đã học", "Vật phẩm", "Trang bị"; ô trống của tab: "Chưa có vật phẩm dùng được trong hành trang.", "Chưa có trang bị hay thú cưỡi nào.";
  - lời dặn: "Chạm một ô để chọn, rồi chạm một chiêu, vật phẩm hay trang bị bên trái để đặt vào ô đó. Chạm lại ô đang chọn để bỏ món khỏi ô. …" và "Trên cụm chiêu, chạm ô vật phẩm là dùng. Chạm ô trang bị là mặc vào, món cùng chỗ đang mặc về hành trang; chạm ô của món đang mặc (chấm xanh) là tháo ra. Ô thú cưỡi đổi sang con đó, chạm lại để lên hay xuống ngựa. Món đã bán hay mất thì ô mờ, vẫn giữ chỗ cho tới khi bỏ.";
  - lời báo: "Bộ này đã đầy. Chọn một ô để thay.", "Đã mặc {món}.", "Đã tháo {món}.", "Món trang bị này không còn trong hành trang.", "Hành trang đầy, không tháo {món} được.", "Không tìm thấy món trang bị này trong hành trang.", "Không còn thú cưỡi {ngựa}.", "Chưa có thú cưỡi {ngựa}.", "Ô {n} của bộ chiêu không giữ vật phẩm hay trang bị.", "Chưa đặt được món này.";
  - chữ trên ô: "Đã mất"; câu thêm dưới hàng chọn ô của thẻ trang bị (máy tính): "Bấm ô trang bị là mặc vào, thay món cùng chỗ; đang mặc thì tháo ra.";
  - câu sửa của mục 8: "{món} không gán vào ô phím tắt được, chỉ gán món dùng được bằng nút Dùng hay Uống, trang bị hay thú cưỡi."
- **Chiêu ở hàng ô phím tắt** (agent code thêm ngày 31/12/2026 theo yêu cầu chủ dự án, mục 8; chờ agent thiết kế duyệt chữ): ô chiêu vẽ bằng icon chiêu của bảng Võ công trong viền màu chiêu, chiêu đang hồi phủ tối kèm số giây như bình thuốc khi PK. Chữ do agent code tự viết:
  - lời báo: "{chiêu} là tâm pháp, học rồi thì tự có tác dụng, không gán vào ô phím tắt.", "{chiêu} là đòn thường, đã ở ô chuột trái.", "Chưa học {chiêu}, hay chiêu không thuộc hệ phái đang theo.";
  - câu sửa của mục 8: "{món} không gán vào ô phím tắt được, chỉ gán món dùng được bằng nút Dùng hay Uống, trang bị, thú cưỡi hay chiêu.", "Ô phím tắt {phím} còn trống: kéo món dùng được từ Túi đồ hay chiêu từ bảng Võ công thả vào ô.";
  - câu thêm ở bảng Bộ chiêu (máy tính): "Kéo chiêu, vật phẩm hay trang bị bên trái thả xuống hàng ô dưới khung chat để gán vào phím 1 tới 8."
- Điều kiện hiện chấm đỏ (agent code đề xuất, chủ dự án duyệt 20/12/2026, đã code): Phúc Lợi khi có mốc chờ nhận; Lôi Đài khi đủ cấp, đủ danh vọng và còn trận có thưởng trong ngày; Túi Đồ khi còn túi Yếu Quyết hoặc Mật Tịch chưa mở; Chợ (thêm 24/12/2026) khi có tin đấu giá chưa xem (bị vượt giá, phiên đã chốt) hay hòm đấu giá còn món; Linh Phường và Bản Đồ không có chấm.

## 7. Chỗ bản code lệch mockup (chủ dự án chấp nhận 20/12/2026)

- Cụm chiêu giữ đủ 8 ô (3 vòng trong, 5 vòng ngoài) và ô chuột phải trên máy tính, nên hai bán kính cung chặt hơn số ở mục 3. Viền vàng của nút chiêu bằng cỡ chạm tối thiểu 48 điểm CSS, to hơn mockup khoảng 14%.
- Giữ cả ô bình máu và ô bình nội lực, đặt cạnh nhau trên đế chung; viền ngoài đổi màu theo phẩm cấp bình.
- Chân dung chưa có tranh, trong khung vàng vẫn là hình nhân tạm.
- Ấn phái lấy icon chiêu trấn phái của nhánh; phái chưa có icon chiêu và Tân Thủ để ô trống.
- Tab Truy nã là chữ ở đầu bảng theo dõi, cạnh tab Nhiệm vụ.
- Dòng trạng thái auto nằm ngay trên thanh nhật ký.
- Khóa đứng trên Auto khi còn chỗ dưới minimap; màn thấp thì đứng cạnh Auto.
- Chữ có mức sàn 17 đơn vị trên màn cảm ứng, vì cỡ chữ của mockup quy ra điện thoại thật chỉ còn khoảng 7 điểm CSS.
- Màn cảm ứng ngang: icon trong cột trái tự thu nhỏ khi cột chạm joystick. Khung mục tiêu lệch sang trái, nằm giữa khung người chơi và hàng icon.
- Bốn nút bộ chiêu to hơn 28 đơn vị trên màn cảm ứng để bấm được.

## 8. Hàng ô phím tắt vật phẩm (máy tính, 29/12/2026)

Chủ dự án giao ngày 29/12/2026 kèm ảnh mẫu JX2: "Bổ sung thêm các ô phím tắt vật phẩm ở đây để ấn trên màn desktop nhé." Code ở `Assets/Game/Core/Data/OVatPham.cs` (khóa ô, phím, món gán được), `Assets/Game/Core/Sim/Game.OVatPham.cs` (lệnh gán, gỡ, đổi chỗ, dùng), `Assets/Game/Runtime/UI/HudItemBar.cs` (hàng ô, kéo thả), nút "Gán phím tắt" ở `BagPanel.cs`; test `OVatPhamTests`.

- **Chỗ đặt:** chỉ bản máy tính (không cảm ứng). Một hàng 8 ô vuông ở mép dưới trái, canh trái theo khung chat và không rộng quá khung chat; khung chat đứng ngay trên hàng ô, dòng khung/giây vẫn ở dưới cùng. Hàng ô không chạm thanh chiêu, nút Auto vì khung chat vốn đã dừng trước các phần đó. Màn cảm ứng ẩn cả hàng, giữ nguyên bố cục điện thoại; thẻ món trên màn cảm ứng cũng không có nút gán. Ô cạnh 46 đơn vị HUD (tối thiểu 34 điểm, cách nhau 4).
- **Hình ô:** ô dược phẩm và ô món hàng của Túi đồ (tranh client, viền màu phẩm cấp, số đang có ở góc dưới phải), ô trống là ô trống của lưới túi; nhãn phím ở góc trên trái bằng chip phím tắt của HUD. Hết món thì ô mờ 40% và hiện số 0 nhưng vẫn giữ gán, mua lại là dùng tiếp. Thuốc đang giãn cách khi PK thì ô phủ tối kèm số giây còn lại.
- **Phím (chủ dự án chốt khoảng 13:55 ngày 29/12/2026):** phím 1, 2, 3, 4, 5, 6, 7, 8 ở hàng số trên bàn phím cho ô 1 tới 8, không tính bàn phím số. Phím 1 tới 8 chỉ còn dùng cho hàng ô: trước đây phím 1, 2 uống thuốc qua hai nút thuốc nhanh, nay ô 1, ô 2 mặc định giữ **thuốc nhanh sinh lực, nội lực** (khóa `nhanh:hp`, `nhanh:mp`), uống y như hai nút cũ (`Game.UsePot(nhu cầu)`: dòng đúng nhu cầu rồi dòng cả hai, bình nhỏ nhất đủ 80% lượng đang thiếu, hết bình nội lực thì Hồi Khí Đan; số lượng gộp cả dòng cả hai; bấm lúc đang đầy thì im lặng), nên người chơi quen tay vẫn bấm 1, 2 uống thuốc như trước. Nhân vật mới và save cũ chưa có gán đều được đặt sẵn hai ô này. Đã soát: ngoài hàng ô không còn chỗ nào dùng phím 1 tới 8 (đổi bộ chiêu là F1 tới F4, chọn mục tiêu là Tab, lớp web không bắt phím).
- **Hai nút thuốc nhanh cũ [Đ]:** bản máy tính ẩn hẳn hai nút thuốc cạnh thanh chiêu vì trùng việc với ô 1, ô 2 (cùng tranh bình sẽ uống, cùng số lượng); khung chat và hàng ô dùng luôn chỗ cũ của hai nút. Bản cảm ứng giữ nguyên hai nút thuốc trong cụm chiêu. Gỡ thuốc nhanh rồi muốn gán lại thì mở thẻ một bình sinh lực hay nội lực, bấm "Gán phím tắt", chọn "Thuốc nhanh sinh lực" (hay nội lực) rồi chọn ô.
- **Món gán được:** thuốc nhanh sinh lực, nội lực, mọi bình thuốc theo dòng và cấp (sinh lực, nội lực, cả hai, Cửu Chuyển), món hàng có nút Dùng ở Túi đồ (`Shops.Usable`: đan, hộp quà, rương, bánh…) và túi mở ra món. Không gán được món phải chọn thêm ở thẻ (đá Linh thạch (Khảm), khắc bản chọn dòng, hộp vũ khí chưa giám định, Tẩy Tủy, đá mài, đá nâng Văn Sức, Võ Lâm Bảo Điển) và món mở bảng hay chỉ dùng một lần (Tụ Linh Đỉnh, tủ áo, vật liệu uẩn linh, sách mở rộng hành trang). Từ bản 33 hàng ô nhận thêm trang bị và thú cưỡi theo luật ở mục 10.
- **Chiêu (chủ dự án chốt 31/12/2026):** ô giữ được cả chiêu như F1 tới F8 của JX2 (khóa `chieu:<id chiêu>`, không đổi bản save). Gán được chiêu chủ động đã học của hệ phái đang theo (`Game.Slottable`), trừ đòn thường (đã ở ô chuột trái) và tâm pháp. Kéo chiêu từ bảng Võ công hay tab "Chiêu đã học" của bảng Bộ chiêu thả lên một ô. Bấm ô hay phím là ra chiêu qua `App.UseSkillId`, cùng đường với nút "Dùng" của bảng Võ công: nhắm theo cài đặt "Tự chọn mục tiêu trong tầm chiêu" (mục 9), báo lý do không ra được (thiếu nội lực, đang hồi, chiêu theo ngựa…). Chiêu đang hồi thì ô phủ tối kèm số giây. Đổi hệ phái hay quên chiêu thì ô mờ mà vẫn giữ gán.
- **Gán, gỡ:** kéo ô bình thuốc hay ô món từ Túi đồ thả lên một ô; kéo ô chiêu, vật phẩm, trang bị ở lưới bên trái của bảng Bộ chiêu cũng được (chạm nhả tại chỗ vẫn đặt vào ô của bộ đang xem); hoặc bấm nút "Gán phím tắt" trên thẻ món rồi chọn ô. Từ 31/12/2026 mọi món trong Túi đồ đều kéo được: món không gán được thì thả xuống báo lý do, trước đó kéo món không gán được thì không có gì xảy ra. Mỗi món một ô [Đ]: gán vào ô khác là chuyển chỗ, gán vào ô đang có món khác là thay. Bấm chuột phải lên ô hay kéo ô ra ngoài hàng là gỡ; kéo ô thả lên ô khác là đổi chỗ.
- **Dùng:** bấm ô hay bấm phím của ô. Lệnh đi qua đúng lệnh công khai như nút ở Túi đồ: bình thuốc qua `Game.UsePot(dòng, cấp)` với luật uống thuốc JX2 (hồi dần, bộ phần trăm và giãn cách chỉ khi PK, giới hạn bình ở lôi đài), túi qua `Game.OpenPouch`, món hàng qua `Game.UseGoodsN(id, 1)` (viên khóa trước). Không dùng được thì báo lý do của lệnh đó.
- **Save:** `Char.ItemBar` (save bản 30), mỗi ô là khóa `nhanh:hp`, `nhanh:mp`, `pot:<dòng>:<cấp>` hay id món hàng, chuỗi rỗng là ô trống; ô dị dạng, khóa lạ, khóa trùng thì trống. Bản 31: thuốc nhanh chưa có ở ô nào mà ô mặc định của nó (ô 1 sinh lực, ô 2 nội lực) còn trống thì đặt vào; ô đó đã có món khác thì để nguyên. Auto không dùng hàng ô.
- Không chạy sim theo yêu cầu chủ dự án 28/12 (việc giao diện).


## 9. Nút Khóa, phím Tab: khóa mục tiêu (chủ dự án chốt 29/12/2026)

Trước đây nút Khóa và phím Tab chọn con quái kế tiếp rồi ra lệnh đánh thường liên tục, kèm nhường auto 4 giây. Chủ dự án chốt ngày 29/12/2026 đổi thành khóa mục tiêu đúng nghĩa. Lõi ở `Assets/Game/Core/Sim/Game.Lock.cs` (`LockTarget`, `Locked`, `LockOn`, `LockOff`, `LockNext`, `AimTarget`), auto ở `Bot.LockHold` (`Bot.cs`) và `Bot.ChienTruong.cs`, vòng dưới chân ở `Assets/Game/Runtime/World/LockRing.cs`; test `KhoaMucTieuTests`.

- **Bấm Khóa hay Tab:** chỉ chọn và nhắm, không đi, không đánh, không nhường auto. Mục tiêu còn sống trong 9 ô được xếp gần tới xa, mỗi lần bấm khóa con kế sau con đang khóa và hết vòng thì quay về con gần nhất; lần bấm đầu khóa con gần nhất. Bấm vào chính con quái trên màn hình vẫn là lệnh đánh như cũ và không đổi khóa.
- **State:** mục tiêu khóa là state công khai của `Game`, không lưu save. Đối thủ phe địch ở chiến trường nằm trong danh sách quái nên cũng khóa được.
- **Chiêu:** chiêu cần mục tiêu tung bằng phím, chuột phải hay nút chiêu mà không chỉ định con nào thì nhắm mục tiêu khóa trước, rồi mới tới con dưới con trỏ, con đang đánh và con gần nhất (`Game.AimTarget`); lệnh vẫn đi qua `Game.Attack(mục tiêu, chiêu)`. Chiêu tự phát, chiêu quanh thân, bẫy và chiêu vùng giữ như cũ. Chiêu theo hướng của Dương Gia bắn về mục tiêu khóa trước con trỏ chuột trên đất [Đ]. Màn cảm ứng giữ nút chiêu để nhắm thì điểm nhắm đầu tiên cũng là mục tiêu khóa.
- **Cài đặt "Tự chọn mục tiêu trong tầm chiêu"** (chủ dự án chốt 02/01/2027; Cài đặt, tab Hiển thị, mục Điều khiển; `App.AutoAim`, lưu ở PlayerPrefs `lk_tu_nham` theo máy, mặc định bật; test `TuNhamTests`). Chỉ áp cho chiêu tung mà không chỉ định con nào; bấm thẳng lên quái (chuột trái, chuột phải lên quái, chạm quái) vẫn đánh con đó như cũ, auto không đổi.
  - Bật: chiêu quay về mục tiêu đang khóa (ở đâu cũng được, ngoài tầm thì chạy tới như cũ), rồi con dưới con trỏ, rồi con đang đánh hay con gần nhất trong tầm chiêu (`Game.AimInRange`), nên không còn chạy theo con ngoài tầm. Không có ai thì tung theo hướng mặt, phái nào cũng vậy (trước đây luật này chỉ có ở Thiếu Lâm; phái khác báo "Không có mục tiêu ở gần", và con gần nhất trong 9 ô dù ngoài tầm vẫn bị nhắm rồi chạy tới). Chiêu theo hướng của Dương Gia giữ điểm nhắm như mục trên.
  - Tắt: mọi chiêu tung theo hướng mặt, không nhắm mục tiêu khóa hay quái trong tầm, không chạy theo ai, tránh Thiếu Lâm quyền cước bị kéo chạy theo mục tiêu. Máy tính bấm chuột phải lên đất thì tung về phía con trỏ [Đ]; màn cảm ứng hay nút chiêu trên HUD thì hết tầm chiêu theo hướng đang quay mặt. Đòn đơn chỉ trúng con ở điểm nhắm hay đứng trước mặt, lệch hướng tối đa 30 độ [Đ], không tự bắt con gần nhất (`Game.CastAt(..., aim: false)`). Kéo nút chiêu để nhắm trên màn cảm ứng cũng theo luật này.
  - Tung về một điểm đi qua `Game.UseAt`: đang dở đòn thì xếp hàng, hết đòn mới tung, nên bấm chiêu liền tay không mất lệnh. Trước đây `CastAt` trả "busy" và bỏ lệnh, vốn đã xảy ra với chiêu theo hướng của Thiếu Lâm, Dương Gia.
- **Auto:** auto đang chạy, mới bật hay chạy lại sau lúc nhường mà có mục tiêu khóa còn sống thì đánh đúng mục tiêu đó trước mọi việc khác của auto, kể cả ở chiến trường, vẫn né vùng địch sắp nổ và uống thuốc như thường [Đ]. Mục tiêu chết, ra xa hay người chơi bỏ khóa thì auto chọn mục tiêu như cũ. Người chơi ảo và đồng đội không đổi.
- **Bỏ khóa:** khi mục tiêu chết, biến mất, đổi map, ra xa người chơi quá 15 ô (`Game.LOCK_FAR`) [Đ], hoặc bấm Khóa khi không còn mục tiêu nào trong tầm. Bỏ khóa chủ động bằng phím Esc khi không còn bảng hay hội thoại nào để đóng, hoặc bấm lại nút Khóa khi trong tầm chỉ còn đúng con đang khóa, cách này dùng được cả trên điện thoại [Đ]. Bấm nút mà bỏ khóa thì hiện dòng "Đã bỏ khóa mục tiêu."
- **Vòng dưới chân:** renderer vẽ bốn cung màu lam ngọc viền tối, xen bốn mũi nhọn chỉ vào tâm, xoay chậm trên mặt đất, dưới là quầng mềm nhịp nhẹ [Đ]. Viền tối giữ vòng nổi trên cỏ sáng, lõi sáng giữ vòng nổi trên nền tối. Vòng nằm ở lớp mặt đất dưới chân quái, ngay dưới vòng đỏ cam của mục tiêu đang đánh, nên không đè hiệu ứng chiêu. Tên trên đầu mục tiêu khóa sáng như mục tiêu đang đánh.
- **Khung mục tiêu ở giữa phía trên:** đang khóa thì khung hiện mục tiêu khóa (dù đang đánh con khác), viền chân dung màu lam ngọc và một dấu khóa nhỏ ở cuối khung; không khóa thì hiện con đang đánh như cũ.
- **Soi ảnh:** DevShot `-lk-hud <tệp> -lk-lock` khóa hình nhân gần nhất, tung chiêu ô chuột trái rồi chụp; cảnh "khoa" của `-lk-layout` dùng `Game.LockOn`.
- Không chạy sim theo yêu cầu chủ dự án 28/12 (việc giao diện, auto chỉ đổi khi người chơi khóa mục tiêu).


## 10. Ô vật phẩm, trang bị trong bộ chiêu (chủ dự án chốt 29/12/2026)

Chủ dự án giao khoảng 19:40 ngày 29/12/2026 kèm ảnh bảng Bộ chiêu trên điện thoại: "bổ sung các ô xếp nhanh trên mobile: có thể để các vật phẩm trang bị khác thoải mái. click vào là dùng, toggle tháo / mặc (ví dụ đang mặc đồ A. click vào Đồ B tại ô này thì tự chuyển sang đồ B, Nếu click vào đồ A thì là tháo ra/mặc vào)." Chủ dự án chọn dùng chung 8 ô của mỗi bộ chiêu 1 tới 4, mỗi ô đặt được chiêu hoặc vật phẩm, trang bị. Lõi ở `Assets/Game/Core/Sim/Game.OBoChieu.cs` (ô bộ chiêu) và `Game.OVatPham.cs` (dùng món, mặc và tháo, thú cưỡi), khóa ở `Assets/Game/Core/Data/OVatPham.cs`; giao diện ở `BarPanel.cs`, `HudLayout.cs` (cụm chiêu cảm ứng), `HudItemBar.cs`, `ObUi.cs` (ô món dùng chung); test `OBoChieuTests`.

- **Ô giữ gì:** mỗi ô của bộ chiêu giữ một chiêu như cũ, hoặc một vật phẩm dùng được (thuốc nhanh, bình thuốc theo dòng và cấp, món có nút Dùng ở Túi đồ, túi mở ra món, đúng danh sách gán được của mục 8), hoặc một trang bị (vũ khí, mão, áo, hạ y, giày, trang sức, ngoại trang, Kim Xà và mọi món nằm ở ô trang bị), hoặc một thú cưỡi đã có. Trong một bộ mỗi món chỉ ở một ô, đặt sang ô khác là chuyển chỗ, đặt vào ô đang có chiêu hay món khác là thay. Bộ khác xếp riêng.
- **Bảng Bộ chiêu:** bên trái có ba tab "Chiêu đã học", "Vật phẩm" và "Trang bị". Tab Vật phẩm liệt kê hai ô thuốc nhanh, các bình đang có và món dùng được đang có; tab Trang bị liệt kê món đang mặc, món trong hành trang rồi thú cưỡi đã có. Cách đặt giống chiêu: chạm một ô bên phải để chọn, chạm món bên trái để đặt; chưa chọn ô thì món vào ô trống đầu tiên. Chạm lại ô đang chọn là bỏ món khỏi ô. Món đã đặt hiện số ô ở góc dưới trái.
- **Trên cụm chiêu (cảm ứng):** ô món vẽ bằng ô của Túi đồ đặt trong vòng viền vàng, có tranh, số đang có (vật phẩm) và chấm xanh ở góc trên phải kèm viền màu nhấn khi trang bị đang mặc hay ngựa đang cưỡi. Chạm ô vật phẩm là dùng một món qua đúng lệnh của hàng ô vật phẩm; ô thuốc nhanh lúc đang đầy thì im lặng như nút thuốc cũ.
- **Mặc, tháo:** chạm ô trang bị mà món đang nằm trong hành trang thì mặc vào qua `Game.Equip`, món đang ở ô trang bị tương ứng về hành trang; đang mặc A, chạm ô B thì chuyển sang B. Chạm ô của món đang mặc thì tháo ra qua `Game.Unequip`, chạm lại thì mặc vào lại. Mặc không được thì báo một dòng lý do của `Chars.EquipWhy` (cấp, giới tính, hệ phái, loại vũ khí); hành trang đầy thì không tháo được và báo. Mặc, tháo được thì báo "Đã mặc {món}." hay "Đã tháo {món}.".
- **Trang sức hai ô [Đ]:** mặc theo đúng luật của Túi đồ (`Items.EquipSlot`), tức vào ô trống trước, đầy cả hai thì thay món yếu hơn. Văn Sức Giới Chỉ cũng theo luật hai ô của nó.
- **Thú cưỡi [Đ]:** ô giữ id ngựa. Chạm ô của con đang ở ô thú cưỡi thì lên hay xuống ngựa (`Game.ToggleRide`), chạm con khác thì đổi sang con đó (`Game.UseMount`, đang cưỡi thì cưỡi luôn con mới). Chấm xanh nghĩa là đang cưỡi con đó.
- **Món mất:** ô nhận diện trang bị theo id món (`Item.Id`). Món bán, phân giải hay mất thì ô mờ, ghi "Đã mất", vẫn giữ gán và gỡ được như ô thường; chạm thì báo món không còn. Vật phẩm hết thì ô mờ, số 0, mua lại là dùng tiếp.
- **Đổi nhánh, bái sư:** bộ chiêu dựng lại theo nhánh mới nhưng các ô vật phẩm, trang bị giữ nguyên chỗ [Đ]. Học chiêu mới tự xếp vào ô trống, không đè ô đang giữ món.
- **Bản máy tính [Đ]:** cụm 8 ô của bộ chiêu chỉ hiện trên màn cảm ứng (máy tính dùng hai ô chuột và phím Q, W, E), nên trên máy tính luật mặc, tháo áp vào hàng ô vật phẩm 1 tới 8 của mục 8. Kéo trang bị từ hành trang thả vào hàng ô, hoặc bấm "Gán phím tắt" dưới thẻ so sánh của món, rồi bấm ô hay phím số là mặc hoặc tháo theo cùng luật. Bảng Bộ chiêu trên máy tính cũng có ba tab và dùng chung dữ liệu.
- **Save:** bản 33. Ô bộ chiêu lưu "o:" nối khóa ô (`o:pot:hp:0`, `o:tb:<id món>`, `o:ngua:<id>`), id chiêu giữ như cũ; hàng ô vật phẩm lưu thêm `tb:<id món>` và `ngua:<id>`. Bản 32 lên 33 giữ nguyên bộ chiêu cũ, chỉ dọn phần tử dị dạng; mỗi lần nạp, ô vật phẩm giữ khóa lạ hay trùng trong bộ thì thành ô trống. Tăng số bản để bản cũ của game không đọc nhầm ô vật phẩm thành ô trống rồi xếp chiêu đè lên.
- **Auto:** không bấm các ô này; bot vẫn dùng chiêu và thuốc theo luật riêng.
- Không chạy sim theo yêu cầu chủ dự án 28/12 (việc giao diện).
