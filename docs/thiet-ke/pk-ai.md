# Bộ não PK chung của người chơi ảo

Chủ dự án giao ngày 26/12/2026: "tôi muốn bot pk 'Thông minh' hơn, bao gồm tất cả các hoạt động như lôi đài, đồ sát, chiến trường". Mọi người chơi ảo đang PK dùng chung một bộ não. Phần riêng của từng hoạt động chỉ là lớp chọn mục tiêu và luật trận. Ba giai đoạn:

1. **Lôi đài** (xong giai đoạn 1, tài liệu lôi đài ở `loi-dai-ai.md` mục 10).
2. **Đồ sát, PK tự do của bot giang hồ** (`Game.GiangHo.DoSat.cs`): xong vòng B, mục 4.
3. **Chiến trường** (`Game.ChienTruong.cs`, bot hai phe): chưa làm.

Chỗ đánh dấu **[Đ]** là agent code tự quyết, chờ chủ dự án xem lại.

## 1. Cấu trúc

| Phần | Tệp | Việc |
|---|---|---|
| Trạng thái từng người | `Core/Sim/PkMind.cs` | Mỗi người chơi ảo đang PK có một `PkMind` (theo `Actor.Id`, `Game.PkOf(a)`): nhân vật đầy đủ, cấp chiêu, RNG riêng, đồ nghề ngoài chiêu, khúc đàn đang tấu, chuỗi combo đang theo; thân (`PkBody`: khinh công, thể lực, bình, đếm lượt ra đòn), tay nghề (`ArenaSkill`), quan sát đối thủ và các quyết định đang theo |
| Bộ não chung | `Core/Sim/Game.Pk.Brain.cs` | `PkAlways` (việc không tốn lượt: hồi chiêu, máu, bình, khinh công đang bay, quan sát đối thủ) và `PkFight` (né, thoát, ra khỏi vùng, kế đánh theo nhánh, chấm điểm chiêu chung `PkPick`, giữ tầm, khinh công áp sát). Đối thủ là Actor bất kỳ: người chơi, đồng đội, người chơi ảo khác (bộ chiêu `PkKitOf`, chiêu đang niệm `PkCastOf`, tầm `PkReachOf`) |
| Nhân vật | `Core/Sim/Chars.Build.cs`, `Core/Data/FighterBuild.cs` | `Chars.BuildFighter`: tiềm năng, chiêu, đồ bộ, Kim Xà, Văn Sức như người chơi thật cùng cấp, hạng; chỉ số bằng `CalcStats` |
| Đồ nghề ngoài chiêu | `Core/Sim/Game.Pk.Kit.cs` | Dòng kích hoạt của đồ (`PkProcs`), yếu quyết (`PkJue`), tụ khí Võ Tông (`PkQiPick`), cổ trùng (`PkSummon`), bẫy |
| Cơ chế của người chơi | `Core/Sim/Game.Pk.Song.cs` | Khúc đàn ngồi tấu, trận bật tắt, tàng hình hai bước |
| Kế đánh theo nhánh | `Core/Data/PkPlan.cs`, `Core/Sim/Game.Pk.Plan.cs` | Chuỗi combo chuẩn của từng nhánh và điều kiện; `PkPlanPick` trả chiêu của bước kế, không có thì phần chấm điểm chung của hoạt động lo |
| Lớp hoạt động: lôi đài | `Core/Sim/Game.Duel.Brain.cs` | Dựng bộ não lúc vào trận (thân là `DuelState`, tay nghề theo hạng, RNG quyết định `duelRng`), đếm ngược, đối thủ luôn là người chơi, câu nói |
| Lớp hoạt động: đồ sát | `Core/Sim/Game.GiangHo.DoSat.cs`, `Core/Data/DoSat.cs` | Chọn lúc gây sự, gọi đồng bọn, rút, chạy, báo thù (mục 4) |

Thứ tự mỗi nhịp của `PkFight`: đang tấu khúc thì chỉ xét có nên Đoạn Thủy đổi khúc; đang tàng hình vô địch thì giữ chỗ; còn lại là né, thoát, ra khỏi vùng, rồi `PkPlanPick` trước, `PkPick` sau. Tách bộ não khỏi lôi đài (vòng B) giữ đúng luật, số và thứ tự gieo ngẫu nhiên: ArenaRun 330 trận và 33 tệp diễn biến trước và sau khi tách giống nhau từng byte.

## 2. Cơ chế người chơi có, người chơi ảo cũng có

Chỉ đúng số liệu chiêu của người chơi, RNG riêng của từng `PkMind` nên không lệch chuỗi ngẫu nhiên chiến đấu.

- **Khúc đàn ngồi tấu** (`SkillDef.Sit`, Nga Mi Tục Gia), như `Game.Song.cs` của người chơi: ngồi yên `Ticks × Every` giây, vùng bám người (`Zone.Chase`) đánh đối thủ mỗi nhịp; hiệu ứng có xác suất gieo từng nhịp; trừ nội lực theo nhịp; choáng hay hết nội lực thì dừng; trúng đòn có `Skills.SONG_BREAK` xác suất gãy khúc. Chủ động dừng thì chỉ có Đoạn Thủy Tâm Pháp. Khi phát khúc có `FxEvent` mang id chiêu để vẽ hình JX2.
- **Trận bật tắt** (`SkillDef.Toggle`: La Hán Trận, Bắc Đẩu Thất Tinh Trận, Phật Quang Phổ Chiếu): tăng sức giữ mãi, trừ `Drain` nội lực mỗi giây. **[Đ]** Nội lực dưới 30% thì trận tự tắt ngay, không tốn lượt ra đòn.
- **Tàng hình hai bước** (`SkillDef.Stealth`, Tàn Ảnh Quyết): lần đầu tàng hình, vô địch `StealthInv` giây, không tốn nội lực; lần sau là đòn đánh (Tàn Ảnh Thích). **[S]** Hồi chiêu 25 giây tính từ lần tàng hình, cho cả người chơi và người chơi ảo (chủ dự án chốt 26/12/2026): chiêu 156 của JX2 có `skill_cast_interval` 450 khung, còn đòn 330 Tàn Ảnh Thích không có giãn cách. Bước hai lúc đang tàng hình không xét, không đặt lại hồi chiêu (`StealthSecond` trong `Game.Combat.cs`, `PkCdOk` trong `Game.Pk.Song.cs`). Ra đòn chiêu khác thì hiện ra, hồi chiêu vẫn chạy từ lần tàng hình. Trước ngày này lần đầu không vào hồi chiêu, nên người chơi tàng hình lại ngay được (vô địch 10 giây mỗi 12 giây).
- **Tụ khí, cổ trùng, bẫy, dòng kích hoạt, yếu quyết**: như vòng 3 (`loi-dai-ai.md` mục 9), nay nằm trong `PkMind` của từng người.
- **Phạm vi yếu quyết** (`state_missle_damage_range_add`, chủ dự án chốt 26/12/2026 "sửa tầm yếu quyết theo JX2"): "tăng 13 ô" là 13 ô của engine. **[S]** Một ô engine là một đơn vị tọa độ thế giới, 32 điểm bản đồ (script server `NpcCommand(x*32, y*32)`, `SetPos(x/32, y/32)`, ghi ở `~/personal/jx2-skill-timeline/README.md` mục 2). **[Đ]** Phạm vi đạn là cạnh vùng vuông quanh đạn như engine Kingsoft đếm ô, nên bán kính thêm `v × 32 / 2` điểm, quy ra ô của game (60 điểm) là `v × Game.RANGE_JX` (0,267 ô mỗi ô engine). Khúc đàn có yếu quyết 13 ô ở dòng hỗ trợ 100 thành 4 + 3,47 = 7,47 ô; dòng hỗ trợ 50 là trunc(13 × 0,5) = 6 ô engine, thêm 1,6 ô. Đối chiếu: cạnh vùng khúc JX2 23 + 13 = 36 ô, 1.152 điểm, gần bằng bề ngang màn 1.280 điểm ảnh (1 điểm ngang ≈ 1 điểm ảnh), khớp lời người chơi "khúc rộng hơn một màn hình". Bản trước chia thêm 2 theo đơn vị 16 điểm của bộ sinh chiêu, chỉ 1,7 ô. Áp cho mọi yếu quyết có hiệu ứng này (Văn Vân, Vô Ảnh, Minh Chú, Tâm Nhãn, Thiếu Âm, Chích Phong Toàn, Bách Điệp, Kiếm Thủ Không Minh…), cho người chơi (`BuildJue`) và người chơi ảo (`PkJue`).
  - **Đã chốt (chủ dự án 26/12/2026): bán kính gốc của chiêu giữ như hiện tại.** Bán kính gốc do bộ sinh chiêu tính (`Tools/Jx2Gen/jx2skill.py`, `DamageRange × 16 / 60 / 2`) bằng một nửa cách đọc ô engine 32 điểm ở trên (khúc đàn gốc chủ dự án đặt 4 ô, JX2 đọc theo ô engine là 6,1 ô), nhưng không nhân đôi; chỉ phần yếu quyết đọc theo ô engine.
- **Tường kiếm**: chưa có, vì không chiêu nào trong dữ liệu dùng `SkillDef.Wall`.

## 3. Kế đánh theo nhánh (`Data/PkPlan.cs`)

Mỗi nhánh có các chuỗi theo thứ tự ưu tiên. Mỗi chuỗi có:

- `Vs`: chỉ dùng khi đối thủ cận chiến hay đánh xa;
- `If`: điều kiện mở;
- `Every`: giây tối thiểu giữa hai lần mở;
- các bước.

Mỗi bước có:

- `Id`: chiêu của bước; `a|b` là lấy chiêu đầu tiên dùng được;
- `If`: điều kiện của bước;
- `Land`: chiêu khống chế phải dính mới đi tiếp, trượt thì bỏ chuỗi;
- `Opt`: chưa dùng được thì bỏ qua bước này;
- `Cut`: khi nào dừng khúc đàn ("land" là khi khống chế dính, một số giây, hay "end");
- `Wait`: giây tối đa chờ chiêu hồi.

Điều kiện viết bằng các mục cách nhau dấu phẩy:

| Mục | Nghĩa |
|---|---|
| `held`, `free` | đối thủ đang dính khống chế, hay không dính |
| `near:X`, `far:X` | khoảng cách tới X ô, hay từ X ô |
| `melee`, `ranged` | đối thủ cận chiến hay đánh xa |
| `low:X` | máu mình dưới phần X |
| `tlow:X`, `thp:X` | máu đối thủ dưới phần X, hay từ phần X |
| `rush` | đối thủ đang lao vào |
| `casting:X` | đối thủ đang niệm chiêu, còn từ X giây |
| `mp:X` | nội lực mình từ phần X |
| `song:X` | đối thủ trong vùng khúc đàn sẵn sàng rộng nhất, cách mép vào trong từ X ô (vùng khúc theo yếu quyết đang khảm) |
| `hidden`, `noinv` | mình đang tàng hình; mình hết vô địch |

Bước có chiêu khúc đàn ngồi tấu chỉ lấy chiêu đó khi đối thủ đang trong vùng của chính khúc ấy (cách mép vào trong `PkPlans.SONG_IN` 0,4 ô), vì yếu quyết làm mỗi khúc rộng một khác.

Trận của nhánh (`Toggle`) bật suốt trận (`ToggleAlways`) hay khi mở chuỗi có `Toggle`. `Keep` là khoảng cách muốn giữ, 0 là để phần chung tự tính theo tầm chiêu. `PkPlans.OFF` tắt kế đánh của từng nhánh để đo so sánh (`LK_PK_OFF` ở `Tools/Sim/ArenaRun.cs`).

Nguồn của từng chuỗi ghi trong trường `Src`. Ghi chép đầy đủ gồm 64 bài người chơi đọc ở vòng này cộng 29 bài vòng trước, dữ liệu server 11 route, nằm ở `~/personal/lackiem-scratch-backup/loi-dai-ai/combo-nhanh.md`; bảng combo từng nhánh ở `loi-dai-ai.md` mục 10.2.

**[Đ] Quy tắc chọn chuỗi theo số đo**: chuỗi chỉ giữ khi đo bằng ArenaRun thấy đấu thủ mạnh lên hay ngang so với chấm điểm chung (mục 10.3 của `loi-dai-ai.md`). Các chuỗi "mài" (ví dụ Bút bắn Thiếu Dương khi Quân Tử đang hồi), hạ cổ tuần tự của Cổ Sư, chuỗi Như Ý rồi Ngọc Nữ của Phật Gia và chuỗi áp sát của Nhậm Hiệp làm đấu thủ yếu đi rõ, nên đã bỏ. Ở những lúc không có cửa sổ combo, phần chấm điểm chung (xoay chiêu có sát thương mỗi giây cao nhất) mạnh hơn lối chơi phòng thủ của người chơi thật.

## 4. Giai đoạn 2: đồ sát (vòng B, 26/12/2026)

### 4.1 Đã làm

- **Bot giang hồ là nhân vật đầy đủ.** Bot đã bái sư hiện thân bằng `Chars.BuildFighter` như đấu thủ lôi đài cùng cấp (`GhFighter` ở `Game.GiangHo.Pc.cs`): tiềm năng theo build của nhánh, chiêu chủ lực luyện trước, đồ bộ sư môn, mật tịch và yếu quyết theo hạng, dòng kích hoạt của đồ; cường hóa của quỹ giang hồ (`GhBot.Plus`) cao hơn thì giữ. Bot Tân Thủ giữ cách dựng cũ (`PcChar`). Bot có `PkMind` từ lúc hiện thân (yếu quyết sửa chỉ số ngay), hai bộ chiêu: bộ đánh quái như cũ và bộ PK đầy đủ (`PkKit`: tụ khí, bẫy, gọi thú, trận, khúc đàn ngồi tấu, tàng hình hai bước).
- **Giao chiến bằng bộ não chung.** Khi giao chiến với người chơi, bot chạy `PkAlways` và `PkFight` như đấu thủ lôi đài: kế đánh theo nhánh, combo khống chế dính rồi dồn, né, ra khỏi vùng, khinh công áp sát hay thoát, bình theo cấp (bậc bình như rơi ở bãi cùng cấp, tối đa `GiangHo.PK_POTS` bình mỗi lần giao chiến). Thân (`PkBody`) mới mỗi lần giao chiến. Tay nghề lấy bảng `ArenaAi.TIERS` theo tay nghề của hồ sơ bot (`PcKnack`: từ 0,8 là hạng Liều Mạng, từ 0,55 là Kỳ Phùng, còn lại Luyện Tay Chân).
- **Chọn lúc gây sự** (`DsWants`, mỗi giây): luật PK như cũ là được phép (Đồ sát, Chiến đấu hiếu chiến khác phe, đang thù); bot dựng như người chơi còn ước thế trận như người chơi nhìn bằng mắt: (sinh lực hiệu dụng × sát thương mỗi giây theo máu đang còn) của mình chia của người chơi cộng đồng đội trong 8 ô. Người chơi đang mải đánh quái nhân 1,35; máu người chơi dưới nửa nhân 1,6, dưới 3/4 nhân 1,25; mỗi đồng bọn sẵn lòng tới giúp cộng 0,6. Gây sự khi thế trận từ 1,35 − 0,6 × hiếu chiến (báo thù 1,1 − 0,6 × hiếu chiến), máu mình từ 85%.
- **Gọi đồng bọn** (`DsCall`): lúc gây sự hay bị người chơi đánh trước, bot gọi bot khác trong 14 ô (máu từ 70%, chế độ PK cho đánh người chơi hay đang thù người chơi, đồng môn trước); người chơi thấy trên nhật ký "X gọi Y, Z tới đánh hội đồng".
- **Rút, chạy** (`DsShouldFlee`, sau 3 giây giao chiến): sắp chết (máu dưới 25% × (1,3 − 0,6 × hiếu chiến), hết bình hay bình đang hồi, người chơi chưa dưới 15% máu) hay bất lợi (máu dưới nửa, không còn đồng bọn đánh cùng, theo nhịp mất máu hai bên trong 6 giây gần nhất thì mình gục trước dưới 0,6 lần thời gian người chơi gục). Chạy: khinh công ra xa người chơi (đúng số khinh công người chơi), không thì chạy bộ; ra xa 17 ô hay quá 10 giây thì thôi giao chiến.
- **Báo thù**: chạy thoát thì nuôi thù (`DsMem`, giữ qua các lần bot hiện thân lại), 25 giây sau và máu từ 85% thì gây sự lại với ngưỡng báo thù.
- **Đối thủ là Actor bất kỳ**: phần quan sát của lôi đài (chiêu người chơi vừa tung, chiêu lớn còn hồi, tầm đòn thường, chiêu đang niệm, vùng chiêu của phía đối thủ) tách khỏi người chơi (mục 1), dùng lại được cho chiến trường.
- **Hình**: bot khinh công thì renderer phát bật nhảy, bay, đáp đất như người chơi (`Game.PkLeapOf`, `WorldView`).
- **Câu nói trong lúc đánh**: chỉ các tình huống hợp ngoài lôi đài của `ArenaTalk.SAY` (combo, né, uống bình, khinh công áp sát, thoát), mỗi bot tối đa một câu mỗi 10 giây; câu gây sự, báo thù, thắng, thua dùng câu giang hồ có sẵn.

### 4.2 Luật công bằng [Đ]

- Chỉ nhìn những gì người chơi thật thấy: thanh máu, cấp, đồ (qua chỉ số), ai đang đánh ai, chiêu đang niệm; không nhìn hồi chiêu ẩn của người chơi (theo dõi bằng quan sát như đấu thủ lôi đài).
- Cùng lúc tối đa 3 bot đánh người chơi (`DoSat.GANG`); đủ rồi thì bot khác không gây sự, không gọi thêm.
- Hạ được người chơi thì cả bọn nghỉ 120 giây (`DoSat.SATED`) mới gây sự lại, không canh chỗ người chơi hồi sinh.
- Ngoài lôi đài, ra khỏi vùng chiêu theo phản xạ của bot giang hồ: thấy vùng mới thì sau `PK_REACT + (1 − tay nghề) × PK_REACT_K` giây mới ra, và có `1 − PK_DODGE_P × tay nghề` khả năng chịu trận (lôi đài giữ như vòng 4). Bản đầu ra vùng ngay lập tức làm test `BotPkNeVungChieu` (có lúc chịu trận) đỏ.
- Đánh hội đồng chỉ gồm bot mà luật PK cho đánh người chơi; bot Luyện công không tới giúp.

### 4.3 Bộ đo (`Tools/Sim/DoSatRun.cs`)

`dotnet run -c Release --project Tools/Sim -- dosat [số lượt mỗi nhân vật] [phút mỗi lượt] [số lượt ghi diễn biến]`, `LK_DOSAT_OUT=<thư mục>`, `LK_DOSAT_N=1` (một bot Đồ sát, đấu tay đôi), `LK_DOSAT_MODE`, `LK_DOSAT_ME`, `LK_DOSAT_LVL`, `LK_DOSAT_REACT=0`. Người chơi cấp 60 (thử võ công: mọi chiêu tối đa, đồ thường) bật auto đánh quái ở bãi hợp cấp xa cổng chuyển map của Phong Đô, chế độ Luyện công; bot cùng cấp (lệch −4..+4) ở chế độ Đồ sát, Chiến đấu hiếu chiến và vài bot Luyện công được đưa lên map. Người chơi đánh trả kẻ PK như người thật (auto chỉ tự đánh con đang nhắm mình gần nhất nên hay mải đánh quái); chết thì auto hồi sinh ở thành rồi tự về bãi. Đo: số lần chết, số bot hạ, thời gian sống tới lần chết đầu, máu trung bình, số bot đánh cùng lúc, lượt giao chiến của từng bot (kết: gục, hạ người chơi, chạy thoát, bỏ), máu thấp nhất, được gọi tới, báo thù, combo, khinh công, số lần bắt đầu chạy, chiêu mỗi phút, sát thương mỗi giây. Số đếm của bộ não đọc qua `Game.PkMindOf` bằng reflection, nên cùng tệp đo chạy được trên bản trước (đã chạy trên a78fc9f để so).

### 4.4 Đo

Mỗi bảng 5 nhân vật người chơi (Đạo Gia, Phật Gia, Ám Khí, Tà Hiệp, Thiếu Lâm Tục Gia). Bản ghi ở `~/personal/lackiem-scratch-backup/pk-ai/b-truoc-1`, `b-sau-1` (tay đôi, 20 lượt × 10 phút), `b-truoc-dong`, `b-sau-dong` (đông, 15 lượt × 10 phút).

| Cảnh | Bản | Người chơi chết | Bot bị hạ | Lượt giao chiến | Bot hạ người chơi / lượt | Bot gục / lượt | Chạy thoát | Báo thù | Được gọi tới | Bot đánh cùng lúc tối đa | Giây có từ 2 bot | Combo / lượt | Khinh công (áp sát / thoát) | Chiêu mỗi phút |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Tay đôi, 200 phút | trước | 90 | 122 | 220 | 39% | 55% | 0 | 0 | 0 | 1 | 0 | không đo | 0 / 0 | không đo |
| Tay đôi, 200 phút | sau | 50 | 21 | 78 | 59% | 27% | 7 | 13 | 0 | 1 | 0 | 0,40 | 2 / 197 | 35,9 |
| Đông, 150 phút | trước | 157 | 207 | 664 | 66% | 31% | 0 | 0 | 0 | 5 | 4.730 | không đo | 0 / 0 | không đo |
| Đông, 150 phút | sau | 64 | 31 | 201 | 79% | 15% | 5 | 13 | 77 | 3 | 1.148 | 0,44 | 9 / 126 | 34,0 |

- **Bot cũ** (PcChar, PcFight): gặp là lao vào, đánh tới chết; mỗi lượt kéo dài 35 giây, máu thấp nhất trung bình 25%, bot gục 55% lượt tay đôi. Ở cảnh đông, cả 4 bot Đồ sát cùng lúc lao vào (có lúc 5 bot), người chơi chết 157 lần trong 150 phút vì bị đánh lại ngay lúc quay về bãi.
- **Bot mới**: ít lượt hơn hẳn (chọn lúc gây sự, nghỉ sau khi hạ người chơi) nhưng mỗi lượt nguy hiểm hơn (hạ người chơi 59% lượt tay đôi so với 39%) và hiếm khi chết (27% so với 55%): bất lợi thì chạy, chạy thoát rồi quay lại báo thù. Người chơi chết ít hơn: 50 so với 90 (tay đôi), 64 so với 157 (đông).
- **Theo nhánh** (tay đôi, bản sau): Tà Hiệp hạ người chơi 13 trên 15 lượt, combo 1,2 mỗi lượt (Thi Bộc rồi Vạn Độc Đoạt Mệnh Đao); Cổ Sư bắt đầu chạy 25 lần, chạy thoát 4, báo thù 6; Phật Gia gục 7 trên 12 lượt (bot hồi máu nhưng sát thương thấp); Côn Lôn, Thúy Yên hạ người chơi phần lớn lượt.
- **Khinh công**: bot mới khinh công 126–197 lần, gần hết là thoát (thả diều khi bị áp sát, chạy lúc sắp chết); khinh công áp sát ít vì bot đánh xa nhiều.

### 4.5 Diễn biến mẫu

- `b-sau-1/dien-bien-vodang-daogia-542.txt` (tay đôi với Ngũ Độc Cổ Sư "Tây Độc Hết Độc"): giây 383–421 Cổ Sư xoay Phong Cổ, Cuồng Phong Trảo, Thi Cổ, Độc Cổ, Vạn Cổ Thực Thiên ở 3–5 ô, uống bình lúc 59% (giây 408), khinh công lùi khi bị áp sát (giây 400). Giây 422 máu 39%, hết bình: chạy, khinh công ba lần từ 3,9 ra 21 ô, thoát lúc 426 với 38% máu. Người chơi đuổi đánh trúng nên nó đánh lại (73% máu sau bình), về sau quay lại báo thù hai lần.
- `b-sau-dong/dien-bien-duongmon-jx6-556.txt` (đông): giây 5 Phật Gia "Sư Thái Nóng Tính" gây sự rồi gọi hai Côn Lôn tới, người chơi gục sau 5 giây; cả bọn nghỉ tới giây 131 mới gây sự lại (cùng ba người). Giữa đó Cổ Sư gây sự một mình lúc 16 giây, đánh tới giây 102 thì chạy thoát với 50% máu, quay lại báo thù lúc 175 và 211.

### 4.6 [Đ] Điểm tự quyết vòng B

1. Hạng đồ của bot (`GhTier`): quỹ giang hồ nâng đồ hai bậc hay cường hóa từ 6 là hạng Liều Mạng, nâng một bậc hay chăm cày từ 0,7 là Kỳ Phùng, còn lại Luyện Tay Chân.
2. Mọi số của `Data/DoSat.cs`: ngưỡng thế trận, hệ số mải đánh quái, máu thấp, đồng bọn; ngưỡng chạy; tối đa 3 bot cùng đánh; nghỉ 120 giây sau khi hạ người chơi; quay lại sau 25 giây.
3. Ước thế trận bằng chỉ số (sinh lực hiệu dụng × sát thương mỗi giây), không tính hệ số chiêu của từng nhánh.
4. Bot chỉ nhắm người chơi; đồng đội của người chơi làm thế trận xấu đi nhưng chưa bị bot nhắm riêng (đòn vùng, đạn của bot ngoài chiến trường chỉ trúng người chơi như luật cũ).
5. Câu gọi đồng bọn, câu lúc chạy riêng của đồ sát chưa có trong kho câu giang hồ: nhật ký ghi "X gọi Y tới đánh hội đồng", lúc chạy dùng câu "thoát" của lôi đài. Agent thiết kế viết câu riêng thì thay.
6. Bộ đo cho người chơi đánh trả kẻ PK bằng lệnh đánh ngoài auto. Đề xuất: auto của người chơi ưu tiên đánh trả bot đang PK mình (hiện auto có thể mải đánh quái tới chết).
7. Lực chiến trên bảng xếp hạng (`Game.GiangHo.Social.cs`) vẫn tính theo nhân vật dựng kiểu cũ (`PcChar`), chưa theo nhân vật đầy đủ.

## 5. Giai đoạn 3: chiến trường (chưa làm)

- Bot phe địch (`Kind "bf"`) dùng cùng bộ não khi nhắm người chơi; đánh đồng đội (`Kind "ally"`) thì cần vùng, đạn của người chơi ảo trúng đồng đội. Thêm lớp chiến thuật đội: đội hình, dồn mục tiêu yếu, bảo vệ người máu thấp, giữ mục tiêu trận, rút về hồi máu.
- Bộ đo chiến trường viết thêm trong `Tools/Sim` như `ArenaRun.cs`, `DoSatRun.cs`.
