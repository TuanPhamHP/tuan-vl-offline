# Nga Mi buff

Chủ dự án giao ngày 30/12/2026: nhân vật chính có thêm một nhân vật Nga Mi Phật gia đi kèm, không hiện thân, để tự buff cho mình như nuôi một tài khoản Nga Mi kiếm trong JX2. Nga Mi có tab riêng ở bảng Nhân vật (trang bị, thuộc tính, tiềm năng), tab võ công riêng ở bảng Võ công, và nút "Nga Mi Phật gia" cạnh nút chế độ PK trên HUD. Bấm nút là nhận ngay mọi chiêu tăng sức Nga Mi đã học. Các lựa chọn dưới đây chủ dự án chốt qua bảy vòng câu hỏi trong ngày 30/12/2026, cộng hai điểm đổi ngày 31/12/2026 (kinh nghiệm theo nhân vật chính, cửa hàng sư môn Nga Mi Phật gia); chỗ agent code tự quyết đánh dấu [Đ] và gom ở mục 8.

Tính năng này khác Nuôi đội (`nuoi-doi.md`, đang dừng): Nga Mi buff không vào tổ đội, không hiện trên map, không có việc chạy nền. Nga Mi vẫn được lưu là một `Char` đầy đủ, nên sau này Nuôi đội có thể dùng lại.

## 1. Đã chốt

| Mục | Quyết định |
| --- | --- |
| Mở | Nhân vật chính đã bái sư thì có tab Nga Mi và nút buff. Lần đầu mở tab thì người chơi đặt tên. Không mất phí. |
| Ra đời | Cấp 10, nữ, Nga Mi nhánh Phật Gia, như vừa bái sư: đòn thường cấp 1, kiếm nhập môn do sư phụ trao đang cầm, mọi điểm tiềm năng chưa cộng. |
| Kinh nghiệm | Đổi ngày 31/12/2026: mọi kinh nghiệm nhân vật chính nhận, từ mọi nguồn (hạ quái, nhiệm vụ, phó bản, vật phẩm, sự kiện, chạy bù), Nga Mi nhận đúng số đó, đã gồm mọi hệ số của nhân vật chính (đồ, Tiên Thảo Lộ, Bạch Câu Hoàn, huyệt Quan Nguyên). Nhân vật chính không bị chia phần. Bản 30/12/2026 tính như Nga Mi tự hạ con quái, nay bỏ. |
| Hệ số kinh nghiệm | Dòng % kinh nghiệm trên đồ Nga Mi không còn tác dụng, vì Nga Mi nhận đúng số của nhân vật chính; tab Thuộc tính của Nga Mi bỏ dòng này. |
| Trần cấp | Nga Mi không vượt cấp nhân vật chính. Đã bằng cấp thì kinh nghiệm tích tới đầy thanh rồi dừng; nhân vật chính lên cấp thì Nga Mi đầy thanh lên theo, rồi nhận thêm đúng số kinh nghiệm vừa làm nhân vật chính lên cấp. |
| Cửa hàng sư môn | Thêm ngày 31/12/2026: Sứ giả môn phái ở mọi thành bán thêm đồ sư môn Nga Mi Phật gia để nhân vật chính phái nào cũng mua cho Nga Mi mặc. Mua bằng tiền, Ma Tinh và điểm sư môn của nhân vật chính như cửa hàng sư môn của phái mình; món vào Túi đồ. |
| Tiền | Nâng chiêu của Nga Mi trừ vào ví của nhân vật chính, không có ví riêng. |
| Võ công | Học và lên cấp ở tab "Võ công (Nga Mi buff)" bằng kinh nghiệm của Nga Mi và tiền chung, cùng điều kiện như người chơi (cấp, chiêu học trước, danh vọng). |
| Danh vọng | Nga Mi thừa hưởng toàn bộ danh vọng của nhân vật chính: danh vọng, điểm sư môn, công trạng, phe. |
| Nút buff | Bấm một lần là nhận ngay mọi chiêu tăng sức đã học; mỗi buff giữ thời gian của chiêu gốc; bấm lại thì làm mới. Hiệu quả và thời gian tính theo đồ, tiềm năng và cấp chiêu của Nga Mi. |
| Chiêu nút buff | Độ Nguyên Quyết, Liên Hoa Tâm Kinh, Lưu Thủy Quyết, Bất Diệt Tâm Pháp, Phật Quang Chiến Khí, Phật Âm Chiến Ý. Tạm không có Phật Quang Phổ Chiếu (chiêu bật tắt). Không có hồi máu, hồi sinh, Vạn Tướng Thần Công, mật tịch. |
| Người nhận | Chỉ nhân vật chính. |
| Nơi dùng | Mọi nơi trừ lôi đài. Lên lôi đài thì buff từ nút Nga Mi bị gỡ. |
| Vũ khí | Nga Mi phải cầm kiếm dùng được (luật chung: không có vũ khí hợp phái thì không thi triển được chiêu). |
| Buff trùng | Hai bản cùng chiêu của hai người tung khác nhau (nút Nga Mi, bot Nga Mi kiếm): giữ bản mạnh hơn, bằng nhau thì giữ bản còn lâu hơn. |
| Ô đồ | 9 ô như nhân vật chính, bỏ thú cưỡi: vũ khí, mão, áo, hạ y, giày, hai trang sức, áo choàng, huy chương. Không có Văn Sức, ngoại trang. |
| Lấy đồ | Từ Túi đồ của nhân vật chính, không có túi riêng; tháo ra thì về Túi đồ. Mặc bằng hai cách: chạm ô ở tab Nga Mi rồi chọn món, hoặc nút "Mặc cho Nga Mi" trên thẻ đồ ở Túi đồ. |
| Độ bền | Đồ Nga Mi không mòn, vì Nga Mi không ra trận. |
| Đồ rơi | Khoảng 1/5 số món rơi khi hạ quái gieo theo Nga Mi Phật gia nữ thay cho nhân vật chính, RNG riêng; cấp theo cấp quái. |
| Tiềm năng | Người chơi tự cộng. Tẩy luôn miễn phí, mọi cấp. |
| Auto | Bật auto thì chỉ tự bấm nút buff khi buff thiếu hay sắp hết; không mặc đồ, cộng tiềm năng, nâng chiêu cho Nga Mi. Đồ Nga Mi trong Túi đồ auto xử như đồ thường (có thể bán, phân giải theo ngưỡng phẩm chất). |
| Tổ đội | Lập đội vẫn luôn có một bot Nga Mi kiếm như cũ. |
| Bot buff | Sửa kèm: buff bot đồng đội, đối thủ lôi đài, PK tung lên mình và người khác nhân thời gian theo dòng kéo dài hỗ trợ trên đồ của người tung, như người chơi tự tung. |

## 2. Lưu

`Char.NgaMi` (save bản 34) là một `Char` đầy đủ, null khi chưa tạo. `V33to34` để trống; `FixNgaMi` chạy mỗi lần nạp và không ném lỗi: dữ liệu không phải object, cấp không phải số hay sai phái thì bỏ (người chơi tạo lại); còn lại sửa nhánh, giới tính, các map con dị dạng, kẹp cấp, bù đủ khóa tiềm năng, bỏ túi và Nga Mi lồng. Lúc dựng `Game`, `NmShape` bù trường thiếu và trả đồ không thuộc 9 ô về Túi đồ.

Id món của Nga Mi lấy theo dãy `C.NextId` của nhân vật chính, nên món tháo về Túi đồ không trùng id.

## 3. Lõi

Lệnh và luật ở `Assets/Game/Core/Sim/Game.NgaMi.cs`, bảng số ở `Assets/Game/Core/Data/NgaMi.cs`, auto ở `Assets/Game/Core/Bot/Bot.NgaMi.cs`.

- Tạo: `NmCreateWhy`, `NmCreate` (tên gộp khoảng trắng, 2 tới 16 ký tự, không trùng tên nhân vật chính).
- Chỉ số: `NmStats` tính `Chars.CalcStats` của Nga Mi, giữ sẵn tới khi đồ, tiềm năng, chiêu, cấp hay danh vọng chung đổi. `NmSync` chép danh vọng, điểm sư môn, công trạng, phe của nhân vật chính sang trước mỗi lần xét.
- Kinh nghiệm: cuối `GainXp` (cả khi nhân vật chính đã cấp tối đa) gọi `NmShare` với số đã nhân hệ số, sau vòng lên cấp để trần cấp của Nga Mi đã theo cấp mới; `GainXp` gọi `NmCatchUp` mỗi lần nhân vật chính lên cấp. Đang Thử võ công thì không chia.
- Cửa hàng sư môn: `NmShopOf(npcId)` là quầy ở Sứ giả môn phái (null khi chưa có Nga Mi, đang Thử võ công, hay nhân vật chính đã là Nga Mi Phật gia), `NmBuyWhy`, `NmBuy`; hàng là ba bậc của phái Nga Mi (`Jx2Shops.SectShop`) bỏ món nhánh Tục gia, cùng bộ 4, bộ 5 nữ của Phật gia đổi Ma Tinh như `SectShopFull`. Lý do và lệnh mua dùng chung `BuyWhy`, `BuyFrom` với cửa hàng của NPC. `NmEnvoy` chọn Sứ giả gần nhất cho nút ở tab Nga Mi.
- Tiềm năng: `NmAddAttr`, `NmAllocRoom`, `NmResetAttrs`.
- Võ công: `NmSkillList`, `NmLearnWhy` (cùng mã với `LearnWhy`), `NmLearnCost`, `NmLearn`.
- Đồ: `NmEquipWhy`, `NmCanEquip`, `NmEquip`, `NmUnequip`; món khóa khi mặc (Kim Xà, `BindOnEquip`) thì khóa như khi nhân vật chính mặc.
- Đồ rơi: trong vòng rơi đồ của `KillMob`, `NmDropRoll` (chỉ gọi RNG khi đã có Nga Mi) chọn món gieo theo Nga Mi, `NmDropItem` dựng món.
- Nút buff: `NmBuffWhy`, `NgaMiBuff(auto)`, `NmNeedBuff` (auto), `NmPreview` (tab Buff). Mỗi buff dựng như người chơi tự tung chiêu đó (`NmMake`): thời gian nhân `ThuongHai.BuffTimeK` theo chỉ số Nga Mi, phần theo tiềm năng qua `BuffAttr` với một người tung tạm mang chỉ số Nga Mi; nguồn `Buff.Src = NgaMi.SRC`.
- Giữ bản mạnh hơn: `AddBuff` gọi `KeepOldBuff` cho tăng sức cùng chiêu của hai người tung khác nhau; cùng người tung thì bản mới đè như cũ.
- Lôi đài: `StartDuel` gọi `NmDuelStrip`; `NmBuffWhy` chặn khi đang đấu.

Sim không có Nga Mi nên mốc sim không đổi.

## 4. Giao diện

- `Runtime/UI/Panels/NgaMiPanel.cs`: tab Nga Mi. Máy tính là bảng riêng mở kèm Túi đồ bên phải, từ tab "Nga Mi" của bảng Nhân vật; tờ (điện thoại) là tab thứ ba của nhóm Nhân vật | Túi đồ | Nga Mi (`GamePanel.SheetGroup`, `PanelHost.OpenSheet`). Chưa có Nga Mi thì ô đặt tên. Có rồi thì lực chiến, 9 ô quanh chân dung 3D nữ riêng (`WorldView.NmPortrait`), cấp, kinh nghiệm, nút "Võ công (Nga Mi buff)", "Cửa hàng sư môn" và "Nga Mi buff", các tab Tiềm năng, Thuộc tính, Buff (buff nút sẽ đặt, đúng số), Danh vọng (của nhân vật chính). Chạm ô thì hiện thẻ món đang mặc (Tháo ra) và các món trong Túi đồ hợp ô; chạm món thì thẻ có nút Mặc cho Nga Mi. Bảng không dựng lại theo mọi lần `g.Rev` đổi (`Sig`), để ô đặt tên không mất chữ.
- `GearUi.Who`: thẻ đồ, ô đồ xét điều kiện mặc, hiệu lực, độ hợp dòng theo nhân vật này thay cho nhân vật chính khi tab Nga Mi dựng.
- `BagPanel`: nút "Mặc cho Nga Mi" ở thẻ đồ khi Nga Mi mặc được món đó.
- `SkillsPanel.NgaMi.cs`: tab "Võ công (Nga Mi buff)" dùng chung lưới và khung chi tiết với tab Võ công (`Who`, `WhyOf`, `CostOf`, `LearnOf`); không có nút Dùng, đặt ô, phím tắt.
- Cửa hàng sư môn Nga Mi Phật gia: `NpcShopPanel.Nm` (đặt cùng `NpcId`) bày quầy kiểu cửa hàng sư môn, điều kiện mặc và món so sánh theo Nga Mi. Hội thoại Sứ giả môn phái có ô "Sư môn Nga Mi" (ấn `phai_ngami`); nút "Cửa hàng sư môn" ở tab Nga Mi mở quầy của Sứ giả gần nhất, xem ở đâu cũng được, mua thì phải đứng gần (Sứ giả ở thành khác thì nút Đi tới là Thần hành). Nhân vật chính là Nga Mi Phật gia thì nút mở cửa hàng sư môn của chính mình.
- `HudTop.cs`: nút "Nga Mi Phật gia" ngay sau nút PK, ấn phái Nga Mi dựng từ client JX2 (`phai_ngami`), ẩn khi chưa bái sư, mờ khi chưa bấm được (lý do ở tooltip, và báo bằng toast khi bấm).

Soi hình bằng DevShot `-lk-panel ngami0,ngami,ngami+,ngami_buff,ngami_stat,skills_nm,bag_nm,shop-nm:jx100_23` (máy tính thêm `-lk-desk -lk-res 1600x900 -lk-dpr 1`), cảnh dựng ở `DevShot.NmSeed`.

## 5. Test

`Assets/Game/Tests/EditMode/NgaMiTests.cs`: tạo Nga Mi như vừa bái sư, ghi và nạp bản 34 kể cả dữ liệu dị dạng, kinh nghiệm mọi nguồn bằng nhân vật chính mà nhân vật chính không bị chia (kể cả cấp tối đa, không chia lúc Thử võ công), trần cấp và tích đầy thanh, tiềm năng cộng tay và tẩy miễn phí, võ công bằng kinh nghiệm Nga Mi và tiền chung với cổng danh vọng, mặc tháo đồ từ Túi đồ, nút buff theo đồ, tiềm năng, cấp chiêu, giữ bản mạnh hơn, lôi đài, auto chỉ bấm nút, đồ rơi gieo theo Nga Mi, cửa hàng sư môn Nga Mi Phật gia ở Sứ giả. `PartyTests.BuffBotNhanThoiGianTheoDoNguoiTung` cho phần sửa buff của bot. `SaveTests` giữ mốc bản 34.

## 6. Ảnh hưởng tới hệ có sẵn

- Đồ rơi: khi đã có Nga Mi, khoảng 1/5 món rơi là đồ Nga Mi thay cho đồ của nhân vật chính, nên nhân vật chính nhận ít đồ hợp mình hơn một chút. Tổng số món rơi giữ nguyên.
- Buff trùng: luật giữ bản mạnh hơn áp cho mọi tăng sức cùng chiêu từ hai người tung khác nhau, không chỉ nút Nga Mi.
- Thời gian buff của bot, đối thủ lôi đài, PK giờ nhân dòng kéo dài hỗ trợ trên đồ của chúng.

- Sửa ngày 31/12/2026 (chủ dự án báo buff khác mô tả chiêu): Bất Diệt Tâm Pháp tăng giới hạn sinh lực 14% → 39% theo cấp, cộng 0,05% mỗi điểm Gân cốt, trần 90% (`Buff.HpMaxP`, `Game.HpBuffSync`), thay cho giảm sát thương quy đổi; Lưu Thủy Quyết có phần tốc chạy theo Gân cốt (trần 80%); Độ Nguyên Quyết, Phật Quang Chiến Khí, Phật Âm Chiến Ý lấy hệ số theo tiềm năng đúng từng cấp; tốc đánh, tốc xuất chiêu, lực đánh, tốc chạy, giới hạn sinh lực theo tiềm năng bỏ phần lẻ dưới 1% như mô tả JX2. Áp cho mọi người tung chiêu đó (người chơi, bot đồng đội, đấu thủ, người chơi ảo), không riêng nút Nga Mi. Test `NgaMiTests.BuffKhopMoTaChieu`, `BatDietTangGioiHanSinhLuc`.

## 7. Chưa làm, để vòng sau

- Phật Quang Phổ Chiếu, Vạn Tướng Thần Công (trấn phái), mật tịch Như Ý Kim Đỉnh trên nút buff.
- Nga Mi trùng sinh, kinh mạch, Văn Sức, đá quý, thú cưỡi.

## 8. Chỗ agent code tự quyết [Đ]

- Phật Quang Phổ Chiếu, Vạn Tướng Thần Công vẫn học được ở tab võ công của Nga Mi, vì Phật Quang Chiến Khí và Phật Âm Chiến Ý cần Phổ Chiếu cấp 5; chiêu trấn phái dừng ở cấp luyện bằng số lần tung vì Nga Mi không ra trận.
- Nút luôn hiện sau khi bái sư; chưa có Nga Mi thì bấm sẽ mở tab Nga Mi để đặt tên.
- Độ Nguyên Quyết mất khi di chuyển hay ra đòn (`MoveDel`, `AtkDel` như JX2), nên auto không bấm lại chỉ vì chiêu này; mỗi lần bấm vì buff khác thì nó vẫn được đặt lại.
- Auto bấm lại khi một buff Nga Mi còn dưới 20% thời gian (ít nhất 3 giây), như bot Nga Mi kiếm làm mới buff; xét mỗi giây.
- Auto bấm nút không ghi nhật ký, không dựng hiệu ứng; bấm tay thì ghi một dòng nhật ký và dựng hình của chiêu buff cao nhất đã học trên người.
- Nhân vật chính trùng sinh thì Nga Mi giữ cấp, chỉ ngừng nhận kinh nghiệm khi cao hơn nhân vật chính.
- Nga Mi chỉ nhận phần kinh nghiệm nhân vật chính được cộng; kinh nghiệm nhân vật chính mất khi chết, tiêu khi nâng chiêu, đột phá kinh mạch, Thái Dịch hay được trả lại khi hạ chiêu trấn phái không đổi kinh nghiệm của Nga Mi. Nút thử "Cấp 60, đủ danh vọng, chiêu tối đa" ở Cài đặt đi qua `GainXp` nên cũng đưa Nga Mi lên theo.
- Cửa hàng sư môn Nga Mi bày ở Sứ giả môn phái như cửa hàng sư môn của mình; không bày ở Tiếp dẫn sư môn mật thất, Thần Binh Các, cửa hàng Cổ Linh Thạch (các quầy đó vẫn theo phái của nhân vật chính).
- Ô ở hội thoại Sứ giả ghi "Sư môn Nga Mi" cho vừa một dòng, tên quầy ghi đủ "Sư môn Nga Mi Phật gia".
- Lúc Thử võ công thì tab Nga Mi và nút buff ẩn.
- Tên Nga Mi theo luật màn tạo nhân vật (2 tới 16 ký tự) và không được trùng tên nhân vật chính.

## 9. Buff Nga Mi cho bot chiến trường (31/12/2026)

Chủ dự án chốt ngày 31/12/2026 qua AskUserQuestion: bot chiến trường cả phe ta lẫn phe địch có buff Nga Mi, mạnh yếu theo hạng của bot; bot PK giang hồ (đồ sát, PK tự do) và lôi đài không có. Code ở `Assets/Game/Core/Sim/Game.ChienTruong.NgaMi.cs`, test `ChienTruongNgaMiTests`.

- Bot có bộ não chung (nhánh không trống) nhận các chiêu trong `NgaMi.BUFFS` như một Nga Mi Phật gia nữ cùng cấp, cùng hạng đồ với bot đó buff cho nó (`Chars.BuildFighter`, cùng số lần trùng sinh với bot; bot chiến trường trùng sinh bằng người chơi). Nga Mi dựng một lần cho mỗi bộ cấp, trùng sinh, hạng rồi dùng chung. Buff tính như nút Nga Mi (`NmMake`): thời gian theo dòng kéo dài hỗ trợ trên đồ, phần theo tiềm năng, cấp chiêu của Nga Mi đó.
- Đặt lúc vào trận và mỗi lần hồi sinh (`BfBrainLife`); đang đầy máu thì giữ đầy theo giới hạn sinh lực mới của Bất Diệt Tâm Pháp. Mỗi `NgaMi.AUTO_EVERY` giây, thiếu một buff hay bản Nga Mi còn dưới `NgaMi.REFRESH` phần thời gian thì đặt lại cả bộ như auto của người chơi; Độ Nguyên Quyết (mất khi di chuyển, ra đòn) không tính.
- Nguồn `NgaMi.BOT_SRC`, khác nguồn của nút Nga Mi. Bot Nga Mi Phật gia thật của phe ta vẫn tung buff cho người chơi và đồng đội như cũ; hai bản cùng chiêu thì giữ bản mạnh hơn (`AddBuff`, `KeepOldBuff`).
- Đo ngày 31/12/2026 (`BfNmPreview`): cấp 80 hạng 0 có Lưu Thủy +41% tốc chạy, Bất Diệt +51% giới hạn sinh lực, Phật Quang Chiến Khí, Phật Âm Chiến Ý mỗi chiêu +27% lực đánh, giữ 300 giây; hạng 2 là +47%, +57%, +28%, giữ 510 giây. Cấp 99 hạng 0 là +44%, +54%, +27%, 300 giây; hạng 2 là +61%, +71%, +35%, khoảng 620 giây.
- [Đ] Bot nhánh trống (dựng kiểu cũ, không có bộ não) không có buff Nga Mi.

