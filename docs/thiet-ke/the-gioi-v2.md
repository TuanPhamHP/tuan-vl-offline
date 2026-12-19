# Thế giới mở rộng (đợt 19/12/2026)

Chủ dự án giao ngày 19/12/2026: dựng hệ thống nhiệm vụ, map, quái vật lấy Võ Lâm Truyền Kỳ 2 làm chuẩn, theo bộ tài liệu tham chiếu chủ dự án gửi (bản sao ở `docs/tham-khao/vltk2/`). Chủ dự án vắng lúc làm nên các quyết định dưới đây do agent tự chốt; chỗ nào chủ dự án muốn khác thì sửa ở đây trước rồi sửa dữ liệu.

File này là phần chung và là hợp đồng giữa các phần việc. Chi tiết từng mảng ở `ban-do-v2.md` (map, thành thị), `quai-vat-v2.md` (quái), `nhiem-vu-v2.md` (nhiệm vụ).

## 1. Nguyên tắc

1. **Học cấu trúc, nhịp độ, cơ chế; nội dung tự viết.** Bộ tài liệu tham chiếu tự ghi quy tắc này (mục "Quy tắc cho agent" của `00-README.md`), và hướng hình ảnh chủ dự án chốt 18/12/2026 cũng vậy: không chép tranh, model, bố cục map hay thiết kế quái của game khác.
2. **Tên giữ được:** địa danh có thật (Biện Kinh, Thành Đô, Tuyền Châu, Tương Dương, Dương Châu, Đại Lý, Nhạn Môn Quan, Kiếm Môn Quan, Kiếm Các, Vũ Di Sơn, Thanh Thành Sơn, Phong Đô, Vân Mộng Trạch, Lương Sơn Bạc, Nhị Long Sơn), nhân vật lịch sử và văn học cổ (Khấu Chuẩn, Phạm Trọng Yêm, Dương Nghiệp, Xa Thái Quân, Tống Giang), tên môn phái võ hiệp chung (Thiếu Lâm, Võ Đang, Nga Mi, Cái Bang, Đường Môn, Ngũ Độc), tên loài và chức danh thường (Thỏ rừng, Sơn tặc, Vệ binh).
3. **Tên phải đổi và viết lại:** nhân vật hư cấu, tổ chức, tà giáo, boss, hang động và vật phẩm do game gốc đặt riêng. Bảng đổi tên ở `nhiem-vu-v2.md` mục 2. Vai phản diện xuyên suốt dùng **Huyết Liên Giáo** sẵn có của game (sau chương 1, dư đảng mang mấy trang sổ bị xé chạy về tây nam). Mạng lưới bí mật phe chính dùng **Tịch Phong** sẵn có (Sứ giả Tịch Phong ở Lạc Hà Trấn là một liên lạc viên).
4. **Tranh tự vẽ**, sinh bằng script trong `scripts/` như nền (`nen-svg.py`) và cây (`cay-2d.py`): sáng, nét, màu tươi, nắng tây bắc. Học độ chi tiết và không khí của thành thị kiếm hiệp thời Tống (mái ngói xám, cột đỏ, tường trắng, sân lát đá, bậc tam cấp, sư tử đá, đèn lồng, cờ phướn), không chép bố cục.
5. **Thêm, không phá.** Lạc Hà Trấn, năm map và 26 hồi chương 1 giữ nguyên id, số và lời; save cũ nạp được, không đổi cấu trúc `Char`, không tăng `SAVE_V`. Thế giới mở rộng nối thêm từ cấp 10.

## 2. Khung thế giới

Bối cảnh Bắc Tống: Tống đối đầu Liêu ở bắc, Tây Hạ ở tây bắc, Đại Lý ở tây nam. Lạc Hà Trấn là thị trấn khởi đầu bên sông; từ cấp 10 người chơi theo thư giới thiệu lên Biện Kinh rồi đi các thành.

Đợt này dựng (chơi được): 3 thành thị và 14 map dã ngoại, cấp 8 tới 68. Các vùng còn lại (Tương Dương, Dương Châu, Đại Lý, Tây Bắc, hang nhiều tầng, cấp 68 tới 99) chỉ thiết kế trong tài liệu, làm ở đợt sau.

| id | Tên | Loại (`Kind`) | Cấp | Thành gần nhất (`Hub`) | `Theme` | `Skin` |
| --- | --- | --- | --- | --- | --- | --- |
| `bienkinh` | Biện Kinh | thanh | 1–99 | – | town | – |
| `thanhdo` | Thành Đô | thanh | 1–99 | – | town | – |
| `tuyenchau` | Tuyền Châu | thanh | 1–99 | – | town | – |
| `hanhhoa` | Hạnh Hoa Thôn | ngoai | 8–18 | bienkinh | bamboo | thon |
| `longtuyen` | Long Tuyền Thôn | ngoai | 18–27 | tuyenchau | bamboo | thon |
| `giangtan` | Giang Tân Thôn | ngoai | 21–40 | thanhdo | grave | thon_hoang |
| `vanmong` | Vân Mộng Trạch | ngoai | 33–40 | tuyenchau | bamboo | dam_lay |
| `luongson` | Lương Sơn Bạc | ngoai | 34–47 | bienkinh | bamboo | dam_lay |
| `kiemcac` | Kiếm Các Thục Đạo | ngoai | 36–42 | thanhdo | ridge | nui_da |
| `nhilong` | Nhị Long Sơn | ngoai | 38–48 | bienkinh | ridge | nui_da |
| `kiemmon` | Kiếm Môn Quan | ngoai | 39–49 | thanhdo | ridge | bien_ai |
| `vudi` | Vũ Di Sơn | ngoai | 40–46 | tuyenchau | ridge | nui_da |
| `nhanmon` | Nhạn Môn Quan | ngoai | 42–52 | bienkinh | ridge | bien_ai |
| `thanhthanh` | Thanh Thành Sơn | ngoai | 50–61 | thanhdo | bamboo | – |
| `donghai` | Đông Hải Hải Tân | ngoai | 52–66 | tuyenchau | bamboo | bo_bien |
| `phongdo` | Phong Đô Quỷ Thành | ngoai | 53–68 | thanhdo | grave | quy_thanh |
| `thaonguyen` | Đại Thảo Nguyên | ngoai | 55–64 | bienkinh | ridge | thao_nguyen |

`Theme` chỉ nhận năm giá trị đang có của map ngoài (`bamboo`, `ridge`, `grave`, `snow`, `blood`) vì nó quyết định cách `MapGen` rải vật cản. `Skin` là bộ hình (nền, cây cỏ, màu sương) vẽ đè lên; renderer tra theo `Skin` trước, không có thì theo `Theme`. Đi lại giữa các map vẫn bằng Thần hành như cũ (đồ thị cửa nối map của game gốc để đợt sau).

## 3. Thành thị

Mỗi thành là một `TownDef` (`Core/Data/TownDef.cs`, đăng ký ở `Towns.Of(id)`; thành mới khai trong `TownsV2.ALL` ở `Towns2.cs`), cạnh 72 ô như Lạc Hà Trấn. Thành mới dùng bộ tranh `Style = "tong"`. Mỗi thành phải có đủ các chỗ đứng trong `Towns.SPOT_KEYS` (dược điếm, tiệm binh khí, tạp hóa, tiệm y phục, tiệm trang sức, tửu lầu, tiêu cục, thủ khố, võ sư, nha môn, bảng cáo thị, xa phu, sứ giả môn phái, bốn cổng, sáu chỗ ở quảng trường, miếu, bốn chỗ trong hẻm); NPC khai `Map` và `Spot`, tọa độ lấy từ thành lúc nạp.

Nét riêng từng thành: Biện Kinh là kinh đô (trục ngự đạo bắc nam rộng, phủ quan lớn phía bắc, tửu lầu hai tầng, nhiều cờ đỏ); Thành Đô là đất Thục (nhiều cây xanh, trúc, mái cong đậm, chùa ở góc đông); Tuyền Châu là thương cảng (bến thuyền và kho hàng phía đông nam, sạp chợ nhiều, tháp đá).

Mỗi thành có đủ NPC dịch vụ: dược sư (`doctor`), thợ rèn (`smith`), thương nhân (`merchant`), xa phu, cùng các NPC giao việc.

## 4. Nhiệm vụ

Hai dòng mới, không đụng dòng `main` của chương 1:

- `arc`: chuỗi cốt truyện, nối bằng `QuestDef.After`, gom theo `QuestDef.Arc`.
- `world`: nhiệm vụ thế giới ở từng thành, ngắn, độc lập, dẫn người chơi tới map luyện công hợp cấp.

Đợt này chỉ dùng các kiểu bước đang có (`kill`, `collect`, `talk`, `reach`, `interact`, `defend`, `elite`). Kiểu bước mới của game gốc (đưa thư có hạn giờ, hộ tống, gọi boss bằng vật phẩm, chọn phe, chế đồ) ghi ở `nhiem-vu-v2.md` mục "Để đợt sau".

Thưởng tự đặt trong dữ liệu (`Xp > 0` thì `Quests` không tính lại): nhiệm vụ thế giới khoảng 8–12% kinh nghiệm một cấp ở cấp nhận, chuỗi cốt truyện 25–40% mỗi nhiệm vụ, khâu có boss 60%. Nhịp độ chương 1 sẽ lệch vì có thêm nguồn kinh nghiệm; đo lại và chỉnh `XP_MUL` là việc của đợt sau.

## 5. Hợp đồng dữ liệu

| Tệp | Chủ | Nội dung |
| --- | --- | --- |
| `Core/Data/TownDef.cs` | chung, đã xong | `TownDef`, `Towns.Of`, `Towns.SPOT_KEYS` |
| `Core/Data/Towns2.cs` | phần thành thị | `TownsV2.ALL`: ba thành mới |
| `Core/Data/WorldV2.cs` | phần nội dung | `WorldV2.MOBS`, `MAPS`, `NPCS` |
| `Core/Data/QuestsV2.cs` | phần nội dung | `QuestsV2.QUESTS` |
| `Core/Core/Types.cs` | chung, đã thêm | `MapDef.Hub`, `Kind`, `Skin`; `QuestDef.After`, `Arc` |
| `Core/Data/World.cs` | lõi | `NpcDef.Map`, `Spot`; `World.NpcsOf` |

Các tệp V2 chỉ chứa dữ liệu, không tham chiếu `World`, `Quests`, `Towns` trong phần khởi tạo tĩnh (tránh vòng khởi tạo).

## 6. Chưa làm, để đợt sau

- Đồ thị cửa nối map, đi bộ qua cổng thành sang ngoại thành.
- Hang nhiều tầng, đất môn phái, bốn thành còn lại, map cấp 68 tới 99.
- Kiểu bước nhiệm vụ mới, nhiệm vụ lặp của thương hội và sứ giả, danh vọng. Nhiệm vụ sư môn đã có từ 19/12/2026 (mục 6 của `nhiem-vu-v2.md`); riêng nó được chủ dự án duyệt cho đổi `Char` và tăng `SAVE_V` lên 12.
- Hệ Âm (chỉ mất máu vì chiêu hồi máu) chưa có trong luật ngũ hành; quái hệ Âm tạm dùng hệ Thủy kèm kháng ngoại công cao như Cổ Mộ Hoang.
- Đo lại nhịp độ với nội dung mới.
