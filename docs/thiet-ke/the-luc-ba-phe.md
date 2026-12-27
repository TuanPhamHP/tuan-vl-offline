# Thế Lực Ba Phe và trang sức Hào Hiệp

Chủ dự án giao ngày 27/12/2026: làm cả hệ Thế Lực Ba Phe (danh vọng ba phe, ba tiệm danh vọng, chuỗi gtask 313–317 có Bích Ngọc Linh Lung) và trang sức Hào Hiệp (Hào Hiệp Giới, Hào Hiệp Bội chế bằng Lưu Li Kim, dưỡng thành như Kim Xà). Nghiên cứu gốc ở `~/personal/jx2-combat-formula/research/mon-pho-ban/nhom-b-he-khac.md` mục 3, 4.

Ký hiệu: **[S]** đọc thẳng từ server (`~/personal/jx2offline_tuan/extract/server`, chữ Việt mã TCVN3), **[V]** trang VNG, **[CDA]** chủ dự án chốt ngày 27/12/2026, **[Đ]** agent code tự quyết vì game thiếu hệ hay nguồn lệch nhau; mọi điểm [Đ] liệt kê ở mục 8 để chủ dự án hỏi lại.

## 1. Nguồn server

| Tệp | Nội dung |
|---|---|
| `script/missions/yp/dhx_npc.lua` | Ba NPC gia nhập ở Võ Lâm Minh: Đoạn Hòa Huyền (Đại Lý), Cát Khâm Xích Ba (Thổ Phồn), Lý Kế Tinh (Tây Hạ); điều kiện, gia nhập (`OpenPop(phe − 1)`), rời sau 7 ngày, nhận thưởng danh vọng |
| `script/missions/yp/yp_head.lua` | `tMainMapID`, ba phe `yp_dali`, `yp_tubo`, `yp_xx`; `yp_setValue(5, n)` cộng danh vọng thế lực vào phe đang ở (`AddPop(phe − 1, n)`); bảng vật phẩm `tPVPItemInfo` |
| `settings/pop/pop_data.txt`, `pop_level.txt`, `script/lib/define.lua` | Pop 0 Đại Lý Hoàng Tộc, 1 Thổ Phồn Hóa Sinh Tự, 2 Tây Hạ Minh Môn; `TASKID_POP_BEGIN = 3324` nên task 3324, 3325, 3326; mức từng bậc 2.000, 6.000, 12.000, 20.000, 40.000 |
| `script/missions/yp/item/wlm_xinwu.lua`, `wlm_biaozhang.lua` | Võ Lâm Minh Tín Vật 2/95/935 +5, Võ Lâm Minh Thư Biểu Dương 2/95/936 +10 danh vọng thế lực mỗi món |
| `script/missions/yp/vn/shengwang_award.lua`, custom award 165–169 (`pak_settings_s/12f480c7.txt`, `d8af9141.txt`) | Thưởng năm mốc 2.000, 8.000, 20.000, 40.000, 80.000, mỗi mốc một lần mỗi nhân vật |
| `settings/item/equip_shop/equip_shop*.txt` 3064–3066 | Ba Tiệm Danh Vọng: hàng, giá, mốc danh vọng (LimitTaskValue 3324/3325/3326) |
| `settings/gtask/gtask_main.txt` dòng 315–319, `gtask_condition.txt`, `gtask_prize.txt`, `gtask_dialog.txt` dòng 415–424, `gtask_tsdl.txt` dòng 49, `script/task/global_task/trigger.lua`, `gtask_event.lua` | Chuỗi 313–317, điều kiện, thưởng, lời thoại, rơi Bích Ngọc Linh Lung, nguồn Tiên Ngọc Linh Hoàn |
| `settings/static_script/item/item_haoxia_recipe.lua` | Công thức trang sức Hào Hiệp |
| `settings/item/equip_feed/*`, client `ring.json` | Hào Hiệp Giới 0/102/31126, Bội 0/102/31127: grow 41, unlock 39, exp 12, bộ 31972 |

Trang VNG (đọc lại 27/12/2026): `volam2.vnggames.com/cam-nang/cac-muc-khac/trang-bi-hao-hiep.html`, `.../su-kien/tam-quan-dai-chien/trang-bi-hao-hiep-646.html`, `.../cam-nang/tinh-nang-noi-bat/the-luc-3-phe.html`, `.../su-kien/tam-quan-dai-chien/gia-nhap-the-luc-640.html`.

## 2. Thế lực và danh vọng

### 2.1 Ba thế lực

| Phe (server) | Thế lực | Pop, task (`c.Mats`) | NPC gia nhập (id) | Tiệm | Thú cưỡi ở tiệm |
|---|---|---|---|---|---|
| 1 | Đại Lý (Đại Lý Hoàng Tộc) | pop 0, 3324 (`dv_3324`) | Đoạn Hòa Huyền (`jx425_dhh`) | 3064 Tiệm Danh Vọng Đại Lý Hoàng Tộc | Thiên Lý Truy Phong (đen) `ma109` |
| 2 | Thổ Phồn (Thổ Phồn Hóa Sinh Tự) | pop 1, 3325 (`dv_3325`) | Cát Khâm Xích Ba (`jx425_ckxb`) | 3066 Tiệm Danh Vọng Hóa Sinh Tự-Thổ Phồn | Thiên Lý Truy Phong (vàng) `ma108` |
| 3 | Tây Hạ (Tây Hạ Minh Môn) | pop 2, 3326 (`dv_3326`) | Lý Kế Tinh (`jx425_lkt`) | 3065 Tiệm Danh Vọng Minh Môn-Tây Hạ | Thiên Lý Truy Phong (đỏ) `ma107` |

- **Gia nhập** [S]: trùng sinh 5 cấp 90 (cấp quy đổi 590, `KimXa.LvlOk`) và đã vào lưu phái; chỉ một thế lực một lúc ("Ngươi đã gia nhập thế lực khác…"). Server còn đòi xong gtask 294 "Lực chọn cuối cùng"; game chưa có chuỗi 285–294 nên không đòi **[Đ]**.
- **Rời** [S]: ở đủ 7 ngày (tính theo ngày GMT+7) mới rời được, câu server "Hành vi làm việc của đại hiệp khiến cho nhiều người cảm thấy khó chịu…". Rời thì danh vọng đã có giữ nguyên nhưng không tăng (`ClosePop`); vào lại thế lực khác thì danh vọng phe mới tăng **[Đ]**.
- Ô lưu: `bp_phe` (1 tới 3, 0 là chưa vào), `bp_vao` (ngày vào), `bp_thuong` (bit các mốc đã nhận). Không tăng `SAVE_V`.

### 2.2 Danh vọng thế lực

- **Mốc** [S]: 2.000 Bộc lộ tài năng, 8.000 Danh tiếng thước khởi, 20.000 Công danh lớn lao, 40.000 Cựu phụ thịnh danh, 80.000 Vạn người ngưỡng mộ (LimitTaskValue và LimitDesc của tiệm, trùng `shengwang_award.lua`). Bảng `pop_level.txt` ghi từng bậc 2.000, 6.000, 12.000, 20.000, 40.000, cộng dồn ra đúng các mốc trên; VNG ghi điểm về 0 khi lên mức. Game giữ số cộng dồn, trần 80.000 **[Đ]**. Khác danh vọng ba phe Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai (mốc 2.000, 6.000, 13.000, 24.000, 40.000, `danh-vong.md`).
- **Nguồn** [S]: chỉ cộng vào thế lực đang ở, qua hai vật phẩm Võ Lâm Minh Tín Vật (+5) và Võ Lâm Minh Thư Biểu Dương (+10) dùng ở Túi đồ, và qua phần thưởng danh vọng thế lực của các hoạt động ngoài thành (mục 10). Chưa vào thế lực thì không dùng được **[Đ]** (server vẫn xóa món mà không cộng).
- **Nguồn vật phẩm**: server chỉ phát hai món này ở các hoạt động thế lực ngoài thành (Tây Vực Truyền Đạo: túi quân đoàn, túi boss quân đoàn mỗi lần 10 Tín Vật; thưởng Tâm Kinh Tàng Kiếm cấp 99 20%/1% một Tín Vật; Bách Hiểu Sinh Bí Pháp cấp 99 20%/1% một Thư Biểu Dương; Hư Không Ngọc Phách 50% một Thư Biểu Dương). VNG ghi danh vọng từ vận tiêu, cướp tiêu, trộm kinh thư, đào kho báu, trồng cây, thợ săn tiền thưởng. Ngoài hai món này, bảng thưởng của các hoạt động còn cộng thẳng danh vọng thế lực (loại thưởng 14 của custom award: Trí Đoạt Kinh Thư 10 tới 20, vận tiêu, cướp tiêu 20 tới 60, bảo hiểm tiêu 5 tới 25, việc kho báu 10). Chủ dự án chốt 27/12/2026 dựng hoạt động như server: game có Trí Đoạt Kinh Thư (danh vọng thẳng) và Quân Đoàn (túi 10 Tín Vật mỗi ngày), mục 10.

### 2.3 Thưởng mốc danh vọng (`Game.BpAward`)

Nhận ở NPC gia nhập của thế lực đang ở, mỗi mốc một lần mỗi nhân vật, đổi thế lực cũng không nhận lại [S]:

| Mốc | Món (server) | Game |
|---|---|---|
| 2.000 | Kim Lăng Tửu, 99 Sinh Sinh Hóa Tán, 99 Hắc Ngọc Đoạn Tục Cao, 99 Vạn Vật Quy Nguyên Đơn (khóa) | Kim Lăng Tửu chưa có; ba thuốc quy về bình bậc 4 như bảng thưởng phó bản |
| 8.000 | Vô Hoa Tử loại 1, 3 Tiêu Kiếp tán (khóa) | Vô Hoa Tử chưa có |
| 20.000 | Bồ Đề Tử loại 1, 3 Xẻng Kho Báu, 10 Hào Hiệp Lệnh | Bồ Đề Tử, Xẻng Kho Báu chưa có |
| 40.000 | 10 Linh Thiết (khóa), 2 Thái Hư Hóa Hình Đơn, 20 Hào Hiệp Lệnh | Thái Hư Hóa Hình Đơn chưa có |
| 80.000 | 10 Thái Nhất Lệnh (khóa), 30 Hào Hiệp Lệnh, 1 Phiếu Đổi Mật Tịch Siêu Cấp | đủ |

Món game chưa có ghi nhật ký "món này game chưa có" như bảng thưởng phó bản (`DunGive`).

## 3. Tiệm Danh Vọng 3064–3066

### 3.1 Luật

- Mở ở NPC gia nhập của thế lực đó (server không ghi NPC mở ba tiệm này) **[Đ]**. Đổi được khi danh vọng của thế lực đó đạt mốc của hàng; server chỉ xét task danh vọng, không xét đang ở thế lực nào [S].
- Đổi một hay mười lần một lượt (BatchNum 1.000 của món hàng); thú cưỡi một lần, vĩnh viễn.

### 3.2 Hàng đã bày (ba tiệm cùng giá) [S]

| Hàng | Trả | Mốc | Khóa |
|---|---|---|---|
| Linh Ngọc 2/1/30682 | 20 Huân chương anh hùng | 2.000 | không |
| Phối Phương Trang Sức Hào Hiệp 2/1/30878 | 100 Huân chương anh hùng, 100 Hào Hiệp Lệnh | 40.000 | có (món "Đã khóa") |
| Lưu Li Kim 2/1/30684 | 200 Lôi Viêm Thạch, 20 Linh Ngọc, 15 Thái Nhất Lệnh (theo VNG) | 40.000 | không |
| Thiên Lý Truy Phong của phe | 100 Hào Hiệp Lệnh | 40.000 | có |

- **Lưu Li Kim** [V][CDA]: đổi theo VNG ba nguyên liệu (200 Lôi Viêm Thạch, 20 Linh Ngọc, 15 Thái Nhất Lệnh); server thêm 200 Tiên Âm Thạch, đã bỏ.
- **Lôi Viêm Thạch** [S]: thưởng của Trí Đoạt Kinh Thư (1 tới 4 mỗi lần) và thưởng độ cống hiến tuần (10, 20, 50), mục 10. Server còn phát ở vận tiêu, cướp tiêu, kho báu, Thánh vật truyền đạo mà game chưa dựng; bảng thưởng Thái Nhất Tháp của server không có món này. Lưu Li Kim vẫn rơi ở rương Thái Nhất Tháp bản Anh Hùng (lá 2%, nay ra món thật).
- **Linh Thiết** không có ở tiệm nào của server (cả 3064–3066). Nguồn server: 10 cái ở thưởng mốc 40.000 (mục 2.3), tích lũy đổi thưởng VNG (500 điểm ra 50), Olympic, đua top; Nguồn lặp lại của server là tách trang bị Linh Đồ (`equip_recycle.txt` nhóm 1 tới 5, mỗi món 1 Linh Thiết không khóa); game đã có Linh Đồ rơi ở Rương Bạc, Kim Rương Thái Nhất Tháp nên mở việc tách ở Chủ tiệm vũ khí (mục 10.4). Tiệm vẫn không bán vì bảng server không có giá. Một nhẫn cần 20 Linh Thiết.

### 3.3 Hàng chưa bày

Đổi Tiêu Lệnh, Kim Lăng Tửu, Xẻng Kho Báu, Hồi Tiên Đơn, Địa Long Giáp, Ma Lang Giáp, Viêm Linh Bố, Huyền Viêm Cương, Phối phương Vô Hạ (nón, áo, quần), Phối Phương Vũ Khí Hào Hiệp, Túi Quà Ngoại Trang Phần Hỏa Ám Sương, Thần Đàn Triệu Hồi Lệnh: món hay hệ game chưa có. Mật tịch cao cấp, siêu cấp (0/107/30001–30044) đã đổi ở `MatTichNguon` (tiệm danh vọng ba phe Thiên Hành Tiêu Cục…, quyết định cũ khi chưa có Thế Lực Ba Phe) **[Đ: có dời sang ba tiệm thế lực không]**.

## 4. Chuỗi gtask 313–317

Khuôn bước như chuỗi Hỏa Phụng (`HpStep`, `Data/BaPhe.cs STEPS`, `Sim/Game.BaPhe.cs`). Kinh nghiệm JX2 quy theo cấp bằng `WorldBoss.Xp`. Lời thoại chép nguyên `gtask_dialog.txt` (kể cả câu 315 "đến Hưng Khánh, giúp ta gửi lời xin lỗi đến Tán Phổ Kham Bố" của server), `<sex>` thay bằng đại hiệp, nữ hiệp.

| Gtask | Tên | Giao → trả | Việc | Thưởng | Bỏ qua |
|---|---|---|---|---|---|
| 313 | Tìm Tán Phổ Kham Bố Quốc Vương | Bách Hiểu Sinh → Tán Phổ Kham Bố | Gặp người; nhận cần trùng sinh 7 cấp 90 (790) [S][CDA] | 2.000.000 | không |
| 314 | Tiêu diệt Bộ Tộc Phản Loạn | Tán Phổ Kham Bố | Hạ 100 Bộ tộc phản loạn (`jxm_2440`, bãi ở Quỳnh Kết) | 4.500.000 | 1 Thiên Môn Kim Lệnh |
| 315 | Thu thập Bích Ngọc Linh Lung | Tán Phổ Kham Bố → Lý Đức Dực | 10 Bích Ngọc Linh Lung: Nhân Kiếm Diệp Mộng (`vkt_2351`, ải 3 Vạn Kiếm Trũng) rơi 50% mỗi lần hạ khi đang làm bước, tới đủ 10 [S][CDA]; trả việc thu 10 viên | 7.000.000 | 2 |
| 316 | Thu thập Tiên Ngọc Linh Hoàn | Lý Đức Dực → Lý Nguyên Trân | 10 Tiên Ngọc Linh Hoàn | 9.500.000 | 4 |
| 317 | Hồi báo Tán Phổ Kham Bố Quốc Vương | Lý Nguyên Trân → Tán Phổ Kham Bố | Gặp người | 12.000.000 | không |

- Rơi Bích Ngọc Linh Lung dùng RNG riêng (`BpRng`), món khóa, xếp chồng ở `c.Mats`. Server lọc theo tên quái (lọc map bị lỗi biến), game lọc theo id mẫu `vkt_2351` [S].
- **316**: server phát Tiên Ngọc Linh Hoàn khi trồng Thái Hư Cổ Thụ của Thế Lực Ba Phe (`Reborn3PlantTree`: 25/50/75/100% ra 1/1/2/3 viên theo loại cây). Trên server này cả Thái Hư Cổ Thụ (`tls/hss/mm tree_npc.lua`, `plant_npc.lua`) lẫn hạt giống (`item/treeseed.lua`) đều mở đầu bằng "Tính năng tạm đóng nhé !!!!", nên không có nguồn Tiên Ngọc Linh Hoàn nào chạy được [S]; bước 316 vẫn chỉ xong bằng 4 Thiên Môn Kim Lệnh (Skip_Task) như server.
- Bỏ qua (Skip_Task `2;1;30370;n`) trả bằng Thiên Môn Kim Lệnh, không thu vật đang có.
- Chuỗi làm một lần, không đòi đang ở thế lực [S]. Ô lưu `bp_nv`, `bp_xong`, `bp_n`.
- Auto không làm chuỗi này (khuôn Hỏa Phụng không có auto) **[Đ]**.

## 5. Trang sức Hào Hiệp

- **Công thức** [S][V][CDA]: 1 Phối Phương Trang Sức Hào Hiệp + 10 Lưu Li Kim + 20 Linh Thiết + 200 Hào Hiệp Lệnh + 100 vàng. Ba nguyên liệu (Lưu Li Kim, Linh Thiết, Hào Hiệp Lệnh), không có Tiên Âm Ngọc: 9 Tiên Âm Ngọc chỉ có ở đường đổi Nhẫn Hào Hiệp (Phế) 31135, không làm [CDA]. Server và VNG trùng nhau.
- Ghép ở thẻ phối phương trong Túi đồ (nút "Ghép Hào Hiệp Giới", "Ghép Hào Hiệp Bội"), không cần NPC, không thất bại, cần hành trang trống 1 ô [S]. Món ra khóa.
- **Đeo** [CDA]: trùng sinh 8 cấp 90 (890). Client ghi 590, server 99. Ô trang sức 1 hoặc 2.
- **Dòng** (KimXaData sinh bởi `gen_kimxa.py`, mảng `KimXa.HAO_HIEP` riêng để bảng Kim Xà giữ 63 món):
  - Dòng hiện 1, nhóm 99: Sinh lực tối đa cấp dòng 3/5/7/9 theo trọng số 30/45/20/5%, tức +4.000/5.000/6.000/7.000.
  - Dòng hiện 2, nhóm 100: tăng sát thương bạo kích cấp 5/7/9/11 theo 25/40/25/10%, tức +40/50/60/70%, quy vào Sát thương chí mạng như Thương Hải Châu (`KimXa.ALIAS`).
  - GrowStep 0 nên dòng hiện không tăng theo dưỡng thành.
  - Dòng ẩn mở ở cấp dưỡng thành 1, 6, 10 (nhóm 113, 114, 115); dòng có loại hiệu ứng game chưa có thì không rút như Kim Xà.
- **Dưỡng thành** [S]: bảng kinh nghiệm 12 tên "Không kinh nghiệm", mọi ô là 0. Engine đọc ô trống sau cấp cuối của bảng Kim Xà cũng là 0, nên game coi 0 là hết cấp: món dừng ở cấp 1, chỉ dòng ẩn đầu mở, không nuôi được, làm thức ăn cũng ra 0 kinh nghiệm (`KimXa.MaxLv`) **[Đ: dòng ẩn cấp 6, 10 không bao giờ mở; chờ chủ dự án hỏi lại]**.
- Bộ "Cặp Nhẫn Hào Hiệp" 31972 (đeo cả hai: tốc độ thi triển +22%, kháng tất cả +25) tự có qua `Jx2Attrs.SuitOf` khi nạp bảng mẫu.

## 6. Giao diện

- **Hộp thoại NPC gia nhập** (`HudBaPhe.cs`, vai `baphe`): lời chào của server, danh vọng thế lực của phe đó, nút gia nhập, rời, nhận thưởng từng mốc, các hàng của tiệm (nút Đổi, Đổi 10). Người đã vào thế lực khác chỉ thấy câu "Ngươi đã gia nhập thế lực khác…".
- **Chuỗi 313–317**: phần nhận, trả, bỏ qua trong hộp thoại Bách Hiểu Sinh, Tán Phổ Kham Bố, Lý Đức Dực, Lý Nguyên Trân; một dòng ở bảng theo dõi.
- **Túi đồ**: hai vật phẩm danh vọng có nút Dùng; thẻ phối phương có hai nút ghép.
- **Thẻ trang bị**: món Hào Hiệp ghi "Hào Hiệp · dưỡng thành cấp 1/1", cấp yêu cầu theo 890.
- Câu chữ agent code tự viết ghi ở `giao-dien/npc.md` mục 4 (Chưa chốt) cho agent thiết kế.

## 7. NPC

Sáu NPC đứng ở Đại Lý phủ (`jx400`), quanh Võ Lâm Minh trưởng lão Bách Hiểu Sinh, theo tiền lệ NPC Văn Sức và danh vọng ba phe **[Đ]**. Server đặt ba NPC gia nhập ở Võ Lâm Minh (425) và ba NPC chuỗi ở Quỳnh Kết (6100), Hưng Khánh (6200); ba map này của game là map có bãi quái, chưa có NPC.

| NPC | Ô | Model (kiểu hiển thị server) |
|---|---|---|
| Đoạn Hòa Huyền | 150,5; 94,5 | 张择端 `passby_010_010_010a` (`Jx2Npcs.BP_DHH`) |
| Cát Khâm Xích Ba | 156,5; 94,5 | 陀罗尼僧 `enemy_168_168_168b` |
| Lý Kế Tinh | 162,5; 94,5 | 李元旭 `enemy_327_327_327_327` |
| Tán Phổ Kham Bố Quốc Vương | 146,5; 114,5 | 双鞭呼延灼 `enemy_072_072_072_072` |
| Lý Đức Dực Quốc Vương | 152,5; 114,5 | 大理二皇子 `enemy_170_170_170a` (`Jx2Npcs.BP_LDD`) |
| Lý Nguyên Trân Công Chúa | 158,5; 114,5 | 西洋贵妇 `passby_107_107_107a` (`Jx2Npcs.BP_LNT`) |

Sáu NPC không vào danh sách người nhận thư của việc sư môn để chuỗi ngẫu nhiên của sim giữ nguyên.

NPC và quái của hoạt động ngoài thành (mục 10) cũng mang model theo kiểu hiển thị của mẫu server:

| NPC | Mẫu server (`yp_head.lua`) | Model (kiểu hiển thị server) |
|---|---|---|
| Chấp Sự Thiên Long Tự (phó tướng) | Chấp Sự Thiên Long Tự 1, 2 | 蚩火大长老 `enemy_173_173b_173b` (`BP_QDPHO_DL`) |
| Chấp Sự Hóa Sinh Tự (phó tướng) | Chấp Sự Hóa Sinh Tự 1, 2 | 恶僧 `enemy_028_028_028b` (`BP_QDPHO_TP`) |
| Tây Hạ Chinh Nam Quân Sĩ (phó tướng) | Tây Hạ Chinh Nam Quân Sĩ 1, 2 | 野利霸岩 `enemy_041_041_041b` (`BP_QDPHO_TH`) |
| Đại Lý Truyền Đạo | DaLi_CDZ | 中年男 `passby_010_010_010g` (`BP_TD_DL`) |
| Đoạn Khinh Hầu | Đoạn Khinh Hầu | 大理三皇子 `enemy_170_170_170b` (`BP_KT_DL`) |
| Đạt Tây Ông Tắc | Đạt Tây Ông Tắc | 藏剑阁总管30 `enemy_140_140_140b` (`BP_KT_TP`) |
| Lý Kế Minh | Lý Kế Minh | 金骑兵 `enemy_064_064b_064b` (`BP_GX_TH`) |

Mười kiểu hiển thị mới (ba ở bảng đầu, bảy ở bảng này) nằm trong `PETS` của `Tools/Jx2Gen/gen_npcs.py` (hằng `Jx2Npcs.BP_*`, gói của map 400 cho ba NPC Đại Lý phủ, 6000, 6100, 6200 cho NPC bản đồ thế lực) như vòng D4 của `danh-vong.md`. `Look.Scale` giữ như cũ (phó tướng 1,3, 1,23, 1,55; NPC 1) để sim không đổi. Bốn model 028b, 041b, 140b, 064b đã nhập từ trước nhờ map khác; sáu model mới nhập bằng `Tools/WebBuild/unity-bw.sh 1800 -quit -executeMethod LacKiem.EditorTools.Jx2NpcImport.Import -jx2npc-keys passby_010_010_010a,enemy_170_170_170a,passby_107_107_107a,enemy_173_173b_173b,passby_010_010_010g,enemy_170_170_170b -logFile <log>` rồi chép `LacKiem-b/Assets/Game/Art/Jx2/npc/` về bản chính (thư mục này ngoài git).

## 8. Các điểm [Đ] chờ hỏi lại

1. ~~Nguồn danh vọng thế lực~~ Đã giải quyết 27/12/2026: Trí Đoạt Kinh Thư cộng thẳng danh vọng, Quân Đoàn cho 10 Tín Vật mỗi ngày (mục 10).
2. ~~Linh Thiết~~ Đã giải quyết 27/12/2026: tách trang bị Linh Đồ ở Chủ tiệm vũ khí như server (mục 10.4), cộng 10 cái ở mốc 40.000.
3. ~~Lôi Viêm Thạch chưa có nguồn~~ Đã giải quyết 27/12/2026: Trí Đoạt Kinh Thư và thưởng độ cống hiến tuần (mục 10).
4. ~~Lưu Li Kim ở tiệm theo server bốn nguyên liệu hay VNG ba nguyên liệu.~~ Đã giải quyết: chủ dự án chốt 27/12/2026 theo VNG ba nguyên liệu (mục 3.2).
5. Bước 316 Tiên Ngọc Linh Hoàn: server đóng Thái Hư Cổ Thụ nên không có nguồn, giữ bỏ qua bằng 4 Thiên Môn Kim Lệnh như server (mục 4). Có mở cây đó không là việc chủ dự án quyết.
6. Bảng kinh nghiệm 12: nhẫn không lên cấp, dòng ẩn 2, 3 không mở (mục 5).
7. Không đòi gtask 294 khi gia nhập; NPC đứng ở Đại Lý phủ; rời thế lực giữ danh vọng cũ; dùng vật phẩm khi chưa vào thế lực bị chặn.
8. Danh vọng cộng dồn, trần 80.000, thay cho điểm về 0 mỗi mức của VNG.
9. Mật tịch cao cấp, siêu cấp của tiệm 3064–3066 đang nằm ở tiệm danh vọng Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai (mục 3.3).
10. ~~Ba model NPC chưa nhập~~ Đã giải quyết 27/12/2026: mười NPC mang đúng model của mẫu server (mục 7). Auto không làm chuỗi 313–317.
11. Danh vọng ba phe Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai: VNG đòi đã vào một trong ba thế lực, game vẫn chưa đòi (`danh-vong.md` mục 2.1).

## 9. Code, test

- Dữ liệu: `Core/Data/BaPhe.cs` (thế lực, mốc, NPC, tiệm, thưởng mốc, chuỗi, chín món hàng), `Core/Data/HaoHiep.cs`, `Core/Data/KimXaData.cs` (`HAO_HIEP`, nhóm dòng 99, 100, 113–115).
- Luật: `Core/Sim/Game.BaPhe.cs`, `Core/Sim/Game.HaoHiep.cs`; móc ở `Game.Combat.KillMob` (`BpKill`), `Game.Shop.UseGoods`, `Shops.Usable`, `World.NPCS`, `ItemLooks`.
- Lệnh công khai: `BpJoinWhy/BpJoin(f)`, `BpLeaveWhy/BpLeave()`, `BpPoints(f)`, `BpCamp`, `BpBuyWhy/BpBuy(f, i, n)`, `BpAwardWhy/BpAward(i)`, `BpTakeWhy/BpTake(role)`, `BpClaimWhy/BpClaim(role)`, `BpSkipWhy/BpSkip()`, `BpMet()`, `BpProgress()`, `BpGoalNpc()`, `HhCraftWhy/HhCraft(pick)`.
- Icon client ở ô 370 tới 378 của atlas goods-icons (`gen_goods.py` khối `BP_FIRST_CELL`); sau khi gộp phải chạy lại `python3 -I Tools/Jx2Gen/gen_goods.py`.
- Test: `Tests/EditMode/BaPheTests.cs`, `Tests/EditMode/BaPheHdTests.cs` (hoạt động ngoài thành, mục 10).
- Hoạt động ngoài thành: `Core/Data/BaPheHd.cs`, `Core/Sim/Game.BaPheHd.cs`, `Runtime/UI/HudBaPheHd.cs`; lệnh công khai `KtTakeWhy/KtTake`, `KtClaimWhy/KtClaim`, `KtCancelWhy/KtCancel`, `KtSkipWhy/KtSkip`, `KtTdSay`, `KtStealWhy/KtSteal(npc)`, `KtProgress`, `BpGxd`, `BpGxdAwardWhy/BpGxdAward`, `QdSpot`, `QdLeft`, `LdRecycleWhy/LdRecycle(item)`; Kim Cang Kinh ở ô 379 của atlas goods-icons (`gen_goods.py` khối `BPHD_FIRST_CELL`, ô 379 tới 399).
- Sim 64 giờ: không phái nào tới trùng sinh 5 nên hệ này không chạy trong sim.

## 10. Hoạt động thế lực ngoài thành (chủ dự án chốt 27/12/2026 làm như server)

Đọc `script/missions/yp/*` của server: mỗi thế lực có bản đồ riêng Thiên Long Tự (6000), Quỳnh Kết (6100), Hưng Khánh (6200), cộng Thất Lạc Nhai (6300) và Thiên Âm Thánh Địa (6400). Ba bản đồ thế lực của game là `jx6000`, `jx6100`, `jx6200` (bãi quái cấp 85 đã có). NPC đặt theo `yp_head.lua tPos`, đổi ra ô sim bằng `jx2world.cell_sim` rồi kéo về ô đi được, đi tới được từ điểm vào (test `ChoDungDiDuocTuDiemVao`).

### 10.1 Trí Đoạt Kinh Thư [S] (`dqh_npc.lua`, `cdz_npc.lua`, `award.lua yp_aw_giveAward_6`)

- Nhận ở người giao việc của thế lực mình, đứng ở bản đồ thế lực của mình: Đoạn Khinh Hầu (Thiên Long Tự), Đạt Tây Ông Tắc (Quỳnh Kết), Lý Đức Khánh (Hưng Khánh). Tốn 5 tinh lực. Người phe khác chỉ được chào "Ta giúp được gì cho đại hiệp?".
- Bản đồ đích rút ngẫu nhiên một trong hai bản đồ của hai phe kia. Ở đó có chín Người Truyền Đạo xếp lưới 3 × 3, ba người giữ Kim Cang Kinh (chín chọn ba).
- Hỏi đúng người: nhận 1 Kim Cang Kinh (khóa, chồng 3), 1% thêm Kim Lăng Tửu (game chưa có, nhật ký báo). Hỏi nhầm: người chơi mất nửa sinh lực đang có, hai quân sĩ của thế lực đó (Đại Lý Hoàng Tộc Quân Sĩ, Thổ Phồn Phiên Tăng, Tây Hạ Quân Sĩ: cấp 85, 60.000 sinh lực, công 1500–2000) hiện ra đánh 5 phút rồi biến mất; NPC kể tên những người kề bên (trên, dưới, phải, trái theo `find_neighbor`) và số sách họ giữ. Hạ quân sĩ được 200.000 kinh nghiệm JX2 quy theo cấp. Hỏi lại người đã hỏi thì "Chỗ của ta đã hết kinh thư để ngươi trộm rồi!".
- Đủ 3 quyển về trả: thu hết sách, thưởng theo số lần hỏi nhầm (StealingBooks_a…g, custom award 110 tới 116):

| Hỏi nhầm | Kinh nghiệm JX2 | Danh vọng thế lực | Lôi Viêm Thạch | Hào Hiệp Lệnh | Độ cống hiến |
|---|---|---|---|---|---|
| 0 | 10.000.000 | 20 | 4 | 4 | 40 |
| 1 | 5.000.000 | 20 | 4 | 3 | 40 |
| 2 | 4.000.000 | 20 | 3 | 2 | 30 |
| 3 | 3.000.000 | 20 | 3 | 1 | 30 |
| 4 | 2.000.000 | 10 | 2 | 0 | 20 |
| 5 | 1.000.000 | 10 | 2 | 0 | 0 |
| từ 6 | 500.000 | 10 | 1 | 0 | 0 |

- Không giới hạn lượt mỗi ngày: bộ đếm ngày của server có nhưng dòng tăng đã bị chú thích, nên chỉ tinh lực giới hạn [S].
- Hủy việc: xóa việc, thu Kim Cang Kinh, không trả tinh lực. Bỏ qua (khi chưa nhận việc): 3 Thiên Kiêu Lệnh và 5 tinh lực, thưởng mức hỏi nhầm 2 lần; server còn đòi thẻ tháng mà game không có **[Đ]**.
- Rời thế lực thì xóa việc đang làm và độ cống hiến như `dhx_talk_2_confirm`; Kim Cang Kinh đang có giữ nguyên.

### 10.2 Độ cống hiến thế lực và thưởng tuần [S] (`dhf_npc.lua`, `yp_head.lua yp_setValue(1)`, `yp_aw_giveAward_18`)

- Độ cống hiến cộng từ Trí Đoạt Kinh Thư và Quân Đoàn, về 0 khi sang tuần mới (tuần tính từ thứ Hai như `tf_GetWeekSequence(1, 0)`).
- Nhận thưởng mỗi tuần một lần ở người phát thưởng của thế lực mình: Đoàn Hòa Phong (Thiên Long Tự), Đô Tùng Cát Ngõa (Quỳnh Kết), Lý Kế Minh (Hưng Khánh). Thưởng theo mức cao nhất đạt được: 5.000 (80.000.000 kinh nghiệm JX2, 10 Hào Hiệp Lệnh, 50 Lôi Viêm Thạch), 2.100 (50.000.000, 5, 20), 1.500 (30.000.000, Hoàng Đàn Tiên Chủng, Kim Lăng Tửu chưa có), 1.200 (20.000.000, 10 Lôi Viêm Thạch), 900 (10.000.000, 10 Đổi Tiêu Lệnh chưa có).
- Server còn cho dùng Tơ Lụa Đại Lý, Da Lông Thổ Phồn, Châu Báu Tây Hạ (+10 cống hiến mỗi món, chỉ món của phe mình); ba món này chỉ ra từ Thánh vật truyền đạo, sách truyền đạo và trồng cây nên game chưa có.

### 10.3 Quân Đoàn [S] (`tls/hss/mm mission.lua callArmy, onNpcDeath, onNpcRemove, onTalk`)

- Mỗi ngày lúc 21:15 (đồng hồ game GMT+7) Quân Đoàn ra ở một bản đồ thế lực rút ngẫu nhiên, đứng 15 phút. Game rút bản đồ bằng hạt giống của ngày **[Đ]** (server `yp_ChooseArmy`). Chủ tướng: Trụ Trì Thiên Long Tự, Trụ Trì Hóa Sinh Tự, Tây Hạ Chinh Nam Tướng Quân (cấp 85, 20.000.000 sinh lực, công 3000–3500, chính xác 4000, né 1000, phòng ngoại 150 và 30%, nội 150 và 50%); hai phó tướng 1.000.000 sinh lực. Hạ chủ tướng được 200.000 kinh nghiệm JX2, phó tướng 50.000.
- Chủ tướng bị hạ: người chơi thuộc hai thế lực kia nhận 8.000.000 kinh nghiệm JX2, 1 Hào Hiệp Lệnh, 20 độ cống hiến; túi của chủ tướng cho 3 Thiên Kiêu Lệnh, 5 Hào Hiệp Lệnh, 10 Võ Lâm Minh Tín Vật (người thuộc thế lực của bản đồ không nhặt được).
- Hết 15 phút mà chủ tướng còn sống: người chơi thuộc thế lực của bản đồ đang có mặt ở bản đồ nhận cùng phần thưởng và túi quà tặng.
- Mỗi người một túi mỗi ngày. Server rải mười túi nằm 5 phút để nhặt; game cho túi vào thẳng hành trang người có mặt **[Đ]**.
- Thân Quân Đoàn chỉ có khi người chơi đứng ở bản đồ đó (rời bản đồ giữ máu đã mất); server cho đi tuần theo `tArmyMove`, game cho đứng ở chỗ ra **[Đ]**. Chỉ chạy trong game (App bật `QdOn`), sim và test tắt như boss Lan Hoa. Mở lại game sau khi Quân Đoàn đã xong thì không ra lại trong ngày.
- Bảng theo dõi hiện dòng Quân Đoàn khi đang đứng và người chơi đã vào thế lực, bấm thì Thần hành tới bản đồ rồi chạy tới chủ tướng.

### 10.4 Tách Linh Đồ ra Linh Thiết [S] (`settings/item/equip_recycle.txt` nhóm 1 tới 5)

- Ở Chủ tiệm vũ khí (vai thợ rèn, như tách Văn Sức), mỗi món Linh Đồ trong hành trang có nút tách: vũ khí Linh Đồ (20 mẫu của nhóm 1), Linh Đồ Mão 103/30235–30238, Y 100/30235–30238, Khố 101/30235–30246, Giới 102/30221–30222. Mỗi món ra 1 Linh Thiết không khóa (`gBind1` 0), không tốn tiền, không hỏi lại (`NeedCfm` 0).
- Linh Đồ trong game rơi từ Rương Bạc và Kim Rương Thái Nhất Tháp (nhóm `lingtu_tou`, `lingtu_yi`, `lingtu_ku`, Linh Đồ Giới; khoảng 3–4% mỗi lá).

### 10.5 Hoạt động server chưa dựng

Truyền đạo thụ nghiệp ở Điểm Củi Lửa (11:00, 17:00, 21:00: kinh nghiệm, Thánh vật, đọc Tàng Kiếm Bí Truyền Tâm Kinh và Bách Hiểu Sinh Bí Pháp cấp 99, nguồn Thư Biểu Dương 20% và 1%), vận tiêu, cướp tiêu, bảo hiểm tiêu, Tầm Bảo và Đoạt thư ở Thất Lạc Nhai, Tàng Bảo Đồ, Thiên Âm Thám Bí, diễn võ (`ywz`), tập kích (`slymg`). Thái Hư Cổ Thụ, Thần Du Chân Nhân và Ngọc Phách bị server đóng. Vì vậy **Võ Lâm Minh Thư Biểu Dương chưa có nguồn** trong game **[Đ: chờ chủ dự án chọn có dựng Truyền đạo không]**.

### 10.6 Giao diện, bảng Thế Giới

- Hộp thoại ba vai NPC mới ở `HudBaPheHd.cs`; nút tách Linh Đồ trong hộp thoại Chủ tiệm vũ khí; dòng theo dõi Trí Đoạt Kinh Thư (bấm thì tới Người Truyền Đạo chưa hỏi, đủ sách thì tới người giao việc) và Quân Đoàn.
- Thẻ "Thế Lực" ở tab Hoạt động của bảng Thế Giới (chủ dự án yêu cầu 27/12/2026; `QuestsPanel.TheLuc.cs`): thế lực đang ở và điều kiện gia nhập, Quân Đoàn (giờ, đường đi, nút Tới nơi tới chủ tướng qua `App.GoQuanDoan`, `Game.QdSpot`), Trí Đoạt Kinh Thư, tinh lực và túi Quân Đoàn hôm nay, độ cống hiến tuần; quà đọc từ `BaPheHd.KT_AWARD`, `QD_AWARD`, `QD_PACK`, `GX_AWARD`. Tranh đầu mượn tranh Chiến trường, lời dẫn và câu chữ tự viết ghi ở `giao-dien/the-gioi.md` mục 8 (Chưa chốt) cho agent thiết kế.
- Câu chữ agent code tự viết ghi ở `giao-dien/npc.md` mục 4 (Chưa chốt).
