# Nhịp độ chơi: thời gian lên cấp, nhiệm vụ, phần thưởng, độ mạnh của quái

Chốt với chủ dự án ngày 15/12/2026. Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: đường dẫn code theo `claude.unity.md`; chỗ nào ghi "đã làm", "đã có trong code" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port.

Đọc cùng: [nhiem-vu.md](nhiem-vu.md) (chuỗi nhiệm vụ), [vo-cong.md](vo-cong.md) (cấp, trùng sinh), [kinh-te.md](kinh-te.md) (tiền, thuốc).

## 1. Mục tiêu

Người chơi chạy auto khoảng **8 giờ mỗi ngày**: chơi một lúc rồi treo, cộng 8 giờ chạy bù khi vắng mặt (mức mặc định trong Cài đặt). Mọi mốc dưới đây tính bằng giờ auto của một phái ở giữa, đo bằng sim.

| Mốc | Giờ auto | Ngày thật |
|---|---|---|
| Bái sư (cấp 10) | khoảng 1 | ngày đầu |
| Xong chương 1 (cấp 60) | khoảng 56 | 1 tuần |
| Xong mọi nhiệm vụ (hết chương 2, khoảng cấp 100) | khoảng 170 | 3 tuần |
| Cấp 125 lần đầu | khoảng 480 | 2 tháng |

Trước khi chỉnh (bản có 13 hồi), auto xong chương 1 trong 4 đến 6 giờ và lên cấp 125 lần đầu khoảng 130 giờ (ước tính).

## 2. Mốc theo cấp trong chương 1

| Cấp | 10 | 20 | 30 | 40 | 50 | 60 |
|---|---|---|---|---|---|---|
| Mục tiêu (giờ) | 1 | 6 | 14 | 25 | 39 | 56 |

Kết quả đo ở mục 7.

## 3. Đường cong kinh nghiệm

`xpNeed` trong `Assets/Game/Core/Data/World.cs`:

- **Cấp 1 đến 60:** đường cong gốc nhân hệ số `XP_MUL`, nội suy theo cấp. Hệ số được chỉnh theo sim để mỗi khoảng 10 cấp khớp mục tiêu, vì tốc độ kiếm kinh nghiệm mỗi map khác nhau (Huyết Liên Đàn ở cấp 50 đến 60 kiếm chậm nhất). Hệ số chỉ được giảm vừa đủ để lượng kinh nghiệm cần vẫn tăng đều theo cấp.
- **Cấp 60 đến 100:** mỗi cấp tốn thêm khoảng 2,4% thời gian so với cấp trước (`XP_SLOPE[0]`), cộng phần tăng theo kinh nghiệm quái cùng cấp. Đây là đoạn chương 2, nhiệm vụ dày.
- **Cấp 100 đến 125:** mỗi cấp tốn thêm khoảng 7,2% (`XP_SLOPE[1]`). Đây là đoạn cày cuối, khoảng 5 tuần; tháp vô tận, trùng sinh, ba cửa hàng sẽ là việc chính ở đây.
- Sau cấp 60 là ước tính theo giả định tốc độ hạ quái giữ như cấp 60. Khi có map chương 2 thì đo lại bằng sim và chỉnh hai hệ số dốc.
- Sau trùng sinh nhân `REBIRTH_XP` (0,6) như cũ.

## 4. Chuỗi nhiệm vụ chương 1: 26 hồi

Từ 13 hồi lên 26 hồi, khoảng 2 cấp một hồi, để lúc nào cũng có việc chính tuyến để làm. Số quái mỗi hồi khoảng gấp đôi bản trước (20 đến 90 con), thêm thủ lĩnh, canh giữ, thu vật phẩm tỉ lệ thấp. Danh sách đầy đủ ở `Assets/Game/Core/Data/Quests.cs`; bảng bước ở mục 5 của nhiem-vu.md.

| Map | Cấp | Hồi |
|---|---|---|
| Thanh Trúc Lâm | 1 đến 10 | Ruộng nát, Rắn trúc, Dấu chân trong trúc, Người đưa tin, Trại chủ một mắt, Chọn đường |
| Hắc Phong Lĩnh | 11 đến 20 | Đèo gió đen, Mũi tên tẩm độc, Chặn đường áp tải, Trạm nghỉ trên đèo, Nanh máu, Nanh sói nhiễm độc |
| Cổ Mộ Hoang | 22 đến 31 | Đất động trong mộ, Tơ nhện trên bia, Tiếng khóc trong mộ, Thi vương nghìn năm, Mộ đạo phía sau |
| Hàn Băng Cốc | 33 đến 43 | Gấu tuyết phát cuồng, Cửa cung đóng, Hổ trắng săn người, Cung chủ Băng Cung, Dấu vết phản đồ |
| Huyết Liên Đàn | 45 đến 56 | Bọ cạp rừng đỏ, Rừng lá đỏ, Lò luyện huyết thạch, Hộ pháp Hữu sứ, Sen tàn |

Hồi "Hổ trắng săn người" gài mồi cho chương 2 hướng B: có khách ở Đông Đô trả tiền bằng linh thạch đỏ.

Chương 2 (đợt 2) cần khoảng 114 giờ cho cấp 60 đến 100, tức khoảng 30 hồi nếu giữ nhịp 1,5 cấp một hồi.

## 5. Phần thưởng nhiệm vụ

| Thưởng | Cách tính |
|---|---|
| Kinh nghiệm | 90% một cấp với hồi có boss hoặc bái sư, 70% với hồi khác (theo cấp hồi). Chiếm khoảng một phần ba kinh nghiệm cả chương |
| Tiền | 80 + 60 × cấp hồi đồng |
| Linh thạch khóa | 2 + thứ tự hồi chia 3 |
| Tinh thiết | 4 + 0,6 × cấp hồi |
| Thuốc | 10 bình thuốc sinh lực phẩm cấp hợp cấp hồi (như thuốc quái rơi) |
| Đồ | Một món theo bậc: Tốt ở Thanh Trúc Lâm, Hiếm từ Hắc Phong Lĩnh, Cực phẩm từ cuối Cổ Mộ Hoang, Thần binh ở hồi cuối |

## 6. Độ mạnh của quái

`MOB_HARD` trong `Assets/Game/Core/Data/World.cs`: máu gấp 3,2, công gấp 1,6 so với công thức gốc, tăng dần từ cấp 8 tới đủ ở cấp 25; boss nhận một nửa phần tăng. Kinh nghiệm, tiền, tỉ lệ rơi mỗi con nhân 1,65. Chơi lâu hơn thì đồ tốt hơn, nên quái cứng hơn bản 7 giờ để chiến đấu vẫn có sức ép. Công 1,7 đã thử: Võ Đang chết 31 lần trong 64 giờ.

## 7. Đo bằng sim

Chạy `dotnet run -c Release --project Tools/Sim -- 64` (bản web chạy mỗi phái khoảng 1 phút; sim headless của Unity chưa dựng): dòng thứ nhất in giờ tới mỗi mốc 10 cấp, dòng `chính tuyến` in giờ xong từng hồi. `dotnet run -c Release --project Tools/Sim -- 7` chỉ để soi nhanh lỗi kẹt, không còn đo được cả chương.

Kết quả đo ngày 15/12/2026 (giờ auto):

| Phái | Cấp 20 | Cấp 30 | Cấp 40 | Cấp 50 | Cấp 60 | Xong chương 1 |
|---|---|---|---|---|---|---|
| Mục tiêu | 6 | 14 | 25 | 39 | 56 | khoảng 56 |
| Thiếu Lâm | 6,1 | 15,1 | 28,5 | 45,9 | sau 64 | sau 64 |
| Võ Đang | 5,6 | 12,5 | 23,4 | 36,2 | 53,0 | 53,7 |
| Nga Mi | 6,2 | 16,0 | 29,0 | 43,1 | 60,9 | 61,5 |
| Đường Môn | 4,9 | 11,5 | 20,2 | 30,9 | 44,7 | 44,8 |
| Ngũ Độc | 5,9 | 14,0 | 24,4 | 36,9 | 52,8 | 52,9 |

Phái ở giữa khớp mục tiêu. Các phái chênh nhau khoảng 45 đến hơn 64 giờ cho cả chương: Đường Môn nhanh nhất, Thiếu Lâm chậm nhất. Võ Đang chết 17 lần trong 64 giờ, các phái khác 0.

## 8. Còn mở

- Hằng ngày và phụ tuyến (nhiệm vụ đợt N2) sẽ thêm kinh nghiệm; khi làm phải giảm `XP_MUL` để giữ mốc.
- Chơi lâu hơn nên tiền, tinh thiết, linh thạch tích nhiều hơn hẳn bản cũ. Cần chỗ tiêu ở Linh Phường, Thiên Khố (kinh-te.md mục 4).
- Các phái chênh nhau khá nhiều về nhịp lên cấp; cân lại cùng đợt 1b.
