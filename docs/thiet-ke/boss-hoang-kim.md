# Boss Hoàng Kim và Thần Tài Bảo Rương

Chủ dự án giao ngày 27/12/2026: làm Boss Hoàng Kim theo script server `online/liangshanboss/` (lịch, map, chỗ, chỉ số, chiêu, bảng rơi), theo khuôn boss Lan Hoa, Anh Tử (`docs/thiet-ke/boss-lan-hoa.md`), và Thần Tài Bảo Rương, Mộc Rương theo server, nối vào hệ vật phẩm sẵn có. Số liệu bám server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`); chỗ server bỏ trống thì agent code tự quyết, ghi [Đ].

Mã: `Assets/Game/Core/Data/HoangKim.cs` (lịch, sáu hào kiệt, rương, món mới), `HoangKimGen.cs` (ba chỗ ra và mười một bảng thưởng, sinh bằng `Tools/Jx2Gen/gen_hoangkim.py` đọc thẳng Lua của server), `Assets/Game/Core/Sim/Game.HoangKim.cs` (boss, rương, Mật Bảo Rương, chìa khóa), `Game.ThanTai.cs` (Mộc Rương, bốn rương Thần Tài), `Assets/Game/Core/Bot/Bot.HoangKim.cs` (auto), thẻ `QuestsPanel.HoangKim.cs`, khung HUD `HudHoangKim.cs`, test `Assets/Game/Tests/EditMode/HoangKimTests.cs`.

**Tên gọi.** Trên server, "Boss Hoàng Kim" của gói `liangshanboss` là Boss Đại Hoàng Kim Lương Sơn: sáu hào kiệt Lương Sơn ra ở vùng Phượng Tường. Bốn boss Hoàng Long, Bá Vương, Thiên Cửu, Minh Võ mà trang VNG gọi là "Boss Hoàng Kim" là boss thế giới, game đã có (`docs/thiet-ke/boss-the-gioi.md`). Dòng Boss Hoàng Kim của `tinh-nang-con-thieu.md` gộp nhầm hai thứ này.

## 1. Nguồn server

| Phần | Tệp server | Nội dung |
|---|---|---|
| Lịch | `script/online/liangshanboss/npc/活动大使.lua` `Activity1_201206` | "Mỗi ngày 12:30, 15:30, 19:30, 22:30 sẽ xuất hiện Boss Đại Hoàng Kim Lương Sơn". Relay gọi `Create_LSB_BOSS(nRand)` của `gmscript.lua`, lịch Relay không có trong bản giải nén. Hoạt động chỉ mở 15/6 tới 6/7/2012 (`LSB_START_TIME`, `LSB_END_TIME`) |
| Sinh boss | `lsb_head.lua` `LSB_Create_Gold_Boss` | Chọn hào kiệt `gf_GetRandItemByTable(LSB_NPC_GOLD_BOSS, 1000)`, chỗ theo `nRand` của Relay; `SetNpcLifeTime` 30 phút; tin `Msg2Global` "Tại bản đồ %s (X:%d, Y:%d) có người phát hiện tung tích của Boss%s Hoàng Kim, các vị đại hiệp mau đi đánh bại để nhận thưởng." |
| Sáu hào kiệt | `lsb_npc_table.lua` `LSB_NPC_GOLD_BOSS` | Bệnh Quan Sác Dương Hùng 165, Báo Tử Đầu Lâm Xung, Hoa Hòa Thượng Lỗ Trí Thâm, Hắc Toàn Phong Lý Quỳ, Nhất Trượng Thanh Hổ Tam Nương, Phanh Mệnh Tam Lang Thạch Tú 167 mỗi người (tổng 1000) |
| Chỗ ra | `lsb_npc_table.lua` `LSB_GOLD_BOSS_LOCATION`, `LSB_GOLD_BOSS_XY` | 507 Long Môn trấn (1658,3350), hiện (207,209); 504 Bắc Phụng Tường (1450,3114), hiện (181,194); 501 Nam Phụng Tường (1495,2959), hiện (186,184) |
| Chỉ số | `settings/npcs.txt` dòng 2571 tới 2588 (`yangxiong`, `linchong`, `luzhishen`, `likui`, `husanliang`, `shixiu`) | Cấp 85; sinh lực 16.000.000; công ngoại và nội Dương Hùng, Lý Quỳ, Thạch Tú 4400–6000, Lâm Xung 3200–4400, Lỗ Trí Thâm 3600–5000, Hỗ Tam Nương 2400–3600; chính xác 2000; né 30; phòng thủ ngoại, nội 150 điểm 30%; Phạm vi 1200; AI 5; tốc chạy 20; khung đòn 18; thời gian phục hồi 20; không tệp rơi, không kinh nghiệm |
| Chiêu | cột kỹ năng của npcs.txt, tên ở `settings/skill/skills.txt` | Dương Hùng, Thạch Tú: 701 "NPC Đánh ngoại công (gần)" 60%, 622 "NPC Đánh loạn phạm vi lớn" 25%, 683 "Hình Xuyên Nhật Nguyệt" hay 685 "Khí Thông Tam Giới" 15%. Lâm Xung: 1397 bôn lang, 1398 ngự mã 15% mỗi chiêu, 1399 phá phong 70%. Lỗ Trí Thâm: 703 "NPC Đánh nội công (gần)" 70%, 1408 minh vương chú, 1409 xông kích phá. Lý Quỳ: 1402 tuyền phong, 610 "NPC Đánh giảm tốc" 70%, 622. Hỗ Tam Nương: 1411, 1412, 1413 múa kiếm. Cả sáu có 1336 "NPC vòng sáng duy trì" cấp 12 |
| Rương theo mốc máu | `settings/npc/boss_setting/梁山Boss.ini`, `lsb_goldboss.lua` `DealPer20` | Sinh lực dưới 80, 60, 40, 20% thì rải 40 "Bảo rương" (script `box_a.lua`) quanh chỗ ra, bán kính 400, sống 3 phút |
| Boss gục | `npc/gld_boos_death.lua` | Một mình: thưởng cố định C và 3 lượt bảng C trao thẳng; đội: 3 lượt gieo xúc xắc, mọi thành viên ở map, cấp 80 đã vào phái nhận thưởng cố định C. Luôn rải 40 "Đại Bảo Rương" (`box_b.lua`) bán kính 200, sống 3 phút. Tin "%s Đã đánh bại Boss%s Đại Hoàng Kim" |
| Hết giờ | `npc/gld_boss_remove.lua` | Chỉ xóa cờ, không báo |
| Rương | `npc/box/box_a.lua`, `box_b.lua`, `lsb_define.lua` | Ai cũng mở được, cấp 80 đã vào phái (`LSB_Check_LR`), hành trang còn chỗ, mỗi loại cách 60 giây (`Click_Space_time`). A: 50.000 kinh nghiệm, 10 Lương Sơn Mật Bảo Rương, một dòng bảng A. B: 100.000, 20 rương, bảng B. C: 500.000, 40 rương |
| Bảng thưởng | `lsb_award_table.lua` | A, B, C, Tinh Khắc, Thiên Nghĩa, Hiên Viên, Lương Sơn Mật Bảo Rương (mục 4) |
| Mật Bảo Rương | `item/lsmibox.lua` | Cần 1 Chìa khóa vàng Lương Sơn; 300.000 kinh nghiệm, 1 Mảnh Thiên Cang, một dòng bảng MBR (RandRange 100.000) |
| Chìa khóa | `活动大使.lua` `deal_exchange_201206`; `item/xiaobaolsjys.lua`, `dabaolsjys.lua` | 100 Mật Bảo Rương cộng 50 vàng đổi 1 chìa; túi chìa 10, 50 cái bán ở Ngự Các |
| Mộc Rương | `online_activites/treasure_box/trigger.lua`, `head.lua`; `online_activites/award.lua` | Mỗi 3600 giây online trong ngày một Mộc Rương (số đã nhận xóa mỗi ngày); trả mỗi việc ngày Lương Sơn một Mộc Rương; Thiên Môn Trận, Sát Thủ Đường, việc ngày Tier4 cũng cho (game chưa có các hoạt động này) |
| Thần Tài | `treasure_box/item/wooden_box.lua`, `treasure_box.lua`, `gold_box.lua`, `platina_box.lua`, `mammon_box.lua` | 25 Mộc Rương cộng 20 Xu vật phẩm (2/1/30230) ghép Tàng Rương; bốn rương mở ra một dòng bảng trên 10.000 |

Tên món theo `settings/item/other.txt`; đọc Lua bằng `~/personal/jx2-assets/tools/rules/common.py` (TCVN3, GBK).

## 2. Lịch và chỗ

- Bốn đợt mỗi ngày 12:30, 15:30, 19:30, 22:30 theo `c.Epoch`, ngày GMT+7, mỗi đợt 30 phút như lời Đại Sứ hoạt động của server. Không trùng Lan Hoa (9:30, 14:30, một giờ; đợt 15:30 bắt đầu đúng lúc Lan Hoa hết) và boss thế giới (14:30, 21:30, 20 phút). Hoạt động chạy mọi ngày, không giới hạn mùa 2012 như server (chủ dự án chốt 27/12/2026). Chỉ chạy khi `Game.HkOn` (App bật; sim, test để tắt).
- Hào kiệt rút theo trọng số `LSB_NPC_GOLD_BOSS`, chỗ chia đều trong ba chỗ [Đ: Relay truyền chỗ], cả hai bằng hạt giống năm-tháng-ngày-giờ `WorldBoss.Seed` như boss thế giới, Lan Hoa.
- Boss xong (gục hay hết giờ) ghi khóa đợt ở `c.Mats["hk_xong"]`, mở lại game giữa đợt thì không ra lại. Boss chỉ có thân khi người chơi đứng ở map của đợt; rời map giữ máu đã mất. Lúc vắng mặt không có thân, không có thưởng; tin gom lại báo khi quay về.
- Tin hệ thống: lúc ra câu Relay của server; lúc gục "{người} đã đánh bại Boss Đại Hoàng Kim {tên}."; hết giờ "Boss Đại Hoàng Kim {tên} ở {map} đã bỏ đi, hẹn giang hồ lần sau." [Đ: server không báo].

## 3. Chiến đấu

- Boss dã ngoại thường như Lan Hoa: chỉ số tuyệt đối của npcs.txt, bộ não quái thường, chủ động đánh trong tầm 1200/96 ô, vòng sáng 1336 (`Game.NpcAuraOn` như boss Lương Sơn trong phó bản). Model đã nhập cho phó bản Lương Sơn (`LuongSonGen.MOBS`), không cần Unity.
- Chiêu gộp vào chiêu đặc biệt của boss game [Đ]: Dương Hùng, Lâm Xung, Lỗ Trí Thâm, Lý Quỳ, Thạch Tú "slam" (vùng chấn động trước mặt mỗi 6–8,5 giây, thay 622 và các chiêu riêng); Hỗ Tam Nương "blood" (năm vùng quanh mục tiêu, thay ba thức múa kiếm); đòn thường đánh gần thay 701, 703, 610.
- Tốc chạy 20 đổi 3,8; khung đòn 18 đổi 1,1 giây; thời gian phục hồi 20 (quy ước `gen_npcs.py`).

## 4. Thưởng

Mọi kinh nghiệm là số JX2 quy đổi bằng `WorldBoss.Xp` như việc ngày Lương Sơn [Đ]; tiền là đồng JX2 quy đổi bằng `TrangBiBo.Money`. Món game đã có trao bằng `Game.DunGive`; món chưa có thì nhật ký ghi "(món này game chưa có)" như bảng thưởng phó bản, phần trọng số không chia lại.

- **Rương quanh boss.** Mỗi mốc 80, 60, 40, 20% sinh lực rải 40 Bảo rương; gục rải 40 Đại Bảo Rương; quanh chỗ ra của đợt (không theo chỗ boss đứng), sống 3 phút. Ai cấp 80 đã vào phái cũng mở được, không đòi đã đánh boss; mỗi loại cách 60 giây (`c.Mats["hk_cd_a"]`, `"hk_cd_b"`). Rương là quái làm vật, mượn model bảo rương Tàng Kiếm [Đ: model 资源宝箱 chưa nhập]. Không có đám đông ảo tranh rương như boss thế giới [Đ].
- **Đội ra đòn cuối** (người chơi, thú gọi ra, đồng đội bot; đứng ở map, cấp 80 đã vào phái): thưởng cố định C và 3 lượt bảng C trao thẳng như khi đánh một mình [Đ: game không có xúc xắc đội]. Bot giang hồ ra đòn cuối thì người chơi không được gì, rương vẫn rơi.
- **Thiên Cang Lệnh, Hiên Viên** của bảng C: server cho mỗi ngày cả server một lần, đã ra thì rút lại đều trong dòng 2 tới 6. Game giữ mỗi ngày một lần cho nhân vật (`c.Mats["hk_tcl"]`, `"hk_xv"`) [Đ]; hai món này báo toàn server.

| Bảng | Tổng | Dòng |
|---|---|---|
| A (Bảo rương) | 100 | Ngũ Hành Huyền Thạch 10, Mảnh Tinh Ngấn 8, Tiểu Nhân sâm quả 5, Võ lâm báo mới 5, Thánh Vật Sư Môn 5, Tiểu truyền công đơn 5, Truyền Công Đơn 6, Mảnh Tu Chân Yếu Quyết 5, Sư môn lệnh kỳ 5, Quân Công bài 5, Bồi Nguyên Đơn 5, Quân Công Chương 1, Tiểu Bạch Câu, Tam Thanh, Lục Thần hoàn 5 mỗi món, linh thạch cấp 1 10, cấp 2, 3 5 mỗi cấp |
| B (Đại Bảo Rương) | 100 | Ngũ hành bảo rương 6, Thiên Ngoại Lưu Tinh, Bạch Câu Hoàn, Tam Thanh hoàn, Lục Thần hoàn, Thần Nông Đơn, Đại Nhân sâm, Tiêu Kiếp tán, Tứ Linh Quy Nguyên Đơn, Thần hành bí phổ 5 mỗi món, Tử Quang Mật Bảo, Tử Quang Lệnh, Quân Công Đại, Thiên Thạch Tinh Thạch 1 mỗi món, 3, 6, 9 vàng 8 mỗi mức, linh thạch cấp 3, 4, 5 5 mỗi cấp, Tinh Khắc 4, Thiên Nghĩa 2 |
| C (hạ boss) | 100 | Thiên Cang Lệnh 5, Mảnh Bạch Kim 10, Tử Quang Mật Bảo 20, Tử Quang Lệnh 20, Tinh Khắc 30, Thiên Nghĩa 10, Hiên Viên 5 |
| Tinh Khắc, Thiên Nghĩa | 100 | 15 vũ khí 6 mỗi món, 5 nhẫn 2 mỗi món (mẫu items.tsv) |
| Hiên Viên | 100 | 15 vũ khí, 28 nhẫn Hiên Viên Chiến, Đấu (mẫu items.tsv) |
| MBR (Mật Bảo Rương) | 100.000 | Mảnh Thiên Cang 1, 2, 3, 6, 12, 60 cái (30.000 tới 1.000), bốn thuốc, Mảnh Thiên thạch, Tu Chân Yếu Quyết, Cây Bát Nhã nhỏ, Cây Bát Nhã, Túi hạt giống, ba loại Quân Công, Thiên Thạch Tinh Thạch, Định Hồn, Thiên Thạch linh thạch, Thiên Cang Lệnh, Đại Định Hồn (5 dòng báo toàn server), 9 tới 90 vàng |
| Tàng Rương | 10.000 | 5.000.000 kinh nghiệm 5050, 45 vàng 1000, Kim Rương 3000, Bạch Kim Rương 900, Thần Tài Bảo Rương 50 |
| Kim Rương | 10.000 | 5.000.000 kinh nghiệm 2000, 68 vàng 1000, chín loại thuốc ủy thác, ba loại Quân Công, sách kỹ năng thú nuôi cấp 1 622, Bạch Kim Rương 39 |
| Bạch Kim Rương | 10.000 | 10.000.000 kinh nghiệm 2600, 79 vàng 1000, ba loại Quân Công, bốn loại Thiên Thạch, Định Hồn, sách thú nuôi cấp 1, 2, Thần Tài Bảo Rương 100 |
| Thần Tài Bảo Rương | 10.000 | 50, 100, 200 triệu kinh nghiệm (1500, 1500, 500), Túi Thiên Thạch Tinh Thạch, Thiên Thạch linh thạch, Định Hồn, Đại Định Hồn 1000 mỗi món, Bao tinh thạch Thiên Thạch 250, sách thú nuôi cấp 1 tới 4 |

Linh thạch cấp k của server (vào Tụ Linh Đỉnh, `lspf_AddLingShiInBottle`) trao Linh Thạch Nguyên Thạch cấp k của game [Đ]. Hạn dùng của server (7, 30 ngày) không giữ vì món hàng của game chưa có hạn [Đ].

## 5. Thần Tài Bảo Rương

- **Nhận Mộc Rương**: cứ đủ 3600 giây online trong ngày một rương (`Game.AddOnline`, chỉ Runtime gọi; `c.Mats["ttb_ngay"]`, `"ttb_n"`); trả mỗi việc ngày Lương Sơn một rương. Không có trần ngày ngoài số giờ online, như server. Hoạt động luôn mở [Đ: server có kỳ `gf_CheckEventDateEx(46)`].
- **Ghép**: 25 Mộc Rương cộng 20 Vật phẩm Xu (`TrangBiBoCt.XU`, món Xu vật phẩm 2/1/30230 sẵn có) được 1 Tàng Rương; nút Dùng của Mộc Rương. Server hỏi xác nhận, game ghép luôn [Đ].
- **Mở**: Tàng, Kim, Bạch Kim, Thần Tài Bảo Rương ở Túi đồ, nút "Dùng N"; cần hành trang còn chỗ. Người chơi tự mở như server, auto không mở.
- Thương nhân Bảo Rương của server đã comment hết các lựa chọn (bán Mộc, Tàng Rương bằng Xu, đổi Bạch Kim Viêm Đế, Hạo Nguyệt), nên game không làm tiệm. Tụ Bảo Trai theo kỳ (`ksgvn/event/tubaotrai/`) chưa làm.

## 6. Auto

Cùng luật boss thế giới, Lan Hoa (`Bot.HoangKim.cs`, đứng sau Lan Hoa trong `Bot.Think`): auto bật và đủ điều kiện (`Game.HkAutoWhy`: cấp 80 đã vào phái như `LSB_Check_LR`, không bận việc khác) thì thần hành tới map, đánh boss, ghé mở Bảo rương gần khi hết 60 giây chờ; boss gục thì mở Đại Bảo Rương tới khi hết rương mở được rồi quay lại chỗ đang luyện. Chết 3 lần trong một đợt hay người chơi tự rời map thì thôi đợt đó. Lương Sơn Mật Bảo Rương và rương Thần Tài để người chơi tự mở.

## 7. Thẻ, HUD, Túi đồ

- Tab con thứ mười một "Hoàng Kim" ở tab Hoạt động của bảng Thế Giới (`H_HK`, liên kết DevShot `hk`): nhãn "Đang ra · còn mm:ss", "Còn n rương" hay "Đợt sau h:mm"; dòng Hôm nay, Đường đi, chỉ số hào kiệt đang ra, Điều kiện; quà bốn nhóm đọc từ `HoangKimGen`. Nút Tới nơi (`App.GoHoangKim`): khác map thì thần hành, bấm lần nữa chạy tới boss hay rương gần nhất. Chấm đỏ khi boss đang ra hay còn rương và người chơi đủ điều kiện. Tranh đầu, lời dẫn tạm, chờ agent thiết kế (`giao-dien/the-gioi.md` mục 8).
- Khung HUD giữa trên khi đứng ở map của đợt: tên, giờ còn, thanh máu, số rương mỗi loại và giờ chờ, nút Mở rương gần, Tới rương hay Đánh boss.
- Túi đồ: Lương Sơn Mật Bảo Rương có "Mở N" (mỗi rương một chìa) và "Đổi chìa khóa" (100 rương cộng 50 vàng; game chưa có NPC Đại Sứ hoạt động nên đặt ở thẻ món [Đ]).
- Bảy món mới ở `HoangKim.LOOKS`, icon gốc client ở atlas Jx2Goods ô 520 tới 526 (`gen_goods.py`, dải 520 tới 539 giao cho việc này), tên, lời dẫn theo other.txt. Không đổi cấu trúc save.

## 8. Các điểm [Đ]

1. Bốn đợt mọi ngày, không giới hạn mùa; chỗ chia đều, hào kiệt theo trọng số, rút bằng `WorldBoss.Seed`.
2. Chiêu gộp vào "slam", "blood" của boss game; tin hết giờ.
3. Đội ra đòn cuối nhận như khi đánh một mình; Thiên Cang Lệnh, Hiên Viên mỗi ngày một lần cho nhân vật.
4. Kinh nghiệm quy đổi bằng `WorldBoss.Xp`; linh thạch cấp k là Nguyên Thạch cấp k; bỏ hạn dùng; model rương mượn bảo rương Tàng Kiếm.
5. Đổi chìa khóa ở thẻ món; ghép Tàng Rương không hỏi xác nhận; Thần Tài luôn mở.

## 9. Chưa chốt

- Lương Sơn tín vật, Boss Trung, Tiểu Boss, túi chìa khóa ở Ngự Các: đã làm 27/12/2026, xem mục 10.
- **Món game chưa có** trong các bảng (xem `python3 -I Tools/Jx2Gen/gen_hoangkim.py`): Ngũ Hành Huyền Thạch, Mảnh Tinh Ngấn, Ngũ hành bảo rương, Thiên Ngoại Lưu Tinh, Thần hành bí phổ, Tử Quang Mật Bảo, Tử Quang Lệnh, Túi hạt giống, sách kỹ năng thú nuôi. Rút trúng thì chỉ ghi tên. Ngày 27/12/2026 đã có món (lô Hoàng Kim A, `docs/thiet-ke/mon-chua-co.md` mục 13): Tiểu Bạch Câu Hoàn, Tiểu Truyền Công Đơn, Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn và Mảnh Bạch Kim (chỉ cất, bán); tám dòng Tam Thanh, Lục Thần (lô Tam Thanh, Lục Thần, `docs/thiet-ke/mon-chua-co.md` mục 14).
- Tranh thẻ, lời dẫn, tên vui cho bảy món mới: chờ agent thiết kế.

## 10. Gọi hào kiệt bằng tín vật, Xuyên Vân Tiễn (27/12/2026)

Chủ dự án chốt ngày 27/12/2026 làm theo server, chạy mỗi ngày như Boss Hoàng Kim. Mã: `Data/HoangKimGoi.cs`, `Sim/Game.HoangKimGoi.cs`, khung HUD chung với Boss Hoàng Kim (`HudHoangKim.cs` `HgFrame`), dòng "Gọi hào kiệt" ở thẻ Hoạt động, test `ChiaVangTests.GoiHaoKiet`, `GoiRaBossDaiHoangKim`. Nguồn: `online/liangshanboss/lsb_trigger.lua`, `item/lsxinwu.lua`, `item/chuanyunjian.lua`, bốn tệp túi trong `item/`, `lsb_head.lua`, `lsb_npc_table.lua`, `npc/mid_boss_death.lua`, `sma_boss_death.lua`, `npc/box/box_c.lua`, `box_d.lua`, `box_e.lua`; chỉ số ở `settings/npcs.txt` dòng 2557 tới 2597.

- **Rơi tín vật:** cấp 80 đã vào phái, hạ quái của Long Môn trấn (Nhất Phẩm Đường Mật Sứ, Cao thủ quan ngoại), Bắc Phụng Tường (Yêu cơ Ba Tư, Tây Vực Hãn Phụ; game dựng bằng mẫu Tả hộ pháp, Hồng bào sứ giả) hay Nam Phụng Tường (Tây Bắc Tráng Hán, Tây Bắc Yên Hán) thì 20% rơi 1 Lương Sơn tín vật. RNG riêng `HkRng`; sim không tới cấp 80 nên chuỗi sim không đổi.
- **Gọi:** dùng 9 tín vật (mỗi ngày 5 lần) hay 1 Xuyên Vân Tiễn (không giới hạn) ở một trong ba map; hai món chung thời gian chờ 120 giây. Đang có hào kiệt hay rương Bảo Rương, Đại Bảo Rương của mình thì không gọi được, như `LSB_Check_NpcName`.
- **Rút:** Boss Đại Hoàng Kim 6, Boss Trung 60, Tiểu Boss 934 trên 1000. Boss Đại Hoàng Kim chỉ ra khi chưa có Boss Hoàng Kim nào đang sống, ngoài 2 giờ tới 10 giờ, và hôm nay mới gọi ra dưới 2 con (server đếm cả máy chủ, game đếm cho nhân vật **[Đ]**); không thì đổi đều thành Boss Trung hay Tiểu Boss. Boss Đại Hoàng Kim ra ở chỗ ra của map như đợt thường (sống 30 phút, rương theo mốc máu, thưởng C khi hạ), báo toàn server câu của server, và để lại Bảo Rương Hoàng Kim ở chỗ gọi (thưởng cố định C và một lượt bảng C). Đang có Boss Hoàng Kim do người chơi gọi lúc tới giờ đợt thì đợt đó không ra nữa (Relay thấy đã có boss).
- **Boss Trung, Tiểu Boss:** mười hai và hai mươi hai hào kiệt theo trọng số server, đứng ngay chỗ gọi, sống 10 và 5 phút. Cấp 85, sinh lực 300.000 và 200.000, công 800 tới 1.000, chính xác 2000, né 30, phòng thủ 100 điểm 20%. Chiêu 624 (634) gộp vào đòn thường **[Đ]**. Model theo NpcResType như mẫu phó bản Lương Sơn; Cao thủ quan ngoại lấy model quái Long Môn trấn. Sửa lỗi gõ ba tên server (Mao Đầu, Tinh, Úy) **[Đ]**.
- **Rương của người gọi:** người chơi hạ hào kiệt thì rương rơi ngay chỗ đứng, sống 3 phút: Tiểu Boss ra "{tên} Bảo Rương" (thưởng A), Boss Trung ra "Đại Bảo Rương của {tên}" (thưởng B). Mở cần cấp 80 đã vào phái, hành trang còn chỗ, không chờ 60 giây như rương quanh Boss Hoàng Kim. Bot giang hồ hạ thì không có rương.
- **Không lưu:** như Boss Hoàng Kim, thoát game thì hào kiệt, rương đang có mất; rời map thì giữ máu, quay lại thì dựng lại.
- **Ngự Các** (mục Lạc Viên): Xuyên Vân Tiễn Nhỏ (1 mũi) 7 xu, Xuyên Vân Tiễn Lớn (10 mũi) 70 xu, Chìa khóa vàng Lương Sơn Đại Bao (10 chìa) 150 xu, Tiểu Bao (50 chìa) 750 xu. Bản offline không bán các món này (`ib.txt` không có dòng); giá quy từ số server theo tỉ lệ 1 xu khoảng 3,5 vàng của bảng đổi Võ Lâm Bảo Hạp: Xuyên Vân Tiễn giá 250.000 đồng (25 vàng) ra 7 xu, chìa khóa đổi 50 vàng ra 15 xu **[Đ]**. Hai túi chìa giữ tên server dù "Đại Bao" là túi 10 chìa.
- **Auto:** không dùng tín vật, Xuyên Vân Tiễn, không mở túi **[Đ]**; tín vật rơi vào hành trang khi auto luyện ở ba map ấy.
- Icon client ở atlas `goods-icons.png` ô 589 tới 593 (`gen_goods.py` `CKV_FIRST_CELL`); Xuyên Vân Tiễn dùng chung ô 544 (tranh `holi_012`) với Pháo hoa đưa tin.
- Chưa chốt: ba việc ngày của Đại Sứ hoạt động (gtask 89, 90, 91, trong đó việc gọi 5 lần hào kiệt) chưa làm.

