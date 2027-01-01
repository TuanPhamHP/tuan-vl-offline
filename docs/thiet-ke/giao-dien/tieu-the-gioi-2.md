# Tiểu Thế Giới bản 2: map kéo, màn khu, màn tính năng

Thay phần nhìn của [tieu-the-gioi.md](tieu-the-gioi.md) và phần tranh, bố cục của [linh-thu.md](linh-thu.md). Hai tài liệu cũ vẫn đúng ở phần tên, lời dẫn, luật hiển thị; chỗ nào khác nhau thì theo tài liệu này. Luật và số ở [../tieu-the-gioi.md](../tieu-the-gioi.md), tài liệu này không đổi.

**Trạng thái (28/12/2026):** đã có trong game. Ba tầng vẽ bằng UI Toolkit (`Runtime/UI/TheLucView.cs` chuyển tầng có mây che, `.Map.cs` map kéo zoom có nhãn, `.Khu.cs` và `.People.cs` màn khu có biển chữ, người, thú, thoại, mưa, `.Man*.cs` 11 màn tính năng); đảo cũ `TtgIsland` và tranh bản 1 `Pack/` đã bỏ. Đã soi trong Editor bằng DevShot (`sm:map`, `sm:map:tat`, `sm:khu-<id>`, `sm:<id khu hay cảnh cũ>[:thẻ]`, hậu tố `~N` đặt cấp Lõi): map ba cỡ, đủ 17 khu, 30 biển chữ vừa ô; vào ra 17 khu hai lượt (`sm:vong`) thì tranh Tiểu Thế Giới về đúng mức ở map. Chưa đo trên bản web: cỡ từng gói, tệp data chính, FPS ở Khu dân cư sẽ đo ở lần build và deploy cuối bằng `?lkthu=-&lkttg=1` (DevShot ghi `[LK ttg]` ra console).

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
- Nút "Tên khu" (`nut_ten_khu`) góc phải dưới bật, tắt nhãn, nhớ lựa chọn. Tắt nhãn vẫn bấm được khu.
- Vùng màu và khung kẻ của từng khu không vẽ nữa, kể cả khi bật nhãn (chủ dự án 30/12/2026). Vùng vẫn dùng để bấm; trên máy tính, trỏ chuột vào vùng hay nhãn thì nhãn của khu sáng lên.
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

**Agent code chỉnh chỗ đặt sau khi xuất** (30/12/2026): `python3 -I Tools/Ttg/chinh_bo_tri.py` dời một số vật (bảng `VAT`, lý do ghi từng dòng), xếp lại 60 ô ruộng (mục 7) và cập nhật `cho_dung` quanh vật đã dời. Chạy lại không dời hai lần. Mỗi lần `xuat-moi.py` ghi đè `bo-tri.json` thì chạy lệnh này ngay sau đó.

## 5. Người, thú trong màn khu

- Cao: người 96, trẻ em 76, linh thú 100, thú nhỏ 66, nhân với `z` của khu.
- Có bóng bầu dục dưới chân. Chen vào danh sách vật theo y: đứng sau vật có chân thấp hơn mình trên màn.
- Hai người đứng cách nhau ít nhất 110 nhân `z`.
- Đi: đổi qua lại hai khung (`_0`, `_1`; linh thú `_di_0`, `_di_1`). Lật ngang theo hướng đi.
- Linh thú: `dung`, `di_0`, `di_1`, `lam`, `luoi`, và chân dung không đuôi. Con đang làm việc đứng ở khu của việc đó; con nghỉ ở Tổ Linh Thú.

## 6. Đồ nghề

Tay liền trong khung `lam`, không còn tranh `_tay`. Thứ tự vẽ: bóng, đồ nghề, thân. Điểm nắm tay của loài là `nam_tay` (tỉ lệ rộng, cao từ góc trái trên của khung `lam`). Đồ nghề: `nam` là điểm cầm trên tranh đồ (tính trước khi lật), `lat` lật ngang, `cao` so với chiều cao thân, `xoay` độ, quay ngược kim đồng hồ quanh điểm nắm. Cả 70 tổ hợp ở `mockup/12-nam-do-nghe.jpg`.

## 7. Ruộng 60 ô

10 luống, mỗi luống 6 ô rời. `o_ruong` là ô đã mở, `o_ruong_khoa` là ô khóa; chỉ hiện luống khóa kế tiếp, các luống xa hơn để đất trống. Trên map và màn khu Linh điền, luống nằm trên lưới luống của thiết kế: luống (a, b) cách nhau bước U theo hàng, V theo cột, lối giữa hai luống chừng 0,8 ô. Thứ tự mở (chủ dự án 30/12/2026: ô mở thêm phải liền cụm cũ) là (0, 0), (0, 1), (−1, 1), (0, 2), (−1, 2), (0, 3), (1, 1), (1, 2), rồi màn Linh điền thêm (1, 3), (1, 0); luống nào cũng sát một luống đã mở (test `RuongMoThemLienCanhCumCu`). Màn Linh điền bỏ chỗ (−1, 3) của thiết kế vì biển "Xin Đừng Nhổ" đứng đó. Map cỡ 3 chỉ vẽ 8 luống đầu (48 ô), vì hai chỗ (1, 0), (−1, 3) của map nằm trên biển nướng sẵn trong nền `map_3_*` (mục 11). Màn Linh điền: `mockup/7-linh-dien-60-o.jpg`. Mốc mở theo cảnh: 4, 8, 12, 16, 20, 24, rồi từ Trung Thiên mỗi cảnh thêm một luống tới 60 (chủ dự án duyệt 28/12/2026, [../tieu-the-gioi.md](../tieu-the-gioi.md) mục 11).

**Tranh bên trái của màn Linh điền** (chủ dự án 30/12/2026, code ở `TheLucView.ManRuongVe.cs`). Nền vẫn là `trong_linh_dien`; trên đó các ô ruộng tách riêng xếp theo luống, mỗi luống 6 ô, luống 1 ở sau cùng, giữa hai luống có khe. Luật hiện ô giống map: ô đã mở vẽ `o_ruong`, phần còn lại của luống dở và luống kế tiếp vẽ `o_ruong_khoa` mờ kèm nhãn "Mở ở cảnh …" (mỗi cảnh một nhãn), xa hơn không vẽ. Lưới ô nằm trong mảnh ruộng nâu của tranh nền (bốn góc đo trên tranh, `RUONG_L/T/R/B`), co về tâm 0,9 và co thêm khi góc trái, phải lố ra phần tranh bị cắt hai bên; luống chạy song song cạnh trái trên như luống đất của tranh, mỗi ô là hình bình hành nội suy song tuyến và tranh `o_ruong` kéo xiên vừa mặt ô (chủ dự án chê lưới hình thoi cũ lệch và tràn ra cỏ, sửa cùng ngày). Bề sâu ruộng chia ít nhất 6 luống, hiện quá 6 luống thì chia theo số luống đang hiện, nên đầu game ô to và 60 ô vẫn nằm gọn. Cây theo giai đoạn như trên map: `cay_mam` khi chưa tới một phần ba thời gian chín, `cay_<cây>_1` khi đang lớn, `cay_<cây>_2` khi chín, cây lớn dần theo tuổi; ô sâu bệnh có `sau_benh`, ô chín có bong bóng `duoc_<cây>` trên ngọn. Chạm ô (hay cây trên ô) là sang thẻ Một ô của ô đó; ô đang chọn nổi lên có viền vàng, thẻ Cả ruộng viền luống đang chọn.

**Kéo hạt để gieo.** Giữ một hạt ở hàng Gieo của thẻ Một ô (ô hạt dùng tranh túi hạt `hat_<cây>`) hay ở khay hạt trên trời của tranh trong thẻ Cả ruộng, rồi kéo. Túi hạt đi theo ngón tay hay chuột, đi qua ô trống đã mở nào thì gieo ô đó bằng `Game.TlSow`, đúng luật của nút Gieo hạt: dùng hạt trong kho trước, hết hạt thì mỗi ô mua một hạt bằng nguyên khí. Không gieo được (không đủ nguyên khí, cây chưa mở) thì báo lý do và thôi gieo tới khi thả tay; đi qua ô khóa thì báo cảnh mở ô đó; ô đang có cây thì bỏ qua. Ô đang nhắm có viền xanh khi gieo được, đỏ khi không. Thả tay thì báo số ô đã gieo. Chạm hạt rồi bấm Gieo hạt như cũ vẫn dùng được. Chữ nhắc chức năng do agent code đặt: "Giữ hạt rồi kéo qua các ô trống trên tranh để gieo" cạnh đề mục Gieo, "Giữ hạt rồi kéo qua các ô trống để gieo" trên khay. Chụp bằng DevShot: `sm:plot:keo+`, `sm:plot:keogiu+` (còn giữ hạt trên ô khóa), `sm:plot:keomot+`, `sm:plot:keohet+` (hết nguyên khí giữa chừng), `sm:plot:o60+` (đủ 60 ô); dấu `+` phải đặt cuối.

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

**Màn dọc** (điện thoại cầm đứng, tức màn cao hơn rộng 1,15 lần, cùng ngưỡng với HUD; chủ dự án giao 01/01/2027). Ba tầng vẫn như trên, chỉ đổi cách đặt:

- Map kéo, zoom như màn ngang. Nút và nhãn phóng theo khung xoay 842 × 1710, nên trên điện thoại cầm đứng chúng to gần bằng khi cầm ngang.
- Màn khu phủ kín theo chiều cao, nên chỉ thấy khoảng một phần tư bề ngang khung. Vì vậy màn dọc cho kéo ngang, kéo quá 8 đơn vị mới tính là kéo, và vào khu mới thì tâm nhìn về giữa khung. Màn ngang vẫn không kéo.
- Màn tính năng xếp chồng trong khung rộng 909: thanh trên, cảnh trong phủ kín bề ngang (cao tới khoảng 900, thiếu chỗ thì thấp lại nhưng không dưới 360), hàng thẻ nằm ngang cao 134, rồi bảng 901 × 766 giữa bề ngang. Thanh trên hạ tên màn xuống cỡ 28 và thu khoảng giữa các viên tiền còn 10.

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

428 PNG, danh sách đủ cỡ, neo, ASTC ở `style-moi/bang-tranh.tsv`. Sprite neo đáy giữa, icon và cảnh trong neo giữa, nền neo góc trái trên. `.meta` xuất ra đặt PPU 100, tắt mipmap, ASTC 8×8, icon 6×6. **Từ 30/12/2026 bản web nén mọi tệp ASTC 6×6** (8×8 làm viền nâu loang, vỡ khối khi màn khu phóng tranh 1,2 tới 2,3 lần, map zoom 2,4 lần), **vật neo đáy bật mipmap** trừ người, thú, đồ nghề, ô ruộng, cây ruộng (map tổng vẽ vật 0,12 tới 0,4 lần; màn khu vẽ người, ô, cây ruộng 0,55 tới 0,7 lần nên mipmap làm mờ). Luật ở `Present/TtgKeys.CoMipmap`, `Editor/BuildWeb.cs` (`WebTextures.ApplyTtg`) đặt lại khi nhập, test `CaiDatNhapTranh` soát `.meta`. Trên GPU (tính từ cỡ ảnh), tranh rời của gói chung từ khoảng 5,8 MB lên 10,7 MB (gồm 1,4 MB mipmap), nền mỗi khu từ 0,4 MB lên 0,7 MB, nền map mỗi cỡ từ 0,9 MB lên 1,6 MB; cỡ gói tải về tăng gần tương ứng, chưa đo trên bản web.

| Nhóm | Số tệp | MB trên GPU (tính từ cỡ ảnh) |
|---|---|---|
| Nền khu | 34 | 6,6 |
| Nền map | 18 | 2,6 |
| Tòa | 31 | 1,3 |
| Cảnh trong | 10 | 0,96 |
| Icon | 106 | 0,81 |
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

1. ~~Luật nâng cấp từng tòa~~: đã chốt 28/12/2026, 12 cấp không vượt cảnh, nâng cấp n mất n ngày, dáng 1 ở cấp 1 tới 4, dáng 2 ở 5 tới 8, dáng 3 ở 9 tới 12; luật và số ở [../tieu-the-gioi.md](../tieu-the-gioi.md) mục 11.
2. ~~Mốc mở ruộng~~: đã chốt, theo cảnh tới 60 ô (cùng chỗ).
3. ~~Cỡ đảo theo cảnh~~: đã chốt như mục 3 (cùng chỗ).
4. Icon riêng cho thẻ Thần thông.
5. Hai cảnh Bến Hư Không, Tiềm năng hơi ngả xanh tím so với các cảnh khác.
6. Tranh cây của Linh điền chỉ có ba giai đoạn (`cay_mam` dùng chung cho mọi cây, `_1`, `_2`). Các bậc sau khi chín (Lâu Năm, Trân Phẩm…) chưa có tranh riêng nên vẫn vẽ `_2`; chưa có tranh báo chín (lóe sáng, quả rụng) nên dùng bong bóng `duoc_<cây>`; ô khóa chưa có icon khóa nên dùng `o_ruong_khoa` mờ kèm nhãn chữ (mục 7).
7. **Tranh gốc nhỏ hơn cỡ vẽ** (30/12/2026, chủ dự án thấy mờ nhòe): màn khu vẽ 1 đơn vị khung gần đúng 1 điểm ảnh điện thoại, mà `xuat-moi.py` thu cảnh vật về 256, tòa về 512, nền khu về 1792 × 888. Phóng quá 1,5 lần: `thuyen` (bố trí cũ 2,33 lần; agent code đã hạ cỡ vẽ còn 1,5 lần), `thap`, `dinh`, `cay_tron`, `hoa_dao`, `truc`, `den_da`, `cq_da_lon`, `khu_suc_1`, `khu_suc_2`, `day_a`, `tuulau`, tòa dáng 3 (1,56 tới 1,77 lần), nền khu 1,5 lần, nền map khi zoom 2,4 lần. Cần agent thiết kế xuất lại lớn hơn, prompt ở [prompt-ttg-tranh-mo.md](prompt-ttg-tranh-mo.md).
8. **Biển nướng sẵn trong nền map cỡ 3** nằm đúng hai chỗ luống (1, 0), (−1, 3) quanh Linh điền, nên map cỡ 3 tạm vẽ 48 ô (mục 7). Nền map cỡ 2 có một cây ở chỗ luống (1, 1), không vướng vì cỡ 2 chỉ vẽ 36 ô. Khu Bến Hư Không trên nền map (cả ba cỡ) cũng nướng sẵn cầu tàu xa thuyền, khác màn khu đã sửa. Cần nướng lại nền map, prompt ở [prompt-ttg-tranh-mo.md](prompt-ttg-tranh-mo.md).

**Điểm lệch, chỗ còn thiếu khi agent code làm bản 2** (kế hoạch ttg2 mục 4, 28/12/2026). Chủ dự án duyệt làm theo cột "Đang làm tạm"; dòng có đề xuất thì chọn đề xuất. Agent thiết kế chốt lại, đổi ý dòng nào thì ghi vào đây cho agent code sửa.

| # | Điểm | Đang làm tạm |
|---|---|---|
| 1 | Nút vàng: mục 2 ghi góc phải dưới, bản bấm thử `man-khu/index.html` đặt góc phải trên | Theo tài liệu, góc phải dưới |
| 2 | Tầng map không có nút ra game, không có tiền, ngày (bản bấm thử chỉ có tên "Tiểu Thế Giới" và nút Tên khu) | Thêm nút "‹ Về" góc trái trên kiểu nút "‹ Map", Esc cũng ra game |
| 3 | Thông báo của HUD đảo cũ (ô chín, sản vật chờ nhặt, lò xong, ô sâu) và nút Thu hết, Tự chạy không còn chỗ trên map | Bỏ; Linh điền, Linh súc viên có nút Thu hết riêng. Cần chốt: có thêm chấm báo cạnh nhãn khu không |
| 4 | Báo thân ngoài (máu cạn, gục) chưa có chỗ trong ba tầng mới | Giữ chữ đỏ khi máu dưới 30% và hộp "Thân ngoài đã trọng thương", đổi sang màu của khuôn mới |
| 5 | Thoại có 14 đoạn `dem` nhưng tiểu thế giới không có ngày đêm, tranh luôn ban ngày | Đêm là 19:00 tới 05:00 giờ GMT+7 theo đồng hồ game (`TtgThoai.LaDem`); tranh vẫn ban ngày |
| 6 | 193 trên 400 đoạn cần linh thú, mà linh thú chỉ đứng ở khu của việc và Tổ, nên khu sinh hoạt mất 50 tới 65% số đoạn | 1 tới 2 linh thú không lười ghé khu sinh hoạt một lúc để diễn rồi về; chỉ là phần nhìn, không đổi việc |
| 7 | Vai cây trong đoạn mà khu không có tranh cây đó (ví dụ Vườn dạo không có `cay_tron` cho vai Cổ Thụ): mất 2 tới 15 đoạn mỗi khu | Bỏ qua đoạn đó |
| 8 | Mục 5 không nói hái thuốc, canh gác đứng ở khu nào | Canh gác đứng ở Linh điền vì trộm chỉ hái ruộng; hái thuốc tạm đứng ở Bến Hư Không như code cũ đặt ở cổng |
| 9 | Số cư dân mỗi khu chưa có (luật cũ `Crowd` 6 tới 48 người cho cả đảo) | Chia `Crowd` theo số điểm đứng của các khu đã mở, mỗi khu 2 tới 14 người |
| 10 | Đan phòng: bảng mục 8 ghi thẻ "Luyện, kho đan, nâng cấp", mockup 1 và 4 có thẻ Tu vi, Sinh lực, Thể chất, Ngộ đạo, Nâng cấp; Hồi Khí Đan, Trúc Cơ Đan không thuộc thẻ nào | Theo mockup; Hồi Khí Đan, Trúc Cơ Đan đặt ở thẻ Tu vi; kho đan vẫn ở màn Kho |
| 11 | Mockup Bến Hư Không vẽ người giao đơn là cư dân đảo có chân dung, còn người giao trong game là 10 tên ngoài đời (`ORDER_FROM`: "Tiêu cục Biện Kinh"…) | Giữ tên trong game, không chân dung, dùng icon hàng |
| 12 | Mockup Nâng cấp có icon gỗ, game không có gỗ | Vật liệu nâng cấp chỉ dùng thứ đã có: nguyên khí, tinh thiết, khoáng, một vật của chính đảo ([../tieu-the-gioi.md](../tieu-the-gioi.md) mục 11). Linh thạch khóa của Bến Hư Không không có tranh trong `Pack2`, tạm dùng icon JX2 |
| 13 | `Pack2` không có tranh mây cho lúc chuyển tầng | Lớp phủ màu `#e2f0f6` có chữ như bản bấm thử |
| 14 | Map cỡ 2 chỉ có 36 vị trí ruộng | Ràng buộc mốc ruộng: tới hết cảnh 8 không quá 36 ô (đã giữ trong luật) |
| 15 | Việc Giao hàng (30/12/2026, [../tieu-the-gioi.md](../tieu-the-gioi.md) mục 12) | Đã có tranh `do_giao`, bốn icon `kn_giao_<cấp>` và điểm cầm `do_nghe.giao` ([linh-thu.md](linh-thu.md) mục 4, 5, 8). Code còn dùng đường lùi (`toa_uy_thac`, khung `dung`) tới khi bỏ `do_giao` khỏi `TtgKeys.CHO_TRANH`. Công tắc Tự giao ở thẻ Ủy thác vẫn dùng nút hình `toa_uy_thac` |
| 16 | Tranh cảnh trong `trong_linh_dien` vẽ sẵn một mảnh ruộng nâu lớn không chia ô, mà chủ dự án muốn thấy rõ ô, luống và cây khi trồng (30/12/2026) | Giữ tranh làm nền, đặt lưới `o_ruong` chia luống lên giữa ruộng (mục 7); phần ruộng nâu quanh lưới vẫn thấy. Chủ dự án chốt 30/12/2026: giữ tranh nền như hiện tại (lưới đã bám mảnh ruộng), không vẽ lại |
| 17 | Bố trí (chủ dự án 30/12/2026, ảnh map, Linh điền, Bến Hư Không): thuyền nằm trên cỏ cách mép đảo, mờ; biển "Mua Một Tặng Hư Không" đứng lạc giữa cỏ; cầu tàu ở xa thuyền; biển "Linh Phì Hảo Hạng" đè lên ô ruộng; luống mở thêm nhảy sang góc khác của ruộng | Agent code dời chỗ bằng `Tools/Ttg/chinh_bo_tri.py`: cầu tàu ra mép vách đá, thuyền neo cạnh cầu tàu ngoài mép đảo, rộng 234 (1,5 lần tranh), biển ở đầu cầu tàu; biển "Linh Phì Hảo Hạng" ra góc trước bên phải ruộng; thứ tự luống như mục 7. Cùng đợt soát 15 khu còn lại: tách hai biển chồng nhau ở Phố ẩm thực, dời "Cho Thuê Mộc Nhân" ra cạnh mộc nhân, biển chữ A ở Bệnh xá ra khỏi giá thuốc, "Cấm Húc Bờ Rào" ra cạnh cổng, "Nhận Hát Ru" khỏi mặt nhà, biển gỗ ở Mỏ vào giữa hai đèn, cây che biển gỗ ở Khí Phường, cột đèn ló trên mái tháp (Vườn dạo), mái trường, mái biển (Đan phòng) |
| 18 | Vùng màu, khung kẻ từng khu trên map | Bỏ hẳn (chủ dự án 30/12/2026), giữ nhãn; mục 2 |
| 19 | Đường kẻ màu trời mảnh ở đường ghép hai mảnh nền màn khu, sáu mảnh nền map | Mảnh nền chồng nhau 1 đơn vị (`TheLucView.GHEP`) |
