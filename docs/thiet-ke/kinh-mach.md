# Kinh mạch

Theo hệ Kinh mạch (经脉) của server JX2 offline. Bản tra cứu đầy đủ, có nguồn từng số: `~/personal/jx2-combat-formula/research/kinh-mach/kinh-mach.md` cùng các bảng `huyet-vi.tsv`, `thuoc-tinh-huyet.tsv`, `ket-noi.tsv`, `canh-gioi.tsv`, `nguon-chan-khi.tsv`, `mon-kinh-mach.tsv` và tranh bảng gốc `bang-kinh-mach-goc.png`.

## 1. Quyết định của chủ dự án (26/12/2026)

- Duyệt vòng 1: ba cảnh giới đầu ở Nhạc Bất Quần (Hoa Sơn), 66 huyệt tầng 1 tới 3 luôn thành công, chân khí từ việc ngày Lương Sơn, Địa Huyền Cung, Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn, thuộc tính huyệt, bảng danh sách tạm, lưu ở `c.Mats` nên không đổi save.
- Trần mỗi tiềm năng mở theo cảnh giới như server: 999, rồi 1200, 1400, 1600, 1800, 2000, 2200.
- Mở Võ Thánh và huyệt tầng 6, dù script server không cho lên (điều kiện lên Võ Thánh sẽ đề xuất ở vòng sau).
- Đả thông tầng 4 tới 6 giữ đúng engine: thất bại mất cả vật liệu lẫn chân khí.
- Vòng 2: Võ Tôn và Võ Hoàng theo bảng tiêu hao gốc (server đã khóa menu này); Võ Thánh gấp đôi Võ Hoàng; "6 chuyển" của server là trùng sinh đủ 6 lần (trùng sinh của game không giới hạn); Tụ Linh Hoàn bán ở Ngự Các 30 xu; cho ghép 3 Đồng Nhân thành 1 Ngân Nhân.

## 2. Luật

- **Cảnh giới**: Võ Hiền, Võ Tướng, Võ Vương, Võ Tôn, Võ Hoàng, Võ Thánh. Cảnh giới L mở tầng huyệt L, nâng trần chân khí lên 150.000 × L và trần mỗi tiềm năng như mục 1.
- **Lên cảnh giới** ở Nhạc Bất Quần:
  - Võ Hiền: cấp 80, 1.000.000 kinh nghiệm JX2, 1 Bạch Câu Hoàn.
  - Võ Tướng: cấp 90, 1.000.000.000 kinh nghiệm JX2, 5 Đại Nhân Sâm, 5 Bạch Câu Tiên Đơn.
  - Võ Vương: cấp 90, 1.500.000.000 kinh nghiệm JX2, 10 Kinh Mạch Đồng Nhân, 10 Bạch Câu Hoàn, 10 Mảnh Mật Tịch.
  - Võ Tôn: trùng sinh 6 lần, cấp 90, 1.500.000.000 kinh nghiệm JX2, 20 Kinh Mạch Đồng Nhân, 10 Bồi Nguyên Đơn, 10 Tụ Linh Hoàn.
  - Võ Hoàng: trùng sinh 6 lần, cấp 90, 20 Thiên Cang Lệnh, 20 Thiên Môn Kim Lệnh; báo toàn server.
  - Võ Thánh: trùng sinh 6 lần, cấp 90, 40 Thiên Cang Lệnh, 40 Thiên Môn Kim Lệnh, bốn huyệt cuối mạch (Bách Li, Tinh Minh, Thiếu Xung, Khí Xung) đạt tầng 5; báo toàn server.
  - Ba cảnh giới đầu: đã trùng sinh thì luôn đủ cấp [Đ]. Kinh nghiệm JX2 quy sang thang game như Sự kiện tháng: chia 5 triệu, nhân `TuiQua.XP_PER_LVL` × cấp [Đ]. Thanh xung kích 60 giây của server bỏ [Đ].
- **Chân khí**: Khí Hải là phần chưa dùng, Đan Điền là phần đã đổ vào huyệt. Tổng hai thứ không vượt trần cảnh giới; nhận thêm khi đã đầy thì phần thừa mất. Chưa có cảnh giới thì không nhận được chân khí. Trần ngày từng loại nguồn của server là 65.535 nên không làm.
- **Đả thông huyệt tầng L**: có một huyệt nối vào đạt tầng L (huyệt gốc thì huyệt cuối của mạch đạt tầng L − 1), cảnh giới ≥ L, đủ chân khí trong Khí Hải và Đan Điền cộng chân khí cần không vượt trần. Huyền Khu, Chí Dương, Thân Trụ tương xung, chỉ mở được một. Bách Li tầng 1 của server còn đòi chiêu Lăng Ba Vi Bộ cấp 8; game chưa có chiêu này nên bỏ [Đ].
- **Tầng 4 tới 6**: tỉ lệ 20%, 20%, 10% (gieo random(10000) + 1 như engine, RNG riêng), mỗi lần thử 3 Kinh Mạch Đồng Nhân, 3 Ngân Nhân, 6 Ngân Nhân; thất bại mất chân khí và vật liệu, huyệt giữ tầng.
- **Ghép Ngân Nhân** ở Nhạc Bất Quần: 3 Đồng Nhân và 100 vàng thành 1 Ngân Nhân, chắc chắn (server cần thêm Ngân Đĩnh, game chưa có).
- **Tẩy mạch** bằng Dịch Cân Đan (Ngự Các 600 xu) ở bảng Kinh mạch: mọi huyệt của mạch về tầng 0, chân khí đã đổ vào mạch trả về Khí Hải không bị trần.
- **Tụ Linh Hoàn** (Ngự Các 30 xu): mỗi viên 480 phút Tụ Linh; khi ủy thác rời mạng có thật, mỗi phút được 1 chân khí.
- **Thuộc tính huyệt**: trị trong bảng bằng đúng số hiển thị, quy sang chỉ số game cùng cách của châu Thương Hải. Hiệu ứng "tấn công có tỷ lệ" (6 huyệt), bốn kỹ năng ở huyệt cuối mạch và vài loại game chưa có (độc sát, phục hồi độ bền, tiềm năng ảnh hưởng theo phần trăm) in trên bảng kèm "chưa có tác dụng".

## 3. Nguồn chân khí và món

| Nguồn | Chân khí |
|---|---|
| Việc ngày Lương Sơn, Địa Huyền Cung mức 1, 2, 3 | 100, 200, 300 |
| Bồi Nguyên Đơn (2,1,30351; Ngự Các 10 xu; rương, lá bài Địa Huyền Cung, Lương Sơn, Thái Nhất Tháp) | 6 |
| Tứ Linh Quy Nguyên Đơn (2,1,30352; Ngự Các 20 xu; rương, lá bài) | 12 |

Kinh Mạch Đồng Nhân (2,1,30730) là vật liệu lên Võ Vương, Võ Tôn và đả thông tầng 4; Ngân Nhân (2,1,30731) cho tầng 5, 6; cả hai có ở lá bài, rương Lương Sơn. Tụ Linh Hoàn (2,1,30458) và Dịch Cân Đan (2,1,30549) bán ở Ngự Các. Sáu món giữ tên server (chủ dự án chốt 27/12/2026), lời dẫn theo [giao-dien/kinh-mach.md](giao-dien/kinh-mach.md) mục 1.1, tranh của client.

## 4. Code

- `Assets/Game/Core/Data/KinhMach.cs` (cảnh giới, trần, điều kiện, món, quy thuộc tính), `KinhMachData.cs` (66 huyệt, sinh bằng `python3 -I Tools/Jx2Gen/gen_kinhmach.py` từ `huyet-vi.tsv`).
- `Assets/Game/Core/Sim/Game.KinhMach.cs`: `KmUp`, `KmNodeUp`, `KmGainQi` cùng bản `…Why`; `Chars.CalcStats` cộng thuộc tính huyệt và dùng `KinhMach.AttrCap`.
- Lưu ở `c.Mats`: `km_canh_gioi`, `km_khi_hai`, `km_h<huyệt>`; Đan Điền tính lại từ tầng huyệt.
- NPC `jx502_nbq` Nhạc Bất Quần ở Hoa Sơn (`gen_hoaphung.py`); hội thoại `HudKinhMach.cs` (khung đột phá, khung ghép, giao-dien/kinh-mach.md mục 3); bảng đồ thị `KinhMachPanel` (mục 2: bản đồ 66 huyệt trên nền sao client theo ô lưới client, đường nối `KinhMach.CONNS` vẽ bằng Painter2D, thẻ huyệt, mạch, cảnh giới).
- Chữ: `Core/Data/KinhMachTalk.cs` (lời Nhạc Bất Quần, câu thông, hụt, tẩy, lý do, báo toàn server); lời dẫn 66 huyệt `KmNode.Desc` và đường nối sinh bằng `gen_kinhmach.py` từ `Art/_Example/kinh-mach/mo-ta-huyet.tsv`, `duong-noi.json`. Lý do chưa đả thông ở `Game.KmNodeWhyOf` (loại và id huyệt), `KmNodeWhy` dựng câu từ đó.
- Tranh: `Resources/Ui/KinhMach/nen.png`, `huyet.png` (66 icon × khung xám, màu) xuất từ client bằng `Tools/Jx2Gen/gen_kinhmach_art.py`; `thien_1`, `thien_2`, `chan_khi` là tranh của agent thiết kế (chủ dự án chọn thay BodyImage và viên chân khí của client).
- Ba món ở ô 282 tới 284 của atlas `jx2goods` (`gen_goods.py`), lá bài phó bản qua `GDP` của `gen_dun_cards.py`.
- Kiểm tra: `KinhMachTests`.

## 5. Vòng sau và chưa chốt

- Vòng 2 đã làm: tầng 4 tới 6, Võ Tôn, Võ Hoàng, Võ Thánh, ghép Ngân Nhân, Dịch Cân Đan tẩy mạch, Tụ Linh Hoàn. Còn bốn kỹ năng huyệt cuối mạch (Cấp Tốc, Thiểm Hiển, Phá Phủ, Nội Hỏa).
- Giao diện theo thiết kế đã làm (97057e8, 9d31f39). Còn: chế độ xem một mạch cho màn nhỏ và cầm dọc (đang thu nhỏ cả bốn mạch), tên huyệt trên bản đồ, DevShot so mẫu bốn cỡ màn.
- Chờ chủ dự án chọn: Bắc Đẩu Tụ Khí Thuật với đồng đội AI; Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn.
- Lời Nhạc Bất Quần, tên và lời dẫn món theo thiết kế đã thay (tên món giữ chữ server).
