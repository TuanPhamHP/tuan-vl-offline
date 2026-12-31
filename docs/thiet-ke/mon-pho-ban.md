# Món bảng thưởng phó bản

Bảng thưởng của Vạn Kiếm Trũng, Thái Nhất Tháp, Lương Sơn và Địa Huyền Cung còn khoảng 120 món mà game chưa có; trước vòng này, rút trúng thì nhật ký chỉ ghi tên. Chủ dự án chốt ngày 25/12/2026 làm các món này ở một vòng riêng sau chuỗi Hỏa Phụng, tra nguồn và nhập từng món theo công dụng server. Tài liệu này ghi kết quả tra cứu, phần đã làm (nhóm A) và kế hoạch cho phần còn lại.

Nguồn là server JX2 offline ở `~/personal/jx2offline_tuan/extract/server`: dòng định nghĩa ở `settings/item/other.txt`, `quest.txt`, `usable.txt`, công dụng ở script dùng của từng món. Công tắc hệ thống (`script/system_switch_config.lua`): Kinh mạch bật, Đá quý bật, Bang Hội Vinh Danh bật, Thông Thiên Huyễn Cảnh tắt, Công trạng võ lâm tắt.

## 1. Nhóm A: dùng được với hệ game đã có (đã làm)

| Món | Mã | Công dụng server | Trong game |
|---|---|---|---|
| Mảnh Tu Chân Yếu Quyết | 2/1/30315 | 50 điểm tu luyện mỗi mảnh | cộng `c.TuVi`, kẹp ở trần tu vi |
| Tu Chân Yếu Quyết | 2/0/554 | 1.000 điểm tu luyện | món đã có (`Jx2Books.K_TU_CHAN`), bảng thưởng trỏ tới |
| MA_GivePopur(n) | hàm thưởng | n điểm tu luyện (nhiệm vụ ngày Lương Sơn, Địa Huyền Cung) | `DunCard.TuVi` |
| Thánh Vật Sư Môn | 2/1/30311 | 2 điểm cống hiến sư môn | cộng điểm sư môn tích lũy và tiêu được |
| Bạch Câu Tiên Đơn | 2/1/1008 | 8 giờ ủy thác, hiệu quả gấp 2 Bạch Câu Hoàn | quỹ ủy thác thứ ba `uy_thac_tien_s`, kinh nghiệm nhân 2, tiêu trước hai quỹ kia |
| Mảnh Thiên Môn | 2/1/30410 | 200 mảnh ghép 1 Thiên Môn Kim Lệnh | Dùng là ghép |
| Mảnh Thiên Cang | 2/1/30390 | 1 mảnh đổi 400.000 kinh nghiệm JX2, hay 999 mảnh ghép 1 Thiên Cang Lệnh | hai nút ở Túi đồ; ghép báo toàn server |
| Túi tiền | 2/1/30367 | tiền bằng giá bán, 9 vàng | cộng 9 vàng |
| Nhân Sâm Vạn Năm | 2/1/30071 | 5.000.000 kinh nghiệm JX2, từ cấp 60, tối đa 200 viên mỗi tháng | như server, tháng dương lịch GMT+7 |
| Bao Thiên Thạch | 2/1/1050 | 100 Thiên thạch | cộng 100 Thiên thạch (Kích hoạt vũ khí 76) |
| Hòa Thị Bích | 2/1/1001 | đổi 2.000 vàng; cấp 50 trở xuống không dùng, 51 tới 75 mỗi ngày một viên | như server, cách làm như Bàn Long Bích |
| Tẩy Tủy linh đơn | 2/0/137 | khôi phục toàn bộ điểm của một tiềm năng | chọn tiềm năng ở Túi đồ, trả hết điểm đã cộng |
| Thiên Thạch linh thạch | 2/1/1068 | ở Thợ rèn Lưu nâng thẳng vũ khí lên +7 | lựa chọn ở Thợ rèn Lưu, vũ khí đang cầm dưới +7 |
| Thiên thạch | 2/2/8 | vật liệu Kích hoạt vũ khí 76 | món đã có, bảng thưởng trỏ tới |
| Hắc Ngọc Đoạn Tục Cao, Vạn Vật Quy Nguyên Đơn, Sinh Sinh Hóa Tán, Cửu Chuyển Hoàn Hồn Đan | 1/0/6, 11, 16, 32 | thuốc hồi sinh lực, nội lực của engine | quy về bậc bình của game [Đ]: bình máu bậc 4, bình nội lực bậc 4, cả hai bậc 4, cả hai bậc 6 |
| Cây Bát Nhã nhỏ, Cây Bát Nhã, Cây Tứ Linh | 2/0/504, 2/0/398, 2/1/30269 | hạt giống, server tắt ("Tính năng tạm đóng nhé") | là hạt cây Bồ Đề của game (chủ dự án 26/12/2026): Bồ Đề Bình Dân, Bồ Đề Rụng Vàng (cần vào phái, rơi trái như Bát Nhã Đa Mật), Hồ Lô Hên Xui (bốn loại quả như Tứ Linh); trồng theo luật `docs/thiet-ke/trong-cay.md`; hạt riêng đã phát ở bản trước gộp vào hạt Bồ Đề khi nạp |
| Giày Vải Thô | 0/154/1 | giày Kim Xà 1 sao | đã có từ vòng Kim Xà |

Mười một món mới có tên, lời dẫn của server và icon client ở ô atlas 130 tới 140 (`MonPhoBan.LOOKS`, `gen_goods.py`). Bảng thưởng Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung sinh lại bằng `gen_dun_cards.py` với bảng mã `GDP`; bảng Vạn Kiếm Trũng trỏ thẳng tới khóa món mới. Luật chạy ở `Core/Sim/Game.MonPhoBan.cs`, kiểm ở `Tests/EditMode/MonPhoBanTests.cs`.

## 2. Nhóm B: cần một cơ chế nhỏ

- **Kim Xà nhiều sao** (42 món) và Mảnh Huy Chương Kim Xà cấp 6, 7: đã làm ngày 26/12/2026 (`docs/thiet-ke/kim-xa.md` mục 8); bảng thưởng trỏ tới món Kim Xà, hai loại mảnh ở ô atlas 141, 142.
- **Kim Xà trùng luyện, tinh luyện**: đã làm ngày 26/12/2026 (`docs/thiet-ke/kim-xa.md` mục 10): Luyện Lô Thiết tinh luyện dòng ẩn ở Ngũ Hành Tôn Giả, Tẩy Tâm Thạch có món nhưng trùng luyện tắt như server, hai loại khoáng mở bằng Bí Ngân Toản, Bí Ngân Chùy (ra đá cấp 1 tới 4 theo 50, 30, 15, 5%), Băng Tinh Thạch ghép 4 viên cấp thấp thành 1 viên cấp cao.
- **Cường hóa kiểu JX2**: đã làm cho Kim Xà ngày 26/12/2026 (`docs/thiet-ke/kim-xa.md` mục 11): Mảnh Thiên Thạch (cường hóa +1 tới +4), Hộp Mảnh Thiên Thạch nhỏ (10 mảnh), Bao mảnh Thiên Thạch (100 mảnh), Đại Định Hồn (giữ món ở +10 khi thất bại).
- **Lặt vặt**: đã làm ngày 27/12/2026 (mục 2.2): Ngũ Hoa, Thất Hoa Tụ Nguyên Tán, ba bánh ít, Bảo Rương Thiên Âm Tinh Lực của Địa Huyền Cung, Linh Thạch Nguyên Thạch cấp 1 tới 7 (chỉ có món), bốn loại Quân Công Chương, Mảnh Thú Cưỡi, Thiên Lý Truyền Âm Phù Chỉ.
- **Đi theo hệ khác**: Ma Đao Thạch cấp 1 tới 3 (đã làm ngày 27/12/2026, mục 2.1), Phiếu Đổi Ngoại Trang (đã làm ngày 27/12/2026, mục 2.3: thẻ Phong Hoa của Tủ áo, ngoại trang và trang sức đeo hông), Lưu Li Kim (chế Nhẫn Hào Hiệp) và Bích Ngọc Linh Lung (gtask 315) đã làm ngày 27/12/2026 cùng hệ Thế Lực Ba Phe (mục 2.4).

### 2.1 Ma Đao Thạch: mài vũ khí (đã làm 27/12/2026)

Nghiên cứu ở `~/personal/jx2-combat-formula/research/mon-pho-ban/nhom-b-he-khac.md` mục 1 (script `item_knife_stone.lua`, bảng `item_knife_stone.txt`, hàm `KItemKnife` và hàm gieo `0x77C6EE` của SO2GameSvrD). Ký hiệu [Đ] là quyết định của agent code.

- **Món**: `MonPhoBan.MDT_1`, `MDT_2`, `MDT_3` (`ma_dao_thach_1..3`, mã 2/1/30428–30430). Tên, lời dẫn, loại "Thần bí" theo `other.txt`; cấp 2 server gõ "Ma Đạo", game sửa thành "Ma Đao" như VNG. Phẩm theo cấp 2, 3, 4 [Đ]. Icon client `磨刀石1_A0`, `2_A0`, `3_A0` ở ô atlas cố định 315 tới 317 (`MDT_CELL`, khối `MDT_FIRST_CELL` ở cuối `gen_goods.py`, vì `GOODS` đã chạm ô 290 của Dung Luyện).
- **Lệnh**: `Game.KnifeWhy(Item w)` (null là mài được), `Game.Knife(Item w)`, `Game.KnifeRange(Item w)` (lực công đã cường hóa thấp nhất, cao nhất có thể ra, cho giao diện). Gieo ở `Items.KnifeRoll`, `Items.KnifeSpan`, `Items.KnifeReroll`. Auto không dùng.
- **Điều kiện**: vũ khí đang cầm hay trong hành trang, có mẫu JX2 và lực công gốc; cường hóa +0 tới +15, từ +16 trở lên không mài được vì bảng server chỉ có 16 dòng [Đ] (`KNIFE_PLUS_MAX`); không trong trạng thái chiến đấu như `GetFightState` của server, tức đã quá `Jx2Combat.STAMINA_FIGHT_T` (6 giây) từ đòn cuối, không bắt buộc ở thành [Đ]; không đang thử võ công, không trọng thương.
- **Chi phí** (`MonPhoBan.KnifeCost`, bảng `KNIFE_STONE`, `KNIFE_N`): +0..+5 đá cấp 1, 1 tới 6 viên; +6..+10 đá cấp 2, 1 tới 5 viên; +11..+15 đá cấp 3, 1 tới 5 viên; tiền `TrangBiBo.Money(cường hóa + 1)` (vàng JX2 của `NeedMoney`). Viên khóa trừ trước.
- **Gieo** (`KNIFE_BANDS`): mỗi đầu PMin, PMax, MMin, MMax gieo độc lập từ số của bảng mẫu theo năm dải của engine, trọng số 50, 35, 10, 4, 1 cho −10..0%, 0..+4%, +4..+7%, +7..+9%, +9..+10%; trong dải `x = v + v·d/100`, `n = ⌊2·x·e/100⌋ + 1`, kết quả `⌊x − x·e/100 + g_Random(n)⌋`. Đầu bằng 0 của mẫu giữ nguyên; min kẹp không vượt max; kết quả không nhỏ hơn 1 như `RollBase` [Đ]. Giữ cường hóa, dòng thuộc tính, khóa, lỗ đá quý và mọi trường khác. Cách sinh vũ khí mới (`RollJx2Base`, chia đều ±10%) không đổi.
- **RNG**: hạt riêng `id món × 7919 + 31 + KNIFE_SEED_K × (số lần đã mài + 1)`, `KNIFE_SEED_K` = 104.729, bộ đếm ở `c.Mats["mai_vk_n"]` (`K_KNIFE_N`). Không lệch chuỗi RNG chiến đấu, không tăng `SAVE_V` vì bốn số gốc vốn đã lưu trên món.
- **Nguồn**: nhiệm vụ ngày Lương Sơn, Địa Huyền Cung (trọng số server 1.500, 1.000, 500, món khóa; `GDP` của `gen_dun_cards.py`, sinh lại `LuongSonCardsGen.cs`, `DiaHuyenCungCardsGen.cs`); Túi Quà Võ Lâm (ba dòng từ `TuiQua.DROPPED` về `TuiQua.ITEMS` với nRate 1; 0,5; 0,05, ngay sau Túi Đá Quý như server); Ngự Các mục Kỳ Trân Các như VNG 20, 40, 100 xu, quy 1 xu = 2 linh thạch thành 40, 80, 200 linh thạch [Đ] (Ngự Các khóa nhân `LSK_RATE`). Chợ ủy thác và đấu giá của người chơi ảo không bày đá (`Game.OffGoodsIds`, như Chân Võ Hồn Thạch) để hàng chợ của save cũ không đổi [Đ].
- **Giao diện**: thẻ Ma Đao Thạch ở Túi đồ là giao diện mài (`BagPanel.KnifeBox`): vũ khí đang cầm rồi vũ khí trong hành trang có cấp cường hóa hợp loại đá, mỗi vũ khí ghi lực công hiện có, cao nhất (chuỗi client `LOC_KNIFE_STONE_WEAPON_ATK`), thấp nhất, số đá và vàng cần (`LOC_KNIFE_STONNE_ITEM_COST`, `LOC_KNIFE_STONE_MONEY_COST`) và nút Mài. Nút Dùng của đá báo `LOC_KNIFE_STONE_NOTICE` mà không trừ viên nào. Câu agent code tự viết ghi ở mục 7 của `giao-dien/trang-bi.md`.
- **Test**: `Tests/EditMode/MaDaoTests.cs` (bảng chi phí, 10.000 lần gieo nằm trong khoảng và tần suất năm dải, cùng hạt cùng kết quả, giữ cường hóa và dòng thuộc tính, điều kiện từ chối, nguồn đá).

### 2.2 Lặt vặt: thuốc tăng tiềm năng, bánh ít, rương tinh lực, Quân Công, Mảnh Thú Cưỡi, phù chỉ (đã làm 27/12/2026)

Nghiên cứu ở `~/personal/jx2-combat-formula/research/mon-pho-ban/nhom-b-lat-vat.md`; chủ dự án chốt phạm vi ngày 27/12/2026. Dữ liệu ở `Core/Data/LatVat.cs`, luật ở `Core/Sim/Game.LatVat.cs`, kiểm ở `Tests/EditMode/LatVatTests.cs`. Ký hiệu [Đ] là quyết định của agent code, cần chủ dự án xem lại.

- **Icon**: tranh lớn client ở khối ô atlas cố định 334 tới 358 (`LatVat.CELL`, khối `LV_FIRST_CELL` cuối `gen_goods.py`; ô 318, 319 là Sát khí). Ô 334 tới 338 Ngũ Hoa, 339 tới 348 Thất Hoa, 349 ba bánh ít chung một tranh như client, 350 tới 353 Quân Công Chương, Đại, Huy Hoàng, Vinh Dự, 354 Mảnh Thú Cưỡi, 355 phù chỉ, 356 tới 358 Nguyên Thạch thấp (cấp 1 tới 3), trung (4, 5), cao (6, 7).
- **Ngũ Hoa, Thất Hoa Tụ Nguyên Tán** 1/0/261–275 (`LatVat.TNT`): Ngũ Hoa +50 một tiềm năng, Thất Hoa +50 hai tiềm năng, 600 giây (`usable.txt` dòng 279 tới 293). Mười lăm món chung nhóm hiệu lực 196: dùng món mới thì thay món cũ, tính lại 600 giây; hồi dùng 2 giây (36 khung). Tên, lời dẫn server; lời dẫn Thất Hoa 270 tới 275 thiếu "kéo dài 10 phút" hay dấu chấm, Ngũ Hoa gân cốt thừa dấu phẩy, game sửa cho đủ câu.
- **Bánh ít** (`zong_zi_07.lua`): Bát Bảo 2/1/1125 +60 cả năm tiềm năng 180 giây, cộng dồn với Ngũ Hoa (mã trạng thái 11251 tới 11255); chân gà 2/1/1124 sinh lực tối đa +30% 600 giây; hai món này không dùng ở lôi đài (`leitai_chk`). Ngãi hương 2/1/1123 cho `floor(100.000 × cấp² / 6.400)` kinh nghiệm JX2 quy bằng `WorldBoss.Xp`, mỗi ngày tối đa 5 cái. Tên "bánh ít Bác Bảo" của `other.txt` sửa thành "Bánh ít Bát Bảo" như script server và VNG.
- **Hiệu lực có hạn**: giờ hết lưu ở `c.Mats` theo `c.Clock` (`tnt196_mon`, `tnt196_het`, `banh_bb_het`, `banh_ga_het`; Ngãi hương đếm ở `banh_ngai_ngay`, `banh_ngai_n`), không tăng `SAVE_V`; giữ qua đổi map, nạp lại và cả khi chết [Đ: server chưa rõ có xóa trạng thái khi chết không]. `Chars.CalcStats` cộng từ mảng dòng dựng sẵn (`TNT_LIVE`, `BB_LIVE`, `GA_LIVE`), không cấp phát. HUD hiện trạng thái chỉ để xem (Buff id `vp:<món>`, tranh món) dựng lại từ `c.Mats` mỗi nhịp (`Game.LvTick`). Auto không tự dùng.
- **Bảo Rương Thiên Âm Tinh Lực** (`npc/box1.lua`): xem `docs/thiet-ke/dia-huyen-cung.md` mục Bảo Rương Thiên Âm Tinh Lực. Server đã tắt rương này; chủ dự án chốt bật lại, bảng server cộng Thất Hoa và Nguyên Thạch cấp 1, 2, 3, 7 theo VNG với trọng số [Đ].
- **Linh Thạch Nguyên Thạch** cấp 1 tới 7 (2/1/30413–30419, khóa `nguyen_thach_1..7` vì khóa mở đầu `linh_thach` là tiền tệ): tên, tranh, lời dẫn server; từ vòng 1 Bát Quái (27/12/2026) dùng ở Túi đồ cộng 1 lượt Linh thạch (Khảm) đúng cấp vào Tụ Linh Đỉnh như `task/bagua/source_store.lua` (`docs/thiet-ke/bat-quai.md`).
- **Quân Công Chương** (`newbattles/sign_up_npc.lua`): Chương, Đại, Huy Hoàng, Vinh Dự 2/1/9999, 9998, 9977, 30642. Chọn trước ở NPC báo danh Biện Kinh (`Game.QcChoose`, khóa `qc_chon`), hết trận `EndBattle` tự trừ một cái (viên khóa trước; hết món thì về không dùng). Công trạng nhân 2, 5, 10, 14; kinh nghiệm trận đầu trong ngày nhân 1,5, 2, 2,5, 3; điểm tích lũy không nhân; Huân chương anh hùng thua (hay hòa) 1, 2, 3, 4, thắng 2, 3, 4, 5. Thưởng thêm KSG Nhạn Môn Quan (`ksg_system_listener.lua`): hệ số 1, 2, 5, 10, 14 theo loại cộng 1 khi thắng, thêm `2 × hệ số` Huân chương anh hùng khóa và `20 × hệ số` Hộp Quà Sự Kiện (`SuKienThang.SRC_CT` từ 10 lên 20). Dùng một trong ba món đầu từ hành trang: 1 Chương, 1 Đại, 1 Huy Hoàng và 100 vàng đổi 1 Vinh Dự không khóa như `AddItem` của server. Bỏ hạn dùng (món hàng game không có hạn). Ngự Các mục Quân Cơ bán Chương, Đại, Huy Hoàng 10, 40, 200 xu tức 20, 80, 400 linh thạch; chợ ủy thác, đấu giá không bày (`Game.OffGoodsIds`). Không làm Mộc Rương, công trạng võ lâm (server tắt), mặt nạ Gián Điệp.
- **Mảnh Thú Cưỡi** 2/1/31386: 1.000 mảnh nâng con ở ô thú cưỡi ("ngựa đang dùng" của lời dẫn) từ 120% lên bản Đẹp 140% theo 152 cặp của `collect/horse_upgrade.txt` (`Mounts.UPGRADE`, sinh bằng `Tools/Jx2Gen/gen_horse_upgrade.py`; bỏ cặp Tuần Lộc vì con gốc không có dòng tốc chạy). Chỉ con vĩnh viễn, chưa có bản Đẹp; đổi id trong danh sách và ô thú cưỡi, chuyển độ bền, dòng thêm sang con mới; không tăng `SAVE_V`. Lệnh `Game.MountUpgradeWhy`, `Game.MountUpgrade`; nút "Nâng lên …" ở thẻ ngựa của ô thú cưỡi (bảng Nhân vật), nút Dùng của mảnh ở Túi đồ cũng nâng. Túi Quà Võ Lâm trả dòng Mảnh Thú Cưỡi về `ITEMS` (nRate 1, ngay sau Đồng Tế Chi Nguyện như server).
- **Thiên Lý Truyền Âm Phù Chỉ** 2/1/3508: kênh Thế giới không tốn gì (chủ dự án chốt), nên phù chỉ chỉ có tên, tranh, lời dẫn server và bán cho tiệm 50 Đồng [Đ: cột Giá server là 0]. Khung chat hiện có chỉ có kênh Chung và Mật, câu nói không đòi gì (`Game.Chat`).
- **Nguồn đã gắn Id**: bảng thưởng Lương Sơn, Địa Huyền Cung, Thái Nhất Tháp (`GDP` của `gen_dun_cards.py`, sinh lại), Vạn Kiếm Trũng (phù chỉ), Sự kiện tháng (bảng 1: Chương 3, Đại 2, Huy Hoàng 1; bảng 2: Thất Hoa 266, 270, 273, 275 mỗi loại 1, Đại 4, Huy Hoàng 2, Ngãi hương 4, chân gà 4; mốc 10, 50, 300, 600 mỗi mốc 2 Chương, Đại, Huy Hoàng, Vinh Dự). Chú thích server ghi nhầm hai dòng bảng 2: "Bánh ít bát bảo" là 2/1/1123 Ngãi hương, "thất hoa tụ linh tán" là Thất Hoa Tụ Nguyên Tán.

### 2.3 Phiếu Đổi Ngoại Trang: thẻ Phong Hoa của Tủ áo (đã làm 27/12/2026)

Nghiên cứu ở `~/personal/jx2-combat-formula/research/mon-pho-ban/nhom-b-he-khac.md` mục 2. Chủ dự án chốt ngày 27/12/2026: không thêm NPC Đại Sứ Phong Hoa, thêm thẻ Phong Hoa trong Tủ áo, mua bằng phiếu kèm điểm Phong Hoa theo bảng server của tiệm 3071 và 3128; ngăn Trang sức bán bằng điểm giữ nguyên, hai đường mua song song. Luật và giao diện ở `docs/thiet-ke/thoi-trang.md` mục 15.8. Ký hiệu [Đ] là quyết định của agent code.

- **Món**: `PhongHoa.PHIEU` (`phieu_doi_ngoai_trang`, mã 2/1/31233), món hàng trong `c.Mats` như mọi món hàng khác, bản khóa có tiền tố `k_`. Tên, lời dẫn, loại "Thần bí" theo `other.txt` dòng 2624 (lời dẫn còn nhắc Đại Sứ Phong Hoa như server); phẩm 3 [Đ]. Icon client `普通外装兑换券a0` ở ô atlas cố định 360 (`PhongHoa.CELL`, khối `PH_FIRST_CELL` cuối `gen_goods.py`, ô 361 tới 369 để trống cho món sau của khối).
- **Nguồn đã gắn Id**: bảy dòng của bảng thưởng Lương Sơn (Rương Bạc, Rương Hảo Hán B tới E, lá trả phí Kim Rương 1, 2; `GDP` của `gen_dun_cards.py`, sinh lại `LuongSonCardsGen.cs`), trước đây nhật ký báo "game chưa có". Dòng "Vé Đổi Trang Sức Ngoại Trang" của Sự kiện tháng là món khác (2/1/31320, `monthly_head.lua` dòng 301), vẫn nằm ở `SuKienThang.DROP2`.
- **Dùng**: nút Mở ở Túi đồ mở thẳng thẻ Phong Hoa của Tủ áo. Auto không dùng.
- **Test**: `Tests/EditMode/PhongHoaTests.cs`.

### 2.4 Lưu Li Kim, Bích Ngọc Linh Lung (đã làm 27/12/2026)

Làm cùng hệ Thế Lực Ba Phe và trang sức Hào Hiệp, luật đủ ở [the-luc-ba-phe.md](the-luc-ba-phe.md).

- **Lưu Li Kim** (`BaPhe.LUU_LI_KIM`, 2/1/30684, ô atlas 370): nguyên liệu ghép Hào Hiệp Giới, Bội (10 viên mỗi món). Rương Thái Nhất Tháp bản Anh Hùng nay ra món thật (`GDP` của `gen_dun_cards.py`, sinh lại `ThaiNhatThapCardsGen.cs`); đổi ở ba Tiệm Danh Vọng thế lực từ 40.000 danh vọng bằng 200 Tiên Âm Thạch, 200 Lôi Viêm Thạch, 20 Linh Ngọc, 15 Thái Nhất Lệnh theo server (VNG bỏ Tiên Âm Thạch). Lôi Viêm Thạch chưa có nguồn.
- **Bích Ngọc Linh Lung** (`BaPhe.BICH_NGOC`, 2/1/30848, ô atlas 375): vật của bước 315 "Thu thập Bích Ngọc Linh Lung" (chuỗi Thế Lực Ba Phe 313–317, nhận ở Võ Lâm Minh trưởng lão Bách Hiểu Sinh khi trùng sinh 7 cấp 90). Nhân Kiếm Diệp Mộng ở ải 3 Vạn Kiếm Trũng rơi 50% mỗi lần hạ khi đang làm bước, cần 10 viên, trả ở Lý Đức Dực Quốc Vương được 7.000.000 kinh nghiệm JX2 (quy theo cấp); bỏ qua được bằng 2 Thiên Môn Kim Lệnh.
- Món kèm: Linh Thiết, Linh Ngọc, Lôi Viêm Thạch, Phối Phương Trang Sức Hào Hiệp, Tiên Ngọc Linh Hoàn, Võ Lâm Minh Tín Vật, Thư Biểu Dương (ô 371 tới 378).
- Đường 999 Lưu Li Kim đổi Nhẫn Hào Hiệp (Phế) không làm (server không bày ở tiệm nào, chủ dự án chốt).

## 3. Nhóm C: cần cả một hệ lớn (chưa làm)

| Hệ | Món | Việc chính | Cỡ ước lượng |
|---|---|---|---|
| Kinh mạch | Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Kinh Mạch Đồng Nhân, Ngân Nhân | sáu cảnh giới, huyệt vị, chân khí có trần ngày | 3 tới 4 vòng |
| Đá quý | Huyết Trích, Nguyệt Bạch, Hổ Phách, Hắc Diệu Thạch cấp 1 tới 5, Túi Đá Quý cấp 1 tới 4 | đã làm ngày 26/12/2026 (`docs/thiet-ke/da-quy.md`): đục lỗ, khảm, tháo, ghép, túi, Rương May Mắn, chép đá khi nâng đồ | xong |
| Linh Thạch Bát Quái | Linh Thạch Nguyên Thạch cấp 1 tới 7 (đã có món từ mục 2.2) | xong 27/12/2026, bốn vòng (`docs/thiet-ke/bat-quai.md`): viên đá khảm gọi là Linh thạch (Khảm), Tụ Linh Đỉnh (Nguyên Thạch, Linh Thạch bao cấp 7 cộng lượt), phôi Thiên Địa Huyền Hoàng linh khí 120 ở Ngự Các, khảm, quẻ, kích hoạt ở Thần Du Chân Nhân, quẻ kép; bộ Bát Quái, tách bộ, vật thêm vào, Bảo Điển ở Công Dã; rút bằng Nguyên Thạch, Thiên Cơ Toàn, phối phương và hợp thành; nguồn sư môn lần 5, chiến trường Nhạn Môn Quan, Túi Bảo Thạch, Vạn Bảo đồ; Vòng Thái Hư từ cây Bồ Đề. Bộ chưa hợp được tới khi có trang bị linh khí lẻ (chờ chủ dự án) | xong |
| Sát khí | Đấu hồn | đã làm ngày 27/12/2026 (`docs/thiet-ke/sat-khi.md`): sát khí 0 tới 10 thay hồi chiêu 60 giây của 22 chiêu trấn phái, tích theo giờ online và khi hạ quái, boss, người; chiến trường, lôi đài cấm; phó bản xóa hay khóa; luyện cấp 6 tới 10 bằng số lần tung; Đấu hồn (Lương Sơn, Sự kiện tháng, Ngự Các) và Nghịch Lân; ô số trên thanh kỹ năng | xong |
| Sự kiện tháng | Hộp Quà Sự Kiện | đã làm ngày 26/12/2026 (`docs/thiet-ke/su-kien-thang.md`): 12 tháng, Liên Chi ở Biện Kinh, đổi bánh, thưởng theo mốc | xong |
| Bang hội | Mảnh Lệnh Bài Bang Hội | chủ dự án đã thay Bang Hội Vinh Danh bằng hạng phe | không làm |

## 4. Thứ tự đề xuất

Chủ dự án chốt ngày 26/12/2026: Kim Xà 2 tới 7 sao (cùng dưỡng thành, trùng luyện, tinh luyện, cường hóa Kim Xà), rồi Sự kiện tháng, rồi Đá quý, rồi phần còn lại (Kinh mạch, lô lặt vặt nhóm B, phó bản bản đầy đủ). Ba hạt giống Bát Nhã nhỏ, Bát Nhã, Tứ Linh được bật trồng: chủ dự án chỉ ra hệ cây Bát Nhã chính là cây Bồ Đề của game, nên ba hạt quy về ba hạt cây Bồ Đề, trồng theo luật cây Bồ Đề.
