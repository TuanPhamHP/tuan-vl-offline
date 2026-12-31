# Prompt cho agent thiết kế: việc tồn ngày 27/12/2026 (màn chọn nhân vật, tab con bảng Thế Giới, chữ và tranh của các hệ mới)

Viết ngày 27/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Ngày 27/12/2026, agent code đã làm xong luật và số liệu của nhiều hệ theo server JX2: Tàng Kiếm theo luật rơi mới, Ma Đao Thạch, Sát khí, lô lặt vặt nhóm B, thẻ Phong Hoa trong Tủ áo, Thế Lực Ba Phe cùng trang sức Hào Hiệp, hoạt động thế lực ngoài thành, thẻ Thế Lực ở tab Hoạt động, Linh Thạch Bát Quái, auto riêng cho việc sư môn và màn chọn nhân vật làm theo JX2. Phần chữ hiển thị và một số tranh vẫn là bản tạm agent code tự viết, đã ghi vào mục "Chưa chốt" của các tệp thiết kế. Việc của bạn là thay phần tạm đó, đề xuất để chủ dự án duyệt. Danh sách dưới đây xếp việc gấp trước.

## Quy tắc chung

- **Đọc trước** `docs/thiet-ke/giao-dien/README.md` (token, component, giọng chữ) và tệp mảng ghi ở từng việc. Chữ hiển thị phải khớp lore và giọng ở mục 1 của `docs/thiet-ke/the-gioi.md`: kiếm hiệp là gốc, không chữ tiếng Anh trong game.
- **Tranh ưu tiên lấy từ client JX2.** Client đã bung ở `~/personal/jx2-assets` (thư mục `ui`, `spr`, `image`, `settings`; bảng món ở `settings/item/other.txt`). Thứ gì client có (tranh món, nút, tấm, nền, icon) thì dùng của client; tranh vẽ mới chỉ dùng khi client không có hay không dùng được, ví dụ tranh có chữ Hán. Muốn thay thứ client đã có thì hỏi chủ dự án trước. Khi nói "client không có" thì ghi rõ đã tra ở đâu.
- **Tên và lời dẫn.** Món JX2 giữ tên server theo quyết định chuyển sang luật JX2 của chủ dự án; hệ Bát Quái chủ dự án đã chốt giữ tên server, không đặt tên vui. Chỗ nào bạn phải tự đặt tên mới (món chưa có tên trong client) thì theo `trang-bi.md` mục 5: tên riêng và một dòng lời dẫn vui về xuất xứ, rồi hỏi chủ dự án có áp vào hệ đó không.
- **Nút.** Nút kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon; không làm hộp chữ phẳng. Nút tranh lớn dùng nút vàng mây cuộn của game (`UiArt.Gold`) hay nút tranh của client.
- **Không có hiệu ứng lửa hay lóe sáng chạy quanh khung giao diện** (chủ dự án bỏ hẳn ngày 26/12/2026).
- **Không đổi luật, số thưởng, giờ mở, số lượt.** Chữ trong `{ }` là số đọc từ dữ liệu, giữ chỗ khi viết lại. Số có dấu chấm ngăn hàng nghìn ("5.000").
- **Bốn cỡ màn**, điện thoại trước: điện thoại ngang, cầm dọc, màn 16:9 nhỏ, máy tính.
- **Duyệt.** Điểm cần chủ dự án quyết thì hỏi gọn, tối đa bốn câu một lượt; chỉ dựng trang artifact khi chủ dự án yêu cầu.
- **Ảnh chụp.** Màn chọn nhân vật đã có ảnh ở `Art/_Example/chon-nhan-vat/`. Các việc khác ghi tên cảnh DevShot (`Tools/WebBuild/unity-bw.sh … -lk-hud <tệp.png> -lk-panel <cảnh>`); DevShot chạy bản HEAD của cây chung trên bản sao `LacKiem-b`. Cần ảnh mà chưa có cảnh thì nhờ chủ dự án hay agent code chụp. Chạy Unity thì theo mục "RAM và tiến trình ngầm" của `CLAUDE.md`.

## Đầu ra

- Ghi thiết kế vào tệp mảng tương ứng trong `docs/thiet-ke/giao-dien/` (mỗi việc ghi tệp đích). Việc nào xong thì chuyển khỏi mục "Chưa chốt".
- Ảnh mẫu, mockup, tranh mới vào `Art/_Example/<mảng>/`.
- Mở PR vào `main`, rồi viết prompt cho agent code (mục cuối).

## Danh sách việc

### 1. Màn chọn nhân vật (gấp)

- **Chỗ trong game:** `Assets/Game/Runtime/UI/CharSelect.cs` (commit ba27987). Màn hiện ngay khi mở game, có năm ô nhân vật (`SaveStore.SLOTS`); ô trống thì vào màn tạo nhân vật.
- **Ảnh hiện tại** (chụp bằng DevShot, cỡ màn điện thoại 2682 × 1320): `Art/_Example/chon-nhan-vat/chonnv_ngang.png` (màn ngang), `chonnv_doc.png` (cầm dọc), `chonnv_dongbo.png` (hộp Đồng bộ mở). Ba nhân vật giả: Lạc Phong cấp 87 Võ Đang, Mộ Dung Tiểu Mai cấp 54 Nga Mi, Thiết Ngưu cấp 9 Tân Thủ; ô 2 và ô 5 trống. Chụp lại bằng `-lk-charsel <tệp.png> [-lk-res 2682x1320] [-lk-charsel-sync chua|co|tat] [-lk-desk]`, ra `<tệp>_ngang.png`, `_doc.png`, `_dongbo.png`.
- **Bố cục hiện tại.** Theo cửa sổ `[SelRole]` của client (`ui/fb1b47c4.txt`): tranh nền đền đá phủ cả màn; nhân vật đang chọn đứng giữa bằng hình 3D, kéo ngang để xoay (ô chỉ có trên server, hay save hỏng, thì hiện bóng người vẽ tay); dưới chân là bảng tên (tên, cấp, phái theo màu phái, nơi lưu) và nút Bắt đầu. Màn ngang: tấm "Chọn nhân vật" đứng sát mép phải, dưới tấm là hai nút Tạo mới nhân vật, Xóa nhân vật; tên game và nút Đồng bộ ở góc trái trên. Màn dọc: tên game và nút Đồng bộ ở thanh trên, tấm chọn giãn ngang dưới nhân vật, mỗi ô một hàng, hàng hai nút, nút Bắt đầu ở đáy cho ngón cái. Đăng nhập đồng bộ nằm trong hộp riêng mở bằng nút Đồng bộ, tự mở khi máy chưa có nhân vật nào. Xóa phải bấm hai lần.
- **Tranh client đang dùng** (`Assets/Game/Art/Ui/Resources/Ui/Jx2/`, cắt bằng `Tools/Jx2Gen/gen_ui.py`): `cs_bg` nền đền đá, `cs_panel` tấm chọn (giãn cho năm ô), `cs_slot` ô, `cs_title` chữ "Chọn nhân vật", `cs_ring` khung ô đang chọn (tranh 选中光圈 kéo chín mảnh), `cs_ok` Bắt đầu, `cs_new` Tạo mới nhân vật, `cs_del` Xóa nhân vật, `cs_back` Trở lại, `cs_tip` tấm dùng cho bảng tên và hộp Đồng bộ, `cs_input` ô nhập. Bốn nút và tiêu đề là tranh có chữ của client nên giữ nguyên chữ. Nút "Đồng bộ", "Đăng nhập", "Tải lại danh sách" là nút vàng của game. Tên game "Lạc Hà Kiếm Ký" là chữ vẽ bằng code.
- **Chữ hiện tại** agent code tự viết (cũng ghi ở `nhan-vat.md` mục 10 điểm 10):
  - Ô của tấm chọn: "Ô trống"; dòng cấp và phái "Cấp {87} · {Võ Đang}"; nơi lưu viết ngắn "Trong máy và trên server", "Chỉ trong máy này", "Chỉ trên server"; màn dọc thêm "Lưu {21:40 27/12}".
  - Bảng tên dưới chân, ô có nhân vật: "Trong máy (lưu {hh:mm dd/MM}) và trên server (lưu {…} trên {tên máy})", "Chỉ trong máy này, lưu {…}", "Trên server, lưu {…} trên {tên máy}: vào là lấy về máy này". Ô trống: "Ô trống", "Ô {2} chưa có nhân vật", "Bấm Tạo mới nhân vật để bước vào giang hồ."
  - Bấm Xóa lần đầu: "Bấm Xóa nhân vật lần nữa để xóa {Lạc Phong}" và đuôi ", xóa cả bản trên server." khi có bản trên server.
  - Nút "Đồng bộ", gợi ý khi rê chuột "Đăng nhập đồng bộ để lấy nhân vật từ máy khác"; dòng trạng thái cạnh nút: "Chưa đăng nhập đồng bộ", "Tài khoản {thieuhiep} trên {Máy tính}", "Tài khoản {thieuhiep}, đang tải danh sách…", "Tài khoản {thieuhiep}, chưa lấy được danh sách".
  - Hộp Đồng bộ: tiêu đề "Đồng bộ nhân vật"; chưa đăng nhập: "Chưa đăng nhập đồng bộ: nhân vật chỉ nằm trong máy này." và "Đăng nhập để lấy nhân vật từ máy khác về đây. Nhân vật chỉ có trên server sẽ hiện trong tấm chọn, bấm Bắt đầu là lấy về máy này."; nhãn ô nhập "Tên tài khoản", "Mật khẩu", "Tên máy này"; lỗi "Nhập tên tài khoản và mật khẩu."; nút "Đăng nhập" (lúc chờ "Đang đăng nhập…"). Đã đăng nhập: "Đồng bộ: tài khoản {thieuhiep} trên {Máy tính}.", "Đang tải danh sách nhân vật trên server…", "Chưa lấy được danh sách trên server.", "Trên server có {2} nhân vật. Ô chỉ có trên server thì bấm Bắt đầu là lấy về máy này."; nút "Tải lại danh sách" (lúc chờ "Đang tải…").
  - Tên dự phòng khi ô lưu thiếu tên: "Thiếu hiệp".
- **Agent code thấy khi soi ảnh**, bạn xem và quyết:
  - Ô đang chọn phủ kín màu xanh lá đặc (tranh 选中光圈 vốn là vòng sáng, kéo chín mảnh thành khối), nên chữ cấp, phái màu xanh lam và dòng nơi lưu trên đó khó đọc.
  - Hộp Đồng bộ trong suốt: nhân vật và thanh kiếm lộ ra sau chữ, hộp đè lên bảng tên. Hai nút trong hộp khác kiểu nhau (nút vàng nhỏ "Đăng nhập" cạnh nút client "Trở lại").
  - Màn dọc còn nhiều chỗ trống phía trên nhân vật, tấm chọn thừa một khoảng dưới ô 5.
  - Chữ "server" là tiếng Anh; README cấm chữ tiếng Anh trong game, trong khi thẻ Phong Hoa đã viết "máy chủ".
  - Nút Đồng bộ ở màn ngang nhỏ, nằm sát tên game.
- **Cần làm:** duyệt lại màn theo JX2, viết lại toàn bộ chữ tự đặt ở trên, chỉnh bố cục ngang và dọc nếu cần (khung ô đang chọn, hộp Đồng bộ, chỗ nút Đồng bộ, khoảng trống màn dọc), đề xuất cho màn máy tính (`-lk-desk`).
- **Giữ:** bốn nút và tiêu đề tranh client; nhân vật 3D đứng giữa, kéo ngang để xoay; Xóa bấm hai lần; năm ô.
- **Ràng buộc:** ở màn ngang tấm chọn rộng 148 đơn vị tranh client nhân tỉ lệ, mỗi ô ba dòng, nên dòng nơi lưu phải ngắn; tên nhân vật có thể bốn chữ ("Mộ Dung Tiểu Mai"); một ô có thể chỉ nằm trên server.
- **Tệp đích:** đề xuất tệp mảng mới `docs/thiet-ke/giao-dien/chon-nhan-vat.md` (thêm một dòng vào bảng tệp của README) và chuyển điểm 10 của `nhan-vat.md` sang đó; ảnh và mockup vào `Art/_Example/chon-nhan-vat/`.

### 2. Tab con của tab Hoạt động trên điện thoại (gấp)

- **Chỗ trong game:** bảng Thế Giới, tab Hoạt động, cột tab con (`Assets/Game/Runtime/UI/Panels/QuestsPanel.cs`, hàm `SubBar`, mảng tên `HD_SUBS`, cỡ khung `D_DESK`, `D_LAND`, `D_PORT`).
- **Hiện trạng.** Lúc chủ dự án giao việc, tab Hoạt động có 15 tab con; sau đó phiên khác thêm Thông Thiên Đỉnh và Thái Hư nên nay là **17**: "Boss thế giới", "Tàng Kiếm", "Chiến trường", "Vạn Kiếm Trũng", "Địa Huyền Cung", "Thái Nhất Tháp", "Lương Sơn", "Kiếm Đãng", "Boss sư môn", "Lan Hoa, Anh Tử", "Ngôi Sao, Bảo Hạp", "Mật thất sư môn", "Sát Thủ Đường", "Hoàng Kim", "Thế Lực", "Thông Thiên Đỉnh", "Thái Hư". Số này còn tăng, vì quy tắc 8 của `CLAUDE.md` buộc mọi phó bản có thẻ ở tab Hoạt động.
- **Agent code tạm làm:** cột tab con cao quá khung từ tab thứ mười hai, nên `SubBar` thu cao nút và khoảng cách cùng tỉ lệ cho vừa. Kết quả với 17 tab:
  - Điện thoại ngang (bảng 800 × 430 điểm trên màn 1055 × 487): cột trái rộng 112, nút chỉ còn cao 19, cách nhau 2, chữ 12 (lúc 15 tab là 21 và 3). Ngón tay bấm rất dễ trượt.
  - Máy tính (bảng 1180 × 692): nút cao 29, cách 6, thay cho 48 và 10 của thiết kế gốc.
  - Cầm dọc: bốn nút một hàng, nay thành năm hàng, mỗi nút cao 36, đẩy phần thân xuống.
- **Mục 8b của `the-gioi.md`** ghi "Thiết kế giữ cách xếp này" cho tám tab con; cách đó không còn đúng.
- **Cần làm:** thiết kế lại cách xếp tab con cho ngón tay, đủ ba cỡ màn, chịu được số tab còn tăng. Một vài hướng để cân nhắc: nhóm hai cấp (ví dụ Boss, Phó bản, Hằng ngày, Thế lực), cột cuộn với nút đủ cao, lưới ô icon có chữ nhỏ, hàng ngang cuộn ở màn dọc. Kèm tên hiện ngắn cho tab con nếu cần (tên dài nhất hiện là "Ngôi Sao, Bảo Hạp", "Lan Hoa, Anh Tử", "Thông Thiên Đỉnh", "Mật thất sư môn"); tên hiện của hai tab Thông Thiên Đỉnh, Thái Hư cũng đang chờ bạn đặt (`the-gioi.md` mục 8).
- **Ràng buộc:** mỗi tab con có chấm đỏ riêng (`HdSubDot`), chấm nhô ra góc trên phải, không đè chữ; bảng nhớ tab đang xem trong phiên; chân bảng (câu tình trạng và nút Tới nơi) đứng yên; vùng chạm nên từ khoảng 40 điểm; ở màn ngang, cột tab con chỉ có khoảng 370 điểm chiều cao dưới thanh tiêu đề và rộng 112.
- **Soi:** `-lk-panel thegioi_tl` (tab con cuối danh sách cũ), các cảnh `thegioi_*` khác ở `the-gioi.md` mục 10; mockup cũ ở `Art/_Example/the-gioi/mockup/`.
- **Tệp đích:** `the-gioi.md` (mục 1 bảng cỡ và mục 8b).

### 3. Thẻ Thế Lực ở tab Hoạt động

- **Chỗ trong game:** tab con thứ mười lăm "Thế Lực" (`QuestsPanel.TheLuc.cs`: `TL_NAME`, `TL_ART`, `TL_ANCHOR`, lời dẫn `TlIntro`). Luật ở `docs/thiet-ke/the-luc-ba-phe.md` mục 10.
- **Soi:** `-lk-panel thegioi_tl` (đã vào Đại Lý, cống hiến đủ mức thấp nhất chưa lĩnh), `thegioi_tl0` (chưa vào thế lực), `thegioi_tlqd` (Quân Đoàn đang ra).
- **Tranh đang mượn:** tranh đầu mượn tranh Chiến trường (`chien_truong`, neo dọc 30% cho khác thẻ Chiến trường); ô quà "Độ cống hiến thế lực" mượn tranh Công trạng (`cong_trang`).
- **Chữ hiện tại** (bảng ở `the-gioi.md` mục 8, trích nguyên):
  - Lời dẫn: "Đại Lý, Thổ Phồn, Tây Hạ cùng đánh Thiên Âm Giáo, rảnh tay thì quay sang đánh nhau. Vào một phe rồi thì ngày nào cũng có việc: sang đất phe kia hỏi Người Truyền Đạo để đoạt Kim Cang Kinh, tối {21:15} kéo nhau đi đánh hay giữ Quân Đoàn. Làm nhiều thì độ cống hiến lên, cuối tuần về lĩnh thưởng; danh vọng thế lực càng cao thì tiệm của phe càng bày nhiều hàng."
  - Nhãn trên tranh: "Quân Đoàn · còn {mm:ss}", "Quân Đoàn {21:15}", "Chưa vào thế lực".
  - Câu tình trạng: "Cần trùng sinh {5} cấp {90} và đã vào lưu phái, đang trùng sinh {r} cấp {l}.", "Đủ cấp rồi, chỉ thiếu lưu phái. Bái sư xong hãy tới Đại Lý phủ.", "Đủ điều kiện. Tới {Đại Lý phủ} chọn một thế lực: {ba NPC}.", "Quân Đoàn đang ở {bản đồ}, giữ {chủ tướng} tới khi tan, còn {mm:ss}.", "Quân Đoàn đang ở {bản đồ}, hạ {chủ tướng} trước khi tan, còn {mm:ss}.", "Đủ {3} Kim Cang Kinh, về gặp {người giao việc} ở {bản đồ}.", "{Kim Cang Kinh 1/3 ở …, hỏi nhầm 0 lần}.", "Cống hiến tuần này {n}, đủ mức {m}. Tới {người phát thưởng} ở {bản đồ} lĩnh thưởng.", "Còn {n} tinh lực, đủ nhận Trí Đoạt Kinh Thư ở {người giao việc}, {bản đồ}.", "Tinh lực còn {n}, cần {5} mới nhận được Trí Đoạt Kinh Thư. Còn {h:mm:ss} nữa tới Quân Đoàn."
  - Dòng nhỏ: "Thế lực khác hạ được chủ tướng thì có thưởng; thế lực chủ nhà giữ chủ tướng tới khi tan, còn đứng trong bản đồ lúc tan thì có thưởng. Mỗi người một túi mỗi ngày.", "Khi Quân Đoàn đang ra, nút Tới nơi đưa thẳng tới chủ tướng: lần đầu Thần hành, bấm lần nữa thì chạy tới.", "Sang bản đồ phe địch hỏi {9} Người Truyền Đạo, {3} người giữ Kim Cang Kinh. Hỏi nhầm mất nửa sinh lực và gọi {2} quân sĩ ra đánh; nhầm càng ít thưởng càng nhiều. Không giới hạn lượt.", "Lĩnh ở {người phát thưởng} mỗi tuần một lần, theo mức cao nhất đạt được: {900, …, 5.000}. Sang thứ Hai tính lại từ 0."
  - Nhóm quà (tiêu đề · ghi chú): "Trí Đoạt Kinh Thư · không hỏi nhầm", "Quân Đoàn · phe thắng nhận", "Túi Quân Đoàn · mỗi ngày một túi", "Cống hiến tuần · mức {5.000}".
- **Cần làm:** tranh đầu riêng (ba thế lực Đại Lý, Thổ Phồn, Tây Hạ, hay cảnh Quân Đoàn; xem tranh client trước), icon "Độ cống hiến thế lực", viết lại lời dẫn, nhãn, câu tình trạng, dòng nhỏ, nhóm quà theo giọng các thẻ khác.
- **Ràng buộc:** tranh đầu 1024 × khoảng 336 như các tranh ở `the-gioi.md` mục 7, ghi neo dọc; ghi chú nhóm quà dài quá khoảng 24 ký tự thì tên nhóm bị ép thành cột dọc.
- **Tệp đích:** `the-gioi.md` (mục 3 và mục 7), tranh vào `Art/_Example/the-gioi/`.

### 4. Thẻ Tàng Kiếm theo luật rơi mới

- **Chỗ trong game:** tab con Tàng Kiếm (`QuestsPanel.HoatDong.cs`: lời dẫn trong `HD_INTRO`, các dòng ở hàm dựng thẻ Tàng Kiếm, nhóm quà ở `TkGifts`). Luật mới chủ dự án chốt 27/12/2026: quái và trùm chỉ rơi thần binh, bộ Tàng Kiếm, Tàng Kiếm vàng, linh thạch; ba lượt đầu mỗi ngày miễn phí.
- **Soi:** `-lk-panel thegioi_tk` (đã vào 1 lượt), `thegioi_tk60` (mức 60), `thegioi_tk_tip` (mở sẵn thẻ nổi ô trang bị đầu), `thegioi_tk20` (nhân vật cấp 20).
- **Chữ hiện tại:**
  - Lời dẫn (agent code chỉ đổi "Lượt đầu miễn phí, từ lượt hai" cho khớp luật): "Trang chủ mất kiếm báu, nhìn ai cũng ra kẻ trộm, nên khách tới nhà được đón bằng chó canh. Rủ đủ năm người năm phái, đánh từ chó giữ cổng lên tới trưởng lão trong gác. Ba lượt đầu miễn phí, từ lượt bốn phải nộp thiếp: đến ăn đòn mà vẫn phải mua vé."
  - Dòng nhỏ của dòng "Hôm nay": khi còn lượt miễn phí "{3} lượt đầu miễn phí, từ lượt thứ {4} nộp 1 Anh Hùng Thiếp."; từ lượt thứ tư "Lượt sau nộp 1 Anh Hùng Thiếp, Ngự Các có bán."
  - Nhóm quà (tiêu đề · ghi chú): "Trùm mỗi ải · chắc chắn một món" (thay "Qua mỗi ải"), "Quái trong ải · {2}%, tinh anh {10}%" (nhóm mới), "Đồ quý của trùm · hiếm, theo ải", "Tàng Kiếm vàng · mỗi trùm {2}%" (mức 60: "{2}%, trùm ải 5 thêm lượt"), "Đủ {7} lượt trong ngày · nhận ở Sứ giả".
  - Đầu thẻ món khi chạm ô: "Bộ Tàng Kiếm của trùm", "Thần binh của trùm", "Bộ Tàng Kiếm của quái", "Thần binh của quái", "Đồ quý của {tên trùm}", "Tàng Kiếm vàng của trùm"; ô linh thạch "Linh thạch {1}–{7}".
- **Cần quyết:** mục 4 của `the-gioi.md` ghi "Không ghi tỉ lệ", nhưng ghi chú hai nhóm "Quái trong ải" và "Tàng Kiếm vàng" đang ghi phần trăm. Viết lại ghi chú cho đúng luật đó, hay hỏi chủ dự án có giữ tỉ lệ không.
- **Cần làm:** viết lại tên nhóm, ghi chú, đầu thẻ món, dòng nhỏ và câu trong lời dẫn theo giọng các thẻ khác.
- **Ràng buộc:** ghi chú nhóm tối đa khoảng 24 ký tự, dài hơn thì tên nhóm bị ép thành cột dọc (lỗi đã gặp ở nhóm Tàng Kiếm vàng).
- **Tệp đích:** `the-gioi.md` (mục 3 Tàng Kiếm Sơn Trang, mục 4 bảng quà, bỏ dòng ở mục 8).

### 5. Sát khí: ô số trên thanh kỹ năng và câu báo

- **Chỗ trong game:** ô số `Runtime/UI/HudSatKhi.cs`, đặt chỗ ở `HudLayout.cs`; lời báo, nhật ký ở `Core/Sim/Game.SatKhi.cs`, `Game.Combat.cs`; dòng món ở `Core/Data/SatKhi.cs`; bảng Võ công `Panels/SkillsPanel.cs`; Cài đặt `Panels/SettingsPanel.cs`. Luật ở `docs/thiet-ke/sat-khi.md` (mục 8 là giao diện).
- **Soi:** `-lk-panel satkhi` (sát khí đầy 10 ô, không mở bảng).
- **Tranh:** số 1 tới 10 là tranh client `\UImage\momentum_number\<n>.spr`, đã giải ra `Ui/Jx2/sk_<n>` (số 6 tới 10 có nhiều khung nhấp nháy); số 0 thì ẩn như client. Tooltip "Trị sát khí" lấy của client.
- **Chỗ đặt hiện tại:** máy tính đặt ngay trên thanh chiêu, canh phải, cùng hàng nút đổi bộ; màn cảm ứng đặt ngay ngoài vòng nút đánh chính ở góc trên trái, trên cùng của cụm (commit 3bb74e0, trước đó bị nút đè). Chỗ trên màn cảm ứng là suy đoán, chưa soi trên máy thật. Nút chiêu mờ khi thiếu sát khí; bấm thì báo thiếu và ô số chớp đỏ.
- **Chữ hiện tại** (cũng ở `hud.md` mục 6):
  - Lời báo khi bấm chiêu: "Trị sát khí chưa đủ: {chiêu} cần {n} điểm, đang có {m}.", "Ở đây không dùng được chiêu trấn phái."
  - Nhật ký: "Học {chiêu}: sư phụ truyền cho 10 điểm sát khí. Trị sát khí hiện trên thanh kỹ năng, tung chiêu trấn phái là tiêu.", "Vào phó bản: trị sát khí về 0.", "{chiêu} luyện thành thạo, lên cấp {n}.", "Đã dùng {món}: trị sát khí {n}."
  - Lý do không dùng Đấu hồn, Nghịch Lân: "Chưa học chiêu trấn phái nên chưa có trị sát khí.", "Ở đây không có sát khí.", "Ở đây trị sát khí không tăng được." Câu đủ 10 điểm là lời server, giữ.
  - Dòng công dụng: "Dùng: trị sát khí thành 10. Chỉ dùng được khi đã học chiêu trấn phái và sát khí dưới 10.", "Dùng: trị sát khí cộng 1. …"
  - Bảng Võ công: "Cấp 6 tới 10 luyện bằng số lần tung, mỗi lần tung được 1 điểm luyện. Điểm luyện {n}/100." và đuôi "Đã đủ điểm, lên cấp khi nhân vật đạt cấp {n}."
  - Cài đặt, bảng Auto: công tắc "Dùng Đấu hồn khi đánh boss", dòng phụ "Sát khí thiếu cho chiêu trấn phái thì dùng một Đấu hồn trong hành trang".
- **Cần làm:** duyệt chỗ đặt ô số ở hai kiểu màn (đối chiếu cửa sổ `[Momentum]` của client), viết lại các câu trên. Tên, lời dẫn Đấu hồn, Nghịch Lân là của server, giữ.
- **Ràng buộc:** lời báo hiện một dòng giữa màn; nhãn công tắc Cài đặt ngắn.
- **Tệp đích:** `hud.md` (mục 6).

### 6. Bảng theo dõi: tự làm việc sư môn và nút truy nã

- **Chỗ trong game:** bảng theo dõi trên HUD (`Runtime/UI/HudLayout.cs`, hàm `RunRow`). Tab Nhiệm vụ có thêm hàng sư môn (chỉ hiện khi đã nhập môn) với nút Bắt đầu, Dừng; bấm Bắt đầu thì auto chỉ làm việc sư môn (`Core/Bot/Bot.SuMon.cs`) tới khi hết lượt hay gặp việc không làm được. Nút Bắt đầu, Dừng của tab Truy nã to gấp 1,5. Luật ở `docs/thiet-ke/nhiem-vu-v2.md` (dòng "Tự làm việc sư môn").
- **Soi:** `-lk-hud <tệp.png> -lk-sumon`, ra `<tệp>_su-mon.png`, `_su-mon-chay.png`, `_truy-na.png`.
- **Hiện trạng:** nút là nút vàng mây cuộn (`UiArt.Gold`) cao 36, chữ 18, rộng tối thiểu 86 để đổi chữ không xô hàng; chữ số lần hôm nay co lại, cắt bằng dấu ba chấm khi hàng hẹp. Bảng theo dõi ở màn dọc chỉ rộng 212 điểm.
- **Chữ hiện tại** (cũng ở `hud.md` mục 6):
  - Hàng sư môn: "Việc sư môn hôm nay {n}/{20}", nút "Bắt đầu", "Dừng" (dùng lại chữ tab Truy nã, nơi hàng ghi "Hôm nay đã trả {n} lần").
  - Lời báo khi bấm Bắt đầu mà không được: "Chưa nhập môn nên chưa có việc sư môn.", "Hôm nay đã trả đủ {20} việc sư môn."
  - Nhật ký: "Bắt đầu tự làm việc sư môn.", "Dừng việc sư môn.", "Tự di chuyển nên dừng việc sư môn.", "Hôm nay đã trả đủ {20} việc sư môn. Dừng việc sư môn.", "Chết {3} lần liên tiếp khi làm việc sư môn, dừng việc sư môn.", "Dừng việc sư môn: không tới được người nhận thư.", "Dừng việc sư môn: làm mãi không nhích.", "Sứ giả chưa giao được việc sư môn nào hợp sức, dừng việc sư môn.", "Không thấy sứ giả môn phái nào tới được, dừng việc sư môn.", "Không thấy bãi quái của việc sư môn, dừng việc sư môn.", "Không thần hành được tới {map}, dừng việc sư môn."
  - Dòng trạng thái auto lúc vừa bật: "Việc sư môn".
- **Cần làm:** viết lại chữ; xem nút Bắt đầu, Dừng có nên mang ấn icon theo luật nút kiếm hiệp không.
- **Tệp đích:** `hud.md` (mục 6).

### 7. Thế Lực Ba Phe và trang sức Hào Hiệp

- **Chỗ trong game:** sáu NPC ở Đại Lý phủ (ba NPC gia nhập Đoạn Hòa Huyền, Cát Khâm Xích Ba, Lý Kế Tinh; ba NPC chuỗi Tán Phổ Kham Bố Quốc Vương, Lý Đức Dực Quốc Vương, Lý Nguyên Trân Công Chúa). Hộp thoại `Runtime/UI/HudBaPhe.cs`; dữ liệu và câu `Core/Data/BaPhe.cs`; luật `Core/Sim/Game.BaPhe.cs`, `Game.HaoHiep.cs`; nút ghép ở thẻ phối phương trong Túi đồ (`Panels/BagPanel.cs`); thẻ trang bị Hào Hiệp ở `Panels/GearUi.cs`. Luật ở `docs/thiet-ke/the-luc-ba-phe.md` (mục 2 tới 7).
- **Soi:** `-lk-panel talk:jx425_dhh` (Đoạn Hòa Huyền), thay id cho NPC khác (`BaPhe.NPC_*`). Chưa có cảnh riêng cho Túi đồ và thẻ trang bị Hào Hiệp.
- **Model NPC:** mười NPC và phó tướng đã mang đúng model theo mẫu server từ commit 0282598. Hai dòng "chưa có model" ở `npc.md` mục 4 điểm 10 và 12 đã xong, không cần làm.
- **Giữ nguyên văn server:** lời chào, câu gia nhập, rời, thưởng danh vọng, "Ngươi đã gia nhập thế lực khác…", lời thoại chuỗi 313–317, tiến độ "Đánh bại %d/100 Bộ Tộc Phản Loạn", "Thu thập %d/10 …", nút "Ghép Hào Hiệp Giới". Tên, lời dẫn các món là của server.
- **Chữ hiện tại** agent code tự viết (`npc.md` mục 4 điểm 10):
  - Dòng gợi ý dưới tên NPC (`Hint`): "Thế lực Đại Lý", "Thế lực Thổ Phồn", "Thế lực Tây Hạ", "Quốc Vương Thổ Phồn", "Quốc Vương Tây Hạ", "Công Chúa Tây Hạ".
  - Hộp thoại NPC gia nhập: "Danh vọng thế lực {tên}: {mức}, {n} điểm, mức sau từ {n}."; tên tiệm kèm dấu hai chấm; nút "Đổi {món}", "Đổi 10 {món}", dòng phụ "{mức} có thể đổi. Trả {món trả}."; dòng phụ của nút thưởng "Từ {n} danh vọng thế lực."
  - Gợi ý từng bước chuỗi (`BaPhe.STEPS`): "Gặp Tán Phổ Kham Bố Quốc Vương", "Đánh bại Bộ Tộc Phản Loạn ở Quỳnh Kết", "Thu thập Bích Ngọc Linh Lung của Nhân Kiếm Diệp Mộng ở Vạn Kiếm Trũng", "Thu thập Tiên Ngọc Linh Hoàn ở Thái Hư Cổ Thụ", "Về gặp Tán Phổ Kham Bố Quốc Vương"; bảng theo dõi "Thế Lực Ba Phe · {bước}", "Đã xong, về gặp {người} ở Đại Lý phủ"; hàng việc "Thế Lực Ba Phe: {bước}. {gợi ý}.", "Nộp {n} Thiên Môn Kim Lệnh để coi như xong {bước}."
  - Nhật ký: "Đã rời thế lực {vùng}.", "Nhận được {n} danh vọng thế lực {tên} (đang có {n}).", "Danh vọng thế lực {tên} lên mức {mức}.", "{tiệm}: đổi được {món}.", "Đã xong đoạn chuỗi Thế Lực Ba Phe của Tán Phổ Kham Bố Quốc Vương.", "Ghép trang bị Hào Hiệp: nhận được {món}."
  - Dòng công dụng thẻ món (`BaPhe.UseLine`): "Dùng: cộng {n} danh vọng thế lực của thế lực đang gia nhập." (Võ Lâm Minh Tín Vật, Thư Biểu Dương); "Ghép Hào Hiệp Giới hay Hào Hiệp Bội: 1 phối phương, {10} Lưu Li Kim, {20} Linh Thiết, {200} Hào Hiệp Lệnh và {100} vàng."; "Nguyên liệu ghép trang sức Hào Hiệp (Phối Phương Trang Sức Hào Hiệp)." (Lưu Li Kim, Linh Thiết); "Nguyên liệu đổi Lưu Li Kim ở Tiệm Danh Vọng thế lực." (Linh Ngọc, Lôi Viêm Thạch); "Vật nhiệm vụ Thu thập Bích Ngọc Linh Lung, trả ở Lý Đức Dực Quốc Vương."; "Vật nhiệm vụ Thu thập Tiên Ngọc Linh Hoàn, trả ở Lý Nguyên Trân Công Chúa."
  - Thẻ trang bị Hào Hiệp: dòng "Hào Hiệp · dưỡng thành cấp {1}/{1}".
- **Cần làm:** viết lại các câu trên.
- **Tệp đích:** `npc.md` (mục 4 điểm 10), `trang-bi.md` nếu đổi dòng thẻ trang bị.

### 8. Hoạt động thế lực ngoài thành: Trí Đoạt Kinh Thư, độ cống hiến, Quân Đoàn, tách Linh Đồ

- **Chỗ trong game:** NPC ở Thiên Long Tự, Quỳnh Kết, Hưng Khánh (Người Truyền Đạo, người giao Trí Đoạt Kinh Thư, người phát thưởng độ cống hiến), chủ tướng và phó tướng Quân Đoàn lúc 21:15, nút tách Linh Đồ ở Chủ tiệm vũ khí. Hộp thoại `Runtime/UI/HudBaPheHd.cs`, dữ liệu `Core/Data/BaPheHd.cs`, luật `Core/Sim/Game.BaPheHd.cs`, dòng theo dõi ở `HudLayout.cs`. Luật ở `the-luc-ba-phe.md` mục 10.
- **Soi:** `-lk-panel talk:<id NPC>` với id trong `BaPheHd.cs`; chưa có cảnh riêng cho Quân Đoàn ngoài bản đồ.
- **Giữ:** lời NPC chép nguyên script server.
- **Chữ hiện tại** agent code tự viết (`npc.md` mục 4 điểm 12):
  - Dòng gợi ý dưới tên NPC: "Người Truyền Đạo", "Trí Đoạt Kinh Thư", "Độ cống hiến thế lực".
  - Người giao việc: nút "Nhận nhiệm vụ [Trí đoạt kinh thư] (tiêu hao 5 điểm tinh lực)" với dòng phụ "Tinh lực {n}/{n}."; nút "Bỏ qua nhiệm vụ [Trí đoạt kinh thư] (3 Thiên Kiêu Lệnh, 5 tinh lực)" với dòng phụ "Hoàn thành ngay và nhận thưởng như khi hỏi nhầm hai lần."; dòng phụ nút hủy "Kim Cang Kinh đang có bị thu lại, tinh lực đã tiêu không hoàn lại."
  - Người Truyền Đạo: dòng việc "Trong chín Người Truyền Đạo có ba người giữ Kim Cang Kinh. Hỏi nhầm người thì mất nửa sinh lực và quân sĩ kéo tới." với nút "Đoạt kinh thư"; dòng tiến độ "Kim Cang Kinh {n}/3 ở {bản đồ}, hỏi nhầm {n} lần".
  - Người phát thưởng: "Độ cống hiến hiện tại: {n}." nối sau lời chào; dòng phụ "Thưởng theo mức cao nhất đạt được: 5.000, 2.100, 1.500, 1.200, 900 điểm."
  - Chủ tiệm vũ khí: nút "Tách {món Linh Đồ} lấy 1 Linh Thiết", dòng phụ "Trang bị bị tiêu hủy, không tốn tiền."; nhật ký "{món} đã bị tách: nhận được 1 Linh Thiết."
  - Bảng theo dõi: "Thế Lực Ba Phe · Trí Đoạt Kinh Thư" với "Đã đủ, về gặp {người giao việc} ở {bản đồ}"; "Thế Lực Ba Phe · Quân Đoàn ở {bản đồ}" với "Giữ {chủ tướng} tới khi tan để nhận thưởng · còn {m:ss}" hay "Hạ {chủ tướng} để nhận thưởng · còn {m:ss}".
  - Thẻ món Kim Cang Kinh: "Vật nhiệm vụ Trí Đoạt Kinh Thư: đủ 3 quyển thì về trả ở người giao việc của thế lực."
  - Nhật ký trao thưởng: "{nguồn}: nhận được {món}.", "{nguồn}: nhận được {n} kinh nghiệm.", "Đã đủ: về gặp {người giao việc} ở {bản đồ} trả việc.", "Nhận được Kim Cang Kinh ({n}/3)."
- **Cần làm:** viết lại các câu trên; giữ khung "[Trí đoạt kinh thư]" nếu muốn giống chữ server, hay bỏ cho gọn.
- **Ràng buộc:** dòng phụ dưới nút trong hộp thoại NPC một tới hai dòng; dòng bảng theo dõi một dòng.
- **Tệp đích:** `npc.md` (mục 4 điểm 12).

### 9. Linh Thạch Bát Quái

- **Chỗ trong game:** khối Bát Quái trên thẻ đồ linh khí (`Panels/GearUi.cs`), thẻ Linh thạch (Khảm) và thẻ Tụ Linh Đỉnh ở Túi đồ (`Panels/BagPanel.cs`), hộp thoại Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu) và Công Dã binh, khí, cụ (Tương Dương, Dương Châu, Đại Lý) ở `Core/Data/BatQuaiTalk.cs`, lý do và nhật ký ở `Core/Sim/Game.BatQuai.cs`, dòng công dụng ở `Core/Data/BatQuai.cs` (`UseLine`). Luật ở `docs/thiet-ke/bat-quai.md`.
- **Soi:** `-lk-panel talk:jx200_tdcn` (Thần Du Chân Nhân Biện Kinh), `talk:jx350_cdb` (Công Dã Tương Dương). Chưa có cảnh riêng cho thẻ đồ và Túi đồ.
- **Tranh:** mọi món đã dùng icon client (bảng ở `bat-quai.md` mục 7); món giữ tên server theo chủ dự án. Hai món không có tên trong client nên agent code tự đặt: tấm phối phương "Linh thạch (Khảm) phối phương cấp {n} ({vị trí})" với lời dẫn "Ghi chép công thức hợp thành Linh thạch (Khảm) thời Thượng cổ Phong Thần lưu truyền." (icon 配方技能书), và phôi linh khí 119 bán ở Ngự Các, tên là tên phôi 120 thêm "(linh khí 119)", ví dụ "Thiên Địa Huyền Hoàng Khôi (linh khí 119)".
- **Chữ hiện tại** (`trang-bi.md` mục 7, phần Bát Quái điểm 1 tới 9; `npc.md` mục 4 điểm 11):
  - Thẻ đồ linh khí: tiêu đề "Bát Quái", "Linh khí {x}/120" (phôi 119 ghi "/119"); mỗi hào "Hào {k}: Dương, cấp {n}, linh khí {x}" hay "Hào {k}: còn trống", viên chưa có tác dụng nối lời gốc kèm "(chưa có tác dụng)"; "Quẻ ☲ Ly cấp {n}, đã kích hoạt" hay "…, chưa kích hoạt (Thần Du Chân Nhân)"; "Quẻ kép: {dòng}" và "(cần cấp {m}, đang cấp {n})"; vòng 3 thêm "Bộ {tên bộ} ({n}/4)" rồi mỗi dòng bộ "{lời gốc với trị số} (cấp {n})".
  - Thẻ Linh thạch (Khảm): tên "Âm/Dương Linh thạch (Khảm) cấp {n}", loại "Linh thạch (Khảm)", dòng công dụng "{thuộc tính lo-hi}. Vị trí: {Mão}. Cấp {n}, linh khí {x} (Dương). Khảm vào trang bị linh khí ở thẻ món này."; mỗi món khảm được "Linh khí {x}/120; hào đã khảm: Dương {41}, Âm {40}.", "Quẻ còn có thể thành: ☲ Ly, ☴ Tốn.", nút "Khảm", câu "Chưa có trang bị linh khí ở vị trí {…} (phôi Thiên Địa Huyền Hoàng bán ở Ngự Các)."
  - Thẻ Tụ Linh Đỉnh: hàng "Cấp {n}: {x} lượt" với nút "Lấy 1", "Lấy hết", "Nâng (3 ra 1 cấp {n+1})"; "Phối phương cấp {n}: {x}" với nút Lấy 1, Nâng; câu "Đổi chỉ định: bỏ nhiều lượt cùng cấp để lấy Linh thạch (Khảm) chọn thuộc tính và vị trí."; nút chọn "Linh thạch (Khảm)" hay "Phối phương"; nút thuộc tính "{thuộc tính lo-hi} · {k} lượt", "Phối phương: {thuộc tính} · {n} lượt"; nút "Đổi Nguyệt Hoa (5 lượt)" ở dòng cấp 5.
  - Thẻ Bát Quái Bảo Điển: bảng tra 27 bộ, dòng "{Mão} ☰ Càn (lẻ), …; linh khí mỗi món 80 tới 120.", thuộc tính cấp 1 tới cấp 7, "(đủ món)".
  - Dòng công dụng (`BatQuai.UseLine`), ví dụ: Tụ Linh Đỉnh "Dùng ở Túi đồ: xem lượt Linh thạch (Khảm) theo cấp, lấy viên ngẫu nhiên, đổi viên chọn thuộc tính (cấp 1 tới 5), nâng lượt cấp thấp lên cấp trên. Công Dã (Tương Dương, Dương Châu, Đại Lý) tặng một cái."; Vòng Thái Hư "Kích hoạt trang bị Bát Quái quẻ {Ly} ở Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu), từ cấp {70}."; Thần Mộc "Kích hoạt trang bị Bát Quái quẻ Cấn, Ly có linh khí từ 80 ở Thần Du Chân Nhân: mỗi món 5 cái kèm 9 Vòng Thái Hư."; phôi "Trang bị linh khí {119} (lẻ), ba lỗ trống. Khảm đủ ba Linh thạch (Khảm) đúng vị trí, tổng linh khí bằng {119} thì thành trang bị Bát Quái quẻ Càn, Khảm, Chấn, Cấn. Mua xong vào hành trang; khôi, giáp, trang theo giới tính nhân vật."; Túi Bảo Thạch "Dùng: cộng 1 lượt Linh thạch (Khảm) cấp 1 tới 7 vào Tụ Linh Đỉnh (cấp 1 tới 4 93,9%, cấp 5 5%, cấp 6 1%, cấp 7 0,1%)."; Linh Thạch Nguyên Thạch cấp 1 tới 7 (`LatVat.UseLine`) "Dùng: cộng 1 lượt Linh thạch (Khảm) cấp {k} vào Tụ Linh Đỉnh (lấy viên ở thẻ Tụ Linh Đỉnh trong Túi đồ)."; còn lại đọc thẳng trong `BatQuai.UseLine`.
  - Hộp thoại: dòng gợi ý dưới tên "Kích hoạt trang bị Bát Quái", "Tụ Linh Đỉnh, Linh thạch (Khảm)"; Thần Du Chân Nhân nút "Kích hoạt {ô}: {tên món}", dòng phụ "Quẻ ☲ Ly cấp {n}, linh khí 120. Tốn 9 Vòng Thái Hư Bát Quái - Ly và 5 Thần Mộc Bát Quái." hay "Chưa thành trang bị Bát Quái: linh khí {x}/120, {k}/3 hào."; Công Dã nút "Nhận Tụ Linh Đỉnh", "Lãnh Bát Quái Bảo Điển", dòng "Vật thêm vào: 2 Xích Thiết Tinh, giá trị 1000.", nút "Thêm 1 {món} (đặt/có)" với dòng phụ "Giá trị 500 mỗi món, tổng không quá 7000.", nút "Bỏ hết vật thêm vào", "Hợp thành {bộ}", "Tách {bộ} ({n} món)", "Rút Linh thạch (Khảm) từ {món}" với dòng phụ "dòng {k} {thuộc tính} cấp {n} ({Nguyên Thạch}); … Mỗi viên thành công {x}%, phí {y}; rút được dù một dòng thì trang bị mất.", nút bật tắt "Dùng Thiên Cơ đồ để giữ lại trang bị", "Lấy hào {k} khỏi {món}", "Hợp thành {viên tạo ra}" với dòng phụ "2 viên Linh thạch (Khảm) thuộc tính bất kỳ (vị trí tương ứng bất kỳ, cấp 3) → …"; Chủ tiệm tạp hóa chín nút "Mua 1 {Nguyên Thạch} ({giá})". Các câu giải thích trong hộp thoại rút gọn từ lời server (`gongyeshijia.lua`, `how_jihuo_bagua2`, `how_jihuo_bagua3`, `how_get_lingshi`, `how_chouqu`, `hechenglingshi`, `yuanshihuode`, `choose_lingqi`, `mianfei_jihuo`); câu "chưa đủ món của bộ nào", "chưa đủ viên cho phối phương nào" là tự viết.
  - Câu báo khi thu cây Bồ Đề ra Vòng Thái Hư: "Cây Thái Hư kết linh khí: nhận …" (`docs/thiet-ke/trong-cay.md`).
- **Cần làm:** viết lại chữ tự đặt; duyệt bố cục khối Bát Quái trên thẻ đồ và hai thẻ Túi đồ (nhiều dòng, nhiều nút nhỏ); đề xuất tên cho tấm phối phương và phôi 119 (giữ lối tên server); quyết có hiện tỉ lệ trong dòng công dụng Túi Bảo Thạch, Vạn Bảo đồ hay không.
- **Ràng buộc:** thẻ đồ có thể dài tới 12 dòng quẻ kép cộng dòng bộ khi mặc đủ bốn món; ký hiệu quẻ ☰ ☲ ☴ phải có trong font game.
- **Tệp đích:** `trang-bi.md` (mục 7), `npc.md` (mục 4 điểm 11).

### 10. Thẻ Phong Hoa trong Tủ áo

- **Chỗ trong game:** thẻ thứ chín của Tủ áo (`Panels/TuAoPanel.PhongHoa.cs`, luật `Core/Data/PhongHoa.cs`, `Game.PhWhy`, `Game.PhBuy`). Đổi Phiếu Đổi Ngoại Trang kèm điểm Phong Hoa lấy ngoại trang, túi ngoại trang, Xe Tuần Lộc và trang sức đeo hông, không có NPC (chủ dự án chốt 27/12/2026). Luật ở `docs/thiet-ke/thoi-trang.md` mục 15.8.
- **Soi:** `-lk-panel tuao_ph` (500 phiếu, 20.000 điểm Phong Hoa, chọn sẵn hàng đầu hợp dáng).
- **Tranh:** mỗi hàng có ô icon gốc client (túi theo tranh lớn trong `other.txt`); chạm hàng thì xem thử trên chân dung như thẻ Quyến rũ.
- **Chữ hiện tại** (`thoi-trang.md` mục 14): tên thẻ "Phong Hoa"; dòng đầu "Điểm Phong Hoa {N} · Phiếu Đổi Ngoại Trang {M}"; dòng giải thích "Mỗi lần đổi nộp cả phiếu lẫn điểm Phong Hoa, món nhận vĩnh viễn và đã khóa; thu vào tủ áo thì cộng Mị lực. Chạm một hàng để xem thử."; bốn tiêu đề phần "Ngoại trang", "Túi ngoại trang", "Thú cưỡi", "Trang sức đeo hông"; dòng giá "{N} phiếu, {M} điểm Phong Hoa"; nút "Đổi"; thẻ túi "Loại: Túi ngoại trang", "Mở ra: {N} món", "Mở ngay khi đổi, nhận cả bộ ngoại trang đúng dáng."; lý do "Túi ngoại trang này chưa mở được (máy chủ chưa có cách mở túi).", "Túi này không có bộ hợp dáng người.", "Cần {N} Phiếu Đổi Ngoại Trang (có {M}).", "Cần {N} điểm Phong Hoa (có {M}).", "Món này chưa có trong game."; lời nhắn "Đã đổi {tên}."; nhật ký "Phong Hoa: đổi {tên} ({N} Phiếu Đổi Ngoại Trang, {M} điểm Phong Hoa), nhận {các món}."; dòng công dụng của phiếu ở Túi đồ "Đổi ở thẻ Phong Hoa của Tủ áo, mỗi lần kèm điểm Phong Hoa: ngoại trang, túi ngoại trang, Xe Tuần Lộc, trang sức đeo hông."
- **Lưu ý:** từ commit 6c064ed bốn túi máy chủ không mở được nay mở ra bộ cùng tên của tủ áo, nên câu "Túi ngoại trang này chưa mở được (máy chủ chưa có cách mở túi)." hiện không còn hiện, chỉ dành cho túi sau này.
- **Cần quyết:** tiêu đề phần là tự viết vì cột Remark của server là chữ Hán (普通外装, 战场外装, 天下无双外装); có tách "Ngoại trang thường", "Ngoại trang chiến trường", "Thiên Hạ Vô Song" như bảng nghiên cứu không.
- **Cần làm:** viết lại các câu trên.
- **Tệp đích:** `docs/thiet-ke/thoi-trang.md` mục 14 (tệp này nằm ngoài `giao-dien/`; nếu bạn muốn ghi phần giao diện ở `giao-dien/` thì mở mục mới và trỏ qua lại).

### 11. Ma Đao Thạch: mài vũ khí

- **Chỗ trong game:** thẻ Ma Đao Thạch ở Túi đồ là giao diện mài (`Panels/BagPanel.cs`, `KnifeBox`): vũ khí đang cầm rồi vũ khí trong hành trang hợp loại đá, mỗi vũ khí ghi lực công hiện có, cao nhất, thấp nhất, số đá và vàng cần, nút Mài. Luật ở `docs/thiet-ke/mon-pho-ban.md` mục 2.1.
- **Soi:** chưa có cảnh DevShot riêng.
- **Giữ nguyên văn client:** "Hãy đặt vũ khí vào để tiến hành mài.", "Lực công kích của vũ khí này có thể đạt đến trị số cao nhất là: ngoại công: a-b, nội công: c-d", "Trong phạm vi nhất định ngẫu nhiên điều chỉnh sức công kích vũ khí.", "Mài trang bị cần tiêu hao nguyên liệu", "Mài trang bị cần tiêu hao vàng"; câu server "Hiện tại không thể sử dụng đạo cụ này." Tên, lời dẫn, icon ba viên đá là của client.
- **Chữ hiện tại** agent code tự viết (`trang-bi.md` mục 7, phần Ma Đao Thạch): dòng "Thấp nhất: ngoại công: {a-b}, nội công: {c-d}"; khi không có vũ khí hợp "Không có vũ khí cường hóa +{p} tới +{q} để mài bằng Ma Đao Thạch cấp {k}." (nối sau chuỗi client đầu tiên); lý do "Chỉ mài được vũ khí có lực công gốc.", "Vũ khí cường hóa từ +16 trở lên không mài được."; dòng báo "Đã mài {tên}: ngoại công {a-b} thành {c-d}, nội công … thành …." và nhật ký "Mài {tên}: ngoại công {a-b} thành {c-d}, …"; nút "Mài"; nhãn "(đang mặc)" sau tên vũ khí đang cầm.
- **Cần làm:** viết lại các câu trên cho khớp giọng hai chuỗi client ngay cạnh; xem nút Mài theo luật nút kiếm hiệp.
- **Tệp đích:** `trang-bi.md` (mục 7).

### 12. Lặt vặt nhóm B: thuốc tiềm năng, bánh ít, Quân Công Chương, Mảnh Thú Cưỡi, phù chỉ, Nguyên Thạch, Rương Thiên Âm Tinh Lực

- **Chỗ trong game:** dòng công dụng `Core/Data/LatVat.cs` (`UseLine`), lý do và nhật ký `Core/Sim/Game.LatVat.cs` (`LvWhy`, `LvUse`, `VinhDuExchange`, `MountUpgrade`); nút nâng ngựa ở thẻ ngựa của ô thú cưỡi (bảng Nhân vật); ô chọn Quân Công Chương ở NPC báo danh chiến trường Biện Kinh; hộp HUD Địa Huyền Cung (`Runtime/UI/HudDiaHuyenCung.cs`); nhóm quà trên thẻ Địa Huyền Cung và Chiến trường ở tab Hoạt động (`PhoBanQua`). Luật ở `mon-pho-ban.md` mục 2.2, `dia-huyen-cung.md` (Bảo Rương Thiên Âm Tinh Lực), `chien-truong.md` (Quân Công Chương).
- **Soi:** `-lk-panel thegioi_dhc` (nhóm "Rương Tinh Lực"), `thegioi_ct` (nhóm "Quân Công Chương"), `talk:jx200_27` (NPC báo danh phe Tống).
- **Tranh:** icon client ở atlas ô 334 tới 358 (ba bánh ít chung một tranh như client); trạng thái trên HUD dùng tranh món và tên món, khung vàng. Rương Tinh Lực mượn dáng Rương Kim Cương vì game không có dáng 箱子钱.
- **Giữ:** tên, lời dẫn server (đã sửa "Bác Bảo" thành "Bát Bảo", viết hoa "Quân Công Chương Vinh Dự", thêm dấu chấm cuối câu); câu server "Lôi đài không thể sử dụng những vật này!", "Bánh ít Ngãi hương mỗi ngày chỉ được ăn 5 cái!", "Chúc mừng bạn nhận được … điểm kinh nghiệm!", "…x1 không đủ, không thể đổi!", "Ngươi không mang theo … thì phải!", "Tinh Lực không đủ, không thể mở Rương Thiên Âm Tinh Lực."
- **Chữ hiện tại** agent code tự viết (`duoc-pham-cua-hang.md` mục 8 điểm 3, `npc.md` mục 4 điểm 9, `the-gioi.md` mục 10):
  - Dòng công dụng: "Dùng: {một tiềm năng / hai tiềm năng} +50 trong 10 phút. Ngũ Hoa, Thất Hoa cùng một nhóm: dùng món mới thì thay món cũ."; "Dùng: cả năm tiềm năng +60 trong 3 phút, cộng dồn với Ngũ Hoa, Thất Hoa. Không dùng ở lôi đài."; "Dùng: sinh lực tối đa +30% trong 10 phút. Không dùng ở lôi đài."; "Dùng: nhận kinh nghiệm theo cấp, mỗi ngày tối đa 5 cái."; "Chọn ở NPC báo danh chiến trường, hết trận tự trừ một cái: công trạng nhân {…}, kinh nghiệm trận đầu trong ngày nhân {…}, thêm Huân chương anh hùng. Dùng: 1 Chương, 1 Đại, 1 Huy Hoàng và 100 vàng đổi 1 Vinh Dự."; "Dùng: 1.000 mảnh nâng con vĩnh viễn ở ô thú cưỡi lên bản Đẹp (tốc chạy 140%)."; "Kênh Thế giới của khung chat hiện không tốn phù chỉ; bán cho tiệm được."; Linh Thạch Nguyên Thạch nay đã có công dụng ở hệ Bát Quái (việc 9), nên hai câu "Nguyên liệu Bát Quái, công dụng sẽ mở ở bản sau." và "Linh Thạch Nguyên Thạch dùng ở hệ Bát Quái, sẽ mở ở bản sau." ghi ở `duoc-pham-cua-hang.md` đã cũ.
  - Lý do: "Vừa dùng thuốc, chờ một chút rồi dùng tiếp.", "Chọn ở NPC báo danh chiến trường trước khi vào trận; hết trận tự trừ một cái.", "Chỉ nâng được thú cưỡi vĩnh viễn.", "… không nâng được bằng Mảnh Thú Cưỡi.", "Cần 1.000 Mảnh Thú Cưỡi (có …)."
  - Nút "Nâng lên {bản Đẹp} (1.000 mảnh)" ở thẻ ngựa.
  - NPC báo danh chiến trường: dòng "Nhận thưởng trận tới: không dùng Quân Công Chương." hay "Nhận thưởng trận tới: dùng 1 {món}, hết trận tự trừ."; ô chọn "Không dùng Quân Công Chương", "{món} (có {n})" với dòng nhỏ "Công trạng ×{…}, kinh nghiệm ×{…}"; thiếu món thì ô mờ.
  - Hộp HUD Địa Huyền Cung: "Bảo Rương Thiên Âm Tinh Lực: mở tốn 20 Tinh Lực (đang có …)."; nhật ký "Xuất hiện Bảo Rương Thiên Âm Tinh Lực: mỗi người mở một lần, tốn 20 điểm Tinh Lực."
  - Nhóm quà tab Hoạt động: Địa Huyền Cung "Rương Tinh Lực · 20 tinh lực, trúng một món"; Chiến trường "Quân Công Chương · chọn ở NPC báo danh".
- **Cần làm:** viết lại các câu trên, bỏ hai câu đã cũ về Nguyên Thạch.
- **Ràng buộc:** ghi chú nhóm quà tối đa khoảng 24 ký tự ("20 tinh lực, trúng một món" đã sát ngưỡng).
- **Tệp đích:** `duoc-pham-cua-hang.md` (mục 8 điểm 3), `npc.md` (mục 4 điểm 9), `the-gioi.md` (bảng quà Chiến trường ở mục 4, nhóm quà Địa Huyền Cung ở mục 8b).

### 13. Phúc Lợi và Túi đồ: ô quà mới, hàng chọn số dùng

- **Chỗ trong game:** thẻ Quà Online và mốc Năng động ngày của bảng Phúc Lợi (`Runtime/UI/Panels/WelfarePanel.cs`, `WelfarePanel.NangDong.cs`), thẻ truy nã ở tab Nhiệm vụ của bảng Thế Giới (`QuestsPanel.NhiemVu.cs`); hàng chọn số dùng dưới thẻ món ở Túi đồ (`BagPanel.UseRow`).
- **Soi:** `-lk-panel welfare,welfare_nd` (thẻ Quà Online, Năng động), `thegioi_ngay` (thẻ truy nã), `bag#` (thẻ Bạch Câu Hoàn có hàng chọn số), thêm `-lk-res 1080x2340` để soi màn dọc.
- **Tranh đang mượn:** ô "Điểm Tiếu Y" (thưởng mốc năng động ngày và lệnh truy nã lớn) mượn tranh Vé Tiếu Y Đồng (`ThoiTrang.VE_DONG`); ô "Điểm luyện" dùng tranh có sẵn. Ô hộp nguyên liệu sự kiện dùng tranh và tên "Hộp Hên Xui" có sẵn.
- **Chữ hiện tại** agent code tự đặt: nhãn ô "Điểm Tiếu Y", "Điểm luyện"; nhật ký nhận thưởng nối thêm ", n Điểm Tiếu Y", ", n điểm luyện", ", n Hộp Hên Xui".
- **Bố cục:** hàng chọn số dùng ở Túi đồ nay là hai hàng: trên "−10, −, số, +, +10", dưới "Tất cả" cạnh nút "Dùng n" (trước đây sáu nút một hàng, màn dọc ép chữ dựng dọc từng ký tự). Nhờ thiết kế xem lại cho đẹp trong khuôn nút kiếm hiệp.
- **Cần làm:** chọn tranh riêng cho Điểm Tiếu Y (tra client trước), viết lại nhãn nếu cần, duyệt hàng chọn số dùng.
- **Tệp đích:** `phuc-loi.md`, `diem-va-tui.md` (hay tệp Túi đồ phù hợp).

## Bàn giao cho agent code

Khi chủ dự án duyệt xong, viết prompt cho agent code ở `docs/thiet-ke/giao-dien/prompt-thiet-ke-27-12-code.md`, theo khuôn `prompt-kinh-mach-code.md`, `prompt-da-quy-code.md`:

- Mở đầu một đoạn bối cảnh, liệt kê tài liệu đã cập nhật và commit của PR thiết kế.
- Mỗi việc một mục, cùng thứ tự với danh sách trên: tệp code cần sửa, hằng số hay hàm chứa chữ cũ, bảng "chữ cũ → chữ mới" đủ từng câu (giữ chỗ `{ }`), tranh mới xuất vào đâu (tranh đầu bảng Thế Giới ở `Assets/Game/Art/Ui/Resources/Ui/TheGioi/`, tranh UI client ở `Assets/Game/Art/Ui/Resources/Ui/Jx2/` qua `Tools/Jx2Gen/gen_ui.py`), khóa tranh nào thay khóa nào (ví dụ `TL_ART`, `TL_ANCHOR`, ô `cong_trang` của thẻ Thế Lực), cỡ và neo dọc.
- Màn chọn nhân vật và cách xếp tab con: nêu số đo cho từng cỡ màn (`Dim` của `QuestsPanel.cs`, các hàm `Wide`, `Tall` của `CharSelect.cs`), cách chụp lại để so (`-lk-charsel`, `-lk-panel thegioi_*`).
- Chỗ nào thiết kế chưa chắc làm được về kỹ thuật thì ghi rõ để agent code báo lại, không tự đổi.
- Mở PR vào `main`.
