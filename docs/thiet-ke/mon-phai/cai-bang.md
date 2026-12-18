# Cái Bang

**Đã chốt ngày 18/12/2026.** Chủ dự án duyệt qua phiếu duyệt (artifact "Duyệt Cái Bang") hai vòng, mọi mục đã duyệt. Dựng từ mô tả của chủ dự án (tổng hợp VL2 bản PC). Cái Bang vốn thuộc đợt 3; chủ dự án chốt đưa vào đợt 1c cùng năm phái hiện có, bái sư được ngay. Chưa code.

Mô tả có một phần Yếu Quyết và bản cân bằng 2007, không có số liệu từng cấp; mọi số ở đây là số mình dựng theo thang Thiếu Lâm, chốt bằng sim. Yếu Quyết VL2 dùng số tuyệt đối (+800 công kích, −300 phòng thủ) được quy thành phần trăm. Giữ đúng số chiêu của VL2 như các phái trước, trừ Tịnh Y được thêm 2 chiêu chủ động (chủ dự án chọn).

## 1. Định vị

- **Sơn môn:** không có núi. Tổng đà nằm dưới gầm cầu lớn nhất Đông Đô. Được gọi là "thiên hạ đệ nhất bang": ở đâu có ăn mày là ở đó có Cái Bang. Hai tuyệt kỹ trấn bang là Giáng Long Thập Bát Chưởng và Đả Cẩu Bổng Pháp.
- **Đứng đầu:** Bang chủ Thạch Lão Cửu (giữ tên trong lore; VL2 là Long Tại Thiên).
- **Tôn chỉ:** "Thiên hạ ăn mày là một nhà." Có cơm cùng ăn, tuyệt đối không giấu riêng; nghĩa khí đặt lên hàng đầu.
- **Nhận:** nam và nữ.
- **Hai nhánh:** Tịnh Y đóng vai Sĩ, Ô Y đóng vai Hiệp. Sư phụ nhánh là Mã Tịnh Sinh, Hộ Côn trưởng lão (Tịnh Y) và Tống Nguyên An, Trì Bát trưởng lão (Ô Y).
- **Ngũ hành:** Hỏa (bảng mười phái đã duyệt). Mọi đòn mang hệ Hỏa.
- **Màu linh quang:** vàng điện theo lore; token phái thêm vào [../giao-dien/README.md](../giao-dien/README.md) mục 3 khi làm giao diện.
- **Chất cyber:** chỉ ở hình ảnh. Đệ tử câu trộm linh mạch từ đèn phố Đông Đô; Ô Y cuốn dây linh thạch quanh côn, đánh xẹt tia lửa; Tịnh Y đeo hộ uyển khắc linh mạch đỏ.

**Nét riêng của phái:** ngủ được ở bất cứ đâu, hồi phục khi nghỉ nhanh hơn phái khác. Đề xuất: hồi sinh lực, nội lực khi nghỉ nhanh gấp rưỡi, và bắt đầu nghỉ chỉ cần 1 giây không trúng đòn thay vì 3 giây.

**Vai trò:**

- **Tịnh Y:** chiến thần cận chiến, truyền nhân Giáng Long Thập Bát Chưởng. Công cao, nhiều choáng và khóa, kháng khống chế, đánh liên tục trên chiến trường; càng bị thương càng đánh mạnh (Say).
- **Ô Y:** gây rối và tự bảo vệ, sở trường "dĩ địch chế địch": cướp chiêu, cướp đồ, phá giáp. Khinh công giỏi, chống khống chế rất mạnh; năm 2007 nhà phát hành đánh giá là lớp bùng nổ mạnh nhất.

**Thuộc tính sát thương:** cả hai nhánh ngoại công, cận chiến.

**Điểm mạnh:** Tịnh Y có sức cận chiến cao nhất game, choáng rải đều, khóa người, kháng khống chế. Ô Y chống khống chế mạnh (kháng Định Thân, kháng làm chậm), phá giáp, phong chiêu, cướp hiệu ứng có lợi của địch, đánh lan quanh thân.

**Điểm yếu:** Tịnh Y phải áp sát mới đánh được, chỉ có chiêu áp sát nếu mang mật tịch Túy Tiên Quyền Phổ. Ô Y công kích cơ bản thấp, sát thương sống nhờ Phản Xạ; cộng Cơ Lực gần như phí điểm.

Định vị giữ phần giao tranh và tổ đội vì sau này có bot giả lập người chơi để PK và tổ đội AI.

## 2. Hai nhánh

| Nhánh | Vũ khí | Loại đòn | Tầm | Lối chơi | Tiềm năng gợi ý (auto dùng) |
|---|---|---|---|---|---|
| **Tịnh Y** | Hộ uyển, dùng loại Bao Tay `gauntlet` chung với Võ Tông | ngoại | cận chiến | Quyền chưởng, choáng, khóa, say càng đánh càng mạnh | Cơ Lực 3, Thể Chất 2 |
| **Ô Y** | Côn `staff` | ngoại | cận chiến | Côn pháp, phá giáp, cướp chiêu, cướp đồ, đánh lan | Phản Xạ 3, Cảm Biến 1, Thể Chất 1 |

- VL2: Tịnh Y lấy Sức Mạnh làm chính (Cơ Lực); Ô Y cộng Thân Pháp tới tối đa rồi mới tới Linh Hoạt (Phản Xạ rồi Cảm Biến). Cái Bang Chưởng Pháp cộng ngoại công theo Cơ Lực khi cầm hộ uyển; Cái Bang Côn Pháp cộng ngoại công theo Phản Xạ khi cầm côn, để giữ đúng "mọi chiêu Ô Y ăn theo Thân Pháp".
- Côn dùng chung loại `staff` với Tục Gia của Thiếu Lâm.
- Tài nguyên: sinh lực và nội lực, không có thanh riêng. Tịnh Y có cơ chế **Say** (Túy Điệp, Túy Quyền). Ô Y có cơ chế **Cướp** (Du Long Chuyển Phụng, Thâu Thiên Hoán Nhật, Diệu Thủ Quyết).

## 3. Quy ước riêng

- **Đòn thường:** VL2 không ghi chiêu đòn thường riêng. Tịnh Y lấy Bá Vương Quyền làm đòn thường (Thông Tí Quyền tăng công "quyền thường"); Ô Y lấy Khu Xà Côn Pháp (liên kích một mục tiêu), như Thái Ất Tiêu Dao Công của Võ Đang.
- **Lên tầng theo "chiêu thức" của VL2:** chỗ VL2 ghi "chiêu thức kích hoạt" là hiệu ứng lên tầng (như các phái trước).
- **Choáng rải đều của Tịnh Y:** mỗi cú đấm có tỉ lệ choáng riêng, không có miễn choáng sau khi hết choáng; choáng rải liên tục là bản sắc của nhánh (chủ dự án chốt). Boss chỉ bị chậm.

## 4. Tịnh Y

Hộ uyển, ngoại công, cận chiến. 13 chiêu: 11 của VL2 (5 chủ động, 6 bị động) cộng 2 chiêu chủ động cho chương 2 (chủ dự án chọn thêm).

| Cấp | Chiêu | Kiểu | Nhãn | Cơ chế |
|---|---|---|---|---|
| 10 | Bá Vương Quyền | strike | single, control | Đòn thường. Quyền uy lực lớn, khí thế làm địch choáng |
| 10 | Lục Hợp Quyền Pháp | strike | aoe, control | Quét ngang đánh cả vùng phía trước, rải choáng |
| 12 | Hỗn Thiên Khí Công | bị động | defense | Tâm pháp nhập môn: hồi phục ngoại thương |
| 15 | Cái Bang Chưởng Pháp | bị động | buff | Cơ Lực cộng thêm vào công kích hộ uyển |
| 15 | Thông Tí Quyền | bị động | buff | Tăng công kích quyền thường |
| 20 | Thiên Cân Hạp | bị động | defense | Tâm pháp: đứng vững như cửa cống nghìn cân, giảm khựng khi trúng đòn |
| 25 | Tỏa Hầu Cầm Nã Thủ | strike | single, control | Cương nhu kết hợp, quấn chặt đối thủ (khóa) |
| 30 | Tiêu Dao Du | bị động | buff | Tâm pháp: ra đòn nhanh nhẹn, chính xác, giảm tác dụng làm chậm |
| 45 | Túy Điệp | bị động | buff | Tâm pháp: trong cơn say càng bị thương nặng càng bộc phát sát thương |
| 50 | Túy Quyền | buff | defense, control | Như say mà không say, phản đòn đúng lúc địch ra tay |
| 60 | Giáng Long Thập Bát Chưởng | bolt | aoe, single | Trấn phái. Chưởng rồng nổi danh thiên hạ; nội lực càng thâm hậu uy lực càng lớn |
| 75 | Thần Long Bãi Vĩ | nova | aoe, control | Rồng quẫy đuôi: xoay người quét chưởng một vòng quanh thân, đẩy lùi |
| 90 | Nghĩa Bạc Vân Thiên | buff | buff, defense, party | Nghĩa khí ngút trời: tăng công, miễn khựng cho mình và đồng đội, hạ địch thì hồi máu |

| Chiêu | Nội lực | Hồi chiêu | Tầm | Hiệu ứng | Yếu Quyết (mức 100%) |
|---|---|---|---|---|---|
| Bá Vương Quyền | 0 | 1 | 1,8 | 2 cú, mỗi cú 55% → 95%; mỗi cú 15% cơ hội choáng 1 giây | Mục tiêu giảm 25% ngoại phòng trong 3 giây |
| Lục Hợp Quyền Pháp | 15 → 35 | 5 → 3 | quạt 150°, tầm 2,5 | 3 cú, mỗi cú 70% → 140%; mỗi cú 15% cơ hội choáng 1 giây | Sát thương +15% |
| Hỗn Thiên Khí Công | | | | Hồi 0,1% → 0,5% sinh lực mỗi giây; sát thương ngoại công nhận vào giảm 2% → 10% | Không có trong VL2; đề xuất: sinh lực dưới 50% thì hồi gấp đôi |
| Cái Bang Chưởng Pháp | | | | Khi cầm hộ uyển, mỗi điểm Cơ Lực thêm 0,1 → 0,5 ngoại công | Bá Vương Quyền, Lục Hợp Quyền Pháp, Tỏa Hầu Cầm Nã Thủ tăng 65% tầm |
| Thông Tí Quyền | | | | Sát thương đòn thường +5% → +25% | Ngoại công cơ bản +8% |
| Thiên Cân Hạp | | | | Thời gian bị khựng khi trúng đòn giảm 10% → 50%; khoảng cách bị đẩy lùi giảm 10% → 50% | 30% cơ hội sau khi trúng đòn được miễn đánh ngã, choáng, hỗn loạn, ngủ trong 4 giây |
| Tỏa Hầu Cầm Nã Thủ | 25 → 50 | 25 | 3 | 100% → 200%; khóa mục tiêu (không đi, không đánh) 4 giây; boss chỉ chậm | Hồi chiêu −15 giây |
| Tiêu Dao Du | | | | +20 → +200 điểm chính xác; +20 → +200 điểm tốc độ đòn thường; tác dụng làm chậm lên mình giảm 50% | 35% cơ hội khi bị đánh được +30% tốc chạy trong 3 giây |
| Túy Điệp | | | | Mỗi 1% sinh lực đã mất cho thêm 0,5% → 1% sát thương (tối đa +50% → +100%) | Mọi đòn có 8% cơ hội choáng 1 giây |
| Túy Quyền | 20 → 45 | 8 → 5 | | Vào thế say 1,5 giây: kẻ nào ra đòn vào mình trong lúc đó bị hủy đòn và lãnh một quyền phản 300% → 600%; sát thương theo Cơ Lực và công vũ khí, không cộng phần thưởng của Túy Điệp | Thế say kéo dài 2,5 giây |
| Giáng Long Thập Bát Chưởng | tiêu 30% nội lực đang có | 20 → 14 (cấp 30: 12) | bay thẳng 6, xuyên | 400% → 800% (cấp 30: 1.000%), cộng thêm bằng 50% → 100% (cấp 30: 120%) lượng nội lực đã tiêu | Đẩy lùi 3 ô và choáng 1 giây |
| Thần Long Bãi Vĩ | 40 → 90 | 10 → 7 | bán kính 3 | 250% → 500%; đẩy lùi 2 ô; 20% cơ hội choáng 1 giây | Bán kính +1 ô; tỉ lệ choáng thành 40% |
| Nghĩa Bạc Vân Thiên | 50 → 100 | 60 → 45 | bán kính 6 | 15 giây: mình và đồng đội trong vùng ngoại công +10% → +25%, miễn khựng khi trúng đòn; mỗi kẻ địch mình hạ được trong lúc bật hồi 3% sinh lực | Kéo dài thêm 5 giây |

**Lên tầng ghi đè:**

- Bá Vương Quyền, Lục Hợp Quyền Pháp: tỉ lệ choáng mỗi cú lên 30% (VL2 2007: "chiêu thức kích hoạt 30%").
- Tỏa Hầu Cầm Nã Thủ: khóa 5 giây (VL2 2007: "chiêu thức kéo được tới 5 giây").
- Giáng Long Thập Bát Chưởng: tầng 2 **Kháng Long Hữu Hối** (sát thương nhân 1,5), tầng 3 **Phi Long Tại Thiên** (chưởng từ trên trời giáng xuống vùng bán kính 3, sát thương nhân 2).

**Auto:**

- Từ 2 quái trước mặt: Lục Hợp Quyền Pháp. Quái tầm xa hoặc boss: Tỏa Hầu Cầm Nã Thủ rồi đánh.
- Quái hoặc boss đang vận chiêu, hoặc có từ 3 quái đánh mình: Túy Quyền.
- Giáng Long Thập Bát Chưởng khi nội lực trên 60% và có boss hoặc nhóm quái thẳng hàng. Từ 3 quái quanh thân: Thần Long Bãi Vĩ. Đánh boss hoặc nhóm lớn: Nghĩa Bạc Vân Thiên.
- Không vội uống thuốc khi sinh lực trên 40% (Túy Điệp đang cho sát thương); dưới 40% thì uống như thường.

**Hình ảnh:** hộ uyển linh mạch đỏ, cú đấm để lại vệt lửa ngắn. Lục Hợp Quyền Pháp là sáu bóng quyền quét ngang. Túy Quyền: người lảo đảo, hồ lô rượu bay quanh. Giáng Long Thập Bát Chưởng là con rồng lửa vàng từ lòng bàn tay; mỗi lần tung hiện tên một trong mười tám chưởng lấy từ Kinh Dịch (Tiềm Long Vật Dụng, Kiến Long Tại Điền, Hồng Tiệm Ư Lục…).

## 5. Ô Y

Côn, ngoại công, cận chiến. 11 chiêu như VL2: 8 chủ động, 3 bị động.

| Cấp | Chiêu | Kiểu | Nhãn | Cơ chế |
|---|---|---|---|---|
| 10 | Khu Xà Côn Pháp | strike | single, aoe | Đòn thường. Liên kích một mục tiêu, mỗi nhịp lan sang kẻ địch kề bên |
| 12 | Thiên Hành Khí Công | bị động | buff | Tâm pháp nhập môn: nhanh nhẹn, né tránh |
| 15 | Cái Bang Côn Pháp | bị động | buff | Phản Xạ cộng thêm vào công kích côn |
| 15 | Khất Thiên Thảo Địa | buff | defense | Ngồi bệt xuống đất ăn xin: né, phòng thủ, kháng trạng thái tăng mạnh |
| 20 | Nê Thu Công | bị động | defense | Tâm pháp: trơn như cá chạch, tăng né theo Phản Xạ, né hiệu ứng |
| 25 | Diệu Thủ Quyết | strike | single, control | Lấy cắp vật phẩm trên người mục tiêu, làm chậm |
| 30 | Du Long Chuyển Phụng | strike | single, cleanse | Cướp hiệu ứng có lợi trên người địch về dùng cho mình |
| 40 | Bá Vương Tạ Giáp | strike | single, control | Luồng khí cực mạnh phá hỏng phòng cụ của địch |
| 45 | Thâu Thiên Hoán Nhật | buff | defense | Khi bị đánh, tự cướp chiêu của kẻ tấn công để dùng |
| 50 | Đả Cẩu Côn Pháp | nova | aoe | Côn pháp tối thượng, đánh liên tục mọi kẻ địch xung quanh |
| 60 | Đả Cẩu Côn Trận | blast | aoe, control | Trấn phái. Côn ảnh rơi từ trời xuống theo nhịp, làm chậm; bật xong dùng chiêu khác được |

| Chiêu | Nội lực | Hồi chiêu | Tầm, bán kính | Hiệu ứng | Yếu Quyết (mức 100%) |
|---|---|---|---|---|---|
| Khu Xà Côn Pháp | 0 | 1 | tầm 2; lan 1 ô | 3 nhịp, mỗi nhịp 40% → 75% lên mục tiêu và kẻ địch trong 1 ô quanh nó | Không có trong VL2; đề xuất: nhịp thứ ba choáng 0,5 giây |
| Thiên Hành Khí Công | | | | +20 → +200 điểm né tránh; +20 → +200 điểm tốc chạy | Không có trong VL2; đề xuất: né thành công thì đòn kế +20% sát thương |
| Cái Bang Côn Pháp | | | | Khi cầm côn, mỗi điểm Phản Xạ thêm 0,1 → 0,5 ngoại công | Mọi chiêu thi triển nhanh hơn 12% (tốc độ xuất chiêu) |
| Khất Thiên Thảo Địa | 0 | 60 → 40 | | Ngồi ăn xin tới 10 giây: né tránh +50%, ngoại phòng, nội phòng +30%, kháng trạng thái có hại 80%; hồi khi nghỉ có tác dụng ngay; đứng dậy hoặc đánh là hết | Hồi chiêu −10 giây |
| Nê Thu Công | | | | +10 → +100 điểm né tránh; mỗi điểm Phản Xạ cho thêm 0,1 → 0,4 điểm né (làm tròn xuống) | 75% cơ hội né hiệu ứng Định Thân, 10% né các hiệu ứng khác |
| Diệu Thủ Quyết | 15 → 35 | 20 → 12 | tầm 2 | 80% → 160%; làm chậm mục tiêu 10% → 30% trong 2 giây; 30% → 60% cơ hội trộm được tiền hoặc một món trong bảng rơi của quái; mỗi quái chỉ trộm được một lần, boss một lần mỗi trận | 30% cơ hội phong chiêu (Câm lặng) mục tiêu 2 giây |
| Du Long Chuyển Phụng | 20 → 45 | 20 → 12 | tầm 3 | 100% → 200%; cướp 1 → 3 hiệu ứng có lợi của mục tiêu về mình. Quái không có hiệu ứng có lợi thì cướp 5% → 15% công của nó trong 10 giây | Không có trong VL2; đề xuất: hiệu ứng cướp được kéo dài thêm 50% |
| Bá Vương Tạ Giáp | 25 → 55 | 15 → 10 | tầm 2 | 120% → 240%; mục tiêu giảm 15% → 40% ngoại phòng, nội phòng trong 8 giây | Giảm thêm 10% phòng thủ |
| Thâu Thiên Hoán Nhật | 30 → 60 | 60 → 40, tính từ lúc hết tác dụng | | Tối đa 30 giây: mỗi lần trúng chiêu (không phải đòn thường) của kẻ địch, 15% → 40% cơ hội cướp chiêu đó: đòn đó giảm 50% sát thương, và mình có thêm chiêu cướp được dùng một lần trong 10 giây, gây sát thương bằng 100% → 200% sát thương gốc của nó. Quái không có chiêu thì cướp đòn thường của nó. Cướp được một chiêu thì Thâu Thiên Hoán Nhật hết tác dụng ngay; hồi chiêu tính từ lúc hết tác dụng (hết giờ hoặc đã cướp) | Hồi chiêu −15 giây |
| Đả Cẩu Côn Pháp | 30 → 70 | 8 → 6 | bán kính 3 | Đánh liên tục 2 giây, 6 nhịp, mỗi nhịp 70% → 140% | Mỗi nhịp 10% cơ hội đẩy lùi 1 ô; mỗi nhịp cộng thêm 300 sát thương |
| Đả Cẩu Côn Trận | 60 → 120 (cấp 30: 150) | 40 → 30 (cấp 30: 25) | vùng bán kính 5 đi theo người | Thi triển tức thì, không cần đứng yên, bật xong dùng chiêu khác được. 8 → 12 giây (cấp 30: 15): mỗi giây côn ảnh rơi từ trời xuống, kẻ địch trong vùng nhận 80% → 160% (cấp 30: 200%) và bị chậm 30% | Kẻ địch trong vùng giảm 10% công |

**Auto:**

- Gặp boss hoặc quái tinh anh: Bá Vương Tạ Giáp mở trận, Diệu Thủ Quyết, rồi Đả Cẩu Côn Pháp. Boss có hiệu ứng có lợi: Du Long Chuyển Phụng.
- Thâu Thiên Hoán Nhật bật lại khi hết; có chiêu cướp được thì dùng ngay lên mục tiêu.
- Bị vây từ 3 quái hoặc đánh boss: Đả Cẩu Côn Trận, rồi đánh tiếp bằng chiêu khác.
- Sinh lực dưới 30%: Khất Thiên Thảo Địa để chịu đòn và hồi.
- Diệu Thủ Quyết dùng lên mỗi quái một lần khi đang sẵn.

**Hình ảnh:** côn quấn dây linh thạch, mỗi nhịp đánh xẹt tia lửa vàng đỏ. Diệu Thủ Quyết: bàn tay ảo vụt qua người mục tiêu, món đồ bay về túi. Bá Vương Tạ Giáp: giáp mục tiêu nứt vỡ thành mảnh sáng. Đả Cẩu Côn Trận: mưa côn ảnh linh quang rơi từ trời xuống quanh người.

## 6. Mật tịch bậc Môn Phái (đề xuất)

| Nhánh | Cuốn | Dòng phụ | Chiêu mật tịch | Cơ chế chiêu (thành 1 → thành 10) |
|---|---|---|---|---|
| Tịnh Y | Túy Tiên Quyền Phổ | nội công | Túy Tiên Phác Nguyệt | Lảo đảo lao tới mục tiêu trong 6 → 8 ô để áp sát, đánh 180% → 380% và làm chậm 30% → 50% trong 3 giây. Nội lực 30 → 60, hồi chiêu 12 → 8 |
| Ô Y | Đả Cẩu Bổng Phổ | nội công | Thiên Hạ Vô Cẩu | Đập mạnh côn xuống đất: kẻ địch trong bán kính 4 nhận 150% → 320% và có 60% → 90% cơ hội bị đánh ngã 1,5 giây (boss chỉ chậm). Nội lực 35 → 70, hồi chiêu 20 → 14 |

## 7. Đã quyết ở vòng 1

1. Cái Bang vào đợt 1c cùng năm phái hiện có, bái sư được ngay.
2. Hộ uyển của Tịnh Y dùng chung loại Bao Tay (`gauntlet`) với Võ Tông.
3. Tịnh Y thêm 2 chiêu chủ động cho chương 2: Thần Long Bãi Vĩ (cấp 75) và Nghĩa Bạc Vân Thiên (cấp 90).
4. Không có miễn choáng sau khi hết choáng.
5. Diệu Thủ Quyết trộm đồ của quái là nguồn tiền và đồ thêm; sim soi kinh tế của Ô Y. Mốc nhịp lên cấp chậm như Thiếu Lâm (70 đến 80 giờ tới cấp 60).

## 8. Chưa chốt

1. Vào đợt 1c nên cần chuyện nhiệm vụ phái cấp 10, 20, 40, 60 cho Cái Bang ([../nhiem-vu.md](../nhiem-vu.md) mục 6 mới có gợi ý cho năm phái cũ), màu linh quang và màu vải của phái ([../giao-dien/README.md](../giao-dien/README.md) mục 3, [../the-gioi.md](../the-gioi.md) mục 9.5).
