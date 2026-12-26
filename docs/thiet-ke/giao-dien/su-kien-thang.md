# Thiết kế giao diện: Sự kiện tháng

Chủ dự án giao ngày 26/12/2026. **Chờ duyệt.** Luật, số liệu, tên món ở [../su-kien-thang.md](../su-kien-thang.md); khung tấm hội thoại ở [npc.md](npc.md) mục 3; khuôn thẻ ở [the-gioi.md](the-gioi.md) mục 3, 4.

**Phạm vi:** chỉ chữ hiển thị và cách bày. Không đổi luật, ngưỡng, tỉ lệ. Chữ trong `{ }` đọc từ dữ liệu; {A}, {B}, {C} là tên ba loại bánh của tháng.

Mẫu ở `Art/_Example/su-kien/`:

| Tệp | Nội dung |
|---|---|
| `mockup/hoi-thoai-lien-chi.html` | **Mẫu bấm được**: đổi màn, tình huống, tháng; mở hộp, đổi, dùng, nhận quà chạy thử được |
| `mockup/ngang-*.jpg`, `nho-*.jpg`, `doc-*.jpg`, `pc-*.jpg` | Hội thoại ở bốn cỡ màn |
| `mockup/the-pc-*.jpg`, `the-ngang-*.jpg`, `the-doc-*.jpg` | Thẻ ở tab Hoạt động |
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
| 2 | Phúc Lộc Đầu Xuân | Đầu xuân ta viết câu đối tặng khắp phố. Nhà nào cũng treo ngược, bảo treo xuôi thì đọc ra chữ của ta. |
| 3 | Quốc Sắc Thiên Hương | Tháng này chế nước hoa. Ta xịt thử lên con chó đầu ngõ, giờ nó đi đâu cũng có ba con mèo theo tán. |
| 4 | Đại Lễ Pháo Hoa | Đại lễ pháo hoa, kinh thành lại giao thuốc nổ cho ta. Cả phố tự nhiên rủ nhau về quê thăm họ hàng. |
| 5 | Giải Nhiệt Ngày Hè | Trời nóng, ta nấu mười bát chè đãi khách. Nếm thử chín bát, còn một bát. Khách nhìn ta, ta nhìn bát. |
| 6 | Trở Về Tuổi Thơ | Gom đồ chơi cho trẻ con. Cái nào ta cũng phải chơi thử cho an toàn, bọn trẻ xếp hàng chờ ta từ mùng một. |
| 7 | Tuổi Học Trò | Mùa phượng nở, học trò viết lưu bút cho nhau. Cuốn của ta mười hai trang, trang nào cũng nhắc trả tiền mực. |
| 8 | Thất Tịch Cầu Duyên | Thất Tịch, Ngưu Lang Chức Nữ mỗi năm gặp một lần. Ta năm nào cũng gặp một người, là người tới đòi tiền nhà. |
| 9 | Vui Hội Đêm Trăng | Bánh trung thu thập cẩm đây! Mười món nhân, ta kể được sáu. Bốn món kia cắn trúng thì báo ta với. |
| 10 | Quốc Sắc Thiên Hương | Lại tới mùa nước hoa. Mẻ tháng ba nồng quá, ong đuổi ta ba dặm. Mẻ này dịu hơn, ong chỉ đi bộ theo. |
| 11 | Tôn Sư Trọng Đạo | Tháng nhớ ơn thầy. Ta gói quà biếu sư phụ, người gửi trả kèm lời phê: gói chưa vuông, làm lại. |
| 12 | Giáng Sinh An Lành | Thương nhân phương Tây gửi cây thông, dặn treo ngôi sao lên ngọn. Tối qua ta trèo lên treo, sáng nay mới xuống được. |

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

Nền `nen_hang`, ba cột cách 18 (cầm dọc xếp ba hàng). Mỗi bánh: tranh 44 viền màu phẩm, tên 14 đậm, số đã dùng 14 `#ffe6a8` bên phải, thanh cao 9 (nền `#0a0605`, viền `#5a4326`, ruột vàng `#a06c1c` tới `#ffd35a`), dòng nhỏ 12,5.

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

## 3. Thẻ Sự kiện tháng ở tab Hoạt động

- **Tab con** "Sự kiện tháng" đứng **đầu danh sách** vì là việc có hạn. Bảng vẫn mở mặc định ở Boss thế giới như cũ. Tab con thành chín nút: màn ngang giữ cao 34, cách 5 (vừa cột); **màn dọc đổi từ bốn sang ba nút một hàng, ba hàng**; máy tính giữ như cũ.
- **Ảnh nền** đổi theo tháng: `su_kien_<tháng hai chữ số>` (rộng 1024, cao khoảng 333), phủ kín bề ngang như các thẻ khác. Neo dọc 36%, riêng tháng 4, 5, 6, 10 là 40%, để dải mỏng ở màn ngang vẫn thấy mặt Liên Chi. Tên trên tranh: "Sự kiện tháng". Không gắn gì thêm lên tranh.

**Lời dẫn** đổi theo tháng: câu của tháng, một dấu cách, rồi câu chỉ dẫn dùng chung cho mọi tháng:

> Đi phó bản, chạy việc sư môn, ra chiến trường đều được nhét hộp quà. Mở hộp lấy nguyên liệu mang cho Liên Chi làm bánh, phần ăn thì khỏi ai làm hộ.

| Tháng | Câu của tháng |
|---|---|
| 1 | Cả giang hồ gác kiếm về gói bánh. Đại hiệp chém đứt sắt như chém bùn, cắt đòn bánh tét thì khoanh dày khoanh mỏng, bị mẹ mắng. |
| 2 | Ngày xuân gặp nhau không ai rút kiếm, chỉ rút hồng bao. Cao thủ khinh công năm nay trốn lì xì nhanh hơn trốn kẻ thù. |
| 3 | Kinh thành mở hội nước hoa, sát thủ thất nghiệp cả tháng. Nấp kỹ tới đâu thì cũng bị ngửi thấy từ đầu phố. |
| 4 | Pháo hoa nổ rợp trời, chưởng môn các phái ngồi xem rất trật tự. Chỉ có đội chữa cháy là chưa được ngồi. |
| 5 | Nóng tới mức Hỏa hệ xin nghỉ phép, Thủy hệ thì bị cả phố rủ đi chơi. Ai không có bạn hệ Thủy thì ăn chè. |
| 6 | Ngày của trẻ con, nên các đại hiệp sáu mươi tuổi xếp hàng nhận quà rất đúng giờ. Hỏi tuổi thì ai cũng khai lên tám. |
| 7 | Các phái cho đệ tử nghỉ hè. Đệ tử khóc vì xa bạn, sư phụ cũng khóc, nhưng quay mặt đi nên không rõ vì sao. |
| 8 | Đêm Thất Tịch, đôi nào có đôi thì đi ngắm sao. Ai lẻ bóng thì đi đánh quái, thành ra tháng này quái cũng không được yên. |
| 9 | Trăng tròn, bánh tròn, bụng cũng tròn. Khinh công cả giang hồ tháng này đồng loạt thấp đi một thước. |
| 10 | Hội nước hoa trở lại vì mẻ tháng ba bán ế, à không, vì được yêu mến. Cái Bang năm nay cũng cử người dự, đứng cuối gió. |
| 11 | Đệ tử các phái đua nhau tặng quà thầy. Sư phụ dặn không cần quà cáp, dặn xong thì đứng chờ ở cửa. |
| 12 | Ông lão áo đỏ từ phương Tây chui ống khói tặng quà. Ba phái đã bắt nhầm ông vì tưởng trộm, có phái bắt hai lần. |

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

**Chấm đỏ** ở tab con khi có quà {2.000} chờ nhận.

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

## 5. Tên và lời dẫn món (đề xuất, chờ duyệt riêng)

**Đề xuất giữ tên món của server**, vì tên bánh gắn với tên sự kiện và người chơi cũ nhận ra ngay; chỉ sửa 14 tên viết hoa chưa thống nhất. Phần hài để ở lời dẫn: 74 câu dưới đây thay câu "Dùng để chế tạo …" của server. Công dụng không mất, vì dòng `UseLine` của thẻ món đã nói đủ. Câu của server cũng có lỗi: Chè Sen ghi làm từ "Canh Tam Sắc, Canh Thập Cẩm", tháng 2 ghi "chê tạo", tháng 8 ghi "Uyên Ường".

| Khóa | Tên | Lời dẫn đề xuất |
|---|---|---|
| `hop_qua_su_kien` | Hộp Quà Sự Kiện | Hộp buộc nơ đỏ. Lắc nghe lọc xọc, đoán mãi không ra nên đành mở. |
| `tieu_dao_ngoc` | Tiêu Dao Ngọc | Ngọc của người thích rong chơi. Cầm vào là tự nhiên muốn xin nghỉ một hôm. |
| `skt_55` | Lá Dong | Lá to để gói bánh, lá nhỏ để cãi nhau xem ai gói đẹp hơn. |
| `skt_56` | Gạo Nếp *(sửa viết hoa)* | Ngâm một đêm cho mềm. Người thức canh thì mềm trước cả nếp. |
| `skt_57` | Đậu Xanh Thịt Heo | Nhân bánh ngon nhất, nên lần nào gói cũng thiếu một ít không rõ vì sao. |
| `skt_58` | Bánh Tét | Bánh dài một đòn, cắt mười khoanh. Khoanh giữa luôn có người xí trước. |
| `skt_59` | Bánh Chưng | Vuông vức bốn góc. Góc nào méo thì quay vào trong. |
| `skt_60` | Bánh Chưng Thập Cẩm | Nhân nhiều tới mức vỏ bánh chỉ còn mang tính nghi lễ. |
| `skt_74` | Trái Cây *(sửa viết hoa)* | Hái lúc sáng sớm, bày lúc trưa, đến chiều thì vơi một nửa. |
| `skt_75` | Bút Nghiên Giấy Mực | Đủ bộ của người hay chữ. Chữ có hay không thì bút không chịu trách nhiệm. |
| `skt_76` | Hồng Bao *(sửa viết hoa)* | Phong bao đỏ thắm. Đẹp nhất là lúc chưa biết bên trong có gì. |
| `skt_77` | Mâm Ngũ Quả | Năm loại quả cầu năm điều lành. Điều thứ sáu là đừng ai ăn vụng. |
| `skt_78` | Câu Đối Đỏ | Vế trên chúc phú quý, vế dưới nhắc trả nợ, đối nhau chan chát. |
| `skt_79` | Lì Xì Đại Cát | Dày cộp, mở ra là một lá thư khuyên chăm chỉ dài ba trang. |
| `skt_80` | Hổ Phách | Nhựa cây ngủ ngàn năm hóa ngọc. Đánh thức dậy để làm nước hoa, nó hơi dỗi. |
| `skt_81` | Túi Xạ Hương | Treo bên hông thơm ba dặm. Đi rình ai thì nhớ tháo ra. |
| `skt_82` | Phụng Huyết Hương | Hương quý nghe đồn từ phượng hoàng. Phượng hoàng nói không biết gì cả. |
| `skt_83` | Nước Hoa Khô | Khô mà vẫn gọi là nước hoa. Người bán giải thích rất lâu, không ai hiểu. |
| `skt_84` | Nước Hoa Tinh Chất | Một giọt thơm cả ngày. Lỡ tay hai giọt thì cả phố thơm cùng. |
| `skt_85` | Quốc Sắc Thiên Hương | Mùi hương nghiêng nước nghiêng thành. Người xịt thì nên đứng cho vững. |
| `skt_1` | Ngòi Pháo | Sợi dây ngắn quyết định bạn chạy nhanh cỡ nào. |
| `skt_2` | Ống Phóng | Ống tre thẳng tắp. Hướng lên trời, xin nhắc lại, hướng lên trời. |
| `skt_3` | Thuốc Nổ | Để xa bếp, xa đèn, và xa Liên Chi. |
| `skt_4` | Pháo Hoa Huy Hoàng | Nổ một tiếng, sáng cả góc trời, chó cả phố hưởng ứng. |
| `skt_5` | Pháo Hoa Rực Rỡ | Đủ bảy màu. Màu thứ tám là mặt người châm ngòi. |
| `skt_6` | Pháo Hoa Đại Lễ | Bắn lên rồng bay phượng múa. Tàn rơi xuống thì ai đứng dưới người ấy quét. |
| `skt_7` | Các Loại Đậu *(sửa viết hoa)* | Đỏ, xanh, đen, trắng đủ cả. Nhặt riêng từng loại là hình phạt của sư phụ. |
| `skt_8` | Đường Phèn | Tảng đường trong như ngọc. Từng có người mang đi cầm đồ, suýt được. |
| `skt_9` | Hạt Sen | Tâm sen thì đắng, hạt sen thì bùi, bóc vỏ thì mỏi tay. |
| `skt_10` | Chè Ba Màu *(sửa viết hoa)* | Ba màu ba tầng, khuấy một cái còn một màu. |
| `skt_11` | Chè Thập Cẩm | Có gì trong bếp là có trong bát. Bếp trưởng gọi đó là thập cẩm. |
| `skt_12` | Chè Sen | Thanh mát tới mức ăn xong quên luôn mình đang giận ai. |
| `skt_13` | Diều Giấy | Bay cao hay thấp nhờ gió, mắc cây thì nhờ bạn trèo. |
| `skt_14` | Con Quay | Quay tít không ngừng. Nhìn lâu thì người quay theo. |
| `skt_15` | Robot | Người sắt không rõ môn phái nào. Hỏi gì cũng chỉ kêu bíp. |
| `skt_16` | Hộp Đồ Chơi Nhỏ | Hộp nhỏ, đồ chơi nhỏ, tiếng giành nhau thì rất to. |
| `skt_17` | Hộp Đồ Chơi Lớn | Hộp to hơn để đỡ giành nhau. Giờ thì giành cái hộp. |
| `skt_18` | Thùng Đồ Chơi | Cả tuổi thơ trong một thùng. Nắp không đóng được nữa. |
| `skt_19` | Bút Mực | Viết chữ thì nhạt, dây ra áo thì đậm. |
| `skt_20` | Tập Vở | Trang đầu nắn nót, trang giữa ngoáy vội, trang cuối vẽ sư phụ. |
| `skt_21` | Hoa Phụng Hoàng | Nở đúng mùa thi. Đẹp thật, nhưng không ai có thời gian nhìn. |
| `skt_22` | Kỷ Yếu | Ghi lại thành tích cả năm. Phần thành tích ngủ gật được bỏ qua. |
| `skt_23` | Lưu Bút | Ai cũng hẹn mai sau gặp lại, nhất là người đang nợ mình tiền. |
| `skt_24` | Sổ Tay Kỷ Niệm | Kẹp một cánh phượng, hai bài thơ và một tờ giấy nhắc bài. |
| `skt_25` | Nước Mắt Chức Nữ | Khóc một năm một lần mà đầy cả bình. Đủ biết nhớ tới đâu. |
| `skt_26` | Đóa Hoa Ngưu Lang | Chàng hái tặng nàng, trâu ăn mất một nửa, nửa còn lại đây. |
| `skt_27` | Cầu Ô Thước | Quạ xếp thành cầu. Đi nhẹ thôi, con thứ ba hay nhột. |
| `skt_28` | Hộp Quà Ngưu Lang | Trong hộp có một bó hoa và mùi trâu thoang thoảng. |
| `skt_29` | Hộp Quà Chức Nữ | Khăn tự dệt, đường kim khít tới mức mở hộp mãi không ra. |
| `skt_30` | Hộp Quà Uyên Ương | Quà cho hai người. Một mình mở cũng được, hộp không hỏi. |
| `skt_31` | Bột Mì *(sửa viết hoa)* | Nhào thì dẻo, rắc thì bay, soi gương thì đã thành ông lão. |
| `skt_32` | Nhân Bánh | Ngọt vừa phải. Người nếm nói vậy sau thìa thứ mười hai. |
| `skt_33` | Nhân Bánh Thập Cẩm | Mười món trộn một. Công thức gia truyền, truyền tới đời này thì thiếu vài dòng. |
| `skt_34` | Bánh Trung Thu *(sửa viết hoa)* | Tròn như trăng. Cắn một miếng là trăng khuyết. |
| `skt_35` | Bánh Đặc Biệt *(sửa viết hoa)* | Đặc biệt chỗ nào thì thợ làm bánh xin giữ bí mật, vì chính họ cũng quên. |
| `skt_36` | Bánh Thập Cẩm *(sửa viết hoa)* | Cắt tám miếng cho công bằng. Miếng có trứng muối thì hết công bằng. |
| `skt_37` | Xạ Hương *(sửa viết hoa)* | Quý như vàng, thơm như vàng mà biết thơm. |
| `skt_38` | Túi Thơm | Thêu uyên ương, người mua nhìn ra vịt, người thêu im lặng. |
| `skt_39` | Túi Thơm Đặc Biệt | Đặc biệt vì khâu hai lớp. Lớp ngoài để thơm, lớp trong để giấu tiền. |
| `skt_40` | Nước Hoa Thường *(sửa viết hoa)* | Thơm bình thường, giá bình thường, chỉ người khen là bất thường. |
| `skt_41` | Nước Hoa Khô | Lại khô. Mẻ này người bán đã thôi giải thích. |
| `skt_42` | Nước Hoa Nồng Nàn | Nồng nàn tới mức người chưa tới, mùi đã vào chào trước. |
| `skt_43` | Túi Quà | Túi rỗng rất đẹp. Đẹp tới mức người ta quên bỏ quà vào. |
| `skt_44` | Giấy Bạc | Lấp lánh như bạc, xài như giấy, đừng mang ra tiệm cầm đồ. |
| `skt_45` | Thiệp Tôn Sư | Viết lời cảm ơn thầy. Thầy đọc xong khoanh ba lỗi chính tả. |
| `skt_46` | Hộp Quà Bạc | Biếu sư phụ để tỏ lòng thành. Sư phụ hỏi luôn bài tập đâu. |
| `skt_47` | Hộp Quà Bạch Kim | Sáng loáng, soi gương được. Sư phụ dùng để xem ai ngủ gật phía sau. |
| `skt_48` | Hộp Quà Tôn Sư *(sửa viết hoa)* | Gói bằng cả tấm lòng, buộc bằng dây thừng luyện công. |
| `skt_49` | Cây Thông Giáo Hội *(sửa viết hoa)* | Đi thuyền từ phương Tây sang. Say sóng nên rụng mất ít lá. |
| `skt_50` | Vật Trang Trí | Quả cầu xanh đỏ đủ màu. Đừng cắn, đã có người thử. |
| `skt_51` | Ngôi Sao Giáng Sinh | Sáng nhất trên ngọn cây. Muốn treo thì phải hỏi ai biết khinh công. |
| `skt_52` | Cây Thông An Lành | Đặt cạnh cửa cầu bình an. Vướng lối đi, nhưng vướng một cách an lành. |
| `skt_53` | Cây Thông Ấm Áp *(sửa viết hoa)* | Đứng gần thấy ấm. Đứng gần quá thì xem lại, nến đang cháy. |
| `skt_54` | Cây Thông Giáng Sinh | Đủ đèn, đủ sao, đủ quà dưới gốc. Mỗi việc dọn là chưa có người nhận. |

## 6. Chưa chốt

1. Duyệt lời dẫn món ở mục 5. Chưa duyệt thì agent code giữ chữ server.
2. Tranh đầu của Boss, Tàng Kiếm, Chiến trường và năm phó bản có vẽ lại cùng kiểu tiên hiệp này hay không.
3. Chấm đỏ có nên bật thêm khi sắp hết tháng mà còn hộp, bánh chưa dùng hay không.
4. Chân dung Liên Chi chụp từ model `passby_085_085_085a`; ảnh nền vẽ cô mặc áo đỏ trắng thêu vàng, có thể khác model. Cần ảnh chụp trong game để so.
