# Thiết kế giao diện: Sự kiện tháng

Chủ dự án giao ngày 26/12/2026. Tên và lời dẫn món đã duyệt 26/12; phần còn lại duyệt khi merge. Luật, số liệu, tên món ở [../su-kien-thang.md](../su-kien-thang.md); khung tấm hội thoại ở [npc.md](npc.md) mục 3; khuôn thẻ ở [the-gioi.md](the-gioi.md) mục 3, 4.

**Phạm vi:** chỉ chữ hiển thị và cách bày. Không đổi luật, ngưỡng, tỉ lệ. Chữ trong `{ }` đọc từ dữ liệu; {A}, {B}, {C} là tên ba loại bánh của tháng.

Mẫu ở `Art/_Example/su-kien/`:

| Tệp | Nội dung |
|---|---|
| `mockup/hoi-thoai-lien-chi.html` | **Mẫu bấm được**: đổi màn, tình huống, tháng; mở hộp, đổi, dùng, nhận quà chạy thử được |
| `mockup/ten-vat-pham.html` | Tên, lời dẫn 74 món kèm icon và lời từng tháng (mục 5) |
| `mockup/ngang-*.jpg`, `nho-*.jpg`, `doc-*.jpg`, `pc-*.jpg` | Hội thoại ở bốn cỡ màn |
| `mockup/the-pc-*.jpg`, `the-ngang-*.jpg`, `the-doc-*.jpg` | Tab Sự Kiện ở bảng Thế Giới |
| `tranh/su_kien_01.png` … `su_kien_12.png` | Ảnh nền của thẻ, mỗi tháng một tranh; xem gộp ở `mockup/anh-nen-12-thang.jpg` |
| `tranh/icon/` | 75 icon (72 món, Hộp Quà, Tiêu Dao Ngọc, điểm Phong Hoa); xem gộp ở `mockup/icon-12-thang.jpg` |

Trong mẫu có hai thứ giữ chỗ: viên đá xanh xám thay cho món chưa có icon trong repo, và chân dung Liên Chi (game chụp từ model). Số đã dùng, số đang có là ví dụ.

## 1. Lời thoại Liên Chi

Liên Chi trước coi Hỏa Khí phòng (đúng mẫu NPC "Chủ quản Hỏa Khí phòng" của server), làm nổ hai lần nên kinh thành chuyển cô sang lo hội hè. Cô vui tính, tự tin, tay nghề làm bánh tốt hơn tay nghề giữ thuốc nổ. Xưng "ta", gọi "thiếu hiệp".

**Câu giới thiệu**, hiện trước câu của tháng khi người chơi chưa bắt đầu tháng này (chưa dùng bánh nào, không có hộp, nguyên liệu, bánh):

> Ta là Liên Chi, trước coi Hỏa Khí phòng. Nổ hai lần thì kinh thành chuyển ta sang lo hội hè cho lành. Mang nguyên liệu tới đây, ta làm bánh cho.

**Câu theo tháng**, dòng đầu của tấm, thay câu dẫn chức năng cũ:

| Tháng | Sự kiện | Câu của Liên Chi |
|---|---|---|
| 1 | Vui Tết Đoàn Viên | Tết tới rồi! Ta thức trắng ba đêm canh nồi bánh chưng. Đêm thứ ba mới nhớ ra là chưa nhóm lửa. |
| 2 | Phúc Lộc Đầu Xuân | Ta viết câu đối tặng khắp phố. Nhà nào cũng treo ngược, bảo treo xuôi thì đọc ra chữ của ta. |
| 3 | Quốc Sắc Thiên Hương | Ta xịt thử nước hoa lên con chó đầu ngõ. Giờ nó có ba con mèo theo tán, đang xin ta thuốc giải. |
| 4 | Đại Lễ Pháo Hoa | Kinh thành lại giao thuốc nổ cho ta! Cả phố tự nhiên rủ nhau về quê thăm họ hàng, thăm luôn cả tháng. |
| 5 | Giải Nhiệt Ngày Hè | Ta nấu mười bát chè đãi khách. Nếm thử chín bát, còn một bát. Khách nhìn ta, ta nhìn bát. |
| 6 | Trở Về Tuổi Thơ | Đồ chơi cho trẻ con thì ta phải chơi thử cho an toàn. Bọn trẻ xếp hàng chờ từ mùng một, đứa đầu hàng đã mọc râu. |
| 7 | Tuổi Học Trò | Cuốn lưu bút của ta có mười hai trang, trang nào cũng ghi mãi không quên. Ký tên: ông chủ tiệm mực ta còn thiếu nợ. |
| 8 | Thất Tịch Cầu Duyên | Ngưu Lang Chức Nữ mỗi năm gặp một lần. Ta với ông chủ nhà cũng vậy, năm nào ông ấy đòi, năm đó ta trốn được. |
| 9 | Vui Hội Đêm Trăng | Bánh thập cẩm mười món nhân đây! Ta nhớ được sáu. Bốn món kia ai cắn trúng thì báo ta ghi vào công thức. |
| 10 | Quốc Sắc Thiên Hương | Mẻ nước hoa tháng ba nồng quá, ong đuổi ta ba dặm. Mẻ này dịu hơn, ong chỉ đi bộ theo. |
| 11 | Tôn Sư Trọng Đạo | Ta gói quà tặng sư phụ cũ. Người gửi trả kèm lời phê: gói chưa vuông, làm lại, nộp trước giờ Ngọ. |
| 12 | Giáng Sinh An Lành | Thương nhân phương Tây dặn treo ngôi sao lên ngọn thông. Tối qua ta trèo lên treo, sáng nay cả phố mới tìm được thang. |

## 2. Hội thoại Liên Chi

### 2.1. Bố cục

Mười hai nút gom thành **bốn ô ở dải dịch vụ đáy tấm**, đi đúng thứ tự chơi. Bấm ô nào thì phần dưới của vùng cuộn đổi sang khu đó, tấm không đóng.

```
( chân dung )  Liên Chi   {Giáng Sinh An Lành} · còn {6} ngày        ✕
 Câu của Liên Chi, hoặc kết quả vừa bấm
┌ [A] tên  1.240/5.000   [B] tên  1.215/5.000   [C] tên    0/5.000 ┐
│     ▓▓▓▓▓░░|░░░░░░░        ▓▓▓▓░░░|░░░░░░        ||| | ||| |     │
│ Dùng thêm 760 {A} và 785 {B} nữa là mở khóa {C}.                 │
└──────────────────────────────────────────────────────────────────┘
┌ khu đang chọn: hộp, công thức, bánh đang có, hoặc quà mốc ───────┐
└──────────────────────────────────────────────────────────────────┘
      (Mở hộp)36     (Đổi bánh)10     (Dùng bánh)25     (Quà mốc)
```

- Tấm theo `npc.md` mục 3, riêng trần chiều cao là 92% khi cầm ngang, 86% khi cầm dọc (bằng quầy hàng), máy tính 60%. Đổi khu thì tấm chỉ cao thêm, không thấp xuống.
- Vai trò cạnh tên: "{tên sự kiện} · còn {n} ngày". Ngày cuối: "{tên sự kiện} · hết đêm nay".
- **Ô đáy**: dùng `Svc`, ấn 46, chữ 13. Ô đang chọn có nền vàng mờ dần lên và vạch vàng 3 ở đáy như tab lớn của bảng Thế Giới. Cầm dọc thì bốn ô chia đều một hàng, không xuống hàng hai.
- **Số đỏ** ở góc ấn, 19 cao, nền `#c8281e`, chữ trắng 12: số việc làm được ngay. Bằng 0 thì ẩn, quá 999 ghi "999+".

| Ô | Ấn | Số đỏ |
|---|---|---|
| Mở hộp | `mo` | số hộp đang có |
| Đổi bánh | `doi` | số lần đổi bánh thường cộng số lần đổi {C} đủ vật liệu |
| Dùng bánh | `dung` | số bánh dùng được ngay ({C} còn khóa thì không tính) |
| Quà mốc | `qua` | số quà 2.000 chờ nhận |

- Mở tấm thì đứng ở ô đầu tiên có số đỏ, xét theo thứ tự Quà mốc, Mở hộp, Đổi bánh, Dùng bánh; không ô nào có thì đứng ở Mở hộp. Đang mở thì không tự nhảy ô.

### 2.2. Khung tiến độ (luôn thấy ở đầu vùng cuộn)

Nền `nen_hang`, ba cột cách 18 (cầm dọc xếp ba hàng). Mỗi bánh: tranh 44 viền màu phẩm, tên 14 đậm, số đã dùng 14 `#ffe6a8` bên phải (màn rộng dưới 900 đơn vị chỉ ghi số đã dùng, bỏ "/{5.000}" để tên không bị cắt), thanh cao 9 (nền `#0a0605`, viền `#5a4326`, ruột vàng `#a06c1c` tới `#ffd35a`), dòng nhỏ 12,5.

- Thanh dài bằng trần `MAX_USE`. Vạch trắng rộng 2 đánh dấu mốc: {A}, {B} một vạch ở `GIFT_REQ`; {C} mỗi mốc của `MILESTONES` một vạch. Qua mốc thì vạch thành xanh `#8fe07a`.
- {C} còn khóa: tranh xám tối, thanh vẫn hiện vạch để thấy trước có gì.

| Dòng nhỏ dưới thanh | Khi |
|---|---|
| Quà ở mốc {2.000} | {A}, {B} chưa đủ |
| Đủ {2.000}, nhận quà đi *(xanh)* | {A}, {B} đủ, chưa nhận |
| Đã nhận quà {2.000} | {A}, {B} đã nhận |
| Khóa: cần {2.000} bánh mỗi loại | {C} còn khóa |
| Vạch trắng là mốc có quà | {C} đã mở |

**Câu việc tiếp theo**, dưới đường kẻ mảnh, 14 `#ffe6a8`, chọn câu đầu tiên đúng:

| Khi | Câu |
|---|---|
| Chưa đủ cấp | Cấp {80} mới đổi và dùng được bánh, đang cấp {n}. Hộp cứ mở, nhớ là hết tháng thì thu lại. |
| Có quà {2.000} chờ | Có quà chờ nhận ở ô Quà mốc. Quà không nhận thì hết tháng cũng đi theo tháng. |
| {C} còn khóa, thiếu cả hai | Dùng thêm {760} {A} và {785} {B} nữa là mở khóa {C}. |
| {C} còn khóa, thiếu một loại | Dùng thêm {760} {A} nữa là mở khóa {C}. |
| Còn mốc | Dùng thêm {n} {C} nữa là nhận {quà của mốc}. |
| Hết mốc | Hết mốc rồi. {C} vẫn dùng tiếp được, chỉ là không còn ai vỗ tay. |
| {C} đã chạm trần | Dùng đủ {5.000} {C} rồi. Tháng này Liên Chi phải công nhận thiếu hiệp ăn khỏe. |

### 2.3. Bốn khu

Nút trong khu là ấn 46 kèm chữ 13 bên dưới, vùng chạm 72 × 68 (màn nhỏ 62, cầm dọc 60 ở Đổi bánh, 80 ở Dùng bánh), không viền, không hộp. Chưa đủ điều kiện thì mờ 45%, chạm vẫn báo lý do đang có của `Game`.

**Mở hộp.** Hộp kèm số đang có, mũi tên, ba nguyên liệu kèm số đang có. Nút "Mở 1" (`mo`), "Mở hết {n}" (`mo_het`, chỉ khi có từ hai hộp).

- Còn hộp: "Mỗi hộp ra một loại nguyên liệu. Đang có {126} {nguyên liệu 1}, {85} {nguyên liệu 2}, {40} {nguyên liệu 3}."
- Hết hộp: "Hết hộp rồi. Đi phó bản, việc sư môn, chiến trường, boss, trồng cây hay online đủ giờ đều được nhét hộp." và một nút "Xem chỗ kiếm" (`di_toi`) mở thẻ Sự kiện tháng ở bảng Thế Giới.

**Đổi bánh.** Hai hàng công thức bằng tranh: vật liệu ghi "đang có/cần cho một lần" ở góc (thiếu thì chữ `#ff8a7a`, từ 10.000 ghi gọn "10k"), mũi tên, bánh ra. Hàng trên ra {A} hoặc {B}, hàng dưới ra {C}. Mỗi hàng ba nút "Đổi 1", "Đổi 10", "Đổi 100" (`doi`), sáng theo từng số lần.

| Dòng dưới công thức | Khi |
|---|---|
| Ra bánh nào là do tay, mỗi bên một nửa. | hàng trên, đủ một lần |
| Ra một {C}. | hàng dưới, đủ một lần |
| Thiếu {n} {vật liệu}. *(đỏ)* | thiếu cho một lần, báo món thiếu đầu tiên |
| Thiếu {n} Tiêu Dao Ngọc, Ngự Các có bán. *(đỏ)* | thiếu Tiêu Dao Ngọc |
| Cấp {80} trở lên mới đổi được. *(đỏ)* | chưa đủ cấp |

**Dùng bánh.** Ba cột (cầm dọc ba hàng): tranh, tên, "Đang có {n}", nút "Dùng 1" và "Dùng {min(đang có, 100)}" (`dung`). Có một cái thì bỏ nút thứ hai.

| Dòng đỏ | Khi |
|---|---|
| Cấp {80} trở lên mới dùng được. | chưa đủ cấp |
| Khóa tới khi dùng đủ {2.000} {A} và {2.000} {B}. | {C} còn khóa |
| Chưa có cái nào, sang Đổi bánh. | không có bánh |
| Tháng này dùng đủ {5.000} rồi, để người khác ăn với. | chạm trần |

**Quà mốc.** Khung trên có hai hàng quà {2.000}: quà bằng tranh kèm số, dòng tình trạng, nút vàng `UiArt.Gold` rộng 250 "Nhận quà" (nhận rồi thì "Đã nhận", mờ). Khung dưới là mốc {C}: tiêu đề "Mốc {C}", ghi chú "tới mốc là tự vào túi", tám ô theo thứ tự, số bánh dưới ô. Mốc đã qua: tranh tối, dấu tích xanh. Mốc kế tiếp: viền sáng `#ffe6a8`. Cầm dọc xếp bốn ô một hàng.

| Dòng tình trạng | Khi |
|---|---|
| Dùng đủ {2.000} {A}, còn thiếu {760}. | chưa đủ |
| Đã dùng đủ {2.000} {A}. | chờ nhận |
| Tháng này nhận rồi. | đã nhận |

### 2.4. Báo kết quả

Bấm xong thì câu kết quả thay câu của Liên Chi ở dòng đầu, màu xanh `#8fe07a`; lý do không làm được màu `#ff8a7a`. Giữ tới lần bấm sau hoặc khi đổi ô. Chữ kết quả dùng đúng câu lõi đang ghi vào nhật ký ("Mở {36} Hộp Quà Sự Kiện: được …", "Đổi được …", "Dùng {100} …: được …", "Nhận quà dùng đủ …"). Vị trí cuộn giữ nguyên, nên khi dòng đầu đang bị cuộn khuất thì hiện thêm toast cùng câu.

## 3. Tab Sự Kiện trong bảng Thế Giới

Chủ dự án chốt 26/12/2026: đặt ở **Thế Giới > Sự Kiện**, không nằm trong tab Hoạt động.

- **Tab lớn thứ ba** "Sự Kiện", đứng sau Hoạt động. Màn dọc: ba tab chia đều một hàng. Bảng vẫn mở mặc định ở Nhiệm vụ. Tab Hoạt động giữ nguyên tám tab con.
- **Không có cột tab con** vì hiện chỉ có một sự kiện: thẻ chiếm hết bề ngang. Sau này có sự kiện thứ hai thì mới hiện cột tab con như hai tab kia.
- **Ảnh nền** đổi theo tháng: `su_kien_<tháng hai chữ số>` (rộng 1024, cao khoảng 333), phủ kín bề ngang. Dải tranh cao **250** ở máy tính, **112** ở màn ngang, màn dọc như các thẻ khác; cao hơn tab Hoạt động vì thẻ rộng hơn, thấp nữa là cắt mất mặt Liên Chi. Neo dọc 36%, riêng tháng 4, 5, 6, 10 là 40%. Tên trên tranh: "Sự kiện tháng {12}". Không gắn gì thêm lên tranh.

**Lời dẫn** đổi theo tháng: câu của tháng, một dấu cách, rồi câu chỉ dẫn dùng chung cho mọi tháng:

> Đi phó bản, chạy việc sư môn, ra chiến trường đều được nhét hộp quà. Mở hộp lấy nguyên liệu mang cho Liên Chi làm bánh, phần ăn thì khỏi ai làm hộ.

| Tháng | Câu của tháng |
|---|---|
| 1 | Cả giang hồ gác kiếm về gói bánh. Đại hiệp chém sắt như chém bùn, cắt đòn bánh tét thì khoanh dày khoanh mỏng, bị mẹ tịch thu dao. |
| 2 | Ngày xuân gặp nhau không ai rút kiếm, chỉ rút hồng bao. Cao thủ khinh công thấy trẻ con là phóng lên mái nhà, trẻ con giờ cũng biết khinh công. |
| 3 | Kinh thành mở hội nước hoa, sát thủ thất nghiệp cả tháng. Nấp trên xà nhà nín thở hai canh giờ, chủ nhà bước vào hỏi ai xịt mùi hoa nhài. |
| 4 | Pháo hoa nổ rợp trời, chưởng môn các phái ngồi xem rất trật tự. Ghế hàng đầu để trống, vì hàng đầu năm ngoái giờ vẫn chưa mọc lại lông mày. |
| 5 | Nóng tới mức cao thủ hệ Hỏa bị cả phái mời ra ngoài ngủ. Cao thủ hệ Thủy thì một tháng nhận bốn trăm lời kết nghĩa huynh đệ. |
| 6 | Ngày của trẻ con, các đại hiệp sáu mươi tuổi xếp hàng nhận quà rất đúng giờ. Hỏi tuổi thì ai cũng khai lên tám, râu là râu giả. |
| 7 | Các phái cho đệ tử nghỉ hè. Đệ tử ôm nhau khóc ngoài cổng, sư phụ đóng cổng lại rồi mở tiệc. |
| 8 | Đêm Thất Tịch, có đôi thì đi ngắm sao, lẻ bóng thì đi đánh quái. Bầy quái đã gửi đơn xin mọi người sớm có đôi. |
| 9 | Trăng tròn, bánh tròn, bụng cũng tròn. Khinh công cả giang hồ tháng này đồng loạt thấp đi một thước, thợ lợp ngói làm không hết việc. |
| 10 | Hội nước hoa trở lại vì mẻ tháng ba bán ế, à không, vì được yêu mến. Cái Bang cũng cử người dự thi, ban giám khảo xin nghỉ ốm cả bàn. |
| 11 | Đệ tử các phái đua nhau tặng quà thầy. Sư phụ dặn thầy không cần quà cáp, dặn ba lần, lần nào cũng kèm địa chỉ nhà. |
| 12 | Ông lão áo đỏ từ phương Tây chui ống khói tặng quà. Ba phái đã bắt nhầm ông vì tưởng trộm, có phái bắt hai lần vì quà lần đầu nhỏ. |

**Các dòng:**

| Dòng | Chữ | Dòng nhỏ |
|---|---|---|
| Tháng này | {Giáng Sinh An Lành} | câu theo tháng, bảng dưới |
| Thời gian | Từ ngày 1 tới hết ngày {31} tháng {12} | Sang tháng là thu hết hộp, nguyên liệu và bánh, cất kỹ mấy cũng thu. |
| Đã dùng | {A} {1.240}/{5.000}, {B} {1.215}/{5.000}, {C} {0}/{5.000}, mỗi loại một dòng | câu việc tiếp theo ở mục 2.2, trừ câu chưa đủ cấp và câu có quà chờ (chân bảng đã nói) |
| Kiếm hộp | hàng nhãn nhỏ, mỗi nhãn tên nguồn và số hộp | Số trong ô là số hộp mỗi lần. Không giới hạn mỗi ngày. |
| Điều kiện | Cấp {80} trở lên mới đổi và dùng được bánh | Chưa đủ cấp vẫn nhặt và mở hộp được. |

Nhãn nguồn, số đọc từ `SRC_*` nhân `BOX_MUL`: Online {60} phút · Mỗi ải phó bản · Mỗi ải Thái Nhất Tháp · Trả việc sư môn · Chiến trường · Chiến trường, thắng · Tự tay hạ boss · Đại Chiến Bảo Hạp · Rương Vàng · Thu hoạch cây · Thu hoạch Bồ Đề Rụng Vàng.

**Dòng nhỏ theo tháng:**

| Tháng | Dòng nhỏ |
|---|---|
| 1 | Nhà nào cũng bảo bánh nhà mình vuông nhất, kể cả nhà gói bánh tét. |
| 2 | Lì xì mở ra thì phải cười, dù bên trong là lời chúc. |
| 3 | Cả kinh thành thơm nức, trừ người vừa đi đánh quái về. |
| 4 | Nhìn lên trời cho đẹp, nhìn xuống đất kẻo giẫm ngòi. |
| 5 | Nóng thì ăn chè. Vẫn nóng thì đổ tại chè. |
| 6 | Đồ chơi dành cho trẻ con, người lớn chỉ thử hộ tới tối. |
| 7 | Lưu bút viết ba trang không mỏi, chép bài một dòng đã đau tay. |
| 8 | Có đôi thì tặng quà, lẻ bóng thì tự tặng rồi giả vờ bất ngờ. |
| 9 | Trăng thì ai cũng có phần, bánh thì phải nhanh tay. |
| 10 | Giống tháng ba, chỉ khác là lần này có mở cửa sổ. |
| 11 | Quà biếu thầy thì thầy nhận, điểm thì vẫn thế. |
| 12 | Trang trí cây thông thì đông người, dọn thì chưa thấy ai. |

**Nhãn và chân bảng**, chọn dòng đầu tiên đúng. Nhãn trên tranh là "Còn {n} ngày" (xanh; ngày cuối: "Hết đêm nay"), chưa đủ cấp thì "Cần cấp {80}" (xám).

| Khi | Câu tình trạng | Nút Tới nơi |
|---|---|---|
| Chưa đủ cấp | Cần cấp {80}, đang cấp {62}. Hộp thì cứ mở trong Túi đồ. *(đỏ)* | xám |
| Có quà {2.000} chờ | Quà {2.000} đang chờ, gặp Liên Chi ở Biện Kinh mà nhận. *(xanh)* | sáng |
| Có hộp | Còn {36} hộp chưa mở. Liên Chi đứng ở Biện Kinh. | sáng |
| Còn lại | Liên Chi đứng ở Biện Kinh, bếp vẫn đỏ lửa. | sáng |

**Chấm đỏ** ở tab Sự Kiện (và nút Thế Giới trên HUD) khi có quà {2.000} chờ nhận.

**Quà bằng hình**, theo luật `the-gioi.md` mục 4 (tối đa 12 ô một nhóm, phẩm cao trước, kinh nghiệm gộp một ô không ghi số, bỏ bình thuốc):

| Nhóm | Ghi chú | Nguồn dữ liệu |
|---|---|---|
| Hộp Quà Sự Kiện | trúng một loại | ba nguyên liệu của tháng |
| Hai loại bánh thường | mỗi cái một món | `AWARD1` |
| {C} | mỗi cái một món | `AWARD2` |
| Mốc {C} | đã qua thì mờ | `MILESTONES`, đúng thứ tự mốc; chạm ô ghi "Dùng đủ {800} {C}: {quà}." |
| Dùng đủ {2.000} mỗi loại | mỗi tháng một lần | `GIFTS` |

## 4. Tranh

Chủ dự án chốt hướng **tiên hiệp** ngày 26/12/2026 (so với hướng cyber), vẽ lại icon cho đủ 12 tháng, và mỗi tháng một ảnh nền theo lễ hội lớn của tháng. Quyết định này thay cho "một tranh chung, gắn bánh C" chốt trước đó cùng ngày.

### 4.1. Ảnh nền

Cảnh chính là lễ hội Việt Nam, chi tiết phụ lấy từ lễ hội thế giới cùng dịp. Liên Chi có mặt trong mọi tranh, cùng gương mặt và áo đỏ trắng, tay cầm món của tháng. Lễ theo âm lịch xê dịch mỗi năm nên tháng chỉ gần đúng.

| Tháng | Lễ hội Việt Nam | Thế giới | Trong tranh |
|---|---|---|---|
| 1 | Tết Nguyên Đán | Lễ hội băng Cáp Nhĩ Tân | Nồi bánh chưng, đào và mai, tháp băng xa |
| 2 | Hội Lim | Carnival Rio | Thuyền rồng hát quan họ, lông vũ màu bay |
| 3 | Chùa Hương | Holi | Đò suối Yến, động chùa, bột màu |
| 4 | Giỗ Tổ Hùng Vương, pháo hoa 30/4 | Songkran | Cầu rồng, đền trên núi, trống đồng, tia nước |
| 5 | Phật Đản, mùa sen | Bun Bang Fai (Lào) | Chùa trên cột giữa hồ sen, pháo tre xa |
| 6 | Tết Thiếu nhi, Tết Đoan Ngọ | Đua thuyền rồng | Trẻ thả diều, thuyền rồng |
| 7 | Mùa phượng, bế giảng | Gion Matsuri | Sân trường xưa, bia đá, kiệu đèn |
| 8 | Thất Tịch, Vu Lan | Obon | Cầu Ô Thước, hoa đăng trên sông |
| 9 | Trung Thu | Trung thu Đông Á | Phố cổ, đèn ông sao, múa lân, thỏ ngọc |
| 10 | Katê | Diwali | Tháp Chăm, múa quạt, đèn dầu |
| 11 | Nhà giáo 20/11, Ok Om Bok | Yi Peng | Thầy đồ và học trò, ghe ngo, đèn trời |
| 12 | Festival hoa Đà Lạt | Giáng Sinh | Cây thông lớn, đồi thông tuyết, cẩm tú cầu |

### 4.2. Icon món

`tranh/icon/<khóa món>.png` 256 px cho thẻ món, `<khóa món>_s.png` 128 px cho ô. Khóa trùng `SuKienThangData.cs`; thêm `hop_qua_su_kien`, `tieu_dao_ngoc`, `diem_phong_hoa`. Icon có sẵn nền xanh đen mờ dần ra mép, đặt **phủ kín ô**. Dùng thay các ô 166 tới 239 của atlas `jx2goods`.

### 4.3. Nguồn và dựng lại

Tranh gốc ở `goc/`, vẽ bằng Figma AI (GPT Flare). Phần đang dùng là 11 ảnh, khoảng 99 credit; tính cả hai ảnh thử đã bỏ thì khoảng 117 credit. Cắt bằng `cong-cu/cat-icon.py`, `cat-nen.py`; mẫu dựng bằng `build.py`, chụp bằng `chup.js`, `chup-the.js`. HTML của thẻ nhúng icon JX2 của các thẻ khác nên không đưa lên repo.

## 5. Tên và lời dẫn món (chủ dự án duyệt 26/12/2026)

Mỗi món một tên riêng hài và một lời dẫn, theo quy tắc ở [trang-bi.md](trang-bi.md) mục 5: tên 2 đến 4 chữ, phải có cú đùa hoặc chơi chữ, không mô tả. Lời dẫn giải nghĩa cú đùa của chính tên đó. Nhiều tên chỉ gợi món gốc ("Thông Báo Nghỉ Lễ" là Cây Thông An Lành), icon giúp nhận ra món. Lời dẫn thay câu "Dùng để chế tạo …" của server; công dụng không mất vì dòng `UseLine` của thẻ món đã nói đủ. **Khóa món giữ nguyên**, chỉ đổi chữ hiển thị.

Mọi chỗ {A}, {B}, {C}, Hộp Quà Sự Kiện, Tiêu Dao Ngọc trong tài liệu này hiện tên mới, vì đều đọc từ dữ liệu. Tên sự kiện của 12 tháng giữ nguyên.

| Khóa | Tên server | Tên mới | Lời dẫn |
|---|---|---|---|
| `hop_qua_su_kien` | Hộp Quà Sự Kiện | Hộp Hên Xui | Hên thì cười, xui thì cười méo. Đằng nào cũng mở thêm hộp nữa. |
| `tieu_dao_ngoc` | Tiêu Dao Ngọc | Ngọc Lười | Cầm lên là muốn nằm. Người mài viên ngọc này mài được một nửa thì đi ngủ. |
| `skt_55` | Lá Dong | Lá Dong Dỏng | Cao ráo, thon thả, đi đứng thướt tha. Gói bánh thì rách, đi thi hoa hậu thì đậu. |
| `skt_56` | Gạo nếp | Gạo Nếp Nhăn | Ngâm lâu quá nên nhăn. Bà bán gạo bảo đó là dấu vết thời gian, tính thêm hai đồng. |
| `skt_57` | Đậu Xanh Thịt Heo | Đất Lành Heo Đậu | Đất lành chim đậu, riêng chỗ này heo đậu. Đậu nằm dưới, heo nằm trên, cả hai đều không tự nguyện. |
| `skt_58` | Bánh Tét | Bánh Tét Quần | Ăn một khoanh, khen ngon. Ăn hết đòn, nghe cái roạt sau lưng, từ đó đi đâu cũng đi lùi. |
| `skt_59` | Bánh Chưng | Bánh Chưng Hửng | Luộc mười hai canh giờ, bóc ra toàn lá là lá. Cả nhà nhìn nhau, đúng như tên bánh. |
| `skt_60` | Bánh Chưng Thập Cẩm | Bánh Chưng Diện | Nhân mười món, buộc lạt điều, thắt nơ đỏ. Đi chúc Tết mà bánh mặc đẹp hơn người xách. |
| `skt_74` | Trái cây | Trái Cây Trái Nết | Quả cam thì chua, quả chanh lại ngọt. Dạy mãi không được, đành đem đi chưng. |
| `skt_75` | Bút Nghiên Giấy Mực | Bút Sa Gà Chết | Ký nhầm một nét là mất một con gà. Cả làng ăn chay ba tháng nay vì một ông hay ký. |
| `skt_76` | Hồng bao | Hồng Bao Giờ Có | Hỏi trong bao bao giờ có tiền. Bao bảo: đọc lại tên ta đi. |
| `skt_77` | Mâm Ngũ Quả | Mâm Quả Tang | Mâm năm quả còn bốn. Người đứng cạnh phồng má, lắc đầu lia lịa, nhất định không mở miệng. |
| `skt_78` | Câu Đối Đỏ | Câu Đối Phó | Vế trên viết cả đêm, vế dưới ghi: như trên. Treo lên nhìn vẫn rất cân. |
| `skt_79` | Lì Xì Đại Cát | Lì Xì Mẹ Giữ | Mẹ bảo giữ hộ tới khi lớn. Năm nay ba mươi tám tuổi, mẹ nhìn một lượt rồi bảo còn bé. |
| `skt_80` | Hổ Phách | Hổ Phách Lối | Làm nhựa cây ngàn năm, mới hóa ngọc hôm qua. Hôm nay gặp sỏi đã không thèm chào. |
| `skt_81` | Túi Xạ Hương | Túi Xạ Lánh | Đeo vào là đi chợ rất thoáng. Quanh người ba trượng không một bóng ai. |
| `skt_82` | Phụng Huyết Hương | Phụng Phịu Hương | Xin phượng hoàng chút hương, nó dỗi ba ngày không gáy. Mùi thơm, thoảng chút hờn. |
| `skt_83` | Nước Hoa Khô | Nước Hoa Khô Khan | Xịt vào là ăn nói nhạt hẳn. Khen người ta đẹp mà nghe như đọc sổ nợ. |
| `skt_84` | Nước Hoa Tinh Chất | Nước Hoa Tinh Tướng | Có một giọt mà nằm trong lọ, lọ trong hộp, hộp trong rương. Muốn ngửi phải xin hẹn trước. |
| `skt_85` | Quốc Sắc Thiên Hương | Quốc Sắc Hắt Xì | Đi tới đâu hoa nở tới đó, người hắt xì tới đó. Chim sa cá lặn, lặn để né mùi. |
| `skt_1` | Ngòi Pháo | Ngòi Chưa Kịp Chạy | Người bán dặn đếm tới ba mới nổ. Người mua kể lại là nó nổ ở hai. |
| `skt_2` | Ống Phóng | Ống Phóng Đại | Người bán thề bắn cao tới mặt trăng. Bắn thử thì cao tới nóc bếp, mà là bếp thấp. |
| `skt_3` | Thuốc Nổ | Thuốc Nổ Trọc Đầu | Dặn đứng xa mười bước mà người đo chân ngắn. Từ đó đỡ hẳn tiền gội đầu. |
| `skt_4` | Pháo Hoa Huy Hoàng | Pháo Hoa Mắt | Xem phát đầu thấy ba mặt trăng. Xem phát thứ hai thì cúi chào cái cột đình. |
| `skt_5` | Pháo Hoa Rực Rỡ | Pháo Bay Nhầm Nhà | Nhắm thẳng lên trời, giữa đường rẽ trái. Hàng xóm đang ngủ thì thấy trời sáng trong bếp. |
| `skt_6` | Pháo Hoa Đại Lễ | Đại Pháo Cụt Mày | Cả thành đứng dậy vỗ tay. Người châm ngòi cúi chào, hai hàng lông mày đã đi chào từ trước. |
| `skt_7` | Các loại đậu | Đậu Vớt | Rớt xuống ao, vớt lên vẫn tính là đậu. Cả họ mở tiệc ba ngày, dặn nhau đừng hỏi điểm. |
| `skt_8` | Đường Phèn | Đường Dài Ngựa Liếm | Đường dài mới biết ngựa hay. Đường phèn mới biết ngựa hay liếm. |
| `skt_9` | Hạt Sen | Hạt Sen Hầu Mèo | Làm sen cả đời, tưởng hóa hạt là được yên. Sáng ra mèo vẫn gọi dậy mở cửa. |
| `skt_10` | Chè ba màu | Chè Ba Phải | Hỏi ngọt không thì gật, hỏi nhạt không cũng gật. Khuấy lên thì màu nào cũng đúng. |
| `skt_11` | Chè Thập Cẩm | Chè Dọn Bếp | Trong bếp còn gì cho hết vào nồi. Bếp sạch bong, khách múc trúng cái nắp vung. |
| `skt_12` | Chè Sen | Chè Quên Trả Thù | Ghé ăn một bát rồi đi trả thù. Tới bát thứ sáu thì kẻ thù trả tiền giúp. |
| `skt_13` | Diều Giấy | Diều Hâm | Gió thổi đông thì bay tây, lặng gió lại vọt lên. Diều hâu gặp cũng nhường đường. |
| `skt_14` | Con Quay | Con Quay Xe | Đang thắng thì quay đầu chạy về nhà. Hỏi vì sao, nó quay thêm vòng nữa. |
| `skt_15` | Robot | Sắt Vụn Thành Tinh | Mua ở hàng đồng nát ba đồng, đem về biết kêu bíp. Hôm sau nó bíp đòi lương. |
| `skt_16` | Hộp Đồ Chơi Nhỏ | Hộp Dỗ Trẻ Con | Đưa ra là nín khóc. Cất đi là khóc to gấp đôi, nên người bán khuyên mua hai hộp. |
| `skt_17` | Hộp Đồ Chơi Lớn | Hộp Dỗ Người Lớn | Mua cho con mà con chưa được sờ. Bố đang kiểm tra an toàn, tuần này là tuần thứ ba. |
| `skt_18` | Thùng Đồ Chơi | Thùng Trẻ Trâu | Mở nắp là trẻ lại sáu mươi tuổi. Có trưởng lão chơi tới tối, về khóc đòi mẹ bế. |
| `skt_19` | Bút Mực | Bút Chép Phạt | Viết mòn ba ngòi mà chỉ thuộc đúng một câu: con hứa lần sau không thế nữa. |
| `skt_20` | Tập Vở | Tập Vở Kịch | Thầy hỏi bài đâu, trò ôm bụng ngã lăn ra. Vở thì trắng tinh, kịch thì xuất sắc. |
| `skt_21` | Hoa Phụng Hoàng | Hoa Phượng Rớt Môn | Hoa rớt một cánh, trò rớt một môn. Cuối mùa cây trụi lủi, trò xin học lại từ đầu. |
| `skt_22` | Kỷ Yếu | Kỷ Yếu Bóng Vía | Tranh vẽ cả lớp ba mươi người, đếm ra ba mươi mốt. Ai cũng tưởng đó là bạn của người bên cạnh. |
| `skt_23` | Lưu Bút | Lưu Bút Đòi Nợ | Trang nào cũng ghi mãi không quên bạn. Dòng dưới ghi luôn số tiền. |
| `skt_24` | Sổ Tay Kỷ Niệm | Sổ Tay Mách Lẻo | Ghi đủ ai ngủ gật, ai trèo tường, ai chép bài. Trang cuối ghi tên người đang đọc trộm. |
| `skt_25` | Nước Mắt Chức Nữ | Nước Mắt Cá Sấu | Nhãn đề nước mắt Chức Nữ. Ngửi thấy tanh, soi kỹ thấy trong lọ có cái răng. |
| `skt_26` | Đóa Hoa Ngưu Lang | Hoa Trâu Ăn Dở | Hái tặng nàng một bó, trâu ăn giúp một nửa. Trâu khen ngọt, nàng chưa khen gì. |
| `skt_27` | Cầu Ô Thước | Cầu Quạ Kêu Ca | Quạ khiêng cầu một đêm, than từ đầu cầu sang cuối cầu. Con nào cũng bảo mình khiêng chỗ nặng nhất. |
| `skt_28` | Hộp Quà Ngưu Lang | Quà Cày Ba Vụ | Ngưu Lang cày ba vụ mới mua nổi. Vụ thứ tư cày trả nợ con trâu. |
| `skt_29` | Hộp Quà Chức Nữ | Quà Gì Cũng Được | Hỏi thích quà gì, nàng bảo gì cũng được. Mở ra, nàng bảo gì cũng được trừ cái này. |
| `skt_30` | Hộp Quà Uyên Ương | Cơm Chó Uyên Ương | Đôi uyên ương đút nhau ăn giữa chợ. Người độc thân đi ngang, chưa ăn gì mà no tới tối. |
| `skt_31` | Bột mì | Bột Mì Nhân | Thoa một lớp là trắng như mỹ nhân. Gặp mưa thì mỹ nhân thành bánh. |
| `skt_32` | Nhân Bánh | Nhân Lúc Vắng Người | Nhân lúc vắng người, nếm một thìa. Nhân lúc vẫn còn vắng, nếm hết nồi. |
| `skt_33` | Nhân Bánh Thập Cẩm | Nhân Vô Thập Toàn | Công thức mười vị, mẻ nào cũng thiếu một. Người xưa đã dặn trước rồi mà. |
| `skt_34` | Bánh trung thu | Bánh Trung Bình | Không ngon không dở, không to không nhỏ. Ăn xong không nhớ là đã ăn chưa. |
| `skt_35` | Bánh đặc biệt | Bánh Đặc Như Gạch | Đặc biệt ở chỗ rất đặc. Rơi trúng chân thì bánh không sao, chân nghỉ ba hôm. |
| `skt_36` | Bánh thập cẩm | Bánh Thập Thò | Trứng muối thập thò ngoài vỏ. Cắt tám miếng, tám người cùng nhìn đúng một miếng. |
| `skt_37` | Xạ hương | Xạ Thủ Nhắm Mũi | Bách phát bách trúng, cách ba dãy phố vẫn trúng mũi. Chưa có ai né kịp. |
| `skt_38` | Túi Thơm | Túi Thơm Quỹ Đen | Lớp ngoài đựng hương, lớp trong đựng tiền. Vợ khen thơm, rồi khen luôn số tiền. |
| `skt_39` | Túi Thơm Đặc Biệt | Túi Thơm Vịt Quay | Thêu đôi uyên ương suốt ba tháng. Đeo ra chợ, ai cũng hỏi vịt quay bao nhiêu một con. |
| `skt_40` | Nước hoa thường | Nước Hoa Thường Thôi | Hỏi thơm không, bảo thường thôi. Hỏi đắt không, bảo thường thôi, bán con trâu là đủ. |
| `skt_41` | Nước Hoa Khô | Nước Hoa Khô Mực | Lọ đẹp, nắp đẹp, mở ra thèm rượu. Đi dự tiệc, cả bàn hỏi ai đang nướng mực. |
| `skt_42` | Nước Hoa Nồng Nàn | Nước Hoa Nồng Nặc | Người còn ở đầu phố, mùi đã vào nhà, ngồi uống với chủ được hai chén trà. |
| `skt_43` | Túi Quà | Túi Quà Có Lòng | Của ít lòng nhiều. Mở ra thấy của ít thật, ít tới mức chỉ còn lòng. |
| `skt_44` | Giấy Bạc | Giấy Bạc Tình | Mới gói thì lấp lánh thề thốt. Gói xong là bong, dán lại thì bảo hết duyên. |
| `skt_45` | Thiệp Tôn Sư | Thiệp Sai Chính Tả | Viết lời cảm ơn thầy dạy chữ. Thầy khoanh đỏ ba lỗi, cho bốn điểm, hẹn gặp phụ huynh. |
| `skt_46` | Hộp Quà Bạc | Quà Xin Qua Môn | Kèm lời nhắn: con không có ý gì đâu ạ. Thầy đáp: thầy cũng vậy, mai thi lại. |
| `skt_47` | Hộp Quà Bạch Kim | Hộp Soi Ngủ Gật | Bóng như gương, thầy đặt ngay trên bàn. Từ đó hàng cuối không còn ai ngủ ngon. |
| `skt_48` | Hộp Quà Tôn sư | Thầy Không Nhận Đâu | Thầy xua tay ba lần. Tới lần thứ tư thì không thấy hộp đâu, cũng không thấy thầy đâu. |
| `skt_49` | Cây thông giáo hội | Thông Cảm | Cây hơi trụi, lá hơi vàng, dáng hơi nghiêng. Khách hỏi gì, người bán cũng chỉ đọc tên cây. |
| `skt_50` | Vật Trang Trí | Quả Châu Cắn Dở | Tròn đỏ y như quả táo. Trên quả có dấu răng, trong đám đông có người đang che miệng. |
| `skt_51` | Ngôi Sao Giáng Sinh | Sao Quả Tạ | Treo trên ngọn cây thì rất đẹp. Rơi trúng đầu ai thì người đó hiểu vì sao có tên này. |
| `skt_52` | Cây Thông An Lành | Thông Báo Nghỉ Lễ | Dựng cây này trước cửa là khỏi cần nói. Sư phụ dựng từ mùng một, tới giờ chưa ai phải học. |
| `skt_53` | Cây Thông ấm áp | Thông Nóng Tính | Treo nến cho ấm. Lúc đầu ấm, lúc sau nóng, lúc sau nữa thì cả xóm đi xách nước. |
| `skt_54` | Cây Thông Giáng Sinh | Thông Minh Đột Xuất | Treo trăm ngọn đèn, sáng dạ hơn cả người dựng. Hỏi gì cũng im, trông rất hiểu biết. |

## 6. Chưa chốt

1. Tranh đầu của Boss, Tàng Kiếm, Chiến trường và năm phó bản có vẽ lại cùng kiểu tiên hiệp này hay không.
2. Chấm đỏ có nên bật thêm khi sắp hết tháng mà còn hộp, bánh chưa dùng hay không.
3. Chân dung Liên Chi chụp từ model `passby_085_085_085a`; ảnh nền vẽ cô mặc áo đỏ trắng thêu vàng, có thể khác model. Cần ảnh chụp trong game để so.
4. Túi Ngọc Lười (món mới 01/01/2027, tên do chủ dự án đặt, bán ở Ngự Các 2.000 linh thạch, dùng nhận 1.000 Ngọc Lười): lời dẫn đang là câu tạm của agent code "Một nghìn viên Ngọc Lười gói chung một túi, vì mở từng viên thì lười.", icon đang mượn tranh gốc client Bao Tiêu Dao Ngọc (túi lụa đỏ, ô 772 atlas jx2goods). Agent thiết kế viết lại lời dẫn và quyết có vẽ tranh riêng hay không.
