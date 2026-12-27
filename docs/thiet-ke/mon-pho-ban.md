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
- **Lặt vặt**: Ngũ Hoa Tụ Nguyên Tán (5 loại, +50 một tiềm năng 10 phút), Bánh ít Bác Bảo (+60 cả năm tiềm năng 3 phút) cần buff cộng điểm tiềm năng; Quân Công Chương, Đại, Huy Hoàng (công trạng nhân 2, 5, 10, kinh nghiệm nhân 1,5, 2, 2,5 khi nhận thưởng chiến trường); Mảnh Thú Cưỡi (1.000 mảnh nâng tốc ngựa đang cưỡi lên 140%); Thiên Lý Truyền Âm Phù Chỉ (phù chat Thế giới).
- **Đi theo hệ khác**: Ma Đao Thạch cấp 1 tới 3 (đã làm ngày 27/12/2026, mục 2.1), Phiếu Đổi Ngoại Trang (Tiệm Phong Hoa, trang sức đeo hông), Lưu Li Kim (chế Nhẫn Hào Hiệp), Bích Ngọc Linh Lung (gtask 315).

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

## 3. Nhóm C: cần cả một hệ lớn (chưa làm)

| Hệ | Món | Việc chính | Cỡ ước lượng |
|---|---|---|---|
| Kinh mạch | Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Kinh Mạch Đồng Nhân, Ngân Nhân | sáu cảnh giới, huyệt vị, chân khí có trần ngày | 3 tới 4 vòng |
| Đá quý | Huyết Trích, Nguyệt Bạch, Hổ Phách, Hắc Diệu Thạch cấp 1 tới 5, Túi Đá Quý cấp 1 tới 4 | đã làm ngày 26/12/2026 (`docs/thiet-ke/da-quy.md`): đục lỗ, khảm, tháo, ghép, túi, Rương May Mắn, chép đá khi nâng đồ | xong |
| Linh Thạch Bát Quái | Linh Thạch Nguyên Thạch cấp 4 tới 6 | Tụ Linh Đỉnh, linh thạch 7 cấp, bộ Bát Quái; phải đặt tên khác vì "linh thạch" là tiền của game | 3 vòng trở lên |
| Sát khí | Đấu hồn | đã làm ngày 27/12/2026 (`docs/thiet-ke/sat-khi.md`): sát khí 0 tới 10 thay hồi chiêu 60 giây của 22 chiêu trấn phái, tích theo giờ online và khi hạ quái, boss, người; chiến trường, lôi đài cấm; phó bản xóa hay khóa; luyện cấp 6 tới 10 bằng số lần tung; Đấu hồn (Lương Sơn, Sự kiện tháng, Ngự Các) và Nghịch Lân; ô số trên thanh kỹ năng | xong |
| Sự kiện tháng | Hộp Quà Sự Kiện | đã làm ngày 26/12/2026 (`docs/thiet-ke/su-kien-thang.md`): 12 tháng, Liên Chi ở Biện Kinh, đổi bánh, thưởng theo mốc | xong |
| Bang hội | Mảnh Lệnh Bài Bang Hội | chủ dự án đã thay Bang Hội Vinh Danh bằng hạng phe | không làm |

## 4. Thứ tự đề xuất

Chủ dự án chốt ngày 26/12/2026: Kim Xà 2 tới 7 sao (cùng dưỡng thành, trùng luyện, tinh luyện, cường hóa Kim Xà), rồi Sự kiện tháng, rồi Đá quý, rồi phần còn lại (Kinh mạch, lô lặt vặt nhóm B, phó bản bản đầy đủ). Ba hạt giống Bát Nhã nhỏ, Bát Nhã, Tứ Linh được bật trồng: chủ dự án chỉ ra hệ cây Bát Nhã chính là cây Bồ Đề của game, nên ba hạt quy về ba hạt cây Bồ Đề, trồng theo luật cây Bồ Đề.
