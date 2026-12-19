# Thiết kế hiệu ứng chiêu: Võ Đang Đạo Gia

Đọc [README.md](README.md) trước. Môn phái và số liệu chiêu ở [../mon-phai/vo-dang.md](../mon-phai/vo-dang.md); Director, cue, ngân sách hiệu ứng ở [../trinh-dien-chien-dau.md](../trinh-dien-chien-dau.md). Hai ô chuột và bảng chọn nhanh ở [chieu-thuc.md](chieu-thuc.md) mục 4.

**Trạng thái:** chủ dự án duyệt hệ thống và lời tả vòng 1 ngày 18/12/2026 theo các phương án đề xuất. Tục Gia làm sau khi Đạo Gia được duyệt hình trong game. File này chỉ nói phần hình: không đổi số liệu, tên chiêu hay logic sim.

## 1. Phạm vi và tài nguyên

- 20 chiêu Đạo Gia (`dg_*` trong `Assets/Game/Core/Data/Skills.cs`): 15 chủ động có đủ bốn pha, 5 bị động chỉ có hình nhỏ lúc kích hoạt.
- Storyboard ba khung cho 12 chiêu: `mau/vo-dang/storyboard/<id>.png`. Vẽ bằng code trên lưới isometric 2:1 đúng tỉ lệ (người cao 1,7 ô, bán kính và tầm lấy từ sim), thước "1 ô" ở góc mỗi khung; đo thẳng trên ảnh được. Khung nền cỏ ban ngày để soi độ đọc. Quái vẽ màu nâu đỏ chỉ để phân biệt.
- Texture: 12 tệp PNG ở `Assets/Game/Art/Fx/Resources/Fx/VoDang/` (mục 2.6; agent code chuyển vào Resources ngày 18/12/2026 để nạp lúc chạy, thông số nhập ở `Assets/Game/Editor/FxImport.cs`), bản xem nhanh `mau/vo-dang/texture-xem.png`.
- Script dựng: `mau/vo-dang/cong-cu/` (`tex.py` texture, `sb.py` + `scenes.py` storyboard, `hud-mockup.py` mockup ô chuột). Chạy bằng Python 3 có Pillow, numpy.
- Mockup ô chuột, bảng chọn nhanh, cảm ứng: `mau/vo-dang/hud-o-chuot.png`.

## 2. Hệ thống chung

### 2.1. Màu theo hệ: thân đặc, viền tối, quầng cộng sáng

Mỗi hệ ba màu. Thân hiệu ứng (kiếm, vòng, tường) trộn thường với màu thân. Viền tối mảnh 1 đến 2 điểm ảnh bao ngoài thân để đọc được trên cỏ sáng. Chỉ quầng và tia lửa mới cộng sáng, dùng màu quầng. Màu thân trùng trường Color trong Skills.cs nên agent code không cần bảng màu mới; chỉ thêm màu viền và hạt.

| Hệ | Thân (= Color) | Viền tối | Quầng | Hạt riêng |
|---|---|---|---|---|
| Kim | #e8eef5 trắng bạc | #46505e | #fff3c4 vàng nhạt | tia sắc thẳng, chấm vàng |
| Mộc | #7fe08a lục | #1e5a2a | #d4ffb8 | lá nhỏ, đom đóm |
| Thủy | #6cc4ff lam | #173f6e | #dff4ff | tinh thể băng, giọt |
| Hỏa | #ff8a4a đỏ cam | #6e1f0c | #ffd480 | than hồng, khói xám nhạt |
| Thổ | #e0b85a vàng đất | #563a12 | #fff0c0 | đá vụn, bụi |
| Vô | #a9dbe8 lam nhạt | #2a4a58 | #ffffff | chấm sáng tròn, mảnh bùa |

> Lưu ý: Vô và Thủy gần màu nhau, nên tách bằng độ sáng (Vô nhạt hơn hẳn) và bằng hạt: Vô luôn đi kèm mảnh bùa linh quang, Thủy luôn có tinh thể băng. Token web --kim là vàng kim; ở hiệu ứng Võ Đang, Kim theo vo-dang.md là trắng bạc, vàng chỉ ở quầng.


### 2.2. Dấu riêng của Đạo Gia: bùa linh quang

Đúng mục 1 của vo-dang.md: đạo sĩ viết bùa bằng linh quang lên không trung, kiếm khí mang màu của bùa. Mọi chiêu có thời gian tụ khí từ 0,2 giây trở lên đều mở đầu bằng một vòng bùa:

- Vòng bùa tròn đường kính 0,8 ô, đứng thẳng trước ngực nhân vật, cách 0,5 ô về phía mục tiêu, cao 1,0 ô trên đất.
- Nét bùa hiện lần lượt (1 đến 4 nét tùy chiêu) trong suốt thời gian tụ khí, nét cuối xong đúng mốc trúng.
- Phát chiêu: bùa vỡ thành 6 đến 10 mảnh cộng sáng, kiếm khí bung ra từ giữa bùa.
- Chất cyber nằm ở nét bùa: nét hình học gấp góc vuông như mạch in, không dùng chữ thật nào.


### 2.3. Bốn pha và ưu tiên cue

| Pha | Cue | Ưu tiên | Mặc định nếu chiêu không ghi riêng |
|---|---|---|---|
| Tụ khí | Cast | P3 | Vòng bùa theo hệ; kiếm rút ngược 0,3 ô, mũi chĩa tới. Tụ khí dưới 0,2 giây: bỏ bùa, chỉ chớp sáng mũi kiếm 0,1 giây |
| Phát chiêu | Impact hoặc Release | P1 | Bùa vỡ; kiếm bay theo chiêu rồi về cạnh tay phải trong 0,25 giây |
| Trúng | Hit | P1 | Vệt cắt chéo 0,6 ô, xoay ngẫu nhiên ±30°, sống 0,15 giây, cộng 4 đến 6 hạt theo hệ |
| Dư âm | Recovery hoặc Zone | P3 | 2 đến 3 mảnh bùa tàn rơi chậm, mờ trong 0,4 giây |

> Lưu ý: Mức Thấp: bỏ hết pha Tụ khí và Dư âm, chỉ giữ Phát chiêu và Trúng bản rút gọn ghi ở từng chiêu.


### 2.4. Không che nhân vật và quái

- Vùng lớn trên đất (Bát Quái, Thái Cực, Chân Vũ) chỉ đặc ở vành ngoài 0,5 đến 0,6 ô; bên trong là nét mảnh, độ đặc tối đa 20%.
- Vệt chém quạt và tường mỏng dần về phía nhân vật; tường cao 1,2 ô, thấp hơn người để thấy quái phía sau.
- Hiệu ứng nằm trên đất vẽ dưới lớp nhân vật; chỉ cột sáng, sao giáng, kiếm bay vẽ trên.
- Trong vòng 1,2 ô quanh người chơi trên màn hình, thân hiệu ứng mờ còn 50% (theo mục 7.6, cách làm trong Unity còn chờ chốt ở mục 14).


### 2.5. Hình lên tầng dùng chung

Chiêu không có tên lên tầng riêng dùng mặc định theo kiểu chiêu. Lúc kích hoạt tầng luôn có chữ "Tầng 2", "Tầng 3" trên đầu (mục 5).

| Kiểu | Tầng 2 | Tầng 3 |
|---|---|---|
| Đạn (bolt) | Luồng to 1,3 lần, đuôi dài gấp đôi | Thêm dải xoắn quanh luồng, nổ to 1,5 lần khi trúng |
| Vùng (blast) | Vành ngoài thêm lớp thứ hai xoay ngược | Thêm cột sáng ở tâm cao 2,5 ô lúc nổ |
| Cận chiến (strike) | Vệt chém dày 1,4 lần | Vệt chém thứ hai ngược chiều nối theo sau 0,08 giây |


### 2.6. Bộ texture Võ Đang

PNG có alpha, trắng xám để game tô theo màu hệ, đặt ở Assets/Game/Art/Fx/Resources/Fx/VoDang/. Dựng bằng code (vẽ hình học, làm mềm, nhiễu) bằng `mau/vo-dang/cong-cu/tex.py`, không dùng ảnh AI và không lấy tài nguyên ngoài, nên không cần ghi công. Sửa hình thì sửa script rồi chạy lại, đừng vẽ tay đè lên.

| Tệp | Cỡ | Dùng cho |
|---|---|---|
| phu_van.png | 256 | Vòng bùa linh quang (mọi chiêu) |
| net_bua.png | 512, lưới 2×2 | 4 nét bùa rời hiện lần lượt |
| kiem_khi.png | 512 × 128 | Thân luồng kiếm khí, mũi nhọn, đuôi mềm |
| vet_chem.png | 512 | Vệt chém trăng khuyết |
| bat_quai.png | 512 | Vành 8 quẻ, tâm rỗng |
| thai_cuc.png | 512 | Thái cực: dương trắng, âm xám đậm, lõi mờ 20% |
| sao.png | 256 | Sao 4 cánh có quầng (Chân Vũ, choáng) |
| mai_rua.png | 256 | Vảy lục giác lặp được (tường Huyền Vũ, khiên Vô Ngã) |
| huyen_vu.png | 512 | Bóng rùa rắn quấn, nét mảnh |
| day_leo.png | 512 × 128 | Dây leo linh quang (Triền Mộng) |
| hat.png | 512, lưới 4×4 | 16 hạt: chấm, tia, lá, băng, than, đá, mảnh bùa, giọt... |
| vong.png | 256 | Vòng sóng mảnh, vòng cảnh báo |

Ô của `hat.png` (lưới 4×4, mỗi ô 128 px, đánh số từ trái sang phải, trên xuống dưới):

| Ô | Hạt | Ô | Hạt |
|---|---|---|---|
| 0 | chấm mềm | 8 | sao 4 cánh nhỏ |
| 1 | tia thẳng | 9 | vòng nhỏ |
| 2 | lá | 10 | khói |
| 3 | mảnh băng | 11 | vệt chém ngắn |
| 4 | than hồng | 12 | lục giác |
| 5 | đá vụn | 13 | hai chấm |
| 6 | mảnh bùa | 14 | tia dài |
| 7 | giọt | 15 | lục giác vỡ |

`net_bua.png` (lưới 2×2, mỗi ô 256 px): 4 nét bùa rời, hiện lần lượt theo số nét của từng chiêu. `kiem_khi.png` và `day_leo.png` nằm ngang, mũi hướng sang phải; game kéo dài theo trục U. Mọi tệp trắng xám trên alpha, tô màu bằng màu thân hoặc màu quầng của hệ (mục 2.1).


### 2.7. Cách vẽ storyboard ba khung

Storyboard vẽ bằng code đặt đúng nhân vật cao 1,7 ô, bán kính, độ dài thật trên lưới 2:1 nên agent code đo được thẳng; nhược điểm là trông như sơ đồ, không thấy được "chất".

**Đã chốt (18/12/2026):** Vẽ bằng code trên lưới isometric đúng tỉ lệ, 0 credit.


## 3. Mười lăm chiêu chủ động

Mỗi chiêu: hệ, số liệu lấy từ `Skills.cs` (không đổi), các pha, tầng 2 và 3, rung và hit-stop, dáng nhân vật gợi ý (clip Quaternius UAL), bản mức đồ họa Thấp. Chiêu có ★ có storyboard ba khung ở `mau/vo-dang/storyboard/<id>.png`.

### 3.1. Võ Đang Kiếm Pháp (`dg_kiemphap`, cấp 10)

- **Hệ:** Vô. **Số:** Đòn thường · thi triển khoảng 1,55 giây theo tốc đánh, trúng ở 0,70 · tầm 6.

| Pha | Hình |
|---|---|
| Tụ khí | Không vẽ bùa, để đòn thường nhẹ nhàng giữa chuỗi chiêu. Kiếm rút ngược 0,3 ô; 0,15 giây cuối mũi kiếm lóe chấm sáng 0,2 ô. |
| Phát chiêu | Kiếm đâm tới 0,4 ô rồi về. Luồng kiếm khí hình lá liễu dài 0,9 ô, rộng 0,15 ô bay thẳng, đuôi sáng 0,6 ô. |
| Trúng | Vệt cắt 0,5 ô và 4 chấm sáng. |
| Dư âm | Không có. |

- **Rung, hit-stop:** 0, không hit-stop (chí mạng: 40 ms)
- **Dáng:** Tay phải chỉ kiếm quyết hai ngón về trước, như ra lệnh cho kiếm.
- **Mức Thấp:** Chỉ luồng kiếm khí, không đuôi.


### 3.2. Tích Dương Kiếm Khí ★ (`dg_tichduong`, cấp 10)

- **Hệ:** Hỏa. **Số:** Đạn xuyên cả hàng · thi triển 0,8, trúng 0,36 · tầm 7, bay khoảng 0,6 giây.
- **Storyboard:** `mau/vo-dang/storyboard/tichduong.png`

| Pha | Hình |
|---|---|
| Tụ khí | Bùa Hỏa 2 nét; than hồng li ti bốc lên quanh bùa. |
| Phát chiêu | Một luồng kiếm khí dài 1,6 ô, rộng 0,3 ô, lõi vàng cam, viền đỏ sẫm, đuôi lửa 1,2 ô thu nhỏ dần. Kiếm bay theo luồng 2 ô rồi quay về. |
| Trúng | Mỗi quái bị xuyên qua: nổ than nhỏ 0,6 ô, 6 tàn lửa, vết cháy trên đất 0,5 ô mờ trong 0,5 giây. |
| Dư âm | Vệt khói xám nhạt dọc đường bay, mờ trong 0,4 giây. |

- **Lên tầng:** Mặc định kiểu đạn.
- **Rung, hit-stop:** 0,5
- **Dáng:** Bắt ấn trước ngực rồi đẩy tay phải thẳng tới.
- **Mức Thấp:** Luồng và nổ, không khói, không vết cháy.


### 3.3. Triền Mộng Kiếm Ý ★ (`dg_trienmong`, cấp 15)

- **Hệ:** Mộc. **Số:** Vùng chọn bán kính 2 · thi triển 0,2 (tức thì, trúng 0,09) · tầm 7 · chậm 8 giây.
- **Storyboard:** `mau/vo-dang/storyboard/trienmong.png`

| Pha | Hình |
|---|---|
| Tụ khí | Quá ngắn, không bùa: mũi kiếm lóe lục. |
| Phát chiêu | Kiếm vút tới tâm, cắm xuống đất 0,3 giây. Từ chỗ cắm, 6 dây leo linh quang bò xoắn ra mép vòng bán kính 2 trong 0,25 giây; vòng ngoài mảnh 0,08 ô. |
| Trúng | Hai vòng dây quấn quanh chân mỗi quái, cao 0,4 ô, có lá nhỏ. |
| Dư âm | Dây ở chân quái giữ suốt 8 giây chậm, cứ 1 giây rụng một lá. Nét dây trên đất tan sau 1,2 giây, không giữ cả 8 giây để khỏi che. |

- **Lên tầng:** Mặc định kiểu vùng.
- **Rung, hit-stop:** 0
- **Dáng:** Hất kiếm quyết tới, không dừng bước.
- **Mức Thấp:** Vòng ngoài và dây ở chân quái.


### 3.4. Vô Ngã Tâm Pháp ★ (`dg_vonga`, cấp 20)

- **Hệ:** Vô. **Số:** Tăng sức, khiên nội lực · thi triển 1,0, trúng 0,45 · 60 đến 180 giây.
- **Storyboard:** `mau/vo-dang/storyboard/vonga.png`

| Pha | Hình |
|---|---|
| Tụ khí | Bốn nét bùa viết quanh người thành vòng 1,2 ô xoay chậm; kiếm bay một vòng quanh người. |
| Phát chiêu | Bùa gom lại thành khiên: vỏ bầu dục ghép vảy lục giác bao người, cao 2,0 ô, rộng 1,4 ô, mọc từ chân lên trong 0,25 giây. Viền đặc 35%, lõi trong suốt. |
| Duy trì | Khiên chỉ còn viền mảnh 15% và 3 phù văn nhỏ xoay ngang ngực, không che mặt. |
| Chặn đòn | Vảy lục giác ở điểm trúng sáng lên 0,15 giây, kèm vài hạt lam bay vào ngực (nội lực bị trừ). |
| Tắt | Nội lực dưới 10%: khiên vỡ thành mảnh lục giác rơi trong 0,4 giây. |

- **Lên tầng:** Tầng 2: thêm lớp vảy thứ hai màu vàng nhạt. Tầng 3: đỉnh khiên có bát quái mờ.
- **Rung, hit-stop:** 0
- **Dáng:** Kết ấn thái cực trước bụng, hai bàn tay úp ngửa.
- **Mức Thấp:** Không vảy, chỉ viền bầu dục và gợn khi chặn.


### 3.5. Thái Thanh Kiếm Khí ★ (`dg_thaithanh`, cấp 25)

- **Hệ:** Kim. **Số:** Cận chiến quét quạt · thi triển 0,6, trúng 0,27 · tầm 5 · chậm 30% 3 giây.
- **Storyboard:** `mau/vo-dang/storyboard/thaithanh.png`

| Pha | Hình |
|---|---|
| Tụ khí | Kiếm vọt lên trên đầu; bùa Kim 1 nét ngang. |
| Phát chiêu | Vệt chém trăng khuyết quét quạt bán kính 5, chạy từ trái sang phải trong 0,12 giây. Dày 0,5 ô ở mép ngoài, mỏng về 0 ở gốc để không che người. 12 tia sắc bắn ra ở mép ngoài, cộng sáng. |
| Trúng | Tia tóe trắng và vàng nhạt, vệt cắt 0,7 ô. |
| Dư âm | Dấu quạt mờ trên đất 0,3 giây. |

- **Lên tầng:** Mặc định kiểu cận chiến.
- **Rung, hit-stop:** 0,5
- **Dáng:** Xoay người, vung tay phải từ trái qua phải.
- **Mức Thấp:** Vệt chém, không tia.

> Lưu ý: Lệch cần báo agent code: vo-dang.md ghi quạt 90°, sim hiện xét trúng trong ±66° (khoảng 132°). Hình vẽ theo vùng trúng thật của sim; nếu sim sửa về 90° thì góc quạt đổi theo.


### 3.6. Lạc Sương Kiếm Ý ★ (`dg_lacsuong`, cấp 30)

- **Hệ:** Thủy. **Số:** Vùng chọn bán kính 2,5 · thi triển 0,4, trúng 0,18 · tầm 7 · khóa tay 8 giây.
- **Storyboard:** `mau/vo-dang/storyboard/lacsuong.png`

| Pha | Hình |
|---|---|
| Tụ khí | Không bùa; mũi kiếm tỏa hơi lạnh. |
| Phát chiêu | Kiếm bay lên trên tâm vùng 2 ô rồi đâm xuống. Từ điểm chạm, vòng sương giá lan ra bán kính 2,5 trong 0,2 giây: vành tinh thể băng ở mép dày 0,3 ô, lõi chỉ có hoa văn băng mảnh 20%. 8 mảnh băng nhọn trồi ở vành cao 0,4 ô rồi vỡ. |
| Trúng | Hai cổ tay quái phủ sương trắng lam, có bông tuyết nhỏ, giữ suốt 8 giây; hạt tuyết rơi chậm. |
| Dư âm | Hơi sương bay thấp trên đất 0,6 giây. |

- **Lên tầng:** Mặc định kiểu vùng.
- **Rung, hit-stop:** 0,5
- **Dáng:** Giơ kiếm quyết lên rồi chỉ thẳng xuống.
- **Mức Thấp:** Vành băng và sương ở cổ tay.


### 3.7. Huyền Vũ Kiếm Trận ★ (`dg_huyenvu`, cấp 40)

- **Hệ:** Thổ. **Số:** Tường dài 5 ô · thi triển 0,8, trúng 0,36 · tầm 8 · đứng 6 đến 10 giây.
- **Storyboard:** `mau/vo-dang/storyboard/huyenvu.png`

| Pha | Hình |
|---|---|
| Tụ khí | Bùa Thổ 3 nét vẽ trên đất trước mặt; đá vụn nảy lên. |
| Phát chiêu | Kiếm cắm xuống đích. Tường trồi lên dọc đường dài 5 ô, vuông góc hướng ra chiêu, mọc từ giữa ra hai đầu trong 0,3 giây. Tường cao 1,2 ô: hàng 9 thanh kiếm khí dựng đứng, xen tấm vảy mai rùa lục giác đặc 50%. Bóng Huyền Vũ (rùa có rắn quấn) hiện mờ 25% trên tường 0,6 giây rồi giảm còn 10%. |
| Trúng | Quái chạm tường: vảy ở chỗ chạm bừng sáng, sóng đẩy hình cung 1 ô, bụi. |
| Duy trì, hết | Linh quang chạy chậm dọc vảy. Hết giờ: tường sụp từ hai đầu vào giữa trong 0,4 giây thành đá vụn. |

- **Lên tầng:** Mặc định kiểu vùng.
- **Rung, hit-stop:** 0,5 lúc dựng
- **Dáng:** Ấn bàn tay xuống đất.
- **Mức Thấp:** Hàng kiếm và viền tường, không vảy, không bóng rùa.

> Lưu ý: Sim hiện chạy tạm thành vùng bán kính 2,5. Vẽ tường đi qua tâm vùng, vuông góc hướng ra chiêu: dài 5 ô đúng bằng đường kính, nên dùng được cho cả bản tạm lẫn bản tường thật.


### 3.8. Ngự Kiếm Quyết ★ (`dg_ngukiem`, cấp 45)

- **Hệ:** Vô. **Số:** Lướt · thi triển 0,15, trúng 0,07 · tầm 6 đến 9.
- **Storyboard:** `mau/vo-dang/storyboard/ngukiem.png`

| Pha | Hình |
|---|---|
| Tụ khí | Không có. |
| Phát chiêu | Nhân vật tan thành 5 đến 6 mảnh bùa lam nhạt; vệt sáng thẳng dày 0,25 ô nối điểm đi tới điểm đến, mờ trong 0,25 giây. Kiếm bay trước dẫn đường. |
| Đáp | Kiếm cắm xuống điểm đến, nhân vật hiện lại từ trên xuống trong 0,12 giây; vòng sóng 1 ô trên đất. |
| Dư âm | Dư ảnh nhân vật mờ 40% ở điểm đi, tan trong 0,3 giây. |

- **Rung, hit-stop:** 0
- **Dáng:** Hai tay kết ấn, người nghiêng tới như lướt trên kiếm.
- **Mức Thấp:** Vệt sáng và vòng sóng.


### 3.9. Bát Quái Kiếm Khí ★ (`dg_batquai`, cấp 55)

- **Hệ:** Thổ. **Số:** Vùng chọn bán kính 3,5 đến 4,5 · thi triển 1,2, trúng 0,54 · 4 nhịp mỗi 0,5 giây · trói 1 giây.
- **Storyboard:** `mau/vo-dang/storyboard/batquai.png`

| Pha | Hình |
|---|---|
| Tụ khí | Bát quái nhỏ 0,8 ô thay cho bùa, xoay trước ngực; 8 quẻ sáng lần lượt. |
| Phát chiêu | Bát quái in trên đất ở đích, mở từ tâm ra trong 0,25 giây rồi xoay chậm 30° mỗi giây. Vành ngoài 8 quẻ dày 0,6 ô, vành trong mảnh, tâm rỗng chỉ có thái cực nhỏ 0,8 ô. 8 thanh kiếm khí dựng ở 8 quẻ. Trói lúc mở: xích linh quang ngắn từ vành tới chân từng quái, 1 giây. |
| Mỗi nhịp | Vành bừng sáng; 8 kiếm khí từ 8 quẻ đâm vào giữa rồi rút về. Quái trúng: tia vàng đất, đá vụn. |
| Dư âm | Vành thu về tâm trong 0,3 giây. |

- **Lên tầng:** Mặc định kiểu vùng.
- **Rung, hit-stop:** 0,5 lúc mở, các nhịp 0
- **Dáng:** Hai tay vẽ vòng tròn trước ngực rồi ấn xuống.
- **Mức Thấp:** Vành ngoài và nhịp sáng, không kiếm, không xích.


### 3.10. Vô Thượng Thái Cực Kiếm ★ (`dg_thaicuc`, cấp 60)

- **Hệ:** khac. **Số:** Trấn phái · thi triển 1,0, trúng 0,45 · bán kính 4 đến 6 · 2 nhịp cách 0,6 giây.
- **Storyboard:** `mau/vo-dang/storyboard/thaicuc.png`

| Pha | Hình |
|---|---|
| Tụ khí | Kiếm vẽ một vòng tròn 1,2 ô quanh người; bùa là thái cực nhỏ: nửa dương màu hệ khắc mục tiêu, nửa âm màu viền tối của hệ đó. |
| Phát chiêu | Thái cực lớn in trên đất tại đích: viền đôi, đường chữ S chia âm dương, hai mắt cá 0,6 ô. Nửa âm tô 15%, nửa dương 8%. Xoay chậm. |
| Nhịp âm | Xoay ngược nhanh; vệt khí xoắn ốc kéo từ vành vào tâm, quái trượt vào 2 ô. |
| Nhịp dương | Đường S bừng sáng; cột sáng ở tâm rộng 1 ô, cao 3 ô; sóng nổ lan ra tới vành trong 0,2 giây; 16 tia kiếm khí bắn tung. Yếu Quyết choáng: sao nhỏ quay trên đầu quái. |
| Dư âm | Thái cực tan trong 0,5 giây. |

- **Lên tầng:** Mặc định kiểu vùng.
- **Rung, hit-stop:** Nhịp âm 0,5; nhịp dương 1,0 cộng hit-stop 60 ms
- **Dáng:** Hai tay vẽ thái cực chậm rãi rồi đẩy song chưởng.
- **Mức Thấp:** Viền, đường S, cột sáng; không xoắn ốc.

> Lưu ý: Sim tạm chạy Vô hệ nên màu tạm là Vô; khi có hệ khắc thì đổi màu theo hệ thật của đòn.


### 3.11. Thái Ất Tam Thanh Kiếm ★ (`dg_tamthanh`, cấp 70)

- **Hệ:** Kim. **Số:** 3 đạn xuyên, lệch nhau 0,35 rad (khoảng 20°) · thi triển 0,8, trúng 0,36 · tầm 7.
- **Storyboard:** `mau/vo-dang/storyboard/tamthanh.png`

| Pha | Hình |
|---|---|
| Tụ khí | Ba kiếm ảo hiện sau lưng xếp hình núi (kiếm giữa cao hơn), tượng Tam Thanh; bùa Kim 2 nét. |
| Phát chiêu | Ba kiếm khí bạc đặc dài 1,2 ô bay tỏa nhẹ, đuôi vàng nhạt. |
| Trúng | Tia sắc, vệt cắt. |
| Dư âm | Mặc định. |

- **Lên tầng:** Tầng 2, Đẩu Chuyển Tinh Hà: hết tầm, ba luồng quay ngược theo vòng cung như dải ngân hà, đuôi rắc chấm sao, bay về trúng lần hai. Tầng 3, Nhất Kiếm Hóa Tam Thanh: ba luồng hợp thành một kiếm lớn 2 ô trên mục tiêu đầu, giáng xuống, để lại vết nứt hình kiếm; quái ngã.
- **Rung, hit-stop:** 0,5; tầng 3 là 1,0 cộng hit-stop 50 ms
- **Dáng:** Tay trái kết ấn ba ngón, tay phải phất tới.
- **Mức Thấp:** Ba luồng, không kiếm ảo.


### 3.12. Thần Môn Thập Tam Kiếm ★ (`dg_thanmon`, cấp 80)

- **Hệ:** Mộc. **Số:** Một mục tiêu · thi triển 0,5, trúng 0,23 · 13 nhát mỗi 0,1 giây · giảm công 4 giây.
- **Storyboard:** `mau/vo-dang/storyboard/thanmon.png`

| Pha | Hình |
|---|---|
| Tụ khí | Kiếm rung; 13 điểm sáng nhỏ quây quanh lưỡi. |
| Phát chiêu | Kiếm bay tới mục tiêu. Mỗi 0,1 giây một vệt chém mảnh 0,8 ô quanh mục tiêu, mỗi nhát xoay 137,5° so với nhát trước để rải đều; kiếm nhảy giữa các chỗ chém. |
| Trúng | Mỗi nhát 3 lá nhỏ. Nhát 13: vệt chéo lớn 1,2 ô và dấu huyệt Thần Môn là chấm lục sáng ở cổ tay mục tiêu. |
| Dư âm | Dấu huyệt nhấp nháy suốt 4 giây giảm công. |

- **Lên tầng:** Tầng 2: dấu huyệt thành vòng ấn hai vòng. Tầng 3: từ mục tiêu bắn 3 đến 5 tia lá sang quái trong 2 ô, mỗi con nhận dấu huyệt.
- **Rung, hit-stop:** Nhát cuối 0,5; không hit-stop từng nhát (tránh giật), chí mạng ở nhát cuối 40 ms
- **Dáng:** Đứng yên chỉ kiếm quyết, cổ tay xoay liên tục.
- **Mức Thấp:** Vệt chém, không lá.


### 3.13. Địa Ninh Huyền Âm Kiếm (`dg_dianinh`, cấp 90)

- **Hệ:** Thủy. **Số:** Vùng chọn bán kính 2,5 · thi triển 0,8, trúng 0,36 · tầm 8 · không né được.

| Pha | Hình |
|---|---|
| Tụ khí | Kiếm cắm xuống trước chân; vệt nứt linh quang lam sẫm bò dưới đất về phía đích (địa khí). |
| Phát chiêu | Tại đích, 7 mũi kiếm băng lam sẫm trồi lên theo vòng bán kính 1,5 và một mũi lớn ở tâm cao 1,4 ô; sóng nước tối lan ra bán kính 2,5. |
| Trúng | Mảnh băng, giọt nước. Không bao giờ hiện chữ Né. |
| Dư âm | Mặt đất loang nước tối 0,5 giây. |

- **Lên tầng:** Tầng 3 (chậm 50% 3 giây): vành băng đọng quanh chân quái 3 giây.
- **Rung, hit-stop:** 1,0 cộng hit-stop 50 ms
- **Dáng:** Ấn tay xuống đất rồi giật mạnh lên.
- **Mức Thấp:** Mũi tâm và sóng.


### 3.14. Thiên Thanh Thuần Dương Kiếm (`dg_thienthanh`, cấp 95)

- **Hệ:** Hỏa. **Số:** 5 đạn tỏa quạt 1 rad (khoảng 57°) · thi triển 1,0, trúng 0,45 · tầm 7.

| Pha | Hình |
|---|---|
| Tụ khí | Năm kiếm lửa xòe sau lưng như nan quạt, bùa Hỏa tròn 1 ô sau đầu như mặt trời. |
| Phát chiêu | Năm luồng dài 1,4 ô, lõi vàng trắng, viền đỏ, đuôi lửa, bay tỏa quạt. Luồng sinh ngay trước người 0,3 ô nên quái đứng sát vẫn thấy trúng. |
| Trúng | Nổ lửa nhỏ. |
| Dư âm | Tàn lửa rơi dọc năm đường bay, 0,4 giây. |

- **Lên tầng:** Mặc định kiểu đạn.
- **Rung, hit-stop:** 0,5
- **Dáng:** Dang hai tay rồi xòe tới như mở quạt.
- **Mức Thấp:** Năm luồng, không kiếm sau lưng.


### 3.15. Chân Vũ Thất Tiệt Kiếm ★ (`dg_chanvu`, cấp 110)

- **Hệ:** Vô. **Số:** Vùng chọn bán kính 6 · thi triển 1,5, trúng 0,68 · 7 nhịp mỗi 0,3 giây.
- **Storyboard:** `mau/vo-dang/storyboard/chanvu.png`

| Pha | Hình |
|---|---|
| Tụ khí | Kiếm bay thẳng lên trời 3 ô. Bảy chấm sao hiện lần lượt trên không phía trên đầu, nối thành chòm Bắc Đẩu. Vòng cảnh báo mảnh 0,06 ô bán kính 6 trên đất. |
| Phát chiêu | Trong vùng in hình Bắc Đẩu: 7 dấu sao (vòng 0,9 ô) nối bằng đường mảnh, xếp hình gáo vừa trong vùng, tâm để trống. |
| Mỗi nhịp | Một sao giáng xuống đúng một dấu theo thứ tự Thiên Xu tới Dao Quang: cột sáng mảnh 0,3 ô từ cao 4 ô, sao 4 cánh 1,2 ô, sóng nổ 1,5 ô. Sát thương vẫn tính cả vùng; dấu sao chỉ để nhìn. |
| Dư âm | Đường nối sao mờ trong 0,6 giây. Yếu Quyết chậm: hạt sao rơi lấm tấm trong vùng. |

- **Lên tầng:** Tầng 2 (choáng 1 giây): sao cuối to gấp đôi, có vành vàng. Tầng 3 (choáng 2 giây): ở nhịp cuối, bảy sao cùng giáng hợp thành một kiếm lớn ở tâm.
- **Rung, hit-stop:** Mỗi sao 0,5; sao cuối 1,0 cộng hit-stop 70 ms
- **Dáng:** Giơ kiếm quyết chỉ trời, rồi chém tay xuống.
- **Mức Thấp:** Dấu sao và sóng nổ, không cột sáng.


## 4. Năm bị động

Bị động chỉ có hình nhỏ lúc kích hoạt, không có tụ khí hay vùng.

### 4.1. Võ Đang Kiếm Kinh (`dg_kiemkinh`, cấp 12)

Yếu Quyết hồi nội lực gấp đôi khi nội lực dưới 30%: vòng linh quang lam nhạt mảnh quanh chân, nhấp nháy chậm 1 lần mỗi giây khi điều kiện đúng. Không có Yếu Quyết thì không có hình.


### 4.2. Thái Hư Chân Khí (`dg_thaihu`, cấp 25)

Yếu Quyết hoàn nội lực khi khiên chặn đòn: hạt lam bay ngược từ điểm chặn vào ngực, nhiều hơn hạt của Vô Ngã thường. Không hình riêng khác.


### 4.3. Chính Lưỡng Nghi Kiếm Pháp (`dg_luongnghi`, cấp 35)

Bị động tĩnh, không có hình.


### 4.4. Ngũ Hành Kiếm Ý (`dg_nguhanh`, cấp 50)

Năm chấm ngũ hành nhỏ 0,12 ô xoay chậm quanh nhân vật ngang hông, bán kính 0,6 ô, xếp theo vòng tương sinh (Kim, Thủy, Mộc, Hỏa, Thổ). Hệ đã trúng mục tiêu trong 8 giây gần nhất thì chấm sáng màu hệ, chưa thì xám mờ. Đủ 5 hệ: đường nối 5 chấm thành sao ngũ hành sáng 0,4 giây, rồi cả năm chấm giữ sáng tới chiêu kế (Yếu Quyết không tốn nội lực). Chỉ hiện khi đang đánh, tắt sau 8 giây không trúng.


### 4.5. Huyền Thiên Hộ Thể (`dg_huyenthien`, cấp 100)

Khi Vô Ngã đang bật: viền khiên thêm một đường vàng nhạt mảnh. Yếu Quyết tự dùng Ngự Kiếm Quyết: dùng đúng hình Ngự Kiếm, kèm chữ "Hộ Thể" trên đầu.


## 5. Chữ trên đầu nhân vật

### 5.1. "Tầng 2", "Tầng 3"

- Phudu đậm, cỡ 1,2 lần số sát thương thường, viền tối. Tầng 2 màu --bon #ffd35a; tầng 3 màu #ffb13d có quầng.
- Chiêu có tên lên tầng thì thêm dòng nhỏ bên dưới, ví dụ "Đẩu Chuyển Tinh Hà".
- Nổi lên 0,9 ô trong 0,4 giây, giữ 0,4 giây rồi tan. Ưu tiên P1, mỗi đòn một lần.


### 5.2. Chữ trạng thái trên quái

Hiện một lần lúc dính, cỡ 0,9 lần số thường. Trói, choáng còn có hình gắn trên quái (dây ở chân, sao quay trên đầu) suốt thời gian hiệu ứng.

| Chữ | Màu | Nhóm |
|---|---|---|
| Trói | #7fe08a | giữ chân |
| Chậm | #6cc4ff | giữ chân |
| Khóa tay | #b98cff | giảm đòn |
| Giảm công | #b98cff | giảm đòn |
| Đánh ngã | #ffd35a | mất kiểm soát |
| Choáng | #ffd35a | mất kiểm soát |


### 5.3. Màu số sát thương theo hệ

Đạo Gia đổi hệ liên tục, nên màu số cho người chơi thấy auto đang khắc hệ. Nếu sim có báo đòn khắc hệ thì thêm chữ nhỏ "Khắc" sau số; mình chưa thấy sự kiện sát thương mang thông tin này, agent code kiểm lại.

**Đã chốt (18/12/2026):** Số pha 60% trắng với màu thân của hệ; Vô hệ giữ trắng; chí mạng giữ vàng to.


## 6. Ghi chú cho agent code

- **Lệch tài liệu và sim ở Thái Thanh:** `vo-dang.md` ghi quạt 90°, sim xét trúng trong ±66° (±1,15 rad, bán kính `Radius + 0,7`). Hình vẽ theo vùng trúng của sim. Nếu chủ dự án muốn 90° thì sửa sim, không sửa hình.
- **Huyền Vũ** hiện tạm chạy như vùng bán kính 2,5. Tường dài 5 ô vẽ qua tâm vùng, vuông góc hướng nhìn, nên khớp cả bản tạm lẫn bản tường thật sau này.
- **Thái Cực mang hệ khắc mục tiêu** chưa có trong code; trước khi có thì dùng màu Vô.
- **Chữ "Khắc"** sau số sát thương chỉ làm khi sự kiện sát thương mang thông tin khắc hệ; chưa thấy trường này, cần kiểm.
- Mọi số giây trong file này tính từ lúc bắt đầu thi triển; mốc trúng bằng 0,45 × thời gian thi triển như sim. Đổi mốc trong sim thì hình tự theo, đừng cứng hóa số giây trong prefab mà đọc từ cue.
- Mức đồ họa Thấp: chỉ giữ Phát chiêu và Trúng bản rút gọn (dòng "Mức Thấp" từng chiêu). Chủ dự án đổi ngày 18/12/2026, xem mục 6.1.

### 6.1. Thay đổi theo yêu cầu chủ dự án (18/12/2026, sau khi thử bản web trên điện thoại)

Agent code đã làm theo yêu cầu trực tiếp của chủ dự án; agent thiết kế xem lại khi vẽ tiếp, chỗ nào muốn khác thì đề xuất lại.

- **Niệm ấn khoảng 2 giây cho mọi chiêu có hồi chiêu**, gồm cả Triền Mộng và Ngự Kiếm (trước là tức thì): sim thi triển 2,4 giây, phát ở 83% (`SkillDef.Impact`). Đòn thường vẫn theo tốc đánh. Số giây "thi triển, trúng" ở mục 3 là số cũ.
- **Tụ khí kiểu VL2**: hai vành lửa lưỡi liềm cộng sáng ôm quanh người thay vòng bùa 1,2 ô ở ngực; thêm vệt múa kiếm (cung sáng quét quanh người, nằm ngang hoặc đứng) và binh khí bay múa vòng quanh người (`FlyingWeapon.Dance`) suốt lúc niệm, rồi mới vọt lên phóng. Vòng bùa phu_van vẫn có, nằm dưới chân.
- **Kiếm trong luồng đạn phải đọc rõ hình**: thanh kiếm bản to, thân đặc màu thép pha màu hệ có viền tối, đè lên luồng lửa cộng sáng; đạn to thêm 40%.
- **Nổ, trúng có dư âm khoảng 1 giây**: đĩa tàn trên đất mờ dần, vòng dội thứ hai, khói sáng và đốm tàn bốc lên; vệt chém để lại vệt tàn.
- **Vô Ngã theo video VL2 chủ dự án gửi**: phát chiêu có cột sáng trắng vàng trùm người; suốt lúc bùa còn có khiên bầu dục vảy lục giác (viền sáng hơn mức 15% ở mục 3.4 để thấy rõ), vòng nội lực rộng 2,2 ô trên đất, đĩa vàng dưới chân, ba phù văn xoay ngang ngực. Hết bùa thì vỡ (chưa có luật vỡ khi nội lực dưới 10% vì sim chưa có khiên nội lực).
- **Thất Tiệt theo video VL2 chủ dự án gửi**: mỗi nhịp là một thanh kiếm pha lê lớn (dài 2,4 ô, sao cuối gấp rưỡi) giáng từ cao 4 ô xuống một dấu sao, có cột sáng mảnh, chạm đất thì nổ tóe và sao bốn cánh, kiếm cắm lại rồi mờ; thay cho "sao giáng" ở mục 3.15. Bảy dấu sao Bắc Đẩu nối bằng dải sương ngọc như VL2. Lúc tụ khí bảy chấm sao hiện lần lượt trên đầu như mục 3.15.
- **Bát Quái, Huyền Vũ, Ngự Kiếm, Thất Tiệt làm lại theo video mẫu (tối 18/12/2026)**: Bát Quái là hình bát quái trên đất ở một điểm cùng 8 lần chớp nổ liên tiếp có tia sét; Huyền Vũ là một hàng kiếm sáng trong cao gấp đôi người (không còn tường khí có hình rùa rắn); Ngự Kiếm là dịch chuyển tức thì, hai đầu có ba vòng sáng xếp chồng và cột sáng mảnh; kiếm giáng của Thất Tiệt dài 4,6 ô, mảnh, sáng nhưng trong (toàn lớp cộng sáng), chạm đất thì sét nổ tung.
- **Lạc Sương, Triền Mộng là vòng trói từ trên trời giáng xuống (19/12/2026, theo video mẫu)**: ba vòng sáng nối nhau rơi xuống vùng trong 0,24 giây, vừa rơi vừa siết lại, chạm đất thì siết vào tâm và dội ra một vòng. Mỗi con quái dính trói giữ một vòng tới hết thời gian: Lạc Sương hai vòng lam ngang ngực (khóa tay, chậm ra đòn), Triền Mộng một vòng lục dưới chân (chậm bước chạy). Hai chiêu này xuất nhanh, niệm 0,8 giây.
- **Huyền Âm tỏa sáu luồng kiếm thủy (19/12/2026, theo video mẫu)**: sau vụ nổ ở điểm nhắm, sáu thanh kiếm thủy bay ra sáu phía cách nhau 60 độ, mỗi thanh kéo luồng nước phía sau, bay 7 ô; sáu vệt nước mờ trên đất chỉ đường bay.
- **Thiên Thanh là hàng lửa kiếm chạy theo đường thẳng (19/12/2026, theo video mẫu)**: năm ngọn lửa hình vây dựng từ đất, ngả về hướng lao, nối đuôi nhau cách khoảng 1 ô; sau cùng là một dải lửa rộng có ba ngọn lớn đi hàng ngang.
- **Vạn Kiếm Quy Tông thay Vô Thượng Thái Cực Kiếm (19/12/2026)**: mười thanh kiếm nhỏ, trong, năm màu ngũ hành lượn quanh người chơi như binh khí bay, lần lượt lao sang kẻ địch rồi chém qua lại ba lượt, mỗi lượt 0,2 giây; hình chính là vệt sáng theo đường bay, mỗi lượt có một vòng sáng mảnh màu hệ nở đúng bán kính 2 ô (chủ dự án chỉnh lần hai cùng ngày: bản đầu kiếm to, đâm lên xuống chậm). Hình thái cực, bát quái cũ của chiêu này không còn dùng.
- **Thất Tiệt, Huyền Vũ chỉnh lần hai (19/12/2026)**: Thất Tiệt hai kiếm giáng cách nhau 0,15 giây, sét sáng hơn và tia dày hơn; kiếm của tường Huyền Vũ rơi 0,1 giây, thanh sau trễ 0,016 giây, thân dày hơn gần một nửa và trong hơn 20%.
- **Tích Dương là vệt kiếm lửa đỏ rực (19/12/2026)**: bỏ thanh kiếm thép trong luồng đạn của riêng chiêu này; cả viên đạn là một vệt lửa hình lưỡi kiếm, thân đỏ đặc, trong là cam rồi lõi vàng trắng, đầu vệt là bóng lưỡi kiếm nung trắng, dưới đất có quầng đỏ, sau đuôi rơi tàn lửa. Kiếm bay xa gấp đôi tầm tung chiêu. Điều "kiếm trong luồng đạn phải đọc rõ hình" ở trên vẫn áp cho các chiêu bắn khác.
- **Thái Thanh là hai đường kiếm khí vòng cung nằm ngang (19/12/2026)**: mỗi đường là một cung trăng khuyết trắng bạc nằm trên mặt phẳng đất, ngang ngực, lưng cung hướng về phía bay, có hai dư ảnh mờ phía sau; hai đường bay nối nhau cách 0,12 giây. Vệt kiếm lửa Tích Dương dùng lưỡi trần `_blade`, không có đốc ngang.
- **Mức Thấp có đủ bốn pha** nhưng ít lớp, ít hạt; điện thoại mặc định mức Trung bình.

## 7. Chưa chốt

1. Tục Gia (15 chiêu): làm sau khi Đạo Gia duyệt hình trong game.
2. Làm mờ hiệu ứng quanh người chơi 1,2 ô (mục 2.4): cách làm trong Unity chờ mục 14 của trinh-dien-chien-dau.md.
3. Âm thanh từng pha chưa thiết kế.
