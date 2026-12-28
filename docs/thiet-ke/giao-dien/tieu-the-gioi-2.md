# Tiểu Thế Giới bản 2: map kéo, màn khu, màn tính năng

Thay phần nhìn của [tieu-the-gioi.md](tieu-the-gioi.md) và phần tranh, bố cục của [linh-thu.md](linh-thu.md). Hai tài liệu cũ vẫn đúng ở phần tên, lời dẫn, luật hiển thị; chỗ nào khác nhau thì theo tài liệu này. Luật và số ở [../tieu-the-gioi.md](../tieu-the-gioi.md), tài liệu này không đổi.

**Trạng thái (28/12/2026):** chủ dự án đã duyệt style, cấu trúc và nhịp thoại. Tranh, bố trí, thoại, biển quảng cáo đã đủ trong `Assets/Game/Art/TieuTheGioi/Pack2/`. Chưa thử trong Unity: chưa đo dung lượng gói sau nén, RAM, FPS.

## 1. Quyết định của chủ dự án

| Việc | Chốt |
|---|---|
| Style | Nông trại hoạt hình: viền nâu đậm, màu phẳng, ban ngày, cư dân chibi |
| Map | Rộng 174 × 174 ô, kéo qua lại và zoom được |
| Nhân vật chính | Không chạy trong đảo nữa, không cần 3D ở tính năng này |
| Khu | Bấm khu hoặc nhãn thì chuyển sang màn riêng của khu, vừa khung. Không phóng camera. Mỗi khu một màn để không nạp thừa |
| Nhãn khu | Có nút bật, tắt |
| Tính năng, nâng cấp | Mỗi thứ một màn riêng (thay quy tắc "mọi bảng nằm bên phải đảo") |
| Nâng cấp | Từng tòa có cấp, 3 dáng. Luật và số chưa có, đề bài ở `style-moi/de-bai-nang-cap-toa.md` |
| Ruộng | 60 ô rời, mở dần |
| Quy hoạch | Như thật: khu dân cư, luyện công, bệnh xá, văn phòng, quán ăn, trường học, khu trẻ trâu, biển quảng cáo |
| Thoại | Hàng trăm đoạn hài, slice of life, cho cả người, thú, cây; các vai nối lời nhau; nhanh 1,25 lần bản đầu |
| Đứng | Nhân vật đứng đúng mặt sàn, có bóng, đúng cỡ, không đè lan can, kệ |

Mẫu ở `Art/_Example/tieu-the-gioi/style-moi/` (dưới đây gọi là `style-moi/`). Màn chuẩn 2682 × 1320, bằng 1710 × 842 đơn vị UI. Số trong mẫu chỉ để minh họa. Ô vuông ghi "JX2" là chỗ của icon JX2 (`ItemArt.Of`), icon đó không đưa vào git.

## 2. Ba tầng

Mỗi lúc chỉ một tầng nằm trong bộ nhớ.

1. **Map** (`mockup/map-co-1..3.jpg`): nền là ảnh dựng sẵn, chỉ có tòa, Lõi và ô ruộng là vật rời vì chúng đổi theo cấp. Không có người, thú, thoại.
2. **Màn khu** (`man-khu/khu/*.jpg`): 17 khu. Người, thú, thoại, mưa chỉ chạy ở đây.
3. **Màn tính năng** (`mockup/1..11`): mở bằng nút vàng góc phải dưới của màn khu. 9 khu có nút.

Chuyển tầng: mây che kín, giải phóng cảnh cũ, nạp cảnh mới, mây tản. Quay về: màn tính năng về khu, khu về map, map ra game.

Thao tác trên map:

- Kéo, zoom từ 1 tới 2,4 lần. Ở mức 1 cảnh phủ kín màn, không hở mép.
- Kéo quá 8 đơn vị thì không tính là bấm.
- Nút "Tên khu" (`nut_ten_khu`) góc phải dưới bật, tắt nhãn và vùng màu, nhớ lựa chọn. Tắt nhãn vẫn bấm được khu.
- Nhãn giữ nguyên cỡ khi zoom. Khu chưa mở theo cỡ đảo thì không hiện nhãn và không bấm được.

Bản bấm thử: `man-khu/index.html` (mở qua máy chủ tĩnh ở gốc repo).

## 3. 17 khu và ba cỡ đảo

| Nhóm | Khu |
|---|---|
| Có màn tính năng | Điện Lõi, Linh điền, Linh súc viên, Tổ Linh Thú, Đan phòng, Khí Phường, Mỏ, Kho, Bến Hư Không |
| Sinh hoạt | Khu dân cư, Phố ẩm thực, Vườn dạo, Bệnh xá, Bãi luyện công, Khu văn phòng, Trường làng, Bãi Trẻ Trâu |

Sơ đồ: `mockup/0-so-do-quy-hoach.jpg`.

| Cỡ | Cảnh (đề xuất theo lúc tòa mở trong luật) | Khu mới |
|---|---|---|
| 1 | 1 | Điện Lõi, Linh điền, Linh súc viên, Tổ Linh Thú, Đan phòng, Kho, Bến, Khu dân cư |
| 2 | 2 tới 8 | Mỏ, Khí Phường và các khu còn lại |
| 3 | 9 tới 12 | Thêm nhà, cây, đảo vệ tinh |

Cả 17 khu đã có tranh. Năm khu Bệnh xá, Bãi luyện công, Khu văn phòng, Trường làng, Bãi Trẻ Trâu và quán ăn ở Phố ẩm thực chỉ để ngắm và nghe thoại: không có nút vàng, không nâng cấp, tòa chỉ một dáng.

## 4. `bo-tri.json`

Mọi tọa độ tính bằng điểm trên khung 2688 × 1328, gốc trái trên, y xuống dưới. `x, y` của vật là điểm chân (giữa đáy). Cảnh phóng đều cho phủ kín màn.

| Trường | Nghĩa |
|---|---|
| `map.<1..3>` | Vật rời và ô ruộng của map theo cỡ đảo. Nền là `map_<cỡ>_<cột><hàng>`, 6 mảnh 896 × 664 |
| `khu[]` | `id`, `ten`, `mau`; `vung` 4 điểm và `nhan` là tọa độ trên map; `mo_tu_co`; `nut` chữ trên nút vàng (không có thì khu không có tính năng) |
| Nền khu | `nen_<id>_0`, `nen_<id>_1`, vẽ rộng 1344 mỗi mảnh, cao 1328 |
| `vat[]` | `t` tên tranh, `w` rộng, `lat` lật ngang, `co` chỉ hiện từ cỡ đảo đó, `toa` là tòa có dáng. **Đã xếp sẵn từ sau ra trước, giữ thứ tự mảng** |
| Tòa có `toa` | Tên tệp là `t` cộng `_1`, `_2`, `_3` theo dáng. Bề rộng nhân 0,82, 0,92, 1 |
| `qc` | Vật là biển quảng cáo, số là khóa trong `quang_cao`, mục 9 |
| `o_chu` | Ô viết chữ của từng loại biển: trái, trên, phải, dưới, tính theo tỉ lệ rộng và cao từ góc trái trên của tranh |
| `quang_cao` | 30 câu: `to` viết trên biển, `nho` hiện khi bấm |
| `t: "loi"` | Lõi, tranh `loi_01..12` theo cảnh, cao `h` |
| `cho_dung[]` | Điểm được phép đứng, đã chừa vật và mép. Người chỉ đứng, đi giữa các điểm này |
| `ruong[]` | Số ô, x, y, rộng, x cây, y cây |
| `vai` | Vai trong thoại ra tên tranh và chiều cao |
| `nam_tay`, `do_nghe` | Ghép đồ nghề vào tay linh thú, mục 6 |

`cong-cu/xem-bo-tri.html` dựng lại đúng cảnh chỉ từ `Pack2`, dùng để đối chiếu. Ví dụ `?canh=cu&nguoi=12`, `?canh=map2&dang=2&mo=24&loi=5`.

## 5. Người, thú trong màn khu

- Cao: người 96, trẻ em 76, linh thú 100, thú nhỏ 66, nhân với `z` của khu.
- Có bóng bầu dục dưới chân. Chen vào danh sách vật theo y: đứng sau vật có chân thấp hơn mình trên màn.
- Hai người đứng cách nhau ít nhất 110 nhân `z`.
- Đi: đổi qua lại hai khung (`_0`, `_1`; linh thú `_di_0`, `_di_1`). Lật ngang theo hướng đi.
- Linh thú: `dung`, `di_0`, `di_1`, `lam`, `luoi`, và chân dung không đuôi. Con đang làm việc đứng ở khu của việc đó; con nghỉ ở Tổ Linh Thú.

## 6. Đồ nghề

Tay liền trong khung `lam`, không còn tranh `_tay`. Thứ tự vẽ: bóng, đồ nghề, thân. Điểm nắm tay của loài là `nam_tay` (tỉ lệ rộng, cao từ góc trái trên của khung `lam`). Đồ nghề: `nam` là điểm cầm trên tranh đồ (tính trước khi lật), `lat` lật ngang, `cao` so với chiều cao thân, `xoay` độ, quay ngược kim đồng hồ quanh điểm nắm. Cả 60 tổ hợp ở `mockup/12-nam-do-nghe.jpg`.

## 7. Ruộng 60 ô

10 luống, mỗi luống 6 ô rời. `o_ruong` là ô đã mở, `o_ruong_khoa` là ô khóa; chỉ hiện luống khóa kế tiếp, các luống xa hơn để đất trống. Màn Linh điền: `mockup/7-linh-dien-60-o.jpg`. Luật hiện tối đa 24 ô, mốc mở tới 60 chưa có.

## 8. Khuôn màn tính năng

| Phần | Cỡ (đơn vị UI) |
|---|---|
| Thanh trên | cao 76, nút "‹ Tên tầng trước", tên màn, tiền, ngày |
| Cột thẻ | rộng 148, thẻ hình có chữ ngắn |
| Cảnh trong | 660 × 766, tranh `trong_*`, một nhãn trạng thái ở đáy |
| Bảng | phần còn lại, nút chính góc phải dưới |
| Nút hình | 116 × 116, nền `khung_nut`, nút chính `khung_nut_chinh` |

Màu: giấy `#fbf1d9`, giấy đậm `#f3e2bd`, gỗ `#c98d54`, gỗ đậm `#a56a38`, viền `#5a3820`, chữ `#4a2c17`, chọn `#f3c14c`, báo `#d8432f`. Font Oswald. Bo góc, độ dày viền: đọc CSS trong `cong-cu/man.html`, `base.css`.

| Màn | Mẫu | Thẻ |
|---|---|---|
| Đan phòng | 1 | Luyện, kho đan, nâng cấp |
| Một linh thú | 2 | Mở từ danh sách trong Tổ Linh Thú |
| Kho | 3 | |
| Nâng cấp | 4 | Khuôn chung cho 8 khu |
| Nâng Lõi, Tiềm năng | 5, 6 | Hai thẻ của Điện Lõi, cùng Thần thông và Khai ngộ |
| Linh điền | 7 | |
| Linh súc viên | 8 | |
| Mỏ | 9 | |
| Bến Hư Không | 10 | |
| Khí Phường | 11 | |

Thẻ chưa có mẫu riêng (Luyện hóa, Thần thông, Khai ngộ, Hóa sinh, danh sách đàn, một ô ruộng, Ủy thác) giữ nội dung đang có trong game, đặt vào khuôn trên. Icon thẻ Tiềm năng là `the_tiem_nang`, tinh thiết là `tinh_thiet`; thẻ Thần thông mượn `kn_gac_15`.

## 9. Thoại

`thoai.json`: 25 chủ đề, 400 đoạn, 1.690 câu, 38 vai. Thay hẳn `AMBIENT_TALK`, `AMBIENT_REPLY`, `AMBIENT_KID_TALK`. Nguồn sửa ở `style-moi/thoai/kho/`, bản đọc ở `thoai.md`, cách chọn đoạn và cách diễn ở `thoai/quy-cach.md`.

- Câu hiện 0,96 giây cộng 0,048 giây mỗi chữ cái, kẹp trong 1,44 tới 3,6 giây. Nghỉ 0,32 giây giữa hai câu. Câu chốt giữ thêm 1,52 giây.
- Mỗi lúc một bong bóng rõ trong một đoạn, câu trước mờ đi trong 0,45 giây.
- Mỗi màn khu tối đa 2 đoạn cùng lúc, đứng xa nhau.
- `o` của mỗi chủ đề là danh sách `id` khu được diễn, rỗng là mọi khu; `khu` chỉ là chữ cho người đọc. `khi` là `dem` hoặc `mua`. `loi` là các cặp [vai, câu].
- Không lặp đoạn cho tới khi hết ít nhất nửa kho của chủ đề.

**Biển quảng cáo** (`mockup/13-bien-quang-cao.jpg`): 30 biển, mỗi câu treo đúng một chỗ, danh sách ở `thoai/bien-quang-cao.md`.

- Trên biển chỉ viết câu `to`, nằm giữa ô `o_chu`: Oswald, màu `#4a2c17`, giãn dòng 1,22. Lấy cỡ chữ lớn nhất còn vừa 94% bề rộng và 96% chiều cao ô, chia dòng đều, không ngắt giữa một chữ.
- Bấm vào biển thì câu `nho` hiện trong bong bóng thoại phía trên biển, giữ theo nhịp câu chốt. Đây là nửa sau của câu đùa nên không viết sẵn lên biển.
- Chữ là một phần của biển: vật đứng trước biển che cả chữ.
- Trên map tổng biển để trống chữ, không bấm riêng được.

## 10. Tranh

423 PNG, danh sách đủ cỡ, neo, ASTC ở `style-moi/bang-tranh.tsv`. Sprite neo đáy giữa, icon và cảnh trong neo giữa, nền neo góc trái trên. Đã đặt sẵn trong `.meta`: PPU 100, tắt mipmap, ASTC 8×8, icon 6×6.

| Nhóm | Số tệp | MB trên GPU (tính từ cỡ ảnh) |
|---|---|---|
| Nền khu | 34 | 6,6 |
| Nền map | 18 | 2,6 |
| Tòa | 31 | 1,3 |
| Cảnh trong | 10 | 0,96 |
| Icon | 102 | 0,78 |
| Linh thú | 60 | 0,63 |
| Cảnh vật, đồ trong khu, biển | 82 | 0,76 |
| Còn lại | 86 | khoảng 0,9 |

Tổng khoảng 14,5 MB, gói cũ sau nén là 2,80 MiB. Đề xuất tách gói: một gói chung, một gói nền map, mỗi khu một gói nền, tải khi vào. Agent code đo rồi chọn.

**Khóa cũ không còn trong `Pack2`:**

| Khóa cũ | Thay bằng |
|---|---|
| `toa_cong`, `toa_dan_phong`, `toa_khi_phuong`, `toa_kho`, `toa_mo`, `toa_to_linh_thu` | Thêm đuôi `_1`, `_2`, `_3` |
| `linhthu_*_tay` | Bỏ, mục 6 |
| `troi`, `may`, `vach_*`, `ve_tinh` | Bỏ, nằm sẵn trong nền |
| `sv_da_trau`, `thu_cuu_may_*`, `thu_trau_li_*`, bộ sen thức khuya, nấm nghĩ nhiều | Đồ dự trữ, chưa vẽ kiểu mới, code chưa dùng |

Bảng tên trên năm tòa mới để trống, không viết chữ.

## 11. Chưa chốt

1. **Luật nâng cấp từng tòa** và dáng đổi ở cấp nào: đề bài ở `style-moi/de-bai-nang-cap-toa.md`, agent code đề xuất, chủ dự án duyệt.
2. **Mốc mở ruộng** từ 24 tới 60 ô.
3. **Cỡ đảo theo cảnh** ở mục 3 là đề xuất.
4. Icon riêng cho thẻ Thần thông.
5. Hai cảnh Bến Hư Không, Tiềm năng hơi ngả xanh tím so với các cảnh khác.
