# Bộ não PK chung của người chơi ảo

Chủ dự án giao ngày 26/12/2026: "tôi muốn bot pk 'Thông minh' hơn, bao gồm tất cả các hoạt động như lôi đài, đồ sát, chiến trường". Mọi người chơi ảo đang PK dùng chung một bộ não. Phần riêng của từng hoạt động chỉ là lớp chọn mục tiêu và luật trận. Ba giai đoạn:

1. **Lôi đài** (xong giai đoạn 1, tài liệu lôi đài ở `loi-dai-ai.md` mục 10).
2. **Đồ sát, PK tự do của bot giang hồ** (`Game.GiangHo.PkAi.cs`, `Game.GiangHo.Pc.cs`): chưa làm.
3. **Chiến trường** (`Game.ChienTruong.cs`, bot hai phe): chưa làm.

Chỗ đánh dấu **[Đ]** là agent code tự quyết, chờ chủ dự án xem lại.

## 1. Cấu trúc

| Phần | Tệp | Việc |
|---|---|---|
| Trạng thái từng người | `Core/Sim/PkMind.cs` | Mỗi người chơi ảo đang PK có một `PkMind` (theo `Actor.Id`, `Game.PkOf(a)`): nhân vật đầy đủ, cấp chiêu, RNG riêng, đồ nghề ngoài chiêu, khúc đàn đang tấu, chuỗi combo đang theo |
| Nhân vật | `Core/Sim/Chars.Build.cs`, `Core/Data/FighterBuild.cs` | `Chars.BuildFighter`: tiềm năng, chiêu, đồ bộ, Kim Xà, Văn Sức như người chơi thật cùng cấp, hạng; chỉ số bằng `CalcStats` |
| Đồ nghề ngoài chiêu | `Core/Sim/Game.Pk.Kit.cs` | Dòng kích hoạt của đồ (`PkProcs`), yếu quyết (`PkJue`), tụ khí Võ Tông (`PkQiPick`), cổ trùng (`PkSummon`), bẫy |
| Cơ chế của người chơi | `Core/Sim/Game.Pk.Song.cs` | Khúc đàn ngồi tấu, trận bật tắt, tàng hình hai bước |
| Kế đánh theo nhánh | `Core/Data/PkPlan.cs`, `Core/Sim/Game.Pk.Plan.cs` | Chuỗi combo chuẩn của từng nhánh và điều kiện; `PkPlanPick` trả chiêu của bước kế, không có thì phần chấm điểm chung của hoạt động lo |
| Lớp hoạt động: lôi đài | `Core/Sim/Game.Duel.Brain.cs` | Mục tiêu là người chơi; né, khinh công, giữ tầm, bình, câu nói, chấm điểm chiêu chung `DuelPick` |

Thứ tự mỗi nhịp ở lôi đài: đang tấu khúc thì chỉ xét có nên Đoạn Thủy đổi khúc; đang tàng hình vô địch thì giữ chỗ; còn lại là né, thoát, ra khỏi vùng, rồi `PkPlanPick` trước, `DuelPick` sau.

## 2. Cơ chế người chơi có, người chơi ảo cũng có

Chỉ đúng số liệu chiêu của người chơi, RNG riêng của từng `PkMind` nên không lệch chuỗi ngẫu nhiên chiến đấu.

- **Khúc đàn ngồi tấu** (`SkillDef.Sit`, Nga Mi Tục Gia), như `Game.Song.cs` của người chơi: ngồi yên `Ticks × Every` giây, vùng bám người (`Zone.Chase`) đánh đối thủ mỗi nhịp; hiệu ứng có xác suất gieo từng nhịp; trừ nội lực theo nhịp; choáng hay hết nội lực thì dừng; trúng đòn có `Skills.SONG_BREAK` xác suất gãy khúc. Chủ động dừng thì chỉ có Đoạn Thủy Tâm Pháp. Khi phát khúc có `FxEvent` mang id chiêu để vẽ hình JX2.
- **Trận bật tắt** (`SkillDef.Toggle`: La Hán Trận, Bắc Đẩu Thất Tinh Trận, Phật Quang Phổ Chiếu): tăng sức giữ mãi, trừ `Drain` nội lực mỗi giây. **[Đ]** Nội lực dưới 30% thì trận tự tắt ngay, không tốn lượt ra đòn.
- **Tàng hình hai bước** (`SkillDef.Stealth`, Tàn Ảnh Quyết): lần đầu tàng hình, vô địch `StealthInv` giây, không tốn nội lực, không hồi chiêu; lần sau là đòn đánh. **[Đ]** Đang tàng hình mà ra đòn chiêu khác thì chiêu tàng hình vào hồi chiêu đủ 25 giây. Bản người chơi chưa tính hồi chiêu trong trường hợp này, nên người chơi có thể tàng hình lại ngay (vô địch 10 giây mỗi 12 giây). Đây là lỗ của luật người chơi, chờ chủ dự án quyết; người chơi ảo không lợi dụng lỗ này.
- **Tụ khí, cổ trùng, bẫy, dòng kích hoạt, yếu quyết**: như vòng 3 (`loi-dai-ai.md` mục 9), nay nằm trong `PkMind` của từng người.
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
| `hidden`, `noinv` | mình đang tàng hình; mình hết vô địch |

Trận của nhánh (`Toggle`) bật suốt trận (`ToggleAlways`) hay khi mở chuỗi có `Toggle`. `Keep` là khoảng cách muốn giữ, 0 là để phần chung tự tính theo tầm chiêu. `PkPlans.OFF` tắt kế đánh của từng nhánh để đo so sánh (`LK_PK_OFF` ở `Tools/Sim/ArenaRun.cs`).

Nguồn của từng chuỗi ghi trong trường `Src`. Ghi chép đầy đủ gồm 64 bài người chơi đọc ở vòng này cộng 29 bài vòng trước, dữ liệu server 11 route, nằm ở `~/personal/lackiem-scratch-backup/loi-dai-ai/combo-nhanh.md`; bảng combo từng nhánh ở `loi-dai-ai.md` mục 10.2.

**[Đ] Quy tắc chọn chuỗi theo số đo**: chuỗi chỉ giữ khi đo bằng ArenaRun thấy đấu thủ mạnh lên hay ngang so với chấm điểm chung (mục 10.3 của `loi-dai-ai.md`). Các chuỗi "mài" (ví dụ Bút bắn Thiếu Dương khi Quân Tử đang hồi), hạ cổ tuần tự của Cổ Sư, chuỗi Như Ý rồi Ngọc Nữ của Phật Gia và chuỗi áp sát của Nhậm Hiệp làm đấu thủ yếu đi rõ, nên đã bỏ. Ở những lúc không có cửa sổ combo, phần chấm điểm chung (xoay chiêu có sát thương mỗi giây cao nhất) mạnh hơn lối chơi phòng thủ của người chơi thật.

## 4. Giai đoạn 2, 3 (chưa làm)

- **Đồ sát, PK tự do**: bot giang hồ dựng nhân vật bằng `Chars.BuildFighter` (thay `PcChar` chỉ để vẽ), gắn `PkMind` khi vào giao chiến (`PkNew`), dùng `PkPlanPick` và các cơ chế của mục 2. Lớp hoạt động là chọn mục tiêu (yếu, đang mất máu, đang bận đánh quái), rút lui khi bất lợi, kéo đồng đội, đánh hội đồng, chạy khi sắp chết, quay lại báo thù. Các hàm chung đã nhận đối thủ là `Actor` (`PkIf`, `PkPlanPick`, `PkSongTick`, `PkPetsTick`); phần quan sát đối thủ của lôi đài (`Game.Duel.Brain.cs`) còn đọc thẳng người chơi, phải tách ra khi làm giai đoạn này.
- **Chiến trường**: bot phe địch (`Kind "bf"`) dùng cùng bộ não khi nhắm người chơi; đánh đồng đội (`Kind "ally"`) thì cần vùng, đạn của người chơi ảo trúng đồng đội (hiện vùng của địch chỉ xét người chơi và cổ trùng của người chơi). Thêm lớp chiến thuật đội: đội hình, dồn mục tiêu yếu, bảo vệ người máu thấp, giữ mục tiêu trận, rút về hồi máu.
- **Bộ đo** cho hai giai đoạn này (thời gian sống, số hạ, số chết, số lần chạy thoát, combo, khinh công, phối hợp đội) viết thêm trong `Tools/Sim` như `ArenaRun.cs`.
