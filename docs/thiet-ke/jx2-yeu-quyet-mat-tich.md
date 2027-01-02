# Yếu Quyết và Mật Tịch trong JX2 (tài liệu tham khảo)

Tài liệu này ghi lại toàn bộ Yếu Quyết (quyết yếu, 诀要), Mật Tịch (秘籍) và các cuốn võ công liên quan trong source JX2 offline (bản Shiina Eopi 2022), để làm đầu vào cho việc thiết kế lại hệ thống Mật Tịch / Yếu Quyết của Lạc Hà Kiếm Ký. Số liệu đọc trực tiếp từ bảng và script của server; chỗ nào là suy luận thì ghi rõ "suy luận". Viết ngày 22/12/2026.

Dữ liệu máy đọc được nằm ở `~/personal/jx2-assets/catalog/rules/`:

- `yeu_quyet.tsv`: mỗi dòng một yếu quyết (415 dòng).
- `yeu_quyet_hieu_ung.tsv`: mỗi dòng một hiệu ứng của một yếu quyết (866 dòng), đủ mọi cột số.
- `mat_tich.tsv`: mỗi dòng một cuốn mật tịch (227 dòng).

Script trích: `python3 -I ~/personal/jx2-assets/tools/rules/yeu_quyet.py` (thêm `--md <tệp>` để in lại các bảng ở mục 5).

## 1. Cách tìm trong source

### 1.1 Bẫy mã chữ

Bản Việt hóa lưu chữ Việt theo TCVN3 (ABC), mỗi chữ một byte; chữ Hán lưu theo GBK. Vì vậy tìm bằng chuỗi UTF-8 sẽ không ra gì, và một phiên trước đã kết luận nhầm là "không có yếu quyết" vì lỗi này. Phải tìm theo byte đã mã hóa:

| Chữ cần tìm | Byte | Ghi chú |
|---|---|---|
| Quyết | `b"Quy\xd5t"` | TCVN3 |
| Yếu | `b"Y\xd5u"` | TCVN3 |
| phụ lục | `b"ph\xf4 l\xf4c"` | TCVN3 |
| Mật tịch | `b"M\xcbt t\xdech"` | TCVN3 |
| 要诀 / 诀要 | `'要诀'.encode('gbk')` = `d2aa bef7` | GBK; comment trong script dùng 诀要, 决要 |
| 秘籍 | `'秘籍'.encode('gbk')` = `c3d8 bcae` | GBK |

Mỗi ô trong bảng có thể là TCVN3 hoặc GBK, nên giải mã từng ô bằng các hàm trong `~/personal/jx2-assets/tools/rules/common.py`: `smart(bytes)` tự nhận mã, `tcvn(bytes)` ép TCVN3, `rows(path)` đọc cả bảng tab và giải mã từng ô. Thư mục script có tên chữ Hán (ví dụ `中原一区/汴京/npc/行脚商人.lua`), nên dùng `os.walk` trên bytes và mở bằng đường dẫn mã hóa GBK. Khi grep trên shell thì luôn dùng `grep -a`.

```python
import sys; sys.path.insert(0, '/home/tuanpham/personal/jx2-assets/tools/rules')
from common import rows, smart, find, h
jue = rows(find('\\settings\\item\\jue.txt')[0])          # bảng đã giải mã
path = '中原一区/汴京/npc/行脚商人.lua'.encode('gbk')      # đường dẫn script có chữ Hán
```

### 1.2 Tệp nào chứa gì

Bảng của server nằm ở `~/personal/jx2offline_tuan/extract/server/pak_settings_s/<mã băm>.txt` (bung từ `settings_s.pak`) và ở thư mục rời `settings/`. Bản client nằm ở `~/personal/jx2-assets/raw/{settings,settings_c,update_c,shiina}/<mã băm>.txt`. Mã băm tính bằng `common.h('\\settings\\...')`, và `common.find(...)` trả mọi bản sao.

| Đường dẫn engine | Mã băm | Nội dung |
|---|---|---|
| `\settings\item\jue.txt` | `c1fce4ea` | 415 yếu quyết, vật phẩm 2/6/id. Cột 7 là số thứ tự (bằng id phụ lục), cột 9 là id chiêu dùng để loại trừ, cột 20 là mô tả, cột 27 là hệ phái (route) |
| `\settings\item\AddendaAttribute.txt` | `3e7137d4` | Tác dụng của từng yếu quyết theo id: mô tả có chỗ điền số, loại dòng hỗ trợ (`Type`), tối đa 10 hiệu ứng |
| `\settings\item\AddendaSfx.txt` | `faccccb4` | Hiệu ứng hình kèm 4 thuộc tính của yếu quyết |
| `\settings\item\book.txt` | `71b37447` | 227 mật tịch (0/107 và 0/112) |
| `\settings\item\book_level_up.txt` | `6399c573` | Điểm tu luyện cần cho từng cấp 2–99, theo id mật tịch |
| `\settings\item\book_quality.txt` | `2f291eee` | Phẩm chất 0–9 → xác suất 0, 1, 2, 3 |
| `\settings\item\book_addenda_quality.txt` | `fa4025ee` | Phẩm chất → xác suất tăng phụ lục |
| `\settings\item\book_skill_rate.txt` | `50718081` | Phẩm chất → xác suất (chiêu mật tịch) |
| `\settings\item\book_appendix.txt` | `f928bd86` | Thuộc tính Chân Võ Mật Tịch theo hệ phái |
| `\settings\goods.txt` | `52ef96d7` | Giá tham chiếu của yếu quyết (dòng 3154–4430) |
| `\settings\buysell.txt` | `71f71778` | Cửa hàng NPC, mỗi dòng một cửa hàng |
| `\settings\item\equip_shop\equip_shop.txt`, `_goods.txt`, `_exchange.txt` | `dac15156`, `8a31ed02`, `2bdf6c67` | Cửa hành Âm Thế Yếu Quyết và giá đổi |
| chuỗi giao diện client | `f02991fb` | `LOC_G_ITEM_42`–`48`: dòng tooltip của mật tịch |

Script liên quan (thư mục `extract/server/script/`):

| Script | Việc |
|---|---|
| `item/addenda.lua` | Dùng yếu quyết: gọi `InsertAddenda(id)` để khảm vào mật tịch đang mang |
| `item/item_billing/nvwajingshi.lua`, `wuhenshui.lua` | Nữ Oa Tinh Thạch (2/1/504) tháo yếu quyết về túi, Vô Ngấn Thủy (2/1/503) tháo và hủy |
| `item/item_billing/xiuzhenyaojue.lua` | Tu Chân Yếu Quyết (2/0/554), cộng 1.000 điểm tu luyện |
| `中原一区/汴京/npc/行脚商人.lua` (cùng bảng ở 襄阳, 成都) | Hành Cước Thương Nhân đổi Lệnh bài sư môn lấy yếu quyết; chứa danh sách phổ thông và hiếm |
| `中原一区/汴京/npc/野叟.lua` | Dã Tẩu tháo yếu quyết miễn phí 5 lần (sự kiện 2008, menu đã tắt) |
| `item/moon_rabbit_task_jue.lua` | Túi bí kiếp môn phái (2/0/607–613) |
| `ksgvn/define/define_item.lua`, `ksgvn/item/item_ruong_yeuquyet.lua`, `ksgvn/functions/book_functions.lua`, `ksgvn/award_types/award_item.lua` | Phần Shiina thêm: rương trọn bộ yếu quyết, mật tịch theo hệ phái, `SetBookInfo` |
| `online/viet_event/...`, `online/qixi06/...`, `vng/...` | Sự kiện phát yếu quyết (mục 4) |

### 1.3 Phiên bản bảng

Bảng trong pak của server và bảng rời `settings/item/` có cùng nội dung (chỉ khác dòng tiêu đề), nên tài liệu dùng bản server. Bản client `update_c` lệch ở 12 yếu quyết: 19 (Vô Ảnh Cước: 140, 90 thành 220, 220), 62 (Nguyệt Thực Khúc thêm chiêu 2740, 2741), 292 (lặp lại một hiệu ứng), 100 (Huyền Vũ Kiếm Trận: 648 thành 630), 290 (Tinh-Nga My Phật Ý: tỉ lệ 20 thành 50), 311 (Định-Chân Võ Thất Tiệt Kiếm: tỉ lệ 40 thành 35), còn lại chỉ khác tên. Cột `khac_ban_client` trong `yeu_quyet.tsv` ghi chi tiết.

## 2. Cơ chế Mật Tịch và Yếu Quyết

### 2.1 Hai loại vật phẩm

Mật tịch là trang bị: 0/107/id mang ở ô mật tịch (ô trang bị số 11 trong script), còn 0/112/id là mật tịch mở rộng (Trấn phái, Lăng Ba Vi Bộ, Tiêu Dao), nhiều khả năng mang ở ô "Mật tịch phụ" mà giao diện có (suy luận). Yếu quyết là vật phẩm 2/6/id, loại hiển thị "Quyết Yếu", nặng 1, giá 1, không xếp chồng, giao dịch được, cấp vật phẩm 7. Mỗi yếu quyết thuộc đúng một hệ phái (cột 27 của `jue.txt`) và gắn với một chiêu của hệ phái đó.

Tooltip mật tịch trên client có các dòng: "Tâm pháp võ công %s lĩnh hội được %d thành", "Luyện:", "Bảng phụ lục:", rồi bốn dòng hỗ trợ "Công kích ngoại công chủ động tăng", "Công kích nội công chủ động tăng", "Hỗ trợ tấn công tăng", "Hỗ trợ phòng ngự tăng".

### 2.2 Khảm và tháo

Người chơi nhấn chuột phải vào yếu quyết, script `addenda.lua` gọi `InsertAddenda(id)` và engine dán yếu quyết vào một trang phụ lục còn trống của mật tịch đang mang. Mật tịch bị khóa trả mã -2, yếu quyết bị khóa trả mã -3; hết trang thì client báo "Bí kíp đã có phụ lục, không thể dán thêm nữa!", thành công thì báo "Bạn đã ép %s vào phụ lục của mật tịch". Một cuốn có tối đa 4 trang: mọi script chỉ đọc `GetBookAddendarName(0..3)`, và comment ở Dã Tẩu ghi "最多只有四张诀要" (tối đa bốn yếu quyết).

Yếu quyết đã khảm không tự tháo được. Có ba cách:

- Nữ Oa Tinh Thạch (2/1/504): chọn một trang, yếu quyết về túi.
- Vô Ngấn Thủy (2/1/503): chọn một trang, yếu quyết bị hủy.
- Dã Tẩu: tháo cả bốn miễn phí, mỗi người 5 lần, chỉ trong sự kiện tháng 4/2008; menu này đã bị comment trong script hiện tại.

### 2.3 Số trang phụ lục

Số trang không cố định theo cuốn. Ba bảng phẩm chất gợi ra cách gieo (suy luận, engine không đọc được):

| Phẩm chất | `book_quality`: xác suất 0 / 1 / 2 / 3 | `book_addenda_quality`: xác suất tăng phụ lục | `book_skill_rate`: xác suất |
|---|---|---|---|
| 0 | 85 / 15 / 0 / 0 | 0 | 80 |
| 1 | 75 / 25 / 0 / 0 | 5 | 85 |
| 2 | 55 / 45 / 0 / 0 | 10 | 85 |
| 3 | 45 / 55 / 0 / 0 | 15 | 90 |
| 4 | 35 / 65 / 0 / 0 | 25 | 90 |
| 5 | 30 / 65 / 5 / 0 | 30 | 95 |
| 6 | 20 / 75 / 5 / 0 | 30 | 100 |
| 7 | 10 / 80 / 10 / 0 | 30 | 100 |
| 8 | 0 / 80 / 20 / 0 | 30 | 100 |
| 9 | 0 / 60 / 30 / 10 | 30 | 100 |

**Đã sai, xem mục 2.10.** Cách đọc cũ (suy luận) là: `book_quality` cho số trang phụ lục lúc cuốn sinh ra, `book_addenda_quality` là xác suất mở thêm một trang ở mỗi cấp lớn khi tu luyện, `book_skill_rate` là xác suất chiêu mật tịch lên một "thành" ở mỗi cấp lớn. Mỗi cuốn có đúng 10 cấp lớn (cấp 10, 20, …, 90 và 99, mục 2.5), khớp với thang "lĩnh hội 1–10 thành" của tooltip. Cột 25 của `book.txt` ("Phẩm chất mật tịch kỹ năng") ghi khoảng như `0;60`; có thể phẩm chất lấy ngẫu nhiên trong khoảng rồi chia 10 (suy luận).

Phần Shiina và VNG đặt thẳng số trang khi phát thưởng: `SetBookInfo(vật phẩm, cấp chiêu, số trang, dòng 1, dòng 2, dòng 3, dòng 4)`. Shiina kẹp số trang trong khoảng `BOOK_PHU_LUC_MIN = 2` đến `BOOK_PHU_LUC_MAX = 4`; quà "mật tịch siêu cấp" của VNG cho 3 trang.

### 2.4 Loại trừ và giới hạn hệ phái

Cột 9 của `jue.txt` có tiêu đề "id kỹ năng (dùng phán đoán loại trừ)": hai yếu quyết cùng id chiêu không khảm chung một cuốn. Vì vậy với mỗi chiêu chỉ chọn được một trong bản cổ điển và các bản Âm Thế của chiêu đó (ví dụ 131 Cung Pháp quyết, 330 Tấn-Dương Gia Cung Pháp, 331 Sinh-Dương Gia Cung Pháp cùng chiêu 734). Script `addenda.lua` có thêm bảng `tTab` chặn bốn cặp và báo "Mật tịch đã có yếu quyết … rồi, không thể ép yếu quyết cùng loại", nhưng id trong bảng không khớp tên (cặp 7 và 20 ghi tên Thất Bảo Chiếu quyết và Tấn-Thất Bảo Chiếu Pháp, trong khi hai cuốn đó là 11 và 278), nên bảng này là bản cũ viết sai id; luật loại trừ thật nằm ở cột 9 do engine xét (suy luận).

Cột 27 ("Lưu phái … không điền hoặc nhỏ hơn 0 đều có thể tải") giới hạn hệ phái được khảm; cả 415 yếu quyết đều có hệ phái. Ngoài ra mỗi hiệu ứng chỉ gắn vào các id chiêu ghi trong `AddendaAttribute.txt`, nên dù khảm được cũng chỉ có tác dụng khi dùng đúng chiêu đó. Bộ chiêu có cả chiêu con (đạn, "chiêu" phụ), ví dụ Trảm Ma Đao quyết gắn vào 24 và 161.

### 2.5 Tu luyện mật tịch

Mật tịch có cấp 1–99. Điểm cần cho mỗi cấp nằm ở `book_level_up.txt`; các cấp 10, 20, …, 90 và 99 tốn gấp 10 lần một cấp thường. Tổng điểm từ cấp 1 lên 99:

| Mật tịch | Một cấp thường | Tổng tới cấp 99 |
|---|---|---|
| Sư môn sơ cấp (cấp đeo 45) | 100 | 18.800 |
| Sư môn trung cấp, Chân Quyển, Cao cấp, Siêu cấp, Bí Điển | 150 | 28.200 |
| Trấn phái (0/112) | 200 tăng dần tới 400 | 50.700 |
| Lăng Ba Vi Bộ | 200 | 37.600 |
| Lăng Ba Vi Bộ toàn tập | 200 tăng dần | 115.400 |
| Mật tịch phổ thông rơi từ quái | 1 đến 100 | 147 đến 18.800 |

Nguồn điểm là Tu Chân Yếu Quyết (2/0/554, 1.000 điểm; cửa hàng xu bán 15 xu) và Mảnh Tu Chân Yếu Quyết (2/1/30315, 50 điểm). Theo hướng dẫn trong game, tu luyện là tọa thiền đứng yên, mỗi lần luyện một cuốn, tháo cuốn ra là ngắt; giao diện còn có Nhân Sâm (Tiểu, Đại, Ngàn Năm) để tăng tốc và cho thú nuôi, bạn đồng hành luyện thay.

### 2.6 Bốn dòng hỗ trợ và công thức hiệu lực

Mỗi yếu quyết có cột `Type` trong `AddendaAttribute.txt` chọn một trong bốn dòng hỗ trợ của mật tịch:

| `Type` | Dòng hỗ trợ của mật tịch | Số yếu quyết |
|---|---|---|
| 1 | Công kích ngoại công chủ động | 113 |
| 2 | Công kích nội công chủ động | 63 |
| 3 | Hỗ trợ tấn công | 135 |
| 4 | Hỗ trợ phòng ngự | 104 |

Hiệu lực thật của yếu quyết bằng số gốc nhân với phần trăm dòng hỗ trợ tương ứng của cuốn đang mang. Bằng chứng nằm ở mô tả vật phẩm: các yếu quyết hệ phái mới ghi "[75]% x Mật tịch Ngoại công tăng công kích", "[15]% x tăng hỗ trợ mật tịch phòng ngự", còn yếu quyết Âm Thế ghi "Giá trị nổi bật chịu ảnh hưởng của độ tu luyện mật tịch". Số trong ngoặc trùng đúng số trong `AddendaAttribute.txt`, nên công thức là:

> hiệu lực = số gốc × S / 100, với S là phần trăm của dòng hỗ trợ ghi trong `Type`.

Không phải số nào cũng nhân. Mỗi hiệu ứng có ba cờ `Value*Fixup`, `Rate*Fixup`, `Time*Fixup`:

| Giá trị cờ | Nghĩa |
|---|---|
| trống hoặc 0 | Số này nhân theo dòng hỗ trợ |
| 1 | Số này cố định |
| 2 (chỉ ở `Value`) | Số gói hai phần: 16 bit cao là tham số cố định, 16 bit thấp là trị số được nhân. Ví dụ 2293775 = 35 × 65536 + 15, nghĩa là "khi sinh lực dưới 35%, phòng ngự tăng 15%"; mô tả viết `[=Value1-2293760]` để in phần thấp |

Ví dụ Vô Thường Côn quyết có `Value1 = 40` cờ 1 và `Rate1 = 75` cờ trống, nên mô tả in "tỷ lệ [=Rate1]% di chuyển tăng 40%": tỉ lệ kích hoạt nhân theo mật tịch, còn mức tăng 40% cố định. Trong bảng ở mục 5, số có dấu * là số nhân theo mật tịch.

**Đã đọc được, xem mục 2.10** (cột 8, 10, 12, 14 là khởi điểm, cột 9, 11, 13, 15 là bậc tăng trưởng, ngược với giả thuyết dưới). Các bằng chứng cũ (suy luận, giữ lại để đối chiếu):

- `book.txt` có bốn cặp cột cho bốn dòng: cột 8/10/12/14 ("Thêm công kích …: nhỏ nhất; lớn nhất") và cột 9/11/13/15 ("Tầng thứ"). Ví dụ Kim Cang Phục Ma kinh là ngoại công 60;120 và 30;50, nội công 10;20 và 0;10, hỗ trợ công 30;60 và 20;30, hỗ trợ phòng 40;80 và 20;40.
- Quà "mật tịch siêu cấp" của VNG (phát cuốn Chân Quyển 204–223, script `online/viet_event/top_server/head_top.lua` và vài script `vng/`) gọi `SetBookInfo(…, 3, 1, 20, 20, 20)` cho hệ nội công và `(…, 3, 20, 1, 20, 20)` cho hệ ngoại công. Các cuốn Chân Quyển siêu cấp trong `book.txt` ghi đúng 200;200 cho dòng chính và 10;10 cho dòng phụ, tức gấp 10 lần bộ số 20 và 1. Vậy cột 8/10/12/14 nhiều khả năng là tốc độ tăng trưởng nhân 10, còn cột 9/11/13/15 là giá trị khởi điểm (phần trăm lúc cấp 1).
- Shiina khi phát mật tịch thưởng thì đặt bốn số này trực tiếp, số trên 25 được gieo lùi ngẫu nhiên tới 4 đơn vị, và dòng công không hợp với hệ phái bị ép về 1.
- `mat-tich.md` hiện tại cũng ghi bộ "1, 20, 20, 20" theo VL2 và nhắc tới "mức hỗ trợ 100%". Nếu mỗi cấp cộng `tăng trưởng / 20` phần trăm thì tăng trưởng 20 cho thêm khoảng 99% sau 99 cấp, cộng khởi điểm 30–50% là S khoảng 130–150% ở cấp tối đa. Đây chỉ là giả thuyết để thử, chưa kiểm được.

### 2.7 Ý nghĩa các cột của `AddendaAttribute.txt`

Mỗi dòng có `ID`, `Disc` (mô tả có chỗ điền số), `Type`, rồi tối đa 10 nhóm cột hiệu ứng: `SkillID`, `SrcSkillID` (chỉ nhóm 1), `Magic`, `Target`, `Value`, `ValueFixup`, `Rate`, `RateFixup`, `Time`, `TimeFixup`, `WhenEffect`, `Requirement`.

| Cột | Giá trị gặp | Nghĩa |
|---|---|---|
| `SkillID` | id chiêu | Chiêu nhận hiệu ứng; một yếu quyết thường gắn cả chiêu chính và chiêu con |
| `SrcSkillID1` | id chiêu | Chiêu gốc khi hiệu ứng gắn vào chiêu con (ví dụ 20 Long Trảo Thủ: hiệu ứng ở 192, gốc 43) |
| `Magic` | tên thuộc tính `state_*`, `imme_*` | Thuộc tính trạng thái của engine, cùng bộ tên với chiêu và trang bị |
| `Target` | 0, 1, 5 | 0 bản thân, 1 mục tiêu của chiêu (đối phương, hoặc đồng đội với chiêu hỗ trợ), 5 vật triệu hồi (cương thi, oan hồn) |
| `Value`, `Rate` | số, `Rate` -1 | Trị số và tỉ lệ kích hoạt (phần trăm). `Rate` -1 là không gieo riêng, kích khi trong cùng lần xét đã có hiệu ứng trước nó kích (engine, mục 2.11) |
| `Time` | số khung, -1, -2, -3 | Số khung, 18 khung là 1 giây; -3 vĩnh viễn (bị động), -1 theo trạng thái của chiêu trên người nhận (engine gỡ cùng trạng thái của chiêu, mục 2.11), -2 khi điều kiện còn (ví dụ đang cầm thuẫn). Khi `WhenEffect = 0` và thuộc tính sửa chiêu (tầm đạn, thời gian duy trì) thì `Time` là tham số kỹ thuật, không phải thời lượng (suy luận) |
| `WhenEffect` | 0–11 | Lúc kích hoạt, xem bảng dưới |
| `Requirement` | `state_confusion` | Điều kiện trên mục tiêu; chỉ một chỗ dùng (Câu Hồn Tĩnh: mục tiêu đang hỗn loạn) |

| `WhenEffect` | Số hiệu ứng | Nghĩa (suy luận từ mô tả) |
|---|---|---|
| 8 | 238 | Bị động thường trực khi mang mật tịch |
| 1 | 422 | Khi chiêu tác dụng (đánh trúng, hoặc buff áp lên) |
| 0 | 140 | Khi bắt đầu thi triển, gồm cả sửa thuộc tính chiêu (tầm, thời gian, nội lực tiêu hao) |
| 2 | 12 | Sau khi thi triển xong |
| 5 | 12 | Khi chiêu bị ngắt (khúc đàn bị chặn) |
| 6 | 6 | Bị đánh trong lúc đang xuất chiêu |
| 7 | 16 | Khi bị tấn công, chỉ khi người mang đang có trạng thái của chiêu gắn (engine, mục 2.11) |
| 9 | 12 | Khi trạng thái của chiêu áp lên mục tiêu |
| 10 | 7 | Áp lên vật triệu hồi |
| 11 | 1 | Đặc biệt (Hóa-Lục Khí Hóa Ngọc Công tự trừ nội lực) |

Chỗ điền số trong `Disc` có các dạng `[=Value1]`, `[=Rate1]`, `[=Time1]`, `[=Value1/18]` (đổi khung ra giây), `[=Value2-589824]` (lấy phần thấp của số gói), `[=Value1>]` và `[=Value3*4]`.

Một số yếu quyết đổi hẳn chiêu: cặp thuộc tính `state_skill_convert_from_1` / `state_skill_convert_to_1` mang số gói (16 bit cao là id chiêu), ví dụ 262 Hóa-Trảm Ma Đao Pháp đổi chiêu 24 thành chiêu 30208 "Trảm Ma Đao Pháp (Xua tan Yếu Quyết mới)", 338 Chú-Thi Bộc Đại Pháp đổi sang bản "không nổ thi".

### 2.8 Các lớp yếu quyết

| Lớp | Id | Số cuốn | Đặc điểm |
|---|---|---|---|
| Cổ điển phổ thông | 1–166 | 141 | 14 hệ phái gốc. Hành Cước Thương Nhân xếp vào bảng phổ thông |
| Cổ điển hiếm | 5–168 | 27 | Hai cuốn mỗi hệ phái (Đường Môn một cuốn). Hành Cước xếp vào bảng 稀世诀要, tỉ lệ ra rất thấp |
| Hệ phái mới | 169–240, 382–402 | 93 | Côn Lôn Thiên Sư, Minh Giáo ba hệ, Thúy Yên hai hệ, Đường Môn Nhậm Hiệp, Côn Lôn Kiếm Tôn. Mô tả vật phẩm ghi sẵn "[số] x Mật tịch …" |
| Âm Thế cấp thấp, trung, cao | 262–381, 403–415 | 44, 44, 45 | Tên có tiền tố một chữ (Hóa-, Phá-, Tấn-, Ngự-, Ngưng-, Triển-, Sinh-, Định-…), sáu cuốn mỗi hệ phái (Kiếm Tôn bảy). Cùng id chiêu với cuốn cổ điển nên loại trừ nhau. Đổi ở Cửa hành Âm Thế Yếu Quyết |
| Bản trùng | 241–261 | 21 | Bản sao của 382–402 nhưng trống cột 9 (id chiêu loại trừ), không nguồn nào phát; nên bỏ qua |

Yếu quyết hiếm và Âm Thế cấp cao thường là hiệu ứng mạnh: tăng tỉ lệ xuất chiêu, đổi cơ chế chiêu, tăng sát thương theo phần trăm. Yếu quyết phổ thông phần lớn là hỗ trợ nhỏ: thêm một ít sát thương, giảm thời gian giãn cách, giảm phòng ngự mục tiêu vài giây.

### 2.10 Công thức đọc từ binary server (22/12/2026)

Binary `SO2GameSvrD` nén UPX nhưng đã xóa chữ ký "UPX!", nên `upx -d` từ chối; bung từng khối LZMA bằng Python ra ELF còn khung rbp và tên C++ một phần, rồi dịch ngược 23 hàm. Bản dịch ngược, script bung và bảng phân bố cấp 99 của 180 cuốn ở `~/personal/jx2-assets/catalog/rules/mat_tich/` (`asm/`, `unpack_gs.py`, `mat_tich_cap99.py`, `mat_tich_cap99.tsv`). Game dùng các công thức này ở `Assets/Game/Core/Data/Jx2Books.cs`.

- **Sinh cuốn** (hàm 77c9da, cấp 1, thành 0): mỗi ô "a;b" của cột 8 tới 17 cho `floor((a + rand(b − a)) / 10)`, `rand(n)` từ 0 tới n − 1 nên cận trên không bao giờ đạt; ô một số hoặc a > b thì b = a. Cột 8, 10, 12, 14 là S khởi điểm (phần trăm) của bốn dòng, cột 9, 11, 13, 15 là bậc tăng trưởng T (0 tới 9), cột 16 là số trang lúc sinh (kẹp 4), cột 17 là bậc phụ lục A, cột 25 là phẩm chất chiêu Q (ô một số giữ nguyên số đó).
- **Lên cấp** (hàm 79600c, 98 lần từ cấp 1 lên 99): mỗi dòng cộng d ∈ {0, 1, 2, 3} theo hàng `book_quality[min(9, T + k)]`, S là một byte kẹp 255; xác suất phần nghìn `book_addenda_quality[min(9, A + k)]` thêm một trang khi còn dưới 4 (mọi cấp, không chỉ cấp lớn); cấp chia hết cho 10 hoặc bằng 99 thì xác suất `book_skill_rate[min(9, Q)]` để thành +1, tối đa 10. Mức tăng trung bình mỗi cấp: T0 0,15, T1 0,25, T2 0,45, T3 0,55, T4 0,65, T5 0,75, T6 0,85, T7 1,0, T8 1,2, T9 1,5.
- **Luyện dư tu vi** (k = 1): lúc vừa đủ một cấp mà phần tu vi đã nhập còn hơn gấp đôi điểm của cấp đó thì cấp đó tốn gấp đôi, mọi bậc +1. Game làm thành nút Luyện kỹ do người chơi bật (trang duyệt "Duyệt Mật Tịch JX2").
- **Tu vi** (Popur, `player_setting.ini` mục [Popur]): cứ 10 phút cộng `6 + 1 × floor(cấp / 5)` (nhân hệ số script đặt), trần `100 + 5000 × cấp`. Tu Chân Yếu Quyết gọi `ModifyPopur(1000)`, tức cộng tu vi.
- **Tọa thiền**: mỗi nhịp tu vi −1, điểm của cuốn +1. Nhịp cách nhau `floor(18 × T / m) + 2` khung, m là hệ số nhân sâm (Tiểu ×2, Đại ×4, mỗi quả 4 giờ, chỉ trừ khi đang ngồi); bản offline đặt `TimeUsePerPoint = 0` nên chạy mỗi khung một điểm (18 điểm mỗi giây, nhân sâm vô dụng), code mặc định T = 10. Cấp lớn phải nhập đủ điểm một lần. Game theo mặc định engine (chủ dự án chọn), rồi ngày 30/12/2026 chủ dự án giảm thời gian luyện còn một nửa, cùng ngày giảm thêm 40%: mỗi điểm mất 0,3 lần thời gian engine (trước là 0,5). Ngày 02/01/2027 chủ dự án tăng tốc độ luyện thêm 30%, thời gian mỗi điểm chia 1,3, rồi cùng ngày tăng gấp 3 lần hai lượt (`Jx2Books.MEDITATE_K` = 0,3 / 1,3 / 9, khoảng 0,026): không nhân sâm khoảng 0,26 giây một điểm, Tiểu Nhân sâm khoảng 0,13 giây, Đại Nhân sâm khoảng 0,07 giây; ủy thác luyện mật tịch dùng cùng tốc độ, luyện tầng Chân Võ không đổi.
- **Hiệu lực yếu quyết** (hàm 8682da): `S' = S[Type] + B`, B là tổng `state_add_book_attribute_value` (dòng đồ "Hỗ trợ mật tịch +X%", danh hiệu, ngọc), không kẹp; `hiệu lực = trunc(V × S' / 100)`. Cờ trị số: 0 nhân, 1 cố định, 2 16 bit cao cố định 16 bit thấp nhân. Rate nhân khi cờ 0 và Rate ≠ −1, Rate trống coi là 100. Time chỉ nhân khi cờ 0 và Time > 0. Bỏ qua cả yếu quyết khi nhân vật chưa học chiêu nó gắn vào; chỉ áp cho cuốn 0/107 ở ô 11.
- **Luật khảm** (hàm 796a0e): trùng yếu quyết đã khảm; mật tịch khóa; yếu quyết khóa; trùng cột 9 của `jue.txt` với một trang khác; hệ phái của yếu quyết khác hệ phái nhân vật (suy luận mạnh); hết trang.
- **Nguồn sách sư môn**: chỉ đại sự kiện sư môn (`task/tasklink/factiontasklink_temp.lua`): từ cấp 50, 3% mỗi việc sư môn nhận đại sự kiện, mỗi tuần một lần, làm 10 việc mà chưa ra thì tuần sau chắc có; xong thì 12,5% ra cuốn Mật tịch hoặc Tâm Pháp của hệ phái (lần thứ 8 trong 56 ngày chắc ra), không ra thì 80% một cuốn phổ thông (Tu La, Ngũ Quỷ, Bổ Kim, Bổ Thạch, Thiên Hà, Tử Hà, Chiêm Y), còn lại Tứ Linh. Hàm phát sách trung cấp có nhưng không chỗ nào gọi. Cây Thái Hư cho Ngũ Hành Mật tịch 5/10.000 mỗi lần thu.

### 2.11 Cách game áp yếu quyết bỏ qua phòng ngự, bỏ qua né, tăng phòng, `Time` −1 và `Rate` −1 (29/12/2026)

Phần này ghi cơ chế trong game cho các dòng 14, 33, 39, 191, các hiệu ứng `state_*_parmor_poi_add` và các hiệu ứng có `Time` −1, `Rate` −1 (cuối mục). Lý do và nguồn nằm ở `co-che-lech-29-12.md` mục 4, 5, 6.2 và 6.4. Code ở `Assets/Game/Core/Sim/Game.Jue.cs`.

Bốn yếu quyết bỏ qua cùng một khuôn: `Target` 1 (mục tiêu của chiêu), `WhenEffect` 1, `Time` −1 (theo chiêu), `Rate` trống (100%). Hiệu ứng thuộc trạng thái của chiêu nhận nó, nên game đưa vào số liệu chiêu (`JueIgnore`). Người chơi và người chơi ảo (đấu thủ lôi đài, bot giang hồ, bot chiến trường) đi cùng hàm này. Trị hiệu lực là trunc(10 × dòng hỗ trợ / 100) phần trăm, nên dòng hỗ trợ 100 cho 10%.

| ID | Yếu quyết | Chiêu nhận | Loại chiêu | Cơ chế trong game |
|---|---|---|---|---|
| 14 | Huệ Nhãn quyết | 37 Huệ Nhãn Chú (và 181) | tăng sức tự thân | Tăng sức của chiêu có thêm `Buff.IgnDodge`, lâu bằng tăng sức (300 giây). Mỗi đòn của người mang có x% xác suất bỏ qua hoàn toàn né tránh |
| 33 | Tâm Nhãn quyết | 60 Tâm Nhãn (và 212) | tăng sức tự thân | Tăng sức của chiêu có thêm `Buff.Pen`, lâu bằng tăng sức (180 giây). Mỗi đòn có x% xác suất bỏ qua hoàn toàn điểm phòng và tỷ lệ phòng của mục tiêu (trần 80%, miễn dịch phá phòng của mục tiêu gieo trước). Trước 29/12/2026 quyết này hiện mờ, không có tác dụng |
| 39 | Thu Minh quyết | 66 Thu Hào Minh Tra | tâm pháp bị động | Chiêu không bao giờ được tung, nên hiệu ứng thành chỉ số thường trực `Stats.IgnDodge` khi đã học chiêu và mang sách **[Đ]**. Trước 29/12/2026 quyết này gắn vào lúc ra chiêu nên không bao giờ có tác dụng |
| 191 | Yêu quyết Bá Hoàng Đoạn | 1062 Bá Hoàng Đoạn (và 1076) | chiêu đánh | Chỉ các đòn của chiêu này có `SkillDef.IgnDodge` **[Đ]**. Trước đây là buff 1,5 giây gắn khi ra chiêu |

Tăng phòng ngự `state_physical_parmor_poi_add`, `state_magic_parmor_poi_add` là tỷ lệ phòng ("% giảm sát thương trực tiếp" của engine), cộng vào tỷ lệ phòng đúng loại và chung trần 95%. Khi ra chiêu hay khi bị đánh (Thiếu Lâm Côn quyết, Kim Cang yếu quyết, Khất Thảo quyết, Thế Vân Tung quyết, Bí kiếp Âm Tà Hấp Hồn Khí, Bí kiếp Hương Cổ) thì đó là buff `PdefR`, `MdefR`. Thường trực khi mang sách (Bí kiếp Ngũ Độc Đao Pháp) thì cộng vào `Stats.PdefP`, `MdefP`. Trước 29/12/2026 game tính các hiệu ứng này là phần trăm điểm phòng.

Hiệu ứng lên mục tiêu khi đánh trúng (giảm phòng, làm chậm, độc sát…) và hiệu ứng lên bản thân khi bị đánh chạy ở mọi trận, kể cả PK, lôi đài, chiến trường. Người chơi ảo khảm yếu quyết cũng có các hiệu ứng này (`PkMind.JueProcs`, RNG riêng). Trước 29/12/2026 chúng chỉ chạy khi người chơi đánh quái hay bị quái đánh.

**`Time` −1, `Rate` −1 và lúc kích 7 theo engine (vòng V5, 29/12/2026).** Đọc từ hàm 868b00 của `SO2GameSvrD`, hàm duyệt danh sách hiệu ứng yếu quyết mỗi khi chiêu tác dụng hay khi bị đánh (danh sách do hàm 8682da dựng, ở `npc+0x52D8`) **[E]**:

- **`Time` −1 là theo trạng thái của chiêu.** Engine thêm trạng thái của yếu quyết với thời gian 0xFFFFFF khung, rồi gọi hàm 60eaf8 ghi khóa trạng thái đó vào bảng `npc+0xBE8` theo id chiêu, trên đúng người nhận. Khi một trạng thái của chiêu đó trên người nhận bị gỡ (hết giờ, bị xóa), các hàm gỡ trạng thái gọi 60eb36, hàm này gỡ luôn mọi trạng thái đã ghi theo chiêu. Vậy hiệu ứng sống đúng bằng trạng thái của chiêu trên người nhận: tăng sức thì lâu bằng tăng sức, chiêu đánh thì lâu bằng hiệu ứng xấu của chiêu trên mục tiêu. `Time` −2 thì engine đặt thời gian −1 và không ghi theo chiêu, còn `Time` từ 0 trở lên là số khung.
- **`Rate` −1 là đi theo hiệu ứng đã kích trước nó.** Trong một lần duyệt, engine giữ một cờ "đã có hiệu ứng qua tỉ lệ", lúc đầu tắt. Hiệu ứng có `Rate` −1 qua mà không gieo khi cờ đã bật, cờ tắt thì gieo `rand(100) < −1` nên không bao giờ qua. Hiệu ứng khác gieo `rand(100) < Rate` (hàm 4d4a00), qua thì bật cờ, và cờ không tắt lại trong lần duyệt đó. Vì vậy hai hiệu ứng của Kim Cang yếu quyết, Bí kiếp Hương Cổ cùng kích một lần gieo, đúng như chữ "Tỷ lệ 30% ... phòng thủ ngoại công tăng 25%, phòng thủ nội công tăng 15%".
- **Lúc kích 7 (bị công kích) chỉ xét khi người mang đang có trạng thái của chiêu gắn.** Trước khi gieo, engine gọi hàm 60ea8a hỏi bảng `npc+0xBB8` (các chiêu đang có trạng thái trên người, thêm khi trạng thái được gắn, xóa khi gỡ). Kim Cang yếu quyết chỉ kích khi tăng sức Kim Cang Bất Hoại còn, Bí kiếp Hương Cổ khi tăng sức Hương Cổ còn, Yêu quyết Kim Lư Hộ Thể khi tăng sức Kim Lư Hộ Thể còn.

Cách game áp (`Game.Jue.cs`, người chơi và người chơi ảo cùng hàm):

| Trường hợp | Yếu quyết | Trong game | Trước 29/12/2026 |
|---|---|---|---|
| `Time` −1, lúc kích 1, người nhận là người thi triển tăng sức tự thân (đối tượng bản thân, hay mục tiêu của chiêu tăng sức), tỉ lệ 100% | 82 Khất Thảo quyết (117 Khất Thiên Thảo Địa), 72 Thông Tý quyết (105 Thông Tý Quyền), 206 Yêu quyết Ngũ Linh Quy Nguyên (1095) | Gộp vào tăng sức của chiêu (`JueIntoBuff`: `Buff.PdefR`, `MdefR`, `AtkP`), lâu đúng bằng tăng sức và mất cùng tăng sức. Khất Thảo quyết dòng hỗ trợ 100 cho tỷ lệ phòng ngoại, nội +75% suốt 300 giây | Khất Thảo quyết là buff riêng 5 giây khi ra chiêu; Thông Tý quyết không có tác dụng; Ngũ Linh Quy Nguyên hiện mờ |
| `Time` −1, hiệu ứng lên mục tiêu khi đánh trúng | 86 Tạ Giáp quyết (121 Bá Vương Tạ Giáp), 224 Yếu quyết Thu Nguyệt Vũ (1171), 159, 161, 163, 165 Bí kiếp Độc Cổ, Huyết Cổ, Thi Cổ, Tâm Cổ, 341, 342, 344 Kỳ-, 345 Phá-Độc Cổ | Thời gian bằng hiệu ứng xấu của chiêu ở cấp đang học, đã chỉnh theo yếu quyết (`JueBind`). Bá Vương Tạ Giáp cấp 1 là 45 giây, các Cổ 60 tới 90 giây | 2 giây |
| `Time` −1, choáng khi tấn công gắn vào tăng sức | 78 Túy Điệp, 299 Định-Túy Điệp (111 Túy Điệp) | Mọi đòn có x% xác suất choáng 1 giây, chỉ khi tăng sức Túy Điệp còn (`JueProc.Need`) | Có suốt khi học chiêu và mang sách |
| `Rate` −1 | 25 Kim Cang yếu quyết, 162 Bí kiếp Hương Cổ | Không gieo riêng, kích khi trong cùng lần xét đã có hiệu ứng trước nó kích (`JueProc.Follow`, `JueRoll`) | Tỉ lệ 0, hiệu ứng thứ hai không bao giờ kích |
| Lúc kích 7 trên chiêu tăng sức | 25 Kim Cang yếu quyết, 162 Bí kiếp Hương Cổ, 184 Yêu quyết Kim Lư Hộ Thể | Chỉ kích khi đang có tăng sức của chiêu (`JueProc.Need`). Lúc kích 7 trên tâm pháp bị động (Dư Nhiễu, Thiên Cân, Tiêu Dao Du quyết) coi như luôn có trạng thái **[Đ]** | Kích cả khi không có tăng sức |

Chiêu không có trạng thái đó (ví dụ chiêu bị động, chiêu đánh không có hiệu ứng xấu) thì hiệu ứng `Time` −1 giữ mặc định cũ, 2 giây lên mục tiêu và 5 giây lên bản thân **[Đ]**, vì engine khi ấy để 0xFFFFFF khung, gần như vĩnh viễn. Hiệu ứng gắn vào chiêu mà game coi là tâm pháp bị động thì chiêu không bao giờ được tung nên hiệu ứng kích theo chiêu không chạy, ví dụ Bí kiếp Dẫn Hồn Chú (366) và `Time` −2 của Bí kiếp Âm Tà Hấp Hồn Khí (373); vòng V5 không đổi chỗ này.

### 2.9 Chân Võ Mật Tịch

Bản server còn một lớp mới hơn: mật tịch đã đầy cấp dùng Quán Thông Quyển để "thăng hoa" thành Chân Võ Mật Tịch, rồi chuyển tu vi thành điểm lịch luyện (300:1) để luyện từng tầng. `book_appendix.txt` ghi cho mỗi hệ phái 8 thuộc tính của lớp này (kháng bạo kích, kháng sát thương bạo kích, tăng phần trăm công kích hoặc điểm sát thương, tăng sức mạnh ba chiêu chính của hệ phái, giáp phá địch, sát thương bạo kích), mỗi thuộc tính có khoảng cấp và điểm cần; thuộc tính thứ 8 cần 100.000.000 điểm. Lớp này không liên quan tới phụ lục và yếu quyết, nên tài liệu chỉ ghi lại để biết.

## 3. Ví dụ: Cung Pháp quyết của Dương Gia Cung Kỵ

Cung Pháp quyết là vật phẩm 2/6/131, route 18, lớp cổ điển phổ thông. Dòng 131 của `AddendaAttribute.txt` có `Type = 3` (dòng "Hỗ trợ tấn công"), một hiệu ứng `state_pierce_attack` gắn vào chiêu bị động 734 Cung Pháp Tổng quyết, đối tượng bản thân, `Value = 75` với cờ trống (nhân theo mật tịch), `Time = -3` (vĩnh viễn), `WhenEffect = 8` (bị động thường trực). Mô tả là "Khiến tất cả công kích có tỷ lệ [=Value1]% xuyên thấu", tức đạn tên có xác suất xuyên qua mục tiêu đầu để trúng mục tiêu sau. Bản client `update_c` cũng ghi 75.

| Dòng "Hỗ trợ tấn công" của mật tịch | Tỉ lệ xuyên thấu |
|---|---|
| 40% | 30% |
| 60% | 45% |
| 100% | 75% |
| 113% | 85% |
| 133% | 100% |

Bảng không có số 85% hay 100% cho Cung Pháp quyết. Hai mức đó chỉ ra được khi dòng hỗ trợ tấn công đạt khoảng 113% và 133%, nghĩa là mật tịch JX2 phải có dòng hỗ trợ vượt 100%; điều này hợp với giả thuyết ở mục 2.6 (khởi điểm 30–50% cộng phần tăng trưởng) nhưng chưa kiểm được. Có thể con số nhớ từ game lẫn với hai yếu quyết khác: 330 Tấn-Dương Gia Cung Pháp ghi "85%" nhưng là tốc độ xuất chiêu Lưu Quang Tuyệt Ảnh Tiễn (kèm giãn cách dài thêm 30%), còn 390 Lưu Tinh Cản Nguyệt Quyết của Đường Môn Nhậm Hiệp có xuyên thấu gốc 100% (nhân theo mật tịch) khi thi triển chiêu Lưu Tinh Cản Nguyệt. Ngưỡng trên của `state_pierce_attack` (có kẹp ở 100% hay không) cũng chưa rõ.

## 4. Nguồn có được

| Nguồn | Nằm ở | Cho gì | Điều kiện, giá |
|---|---|---|---|
| Hành Cước Thương Nhân, sau 18 giờ (HC) | `中原一区/汴京/npc/行脚商人.lua` và bản ở 襄阳, 成都 | Một yếu quyết ngẫu nhiên trong 141 cuốn phổ thông; cuốn hiếm có tỉ lệ 27/141.027 (khoảng 0,02%) mỗi lần | 2 Lệnh bài sư môn và 2 vàng mỗi cuốn, tối đa 20 lần mỗi ngày (game bỏ giới hạn này, chủ dự án chốt 30/12/2026), cấp 11 và đã vào phái. Đã ra một cuốn hiếm thì phải đổi đủ 30 lần và qua 30 ngày mới có lại cơ hội hiếm. Có thêm lựa chọn nộp 5 yếu quyết bất kỳ và 35 vàng để lấy một cuốn của hệ phái tự chọn, vẫn cùng tỉ lệ hiếm |
| Túi bí kiếp môn phái (TBK) | `item/moon_rabbit_task_jue.lua`, vật phẩm 2/0/607–613 | Ngẫu nhiên trong toàn bộ yếu quyết cổ điển của phái; mô tả vật phẩm ghi 5 cuốn | Quà sự kiện (Đua Top, Cái Thế Anh Hào) |
| Rương Yếu Quyết_Cao Cấp (RCC) | `online/viet_event/200909/`, vật phẩm 2/1/30112 | Một trong 14 cuốn hiếm, mỗi cuốn 7% | Sự kiện Trung thu 2009 |
| Sự kiện (SK0809, GS08, T09, TT06) | `online/viet_event/200908/yecao`, `xmas_08`, `new_year_09`, `online/qixi06` | Tháng 8/2009 có 32 cuốn cơ bản. Giáng sinh 2008 cho đổi 27 cuốn hiếm, mỗi cuốn 1.200 hộp quà may mắn, và hộp quà đỏ ra 14 cuốn hiếm. Tết 2009 có 14 cuốn hiếm. Thất Tịch 2006 cho cuốn thường, 14/322 lần ra cuốn hiếm | Theo sự kiện |
| Quà VNG hệ phái mới (VNG) | `online/viet_event/platinum_card`, `top_server`, `vng/loiholenh/caitheanhhao.lua` | 36 yếu quyết của Côn Lôn Thiên Sư và Thúy Yên (169–182, 219–240), rút theo tỉ lệ | Thẻ Bạch Kim, Đua Top, Cái Thế Anh Hào |
| Chí Tôn Vương Lệnh (CTVL) | `vng/chitonvuonglenh/chitonvuonglenh_newserver.lua` | Trọn bộ yếu quyết cơ bản của hệ phái (17 hệ phái, id 1–240) | Vật phẩm VNG cho server mới |
| Rương Yếu Quyết_Sơ của Shiina (RYQ) | `ksgvn/item/item_ruong_yeuquyet.lua`, bảng `g_tbYeuQuyet_Basic`, vật phẩm 2/1/50005 | Trọn bộ yếu quyết cơ bản của hệ phái (22 hệ phái, 261 cuốn, không gồm Âm Thế) | Menu GM của Shiina (`book_AddYeuQuyet`) |
| Cửa hàng NPC (NPC) | `buysell.txt` dòng 46, 110, 114, 118 | Yếu quyết của Nhậm Hiệp (46), Côn Lôn Thiên Sư và Kiếm Tôn (110), Minh Giáo (114), Thúy Yên (118) | Giá `goods.txt` 2.000.000 đồng (200 vàng) mỗi cuốn |
| Cửa hành Âm Thế Yếu Quyết (AT) | `equip_shop.txt` cửa hàng 3101 | 133 yếu quyết Âm Thế | Cấp thấp: 1.000 Mảnh Cơ Quan Mặc Gia và 1.000 vàng; cấp trung: 2.000 mảnh và 2.000 vàng; cấp cao: 3.000 mảnh và 4.000 vàng |

Yếu quyết cổ điển (1–168) có giá tham chiếu trong `goods.txt` từ 50.000 đến 600.000 đồng nhưng không cửa hàng NPC nào bán, nên trong game chỉ có từ Hành Cước Thương Nhân, túi, rương và sự kiện. Không bảng rơi đồ nào (`settings/droprate/*.ini`) có yếu quyết. Quái chỉ rơi mật tịch phổ thông (0/107/51–66); các dòng rơi mật tịch sư môn sơ cấp đều có `RandRate = 0`, tức đã tắt. Cột `nguon` trong `yeu_quyet.tsv` ghi đủ nguồn của từng cuốn.

## 5. Bảng đầy đủ yếu quyết theo hệ phái

Số yếu quyết theo hệ phái và lớp (không tính 21 bản trùng 241–261):

| Route | Hệ phái | Phổ thông | Hiếm | Hệ phái mới | Âm Thế thấp | Âm Thế trung | Âm Thế cao | Tổng |
|---|---|---|---|---|---|---|---|---|
| 2 | Thiếu Lâm tục gia (đao, côn) | 8 | 2 | 0 | 2 | 2 | 2 | 16 |
| 3 | Thiếu Lâm thiền tăng (trượng) | 9 | 2 | 0 | 2 | 2 | 2 | 17 |
| 4 | Thiếu Lâm võ tăng (quyền) | 8 | 2 | 0 | 2 | 2 | 2 | 16 |
| 6 | Đường Môn (ám khí) | 14 | 1 | 0 | 2 | 2 | 2 | 21 |
| 8 | Nga My phật gia (kiếm) | 11 | 2 | 0 | 2 | 2 | 2 | 19 |
| 9 | Nga My tục gia (cầm) | 9 | 2 | 0 | 2 | 2 | 2 | 17 |
| 11 | Cái Bang tĩnh y (quyền) | 7 | 2 | 0 | 2 | 2 | 2 | 15 |
| 12 | Cái Bang ô y (côn) | 7 | 2 | 0 | 2 | 2 | 2 | 15 |
| 14 | Võ Đang đạo gia (kiếm) | 18 | 2 | 0 | 2 | 2 | 2 | 26 |
| 15 | Võ Đang tục gia (bút) | 9 | 2 | 0 | 2 | 2 | 2 | 17 |
| 17 | Dương Gia thương kỵ | 9 | 2 | 0 | 2 | 2 | 2 | 17 |
| 18 | Dương Gia cung kỵ | 9 | 2 | 0 | 2 | 2 | 2 | 17 |
| 20 | Ngũ Độc tà hiệp (song đao) | 11 | 2 | 0 | 2 | 2 | 2 | 19 |
| 21 | Ngũ Độc cổ sư (trảo) | 12 | 2 | 0 | 2 | 2 | 2 | 20 |
| 23 | Côn Lôn thiên sư | 0 | 0 | 14 | 2 | 2 | 2 | 20 |
| 25 | Minh Giáo thánh chiến | 0 | 0 | 12 | 2 | 2 | 2 | 18 |
| 26 | Minh Giáo trận binh | 0 | 0 | 12 | 2 | 2 | 2 | 18 |
| 27 | Minh Giáo huyết nhân | 0 | 0 | 12 | 2 | 2 | 2 | 18 |
| 29 | Thúy Yên vũ tiên | 0 | 0 | 11 | 2 | 2 | 2 | 17 |
| 30 | Thúy Yên linh nữ | 0 | 0 | 11 | 2 | 2 | 2 | 17 |
| 31 | Đường Môn nhậm hiệp (hệ mới) | 0 | 0 | 10 | 2 | 2 | 2 | 16 |
| 32 | Côn Lôn kiếm tôn (hệ mới) | 0 | 0 | 11 | 2 | 2 | 3 | 18 |
| | Tổng | 141 | 27 | 93 | 44 | 44 | 45 | 394 |

Cách đọc các bảng dưới:

- **ID** là id phụ lục, cũng là mã vật phẩm 2/6/ID.
- **Dòng hỗ trợ** là cột `Type`: Ngoại công là "công kích ngoại công chủ động", Nội công là "công kích nội công chủ động", Hỗ trợ công và Hỗ trợ phòng là hai dòng hỗ trợ.
- **Chiêu** là id và tên chiêu ở cột 9 (dùng để loại trừ). Khi hiệu ứng gắn vào một chiêu khác thì ghi thêm "áp lên".
- **Tác dụng** là mô tả `Disc` đã điền số gốc. Số có dấu * nhân theo dòng hỗ trợ, nên đúng bằng số ghi khi dòng hỗ trợ là 100%. Mô tả giữ nguyên chữ của bảng và có chỗ dịch sai, ví dụ 22 Tu Tâm quyết ghi "bỏ qua né tránh" trong khi thuộc tính là `state_cost_free` (miễn tiêu hao, mô tả vật phẩm ghi đúng), nên khi cần chính xác thì đọc cột thuộc tính.
- **Thuộc tính gốc** liệt kê tên thuộc tính, trị số, tỉ lệ kích hoạt và thời gian (bỏ qua thời gian "vĩnh viễn"); số gói ghi dạng `cao/thấp` (16 bit cao, 16 bit thấp), "theo chiêu" là `Time = -1`. Đủ từng cột (đối tượng, lúc kích hoạt, cờ) có trong `yeu_quyet_hieu_ung.tsv`.
- **Nguồn** viết tắt theo mục 4: HC, HC hiếm, TBK, RCC, SK0809, GS08, T09, TT06, VNG, CTVL, RYQ, NPC (kèm dòng `buysell`), AT thấp, AT trung, AT cao.

### Thiếu Lâm tục gia (đao, côn) (route 2, 16 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 1 | Thiếu Lâm Đao quyết | phổ thông | Hỗ trợ công | 22 Thiếu Lâm đao pháp | Chính xác tăng 5%* | state_accuracy_percent_adjust 5* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 2 | Thiếu Lâm Côn quyết | phổ thông | Hỗ trợ công | 23 Thiếu Lâm côn pháp (áp lên 25 Phong Ma côn pháp) | Phong ma côn pháp, phòng thủ nội-ngoại công tăng 10%* | state_physical_parmor_poi_add 10* 1 giây; state_magic_parmor_poi_add 10* 1 giây | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 3 | Trảm Ma Đao quyết | phổ thông | Ngoại công | 24 Trảm Ma đao pháp | Hỗ trợ công kích 500* | imme_damage_life 500* | HC, TBK, TT06, CTVL, RYQ |
| 4 | Phong Côn quyết | phổ thông | Ngoại công | 25 Phong Ma côn pháp | Khiến đối phương giảm 40%* tốc độ tấn công trong 3 giây, giảm 20%* tốc độ thi triển võ công. | state_burst_dec_rate 20* 3 giây; state_attack_speed_dec 40* 3 giây | HC, TBK, TT06, CTVL, RYQ |
| 5 | Kim Chung Tráo quyết | hiếm | Hỗ trợ phòng | 26 Kim Chung Tráo | Lực phòng thủ + 250* | state_i_defence_point_add 250* theo chiêu | HC hiếm, TBK, GS08, TT06, CTVL, RYQ |
| 6 | Nhiên Mộc Đao quyết | phổ thông | Ngoại công | 27 Nhiên Mộc đao pháp | Khiến đối phương giảm 25%* phòng thủ ngoại công trong 10 giây | state_physical_parmor_per_dec 25* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 7 | Vô Thường Côn quyết | phổ thông | Ngoại công | 28 Vô Thường côn pháp | Tỷ lệ 75%* di chuyển tăng 40% trong 3 giây | state_move_speed_percent_add 40 tỉ lệ 75* 3 giây | HC, TBK, TT06, CTVL, RYQ |
| 8 | Xả Thân Quyết | phổ thông | Hỗ trợ phòng | 29 Xả Thân Quyết | rút ngắn giãn cách 6* giây | state_cast_interval_reduce 108* | HC, TBK, TT06, CTVL, RYQ |
| 9 | Đại Như Lai quyết | phổ thông | Hỗ trợ phòng | 30 Đại Như Lai Pháp | Tỷ lệ miễn dịch hỗn loạn 45%* | state_confusion_immune 45* | HC, TBK, TT06, CTVL, RYQ |
| 10 | Đạt Ma Vũ quyết | hiếm | Ngoại công | 31 Đạt Ma Võ Kinh | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, RCC, GS08, T09, TT06 hiếm, CTVL, RYQ |
| 262 | Hóa-Trảm Ma Đao Pháp | Âm Thế thấp | Ngoại công | 24 Trảm Ma đao pháp | Tỷ lệ xua tan tăng 10% | state_skill_convert_from_1 chiêu 24 Trảm Ma đao pháp; state_skill_convert_to_1 chiêu 30208 Trảm Ma Đao Pháp (Xua tan Yếu Quyết mới) (tham số 5) | AT thấp |
| 263 | Phá-Trảm Ma Đao Pháp | Âm Thế cao | Hỗ trợ công | 24 Trảm Ma đao pháp | Khi tấn công có 25%* tăng 10%* ngoại công của bản thân, duy trì 5 giây | state_p_attack_percent_add 10* tỉ lệ 25* 5 giây | AT cao |
| 264 | Phản-Thiếu Lâm Đao Pháp | Âm Thế trung | Hỗ trợ công | 22 Thiếu Lâm đao pháp | Phản đòn 10%* sát thương nội ngoại công, Trảm Ma Đao Pháp tấn công có 10%* tỷ lệ áp chế kẻ thù 1 giây | state_physic_damage_rebound 10*; state_magic_damage_rebound 10*; state_lock tỉ lệ 10* 1 giây; state_block_left_skill tỉ lệ 10* 1 giây | AT trung |
| 265 | Phá-Thiếu Lâm Đao Pháp | Âm Thế cao | Hỗ trợ công | 22 Thiếu Lâm đao pháp | Lực công ngoại tăng 10%* | state_p_attack_percent_add 10* | AT cao |
| 266 | Hóa-Nhiên Mộc Đao Pháp | Âm Thế thấp | Ngoại công | 27 Nhiên Mộc đao pháp | Tỷ lệ xua tan tăng 10% | state_skill_convert_from_1 chiêu 27 Nhiên Mộc đao pháp; state_skill_convert_to_1 chiêu 30211 Nhiên Mộc Đao Pháp (Xua tan Yếu Quyết mới) (tham số 7) | AT thấp |
| 267 | Phong-Nhiên Mộc Đao Pháp | Âm Thế trung | Ngoại công | 27 Nhiên Mộc đao pháp | Có 10%* khiến kẻ thù bị áp chế 3 giây | state_lock tỉ lệ 10* 3 giây; state_block_left_skill tỉ lệ 5* 3 giây; state_lock tỉ lệ 5* 3 giây | AT trung |

### Thiếu Lâm thiền tăng (trượng) (route 3, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 21 | Phục Hổ quyết | phổ thông | Nội công | 46 Phục Hổ Khí Công | Tốc độ thi triển tăng 35%* | state_burst_enhance_rate 35* | HC, TBK, TT06, CTVL, RYQ |
| 22 | Tu Tâm quyết | phổ thông | Hỗ trợ phòng | 47 Thiếu Lâm Tu Tâm Pháp | Tỷ lệ 10%* bỏ qua né tránh đối phương | state_cost_free 10* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 23 | Ngũ Chuyển Chỉ quyết | phổ thông | Hỗ trợ phòng | 48 Ngũ Chuyển Chỉ | xuất chiêu tăng 50%* | state_sub1_rate_add 50* | HC, TBK, TT06, CTVL, RYQ |
| 24 | Phá Ma Chú quyết | phổ thông | Hỗ trợ công | 49 Phá Ma Chú | Hỗ trợ công kích 5000* | imme_damage_life 5000* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 25 | Kim Cang yếu quyết | phổ thông | Hỗ trợ phòng | 50 Kim Cang Bất Hoại | Tỷ lệ 30%* 2 giây sau khi bị công kích, phòng thủ ngoại công tăng 25%, phòng thủ nội công tăng 15% | state_magic_parmor_poi_add 15 tỉ lệ 30* 2 giây; state_physical_parmor_poi_add 25 tỉ lệ -1* 2 giây | HC, TBK, TT06, CTVL, RYQ |
| 26 | La Lôi quyết | phổ thông | Nội công | 51 Đà Lôi Phá | Khiến đối phương giảm 25%* phòng thủ nội công trong 10 giây | state_magic_parmor_per_dec 25* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 27 | Phục Ma Thần quyết | phổ thông | Nội công | 52 Cà Sa Phục Ma thần công | Hỗ trợ công kích 600* | imme_damage_life 600* | HC, TBK, TT06, CTVL, RYQ |
| 28 | Vô Tướng quyết | phổ thông | Hỗ trợ phòng | 53 Vô Tướng Thần Công | rút ngắn giãn cách 45* giây | state_cast_interval_reduce 810* | HC, TBK, TT06, CTVL, RYQ |
| 29 | Sư Tử Hống | hiếm | Nội công | 54 Sư Tử Hống | rút ngắn giãn cách 5* giây | state_cast_interval_reduce 90* | HC hiếm, TBK, RCC, GS08, TT06 hiếm, CTVL, RYQ |
| 30 | Minh Chú quyết | phổ thông | Hỗ trợ phòng | 55 Bất Động Minh Vương Chú | Phạm vi hiệu quả tăng 9* | state_missle_damage_range_add 9* | HC, TBK, TT06, CTVL, RYQ |
| 31 | Kim Cang Chỉ quyết | hiếm | Nội công | 56 Đại Lực Kim Cang Chỉ | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 268 | Phá-Đà Lôi Phá | Âm Thế trung | Hỗ trợ công | 51 Đà Lôi Phá | Có 80%* giúp nội kích của bản thân tăng 20%*, duy trì 5 giây | state_m_attack_percent_add 20* tỉ lệ 80* 5 giây | AT trung |
| 269 | Tấn-Sư Tử Hống | Âm Thế thấp | Nội công | 54 Sư Tử Hống | Giãn cách dùng võ công rút ngắn 10* giây | state_cast_interval_reduce 180* | AT thấp |
| 270 | Ngự-Thiếu Lâm Tu Tâm Pháp | Âm Thế thấp | Hỗ trợ phòng | 47 Thiếu Lâm Tu Tâm Pháp | Tỷ lệ nội lực triệt tiêu sát thương tăng 15%* | state_mana_replace_per_damage 15* | AT thấp |
| 271 | Tấn-Thiếu Lâm Tu Tâm Pháp | Âm Thế cao | Hỗ trợ công | 47 Thiếu Lâm Tu Tâm Pháp (áp lên 46 Phục Hổ Khí Công) | Tốc độ xuất chiêu của Phục Hổ Khí Kình, Đà Lôi Phá, Cà Sa Phục Ma Thần Công, Đại Lực Kim Cang Chỉ, Sư Tử Hống tăng 50%* | state_burst_enhance_rate 50* | AT cao |
| 272 | Phá-Cà Sa Phục Ma Thần Công | Âm Thế cao | Nội công | 52 Cà Sa Phục Ma thần công | Sau khi xuất kỹ năng thì nội kích của bản thân tăng 10%*, duy trì 10* giây | state_m_attack_percent_add 10* 10 giây | AT cao |
| 273 | Định-Bất Động Minh Vương Chú | Âm Thế trung | Hỗ trợ phòng | 55 Bất Động Minh Vương Chú | Thời gian định thân kéo dài 1 giây | state_skill_persist_time_add 100 1,05556 giây | AT trung |

### Thiếu Lâm võ tăng (quyền) (route 4, 16 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 11 | Thất Bảo Chiếu quyết | phổ thông | Hỗ trợ công | 34 Thất Bảo Chiếu Pháp | Tụ khí tối đa tăng 4* ô | state_gas_limit_add 4* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 12 | La Hán Quyền quyết | phổ thông | Nội công | 35 La Hán Quyền | Khiến đối phương giảm 25%* phòng thủ nội công trong 10 giây | state_magic_parmor_per_dec 25* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 13 | Ca Diệp Thối quyết | phổ thông | Nội công | 36 Ca Diệp Thối | Tỷ lệ 75%* sau khi thi triển sẽ hồi phục 1 ô nộ khí | imme_agggas_point 1 tỉ lệ 75* | HC, TBK, TT06, CTVL, RYQ |
| 14 | Huệ Nhãn quyết | hiếm | Hỗ trợ công | 37 Huệ Nhãn Chú | Tất cả công kích có tỷ lệ 10%* bỏ qua né tránh đối phương | state_ignore_dodge 10* theo chiêu | HC hiếm, TBK, RCC, SK0809, GS08, TT06, CTVL, RYQ |
| 15 | Vi Đà quyết | phổ thông | Nội công | 38 Vi Đà Quyền | Kéo dài thời gian trong 15* giây | state_cast_effect_time_add 15* | HC, TBK, TT06, CTVL, RYQ |
| 16 | Văn Vân quyết | phổ thông | Nội công | 39 Văn Thù Xuất Vân Thối | Phạm vi sát thương tăng 7* ô | state_missle_damage_range_add 7* | HC, TBK, TT06, CTVL, RYQ |
| 17 | La Hán Trận quyết | phổ thông | Hỗ trợ phòng | 40 La Hán Trận | Phạm vi hỗ trợ 100%*, tiêu hao nội lực giảm 50%* | state_aura_range_p_add 100*; state_mana_cost_reduce 50* | HC, TBK, TT06, CTVL, RYQ |
| 18 | Đại Tu Di Chưởng | phổ thông | Nội công | 41 Đại Tu Di Chưởng | Tỷ lệ 25%* Khiến đối phương đứng yên trong 2 giây | state_fetter tỉ lệ 25* 2 giây | HC, TBK, TT06 hiếm, CTVL, RYQ |
| 19 | Vô ảnh quyết | phổ thông | Nội công | 42 Vô ảnh Cước | Phạm vi sát thương tăng 6* ô, lực tấn công cước cuối cùng tăng 220%* | state_m_attack_percent_add 220*; state_m_attack_percent_add 140*; state_m_attack_percent_add 90*; state_missle_damage_range_add 6* | HC, TBK, TT06, CTVL, RYQ |
| 20 | Long Trảo Thủ quyết | hiếm | Hỗ trợ công | 43 Thiếu Lâm Long Trảo Thủ (áp lên 192 Long Trảo Thủ) | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 274 | Tấn-Vô ảnh Cước | Âm Thế trung | Hỗ trợ công | 42 Vô ảnh Cước | Sau khi dùng kỹ năng có 50%* tỷ lệ phục hồi 1 ô nộ khí | imme_agggas_point 1 tỉ lệ 50* | AT trung |
| 275 | Tấn-Văn Thù Xuất Vân Thối | Âm Thế cao | Hỗ trợ công | 39 Văn Thù Xuất Vân Thối (áp lên 33 Thiếu Lâm La Hán Công) | Tỷ lệ nội ngoại phòng của bản thân giảm 5%*, sau khi dùng kỹ năng có 60%* phục hồi 2 ô nộ khí | state_magic_parmor_per_dec 5*; state_physical_parmor_per_dec 5*; imme_agggas_point 2 tỉ lệ 60* | AT cao |
| 276 | Tấn-Ca Diệp Thối | Âm Thế cao | Hỗ trợ công | 36 Ca Diệp Thối | sau khi dùng kỹ năng có 100%* phục hồi 1 ô nộ khí | imme_agggas_point 1 tỉ lệ 100* | AT cao |
| 277 | Tấn-Thiếu Lâm Long Trảo Thủ | Âm Thế thấp | Hỗ trợ công | 43 Thiếu Lâm Long Trảo Thủ | Giãn cách dùng võ công rút ngắn 15* giây | state_cast_interval_reduce 270* | AT thấp |
| 278 | Tấn-Thất Bảo Chiếu Pháp | Âm Thế trung | Hỗ trợ công | 34 Thất Bảo Chiếu Pháp | Mỗi lần tụ khí phục hồi thêm 1 ô nộ khí | imme_agggas_point 1 | AT trung |
| 279 | Ngưng-Đại Tu Di Chưởng | Âm Thế thấp | Nội công | 41 Đại Tu Di Chưởng | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |

### Đường Môn (ám khí) (route 6, 21 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 32 | Chế ám yếu quyết | phổ thông | Hỗ trợ công | 59 Chế ám thuật | Phòng thủ nội công tăng 80* | state_i_defence_point_add 80*; state_o_defence_point_add 80* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 33 | Tâm Nhãn quyết | phổ thông | Hỗ trợ công | 60 Tâm Nhãn | Bỏ qua phòng thủ của đối phương 10%* | state_ignore_defence 10* theo chiêu | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 34 | Độc Thích Cốt quyết | phổ thông | Hỗ trợ công | 61 Độc Thích Cốt (áp lên 312 Khói độc) | Kéo dài thời gian trúng độc35%* | state_poison_perdure_add 35* 0,166667 giây | HC, TBK, TT06, CTVL, RYQ |
| 35 | Giải Độc Bí quyết | phổ thông | Hỗ trợ phòng | 62 Giải Độc bí thuật | Tỷ lệ 75%* khiến đối phương trong 30* giây giảm kháng độc sát. | state_poison_persist_time_dec 100 tỉ lệ 75* 1,66667 giây | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 36 | Câu Hồn Tĩnh quyết | phổ thông | Hỗ trợ phòng | 63 Câu Hồn Tĩnh | Tăng hiệu quả độc gây hỗn loạn cho đối phương35%* | state_poison_damage_add 35* 8 giây | HC, TBK, TT06, CTVL, RYQ |
| 37 | Phá Quan quyết | phổ thông | Hỗ trợ phòng | 64 Phá quan thuật | Tăng 100%* tốc độ đặt bẫy | state_burst_enhance_rate2 100* | HC, TBK, TT06, CTVL, RYQ |
| 38 | Truy Tâm Tiễn quyết | phổ thông | Ngoại công | 65 Truy Tâm Tiễn | Thức thứ nhất, thức thứ hai lần lượt hỗ trợ công kích 150*, 240* | imme_damage_life 150*; imme_damage_life 240* | HC, TBK, TT06, CTVL, RYQ |
| 39 | Thu Minh quyết | phổ thông | Hỗ trợ công | 66 Thu Hào Minh Tra | Có tỷ lệ 10%* bỏ qua né tránh của đối phương | state_ignore_dodge 10* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 40 | Xuyên Tâm quyết | phổ thông | Hỗ trợ công | 67 Xuyên Tâm Thích | Thời gian độc phát tán tăng 25%* | state_state_effect_interval_add 25* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 41 | Thối Độc quyết | phổ thông | Hỗ trợ công | 68 Thối Độc Thuật | Tỷ lệ 45%* khi tấn công có bổ sung thêm hiệu quả độc sát | state_quench_posion_effect_skill 45* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 42 | Đoạn Phách quyết | phổ thông | Hỗ trợ phòng | 69 Đoạt Phách Phiên | Kéo dài gây mê đối phương 50%* | state_deep_sleep 50* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 43 | Bạo Châm quyết | phổ thông | Ngoại công | 70 Bạo Vũ Lê Hoa Châm | Thức thứ nhất, thức thứ hai, thức thứ 3 lần lượt hỗ trợ công kích 100*, 200*, 250* | imme_damage_life 100*; imme_damage_life 200*; imme_damage_life 250* | HC, TBK, TT06 hiếm, CTVL, RYQ |
| 44 | Hàm Xa quyết | phổ thông | Hỗ trợ phòng | 71 Hàm Sa Xạ ảnh (áp lên 65 Truy Tâm Tiễn) | Tỷ lệ xuất chiêu Truy Tâm Tiễn, Bạo Vũ Lê Hoa Châm tăng 30%* | state_sub1_rate_add 30* | HC, TBK, TT06, CTVL, RYQ |
| 45 | Tỏa Mệnh Châm quyết | phổ thông | Hỗ trợ công | 72 Tỏa Mệnh Châm | Khiến đối phương không thể sử dụng bất kỳ dược phẩm trong 10* giây | state_block_medicine 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 46 | Mãn Thiên Vũ quyết | hiếm | Ngoại công | 73 Mãn Thiên Hoa Vũ | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, RCC, GS08, T09, TT06, CTVL, RYQ |
| 280 | Ngưng-Truy Tâm Tiễn | Âm Thế thấp | Ngoại công | 65 Truy Tâm Tiễn | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 281 | Phá-Tâm Nhãn | Âm Thế trung | Ngoại công | 60 Tâm Nhãn (áp lên 65 Truy Tâm Tiễn) | Truy Tâm Tiễn có 10%* mang theo hiệu quả trúng độc, khiến kẻ thù mỗi giây chịu 5000* sát thương, duy trì 3 giây | state_poison_damage 5000* tỉ lệ 10* 3 giây | AT trung |
| 282 | Triển-Tâm Nhãn | Âm Thế trung | Ngoại công | 60 Tâm Nhãn (áp lên 69 Đoạt Phách Phiên) | Phạm vi hiệu quả kỹ năng Đoạt Phách Phiên mở rộng 4* ô | state_missle_damage_range_add 4* 2,11111 giây | AT trung |
| 283 | Triền-Mãn Thiên Hoa Vũ | Âm Thế thấp | Ngoại công | 73 Mãn Thiên Hoa Vũ | Có 5%* khiến mục tiêu giảm tốc 30%*, duy trì 3 giây | state_slow 30* tỉ lệ 5* 3 giây | AT thấp |
| 284 | Ngưng-Bạo Vũ Lê Hoa Châm | Âm Thế cao | Ngoại công | 70 Bạo Vũ Lê Hoa Châm | Sau khi dùng kỹ năng có 50%* khiến tất cả bẫy mai phục tăng tốc độ, duy trì 5 giây | state_burst_enhance_rate2 400 tỉ lệ 50* 5 giây | AT cao |
| 285 | Miên-Bạo Vũ Lê Hoa Châm | Âm Thế cao | Hỗ trợ phòng | 70 Bạo Vũ Lê Hoa Châm | Thức thứ 3 có 50%* khiến mục tiêu ngủ 2 giây, và có 50%* chịu sát thương sẽ không tỉnh lại | state_sleep tỉ lệ 50* 2 giây; state_deep_sleep 50* 2 giây | AT cao |

### Nga My phật gia (kiếm) (route 8, 19 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 47 | Quan Âm Quyết | phổ thông | Hỗ trợ phòng | 76 Quan Âm Quyết | Tăng 30%* sức sát thương đối với quái thuộc tính âm | state_life_add_damage_yin_add 30* 1 giây | HC, TBK, TT06, CTVL, RYQ |
| 48 | Nga My Phật quyết | phổ thông | Hỗ trợ công | 77 Nga My Phật ý | Hỗ trợ chính diện 30%* | state_attack_buff_time 30*; state_defence_buff_time 30* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 49 | Ngọc Nữ Kiếm quyết | phổ thông | Nội công | 78 Ngọc Nữ kiếm pháp | Tỷ lệ 25%* đánh lui mục tiêu | imme_knockback 9 tỉ lệ 25* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 50 | Độ Nguyên Quyết | phổ thông | Hỗ trợ phòng | 79 Độ Nguyên Quyết | Hiệu quả tăng 50%* rút ngắn thời gian duy trì 50%* | state_skill_persist_time_dec 50* 1,5 giây; state_assist_effect_add 50* 1,5 giây | HC, TBK, TT06, CTVL, RYQ |
| 51 | Phật Phổ quyết | phổ thông | Hỗ trợ phòng | 80 Phật Quang Phổ Chiếu | Toàn bộ thuộc tính cơ bản của đội viên trong vòng sáng tăng 20* | state_add_strength 20* theo chiêu; state_add_energy 20* theo chiêu; state_add_vitality 20* theo chiêu; state_add_dexterity 20* theo chiêu; state_add_observe 20* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 52 | Liên Hoa quyết | phổ thông | Hỗ trợ công | 81 Liên Hoa Tâm Kinh | Sử dụng võ công này tỷ lệ phòng ngự nội ngoại công tăng 10%* | state_burst_time_defence_add 10* theo chiêu | HC, TBK, TT06 hiếm, CTVL, RYQ |
| 53 | Thanh Phạn quyết | hiếm | Hỗ trợ công | 82 Thanh Âm Phạn Xướng | rút ngắn giãn cách 15* giây | state_cast_interval_reduce 270* | HC hiếm, TBK, RCC, GS08, TT06, CTVL, RYQ |
| 54 | Lưu Thủy yếu quyết | phổ thông | Hỗ trợ phòng | 83 Lưu Thủy Quyết | Né tránh tăng 10%* | state_perfect_dodge_rate 10* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 55 | Phổ Tế quyết | phổ thông | Hỗ trợ phòng | 84 Phổ Tế Chúng Sinh | Giúp đồng đội mỗi nữa giây sinh lực phục hồi 0.5% duy trì 240* giây | state_life_per_per8f 50 240 giây | HC, TBK, TT06, CTVL, RYQ |
| 56 | Bất Diệt quyết | phổ thông | Hỗ trợ phòng | 85 Bất Diệt Tâm Pháp | Khiến mục tiêu trong 3 phút giảm 3000* điểm sát thương nội ngoại công | state_physical_damage_absorb 3000* 180 giây; state_magic_damage_absorb 3000* 180 giây | HC, TBK, TT06, CTVL, RYQ |
| 57 | Phật Chiến quyết | phổ thông | Hỗ trợ công | 86 Phật Quang Chiến Khí | Đồng đội ngồi xuống trong 10 phút, phục hồi sinh lực 8000* điểm | state_life_restore_per10s 8000* 600 giây | HC, TBK, TT06, CTVL, RYQ |
| 58 | Phật Âm quyết | phổ thông | Hỗ trợ công | 87 Phật Âm Chiến ý | Đồng đội ngồi xuống trong 10 phút, phục hồi sinh lực tăng 300* điểm | state_neili_restore_per10s 300* 600 giây | HC, TBK, TT06, CTVL, RYQ |
| 59 | Đại Bi quyết | hiếm | Hỗ trợ phòng | 88 Đại Bi Chú | rút ngắn giãn cách 10* giây, xuất chiêu tăng 25%* | state_sub1_rate_add 25*; state_cast_interval_reduce 180* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 286 | Ngưng-Ngọc Nữ Kiếm Pháp | Âm Thế thấp | Nội công | 78 Ngọc Nữ kiếm pháp | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 287 | Sinh-Phổ Tế Chúng Sinh | Âm Thế thấp | Hỗ trợ phòng | 84 Phổ Tế Chúng Sinh | Có 10%* phục hồi ngay 5%* sinh lực của mục tiêu | imme_life_percent_add 5* tỉ lệ 10* | AT thấp |
| 288 | Hóa-Phật Quang Phổ Chiếu | Âm Thế trung | Hỗ trợ phòng | 80 Phật Quang Phổ Chiếu | Tất cả thuộc tính của đồng đội trong vòng hào quang tăng50* | state_add_strength 50* theo chiêu; state_add_energy 50* theo chiêu; state_add_vitality 50* theo chiêu; state_add_dexterity 50* theo chiêu; state_add_observe 50* theo chiêu | AT trung |
| 289 | Sinh-Nga My Phật ý | Âm Thế trung | Hỗ trợ công | 77 Nga My Phật ý (áp lên 84 Phổ Tế Chúng Sinh) | Hiệu quả hồi phục sinh lực của Phổ Tế Chúng Sinh tăng 25%*, giãn cách sử dụng võ công tăng 1 giây | state_life_point_add_enhance 25*; state_skill_cast_interval_inc_spec_1 5505042 | AT trung |
| 290 | Tinh-Nga My Phật ý | Âm Thế cao | Hỗ trợ công | 77 Nga My Phật ý (áp lên 76 Quan Âm Quyết) | Quan Âm Quyết, Phổ Tế Chúng Sinh có 20%* giúp mục tiêu mỗi nửa giây phục hồi 1% nội lực, duy trì 5 giây | state_neili_per_per8f 100 tỉ lệ 20* 5 giây | AT cao |
| 291 | Hóa-Nga My Phật ý | Âm Thế cao | Hỗ trợ phòng | 77 Nga My Phật ý | Tất cả hiệu quả kỹ năng hỗ trợ chính diện kéo dài 50%* | state_attack_buff_time 50*; state_defence_buff_time 50* | AT cao |

### Nga My tục gia (cầm) (route 9, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 60 | Tùy Khúc quyết | phổ thông | Nội công | 91 Tùy ý Khúc | Tỷ lệ 20%* đánh lui đối phương | imme_knockback 5 tỉ lệ 20* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 61 | Khúc Nghệ quyết | phổ thông | Hỗ trợ phòng | 92 Khúc Nghệ Tinh Thông | Sử dụng võ công này tỷ lệ phòng ngự nội ngoại công tăng 10%* | state_burst_time_defence_add 10* | HC, TBK, TT06, CTVL, RYQ |
| 62 | Nguyệt Thực Khúc quyết | phổ thông | Hỗ trợ công | 93 Nguyệt Thực Khúc | Phạm vi hiệu quả của cầm tăng 13* ô | state_missle_damage_range_add 13* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 63 | Đoạn Thủy quyết | phổ thông | Hỗ trợ phòng | 94 Đoạn Thủy Tâm Pháp | rút ngắn giãn cách 4* giây | state_cast_interval_reduce 72* | HC, TBK, TT06, CTVL, RYQ |
| 64 | Tĩnh Dạ Tư quyết | phổ thông | Hỗ trợ công | 95 Tĩnh Dạ Tư | Hiệu quả của cầm tăng 13* ô, tỷ lệ 50%* khi tiếng đàn bị chặn đứng khiến đối phương giảm 5% sinh lực | imme_life_percent_damage 5* tỉ lệ 50*; state_missle_damage_range_add 13* | HC, TBK, TT06, CTVL, RYQ |
| 65 | Dư Nhiễu quyết | phổ thông | Hỗ trợ phòng | 96 Dư Âm Nhiễu Lương Công | Xác suất giảm nửa thọ thương 30%*, khi bị tấn công có tỷ lệ 25%* tăng tốc 30% trong 3 giây | state_move_speed_percent_add 30 tỉ lệ 25* 3 giây; state_fast_recovery 30* | HC, TBK, TT06, CTVL, RYQ |
| 66 | Dương Tam quyết | phổ thông | Hỗ trợ công | 97 Dương Quan Tam Điệp | Phạm vi hiệu quả của cầm tăng 13* ô, tỷ lệ 50%* khi tiếng đàn bị chặn đứng khiến đối phương giảm 5% sinh lực | imme_life_percent_damage 5* tỉ lệ 50*; state_missle_damage_range_add 13* | HC, TBK, TT06, CTVL, RYQ |
| 67 | Phúc Thủy pháp | hiếm | Hỗ trợ phòng | 98 Phúc Thủy Tâm Pháp | tốc độ xuất chiêu cầm khúc tăng 6%* | state_sub1_rate_add 6* | HC hiếm, TBK, RCC, GS08, TT06, CTVL, RYQ |
| 68 | Phẫn Cầm quyết | phổ thông | Ngoại công | 99 Phần Cầm Chử Hạc Quyết | rút ngắn giãn cách 6* giây, xuất chiêu tăng 15%* | state_sub1_rate_add 15*; state_cast_interval_reduce 108* | HC, TBK, TT06, CTVL, RYQ |
| 69 | Ô Dạ Đề quyết | phổ thông | Hỗ trợ công | 100 Ô Dạ Đề | Phạm vi hiệu quả đàn cầm tăng 13* ô, tỷ lệ 25%* đẩy lùi đối phương | imme_knockback 3 tỉ lệ 25*; state_missle_damage_range_add 13* | HC, TBK, TT06, CTVL, RYQ |
| 70 | Mê Tâm Khúc quyết | hiếm | Nội công | 101 Mê Tâm Phiêu Hương Khúc | Tỷ lệ xuất chiêu tăng 7%* | state_sub1_rate_add 7* | HC hiếm, TBK, GS08, T09, TT06 hiếm, CTVL, RYQ |
| 292 | Ngưng-Nguyệt Thực khúc | Âm Thế thấp | Nội công | 93 Nguyệt Thực Khúc | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 293 | Triển-Dương Quan Tam Điệp | Âm Thế trung | Hỗ trợ công | 97 Dương Quan Tam Điệp | Phạm vi hiệu quả dùng đàn mở rộng 13*, có 50%* khi đàn bị gián đoạn sẽ khiến người làm gián đoạn tiêu hao 5% nội lực | state_missle_damage_range_add 13*; imme_mana_percent_damage 5 tỉ lệ 50* | AT trung |
| 294 | Kỳ-Tùy ý Khúc | Âm Thế cao | Nội công | 91 Tùy ý Khúc | Có 10%* thêm 1 hiệu quả phụ ngẫu nhiên cho kẻ thù | imme_execute_script 11048186 tỉ lệ 10* | AT cao |
| 295 | Triển-Mê Tâm Phiêu Hương Khúc | Âm Thế thấp | Hỗ trợ công | 101 Mê Tâm Phiêu Hương Khúc | Phạm vi hiệu quả của đàn mở rộng 3* | state_missle_damage_range_add 3* | AT thấp |
| 296 | Triển-Tĩnh Dạ Tư | Âm Thế trung | Hỗ trợ công | 95 Tĩnh Dạ Tư | Phạm vi hiệu quả dùng đàn mở rộng 13*, có 50%* khi đàn bị gián đoạn sẽ khiến người làm gián đoạn tiêu hao 5% nội lực | state_missle_damage_range_add 13*; imme_mana_percent_damage 5 tỉ lệ 50* | AT trung |
| 297 | Tấn-Phúc Thủy Tâm Pháp | Âm Thế cao | Hỗ trợ phòng | 98 Phúc Thủy Tâm Pháp | Giãn cách dùng võ công rút ngắn 5* giây | state_cast_interval_reduce 90* | AT cao |

### Cái Bang tĩnh y (quyền) (route 11, 15 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 71 | Cái Bang Chưởng quyết | phổ thông | Hỗ trợ công | 104 Cái Bang Chưởng Pháp (áp lên 107 Bá Vương Quyền) | Phạm vi thi triển Bá Vương Quyền, Lục Hợp Quyền Pháp, Tỏa Hầu Cầm Nã Thủ tăng thêm 80%* | state_skill_use_range_add 80* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 72 | Thông Tý quyết | phổ thông | Hỗ trợ công | 105 Thông Tý Quyền | STCB ngoại công tăng 10%* | state_p_attack_percent_add 10* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 73 | Thiên Cân quyết | phổ thông | Hỗ trợ phòng | 106 Thiên Cân Hạp | Tỷ lệ 40%* trong 4 giây sau khi bị tấn công miễn dịch đánh ngã, choáng, hỗn loạn, ngủ mê | state_knockdown_immune 100 tỉ lệ 40* 4 giây; state_vertigo_immune 100 tỉ lệ 40* 4 giây; state_confusion_immune 100 tỉ lệ 40* 4 giây; state_sleep_immune 100 tỉ lệ 40* 4 giây | HC, TBK, TT06, CTVL, RYQ |
| 74 | Bá Vương quyết | phổ thông | Ngoại công | 107 Bá Vương Quyền | Khiến mục tiêu giảm 25%* phòng thủ ngoại công trong 10 giây | state_physical_parmor_per_dec 25* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 75 | Tỏa Hầu Thủ quyết | phổ thông | Hỗ trợ công | 108 Tỏa Hầu Cầm Nã Thủ | rút ngắn giãn cách 15* giây | state_cast_interval_reduce 270* | HC, TBK, TT06, CTVL, RYQ |
| 76 | Tiêu Dao Du quyết | phổ thông | Hỗ trợ công | 109 Tiêu Dao Du | Khi bị tấn công có tỷ lệ 45%* tăng di chuyển 30% trong 3 giây | state_move_speed_percent_add 30 tỉ lệ 45* 3 giây | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 77 | Lục Hợp yếu quyết | phổ thông | Ngoại công | 110 Lục Hợp Quyền Pháp | Hỗ trợ công kích 1000* | imme_damage_life 1000* | HC, TBK, TT06, CTVL, RYQ |
| 78 | Túy Điệp | hiếm | Hỗ trợ công | 111 Túy Điệp | Toàn bộ công kích đều có tỷ lệ 8%* gây choáng trong 1 giây | state_vertigo_attack 8* theo chiêu | HC hiếm, TBK, RCC, GS08, TT06 hiếm, CTVL, RYQ |
| 79 | Túy Quyền | hiếm | Ngoại công | 112 Túy Quyền | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 298 | Phá-Túy Điệp | Âm Thế cao | Hỗ trợ công | 111 Túy Điệp | Mỗi khi giảm 1% sinh lực tăng thêm 0.6% tấn công | state_skill_convert_from_1 chiêu 111 Túy Điệp; state_skill_convert_to_1 chiêu 30214 Túy Điệp (Yếu Quyết Mới) (tham số 8) | AT cao |
| 299 | Định-Túy Điệp | Âm Thế cao | Hỗ trợ công | 111 Túy Điệp | Giúp tất cả tấn công đều có 10%* tỷ lệ khiến kẻ thù choáng 1 giây | state_vertigo_attack 10* theo chiêu | AT cao |
| 300 | Tấn-Thông Tý Quyền | Âm Thế trung | Hỗ trợ công | 105 Thông Tý Quyền | Khi kích hoạt Thông Tý Quyền Pháp có 5%* giúp bản thân dùng võ công không tính giãn cách trong 3 giây | state_interval_ignore 100 tỉ lệ 5* 3 giây | AT trung |
| 301 | Ngưng-Lục Hợp Quyền Pháp | Âm Thế thấp | Ngoại công | 110 Lục Hợp Quyền Pháp | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 302 | Phá-Cái Bang Chưởng Pháp | Âm Thế trung | Hỗ trợ công | 104 Cái Bang Chưởng Pháp | Đánh ngoại công tăng 5%* | state_p_attack_percent_add 5* | AT trung |
| 303 | Định-Cái Bang Chưởng Pháp | Âm Thế thấp | Hỗ trợ công | 104 Cái Bang Chưởng Pháp (áp lên 108 Tỏa Hầu Cầm Nã Thủ) | Thời gian hiệu quả khống chế của Tỏa Hầu Cầm Nã Thủ kéo dài 20%* | state_skill_persist_time_add 20* | AT thấp |

### Cái Bang ô y (côn) (route 12, 15 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 80 | Cái Bang Côn quyết | phổ thông | Hỗ trợ công | 115 Cái Bang Côn Pháp (áp lên 116 Khu Xà Côn Pháp) | Tốc độ thi triển Khu Xà Côn Pháp, Đả Cẩu Côn Pháp tăng 12%* | state_burst_enhance_rate 12* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 81 | Khu Xà quyết | phổ thông | Ngoại công | 116 Khu Xà Côn Pháp | Thức thứ nhất, thức thứ hai lần lượt hỗ trợ công kích 220*, 400* | imme_damage_life 220*; imme_damage_life 400* | HC, TBK, TT06, CTVL, RYQ |
| 82 | Khất Thảo quyết | phổ thông | Hỗ trợ phòng | 117 Khất Thiên Thảo Địa | Phòng thủ nội ngoại công tăng 75%* | state_physical_parmor_poi_add 75* theo chiêu; state_magic_parmor_poi_add 75* theo chiêu; state_move_del_magic theo chiêu | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 83 | Nê Thu quyết | hiếm | Hỗ trợ phòng | 118 Nê Thu Công | Tỷ lệ 75%* tránh hiệu quả định thân | state_fetter_immune 75* theo chiêu | HC hiếm, TBK, GS08, TT06, CTVL, RYQ |
| 84 | Diệu Thủ Quyết | phổ thông | Hỗ trợ công | 119 Diệu Thủ Quyết | Tỷ lệ 30%* ngăn đối phương xuất chiêu trong 2 giây | state_block_type 3 tỉ lệ 30* 2 giây | HC, TBK, TT06, CTVL, RYQ |
| 85 | Thâu Chuyển quyết | phổ thông | Hỗ trợ phòng | 120 Thâu Long Chuyển Phụng | sử dụng kỹ năng này sẽ kéo dài thời gian duy trì chiều thức 100%* | state_skill_persist_time_add 100* 3 giây | HC, TBK, TT06, CTVL, RYQ |
| 86 | Tạ Giáp quyết | phổ thông | Hỗ trợ công | 121 Bá Vương Tạ Giáp | Giảm 250* điểm phòng thủ nội ngoại công của đối phương. | state_physical_def_point_dec 250* theo chiêu; state_neili_defence_point_dec 250* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 87 | Thâu Hoán quyết | phổ thông | Hỗ trợ phòng | 122 Thâu Thiên Hoán Nhật | Khi sử dụng kỹ năng ăn cắp tốc độ xuất chiêu tăng 100%* | state_burst_enhance_rate 100* | HC, TBK, TT06, CTVL, RYQ |
| 88 | Đả Cẩu quyết | hiếm | Ngoại công | 123 Đả Cẩu Bổng Pháp | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, RCC, GS08, T09, TT06 hiếm, CTVL, RYQ |
| 304 | Triển-Khu Xà Côn Pháp | Âm Thế thấp | Ngoại công | 116 Khu Xà Côn Pháp | Khoảng cách xuất chiêu tăng 50%* | state_skill_use_range_add 50* | AT thấp |
| 305 | Chuyển-Diệu Thủ Quyết | Âm Thế cao | Hỗ trợ công | 119 Diệu Thủ Quyết | Trộm lực công của kẻ thù, khiến cho nội ngoại công giảm 10%*, ngoại công của bản thân tăng 10%*, duy trì 5 giây | state_p_attack_percent_dec 10* 5 giây; state_m_attack_percent_dec 10* 5 giây; state_p_attack_percent_add 10* 5 giây | AT cao |
| 306 | Định-Cái Bang Côn Pháp | Âm Thế cao | Hỗ trợ công | 115 Cái Bang Côn Pháp (áp lên 116 Khu Xà Côn Pháp) | Khi tấn công bằng Khu Xà Côn Pháp và Đả Cẩu Bổng Pháp có 5%* tỷ lệ khiến kẻ địch choáng 2 giây | state_vertigo tỉ lệ 5* 2 giây | AT cao |
| 307 | Phá-Cái Bang Côn Pháp | Âm Thế trung | Hỗ trợ công | 115 Cái Bang Côn Pháp | Đánh ngoại công tăng 5%* | state_p_attack_percent_add 5* | AT trung |
| 308 | Triển-Đả Cẩu Bổng Pháp | Âm Thế trung | Ngoại công | 123 Đả Cẩu Bổng Pháp | Khoảng cách xuất chiêu tăng 50%* | state_skill_use_range_add 50* | AT trung |
| 309 | Ngưng-Bá Vương Tạ Giáp | Âm Thế thấp | Hỗ trợ công | 121 Bá Vương Tạ Giáp | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |

### Võ Đang đạo gia (kiếm) (route 14, 26 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 89 | Võ Đang Kiếm quyết | phổ thông | Nội công | 126 Võ Đang Kiếm Pháp | STCB nội công tăng 10%* | state_m_attack_percent_add 10* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 90 | Lưu Quang Kiếm quyết | phổ thông | Nội công | 127 Lưu Quang Kiếm Pháp | Tốc độ thi triển tăng 25%* | state_burst_enhance_rate 25* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 91 | Vị Ương Kiếm quyết | phổ thông | Nội công | 128 Vị Ương Kiếm Pháp | Khiến đối phương giảm tốc 40%* trong 2 giây | state_slow 40* 2 giây | HC, TBK, TT06, CTVL, RYQ |
| 92 | Nhu Vân Kiếm quyết | phổ thông | Nội công | 129 Nhu Vân Kiếm Pháp | Khiến đối phương giảm tốc 40%* trong 2 giây | state_slow 40* 2 giây | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 93 | Liệt Diệm Kiếm quyết | phổ thông | Nội công | 130 Liệt Diệm Kiếm Pháp | Tốc độ thi triển tăng 25%* | state_burst_enhance_rate 25* | HC, TBK, TT06, CTVL, RYQ |
| 94 | Bôn Pháp quyết | phổ thông | Nội công | 131 Bôn Lôi Kiếm Quyết | Khiến đối phương giảm 25%* phòng thủ nội công trong 5 giây | state_magic_parmor_per_dec 25* 5 giây | HC, TBK, TT06, CTVL, RYQ |
| 95 | Vô Ngã Pháp quyết | phổ thông | Hỗ trợ phòng | 132 Vô Ngã Tâm Pháp | Tốc độ thi triển tăng 60%* , khi bị công kích có tỷ lệ 12%* phản đòn đối phương | state_burst_enhance_rate 60*; state_knockback_when_lose_hp 9/12* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 96 | Thái Thanh Kiếm quyết | phổ thông | Nội công | 133 Thái Thanh Kiếm Khí | rút ngắn giãn cách 5* giây | state_cast_interval_reduce 90* | HC, TBK, TT06, CTVL, RYQ |
| 97 | Triền Kiếm quyết | phổ thông | Hỗ trợ công | 134 Triền Mộng Kiếm ý | Kéo dài thời gian duy trì 60%*, nội lực tiêu hao giảm 40%* | state_skill_persist_time_add 60*; state_mana_cost_reduce 40* | HC, TBK, TT06, CTVL, RYQ |
| 98 | Lạc Kiếm quyết | phổ thông | Hỗ trợ công | 135 Lạc Sương Kiếm ý | Kéo dài thời gian duy trì 60%*, nội lực tiêu hao giảm 40%* | state_skill_persist_time_add 60*; state_mana_cost_reduce 40* | HC, TBK, TT06, CTVL, RYQ |
| 99 | Tích Dương Kiếm quyết | hiếm | Nội công | 136 Tích Dương Kiếm Khí | Tốc độ thi triển tăng 25%* | state_burst_enhance_rate 25* | HC hiếm, TBK, RCC, GS08, TT06 hiếm, CTVL, RYQ |
| 100 | Huyền Kiếm Trận quyết | phổ thông | Hỗ trợ phòng | 137 Huyền Võ Kiếm Trận | Giãn cách rút ngắn 36* giây, nội lực tiêu hao giảm 40%* | state_cast_interval_reduce 648*; state_mana_cost_reduce 40* | HC, TBK, TT06, CTVL, RYQ |
| 101 | Ngự Kiếm quyết | phổ thông | Hỗ trợ phòng | 138 Ngự Kiếm Quyết | Rút ngắn giãn cách 12* giây | state_cast_interval_reduce 216* | HC, TBK, TT06, CTVL, RYQ |
| 102 | Chính Lưỡng kiếm quyết | phổ thông | Nội công | 139 Chính Lưỡng Nghi Kiếm Pháp | Hỗ trợ công kích 500* | imme_damage_life 500* | HC, TBK, TT06, CTVL, RYQ |
| 103 | Thái ất Kiếm quyết | phổ thông | Nội công | 140 Thái ất Tam Thanh kiếm | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC, TBK, TT06, CTVL, RYQ |
| 104 | Thập Tam Kiếm quyết | phổ thông | Nội công | 141 Thần Môn Thập Tam Kiếm | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC, TBK, TT06, CTVL, RYQ |
| 105 | Huyền Âm Kiếm quyết | phổ thông | Nội công | 142 Địa Ninh Huyền Âm Kiếm | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC, TBK, TT06, CTVL, RYQ |
| 106 | Thiên Thuần kiếm quyết | phổ thông | Nội công | 143 Thiên Thanh Thuần Dương Kiếm | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC, TBK, TT06, CTVL, RYQ |
| 107 | Bát Quái Kiếm quyết | phổ thông | Nội công | 144 Bát Quái Kiếm Khí | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC, TBK, TT06, CTVL, RYQ |
| 108 | Thất Tiệt Kiếm quyết | hiếm | Nội công | 145 Chân Võ Thất Tiệt Kiếm | Tất cả mục tiêu trong phạm vi bị giảm 50%* tốc độ di chuyển | state_slow 50* 3,5 giây | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 310 | Tấn-Tích Dương Kiếm Khí | Âm Thế cao | Hỗ trợ công | 136 Tích Dương Kiếm Khí | Có 20%* sau 2 giây khi xuất chiêu Tích Dương Kiếm Khí, khiến tốc độ xuất chiêu của Chân Võ Thất Tiệt Kiếm tăng | state_burst_enhance_rate_spec_1 9503220 tỉ lệ 20* 2 giây | AT cao |
| 311 | Định-Chân Võ Thất Tiệt Kiếm | Âm Thế trung | Nội công | 145 Chân Võ Thất Tiệt Kiếm | Khi Thất Tinh xuất hiện có 40%* khiến tất cả mục tiêu trong phạm vi choáng 1 giây | state_vertigo tỉ lệ 40* 1 giây | AT trung |
| 312 | Tấn-Vô Ngã Tâm Pháp | Âm Thế cao | Nội công | 132 Vô Ngã Tâm Pháp | Trong thời gian hiệu quả, tốc độ xuất chiêu Tích Dương Kiếm Khí tăng 50%* | state_burst_enhance_rate_spec_1 136/50* theo chiêu | AT cao |
| 313 | Ngự-Vô Ngã Tâm Pháp | Âm Thế trung | Hỗ trợ phòng | 132 Vô Ngã Tâm Pháp | Nội lực triệt tiêu sát thương giảm 15%*, Vô cụ +50* điểm | state_mana_replace_percent_damage_nerf 15*; state_destiny_armor_point_add 50* theo chiêu | AT trung |
| 314 | Ngưng-Liệt Diệm Kiếm Pháp | Âm Thế thấp | Nội công | 130 Liệt Diệm Kiếm Pháp | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 315 | Tấn-Bôn Lôi Kiếm Quyết | Âm Thế thấp | Nội công | 131 Bôn Lôi Kiếm Quyết | Giãn cách dùng võ công rút ngắn 8* giây | state_cast_interval_reduce 144* | AT thấp |

### Võ Đang tục gia (bút) (route 15, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 109 | Bút Pháp quyết | phổ thông | Hỗ trợ công | 148 Võ Đang Bút pháp | Tất cả công kích có tỷ lệ 12%* khiến đối phương tê liệt trong 3 giây | state_paralysis_attack 12* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 110 | Thái Tiêu Công quyết | phổ thông | Hỗ trợ công | 149 Thái ất Tiêu Diêu Công | Giảm ảnh hưởng khống chế 50%* | state_no_affect_per_move_speed 50* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 111 | Lục Hóa Công quyết | phổ thông | Hỗ trợ phòng | 150 Lục Hóa Công | Giảm 75%* kháng độc của đối phương trong 8 giây | state_ignore_poison_damage 75* 8 giây | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 112 | Thế Vân Tung quyết | phổ thông | Hỗ trợ công | 151 Thế Vân Tung | Tỷ lệ phòng thủ nội ngoại công tăng 50%* | state_physical_parmor_poi_add 50* 3 giây; state_magic_parmor_poi_add 50* 3 giây | HC, TBK, TT06, CTVL, RYQ |
| 113 | Thất Tinh Trận | phổ thông | Ngoại công | 152 Thất Tinh Quyết | Thức thứ nhất, thức thứ hai, thức thứ 3 lần lượt hỗ trợ công kích 150*, 200*, 300* | imme_damage_life 150*; imme_damage_life 200*; imme_damage_life 300* | HC, TBK, TT06, CTVL, RYQ |
| 114 | Thiếu Dương Quyết | hiếm | Ngoại công | 153 Thiếu Dương quyết | xuất chiêu tăng 10%*, hỗ trợ công kích 300* | state_sub1_rate_add 10*; imme_damage_life 300* | HC hiếm, TBK, RCC, GS08, TT06 hiếm, CTVL, RYQ |
| 115 | Thiếu Âm Quyết | phổ thông | Ngoại công | 154 Thiếu Âm Quyết | Mở rộng phạm vi tấn công, tốc độ thu chiêu tăng 300%* | state_ankylose_enhance_rate 300*; state_missle_damage_range_add 5 | HC, TBK, TT06, CTVL, RYQ |
| 116 | Bắc Đẩu Trận quyết | phổ thông | Hỗ trợ công | 155 Bắc Đẩu Thất Tinh trận | Phạm vi hỗ trợ +100%*, nội lực tiêu hao giảm 50%* | state_aura_range_p_add 100* 0,0555556 giây; state_mana_cost_reduce 50* | HC, TBK, TT06, CTVL, RYQ |
| 117 | Tàn ảnh Quyết | phổ thông | Ngoại công | 156 Tàn ảnh Quyết | rút ngắn giãn cách 15* giây | state_cast_interval_reduce 270* | HC, TBK, TT06, CTVL, RYQ |
| 118 | Càn Khôn Quyết | phổ thông | Ngoại công | 157 Càn Khôn Quyết | rút ngắn giãn cách 15* giây, chặn đối phương xuất chiêu 25%* | state_cast_interval_reduce 270*; imme_interrupt_rate_add 25* | HC, TBK, TT06, CTVL, RYQ |
| 119 | Thượng Thanh Công quyết | hiếm | Ngoại công | 158 Thượng Thanh Vô Cực Công | Thượng Thanh Vô Cực Công.Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 316 | Định-Võ Đang Bút Pháp | Âm Thế cao | Hỗ trợ công | 148 Võ Đang Bút pháp | Tất cả tấn công đều có 5%* khiến mục tiêu hỗn loạn 1 giây | state_confusion_attack 5* | AT cao |
| 317 | Phá-Võ Đang Bút Pháp | Âm Thế cao | Hỗ trợ công | 148 Võ Đang Bút pháp (áp lên 339 Càn Khôn Quyết (Nhị Tử)) | Xuất chiêu Càn Khôn Quyết thì ngoại phòng của bản thân giảm 10%*, tấn công ngoại tăng 20%*, duy trì 3 giây | state_p_attack_percent_add 20* 3 giây; state_physical_parmor_per_dec 10* 3 giây | AT cao |
| 318 | Triển-Thế Vân Tung | Âm Thế thấp | Hỗ trợ công | 151 Thế Vân Tung | Phạm vi kỹ năng mở rộng 50%* | state_skill_use_range_add 50* | AT thấp |
| 319 | Ngưng-Thái ất Tiêu Diêu Công | Âm Thế thấp | Hỗ trợ công | 149 Thái ất Tiêu Diêu Công | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 320 | Phá-Thất Tinh Quyết | Âm Thế trung | Ngoại công | 152 Thất Tinh Quyết | Có 20%* cộng thêm 1 tầng sát thương | state_skill_adjust 118 tỉ lệ 20* khi đủ điều kiện; state_skill_adjust 119 tỉ lệ 20* khi đủ điều kiện | AT trung |
| 321 | Hóa-Lục Khí Hóa Ngọc Công | Âm Thế trung | Hỗ trợ phòng | 150 Lục Hóa Công | Tự tiêu hao 5%* nội lực, có 20%* xua tan 1 hiệu quả cổ độc trên người mục tiêu | state_skill_convert_from_1 chiêu 150 Lục Hóa Công; state_skill_convert_to_1 chiêu 30219 Lục Hóa Công (tham số 6)*; imme_mana_percent_damage 5* | AT trung |

### Dương Gia thương kỵ (route 17, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 120 | Thương Pháp quyết | phổ thông | Hỗ trợ công | 721 Dương Gia Thương Pháp Tổng Quyết | Sát thương thương pháp + 120* | state_inc_min_physics_damage 120* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 121 | Phá Phong Thương quyết | phổ thông | Ngoại công | 722 Dương Gia Phá Phong Thương | Thức thứ nhất, thức thứ hai lần lượt hỗ trợ công kích 150*, 200* | imme_damage_life 150*; imme_damage_life 200* | HC, TBK, TT06, CTVL, RYQ |
| 122 | Ngự Mã quyết | phổ thông | Hỗ trợ phòng | 723 Dương Gia Ngự Mã Thuật | Phòng ngự nội-ngoại công + 90* | state_i_defence_point_add 90*; state_o_defence_point_add 90* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 123 | Bôn Lang Thương quyết | phổ thông | Ngoại công | 724 Dương Gia Bôn Lang Thương | Khiến đối phương giảm Nội-ngoại phòng 300* điểm trong 5 giây | state_physical_def_point_dec 300* 5 giây | HC, TBK, TT06, CTVL, RYQ |
| 124 | Chiến Định quyết | phổ thông | Hỗ trợ phòng | 725 Dương Gia Chiến Định Quyết | Dương Gia Chiến Định Quyết:Giảm thời gian động tắc nhận thương 35%*, giới hạn nội lực tăng 60* điểm | state_fast_recovery 35* theo chiêu; state_neili_max_point_add 60* | HC, TBK, TT06, CTVL, RYQ |
| 125 | Xảo Chiến quyết | phổ thông | Hỗ trợ phòng | 726 Dương Gia Xảo Chiến Quyết | Rút ngắn giãn cách 10* giây | state_cast_interval_reduce 180* | HC, TBK, TT06, CTVL, RYQ |
| 126 | Thiên Hoành Thương quyết | phổ thông | Ngoại công | 727 Dương Gia Thiên Hành Thương | Sát thương thương pháp 35* giảm tất cả các thuộc tính của đối phương trong 10 giây | state_strength_dec 35* 10 giây; state_vitality_dec 35* 10 giây; state_dexterity_dec 35* 10 giây; state_energy_dec 35* 10 giây; state_observe_dec 35* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 127 | Anh Hùng quyết | phổ thông | Hỗ trợ phòng | 728 Dương Gia Anh Hùng Khí | Giúp tổ đội giảm 12%* thọ thương | state_reduce_damage_percent 12* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 128 | Đảo Hải Thương quyết | phổ thông | Ngoại công | 729 Dương Gia Đảo Hải Thương | Tỷ lệ 20%* gây choáng trong 2 giây | state_vertigo tỉ lệ 20* 2 giây | HC, TBK, TT06 hiếm, CTVL, RYQ |
| 129 | Ngự Mã quyết | hiếm | Ngoại công | 730 Dương Gia Ngự Mã Thuật | Khiến đối phương giảm 25%* ngoại phòng thủ trong 5 giây | state_physical_parmor_per_dec 25* 5 giây | HC hiếm, TBK, RCC, GS08, TT06, CTVL, RYQ |
| 130 | Bích Thương quyết | hiếm | Ngoại công | 731 Bích Nguyệt Phi Tinh Thương | xuất chiêu tăng 10%*, xung sát hỗ trợ công kích 500* | state_sub1_rate_add 10*; imme_damage_life 500* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 322 | Ngự-Dương Gia Ngự Mã Thuật | Âm Thế thấp | Hỗ trợ phòng | 723 Dương Gia Ngự Mã Thuật | Tốc độ lên ngựa tăng 200%* | state_mounting_speed_add 200* | AT thấp |
| 323 | Hóa-Dương Gia Bôn Lang Thương | Âm Thế cao | Hỗ trợ phòng | 724 Dương Gia Bôn Lang Thương | Sau khi xuất kỹ năng có 30%* giúp bản thân miễn dịch tất cả trạng thái phụ, duy trì 5 giây | state_immune 100 tỉ lệ 30* 5 giây | AT cao |
| 324 | Phá-Dương Gia Thương Pháp | Âm Thế cao | Hỗ trợ công | 721 Dương Gia Thương Pháp Tổng Quyết | Đánh ngoại công tăng 25%* | state_p_attack_percent_add 25* | AT cao |
| 325 | ám-Dương Gia Phá Phong Thương | Âm Thế thấp | Ngoại công | 722 Dương Gia Phá Phong Thương | Có 5%* khiến tất cả thuộc tính của kẻ thù giảm 50*, duy trì 10 giây | state_dec_allability 50* tỉ lệ 5* 10 giây | AT thấp |
| 326 | ám-Dương Gia Bôn Lang Thương | Âm Thế trung | Ngoại công | 724 Dương Gia Bôn Lang Thương | Khiến nội ngoại phòng của mục tiêu giảm 10%*, duy trì 5 giây | state_magic_parmor_per_dec 10* 5 giây; state_physical_parmor_per_dec 10* 5 giây | AT trung |
| 327 | Tấn-Bích Nguyệt Phi Tinh Thương | Âm Thế trung | Ngoại công | 731 Bích Nguyệt Phi Tinh Thương | Giãn cách dùng võ công rút ngắn 5* giây | state_cast_interval_reduce 90* | AT trung |

### Dương Gia cung kỵ (route 18, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 131 | Cung Pháp quyết | phổ thông | Hỗ trợ công | 734 Cung Pháp Tổng quyết | Khiến tất cả công kích có tỷ lệ 75%* xuyên thấu | state_pierce_attack 75* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 132 | Liên Xạ Thuật quyết | phổ thông | Ngoại công | 735 Dương Gia Liên Xạ Thuật | Mỗi tiễn hỗ trợ công kích 150* | imme_damage_life 150* | HC, TBK, TT06, CTVL, RYQ |
| 133 | Trận Liệu quyết | phổ thông | Hỗ trợ phòng | 736 Dương Gia Trận Liệu Thuật | Giúp đồng đội tăng 20%* ngoại trong 4 giây | state_physical_parmor_per_add 20* 4 giây; state_magic_parmor_per_add 20* 4 giây | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 134 | Hồi Long Tiễn quyết | phổ thông | Ngoại công | 737 Dương Gia Hồi Long Tiễn | Giảm 40%* tốc độ di chuyển của đối phương trong 60 giây | state_slow 40* 6 giây | HC, TBK, TT06, CTVL, RYQ |
| 135 | Triền Vân Tiễn quyết | phổ thông | Ngoại công | 738 Dương Gia Triền Vân Tiễn | Tỷ lệ 75%* khiến đối phưong không thể khinh công | state_block_qinggong tỉ lệ 75* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 136 | Kỳ Môn Độn quyết | phổ thông | Hỗ trợ phòng | 739 Dương Gia Kỳ Môn Thuẫn | Khi cầm thuẫn có tỷ lệ 100%* tránh bị choáng, hỗn loạn, ngủ mê | state_vertigo_immune 100* khi đủ điều kiện; state_confusion_immune 100* khi đủ điều kiện; state_sleep_immune 100* khi đủ điều kiện | HC, TBK, TT06, CTVL, RYQ |
| 137 | Khí Tiễn quyết | phổ thông | Ngoại công | 740 Dương Gia Chánh Khí Tiễn | Gây choáng 25%* trong 10 giây | state_burst_dec_rate 25* 10 giây | HC, TBK, TT06 hiếm, CTVL, RYQ |
| 138 | Toái Tiễn quyết | hiếm | Ngoại công | 741 Dương Gia Toái Kim Tiễn | Khiến nội phòng đối phương giảm 25%* trong 5 giây, ngoại phòng giảm 100* | state_physical_parmor_per_dec 25* 5 giây; state_physical_def_point_dec 100* 5 giây | HC hiếm, TBK, GS08, TT06, CTVL, RYQ |
| 139 | Huyễn Thần quyết | phổ thông | Hỗ trợ công | 742 Huyễn Thần quyết | Rút ngắn giãn cách 60* giây, ngoại kích tăng 50* | state_cast_interval_reduce 1080*; state_p_attack_point_add 50* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 140 | Tục Mệnh quyết | phổ thông | Hỗ trợ phòng | 743 Dương Gia Tục Mệnh Quyết | Sinh lực tăng 1200*, nội lực tăng 60* | state_life_max_point_add 1200*; state_neili_max_point_add 60* | HC, TBK, TT06, CTVL, RYQ |
| 141 | Lưu Tuyệt Tiễn quyết | hiếm | Ngoại công | 744 Lưu Quang Tuyệt ảnh Tiễn | xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, RCC, GS08, T09, TT06, CTVL, RYQ |
| 328 | Tấn-Dương Gia Tục Mệnh Quyết | Âm Thế trung | Hỗ trợ phòng | 743 Dương Gia Tục Mệnh Quyết | Giãn cách dùng võ công rút ngắn 30* giây | state_cast_interval_reduce 540* | AT trung |
| 329 | Ngưng-Dương Gia Liên Xạ Thuật | Âm Thế thấp | Ngoại công | 735 Dương Gia Liên Xạ Thuật | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 330 | Tấn-Dương Gia Cung Pháp | Âm Thế cao | Hỗ trợ công | 734 Cung Pháp Tổng quyết (áp lên 744 Lưu Quang Tuyệt ảnh Tiễn) | Xuất chiêu kỹ năng Lưu Quang Tuyệt ảnh Tiễn tăng 85%*, nhưng giãn cách kéo dài 30%* | state_burst_enhance_rate 85*; state_skill_cast_interval_add 30* | AT cao |
| 331 | Sinh-Dương Gia Cung Pháp | Âm Thế cao | Hỗ trợ phòng | 734 Cung Pháp Tổng quyết (áp lên 736 Dương Gia Trận Liệu Thuật) | Thuật trị liệu phục hồi thêm 5%* sinh lực, Tục Mệnh Quyết phục hồi thêm 15000* điểm sinh lực | imme_life_percent_add 5*; state_shelter_new 15000* theo chiêu | AT cao |
| 332 | Triền-Dương Gia Toái Kim Tiễn | Âm Thế thấp | Ngoại công | 741 Dương Gia Toái Kim Tiễn | Trong quá trình xuất chiêu nếu bị tấn công sẽ khiến kẻ thù bị giảm 50%* tốc độ đánh, duy trì 3 giây | state_attack_speed_dec 50* 3 giây | AT thấp |
| 333 | Phá-Lưu Quang Tuyệt ảnh Tiễn | Âm Thế trung | Ngoại công | 744 Lưu Quang Tuyệt ảnh Tiễn | Có 50%* cộng thêm 3 tầng sát thương | state_skill_adjust 120 tỉ lệ 50* khi đủ điều kiện; state_skill_adjust 121 tỉ lệ 50* khi đủ điều kiện; state_skill_adjust 122 tỉ lệ 50* khi đủ điều kiện | AT trung |

### Ngũ Độc tà hiệp (song đao) (route 20, 19 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 142 | Bí kiếp Ngũ Độc Đao Pháp | phổ thông | Hỗ trợ công | 365 Ngũ Độc Đao Pháp | Rút ngắn thời gian bị điểm huyệt, giảm tốc 40%*, phòng thủ nội ngoại công tăng 5%* | state_fetter_time_dec 40*; state_slow_time_dec 40*; state_physical_parmor_poi_add 5*; state_magic_parmor_poi_add 5* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 143 | Bí kiếp Dẫn Hồn Chú | phổ thông | Ngoại công | 366 Dẫn Hồn Chú | Tỷ lệ phòng thủ mục tiêu giảm 20%* | state_magic_parmor_per_dec 20* theo chiêu; state_physical_parmor_per_dec 20* theo chiêu | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 144 | Bí kiếp Thao Thi Thuật | phổ thông | Ngoại công | 367 Thao Thi Thuật | Tăng 20%* sức chịu đựng của cương thi | state_life_max_percent_add 20* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 145 | Bí kiếp Thi Độc Thuật | phổ thông | Hỗ trợ công | 368 Thi Độc Thuật | Kéo dài giãn cách xuất chiêu của đối phương 30%* trong 10 giây | state_skill_cast_interval_add 30* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 146 | Bí kiếp Thi Bộc Đại Pháp | phổ thông | Ngoại công | 369 Thi Bộc Đại Pháp | rút ngắn giãn cách 10* giây | state_cast_interval_reduce 180* | HC, TBK, TT06, CTVL, RYQ |
| 147 | Bí kiếp Tập Thi Tà Khí | phổ thông | Hỗ trợ công | 370 Tạp Thi Tà Khí | Tốc độ thi triển tà chú tăng 50%* | state_burst_enhance_rate_spec_1 24051762*; state_burst_enhance_rate_spec_2 24313906*; state_burst_enhance_rate_spec_3 24576050* | HC, TBK, SK0809, TT06 hiếm, CTVL, RYQ |
| 148 | Bí kiếp Ngự Thi Thuật | phổ thông | Ngoại công | 371 Ngự Thi Thuật | Lực tấn công của cương thi tăng 20%* | state_p_attack_percent_add 20* theo chiêu; state_m_attack_percent_add 20* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 149 | Bí kiếp Vạn Độc Đoạt Mệnh Đao | phổ thông | Ngoại công | 372 Vạn Độc Đoạt Mệnh Đao | Chiêu cuối cùng thêm 100* điểm độc sát duy trì trong 10 giây. | state_poison_damage 100* 10 giây | HC, TBK, TT06, CTVL, RYQ |
| 150 | Bí kiếp Âm Tà Hấp Hồn Khí | phổ thông | Hỗ trợ phòng | 373 Âm Tà Hấp Hồn Khí | Rút ngắn giãn cách 150* giây, nội-ngoại phòng tăng 45%* | state_physical_parmor_poi_add 45* khi đủ điều kiện; state_magic_parmor_poi_add 45* khi đủ điều kiện; state_cast_interval_reduce 2700* | HC, TBK, TT06, CTVL, RYQ |
| 151 | Bí kiếp Thôi Thi Tà Khí | hiếm | Hỗ trợ công | 374 Thôi Thi Tà Khí | Phục hồi 15%* sinh lực cương thi | imme_life_percent_add 15* | HC hiếm, TBK, RCC, GS08, TT06, CTVL, RYQ |
| 152 | Bí kiếp Tà Linh Đại Pháp | phổ thông | Ngoại công | 375 Tà Linh Đại Pháp | Khiến Oan Hồn tấn công kèm độc sát 80* điểm trong 10 giây | state_quench_posion 80* theo chiêu; state_quench_posion_effect_skill 100 theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 153 | Bí kiếp Tà Độc Công | phổ thông | Hỗ trợ công | 376 Tà Độc Công | Khiến cương thi có tỷ lệ 60%* né tránh tấn công | state_immune 60* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 154 | Bí kiếp Thi Liệt Ma Công | hiếm | Hỗ trợ công | 377 Thi Liệt Ma Công | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 334 | Phá-Vạn Độc Đoạt Mệnh Đao | Âm Thế thấp | Ngoại công | 372 Vạn Độc Đoạt Mệnh Đao | Chiêu cuối cùng kèm 1000* sát thương độc, duy trì 10 giây | state_poison_damage 1000* 10 giây | AT thấp |
| 335 | Định-Thi Bộc Đại Pháp | Âm Thế trung | Ngoại công | 369 Thi Bộc Đại Pháp | Thi thể nổ có 50%* khiến mục tiêu hỗn loạn 3 giây | state_confusion tỉ lệ 50* 3 giây | AT trung |
| 336 | Phá-Tạp Thi Tà Khí | Âm Thế trung | Ngoại công | 370 Tạp Thi Tà Khí (áp lên 169 Thi Bộc Đại Pháp (Tử)) | Khiến mục tiêu bị nổ trúng mỗi giây mất 2% sinh lực, duy trì 5* giây | state_lost_p_life_per18 2 5 giây | AT trung |
| 337 | Tấn-Tạp Thi Tà Khí | Âm Thế cao | Hỗ trợ công | 370 Tạp Thi Tà Khí (áp lên 374 Thôi Thi Tà Khí) | Giãn cách dùng Thôi Thi Tà Khí và Thi Liệt Ma Công rút ngắn 5* giây | state_cast_interval_reduce 90* | AT cao |
| 338 | Chú-Thi Bộc Đại Pháp | Âm Thế cao | Hỗ trợ công | 369 Thi Bộc Đại Pháp | Thi Bộc Đại Pháp không khiến cương thi tử vong | state_skill_convert_from_1 chiêu 369 Thi Bộc Đại Pháp; state_skill_convert_to_1 chiêu 30207 Thi Bộc Đại Pháp (Yếu Quyết mới không nổ thi) (tham số 5) | AT cao |
| 339 | Ngự-Thao Thi Thuật | Âm Thế thấp | Hỗ trợ công | 367 Thao Thi Thuật | Sức chịu đựng cương thi tăng 10%*, Bạo phòng tăng 25* | state_life_max_percent_add 10* theo chiêu; state_def_critical_point_increase 25* theo chiêu | AT thấp |

### Ngũ Độc cổ sư (trảo) (route 21, 20 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 155 | Bí kiếp Hạ Cổ Mật Phương | phổ thông | Hỗ trợ công | 348 Hạ Cổ Mật Phương | Sử dụng sẽ có tỷ lệ 100%* rút ngắn giãn cách bỏ các loại độc | imme_clear_skill_interval 4 tỉ lệ 100* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 156 | Bí kiếp Phong Cổ | phổ thông | Nội công | 351 Phong Cổ | Tốc độ thi triển Phong Cổ, Vạn Cổ Thực Thiên tăng 25%* | state_burst_enhance_rate 25* | HC, TBK, TT06, CTVL, RYQ |
| 157 | Bí kiếp Dưỡng Cổ Bí Thuật | phổ thông | Hỗ trợ phòng | 352 Dưỡng Cổ Bí Thuật | Tốc độ chế tạo thực vật tăng 400%* | state_burst_enhance_rate 400* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 158 | Bí kiếp Cuồng Phong Trảo | phổ thông | Nội công | 353 Cuồng Phong Trảo | Phạm vi thi triển tăng thêm 100%* | state_skill_use_range_add 100* | HC, TBK, TT06, CTVL, RYQ |
| 159 | Bí kiếp Độc Cổ | phổ thông | Hỗ trợ công | 354 Độc Cổ | Kéo dài thời gian duy trì 50%*, sức mạnh đối phương giảm 80* | state_strength_dec 80* theo chiêu; state_skill_persist_time_add 50* 1,16667 giây | HC, TBK, TT06, CTVL, RYQ |
| 160 | Bí kiếp Huyết Đỉnh Công | phổ thông | Hỗ trợ phòng | 355 Huyết Đỉnh Công | Di chuyển tăng 20%* | state_move_speed_percent_add 20* | HC, TBK, SK0809, TT06, CTVL, RYQ |
| 161 | Bí kiếp Huyết Cổ | phổ thông | Hỗ trợ công | 356 Huyết Cổ | Duy trì tăng 50%*, gân cốt đối phương giảm 80* | state_vitality_dec 80* theo chiêu; state_skill_persist_time_add 50* 1,16667 giây | HC, TBK, TT06, CTVL, RYQ |
| 162 | Bí kiếp Hương Cổ | phổ thông | Hỗ trợ phòng | 357 Hương Cổ | Bị công kích sẽ có 35%* tăng ngoại phòng 20%, tăng nội phòng 20% | state_physical_parmor_poi_add 20 tỉ lệ 35* 2 giây; state_magic_parmor_poi_add 20 tỉ lệ -1* 2 giây | HC, TBK, TT06, CTVL, RYQ |
| 163 | Bí kiếp Thi Cổ | phổ thông | Hỗ trợ công | 358 Thi Cổ | Kéo dài thời gian duy trì 50%*, thân pháp đối phương giảm 80* | state_dexterity_dec 80* theo chiêu; state_skill_persist_time_add 50* 1,16667 giây | HC, TBK, TT06, CTVL, RYQ |
| 164 | Bí kiếp Yêu Cổ | phổ thông | Hỗ trợ phòng | 359 Yêu Cổ | Mỗi lần triệt tiêu trạng thái phụ diện, mỗi giây phục hồi 100* điểm sinh lực, duy trì 3 giây. | state_buff_resist_life_restore_per8f 3/100* theo chiêu | HC, TBK, TT06, CTVL, RYQ |
| 165 | Bí kiếp Tâm Cổ | phổ thông | Hỗ trợ công | 360 Tâm Cổ | Duy trì tăng 50%*, nội công đối phương giảm 80* | state_energy_dec 80* theo chiêu; state_skill_persist_time_add 50* 1,16667 giây | HC, TBK, TT06, CTVL, RYQ |
| 166 | Bí kiếp Vạn Cổ Thực Thiên | phổ thông | Nội công | 361 Vạn Cổ Thực Thiên | rút ngắn giãn cách 6* giây, nội lực tiêu hao giảm 50%* | state_cast_interval_reduce 108*; state_mana_cost_reduce 50* | HC, TBK, TT06, CTVL, RYQ |
| 167 | Bí kiếp Huyễn Cổ | hiếm | Hỗ trợ phòng | 362 Huyễn Cổ | Khi sử dụng võ công có tỷ lệ 10%* không tính khoảng cách thời gian | state_interval_ignore 10* theo chiêu | HC hiếm, TBK, RCC, GS08, TT06 hiếm, CTVL, RYQ |
| 168 | Bí kiếp Tàm Cổ | hiếm | Hỗ trợ công | 363 Tàm Cổ | Tốc độ thi triển tăng 50%* | state_burst_enhance_rate 50* | HC hiếm, TBK, GS08, T09, TT06, CTVL, RYQ |
| 340 | Sinh-Yêu Cổ | Âm Thế thấp | Hỗ trợ phòng | 359 Yêu Cổ | Mỗi lần xóa trạng thái xấu, mỗi nửa giây phục hồi 500* sinh lực cho bản thân, duy trì 3 giây | state_buff_resist_life_restore_per8f 3/500* theo chiêu | AT thấp |
| 341 | Kỳ-Huyết Cổ | Âm Thế trung | Hỗ trợ công | 356 Huyết Cổ | Khiến gân cốt của mục tiêu giảm 80*, trong 5 giây giúp gân cốt của bản thân tăng 80* | state_vitality_dec 80* theo chiêu; state_add_vitality 80* 5 giây | AT trung |
| 342 | Kỳ-Tâm Cổ | Âm Thế cao | Hỗ trợ công | 360 Tâm Cổ | Khiến nội công của mục tiêu giảm 80*, trong 5 giây giúp nội công của bản thân tăng 80* | state_energy_dec 80* theo chiêu; state_add_energy 80* 5 giây | AT cao |
| 343 | Tinh-Vạn Cổ Thực Thiên | Âm Thế thấp | Hỗ trợ công | 361 Vạn Cổ Thực Thiên | Mỗi lần đánh trúng mục tiêu có 10%* phục hồi 1% nội lực bản thân | imme_mana_percent_add 1 tỉ lệ 10* | AT thấp |
| 344 | Kỳ-Thi Cổ | Âm Thế cao | Hỗ trợ công | 358 Thi Cổ | Khiến thân pháp của mục tiêu giảm 80*, trong 5 giây giúp thân pháp của bản thân tăng 80* | state_dexterity_dec 80* theo chiêu; state_add_dexterity 80* 5 giây | AT cao |
| 345 | Phá-Độc Cổ | Âm Thế trung | Nội công | 354 Độc Cổ | Sát thương cổ độc tăng 1000* | state_gu_poison_damage 1000* theo chiêu | AT trung |

### Côn Lôn thiên sư (route 23, 20 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 169 | Yếu quyết Lôi Tế | Hệ phái mới | Hỗ trợ công | 1018 Lôi Tế | Giúp tất cả các công kích hệ Lôi đều có 10%* tỷ lệ khiến mục tiêu tê liệt 1 giây | state_paralysis_attack 10* theo chiêu | VNG, CTVL, RYQ, NPC 110 |
| 170 | Yêu quyết Phông Tế | Hệ phái mới | Hỗ trợ phòng | 1019 Phong Tế | trong trạng thái hệ Phong có tỷ lệ giảm nữa sát thương 15%* | state_receive_half_damage 15* theo chiêu | VNG, CTVL, RYQ, NPC 110 |
| 171 | Yêu quyết Thiên Lôi Phù | Hệ phái mới | Nội công | 1020 Thiên Lôi Phù | Khiến tỷ lệ phòng ngự của mục tiêu giảm 25%* trong 10 giây. | state_magic_parmor_per_dec 25* 10 giây | VNG, CTVL, RYQ, NPC 110 |
| 172 | Yêu quyết Băng Phong Quyết | Hệ phái mới | Nội công | 1021 Băng Phong Quyết | Khiến điểm phòng ngự nội công mục tiêu giảm 300* trong 5 giây | state_neili_defence_point_dec 300* 5 giây | VNG, CTVL, RYQ, NPC 110 |
| 173 | Yêu quyết Ngự Phong Quyết | Hệ phái mới | Hỗ trợ phòng | 1022 Ngự Phong Quyết | Giãn cách thời gian rút ngắn 5* giây, tỷ lệ xuất chiêu 1 tăng 10%* | state_cast_interval_reduce 90*; state_sub1_rate_add 10* | VNG, CTVL, RYQ, NPC 110 |
| 174 | Yêu quyết Cuồn Lôi Phù | Hệ phái mới | Nội công | 1023 Cuồng Lôi Phù | Tăng lực công 200* | imme_damage_life 200* | VNG, CTVL, RYQ, NPC 110 |
| 175 | Yêu quyết Dương Sa Quyết | Hệ phái mới | Hỗ trợ phòng | 1025 Dương Sa Quyết | Giới hạn sinh lực tăng 15%* | state_life_max_percent_add 15* | VNG, CTVL, RYQ, NPC 110 |
| 176 | Yêu quyết Hống Lôi Phù | Hệ phái mới | Nội công | 1024 Oanh Lôi Phù | Khiến mục tiêu giãn cách sử dụng kỹ năng kéo dài 15%* trong 10 giây | state_skill_cast_interval_add 15* 10 giây | VNG, CTVL, RYQ, NPC 110 |
| 177 | Yêu quyết Canh Phong Quyết | Hệ phái mới | Nội công | 1026 Canh Phong Quyết | Khiến lực nội ngoại công mục tiêu giảm 15%* trong 10 giây. | state_p_attack_percent_dec 15* 10 giây; state_m_attack_percent_dec 15* 10 giây | VNG, CTVL, RYQ, NPC 110 |
| 178 | Yêu quyết Bạo Lôi Phù | Hệ phái mới | Nội công | 1027 Bạo Lôi Phù | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | VNG, CTVL, RYQ, NPC 110 |
| 179 | Yêu quyết Tiêu Phong Lưu Tán | Hệ phái mới | Hỗ trợ phòng | 1028 Tiên Phong Lưu Tán Quyết | Khi sinh lực dưới 35%, tỷ lệ phòng ngự ngoại công tăng 15%* | state_physical_parmor_per_add_when_life_less_than_per 35/15* theo chiêu | VNG, CTVL, RYQ, NPC 110 |
| 180 | Yêu quyết Ngũ Lôi Chính Pháp | Hệ phái mới | Nội công | 1029 Ngũ Lôi Chính Pháp Phù | Giãn cách sử dụng rút ngắn 36* giây | state_cast_interval_reduce 648* | VNG, CTVL, RYQ, NPC 110 |
| 181 | Yêu quyết Vạn Lôi Toái Tinh | Hệ phái mới | Nội công | 1030 Vạn Lôi Toái Tinh Phù | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | VNG, CTVL, RYQ, NPC 110 |
| 182 | Yêu quyết Huyền Phong Triền ý | Hệ phái mới | Hỗ trợ phòng | 1031 Huyền Phong Triền ý Quyết | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | VNG, CTVL, RYQ, NPC 110 |
| 346 | Ngưng-Huyền Phong Triền ý Quyết | Âm Thế cao | Hỗ trợ phòng | 1031 Huyền Phong Triền ý Quyết | Tỷ lệ xuất chiêu 2 tăng 5%* | state_sub2_rate_add 5* | AT cao |
| 347 | Ngự-Tiên Phong Lưu Tán Quyết | Âm Thế thấp | Hỗ trợ phòng | 1028 Tiên Phong Lưu Tán Quyết | Khi sinh lực thấp hơn 40%, tỷ lệ phòng ngự nội ngoại công tăng 15%* | state_physical_parmor_per_add_when_life_less_than_per 40/15* theo chiêu; state_magic_parmor_per_add_when_life_less_than_per 40/15* theo chiêu | AT thấp |
| 348 | Ngưng-Cuồng Lôi Phù | Âm Thế trung | Nội công | 1023 Cuồng Lôi Phù | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT trung |
| 349 | Triền-Oanh Lôi Phù | Âm Thế trung | Nội công | 1024 Oanh Lôi Phù | Khiến giãn cách dùng võ công của mục tiêu kéo dài 20%*, duy trì 10 giây | state_skill_cast_interval_add 20* 10 giây | AT trung |
| 350 | Ngự-Phong Tế | Âm Thế cao | Hỗ trợ phòng | 1019 Phong Tế | Dưới trạng thái hệ phong, miễn dịch áp chế tăng 30%* | state_block_immune 30* theo chiêu | AT cao |
| 351 | ám-Băng Phong Quyết | Âm Thế thấp | Nội công | 1021 Băng Phong Quyết | Khiến mục tiêu trong 5 giây giảm 500* điểm nội phòng. | state_neili_defence_point_dec 500* 5 giây | AT thấp |

### Minh Giáo thánh chiến (route 25, 18 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 183 | Thánh Hỏa Đao Pháp Quyết Yếu | Hệ phái mới | Ngoại công | 1054 Thánh Hỏa Đao Pháp | 75%* tỷ lệ sau khi tấn công thường sẽ phục hồi 1 ô nộ khí | imme_agggas_point 1 tỉ lệ 75* | RYQ, NPC 114 |
| 184 | Yêu quyết Kim Lư Hộ Thể | Hệ phái mới | Hỗ trợ phòng | 1055 Kim Lô Hộ Thể | Tỷ lệ 100% sau 3 giây chịu tấn công, lực đánh ngoại công tăng 10%* | state_p_attack_percent_add 10* tỉ lệ 100 3 giây | RYQ, NPC 114 |
| 185 | Yêu quyết Liệt Diêm Trảm | Hệ phái mới | Ngoại công | 1056 Liệt Dượng Trảm | Khiến tỷ lệ phòng thủ ngoại công của mục tiêu trong 10 giây giảm 25%* | state_physical_parmor_per_dec 25* 10 giây | RYQ, NPC 114 |
| 186 | Yêu quyết Sí Diêm Kích | Hệ phái mới | Hỗ trợ công | 1057 Sí Diệm Kích (áp lên 1199 Thánh Hỏa Đao Pháp (Tử)) | Công kích thường có 50%* khiến mục tiêu giảm tốc35% duy trì 2 giây | state_slow 35 tỉ lệ 50* 2 giây | RYQ, NPC 114 |
| 187 | Yêu quyết Thiên Kiếp Phần | Hệ phái mới | Ngoại công | 1058 Thiên Kiếp Phần | Tấn công khiến kẻ thù giảm nội lực 5%* | imme_mana_percent_damage 5* | RYQ, NPC 114 |
| 188 | Yêu quyết Ngưng Hỏa Bích | Hệ phái mới | Hỗ trợ phòng | 1059 Ngưng Hỏa Bích | Thời gian giãn cách rút ngắn 20* giây | state_cast_interval_reduce 360* | RYQ, NPC 114 |
| 189 | Yêu quyết Cuồng Diệm Bôn | Hệ phái mới | Ngoại công | 1060 Cuồng Diễm Bôn | 100%* tỷ lệ trong quá trình xung thích miễn dịch tất cả trạng thái phụ | state_immune tỉ lệ 100* 3 giây | RYQ, NPC 114 |
| 190 | Yêu quyết Chích Phong Toàn | Hệ phái mới | Ngoại công | 1061 Chích Phong Tuyền | Phạm vi tấn công của Toàn Phong mở rộng 9* ô | state_missle_damage_range_add 9* | RYQ, NPC 114 |
| 191 | Yêu quyết Bá Hoàng Đoạn | Hệ phái mới | Ngoại công | 1062 Bá Hoàng Đoạn | Có tỷ lệ 10%* hoàn toàn bỏ qua né tránh của mục tiêu | state_ignore_dodge 10* theo chiêu | RYQ, NPC 114 |
| 192 | Yêu quyết Khí Hóa Du Long | Hệ phái mới | Hỗ trợ phòng | 1063 Khí Hóa Du Long | Tỷ lệ vô hiệu hóa đánh lui tăng 50%* | state_knockback_immune 50* | RYQ, NPC 114 |
| 193 | Yêu quyết Dương Diêm Bạo | Hệ phái mới | Ngoại công | 1064 Dương Viêm Bạo | kèm theo sát thương 1000* | imme_damage_life 1000* | RYQ, NPC 114 |
| 194 | Yêu quyết Bạo Sát Kiếp | Hệ phái mới | Ngoại công | 1065 Bạo Sát Kình | Tỷ lệ thi triển tất cả kỹ năng của bản thân tăng 10%* duy trì 5 giây | state_cast_technique_rate 10* 5 giây | RYQ, NPC 114 |
| 352 | ám-Chích Phong Toàn | Âm Thế trung | Ngoại công | 1061 Chích Phong Tuyền | Mỗi đao có 20%* khiến kẻ thù giảm 5% nội lực | imme_mana_percent_damage 5 tỉ lệ 20* | AT trung |
| 353 | Tấn-Dương Viêm Bạo | Âm Thế thấp | Ngoại công | 1064 Dương Viêm Bạo | Giãn cách dùng võ công rút ngắn 15* | state_cast_interval_reduce 270* | AT thấp |
| 354 | Phá-Thánh Hỏa Đao Pháp | Âm Thế cao | Ngoại công | 1054 Thánh Hỏa Đao Pháp | Đánh ngoại công tăng 30%*, nội lực và thể lực tối đa giảm 10%* | state_p_attack_percent_add 30*; state_damage_mana_max 10*; state_damage_stamina_max 10* | AT cao |
| 355 | Tấn-Thánh Hỏa Đao Pháp | Âm Thế cao | Hỗ trợ phòng | 1054 Thánh Hỏa Đao Pháp (áp lên 1059 Ngưng Hỏa Bích) | Giãn cách sử dụng võ công Ngưng Hỏa Bích rút ngắn 15* giây, duy trì kéo dài 50%* | state_cast_interval_reduce 270*; state_skill_persist_time_add 50* 1,05556 giây | AT cao |
| 356 | Tinh-Ngưng Hỏa Bích | Âm Thế thấp | Hỗ trợ phòng | 1059 Ngưng Hỏa Bích | Trong thời gian duy trì, bị tấn công có 50%* phục hồi 5 điểm nội lực | imme_mana_point_add 5 tỉ lệ 50* | AT thấp |
| 357 | Ngự-Kim Lô Hộ Thể | Âm Thế trung | Hỗ trợ phòng | 1055 Kim Lô Hộ Thể | Khi duy trì hiệu quả, miễn dịch choáng và định thân tăng 20%* | state_vertigo_immune 20* theo chiêu; state_fetter_immune 20* theo chiêu | AT trung |

### Minh Giáo trận binh (route 26, 18 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 195 | Quang Minh Bút Pháp Quyết Yếu | Hệ phái mới | Hỗ trợ công | 1084 Quang Minh Bút Pháp | Điềm chính xác vĩnh viễn tăng 100%* | state_accuracy_percent_adjust 100* | RYQ, NPC 114 |
| 196 | Yêu quyết Kim Tỏa Trận | Hệ phái mới | Hỗ trợ công | 1085 Kim Tỏa Trận | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 197 | Yêu quyết Yến Kỳ Lệnh | Hệ phái mới | Ngoại công | 1086 Yến Kỳ Lệnh | Thời gian giãn cách rút ngắn 5* giây | state_cast_interval_reduce 90* | RYQ, NPC 114 |
| 198 | Yêu quyết Huyền Thủy Trận | Hệ phái mới | Hỗ trợ công | 1087 Huyền Thủy Trận | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 199 | Yêu quyết Phong Binh Lệnh | Hệ phái mới | Hỗ trợ phòng | 1088 Phong Binh Lệnh | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 200 | Yêu quyết Bàn Mộc Trận | Hệ phái mới | Hỗ trợ công | 1089 Bàn Mộc Trận | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 201 | Yêu quyết Tấn ảnh Lệnh | Hệ phái mới | Hỗ trợ phòng | 1090 Tấn ảnh Lệnh | Thời gian giãn cách rút ngắn 45* giây | state_cast_interval_reduce 810* | RYQ, NPC 114 |
| 202 | Yêu quyết Càn Khôn Nghị Chuyển | Hệ phái mới | Hỗ trợ phòng | 1091 Càn Khôn Nghịch Chuyển | Sau khi trao đổi, tốc độ di chuyển của 10 mục tiêu giảm 10%* duy trì 2 giây | state_slow 10* 2 giây | RYQ, NPC 114 |
| 203 | Yêu quyết Nghiệp Hỏa Trận | Hệ phái mới | Ngoại công | 1092 Nghiệp Hỏa Trận | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 204 | Yêu quyết Thổ Lao Trận | Hệ phái mới | Hỗ trợ phòng | 1093 Thổ Lao Trận | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 205 | Yêu quyết Ngũ Linh Tán Nguyên | Hệ phái mới | Ngoại công | 1094 Ngũ Linh Tán Nguyên | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 206 | Yêu quyết Ngũ Linh Quy Nguyên | Hệ phái mới | Hỗ trợ phòng | 1095 Ngũ Linh Quy Nguyên | Tăng tỷ lệ phòng thủ nội ngoại công của mục tiêu 5%* | state_physical_parmor_poi_add 5* theo chiêu; state_magic_parmor_poi_add 5* theo chiêu | RYQ, NPC 114 |
| 358 | Ngưng-Ngũ Linh Tán Nguyên | Âm Thế cao | Ngoại công | 1094 Ngũ Linh Tán Nguyên | Tỷ lệ xuất chiêu 2 tăng 5%* | state_sub2_rate_add 5* | AT cao |
| 359 | Ngưng-Ngũ Linh Quy Nguyên | Âm Thế trung | Hỗ trợ phòng | 1095 Ngũ Linh Quy Nguyên | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT trung |
| 360 | Tật-Thổ Lao Trận | Âm Thế thấp | Hỗ trợ phòng | 1093 Thổ Lao Trận | Sau khi cắm cờ Thổ Lao Trận, tốc độ di chuyển của bản thân tăng 20%*, duy trì 3 giây | state_move_speed_percent_add 20* 3 giây | AT thấp |
| 361 | Triển-Càn Khôn Nghịch Chuyển | Âm Thế thấp | Hỗ trợ phòng | 1091 Càn Khôn Nghịch Chuyển | Khoảng cách xuất chiêu tăng 40%* | state_skill_use_range_add 40* | AT thấp |
| 362 | Ngưng-Quang Minh Bút Pháp | Âm Thế trung | Hỗ trợ công | 1084 Quang Minh Bút Pháp | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT trung |
| 363 | Tấn-Phong Binh Lệnh | Âm Thế cao | Hỗ trợ phòng | 1088 Phong Binh Lệnh | Giãn cách dùng võ công rút ngắn 5* giây | state_cast_interval_reduce 90* | AT cao |

### Minh Giáo huyết nhân (route 27, 18 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 207 | Đoạn Cốt Trảo Quyết Yếu | Hệ phái mới | Nội công | 1132 Đoạn Cốt Trảo | Phạm vi xuất chiêu mở rộng 150%* | state_skill_use_range_add 150* | RYQ, NPC 114 |
| 208 | Yêu quyết Phù Thương ấn | Hệ phái mới | Nội công | 1133 Hủ Thương ấn | Trong 3 giây khiến tốc độ di chuyển của mục tiêu giảm 40%* | state_slow 40* 3 giây | RYQ, NPC 114 |
| 209 | Yêu quyết Thanh Dực Bộ Pháp | Hệ phái mới | Hỗ trợ phòng | 1134 Thanh Dực Bộ Pháp | 75%* sau khi sử dụng, bản thân tăng 40% tốc độ di chuyển duy trì 3 giây | state_move_speed_percent_add 40 tỉ lệ 75* 3 giây | RYQ, NPC 114 |
| 210 | Yêu quyết Bàng Huyết ấn | Hệ phái mới | Nội công | 1135 Băng Huyết ấn | Tỷ lệ xuất chiêu tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 114 |
| 211 | Yêu quyết Khấp Huyết ấn | Hệ phái mới | Nội công | 1136 Hấp Huyết ấn | Giới hạn sinh lực vĩnh viễn tăng 15%* | state_life_max_percent_add 15* | RYQ, NPC 114 |
| 212 | Yêu quyết Hàn Huyết ấn | Hệ phái mới | Hỗ trợ công | 1137 Hàn Huyết ấn | Giãn cách sử dụng rút ngắn 15* giây | state_cast_interval_reduce 270* | RYQ, NPC 114 |
| 213 | Yêu quyết Xích Cốt ấn | Hệ phái mới | Hỗ trợ công | 1138 Thích Cốt ấn | Lực tấn công cơ bản nội công tăng 10%* | state_m_attack_percent_add 10* | RYQ, NPC 114 |
| 214 | Yêu quyết Truy Hồn ấn | Hệ phái mới | Nội công | 1139 Truy Hồn ấn | Giãn cách sử dụng rút ngắn 36* giây | state_cast_interval_reduce 648* | RYQ, NPC 114 |
| 215 | Yêu quyết Sát Kinh Trao | Hệ phái mới | Nội công | 1140 Thí Cảnh Trảo | Khiến tỷ lệ phòng thủ nội công của mục tiêu trong 10 giây giảm 25%* | state_magic_parmor_per_dec 25* 10 giây | RYQ, NPC 114 |
| 216 | Yêu quyết Hàn Băng Huyết Chương | Hệ phái mới | Hỗ trợ phòng | 1141 Hàn Băng Huyết Chướng | Điểm né tránh vĩnh viễn tăng 100%* | state_dodge_percent_adjust 100* | RYQ, NPC 114 |
| 217 | Yêu quyết Hóa Huyết ấn | Hệ phái mới | Hỗ trợ phòng | 1142 Hóa Huyết ấn | Tỷ lệ miễn dịch hỗn loạn 45%* | state_confusion_immune 45* | RYQ, NPC 114 |
| 218 | Yêu quyết Vận Thương ấn | Hệ phái mới | Nội công | 1143 Vẫn Thương ấn | Tiêu hao sinh lực bản thân giảm 10%* | state_life_cost_reduce 10* | RYQ, NPC 114 |
| 364 | Sinh-Vẫn Thương ấn | Âm Thế thấp | Hỗ trợ công | 1143 Vẫn Thương ấn | Sinh lực cần tốn khi dùng kỹ năng giảm 50%* | state_life_cost_reduce 50* | AT thấp |
| 365 | Tấn-Hàn Băng Tâm Pháp | Âm Thế cao | Hỗ trợ công | 1131 Hàn Băng Tâm Pháp (áp lên 1132 Đoạn Cốt Trảo) | Tốc độ xuất chiêu của Đoạn Cốt Trảo tăng 20%* | state_burst_enhance_rate 20* | AT cao |
| 366 | Ngự-Hàn Băng Tâm Pháp | Âm Thế thấp | Hỗ trợ phòng | 1131 Hàn Băng Tâm Pháp | Vô cụ +30* điểm | state_destiny_armor_point_add 30* | AT thấp |
| 367 | ấn-Hàn Băng Tâm Pháp | Âm Thế cao | Hỗ trợ công | 1131 Hàn Băng Tâm Pháp (áp lên 1133 Hủ Thương ấn) | Tốc độ xuất chiêu của Hủ Thương ấn, Hàn Huyết ấn, Băng Huyết ấn, Truy Hồn ấn, Vẫn Thương ấn tăng 50%*, nhưng tỷ lệ phòng ngự nội ngoại công giảm 10%* | state_burst_enhance_rate 50*; state_magic_parmor_per_dec 10*; state_physical_parmor_per_dec 10* | AT cao |
| 368 | Tấn-Hủ Thương ấn | Âm Thế trung | Nội công | 1133 Hủ Thương ấn | Giãn cách dùng võ công rút ngắn 60* giây | state_cast_interval_reduce 1080* | AT trung |
| 369 | Định-Đoạn Cốt Trảo | Âm Thế trung | Nội công | 1132 Đoạn Cốt Trảo | Có 5%* khiến mục tiêu hỗn loạn 1 giây | state_confusion tỉ lệ 5* 1 giây | AT trung |

### Thúy Yên vũ tiên (route 29, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 219 | Yếu quyết Khởi Vũ | Hệ phái mới | Hỗ trợ công | 1166 Khởi Vũ | Trong trạng thái Khởi Vũ tỷ lệ ngưng chiêu vũ đạo giảm 10%* | state_interrupt_rate_dec 10* theo chiêu | VNG, CTVL, RYQ, NPC 118 |
| 220 | Yếu quyết Linh Miêu Vận | Hệ phái mới | Ngoại công | 1167 Linh Miêu Vận | Tăng sát thương Linh Miêu Vận đối với quái 150%* | state_attack_npc_add_spec 150* 1,05556 giây | VNG, CTVL, RYQ, NPC 118 |
| 221 | Yếu quyết Vũ Vân Tâm Pháp | Hệ phái mới | Hỗ trợ phòng | 1168 Vũ Vân Tâm Pháp | Trong trạng thái Khởi Vũ có 50%* tỷ lệ hồi đánh lui, đánh ngã | state_knockdown_immune 50*; state_knockback_immune 50* | VNG, CTVL, RYQ, NPC 118 |
| 222 | Yếu quyết Mị Hoa | Hệ phái mới | Ngoại công | 1169 Mị Hoa | Giãn cách sử dụng rút ngắn 5* giây | state_cast_interval_reduce 90* | VNG, CTVL, RYQ, NPC 118 |
| 223 | Yếu quyết Đoạn Vân | Hệ phái mới | Hỗ trợ phòng | 1170 Đoạn Vân Quyết  | Giãn cách sử dụng rút ngắn 4* giây | state_cast_interval_reduce 72* | VNG, CTVL, RYQ, NPC 118 |
| 224 | Yếu quyết Thu Nguyệt Vũ | Hệ phái mới | Ngoại công | 1171 Thu Nguyệt Phú | Giảm điểm phòng ngự mục tiêu 350* | state_physical_def_point_dec 350* theo chiêu | VNG, CTVL, RYQ, NPC 118 |
| 225 | Yếu quyết Thiên Lại Tâm Kinh | Hệ phái mới | Hỗ trợ phòng | 1172 Thiên Lại Tâm Kinh | Trì hoãn tỷ lệ miễn dịch 100%* | state_attack_burst_dec_immune 100* | VNG, CTVL, RYQ, NPC 118 |
| 226 | Yếu quyết Điệp Uyên | Hệ phái mới | Ngoại công | 1173 Điệp Oán | 20%* tỷ lệ khiến kẻ địch định thân 2 giây | state_fetter 1 tỉ lệ 20* 2 giây | VNG, CTVL, RYQ, NPC 118 |
| 227 | Yếu quyết Thiên Hỏa Diệm Dương | Hệ phái mới | Hỗ trợ công | 1174 Thiên Hỏa Diễm Dương | tăng tỷ lệ chính xác của đồng đội 5%* | state_accuracy_percent_adjust 5* theo chiêu; state_attack_rate_percent_add 10* theo chiêu | VNG, CTVL, RYQ, NPC 118 |
| 228 | Đạp Vân Xảo Bộ Quyết Yếu | Hệ phái mới | Hỗ trợ phòng | 1175 Đạp Vân Xảo Bộ | 75%* tỷ lệ sau khi sử dụng tốc độ di chuyển bản thân tăng 40% trong 3 giây | state_move_speed_percent_add 40 tỉ lệ 75* 3 giây | VNG, CTVL, RYQ, NPC 118 |
| 229 | Yếu quyết Mộng Xà | Hệ phái mới | Ngoại công | 1176 Mộng Xà | Trong quá trình Mộng Xà tăng lực công kích nội ngoại công 100%* nhưng phải trong trạng thái bị định thân | state_p_attack_percent_add 100* 1,05556 giây; state_fetter 1 tỉ lệ 200 1,05556 giây | VNG, CTVL, RYQ, NPC 118 |
| 370 | Phá-Vũ Vân Tâm Pháp | Âm Thế cao | Hỗ trợ công | 1168 Vũ Vân Tâm Pháp (áp lên 1171 Thu Nguyệt Phú) | Khi xuất chiêu Thu Nguyệt Phú có 20%* khiến sức mạnh của bản thân tăng 50* điểm, duy trì 6 giây | state_add_strength 50* tỉ lệ 20* 6 giây | AT cao |
| 371 | Ngự-Thiên Lại Tâm Kinh | Âm Thế trung | Hỗ trợ phòng | 1172 Thiên Lại Tâm Kinh | Tỷ lệ miễn dịch định thân tăng 20%* | state_fetter_immune 20* | AT trung |
| 372 | Ngự-Thiên Hỏa Diễm Dương | Âm Thế trung | Hỗ trợ phòng | 1174 Thiên Hỏa Diễm Dương | Cho mục tiêu tăng vô cụ 30* điêm | state_destiny_armor_point_add 30* theo chiêu | AT trung |
| 373 | Định-Mộng Xà | Âm Thế cao | Ngoại công | 1176 Mộng Xà | Có 10%tỷ lệ khiến kẻ địch định thân 2 giây,trong lúc xuất chiêu tỷ lệ phòng ngự của nội công bản thân giảm10%* | state_fetter tỉ lệ 10 2 giây; state_magic_parmor_per_dec 10* khi đủ điều kiện | AT cao |
| 374 | Ngưng-Mộng Xà | Âm Thế thấp | Ngoại công | 1176 Mộng Xà | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |
| 375 | Ngưng-Điệp Oán | Âm Thế thấp | Ngoại công | 1173 Điệp Oán | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | AT thấp |

### Thúy Yên linh nữ (route 30, 17 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 230 | Yếu quyết Lạc Hoa Quyết | Hệ phái mới | Ngoại công | 1219 Lạc Hoa Quyết | Đòn cuối kèm độc sát 100* điểm trong 10 giây | state_poison_damage 100* 10 giây | VNG, CTVL, RYQ, NPC 118 |
| 231 | Yếu quyết Đào Hoa Chương | Hệ phái mới | Hỗ trợ công | 1220 Đào hoa chương | Giãn cách sử dụng rút ngắn 5* giây | state_cast_interval_reduce 90* | VNG, CTVL, RYQ, NPC 118 |
| 232 | Yếu quyết Bách Hoa Tâm Kinh | Hệ phái mới | Ngoại công | 1221 Bách Hoa Tâm Kinh | Giãn cách sử dụng rút ngắn 5* giây | state_cast_interval_reduce 90* | VNG, CTVL, RYQ, NPC 118 |
| 233 | Yếu quyết Tỏa Tâm Quyết | Hệ phái mới | Ngoại công | 1222 Tỏa Tâm Quyết | Khiến mục tiêu tỷ lệ phòng ngự ngoại công giảm 25%* trong 10 giây | state_physical_parmor_per_dec 25* 10 giây | VNG, CTVL, RYQ, NPC 118 |
| 234 | Yếu quyết Hoàn Thần Thuật | Hệ phái mới | Hỗ trợ phòng | 1223 Hoàn Thần Thuật | Mỗi 1/2 giây hồi sinh lực 100* điểm, duy trì 10 giây | state_life_restore_per8f 100* 10 giây | VNG, CTVL, RYQ, NPC 118 |
| 235 | Yếu quyết Linh Động Quyết | Hệ phái mới | Hỗ trợ công | 1224 Linh Động Quyết | Định thân, thời gian giảm tốc rút ngắn 50%* | state_fetter_time_dec 50*; state_slow_time_dec 50* | VNG, CTVL, RYQ, NPC 118 |
| 236 | Yếu quyết Mê Xảo Quyết | Hệ phái mới | Hỗ trợ công | 1225 Mê Xảo Quyết | Tỷ lệ vô hiệu hỗn loạn tăng 50%* | state_confusion_immune 50* | VNG, CTVL, RYQ, NPC 118 |
| 237 | Yếu quyết Tiên Lư Hương | Hệ phái mới | Hỗ trợ công | 1226 Tiên Lư Hương | Giãn cách sử dụng rút ngắn 45* giây | state_cast_interval_reduce 810* | VNG, CTVL, RYQ, NPC 118 |
| 238 | Yếu quyết Bách Điệp Nghênh Hương Quyết | Hệ phái mới | Ngoại công | 1227 Bách Điệp Nghênh Hương Quyết | Phạm vi sát thương tăng 9* ô | state_missle_damage_range_add 9* | VNG, CTVL, RYQ, NPC 118 |
| 239 | Yếu quyết Điệp Luyến Hoa | Hệ phái mới | Hỗ trợ phòng | 1228 Điệp Luyến Hoa | Điểm phòng ngự nội ngoại công tăng 100* | state_i_defence_point_add 100*; state_o_defence_point_add 100* | VNG, CTVL, RYQ, NPC 118 |
| 240 | Yếu quyết Ngọc Long Xuyên Nguyệt | Hệ phái mới | Ngoại công | 1229 Ngọc Long Xuyên Nguyệt Quyết | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | VNG, CTVL, RYQ, NPC 118 |
| 376 | Phá-Tiên Lư Hương | Âm Thế trung | Hỗ trợ công | 1226 Tiên Lư Hương | Sát thương tăng thêm 500* | state_damage_point 500* theo chiêu | AT trung |
| 377 | Phá-Đào Hoa Chương | Âm Thế thấp | Hỗ trợ công | 1220 Đào hoa chương (áp lên 1234 Đào Hoa Chương (Điêu)) | Hiệu quả duy trì kéo dài 100%* | state_skill_persist_time_add 100* 0,555556 giây | AT thấp |
| 378 | Hóa-Hoàn Thần Thuật | Âm Thế cao | Hỗ trợ phòng | 1223 Hoàn Thần Thuật | Xua tan 2 hiệu quả cổ độc cho bản thân | state_skill_convert_from_1 chiêu 1223 Hoàn Thần Thuật; state_skill_convert_to_1 chiêu 30217 Hoàn Thần Thuật (Yếu Quyết Mới) (tham số 6) | AT cao |
| 379 | Sinh-Điệp Luyến Hoa | Âm Thế thấp | Hỗ trợ phòng | 1228 Điệp Luyến Hoa | Mỗi 10 giây phục hồi thêm sinh lực 1000* | state_life_per10s_anytime 1000* | AT thấp |
| 380 | Tấn-Hoàn Thần Thuật | Âm Thế trung | Hỗ trợ phòng | 1223 Hoàn Thần Thuật | Giãn cách dùng Hoàn Thần Thuật rút ngắn 30* giây | state_cast_interval_reduce 540* | AT trung |
| 381 | Phá-Bách Hoa Ngọc Lộ Công | Âm Thế cao | Hỗ trợ công | 1217 Bách Hoa Ngọc Lộ Công (áp lên 1226 Tiên Lư Hương) | Giãn cách dùng Tiên Lư Hương rút ngắn 60* giây | state_cast_interval_reduce 1080* | AT cao |

### Đường Môn nhậm hiệp (hệ mới) (route 31, 16 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 382 | Linh Lung Thích Quyết | Hệ phái mới | Ngoại công | 1873 Linh Lung Thích | Tỷ lệ xuất chiêu 1 tăng 10%* | state_sub1_rate_add 10* | RYQ, NPC 46 |
| 383 | Linh Tê Truy Mệnh Quyết | Hệ phái mới | Ngoại công | 1874 Linh Tê Truy Mệnh | Sau khi đánh trúng có 10%* khiến mục tiêu định thân 2 giây | state_fetter 10 tỉ lệ 10* 2 giây; state_fetter 10* tỉ lệ 10* 2 giây | RYQ, NPC 46 |
| 384 | Sát ý Quyết | Hệ phái mới | Hỗ trợ công | 1875 Sát ý | Tốc độ xuất chiêu tăng 10%* | state_burst_enhance_rate 10* | RYQ, NPC 46 |
| 385 | Bích Lạc Nhẫn Quyết | Hệ phái mới | Ngoại công | 1876 Bích Lạc Nhẫn | Sau khi đánh trúng có 25%* hoàn trả 3 điểm sát ý | imme_agggas_point 3 tỉ lệ 25* | RYQ, NPC 46 |
| 386 | Kinh Hồng Đoạn Quyết | Hệ phái mới | Hỗ trợ công | 1877 Kinh Hồng Đoạn | Thời gian giãn cách rút ngắn 5* giây | state_cast_interval_reduce 90* | RYQ, NPC 46 |
| 387 | Thê Phong Đoạt Quyết | Hệ phái mới | Ngoại công | 1878 Thê Phong Đoạt | Khiến mục tiêu trong 10 giây giảm 25%* ngoại phòng | state_physical_parmor_per_dec 25* 10 giây | RYQ, NPC 46 |
| 388 | Hỗn Độn Đấu Phách Quyết | Hệ phái mới | Hỗ trợ công | 1879 Hỗn Độn Đấu Phách | Thời gian giãn cách rút ngắn 15* giây | state_cast_interval_reduce 270* | RYQ, NPC 46 |
| 389 | Toái Mộng Băng Quyết | Hệ phái mới | Ngoại công | 1880 Toái Mộng Băng | Khi thi triển, ngoại công bản thân tăng 25%* | state_p_attack_percent_add 25* 1 giây | RYQ, NPC 46 |
| 390 | Lưu Tinh Cản Nguyệt Quyết | Hệ phái mới | Hỗ trợ công | 1881 Lưu Tinh Cản Nguyệt | Tăng tỷ lệ đạn xuyên qua 100%* | state_pierce_attack 100* 1,5 giây | RYQ, NPC 46 |
| 391 | Yên Vũ Mê Li Quyết | Hệ phái mới | Ngoại công | 1882 Yên Vũ Mê Li | Tỷ lệ gián đoạn khi dùng kỹ năng giảm 100%* , tỷ lệ giảm nửa sát thương phải chịu tăng 25%* | state_interrupt_rate_dec 100* 2,5 giây; state_receive_half_damage 25* 2,5 giây | RYQ, NPC 46 |
| 403 | Phá-Linh Lung Thích | Âm Thế thấp | Hỗ trợ công | 1874 Linh Tê Truy Mệnh (áp lên 1873 Linh Lung Thích) | Kèm lực tấn công 1000* | imme_damage_life 1000* | AT thấp |
| 404 | Ngưng-Lưu Tinh Cản Nguyệt | Âm Thế trung | Ngoại công | 1881 Lưu Tinh Cản Nguyệt | Xác suất kích hoạt chiêu thức tăng 10%* | state_sub1_rate_add 10* | AT trung |
| 405 | Phá-Mị ảnh Tâm Pháp | Âm Thế cao | Hỗ trợ công | 1872 Mị ảnh Tâm Pháp | Tăng Bạo kích 20* điểm | state_critical_point_increase 20* | AT cao |
| 406 | Ngưng-Toái Mộng Băng | Âm Thế thấp | Ngoại công | 1880 Toái Mộng Băng | Sau khi trúng, 25%* nhận lại 3 điểm Sát ý | imme_agggas_point 3 tỉ lệ 25* | AT thấp |
| 407 | Ngự-Sát ý | Âm Thế trung | Hỗ trợ phòng | 1875 Sát ý | Tăng Vô cụ 50* điểm | state_destiny_armor_point_add 50* | AT trung |
| 408 | Ngự-Hỗn Độn Đấu Phách | Âm Thế cao | Hỗ trợ phòng | 1879 Hỗn Độn Đấu Phách | Chịu sát thương chí tử sẽ không bị tử vong 1 lần, đồng thời hồi 15000* sinh lực | state_shelter_new 15000* theo chiêu | AT cao |

### Côn Lôn kiếm tôn (hệ mới) (route 32, 18 yếu quyết)

| ID | Tên | Bậc | Dòng hỗ trợ | Chiêu | Tác dụng (số gốc, * nhân theo mật tịch) | Thuộc tính gốc | Nguồn |
|---|---|---|---|---|---|---|---|
| 392 | Tàn Vân Kiếm Canh Quyết | Hệ phái mới | Ngoại công | 1886 Tàn Vân Kiếm Canh | Trong 10 giây, khiến nội ngoại phòng của mục tiêu giảm 25%* | state_physical_parmor_per_dec 25* 10 giây; state_magic_parmor_per_dec 25* 10 giây | RYQ, NPC 110 |
| 393 | Nhân Kiếm Hợp Nhất Quyết | Hệ phái mới | Ngoại công | 1887 Nhân Kiếm Hợp Nhất | Tốc độ tấn công tăng 20%* | state_attack_speed_add 20* | RYQ, NPC 110 |
| 394 | Luyện Kiếm-Sí Hàn Quyết | Hệ phái mới | Hỗ trợ công | 1888 Luyện Kiếm-Sí Hàn | Tỷ lệ xuất chiêu 1 tăng 10%* , duy trì kéo dài 25%* | state_sub1_rate_add 10*; state_skill_persist_time_add 25* | RYQ, NPC 110 |
| 395 | Đoạn Thủy Kiếm Canh | Hệ phái mới | Ngoại công | 1891 Đoạn Thủy Kiếm Canh | Kiếm khí sẽ tổn hao 5%* thể lực của kẻ thù | imme_stamina_percent_damage 5* | RYQ, NPC 110 |
| 396 | Luyện Kiếm-Thiên Minh Quyết | Hệ phái mới | Hỗ trợ công | 1889 Luyện Kiếm-Thiên Minh | Tỷ lệ xuất chiêu 1 tăng 10%* , duy trì kéo dài 25%* | state_sub1_rate_add 10*; state_skill_persist_time_add 25* | RYQ, NPC 110 |
| 397 | Linh Kiếm Triệu Hồi Quyết | Hệ phái mới | Hỗ trợ công | 1894 Triệu Hồi Linh Kiếm | Sau khi xuất chiêu nhận được 1 hộ thuẫn hút 1000* sát thương, duy trì 2 giây | state_physical_damage_absorb 1000* 2 giây; state_magic_damage_absorb 1000* 2 giây | RYQ, NPC 110 |
| 398 | Luyện Kiếm-Phong Cận Quyết | Hệ phái mới | Hỗ trợ công | 1890 Luyện Kiếm-Phong Cận | Tỷ lệ xuất chiêu 1 tăng 10%* , duy trì kéo dài 25%* | state_sub1_rate_add 10*; state_skill_persist_time_add 25* | RYQ, NPC 110 |
| 399 | Bạo Lôi Kiếm Canh Quyết | Hệ phái mới | Ngoại công | 1892 Bạo Lôi Kiếm Canh | Tấn công bản thể gây thêm 20%* ngã ra sau | state_retrusive_rate_add 20* 1 giây | RYQ, NPC 110 |
| 400 | Kiếm ý Xạ Quyết | Hệ phái mới | Hỗ trợ công | 1895 Kiếm ý Phản Xạ | Thời gian duy trì kéo dài 100%* | state_skill_persist_time_add 100* | RYQ, NPC 110 |
| 401 | Kiếm Thủ Không Minh Quyết | Hệ phái mới | Hỗ trợ công | 1896 Kiếm Thủ Không Minh | Tốc độ xuất chiêu của kẻ địch giảm 25%* | state_burst_dec_rate 25* 2 giây | RYQ, NPC 110 |
| 402 | Hồi Phong Kiếm Canh Quyết | Hệ phái mới | Ngoại công | 1893 Hồi Phong Kiếm Canh | Thời gian giãn cách rút ngắn 15* giây | state_cast_interval_reduce 270* | RYQ, NPC 110 |
| 409 | Ngưng-Kiếm Thủ Không Minh | Âm Thế thấp | Hỗ trợ phòng | 1896 Kiếm Thủ Không Minh | Tăng phạm vi hiệu quả Thủ Hộ 3* ô | state_missle_damage_range_add 3* | AT thấp |
| 410 | ám-Đoạn Thủy Kiếm Canh | Âm Thế trung | Hỗ trợ công | 1891 Đoạn Thủy Kiếm Canh | Sau khi trúng, 10%* khiến mục tiêu bị Định Thân 2 giây | state_fetter 10 tỉ lệ 10* 2 giây | AT trung |
| 411 | Ngự-Triệu Hồi Linh Kiếm | Âm Thế cao | Hỗ trợ phòng | 1894 Triệu Hồi Linh Kiếm | Sau khi xuất chiêu nhận được 1 hộ thuẫn hút 10000* sát thương, duy trì 2 giây | state_physical_damage_absorb 10000* 2 giây; state_magic_damage_absorb 10000* 2 giây | AT cao |
| 412 | Ngưng-Hồi Phong Kiếm Canh | Âm Thế thấp | Ngoại công | 1893 Hồi Phong Kiếm Canh | Trong 10 giây, khiến tỉ lệ nội ngoại công của mục tiêu giảm 25%* | state_physical_parmor_per_dec 25* 10 giây; state_magic_parmor_per_dec 25* 10 giây; state_missle_damage_range_add 3* | AT thấp |
| 413 | Ngự-Kiếm ý Phản Xạ | Âm Thế trung | Hỗ trợ phòng | 1895 Kiếm ý Phản Xạ | Trong thời gian hiệu lực, bị sát thương sẽ gây 10000* sát thương lên người tấn công | state_magic_damage_point_rebound 10000* theo chiêu; state_physic_damage_point_rebound 10000* theo chiêu | AT trung |
| 414 | Phá-Nhân Kiếm Hợp Nhất | Âm Thế cao | Hỗ trợ công | 1887 Nhân Kiếm Hợp Nhất | Tăng Bạo kích 20* điểm | state_critical_point_increase 20* | AT cao |
| 415 | Phá-Triệu Hồi Linh Kiếm | Âm Thế cao | Hỗ trợ công | 1894 Triệu Hồi Linh Kiếm | Sau khi xuất chiêu, tăng Phá địch 50* điểm, duy trì 2 giây | state_destiny_attack_point_add 50* 2 giây | AT cao |

## 6. Mật tịch (sách)

`book.txt` có 227 cuốn: 200 cuốn 0/107 (ô mật tịch chính) và 27 cuốn 0/112 (mật tịch mở rộng). Cột của bảng gồm: 6 âm dương (0 không, 1 âm, 2 dương), 7 id chiêu mật tịch (có thể hai id, chiêu và tâm pháp của nó), 8–15 bốn cặp số của bốn dòng hỗ trợ, 16–17 một cặp ghi "Số phụ lục mật tịch" và "Tầng thứ", 24 cấp đeo, 25 phẩm chất, 27 hệ phái. Đủ từng cuốn có trong `mat_tich.tsv`.

### 6.1 Nhóm mật tịch và số của từng nhóm

Cột "tăng trưởng" và "khởi điểm" là cách gọi theo giả thuyết ở mục 2.6; tên gốc là "Thêm …: nhỏ nhất; lớn nhất" và "Tầng thứ". Dòng chính là các dòng hợp với hệ phái, dòng phụ là dòng công của loại đòn hệ phái không dùng (hệ ngoại công thì dòng nội công là dòng phụ, và ngược lại).

| Nhóm | Mã (0/107/…) | Cấp đeo | Tăng trưởng dòng chính (cột 8/10/12/14) | Tăng trưởng dòng phụ | Khởi điểm dòng chính (cột 9/11/13/15) | Khởi điểm dòng phụ | Cột 16; 17 | Phẩm chất (cột 25) | Điểm tu luyện tới cấp 99 |
|---|---|---|---|---|---|---|---|---|---|
| Sư môn sơ cấp, mỗi hệ hai cuốn "Mật tịch" và "Tâm Pháp" | 1–28, 180–191, 228–229, 232–233 | 45 | 20;40 đến 60;120 | 10;20 | 10;20 đến 30;50 | 0;10 | 20;30; 10 | 0;60 | 18.800 |
| Sư môn trung cấp | 166–179, 198–203, 230, 234 | 75 | 20;40 đến 60;120 | 10;20 | 10;20 đến 30;50 | 0;10 | 20;30; 10 | 0;60 | 28.200 |
| Chân Quyển | 204–223, 231, 235 | 75 | 20;40 đến 60;120 (đa số 60;120) | 10;20 | 10;20 đến 30;50 | 0;10 | 20;30; 10 | 0;60 | 28.200 |
| Chân Quyển cao cấp | 30001–30017, 30035–30037, 30041, 30043 | 75 | 150;150 | 10;10 | 30;50 | 0;10 | 20;30; 10 | 0;60 | 28.200 |
| Chân Quyển siêu cấp | 30018–30034, 30038–30040, 30042, 30044 | 75 | 200;200 | 10;10 | 30;50 | 0;10 | 30;30; 10 (vài cuốn 20;30) | 0;60 | 28.200 |
| Bí Điển | 30045–30066 | 90 | 200;200 | 10;10 | 30;50 | 0;10 | 30;30; 10 | 0;60 | 28.200 |
| Mật tịch phổ thông (quái rơi) | 51–66 | 1–55 | 10;20 đến 50;100, không chia chính phụ | | 0 đến 30;50 | | khác nhau từng cuốn | 30;60, 60 hoặc 0;60 | 147 đến 18.800 |
| Võ công đặc biệt, bảo điển | 67–77, 79–83, 151–154 | 60–95 | trống | | trống | | trống | 0 | không có trong bảng tu luyện |
| Ngũ Hành, Bách Thảo, Tứ Linh | 155–157, 159–165 | 55–80 | 40;80 đến 50;100 | | 20;40 đến 30;50 | | 20;30; 10 hoặc 40; 0 | 0;60 hoặc 40 | 18.800 đến 75.200 |
| Mật tịch mở rộng (0/112) | 78, 101–114, 158, 192–197, 224–226, 236–237 | 79–85 | 0 | 0 | 0 | 0 | 0 | 0, 30 hoặc 40 | 37.600 đến 115.400 |

Ở bậc sơ cấp, hai cuốn của cùng hệ phái chia nhau dòng mạnh: cuốn "Mật tịch" cao ở dòng công (ví dụ Kim Cang Phục Ma kinh ngoại công 60;120, hỗ trợ phòng 40;80), cuốn "Tâm Pháp" cao ở dòng phòng (Kim Cang Phục Ma Tâm Pháp ngoại công 40;80, hỗ trợ phòng 60;120). Từ Chân Quyển trở lên cả ba dòng chính đều cao như nhau. Mật tịch 0/112 không có dòng hỗ trợ và cột phụ lục bằng 0, nên không khảm được yếu quyết (suy luận từ bảng).

### 6.2 Mật tịch sư môn theo hệ phái

| Route | Hệ phái | Sơ cấp, cấp 45 | Trung cấp, cấp 75 | Chân Quyển, cấp 75 | Cao cấp; Siêu cấp | Bí Điển, cấp 90 | Trấn phái (0/112, cấp 85) |
|---|---|---|---|---|---|---|---|
| 2 | Thiếu Lâm tục gia (đao, côn) | 1 Kim Cang Phục Ma kinh; 2 Kim Cang Phục Ma Tâm Pháp | 166 Kim Cang Bát Nhã Kinh | 204 Kim Cang Bát Nhã Chân Quyển | 30001; 30018 | 30045 [Bí Điển] Mật Tịch Kim Cang Bát Nhã | 101 Dịch Cân Kinh (32 Dịch Cân Kinh) |
| 3 | Thiếu Lâm thiền tăng (trượng) | 5 Vô Trần Mật tịch; 6 Vô Trần Tâm Pháp | 168 Vô Trần Bồ Đề Kinh | 206 Vô Trần Bồ Đề Chân Quyển | 30003; 30020 | 30047 [Bí Điển] Mật Tịch Vô Trần Bồ Đề | 103 Tẩy Tủy Kinh (57 Tẩy Tủy Kinh) |
| 4 | Thiếu Lâm võ tăng (quyền) | 3 Tiềm Long Mật tịch; 4 Tiềm Long Tâm Pháp | 167 Tiềm Long Tịch Diệt Kinh | 205 Tiềm Long Túc Diệt Chân Quyển | 30002; 30019 | 30046 [Bí Điển] Mật Tịch Tiềm Long Tịch Diệt | 102 Như Lai Kinh (44 Như Lai Thần Chưởng) |
| 6 | Đường Môn (ám khí) | 7 Thiên La Mật Tịch; 8 Thiên La Tâm Pháp | 169 Thiên La Liên Châu Lục | 207 Thiên La Liên Châu Chân Quyển | 30004; 30021 | 30048 [Bí Điển] Mật Tịch Thiên La Liên Châu | 104 Hấp Tinh Mật tịch (74 Hấp Tinh Trận) |
| 8 | Nga My phật gia (kiếm) | 9 Như ý Mật Tịch; 10 Như ý Tâm Pháp | 170 Như ý Kim Đỉnh Mật Tịch | 208 Như ý Kim Đỉnh Chân Quyển | 30005; 30022 | 30049 [Bí Điển] Mật Tịch Như Yý Kim Đỉnh | 105 Vạn Tướng mật tịch (89 Vạn Tướng Thần Công) |
| 9 | Nga My tục gia (cầm) | 11 Bích Hải Phổ; 12 Bích Hải Tâm Pháp | 171 Bích Hải Tuyệt Âm Phổ | 209 Bích Hải Tuyệt Âm Chân Quyển | 30006; 30023 | 30050 [Bí Điển] Mật Tịch Bích Hải Tuyệt Âm | 106 Thiên Âm Trấn Hồn Phổ (102 Thiên Âm Trấn Hồn Khúc) |
| 11 | Cái Bang tĩnh y (quyền) | 13 Hỗn Độn Mật tịch; 14 Hỗn Độn Tâm Pháp | 172 Hỗn Độn Trấn Nhạc Mật Tịch | 210 Hỗn Độn Trấn Nhạc Chân Quyển | 30007; 30024 | 30051 [Bí Điển] Mật Tịch Hỗn Độn Trấn Nhạc | 107 Giáng Long Chưởng Phổ (113 Giáng Long Thập Bát Chưởng) |
| 12 | Cái Bang ô y (côn) | 15 Quý Thiên Mật tịch; 16 Quý Thiên Tâm Pháp | 173 Quỹ Thiên Du Long Mật Tịch | 211 Quỳ Thiên Du Long Chân Quyển | 30008; 30025 | 30052 [Bí Điển] Mật Tịch Quỹ Thiên Du Long | 108 Đả Cẩu Trận Phổ (124 Đả Cẩu Côn Trận) |
| 14 | Võ Đang đạo gia (kiếm) | 17 Huyền ảnh Mật tịch; 18 Huyền ảnh Tâm Pháp | 174 Huyễn ảnh Mê Tung Mật Tịch | 212 Huyền ảnh Mê Tông Chân Quyển | 30009; 30026 | 30053 [Bí Điển] Mật Tịch Aảo Aảnh Mê Tung | 109 Thái Cực Kiếm Kinh (146 Vô Thượng Thái Cực Kiếm) |
| 15 | Võ Đang tục gia (bút) | 19 Quân Tử Mật tịch; 20 Quân Tử Tâm Pháp | 175 Quân Tử Tiệt Phong Mật Tịch | 213 Quân Tử Đới Phong Chân Quyển | 30010; 30027 | 30054 [Bí Điển] Mật Tịch Quân Tử Tiệt Phong | 110 Thái Cực Tâm Kinh (159 Thái Cực Thần Công) |
| 17 | Dương Gia thương kỵ | 21 Trấn Quân Mật tịch; 22 Trấn Quân Tâm Pháp | 176 Trấn Quân Phi Long Thương Phổ | 214 Trấn Quân Phi Long Thương Chân Quyển | 30011; 30028 | 30055 [Bí Điển] Mật Tịch Trấn Quân Phi Long Thương | 111 Toàn Long Thương Phổ (732 Liên Hoàn Toàn Long thương) |
| 18 | Dương Gia cung kỵ | 23 Xuyên Vân Mật tịch; 24 Xuyên Vân Tâm Pháp | 177 Xuyên Vân Lạc Hồng Mật Tịch | 215 Xuyên Vân Lạc Hồng Chân Quyển | 30012; 30029 | 30056 [Bí Điển] Mật Tịch Xuyên Vân Lạc Hồng | 112 Bá Vương Tiễn Phổ (745 Bá Vương Tường Phụng Tiễn) |
| 20 | Ngũ Độc tà hiệp (song đao) | 25 U Minh Quỷ Lục; 26 U Minh Tâm Pháp | 178 U Minh Phong Ma Lục | 216 Huyền Minh Phong Ma Chân Quyển | 30013; 30030 | 30057 [Bí Điển] Mật Tịch U Minh Phong Ma | 113 Vô Thiên Bảo Điển (775 Vô Thiên Ma Công) |
| 21 | Ngũ Độc cổ sư (trảo) | 27 Linh Cổ Mật tịch; 28 Linh Cổ Tâm Pháp | 179 Linh Cổ Huyễn Tà Lục | 217 Linh Cổ Huyền Tà Chân Quyển | 30014; 30031 | 30058 [Bí Điển] Mật Tịch Linh Cổ Aảo Tà | 114 Vô ảnh Kinh (774 Vô ảnh Ma Cổ) |
| 23 | Côn Lôn thiên sư | 180 Kinh Phong Mật Tịch; 181 Kinh Phong Tâm Pháp | 198 Cửu Thiên Phong Lôi Quyết | 218 Cửu Thiên Phong Lôi Chân Quyển | 30015; 30032 | 30059 [Bí Điển] Mật Tịch Cửu Thiên Phong Lôi | 192 Phong Lôi Châu (1032 Vô Cực Phong Lôi Quyết) |
| 25 | Minh Giáo thánh chiến | 182 Hồi Phong Mật Tịch; 183 Hồi Phong Tâm Giáo | 199 Hồi Phong Trảm Nhật Mật Tịch | 219 Hồi Phong Trảm Nhật Chân Quyển | 30035; 30038 | 30062 [Bí Điển] Mật Tịch Hồi Phong Trảm Nhật | 193 Càn Khôn Đại Na Di Tâm Pháp (1066 Càn Khôn Đại Na Di) |
| 26 | Minh Giáo trận binh | 184 Phụ Kỳ Mật Tịch; 185 Phụ Kỳ Tâm Pháp | 200 Phụ Kỳ Hành Trận Mật Tịch | 220 Phụ Kỳ Hành Trận Chân Quyển | 30036; 30039 | 30063 [Bí Điển] Mật Tịch Phụ Kỳ Hành Trận | 194 Quang Minh Ngũ Hành Lệnh (1096 Quang Minh Ngũ Hành Trận) |
| 27 | Minh Giáo huyết nhân | 186 Ngưng Huyết Mật Tịch; 187 Ngưng Huyết Tâm Pháp | 201 Ngưng Huyết Phong Hồn Mật tịch | 221 Ngưng Huyết Phong Hồn Chân Quyển | 30037; 30040 | 30064 [Bí Điển] Mật Tịch Ngưng Huyết Phong Hồn | 195 Hàn Băng Ngưng Huyết Chú (1213 Hàn Băng Miên Chưởng) |
| 29 | Thúy Yên vũ tiên | 188 Túy Mộng Mật Tịch; 189 Túy Mông Tâm Pháp | 202 Hồng Trần Túy Mộng Phổ | 222 Hồng Trần Túy Mộng Chân Quyển | 30016; 30033 | 30060 [Bí Điển] Mật Tịch Hồng Trần Túy Mộng | 196 Phụng Minh Phổ (1196 Loan Phụng Cửu Thiên) |
| 30 | Thúy Yên linh nữ | 190 Phồn Hoa Mật Tịch; 191 Phồn Hoa Tâm Pháp | 203 Phong Hoa Thiên Diệp Phổ | 223 Phong Hoa Thiên Diệp Chân Quyển | 30017; 30034 | 30061 [Bí Điển] Mật Tịch Phong Hoa Thiên Diệp | 197 Hoa Tiên Tâm Kinh (1230 Cửu Vỹ Hoa Tiên Quyết) |
| 31 | Đường Môn nhậm hiệp (hệ mới) | 228 Mê Tung Mật Tịch; 229 Mê Tung Tâm Pháp | 230 Mê Tung Hiệp Ảnh Lục | 231 Mê Tung Chân Quyển | 30041; 30042 | 30065 [Bí Điển] Mật Tịch Mê Tung | 236 Thiên Ảnh Tuyệt Sát Quyển (1883 Thiên ảnh tuyệt sát) |
| 32 | Côn Lôn kiếm tôn (hệ mới) | 232 Thiên Phong Mật Tịch; 233 Thiên Phong Tâm Giáo | 234 Định Ảnh Quyết | 235 Thiên Phong Chân Quyển | 30043; 30044 | 30066 [Bí Điển] Mật Tịch Thiên Phong | 237 Vạn Kiếm Hóa Vũ Quyển (1897 Vạn kiếm hóa vũ trận) |

Cột "Cao cấp; Siêu cấp" ghi mã của hai bản Chân Quyển nâng cấp (tên là tên Chân Quyển kèm "(Cao cấp)", "(Siêu cấp)"). Cột Trấn phái lấy theo bảng `g_tbFactionBook_Master` của Shiina. Một số tên có chữ lạ như "Aảnh", "Aảo" là lỗi gõ sẵn trong bảng gốc, không phải lỗi giải mã.

Mỗi bậc mật tịch dạy một chiêu mật tịch riêng (cột 7), bậc sau là bản mạnh hơn của bậc trước. Chiêu mật tịch không có yếu quyết (không id chiêu nào ở đây nằm trong `AddendaAttribute.txt`).

| Route | Chiêu sơ cấp | Chiêu trung cấp | Chiêu Chân Quyển, Cao cấp, Siêu cấp | Chiêu Bí Điển |
|---|---|---|---|---|
| 2 | 401 Kim Cang Phục Ma Khuyên | 975 Kim Cang Bát Nhã Công; 977 Kim Cang Bát Nhã Công Tâm Pháp | 1426 Vô Song Kim Cang Bàn Nhược Công; 1427 Vô Song Kim Cang Bàn Nhược công tâm pháp | 30223 [Bí Điển] Kim Cang Bát Nhã Công; 30224 [Bí Điển] Tâm Pháp Kim Cang Bát Nhã Công |
| 3 | 403 Vô Trần Thần Công | 981 Vô Trần Bồ Đề Công; 983 Vô Trần Bồ Đề Tâm Pháp | 1430 Vô Song Vô Trần Bồ Đề công; 1431 Vô Song Vô Trần Bồ Đề tâm pháp | 30227 [Bí Điển] Vô Trần Bồ Đề Công; 30228 [Bí Điển] Tâm Pháp Vô Trần Bồ Đề |
| 4 | 402 Tiềm Long Thần Công | 978 Tiềm Long Niết Bàn Công; 980 Tiềm Long Niết Bàn Tâm Pháp | 1428 Vô Song Tiềm Long Túc Diệt Công; 1429 Vô Song Tiềm Long Túc Diệt Công tâm pháp | 30225 [Bí Điển] Tiềm Long Tịch Diệt Công; 30226 [Bí Điển] Tâm Pháp Tiềm Long Tịch Diệt |
| 6 | 404 Thiên La Địa Võng | 984 Thiên La Liên Châu Võng; 985 Thiên La Liên Châu Tâm Pháp | 1432 Vô Song Thiên La Liên Châu võng; 1433 Vô Song Thiên La Liên Châu tâm pháp | 30229 [Bí Điển] Thiên La Liên Châu Võng; 30230 [Bí Điển] Tâm Pháp Thiên La Liên Châu |
| 8 | 405 Như ý Tỏa Nguyên Công | 986 Như ý Kim Đỉnh Công; 987 Như ý Kim Đỉnh Tâm Pháp | 1434 Vô Song Như ý Kim Đỉnh công; 1435 Vô Song Như ý Kim Đỉnh tâm pháp | 30231 [Bí Điển] Như Yý Kim Đỉnh Công; 30232 [Bí Điển] Tâm Pháp Như Yý Kim Đỉnh |
| 9 | 406 Bích Hải Triều Sinh Khúc | 988 Bích Hải Tuyệt Âm Khúc; 991 Bích Hải Tuyệt Âm Tâm Pháp | 1436 Vô Song Bích Hải Tuyệt Âm; 1437 Vô Song Bích Hải Tuyệt Âm tâm pháp | 30233 [Bí Điển] Bích Hải Tuyệt Âm Khúc; 30234 [Bí Điển] Tâm Pháp Bích Hải Tuyệt Âm |
| 11 | 428 Ngũ Nhạc Quyền | 992 Hỗn Độn Trấn Nhạc Chưởng; 995 Hỗn Độn Trấn Nhạc Tâm Pháp | 1438 Vô Song Hỗn Độn Trấn Nhạc Chưởng; 1439 Vô Song Hỗn Độn Trấn Nhạc tâm pháp | 30235 [Bí Điển] Hỗn Độn Trấn Nhạc Chưởng; 30236 [Bí Điển] Tâm Pháp Hỗn Độn Trấn Nhạc |
| 12 | 408 Quý Thiên Đại Hạp Côn; 429 Quý Thiên Đại Hạp Tâm Pháp | 996 Quý Thiên Du Long Côn; 998 Quý Thiên Du Long Tâm Pháp | 1440 Vô Song Quỳ Thiên Du Long Côn; 1441 Vô Song Quỳ Thiên Du Long tâm pháp | 30237 [Bí Điển] Quỹ Thiên Du Long Côn; 30238 [Bí Điển] Tâm Pháp Quỹ Thiên Du Long |
| 14 | 409 Vô Hình Kiếm | 999 Huyễn ảnh Mê Tung Kiếm; 1002 Huyễn ảnh Mê Tung Tâm Pháp | 1442 Vô song huyền ảnh mê tông kiếm; 1443 Vô Song Huyền ảnh Mê Tông tâm pháp | 30239 [Bí Điển] Aảo Aảnh Mê Tung Kiếm; 30240 [Bí Điển] Tâm Pháp Aảo Aảnh Mê Tung |
| 15 | 410 Quân Tử Công; 430 Quân Tử Công Tâm Pháp | 1003 Quân Tử Tiệt Phong Quyết; 1006 Quân Tử Tiệt Phong Quyết Tâm Pháp | 1444 Vô song quân tử tiệt phong quyết; 1445 Vô Song Quân Tử Đới Phong tâm pháp | 30241 [Bí Điển] Quân Tử Tiệt Phong Quyết; 30242 [Bí Điển] Tâm Pháp Quân Tử Tiệt Phong Quyết |
| 17 | 426 Chấn Quân Tam Tiếu Quyết | 1007 Trấn Quân Phi Long Thương; 1009 Trấn Quân Phi Long Tâm Pháp | 1446 Vô Song Trấn Quân Phi Long Thương ; 1447 Vô Song Trấn Quân Phi Long tâm pháp | 30243 [Bí Điển] Trấn Quân Phi Long Thương; 30244 [Bí Điển] Tâm Pháp Trấn Quân Phi Long |
| 18 | 427 Xuyên Vân Trụy Nguyệt Tiễn; 431 Xuyên Vân Trụy Nguyệt Tâm Pháp | 1010 Xuyên Vân Lạc Hồng Tiễn; 1012 Xuyên Vân Lạc Hồng Tiễn Tâm Pháp | 1448 Vô Song Xuyên Vân Lạc Hồng Tiễn; 1449 Vô Song Xuyên Vân Lạc Hồng Tiễn tâm pháp | 30245 [Bí Điển] Xuyên Vân Lạc Hồng Tiễn; 30246 [Bí Điển] Tâm Pháp Xuyên Vân Lạc Hồng Tiễn |
| 20 | 434 U Minh Hoan Quỷ Quyết; 435 U Minh Tâm Pháp | 1013 U Minh Phong Ma Quyết; 1014 U Minh Phong Ma Tâm Pháp | 1450 Vô Song U Minh Phong Ma Quyết; 1451 Vô Song U Minh Phong ma tâm pháp | 30247 [Bí Điển] U Minh Phong Ma Quyết; 30248 [Bí Điển] Tâm Pháp U Minh Phong Ma |
| 21 | 436 Linh cổ | 1015 Huyễn Linh Cổ; 1016 Huyễn Linh Tâm Pháp | 1452 Vô Song Huyền Linh Cổ; 1453 Vô Song Huyền Linh tâm pháp | 30249 [Bí Điển] Hoan Linh Cổ; 30250 [Bí Điển] Tâm Pháp Hoan Linh |
| 23 | 1034 Kinh Phong Thuấn Lôi Quyết | 1293 Cửu Thiên Phong Lôi Quyết; 1295 Tâm Pháp Cửu Thiên Phong Lôi Quyết | 1454 Vô Song Cửu Thiên Phong Lôi Quyết; 1455 Tâm Pháp Vô Song Cửu Thiên Phong Lôi Quyết | 30251 [Bí Điển] Cửu Thiên Phong Lôi Quyết; 30252 [Bí Điển] Tâm Pháp Cửu Thiên Phong Lôi Quyết |
| 25 | 1202 Hồi Phong Liệt Diệm | 1296 Hồi Phong Trảm Nhật Công; 1299 Hồi Phong Trảm Nhật Công Tâm Pháp | 1456 Vô Song Hồi Phong Trảm Nhật Công; 1457 Tâm Pháp Vô Song Hồi Phong Trảm Nhật Công | 30253 [Bí Điển] Hồi Phong Trảm Nhật Công; 30254 [Bí Điển] Tâm Pháp Hồi Phong Trảm Nhật Công |
| 26 | 1203 Phụ Kỳ Lệnh; 1206 Phụ Kỳ Lệnh (Bị động) | 1300 Phụ Kỳ Hành Trận Lệnh; 1301 Phụ Kỳ Hành Trận Lệnh Tâm Pháp | 1458 Vô Song Phụ Kỳ Hành Trận Lệnh; 1459 Tâm Pháp Vô Song Phụ Kỳ Hành Trận Lệnh | 30255 [Bí Điển] Phụ Kỳ Hành Trận Lệnh; 30256 [Bí Điển] Tâm Pháp Phụ Kỳ Hành Trận Lệnh |
| 27 | 1204 Hàn Băng Ngưng Huyết ấn | 1302 Ngưng Huyết Phong Hồn Ấn; 1304 Ngưng Huyết Phong Hồn Ấn Tâm Pháp | 1460 Vô Song Ngưng Huyết Phong Hồn ấn; 1461 Tâm Pháp Vô Song Ngưng Huyết Phong Hồn ấn | 30257 [Bí Điển] Ngưng Huyết Phong Hồn Âấn; 30258 [Bí Điển] Tâm Pháp Ngưng Huyết Phong Hồn Âấn |
| 29 | 1194 Túy Mộng Ngâm | 1305 Hồng Trần Túy Mộng Ngâm; 1307 Tâm Pháp Hồng Trần Túy Mộng Ngâm | 1462 Vô Song Hồng Trần Túy Mộng Ngâm; 1463 Tâm Pháp Vô Song Hồng Trần Túy Mộng Ngâm | 30259 [Bí Điển] Hồng Trần Túy Mộng Ngâm; 30260 [Bí Điển] Tâm Pháp Hồng Trần Túy Mộng Ngâm |
| 30 | 1253 Phồn Hoa Mậu | 1308 Phong Hoa Thiên Diệp; 1310 Tâm Pháp Phong Hoa Thiên Diệp | 1464 Vô Song Phong Hoa Thiên Diệp; 1465 Tâm Pháp Vô Song Phong Hoa Thiên Diệp | 30261 [Bí Điển] Phong Hoa Thiên Diệp; 30262 [Bí Điển] Tâm Pháp Phong Hoa Thiên Diệp |
| 31 | 1884 Mê Tung Thuấn Bộ | 1901 Hiệp ảnh Bộ; 1905 Hiệp ảnh Bộ-Bị Động | 1902 Vô Song Hiệp ảnh Bộ; 1906 Vô Song Hiệp ảnh Bộ-Bị Động | 30264 [Bí Điển] Hiệp Aảnh Bộ; 30266 [Bí Điển] Hiệp Aảnh Bộ-Bị Động |
| 32 | 1898 Thiên Phong Trụy | 1903 Định ảnh Quyết; 1907 Định ảnh Quyết-Bị Động | 1904 Vô Song Định ảnh Quyết; 1908 Vô Song Định ảnh-Bị Động | 30265 [Bí Điển] Định Aảnh Quyết; 30267 [Bí Điển] Định Aảnh-Bị Động |

### 6.3 Mật tịch không thuộc sư môn

- **Mật tịch phổ thông (quái rơi), 0/107/51–66:** Trường Quyền Phổ (cấp 1), Tượng Hình Phổ, Trung Bình Phổ, Khai Sơn Phổ, Khí Liệu Thuật, Toái Diệp Phổ (cấp 6), Tụ Nguyện Công Phổ, Huyền Thạch Công Phổ (20), Kim Thiền Phổ (30), Tu La Mật tịch (35), Bổ Kim, Bổ Thạch Mật tịch (40), Ngũ Quỷ Mật tịch (45), Thiên Hà, Tử Hà Mật tịch (50), Chiêm Y Phổ (55). Mỗi cuốn dạy một chiêu chung (450 Thái Tổ Trường Quyền …) và có bốn dòng hỗ trợ thấp. Đây gần như là nguồn mật tịch duy nhất trong bảng rơi đồ của quái; ngoài ra chỉ có Ngũ Hành Mật tịch (155) rơi từ boss Lan Hoa với tỉ lệ 10/100.000.
- **Võ công đặc biệt và bảo điển, 0/107/67–83, 151–154:** Thất Thương Quyền Phổ, Mặc Kinh, Kim Đỉnh, Huyền Minh, Ngũ Chính Ngũ Phản Đao, Cửu Khúc, Tiểu Lý Tâm Kinh, Ảnh Nguyệt, Nhất Dương Chỉ, Thiên Sát Khúc Phổ (cấp 60), Long Tượng Bát Nhã kinh (65), Long Phụng, Long Hoàng, Càn Khôn, Bắc Minh, Thái Huyền Bảo Điển (60–80), Cửu Âm, Cửu Dương, Cửu Kiếm Chân Kinh (90), Tây Sơn Mật tịch (95). Các cuốn này để trống mọi cột hỗ trợ và không có trong bảng tu luyện, nên có vẻ không dùng làm mật tịch khảm yếu quyết (suy luận).
- **Ngũ Hành, Bách Thảo, Tứ Linh, 0/107/155–157, 159–165:** có bốn dòng hỗ trợ đều nhau, không gắn hệ phái.
- **Mật tịch mở rộng, 0/112:** Lăng Ba Vi Bộ (78), Lăng Ba Vi Bộ toàn tập (158), Mật Tịch Tiêu Dao, Tàn Quyển, Tàn Chương (224–226), và 22 cuốn Trấn phái (101–114, 192–197, 236–237) dạy tuyệt kỹ trấn phái như 32 Dịch Cân Kinh, 113 Giáng Long Thập Bát Chưởng. Không có dòng hỗ trợ, không có phụ lục.

## 6.4 Chỉnh của chủ dự án

- **Ghi đè yếu quyết** (`Jx2Books.JUE_OVER`, áp lúc nạp `jue.tsv`, bảng sinh không sửa tay): Toái Tiễn quyết (138, chủ dự án 02/01/2027) thành "Khiến ngoại phòng đối phương giảm 25%* trong 6 giây, tăng lực công kích của Dương Gia Toái Kim Tiễn thêm 15%*": giảm tỷ lệ ngoại phòng 25%* trong 108 khung lên mục tiêu của Toái Kim Tiễn (741, đạn 762), cộng `state_p_attack_percent_add` 15%* vào hệ số chiêu; bỏ giảm điểm ngoại phòng 100* của bản server (lời server ghi nhầm "nội phòng"). Số có dấu * vẫn nhân theo dòng hỗ trợ của sách như mọi yếu quyết.
- **Vô ảnh quyết** (19, chủ dự án chốt 02/01/2027; `Jx2Books.JUE_OVER`, `SUB_BEAT`, `Game.JueOwn`): Vô ảnh Cước (42) đánh trúng mọi kẻ địch trong vòng tròn quanh người thi triển, bán kính 7 ô ở dòng hỗ trợ 100%, nhân theo dòng (hiệu ứng riêng `lk_self_circle`, trị số 700 phần trăm ô; đòn thành quạt 360 độ, không nhỏ hơn vùng trước mặt cũ). Thay phạm vi +6* ô của server, bản trước quy ra bán kính +1,6 ô trước mặt. Ba dòng tăng công của cước con 189, 190, 191 (220%*, 140%*, 90%*) nhân K của nhịp cuối, nhịp áp cuối và nhịp thứ ba từ cuối của Vô ảnh Cước. Bản trước biến chúng thành tăng sức 3 khung lúc bắt đầu ra chiêu, tức 0,17 giây, nên từ cấp 7 Vô ảnh Cước buff đã hết trước nhịp đầu (0,28 giây); hai dòng sau còn bị lọc trùng vì cùng chiêu gốc.
- **Vi Đà quyết** (15, chủ dự án báo 02/01/2027; `Game.JueOwn`, `JueMod.LinkAdd`): `state_cast_effect_time_add` "kéo dài thời gian trong 15* giây" cộng vào cửa sổ nối chiêu sau Vi Đà Quyền (`SkillDef.Link`, gốc 2 giây, dòng hỗ trợ 100% thành 17 giây), để kịp tụ khí rồi nối Vô ảnh Cước. Người chơi ảo có cùng hiệu lực. Trước đây hiệu ứng này không có cơ chế nên khảm vào không có tác dụng.
- **Thất Bảo Chiếu quyết** (11, chủ dự án chốt 02/01/2027; `Game.JueOwn`): `state_gas_limit_add` cộng 4* ô vào số ô tụ khí tối đa (`Game.QiMax`, người chơi ảo `PkQiMax`), vẫn không quá trần 20 ô. Trước đây hiệu ứng này không có cơ chế nên yếu quyết không có tác dụng. Tấn-Thất Bảo Chiếu Pháp (278, mỗi lần tụ khí hồi thêm 1 ô) và Tấn-Vô ảnh Cước (274, 50%* hồi 1 ô sau khi ra chiêu) vốn đã chạy đúng.
- **Thẻ yếu quyết** (Túi đồ, thẻ món; chủ dự án 02/01/2027) theo dạng nhãn, nội dung: Loại, Chiêu (tên chiêu trước dấu hai chấm của lời), Khảm vào (dòng hỗ trợ), Tác dụng; số kèm %, dấu * và đơn vị (giây, lần, điểm, ô) tô vàng, từ trạng thái (choáng, hỗn loạn, định thân, ngủ mê, tê liệt, đánh lui, đánh ngã, độc, miễn dịch…) tô cam (`GearUi.JueRich`). Chữ tác dụng ở tab Mật tịch và tiệm Hành Cước cũng tô màu như vậy.

## 7. Chưa rõ và suy luận

- **Đã giải ở mục 2.10:** công thức dòng hỗ trợ theo cấp, mức trần (S kẹp 255, cộng thêm B từ đồ không kẹp), ý nghĩa ba bảng phẩm chất và cột 16, 17. Các ý dưới đây ghi lại suy luận cũ.
- **Công thức phần trăm dòng hỗ trợ theo cấp mật tịch** chưa đọc được, vì logic nằm trong binary server đã nén. Việc cột 8/10/12/14 của `book.txt` là tăng trưởng nhân 10 và cột 9/11/13/15 là khởi điểm chỉ dựa trên việc bản Siêu cấp (200;200 và 10;10) khớp với `SetBookInfo(…, 20, 1, 20, 20)` của VNG. Cách gieo số trong khoảng "nhỏ nhất; lớn nhất" lúc cuốn sinh ra cũng là suy luận.
- **Mức trần của dòng hỗ trợ:** nếu Cung Pháp quyết từng ra 85% và 100% trong game như chủ dự án nhớ, thì dòng hỗ trợ JX2 vượt 100% (khoảng 113% và 133%). Bảng không cho biết trần, và không biết `state_pierce_attack` có kẹp ở 100% hay không.
- **Cặp cột 16–17 của `book.txt`** ("Số phụ lục mật tịch", "Tầng thứ", ví dụ 20;30 và 10) không khớp với số trang phụ lục (tối đa 4), nên chưa rõ nghĩa.
- **Ba bảng phẩm chất:** việc `book_quality` cho số trang ban đầu, `book_addenda_quality` là xác suất mở trang ở cấp lớn và `book_skill_rate` là xác suất lên thành chiêu mật tịch đều là suy luận từ tên cột và từ việc có đúng 10 cấp lớn.
- **Âm dương của mật tịch** (cột 6: âm, dương) dùng làm gì thì chưa thấy script nào đọc.
- **Ý nghĩa `WhenEffect` 5, 6, 9, 11 và `Time` âm** suy từ mô tả của vài yếu quyết, chưa đối chiếu được với engine.
- **Luật loại trừ:** engine có thể xét theo cột 9 (id chiêu) như tiêu đề cột ghi; bảng `tTab` trong `addenda.lua` ghi sai id nên không đáng tin.
- **Hệ phái khi khảm:** cột 27 giới hạn hệ phái, nhưng không rõ engine so với hệ phái của nhân vật hay của cuốn mật tịch.
- **Dữ liệu tự mâu thuẫn:** mô tả vật phẩm của 171 Thiên Lôi Phù và 215 Sát Kinh Trao nói "Mật tịch hỗ trợ tấn công" nhưng `Type = 2` (nội công); 170 Phong Tế chỉ ghi "hỗ trợ mật tịch" còn `Type = 4`; 257 và 398 (cùng một yếu quyết) khác `Type` (1 và 3); dòng 210 có ô `SkillID2` là dấu chấm. Một số `Disc` dịch sai so với thuộc tính (22 Tu Tâm quyết). Bản client lệch bản server ở 12 yếu quyết (mục 1.3).
- **Hành Cước Thương Nhân bán ở đâu, lúc nào:** script chỉ cho thấy NPC này trả lời sau 18 giờ ở ba thành; không kiểm vị trí NPC trong bảng bản đồ. Chủ dự án chốt ngày 29/12/2026 cho game mở đổi cả ngày (`HanhCuoc.HOUR = 0`), không theo mốc 18 giờ của server.

## 8. Đối chiếu nhanh với thiết kế hiện tại

So với `docs/thiet-ke/mat-tich.md` (đã chốt 18/12/2026), source JX2 khớp ở các điểm: mỗi cuốn có bốn dòng hỗ trợ chỉ dùng để tính yếu quyết; hiệu lực yếu quyết bằng số gốc nhân phần trăm dòng hỗ trợ; tối đa 4 trang phụ lục; trang mở thêm ngẫu nhiên khi luyện, cấp lớn mỗi 10 cấp và thang 10 thành (hai ý này là suy luận ở mục 2.3); chiêu mật tịch không có yếu quyết; tháo bằng Nữ Oa Tinh Thạch (về túi) hoặc Vô Ngấn Thủy (hủy). Các điểm JX2 có mà thiết kế chưa nói tới:

- Mỗi yếu quyết chọn đúng một dòng hỗ trợ qua `Type`, trong đó dòng "Hỗ trợ tấn công" là dòng chung chứ không chia ngoại công, nội công.
- Không phải số nào cũng nhân: tỉ lệ kích hoạt, trị số, thời gian có cờ riêng, và thường chỉ một trong hai số được nhân.
- Bản cổ điển và các bản Âm Thế của cùng một chiêu loại trừ nhau, nên người chơi chọn "phiên bản" yếu quyết cho từng chiêu.
- Yếu quyết chia lớp rõ: phổ thông dễ kiếm, hiếm rất khó (khoảng 0,02% mỗi lần đổi), Âm Thế ba bậc đổi bằng vật liệu.
- Ở bậc sơ cấp có cặp "Mật tịch" thiên công và "Tâm Pháp" thiên thủ cho cùng hệ phái.
