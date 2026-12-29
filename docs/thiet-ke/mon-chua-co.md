# Món bảng thưởng game chưa có

Tài liệu này liệt kê các món mà bảng thưởng trong game nhắc tới nhưng game chưa có, tức là rút trúng thì nhật ký chỉ ghi "(món này game chưa có)" hoặc món đã bị bỏ khỏi bảng và trọng số chia lại. Mỗi món kèm công dụng thật theo server JX2 và đề xuất cách bổ sung. Viết ngày 27/12/2026, chỉ đọc code và dữ liệu, chưa sửa code. Tài liệu nối tiếp `mon-pho-ban.md` (vòng món phó bản ngày 25 tới 27/12/2026), không lặp lại các món vòng đó đã làm.

## 1. Cách làm

- **Gom món trong game.** Quét mọi `DunCard` không có đích trao (không `Id`, `Tpl`, `Kx`, `Mount`, `Sub`, `Pot`, `Money`, `TuVi`) trong `Assets/Game/Core/Data/*.cs`, các dòng `HkRow` chỉ có tên của `HoangKimGen.cs`, các danh sách món bị bỏ (`TuiQua.DROPPED`, `SuKienThang.DROP1`, `DROP2`, `GIFTS`, chú thích mốc bánh C), các bộ `(tên, null, …)` của `YenVan.cs`, `ThuongHai.cs`, các lá `C(…, null, null)` của `VanKiemTrungCards.cs`, chú thích "game chưa có" trong `NgoiSao.cs`, `BaPhe.cs`, `BaPheHd.cs`, và các tài liệu `boss-hoang-kim.md`, `the-luc-ba-phe.md`, `su-kien-thang.md`, `ngoi-sao-bao-hap.md`, `mat-that-sat-thu.md`, `su-gia-thuong-hoi.md`, `thai-nhat-thap.md`, `luong-son.md`, `van-kiem-trung.md`. Trùng thì gộp theo mã server G/D/P.
- **Tra server.** Tên, mô tả và script dùng lấy từ `settings/item/*.txt` (cột "Thuyết minh", "File gốc"), công dụng đọc ở script dùng của từng món. Dưới đây `s/` là `~/personal/jx2offline_tuan/extract/server/script/`. Chữ Việt giải mã TCVN3 bằng `~/personal/jx2-assets/tools/rules/common.py`.
- **Đối chiếu game.** Kiểm hệ để nối trong `Assets/Game/Core` (quỹ ủy thác `Economy.OFFLINE_S`, chân khí `Game.KmGainQi`, lịch luyện Chân Võ, Kim Xà, Đá quý, sách trấn phái, bình thuốc `MonPhoBan.POTS`, thuốc tăng tiềm năng `LatVat`).
- **Tỉ lệ** ghi theo bảng của game: phần trăm của bảng Hoàng Kim A, B, C (tổng 100), rương Kim, Bạch Kim, Thần Tài (tổng 10.000), lá bài (phần trăm), Sự kiện tháng (trọng số trên khoảng 100). Ở bảng Hoàng Kim, dòng món chưa có không chia lại trọng số, nên trúng là mất lượt.
- Ghi chép thô và công cụ tra mã ở `~/personal/lackiem-scratch-backup/mon-chua-co/`.

## 2. Tổng hợp

| Nhóm | Số món | Dễ | Vừa | Cần hệ mới, chờ quyết hoặc không làm |
|---|---|---|---|---|
| Bảng còn trỏ trống dù game đã có món hay hệ (mục 3) | 11 | 11 | 0 | 0 |
| Đan dược, kinh nghiệm, ủy thác, hồi phục (mục 4) | 26 | 15 | 9 | 2 |
| Nguyên liệu (mục 5) | 13 | 5 | 7 | 1 |
| Rương, túi (mục 6) | 5 | 4 | 0 | 1 |
| Lệnh, vé, thẻ đổi (mục 7) | 8 | 0 | 2 | 6 |
| Tiện ích, mật tịch (mục 8) | 9 | 0 | 1 | 8 |
| Cần hệ mới (mục 9) | 13 và một loại điểm | 0 | 0 | 13 |
| Cộng | 85 | 35 | 19 | 31 |

Ảnh hưởng lớn nhất nằm ở Boss Hoàng Kim: món chưa có chiếm 59% bảng A (Bảo rương), 28% bảng B (Đại Bảo rương), 50% bảng C (hạ boss), 45% rương Kim, 18% rương Bạch Kim và 25% Thần Tài Bảo Rương.

## 3. Bảng còn trỏ trống dù game đã có món hay hệ

Các dòng này chỉ cần sửa dữ liệu, không cần luật mới. **Đã làm ngày 27/12/2026** cho mười dòng đầu (mục 13); Thần Nông Đơn làm sau cùng ngày ở mục 15, món vẫn chỉ để cất và bán.

| Món | Bảng | Đã có ở | Việc cần làm |
|---|---|---|---|
| Tứ Linh Quy Nguyên Đơn 2/1/30352, Bồi Nguyên Đơn 2/1/30351 | lá miễn phí Anh Hùng Kiếm Đãng (`YenVan.CARD_FREE_HERO_GOODS`, 4% mỗi món), lá miễn phí Thương Hải (`ThuongHai.CARD_FREE_GOODS`, 2%), Vạn Kiếm Trũng (`VanKiemTrungCards` dòng 75, 76, 186, 187, 197, 198) | `KinhMach.TU_LINH`, `BOI_NGUYEN` | gắn id |
| Thiết Tinh cấp 1 2/1/30533, cấp 3 2/1/30535 | Kiếm Đãng Anh Hùng (5%, 5,4%), Thương Hải miễn phí (4%, 6%) | `thiet_tinh_cap_1`, `TT3` của Vạn Kiếm Trũng | gắn id |
| Bạch Câu Tiên Đơn 2/1/1008 | lá trả phí Thương Hải (2%) | `MonPhoBan.BACH_CAU_TIEN` | gắn id |
| Tàng Rương 2/1/30341 | Sự kiện tháng bảng 1 (0,8), bảng 2 (1) | `tang_ruong` (Hoàng Kim) | đưa về `AWARD1`, `AWARD2` |
| Thần Tài Bảo Rương 2/1/30344 | Sự kiện tháng bảng 2 (0,1), mốc 1.600 bánh C (3 rương) | `than_tai_bao_ruong` | đưa về bảng và mốc |
| 100 chân khí (`nChanKhi`) | Sự kiện tháng bảng 1 (1) | `Game.KmGainQi` | thêm loại thưởng chân khí cho `SktAward` |
| 50 lịch luyện (`nPopur2`) | Sự kiện tháng bảng 1 (2) | lịch luyện Chân Võ (`ChanVo.LL_MAX`) | thêm loại thưởng lịch luyện |
| Mật tịch siêu cấp lưu phái (`KsgAward:SuperFactionBook()`) | Sự kiện tháng bảng 1 (0,1) | sách siêu cấp của `MatTichNguon` | trao một cuốn siêu cấp của hệ phái mình |
| Thần Nông Đơn 2/1/343 | Sự kiện tháng bảng 1 (3) | `than_nong_don` có món nhưng chưa có công dụng (ủy thác thu thập của kỹ năng sống) | gắn id được, nhưng món vẫn chỉ để bán. **Đã làm 27/12/2026** (mục 15) |

Tài liệu cũ còn ghi "chưa có" cho các món đã làm: `luong-son.md` dòng 90 và 104, `thai-nhat-thap.md` dòng 109, `dia-huyen-cung.md` dòng 113 (chân khí việc ngày đã trao bằng `KmGainQi`). Nên sửa cùng đợt.

## 4. Đan dược, kinh nghiệm, ủy thác, hồi phục

| Món (mã) | Bảng trong game | Công dụng theo server | Nối vào | Độ khó | Đề xuất |
|---|---|---|---|---|---|
| Tiểu Bạch Câu Hoàn 2/1/30307 | Hoàng Kim A 5% | 20 phút ủy thác Bạch Câu (`settings/item/item_use_add.ini` tItemInfo4, `s/item/item_use_head.lua`) | quỹ `Economy.OFFLINE_S` | dễ | **Đã làm 27/12/2026** (mục 13) |
| Tiểu Truyền Công Đơn 2/1/30312, Truyền Công Đơn 2/1/30313 | Hoàng Kim A 5%, 6% | 100.000 và 300.000 kinh nghiệm JX2 (`item_use_add.ini` tItemInfo9, 7). Tên dễ nhầm: đây chỉ là đan kinh nghiệm, không phải hệ Truyền Công | kinh nghiệm JX2 quy đổi bằng `WorldBoss.Xp` | dễ | **Đã làm 27/12/2026** (mục 13) |
| Kinh Nghiệm Đơn-Cao 2/1/50252, Kinh Nghiệm Đơn-Siêu 2/1/50253 | mốc 100 bánh C (1 Cao); quà đủ 2.000 bánh A (10 Siêu), bánh B (5 Siêu) | 1 tỷ và 2 tỷ kinh nghiệm JX2 (`other.txt`, không có script; `s/ksgvn/event/monthly/monthly_head.lua` dòng 339, 358, 365) | `WorldBoss.Xp` | dễ | cần chủ dự án chốt có giữ lượng này không, vì quy đổi thẳng có thể phá nhịp lên cấp |
| Võ Lâm Báo Mới 2/1/30314 | Hoàng Kim A 5% | 1 danh vọng (`item_use_add.ini` tItemInfo1) | `C.Fame` | dễ | **Đã làm 27/12/2026** (mục 13) |
| Tam Thanh Hoàn 2/1/1097, Cường Tam Thanh Hoàn 1098, Tam Thanh Tiên Đơn 1099, Tiểu Tam Thanh Hoàn 30308 | Hoàng Kim B 5% (Tam Thanh), rương Kim 9% (Cường), 7% (Tiên Đơn), Hoàng Kim A 5% (Tiểu); Sự kiện tháng bảng 1 (4), bảng 2 (3 Tiên Đơn); Ngôi Sao lần 16 (60 phút) | mỗi viên 480 phút ủy thác rời mạng (Tiểu 20 phút); đổi ra điểm cống hiến sư môn, 1 điểm mỗi 20 phút, Cường gấp 2, Tiên Đơn gấp 3, không vượt trần điểm của cấp (`s/item/item_billing/sanqingwan.lua`, `s/global/get_offline_point.lua`) | điểm sư môn `Sumon`; cần quỹ ủy thác mới như ba quỹ Bạch Câu | vừa | thêm ba quỹ phút Tam Thanh, tiêu khi chạy bù thời gian vắng mặt cùng lúc với Bạch Câu, kẹp theo trần điểm sư môn của cấp. **Đã làm 27/12/2026** (mục 14) |
| Lục Thần Hoàn 2/1/1064, Cường Lục Thần Hoàn 1065, Lục Thần Tiên Đơn 1066, Tiểu Lục Thần Hoàn 30309 | Hoàng Kim B 5%, rương Kim 9%, 7%, Hoàng Kim A 5%; Sự kiện tháng bảng 1 (4), bảng 2 (2 Tiên Đơn); Ngôi Sao lần 16 | 480 phút ủy thác (Tiểu 20 phút), đổi ra danh vọng, 1 điểm mỗi 6 phút, Cường mỗi 3 phút, Tiên Đơn mỗi 2 phút; cần đủ 3.000 danh vọng, không vượt trần danh vọng của cấp (`shengwangwan.lua`, `get_offline_point.lua` dòng 191 tới 315) | `C.Fame`; quỹ ủy thác mới | vừa | làm cùng vòng với Tam Thanh. **Đã làm 27/12/2026** (mục 14) |
| Đại Tụ Linh Hoàn 2/1/30459, Tụ Linh Tiên Đơn 2/1/30460 | rương Kim 4%, 3%; Ngôi Sao đổi hộp (Tụ Linh Tiên Đơn 449 hộp, 249 Vật phẩm Xu, đang bỏ) | 8 giờ ủy thác chân khí, gấp 2 và gấp 3 Tụ Linh Hoàn (`s/meridian/meridian_item_julingwan.lua`) | `KinhMach.TU_LINH_HOAN`, quỹ `K_TU_LINH_S` | dễ | **Đã làm 27/12/2026**, mở lại cả dòng đổi ở Ngôi Sao (mục 13) |
| Linh Chi Tục Mệnh Hoàn 1/0/30009, Dao Trì Đại Hoàn Đơn 1/0/30010, Tuyết Sâm Phản Khí Hoàn 1/0/30011 | Sự kiện tháng bảng 2 (3 mỗi món) | thuốc cấp 6 hồi sinh lực, nội lực, cả hai (`usable.txt`) | bình thuốc `MonPhoBan.POTS` | dễ | quy về bình bậc 6 như bảng `GDP` đã làm với Cửu Chuyển Hoàn Hồn Đan. **Đã làm 27/12/2026** (mục 14) |
| Thiên Môn Hồng Dược 1/0/30003, Thiên Môn Lam Dược 1/0/30004 | lá miễn phí Thương Hải 8% mỗi món, 5 bình | thuốc cấp 2 hồi sinh lực, nội lực, chỉ dùng trong Vạn Kiếm Trũng, Lương Sơn, Địa Huyền Cung, Kiếm Đãng Yến Vân, Thái Hư Huyễn Cảnh (`s/missions/mission_item/item_tianmen_medicine.lua`) | bình thuốc | dễ | quy về bình bậc 2 [Đ]; muốn đúng server thì thêm cờ chỉ dùng trong phó bản. **Đã làm 27/12/2026**: bình bậc 2, bỏ luật chỉ dùng trong phó bản (mục 14) |
| Bánh Bột Vàng 1/1/15, Minh Nguyệt Dạ 1/1/17, Tây Bắc Vọng 1/1/19 | Sự kiện tháng bảng 2 (5; 5; 4,4), mỗi lần 5 món | món ăn cấp 6: cộng 90 sức mạnh và hồi 600 sinh lực mỗi 10 giây; cộng 90 nội công và hồi 6 nội lực mỗi 10 giây; cộng 80 gân cốt và 1.000 sinh lực tối đa (`usable.txt`, cột hồi phục 1 tới 4, hiệu lực 300) | thuốc tăng tiềm năng tạm của `LatVat` | dễ (Tây Bắc Vọng vừa) | dùng chung nhóm hiệu lực với Thất Hoa Tụ Nguyên Tán; game chưa có buff sinh lực tối đa nên phần đó của Tây Bắc Vọng cần chủ dự án chốt cách quy. **Đã làm 27/12/2026**, cả phần sinh lực tối đa (mục 14) |
| Sư Môn Lệnh Kỳ 2/1/1017 | Hoàng Kim A 5% | dùng mỗi ngày một lần khi đã bái sư, việc sư môn trong ngày được cống hiến gấp 3 (`s/item/item_billing/shimenlingqi.lua`) | việc sư môn (`SectTasks`) | dễ | **Đã làm 27/12/2026** (mục 13) |
| Quân Công Bài 2/1/9997 | Hoàng Kim A 5% | cộng 1.000 điểm tích lũy chiến trường (`s/item/item_billing/junjipai.lua`, task 707) | công trạng `C.Merit` [Đ] | dễ | **Đã làm 27/12/2026**: cộng vào điểm tích lũy chiến trường `c.MeritSpend` (task 707 chính là đại lượng này), không phải công trạng (mục 13) |

## 5. Nguyên liệu

| Món (mã) | Bảng trong game | Công dụng theo server | Nối vào | Độ khó | Đề xuất |
|---|---|---|---|---|---|
| Mảnh Tinh Ngân 2/1/30299 | Hoàng Kim A 8% | ghép trang bị Tinh Khắc: mũ 300 mảnh, áo 360, quần 180, vũ khí 420 mảnh cùng 420 Ngũ Hành Huyền Thạch, kèm vàng; 2 mảnh cùng vàng ghép 1 Thiên Nghĩa Tinh Thiết để làm hệ Thiên Nghĩa (`s/item/item_synth.lua`, `tEquipSynthInfo`, `tItemSynthInfo`; hệ Hạo Nguyệt, Diệu Dương bị khóa ở `tReleaseForbiddenList`) | mẫu đồ Tinh Khắc, Thiên Nghĩa đã có trong `items.tsv` (bảng Hoàng Kim trao được) | vừa | nút "Ghép trang bị" ở thẻ món như server, chỉ mở Tinh Khắc, Thiên Nghĩa, Cửu Châu; tra nốt số vàng và bảng Thiên Nghĩa trước khi làm |
| Ngũ Hành Huyền Thạch 2/1/30302 | Hoàng Kim A 10% | vũ khí Tinh Khắc (420 viên), ghép Ngũ Hành Huyền Thiết rồi Ngũ Hành Huyền Kim (`item_synth.lua`) | như trên | vừa | làm cùng Mảnh Tinh Ngân |
| Mảnh Giày Kim Xà Cấp 6 2/1/31383, Mảnh Phi Phong Kim Xà Cấp 6 2/1/31385, Mảnh Giày Cấp 7 2/1/31397, Mảnh Phi Phong Cấp 7 2/1/31399 | Túi Quà Võ Lâm (bị bỏ: 0,033% mỗi món cấp 6, 0,017% mỗi món cấp 7) | đủ 1.000 mảnh trùng luyện 1 món Kim Xà cùng cấp (`s/item/golden_snake_equip_fragment.lua`) | Kim Xà ô `foot`, `cape`; làm như `MonPhoBan.MANH_HC6`, `MANH_HC7` | dễ | thêm bốn món, mở lại dòng ở `TuiQua.ITEMS`. **Đã làm 27/12/2026** (mục 14) |
| Bao Tinh Thạch Thiên Thạch 2/1/1051 | Thần Tài Bảo Rương 2,5% | đổi ra 100 Thiên Thạch Tinh Thạch (`s/item/item_billing/dabaoyuntiejingshi.lua`) | `TrangBiBoCt.TTTT` | dễ | **Đã làm 27/12/2026** (mục 13) |
| Cường Hóa Quyển 12, 13, 14, 15 2/1/30424 tới 30427 | Túi Quà (bị bỏ, 0,1% mỗi loại) | cường hóa an toàn: thất bại khi lên +12, +13, +14, +15 thì giữ nguyên cấp (`s/item/item_safe_enhance.lua`, `EnhanceItem(3)`) | cường hóa Kim Xà (`kim-xa.md` mục 11 ghi "chờ nguồn", nay nguồn là Túi Quà) và cường hóa đồ thường | vừa | thêm lựa chọn dùng quyển khi cường hóa đúng cấp |
| Điểm Tinh Ngọc-Nhỏ 2/201/16 | lá trả phí Thương Hải 0,001% | nâng thẳng Văn Sức lên cấp 15 (`s/isolate/functions/armory/item/armory_enhance.lua`; `van-suc.md` ghi mục cường hóa cao cấp của Lưu Thi Anh bị chú thích) | Văn Sức | vừa | làm sau, tỉ lệ rất nhỏ. **Đã làm 27/12/2026** cùng Cổ Kim Thạch (mục 15) |
| Mảnh Bạch Kim 2/1/30346 | Hoàng Kim C 10% | "mảnh ghép trang bị Bạch Kim"; server không có công thức nào dùng, chỉ được trao (`s/online/viet_event/platinum_card/npc_platinum.lua`, `volambaohap/head.lua`) | không có | chờ quyết | **Đã làm 27/12/2026**: có món, rơi được, cất và bán được (mục 13) |

## 6. Rương, túi mở ra món khác

| Món (mã) | Bảng trong game | Công dụng theo server | Nối vào | Độ khó | Đề xuất |
|---|---|---|---|---|---|
| Ngũ Hành Bảo Rương 2/1/30320 | Hoàng Kim B 6% | mở ra 9 Ngũ Hành Huyền Thạch (`s/missions/liangshan/item/wuxing_bag.lua`) | Ngũ Hành Huyền Thạch | dễ sau mục 5 | làm cùng chuỗi Tinh Khắc |
| Thiên Ngoại Lưu Tinh 2/1/30321 | Hoàng Kim B 5% | mở ra 9 Mảnh Tinh Ngân (`s/missions/tianmenzhen/item/tmz_tianwailiuxing.lua`) | Mảnh Tinh Ngân | dễ sau mục 5 | như trên |
| Túi Đá Quý Cấp 7 2/1/31505 | Túi Quà (bị bỏ, 0,005%) | mở ra 1 đá quý cấp 7 khóa ngẫu nhiên (`s/isolate/functions/jubaozhai/item_gem_pag.lua`) | Đá quý (`dq_<loại>_7`), túi cấp 1 tới 6 đã có | dễ | thêm túi cấp 7. **Đã làm 27/12/2026** (mục 14) |
| Rương Trấn Phái 2/1/50027 | Túi Quà (bị bỏ, 0,005%) | đã bái sư thì mở ra 1 mật tịch trấn phái 0/112 ngẫu nhiên (`s/ksgvn/item/item_ruongtranphai.lua`) | sách trấn phái (`Game.TranPhai.cs`) | dễ | rút một cuốn trấn phái; tra `g_tbFactionBook_Master` để biết có rút theo hệ phái mình hay cả bảng. **Đã làm 27/12/2026**: rút đều trong 14 sách trấn phái game có (mục 14) |
| Túi Hạt Giống 2/1/30087 | Lương Sơn Mật Bảo Rương 1% | bản cũ mở ra 6 hạt 2/1/30086; server đang đóng ("Tính năng tạm đóng nhé") (`s/online/viet_event/200907/5/item_seedbag.lua`) | trồng cây Bồ Đề | chờ quyết | xem mục 9 |

## 7. Lệnh, vé, thẻ đổi

| Món (mã) | Bảng trong game | Công dụng theo server | Nối vào | Độ khó | Đề xuất |
|---|---|---|---|---|---|
| Tử Quang Lệnh 2/0/763 | Hoàng Kim C 20%, B 1% | cộng 100 điểm Tử Quang Các (`s/missions/tong_mission/item/item_ziguangling.lua`) | Tử Quang Các (ải bang) game chưa có | cần hệ mới | xem mục 9 |
| Tử Quang Mật Bảo 2/0/761 | Hoàng Kim C 20%, B 1% | nguyên liệu hợp thành cùng món rơi từ boss Tử Quang Các (`item_ziguangmibao.lua`) | như trên | cần hệ mới | xem mục 9 |
| Vé Đổi Trang Sức Ngoại Trang 2/1/31320 | Sự kiện tháng bảng 2 (2) | đủ số thì đổi trang sức ngoại trang ở Đại Sứ Phong Hoa; bản offline không có kịch bản đổi | thẻ Phong Hoa của Tủ áo (`thoi-trang.md` dòng 396 đã ghi món này) | vừa | cần chủ dự án đặt giá đổi [Đ] |
| Thẻ Ngoại Trang Chí Tôn 2/1/50266 | mốc 2.500 bánh C | đổi 1 bộ ngoại trang tùy chọn ở Đại Sứ Phong Hoa | Tủ áo | vừa | như trên |
| Thẻ Tọa Kỵ Truyền Thuyết 2/1/50265 | Sự kiện tháng bảng 2 (0,05) | gom đủ số thì đổi tọa kỵ bậc Truyền Thuyết ở Đại Sứ Phong Hoa; bản offline không có số thẻ cần | Thú cưỡi | chờ quyết | cần chủ dự án chốt số thẻ và danh sách thú |
| Thảo Phạt Lệnh 2/1/30915 | lá miễn phí Anh Hùng Kiếm Đãng 4% | phải có bang; mỗi ngày dùng một lần, nâng trần Hiệp Nghĩa Chi Chứng nhận trong ngày thêm 100 (`s/isolate/functions/tong_title/item/item_taofaling.lua`) | game không có bang và chưa thấy trần ngày Hiệp Nghĩa | chờ quyết | xem mục 9 |
| Đổi Tiêu Lệnh 2/95/918 | thưởng độ cống hiến tuần mốc 1.500 (`BaPheHd.GX_AWARD`) | nhận tiêu xa ở Quân Nhu Quan | vận tiêu chưa có | không làm | |
| Ngân Quyển (hàm `api_daily_limit_award_yinquan`) | bảng tinh lực Địa Huyền Cung | điểm của hệ VIP | không có | không làm | |

## 8. Tiện ích, mật tịch

| Món (mã) | Bảng trong game | Công dụng theo server | Nối vào | Độ khó | Đề xuất |
|---|---|---|---|---|---|
| Võ Lâm Bảo Điển 2/1/3206 | Túi Quà (bị bỏ, 0,01%) | 5 Ngũ Hành Mật Tịch cùng 1 Bảo Điển đổi 1 Ngũ Hành Mật Tịch toàn tập 0/107/157 (luyện tới tầng 10); hoặc 1 Lăng Ba Vi Bộ cùng 1 Bảo Điển đổi Lăng Ba Vi Bộ toàn tập (`s/item/wulinbaodian.lua`) | Ngũ Hành Mật tịch 155 đã có (Lan Hoa), Lăng Ba Vi Bộ có món chưa có công dụng | vừa | thêm cuốn 157 vào `Jx2Books` rồi làm lựa chọn đổi. **Đã làm 27/12/2026** hai lựa chọn mật tịch, bỏ lựa chọn Lăng Ba Vi Bộ (mục 15) |
| Thần Hành Bí Phổ 0/200/39 | Hoàng Kim B 5% | vật mang theo, chọn đích để tới các bản đồ luyện cấp, mỗi lần mất 3 độ bền (`s/item/shenxingbaodian.lua`) | game đã có bảng Thần hành | chờ quyết | xem mục 9 |
| Xẻng Kho Báu 2/95/927 | thưởng danh vọng thế lực mốc 20.000 (3 cái) | đào ở Thất Lạc Nhai: 30% Kho Báu Minh Môn, 30% Kho Báu Thiên Long Tự, 30% Kho Báu Quỳnh Kết, 10% Kho Báu Kinh Thế (`s/missions/yp/item/tieqiao.lua`, `yp_head.lua` tPVPItemInfo 25 tới 29) | Thất Lạc Nhai chưa có; game có đào Tàng Bảo Đồ (`Game.MatThat.cs`) | chờ quyết | xem mục 9 |
| Vô Hoa Tử 2/95/908, Bồ Đề Tử 2/95/909, Thái Hư Hóa Hình Đơn 2/95/914, Hoàng Đàn Tiên Chủng 2/95/905 | thưởng danh vọng thế lực mốc 20.000, 40.000 (2 viên); thưởng cống hiến tuần mốc 1.500 | cành và hạt trồng quanh Thái Hư Cổ Thụ; script hạt 914 báo tạm đóng (`s/missions/yp/item/treeseed.lua`) | trồng cây của game | chờ quyết | xem mục 9 |
| Khôi Lỗi Cơ Quan Nhân 2/95/5830 | mốc 3.000 bánh C | kéo dài tự tu luyện Chân Võ thêm 1 giờ | `mat-tich-day-du.md` mục 8 đã chốt không làm tự tu chân | không làm | giữ bỏ |
| Mảnh Cơ Quan Mặc Gia 2/1/31244 | quà đủ 2.000 bánh B (100 mảnh) | mảnh tượng người cho người trong thôn thu gom (nhiệm vụ) | không có | không làm | |

## 9. Cần hệ mới

| Món (mã) | Bảng trong game | Công dụng theo server | Hệ cần có |
|---|---|---|---|
| Sách Kỹ Năng Thú Nuôi cấp 1 tới 4 (ngẫu nhiên 15 loại) | rương Kim 6,2%, Bạch Kim 18%, Thần Tài 22,5% | sách kỹ năng của Bạn Đồng Hành | Bạn Đồng Hành |
| Túi Sách Kỹ Năng Thú Nuôi Cấp 6 2/1/31410 | Túi Quà, Sự kiện tháng bảng 1 (0,1), bảng 2 (0,05) | mở ra 1 sách cấp 6 ngẫu nhiên (`s/item/sixlevel_huobanbox.lua`) | Bạn Đồng Hành |
| Trứng Linh Thú-Cao 2/1/30728 | Sự kiện tháng bảng 2 (0,3) | mở ra Bạn Đồng Hành phục sinh cấp 2 tới 5 (`s/item/gaojilingshoudan.lua`) | Bạn Đồng Hành |
| Linh Lực Bạn Đồng Hành (thưởng điểm) | Ngôi Sao mỗi sao 3 điểm, Nữ Oa hộp 100 | điểm nâng Bạn Đồng Hành | Bạn Đồng Hành |
| ~~Mảnh Thái Dịch (Thái Dịch Hỗn Nguyên Công Đồ) 2/0/1082~~ | Sự kiện tháng bảng 1 (2), bảng 2 (3) | 1.000 tấm đổi 1 Thái Dịch Hỗn Nguyên Phổ 2/0/1083 để luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công (`s/online/jiuzhuanxuangong/taiyihunyuangongtujian.lua`) | Đã có từ 29/12/2026 (`tiem-nang.md` mục 6): cả hai bảng thưởng trao lại đúng trọng số; hộp, rương Thái Dịch Đồ 2/0/1093, 1094 bày ở Ngự Các mục Thông Thiên |
| Tinh Hồn 2/95/3855, Nguyệt Phách 2/102/232 | Sự kiện tháng bảng 1 (0,7; 0,3), mốc 5.000 bánh C (10 Nguyệt Phách) | Tu Luyện Châu: chuyển hóa ra 2.000 và 5.000 linh khí, kích hiệu quả hóa cảnh, chỉ dùng ở chuyển sinh 10 cấp 99 (`s/ksgvn/item/item_tuluyenchau.lua`) | Kinh Nghiệm Hóa Cảnh, Tu Luyện Châu |
| Hồi Tiên Đơn 2/1/30847 | Túi Quà (bị bỏ, 0,02%) | từ phục sinh 3 phải dùng khi lên cấp; nguyên liệu hóa cảnh (`s/misc/fair/`) | chuyển sinh cao, Hóa Cảnh |
| Cổ Phổ-Túi Tàn Quyển 2/1/50028 | Túi Quà (0,001%), mốc 1.200 bánh C | mở ra 1 trong 25 tàn quyển 2/1/50030 tới 50240; đủ 10 tàn quyển ghép Cổ phổ ở Cao Nhân ẩn sĩ Côn Lôn (`s/ksgvn/item/item_tui_copho_tanquyen.lua`) | Cổ phổ |
| Kim Lăng Tửu 2/95/822 | thưởng danh vọng thế lực mốc 2.000; Trí Đoạt Kinh Thư 1%; cống hiến tuần mốc 1.500 | trạng thái 20 phút để uống ở Thánh Hỏa lúc truyền đạo, nhận kinh nghiệm nhiều lần (`s/missions/yp/item/jinlingjiu.lua`) | Thánh vật truyền đạo của Thế Lực |
| Huyền Thạch 2/1/30997 | lá miễn phí Anh Hùng Kiếm Đãng 4% | vé rút thưởng Tụ Bảo Trai (`s/isolate/functions/jubaozhai/`) | Tụ Bảo Trai |
| Tử Quang Lệnh, Tử Quang Mật Bảo | xem mục 7 | | Tử Quang Các (bang) |
| Kho báu của Xẻng | xem mục 8 | | Thất Lạc Nhai |

## 10. Đề xuất làm trước

Thứ tự theo độ dễ nhân với số bảng và tỉ lệ bị mất lượt hiện nay. Ba lô đầu không đụng save (món vào `c.Mats`, quỹ mới cũng ở `c.Mats`).

1. **Sửa bảng trỏ trống (mục 3), khoảng nửa vòng. Đã làm 27/12/2026.** Gắn id cho Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Thiết Tinh 1 và 3, Bạch Câu Tiên Đơn ở ba bảng lá bài và Vạn Kiếm Trũng; đưa Tàng Rương, Thần Tài Bảo Rương, 100 chân khí, 50 lịch luyện, mật tịch siêu cấp về Sự kiện tháng. Việc này trả lại 18,4% lá miễn phí Anh Hùng Kiếm Đãng, 14% lá miễn phí và 2% lá trả phí Thương Hải, và đưa gần 7 trên 100 trọng số bảng 1 Sự kiện tháng về đúng tỉ lệ server.
2. **Lô Hoàng Kim A, một vòng. Đã làm 27/12/2026.** Tiểu Bạch Câu Hoàn, Tiểu Truyền Công Đơn, Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn. Chín món đều nối vào hệ có sẵn, trả lại 31% bảng A, 7% rương Kim và 2,5% Thần Tài.
3. **Tam Thanh và Lục Thần, một vòng** (đã làm 27/12/2026, mục 14). Tám món dùng chung một kiểu quỹ ủy thác, có mặt ở Hoàng Kim A, B, rương Kim (32%), Sự kiện tháng và Ngôi Sao lần 16.
4. **Thuốc và món ăn, nửa vòng** (đã làm 27/12/2026, mục 14). Ba thuốc cấp 6, hai Thiên Môn dược, Bánh Bột Vàng, Minh Nguyệt Dạ, Tây Bắc Vọng.
5. **Túi Quà, nửa vòng.** Bốn mảnh giày, phi phong Kim Xà, Túi Đá Quý Cấp 7, Rương Trấn Phái (đã làm 27/12/2026, mục 14); Cường Hóa Quyển 12 tới 15 (đã làm 27/12/2026, `chia-khoa-vang.md`).
6. **Chuỗi Tinh Khắc, một tới hai vòng.** Mảnh Tinh Ngân, Ngũ Hành Huyền Thạch, Ngũ Hành Bảo Rương, Thiên Ngoại Lưu Tinh, trả lại 18% bảng A và 11% bảng B.

## 11. Không làm hoặc cần chủ dự án quyết

- **Bảng C hạ Boss Hoàng Kim** mất 50% vào Tử Quang Lệnh, Tử Quang Mật Bảo, Mảnh Bạch Kim (ngày 27/12/2026 Mảnh Bạch Kim đã có món chỉ để cất, bán; chủ dự án chốt chờ hệ Tử Quang Các, hai món Tử Quang giữ nguyên). Đề xuất: giữ dòng theo server nhưng đổi món trao [Đ], ví dụ Tử Quang Lệnh, Mật Bảo trao Thiên Môn Kim Lệnh hay Mảnh Thiên Cang theo giá trị, Mảnh Bạch Kim nhập món chỉ để bán. Cách khác là bỏ ba dòng và chia lại trọng số như Túi Quà.
- **Sách kỹ năng thú nuôi** chiếm 6% tới 22% ba loại rương. Chừng nào chưa làm Bạn Đồng Hành thì nên chọn giữa để trống như bây giờ, hoặc bỏ dòng rồi chia lại trọng số.
- **Kinh Nghiệm Đơn-Cao, Siêu**: quy đổi 1 và 2 tỷ kinh nghiệm JX2 có thể cho vượt nhiều cấp. Cần chốt hệ số hoặc trần trước khi làm.
- **Hạt giống đã đóng trên server** (Túi Hạt Giống, Vô Hoa Tử, Bồ Đề Tử, Thái Hư Hóa Hình Đơn, Hoàng Đàn Tiên Chủng): có thể quy về hạt cây của game như vụ ba hạt Bát Nhã, hoặc để chỉ bán.
- **Thần Hành Bí Phổ**: game đã có Thần hành nên món thừa; có thể quy thành tiền bán hoặc bỏ.
- **Xẻng Kho Báu**: cần Thất Lạc Nhai; có thể mượn luật đào Tàng Bảo Đồ, nhưng bốn loại "Kho Báu" ra từ xẻng cũng chưa rõ công dụng.
- **Thảo Phạt Lệnh**: cần bang và trần ngày Hiệp Nghĩa Chi Chứng; bỏ điều kiện bang thì phải dựng trần ngày trước.
- **Thẻ Tọa Kỵ Truyền Thuyết, Thẻ Ngoại Trang Chí Tôn, Vé Đổi Trang Sức Ngoại Trang**: bản offline không có bảng đổi, phải tự đặt giá.
- **Tây Bắc Vọng**: đã làm cả phần 1.000 sinh lực tối đa bằng dòng điểm sinh lực sẵn có (mục 14).
- **Không làm**: Đổi Tiêu Lệnh, Ngân Quyển, Khôi Lỗi Cơ Quan Nhân, Mảnh Cơ Quan Mặc Gia; các món Mật thất đã bỏ (Trái cây, Huân chương dũng sĩ của chiến trường liên server, mũ lễ lao động, Bích Dao Thanh Tâm Đơn của nhiệm vụ Tây Bắc); thức ăn Cổ Mẫu (chủ dự án đã chốt bỏ ngày 27/12/2026).

## 12. Phụ lục: có món nhưng chưa có công dụng

Các món sau đã vào túi được và bán được nhưng chưa làm gì, vòng này chưa tra sâu: Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch (Sứ giả, Thương hội); Huyền Viêm Thiết, Viêm Linh Ti, Da Ma Lang, Da Địa Long, Tiên Âm Thạch, Lăng Ba Vi Bộ, Mật Tịch Tiêu Dao, Mật Tịch Tiêu Dao Tàn Quyển (thưởng boss thế giới, `WorldBoss.GOODS`). Nhóm da và tơ là nguyên liệu Linh Đồ, Lăng Ba Vi Bộ nối với Võ Lâm Bảo Điển ở mục 8. Cổ Kim Thạch đã có công dụng từ mục 15.

## 13. Đã làm ngày 27/12/2026

Lô "sửa dữ liệu để trống" và lô Hoàng Kim A, chủ dự án giao ngày 27/12/2026. Món mới ở `Data/MonThuong.cs` (luật `Sim/Game.MonThuong.cs`), hai loại Tụ Linh ở `Data/KinhMach.cs`, test ở `Tests/EditMode/MonThuongTests.cs`. Icon client ở ô atlas 545 tới 554 (`gen_goods.py` MON_FIRST_CELL, chỉ dán ô của mình), còn trống ô 555 tới 564 của dải.

- **Dữ liệu để trống.** Lá miễn phí Anh Hùng Kiếm Đãng, lá miễn phí và lá trả phí Thương Hải, sáu lá Vạn Kiếm Trũng nay trao Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Thiết Tinh 1, 3, Bạch Câu Tiên Đơn. Sự kiện tháng mở lại mật tịch siêu cấp lưu phái, 100 chân khí, 50 lịch luyện, Tàng Rương ở bảng 1, Tàng Rương và Thần Tài Bảo Rương ở bảng 2, mốc 1.600 bánh C (3 Thần Tài Bảo Rương), đúng trọng số server. Chân khí chưa có cảnh giới hay đã đầy thì mất như server; lịch luyện kẹp ở trần 5.000 **[Đ]**; Tân Thủ không nhận mật tịch siêu cấp vì chưa có lưu phái, như `SuperFactionBook` của server.
- **Tiểu Bạch Câu Hoàn** cộng 20 phút vào quỹ Bạch Câu Hoàn. **Tiểu Truyền Công Đơn, Truyền Công Đơn** cho 100.000 và 300.000 kinh nghiệm JX2 quy đổi bằng `WorldBoss.Xp`. **Võ Lâm Báo Mới** cho 1 danh vọng. **Quân Công Bài** cộng 1.000 điểm tích lũy chiến trường. **Bao Tinh Thạch Thiên Thạch** mở ra 100 Thiên Thạch Tinh Thạch khóa, cùng cờ khóa với Bao Thiên Thạch.
- **Sư Môn Lệnh Kỳ**: đã bái sư, mỗi ngày dùng một lần theo ngày GMT+7 của đồng hồ game; việc sư môn trả trong ngày đó được điểm sư môn gấp 3, cả phần khép vòng (`SectTaskReward`, như `factiontasklink_temp.lua`). Server còn bước đổi từ Sư Môn Lệnh Thư (gấp 2) lên gấp 3, game chưa có Lệnh Thư nên không có bước này.
- **Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn**: mỗi viên 480 phút ở quỹ riêng, chân khí mỗi phút gấp 2 và gấp 3 Tụ Linh Hoàn khi ủy thác rời mạng. Server để người chơi chọn quỹ khi đổi ở NPC; game tự tiêu quỹ Tiên Đơn trước, rồi Đại, rồi thường (chủ dự án chốt 27/12/2026). Ngôi Sao May Mắn mở lại dòng đổi Tụ Linh Tiên Đơn (449 hộp, 249 Vật phẩm Xu).
- **Mảnh Bạch Kim**: hai công thức của server (đổi trang bị Hạo Nguyệt, nâng Bạch Kim Viêm Đế ở NPC rương báu, `online_activites/treasure_box/npc_treasuer_chests.lua`) đều bị chú thích khỏi hội thoại, và game chưa có hai loại trang bị đó. Món rơi được ở bảng C hạ Boss Hoàng Kim, cất và bán cho tiệm 200 Đồng **[Đ]**; thẻ món ghi chưa có công dụng.
- Không cho auto dùng các món này, như Nhân Sâm Vạn Năm **[Đ]**. Không đổi save: mọi quỹ, ngày dùng đều ở `c.Mats`.

Chưa chốt:

- Cửa hàng Chìa Khóa Vàng của Võ Lâm Bảo Hạp: đã làm 27/12/2026; chìa 2/1/30133 của server đúng là Chìa Khóa Vàng game đang dùng (`docs/thiet-ke/chia-khoa-vang.md`).
- Muốn Mảnh Bạch Kim có công dụng thì phải có trang bị Hạo Nguyệt hoặc Bạch Kim Viêm Đế, và mở lại công thức mà server đã tắt; cần chủ dự án quyết.

## 14. Đã làm: lô Tam Thanh, Lục Thần, thuốc, món ăn, Túi Quà (27/12/2026)

Chủ dự án giao ngày 27/12/2026 lô 3, 4 và phần đầu lô 5 của mục 10. Mọi bảng thưởng nhắc tới các món dưới đây giờ trao được món: Boss Hoàng Kim (tám dòng ở bảng A, B, rương Kim, gắn id qua `GDP` của `gen_dun_cards.py` rồi sinh lại `HoangKimGen.cs`), Sự kiện tháng (11 dòng chuyển từ `DROP1`, `DROP2` sang `AWARD1`, `AWARD2`, tổng vẫn 100 và 101), Ngôi Sao sao thứ 16, Túi Quà (sáu dòng chuyển từ `DROPPED` sang `ITEMS`, tổng vẫn 21,222), lá miễn phí Thương Hải. Ô atlas 565 tới 578 (`gen_goods.py` `MC2_FIRST_CELL`).

**Tam Thanh, Lục Thần** (`Data/UyThac.cs`, `Sim/Game.UyThac.cs`). Nguồn: `s/item/item_billing/sanqingwan.lua`, `shengwangwan.lua`, `settings/item/item_use_add.ini` (Tiểu: 20 phút), `s/global/get_offline_point.lua`, `settings/player/reputationlevellimit.txt`, `s/vng/award/feature_award.lua` (`Use_Award_NgoiSao_16`).
- Dùng viên nạp 480 phút (Tiểu 20 phút) vào quỹ của loại đó: thường, Cường, Tiên Đơn, mỗi họ ba quỹ giây ở `c.Mats`, không đổi save. Lục Thần cần đủ 3.000 danh vọng lúc dùng như `OnUse` của server.
- Tỷ lệ: Tam Thanh 1 điểm cống hiến sư môn mỗi 20 phút, Cường mỗi 10 phút, Tiên Đơn 3 điểm mỗi 20 phút; Lục Thần 1 danh vọng mỗi 6, 3, 2 phút. Trần: điểm sư môn 20.000 tới cấp 75, danh vọng 500, 1.000, 9.000, 22.500, 45.000 theo các mốc cấp 10, 30, 50, 70, 80.
- **[Đ]** Server bắt ra NPC đổi thời gian ủy thác đã tích; game đổi luôn lúc tính thời gian vắng mặt. Runtime gọi `Game.UtOffline` cùng chỗ với sát khí (lúc nạp save với thời gian từ lần ghi trước, và khi chạy bù khoảng game không chạy), không cần Bạch Câu Hoàn hay auto. Quỹ Tiên Đơn tiêu trước rồi Cường, thường. Chạm trần thì thôi tiêu, phút còn lại giữ như `ActualTime` của server; phần điểm lẻ cộng dồn chứ không bỏ như `floor` của server.
- **[Đ]** Ô trống của `reputationlevellimit.txt` (danh vọng từ cấp 81, điểm sư môn từ cấp 76) coi là không có trần. Tân Thủ không đổi điểm sư môn, quỹ giữ nguyên.
- Ngự Các mục Bảo Đường bán Cường Tam Thanh 16 xu, Cường Lục Thần 12 xu, Tam Thanh Tiên Đơn 32 xu, Lục Thần Tiên Đơn 24 xu như `ib.txt` (1 xu bằng 2 linh thạch); viên thường và viên Tiểu server không bán. Hạn 7 ngày của bảng thưởng, 30 ngày của Ngự Các bỏ như các món khác.

**Thuốc cấp 6, cấp 2** (`MonPhoBan.POTS`): Linh Chi Tục Mệnh Hoàn, Dao Trì Đại Hoàn Đơn, Tuyết Sâm Phản Khí Hoàn là bình bậc 6 sinh lực, nội lực, cả hai. **[Đ]** Thiên Môn Hồng, Lam Dược là bình bậc 2, lá bài trao 5 bình qua id `pot:` (`MonPhoBan.POT_ID`); luật chỉ dùng trong phó bản của `item_tianmen_medicine.lua` bỏ.

**Món ăn cấp 6** (`Data/LatVat.cs`, theo `usable.txt` dòng 97, 99, 101): Bánh Bột Vàng sức mạnh +90 và 600 sinh lực mỗi 10 giây, Minh Nguyệt Dạ nội công +90 và 6 nội lực mỗi 10 giây, Tây Bắc Vọng gân cốt +80 và sinh lực tối đa +1.000, trong 300 giây. Ba mã dược hiệu 104, 109, 110 khác nhau nên ba món cộng dồn, ăn lại món đang có thì tính lại giờ. Hồi sinh lực theo điểm là dòng mới `hpRegen` (mỗi giây) trong `Chars.CalcStats`.

**Mảnh giày, phi phong Kim Xà** (`MonPhoBan.KxSet`): đủ 1.000 mảnh trùng luyện một giày hay phi phong cùng cấp, bốc đều một trong ba mẫu của bậc **[Đ]** như mảnh huy chương (script `golden_snake_equip_fragment.lua` không có trong bản bung). Túi Quà chia dòng `random(31383, 31385)` của server thành ba dòng mỗi dòng một phần ba `nRate`.

**Túi Đá Quý Cấp 7** (`Gem.Pouch(7)`): mở ra một viên cấp 7 khóa, loại ngẫu nhiên đều. **[Đ]** Bảng `tItem` của `item_gem_pag.lua` thiếu 31505 nên server mở túi bị lỗi; game theo lời dẫn.

**Rương Trấn Phái** (`ksgvn/item/item_ruongtranphai.lua`): đã gia nhập môn phái và còn ô hành trang thì mở ra một mật tịch trấn phái. Server rút đều cả bảng `g_tbFactionBook_Master`, không theo phái mình. **[Đ]** Tám sách của Côn Lôn, Minh Giáo, Thúy Yên, Đường Môn Nhậm Hiệp game chưa có nên chỉ rút trong 14 sách của `TranPhai.MASTERS`. Tranh rương dùng chung ô 6 (`secr_001`).

Kiểm: `MonChuaCo3Tests`, sim 64 giờ trước và sau giống hệt từng dòng (bỏ cột thời gian chạy thật), kẹt 0.

**Chưa chốt**
- Thời gian rời mạng đổi điểm luôn, không qua NPC ủy thác; chủ dự án muốn giữ bước ra NPC như server thì thêm hội thoại đổi ở một NPC trong thành.
- Cường Hóa Quyển 12 tới 15: đã làm 27/12/2026 (cường hóa an toàn, nguồn từ cửa hàng Chìa Khóa Vàng và Túi Quà Võ Lâm), `docs/thiet-ke/chia-khoa-vang.md`.

## 15. Đã làm: lô món dễ còn lại (27/12/2026)

Chủ dự án giao ngày 27/12/2026: làm mọi món xếp "dễ" hay "vừa" mà mục 13, 14 chưa làm, trừ chuỗi Tinh Khắc, món cần hệ mới, Sư Môn Lệnh Thư, công dụng của Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch, Cường Hóa Quyển 12 tới 15 cùng cửa hàng Chìa Khóa Vàng (việc của agent khác) và các món ở mục 11.

**Danh sách sau khi đọc lại cả tài liệu.** Ba món còn lại thuộc diện làm:

1. Thần Nông Đơn ở bảng 1 Sự kiện tháng (mục 3, dễ): chỉ gắn id, món vẫn chưa có công dụng.
2. Điểm Tinh Ngọc-Nhỏ (mục 5, vừa), làm kèm Cổ Kim Thạch (mục 12) vì hai đá dùng chung một script và một bảng.
3. Võ Lâm Bảo Điển (mục 8, vừa).

Các món "dễ", "vừa" khác đều bỏ qua theo lời giao: Kinh Nghiệm Đơn-Cao, Siêu (mục 11, chờ chốt hệ số), Mảnh Tinh Ngân, Ngũ Hành Huyền Thạch, Ngũ Hành Bảo Rương, Thiên Ngoại Lưu Tinh (chuỗi Tinh Khắc), Cường Hóa Quyển 12 tới 15 (agent khác), Vé Đổi Trang Sức Ngoại Trang, Thẻ Ngoại Trang Chí Tôn (mục 11, phải tự đặt giá đổi).

Món mới ở `Data/MonDe.cs`, luật ở `Sim/Game.MonDe.cs`, giao diện ở thẻ món của Túi đồ (`BagPanel.VsAdvanceBox`, `BaoDienBox`), test ở `Tests/EditMode/MonDeTests.cs`. Icon client ở ô atlas 600, 601 (`gen_goods.py` `MD_FIRST_CELL`; Võ Lâm Bảo Điển dùng tranh 会试资格证, Điểm Tinh Ngọc-Nhỏ dùng tranh 点睛玉 chung với Điểm Tinh Ngọc như server), còn trống ô 602 tới 619 của dải. Không đổi save, không cho auto dùng **[Đ]**.

- **Thần Nông Đơn** chuyển từ `SuKienThang.DROP1` sang `AWARD1` với trọng số 3 như `monthly_head.lua` dòng 271; tổng bảng vẫn 100, bảng 1 còn bỏ 3,1%. Món của Võ Lâm Sứ Giả nên trao vào hành trang, cất và bán như cũ.
- **Cổ Kim Thạch, Điểm Tinh Ngọc-Nhỏ** (`isolate/functions/armory/item/armory_enhance.lua`, `settings/item/enhance/armory_advance.txt`). Dùng đá ở bất cứ đâu, vì OnUse của server tự mở giao diện cường hóa loại 203 dù mục 203 của Lưu Thi Anh bị chú thích. Theo dòng 2 và dòng 4 của bảng, Cổ Kim Thạch nâng thẳng một Văn Sức lên +10, Điểm Tinh Ngọc-Nhỏ lên +15, tỉ lệ 100%, phẩm chất và cờ khóa giữ nguyên. Thẻ đá trong Túi đồ liệt kê Văn Sức đang mặc rồi trong hành trang, mỗi món một nút Dùng. **[Đ]** Văn Sức đã ở cấp đích hay cao hơn thì không cho dùng, để đá không kéo món xuống; đá khóa dùng trước và món không khóa thêm, như cường hóa thường. Điểm Tinh Ngọc thường 2/201/15 (dòng 3, lên +15 và Hoàn Mỹ) không có trong bảng thưởng nào nên chưa làm. Lá trả phí Thương Hải nay trao Điểm Tinh Ngọc-Nhỏ.
- **Võ Lâm Bảo Điển** (`item/wulinbaodian.lua`). Túi Quà mở lại dòng 0,01 (dòng 61 của `item_tuiqua_volam.lua`, hạn 30 ngày bỏ), tổng phần món vẫn 21,222. Dùng ở bất cứ đâu, mỗi lần đổi mất một Bảo Điển (bản khóa trước). Lựa chọn 1: năm Ngũ Hành Mật tịch 155 đổi một Mật tịch ngũ hành toàn tập 157, cuốn có phẩm chất chiêu 40 nên lần lên thành nào cũng chắc chắn tới thành 10. Lựa chọn 3: một cuốn sư môn sơ cấp của hệ phái mình, cuốn Mật tịch hay Tâm Pháp, đổi cuốn trung cấp cùng hệ phái; chưa vào lưu phái thì báo đúng lời server. Cuốn mới ở cấp 1, sinh bằng `MtRng` như các nguồn mật tịch khác. **[Đ]** Bảng `tGaojiMiji` của server chỉ có 14 hệ phái cũ, game áp cùng luật cho mọi hệ phái có cuốn trung cấp (`MatTichNguon.Of("trung", hệ phái)`). **[Đ]** Server để người chơi đặt cuốn vào ô; game tự chọn cuốn chưa khảm yếu quyết, cấp thấp trước, rồi ít thành, như đường đổi của Nhà Sưu Tầm, và không lấy cuốn đang mang ở hai ô. Lựa chọn 2 (Lăng Ba Vi Bộ đổi Lăng Ba Vi Bộ toàn tập 0/112/158) bỏ, vì game chưa có tuyệt kỹ Lăng Ba Vi Bộ nên cả hai cuốn đều chưa có công dụng.

Kiểm: `MonDeTests`, cùng các test bảng thưởng (`ShopTests`, `SuKienThangTests`, `TuiQuaTests`, `ThuongHaiTests`, `YenVanRewardTests`, `MonChuaCo3Tests`).

**Chưa chốt**
- Lăng Ba Vi Bộ và bản toàn tập cần hệ tuyệt kỹ 0/112 (kỹ năng di chuyển của phái Tiêu Dao) mới có công dụng.
- Muốn Thần Nông Đơn có công dụng thì cần ủy thác thu thập của kỹ năng sống, game chưa có.
