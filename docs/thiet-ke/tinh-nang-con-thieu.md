# Tính năng JX2 game còn thiếu

Tài liệu này so danh mục tính năng của Võ Lâm Truyền Kỳ 2 với Lạc Hà Kiếm Ký để chọn việc làm tiếp. Viết ngày 27/12/2026 từ hai đợt nghiên cứu của agent. Mức "đã có" kiểm bằng code và tài liệu thiết kế, chưa chạy game để thử từng hệ.

## 1. Cách làm và nguồn

Có ba nguồn tính năng và một nguồn trạng thái game.

- **Server offline**: `~/personal/jx2offline_tuan/extract/server/script/` (dưới đây viết tắt là `s/`). Agent duyệt thư mục theo hoạt động (`task`, `missions`, `newbattles`, `function`, `misc`, `vng`, `ksgvn`, `online`, `online_activites`, `isolate`, `pop`, `global`, `item`) và menu NPC chức năng ở bảy thành. Bảng biến task của VNG `s/online/viet_event/vng_task_control.lua` ghi mỗi tính năng một dòng chú thích, nên dùng được làm mục lục. Chữ Việt mã TCVN3, chữ Hán mã GBK (xem mục 1.1 của `jx2-yeu-quyet-mat-tich.md`).
- **Bản Trung (CN)**: hướng dẫn chính thức của Kingsoft (kefu.xoyo.com, jx2.xoyo.com) và tin 17173, 163 đến năm 2026.
- **Bản VNG**: mục lục Cẩm nang `volam2.vnggames.com/cam-nang/` và 31 trang tin tính năng.
- **Game hiện tại**: các tệp `Assets/Game/Core/Sim/Game.*.cs` (mỗi partial thường là một hệ), `Assets/Game/Core/Data/`, `Assets/Game/Core/Bot/`, tài liệu `docs/thiet-ke/` và CLAUDE.md.

Ghi chép đầy đủ, có đường dẫn từng tệp server và link web, nằm ở `~/personal/lackiem-scratch-backup/tinh-nang/offline.md` và `web.md`. Agent chỉ đếm sự kiện lặp lại hay có cơ chế riêng, bỏ các đợt sự kiện một lần.

Cột "Có ở" ghi nguồn có tính năng: server, CN, VNG. Tính năng chỉ có trên web thì ghi thêm "không có dữ liệu server", nghĩa là muốn làm thì phải tự đặt số. Độ lớn: nhỏ là một vòng, vừa là hai đến ba vòng, lớn là cả một hệ từ bốn vòng trở lên.

## 2. Tổng hợp

Sau khi gộp các dòng trùng giữa hai nguồn, mục 3 còn 147 tính năng, chưa kể bốn nhóm ở mục 5. Mỗi mảng ở mục 3 kể tên các tính năng đã có trước, rồi mới tới bảng các tính năng một phần và chưa có.

| Mức | Số | Có dữ liệu server | Không có dữ liệu server |
|---|---|---|---|
| Đã có | 49 | 49 | 0 |
| Một phần | 20 | 17 | 3 |
| Chưa có | 78 | 67 | 11 |

Phần đã có tập trung ở trang bị dưỡng thành, chuỗi phó bản Hỏa Phụng, boss theo giờ, thời trang, thú cưỡi và kinh tế giang hồ. Phần thiếu dồn vào việc lặp hằng ngày, hằng tuần, các phó bản nhỏ, PvP có tổ chức, Bạn Đồng Hành, kỹ năng sống và giai đoạn sau trùng sinh.

## 3. Theo mảng

### 3.1. Việc hằng ngày, hằng tuần, vật phẩm lấy kinh nghiệm

Đã có: Đưa thư hằng ngày; Quà online; Năng động; Trồng cây Bát Nhã, Tứ Linh, Bồ Đề (chưa có ủy thác trồng cây).

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Võ Lâm Bảo Hạp | server, VNG | Đã có (27/12/2026, `docs/thiet-ke/ngoi-sao-bao-hap.md`) | vừa | Server: hộp rơi từ hoạt động (nhiệm vụ diệt quái hằng tháng, đốt pháo hoa thứ 5 tới CN), đổi 10, 100, 999 hộp kèm vàng lấy Chìa Khóa Thanh Đồng, Bạch Ngân, Vàng, trần 180.000 vạn kinh nghiệm mỗi tuần (`s/online/viet_event/volambaohap/head.lua`). VNG bản sau: nhận từ Tiếu Ngạo Giang Hồ Lục mỗi 3 phút online trong ba khung giờ, tối đa 100 hộp mỗi ngày và 700 mỗi tuần. Cần cấp 79, đủ chiêu 55 |
| Nữ Oa Bảo Hạp | server, VNG | Đã có (27/12/2026, `docs/thiet-ke/ngoi-sao-bao-hap.md`) | nhỏ | Hộp mua ở Ngự Các, mở ra kinh nghiệm, chân khí, công trạng, trần 100 hộp mỗi ngày. Server có đủ luật ở `s/online_activites/2010_03/activites_01/item/item_nvwabaohe.lua` (2/1/30154, Ngự Các 2 xu) |
| Ngôi Sao May Mắn | server, VNG | Đã có (27/12/2026, `docs/thiet-ke/ngoi-sao-bao-hap.md`) | nhỏ | Dùng ở bảy thành, mỗi ngày 8 tới 24 lần (VNG 16), cho kinh nghiệm, chân khí, công trạng, có thưởng ở lần thứ 16 (`s/online_activites/2010_04/activities_01/item/item_luckystar.lua`). Có món này thì mở được nguồn quyến rũ đang treo ở `thoi-trang.md` dòng 310 |
| Trị Quốc Bình Thiên Hạ | server (một phần), VNG | Chưa có | vừa | NPC Thần Thú nhận bốn nhóm vật phẩm ngày (Cúng Tế, Trị An, Thủy Lợi, Luyện Đơn), mỗi nhóm 3 lần, đổi kinh nghiệm, chân khí, điểm đồng hành. Server có biến task và NPC Tứ Linh Thú (`s/online/viet_event/tulinhthu_npc/`), cần đọc kỹ trước khi chốt |
| Trượng Kiếm Thiên Nhai | server, VNG | Chưa có | vừa | Gieo xúc xắc đi vòng bàn cờ, mỗi ô một việc, thưởng tăng theo số vòng trong tuần. Server là `s/global/state_chess.lua`, có nút tốn Huân chương anh hùng để bỏ qua ô |
| Nhiệm vụ Võ Lâm Sứ Giả | server, CN, VNG | Đã có (`su-gia-thuong-hoi.md`, 27/12/2026) | nhỏ | Mỗi ngày 5 lượt cá nhân hay 3 lượt tổ đội, thưởng Thần Nông Đơn, Tiêu Kiếp Tán (`s/task/richangrenwu/`) |
| Nhiệm vụ Thương Hội, danh vọng Thương Hội | server, CN, VNG | Đã có chuỗi việc (`su-gia-thuong-hoi.md`, 27/12/2026; 29/12/2026 đủ 22 việc hạ quái, báo tin ngoài thành, thưởng tiền ×3, 2 linh thạch, 2 Hộp Quà Sự Kiện, bỏ nộp Nữ Oa Bảo Hạp); server không còn danh vọng Thương Hội riêng | vừa | Chủ Thương Hội ở mọi thành giao chuỗi việc, server 60 việc mỗi ngày (VNG ghi 20) (`s/task/tasklink/`, `s/pop/npc_shanghuilianmeng.lua`) |
| Hoạt động cuối tuần | server | Chưa có | vừa | Giúp Đại Tống tìm quân bị, chuyển hàng, đổi công lao ở Binh Mã Chỉ Huy Sứ, vật gọi boss (`s/task/weekend/`) |
| Vận tiêu, cướp tiêu | server, CN, VNG | Một phần | vừa | Đã có danh vọng Thiên Hành Tiêu Cục (`Game.DanhVong.cs`). Chưa có việc hộ tống tiêu xa và Thiên Âm cướp tiêu (`s/pop/escort.lua`) |
| Tàng Bảo Đồ, nhiệm vụ sát thủ | server, CN, VNG | Đã có | vừa | Truy nã sát thủ ở Bộ đầu, Sát Thủ Lệnh ở Trác Thiên Hành, đào Tàng Bảo Đồ, Pháo hoa gọi sát thủ đầu mục (`Game.SatThu.cs`, `docs/thiet-ke/mat-that-sat-thu.md`). Chưa có bảng hạng và Tàng Bảo Đồ danh vọng (`s/pop/treasure.lua`) |
| Thất Lạc Nhai Chiến | server (một phần), VNG | Chưa có | vừa | Từ 19 tới 20 giờ đánh quân Thiên Âm Giáo lấy điểm, đổi danh vọng thế lực ba phe. Map Thất Lạc Nhai đã có |
| Boss Hoàng Kim | server, CN, VNG | Chưa có | vừa | Thứ Bảy, CN lúc 14 giờ 30 và 20 giờ ra một trong bốn boss, rơi Mật Tịch Tiêu Dao (`s/online/liangshanboss/`, 黄金BOSS) |
| Thần Tài Bảo Rương, Mộc Rương, Tụ Bảo Trai theo kỳ | server, VNG | Chưa có | vừa | Mộc Rương nhận từ online và chiến trường, 25 cái ghép Tàng Rương, mở ra Kim Rương, Bạch Kim Rương, Thần Tài Bảo Rương. Tụ Bảo Trai là tiệm đổi thưởng tích lũy (`s/online_activites/treasure_box/`, `s/ksgvn/event/tubaotrai/`). Trong game Tụ Bảo Trai mới chỉ là danh vọng |
| Pháo hoa theo giờ | server, VNG | Một phần | nhỏ | Pháo Hoa mới là món của Sự kiện tháng. Chưa có việc đốt pháo hoa trong ba khung giờ để nhận kinh nghiệm (`s/online/viet_event/firework_10/`) |
| Vận May Mỗi Ngày, Thầy Bói | server, VNG | Chưa có | nhỏ | Mỗi ngày một điểm may 70 tới 200 nhân kinh nghiệm của các việc ngày, đổi quẻ ở Thầy Bói (`s/vng/vanmay_daohuu/`) |
| Trái cây mùa vui | server, VNG | Chưa có | nhỏ | Nộp trái cây từ trồng cây cho Đường Minh Thành ở Tuyền Châu đổi kinh nghiệm, chân khí (`s/online/plant/`) |
| Bách Bảo Rương | server | Chưa có | vừa | Rương nhiều cách mở (`s/ksgvn/event/bachbaoruong/`) |
| Hộp may mắn ngày, thẻ sưu tập, Túi May Mắn, xổ số | server | Chưa có | nhỏ | Các trò may rủi nhỏ (`s/function/lucky_box/`, `s/online/collect_card/`, `s/task/happiness_bag/`, NPC Thái Phiếu Tiên Tử) |
| Đặt cược, lôi đài đặt cược | server, VNG | Một phần | nhỏ | Đã có oẳn tù xì cược linh thạch (`Game.Folk.cs`). Chưa có cược Thiên Kiêu Lệnh ở Tây Dương Truyền Giáo Sĩ và lôi đài đặt cược |
| Nhiệm vụ Đồng Hành | server | Chưa có | vừa | Mỗi ngày một việc, đủ 365 việc có thưởng cuối (`s/vng/nhiemvudonghanh/`) |
| Nhiệm vụ Làm Giàu | server | Chưa có | nhỏ | Chủ Thương Hội giao việc ngày, có thể nộp Nữ Oa Bảo Hạp (`s/vng/nhiemvulamgiau/`) |
| Sinh Tử Vô Ngã | server, VNG | Chưa có | vừa | Nhiệm vụ ngày, điểm nộp ngày, thưởng mốc (`s/vng/sinhtuvonga/`) |
| Tụ Bảo Bồn | server (Tết 2016), VNG | Chưa có | nhỏ | Thả Đồng Tiền Cát Tường lấy điểm Phong Hoa, sinh phần quà ai cũng nhặt được (`s/isolate/online_activites/spring_festival/2016_02/`) |
| Yến Tiệc Thỏ Nướng | VNG | Chưa có | nhỏ | Không có dữ liệu server, chỉ có biến task |
| Thẻ tháng Hoàng Đạo Cung, Hoạt Dược Độ, Giang Hồ Tạ Lễ | VNG, CN | Một phần | nhỏ | Không có dữ liệu server. Năng động của game đã làm phần việc ngày cho điểm |
| Giang Hồ Tầm Trân | CN | Chưa có | nhỏ | Không có dữ liệu server. Thẻ tìm bảo, chọn lấy ngay hay thử nhân đôi |

### 3.2. Phó bản

Đã có: Tàng Kiếm Sơn Trang; Vạn Kiếm Trũng; Địa Huyền Cung; Lương Sơn; Thái Nhất Tháp và bản Anh Hùng; Kiếm Đãng Yến Vân.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Mật thất sư môn | server, CN | Đã có | vừa | Bảy phái, 9 độ khó × 9 ải, rương tín vật mỗi tuần, đổi bộ 4, 5 và tàn quyển (`Game.MatThat.cs`, `docs/thiet-ke/mat-that-sat-thu.md`). Chưa có cơ quan riêng từng hệ phái |
| Sát Thủ Đường | server, CN, VNG | Đã có | vừa | 12:30 và 21:00, vé 8 vàng, Hương chủ, Phó Đường chủ, Lý Đại Chủy, rương, mảnh mật tịch, nhiệm vụ Đường Minh Đức (`Game.SatThuDuong.cs`, `docs/thiet-ke/mat-that-sat-thu.md`). Chưa có chế độ đồ sát giữa người chơi |
| Thái Hư Ảo Cảnh | server, CN, VNG | Chưa có | vừa | 30 ải, mỗi ải diệt 75 quái; Bát Quái bài đổi kinh nghiệm, danh vọng, Thiên Thạch, mỗi loại 20 lần ngày (`s/太虚幻境/`) |
| Thông Thiên Đỉnh | server, CN, VNG | Chưa có | vừa | Bảy ải liên tiếp rồi mở bảo rương (`s/missions/hunduantongtianding/`, `s/item/item_ttd/`) |
| Tây Bắc quan ải, Yến Tiệc Long Môn | server, VNG | Chưa có | lớn | Năm ải ở Tây Bắc, trong đó có Yến Tiệc Long Môn đánh Lý Nguyên Khánh (`s/missions/northwest_mission/`, `dragon_door_feast/`) |
| Thí Luyện Tứ Linh | server, VNG | Chưa có | vừa | Thử luyện ở Bắc Đẩu Lão Nhân bằng Thiên Kiêu Lệnh, khiêu chiến bốn boss Tứ Linh (`s/missions/siling_trial/`). Cần Bạn Đồng Hành trước |
| Đạo Mộ Mê Thành | server | Chưa có | vừa | Phó bản ở Thất Lạc Nhai (`s/isolate/functions/daomu_micheng/`) |
| Thiên Hạc Tháp | server | Chưa có | vừa | Tháp cho kinh nghiệm, chân khí có trần ngày (`s/online/qianhe_tower/`). Tên Việt là tên dịch tạm |
| Tử Quang Các | server, VNG | Chưa có | lớn | Server là ải bang có rương và Tử Quang Lệnh (`s/missions/tong_mission/`). VNG là tích điểm Tử Quang đổi kinh nghiệm |
| Mai Trang Địa Lao, Trấn Yêu Thất, Thần Điện | server | Một phần | vừa | Map đã có trong `Data/Jx2Maps.cs`, chưa có kịch bản |
| Vạn Kiếm Trũng Khiêu Chiến | VNG | Một phần | vừa | Vạn Kiếm Trũng thường đã có. Bản khiêu chiến cho đội 5 hệ phái chưa thấy dữ liệu server |
| Phó bản trợ thủ, quét nhanh | CN | Một phần | vừa | Không có dữ liệu server. Auto của game đã chạy Kiếm Đãng Yến Vân, boss và chiến trường (`Core/Bot/`) |
| Phạm Thiên Lâm | CN | Chưa có | vừa | Server chỉ có tên trong `s/missions/taiyi/head.lua` |
| Li Đảo Bí Cảnh | CN, VNG | Chưa có | lớn | Không có dữ liệu server. Game mới dùng tên này làm nguồn nguyên liệu Dung Luyện |
| Bản Đồ Ma Vực | VNG | Chưa có | vừa | Không có dữ liệu server |
| Sơn Hà Huyễn Cảnh, Đồng Tâm Trận, Thánh Địa Mê Cung, Phá Trận Tuyết, Long Hổ Đường | CN, VNG | Chưa có | lớn | Không có dữ liệu server |

### 3.3. Chiến trường và PvP

Đã có: Chiến trường Tống Liêu, trận chính Nhạn Môn Quan; PK tự do và đồ sát.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Thế Lực Ba Phe, phần còn lại | server, VNG | Một phần | vừa | Đã có gia nhập, danh vọng, ba tiệm, gtask 313 tới 317 (`Game.BaPhe.cs`). Chưa có bản đồ bảo vệ thế lực, Thiên Âm Thám Bí, nhiệm vụ thế lực (`s/三国势力/`, `s/missions/yp/`) |
| Thiên Môn Trận | server, CN, VNG | Chưa có | lớn | Hai phe giành điểm chiếm trận, hạ boss cộng thời gian chiếm (`s/missions/tianmenzhen/`). Nhiều đồ đang ghi "game chưa có" ở `Data/ItemLooks.cs` |
| Chiến trường Chân Ma | server, VNG | Chưa có | lớn | Diệt binh ma hóa, phá Tế Đàn Trận Nhãn bằng Ma Thạch (`s/function/zq_battles/`) |
| Tài Nguyên Chiến | server, CN, VNG | Chưa có | vừa | Dùng công cụ thu tài nguyên làm nhiệm vụ, 6 việc mỗi ngày (`s/newbattles/newresourcebattle/`) |
| Ba trận phụ Thôn trang, Thảo cốc, Pháo đài | server, VNG | Chưa có | lớn | Chủ dự án chốt chỉ làm trận chính (`chien-truong.md` mục 1) |
| Lôi đài 2 chọi 2, 3 chọi 3, tổ đội, hỗn chiến | server, CN, VNG | Một phần | vừa | Đã có 1 chọi 1 với đấu thủ máy (`Game.Duel*.cs`). Server có đấu đội, hỗn chiến, liên đấu 3v3 (`s/missions/bw/`, `s/missions/nvn/`) |
| Tỷ Võ Đại Hội | server, CN | Chưa có | lớn | Giải đơn và liên đấu, Huy Chương Võ Lâm Tranh Bá đổi Thiên Cang Lệnh, Mảnh Diệu Dương (`s/biwudahui/`). Luận Kiếm Đại Hội, Ngũ Tuyệt Tranh Bá chỉ có ở CN, không có dữ liệu server |
| Ân Oán Đài | server, VNG | Chưa có | vừa | Hai phe trận 10 phút, bậc tuyết hận cộng sức (`s/missions/eyt_battle/`) |
| Diễn Võ Trường ba phe | server (một phần), VNG | Chưa có | vừa | Xây Tế Đàn trong tuần, thứ Bảy đánh giành cờ. Server có NPC Diễn Võ lệnh bài ở `s/pop/2012/` |
| Đua thuyền rồng | server | Chưa có | vừa | Đua thuyền Tống Liêu, thuyền lửa, sương mù (`s/missions/dragonboat2011/`) |
| Ném tuyết | server | Chưa có | nhỏ | Đấu trường tuyết, boss Thiên Sơn Tuyết Yêu (`s/online/snowbattle/`) |
| Việt dã Ngô Việt Lão Tổ | server | Chưa có | vừa | Chạy theo đội, đánh Ngô Việt Lão Tổ (`s/online/crosscountry/`) |
| Thiên lao | server | Chưa có | nhỏ | PK đỏ bị giam, xem ngày chịu phạt, hối lộ cai ngục (`s/task/prison/`) |
| Đoạt Bảo Kỳ Binh, Trục Lộc Cửu Châu | CN | Chưa có | lớn | Không có dữ liệu server |

### 3.4. Nuôi dưỡng nhân vật

Đã có: Môn phái và bái sư; tẩy điểm, trị thương ở Dã Tẩu; khinh công; kinh mạch tới Võ Thánh; mật tịch, yếu quyết, Chân Võ Mật Tịch; sát khí, trị PK; thể lực, tinh lực; ủy thác offline; độ thân thiết với người chơi ảo; Tẩy Tủy Đơn.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Chuyển sinh bốn hướng, Hỗn Nguyên Công, Cửu Chuyển Huyền Công | server, CN, VNG | Một phần | vừa | Đã có trùng sinh và bộ ngoại trang chuyển sinh (`Game.ChuyenSinhTrang.cs`). Chưa có Hỗn Nguyên Công luyện 10 thành, phong hiệu theo hướng, luyện mỗi tuần tốn 2 tỷ kinh nghiệm (`s/online/jiuzhuanxuangong/`) |
| Tứ Linh Phục Sinh, Thăng Tiến Phục Sinh, Chuyển Sinh Đơn | server, VNG | Chưa có | lớn | Chuỗi sau chuyển sinh: nộp vật phẩm, nhiệm vụ ngày, nhận phong hiệu, ngoại trang, thú cưỡi (`s/vng/nhiemvuphucsinh2/`) |
| Bạn Đồng Hành | server, CN, VNG | Chưa có | lớn | Thú đồng hành có tư chất, chiêu, cho ăn, rèn luyện, so tài, vượt ải, phục sinh (`s/pet/`, `s/online/viet_event/pet_fighting/`, `pet_instance/`). Game mới có Linh Điêu của Thúy Yên |
| Giáng Linh Thuật | server, VNG | Chưa có | vừa | Biến thân thành đồng hành để đánh bằng chiêu của nó (`s/skill/宠物技能/降灵术.lua`). Cần Bạn Đồng Hành |
| Kinh Nghiệm Hóa Cảnh | server, CN, VNG | Chưa có | vừa | Sau cấp tối đa đổ kinh nghiệm kích từng mạch, tốn Linh Phách Đơn, Hồi Tiên Đơn (`s/misc/fair/`) |
| Truyền Công, Dưỡng Sinh Thuật | server, VNG | Chưa có | nhỏ | Đội luyện đan ở Đơn Lư Nguyệt Lượng Thố nhận kinh nghiệm theo số người (`s/online/abluemoon/`) |
| Đổi điểm chân khí ngày, tẩy điểm chân khí | server, VNG | Chưa có | nhỏ | Đổi ở Bắc Đẩu Lão Nhân; server chỉ có biến task |
| Danh hiệu | server, CN, VNG | Một phần | vừa | Đã có danh hiệu sư môn 7 bậc (`Data/Points.cs`). Chưa có danh hiệu hoạt động, chiến trường, sự kiện có thuộc tính |
| Kinh mạch tầng 8, 9 | VNG | Chưa có | vừa | Không có dữ liệu server |

### 3.5. Trang bị

Đã có: cường hóa, sửa, phân giải; dưỡng thành, trùng luyện; đá quý; Văn Sức; Thương Hải Di Châu; đồ sư môn bộ 1 tới 4 và đồ chiến trường; Kim Xà 1 tới 7 sao; Hào Hiệp; Hỏa Phụng; Uẩn Linh; Dung Luyện; kích hoạt vũ khí cấp 76, Ma Đao Thạch; thú cưỡi, Chiến Tượng.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Bát Quái, khảm linh thạch | server, CN, VNG | Chưa có | lớn | Tụ Linh Đỉnh luyện linh thạch 7 cấp, khảm vào đồ thành bộ Bát Quái (`s/item/lingshixiangqian.lua`, `s/task/bagua/`). Đã có món Linh Thạch Nguyên Thạch; `mon-pho-ban.md` mục 3 đổi tên viên khảm thành Linh thạch (Khảm) |
| Trang bị Linh Đồ | server, CN, VNG | Một phần | vừa | Có món Linh Đồ trong bảng thưởng phó bản. Chưa có rèn và tách Linh Đồ; cần soát lại |
| Nâng cấp vũ khí, giáp đời đầu | server, VNG | Một phần | vừa | Đã có Thương Ưng, Chiến Cuồng lên Hào Hiệp (`Game.TrangBiBo.Ct.cs`); từ 29/12/2026 có nguồn Diệu Dương, Thiên Cung, Chiến Cuồng ở ba tiệm equip_shop của server: tiệm 13 mở bằng Thiên Môn Kim Lệnh (đổi thẳng, nâng Long Đằng, Phụng Vũ, Hạo Nguyệt, Cửu Châu, trang sức lên Toái Hoàng), tiệm 3027 mở bằng Ma Tinh (Toái Hoàng lên Thiên Cung), Tiệm Chiến Cuồng 3034 ở Đới Tông (`Game.TrangBiBo.Dd.cs`, `trang-bi-su-mon-chien-truong.md` mục 10.3). Chưa có Thiên Chi Viêm Đế, Vô Song, Ngự Long, Phi Yến, Việt Yến (`s/vng/weapon_upgrade/`) và nón, áo, quần Chiến Cuồng lên Hào Hiệp (chuỗi `zk_main.lua`) |
| Vũ khí Linh Phách, hiệu ứng vũ khí | server, VNG | Chưa có | vừa | Ép Linh Phách vào vũ khí đang dùng (`s/weaponeffect/`) |
| Nâng trang sức Thái Hư | server | Chưa có | vừa | Dùng chùy ở Linh Bảo Sơn mỗi ngày một lần (`s/task/taixu_jwl_up/`) |
| Ngũ Hành Thiên Nghi, Đá Ngũ Hành | server, CN | Chưa có | vừa | Mua bàn, chế Đá Ngũ Hành khảm vào đồ (`s/pop/npc_smjj.lua`) |
| Đồ Phổ | server | Chưa có | nhỏ | Ghép mảnh thành Túi Đồ Phổ, gọi boss (`s/function/zk_update/`) |
| Đồ đời sau của CN, VNG | CN, VNG | Chưa có | lớn | Không có dữ liệu server: cường hóa +20, Kim Xà 8 tới 10, Thanh Long, Vô Song Chiến Thần, Uy Hổ, Thiên Dực, tẩy luyện, Tinh Ngọc, Binh Phách, Ngũ Hành Chiến Ấn |

### 3.6. Kỹ năng sống

Đã có: không. Món của kỹ năng sống mà nhiệm vụ đòi hiện bán ở Ngự Các.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Kỹ năng thu thập | server, CN, VNG | Chưa có | lớn | Đốn gỗ, thuộc da, hái thuốc, đào khoáng, kéo tơ, canh tác, tập linh; NPC dạy ở mọi thành (`s/caiji/`) |
| Kỹ năng chế tạo | server, CN, VNG | Chưa có | lớn | Rèn binh khí dài, ngắn, may, chế mũ, quần, luyện bùa, phối chế, nấu ăn (`s/lifeskill/`, NPC Vân Du Đạo Nhân, Ngự Trù) |
| Ủy thác thu thập | server | Chưa có | nhỏ | Thuê người thu thập hộ (`s/tishencaiji/`) |
| Túi chuyên dụng cho nguyên liệu | CN | Chưa có | nhỏ | Không có dữ liệu server |

### 3.7. Nhiệm vụ và cốt truyện

Đã có: nhiệm vụ tân thủ và nhập môn; nhiệm vụ sư môn, lệnh bài sư môn; chuỗi Hỏa Phụng, Vạn Linh Đài.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Cốt truyện thế giới, Sơn Hà Xã Tắc | server, CN, VNG | Một phần | lớn | Đã có tới cấp 30, tiếp theo là Kiếm Môn quan (`nhiem-vu-jx2.md`). Server có 187 tệp ở `s/task/world/` |
| Nhiệm vụ toàn cục gtask | server | Một phần | vừa | Mới nhập gtask của Hỏa Phụng, Ba Phe (`s/task/global_task/`) |
| Nhiệm vụ ngẫu nhiên | server | Chưa có | nhỏ | `s/task/random/` |
| Hỏi đáp võ lâm với Bách Hiểu Sinh | server | Chưa có | nhỏ | `s/task/question/` |
| Tu luyện ở Thiên Ba Dương phủ | server | Chưa có | nhỏ | `s/task/practice/` |
| Nhiệm vụ linh thạch | server | Chưa có | nhỏ | Chuỗi của Mạc Đại, Mạc Nhị, Mạc Tam (`s/task/lingshi_task.lua`), đi cùng Bát Quái |

### 3.8. Boss và sự kiện theo lịch

Đã có: Boss thế giới; Boss Lan Hoa; Boss sư môn; Sự kiện tháng (12 tháng).

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Trò riêng của từng dịp lễ | server, CN, VNG | Một phần | vừa | Chủ đề lễ đã gộp vào Sự kiện tháng. Chưa có trò riêng như Niên Thú, Đón Thần Tài, Thất Tịch, Trung Thu, cây thông Noel (`s/online/春节活动/`, `圣诞节活动/`, `qixi0x/`) |
| Boss Dị Tượng, Thiên Tầm Tháp, Thánh Hỏa Đàn | CN, VNG | Chưa có | vừa | Không có dữ liệu server |

### 3.9. Phúc lợi, tiện ích, cửa hàng, vật phẩm

Đã có: Ngự Các, Ngự Các khóa; Thủ khố, rương mở rộng; Xa phu, Thần Hành Phù, Thiên Lý Truyền Âm; chợ, đấu giá, bày sạp; hảo hữu, tổ đội; bảng xếp hạng; các tiệm đổi điểm.

| Tính năng | Có ở | Trong game | Độ lớn | Ghi chú |
|---|---|---|---|---|
| Quà tân thủ, quà theo cấp | server, CN | Chưa có | nhỏ | `s/global/newbie_gift.lua`; `phuc-loi.md` mục 4 để sau |
| Tái Xuất Giang Hồ | server | Chưa có | nhỏ | Thưởng cho người quay lại (`s/vng/taixuatgiangho.lua`) |
| Thuốc nhân kinh nghiệm | server, VNG | Một phần | nhỏ | Bạch Câu Hoàn đã dùng được. Tam Thanh Hoàn, Lục Thần Hoàn đổi thời gian rời mạng ra điểm sư môn, danh vọng từ 27/12/2026 (`docs/thiet-ke/mon-chua-co.md` mục 14). Thần Nông Đơn chỉ để bán |
| Thế Thân Phù | server, CN | Chưa có | nhỏ | Chết trong phó bản thì hồi sinh tại chỗ (`s/item/standin_doll.lua`) |
| Chiêu Yêu Phù, vật gọi boss | server | Chưa có | nhỏ | `s/item/zhaoyaofu.lua`, `s/task/weekend/item_callboss_*.lua` |
| Hồng bao, lì xì | server | Chưa có | nhỏ | `s/item/dahongbao.lua` |
| Thương nhân thần bí | server | Một phần | nhỏ | Ngoại trang đã có tiệm. Chưa có thu đổi Quân dụng |
| Hành Cước Thương Nhân | server | Một phần | nhỏ | Đổi lệnh bài lấy bí kíp đã có (`Game.HanhCuoc.cs`). Chưa có nhiệm vụ thu thập |
| Bán giờ vàng ở Ngự Các | server | Một phần | nhỏ | Ngự Các đã có. Chưa có hàng giảm giá theo giờ, giới hạn ngày (`s/vng/saleoff/`) |
| Ngân phiếu thu mua ở Tiền Trang | server | Chưa có | nhỏ | `s/ksgvn/event/nganphieu/` |
| Tích lũy tiêu xu, đổi thưởng tích lũy | server | Chưa có | nhỏ | `s/ksgvn/event/spendmoney/`, `s/vng/tichluydoithuong/` |
| Gói VIP, Bạch Kim Lệnh, Chí Tôn Vương Lệnh, Lôi Hổ Lệnh | server, VNG | Chưa có | vừa | Là tính năng trả tiền thật. Nếu làm thì thành gói phúc lợi mua bằng linh thạch (`s/vng/vipcare/`, `s/vng/chitonvuonglenh/`) |
| Hộp thư | server, VNG | Chưa có | nhỏ | `s/misc/mail_carrier.lua`; ít cần khi chơi một mình |

## 4. Đề xuất thứ tự làm

Tiêu chí là có dữ liệu server đầy đủ, đáng chơi khi chơi một mình có auto, và dựng lại được trên hệ sẵn có. Phó bản mới nào cũng phải có thẻ ở tab Hoạt động ngay trong đợt đó (quy tắc 8 của CLAUDE.md).

1. **Ngôi Sao May Mắn**: việc nhỏ, đủ số ở server, và mở luôn nguồn quyến rũ đang treo ở `thoi-trang.md`.
2. **Võ Lâm Bảo Hạp**: dùng lại đường trao hộp của Sự kiện tháng và Quà online; khi duyệt chỉ cần chọn cách nhận hộp theo server hay theo bản VNG.
3. **Nhiệm vụ Võ Lâm Sứ Giả**: việc nhỏ cho mỗi ngày mà auto làm được bằng các lệnh nhiệm vụ đã có.
4. **Nhiệm vụ Thương Hội và danh vọng Thương Hội**: NPC Thương Hội lão bản đã đứng ở mọi thành mà chưa có việc gì.
5. **Mật thất sư môn**: thêm một vòng lặp tuần cho sư môn và chạy được trên khung phó bản chung `Game.Dungeon.cs`.
6. **Sát Thủ Đường**: map đã có, bot PK đồ sát đã có, và đây là nguồn mảnh mật tịch, đồ sư môn bộ 4.
7. **Thông Thiên Đỉnh**: bảy ải thẳng, dựng nhanh trên khung phó bản chung.
8. **Thái Hư Ảo Cảnh**: phó bản đội hằng ngày, có tổ đội bot sẵn, và cho nguồn Thiên Thạch, danh vọng qua Bát Quái bài.
9. **Boss Hoàng Kim**: dùng lại khung Boss thế giới và đám đông ảo, chỉ đổi lịch sang cuối tuần và bảng rơi.
10. **Thần Tài Bảo Rương và Mộc Rương**: cho chiến trường và thời gian online thêm phần thưởng ngày có trần rõ ràng.
11. **Kinh Nghiệm Hóa Cảnh**: dữ liệu `s/misc/fair/` đủ, và đây là chỗ tiêu kinh nghiệm hậu kỳ khi đã đủ cấp.
12. **Hỗn Nguyên Công và Cửu Chuyển Huyền Công**: lấp phần còn thiếu của trùng sinh mà không thêm hệ mới.
13. **Tàng Bảo Đồ và nhiệm vụ sát thủ**: việc ngày có bản đồ kho báu, hợp với auto đi theo điểm.
14. **Hoạt động cuối tuần**: thêm vòng lặp tuần đi cùng chiến trường Tống Liêu.
15. **Thiên Môn Trận**: PvP phe chạy bằng bot PK chung và khung chiến trường, đồng thời làm có nguồn cho nhiều đồ đang ghi "game chưa có".
16. **Bạn Đồng Hành**: hệ lớn nhưng là gốc của Giáng Linh Thuật, Thí Luyện Tứ Linh, phó bản thú và Trị Quốc Bình Thiên Hạ.
17. **Bát Quái và khảm linh thạch**: món Linh Thạch Nguyên Thạch đã rơi mà chưa có công dụng.
18. **Lôi đài đội và Tỷ Võ Đại Hội**: mở rộng lôi đài 1 chọi 1 sang đấu đội và giải đấu bằng bot đã có.
19. **Tây Bắc quan ải và Yến Tiệc Long Môn**: phó bản lớn kế tiếp, có đủ kịch bản ải trong server.
20. **Kỹ năng sống**: thay việc bán món kỹ năng sống ở Ngự Các bằng nghề thật, nhưng nên chốt cách ghép với Tiểu Thế Giới trước.

## 5. Không làm hoặc cần chủ dự án quyết

- **Tính năng vận hành máy chủ**: mã mời, CDKey, chuyển server, gộp server, quốc tịch, đền bù, tự kick tài khoản, khóa trang bị, độ phồn vinh server, sự kiện máy chủ mới. Game chơi một mình nên không cần.
- **Liên server**: chiến trường liên server, Nhạn Môn Quan và Pháo Đài liên server, Hiệp Lộ Tương Phùng, Ân Oán Đài liên server, lôi đài liên server, boss liên server. Bản thường của các trận này đã nằm ở mục 3.3; muốn có bản liên server thì phải giả lập bằng người chơi ảo, cần chủ dự án quyết.
- **Bang hội**: lập bang, Đồ Đằng, phúc lợi bang, Bang Hội Vinh Danh, Bang Hội Tinh Anh, Long Hổ Tranh Hùng, Công thành chiến, Yến tiệc bang, Loạn chiến bang hội, boss bang, ải bang Tử Quang Các. Chủ dự án đã thay Bang Hội Vinh Danh bằng hạng phe (`mon-pho-ban.md` mục 3), nên cả mảng này cần quyết lại trước khi làm.
- **Kết hôn, sư đồ với người chơi ảo**: server có đủ dữ liệu (`s/结婚/`, `s/task/marriage/`, `s/master_prentice/`), và game đã có độ thân thiết với bot. Cần chủ dự án quyết có muốn quan hệ này với người chơi ảo không. Tình duyên và treo máy trên mây của CN cũng thuộc nhóm này.
