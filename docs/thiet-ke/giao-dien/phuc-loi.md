# Thiết kế giao diện: Phúc Lợi

Chủ dự án giao ngày 19/12/2026, duyệt hướng hình cùng ngày. Bản agent code tự dựng trước đó (bảng "Phúc Lợi" bốn thẻ phẳng, chưa lên `main`) bị chê xấu; file này thay thế phần hình của bản đó. Đọc cùng [README.md](README.md) (token, component, khung 9-slice tô màu) và [../kinh-te.md](../kinh-te.md) (linh thạch khóa và thường).

**Phạm vi:** chỉ hình và cách bày. Số thưởng (kinh nghiệm, linh thạch khóa, linh thạch) không thuộc file này: chủ dự án và agent code quyết, để ở dữ liệu. Số trong mockup là số giữ chỗ lấy từ bản đang chạy.

Mockup: `Art/_Example/phuc-loi/mockup/phuc-loi.html` (mở bằng trình duyệt, tranh nhúng sẵn), ảnh chụp `mockup/phuc-loi.png`. Tranh ở `Art/_Example/phuc-loi/tranh/` và `ui/`, ảnh lưới gốc ở `goc/`.

## 1. Bố cục

Bám bảng Phúc Lợi của VLTK2 bản điện thoại, thêm chất Cyber · Tiên Hiệp:

```
┌ Phúc Lợi ─────────────────────────────────────────────── ✕ ┐
│ [Quà Online •] │ Hôm nay đã online: 33:05      Qua 0 giờ tính lại │
│ [🔒 Sắp mở   ] │ ◇━━━(10)━━━━━━━(30)━━━━━(45)━━━━━(60)            │
│ [🔒 Sắp mở   ] │ ┌lụa┐──────┐┌lụa┐──────┐┌lụa┐──────┐┌lụa┐──────┐  │
│                │ │Sơ │mô tả ││Trung│    ││Cao │     ││Siêu│     │  │
│                │ │Cấp│      ││Cấp │     ││Cấp │     ││Cấp │     │  │
│                │ │  [ô][ô][ô]  │ ...                              │
│                │ │  [ nút  ]   │                                  │
└───────────────────────────────────────────────────────────────────┘
```

- **Khung bảng:** khung `.panel.v1` chung (góc vát, góc ngoặc vàng có chấm sáng ở bốn góc, mạch kẻ mờ). Tiêu đề giữa, chữ Phudu, hai vạch vàng và hai hạt thoi hai bên. Nút đóng là ô thoi.
- **Cột tab trái** (rộng khoảng 1/6): mỗi phúc lợi một tab. Tab đang chọn: nền vàng mờ, viền `--gold2`, vạch sáng bên trái, chữ sáng. Có quà chờ nhận thì chấm đỏ ở góc tab. Tab chưa có hiện ổ khóa và "Sắp mở" chữ `--tx4`, không bấm được. Thêm phúc lợi mới chỉ thêm tab và nội dung bên phải, không đổi khung.
- **Dòng thông tin:** "Hôm nay đã online: mm:ss" (số chữ Phudu, trắng, số đều cột), bên phải dòng nhắc nhỏ "Ở trong game đủ giờ thì nhận quà. Qua 0 giờ tính lại từ đầu." Khi có từ hai mốc chờ nhận trở lên thì hiện nút nhỏ "Nhận hết" cạnh dòng giờ (nếu agent code có lệnh nhận nhiều mốc; không có thì bỏ).
- **Dải mốc:** thanh ngang mảnh, phần đã chạy tô vàng có quầng, đầu thanh là hạt thoi sáng. Vị trí huy hiệu theo tỉ lệ phút trên mốc cuối (10/60, 30/60…), mốc cuối ở mép phải. Huy hiệu tròn (`moc_huy_hieu`) có số phút to, chữ "phút" nhỏ bên dưới.
- **Bốn thẻ** chia đều bề ngang. Mỗi thẻ: dải lụa dọc ở góc trên trái ghi cấp (hai chữ xếp hai dòng: "Sơ / Cấp"), mô tả "Online đủ **N phút** sẽ nhận quà" bên phải dải lụa, hàng ô quà ở giữa thẻ (căn giữa, ô 62 đơn vị), tên loại dưới ô chữ nhỏ, nút ở đáy thẻ. Nền thẻ tối, chân thẻ ngả màu cấp (khoảng 25%), viền màu cấp nhạt, vạch sáng màu cấp ở mép trên, góc ngoặc màu cấp ở góc dưới phải.

### Màu cấp

| Cấp | Dải lụa, viền, chân thẻ |
|---|---|
| Sơ Cấp | lục `#53e08c` (= `--q1`) |
| Trung Cấp | lam `#4fb2ff` (= `--q2`) |
| Cao Cấp | tím `#bc72ff` (= `--q3`) |
| Siêu Cấp | cam đỏ `#ff7a45` |

Màu cấp cố định, không đổi theo phái (như màu phẩm chất). Màu nhấn của khung, tab, tiêu đề theo token phái như mọi bảng.

## 2. Trạng thái

| Trạng thái | Huy hiệu | Thẻ | Nút |
|---|---|---|---|
| Chưa tới, mốc kế tiếp | Xám tối, vòng sáng lam đập chậm (1,6 s) | Bình thường | Nút vàng phủ xám, chữ "Còn mm:ss" (đếm lùi theo giờ online) |
| Chưa tới, mốc sau nữa | Xám tối | Bình thường | Như trên |
| Đủ giờ, chưa nhận | Sáng, quầng vàng đập (1,2 s) | Bình thường | Nút vàng sáng "Nhận thưởng", quầng vàng đập; chấm đỏ trên tab và icon HUD |
| Đã nhận | Sáng (đã qua) | Mọi thứ trừ ấn tối đi, nhạt màu | Thay nút bằng ô tối "✓ Đã nhận lúc hh:mm"; ấn son "Đã Nhận" nghiêng −14° đè lên hàng ô quà |

Bấm "Nhận thưởng": nút tắt ngay (tránh bấm hai lần), ấn son đóng xuống (phóng từ 1,6 về 1 trong 0,15 s, kèm rung nhẹ thẻ), các ô quà bay số "+…" lên (dùng chữ nổi chung). Nhật ký ghi một dòng như hiện tại. Bảng đếm giờ mỗi giây, không cần dựng lại cả bảng.

## 3. Ô quà

Ô vuông nền tối, viền theo loại quà, số lượng góc dưới phải chữ Phudu viền đen:

| Loại | Tranh | Viền ô |
|---|---|---|
| Kinh nghiệm | `kinh_nghiem` (bình ngọc lục, khói linh khí) | lục `#2f6a49` |
| Linh thạch khóa | `linh_thach_khoa` (**xanh trắng**, đai đồng và ổ khóa) | lam xám `#4f7c9c` |
| Linh thạch (không khóa) | `linh_thach` (**đỏ**) | đỏ `#9c3f36`, quầng đỏ mờ bên trong |

Số lớn rút gọn kiểu "18.000" (dấu chấm hàng nghìn); quá 6 chữ số thì dùng "1,2 tr". Chạm ô hiện thẻ nổi nhỏ: tên loại, số chính xác. Sau này thêm loại quà khác (dược phẩm, bùa) thì ô dùng tranh và viền phẩm chất của món đó.

**Đổi màu linh thạch (chủ dự án chốt 19/12/2026): khóa là xanh trắng, thường là đỏ.** Tranh `linh_thach.png` cũ (xanh lam) và `linh_thach_khoa.png` cũ (xanh có đai khóa) được vẽ lại; hai tệp mới thay luôn tranh icon tiền ở cửa hàng, số dư, túi đồ (`ItemArt.LinhThach`, `LinhThachKhoa`), để mọi chỗ trong game cùng một quy ước màu.

## 4. Icon HUD

`phuc_loi`: rương sơn son thếp vàng mở nắp, linh thạch tràn ra. Đặt trong hàng icon tính năng trên HUD, chữ "Phúc Lợi". Có mốc chờ nhận thì chấm đỏ góc trên phải icon.

## 5. Tranh và quy cách

| Tệp | Nội dung | Quy cách |
|---|---|---|
| `tranh/linh_thach.png`, `_s.png` | Linh thạch đỏ | 512 và 128 px, nền trong suốt, như tranh vật phẩm |
| `tranh/linh_thach_khoa.png`, `_s.png` | Linh thạch khóa xanh trắng | như trên |
| `tranh/kinh_nghiem.png`, `_s.png` | Icon kinh nghiệm | như trên |
| `tranh/phuc_loi.png`, `_s.png` | Icon HUD rương Phúc Lợi | như trên; HUD dùng bản 128 |
| `ui/moc_huy_hieu.png` | Huy hiệu mốc, lòng tròn trống để in số | 566 × 515, vẽ nguyên hình, không 9-slice; trạng thái xám bằng tint xám tối (`#5a5a5a`) |
| `ui/dai_lua.png` | Dải lụa dọc, **thang xám** | 215 × 544; tô màu cấp bằng `-unity-background-image-tint-color`; 9-slice dọc: giữ khoảng 70 px trên (cuộn lụa) và 90 px dưới (đuôi én), giãn phần giữa |
| `ui/nut_vang.png` | Nút vàng vát góc | 593 × 231; 9-slice ngang: giữ khoảng 80 px trái phải (mây cuộn), giãn giữa; trạng thái chờ: tint `#3a3a3a` cộng chữ sáng |
| `ui/an_son.png` | Ấn son tròn, lòng trống | 304 × 304; chữ "Đã Nhận" in đè bằng Phudu đỏ son `#d7261b`, hai dòng |

Khung bảng, khung thẻ, góc ngoặc và vạch sáng dùng khung 9-slice chung của D0 ([README.md](README.md) mục 4); chưa có tranh khung thì dựng tạm bằng viền USS như các bảng hiện có. USS không có gradient: chân thẻ ngả màu cấp dùng một ảnh dải mờ trắng 9-slice tô màu cấp với độ mờ khoảng 0,25 (hoặc bỏ, giữ viền màu cấp).

Vẽ bằng Figma AI (GPT Flare), 2 ảnh lưới 2×2 (`goc/luoi-1.png` bốn tranh vật phẩm, `goc/luoi-2.png` bốn mảnh giao diện), khoảng 18 credit. Cắt: `luoi-1` bằng `Art/_Example/vat-pham-linh-thach/cong-cu/cat-luoi.py`, `luoi-2` cắt theo vùng liền (mảnh tràn qua ô lưới).

## 6. Điện thoại

Bảng dạng tờ gọn (`GamePanel.Dense`, như bảng Nhân vật): cửa sổ khoảng 640 × 372 đơn vị tờ ở màn ngang, cùng bố cục, chữ 10 tới 13, ô quà 46, huy hiệu 64, nút cao 36. Cột tab co còn khoảng 96. Màn dọc: cột tab thành hàng tab ngang ở trên, bốn thẻ xếp lưới 2 × 2, dải mốc giữ ngang.

## 6b. Tab Năng động (24/12/2026)

Chủ dự án duyệt bố cục ngày 24/12/2026. Mục này thay khung tạm trong `WelfarePanel.NangDong.cs`. Luật, việc, mốc và số thưởng ở `../phuc-loi.md` mục 3 và `Core/Data/NangDong.cs`, không thuộc mục này. Phần không nhắc tới thì làm như Quà Online (mục 1 tới 6): khung, cột tab, huy hiệu, dải lụa, nút, ấn son, nhịp đập, hoạt cảnh đóng ấn.

Mockup bấm được: `Art/_Example/phuc-loi/mockup/nang-dong.html`. Ảnh: `nang-dong.png` (mọi cỡ màn), `nang-dong-ngay.png`, `nang-dong-tuan.png` (khung 1600 × 900), `nang-dong-tranh.png` (soi tranh ở 36 và 72 px).

### Hai rương: tên, lời dẫn, tranh

| Id | Tên | Lời dẫn | Tranh |
|---|---|---|---|
| `ruong_the_gioi` | Rương Nhà Người Ta | Bí kíp bên trong lúc nào cũng của phái khác. Đồ nhà người ta bao giờ cũng xịn hơn, nên mang bán. | Rương nắp vòm thấp và rộng, sơn chàm, buộc dây cam, vá vải năm màu, cắm năm cờ môn phái |
| `ruong_ngu_cac` | Hộp Mù Ngự Các | Không ra thuốc ngủ thì cũng ra hạt giống. Siêng cả tuần chỉ để được Ngự Các cho phép lười. | Hộp quà bát giác cao và hẹp, ngọc trắng viền vàng, nơ đỏ, hồ lô vàng, mầm cây mọc trên miệng, một viên thuốc trắng |

Hai rương khác nhau cả dáng (thấp rộng, cao hẹp) lẫn màu (chàm, trắng vàng xanh lá), và khác Rương Đẻ Ngăn (gỗ nâu), icon Phúc Lợi (đỏ). Nhãn loại giữ "Rương".

**Chủ dự án chốt ngày 24/12/2026.** `ruong_the_gioi` giữ tên và lời dẫn đề xuất. `ruong_ngu_cac` đổi tên thành Hộp Mù Ngự Các (theo ý "blind box" của chủ dự án, thay cho tên đề xuất Rương Dưỡng Lười) và giữ lời dẫn đề xuất.

### Đầu khung

Hai nút Ngày, Tuần liền nhau trong một viền vàng, nút đang chọn nền vàng chữ nâu sẫm, chấm đỏ riêng từng nút khi tab con đó có mốc chờ nhận. Tiếp theo là "Hôm nay **85** điểm" hoặc "Tuần này **560** điểm" (số lớn, trắng). Lời nhắc bên phải: "Làm mới lúc 0 giờ. Quà chưa nhận sẽ mất." và "Cộng dồn điểm mỗi ngày. Làm mới 0 giờ thứ Hai."; màn dọc bỏ lời nhắc.

### Dải mốc

- **Các mốc cách đều**, không theo tỉ lệ điểm như Quà Online: theo tỉ lệ thì huy hiệu 20 và 40, 100 và 200 đè lên nhau. Với `n` mốc, tâm huy hiệu thứ `i` (từ 0) ở `(i + 0,5) / n` bề ngang.
- Phần vàng nội suy trong từng đoạn: từ mốc trước (hoặc mép trái với 0 điểm) tới mốc sau, theo điểm giữa hai mốc. Đủ mốc cuối thì vàng hết thanh.
- Huy hiệu ghi số điểm và chữ "điểm". Chưa tới: xám. Mốc kế tiếp: quầng lam. Chờ nhận: quầng vàng đập. Đã nhận: sáng, thêm dấu tích xanh nhỏ ở góc dưới phải.

### Tab Ngày

- **Khay quà** ngay dưới dải mốc, chỉ hiện quà của **mốc đang chọn**. Chạm huy hiệu để đổi mốc; mũi nhọn ở mép trên khay chỉ vào huy hiệu đó. Lúc mở bảng tự chọn mốc chờ nhận đầu tiên, không có thì mốc kế tiếp, hết thì mốc cuối. Nhận xong giữ nguyên mốc để thấy ấn son.
- Khay gồm dải lụa màu cấp ghi "Mốc / 70", hàng ô quà căn giữa, nút bên phải. Màu cấp theo thứ tự năm mốc: `#53e08c`, `#4fb2ff`, `#bc72ff`, `#ff7a45`, `#ffc94d`.
- **Việc hôm nay** có dòng phụ "Xong 6/15 việc". Mỗi việc là một thanh: tên, tiến độ `3/5`, ô điểm vàng `+15`, vạch tiến độ 3 px ở đáy (lam). Xong thì nền và viền xanh lục, dấu tích thay số, vạch đầy màu lục. Việc chưa làm được mờ 50% kèm lý do trong ngoặc: "(cần vào phái)", "(chưa mở Tiểu Thế Giới)". Giữ nguyên thứ tự việc, không đẩy việc xong xuống cuối.
- Máy tính ba cột năm hàng, thấy đủ 15 việc không cuộn.

### Tab Tuần

Không có danh sách việc nên hiện đủ sáu thẻ, mỗi thẻ thẳng dưới huy hiệu của nó, mũi nhọn chỉ lên. Thẻ không có dải lụa vì số điểm đã ở huy hiệu. Ô quà xếp hai cột, **rương đứng đầu**, nút ở đáy. Màu cấp sáu mốc: `#b9b5cf` rồi năm màu của tab Ngày. Thẻ chờ nhận viền vàng.

### Ô quà

Thứ tự: rương, kinh nghiệm, LT khóa, linh thạch, nguyên khí, danh vọng, sư môn, điểm luyện. Loại nào bằng 0 thì bỏ ô. Chạm ô hiện tên đầy đủ và số chính xác; ô rương hiện thẻ món hàng.

| Loại | Tranh | Viền ô | Chữ dưới ô |
|---|---|---|---|
| Hai rương | `ruong_the_gioi`, `ruong_ngu_cac` | vàng `#c9953a`, dày 2, quầng vàng mờ | tên rương, chữ vàng nhạt, tối đa hai dòng |
| Kinh nghiệm, LT khóa, linh thạch | như mục 3 | như mục 3 | như mục 3 |
| Nguyên khí | `nguyen_khi` (mới) | `#3d8f8a` | Nguyên khí |
| Danh vọng | `danh_vong` (đã có) | `#8a7a3c` | Danh vọng |
| Điểm sư môn | `su_mon` (đã có) | `#6f6a8f` | Sư môn |
| Điểm luyện | `diem_luyen` (mới) | `#7a4fa8` | Điểm luyện |

Chưa mở Tiểu Thế Giới thì ô nguyên khí xám, mờ, chữ "Chưa mở" thay số. Icon `nguyen_khi` vẽ lại cùng mẫu ba đồng xanh ngọc của `tien_nguyen_khi`, vì bản đó chỉ khoảng 200 px và nằm trong gói tranh đảo tải riêng.

### Nút

"Nhận thưởng" (vàng, đập), "Còn 15 điểm" (xám tối), "✓ Đã nhận" (ô tối, dấu tích vẽ bằng code). Đã nhận thì ô quà tối và nhạt đi, ấn son đè lên giữa.

### Số đo

| | Máy tính (px ở 1600 × 900) | Điện thoại ngang (đơn vị tờ) | Điện thoại dọc (đơn vị tờ) |
|---|---|---|---|
| Cửa sổ | 1180 × 654 | 800 × 430 | 470 × 812 |
| Huy hiệu | 84 | 68 | 62 |
| Ô quà | 60 | 46 | 46 |
| Khay quà | cao 104 trở lên | cao 78 trở lên | nút xuống dòng, rộng hết khay |
| Việc | 3 cột, hàng 36 | 2 cột, hàng 31, cuộn | 1 cột, hàng 32, cuộn |
| Thẻ tuần | 6 cột, có chữ dưới ô | 6 cột, bỏ chữ dưới ô | 6 hàng ngang, bỏ chữ dưới ô |

Ở màn dọc, tab Tuần bỏ dải mốc ngang: huy hiệu nằm đầu mỗi hàng, nối nhau bằng vạch dọc (vàng tới mốc đã đạt), ô quà bốn cột, nút bên phải. Khi danh sách việc phải cuộn thì chỉ danh sách cuộn; đầu khung, dải mốc, khay quà đứng yên.

### Tranh

Một ảnh lưới GPT Flare (`goc/luoi-3.png`), khoảng 9 credit, cắt ra 512 px và `_s` 128 px. Hai rương ở `Art/_Example/items/`, `diem_luyen` và `nguyen_khi` ở `Art/_Example/phuc-loi/tranh/`; cả bốn đã chép vào `Assets/Game/Art/Items/Pack/` (chưa có `.meta`, Unity tự sinh khi mở dự án).

### Khi code (24/12/2026)

Agent code dựng theo mục này trong `Runtime/UI/Panels/WelfarePanel.NangDong.cs`. Huy hiệu, nút vàng, ấn son, ô quà và dải lụa dùng chung hàm với Quà Online (`Medal`, `GoldButton`, `SealOf`, `MakeCell`, `RibbonBg` trong `WelfarePanel.cs`), hình Quà Online giữ nguyên. Những chỗ phải lệch hoặc phải chọn cách làm:

- **Số đo máy tính tính bằng đơn vị giao diện**, bằng px của mockup khi Cỡ giao diện là 1. Máy tính mặc định Cỡ giao diện 0,8 (chủ dự án chốt 23/12/2026), nên trên màn 1600 × 900 cửa sổ hiện khoảng 944 × 523 px, cùng tỉ lệ với Quà Online.
- **Cửa sổ đổi cỡ khi chuyển tab.** Tab Năng động rộng 1180 đơn vị, cao 654 trên máy tính và cao 812 ở màn dọc, còn Quà Online giữ cỡ cũ. Cột tab bên trái giữ cỡ của Quà Online để không nhảy khi đổi tab.
- **Không có gradient.** Nền khay quà, thẻ tuần và hàng màn dọc dùng màu đặc pha màu cấp (khoảng 8 đến 10%) cùng viền màu cấp. Nút Ngày, Tuần đang chọn tô vàng đặc `#d9a447`. Quầng ô rương là tranh quầng mờ tô vàng, như quầng đỏ của ô linh thạch.
- **Chữ nhỏ nhất 12 đơn vị**, theo luật chữ của Quà Online (mockup có chỗ 11 và 11,5). Riêng chữ "Chưa mở" trên ô nguyên khí là 11 để vừa ô 46.
- **Tên việc Linh Điền.** Dữ liệu ghi "Thu hoạch Linh Điền (Tiểu Thế Giới)". Khi chưa mở đảo, bảng bỏ phần trong ngoặc rồi gắn lý do, thành "Thu hoạch Linh Điền (chưa mở Tiểu Thế Giới)". Khi đã mở đảo thì tên giữ như dữ liệu.
- **Thẻ nổi khi chạm ô quà** dựng ngay trong bảng vì chưa có thành phần chung. Ô thường hiện tên và số chính xác, ô rương hiện thẻ món hàng chung (`GearUi.GoodsCard`). Chạm chỗ khác thì thẻ đóng.
- **Bản web** hạ tranh hai rương xuống 128 px như các món không bày ở cửa hàng, còn `nguyen_khi`, `diem_luyen` cũng 128 px vì chỉ hiện trong ô quà (`BuildWeb.WebTextures.MaxFor`).

## 6c. Tab Tiêu Linh Thạch (29/12/2026)

Luật và số ở `docs/thiet-ke/phuc-loi.md` mục 3b. Tab thế chỗ ô "Sắp mở" cũ, dựng theo khuôn Năng động, không có tranh mới.

- Cửa sổ cùng cỡ tab Năng động. Hai nút **Mỗi ngày**, **Tháng** trong viền vàng, chấm đỏ riêng từng nút; "Hôm nay đã tiêu / Tháng này đã tiêu" kèm số lớn và icon linh thạch đỏ; dấu hỏi tròn mở thẻ nổi giải thích cái gì được tính; đồng hồ "Làm mới sau 05:12:40" (tab Tháng từ một ngày trở lên là "3 ngày 05:12"); nút **Ngự Các** (ấn `ngu_cac` qua `UiIcons.Dress`) mở quầy linh thạch thường. Màn dọc thì đồng hồ và nút xuống hàng thứ hai.
- Dải mốc cách đều, phần vàng nội suy theo số đã tiêu; huy hiệu ghi "500", "1.000", mốc từ 10.000 ghi "1 vạn", "2 vạn", "5 vạn", icon linh thạch đỏ thay chữ đơn vị. Dưới dải là dòng "Còn 380 linh thạch tới mốc 1.000" hay "Đã đạt mọi mốc".
- Tab Mỗi ngày: sáu thẻ dưới sáu huy hiệu như tab Tuần; màn dọc sáu hàng có huy hiệu đầu hàng và vạch dọc vàng.
- Tab Tháng: chạm huy hiệu đổi mốc, khay quà của mốc đang chọn (dải lụa "Mốc / 2 vạn"), kệ thú hai nhóm bên dưới (máy tính có tên dưới ô), chạm thú hiện thẻ thú (`MountUi.Card`) có nút "Chọn con này". Mốc thú đủ tiền mà chưa chọn thì nút ghi "Chọn thú trước" và tối; bấm nhận thì hỏi lại "Nhận Hoa sen? Chọn rồi không đổi được.". Màn dọc thu huy hiệu xuống 50 cho vừa tám mốc một hàng.
- Ô quà: ô thú cưỡi đứng đầu (chưa chọn thì dấu hỏi, đủ nhóm thì 1.000 Mảnh Thú Cưỡi), rồi món quý, kinh nghiệm, linh thạch khóa; viền theo phẩm chất món; ô món khóa có ổ khóa nhỏ vẽ bằng code ở góc trên trái.
- Màu cấp: sáu mốc ngày dùng màu tab Tuần; tám mốc tháng thêm hồng đào `#ff6fb5` và đỏ son `#ff4d4d` cho hai mốc thú.

## 7. Chưa chốt

- Tên và lời dẫn cho icon kinh nghiệm, rương Phúc Lợi: đây là icon hệ thống, không phải món đồ, nên không đặt tên hài (giữ "Kinh nghiệm", "Phúc Lợi"). Nếu sau này thành vật phẩm thật thì bổ sung.
- Các phúc lợi sau: chưa thiết kế. Ô "Sắp mở" của cột tab đã nhường cho Tiêu Linh Thạch (29/12/2026).
- Tab Tiêu Linh Thạch (29/12/2026) chưa có tranh riêng: lời dẫn "Ngự Các ghi sổ từng viên. Tiêu càng nhiều, Các chủ càng thấy áy náy mà biếu lại." là câu tạm của agent thiết kế; kệ thú cưỡi dùng icon thú gốc, ô "Chọn thú" dùng dấu hỏi chữ thay tranh; chưa có nút "Nhận hết" cho tab này. Chờ agent thiết kế xem lại và soi trên DevShot (chưa chụp theo yêu cầu chủ dự án 29/12/2026).

### Bản Unity đã dựng (19/12/2026) còn làm gần đúng những chỗ sau

- Khung bảng, khung thẻ, tab và nút đóng vẫn là viền USS như các bảng khác, vì chưa có tranh khung 9-slice chung. Góc vát, góc ngoặc vàng có chấm sáng, mạch kẻ mờ và hai hạt thoi cạnh tiêu đề chưa có.
- Chân thẻ chưa ngả màu cấp vì chưa có ảnh dải mờ. Thẻ giữ viền màu cấp, vạch sáng ở mép trên và góc ngoặc ở góc dưới phải.
- Trạng thái xám của huy hiệu và nút là tô màu nhân (`#5a5a5a`, `#3a3a3a`) nên còn ngả vàng nhẹ, không xám hẳn như bộ lọc trong mockup.
- Quầng đập của huy hiệu và nút là một ảnh quầng tròn mờ đổi độ mờ và phóng nhẹ, cập nhật 16 lần mỗi giây. Thẻ đã nhận tối đi bằng độ mờ, không giảm bão hòa màu được.
- Dải lụa tô màu bằng phép nhân màu lên tranh thang xám. Tranh 9-slice cắt bằng code theo cỡ texture đang có.
- Chưa làm: rung nhẹ thẻ và số "+…" bay lên khi nhận, thẻ nổi khi chạm ô quà, hai hạt thoi ở hai đầu dải mốc.
- Font không có ký tự "✓" nên dấu tích trong ô "Đã nhận lúc hh:mm" là hình vẽ bằng code. Ổ khóa ở tab "Sắp mở" cũng là hình vẽ bằng code.
- Số đo trên điện thoại: cửa sổ 800 × 430 đơn vị tờ, tức 640 × 344 px CSS vì một đơn vị tờ nay là 0,8 px. Ô quà 46, huy hiệu 72, nút cao 38, cột tab 108, chữ từ 12 tới 21 đơn vị, tức nhỏ nhất khoảng 9,6 px CSS. Số trong mục 6 cần đọc lại theo tỉ lệ này.
- Giờ trong "Đã nhận lúc hh:mm" là giờ GMT+7 của đồng hồ nhân vật, không phải múi giờ của máy.
