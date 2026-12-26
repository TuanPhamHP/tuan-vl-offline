# Kinh mạch

Theo hệ Kinh mạch (经脉) của server JX2 offline. Bản tra cứu đầy đủ, có nguồn từng số: `~/personal/jx2-combat-formula/research/kinh-mach/kinh-mach.md` cùng các bảng `huyet-vi.tsv`, `thuoc-tinh-huyet.tsv`, `ket-noi.tsv`, `canh-gioi.tsv`, `nguon-chan-khi.tsv`, `mon-kinh-mach.tsv` và tranh bảng gốc `bang-kinh-mach-goc.png`.

## 1. Quyết định của chủ dự án (26/12/2026)

- Duyệt vòng 1: ba cảnh giới đầu ở Nhạc Bất Quần (Hoa Sơn), 66 huyệt tầng 1 tới 3 luôn thành công, chân khí từ việc ngày Lương Sơn, Địa Huyền Cung, Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn, thuộc tính huyệt, bảng danh sách tạm, lưu ở `c.Mats` nên không đổi save.
- Trần mỗi tiềm năng mở theo cảnh giới như server: 999, rồi 1200, 1400, 1600, 1800, 2000, 2200.
- Mở Võ Thánh và huyệt tầng 6, dù script server không cho lên (điều kiện lên Võ Thánh sẽ đề xuất ở vòng sau).
- Đả thông tầng 4 tới 6 giữ đúng engine: thất bại mất cả vật liệu lẫn chân khí.

## 2. Luật

- **Cảnh giới**: Võ Hiền, Võ Tướng, Võ Vương, Võ Tôn, Võ Hoàng, Võ Thánh. Cảnh giới L mở tầng huyệt L, nâng trần chân khí lên 150.000 × L và trần mỗi tiềm năng như mục 1.
- **Lên cảnh giới** ở Nhạc Bất Quần:
  - Võ Hiền: cấp 80, 1.000.000 kinh nghiệm JX2, 1 Bạch Câu Hoàn.
  - Võ Tướng: cấp 90, 1.000.000.000 kinh nghiệm JX2, 5 Đại Nhân Sâm, 5 Bạch Câu Tiên Đơn.
  - Võ Vương: cấp 90, 1.500.000.000 kinh nghiệm JX2, 10 Kinh Mạch Đồng Nhân, 10 Bạch Câu Hoàn, 10 Mảnh Mật Tịch.
  - Đã trùng sinh thì luôn đủ cấp ("chuyển sinh" của server tính là trùng sinh của game) [Đ]. Kinh nghiệm JX2 quy sang thang game như Sự kiện tháng: chia 5 triệu, nhân `TuiQua.XP_PER_LVL` × cấp [Đ]. Thanh xung kích 60 giây của server bỏ [Đ].
- **Chân khí**: Khí Hải là phần chưa dùng, Đan Điền là phần đã đổ vào huyệt. Tổng hai thứ không vượt trần cảnh giới; nhận thêm khi đã đầy thì phần thừa mất. Chưa có cảnh giới thì không nhận được chân khí. Trần ngày từng loại nguồn của server là 65.535 nên không làm.
- **Đả thông huyệt tầng L**: có một huyệt nối vào đạt tầng L (huyệt gốc thì huyệt cuối của mạch đạt tầng L − 1), cảnh giới ≥ L, đủ chân khí trong Khí Hải và Đan Điền cộng chân khí cần không vượt trần. Huyền Khu, Chí Dương, Thân Trụ tương xung, chỉ mở được một. Bách Li tầng 1 của server còn đòi chiêu Lăng Ba Vi Bộ cấp 8; game chưa có chiêu này nên bỏ [Đ].
- **Thuộc tính huyệt**: trị trong bảng bằng đúng số hiển thị, quy sang chỉ số game cùng cách của châu Thương Hải. Hiệu ứng "tấn công có tỷ lệ" (6 huyệt), bốn kỹ năng ở huyệt cuối mạch và vài loại game chưa có (độc sát, phục hồi độ bền, tiềm năng ảnh hưởng theo phần trăm) in trên bảng kèm "chưa có tác dụng".

## 3. Nguồn chân khí và món

| Nguồn | Chân khí |
|---|---|
| Việc ngày Lương Sơn, Địa Huyền Cung mức 1, 2, 3 | 100, 200, 300 |
| Bồi Nguyên Đơn (2,1,30351; Ngự Các 10 xu; rương, lá bài Địa Huyền Cung, Lương Sơn, Thái Nhất Tháp) | 6 |
| Tứ Linh Quy Nguyên Đơn (2,1,30352; Ngự Các 20 xu; rương, lá bài) | 12 |

Kinh Mạch Đồng Nhân (2,1,30730) là vật liệu lên Võ Vương và đả thông tầng 4; nguồn hiện có là lá bài Lương Sơn. Tên và lời dẫn ba món giữ chữ server; agent thiết kế có thể viết lại theo `giao-dien/trang-bi.md` mục 5.

## 4. Code

- `Assets/Game/Core/Data/KinhMach.cs` (cảnh giới, trần, điều kiện, món, quy thuộc tính), `KinhMachData.cs` (66 huyệt, sinh bằng `python3 -I Tools/Jx2Gen/gen_kinhmach.py` từ `huyet-vi.tsv`).
- `Assets/Game/Core/Sim/Game.KinhMach.cs`: `KmUp`, `KmNodeUp`, `KmGainQi` cùng bản `…Why`; `Chars.CalcStats` cộng thuộc tính huyệt và dùng `KinhMach.AttrCap`.
- Lưu ở `c.Mats`: `km_canh_gioi`, `km_khi_hai`, `km_h<huyệt>`; Đan Điền tính lại từ tầng huyệt.
- NPC `jx502_nbq` Nhạc Bất Quần ở Hoa Sơn (`gen_hoaphung.py`), hội thoại trong `Hud.cs`, bảng `KinhMachPanel` (danh sách tạm).
- Ba món ở ô 282 tới 284 của atlas `jx2goods` (`gen_goods.py`), lá bài phó bản qua `GDP` của `gen_dun_cards.py`.
- Kiểm tra: `KinhMachTests`.

## 5. Vòng sau và chưa chốt

- Vòng 2: tầng 4 tới 6 (20%, 20%, 10%; 3 Đồng Nhân, 3 Ngân Nhân, 6 Ngân Nhân), Võ Tôn, Võ Hoàng, Võ Thánh, Dịch Cân Đan tẩy mạch, bốn kỹ năng huyệt cuối.
- Vòng 3: bảng đồ thị theo client (cần agent thiết kế), Tụ Linh Hoàn khi ủy thác, các nguồn phụ.
- Chờ chủ dự án chọn: đường lên Võ Tôn (bản VNG, bảng gốc hay nhiệm vụ), Võ Hoàng (nhiệm vụ gtask 343 hay bảng gốc), điều kiện Võ Thánh, Bắc Đẩu Tụ Khí Thuật với đồng đội AI.
- Lời NPC Nhạc Bất Quần đang là chữ chức năng; agent thiết kế viết lại.
