# Nuôi đội

Chủ dự án đề xuất ngày 28/12/2026: người chơi tự nuôi 7 tới 15 nhân vật phụ, chuyển đồ cho, đánh cùng, đưa tài nguyên, rồi dùng chúng đi auto truy nã, buff chiến trường, đi Tàng Kiếm và các phó bản. Tài liệu này là bản thiết kế, chưa code. Phần đã chốt ghi ở mục 1, phần agent code tự quyết đánh dấu [Đ] và gom lại ở mục 11 để chủ dự án xem.

Bạn Đồng Hành của JX2 (`s/pet/` trong script server) là hệ thú đồng hành, khác hẳn tính năng này, nên Nuôi đội không có khuôn của server. Luật nào chạm tới hệ có sẵn (kinh nghiệm theo chênh cấp, lượt ngày, khóa đồ, ngựa) thì dùng đúng luật đang có của game.

## 1. Đã chốt

Các lựa chọn dưới đây chủ dự án chốt ngày 28/12/2026, phần lớn qua câu hỏi nhiều lựa chọn.

| Mục | Quyết định |
| --- | --- |
| Bắt đầu | Nhân vật phụ nhận ở cấp 10, đã chọn phái và nhánh. |
| Lên cấp | Chỉ khi đi cùng người chơi trong tổ đội hoặc khi được giao việc chạy nền. Nhân vật phụ không tự lên cấp. |
| Kinh nghiệm khi đi cùng | Mỗi con quái đội hạ, mỗi nhân vật phụ ở gần nhận kinh nghiệm như tự đánh con đó, có giảm khi chênh cấp nhiều theo luật JX2 (`XpJx2.GapK`). Người chơi không bị chia phần. |
| Số ô | 7 ô mở sẵn, ô 8 tới 15 mua thêm. |
| Dưỡng thành vòng đầu | Cấp, tiềm năng, chiêu, trang bị (mặc, tháo, cường hóa) và thú cưỡi. Mật tịch, kinh mạch, đá quý, Kim Xà, Văn Sức và các hệ khác làm ở vòng sau. |
| Việc hằng ngày | Mỗi nhân vật phụ có lượt riêng. Kinh nghiệm và đồ thuộc về chính nó, nhận đủ như người chơi. Tiền và linh thạch nó kiếm được chỉ về kho chung khoảng 30%. |
| Việc chạy nền | Chạy cả khi người chơi tắt game, mỗi nhân vật có trần số giờ mỗi ngày, kết quả theo xác suất từ lực chiến. |
| Đồ khóa | Đồ và tài nguyên bản khóa chuyển qua lại trong đội nuôi được, đã chuyển vẫn là bản khóa. |
| Giá ô | Ô 8 tới 15 mua bằng linh thạch thường (không dùng linh thạch khóa): 100, 150, 200, 300, 400, 500, 700, 1.000. |
| Chiến trường | Chỉ mang vào trận một nhân vật phụ là Nga Mi buff, như tổ đội chiến trường hiện nay. |
| Trần việc nền | Mỗi nhân vật phụ làm việc nền tối đa 8 giờ mỗi ngày. |
| Việc nền | Truy nã, đưa thư cho Dã Tẩu, việc sư môn, luyện công ở bãi hợp cấp. |
| Điều khiển | Nhân vật phụ là một người chơi ảo do bộ não bot điều khiển ở mọi nơi (đánh quái, PK, chiến trường, phó bản), như mọi người chơi ảo khác. Người chơi không điều khiển trực tiếp. |

Luật chung của dự án vẫn áp dụng: cơ chế chiêu, Yếu Quyết, ngựa, chết, mòn đồ chạy như nhau cho người chơi và nhân vật phụ.

## 2. Khái niệm

Mỗi nhân vật phụ là một nhân vật đầy đủ cùng lớp `Char` với nhân vật chính, lưu trong save của nhân vật chính. Dùng chung lớp `Char` để mọi hệ sẵn có (chỉ số, trang bị, chiêu, ngựa, bộ đếm lượt ngày trong `Mats`) chạy được trên nhân vật phụ mà không viết lại, và các hệ ở vòng sau chỉ cần mở giao diện. Phần nào của `Char` nhân vật phụ chưa dùng thì để trống.

Nhân vật phụ ở một trong bốn trạng thái: nghỉ (ở bảng Đội nuôi), đi cùng (đang trong tổ đội, hiện thân như đồng đội), làm việc nền (không hiện thân, tính ở tầng thế giới), và gục (đang chờ đứng dậy khi đi cùng). Một nhân vật chỉ ở một trạng thái mỗi lúc. Đang làm việc nền thì không mang theo được, muốn mang theo thì gọi về trước.

Bot thuê hiện có (dàn `Bots.ALL` và người chơi ảo giang hồ) vẫn giữ. Khi lập đội, game lấy nhân vật phụ đang nghỉ trước rồi mới lấy bot thuê cho đủ chỗ.

## 3. Luồng chiêu mộ

1. Người chơi đã bái sư thì mở được bảng Đội nuôi và có 7 ô.
2. Người chơi tới Sứ giả môn phái của phái muốn chọn rồi bấm "Chiêu mộ" trong hộp thoại [Đ]. Chiêu mộ ở Sứ giả khớp với việc bái sư của người chơi.
3. Chọn tên (không trùng tên nhân vật chính và các nhân vật phụ khác), giới tính, nhánh của phái đó, ngoại hình như màn tạo nhân vật.
4. Nhân vật phụ ra đời ở cấp 10 với đúng phần người chơi nhận khi bái sư: chiêu phái mở ở cấp 10, đồ nhập môn, tiềm năng cộng theo build mặc định của nhánh; nhân vật Dương Gia có chiến mã sơ cấp [Đ].
5. Chiêu mộ không mất phí [Đ]; giới hạn là số ô.
6. Mua ô 8 tới 15 ở bảng Đội nuôi bằng linh thạch thường, không dùng linh thạch khóa: 100, 150, 200, 300, 400, 500, 700, 1.000 linh thạch (chủ dự án chốt 28/12/2026).
7. Giải tán nhân vật phụ thì mất nhân vật đó vĩnh viễn, phải xác nhận hai lần; đồ đang mặc và hành trang của nó chuyển về hành trang người chơi, đầy thì không cho giải tán [Đ].

## 4. Luồng nuôi

**Đi cùng.** Bảng Đội nuôi có nút "Mang theo" và "Cho nghỉ"; lệnh chat `pt` và nút Lập đội lấy nhân vật phụ đang nghỉ trước. Tổ đội tối đa 8 người tính cả người chơi, nên mỗi lúc đi cùng nhiều nhất 7 nhân vật phụ. Hiện thân, đi theo, đánh, chọn chiêu dùng lại hệ đồng đội trong `Game.Party.cs`, khác ở chỗ nhân vật lấy từ save chứ không dựng mới mỗi lần.

**Kinh nghiệm.** Khi một con quái chết do người trong đội hạ, mỗi nhân vật phụ còn sống đi cùng trong bán kính chia kinh nghiệm nhận phần như tự hạ con đó: kinh nghiệm gốc của quái theo cấp quái (`World.MobXpKill`), nhân tinh anh, nhân chênh cấp theo cấp của chính nhân vật phụ (`XpJx2.GapK`), nhân phần trăm kinh nghiệm của nó. Người chơi giữ đúng phần của mình như hiện nay. Bán kính chia kinh nghiệm đề xuất 20 ô quanh con quái [Đ]. Kinh nghiệm từ nhiệm vụ, phần thưởng của người chơi không chia cho nhân vật phụ. Nhân vật phụ có thể vượt cấp nhân vật chính, không chặn [Đ].

**Chết.** Nhân vật phụ gục khi đi cùng thì nằm `Bots.REVIVE` giây rồi đứng dậy cạnh người chơi như đồng đội hiện nay. Mất kinh nghiệm khi chết thì theo đúng luật chết của người chơi ở cùng hoàn cảnh (đánh quái, PK) [Đ].

**Trang bị.** Mỗi nhân vật phụ có các ô trang bị như người chơi và hành trang riêng 30 ô [Đ]. Màn hành trang của nhân vật phụ cho kéo đồ qua lại với hành trang người chơi, ở bất cứ đâu [Đ]; đồ khóa vẫn chuyển được và vẫn khóa. Mặc đồ theo đúng `Chars.canEquip` (cấp, giới tính, phái của mẫu JX2). Đồ rơi khi đánh vẫn chỉ người chơi nhặt.

**Cường hóa.** Vòng đầu không có màn cường hóa riêng: người chơi chuyển món về hành trang của mình, cường hóa như thường bằng tài nguyên của mình, rồi chuyển lại [Đ]. Cách này không cần giao diện mới.

**Tiềm năng và chiêu.** Lên cấp thì nhân vật phụ nhận điểm tiềm năng và điểm chiêu như người chơi. Mặc định tự cộng theo build của nhánh và tự luyện chiêu chủ lực trước như đấu thủ lôi đài (`Chars.BuildFighter`). Bảng nhân vật của nhân vật phụ có công tắc "Tự cộng"; tắt đi thì người chơi tự cộng và tẩy điểm như nhân vật chính.

**Thú cưỡi.** Ngựa chuyển qua lại giữa người chơi và nhân vật phụ ở màn hành trang. Ngựa của nhân vật phụ mòn độ bền như ngựa người chơi. Nút "Sửa hết đồ đang mặc" ở Thợ rèn sửa đồ và cho ngựa ăn cả các nhân vật phụ đang đi cùng, tính tiền của người chơi [Đ]. Đồ của nhân vật phụ cũng mòn như đồ người chơi.

**Bình máu.** Nhân vật phụ đi cùng uống bình từ kho bình của người chơi theo cùng ngưỡng như đồng đội hiện nay; kho hết thì chỉ hồi chậm ngoài trận [Đ].

**Đưa tài nguyên.** Vòng đầu tài nguyên đưa cho nhân vật phụ là đồ (trang bị, ngựa, vật phẩm trong hành trang). Nhân vật phụ không có ví riêng: mọi việc tốn tiền cho nó (sửa đồ, cho ngựa ăn, cường hóa) trừ vào ví người chơi.

## 5. Luồng dùng

**Đánh quái, nhiệm vụ.** Đi cùng như mục 4. Bộ não đồng đội lo đánh, chọn chiêu, đi theo.

**Tàng Kiếm và phó bản đi đội.** Nhân vật phụ tính là người trong đội, mỗi người phải đủ cấp của mức như luật hiện có. Thưởng phó bản của nhân vật phụ (kinh nghiệm, đồ) vào chính nó theo luật chia của phó bản, tiền và linh thạch về ví người chơi 30% [Đ].

**Chiến trường.** Nga Mi đi theo buff (tổ đội chiến trường của chủ dự án 27/12/2026) lấy từ đội nuôi nếu có Nga Mi nhánh buff đang nghỉ, không thì lấy bot như hiện nay. Mỗi trận chỉ mang vào một nhân vật phụ là Nga Mi buff (chủ dự án chốt 28/12/2026).

**PK.** Nhân vật phụ đi cùng là người chơi ảo trong PK: bộ não PK chung (`PkMind`) điều khiển, có thể bị người chơi ảo Đồ sát tấn công và hạ như mọi người chơi ảo. Chế độ PK của nhân vật phụ theo chế độ của người chơi [Đ]. Trong thành, map phụ, phó bản không đánh nhau như luật hiện có.

## 6. Luồng giao việc chạy nền

**Việc giao được ở vòng N2.** Bốn việc (chủ dự án chốt 28/12/2026):
- truy nã;
- đưa thư cho Dã Tẩu;
- việc sư môn;
- luyện công ở bãi hợp cấp.

Ba việc đầu dùng lượt ngày riêng của từng nhân vật phụ, nằm trong `Mats` của chính nó với đúng khóa của nhân vật chính (`Economy.K_BOUNTY_*`, khóa của Đưa thư, sư môn).

**Trần giờ.** Mỗi nhân vật phụ làm việc nền tối đa 8 giờ mỗi ngày theo GMT+7 (chủ dự án chốt 28/12/2026). Giờ được tính cả khi người chơi tắt game: lúc mở game, game tính bù khoảng vắng mặt theo đồng hồ thật như tầng thế giới giang hồ (`GhCatch`), có trần bù như phần chạy bù hiện có.

**Kết quả.** Mỗi lượt việc thành công hay thất bại theo xác suất từ lực chiến của nhân vật phụ so với độ khó của việc (cấp quái, cấp mục tiêu truy nã). Thành công thì nhận thưởng đúng bảng thưởng của việc đó tính theo cấp nhân vật phụ. Thất bại thì mất thời gian của lượt, có lúc gục và mất kinh nghiệm theo luật chết [Đ].

**Thưởng.**
- Kinh nghiệm và đồ vào chính nhân vật phụ. Đồ vào hành trang riêng của nó, đầy thì món thừa bán cho thương nhân và tiền tính như tiền kiếm được [Đ].
- Tiền, linh thạch, linh thạch khóa về ví người chơi 30%.
- Vật phẩm khác (hộp, nguyên liệu, rương) vào hành trang của nhân vật phụ.
- Việc nền của nhân vật phụ không cộng điểm năng động, không tính vào lượt ngày của người chơi [Đ].

**Báo kết quả.** Kết quả tự cộng, không cần bấm nhận. Bảng Đội nuôi có nhật ký từng nhân vật và chấm đỏ khi có kết quả mới. Mở game sau khi vắng mặt thì có một dòng tổng kết: "Trong lúc vắng mặt, đội nuôi đã ..." [Đ].

**Nhẹ máy.** Việc nền tính ở tầng thế giới mỗi lần xong một lượt việc, không hiện thân, không mô phỏng từng đòn, không tốn khung hình.

## 7. Giao diện

- **Bảng Đội nuôi:**
  - Mỗi ô có chân dung, tên, phái và nhánh, cấp, lực chiến, trạng thái (nghỉ, đi cùng, việc đang làm và giờ còn lại), giờ việc nền đã dùng hôm nay.
  - Ô trống có nút Chiêu mộ (chỉ đường tới Sứ giả môn phái), ô chưa mở có nút Mua ô.
- **Màn một nhân vật phụ:**
  - Bảng nhân vật dùng lại bảng Nhân vật ở chế độ xem nhân vật phụ, gồm tiềm năng, chiêu, công tắc Tự cộng.
  - Hành trang kéo đồ qua lại với hành trang người chơi.
  - Các nút Mang theo, Cho nghỉ, Giao việc, Gọi về, Giải tán; thêm nhật ký việc nền.
- **Khung tổ đội trên HUD:** như hiện nay, nhân vật phụ có dấu nhỏ phân biệt với bot thuê.
- **Icon HUD, tên bảng, câu dẫn:** do agent thiết kế làm theo prompt (`docs/thiet-ke/giao-dien/prompt-nuoi-doi.md`, viết khi bắt đầu vòng N1).

## 8. Kỹ thuật

- Save: thêm `Char.Doi` (danh sách `Char` của nhân vật phụ) và `Char.DoiSlots` (số ô đã mua), tăng `SAVE_V` từ 26 lên 27; migrate gán danh sách rỗng; `FixDoi` bỏ phần tử dị dạng mà không ném lỗi; thêm trường hợp vào test save. Nhân vật phụ mới chừng 5 tới 15 KB JSON, 15 người dưới 250 KB, xa trần 1,9 MB của Worker đồng bộ save.
- Đi cùng: một biến thể của `AddAlly` nhận `Char` đã lưu thay vì `BotChar`; lên cấp thì tính lại chỉ số và bộ chiêu. Đồng đội hiện thân giữ con trỏ tới `Char` trong save để kinh nghiệm, độ bền ghi thẳng vào save.
- Ngẫu nhiên: RNG riêng cho việc nền và chiêu mộ, không đụng chuỗi ngẫu nhiên của chiến đấu.
- Sim: nhân vật sim không có nhân vật phụ nên mốc sim không đổi. Auto của người chơi không tự chiêu mộ, không tự giao việc, không tự mua ô; lập đội của auto lấy nhân vật phụ đang nghỉ trước như người chơi [Đ].
- Test: chiêu mộ (cấp 10, phái, nhánh, đồ nhập môn), kinh nghiệm theo chênh cấp khi đi cùng, người chơi không bị chia, chuyển đồ khóa, lượt ngày riêng, trần giờ, chạy bù khi vắng mặt, thưởng 30%, migrate save.

## 9. Lộ trình

| Vòng | Làm |
| --- | --- |
| N1 | Lưu và migrate, chiêu mộ ở Sứ giả, mua ô, bảng Đội nuôi cơ bản, mang theo thay bot thuê, kinh nghiệm theo chênh cấp, chết và đứng dậy, chuyển đồ, tiềm năng và chiêu (tự cộng hay cộng tay), prompt cho agent thiết kế |
| N2 | Giao việc chạy nền (truy nã, đưa thư, sư môn, luyện công), chạy bù khi vắng mặt, trần giờ, thưởng 30%, nhật ký và tổng kết |
| N3 | Dùng ở Tàng Kiếm, phó bản, chiến trường (Nga Mi buff từ đội nuôi), PK bằng bộ não chung; thú cưỡi, sửa đồ và cho ngựa ăn cả đội, bình từ kho chung |
| N4 | Các hệ dưỡng thành còn lại: mật tịch, kinh mạch, đá quý, Kim Xà, Văn Sức, thời trang |

Mỗi vòng ra bản chạy được, test qua là push; không chạy sim 64.

## 10. Ảnh hưởng tới hệ có sẵn

- **Kinh tế.** 15 nhân vật nhận đủ thưởng hằng ngày gấp 15 lần thu nhập. Luật 30% tiền và linh thạch cùng trần 8 giờ mỗi ngày là hai van giữ nhịp. Kinh nghiệm và đồ của nhân vật phụ không về nhân vật chính nên không làm nhanh tiến độ của nhân vật chính.
- **Tổ đội hiện có.** Đồng đội bot thuê không lưu và người chơi không bị chia kinh nghiệm, giữ nguyên.
- **Tổ đội chiến trường.** Lỗi không tìm được Nga Mi buff (28/12/2026) đã có bản sửa tạm (c282a57b); Nuôi đội thay hẳn ở vòng N3.

## 11. Chưa chốt và các chỗ [Đ]

Chờ chủ dự án chốt:
- tên hiển thị của tính năng và bảng (tạm gọi "Đội nuôi"), icon HUD, câu dẫn ở Sứ giả: chờ agent thiết kế.

Agent code tự quyết [Đ], chủ dự án xem khi tiện:
- chiêu mộ ở Sứ giả môn phái, không mất phí;
- giải tán phải xác nhận hai lần, đồ về hành trang người chơi;
- bán kính chia kinh nghiệm 20 ô, không chặn nhân vật phụ vượt cấp nhân vật chính;
- mất kinh nghiệm khi chết theo luật của người chơi;
- hành trang riêng 30 ô, chuyển đồ ở bất cứ đâu;
- cường hóa qua hành trang người chơi;
- bình dùng kho chung;
- Sửa hết đồ ở Thợ rèn gồm cả đội;
- chế độ PK theo người chơi;
- việc nền không cộng năng động;
- đồ thừa khi hành trang đầy tự bán;
- auto lấy nhân vật phụ khi lập đội nhưng không tự chiêu mộ hay giao việc.
