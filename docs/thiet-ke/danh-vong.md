# Danh vọng ba phe: Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai

Chủ dự án giao ngày 26/12/2026: làm bản đầy đủ theo JX2 server, để mở đường Uẩn Linh cấp 4–7 (`thoi-trang.md` mục 8, 8a). Ba danh vọng này mở ba tiệm 3074–3076 (Tinh Hoa Uẩn Linh cấp 4–6 bằng vàng, uẩn linh cấp 7), là nguồn Tinh Hoa còn chạy trên server. Chỗ phải tự quyết thì chọn sát server và ghi **[Đ]**; ký hiệu **[S]** là đọc thẳng từ dữ liệu server, **[V]** là theo trang VNG.

Ghi chép làm việc và công cụ đọc server: `~/personal/lackiem-scratch-backup/danh-vong/`.

## 1. Dữ liệu server

Đường dẫn tính từ `~/personal/jx2offline_tuan/extract/server` (chữ Việt mã TCVN3, chữ Hán mã GBK).

| Tệp | Nội dung |
|---|---|
| `script/missions/yp/pop_ex.lua` | Ba NPC ở map 6300 Thất Lạc Nhai, menu (giới thiệu, nhiệm vụ ngày, nhiệm vụ tuần, cửa hàng 3074/3075/3076), danh vọng pop 3, 4, 5; bảng `tPopDailyTask`, `tPopWeeklyTask`; thưởng `_gtask_award` (+2.000 và mở danh vọng), `_gtask_award1` (+100); dùng vật phẩm 2/1/31052–31057 |
| `settings/gtask/gtask_main.txt` dòng 344–369 | 14 việc dẫn nhập (344–357, làm một lần) và 12 việc lặp (358–369, `Task_Flag` 1) |
| `settings/gtask/gtask_condition.txt` 30001, 30002, 30415–30433 | Cấp 80, việc trước đã xong, điều kiện xong từng việc (hạ quái, thu vật, gặp người) |
| `settings/gtask/gtask_prize.txt` 30525–30545 | 100.000 kinh nghiệm mỗi việc dẫn nhập, hàm thưởng danh vọng, vật phẩm của việc |
| `settings/gtask/gtask_dialog.txt` 344–357 | Lời giao, lời trả của việc dẫn nhập |
| `settings/trigger/kill.txt` 1393–1401 | Đếm hạ quái theo tên cho các việc hạ quái |
| `script/missions/yp/vn/server_start.lua` `Add_PopNpc`, `script/global/autoexec.lua` dòng 2922–2945 | Chỗ đứng NPC ở 6300 và 6400: Thiên Khải (1349, 3258), Đạp Vân (1413, 3252), Lâm Gia Thành (1342, 3121), Trư Tiểu Bạch (1331, 3131), Phong Tín Tử nở rộ (6300 1407, 3128), Thiên Âm ác Đồ (6400 1831, 3392), Đồng Mã Quán, Quách Tĩnh An, Viên Thông Đại Sư (6400), mười bụi Biện Lôi (6400 quanh 1850, 3490) |
| `script/task/npc/盛开的风信子.lua`, `萹蕾.lua` | Thu Phong Tín Tử (chờ random(15) giây mỗi bụi), Biện Lôi (random(30) giây) khi đang giữ việc |
| `script/task/item/竹笛.lua`, `特制的夜明珠.lua` | Hành Tiêu gọi Khâm Phạm Triều Đình (6400 1760, 3408), Dạ Minh Châu-Đặc chế gọi Kiều Dương (6400 1845, 3492), sống 15 phút |
| `settings/pop/pop_data.txt`, `pop_level.txt` | Pop 3, 4, 5 là Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai; bảng mức chung của engine 2.000/6.000/12.000/20.000/40.000 |
| `settings/item/equip_shop/equip_shop*.txt` 3074–3076 | Hàng của ba tiệm và điều kiện danh vọng (task 3327, 3328, 3329) |
| `settings/item/other.txt` 2/1/31043–31057 | Tên, lời dẫn, icon của vật phẩm việc và vật phẩm danh vọng |
| `script/biwudahui/tournament/item/item_box.lua` | `tFactionBox_Free`, `tBWDHBox_Free` (vật phẩm +10), bản trả Thiên Kiêu Lệnh (vật phẩm +100) |
| `settings/npcs.txt` | Mẫu NPC: `zongbiaotou_yuntianqi` (天王副帮主), `men6_fengyun_tayun` (素还真), `linjiacheng` (赵佶), `Tiểu Bạch trư (bố)` (小白公猪), `TXBJ_TYET`, `LSM_CTQF`, `LSM_QY` (杀手10, 800.000 sinh lực) |

Trang VNG: https://volam2.vnggames.com/cam-nang/tinh-nang-noi-bat/uan-linh-cap-7.html (ra mắt 16/04/2016 cùng uẩn linh cấp 7) và https://volam2.vnggames.com/tin-tuc/tinh-nang/cap-nhat-tang-phan-thuong-loi-dai-lien-server-1vs1.html (vật phẩm danh vọng, 21/04/2017).

## 2. Luật

### 2.1 Ba danh vọng

| Phe | Pop | Task (c.Mats) | NPC | Tiệm | Hàng cấp 7 |
|---|---|---|---|---|---|
| Thiên Hành Tiêu Cục | 3 | 3327 (`dv_3327`) | Thiên Khải-Tiêu Đầu | 3074 | Uẩn linh nón |
| Lục Phiến Môn | 4 | 3328 (`dv_3328`) | Đạp vân-Lục Phiến Môn | 3075 | Uẩn linh áo |
| Tụ Bảo Trai | 5 | 3329 (`dv_3329`) | Lâm Gia Thành-người giàu | 3076 | Uẩn linh quần |

- Ba số độc lập, không dính danh vọng chung (`c.Fame`) hay danh vọng Chiết Xung Xã **[S][V]**.
- **Mở**: chưa mở thì NPC chỉ nói "Hãy hoàn thành nhiệm vụ hướng dẫn danh vọng trước rồi quay lại!" **[S]**. Xong việc cuối của chuỗi dẫn nhập (348, 352, 357) thì mở và cộng 2.000 **[S]**. Cờ mở ở `c.Mats["dv_mo_<task>"]`.
- **Mức** (tên của `pop_ex.lua`): Sơ xuất mao lư (dưới 2.000), Bộc lộ tài năng (2.000), Danh tiếng thước khởi (6.000), Công danh lớn lao (13.000), Cựu phụ thịnh danh (24.000), Vạn người ngưỡng mộ (40.000), trần 40.000 **[V]**. Bảng chung của engine (`pop_level.txt`) ghi 12.000 và 20.000, nhưng mốc mở hàng của ba tiệm là 13.000 "Công danh lớn lao" và 24.000, khớp bảng VNG, nên game theo VNG và tiệm **[Đ]**.
- **Điều kiện**: cấp 80 (`gtask_condition` 30001) cho việc dẫn nhập đầu và mọi việc lặp **[S]**. VNG ghi thêm điều kiện đã vào một trong ba thế lực Đại Lý, Thổ Phồn, Tây Hạ; lúc làm game chưa có Thế Lực Ba Phe nên không đòi **[Đ]**. Thế Lực Ba Phe có từ 27/12/2026 ([the-luc-ba-phe.md](the-luc-ba-phe.md)) nhưng điều kiện này vẫn chưa bật, chờ chủ dự án hỏi lại.

### 2.2 Chuỗi dẫn nhập (làm một lần mỗi phe)

Mỗi việc có dấu "→" là việc trả ở người khác. Kinh nghiệm 100.000 (thưởng 30531) quy theo cấp như Boss thế giới (`WorldBoss.Xp`) **[S][Đ]**.

| Id | Tên | Giao → trả | Việc phải làm (server) | Bước trong game | Thưởng |
|---|---|---|---|---|---|
| 344 | Mới đến | Thiên Khải | Nhận rồi trả ngay | Không có bước | 100.000 kinh nghiệm |
| 345 | Đại diện tứ phương | Thiên Khải → Bách Hiểu Sinh | Báo tin cho trưởng lão Võ Lâm Minh | Không có bước, trả ở Võ Lâm Minh trưởng lão Bách Hiểu Sinh (Đại Lý phủ) | như trên |
| 346 | Hồi báo tiêu đầu | Bách Hiểu Sinh → Thiên Khải | Về báo | Không có bước | như trên |
| 347 | Giở thủ đoạn | Thiên Khải | Hạ Thiên Âm ác Đồ ở Thiên Âm Thánh Địa (229/212) | Thủ lĩnh Thiên Âm ác Đồ hiện ra ở Thiên Âm Thánh Địa **[Đ]** | như trên |
| 348 | Chỗ đứng | Thiên Khải | Nhận rồi trả | Không có bước | Mở danh vọng Thiên Hành Tiêu Cục, +2.000 |
| 349 | Thám thính | Đạp Vân → Bách Hiểu Sinh | Đi hỏi trưởng lão | Không có bước | 100.000 kinh nghiệm |
| 350 | Hồi báo | Bách Hiểu Sinh → Đạp Vân | Hạ 20 Thần Đàn Hộ Pháp ở Thất Lạc Nhai | Hạ 20 Thần Đàn Hộ Pháp (辰坛护法) ở Thất Lạc Nhai | như trên |
| 351 | Bắt giữ | Đạp Vân | Dùng Hành Tiêu ở Thiên Âm Thánh Địa (220/213), hạ Khâm Phạm Triều Đình | Thủ lĩnh Khâm Phạm Triều Đình hiện ra ở Thiên Âm Thánh Địa **[Đ]** | như trên |
| 352 | Tiếp tục | Đạp Vân | Nhận rồi trả | Không có bước | Mở danh vọng Lục Phiến Môn, +2.000 |
| 353 | Thiên lý tầm phương | Lâm Gia Thành | Hái 1 Phong Tín Tử nở rộ ở Thất Lạc Nhai | Điều tra 1 Phong Tín Tử nở rộ ở Thất Lạc Nhai **[Đ]** | 100.000 kinh nghiệm |
| 354 | Yêu thương | Lâm Gia Thành → Trư Tiểu Bạch | Thu 10 Biện Lôi ở Thiên Âm Thánh Địa, cho Trư Tiểu Bạch ăn | Điều tra 10 Biện Lôi ở Thiên Âm Thánh Địa, trả ở Trư Tiểu Bạch | như trên |
| 355 | Phục mệnh | Trư Tiểu Bạch → Lâm Gia Thành | Về báo | Không có bước | như trên |
| 356 | Dạ yến | Lâm Gia Thành | Lấy Dây Bầu (Hàng xóm Hàn Trí Nhượng, Biện Kinh), Quả Vải (Đại Chí Cường, Tuyền Châu), Thịt Lạp (Chu Uất Ly, Thành Đô) | Gặp ba người theo thứ tự đó **[Đ]** | như trên |
| 357 | Nước chảy đá mòn | Lâm Gia Thành | Nhận rồi trả | Không có bước | Mở danh vọng Tụ Bảo Trai, +2.000 |

Lời giao, lời trả chép nguyên `gtask_dialog.txt`; chỗ `<sex>` của server ghi "đại hiệp" **[Đ]**.

### 2.3 Việc lặp

Chỉ nhận được khi danh vọng phe đó đã mở **[S]**. Mỗi lần trả được 100 danh vọng phe đó **[S]**, không có kinh nghiệm, tiền.

| Id | Phe | Loại | Tên | Việc (server) | Bước trong game |
|---|---|---|---|---|---|
| 358 | Thiên Hành | Ngày | Tìm tiêu kỳ bị mất | Hạ 20 Lưu Vong ác Đồ ở Thất Lạc Nhai | Hạ 20 Lưu Vong ác Đồ (流亡恶徒) |
| 359 | Thiên Hành | Ngày | Báo bình an | Gặp Tiêu sư ở Biện Kinh | Gặp Tiêu sư (Biện Kinh) |
| 360 | Thiên Hành | Ngày | Thiên Hành Tiêu Cục-Uy tín | Nhận 3 Túi của khách mời, giao Đồng Mã Quán, Quách Tĩnh An, Viên Thông Đại Sư ở Thiên Âm Thánh Địa | Tới ba người đó ở Thiên Âm Thánh Địa **[Đ]** |
| 361 | Thiên Hành | Tuần | Thiên Hành Tiêu Cục-Đúng hẹn | Nhận Túi của Tiêu Thiên Hữu, giao Tiêu Thiên Hựu ở Bộ lạc Vương Kỳ | Tới Tiêu Thiên Hựu ở Bộ lạc Vương Kỳ **[Đ]** |
| 362 | Lục Phiến | Ngày | Tiêu diệt tận gốc (Hưng Khánh) | Hạ 20 Tinh Đàn Thuật Sĩ | Hạ 20 Tinh Đàn Thuật Sĩ (星坛术士) ở Hưng Khánh |
| 363 | Lục Phiến | Ngày | Tiêu diệt tận gốc (Quỳnh Kết) | Hạ 20 Nguyệt Đàn Thuật Sĩ | Hạ 20 Nguyệt Đàn Thuật Sĩ (月坛术士) ở Quỳnh Kết |
| 364 | Lục Phiến | Ngày | Tiêu diệt tận gốc (Thiên Long Tự) | Hạ 20 Bạch Linh Tự Tăng Nhân | Hạ 20 Bạch Linh Tự Tăng Nhân (白灵寺僧人) ở Thiên Long Tự |
| 365 | Lục Phiến | Tuần | Thiên lý truy hung | Dùng Dạ Minh Châu-Đặc chế ở Thiên Âm Thánh Địa, hạ Kiều Dương | Thủ lĩnh Kiều Dương hiện ra ở Thiên Âm Thánh Địa **[Đ]** |
| 366 | Tụ Bảo | Ngày | Mỗi ngày một đóa hoa | Hái 1 Phong Tín Tử nở rộ ở Thất Lạc Nhai | Điều tra 1 Phong Tín Tử nở rộ |
| 367 | Tụ Bảo | Ngày | Thức ăn của Trư Tiểu Bạch | Thu 10 Biện Lôi ở Thiên Âm Thánh Địa | Điều tra 10 Biện Lôi |
| 368 | Tụ Bảo | Ngày | Dạ yến phong phú | Lấy Dây Bầu, Quả Vải, Thịt Lạp ở ba thành | Gặp ba người như 356 |
| 369 | Tụ Bảo | Tuần | Công tử nổi giận | Hạ 20 Nhật Đàn Hộ Pháp ở Thất Lạc Nhai | Hạ 20 Nhật Đàn Hộ Pháp (日坛护法) |

- **Việc ngày**: mỗi việc một lần mỗi ngày (bit riêng trong task 3412), qua 00:00 giờ Việt Nam thì nhận lại được **[S]**. Việc đang giữ qua đêm vẫn trả được, tính cho ngày trả. VNG viết "chỉ có làm 1 nhiệm vụ/ngày", câu này mơ hồ; game theo script (ba việc, mỗi việc một lần) **[S]**.
- **Việc tuần**: nhận, trả lặp lại tới 10 lần mỗi tuần (đếm 4 bit trong task 3412), sang tuần thì đếm lại **[S][V]**. Tuần tính như Năng động (`NangDong.WeekOf`).
- Mỗi phe tối đa 300 danh vọng mỗi ngày và 1.000 mỗi tuần từ việc, tức 3.100 mỗi tuần: từ lúc mở (2.000) tới 13.000 (uẩn linh cấp 7 giá cao) khoảng 3,5 tuần, tới 24.000 khoảng 7 tuần, tới 40.000 khoảng 12 tuần.
- Tiến độ ở `c.Mats`: `dv_ngay_<id>` (ngày đã trả), `dv_tuan_<id>` (tuần), `dv_tuan_n_<id>` (số lần trong tuần). Việc đang giữ nằm ở `c.Quests` như mọi nhiệm vụ.

### 2.4 Vật phẩm danh vọng

| Vật phẩm | Mã | Dùng | Nguồn server | Game |
|---|---|---|---|---|
| Lệnh Kỳ Tiêu Cục | 2/1/31052 | +100 Thiên Hành | Rương Đại Hội Tỷ Võ, Rương Phong Thưởng Sư Môn bản trả Thiên Kiêu Lệnh | Chờ (game chưa có rương trả phí này) |
| Lệnh Bài Lục Phiến Môn | 2/1/31053 | +100 Lục Phiến | như trên | Chờ |
| Tín Vật Tụ Bảo Trai | 2/1/31054 | +100 Tụ Bảo | như trên | Bảng quay Tụ Bảo Trai **[Đ]** (từ 29/12/2026, [tu-bao-trai.md](tu-bao-trai.md) mục 3: trọng số miễn phí 100, trả phí 500) |
| Độn Kiếm Tiêu Sư | 2/1/31055 | +10 Thiên Hành | Rương miễn phí (`tFactionBox_Free` 3 cái, nặng 400; `tBWDHBox_Free` 1 cái) | Túi cao thủ Boss sư môn **[Đ]** |
| Mật Thư Lục Phiến Môn | 2/1/31056 | +10 Lục Phiến | như trên | như trên |
| Hàng hóa bị mất | 2/1/31057 | +10 Tụ Bảo | như trên | Túi cao thủ Boss sư môn **[Đ]**; bảng quay Tụ Bảo Trai **[Đ]** (từ 29/12/2026, trọng số miễn phí 3.000, trả phí 4.000) |

- Dùng ở Túi đồ, phải mở danh vọng phe đó trước, không thì báo "Hãy mở <danh vọng> rồi dùng vật phẩm này" **[S]**. Món hàng xếp chồng trong `c.Mats`, tên và lời dẫn của `other.txt`, icon tranh lớn a0 của client.
- **[Đ] Túi cao thủ Boss sư môn**: game đã coi Túi cao thủ là "Sư môn phong thưởng bảo rương" của Đại Hội Tỷ Võ khi đặt Vé Tiếu Y Vàng (`ThoiTrang.VE_BSM`: Bạc × 245/1000). Theo cùng cách, mỗi lần mở túi gieo thêm một lần (RNG riêng): mỗi loại +10 có xác suất Bạc × 400/1000 = 1,2%, ra 3 cái khóa.
- **[Đ] Tụ Bảo Trai** (chủ dự án chốt 29/12/2026, [tu-bao-trai.md](tu-bao-trai.md)): Tín Vật Tụ Bảo Trai và Hàng hóa bị mất là hai dòng thêm của bảng quay ở Chủ thương hội; ngoài ra mỗi lượt quay cộng thẳng danh vọng Tụ Bảo Trai, 5 khi quay bằng Huyền Thạch, 10 khi quay bằng Thiên Kiêu Lệnh, chỉ khi danh vọng đã mở (chưa mở thì vẫn quay được, nhật ký nhắc làm chuỗi dẫn nhập ở Lâm Gia Thành). Lượng này không tính vào 300 mỗi ngày, 1.000 mỗi tuần của việc lặp; trần 40.000 vẫn giữ. Quay không tự mở danh vọng.

### 2.5 Tiệm 3074–3076

- Hàng đã sinh ở V7b (`ThoiTrangData.UL_SHOPS`, thẻ Uẩn Linh của Tủ áo, mục Danh vọng): Tinh Hoa cấp 4 (40 vàng, từ 2.000), cấp 5 (160 vàng từ 2.000 hay 120 vàng từ 6.000), cấp 6 (1.200 vàng từ 6.000 hay 900 vàng từ 13.000), 16 uẩn linh cấp 7 (100 Huân chương anh hùng, 100 Hào Hiệp Lệnh, 3.200 vàng từ 13.000; hay 75, 75, 2.400 vàng từ 24.000) **[S]**. Món mua về khóa.
- Có danh vọng thì hàng tự mở (`Game.TtFame` đọc `c.Mats["dv_<task>"]`). Mua ở Tủ áo như các tiệm uẩn linh khác, không cần đứng gần NPC (V7b **[Đ]**); NPC phe có nút Cửa hàng mở đúng mục đó.
- Bộ ngoại trang Khổng Tước Minh Vương (nón ở 3074, áo 3075, quần 3076; 25 Huân chương và 25 Hào Hiệp Lệnh, từ 40.000, hạn 720 giờ) chưa bày: thuộc phần Thời trang, game có mảnh dáng 1, 3 (109_929, 109_931…). Ghi ở mục 7.

## 3. Các điểm đã chốt [Đ]

1. **NPC đứng ở Đại Lý phủ** (jx400, thành gần Thất Lạc Nhai): Thiên Khải-Tiêu Đầu, Đạp vân-Lục Phiến Môn, Lâm Gia Thành-người giàu, Trư Tiểu Bạch. Tiền lệ: hai NPC Văn Sức của Võ Lâm Minh (map có quái) đứng ở Đại Lý phủ (`VanSuc.NPC_MAP`). Bách Hiểu Sinh của việc 345, 346, 349, 350 là Võ Lâm Minh trưởng lão Bách Hiểu Sinh đã có ở Đại Lý phủ.
2. **Người ở Thiên Âm Thánh Địa và Bộ lạc Vương Kỳ** (Đồng Mã Quán, Quách Tĩnh An, Viên Thông Đại Sư, Tiêu Thiên Hựu) không dựng thành NPC: việc giao gói hàng là bước "tới nơi" mang tên người đó trên map của họ. Gói hàng không thành món hàng.
3. **Quái gọi bằng vật phẩm** (Khâm Phạm Triều Đình, Kiều Dương) và Thiên Âm ác Đồ là thủ lĩnh hiện ra khi tới gần chỗ của bước ở Thiên Âm Thánh Địa (map không có bãi quái), khuôn Thiên Âm Thích Khách (`jxm_2261`, mang đúng model 杀手10 của ba mẫu server), cấp nhân vật + 2. Không có vật phẩm Hành Tiêu, Dạ Minh Châu.
4. **Thu vật** (Phong Tín Tử nở rộ, Biện Lôi) là vật điều tra trên map, đứng sát một giây là thu; không mô phỏng thời gian chờ mọc lại của bụi.
5. **Dạ yến** gặp ba người theo thứ tự Biện Kinh, Tuyền Châu, Thành Đô (server nhận theo thứ tự nào cũng được).
6. **Mốc mức** theo VNG và tiệm (13.000, 24.000), trần 40.000; không theo bảng engine 12.000, 20.000.
7. **Không đòi vào Thế Lực Ba Phe** (lúc làm game chưa có hệ đó; có từ 27/12/2026 nhưng chưa bật điều kiện); điều kiện chỉ là cấp 80 như gtask.
8. **Vật phẩm +10** ở Túi cao thủ Boss sư môn (mục 2.4); vật phẩm +100 chờ.
9. **Auto**: công tắc `BotCfg.DvJobs` (mặc định bật như `SectJobs`); chỉ chạy ở chế độ tự làm việc (`AutoQuest`, sim) như sư môn.
10. **Kinh nghiệm** của việc dẫn nhập quy theo `WorldBoss.Xp`; việc lặp không có kinh nghiệm như server.

## 4. Giao diện

- **Hội thoại NPC phe** (tấm NPC, `Hud`, vai `danhvong`): lời chào của server (`pop_ex.lua` `tInfo`), dòng mức hiện tại "(Hiện tại <danh vọng> là <mức> cấp)", nút Giới thiệu (lời `pop_info_msg`), nút Cửa hàng (mở Tủ áo, thẻ Uẩn Linh, mục Danh vọng). Việc dẫn nhập, việc ngày, việc tuần hiện bằng hàng việc chung của tấm NPC (Nhận việc, Trả việc). Dòng tuần ghi số lần đã làm "(n/10)".
- **Bảng Nhân vật**, khối "Danh vọng, sư môn, công trạng": thêm ba hàng điểm cho ba phe (nhãn tên phe, tên mức, số, mốc kế); phe chưa mở ghi "Chưa mở".
- **Thẻ Uẩn Linh của Tủ áo**, mục Danh vọng: thay câu "game chưa có ba danh vọng này" bằng số danh vọng ba phe đang có.
- **Túi đồ**: sáu vật phẩm danh vọng có nút Dùng.
- Nút theo `nut-kiem-hiep` (ấn icon qua `UiIcons`). Câu chữ game tự viết (không có trong server) ghi ở mục 7 và prompt `giao-dien/prompt-danh-vong.md` cho agent thiết kế.

## 5. Auto

- `BotCfg.DvJobs` bật thì auto coi việc danh vọng như việc chính: nhận chuỗi dẫn nhập ở NPC phe khi đủ cấp 80, ba việc ngày và việc tuần khi phe đã mở, chỉ khi mọi bước đánh quái vừa sức (bãi không quá cấp auto dám đánh); việc làm mãi không nhích thì bỏ trong phiên như việc thế giới.
- Thủ lĩnh ở map không có bãi (Thiên Âm Thánh Địa) auto đánh được: bỏ điều kiện "có bãi của khuôn quái" cho bước thủ lĩnh ở map không có bãi nào.
- Auto dùng vật phẩm danh vọng khi phe đã mở.

## 6. Save và sim

- Không tăng `SAVE_V`: mọi số ở `c.Mats` (danh vọng `dv_<task>`, cờ mở `dv_mo_<task>`, ngày, tuần, số lần của việc lặp), việc đang giữ ở `c.Quests`, việc dẫn nhập đã xong ở `c.Qdone` như mọi nhiệm vụ.
- Sim 64 giờ không chạm cấp 80 (các phái dừng ở cấp 38–43), nên auto không làm việc danh vọng. NPC mới ở Đại Lý phủ không vào danh sách người nhận thư của việc sư môn, để chuỗi ngẫu nhiên của sim giữ nguyên.

## 7. Chưa chốt

- Vật phẩm danh vọng +100 (Lệnh Kỳ Tiêu Cục, Lệnh Bài Lục Phiến Môn): nguồn server là rương trả 10 Thiên Kiêu Lệnh của Đại Hội Tỷ Võ, Lôi Đài liên server 1vs1; game chưa có. Tín Vật Tụ Bảo Trai có nguồn ở bảng quay Tụ Bảo Trai từ 29/12/2026.
- Bộ Khổng Tước Minh Vương ở ba tiệm (40.000 danh vọng): chờ phần Thời trang thêm loại hàng ngoại trang vào `UL_SHOPS`.
- Uẩn linh cấp 8 (tiệm Long Môn 3115) vẫn không có nguồn.
- Nguồn Tinh Hoa khác trên server và VNG (Khiêu Chiến Lệnh, code Thái Nhất Lệnh, sự kiện Thánh Hỏa Đàn, đua top) là sự kiện, không làm.
- ~~Model NPC theo NpcResType của mẫu server~~: xong ở vòng D4, cả bốn NPC dùng đúng model của mẫu server (mục 9).
- Câu chữ game tự viết: dòng "Chưa mở" ở bảng Nhân vật, nhãn nút Giới thiệu, Cửa hàng, dòng đếm tuần, câu ở mục Danh vọng của Tủ áo. Chờ agent thiết kế (prompt `giao-dien/prompt-danh-vong.md`).

## 8. Lộ trình

| Vòng | Nội dung |
|---|---|
| D0 | Tài liệu này, cập nhật `thoi-trang.md` |
| D1 | Dữ liệu và lệnh: `Data/DanhVong.cs` (ba phe, mức, NPC, 26 việc), `Sim/Game.DanhVong.cs` (đọc, cộng, mở danh vọng, nhận, trả việc lặp, dùng vật phẩm), móc vào `Game.CanAccept`, `Game.TurnIn`, `Quests`, `World.NPCS`; tiệm 3074–3076 tự mở; test |
| D2 | Giao diện: tấm NPC phe, bảng Nhân vật, Tủ áo, sáu vật phẩm danh vọng (món hàng, icon), Túi cao thủ ra vật phẩm +10; prompt cho agent thiết kế |
| D3 | Auto (`DvJobs`), thủ lĩnh ở map không bãi; test auto; sim 7 giờ và 64 giờ trước, sau |
| D4 | Model Thiên Khải (天王副帮主, khóa `passby_023_023a_023b`) và Trư Tiểu Bạch (小白公猪, `enemy\222`): thêm hai kiểu hiển thị vào danh sách nhập của `gen_npcs.py` (như `PETS`), chạy lại, rồi nhập bằng `Tools/WebBuild/unity-bw.sh … -executeMethod LacKiem.EditorTools.Jx2NpcImport.Import -jx2npc-keys <khóa>` ở bản sao LacKiem-b theo luật RAM; đổi `Look.Model` trong `DanhVong.NPCS`. Xong (mục 9) |

## 9. Trạng thái

- D0 tài liệu (88ee306), D1 dữ liệu, lệnh, nhiệm vụ, vật phẩm, nguồn ở Túi cao thủ (a74da39): `Data/DanhVong.cs`, `Sim/Game.DanhVong.cs`, test `DanhVongTests`; icon sáu vật phẩm ở ô 125–129 của atlas goods-icons (`gen_goods.py`), Tín Vật Tụ Bảo Trai chung ô 70.
- D2 giao diện: tấm NPC phe (`HudDanhVong.cs`, vai `danhvong`: lời chào, mức, tình trạng việc ngày và tuần như `pop_get_state`, nút giới thiệu, nút Cửa hàng mở Tủ áo đúng mục), ba hàng danh vọng phe ở bảng Nhân vật (chạm thì hiện bảng mức), quà của việc danh vọng ở bảng Thế Giới (kinh nghiệm, danh vọng phe), câu mục Danh vọng ở Tủ áo; prompt `giao-dien/prompt-danh-vong.md`. Chưa chụp DevShot (chưa mở Unity).
- D2 đã push ở 1a9660a.
- D3 auto: `BotCfg.DvJobs` (mặc định bật, save cũ không có công tắc thì bật như `SectJobs`); `Bot.Wanted` chặn việc danh vọng khi tắt, `TownQuest` nhận việc danh vọng (không nằm trong `Quests.QUESTS`) khi đang ở thành hay hết việc ngoài bãi, chỉ việc vừa sức (`DataOk`, `FitsNow`); thủ lĩnh ở map không có bãi quái đánh được (`QuestGoalNow`, `DataOk`, `FitsNow`); việc danh vọng mãi không nhích thì bỏ trong phiên như việc thế giới (`WatchSide`); auto dùng vật phẩm danh vọng khi phe đã mở. Test `DanhVongTests.AutoLamViecDanhVong`: auto cấp 90 tự làm chuỗi Thiên Hành Tiêu Cục (gồm thủ lĩnh ở Thiên Âm Thánh Địa) và việc ngày Báo bình an; tắt công tắc thì không nhận. Nhân vật thử không đồ chết trước Thiên Âm ác Đồ cấp 92 và cả quái cấp 85 của Thất Lạc Nhai, auto lui về bãi dễ hơn như thường: độ khó để nguyên. Khuôn thủ lĩnh đổi sang Thiên Âm Thích Khách (model 杀手10 của server), Lâm Gia Thành dùng đúng model 赵佶, Thiên Khải dùng 天王帮主 cùng lưới (tới vòng D4).
- D4 model (9d8d59c): `gen_npcs.py` thêm `DV_THIENKHAI` (天王副帮主, khóa `passby_023_023a_023b`: lưới passby 023a, texture 023b, tỉ lệ 60) và `DV_TRUTIEUBACH` (小白公猪, khóa `enemy_222_222_222a`, tỉ lệ 80) vào danh sách `PETS`, gói của map 400 (`PET_MAP`); `DanhVong.NPCS` trỏ `Look.Model` vào hai hằng này (`Look.Scale` giữ nguyên để sim không đổi). Đã nhập trong Unity (thư mục `Art/Jx2/npc/<khóa>` và hai texture, không lên git). DevShot ở Đại Lý phủ: Thiên Khải là người vạm vỡ đội mũ sừng, Trư Tiểu Bạch là heo trắng khoác yên tím, đúng hình client.

## 10. Danh vọng chung: cổng học võ công cấp 55, 80

Mục này nói về danh vọng chung (`c.Fame`, 声望 của server), không phải ba danh vọng phe ở trên. Chủ dự án bật ngày 28/12/2026, theo server.

- **Luật server [S]**: bảng `SKILLS` của mỗi sư phụ (`script/<khu>/<phái>/npc/<sư phụ>.lua`) có cột 4 ở mỗi mốc cấp chiêu (chú thích ghi "门派贡献度" nhưng hàm kiểm dùng làm danh vọng). `canlearnskill` ở `script/global/技能树操作.lua` dòng 47 so `GetReputation()` với số nội suy ở cấp chiêu sắp học (`LinearValue(cấp + 1, 4, …)`): xét danh vọng chung, ở mọi lần học và lên cấp, chỉ so chứ không trừ (`yeslearn` chỉ trừ kinh nghiệm và tiền). Thiếu thì sư phụ nói "Ngươi chưa đủ điểm danh vọng để học võ công mới, hãy đi làm nhiệm vụ để tích lũy điểm danh vọng!".
- **Số [S]**: cả 14 võ công cấp 55 có cột 4 là 3.000 ở mọi mốc; cả 21 võ công cấp 80 (trấn phái) là 10.000. Chiêu thường đòi 30 tới 1.200 (ví dụ Võ Đang Đạo Gia: Lưu Quang Kiếm Pháp 60, Vô Ngã Tâm Pháp 100, Ngự Kiếm Quyết 600, Thái Ất Tam Thanh Kiếm 1.000); các phái làm sau (Côn Lôn, Minh Giáo, Thúy Yên) có võ công cấp 50 đòi 700 hay 1.200. Nhậm Hiệp không có script sư phụ trong bản server này.
- **Game**: `Points.FameNeed` ở thế giới JX2 trả 3.000 cho chiêu có cấp học 55 (`SkillDef.Unlock`), 10.000 cho chiêu cấp 80, 0 cho chiêu khác, chiêu mật tịch và kỹ năng huyệt Kinh mạch. Số đặt ở `Points.JX2_FAME_55`, `JX2_FAME_80`. Nhậm Hiệp: Thiên Ảnh Tuyệt Sát (cấp 80) đòi 10.000 như mọi võ công cấp 80; Yên Vũ Mê Li (ghi "võ công cấp 55" ở mô tả nhưng cấp học đoán là 50) chưa đòi. Chiêu thường: bảng cột danh vọng của server đã có ở vòng A11 (28/12/2026, `Data/SkillFameJx2.cs`) nhưng cờ `SkillFameJx2.ON` còn tắt, chờ sim 64 giờ kiểm auto không kẹt chiêu (`docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md` mục 3).
- `Game.LearnWhy` trả `"fame"`, `Game.FameWhy` cho câu "Cần 3.000 danh vọng, đang có 455."; bảng Võ công hiện ô "D.Vọng 3.000" ở dòng Yêu cầu (đỏ khi chưa đủ) và câu thiếu danh vọng cạnh nút Học. Đang Thử võ công thì không xét. Danh vọng không bị trừ khi học.
- **Save cũ**: chiêu đã học giữ nguyên cấp, không thu hồi, vẫn dùng được; chỉ lên cấp tiếp mới cần đủ danh vọng (như server xét ở mọi cấp). Không đổi hình dạng save.
- **Auto**: `Bot.SkillUpNew` bỏ qua chiêu có `LearnWhy` khác null, nên thiếu danh vọng thì bỏ qua như thiếu cấp, thiếu chiêu trước.
- **Sim (28/12/2026)**: sim 64 giờ trùng từng byte với bản trước (bỏ cột thời gian chạy thật), vì không phái nào học tới võ công cấp 55 trong 64 giờ: Thúy Yên lên cấp 55 nhưng võ công tương ứng của Thúy Yên, Côn Lôn, Minh Giáo mở ở cấp 50 nên không bị cổng; Ngũ Độc dừng ở cấp 52. Chạy thêm Ngũ Độc 110 giờ: không có cổng thì học Thi Liệt Ma Công ở cấp 55 (tung 2.715 lần), có cổng thì không học được (danh vọng 540); cấp 60 lúc 80,81 giờ thay vì 80,50 giờ (chậm 0,31 giờ), cuối giờ 110 cấp 69 thay vì 68, chết 19 lần thay vì 17. Mọi phái sẽ kẹt võ công cấp 55 tới khi có đủ các chuỗi nhiệm vụ cho danh vọng.
- **Nguồn danh vọng** hiện có tới cấp 55 khoảng 450 từ 23 việc JX2 cộng sư môn, trồng cây, năng động; sim 64 giờ kết thúc ở 370 tới 510 danh vọng. Các chuỗi thiếu (khoảng 3.400 ở server) làm theo nghiên cứu ở `nhiem-vu-jx2.md` mục 5, nền ở mục 6 của tài liệu đó.

