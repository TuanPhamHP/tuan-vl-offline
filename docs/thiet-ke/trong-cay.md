# Trồng cây

Chủ dự án chốt ngày 20/12/2026. Tên, lời dẫn, tranh hạt và tranh cây ở [giao-dien/diem-va-tui.md](giao-dien/diem-va-tui.md) mục 6. Đã code: số liệu ở `Core/Data/Plants.cs`, lệnh ở `Sim/Game.Plant.cs`, hình ở `Runtime/World/PlantView.cs`. Đọc cùng [diem-va-tui.md](diem-va-tui.md) (ba loại điểm, túi).

## 1. Ba loại cây

| | Bồ Đề Bình Dân | Hồ Lô Hên Xui | Bồ Đề Rụng Vàng |
| --- | --- | --- | --- |
| Điều kiện | Cấp 10 | Cấp 10 | Cấp 30, đã vào phái |
| Giá một hạt (linh thạch thường, Thiên Khố) | 3 | 4 | 8 |
| Giá ở Linh Phường (linh thạch khóa, nhân 10) | 30 | 40 | 80 |
| Số cây mỗi ngày | 16 | 16 | 16 |
| Thời gian lớn | 1,5 phút | 2,5 phút | 4 phút |

Mỗi loại chỉ trồng một cây một lúc, tức cùng lúc nhiều nhất ba cây. Số cây mỗi ngày tính lúc gieo, theo ngày GMT+7.

## 2. Cách chơi

- Bấm Trồng trên thẻ hạt trong Túi đồ khi đang đứng trong thành: cây mọc ở chỗ đang đứng. Không trồng sát NPC hay sát cây khác.
- Cây lớn theo đồng hồ giờ thật, tắt game vẫn lớn. Bốn giai đoạn: mới gieo, cây non (từ 35% thời gian), có trái (đã chín), đã thu.
- Trên ngọn hiện tên cây, tên chủ và đồng hồ; chín thì ghi "Đã chín".
- Lại gần cây đã chín thì nút nói chuyện nhanh thành nút Thu hoạch. Cây đã thu đứng thêm 12 giây rồi biến mất.
- Auto thường không trồng và không thu. Từ 01/01/2027 (chủ dự án giao) có chế độ tự trồng riêng: nút Auto ở dòng Trồng cây của bảng Thế Giới, mục Hằng ngày (`Bot/Bot.TrongCay.cs`). Bấm khi đang đứng trong thành thì auto gieo mỗi loại gieo được một cây ở ô trống quanh chỗ bấm, nhặt trái rơi, đuổi kẻ hôi đang ôm trái, cây chín thì tới thu rồi gieo tiếp; cây trồng từ trước ở thành khác thì chín rồi mới thần hành tới thu. Hết hạt hay đủ số cây trong ngày mà không còn cây đang lớn thì tự dừng; người chơi tự di chuyển thì dừng; không chạy cùng tự làm truy nã quái, việc sư môn.

## 3. Thưởng

**Cố định, mỗi cây khi thu:**

| | Bồ Đề Bình Dân | Hồ Lô Hên Xui | Bồ Đề Rụng Vàng |
| --- | --- | --- | --- |
| Kinh nghiệm (phần của một cấp) | 0,4% | 0,6% | 1% |
| Danh vọng | 2 | 2 | 3 |
| Điểm sư môn (đã vào phái) | 3 | 3 | 5 |
| Công trạng (đã chọn phe) | 0 | 0 | 2 |

**Ngẫu nhiên, mỗi cây gieo một dòng** (linh thạch khóa đã nhân ba theo ý chủ dự án):

| Cây | Bảng gieo |
| --- | --- |
| Bồ Đề Bình Dân | 60% tiền theo cấp; 30% tinh thiết theo cấp; 9% 6 linh thạch khóa; 1% túi Yếu Quyết Thường |
| Hồ Lô Hên Xui | Gieo lúc trồng, quả mang màu của dòng trúng: trắng xám 50% tiền và tinh thiết; lục 28% 9 linh thạch khóa; lam 15% túi Yếu Quyết Tốt; tím 6% túi Yếu Quyết Hiếm; vàng 1% túi Yếu Quyết Cực phẩm |
| Bồ Đề Rụng Vàng | 5 trái rơi quanh gốc, mỗi trái nửa là tiền nửa là 3 linh thạch khóa; gieo thêm 85% 15 linh thạch khóa, 12% túi Mật Tịch Thường, 3% túi Mật Tịch Tốt |

**Theo mốc trong ngày, riêng từng loại cây** (theo số cây đã thu):

| Mốc | Bồ Đề Bình Dân | Hồ Lô Hên Xui | Bồ Đề Rụng Vàng |
| --- | --- | --- | --- |
| 4 cây | 5 linh thạch khóa | 5 linh thạch khóa | 10 linh thạch khóa |
| 8 cây | Túi Yếu Quyết Thường | Túi Yếu Quyết Tốt | Túi Mật Tịch Thường |
| 12 cây | 10 linh thạch khóa | 10 linh thạch khóa | 20 linh thạch khóa, 10 công trạng |
| 16 cây | Túi Yếu Quyết Tốt | Túi Yếu Quyết Hiếm | Túi Mật Tịch Tốt, 20 điểm sư môn |

Thu đủ 48 cây trong ngày: một túi Yếu Quyết Cực phẩm và 10 danh vọng. Tích lũy trọn đời theo tổng số cây đã thu: 100 cây được túi Mật Tịch Hiếm, 500 cây được túi Yếu Quyết Thần binh, 2.000 cây được túi Mật Tịch Thần binh.

Túi hiện đều là túi của Võ Đang Đạo Gia, vì mới có phái này.

## 4. Hệ quả

- Trồng đủ 48 cây mỗi ngày được 122 danh vọng, nhiều hơn ngân sách 30 điểm của mục 2.4 trong `diem-va-tui.md`; chủ dự án chấp nhận. Chặng 3.600 tới 10.000 danh vọng khi đó mất khoảng 5 tuần.
- Kinh nghiệm mỗi cây (chủ dự án 26/12/2026): Bồ Đề Bình Dân 1.000 × cấp, Hồ Lô Hên Xui 2.000 × cấp, Bồ Đề Rụng Vàng 5.000 × cấp; đủ 48 cây mỗi ngày được 128.000 × cấp (trước đây khoảng 32% kinh nghiệm của một cấp). Sim không trồng cây nên mốc sim không đổi.
- Kinh nghiệm theo phần trăm cấp (chủ dự án chốt 31/12/2026, `PlantDef.XpPctMin`, `XpPctMax`): mỗi cây thu được thêm một phần kinh nghiệm của cấp đang đứng, cộng ngoài phần × cấp ở trên. Bồ Đề Bình Dân 1%, Hồ Lô Hên Xui 1 tới 3%, Bồ Đề Rụng Vàng 3 tới 5%. Số phần trăm là số nguyên, gieo lúc thu bằng `plantRng`, các mức có xác suất bằng nhau; cấp tối đa thì không có. Nhật ký thu hoạch ghi mức đã trúng, thẻ hạt ghi khoảng phần trăm.
- Tốn 240 linh thạch thường mỗi ngày nếu mua hết hạt ở Thiên Khố.

## 5. Kẻ hôi trái

Chủ dự án duyệt ngày 20/12/2026. Đã code: hằng số `ROB_*` ở `Core/Data/Plants.cs`, luật ở `TickPlants`, `TickRobbers` trong `Sim/Game.Plant.cs`, hình ở `Crowd3D.Runner`.

- Chỉ Bồ Đề Rụng Vàng bị hôi trái. Cây chín lúc người chơi đang ở map đó thì 5 trái rơi ngay quanh gốc, không chờ bấm Thu hoạch. Trái nằm đất 90 giây.
- Sau 8 giây có 2 đến 3 kẻ hôi trái hiện ra cách gốc khoảng 10 ô. Mỗi tên chạy tới một trái, cúi nhặt 1 giây rồi ôm chạy về chỗ nó đến.
- Người chơi giữ trái bằng cách nhặt trước, hoặc lại gần một tên trong 1,3 ô: nó đánh rơi trái tại chỗ rồi bỏ chạy tay không. Tên nào ôm trái về tới chỗ nó đến hoặc ra xa gốc 15 ô thì mất trái đó.
- Chỉ mất trái rơi. Thưởng cố định, dòng ngẫu nhiên và các mốc vẫn nhận đủ khi thu hoạch.
- Cây chín lúc tắt game hoặc lúc người chơi ở map khác thì không bị hôi trái; trái rơi lúc thu hoạch như cũ.
- Kẻ hôi trái không đánh, không bị đánh và không chắn đường. Chúng không được lưu: đổi map hoặc tắt game là mất.

Từ giang hồ vòng 8 (23/12/2026, `giang-ho.md` mục 10): khi có người chơi ảo đang online, kẻ hôi trái là bot giang hồ thật (tên, hình, câu thoại của bot), cùng luật trên; bot cũng trồng cây trong thành và người chơi hôi được trái cây của bot, tối đa 15 trái mỗi ngày.

**Chưa chốt (chờ agent thiết kế):** tên hiển thị, câu thoại và hình riêng của kẻ hôi trái vô danh (chỉ còn khi không có bot online). Hiện là thân NPC chung nhuộm xám nâu, không có tên trên đầu; ba dòng nhật ký ("Có kẻ tới hôi trái!…", "Kẻ hôi trái hoảng hốt đánh rơi trái.", "Một kẻ hôi trái đã ôm mất một trái.") là chữ tạm của agent code.

## 6. Để lại đợt sau

Bát Nhã Chứng Thư và đổi thưởng theo mốc điểm; cây thứ tư (Tứ Linh); cây chắn đường đi (hiện cây không chặn ô).

## Hạt từ bảng thưởng phó bản (26/12/2026)

Chủ dự án chỉ ra hệ cây Thái Hư Bát Nhã của JX2 chính là cây Bồ Đề của game. Ba hạt trong bảng thưởng Vạn Kiếm Trũng, Lương Sơn, Địa Huyền Cung (`docs/thiet-ke/mon-pho-ban.md`) vì vậy là hạt cây Bồ Đề, trồng theo luật ở trên: Cây Bát Nhã nhỏ (2/0/504) là Bồ Đề Bình Dân, Cây Bát Nhã Đa Mật (2/0/398, cần vào phái, rơi trái) là Bồ Đề Rụng Vàng, Cây Tứ Linh (2/1/30269, bốn loại quả) là Hồ Lô Hên Xui (`MonPhoBan.SEED_OF`). Script trồng của server đã tắt và có luật riêng (Lộ Thủy, tưới theo giai đoạn, map trồng), game không dùng. Hạt riêng đã phát ở bản f687d8d được gộp vào hạt Bồ Đề tương ứng khi nạp nhân vật.

Vòng Thái Hư Bát Quái (Bát Quái vòng 4, 27/12/2026, `docs/thiet-ke/bat-quai.md` mục 4): cây Bồ Đề giữ bảng Vòng của cây Thái Hư Bát Nhã server. Thu Bồ Đề Rụng Vàng (`tree_npc.lua` dòng 201 tới 214) gieo độc lập 5% một Vòng Thái Hư Bát Quái - Ly và 0,5% một Vòng - Chấn; thu Bồ Đề Bình Dân (`small_tree_npc.lua` dòng 129 tới 144) 70% vào nhánh A rồi 1% một Vòng - Ly. Hồ Lô Hên Xui không có Vòng. Gieo bằng RNG riêng của Bát Quái nên bảng thưởng cây cũ không đổi; câu báo "Cây Thái Hư kết linh khí: nhận …" (tự viết, chờ agent thiết kế). Cây của người chơi ảo giang hồ không cho Vòng.
