# Thú cưỡi (坐骑) theo JX2 server

Chủ dự án giao ngày 25/12/2026: phát triển đầy đủ Thú cưỡi, nghiên cứu nguồn, tự viết tài liệu thiết kế, so với hệ thống đang có, chỉnh chỉ số và điểm tiềm năng cho phù hợp, bám sát nguyên tác JX2 server, tìm tài nguyên hình và động tác trong source offline, lên kế hoạch rồi code, không hỏi lại. Chỗ phải quyết thì agent chọn theo thông tin sát server nhất và đánh dấu **[Đ]** để chủ dự án xem lại. Tài liệu đi cùng tài liệu Thời trang ([thoi-trang.md](thoi-trang.md)), vì Tủ áo, Chuồng ngựa và mị lực là phần chung của hai mảng.

Ký hiệu nguồn: **[S]** đọc thẳng từ bảng, script hay mã máy chủ JX2 offline (`~/personal/jx2offline_tuan/extract/server/`, client ở `extract/client-pak/`), **[W]** trang web 52pk, 17173, VNG (số web lệch nhau giữa các năm, server là chuẩn), **[Đ]** suy ra hoặc tự quyết. Bản nghiên cứu đầy đủ, có đường dẫn từng số, ở `~/personal/lackiem-scratch-backup/thoitrang-thucuoi/thu-cuoi/thu-cuoi-jx2.md` cùng bảng ghép `horses.tsv` (441 dòng) và các công cụ đọc bảng. Đợt 2 (bản đầy đủ: hình riêng cho thú đặc biệt, các luật engine còn thiếu) ở mục 12, nghiên cứu ở `~/personal/lackiem-scratch-backup/thoitrang-thucuoi/thu-cuoi-2/`.

## 1. Thú cưỡi trong JX2

- Thú cưỡi là một món trang bị genre 0, detail 105, mặc ở ô trang bị số 10 **[S]** (`settings/item/horse.txt`). Có món trong ô thì bấm "Lên ngựa" (chuỗi client `LOC_RIDE_HORSE`); món không tự lên khi mặc.
- Không có kinh nghiệm hay cấp nuôi kiểu thú cưng **[S]**. Mỗi con có một **bậc ngựa** cố định 1 tới 10 (cột "Cấp", cột 24), độ bền (cột 7, 50 tới 25.000; Linh Thú gọi là độ mệt mỏi), hạn dùng theo món nếu script phát ngựa đặt hạn (`SetItemExpireTime`). Không cường hóa (bảng `enhance/*` không có detail 105) **[S]**.
- Bảng server có hai bản **[S]**: bản pak `pak_settings_s/9e653f86.txt` (414 dòng, mà `catalog/rules/items/horse.json` và bản game trước đây đọc) và bản rời `settings/item/horse.txt` (441 dòng, trùng md5 với bản client mới nhất `client-pak/shiina/9e653f86.txt`). Bản rời đặt **cấp yêu cầu 10 cho mọi thú cưỡi**, giá 0, nặng 0; bản pak còn số cũ (Dương Môn 10/30/60/75, Bạch Mã 60, Vạn Lý Yên Vân Tráo 80, Linh Thú trưởng thành 110, ngựa thường cấp 1). Chốt: **dùng bản rời** (bản VN đang chạy khớp client mới nhất).
- Phân loại 441 dòng **[S]**: 81 ngựa kiểu hiển thị `马xx`, 12 thuyền rồng (đua thuyền, môn phái yêu cầu 20, cộng Thuyền Rồng Trên Cạn), một kiệu hoa, 8 trang phục rước đuốc, còn lại 339 thú cưỡi đặc biệt: Kỳ Lân, Cổ Dương Thú, Mao Ngưu, Hổ, Báo, Chiến Tượng, Thỏ, Xe Tuần Lộc, Niên Thú, Lân Sư, Lạc Đà, Hồ Ly ba tới chín đuôi, Hoa sen, Chiến xa Tần, Diều, Dê, Long Mã, Gấu, Thần Lộc, Tiên Hạc, Toan Nghê, Sói, Lừa, Xe tuyết, Mèo, 40 phi kiếm "Ngự Kiếm", và các bản "(Đẹp)", "(Hoa Lệ)" (30100–30275).
- Game lấy **420 món**: 82 ngựa (81 kiểu `马xx` và Hiệp Dực 21, món thiếu kiểu hiển thị nên mượn kiểu `马22` của Hiệp Dực 50) và 338 thú đặc biệt. Bỏ thuyền rồng, kiệu, trang phục rước đuốc **[Đ: đồ sự kiện, cần hệ đua thuyền, rước dâu, rước đuốc mà game không có]**.

## 2. Chỉ số của thú cưỡi

### 2.1 Thuộc tính gốc

Mỗi con có 0 tới 3 dòng gốc ở `settings/item/item_inhesion_attr.txt` (bản rời, 11.992 dòng), định nghĩa ở `item_attribute.txt` **[S]**. Trị cấp L bằng a + (L − 1) × b, trên đồ chia 10 (đã kiểm: dòng 486 cấp 2 ghi "Tăng sinh lực 4000 điểm" = (10000 + 30000)/10).

| Mã | Hiệu ứng | a;b | Trị trên ngựa |
|---|---|---|---|
| 101 | `state_move_speed_percent_add` | 100;100 | L2 20%, L3 30%, L4 40%, L6 60% |
| 403 | `state_move_speed_percent_add` | 800;100 | L3 100%, L5 120%, L7 140% |
| 404 | `state_move_speed_percent_add` | 100;50 | L6 35% |
| 577 | `state_accuracy_point_increase` | 100;150 | L7 chính xác +100 |
| 486 | `state_life_max_point_add` | 10000;30000 | L1 sinh lực +1.000 |
| 306 | `state_accuracy_point_increase` | 1500;100 | L1 chính xác +150 (dòng script gắn cho Lưu Vân Kỳ Lân) |

Tốc chạy theo nhóm (đầy đủ từng con ở `horses.tsv`) **[S]**: Xích, Hoàng, Hắc, Bạch Ký và Chiến mã cao cấp Dương Môn +20%; Tướng quân chiến mã, Bạch Mã, Lưu Vân Kỳ Lân, Ngựa vằn, bốn ngựa quý bản Dương Môn +30%; Chiến Mã Nguyên Soái cao cấp (51, 52) +35% cùng chính xác +100 và sinh lực +1.000; Tông mã, Nguyên soái chiến mã +40%; Xích Thố, Trảo Hoàng Phi Điện, Hốt Lôi Bác, Bộ Cảnh, Thích Tuyết Ô Truy +60%; Phiêu Vũ, Bôn Tiêu, Siêu Quang, Đằng Vụ, Vạn Lý Yên Vân Tráo, Thiên Lý Truy Phong +100%; Bạch Nghĩa, Hiệp Dực bản Ngự Các, ngựa bậc 7, bậc 9 thường, gần hết thú đặc biệt, Kỳ Lân +120%; mọi bản "(Đẹp)" +140%. Mười sáu con không có dòng gốc (Chiến mã sơ cấp Dương Môn, Tuyệt Địa, Việt Ảnh, Du Huy, Hiệp Dực 21, Phù Dực, Bạch Nghĩa 40, Tuần Lộc, Thần Lộc 10119 và 10121, 276–281): chúng chỉ có tốc chạy khi script phát ngựa gắn thêm dòng.

Script phát ngựa gắn tối đa ba dòng ma pháp: `AddItem(g, d, p, n, khóa, cấp1, mã1, cấp2, mã2, cấp3, mã3)`, −1 là không đặt **[S]**. Ví dụ Mã Bài gắn `3,403` (+100%) cho Phù Dực và Vạn Lý Yên Vân Tráo. Dòng 101 không có tỉ lệ gieo (cột tỉ lệ 1–7 trống), nên ngựa chỉ có dòng gốc cộng dòng script đặt, không gieo dòng ngẫu nhiên **[Đ]**.

### 2.2 Tốc chạy khi cưỡi

Hàm tính lại tốc chạy của engine (`0x60a824` trong SO2GameSvrD) **[S]**: với người chơi, `chạy = Run × (100 + %tốc + x − %chậm) / 100`, tối thiểu 1, trong đó `Run = 14` (`settings/player/player_setting.ini [Main]`). Mục `[Horse]` của cùng tệp (`NormalSpeed=22`) không được engine đọc: bảng chuỗi của SO2GameSvrD có mọi khóa khác của tệp nhưng không có `NormalSpeed` **[S]**. Vậy cưỡi ngựa không có tốc gốc riêng, tốc của ngựa là một phần trăm cộng chung với phần trăm tốc chạy khác. Engine không có trần cố định cho phần trăm này.

Game đổi theo đúng cách đó: tốc chạy của nhân vật là `4,3 × (1 + phần trăm tốc)` ô mỗi giây (`Chars.CalcStats`), phần trăm từ đồ, chiêu, Thần thông kẹp ở `Attrs.CAPS.Speed` = 60%. Khi cưỡi, **phần trăm của ngựa cộng vào sau trần** **[Đ: engine không có trần; trần 60% của game giữ cho phần từ đồ, chiêu để không phá nhịp đã đo]**. Bỏ bảng tốc theo bậc cũ `MountRules.SpeedOf` (0,3 tới 0,55 nhân thêm), vì nó sai cả số lẫn cách cộng. Ví dụ đi bộ 4,3 ô/s; Xích Ký 5,16; Phiêu Vũ 8,6; Kỳ Lân 9,46; bản Đẹp 10,32. Giảm tốc (làm chậm) vẫn nhân vào sau cùng như cũ.

### 2.3 Dòng khác của ngựa và thang tiềm năng

Dòng gốc khác tốc chạy (chính xác, sinh lực) và dòng script gắn thêm chỉ có tác dụng **khi đang cưỡi** **[Đ]**. Lý do: nếu dòng của ô ngựa tác dụng cả khi đi bộ thì dòng tốc chạy cũng vậy và việc cưỡi vô nghĩa; mã máy chủ chưa truy tới hàm gắn thuộc tính ô 10 (đã dò bảng `abrade_rate.ini` và hàm đổi trạng thái cưỡi `0x5bade0`, chưa ra chỗ gắn dòng). Nếu sau này đọc được engine cho thấy khác thì theo engine và sửa đoạn này.

Các dòng đi qua `Jx2Attrs.MAGIC` vào `Chars.CalcStats` như dòng đồ, với trị đúng bảng server chia 10 (`Jx2Attrs.RAW_DIV`, cùng cách của trang bị theo bộ): sinh lực +1.000 vào `hp`, chính xác +100 vào `accR`. So với thang của game: nhân vật cấp 60 có khoảng 6.000 tới 9.000 sinh lực (`Jx2Combat.LifeOf`, cùng thang JX2), chính xác gốc khoảng `ACC_LV × cấp + ACC_PT × tổng năm tiềm năng`, nên +1.000 sinh lực và +100 chính xác là cỡ một món đồ cùng tầm, không cần hệ số riêng. **Không con nào cộng điểm tiềm năng ở dòng gốc** **[S]**; dòng script ngẫu nhiên của Lưu Vân Kỳ Lân có "Tất cả thuộc tính" (329) nhưng chỉ ở script sự kiện, game không phát. Kết luận: giữ nguyên thang tiềm năng và trần của game, không thêm hằng số mới; ngựa chỉ đổi tốc chạy và vài dòng điểm khi cưỡi.

### 2.4 Kỹ năng gắn với ngựa (Dương Gia)

- **Ngự Mã Thuật** (723, bị động, cấp 1–8, `horse_limit 2`) **[S]**: `state_horse_armor_add` 5, 7, 9, 11, 13, 15, 17, 20 điểm cộng `state_horse_armor_add_lvl_enhance` 80 tới 500 (chia 100) nhân bậc ngựa, và chính xác +5%. Mô tả: "Cần phải cưỡi ngựa mới tăng phòng ngự". Web 52pk 2008 ghi "20 + 8 × cấp ngựa" cho bản cũ **[W]**, khớp hình dạng. Game: khi cưỡi, cộng vào hộ giáp ngoại, nội công (`Stats.PArmor`, `MArmor`, cùng loại `state_physical_armor_add` của tâm pháp nền 50, 80) [Đ: engine gọi là "horse armor"], và cả chính xác 5% chỉ khi cưỡi (chiêu `horse_limit 2`) [Đ].
- **Dương Gia Thương Tâm Pháp** (720) và **Cung Tâm Pháp** (733): `state_mounting_speed_add` 100, 130, 160, 200, 230, 260, 300, 330, 360, 400 ở cấp 1–10 **[S]** (timeline server `jx2-skill-timeline/route-17.json`, `route-18.json`). Dòng "Tăng tốc độ lên ngựa" của 733 đang ghi nhưng tắt (`LineOn` false); vòng D4 bật lên.
- Kinh mạch dòng 201 (100–200, "Tốc độ cộng thêm khi cưỡi ngựa") và dòng Kim Xà 13252 cũng cộng tốc lên ngựa **[S]**; game chưa có kinh mạch và Kim Xà của game chưa có nhóm dòng 981/992/1003, nên chờ.
- Engine còn `AttackRateAddWhenOnHorse`, `AttackRateAddByHorseLevelEnhance`, `HorseMoveSpeedEnhance` nhưng không script nào trong bản này dùng **[S]**.

## 3. Luật cưỡi

### 3.1 Lên, xuống ngựa

- Hàm đổi trạng thái cưỡi `0x5bade0` **[S]**: thời gian `9000 / (100 + state_mounting_speed_add)` khung ở 18 khung/giây, tối thiểu 1 khung; tức **5 giây** khi không có cộng thêm, 2,5 giây với Tâm Pháp cấp 1, 1 giây ở cấp 10. Nhánh không có ngựa đích (xuống ngựa) mất 1 khung. Game: **lên ngựa mất 9000/(100 + v) khung, xuống ngựa tức thì** [Đ: chiều nào mất 5 giây suy từ tên "Tốc độ lên ngựa"]. Có thanh tiến độ "Thú cưỡi" (`LOC_G_PROGRESS_DESC_6`).
- Trong lúc lên ngựa: di chuyển, ra chiêu, khinh công, bị khống chế (choáng, định thân, ngủ, loạn) thì hủy; bị đánh thường và thọ thương không hủy [Đ]. Lệnh "Lên ngựa" lần nữa trong lúc đang lên thì hủy.
- Kiểm trước khi lên **[S số, Đ nghĩa]** (engine so phần trăm với 10% và 20%): thể lực dưới 10% thể lực tối đa thì không lên, không xuống được ("Bạn đã quá mệt, không thể lên xuống ngựa!"); độ bền ngựa bằng 0 thì không lên ("Ngựa bạn quá mệt rồi, cần phải nghỉ ngơi mới có thể đi tiếp!"). Đang tọa thiền thì không lên ("Không thể lên ngựa khi đang tọa thiền!").
- Không có động tác lên, xuống ngựa riêng trong 1.684 động tác người chơi **[S]**, nên trong 5 giây nhân vật đứng yên, thanh tiến độ chạy.

### 3.2 Chiêu khi cưỡi

- Chiêu `Horse = 1` (233 chiêu) không thi triển được khi đang cưỡi: "Đang cưỡi ngựa không thể thi triển" (`LOC_G_Skills_42`) **[S]**. Chiêu `Horse = 2` (21 chiêu Dương Gia) chỉ thi triển trên ngựa: "Cần phải tấn công trên ngựa" (`Skills_43`), và đòi **chiến mã Dương Môn** (món có môn phái yêu cầu 6): "Bạn cần phải cưỡi chiến mã đặc thù để sử dụng võ công này!" (`SkillList_3`; đo ở `jx2-skill-timeline`: ngựa thường bị từ chối). Phần lớn chiêu (`Horse = 0`) và đòn thường đánh được trên lưng ngựa.
- Máy chủ **từ chối kèm thông báo**, không tự lên, xuống ngựa. Game bỏ `HorseFor` (tự lên, xuống ngựa trong lệnh ra đòn); `CanCast` trả `"horse"` (cần lên ngựa, hoặc cần chiến mã Dương Môn) hay `"foot"` (cần xuống ngựa), nhật ký in đúng chuỗi của engine.
- Không khinh công khi cưỡi: "Đang cưỡi ngựa, không thể sử dụng khinh công!" (`RIDE_1`) **[S]**; trước đây game tự xuống ngựa rồi nhảy, nay từ chối (`CanLeap` trả `"horse"`).
- Không tọa thiền khi cưỡi: "Đang cưỡi ngựa, không thể tọa thiền. Xin hãy xuống ngựa trước!" (`RIDE_2`) **[S]**.
- Không thu thập trên ngựa (`NPC_GATHER_3`) **[S]**; game chưa có kỹ năng sống thu thập. Thu cây (Trồng cây) không phải thu thập của JX2 nên vẫn thu được trên ngựa [Đ].
- **Thú cưỡi chạy script `yujian.lua`** (195 món: phi kiếm, hổ, báo, Long Mã, Hồ Ly…; danh sách `g_tInfo` của script) **[S]**: `OnEquip` gọi `LimitSkill(20)` (khóa khinh công, chiêu 20 là khinh công trong `skills.txt`) và mô tả nhiều món ghi "(Dạng thú cưỡi đặc biệt, khi cưỡi không thể dùng kỹ năng)"; xoyo 2010: "所有职业在使用御剑时，均无法使用技能" **[W]**. Game (`MountDef.NoSkill`, 161 món): khi cưỡi các món này thì không ra chiêu, không đánh thường, không khinh công. Chỉ áp cho đúng các món script này gắn; thú đặc biệt khác (Kỳ Lân, Chiến Tượng…) theo luật ngựa thường. Bảy ngựa Dương Môn cũng có trong danh sách script (121–126 Dương Sa… Nhiếp Vân, 143 Chiếu Dạ Ngọc Sư Tử) nhưng là chiến mã của phái đánh trên lưng ngựa, nên game không khóa chiêu trên các con đó [Đ]; mô tả chỉ 38 món ghi rõ không dùng được kỹ năng.
- **Điều kiện mặc theo script** **[S]**: `silingmount.lua` (Linh Thú trưởng thành, gồm 4 Kỳ Lân bán ở Ngự Các) đòi nhân vật đã chuyển sinh ("Nhân vật đã chuyển sinh mới có thể sử dụng"); game coi trùng sinh là chuyển sinh [Đ], nên cần `c.Rebirth ≥ 1`. `zhanxiang.lua` (Chiến Tượng) đòi quân hàm Nguyên Soái và 250.000 công trạng (game có `Chars.RankOf`, `c.Merit`).
- **Rớt ngựa**: chỉ có ở hiệu ứng đánh ngã (击倒) **[W]** (52pk 2013: "战定回避击倒概率", "打下马"). Dữ liệu chiêu JX2 đã nhập của game không có hiệu ứng đánh ngã (chỉ có dòng kháng `state_knockdown_immune` quy về kháng khống chế), nên **không rớt ngựa** [Đ]; khi game thêm đánh ngã thì nó hạ người khỏi ngựa.
- Map cấm cưỡi: engine chỉ có lệnh script `ForbidRiding`, dùng ở Tỉ võ đại hội cho người không phải Dương Môn **[S]**; game chưa có Tỉ võ đại hội nên không cấm theo map.

### 3.3 Mòn, hạn dùng

- Mòn: `settings/item/abrade_rate.ini` **[S]** `[Defend] Horse=160` (mòn khi bị đánh), `[Move] Horse=200` (mòn khi di chuyển), `[Attack] Horse=0`; engine đọc mười một ô (Weapon, Head, Body, Cloth, Foot, Ring1, Ring2, Horse, GreatBook, Outfoot, Book) vào ba bảng ở `+0x538` (đã dò bộ nạp `0x7776bf`), chưa tìm ra hàm dùng bảng. Game đọc trọng số là phần trăm nghìn [Đ]: khi cưỡi mỗi đòn trúng người mất 1 độ bền ngựa với xác suất 0,16%, mỗi giây di chuyển 0,2% (`MountRules.WEAR_HIT`, `WEAR_MOVE`), RNG riêng `horseRng`. Chiến mã sơ cấp 50 độ bền chạy liên tục khoảng 7 giờ, ngựa 2.500 độ bền gần như không mòn. Bản đầu quy theo thang mòn đồ (trọng số 100 = 0,6% mỗi lần) làm ngựa 50 độ bền kiệt sau khoảng 70 phút; Dương Gia cấp 13 chưa đủ 10 Bạc cho ngựa ăn nên mất chiêu kỵ chiến, auto kẹt ở bãi, nên đổi; bản VN đã tắt NPC cho ngựa ăn, ngựa không thể mòn nhanh.
- Độ bền về 0 thì tự xuống ngựa, không lên được tới khi hồi. Hồi bằng **cho ngựa ăn**: script `汴京马贩.lua` (Feed, `GetFeedHorsePrice`, `FeedHorse`) **[S]**, bản VN đã tắt NPC này ("Bọn Mã tặc hoành hành..."). Game chuyển việc cho ngựa ăn sang **Thợ rèn**, cùng lượt "Sửa đồ" [Đ], giá theo cột 28 của bảng (1.000 tới 200.000 đồng JX2, ×10,24 sang Đồng như `Jx2Shops`) nhân phần độ bền đã mất [Đ: cột 28 suy là giá cho ăn].
- Hạn dùng theo `c.Epoch` (giờ thật, chạy theo nhịp sim) **[S]**: ngựa Ngự Các không có `TimeLimit` nên vĩnh viễn; ngựa chuyển sinh, Mã Bài 30 ngày. Hết hạn thì mất con đó (đang cưỡi thì xuống), nhật ký báo.
- Ngựa không thành món trong túi như server (game không có ô túi cho ngựa): giữ mô hình danh sách `Char.Mounts`, thêm bảng `Char.MountInfo` theo id (hạn, độ bền, dòng script gắn thêm) [Đ]. Không giao dịch, không bày bán ngựa đã có (như server: "坐骑使用过程中不可对其进行交易、摆摊、丢弃" **[W]**).

## 4. Nguồn nhận

| Nguồn | Server | Game |
|---|---|---|
| Ngự Các mục 7 Bách Thú (`settings/item/ib.txt`) | Kim, Thủy, Ngọc, Hỏa Kỳ Lân 400 xu; Bạch Mã, Phiêu Vũ, Bạch Nghĩa 49, Hiệp Dực 50 200 xu; Bôn Tiêu, Siêu Quang, Đằng Vụ 150 xu; không có `TimeLimit` nên vĩnh viễn **[S]** | Đã có 7 con theo giá xu × 2 linh thạch; thêm 4 Kỳ Lân 800 linh thạch (Ngự Các khóa theo `LSK_RATE`). Kỳ Lân cần đã trùng sinh mới cưỡi được |
| Nhập hệ phái Dương Môn | Dương Tông Bảo (Thương Kỵ, route 17), Mục Quế Anh (Cung Kỵ, route 18) gọi `AddItem(0,105,10,1)` lúc nhập (`天波杨府/npc/杨宗保.lua:295`, `穆桂英.lua:313`) **[S]** | Chiến mã sơ cấp (ma10) phát lúc bái sư Dương Gia (mọi nhánh), lên ngựa luôn. Bỏ bảng tặng theo cấp `LADDER` (10/22/23/24 ở cấp 10/30/60/75), vì server không có. Save cũ giữ ngựa đã nhận |
| Dương Bài Phong, cửa hàng 51 (Thiên Ba Dương Phủ) | Chiến mã sơ cấp 10 lượng, Chiến mã cao cấp 10 vàng, Tướng quân chiến mã 500 vàng (`goods.txt` 1085, 1370, 1373) **[S]** | Game chưa có map Thiên Ba Dương Phủ; quầy "Chiến mã Dương Môn" bày ở Sứ giả môn phái [Đ], giá theo `Jx2Shops` (× 10,24 sang Đồng: 10.240 Đồng, 1.024.000 Đồng, 51.200.000 Đồng), chỉ đệ tử Dương Gia mua được |
| Nguyên soái chiến mã (24), Lưu Vân Kỳ Lân (38), Nguyên Soái cao cấp (51, 52) | Không script nào phát 24; 38 qua sự kiện; 51, 52 qua gói nạp **[S][W]** | Không có nguồn |
| Mã Bài (`script/item/mapai.lua`) | Chọn 1 trong 6: Đằng Vụ, Siêu Quang, Bôn Tiêu, Phiêu Vũ, Phù Dực (`3,403`), Vạn Lý Yên Vân Tráo (`3,403`); hạn bằng hạn Mã Bài hoặc 30 ngày **[S]**; Mã Bài chỉ đến từ sự kiện, quà nạp | Chờ: game chưa có sự kiện phát Mã Bài. API cấp ngựa có hạn kèm dòng thêm đã có (`Game.GainMountTimed(id, 30 ngày, ["403:3"])`), khi có nguồn chỉ cần món Mã Bài gọi nó |
| Thái Hư Huyễn Cảnh (`太虚幻境/award.lua` 411–460) | 1 Bát Quái bài – Chấn đổi ngựa cấp 70 (40% Xích Thố, 40% Trảo Hoàng Phi Điện, 20% Hốt Lôi Bác), tối đa 5 lần mỗi ngày **[S]** | Chờ: game chưa có phó bản Thái Hư và Bát Quái bài |
| Chuyển sinh (`ksgvn/define/define_reborn.lua`) | Lần 1–3 Niên thú (33), 4–5 Bạch Hổ (30009), 6 Hắc Hổ (30011), 7 Thiếu Dương Thất Tinh Kiếm (10107), 8 Văn Sử Thất Quân Kiếm (10108), 9 Long Mã (30056), 10 Cửu Vĩ Tuyết Hồ (163); mỗi con 30 ngày **[S]** | Trùng sinh của game ứng với chuyển sinh [Đ]: mỗi lần trùng sinh nhận con theo bảng, hạn 30 ngày |
| Linh Thú (`online_activites/silingmount/`) | Ấp trứng ra 16 Linh Thú 30 ngày; nguồn trứng đã bị chú thích tắt **[S]** | Không làm |
| Kim Văn Hổ Phù, sự kiện VNG, thẻ vàng, xếp hạng mị lực | Nhiều nguồn có hạn 7–90 ngày **[S]**, bản VN còn mở cái nào không rõ | Không làm |

## 5. Chuồng ngựa và mị lực

- `settings/item/collect/horse.txt` **[S]** (343 dòng): nhóm, G;D;P, giá bán, mục, vị trí, động tác, **Charm** (mị lực 15 tới 2.500). `collect/horse_upgrade.txt`: 153 cặp ngựa thường → bản Đẹp, mỗi lần 1.000 mảnh. Luật client (`raw/script/e6aa9c0a.txt`): cất vào thì món biến mất, lấy ra không giới hạn lần, mỗi lần lấy có hạn 30 ngày và bị khóa; mị lực thú cưỡi là một phần điểm quyến rũ.
- Phần này do agent Thời trang làm chung với Tủ áo ([thoi-trang.md](thoi-trang.md)). Mảng Thú cưỡi chỉ cấp dữ liệu (`MountDef.Charm`, `MountDef.Group`) và API công khai đọc được: `Game.MountList`, `Game.MountExpire(id)`, `Game.MountDur(id)`, `Game.MountDurMax(id)`, `Mounts.Get(id)`, `Game.GainMountTimed(id, giây)` để Chuồng ngựa phát lại con đã cất.
- Giao diện thú cưỡi trong Tủ áo (chủ dự án chốt 29/12/2026, `docs/thiet-ke/giao-dien/thoi-trang.md`): mục Thú cưỡi có thẻ "Trà mã hộ thị" (mọi thú cưỡi theo nhóm của `collect/horse.txt`, mua theo đường bán sẵn có: Ngự Các, Tiệm quyến rũ, Tiệm Phong Hoa; không có đường nào thì "[Không bán]") và "Lễ thượng vãn lai" (thú cưỡi đang có, nút Dùng đặt vào ô thú cưỡi; thú cưỡi đổi được ở hai tiệm) **[Đ]**. Khung tròn hiện riêng con thú, không người cưỡi, như ảnh mẫu (`Portrait3D.TryMountAlone`).

## 6. So với game trước vòng này

| Phần | Game trước | Server | Sửa |
|---|---|---|---|
| Danh sách | 81 ngựa từ bản pak | 441 món | 420 món (D1) |
| Cấp yêu cầu | Bản pak | Bản rời: 10 mọi con | Theo bản rời (D1) |
| Tốc chạy | `SpeedOf` theo bậc 0,3–0,55, nhân sau trần | Dòng gốc từng con, cộng vào phần trăm tốc chạy | Theo dòng gốc, cộng sau trần (D2) |
| Dòng khác | Không | Chính xác, sinh lực trên vài con | Có, khi cưỡi (D2) |
| Lên ngựa | Tức thì | 5 giây, giảm theo tốc lên ngựa; xuống tức thì | D3 |
| Luật chiêu | `HorseFor` tự lên, xuống ngựa | Từ chối kèm thông báo; Horse 2 đòi chiến mã Dương Môn | D3 |
| Khinh công, tọa thiền | Khinh công tự xuống ngựa | Từ chối khi cưỡi | D3 |
| Thú đặc biệt | Không | Ngự kiếm không ra chiêu, không khinh công | D1, D3 |
| Dương Gia | `LADDER` tặng 4 con theo cấp | Ngựa 10 khi nhập; 22, 23 mua ở Dương Bài Phong | D4 |
| Ngự Mã Thuật, Tâm Pháp | 723 chỉ chính xác 5%; 720, 733 thiếu tốc lên ngựa | Phòng ngự theo bậc ngựa khi cưỡi; tốc lên ngựa 100–400 | D4 |
| Ngự Các | 7 ngựa | 11 (thêm 4 Kỳ Lân) | D5 |
| Hạn dùng, độ bền | Không | Có | D6 |
| Mị lực | Không | Có | D1 (dữ liệu), Thời trang |
| Hình | 38 kiểu `马xx`, 5 icon | 221 kiểu thú đặc biệt, 101 icon | D7 |
| Chữ | "Mua ngựa ở Thương nhân trong thành" | Thương nhân đã thôi bán | D7 |

## 7. Tài nguyên

- **Model ngựa** **[S]**: bảng hiển thị `settings/npcres/<dáng>主角坐骑.txt` (4 dáng, 227 kiểu) `show_type → mesh, mtl` trong `\image\player\`; ngựa `马xx` dùng chung khung Biped ngựa (`RD_HORSE_001.mesh`). Game đã nhập bằng `Editor/Jx2/Jx2HorseImport.cs` → `Assets/Game/Art/Jx2/horse/` (không lên git): 11 lưới, 23 texture, 38 kiểu hiển thị, 64 clip ngựa, đi chung gói `jx2-dong-tac`.
- **Thú đặc biệt** **[S]**: bảng `特殊坐骑动作路径表.txt` (client `client-pak/shiina/0f0d83de.txt`, 226 kiểu) cho `AniPath` (thư mục động tác riêng: `\qilin`, `\hu1`, `\hu`, `\yujian`, `\tuzi`, `\shizi`, `\xiang`, `\maoniu`, `\lu`, `\jiuweihu`, `\dujiaoshou`, `\mao`, `\wolf`, `\xianhe`, `\luotuo`, `\NianShou`…), `HideNpc`, `HideWeapon` (1 ở gần hết thú đặc biệt), `Height` (50 hoặc 100: nâng người cưỡi), `DoubleRide`. Khung xương mỗi thư mục khác khung ngựa chuẩn, nên bộ nhập hiện tại bỏ qua. D1 đưa `AniPath`, `Height`, `HideWeapon` vào `MountDef`; chưa nhập được con nào thì vẽ bằng ngựa gần nhất (`MountDef.Draw`, chọn theo bậc) và ẩn vũ khí theo `HideWeapon` [Đ], ghi chờ ở mục 10.
- **Động tác người cưỡi** **[S]**: `骑马<vũ khí><hành động>` theo dáng (46 tên; chỉ thương, cung có đánh, đỡ, bị đánh, ngã trên ngựa). Game đã phát theo vũ khí (`HeroMotion.Ride`, `JX2_ANI_HORSE`).
- **Icon** **[S]**: `\image\item\horse\*a0.spr` (120×120) và `a1.spr` (36×36), 101 tệp a0 có tên trong `jx2-assets/catalog/rules/tables/names.tsv`. Game đổi khóa icon sang mã băm tên tệp (`h<8 số hex>`) để hết trùng khóa (`xxxxxxxa0` của bốn màu Thiên Lý Truy Phong), bung bằng `jx2-assets/tools/map/spr.py` vào `Art/Icons/Resources/Icons/Mounts/`.

## 8. Ảnh hưởng save và sim

- Save: không tăng `SAVE_V` (đang 25, do phiên khác giữ). `Char.MountInfo` là trường mới, null khi không có gì; `SaveFile.FixMounts` sửa dị dạng mỗi lần nạp và bỏ dòng của id lạ. Ngựa thiếu dòng trong `MountInfo` coi là vĩnh viễn, đầy độ bền. Id ngựa cũ (81 con) giữ nguyên `ma<particular>`. Ngựa Dương Gia đã nhận theo `LADDER` cũ (22, 23, 24) giữ lại [Đ].
- Sim: năm phái của sim (`JOINABLE`) không có ngựa, nên mốc không đổi; sim tất định nên phải ra cùng byte trước và sau. Dương Gia chịu luật mới nặng nhất (5 giây lên ngựa, ngựa thường không đánh được chiêu Horse 2), đo bằng `dotnet run -c Release --project Tools/Sim -- 7 duonggia`.

## 9. Lộ trình

| Vòng | Nội dung |
|---|---|
| D1 | `gen_horses.py` đọc bản rời (`horse.txt`, `item_inhesion_attr.txt`, `item_attribute.txt`, `collect/horse.txt`, `0f0d83de.txt`, `yujian.lua`); `MountDef` thêm `SpeedP`, `Lines`, `Dur`, `Feed`, `Charm`, `Group`, `War` (chiến mã Dương Môn), `Special`, `NoSkill`, `Need` (điều kiện mặc), `AniPath`, `Height`, `HideWeapon`, `Draw`; 420 món; icon theo mã băm |
| D2 | Tốc chạy theo dòng gốc cộng sau trần; dòng khác vào `CalcStats` khi cưỡi; bỏ `SpeedOf` |
| D3 | Lên ngựa 9000/(100 + v) khung có hủy; luật chiêu Horse 1, 2 từ chối kèm thông báo, chiến mã Dương Môn; khinh công, tọa thiền; ngự kiếm; thể lực; bot |
| D4 | Dương Gia: bỏ `LADDER`, ngựa 10 lúc bái sư, quầy chiến mã Dương Môn; Ngự Mã Thuật; tốc lên ngựa của 720, 733 |
| D5 | Ngự Các thêm 4 Kỳ Lân; ngựa trùng sinh; Mã Bài (lệnh, chờ nguồn); điều kiện chuyển sinh, Nguyên Soái |
| D6 | `MountInfo`: hạn dùng, độ bền, mòn, cho ngựa ăn ở Thợ rèn |
| D7 | Icon 101 tranh, thanh tiến độ lên ngựa, phím tắt, chữ ở bảng Nhân vật, vẽ thú đặc biệt bằng ngựa gần nhất, ẩn vũ khí |

## 10. Chưa chốt, chờ

- Hình thật của thú đặc biệt: làm ở đợt 2 (mục 12).
- Nguồn Mã Bài, Thái Hư Huyễn Cảnh (Bát Quái bài – Chấn), kinh mạch, dòng Kim Xà 13252, Linh Thú, cưỡi đôi, nâng bản Đẹp, roi ngựa: chờ, lý do ở mục 12.6.
- Đánh ngã làm rớt ngựa: chờ game có hiệu ứng đánh ngã.
- Công thức mòn của engine đã đọc ở đợt 2 (mục 12.4); ý nghĩa cột 28 đã khớp với hàm phí cho ngựa ăn.
- Dòng ngựa có tác dụng cả khi đi bộ hay không (mục 2.3): đợt 2 đọc được engine gỡ thuộc tính ngựa khi tự xuống ngựa (mục 12.4), củng cố cách hiểu "chỉ khi cưỡi".

## 11. Khi code

### Vòng D1–D7 (25/12/2026)

- **D1 dữ liệu**: `Tools/Jx2Gen/gen_horses.py` đọc bản rời server (`horse.txt`, `item_inhesion_attr.txt`, `item_attribute.txt`, `collect/horse.txt`, `script/item/yujian.lua`) và bảng thú đặc biệt client `shiina/0f0d83de.txt`, sinh `Core/Data/Mounts.cs`: 420 `MountDef` với `SpeedP`, `Base` (dòng gốc "mã:cấp"), `Dur`, `Feed` (cột 28 × 10,24), `Charm`, `Group`, `Special`, `NoSkill`, `Need`, `AniPath`, `HideWeapon`, `Height`, `Draw`; bảng `Mounts.ROWS` cho dòng item_attribute dùng trên ngựa. Bung 183 icon a0.spr vào `Art/Icons/Resources/Icons/Mounts/h<mã băm>.png` (đi qua Git LFS), khóa theo mã băm đường dẫn nên hết trùng khóa; 7 món không có icon dùng tranh dự phòng.
- **D2 chỉ số**: `Chars.CalcStats` cộng dòng gốc khác tốc chạy của con đang cưỡi (`Mounts.LiveBase`, qua `Jx2Attrs.MagicKey`, trị chia `RAW_DIV`) và dòng script gắn thêm (`Char.MountInfo`); tốc chạy ngựa cộng vào phần trăm tốc chạy sau trần `CAPS.Speed`. `Game.SpeedOf` thôi nhân tốc ngựa; `MountRules.SpeedOf` theo bậc bỏ. Lên, xuống ngựa gọi `Refresh`.
- **D3 luật**: `Game.MountUp` bắt đầu lượt lên ngựa `MountTime()` giây (`MountLeft`, `MountTotal`), `MountTick` hủy khi di chuyển, ra chiêu, khinh công, bị khống chế, tọa thiền, đổi map; `MountUpWhy`, `DismountWhy` (thể lực dưới 10%, ngựa mệt, đang tọa thiền); `RideNow` cho bái sư Dương Gia và thử võ công. `CanCast` trả `horse`, `warhorse`, `foot`, `ride` theo `HorseRule`, chữ ở `Game.HorseMsg`; lệnh đánh đổi sang đòn thường (`ride` thì bỏ lệnh). `HorseFor` bỏ. `CanLeap` trả `horse` khi cưỡi, `MeditateWhy` chặn khi cưỡi. Auto (`Bot.Ride`): đứng chờ thanh tiến độ, Dương Gia giữ trên ngựa, phái khác lên ngựa khi đường dài và xuống khi đánh nếu bộ chiêu có chiêu Horse 1 hay đang cưỡi ngự kiếm.
- **D4 Dương Gia**: `Mounts.LadderOf` chỉ còn Chiến mã sơ cấp; quầy `Shops.DUONG_MA` (tiền "money") ở Sứ giả môn phái, nút trong hộp thoại NPC cho đệ tử Dương Gia; Ngự Mã Thuật (`MountRules.HorseArmor`) cộng hộ giáp ngoại, nội khi cưỡi, phần chính xác 5% chỉ khi cưỡi; tốc lên ngựa của 720, 733 (`MountRules.MOUNT_SPEED_LV`), dòng "Tăng tốc độ lên ngựa" của 733 bật.
- **D5 nguồn**: Ngự Các thêm 4 Kỳ Lân 400 xu (800 linh thạch); trùng sinh nhận ngựa chuyển sinh 30 ngày (`MountRules.RebirthHorse`); `Mounts.UseWhy` xét điều kiện script (Kỳ Lân cần đã trùng sinh, Chiến Tượng cần Nguyên Soái và 250.000 công trạng). Mã Bài, Thái Hư chờ (mục 10).
- **D6 hạn, độ bền**: `Game.MountWear.cs`: `Char.MountInfo` (`MountTag`: `Exp`, `Dur`, `Lines`), `GainMountTimed`, hết hạn thì mất, mòn khi cưỡi (mục 3.3), hết độ bền tự xuống ngựa, cho ngựa ăn ở Thợ rèn (`FeedMount`, `FeedAll` chạy cùng `RepairAll`), auto về Thợ rèn khi ngựa dưới `RepairAt`. `SaveFile.FixMounts` sửa `mountInfo` dị dạng; không tăng `SAVE_V`.
- **D7 giao diện**: thanh "Thú cưỡi" ở thanh vận chiêu (`HudCast`), phím H lên, xuống ngựa (`App.RideKey`), nút "Thôi lên ngựa" và lý do từ chối ở bảng Nhân vật, thẻ ngựa ghi tốc chạy, dòng khi cưỡi, độ bền, hạn dùng, luật ngự kiếm, chiến mã; quầy trả bằng tiền in Vàng, Bạc, Đồng; ẩn vũ khí khi cưỡi thú đặc biệt có `HideWeapon`; ngựa vẽ bằng `MountDef.Draw`, bộ nhập ngựa nhập theo `Draw`.
- **Sim** (64 giờ, so với HEAD trước vòng này cùng `Jx2Data`): chín phái không có ngựa ra giống từng byte; Dương Gia chậm hơn vì mất Chiến mã cao cấp tặng ở cấp 30 và Chiến mã sơ cấp không cộng tốc chạy theo server (số ở commit).

## 12. Đợt 2: bản đầy đủ (26/12/2026)

Chủ dự án giao lúc 23:30 ngày 25/12/2026: phát triển bản đầy đủ của Thú cưỡi, thu thập càng nhiều mẫu càng tốt từ model trong source offline, bám sát JX2 server, không hỏi tới khoảng 06:30 ngày 26/12; điểm phải quyết thì chọn sát server và ghi **[Đ]**. Không build web, không deploy trong đợt này. Nghiên cứu ở `~/personal/lackiem-scratch-backup/thoitrang-thucuoi/thu-cuoi-2/`: `nghien-cuu.md` (bản đầy đủ có đường dẫn từng số), `tai-nguyen.tsv` (441 món: kiểu hiển thị, AniPath, lưới, khung xương, mtl, texture, số động tác thú và người cưỡi theo bốn dáng, ước cỡ), `kieu.tsv` (82 kiểu theo thư mục động tác), `scan.json` (xương từng lưới, từng động tác) và `tools/` (`k3d.py` đọc mesh, ani, mtl bằng Python; `scan_mounts.py` sinh hai bảng; `ani_census.py`, `ani_pose.py`, `bundle_plan.py` chia gói, `abrade_map.py`).

### 12.1 Bảng client và cách engine dựng thú cưỡi

- Bảng hiển thị thú cưỡi theo dáng `\settings\npcres\<dáng>主角坐骑.txt` (标准男 `8f4c8471`, 魁梧男 `a6333dd2`, 性感女 `caec90f1`, 娇小女 `db9b054f`) giống hệt nhau trừ 4 trang phục rước đuốc, nên thú cưỡi không theo dáng **[S]**. Bảng thú đặc biệt `\settings\npcres\特殊坐骑动作路径表.txt` là `0f0d83de` **[S]**.
- Client có ba nhánh bảng **[S]**: `shiina` (gói riêng của bản offline, cùng md5 `horse.txt` với server; 227 dòng, cột cuối `HasSlot`), `update_c` (gói VN, 220 dòng, cột cuối `DoubleRide`), `settings` (199 dòng). shiina thiếu 11 kiểu mà `horse.txt` vẫn dùng (牦牛, 牦牛2, 牦牛3, 虎1, 虎2, 虎3, 舞狮, 青莲花, 白莲花, 红莲花, 紫莲花), update_c thiếu 18 kiểu mới (龙马1–6, 九尾狐NEW…). Đợt 1 chỉ đọc shiina nên 34 thú (Mao Ngưu, Bạch, Hoàng, Hắc Hổ kể cả ngựa chuyển sinh 30009, 30011, Lân Sư, Hoa sen và các bản Bảo Bảo, Đẹp) mất `AniPath`, `HideWeapon`.
- **[Đ]** Ghép theo thứ tự shiina → update_c → settings; dòng shiina để trống `HideWeapon` hoặc `Height` thì lấy của update_c (40 kiểu khác nhau ở hai cột này, shiina trống là mất dữ liệu khi đổi tên, không phải chủ ý). Bộ nhập ngựa của Unity đọc bảng hiển thị cùng thứ tự.
- Đường dẫn động tác **[S]**: ngựa chuẩn `\image\player\RD_HORSE\<tên>.ani`, người cưỡi `\image\player\<dáng>\<tên>.ani`; thú đặc biệt `\image\player<AniPath>\<tên>.ani`, người cưỡi `\image\player\<dáng><AniPath>\<tên>.ani` (dáng `MA_STD` là `nam_std` của game, `FM_SEX` là `nu_sex`).
- **[Đ]** `Height` (0, 40, 50, 100) là độ nâng thanh tên, máu, không phải độ nâng người cưỡi: tệp người cưỡi đã mang độ cao chỗ ngồi (hông `Bip01 Pelvis` ở khung đầu cao 158,6 trên ngựa chuẩn, 178,6 trên Kỳ Lân, 338,7 trên Chiến Tượng, 185,0 trên phi kiếm). Game đặt thanh tên theo xương đầu người cưỡi khi có, không thì theo `Height`.
- Tệp động tác của nhóm cũ (`qilin`, `hu`, `hu1`, `lu`, `xiang`, `tuzi`, `NianShou`…) gộp cả xương thú lẫn 46 xương `Bip01` của người; nhóm mới tách riêng. Không tệp người cưỡi nào trùng tên xương thú (1.045 tệp đã soát), nên nướng lọc theo cây xương của lưới là đủ. Một số lưới thú cũng đặt tên `Bip01 …` (hạc, xe, Niên thú, Tuần Lộc) nên không được gộp thú và người vào một cây xương **[S]**.
- Mtl có ba kiểu ghi texture **[S]**: `*MAP_DIFFUSE` (222 thú), `*MAP_OPACITY` chứa texture màu (121 thú), ô tên lớp để trống (71 thú; đường dẫn vẫn ở +20). Bộ đọc đợt 1 chỉ tìm `*MAP_DIFFUSE` nên 15 kiểu ngựa không có texture và **26 ngựa vẽ trắng** (Hiệp Dực 21/50, Bạch Nghĩa 40/49, Nguyên Soái cao cấp 51/52, Hổ Vằn 103, Vua Thú Vằn Trắng 104, bốn Thiên Lý Truy Phong 107–110, Thanh Sương, Kim Huy, Lưu Quang 111–119 và năm bản Đẹp). Hai texture nén UCL NRV2B (`xianhe3.tga`, `xianhe4.tga`).

### 12.2 Tài nguyên theo nhóm (420 thú game giữ)

| Nhóm | Số thú | Mô tả | Cách làm |
|---|---|---|---|
| A0 ngựa `马xx` | 75 | khung Biped ngựa 43 xương, động tác `RD_HORSE` (68 tên) | đã nhập ở đợt 1; sửa bộ đọc mtl cho 26 ngựa vẽ trắng |
| A1 khung ngựa, không AniPath | 15 | Ngựa vằn 斑马, Bạch Hiểu, Thanh Hiểu, Phất Hiểu, Phá Hiểu 白晓/清晓/拂晓/破晓 (mỗi kiểu 2), Nữ Chân, Liêu Quốc, Tây Hạ chiến mã (mỗi kiểu 2) | đường ống ngựa: bộ nhập nhận kiểu không bắt đầu bằng 马 khi lưới có khung ngựa; `Draw = Model` |
| A2 `马20` (`zuoji-zs01`) | 7 | khung ngựa thêm `Bone_HL`, `Bone_HR`: Phù Dực, Độc Giác Thú, Chiếu Dạ Ngọc Sư Tử… | cho phép xương thừa (treo vào cha, giữ tư thế gốc) |
| B khung riêng, người cưỡi dùng động tác ngựa | 12 | Niên thú, Lân Sư (`NianShou`), Tuần Lộc (`Shengdanlu`, khung ngựa), Kim Ngưu (`niu`) | lưới cùng 28 động tác thú; người cưỡi dùng clip chuẩn đã có |
| C khung riêng, thú và người theo AniPath | 305 | 67 thư mục: phi kiếm (52), hổ báo (30), Kỳ Lân (16), Mao Ngưu, thỏ, nghê (12 mỗi kiểu), mèo (26), trâu Tân Sửu (14), Long Mã kỳ thú (12), hổ VIP, Hồ Ly, hạc, sen, lừa, alpaca, gấu, xe, diều… | bộ nhập mới theo AniPath |
| D thiếu hẳn | 6 | Long Mã 1–6 (`ma276`–`ma281`) | không có lưới, mtl, texture, ani, icon trong source (đã dò `\image\player\`, `\image\player\longma0n\`, `\image\npc\`) |

Số động tác theo kiểu (rút từ `kieu.tsv`): nhóm cũ có 25–29 động tác thú (đứng, đi, chạy, đánh theo vũ khí, chết…), nhóm mới chỉ 3–6 động tác tay không (`骑马空手站立`, `骑马空手行走`, `骑马空手奔跑`, `骑马被击`, `骑马死亡`). Bảng `b531ab8c` (基础动作 → 马下/马上) không có 击倒, 击退, 闪避 trên lưng thú khi tay không **[S]**. Cỡ ước sau nhập **[Đ]**: khoảng 60 MiB nếu lấy đủ tên động tác, khoảng 50 MiB nếu mỗi kiểu chỉ 5 động tác tay không; lưới và texture khoảng 29 MiB; clip người cưỡi theo AniPath của hai dáng khoảng 22 MiB.

### 12.3 Các điểm chốt đợt 2

- **[Đ]** Ghép bảng client shiina → update_c → settings; `HideWeapon`, `Height` lấy update_c khi shiina trống (mục 12.1).
- **[Đ]** `Height` là độ nâng thanh tên, không phải độ nâng người cưỡi.
- **[Đ]** Long Mã 1–6 không có tài nguyên: giữ vẽ bằng ngựa gần nhất theo bậc, icon dự phòng. Hiệp Dực 21 (cột icon trống) mượn icon của Hiệp Dực 50 (`zhuanshenghorse2a0.spr`).
- **[Đ]** Giữ số mòn ngựa của game (0,2% mỗi giây di chuyển, 0,16% mỗi đòn trúng; engine gắt hơn 1,6–4 lần, mục 12.4) cho tới khi có lại người cho ngựa ăn rẻ, nhưng thêm luật engine: **độ bền ≤ 10% độ bền tối đa thì tự xuống ngựa và dòng ngựa thôi tác dụng**, không lên lại được tới khi cho ăn quá 10%.
- **[Đ]** Chưa có hiệu ứng đánh ngã thì không rớt ngựa; khi có thì thương, cung Dương Gia ở lại trên ngựa (`骑马枪击倒`, `骑马弓击倒`), phái khác bị hạ ngựa.
- **[Đ]** Chiến Tượng Nguyên Soái (30033) theo bản VN (NPC Dạ Thảo, `online/viet_event/200908/yecao/npc_yecao.lua:940–975`): hạn 90 ngày, giá 200.000 tích lũy chiến trường cộng 2.400 xu (quy đổi linh thạch như Ngự Các), điều kiện cưỡi giữ như server (quân hàm Nguyên Soái, 250.000 công trạng); bày ở quầy đổi chiến trường đang có (Quân nhu quan). Không cần Hòa Thị Bích (bản Trung).
- **[Đ]** Chuồng ngựa và mị lực: chỉ ngựa vĩnh viễn đã có mới tính mị lực, như client (ngựa có hạn không cộng). Sửa sau khi phần Uẩn Linh xong tệp `ThoiTrang.cs`.
- **[S]** Yếu quyết 322 "Ngự-Dương Gia Ngự Mã Thuật" (Âm Thế thấp, chiêu 723, `state_mounting_speed_add` 200, nhân theo dòng hỗ trợ của mật tịch) có tác dụng trong `Game.MountSpeedAdd`; đợt 1 chỉ cộng tâm pháp 720, 733 nên yếu quyết này chưa có tác dụng.
- Gói tài nguyên web **[Đ]**: thú đặc biệt ra các gói riêng `jx2-thu-cuoi-<n>` mỗi gói ≤ 20 MiB (trần Cloudflare 25 MiB), tải gói của kiểu thú lúc lần đầu cưỡi; bắt đầu với 5 động tác tay không mỗi kiểu, nhóm cũ lấy thêm động tác theo vũ khí khi còn chỗ.

### 12.4 Luật engine đọc thêm

- Hàm mòn `0x768666(list, kiểu)` của SO2GameSvrD **[S]** (kiểu 0 đánh, 1 bị đánh, 2 đổi region): món chi tiết 105 chỉ mòn khi đang cưỡi; `r = tỉ lệ(kiểu, ô)`, `random() % r == 0` thì trừ 1 độ bền, tức xác suất 1/r mỗi lần (ngựa 1/160 mỗi đòn trúng, 1/200 mỗi lần qua region 512 × 512 điểm ảnh). Quy ra game: Phiêu Vũ khoảng 0,64% độ bền mỗi giây, ngựa không tăng tốc khoảng 0,32%; game đang lấy 0,2% mỗi giây và 0,16% mỗi đòn (giữ, mục 12.3).
- Sau mỗi lần xét ngựa, nếu `độ bền × 100 / tối đa ≤ 10` thì gửi lệnh 0x10 cho người cưỡi; đoạn kiểm mỗi khung `0x5be4a2–0x5be528` cùng ngưỡng 10% tắt trạng thái cưỡi rồi gỡ thuộc tính ngựa **[S số, Đ nghĩa]**. Game: `MountRules.TIRED_DUR` = 0,1.
- Phí cho ngựa ăn `GetFeedHorsePrice` (0xe41e06): `P − P × độ bền / tối đa` với `P` là trường giá của món, khớp cột 28 và cách game đang tính **[S]**.

### 12.5 Lộ trình M0–M8

| Vòng | Nội dung | Unity |
|---|---|---|
| M0 | Tài liệu này | không |
| M1 | `gen_horses.py` ghép bảng; `Draw = Model` cho 22 thú khung ngựa (A1, A2); trường `Kind` (thư mục động tác), `HideNpc`, `DoubleRide`; icon Hiệp Dực 21; yếu quyết 322 vào `MountSpeedAdd` | không |
| M2 | Bộ đọc: `Jx2.MtlTextures` nhận `*MAP_OPACITY` và ô tên trống; `ImportTex` gọi `Jx2.Unpack`; `Jx2HorseImport.Table` đọc shiina, update_c, settings, nhận kiểu khung ngựa không mang chữ 马; cho phép xương thừa | không |
| M3 | Nhập lại ngựa: 26 ngựa có texture, 马20 có hình, 15 ngựa A1 có hình riêng | có |
| M4 | `Jx2MountImport` (mỗi kiểu một cây xương từ lưới như `Jx2NpcImport`, clip thú lọc theo xương), `Jx2MountSet`, `BuildWeb.PackJx2Mounts` (gói ≤ 20 MiB), tải gói theo Kind lúc cần, `HorseRig` dựng theo Kind | không |
| M5 | Nhập gói 0 (phi kiếm, hổ báo, Kỳ Lân…), đo cỡ thật, DevShot | có |
| M6 | Clip người cưỡi theo AniPath cho hai dáng (bắt đầu 5 động tác tay không), ẩn vũ khí theo bảng ghép, thanh tên theo xương đầu | có |
| M7 | Các gói còn lại | có |
| M8 | Luật: tự xuống ngựa ở 10% độ bền (sim 64 giờ trước, sau); Chiến Tượng; mị lực Chuồng ngựa | không |

### 12.6 Để sau

- **Mã Bài** (2/1/371, `script/item/mapai.lua`): nguồn trong server chỉ là sự kiện VN đã qua (`online_activites/2010_04`, `online/viet_event/200911`), không bảng rơi nào có món này **[S]**. API `GainMountTimed` đã sẵn.
- **Thái Hư Huyễn Cảnh, Bát Quái bài – Chấn** (2/1/474): đổi 1 bài lấy Xích Thố, Trảo Hoàng Phi Điện, Hốt Lôi Bác khóa, không hạn, tối đa 5 lần mỗi ngày (`太虚幻境/award.lua:411–460`) **[S]**; chờ có phó bản Thái Hư 8 ải.
- **Nâng bản Đẹp** bằng 1.000 mảnh (`collect/horse_upgrade.txt`, 153 cặp): SO2GameSvrD không có thao tác nâng, không script server nào đọc bảng, không script nào phát món 30100–30275 **[S]**. Đã làm ngày 27/12/2026 theo chủ dự án chốt (`docs/thiet-ke/mon-pho-ban.md` mục 2.2): 152 cặp 120% lên 140% (`Mounts.UPGRADE`, `Game.MountUpgrade`), chỉ con vĩnh viễn ở ô thú cưỡi.

- **Cưỡi đôi** (`INTERACTIVE_SHARE_RIDE`, cột `DoubleRide`): cần người thứ hai; ứng viên là đồng đội bot hoặc phu thê.
- **Kinh mạch** (huyệt Thần Quyết, dòng 201 tốc lên ngựa 100–200), **Kim Xà 13252** (dòng ẩn của Giày Kim Xà 3 sao), **roi ngựa** (không có món nào trong server lẫn client).

### 12.7 Khi code đợt 2 (26/12/2026)

- **M1 dữ liệu** (494ea9c): `gen_horses.py` ghép `0f0d83de`, `db9b054f` theo shiina → update_c → settings (đọc `jx2-assets/raw`); 34 thú có lại AniPath, ẩn vũ khí. `MountDef.Kind` (khóa bộ thú cưỡi đặc biệt, chỉ thú có lưới trong source: 317 thú, 74 kiểu), `HideNpc`, `DoubleRide`. 15 thú khung ngựa không AniPath (dò bằng tên xương so với `RD_HORSE_001`) có `Draw = Model`. Hiệp Dực 21 mượn icon Hiệp Dực 50 (414/420 có icon). Yếu quyết 322 cộng vào `MountSpeedAdd` (`Game.JueMountSpeed`).
- **M2 bộ đọc** (4d1a2df): `Jx2.MtlTextures` đọc ba kiểu (DIFFUSE như cũ; không có thì mọi lớp cùng kiểu lớp `*MAP_` đầu; ô tên trống; chuỗi .tga đầu): 222/238 kiểu của bảng hiển thị có texture (thiếu `mao03.tga` của Mèo 10 và 15 kiểu không có mtl trong source). `Jx2HorseImport.Table` ba nhánh, nhận kiểu không mang chữ 马, cho xương thừa (từ 90% xương thuộc cây ngựa), texture bung UCL.
- **M3 Unity** (06:07): bộ ngựa 47 kiểu hiển thị (trước 38), 18 lưới (trước 11), 64 clip; 26 ngựa vẽ trắng có texture, 马20 và 15 thú khung ngựa có hình riêng.
- **M4 code** (5e7c23d): `Editor/Jx2/Jx2MountImport.cs`, `Runtime/World/Jx2MountSet.cs`, `Jx2Mounts.cs` (gói `jx2-thu-cuoi-<kiểu>`, mỗi kiểu một gói tải lúc cần), `HorseRig.Create(body, Jx2MountSet.Model)`, `Hero3D.SyncHorse(MountDef)` (đang tải hay không có bộ thì vẽ theo `Draw`), `Humanoid3D.AddRoles` (clip người cưỡi theo kiểu thú, vai `jx:<kiểu>/<tên>`), `HeroMotion.RideDir`, `Hero3D.RIDE_HEAD` = 0,3 + `Rider.Lift` (độ chênh hông người cưỡi so với ngựa chuẩn chia chiều cao người) thay cho cột Height, `BuildWeb.PackJx2Mounts` (gói > 20 MiB thì dừng; `PackJx2MountsOnly` đo cỡ).
- **M5 Unity lượt 0** (06:08): 16 kiểu, 86 kiểu hiển thị, lỗi 0: phi kiếm 31, hổ báo 6, Kỳ Lân 4, Mao Ngưu 3, thỏ 6, nghê 6, sen 4, hạc 4, lừa 4, alpaca 4, gấu 4, Niên thú và Lân Sư 2, xe tuần lộc 3, Hồ Ly 5. Người cưỡi nâng (nam_std): Kỳ Lân 0,11, phi kiếm 0,14, Mao Ngưu 0,22, sen 0,38, xe tuần lộc −0,16. Nhóm B (Niên thú, Lân Sư) không có động tác người cưỡi riêng, người dùng động tác cưỡi ngựa chuẩn đúng như client.
- **M8 luật** (296c5f2): ngựa mệt theo engine (`MountRules.Tired`: độ bền × 100 / tối đa ≤ 10 theo phép chia số nguyên, tức dưới 11%) thì tự xuống, dòng ngựa thôi tác dụng, không lên lại được; Chiến Tượng ở NPC báo danh chiến trường (`Game.ChienTuongWhy`, `BuyChienTuong`); mị lực chỉ ngựa vĩnh viễn; DevShot `-lk-mount id,id` cùng `-lk-hud`. Sim 64 giờ Dương Gia (phái duy nhất có ngựa trong sim) trước và sau vòng này giống từng byte trừ cột thời gian chạy: cấp 20 lúc 4,50 giờ, 30 lúc 18,41, 40 lúc 44,58, chết 1, kẹt 0, hỏng 0, cưỡi 95,4% thời gian; auto cho ngựa ăn khi dưới 20% nên chưa chạm ngưỡng 10%.
- **M6 soi hình** (1da041d): DevShot `-lk-mount` hai dáng ở góc máy game (Dương Gia thử võ công, 1600×900): ngựa vẽ trắng cũ có texture, 马20, thú khung ngựa đúng hình; 36 thú đặc biệt mẫu của ba lượt nhập đúng hình lúc đứng, lúc chạy, người cưỡi nam_std, nu_sex ngồi đúng chỗ (phi kiếm đứng trên kiếm, Chiến Tượng ngồi trên lưng voi, sen ngồi giữa đài). Sửa theo ảnh: vũ khí cầm tay vẫn hiện trên thú HideWeapon (`Humanoid3D.HideArms`), Diều Bay ẩn người (`Humanoid3D.HideBody`), Hồ Ly có mảng đen vì mtl trộn lớp OPACITY và DIFFUSE theo vật liệu (`Jx2.MtlMaterials` đọc cấu trúc LTAM, mỗi vật liệu lấy DIFFUSE rồi ô tên trống rồi OPACITY).
- **M7 Unity** (06:51–06:57): lượt 1 (24 kiểu, 37 kiểu hiển thị), lượt 2 (34 kiểu, 34 kiểu hiển thị), nhập lại lượt 0 với texture theo vật liệu; đủ **74/74 kiểu, 157 kiểu hiển thị, lỗi 0**. Thú có hình riêng **414/420** (97 thú khung ngựa, 317 thú đặc biệt); chỉ Long Mã 1–6 vẽ bằng ngựa gần nhất. Gói web (`BuildWeb.PackJx2MountsOnly`): 74 gói `jx2-thu-cuoi-<kiểu>`, tổng 58,60 MiB, lớn nhất 3,45 MiB (hạc), phi kiếm 2,91, nghê 2,16, Bổn Thái 1,87; gói `jx2-dong-tac` (động tác người cùng bộ ngựa mới) 21,03 MiB (trước 20,00), dưới trần 25 MiB.
- **Động tác đòn trên thú đặc biệt** **[S]**: không thư mục động tác thú cưỡi đặc biệt nào có động tác đánh (攻击, 暴击) hay chiêu Dương Gia (dò 59 tên của bảng 有坐骑行为关联表 trên 82 thư mục, `scan.json`); chỉ thư mục người cưỡi ngựa chuẩn có. Nên khi ra đòn trên thú đặc biệt người cưỡi giữ dáng đứng của kiểu thú, không mượn động tác ngựa chuẩn (độ cao chỗ ngồi khác) [Đ].
- **Còn lại**: cưỡi đôi, Mã Bài, Thái Hư, nâng bản Đẹp, kinh mạch, Kim Xà 13252 (mục 12.6).
