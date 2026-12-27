# Lưới đi lại của map JX2

Tài liệu ghi lỗi lưới lệch tranh mà chủ dự án báo ngày 26/12/2026, nguyên nhân gốc, cách sửa trong bộ dựng `Tools/Jx2Gen/jx2world.py` và công cụ soát `Tools/Jx2Gen/soat_luoi.py`.

## Triệu chứng

Chủ dự án báo "rất nhiều map đều lệch lưới, quái toàn đi đâu đâu ấy". Ảnh chụp trên điện thoại ở Mộ Tuyết sơn trang (`jx326`, quanh ô 216, 196) cho thấy người chơi, đồng đội và quái đứng lẫn trong rừng cây, sát mép phải nơi tranh nền đã hết. Bãi quái 216.5, 196.5 của map đó nằm đúng chỗ ấy.

## Công cụ soát

`python3 -I Tools/Jx2Gen/soat_luoi.py [all|nhóm|id…]` đọc lưới game đang dùng (`Jx2Grids.cs`, điểm vào, cổng, bãi, boss, NPC trong `Jx2Maps.cs`), hoặc `--nguon geo` để đọc `Jx2Data/work/geo`. Với mỗi map, công cụ đo tỉ lệ ô đi được rơi vào chỗ không có tranh nền, tỉ lệ ô đi được mà tranh toàn map tại tâm ô gần như đen, và độ lệch giữa điểm gốc của vật thể (đường sắp xếp của cây, nhà, tường) với ô chặn JX2 thô khi thử dịch từng vài điểm ảnh. Nó cũng liệt kê điểm vào, cổng, bãi, boss, NPC nằm trên ô chặn hay ô không có tranh. Kết quả ghi vào `~/personal/lackiem-scratch-backup/map-grid/` gồm bảng xếp hạng `xep-hang-<tag>.tsv`, số liệu `soat-<tag>.json` và ảnh chồng thu nhỏ ở `anh-<tag>/`. Trên ảnh, ô chặn bị làm tối, ô đi được để sáng, ô đi được mà không có tranh tô đỏ, chấm hồng là bãi quái, chấm vàng là NPC, chấm trắng là điểm vào, chấm xanh lơ là cổng.

## Nguyên nhân

Phép chiếu không sai. Ô chặn thô của region (16 × 32 ô, mỗi ô 32 × 32 đơn vị thế giới, tức 32 × 16 điểm ảnh, chỉ số `x * 32 + y`) trùng khít nền nhà, giếng, gốc tre trên tranh. Gốc rect, quy đổi `px = x`, `py = y / 2` và cách runtime đặt tranh (`Jx2MapView.At`) khớp `Iso.W` của ô sim. Ở mọi map thành và dã ngoại, phép dò độ dịch cho đỉnh quanh độ dịch không. Các hang có đỉnh lệch lên khoảng 100 điểm ảnh, nhưng đó là vì đường sắp xếp của vách hang nằm ở chân mặt vách còn ô chặn nằm ở mép trên, không phải tranh lệch.

Lỗi nằm ở cách chọn vùng đi được. Dữ liệu vật cản trong `region_c.dat` chỉ vẽ đường viền, tức một dải ô chặn mảnh dọc rìa hang, mép vực, bờ biển, tường thành. Phía bên kia đường viền không có ô chặn nào, dù đó là lòng hố đen, biển lava, rừng ngoài tường, hay vùng đen ngoài ảnh mà client lót `RegionTileDefault.spr`. Có region còn không có phần vật cản (430 trên 780 region của Biện Kinh, gồm 333 region đen và 97 region có tranh). Engine JX2 không cần lấp vì người chơi bắt đầu ở trong và không vượt được đường viền. Bộ dựng thì lấy mảng ô trống liền lớn nhất (`largest`), nên ở nhiều map mảng đó chính là vùng ngoài. Ở Băng Tâm động_1 và Đại lao, cả lòng hang bị chặn còn vùng đen thì đi được, 19 trên 24 bãi của Băng Tâm động_1 nằm trong vùng đen. Ở Quỷ Môn Hồi Lang, biển lava đi được. Ở Tuyền Châu, Mộ Tuyết sơn trang, Biện Kinh, vùng trong nối với vùng đen qua khe viền. Bước link đặt tâm bãi ở chỗ có vòng bán kính 4 ô trống hết, nên bãi dồn ra vùng đen và rừng ngoài tường, đúng như ảnh chụp.

Trước khi sửa, 571.193 trên 5.559.688 ô đi được (10,27%) rơi vào chỗ không có tranh, và 165 trên 229 map có trên 1%.

## Cách sửa

Sửa ở bước geo (`geo_one`), cho mọi map:

1. Ô JX2 không có tranh nền thì coi là chặn (`art_void`). Hàm này đọc nền ghép sẵn của bước art (ô nền, vật dán, vật thể nhóm 0) và coi ô là trống khi dưới 8% điểm ảnh sáng hơn 12. Vì vậy bước geo giờ cần gói art đã có. Map không có tranh nền (966 Ngân hà) giữ lưới cũ.
2. Chỉ giữ ô JX2 trống tới được theo bốn hướng từ các điểm neo của game gốc (`clip_reach`). Điểm neo gồm điểm vào của server, ô trap, NPC theo bảng server, NPC của bảng tìm đường, điểm nhiệm vụ sát thủ, điểm server của các map `SERVER_GRID`, và chỗ server đưa người chơi tới hay đặt NPC viết thẳng bằng số trong script server (`NewWorld(map, x, y)`, `CreateNpc("…", "…", map, x, y)`, gộp cả các id dùng chung địa hình; lưu đệm ở `Jx2Data/work/srvpts.json`). Mảng tới được nhỏ hơn 400 ô JX2 chỉ giữ khi chứa điểm vào, trap hay điểm server, vì điểm NPC theo bảng làm tròn tới 8 × 16 ô và có điểm script rơi đúng mép viền. Ô chặn nửa ô (hình tam giác ở bậc thang của đường chéo) vẫn chặn khi lấy mẫu ô game nhưng cho loang qua, vì engine chỉ chặn nửa tam giác (Long Môn trấn chỉ nối với trap sang Quang Minh đỉnh qua ô nửa). Map không có điểm neo nào (phần lớn chiến trường, bí cảnh đợt 3) chỉ bỏ vùng không có tranh.
3. Nối lại các mảng ô game mà ô JX2 nối được (`join_parts`). Lối hẹp một hai ô JX2 bị khép khi lấy mẫu ô game (ngưỡng 2 trong 5 điểm), trước đây các khu sau lối hẹp nối với phần chính qua vùng đen. Bộ dựng tìm đường ngắn nhất trên ô JX2 từ mảng lớn nhất tới mỗi mảng từ 30 ô (mảng có điểm vào, trap, điểm server thì nối dù nhỏ) rồi mở các ô game của đường đó. Lưới JX2 xoay 45 độ so với ô game nên hai ô JX2 kề nhau có thể rơi vào hai ô game chéo nhau, bộ dựng mở thêm một ô vuông góc ở giữa để tìm đường bốn hướng của game đi qua được.
4. Ải 8, 9 Tàng Kiếm (908 Tử Trúc Lâm, 909 Kiếm Chủng, chưa mở trong game) vào `SERVER_GRID`, vì lối trong rừng trúc và các hố quanh lôi đài là mảng tách rời nối bằng trap.
5. Tường thành (27/12/2026, `WALL_MAPS`: Biện Kinh, Thành Đô, Tương Dương, rồi thêm Phong Đô, Kiếm Môn quan, Nhạn Môn quan, chiến trường Nhạn Môn quan 807, Tuyền Châu Công thành chiến 886, Hổ Duyệt Hiệp 6008, Hoàng Cung Giáo Trường 6068). Tường dựng bằng sprite `墙(fz)/墙N`, `烽火N` (lầu canh) và `皇宫城墙`, nhưng dưới chân không có ô chặn nào, kể cả ở region có phần vật cản, nên trước đây thân tường, hào, bãi cỏ ngoài thành nối liền với bên trong. Đường sắp xếp của các sprite đó chạy liền dọc chân tường ngoài, có ngấn vào thân tường, và hở đúng chỗ cổng (`墙(fz)/门N` không thuộc mẫu). `wall_line` vẽ đường đó thành dải ba ô chặn JX2 để vùng loang không qua được, rồi `wall_cells` chặn mọi ô game mà đường đi qua (nối bốn hướng, làm sau `join_parts`), vì dải ba ô có lúc nằm giữa hai hàng ô game và mỗi hàng chỉ dính một điểm mẫu. Bên ngoài chỉ còn tới qua cổng, cầu. Các thành chính khác không dùng loại tường này: Tuyền Châu, Dương Châu đã có ô chặn dọc tường, tường `墙体` của Phụng Tường không nằm trên ô đi được vì vùng ngoài đã bị cắt, Đại Lý không có tường. Ở Phong Đô, Kiếm Môn quan, Nhạn Môn quan phần lớn tường đã có ô chặn hoặc nằm ngoài vùng đi được nên lưới gần như không đổi; 886 bớt 1.580 ô, 807 bớt 71 ô. Map có tường giữ mảng chứa nhiều điểm vào, trap nhất (`anchored`) thay vì mảng lớn nhất: sân điện 6068 khép kín bốn phía, không có cổng, ba trap ở trong sân, có tường rồi thì bãi cỏ ngoài tường rộng hơn sân nên `largest` bỏ mất sân. 6068 giờ chỉ còn sân giữa và lối vào (2.388 ô, trước 8.432 ô gồm cả bãi cỏ ngoài), các sân phụ sau lan can không nối với sân giữa trên ô JX2 nên bị bỏ; 6008 bớt 23 ô. Cổng đông Biện Kinh là cổng thật (sprite `墙(fz)/门2`, `门2切` và cầu `护城桥`), để mở.

Sửa ở bước link (`jx2link.py`):

- Tâm bãi chọn ở chỗ thoáng, nhìn thấy mặt đất. `occ_grid` tính độ che của từng ô game, tức phần trăm hình thoi bị sprite vật thể (cây, nhà, tường) phủ, lưu đệm ở `Jx2Data/work/occ/`. `camp_spots` lấy ngưỡng độ che trung bình trong vòng 2 ô nhỏ nhất trong `OCC_STEPS` (12, 25, 40, 60) còn đủ ba lần số bãi cần. Chủ dự án chốt quái không đứng lẫn trong rừng, tán cây.
- Ngưỡng bỏ map nhỏ hạ từ 400 xuống `FREE_MIN` 150 ô. Ngưỡng cũ tính cả vùng đen, nên mật thất của phái (Mộc nhân hạng 209 ô, U Nan Quật 194 ô) và mái Tử Cấm (Thiên ngoại phi tiên 168 ô) sẽ bị bỏ dù đúng cỡ phòng. Tập map trong game không đổi.

Sửa ở auto (`Bot.Roam`): đang đi ngang tới đích ở chỗ khác (bị đánh mà vẫn đi tiếp) thì không rẽ sang hang boss không phải đích. Lỗi này có từ trước, lộ ra khi bãi đổi chỗ: tới hang vẫn đang đi ngang nên bot không đánh, đứng chịu đòn mãi (sim đứng 21 phút ở hang Thỏ đen giữa bãi Heo rừng của Tây Tuyền Châu, Ngũ Độc đứng hơn 8 giờ ở hang Hoàng Hổ Vương).

Sửa thêm ở auto: đã thận trọng tối đa (`Caution` từ 6) mà vẫn chết hai lần trong 30 phút ở cùng map thì `FarmMap` bỏ map đó 2 giờ (`farmBan`). Luật chỉ chạy khi đã có chuỗi chết. Sim lần đầu cho thấy Võ Đang hết tiền mua thuốc rồi cứ quay lại Thanh Khê động, chết ngay khi thần hành tới vì bãi cung thủ Thiên Âm Tiễn Thủ cách điểm vào 14 ô (161 lần).

Test: `Jx2MapTests.LuoiDiemVaoVaCong` đòi mỗi map trên 150 ô thay vì 500. `QuaiMapJx2Tests.BaiTheoCapMauServer` xét tỉ lệ bãi lấy cấp mẫu server (trên 85%) thay vì con số 3.000, vì tổng bãi giảm theo diện tích đi được.

## Kết quả

Số đo của công cụ soát trên lưới game trước và sau khi sửa:

| | Trước | Sau |
| --- | --- | --- |
| Ô đi được (229 map) | 5.559.688 | 4.238.219 |
| Ô đi được không có tranh | 571.193 (10,27%) | 1.980 (0,05%, chỉ 966 Ngân hà) |
| Map có trên 1% ô không tranh | 165 | 1 |
| Điểm (vào, cổng, bãi, boss, NPC) trên ô chặn hay không tranh | 426 | 1 (điểm vào của 966) |
| Bãi quái | 3.513 | 2.969 |
| Bãi có độ che trung bình trên 40% | 204 (5,8%) | 0 |
| Bãi trong vùng không tranh | 410 (11,7%) | 0 |

Một số map tiêu biểu (ô đi được, phần trăm không tranh):

| Map | Trước | Sau |
| --- | --- | --- |
| 326 Mộ Tuyết sơn trang | 23.525, 11,9% | 20.631, 0% |
| 100 Tuyền Châu | 34.417, 25,5% | 16.630, 0% |
| 200 Biện Kinh | 76.896, 50,1% | 33.235, 0% |
| 315 Băng Tâm động_1 | 14.744, 86,8% | 10.790, 0% |
| 328 Quỷ Môn Hồi Lang | 53.018, 4,9% (biển lava đi được) | 24.511, 0% |
| 701 Đại lao | 8.031, 99,4% | 1.559, 0% |
| 509 Côn Lôn | 13.742, 44,6% | 4.285, 0% |
| 502 Hoa Sơn | 12.548, 35,4% | 3.477, 0% |

Điểm dời khi sinh lại: 348 NPC thì 19 dời chỗ, phần lớn là NPC dựng thêm theo vai (Trò chơi dân gian đặt ở chỗ thoáng gần giữa thành, xa phu đặt cạnh điểm vào). Cổng dời nhiều nhất 4 ô. Ba map có điểm vào của server mà điểm vào dời trên 2 ô đều gần điểm server hơn trước (Thanh Khê động từ 12,4 ô còn 4,5 ô, Băng Tâm động_1 từ 8,3 ô còn 1,4 ô, Long Nhãn động-1 từ 6,2 ô còn 2,2 ô); các map khác lấy điểm vào theo chỗ tới của cổng hay giữa vùng đi được nên dời theo hình lưới. Đông Trấn mộ Tướng quân của chuỗi Hỏa Phụng nay đứng đúng tọa độ server (226.5, 111.5); lưới cũ chặn chỗ đó nên trước đây bị kéo xa 15 ô.

Sim 64 giờ (`dotnet run -c Release --project Tools/Sim -- 64`, mười phái, giờ auto) trên cùng gốc trước và sau:

| Phái | Cấp 20 | Cấp 30 | Cấp 40 | Cấp 50 | Chết | Nghỉ lâu nhất |
| --- | --- | --- | --- | --- | --- | --- |
| Thiếu Lâm | 4,59 → 4,41 | 42,41 → 31,61 | chưa | chưa | 0 → 0 | 481 → 258 giây |
| Võ Đang | 5,02 → 5,01 | 29,63 → 28,39 | chưa | chưa | 9 → 32 | 474 → 909 giây |
| Nga Mi | 5,09 → 4,72 | 39,95 → 35,42 | chưa | chưa | 0 → 0 | 444 → 251 giây |
| Đường Môn | 5,13 → 4,94 | 31,40 → 28,68 | 63,20 → chưa (cấp 39) | chưa | 5 → 15 | 334 → 195 giây |
| Ngũ Độc | 4,15 → 3,97 | 16,08 → 16,21 | 35,56 → 36,01 | 62,55 → 60,70 | 2 → 5 | 303 → 195 giây |
| Cái Bang | 4,29 → 4,10 | 16,35 → 16,34 | 41,64 → 59,17 | chưa | 4 → 4 | 282 → 285 giây |
| Dương Gia | 4,50 → 4,43 | 17,12 → 17,86 | 44,31 → 45,17 | chưa | 0 → 2 | 198 → 195 giây |
| Côn Lôn | 4,46 → 4,30 | 16,62 → 16,36 | 40,03 → 38,38 | chưa | 0 → 3 | 198 → 209 giây |
| Minh Giáo | 4,38 → 4,16 | 14,51 → 16,82 | 36,27 → 40,41 | chưa | 1 → 0 | 218 → 195 giây |
| Thúy Yên | 4,36 → 4,17 | 12,92 → 13,74 | 29,11 → 31,32 | 54,40 → 48,66 (cấp 60 lúc 60,37) | 35 → 7 | 201 → 195 giây |

Kẹt và hỏng đồ đều 0 ở mọi phái. Võ Đang chết 6 lần khi truy nã ở Kiếm Các Thục đạo (47–50 giờ), mỗi lần mất khoảng một phần tư tiền, hết tiền mua thuốc thì 26 lần sau rải ở nhiều map; bản trước không gặp chuỗi này. Sim nhạy với bố cục bãi: hai luật đặt bãi đã thử rồi bỏ (cách điểm vào từ CAMP_R + 12, ưu tiên chỗ rộng trong vòng 9 ô) dời bãi khắp thế giới và lộ ra chuỗi chết khác (Võ Đang 126 lần ở Mộ Tuyết sơn trang, Côn Lôn 328 lần).

NPC thành có vai là hằng số C# của tính năng khác khai ở `NPC_ROLE_CS` trong `jx2link.py` (Trác Thiên Hành ở Tương Dương: `ChanVoData.ROLE`, Chân Võ Mật Tịch), để chạy link không làm mất. Đừng sửa tay `Jx2Maps.cs`.

## Dựng lại

Tranh map (`Jx2Data/maps`) và dữ liệu trung gian (`Jx2Data/work`) không lên git; bản web đọc tranh từ `StreamingAssets/jxm` do `BuildWeb.CopyJxMaps` chép sau khi build. Lần sửa này không đổi tranh. Thứ tự dựng giờ là art trước geo:

```bash
python3 -I Tools/Jx2Gen/jx2world.py art all -j 3       # chỉ khi chưa có Jx2Data/maps
python3 -I Tools/Jx2Gen/jx2world.py geo all --force
python3 -I Tools/Jx2Gen/gen_hoaphung.py && python3 -I Tools/Jx2Gen/gen_npcs.py && python3 -I Tools/Jx2Gen/gen_hoaphung.py
python3 -I Tools/Jx2Gen/jx2world.py link --batch 3
for g in gen_yenvan gen_vkt gen_taiyi gen_dhc gen_liangshan gen_worldboss; do python3 -I Tools/Jx2Gen/$g.py; done
python3 -I Tools/Jx2Gen/soat_luoi.py all --tag sau      # soát lại
```

## Còn hở

- Dữ liệu region phía server có thể nằm trong ổ máy ảo `~/vm/jx2-server.qcow2`.
- Rừng ngoài tường của Mộ Tuyết sơn trang, Thiên Âm Thánh Địa đi được theo dữ liệu JX2 (gốc cây có ô chặn, giữa các gốc thì không). Quái không còn đặt bãi ở đó, nhưng auto và quái đuổi theo vẫn có thể đi qua.
- Pháo đài bên dưới cao nguyên Quang Minh đỉnh đã nối với cao nguyên qua cổng dưới từ khi có luật ô nửa ô và nối chéo (`join_parts`), có bãi quái bên trong; bản đầu của tài liệu ghi nhầm là bị chặn.
- 42 map không có điểm neo (chiến trường, bí cảnh đợt 3) chỉ bỏ vùng không có tranh, vùng ngoài đường viền có tranh của chúng vẫn đi được.
