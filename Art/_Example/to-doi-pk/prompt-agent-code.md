# Prompt cho agent code: tranh phó bản, HUD hết đè, bảng Tổ Đội, bảng Chiến Đấu

Repo Unity `tuan-vl-offline`. Kéo `main` về, chạy `git lfs pull`, rồi đọc:

- `docs/thiet-ke/giao-dien/to-doi.md` (HUD, bảng Trò Chuyện, bảng Tổ Đội)
- `docs/thiet-ke/giao-dien/chien-dau-pk.md` (bảng PK, icon)
- `docs/thiet-ke/giao-dien/the-gioi.md` mục 7 và 8b (tranh đầu, lời dẫn phó bản)
- Mockup: `Art/_Example/to-doi-pk/mockup/*.jpg`, `Art/_Example/the-gioi/mockup/pho-ban.jpg`

Lập kế hoạch ngắn chờ duyệt, rồi làm theo các đợt dưới đây, mỗi đợt một commit. Không đổi luật, số liệu. Chỗ nào phải lệch thiết kế thì báo lại. Số trong mockup là ví dụ, mọi số trong giao diện đọc từ dữ liệu.

## Đợt 1. Tranh đầu năm phó bản

1. Chép `Art/_Example/the-gioi/tranh/pb_{vkt,dhc,tnt,ls,yenvan}.png` vào cùng thư mục Resources và cùng cách nhập với ba tranh đầu `boss`, `tang_kiem`, `chien_truong`. Không chép `pb_yenvan_2`.
2. `QuestsPanel.HoatDong.cs`: chỗ `pb ? Banner(PbName(PbId(i)), null, 0, …)` đổi sang tranh `"pb_" + PbId(i)` kèm neo dọc: vkt 16, dhc 32, tnt 8, ls 22, yenvan 13. Dải đầu dùng đủ chiều cao.
3. `QuestsPanel.PhoBan.cs`, `PbIntro`: thay năm lời dẫn theo bảng mục 8b.

## Đợt 2. HUD hết đè nhau

1. Bỏ `partyBox` nổi trong `HudParty.cs`. Thêm tab "Tổ đội {n}" vào bảng theo dõi (cạnh Nhiệm vụ, Truy nã) và dải thu gọn ở hai tab kia, theo `to-doi.md` mục 2.
2. `HudLayout.cs`, `Layout()`: xếp lại theo bảng ở mục 3. Màn dọc: mặc định không hiện icon nào, nút ☰ (có chấm đỏ gộp) hiện 11 icon 6 cột nổi thẳng trên khung chơi, không nền, không viền; lúc mở thì ẩn bảng theo dõi; bấm ra ngoài hoặc chọn icon thì thu lại; bảng theo dõi mặc định thu còn một dòng và dải đội; minimap 90 × 78 điểm CSS; khung mục tiêu cạnh nút ☰. Màn ngang: thêm nút ☰ cạnh minimap để thu gọn hàng 7 icon, mặc định mở, nhớ lựa chọn. Tính vị trí từ chiều cao thật của phần đứng trên, không đặt cứng phần trăm.
3. Hộp boss thế giới (`HudWorldBoss`), boss sư môn (`HudBossSuMon`), phó bản (`HudDungeon` và các hộp dùng chung `dunBox`), chiến trường: ở màn dọc xếp chồng thành một cột dưới bảng theo dõi.
4. HUD luôn vẽ dưới bảng đang mở.

## Đợt 2b. Phần dưới màn cảm ứng và bảng Trò Chuyện

Theo `to-doi.md` mục 3b, 3c. Việc 1, 2 áp cho màn cảm ứng dọc và ngang. Việc 3 tới 6 chỉ áp cho màn dọc: điện thoại xoay ngang giữ khung chat đang chạy (tranh, bề ngang, chỗ, `castBox`), chỉ đổi hàng tab theo việc 0, không nới khung ra khi hai ô bình rời đi. Sửa thêm `botTxt`: đang đè lên dòng tin đầu, phải đứng hẳn trên mép khung, cách 6 điểm CSS, kể cả khi khung kéo giãn hoặc có thanh tụ chiêu. Máy tính giữ như cũ. Xoay máy phải đổi qua lại đúng giữa hai cách.

0. Bốn kênh chat trên một hàng, áp cho **mọi cỡ màn kể cả máy tính**, theo mục 3d. `CHAT_TABS` còn Tổng hợp, Thế giới, Mật, Hệ thống; `Pass()` sửa theo: tab Thế giới nhận thêm `rb` và `Combat(tone)`, Mật thành số 2, Hệ thống thành số 3. Nhãn kênh (`Chan`) giữ như cũ và hiện thêm ở tab Thế giới, cả khung HUD lẫn `ChatLines`. `logHead` bỏ `Wrap.Wrap`, tab co đều khi thiếu chỗ, `logFold` cao bằng tab. Rà mọi chỗ dùng số thứ tự tab cũ.
1. `qHp`, `qMp` rời chỗ cũ (`quick`), đặt theo góc và bán kính ở mục 3b, cùng tâm với cụm chiêu, tính cùng chỗ với nút khinh công trong `Layout()` để co giãn theo cụm. Chạm, giữ, viền phẩm cấp, số lượng giữ nguyên.
2. Joystick (`stickBase` và núm) nhân 1,1, kèm bán kính kéo và vùng chạm. Giữ mép trái, mép dưới.
3. Màn dọc không hiện `logWrap` (gồm `chatBar`, `chatChips`, `emoBox`, `logLine`). Hai thứ đang sống nhờ `logWrap` phải dời ra trước: `castBox` (`HudCast.cs` chèn vào đầu `logWrap`) ra giữa màn dưới chân nhân vật, `botTxt` (`PlaceBotTxt` đo chiều cao `logWrap`) sang cạnh icon chat. `ChatFrame` vẫn phải chạy để có Toast hỏi mua.
4. Icon chat: tranh `tro_chuyen` (tệp có sẵn ở `Icons/Hud`), đế `de_icon`, bấm gọi `OpenChat()`. Số tin Mật chưa đọc: chưa thấy có bộ đếm trong code, nếu đúng vậy thì đếm ở phía giao diện, không ghi vào save.
5. `ChatPanel.cs`: thêm cách bày toàn màn hình cho màn dọc theo mục 3c, dùng lại phần lọc tab, hỏi mua, kênh, biểu cảm đang có. Chuyển `CHIPS` từ `HudChat.cs` ra chỗ dùng chung cho cả hai nơi.
6. Bàn phím ảo: hàng nhập đứng trên bàn phím ở cả bản web trên iPhone (Safari và bản cài PWA). Chỗ này chưa kiểm được ở thiết kế, làm xong báo lại kết quả trên máy thật.

## Đợt 3. Bảng Tổ Đội

1. Bảng mới ba tab theo `to-doi.md` mục 4, dùng lại khung, tab, nút vàng của bảng Thế Giới.
2. Lõi (`Game.Party.cs`): cần lệnh công khai để kích một đồng đội theo id Actor (hiện `Kick(name)` là private) và để mời một người khi giang hồ đang tắt (hiện `Invite` private, `GhInvite` chỉ chạy khi giang hồ bật). Giao diện chỉ gọi lệnh công khai. Giải tán dùng `Disband()`, lập nhanh dùng `FormParty(n, dest, tier)`; đã có đội thì gọi thêm chứ không thay người cũ, nếu `FormParty` không làm vậy thì báo lại trước khi sửa.
3. Lý do không mời được lấy theo cùng điều kiện với `GhInviteWhy`, rút thành nhãn ngắn ở mục 4b.
4. Chip "Lập đội" ở lệnh nhanh và nút "Mời đội" ở bảng Hảo hữu giữ nguyên; chip mở bảng ở tab Lập nhanh.
5. Thêm test cho kích đúng người và cho lập nhanh khi đã có đội.

## Đợt 4. Bảng Chiến Đấu

1. Icon 128 đã có trong `Icons/Hud` (Unity sẽ sinh `.meta`, commit kèm, kiểm kiểu nhập giống `cho.png`). `HudTop.UpdatePk` và `IconArt.HUD`: ba phe dùng `pk_chien1`, `pk_chien2`, `pk_chien3` thay `pk_chien`, rồi xóa `pk_chien.png`.
2. `PkPanel.cs`: dựng lại theo `chien-dau-pk.md` mục 2, câu chữ mục 3. Bật Đồ sát hỏi lại ở chân bảng.

## Kiểm tra

- Build không lỗi, test xanh. Không đụng combat nên không cần chạy lại mốc sim, trừ khi đợt 3 đổi `FormParty`.
- DevShot ở bốn cỡ: 440 × 956, 390 × 844, 956 × 440, 1600 × 900. Mỗi cỡ chụp: không đội; đội 5; đội 8 có người gục; đang khóa mục tiêu; có hộp boss; trong phó bản; ☰ mở và đóng; đang tụ chiêu; bảng Trò Chuyện mở (tab Tổng hợp, tab Mật, có lời hỏi mua). Màn dọc lúc thu gọn, phần HUD phía trên cao không quá 150 điểm CSS dưới vùng an toàn (chưa kể hộp boss, phó bản). Thêm một kiểm tra tự động: lấy `worldBound` của mọi phần HUD đang hiện, không cặp nào giao nhau quá 1 điểm.
- Bảng Tổ Đội: mời, kích (Thôi và Kích thật), giải tán, lập nhanh từ 0 người và từ 4 người. Bảng PK: 0 điểm, 2 điểm, 6 điểm, Tân Thủ.
- Cập nhật trạng thái trong hai tài liệu và mục 10 của `the-gioi.md`; chỗ lệch thiết kế thì ghi lại.
- Tuân thủ mục "RAM và tiến trình ngầm" của `CLAUDE.md`.
