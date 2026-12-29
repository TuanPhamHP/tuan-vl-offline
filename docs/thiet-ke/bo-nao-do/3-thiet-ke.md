# Bộ não đồ, phần 3: thiết kế và lộ trình

Chủ dự án giao ngày 29/12/2026: bot định giá đồ chưa chuẩn và không biết chọn dòng đồ để mặc cho mạnh; việc này ảnh hưởng tới sạp, đấu giá, thu mua và đồ PK. Hai tài liệu nghiên cứu là đầu vào: `1-nen-tang-thuoc-tinh.md` (dòng thuộc tính, công thức, ngưỡng, đối chiếu với game) và `2-ma-tran-he-phai.md` (ma trận 22 nhánh, checklist định giá, Phụ lục A trọng số dòng, Phụ lục B đặc tính nhánh).

## 1. Hiện trạng trong code (29/12/2026)

| Chỗ | Cách làm hiện tại | Hỏng ở đâu |
|---|---|---|
| Giá Chợ của đồ ngẫu nhiên (`Game.MarketBase`) | Phẩm 3 trở xuống: giá thương nhân × 150 × 1,2, Cực phẩm × 1,8; Thần binh ngẫu nhiên: giá món bộ 5x cùng ô × 0,4 × hệ số cấp | Không xét dòng: món ba dòng đúng hệ và món ba dòng rác cùng giá |
| Bot mua ở sạp người chơi (`MyStallTick`), bot hỏi mua (`GhOfferTick`) | Bot hợp cấp, đủ tiền là mua, trả theo giá thị trường | Không xét món có hợp nhánh của bot không |
| Bot trả giá đấu giá (`AucTries`) | Giá tối đa theo ví và máu buôn bán | Không xét món có hợp nhánh không |
| Đồ của người chơi ảo (`PcChar`), đồng đội (`Game.Party`), ô trống của đấu thủ lôi đài (`Chars.BuildFighter`) | `Items.MakeItem` gieo dòng ngẫu nhiên | Dòng lệch hệ, nên bot hạng cao vẫn mặc đồ rác |
| Auto của sim so đồ (`Bot.cs`, `Chars.Power`) | Một công thức lực chiến chung cho mọi nhánh | Không tính tốc thi triển, xác suất xuất chiêu, kháng, kháng khống chế, dòng kích hoạt; không phân biệt PK với luyện quái. Auto trong game không đụng tới đồ (chủ dự án chốt 22/12/2026) |

Giá các bộ chủ dự án đã đặt (`GiaCho.GameVangOf`, `SetGameOf`, Tàng Kiếm theo VNG) và giá Ngự Các giữ nguyên.

## 2. Bộ não: chấm điểm dòng theo nhánh

Mô-đun mới `GearBrain` trong lõi (không đụng DOM, sim chạy được), dữ liệu ở `Core/Data/GearBrainData.cs`:

- **Trọng số** `W[nhánh][chế độ][khóa]` chép từ Phụ lục A của phần 2 bằng script, không chép tay. Chế độ là `pve` (luyện công, đánh trùm) hay `pvp` (PK, lôi đài, chiến trường). Tân Thủ có một hàng chung.
- **Điểm một dòng** = trọng số × (trị số ÷ trần của dòng đó ở ô và cấp đồ ấy). Trần lấy bằng `Jx2Attrs.RangeOf` (đúng khoảng mà món có thể gieo), có bộ nhớ đệm theo mã dòng và cấp trần. Phần âm của dòng đánh đổi ("Ngoại phòng −x%; Ngoại công +y%") trừ điểm.
- **Độ hợp** của món với một nhánh = điểm các dòng ÷ điểm của món lý tưởng cùng ô, cấp, số dòng (lấy các dòng có trọng số cao nhất trong bể dòng của ô, tránh trùng nhóm như luật gieo). Ra số từ 0 tới 1.
- **Ba hạng** theo checklist của phần 2 mục 3.1: Hàng đúng hệ, Hàng dùng tạm, Đồ lệch hệ; món có dòng chết (trọng số 0 tới 1) thì không lên được hạng đúng hệ. Ngưỡng đặt theo phân bố đồ rơi (mục tiêu: đúng hệ khoảng 5–10% số món ba dòng với nhánh hợp nhất, lệch hệ khoảng 40%). Gieo 1.600 món ba dòng cấp 20–80 (29/12/2026) thì độ hợp của nhánh hợp nhất có trung vị 0,27, phân vị 40 là 0,24; trong các món có nhánh không dòng chết, 6,9% đạt từ 0,45. Vì vậy ngưỡng là 0,24 (dùng tạm) và 0,45 (đúng hệ), thấp hơn mốc 5 và 10 trên 15 của checklist, vì món lý tưởng là trần lý thuyết mà đồ rơi hiếm khi chạm (cấp dòng cao rơi ít). Kết quả `GearBrainTests.PhanBoHangDoRoi`: lệch hệ 41,5%, đúng hệ 7,2%; đúng hệ hiếm dần theo cấp đồ (cấp 20 khoảng 12%, cấp 80 khoảng 2%) vì đồ cấp cao có nhiều cấp dòng hơn.
- **Nhánh hưởng lợi nhất** của món = nhánh mặc được (đúng loại vũ khí, đúng hệ phái của mẫu nếu có) cho độ hợp cao nhất ở chế độ tốt hơn trong hai chế độ (phần 2 mục 3.2).

Trọng số chấm theo luật game hiện tại, không theo luật JX2 ở chỗ game còn lệch (mục 5), vì bot phải mạnh theo đúng cách game tính.

## 3. Ai dùng bộ não

| Chỗ | Đổi |
|---|---|
| Giá Chợ của đồ ngẫu nhiên (phẩm 1–4 không theo bộ) | Giá hiện tại × hệ số theo độ hợp của nhánh hưởng lợi nhất (mức chênh chờ chủ dự án chọn). Áp cho sạp bot, sạp ủy thác, lô đấu giá, giá gợi ý khi người chơi bày sạp |
| Bot mua ở sạp người chơi, bot hỏi mua | Chỉ bot có nhánh thấy món hợp (từ dùng tạm) mới mua hay hỏi mua; trả theo độ hợp của chính nó |
| Bot trả giá đấu giá | Giá tối đa nhân hệ số theo độ hợp của nhánh bot; bot không dùng được thì chỉ trả kiểu đi buôn (dưới giá thị trường). Giữ nguyên số lần rút ngẫu nhiên để giờ trả giá của các bot khác không đổi |
| Đồ của người chơi ảo, đồng đội, ô trống của đấu thủ lôi đài | Mỗi ô gieo vài món ứng viên bằng RNG riêng tách từ hạt giống của bot, giữ món có điểm cao nhất theo nhánh và chế độ của bot (bot hay PK, đồ sát, lôi đài dùng `pvp`; bot luyện công dùng `pve`). Số ứng viên theo hạng như người chơi thật đi săn đồ: người mới ít, người chịu chơi nhiều |
| Auto của sim | Tùy chủ dự án (câu hỏi mục 6): so đồ bằng lực chiến hiện tại cộng điểm dòng theo nhánh cho các dòng lực chiến bỏ qua. Đổi này làm lệch mốc sim, phải chạy lại sim 64 giờ |
| Thẻ đồ của người chơi | Tùy chủ dự án: hiện hạng của món với nhánh người chơi và các nhánh hợp nhất |

## 4. Lộ trình

Mỗi vòng ra bản chạy được, có test, commit và push thẳng `main` (làm trong worktree riêng vì cây chung đang có tệp sửa dở của phiên khác).

1. **Vòng 1, lõi và giá (xong 29/12/2026):** `GearBrainData` (script chép Phụ lục A), `GearBrain` (điểm dòng, độ hợp, hạng, nhánh hưởng lợi nhất), giá Chợ theo độ hợp, test phân bố và test "không có lãi vô hạn khi bán thương nhân" vẫn qua.
2. **Vòng 2, bot mua bán:** sạp người chơi, hỏi mua, đấu giá theo độ hợp của bot.
3. **Vòng 3, đồ của bot:** chọn ứng viên theo nhánh cho người chơi ảo, đồng đội, đấu thủ lôi đài; đo lại bằng `ArenaRun`, `DoSatRun` (lần lượt, `nice -n 19`).
4. **Vòng 4 (nếu chủ dự án chọn):** auto của sim, thẻ đồ.

## 5. Chỗ game đang tính lệch luật JX2 (không sửa trong việc này)

Phần 1 mục 5 tìm ra các chỗ dưới. Đây là luật đánh, sửa sẽ đổi cân bằng và mốc sim, nên chỉ ghi lại để chủ dự án quyết thành một đợt riêng:

- Bỏ qua phòng ngự: engine gieo xác suất mỗi đòn; game nhân điểm phòng với (1 − pen), nên dòng này gần như vô dụng trước quái thủ 0 và trước thủ phần trăm.
- `state_max_damage`: JX2 là xác suất đòn lấy lực đánh tối đa; game tính như bạo kích.
- `state_physical_parmor_per_add`: JX2 cộng phần trăm vào trị phòng thủ của trang bị; game coi là tỉ lệ giảm sát thương trực tiếp. Dòng "Ngoại phòng +x%" thật (`*_parmor_poi_add`) chưa có tác dụng.
- Kháng ngũ hành trên đồ thường: JX2 là điểm thủ trừ vào điểm công ngũ hành; game đổi thành phần trăm kháng, có tác dụng cả khi luyện quái.
- Kháng khống chế gộp một chỉ số trần 70%; JX2 tách từng loại và 100% là miễn.
- Tốc thi triển, tốc đánh, thọ thương tính liên tục; JX2 tính theo số khung nguyên nên có ngưỡng.
- Nhiều dòng chưa có tác dụng trên đồ thường: Ngoại/Nội công điểm, Sát thương bạo kích, Phá Địch, Vô Cụ, Bỏ qua né tránh, Khắc né, Sát thương gánh chịu, Triệt tiêu, Phản đòn nội công, hộ giáp, Rút ngắn thời gian choáng, Tốc độ di chuyển, Thời gian hỗ trợ, dòng kích hoạt giảm thuộc tính, hủy sinh lực, hút sinh lực.

## 6. Chủ dự án đã chốt (29/12/2026)

- Giá đồ ngẫu nhiên nhân ×0,3 khi lệch hệ, ×1 khi dùng tạm, ×3 khi đúng hệ (theo nhánh hưởng lợi nhất); giữa các hạng nội suy theo độ hợp để giá không nhảy bậc.
- Sáu nhánh lệch bảng hệ phái chọn đồ theo dữ liệu chiêu, tức giữ nguyên Phụ lục A.
- Đồ của bot lấy món tốt nhất trong vài lần gieo theo hạng: người mới 1–2 lần, người chơi thường 4, người chịu chơi 8.
- Làm cả vòng 4: thẻ đồ hiện hạng của món với nhánh người chơi và nhánh hợp nhất; auto của sim so đồ bằng bộ não (chạy lại sim 64 giờ, so mốc). Auto trong game vẫn không tự mặc đồ.
