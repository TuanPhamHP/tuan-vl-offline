# Kinh nghiệm lên cấp và hạ quái từ cấp 70 theo server JX2

Chủ dự án giao 28/12/2026: "Hiện tại game đang để kinh nghiệm lên cấp quá thấp. Search kinh nghiệm lên cấp từ 70 - 99 theo đúng server để cập nhật lại game theo đúng server." Cùng lúc chủ dự án chốt giữ đúng số server cho kinh nghiệm thưởng của chuỗi Tây Bắc, nên đường cong phải lên theo server chứ không hạ thưởng.

Lúc 11:40 cùng ngày chủ dự án chốt thêm hai điểm: kinh nghiệm hạ quái từ cấp 70 cũng theo server (mục 7), và sửa chỗ hai bộ quy đổi kinh nghiệm JX2 đọc lệch một dòng của bảng cấp (mục 6).

Code: bảng `Assets/Game/Core/Data/XpJx2.cs`, hàm `World.XpNeed` và bản sao `QuestsV2.Need`; kinh nghiệm quái ở `World.MobXpKill`, `World.MobXpAt`, `XpJx2.MobOf`, `XpJx2.MobAt` và bảng sinh `XpJx2Mob.cs` (`Tools/Jx2Gen/gen_mob_xp.py`); quy đổi ở `MatThat.Xp`, `WorldBoss.Xp`. Test `RebirthTests.DuongCongKinhNghiem`, `DuongCongJx2Cap70Toi99`, `KinhNghiemQuaiJx2TuCap70`, `WorldBossFightTests.QuyDoiKinhNghiem`. Không chạy sim theo yêu cầu chủ dự án 28/12.

## 1. Nguồn

- **Server**: `~/personal/jx2offline_tuan/extract/server/settings/uplevel.txt`, 100 dòng cấp 1 tới 100, chữ TCVN3. Cột 1 là "Kinh nghiệm thăng cấp nhân vật chưa chuyển sinh", cột 3 là điểm tiềm năng lúc chưa trùng sinh; cột 5, 9, 13, 17, 21 là kinh nghiệm của chuyển sinh 1 tới 5, mỗi cột có thêm một cột `ExpAdd` và một cột điểm tiềm năng. Bản trong `pak_settings_s/2803c186.txt`, bản Shiina và hai bản client giống hệt từng byte (md5 bắt đầu `ad2fd26d`).
- **Nghĩa của một dòng**: dòng cấp L là kinh nghiệm để từ cấp L − 1 lên L, nên kinh nghiệm để qua cấp L (cách game hiểu `World.XpNeed(L)`) là dòng cấp L + 1. Ba chỗ của server xác nhận điều này:
  - `script/online/abluemoon/abluemoon_npc.lua` dòng 365 và 376 hỏi "cấp L lên cấp L + 1 cần bao nhiêu kinh nghiệm" và lấy đáp án ở `getCell(L + 2, 2)`, tức dòng cấp L + 1.
  - `script/online/zgc_public_fun.lua` dòng 209 (`Zgc_pub_player_uplevel`, "kinh nghiệm cần để thăng cấp ở cấp hiện tại") có bảng mà phần tử L bằng dòng cấp L + 1 (phần tử 1 là 10, phần tử 90 là 857.601.585).
  - `script/online/worldcup06/mrfootball_npc.lua` dòng 123 và `afterworldcup06/item/present_bag_item.lua` dòng 16 đọc dòng `GetLevel() + 1`, kèm chú thích "lớn hơn kinh nghiệm thăng cấp 99" cho số 1.950.000.000 của dòng 99.
- **Cấp tối đa**: engine chỉ cho lên cấp khi cấp hiện tại không quá 98 (nghiên cứu `~/personal/jx2-combat-formula/research/tiem-nang/tiem-nang.md` mục "Khi lên cấp"), nên server dừng ở 99. Dòng cấp 100 có 2.000.000.000 kinh nghiệm và 0 điểm tiềm năng.
- **Web**: đã tra theo quy trình (VNG volam2.vnggames.com, 52pk, 17173, các cụm "bảng kinh nghiệm thăng cấp Võ Lâm 2", "剑网2 升级经验表", và theo số 745.740.509, 169.047.146, 1.950.000.000) nhưng không trang nào đăng bảng này, nên không có số web để đối chiếu. Năm bản file của server, Shiina và client trùng nhau, và bảng chép tay trong hai script trên khớp từng số, nên lấy file server làm chuẩn.
- `Tools/Jx2Gen/gen_matthat.py` (khoảng dòng 349) đã đọc cột 1 thành `MatThatGen.JX2_NEED` (chỉ số 0 là dòng cấp 1, có đủ 100 dòng chứ không tới 150 như chú thích). `XpJx2.NEED` chép 30 số của dòng cấp 71 tới 100; test so từng số với `MatThatGen.JX2_NEED`. Không gọi thẳng `MatThatGen` trong `World.XpNeed` để không kéo cả bảng mật thất vào vòng khởi tạo tĩnh của `World` và `QuestsV2`.

## 2. Luật mới

- Cấp 1 tới 69: giữ nguyên đường cong cũ (`XP_MUL`, `XP_SLOPE`), từng số như trước. Chỗ nối 69 với 70 vẫn tăng (2.064.994 lên 12.710.867, gấp 6,2) nên không phải sửa cấp dưới 70.
- Cấp 70 tới 99: `World.XpNeed(L)` bằng dòng cấp L + 1 của `uplevel.txt`.
- **[Đ] Cấp 99** lấy dòng cấp 100 (2.000.000.000): server không cho lên 100 nên dòng này chỉ là trần, nhưng game có cấp tới 125 nên cần một số để qua 99.
- **[Đ] Cấp 96, 97, 98** cùng 1.950.000.000 như server (dòng 97, 98, 99 bằng nhau). Test đường cong cho hai cấp này bằng cấp 96, mọi cấp khác vẫn phải tăng ngặt.
- **[Đ] Cấp 100 tới 125**: server không có số. Giữ tỉ lệ giữa các cấp của đường cong cũ và neo ở cấp 99, tức `XpNeed(L) = 2.000.000.000 × cũ(L) / cũ(99)`; cấp 100 hơn cấp 99 khoảng 4%, cấp 124 gấp khoảng 8,3 lần cấp 99. Mọi cấp trên 99 vì thế gấp khoảng 270 lần số cũ.
- **Trùng sinh** nhân `World.RebirthXpK(n)` = 1 + 0,2 × số lần trùng sinh lên số mới (chủ dự án chốt 01/01/2027, thay hệ số 0,6 cũ của agent): mỗi lần trùng sinh cần nhiều kinh nghiệm hơn lần trước, lần 1 gấp 1,2, lần 2 gấp 1,4, không trần. Cột chuyển sinh của server thuộc luật khác hẳn: chuyển sinh n đòi nhiều hơn chưa chuyển sinh (cấp 80 chuyển sinh 1 là 300.000.000), có cột `ExpAdd` khác 0 ở cấp cao và số không tăng đều (chuyển sinh 2 cấp 83 là 2.000.000.000, cấp 84 là 500.000.000 kèm `ExpAdd` 1), còn trùng sinh của game là từ cấp 125 về cấp 10 (`Economy.REBIRTH_LEVEL`, `REBIRTH_START`). Ghép cột server vào luật đó sẽ làm lệch cả hệ trùng sinh, nên chưa làm.

## 3. Bảng cũ và mới

Kinh nghiệm để qua cấp, chưa trùng sinh.

| Cấp | Cũ | Mới | Mới / cũ |
|---|---|---|---|
| 69 | 2.064.994 | 2.064.994 | 1,0 |
| 70 | 2.161.238 | 12.710.867 | 5,9 |
| 71 | 2.261.405 | 16.524.127 | 7,3 |
| 72 | 2.365.639 | 21.481.365 | 9,1 |
| 73 | 2.474.091 | 27.925.775 | 11,3 |
| 74 | 2.586.915 | 37.699.796 | 14,6 |
| 75 | 2.704.273 | 50.894.725 | 18,8 |
| 76 | 2.826.330 | 68.707.878 | 24,3 |
| 77 | 2.953.258 | 92.755.636 | 31,4 |
| 78 | 3.085.235 | 125.220.108 | 40,6 |
| 79 | 3.222.444 | 169.047.146 | 52,5 |
| 80 | 3.365.076 | 196.094.689 | 58,3 |
| 81 | 3.513.327 | 227.469.839 | 64,7 |
| 82 | 3.667.401 | 263.865.014 | 71,9 |
| 83 | 3.827.506 | 306.083.416 | 80,0 |
| 84 | 3.993.861 | 355.056.762 | 88,9 |
| 85 | 4.166.691 | 411.865.844 | 98,8 |
| 86 | 4.346.226 | 477.764.379 | 109,9 |
| 87 | 4.532.708 | 554.206.680 | 122,3 |
| 88 | 4.726.385 | 642.879.749 | 136,0 |
| 89 | 4.927.512 | 745.740.509 | 151,3 |
| 90 | 5.136.355 | 857.601.585 | 167,0 |
| 91 | 5.353.189 | 986.241.823 | 184,2 |
| 92 | 5.578.295 | 1.134.178.096 | 203,3 |
| 93 | 5.811.967 | 1.304.304.811 | 224,4 |
| 94 | 6.054.508 | 1.499.950.532 | 247,7 |
| 95 | 6.306.230 | 1.724.943.112 | 273,5 |
| 96 | 6.567.455 | 1.950.000.000 | 296,9 |
| 97 | 6.838.519 | 1.950.000.000 | 285,1 |
| 98 | 7.119.764 | 1.950.000.000 | 273,9 |
| 99 | 7.411.549 | 2.000.000.000 | 269,8 |
| 100 | 7.714.241 | 2.081.681.128 | 269,8 |
| 110 | 18.473.822 | 4.985.144.557 | 269,8 |
| 120 | 43.740.708 | 11.803.391.393 | 269,8 |
| 124 | 61.574.154 | 16.615.730.901 | 269,8 |

Tổng để đi từ cấp 70 lên 100 là 20.161.214.263, trước là 129.885.352 (gấp 155). Tổng từ 100 lên 125 là khoảng 178 tỷ, trước là 660 triệu. Tổng từ cấp 1 lên 70 không đổi (53.133.659).

Ví dụ: Tây Bắc xb4 (3.798.000 kinh nghiệm server, cấp 70) trước đây bằng 1,76 cấp, nay bằng 30% một cấp; lần nhận chiến trường tối thiểu 5.000.000 (`ChienTruong.XP_DAY_MIN`) ở cấp 80 trước bằng 1,5 cấp, nay bằng 2,5% một cấp.

## 4. Save

Không đổi cấu trúc, không tăng `SAVE_V`. Nhân vật đang ở cấp 70 trở lên giữ nguyên `c.Xp`; số mới ở mọi cấp từ 70 đều lớn hơn số cũ nên phần trăm tiến độ trong cấp giảm và không ai tự lên cấp. Không có cấp nào số mới thấp hơn số cũ; nếu sau này có thì vòng lên cấp trong `Game.GainXp` (`Game.Combat.cs`, `while (c.Xp >= World.XpNeed(...))`) tự xử lý ở lần cộng kinh nghiệm kế tiếp. Kinh nghiệm lưu bằng `double`, không có chỗ ép kiểu `int`, nên số tới vài chục tỷ ở cấp 100 tới 125 không tràn.

## 5. Hệ thống chịu ảnh hưởng

Những hệ tính theo tỉ lệ `World.XpNeed` tự tăng theo đường cong mới, đúng tinh thần server vì server cũng tính các khoản này theo bảng cấp. Các hệ này không sửa:

- Thưởng tính bằng phần trăm một cấp: chiến trường (`Game.ChienTruong.cs`, phần `aw.Xp × XpNeed × QC_XP`), Đưa thư (`Game.DuaThu.cs`, `XP_K`, `XP_K_HIGH`, phần gói `XpK`), việc sư môn (`Economy.SumonXp`, kể cả `SUMON_XP_MUL` = 3), tu vi Thế Lực (`Game.TheLuc.cs`, `XP_PCT`), Trấn phái (`Game.TranPhai.cs`), luật chung của việc JX2 không ghi số riêng (`Quests.cs`: 70% một cấp, việc có thủ lĩnh 90%, thư `QuestsJx2.LETTER_XP`).
- Quy đổi kinh nghiệm JX2 sang thang game (đã sửa chỗ đọc dòng, mục 6): `WorldBoss.Xp` dùng ở boss thế giới, Ba Phe, Ba Phe hoạt động, Boss sư môn, nhiệm vụ danh vọng, Địa Huyền Cung, Hoàng Kim, Hoàng Kim gọi, Hỏa Phụng, Lan Hoa, Lật vật, Lương Sơn, Môn phó bản, Môn thưởng, Ngôi Sao, Sứ Giả, Thái Hư, Thái Nhất Tháp, Thiên Môn Trận, Thông Thiên, Vạn Kiếm Trũng và phần thêm mỗi ngày của chiến trường; `MatThat.Xp` dùng ở mật thất, truy nã sát thủ và Sát Thủ Đường.
- Chi phí lên cấp chiêu kiểu mới (`Economy.SkillUpCost`: 2% cộng 0,5% mỗi cấp chiêu của số cần lên cấp hiện tại), vẫn cùng tỉ lệ nên người chơi tốn cùng phần trăm thanh kinh nghiệm.
- Hiển thị và kiểm: thanh kinh nghiệm HUD (`HudTop.cs`), bảng Nhân vật (`CharPanel.cs`), giá trị Đưa thư hiện trên bảng Thế Giới (`QuestsPanel.NhiemVu.cs`), trần kinh nghiệm của trang bị bộ chiến trường (`Game.TrangBiBo.Ct.cs`), kiểm "kinh nghiệm đã đầy" (`Game.MonThuong.cs`, `Game.MonPhoBan.cs`), xếp hạng cấp giang hồ (`Game.GiangHo.Social.cs`), nhật ký tổng kinh nghiệm của auto (`Bot.TotalXp`).

Thưởng số server thô của các chuỗi nhiệm vụ JX2 (`Exp_Award_List` × 2 cộng `world_task_exp.ini`, các bước Ba Phe 4.500.000 và 7.000.000) và `ChienTruong.XP_DAY_MIN` không theo bảng cấp nên giữ nguyên số, và vì vậy nhỏ đi nhiều so với một cấp từ 70 trở lên, đúng như server.

Hệ số × 2 của thưởng nhiệm vụ: không phải hệ số game tự nhân để bù đường cong thấp. Đó là chính công thức của server, `GivePlayerAward` ở `script/task/world/task_award.lua` dòng 1933 viết `local nExp = Exp_Award_List[QuestLevel][Difficulty] * 2` (tiền cũng × 2 nhưng `Earn` bị tắt, danh vọng × 4). Không tìm thấy chỗ nào khác cố ý nhân thêm kinh nghiệm để bù đường cong. Các mức tăng thưởng của chủ dự án ngày 28/12 (commit `26b38872`: truy nã × 1,15, sư môn × 3, chiến trường tối thiểu 5 triệu) là quyết định riêng của chủ dự án, giữ nguyên.

## 6. Quy đổi kinh nghiệm JX2: sửa chỗ đọc lệch một dòng

Server tính kinh nghiệm để qua cấp L bằng dòng cấp L + 1 của `uplevel.txt` (mục 1). Trước 28/12/2026 hai bộ quy đổi đọc dòng cấp L, lệch một dòng.

- `MatThat.Xp` (cùng phần trăm một cấp ở cấp hiện tại): nay lấy `MatThatGen.JX2_NEED[L]`, tức dòng cấp L + 1, ở mọi cấp 1 tới 99. Vì `World.XpNeed` ở cấp 70 tới 99 đã là số server, người chưa trùng sinh ở dải này nhận đúng số JX2 như server; người đã trùng sinh nhận theo `World.RebirthXpK` (lần 1 gấp 1,2), cùng phần trăm một cấp. Dưới 70 thưởng giảm theo tỉ lệ dòng L trên dòng L + 1, khoảng 11 tới 15% ở cấp 20 tới 69, vì trước đó số chia nhỏ hơn số đúng.
- `WorldBoss.Xp`: `JX2_NEED_90` đổi từ 745.740.509 (dòng cấp 90) sang 857.601.585 (dòng cấp 91). **[Đ]** Ở cấp 70 tới 99 hàm lấy kinh nghiệm lên cấp JX2 của chính cấp người chơi (`XpJx2.NEED`) thay vì mốc cấp 90, nên ở dải này cũng nhận đúng số JX2 như server; trước đó cấp 80 chỉ nhận 0,26 lần, cấp 99 nhận 2,68 lần. Cấp dưới 70 và trên 99 vẫn theo mốc cấp 90 như thiết kế cũ, thưởng giảm 13% vì mốc đúng lớn hơn.
- Hạ boss thế giới 8 triệu ở cấp 90 là 0,93% một cấp (trước ghi 1,07%).

## 7. Kinh nghiệm hạ quái từ cấp 70

**Nguồn.** `settings/npcs.txt` có cột "Cấp" và "Trị kinh nghiệm 1", "Trị kinh nghiệm 2" (bản giải ở `~/personal/jx2-assets/catalog/rules/npc/npcs.json`, khóa `level`, `exp1`, `exp2`). Trong 229 mẫu quái thường mà game dùng (`Jx2Npcs.MOBS`, id `jxm_<dòng>`), chỉ 5 mẫu ở cấp 1 tới 20 có hai cột khác nhau, nên lấy cột 1 [Đ]. Không thấy hằng số kinh nghiệm quái nào trong `gblvar_cfg.ini` hay `npc_settings.ini`, nên kinh nghiệm gốc lấy đúng cột này. Các hệ số nhân thấy trong script là nhân đôi kinh nghiệm theo vật phẩm (`DoubleExpTime`), linh khí trời đất (`GetExpScale`) và kinh nghiệm sức khỏe (`GetGoldenExp`); game đã có phần tương tự ở `XclK`, `XpMul`, `St.XpP`. Hệ số chênh cấp của engine chưa đọc được từ mã máy chủ.

**Ánh xạ.** Quái trên map JX2 của game có ánh xạ sang mẫu server: id `jxm_<dòng>` là dòng của `npcs.txt`, và cấp bãi (`CampDef.Lvl`) trùng cấp mẫu ở mọi khoảng 10 cấp (trung vị bằng nhau, đếm trên 2.950 bãi của `Jx2Maps.cs`). Ở cấp 70 tới 99, mẫu server cho khoảng 850 tới 2.150 kinh nghiệm mỗi con và gần như không tăng theo cấp.

**Luật** (`World.MobXpKill`, `XpJx2.MobOf`):

- Dưới 70 giữ công thức cũ `World.MobXp(cấp) × MobDef.Xp`, từng số như trước.
- Từ 70, quái thường có mẫu trong `XpJx2Mob.MOB` (79 mẫu từ cấp 68, có kinh nghiệm, không phải trùm) mà cấp lệch cấp mẫu không quá 2 thì lấy đúng "Trị kinh nghiệm 1" của mẫu, ví dụ Cá sấu2 cấp 92 cho 1.830, Phi Thiên3 cấp 99 cho 1.700.
- Quái khác từ 70 (trùm, quái map cũ, quái phó bản dựng từ mẫu khác cấp) theo đường thẳng `XpJx2.MobAt(cấp) = −410,63 + 19,64 × cấp`, là đường bình phương nhỏ nhất trên 101 mẫu quái thường cấp 60 tới 99 của game (cấp 70 khoảng 964, cấp 80 khoảng 1.160, cấp 90 khoảng 1.357, cấp 99 khoảng 1.533). **[Đ]** Trên 99 server không có quái nên kéo dài đường thẳng (cấp 125 khoảng 2.044).
- Nhân như cũ: `MobDef.Xp` (trùm JX2 14, một số quái 1,6), tinh anh × 4 (mẫu server Tinh anh Hồi Phong trại 5.600 cũng gấp 4 lần Binh sĩ Hồi Phong trại 1.400), giảm khi người chơi cao hơn quái quá ngưỡng (xem đoạn chênh cấp ngay dưới), `St.XpP`, `XclK`.
- **Chênh cấp** (`XpJx2.GapK`, chủ dự án chốt 28/12/2026). Người chơi cao hơn quái quá ngưỡng thì mỗi cấp vượt mất 11%, không dưới 8%; quái cao hơn người chơi không được cộng thêm. Quái dưới 70 giữ ngưỡng 5 cấp như luật cũ của game. Quái từ 70 dùng ngưỡng 10 cấp, vì kinh nghiệm quái server ở dải này gần như phẳng (cấp 80 khoảng 1.160, cấp 90 khoảng 1.357) nên giảm sớm như dưới 70 là phạt quá tay. **[Đ]** Công thức của engine chưa đọc được: `gblvar_cfg.ini` chỉ có hệ số cấp cho né tránh và chính xác, bảng ký hiệu của `SO2GameSvrD` không có hàm chia kinh nghiệm khi hạ quái (hàm gần nhất là `KSpecialAttribute::EarnExpIncreasePercent`), web Việt và Trung không có trang nào ghi luật này. Ví dụ quái cấp 80: người chơi cấp 90 nhận đủ, cấp 92 nhận 78%, cấp 95 nhận 45%, từ cấp 99 nhận 8%.
- `World.MobXp` không đổi vì nó còn làm dáng đường cong lên cấp ở cấp 60 tới 69 và trên 99 (`XpOld`).

**Các hệ khác quy theo kinh nghiệm một quái cùng cấp** dùng `World.MobXpAt` (dưới 70 như `MobXp`, từ 70 theo đường thẳng): truy nã (`Game.Quest.cs`, số quái × kinh nghiệm một quái × 1,15) và Tàng Kiếm (rương, ải, bảy ải ở `Game.Dungeon.cs`, số của chúng vốn là bội của một quái cùng cấp). Hai hệ này đổi cùng tỉ lệ với quái để bội số giữ nghĩa. Tàng Kiếm hiện chỉ có mức 30 tới 60 (`TangKiem.TIERS`) nên số chưa đổi; dùng chung hàm để khi có mức từ 70 thì tự theo.

So với công thức cũ, kinh nghiệm một quái thường từ 70 tăng khoảng 4 tới 23% (cấp 70 tăng 23%, cấp 90 tăng 17%, cấp 99 tăng 14%), nên luyện quái ở cấp cao vẫn rất chậm, giống server.

Số quái thường cùng cấp phải hạ để lên một cấp (không tinh anh, không hệ số thêm):

| Cấp | Cần (cũ) | Một quái (cũ) | Số quái (cũ) | Cần (mới) | Một quái (mới) | Số quái (mới) | Mới / cũ |
|---|---|---|---|---|---|---|---|
| 70 | 2.161.238 | 785 | 2.752 | 12.710.867 | 964 (bãi cấp 70 theo mẫu: 1.165) | 13.187 (10.911) | 5 |
| 80 | 3.365.076 | 962 | 3.498 | 196.094.689 | 1.160 (bãi cấp 80 theo mẫu: 1.000) | 169.013 (196.095) | 48 |
| 90 | 5.136.355 | 1.155 | 4.447 | 857.601.585 | 1.357 (bãi cấp 90 theo mẫu: 1.400) | 632.174 (612.573) | 142 |
| 99 | 7.411.549 | 1.343 | 5.519 | 2.000.000.000 | 1.533 (bãi cấp 99 theo mẫu: 1.700) | 1.304.365 (1.176.471) | 236 |

Số trong ngoặc là trung vị theo các bãi đúng cấp đó trên map JX2 của game.

## 8. Chưa chốt

- Luyện quái từ cấp 70 rất chậm cả ở server (mục 7); lên cấp ở dải này dựa vào nhiệm vụ, hoạt động và vật phẩm. Nếu chủ dự án muốn luyện quái vẫn có ý nghĩa thì phải nhân thêm ngoài số server, cần sim và phiên chính đồng ý.
- Hệ số chênh cấp của engine khi hạ quái chưa đọc được (mã `SO2GameSvrD` phải bung và dò, có thể lần ngược từ nơi gọi `KSpecialAttribute::EarnExpIncreasePercent`); game dùng luật riêng, quái từ 70 ngưỡng 10 cấp (mục 7). Đọc được công thức server thì thay `XpJx2.GapK`.
- Cấp 100 tới 125 (mục 2) là quyết định của game; nếu thấy quá dài (khoảng 178 tỷ kinh nghiệm để từ 100 lên 125) thì có thể cho dốc thoải hơn, ví dụ tăng đều vài phần trăm mỗi cấp từ 2 tỷ.
- Chưa chạy sim theo yêu cầu chủ dự án 28/12; các mốc giờ auto ở `nhip-do.md` cho cấp trên 70 không còn đúng.
