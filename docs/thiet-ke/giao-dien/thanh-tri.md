# Thiết kế thành trì: Lạc Hà Trấn mới

Đọc [README.md](README.md) trước. Lore ở [../the-gioi.md](../the-gioi.md) mục 5.2 đến 5.4. Chủ dự án chốt hướng và cỡ ngày 16/12/2026.

**Trạng thái:** đã chốt bố cục v2 (đô thị cao tầng, không nước, gần như không cây), cỡ 72 × 72 ô và 3 tranh concept. Bản web đã nhúng tranh 2,5D đợt 1 và 2 vào lõi 2,5D (mục 8); bản Unity chưa có. Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026.

## 1. Quyết định đã chốt

| Ngày | Quyết định |
|---|---|
| 16/12/2026 | Giữ tên "Lạc Hà Trấn", không đổi lore. Cỡ 72 × 72 ô (hiện tại 36 × 36) |
| 16/12/2026 | **Bản v2 thay bản bến sông:** Lạc Hà Trấn là đô thị linh thạch cao tầng kiểu thành phố lớn Việt Nam hiện đại (tháp chọc trời kiểu Landmark 81 TP.HCM, Keangnam Hà Nội), xen nhà ống nhiều tầng, đình, cây đa. Lý do: chủ dự án lo FPS |
| 16/12/2026 | **Bỏ hẳn nước** (không sông, hồ, ao, bến). **Bỏ khoảng 95% cây:** chỉ còn cây đa ở Sân Đình và vài chậu cảnh, cây trên ban công |
| 16/12/2026 | NPC dùng thường xuyên (thuốc, rèn, tạp hóa, chính tuyến, truy nã, bái sư) đặt trong vòng khoảng 14 ô quanh điểm tới; NPC ít dùng (trùng sinh) được đặt xa hơn |
| 16/12/2026 | Phong cách là **Cyber Tiên Hiệp** như toàn game (README.md): kiến trúc Việt (đình, nhà ống) đứng giữa cao ốc kính, lớp công nghệ linh thạch phát sáng phủ lên mọi thứ (viền neon, bảng hiệu ảnh ảo, mạch rune trên đá lát, tinh thể linh thạch, tàu linh xa trên cao) |
| 16/12/2026 | Sứ giả Tịch Phong ở khách sạn Hà Phong Lâu (tạm chốt, khớp lore "ở lại trấn lâu hơn thường lệ"; chủ dự án có thể đổi sang Võ Đường) |

## 2. Hiện trạng trong code bản web

Đường dẫn dưới là của bản web cũ; sang Unity thì `mapgen`, `NPCS` nằm trong `LacKiem.Core` (`Assets/Game/Core/Sim/MapGen.cs`, `Assets/Game/Core/Data/World.cs`), phần hình vẽ trấn ở `Runtime/World25`.

- `genTown` trong `src/sim/mapgen.ts` sinh tay trấn 36 × 36: 9 nhà vuông quanh giếng ở (18,5; 18,5), 4 cột đèn, đe rèn, 2 sạp, bảng cáo thị, viền liễu, phong, trúc. Điểm tới (18,5; 21,5).
- NPC ở `NPCS` trong `src/data/world.ts`, tọa độ theo lưới 36 × 36.
- Người chơi và auto vào trấn bằng Thần hành, xuất hiện ở điểm tới rồi đi bộ tới NPC. Trấn to thêm thì auto đi bộ lâu hơn, giờ lên cấp trong sim lệch.
- 3D: nhà dựng ở `house()` trong `src/gfx/flora.ts`, xoay mặt về tâm (18,5; 18,5) cố định; địa hình trấn ở `terrain.ts` (`town`). 2D: `src/render/*` và minimap `ground.ts`. Cả hai renderer này không port sang Unity.

## 3. Bố cục

Sơ đồ: `thanh-tri/so-do.webp` trong thư mục mẫu (`Art/_Example/`). Tọa độ dưới đây theo ô trên lưới 72 × 72, gốc ở góc trên trái, trục y hướng xuống (nam). Agent code được xê dịch khoảng 2 ô cho hợp lưới và đường đi, miễn giữ đúng quan hệ các khu và khoảng cách tới điểm tới. **Nhà cao nhất đặt ở phía bắc** (xa máy quay isometric), nam thấp dần, để cao ốc không che người chơi.

| Khu | Vùng (x, y) | Hình ảnh | Ai, cái gì ở đây |
|---|---|---|---|
| Tường thành neon | viền ngoài cùng, dày 2–3 ô | Tường đá có dải neon, cao ốc mờ phía sau làm phông | Chặn |
| Cổng | Bắc (36, 3), Tây (3, 31), Đông (69, 31) | Cổng tam quan có biển ảnh ảo | Trang trí; đi map khác vẫn bằng Thần hành |
| Trục đường | dọc x 35–37, ngang y 30–32 | Đường nhựa sẫm, vạch rune sáng, cột đèn tinh thể | Đi lại |
| Sân Đình | tròn tâm (36, 31), bán kính 7 | Sân đá có trận pháp rune, cây đa cổ thụ quấn dây sáng, trụ linh thạch có vòng ảnh ảo (thay giếng) | **Điểm tới (36,5; 35,5)** |
| Lạc Hà Linh Tháp | x 30–42, y 6–18 | Tháp chọc trời khoảng 70 tầng, đỉnh tinh thể; mốc nhìn thấy từ mọi nơi | Chặn; cảnh |
| Đình Lạc Hà | x 32–40, y 20–24 | Đình mái cong, viền vàng kim, đứng dưới chân Linh Tháp | Trưởng trấn Lâm Bá ở (36, 26) |
| Phố Hàng (dãy trên) | x 6–33, y 23–29 | Nhà ống 4 đến 6 tầng, ban công, máy lạnh, biển neon dọc, mái hiên cửa hàng | Hàng Rèn: Thợ rèn Thiết Ngưu (24, 30); Hàng Thuốc: Dược sư Tố Vân (29, 30) |
| Phố Hàng (dãy dưới) | x 6–33, y 33–39 | Như trên, có tửu lâu | Tạp Hóa Lạc Hà: Thương nhân Chu Phúc (28, 32,5); chỗ trống cho Linh Phường |
| Khách sạn Hà Phong Lâu | x 40–51, y 24–29 | Khách sạn kính 10 đến 15 tầng, ban công cong viền neon hồng | Sứ giả Tịch Phong (42, 29,5) |
| Nha Môn | x 42–56, y 15–23 | Cao ốc hành chính, cổng tam quan ở góc tây nam nhìn về Sân Đình | Bổ đầu Hàn Thiết và bảng cáo thị ảnh ảo ở cổng (43, 24,5) |
| Cao ốc | x 58–67, y 6–13 và y 15–21 | Tháp kính 30 đến 50 tầng, bảng quảng cáo rồng, sen ảnh ảo | Chặn; phông |
| Chợ Đêm | x 40–57, y 33–44 | Sạp, xe đẩy dưới chân cao ốc, mái bạt neon | Sau này: Thiên Khố ở một góc khuất |
| Võ Đường | x 59–67, y 33–44 | Sân tập trên nóc tòa thấp, giá binh khí, cọc gỗ | Sau này: nhiệm vụ phái (N3) |
| Quảng trường Ảnh Ảo | x 6–28, y 41–53 | Sân đá rộng, sân khấu ảnh ảo, ghế đá (thay Hồ Sen) | Cảnh; sau này sự kiện |
| Huyền Cơ Quán | x 7–24, y 7–19 | Đạo quán trên sân thượng một tòa thấp, trận pháp ngọc bay | Đạo nhân Huyền Cơ (20, 19,5) |
| Chung cư | x 26–38 và x 59–67, y 46–56 | Chung cư 12 đến 20 tầng, ban công treo đèn | Chặn; lấp chỗ trống |
| Ga Linh Xa | x 25–50, y 57–64 | Nhà ga mái đình, sân ga (thay Bến sông) | Cảnh; sau này có thể làm điểm Thần hành |
| Tuyến linh xa trên cao | dọc y ≈ 66, chạy ngang trấn | Cầu cạn, tàu chạy qua | Chỉ để nhìn, không chặn đường |

Khoảng cách đường chim bay từ điểm tới: Chu Phúc 9, Sứ giả 8, Trưởng trấn 10, Dược sư 9, Bổ đầu 13, Thợ rèn 13, Huyền Cơ 23. Đường đi thật có thể dài hơn; auto cần đi được tới mọi NPC.

**Cây:** cả trấn chỉ có một cây lớn (đa ở Sân Đình). Còn lại là chậu cảnh, cây trên ban công, dạng nhỏ, gộp instanced. Không có cỏ, liễu, tre, ruộng.

## 4. Tranh concept

`thanh-tri/` trong thư mục mẫu:
- `toan-canh.webp`, `pho-hang.webp`, `san-dinh.webp`: concept chuẩn v2 (toàn cảnh, một đoạn Phố Hàng, Sân Đình).
- `*-kien-truc.webp`: bản phố cổ bến sông đầu tiên, chỉ để tham khảo hình khối đình, mái ngói. Phần nước, cây trong đó **không dùng**.

Tranh vẽ bằng Figma AI để chốt nhìn chung (tỉ lệ, màu, chất liệu, độ đậm của lớp cyber). Không phải bố cục chính xác; bố cục theo mục 3. Trong tranh còn vài bồn cây nhỏ, coi là chậu cảnh.

**Hai lớp màu:**
- Lớp nền đô thị Việt: tường vàng đất (#d9a441 đến #e8c46a), mái ngói nâu đỏ (#a8452f), bê tông xám ấm, kính xanh sẫm (#1e3550 đến #2c4a6e), đá lát xám, sắt ban công đen.
- Lớp Cyber Tiên Hiệp: xanh lơ linh thạch (#5fd6ff), hồng tím (#ff5fd2), tím (#b07bff), vàng kim (#ffc94d). Dùng cho dải neon dọc cạnh cao ốc, viền mái đình, mép ban công, bảng hiệu dọc ảnh ảo, mạch rune trên đường và sân, tinh thể linh thạch trên cột đèn, rễ đa quấn dây sáng, trụ linh thạch Sân Đình, đỉnh Linh Tháp, tàu linh xa.

**Ánh sáng:** concept vẽ lúc chạng vạng cho thấy rõ neon. Game hiện để ban ngày sáng vì bản chạng vạng cũ làm màn điện thoại tối (CLAUDE.md, mục Ánh sáng 3D). Lớp neon phải đọc được cả ban ngày: dùng vật liệu tự phát sáng (emissive) màu đậm, không phụ thuộc bóng tối. Có thêm chu kỳ ngày đêm cho trấn hay không là điểm chưa chốt (mục 7).

## 5. Hình 3D cần dựng (bằng code)

| Hình | Ghi chú |
|---|---|
| Bộ khối cao ốc | Hộp kính ghép mô-đun (đế, thân lặp tầng, đỉnh), cửa sổ vẽ vào kết cấu, không dựng hình từng ô; 3 đến 4 kiểu đỉnh. Ít đỉnh, nhiều cái dùng chung lưới |
| Lạc Hà Linh Tháp | Một cái, thân thon nhiều tầng, đỉnh tinh thể phát sáng |
| Nhà ống 4 đến 6 tầng | Thân hẹp sâu, ban công, máy lạnh, mái ngói hoặc sân thượng; 3 đến 4 biến thể màu |
| Khách sạn, chung cư, Nha Môn | Biến thể của bộ khối cao ốc, có ban công cong |
| Đình, cổng tam quan | Mái cong, đầu đao, viền neon vàng kim |
| Cây đa | Cây lớn duy nhất. Thân to, rễ phụ, tán rộng; cao khoảng 3 lần nhân vật (giữ quy tắc tỉ lệ cây ở CLAUDE.md) |
| Chậu cảnh, cây ban công | Nhỏ, instanced |
| Sạp, xe đẩy, mái bạt | Chợ Đêm |
| Nhà ga, cầu cạn, tàu linh xa | Tàu chạy theo đồng hồ khung vẽ, chỉ là hình |
| Tường thành, cổng | Dải neon trên đỉnh tường |
| Lớp cyber | Dải neon (dải mỏng emissive, gộp chung một lưới mỗi tòa); bảng hiệu dọc ảnh ảo (tấm phẳng emissive, chữ vẽ canvas, dùng chung atlas); mạch rune trên đường (vẽ vào kết cấu nền, không thêm hình); tinh thể linh thạch trên cột đèn (instanced); trụ linh thạch Sân Đình, đỉnh Linh Tháp (trong suốt, cộng sáng, mỗi loại một cái) |

Bảng trên viết cho bản 3D; bản Unity vẽ trấn bằng tranh 2,5D (mục 8): dải neon là lớp `-sang` của tranh, bảng hiệu chữ Việt là lớp chữ đặt lên tranh, cột đèn, chậu cảnh là sprite thường.

**Hiệu năng (yêu cầu của chủ dự án):** không có nước, gần như không cây, nên phần tốn nhất là cao ốc và neon. Cao ốc là hộp ít đỉnh, cửa sổ nằm trong kết cấu; neon gộp lưới theo tòa; không dùng đèn điểm (bẫy FPS ở CLAUDE.md), ánh đèn xuống đất là vệt sáng. Cao ốc che người chơi thì làm mờ hoặc cắt phần trên (fade theo khoảng cách tới đường nhìn từ máy quay tới người chơi). Phần trên các tháp cao không đổ bóng động; gộp vào bóng lưu sẵn (`shadowcache.ts`). Đoạn này viết cho bản 3D; với Unity, yêu cầu tương ứng là các điều hiệu năng ở mục Đồ họa 2,5D của `claude.unity.md` (không Point Light 2D, không vẽ dải nhà cao bằng cả tranh, lớp `-sang` cộng trong cùng lượt vẽ, nhà che người chơi thì mờ).

## 6. Việc cho agent code

1. `GenTown` dựng lại theo mục 3, cỡ 72 × 72 (`size` của `lacha` trong `World.cs`). Viết bố cục bằng dữ liệu (danh sách khu, công trình, ô chặn) thay vì gọi tay từng nhà, để sau này sửa trấn không phải sửa logic.
2. Dời tọa độ `NPCS` theo mục 3; điểm tới (36,5; 35,5). Hướng nhà đọc từ dữ liệu công trình, không xoay về tâm cố định (18,5; 18,5) nữa.
3. Dựng các hình ở mục 5 và mục 8 bằng tranh 2,5D trong `Runtime/World25`, kể cả lớp cyber và làm mờ nhà che người chơi. Đo FPS trấn bằng Profiler trên bản build, ở các mức đồ họa; trấn không được chậm hơn map ngoài nặng nhất. Báo lại nếu tụt rõ. Bản web đo bằng `scripts/bench.mjs` so với rừng trúc S4, số đó không dùng được cho Unity.
4. Minimap vẽ được trấn mới (khối đơn giản cũng được). Bản 2D `?2d` của bản web không port.
5. Save: không đổi cấu trúc `Char`. Nhân vật lưu lúc đứng trong trấn cũ thì khi nạp đặt về điểm tới mới.
6. Chạy `dotnet run -c Release --project Tools/Sim -- 64`, so mốc và cập nhật bảng mốc trong `claude.unity.md` nếu lệch do đi bộ trong trấn. Báo lại nếu lệch quá 0,5 giờ ở mốc cấp 60.

## 7. Chưa chốt

1. Sứ giả Tịch Phong ở Hà Phong Lâu (tạm chốt) hay Võ Đường.
2. Ga Linh Xa làm điểm Thần hành (đi tàu sang map khác) hay chỉ là cảnh.
3. Vai trò của Chợ Đêm và Quảng trường Ảnh Ảo khi làm ba cửa hàng, sự kiện.
4. NPC phụ tuyến (N2) đặt ở khu nào.
5. Chu kỳ ngày đêm cho trấn (đêm thì neon nổi bật hơn), hay giữ ban ngày cố định như hiện nay.
6. **Tranh 2,5D còn thiếu, đang dùng tranh tạm vẽ bằng code** (ghi bởi agent code khi nhúng đợt 1 và 2, 16/12/2026): tường vành đai (đoạn thẳng, góc, đoạn nối cổng), cầu cạn linh xa (đoạn mặt cầu, trụ), tàu linh xa (một toa), đồ lặt vặt (cột đèn tinh thể, chậu cảnh, ghế đá, sạp chợ, xe đẩy, sân khấu Quảng trường, bảng cáo thị), phông trời. Chưa có khuôn. Bản web sinh khuôn bằng `scripts/khuon-25d.ts`; chủ dự án chốt 18/12/2026 chuyển logic sinh khuôn sang Python, xuất ảnh khuôn nền PNG cộng một file JSON tọa độ vật cản và điểm neo để Unity nhập vào Scene Isometric (`do-hoa-2-5d.md`).
7. **Ghi chú về bảng tranh ở mục 8** (agent code): ong8, nam1, nam3 không cùng khuôn với tranh ong5 (rộng 3, 8, 14 ô so với 4). Chủ dự án duyệt cách xử lý tạm: ong8 là tranh ong5 co mặt nam xuống 3 ô (kéo lại tranh, không vẽ thêm), nam1 và nam3 ghép từ ong5, ong8 thành dãy nhà liền. Muốn mỗi dãy một bóng riêng thì cần tranh mới theo khuôn nam1, nam3.
8. **Biển của dãy dưới Phố Hàng:** Tạp Hóa Lạc Hà và Tửu Lâu quay lưng về máy quay, biển dọc trong tranh ong5, ong7 bị nhà bên che, nên code đặt biển chữ lên mặt nam ngang tầng trệt. Biểu tượng nhà ống không có chữ (sen, đèn lồng, rượu) giữ hình có sẵn trong tranh, nên ong6 (dữ liệu là sen) hiện đèn lồng của tranh ong5.

## 8. Tranh 2,5D (đợt 1 và 2, 16/12/2026)

Trấn chuyển sang vẽ 2,5D (tranh isometric 2:1 ghép trên nền ô). Yêu cầu kỹ thuật, khuôn từng tòa và bộ prompt nằm ở `docs/thiet-ke/do-hoa-2-5d.md` mục 4, 5 và `assets/khuon-25d/` của repo web cũ. Tranh đã làm ở `assets/example/tran-25d/` của repo web cũ (bản Unity nhập vào `Assets/Game/Art/Town25/`), cỡ đúng khuôn (1 ô = hình thoi 128 × 64, 1 đơn vị cao = 88 điểm ảnh), nền trong suốt, góc dưới vùng chiếm nằm đúng điểm neo `(w × 64 + 32, cao − 32)`.

**Cách làm (để vẽ tiếp đúng kiểu):**
1. Vẽ bằng Figma AI (Flare) theo khối Phong cách chung của bộ prompt, nhưng nền là một màu xanh `#00ff00` thay vì trong suốt, biển hiệu không chữ.
2. `cong-cu/khop-tung-mat.py`: xóa nền xanh, thu tranh về đúng chiều cao khuôn, rồi kéo riêng mặt nam (trái) và mặt đông (phải) cho đủ số ô, giữ dốc 2:1, đặt góc dưới vào điểm neo. Cần bước này vì AI luôn vẽ chân tòa gần vuông, ghi tỉ lệ trong prompt cũng không theo. Cây, trụ (không có mặt phẳng) dùng `cong-cu/khop-khuon.py` (chỉ thu theo bề ngang).
3. Lớp `-sang` tách bằng code: giữ điểm ảnh màu neon lam, tím, hồng (bão hòa và sáng) và vàng kim rất sáng; loại mái ngói, cột đỏ, đèn lồng.
4. Chữ trên biển hiệu (HÀNG RÈN, HÀNG THUỐC, TẠP HÓA LẠC HÀ, TỬU LÂU, NHA MÔN, HÀ PHONG LÂU, CHỢ ĐÊM, VÕ ĐƯỜNG, GA LINH XA, HUYỀN CƠ QUÁN) do code ghép lên biển trống, vì AI viết sai dấu tiếng Việt. Màu viền neon của biển nhà ống cũng đổi bằng code để một tranh dùng cho nhiều nhà.

**Đã có:**

| Tệp (`toa/`) | Dùng cho | Ghi chú |
|---|---|---|
| `ong3` | nhà ống mặt tiền nam 4 tầng (ong3) | biển rồng tím |
| `ong1` | 5 tầng (ong1, ong4, hangren) | biển sen hồng; hangren đổi biển, ghép chữ |
| `ong2` | 6 tầng (ong2, hangthuoc) | sân thượng bồn nước |
| `ong5` | dãy dưới, mặt sau 4 tầng (ong5, ong6, taphoa, ong8, nam1, nam3) | phơi đồ ở mặt đông thay vì mặt nam, chấp nhận |
| `ong7` | dãy dưới, mặt sau 5 tầng (ong7, tuulau) | như trên |
| `nam2` | nhà thấp phía nam 3 tầng | |
| `haphong` | Hà Phong Lâu | biển trống, ghép chữ |
| `dinh` | Đình Lạc Hà | khớp khuôn tốt nhất |
| `caooc1` | cao ốc kính (thử) | bảng rồng ảnh ảo ở mặt đông |
| `cay-da`, `tru-linh-thach` | Sân Đình | tán đa vượt khuôn; vòng ảnh ảo của trụ chưa tách riêng |
| `nhamon` | Nha Môn (đợt 2, vẽ lại) | cổng tam quan ép phẳng giữa mặt nam; biển trống, ghép chữ |
| `linhthap` | Lạc Hà Linh Tháp | kính vàng 5 nấc, chóp linh thạch lam |
| `ga` | Ga Linh Xa | lối đi xuyên giữa mặt dài; mặt tiền thật ở bắc (khuất), chấp nhận vẽ lối ở mặt nam |
| `cong-tam-quan` | cổng bắc; cổng tây, đông lật gương | |
| `caooc2` | cao ốc caooc2 | sen ảnh ảo mặt đông |
| `caooc3` | cao ốc caooc3 | rồng ảnh ảo quấn góc |
| `caooc4` | cao ốc caooc4 | vòng trực thăng vàng |
| `dong1` | cao ốc dong1 | tranh caooc2 khớp lại vào khuôn 4 × 4; đổi màu neon bằng code nếu muốn lam |
| `dong2` | cao ốc dong2 | cá chép ảnh ảo |
| `chodem` | Chợ Đêm | bục chợ đèn lồng; biển dọc trống, ghép chữ |
| `chungcu1` | chung cư chungcu1 và chungcu2 | chungcu2 cùng khuôn 8 × 10: dùng chung tranh, đổi viền neon sang hồng bằng code |
| `huyenco` | Huyền Cơ Quán | miếu và trận tím trên mái; biển dọc trống |
| `voduong` | Võ Đường | sân tập trên mái; biển trống |

Nền (`nen/`): ô lặp `da-granite-1..3`, `nhua-duong-1..3`, `san-da-1..3` (128 × 64, liền mối, dựng bằng `cong-cu/nen.py`); tấm trang trí `san-dinh` (14 × 14, 1792 × 896) và `quang-truong` (20 × 13), mỗi tấm kèm `-sang` (trận rune vàng, khung hồng tím), dựng bằng `cong-cu/decal.py`. `goc/` là tranh gốc chưa xử lý, để chạy lại công cụ.

Đợt 2 đã đủ tranh cho mọi khuôn trong `assets/khuon-25d/` của repo web cũ. Ảnh soi cả đợt: `soi-dot2.webp`. Mặt kéo giãn trong khoảng 0,6 đến 1,6 lần, chi tiết ô kính có thể hơi dẹt hoặc dài ở vài tòa.

**Còn thiếu (chưa có khuôn, chờ credit Figma):** tường vành đai, cầu cạn, tàu linh xa, đồ lặt vặt (cột đèn, chậu cảnh, ghế đá, sạp), phông trời. Agent code cần sinh khuôn trước nếu muốn vẽ.

