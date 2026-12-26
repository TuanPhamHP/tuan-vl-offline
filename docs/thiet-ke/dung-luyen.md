# Dung Luyện

Thiết kế ngày 27/12/2026 theo yêu cầu của chủ dự án "phát triển đầy đủ tính năng Kinh mạch và Dung Luyện". Bản tra cứu có nguồn từng số: `~/personal/jx2-combat-formula/research/dung-luyen/dung-luyen.md` cùng `cap-vi-tri.tsv`, `bac-vi-tri.tsv`, `nguyen-lieu.tsv`, `doi-chien-cuong.tsv`, `tranh-dung-luyen.png`.

Ký hiệu [Đ] là quyết định của agent trong đợt làm không hỏi, theo lệnh "luôn ưu tiên thông tin sát với JX2 server nguyên bản". Chỗ nào server không có thì theo client mới và ghi rõ.

## 1. Dung Luyện là gì

Chữ này chỉ hai thứ, không liên quan Kinh mạch hay chân khí:

1. **Dung Luyện Thạch** (2,1,31063) có trên server: Ngự Các bán 200 Xu, công dụng duy nhất là đổi vũ khí Chiến Cuồng lên Hào Hiệp ở Thợ rèn Lưu (Tương Dương).
2. **Hệ Dung Luyện** (熔炼系统, trong code client gọi là Artifact) chỉ có ở client mới `update_c`. Server offline thiếu script và bảng, nhưng script giao diện client ghi "server có một bản code y hệt", nên luật dựng lại được từ bảng client. Hệ này nâng cấp **vị trí** trên người (không nâng món đồ): đổ nguyên liệu lấy kinh nghiệm, lên cấp vị trí, mỗi 10 cấp tăng bậc một lần, thuộc tính theo cấp chỉ có hiệu lực khi vị trí đó đang mặc đồ.

Chủ dự án yêu cầu làm đầy đủ nên làm cả hai [Đ]; phần 2 ghi nguồn là client.

## 2. Đổi Chiến Cuồng lên Hào Hiệp (theo server)

- Ngự Các, trang Kỳ Trân Các: Dung Luyện Thạch 200 Xu (`ib.txt:79`).
- Học trò Thợ rèn Lưu (Tương Dương), cùng chỗ các công thức nâng đồ khác của game [Đ; server đặt ở Shop Huyền Tinh của Thợ rèn Lưu], công thức `hh`: mỗi dòng nộp 1 vũ khí Chiến Cuồng đúng loại, 25 Dung Luyện Thạch, 1 Vẩy Kỳ Lân, 3 Thiên Môn Kim Lệnh, 2 Thiên Cang Lệnh, nhận 1 vũ khí Hào Hiệp cùng loại, khóa. Cường hóa từ +12 trở lên còn +7, dưới +12 về 0 (`enhance_reduce_s`). Hào Hiệp giữ sát thương của Chiến Cuồng, đòi cấp 99, không thuộc bộ.
- Điều kiện mở mục: cấp quy đổi ≥ 590, tức trùng sinh 5 lần và cấp 90 theo cách quy "n chuyển là trùng sinh n lần" chủ dự án chốt cho Kinh mạch [Đ]; bỏ gtask 380 vì game chưa có chuỗi đó [Đ].
- Vẩy Kỳ Lân (2,1,31064) trên server chỉ rơi từ hai boss sự kiện tháng 6/2016 (Hỏa Kỳ Lân Con ở Vũ Lăng Sơn, Thần Thú Hỏa Kỳ Lân ở Linh Bảo Sơn). Game đã có món này (`vay_ky_lan`) trong bảng thưởng boss thế giới (`Data/WorldBoss.cs`), nên dùng nguồn đó, không thêm nguồn mới.

## 3. Hệ Dung Luyện (theo client mới)

### 3.1 Vị trí và điều kiện

- Tám vị trí, client mới chỉ mở bốn: Đầu, Y phục, Hạ y, Vũ khí. Game mở đúng bốn vị trí này [Đ]. Trang sức, Giày, Phi Phong, Huy Hiệu có bảng kinh nghiệm nhưng không có nguyên liệu và thuộc tính, nên để đóng.
- Mở khi cấp quy đổi ≥ 990 và đã vào phái (script `OnOpen`). Quy theo cách chủ dự án chốt cho Kinh mạch: **trùng sinh 9 lần và cấp 90** [Đ]. Chữ hướng dẫn client ghi "cấp ≥ 100" nhưng script là luật chạy.
- Không cần NPC: nút mở ở bảng Nhân vật như client.
- Luật khóa rương bằng mật khẩu của bản online bỏ [Đ].

### 3.2 Cấp, kinh nghiệm, bậc

- Cấp vị trí 0 tới 200, kinh nghiệm tính riêng cho từng cấp. Kinh nghiệm cần lặp theo chu kỳ 50 cấp (bảng `artifact_exp.txt`); tổng một chu kỳ: Đầu 1.860.000, Y phục 2.325.000, Hạ y và Vũ khí 2.790.000.
- Bậc b cho lên tới cấp 10 × (b + 1). Chạm cấp tối đa của bậc thì phải tăng bậc mới đổ tiếp; kinh nghiệm thừa khi chạm trần bị mất, món thừa không bị trừ.
- Tăng bậc luôn thành công, tốn ba loại đá (giống nhau ở bốn vị trí):

| Từ bậc | Cấp tối đa | Vật liệu |
|---|---|---|
| 0 → 1 | 10 → 20 | 100 Huỳnh Thạch, 100 Hổ Nhãn Thạch, 100 Thiên Thanh Thạch |
| 1 → 2 | 20 → 30 | 200 Hổ Nhãn Thạch, 200 Thiên Thanh Thạch, 200 Lục Tùng Thạch |
| 2 → 3 | 30 → 40 | 300 Thiên Thanh Thạch, 300 Lục Tùng Thạch, 300 món 2,102,279 |
| 3 → 4 | 40 → 50 | 400 Lục Tùng Thạch, 400 món 2,102,279, 400 món 2,102,367 |

- **Trần cấp 50 (bậc 4)** [Đ]: bảng client không có vật liệu tăng bậc 4 → 5, và bản VNG chạy thật từng dừng ở cấp 50 (bài máy chủ Chiến Long trên CellphoneS 01/07/2026 ghi VNG nâng trần từ 50 lên 80). Dữ liệu sinh đủ 200 cấp để mở trần chỉ cần đổi hằng `DungLuyen.MAX_RANK`.

### 3.3 Nguyên liệu kinh nghiệm

Mỗi vị trí ba món cho 1, 5, 10 kinh nghiệm mỗi cái, dùng cho bậc 0 tới 4:

| Vị trí | 1 kinh nghiệm | 5 | 10 |
|---|---|---|---|
| Đầu | Mảnh Hoàng Đồng (2,102,263) | Hoàng Đồng (264) | Tinh Hoa Hoàng Đồng (265) |
| Y phục | Bạch Ngân Khoáng (266) | Bạch Ngân (267) | Tinh Hoa Bạch Ngân (268) |
| Hạ y | Mảnh Hoàng Ngọc (269) | Hoàng Ngọc (270) | Tinh Hoa Hoàng Ngọc (271) |
| Vũ khí | Sinh Thiết Khoáng (272) | Sinh Thiết (273) | Tinh Hoa Sinh Thiết (274) |

- **Dung luyện một vị trí**: chọn món của vị trí, dùng `min(số món có, ⌈kinh nghiệm còn thiếu tới cấp tối đa của bậc / kinh nghiệm mỗi món⌉)` món; tự lên nhiều cấp trong một lần; không tốn tiền, không thất bại.
- **Luyện nhanh**: mọi vị trí chưa chạm trần của bậc lấy mọi nguyên liệu hợp trong túi, món khóa trước rồi món không khóa, theo thứ tự 1, 5, 10 kinh nghiệm, tới khi đủ tới cấp tối đa của bậc.

### 3.4 Thuộc tính

Hai thuộc tính mỗi vị trí, trị đọc thẳng từ bảng client (`cap-vi-tri.tsv`), chỉ cộng khi ô đó đang mặc đồ:

| Vị trí | Thuộc tính 1 | Cấp 10 / 50 | Thuộc tính 2 | Cấp 10 / 50 |
|---|---|---|---|---|
| Đầu | Đỡ đòn | 10 / 100 | Sinh lực | 2.000 / 10.000 |
| Y phục | Điểm vô cụ | 40 / 400 | Phòng ngoại công | 50 / 250 |
| Hạ y | Giảm sát thương bạo kích | 50 / 500 | Sinh lực | 2.000 / 10.000 |
| Vũ khí | Ngự thủ | 10 / 100 | Nội phòng | 50 / 250 |

- Sinh lực, phòng ngoại, nội phòng quy sang chỉ số game như dòng đồ cùng magic. Điểm vô cụ và giảm sát thương bạo kích quy như cách game đã quy các magic này ở châu Thương Hải, Văn Sức.
- Đỡ đòn (`state_defend_block_add`) và ngự thủ (`state_parry_damage`): engine server lẫn game chưa có, in kèm "chưa có tác dụng" [Đ], như các dòng Kinh mạch chưa có cơ chế.

### 3.5 Nguồn nguyên liệu

Nguồn duy nhất trong dữ liệu là ba nhóm thưởng Ly Đảo của client mới (miễn phí thường, miễn phí anh hùng, trả phí). Server và client đều không có script phó bản Ly Đảo, nên không biết mỗi lượt rút mấy lần. Game đã có map Bí Cảnh Ly Đảo (`jx5605`) nhưng chưa có phó bản.

Vòng này [Đ, tạm]: mỗi lần nộp việc ngày Lương Sơn hay Địa Huyền Cung (cùng chỗ nhận chân khí Kinh mạch) được một lần rút phần Dung Luyện của nhóm "Thưởng miễn phí Ly Đảo (Thường)" với đúng trọng số client (80% của nhóm; 20% còn lại là món ngoài hệ nên lần rút đó không ra gì), khi nhân vật đã mở Dung Luyện. RNG riêng. Đây là cách gắn nhóm thưởng vào phó bản sẵn có, không tự đặt số lượng mới. Nhóm trả phí chưa có giá Xu nên chưa bán.

Theo bảng client, lượng kinh nghiệm cần rất lớn so với nguồn này (lên cấp 50 Đầu cần 1.860.000 kinh nghiệm, một lần rút miễn phí kỳ vọng khoảng 1,3 kinh nghiệm mỗi vị trí). Phải chốt lại khi có phó bản Ly Đảo (mục 6).

## 4. Giao diện

- Nút "Dung Luyện" (búa đúc của client `铸造按钮.spr`) ở bảng Nhân vật, mở bảng `dungluyen`.
- Màn ngang thấp (điện thoại xoay ngang): bốn ô vị trí xếp dọc bên trái, lò co theo chiều cao tờ; cầm dọc thì ô vị trí ở trên, lò dưới, thẻ dưới cùng.
- Bảng dựng theo cửa sổ client: lò đúc giữa (`炉子-完整.spr` khung 0 khi chưa chọn, khung 1 khi đã chọn), nền trời sao (`熔炼底版背景.spr`), bốn ô vị trí với cấp, thanh kinh nghiệm, thuộc tính hiện tại và cấp kế, ba ô nguyên liệu với số có, nút Dung luyện, Luyện nhanh, Tăng bậc (thay vùng nguyên liệu khi chạm trần bậc), hết bậc thì báo đã tối đa. Điện thoại: bốn ô vị trí thành hàng trên cùng, lò và thuộc tính giữa, nguyên liệu và nút dưới.
- Tranh: lò, nền, nút búa lấy từ client bằng `Tools/Jx2Gen/gen_dungluyen_art.py` (`Resources/Ui/DungLuyen/`); icon Dung Luyện Thạch (`烈武石a0.spr`) vào atlas `jx2goods` ô 298. Mười tám món nguyên liệu và đá chưa có tranh trong client (chỉ có tên trong bảng thưởng), nên mượn tranh quặng của client ở ô 290 tới 297, 299 tới 307 (Sinh Thiết, Thiên Thanh Thạch trùng tên món client), chờ agent thiết kế.
- Chữ chức năng do agent code viết; lời dẫn vui và tên riêng chờ agent thiết kế (chữ món giữ tên server như Kinh mạch).

## 5. Code và save

- `Core/Data/DungLuyen.cs` (vị trí, bậc, món, quy thuộc tính), `DungLuyenData.cs` sinh bằng `python3 -I Tools/Jx2Gen/gen_dungluyen.py` từ `cap-vi-tri.tsv`, `bac-vi-tri.tsv`.
- `Core/Sim/Game.DungLuyen.cs`: `DlOpenWhy`, `DlFeed(viTri, món)`, `DlFeedAll()`, `DlRankUp(viTri)` cùng bản `…Why`, `DlDungeonDraw` (nguồn tạm); `Chars.CalcStats` cộng thuộc tính các vị trí đang mặc đồ.
- Bảng `Runtime/UI/Panels/DungLuyenPanel.cs` (`dungluyen`), nút búa ở bảng Nhân vật cạnh nút Thương Hải Châu; DevShot `dungluyen_moi`, `dungluyen_dang`, `dungluyen_bac`. Kiểm tra: `DungLuyenTests`.
- Lưu ở `c.Mats` như Kinh mạch: `dl_cap_<vt>`, `dl_bac_<vt>`, `dl_kn_<vt>`; không đổi cấu trúc `Char`, không tăng `SAVE_V`.
- Đổi Chiến Cuồng (đã làm): 20 vũ khí Hào Hiệp 0,x,30724–30743 sinh bằng `gen_items.py` (`hh_add`: client không có tranh, mượn tranh vũ khí Chiến Cuồng cùng dòng đổi nên atlas icon không thêm ô; dáng 0 là mọi dáng); 64 cặp và giá ở `TrangBiBoCt` (`HH_PAIRS`, `HH_COST`, `HhPlus`), luật ở `Game.CtUpWhy`, `CtUp`; Dung Luyện Thạch ở Ngự Các 200 xu (`Shops.NGU_CAC_XU`).

## 6. Kế hoạch

1. Vòng DL1 (đã làm): dữ liệu, lõi, chỉ số, test, nguồn tạm từ việc ngày Lương Sơn, Địa Huyền Cung.
2. Vòng DL2 (đã làm): bảng Dung Luyện, nút ở bảng Nhân vật, DevShot.
3. Vòng DL3 (đã làm): Dung Luyện Thạch ở Ngự Các, vũ khí Hào Hiệp, dòng đổi ở Học trò Thợ rèn Lưu; Vẩy Kỳ Lân dùng nguồn boss thế giới sẵn có.
4. Sau đợt này: phó bản Ly Đảo, bậc 5 trở lên, huyễn hóa vũ khí.

## 7. Chưa chốt

- Nguồn nguyên liệu thật (phó bản Ly Đảo, số lần rút, nhóm trả phí) và nhịp cày: bảng client cho lượng cần quá lớn so với nguồn tạm.
- Điều kiện mở: trùng sinh 9 lần cấp 90 theo script, hay cấp 100 theo chữ hướng dẫn.
- Hai món đá tăng bậc 2,102,279 và 2,102,367 chưa có tên và nguồn trong client (game tạm gọi "Đá Tăng Bậc 279", "Đá Tăng Bậc 367"); bậc 3, 4 chưa lên được tới khi có.
- Tranh 16 món nguyên liệu, đá; tên riêng, lời dẫn vui cho món mới (agent thiết kế).
- Đỡ đòn, ngự thủ: cần cơ chế mới.
- Bốn vị trí còn đóng, huyễn hóa vũ khí, bậc 5 trở lên.
