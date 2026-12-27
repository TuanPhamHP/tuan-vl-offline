# Thiết kế giao diện: nhân vật

> **Đã thay ngày 18/12/2026:** nhân vật dựng 3D thật, tỉ lệ 6–7 đầu, bỏ chibi (`nhan-vat-3d.md`). Tài liệu này chỉ còn để tra cứu.

Đọc [README.md](README.md) trước. Lore và định hướng chung ở [../the-gioi.md](../the-gioi.md) mục 9 (áo theo trang bị, linh quang, binh khí bay, phái nhìn qua NPC). File này là hình dáng nhân vật, màn tạo nhân vật, chân dung. Các mục 1 đến 6 viết khi nhân vật còn dựng 3D bằng code; quyết định hình dáng vẫn giữ, nhưng bản Unity vẽ nhân vật bằng tranh tách lớp 2,5D theo mục 7 và [../nhan-vat-25d.md](../nhan-vat-25d.md) (cập nhật 18/12/2026). Bảng Nhân vật đã thiết kế trong [trang-bi.md](trang-bi.md) mục 2.

**Trạng thái:** chủ dự án chốt hệ thống và bảng mẫu C0 ngày 16/12/2026. Chưa code. Các đợt C1–C4 vẽ tiếp (mục 8).

## 1. Quyết định đã chốt

| Ngày | Quyết định |
|---|---|
| 16/12/2026 | Bỏ muông thú cho nhân vật. Người chơi, NPC và **quái hình người** thành người chibi; quái dạng thú giữ nguyên hình cũ. Bộ muông thú cất trong code cho linh thú, thú cưỡi sau này |
| 16/12/2026 | Chọn **Nam hoặc Nữ**, kiểu tóc, màu tóc. Phái nào cũng nhận cả hai |
| 16/12/2026 | Tỉ lệ **2,5 đầu** (đầu khoảng 40% chiều cao), cao khoảng 1,25 m trong game như thú cũ |
| 16/12/2026 | Binh khí **lơ lửng sát lòng bàn tay phải**, không nắm chặt; ra đòn thì bay theo cú vung tay rồi về tay (the-gioi.md 9.4) |
| 16/12/2026 | ~~Dựng bằng điêu khắc SDF trong code~~. Thay bằng **nhân vật 2,5D** (tranh tách lớp, uốn theo xương 2D) theo [../nhan-vat-25d.md](../nhan-vat-25d.md); bản SDF cất ở nhánh cục bộ `du-phong/chibi-nguoi-3d`. Tạo hình (mục 2–7) giữ nguyên |
| 16/12/2026 | Bảng mẫu C0 (Nam, Nữ Tân Thủ áo bậc 0) duyệt: "đẹp quá, chốt" |

## 2. Hệ thống bốn tầng

| Tầng | Nội dung | Ai quyết định |
|---|---|---|
| 1. Thân | Chibi 2,5 đầu. Nam vai rộng hơn, nữ eo thon, hông tròn hơn; cùng khung xương, khác tỉ lệ | Giới tính |
| 2. Mặt, tóc | Mặt và tóc theo mục 3 | Người chơi chọn |
| 3. Áo theo bậc | 6 bậc áo 0–5 (`gearTier`, the-gioi.md 9.2), theo món áo đang mặc, không theo phái. Nam và nữ mặc chung bộ, khác dáng cắt | Món áo |
| 4. Lớp Cyber Tiên Hiệp | Linh mạch là đường sáng mảnh màu phái trên áo, tay áo, mép khăn; bậc cao thêm tấm ảnh ảo nhỏ (kính ngọc một bên mắt, vòng ấn sau lưng). Tân Thủ chỉ có mặt dây linh thạch và quầng quanh binh khí; bái sư thì linh mạch sáng; lên tầng chiêu, trùng sinh thì sáng thêm (the-gioi.md 9.3) | Phái và tiến độ |

## 3. Mặt và tóc

Theo bảng mẫu `assets/example/nhan-vat/c0-nam.webp`, `c0-nu.webp`.

- **Mắt:** to, lòng nâu ấm, viền mi đậm, hai đốm sáng trắng. Mi trên nằm ngang; không vẽ mặt cau có.
- **Má, miệng:** má hồng; miệng cười nhỏ một nét, không há.
- **Mũi, tai:** mũi chấm nhỏ; tai tròn, lộ ra dưới tóc.
- **Lông mày:** đậm, nam dày hơn.
- **Da:** sáng ấm. Màu da tự chọn là điểm chưa chốt (mục 9).
- **Tóc:** khối to, đọc được bằng bóng ở cỡ 25–30 điểm ảnh. Mẫu C0: nam tóc ngắn bù xù mái nhọn; nữ tóc dài buộc đuôi ngựa cao, dải vải buộc tóc, tóc mai hai bên. 4 kiểu mỗi giới, vẽ ở đợt C1.
- **Màu tóc:** 8 màu, giữ `HAIR_COLORS` trong code; màu đầu là đen, mặc định.

Ghi chú của bản 3D, không port: mắt, đốm sáng, miệng, lông mày là hình thật gắn xương đầu (như `critterFace` trong `src/gfx/face.ts`), vì lưới điêu khắc không giữ được nét nhỏ; má hồng là màu tô. Tóc là khối SDF lớn, ngọn tóc nhọn và đuôi tóc có thể là hình thật gắn xương để lắc theo động tác (giống `strands` hiện có).

## 4. Áo bậc 0 (bảng mẫu C0)

Tân Thủ, "Áo vải thô", nam và nữ mặc giống nhau:

- Áo giao lĩnh vải lanh màu be xám (khoảng #b9a98c), nam tay ngắn, nữ tay lỡ rộng.
- Đai vải nâu (#5a4030) thắt nút, đuôi đai rủ trước bụng.
- Quần nâu ống bó (#4a3a2c).
- Xà cạp vải trắng ngà quấn ống chân, dép rơm.
- Khăn quàng dài màu be, hai đuôi rủ trước ngực. Đây là lớp nền chung của bậc 0 như bản thú.
- Túi vải đeo chéo bên hông trái.
- Băng vải quấn cổ tay.
- Mặt dây linh thạch nhỏ xanh lơ (#5fd6ff) đeo cổ; đây là điểm cyber duy nhất của Tân Thủ.

Bậc 1–5 vẽ ở đợt C2, giữ các lớp của bậc trước như bảng 9.2.

## 5. Binh khí

- Lơ lửng cách lòng bàn tay phải vài phân, trục binh khí gần thẳng đứng, thấp hơn cằm, không che mặt.
- Quầng sáng mỏng quanh binh khí: xanh lơ khi chưa bái sư, màu linh quang của phái sau bái sư.
- Tay phải để ngửa, hơi đưa ra như đang ngự binh khí. Trong tranh mẫu Nữ, côn đang ở tay trái; lấy tay phải làm chuẩn.
- Song chủy, song đao: mỗi tay một chiếc. Đàn, ổ cổ, pháp khí: theo bảng 9.4 the-gioi.md.

## 6. Động tác

Thay bộ động tác bốn chân bằng bộ người, giữ 6 kiểu đòn của bảng 6.5 trong [../trinh-dien-chien-dau.md](../trinh-dien-chien-dau.md) và mọi mốc ra đòn của Director:

- **Đứng:** thở, tóc và khăn lắc nhẹ.
- **Chạy:** chạy chibi bước ngắn, khăn bay sau lưng.
- **Đánh thường:** vung tay phải, binh khí bổ theo, kết thúc đúng Impact.
- **Tung chiêu:** hai tay bắt ấn, nhón lên; binh khí vọt lên rồi phóng đi.
- **Đánh lan:** xoay một vòng.
- **Trúng đòn, choáng, ngã:** giật lùi; choáng thì sao xoay trên đầu; ngã thì ngồi bệt rồi nằm nghiêng.

## 7. NPC và quái hình người

Mỗi NPC một bóng dáng riêng, nhận ra từ xa bằng dáng và mũ; vẽ ở đợt C3:

| NPC | Dáng gợi ý |
|---|---|
| Trưởng trấn Lâm Bá | ông lão râu bạc, mũ quan, áo xanh rêu |
| Thợ rèn Thiết Ngưu | to con, tạp dề da, búa, tay áo xắn |
| Dược sư Tố Vân | cô gái tóc dài, áo xanh ngọc, túi thuốc |
| Thương nhân Chu Phúc | ông béo, nón, bàn tính ảnh ảo |
| Sứ giả Tịch Phong | áo choàng đỏ xám, mũ quan, kiếm sau lưng |
| Đạo nhân Huyền Cơ | đạo sĩ già, búi tóc, trận ngọc bay quanh |
| Bổ đầu Hàn Thiết | áo nha sai, kính ảnh ảo một mắt, đao |

Quái hình người mặc đồ theo phe, vẽ ở đợt C4: sơn tặc khăn đỏ, thổ phỉ nón rách, cung thủ mũ trùm, cương thi mặt nạ phù và da xám xanh, Băng Cung áo trắng lam, Huyết Liên áo đỏ đen. Không vẽ mặt dữ. Boss to gấp 1,45 đến 1,6 như hiện nay (`scale` trong `World.cs`).

### 7a. Tranh 2,5D đợt C3 (16/12/2026)

Theo quy cách mục 7 của [`../nhan-vat-25d.md`](../nhan-vat-25d.md). Mỗi NPC vẽ một tấm bằng Figma AI (GPT Flare) gồm ba phần: 3/4 trước quay trái, 3/4 sau, và một bộ bộ phận rời của dáng trước. Tấm đã được tách tự động thành:

```
assets/example/nhan-vat/25d/<id>/
  goc.webp                       tấm gốc 1536 × 864, nền trong suốt
  3-4-truoc/hoan-chinh.webp      hình hoàn chỉnh dáng trước (cao khoảng 780–835 điểm ảnh)
  3-4-truoc/bo-phan-tam.webp     cả cụm bộ phận rời, giữ nguyên bố cục
  3-4-truoc/bo-phan/NN.webp      từng mảnh rời (đánh số theo hàng, trái sang phải)
  3-4-sau/hoan-chinh.webp        hình hoàn chỉnh dáng sau
```

| id | NPC | Tạo hình | Bộ phận rời có |
|---|---|---|---|
| `truongtran` | Trưởng trấn Lâm Bá | ông lão râu bạc, mũ cánh chuồn, áo quan xanh rêu viền vàng, ngọc bội lam | đầu kèm mũ râu, thân, 2 tay, 2 ống chân áo |
| `thoren` | Thợ rèn Thiết Ngưu | to con, khăn đỏ, tạp dề da tán đinh, tinh thạch lò rèn cam trên ngực | đầu, thân, 2 tay, 2 chân, mắt nhắm |
| `duocsu` | Dược sư Tố Vân | tóc đen rất dài cài trâm ngọc, áo xanh ngọc, túi thuốc có lọ sáng | tóc sau, thân dính tay, 2 chân, mắt nhắm |
| `thuongnhan` | Thương nhân Chu Phúc | ông béo, nón lá viền vàng, áo lụa vàng cam hoa văn tiền, bàn tính ảnh ảo | nón, đầu, thân, 2 tay, 2 chân, bàn tính, mắt nhắm |
| `sugia` | Sứ giả Tịch Phong | búi tóc, mũ quan, áo choàng đỏ xám, kiếm đeo lưng | áo choàng, thân dính tay, 2 chân, kiếm, mắt nhắm |
| `huyenco` | Đạo nhân Huyền Cơ | búi tóc mão ngọc, râu dê, đạo bào tím tay trắng, 3 đĩa ngọc bay | đầu, thân, 2 tay, 2 chân, đĩa ngọc, mắt nhắm |
| `bangtruyna` | Bổ đầu Hàn Thiết | mũ nha sai tua đỏ, kính ảnh ảo một mắt, áo xanh đen đai đỏ, đao bên hông trái | đầu, thân, 2 tay, 2 chân, đao, mắt nhắm |

Giới hạn đã biết, agent code xử lý khi cắt lớp:
- Bộ phận rời vẽ gần chính diện, không đúng góc 3/4 như hình hoàn chỉnh; dùng làm nguồn vá chỗ bị che (tràn 15–20%) chứ không ráp thẳng.
- Ở `duocsu`, `sugia`, hai tay còn dính thân trong cụm rời; cắt bằng đa giác như bộ C0. Dáng sau không có bộ phận rời (anh chốt tiết kiệm credit), cắt từ hình hoàn chỉnh.
- Lâm Bá không có bản mắt nhắm (râu che miệng, mắt có thể chớp bằng cách tô màu da lên mắt).
- Nhân vật cao khoảng 800 điểm ảnh, thấp hơn mức 900–1.000 của quy cách nhưng vẫn gấp hơn hai lần cỡ atlas 360.
- Đồ đeo (kiếm của Tịch Phong, đao của Hàn Thiết) là trang phục, không phải binh khí bay; NPC không ngự binh khí.
- Đĩa ngọc của Huyền Cơ, bàn tính của Chu Phúc là lớp bay riêng, code cho lơ lửng.

### 7b. Tranh 2,5D đợt C4 (16–17/12/2026)

Cùng cách vẽ, cùng cấu trúc thư mục với mục 7a. Boss vẽ cùng cỡ quái thường, có điểm nhấn riêng; code phóng 1,45 đến 1,6 lần theo `scale`. Không vẽ mặt dữ.

| id | Quái | Tạo hình | Trạng thái |
|---|---|---|---|
| `honhan` | Hình nhân gỗ | người gỗ khớp chốt, mặt chấm cười, bùa giấy trên ngực, rune lam trên trán | xong |
| `sontac` | Sơn tặc | khăn đỏ, khăn bịt mặt kéo xuống cổ, áo gi-lê vá, túi mảnh linh thạch xanh | xong |
| `thophi` | Thổ phỉ | nón lá rách, áo cụt viền lông, đèn linh khí cam đeo hông | xong |
| `cungthu` | Phỉ cung thủ | mũ trùm xanh rêu, ống tên lông lam sau lưng (lớp riêng) | xong |
| `trai` | Độc Nhãn Trại Chủ (boss) | búi tóc, bịt mắt trái viền kính đỏ, áo trưởng trại đỏ đen cổ lông, khóa đai đầu sói, áo choàng rách (lớp riêng) | xong |
| `cuongthi` | Cương thi | mũ quan, bùa vàng rune đỏ che mặt, da xám xanh, áo quan xanh sẫm, đốm hồn lam ở gấu | xong |
| `thivuong` | Thiên Niên Thi Vương (boss) | tóc bạc dài, mũ vàng chuỗi ngọc, áo long bào tím vàng, móng vàng, bùa tím bay quanh đầu | xong |
| `bangkiem` | Băng Cung kiếm khách | tóc bạc đuôi ngựa cao ruy băng lam, áo trắng lam thêu tuyết, khăn choàng lông | xong |
| `cungchu` | Băng Cung Cung Chủ (boss) | nữ, tóc bạc rất dài, vương miện băng ngọc lam, váy trắng lam, áo choàng băng, mảnh băng bay quanh vai | xong |
| `giaodo` | Huyết Liên giáo đồ | khăn đỏ biểu tượng sen, áo đỏ đen, mặt dây linh thạch sen đỏ | xong |
| `hophap` | Huyết Liên hộ pháp | đầu trọc hình xăm sen đỏ, giáp đỏ đen vai đồng, chuỗi tràng hạt có hạt đỏ sáng | xong |
| `giaochu` | Huyết Liên Giáo Chủ (boss) | tóc đen ánh đỏ, vương miện sen vàng đỏ, áo đen đỏ thêu sen vàng, áo choàng sen lớn, ba cánh sen đỏ bay sau vai | xong |

Hình nhân gỗ, Cương thi, Thi Vương không có mắt nhắm (Cương thi mắt lim dim sẵn). Ống tên của `cungthu`, áo choàng của `trai`, `cungchu`, `giaochu`, đuôi ngựa của `bangkiem`, tóc sau của `cungchu`, `giaochu` lắc trễ theo thân. Vật bay (bùa của `thivuong`, mảnh băng của `cungchu`, cánh sen của `giaochu`) là lớp bay riêng; ở vài tấm, vật bay nằm lẫn trong `hoan-chinh.webp` cạnh nhân vật, agent code tách ra. Ở `cungchu`, một mảnh tay áo rời bị xếp lẫn vào khung dáng sau, xem `goc.webp` khi cắt.

### 7c. Nhân vật chính Nam, tranh tách lớp thật 5 dáng (17/12/2026)

Nam Tân Thủ áo bậc 0, chủ dự án duyệt ngày 17/12/2026. Nữ vẽ đợt sau theo cùng quy cách.

**Thư mục.** `assets/example/nhan-vat/25d/nam/<dáng>/`, với `<dáng>` là `chinh-dien` (`f`), `3-4-truoc` (`q`), `nghieng` (`s`), `3-4-sau` (`b`), `lung` (`k`). Nhân vật quay sang phải màn hình. Mỗi dáng gồm:

- `lop/NN-<tên>.png`: 13 lớp, cộng `14-mat-nham` và `15-khop` (lớp chấm khớp, chỉ để soi).
- `hoan-chinh.webp`: đúng bằng các lớp 01–13 chồng lên nhau.
- `khop.json`: toạ độ khớp.
- `goc.webp`: tấm Figma gốc, gồm hình mẫu và bộ mảnh rời.

**Khung chung.** Mọi dáng dùng khung 700×1040 và có `chan` ở (350, 995). Đỉnh đầu nằm ở y 45–60, nên nhân vật cao khoảng 950 px.

**Thứ tự vẽ.** Vẽ theo số `NN` tăng dần, số nhỏ vẽ trước. `gan` là phía gần máy quay, `xa` là phía xa. Ở cả 5 dáng, `gan` là tay chân phải (P) của nhân vật: ở `f` nằm bên trái ảnh, ở `b`, `k` nằm bên phải ảnh.

| Dáng | Thứ tự lớp |
|---|---|
| `f`, `q`, `b`, `k` | 01 toc-sau, 02 tay-xa-duoi, 03 tay-xa-tren, 04 chan-xa-duoi, 05 chan-xa-tren, 06 chan-gan-duoi, 07 chan-gan-tren, 08 tay-gan-duoi, 09 tay-gan-tren, 10 than, 11 dau, 12 khan, 13 toc-truoc |
| `s` | 01 toc-sau, 02 tay-xa-duoi, 03 tay-xa-tren, 04 chan-xa-duoi, 05 chan-xa-tren, 06 chan-gan-duoi, 07 chan-gan-tren, 08 tay-gan-tren, 09 than, 10 dau, 11 khan, **12 tay-gan-duoi**, 13 toc-truoc |

Ở dáng `s`, **cẳng tay gần nằm trên lớp thân**, để khi vung tay không bị vạt áo và túi che. Ở các dáng còn lại, cả hai tay đều nằm dưới thân. Code phải đọc thứ tự theo số trong tên tệp của từng dáng, không dùng chung một thứ tự cho mọi dáng.

**Cách cắt lớp (đã duyệt).**

- Ống tay áo ngắn nằm liền trên lớp `than`. Lớp `tay-*-tren` là bắp tay trần, đầu trên dài lên giấu trong tay áo.
- Chân nằm sau thân, cẳng chân nằm sau đùi, cẳng tay nằm sau bắp tay.
- Đầu mảnh vẽ tràn và bo tròn. Vệt tối nhỏ ở khuỷu là bóng chỗ hai mảnh giao nhau, giữ nguyên.
- Tư thế nghỉ ở mọi dáng: hai tay buông, hơi mở chữ A. Code tự tính góc nghỉ của tay từ `khop.json`.
- Lớp `toc-sau`, `toc-truoc`, `khan` của Nam để trống (ảnh trong suốt), vì tóc ngắn gộp vào `dau` và khăn gộp vào `than`. Với Nữ, đuôi ngựa bắt buộc tách thành lớp riêng.
- `b` và `k` không có mắt nhắm (lớp `mat-nham` trống). `s` có một mắt nhắm.

**`khop.json`.** Toạ độ điểm ảnh trên khung chung của dáng đó. Tên khớp cố định ở mọi dáng; `T` là bên trái, `P` là bên phải của nhân vật:

- Đầu, thân: `co`, `dinhDau`, `hong`.
- Tay: `vaiT`, `vaiP`, `khuyuT`, `khuyuP`, `coTayT`, `coTayP`, `longBanTayP` (chỗ lòng bàn tay phải đỡ binh khí).
- Chân: `hangT`, `hangP`, `goiT`, `goiP`, `coChanT`, `coChanP`, `chan` (trung điểm hai gót, chạm đất).

Cách tính:

- Vai, khuỷu, háng, gối lấy tâm đầu khớp tròn của mảnh sau khi ráp.
- Cổ tay, cổ chân lấy giữa mảnh, ở mép băng quấn.
- Khớp bị che (tay xa ở `s`, mặt ở `b`, `k`) vẫn ghi vị trí ước lượng.
- Nam chưa có `gocKhan`, `gocDuoiNgua`.

**Cách vẽ và ráp.** Mỗi dáng tốn 1 lần GPT Flare. Mỗi tấm gồm hình mẫu bên trái và bộ mảnh rời bên phải, cùng góc nhìn. Công cụ `cong-cu/rap3.py` ráp mảnh theo khớp vào khung, rồi phóng mỗi dáng một hệ số `g` để cùng chiều cao: f 1,08, q 1,10, s 1,12, b 1,15, k 1,17. Lệnh: `python3 -I rap3.py <dáng>3.json`; đường dẫn `src` trong json là bản tạm, cần trỏ lại tới `goc.webp`. Ảnh soi: `soi-5-dang.webp` (5 dáng một hàng, có vạch chân và vạch đỉnh), `soi-f-q.webp`, `soi-s-b-k.webp`.

## 8. Đợt vẽ

| Đợt | Nội dung | Trạng thái |
|---|---|---|
| C0 | Nam, Nữ Tân Thủ áo bậc 0: trước, 3/4, sau, cỡ trong game | Xong, duyệt 16/12 |
| C1 | 4 kiểu tóc mỗi giới, bảng màu tóc | Chưa vẽ |
| C2 | Áo bậc 1–5, lớp linh mạch theo phái | Chưa vẽ |
| C3 | 7 NPC trong trấn, tranh 2,5D (mục 7a) | Đã vẽ 16/12, chờ duyệt |
| C4 | Quái hình người và boss, tranh 2,5D (mục 7b) | Đã vẽ đủ 12 (16–17/12), chờ duyệt |
| N-Nam | Nhân vật chính Nam, tranh tách lớp thật 5 dáng (mục 7c) | Xong, duyệt 17/12 |
| N-Nữ | Nhân vật chính Nữ, cùng quy cách, đuôi ngựa tách lớp | Chưa vẽ |

## 9. Việc cho agent code

Danh sách dưới viết cho renderer 3D của bản web (điêu khắc SDF, Showcase, `test/critters.ts`) và không còn áp dụng cho Unity. Ở bản Unity, thân, khung xương, động tác theo [../nhan-vat-25d.md](../nhan-vat-25d.md) (PSD Importer cộng 2D Animation, máy trạng thái động tác trong `LacKiem.Present`, test timing và director ở EditMode). Các ý vẫn giữ: binh khí nghỉ sát tay phải và giữ góc đích tuyệt đối khi ra đòn (bước 3); `LookOf` đọc `gender`, `hairStyle`, `hairColor` mà không đổi `SAVE_V`, NPC và quái hình người trong `World.cs` bỏ `species` (bước 4); màn tạo nhân vật chọn Nam/Nữ, kiểu tóc, màu tóc, nhân vật cũ vào game thành Nam tóc đen (bước 5, bản Unity là một UXML riêng thay `title.ts`); sim không đổi vì chỉ đổi hình.

Bản web, để tra cứu:

1. **Thân và khung xương:** điêu khắc thân người chibi 2,5 đầu (nam, nữ) trong `body.ts`/`anatomy.ts`. Có thể dựa `humanBlobs` cũ hoặc viết mới theo cách của `chibi.ts`. Khung xương hai chân mới; mặt, tóc theo mục 3; áo bậc 0 theo mục 4. Soi ở Showcase (`?showcase`) ở các chế độ Trần, Bóng đen, góc máy quay game.
2. **Động tác:** bộ động tác người theo mục 6 thay `Critter`/`clips.ts` cho nhân vật hình người. Giữ mốc ra đòn; `test/timing.ts`, `test/director.ts` phải xanh.
3. **Binh khí:** đổi chỗ nghỉ từ cạnh vai sang sát tay phải (mục 5), giữ góc đích tuyệt đối khi ra đòn.
4. **`lookOf` và dữ liệu:** người chơi đọc `gender`, `hairStyle`, `hairColor` (đã có trong save, không đổi `SAVE_V`); `species` giữ trong save nhưng không dùng cho hình. NPC và quái hình người trong `world.ts` bỏ `species`, thêm giới tính, kiểu tóc tạm cho tới khi có thiết kế C3, C4.
5. **Màn tạo nhân vật** (`title.ts`): thay hàng chọn loài bằng Nam/Nữ, kiểu tóc, màu tóc (ban đầu 1 kiểu mỗi giới cho tới C1). Nhân vật cũ vào game thành Nam tóc đen.
6. **Kiểm tra:** `test/critters.ts` mở rộng quét NaN cho thân người (mọi giới, bậc áo, NPC, quái); số đỉnh mỗi nhân vật không vượt bản thú; bench FPS trước và sau ở mức Cao và Trung bình. Sim không đổi vì chỉ đổi hình.

## 10. Chưa chốt

1. Cho người chơi đổi ngoại hình miễn phí một lần (nhân vật cũ đang là thú).
2. Chọn màu da.
3. Chân dung HUD: bản web chụp từ con rối 3D; bản Unity chụp nhân vật 2,5D vào Render Texture, hay vẽ tranh 2D riêng cho đẹp hơn.
4. Bố cục mới của màn tạo nhân vật theo phong cách giao diện D5.
5. Mắt nhắm (agent code ghi khi nối C3, C4 ngày 16/12/2026). Mảnh mắt nhắm vẽ chính diện, phần mí trong suốt và có bóng thành mảng, nên code chỉ giữ nét mi rồi lót da lên mắt mở. Mảnh của Thiết Ngưu, Tố Vân, Chu Phúc, Hàn Thiết, Sơn tặc, Thổ phỉ dính cả lông mày, của Thổ phỉ dính râu, của Trại Chủ dính miếng bịt mắt; code cắt bỏ phần đó. Nếu vẽ mắt nhắm theo góc 3/4, chỉ nét mi, nền trong suốt, sẽ khớp mặt hơn.
6. Lâm Bá và Hình nhân gỗ không chớp mắt (chủ dự án đồng ý với Lâm Bá; Hình nhân gỗ mặt chấm).
7. Dáng sau không có mảnh rời, nên chỗ bị tay che ở dáng sau loang màu, thấy vệt khi tay vung xa. Ở dáng sau, một tay của Tố Vân bị tóc che hết, một tay của Trại Chủ bị áo choàng che hết, nên tay đó không cử động.
8. Binh khí bay cho quái: đợt này quái tay không. Chưa có tranh rìu (Trại Chủ cầm rìu ở bản 3D của bản web) và trảo (Cương thi); binh khí bay bằng tranh đồ sẽ làm chung cho người chơi và quái.
9. Bàn tính của Chu Phúc trong suốt, chỗ thân dưới nó phải loang màu, thấy hơi khi bàn tính nhấp nhô.
10. Chữ của màn chọn nhân vật theo màn chọn JX2 (agent code ghi ngày 27/12/2026, `Runtime/UI/CharSelect.cs`). Bốn nút Bắt đầu, Tạo mới nhân vật, Xóa nhân vật, Trở lại và tiêu đề "Chọn nhân vật" là tranh của client nên giữ nguyên chữ. Các câu dưới đây do agent code tạm viết, chờ agent thiết kế viết lại cho khớp giọng game:
    - Ô của tấm chọn: "Ô trống"; dòng cấp và phái "Cấp 87 · Võ Đang"; nơi lưu viết ngắn "Trong máy và trên server", "Chỉ trong máy này", "Chỉ trên server"; ở màn dọc thêm "Lưu 21:40 27/12".
    - Bảng tên dưới chân nhân vật khi chọn ô trống: "Ô trống", "Ô 2 chưa có nhân vật", "Bấm Tạo mới nhân vật để bước vào giang hồ." (bảng tên của ô có nhân vật dùng lại câu nơi lưu của màn cũ).
    - Lời nhắc khi bấm Xóa lần đầu: "Bấm Xóa nhân vật lần nữa để xóa Lạc Phong." hoặc "…, xóa cả bản trên server." khi nhân vật có bản trên server.
    - Nút "Đồng bộ" ở góc trên (gợi ý khi rê chuột "Đăng nhập đồng bộ để lấy nhân vật từ máy khác") và dòng trạng thái cạnh nút: "Chưa đăng nhập đồng bộ", "Tài khoản thieuhiep trên Máy tính", "Tài khoản thieuhiep, đang tải danh sách…", "Tài khoản thieuhiep, chưa lấy được danh sách".
    - Hộp Đồng bộ: tiêu đề "Đồng bộ nhân vật"; khi chưa đăng nhập có câu "Đăng nhập để lấy nhân vật từ máy khác về đây. Nhân vật chỉ có trên server sẽ hiện trong tấm chọn, bấm Bắt đầu là lấy về máy này."; khi đã đăng nhập có "Đồng bộ: tài khoản thieuhiep trên Máy tính.", "Đang tải danh sách nhân vật trên server…", "Chưa lấy được danh sách trên server.", "Trên server có 2 nhân vật. Ô chỉ có trên server thì bấm Bắt đầu là lấy về máy này."; nút "Tải lại danh sách" (lúc chờ là "Đang tải…").
