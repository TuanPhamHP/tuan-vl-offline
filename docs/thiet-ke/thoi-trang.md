# Thời trang (ngoại trang JX2): ba ô ngoại trang, Tủ áo Thiên Biến Tiếu, Mị lực, Uẩn Linh

Chủ dự án giao ngày 25/12/2026: làm đầy đủ tính năng Thời trang theo các bước nghiên cứu nguồn, tự viết tài liệu, so với hệ thống hiện tại và chỉnh điểm tiềm năng cho phù hợp, bám sát JX2 server gốc, tìm tài nguyên hình trong source offline, lên kế hoạch rồi code theo vòng; không hỏi chủ dự án, không build web, không deploy. Tài liệu này do agent tự viết và tự quyết. Chỗ tự quyết đánh dấu **[Đ]** để chủ dự án xem lại; khi phải chọn thì chọn theo server, rồi theo hướng cày lâu hơn (không hạ độ khó).

Ký hiệu nguồn: **[S]** bảng hay script của server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`); **[K]** dữ liệu client (`~/personal/jx2-assets/raw`, `catalog/`); **[V]** cẩm nang, tin tức VNG; **[T]** chuyên đề Trung Quốc (52pk, xoyo); **[G]** code game hiện tại; **[Đ]** tự quyết. Bản nghiên cứu gốc có đường dẫn từng dòng ở `~/personal/lackiem-scratch-backup/thoitrang-thucuoi/thoi-trang/` (`thoi-trang-jx2.md`, `game-hien-tai.md`, các tệp tsv đã giải mã, thư mục `dec/`).

Về tên gọi, tài liệu cũ của game đã dùng chữ "bậc ngoại trang" cho `gearTier` (hình đồ thật trên nhân vật 3D, `giao-dien/nhan-vat-3d.md`). Vì vậy trong code tính năng mới mang tiền tố `tt_` (thời trang) và lớp `ThoiTrang`, còn chữ trên giao diện giữ "Ngoại trang" như bản VNG **[Đ]**.

## 1. Ngoại trang trong JX2

- JX2 chia đồ mặc thành hai lớp. Nội trang mang chỉ số, ngoại trang quyết định hình. Tài liệu 52pk 2007 viết "内装表现装备数字属性，外装体现服饰外貌", VNG dịch thành "Hệ thống phục trang": hai bộ hệ thống, sáu món, ba món quyết định chỉ số và ba món quyết định ngoại hình **[T][V]**. Lời hướng dẫn trong client ghi "Ngoại trang: Dùng trang bị bên ngoài cho nhân vật, trang bị không mang thuộc tính" **[K]** (`raw/ui/7706d032.txt:16`).
- Món ngoại trang là genre 0, detail **108 nón, 109 áo, 110 quần** **[S]** (`settings/static_script/lib/item_define.lua:37-40`). Detail 111 "外套套装" có định nghĩa nhưng không có món nào. Ô mặc là ô số 6, 7, 8 (`EQUIP_POS_COAT_CAP`, `COAT_CLOTH`, `COAT_TROUSERS` trong `script/thuong/constants.lua:55-57`), nằm ở trang `PageUnderwear` của bảng nhân vật client **[S][K]**.
- JX2 không có ngoại trang vũ khí và không có áo choàng thời trang **[S]**. Áo choàng, huy chương, giày (detail 152–154) là Kim Xà, game đã làm (`kim-xa.md`). Trang sức đeo hông (detail 119–121, điểm Phong Hoa) là hệ riêng nằm chung trong tủ áo; game chưa có hệ này nên bỏ ở bản này **[Đ]**.
- Bảng món `settings/item/cap.txt`, `cloth.txt`, `shoe.txt` có 1.130 nón, 1.226 áo, 920 quần **[S]**. Mỗi bộ thường có bốn particular liền nhau, mỗi dáng người một món: dáng 1 nam tiêu chuẩn, 2 nam khôi ngô, 3 nữ gợi cảm, 4 kiều nữ. Cột phòng thủ và dòng thuộc tính trống ở mọi dòng. Cột "Số trang bị" có số 1–11 ở 456 món phái, nhưng `suit_attribute.txt` không có dòng nào cho các số này, tức không có thưởng bộ **[S]**.
- Cấp yêu cầu là 1 ở 2.968 món; lễ phục cưới, Tân Nguyên, Triều Hoa cần cấp 10, 11, 13, 15. 200 món ngoại trang phái có cột môn phái yêu cầu (1 Thiếu Lâm … 10 Thúy Yên), 8 món ghi "Tân thủ không thể dùng" **[S]**.
- Cờ giao dịch của 2.738 món là 2 (chỉ bán tiệm), 3.279 món không vứt được, giá 0. Độ bền ghi 360 hay 10–9.000, nhưng `abrade_rate.ini` chỉ mòn ô vũ khí, đầu, thân, đai, chân nên ngoại trang không mòn **[S]**.
- Không có nhuộm màu ở bất kỳ script, bảng hay giao diện nào **[S][T]**. Màu khác là món khác, ví dụ Linh Lung Trang có bản đỏ, vàng, hồng, tím, lam, lục.
- Hình của ngoại trang dùng cùng bảng mảnh người chơi với đồ thường: cột show_type (ví dụ `标准男头部001`) trỏ tới lưới `.mesh` và texture `.tga` trong `\image\player\` **[K]**. Icon ở `\image\item\cap|cloth|shoe\…a1.spr` (36 px) và `a0.spr` (lớn).
- Bảng nhân vật client có ô `CheckButton` "Hiển thị ngoại trang" **[K]** (`ui/3c652479.txt:604-615`). Trạng thái do client gửi, engine lưu; mặc định không ghi trong nguồn.

## 2. Ô, món và luật trong game

- **Ba ô mới** `tt_mu` (Ngoại trang nón), `tt_ao` (Ngoại trang áo), `tt_quan` (Ngoại trang quần) trong `c.Equip`, nằm ngoài `Items.SLOTS` như Kim Xà và Văn Sức, nên đồ rơi ngẫu nhiên, quà, auto không bao giờ sinh ra ngoại trang **[G]**. Thêm khóa vào `Char.Equip` không đổi hình dạng save.
- **Mẫu món** nằm trong `Jx2Data/items.tsv`, sinh bởi `Tools/Jx2Gen/gen_items.py` từ ba bảng client `cap.json`, `cloth.json`, `shoe.json`, nối sau Văn Sức để số ô icon của món cũ không đổi. Chỉ lấy món dáng 1 và dáng 3 (hai dáng game đã dựng, `Jx2Anims.BODIES`) và chỉ món có đủ lưới, texture riêng trong `catalog/player_parts.tsv`; món thiếu mảnh bị loại, không mượn mảnh của món khác như đồ thường **[Đ]**. Ngoại trang mang mảnh của chính nó, mượn mảnh sẽ làm hai món khác tên trông giống hệt nhau.
- **Yêu cầu mặc** (`Chars.EquipWhy`): cấp theo mẫu, giới tính theo mẫu, môn phái theo cột môn phái yêu cầu (cột mới `rsect` của bảng mẫu, đổi số phái JX2 sang id phái của game), món "Tân thủ không thể dùng" cần đã bái sư **[S]**. Dáng người không phải xét vì bảng đã lọc theo dáng.
- **Món không có chỉ số**: không phòng thủ, không dòng, không bộ, không cường hóa, không mòn (ô `tt_*` không nằm trong danh sách mòn `Game.WORN`), không sửa. Độ bền lưu bằng độ bền gốc của mẫu để `Chars.IsActive` coi là còn hiệu lực **[G]**.
- **Không bán, không phân giải, không rơi khi chết vì PK, auto không mặc, không bày sạp** **[S]**. Hàm chung `ThoiTrang.Is(it)` được thêm vào mọi chỗ đang lọc `KimXa.Is`, `VanSuc.Is` (bán hàng loạt, phân giải, auto bán, cường hóa thợ rèn, khoảng trị dòng, lực chiến). `Game.Sell` từ chối món ngoại trang. Món ngoại trang luôn bị khóa (`Item.Bind = true`) như đồ lấy từ tủ áo của server.
- **Id món**: ngoại trang lấy id riêng `ThoiTrang.ID0 + c.Mats["tt_nid"]`, không lấy `c.NextId` **[Đ]**. Lý do là id món là hạt giống RNG của dòng thuộc tính đồ thường (`Jx2Attrs.Roll`), nên phát ngoại trang lúc bái sư mà lấy `NextId` sẽ làm lệch dòng của mọi món rơi sau đó và đổi kết quả sim.

## 3. Hiển thị trên người

- `Chars.LookOf(c)` sau vòng ô thật ghi đè `Gear.HelmLook`, `ArmorLook`, `PantsLook` bằng `ItemTpl.Look` của món ở `tt_mu`, `tt_ao`, `tt_quan` khi nút "Hiển thị ngoại trang" đang bật. Ba ô độc lập: ô nào có ngoại trang thì đè mảnh đó, ô không có giữ mảnh của đồ thật **[Đ]**. Bậc và phẩm của đồ thật (`Gear.Helm`, `Armor`, `Pants`, `Model`) giữ nguyên.
- Cờ ẩn hiện là `c.Mats["tt_an"]` (1 là đang ẩn), mặc định bật hiển thị **[Đ]** vì server không ghi mặc định. Lệnh `Game.TtShow(bool)` đổi cờ, gán lại `Player.Look` và tăng `Rev`.
- `Gear` thêm ba chuỗi `HelmBase`, `ArmorBase`, `PantsBase` giữ mảnh của đồ thật. `Humanoid3D.SyncOutfit` tìm mảnh ngoại trang trước; tủ mảnh chưa nạp hay thiếu mảnh đó thì lùi về mảnh đồ thật thay vì mảnh gốc 000. `Jx2Wardrobe` thêm hàm `Has(list, name)` **[G]**.
- Mảnh ngoại trang nằm ở tủ mảnh riêng `Jx2Wardrobe_<dáng>_tt.asset`, mỗi dáng một gói `jx2-tt-<dáng>` (mục 10). `Humanoid3D` tìm mảnh ở tủ đồ thường trước rồi tới tủ ngoại trang; tủ ngoại trang chỉ tải lúc nhân vật lần đầu mặc ngoại trang (`Jx2Closet.GetTt`), trong lúc tải thì hiện hình đồ thật.
- NPC, quái và người chơi ảo không mặc ngoại trang ở bản này **[Đ]**: người chơi ảo, đồng đội dựng look một lần từ `BotChar`, sim và mốc không đổi.

## 4. Hạn dùng

- JX2 đặt hạn bằng `SetItemExpireTime(món, giây)` lúc tạo, hoặc theo cột giờ của bảng thưởng **[S]**. Hạn gặp trong nguồn: 7 ngày (tủ áo "1 Tuần", rương hôn lễ), 14 ngày (cột TimeLimit của gói VIP Ngự Các, áp cho gói chứ không cho món), 15 ngày (Vé Tiếu Y từ thẻ VIP), 30 ngày (tủ áo "1 Tháng", mọi món lấy ra khỏi tủ áo, cửa hàng đổi 720 giờ, Khiêm Vũ bao), 60 ngày (gói tân thủ, uẩn linh cấp 7 khảm thẳng), vĩnh viễn (bái sư, chuyển sinh, tủ áo "Vĩnh cửu").
- **[G]** `Item.Exp` kiểu `double?` là mốc hết hạn theo đồng hồ giờ thật `c.Epoch` (ms). Null là vĩnh viễn và không ghi ra JSON, nên save cũ không đổi. Món hết hạn thì mất như server: `Game.TtTick` mỗi giây game xét ô `tt_*` và túi, món quá hạn bị xóa, ghi nhật ký, gán lại `Player.Look`. Chạy bù thời gian vắng mặt cũng đi qua `Tick` nên hết hạn đúng lúc.
- Món có hạn không lưu vào tủ áo được ("Vật phẩm này không phải là vật phẩm vĩnh cửu, không thể lưu trữ", `ui/b22321f7.txt:298`) **[K]**.
- Thẻ đồ ghi "Hạn dùng còn N ngày (giờ)" hoặc "Vĩnh viễn".

## 5. Nguồn nhận

| Nguồn | Server | Game |
|---|---|---|
| Bái sư | `script/task/faction/faction_main_*.lua` trao áo và nón phái theo dáng: Thiếu Lâm 73 (dáng 1), 77; Võ Đang 74, 78, 82, 86; Cái Bang 75, 79, 83, 87; Đường Môn 76, 80, 84, 88; Nga Mi 81 (dáng 3), 85; Dương Gia 105–108; Ngũ Độc áo 125–128, nón 123–126 **[S]** | `JoinSect` mặc thẳng vào `tt_ao`, `tt_mu` khi ô đang trống, đầy thì vào túi; vĩnh viễn, khóa. Mặc thẳng là **[Đ]** để không chiếm ô túi của auto (sim không đổi). Côn Lôn, Minh Giáo, Thúy Yên không có quà bái sư trong script |
| NPC phái mới | buysell 112, 116, 120 của Mai Bất Dung (Côn Lôn), Phương Thất Phật (Minh Giáo), Hà Hài (Thúy Yên): nón, áo phái 530–537, giá 10.000 đồng **[S]** | Ba NPC đã có ở game (vai `yqshop`). Mai Bất Dung bán 530–533 (Côn Lôn), Phương Thất Phật bán 534–537 (Minh Giáo) theo lời dẫn của món, mỗi món 1 vàng, vĩnh viễn. Bảng buysell 120 của client không có ngoại trang nào cho Hà Hài nên Thúy Yên chưa có hàng **[Đ]** |
| Ngự Các, Kỳ Trân Các | Gói VIP 2/1/30557–30559 (Âm Hồn Kim, Tương Kiến Hoan, Thiếu Niên Du) 600 xu, dùng thì lưu thẳng ba món vào tủ áo vĩnh viễn (`item_collection_coat.lua`, idx 145–153); Khiêm Vũ Ngoại Trang Bao 2/1/3384 200 xu, ra ba món theo dáng hạn 30 ngày (`xianyuwaizhuang.lua`) **[S]** | Bán ở Ngự Các theo quy đổi xu × 2 linh thạch như mọi món (`Shops.LsTOf`): gói VIP 1.200, Khiêm Vũ 400; bản khóa gấp `LSK_RATE` |
| Ngự Các, Tình Duyên | Rương y phục hôn lễ 2/1/552, rương trang sức 551, lễ phục chủ hôn 553, 100 xu, hạn 7 ngày **[S]** | Bán 200 linh thạch. Script mở rương không có trong bản server bung, nên rương y phục ra lễ phục tân lang 109/538 hay tân nương 109/540, rương trang sức ra mão 108/538 hay 108/540 theo dáng, hạn 7 ngày **[Đ]**; rương lễ phục chủ hôn chưa làm |
| Tủ áo Thiên Biến Tiếu | Mua bằng Điểm Tiếu Y ba mức (mục 6) | Như server |
| Chuyển sinh | `script/online/chuyen_sinh/translife_head.lua`: mỗi lần chuyển sinh trao bộ ba món có dòng theo hướng Long Tử, Hổ Tử, Phụng Tử, Ưng Tử, xóa bộ lần trước (bảng `tb_translife_cloth_cs6_nhanlai`, `cs7`: mỗi món ghi cấp dòng và mã dòng) **[S]** | Chưa làm: trùng sinh của game không có bước chọn hướng và không khớp số lần chuyển sinh của JX2 (mục 14) |
| Cửa hàng đổi 3001, 3071, 3074–3076 | Cổ Linh Thạch, Phong Hoa, danh vọng ba thế lực **[S]** | 3071 (cùng phần trả phiếu của 3128) làm thành thẻ Phong Hoa của Tủ áo, không có NPC (chủ dự án chốt 27/12/2026, mục 15.8); 3001 làm ở vòng T12; 3074–3076 làm ở `danh-vong.md` |
| Sự kiện theo ngày | Giáng sinh, Tết, Thất tịch, công thành, 3v3, tân thủ 60 ngày | Không làm (sự kiện đã qua) |

## 6. Tủ áo Thiên Biến Tiếu

- **Món mở tủ**: Tủ áo Thiên Biến Tiếu 2/1/30494 (`script/item/item_yunling_box.lua`), dùng là mở giao diện `Collection` khi công tắc `SYS_SWITCH_QIANBIAN_BOX` (số 8) bật; server VN bật (`script/system_switch_config.lua`) **[S]**. Server tự phát tủ một lần khi đăng nhập (`show_yunling_box_login_message` trong `global/playerloginin.lua`) và NPC Lưu Tư Anh ở Dương Châu (map 150, (1668, 3225), `autoexec.lua:2455`) phát lại khi lỡ mất. Nhận tủ thì tự học ba uẩn linh "Sơ chiến" (idx 1–3).
- **[G]** Tủ là món hàng `tu_ao_tbt` (một ô túi, khóa). `App` gọi `Game.TtLogin()` một lần sau khi nạp save: chưa nhận lần nào (cờ `c.Mats["tt_box"]`) thì phát tủ và ba phối phương Sơ chiến. Sim và test không gọi, nên túi của auto không đổi **[Đ]**. Nút "Mở" của tủ trong Túi đồ mở bảng Tủ áo, tủ không mất. NPC Lưu Tư Anh chưa thêm ở bản này vì bảng NPC sinh từ `jx2link.py`; khối Ngoại trang của bảng Nhân vật có nút Tủ áo, không còn tủ thì nút đổi thành "Nhận tủ áo" **[Đ]**.
- **Bảng món** `settings/item/collect/coat.txt` có 463 món (1.816 dòng, bốn dáng), bản client `raw/settings/79fa6d30.txt` có 313 món cùng ItemIndex **[S][K]**. Cột: ItemIndex, BodyType, GroupName, GDP, SellType, SellPrices (ba giá 1 Tuần, 1 Tháng, Vĩnh cửu), PopPrice, GiftPrice, Not4Sale, Charm.
- **Giá**: server ghi "1;1;1" ở 1.324 dòng, tức số giữ chỗ; client ghi 300/900/2.700, 200/600/1.800, 100/300/900, 1.500/4.500/13.500 và 9.999 là không bán (Tiền Long, Hỏa Phụng… chỉ thu thập), khớp cẩm nang VNG "thuê 1 tuần 100 điểm, 1 tháng 300, vĩnh viễn 900" **[K][V]**. **[Đ]** Món có ở client lấy giá, Not4Sale và Charm của client; 150 món chỉ có ở server (idx 341–464, giá "1400;5600;999999" và "3000;9000;999999") lấy giá server, mức Vĩnh cửu 999.999 coi là không bán vĩnh viễn, Charm 0 vì server để trống.
- **Mua** (trang Bán): chọn một trong ba hạn, trừ Điểm Tiếu Y, nhận món đúng dáng của người chơi vào túi, hạn 7 ngày, 30 ngày hay vĩnh viễn. Mua Vĩnh cửu thì món còn tự lưu vào tủ (cẩm nang 05/05/2016: mua vĩnh cửu nhận ngoại trang 30 ngày và được lưu vào tủ) **[V]**: game làm theo cẩm nang, nhận bản 30 ngày và lưu vào tủ.
- **Lấy ra** (trang Đã có): món đã lưu lấy ra không giới hạn số lần, mỗi lần một bản hạn 30 ngày, khóa (`_about` của `item_yunling_box.lua`) **[S]**. PopPrice của bảng (4 hay 10) là giá lấy ra; cẩm nang VNG ghi "lấy lại từ Tủ Áo Nhỏ mỗi lần 4 vàng" **[V]**, nên game thu PopPrice vàng mỗi lần lấy **[Đ]**.
- **Thu vào** (trang Thu thập): đem món vĩnh viễn trong túi vào tủ, món biến mất khỏi túi và tủ đánh dấu đã có; món có hạn bị từ chối.
- **Lưu**: đã có của món idx ghi ở `c.Mats["ta_<idx>"] = 1`; Điểm Tiếu Y ở `c.Mats["tieu_y"]`. Không đổi hình dạng save.
- **Thú cưỡi trong tủ**: game giữ mô hình danh sách `Char.Mounts`, ngựa không thành món trong túi. Trang Thú cưỡi của tủ liệt kê ngựa đang có qua `Mounts.Get` kèm mị lực `MountDef.Charm`, chỉ để xem và tính Mị lực; cưỡi, cất ngựa ở ô thú cưỡi của bảng Nhân vật (`docs/thiet-ke/thu-cuoi.md`) **[Đ]**.
- **Thử áo**: client cho thử áo trên mô hình xoay ở trang Bán. Game có chân dung 3D mặc thử ở mọi thẻ của tủ (vòng T8, T14; mục 15.7).
- **Vé Tiếu Y** Vàng, Bạc, Đồng 2/1/30491–30493 đổi 1.000, 100, 10 Điểm Tiếu Y (`item_yunling_qianbianquan.lua`) **[S]**. Server không bán vé ở Ngự Các; nguồn là thẻ VIP Bạch Kim (hạn 15 ngày), hộp đền bù, sự kiện thu thẻ, hộp Tỷ võ đại hội, đua top server. Game chưa có các hệ đó. **[Đ]** Nối vé vào hai hệ sẵn có có tính chất "thưởng đợt" gần nhất: Rương Vàng Boss thế giới mỗi ngày (Vé Tiếu Y Đồng 30%, Bạc 5%) và Túi cao thủ của Boss sư môn (Vé Đồng 20%, Bạc 3%), gieo bằng RNG riêng của rương. **Vé Vàng [Đ]** (26/12/2026): server phát Vé Vàng ở rương Đại Hội Tỷ Võ (`biwudahui/tournament/item/item_box.lua`: "Sư môn phong thưởng bảo rương" miễn phí Vàng 245, Bạc 1.000; bản trả phí và rương Tỷ Võ trả phí Vàng 200, Bạc 500), tiệm Phúc Lợi Bang 3097 (không script nào mở), liên server. Game chưa có Đại Hội Tỷ Võ, nên Vé Vàng ra ở Túi cao thủ Boss sư môn (cùng là thưởng sư môn) với xác suất Bạc nhân 245/1.000, tức 0,735%; rương Vàng Boss thế giới không ra Vé Vàng vì rương miễn phí của Tỷ Võ không có. Vàng xét sau Bạc, Đồng trong cùng một lần gieo nên lượt gieo cũ ra đúng như trước. Nghĩa là tủ áo là nội dung cày lâu: một món vĩnh viễn giá 2.700 điểm cần vài tháng điểm danh boss.

## 7. Mị lực (điểm quyến rũ)

- "Điểm quyến rũ để đánh giá vẻ ngoài, không liên quan đến lực chiến"; chỉ món vĩnh viễn đã thu vào tủ áo mới cộng; ba nguồn ngoại trang, thú cưỡi, trang sức **[K]** (`ui/9a1382f9.txt:326`).
- Chín cấp theo tổng điểm (client, cẩm nang VNG 15/07/2016) **[K][V]**:

| Điểm | Nam | Nữ |
|---|---|---|
| 0 | Tổng Giác Thiếu Niên | Đậu Khấu Niên Hoa |
| 5.000 | Phiên Phiên Quân Tử | Yểu Điệu Thục Nữ |
| 15.000 | Hạc Lập Kê Quần | Doanh Doanh Thu Thủy |
| 30.000 | Ngọc Thụ Lâm Phong | Lưu Phong Hồi Tuyết |
| 55.000 | Mạo Thắng Phan An | Trầm Ngư Lạc Nhạn |
| 95.000 | Tuyệt Thế Phong Lưu | Khuynh Quốc Khuynh Thành |
| 150.000 | Túy Ngọc Đồi Sơn | Quốc Sắc Thiên Hương |
| 220.000 | Di Thế Độc Lập | Di Thế Độc Lập |
| 305.000 | Duy Ngã Độc Tôn | Duy Ngã Độc Tôn |

- Charm của ngoại trang lấy theo client (5–200 mỗi món; tổng dáng 1 là 17.910, dáng 3 là 18.090) **[K]**; server để trống cột này **[Đ]**. Charm của ngựa lấy từ `MountDef.Charm` khi phần Thú cưỡi thêm trường đó (bảng `collect/horse.txt`, 15–2.500); chưa có thì 0.
- Mị lực chỉ hiện ở bảng Nhân vật và Tủ áo, không cộng chỉ số **[S]**. Tiệm quyến rũ (equip_shop 3080) cần "điểm dùng được" (task 3463) và bán hộp ngoại trang, ngựa, trang sức game chưa có; **[Đ]** không làm ở bản này. Bảng xếp hạng tháng cũng không làm (game chơi một mình).

## 8. Uẩn Linh

- Món uẩn linh genre 0 detail **148 (nón), 149 (áo), 150 (quần)**, 154/161/156 món ở `settings/item/cixiu.txt`, script `\script\item\cixiuwenshi.lua` **[S]**. Bảng phối phương `settings/item/collect/coat_enchants.txt` có 399 dòng, 26 nhóm, cấp món 1–8, mỗi nhóm bản nón, áo hay quần; mỗi dòng trỏ một dòng thuộc tính `item_attribute` (cột AttributeIndex, AttributeLevel).
- **Gắn**: giao diện `CommonEnhanceItem` theo `common_enhance_embroidery.txt` cho một món 148/149/150 lên một món 108/109/110 cùng phần, tỉ lệ 100% **[S]**. Mỗi món ngoại trang mang một uẩn linh, gắn mới thì thay **[Đ]**. Uẩn linh cấp 7 trở lên khảm thẳng lên ngoại trang hạn trên 60 ngày (hay vĩnh viễn) thì hạn còn 60 ngày **[S][V]**.
- **Không gỡ được**: server không có script hay bảng nào gỡ, tách uẩn linh khỏi ngoại trang; `cixiuwenshi.lua` chỉ có hai việc "gắn linh tính" và "lưu trữ", engine ghi đè uẩn linh cũ khi gắn mới **[S]**. Game làm như vậy: muốn đổi thì khảm uẩn linh khác lên, uẩn linh cũ mất (`ThoiTrang.UL_REMOVE = false`).
- **Lưu vào tủ** (phối phương): đem món uẩn linh vào tủ áo, tốn vàng và Khắc bản (2/1/30373) theo cấp món: cấp 1 10 vàng; cấp 2 20 vàng và 2 Khắc bản; cấp 3 40 và 4; cấp 4 5 và 10; cấp 5 100 và 20; cấp 6 900 và 40; cấp 7 1.000 và 50 (`t_collect_consume` của `cixiuwenshi.lua`) **[S]**; cấp 8 bảng không ghi, lấy như cấp 7 **[Đ]**. Đã lưu thì mỗi lần lấy ngoại trang ra khỏi tủ đính kèm được uẩn linh đó, trả PopCost của dòng: cấp 4 3 Huân chương anh hùng (2/1/30499) và 3 Tinh Hoa Uẩn Linh cấp 4; cấp 5 30 và 6; cấp 6 200 và 9; cấp 7–8 100 vàng và 5 Huân chương (`coat_enchants.txt` cột PopCost) **[S]**. Lưu ở `c.Mats["ul_<idx>"] = 1`. Nhận tủ thì có sẵn ba phối phương Sơ chiến (Tất cả thuộc tính +1).
- **Tách** (`equip_recycle.txt` dòng 27–35, giao diện EquipRecycle ở mục "Trang bị tách" của Chủ tiệm vũ khí bảy thành): uẩn linh cấp 4, 5, 6 tách ra 1 Tinh Hoa Uẩn Linh cùng cấp, không khóa, không tốn tiền; cấp 1–3 và cấp 7–8 không tách được **[S]**. Game tách uẩn linh trong ngăn tủ áo, phải đứng gần Chủ tiệm vũ khí (vai `smith`, như Tách Văn Sức), bấm hai lần để xác nhận.
- **Tiệm đổi** (`equip_shop.txt`, `equip_shop_goods.txt`, `equip_shop_exchange.txt`; sinh ở `ThoiTrangData.UL_SHOPS`, `UL_EX` bằng `gen_thoitrang.py`) **[S]**:

| Tiệm | Hàng | Giá mỗi món | Cách mở trên server | Game |
|---|---|---|---|---|
| 3004, 3005, 3006 "Đổi Uẩn Linh đầu quán, y phục, hạ y cấp 1" | 17 uẩn linh nón, áo, quần cấp 1 mỗi tiệm | 40 Cổ Linh Thạch (đổi 30026) | Menu Tụ Bảo của Hắc Tổng Quản, Nhậm Doanh Doanh ở Phượng Tường (`equip_shop_talk.lua` `OnOpenShopGroup1`); dùng Cổ Linh Thạch (`gulinshi.lua`) mở thẳng nhánh này | Có |
| 3007–3009 cấp 2 | 17 mỗi phần | 10 Cổ Linh Ngọc + 10 Khắc bản (30074) | Nhánh Cổ Linh Ngọc của menu Tụ Bảo, dùng Cổ Linh Ngọc (`gulinyu.lua`) | Có |
| 3010–3012 cấp 3 | 17 mỗi phần | 50 Cổ Linh Ngọc + 50 Khắc bản (30076) | Như trên | Có |
| 3013–3021 "Thiên Huyễn cấp 1/2/3 đổi Uẩn Linh đầu khôi, y, hạ y" | đúng hàng của Tụ Bảo cùng cấp, cùng phần | 1 Thiên Huyễn Khắc Bản cùng cấp (2/1/30406–30408), món khóa | Dùng Thiên Huyễn Khắc Bản (`equip_shop_qianhuan.lua`) | Có |
| 3040, 3041, 3042 "Tiệm Uẩn Linh Cấp 4/5/6" | 49 uẩn linh cấp 4/5/6 cả ba phần | 16 Tinh Hoa Uẩn Linh cùng cấp, món khóa | Dùng Tinh Hoa (`4ji_yunling_jinghua.lua`…) | Có |
| 3074, 3075, 3076 danh vọng Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai | Tinh Hoa 4 (40 vàng, danh vọng ≥ 2.000), Tinh Hoa 5 (160 vàng ≥ 2.000 hay 120 vàng ≥ 6.000), Tinh Hoa 6 (1.200 vàng ≥ 6.000 hay 900 vàng ≥ 13.000); uẩn linh cấp 7 nón (3074), áo (3075), quần (3076): 100 Huân chương + 100 Hào Hiệp Lệnh + 3.200 vàng (≥ 13.000) hay 75 + 75 + 2.400 vàng (≥ 24.000) | | NPC Thiên Khải, Đạp Vân, Lâm Gia Thành ở map 6300 (`missions/yp/pop_ex.lua`); danh vọng pop 3, 4, 5 (task 3327–3329) từ nhiệm vụ dẫn nhập, ba nhiệm vụ ngày mỗi phe (+100), nhiệm vụ tuần | Có: ba danh vọng làm theo server ở `danh-vong.md` (26/12/2026); hàng mở theo `c.Mats["dv_<task>"]` |
| 3115 danh vọng Quán Trọ Long Môn | uẩn linh cấp 8 | | Không vào được: `g_tEquipShop` không có 3115, task 3581 không ai ghi | Không làm |
| 3001 Tiệm tạp hóa Cổ Linh Thạch | Khắc bản | 30 Cổ Linh Thạch (30024) | Menu Tụ Bảo, dùng Cổ Linh Thạch | Có (chỉ hàng Khắc bản) |
| 3029 Cửa hàng Huân Chương Anh Hùng | Khắc bản | 1 Huân chương anh hùng (31139), đổi tới 100 một lần | Dùng Huân chương anh hùng (`kuafu_battle/item/item_yx_shop.lua`) | Có (chỉ hàng Khắc bản; Lôi Hổ Dũng Sĩ đã ở bàn đổi thưởng chiến trường) |
| 3026 Cửa hàng Ma Tinh Tạp Hóa | Thiên Huyễn Khắc Bản cấp 1, 2 | 100 Ma Tinh + 10 vàng; 300 Ma Tinh + 30 vàng; món khóa (30201, 30202) | Dùng Ma Tinh (`zq_battles/item/item_mojing.lua`) | Có (chỉ hai khắc bản) |

- **[Đ] Chỗ đặt tiệm**: mọi tiệm trên nằm ở thẻ Uẩn Linh của bảng Tủ áo, không cần đứng gần NPC, vì server cũng mở tiệm khi dùng vật liệu ở bất cứ đâu. Uẩn linh đổi về vào ngăn Uẩn Linh của tủ (`c.Mats["uln_<idx>"]`, không chiếm ô hành trang); hạn 720 giờ của món uẩn linh bỏ vì uẩn linh không nằm trong hành trang **[Đ]**. Phối phương game chưa có tác dụng (dòng kích hoạt) không bày.
- **Cấp cao hơn**: cấp 4–6 chỉ đổi bằng Tinh Hoa; cấp 7 chỉ ở tiệm danh vọng; cấp 8 chỉ có ở tiệm Long Môn không vào được và ở chuyển sinh 9–10 của KSG (`ksgvn/libs/lib_reborn.lua`) **[S]**. Server không có ghép hay nâng cấp uẩn linh.
- **Vật liệu** (món hàng xếp chồng trong `c.Mats`, thẻ ở `ThoiTrang.LOOKS`, icon atlas ô 107–114): Cổ Linh Ngọc `co_linh_ngoc`, Khắc bản `khac_ban`, Thiên Huyễn Khắc Bản cấp 1–3 `thien_huyen_kb1..3`, Tinh Hoa Uẩn Linh cấp 4–6 `tinh_hoa_ul4..6`. Nút Mở ở Túi đồ mở thẻ Uẩn Linh của Tủ áo ở đúng mục, cấp. Nguồn nhận ở bảng mục 8a.
- **Thao tác trong game**: ở thẻ Uẩn Linh, mục Ngăn có uẩn linh đang giữ: khảm thẳng lên ngoại trang đang mặc cùng phần, lưu thành phối phương (vàng, Khắc bản theo cấp), phân giải cấp 4–6 ra Tinh Hoa. Ở thẻ Đã có, chọn phối phương đã lưu cho từng phần rồi bấm Lấy ra thì món ra kèm uẩn linh đó, trả thêm PopCost của phối phương. Món mang `Item.Ul` (idx phối phương) và hiệu ứng ở `Item.Affix`.
- **Các nhóm** (trị đã chia 10, theo cấp món 1…8) **[S]**:
  - Năm nhóm một tiềm năng (Liệt Nham Sức mạnh, Phá Không Nội công, Toái Kiếm Gân cốt, Tật Phong Thân pháp, Tấn Vũ Linh hoạt): +15, 30, 50, 60, 75, 95, 115, 150; cấp 7, 8 thêm Bạo phòng 10, 15.
  - Mười nhóm hai tiềm năng (Thần Lực, Cuồng Nhận, Lăng Nhuệ, Hải Tâm, Hải Vận, Linh Viên…): +10, 18, 30, 36, 45, 54, 75, 98 mỗi tiềm năng; cấp 7, 8 thêm Giảm thương bạo kích 30, 45.
  - Vô Lượng (quần) Sinh lực 5/10/15 %, từ cấp 4 thêm Gân cốt; Mục Minh (quần) Nội lực %; Ứng Tập (nón) Chính xác 100…840; Linh Tâm (nón) Né tránh 30…600; Nộ Ngâm (áo) Công kích 3/7/11 %; Xuyên Vân (áo) cấp 4–8 Sát thương +110…500.
  - Lang Tiêu, Lạc Nhật, Chỉ Chiến và Xuyên Vân cấp 1–3 là dòng kích hoạt khi đánh hay khi bị đánh (`npc_event_2_magic`, `be_attacked_2_magic`); game chưa có kiểu kích hoạt này cho đồ (Jx2Attrs chỉ nhận điều kiện 0, 2, 5) nên không bày **[Đ]**.
  - Sơ chiến: Tất cả thuộc tính +1.

## 8a. Nguồn vật liệu uẩn linh

Bảng tra nguồn đầy đủ (đường dẫn từng dòng) ở `~/personal/lackiem-scratch-backup/thoitrang-thucuoi/uan-linh/ghi-chep.md`. Trên server nhiều nguồn là sự kiện đã qua hay hệ đã tắt; game chỉ nối nguồn còn chạy, hệ game chưa có thì ghi chờ.

| Vật liệu | Nguồn server còn chạy | Nguồn đã tắt, sự kiện | Game |
|---|---|---|---|
| Cổ Linh Thạch 2/1/30368 | không có (chỉ GM) | Thông Thiên Huyễn Cảnh lá miễn phí (switch 4 tắt), gtask 83, Thiên Tầm Tháp 2016, sự kiện VNG | Lá miễn phí Kim Rương Vạn Kiếm Trũng (chủ dự án chốt 25/12/2026, `TrangBiBo.ClChance`) |
| Cổ Linh Ngọc 2/1/30369 | không có | gtask 84 "Vượt Thông Thiên Huyễn Cảnh 4 lần" (tuần, 12 triệu kinh nghiệm + 2 Cổ Linh Ngọc), Thiên Tầm Tháp 2016, sự kiện | gtask 84 ở Thánh Nữ Nhậm Doanh Doanh (Phượng Tường): vượt Hồn Đoạn Thông Thiên Đỉnh 4 lần trong tuần, trả được 12 triệu kinh nghiệm JX2 và 2 Cổ Linh Ngọc (`ThongThien.TASKS`, `docs/thiet-ke/thong-thien-thai-hu.md`); trước 27/12/2026 tạm đếm Vạn Kiếm Trũng ở Hắc Tổng Quản |
| Khắc bản 2/1/30373 | tiệm 3029 (1 Huân chương anh hùng), tiệm 3001 (30 Cổ Linh Thạch) | Thông Thiên Huyễn Cảnh nhóm tạp vật, Lương Sơn rương IB (chú thích), Olympic 2016 | Hai tiệm đổi ở mục Vật liệu |
| Thiên Huyễn Khắc Bản cấp 1, 2 | tiệm 3026 (Ma Tinh + vàng) | Rương Lương Sơn `box.lua` tClause4 (cấp 1, 0,5%): không chạy, vì `tMission:dropBox` chỉ gắn `box.lua` khi nIB = 0 mà mọi lời gọi như vậy đã bị chú thích, chỉ còn Rương Hảo Hán (`box_ib.lua`); 3v3, Olympic, sự kiện | Tiệm 3026 ở mục Vật liệu (Ma Tinh từ thưởng 7 lượt Tàng Kiếm) |
| Thiên Huyễn Khắc Bản cấp 3 | không có | sự kiện | Chờ |
| Tinh Hoa Uẩn Linh cấp 4–6 | tiệm danh vọng 3074–3076, tách uẩn linh cùng cấp, thưởng mùa 3v3 (Tinh Hoa 6), thẻ VIP | cdkey 2017, sự kiện | Tách (mục Ngăn, gần Chủ tiệm vũ khí); tiệm danh vọng 3074–3076 mua bằng vàng khi đủ danh vọng phe (`danh-vong.md`); 3v3, thẻ VIP chờ |
| Huân chương anh hùng 2/1/30499 | chiến trường, Vạn Kiếm Trũng, Lương Sơn, Địa Huyền Cung, Thái Nhất Tháp, Thiên Môn Trận… | | Đã có (chiến trường, Vạn Kiếm Trũng, Kiếm Đãng) |
| Hào Hiệp Lệnh 2/95/2084 | | | Đã có (phụ liệu Chiết Xung Xã) |

## 9. So thang tiềm năng và quy đổi chỉ số

- **Tiềm năng từ cấp** theo `uplevel.txt` (`Attrs.PotAt`, vòng A của Văn Sức): tổng điểm tự phân ở cấp 30 là 120, cấp 60 là 333, cấp 90 là 636, cấp 99 là 744; mỗi tiềm năng tự phân tối đa 350 (450–650 sau Phục Sinh), tổng mỗi thuộc tính trần 999 **[G]**.
- **Đồ thường** quy dòng tiềm năng JX2 sang thang của game qua `Jx2Attrs.Line`: trị bằng `CURVE[k].Max(cấp đồ) × trị gốc / trị trần của dòng`. Dòng Sức mạnh trần ở đồ cấp 60 là +32, cấp 90 là +47; dòng cố định nhân thêm `FIXED_K` 0,6. Kim Xà, Văn Sức, đồ sư môn và chiến trường lấy đúng trị bảng chia 10 (dòng "raw"): Văn Sức cấp 1 Hoàn Mỹ +33 mỗi tiềm năng **[G]**.
- **Uẩn linh lấy đúng trị bảng như Văn Sức thì quá mạnh với game**: ba món cấp 3 cùng nhóm Liệt Nham cho +150 Sức mạnh, bằng 24% tổng tiềm năng của cấp 90 và 43% trần tự phân, trong khi đó là cấp mua được bằng Cổ Linh Thạch; ba món cấp 8 cho +450, vượt trần tự phân. Món ngoại trang lại không chiếm ô đồ nào (cộng thêm trên sáu ô thường).
- **Quyết định [Đ]**: uẩn linh đi qua `Jx2Attrs.Line(dòng, cấp dòng, 0,5, cấp đồ, FIXED_K, raw)`: khóa chỉ số theo `Jx2Attrs.MAGIC`, tên và loại phần trăm hay điểm theo `CURVE`, trị gốc chia 10 như đồ JX2 khác rồi nhân `FIXED_K` 0,6 như dòng cố định của đồ thường. Không thêm hằng số mới. Kết quả: Liệt Nham cấp 1/2/3 cho +9/18/30 mỗi món (ba món cấp 3 +90, tức 14% tổng tiềm năng cấp 90, ngang hai dòng tiềm năng tốt của đồ cấp 90); cấp 8 +90 mỗi món. Vô Lượng cấp 1–3 Sinh lực +3/6/9 %; Linh Tâm cấp 1–3 Né tránh +18/42/60; Nộ Ngâm Công kích +1,8/4,2/6,6 %. Sơ chiến (Tất cả thuộc tính +1) nhân 0,6 rồi làm tròn ra +1.
- Kết luận về thang tiềm năng: không phải chỉnh `Attrs`, trần tự phân hay đường cong của đồ thường. Uẩn linh cộng vào phần "từ đồ", không chặn bởi trần tự phân 350 nhưng vẫn kẹp trần 999 mỗi thuộc tính (`Jx2Combat.ATTR_CAP`). Mức 0,6 làm uẩn linh yếu hơn bản gốc, đúng hướng giữ độ khó; uẩn linh cấp 4 trở lên có nguồn đầu vào từ 26/12/2026: Tinh Hoa mua bằng vàng ở ba tiệm danh vọng khi danh vọng phe từ 2.000 (cấp 4, 5) hay 6.000 (cấp 6), uẩn linh cấp 7 từ 13.000 (`danh-vong.md`).
- Ngoại trang chuyển sinh (vòng V8) có dòng gắn sẵn cấp 1–7 theo `translife_head.lua`; cùng quy đổi như trên.
- `CalcStats` không phải sửa: nó duyệt mọi khóa của `c.Equip`, nên `Affix` trên món ngoại trang tự được cộng. Món không gắn uẩn linh có `Affix` rỗng, nên nhân vật không mặc gì hay chỉ mặc ngoại trang trơn có chỉ số giống hệt trước, sim không đổi.

## 10. Tài nguyên

- **Icon vật liệu uẩn linh**: ô 107–114 của `goods-icons.png` (Cổ Linh Ngọc `古灵玉a0`, Khắc bản `wenshi\幻变刻板a0`, Thiên Huyễn Khắc Bản `wenshi\1级花纹刻版a0`…, Tinh Hoa `wuxing\element_5/3/1a0`), tranh lớn a0 của client; không cần agent thiết kế vẽ. Icon từng món uẩn linh (`wenshi\emb_cap|cloth|shoe<n>a0`) đã bung ở vòng T14 (mục 15.7): 423 uẩn linh của game dùng 77 tranh, mỗi tranh một tệp `Resources/Icons/TuAo/u<mã băm>.png` như icon thú cưỡi, không vào atlas.
- **Icon**: cột `icon_small` (a1) của ba bảng vào atlas `item-icons.png` như đồ thường (khoảng 1.000 icon mới, atlas dài thêm khoảng 18 hàng). Icon món hàng (Tủ áo, Vé Tiếu Y, gói VIP, Khiêm Vũ, rương hôn lễ, uẩn linh, Khắc bản, Cổ Linh Ngọc) lấy tranh lớn a0 của client vào atlas `goods-icons.png` (`gen_goods.py`) từ ô 78 trở đi (ô 0–77 đã dùng ở HEAD 042f052; agent Thú cưỡi cũng lấy ô nên kiểm lại ngay trước khi commit). Icon uẩn linh: `\image\item\wenshi\emb_cap|cloth|shoe<n>a0.spr`.
- **Mảnh hình**: `gen_items.py` ghi dòng `part` của mảnh ngoại trang vào `Jx2Data/wardrobe.tsv` với loại riêng `coat` (cột đầu), để `Jx2HeroImport.BuildWardrobe` dựng tủ mảnh thứ hai `Jx2Wardrobe_<dáng>_tt.asset` ở `Assets/Game/Art/Jx2/<dáng>/tt/`. Ước lượng khoảng 742 mảnh mới (648 lưới, 500–580 texture) cho hai dáng, 6–8 MiB mỗi dáng sau nén LZ4.
- **Gói**: đã nhập 873 mảnh (nam: đầu 146, thân 158, chân 122; nữ: 155, 163, 129), gồm 790 lưới và 632 texture (436 tấm 256², 173 tấm 128², 23 tấm 512²), hơn số ước lượng vì bảng server có nhiều món hơn bảng client. Ước tính sau nén ASTC và LZ4 khoảng 25–30 MiB cho cả hai dáng, nên `BuildWeb.PackCoat` đóng mỗi dáng một gói `jx2-tt-nam_std`, `jx2-tt-nu_sex` (mỗi gói khoảng 12–15 MiB, dưới trần 25 MiB), riêng khỏi `jx2-tu-do`. Mỗi máy chỉ tải gói của dáng người chơi và chỉ khi cần (`Jx2Closet.GetTt`). Chưa chạy build web nên chưa đo cỡ gói thật; lần build web đầu tiên phải xem dòng "Gói tủ mảnh ngoại trang" trong log.
- Nhập lại mảnh: chạy `python3 -I Tools/Jx2Gen/gen_items.py` rồi menu LacKiem → JX2 → Nhập tủ ngoại trang (hay `-executeMethod LacKiem.EditorTools.Jx2HeroImport.ImportCoat -quit` ở Unity nền). Mảnh nằm ở `Assets/Game/Art/Jx2/<dáng>/tt/` (gitignore như mọi tài nguyên JX2); nhập ở bản sao `LacKiem-b` thì chép thư mục `tt/` (kèm `tt.meta`) về bản chính.
- Không có tranh vẽ tay cho món ngoại trang: thẻ đồ dùng icon gốc JX2 như mọi đồ JX2. Nếu cần khung, nút hay icon giao diện riêng (nút Hiển thị ngoại trang, ấn Tủ áo) mà bộ `UiIcons` chưa có thì viết prompt cho agent thiết kế ở `giao-dien/prompt-thoi-trang.md`.

## 11. Giao diện

- **Bảng Nhân vật**: khối "Ngoại trang" ba ô (nón, áo, quần) giống khối Văn Sức (`CharPanel.VsBlock`), có nút "Hiển thị ngoại trang" (ấn icon, bật tắt), dòng Mị lực (điểm và tên cấp theo giới tính), nút mở Tủ áo. Chọn ô thì mở thẻ đồ có nút "Tháo ra" như ô thường. Bản điện thoại đặt khối ở cột thuộc tính.
- **Thẻ đồ** của ngoại trang: dòng loại "Ngoại trang · Nón", dòng "Không có thuộc tính" khi chưa gắn uẩn linh, dòng uẩn linh (tên nhóm, cấp, các hiệu ứng), hạn dùng, yêu cầu (cấp, giới, phái), "Đã khóa".
- **Bảng Tủ áo** (`TuAoPanel`, id `tuao`) năm thẻ: Bán (danh sách món đúng dáng theo nhóm, lọc theo phần, ba nút giá theo hạn, chọn món thì thẻ đồ xem trước), Đã có (món đã lưu, chọn phối phương uẩn linh cho từng phần, nút Lấy ra), Thu thập (ngoại trang trong túi, nút Thu vào), Thú cưỡi (ngựa đang có, mị lực), Uẩn Linh. Thẻ Uẩn Linh có dải vật liệu đang có và sáu mục: Ngăn (uẩn linh đang giữ với nút Khảm lên phần đang mặc, Lưu phối phương, Phân giải ra Tinh Hoa cho cấp 4–6; phối phương đã lưu), Tụ Bảo (cấp 1–3), Thiên Huyễn (cấp 1–3), Tinh Hoa (cấp 4–6), Danh vọng (khóa), Vật liệu (Khắc bản, Thiên Huyễn Khắc Bản); bộ lọc phần Nón, Áo, Quần dùng chung, chọn cấp bằng thẻ nhỏ. Vật liệu trong Túi đồ có nút Mở vào đúng mục. Trên cùng là Điểm Tiếu Y và Mị lực (điểm, tên cấp, mốc cấp sau). DevShot `char_tt`, `char_tt+`, `bag_tt`; bảng Tủ áo chụp bằng `-lk-panel tuao`.
- **Bố cục mới theo ảnh mẫu bản JX2 điện thoại (chủ dự án chốt 29/12/2026)**: cửa sổ xanh ngọc, cột trái nút thoi Ngoại trang, Thú cưỡi (rồi Trang sức, Uẩn Linh, Quyến rũ, Phong Hoa, Cổ Linh), thẻ theo ini client (Thời trang mới, Tủ áo nhỏ, Thu ngoại trang; Trà mã hộ thị, Lễ thượng vãn lai), khung tròn mặc thử có nút xoay, danh sách nhóm thả xuống, 5 ô mua, ba ô thời hạn, nút Mua. Chi tiết ở `docs/thiet-ke/giao-dien/thoi-trang.md`; các mô tả thẻ ở trên và ở mục 15.7, 15.8 là bố cục cũ, luật vẫn giữ.
- Nút theo `nut-kiem-hiep` (ấn icon qua `UiIcons`, nút lớn `UiArt.Gold`). Nút của thẻ Uẩn Linh dùng nhãn khớp ấn sẵn có (Đổi, Khảm, Lưu, Phân giải, Xác nhận; nút Mở ở Túi đồ), vật liệu dùng icon client, nên Uẩn Linh không cần tranh hay ấn mới của agent thiết kế.

## 12. Ảnh hưởng tới save và sim

- Save: ba khóa ô mới trong `c.Equip`; trường `Item.Exp` (`double?`) và `Item.Ul` (`double?`, idx uẩn linh đang thêu) không ghi ra khi null; cờ và bộ đếm trong `c.Mats` (`tt_an`, `tt_nid`, `tt_box`, `tieu_y`, `ta_<idx>`, `ul_<idx>`, `uln_<idx>`), tám vật liệu uẩn linh là món hàng thường (`co_linh_ngoc`, `khac_ban`, `thien_huyen_kb1..3`, `tinh_hoa_ul4..6`, bản khóa thêm tiền tố như mọi món hàng). **Không tăng `SAVE_V`** (đang 25), theo tiền lệ ô quần, Kim Xà, Văn Sức. Test lưu, nạp lại và ghi lần hai giống hệt như `KimXaTests.LuuVaNapLai`.
- Sim: món ngoại trang không có chỉ số, auto không mặc, không mua; quà bái sư mặc thẳng vào ô trống và lấy id riêng, nên kết quả sim không đổi ở V1–V6. Uẩn linh và bộ chuyển sinh chỉ cộng chỉ số khi người chơi tự gắn; sim không gắn. Chạy sim 7 giờ ở vòng đụng `CalcStats` để xác nhận.

## 13. Lộ trình

| Vòng | Nội dung |
|---|---|
| V1 | Dữ liệu và ô: `gen_items.py` thêm mẫu 108/109/110 dáng 1, 3 có mảnh riêng (cột `rsect`), `Data/ThoiTrang.cs` (ô, `Is`, id riêng), `Items.SLOT_NAME`, `EquipWhy`, lệnh mặc, gỡ; loại khỏi bán, phân giải, auto, cường hóa; `LookOf` đè hình, cờ ẩn hiện; test |
| V2 | Hình: `wardrobe.tsv` loại `coat`, `Jx2HeroImport` dựng tủ mảnh `_tt`, `Jx2Closet` tra hai tủ, `SyncOutfit` lùi về mảnh đồ thật, `BuildWeb` gói `jx2-thoi-trang`; nhập mảnh bằng Unity (theo luật RAM) |
| V3 | Giao diện: khối Ngoại trang ở bảng Nhân vật, nút Hiển thị ngoại trang, thẻ đồ, DevShot `char_tt` |
| V4 | Hạn dùng (`Item.Exp`, `TtTick`) và nguồn nhận: bái sư, NPC phái mới, Ngự Các (gói VIP, Khiêm Vũ, rương hôn lễ) |
| V5 | Tủ áo Thiên Biến Tiếu: bảng `coat.txt` sinh `Data/ThoiTrangData.cs` (`gen_thoitrang.py`), món tủ, Điểm Tiếu Y, Vé Tiếu Y và nguồn vé, mua ba hạn, lấy ra, thu vào, bảng Tủ áo |
| V6 | Mị lực: điểm từ món đã lưu và ngựa, chín cấp, dòng ở bảng Nhân vật và Tủ áo |
| V7 | Uẩn Linh: món 148/149/150, gắn lên ngoại trang, lưu phối phương, đính kèm khi lấy ra, tiệm đổi cấp 1 bằng Cổ Linh Thạch |
| V7b | Uẩn Linh đủ cấp theo server (26/12/2026): mọi tiệm uẩn linh, vật liệu của server (Tụ Bảo cấp 1–3 đủ ba phần, Thiên Huyễn, Tinh Hoa cấp 4–6, danh vọng cấp 7 khóa, Khắc bản, Thiên Huyễn Khắc Bản), lưu phối phương cấp 2–8 bằng Khắc bản, đính kèm cấp 4–6 bằng Tinh Hoa, tách cấp 4–6 ra Tinh Hoa, Vé Tiếu Y Vàng ở Túi cao thủ |
| V7c | Nguồn Cổ Linh Ngọc (nhiệm vụ tuần ở Hắc Tổng Quản theo gtask 84) |
| V8 | Chuyển sinh tặng bộ có dòng: chưa làm (mục 14) |

Trạng thái ngày 26/12/2026: V1 (1c53cd3), V2 và V3 (8f689c5), V4 tới V6 (60af339), V7 (fe2d62d), V7b (14dcfe8), V7c (58fbf6d) đã push. Sim 7 giờ của cả 8 phái giống từng dòng trước và sau V4–V7c (bái sư có tặng ngoại trang; uẩn linh chỉ cộng chỉ số khi người chơi tự khảm, auto không mặc ngoại trang).

## 14. Chưa chốt

- Cổ Linh Ngọc chỉ có 2 viên mỗi tuần (uẩn linh cấp 2 cần 10, cấp 3 cần 50): đúng một nguồn còn ghi trong bảng server, chậm theo hướng giữ độ khó; Thiên Tầm Tháp (sự kiện 2016, nguồn Cổ Linh Ngọc chính khi đó) chưa có.
- Ba danh vọng Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai: làm theo server ở `danh-vong.md` (26/12/2026). Còn chờ ở đó: bộ Khổng Tước Minh Vương của ba tiệm (hàng ngoại trang, 40.000 danh vọng) và vật phẩm danh vọng +100.
- Uẩn linh cấp 8 (tiệm Long Môn không vào được trên server, chuyển sinh 9–10 của KSG): chưa có nguồn.
- Thiên Huyễn Khắc Bản cấp 3 (chỉ sự kiện), 3v3 và thẻ VIP (Tinh Hoa 6): chờ các hệ đó. Rương Lương Sơn có Thiên Huyễn Khắc Bản cấp 1 trong bảng nhưng rương đó không rơi trên server (phiên e7 tra lại 26/12/2026), nên Lương Sơn của game không ra món này.
- Cổ Linh Thạch thêm theo gtask 83 (Thông Thiên Huyễn Cảnh 1 lần mỗi ngày, 4 viên) không làm vì nguồn Cổ Linh Thạch đã do chủ dự án chốt.
- Bộ ngoại trang chuyển sinh (V8): cần quyết trùng sinh lần n của game ứng với chuyển sinh mấy của JX2 và cách chọn hướng Long Tử, Hổ Tử, Phụng Tử, Ưng Tử; dữ liệu đã có ở `translife_head.lua` (`tb_translife_cloth*`, mỗi món ghi cấp dòng và mã dòng, quy đổi như uẩn linh ở mục 9).
- Hàng ngoại trang của Hà Hài (Thúy Yên), rương lễ phục chủ hôn 2/1/553, nội dung chính xác hai rương hôn lễ.
- Cỡ thật của hai gói `jx2-tt-<dáng>` (đo ở lần build web đầu).
- Tỉ lệ Vé Tiếu Y ở Rương Vàng Boss thế giới và Túi cao thủ (cả Vé Vàng 0,735%) là **[Đ]**; nguồn gốc của server là Đại Hội Tỷ Võ, game chưa có.
- Nút mở thẻ Uẩn Linh từ hội thoại Hắc Tổng Quản (menu Tụ Bảo của server): chờ phần hội thoại NPC dạng bottom sheet xong.
- NPC Lưu Tư Anh ở Dương Châu (cần thêm vào `jx2link.py` và sinh lại bảng NPC).
- Trang sức đeo hông (detail 119–121), điểm Phong Hoa, Tiệm quyến rũ 3080, bảng xếp hạng Mị lực.
- Thẻ Phong Hoa (mục 15.8), câu agent code tự viết, chờ agent thiết kế viết lại: tên thẻ "Phong Hoa"; dòng đầu "Điểm Phong Hoa N · Phiếu Đổi Ngoại Trang M"; dòng giải thích "Mỗi lần đổi nộp cả phiếu lẫn điểm Phong Hoa, món nhận vĩnh viễn và đã khóa; thu vào tủ áo thì cộng Mị lực. Chạm một hàng để xem thử."; bốn tiêu đề phần "Ngoại trang", "Túi ngoại trang", "Thú cưỡi", "Trang sức đeo hông"; dòng giá "N phiếu, M điểm Phong Hoa"; nút "Đổi"; thẻ túi "Loại: Túi ngoại trang", "Mở ra: N món", "Mở ngay khi đổi, nhận cả bộ ngoại trang đúng dáng."; lý do "Túi ngoại trang này chưa mở được (máy chủ chưa có cách mở túi).", "Túi này không có bộ hợp dáng người.", "Cần N Phiếu Đổi Ngoại Trang (có M).", "Cần N điểm Phong Hoa (có M).", "Món này chưa có trong game."; lời nhắn "Đã đổi <tên>."; nhật ký "Phong Hoa: đổi <tên> (N Phiếu Đổi Ngoại Trang, M điểm Phong Hoa), nhận <các món>."; dòng công dụng của phiếu ở Túi đồ "Đổi ở thẻ Phong Hoa của Tủ áo, mỗi lần kèm điểm Phong Hoa: ngoại trang, túi ngoại trang, Xe Tuần Lộc, trang sức đeo hông."
- Thẻ Phong Hoa: tiêu đề phần tự viết vì cột Remark của server là chữ Hán (普通外装, 战场外装, 天下无双外装) hay câu mô tả cách đổi; nếu muốn tách "Ngoại trang thường", "Ngoại trang chiến trường", "Thiên Hạ Vô Song" như bảng nghiên cứu thì agent thiết kế chốt tên.
- Hướng chuyển sinh (Long Tử, Hổ Tử, Phụng Tử, Ưng Tử) cho bộ ngoại trang chuyển sinh.
- Người chơi ảo, đồng đội mặc ngoại trang cho đẹp (gieo theo id, không đổi chỉ số).

## 15. Đợt 2: bản đầy đủ (26/12/2026)

Chủ dự án giao lúc 23:30 ngày 25/12/2026: phát triển bản đầy đủ, thu thập càng nhiều mẫu càng tốt từ model trong source offline, bám sát JX2 server; không hỏi tới khoảng 06:30 ngày 26/12/2026, điểm phải quyết thì chọn sát server và ghi **[Đ]**; không build web, không deploy. Bản nghiên cứu có đường dẫn từng dòng ở `~/personal/lackiem-scratch-backup/thoitrang-thucuoi/thoi-trang-2/`: `nghien-cuu.md` (mẫu thêm, lớp vật liệu, cỡ gói, chuyển sinh, trang sức, Tiệm quyến rũ, rương hôn lễ, các tiệm đổi), `mau-them.tsv` (3.276 mẫu 108/109/110 của server với trạng thái, nguồn, icon), `chuyen-sinh.tsv` (bộ ngoại trang chuyển sinh theo tầng, hướng, dáng), `trang-suc.tsv` (1.263 trang sức đeo hông), thư mục `scripts/`. Ghi chép làm việc của agent ở thư mục `code/` cùng chỗ.

### 15.1 Kết quả nghiên cứu chính

- **Mẫu còn thiếu**: đợt 1 lọc mảnh qua `catalog/player_parts.tsv`, bảng này thiếu khoảng một phần tư mảnh vì ba lỗi của `tools/catalog.py`: chỉ đọc một bản bảng bộ phận (`shiina`, bỏ nhánh `update_c`), chỉ đọc lớp `*MAP_DIFFUSE` của mtl (bỏ mtl ô tên trống và mtl chỉ có `*MAP_OPACITY`), băm sai đường dẫn chữ Hán. Sửa ba lỗi thì dáng 1 thêm được 244 món (67 nón, 103 áo, 74 quần), dáng 3 thêm 210 (62, 75, 73), tổng **454**; 4 món dáng 3 không có lưới ở pak nào (Tam Sinh Trâm, bộ Thương Ương). 75 trong 454 món không có icon trong pak nào **[K]**.
- **Lớp vật liệu**: lưới JX2 có nhiều tập mặt (subset), mỗi tập một lớp của mtl. Đợt 1 gộp mọi tập thành một submesh với một texture, nên 470 trong 1.180 món đang có vẽ sai lớp; mũ nặng nhất vì lớp đầu của mtl là mặt người (ví dụ `m1_hd_091`: tập 0 là mặt 210 mặt tam giác, tập 1 là mũ 576 mặt, game vẽ cả hai bằng texture mặt) **[K]**.
- **Tủ áo**: bảng client `update_c/79fa6d30` có 568 idx, hơn bảng server `collect/coat.txt` 105 idx (467–568 và vài idx lẻ), toàn món chỉ thu thập (giá 9.999, Not4Sale 1, Charm 50–200) **[K]**.
- **Cỡ gói**: thêm đủ 454 món và đủ lớp vật liệu thì mỗi dáng khoảng 27–33 MiB, quá trần 25 MiB một tệp của bản web, phải chia gói **[Đ]** (ước lượng, chưa đo).
- **Chuyển sinh** (bản KSG mới `ksgvn/define/define_reborn.lua`, `ksgvn/libs/lib_reborn.lua`): 10 tầng (1–5 Chuyển Sinh, 6–10 Phục Sinh 1–5), hướng Long Tử 1, Hổ Tử 2, Ưng Tử 3, Phụng Tử 4; mỗi tầng phát bộ `g_tbRebornCoats[tầng][hướng]` vĩnh viễn, khóa, xóa mọi bộ chuyển sinh cũ; tầng 9, 10 áo không dòng mà kèm ba uẩn linh 148/149/150 (`g_tbRebornCixiuCfg`); đổi hướng tốn tầng × 100 Xu (`ChangeRoute`); nhận lại ấn và ngoại trang tốn 100 × tầng vàng (`ReceiveCoatAndSeal`) **[S]**.
- **Trang sức đeo hông** (detail 119 đầu-vai, 120 lưng-eo, 121 chân; "cánh" của VNG): không có lưới người, hình là hiệu ứng `.3e` gắn vào xương theo bảng client `shiina/4a4cb0bb.txt` (`SoltName`, `Trans` 9 số, `EffectName`); tủ áo `collect/ornament.txt` 828 dòng, Charm tổng 177.050 mỗi dáng; mua bằng điểm Phong Hoa theo cẩm nang VNG; texture sprite thô 109,7 MiB **[S][K][V]**.

### 15.2 Các điểm đã chốt [Đ] (sát server)

1. Thêm 454 mẫu dáng 1, 3 còn thiếu bằng bộ đọc mảnh mới của `gen_items.py` (hợp ba bản bảng bộ phận, đọc mọi lớp mtl theo vị trí, băm đường dẫn GBK đúng). Không mượn mảnh dáng khác cho 4 món thiếu lưới. 75 món thiếu icon vẫn thêm: icon chụp từ chính mảnh lúc nhập trong Editor, chưa chụp thì icon chung theo phần.
2. Không thêm dáng 2, 4 ở đợt này (cần bộ động tác, tủ đồ thường, bước chọn dáng và trường dáng trong save; số món ghi sẵn trong `mau-them.tsv`).
3. Tủ áo lấy thêm 105 idx chỉ thu thập của bảng client `update_c/79fa6d30` (không bán, thu vào tủ thì cộng Mị lực như client).
4. Sửa lỗi lưới nhiều vật liệu: lưới tách submesh theo tập mặt, `Jx2Wardrobe.Piece` mang mảng texture theo tập, `Humanoid3D.Wear` gán một vật liệu cho mỗi submesh; `wardrobe.tsv` ghi thêm cột texture các lớp.
5. Chia gói `jx2-tt-<dáng>` mỗi dáng thành hai: `jx2-tt-<dáng>-dau` (nón) và `jx2-tt-<dáng>-than` (áo, quần), mỗi gói dưới 25 MiB; `Jx2Closet.GetTt` tải cả hai.
6. Nguồn theo server: Hà Hài (Thúy Yên, buysell 120) bán 108/109 532–533; Mai Bất Dung (buysell 112) chỉ bán 530–531; rương y phục hôn lễ 552 ra áo theo phái, rương trang sức 551 ra mũ theo phái, phái 8–10 bị từ chối như script server; thêm rương lễ phục chủ hôn 553; các túi ngoại trang của `ib_present_box.lua` dùng làm phần thưởng ở chỗ nối hợp server.
7. Tiệm quyến rũ (equip_shop 3080) đặt trong Tủ áo (server mở bằng nút client c2s 88): 37 hàng mở theo tổng Mị lực (task 3461), trừ "điểm dùng được" (task 3463), điểm dùng được cộng theo phần tổng Mị lực tăng thêm.
8. Bộ ngoại trang chuyển sinh theo bản KSG: lần trùng sinh n của game ứng với tầng min(n, 10) như ngựa chuyển sinh; thêm bước chọn hướng Long Tử, Hổ Tử, Ưng Tử, Phụng Tử lưu ở `c.Mats` (không tăng `SAVE_V`); mỗi tầng phát bộ vĩnh viễn, khóa, xóa bộ cũ; dòng đi qua `Jx2Attrs.Line` với `FIXED_K` như uẩn linh, dòng chưa có tác dụng thì không bày; đổi hướng tốn tầng × 100 Xu (quy đổi linh thạch như Ngự Các), nhận lại tốn 100 × tầng vàng. Tầng 9, 10 kèm ba uẩn linh, làm cùng agent Uẩn Linh.
9. Thử áo trên chân dung trong Tủ áo bằng look tạm qua `Portrait3D`.
10. Trang sức đeo hông: ngăn trang sức trong Tủ áo, Mị lực, mua bằng điểm Phong Hoa; nguồn điểm Phong Hoa theo server (Phong Hoa Quyển, quà tân thủ…; sự kiện tháng ghi chờ). Thứ tự 9 số `Trans` (tỉ lệ, xoay, dời) là suy đoán, kiểm bằng DevShot. Texture sprite hạ cỡ, đóng gói riêng dưới 25 MiB mỗi gói. Làm sau cùng.
11. Không làm: thú theo (server không có món), tiệm 3074–3076 (chờ hệ danh vọng ba thế lực). Tiệm 3001 (Cổ Linh Thạch) làm nếu còn thời gian. Tiệm Phong Hoa 3071 lúc đầu không làm vì server tắt NPC; ngày 27/12/2026 chủ dự án chốt làm thành thẻ Phong Hoa trong Tủ áo (mục 15.8).

### 15.3 Lộ trình

| Vòng | Nội dung | Unity |
|---|---|---|
| T1 | `gen_items.py` tự dò mảnh (ba bản bảng bộ phận, mọi lớp mtl, băm GBK), +454 mẫu, cột texture các lớp trong `wardrobe.tsv`, icon tạm theo phần; `gen_thoitrang.py` +105 idx | Không |
| T2 | Đa vật liệu ở bộ nhập (`BuildMesh` tách submesh theo tập), `Jx2Wardrobe.Piece.Texs`, `Humanoid3D.Wear` gán vật liệu theo submesh | Không (nhập lại ở T3) |
| T3 | Chia gói `jx2-tt-<dáng>-dau`, `-than` (`BuildWeb.PackCoat`, `Jx2Closet.GetTt`), chạy ImportCoat hai dáng, chụp icon từ mảnh, DevShot mũ và vài bộ đủ ba món | Có |
| T4 | Nguồn theo server: Hà Hài, Mai Bất Dung, rương hôn lễ theo phái, rương chủ hôn, túi ngoại trang | Không |
| T5 | Tiệm quyến rũ 3080 ở Tủ áo | Không |
| T6 | Chuyển sinh: chọn hướng, bộ ngoại trang tầng min(n, 10), xóa bộ cũ, dòng qua `Jx2Attrs.Line`, nhận lại, đổi hướng | Không |
| T7 | Chuyển sinh tầng 9, 10: ba uẩn linh (cùng agent Uẩn Linh) | Không |
| T8 | Thử áo trên chân dung ở Tủ áo | Không (DevShot nên có) |
| T9–T11 | Trang sức đeo hông: dữ liệu, ô, ngăn tủ áo, giá Phong Hoa, Mị lực (T9); nhập `.3e`, hạ sheet, gói riêng (T10, Unity); gắn xương theo `SoltName`, `Trans`, hiện trên người và chân dung (T11) | T10 có |
| T12 | Tùy chọn: tiệm 3001 Cổ Linh Thạch | Không |

Mỗi vòng có test ở `Tools/Tests`. Vòng đụng `CalcStats` hay luật trùng sinh chạy sim 64 giờ trước và sau (sim không chạm cấp 125 nên mốc phải giữ nguyên), vòng khác chạy sim 7 giờ xác nhận giống từng dòng.

### 15.4 Trạng thái

Ngày 26/12/2026:

| Vòng | Trạng thái |
|---|---|
| T0 | Xong (f0ab08d): mục 15 này |
| T1 | Xong (9e93f65, 3ed63ec). `gen_items.py` tự dò mảnh: ngoại trang từ 1.180 lên 1.634 mẫu (dáng 1: nón 291, áo 318, quần 226; dáng 3: 272, 294, 233), đúng 454 món của nghiên cứu, món cũ giữ nguyên mọi cột kể cả số ô icon. 75 món không có icon ở pak nào dùng icon vẽ từ chính mảnh (`Tools/Jx2Gen/tt_icon.py`, tô bằng phần mềm, không cần Unity) thay cho chụp trong Editor [Đ]. Tủ áo (`gen_thoitrang.py`) từ 706 lên 1.118 món: server 902 (dáng 1 442, dáng 3 460), chỉ client 216 (chỉ thu thập, cộng Charm) |
| T2 | Xong (9e93f65). Lưới tủ đồ tách submesh theo tập mặt, `wardrobe.tsv` cột 7 ghi texture từng lớp (439 mảnh hai lớp trở lên), `Jx2Wardrobe.Piece.Texs`, `Humanoid3D.Wear` một vật liệu mỗi submesh. Bộ đọc mtl theo cấu trúc LTAM (mỗi map 284 byte; 3.358/3.364 mtl đọc khớp, 6 mtl có khối trạng thái thì dò ô tên). Tủ đồ thường (`jx2-tu-do`) chưa nhập lại nên đồ thường nhiều lớp vẫn vẽ một texture |
| T3 | Xong (9935e16, 00041c5). Tủ ngoại trang mỗi dáng chia `_tt_dau` (nón) và `_tt_than` (áo, quần), bốn gói `jx2-tt-<dáng>-dau`, `-than`; đã nhập ở LacKiem-b và chép về bản chính: nam 213 nón, 236 áo, 196 quần (566 lưới, 559 texture), nữ 217, 238, 202 (562 lưới, 583 texture). Cỡ gói chưa đo (chưa build web): lần build web sau xem bốn dòng "Gói tủ mảnh ngoại trang" trong log, gói nào quá 25 MiB thì tách thêm theo phần. DevShot `-lk-panel char_tt,char_tt+ -lk-tt 108_1157,109_473,110_909`: mặt người, tóc và mũ Hương Trạch Quán đúng texture từng lớp, áo Tiêu Dao Thường đen, quần Hạc Quy Trang |
| T4 | Xong (ec511b5, 5b8c1d0): Mai Bất Dung chỉ bán 530 cho dáng 1, Hà Hài bán 532 cho dáng 3, rương hôn lễ 551, 552 theo phái (tCloth_Faction), vĩnh viễn, từ chối Tân Thủ và phái 8–10; rương lễ phục chủ hôn 553 ở Ngự Các mục Tình Duyên (100 xu), không cần phái, ra 109/(241 + dáng − 1). Các túi ngoại trang khác của `ib_present_box.lua` chưa nối vì nguồn trên server là nạp, sự kiện |
| T5 | Xong (9e85f62): Tiệm quyến rũ 3080 ở thẻ Quyến rũ của Tủ áo, 38 hàng theo server (`TiemQuyenRuGen.cs`, `gen_tqr.py`). Điểm dùng được [Đ] = điểm đã cộng (`c.Mats["mi_luc_dung"]`) cộng phần tổng Mị lực vượt mốc đã cộng (`mi_luc_moc`). Hộp Hoán Hùng, Tử Dạ, Thiên Vũ Cà Sa mở ngay ra món vĩnh viễn theo dáng [Đ]; Kim Giáp Lam Lân Thần Lộc, Lạc Đà Trắng vĩnh viễn; hàng trang sức đeo hông mở từ vòng T11 (7005b63), túi trang sức 2/1/315xx vẫn khóa (xem T10–T11) |
| T6 | Xong (35054a6, d51de29): bảng `ChuyenSinhTrangGen.cs` (240 món), `Game.CsChooseRoute`, `CsReceive`, phát bộ khi trùng sinh, khảm uẩn linh giữ dòng chuyển sinh. Giao diện ở tấm hội thoại NPC vai `rebirth` (Bách Hiểu Sinh, Đạo nhân Huyền Cơ): hàng Trùng sinh (trước đó game chưa có nút trùng sinh), bốn hàng chọn hướng với lời giới thiệu của server, hàng Nhận lại. Sim 7 giờ và sim 64 giờ trước và sau giống từng dòng (sim không chạm cấp 125) |
| T7 | Xong (1524095): 24 phối phương uẩn linh chuyển sinh riêng idx 1000–1023 (nhiều dòng `item_inhesion_attr`, cấp món bằng tầng), tầng 9, 10 mỗi lần nhận bộ bỏ ba uẩn linh vào ngăn Uẩn Linh của Tủ áo. `ChuyenSinhTrang.Base` tách phần gắn sẵn theo vị trí vì dòng chuyển sinh và dòng uẩn linh chuyển sinh trùng mã |
| T8 | Xong (fde80f1, 06283cd): chọn món ở thẻ Bán, Đã có, Thu thập thì chân dung 3D bên trái thẻ đồ mặc thử (`Portrait3D.TryLook`), kéo để xoay; DevShot `-lk-panel tuao -lk-tt <id>` |
| T9 | Xong phần dữ liệu (2ed33b0): 654 mẫu 119/120/121, ba ô `ts_dau`, `ts_lung`, `ts_chan` theo luật ngoại trang (`ThoiTrang.IsSlot`), ngăn Trang sức của Tủ áo 392 món mua bằng điểm Phong Hoa ba hạn, lưu, lấy ra, thu vào, Mị lực (177.050 mỗi dáng), quà tân thủ 100 điểm Phong Hoa [Đ], hàng ba ô ở bảng Nhân vật |
| T10–T11 | Xong (7005b63), chi tiết ở mục 15.5 dưới: 587 trên 658 món trang sức dáng 1, 3 có hình (đầu vai 154, lưng 285, chân 148), mọi món của ngăn trang sức trong tủ áo và của Tiệm quyến rũ đều có hình. 343 hiệu ứng `.3e`, 343 gói `jx2-trang-suc-<tên>` tổng 37,04 MiB, gói lớn nhất 0,86 MiB. Hiện ngoài map và ở chân dung (bảng Nhân vật, thử áo ở Tủ áo), hai dáng, theo nút "Hiển thị ngoại trang" |
| T12 | Xong (afd2288): 18 hàng ngoại trang phái dáng 1, 3 của tiệm 3001 ở thẻ Cổ Linh của Tủ áo, mỗi món 10 Cổ Linh Thạch và 3 vàng, hạn 720 giờ (Khắc bản của tiệm này agent Uẩn Linh đã làm; thuốc, đá, báo không thuộc thời trang) |
| T13 | Xong: Túi Quà Võ Lâm bản giữ nhịp (mục 15.6): nguồn online 60 phút và ba nguồn boss thế giới, trần ngày, thu hồi khi sang tháng, bảng điểm Phong Hoa đúng server, 23 dòng món game đã có, kinh nghiệm 20 × cấp thay 5 triệu |
| T14 | Xong: mọi thẻ của Tủ áo có ô icon gốc JX2 và chân dung xem thử (mục 15.7) |
| T15 | Xong ngày 27/12/2026: thẻ Phong Hoa của Tủ áo, Phiếu Đổi Ngoại Trang kèm điểm Phong Hoa đổi hàng của 3071 và phần trả phiếu của 3128 (mục 15.8) |

Tủ đồ thường `jx2-tu-do` đã nhập lại với lưới nhiều vật liệu (nam 70 lưới 89 texture, nữ 104 lưới 131 texture; vũ khí 240/239), chép về bản chính. Nguồn điểm Phong Hoa khác còn chờ (mục 15.5).

### 15.5 Trang sức đeo hông hiện hình (vòng T10–T11)

**Nhập.** `Tools/Jx2Gen/gen_trangsuc_fx.py` đọc cột Hiệu ứng của `settings/item/ornament.txt` (server), nối mã hiệu ứng sang mục `[Cap_n]` (119), `[Cloth_n]` (120), `[Foot_n]` (121) của bảng gắn hiệu ứng client (`raw/shiina/4a4cb0bb.txt`, rồi ba bản `fddb46aa.txt`), giải tệp `.3e` bằng `jx2-assets/tools/fx/fx3e.py` (391 trên 406 tệp; 15 tệp không có trong pak: 12 cánh `justice_xwar2\a_wing_new_*`, ba vai Điệp Luyến Hoa tím, đỏ, lam), hạ cỡ atlas (mỗi ô tối đa 128 điểm ảnh, cả tấm tối đa 1024: PNG thô 114,2 MiB còn 30,8 MiB), ghi `jx2-assets/ts_unity/` (không lên git) và sinh `Assets/Game/Core/Data/TrangSucHinhGen.cs` (`TrangSuc.HINH`: mã món → xương, 9 số, tên hiệu ứng). Tên hiệu ứng `ts_<md5 đường dẫn, 10 hex>` giữ nguyên qua các lần sinh. Bộ nhập Unity riêng `Editor/Jx2/Jx2TrangSucImport.cs` (menu LacKiem/JX2/Nhập trang sức đeo hông) ghi `Assets/Game/Art/Jx2/trangsuc/` (48 MB, không lên git), tách khỏi bảng hiệu ứng chiêu. `BuildWeb.PackTrangSuc` gói mỗi hiệu ứng một AssetBundle `jx2-trang-suc-<tên>` (đo 26/12/2026: 343 gói, tổng 37,04 MiB, lớn nhất 0,86 MiB), đeo món nào chỉ tải hình món đó; `PackTrangSucOnly` để đo.

**Vẽ.** `Runtime/World/Fx/TrangSucView.cs` gắn vào `Humanoid3D` qua `SyncOutfit` theo `Look.Gear.OrnDau`, `OrnLung`, `OrnChan` (`Chars.LookOf` chỉ đặt khi nút "Hiển thị ngoại trang" bật), dùng phần vẽ phần tử của `Jx2FxView` (`BuildParts`, `PoseElems`). Các điểm đã chốt **[Đ]**:
1. Cách đọc 9 số `Trans`: 3 số tỉ lệ S, 3 góc R tính bằng nửa vòng (π rad, xoay Z rồi X rồi Y như `D3DXMatrixRotationYawPitchRoll`), 3 số dời T (cm). Gốc hiệu ứng đặt ở chỗ của xương `SoltName` nhưng xoay theo khung của người (trục Z hướng mặt), không theo khung của xương. Đã so bốn cách bằng DevShot: theo khung xương thì cánh Oanh Trần Vũ (S 6, 4, 8; R 0, 1, 0; T 0, 15, −5) dựng ngang hay chĩa ra trước; theo khung người với T là bộ ba cuối thì cánh xòe cân sau lưng, sáo Hàn Phong Tuyết (`back笛子`) và búp bê Hạnh Phúc (`back娃娃`, T z −15) treo sau lưng, hai món vai (T x −6 và 6) đối xứng ra hai vai.
2. Tấm billboard (phần tử loại 5) chỉ lấy vị trí qua gốc, giữ cỡ riêng, không nhân tỉ lệ S: bàn chân Siêu Phong có S = 50, 16, 16 với ba billboard 20–25 cm, nhân vào là quầng sáng 10 m che cả màn hình.
3. Hiệu ứng lặp theo độ dài ghi trong tệp như hiệu ứng chiêu, giữ đúng hình gốc: nhiều món có đoạn mờ hẳn trong vòng lặp (cánh Oanh Trần Vũ hiện khoảng 2,4 giây rồi tắt 2,4 giây; vai Như ý lóe theo nhịp). Không thêm hiệu ứng nào ngoài dữ liệu.
4. Vật liệu thử Z (thuộc tính `_ZTest` mới của shader `LacKiemJx2Fx`, mặc định Always nên hiệu ứng chiêu không đổi), xếp sau thân trong SortingGroup của người: phần nằm sau lưng bị thân che đúng chỗ. Billboard quay theo máy quay đang vẽ (chân dung là máy quay phối cảnh).
5. Không vẽ khi mức hiệu ứng (Cài đặt) là Thấp; điện thoại mặc định Trung bình nên vẫn thấy. Ẩn theo cả người khi thú cưỡi ẩn người (Diều Bay). Tab ẩn thì trình duyệt ngừng gọi khung nên hình cũng dừng, khung đầu sau đó kẹp thời gian.
6. Đo sơ bộ (Unity nền, vẽ vào texture 1600 × 900, không giới hạn khung hình): không trang sức khoảng 675 khung/giây, đeo đủ ba món Vũ Thường (cánh, vai, chân) khoảng 620–630; phần CPU của `TrangSucView` 0,015–0,018 ms mỗi khung. Chưa đo trên điện thoại.

**Soi.** DevShot `-lk-ts a+b+c,…` cùng `-lk-hud`: mỗi nhóm chụp đứng, chạy ở góc máy game gần nhất, chân dung trước, sau, nghiêng, cả hai dáng (dáng 3 đổi mã theo ngăn trang sức của tủ áo), mọi hiệu ứng giữ ở mốc 1 giây. Đã soi Vũ Thường, Yến Biệt Cố (cánh xương), Bộ Hoa Gian (cánh sen), Điệp Luyến Hoa, Tô Mộ Già, Thiên Tiên Tử, Hàn Phong Tuyết, Búp Bê Hạnh Phúc, Tinh Hải Linh.

**Tiệm quyến rũ.** Hàng trang sức đeo hông (Như ý, Siêu Phong, Oanh Trần Vũ Kim; Lê Tuyết, Lê Vân, Lê Song) đổi được, nhận món vĩnh viễn vào túi. Túi trang sức 2/1/315xx (Điệp Luyến Hoa, Hoa Quy Táng, Túy Hoa Âm, Mộng Hoa Hỏa, Tô Mộ Già) vẫn khóa: `other.txt` trỏ `script\item\ornament_bag.lua` mà server không có tệp này, túi không mở được trên server **[K]**.

**Nguồn điểm Phong Hoa** (task 3407) trên server, đã tra hết `script/` **[S]**:
- Quà tân thủ 100 điểm (`ksgvn/event/newplayer/newplayer_head.lua`): đã có từ vòng T9.
- Phong Hoa Quyển 2/1/31004 (1 điểm mỗi quyển, `ksgvn/autoexec/ksg_system_head.lua` `_ksg_HandlePhongHoaQuyen`): nguồn duy nhất là phần thưởng "Nhận Thưởng Tiến Cấp 200" (50 quyển) của Mục tiêu tháng (`settings/online/monthly_goals/task_main.txt` dòng 120, phải kích hoạt bằng 50 Thiên Kiêu Lệnh, cộng Điểm Rèn Luyện từ việc ngày, việc tháng). Game chưa có hệ Mục tiêu tháng, nên chờ.
- Túi Quà Võ Lâm 2/1/50016: đã làm bản giữ nhịp (chủ dự án chốt 26/12/2026), xem mục 15.6.
- Sự kiện: tháng (`ksgvn/event/monthly/monthly_head.lua`: phần thưởng 20 điểm, mốc 200 lần 2.000, mốc tích lũy 3.000), đua top máy chủ (30.000 và 20.000), tiêu tiền (10.000), Tụ Bảo Bồn Tết 2016. Chờ như mọi sự kiện.
- Chỗ tiêu điểm còn thiếu: Tráp Tầm Bảo (0/120/195–198, Hành Nhất Đảm) ở tiệm Chiết Xung Xã mốc 40.000 giá 2.000 điểm Phong Hoa (`equip_shop` 3079, đổi 32470; `docs/thiet-ke/van-suc.md`): ô và hình đã có, còn phải cho tiệm Chiết Xung Xã bán loại hàng là món trang sức (tiệm đó hiện chỉ bán món hàng).

### 15.6 Túi Quà Võ Lâm (vòng T13, chủ dự án chốt 26/12/2026: bản giữ nhịp)

Nguồn server **[S]**: `ksgvn/item/item_tuiqua_volam.lua` (mở túi), `ksgvn/libs/lib_award.lua` `KsgAward:TuiQua` (nhận túi), `ksgvn/define/define_item.lua` (trần), `ksgvn/autoexec/ksg_system.lua`, `ksg_system_listener.lua` (hoạt động phát túi). Dữ liệu ở `Assets/Game/Core/Data/TuiQua.cs`, luật ở `Sim/Game.TuiQua.cs`, test `TuiQuaTests`. Mọi số nằm ở `c.Mats` (`tui_qua_vo_lam`, `tq_thang`, `tq_ngay`, `tq_nhan`), không đổi hình dạng save.

**Nhận túi.** Mỗi lần một hoạt động phát túi **[S]**: thu hồi túi của tháng trước, rồi nếu số túi đã nhận hôm nay chưa vượt trần thì cộng cả số túi của lần đó và báo "Hôm nay còn có thể nhận x/y Túi Quà Võ Lâm". Trần 125 túi một ngày, thứ Bảy và Chủ nhật gấp đôi thành 250 (`TUIQUA_WEEKEND_LIMIT_RATE`); server để 100 (`TUIQUA_DAILY_MAX`), chủ dự án chốt 30/12/2026 nâng lên 125 cùng lúc thêm năm nguồn riêng của game ở cuối bảng dưới **[Đ]**; server xét số đã nhận trước khi cộng (`nCurDayCount > nLimit`) nên lần cuối có thể vượt trần một ít, game giữ đúng như vậy. Ngày, thứ theo GMT+7 của `c.Epoch`. Túi không khóa (server không đặt `nStatus`). Hệ số VIP 1,25 không làm (game không có tài khoản VIP) **[Đ]**.

| Hoạt động (server) | Túi | Trong game |
|---|---|---|
| Online 60 phút trong ngày (`event_player_daily_online_minute`) | 5 | Đã gắn: `Game.AddOnline` khi giờ online hôm nay vượt 60 phút, mỗi ngày một lần. Runtime gọi, sim không gọi |
| Hạ boss thế giới (`killboss`, người ra đòn cuối) | 50 | Đã gắn: `Game.WbFinish` khi người chơi (hay thú gọi ra) ra đòn cuối; đồng đội ra đòn cuối thì không có túi như server |
| Mở Đại Chiến Bảo Hạp (hộp nhỏ boss thế giới) | 10 | Đã gắn: `Game.WbSmallAward` |
| Mở Rương Vàng Đại Chiến | 20 | Đã gắn: `Game.WbBigAward` |
| Dùng 16 và 32 Ngôi Sao May Mắn (Phúc Tinh) | 10 mỗi mốc | Đã gắn 27/12/2026: `Game.NsSaoUse` khi dùng sao thứ 16 trong ngày, kèm 50 Hộp Quà Sự Kiện như ksg_system (`docs/thiet-ke/ngoi-sao-bao-hap.md`). Mốc 32 không tới được vì game không có Danh phận Đại Hiệp (trần 16 sao mỗi ngày) |
| Dùng 100 và 200 Nữ Oa Bảo Hạp | 10 mỗi mốc | Đã gắn 27/12/2026: `Game.NsNuOaUse` khi dùng hộp thứ 100 trong ngày, kèm 50 Hộp Quà Sự Kiện. Mốc 200 không tới được vì trần 100 hộp mỗi ngày (VBonus 200 không có) |
| Hoàn thành vận tiêu, cướp tiêu | 5 mỗi lần | Chưa có nguồn: game chưa có vận tiêu |
| Năng động ngày, mốc 20, 40, 70, 100, 200 điểm (của game) | 2, 2, 3, 3, 5 | Chủ dự án chốt 30/12/2026: `NdGift.Tq`, cộng lúc bấm nhận mốc (`Game.NdClaim`) |
| Chiến trường Nhạn Môn Quan, ba lượt đầu trong ngày (của game) | 15, 15, 10 | Chủ dự án chốt 30/12/2026: `TuiQua.CT_N` theo lượt đếm lúc vào trận như linh thạch theo hạng, thắng thua như nhau, rời giữa trận thì mất túi của lượt đó (`Game.EndBattle`) |
| Đưa thư cho Dã Tẩu (của game) | 1 mỗi lá | Chủ dự án chốt 30/12/2026: `TuiQua.THU_N` (`Game.DuaThuGive`) |
| Trả việc sư môn (của game) | 1 mỗi việc | Chủ dự án chốt 30/12/2026: `TuiQua.SECT_N` (`Game.TurnInSectTask`) |
| Lệnh truy nã quái lớn, bội của 5 (của game) | 3 mỗi lệnh | Chủ dự án chốt 30/12/2026: `TuiQua.BOUNTY_BIG_N` (`BountyReward.Tq`, `Game.TurnInBounty`) |

Ngoài trần ngày, server còn phát túi ở quà tân thủ hằng ngày (10, VIP 20), Thẻ Tân Thủ (15 tới 210 theo mốc), Túi Quà Tân Thủ (10), gộp máy chủ (200), đền bù đóng Hóa Cảnh: game chưa có các hệ này, chưa có nguồn. Boss thế giới chỉ chạy khi `WbOn` (App bật, sim và test tắt) nên ba nguồn boss và nguồn online không đụng sim.

**Hết hạn.** Sang tháng (GMT+7) thì mọi túi đang giữ bị thu hồi, cả bản khóa **[S]**: lúc nhận túi, lúc dùng túi (báo "Túi quà này đã hết hạn. Không thể sử dụng."), và lúc mở game thay cho lúc đăng nhập của server (khung đầu của `AddOnline`, rồi mỗi lần qua ngày). Server ghi số tháng 1 tới 12, game ghi năm × 12 + tháng để vắng đúng 12 tháng vẫn thu hồi **[Đ]**.

**Mở túi.** Trừ một túi, cộng kinh nghiệm thay thế, rồi rút **một lần** trên cả bảng như `KsgAward:GiveByRandom` **[S]**: `nRate` là phần trăm trên 100, sáu dòng điểm Phong Hoa chiếm 60, các dòng món 21,222 (41 dòng thường cộng 6 dòng VIP mà server luôn ghép vào bảng), phần còn lại 18,778 không có gì. Nghĩa là mỗi túi ra điểm Phong Hoa, hoặc một món, hoặc chỉ có kinh nghiệm, không phải vừa điểm vừa món.

- Điểm Phong Hoa **[S]**: 1, 2, 3, 4, 5, 10 điểm với `nRate` 30, 15, 8, 4, 2, 1, trung bình 1,2 điểm mỗi túi, cộng vào `c.Mats["diem_phong_hoa"]` (task 3407) như quà tân thủ.
- Món **[Đ]**: chỉ giữ món game đã có; phần `nRate` của món bị bỏ chia lại cho món giữ lại theo tỉ lệ (nhân 21,222 / 18,126 ≈ 1,171 từ khi Kim Xà vòng 3, 4 và Đá quý vòng 1 thêm Tẩy Tâm Thạch, Luyện Lô Thiết cấp 1 tới 3, Đại Định Hồn, Túi Đá Quý cấp 1 tới 3; bản đầu 21,222 / 10,325 ≈ 2,055), nên phần "một món" vẫn là 21,222% và xác suất điểm Phong Hoa không đổi. Món vào hành trang bản khóa như `nStatus = 4` của server. Hạn 7 ngày, 30 ngày của server bỏ vì game không có món có hạn. Bảng Mật Tịch JX2 chưa nạp thì bỏ dòng mật tịch ngẫu nhiên và chia lại như trên.
- Báo toàn server khi ra Mật Tịch Tiêu Dao (szQuality), Mảnh Huy Chương Cấp 7 (szHighQuality), Thiên Môn Kim Lệnh, Thiên Cang Lệnh (szHighestQuality), chữ của server.

| Món giữ lại | Mã JX2 | Số lượng | nRate server | Xác suất trong game (%) |
|---|---|---|---|---|
| Mật Tịch Tiêu Dao | 0/112/224 | 1 | 0,005 | 0,0059 |
| Lăng Ba Vi Bộ | 0/112/78 | 1 | 0,05 | 0,0585 |
| Bàn Long bích | 2/1/1000 | 1 | 0,25 | 0,2927 |
| Hào Hiệp Lệnh | 2/95/2084 | 1 | 0,5 | 0,5854 |
| Đồng Tế Chi Nguyện | 2/1/30913 | 1 | 0,05 | 0,0585 |
| Mảnh Huy Chương Kim Xà Cấp 6 (một phần ba dòng Mảnh Kim Xà cấp 6) | 2/1/31384 | 3 | 0,0333 | 0,0390 |
| Định Hồn Thiên Thạch Thần Thạch | 2/1/1067 | 1 | 0,05 | 0,0585 |
| Đại Định Hồn (món thật từ Kim Xà vòng 4) | 2/1/1113 | 1 | 0,001 | 0,0012 |
| Tu Chân Yếu Quyết | 2/0/554 | 1 | 0,5 | 0,5854 |
| Cây Tứ Linh, trong game là hạt Hồ Lô Hên Xui (`MonPhoBan.SEED_OF`) | 2/1/30269 | 1 | 0,5 | 0,5854 |
| Túi tiền | 2/1/30367 | 1 | 1 | 1,1708 |
| Thiên Thạch Tinh Thạch | 2/1/1009 | 1 | 0,5 | 0,5854 |
| Thiên Thạch linh thạch | 2/1/1068 | 1 | 0,1 | 0,1171 |
| Đôn Hoàng Huyền Thiết, Hổ Phách, Huyền Tinh, Mã Não (mỗi món) | 2/1/31118–31121 | 1 | 1 | 1,1708 |
| Thiết Tinh cấp 1 | 2/1/30533 | 1 | 2 | 2,3416 |
| Thiết Tinh cấp 2 | 2/1/30534 | 1 | 0,5 | 0,5854 |
| Thiết Tinh cấp 3 | 2/1/30535 | 1 | 0,2 | 0,2342 |
| Tẩy Tâm Thạch cấp 1 (món thật từ Kim Xà vòng 3) | 2/1/30521 | 1 | 2 | 2,3416 |
| Tẩy Tâm Thạch cấp 2 (món thật từ Kim Xà vòng 3) | 2/1/30522 | 1 | 0,5 | 0,5854 |
| Tẩy Tâm Thạch cấp 3 (món thật từ Kim Xà vòng 3) | 2/1/30523 | 1 | 0,1 | 0,1171 |
| Luyện Lô Thiết cấp 1 (món thật từ Kim Xà vòng 3) | 2/1/30527 | 1 | 2 | 2,3416 |
| Luyện Lô Thiết cấp 2 (món thật từ Kim Xà vòng 3) | 2/1/30528 | 1 | 0,5 | 0,5854 |
| Luyện Lô Thiết cấp 3 (món thật từ Kim Xà vòng 3) | 2/1/30529 | 1 | 0,1 | 0,1171 |
| Túi Đá Quý cấp 1 (món thật từ Đá quý vòng 1) | 2/1/30998 | 1 | 2 | 2,3416 |
| Túi Đá Quý cấp 2 (món thật từ Đá quý vòng 1) | 2/1/30999 | 1 | 0,5 | 0,5854 |
| Túi Đá Quý cấp 3 (món thật từ Đá quý vòng 1) | 2/1/31000 | 1 | 0,1 | 0,1171 |
| Mật tịch ngẫu nhiên, một trong 16 cuốn phổ thông | 0/107/51–66 | 1 | 0,05 | 0,0585 |
| Thiên Môn Kim Lệnh (VIP) | 2/1/30370 | 1 | 0,01 | 0,0117 |
| Thiên Cang Lệnh (VIP) | 2/95/204 | 1 | 0,01 | 0,0117 |
| Mảnh Huy Chương Cấp 7 (VIP, một phần ba dòng Mảnh Kim Xà cấp 7) | 2/1/31398 | 3 | 0,0167 | 0,0196 |

Món bị bỏ vì game chưa có (tên theo `other.txt`, `nRate` server, tổng 3,096 từ Đá quý vòng 1): Cường hóa quyển 12, 13, 14, 15 (0,1 mỗi món); Ma Đao Thạch cấp 1, 2, 3 (1; 0,5; 0,05); Mảnh Thú Cưỡi (1); Mảnh Giày, Mảnh Phi Phong Kim Xà Cấp 6 (hai phần ba của 0,1); Võ Lâm Bảo Điển (0,01); Hồi Tiên Đơn (0,02); Rương Trấn Phái (0,005); VIP: Mảnh Giày, Mảnh Phi Phong Cấp 7 (hai phần ba của 0,05), Cổ Phổ-Túi Tàn Quyển (0,001), Túi Đá Quý Cấp 7 (0,005), Túi Sách Kỹ Năng Thú Nuôi Cấp 6 (0,005). Khi game có món nào trong số này thì thêm lại vào `TuiQua.ITEMS` với `nRate` server, phần chia lại tự giảm; Luyện Lô Thiết cấp 1–3 sắp thành món thật ở vòng Kim Xà của phiên khác (khóa `luyen_lo_thiet_1..3`), có thì chuyển ba dòng đó từ `DROPPED` sang `ITEMS`. Ngày 27/12/2026 mảnh giày, phi phong Kim Xà cấp 6, 7, Rương Trấn Phái, Túi Đá Quý Cấp 7 đã chuyển sang `ITEMS` (`docs/thiet-ke/mon-chua-co.md` mục 14). Ngày 27/12/2026 Cường hóa quyển 12 tới 15 đã chuyển sang `ITEMS` (`docs/thiet-ke/chia-khoa-vang.md`).

**Sim.** Sim 64 giờ trên HEAD a86d608 và trên bản có Túi Quà giống từng dòng (bỏ cột thời gian chạy thật): sim không gọi `AddOnline`, boss thế giới tắt, nên auto trong sim không nhận túi.

**Kinh nghiệm thay thế [Đ].** Server cho 5.000.000 kinh nghiệm mỗi túi, tức 0,67% một cấp 90 của JX2 (quy theo `WorldBoss.Xp`); 100 túi một ngày là 67% một cấp mỗi ngày, phá nhịp ở `nhip-do.md`. Bản đầu đề xuất 20 × cấp; chủ dự án chốt **500 × cấp** mỗi túi (`TuiQua.XP_PER_LVL`, AskUserQuestion 26/12/2026), cùng lúc chốt giữ cách rút một lần mỗi túi như server và auto không tự mở túi. Số dưới đây tính cho mức 20 × cấp của bản đầu, nhân 25 cho mức đã chốt: nguồn thật mỗi ngày là 5 túi (online, 100 × cấp, khoảng 0,4% một cấp ở cấp 60, trong khi 8 giờ auto ở cấp 60 lên chừng bốn cấp) và từ cấp 79 thêm tới 30 túi hộp boss thế giới (cộng 50 khi tự tay hạ boss): 35 túi ở cấp 90 khoảng 1,2% một cấp. Chọn nhỏ vì chưa đo được nhịp người chơi thật nhận túi (sim không nhận túi); phân vân thì cày lâu hơn. Cấp tối đa (server: `CanModifyExp` ≠ 1) thì 50% 10 danh vọng, 50% 10 điểm sư môn như `tbAdditionAward` **[S]**.

**Giao diện.** Túi đồ: thẻ túi có "Dùng" (một túi) và "Mở hết" (tới 100 túi), kết quả gộp một dòng nhật ký và dòng báo, kèm số túi đã nhận hôm nay. Thẻ món: tên và lời dẫn của `other.txt`, bỏ câu "Nếu như có thân phận Đại Hiệp, phần thưởng nhận được sẽ không khoá!" vì game không có thân phận đó **[Đ]**; icon `布包3a0` ở ô cố định 150 của atlas món hàng (`gen_goods.py`, bảng `AT`). Auto không tự mở túi.

### 15.7 Ảnh và mặc thử ở mọi thẻ của Tủ áo (vòng T14, chủ dự án 26/12/2026)

Chủ dự án gửi ảnh chụp trên điện thoại: thẻ Quyến rũ, Thú cưỡi, Uẩn Linh chỉ có chữ, danh sách vật liệu dồn một đoạn, dòng ngựa thiếu dấu cách trước "mị lực"; yêu cầu "bổ sung ảnh mô tả các phần thiếu, bổ sung tính năng mặc thử".

**Ảnh.** Mọi tranh lấy đúng tranh lớn của client JX2, không vẽ mới (`Tools/Jx2Gen/gen_tuao_icons.py`, bảng khóa `Runtime/UI/Panels/TuAoArtGen.cs`, đọc ở `TuAoArt`):
- Uẩn linh: cột icon lớn của `cixiu.txt` theo detail, particular của `UlDef.T`, đủ 423 trên 423 uẩn linh (77 tranh). Ô viền màu theo cấp món (1–2 thường, 3–4 tốt, 5–6 hiếm, 7 cực phẩm, 8 thần binh) **[Đ]**.
- Hộp ngoại trang 2/1/31127–31129 (`coll_057a0`) và túi trang sức 2/1/315xx (`荣耀之金牌盒a0`): cột "Hiện hình lớn" của `other.txt`.
- Thú cưỡi dùng icon ngựa sẵn có (`MountUi.Icon`, viền theo bậc); trang sức đeo hông dùng icon món như thẻ Trang sức; vật liệu uẩn linh dùng tranh atlas món hàng (`GearUi.GoodsArt`).
- Không món nào của Tủ áo còn thiếu tranh, nên không có mục mới cho agent thiết kế.

**Mặc thử** (chỉ là hình: `Portrait3D.TryLook`, `Portrait3D.TryMount`; không đổi đồ, ngựa đang dùng). Chạm một hàng ở bất cứ thẻ nào thì bên phải là chân dung 3D xem thử (kéo ngang để xoay) và thẻ xem trước:
- Thú cưỡi: chân dung ngồi trên con đang chọn, dựng như `Hero3D.SyncHorse` (bộ riêng theo `MountDef.Kind` kèm động tác người cưỡi của kiểu, không có thì bộ ngựa theo `MountDef.Draw`), động tác 骑马<vũ khí>站立; thú HideWeapon ẩn vũ khí, Diều Bay ẩn người. Khung lùi ra theo chiều cao người cưỡi. Thẻ ngựa (`MountUi.Card`) ghi "Đã có" hay "Xem thử" khi không phải con ở ô thú cưỡi. Mở thẻ thì chọn sẵn con ở ô thú cưỡi.
- Quyến rũ: trang sức đeo hông mặc thử như thẻ Trang sức; hộp ngoại trang mặc cả bộ mở ra theo dáng (`TiemQuyenRu.Contents`, bảng `BOXES`); thú cưỡi cưỡi thử như trên. Túi trang sức: lời dẫn client ghi "Mở nhận 1 bộ trang sức đeo hông <tên> tương ứng", nên xem thử bộ ba món ngăn trang sức cùng tên nhóm, cùng dáng **[Đ]**; túi vẫn không đổi được vì server không có `ornament_bag.lua`. Dưới chân dung là danh sách món của bộ, chạm một món thì thẻ bên phải đổi sang món đó.
- Uẩn Linh: JX2 và game không có hình cho uẩn linh trên ngoại trang (chỉ là dòng thuộc tính), nên xem thử là ngoại trang phần đó mang uẩn linh đang chọn: món đang mặc ở phần đó (giữ dòng chuyển sinh gắn sẵn), chưa mặc thì món đầu đã lưu trong tủ, rồi món đầu đang bán đúng dáng; thẻ đồ hiện dòng uẩn linh, chân dung mặc món đó. Chạm được ở hàng của mục Ngăn, các tiệm và ô phối phương đã lưu.

**Giao diện.** Mỗi hàng của Thú cưỡi, Quyến rũ, Uẩn Linh có ô icon 40–44 điểm ảnh như các thẻ khác; dòng ngựa ghi "Mị lực, bậc, tốc chạy, trạng thái" trong một nhãn (hết lỗi dính chữ); dải vật liệu uẩn linh thành ô icon có số ở góc và tên nhỏ dưới ô; phối phương đã lưu thành ô nhỏ có icon thay cho chuỗi chữ. DevShot `-lk-panel tuao_ban,tuao_co,tuao_thu,tuao_ngua,tuao_ul,tuao_ul2,tuao_qr,tuao_qr2,tuao_qr3,tuao_qr4,tuao_ts,tuao_cl` (`DevShot.TuAoSeed`: ba thú cưỡi, điểm quyến rũ, Phong Hoa, uẩn linh, phối phương, vật liệu, một ngoại trang vĩnh viễn trong túi; mở đúng thẻ, chọn sẵn một hàng).

**Sửa ngày 27/12/2026** (chủ dự án xem trên điện thoại):
- Thẻ xem trước có tranh của chính hàng đang chọn như các thẻ khác (`GearUi.PicCard`). Uẩn Linh: thẻ là uẩn linh (icon lớn của `cixiu.txt`, viền theo cấp, phần, tác dụng, đang giữ, phối phương đã lưu chưa, một dòng ghi món ngoại trang đang mặc thử trên chân dung); chân dung vẫn mặc ngoại trang phần đó như trên, phần chưa có món nào thì chỉ có thẻ. Hàng vật liệu ở mục Vật liệu chạm được, thẻ là thẻ món hàng như Túi đồ. Quyến rũ: hộp ngoại trang, túi trang sức chưa chạm món nào thì thẻ là chính hộp, túi (tranh "Hiện hình lớn" của `other.txt`, mốc Mị lực, giá điểm, số món mở ra, lời dẫn client, lý do chưa đổi được); chạm một món dưới chân dung thì thẻ món đó, chạm lại thì về thẻ hộp, túi.
- Nền chân dung luôn trong suốt, kể cả khi thử hay đeo trang sức đeo hông (bản T14 tô đặc nền để cánh không mất). Hiệu ứng trang sức trên chân dung (`Humanoid3D.AlphaFx`) dùng bản cộng sáng có ghi kênh alpha (shader `LacKiemJx2Fx`, `_AddA`: alpha theo độ sáng phần cộng, nhân 2, kẹp 1), nên cánh, quầng ngoài thân vẫn hiện khi UI ghép ảnh; người ngoài thế giới vẽ như cũ. Khung thử có quầng màu phái và vòng sáng dưới chân như chân dung bảng Nhân vật (`CharPanel.DrawGround`).
- Dải vật liệu uẩn linh ghi tên gọn tối đa hai dòng ("Thiên Huyễn cấp 1", "Tinh Hoa cấp 4"), tên đủ ở tooltip.
- Số trong lời nhắn, lý do và nhật ký của game có dấu chấm ngăn hàng nghìn ("Tổng Mị lực cần từ 95.000."): `Js.Grp` thay `Js.Num` ở các dòng chữ hiển thị của Core, Runtime; khóa lưu, id vẫn dùng `Js.Num`.

### 15.8 Thẻ Phong Hoa: Phiếu Đổi Ngoại Trang (chủ dự án chốt 27/12/2026)

Nghiên cứu ở `~/personal/jx2-combat-formula/research/mon-pho-ban/nhom-b-he-khac.md` mục 2. Chủ dự án chốt: **không thêm NPC Đại Sứ Phong Hoa**; thêm **thẻ Phong Hoa** trong Tủ áo, mua bằng Phiếu Đổi Ngoại Trang **kèm** điểm Phong Hoa theo bảng server của Tiệm Phong Hoa 3071 và Tiệm Trang Sức Phong Hoa 3128. Ngăn Trang sức bán bằng điểm (vòng T9) giữ nguyên, nên cùng một món trang sức có hai đường mua song song. Ký hiệu **[Đ]** là quyết định của agent code ở chỗ server, CN, VNG lệch nhau mà quyết định chưa nói tới.

- **Phiếu** 2/1/31233 (`PhongHoa.PHIEU`, `phieu_doi_ngoai_trang`): món hàng trong `c.Mats`, tên và lời dẫn `other.txt` (lời dẫn còn nhắc Đại Sứ Phong Hoa như server), icon `普通外装兑换券a0` ở ô atlas 360. Nguồn là bảy dòng của bảng thưởng Lương Sơn như server (`docs/thiet-ke/mon-pho-ban.md` mục 2.3). Nút Mở ở Túi đồ mở thẳng thẻ Phong Hoa.
- **Bảng hàng** (`Data/PhongHoaGen.cs`, sinh bằng `python3 -I Tools/Jx2Gen/gen_phonghoa.py` từ `equip_shop.txt`, `equip_shop_goods.txt`, `equip_shop_exchange.txt`): mọi hàng của 3071, 3128 có `CostItem` là phiếu, theo thứ tự server, 193 hàng (3071: 125, 3128: 68), cả bốn dáng như server, thẻ chỉ bày hàng hợp giới tính, dáng của người chơi (dáng 1, 3).
  - 3071: ngoại trang thường (Chính Dương, Thần Xà, Hào Khí, Linh Khí) 5 phiếu + 50 điểm; ngoại trang chiến trường (Lôi Hổ, Lôi Hổ Giáng Lâm, Hỏa Phụng, Hỏa Phụng Giáng Thế) 10 + 100; Thiên Hạ Vô Song (Chích Vân) 40 + 400; 15 túi ngoại trang 408 + 816; Xe Tuần Lộc đỏ, xanh lục 2.000 + 15.000.
  - 3128, phần trả phiếu: Thanh Bình Nhạc, Đạp Sa Hành, Thiên Thu Tuế (đầu vai 576 + 4.320, lưng 1.440 + 10.800, chân 384 + 2.880), Đường Hàn Nhạn (1.152 + 8.640, 2.880 + 21.600, 768 + 5.760), Hộc Châu 600 + 3.000, Mai Tiêu Tuyết 1.000 + 5.000, Túy Phách 400 + 2.000, Xúc Xắc Ma Thần nhỏ 500, lớn 1.000 phiếu (không trừ điểm).
  - Không làm: Quà Đại Sứ Phong Hoa 2/1/31508 của 3071 (chỉ trả 100 điểm, không có phiếu, món chưa có), phần còn lại của 3128 trả bằng Vé Đổi Trang Sức Ngoại Trang 2/1/31320 (quyết định chỉ nói hàng trả phiếu).
- **Luật** (`Game.PhWhy(i)`, `Game.PhBuy(i)`, `Game.PhPhieu`, `Game.PhName(i)`; luật ở `Data/PhongHoa.cs`): mỗi lần đổi trừ đủ số phiếu (bản khóa trước, như `TakeGoods`) và điểm Phong Hoa (`c.Mats[TrangSuc.K_PTS]`, task 3407); thiếu một trong hai thì từ chối, không trừ gì. Món nhận vĩnh viễn và khóa (`BangdingFlag 1`; VNG: "mọi ngoại trang đổi ra từ cửa hàng Phong Hoa đều là vĩnh viễn"), vào hành trang qua `TtGive`; thu vào tủ áo hay ngăn trang sức thì cộng Mị lực theo luật cũ. Xe Tuần Lộc vĩnh viễn qua `GainMountTimed`, có bản vĩnh viễn rồi thì không đổi nữa. Hành trang đủ chỗ mới đổi; nộp hết phiếu thì ô của chồng phiếu tính là trống. Auto, sim không dùng, không đổi `SAVE_V`.
- **Túi ngoại trang [Đ]**: mở ngay khi đổi, nhận cả bộ đúng dáng theo `tBoxes` của `ib_present_box.lua`, như hộp của Tiệm quyến rũ (`PhongHoa.BOXES`, 11 túi). Bốn túi máy chủ không mở được: Thủ Tuế 31379 (trỏ `item_shousuibag.lua` mà server không có), Vũ Châu 31362 (không có script), Sương Khinh 31537, Yên Minh 31538 (trỏ `ib_present_box.lua` nhưng `tBoxes` không có dòng). Chủ dự án chốt 27/12/2026 cho bốn túi này mở ra **bộ ngoại trang cùng tên** của tủ áo, đúng dáng người chơi như các túi khác (`PhongHoa.SAME_NAME`, tên bộ theo lời dẫn `other.txt` của túi và nhóm của `ThoiTrang.COATS`) **[Đ: lệch server, chủ dự án chốt 27/12/2026]**: Thủ Tuế ra bộ Thủ Tuế Trang (`108/109/110_905` dáng 1, `_907` dáng 3; tên món trong `items.tsv` là Thủ Tuế Tuyết Đai, Y, Trang và Thủ Tuế Tuyết Trâm, Y, Quần), Vũ Châu ra bộ Vũ Châu (`_1033`, `_1035`), Sương Khinh ra bộ Sương Khinh (`_1109`, `_1111`), Yên Minh ra bộ Yên Minh (`_1113`, `_1115`). Cả bốn đều tìm được bộ nên hiện không còn túi khóa; túi nào sau này không có bộ cùng tên trong tủ áo thì vẫn khóa, lý do ghi rõ. Vị Ương 31359 có dòng trong `tBoxes` nhưng `other.txt` không gắn script; game vẫn mở theo `tBoxes` **[Đ]**.
- **Giao diện** (`TuAoPanel.PhongHoa.cs`, thẻ thứ chín `TuAoPanel.T_PH`): dòng đầu điểm Phong Hoa và số phiếu; bốn phần Ngoại trang, Túi ngoại trang, Thú cưỡi, Trang sức đeo hông, ngoại trang và trang sức chia tiếp theo tên bộ của tủ áo, ngăn trang sức; mỗi hàng có ô icon gốc JX2 (túi theo tranh lớn `other.txt`: `文魁花锦盒a0`, `coll_057a0`, sinh bằng `gen_tuao_icons.py`), phần, mị lực, giá phiếu và điểm, nút Đổi, lý do đỏ. Chạm hàng thì xem thử như thẻ Quyến rũ (mục 15.7): ngoại trang, trang sức mặc thử, túi mặc cả bộ và thẻ túi (lời dẫn `other.txt`), Xe Tuần Lộc cưỡi thử. Câu tự viết ghi ở mục 14.
- **Test**: `Tests/EditMode/PhongHoaTests.cs` (bảng theo server, giá phiếu kèm điểm, thiếu phiếu hay điểm bị từ chối, phiếu khóa nộp trước, nhận đúng món vĩnh viễn và khóa, túi mở đúng dáng, bốn túi mở ra bộ cùng tên đúng dáng, Xe Tuần Lộc, hành trang đầy, bảng thưởng Lương Sơn trỏ đúng món).
