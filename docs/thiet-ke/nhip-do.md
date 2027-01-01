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
- Sau trùng sinh nhân `World.RebirthXpK(n)` = 1 + 0,2 × số lần trùng sinh: lần 1 gấp 1,2, lần 2 gấp 1,4, lần 5 gấp 2, không trần (chủ dự án chốt 01/01/2027; trước đó mọi lần đều nhân 0,6).
- **Từ 28/12/2026 cấp 70 tới 99 lấy đúng số server JX2** (`settings/uplevel.txt`, bảng `XpJx2`), cấp trên 99 giữ dáng cũ neo ở số cấp 99; gạch đầu dòng cấp 60 đến 100 ở trên chỉ còn đúng cho cấp 60 đến 69, gạch cấp 100 đến 125 còn đúng về tỉ lệ giữa các cấp nhưng số đã nâng theo mốc server. Kinh nghiệm hạ quái từ cấp 70 cũng theo `settings/npcs.txt` của server. Chi tiết ở [kinh-nghiem-cap-jx2.md](kinh-nghiem-cap-jx2.md).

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


Từ khi đổi sang thang quái JX2 (23/12/2026, `Jx2Combat.MobAt`), `MOB_HARD` chỉ còn nhân kinh nghiệm, tiền, tỉ lệ rơi; máu, công lấy đúng trung vị quái JX2 theo cấp. Ở cấp 10 tới 20 thang này quá mỏng: quái cấp 16 có 582 máu, công 27–35, nên trừ thẳng 52 ngoại phòng của người chơi thì chỉ còn 1 sát thương mỗi đòn, và người chơi hạ nó trong 3 đòn.

Ngày 25/12/2026 chủ dự án yêu cầu thêm ba hệ số tăng dần theo cấp cho Máu, Tốc đánh, Lực tay: `Assets/Game/Core/Data/MobScale.cs`, áp ở `Game.MkMob` (tốc đánh chia nhịp đòn ở `TickMob`). Mốc: máu 1 tới cấp 8, 2,5 ở cấp 18, 3 từ cấp 30; lực tay 1, 3, 3,5; tốc đánh 1, 1,25, 1,4. Trùm nhận một nửa mức tăng; tinh anh nhận đủ; quái Tàng Kiếm giữ hệ số riêng (`TangKiem.MOB_*`, `BOSS_*`) nên không nhân thêm.

Sim 64 giờ ngày 25/12/2026 (HEAD 306c9a8, 10 phái), trước và sau khi thêm hệ số:

| Phái | Cấp sau 64 giờ | Cấp 20 (giờ) | Cấp 30 (giờ) | Chết |
|---|---|---|---|---|
| Thiếu Lâm | 39 → 27 | 12,51 → 17,25 | 30,34 → chưa | 0 → 0 |
| Võ Đang | 41 → 36 | 8,41 → 10,06 | 23,61 → 35,68 | 0 → 0 |
| Nga Mi | 41 → 32 | 9,32 → 12,70 | 24,59 → 39,41 | 0 → 6 |
| Đường Môn | 41 → 36 | 10,08 → 13,30 | 28,75 → 40,09 | 0 → 0 |
| Ngũ Độc | 46 → 41 | 8,38 → 10,67 | 21,66 → 27,82 | 0 → 0 |
| Cái Bang | 49 → 40 | 9,14 → 12,58 | 19,37 → 28,27 | 0 → 0 |
| Dương Gia | 52 → 46 | 7,19 → 9,15 | 18,06 → 19,68 | 0 → 0 |
| Côn Lôn | 43 → 32 | 8,38 → 11,60 | 22,38 → 40,88 | 0 → 14 |
| Minh Giáo | 46 → 39 | 9,48 → 11,63 | 22,60 → 29,47 | 0 → 0 |
| Thúy Yên | 49 → 42 | 8,71 → 9,73 | 18,09 → 22,55 | 0 → 0 |

Kẹt 0, hỏng đồ 0 ở cả hai lần. Nga Mi và Côn Lôn bỏ qua nhiệm vụ k9 (Cửu Đầu Kim Phụng) sau khi chết. Thiếu Lâm chậm nhất vì hạ quái chậm, máu quái tăng đánh vào nó nhiều nhất. Chỉnh độ cứng thì sửa các mốc trong `MobScale.cs` rồi chạy lại sim.

Cũng ngày 25/12/2026, sau khi thử chơi, chủ dự án thấy quái vẫn quá yếu và yêu cầu thêm 30% máu, 10% tốc đánh, 10% sát thương. Phần này là ba hệ số chung `MobScale.HP_ALL`, `ATK_ALL`, `SPD_ALL` (1,3, 1,1, 1,1), nhân sau bảng theo cấp ở mọi cấp; tinh anh và trùm nhận đủ, quái Tàng Kiếm vẫn không nhân. Sim 64 giờ (HEAD 0ec9653, đã có luật giãn cách xuất chiêu tính từ lúc dứt động tác), trước và sau:

| Phái | Cấp sau 64 giờ | Cấp 30 (giờ) | Cấp 40 (giờ) | Chết |
|---|---|---|---|---|
| Thiếu Lâm | 32 → 32 | 31,05 → 34,43 | chưa → chưa | 2 → 3 |
| Võ Đang | 40 → 35 | 22,87 → 34,40 | 61,22 → chưa | 9 → 20 |
| Nga Mi | 33 → 28 | 41,09 → chưa | chưa → chưa | 1 → 15 |
| Đường Môn | 37 → 35 | 39,57 → 37,65 | chưa → chưa | 0 → 0 |
| Ngũ Độc | 43 → 42 | 19,39 → 20,52 | 48,53 → 52,91 | 0 → 0 |
| Cái Bang | 44 → 42 | 17,54 → 18,20 | 47,67 → 54,46 | 1 → 13 |
| Dương Gia | 43 → 42 | 19,64 → 20,64 | 50,28 → 56,41 | 0 → 0 |
| Côn Lôn | 37 → 38 | 21,36 → 21,87 | chưa → chưa | 34 → 86 |
| Minh Giáo | 41 → 40 | 22,49 → 23,92 | 58,18 → 62,13 | 0 → 0 |
| Thúy Yên | 44 → 39 | 21,24 → 23,13 | 50,25 → chưa | 9 → 23 |

Kẹt 0 ở cả hai lần. Sau khi tăng, Thúy Yên hỏng 1 món đồ vì auto không về thành sửa đồ. Côn Lôn chết 86 lần và hết tiền (164 đồng), Võ Đang chết 20 lần, Thúy Yên 23 lần, Nga Mi 15 lần, Cái Bang 13 lần, đều vượt hoặc gần ngưỡng báo hỏng 25 lần. Côn Lôn đã chết nhiều từ trước đợt này (46 lần trên HEAD e59de51).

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
