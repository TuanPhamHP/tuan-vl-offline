# Sát khí và Đấu hồn

Sát khí (Momentum, 杀气) là hệ của JX2 thay cho hồi chiêu 60 giây mà game từng đặt cho 22 chiêu trấn phái. Chủ dự án chốt làm theo server ngày 27/12/2026. Nghiên cứu đủ số và nguồn nằm ở `~/personal/jx2-combat-formula/research/sat-khi/sat-khi.md`; tài liệu này ghi luật game đang chạy, chỗ trong code và các điểm game tự đặt (đánh dấu [Đ]).

## 1. Luật chung

Sát khí là số nguyên từ 0 tới 10. Trần 10 nằm cứng trong engine. Sát khí chỉ chạy khi nhân vật đã học chiêu trấn phái của nhánh đang theo, tức chiêu có `SkillDef.Sk`; chưa học thì không tích, không tiêu và không dùng được Đấu hồn.

| Việc | Số | Nguồn |
|---|---|---|
| Online | +1 mỗi 360 giây, đếm theo đồng hồ game (`c.Clock`) để sim tất định | `momentum.ini` [General] |
| Hạ quái thường | +1 mỗi 100 con | như trên |
| Hạ boss hay tinh anh | +1 mỗi con | như trên (NPC cờ 0x4000) |
| Hạ người | +1 mỗi 2 người (bot giang hồ trong PK) | như trên |
| Bị giết | không được gì | luật tắt (B = 0) |
| Offline | −1 mỗi 360 giây | engine lúc nạp nhân vật |
| Học cấp 1 chiêu trấn phái | sư phụ cho 10 điểm | `玄悲.lua:318-340` |
| Tung chiêu trấn phái | trừ theo cấp chiêu (mục 2) | `cost_momentum` |

Thời gian vắng mặt có chạy bù (ủy thác rời mạng) tính như offline: lúc nạp save, Runtime trừ 1 ô cho mỗi 360 giây kể từ lần ghi save trước, và trong lúc chạy bù sát khí không tăng (cả online lẫn hạ quái). Khoảng game không chạy khi tab bị ẩn cũng trừ như offline. Bộ đếm hạ quái, hạ người lưu theo save theo yêu cầu của chủ dự án, khác engine (engine không lưu nên thoát game là mất phần lẻ).

## 2. Chiêu trấn phái

Mỗi nhánh có đúng một chiêu tiêu sát khí, đủ 22 chiêu (bảng ở mục 3.2 của nghiên cứu). Chiêu con Linh Kiếm của Vạn Kiếm Hóa Vũ Trận (`jx1900`) ghi `cost_momentum` trong script nhưng engine tự phát khi mưa kiếm hết, nên game không thu sát khí ở chiêu này [suy luận của nghiên cứu, chủ dự án đồng ý].

Ô sát khí mỗi lần tung theo cấp chiêu (bảng từng cấp sinh vào `LvTab["Sk"]`):

| Cấp | 1 | 2–4 | 5–8 | 9–10 | 11–12 | 13–15 | 16 | 17–19 | 20 |
|---|---|---|---|---|---|---|---|---|---|
| 21 chiêu, gồm Vạn Tướng Thần Công | 5 | 6 | 6 | 6 | 8 | 8 | 10 | 10 | 10 |
| Loan Phụng Cửu Thiên | 5 | 5 | 6 | 7 | 7 | 8 | 8 | 9 | 10 |

Chiêu trấn phái không tốn nội lực và không có hồi chiêu như server. Lõi coi hồi chiêu 0 là đòn thường, nên bộ sinh chiêu giữ mức tối thiểu 1 giây; chiêu vùng kéo dài (Dịch Cân Kinh, Loan Phụng Cửu Thiên…) có hồi chiêu bằng thời gian vùng theo luật sẵn có của lõi. Vạn Tướng Thần Công tốn theo bảng chung của server, không theo bản CN "tung xong sát khí về 0". Thử võ công không tốn sát khí, như nội lực.

## 3. Chỗ cấm và chỗ khóa

Game theo luật VNG về sau, không theo bản offline:

- Chiến trường và lôi đài (cả hai đều đang có trong game) cấm tung chiêu trấn phái và không tích sát khí. `CanCast` trả `skban`. Game chưa có công thành; khi có thì thêm vào `Game.SkBan`.
- Phó bản khóa tăng. Tàng Kiếm, Vạn Kiếm Trũng, Thái Nhất Tháp, Lương Sơn xóa sát khí về 0 lúc vào (`bClearMomentum` của `missionbase.lua`, `tmission.lua`). Địa Huyền Cung (`dixuangong/mission.lua:41-45`) và Kiếm Đãng Yến Vân (`86.ini:44-47`) giữ số ô mang vào. Trong phó bản vẫn tung được bằng số ô còn lại.
- Đại lao (đang ngồi tù vì điểm PK) không tích; offline vẫn trừ.

Đấu hồn không dùng được ở chỗ cấm và ở chỗ khóa tăng, vì script `shaqilei.lua` gọi `SetMomentum` không vượt khóa nên món sẽ mất phí.

## 4. Luyện cấp 6 tới 10

Theo script server (`skill_need_practice`, `skill_level_practice`) và 17173 ngày 18/01/2013: cấp 1 tới 5 học ở sư phụ như cũ (theo cấp nhân vật, tốn kinh nghiệm và tiền của game). Từ cấp 5, mỗi lần tung chiêu trấn phái cộng 1 điểm luyện; đủ 100 điểm thì chiêu tự lên một cấp, tới cấp 10. Lên cấp kiểu này không tốn kinh nghiệm, tiền, nhưng vẫn cần cấp nhân vật của cấp đó (`SkillDef.Lv`: cấp 6 cần 87, cấp 10 cần 98) và đủ danh vọng; đủ điểm mà thiếu cấp thì chờ, lên cấp nhân vật là chiêu lên theo. Từ cấp 5 tới 10 cần khoảng 500 lần tung, tức khoảng 3.000 ô sát khí, nên độ khó giữ nguyên như server. Cấp 11 tới 20 vẫn nhờ sách trấn phái (`Data/TranPhai.cs`). Save đã học quá cấp 5 ở sư phụ trước thay đổi này giữ nguyên cấp.

## 5. Đấu hồn, Nghịch Lân

| Món | Mã | Công dụng | Ô atlas |
|---|---|---|---|
| Đấu hồn | 2,1,1157 | sát khí thành 10 (đặt bằng, không cộng) | `jx2goods:318` (`coll_051a0.spr`) |
| Nghịch Lân | 2,1,1156 | sát khí +1 | `jx2goods:319` (`coll_106a0.spr`) |

Chỉ dùng được khi đã học chiêu trấn phái và sát khí dưới 10; đủ 10 thì báo đúng lời server "Trị sát khí hiện tại của bạn là 10, không thể sử dụng". Tên và lời dẫn lấy nguyên `other.txt`. Hạn dùng 7, 15, 30 ngày của server bỏ, vì món hàng của game chưa có hạn [Đ]; server không cho chồng, game chồng như món hàng khác (chủ dự án chốt 27/12/2026 cho Đấu hồn xếp dồn).

Nguồn trong game:

- Lương Sơn: ba dòng Đấu hồn của bảng thưởng (trọng số 5000, hạn 720 giờ bỏ) đã gắn món (`gen_dun_cards.py`, bảng `GDP`).
- Sự kiện tháng: dòng Đấu Hồn của bảng 1 và bảng 2 (trọng số 1) chuyển từ danh sách bỏ sang danh sách thưởng.
- Ngự Các bán Đấu hồn giá 15 linh thạch một viên (Ngự Các khóa 150 linh thạch khóa theo tỉ lệ chung), xếp dồn trong hành trang (chủ dự án chốt 27/12/2026). Giá cũ 35 xu (70 linh thạch) theo thương nhân Tài Nguyên Chiến đã bỏ. Server không bày món này ở Ngự Các. Sạp ủy thác của người chơi ảo không bày Đấu hồn [Đ].
- Nghịch Lân chưa có nguồn trong game: server chỉ phát qua sự kiện online cũ.

## 6. Auto

Auto chỉ gọi lệnh công khai (`g.Use`, `g.Attack`, `g.UseGoods`). Chiêu trấn phái chỉ tung khi:

- mục tiêu là boss hay tinh anh;
- đông từ 3 quái trong tầm chiêu;
- sinh lực dưới 50% với chiêu phòng thân (Dịch Cân Kinh, Vạn Tướng Thần Công, Càn Khôn Đại Na Di);
- sát khí đã đủ 10, sắp tràn.

Đang đi tới boss (boss nhiệm vụ đã ra, hay săn boss tự do) thì không tung với quái dọc đường vì đông quái, chỉ còn ba trường hợp kia. Cấu hình "Dùng Đấu hồn khi đánh boss" (`BotCfg.DauHon`, bảng Auto ở Cài đặt) mặc định tắt; bật thì khi đánh boss mà sát khí thiếu cho một lần tung, auto dùng một Đấu hồn trong hành trang. Luật ở `Bot.SkOk`, `Bot.DauHon`.

## 7. Đối thủ máy

- Lôi đài, chiến trường: bộ chiêu không có chiêu trấn phái (`PkKit(..., noSk: true)`, đồng đội chiến trường bỏ chiêu đó).
- Bot giang hồ PK ở map thường hiện thân với 10 ô (`PkMind.Sk`), tung theo sát khí như người chơi, không tích thêm [Đ].
- Bot giang hồ đánh quái và đồng đội tổ đội không tung chiêu trấn phái [Đ]: đồng đội chủ yếu đi phó bản, nơi sát khí bị xóa.
- Boss NPC dùng bộ chiêu của phái (boss sư môn, boss thế giới) không có sát khí; chiêu trấn phái trong bộ chiêu của chúng giữ giãn cách 60 giây như trước [Đ].

## 8. Giao diện

Ô số sát khí như cửa sổ `[Momentum]` của client: máy tính đặt ngay trên thanh chiêu, canh phải theo thanh, cùng hàng nút đổi bộ; màn cảm ứng đặt ở góc trên trái của nút đánh chính. Tooltip "Trị sát khí" như client. Tranh số 1 tới 10 là `\UImage\momentum_number\<n>.spr` (`Tools/Jx2Gen/gen_ui.py` giải ra `Ui/Jx2/sk_<n>`, số 1 tới 5 một khung, 6 tới 9 hai khung, 10 ba khung, 160 ms mỗi khung); chưa giải tranh thì vẽ số bằng chữ HUD (1 tới 5 chữ trắng viền đỏ, 6 tới 9 vàng, 10 nhấp nháy). Số 0 thì ẩn, như client không có tranh số 0. Nút chiêu mờ đi khi thiếu sát khí; bấm thì báo thiếu và ô số chớp đỏ. Bảng Võ công ghi điểm luyện khi chiêu ở cấp 5 tới 9. Câu chữ mới chờ agent thiết kế duyệt ở mục 6 của `giao-dien/hud.md`.

## 9. Lưu

Không tăng `SAVE_V`: mọi thứ nằm ở `c.Mats`, gồm `sk` (trị sát khí), `sk_quai` (bộ đếm 100 quái), `sk_nguoi` (bộ đếm 2 người) và `sk_luyen_<id chiêu>` (điểm luyện). Save đã học chiêu trấn phái trước thay đổi (chưa có khóa `sk`) nhận 10 điểm lúc nạp, như quà sư phụ. `BotCfg` thêm trường `DauHon`; save cũ thiếu trường thì là tắt.

## 10. Chỗ trong code

| Việc | Tệp |
|---|---|
| Số, bảng phó bản, món | `Core/Data/SatKhi.cs` |
| Luật | `Core/Sim/Game.SatKhi.cs` (`Sk`, `SkOn`, `SkBan`, `SkLocked`, `SkOffline`, `SkTick`, `SkSpend`, luyện, Đấu hồn) |
| Tung chiêu | `Game.Combat.cs`: `CanCast` (`sk`, `skban`), `Begin`; hạ quái ở `KillMob`, boss riêng ở `BsmDie`, `LhDie`, `WbFinish`; hạ người ở `PkKilled` |
| Dữ liệu chiêu | `SkillDef.Sk`, `SkillLv.Sk`, `Skills.SetLv("Sk")`; `Tools/Jx2Gen/gen_skills.py` bỏ `ULT_CD`, in `Sk` và bảng từng cấp |
| Auto | `Core/Bot/Bot.cs` (`SkOk`, `DauHon`), `BotConfig.cs` |
| Đối thủ máy | `Game.Pk.Kit.cs` (`PkQiOk`, `PkQiCast`), `Game.Pk.Brain.cs` (`PkKit`), `Game.Duel.cs`, `Game.ChienTruong.Brain.cs`, `Game.GiangHo.Pc.cs`, `Game.GiangHo.PkAi.cs`, `Game.Party.cs`, `Game.BossSuMon.cs`, `Game.WorldBoss.cs` |
| Offline | `Runtime/App.cs` (`Enter`, khoảng game không chạy) |
| Giao diện | `Runtime/UI/HudSatKhi.cs`, `HudLayout.cs`, `App.UseSkillId`, `Panels/SkillsPanel.cs`, `Panels/SettingsPanel.cs` |
| Test | `Tests/EditMode/SatKhiTests.cs` |

## 11. Cân bằng và chỗ chưa chắc

- Sim 64 giờ không đổi vì nhân vật trong sim chỉ tới cấp 41 tới 61, chưa mở chiêu trấn phái ở cấp 80.
- Từ cấp 80, khi đánh quái mỗi giờ tích khoảng 13 tới 20 ô (online 10, hạ quái 2,6 tới 10, boss vài ô), nên chiêu trấn phái chỉ còn khoảng 1,3 tới 3,5 lần mỗi giờ thay cho tối đa 60 lần. Đánh boss, phó bản chậm đi rõ, nhất là phó bản xóa sát khí. Chưa đo bằng sim cấp cao.
- Hai test auto cấp 60, 90 (`AutoSimpleTests.VuKhiChiu8GioLuyenCong`, `DanhVongTests.AutoLamViecDanhVong`) dựa vào chiêu trấn phái mỗi phút nên giờ nạp đầy sát khí mỗi phút trong test.
- Vietnamnet 2009 viết "đánh quái gần bằng cấp độ của mình cũng giúp Trị sát khí tăng lên nhanh hơn"; engine không xét cấp quái ở đoạn đã đọc, game không xét.
- Engine bỏ trừ offline khi nhân vật mang cờ trạng thái 8 (có thể là ủy thác rời mạng hay bày bán); game trừ cả lúc ủy thác theo chủ dự án.
- Đấu hồn trong game không có giãn cách 2 phút hay trần mỗi trận như VNG liên server 2025 (server offline không có).
- Ô số trên màn cảm ứng đặt theo suy đoán, chưa soi trên máy thật hay DevShot.
