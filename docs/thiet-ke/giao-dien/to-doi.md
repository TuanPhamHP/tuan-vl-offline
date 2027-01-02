# Thiết kế giao diện: Tổ Đội và HUD không đè nhau

Chủ dự án giao ngày 26/12/2026: màn dọc các phần HUD đè lên nhau, tổ đội chưa có chỗ quản lý (mời, tạo, giải tán, kích). Đọc cùng [hud.md](hud.md), [the-gioi.md](the-gioi.md) (khuôn bảng) và [chien-dau-pk.md](chien-dau-pk.md).

**Phạm vi:** hình và cách bày. Không đổi luật đội, số người, cách bot chọn chiêu. Tên, cấp, máu trong mockup là ví dụ.

Mockup: `Art/_Example/to-doi-pk/mockup/` (`hud-doc.jpg` gồm cả bảng Trò Chuyện, `hud-ngang.jpg`, `to-doi-ngang.jpg`, `to-doi-doc.jpg`).

## 1. Vì sao đang đè

Hàng thẻ đồng đội (`HudParty.partyBox`) đặt cứng ở left 26%, top 8 và thêm vào HUD sau cùng, nên nằm trên thanh máu, nút PK, khung mục tiêu và bảng nhiệm vụ ở mọi cỡ màn. **Bỏ hẳn hàng thẻ này.** Đội chuyển vào bảng theo dõi bên trái.

Quy tắc chung: không phần HUD nào tự đặt chỗ riêng bằng phần trăm màn hình. Mỗi phần thuộc một cột trong mục 3, phần sau đứng dưới phần trước theo chiều cao thật. HUD luôn nằm dưới mọi bảng đang mở.

## 2. Tab Tổ đội trong bảng theo dõi

Bảng theo dõi có ba tab: **Nhiệm vụ | Truy nã | Tổ đội {n}** ({n} tính cả người chơi, chưa có đội thì không ghi số).

- **Tab Tổ đội, đang có đội:** mỗi đồng đội một hàng cao 24: ô phái 18 (hai chữ viết tắt, nền màu phái), tên xanh ngọc cắt bằng "…", cấp bên phải, thanh máu mảnh 3 dưới tên. Người gục thì hàng mờ 55%, tên thay bằng "Gục, {12} giây nữa dậy". Dưới cùng hai nút: chế độ đội ("Đi theo" hoặc "Đứng canh", chạm là đổi) và nút vàng **Quản lý** mở bảng Tổ Đội.
- **Tab Tổ đội, chưa có đội:** câu "Một mình một ngựa, không ai chia đồ, cũng không ai kéo dậy." và nút vàng **Lập đội** mở bảng ở tab Lập nhanh.
- **Ở tab Nhiệm vụ, Truy nã:** một dải thu gọn dưới đáy bảng, mỗi đồng đội một ô phái rộng 20 kèm vạch máu 3. Người gục thì ô mờ. Chạm dải là sang tab Tổ đội. Nhờ vậy lúc nào cũng thấy máu đội.
- Đội đủ 8 người là 7 hàng, vẫn nằm trên joystick ở màn ngang 440 điểm.
- Bảng theo dõi gập được như cũ; khi gập còn một dòng việc và dải thu gọn.

## 3. Xếp chỗ HUD

Số đo là điểm CSS trên iPhone cầm dọc 440 × 956 và cầm ngang 956 × 440.

**Màn dọc.** Chủ dự án nhắc ngày 26/12/2026: HUD che hết khung chơi, icon phải có nút hiện đủ và thu gọn. Mặc định phần trên chỉ còn hai hàng và một bảng theo dõi thu gọn, cao khoảng 150 điểm tính từ dưới vùng an toàn:

| Hàng | Bên trái | Bên phải |
|---|---|---|
| 1 | khung người chơi và nút PK, rộng khoảng 200; icon trạng thái nối bên phải, tối đa 5, dư thì ghi "+{n}" | minimap 90 × 78 |
| 2 | nút ☰ 46 × 30, khung mục tiêu 240 | tiền, dưới minimap |
| 3 | bảng theo dõi thu gọn, rộng 212 | |
| 4 | hộp boss thế giới, boss sư môn, phó bản, chiến trường, xếp chồng, rộng tối đa 92% | |

- **Nút ☰ mở và thu gọn toàn bộ icon.** Mặc định thu gọn: không icon nào nằm trên khung chơi. Bấm ☰ thì hiện ngay dưới hàng 2 đủ 11 icon xếp 6 cột: Thế Giới, Nhân Vật, Võ Công, Cài Đặt, Tiểu Thế Giới, Phúc Lợi, Lôi Đài, Ngự Các, Chợ, Túi Đồ, Bản Đồ. **Không có nền, không có viền khay** (chủ dự án chốt 26/12/2026): icon trên đế tròn `de_icon` và tên viền tối nổi thẳng trên khung chơi. Lúc icon đang mở thì bảng theo dõi tạm ẩn để không chồng chữ, thu gọn thì hiện lại. Khoảng trống giữa các icon vẫn nhận chạm của khung chơi.
- Icon thu lại khi bấm ✕, bấm ra khung chơi, hoặc chọn một icon.
- Nút ☰ có chấm đỏ khi bất kỳ icon nào đang ẩn có chấm.
- **Bảng theo dõi thu gọn** (mặc định ở màn dọc): một dòng tên việc và tiến độ, dưới là dải đội. Bấm dòng việc thì mở đủ ba tab, bấm dải đội thì mở thẳng tab Tổ đội, bấm ⌃ thì thu lại.
- Phần dưới màn (bình, joystick, icon chat) theo mục 3b.
- Khóa, Auto và các ô chiêu giữ nguyên chỗ.

**Màn ngang:** giữ bố cục hiện tại, ba chỗ sửa ở phần trên, phần dưới theo mục 3b:

- Nút ☰ 28 × 30 sát trái minimap, mở và thu gọn hàng 7 icon. Màn ngang mặc định mở; thu gọn thì còn nút ☰ kèm chấm đỏ. Lựa chọn được nhớ riêng cho màn ngang.
- Khung mục tiêu nằm gọn giữa nút PK và icon đầu hàng, rộng 138, thiếu chỗ thì hẹp lại (tối thiểu 120).
- Bảng theo dõi ngay dưới khung người chơi, bên phải cột menu, rộng 172.

**Máy tính:** phần trên như màn ngang. Phần dưới giữ thanh chat, ô bình và phím tắt như cũ, vì có chuột, bàn phím và đủ chỗ; dòng trạng thái auto đứng ngay trên thanh chat.

## 3b. Phần dưới màn hình cảm ứng: bình, joystick, icon chat

Chủ dự án chốt 26/12/2026. Bình và joystick áp cho cả màn dọc và màn ngang. **Chat chỉ đổi ở màn dọc; điện thoại xoay ngang giữ khung chat như cũ** giữ tranh và chỗ của bản đang chạy: vùng tin có mũi tên cuộn, một hàng bốn tab (mục 3d), nút kéo giãn, thanh "Chạm để chat" với ba nút. Mở ra và thanh tụ chiêu cũng như hiện tại. Sửa thêm một lỗi: dòng trạng thái auto đang đè lên tin đầu, dời lên hẳn phía trên khung, cách 6 điểm. Các dòng về chat dưới đây và mục 3c chỉ nói màn dọc.

- **Hai ô bình** rời chỗ giữa màn, sang khu chiêu thức. Nút tròn trên `de_icon`, cỡ bằng nút khinh công, viền màu theo phẩm cấp bình, số lượng ở đáy. Hai bình nằm trên **cung ngoài cùng, cùng tâm và bán kính với nút khinh công**, đi tiếp lên từ nút này: khinh công, bình máu, bình nội lực, cách nhau khoảng 20 độ. Góc tính từ phương ngang bên trái của nút đánh:

| | Bán kính tới tâm nút đánh | Khinh công | Bình máu | Bình nội lực |
|---|---|---|---|---|
| Dọc 440 × 956 | 155 | 20° | 42° | 63° |
| Ngang 956 × 440 | 183 | 20° | 39° | 58° |

- Khe giữa bình với ô 6, ô 7 và nút Auto tối thiểu 4 điểm. Cỡ màn khác thì giữ góc, bán kính nhân theo tỉ lệ cụm chiêu. Chạm và giữ bình như cũ.
- **Joystick to hơn 10%**: đường kính 104 thành 114, núm giữa 42 thành 46, vùng nhận chạm to theo cùng tỉ lệ. Giữ mép trái và mép dưới, phần to thêm nở lên trên và sang phải.
- **Màn dọc bỏ hẳn khung chat trên HUD**: không còn dòng tin, tab, ô nhập, chip lệnh nhanh. Thay bằng **icon chat** 42 trên `de_icon`, tranh `tro_chuyen`: ở mép trái ngay trên joystick. Số đỏ là số tin Mật chưa đọc, quá 9 thì ghi "9+", không có thì ẩn. Kênh khác không tính số.
- Dòng trạng thái auto ("Đánh Lộ tặc cấp 25") đứng bên phải icon chat, tự ẩn khi tắt auto.
- Thanh tụ chiêu, cưỡi ngựa (trước nằm trong khung chat) chuyển ra giữa màn, dưới chân nhân vật, rộng 180, cao 14 kèm chữ; không chặn chạm.
- Lời hỏi mua lúc bảng chat đóng vẫn hiện Toast như hiện tại.

## 3c. Bảng Trò Chuyện toàn màn hình (màn dọc)

Bấm icon chat là mở. Phủ kín màn, nền tối 98%, trò chơi vẫn chạy phía dưới. Bấm ✕ hoặc nút quay lại của máy thì đóng. Nội dung và luật giữ của `ChatPanel`, chỉ bày lại:

- **Màn dọc**, từ trên xuống, chừa vùng an toàn: tiêu đề và ✕ (48), bốn tab ngang chia đều (44), vùng tin, lệnh nhanh (46, vuốt ngang), hàng nhập (58).
- **Bốn kênh** theo mục 3d. Tab Mật có số chưa đọc, mở tab là hết số.
- **Vùng tin:** tin mới ở đáy, tự cuộn khi đang ở đáy. Đang đọc tin cũ thì không cuộn, hiện nút "Tin mới" ở đáy vùng tin. Tên kênh tô màu theo kênh, tên người màu vàng nhạt, chữ 14,5. Chạm tin Mật là trả lời riêng người đó.
- **Lời hỏi mua** là dải ghim đầu vùng tin, có hai nút Bán, Không như cũ.
- **Lệnh nhanh:** đủ các chip đang có ở thanh chat HUD, cùng tác dụng. Chip nào mở bảng khác hoặc ra lệnh di chuyển thì đóng bảng chat.
- **Hàng nhập:** nút kênh (Chung, hoặc "Mật: {tên}"), ô "Nhập nội dung", biểu cảm, Gửi. Bàn phím ảo mở thì hàng nhập đứng ngay trên bàn phím, vùng tin co lại, lệnh nhanh ẩn. Gửi xong không đóng bảng.
- Mở bảng không tự bật bàn phím, chỉ bật khi chạm ô nhập.

Máy tính và điện thoại xoay ngang giữ bảng `ChatPanel` hiện tại. Xoay máy lúc bảng đang mở thì bảng đổi cách bày, giữ tab và chữ đang gõ.

## 3d. Bốn kênh chat trên một hàng (mọi cỡ màn)

Chủ dự án chốt 26/12/2026: gộp Rao bán và Chiến đấu vào Thế giới, nút chuyển kênh sát nhau và chỉ nằm trên một hàng. Áp cho khung chat trên HUD và bảng `ChatPanel`, cả máy tính lẫn điện thoại.

| Kênh | Gồm |
|---|---|
| Tổng hợp | mọi tin |
| Thế giới | tin Thế giới như cũ, **thêm Rao bán và Chiến đấu** (thua trận, boss, đồ hỏng, nhặt đồ) |
| Mật | tin nhắn riêng |
| Hệ thống | như cũ |

- Nhãn đầu tin vẫn ghi [Rao bán], [Chiến đấu] kèm màu cũ, hiện ở cả tab Tổng hợp và tab Thế giới, để gộp rồi vẫn phân biệt được.
- Hàng tab của khung chat: khe giữa hai nút 2 điểm, nút kéo giãn nằm cuối cùng hàng đó, cao bằng nút tab. **Không bao giờ xuống hàng**: khung hẹp thì nút co lại đều nhau. Khung thấp đi đúng một hàng tab, mép dưới giữ nguyên.

### 3e. Trạng thái code (26/12/2026)

**Đợt 2, HUD hết đè (đã làm):**

- Bỏ hàng thẻ đồng đội nổi. Bảng theo dõi có ba tab Nhiệm vụ, Truy nã, Tổ đội {n} và dải thu gọn (`Runtime/UI/HudParty.cs`); dòng thu gọn lấy việc đầu của bảng theo dõi kèm tiến độ "n/m" nếu dòng bước có. Nút Quản lý, Lập đội mở bảng Tổ Đội (`"party"`, tab qua `PartyPanel.Want`); nút Đi theo, Đứng canh gọi `Game.SetPartyMode`; ô phái dùng `PartyBadge`.
- `HudLayout.Layout()` xếp theo mục 3, số đo đổi từ điểm CSS sang đơn vị panel bằng `Hud.ptK`. Màn dọc: khung người chơi, icon trạng thái nối bên phải (tối đa 5, dư thì "+n"), minimap 90 × 78; hàng 2 là nút ☰ 46 × 30 và khung mục tiêu 240, tiền dưới minimap; hàng 3 là bảng theo dõi 212, mặc định thu gọn. Nút ☰ mở lưới 11 icon 6 cột không nền ngay dưới hàng 2 và cột tiền; lúc mở thì bảng theo dõi ẩn, chạm ra ngoài lưới hay chọn một icon thì lưới thu lại. Màn ngang và máy tính: nút ☰ 28 × 30 sát trái minimap thu, mở hàng 7 icon, mặc định mở, lựa chọn nhớ ở PlayerPrefs `lk_hud_icons` (không vào save); khung mục tiêu nằm giữa nút PK và icon đầu hàng, rộng 138, hẹp lại tới 120; bảng theo dõi rộng 172.
- Hộp boss thế giới, boss sư môn, phó bản (gồm mọi hộp dùng chung `dunBox`) do `PlaceBoxes` xếp mỗi khung theo chiều cao thật của phần đứng trên: màn dọc một cột ở mép trái, dưới bảng theo dõi hay lưới icon đang mở, rộng tối đa 92%; màn ngang, máy tính giữa trên, dưới khung mục tiêu và hàng icon, không lấn sang bảng theo dõi và cột minimap.
- Phần HUD dựng sau lúc đầu (hộp boss, phó bản, bảng chọn chiêu) chèn trước mốc `hud-mark`, nên luôn nằm dưới Tiểu Thế Giới và mọi bảng đang mở.
- Kiểm tự động: DevShot `-lk-hud <tệp> -lk-layout` chụp các cảnh (không đội, khóa mục tiêu, tụ chiêu, nút ☰, đội 5, đội 8 có người gục, hộp boss, phó bản) và in dòng `[LK layout]` của `Hud.LayoutCheck`: mọi cặp phần HUD đang hiện giao nhau quá 1 điểm (nút tròn tính theo hình tròn), và chiều cao phần trên của màn dọc.

**Chỗ lệch hoặc thiết kế chưa nói:**

- Code chưa có hộp chiến trường (bảng điểm chiến trường chưa làm), nên cột hộp hiện chỉ có ba loại; hộp chiến trường sau này thêm vào `PlaceBoxes`.
- Máy tính: khung mục tiêu rộng tới 200, bảng theo dõi giữ bề ngang cũ (320 đơn vị panel); số 138, 172 của mục 3 chỉ áp cho màn cảm ứng.
- Màn dọc: icon trạng thái hiện tối đa 5 nhưng ít hơn khi khoảng trống trước minimap hẹp (màn 390 điểm).
- Lưới icon màn dọc thu lại khi chạm bất kỳ chỗ nào ngoài lưới và nút ☰, kể cả phần HUD khác, không chỉ khung chơi.
- Chấm đỏ của nút ☰ màn ngang chỉ tính bảy icon hàng trên, vì bốn icon cột trái không bị nút này ẩn.

**Đợt 2b, phần dưới màn cảm ứng và bảng Trò Chuyện (đã làm):**

- Bốn kênh Tổng hợp, Thế giới, Mật, Hệ thống ở mọi cỡ màn (`Hud.CHAT_TABS`, `Hud.Pass`, hằng `TAB_ALL`, `TAB_WORLD`, `TAB_MAT`, `TAB_SYS`); tab Thế giới nhận thêm Rao bán và Chiến đấu, nhãn kênh hiện ở tab Tổng hợp và Thế giới trên cả khung HUD lẫn `ChatLines`. Hàng tab của khung chat không xuống dòng: nút co đều, khe 2 điểm, nút kéo giãn cuối hàng cao bằng nút tab.
- Hai ô bình rời hàng ô nhanh vào cụm chiêu ở cảm ứng: cùng tâm và bán kính với nút khinh công, màn dọc 42° và 63°, màn ngang 39° và 58°, cỡ bằng nút khinh công. Máy tính giữ hàng ô nhanh như cũ. Nút nói chuyện nhanh (NPC gần, thu hoạch, sạp) dời sang 180° của cùng vòng, vì góc cũ trùng ô bình.
- Ba ô bình (chủ dự án 02/01/2027): hàng dưới đáy bên trái cụm chiêu ở màn cảm ứng là thuốc sinh lực (sát cụm), thuốc nội lực, rồi thuốc sinh lực và nội lực (dòng `hm`, ô `Hud.qHm`) ở chỗ cũ của nút khinh công; hai ô đầu ghi số bình của dòng mình, hết thì vẫn tự uống dòng cả hai. Nút khinh công riêng bỏ ở màn cảm ứng: Khinh công cài vào ô bộ chiêu như chiêu khác (`Game.BarOk`, ô Khinh công ở tab Chiêu đã học của bảng Bộ chiêu), lần đầu tự xếp vào ô trống đầu tiên (`Game.LeapBarOnce`); ô giữ Khinh công chạm là nhảy, giữ hay kéo để nhắm như nút cũ. Máy tính giữ nút khinh công cạnh ô chuột phải, phím V.
- Joystick, núm và vùng chạm nhân 1,1 (`Hud.STICK_D`, `STICK_K`), giữ mép trái, mép dưới.
- Màn dọc: không hiện khung chat trên HUD; icon chat (`tro_chuyen` trên `de_icon`, 42 điểm) ở mép trái ngay trên joystick, số đỏ là tin Mật nhận được chưa đọc (đếm ở `Hud.MatUnread`, chỉ ở giao diện, không vào save; mở tab Mật là về 0), dòng trạng thái auto bên phải icon; thanh tụ chiêu, lên ngựa ra giữa màn ngay dưới chân nhân vật, rộng 180 cao 14, không chặn chạm. Lời hỏi mua lúc bảng chat đóng vẫn hiện Toast; bảng đang mở thì chỉ ghim ở đầu vùng tin.
- Màn ngang và máy tính: dòng trạng thái auto đứng hẳn trên mép khung chat, cách 6 điểm, đo mép thật của khung mỗi khung hình (kể cả lúc kéo giãn, mở lệnh nhanh, biểu cảm, có thanh tụ chiêu). Khung chat giữ chỗ và bề ngang cũ khi hai ô bình rời đi; riêng máy tính khung nhích lên trên dòng khung/giây ở mép dưới trái, vì trước đây đè lên dòng đó.
- Bảng Trò Chuyện màn dọc phủ kín lớp HUD theo mục 3c (`ChatPanel.RenderTall`): tiêu đề và nút đóng, bốn tab chia đều có số chưa đọc ở tab Mật, lời hỏi mua ghim đầu vùng tin, nút "Tin mới" khi đang đọc tin cũ, tên kênh tô màu theo kênh và tên người vàng nhạt, lệnh nhanh vuốt ngang, hàng nhập Chung hay "Mật: {tên}", biểu cảm, Gửi. Mở bảng không tự bật bàn phím. Lệnh nhanh dùng chung `ChatPanel.CHIPS` với thanh chat HUD; chip mở bảng khác hay làm nhân vật đi (Lập đội, Đi Tàng Kiếm, Sang ải, Rời ải) thì đóng bảng chat; chip Lập đội mở bảng Tổ Đội ở tab Lập nhanh. Xoay máy lúc đang mở thì bảng dựng lại theo cách mới, giữ tab và chữ đang gõ.
- Bàn phím ảo (việc 6): `LkKbInset` trong `LacKiemWeb.jslib` đọc phần bàn phím che đáy trang từ `visualViewport` (Safari iOS, bản cài lên màn hình chính và Chrome Android không thu `innerHeight` khi bàn phím mở); bảng Trò Chuyện màn dọc đệm đáy bằng phần đó trừ lề an toàn dưới, nên hàng nhập đứng ngay trên bàn phím, vùng tin co lại, lệnh nhanh ẩn. Chưa thử trên máy thật: cần chủ dự án thử trên iPhone (Safari và bản cài) xem hàng nhập có đứng sát trên bàn phím không, trang có bị cuộn lệch lên không.

**Chỗ lệch của đợt 2b:**

- Nhãn [Chiến đấu] giờ hiện cả ở tab Tổng hợp của khung HUD (trước chỉ nhãn các kênh trò chuyện), theo mục 3d.
- Số chưa đọc chỉ hiện ở icon chat màn dọc và tab Mật của bảng Trò Chuyện; hàng tab của khung chat HUD ở màn ngang không có số.

## 4. Bảng Tổ Đội

Khuôn, viền, tab, nút vàng dùng lại của bảng Thế Giới, ba cỡ: 1180 × 692, 800 × 430, 470 × 900. Mở từ nút Quản lý, Lập đội, và chip "Lập đội" trong bảng Trò Chuyện (màn ngang, máy tính: thanh chat). Ba tab:

### 4a. Đội của tôi

- Đầu tab: "{5}/8 người", "{5} lưu phái", hai nút **Đi theo | Đứng canh** (nút đang chọn nền vàng).
- Tám ô: máy tính và màn ngang 4 × 2, màn dọc một cột. Ô đầu là người chơi, nhãn "Đội trưởng", không có nút Kích.
- Mỗi thẻ: viền trên màu phái, huy hiệu tròn (đế `de_icon`, viết tắt phái), tên, "{phái} {nhánh}, cấp {n}", thanh máu, nút **Kích**. Gục thì thẻ mờ 75%, chữ đỏ nhạt "Gục, {12} giây nữa dậy"; vẫn kích được.
- **Kích hai bước ngay trong thẻ:** bấm Kích thì nút đổi thành "Thôi" và "Kích thật" (nền đỏ). Bấm chỗ khác là thôi. Không mở hộp thoại.
- Ô trống viền đứt "+ Mời thêm", bấm sang tab Mời người.
- Chân bảng: câu theo chế độ, nút **Giải tán** (đỏ tối) và nút vàng **Bổ sung đội** (sang Lập nhanh). Bấm Giải tán thì chân bảng đổi thành "Giải tán thật à? {4} người đang nhìn bạn." với nút Thôi, Giải tán.
- Chưa có đội: icon `to_doi`, "Đội đang có đúng một người", nút Mời người và nút vàng Lập nhanh.

### 4b. Mời người

- Hàng lọc: ô tìm tên, Tất cả, **Phái đội chưa có** (viền xanh), rồi mười phái. Điện thoại cuộn ngang một hàng.
- Mỗi người một hàng: huy hiệu phái, tên, nhãn "Hảo hữu" (vàng), "Phái mới" (xanh, khi đội chưa có phái đó), "{phái} {nhánh}, cấp {n}. Đang ở {map}.", điểm thân thiện (chỉ máy tính), nút **Mời**.
- Xếp: hảo hữu trước, rồi phái đội chưa có, rồi cấp gần người chơi.
- Không mời được thì hàng mờ và nút xám ghi lý do ngắn: Đang bày sạp, Ở đội khác, Đã vào đội, Đội đủ 8. Người offline không hiện, trừ khi tìm đúng tên.

### 4c. Lập nhanh

- "Lập đội để đi đâu?" rồi các thẻ có tranh đầu của tab Hoạt động: Luyện công (tranh `boss`), Tàng Kiếm Sơn Trang, Vạn Kiếm Trũng, Địa Huyền Cung, Thái Nhất Tháp, Lương Sơn, Kiếm Đãng Yến Vân. Dòng dưới tên là điều kiện đội đọc từ dữ liệu.
- Thẻ đang chọn viền vàng. Chưa đủ cấp thì tranh xám và ghi "Cần cấp {N}, đang cấp {M}", không chọn được.
- Chân bảng: nút phụ gọi đủ số người tối thiểu của nơi đang chọn ("Đội {5} người") và nút vàng "Đủ 8 người". Đã có đội thì gọi thêm, không thay người cũ. Xong thì về tab Đội của tôi.

### 4d. Trạng thái code (26/12/2026)

Đã làm bảng ba tab ở `Runtime/UI/Panels/PartyPanel.cs`, id `"party"`; tab mở chọn bằng `PartyPanel.Want` (0 Đội của tôi, 1 Mời người, 2 Lập nhanh) đặt trước `Panels.Open("party")`. Lõi thêm các lệnh công khai trong `Game.Party.cs`: `KickAlly(id Actor)`, `InviteById(id)` (giang hồ bật thì như `GhInvite`, tắt thì lấy trong dàn tổ đội), `InviteBlock(id)` trả mã lý do theo đúng điều kiện của `GhInviteWhy`, `SetPartyMode`, `PartyBusy`, cùng `PartyNeed`, `PartyLvlNeed`, `PartyLvlCap` đọc số người, cấp của từng nơi. Giải tán gọi `Disband()`, lập nhanh gọi `FormParty(n, nơi, 0)`; `FormParty` vốn bổ sung tới đủ n đồng đội và không thay người cũ, nên không phải sửa. Màu, chữ viết tắt phái ở mục 6 nằm ở lớp `PartyBadge` để tab Tổ đội của bảng theo dõi dùng chung.

Chỗ khác thiết kế hoặc thiết kế chưa nói:

- Khung, tab lớn, chân bảng dựng lại trong `PartyPanel` theo cùng số đo, màu của bảng Thế Giới; nút vàng dùng chung `GiftUi.GoldButton`. Không tách hàm khung chung khỏi `QuestsPanel.cs` để khỏi đụng tệp đó.
- Nút "Đội {n} người" ở Lập nhanh: Luyện công lấy số người của lệnh "pt" (5). Thái Nhất Tháp bản Thường đi một mình được, nên nút lấy mức bản Anh Hùng (4). Địa Huyền Cung quá cấp 99 cũng khóa thẻ, dòng dưới tên ghi "Chỉ nhận cấp 80 tới 99, đang cấp {M}". Tàng Kiếm khóa dưới mức thấp nhất (30).
- Nhãn lý do có thêm "Không online", chỉ gặp khi tìm đúng tên một người đang offline. Ô tìm tên tìm không dấu và theo chữ đầu như ô tìm của bảng Bản đồ.
- "{n} lưu phái" đếm theo nhánh như điều kiện vào phó bản; "Phái mới" và lọc "Phái đội chưa có" xét theo phái như lệnh lập đội.
- Ở chiến trường, danh sách đồng đội là bot phe mình chứ không phải tổ đội, nên bảng ghi "Đang ở chiến trường, tổ đội tạm giải tán." và xám mọi nút; lệnh `KickAlly`, `InviteById` cũng từ chối ở đó. Trong phó bản code không cấm kích, mời, giải tán, nên bảng để bấm được (mục 7).
- Chip "Lập đội" ở lệnh nhanh mở bảng ở tab Lập nhanh (lệnh `@party:2`); phần này đi cùng đợt 2b vì danh sách chip chuyển sang `ChatPanel.cs`. Nút "Mời đội" ở bảng Hảo hữu giữ nguyên.

## 5. Câu chữ

| Chỗ | Câu |
|---|---|
| Chân bảng, Đi theo | Cả đội đi theo bạn, đánh quái quanh bạn. |
| Chân bảng, Đứng canh | Cả đội đứng canh tại chỗ, chỉ đánh quái tới gần. |
| Hỏi giải tán | Giải tán thật à? {4} người đang nhìn bạn. |
| Chưa có đội, tiêu đề | Đội đang có đúng một người |
| Chưa có đội, câu dẫn | Người đó là bạn. Đồ nhặt được khỏi chia, nhưng gục thì cũng khỏi ai kéo. Bấm Lập nhanh để chọn chỗ đi, bạn đồng hành tự xếp. |
| Chân tab Mời người | Đội đang có {5}/8 người, {5} lưu phái. Chỉ mời được người đang online và rảnh. |
| Lọc phái không có ai | **Phái này đi vắng cả rồi** Chọn phái khác, hoặc chờ họ ăn cơm xong. |
| Lập nhanh, câu phụ | Người được xếp đều đủ cấp, ưu tiên phái đội chưa có. |
| Lập nhanh, đã có đội | Đội đang có {5} người, bấm là gọi thêm cho đủ. |
| Lập nhanh, chưa có đội | Bấm là có đội, khỏi đăng tin tuyển người. |

## 6. Màu và chữ viết tắt phái

Màu dưới đây chỉnh sáng hơn màu gốc để đọc được trên nền tối cỡ 18.

| Phái | Tắt | Màu | Phái | Tắt | Màu |
|---|---|---|---|---|---|
| Thiếu Lâm | TL | `#c8782a` | Cái Bang | CB | `#8a6a3c` |
| Võ Đang | VĐ | `#8d8a78` | Dương Gia | DG | `#a8322a` |
| Nga Mi | NM | `#c4708c` | Côn Lôn | CL | `#7f98b8` |
| Đường Môn | ĐM | `#3d7d6e` | Minh Giáo | MG | `#c25a20` |
| Ngũ Độc | NĐ | `#7a4bb0` | Thúy Yên | TY | `#5fae7c` |

## 7. Chưa chốt

- Trong phó bản có cho kích, mời, giải tán không: theo luật đang có của code; bị cấm thì nút xám kèm lý do.
- Chân dung thay huy hiệu chữ: chờ có tranh chân dung theo phái.
- Người bị kích có giảm thân thiện không: là luật, thiết kế không quyết.
