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

## 7. Chưa chốt

- Tên và lời dẫn cho icon kinh nghiệm, rương Phúc Lợi: đây là icon hệ thống, không phải món đồ, nên không đặt tên hài (giữ "Kinh nghiệm", "Phúc Lợi"). Nếu sau này thành vật phẩm thật thì bổ sung.
- Các phúc lợi sau (tab "Sắp mở"): chưa thiết kế.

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
