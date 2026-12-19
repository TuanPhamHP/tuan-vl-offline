# Quái vật của thế giới mở rộng

Tài liệu này là danh mục quái cho cấp 1 tới 99, lấy bảng quái của bộ tham chiếu (`docs/tham-khao/vltk2/06-quai-vat.md`) làm chuẩn về cấp, hệ và không khí. Phần chung ở [the-gioi-v2.md](the-gioi-v2.md), map ở [ban-do-v2.md](ban-do-v2.md). Dữ liệu của đợt này là `WorldV2.MOBS` trong `Assets/Game/Core/Data/WorldV2.cs`: 58 quái thường và 14 boss.

## 1. Nguyên tắc

1. **Tên.** Tên loài và tên nghề giữ được vì là từ thường dùng (lưu manh, thảo khấu, quan binh, hủ thi, âm hồn). Tên do game tham chiếu đặt riêng thì đổi; bảng đổi tên đầy đủ nằm ở `nhiem-vu-v2.md` mục 2.
2. **Phần lớn là người.** Bộ tham chiếu có khoảng hai phần ba quái hình người, và người là thân có model tốt nhất của game này. Đợt này 51 trên 72 quái dùng thân người.
3. **Chỉ dùng thân đã có model.** Thân nào chưa có thì quái đó chưa đưa vào game, kể cả khi bộ tham chiếu có (mục 5).
4. **Mỗi thế lực một bảng màu** để nhìn từ xa đã biết đang đánh ai (mục 2).
5. **Chỉ số là hệ số** nhân với đường cong theo cấp ở `World.cs`, cùng khoảng với quái chương 1: máu 0,8 tới 1,4; công 0,9 tới 1,15; quái đánh xa máu thấp và ra đòn chậm; boss máu 13 tới 24, công 1,55 tới 1,75.

Thân đang có model:

| `Body` | Dùng cho | Tùy chọn |
| --- | --- | --- |
| `human` | Người, xác sống, quỷ hình người | Màu áo `C1`, viền `C2`, nhấn `C3`; mũ (`band`, `straw`, `hood`, `official`, `topknot`, `long`, `mask`, `crown`, `helmet`, `turban`, `monk`); binh khí (`blade`, `sword`, `axe`, `bow`, `staff`, `claw`, `hammer`, `spear`, `pole`, `dagger`, `club`, `fan`); nữ; màu tóc, màu da; râu; cỡ |
| `beast` | Sói, cáo, chó hoang, mèo lớn, gấu, heo | `Tusk` là dáng heo có nanh, `Stripes` là vằn hổ, `Bear` là gấu; cỡ |
| `snake` | Rắn | Màu |
| `spider` | Nhện, bọ cạp, bọ giáp, cua | Màu, cỡ |
| `ghost` | Hồn ma | Màu, cỡ |

## 2. Bảng màu theo thế lực

| Thế lực | Áo `C1` | Viền `C2` | Nhấn `C3` | Mũ, binh khí thường gặp | Quái đợt này |
| --- | --- | --- | --- | --- | --- |
| Lưu manh, thảo khấu, lâu la, mã tặc | Nâu đất, rêu khô | Nâu sẫm | Đỏ gạch hoặc vàng đồng | Khăn buộc đầu, nón lá; gậy trơn, côn ngắn, đao, búa | `luumanh`, `condo`, `thaokhau`, `khaucung`, `laula`, `thuykhau`, `matac`, `tratac`, `trommo` |
| Quan binh Tống | Đỏ | Xám thép | Bạc | Mũ trụ lính (lính đào ngũ thì khăn buộc đầu); đao, gậy trơn | `quanbinh`, `camtu`, `linhgia` (đỏ xỉn hơn để lộ là giả), `daongu` (đỏ bạc màu) |
| Quân Liêu và dân du mục | Nâu lông thú | Lam lục | Vàng cát | Mũ trùm lông, tướng và võ sĩ đội mũ trụ; cung, đao cong, thương | `lieucung`, `lieudao`, `lieuthuong`, `cungdumuc`, `vosidumuc`, `thietlang`, `langtuong` |
| Thiết Diêu Ty (gián điệp Tây Hạ) | Nâu sẫm | Đen | Vàng cát | Mặt nạ, khăn vấn che mặt, thống lĩnh đội mũ trụ; cung, chùy, búa | `dieutham`, `hoangmac`, `doankieu`, `dieutuong` |
| Tàn Liên (dư đảng Huyết Liên) | Đỏ thẫm | Đen | Vàng kim; riêng đàn chủ nhấn lục độc | Mũ trùm, mặt nạ; đao, trượng | `liendao`, `danchu` |
| Xác sống, hồn ma Giang Tân | Xám lục | Lục sẫm | Vàng bùa | Mũ quan (hành thi); vuốt | `huthi`, `hanhthi`, `vonghon`, `amhon`, `quytannuong` |
| Quỷ Phong Đô | Đỏ sẫm hoặc lam | Đen | Vàng lửa, lam ma trơi | Da đỏ hoặc da lam; thương (chĩa), vuốt, chùy | `xichquy`, `quysai`, `lamtrao`, `oanquy`, `acquy`, `quysoai` |
| Thủy tặc, hải khấu | Chàm | Chàm đen | Vàng nhạt, đỏ | Khăn buộc đầu, búi tóc; đao, kiếm | `thuytac`, `langkhach`, `haikhau`, `thuyenchu` |
| Kiếm khách giang hồ | Lam | Lam đen | Trắng bạc | Tóc dài; kiếm | `kiemcuong`, `kiemta`, `nontre`, `daothue` |

Màu theo ngũ hành của bộ tham chiếu (Kim bạc, Mộc lục, Thủy lam, Hỏa đỏ, Thổ vàng đất) chỉ dùng cho hiệu ứng đòn đánh; màu áo đi theo thế lực.

## 3. Lớp hành vi

Bộ tham chiếu có bốn lớp AI. Thiết kế của game này giữ đủ bốn lớp, nhưng lõi hiện chỉ có một tham số là bán kính phát hiện `Aggro`, nên đợt này các lớp được xấp xỉ như cột cuối.

| Lớp | Thiết kế | Dùng cho | Lõi hiện làm được |
| --- | --- | --- | --- |
| Bị động | Không tự đánh; bị đánh mới đánh lại | Thú ăn cỏ, lợn lòi | `Aggro = 0` |
| Chủ động | Thấy người trong tầm là lao tới, một mình | Thú săn mồi, côn trùng độc, ma quỷ | `Aggro` 4,5 tới 6 |
| Vây công | Một con bị đánh thì cả nhóm trong bán kính 6 ô cùng lao vào | Người đi theo bầy: lưu manh, sơn tặc, binh lính | Chưa có; tạm dùng `Aggro` 3,5 tới 5 và dựa vào bãi 6 con đứng gần nhau |
| Động sát | Đuổi xa gấp rưỡi, ưu tiên người đang ít máu, không bỏ về giữa chừng | Võ nhân cao cấp: kiếm khách, lãng khách, thủ lĩnh | Chưa có; tạm dùng `Aggro` 5,5 tới 6 và tốc chạy cao |

Việc cần làm ở lõi để đủ bốn lớp là thêm trường `MobDef.Ai` (`passive`, `active`, `pack`, `hunter`) và hai nhánh trong AI quái: gọi đồng bọn khi bị đánh (`pack`) và nhân `LEASH` với 1,5 (`hunter`). Cột "Lớp" trong bảng mục 4.2 đã ghi sẵn giá trị thiết kế cho từng con.

## 4. Quái của đợt này

### 4.1 Số liệu trong game

Cột "Thân" ghi model đang dùng; "Tầm thấy" là `Aggro`; ba số cuối là hệ số máu, công và tốc chạy.

**Hạnh Hoa Thôn** (`hanhhoa`, cấp 8–18)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `luumanh` | Lưu manh | 8, 9 | Thổ | gần | 3.5 | human, band, pole | 0.95 / 0.9 / 2.6 |
| `condo` | Côn đồ | 10, 14 | Kim | gần | 4 | human, band, club | 1.1 / 1 / 2.6 |
| `soidat` | Sói đất | 11, 13 | Mộc | gần | 4.5 | beast | 0.85 / 1 / 3.4 |
| `bogiap` | Bọ giáp sắt | 12, 16 | Thổ | gần | 3 | spider | 1.1 / 0.95 / 2.4 |
| `lonloi` | Lợn lòi | 15, 17 | Thổ | gần | 0 | beast, nanh | 1.25 / 1 / 2.6 |
| `hannha` | **Hàn Nha Mật Sứ** (boss) | 19 | Thủy | gần, chiêu `frost` | 5.5 | human, hood, blade, cỡ 1.45 | 13 / 1.55 / 3 |

**Long Tuyền Thôn** (`longtuyen`, cấp 18–27)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `caolua` | Cáo lửa | 18, 19, 21 | Mộc | gần | 5 | beast | 0.85 / 1.05 / 3.5 |
| `tromngoc` | Kẻ trộm ngọc | 20, 22 | Kim | gần | 4.5 | human, hood, dagger | 0.95 / 1.05 / 3.1 |
| `thaokhau` | Thảo khấu | 23, 25, 27 | Kim | gần | 5 | human, straw, blade | 1.15 / 1.1 / 2.8 |
| `khaucung` | Thảo khấu cung thủ | 24, 26 | Kim | xa (arrow) | 6 | human, straw, bow | 0.8 / 0.95 / 2.6 |
| `khauvuong` | **Thiết Tí Khấu Vương** (boss) | 28 | Kim | gần, chiêu `slam` | 5.5 | human, band, hammer, cỡ 1.5 | 14 / 1.55 / 2.8 |

**Giang Tân Thôn** (`giangtan`, cấp 21–40)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `huthi` | Hủ thi | 21, 23, 25 | Thủy | gần | 4 | human, band, claw | 1.3 / 1 / 2.2 |
| `hanhthi` | Hành thi | 27, 29, 33 | Thủy | gần | 4.5 | human, official, claw | 1.25 / 1.1 / 2.6 |
| `vonghon` | Vong hồn | 31, 35 | Thủy | xa (ghostfire), nội công | 5.5 | ghost | 0.8 / 1.05 / 2.9 |
| `amhon` | Âm hồn | 37, 39 | Thủy | xa (ghostfire), nội công | 6 | ghost | 0.9 / 1.1 / 3 |
| `quytannuong` | **Quỷ Tân Nương** (boss) | 41 | Thủy | xa (ghostfire), chiêu `summon` | 6 | human, long, claw, cỡ 1.5 | 17 / 1.6 / 2.8 |

**Vân Mộng Trạch** (`vanmong`, cấp 33–40)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `rannuoc` | Rắn nước đầm | 33, 34 | Thủy | gần | 3.5 | snake | 0.85 / 1.05 / 2.9 |
| `thuykhau` | Thủy khấu | 35, 37 | Thổ | gần | 4.5 | human, straw, blade | 1.15 / 1.1 / 2.7 |
| `bocapdam` | Bọ cạp đầm | 36, 38 | Mộc | gần | 4.5 | spider | 1.05 / 1.1 / 3 |
| `liendao` | Tàn Liên đao khách | 38, 39, 40 | Hỏa | gần | 5.5 | human, hood, blade | 1.2 / 1.15 / 3 |
| `danchu` | **Chướng Khí Đàn Chủ** (boss) | 42 | Hỏa | xa (fire), chiêu `poison` | 6 | human, mask, staff, cỡ 1.5 | 17 / 1.6 / 2.8 |

**Lương Sơn Bạc** (`luongson`, cấp 34–47)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `laula` | Lâu la giả danh | 34, 36, 38 | Thổ | gần | 4.5 | human, band, axe | 1.15 / 1.05 / 2.7 |
| `quanbinh` | Quan binh | 40, 42, 44 | Thủy | gần | 5 | human, helmet, blade | 1.25 / 1.1 / 2.7 |
| `camtu` | Cảm tử quân | 45, 47 | Hỏa | gần | 6 | human, band, pole | 1.1 / 1.15 / 3.1 |
| `mattham` | Mật thám | 46 | Thủy | xa (arrow) | 6 | human, mask, bow | 0.85 / 1 / 3 |
| `giatoanphong` | **Giả Toàn Phong** (boss) | 49 | Thổ | gần, chiêu `slam` | 6 | human, band, axe, cỡ 1.6 | 18 / 1.6 / 2.9 |

**Kiếm Các Thục Đạo** (`kiemcac`, cấp 36–42)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `nontre` | Đao khách nón tre | 36, 37, 40 | Kim | gần | 5 | human, straw, blade | 1.15 / 1.1 / 2.8 |
| `soithuc` | Sói núi Thục | 36, 38 | Mộc | gần | 5.5 | beast | 0.95 / 1.1 / 3.6 |
| `kiemcuong` | Cuồng kiếm khách | 38, 39, 41 | Thủy | gần | 5.5 | human, long, sword | 1 / 1.15 / 3.2 |
| `dieutham` | Thiết Diêu thám tử | 41, 42 | Kim | xa (arrow) | 6 | human, mask, bow | 0.85 / 1 / 2.9 |
| `doankieu` | **Đoạn Kiều Thiết Diêu** (boss) | 44 | Kim | gần, chiêu `slam` | 6 | human, mask, hammer, cỡ 1.55 | 18 / 1.6 / 2.8 |

**Nhị Long Sơn** (`nhilong`, cấp 38–48)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `soidoi` | Sói đói | 38, 39, 42 | Hỏa | gần | 6 | beast | 0.9 / 1.1 / 3.6 |
| `sancung` | Thợ săn lậu cầm cung | 41, 44 | Kim | xa (arrow) | 6 | human, hood, bow | 0.85 / 1 / 2.7 |
| `hovang` | Hổ vàng | 43, 45, 48 | Kim | gần | 5.5 | beast, vằn | 1.1 / 1.15 / 3.5 |
| `sanxoa` | Thợ săn lậu cầm chĩa | 46, 47 | Kim | gần | 5 | human, hood, spear | 1.25 / 1.1 / 2.8 |
| `hovuong` | **Kim Tình Hổ Vương** (boss) | 50 | Kim | gần, chiêu `summon` | 6.5 | beast, cỡ 1.7 | 19 / 1.65 / 3.5 |

**Kiếm Môn Quan** (`kiemmon`, cấp 39–49)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `daothue` | Đao khách thuê | 39, 40, 41 | Kim | gần | 5 | human, band, blade | 1.15 / 1.1 / 2.8 |
| `linhgia` | Lính giả áo Tống | 43, 44, 45 | Thủy | gần | 5 | human, helmet, blade | 1.25 / 1.1 / 2.7 |
| `tusi` | Tử sĩ khăn đỏ | 45, 46 | Hỏa | gần | 6 | human, band, pole | 1.1 / 1.15 / 3.2 |
| `hoangmac` | Đao khách hoang mạc | 48, 49 | Thổ | gần | 5.5 | human, turban, blade | 1.3 / 1.15 / 3 |
| `dieutuong` | **Thiết Diêu Thống Lĩnh** (boss) | 51 | Kim | gần, chiêu `summon` | 6.5 | human, helmet, axe, cỡ 1.6 | 19 / 1.65 / 2.9 |

**Vũ Di Sơn** (`vudi`, cấp 40–46)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `nganho` | Cáo bạc | 40, 42 | Kim | gần | 5 | beast | 0.9 / 1.1 / 3.6 |
| `ranluc` | Rắn lục núi | 41, 43 | Mộc | gần | 4 | snake | 0.85 / 1.1 / 2.9 |
| `trommo` | Kẻ đào trộm | 42, 44 | Thổ | gần | 4.5 | human, hood, hammer | 1.2 / 1.1 / 2.7 |
| `tratac` | Trà tặc | 44, 45, 46 | Mộc | gần | 5 | human, straw, blade | 1.15 / 1.15 / 2.9 |
| `hochua` | **Ngân Sương Hồ Chúa** (boss) | 48 | Thủy | gần, chiêu `frost` | 6.5 | beast, cỡ 1.6 | 18 / 1.6 / 3.6 |

**Nhạn Môn Quan** (`nhanmon`, cấp 42–52)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `lieucung` | Liêu cung binh | 42, 47 | Mộc | xa (arrow) | 6 | human, hood, bow | 0.85 / 1.05 / 2.8 |
| `daongu` | Lính đào ngũ | 43, 45 | Thủy | gần | 4.5 | human, band, blade | 1.15 / 1.1 / 2.7 |
| `lieudao` | Liêu đao binh | 44, 46, 48 | Hỏa | gần | 5.5 | human, hood, blade | 1.25 / 1.15 / 3 |
| `lieuthuong` | Liêu thương binh | 49, 50, 52 | Mộc | gần | 5.5 | human, hood, spear | 1.35 / 1.15 / 3.1 |
| `thietlang` | **Thiết Lang Tiên Phong** (boss) | 54 | Mộc | gần, chiêu `slam` | 6.5 | human, helmet, axe, cỡ 1.6 | 20 / 1.65 / 3.1 |

**Thanh Thành Sơn** (`thanhthanh`, cấp 50–61)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `kiemta` | Tà kiếm khách | 50, 51, 53 | Thủy | gần | 5.5 | human, long, sword | 1.1 / 1.15 / 3.2 |
| `nhenrung` | Nhện rừng trúc | 52, 54, 56 | Mộc | gần | 5 | spider | 1 / 1.1 / 3.2 |
| `tadao` | Đạo sĩ lạc đạo | 55, 57 | Hỏa | xa (fire), nội công | 6 | human, topknot, staff | 0.9 / 1.1 / 2.8 |
| `trunggiap` | Trùng giáp | 59, 61 | Thổ | gần | 4.5 | spider | 1.35 / 1.1 / 2.6 |
| `trungmau` | **Thiên Túc Trùng Mẫu** (boss) | 63 | Mộc | gần, chiêu `poison` | 6.5 | spider, cỡ 1.7 | 20 / 1.65 / 3 |

**Đông Hải Hải Tân** (`donghai`, cấp 52–66)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `cuada` | Cua đá bãi triều | 52, 54, 57 | Thủy | gần | 3.5 | spider | 1.3 / 1.05 / 2.5 |
| `thuytac` | Thủy tặc | 55, 56, 58 | Thủy | gần | 5 | human, band, blade | 1.15 / 1.1 / 2.9 |
| `langkhach` | Lãng khách Đông Doanh | 60, 62 | Kim | gần | 6 | human, topknot, sword | 1.1 / 1.15 / 3.3 |
| `haikhau` | Hải khấu Đông Doanh | 64, 66 | Thủy | xa (arrow) | 6 | human, band, bow | 0.9 / 1.05 / 2.9 |
| `thuyenchu` | **Hắc Triều Thuyền Chủ** (boss) | 68 | Thủy | gần, chiêu `summon` | 6.5 | human, band, sword, cỡ 1.6 | 21 / 1.7 / 3.1 |

**Phong Đô Quỷ Thành** (`phongdo`, cấp 53–68)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `xichquy` | Xích tiểu quỷ | 53, 56 | Thủy | gần | 5.5 | human, band, blade | 1 / 1.1 / 3.3 |
| `quysai` | Quỷ sai cầm chĩa | 54, 58 | Thủy | gần | 5 | human, official, spear | 1.25 / 1.1 / 2.8 |
| `lamtrao` | Lam trảo quỷ | 60, 62 | Thủy | xa (ghostfire), nội công | 6 | human, mask, claw | 0.9 / 1.1 / 3 |
| `oanquy` | Oán nữ | 64, 66 | Thủy | xa (ghostfire), nội công | 6 | ghost | 0.9 / 1.15 / 3 |
| `acquy` | Ác quỷ sừng đỏ | 67, 68 | Thủy | gần | 5.5 | human, crown, hammer | 1.4 / 1.15 / 2.7 |
| `quysoai` | **Quỷ Soái Vô Diện** (boss) | 70 | Thủy | gần, chiêu `blood` | 7 | human, mask, axe, cỡ 1.7 | 24 / 1.75 / 3 |

**Đại Thảo Nguyên** (`thaonguyen`, cấp 55–64)

| id | Tên | Cấp bãi | Hệ | Đánh | Tầm thấy | Thân | Chỉ số (máu, công, tốc) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `soithao` | Sói thảo nguyên | 55, 56, 58 | Mộc | gần | 6 | beast | 1 / 1.1 / 3.6 |
| `matac` | Mã tặc | 57, 59 | Thổ | gần | 5.5 | human, hood, blade | 1.2 / 1.15 / 3.1 |
| `cungdumuc` | Cung thủ du mục | 60, 61 | Hỏa | xa (arrow) | 6 | human, hood, bow | 0.9 / 1.1 / 2.9 |
| `vosidumuc` | Võ sĩ du mục | 62, 63, 64 | Hỏa | gần | 5.5 | human, helmet, blade | 1.35 / 1.15 / 3.1 |
| `langtuong` | **Kim Trướng Lang Tướng** (boss) | 66 | Hỏa | gần, chiêu `summon` | 7 | human, crown, axe, cỡ 1.65 | 22 / 1.7 / 3.2 |

### 4.2 Hình dáng và lớp hành vi

| id | Hình dáng | Lớp (thiết kế) |
| --- | --- | --- |
| `luumanh` | Thanh niên áo vá, khăn buộc đầu, cầm gậy trơn | vây công |
| `condo` | Gã to con râu rậm, tay trần cầm côn ngắn | vây công |
| `soidat` | Sói nhỏ lông vàng đất, tai to | chủ động |
| `bogiap` | Bọ cánh cứng vỏ đen bóng như sắt, to bằng cái thúng | chủ động |
| `lonloi` | Lợn rừng lông đen, nanh trắng dài | bị động |
| `hannha` | Mật sứ nước Liêu: áo đen viền lông, mũ trùm, đao phủ sương lạnh | động sát |
| `caolua` | Cáo đỏ đuôi rậm, chạy rất nhanh | chủ động |
| `tromngoc` | Kẻ trộm áo xám lục, mũ trùm, dao găm, túi ngọc phát ánh lục bên hông | vây công |
| `thaokhau` | Cướp đường nón lá rách, đao cùn | vây công |
| `khaucung` | Như thảo khấu, áo rêu, cầm cung | vây công |
| `khauvuong` | Đại hán râu rậm, cánh tay phải bọc sắt khắc linh mạch, vác búa rèn | động sát |
| `huthi` | Xác rữa da xanh xám, áo liệm rách, đi kéo lê | chủ động |
| `hanhthi` | Cương thi mũ quan, bùa vàng trên trán, nhảy từng bước | chủ động |
| `vonghon` | Hồn trắng mờ, lơ lửng, ném lửa ma | chủ động |
| `amhon` | Hồn lục, mặt méo, to hơn vong hồn | chủ động |
| `quytannuong` | Cô dâu áo cưới đỏ, tóc đen xõa, da tái, móng dài | chủ động |
| `rannuoc` | Rắn nước lưng lam lục, bụng vàng | chủ động |
| `thuykhau` | Cướp đầm lầy áo rêu, nón lá, chân lấm bùn | vây công |
| `bocapdam` | Bọ cạp lục, đuôi phát sáng lân tinh | chủ động |
| `liendao` | Đao khách áo đỏ thẫm, mũ trùm, ngực thêu sen khô | động sát |
| `danchu` | Đàn chủ Tàn Liên đeo mặt nạ, trượng tỏa khói lục | động sát |
| `laula` | Lâu la khăn đỏ, búa, áo vá nhưng cờ mới | vây công |
| `quanbinh` | Lính Tống áo đỏ, giáp thép, mũ trụ có ngù đỏ, đao | vây công |
| `camtu` | Lính khăn buộc đầu, giáp nhẹ, côn dài, xông lên trước | vây công |
| `mattham` | Áo xám, mặt nạ nửa mặt, bắn nỏ tay từ xa | động sát |
| `giatoanphong` | Đại hán da ngăm râu xồm, hai búa to, dáng đi loạng choạng | động sát |
| `nontre` | Đao khách đội nón tre che mặt, đại đao | vây công |
| `soithuc` | Sói núi lông xám lam | chủ động |
| `kiemcuong` | Kiếm khách tóc rối, áo lam, múa kiếm không theo bài | động sát |
| `dieutham` | Thám tử Tây Hạ áo nâu, mặt nạ, cung ngắn | động sát |
| `doankieu` | Thủ lĩnh Thiết Diêu giữ cầu: mặt nạ sắt, chùy xích | động sát |
| `soidoi` | Sói gầy trơ xương, mắt đỏ | chủ động |
| `sancung` | Thợ săn lậu áo da, mũ trùm, cung gỗ | vây công |
| `hovang` | Hổ vằn vàng đen | chủ động |
| `sanxoa` | Thợ săn lậu râu rậm, chĩa ba | vây công |
| `hovuong` | Hổ vàng khổng lồ, mắt vàng kim | chủ động |
| `daothue` | Lính đánh thuê áo nâu, đao đeo lưng | vây công |
| `linhgia` | Mặc giáp Tống đỏ xỉn, mũ trụ, đứng sai đội hình | vây công |
| `tusi` | Áo đen, khăn đỏ, côn, không lùi | vây công |
| `hoangmac` | Đao khách áo vàng cát, khăn vấn che mặt | động sát |
| `dieutuong` | Thống lĩnh Thiết Diêu: giáp vảy nâu vàng, mũ trụ, búa lớn | động sát |
| `nganho` | Cáo lông bạc óng | chủ động |
| `ranluc` | Rắn lục thân mảnh, đầu tam giác | chủ động |
| `trommo` | Kẻ đào trộm áo xám, mũ trùm, cuốc chim | vây công |
| `tratac` | Cướp nương trà áo lục, nón lá, dao phát | vây công |
| `hochua` | Cáo trắng lớn, lông phủ sương, hơi thở lạnh | chủ động |
| `lieucung` | Lính Liêu mũ lông, áo nâu viền lam lục, cung ngắn | vây công |
| `daongu` | Lính Tống áo đỏ bạc màu, không mũ, đao mẻ | vây công |
| `lieudao` | Lính Liêu giáp da, đao cong | vây công |
| `lieuthuong` | Lính Liêu cao lớn, thương dài | vây công |
| `thietlang` | Tướng tiên phong Liêu: mũ trụ sắt, áo lông sói, búa | động sát |
| `kiemta` | Kiếm khách áo lam đen, tóc bạc, kiếm tỏa khí lam | động sát |
| `nhenrung` | Nhện lục vân vàng, to bằng con chó | chủ động |
| `tadao` | Đạo sĩ áo tím, búi tóc, râu dài, phóng lửa | động sát |
| `trunggiap` | Bọ nhiều đốt vỏ vàng nâu, chậm và cứng | chủ động |
| `trungmau` | Bọ chúa tím đen, bụng phát sáng lục | chủ động |
| `cuada` | Cua mai lam xám, càng to | chủ động, tầm thấy ngắn |
| `thuytac` | Cướp biển áo chàm, khăn buộc đầu, đao | vây công |
| `langkhach` | Lãng khách búi tóc, áo chàm xám, kiếm dài | động sát |
| `haikhau` | Hải khấu áo chàm, khăn đỏ, phóng lao | vây công |
| `thuyenchu` | Thuyền chủ râu rậm, áo chàm đen viền vàng, kiếm | động sát |
| `xichquy` | Quỷ nhỏ da đỏ, cầm đao, chạy nhanh | chủ động |
| `quysai` | Quỷ da đỏ sẫm, mũ quan, cầm chĩa | chủ động |
| `lamtrao` | Quỷ da lam, mặt nạ, phóng vuốt từ xa | chủ động |
| `oanquy` | Hồn nữ áo trắng, tóc đen che mặt, vệt đỏ | chủ động |
| `acquy` | Quỷ lớn sừng đỏ, chùy gai | chủ động |
| `quysoai` | Tướng quỷ giáp rách, mặt nạ trơn không mắt mũi, búa lớn | động sát |
| `soithao` | Sói lông vàng cỏ khô, đi theo bầy | chủ động |
| `matac` | Cướp ngựa râu rậm, mũ lông, đao | vây công |
| `cungdumuc` | Cung thủ du mục, áo nâu viền lam lục | vây công |
| `vosidumuc` | Võ sĩ du mục vai rộng, mũ trụ, đao cong | vây công |
| `langtuong` | Tướng trướng vàng: mũ miện lông sói, búa, áo choàng vàng | động sát |

Quái hệ Âm của bộ tham chiếu (Giang Tân Thôn, Phong Đô) tạm mang hệ Thủy với kháng ngoại công 1,3 tới 1,4 và kháng nội công 0,7 tới 0,8, giống Cổ Mộ Hoang. Khi luật ngũ hành có hệ Âm, chỉ cần đổi `Elem` của các con này.

Chiêu riêng của boss dùng năm chiêu đang có: `slam` (giáng đất) cho kẻ cầm búa, chùy; `summon` (gọi đàn) cho thú đầu đàn và tướng có lính; `poison` (vũng độc) cho đàn chủ và bọ chúa; `frost` (bãi băng) cho mật sứ và cáo sương; `blood` cho Quỷ Soái.

## 5. Quái kế hoạch (chưa có dữ liệu)

Bảng tóm tắt theo dải cấp cho các map chưa dựng ở `ban-do-v2.md`. Cột "Thân tạm" là model sẽ dùng khi dựng; "chưa có" nghĩa là phải vẽ thân mới hoặc đổi sang quái khác.

| Dải cấp | Map | Quái (tên đã đổi nếu cần) | Hệ | Lớp | Thân tạm |
| --- | --- | --- | --- | --- | --- |
| 1–10 | Ngoại thành các nơi | Cọc gỗ luyện công, thỏ rừng, thỏ xám, boss thỏ trăng | Vô | bị động | cọc: người; thỏ: chưa có |
| 10–22 | Đất các phái | Rết độc, rắn tên, heo rừng, kiếm khách, đao hiệp, khỉ núi | Mộc, Kim | chủ động, vây công | rết: `snake`; khỉ: chưa có |
| 18–36 | Mê Cung Nhập Môn | Muỗi độc, nhện độc, cây ăn thịt, thằn lằn độc | Mộc | chủ động | nhện: `spider`; muỗi, cây: chưa có |
| 21–30 | Ô Mông Bộ | Thiếu nữ, tộc nhân, dũng sĩ Ô Mông | Mộc | vây công | `human` |
| 28–40 | Vũ Lăng Sơn | Bạch Liên đồ, Hắc Liên đồ, Xích Liên đồ | Hỏa | vây công | `human` |
| 29–69 | Hàn Ngọc Động | Thú tuyết, cáo linh, băng quái, nữ tu giữ động | Thủy | chủ động | `beast`, `human` |
| 30–37 | Phá Y Động | Sói đói, nhện, rắn hổ mang | Hỏa, Mộc, Thủy | chủ động | `beast`, `spider`, `snake` |
| 31–58 | Bắc Đẩu Động | Quạ đen, kiếm khách sát khí, thương hiệp, nữ kiếm hào, hồn kiếm | Hỏa, Âm | động sát | `human`, `ghost`; quạ: chưa có |
| 32–45 | Thiên Châm Động | Nữ kiếm hiệp, sát thủ phi tiêu, sát thủ đất, sát thủ mái | Thủy, Kim | động sát | `human` |
| 33–51 | Mộc Nhân Hạng | Người gỗ, người đồng, người gỗ cơ quan, người đồng cơ quan | Mộc, Kim | chủ động (đứng gác) | `human` nhuộm màu gỗ, đồng |
| 34–43 | Tam Trùng Động | Nha lại, bà chủ dữ, bộ khoái, dơi hút máu, đao vương | Mộc, Hỏa, Thổ | vây công | `human`; dơi: chưa có |
| 32–60 | Miêu Lĩnh, Động Én Đá | Lính tuần trại, bò lông dài, hộ ấn, phu nhân, thổ ty | Kim | bị động (tuần trại), vây công | `human`; bò: `beast` có nanh |
| 40–49 | Huyễn Ảnh Động | Ảo ảnh cầm đao, ảo ảnh cầm kiếm | Thủy, Kim | động sát | `ghost` hoặc `human` trong mờ |
| 44–48 | Trấn Ma Quật | Khô lâu cầm đao, khô lâu cầm thương, oan hồn, du hồn | Âm | chủ động | `human` da xương, `ghost` |
| 45–59 | Phục Ngưu Sơn, Hổ Cứ Động | Tà tăng, gấu xám, lưu khấu | Hỏa | vây công | `human`, `beast` gấu |
| 48–58 | Song Lưu Động, Ưng Sào Động | Thương thủ giáp bạc, hổ đêm, đại bàng đầu trắng | Thủy | động sát, chủ động | `human`, `beast` vằn; đại bàng: chưa có |
| 50–70 | Thiên Sư Động | Thụ yêu, trùng quái, người đá, kỳ lân lửa, lão tổ (boss 90) | Mộc, Thổ, Hỏa | chủ động | `spider`, `human`; cây, kỳ lân: chưa có |
| 50–70 | Khô Liên Động, Liên Tâm Động | Liên sứ, dơi độc, hộ pháp, người bị luyện độc, liên lão, thủ tọa | Hỏa | động sát | `human` |
| 55–59 | Hắc Phong Trại | Cướp núi búa lớn, kiếm khách gió đen, tiểu đầu mục | Hỏa | vây công | `human` |
| 62–64 | Kim Trướng Bộ | Cung thủ, sát thủ trướng vàng | Thủy | vây công, động sát | `human` |
| 64–68 | Lạc Anh Đảo | Ong độc, bọ giáp vàng | Mộc | chủ động | `spider`; ong: chưa có |
| 68–94 | Tây bắc | Vũ nữ Ba Tư, nữ chiến binh Tây Vực, kẻ trộm mộ, tượng binh mã, võ sĩ và dũng sĩ Tây Hạ | Thổ, Kim | vây công, động sát | `human` |
| 84–99 | Dao Trì Động, Thiên Nhai Hải Giác | Tiên nữ tiêu, tỳ bà, dù, đàn, sáo, kiếm; thiên binh | Vô | động sát | `human` nữ |

Thân chưa có và cách xử lý đợt này: chim (quạ, đại bàng), ong, muỗi, dơi, cá và người cá, cóc, cá sấu, khỉ, thỏ, cây biết đi đều chưa đưa vào. Ở các map đã dựng, chúng được thay bằng quái cùng dải cấp có thân sẵn: Vân Mộng Trạch dùng rắn nước và bọ cạp đầm thay cá sấu và cóc; Đông Hải dùng cua đá và thủy tặc thay người cá; Thanh Thành Sơn dùng nhện rừng và trùng giáp thay thụ yêu; Hạnh Hoa Thôn bỏ ong vàng.
