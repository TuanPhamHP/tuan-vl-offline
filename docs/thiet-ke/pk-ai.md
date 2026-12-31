# Bộ não PK chung của người chơi ảo

Chủ dự án giao ngày 26/12/2026: "tôi muốn bot pk 'Thông minh' hơn, bao gồm tất cả các hoạt động như lôi đài, đồ sát, chiến trường". Mọi người chơi ảo đang PK dùng chung một bộ não. Phần riêng của từng hoạt động chỉ là lớp chọn mục tiêu và luật trận. Ba giai đoạn:

1. **Lôi đài** (xong giai đoạn 1, tài liệu lôi đài ở `loi-dai-ai.md` mục 10).
2. **Đồ sát, PK tự do của bot giang hồ** (`Game.GiangHo.DoSat.cs`): xong vòng B, mục 4.
3. **Chiến trường** (`Game.ChienTruong.cs`, bot hai phe): xong vòng C, mục 5.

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
- **Câu nói**: câu gọi đồng bọn, câu đồng bọn đáp lời, câu bỏ chạy, câu quay lại báo thù riêng của đồ sát (`Data/DoSatTalk.cs`, agent code viết theo chốt của chủ dự án 26/12/2026: giọng bỗ bã, trêu tếu như kho câu giang hồ, đúng lore và quan hệ phái). Câu gọi theo quan hệ phái của bot với phái người chơi (ma trận `GiangHoThoai.REL`, `giang-ho-hoi-thoai.md` mục 3): thù thì gọi nhau trừ hại, ganh thì gọi nhau dạy một bài, cùng phái với người chơi thì "dọn dẹp môn hộ"; gọi đồng môn thì gọi sư huynh. Câu bỏ chạy có câu riêng mười phái (Thiếu Lâm "a di đà phật, bần tăng xin lui", Đường Môn "để lại vài cái bẫy làm quà"…). Trong lúc đánh dùng các tình huống hợp ngoài lôi đài của `ArenaTalk.SAY` (combo, né, uống bình, khinh công áp sát), mỗi bot tối đa một câu mỗi 10 giây; câu gây sự, báo thù, thắng, thua dùng câu giang hồ có sẵn.
- **Auto của người chơi đánh trả kẻ PK** (`Bot.PickTarget`, chủ dự án chốt 26/12/2026): bot giang hồ đang PK mình trong 14 ô thì auto bỏ quái, quay sang đánh nó (đang đánh một kẻ PK thì giữ, không thì kẻ gần nhất), kể cả lúc đang đi tới bãi, vật nhiệm vụ; quái dọc đường vẫn bỏ qua như luật 26/12/2026 (0d7392d).
- **Độc không tính là bị đánh trước** [Đ]: độc còn ngấm sau trận (bot đã chạy thoát, đã thôi giao chiến) không làm bot vào giao chiến lại; trước đó bot vừa chạy thoát quay vào đánh ngay vì độc của người chơi.

### 4.2 Luật công bằng

- Chỉ nhìn những gì người chơi thật thấy: thanh máu, cấp, đồ (qua chỉ số), ai đang đánh ai, chiêu đang niệm; không nhìn hồi chiêu ẩn của người chơi (theo dõi bằng quan sát như đấu thủ lôi đài).
- Ban ngày cùng lúc tối đa 3 bot đang đánh người chơi (`DoSat.GANG`, bot đang chạy không tính); đủ rồi thì bot khác không gây sự, không gọi thêm.
- **Ban đêm** (chủ dự án chốt 27/12/2026): từ 23:00 tới trước 07:00 giờ GMT+7 của đồng hồ giờ thật trong game (`c.Epoch`, `Economy.HourOf`; không dùng đồng hồ máy nên sim vẫn tất định) tối đa 1 bot dây vào người chơi (`DoSat.NIGHT_FROM`, `NIGHT_TO`, `NIGHT_GANG`): không gọi đồng bọn; đã có một bot đang giao chiến (kể cả đang chạy) thì bot khác không gây sự, không báo thù; báo thù tay đôi vẫn được. 07:00 trở đi về luật ban ngày.
- Hạ được người chơi thì cả bọn nghỉ 120 giây (`DoSat.SATED`) mới gây sự lại, không canh chỗ người chơi hồi sinh.
- Ngoài lôi đài, ra khỏi vùng chiêu theo phản xạ của bot giang hồ [Đ]: thấy vùng mới thì sau `PK_REACT + (1 − tay nghề) × PK_REACT_K` giây mới ra, và có `1 − PK_DODGE_P × tay nghề` khả năng chịu trận (lôi đài giữ như vòng 4). Bản đầu ra vùng ngay lập tức làm test `BotPkNeVungChieu` (có lúc chịu trận) đỏ.
- Đánh hội đồng chỉ gồm bot mà luật PK cho đánh người chơi; bot Luyện công không tới giúp.

### 4.3 Bộ đo (`Tools/Sim/DoSatRun.cs`)

`dotnet run -c Release --project Tools/Sim -- dosat [số lượt mỗi nhân vật] [phút mỗi lượt] [số lượt ghi diễn biến]`, `LK_DOSAT_OUT=<thư mục>`, `LK_DOSAT_N=1` (một bot Đồ sát, đấu tay đôi), `LK_DOSAT_HOUR=23` (giờ GMT+7 lúc bắt đầu, để đo luật đêm), `LK_DOSAT_MODE`, `LK_DOSAT_ME`, `LK_DOSAT_LVL`, `LK_DOSAT_REACT=1` (bộ đo ra lệnh đánh trả thay auto, như bản đo đầu). Người chơi cấp 60 (thử võ công: mọi chiêu tối đa, đồ thường) bật auto đánh quái ở bãi hợp cấp xa cổng chuyển map của Phong Đô, chế độ Luyện công; bot cùng cấp (lệch −4..+4) ở chế độ Đồ sát, Chiến đấu hiếu chiến và vài bot Luyện công được đưa lên map. Auto của người chơi tự đánh trả kẻ PK (mục 4.1); chết thì auto hồi sinh ở thành rồi tự về bãi. Bot gục thì về thành, 180 giây sau mới được đưa lại lên bãi. Đo: số lần chết, số bot hạ, thời gian sống tới lần chết đầu, máu trung bình, số bot đánh cùng lúc, lượt giao chiến của từng bot (kết: gục, hạ người chơi, chạy thoát, bỏ), máu thấp nhất, được gọi tới, báo thù, combo, khinh công, số lần bắt đầu chạy, chiêu mỗi phút, sát thương mỗi giây. Số đếm của bộ não đọc qua `Game.PkMindOf` bằng reflection, nên cùng tệp đo chạy được trên bản trước (đã chạy trên a78fc9f để so).

### 4.4 Đo

Mỗi bảng 5 nhân vật người chơi (Đạo Gia, Phật Gia, Ám Khí, Tà Hiệp, Thiếu Lâm Tục Gia), auto tự xử. Bản "trước" là code a78fc9f (bot dựng kiểu cũ, PcFight, auto chưa đánh trả kẻ PK) chạy cùng tệp đo. Bản ghi ở `~/personal/lackiem-scratch-backup/pk-ai/b2-truoc-1`, `b2-auto-1` (tay đôi, 20 lượt × 10 phút), `b2-truoc-dong`, `b2-auto-dong` (đông, 15 lượt × 10 phút, bắt đầu 21:00), `b2-dem-dong` (đông, bắt đầu 23:00).

| Cảnh | Bản | Người chơi chết | Bot bị hạ | Lượt giao chiến | Bot hạ người chơi / lượt | Bot gục / lượt | Chạy thoát | Báo thù | Được gọi tới | Bot đánh cùng lúc tối đa | Giây có từ 2 bot | Combo / lượt | Khinh công (áp sát / thoát) | Chiêu mỗi phút |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Tay đôi, 200 phút | trước | 34 | 49 | 79 | 34% | 62% | 0 | 0 | 0 | 1 | 0 | không đo | 0 / 0 | không đo |
| Tay đôi, 200 phút | sau | 42 | 21 | 76 | 51% | 28% | 10 | 16 | 0 | 1 | 0 | 0,76 | 4 / 213 | 28,1 |
| Đông, 150 phút, ngày | trước | 42 | 126 | 229 | 42% | 55% | 0 | 0 | 0 | 5 | 1.920 | không đo | 0 / 0 | không đo |
| Đông, 150 phút, ngày | sau | 38 | 18 | 131 | 71% | 14% | 8 | 11 | 47 | 4 (một đang chạy) | 1.429 | 0,79 | 6 / 171 | 29,8 |
| Đông, 150 phút, đêm | sau | 36 | 65 | 139 | 22% | 47% | 28 | 25 | 0 | 1 | 0 | 1,06 | 12 / 383 | 25,1 |

- **Bot cũ**: gặp là lao vào, đánh tới chết (gục 55–62% lượt, máu thấp nhất trung bình 28–34%); ở cảnh đông có lúc 5 bot cùng đánh.
- **Bot mới, ban ngày**: ít lượt hơn (chọn lúc gây sự, nghỉ sau khi hạ người chơi) nhưng mỗi lượt nguy hiểm hơn (tay đôi hạ người chơi 51% so với 34%), hiếm khi chết (28% so với 62%): bất lợi thì chạy, chạy thoát rồi quay lại báo thù. Cảnh đông: người chơi chết 38 so với 42 lần, bot bị hạ 18 so với 126 lần; 47 lượt bot được gọi tới đánh hội đồng.
- **Ban đêm**: luôn chỉ một bot, không ai được gọi; người chơi chết 36 lần trong 150 phút (ban ngày 38) vì các bot thay nhau đánh tay đôi, nhưng bot gục nhiều hơn (47% lượt) và chạy thoát nhiều hơn (28 lượt) vì không có đồng bọn đỡ.
- **Auto đánh trả**: bot mới nhận 879 sát thương mỗi giây ở tay đôi (bản đo đầu, bộ đo ra lệnh đánh trả: 791), tức auto đánh trả ít nhất ngang lệnh ngoài.
- **Khinh công**: gần hết là thoát (thả diều khi bị áp sát, chạy lúc sắp chết).

### 4.5 Diễn biến mẫu

- `b-sau-1/dien-bien-vodang-daogia-542.txt` (bản đo đầu, bộ đo ra lệnh đánh trả; tay đôi với Ngũ Độc Cổ Sư "Tây Độc Hết Độc"): giây 383–421 Cổ Sư xoay Phong Cổ, Cuồng Phong Trảo, Thi Cổ, Độc Cổ, Vạn Cổ Thực Thiên ở 3–5 ô, uống bình lúc 59% (giây 408), khinh công lùi khi bị áp sát (giây 400). Giây 422 máu 39%, hết bình: chạy, khinh công ba lần từ 3,9 ra 21 ô, thoát lúc 426 với 38% máu. Người chơi đuổi đánh trúng nên nó đánh lại (73% máu sau bình), về sau quay lại báo thù hai lần.
- `b-sau-dong/dien-bien-duongmon-jx6-556.txt` (bản đo đầu; đông): giây 5 Phật Gia "Sư Thái Nóng Tính" gây sự rồi gọi hai Côn Lôn tới, người chơi gục sau 5 giây; cả bọn nghỉ tới giây 131 mới gây sự lại (cùng ba người). Giữa đó Cổ Sư gây sự một mình lúc 16 giây, đánh tới giây 102 thì chạy thoát với 50% máu, quay lại báo thù lúc 175 và 211.

- `b2-dem-dong/dien-bien-thieulam-jx2-556.txt` (đêm, bắt đầu 23:00): Phật Gia "Sư Thái Nóng Tính" gây sự lúc 5 giây, gục lúc 75; Cổ Sư vào lúc 88, gục lúc 151; Côn Lôn vào lúc 187, chạy thoát với 39% máu lúc 251, quay lại báo thù lúc 314 (khi không còn bot nào đang đánh). Cả 10 phút không lúc nào có hai bot cùng đánh, không ai gọi đồng bọn.

### 4.6 Chốt và điểm tự quyết vòng B

Chủ dự án chốt ngày 26/12/2026:

1. Mọi số của `Data/DoSat.cs` và cách xếp hạng đồ bot `GhTier` (quỹ giang hồ nâng đồ hai bậc hay cường hóa từ 6 là hạng Liều Mạng, nâng một bậc hay chăm cày từ 0,7 là Kỳ Phùng, còn lại Luyện Tay Chân): giữ bản nháp. Chủ dự án đổi ngày 31/12/2026 ("nhiều bot hạng cao hơn"): hạng theo hồ sơ `DoSat.ProfileTier` (chăm cày cộng hiếu chiến từ 1,2 là Liều Mạng, chăm cày từ 0,5 hay hiếu chiến từ 0,6 là Kỳ Phùng), quỹ nâng cao hơn thì theo quỹ; 100 hồ sơ ra khoảng 23% Liều Mạng, 37% Kỳ Phùng, 40% Luyện Tay Chân, trước đó 0%, 28%, 72% khi quỹ chưa nâng.
2. Bot chỉ nhắm người chơi như hiện tại; đồng đội của người chơi làm thế trận xấu đi nhưng không bị bot nhắm riêng.
3. Agent code tự viết câu gọi đồng bọn, câu bỏ chạy riêng của đồ sát (đã làm, `Data/DoSatTalk.cs`).
4. Auto của người chơi ưu tiên đánh trả bot đang PK mình (đã làm, mục 4.1).

Chủ dự án chốt ngày 27/12/2026: luật đêm (mục 4.2).

Còn tự quyết [Đ]:

1. Ước thế trận bằng chỉ số (sinh lực hiệu dụng × sát thương mỗi giây), không tính hệ số chiêu của từng nhánh.
2. Ban ngày bot đang chạy không tính vào trần 3 bot (đo được lúc 4 bot giao chiến, một con đang chạy); ban đêm tính.
3. Độc còn ngấm sau trận không tính là bị đánh trước (mục 4.1).
4. Lực chiến trên bảng xếp hạng (`Game.GiangHo.Social.cs`) vẫn tính theo nhân vật dựng kiểu cũ (`PcChar`).

## 5. Giai đoạn 3: chiến trường (vòng C, 27/12/2026)

### 5.1 Đã làm

- **Bot hai phe là nhân vật đầy đủ.** Đồng đội phe ta (Kind "ally") và bot phe địch (Kind "bf") dựng bằng `Chars.BuildFighter` như bot giang hồ cùng cấp (từ 31/12/2026 trùng sinh bằng người chơi, có buff Nga Mi theo hạng: `buff-nga-mi.md` mục 9) (hạng đồ `GhTier` của bot giang hồ cùng tên, giang hồ tắt thì theo chăm cày), mỗi con một `PkMind` và một `PcState` của bộ não chung (`Game.ChienTruong.Brain.cs`, `BfBrainNew`). Bot nhánh trống (không có) dựng như cũ.
- **Cùng bộ não cho hai phe.** Bộ não chung biết đứng về phe nào (`PkMind.Ally`): phe ta phát chiêu qua `AllyResolve` (đạn, vùng Friendly trúng kẻ địch trong Mobs; khúc đàn ngồi tấu thành vùng Friendly), né vùng, đạn và chiêu đang niệm của bot phe địch (`PcDodge(…, vsFoes)`), ra khỏi vùng của phe địch (`PkFoeZone`); phe địch phát chiêu qua `FoeResolve` nhắm đúng người (người chơi hay đồng đội). Phe ta bỏ gọi thú, bẫy (bản của người chơi ảo chỉ đánh được phe người chơi). Mỗi lần sống (vào trận, hồi sinh) có thân mới: bình đầy (6 bình theo cấp), khinh công, quan sát lại từ đầu; gục thì khúc đàn, thú, mục tiêu bỏ, hồi chiêu vẫn chạy.
- **Vùng, đạn của địch trúng đồng đội**: đã có từ trước (`TickZones`, `TickProj`, `FoeResolve` ở chiến trường xét cả `Allies`); test `VungCuaDichTrungDongDoi` giữ luật này.
- **Chiến thuật đội** (`Data/BfAi.cs`):
  - *Chọn mục tiêu* mỗi 0,5 giây (đang ra đòn thì giữ): điểm = −0,12 × khoảng cách + 1,5 × phần máu đã mất (dồn người yếu) + 0,35 × số đồng đội đang nhắm nó, tối đa 3 (dồn cùng một người) + 1,0 nếu nó đang đánh một đồng đội dưới 40% máu trong 8 ô (che người máu thấp) + 0,4 cho mục tiêu đang đánh. Không đuổi kẻ địch đứng sát hậu doanh của nó (dưới 3 ô ngoài vùng hòa bình) trừ khi nó dưới 25% máu.
  - *Giữ thôn giữa* (mục tiêu trận) khi chưa thấy địch: cả đội tụ quanh thôn giữa theo chỗ của từng người (vòng 4 ô, lệch 2 ô về phía hậu doanh mình), chỗ đứng phải nhìn thẳng được từ tâm thôn, vì thôn có nhà, tường và chỗ sau tường thì đường đi vòng rất xa, nên người đó thử các góc kế tiếp; phe mình từ 5 người trong 9 ô quanh thôn và hơn phe địch từ 3 người thì đẩy lên hậu doanh địch.
  - *Giữ đội hình*: đi tới thôn giữa hay đẩy lên mà đã đi trước tâm đội (những người đã ra khỏi hậu doanh) quá 10 ô thì đứng chờ người sau.
  - *Rút về hồi máu*: máu dưới 20%, hay dưới 35% mà hết bình, thì về hậu doanh (khinh công về khi được), hồi tới 95% mới ra lại.
- **Bộ đo** `Tools/Sim/ChienTruongRun.cs` (mục 5.3).

### 5.2 Điểm tự quyết vòng C (chủ dự án chốt 27/12/2026)

Chủ dự án chốt ngày 27/12/2026 giữ nguyên mọi điểm dưới đây, gồm mọi số trong `Data/BfAi.cs`, mức chia lửa và 6 bình mỗi lần sống.

1. Mọi số của `Data/BfAi.cs` (trọng số chọn mục tiêu, giữ thôn giữa, đội hình, rút, chia lửa): chủ dự án chốt 27/12/2026.
2. Thôn giữa là mục tiêu trận để giữ (trận chưa có điểm theo chỗ đứng, chỉ có điểm hạ người); đông hơn rõ mới đẩy lên hậu doanh địch.
3. Bot chiến trường mang 6 bình mỗi lần sống, chủ dự án chốt 27/12/2026; trước đó bot hồi 35% máu mỗi 10 giây không giới hạn.
4. Bot hai phe dựng như người chơi nên mạnh hơn bản cũ (bản cũ: đồ thường phẩm 1, chiêu học dở); phe ta không còn thắng áp đảo.
5. Chia lửa (chủ dự án chốt 27/12/2026 cả giới hạn, cách tính và số): mỗi kẻ địch chỉ cần một số người dồn theo máu còn, đủ = 3 + 5 × phần máu còn (đầy máu 8 người, còn 20% máu 4 người). Bot chưa nhắm kẻ đó mà số đồng đội đang nhắm vượt mức đủ thì mỗi người thừa trừ 0,6 điểm, nên bot sau chọn kẻ khác trong tầm. Bot đã nhắm thì giữ mục tiêu, để cả nhóm không cùng bỏ đi một lúc, và khi không còn kẻ nào khác trong tầm thì bot vẫn dồn kẻ đó. Số ở `BfAi.SPREAD_MIN`, `SPREAD_HP`, `SPREAD_K`, test `DaDuNguoiDonThiChiaLua`.
6. Auto của người chơi ở chiến trường: trước đây đứng ở hậu doanh suốt trận, nay ra trận như bot phe ta theo mục 5.5 (chủ dự án chốt 27/12/2026).

### 5.3 Bộ đo (`Tools/Sim/ChienTruongRun.cs`)

`dotnet run -c Release --project Tools/Sim -- ct [số trận] [số trận ghi diễn biến]`, `LK_CT_OUT=<thư mục>`, `LK_CT_ME=vodang:daogia`, `LK_CT_LVL=60`. Người chơi cấp 60 (thử võ công) phe Tống bật auto vào trận Nhạn Môn Quan, đánh hết 20 phút cùng 19 bot phe ta và 25 bot phe địch. Đo: kết quả, điểm hai phe, số hạ, số gục, thời gian sống trung bình mỗi lần sống của bot, giây mỗi phe giữ thôn giữa (đông người hơn trong 9 ô quanh thôn), dồn mục tiêu (lúc một người gục, số người phe kia đang nhắm đúng người đó), khinh công, combo, số lần đổi mục tiêu, che đồng đội, rút về hồi máu. Số đếm của bộ não đọc qua `Game.PkMindOf`, `Game.BfAimOf` bằng reflection, nên cùng tệp đo chạy được trên bản trước (bản cũ không có thì để 0).

### 5.4 Số đo (`ct 6 1`, 27/12/2026, trên origin/main f720639)

Sáu trận 20 phút, người chơi Võ Đang Đạo Gia cấp 60. Bản trước là f720639, bản sau là f720639 cộng vòng C; số đếm của bộ não ở bản trước là 0 vì bản đó chưa có bộ não chiến trường.

| Bản | Thắng / thua | Hạ / gục phe ta | Sống TB mỗi lần, ta / địch (giây) | Giữ thôn giữa, ta / địch (giây) | Dồn mục tiêu TB lúc hạ, ta / địch | Hạ có từ 3 người dồn, ta / địch | Che đồng đội, ta / địch | Rút về hồi máu, ta / địch |
|---|---|---|---|---|---|---|---|---|
| Trước | 6 / 0 | 3035 / 894 | 121 / 48 | 4986 / 1670 | 0 / 0 | 0% / 0% | 0 / 0 | 0 / 0 |
| Sau | 4 / 2 | 1445 / 1400 | 84 / 105 | 2796 / 3596 | 5,85 / 8,50 | 64% / 73% | 3198 / 4476 | 618 / 1093 |

Bản trước, bot phe địch yếu hẳn nên phe ta thắng áp đảo cả sáu trận. Bản sau, hai phe ngang nhau về số hạ, còn phe địch giữ thôn giữa lâu hơn vì đông hơn (25 bot so với 19 bot, người chơi đứng ở hậu doanh). Diễn biến trận 1 cho thấy hai phe ở hậu doanh hết giai đoạn chuẩn bị rồi cùng tới thôn giữa theo nhóm, ta 16 người, địch 25 người, và trận giáp mặt đầu tiên phe đông hơn thắng. Lôi đài (660 trận), đồ sát (20 lượt × 10 phút) và sim 7 giờ cho kết quả giống từng byte với bản trước.

Đo lại sau khi thêm chia lửa (`ct 6 1`, trên 531654c): thắng / thua 4 / 2 thành 5 / 1, hạ / gục của phe ta 1445 / 1400 thành 1413 / 1393. Dồn mục tiêu trung bình lúc hạ giảm từ 5,85 xuống 4,91 ở phe ta và từ 8,50 xuống 6,06 ở phe địch. Trong diễn biến trận 1, số lượt hạ có hơn 10 người cùng nhắm giảm từ 159 xuống 44. Những lượt còn lại rơi vào lúc chỉ có một kẻ địch trong tầm, như trận giáp mặt đầu tiên hay khi đuổi một kẻ lẻ. Lôi đài, đồ sát và sim 7 giờ vẫn giống từng byte với bản trước.

### 5.5 Auto của người chơi ở chiến trường (27/12/2026)

Nguyên nhân người chơi hạ 0, gục 0 trong bộ đo là luật cũ ngày 24/12/2026: `Bot.Think` gặp chiến trường thì dừng hẳn với dòng "Chiến trường: tự đánh, auto tạm nghỉ", nên auto không đi đâu, không đánh ai. Lỗi không nằm ở đường đi hay lưới map. Chủ dự án đổi luật ngày 27/12/2026, nay auto ra trận như bot phe ta (`Bot/Bot.ChienTruong.cs`):

- Lúc chuẩn bị thì auto đứng ở hậu doanh, gục thì chờ dậy ở hậu doanh như luật trận.
- Khai chiến thì auto hỏi `Game.BfTargetFor` để chọn kẻ đánh. Hàm này chỉ đọc và chấm điểm y như `BfPick` của bot, gồm dồn người yếu, chia lửa, che đồng đội máu thấp, rồi auto đánh kẻ đó bằng bộ chiêu thường ngày (`Fight`).
- Chưa thấy địch thì auto hỏi `Game.BfHoldFor` để biết chỗ đứng quanh thôn giữa theo đội, cùng luật đi theo nhóm và đẩy lên của bot. Khi đẩy lên, auto dừng ngoài vùng hòa bình của hậu doanh địch.
- Máu dưới 20%, hay dưới 35% mà hết bình sinh lực, thì auto về hậu doanh, hồi tới 95% máu rồi mới ra lại. Uống bình theo ngưỡng trong cấu hình auto như ngoài trận.
- Auto chỉ gọi lệnh công khai của `Game` (`Attack`, `MoveTo`, `Stop`, `UsePot`), đúng quy tắc 2. Sim không vào chiến trường nên phần này không chạy trong sim.

Khi cho auto ra trận thì lộ thêm hai lỗi, đã sửa cùng đợt:

- **Bot phe địch thành bất tử một phần sau khi người chơi gục.** Lúc người chơi gục, `ApplyDamage` gắn `Returning` cho mọi kẻ trong `Mobs` đang nhắm người chơi, như quái về chỗ. Bot chiến trường cũng nằm trong `Mobs` nhưng `TickMob` bỏ qua nó, nên cờ đó không bao giờ được gỡ và bot chỉ nhận 20% sát thương tới hết trận. Trước đây người chơi đứng ở hậu doanh nên không gặp; khi auto ra trận, mỗi lần người chơi gục lại thêm vài bot địch bị gắn cờ, đồng đội đánh gấp đôi số chiêu mà hạ được ít hơn hẳn, và phe ta thua cả sáu trận đo thử. Nay bot chiến trường (`Kind "bf"`) không bị gắn cờ này, có test `NguoiChoiGucThiBotDichVanNhanDuSatThuong`. Chủ dự án chốt ngày 27/12/2026 rà luôn các chỗ cùng kiểu, kết quả như sau:
  - Bot giang hồ trong đồ sát (`Kind "pc"`) không bị giữ cờ, vì người chơi gục thì `DsTick` (hay `PcFight` của bot chưa có bộ não) gọi `PkStop` ngay trong nhịp đó và `PkStop` gỡ cờ, kể cả khi bot đang bị choáng (test `NguoiChoiGucThiBotDangPkKhongBiGanVeCho`). Dù vậy cờ vẫn được gắn trong chốc lát, nên nay cũng bỏ bot giang hồ khỏi vòng gắn cờ như bot chiến trường.
  - Đấu thủ lôi đài do `FoeTick` điều khiển; người chơi gục là hết trận, và `Game.Duel.cs` gỡ cờ khi vào trận mới.
  - Boss thế giới được `TickWb` gỡ cờ mỗi nhịp, boss sư môn được `BsmBrain` gỡ cờ mỗi nhịp.
  - Boss Lan Hoa và quái thường đi qua `TickMob`, về tới chỗ sinh thì gỡ cờ. Nhận 20% sát thương lúc đang về chỗ là luật thôi đuổi của quái, đúng như thiết kế.
- **Bot nhắm kẻ đang tàng hình.** `BfPick` và `BfTargetFor` giờ bỏ qua kẻ đang tàng hình (Tàn Ảnh giữ tàng hình 60 đến 120 giây), vì trước đó có lúc sáu đồng đội cùng đánh một kẻ không thấy được.

Đo `ct 6 1` trên 273ae92, trước là auto đứng ở hậu doanh, sau là auto ra trận cùng hai sửa trên. Người chơi từ hạ 0, gục 0 lên hạ 242, gục 53 trong sáu trận, tức mỗi trận hạ 27 đến 50 và gục 6 đến 11. Phe ta từ 5 thắng 1 thua lên 6 thắng 0 thua, hạ / gục của phe ta từ 1413 / 1393 thành 1588 / 1272. Lôi đài, đồ sát và sim 64 giờ cho kết quả giống từng byte với bản trước.

### 5.6 Đi có chiến thuật, bảng theo dõi, tổ đội chiến trường (27/12/2026)

Chủ dự án gửi ảnh Nhạn Môn Quan trên điện thoại, cả đám bot đứng dồn một cục, và giao ba việc. Mọi điểm dưới đây là [Đ] trừ chỗ ghi chủ dự án yêu cầu.

- **Chia nhóm theo mục tiêu** (`BfAi.ROLES`, `BfHoldPlan`). Chỗ của bot trong đội lặp theo bảng `ROLES` gồm 10 phần tử: 5 phần giữ thôn giữa, 2 phần chặn đường, 3 phần đánh vòng. Nhóm giữ thôn đứng trên vòng 4 ô quanh tâm thôn, mỗi người lệch nhau một góc vàng nên không ai trùng chỗ. Nhóm chặn đường đứng thành hàng ngang cách tâm thôn 11 ô về phía hậu doanh địch, mỗi người cách nhau 2,5 ô. Nhóm đánh vòng đứng ở hai cánh, cách trục thôn giữa và hậu doanh địch 12 ô. Trận hiện chưa có cờ nên chưa có nhóm giữ cờ. Người chơi bật auto thì thuộc nhóm giữ thôn. Bot nào rút về hồi máu thì xong lại quay về chỗ của nhóm mình.
- **Đẩy lên hậu doanh địch.** Phe mình đông hơn rõ ở tiền tuyến thì cả đội dàn 6 người một hàng, các hàng và các người cách nhau 2,4 ô, hàng đầu đứng ngay ngoài dải sát hậu doanh địch. Lúc trước đẩy bằng `BfAdvance` thì cả đội đứng kẹt ở mép thôn cách tâm 3 ô, vì chưa bao giờ được tính là đã qua thôn. Lúc trước còn chỉ đếm người trong 9 ô quanh thôn, nên vừa rời thôn là thôi đẩy, đội chạy qua chạy lại. Nay đếm theo tiền tuyến: phe mình đã tới hay đã qua thôn, phe kia ở thôn hay đã sang nửa bên này.
- **Giãn cách** (`BfAi.SEP_R` = 1,1 ô). Bot đang đứng yên mà có người cùng phe đứng sát thì bước ra xa người gần nhất.
- **Bảng theo dõi chiến trường trên HUD** (`Runtime/UI/HudChienTruong.cs`). Bảng hiện giai đoạn và giờ còn lại, điểm hai phe, số hạ và số chết của người chơi, điểm cá nhân, hạng điểm cá nhân trong trận, cùng ai đang giữ thôn giữa (phe ta giữ, phe địch giữ, đang tranh hay bỏ trống). Source offline không có bảng HUD chiến trường của client, `battlestatistic.lua` chỉ là hội thoại NPC, nên bảng theo khuôn hộp phó bản và được `PlaceBoxes` xếp chỗ. Để có hạng thì bot cũng tính điểm cá nhân như người chơi, hạ được thì cộng, bị hạ thì mất một phần ba điểm một mạng (`BattleState.BotPts`), và hạng xếp chung cả hai phe [Đ].
- **Tổ đội chiến trường** (`Game.ChienTruong.Doi.cs`, nút "Vào trận cùng Nga Mi buff" ở NPC báo danh). Server JX2 không cho tổ đội trong trận, vì `BT_SetPlayerState` gọi `LeaveTeam` và còn cờ `FORBIDENT_CREATE_TEAM`; ở đây có tổ đội là do chủ dự án yêu cầu. Người theo vào trận là một Nga Mi kiếm (`Bots.BUFFER`) cấp gần người chơi nhất, buff theo luật tổ đội thường (`BufferPick`, ưu tiên người chơi). Nga Mi này cùng phe với người chơi, chỉ đi theo và buff, không đánh, không có bộ não chiến thuật. Bị bỏ xa thì nó dịch chuyển tới cạnh người chơi, gục thì dậy ở hậu doanh như mọi người. Khung tổ đội trên HUD chỉ hiện Nga Mi này.

Đo `ct 6 1` trên bbeed5b, trước và sau đợt này. Độ tụ đo mỗi giây lúc giao chiến cho mọi người còn sống ngoài hậu doanh: số người cùng phe đứng trong 2 ô giảm từ 3,82 xuống 1,92 ở phe ta và từ 3,82 xuống 2,73 ở phe địch, còn khoảng cách tới tâm phe tăng từ 16,4 lên 17,1 ô ở phe ta và từ 19,9 lên 21,5 ô ở phe địch. Thắng / thua từ 6 / 0 thành 3 / 3, hạ / gục của phe ta từ 1544 / 1326 thành 1466 / 1591, vì phe địch đông hơn (25 bot so với 19 bot) và nay cũng chia nhóm như phe ta. Người chơi mỗi trận hạ 13 đến 28, gục 8 đến 13 trước, thành hạ 14 đến 35, gục 6 đến 14 sau. Lôi đài, đồ sát và sim 64 giờ cho kết quả giống từng byte với bản trước.

## 6. Bot mạnh hơn: lắp các hệ còn thiếu (31/12/2026)

Chủ dự án thấy bot khá yếu và chốt ngày 31/12/2026 qua AskUserQuestion ba hướng: buff Nga Mi cho bot chiến trường (`buff-nga-mi.md` mục 9), nhiều bot hạng cao hơn (`DoSat.ProfileTier`, mục 4.6 điểm 1) và lắp vào `Chars.BuildFighter` các hệ người chơi có mà bot chưa có. `BuildFighter` dựng đối thủ lôi đài, bot đồ sát, bot giang hồ và bot chiến trường, nên mọi nơi đều mạnh lên. Không chọn hướng bám lực chiến người chơi.

Mức theo hạng ở `FighterBuild.TIERS` (Luyện Tay Chân / Kỳ Phùng / Liều Mạng) **[Đ: mức]**:

| Hệ | Hạng 0 | Hạng 1 | Hạng 2 | Cổng |
|---|---|---|---|---|
| Kinh mạch: cảnh giới, tầng mọi huyệt | 1, tầng 1 | 2, tầng 2 | cao nhất mở được, tầng bằng cảnh giới | `KinhMach.UP_LVL`, `UP_REBIRTH` (từ cấp 80; Võ Tôn trở lên cần trùng sinh 6); ba huyệt tương xung chỉ mở một |
| Thái Dịch (lần luyện, mỗi lần 5 điểm tiềm năng) | 0 | 20 | 60 | từ cấp 99 hay đã trùng sinh |
| Đá quý: số viên mỗi món, cấp tối đa | không có | 2 viên, cấp 3 | 3 viên, cấp 5 | từ cấp 60, cấp đá tăng một mỗi 10 cấp (`FighterTier.GEM_FROM`, `GEM_STEP`), đã trùng sinh thì đủ cấp của hạng |
| Thương Hải Châu: bộ bảy viên | không có | cấp 3 | cấp 5 | `ThuongHai.Open` (cấp 100 hay đã trùng sinh) |

- Đá quý: mũ, trang sức khảm Hổ Phách (sinh lực tối đa, sát thương chí mạng); vũ khí, áo, quần theo tiềm năng chính của nhánh (Sức mạnh Huyết Trích, Nội công Nguyệt Bạch, Thân pháp hay Gân cốt Hổ Phách, Linh hoạt Hắc Diệu). Đồ sư môn của bot không có trong bảng đục lỗ `Gem.HOLES`, nên khảm thẳng, coi bằng người chơi cùng hạng mặc đồ có lỗ **[Đ]**. Không có cổng cấp thì bot cấp 11 mang đá cấp 3 và hạ người một đòn ở lôi đài, Quần Hùng (test `QuanHungTests`, `DuelTests` bắt được).
- Châu: bộ đủ bảy loại theo thứ tự ô chọn theo hạt giống, dòng phụ gieo bằng RNG riêng nên phần dựng đồ không lệch.
- Chưa lắp: Bát Quái, trang sức Hào Hiệp, Dung Luyện, chỉ số thời trang, thú cưỡi thường (mục 6.1).

Lực chiến (`Chars.Power`) của `BuildFighter`, hạt giống 5, trước và sau (mỗi ô: Võ Đang Đạo Gia; Thiếu Lâm Tục Gia):

| Cấp | Hạng 0 | Hạng 1 | Hạng 2 |
|---|---|---|---|
| 81 | 38,8k → 49,9k; 82,1k → 99,0k | 51,0k → 82,1k; 103,1k → 142,4k | 72,5k → 124,3k; 137,2k → 201,3k |
| 99 | 46,6k → 58,5k; 96,6k → 114,6k | 93,7k → 144,2k; 180,9k → 253,2k | 154,7k → 281,5k; 277,5k → 438,3k |
| 99, trùng sinh 1 | 49,6k → 62,0k; 105,8k → 124,9k | 97,5k → 206,4k; 196,1k → 342,8k | 159,7k → 478,2k; 298,3k → 682,9k |

Toàn bộ test 1473 / 1477 qua, 3 bỏ qua; `BaPheTests.BichNgocRoiTuNhanKiemDiepMong` hỏng từ trước (cả ở 2c35c256).

### 6.1 Việc để sau: các hệ bot chưa có

Chủ dự án dặn ngày 31/12/2026 lưu lại để làm sau, chưa làm ngay; trước khi làm thì hỏi chủ dự án có build thử độ mạnh hiện tại trước không. Cách làm như vòng 3: mức theo hạng ở `FighterBuild.TIERS`, cổng cấp như người chơi, gieo ngẫu nhiên bằng RNG riêng để không lệch phần dựng đồ, chạy toàn bộ test (lôi đài, Quần Hùng, đồ sát dựng nhân vật cấp thấp nên bắt được mức quá tay) và đo lại lực chiến cho bảng ở mục 6.

| Hệ | `CalcStats` đọc ở đâu | Việc cần làm |
|---|---|---|
| Bát Quái | món có `Item.Bs` ở các ô `BatQuai.PART_SLOT`, quẻ kép theo cặp món đã kích hoạt (`BatQuai.Gua`, `TwinLive`), Linh thạch đã khảm nằm ở `it.Affix` | Chọn bộ quẻ, cấp đá theo hạng; xem `docs/thiet-ke/bat-quai.md` để biết món nào mang quẻ và điều kiện kích hoạt |
| Trang sức Hào Hiệp | món Hào Hiệp Giới, Bội ở ô nhẫn, ngọc bội (`Data/BaPhe.cs`, phối phương) | Hạng cao thay nhẫn, ngọc bội bằng món Hào Hiệp theo cấp mở |
| Dung Luyện | `DungLuyen.Lvl(c, vị trí)`, chỉ khi ô đó đang mặc món còn hiệu lực (`DungLuyen.Live`) | Đặt cấp Dung Luyện mỗi vị trí theo hạng trong `c.Mats` |
| Chỉ số thời trang | ngoại trang đang mặc ở ô `TrangSuc` (mão, áo, quần ngoại trang) | Cho hạng cao mặc ngoại trang có chỉ số |
| Thú cưỡi thường | `Mounts.LiveBase` và dòng `Char.MountInfo` của con đang cưỡi | Hiện chỉ Dương Gia có chiến mã (`Chars.BotWarHorse`); cho mọi phái một con hợp hạng, nhớ luật chiêu theo ngựa (`Game.HorseMsg`) |

