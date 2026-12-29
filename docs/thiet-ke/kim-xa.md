# Kim Xà (trang bị dưỡng thành JX2)

Chủ dự án giao ngày 24/12/2026, chốt làm từ Kim Xà cấp 1 (1 sao) vì "cấp 9 còn rất lâu mới tới". Ngày 26/12/2026 chủ dự án chốt mở rộng lên 2 tới 7 sao (mục 8). Trang duyệt: https://claude.ai/artifact/K8ZFobmcevjMd9uCt1HxZM (collection `reviews`, mục KX-1 tới KX-12). Chủ dự án duyệt cả 12 phương án đề xuất ngày 24/12/2026.

Ký hiệu: **[S]** đọc thẳng từ bảng server JX2 offline, **[V]** từ trang VNG (bản lưu web.archive.org), **[Đ]** suy đoán hay tự chọn.

Từ 29/12/2026 cách rút dòng, cấp dưỡng thành, nuôi và tinh luyện ở tài liệu này dùng chung cho mọi món dưỡng thành của server mà game có (Thiên Hạ Vô Song, Vô Song Chiến Thần, Chiến Khí Sát Thần, Linh Đồ, Hào Hiệp, Ẩm Huyết, Sát Tinh, Phá Hồn): xem `docs/thiet-ke/duong-thanh.md`.

## 1. Kim Xà trong JX2

- Kim Xà là tên Việt của hệ "Dưỡng thành trang bị" (`equip_feed`), ra mắt ở VLTK2 sau bảo trì 15/06/2013 cùng bản Thiên Sư Xuất Trận **[V]**. Bộ ba món: Áo Choàng (genre 0, detail 152), Huy Chương (153), Giày (154) **[S]**.
- "Cấp" Kim Xà là số sao (1 tới 10). Mỗi món còn có cấp dưỡng thành riêng; bậc 1 sao có 8 cấp **[S]**. Bậc 1, 2 chưa chia hệ; bậc 3 tách ngũ hành; Sĩ, Hiệp, Ẩn từ bậc 4 **[S]**.
- JX2 không có cách nâng thẳng 1 sao lên 2 sao: món sao cao lấy từ túi, rương; món sao thấp làm thức ăn **[S][V]**.

## 2. Món 1 sao

| Món | Tên | Mã (g, d, p) | Phòng thủ ngoại, nội | Độ bền |
|---|---|---|---|---|
| Áo choàng | Áo Choàng Tạo Bố | 0, 152, 1 | 20, 20 | 100 |
| Huy chương | Huy Chương Đồng Chế | 0, 153, 1 | 20, 20 | 100 |
| Giày | Giày Vải Thô | 0, 154, 1 | 20, 20 | 100 |

- Bảng `settings/item/cape.txt`, `badge.txt`, `foot.txt` dòng 1 **[S]**. Tooltip VNG ghi 19 tới 21 **[V]**; game dùng số của bảng.
- Không có thưởng bộ (`suit_attribute` dòng 31123, 31132, 31141 trống), không có thuộc tính gốc **[S]**.
- Bán tiệm được, giao dịch được, khóa khi mặc, không vứt được **[S][V]**.
- Cấp nhân vật yêu cầu 70 như VNG (KX-3) **[V]**. Bảng server ghi 99 ở cột cấp yêu cầu, nghi là mã khác.
- Tên, tranh, lời dẫn lấy nguyên của JX2 (KX-2).

## 3. Dòng thuộc tính

- Món 1 sao có 2 dòng hiện (dòng phát triển) và 2 dòng ẩn (dòng mở khóa) **[S]**.
- Dòng hiện: `equip_feed_grow` ID 1. Dòng 1 rút từ nhóm 1 (hạng D khoảng 60%, C 40%), dòng 2 rút từ nhóm 2 (D 50%, C 30%, B 20%) trong `equip_feed_attr_group`; mỗi dòng của nhóm có mã thuộc tính, trọng số (tổng 10.000) và nhóm xung đột: hai dòng cùng nhóm xung đột không ra trên một món **[S]**.
- Dòng ẩn: `equip_feed_unlock` ID 1, mở ở cấp dưỡng thành 4 và 8, cả hai rút từ nhóm 9 (D 60%, C 40%, 50 thuộc tính) **[S]**. Dòng ẩn rút ngay khi món sinh ra và hiện mờ trên thẻ đồ cho tới khi mở, như tooltip VNG **[V]**.
- Mỗi mã thuộc tính trỏ tới `item_attribute` (loại hiệu ứng `state_*`, trị "a;b" tăng dần theo cấp thuộc tính). Trị hiển thị ở cấp thuộc tính L là (a + (L − 1) × b) / 10; đã khớp tooltip VNG: Sinh lực 13088 "2500;200" ra +250, Thân pháp 13082 "50;10" ra +5, Nội công C 13092 "100;10" ra +10 **[S][V]**. Dòng ẩn có cấp thuộc tính 1.
- Dòng mà game chưa có cơ chế thì bỏ khỏi bảng rút cho tới khi game có (KX-5). Danh sách dòng bị bỏ ghi ở mục 7.
- Nhóm hỗ trợ có tỉ lệ 0 ở phần trăm ngoại công, nội công, sát thương, độc, nên các dòng đó không bao giờ ra **[S]**.

## 4. Nguồn nhận (KX-6)

- Túi Trang Bị Kim Xà ở Ngự Các, giá 150 xu (300 linh thạch hoặc 3.000 linh thạch khóa) như VNG lúc ra mắt **[V]**. Mở ra một món theo tỉ lệ rương JX2: 1 sao 30%, 2 sao 30%, 3 sao 30%, 3 sao ngũ hành Kim tới Thổ 1% mỗi hệ, Âm 5% **[S]**; trong bậc, ba ô ngang nhau **[Đ]**. Trước 26/12/2026 túi chỉ ra 1 sao.
- Bang hội, yến tiệc, rương phó bản làm sau thì thêm nguồn theo server **[S]**.

## 5. Các vòng

1. Vòng 1: ba ô Áo choàng, Huy chương, Giày; ba món 1 sao; dòng hiện, dòng ẩn (chưa mở); Túi Trang Bị Kim Xà ở Ngự Các; auto tự mặc khi ô trống (KX-12).
2. Vòng 2: dưỡng thành ở NPC Ngũ Hành Tôn Giả, Thành Đô (240/223) **[V]**: 8 cấp, kinh nghiệm từng cấp 200, 600, 1.000, 1.200, 1.800, 2.400, 2.800, tổng 10.000 **[S]**; thức ăn Thiết Tinh cấp 1, 2, 3 cho 200, 400, 1.000, món Kim Xà khác cho 300 tới 6.200 theo cấp **[S]**; phí theo kinh nghiệm hệ số 0,25 **[S]**; Thiết Tinh cấp 3 ở Ngự Các 30 xu, cấp 1 và 2 thưởng chiến trường, lôi đài (KX-9).
3. Vòng 3: tinh luyện (Luyện Lô Thiết cấp 1 cộng 20.000) đổi dòng ẩn, xem rồi giữ hay hủy **[S][V]**; trùng luyện (Tẩy Tâm Thạch) server tắt nên không làm; mở khoáng, ghép bằng Băng Tinh Thạch. Đã làm ngày 26/12/2026, xem mục 10.
4. Vòng 4: cường hóa +1 tới +15 bằng bảng riêng của JX2 (phòng thủ cộng 2, 3, 3, 6, 8, 12, 16, 5, 5, 5, 4, 4, 4, 3, 3; tỉ lệ 100% xuống 1%; Mảnh Thiên Thạch, Thiên Thạch, Thiên Thạch Tinh Thạch) **[S]**, tách khỏi cường hóa đồ đang có (KX-11). Đã làm ngày 26/12/2026, xem mục 11.

## 6. Nguồn dữ liệu

- Bảng server: `~/personal/jx2offline_tuan/extract/server/settings/item/{foot,cape,badge,other}.txt`, `settings/equip_feed/` (exp, grow, unlock, attr_group), `enhance/`, `equip_evolution`, tiệm Lệnh Bài Bang Hội (shop 3036), script `online/tong_feast/`. Chữ Việt TCVN3, chữ Trung GBK; giải mã bằng `~/personal/jx2-assets/tools/rules/common.py`. Bảng thuộc tính: `~/personal/jx2-assets/catalog/rules/items/item_attribute.json`.
- VNG: bản lưu volam2.zing.vn tin 6366 (Dưỡng thành trang bị), 6376 (Ngự Các, Túi Trang Bị Kim Xà), 6440 (cường hóa Kim Xà); các trang sự kiện Kim Xà 4 tới 10.
- Script `golden_snake_equip_*.lua` không có trong bản server bung.

## 7. Khi code

### Vòng 1 (24/12/2026)

- Dữ liệu: `Tools/Jx2Gen/gen_kimxa.py` sinh `Core/Data/KimXaData.cs` (lên git, lõi chạy được khi máy không có Jx2Data): ba món, bảng phát triển, bảng mở khóa và 265 dòng của nhóm 1, 2, 9. `gen_items.py` nối ba mẫu 152_1, 153_1, 154_1 vào cuối `Jx2Data/items.tsv` và atlas icon (ô 733 tới 735, ô của món cũ không đổi); `gen_goods.py` thêm icon túi ở ô 7.
- Ô `cape`, `badge`, `foot` (`KimXa.SLOTS`) nằm ngoài `Items.SLOTS`, nên đồ rơi, quà, bot không sinh ra Kim Xà; không đặt tên ô là `boots` vì `ApplyJx2` đổi boots thành ring. Bảng Nhân vật máy tính mỗi bên năm ô (giày ở cột trái; áo choàng, huy chương ở cột phải trên ô thú cưỡi); bản điện thoại thêm cột phải gồm ba ô Kim Xà và ô thú cưỡi (trước ô thú cưỡi nằm ở góc khung chân dung).
- `Item` thêm `Hide` (dòng ẩn) và `Bind` (khóa), đều để trống ở món khác, nên không tăng `SAVE_V` (như lần thêm ô quần).
- Trị số dòng dùng đúng số JX2 chia 10 theo khóa chỉ số của game, không qua `Jx2Attrs.CURVE` như dòng ngẫu nhiên của đồ thường. Vì vậy dòng Kim Xà theo thang JX2 (Sinh lực +250, tiềm năng +5 tới +10), khác thang dòng của đồ thường (trần Sinh lực của dòng đồ cấp 70 khoảng +146). Sinh lực nhân vật đã theo thang JX2 nên giữ số JX2 **[Đ]**.
- Điểm tổng lực công kích ngoại công, nội công (`state_p_attack_point_add`, `state_m_attack_point_add`) quy sang Sát thương (`dmg`) theo chủ dự án chọn ngày 25/12/2026; chỉ áp cho Kim Xà (`KimXa.ALIAS`), dòng cùng loại trên đồ thường vẫn chưa có tác dụng.
- Dòng bị bỏ khỏi bảng rút vì game chưa có cơ chế (KX-5): giảm cấp yêu cầu, độc cổ, độc sát, tọa thiền hồi sinh lực và nội lực, giới hạn trọng lượng, hiệu quả dược hồi nội lực, hao mòn vũ khí; nhóm dòng ẩn bỏ thêm sát thương cân bằng, bỏ qua giãn cách, triệt tiêu và phản đòn theo điểm, phản độc. Từ 25/12/2026 thể lực tối đa (điểm, phần trăm), thời gian hỗ trợ tấn công và phòng thủ, sát thương lan (`state_spatter`) có tác dụng theo công thức engine SO2GameSvrD (thể lực qua `Jx2Attrs.MAGIC` chung, còn lại qua `KimXa.ALIAS`; docs/thiet-ke/thuong-hai-chau.md mục 7), nên các nhóm dòng giữ thêm trọng số của các dòng đó. Trong phần còn lại, mỗi dòng giữ trọng số gốc. Thêm loại hiệu ứng vào `Jx2Attrs.MAGIC` thì dòng đó tự được rút.
- Dòng ẩn rút ngay khi sinh, cấp dòng 1 (cột AttrLv của nhóm 9), hiện mờ trên thẻ đồ dạng "Cấp 4: … (chưa mở)" và không cộng chỉ số. Một nhóm xung đột chỉ ra một lần trên cả bốn dòng **[Đ]**.
- Phòng thủ cố định 20/20 theo bảng, không gieo ±10% như giáp JX2 khác. Món 1 sao lấy đúng particular 1 của mỗi bảng.
- Túi: lời dẫn, tranh của JX2 (vật phẩm 2/1/30544); tên rút thành "Túi Kim Xà" (JX2: "Túi Trang Bị Kim Xà Cuồng Vũ") cho vừa luật tên món hàng 2 tới 4 chữ của `ShopTests`, thêm dấu chấm cuối lời dẫn. Lời dẫn JX2 ghi 1 tới 3 sao; dòng công dụng ghi rõ vòng này chỉ ra 1 sao. Ngự Các của bản server bung không bán túi này, nên đặt ở mục Kỳ Trân Các **[Đ]**.
- Túi mua bằng linh thạch khóa ra món khóa; túi mua bằng linh thạch ra món chưa khóa, khóa khi mặc. Món khóa không bày sạp, bot không hỏi mua, không rơi khi chết vì PK; bán thương nhân vẫn được.
- Kim Xà không phân giải, không cường hóa ở thợ rèn (cường hóa riêng ở vòng 4), không tính là đồ thừa khi bán hàng loạt hay khi auto bán, xét đầy túi.
- Auto: chủ dự án chốt ngày 22/12/2026 rằng auto trong game không đụng đồ (`Bot.cs`, test `AutoTrongGameKhongDungDo`), ngược với KX-12. Ngày 25/12/2026 chủ dự án chọn giữ luật 22/12: auto không mặc Kim Xà, người chơi tự mặc. Tên túi "Túi Kim Xà" cũng được giữ.
- RNG riêng `KxRng` (gieo theo đồng hồ nhân vật) cho chọn món và rút dòng.
- Chụp soi: DevShot `char_kx` (cấp 70 mặc ba món; thêm `+` thì mở thẻ áo choàng), `bag_kx` (Túi đồ, thẻ món chưa khóa), `shop_kx` (Ngự Các mục Kỳ Trân Các).

## 8. Kim Xà 2 tới 7 sao (26/12/2026)

Chủ dự án chốt ngày 26/12/2026 (AskUserQuestion) làm Kim Xà 2 tới 7 sao trước Sự kiện tháng và Đá quý. Phần này là dữ liệu và nguồn nhận; dưỡng thành, trùng luyện, tinh luyện, cường hóa làm ở các vòng 2 tới 4 ở mục 5.

| Bậc | Áo choàng (152) | Huy chương (153) | Giày (154) | Phòng thủ | Cấp yêu cầu |
|---|---|---|---|---|---|
| 2 sao | Cẩm Đoạn (2) | Thiết Chế (2) | Tinh Trí Bố Hài (2) | 25/25 | 80 |
| 3 sao | Hỏa Vân (3) | Ngọc Chế (3) | Bố Chế Cao Đồng Ngoa (3) | 30/30 | 90 |
| 3 sao ngũ hành | Ngũ Hành Kim, Mộc, Thủy, Hỏa, Thổ, Âm Chế (4 tới 9) | như áo choàng | Chiến Hài ngũ hành | theo bảng | 80 |
| 4 sao | Du Hiệp, Thiết Huyết, Vân Du (26 tới 28) | Du Hiệp, Thiết Huyết, Vân Du | Trường Hài Du Hiệp, Chiến Hài Thiết Huyết, Đạo Hài Vân Du | theo bảng | 80 |
| 5 sao | Hiệp Cốt, Quỷ Phù, Đằng Vân (29 tới 31) | Hiệp Cốt, Quỷ Phù, Đằng Vân | theo bảng | theo bảng | 590 |
| 6 sao | Hoan Lăng, Đằng Giao, Khởi Phượng (32 tới 34) | Hoan Lăng, Đằng Giao, Khởi Phượng Chương | theo bảng | theo bảng | 590 |
| 7 sao | Sát Lang, Nhuệ Nha, Mộng Sát (35 tới 37) | Sát Lang, Nhuệ Nha, Mộng Sát | theo bảng | theo bảng | 590 |

- Tên, lời dẫn, phòng thủ, mã bảng phát triển, mở khóa, kinh nghiệm theo bảng server (`catalog/rules/items/{cape,badge,foot}.json`, cột phòng ngự của bảng UTF-8) **[S]**. `gen_kimxa.py` (`STARS`) sinh 63 món và 1.972 dòng thuộc tính trong 96 nhóm; `gen_items.py` (`kx_add`) nối 60 mẫu mới sau trang sức để ô icon của món cũ không đổi.
- Cấp yêu cầu theo cột của bảng server, riêng 1 sao giữ 70 theo VNG (KX-3). 590 là trùng sinh 5 cấp 90, so trùng sinh × 100 + cấp (`KimXa.LvlOk`); thẻ đồ ghi "cần trùng sinh 5 cấp 90". Đồ JX2 khác có cấp 590, 690, 790 vẫn theo luật cũ của game (chưa mặc được), cần quyết định riêng.
- Particular 10 tới 25 là áo choàng, huy chương, giày chiến trường (Tống, Liêu Tướng Quân, Nguyên Soái) và 38 tới 40 là 8 sao: chưa làm.
- Nguồn nhận: Túi Kim Xà theo tỉ lệ rương (mục 4); bảng thưởng phó bản (áo choàng ở Địa Huyền Cung, huy chương ở Lương Sơn, giày ở Vạn Kiếm Trũng) trao món Kim Xà qua `DunCard.Kx`, `VktCard.Kx`; Mảnh Huy Chương Kim Xà cấp 6, cấp 7 (2/1/31384, 31398, ô atlas món hàng 141, 142): đủ 1.000 mảnh trùng luyện được một huy chương 6, 7 sao, bốc đều một trong ba của bậc **[Đ]** (script `golden_snake_equip_fragment.lua` không có trong bản bung).
- Dòng hiện, dòng ẩn của các bậc dùng cùng cách rút như 1 sao (mục 3) với bảng phát triển, mở khóa của bậc đó. Cấp dưỡng thành vẫn là 1 cho tới vòng 2.
- Kiểm tra: `KimXaTests.NhieuSao` (bảng, sinh món, cấp 590, tỉ lệ túi, bảng thưởng, mảnh huy chương).


## 9. Vòng 2: dưỡng thành (26/12/2026)

- **Nơi nuôi:** Ngũ Hành Tôn Giả ở Thành Đô (`jx300_nhtg`; `equip_feed_npc.lua`: mẫu Côn Lôn Tân Chưởng Môn, map 300 (1921, 3576)) **[S]**. Trên server, hội thoại NPC bị chú thích và người chơi nuôi bằng cách dùng Thiết Tinh (mở khung CommonEnhanceItem 101); game không có khung đó nên nuôi qua tấm hội thoại của NPC **[Đ]**.
- **Bảng kinh nghiệm** (`equip_feed_exp`, `KimXa.EXP`, sinh bởi `gen_kimxa.py`) **[S]**: mỗi bậc một dòng gồm kinh nghiệm lên từng cấp, kinh nghiệm khi làm thức ăn theo cấp dưỡng thành và theo cường hóa. 1 sao 8 cấp (200, 600, 1.000, 1.200, 1.800, 2.400, 2.800); 2 sao 9 cấp; 3 sao, 3 sao ngũ hành 10 cấp; 4 sao 11 cấp; 5 tới 7 sao 12 cấp.
- **Thức ăn:** Thiết Tinh cấp 1, 2, 3 (dòng "Thực phẩm 1, 2, 3 sao") cho 200, 400, 1.000 kinh nghiệm mỗi viên; món Kim Xà khác trong hành trang cho kinh nghiệm theo cấp dưỡng thành của nó (1 sao cấp 1 là 300) cộng theo cường hóa, món bị dùng mất **[S]**.
- **Phí:** kinh nghiệm nhận × hệ số theo số sao của món được nuôi (`common_enhance_ef_feed` MoneyRate: 1 sao 0,25, 2 sao 0,5, 3 sao 1, 4 sao 0,88, 5 sao 1,32, 6 sao 0,86, 7 sao 1,32), tính bằng đồng JX2 **[S]**; bảng ghi theo EnhanceID 1 tới 9, game hiểu là số sao **[Đ]**. Từ vòng 3 lấy bản tệp rời `settings/item/equip_feed/common_enhance_ef_feed.txt` (17/08/2024), mới hơn bảng pak đã dùng ở vòng 2 (6 sao 1,75, 7 sao 2,64); VNG từng báo giảm phí dưỡng thành Kim Xà cấp cao **[S][V]**.
- **Lên cấp:** kinh nghiệm dồn qua nhiều cấp trong một lần; ở cấp tối đa phần thừa mất. Dòng hiện tính lại theo cấp dòng của bảng phát triển (`KimXa.Regrow`); dòng ẩn mở khi cấp dưỡng thành tới cấp mở của bảng mở khóa và từ đó cộng chỉ số (`KimXa.Unlocked`, `Chars.CalcStats`). Thẻ đồ hiện cấp, kinh nghiệm, dòng ẩn đã mở sáng như dòng thường.
- **Lưu:** `Item.Fl` (cấp dưỡng thành, null là 1), `Item.Fx` (kinh nghiệm của cấp đang nuôi), để trống ở món khác nên không tăng `SAVE_V`.
- Kiểm tra: `KimXaTests.DuongThanh`.

## 10. Vòng 3: tinh luyện, mở khoáng, Băng Tinh Thạch (26/12/2026)

Nguồn: `equip_evolution.txt`, `equip_feed_npc.lua`, `item_*_park.lua`, `bingjingshi.lua`, `equip_shop*.txt` của server; khung EquipEvolution của client (`raw/ui/b9cdb1a2.txt`); tin VNG 6366, 6376, 6505. Bản tra cứu đủ tệp và dòng ở `research/kim-xa/vong-3.md` của `~/personal/jx2-combat-formula`.

- **Tinh luyện** (EquipEvolution 3, đang chạy trên server) **[S][V]**: ở Ngũ Hành Tôn Giả, mỗi lần một Luyện Lô Thiết đúng cấp của món cộng phí: 1 sao cấp 1 cộng 20.000 đồng JX2, 2 sao cấp 2 cộng 40.000, 3 sao và 3 sao ngũ hành cấp 3 cộng 60.000, 4 sao cấp 4 cộng 80.000, 5, 6, 7 sao cấp 5, 6, 7 cộng 100.000 (`KimXa.EVO`, sinh bởi `gen_kimxa.py`). Rút lại mọi dòng ẩn trong một lần theo nhóm của bảng mở khóa, cấp dòng theo dòng vừa rút như lúc sinh món; dòng hiện, cấp dưỡng thành, cường hóa giữ nguyên; nhóm xung đột của dòng hiện không ra lại (`KimXa.RollHide`). Xem kết quả rồi chọn Thu hoạch (nhận dòng mới) hay Hủy bỏ (giữ dòng cũ); vật liệu, phí mất trong cả hai trường hợp. Kết quả chờ không lưu vào save: đóng game giữa chừng là giữ dòng cũ, như server khi đóng khung. Rút cả dòng chưa mở **[Đ]**, vì ảnh VNG chỉ có món cấp tối đa. Server mở khung khi dùng Luyện Lô Thiết ở bất cứ đâu; game làm ở tấm hội thoại của Ngũ Hành Tôn Giả như dưỡng thành **[Đ]**.
- **Trùng luyện** (EquipEvolution 2, Tẩy Tâm Thạch): server tắt (`_equip_feed_do_chongzhu` chỉ báo "Tính năng tạm đóng"), game không làm. Tẩy Tâm Thạch vẫn có, ghép được bằng Băng Tinh Thạch, dùng thì báo tạm đóng **[S]**.
- **Tẩy luyện** (EquipEvolution 4, 5 sao trở lên, khóa một dòng bằng Linh Thạch khóa (1) tới (6), rút lại 5 dòng kia): server chạy nhưng không có nguồn nào ra Bích Túy để đổi viên khóa, và tên "Linh Thạch khóa" trùng tiền tệ của game. Chưa làm, chờ chủ dự án chốt nguồn và tên **[S]**.
- **Mở khoáng** **[S]**: Tẩy Tâm Thạch Khoáng (2/1/30536) cần 1 Bí Ngân Toản, Luyện Lô Thiết Khoáng (30537) cần 1 Bí Ngân Chùy; mỗi lần ra 1 viên cấp 1, 2, 3, 4 theo tỉ lệ 50, 30, 15, 5%, không khóa. Dùng khoáng ở Túi đồ (`KimXa.ORES`, `Game.KxOpenOre`, RNG Kim Xà riêng).
- **Băng Tinh Thạch** (30554) **[S]**: ở Ngũ Hành Tôn Giả ghép 4 viên cấp dưới thành 1 viên cấp trên: Tẩy Tâm Thạch cấp 2, 3, 4 tốn 1, 1, 3 Băng Tinh Thạch, Luyện Lô Thiết cấp 2, 3, 4 tốn 2, 2, 3; chắc chắn, không tốn tiền, món ra khóa, chỉ tới cấp 4 (`KimXa.COMBINE`). Server mở menu khi dùng Băng Tinh Thạch; game làm ở Ngũ Hành Tôn Giả **[Đ]**.
- **Nguồn**: khoáng, Băng Tinh Thạch có sẵn trong bảng thưởng Vạn Kiếm Trũng, Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung và lá miễn phí Thương Hải Di Châu, nay trao món thật; Túi Quà Võ Lâm ra Tẩy Tâm Thạch, Luyện Lô Thiết cấp 1, 2, 3 theo `nRate` server 2; 0,5; 0,1. Bí Ngân Toản, Bí Ngân Chùy đổi 4 Huân chương anh hùng mỗi món như cửa hàng 3029 (game đổi ở Ngũ Hành Tôn Giả **[Đ]**), hay mua ở Ngự Các 120, 180 xu; Ngự Các còn bán Luyện Lô Thiết cấp 3 1.800 xu (tin VNG 6376, 15/06/2013) và Băng Tinh Thạch 90 xu (chú thích đầu `bingjingshi.lua`). Luyện Lô Thiết cấp 5, 6, 7 không có nguồn trên server ngoài Long Hổ Đường (cần Bích Túy, không có nguồn) và sự kiện, nên món 5 sao trở lên chưa tinh luyện được **[S]**.
- **Món hàng** (`MonPhoBan.LOOKS`, tên và lời dẫn của `other.txt`): Luyện Lô Thiết cấp 1 tới 7 ở ô atlas 143 tới 149, Tẩy Tâm Thạch cấp 1 tới 6 ở ô 151 tới 156, hai khoáng, Bí Ngân Toản, Bí Ngân Chùy, Băng Tinh Thạch ở ô 157 tới 161; ô 150 là Túi Quà Võ Lâm.
- Kiểm tra: `KimXaTests.TinhLuyenMoKhoangBangTinh`.

## 11. Vòng 4: cường hóa (26/12/2026)

Nguồn: `settings/item/enhance/cape_enhance.txt`, `badge_enhance.txt`, `foot_enhance.txt` (ba bảng giống nhau), hàm cường hóa của engine `so2gamesvrd` (0x850112, nhánh thất bại 0x8510d9, phí 0x851cca), `script/中原二区/襄阳/npc/武器强化.lua`. Bản tra cứu đủ địa chỉ và dòng ở `research/kim-xa/vong-4.md` của `~/personal/jx2-combat-formula`.

- **Nơi làm:** Thợ rèn Lưu ở Tương Dương (`jx350_18`, menu cường hóa của `武器强化.lua` đang bật) **[S]**. Tách khỏi cường hóa đồ thường của game ở thợ rèn (đồng, tinh thiết, trần +20), lệnh đó vẫn từ chối Kim Xà (KX-11).
- **Bảng** (`KimXa.ENH`) **[S]**: lên +1 tới +15 cộng phòng ngoại, nội 2, 3, 3, 6, 8, 12, 16, 5, 5, 5, 4, 4, 4, 3, 3 (cộng dồn 83, trùng 15 cấp đầu của `Items.ENH_ARMOR`, nên phòng thủ đi qua `Items.Jx2Of` như đồ thường); tỉ lệ thành công 100, 70, 60, 50, 40, 30, 30, 30, 70, 20, 20, 20, 10, 5, 1%; mỗi lần một viên: +1 tới +4 Mảnh Thiên thạch, +5 tới +7 Thiên thạch, +8 tới +15 Thiên Thạch Tinh Thạch. Tối đa +15. Mỗi cấp chỉ cộng phòng thủ, không đổi dòng hiện, dòng ẩn; kinh nghiệm khi làm thức ăn đã tăng theo cường hóa từ vòng 2.
- **Phí:** NeedFee (80 ở +1 tới +7, 100 ở +8 tới +15) × (cấp hiện tại + 1) × L đồng JX2 **[S]**. L lấy từ cột "Đánh giá đẳng cấp" của Kim Xà, ghi "1;8" tới "1;12", đọc như số nguyên ra 1 **[Đ]** (`KimXa.ENH_L`).
- **Thất bại** **[S]**: vật liệu, phí mất; món về +0 ở mọi cấp. Món đã định hồn bằng Định Hồn Thiên Thạch Thần Thạch (2/1/1067) mà đang từ +7 trở lên thì về +7; đã định hồn bằng Đại Định Hồn (2/1/1113) mà đang từ +10 trở lên thì về +10. Không bao giờ mất món. Lên từ +10 trở lên thì báo toàn server.
- **Định hồn** **[S]**: ở Thợ rèn Lưu, mỗi loại một viên, gắn cờ lên món (`Item.Dh`, không tăng `SAVE_V`); engine không xét cấp cường hóa hiện tại và cờ ở lại sau mọi lần cường hóa. Thẻ đồ ghi dòng "Định hồn".
- **Chưa làm:** cường hóa an toàn (Cường hóa quyển 12 tới 15 giữ nguyên cấp khi thất bại ở +12 tới +15) vì server không còn nguồn quyển nào đang chạy; Thiên Thạch linh thạch đưa thẳng Kim Xà lên +7 (engine cho, game hiện chỉ cho vũ khí như lời dẫn món).
- **Nguồn vật liệu:** Mảnh Thiên thạch từ Hộp Mảnh Thiên Thạch (Nhỏ) 10 mảnh (lá thưởng Lương Sơn, nay trao món thật) và Bao mảnh Thiên Thạch 100 mảnh (Ngự Các 1.000 xu, `ib.txt` dòng 51); Thiên thạch từ Bao Thiên Thạch và bảng thưởng phó bản; Thiên Thạch Tinh Thạch, Định Hồn Thiên Thạch Thần Thạch đã có ở Ngự Các; Đại Định Hồn ở Ngự Các 5.000 xu (`ib.txt` dòng 55), lá thưởng Lương Sơn và Túi Quà Võ Lâm.
- **Món hàng mới** (`MonPhoBan.LOOKS`, tên và lời dẫn của `other.txt`): Mảnh Thiên thạch, Hộp Mảnh Thiên Thạch (Nhỏ), Bao mảnh Thiên Thạch, Đại Định Hồn ở ô atlas 162 tới 165.
- **Kỳ vọng:** theo luật này, từ +0 lên +7 tốn trung bình khoảng 455 lần thử; có cả hai cờ định hồn mà không có quyển an toàn thì lên +15 cần cỡ 622 nghìn Thiên Thạch Tinh Thạch, nên +15 gần như không đạt được, đúng như server khi không có quyển.
- Kiểm tra: `KimXaTests.CuongHoa`.

## 12. Dòng kích hoạt (vòng V4 cơ chế lệch, 29/12/2026)

Thiết kế và nguồn ở `docs/thiet-ke/co-che-lech-29-12.md` mục 2; vòng này dùng chung cho Kim Xà, trang sức Hào Hiệp và 81 món dưỡng thành khác (`duong-thanh.md`).

- **Dữ liệu.** `gen_kimxa.py` ghi thêm vào `KxLine` của dòng có điều kiện phát sinh khác 0, có hiệu ứng thứ hai hay là dòng sự kiện: `Trig` (cột "Thuộc tính phát sinh khi" của `item_attribute`), `Prob` (phần nghìn), `Time` (khung, cấp 1), hiệu ứng 2, 3 (`M2`, `A2`, `B2`, `M3`…), mã sự kiện `Ev` (16 bit thấp của trị gói `state_npc_event_2_magic` chia 10) và lời gốc `Desc`. Dòng khác của `KimXaData.cs` giữ nguyên từng byte. Bộ sinh in bảng các dòng có cột thêm theo loại (8 dòng hồi khi hạ địch, 3 dòng khi bị đánh, 56 dòng khi đánh trúng, 17 dòng sự kiện, 27 dòng nhiều hiệu ứng).
- **Khóa theo điều kiện phát sinh** (`KimXa.KeyOf(KxLine, i)`): khi mặc như cũ; hạ địch chỉ hồi sinh lực, nội lực; đánh trúng lên địch là `"proc_" + Jx2Attrs.ProcKind(magic)` (cùng kiểu, cùng lớp phòng với dòng đồ cùng magic), thời gian 0 thì không có tác dụng như server (13252, 13254 vẫn không rút); bị đánh lên bản thân là `procs_dodge` (né tránh điểm, `Buff.DodgePt`), `procs_speed` (tốc chạy, `Buff.Speed`); dòng sự kiện là `proc_ev<mã>` khi mã có cơ chế.
- **Trị** (chia 10 như mọi dòng Kim Xà): giảm phòng % trị / 10 / 100 (phần, `Buff.PdefP`, `MdefP`); giảm điểm phòng trị / 10 (`Buff.Pdef`, `Mdef`); độc sát trị / 10 điểm mỗi giây (Buff mẫu như châu); cổ độc trị / 10 mỗi 3 giây, nên `Dps` chia 3 và không gây tử vong như độc cổ của chiêu **[Đ: cùng magic cùng đường]**; xác suất `Prob / 1000`, thời gian `Time / 18` giây.
- **Dòng sự kiện** (`KimXa.EVENTS`, theo `settings/skill/special_state_config.txt`): 55, 66, 67, 68 hút sinh lực (trị theo dòng, giãn cách 2 giây ở 55, 1 giây ở 66–68; đối phương mất bấy nhiêu sinh lực như phản đòn, người mang nhận bấy nhiêu); 57 hút nội lực (giãn cách 2 giây; người mang nhận đủ dù quái không có nội lực **[Đ]**); 58 làm chậm 30%, 59 chậm đòn 30%, 60 định thân, 61–64 choáng (tê liệt, ngủ, loạn tính là choáng), đều 3 giây, xác suất là trị `state_none` / 10 phần trăm theo chữ "/2% tỉ lệ" **[Đ]**. Chưa có cơ chế nên vẫn không rút: 56 hút thể lực, 65 miễn tiêu hao theo số lần, 77 (không có trong bảng server, dòng 14096, 14097 của trang sức Hào Hiệp) **[Đ]**. Giãn cách là trường mới `ProcLine.Cd`, đếm theo người mang và dòng ở `Game.ProcReady`.
- **Kích hoạt** (`KimXa.Procs`): dòng hiện và dòng ẩn đã mở, mỗi hiệu ứng một `ProcLine` Id `kx:<mã dòng>:<số thứ tự>`, không cộng dồn nhiều món **[Đ]**. `Game.CharProcs` gọi nó cho món dưỡng thành thay `Jx2Attrs.AddProcs`, nên dòng có hàng trong `attrs.tsv` (251, 444, 13320…) không tính hai lần; người chơi, người chơi ảo, đồng đội, bot chiến trường, đấu thủ lôi đài dùng chung.
- **Chỉ số khi mặc** (`Chars.CalcStats` → `AddDt`): dòng kích hoạt, dòng sự kiện không cộng, nên món cũ đã rút 13473 (lưu khóa `dodgeR`) thôi được +1.000 né vĩnh viễn mà kích 20% khi bị đánh, 5 giây như server, không cần sửa save. Dòng khi mặc hai, ba hiệu ứng (495, 14581 "Nội ngoại phòng", 389, 13735 "Công kích +x%", 15029…) cộng đủ mọi hiệu ứng; hai hiệu ứng ra cùng khóa ("Nội ngoại công +x": điểm công ngoại và nội cùng vào Sát thương) chỉ tính một lần **[Đ]**.
- **Thẻ đồ** (`KimXa.LineText`, `GearUi`, nhật ký mở dòng ẩn, bảng tinh luyện): dòng có lời gốc in chữ server với số chia 10; dòng kích hoạt thêm "(xác suất x%, y giây)" như dòng đồ; dòng hút thêm giãn cách; dòng chưa có cơ chế ghi "(chưa có tác dụng)".
- **Save:** không đổi `SAVE_V`, món cũ không rút lại; món mới, tinh luyện, rút bù và đồ của người chơi ảo rút theo bảng mới (có thêm dòng kích hoạt), RNG riêng nên chuỗi chiến đấu không lệch.
- Kiểm tra: `KimXaKichHoatTests`.
