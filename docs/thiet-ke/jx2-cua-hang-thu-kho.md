# Cửa hàng, Ngự Các, thủ khố và ô trang bị trong JX2 (tài liệu tham khảo)

Tài liệu này bổ sung phần còn thiếu của `~/personal/jx2-assets/catalog/rules/do.md` (hệ thống đồ JX2): NPC nào bán gì, Ngự Các bán gì và trả bằng gì, thủ khố hoạt động ra sao, ô trang bị nào thay hình trên người, và ngựa bán ở đâu. Nguồn là source JX2 offline (bản Việt hóa, server và client đã bung). Viết ngày 22/12/2026.

Ký hiệu: **[C]** là điều đọc thẳng từ bảng, script hay chuỗi giao diện; **[Đ]** là suy đoán, cần kiểm lại trước khi dựa vào.

Dữ liệu máy đọc được (UTF-8, có dòng tiêu đề) nằm ở `~/personal/jx2-assets/catalog/rules/`:

| Tệp | Nội dung | Số dòng |
|---|---|---|
| `npc_shops.tsv` | NPC (map, tên Hán, tên Việt, script, hàm) → số cửa hàng, mua hay chỉ xem, gọi được hay không, cách nối, NPC tương ứng trong game | 171 |
| `shops.tsv` | Cửa hàng → từng ô hàng: G/D/P, tên, giá ngân lượng (đồng), cống hiến sư môn, giá tiền lẻ, yêu cầu cấp, giới tính, thể hình, NPC bán | 4.382 |
| `ngu_cac.tsv` | Hàng Ngự Các: mục, trang, ô, tên, G/D/P, giá xu, giá gốc, cột TimeLimit, quy đổi linh thạch | 159 |

Script trích: `python3 -I ~/personal/jx2-assets/tools/rules/shops.py` (thêm `--md <tệp>` để in lại các bảng sinh tự động trong tài liệu này: mục 1.4, 1.5, 1.6 và 2.3).

## Tóm tắt

- Có 168 cửa hàng NPC có hàng (dòng 1 đến 170 của `buysell.txt`, dòng 28 và 29 trống) với 4.382 ô hàng. Script server gọi `Sale(số cửa hàng)` 136 lần trong 74 tệp; 80 cửa hàng có lời gọi, 68 cửa hàng gọi được thật từ hội thoại. **[C]**
- Nối được 42 NPC trong game (`Jx2Maps.NPCS`) với cửa hàng, trong đó 41 NPC bán được thật; NPC còn lại là Bán ngựa Biện Kinh, nhánh bán ngựa của nó đã bị tắt trong script. Thêm 24 NPC Thủ khố trong game nối được với script mở rương. Khóa nối là (id map, tên Hán của NPC). **[C]**
- Ngự Các (御街, IB) có 159 món chia 9 mục, trả bằng **Xu** (金币, GoldCoin). Đổi sang game theo quy ước của `kinh-te.md`: 1 xu = 2 linh thạch, giá linh thạch khóa bằng 10 lần. **[C]**
- Thủ khố: mỗi trang rương 35 ô (5 × 7), mặc định 2 trang (70 ô), mở rộng tối đa 10 trang. Rương có gửi, rút tiền với mức trần theo cấp, khóa bằng mật mã. **[C]**
- Ô trang bị: vũ khí, mão, áo, hạ y, hai trang sức, ngựa, cùng các ô ngoại trang, áo choàng, huy hiệu, giày, lệnh bài, mật tịch, trang sức vai, lưng, chân, văn sức. Mão, áo, hạ y, vũ khí, ngựa có cột `show_type` trỏ sang bảng model theo dáng người, nên mặc vào là đổi hình. **[C]**

## 1. Cửa hàng NPC

### 1.1 Cơ chế

- NPC mở cửa hàng bằng lệnh `Sale(n)` trong script Lua của server, `n` là **số dòng trong `\settings\buysell.txt`** (dòng tiêu đề là dòng 0, dòng trống vẫn được đếm). Mỗi ô của dòng đó là **số dòng trong `\settings\goods.txt`** (cũng đếm dòng tiêu đề là 0). Đã kiểm bằng các NPC đã biết: tiệm thuốc gọi `Sale(30)` ra đúng dược phẩm, tiệm vũ khí gọi `Sale(33)` ra đúng vũ khí. **[C]**
- Bản JSON cũ `items/buysell_shop_lists.json` bỏ dòng trống nên lệch số từ cửa hàng 28 trở đi. Dùng `shops.tsv` thay cho nó. **[C]**
- `Sale(n, 100, 1)`: tham số thứ ba bằng 1 là chỉ xem, không mua được. Lời thoại của Học trò Thợ rèn Lưu ghi rõ "Xem các thuộc tính cấp của huy hoàng, vinh dự (không thể mua)" trước khi gọi `Sale(100,100,1)`. **[C]** Tham số thứ hai (100) là tỉ lệ giá theo phần trăm. **[Đ]**
- Cột của `goods.txt` **[C tên cột, Đ nghĩa khi ghi rõ]**:

| Cột | Tên gốc | Nghĩa |
|---|---|---|
| 0–2 | Các loại đạo cụ, Đạo cụ cụ thể, Phân loại chi tiết | G, D, P của món |
| 3 | Thuộc tính ngũ hành | ngũ hành |
| 4 | Cấp | bậc của dòng hàng (1, 4, 6, 8, 9...), không phải cấp yêu cầu **[Đ]** |
| 5 | Ngân lượng | giá tính bằng đồng (xem đơn vị tiền ở dưới). Giá 999.000.000 là hàng không bán, chỉ để xem (641 dòng của `goods.txt`) |
| 6 | Chọn | chỉ 5 ô có số (6, 10, 100); chưa rõ nghĩa |
| 7 | Danh vọng sư môn | điểm cống hiến sư môn cần có để mua đồ phái: 60, 150, 200 (bộ sơ cấp), 150 (bộ trung), 1000, 4000 (bộ cao), 10000, 12000 (sư môn bộ 4). Là ngưỡng yêu cầu hay bị trừ khi mua thì chưa rõ **[Đ]** |
| 8 | "đồng" | giá tính bằng **Tiền lẻ** (碎银, vật phẩm 2/1/198). `\settings\item\coin.txt` chỉ có một dòng 2/1/198, hàm bán của Thương nhân thần bí tên `Suiyinbuy` (碎银), và mô tả món 2/1/198 là "Dùng ngân phiếu để đổi, có thể mua được vật phẩm" **[C]**; cột này là cột giá bằng tiền lẻ **[Đ]** |
| 9 | Ghi nhớ giao dịch? | trống ở mọi dòng |
| 10 | Tên đạo cụ | tên hiển thị; trống thì tên lấy theo G/D/P trong bảng món |

- Đơn vị tiền: `Pay(1000)` đi kèm lời thoại "10 bạc", `Pay(2000)` kèm "20 lượng", nên **100 đồng = 1 lượng (bạc)** **[C]**. Khung tiền của hành trang và rương hiện ba ô Hoàng kim, bạc, đồng; ô bạc và ô đồng rộng hai chữ số, nên **100 lượng = 1 vàng** **[Đ]**. `shops.tsv` giữ giá gốc bằng đồng ở cột `gia_dong` và ghi dạng đọc được ở cột `gia_doc`.
- Giao diện cửa hàng NPC (`ui/8bffef9a`) có 35 ô một trang (5 × 7), nút Mua, Bán, Sửa, Định giá, và dòng "Thuế buôn bán hiện tại %.1f%%" (thuế của thành trong công thành chiến). **[C]**
- Trợ giúp trong game ghi: mọi thương điếm trong thành (dược điếm, tạp hóa, phục trang, kim hoàn, vũ khí) giám định được trang bị cấp 1 đến 4 có thu tiền, trang bị cấp 5 đến 7 cần giám định phù; sửa thường ở các thương điếm tốn ít ngân lượng nhưng giảm độ bền tối đa; Thợ rèn Lưu ở Tương Dương sửa không giảm độ bền tối đa, tốn mảnh kim tích nhỏ và ít ngân lượng. **[C]**
- Tiệm vũ khí có thêm lựa chọn "Trang bị tách" (mở giao diện `EquipRecycle`). **[C]**
- Giá NPC mua lại đồ của người chơi không có trong bảng nào. **[C]**

### 1.2 Cách nối NPC với script và với NPC trong game

Không có bảng nào ghi thẳng "NPC này dùng script kia" cho NPC đứng sẵn trong thành; tệp đặt NPC của map phía server không có trong bản bung. Script tìm theo bốn đường:

1. **Đường dẫn script theo map.** Script NPC thành nằm ở `\script\<vùng>\<map>\npc\<tên Hán của NPC>.lua`, và `\maps\map_list.ini` cho id map → `<vùng>\<map>` (ví dụ 100 = `江南区\泉州`). Tên tệp trùng tên Hán trong bảng tìm đường của client (`e18b7ce5`), cũng là tên mà `gen_npcs.py` ghi ở cuối mỗi dòng `Jx2Maps.NPCS`. **[C]**
2. **CreateNpc + SetNpcScript** trong script khởi động (`global/autoexec.lua`...): `CreateNpc("mẫu", "tên hiển thị", map, x, y)` rồi `SetNpcScript(biến, "\\script\\...lua")`. **[C]**
3. **Bảng dựng NPC** dạng `{"mẫu", "tên", map, x, y, "\\script\\...lua"}` rồi tạo trong vòng lặp. **[C]**
4. **Thư viện**: `faction/npc/buy_sell_main.lua` được NPC phái gọi qua `faction_buysell_main(số phái)`, `task/faction/faction_head.lua` qua `sale_main(số phái)`; số phái tra sang bảng `TFACTION_INFO[...].tShopId` và `TB_FACTION_SALE`. **[C]**

Ngoại lệ tên: ở Tuyền Châu, Biện Kinh, Thành Đô, Dương Châu, bảng tìm đường gọi hai tiệm áo là 男装店老板 và 女装店老板, còn tệp script là `男服装店老板.lua` và `服装店老板.lua`. `服装店老板.lua` rẽ nhánh nhiệm vụ tân thủ khi `GetSex() == 2` nên là tiệm y phục nữ **[C]**; script nối hai tên này với nhau khi thành đó không có tệp mang đúng tên **[Đ]**.

**Khóa nối sang game:** (id map JX2, tên Hán của NPC). NPC trong game có `Id = "jx<map>_<số>"`, `Map = "jx<map>"`, và tên Hán ở chú thích cuối dòng của `Assets/Game/Core/Data/Jx2Maps.cs`. NPC game tự thêm không có tên Hán thì không nối được, ví dụ "Chủ tiệm tạp hóa" ở `jx500`; script `西北区/凤翔府/npc/杂货店老板.lua` (cửa hàng 35) là cửa hàng hợp với nó. **[C]**

Hàm có lời gọi `Sale` được coi là gọi được khi nó là `main`, hoặc tên hàm xuất hiện trong lựa chọn hội thoại (`"chữ/tên"`, `"chữ/#tên(...)"`) hay được gọi ở chỗ khác; `main` mở đầu bằng `do return end` thì cả NPC bị tắt. Đây là phân tích tĩnh, chưa chạy script. **[Đ]**

### 1.3 Cửa hàng thành thị theo loại NPC

Bảy thành chính có cùng bộ tiệm. Mỗi loại tiệm có hai bảng hàng: bảng cấp thấp (cửa hàng 33, 30, 42, 34, 39) và bảng cấp cao hơn (36, 31, 43, 37, 40). Tuyền Châu (100), Biện Kinh (200), Thành Đô (300), Đại Lý (400) dùng bảng cấp thấp; Dương Châu (150), Tương Dương (350) dùng bảng cấp cao; Phượng Tường (500) dùng bảng cấp cao cho vũ khí và áo, bảng cấp thấp cho thuốc và trang sức. Tạp hóa dùng chung cửa hàng 35 ở cả bảy thành. **[C]**

| Loại NPC (tên Hán) | Cửa hàng | Thành (id map) | NPC trong game | Hàng |
|---|---|---|---|---|
| Chủ tiệm vũ khí (武器店老板) | 33 | 100, 200, 300, 400 | jx100_01, jx200_01, jx300_01, jx400_00 | 33 món: vũ khí cơ bản cấp 1–16 mọi loại, hộp ám khí; 8 đồng đến 27 lượng 92 đồng |
| Chủ tiệm vũ khí | 36 | 150, 350, 500 | jx150_00, jx350_00, jx500_01 | 49 món: vũ khí cơ bản cấp 22–40 (trảo tới 52); 5 đồng đến 98 lượng |
| Chủ tiệm thuốc (药店老板) | 30 | 100, 200, 300, 400, 500 | jx100_02, jx200_02, jx300_02, jx400_01, jx500_05 | 18 món: các loại tán, đơn, hoàn hồi phục và Lộ thủy; 1 lượng đến 4 vàng 50 lượng |
| Chủ tiệm thuốc | 31 | 150, 350 | jx150_01, jx350_01 | giống hệt cửa hàng 30 |
| Chủ tiệm tạp hóa (杂货店老板) | 35 | 100, 150, 200, 300, 350, 400, 500 | jx100_03, jx150_02, jx200_03, jx300_03, jx350_02, jx400_02 | 51 món: Thiên/Địa/Nhân Nguyên Thạch, giám định phù 1–4, hồi thành phù 7 thành, công cụ kỹ năng sống, nguyên liệu, pháo, thẻ lễ hội; 10 đồng đến 100 vàng |
| Chủ tiệm y phục nam (男服装店老板 / 男装店老板) | 42 | 100, 200, 300, 400 | jx100_04, jx200_04, jx300_04, jx400_03 | 36 món: áo, hạ y, mão nam (thể hình 1 và 2) cấp 1–24; 8 đồng đến 32 lượng 88 đồng |
| Chủ tiệm y phục nam | 43 | 150, 350, 500 | jx150_03, jx350_03, jx500_03 | 36 món: áo, hạ y, mão nam cấp 27–50; 39 lượng 68 đồng đến 1 vàng 63 lượng 80 đồng |
| Chủ tiệm y phục nữ (服装店老板 / 女装店老板) | 34 | 100, 200, 300, 400 | jx100_05, jx200_05, jx300_05, jx400_04 | 36 món: áo, mão, hạ y nữ (thể hình 3 và 4) cấp 1–24 |
| Chủ tiệm y phục nữ | 37 | 150, 350, 500 | jx150_04, jx350_04, jx500_04 | 36 món nữ cấp 27–50 |
| Chủ tiệm trang sức (饰品店老板) | 39 | 100, 200, 300, 400, 500 | jx100_06, jx200_06, jx300_06, jx400_05, jx500_02 | 4 trang sức cấp 5–10 giá 16–40 lượng và 19 loại thiệp lễ 30 vàng |
| Chủ tiệm trang sức | 40 | 150, 350 | jx150_05, jx350_05 | 4 trang sức cấp 15–20, 48 lượng đến 1 vàng 20 lượng |
| Chưởng quỹ tửu lâu (酒楼掌柜) | 41 | 200 | không có trong game | Bánh Ngô, Băng, 10 đồng mỗi món |
| Thợ rèn (铁匠铺老板) | 12 | 100 | không có trong game | 24 vũ khí cơ bản cấp 1–16 |
| Bán ngựa (汴京马贩) | 54 | 200 | jx200_52 | 6 ngựa 10–1000 vàng, **nhánh bán đã tắt**: NPC chỉ nói "hay là bằng hữu đến Ngự các xem thử!" **[C]** |
| Thương nhân thần bí (神秘商人) | 53, 56, 57, 58, 87 | 200 | không có trong game | ngoại trang và thuốc trả bằng tiền lẻ; **mọi hàm bán đều không được gọi**, NPC chỉ còn lựa chọn đổi quân dụng **[C]** |

Đồ phái bán ở NPC của từng phái **[C]**:

| Phái | NPC (map) | Đồ thường | Bộ sơ cấp | Bộ trung | Bộ cao | Ghi chú |
|---|---|---|---|---|---|---|
| Thiếu Lâm | 祖闻达 Tổ Văn Đạt **[Đ tên Việt]** (204) | 44 | 66 | 67 | 68 | 59 (lệnh đường) không gọi được |
| Võ Đang | 鄢茹 (312) | 46 | 78 | 79 | 80 | 63 không gọi được |
| Nga My | 叶子馨 (303) | 45 | 72 | 73 | 74 | 61 không gọi được |
| Cái Bang | 分舵舵主 Phân đà đà chủ (209) | 47 | 75 | 76 | 77 | qua `faction_buysell_main(4)` |
| Đường Môn | 唐天海 (305) | 48 | 69 | 70 | 71 | 60 không gọi được |
| Dương Môn | 杨排风 Dương Bài Phong (219) | 51 | 81 | 82 | 83 | 51 có ngựa chiến Dương Môn |
| Ngũ Độc | 泰光 Thái Quang (407) | 55 | 84 | 85 | 86 | 65 không gọi được |
| Côn Lôn | 梅不容 Mai Bất Dung (509) | 112 | 113 | 114 | 115 | qua `faction_buysell_main(8)` |
| Minh Giáo | 方七佛 Phương Thất Phật (152) | 116 | 117 | 118 | (119 không gọi) | qua `sale_main(9)` |
| Thúy Yên | 何谐 Hà Hài (404) | 120 | 121 | 122 | 123 | qua `faction_buysell_main(10)` |

Bộ sơ cấp, trung, cao chỉ bán cho đệ tử bổn phái (`GetPlayerFaction()`), giá 40 lượng đến 10 vàng, 9 đến 80 vàng, 500 đến 1.200 vàng, kèm cột cống hiến sư môn. Cửa hàng 90 đến 96 (sư môn bộ 4) chỉ để xem: NPC sư môn mật thất mở chúng (`task/faction_back_room/npc_master.lua`) đã bị tắt, còn thư viện `online_activites/shimen_tier4/tier4.lua` mở chúng ở chế độ chỉ xem. **[C]**

### 1.4 Bảng NPC → cửa hàng đầy đủ (sinh tự động)

Dấu `*` là chỉ đệ tử bổn phái mua được. Cột "Không gọi tới" là cửa hàng có lời gọi `Sale` trong script nhưng hàm đó không được hội thoại nào gọi, hoặc NPC bị tắt. "(+7100, ...)" là các id map khác dùng chung thư mục script (bản sao của Biện Kinh).

| Map | NPC (tên Hán) | Script | Cửa hàng mua được | Cửa hàng chỉ xem | Không gọi tới | NPC trong game |
| --- | --- | --- | --- | --- | --- | --- |
| 100 泉州 | Chu niên khánh sứ | `online/3festival/emissary_npc.lua` | 89 | 100 | 89 |  |
| 100 泉州 | Xa phu_ném tuyết | `online/春节活动/snowwar/snowwar_worker_npc.lua` | 52 |  |  |  |
| 100 泉州 | Chủ tiệm y phục nữ (服装店老板) | `江南区/泉州/npc/服装店老板.lua` | 34 |  |  | jx100_05 Chủ tiệm y phục nữ |
| 100 泉州 | Chủ tiệm tạp hóa (杂货店老板) | `江南区/泉州/npc/杂货店老板.lua` | 35 |  |  | jx100_03 Chủ tiệm tạp hóa |
| 100 泉州 | Chủ tiệm vũ khí (武器店老板) | `江南区/泉州/npc/武器店老板.lua` | 33 |  |  | jx100_01 Chủ tiệm vũ khí |
| 100 泉州 | Chủ tiệm y phục nam (男服装店老板) | `江南区/泉州/npc/男服装店老板.lua` | 42 |  |  | jx100_04 Chủ tiệm y phục nam |
| 100 泉州 | Chủ tiệm thuốc (药店老板) | `江南区/泉州/npc/药店老板.lua` | 30 |  |  | jx100_02 Chủ tiệm thuốc |
| 100 泉州 | ? (铁匠铺老板) | `江南区/泉州/npc/铁匠铺老板.lua` | 12 |  |  |  |
| 100 泉州 | Chủ tiệm trang sức (饰品店老板) | `江南区/泉州/npc/饰品店老板.lua` | 39 |  |  | jx100_06 Chủ tiệm trang sức |
| 150 扬州 | Chủ tiệm y phục nữ (服装店老板) | `江南区/扬州/npc/服装店老板.lua` | 37 |  |  | jx150_04 Chủ tiệm y phục nữ |
| 150 扬州 | Chủ tiệm tạp hóa (杂货店老板) | `江南区/扬州/npc/杂货店老板.lua` | 35 |  |  | jx150_02 Chủ tiệm tạp hóa |
| 150 扬州 | Chủ tiệm vũ khí (武器店老板) | `江南区/扬州/npc/武器店老板.lua` | 36 |  |  | jx150_00 Chủ tiệm vũ khí |
| 150 扬州 | Chủ tiệm y phục nam (男服装店老板) | `江南区/扬州/npc/男服装店老板.lua` | 43 |  |  | jx150_03 Chủ tiệm y phục nam |
| 150 扬州 | Chủ tiệm thuốc (药店老板) | `江南区/扬州/npc/药店老板.lua` | 31 |  |  | jx150_01 Chủ tiệm thuốc |
| 150 扬州 | Chủ tiệm trang sức (饰品店老板) | `江南区/扬州/npc/饰品店老板.lua` | 40 |  |  | jx150_05 Chủ tiệm trang sức |
| 152 明教 | Phương Thất Phật (方七佛) | `江南区/明教/npc/方七佛.lua` | 116*, 117*, 118* |  |  |  |
| 200 汴京 | Chu niên khánh sứ | `online/3festival/emissary_npc.lua` | 89 | 100 | 89 |  |
| 200 汴京 | Xa phu_ném tuyết | `online/春节活动/snowwar/snowwar_worker_npc.lua` | 52 |  |  |  |
| 200 汴京 (+7100,8000,8927,8928,8935) | Chủ tiệm y phục nữ (服装店老板) | `中原一区/汴京/npc/服装店老板.lua` | 34 |  |  | jx200_05 Chủ tiệm y phục nữ |
| 200 汴京 (+7100,8000,8927,8928,8935) | Chủ tiệm tạp hóa (杂货店老板) | `中原一区/汴京/npc/杂货店老板.lua` | 35 |  |  | jx200_03 Chủ tiệm tạp hóa |
| 200 汴京 (+7100,8000,8927,8928,8935) | Chủ tiệm vũ khí (武器店老板) | `中原一区/汴京/npc/武器店老板.lua` | 33 |  |  | jx200_01 Chủ tiệm vũ khí |
| 200 汴京 (+7100,8000,8927,8928,8935) | Bán ngựa (汴京马贩) | `中原一区/汴京/npc/汴京马贩.lua` |  |  | 54 | jx200_52 Bán ngựa |
| 200 汴京 (+7100,8000,8927,8928,8935) | Chủ tiệm y phục nam (男服装店老板) | `中原一区/汴京/npc/男服装店老板.lua` | 42 |  |  | jx200_04 Chủ tiệm y phục nam |
| 200 汴京 (+7100,8000,8927,8928,8935) | Thương Nhân thần bí (神秘商人) | `中原一区/汴京/npc/神秘商人.lua` |  |  | 53, 56, 57, 58, 87 |  |
| 200 汴京 (+7100,8000,8927,8928,8935) | Chủ tiệm thuốc (药店老板) | `中原一区/汴京/npc/药店老板.lua` | 30 |  |  | jx200_02 Chủ tiệm thuốc |
| 200 汴京 (+7100,8000,8927,8928,8935) | ? (酒楼掌柜) | `中原一区/汴京/npc/酒楼掌柜.lua` | 41 |  |  |  |
| 200 汴京 (+7100,8000,8927,8928,8935) | Chủ tiệm trang sức (饰品店老板) | `中原一区/汴京/npc/饰品店老板.lua` | 39 |  |  | jx200_06 Chủ tiệm trang sức |
| 204 少林 | Huyền Không | `task/faction_back_room/npc_master.lua` |  |  | 90, 91, 92, 93, 94, 95, 96 |  |
| 204 少林 | ? (祖闻达) | `中原一区/少林/npc/祖闻达.lua` | 44, 66*, 67*, 68* |  | 59 |  |
| 209 丐帮 | Bàng Lã Vọng | `task/faction_back_room/npc_master.lua` |  |  | 90, 91, 92, 93, 94, 95, 96 |  |
| 209 丐帮 | ? (分舵舵主) | `中原一区/丐帮/npc/分舵舵主.lua` | 47, 75, 76, 77 |  |  |  |
| 219 天波杨府 | Dương Bài Phong (杨排风) | `中原一区/天波杨府/npc/杨排风.lua` | 51, 81*, 82*, 83* |  | 64 |  |
| 300 成都 | Phiêu kỵ tướng quân Quách Quân Bằng | `missions/tianmenzhen/tmz_npc.lua` |  | 147 |  |  |
| 300 成都 | Chu niên khánh sứ | `online/3festival/emissary_npc.lua` | 89 | 100 | 89 |  |
| 300 成都 | Xa phu_ném tuyết | `online/春节活动/snowwar/snowwar_worker_npc.lua` | 52 |  |  |  |
| 300 成都 | Chủ tiệm y phục nữ (服装店老板) | `中原二区/成都/npc/服装店老板.lua` | 34 |  |  | jx300_05 Chủ tiệm y phục nữ |
| 300 成都 | Chủ tiệm tạp hóa (杂货店老板) | `中原二区/成都/npc/杂货店老板.lua` | 35 |  |  | jx300_03 Chủ tiệm tạp hóa |
| 300 成都 | Chủ tiệm vũ khí (武器店老板) | `中原二区/成都/npc/武器店老板.lua` | 33 |  |  | jx300_01 Chủ tiệm vũ khí |
| 300 成都 | Chủ tiệm y phục nam (男服装店老板) | `中原二区/成都/npc/男服装店老板.lua` | 42 |  |  | jx300_04 Chủ tiệm y phục nam |
| 300 成都 | Chủ tiệm thuốc (药店老板) | `中原二区/成都/npc/药店老板.lua` | 30 |  |  | jx300_02 Chủ tiệm thuốc |
| 300 成都 | Chủ tiệm trang sức (饰品店老板) | `中原二区/成都/npc/饰品店老板.lua` | 39 |  |  | jx300_06 Chủ tiệm trang sức |
| 303 峨嵋 | Tuệ Vân Sư Thái | `task/faction_back_room/npc_master.lua` |  |  | 90, 91, 92, 93, 94, 95, 96 |  |
| 303 峨嵋 | ? (叶子馨) | `中原二区/峨嵋/npc/叶子馨.lua` | 45, 72*, 73*, 74* |  | 61 |  |
| 305 唐门 | Đường Tô Mạc | `task/faction_back_room/npc_master.lua` |  |  | 90, 91, 92, 93, 94, 95, 96 |  |
| 305 唐门 | ? (唐天海) | `中原二区/唐门/npc/唐天海.lua` | 48, 69*, 70*, 71* |  | 60 |  |
| 312 武当 | Tiết Vân Tranh | `task/faction_back_room/npc_master.lua` |  |  | 90, 91, 92, 93, 94, 95, 96 |  |
| 312 武当 | ? (鄢茹) | `中原二区/武当/npc/鄢茹.lua` | 46, 78*, 79*, 80* |  | 63 |  |
| 350 襄阳 | Học trò Thợ rèn Lưu (liutiejiangdizi) | `中原二区/襄阳/npc/liutiejiangdizi.lua` |  | 100 |  |  |
| 350 襄阳 | Chủ tiệm y phục nữ (女装店老板) | `中原二区/襄阳/npc/女装店老板.lua` | 37 |  |  | jx350_04 Chủ tiệm y phục nữ |
| 350 襄阳 | Chủ tiệm tạp hóa (杂货店老板) | `中原二区/襄阳/npc/杂货店老板.lua` | 35 |  |  | jx350_02 Chủ tiệm tạp hóa |
| 350 襄阳 | Chủ tiệm vũ khí (武器店老板) | `中原二区/襄阳/npc/武器店老板.lua` | 36 |  |  | jx350_00 Chủ tiệm vũ khí |
| 350 襄阳 | Chủ tiệm y phục nam (男装店老板) | `中原二区/襄阳/npc/男装店老板.lua` | 43 |  |  | jx350_03 Chủ tiệm y phục nam |
| 350 襄阳 | Chủ tiệm thuốc (药店老板) | `中原二区/襄阳/npc/药店老板.lua` | 31 |  |  | jx350_01 Chủ tiệm thuốc |
| 350 襄阳 | Chủ tiệm trang sức (饰品店老板) | `中原二区/襄阳/npc/饰品店老板.lua` | 40 |  |  | jx350_05 Chủ tiệm trang sức |
| 400 大理府 | Phiêu kỵ tướng quân Quách Quân Bằng | `missions/tianmenzhen/tmz_npc.lua` |  | 147 |  |  |
| 400 大理府 | Chủ tiệm y phục nữ (女装店老板) | `西南区/大理府/npc/女装店老板.lua` | 34 |  |  | jx400_04 Chủ tiệm y phục nữ |
| 400 大理府 | Chủ tiệm tạp hóa (杂货店老板) | `西南区/大理府/npc/杂货店老板.lua` | 35 |  |  | jx400_02 Chủ tiệm tạp hóa |
| 400 大理府 | Chủ tiệm vũ khí (武器店老板) | `西南区/大理府/npc/武器店老板.lua` | 33 |  |  | jx400_00 Chủ tiệm vũ khí |
| 400 大理府 | ? (男服装店老板) | `西南区/大理府/npc/男服装店老板.lua` | 42 |  |  |  |
| 400 大理府 | Chủ tiệm y phục nam (男装店老板) | `西南区/大理府/npc/男装店老板.lua` | 42 |  |  | jx400_03 Chủ tiệm y phục nam |
| 400 大理府 | Chủ tiệm thuốc (药店老板) | `西南区/大理府/npc/药店老板.lua` | 30 |  |  | jx400_01 Chủ tiệm thuốc |
| 400 大理府 | Chủ tiệm trang sức (饰品店老板) | `西南区/大理府/npc/饰品店老板.lua` | 39 |  |  | jx400_05 Chủ tiệm trang sức |
| 404 翠烟 | Hà Hài (何谐) | `西南区/翠烟/npc/何谐.lua` | 120, 121, 122, 123 |  |  |  |
| 407 五毒教 | Thái Quang (泰光) | `西南区/五毒教/npc/泰光.lua` | 55, 84*, 85*, 86* |  | 65 |  |
| 425 武林盟 | Xa Phu Tây Vực | `missions/yp/cf_npc.lua` | 30 |  |  |  |
| 425 武林盟 | Bảo Châu Kim Cang của Thiếu Lâm, Chủ Dược điếm và 12 NPC khác dùng chung script | `tong/npc_talk.lua` | 30, 35 |  |  |  |
| 500 凤翔府 | Mật thám Đại Tống Tây Vực (npc_log_in) | `missions/northwest_mission/npc/npc_log_in.lua` | 99 |  |  |  |
| 500 凤翔府 | Chủ tiệm y phục nữ (女装店老板) | `西北区/凤翔府/npc/女装店老板.lua` | 37 |  |  | jx500_04 Chủ tiệm y phục nữ |
| 500 凤翔府 | Chủ Tạp hóa (杂货店老板) | `西北区/凤翔府/npc/杂货店老板.lua` | 35 |  |  |  |
| 500 凤翔府 | Chủ tiệm vũ khí (武器店老板) | `西北区/凤翔府/npc/武器店老板.lua` | 36 |  |  | jx500_01 Chủ tiệm vũ khí |
| 500 凤翔府 | Chủ tiệm y phục nam (男装店老板) | `西北区/凤翔府/npc/男装店老板.lua` | 43 |  |  | jx500_03 Chủ tiệm y phục nam |
| 500 凤翔府 | Chủ tiệm thuốc (药店老板) | `西北区/凤翔府/npc/药店老板.lua` | 30 |  |  | jx500_05 Chủ tiệm thuốc |
| 500 凤翔府 | Chủ tiệm trang sức (饰品店老板) | `西北区/凤翔府/npc/饰品店老板.lua` | 39 |  |  | jx500_02 Chủ tiệm trang sức |
| 506 沙漠迷宫 | Ngũ Hành Trận Sứ (npc_log_in) | `missions/northwest_mission/npc/npc_log_in.lua` | 99 |  |  |  |
| 509 昆仑 | Mai Bất Dung (梅不容) | `西北区/昆仑/npc/梅不容.lua` | 112, 113, 114, 115 |  |  |  |
| 512 古阳洞二层 | Đệ Tử Côn Lôn (npc_log_in) | `missions/northwest_mission/npc/npc_log_in.lua` | 99 |  |  |  |
| 513 皇陵墓室一层 | Thủ mộ nhân (npc_log_in) | `missions/northwest_mission/npc/npc_log_in.lua` | 99 |  |  |  |
| — | — | `missions/kuafu_battle/npc/ms_liao_sr.lua` | 1 |  |  |  |
| — | — | `missions/kuafu_battle/npc/ms_song_sr.lua` | 1 |  |  |  |
| — | — | `missions/tianmenzhen/quartermaster_npc.lua` | 30 |  |  |  |
| — | — | `online/????/???????out.lua` | 52 |  |  |  |
| — | — | `online/????/snowwar/snowwar_worker_npc.lua` | 52 |  |  |  |
| — | — | `online/春节活动/扬州雪仗传送人out.lua` | 52 |  |  |  |
| — | — | `online/春节活动/襄阳雪仗传送人out.lua` | 52 |  |  |  |
| — | — | `online_activites/shimen_tier4/tier4.lua` |  | 90, 91, 92, 93, 94, 95, 96 |  |  |
| — | — | `pop/npc_smjj.lua` | 145, 146 |  |  |  |
| — | — | `task/tasklink/xiyuhushang.lua` | 88 |  |  |  |
| — | — | `藏剑山庄/task_script/task_head.lua` | 1 |  |  |  |

### 1.5 Tóm tắt các cửa hàng có NPC gọi (sinh tự động)

| Cửa hàng | Loại hàng | Số món | Giá ngân lượng | Tiền tệ (số món) | NPC gọi được |
| --- | --- | --- | --- | --- | --- |
| 1 | vũ khí | 37 | 8 đồng – 5 vàng 65 lượng 76 đồng | ngân lượng 37 | `ms_liao_sr.lua`; `ms_song_sr.lua`; `task_head.lua` |
| 12 | vũ khí | 24 | 8 đồng – 27 lượng 92 đồng | ngân lượng 24 | 100 铁匠铺老板 |
| 30 | dược phẩm + vật phẩm | 18 | 1 lượng – 4 vàng 50 lượng | ngân lượng 18 | 100 Chủ tiệm thuốc; 200 Chủ tiệm thuốc; 300 Chủ tiệm thuốc; 400 Chủ tiệm thuốc; 425 Bảo Châu Kim Cang của Thiếu Lâm, Chủ Dược điếm và 12 NPC khác dùng chung script; 425 Xa Phu Tây Vực; 500 Chủ tiệm thuốc; `quartermaster_npc.lua` |
| 31 | dược phẩm + vật phẩm | 18 | 1 lượng – 4 vàng 50 lượng | ngân lượng 18 | 150 Chủ tiệm thuốc; 350 Chủ tiệm thuốc |
| 33 | vũ khí + vật phẩm | 33 | 5 đồng – 27 lượng 92 đồng | ngân lượng 33 | 100 Chủ tiệm vũ khí; 200 Chủ tiệm vũ khí; 300 Chủ tiệm vũ khí; 400 Chủ tiệm vũ khí |
| 34 | y phục + mão + hạ y | 36 | 8 đồng – 32 lượng 88 đồng | ngân lượng 36 | 100 Chủ tiệm y phục nữ; 200 Chủ tiệm y phục nữ; 300 Chủ tiệm y phục nữ; 400 Chủ tiệm y phục nữ |
| 35 | vật phẩm + dược phẩm + công cụ | 51 | 10 đồng – 100 vàng | ngân lượng 51 | 100 Chủ tiệm tạp hóa; 150 Chủ tiệm tạp hóa; 200 Chủ tiệm tạp hóa; 300 Chủ tiệm tạp hóa; 350 Chủ tiệm tạp hóa; 400 Chủ tiệm tạp hóa; 425 Bảo Châu Kim Cang của Thiếu Lâm, Chủ Dược điếm và 12 NPC khác dùng chung script; 500 Chủ Tạp hóa |
| 36 | vũ khí + vật phẩm | 49 | 5 đồng – 98 lượng | ngân lượng 49 | 150 Chủ tiệm vũ khí; 350 Chủ tiệm vũ khí; 500 Chủ tiệm vũ khí |
| 37 | y phục + mão + hạ y | 36 | 39 lượng 68 đồng – 1 vàng 63 lượng 80 đồng | ngân lượng 36 | 150 Chủ tiệm y phục nữ; 350 Chủ tiệm y phục nữ; 500 Chủ tiệm y phục nữ |
| 39 | vật phẩm + trang sức | 23 | 16 lượng – 30 vàng | ngân lượng 23 | 100 Chủ tiệm trang sức; 200 Chủ tiệm trang sức; 300 Chủ tiệm trang sức; 400 Chủ tiệm trang sức; 500 Chủ tiệm trang sức |
| 40 | trang sức | 4 | 48 lượng – 1 vàng 20 lượng | ngân lượng 4 | 150 Chủ tiệm trang sức; 350 Chủ tiệm trang sức |
| 41 | dược phẩm | 2 | 10 đồng – 10 đồng | ngân lượng 2 | 200 酒楼掌柜 |
| 42 | y phục + hạ y + mão | 36 | 8 đồng – 32 lượng 88 đồng | ngân lượng 36 | 100 Chủ tiệm y phục nam; 200 Chủ tiệm y phục nam; 300 Chủ tiệm y phục nam; 400 Chủ tiệm y phục nam; 400 男服装店老板 |
| 43 | y phục + hạ y + mão | 36 | 39 lượng 68 đồng – 1 vàng 63 lượng 80 đồng | ngân lượng 36 | 150 Chủ tiệm y phục nam; 350 Chủ tiệm y phục nam; 500 Chủ tiệm y phục nam |
| 44 | vũ khí + vật phẩm + dược phẩm | 18 | 5 đồng – 20 vàng | ngân lượng 18 | 204 祖闻达 |
| 45 | vũ khí + vật phẩm + dược phẩm | 11 | 8 đồng – 20 vàng | ngân lượng 11 | 303 叶子馨 |
| 46 | vũ khí + dược phẩm + vật phẩm | 10 | 8 đồng – 20 vàng | ngân lượng 10 | 312 鄢茹 |
| 47 | vũ khí + dược phẩm + vật phẩm | 12 | 8 đồng – 20 vàng | ngân lượng 12 | 209 分舵舵主 |
| 48 | vật phẩm + vũ khí + dược phẩm | 20 | 2 đồng – 200 vàng | ngân lượng 20 | 305 唐天海 |
| 51 | vũ khí + vật phẩm + ngựa | 12 | 5 đồng – 500 vàng | ngân lượng 12 | 219 Dương Bài Phong |
| 52 | vật phẩm | 4 | 1 lượng – 5 lượng | ngân lượng 4 | 100 Xa phu_ném tuyết; 200 Xa phu_ném tuyết; 300 Xa phu_ném tuyết; `???????out.lua`; `snowwar_worker_npc.lua`; `扬州雪仗传送人out.lua`; `襄阳雪仗传送人out.lua` |
| 53 | vật phẩm | 3 |  | tiền lẻ 3 | không (hàm bán không được gọi) |
| 54 | ngựa | 6 | 10 vàng – 1000 vàng | ngân lượng 6 | không (hàm bán không được gọi) |
| 55 | dược phẩm + vật phẩm + vũ khí | 16 | 1 lượng – 300 vàng | ngân lượng 16 | 407 Thái Quang |
| 56 | ngoại trang | 76 |  | tiền lẻ 76 | không (hàm bán không được gọi) |
| 57 | ngoại trang | 72 |  | tiền lẻ 72 | không (hàm bán không được gọi) |
| 58 | ngoại trang | 72 |  | tiền lẻ 72 | không (hàm bán không được gọi) |
| 59 | vật phẩm | 6 | 1 vàng – 50 vàng | ngân lượng 6 | không (hàm bán không được gọi) |
| 60 | vật phẩm | 2 | 1 vàng – 50 vàng | ngân lượng 2 | không (hàm bán không được gọi) |
| 61 | vật phẩm | 4 | 1 vàng – 50 vàng | ngân lượng 4 | không (hàm bán không được gọi) |
| 63 | vật phẩm | 4 | 1 vàng – 50 vàng | ngân lượng 4 | không (hàm bán không được gọi) |
| 64 | vật phẩm | 4 | 1 vàng – 50 vàng | ngân lượng 4 | không (hàm bán không được gọi) |
| 65 | vật phẩm | 4 | 1 vàng – 50 vàng | ngân lượng 4 | không (hàm bán không được gọi) |
| 66 | vũ khí + hạ y + mão | 29 | 40 lượng – 10 vàng | ngân lượng 29 | 204 祖闻达 |
| 67 | vũ khí + trang sức + y phục | 35 | 9 vàng – 80 vàng | ngân lượng 35 | 204 祖闻达 |
| 68 | vật phẩm + hạ y + trang sức | 19 | 500 vàng – 1000 vàng | ngân lượng 19 | 204 祖闻达 |
| 69 | vũ khí + hạ y + mão | 33 | 40 lượng – 10 vàng | ngân lượng 33 | 305 唐天海 |
| 70 | vũ khí + trang sức + y phục | 41 | 9 vàng – 80 vàng | ngân lượng 41 | 305 唐天海 |
| 71 | hạ y + trang sức + vật phẩm | 10 | 500 vàng – 1000 vàng | ngân lượng 10 | 305 唐天海 |
| 72 | vũ khí + hạ y + mão | 18 | 40 lượng – 10 vàng | ngân lượng 18 | 303 叶子馨 |
| 73 | vũ khí + trang sức + y phục | 22 | 9 vàng – 80 vàng | ngân lượng 22 | 303 叶子馨 |
| 74 | hạ y + vật phẩm + trang sức | 12 | 500 vàng – 1000 vàng | ngân lượng 12 | 303 叶子馨 |
| 75 | vũ khí + hạ y + mão | 34 | 40 lượng – 10 vàng | ngân lượng 34 | 209 分舵舵主 |
| 76 | vũ khí + trang sức + y phục | 42 | 9 vàng – 80 vàng | ngân lượng 42 | 209 分舵舵主 |
| 77 | hạ y + trang sức + vật phẩm | 20 | 500 vàng – 1000 vàng | ngân lượng 20 | 209 分舵舵主 |
| 78 | vũ khí + hạ y + mão | 34 | 40 lượng – 10 vàng | ngân lượng 34 | 312 鄢茹 |
| 79 | vũ khí + trang sức + y phục | 42 | 9 vàng – 80 vàng | ngân lượng 42 | 312 鄢茹 |
| 80 | hạ y + trang sức + vật phẩm | 20 | 500 vàng – 1000 vàng | ngân lượng 20 | 312 鄢茹 |
| 81 | vũ khí + hạ y + mão | 34 | 40 lượng – 10 vàng | ngân lượng 34 | 219 Dương Bài Phong |
| 82 | vũ khí + trang sức + y phục | 42 | 9 vàng – 80 vàng | ngân lượng 42 | 219 Dương Bài Phong |
| 83 | hạ y + trang sức + vật phẩm | 20 | 500 vàng – 1000 vàng | ngân lượng 20 | 219 Dương Bài Phong |
| 84 | vũ khí + hạ y + mão | 34 | 40 lượng – 10 vàng | ngân lượng 34 | 407 Thái Quang |
| 85 | vũ khí + trang sức + y phục | 42 | 9 vàng – 80 vàng | ngân lượng 42 | 407 Thái Quang |
| 86 | hạ y + trang sức + vật phẩm | 20 | 500 vàng – 1000 vàng | ngân lượng 20 | 407 Thái Quang |
| 87 | ngoại trang | 40 |  | tiền lẻ 40 | không (hàm bán không được gọi) |
| 88 | vật phẩm | 17 | 1 đồng – 1500 vàng | ngân lượng 17 | `xiyuhushang.lua` |
| 89 | vật phẩm | 7 | 10 lượng – 5 vàng | ngân lượng 7 | 100 Chu niên khánh sứ; 200 Chu niên khánh sứ; 300 Chu niên khánh sứ |
| 90 | trang sức + vũ khí + mão | 84 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 76, ngân lượng 8 | `tier4.lua` |
| 91 | trang sức + mão + y phục | 56 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 48, ngân lượng 8 | `tier4.lua` |
| 92 | trang sức + mão + y phục | 56 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 48, ngân lượng 8 | `tier4.lua` |
| 93 | trang sức + mão + y phục | 112 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 96, ngân lượng 16 | `tier4.lua` |
| 94 | trang sức + mão + y phục | 112 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 96, ngân lượng 16 | `tier4.lua` |
| 95 | trang sức + mão + y phục | 112 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 96, ngân lượng 16 | `tier4.lua` |
| 96 | trang sức + mão + y phục | 112 | 1 lượng – 1 lượng | miễn phí hoặc chưa đặt giá 96, ngân lượng 16 | `tier4.lua` |
| 99 | vật phẩm | 6 | 10 vàng – 30 vàng | ngân lượng 6 | 500 Mật thám Đại Tống Tây Vực; 506 Ngũ Hành Trận Sứ; 512 Đệ Tử Côn Lôn; 513 Thủ mộ nhân |
| 100 | trang sức | 8 |  | không bán (giá 999.000.000) 8 | 100 Chu niên khánh sứ; 200 Chu niên khánh sứ; 300 Chu niên khánh sứ; 350 Học trò Thợ rèn Lưu |
| 112 | vật phẩm + vũ khí + ngoại trang | 35 | 8 đồng – 200 vàng | ngân lượng 35 | 509 Mai Bất Dung |
| 113 | mão + y phục + hạ y | 16 | 40 lượng – 40 lượng | ngân lượng 16 | 509 Mai Bất Dung |
| 114 | mão + y phục + hạ y | 20 | 9 vàng – 10 vàng | ngân lượng 20 | 509 Mai Bất Dung |
| 115 | trang sức + mão + y phục | 14 | 1 lượng – 1200 vàng | ngân lượng 14 | 509 Mai Bất Dung |
| 116 | vật phẩm + ngoại trang + vũ khí | 51 | 2 lượng 87 đồng – 200 vàng | ngân lượng 51 | 152 Phương Thất Phật |
| 117 | mão + y phục + hạ y | 48 | 40 lượng – 40 lượng | ngân lượng 48 | 152 Phương Thất Phật |
| 118 | mão + y phục + hạ y | 60 | 9 vàng – 9 vàng | ngân lượng 60 | 152 Phương Thất Phật |
| 120 | vật phẩm + vũ khí + ngoại trang | 42 | 10 đồng – 200 vàng | ngân lượng 42 | 404 Hà Hài |
| 121 | mão + y phục + hạ y | 16 | 40 lượng – 40 lượng | ngân lượng 16 | 404 Hà Hài |
| 122 | mão + y phục + hạ y | 20 | 9 vàng – 9 vàng | ngân lượng 20 | 404 Hà Hài |
| 123 | trang sức + mão + y phục | 28 | 1 lượng – 1200 vàng | ngân lượng 28 | 404 Hà Hài |
| 145 | vật phẩm | 1 | 1 vàng – 1 vàng | ngân lượng 1 | `npc_smjj.lua` |
| 146 | vật phẩm | 8 | 50 vàng – 50 vàng | ngân lượng 8 | `npc_smjj.lua` |
| 147 | vũ khí + vật phẩm + trang sức | 80 | 1 lượng – 9 vàng | không bán (giá 999.000.000) 58, ngân lượng 22 | 300 Phiêu kỵ tướng quân Quách Quân Bằng; 400 Phiêu kỵ tướng quân Quách Quân Bằng |

Cửa hàng không NPC nào gọi: 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 32, 38, 49, 50, 62, 97, 98, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 119, 124, 125, 126, 127, 128, 129, 130, 131, 132, 133, 134, 135, 136, 137, 138, 139, 140, 141, 142, 143, 144, 148, 149, 150, 151, 152, 153, 154, 155, 156, 157, 158, 159, 160, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170.

### 1.6 Hàng của cửa hàng thành thị (sinh tự động)

Cột "Giới tính / thể hình" theo bảng món: giới tính 1 nam, 2 nữ; thể hình 1 nam tiêu chuẩn, 2 nam khôi ngô, 3 nữ gợi cảm, 4 kiều nữ. Hàng của mọi cửa hàng khác nằm trong `shops.tsv`.

**Cửa hàng 30** (dược phẩm + vật phẩm, 18 món; NPC: 100 Chủ tiệm thuốc; 200 Chủ tiệm thuốc; 300 Chủ tiệm thuốc; 400 Chủ tiệm thuốc; 425 Bảo Châu Kim Cang của Thiếu Lâm, Chủ Dược điếm và 12 NPC khác dùng chung script; 425 Xa Phu Tây Vực; 500 Chủ tiệm thuốc; `quartermaster_npc.lua`)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 1/0/2 | Kim Sáng Tán | 1 lượng |  |  |
| 1/0/3 | Chỉ Huyết Tán | 3 lượng |  |  |
| 1/0/4 | Bạch Vân tán | 7 lượng 20 đồng |  |  |
| 1/0/7 | Tiểu Hoàn đơn | 1 lượng |  |  |
| 1/0/8 | Hoàn Dương đơn | 2 lượng |  |  |
| 1/0/9 | Đại Hoàn đơn | 7 lượng |  |  |
| 1/0/12 | Thanh Tâm tán | 2 lượng 40 đồng |  |  |
| 1/0/13 | ích Khí tán | 4 lượng 80 đồng |  |  |
| 1/0/14 | Ngọc Linh tán | 8 lượng |  |  |
| 2/0/351 | Lộ thủy | 10 lượng |  |  |
| 1/0/5 | Thiên Hương Cẩm Tục | 2 vàng 50 lượng |  |  |
| 1/0/6 | Hắc Ngọc Đoạn Tục Cao | 3 vàng |  |  |
| 1/0/10 | Nhất Nguyên Phục Thủy Đơn | 2 vàng 30 lượng |  |  |
| 1/0/11 | Vạn Vật Quy Nguyên Đơn | 2 vàng 80 lượng |  |  |
| 1/0/15 | Ngũ Hoa Ngọc Lộ Hoàn | 3 vàng |  |  |
| 1/0/16 | Sinh Sinh Hóa Tán | 3 vàng 50 lượng |  |  |
| 1/0/20 | Ngư Dịch Đơn | 4 vàng 50 lượng |  |  |
| 1/0/25 | Thất Trùng Thất Hoa Tán | 4 vàng 50 lượng |  |  |

**Cửa hàng 31** (dược phẩm + vật phẩm, 18 món; NPC: 150 Chủ tiệm thuốc; 350 Chủ tiệm thuốc)

Hàng và giá giống hệt cửa hàng 30.

**Cửa hàng 33** (vũ khí + vật phẩm, 33 món; NPC: 100 Chủ tiệm vũ khí; 200 Chủ tiệm vũ khí; 300 Chủ tiệm vũ khí; 400 Chủ tiệm vũ khí)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/0/1 | Hiệp Thiếu Hộ Uyển | 8 đồng | 1 |  |
| 0/0/2 | Trạm Ngân Hộ Uyển | 3 lượng 12 đồng | 6 |  |
| 0/0/3 | Phi Ngư thủ | 11 lượng 48 đồng | 10 |  |
| 0/0/4 | Hồng Ma thủ | 27 lượng 64 đồng | 16 |  |
| 0/2/14 | Hiệp Thiếu kiếm | 8 đồng | 1 |  |
| 0/2/15 | Tùng Văn kiếm | 2 lượng 96 đồng | 6 |  |
| 0/2/16 | Linh Xà kiếm | 10 lượng 92 đồng | 10 |  |
| 0/2/17 | Xích Sa kiếm | 26 lượng 24 đồng | 16 |  |
| 0/5/27 | Hiệp Thiếu côn | 8 đồng | 1 |  |
| 0/5/28 | Tề Mi côn | 3 lượng 8 đồng | 6 |  |
| 0/5/29 | Thủy Hỏa côn | 11 lượng 36 đồng | 10 |  |
| 0/5/30 | Tứ Bình côn | 27 lượng 36 đồng | 16 |  |
| 0/1/40 | Hiệp Thiếu ám Khí | 8 đồng | 1 |  |
| 0/1/41 | Ngũ Quang thạch | 2 lượng 92 đồng | 6 |  |
| 0/1/42 | Liễu Diệp đao | 10 lượng 80 đồng | 10 |  |
| 0/1/43 | Đoạn Trường tiêu | 25 lượng 96 đồng | 16 |  |
| 0/3/53 | Giới Đao | 11 lượng 4 đồng | 10 |  |
| 0/3/54 | Chiết Thiết đao | 26 lượng 52 đồng | 16 |  |
| 0/10/64 | Ngọc Vận cầm | 11 lượng 12 đồng | 10 |  |
| 0/10/65 | Kinh Đào cầm | 26 lượng 80 đồng | 16 |  |
| 0/9/75 | Phán Quan bút | 11 lượng 24 đồng | 10 |  |
| 0/9/76 | Chiết Xung bút | 27 lượng 8 đồng | 16 |  |
| 0/8/86 | Tích trượng | 11 lượng 60 đồng | 10 |  |
| 0/8/87 | Hoằng Pháp trượng | 27 lượng 92 đồng | 16 |  |
| 2/11/0 | ám khí | 5 đồng |  |  |
| 0/6/97 | Thiết thương | 11 lượng 4 đồng | 10 |  |
| 0/6/98 | Điểm Cang thương | 26 lượng 52 đồng | 16 |  |
| 0/4/108 | Trúc Mộc cung | 11 lượng 4 đồng | 10 |  |
| 0/4/109 | Thanh Đằng cung | 26 lượng 52 đồng | 16 |  |
| 0/11/1 | Hắc Thiết trảo | 2 lượng 87 đồng | 10 |  |
| 0/11/2 | Tinh Cang trảo | 6 lượng 91 đồng | 16 |  |
| 0/7/1 | Liễu Diệp Song Đao | 2 lượng 87 đồng | 10 |  |
| 0/7/2 | Nguyệt Nha thích | 6 lượng 91 đồng | 16 |  |

**Cửa hàng 36** (vũ khí + vật phẩm, 49 món; NPC: 150 Chủ tiệm vũ khí; 350 Chủ tiệm vũ khí; 500 Chủ tiệm vũ khí)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/0/5 | Xuyên Vân thủ | 36 lượng 68 đồng | 22 |  |
| 0/0/6 | Tam Dương thủ | 46 lượng 48 đồng | 28 |  |
| 0/0/7 | Thiên Ngưu thủ | 64 lượng 16 đồng | 34 |  |
| 0/0/8 | Bích Xà thủ | 97 lượng 4 đồng | 40 |  |
| 0/2/18 | Thanh Minh kiếm | 34 lượng 84 đồng | 22 |  |
| 0/2/19 | Huyết Sát kiếm | 44 lượng 16 đồng | 28 |  |
| 0/2/20 | Hàm Quang kiếm | 60 lượng 96 đồng | 34 |  |
| 0/2/21 | Tích Dương | 92 lượng 16 đồng | 40 |  |
| 0/5/31 | Phổ Độ côn | 36 lượng 32 đồng | 22 |  |
| 0/5/32 | Hạc Vũ côn | 46 lượng | 28 |  |
| 0/5/33 | Phân Thủy côn | 63 lượng 52 đồng | 34 |  |
| 0/5/34 | Tiềm Long côn | 96 lượng 8 đồng | 40 |  |
| 0/1/44 | Phá Diệt Thần Châm | 34 lượng 48 đồng | 22 |  |
| 0/1/45 | Tử Mẫu Ly Hồn Tiễn | 43 lượng 68 đồng | 28 |  |
| 0/1/46 | Hắc Huyết Thần Châm | 60 lượng 32 đồng | 34 |  |
| 0/1/47 | Ngọc Phong châm | 91 lượng 20 đồng | 40 |  |
| 0/3/55 | Liệt Diệm đao | 35 lượng 20 đồng | 22 |  |
| 0/3/56 | Ngũ Hổ Đoạn Môn Đao | 44 lượng 64 đồng | 28 |  |
| 0/3/57 | Cửu Âm đao | 61 lượng 60 đồng | 34 |  |
| 0/3/58 | Phá Sơn đao | 93 lượng 16 đồng | 40 |  |
| 0/10/66 | Bôn Lôi cầm | 35 lượng 60 đồng | 22 |  |
| 0/10/67 | Phi Bộc Liên Châu | 45 lượng 8 đồng | 28 |  |
| 0/10/68 | Lôi Động Vạn Vật | 62 lượng 24 đồng | 34 |  |
| 0/10/69 | Huyền Nhai Phi Bộc | 94 lượng 12 đồng | 40 |  |
| 0/9/77 | Xuân Phong bút | 35 lượng 96 đồng | 22 |  |
| 0/9/78 | Kinh Lôi bút | 45 lượng 56 đồng | 28 |  |
| 0/9/79 | Vô Hồi bút | 62 lượng 88 đồng | 34 |  |
| 0/9/80 | Truy Nguyệt bút | 95 lượng 8 đồng | 40 |  |
| 0/8/88 | Tam Bảo trượng | 37 lượng 4 đồng | 22 |  |
| 0/8/89 | Phục Ma trượng | 46 lượng 96 đồng | 28 |  |
| 0/8/90 | Phổ Độ trượng | 64 lượng 80 đồng | 34 |  |
| 0/8/91 | Nguyệt Luân trượng | 98 lượng | 40 |  |
| 2/11/0 | ám khí | 5 đồng |  |  |
| 0/6/99 | Lục Lăng thương | 35 lượng 20 đồng | 22 |  |
| 0/6/100 | Câu Liêm thương | 44 lượng 64 đồng | 28 |  |
| 0/6/101 | Truy Hồn thương | 61 lượng 60 đồng | 34 |  |
| 0/6/102 | Tú Cốt thương | 93 lượng 16 đồng | 40 |  |
| 0/4/110 | Tinh Thiết cung | 35 lượng 20 đồng | 22 |  |
| 0/4/111 | Lạc Nhạn cung | 44 lượng 64 đồng | 28 |  |
| 0/4/112 | Xuyên Tâm cung | 61 lượng 60 đồng | 34 |  |
| 0/4/113 | Trục Nguyệt cung | 93 lượng 16 đồng | 40 |  |
| 0/11/3 | Cơ Quan trảo | 9 lượng 17 đồng | 22 |  |
| 0/11/4 | Phi Hoành trảo | 11 lượng 62 đồng | 28 |  |
| 0/11/5 | ám thích | 16 lượng 4 đồng | 34 |  |
| 0/11/8 | Vạn Kiếp | 53 lượng 68 đồng | 52 |  |
| 0/7/3 | Đối Phi thích | 9 lượng 17 đồng | 22 |  |
| 0/7/4 | Hồng ấn đao | 11 lượng 62 đồng | 28 |  |
| 0/7/5 | Biên Bức đao | 16 lượng 4 đồng | 34 |  |
| 0/7/6 | Nộ Hồng | 24 lượng 26 đồng | 40 |  |

**Cửa hàng 42** (y phục + hạ y + mão, 36 món; NPC: 100 Chủ tiệm y phục nam; 200 Chủ tiệm y phục nam; 300 Chủ tiệm y phục nam; 400 Chủ tiệm y phục nam; 400 男服装店老板)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/100/1 | Hiệp Thiếu bố y | 8 đồng | 1 | 1 / 1 |
| 0/100/2 | Hắc Tạo bố y | 2 lượng 80 đồng | 6 | 1 / 1 |
| 0/100/3 | Tử Câm Bố Y | 10 lượng 32 đồng | 10 | 1 / 1 |
| 0/100/4 | Bàn Long Tú | 12 lượng 20 đồng | 11 | 1 / 1 |
| 0/100/5 | Thương Lang y | 28 lượng 96 đồng | 18 | 1 / 1 |
| 0/100/6 | Yểm Tâm giáp | 30 lượng 64 đồng | 19 | 1 / 1 |
| 0/100/19 | Hiệp Thiếu y | 8 đồng | 1 | 1 / 2 |
| 0/100/20 | Thiết Hộ Kiên | 2 lượng 80 đồng | 6 | 1 / 2 |
| 0/100/21 | Thú Hộ Kiên | 10 lượng 32 đồng | 10 | 1 / 2 |
| 0/100/22 | Cẩm Ti Cân | 12 lượng 20 đồng | 11 | 1 / 2 |
| 0/100/23 | Hào Hiệp y | 28 lượng 96 đồng | 18 | 1 / 2 |
| 0/100/24 | Kim Ngọc Trù sam | 30 lượng 64 đồng | 19 | 1 / 2 |
| 0/101/1 | Hiệp Thiếu Bố Trang | 76 đồng | 3 | 1 / 1 |
| 0/101/2 | Viễn Túc trang | 9 lượng 76 đồng | 10 | 1 / 1 |
| 0/101/3 | Lang Bì trang | 21 lượng 44 đồng | 15 | 1 / 1 |
| 0/101/4 | Như ý trang | 23 lượng 48 đồng | 16 | 1 / 1 |
| 0/101/5 | Hổ Bì trang | 31 lượng 88 đồng | 23 | 1 / 1 |
| 0/101/6 | Khinh Giáp trang | 32 lượng 88 đồng | 24 | 1 / 1 |
| 0/101/19 | Hiệp Thiếu trang | 76 đồng | 3 | 1 / 2 |
| 0/101/20 | Hồi Phong trang | 9 lượng 76 đồng | 10 | 1 / 2 |
| 0/101/21 | Mãng Ngưu trang | 21 lượng 44 đồng | 15 | 1 / 2 |
| 0/101/22 | Kim Tơ trang | 23 lượng 48 đồng | 16 | 1 / 2 |
| 0/101/23 | Hào Hiệp trang | 31 lượng 88 đồng | 23 | 1 / 2 |
| 0/101/24 | Kim Lũ trang | 32 lượng 88 đồng | 24 | 1 / 2 |
| 0/103/1 | Thiếu Hiệp Cân | 52 đồng | 2 | 1 / 1 |
| 0/103/2 | Phong Vũ Cân | 5 lượng 44 đồng | 8 | 1 / 1 |
| 0/103/3 | Anh Hùng Cân | 15 lượng 84 đồng | 13 | 1 / 1 |
| 0/103/4 | Cẩm Bố cân | 18 lượng 28 đồng | 14 | 1 / 1 |
| 0/103/5 | Mãn Nguyệt Lạp | 29 lượng | 21 | 1 / 1 |
| 0/103/6 | Kim Phong Quán | 29 lượng 36 đồng | 22 | 1 / 1 |
| 0/103/19 | Hiệp Thiếu bố cân | 52 đồng | 2 | 1 / 2 |
| 0/103/20 | Hắc Cẩm bố cân | 5 lượng 44 đồng | 8 | 1 / 2 |
| 0/103/21 | Ngưu Bì đầu cân | 15 lượng 84 đồng | 13 | 1 / 2 |
| 0/103/22 | Kim Điều cân | 18 lượng 28 đồng | 14 | 1 / 2 |
| 0/103/23 | Vũ Thắng Sa Mão | 29 lượng | 21 | 1 / 2 |
| 0/103/24 | Hoàng Trù Thúc cân | 29 lượng 36 đồng | 22 | 1 / 2 |

**Cửa hàng 43** (y phục + hạ y + mão, 36 món; NPC: 150 Chủ tiệm y phục nam; 350 Chủ tiệm y phục nam; 500 Chủ tiệm y phục nam)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/100/7 | Thần Hành phục | 39 lượng 68 đồng | 27 | 1 / 1 |
| 0/100/8 | Thanh Sương bào | 41 lượng 84 đồng | 28 | 1 / 1 |
| 0/100/9 | Tham Lang y | 61 lượng 8 đồng | 35 | 1 / 1 |
| 0/100/10 | Xích Đồng trụ | 64 lượng 80 đồng | 36 | 1 / 1 |
| 0/100/11 | Nhuyễn Kim y | 1 vàng 11 lượng 56 đồng | 44 | 1 / 1 |
| 0/100/12 | Thương  Lan y | 1 vàng 19 lượng 44 đồng | 45 | 1 / 1 |
| 0/100/25 | Lục Lâm trang | 39 lượng 68 đồng | 27 | 1 / 2 |
| 0/100/26 | Hoàng Hổ y | 41 lượng 84 đồng | 28 | 1 / 2 |
| 0/100/27 | Thần Ngưu Hộ giáp | 61 lượng 8 đồng | 35 | 1 / 2 |
| 0/100/28 | Tử Thanh Sương Hoa sam | 64 lượng 80 đồng | 36 | 1 / 2 |
| 0/100/29 | Di Nhiêm Khách y | 1 vàng 11 lượng 56 đồng | 44 | 1 / 2 |
| 0/100/30 | Thiên Nhẫn y | 1 vàng 19 lượng 44 đồng | 45 | 1 / 2 |
| 0/101/7 | Dạ Hành trang | 49 lượng 40 đồng | 32 | 1 / 1 |
| 0/101/8 | Hỏa Tường trang | 51 lượng 76 đồng | 33 | 1 / 1 |
| 0/101/9 | Xích Lân trang | 82 lượng 48 đồng | 40 | 1 / 1 |
| 0/101/10 | Như ý trang | 87 lượng 24 đồng | 41 | 1 / 1 |
| 0/101/11 | Long Bì trang | 1 vàng 51 lượng 48 đồng | 49 | 1 / 1 |
| 0/101/12 | Huyền ảnh trang | 1 vàng 63 lượng 80 đồng | 50 | 1 / 1 |
| 0/101/25 | Du Hiệp trang | 49 lượng 40 đồng | 32 | 1 / 2 |
| 0/101/26 | Hổ Bì Kình Trang | 51 lượng 76 đồng | 33 | 1 / 2 |
| 0/101/27 | Cẩm Lan trang | 82 lượng 48 đồng | 40 | 1 / 2 |
| 0/101/28 | Thanh Sương trang | 87 lượng 24 đồng | 41 | 1 / 2 |
| 0/101/29 | Thiên Phong trang | 1 vàng 51 lượng 48 đồng | 49 | 1 / 2 |
| 0/101/30 | Bí ẩn trang | 1 vàng 63 lượng 80 đồng | 50 | 1 / 2 |
| 0/103/7 | Mông Diện Cân | 41 lượng 84 đồng | 30 | 1 / 1 |
| 0/103/8 | Hoa Dương cân | 44 lượng 60 đồng | 31 | 1 / 1 |
| 0/103/9 | Thiết Tuyến Lạp | 67 lượng 80 đồng | 38 | 1 / 1 |
| 0/103/10 | Dật ẩn Quán | 72 lượng 44 đồng | 39 | 1 / 1 |
| 0/103/11 | Hồng Lăng Cân | 1 vàng 22 lượng 56 đồng | 47 | 1 / 1 |
| 0/103/12 | Hàng Vân Thúc đái | 1 vàng 32 lượng 8 đồng | 48 | 1 / 1 |
| 0/103/25 | Thần Mộc cân | 41 lượng 84 đồng | 30 | 1 / 2 |
| 0/103/26 | Nhược Thủy Lạp | 44 lượng 60 đồng | 31 | 1 / 2 |
| 0/103/27 | Chu Tước Thúc cân | 67 lượng 80 đồng | 38 | 1 / 2 |
| 0/103/28 | Hải Thần kết | 72 lượng 44 đồng | 39 | 1 / 2 |
| 0/103/29 | Định Quốc Tử Cân | 1 vàng 22 lượng 56 đồng | 47 | 1 / 2 |
| 0/103/30 | Mật Nhẫn Diện tráo | 1 vàng 32 lượng 8 đồng | 48 | 1 / 2 |

**Cửa hàng 34** (y phục + mão + hạ y, 36 món; NPC: 100 Chủ tiệm y phục nữ; 200 Chủ tiệm y phục nữ; 300 Chủ tiệm y phục nữ; 400 Chủ tiệm y phục nữ)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/100/37 | Thái Thường | 8 đồng | 1 | 2 / 3 |
| 0/100/38 | Tử Lăng Thường | 2 lượng 80 đồng | 6 | 2 / 3 |
| 0/100/39 | Tử Nhung Thường | 10 lượng 32 đồng | 10 | 2 / 3 |
| 0/100/40 | Tâm ấn Thường | 12 lượng 20 đồng | 11 | 2 / 3 |
| 0/100/41 | Vũ Luyện Thường | 28 lượng 96 đồng | 18 | 2 / 3 |
| 0/100/42 | Thiên Ma Thường | 30 lượng 64 đồng | 19 | 2 / 3 |
| 0/100/55 | Vũ Thường | 8 đồng | 1 | 2 / 4 |
| 0/100/56 | Hồng Vân Thường | 2 lượng 80 đồng | 6 | 2 / 4 |
| 0/100/57 | Tử Kinh sam | 10 lượng 32 đồng | 10 | 2 / 4 |
| 0/100/58 | Linh Vận Thường | 12 lượng 20 đồng | 11 | 2 / 4 |
| 0/100/59 | Cân Quắc sam | 28 lượng 96 đồng | 18 | 2 / 4 |
| 0/100/60 | Phong Vũ Thường | 30 lượng 64 đồng | 19 | 2 / 4 |
| 0/103/37 | Đào Mộc Trâm | 52 đồng | 2 | 2 / 3 |
| 0/103/38 | Thái Mộc Trâm | 5 lượng 44 đồng | 8 | 2 / 3 |
| 0/103/39 | Phòng Phong Lạp | 15 lượng 84 đồng | 13 | 2 / 3 |
| 0/103/40 | Tị Thủy Lạp | 18 lượng 28 đồng | 14 | 2 / 3 |
| 0/103/41 | Thanh Đồng kết | 29 lượng | 21 | 2 / 3 |
| 0/103/42 | San Hô trâm | 29 lượng 36 đồng | 22 | 2 / 3 |
| 0/103/55 | Đào Mộc thoa | 52 đồng | 2 | 2 / 4 |
| 0/103/56 | Thái Văn Mộc trâm | 5 lượng 44 đồng | 8 | 2 / 4 |
| 0/103/57 | Trầm Mộc Thúc trâm | 15 lượng 84 đồng | 13 | 2 / 4 |
| 0/103/58 | Ngân Linh Trâm | 18 lượng 28 đồng | 14 | 2 / 4 |
| 0/103/59 | Quỷ Diện Thúc cân | 29 lượng | 21 | 2 / 4 |
| 0/103/60 | Thanh Lam cân | 29 lượng 36 đồng | 22 | 2 / 4 |
| 0/101/37 | Thái Tú Trang | 76 đồng | 3 | 2 / 3 |
| 0/101/38 | Hồ Cơ Tú Trang | 9 lượng 76 đồng | 10 | 2 / 3 |
| 0/101/39 | Hắc Nhung Tú Trang | 21 lượng 44 đồng | 15 | 2 / 3 |
| 0/101/40 | Bích Vân Tú Trang | 23 lượng 48 đồng | 16 | 2 / 3 |
| 0/101/41 | Võ Luyện Tú Trang | 31 lượng 88 đồng | 23 | 2 / 3 |
| 0/101/42 | Hỏa Cán Tú Trang | 32 lượng 88 đồng | 24 | 2 / 3 |
| 0/101/55 | Thiển Thảo Tú Trang | 76 đồng | 3 | 2 / 4 |
| 0/101/56 | Tử Hà Tú Trang | 9 lượng 76 đồng | 10 | 2 / 4 |
| 0/101/57 | Phong Trần Tú Trang | 21 lượng 44 đồng | 15 | 2 / 4 |
| 0/101/58 | Linh Vận Tú Trang | 23 lượng 48 đồng | 16 | 2 / 4 |
| 0/101/59 | Phi Hồng Tú Trang | 31 lượng 88 đồng | 23 | 2 / 4 |
| 0/101/60 | Phong Vũ Tú Trang | 32 lượng 88 đồng | 24 | 2 / 4 |

**Cửa hàng 37** (y phục + mão + hạ y, 36 món; NPC: 150 Chủ tiệm y phục nữ; 350 Chủ tiệm y phục nữ; 500 Chủ tiệm y phục nữ)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/100/43 | Luyện Giáp Thường | 39 lượng 68 đồng | 27 | 2 / 3 |
| 0/100/44 | Hoán Hoa Thường | 41 lượng 84 đồng | 28 | 2 / 3 |
| 0/100/45 | Cẩm Anh Thường | 61 lượng 8 đồng | 35 | 2 / 3 |
| 0/100/46 | Nữ Kiệt Thường | 64 lượng 80 đồng | 36 | 2 / 3 |
| 0/100/47 | Thanh Linh Thường | 1 vàng 11 lượng 56 đồng | 44 | 2 / 3 |
| 0/100/48 | Hồng Nghê Thường | 1 vàng 19 lượng 44 đồng | 45 | 2 / 3 |
| 0/100/61 | Mật Vân Sam | 39 lượng 68 đồng | 27 | 2 / 4 |
| 0/100/62 | Võ Đấu Thường | 41 lượng 84 đồng | 28 | 2 / 4 |
| 0/100/63 | Thiên Tàm giáp y | 61 lượng 8 đồng | 35 | 2 / 4 |
| 0/100/64 | ỷ La Thường | 64 lượng 80 đồng | 36 | 2 / 4 |
| 0/100/65 | Thiên Công Đấu y | 1 vàng 11 lượng 56 đồng | 44 | 2 / 4 |
| 0/100/66 | Linh Lung Thường | 1 vàng 19 lượng 44 đồng | 45 | 2 / 4 |
| 0/103/43 | Bàn Thạch kết | 41 lượng 84 đồng | 30 | 2 / 3 |
| 0/103/44 | Khổng Tước Trâm | 44 lượng 60 đồng | 31 | 2 / 3 |
| 0/103/45 | Chu Tước Phát Kết | 67 lượng 80 đồng | 38 | 2 / 3 |
| 0/103/46 | Đằng Xà trâm | 72 lượng 44 đồng | 39 | 2 / 3 |
| 0/103/47 | Minh Điệp kết | 1 vàng 22 lượng 56 đồng | 47 | 2 / 3 |
| 0/103/48 | Kim Phụng Trâm | 1 vàng 32 lượng 8 đồng | 48 | 2 / 3 |
| 0/103/61 | Lam Điệp Thúc cân | 41 lượng 84 đồng | 30 | 2 / 4 |
| 0/103/62 | Bạch Hồng Trâm | 44 lượng 60 đồng | 31 | 2 / 4 |
| 0/103/63 | Thiên Cơ Thúc trâm | 67 lượng 80 đồng | 38 | 2 / 4 |
| 0/103/64 | Thiên La Thoa | 72 lượng 44 đồng | 39 | 2 / 4 |
| 0/103/65 | Thiên Phong Thúc trâm | 1 vàng 22 lượng 56 đồng | 47 | 2 / 4 |
| 0/103/66 | Vân Mộng Thoa | 1 vàng 32 lượng 8 đồng | 48 | 2 / 4 |
| 0/101/43 | Luyện Giáp Tú Trang | 49 lượng 40 đồng | 32 | 2 / 3 |
| 0/101/44 | Sư Man Tú Trang | 51 lượng 76 đồng | 33 | 2 / 3 |
| 0/101/45 | Cẩm Anh Tú Trang | 82 lượng 48 đồng | 40 | 2 / 3 |
| 0/101/46 | Vân Hà Tú Trang | 87 lượng 24 đồng | 41 | 2 / 3 |
| 0/101/47 | Toàn Kim Giáp Trang | 1 vàng 51 lượng 48 đồng | 49 | 2 / 3 |
| 0/101/48 | Hồng Vân Tú Trang | 1 vàng 63 lượng 80 đồng | 50 | 2 / 3 |
| 0/101/61 | Hãm Trận Tú Trang | 49 lượng 40 đồng | 32 | 2 / 4 |
| 0/101/62 | Bích Hồ Tú Trang | 51 lượng 76 đồng | 33 | 2 / 4 |
| 0/101/63 | Thiên Tàm Tú Trang | 82 lượng 48 đồng | 40 | 2 / 4 |
| 0/101/64 | Khởi La Tú Trang | 87 lượng 24 đồng | 41 | 2 / 4 |
| 0/101/65 | Võ Thần Tú Trang | 1 vàng 51 lượng 48 đồng | 49 | 2 / 4 |
| 0/101/66 | Linh Lung Tú Trang | 1 vàng 63 lượng 80 đồng | 50 | 2 / 4 |

**Cửa hàng 35** (vật phẩm + dược phẩm + công cụ, 51 món; NPC: 100 Chủ tiệm tạp hóa; 150 Chủ tiệm tạp hóa; 200 Chủ tiệm tạp hóa; 300 Chủ tiệm tạp hóa; 350 Chủ tiệm tạp hóa; 400 Chủ tiệm tạp hóa; 425 Bảo Châu Kim Cang của Thiếu Lâm, Chủ Dược điếm và 12 NPC khác dùng chung script; 500 Chủ Tạp hóa)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 2/1/2003 | Thiên Nguyên Thạch (Hạ) | 10 lượng |  |  |
| 2/1/2004 | Thiên Nguyên Thạch (Trung) | 1 vàng |  |  |
| 2/1/2005 | Thiên Nguyên Thạch (Thượng) | 100 vàng |  |  |
| 2/1/2006 | Địa Nguyên Thạch (Hạ) | 10 lượng |  |  |
| 2/1/2007 | Địa Nguyên Thạch (Trung) | 1 vàng |  |  |
| 2/1/2008 | Địa Nguyên Thạch (Thượng) | 100 vàng |  |  |
| 2/1/2009 | Nhân Nguyên Thạch (Hạ) | 10 lượng |  |  |
| 2/1/2010 | Nhân Nguyên Thạch (Trung) | 1 vàng |  |  |
| 2/1/2011 | Nhân Nguyên Thạch (Thượng) | 100 vàng |  |  |
| 2/1/509 | Khế Ước Thư | 1 vàng |  |  |
| 2/5/1 | Giám định phù cấp 1 | 10 đồng |  |  |
| 2/5/2 | Giám định phù cấp 2 | 1 lượng 80 đồng |  |  |
| 2/5/3 | Giám định phù cấp 3 | 7 lượng 20 đồng |  |  |
| 2/5/4 | Giám định phù cấp 4 | 16 lượng |  |  |
| 1/5/1 | Biện Kinh Hồi phù | 5 lượng |  |  |
| 1/5/2 | Thành Đô Hồi phù | 5 lượng |  |  |
| 1/5/4 | Tương Dương Hồi phù | 5 lượng |  |  |
| 1/5/3 | Tuyền Châu Hồi phù | 5 lượng |  |  |
| 1/5/7 | Dương Châu Hồi phù | 5 lượng |  |  |
| 1/5/6 | Hồi thành phù Đại Lý | 5 lượng |  |  |
| 1/5/5 | Phượng Tường hồi thành phù | 5 lượng |  |  |
| 0/200/11 | Cuốc chim | 5 lượng |  |  |
| 0/200/12 | Chế Bì đao | 5 lượng |  |  |
| 0/200/13 | Cuốc | 5 lượng |  |  |
| 0/200/14 | Thiết phủ | 5 lượng |  |  |
| 0/200/15 | Con thoi | 5 lượng |  |  |
| 0/200/16 | Cuốc thuốc | 5 lượng |  |  |
| 0/200/36 | Phương sĩ khí | 5 lượng |  |  |
| 2/2/59 | Hắc Kim Phấn | 1 lượng 50 đồng |  |  |
| 2/2/60 | Hắc Kim nhỏ | 9 lượng |  |  |
| 2/2/61 | Hắc Kim lớn | 30 lượng |  |  |
| 2/2/62 | Chỉ tơ | 1 lượng 50 đồng |  |  |
| 2/2/63 | Cẩm tuyến | 9 lượng |  |  |
| 2/2/64 | Sợi tơ | 30 lượng |  |  |
| 2/2/65 | Linh Phù Chỉ | 1 lượng |  |  |
| 2/2/28 | Dược Vương Thần biên | 10 lượng |  |  |
| 2/3/214 | Pháo | 1 lượng |  |  |
| 2/3/215 | Phong pháo | 5 lượng |  |  |
| 2/1/912 | Tụ linh phù chỉ | 10 lượng |  |  |
| 2/0/1092 | Xe thảo mộc | 1 vàng |  |  |
| 2/1/3390 | Thẻ giáng sinh-Hạnh phúc | 50 vàng |  |  |
| 2/1/3391 | Thẻ giáng sinh-Vui mừng | 50 vàng |  |  |
| 2/1/3392 | Thẻ giáng sinh-Vui vẻ | 50 vàng |  |  |
| 2/1/3393 | Thẻ Giáng Sinh-hăng hái | 50 vàng |  |  |
| 2/1/3394 | Thẻ giáng sinh-May mắn | 50 vàng |  |  |
| 2/1/3395 | Thẻ giáng sinh-Như ý | 50 vàng |  |  |
| 2/1/3396 | Thẻ giáng sinh-Thanh vân | 50 vàng |  |  |
| 2/1/3397 | Thẻ giáng sinh-Thần tài | 50 vàng |  |  |
| 2/1/3398 | Thẻ giáng sinh-Khỏe mạnh | 50 vàng |  |  |
| 2/1/3399 | Thẻ Giáng Sinh-Hòa gia | 50 vàng |  |  |
| 2/2/23 | Hỏa Hoán Cẩm | 70 đồng |  |  |

**Cửa hàng 39** (vật phẩm + trang sức, 23 món; NPC: 100 Chủ tiệm trang sức; 200 Chủ tiệm trang sức; 300 Chủ tiệm trang sức; 400 Chủ tiệm trang sức; 500 Chủ tiệm trang sức)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/102/1 | Huân Y Hương Nang | 16 lượng | 5 | 2 / None |
| 0/102/6 | Lục Du Ngọc Bội | 24 lượng | 10 | 1 / None |
| 0/102/11 | Lục Tùng Thạch hộ phù | 32 lượng | 5 | 1 / None |
| 0/102/16 | Phù Dung Thạch Giới Chỉ | 40 lượng | 10 | 2 / None |
| 2/1/228 | Thiệp xuân | 30 vàng |  |  |
| 2/1/229 | Thiệp xuân | 30 vàng |  |  |
| 2/1/230 | Thiệp xuân | 30 vàng |  |  |
| 2/1/231 | Thiệp xuân | 30 vàng |  |  |
| 2/1/232 | Thiệp xuân | 30 vàng |  |  |
| 2/1/233 | Thiệp xuân | 30 vàng |  |  |
| 2/1/234 | Thiệp xuân | 30 vàng |  |  |
| 2/1/235 | Thiệp xuân | 30 vàng |  |  |
| 2/1/236 | Thiệp xuân | 30 vàng |  |  |
| 2/1/237 | Thiệp xuân | 30 vàng |  |  |
| 2/1/334 | Thiệp tình nhân | 30 vàng |  |  |
| 2/1/335 | Thiệp tình nhân | 30 vàng |  |  |
| 2/1/336 | Thiệp tình nhân | 30 vàng |  |  |
| 2/1/337 | Thiệp tình nhân | 30 vàng |  |  |
| 2/1/338 | Thiệp tình nhân | 30 vàng |  |  |
| 2/1/339 | Thiệp tình nhân | 30 vàng |  |  |
| 2/1/340 | Thiệp xuân | 30 vàng |  |  |
| 2/1/341 | Thiệp xuân | 30 vàng |  |  |
| 2/1/342 | Thiệp xuân | 30 vàng |  |  |

**Cửa hàng 40** (trang sức, 4 món; NPC: 150 Chủ tiệm trang sức; 350 Chủ tiệm trang sức)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/102/2 | Hợp Hoan Hương Nang | 48 lượng | 15 | 2 / None |
| 0/102/7 | Kinh Bạch Ngọc Bội | 72 lượng | 20 | 1 / None |
| 0/102/12 | Miêu Nhãn hộ phù | 96 lượng | 15 | 1 / None |
| 0/102/17 | Tổ Mẫu Lục Giới Chỉ | 1 vàng 20 lượng | 20 | 2 / None |

**Cửa hàng 41** (dược phẩm, 2 món; NPC: 200 酒楼掌柜)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 1/1/1 | Bánh Ngô | 10 đồng |  |  |
| 1/0/1 | Băng | 10 đồng |  |  |

**Cửa hàng 12** (vũ khí, 24 món; NPC: 100 铁匠铺老板)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/0/1 | Hiệp Thiếu Hộ Uyển | 8 đồng | 1 |  |
| 0/0/2 | Trạm Ngân Hộ Uyển | 3 lượng 12 đồng | 6 |  |
| 0/0/3 | Phi Ngư thủ | 11 lượng 48 đồng | 10 |  |
| 0/0/4 | Hồng Ma thủ | 27 lượng 64 đồng | 16 |  |
| 0/2/14 | Hiệp Thiếu kiếm | 8 đồng | 1 |  |
| 0/2/15 | Tùng Văn kiếm | 2 lượng 96 đồng | 6 |  |
| 0/2/16 | Linh Xà kiếm | 10 lượng 92 đồng | 10 |  |
| 0/2/17 | Xích Sa kiếm | 26 lượng 24 đồng | 16 |  |
| 0/5/27 | Hiệp Thiếu côn | 8 đồng | 1 |  |
| 0/5/28 | Tề Mi côn | 3 lượng 8 đồng | 6 |  |
| 0/5/29 | Thủy Hỏa côn | 11 lượng 36 đồng | 10 |  |
| 0/5/30 | Tứ Bình côn | 27 lượng 36 đồng | 16 |  |
| 0/1/40 | Hiệp Thiếu ám Khí | 8 đồng | 1 |  |
| 0/1/41 | Ngũ Quang thạch | 2 lượng 92 đồng | 6 |  |
| 0/1/42 | Liễu Diệp đao | 10 lượng 80 đồng | 10 |  |
| 0/1/43 | Đoạn Trường tiêu | 25 lượng 96 đồng | 16 |  |
| 0/3/53 | Giới Đao | 11 lượng 4 đồng | 10 |  |
| 0/3/54 | Chiết Thiết đao | 26 lượng 52 đồng | 16 |  |
| 0/10/64 | Ngọc Vận cầm | 11 lượng 12 đồng | 10 |  |
| 0/10/65 | Kinh Đào cầm | 26 lượng 80 đồng | 16 |  |
| 0/9/75 | Phán Quan bút | 11 lượng 24 đồng | 10 |  |
| 0/9/76 | Chiết Xung bút | 27 lượng 8 đồng | 16 |  |
| 0/8/86 | Tích trượng | 11 lượng 60 đồng | 10 |  |
| 0/8/87 | Hoằng Pháp trượng | 27 lượng 92 đồng | 16 |  |

**Cửa hàng 54** (ngựa, 6 món; NPC: không NPC nào gọi được)

| G/D/P | Tên | Giá | Cấp yêu cầu | Giới tính / thể hình |
| --- | --- | --- | --- | --- |
| 0/105/1 | Xích Ký | 10 vàng | 10 |  |
| 0/105/2 | Hoàng Ký | 10 vàng | 10 |  |
| 0/105/5 | Hồng Tông mã | 100 vàng | 10 |  |
| 0/105/6 | Hoàng Tông mã | 100 vàng | 10 |  |
| 0/105/9 | Xích Thố | 1000 vàng | 10 |  |
| 0/105/11 | Trảo Hoàng Phi Điện | 1000 vàng | 10 |  |

### 1.7 Đối chiếu với NPC trong game

- 42 NPC trong `Jx2Maps.NPCS` nối được với cửa hàng (bảng 1.3). Cả 42 đều là tiệm ở bảy thành chính. **[C]**
- Vai (`Role`) do `Tools/Jx2Gen/gen_npcs.py` đoán theo tên đang lệch: mọi "Chủ tiệm y phục nam" mang `Role = "smith"` (vì mẫu hiển thị của họ là 中原武器店老板), còn tiệm y phục nữ và tiệm trang sức có `Role = null`. Muốn bán đúng hàng JX2 thì nên gán cửa hàng theo số cửa hàng ở bảng 1.3 thay cho đoán theo tên. **[C]**
- 24 NPC Thủ khố trong game nối được với script `物品保管人*.lua` có `OpenBox()` (mục 3). **[C]**

## 2. Ngự Các

### 2.1 Cơ chế

- Ngự Các là cửa hàng IB của client, mở bằng nút "Ngự các" cạnh hành trang (`ui/afbd6ec0`), không qua NPC. Tên Hán trong script là **御街** (`static_script/vip_feedback_system/vfs_define.lua`: "御街消费XU"); thư mục hình là `\UImage\第三版\ib系统\`. **[C]**
- Bảng hàng: `\settings\item\ib.txt` (`bcf2b2c0`), tên mục: `\settings\item\ibsort.ini` (`d920993a`). Bản server, bản `settings_c` và `shiina` giống hệt nhau. **[C]**
- Cột `ib.txt`: `Sort` (mục), `Page`, `X`, `Y` (trang; X từ 1 đến 3, Y từ 1 đến 4, tức 12 ô một trang), `Description` (tên), `Information` (giá gốc xám, giá bán vàng, dạng "100 Xu / 20 Xu"), `GiveItem1Type/Genre/Detail/Particular/Count` (món đưa, loại 6 = vật phẩm), `WantItem1Type` (loại 10 ở mọi dòng) và `WantItem1Count` (giá), `TimeLimit`, `DayLimit` (trống). **[C]**
- Tiền trả là **Xu** (金币, GoldCoin, chuỗi `LOC_A_TREASURE_DESC_GOLDCOIN = Xu`); hành trang hiện "Tiền Xu:". `WantItem1Type = 10` là loại tiền Xu **[Đ]**. Xu còn có dạng vật phẩm "Vật phẩm Xu" (2/1/30230, chồng 9.999); Đại ngân phiếu (2/1/199) và Hoàng Kim Đại Ngân Phiếu (2/1/30490) bán ở Ngự Các 100 và 1.000 xu, dùng thì ra đúng 100 và 1.000 Vật phẩm Xu, tức là dạng xu giao dịch được. **[C]**
- Ngự Các đóng cửa từ 23:30 đến 2:00 (`LOC_G_IB_CLOSE_SHOP`). Nhân vật dưới cấp 75 mua ở Ngự Các thì món mua không giao dịch, bày bán hay vứt được. Món mua ở Ngự Các không gửi qua Bưu cục Kiếm Hiệp (thư) được. **[C]**
- Tiêu xu ở Ngự Các cộng kinh nghiệm VIP (10 điểm mỗi xu) và kim khoán (1 mỗi xu); VIP cấp 1 đến 5 cần 30.000, 300.000, 3.000.000, 30.000.000, 300.000.000 kinh nghiệm (`vfs_define.lua`). Mức tiêu xu tháng trước chia 7 bậc ở `ib_consumme_level.lua`: 0, 1–4.000, 4.001–12.000, 12.001–30.000, 30.001–90.000, 90.001–180.000, trên 180.000. **[C]**
- `TimeLimit` có các giá trị 7, 14, 15, 30. Đây là số ngày tồn tại của món mua về **[Đ]**; chưa thấy chỗ engine đọc cột này, nhưng game có khái niệm "vật phẩm không vĩnh viễn" (lỗi gửi thư `Error_7`).
- Mục 0 "Đại Tống Ngân Trang" ("Nơi các hiệp khách đổi Ngân Phiếu hoặc Nguyên bảo thành Ngân Lượng!") có tên trong `ibsort.ini` nhưng không có dòng hàng nào. **[C]**

### 2.2 Các mục

| Mục | Tên (ibsort.ini) | Mô tả gốc | Số món | Hình mục |
|---|---|---|---|---|
| 1 | Lạc Viên | Chuyên bán vật phẩm cao cấp và lễ bao | 28 | 常乐轩 |
| 2 | Bảo Đường | Chuyên bán các loại Linh châu bảo dược | 20 | 宝芝堂 |
| 3 | Cửu Huyền | Chuyên bán các loại bảo bối thần kỳ, tinh xảo | 24 | 九玄居 |
| 4 | Kỳ Trân Các | Kỳ trân dị bảo trên giang hồ đều xuất phát từ đây | 15 | 奇珍阁 |
| 5 | Thông Thiên | Các vật phẩm hỗ trợ cho những sự kiện | 12 | 通天阁 |
| 6 | Quân Cơ | Tất cả các quân cụ phục vụ chiến trường | 24 | 军机房 |
| 7 | Bách Thú | Các loại bảo bối chỉ nơi này mới có (ngựa) | 11 | 百趣斋 |
| 8 | Tình Duyên | Chuyên bán các loại trang phục hôn lễ | 10 | 情缘坊 |
| 12 | Thái Hoa | Các loại trang phục danh tiếng | 15 | 彩华坊 |

Bản game (chủ dự án 23/12/2026: tách hàng thành các nhóm như source offline): bảng Ngự Các có hàng tab theo các mục trên, tên lấy ở `ibsort.ini`, thứ tự theo số mục (`Shops.NGU_CAC_TABS`, món thuộc mục nào ở `Shops.NguCacTab`); chỉ hiện mục đang có hàng. Anh Hùng Thiếp không có trong Ngự Các JX2 nên vào Thông Thiên; Ngự Các khóa có thêm mục "Nhiệm vụ" riêng của game cho vật phẩm làm từ kỹ năng sống (`docs/thiet-ke/nhiem-vu-jx2.md`).

Tổng 159 món, cộng giá bán là 225.586 xu. Món đắt nhất là Thẻ Đổi Tên (100.000 xu) và Đại Hiệp Lệnh (18.000 xu); 38 món có giá gốc cao hơn giá bán (đang giảm giá). **[C]**

### 2.3 Danh sách hàng Ngự Các (sinh tự động)

Cột "Linh thạch" là giá xu nhân 2, cột "LT khóa" là giá linh thạch nhân 10, theo quy ước đã chốt ở `docs/thiet-ke/kinh-te.md` (1 xu = 2 linh thạch, linh thạch khóa bằng 10 lần). Đây chỉ là quy đổi máy móc để tham khảo, chưa phải giá đề xuất. Tên ở cột "Tên" là tên trong `ib.txt`; tên trong bảng món khác ở 32 món (ví dụ "Đơn Ly Dị" là "Giấy Ly hôn"), xem cột `ten_trong_bang_mon` của `ngu_cac.tsv`.

**Mục 1: Lạc Viên** (Chuyên bán vật phẩm cao cấp và lễ bao)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Đại Hiệp Lệnh | 2/1/50254 | 18000 |  | 30 | 36000 | 360000 |
| 1, 1, 2 | Túi Hạt Giống | 2/1/30087 | 40 |  | 30 | 80 | 800 |
| 1, 1, 3 | Bao Tiêu Dao Ngọc | 2/1/30605 | 1000 |  | 30 | 2000 | 20000 |
| 1, 1, 4 | Túi Tiêu Dao Ngọc | 2/1/30604 | 100 |  | 30 | 200 | 2000 |
| 1, 2, 1 | Thẻ Đổi Tên | 2/1/50021 | 100000 |  | 30 | 200000 | 2000000 |
| 1, 2, 2 | Túi Phúc Lợi Nhỏ | 2/1/31381 | 29 |  | 7 | 58 | 580 |
| 1, 2, 3 | Hoàng Kim Đại Ngân Phiếu | 2/1/30490 | 1000 |  | 30 | 2000 | 20000 |
| 1, 2, 4 | Bao Thiên Kiêu Lệnh Lớn | 2/95/2087 | 1000 |  | 30 | 2000 | 20000 |
| 1, 3, 1 | Nữ Oa Bảo Hạp | 2/1/30154 | 2 |  | 30 | 4 | 40 |
| 1, 3, 2 | Túi Phúc Lợi Lớn | 2/1/31382 | 290 |  | 7 | 580 | 5800 |
| 1, 3, 3 | Đại ngân phiếu | 2/1/199 | 100 |  | 30 | 200 | 2000 |
| 1, 3, 4 | Bao Thiên Kiêu Lệnh Nhỏ | 2/95/2086 | 200 |  | 30 | 400 | 4000 |
| 2, 1, 1 | Cây Bát Nhã nhỏ | 2/0/504 | 10 |  | 30 | 20 | 200 |
| 2, 1, 2 | Cây Bát Nhã lớn | 2/0/398 | 30 |  | 30 | 60 | 600 |
| 2, 1, 3 | Ngôi Sao May Mắn | 2/1/30191 | 50 |  | 30 | 100 | 1000 |
| 2, 1, 4 | Thần Hành Bảo Điển | 0/200/40 | 400 |  | 30 | 800 | 8000 |
| 2, 2, 1 | Cửu Thiên Vô Cực Đơn | 2/1/1006 | 3000 |  | 30 | 6000 | 60000 |
| 2, 2, 2 | Chiến Thần Hoàn | 2/1/1005 | 1000 |  | 30 | 2000 | 20000 |
| 2, 2, 3 | Kỳ Lân hoàn | 2/1/1003 | 1000 |  | 30 | 2000 | 20000 |
| 2, 2, 4 | Phụng Huyết Hoàn | 2/1/1004 | 1000 |  | 30 | 2000 | 20000 |
| 2, 3, 1 | Long Huyết Hoàn | 2/1/1002 | 1000 |  | 30 | 2000 | 20000 |
| 2, 3, 2 | Lệnh Bài Cống Hiến Bang Hội | 2/1/30914 | 200 |  | 30 | 400 | 4000 |
| 2, 3, 3 | Hòa Thị Bích | 2/1/1001 | 2000 |  | 7 | 4000 | 40000 |
| 2, 3, 4 | Bàn Long Bích | 2/1/1000 | 35 |  | 7 | 70 | 700 |
| 3, 1, 1 | Bao Ngũ Sắc Chi Tinh (Nhỏ) | 2/1/30901 | 300 |  | 30 | 600 | 6000 |
| 3, 1, 2 | Bao Ngũ Sắc Chi Tinh (Lớn) | 2/1/30902 | 1500 |  | 30 | 3000 | 30000 |
| 3, 1, 3 | Bổ Kim Thạch bao nhỏ | 2/1/30440 | 200 |  | 30 | 400 | 4000 |
| 3, 1, 4 | Bổ Kim Thạch bao nhỏ lớn | 2/1/30441 | 1000 |  | 30 | 2000 | 20000 |

**Mục 2: Bảo Đường** (Chuyên bán các loại Linh châu bảo dược)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Bồng Lai Tiên Thủy | 2/1/1012 | 30 |  | 30 | 60 | 600 |
| 1, 1, 2 | Bồng Lai Tiên Lộ | 2/0/109 | 90 |  | 30 | 180 | 1800 |
| 1, 1, 3 | Bồng Lai Tiên Đơn | 2/1/1013 | 450 |  | 30 | 900 | 9000 |
| 1, 1, 4 | Đại Bạch Câu hoàn | 2/1/1007 | 16 | 24 | 30 | 32 | 320 |
| 1, 2, 1 | Cường Hiệu Tam Thanh Hoàn | 2/1/1098 | 16 | 36 | 30 | 32 | 320 |
| 1, 2, 2 | Cường Hiệu Lục Thần Hoàn | 2/1/1065 | 12 | 24 | 30 | 24 | 240 |
| 1, 2, 3 | Bạch Câu Tiên Đơn | 2/1/1008 | 32 | 40 | 30 | 64 | 640 |
| 1, 2, 4 | Tam Thanh Tiên Đơn | 2/1/1099 | 32 | 40 | 30 | 64 | 640 |
| 1, 3, 1 | Lục Thần Tiên Đơn | 2/1/1066 | 24 | 30 | 30 | 48 | 480 |
| 1, 3, 2 | Thần Nông Đơn | 2/1/343 | 30 |  | 30 | 60 | 600 |
| 1, 3, 3 | Càn Khôn Phù | 2/0/555 | 250 |  | 30 | 500 | 5000 |
| 1, 3, 4 | Vạn Năng Phù | 2/1/30470 | 1900 |  | 30 | 3800 | 38000 |
| 2, 1, 1 | Thiên Cơ Toàn | 2/1/1176 | 1200 |  | 30 | 2400 | 24000 |
| 2, 1, 2 | Tiêu Kiếp tán | 2/0/141 | 100 |  | 30 | 200 | 2000 |
| 2, 1, 3 | Bộ Nấu Bếp | 2/1/30591 | 500 |  | 30 | 1000 | 10000 |
| 2, 1, 4 | Bàn Tiệc | 2/1/30590 | 150 |  | 30 | 300 | 3000 |
| 2, 2, 1 | Bộ Đồ Ăn | 2/1/30592 | 10 |  | 30 | 20 | 200 |
| 2, 2, 2 | Minh Mạng Chi Tửu | 2/1/30587 | 10 |  | 30 | 20 | 200 |
| 2, 2, 3 | Tinh Lực Hoàn | 2/1/30555 | 100 |  | 15 | 200 | 2000 |
| 2, 2, 4 | Tiểu Tinh Lực Hoàn | 2/1/30556 | 20 |  | 15 | 40 | 400 |

**Mục 3: Cửu Huyền** (Chuyên bán các loại bảo bối thần kỳ, tinh xảo.)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Linh Thạch Bao Cấp 7 | 2/1/30305 | 888 |  | 7 | 1776 | 17760 |
| 1, 1, 2 | Bao mảnh Thiên Thạch | 2/1/1049 | 1000 |  | 7 | 2000 | 20000 |
| 1, 1, 3 | Bao Thiên Thạch | 2/1/1050 | 1000 |  | 7 | 2000 | 20000 |
| 1, 1, 4 | Thiên Thạch Linh Thạch | 2/1/1068 | 800 |  | 7 | 1600 | 16000 |
| 1, 2, 1 | Định Hồn Thiên Thạch | 2/1/1067 | 2000 |  | 30 | 4000 | 40000 |
| 1, 2, 2 | Đại Định Hồn | 2/1/1113 | 5000 |  | 30 | 10000 | 100000 |
| 1, 2, 3 | Nữ Oa Tinh Thạch | 2/1/504 | 1000 |  | 7 | 2000 | 20000 |
| 1, 2, 4 | Chân Võ Hồn Thạch | 2/114/143 | 900 |  | 30 | 1800 | 18000 |
| 1, 3, 1 | Tu Chân Yếu Quyết | 2/0/554 | 15 |  | 30 | 30 | 300 |
| 1, 3, 2 | Tiểu Nhân sâm quả | 2/0/552 | 30 |  | 7 | 60 | 600 |
| 1, 3, 3 | Đại Nhân sâm | 2/0/553 | 90 |  | 7 | 180 | 1800 |
| 1, 3, 4 | Mật Tín Trưởng Môn | 2/1/31060 | 270 |  | 30 | 540 | 5400 |
| 2, 1, 1 | Cơ quan nhân | 2/1/1011 | 50 | 120 | 7 | 100 | 1000 |
| 2, 1, 2 | Vô Ngấn Thủy | 2/1/503 | 400 |  | 7 | 800 | 8000 |
| 2, 1, 3 | Tinh luyện Băng Thạch | 2/1/533 | 60 |  | 7 | 120 | 1200 |
| 2, 1, 4 | Sổ tay sống | 2/19/1 | 400 |  | 30 | 800 | 8000 |
| 2, 2, 1 | Thế Thân phù | 2/0/556 | 888 |  | 7 | 1776 | 17760 |
| 2, 2, 2 | Cuốc Cộng Công | 0/200/23 | 20 |  | 15 | 40 | 400 |
| 2, 2, 3 | Lôi Thần đao | 0/200/24 | 20 |  | 15 | 40 | 400 |
| 2, 2, 4 | Cuốc Viêm Đế | 0/200/25 | 20 |  | 15 | 40 | 400 |
| 2, 3, 1 | Bàn Cổ phủ | 0/200/26 | 20 |  | 15 | 40 | 400 |
| 2, 3, 2 | Chức Nữ thoa | 0/200/27 | 20 |  | 15 | 40 | 400 |
| 2, 3, 3 | Cuốc Thần Nông | 0/200/28 | 20 |  | 15 | 40 | 400 |
| 2, 3, 4 | Thiên Sư Khí | 0/200/38 | 50 |  | 14 | 100 | 1000 |

**Mục 4: Kỳ Trân Các** (Kỳ trân dị bảo trên giang hồ đều xuất phát từ đây)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Ngoại Trang Âm Hồn | 2/1/30557 | 600 |  | 14 | 1200 | 12000 |
| 1, 1, 2 | Ngoại Trang Tương Kiếm Huan | 2/1/30558 | 600 |  | 14 | 1200 | 12000 |
| 1, 1, 3 | Ngoại Trang Thiếu Niên Du | 2/1/30559 | 600 |  | 14 | 1200 | 12000 |
| 1, 1, 4 | Chiến bào cúp thế giới | 2/1/505 | 200 |  | 30 | 400 | 4000 |
| 1, 2, 1 | Dịch Cân Đan | 2/1/30549 | 600 |  | 30 | 1200 | 12000 |
| 1, 2, 2 | Dung Luyện Thạch | 2/1/31063 | 200 |  | 30 | 400 | 4000 |
| 1, 2, 3 | Linh Khí Rực Rỡ | 2/1/31122 | 15000 |  | 30 | 30000 | 300000 |
| 1, 2, 4 | Phục Sinh Đơn (nguyên liệu) | 2/1/30812 | 3000 |  | 30 | 6000 | 60000 |
| 1, 3, 1 | Bồi Nguyên Đơn | 2/1/30351 | 10 |  | 30 | 20 | 200 |
| 1, 3, 2 | Tứ Linh Quy Nguyên Đơn | 2/1/30352 | 20 |  | 7 | 40 | 400 |
| 1, 3, 3 | Túi Thiên Thạch Tinh Thạch | 2/1/3356 | 1800 | 4000 | 30 | 3600 | 36000 |
| 1, 3, 4 | Bao Thiên Thạch Tinh Thạch | 2/1/1051 | 18000 |  | 30 | 36000 | 360000 |
| 2, 1, 1 | Khiêm Vũ Ngoại Trang Bao | 2/1/3384 | 200 |  | 30 | 400 | 4000 |
| 2, 1, 2 | Tẩy Tủy Linh Đơn | 2/0/137 | 2000 |  | 30 | 4000 | 40000 |
| 2, 1, 3 | Bát Bảo Tẩy Tủy Đơn | 2/0/138 | 3000 |  | 30 | 6000 | 60000 |

**Mục 5: Thông Thiên** (Các vật phẩm hỗ trợ cho những sự kiện)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Mặt nạ Sát Thủ Đường | 2/1/1087 | 100 |  | 30 | 200 | 2000 |
| 1, 1, 2 | Võ Lâm Lệnh Bài | 2/1/29000 | 160 |  | 30 | 320 | 3200 |
| 1, 1, 3 | Sư Môn Lệnh Thư | 2/1/1016 | 60 |  | 30 | 120 | 1200 |
| 1, 1, 4 | Sư Môn Lệnh Kỳ | 2/1/1017 | 25 |  | 30 | 50 | 500 |
| 1, 2, 1 | Thiệp dự tiệc Long Môn | 2/0/1037 | 400 |  | 30 | 800 | 8000 |
| 1, 2, 2 | Nông Tang Phổ | 2/1/1056 | 300 |  | 30 | 600 | 6000 |
| 1, 2, 3 | Ngự  Dụng Bạch Ngọc Thạch | 2/1/1024 | 400 |  | 30 | 800 | 8000 |
| 1, 2, 4 | Thái Dịch Đồ (hộp) | 2/0/1093 | 25 |  | 7 | 50 | 500 |
| 1, 3, 1 | Thái Dịch Đồ (rương) | 2/0/1094 | 250 |  | 7 | 500 | 5000 |
| 1, 3, 2 | Lệnh bài mở rộng rương | 2/1/50257 | 1000 |  | 7 | 2000 | 20000 |
| 1, 3, 3 | Vong Ưu Đơn | 2/1/31500 | 50 | 80 | 7 | 100 | 1000 |
| 1, 3, 4 | Khôi Lỗi Cơ Quan Nhân | 2/95/5830 | 6000 |  | 30 | 12000 | 120000 |

**Mục 6: Quân Cơ** (Tất cả các quân cụ phục vụ chiến trường.)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Quân công chương | 2/1/9999 | 10 |  | 30 | 20 | 200 |
| 1, 1, 2 | Quân Công Đại | 2/1/9998 | 40 |  | 30 | 80 | 800 |
| 1, 1, 3 | Quân Công Huy Hoàng | 2/1/9977 | 200 |  | 30 | 400 | 4000 |
| 1, 1, 4 | Cửu Chuyển Hồi Hồn Đơn (chiến trường) | 2/1/9991 | 150 |  | 7 | 300 | 3000 |
| 1, 2, 1 | Quân công bài | 2/1/9997 | 40 | 60 | 30 | 80 | 800 |
| 1, 2, 2 | Gián Điệp trang | 2/1/9995 | 30 | 40 | 7 | 60 | 600 |
| 1, 2, 3 | Đầu thành thư | 2/1/9979 | 400 |  | 7 | 800 | 8000 |
| 1, 2, 4 | Đầu thành biểu | 2/1/9978 | 800 |  | 7 | 1600 | 16000 |
| 1, 3, 1 | Phong thưởng lệnh_Tống (Tướng Quân) | 2/1/9984 | 1000 | 2000 | 7 | 2000 | 20000 |
| 1, 3, 2 | Phong thưởng lệnh_Liêu (Tướng Quân) | 2/1/9983 | 1000 | 2000 | 7 | 2000 | 20000 |
| 1, 3, 3 | Phong thưởng lệnh_Tống Nguyên Soái | 2/1/9982 | 2000 | 4000 | 7 | 4000 | 40000 |
| 1, 3, 4 | Phong thưởng lệnh_Liêu Nguyên Soái | 2/1/9981 | 2000 | 4000 | 7 | 4000 | 40000 |
| 2, 1, 1 | Phong thưởng lệnh_Tống (Tiên Phong) | 2/1/9986 | 600 | 1200 | 7 | 1200 | 12000 |
| 2, 1, 2 | Phong thưởng lệnh_Liêu (Tiên Phong) | 2/1/9985 | 600 | 1200 | 7 | 1200 | 12000 |
| 2, 1, 3 | Phong thưởng lệnh_Tống (Đô Thống) | 2/1/9988 | 200 |  | 7 | 400 | 4000 |
| 2, 1, 4 | Phong thưởng lệnh_Liêu (Đô Thống) | 2/1/9987 | 200 |  | 7 | 400 | 4000 |
| 2, 2, 1 | Tống quân trang (Nam tiêu chuẩn) | 0/109/992 | 100 |  | 30 | 200 | 2000 |
| 2, 2, 2 | Liêu quân trang (Nam tiêu chuẩn ) | 0/109/996 | 100 |  | 30 | 200 | 2000 |
| 2, 2, 3 | Tống quân trang (Kiều nữ ) | 0/109/995 | 100 |  | 30 | 200 | 2000 |
| 2, 2, 4 | Liêu quân trang (Kiều nữ ) | 0/109/999 | 100 |  | 30 | 200 | 2000 |
| 2, 3, 1 | Tống quân trang (Nam Khôi ngô) | 0/109/993 | 100 |  | 30 | 200 | 2000 |
| 2, 3, 2 | Liêu quân trang (Nam Khôi ngô) | 0/109/997 | 100 |  | 30 | 200 | 2000 |
| 2, 3, 3 | Tống quân trang (Nữ gợi cảm ) | 0/109/994 | 100 |  | 30 | 200 | 2000 |
| 2, 3, 4 | Liêu quân trang (Nữ gợi cảm ) | 0/109/998 | 100 |  | 30 | 200 | 2000 |

**Mục 7: Bách Thú** (Các loại bảo bối chỉ nơi này mới có!)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Kim Kỳ Lân | 0/105/30001 | 400 | 600 | 30 | 800 | 8000 |
| 1, 1, 2 | Hoả Kỳ Lân | 0/105/30004 | 400 | 600 | 30 | 800 | 8000 |
| 1, 1, 3 | Thuỷ Kỳ Lân | 0/105/30002 | 400 | 600 | 30 | 800 | 8000 |
| 1, 1, 4 | Ngọc Kỳ Lân | 0/105/30003 | 400 | 600 | 30 | 800 | 8000 |
| 1, 2, 1 | Bạch Mã | 0/105/34 | 200 | 250 | 30 | 400 | 4000 |
| 1, 2, 2 | Phiêu Vũ | 0/105/15 | 200 |  | 30 | 400 | 4000 |
| 1, 2, 3 | Bạch Nghĩa | 0/105/49 | 200 | 300 | 30 | 400 | 4000 |
| 1, 2, 4 | Hiệp Dực | 0/105/50 | 200 | 300 | 30 | 400 | 4000 |
| 1, 3, 1 | Bôn Tiêu | 0/105/16 | 150 | 250 | 30 | 300 | 3000 |
| 1, 3, 2 | Siêu Quang | 0/105/19 | 150 | 250 | 30 | 300 | 3000 |
| 1, 3, 3 | Đằng Vụ | 0/105/20 | 150 | 250 | 30 | 300 | 3000 |

**Mục 8: Tình Duyên** (Chuyên bán các loại trang phục hôn lễ!)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Rương trang sức (hôn lễ) | 2/1/551 | 100 |  | 7 | 200 | 2000 |
| 1, 1, 2 | Rương y phục (hôn lễ) | 2/1/552 | 100 |  | 7 | 200 | 2000 |
| 1, 1, 3 | Rương lễ phục chủ hôn nhân | 2/1/553 | 100 |  | 7 | 200 | 2000 |
| 1, 1, 4 | Lễ rương | 2/1/540 | 50 | 200 | 30 | 100 | 1000 |
| 1, 2, 1 | Hôn khánh lễ hoa bao | 2/1/557 | 30 | 50 | 7 | 60 | 600 |
| 1, 2, 2 | Pháo hoa | 2/1/554 | 30 | 50 | 7 | 60 | 600 |
| 1, 2, 3 | Bao pháo | 2/1/558 | 30 | 50 | 7 | 60 | 600 |
| 1, 2, 4 | Xuất hồn quả | 2/1/555 | 15 |  | 7 | 30 | 300 |
| 1, 3, 1 | Bao Sính Lễ Kết Hôn | 2/1/585 | 400 | 500 | 30 | 800 | 8000 |
| 1, 3, 2 | Đơn Ly Dị | 2/1/535 | 300 | 600 | 30 | 600 | 6000 |

**Mục 12: Thái Hoa** (Các loại trang phục danh tiếng.)

| Trang, X, Y | Tên | G/D/P | Giá xu | Giá gốc (xu) | Cột TimeLimit | Linh thạch | LT khóa |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, 1, 1 | Nhất Đại Đại Hiệp | 2/1/1041 | 350 | 700 | 30 | 700 | 7000 |
| 1, 1, 2 | Hoàng Kim Hồng Bao | 2/1/538 | 20 |  | 30 | 40 | 400 |
| 1, 1, 3 | Bạch  Kim Đại Hồng Bao | 2/1/30228 | 80 |  | 30 | 160 | 1600 |
| 1, 1, 4 | Tử Kim Hồng Bao | 2/1/536 | 20 |  | 30 | 40 | 400 |
| 1, 2, 1 | Bao Cửu Chuyển (100) | 2/1/50255 | 360 | 400 | 30 | 720 | 7200 |
| 1, 2, 2 | Rương Điền Thất Sa Đảm Hoàn | 2/1/30823 | 100 |  | 30 | 200 | 2000 |
| 1, 2, 3 | Rương Cửu Hoa Ngọc Lộ Hoàn | 2/1/30824 | 100 |  | 30 | 200 | 2000 |
| 1, 2, 4 | Rương Nhân Sâm Dưỡng Vinh Hoàn | 2/1/30822 | 100 |  | 30 | 200 | 2000 |
| 1, 3, 1 | Trứng ngẫu nhiên | 2/1/30218 | 20 |  | 30 | 40 | 400 |
| 1, 3, 2 | Vạn Vật Quy Nguyên Đơn (tiểu) | 2/1/495 | 20 | 100 | 30 | 40 | 400 |
| 1, 3, 3 | Hắc Ngọc Đoạn Tục Cao (tiểu) | 2/1/489 | 25 | 100 | 30 | 50 | 500 |
| 1, 3, 4 | Sinh Sinh Hóa Tán (tiểu) | 2/1/483 | 25 | 150 | 30 | 50 | 500 |
| 2, 1, 1 | Túi cửu chuyển (3) | 2/1/3380 | 12 |  | 30 | 24 | 240 |
| 2, 1, 2 | Tử quang bài | 2/0/762 | 60 |  | 30 | 120 | 1200 |
| 2, 1, 3 | Vip Phong Hiệu Phá Quân | 2/1/30815 | 1200 |  | 30 | 2400 | 24000 |

## 3. Thủ khố (rương chứa đồ)

### 3.1 NPC thủ khố

| Loại | Script | Nơi | Ghi chú |
|---|---|---|---|
| Thủ khố thành (物品保管人, 物品保管人东/西/南/北) | `<vùng>/<thành>/npc/物品保管人*.lua` | Bảy thành chính, có tới bốn người mỗi thành theo hướng; Minh Giáo, Côn Lôn, Thúy Yên, Nga My, Võ Đang, Đường Môn, Ngũ Độc | Mở rương, bật khóa rương, đặt điểm về thành (`SetPlayerRevivalPos`) **[C]** |
| Tủ đồ phái (中原储物柜) | `<vùng>/<phái>/npc/中原储物柜.lua` | Thiếu Lâm, Cái Bang, Thiên Ba Dương Phủ, Nga My, Võ Đang, Đường Môn, Ngũ Độc | Như thủ khố nhưng không đặt điểm về thành (cả bảy tệp không gọi `SetPlayerRevivalPos`) **[C]** |
| Rương chứa đồ (储物箱) | `中原二区/成都/npc/储物箱.lua` | Thành Đô | Chỉ mở rương khi đã có rương **[C]** |
| NPC nhiệm vụ, chiến trường, bang hội, hôn lễ | `newbattles/quartermaster_npc.lua`, `tong/npc_talk.lua`, `结婚/npc/婚庆保管人.lua`... | trong phụ bản, chiến trường | Gọi `OpenBox()` ngay **[C]** |

24 NPC Thủ khố đang có trong game (`jx100_08` đến `jx500_10`, tên "Thủ khố phía ...") nối được với script `物品保管人<hướng>.lua` cùng thành; hiện chúng có `Role = null`. **[C]**

### 3.2 Nhận rương

- Cần cấp 10 trở lên và đã xong nhiệm vụ tân thủ (`GetTask(1) >= 25`). **[C]**
- Thủ khố giao việc bắt Thỏ xám lấy 10 đuôi thỏ (vật phẩm 2/1/2). Nộp đủ thì biến nhiệm vụ 805 thành 2 và rương mở được ở mọi thủ khố. **[C]**
- Mỗi lần mở rương ở một thành, điểm về thành được đặt ở thành đó. **[C]**

### 3.3 Sức chứa và mở rộng

- Mỗi trang rương 35 ô (giao diện `ui/d869935d`: `HUnits=5`, `VUnits=7`). Trợ giúp trong game ghi "Rương chứa đồ tổng cộng có 70 ô trống, chia thành 2 trang", nên mặc định là **2 trang**. **[C]**
- Đếm trang bằng `GetStoreBoxPageCount()` và `SetStoreBoxPageCount(n)`. Các nguồn thêm trang **[C]**:

| Nguồn | Điều kiện | Thêm | Script |
|---|---|---|---|
| Quà đăng nhập | đã có rương, chưa nhận (biến 1479), đang có tối đa 4 trang | +1 một lần | `global/playerloginin.lua` |
| Thưởng nhiệm vụ Khấu Chuẩn (Tây Bắc) | chưa nhận (biến 1481), tối đa 4 trang | +1 một lần | `task/world/xibei/task_main.lua` |
| Chìa khóa vàng (2/0/1050) | mỗi nhân vật một lần (biến 1480), không giới hạn số trang | +1 | `item/chest_golden_key.lua` |
| Chuyển sinh | đang có dưới 4 trang | +1 mỗi lần | `online/chuyen_sinh/translife_npc.lua`, `ksgvn/libs/lib_reborn.lua` |
| Lệnh Bài Mở Rộng Rương (2/1/50257, Ngự Các 1.000 xu) | đã có ít nhất 5 trang | trang 6, 7, 8, 9, 10 tốn 1, 3, 10, 20, 50 lệnh bài | `ksgvn/item/item_expand_storage.lua` |

- Tối đa **10 trang** (`MAX_STORAGE_BOXES = 10`), tức 350 ô. **[C]**
- Hành trang để so sánh: 30 ô một trang (5 × 6, `update_c/4b7593bb`), có thêm túi mở rộng cũng 5 × 6 (`update_c/0fd2045a`). Số trang hành trang chưa tìm. **[C số ô]**

### 3.4 Tiền, khóa và phí

- Rương có nút Gửi tiền, Rút tiền, Tự động sắp xếp, Tách chồng, Khóa, Đổi mật mã. **[C]**
- Mức tiền tối đa trong rương: cấp 1 là 100 lượng, mỗi cấp thêm 50 lượng; vượt mức thì số dư rơi khỏi hành trang (theo trợ giúp). **[C]**
- Mở rương không tốn tiền: script chỉ gọi `OpenBox()`. **[C]**
- Khóa rương: lần đầu khóa phải đặt mật mã và nộp 20 lượng, đổi mật mã mỗi lần 2 lượng. Rương tự khóa khi rời mạng. Khi khóa vẫn gửi được tiền nhưng không rút tiền, không lấy đồ, không sắp xếp; rương khóa thì không giao dịch Xu được. Xin mở khóa không cần mật mã thì 7 ngày sau tự mở. **[C]**
- Không có giới hạn loại đồ cất trong script, các bảng `settings/item/*.txt` (other, quest, usable) không có cột nào về rương (chỉ có cột giao dịch, vứt bỏ), còn `item_restrictions.txt` chỉ chặn dùng món trong đại hội tỷ võ. Trợ giúp trong game (`ui/b7fde943`, mục "Giới thiệu rương chứa đồ") ghi "Nhấn chuột phải vào **vật phẩm bất kỳ** trong hành trang đặt vào rương để gửi". **[C]** Giới hạn trong tệp chạy (`KProtocolProcess::C2S_BoxOperation` của SO2GameSvrD) chưa đọc. **[Đ]**

### 3.5 Gửi vật phẩm xếp chồng và bình thuốc (game, chủ dự án 29/12/2026)

Chủ dự án yêu cầu "cái gì cũng phải gửi được". Bản trước chỉ gửi được trang bị; từ save bản 27 rương nhận mọi thứ trong hành trang.

- **Món gửi được:** mọi ô của hành trang, gồm trang bị, vật phẩm xếp chồng (mọi món hàng Ngự Các, món cũ, túi, mật tịch, Yếu Quyết, đan Tiểu Thế Giới, châu chưa giám định, món boss, Linh thạch (Khảm), phối phương) và bình thuốc. Danh sách món hàng lấy từ `Chars.BagGoods`, cũng là danh sách mà cửa sổ Hành trang vẽ, nên các cờ lưu trong `c.Mats` (như `bag_ext`) không bao giờ thành món gửi được. Không chặn món nào, vì server không chặn (mục 3.4). **[C]**
- **Giữ trạng thái khóa:** vật phẩm xếp chồng cất trong `Char.BoxMats` theo đúng khóa `c.Mats` của món (phần khóa có tiền tố `k_`, khóa cũ ở `MAT_ALIAS` như `loiLuanHoi` giữ nguyên), rút ra thì trả về đúng khóa đó. Món có cả phần tự do và phần khóa thì người chơi chọn phần trước khi gửi. **[Đ]**
- **Ô vật phẩm xếp chồng:** mỗi khóa `c.Mats` (loại món cộng trạng thái khóa) một ô, không giới hạn số trong ô, như hành trang của game. Cỡ chồng thật của JX2 nằm ở cột "Sếp chồng nhiều nhất" của `settings/item/other.txt`, `quest.txt` (1, 5, 10, 99, 999, 1.000, 2.000, 9.999 tùy món), nhưng món của game chưa nối với mã JX2 (genre/detail/particular) nên chưa tra được cỡ chồng từng món. Phần khóa và phần tự do là hai ô vì JX2 không chồng món khóa với món không khóa. **[Đ]**
- **Ô bình thuốc:** mỗi chồng tối đa `BoxRules.POT_STACK` = 999 bình (dược phẩm JX2 trong `settings/item/usable.txt` có 315 trên 342 dòng chồng 999), mỗi loại mỗi phẩm cấp chia thành các chồng 999; gửi thì xếp vào chồng đang dở trước. Bình của game là bình tự đặt nên lấy số phổ biến này. **[Đ]** Phần bình thuốc của rương gom ở `Game.BoxPots.cs`, `Char.BoxPots` và `SaveFile.FixBoxPots`, để làm lại hệ bình thuốc theo JX2 thì chỉ sửa ở đó; rương không đổi `Char.Pots` hay luật dùng thuốc.
- **Sức chứa:** trang bị, ô vật phẩm và chồng bình tính chung vào `BoxCap` (35 ô mỗi trang). Rương đầy thì không gửi trang bị hay món chưa có ô; món đã có ô trong rương vẫn chồng thêm được, bình chỉ xếp thêm vào chồng đang dở. Rút món, bình chưa có trong hành trang cần một ô trống ở hành trang (`Chars.BagFull`); món đang có thì không cần.
- **Giao diện (BoxPanel):** chạm trang bị thì gửi, rút ngay như cũ. Chạm vật phẩm xếp chồng hay bình thuốc ở hành trang hoặc ở rương thì mở lớp chọn số lượng theo cách ô cược của Đố vui (`FolkPanel`): nút chọn phần tự do, phần khóa (`UiArt.Gold`), ô nhập số lọc chữ số (`UiArt.Field`), nút −10, −1, +1, +10, rồi hàng ấn Một, Cả chồng, Gửi hay Rút số đã nhập, Thôi (`UiIcons.Tile` với ấn có sẵn `gui_tien`, `gui_het`, `rut_tien`, `rut_het`, `dong`). Lớp chọn của Lệnh Bài Mở Rộng Rương có thêm ấn Mở trang (`mo_trang`), thay cho việc chạm lệnh bài là mở trang ngay của bản trước. Ô rương vẽ như ô hành trang: tranh, số đang gửi ở góc, ổ khóa cho phần khóa.
- **Lệnh công khai** (`Game.Box.cs`, `Game.BoxPots.cs`): `BoxPutGoods(id, khóa, n)`, `BoxTakeGoods(khóa c.Mats, n)`, `BoxPutPot(loại, phẩm cấp, n)`, `BoxTakePot(...)`, đều trả số đã chuyển; `BoxUsed`, `BoxCells()` cho giao diện. Auto không dùng rương.
- **Save bản 27:** thêm `boxMats` (object khóa ra số) và `boxPots` (hai hàng số bình như `pots`). Save cũ nạp lên giữ nguyên trang bị, tiền gửi, số trang của rương; hai phần mới rỗng. Dữ liệu dị dạng thì bỏ dòng hỏng, không làm hỏng cả save.
- Không chạy sim theo yêu cầu chủ dự án 28/12 (việc giao diện, đồ).

## 4. Ô trang bị và hình trên nhân vật

### 4.1 Ô trang bị

Tên ô lấy từ giao diện Trang bị (`update_c/69000935`, khóa mục và chữ gợi ý) **[C]**. Cột "Detail" là loại món đặt vào ô; chỗ nào chỉ khớp theo tên loại (cột "Khi vứt ra ngoài" của bảng món, như "Mão", "Thượng y", "Hạ y") thì ghi **[Đ]**.

| Ô (khóa UI) | Chữ trên giao diện | Detail | Bảng món | Đổi hình trên người |
|---|---|---|---|---|
| `weapon` | Vũ khí | 0–14 | weapon.txt | có |
| `head` | Đầu khôi | 103 Mão | cap.txt | có |
| `body` | Ngoại trang (chú thích "Nội trang") | 100 Y phục (Thượng y) | cloth.txt | có |
| `foot` | Quần | 101 Hạ y | shoe.txt | có |
| `ring1`, `ring2` | Trang sức 1, 2 | 102 Trang sức | ring.txt | không (cột show_type trống) |
| `horse` | Thú cưỡi | 105 Ngựa | horse.txt | có (model ngựa) |
| `headgear`, `cloth`, `pants` | Ngoại trang, Thượng y, Ngoại trang | 108, 109, 110 **[Đ]** | cap, cloth, shoe | có, che hình của mão, áo, hạ y **[Đ]** |
| `cape` | Áo choàng | 152 | cape.txt | chưa rõ |
| `badge` | Huy hiệu | 153 | badge.txt | không |
| `shoe` | Đôi giày | 154 Giày | foot.txt | không |
| `tokens` | Lệnh bài | 155 Tín vật **[Đ]** | gang_tokens.txt | không |
| `book`, `great_book` | Mật tịch, Phó mật tịch | 107, 112 **[Đ]** | book.txt | không |
| `ornament_cap`, `ornament_cloth`, `ornament_foot` | Trang sức vai, lưng, chân | 119, 120, 121 **[Đ thứ tự]** | ornament.txt | chưa rõ |
| `obj_24`–`obj_28` | Văn sức quán, Hoa văn y, Hoa văn trang, Văn sức giới chỉ 1, 2 | 116, 113, 114, 115, 117 **[Đ]** | armory.txt | không |
| `btnLeftPearl` | Thương Hải Châu (mở bảng riêng) | 122 | left_pearl.txt | không |

Uẩn Linh (148–150, `cixiu.txt`) không có ô; chúng là vật khảm vào mão, áo, hạ y. **[Đ]**

Bên engine, `\settings\item\abrade_rate.ini` (`d25a0893`) dùng bộ tên ô cũ: Weapon, Head, Body, Belt, Foot, Cuff, Amulet, Ring1, Ring2, Pendant, Horse. Chỉ Weapon, Head, Body, Belt, Foot, Horse có trọng số mòn khác 0 (Attack: 100, 500, 200, 200, 300, 0; Defend: 100, 500, 100, 100, 200, 160; Move: Foot 1280, Horse 200). Belt, Cuff, Amulet, Pendant không có món nào ứng với chúng trong giao diện mới. **[C số, Đ nghĩa]**

### 4.2 `show_type` → model

Cột 21 của bảng món (`装备在身上的时候，使用的显示类型名字`) là tên kiểu hiển thị. Engine tra tên đó trong bảng bộ phận của **dáng người đang chơi** để lấy lưới (`.mesh`) và vật liệu (`.mtl`); texture đọc từ `*MAP_DIFFUSE` trong tệp `.mtl` (như `tools/catalog.py` đang làm). **[C]**

`\settings\npcres\人物类型.txt` (`64d8690e`) có bốn dòng nhân vật chính, mỗi dòng trỏ tới bốn bảng bộ phận và thư mục hoạt cảnh **[C]**:

| Dáng (thể hình) | Thư mục hoạt cảnh | Đầu (头部) | Thân (躯体) | Hạ thân (下身) | Ngựa (坐骑) |
|---|---|---|---|---|---|
| 标准男 nam tiêu chuẩn (1) | `\MA_STD` | `1d1db70e` | `d834242a` | `631d88f2` | `8f4c8471` |
| 魁梧男 nam khôi ngô (2) | `\MA_SUP` | `b7f2ddea` | `f2a954a5` | `95f22a43` | `a6333dd2` |
| 性感女 nữ gợi cảm (3) | `\FM_SEX` | `58bd838e` | `17541afe` | `bebd939c` | `caec90f1` |
| 娇小女 kiều nữ (4) | `\FM_EFF` | `a9543527` | `e4024582` | `8f5409c0` | `db9b054f` |

Đường dẫn gốc là `\settings\npcres\<dáng>主角<bộ phận>.txt`, ví dụ `\settings\npcres\标准男主角躯体.txt`; bản rời có tên thật ở `extract/server/settings/npcres/`. Mỗi bảng có ba cột `装备显示类型 | 模型 | 贴图` (tên kiểu, lưới, vật liệu), lưới nằm trong `\image\player\`. Ví dụ áo "Hắc Tạo bố y" (0/100/2) có `show_type = 标准男躯干002`, dòng đó trong bảng thân nam tiêu chuẩn là `m2_bd_mod001.mesh` + `m2_bd_mod001b.mtl`. **[C]**

- Món theo dáng: mỗi dòng áo, mão, hạ y chỉ dành cho một thể hình (cột 16), nên tên kiểu luôn mang tiền tố của dáng đó. `\settings\item\surface.txt` (`8bc7a697`) cho một số bộ đồ dùng chung một G/D/P cho cả bốn dáng: mỗi dòng có icon và tên kiểu riêng cho từng dáng, thêm cột kiểu vũ khí. **[C]**
- Ô trống: dùng dòng `...000` của từng bảng (ví dụ `标准男躯干000`). **[Đ]**
- Vũ khí: `\settings\npcres\武器图形类型表.txt` (`7595bfee`): `Weapon | lưới tay trái | vật liệu | động tác | lưới tay phải | vật liệu | động tác`, ví dụ `双刀5a` → `\image\item\weapon\wea_bla2_010左.mesh` và `...右.mesh`. Động tác của nhân vật theo kiểu vũ khí nằm ở `无坐骑行为关联表.txt` (`efdc788b`, đi bộ) và `有坐骑行为关联表.txt` (`822a062f`, trên ngựa). **[C]**
- Ngựa: `show_type` như `马04` tra trong bảng 坐骑 của dáng người (`RD_HORSE_001.mesh` + `RD_HORSE_001d.mtl`), hoạt cảnh `\RD_HORSE`; `特殊坐骑动作路径表.txt` (`0f0d83de`) ghi đường dẫn hoạt cảnh riêng, ẩn NPC, ẩn vũ khí, độ cao, cưỡi đôi. **[C]**
- Độ phủ: gộp mọi bản sao (`shiina`, `update`, `update_c`, `settings_c`, `settings`) thì tên kiểu tìm thấy ở 1.078/1.078 kiểu áo, 984/985 kiểu mão, 913/913 kiểu hạ y, 222/222 kiểu ngựa, 278/287 kiểu vũ khí (thiếu chín kiểu `长剑10a`–`10i`). Bản `update_c` của các bảng đầu, thân, hạ thân, vũ khí có nhiều dòng hơn bản `shiina` (ví dụ bảng thân nam tiêu chuẩn 295 so với 291 dòng, bảng vũ khí 665 so với 601), còn bảng ngựa thì ngược lại; chỉ đọc một bản thì thiếu khoảng 180 kiểu, phần lớn là đồ sự kiện mới. **[C]**
- `catalog/player_parts.tsv` (2.429 bộ phận đủ lưới và texture của bốn dáng, do `tools/catalog.py` sinh) chỉ đọc bản đứng đầu thứ tự gói (`shiina`), nên thiếu các dòng mới của `update_c`. `Assets/Game/Editor/Jx2/Jx2HeroImport.cs` của LacKiem đang đọc tệp này. **[C]**

### 4.3 Icon món

- Cột 18 là icon nhỏ (tên tận cùng `a1.spr`, 36 × 36, ô hành trang), cột 19 là icon lớn (`a0.spr`, 120 × 120, khung xem món). **[C]**
- Tệp icon nằm trong gói `image` và `update_c` đã bung ở `~/personal/jx2-assets/raw/`. `common.find()` không quét hai thư mục này, nên tìm bằng `jxpak.Packs().find(đường dẫn)` trong `tools/map/jxpak.py`. **[C]**
- Bung được: `python3 -I ~/personal/jx2-assets/tools/map/spr.py <tệp .spr> <thư mục ra> 0` ra PNG RGBA (đã thử `\image\item\cloth\man1_arm_002a0.spr`, `\image\item\weapon\wea_ddao_009a0.spr`). **[C]**
- Độ phủ (đường dẫn icon khác nhau tìm được / tổng): vũ khí 644/644, áo 1.492/1.650, mão 1.358/1.502, hạ y 1.462/1.478, trang sức 304/304, ngựa 378/390, áo choàng, huy hiệu, giày 58/58 mỗi loại, trang sức vai lưng chân 532/536, dược phẩm 264/284, vật phẩm khác 3.266/3.288. **[C]**

## 5. Thú cưỡi

Bảng ngựa đã có ở `items/horse.json` (414 dòng). Nơi bán và giá **[C]**:

| Nguồn | Ngựa và giá | Tiền | Ghi chú |
|---|---|---|---|
| Cửa hàng 54, Bán ngựa Biện Kinh (`汴京马贩`, jx200_52) | Xích Ký, Hoàng Ký 10 vàng; Hồng Tông mã, Hoàng Tông mã 100 vàng; Xích Thố, Trảo Hoàng Phi Điện 1.000 vàng | ngân lượng | Hàm `Buy` không được gọi; NPC chỉ khuyên đến Ngự Các |
| Cửa hàng 51, Dương Bài Phong (Thiên Ba Dương Phủ, 219) | Chiến mã sơ cấp_Dương Môn 10 lượng; Chiến mã cao cấp_Dương Môn 10 vàng; Tướng quân chiến mã 500 vàng | ngân lượng | Ngựa Dương Môn (môn phái yêu cầu 6), cấp yêu cầu 10 |
| Cửa hàng 11 (không NPC nào gọi) | Xích Ký 4 lượng, Hoàng Ký 20 lượng, Hắc Ký 60 lượng, Bạch Ký 1 vàng, Hồng Tông mã 2 vàng, Hoàng Tông mã 4 vàng, Hắc Tông mã 20 vàng, Bạch Tông mã 40 vàng, Xích Thố 80 vàng, Chiến mã sơ cấp_Dương Môn 200 vàng | ngân lượng | Dãy giá đầy đủ nhất cho ngựa thường **[Đ: bảng giá cũ]** |
| Cửa hàng 32 (không NPC nào gọi) | Xích Ký 4 lượng | ngân lượng | |
| Ngự Các, mục 7 Bách Thú | Kim, Hỏa, Thủy, Ngọc Kỳ Lân 400 xu (gốc 600); Bạch Mã 200 (gốc 250); Phiêu Vũ 200; Bạch Nghĩa, Hiệp Dực 200 (gốc 300); Bôn Tiêu, Siêu Quang, Đằng Vụ 150 (gốc 250) | xu | Nguồn ngựa duy nhất còn mở trong bản này |

- `player_setting.ini` có mục `[Horse]`: `WorldHorseCount=100`, `NormalSpeed=22`, `Count=1`, `1_Item=0,105,1` (Xích Ký), `1_SpeedPercent=50`. **[C số, Đ nghĩa: tốc chạy gốc và phần trăm tốc thêm của ngựa mẫu]**
- Cho ngựa ăn: `GetFeedHorsePrice()` và `FeedHorse()` trả bằng tiền đồng, chỉ có ở nhánh `Feed` của Bán ngựa Biện Kinh, nhánh này cũng không được gọi. **[C]**
- Trong LacKiem, `Tools/Jx2Gen/gen_horses.py` đã sinh `Mounts.cs` từ `horse.json`, còn giá ở thương nhân và tốc chạy theo bậc là số đề xuất ở `MountRules.cs`. Các giá ở bảng trên có thể dùng làm mốc khi chốt giá. **[C]**

## 6. Cách tìm trong source

### 6.1 Bẫy mã chữ

Chữ Việt trong bảng và script là TCVN3 một byte, chữ Hán là GBK. Tìm bằng UTF-8 sẽ không ra; phải tìm theo byte rồi giải mã bằng `common.smart()`. Thư mục script có tên chữ Hán: dùng `os.walk` trên bytes và mở đường dẫn mã hóa GBK.

| Cần tìm | Byte | Ghi chú |
|---|---|---|
| Ngự Các | `b"Ng\xf9 C\xb8c"` | TCVN3, có trong chuỗi giao diện và mô tả hoạt động |
| Rương chứa đồ | `b"R\xad\xacng ch\xf8a \xae\xe5"` | TCVN3 |
| Thủ khố | `b"Th\xf1 kh\xe8"` | TCVN3 |
| Tiền lẻ | `b"Ti\xd2n l\xce"` | TCVN3 |
| 御街 (tên Hán của Ngự Các) | `d3f9bdd6` | GBK, chỉ có trong chú thích script |
| 奇珍阁 | `c6e6d5e4b8f3` | GBK, tên hình mục 4 |
| 物品保管人 / 储物箱 | `ceefc6b7b1a3b9dcc8cb` / `b4a2ceefcfe4` | GBK, tên tệp script thủ khố |
| 碎银 (tiền lẻ) | `cbe9d2f8` | GBK |
| `Sale(`, `OpenBox(`, `GetStoreBoxPageCount`, `SetStoreBoxPageCount`, `EnableBoxLock`, `CreateNpc`, `SetNpcScript`, `GetGoldCoin` | ASCII | tên hàm engine trong script |

### 6.2 Tệp nào chứa gì

Bảng server ở `~/personal/jx2offline_tuan/extract/server/pak_settings_s/<mã băm>.*` và bản rời có tên thật ở `extract/server/settings/`. Bản client ở `~/personal/jx2-assets/raw/{settings,settings_c,shiina,update_c,ui,image}/<mã băm>.*`. Mã băm tính bằng `common.h(đường dẫn)`.

| Đường dẫn engine | Mã băm | Nội dung |
|---|---|---|
| `\settings\buysell.txt` | `71f71778` | 170 cửa hàng, số dòng là số cửa hàng |
| `\settings\goods.txt` | `52ef96d7` | 4.490 dòng hàng, số dòng là số hàng |
| `\settings\item\coin.txt` | `2dd8d6e7` | vật phẩm tiền của cửa hàng: 2/1/198 Tiền lẻ |
| `\settings\item\ib.txt` | `bcf2b2c0` | 159 món Ngự Các |
| `\settings\item\ibsort.ini` | `d920993a` | tên và mô tả mục Ngự Các |
| `\settings\player\player_setting.ini` | `a001a05c` | `QianZhuangDaYang`, `[Horse]` |
| `\settings\item\abrade_rate.ini` | `d25a0893` | tên ô engine và trọng số mòn |
| `\settings\npcres\人物类型.txt` | `64d8690e` | dáng nhân vật → bảng bộ phận |
| `\settings\npcres\<dáng>主角<bộ phận>.txt` | xem 4.2 | tên kiểu → lưới, vật liệu |
| `\settings\npcres\武器图形类型表.txt` | `7595bfee` | kiểu vũ khí → lưới tay trái, tay phải |
| `\settings\item\surface.txt` | `8bc7a697` | đồ dùng chung bốn dáng: icon và kiểu theo dáng |
| `\maps\map_list.ini` | `27e6088c` | id map → thư mục `vùng\map` (đọc bằng `jxpak`) |
| `ui/d869935d` | | giao diện rương chứa đồ (5 × 7, nút tiền, khóa) |
| `ui/8bffef9a` | | giao diện cửa hàng NPC (5 × 7, mua, bán, sửa, định giá, thuế) |
| `\ui\第三版\ib_信息分页.ini` | `7049267f` | giao diện Ngự Các (VIP, lần mua, lỗi mua) |
| `ui/e5a4fab7` | | hình các mục Ngự Các (`shop_icon_1..12`) |
| `ui/afbd6ec0` | | nút "Ngự các", nút khóa rương cạnh hành trang |
| `update_c/69000935` | | giao diện trang bị (tên ô) |
| `ui/b7fde943` | | trợ giúp: rương chứa đồ, giám định, sửa trang bị |
| `update_c/f02991fb` | | chuỗi `LOC_*` (khóa rương, Ngự Các đóng cửa, Xu) |

Script liên quan (`extract/server/script/`):

| Script | Việc |
|---|---|
| `<vùng>/<thành>/npc/*店老板.lua` | NPC tiệm thành gọi `Sale(n)` |
| `<vùng>/<thành>/npc/物品保管人*.lua`, `中原储物柜.lua` | thủ khố: nhận rương, `OpenBox()`, `EnableBoxLock(1)` |
| `global/autoexec.lua`, `global/autoexec.1.100.lua` | `CreateNpc` + `SetNpcScript` của NPC thêm khi server khởi động |
| `faction/faction_head.lua`, `faction/npc/buy_sell_main.lua` | bảng `TFACTION_INFO` (số cửa hàng theo phái) |
| `task/faction/faction_head.lua` | bảng `TB_FACTION_SALE`, hàm `sale_main` |
| `ksgvn/item/item_expand_storage.lua`, `item/chest_golden_key.lua`, `global/playerloginin.lua` | mở rộng trang rương |
| `中原一区/汴京/npc/钱庄老板.lua` | Chủ tiền trang: đổi xu ra ngày chơi (200 xu 7 ngày, 600 xu 28 ngày) |
| `item/item_billing/dayinpiao.lua` | ngân phiếu → Vật phẩm Xu |

## 7. Chưa rõ

1. Giá NPC mua lại đồ của người chơi, phí giám định và phí sửa: tính trong tệp chạy, không có trong bảng.
2. Cột "Danh vọng sư môn" của `goods.txt`: là ngưỡng cống hiến cần có hay số cống hiến bị trừ khi mua.
3. Cột "Chọn" của `goods.txt` (5 dòng có số) và tham số thứ hai của `Sale(n, 100, 1)`.
4. Cột `TimeLimit` của `ib.txt` có phải số ngày tồn tại của món hay không, và `WantItem1Type = 10` có đúng là Xu.
5. Mức tiền tối đa trong rương lấy theo trợ giúp; chưa thấy hằng số trong bảng.
6. Số trang hành trang và cách mở thêm hành trang.
7. Thứ tự ô của trang sức vai, lưng, chân (119–121) và văn sức (113–117), và ô `cape`, `ornament_*` có đổi hình trên người hay không.
8. Chỗ đặt NPC thành phía server (tệp NPC của map) không có trong bản bung; liên kết NPC với script ở mục 1 dựa vào đường dẫn script, `CreateNpc` và bảng tìm đường của client.
9. Tên Việt của vài NPC phái chưa có trong dữ liệu (祖闻达, 叶子馨, 唐天海, 鄢茹); tên Hán Việt ghi ở mục 1.3 là suy đoán.
10. Mười kiểu `show_type` (chín kiểu kiếm `长剑10a`–`10i` và `娇小女头部036`) không có trong bảng bộ phận nào đã bung.
11. Cỡ chồng từng vật phẩm xếp chồng trong rương (mục 3.5): cần bảng nối id món của game với mã JX2 (genre/detail/particular) để đọc cột "Sếp chồng nhiều nhất"; khi có thì đổi luật mỗi khóa một ô sang chia chồng như bình thuốc. Món JX2 nào tệp chạy chặn cất rương (`C2S_BoxOperation`) cũng chưa đọc.
