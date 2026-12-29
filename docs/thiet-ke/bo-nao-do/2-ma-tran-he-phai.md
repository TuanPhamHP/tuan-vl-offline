# Bộ não đồ, phần 2: ma trận định giá thuộc tính theo hệ phái

Tài liệu do Agent 2 soạn ngày 29/12/2026, dựa trên phần 1 (`1-nen-tang-thuoc-tinh.md`, gọi tắt là A1), dữ liệu chiêu của game và bài người chơi JX2. Mục đích là cho agent chính một bảng trọng số dòng đồ theo từng nhánh, đủ để bot định giá khi bán, đấu giá, thu mua và chọn đồ để mặc, cả khi luyện quái lẫn khi PK. Phụ lục A là bảng trọng số chép thẳng vào code, Phụ lục B là hồ sơ nhánh cho mô hình sát thương.

Ba điều cần đọc trước khi dùng bảng. Thứ nhất, trọng số chấm theo **luật của game hiện tại** (`Jx2Attrs`, `Chars.CalcStats`, `Game.Combat`), vì bot sống trong game này; ô nào luật game khác JX2 thì ghi chú, kèm hướng chỉnh nếu sau này game sửa theo JX2. Thứ hai, nhiều kết luận ở đây đi ngược bài cộng đồng, vì phần lớn bài cộng đồng viết cho bản CN 2005–2013, trong đó Linh hoạt cho sát thương chí mạng ×1,5 và Thân pháp cho chính xác, né tránh thật sự có ích, còn bản server mà game theo thì chí mạng chỉ ×1,1 và người chơi luôn trúng ít nhất 95% (A1 mục 3.6). Thứ ba, trọng số là mức quan trọng của **loại dòng**, chưa nhân trị số; agent chính cần chuẩn hóa trị số theo dải của dòng (A1 mục 2) rồi mới nhân trọng số (cách làm ở mục 3).

## 0. Nguồn, nhãn và cách lập luận

### 0.1 Nhãn

| Nhãn | Nghĩa |
|---|---|
| [S] | Source server JX2 offline, hoặc dữ liệu đã trích từ nó (`~/personal/jx2-skill-timeline/route-*.json`, A1). |
| [Đo] | Số đo của dự án (theo A1). |
| [G] | Dữ liệu chiêu và luật của game: `Assets/Game/Core/Data/SkillsJx2.cs` (trường `Coef`, `AttrK`, `DpsK`, `BuffK`, `PassiveK`, `Cast`, `Cd`, `Beats`, `Ticks`, `Ups`), `Jx2Combat.ATK_EXTRA`, `Chars.CalcStats`, `Game.Combat.cs`. Số chiêu lấy ở cấp chiêu tối đa (`Hi`). |
| [CN …] | Nguồn Trung. [CN 2008] là bài 52pk "参数全攻略" A1 đã dùng. [CN 2009] là bài "[交流]剑侠2外传十大职业特色分析" của hulin86, 52pk 17/10/2009, https://jx2.52pk.com/shtml/20091019/738722.shtml (đọc 29/12/2026, bài duy nhất tìm được có nói về Minh Giáo, Thúy Yên, Côn Lôn). [CN Bn], [CN Pn], [CN Kn] là nguồn số n trong ghi chép build và combo của dự án ngày 26/12/2026 (`~/personal/lackiem-scratch-backup/loi-dai-ai/build-nhanh.md` mục 1 và `combo-nhanh.md` mục 1, có đủ đường dẫn bài 52pk, 17173, doyo, Baidu). |
| [V] | Nguồn Việt Nam: VietnamNet 04/07/2016 về Minh Giáo bản thử của VNG, https://vietnamnet.vn/minh-giao-mon-phai-ba-dao-khien-bao-nguoi-khiep-so-ig18273.html ; sinhviendalat 2010 qua ghi chép [CN B23]. |
| [Đ] | Suy luận của Agent 2, gồm cả các con số tính bằng mô hình ở mục 0.4. |

### 0.2 Đã tra thêm lượt này

Ngoài 29 bài build và 64 bài combo dự án đã đọc ngày 26/12/2026, lượt này tìm thêm cho các nhánh còn trống bằng tiếng Trung ("剑侠情缘2 明教 圣战 加点", "剑侠情缘网络版贰 翠烟 舞仙 灵女 加点", "剑侠情缘2 昆仑 天师 剑尊 加点", lọc riêng `jx2.52pk.com`) và tiếng Việt ("Võ Lâm Truyền Kỳ 2 Minh Giáo Thánh Chiến cộng tiềm năng", "VLTK2 Thúy Yên Vũ Tiên Linh Nữ cộng điểm", "Võ Lâm 2 Côn Lôn Thiên Sư Kiếm Tôn tăng điểm", cẩm nang VNG). Kết quả gần như toàn là game khác (JX3, JX1 Mobile, Kiếm Thế). Chỉ có hai nguồn dùng được: bài [CN 2009] mô tả lối đánh, điểm mạnh, điểm yếu của Trận Binh, Thánh Chiến, Huyết Nhân, Vũ Tiên, Linh Nữ và Côn Lôn (bản Ngoại Truyện 2009 mới có một nhánh Côn Lôn, ứng với Thiên Sư), và bài [V] VietnamNet 2016 xác nhận tên ba nhánh Minh Giáo của VNG (Thánh Chiến trường đao, "Trận Đồ" dùng bút, Huyết Nhân dùng trảo). **Không tìm được bài cộng điểm hay chọn dòng đồ nào cho Côn Lôn Thiên Sư, Côn Lôn Kiếm Tôn, Đường Môn Nhậm Hiệp, ba nhánh Minh Giáo và hai nhánh Thúy Yên**; mọi kết luận về tám nhánh này dựa trên dữ liệu chiêu [G] và ghi [Đ].

### 0.3 Luật đè lên mọi bài cộng đồng

Những luật sau đã chốt trong game hoặc đo ở server, và mọi lập luận bên dưới phải khớp với chúng:

| Luật | Hệ quả cho định giá | Nguồn |
|---|---|---|
| Tốc độ đánh (`haste`) chỉ rút ngắn đòn thường và đòn thường thay thế; tốc độ xuất chiêu (`burst`) rút ngắn mọi chiêu khác, trừ chiêu tụ khí, chiêu có thời gian cố định (`NoHaste`) và phần tấu, múa của khúc đàn, vũ đạo. | Tốc độ đánh gần như vô giá trị với nhánh không đánh thường; tốc độ xuất chiêu vô giá trị với Cầm, Vũ Tiên. | chủ dự án chốt 24/12/2026, `chien-dau-jx2.md` lô 16; [G] |
| Game chia thời gian ra chiêu liên tục `Cast / (1 + x)`, không làm tròn khung; JX2 làm tròn xuống theo khung (A1 mục 3.1–3.2, [Đ] theo công thức JX1). | Trong game tốc độ xuất chiêu tăng tuyến tính, không có mốc; mốc khung chỉ dùng khi muốn định giá "đúng chất JX2". | [G], A1 |
| Bạo kích gốc 5%, Linh hoạt +0,1% mỗi điểm, trần 50%, đòn bạo kích chỉ ×1,1 nếu không có dòng sát thương bạo kích (dòng này chỉ có ở châu, Kim Xà). | 10% bạo kích chỉ thêm khoảng 1% sát thương; Linh hoạt chỉ đáng giá khi chiêu của nhánh có hệ số theo Linh hoạt. | [S gblvar], [Đo], A1 mục 3.6 |
| Người chơi đánh người chơi trúng ít nhất 95%, đánh quái luôn trúng; quái đánh người trúng trong khoảng 50–100%. | Chính xác gần như vô dụng; né tránh chỉ có ích khi luyện quái. | [S gblvar], [Đo] |
| Dòng giảm phòng (kích hoạt) và bỏ qua phòng ngự trên đồ thường **chỉ đánh vào điểm phòng** của mục tiêu (nhân `DefP` hay `1 − pen` vào điểm phòng), không đụng tỉ lệ phòng, và áp cho cả đòn ngoại lẫn đòn nội. | Có giá trị khi mục tiêu có điểm phòng cao và mỗi nhịp của mình nhỏ; gần như vô dụng với đòn một nhát lớn; quái thường cấp 50+ không có điểm phòng nên luyện quái gần bằng 0. | [G `Game.Combat.cs` dòng 881–902, 1517], A1 mục 1.4, 5 |
| Độc, chảy máu, đốt (sát thương theo giây) không đi qua bước phòng thủ. | Nhánh dồn sát thương vào độc không cần giảm phòng, bỏ qua phòng ngự. | [G `Game.DotTick`] |
| Kháng ngũ hành trên đồ thường (`res`, `res_*`) trong game là phần trăm giảm sát thương theo hệ đòn (qua đường cong, trần 75%), áp cả với quái; ở JX2 đó là điểm thủ ngũ hành, chỉ trừ vào điểm công ngũ hành của người chơi khác. | Trong game `res` đáng giá cả luyện quái lẫn PK; theo JX2 thì luyện quái bằng 0. | [G `CalcStats` dòng 775, `Game.Combat` dòng 871], A1 mục 3.7c |
| Từ 29/12/2026 trong cây làm việc, Gân cốt cho điểm nội phòng bằng điểm ngoại phòng, còn Nội công thôi cho nội phòng (JX2 gốc: Nội công cho nội phòng). | Gân cốt là tiềm năng phòng thủ duy nhất; Nội công mất hẳn giá trị phòng thủ. | [G `Chars.cs` dòng 791] |
| Xác suất xuất chiêu (`tierP`) cộng thẳng vào xác suất lên tầng 2, tầng 3 của mọi chiêu, trần tầng 2 là 35%, tầng 3 là 15%. | Giá trị phụ thuộc tầng chiêu của nhánh mạnh tới đâu (mục 2.4). | chủ dự án chốt 29/12/2026, [G `Attrs.CAPS`] |

### 0.4 Mô hình giá trị biên [Đ]

Để so dòng một cách có số, Agent 2 dựng một mô hình đơn giản cho mỗi nhánh từ dữ liệu [G]: lực đánh = (vũ khí 600 + tiềm năng vào công theo `ATK_EXTRA` + điểm sát thương của tâm pháp và tăng sức tự có) × (1 + 30% công từ đồ + phần trăm công của tâm pháp, tăng sức tự có); mỗi nhịp của chiêu = hệ số × lực đánh + Σ `AttrK` × tiềm năng + điểm cộng thẳng; độc được duy trì một lớp (không cộng dồn khi tung lại); xoay chiêu tham lam theo sát thương mỗi giây ra chiêu, giãn cách tính sau động tác, thời gian rảnh lấp bằng đòn thường hay đòn thường thay thế. Tiềm năng tham chiếu ở cấp khoảng 90: tiềm năng chính 500, phụ một 350, phụ hai 150, còn lại 60. Mô hình bỏ qua khống chế, thú triệu hồi, sát khí, trấn phái và chiêu mật tịch cấp 75+, nên chỉ dùng để so **tỉ lệ** giữa các dòng trong cùng một nhánh, không dùng để so sức mạnh giữa các nhánh. Script ở thư mục nháp của phiên (`agent2/marg2.py`), không đưa vào repo.

| id | +10 Sức mạnh | +10 Thân pháp | +10 Nội công | +10 Gân cốt | +10 Linh hoạt | +10% công đúng loại | +50 điểm sát thương | +10% tốc xuất chiêu | +20% tốc đánh |
|---|---|---|---|---|---|---|---|---|---|
| votong | 0 | 0 | 0,91% | 0 | 0 | 7,7% | 4,6% | 10,0% | ≈0 |
| jx2 | 1,05% | 0 | 0 | 0 | 0 | 6,7% | 5,3% | 8,8% | 0 |
| jx3 | 0 | 0 | 0,85% | 0 | 0 | 7,2% | 4,3% | 9,2% | 0 |
| daogia | 0 | 0 | 0,85% | 0 | 0 | 7,2% | 4,3% | 6,9% | 0 |
| jx15 | 0,49% | 0,45% | 0 | 0 | 0,80% | 5,9% | 2,5% | 6,2% | ≈0 |
| jx8 | 0 | 0 | 1,09% | 0 | 0 | 5,2% | 4,4% | 4,9% | 3,9% |
| jx9 | 0 | 0,91% | 0,56% | 0 | 0 | 6,3% | 2,8% | 0,9% | 0,4% |
| jx6 | 0,85% | 0,15% | 0,12% | 0 | 0 | 5,4% | 4,3% | 9,3% | ≈0 |
| jx31 | 1,34% | 0 | 0 | 0 | 0 (đã quá 250) | 5,4% | 4,4% | 4,4% | 0 |
| jx20 | 0,53% | 0,84% | 0,16% | 0 | 0 | 4,8% | 2,6% | 3,3% | 1,1% |
| jx21 | 0 | 0,13% | 0,44% | 0 | 0,89% | 4,6% | 2,2% | 7,3% | 0 |
| jx11 | 0,87% | ≈0 | ≈0 | ≈0 | ≈0 | 5,5% | 4,3% | 5,0% | 0,2% |
| jx12 | 0,44% | 0,72% | 0 | 0 | 0,45% | 4,4% | 2,2% | 8,4% | 0 |
| jx17 | 0,96% | 0 | 0 | 0 | 0 | 6,5% | 4,0% | 6,8% | 0 |
| jx18 | 0,63% | 0,75% | 0 | 0 | 0 | 7,7% | 3,1% | 7,0% | 0 |
| jx23 | 0 | 0 | 0,72% | 0 | 0 | 6,1% | 3,6% | 5,7% | 0 |
| jx32 | 1,88% | 0 | 0 | 0,57% | 0 | 7,6% | 5,7% | 1,8% | 0,3% |
| jx25 | 0,85% | 0 | 0 | 0 | 0,08% | 7,6% | 4,2% | 7,0% | 0 |
| jx26 | 1,86% | 0,06% | 0 | 0 | 0 | 6,8% | 7,2% | 3,8% | 0 (xem 2.3) |
| jx27 | 0 | 1,11% | 0,44% | 0,28% | 0 | 3,2% | 2,2% | 5,7% | 0 |
| jx29 | 0,76% | 0,32% | 0 | 0 | 0 | 7,6% | 3,8% | 2,9% | 0,1% |
| jx30 | 0,25% | 0 | 0 | 0,32% | 0,74% | 4,7% | 2,5% | 6,3% | 0 |

Cột tiềm năng chỉ tính phần sát thương; phần sống (sinh lực, điểm phòng), phần tốc độ (tâm pháp đổi tiềm năng ra tốc xuất chiêu, tốc đánh) và phần khống chế (nguyền theo tiềm năng) được bàn ở mục 2.1. Cột tốc đánh gần 0 ở nhiều nhánh vì mô hình không có thời gian rảnh; Trận Binh, Tĩnh Y, Bút có đòn thường thay thế mạnh nên thực tế cao hơn (mục 2.3).

### 0.5 Tên nhánh: đề bài và game

| Đề bài | Game (dùng trong tài liệu) | Ghi chú |
|---|---|---|
| Nga Mi Phật Gia (Đàn), Tục Gia (Kiếm) | Phật Gia `jx8` cầm Kiếm, Tục Gia `jx9` cầm Cầm | Đề bài đảo ngược; dữ liệu game sinh từ JX2 và bài CN đều cho Phật Gia đánh Ngọc Nữ kiếm pháp, Tục Gia tấu đàn (佛家, 俗家/琴) [G][CN B2]. |
| Ngũ Độc Hiệp Độc (Đao), Tà Độc (Cổ Sư) | Tà Hiệp `jx20` (Song Đao), Cổ Sư `jx21` (Trảo) | 邪侠 và 蛊师 [CN B12][CN P14]. |
| Cái Bang Tịnh Y | Tĩnh Y `jx11` | Cùng nhánh, khác chữ. |
| Minh Giáo Trận Binh | Trận Binh `jx26` | VNG bản thử 2016 gọi "Trận Đồ" [V]; CN gọi 阵兵 [CN 2009]. |
| (không có) | Đường Môn Nhậm Hiệp `jx31`, Côn Lôn Kiếm Tôn `jx32` | Hai hệ mới, không có trong Ngoại Truyện 2009 (bản đó Côn Lôn chỉ có một nhánh, ứng với Thiên Sư) [CN 2009][G]. |

Về khác biệt giữa VNG và jx2cn ở ba phái mới: tài liệu lấy bản server offline (nền VNG khoảng 2016 trở đi, đã có Minh Giáo, A1 mục 0) làm bản chuẩn, vì game sinh dữ liệu chiêu từ đó. Bản CN Ngoại Truyện 2009 có Minh Giáo ba nhánh, Thúy Yên hai nhánh và Côn Lôn một nhánh [CN 2009]; VNG mở Minh Giáo bản thử năm 2016 với cùng ba nhánh [V]. Không tìm được nguồn nào cho thấy số chiêu hay hệ số của các nhánh này khác nhau giữa hai bản, nên chỗ khác duy nhất được ghi là tên gọi.

---

## 1. Ma trận tổng quan giá trị thuộc tính theo hệ phái

"Dòng tấn công" gồm tiềm năng, công %, điểm sát thương, tốc độ, xác suất xuất chiêu, xuyên phá, kích hoạt khống chế. Thứ tự trong ô là thứ tự ưu tiên. Khi PK và luyện quái khác nhau thì ghi rõ; số đầy đủ theo hai chế độ nằm ở Phụ lục A.

| Hệ phái (id) | Lối đánh và nguồn sát thương chính | Top 3 dòng tấn công đắt giá nhất | Top 2 dòng phòng thủ, hỗ trợ đắt giá nhất | Dòng "bẫy" (ít giá trị với nhánh) |
|---|---|---|---|---|
| Thiếu Lâm Võ Tông (`votong`, Quyền) | Cận chiến, chuỗi quyền cước nối nhau theo tụ khí (Ca Diệp, La Hán → Vi Đà, Văn Thù → Đại Tu Di, Vô Ảnh), mỗi chiêu hồi 0,05 giây, ra chiêu 8–12 khung; sát thương thuần theo nội công, không chiêu nào có hệ số tiềm năng [G]. Đại Tu Di mạnh thêm theo tỉ lệ phòng của mục tiêu, Long Trảo Thủ bỏ qua 45 → 75% phòng [G]. | 1. Nội công (hoặc Tất cả thuộc tính). 2. Nội công %. 3. Tốc độ xuất chiêu (JX2: mốc 10–12% rồi 21–26% với chiêu 8–12 khung). | 1. Giảm nửa thọ thương (người chơi đòi tổng khoảng 40 [CN B6]). 2. Kháng khống chế, giảm thời gian thọ thương ("da mỏng, nội phòng thấp" [CN 2009]). | Bỏ qua phòng ngự (Long Trảo đã 75%, game kẹp 80%), Ngoại công %, Linh hoạt và bạo kích, Nội lực và giảm tiêu hao (chiêu quyền cước không tốn nội lực), Thân pháp (chỉ còn chính xác, vô dụng ở server, và chút tốc đánh cho Thất Bảo Quyền Pháp). |
| Thiếu Lâm Tục Gia (`jx2`, Đao) | Đao, côn đơn mục tiêu hệ số 4–5,6 lần lực đánh, tâm pháp đao/côn +20% công; Xả Thân lao vào, Đạt Ma choáng, Kim Chung Tráo cộng ngoại phòng 0,7 mỗi điểm Gân cốt; "máu trâu số một" [G][CN P19]. | 1. Sức mạnh (sát thương) / Tất cả thuộc tính. 2. Ngoại công %. 3. Điểm sát thương (hoặc tốc xuất chiêu, mốc 13%, 21% với chiêu 18 khung). | 1. Gân cốt (khi PK là dòng số một: máu, điểm phòng, Kim Chung Tráo). 2. Sinh lực %. | Linh hoạt, Thân pháp, Nội công, Nội công %, tốc độ đánh, mọi dòng nội lực. |
| Thiếu Lâm Thiền Tăng (`jx3`, Trượng) | Xa, Phục Hổ hồi 0,05 giây ra chiêu 17 khung làm nền, Đà Lôi Phá, Đại Lực Kim Cang Chỉ niệm 2–3 giây; khống chế Sư Tử Hống, Bất Động; tâm pháp Thiền Viên Công đổi Thân pháp ra tốc xuất chiêu 0,05% mỗi điểm, trần 10% [G]. | 1. Nội công. 2. Nội công %. 3. Tốc độ xuất chiêu. | 1. Giảm thời gian thọ thương (chiêu "dễ bị đánh gãy" [CN 2009]). 2. Gân cốt hoặc Sinh lực % ("ngoại phòng thấp, máu ít" [CN 2009]). | Ngoại công %, Sức mạnh, Thân pháp quá 200 điểm, tốc độ đánh, bỏ qua phòng ngự (đòn to, ít nhịp). |
| Võ Đang Đạo Gia (`daogia`, Kiếm) | Xa, kiếm khí niệm dài (Tích Dương 3,06 giây, Thái Ất 3,78, Bát Quái 6) hồi 1 giây, tốn 70–260 nội lực mỗi chiêu; Vô Ngã Tâm Pháp lấy nội lực gánh 25–67% sát thương; Võ Đang Kiếm Kinh đổi Thân pháp ra tốc xuất chiêu 0,05% mỗi điểm, trần 20% [G]. | 1. Nội công %. 2. Nội công. 3. Tốc độ xuất chiêu (càng nhiều càng tốt, người chơi gom tới 40 [CN P8]). | 1. Nội lực % (khiên Vô Ngã biến nội lực thành máu) hoặc giảm tiêu hao nội lực. 2. Giảm thời gian thọ thương, kháng khống chế (niệm dài, bị đánh lui là mất chiêu [CN P7]). | Ngoại công %, Sức mạnh, tốc độ đánh, Linh hoạt và bạo kích (cộng đồng 2008–2013 dồn Linh hoạt vì bản CN chí mạng ×1,5; server chỉ ×1,1). |
| Võ Đang Tục Gia (`jx15`, Bút) | Cận chiến xen tầm xa, sát thương phần lớn từ hệ số tiềm năng: Thiếu Dương 1,24 Thân + 1,56 Linh hoạt, Thiếu Âm 4,0 Thân + 5,0 Linh hoạt, Thất Tinh 7 nhịp; tâm pháp cộng Linh hoạt 100%, Thân 50% vào ngoại công, Bút pháp +20% Linh hoạt vào điểm sát thương [G]. Tầng chiêu cho choáng 3–10 giây ("ra chữ rất nhiều" [CN 2009]). | 1. Linh hoạt / Tất cả thuộc tính. 2. Thân pháp (ngang Sức mạnh). 3. Xác suất xuất chiêu khi PK, Ngoại công % khi luyện quái. | 1. Giảm nửa thọ thương. 2. Sinh lực % ("máu thấp" [CN 2009]; bản "Linh hoạt + Gân" mặc Thiên Quái hơn 40.000 máu [CN B20]). | Nội công, Nội công %, bỏ qua phòng ngự với Thiếu Âm (đã bỏ qua toàn bộ phòng thủ), né tránh và tất né (người chơi trúng ít nhất 95%). |
| Nga Mi Phật Gia (`jx8`, Kiếm; đề bài ghi "Đàn") | Hỗ trợ: một chiêu đánh duy nhất Ngọc Nữ kiếm pháp (17 khung, hồi 1 giây), còn lại là hồi máu và tăng sức; Nội công đổi ra công % (Phật Quang Chiến Khí, Chiến Ý, mỗi cái tới 40%) và phòng (Phổ Chiếu); Gân cốt đổi ra tốc xuất chiêu (Liên Hoa Tâm Kinh 30% cộng 0,05% mỗi điểm) [G]. | 1. Nội công. 2. Tốc độ xuất chiêu. 3. Nội công %. | 1. Gân cốt (vừa máu vừa tốc Liên Hoa; người chơi đặt Gân cốt trên quần thay sinh lực % [CN P9]). 2. Giảm tiêu hao nội lực hoặc giảm thọ thương (Đại Bi 300, Như Ý 410 nội lực). | Ngoại công %, Sức mạnh, Thân pháp, bỏ qua phòng ngự, Linh hoạt; "không cần áo nội công %" [CN P9]. |
| Nga Mi Tục Gia (`jx9`, Cầm; đề bài ghi "Kiếm") | Xa, khúc đàn ngồi tấu 15 giây, mỗi giây một đợt; lực đánh = Nội công + Thân pháp (tâm pháp 100%), Tùy Ý thêm 2,0 và Mê Tâm thêm 2,5 lần Thân pháp mỗi đợt; nguyền giảm công, giảm phòng, làm chậm theo Thân pháp; "ra chữ" là tầng chiêu cho ngủ, loạn, định, choáng 4–5 giây [G]; ra chữ theo ghi chép combo Cầm (`combo-nhanh.md` mục 2.1). | 1. Thân pháp. 2. Xác suất xuất chiêu (ra chữ). 3. Nội công % (hoặc Nội công). | 1. Giảm thời gian thọ thương (mỗi đòn trúng 10% gãy khúc [G]). 2. Kháng khống chế. | Tốc độ xuất chiêu (khúc ra 9 khung rồi tấu cố định), Sức mạnh, Ngoại công %, tốc độ đánh; Linh hoạt trong game chỉ còn bạo kích (cộng đồng CN cộng Linh hoạt vì bản 2008 Linh hoạt tăng "phát chiêu"). |
| Đường Môn Ám Khí (`jx6`) | Xa 7 ô, Truy Tâm 3 nhịp, Bạo Vũ 4 nhịp, Mãn Thiên 12 nhịp, tất cả theo lực đánh ngoại công (Sức mạnh), không có hệ số tiềm năng; bẫy độc theo 0,24–0,8 Thân pháp và 0,2–0,6 Nội công mỗi giây [G]. | 1. Sức mạnh. 2. Tốc độ xuất chiêu. 3. Ngoại công % khi luyện quái; khi PK bỏ qua phòng ngự hoặc giảm phòng (chiêu nhiều nhịp nhỏ). | 1. Giảm nửa thọ thương ("phòng thấp, máu thấp, né thấp" [CN 2009]). 2. Sinh lực %. | Nội công %, Linh hoạt, Nội công (chỉ bẫy), tốc độ đánh mức cao; Thân pháp kém xa trực giác (mục 2.1). |
| Đường Môn Nhậm Hiệp (`jx31`, Chủy Thủ) | Cận chiến, chiêu hồi 1–2 giây xả liên tục, đòn kết theo Sức mạnh (Lưu Tinh 0,99, Yên Vũ 0,55, Toái Mộng 0,45 mỗi điểm); Sát ý đổi Linh hoạt ra công 0,1% mỗi điểm (trần 25% ở 250 điểm), phòng 0,35 mỗi điểm; tầng chiêu gốc chỉ 1% nhưng nhân 2 [G]. Không có bài cộng đồng [Đ]. | 1. Sức mạnh. 2. Ngoại công %. 3. Xác suất xuất chiêu. | 1. Giảm nửa thọ thương. 2. Sinh lực % hoặc kháng khống chế. | Linh hoạt quá 250 điểm, Thân pháp, Nội công, tốc độ đánh, tốc độ xuất chiêu mức cao (hồi chiêu quyết định nhịp). |
| Ngũ Độc Tà Hiệp (`jx20`, Song Đao; đề bài "Hiệp Độc") | Xa, thú triệu hồi, Thi Độc Thuật (vùng độc 15 giây, 2,1 Thân + 1,8 Nội mỗi giây), Thi Bộc nổ xác 4,5 Thân, Vạn Độc Đoạt Mệnh Đao 6 nhịp; tâm pháp cộng Thân pháp 100% vào ngoại công, tốc đánh 45% [G]. | 1. Thân pháp. 2. Sức mạnh. 3. Ngoại công %. | 1. Gân cốt (bản "trâu" dừng ở 225 Gân [CN B12]). 2. Sinh lực %. | Linh hoạt ("chê Nội và Linh hoạt" [CN B12]), Nội công % (sai loại), bỏ qua phòng ngự và giảm phòng (phần độc không qua phòng), tốc xuất chiêu mức cao. |
| Ngũ Độc Cổ Sư (`jx21`, Trảo; đề bài "Tà Độc") | Xa, duy trì bốn cổ độc (Phong Cổ, Độc Cổ, Huyết Cổ, Vạn Cổ) theo Linh hoạt và nội công, Cuồng Phong Trảo 6 nhịp; tâm pháp cộng Linh hoạt 100% vào nội công [G]. | 1. Linh hoạt. 2. Nội công %. 3. Nội công. | 1. Giảm nửa thọ thương [CN P14]. 2. Sinh lực % hoặc kháng khống chế. | Bỏ qua phòng ngự, giảm phòng (độc không qua phòng), Sức mạnh, Ngoại công %, tốc độ đánh, xác suất xuất chiêu (tầng chiêu gần như không có). |
| Cái Bang Tĩnh Y (`jx11`, Bao Tay; đề bài "Tịnh Y") | Cận chiến, chưởng một nhát lớn (Bá Vương 6,1, Lục Hợp 6,05, Túy Quyền 7,9 lần lực đánh) kèm choáng; đòn thường thay thế Thông Tý Quyền, Tiêu Dao Du cho tốc đánh 75% [G]. | 1. Sức mạnh. 2. Ngoại công %. 3. Tốc độ đánh (hoặc điểm sát thương). | 1. Gân cốt hoặc Sinh lực % ("Gân đầy + Sức" để chơi giữ máu thấp [CN P3]). 2. Giảm nửa thọ thương, kháng khống chế. | Nội công %, Thân pháp, Linh hoạt trong game (bản "Linh hoạt + Sức" của CN dựa vào chí mạng ×1,5), bỏ qua phòng ngự (đòn to). |
| Cái Bang Ô Y (`jx12`, Côn) | Trung tầm, côn nhiều nhịp (Khu Xà 3, Đả Cẩu 5) theo Thân pháp và Linh hoạt (hệ số 0,9–1,2 mỗi nhịp) và công vũ khí; Bá Vương Tạ Giáp tự phá giáp 26 → 41% theo Linh hoạt [G]; "né cao, giảm phòng nhiều nhất" [CN 2009]. | 1. Thân pháp. 2. Tất cả thuộc tính. 3. Linh hoạt (ngang Sức mạnh, kèm phá giáp). | 1. Sinh lực %. 2. Giảm nửa thọ thương. | Giảm phòng trên đồ (đã có Bá Vương Tạ Giáp), Nội công, Nội công %, tốc độ đánh, né tránh. |
| Dương Môn Thương Kỵ (`jx17`) | Trung tầm trên ngựa, lao (Bôn Lang 7, Đảo Hải 5 lần lực đánh) và đâm nhiều nhịp (Phá Phong 6, Thiên Hành 5) theo Sức mạnh; tâm pháp +25% công, +20% Sức mạnh vào điểm sát thương [G]. | 1. Sức mạnh. 2. Ngoại công %. 3. Bỏ qua phòng ngự khi PK (người chơi dồn phá phòng tới 35% [CN B11]) hoặc điểm sát thương khi luyện quái. | 1. Gân cốt ("Gân dưới 450 vẫn bị đánh rơi ngựa" [CN B28]). 2. Kháng khống chế ("sợ nhất định thân và bị đánh rơi ngựa" [CN 2009]). | Thân pháp, Linh hoạt, Nội công % (sai loại), tốc độ đánh. |
| Dương Môn Cung Kỵ (`jx18`) | Xa 7 ô, Liên Xạ 3–7 mũi (14 khung, hồi 1 giây) và Toái Kim (48 khung, hồi 0,05 giây); tâm pháp cộng Thân pháp 100% vào ngoại công, Cung Pháp Tổng Quyết thêm 0,2 Thân pháp vào điểm sát thương [G]. | 1. Thân pháp. 2. Ngoại công %. 3. Tốc độ xuất chiêu. | 1. Kháng khống chế ("xuống ngựa là đầu hàng, gặp làm chậm không khinh công được" [CN 2009]). 2. Gân cốt hoặc Sinh lực %. | Linh hoạt, Nội công % (sai loại), tốc độ đánh (tâm pháp đã 35%, chỉ ăn đòn thường). |
| Côn Lôn Thiên Sư (`jx23`) | Xa, phù lôi niệm dài (Thiên Lôi 2 giây, Bạo Lôi 6,2 giây) hồi 1 giây, sát thương thuần theo nội công, không có hệ số tiềm năng [G]; "sát thương cao, hồi lâu, Bạo Lôi ra thì người ta đã chạy mất, dễ bị ngắt" [CN 2009]. | 1. Nội công. 2. Nội công %. 3. Tốc độ xuất chiêu. | 1. Giảm thời gian thọ thương. 2. Kháng khống chế. | Linh hoạt (chỉ bạo kích), Ngoại công %, Sức mạnh, tốc độ đánh, bỏ qua phòng ngự (đòn to). |
| Côn Lôn Kiếm Tôn (`jx32`) | Trung tầm 4 ô, kiếm canh vùng nhiều đợt (Đoạn Thủy 10, Hồi Phong 15 đợt) theo Sức mạnh (0,3–0,83 mỗi điểm) và Nhân Kiếm Hợp Nhất (50% Sức + 50% Gân vào điểm sát thương); Kiếm Thủ Không Minh giảm sát thương 0,1% mỗi điểm Gân, trần 50% [G]. Không có bài cộng đồng [Đ]. | 1. Sức mạnh. 2. Ngoại công %. 3. Điểm sát thương. | 1. Gân cốt (vừa công vừa giảm sát thương). 2. Sinh lực %. | Thân pháp (chỉ trấn phái dùng), Nội công, Linh hoạt, tốc độ xuất chiêu (hồi chiêu 5–40 giây quyết định nhịp). |
| Minh Giáo Thánh Chiến (`jx25`, Đao) | Trung tầm, đao theo lực đánh (Liệt Dượng, Bạo Sát Kình 6,5 lần), chiêu hầu như không tốn nội lực; Bạo Sát Kình thêm 4,0 Linh hoạt và giảm phòng mục tiêu 30%; Kim Lô Hộ Thể cộng ngoại phòng 0,6 mỗi điểm Gân [G]; "loạn, choáng, định, giảm phòng cao" [CN 2009]. | 1. Sức mạnh. 2. Ngoại công %. 3. Tốc độ xuất chiêu (chiêu 18 khung) hoặc điểm sát thương. | 1. Gân cốt. 2. Sinh lực %. | Nội công, Nội công %, Thân pháp, mọi dòng nội lực, giảm phòng trên đồ (Bạo Sát Kình đã có). |
| Minh Giáo Trận Binh (`jx26`, Bút) | Trung tầm, trận vùng 15 giây và Ngũ Linh Tán Nguyên theo Sức mạnh (tới 3,0 mỗi điểm mỗi đợt); đòn thường thay thế Quang Minh Bút Pháp tầm 7 ô (300% + 1,5 Sức mạnh), tốc đánh theo Thân pháp 0,2% mỗi điểm [G]; "Thổ, Hỏa, Kim kỳ cộng Tán Nguyên sát thương cao không bàn" [CN 2009]. | 1. Sức mạnh. 2. Ngoại công % hoặc điểm sát thương. 3. Tốc độ đánh. | 1. Sinh lực %. 2. Giảm thời gian thọ thương (Ngũ Linh niệm 4 giây). | **Linh hoạt** (tiềm năng "chính" theo bảng hệ phái nhưng không chiêu nào dùng), Nội công, giảm phòng trên đồ (Kim Tỏa, Huyền Thủy trận đã có). |
| Minh Giáo Huyết Nhân (`jx27`, Trảo) | Cận chiến nội công, Đoạn Cốt Trảo 3 nhịp thêm 3,3 Thân pháp mỗi nhịp, chảy máu, ấn trừ % máu theo Gân cốt; Hàn Băng Tâm Pháp đổi Thân pháp ra tốc xuất chiêu 0,04% mỗi điểm, trần 20%; hút máu [G]; "mở vô địch, hồi nhanh, hai lời nguyền" [CN 2009]. | 1. Thân pháp. 2. Tốc độ xuất chiêu. 3. Nội công % (hoặc Nội công). | 1. Gân cốt (máu thêm Vẫn Thương ấn trừ % máu). 2. Sinh lực % ("né thấp, máu ít" [CN 2009]). | Sức mạnh, Ngoại công % (sai loại), Linh hoạt, tốc độ đánh. |
| Thúy Yên Vũ Tiên (`jx29`, Linh Chi) | Vũ đạo tầm 7 ô nhiều đợt theo lực đánh ngoại công (Sức mạnh); Thân pháp chỉnh độ mạnh lời nguyền (giảm phòng tới 40%, chậm tới 80%, chậm đòn tới 60%) và cộng 0,2 vào điểm sát thương qua Thiên Hỏa Diễm Dương; Khởi Vũ +5% tầng chiêu [G]; "cơ động cao, ra chiêu nhanh, né cao, công thấp, máu thấp" [CN 2009]. | 1. Sức mạnh. 2. Ngoại công %. 3. Thân pháp (nguyền) hoặc xác suất xuất chiêu khi PK. | 1. Giảm nửa thọ thương. 2. Sinh lực %. | Tốc độ xuất chiêu (vũ đạo 9 khung rồi múa cố định), Nội công, Linh hoạt, giảm phòng trên đồ (Thu Nguyệt Phú đã có). |
| Thúy Yên Linh Nữ (`jx30`, Địch) | Đòn thường cận, chiêu xa 7 ô: Lạc Hoa 7 nhịp, Bách Điệp 6 nhịp, Ngọc Long theo Linh hoạt (0,36–1,66 mỗi nhịp); Tỏa Tâm Quyết độc 10 giây thêm 3,6 Gân cốt mỗi giây ở cấp tối đa; tâm pháp: Sức mạnh chỉ tính 50%, Linh hoạt 100% vào ngoại công [G]; "dắt chồn, đứng tại chỗ đánh" [CN 2009]. | 1. Linh hoạt / Tất cả thuộc tính. 2. Gân cốt (nguồn độc). 3. Tốc độ xuất chiêu hoặc Ngoại công %. | 1. Gân cốt (vừa độc vừa máu). 2. Sinh lực %. | Thân pháp, Nội công, Nội công %, Sức mạnh (chỉ tính một nửa). |

---

## 2. Phân tích chuyên sâu: vì sao cùng một dòng mà nhánh này quý, nhánh kia rẻ

### 2.1 Nhóm tiềm năng (Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt)

Một điểm tiềm năng đi vào sát thương theo đúng ba đường, và giá của dòng tiềm năng với một nhánh là tổng ba đường đó [G]:

1. **Vào lực đánh**: Sức mạnh cho chiêu ngoại công, Nội công cho chiêu nội công, mỗi điểm +1 vào cả hai đầu; bảy nhánh có tâm pháp cộng thêm Thân pháp hay Linh hoạt (`ATK_EXTRA`: Cầm Thân 100%; Ô Y Thân 100%, Linh 50%; Bút Linh 100%, Thân 50%; Cung Thân 100%; Tà Hiệp Thân 100%; Cổ Sư Linh 100%; Linh Nữ Linh 100% và Sức chỉ 50%) [S][G]. Phần này được nhân với công %, rồi nhân hệ số của chiêu.
2. **Vào hệ số tiềm năng của chiêu** (`AttrK`, `DpsK`, JX2 A..E): cộng thẳng vào từng nhịp hay từng giây độc, không qua công %. Đây là chỗ làm một tiềm năng "phụ" trở thành chính.
3. **Vào tâm pháp, tăng sức** (`PassiveK`, `BuffK`): đổi tiềm năng ra điểm sát thương, công %, tốc xuất chiêu, tốc đánh, phòng thủ, độ mạnh lời nguyền.

Ngoài ba đường đó, mỗi điểm còn cho +0,85 chính xác, +1 né tránh (vô dụng khi PK, mục 0.3), Thân pháp cho tốc đánh khoảng 0,24% mỗi điểm, Linh hoạt cho bạo kích 0,1% và tốc đánh 0,17%, Gân cốt cho sinh lực (Sĩ 30, Hiệp 25, Ẩn 20 mỗi điểm) và điểm phòng cả ngoại lẫn nội [Đo][G].

#### Thân pháp: trọng tâm Dương Môn Cung Kỵ và Võ Đang Đạo Gia

Đề bài nêu giả thuyết Thân pháp ở Cung quý vì liên quan sát thương, chính xác, né tránh, chí mạng và tốc xuất chiêu. Ở bản server mà game theo, chỉ có vế sát thương là đúng, còn ba vế kia sai hoặc gần như vô nghĩa, và chính vế sát thương đã đủ làm Thân pháp thành dòng số một của Cung:

- **Sát thương.** Cung có tâm pháp cộng Thân pháp 100% vào ngoại công, nên mỗi điểm Thân pháp ngang một điểm Sức mạnh; Cung Pháp Tổng Quyết cộng thêm 0,2 Thân pháp vào điểm sát thương, cũng đi trước công % [G `jx734`]. Gộp lại, một điểm Thân pháp bằng khoảng 1,2 điểm Sức mạnh: theo mô hình mục 0.4, +10 Thân pháp cho +0,75% sát thương mỗi giây, +10 Sức mạnh cho +0,63% [Đ].
- **Tốc đánh.** Thân pháp tăng tốc đánh, nhưng tốc đánh chỉ rút ngắn đòn thường; Cung đã có Dương Gia Cung Tâm Pháp cho 35% tốc đánh, còn phần lớn sát thương nằm ở Liên Xạ, Toái Kim là chiêu, nên phần này nhỏ [G][chủ dự án 24/12/2026].
- **Chính xác, né tránh.** Người chơi đánh người chơi trúng ít nhất 95%, nên chính xác chỉ có thể thêm tối đa 5% trúng; né tránh không cứu được trước người chơi [S gblvar]. CN 2008 cho Thân pháp +1,78 chính xác và 0,58 né mỗi điểm trong một hệ có tỉ lệ trúng thật, nên bài cộng đồng coi đây là lợi thế; server đổi thành 0,85 và 1 mỗi điểm như mọi tiềm năng khác [S][CN 2008].
- **Chí mạng, tốc xuất chiêu.** Thân pháp không cho bạo kích (đó là Linh hoạt) và, theo luật chủ dự án chốt 24/12/2026, tiềm năng không cho tốc xuất chiêu ở mọi phái, trừ khi tâm pháp ghi rõ; Cung không có tâm pháp như vậy [G].

Võ Đang Đạo Gia thì ngược với trực giác của đề bài: Thân pháp **không** kém giá trị hẳn. Đạo Gia đánh hoàn toàn theo nội công, không có hệ số Thân pháp trong chiêu nào, nhưng Võ Đang Kiếm Kinh đổi Thân pháp ra tốc xuất chiêu 0,05% mỗi điểm, trần 20% ở 400 điểm [G `jx125`], đúng với việc người chơi gọi bản cải 2007 là lúc "thi triển của Đạo chuyển sang theo Thân pháp" và có lối "Đạo Thân pháp" [CN B23][CN P6][CN P8]. Vì chiêu chủ lực của Đạo niệm 3–6 giây và hồi chỉ 1 giây, sát thương mỗi giây tăng gần tuyến tính theo tốc xuất chiêu: mô hình cho +10% tốc xuất chiêu bằng +6,9% sát thương, nên 10 điểm Thân pháp (+0,5% tốc) bằng khoảng +0,35%, tức khoảng 40% giá trị của 10 điểm Nội công [Đ]. Kết luận cho Đạo: Thân pháp có giá tới 400 điểm (tính cả phần tự cộng và đồ), sau đó về 0; nó rẻ hơn Nội công nhưng đắt hơn Linh hoạt, thứ mà cộng đồng 2008–2013 dồn vào vì ở bản CN Linh hoạt cho chí mạng ×1,5 [CN P3][CN B18].

So với Cung, sự khác biệt nằm ở đường đi: ở Cung, Thân pháp vào thẳng lực đánh và điểm sát thương nên không có trần; ở Đạo, Thân pháp chỉ đổi ra tốc độ qua một tâm pháp có trần, nên giá trị tắt hẳn khi chạm trần.

#### Thân pháp ở các nhánh khác

| Nhánh | Thân pháp làm gì [G] | Giá trị |
|---|---|---|
| Cầm `jx9` | Vào lực đánh 100% và cộng 2,0 (Tùy Ý), 2,5 (Mê Tâm) mỗi đợt, khúc có 15–30 đợt; nguyền giảm công (Tĩnh Dạ, 0,06% mỗi điểm, trần 60%), giảm phòng (Dương Quan), làm chậm (Ô Dạ), mất máu khi ra chiêu (Nguyệt Thực) đều theo Thân pháp | Dòng số một, hơn cả Nội công (+0,91% so với +0,56% mỗi 10 điểm) |
| Huyết Nhân `jx27` | Đoạn Cốt Trảo 3,3 mỗi nhịp, Băng Huyết 0,5, Hủ Thương độc 3,5 mỗi giây; Hàn Băng Tâm Pháp đổi ra tốc xuất chiêu 0,04% mỗi điểm, trần 20%; Vẫn Thương ấn chậm đòn 0,04% mỗi điểm | Dòng số một (+1,11% mỗi 10 điểm, cộng tốc xuất chiêu) |
| Tà Hiệp `jx20` | Vào lực đánh 100%; Thi Bộc 4,5, Vạn Độc 0,78 mỗi nhịp, Thi Độc 2,1 mỗi giây | Dòng số một |
| Ô Y `jx12` | Vào lực đánh 100%; Khu Xà 1,02, Đả Cẩu 1,2 mỗi nhịp; Côn Pháp +0,05 vào điểm sát thương | Dòng số một |
| Bút `jx15` | Vào lực đánh 50%; hệ số trong mọi chiêu chủ lực, bằng hoặc kém Linh hoạt một chút; Tiêu Diêu Công kháng định thân, đánh lui 0,03% mỗi điểm | Phụ mạnh, ngang Sức mạnh |
| Thiền Tăng `jx3` | Thiền Viên Công: tốc xuất chiêu 0,05% mỗi điểm, trần 10% (200 điểm) | Có giá tới 200 điểm, sau đó 0 |
| Trận Binh `jx26` | Quang Minh Bút Pháp: tốc đánh 0,2% mỗi điểm cho đòn thường thay thế tầm 7 ô; Bàn Mộc 0,8 mỗi đợt | Phụ vừa, qua đường tốc đánh |
| Vũ Tiên `jx29` | Thiên Hỏa Diễm Dương +0,2 vào điểm sát thương; Mộng Xà 1,0; nguyền giảm phòng (trần 40%), chậm (trần 80%), chậm đòn (trần 60%), giảm chính xác | Phụ: kém Sức mạnh về sát thương (+0,32% so với +0,76%), bù bằng khống chế khi PK |
| Đường Môn `jx6` | Chỉ bẫy độc (0,24–0,8 mỗi giây) và tốc đánh đòn thường; Truy Tâm, Bạo Vũ, Mãn Thiên không có hệ số Thân pháp | Thấp (+0,15% mỗi 10 điểm, so với Sức mạnh +0,85%) |
| Kiếm Tôn `jx32` | Chỉ trấn phái Vạn Kiếm Hóa Vũ Trận và tốc đánh | Gần 0, dù bảng hệ phái ghi là tiềm năng chính |
| Võ Tông, Tục Gia, Phật Gia, Thiên Sư, Thánh Chiến, Nhậm Hiệp, Tĩnh Y, Thương Kỵ, Linh Nữ, Cổ Sư | Không có đường nào ngoài chính xác, né tránh và tốc đánh đòn thường | 0–1 |

Trường hợp Đường Môn đáng ghi riêng: mọi nguồn cộng đồng nói "Thân pháp đầy trước" [CN B1][CN B2][CN B16][V sinhviendalat], nhưng dữ liệu chiêu của game, sinh từ script server, không cho Thân pháp vào chiêu phi tiêu nào, và tâm pháp "Đường Môn ám khí" ở server chỉ có tốc bắn, phục hồi ngoại thương, sửa phòng ngự hệ phái [S `route-6.json` chiêu 58]. Khả năng cao là ở bản CN 2005–2008 Thân pháp cho chính xác và né tránh lớn (Đường Môn "chính xác đứng thứ hai" [CN 2009]), còn ở bản server lợi thế đó mất. Trong game, dòng Sức mạnh đáng gấp khoảng 5 lần dòng Thân pháp cùng trị số với Đường Môn [Đ].

#### Linh hoạt

Ở bản server, Linh hoạt tự nó chỉ cho bạo kích 0,1% mỗi điểm với đòn bạo kích ×1,1, tức 100 điểm Linh hoạt thêm khoảng 1% sát thương [S][Đo]. Vì vậy Linh hoạt chỉ đắt ở nhánh mà chiêu hay tâm pháp dùng nó:

- **Dòng số một**: Bút (tâm pháp 100% vào công, Bút pháp +0,2 vào điểm sát thương, hệ số trong mọi chiêu), Cổ Sư (tâm pháp 100% vào nội công, độc cổ 0,3–1,5 mỗi giây, Cuồng Phong 0,5 mỗi nhịp), Linh Nữ (tâm pháp 100%, Lạc Hoa, Bách Điệp, Ngọc Long 0,36–1,66 mỗi nhịp) [G].
- **Phụ**: Ô Y (tâm pháp 50%, hệ số 0,9–1,08 mỗi nhịp, và Bá Vương Tạ Giáp phá giáp thêm 0,03% mỗi điểm, trần 50%), Nhậm Hiệp (Sát ý đổi ra công 0,1% mỗi điểm nhưng trần 25% ở 250 điểm, cộng phòng 0,35 mỗi điểm; quá 250 điểm thì Linh hoạt chỉ còn phòng và bạo kích), Thánh Chiến (Bạo Sát Kình 4,0 mỗi điểm nhưng chỉ một chiêu hồi 5 giây, nên +10 Linh hoạt chỉ bằng một phần mười +10 Sức mạnh) [G].
- **Gần 0**: mọi nhánh còn lại, kể cả những nhánh cộng đồng hay cộng Linh hoạt như Đạo Gia ("Nội + Linh hoạt" [CN P3]), Võ Tông ("Nội đầy rồi Linh hoạt" [CN B4]), Cầm ("Linh hoạt + Nội" vì "tỉ lệ ra chữ chưa đủ" [CN P11]), Tĩnh Y ("Linh hoạt + Sức, ra chữ nhiều, Bá Vương choáng nhiều" [CN B20]). Ở bản CN 2008, 5 điểm 会心 cho +1% xác suất phát chiêu (lên tầng) và chí mạng ×1,5 [CN 2008]; server không có quy đổi 会心 sang phát chiêu (A1 mục 1.1 ghi "chưa tìm được ở server"), và game cũng không có. Nếu chủ dự án muốn giữ cảm giác "Linh hoạt ra chữ" của bản CN thì đó là một luật mới, chưa phải luật hiện tại.
- **Trận Binh là ca lệch lớn nhất**: bảng hệ phái ghi Linh hoạt là tiềm năng chính, nhưng không chiêu, tâm pháp hay tăng sức nào của Trận Binh có hệ số Linh hoạt; chiêu chủ lực đều theo Sức mạnh, và phần tự cộng của server cũng là 40 Sức mạnh, 20 Thân pháp, 20 Nội công, 0 Linh hoạt (A1 mục 1.3) [G][S]. Trong game, dòng Linh hoạt với Trận Binh là dòng bẫy.

#### Sức mạnh

Sức mạnh là lực đánh của mọi nhánh ngoại công, nên luôn có giá với nhóm này; nó đắt hơn bình thường ở bốn nhánh có thêm đường thứ hai: Kiếm Tôn (hệ số 0,3–0,83 mỗi đợt, Nhân Kiếm Hợp Nhất +0,5 vào điểm sát thương), Trận Binh (trận và Ngũ Linh tới 3,0 mỗi điểm mỗi đợt, đòn thường thay thế 1,5), Nhậm Hiệp (đòn kết 0,4–0,99), Thương Kỵ (Thương Pháp Tổng Quyết +0,2 vào điểm sát thương). Theo mô hình, hai nhánh Kiếm Tôn và Trận Binh có +10 Sức mạnh bằng +1,9% sát thương, gấp đôi một nhánh ngoại công thường [Đ]. Sức mạnh rẻ hơn ở Linh Nữ (tâm pháp chỉ tính 50%), Bút và Ô Y (chia phần với Thân pháp, Linh hoạt), và vô giá trị ở mọi nhánh nội công, kể cả Cầm, vì Phần Cầm Chử Hạc Quyết tính theo công vũ khí, không theo Sức mạnh [G `WpnK`].

Hai nhánh mà bảng hệ phái không đặt Sức mạnh làm chính, phụ nhưng dữ liệu chiêu lại dựa vào Sức mạnh là Kiếm Tôn và Trận Binh; `chien-dau-jx2.md` mục 1a đã ghi nhận điều này và giữ theo bảng [G]. Với bot chọn đồ thì phải theo dữ liệu chiêu, nếu không bot sẽ trả giá cao cho dòng Thân pháp, Linh hoạt mà không mạnh thêm.

#### Nội công

Nội công là lực đánh của tám nhánh nội công; ngoài ra nó có đường thứ hai ở Phật Gia (Phật Quang Chiến Khí, Chiến Ý đổi ra công 0,02% mỗi điểm, mỗi cái trần 40%; Phổ Chiếu đổi ra phòng nội ngoại 0,3 mỗi điểm), Tà Hiệp (Thi Độc 1,8 mỗi giây, nên Nội công có chút giá với một nhánh ngoại công), Đường Môn (bẫy 0,2–0,6 mỗi giây), Cung Kỵ (Triền Vân Tiễn làm chậm thêm 0,05% mỗi điểm, trần 85%, có ích khi PK), Thiền (Kim Cang Bất Hoại nhân phần nội phòng của Nội công) [G]. Từ 29/12/2026 Nội công thôi cho nội phòng (mục 0.3), nên với nhánh ngoại công Nội công gần như vô dụng trừ ba trường hợp vừa nêu, và với nhánh nội công Nội công chỉ còn giá trị tấn công. Với Huyết Nhân và Cầm, Nội công là lực đánh nhưng đứng sau Thân pháp (mục trên).

#### Gân cốt

Gân cốt là tiềm năng phòng thủ duy nhất trong game: sinh lực theo nhóm và điểm phòng cho cả hai loại (công thức điểm phòng giảm dần: 0,5 mỗi điểm tới 50, 0,25 tới 150, 0,2 sau đó [Đo]). Vì tâm pháp nền cộng 336–504 × (cấp + 1) sinh lực, sinh lực từ Gân cốt mất dần tỉ trọng ở cấp cao (A1 mục 3.7d), nên khi chỉ cần máu thì Sinh lực % hơn dòng Gân cốt từ khá sớm [Đ theo A1]. Gân cốt giữ giá cao hơn Sinh lực % ở những nhánh có đường thứ hai: Tục Gia (Kim Chung Tráo +0,7 ngoại phòng mỗi điểm), Thánh Chiến (Kim Lô Hộ Thể +0,6), Kiếm Tôn (+0,5 vào điểm sát thương và giảm sát thương 0,1% mỗi điểm, trần 50%), Linh Nữ (Tỏa Tâm Quyết 3,6 mỗi giây, Đào Hoa Chương 0,14), Huyết Nhân (Vẫn Thương ấn trừ thêm 0,01% sinh lực tối đa mỗi điểm, Hủ Thương 2,0 mỗi giây), Phật Gia (Liên Hoa Tâm Kinh tốc xuất chiêu 0,05% mỗi điểm), Thương Kỵ (Chiến Định Quyết chính xác; cộng đồng còn nói Gân dưới 450 dễ bị đánh rơi ngựa [CN B28], game chưa có luật rơi ngựa theo Gân) [G]. Khi PK, mọi nhánh cận chiến hay máu mỏng đều đáng có một phần Gân cốt; người chơi gọi đó là bản "trâu" và dừng quanh 100–250 điểm [CN B5][CN B12][CN B17].

### 2.2 Nhóm sát thương và xuyên phá: công %, giảm phòng, bỏ qua phòng ngự

#### Cơ chế trong game và ở JX2

Công % nhân toàn bộ lực đánh (vũ khí, tiềm năng vào công, điểm sát thương) nhưng không nhân phần hệ số tiềm năng của chiêu và phần điểm cộng thẳng của độc [G `CalcStats`, `HitFlat`, `DotOf`]. Vì vậy công % đắt nhất ở nhánh có sát thương thuần theo lực đánh, và rẻ dần khi phần hệ số tiềm năng hay độc lớn lên. Theo mô hình, +10% công cho 7–7,7% ở Võ Tông, Thiền, Đạo Gia, Cung, Kiếm Tôn, Thánh Chiến, Vũ Tiên, nhưng chỉ 3,2% ở Huyết Nhân, 4,4% ở Ô Y, 4,6–4,8% ở Cổ Sư, Linh Nữ, Tà Hiệp [Đ]. Công % sai loại (Ngoại công % cho nhánh nội công và ngược lại) bằng 0; dòng "Công kích" (cả nội ngoại) thì hợp mọi nhánh.

Giảm phòng (kích hoạt khi trúng, 13–15% ở cấp 7 với xác suất 50%) và bỏ qua phòng ngự (19–22% ở cấp 7) trong game chỉ thu nhỏ **điểm phòng** của mục tiêu, áp cho cả đòn ngoại lẫn đòn nội, kẹp 80% [G]. Sát thương một nhịp là floor((V − P × (1 − p)) × (1 − p)), nên phần mất do điểm phòng là P(1 − p) trên mỗi nhịp, không phụ thuộc V [Đo]. Hệ quả là xuyên phá chỉ đáng giá khi mỗi nhịp nhỏ so với điểm phòng của mục tiêu. Bảng dưới lấy lực đánh 1.500, mục tiêu người chơi có 600 điểm phòng và 10% tỉ lệ phòng [Đ]:

| Đòn | Trị số một nhịp | Mất do điểm phòng | +20% bỏ qua phòng ngự | Giảm phòng 15% (khi đang dính) |
|---|---|---|---|---|
| Tích Dương (Đạo Gia), một nhát 9 × lực đánh + 900 | khoảng 14.400 | 3,8% | +0,8% | +0,6% |
| Bá Vương Quyền (Tĩnh Y), 6,1 × lực đánh | khoảng 9.200 | 5,9% | +1,2% | +0,9% |
| Đoạn Cốt Trảo (Huyết Nhân), 1,1 × lực đánh + 3,3 Thân pháp | khoảng 3.300 | 16% | +3,9% | +2,9% |
| Liên Xạ (Cung), mỗi mũi 0,99 × lực đánh | khoảng 1.500 | 36% | +11% | +8% |
| Mãn Thiên Hoa Vũ (Đường Môn), mỗi nhịp 1,04 × lực đánh | khoảng 1.560 | 35% | +11% | +8% |
| Tàn Vân Kiếm Canh (Kiếm Tôn), mỗi nhịp 0,37 × lực đánh + 0,3 Sức mạnh | khoảng 700 | 77% | +67% | +51% |

Với mục tiêu "trâu" thì điểm phòng còn cao hơn nhiều: Kim Chung Tráo cộng tới 0,7 điểm mỗi Gân cốt, Dịch Cân Kinh cộng 1.000 điểm ngoại và nội phòng trong 30 giây, trùm cuối có tới 600 điểm [G][S]. Ngược lại quái thường từ cấp 50 không có điểm phòng, nên khi luyện quái hai dòng này bằng 0 (A1 mục 1.4).

Ở JX2 thì khác: giảm phòng đánh vào tỉ lệ phòng, và CN 2008 tính "đối thủ 80% phòng, giảm 9% phòng bằng tăng 45% công" [CN 2008]; bỏ qua phòng ngự là một lần gieo xác suất bỏ qua (A1 mục 3.7b). Vì vậy cộng đồng JX2 coi "vũ khí công % + phá phòng 10–15% + giảm nội" là chuẩn PK của mọi phái [CN B4][CN P4][CN P19][CN B11]. Nếu sau này game đổi giảm phòng sang đánh vào tỉ lệ phòng như JX2, mọi ô `defdown` và `pen` khi PK trong Phụ lục A nên tăng thêm 1–2 bậc, và khoảng cách giữa nhánh nhiều nhịp với nhánh đòn to sẽ hẹp lại.

#### Phái nào phải ưu tiên xuyên phá, phái nào ưu tiên công %

- **Bắt buộc xuyên phá khi PK** (chiêu chủ lực nhiều nhịp nhỏ, không có xuyên phá tự có): Đường Môn (Truy Tâm 3, Bạo Vũ 4, Mãn Thiên 12 nhịp), Cung Kỵ (Liên Xạ tới 7 mũi), Kiếm Tôn (Tàn Vân 4 nhịp nhỏ, vùng nhiều đợt), Thương Kỵ (Phá Phong 6, Thiên Hành 5 nhịp; người chơi dồn phá phòng 35% [CN B11]), Đạo Gia khi dùng Thần Môn (11 nhịp), Thiên Thanh (8 nhịp), Linh Nữ (Lạc Hoa 7 nhịp), Bút (Thất Tinh 7 nhịp; riêng Thiếu Âm đã bỏ qua toàn bộ phòng thủ). Với nhóm này, khi PK một dòng bỏ qua phòng ngự 20% đáng gần bằng 15% công.
- **Đã có xuyên phá tự có, dòng trên đồ giảm giá**: Võ Tông (Long Trảo Thủ bỏ qua 45 → 75% trong 15 giây mỗi 60 giây; Đại Tu Di cộng 1–4% sát thương cho mỗi 1% tỉ lệ phòng của mục tiêu [G]; người chơi còn khuyên cởi đồ khi gặp Đại Tu Di [CN K18]), Ô Y (Bá Vương Tạ Giáp −26 → −41% phòng 45 giây, trừ hộ giáp), Cầm (Dương Quan −24%, trần 60%), Thánh Chiến (Bạo Sát Kình −30%), Trận Binh (Kim Tỏa −15%, Huyền Thủy −16%), Vũ Tiên (Thu Nguyệt Phú tới −40%) [G]. Các phần giảm phòng cộng dồn rồi nhân vào điểm phòng, nên dòng trên đồ vẫn có tác dụng nhưng giá trị biên nhỏ dần.
- **Ưu tiên công % (đòn to, ít nhịp)**: Thiền, Thiên Sư, Tục Gia, Tĩnh Y, Thánh Chiến, Trận Binh, Nhậm Hiệp, Phật Gia, Đạo Gia khi dùng Tích Dương. Bỏ qua phòng ngự chỉ còn giá trị trước mục tiêu cực trâu.
- **Ưu tiên tiềm năng hơn công %** (phần hệ số tiềm năng lớn, công % chỉ nhân một phần): Huyết Nhân, Ô Y, Linh Nữ, Cổ Sư, Tà Hiệp, Cầm. Với nhóm này Tất cả thuộc tính và tiềm năng chính đúng hệ đáng hơn công %, và đó cũng là lý do bài cộng đồng Bút nói "tuyệt đối đừng gắn đá ngoại công %" [CN B17]. Trong game, Bút vẫn nhận 5,9% sát thương cho 10% công vì tâm pháp cộng Linh hoạt vào lực đánh, nên với Bút công % chỉ tụt xuống hạng hai chứ không thành dòng bẫy [Đ].
- **Không cần xuyên phá**: Cổ Sư, và phần độc của Tà Hiệp, Linh Nữ, Đường Môn (bẫy), Huyết Nhân, vì độc không qua phòng thủ [G].

#### Ngũ hành

Trong game, kháng ngũ hành trên đồ thường là phần trăm giảm sát thương theo hệ đòn (mục 0.3), nên `res` có giá với mọi nhánh ở cả hai chế độ, còn `res1` chỉ có ích trước đúng hệ của quái trong bãi hay của đối thủ. Thiền có Phá Ma Chú làm mục tiêu mất hẳn ngũ hành phòng ngự (`NoElem`) trong 60 giây, nên đối thủ dồn kháng ngũ hành mất lợi thế trước Thiền [G]. Công ngũ hành chỉ có ở Văn Sức và châu (khóa `ea_*`), không nằm trong danh sách khóa của Phụ lục A.

### 2.3 Tốc độ xuất chiêu, tốc độ đánh và nhịp combo

#### Mốc khung ở JX2 và tuyến tính trong game

Ở JX2, thời gian ra chiêu là floor(F × 100 / (100 + x)) khung (A1 mục 3.2, [Đ] theo công thức JX1), nên phần trăm tốc chỉ có tác dụng khi đẩy qua một mốc. Chiêu càng ngắn thì mốc càng thưa và càng quan trọng; chiêu dài 2 giây trở lên thì gần như mỗi 3–4% là một khung, coi như tuyến tính. Game chia liên tục nên không có mốc; bảng dưới dùng khi muốn định giá theo chất JX2, còn mức phụ thuộc thì đúng cho cả hai. Mão ngẫu nhiên cho 6, 9, 12, 15, 18, 21% (cấp 1–6, tỉ lệ rơi giảm mạnh theo cấp) [S].

| Nhánh | Chiêu quyết định nhịp, số khung F [G] | Mốc ở JX2 (từ x% trở lên còn bao nhiêu khung) [Đ] | Tốc tự có [G] | Mức phụ thuộc |
|---|---|---|---|---|
| Võ Tông | Văn Thù 8, Vi Đà 10, Đại Tu Di 11, Vô Ảnh 12; hồi 0,05 giây | F10: 12% → 8, 26% → 7; F11: 11% → 9, 23% → 8; F8: 15% → 6, 34% → 5 | không | **Sống còn**: mốc đầu 11–12% (mão cấp 3), mốc hai 21–26%; người chơi mang nón tốc 22–25 [CN B4][CN B3] |
| Thiền Tăng | Phục Hổ 17 (hồi 0,05), Cà Sa 15, Đà Lôi 37, Đại Lực 55 | F17: 7% → 15, 14% → 14, 22% → 13, 31% → 12 | Thiền Viên Công tới 10% (Thân 200) | **Cao**: 10% tự có cộng mão 12% chạm mốc 22% |
| Phật Gia | Ngọc Nữ 17 | F17: 31% → 12, 42% → 11, 55% → 10 | Liên Hoa 30% + 0,05% mỗi Gân | Trung bình: tự có đã gần mốc 42–55%, đồ chỉ cần đẩy qua mốc kế; người chơi đòi nón 12% trở lên [CN P9] |
| Đường Môn | Truy Tâm 18 (cấp 4+), bẫy 19, Bạo Vũ 27, Mãn Thiên 44–62 | F18: 13% → 15, 21% → 14; F27: 13% → 23, 18% → 22, 23% → 21, 29% → 20 | Tâm Nhãn chỉ tốc đánh | **Cao**; người chơi nói "thi triển 34 với 35 khác một nhịp ra Bạo Vũ" [CN, xoyo qua ghi chép build-nhanh], không khớp mốc của F27 (29%, 36%), xem mục 2.6 |
| Cung Kỵ | Liên Xạ 14 (hồi 1), Toái Kim 48 (hồi 0,05) | F14: 8% → 12, 17% → 11, 28% → 10 | không (tâm pháp chỉ tốc đánh) | **Cao**: mốc 8%, 17%, 28% cho Liên Xạ |
| Ô Y | Khu Xà 15 (hồi 1), Đả Cẩu 24 | F15: 8% → 13, 16% → 12, 26% → 11 | không | **Cao** |
| Tục Gia, Tĩnh Y, Thánh Chiến, Linh Nữ | Chiêu chủ lực 18 khung (1 giây) | F18: 6% → 16, 13% → 15, 21% → 14, 29% → 13 | Linh Nữ không; Tĩnh Y, Thánh Chiến chỉ tốc đánh | Trung bình–cao: mốc 13% và 21% (người chơi Tục Gia mang nón 15–20 [CN P19]) |
| Bút | Thất Tinh 14 (hồi 3), Thiếu Dương 27 (hồi 1), Thượng Thanh 45 | F14: 17% → 11, 28% → 10; F27: 23% → 21, 29% → 20 | Bắc Đẩu Thất Tinh trận 15% | Trung bình–cao: trận 15% cộng nón 12–15% chạm mốc 28% của Thất Tinh; người chơi mang nón 19–25 [CN B17][CN B19] |
| Huyết Nhân | Đoạn Cốt 24 (hồi 1), Băng Huyết 40 | F24: 10% → 21, 15% → 20, 21% → 19, 27% → 18 | Hàn Băng Tâm Pháp tới 20% (Thân 500), ấn Ngưng Huyết +20% trong 15 giây | Cao, nhưng phần lớn tự có |
| Thương Kỵ | Bôn Lang 16, Đảo Hải 13, Phá Phong 36 | F16: 7% → 14, 15% → 13, 24% → 12 | không | Trung bình–cao; người chơi mang nón 15% [CN B10] |
| Đạo Gia | Tích Dương 55, Thái Ất 68, Thái Thanh 12, Lưỡng Nghi 10 | Mỗi 2–4% một khung với chiêu dài | Kiếm Kinh tới 20% (Thân 400) | **Rất cao nhưng tuyến tính**: không có mốc đáng kể, càng nhiều càng tốt; người chơi gom 7 tự cộng + 15 nón + bộ = 40 [CN P8]; Võ Đang Kiếm Pháp không ăn tốc (`NoHaste`) |
| Thiên Sư | Thiên Lôi 36, Vạn Lôi 36, Bạo Lôi 112 | Tuyến tính | không | **Rất cao, tuyến tính** ("Bạo Lôi ra thì người ta đã đi mất" [CN 2009]) |
| Trận Binh | Ngũ Linh Tán Nguyên 72 (hồi 1), trận 18 (hồi 15) | Tuyến tính với Ngũ Linh | cờ Nghiệp Hỏa 5% + 0,02% mỗi Sức | Trung bình |
| Cổ Sư | Phong Cổ 36, Cuồng Phong 24, cổ 20–23 khung | — | không | Trung bình: độc cổ kéo dài 60–90 giây nên chỉ cần tung lại thưa; tốc chủ yếu giúp Phong Cổ, Cuồng Phong (yếu quyết Phong Cổ +15% thi triển [CN P14]) |
| Nhậm Hiệp | Linh Lung, Thê Phong 12 (hồi 1–2), Kinh Hồng 5 | F12: 10% → 10, 21% → 9 | không | Thấp–trung bình: hồi chiêu dài hơn động tác nên tốc chỉ rút phần nhỏ của chu kỳ |
| Tà Hiệp | Thi Độc 18, Vạn Độc 27, gọi thú 36–54 | — | không | Thấp: sát thương nằm ở thú và độc |
| Kiếm Tôn | Mọi chiêu 15–18 khung, hồi 5–40 giây | — | không | Thấp: hồi chiêu quyết định |
| Cầm, Vũ Tiên | Khúc đàn, vũ đạo ra 9 khung rồi tấu, múa cố định 5–15 giây | F9: 13% → 7 | không | **Rất thấp**: tốc chỉ rút 0,5 giây đầu; "ra chiêu nhanh" của Vũ Tiên [CN 2009] là tự có, không đến từ đồ |

Đề bài hỏi về mốc "trên 15%". Ở bản server, 15% không phải mốc chung: với chiêu 8 khung (Văn Thù) 15% đúng là một mốc, với chiêu 10–12 khung thì mốc là 10–12% rồi 21–26%, với chiêu 17–18 khung mốc là 13–14% rồi 21–22%, còn chiêu dài thì không có mốc nào nổi bật. Nhóm phụ thuộc sống còn vào tốc xuất chiêu là Võ Tông, Thiền, Đường Môn, Cung, Ô Y, Đạo Gia và Thiên Sư (hai nhánh cuối không theo mốc mà theo tổng); nhóm ít phụ thuộc là Cầm, Vũ Tiên (tấu, múa cố định), Tà Hiệp (thú, độc), Cổ Sư (độc duy trì), Kiếm Tôn và Nhậm Hiệp (hồi chiêu quyết định).

Một quirk của công thức chia nguyên: chỉ 1% tốc đã cắt một khung của mọi chiêu (floor(F × 100/101) = F − 1). Nếu engine JX2 đúng là chia nguyên như JX1 thì mọi dòng tốc dù nhỏ đều có tác dụng ngay ở mốc đầu; điều này là [Đ], chưa đo.

#### Tốc độ đánh

Tốc độ đánh chỉ có giá ở nhánh có đòn thường thay thế mạnh hay phải lấp thời gian rảnh bằng đòn thường [G]:

- **Cao**: Trận Binh (Quang Minh Bút Pháp Thường tầm 7 ô, 300% lực đánh + 1,5 Sức mạnh mỗi đòn, và Thân pháp đổi ra tốc đánh), Tĩnh Y (Thông Tý Quyền 150%, Tiêu Dao Du 35 → 75% tốc đánh nên dòng trên đồ có giá trị biên nhỏ dần).
- **Vừa**: Phật Gia (chỉ một chiêu đánh nên đòn thường lấp gần nửa thời gian khi luyện quái), Bút (Thái Ất Bút Pháp 100% + 0,7 Thân và Linh hoạt), Võ Tông (Thất Bảo Quyền Pháp khi tụ khí), Cầm, Đường Môn, Cung, Tà Hiệp, Kiếm Tôn, Vũ Tiên (đòn thường tầm xa hay có tâm pháp tốc đánh, lấp lúc chờ hồi).
- **Gần 0**: Thiền, Đạo Gia, Thiên Sư, Cổ Sư, Huyết Nhân, Linh Nữ, Nhậm Hiệp, Tục Gia (luôn có chiêu để tung). Đặc biệt Cung: tâm pháp đã cho 35% tốc đánh và trước lô 16 lỗi cộng chung tốc làm Cung ra chiêu quá nhanh, nên dòng tốc đánh trên đồ của Cung là dòng bẫy [G `chien-dau-jx2.md` lô 16].

### 2.4 Xác suất xuất chiêu và bạo kích

Xác suất xuất chiêu cộng thẳng vào xác suất lên tầng 2, tầng 3 của mọi chiêu (trần 35% và 15%), nên giá của nó bằng "tầng chiêu của nhánh mạnh tới đâu" nhân "xác suất gốc thấp tới đâu" [G]:

- **Rất cao**: Nhậm Hiệp. Bốn đòn kết (Bích Lạc, Toái Mộng, Lưu Tinh, Yên Vũ) có tầng nhân 2 lần sát thương kèm thêm hệ số Sức mạnh, Lưu Tinh tầng còn giảm phòng 50%, mà xác suất gốc chỉ 1%; +5% xác suất xuất chiêu làm tầng ra nhiều gấp 6 lần, tức khoảng +5% sát thương của các chiêu này, ngang 5–10% công [G][Đ]. Cầm: tầng là "ra chữ", tức ngủ, loạn, định, choáng 4–5 giây; người chơi Cầm nói "đánh khúc nào cũng nhìn chằm chằm ra chữ" và cộng đồ toàn Linh hoạt "vì tỉ lệ ra chữ chưa đủ" [CN, combo-nhanh mục 2.1][CN P11]; trong game, thứ tăng "ra chữ" chính là dòng này chứ không phải Linh hoạt.
- **Cao**: Võ Tông (Văn Thù tầng nhân 2, Vô Ảnh nhân 2,28 rồi 3,57, kèm định thân), Bút (tầng Thất Tinh, Thiếu Âm, Tàn Ảnh, Thượng Thanh cho choáng 3–10 giây và cộng hệ số tiềm năng tới +2,0; "ra chữ rất nhiều" [CN 2009]), Đạo Gia (Tích Dương tầng +3.000 sát thương, Thần Môn nhân 2 rồi 3, Thiên Thanh nhân 1,9 rồi 2,8; năm yếu quyết "+10% tỉ lệ lên tầng 2"), Vũ Tiên (Khởi Vũ tự cho +5%, Mộng Xà tầng choáng, Thiên Hỏa tầng +10–15% bạo kích và bỏ qua phòng ngự), Ô Y (Bá Vương Tạ Giáp tầng −36 → −41% phòng).
- **Thấp**: Minh Giáo ba nhánh, Kiếm Tôn, Cổ Sư (tầng chiêu phần lớn nhân 1, không thêm gì) [G].

Bạo kích (`crit`) chỉ đáng 1 điểm trọng số ở mọi nhánh, vì đòn bạo kích chỉ ×1,1 (mục 0.3). Lưu ý dòng JX2 "Xác suất sát thương tối đa" (`state_max_damage`) đang bị game gộp vào `crit`; ở JX2 dòng này cho đòn lấy lực đánh tối đa, lợi khoảng c × 33% thay vì c × 10% (A1 mục 5), nên nếu game tách nó ra thì nên chấm như một dòng công nhỏ (trọng số 2–3 với nhánh theo lực đánh).

### 2.5 Dòng sống còn theo vai trò

- **Giảm nửa thọ thương** (xác suất giảm nửa sát thương nhận vào, trần 50%) là dòng phòng thủ số một khi PK của mọi nhánh máu mỏng: Võ Tông, Bút, Nhậm Hiệp, Huyết Nhân, Vũ Tiên, Đường Môn [CN B6][CN 2009][G].
- **Giảm thời gian thọ thương** gần như bắt buộc khi PK ("áo không có dòng này thì Tà Hiệp ba thú làm ngươi không ra được chiêu" [CN B10]), và quan trọng nhất với nhánh niệm dài hay tấu: Đạo Gia, Thiên Sư, Thiền, Cầm, Phật Gia, Trận Binh, Cung (Toái Kim). Ở JX2 dòng áo có mốc: 30% và 35% cùng ra 11 khung, nên áo 35% giá như áo 30% (A1 mục 3.4).
- **Kháng khống chế** quan trọng nhất với nhánh mất lợi thế khi bị ngắt, đánh lui hay rơi ngựa: Võ Tông (chuỗi phải liền), Thiền, Đạo Gia, Thiên Sư, Cầm, Thương Kỵ, Cung Kỵ [CN B4][CN 2009].
- **Nội lực** chỉ là dòng phòng thủ ở Đạo Gia (Vô Ngã lấy 25–67% sát thương vào nội lực) và Thiền (Tu Tâm Pháp 15–35%) [G]; với hai nhánh này Nội lực %, giảm tiêu hao và chuyển hóa sát thương thành nội lực đáng giá như một dòng máu. Với Võ Tông, Thánh Chiến, Nhậm Hiệp, Kiếm Tôn, chiêu gần như không tốn nội lực, nên mọi dòng nội lực là dòng chết.
- **Tốc độ di chuyển** (chưa có trên đồ thường) có giá khi PK với nhánh thả diều hay phải đuổi: Đạo Gia, Thiên Sư, Đường Môn, Cung, Cổ Sư, Cầm, Võ Tông, Tĩnh Y, Nhậm Hiệp, Huyết Nhân.

### 2.6 Chỗ dữ liệu chiêu của game mâu thuẫn bài cộng đồng

| Nhánh | Cộng đồng nói | Dữ liệu game [G] | Cách xử lý trong bảng |
|---|---|---|---|
| Đường Môn | Thân pháp đầy trước, rồi Sức hay Gân [CN B1][CN B16] | Chiêu phi tiêu không có hệ số Thân pháp; Thân chỉ vào bẫy độc; Sức mạnh là lực đánh | Sức mạnh 5, Thân pháp 2 |
| Cầm | "Linh hoạt + Nội" hay "Linh hoạt + Gân" là chủ lưu 2013 [CN B10][CN P11] | Mọi khúc theo Thân pháp (hệ số 2,0–2,5 và tâm pháp 100%); Linh hoạt chỉ bạo kích; `FighterBuild.POT` đã ghi lệch này | Thân pháp 5, Nội công 3, Linh hoạt 1, xác suất xuất chiêu thay vai trò "ra chữ" |
| Đạo Gia, Võ Tông, Tĩnh Y, Thiên Sư | Linh hoạt làm phụ [CN P3][CN B4][CN B20] | Linh hoạt chỉ bạo kích ×1,1 | Linh hoạt 1 |
| Trận Binh | (không có bài) Bảng hệ phái: Linh hoạt chính, Thân phụ | Chiêu theo Sức mạnh; server tự cộng 40 Sức, 0 Linh | Sức mạnh 5, Thân pháp 3 (tốc đánh), Linh hoạt 0 |
| Kiếm Tôn | (không có bài) Bảng: Thân chính, Gân phụ | Chiêu theo Sức mạnh, Nhân Kiếm Hợp Nhất theo Sức và Gân; Thân chỉ trấn phái; nhưng server tự cộng 50 Thân pháp (A1 mục 1.3), tức chính server cũng tự mâu thuẫn | Sức mạnh 5, Gân cốt 3–5, Thân pháp 1 |
| Vũ Tiên | (không có bài) Bảng: Thân chính, Sức phụ | Vũ đạo theo lực đánh (Sức mạnh); Thân chỉ chỉnh độ mạnh lời nguyền và +0,2 điểm sát thương | Sức mạnh 5, Thân pháp 3–4 |
| Nhậm Hiệp | (không có bài) Bảng: Linh chính, Sức phụ | Đòn kết theo Sức mạnh; Linh hoạt chỉ đổi ra công tới 250 điểm | Sức mạnh 5, Linh hoạt 3 |
| Bút | "Tuyệt đối đừng gắn đá ngoại công %" [CN B17] | Công % vẫn cho 5,9% mỗi 10% vì tâm pháp cộng Linh hoạt vào lực đánh | Ngoại công % 4, xếp sau Linh hoạt |
| Đường Môn | "Thi triển 34 với 35 khác một nhịp ra Bạo Vũ" | Bạo Vũ 27 khung có mốc ở 29% và 36%; mốc 35% chỉ hợp với chiêu 47 hay 74 khung | Chưa giải được; có thể bản CN có thời gian ra chiêu khác hoặc công thức tốc khác. Script server của Truy Tâm, Bạo Vũ, Mãn Thiên còn có trường `probability_factor_b = 20` chưa rõ nghĩa [S] |
| Thương Kỵ | Gân dưới 450 bị đánh rơi ngựa [CN B28] | Game chưa có luật rơi ngựa theo Gân cốt | Gân cốt 4 khi PK theo máu, điểm phòng và Chiến Định Quyết; nếu thêm luật rơi ngựa thì nâng 5 |
| Mọi nhánh | Giảm phòng là dòng PK chuẩn [CN 2008] | Giảm phòng chỉ đánh vào điểm phòng | Nhánh đòn to chấm thấp (mục 2.2) |
| Cổ Sư, Cầm | Huyễn Cổ, Yêu Cổ, Phúc Thủy là xương sống lối đánh [CN P14][CN K18] | Game không có ba chiêu này | Không ảnh hưởng trọng số dòng, nhưng làm hai nhánh này yếu hơn khi PK so với bài |

---

## 3. Quy tắc định giá nhanh một món đồ rơi ra hay chế tạo

### 3.1 Bốn bước

1. **Xác định ai dùng được món.** Vũ khí trói vào loại vũ khí của nhánh (Bao Tay chung Võ Tông và Tĩnh Y; Kiếm chung Đạo Gia, Phật Gia, Thiên Sư, Kiếm Tôn; Bút chung Bút và Trận Binh; Trảo chung Cổ Sư và Huyết Nhân; Đao chung Tục Gia và Thánh Chiến; Côn chung Tục Gia và Ô Y), nên chỉ xét các nhánh cầm được. Giáp, trang sức thì xét cả 22 nhánh. Dòng sai loại công (Ngoại công % với nhánh nội công và ngược lại) tính bằng 0; dòng "Công kích" cả nội ngoại thì hợp mọi nhánh.
2. **Chấm từng dòng theo nhánh và chế độ.** Đổi trị số của dòng ra phần của trần mà ô đó có thể rơi (ví dụ Nội công % trên kiếm cấp 5 là 10%, Tốc độ xuất chiêu trên mão cấp 6 là 21%, Giảm thời gian thọ thương trên áo cấp 7 là 40%; dải đầy đủ ở A1 mục 2), rồi nhân trọng số ở Phụ lục A. Dòng tốc xuất chiêu, giảm thọ thương nằm giữa hai mốc khung thì lấy trị số của mốc dưới nếu muốn định giá theo chất JX2 (mục 2.3, A1 mục 3.4); trong game thì giữ nguyên trị số. Dòng đánh đổi có phần âm (áo "Ngoại phòng −x%; Ngoại công +y%") thì cộng phần công và trừ phần phòng theo trọng số `pdefP`.
3. **Tìm dòng chết.** Dòng có trọng số 0–1 với nhánh là dòng chết; một món có dòng chết thì không thể là hàng tốt nhất của nhánh đó, vì ô của nó đã bị phí (A1 mục 4.4). Hai trường hợp hay gặp: tiềm năng lệch hệ (Linh hoạt với Trận Binh, Thân pháp với Võ Tông, Đường Môn, Kiếm Tôn), và dòng đúng tên nhưng sai luật (tốc độ đánh với nhánh không đánh thường, tốc xuất chiêu với Cầm, Vũ Tiên, nội lực với nhánh không tốn nội lực, bỏ qua phòng ngự với Võ Tông, Cổ Sư).
4. **Kết luận.** Với điểm món = Σ trọng số × (trị số / trần của ô), một món ba dòng có điểm tối đa 15:
   - **Hàng VIP đúng hệ**: điểm từ khoảng 10, hoặc có ít nhất hai dòng trọng số 4–5 đạt từ 70% trần và không có dòng chết. Ví dụ với Võ Tông khi PK: mão Tốc độ xuất chiêu 21% + Nội công +20 + Sinh lực +15%, điểm 15.
   - **Hàng dùng tạm**: điểm khoảng 5–10, thường là một dòng lõi tốt kèm dòng phụ, hoặc dòng lõi trị thấp, hoặc có một dòng chết. Ví dụ với Cung khi PK: cung Ngoại công 10% + Linh hoạt 18 (dòng chết) + Tốc độ đánh 20% (gần chết), điểm khoảng 6.
   - **Đồ lệch hệ (rác) với nhánh này**: điểm dưới khoảng 5, hoặc dòng tốt nhất chỉ có trọng số 2–3. Trước khi coi là rác thật thì chấm lại với 21 nhánh còn lại (bước 3.2).

### 3.2 Giá giao dịch là giá của nhánh hưởng lợi nhất

Một món rác với người cầm có thể là hàng VIP của nhánh khác: một trang sức "Sức mạnh +20, Tất cả thuộc tính +18, Ngoại công % (cố định)" là rác với Thiền nhưng VIP với Kiếm Tôn, Trận Binh. Vì vậy khi bot định giá để bán hay thu mua, giá nên theo max trên các nhánh mặc được của điểm món, có thể nhân thêm hệ số đông người chơi của nhánh đó; còn khi bot chọn đồ để mặc thì chỉ chấm theo nhánh của chính nó và chế độ đang dùng (luyện quái hay PK). Giá cũng phải theo mốc: hai món cùng loại dòng mà một món chạm mốc thì chênh giá nhiều hơn chênh trị số (A1 mục 4.4).

---

## Phụ lục A. Trọng số dòng theo nhánh

Mỗi nhánh hai hàng: `pve` (luyện công, đánh trùm) và `pvp` (PK 1 chọi 1, chiến trường). Ô là trọng số nguyên 0–5: 0 vô dụng, 5 là dòng quan trọng nhất của nhánh ở chế độ đó; trọng số chưa nhân trị số (xem mục 3.1 bước 2). Cột dùng đúng khóa của `Jx2Attrs.MAGIC`; `defdown` là các dòng kích hoạt giảm phòng (`proc_defdown`), `proc` là các dòng kích hoạt khống chế và độc khi đánh trúng (`proc_slow`, `proc_atkslow`, `proc_stun`, `proc_root`, `proc_poison`), `speed` là tốc chạy (chưa có trên đồ thường). Trọng số chấm theo luật game hiện tại; cách chấm: tiềm năng, công %, điểm sát thương, tốc xuất chiêu, tốc đánh theo mô hình mục 0.4 cộng phần tâm pháp, tăng sức ở mục 2.1; xuyên phá theo mục 2.2; xác suất xuất chiêu theo mục 2.4; các dòng sống theo vai trò ở mục 2.5 (nhánh cận chiến, máu mỏng, niệm dài, tốn nội lực, nhiều nhịp được nâng bậc tương ứng).

| nhánh | chế độ | coluc | phanxa | noinang | thechat | cambien | allPot5 | patkP | matkP | dmg | crit | burst | haste | tierP | pen | defdown | hp | hpP | mp | mpP | pdef | mdef | pdefP | mdefP | res | res1 | ccRes | dotRed | fastRec | retrRate | halfDmg | thorns | hpRegP | mpRegP | manaCost | manaLeech | killHp | accR | dodgeR | speed | proc |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| votong | pve | 0 | 1 | 5 | 2 | 1 | 5 | 0 | 5 | 4 | 1 | 5 | 2 | 3 | 1 | 1 | 3 | 3 | 0 | 0 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 2 | 3 | 2 | 2 | 0 | 0 | 0 | 2 | 0 | 2 | 2 | 2 |
| votong | pvp | 0 | 1 | 5 | 3 | 1 | 5 | 0 | 5 | 4 | 1 | 5 | 2 | 4 | 3 | 3 | 4 | 5 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 5 | 3 | 5 | 2 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 4 | 4 |
| jx2 | pve | 5 | 0 | 0 | 2 | 0 | 5 | 5 | 0 | 5 | 1 | 4 | 0 | 2 | 0 | 0 | 3 | 3 | 0 | 0 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 1 | 3 | 2 | 2 | 0 | 1 | 0 | 1 | 0 | 2 | 2 | 1 |
| jx2 | pvp | 4 | 0 | 0 | 5 | 0 | 5 | 5 | 0 | 5 | 1 | 4 | 0 | 3 | 2 | 1 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 4 | 2 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 3 | 3 |
| jx3 | pve | 0 | 2 | 5 | 2 | 1 | 5 | 0 | 5 | 4 | 1 | 5 | 0 | 2 | 0 | 0 | 2 | 3 | 2 | 3 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 3 | 1 | 2 | 0 | 2 | 2 | 3 | 2 | 2 | 0 | 1 | 2 | 1 |
| jx3 | pvp | 0 | 2 | 5 | 4 | 1 | 5 | 0 | 5 | 4 | 1 | 5 | 0 | 3 | 2 | 1 | 3 | 4 | 3 | 3 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 5 | 2 | 4 | 1 | 1 | 2 | 3 | 2 | 0 | 1 | 0 | 3 | 3 |
| daogia | pve | 0 | 3 | 5 | 2 | 1 | 5 | 0 | 5 | 4 | 1 | 5 | 0 | 3 | 1 | 1 | 2 | 3 | 3 | 4 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 3 | 2 | 2 | 0 | 2 | 2 | 4 | 3 | 2 | 0 | 1 | 2 | 2 |
| daogia | pvp | 0 | 3 | 5 | 3 | 1 | 5 | 0 | 5 | 4 | 1 | 5 | 0 | 3 | 3 | 3 | 3 | 4 | 3 | 4 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 5 | 3 | 4 | 1 | 1 | 2 | 4 | 3 | 0 | 1 | 0 | 4 | 4 |
| jx15 | pve | 3 | 3 | 0 | 1 | 5 | 5 | 4 | 0 | 3 | 1 | 4 | 2 | 3 | 1 | 1 | 3 | 3 | 0 | 1 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 2 | 1 | 1 | 0 | 2 | 2 | 2 |
| jx15 | pvp | 3 | 3 | 0 | 3 | 5 | 5 | 4 | 0 | 3 | 1 | 4 | 2 | 4 | 3 | 3 | 4 | 5 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 3 | 5 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 0 | 3 | 4 |
| jx8 | pve | 0 | 0 | 5 | 3 | 0 | 5 | 0 | 3 | 4 | 1 | 3 | 3 | 2 | 0 | 0 | 2 | 3 | 1 | 2 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 3 | 1 | 2 | 0 | 2 | 2 | 3 | 1 | 1 | 0 | 1 | 2 | 1 |
| jx8 | pvp | 0 | 0 | 5 | 4 | 0 | 5 | 0 | 3 | 3 | 1 | 4 | 2 | 2 | 2 | 1 | 3 | 4 | 1 | 2 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 5 | 2 | 4 | 1 | 1 | 1 | 3 | 1 | 0 | 1 | 0 | 3 | 3 |
| jx9 | pve | 0 | 5 | 3 | 1 | 1 | 5 | 0 | 4 | 2 | 1 | 1 | 2 | 3 | 0 | 0 | 2 | 3 | 0 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 3 | 2 | 2 | 0 | 2 | 1 | 2 | 1 | 2 | 0 | 1 | 2 | 2 |
| jx9 | pvp | 0 | 5 | 3 | 3 | 1 | 5 | 0 | 4 | 2 | 1 | 2 | 1 | 5 | 2 | 2 | 3 | 4 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 5 | 3 | 4 | 1 | 1 | 0 | 2 | 0 | 0 | 1 | 0 | 4 | 4 |
| jx6 | pve | 5 | 2 | 1 | 1 | 0 | 5 | 4 | 0 | 4 | 1 | 5 | 2 | 2 | 1 | 1 | 2 | 3 | 0 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 2 | 2 | 2 | 0 | 2 | 1 | 2 | 1 | 2 | 0 | 1 | 2 | 2 |
| jx6 | pvp | 5 | 2 | 1 | 3 | 0 | 5 | 4 | 0 | 4 | 1 | 5 | 1 | 2 | 4 | 4 | 4 | 5 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 3 | 5 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 0 | 4 | 4 |
| jx31 | pve | 5 | 0 | 0 | 1 | 3 | 5 | 4 | 0 | 4 | 1 | 3 | 0 | 4 | 0 | 0 | 3 | 3 | 0 | 0 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 1 | 3 | 1 | 2 | 0 | 1 | 0 | 1 | 0 | 2 | 2 | 1 |
| jx31 | pvp | 5 | 0 | 0 | 3 | 3 | 5 | 4 | 0 | 4 | 1 | 3 | 0 | 4 | 2 | 1 | 4 | 5 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 5 | 1 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 4 | 3 |
| jx20 | pve | 3 | 5 | 1 | 1 | 0 | 5 | 4 | 0 | 2 | 1 | 2 | 2 | 2 | 0 | 0 | 2 | 3 | 0 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 2 | 1 | 2 | 0 | 2 | 1 | 2 | 1 | 2 | 0 | 1 | 2 | 1 |
| jx20 | pvp | 3 | 5 | 1 | 3 | 0 | 5 | 4 | 0 | 2 | 1 | 2 | 1 | 2 | 2 | 2 | 3 | 4 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 4 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 0 | 3 | 3 |
| jx21 | pve | 0 | 1 | 3 | 1 | 5 | 5 | 0 | 4 | 2 | 1 | 3 | 0 | 1 | 0 | 0 | 2 | 3 | 1 | 2 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 2 | 1 | 2 | 0 | 2 | 2 | 3 | 1 | 2 | 0 | 1 | 2 | 1 |
| jx21 | pvp | 0 | 1 | 3 | 3 | 5 | 5 | 0 | 4 | 2 | 1 | 3 | 0 | 1 | 1 | 1 | 3 | 4 | 1 | 2 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 4 | 1 | 1 | 1 | 2 | 1 | 0 | 1 | 0 | 4 | 2 |
| jx11 | pve | 5 | 0 | 0 | 2 | 1 | 5 | 4 | 0 | 4 | 1 | 3 | 4 | 2 | 0 | 0 | 3 | 3 | 0 | 0 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 1 | 3 | 2 | 2 | 0 | 1 | 0 | 1 | 0 | 2 | 2 | 1 |
| jx11 | pvp | 5 | 0 | 0 | 4 | 1 | 5 | 4 | 0 | 4 | 1 | 3 | 3 | 3 | 2 | 1 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 4 | 2 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 4 | 3 |
| jx12 | pve | 3 | 5 | 0 | 1 | 3 | 5 | 3 | 0 | 2 | 1 | 4 | 1 | 3 | 0 | 0 | 2 | 3 | 0 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 2 | 2 | 2 | 0 | 2 | 1 | 2 | 1 | 1 | 0 | 1 | 2 | 2 |
| jx12 | pvp | 3 | 5 | 0 | 3 | 4 | 5 | 3 | 0 | 2 | 1 | 4 | 1 | 3 | 2 | 2 | 3 | 4 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 3 | 4 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 0 | 3 | 4 |
| jx17 | pve | 5 | 0 | 0 | 2 | 0 | 5 | 5 | 0 | 4 | 1 | 4 | 1 | 2 | 1 | 1 | 2 | 3 | 0 | 0 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 2 | 2 | 2 | 0 | 2 | 0 | 1 | 0 | 2 | 0 | 1 | 2 | 2 |
| jx17 | pvp | 5 | 0 | 1 | 4 | 0 | 5 | 5 | 0 | 4 | 1 | 4 | 1 | 2 | 3 | 3 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 4 | 3 | 4 | 1 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 3 | 4 |
| jx18 | pve | 4 | 5 | 0 | 1 | 0 | 5 | 5 | 0 | 3 | 1 | 4 | 2 | 2 | 1 | 1 | 2 | 3 | 0 | 0 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 2 | 2 | 2 | 0 | 2 | 0 | 1 | 0 | 2 | 0 | 1 | 2 | 2 |
| jx18 | pvp | 4 | 5 | 2 | 3 | 0 | 5 | 5 | 0 | 3 | 1 | 5 | 1 | 2 | 4 | 4 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 5 | 3 | 4 | 1 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 4 | 4 |
| jx23 | pve | 0 | 0 | 5 | 2 | 1 | 5 | 0 | 5 | 3 | 1 | 5 | 0 | 2 | 0 | 0 | 2 | 3 | 1 | 2 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 1 | 3 | 1 | 2 | 0 | 2 | 2 | 3 | 1 | 2 | 0 | 1 | 2 | 1 |
| jx23 | pvp | 0 | 0 | 5 | 3 | 1 | 5 | 0 | 5 | 3 | 1 | 5 | 0 | 2 | 2 | 1 | 3 | 4 | 1 | 2 | 2 | 2 | 4 | 4 | 3 | 1 | 5 | 2 | 5 | 2 | 4 | 1 | 1 | 1 | 2 | 1 | 0 | 1 | 0 | 4 | 3 |
| jx32 | pve | 5 | 1 | 0 | 3 | 0 | 5 | 5 | 0 | 5 | 1 | 1 | 2 | 1 | 1 | 1 | 2 | 3 | 0 | 0 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 2 | 2 | 2 | 2 | 2 | 0 | 1 | 0 | 2 | 0 | 1 | 2 | 2 |
| jx32 | pvp | 5 | 1 | 0 | 5 | 0 | 5 | 5 | 0 | 5 | 1 | 2 | 1 | 1 | 3 | 3 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 3 | 4 | 2 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 3 | 4 |
| jx25 | pve | 5 | 0 | 0 | 2 | 1 | 5 | 5 | 0 | 4 | 1 | 4 | 1 | 1 | 0 | 0 | 2 | 3 | 0 | 0 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 2 | 1 | 2 | 2 | 2 | 0 | 0 | 0 | 1 | 0 | 1 | 2 | 1 |
| jx25 | pvp | 5 | 0 | 0 | 4 | 1 | 5 | 5 | 0 | 4 | 1 | 4 | 1 | 1 | 2 | 1 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 4 | 2 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 3 | 3 |
| jx26 | pve | 5 | 3 | 0 | 1 | 0 | 5 | 5 | 0 | 5 | 1 | 3 | 4 | 1 | 0 | 0 | 2 | 3 | 0 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 1 | 1 | 3 | 2 | 2 | 0 | 2 | 1 | 2 | 1 | 2 | 0 | 1 | 2 | 2 |
| jx26 | pvp | 5 | 3 | 0 | 3 | 0 | 5 | 5 | 0 | 5 | 1 | 3 | 3 | 1 | 2 | 2 | 3 | 4 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 5 | 3 | 4 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 0 | 3 | 4 |
| jx27 | pve | 0 | 5 | 2 | 2 | 0 | 5 | 0 | 3 | 2 | 1 | 4 | 0 | 1 | 0 | 0 | 3 | 3 | 0 | 1 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 1 | 3 | 1 | 2 | 1 | 2 | 1 | 1 | 0 | 2 | 2 | 1 |
| jx27 | pvp | 0 | 5 | 2 | 4 | 0 | 5 | 0 | 3 | 2 | 1 | 4 | 0 | 1 | 2 | 1 | 4 | 5 | 0 | 1 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 2 | 5 | 1 | 1 | 0 | 1 | 0 | 0 | 1 | 0 | 4 | 3 |
| jx29 | pve | 5 | 3 | 0 | 1 | 0 | 5 | 5 | 0 | 3 | 1 | 1 | 2 | 2 | 0 | 0 | 3 | 3 | 0 | 0 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 0 | 1 | 0 | 2 | 0 | 2 | 2 | 2 |
| jx29 | pvp | 5 | 4 | 0 | 3 | 0 | 5 | 5 | 0 | 3 | 1 | 2 | 1 | 3 | 2 | 2 | 4 | 5 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 3 | 5 | 1 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 3 | 4 |
| jx30 | pve | 2 | 0 | 0 | 3 | 5 | 5 | 4 | 0 | 2 | 1 | 4 | 0 | 2 | 1 | 1 | 3 | 3 | 0 | 0 | 2 | 2 | 3 | 3 | 3 | 1 | 1 | 1 | 2 | 2 | 3 | 1 | 2 | 0 | 1 | 0 | 2 | 0 | 2 | 2 | 2 |
| jx30 | pvp | 2 | 0 | 0 | 4 | 5 | 5 | 4 | 0 | 2 | 1 | 4 | 0 | 2 | 3 | 3 | 3 | 4 | 0 | 0 | 2 | 2 | 4 | 4 | 3 | 1 | 4 | 2 | 4 | 3 | 4 | 1 | 1 | 0 | 0 | 0 | 0 | 1 | 0 | 3 | 4 |

Ghi chú cho các ô dễ gây tranh cãi:

1. **`allPot5` bằng 5 ở mọi nhánh.** Một dòng Tất cả thuộc tính +x luôn hơn dòng tiềm năng chính +x (cùng con số, thêm bốn tiềm năng kia), nên nó không thể kém dòng tiềm năng chính. Khi chuẩn hóa trị số cần dùng dải riêng của dòng (trang sức 3–21, cố định 2–35), không dùng dải của dòng tiềm năng (17–20 ở cấp 7).
2. **Tiềm năng lệch bảng hệ phái** (Đường Môn `phanxa` 2, Cầm `phanxa` 5 và `noinang` 3, Nhậm Hiệp `cambien` 3, Kiếm Tôn `phanxa` 1, Trận Binh `cambien` 0, Vũ Tiên `coluc` 5): theo dữ liệu chiêu, xem mục 2.6. Nếu chủ dự án muốn bot chọn đồ theo bảng hệ phái (để khớp `BranchDef.Main/Sub` và cảm giác của người chơi cũ) thì đổi các ô này, nhưng bot sẽ yếu hơn.
3. **Tục Gia `thechat` khi PK là 5, `coluc` là 4**: Gân cốt vừa là máu, điểm phòng vừa là Kim Chung Tráo, và bản PK chuẩn là "Gân chính, Sức phụ" [CN B2]; khi luyện quái thì Sức mạnh lên 5 vì quái thường không làm Tục Gia chết.
4. **`pen`, `defdown` khi luyện quái là 0–1** vì quái thường cấp 50+ không có điểm phòng; chỉ nhánh nhiều nhịp được 1 cho phần trùm. Khi PK, nhánh nhiều nhịp được 3–4, nhánh đòn to 1–2 (mục 2.2). Nếu game đổi giảm phòng sang đánh vào tỉ lệ phòng như JX2 thì tăng các ô PK này thêm 1–2 bậc.
5. **`res` bằng 3 ở cả hai chế độ** vì trong game kháng trên đồ thường là phần trăm giảm sát thương theo hệ, áp cả với quái. Theo JX2 (điểm thủ ngũ hành) thì `res` khi luyện quái phải là 0 và khi PK khoảng 2.
6. **`crit` bằng 1 ở mọi nhánh** vì đòn bạo kích chỉ ×1,1. Nếu game tách "Xác suất sát thương tối đa" khỏi `crit` (mục 2.4) thì dòng đó nên có trọng số riêng 2–3 với nhánh theo lực đánh.
7. **`haste` thấp ở hầu hết nhánh** vì chỉ ăn đòn thường; Trận Binh, Tĩnh Y được 3–4 nhờ đòn thường thay thế. Cung được 1–2 dù cộng đồng hay nhắc "tốc", vì tâm pháp Cung đã cho 35% tốc đánh.
8. **`burst` của Cầm, Vũ Tiên là 1–2** vì khúc đàn, vũ đạo tấu, múa cố định sau 0,5 giây ra chiêu; Kiếm Tôn 1–2 vì hồi chiêu quyết định nhịp.
9. **`tierP` của Cầm khi PK là 5**: trong game đây là dòng duy nhất tăng "ra chữ" của khúc đàn. Nhậm Hiệp 4 vì xác suất tầng gốc chỉ 1% còn tầng nhân 2.
10. **Dòng nội lực** (`mp`, `mpP`, `manaCost`, `manaLeech`, `mpRegP`) cao ở Đạo Gia, Thiền vì khiên nội lực (Vô Ngã, Tu Tâm Pháp), vừa ở nhánh tốn nội lực nặng (Thiên Sư, Phật Gia, Cổ Sư), 0 ở nhánh chiêu không tốn nội lực (Võ Tông, Thánh Chiến). Nhóm Sĩ có nội lực rất ít (1 mỗi cấp, 1 mỗi điểm Nội công) nhưng chiêu cũng tốn ít, nên không cần dòng nội lực.
11. **`accR` bằng 0 khi luyện quái, 1 khi PK** (người chơi đánh quái luôn trúng; đánh người chơi đã trúng ít nhất 95%). **`dodgeR` bằng 1–2 khi luyện quái, 0 khi PK.**
12. **`pdefP`, `mdefP`** là tỉ lệ phòng trong game (trần 95%, rất mạnh) nhưng gần như chỉ xuất hiện ở đồ cố định hay ở phần âm của dòng đánh đổi; bot phải xử lý trị số âm.
13. **`thorns`** trong game phản mọi loại sát thương (JX2 chỉ ngoại công), nên nhánh tiền tuyến (Tục Gia, Tĩnh Y, Thánh Chiến, Kiếm Tôn, Võ Tông) được 2.
14. **`ccRes`** trong game gộp mọi loại kháng khống chế, trần 70%; ở JX2 mỗi loại là một dòng riêng và 100% là miễn hẳn. Khi PK, nhánh nào sợ loại nào thì người chơi JX2 chọn đúng loại đó (Võ Tông tránh choáng và đánh lui [CN B4], Thương tránh định thân và đánh ngã [CN 2009]); game chưa cần phân biệt.

---

## Phụ lục B. Đặc tính nhánh

Cột "chiêu hay đòn thường" là phần sát thương ước theo mô hình mục 0.4 khi đánh liên tục một mục tiêu [Đ]. Cột "tiềm năng chính → phụ" ghi bảng hệ phái của game (`BranchDef`, theo bảng chủ dự án ngày 24/12/2026) trước, rồi thứ tự theo dữ liệu chiêu khi khác.

| id | dmg | tầm | chiêu hay đòn thường | đa đoạn | độc/dot | khống chế | phụ thuộc mốc tốc xuất chiêu | tiềm năng chính → phụ |
|---|---|---|---|---|---|---|---|---|
| votong | noi | cận | chiêu khoảng 95% (chuỗi quyền cước hồi 0,05 giây theo tụ khí); đòn thường thay thế Thất Bảo Quyền Pháp khi tụ khí | có (Vi Đà 5, Văn Thù 5, Vô Ảnh 9 nhịp; Đại Tu Di một nhát lớn) | không | vừa (định thân 10–25% ở bốn chiêu đầu chuỗi) | sống còn: chiêu 8–12 khung, mốc 10–12% rồi 21–26% | Nội công → Thân pháp; dữ liệu: Nội công → Gân cốt |
| jx2 | ngoai | cận–trung (đao 1,6 ô, côn 5 ô) | chiêu khoảng 95% | không | không | vừa (Xả Thân, Đạt Ma 30%, Kim Cang Phục Ma Khuyên choáng) | vừa–cao: chiêu 18 khung, mốc 13%, 21% | Gân cốt → Sức mạnh; dữ liệu: Sức mạnh (sát thương), Gân cốt (sống, Kim Chung Tráo) |
| jx3 | noi | xa | chiêu khoảng 95% (Phục Hổ hồi 0,05 giây) | ít (Phục Hổ, Cà Sa 2 nhịp) | không | cao (Sư Tử Hống choáng 75%, Bất Động định, Phá Ma Chú chậm 50%) | cao: Phục Hổ 17 khung, mốc 14%, 22%; Đà Lôi, Đại Lực tuyến tính; tự có tới 10% | Nội công → Gân cốt = Linh hoạt; dữ liệu: Nội công → Gân cốt, Thân pháp tới 200 |
| daogia | noi | xa | chiêu khoảng 100% | có (Thần Môn 11, Thiên Thanh 8, Huyền Võ 20 nhịp; Tích Dương một nhát) | không | vừa (Triền Mộng chậm 80%, Lạc Sương chậm đòn 60%, Vô Hình choáng) | rất cao, tuyến tính (Tích Dương 55, Thái Ất 68 khung); tự có tới 20% theo Thân pháp | Nội công → Linh hoạt, Gân cốt; dữ liệu: Nội công → Thân pháp (tới 400) → Gân cốt |
| jx15 | ngoai | cận (Thiếu Dương 7 ô) | chiêu khoảng 85%, đòn thường thay thế Thái Ất Bút Pháp khoảng 15% | có (Thất Tinh 7, Thượng Thanh 5) | không | vừa (Quân Tử định 3 giây; tầng chiêu choáng 3–10 giây) | vừa–cao: Thất Tinh 14 khung (mốc 17%, 28%); Bắc Đẩu trận tự có 15% | Linh hoạt → Thân pháp, Sức mạnh; dữ liệu khớp (Sức mạnh ngang Thân pháp) |
| jx8 | noi | xa | chiêu khoảng 55% (Ngọc Nữ), đòn thường khoảng 45%; vai trò hồi máu, tăng sức | không | không | thấp (Ngọc Nữ đánh lùi) | vừa: Ngọc Nữ 17 khung; Liên Hoa tự có 30% + 0,05% mỗi Gân | Nội công → Gân cốt; khớp |
| jx9 | noi | xa (khúc 4 ô, yếu quyết mở rộng) | khúc đàn khoảng 85%, đòn thường tầm 7 ô lấp chỗ | có (khúc 15–30 đợt) | ít (Nguyệt Thực mất máu khi mục tiêu ra chiêu) | cao (ra chữ: ngủ, loạn, định, choáng 4–5 giây) | rất thấp (khúc 9 khung rồi tấu cố định) | Nội công → Thân pháp; dữ liệu: Thân pháp → Nội công; cộng đồng CN: Linh hoạt + Nội công |
| jx6 | ngoai | xa | chiêu khoảng 90%, đòn thường phi tiêu lấp chỗ | có (Truy Tâm 3, Bạo Vũ 4, Mãn Thiên 12) | có (bẫy độc; Tỏa Mệnh cấm thuốc) | vừa (bẫy choáng Câu Hồn, Đoạt Phách) | cao: Truy Tâm 18, Bạo Vũ 27, bẫy 19 khung | Thân pháp → Sức mạnh, Nội công; dữ liệu: Sức mạnh → Thân pháp (bẫy) |
| jx31 | ngoai | cận | chiêu khoảng 95% (hồi 1–2 giây) | ít (Thê Phong 2, Yên Vũ 6) | có (chảy máu 3 giây theo lực đánh) | vừa (Bích Lạc, Kinh Hồng choáng 1 giây; Linh Tê chậm 85%) | thấp–vừa: chiêu 12 khung nhưng hồi chiêu quyết định | Linh hoạt → Sức mạnh; dữ liệu: Sức mạnh → Linh hoạt (tới 250) |
| jx20 | ngoai | xa | chiêu, thú, độc khoảng 60%; đòn thường lấp chỗ (tâm pháp tốc đánh 45%) | có (Vạn Độc 6) | cao (Thi Độc vùng 15 giây, Tà Độc Công 300 giây) | vừa (Thi Bộc choáng 2 giây, Thi Độc chậm 40%) | thấp | Thân pháp → Sức mạnh; khớp; bản trâu Thân pháp → Gân cốt 225 → Sức mạnh |
| jx21 | noi | xa | chiêu và độc 100% | có (Cuồng Phong 6) | rất cao (bốn cổ duy trì 60–90 giây, chảy máu) | vừa (Tâm Cổ nguyền choáng, ngủ, định ngẫu nhiên) | thấp–vừa | Linh hoạt → Nội công; khớp |
| jx11 | ngoai | cận | chiêu khoảng 85%, đòn thường thay thế Thông Tý Quyền khoảng 15% (tốc đánh tâm pháp 75%) | không (đòn lớn một nhát) | không | cao (Bá Vương, Lục Hợp choáng; Tỏa Hầu định 50%; Túy Quyền phong khinh công) | vừa: chiêu 18 khung | Sức mạnh → Gân cốt; khớp |
| jx12 | ngoai | trung (5 ô) | chiêu khoảng 100% | có (Khu Xà 3, Đả Cẩu 5) | không | thấp (Diệu Thủ chậm; Bá Vương Tạ Giáp phá giáp) | cao: Khu Xà 15 khung (mốc 8%, 16%, 26%) | Thân pháp → Linh hoạt, Sức mạnh; khớp |
| jx17 | ngoai | trung (5–7 ô, trên ngựa) | chiêu khoảng 100% | có (Phá Phong 6, Thiên Hành 5) | ít (tầng Bích Nguyệt) | vừa (Ngự Mã chậm 80%, Bích Nguyệt chậm 40%) | vừa–cao: Đảo Hải 13, Bôn Lang 16, Phá Phong 36 khung | Sức mạnh → Gân cốt; khớp |
| jx18 | ngoai | xa | chiêu khoảng 95% | có (Liên Xạ 3–7 mũi) | ít (Chánh Khí Tiễn, với quái gấp 3–4) | vừa (Triền Vân chậm theo Nội công, Toái Kim choáng 0,5 giây) | cao: Liên Xạ 14 khung (mốc 8%, 17%, 28%), Toái Kim 48 khung hồi 0,05 giây | Thân pháp → Sức mạnh, Nội công; dữ liệu: Thân pháp → Sức mạnh; cộng đồng: Thân pháp + Gân cốt hay Thân pháp + Nội công |
| jx23 | noi | xa | chiêu 100% | ít (Ngũ Lôi 7 đợt, Cuồng Lôi 3) | ít (Oanh Lôi đốt 5 giây) | vừa (Băng Phong chậm đòn 60%, Oanh Lôi chậm 80%, Cuồng Lôi định 10%) | rất cao, tuyến tính (Thiên Lôi 36, Bạo Lôi 112 khung) | Nội công → Linh hoạt = Gân cốt; dữ liệu: Nội công → Gân cốt |
| jx32 | ngoai | trung (4 ô) | chiêu khoảng 75%, đòn thường khoảng 25% (hồi chiêu dài) | có (vùng Đoạn Thủy 10, Hồi Phong 15 đợt; Tàn Vân 4 nhịp) | không | thấp (Thiên Phong Trụy định; Kiếm Thủ Không Minh giảm công đối thủ theo Gân cốt) | thấp (hồi 5–40 giây quyết định) | Thân pháp → Gân cốt; dữ liệu: Sức mạnh → Gân cốt |
| jx25 | ngoai | trung | chiêu khoảng 100% | ít (Liệt Dượng 2, Chích Phong 5) | ít (Thiên Kiếp Phần đốt) | cao (Dương Viêm choáng 3 giây, Cuồng Diễm định, Liệt Dượng chậm 45%) | vừa: chiêu 18–24 khung | Sức mạnh → Gân cốt; khớp |
| jx26 | ngoai | trung–xa (trận 5 ô, đòn thường 7 ô) | trận và Ngũ Linh khoảng 70%, đòn thường thay thế Quang Minh Bút Pháp khoảng 30% | có (trận 5–15 đợt) | không | vừa (Phong Binh choáng và câm, Thổ Lao chậm 55%) | thấp–vừa: trận 18 khung hồi 15 giây, Ngũ Linh 72 khung tuyến tính | Linh hoạt → Thân pháp; dữ liệu: Sức mạnh → Thân pháp (tốc đánh) |
| jx27 | noi | cận | chiêu 100% | ít (Đoạn Cốt 3) | có (chảy máu, Hủ Thương, Truy Hồn % máu) | vừa (Hàn Huyết choáng và câm) | cao nhưng phần lớn tự có: Đoạn Cốt 24 khung; tâm pháp tới 20%, ấn Ngưng Huyết +20% | Thân pháp → Nội công; dữ liệu: Thân pháp → Nội công ≈ Gân cốt |
| jx29 | ngoai | đòn thường cận, vũ đạo 7 ô | vũ đạo khoảng 80%, đòn thường khoảng 20% | có (vũ đạo 5–20 đợt) | không | cao (Mộng Xà choáng 40–100%, Điệp Oán chậm 80%, Linh Miêu giảm chính xác) | rất thấp (vũ đạo 9 khung rồi múa cố định) | Thân pháp → Sức mạnh; dữ liệu: Sức mạnh → Thân pháp (nguyền) |
| jx30 | ngoai | đòn thường cận, chiêu 7 ô | chiêu 100% | có (Lạc Hoa 7, Bách Điệp 6) | có (Tỏa Tâm theo Gân cốt, Đào Hoa Chương) | vừa (Bách Hoa Tâm Kinh choáng 65%, tầng Ngọc Long định hay choáng) | vừa–cao: Lạc Hoa 18 khung (mốc 13%, 21%, 29%), Ngọc Long 36 | Linh hoạt → Gân cốt; khớp, Gân cốt còn là nguồn sát thương độc |

---

## Chưa chắc, cần đo hay cần chủ dự án quyết

- Mô hình mục 0.4 bỏ qua thú triệu hồi (Tà Hiệp, Linh Nữ), sát khí, trấn phái, giới hạn tụ khí của Võ Tông và thời gian ngồi tấu của Cầm, nên tỉ lệ của các nhánh này kém chắc hơn; nên kiểm bằng ArenaRun hay sim khi agent chính dựng mô hình sát thương thật.
- Engine cộng hay đè dòng kích hoạt cùng loại từ nhiều món chưa rõ (A1 mục 4.1); trọng số `defdown`, `proc` giả định game gộp cộng dồn như hiện tại.
- Sáu chỗ lệch giữa dữ liệu chiêu và bảng hệ phái (Đường Môn, Cầm, Trận Binh, Kiếm Tôn, Vũ Tiên, Nhậm Hiệp) cần chủ dự án chọn: bot theo dữ liệu chiêu để mạnh, hay theo bảng hệ phái để giống người chơi cũ.
- Tám nhánh không có bài cộng điểm hay chọn đồ nào: Nhậm Hiệp, Kiếm Tôn, Thiên Sư, Thánh Chiến, Trận Binh, Huyết Nhân, Vũ Tiên, Linh Nữ. Sáu nhánh trong số đó có một đoạn mô tả lối đánh ở [CN 2009], còn Nhậm Hiệp và Kiếm Tôn không có gì; trọng số của cả tám là [Đ] từ dữ liệu chiêu.
- Mốc khung của tốc xuất chiêu ở JX2 vẫn là [Đ] theo công thức JX1 (A1 mục 3.1), và câu "thi triển 34 với 35 khác một nhịp ra Bạo Vũ" chưa khớp.
