# Thiết kế hệ thống nhiệm vụ

Chủ dự án chốt toàn bộ theo đề xuất ngày 15/12/2026, kèm một thay đổi: bật auto là tự làm mọi nhiệm vụ, không có chế độ hay ô bật tắt từng dòng (mục 11). Đợt N1 đã làm xong ở bản web (mục 13). Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: đường dẫn code theo `claude.unity.md`; chỗ nào ghi "đã làm", "đã có trong code" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port. Đọc cùng: [the-gioi.md](the-gioi.md) (cốt truyện, lai lịch NPC, quan hệ các phái), [vo-cong.md](vo-cong.md) (chọn nhánh ở cấp 20), [kinh-te.md](kinh-te.md) (tiền, linh thạch, dược phẩm, ngày theo GMT+7).

## 1. Hiện trạng

- **Chính tuyến:** 13 hồi chương 1 (`QUESTS` trong `Assets/Game/Core/Data/World.cs`). Mọi hồi đều một kiểu "hạ N con X ở map Y", trừ hồi bái sư `q3b`. Nhận và trả ở Trưởng trấn Lâm Bá. Thưởng kinh nghiệm, tiền, linh thạch khóa, đôi khi một món đồ. Save chỉ giữ `c.quest = { idx, on, n }`, tức mỗi lúc một hồi, mỗi hồi một bộ đếm.
- **Truy nã:** Bổ đầu Hàn Thiết giao 20 đến 30 con một loại quái hợp cấp, làm lại không giới hạn.
- **Auto** làm được cả hai.
- **Còn thiếu:**
  - Năm NPC khác trong trấn chỉ bán hàng, không có chuyện riêng.
  - Các phái chưa có nhiệm vụ riêng sau khi bái sư.
  - Không có việc hằng ngày.
  - Mọi nhiệm vụ chỉ là đếm quái, không có vật phẩm nhiệm vụ, không có bước gặp người hay điều tra.
  - Xong chương 1 thì chỉ còn truy nã.
  - Bảng gỗ cạnh Bổ đầu trong trấn mới là đồ trang trí.

## 2. Mục tiêu

1. Cốt truyện kể qua nhiều bước, nhiều kiểu việc, không chỉ đếm quái.
2. Mỗi NPC trong trấn và mỗi phái có chuyện riêng, khớp lai lịch trong the-gioi.md.
3. Có việc mỗi ngày cho người chơi lâu dài và cho auto treo máy.
4. Auto làm được mọi bước như người chơi, chỉ qua lệnh công khai của `Game` (quy tắc 2 trong CLAUDE.md). Không có bước nào bắt người chơi tự tay làm.
5. Thưởng nằm trong khung kinh tế đã chốt: kinh nghiệm, tiền, linh thạch khóa, dược phẩm theo phẩm cấp, đồ.

## 3. Năm dòng nhiệm vụ

| Dòng | Ai giao | Lặp lại | Mở khi | Vai trò |
|---|---|---|---|---|
| Chính tuyến | Trưởng trấn Lâm Bá (chương 1); chương 2 đổi người giao theo vùng | Không | Theo cấp từng hồi | Cốt truyện chính, nguồn kinh nghiệm lớn nhất khi lên cấp lần đầu |
| Môn phái | Sứ giả Tịch Phong lúc nhập môn, sau đó sứ giả của phái mình | Không | Cấp 10, 20, 40, 60 | Chuyện riêng của phái, thử thách chọn nhánh |
| Phụ tuyến | Năm NPC còn lại trong trấn | Không | Theo cấp | Lai lịch NPC, thưởng đặc trưng của người giao |
| Hằng ngày | Bảng cáo thị cạnh Bổ đầu | Mỗi ngày (0 giờ GMT+7) | Cấp 10 | Việc ngắn cho người chơi lâu dài và cho auto |
| Truy nã | Bổ đầu Hàn Thiết | Không giới hạn | Cấp 5 | Giữ như hiện nay, thêm truy nã tinh anh |

Mỗi lúc được nhận song song tối đa 1 hồi chính tuyến, 1 nhiệm vụ phái, 3 phụ tuyến, 3 việc hằng ngày và 1 truy nã.

## 4. Nhiệm vụ nhiều bước

Mỗi nhiệm vụ gồm 1 đến 4 bước nối tiếp, mỗi bước một mục tiêu. Xong bước cuối thì về gặp người giao để trả.

| Kiểu bước | Ví dụ | Auto làm thế nào |
|---|---|---|
| Hạ quái | hạ 18 sói ở Hắc Phong Lĩnh | như hiện nay |
| Thu vật phẩm | lấy 6 túi thuốc trên mình sói (rơi 40% mỗi con) | đánh đúng loại quái, nhặt đồ |
| Hạ boss | hạ Huyết Nha Lang Vương | như hiện nay, vẫn kiểm tra đủ sức trước (`bossOk`) |
| Gặp người | mang túi thuốc cho Dược sư Tố Vân xem | tới NPC, bấm "Kể lại sự việc" (`g.talk`) |
| Tới nơi | dò hang sói ở góc bắc đèo | đi tới điểm đánh dấu |
| Điều tra | đọc bia mộ, mở lồng giam, lật xác người | tới vật phát sáng trên map, đứng sát 1 giây |
| Canh giữ | giữ trại tị nạn qua 3 đợt sơn tặc; đợt cuối có một tinh anh dẫn đầu | đứng trong vòng, đánh quái kéo tới |
| Hạ thủ lĩnh | hạ Sói đầu đàn mắt đỏ: tinh anh có tên riêng, cao hơn bãi 2 cấp, hiện ra khi tới gần | tới chỗ đánh dấu rồi đánh; thua thì đợi mạnh hơn hoặc 25 phút sau, như boss |
| Mua, dùng | mua 5 bình Đan Trẻ Lại Hơi Hơi gửi Bổ đầu; cường hóa một món lên +3 | dùng lệnh mua, cường hóa có sẵn |

Không làm hộ tống NPC đi đường dài (đường đi phức tạp, auto dễ kẹt) và giải đố (auto không giải được).

Vật phẩm nhiệm vụ không chiếm ô túi, chỉ hiện trong sổ nhiệm vụ, và chỉ rơi khi đang làm đúng bước đó. Vật điều tra và vòng canh giữ chỉ hiện với người đang làm bước đó, có dấu trên minimap.

## 5. Chính tuyến chương 1 viết lại

Giữ nguyên 13 hồi, mốc cấp, map, boss và lời kể đã có. Mỗi hồi thêm bước khác kiểu để kể chuyện bằng việc làm. Tổng kinh nghiệm và tiền của mỗi hồi giữ như cũ, trả một lần khi trả hồi.

Ngày 15/12/2026 chủ dự án yêu cầu chuỗi khó hơn, rồi chốt nhịp độ mới (xong chương 1 khoảng 1 tuần với 8 giờ auto mỗi ngày, xem [nhip-do.md](nhip-do.md)): chương 1 từ 13 lên 26 hồi, số quái mỗi hồi khoảng gấp đôi, thêm thủ lĩnh, canh giữ, thu vật phẩm tỉ lệ thấp. Bảng dưới sinh từ `Assets/Game/Core/Data/Quests.cs`.

| Hồi | Các bước |
|---|---|
| q1 Ruộng nát (cấp 1) | Hạ 20 Heo rừng ở Thanh Trúc Lâm → Điều tra Dấu chân lạ ở Thanh Trúc Lâm |
| q1b Rắn trúc (cấp 3) | Hạ 25 Thanh xà ở Thanh Trúc Lâm → Thu 8 Túi mật rắn từ Thanh xà ở Thanh Trúc Lâm (35% mỗi con) → Gặp Dược sư Tố Vân |
| q2 Dấu chân trong trúc (cấp 5) | Hạ 25 Sơn tặc ở Thanh Trúc Lâm → Thu 8 Mảnh vải khắc sen máu từ Sơn tặc ở Thanh Trúc Lâm (30% mỗi con) → Gặp Dược sư Tố Vân |
| q2b Người đưa tin (cấp 7) | Tới Lều canh bỏ hoang ở Thanh Trúc Lâm → Điều tra 3 Thư bị xé ở Thanh Trúc Lâm → Hạ 30 Sơn tặc ở Thanh Trúc Lâm → Gặp Bổ đầu Hàn Thiết |
| q3 Trại chủ một mắt (cấp 8) | Hạ Độc Nhãn Trại Chủ ở Thanh Trúc Lâm → Điều tra 3 Lồng giam ở Thanh Trúc Lâm |
| q3b Chọn đường (cấp 10) | Bái sư ở Sứ giả Tịch Phong |
| q4 Đèo gió đen (cấp 11) | Hạ 40 Sói xám ở Hắc Phong Lĩnh → Thu 10 Túi thuốc trên cổ sói từ Sói xám ở Hắc Phong Lĩnh (30% mỗi con) → Hạ Sói đầu đàn mắt đỏ ở Hắc Phong Lĩnh → Gặp Dược sư Tố Vân |
| q4b Mũi tên tẩm độc (cấp 13) | Hạ 40 Phỉ cung thủ ở Hắc Phong Lĩnh → Điều tra 3 Bó tên tẩm độc ở Hắc Phong Lĩnh → Hạ Thần tiễn mắt ưng ở Hắc Phong Lĩnh → Gặp Thợ rèn Thiết Ngưu |
| q5 Chặn đường áp tải (cấp 14) | Hạ 50 Thổ phỉ ở Hắc Phong Lĩnh → Hạ Đầu mục áp tải ở Hắc Phong Lĩnh → Điều tra Xe áp tải ở Hắc Phong Lĩnh |
| q5b Trạm nghỉ trên đèo (cấp 16) | Tới Trạm nghỉ bỏ hoang ở Hắc Phong Lĩnh → Canh Trạm nghỉ qua 3 đợt Thổ phỉ → Điều tra 3 Xích sắt ở Hắc Phong Lĩnh |
| q6 Nanh máu (cấp 18) | Tới Hang sói ở Hắc Phong Lĩnh → Hạ Huyết Nha Lang Vương ở Hắc Phong Lĩnh |
| q6b Nanh sói nhiễm độc (cấp 20) | Hạ 70 Sói xám ở Hắc Phong Lĩnh → Thu 10 Nanh sói nhiễm độc từ Sói xám ở Hắc Phong Lĩnh (25% mỗi con) → Gặp Dược sư Tố Vân |
| q7 Đất động trong mộ (cấp 22) | Hạ 50 Cương thi ở Cổ Mộ Hoang → Thu 12 Cánh sen đỏ từ Cương thi ở Cổ Mộ Hoang (30% mỗi con) → Hạ Cương thi đội mũ quan ở Cổ Mộ Hoang → Gặp Đạo nhân Huyền Cơ |
| q7b Tơ nhện trên bia (cấp 24) | Hạ 60 Nhện mộ ở Cổ Mộ Hoang → Thu 10 Tơ nhện độc từ Nhện mộ ở Cổ Mộ Hoang (25% mỗi con) → Gặp Dược sư Tố Vân |
| q7c Tiếng khóc trong mộ (cấp 26) | Hạ 60 U hồn ở Cổ Mộ Hoang → Điều tra 4 Hũ tro không tên ở Cổ Mộ Hoang → Gặp Đạo nhân Huyền Cơ |
| q8 Thi vương nghìn năm (cấp 29) | Điều tra 3 Bia mộ cổ ở Cổ Mộ Hoang → Hạ Thiên Niên Thi Vương ở Cổ Mộ Hoang |
| q8b Mộ đạo phía sau (cấp 31) | Tới Cửa mộ đạo ở Cổ Mộ Hoang → Canh Cửa mộ đạo qua 4 đợt Cương thi → Điều tra 2 Bức vẽ trên vách ở Cổ Mộ Hoang |
| q9a Gấu tuyết phát cuồng (cấp 33) | Hạ 70 Gấu tuyết ở Hàn Băng Cốc → Thu 8 Mật gấu đông cứng từ Gấu tuyết ở Hàn Băng Cốc (25% mỗi con) → Hạ Gấu tuyết lông bạc ở Hàn Băng Cốc |
| q9 Cửa cung đóng (cấp 35) | Tới Cổng Băng Cung ở Hàn Băng Cốc → Hạ 70 Băng Cung kiếm khách ở Hàn Băng Cốc → Hạ Đại đệ tử Băng Cung ở Hàn Băng Cốc |
| q9b Hổ trắng săn người (cấp 38) | Hạ 80 Bạch hổ ở Hàn Băng Cốc → Thu 8 Da hổ trắng từ Bạch hổ ở Hàn Băng Cốc (25% mỗi con) → Gặp Thương nhân Chu Phúc |
| q10 Cung chủ Băng Cung (cấp 41) | Hạ Băng Cung Cung Chủ ở Hàn Băng Cốc → Gặp Sứ giả Tịch Phong |
| q10b Dấu vết phản đồ (cấp 43) | Tới Hang băng của Tần Uyên ở Hàn Băng Cốc → Điều tra 3 Bút ký đóng băng ở Hàn Băng Cốc → Hạ 60 Băng Cung kiếm khách ở Hàn Băng Cốc → Gặp Sứ giả Tịch Phong |
| q11a Bọ cạp rừng đỏ (cấp 45) | Hạ 80 Xích hạt ở Huyết Liên Đàn → Thu 10 Nọc xích hạt từ Xích hạt ở Huyết Liên Đàn (25% mỗi con) → Gặp Dược sư Tố Vân |
| q11 Rừng lá đỏ (cấp 47) | Hạ 80 Huyết Liên giáo đồ ở Huyết Liên Đàn → Điều tra 5 Lồng giam ở Huyết Liên Đàn → Canh Lối ra khỏi rừng qua 4 đợt Huyết Liên giáo đồ |
| q11b Lò luyện huyết thạch (cấp 50) | Hạ 90 Huyết Liên giáo đồ ở Huyết Liên Đàn → Điều tra 4 Lò luyện huyết thạch ở Huyết Liên Đàn → Hạ Đường chủ Hồng Liên ở Huyết Liên Đàn |
| q11c Hộ pháp Hữu sứ (cấp 52) | Hạ 60 Huyết Liên hộ pháp ở Huyết Liên Đàn → Hạ Hộ pháp Hữu sứ ở Huyết Liên Đàn → Canh Đàn tế qua 4 đợt Huyết Liên hộ pháp |
| q12 Sen tàn (cấp 56) | Hạ Hộ pháp Tả sứ ở Huyết Liên Đàn → Hạ Huyết Liên Giáo Chủ ở Huyết Liên Đàn → Điều tra Đài sen ở Huyết Liên Đàn |

## 6. Môn phái

| Cấp | Nhiệm vụ | Thưởng |
|---|---|---|
| 10 | Nhập môn (đã có, chuyển thành nhiệm vụ phái đầu tiên); từ 18/12/2026 bái sư chọn luôn nhánh ([vo-cong.md](vo-cong.md) mục 7) | vũ khí phổ thông đúng loại của nhánh, không phải đồ riêng phái ([trang-bi.md](trang-bi.md) mục 3.4) |
| 20 | **Thử thách nhánh:** 3 bước do sứ giả của phái giao, mỗi phái một chuyện. Nhánh đã chọn lúc bái sư nên nhiệm vụ này không còn mở chọn nhánh | kinh nghiệm, tiền và một món đồ phẩm Hiếm, thêm một Yếu Quyết của nhánh (chủ dự án duyệt 18/12/2026; bỏ điểm võ công) (nguồn Yếu Quyết chưa chốt, vo-cong.md mục 6) |
| 40 | **Chuyện của phái**, nối móc trong the-gioi.md | đồ phẩm Cực phẩm, linh thạch khóa |
| 60 | **Việc lớn của phái**, mở đường sang chương 2 | đồ phẩm Cực phẩm, danh hiệu |

Gợi ý chuyện mỗi phái (đều dùng map đang có, tới đợt 2 mới có map sơn môn):

- **Thiếu Lâm:** chuông đồng ở Đồng Nhân Trận bị trộm linh thạch; truy kẻ trộm qua Hắc Phong Lĩnh.
- **Võ Đang:** một nét bùa Phù Mã bị viết sai lan khắp giang hồ; tìm bản gốc ở Cổ Mộ Hoang.
- **Nga Mi:** người bệnh ở trấn có triệu chứng giống dịch Lục Ôn năm xưa; tìm thuốc giải và nguồn bệnh.
- **Đường Môn:** cơ quan Đường Gia bán cho quan phủ bị thổ phỉ dùng; thu hồi và tìm người bán lậu.
- **Ngũ Độc:** lần ra dấu vết kẻ trộm ổ cổ gây dịch Lục Ôn hai mươi năm trước; rửa tiếng cho phái.

Sứ giả của từng phái đứng cạnh Tịch Phong trong trấn, chỉ hiện với đệ tử của phái đó.

**Đổi môn phái** (chốt 16/12/2026, vo-cong.md mục 1.1) cũng đi qua dòng nhiệm vụ này: một nhiệm vụ đổi phái có phái đang ở, phái sẽ sang, cấp và các nhiệm vụ cần xong trước; bước cuối chỉ xong khi lệnh đổi phái chạy ở đúng NPC, giống bước bái sư hiện nay. Đề xuất: auto không nhận nhiệm vụ đổi phái. Schema và các điểm chờ chốt ở [trang-bi.md](trang-bi.md) mục 5.6, 7 và 11.9.

## 7. Phụ tuyến của NPC trong trấn

Mỗi NPC một chuỗi 2 đến 3 nhiệm vụ theo lai lịch trong the-gioi.md, thưởng đặc trưng của người giao:

| NPC | Chuỗi | Cấp | Thưởng cuối chuỗi |
|---|---|---|---|
| Thợ rèn Thiết Ngưu | Lò rèn nguội vì thiếu than linh thạch; tìm quặng, nanh sói, rồi rèn thử | 12 đến 30 | một món vũ khí cường hóa sẵn +5 |
| Dược sư Tố Vân | Hái thảo dược trên mình quái các vùng, cứu một người dân bị độc | 8 đến 35 | 20 bình Đan Trẻ Lại Hơi Hơi và 20 bình Đan Hút Hồn Mèo |
| Thương nhân Chu Phúc | Đòi nợ ở trại thổ phỉ, giành lại hàng bị cướp | 15 đến 40 | thêm 10 ô túi đồ |
| Bổ đầu Hàn Thiết | Ba tên tội phạm vượt ngục trốn trong ba vùng | 20 đến 50 | mở truy nã tinh anh (mục 9) |
| Đạo nhân Huyền Cơ | Thu mảnh huyết liên thạch để nghiên cứu Lõi Luân Hồi | 45 đến 60 | 1 Lõi Luân Hồi (lần trùng sinh đầu không phải chờ boss cấp 100) |
| Trưởng trấn Lâm Bá | Chuyện thời ông còn ở Thiết Vệ Quân; tìm đồng đội cũ | 30 đến 55 | danh hiệu, móc cho Thiết Vệ Quân ở đợt 4 |

Thưởng vĩnh viễn (ô túi, Lõi Luân Hồi) chỉ nhận một lần trong đời nhân vật, không lặp lại sau trùng sinh.

## 8. Hằng ngày

- Bảng cáo thị cạnh Bổ đầu (vật đã có trong trấn) mỗi ngày bày 3 việc theo cấp người chơi. Việc rút từ mẫu: hạ quái, thu vật phẩm, điều tra, mua thuốc gửi trấn, trên các map hợp cấp.
- Ngày tính theo GMT+7 như kinh-te.md. Việc của ngày được gieo tất định từ số ngày và tên nhân vật bằng RNG riêng, để không làm lệch chuỗi ngẫu nhiên chiến đấu và sim vẫn so được.
- Mỗi việc thưởng kinh nghiệm bằng khoảng 8 phút cày bãi hợp cấp, tiền, 1 linh thạch khóa. Xong cả 3 việc thì mở thêm một rương hằng ngày: 2 linh thạch khóa và 5 bình thuốc phẩm cấp hợp cấp.
- Việc chưa làm không dồn sang ngày sau. Đổi việc khác trên bảng tốn 1 bạc mỗi lần, tăng gấp đôi trong ngày.
- Auto tự nhận và làm, có ô tắt trong Chỉnh auto.

## 9. Truy nã

Giữ như hiện nay. Thêm **truy nã tinh anh** (mở bằng phụ tuyến của Bổ đầu): mỗi ngày 1 lần, hạ một quái tinh anh có tên riêng xuất hiện ở một bãi hợp cấp, thưởng gấp 4 truy nã thường và 1 linh thạch khóa.

## 10. Giao diện

- **Dấu trên đầu NPC:** chấm than vàng là có việc mới, chấm hỏi vàng là có việc để trả, chấm than xám là có việc nhưng chưa đủ cấp.
- **Sổ nhiệm vụ (phím L)** chia 5 tab theo dòng. Mỗi nhiệm vụ hiện:
  - lời kể của bước hiện tại;
  - danh sách bước, bước đã xong gạch đi;
  - tiến độ, thưởng;
  - nút "Tới nơi": thần hành nếu cần, rồi tự đi tới quái, NPC hoặc vật cần điều tra.
- **Theo dõi trên HUD:** tối đa 3 dòng, mặc định là chính tuyến, việc phái và một việc hằng ngày. Bấm vào dòng thì đi tới nơi như hiện nay.
- **Hội thoại:** khi trả bước gặp người, NPC nói một hai câu theo lời kể của bước đó, rồi mới hiện nút trả.
- **Vật điều tra:** vật phát sáng màu linh quang trên map (bia, lồng, xe, rương), cả bản 2D và 3D, kèm dấu trên minimap.

## 11. Auto

- Bật auto là tự làm mọi nhiệm vụ (chốt 15/12/2026): không còn chọn chế độ "ưu tiên nhiệm vụ, chỉ luyện công, giữ bãi", không có ô bật tắt từng dòng. Thứ tự: chính tuyến, môn phái, hằng ngày, phụ tuyến, truy nã, rồi luyện công ở bản đồ chọn trong Chỉnh auto (hoặc tự chọn theo cấp).
- Mọi bước chỉ dùng lệnh công khai: nhận, trả, nói chuyện (`g.talk`), điều tra (`g.interact`), đi tới, đánh, mua.
- Không đủ sức hạ boss thì bỏ qua sang dòng khác như hiện nay, quay lại khi mạnh hơn.
- Sim in thêm thời điểm xong từng hồi chính tuyến và số việc hằng ngày đã làm, để thấy auto không kẹt ở bước nào.

## 12. Dữ liệu và kiến trúc

- **Dữ liệu:** tách nhiệm vụ khỏi `World.cs` sang `Assets/Game/Core/Data/Quests.cs`.
  - `QuestDef`: id, dòng, người giao, cấp mở, phái (nếu là nhiệm vụ phái), nhiệm vụ cần xong trước, danh sách bước, thưởng.
  - `Step`: kiểu bước, đích (quái, NPC, vật điều tra, điểm trên map), số lượng, tỉ lệ rơi nếu là thu vật phẩm, lời kể, lời NPC khi trả bước.
  - Mẫu việc hằng ngày cũng ở file này.
- **Save:** tăng `SAVE_V` lên 6.
  - `c.quests` giữ các nhiệm vụ đang làm: id, bước hiện tại, bộ đếm.
  - `c.qdone` giữ danh sách id đã xong; `c.daily` thêm 3 việc của ngày và số việc đã xong.
  - Migrate từ `c.quest.idx`: mọi hồi chính tuyến trước `idx` coi như xong; hồi đang làm giữ bộ đếm hạ quái và bắt đầu ở bước đầu tiên.
- **Game:**
  - Một bộ xử lý tiến độ chung nghe các sự kiện hạ quái, nhặt đồ, nói chuyện, điều tra, tới nơi, mua.
  - Lệnh công khai: `acceptQuest(id)`, `turnIn(id)`, `talk(npcId)`; sau này thêm `rerollDaily()`. Điều tra, tới nơi, canh giữ không cần lệnh: đứng sát vật là tính.
  - Vật điều tra và vòng canh giữ được sinh trên map khi có người đang làm bước cần chúng.
- **Truy nã** giữ cấu trúc riêng như hiện nay, chỉ đưa vào sổ nhiệm vụ.

## 13. Lộ trình và cần chốt

| Đợt | Nội dung |
|---|---|
| N1 (đã làm ở bản web, chờ port) | Kiến trúc nhiều bước, `Quests.cs`, save bản 6, sổ nhiệm vụ 5 tab, dấu trên NPC. Viết lại 13 hồi chương 1 theo mục 5. Auto tự làm mọi nhiệm vụ, sim, mốc mới |
| N2 | Hằng ngày ở bảng cáo thị, phụ tuyến 6 NPC, truy nã tinh anh |
| N3 | Nhiệm vụ phái cấp 20, 40, 60; cấp 20 gắn với chọn nhánh ở đợt 1c |
| Sau | Danh vọng với từng phái (móc ở mục 7 của the-gioi.md), chương 2 theo hướng A cộng B (đợt 2) |

Đã chốt cả bảy điểm dưới đây theo đề xuất:

1. Năm dòng nhiệm vụ ở mục 3 và giới hạn nhận song song. Đề xuất giữ cả năm.
2. Kiểu bước ở mục 4. Đề xuất có cả canh giữ; không làm hộ tống và giải đố.
3. Bảng bước mới của 13 hồi chương 1 ở mục 5.
4. Hằng ngày: 3 việc mỗi ngày cộng một rương, đổi việc tốn tiền tăng dần.
5. Thưởng vĩnh viễn của phụ tuyến: thêm 10 ô túi, 1 Lõi Luân Hồi.
6. Danh vọng để đợt sau, chưa làm cùng nhiệm vụ.
7. Thứ tự làm: N1 trước, sau đó N2, N3.
