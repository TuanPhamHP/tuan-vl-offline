# Đá quý

Hệ Đá quý (宝石) của JX2 theo server offline: bốn loại đá, mỗi loại chín cấp; trang bị có trong bảng đục lỗ được đục tối đa ba lỗ, mỗi lỗ khảm một viên, đá cho thuộc tính theo ô của món. Bản tra cứu đủ tệp, dòng và địa chỉ engine ở `research/da-quy/` của `~/personal/jx2-combat-formula` (`da-quy.md`, `da-quy-mon-co-lo.tsv`, `gem_attr_table.txt`).

Ký hiệu: **[S]** theo server (bảng, script hay mã máy engine), **[Đ]** suy đoán hay quy đổi của game.

## 1. Quyết định của chủ dự án (26/12/2026)

- Giá đục lỗ theo engine: mỗi lần đục tốn đủ bốn loại đá, mỗi loại đúng số viên và cấp của bảng giá (đọc từ mã máy hàm Do của KCommonEnhanceGem, chưa có tài liệu khác xác nhận).
- Bật tháo đá: tốn Vật phẩm Xu bằng cấp đá, trả đá về (server đã khóa mục này ở NPC).
- Bật Rương May Mắn Đá Quý như server.
- Nâng đồ đã khảm lên món mới thì chép lỗ và đá sang món mới (server chỉ chép khi nâng thất bại).

## 2. Đá và thuộc tính [S]

- Bốn loại: Huyết Trích Thạch, Nguyệt Bạch Thạch, Hổ Phách Thạch, Hắc Diệu Thạch; mã 2,22,loại × 100 + cấp, cấp 1 tới 9 (`settings/item/gem.txt`). Tên chuẩn hóa thành "<Loại> Cấp n"; server không có lời dẫn cho đá. Đá không giao dịch được.
- Thuộc tính theo bốn ô (`settings/item/gem/item_gem.txt`): Mũ; Áo quần; Trang sức; Vũ khí. Loại nào cũng khảm được vào ô nào. Trị bằng a + (cấp dòng − 1) × b của `item_attribute.txt`, chia 10.

| Loại | Mũ | Áo, quần | Trang sức | Vũ khí |
|---|---|---|---|---|
| Huyết Trích | tốc xuất chiêu % | Sức mạnh | phòng bạo kích | điểm công ngoại (tính vào Sát thương như Kim Xà) |
| Nguyệt Bạch | giảm thọ thương % | Nội công | giảm sát thương bạo kích | điểm công nội (tính vào Sát thương) |
| Hổ Phách | sinh lực (2.000 tới 22.000) | Thân pháp | bạo kích cộng thêm | sát thương điểm |
| Hắc Diệu | chính xác | Linh hoạt | điểm bạo kích | độc sát khi đánh trúng |

- Quy đổi khóa chỉ số theo cách của châu Thương Hải (điểm bạo kích, phòng bạo kích, bạo kích cộng thêm, giảm sát thương bạo kích theo engine; còn lại theo `Jx2Attrs.MagicKey`). Độc sát của Hắc Diệu ở vũ khí là dòng kích hoạt khi đánh trúng (xác suất 100%, 18 khung tức 1 giây): từ vòng V4 cơ chế lệch (29/12/2026, `co-che-lech-29-12.md`) có tác dụng qua `Gem.Procs`, điểm mỗi giây là trị bảng chia 10 như độc sát của Kim Xà, Thương Hải Châu (cấp 1 là 40), nhiều viên trên cùng vũ khí cộng dồn thành một hiệu ứng **[Đ]**, như nhau cho mọi phe mặc đồ (`Game.CharProcs`). Thẻ in "Kèm theo độc sát: x (đánh trúng, 1 giây)".
- Dữ liệu sinh bởi `Tools/Jx2Gen/gen_gem.py` vào `Assets/Game/Core/Data/GemData.cs`; tranh client JX2 ở ô atlas 240 tới 275, túi 276 tới 281.

## 3. Luật

- **Nơi làm:** NPC Hoàn Nhan Hy Y ở Tương Dương, map 350 (1381, 3017), mẫu `Gem_Npc` (`imp_npc_gem.lua`), dùng model `passby_489` đã nhập **[S]**.
- **Món có lỗ** **[S]**: chỉ các mẫu có trong `settings/item/gem/common_enhance_gem.txt` (845 mẫu D_P; trong game có Chiến Cuồng, Hỏa Phụng, Thanh Long, Thương Ưng, Hào Hiệp, Linh Đồ, vũ khí trấn phái cấp 96…). Ô có lỗ: mũ, áo, quần, trang sức, vũ khí.
- **Đục lỗ** **[S]**: lần lượt lỗ 1, 2, 3; luôn thành công, không tốn tiền; mỗi lần tốn đủ bốn loại đá theo giá của mẫu: mức A 1 viên cấp 1 / 2 viên cấp 2 / 3 viên cấp 3 mỗi loại cho lỗ 1 / 2 / 3; mức B 1 × cấp 2 / 2 × cấp 3 / 3 × cấp 4; mức C 2 × cấp 2 / 3 × cấp 3 / 4 × cấp 4.
- **Khảm** **[S]**: mỗi lỗ một viên; lỗ đã có đá thì viên cũ bị thay và mất; khảm xong món khóa (lời của client).
- **Tháo** (chủ dự án bật): tốn Vật phẩm Xu bằng cấp đá (`consume_cnt_remove`), đá trả về bản khóa **[Đ]**, lỗ còn trống.
- **Ghép** **[S]** (Cẩm Nang Đá Quý, `imp_item_gem_box.lua`): 4 viên cấp n − 1 ra 1 viên cấp n, chắc chắn, phí mỗi viên ra 1, 4, 20, 100, 1.000 vàng cho cấp 2 tới 6; chỉ tới cấp 6. Game ghép thẳng từ hành trang ở Hoàn Nhan Hy Y, không làm kho Cẩm Nang riêng vì hành trang của game đã xếp chồng món hàng **[Đ]**; viên ra không khóa như khi rút khỏi Cẩm Nang.
- **Túi đá quý** **[S]**: cấp 1 tới 4, cấp 5 và Bao cấp 6 (2,1,30998–31001, 31024, 31123); mở ra một viên đúng cấp, loại ngẫu nhiên đều bốn loại, khóa. Túi cấp 7 tới 9 của server lỗi script nên không làm.
- **Rương May Mắn Đá Quý** **[S]** (`lucky_box.txt`, `lb_define.lua`, `lb_head.lua`; vòng 2): ở Hoàn Nhan Hy Y, từ cấp 90; mỗi ngày 8 lượt thường, mỗi lượt 2 Huân chương anh hùng, và 40 lượt loại hai, mỗi lượt 4 Huân chương (có nút quay 10); mỗi lượt ra một viên không khóa: lượt thường 80% cấp 1, 15% cấp 2, 4% cấp 3, 0,96% cấp 4, 0,032% cấp 5, 0,008% cấp 6; lượt loại hai 80%, 15%, 4%, 0,92%, 0,04%, 0,04%; bốn loại như nhau; cấp 4 trở lên báo toàn server.
- **Nâng đồ đã khảm** (vòng 2): nâng sư môn bộ 4 ở Học trò Thợ rèn Lưu và nâng đồ chiến trường, Hỏa Phụng ở thợ rèn chép lỗ và đá sang món mới nếu món mới có lỗ; món mới không có lỗ thì đá trả về hành trang bản khóa **[Đ]**, không mất.
- **Lưu:** `Item.Gem` (tối đa ba trị: 0 chưa đục, 1 trống, loại × 100 + cấp là đá), không tăng `SAVE_V` theo tiền lệ của Kim Xà. Gieo loại đá của túi bằng RNG riêng.

## 4. Nguồn

- Bảng thưởng phó bản nay trao món thật: Thái Nhất Tháp (đá cấp 1 tới 5), Lương Sơn (túi cấp 1 tới 4), Kiếm Đãng Yến Vân Anh Hùng (túi cấp 4), Thương Hải Di Châu (túi cấp 3), Túi Quà Võ Lâm (túi cấp 1, 2, 3 theo `nRate` server 2; 0,5; 0,1).
- Rương May Mắn Đá Quý (mục 3).
- Tiệm Phúc Lợi Bang (bang hội, game đã thay bằng phe), tiệm Kim Hổ phù (sự kiện 2016 đã hết), Bách Bảo Rương KSG: không làm **[Đ]**.

## 5. Code

- `Assets/Game/Core/Data/Gem.cs` (kiểu dữ liệu, giá đục lỗ, quy đổi, món hàng), `GemData.cs` (sinh); `Assets/Game/Core/Sim/Game.Gem.cs` (đục, khảm, tháo, ghép, mở túi); `Chars.CalcStats` cộng dòng đá theo ô.
- `Assets/Game/Runtime/UI/HudGem.cs`: hội thoại Hoàn Nhan Hy Y theo [giao-dien/da-quy.md](giao-dien/da-quy.md) mục 2 (chủ dự án duyệt 26/12/2026): ba ô Khảm đá, Ghép đá, Rương May Mắn có số đỏ; khảm chọn được món, lỗ, viên bất kỳ, Thay bấm hai lần; câu kết quả lấy từ `Game.GemLastText`, hiện 4 giây. Chữ ở `Core/Data/GemTalk.cs` (lời dẫn bốn loại đá, lời NPC, nhãn), màu loại đá ở `Theme.GEM`. `GearUi.GemBlock`: khối "Đá quý" trên thẻ đồ (mục 3).
- Kiểm tra: `GemTests`, `KimXaKichHoatTests.DaQuyDocSat` (độc sát Hắc Diệu).

## 6. Chưa chốt

- Mẫu Thanh Long Nguyên Soái y, Trang (`100;101_30609`) có giá lỗ 1 là `0:0` ngay trong bảng của server (các mẫu cùng bộ như `103_30609` là `2:2`), nên món này không đục được lỗ nào; game giữ đúng số server, thẻ lỗ ghi "Không đục được". Sửa thành `2:2` như cả bộ hay giữ thì chủ dự án quyết.
