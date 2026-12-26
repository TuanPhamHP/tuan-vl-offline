# Hội thoại giang hồ: lore phái, quan hệ phái, tính cách bot, kho câu

Chủ dự án giao ngày 26/12/2026: "các bot nói chuyện chẳng ăn nhập gì, mỗi người một kiểu. nên thiết kế thật nhiều các câu / đoạn hội thoại hài hước, cay cú, 'chọc chó' và cả các lore của các phái cũng như quan hệ giữa các phái (thân quen, thù địch, cà khịa nhau) phần này rẻ mà hiệu quả giải trí rất cao".

Tài liệu này là bản đầu, chờ chủ dự án duyệt (mục 7). Đọc cùng [giang-ho.md](giang-ho.md) (100 bot, kênh chat, giọng bỗ bã đã duyệt ngày 23/12/2026). Kho câu ở mục 6 là nguồn dữ liệu của game: `python3 -I Tools/GiangHo/gen_thoai.py` đọc mục đó và sinh `Assets/Game/Core/Data/GiangHoThoaiGen.cs`, nên sửa câu thì sửa ở đây rồi chạy lại lệnh.

## 1. Vì sao hội thoại đang rời rạc

Đọc `Core/Data/GiangHoTalk.cs` và `Core/Sim/Game.GiangHo.cs` (bản trước 26/12/2026) thì thấy tám chỗ làm kênh chat như một đám người nói một mình:

1. **Không có chủ đề kênh.** Mỗi lần kênh Thế giới cần một câu, `GhTalkWorld` chọn lại người nói theo độ hài hước rồi bốc tình huống độc lập (chém gió 45%, khoe, than, boss, hỏi hoặc tuyển). Câu sau không biết câu trước nói gì, nên vừa có người than đập đồ tạch thì câu kế là "nay mưa, ở nhà cày cả ngày".
2. **Kho câu chung cho mọi bot.** Tính cách chỉ là năm con số (hiếu chiến, hài hước, cay cú, buôn bán, chăm cày) đổi xác suất chửi thề, đuôi câu và biểu cảm. Cùng một bot lúc xưng "tôi" lúc "em", cấp 90 vẫn nói "em mới chơi, phái nào dễ chơi nhất ạ".
3. **Lời đáp theo nhãn chung.** `REPLY_OF` nối mọi câu chém gió với nhóm "dap" ("chuẩn", "ai hỏi", "xàm") bất kể câu gốc nói gì; câu hỏi đường được đáp bằng cả nhóm "chi", nên hỏi đường đi Tàng Kiếm có thể nhận "cộng hết vào tiềm năng chính đi em".
4. **Mỗi câu chỉ có một lượt đáp.** 55% câu có người đáp, nhưng lời đáp không bao giờ được đáp tiếp, trừ chuỗi cãi nhau.
5. **Cãi nhau không dính gì tới chuyện đang cãi.** Chuỗi cãi dùng chung mười bốn câu ("ra đây solo", "trẻ trâu à", "cãi cùn") cho mọi chủ đề.
6. **Phái chỉ là chỗ điền tên.** `{sect}`, `{sect2}` bốc ngẫu nhiên, không có lore, không có quan hệ phái, nên câu "{sect2} yếu như sên ae ạ" có thể do chính đệ tử phái đó nói.
7. **Không có đoạn hội thoại dựng sẵn.** Mọi câu là câu lẻ, nên không bao giờ có một màn mở chuyện, đối đáp, câu chốt.
8. **Sự kiện thật chỉ chạm một lượt, giờ giấc không ảnh hưởng.** Người chơi tạch +12 thì có một bot chúc hoặc cà khịa rồi kênh quay về câu ngẫu nhiên, không ai kể chuyện tạch của mình. Ba giờ sáng vẫn có "tan học rồi, cày thôi ae", boss thế giới đang ra mà không ai bàn.

## 2. Lore mười phái (theo Võ Lâm Truyền Kỳ 2)

Nguồn chính là cẩm nang môn phái của VNG (mã **[V]**, mục 8) và bài giới thiệu gốc của Kingsoft trên Sina năm 2005 (**[S1]**). Nhãn **[CT]** là lore chính thức, **[CĐ]** là chuyện cộng đồng người chơi hay nói, **[SĐ]** là suy đoán của agent để có chuyện mà cà khịa. Baidu Baike, Tieba và 52pk chặn truy cập khi tra, nên mảng chuyện cười của cộng đồng còn mỏng.

Những điều giữ cho khớp với game đang có:

- Tên phái, tên nhánh lấy đúng `Skills.SECTS` và `SkillsJx2.BRANCHES` (Nga Mi chứ không phải Nga My; Thiếu Lâm có Võ Tông, Tục Gia, Thiền Tăng; Đường Môn có Ám Khí, Nhậm Hiệp).
- Câu của bot không gọi tên chưởng môn hay sư phụ, vì NPC trong game dùng tên của dữ liệu JX2 và tài liệu cũ `the-gioi.md` (Huệ Quang, Thanh Hư, Tĩnh Nguyệt) lại khác; chỉ dùng nhân vật lịch sử đã có trong game là Dương Nghiệp và Xa Thái Quân (`WorldV2.cs`).
- Thiếu Lâm toàn nam, Nga Mi và Thúy Yên toàn nữ (đúng dàn bot ở `GiangHo.cs`), nên câu trêu hai phái nữ chỉ trêu vai trò (buff, múa), không trêu giới tính.
- Địa danh dùng tên map đang có: Tuyền Châu, Dương Châu, Biện Kinh, Thành Đô, Tương Dương, Đại Lý phủ, Phụng Tường phủ, Nhạn Môn Quan (chiến trường Tống Liêu), Quang Minh đỉnh, Điểm Thương sơn, Vân Mộng Trạch, Đào Hoa đảo.

**Bối cảnh chung.** [CT] Thời Bắc Tống, nhà Liêu chiếm mười sáu châu Yên Vân, các mảnh Sơn Hà Xã Tắc Đồ làm cả giang hồ lẫn nước Liêu tranh nhau [B][W]. Game có Tống Liêu đại chiến ở Nhạn Môn Quan, Thiên Môn Trận, Kiếm Đãng Yến Vân [V]. Bản JX2 bỏ Thiên Vương và Thiên Nhẫn của JX1, thêm Thiên Ba Dương Phủ và Minh Giáo [B].

### Thiếu Lâm

- Sơn môn ở Tung Sơn, được gọi là "Thái Sơn Bắc Đẩu" của võ lâm, có câu "thiên hạ công phu xuất Thiếu Lâm" [CT][V]. Chỉ nhận nam [V].
- Tôn chỉ "dùng võ cảm hóa": Tục Gia thề học võ để cứu người nên chiêu tấn công ít, thiên về thủ [CT][V]. Võ Tông đấm tay không, liên kích một mục tiêu, là "khắc tinh của chiến sĩ"; Thiền Tông (game gọi Thiền Tăng) dùng trượng, sát thương yếu nhưng hỗ trợ mạnh [CT][S1].
- Tính cách đệ tử trong câu bot: điềm đạm, hay niệm A Di Đà Phật, ăn chay, đứng trước đỡ đòn, nói chuyện kiểu dạy đời.
- Hay bị trêu: đầu trọc, ăn chay mà đánh mặn, sư mà cũng đi PK, Tục Gia đánh mãi quái không chết [CĐ][P].
- Biệt danh trong câu (`{biet}`): đầu trọc, sư Thiếu Lâm, chú tiểu.

### Võ Đang

- Sơn môn Võ Đang sơn, đạo Toàn Chân; câu "Bắc tôn Thiếu Lâm, Nam sùng Võ Đang" [CT][S1][W]. Đồng môn rất trọng tình nghĩa, được gọi là phái nội công mạnh nhất [CT][V].
- Đạo Gia dùng kiếm, đánh nội công nhiều hệ, theo bài giới thiệu gốc là lưu phái đòi thao tác cao nhất nhưng là điểm công mạnh nhất chiến trường [CT][S1]. Tục Gia dùng phán quan bút, liên kích, né, chí mạng [CT][V].
- Tính cách: thanh cao, nói chuyện đạo lý, "nhu thắng cương", hay vô lượng thiên tôn.
- Hay bị trêu: "đạo sĩ mũi trâu" (câu chửi đạo sĩ quen thuộc của truyện kiếm hiệp), Đạo Gia bị coi là mạnh quá đà, dân "bút" tự nhận là nhánh bị bỏ quên [CĐ][P].
- Biệt danh: đạo sĩ mũi trâu, đạo sĩ Võ Đang, thầy pháp.

### Nga Mi

- Phái do nữ nhân sáng lập, chỉ nhận nữ, chưởng môn thường là ni cô; bài gốc nói giang hồ vốn là thế giới của đàn ông mà Nga Mi vẫn giành được chỗ đứng [CT][S1].
- Phật Gia dùng kiếm, là "lưu phái duy nhất hồi máu và nội lực", "đội nào cũng không thể thiếu"; Tục Gia là cầm sư, dùng đàn, bùa chú diện rộng; tỉ lệ đỡ gạt đòn cao nhất [CT][S1][V].
- Tính cách: hiền, cứu người trước hỏi chuyện sau, nhưng bị chọc thì nhớ tên.
- Hay bị trêu: chỉ biết buff, không đánh tay đôi được, trong PK thường đi sau buff cho Cái Bang, Thiếu Lâm, Dương Gia [CĐ][I]; gamer gọi phái hồi máu là "vú em".
- Biệt danh: vú em Nga Mi, ni cô, hội buff máu.

### Đường Môn

- Gia tộc ở Đường gia bảo, đất Thục, danh hiệu "Võ Lâm đệ nhất môn" và "Thiên Thủ Như Lai" [CT][S1][V].
- Đứng trung lập: chính đạo võ lâm và đại nghĩa dân tộc đều vô nghĩa với họ, không kết giao chính phái mà cũng chẳng thèm đi với tà đạo, "lấy máu trả máu" [CT][S1][V].
- Ám Khí đặt bẫy, phóng châm; Nhậm Hiệp dùng song chủy, do một người từng bị phụ tình lập ra nên "trái tim sắc lạnh" [CT][V]. Nhậm Hiệp nổi tiếng "nhất kích tất sát", sát thương cao nhưng máu và thủ thấp [CĐ][VN1].
- Tính cách: lạnh, tính toán, làm ăn sòng phẳng, ghi thù vào sổ.
- Hay bị trêu: bắn lén, máu giấy, đứng xa ba mươi bước mới dám nói.
- Biệt danh: dân ném phi tiêu, Đường Môn bắn lén, thợ đặt bẫy.

### Ngũ Độc

- Gốc người Miêu ở Miêu Lĩnh, Tây Nam; phái "thần bí và tà ác", tiếng xấu khắp giang hồ, va chạm với các phái lẫn dân địa phương, trong giáo thì "trong ngoài nghi kỵ nhau" [CT][V][S2][N].
- Tà Hiệp dùng song đao, là phái duy nhất hồi sinh thi thể làm cương thi đánh trận; Cổ Sư dùng trảo, nuôi cổ trùng, được gọi là "vua tiêu hao" [CT][V][S2]. Người chơi từng kêu Cổ Sư "xưa nay vẫn vô địch" [CĐ][P].
- Tính cách: ma mãnh, đùa kiểu dọa ("tối nay trong chăn có quà"), thương cổ trùng như con.
- Hay bị trêu: nuôi sâu, đứng gần là ngứa, chơi bẩn, tà phái.
- Biệt danh: dân nuôi sâu, hội nuôi rắn, thầy cổ.

### Cái Bang

- "Thiên hạ đệ nhất bang", có ăn xin là có Cái Bang; có ăn thì cùng ăn, không giấu riêng; rất trọng nghĩa khí [CT][S1].
- Ngủ ở đâu cũng hồi máu nhanh hơn phái khác; ăn xin được kể là kỹ năng tiêu biểu, cạnh Giáng Long Thập Bát Chưởng và Đả Cẩu Bổng Pháp [CT][S1][V].
- Tĩnh Y dùng hộ uyển, là chủ lực; Ô Y dùng côn, lấy nhu thắng cương, chuyên quấy rối [CT][V].
- Tính cách: xuề xòa, nghĩa khí, tai mắt khắp nơi, hay xin cơm.
- Hay bị trêu: ăn mày mà mặc đồ xịn, ngủ giữa đường, đả cẩu bổng mà sợ chó. [SĐ] Tĩnh Y (áo sạch) và Ô Y (áo bẩn) cãi nhau là mô típ của truyện Kim Dung, JX2 không nói, nhưng hợp để làm chuyện đùa nội bộ.
- Biệt danh: ăn mày, hội cầm bát, bang ăn xin.

### Dương Gia (Thiên Ba Dương Phủ)

- Phủ của Dương Nghiệp, người chống Liêu, bên cửa Thiên Ba ở Biện Kinh; có Xa Thái Quân, Mục Quế Anh, Dương Bài Phong; tinh thần "tận trung báo quốc" [CT][Z][V].
- Cả hai nhánh đánh trên lưng ngựa: Thương Kỵ xông giữa trận địch không sợ hãi, Cung Kỵ "dù cung gỗ mục, tên tre mục, vẫn lấy đầu tướng giữa vạn quân" [CT][Z].
- Thời VLTK2 bị gọi là "con quái vật", câu cửa miệng "Dương Gia dùng để PK" [CĐ][G].
- Tính cách: kỷ luật, hô quân lệnh, ghét Liêu, nói chuyện như báo cáo.
- Hay bị trêu: xuống ngựa là như cá lên cạn, đi đánh con heo cũng hô báo quốc, ngựa chắn đường trong thành.
- Biệt danh: lính Dương phủ, kỵ binh, quân nhà Dương.

### Côn Lôn

- Ở Tây Vực, tổ sư không rõ tên; chưởng môn bất ngờ xuất hiện ở Đại Hội Võ Lâm thì giang hồ mới biết tới [CT][V]. Tôn chỉ "hàng yêu trừ ma, thay trời hành đạo", xuống núi vì ác ma bị phong ấn nghìn năm phá trận thoát ra [CT][K][V].
- Phái "không có minh hữu", các phái khác vừa đố kỵ vừa đề phòng [CT][V].
- Thiên Sư dùng bùa và kiếm, gọi gió sét, đạo Chính Nhất, đối lập với Toàn Chân của Võ Đang [CT][W]. Kiếm Tôn dùng linh kiếm, ra mặt khi có giặc ngoài, báo chí gọi là "người bảo hộ" chiến trường [CT][V][VN1].
- Tính cách: kiêu, ít nói, coi chuyện trừ ma là việc lớn, hơi quê khi xuống thành.
- Hay bị trêu: thầy cúng gọi sét, không có minh hữu là có lý do, ở xa quá xuống núi lạc đường.
- Biệt danh: thầy cúng gọi sét, đạo sĩ Côn Lôn, hội vẽ bùa.

### Minh Giáo

- Gốc Ma Ni giáo Ba Tư, giáo nghĩa "Thanh Tịnh, Quang Minh, Đại Lực, Trí Tuệ"; giáo chúng đủ hạng người, từ nông dân, tú tài đến lục lâm [CT][V].
- Bị triều đình và các phái coi là ma giáo và đàn áp; giáo chủ là Phương Lạp; bản thử nghiệm kể chuyện các đại phái định đánh Quang Minh Đỉnh để đoạt mảnh Sơn Hà Xã Tắc [CT][V][VN2]. Tổng đàn Quang Minh Đỉnh đặt ở núi Côn Lôn theo [V], nhưng bài 2009 ghi phía tây bắc Tuyền Châu [K]; game có map Quang Minh đỉnh (`jx508`).
- Thánh Chiến dùng trường đao, Huyết Nhân dùng trảo (càng ít máu càng mạnh trong game), Trận Binh dùng bút [CT][V]. Truyền thông gọi phái là "bá đạo" [VN3].
- Tính cách: ngang, tự hào "thánh hỏa", nghĩa khí với người nghèo, thích chọc chính phái.
- Hay bị trêu: ma giáo, đốt lửa cả ngày, Huyết Nhân thấy máu mình thì mạnh thấy máu người thì ngất.
- Biệt danh: ma giáo, hội đốt lửa, giáo đồ Minh Giáo.

### Thúy Yên

- Ở núi Điểm Thương, bên Nhĩ Hải, Vân Nam; do một Vũ Nương lập ra thời loạn An Lộc Sơn; nhị tổ chia hai nhánh Linh Nữ và Vũ Tiên, rồi đuổi hết nam đệ tử [CT][V].
- Cuối Đường bị các đại phái ép rời Trung Nguyên nên kết thù; chưởng môn hận nhà Tống, nên phái thù cả các đại phái lẫn triều đình, "không có minh hữu" [CT][V].
- Vũ Tiên dùng linh chi, múa làm địch suy yếu, buff đồng đội; Linh Nữ dùng tiêu, điều khiển tiểu điêu [CT][V]. Biệt danh "hoa hồng có gai" [CT][V].
- Tính cách: kiêu, nhớ dai (đúng lore thù cũ), đáp trả sắc.
- Hay bị trêu: múa trên bãi quái như sân khấu, con điêu ăn hết kinh nghiệm, giận ai là giận cả họ.
- Biệt danh: hội múa quạt, hoa hồng có gai, tiên nữ Thúy Yên.

## 3. Quan hệ giữa các phái

Năm mức, ký hiệu một chữ trong bảng và trong code (`GiangHoThoai.REL`):

| Mã | Mức | Giọng khi hai người gặp nhau |
| --- | --- | --- |
| H | Huynh đệ | Bênh nhau khi người thứ ba chọc, gọi "anh em", rủ đi chung, đùa rất nhẹ |
| M | Đồng minh | Khen, hỏi han, nhờ buff, thỉnh thoảng đùa |
| B | Bình thường | Theo tính cách từng người |
| G | Ganh, cà khịa | So bì ai mạnh, chọc biệt danh, cãi vài lượt rồi cười |
| T | Thù | Chọc gắt, chuỗi cãi dài hơn, cay hơn, ít khi chịu thua |
| D | Đồng môn | Cùng phái: gọi sư huynh, sư tỷ, đùa chuyện trong nhà |

Ma trận (đối xứng; TL Thiếu Lâm, VĐ Võ Đang, NM Nga Mi, ĐM Đường Môn, NĐ Ngũ Độc, CB Cái Bang, DG Dương Gia, CL Côn Lôn, MG Minh Giáo, TY Thúy Yên):

|  | TL | VĐ | NM | ĐM | NĐ | CB | DG | CL | MG | TY |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **TL** | D | G | M | B | G | H | M | B | T | G |
| **VĐ** | G | D | M | B | B | M | M | G | T | G |
| **NM** | M | M | D | B | T | M | M | M | T | G |
| **ĐM** | B | B | B | D | T | B | M | B | B | B |
| **NĐ** | G | B | T | T | D | G | B | G | M | G |
| **CB** | H | M | M | B | G | D | M | B | M | B |
| **DG** | M | M | M | M | B | M | D | B | T | T |
| **CL** | B | G | M | B | G | B | B | D | T | B |
| **MG** | T | T | T | B | M | M | T | T | D | M |
| **TY** | G | G | G | B | G | B | T | B | M | D |

Trong cùng phái có hai cặp nhánh tính là G thay cho D: Cái Bang Tĩnh Y với Ô Y (áo sạch, áo bẩn), Võ Đang Đạo Gia với Tục Gia (dân "bút" bị bỏ quên).

Lý do từng cặp không phải B:

| Cặp | Mức | Vì sao |
| --- | --- | --- |
| Thiếu Lâm – Võ Đang | G | "Bắc tôn, Nam sùng" xếp ngang nhau [CT]; tranh ngôi đầu chính phái là [SĐ] |
| Thiếu Lâm – Nga Mi | M | Cùng cửa Phật, Nga Mi buff cho Thiếu Lâm đứng trước [CĐ] |
| Thiếu Lâm – Cái Bang | H | Hai trụ cột chính phái, đội PK quen thuộc [CĐ][I]; giữ như `the-gioi.md` bản cũ |
| Thiếu Lâm – Dương Gia | M | Thái Tổ Trường Quyền phát triển từ võ Thiếu Lâm, cùng phò Tống [CT][V] |
| Thiếu Lâm – Ngũ Độc | G | Sư muốn cảm hóa, Ngũ Độc tiếng tà [SĐ] |
| Thiếu Lâm – Thúy Yên | G | Đại phái từng ép Thúy Yên rời Trung Nguyên [CT]; giọng đùa vì sư ngại gái [SĐ] |
| Thiếu Lâm, Võ Đang, Nga Mi, Côn Lôn – Minh Giáo | T | Chính phái coi Minh Giáo là ma giáo, các đại phái định đánh Quang Minh Đỉnh [CT][VN2] |
| Võ Đang – Nga Mi, Cái Bang, Dương Gia | M | Cùng chính phái, cùng phò Tống [SĐ] |
| Võ Đang – Côn Lôn | G | Toàn Chân với Chính Nhất, hai nhà đạo sĩ cãi đạo nào chính tông [CT][W][SĐ] |
| Võ Đang, Nga Mi – Thúy Yên | G | Đại phái, thù cũ cuối Đường [CT]; với Nga Mi thêm chuyện hai phái nữ so ai hơn [SĐ] |
| Nga Mi – Ngũ Độc | T | Người cứu, người thả độc; `the-gioi.md` bản cũ cũng xếp kỵ nhau |
| Nga Mi – Cái Bang, Dương Gia | M | Nga Mi buff cho hai phái này trong PK [CĐ][I] |
| Nga Mi – Côn Lôn | M | Giữ như `the-gioi.md` bản cũ |
| Đường Môn – Ngũ Độc | T | Kình địch Tây Nam, tranh nghề độc và nghề ám khí (lore của game, `the-gioi.md`; JX2 không có nguồn) |
| Đường Môn – Dương Gia | M | Đường Môn bán cơ quan, ám khí cho cả triều đình, làm ăn với quân đội (`the-gioi.md`) |
| Ngũ Độc – Cái Bang | G | Ngũ Độc nuôi rắn, Cái Bang bắt rắn nấu cháo [SĐ] |
| Ngũ Độc – Côn Lôn | G | Côn Lôn trừ yêu ma, Ngũ Độc nuôi thứ trông như yêu ma [SĐ] |
| Ngũ Độc – Minh Giáo | M | Cùng bị gọi là tà nên dựa vào nhau (`the-gioi.md`) |
| Ngũ Độc – Thúy Yên | G | Hàng xóm Tây Nam: Miêu Lĩnh với Điểm Thương, chung chợ Đại Lý [CT][N][SĐ] |
| Cái Bang – Dương Gia | M | Nghĩa khí, cùng chống Liêu [SĐ] |
| Cái Bang – Minh Giáo | M | Cùng đứng về phía người nghèo (`the-gioi.md`), giáo chúng Minh Giáo nhiều nông dân [CT] |
| Dương Gia – Minh Giáo | T | Triều đình đàn áp Minh Giáo [CT] |
| Dương Gia – Thúy Yên | T | Thúy Yên hận nhà Tống [CT] |
| Côn Lôn – Minh Giáo | T | Quang Minh Đỉnh nằm trên núi Côn Lôn theo [V]: hàng xóm tranh núi; `the-gioi.md` bản cũ cũng xếp kỵ |
| Minh Giáo – Thúy Yên | M | Cùng không ưa triều đình [SĐ] |
| Côn Lôn – Thúy Yên | B | Hai phái "không có minh hữu" [CT]; để B nhưng có cảnh "hội cô đơn" ở mục 6 |

Quy ra giọng nói khi bot B đáp câu của bot A (luật ở mục 5.4): quan hệ T thì B chọc gắt với xác suất cao, chuỗi cãi dài thêm một lượt; G thì chọc biệt danh, cãi xong thường có câu chốt cười; M, H thì hay phụ họa, khen, và khi có người thứ ba chọc A thì người phái thân với A có lúc đứng ra bênh; B và D theo tính cách.

## 4. Tính cách bot

Mỗi bot có đúng một tính cách cố định suốt đời, gán bằng băm id (`GiangHo.Hash`, không dùng `string.GetHashCode`), có liên hệ với năm nét đã có: cay cú cao thì dễ là Cay cú, máu buôn bán cao thì Con buôn hay Đại gia, hiếu chiến cao thì Trẻ trâu, hài hước cao thì Tấu hài; khoảng sáu mươi bot có tên gợi ý rõ thì gán theo tên (bảng `GiangHoThoai.BY_NAME`, ví dụ "Đường Môn Lạc Đường" là Gà mờ, "Thánh Nhọ" là Thầy bói nhân phẩm). Tính cách quyết định xưng hô (`{toi}`, `{ban}`), chủ đề hay nói, xác suất cà khịa, và câu riêng của tính cách được ưu tiên gấp ba câu chung, nên cùng một bot nói câu nào cũng ra một giọng.

| Id | Tính cách | Xưng / gọi | Hay nói về | Khi đáp người khác |
| --- | --- | --- | --- | --- |
| `tauhai` | Tấu hài | tui / ông, bà | đời thường, chết, cày cấp, mọi thứ | kể chuyện nhảm, câu chốt hài |
| `caycu` | Cay cú | tôi / ông, bà | chết, lag, cường hóa tạch, PK, đấu giá | cà khịa, cãi lại, đổ tại lag |
| `khoedo` | Khoe đồ | anh, chị / mấy chú | khoe đồ, ngựa, thời trang, cường hóa ăn | lấy chuyện mình ra so |
| `thanhlag` | Thánh lag | tôi / ông, bà | lag, rớt mạng, chết vì lag | đồng cảm chuyện lag |
| `gamo` | Gà mờ | em / anh, chị | hỏi đường, hỏi cách chơi, xin đồ | cảm ơn, khen "giỏi thế" |
| `daigia` | Đại gia | anh, chị / chú em | tiền, đấu giá, mua cả sạp | bao, cho, chê đồ rẻ |
| `laolang` | Lão làng chảnh | ông đây, bà đây / mấy đứa | "hồi xưa", phái, cày cấp | chỉ đường kiểu dạy đời, chê |
| `tretrau` | Trẻ trâu | tao / mày | PK, lôi đài, phái mình mạnh nhất | "gà", "ra đây solo" |
| `totbung` | Tốt bụng | mình / bạn | rủ đi đội, dẫn đường | chỉ đường thật, an ủi, bênh |
| `conbuon` | Con buôn | em / đại hiệp | giá cả, sạp, thu mua | hỏi mua món vừa khoe |
| `thayboi` | Thầy bói nhân phẩm | thầy / con | cường hóa, đá quý, hộp hên xui, giờ hoàng đạo | đổ tại sai giờ, sai hướng |
| `hong` | Thánh hóng | tui / ông, bà | drama, ai giết ai, boss, PK | "xin vía", hỏi thêm chuyện |

Gà mờ là tính cách chứ không phải cấp: bot Gà mờ cấp 80 vẫn hỏi đường, đó là điểm hài; bot cấp thấp thì có thêm chủ đề hỏi đường dù là tính cách nào.

## 5. Cơ chế hội thoại có mạch

Dữ liệu ở `Core/Data` (`GiangHoThoai.cs` viết tay: tính cách, ma trận, biệt danh, hằng nhịp; `GiangHoThoaiGen.cs` sinh từ mục 6), luật ở `Core/Sim/Game.GiangHo.Talk.cs`, không đụng DOM hay Unity. Chỉ chạy khi `Game.GhOn` (sim, test để tắt), dùng RNG riêng `ghRng` của giang hồ, nên chuỗi ngẫu nhiên chiến đấu và mốc sim không đổi.

### 5.1 Chủ đề kênh

Mỗi kênh (Thế giới, Lân cận) giữ một mạch: chủ đề đang nói, ai nói câu cuối, còn sống tới lúc nào (`TOPIC_TTL`, 150 giây sau câu cuối). Có 21 chủ đề (chào hỏi, hỏi đường, khoe, xin, lag, phó bản, boss thế giới, boss map, PK, chết, lôi đài, chiến trường, cường hóa, đá quý, sự kiện, ban đêm, cày cấp, tiền, thú cưỡi, phái, đời thường) cộng nhóm `chung` làm câu dự phòng. Khi kênh cần một câu tự nói, mạch còn sống thì `KEEP_P` (55%) phần câu mới nói tiếp chủ đề đó do một người khác nói (kể chuyện của mình, hỏi thêm), còn lại mở chủ đề mới chọn theo tính cách người nói và ngữ cảnh: chủ đề ban đêm chỉ có từ 23 giờ tới 5 giờ sáng; boss thế giới nặng gấp sáu khi đợt boss đang diễn ra và gấp đôi trong nửa giờ trước 14 giờ 30, 21 giờ 30; phó bản từ cấp 30; chiến trường từ cấp 40; giờ cơm thì đời thường nặng hơn.

### 5.2 Lượt và luật đáp

Mỗi câu trong kho có một lượt: `mo` (mở chuyện, kể), `hoi` (hỏi), `dap` (trả lời câu hỏi), `hua` (phụ họa, đồng cảm, chúc), `khia` (cà khịa), `cai` (cãi lại), `chot` (câu chốt, kết chuyện), và ba lượt cho sự kiện: `ai_ok` (chúc người vừa làm được), `ai_khia` (cà khịa người vừa làm được), `ai_fail` (an ủi hoặc cười người vừa hỏng). Lời đáp luôn lấy câu cùng chủ đề với câu được đáp và đúng lượt đáp:

| Câu trước | Lời đáp |
| --- | --- |
| `mo` | `hua` hoặc `khia` (theo tính cách và quan hệ phái); có lúc người thứ ba chen `hua` hay `chot` |
| `hoi` | `dap` (Tốt bụng, Lão làng hay đáp; Lão làng, Trẻ trâu có lúc `khia` vì hỏi ngu); người hỏi có lúc `hua` cảm ơn |
| `khia` | người bị chọc `cai`; đổi lượt tối đa 5 lượt như cũ, lượt cuối là `chot` |
| `hua` | có lúc người thứ ba `chot` |
| thông báo hệ thống | một hai người `ai_ok`, `ai_khia` hoặc `ai_fail`; sau đó mạch kênh sang chủ đề của sự kiện |

Chủ đề thiếu câu cho lượt cần thì lấy ở nhóm `chung` (các câu chung cũ như "chuẩn", "ra đây solo" vẫn còn ở đó), nên lời đáp không bao giờ trống.

### 5.3 Đoạn hội thoại dựng sẵn

Mục 6 có các cảnh (`canh`) nhiều lượt (3 tới 7 câu, 2 tới 4 người) với điều kiện vai: phái hay nhánh (`A=caibang/jx11`), tính cách (`A@thayboi`), quan hệ phái giữa hai vai (`AB=T,G`), giờ (`dem`), boss thế giới (`wb`). Mỗi lần kênh Thế giới cần câu tự nói, `SCENE_P` (18%) phần thử mở một cảnh: chọn cảnh hợp ngữ cảnh chưa diễn trong `SCENE_RECENT` cảnh gần nhất, bốc bot online đủ điều kiện cho từng vai, rồi xếp từng câu cách nhau 2,5 tới 7 giây cộng thời gian gõ theo tốc độ gõ của người nói. Trong lúc cảnh đang diễn, câu lẻ tự nói giảm một nửa, người đang đóng cảnh không được chọn nói câu lẻ, nên cảnh xen giữa câu lẻ mà không ngập kênh. Câu cuối của cảnh có thể được người ngoài phụ họa.

### 5.4 Quan hệ phái trong lời đáp

Khi bot B đáp bot A, mức quan hệ của hai phái (mục 3) đổi ba thứ. Thứ nhất là ai hay đáp: người phái T, G, H, D với A được chọn đáp nhiều hơn. Thứ hai là lượt: xác suất cà khịa của tính cách cộng 0,35 với T, 0,25 với G, trừ 0,15 với M, 0,25 với H. Thứ ba là câu: khi đã cà khịa thì với T có 65%, G có 50%, B có 12% dùng câu chọc riêng của phái A (`phai <A> / choc`, hoặc câu riêng của cặp `cap <B> <A>`), có `{biet}` là biệt danh của phái A; khi phụ họa mà quan hệ M, H thì 25% dùng câu khen phái A. Người bị chọc phái thì cãi lại bằng câu `bi_choc` của phái mình. Sau một câu chọc phái, 30% có một người thứ ba phái H, M hoặc D với A đứng ra bênh (`benh`), và người bênh vào chuỗi cãi.

### 5.5 Sự kiện thật

`GhReact` của người chơi (lên cấp mốc 10 từ cấp 20, hạ trùm, cường hóa từ +12 thành công hay thất bại, chết gần bot) và `GhSys` của bot (mốc cấp, cường hóa, qua ải 5 Tàng Kiếm) giờ gắn chủ đề: cày cấp, boss map, cường hóa, phó bản, chết. Một hai bot đáp bằng câu `ai_*` của chủ đề với `{ai}` là tên người vừa làm (người chơi thì `{me}`), `{n}` là số cấp hay số cường hóa, `{boss}` là tên trùm vừa hạ; tính cách và quan hệ giữa phái bot với phái người chơi quyết định chúc hay cà khịa. Sau đó mạch kênh Thế giới sang chủ đề đó, nên vài câu tiếp theo là người khác kể chuyện tạch đồ, chuyện boss của mình. Người chơi gõ chat có chữ khớp chủ đề (đập đồ, lag, boss, pk, tên phái) thì bot đáp bằng câu của chủ đề đó; nhắc tên phái thì người phái thù chọc, người phái đó tự hào.

### 5.6 Nhịp và chống lặp

- Nhịp tự nói giữ như cũ (`GiangHo.WorldPerMin`, trần 3,5 câu mỗi phút, nhân cài đặt tần suất). Thêm trần cứng: trong 60 giây gần nhất kênh Thế giới đã có `CAP_SOFT` (9) câu thì không mở câu mới, không mở cảnh; tới `CAP_HARD` (12) thì bỏ cả lời đáp đang chờ.
- Một bot vừa tự nói thì `SELF_CD` (40) giây sau mới được chọn tự nói tiếp (lời đáp, cãi nhau, cảnh không tính).
- Chống lặp giữ ba lớp cũ (mẫu có `[a|b]`, kiểu gõ, nhớ 160 câu gần nhất của mỗi kênh và 6 mẫu gần nhất của mỗi bot), thêm nhớ `SCENE_RECENT` cảnh gần nhất.

### 5.7 Test

`Assets/Game/Tests/EditMode/GiangHoThoaiTests.cs`: dữ liệu kho hợp lệ (tính cách, chủ đề, lượt, chỗ trống đều có thật, mọi câu qua `GiangHoTalk.Clean`, ma trận đủ 10 × 10 và đối xứng); bot giữ tính cách (câu riêng của tính cách chỉ do bot có tính cách đó nói); lời đáp cùng chủ đề với câu được đáp; cặp phái thù thì giọng cà khịa nhiều hơn hẳn cặp huynh đệ; không lặp câu trong 120 câu gần nhất, không lặp cảnh trong `SCENE_RECENT` cảnh; không quá trần mỗi phút, bot không tự nói hai câu cách nhau dưới `SELF_CD`; có cảnh nhiều lượt diễn đủ; sự kiện của người chơi làm bot đáp đúng chủ đề.

## 6. Kho câu

Cách viết (bộ sinh `Tools/GiangHo/gen_thoai.py` đọc phần giữa hai dấu `kho:begin`, `kho:end`):

- `### chude <id> — <tên>`: một chủ đề. Mỗi dòng `- <lượt>: <câu>` hoặc `- <lượt> @<tính cách>[,<tính cách>]: <câu>` (câu chỉ dành cho các tính cách đó).
- `### phai <id phái> — <tên>`: `tuhao` (người phái này tự hào), `choc` (người phái khác chọc phái này), `khen` (phái thân khen), `benh` (phái thân bênh khi phái này bị chọc), `bi_choc` (người phái này cãi lại khi bị chọc).
- `### cap <phái nói> <phái bị nói>`: câu riêng của một cặp: `khia` (chọc), `than` (thân).
- `### tinh <id> — <tên>`: câu riêng của tính cách cho các tình huống cũ của giang hồ (`on`, `off`, `back`, `rep_chao`, `rep_chui`, `rep_hoi`, `rep_ten`, `rep_mat`, `cuoi_chet`, `ks_bi`, `ks_cuop`, `pk_gay`, `pk_thang`, `pk_thua`, `an_ui`, `cai_end`).
- `### canh <id> — <tên>`: một cảnh. Dòng `- chude: <id>`, dòng `- vai: <điều kiện>` (mỗi điều kiện cách nhau một khoảng trắng: `A=<phái>` hay `A=<phái>/<nhánh>`, `A@<tính cách>[,…]`, `AB=<mã>[,<mã>]`, `dem`, `wb`), rồi các dòng `- A: <câu>`.
- Chỗ chọn `[a|b|c]` như kho cũ. Chỗ trống: `{ten}` người đang được nói tới (hay người online ngẫu nhiên), `{me}` người chơi, `{ai}` người của sự kiện, `{toi}`, `{ban}` xưng và gọi theo tính cách người nói, `{goi}` anh hay chị theo người được nói tới, `{phai}` phái người nói, `{phai2}` phái người được nói tới, `{biet}` biệt danh phái người được nói tới, `{map}`, `{thanh}`, `{boss}`, `{wb}` (boss thế giới), `{lvl}` (cấp người nói), `{n}`, `{tier}` (mức Tàng Kiếm), `{item}`; trong cảnh thêm `{A}`, `{B}`, `{C}`, `{D}` (tên người đóng vai), `{phaiA}`, `{bietA}`…
- Giọng: bỗ bã kiểu game thủ, chửi thề chỉ viết tắt (bộ lọc `GiangHoTalk.BANNED` vẫn chặn từ tục, nhắm gia đình, vùng miền, khuyết tật), không nhắc người thật, không chuyện chính trị ngoài đời; chuyện Tống Liêu, triều đình, ma giáo là chuyện trong game.

<!-- kho:begin -->

### chude chao — Chào hỏi, vào game

- mo: [alo|hello|chào] ae, hôm nay đánh đâu đây
- mo: vừa vào game, ai cho xin cái pt
- mo: điểm danh phát, ai còn sống không
- mo @gamo: chào các anh chị, em mới vào ạ
- mo @tauhai: tui vào rồi, server có thể yên tâm sập
- mo @laolang: ông đây online rồi, tụi nhỏ cẩn thận
- mo @daigia: anh vào rồi, hôm nay ai cần gì cứ nói
- mo @thanhlag: vào được game rồi, mất có [ba|bốn] lần đăng nhập
- mo @hong: vừa vào, có drama gì mới không ae
- mo @tretrau: tao vào rồi, đứa nào hôm qua giết tao ra đây
- mo @totbung: chào mọi người, ai cần đi cùng thì gọi mình nhé
- mo @conbuon: chào cả nhà, sạp em mở cửa rồi, ghé ủng hộ
- mo @thayboi: hôm nay ngày hoàng đạo, ae vào đập đồ đi
- mo @caycu: lại vào, hôm qua cay quá không ngủ được
- mo @khoedo: chào ae, nhìn cái áo mới của anh trước đã
- hua: chào {ten}
- hua: [hello|hi|chào] {ten}, lâu rồi không thấy
- hua: vào đi, đang đông vui
- hua @totbung: chào {ten}, cần gì cứ nhắn mình
- hua @tauhai: {ten} vào rồi, cả server vỗ tay
- hua @hong: {ten} vào rồi kìa, hôm qua có chuyện gì kể nghe
- hua @gamo: chào {goi} {ten} ạ
- hua @laolang: {ten} lại vào à, cày được bao nhiêu rồi
- hua @conbuon: {ten} ơi ghé sạp em đi, hàng mới về
- hua @thayboi: {ten} vào đúng giờ đẹp, hôm nay làm gì cũng hên
- khia @caycu: vào làm gì, lại chết cho xem
- khia @tretrau: {ten} vào rồi à, chuẩn bị nằm đi
- khia @laolang: vào muộn thế, boss người ta đánh xong rồi
- khia @daigia: vào rồi thì đi sắm đồ đi {ten}, nhìn nghèo quá
- khia: lại là {ten}, server hết người rồi à
- cai: chào mà cũng bị cà khịa, game này lạ thật
- cai @tretrau: nói ai nằm đấy, ra Tuyền Châu nói chuyện
- cai @caycu: đang yên đang lành, ai mượn
- chot: thôi chào nhau xong rồi thì đi cày đi ae
- chot @tauhai: chào hỏi xong rồi, giải tán, ai về bãi nấy

### chude hoiduong — Hỏi đường, hỏi cách chơi

- hoi @gamo: em hỏi ngu tí, đi {map} kiểu gì ạ
- hoi @gamo: các bác ơi {phai} cộng tiềm năng gì ạ
- hoi @gamo: cấp {lvl} nên luyện ở đâu ạ
- hoi @gamo: mua thuốc ở đâu vậy ạ, em hết bình rồi
- hoi @gamo: Tàng Kiếm vào ở đâu ạ, em tìm mãi không thấy sứ giả
- hoi @gamo: sao em đánh mãi con quái không chết thế ạ
- hoi @gamo: auto bật ở đâu ạ, em bấm mãi
- hoi @gamo: thú cưỡi mua ở đâu ạ, đi bộ mỏi chân quá
- hoi: ai biết xa phu ở {thanh} đứng đâu không
- hoi: ai chỉ đường lên {map} với, lạc nãy giờ
- hoi: Tiêu Kiếp Tán mua ở đâu thế ae
- hoi @thanhlag: ae cho hỏi, tôi đứng im mà sao nhân vật cứ chạy
- hoi @tretrau: đứa nào biết chỗ nào nhiều người để pk không
- hoi @daigia: đồ xịn nhất cấp {lvl} là gì, anh mua luôn
- hoi @conbuon: tinh thiết giờ giá bao nhiêu một khối ae
- hoi @hong: ai biết vụ hôm qua ở {map} không, kể tui nghe
- dap @totbung: ra xa phu chọn {map} là tới, không mất bao nhiêu đâu
- dap @totbung: dồn vào tiềm năng chính của nhánh trước, phụ cộng sau cũng được
- dap @totbung: thuốc mua ở dược điếm trong thành, nhớ mua dư vài bình
- dap @totbung: sứ giả Tàng Kiếm đứng trong thành, đủ đội 5 người là vào được
- dap @totbung: cần thì nhắn mình, mình dẫn đi một vòng
- dap @laolang: hồi ông chơi chả ai chỉ, tự mò hết, giờ tụi nhỏ sướng
- dap @laolang: đọc bảng nhiệm vụ đi, cái gì cũng hỏi
- dap @laolang: cấp {lvl} thì ra {map}, đừng hỏi lại lần hai
- dap @tauhai: đi thẳng, gặp con heo thì rẽ trái, gặp con heo thứ hai là lạc rồi đấy
- dap @tauhai: muốn mạnh thì cộng hết vào đẹp trai, tui cộng rồi mà chưa thấy mạnh
- dap @hong: hỏi xa phu ấy, mà nãy tui thấy có đứa bị pk ở đó đấy
- dap @conbuon: muốn nhanh thì mua ở sạp em, rẻ hơn Ngự Các
- dap @daigia: lên Ngự Các mua đồ xịn, tiền là giải quyết được hết
- dap @thayboi: đi hướng đông nam, giờ này hướng đó vượng
- dap @caycu: tự tìm hiểu đi, tôi cũng đang lạc đây
- dap @thanhlag: chỉ thì chỉ nhưng tôi lag, chưa chắc tới đâu
- dap @tretrau: hỏi tao làm gì, tao chỉ biết đường ra bãi pk
- dap: mở bản đồ thế giới ra xem, có ghi hết
- dap: cấp {lvl} thì {map} hợp đấy
- dap: Tiêu Kiếp Tán bán ở Ngự Các, mục Bảo Đường
- hua @gamo: dạ em cảm ơn ạ, để em thử
- hua @gamo: em hiểu rồi ạ, à mà chưa hiểu lắm
- hua: chuẩn, tôi cũng đi đường đó
- hua @totbung: có gì không hiểu cứ hỏi tiếp nhé
- khia @laolang: câu này hôm qua hỏi rồi mà
- khia @tretrau: hỏi ngu thế, gà [vl|vãi]
- khia @caycu: hỏi gì hỏi lắm thế, game có hướng dẫn mà
- khia @tauhai: hỏi đường trong game mà cũng lạc, ngoài đời chắc khổ lắm
- cai @gamo: em mới chơi mà, hỏi tí cũng bị mắng
- cai: ai sinh ra đã biết đường đâu
- cai @totbung: người ta hỏi thì chỉ, mắng làm gì
- chot @tauhai: tóm lại cứ đi theo đám đông, đám đông đi đâu mình đi đó, chết thì chết chung
- chot @totbung: thôi để mình dẫn đi, ai muốn theo thì vào đội

### chude khoe — Khoe đồ, khoe cấp

- mo @khoedo: vừa ra {item}, đẹp không ae
- mo @khoedo: cấp {lvl} rồi nhé, đứa nào theo kịp không
- mo @khoedo: đập +{n} ăn ngay phát đầu, nhân phẩm là có thật
- mo @khoedo: áo mới, ai đi qua {thanh} nhớ ngắm
- mo @khoedo: solo boss {boss} một mình, không tốn bình nào
- mo @daigia: mua nguyên bộ đồ mới, hết có [vài|mấy] vàng, rẻ
- mo @daigia: vừa quét sạch sạp ở {thanh}, ai cần thì xin anh
- mo @tretrau: lực chiến tao giờ top server rồi, đứa nào solo không
- mo @laolang: hồi ông +12 thì tụi bây còn chưa tạo nhân vật
- mo: một ngày lên [2|3] cấp, cày không biết mệt
- mo: nhặt được {item} ở {map}, may thế
- mo @tauhai: tui vừa khoe đồ với con heo ở {map}, nó chết vì ganh tị
- mo @thanhlag: ra được {item} đúng lúc rớt mạng, vào lại vẫn còn, mừng muốn khóc
- mo @gamo: em vừa lên cấp {lvl} ạ, vui quá
- mo @conbuon: vừa bán được món đồ ế cả tuần, khoe tí
- mo @hong: tui vừa thấy có người mặc cả bộ +12 đi qua {thanh}, chói mắt
- hua: gg {ten}
- hua: [đỉnh|ghê] vậy {ten}
- hua @totbung: chúc mừng {ten} nhé
- hua @hong: cho xin tí vía {ten} ơi
- hua @gamo: oa {goi} {ten} giỏi thế
- hua @conbuon: đồ đẹp đấy, bán không {ten}, em trả giá cao
- hua @thayboi: hôm nay {ten} có sao chiếu mệnh, nên đập thêm phát nữa
- hua @tauhai: khao đi {ten}, không khao là xui ba đời
- khia @caycu: khoe ít thôi, tí hỏng cho xem
- khia @caycu: may thôi, hôm sau tạch
- khia @laolang: cái đó mà cũng khoe, hồi xưa ông vứt ngoài đường
- khia @daigia: món đó anh có ba cái trong kho, chưa thèm mặc
- khia @tretrau: đồ xịn mà người gà thì cũng thế thôi
- khia @tauhai: khoe xong nhớ đứng xa mấy đứa Đồ sát ra nhé
- khia @khoedo: +{n} mà khoe, anh đập +15 rồi đây này
- khia: thế mà cũng khoe
- cai @khoedo: ghen tị thì nói thẳng đi
- cai @khoedo: có giỏi thì khoe cái của mình ra xem
- cai: cay thì cày đi, khoe thì có làm sao
- cai @tretrau: nói nhiều thế, ra đây solo
- chot @tauhai: thôi khoe thì khoe, nhưng đừng khoe trước mặt Đồ sát
- chot: ok mày nhất, mày nhất được chưa
- chot @laolang: rồi rồi, đồ đẹp, người xấu, cân bằng

### chude xin — Xin đồ, mượn tiền

- mo @gamo: anh chị nào dư bình máu cho em xin vài bình ạ
- mo @gamo: ai cho em xin bộ đồ cũ với ạ, em nghèo quá
- mo @caycu: hết tiền mua thuốc, ai cho mượn vài bạc
- mo @tauhai: cho tui xin một vàng, mai trả hai vàng, ngày kia trốn
- mo @thanhlag: ai cho mượn tí linh thạch, máy tôi lag không bán được đồ
- mo @hong: ai cho xin vía với, mai tui đập đồ
- mo @tretrau: cho xin bình máu đi, mai tao trả gấp đôi
- mo @conbuon: ai cho em ứng trước ít tiền nhập hàng không, lãi chia đôi
- mo: ai cho mượn ít bạc không, mai trả
- mo: xin một chân đi Tàng Kiếm, hứa không chết
- hua @totbung: qua đây mình cho mấy bình
- hua @daigia: xin gì cứ nói, anh cho
- hua @daigia: chuyển [5|10] vàng rồi đó, khỏi trả
- hua @conbuon: cho mượn thì được, lãi một ngày một phần mười nhé
- hua: tôi cũng nghèo, đứng chung hàng với {ten}
- khia @laolang: tự cày đi, ai cho không ai bao giờ
- khia @caycu: hôm qua mượn chưa trả mà
- khia @tauhai: xin thì có, cho thì không
- khia @conbuon: không có tiền thì bán đồ đi, sạp em thu mua
- khia: lại là {ten}, tháng này mượn [3|4] lần rồi
- cai: mượn có tí mà nói như mượn cả gia tài
- cai @gamo: em xin thôi mà, không cho thì thôi ạ
- cai @tretrau: không cho thì thôi, nói nhiều
- chot @tauhai: thôi ai có lòng thì cho, ai không có thì cho lời khuyên, rẻ hơn
- chot @daigia: thôi được rồi, anh bao hết

### chude lag — Lag, rớt mạng

- mo @thanhlag: lag quá ae, đánh một chiêu mất ba giây
- mo @thanhlag: vừa rớt mạng giữa Tàng Kiếm, đội tưởng tôi bỏ đi
- mo @thanhlag: nhân vật tôi đứng im giữa {map} mà quái vẫn đánh, lag [vl|vãi]
- mo @thanhlag: mạng nhà tôi chạy bằng bồ câu đưa thư
- mo @thanhlag: bấm chiêu từ hôm qua giờ mới ra
- mo @caycu: lag chết ở {map}, mất nửa cấp, cay
- mo @tauhai: lag tới mức con heo đi giật lùi
- mo @hong: ae có lag không hay mình tui
- mo: server hôm nay sao giật thế
- mo: vừa giật cái, thấy mình nằm dưới đất rồi
- hoi @thanhlag: ae có cách nào hết lag không
- hoi: lag thế này có phải do đông người không ae
- dap @tauhai: rút dây mạng ra là hết lag, vì hết vào được game
- dap @totbung: tắt bớt mấy cái đang tải đi, đỡ hơn đấy
- dap @laolang: hồi xưa ông chơi mạng chập chờn còn chẳng kêu
- dap @thayboi: mạng lag là do hướng đặt máy, quay về hướng tây thử xem
- dap @daigia: đổi mạng xịn đi, có bao nhiêu đâu
- dap: đông người thì giật thôi, đợi tí là hết
- hua: tôi cũng lag, tưởng mình tôi
- hua @thanhlag: đúng rồi, nãy tôi cũng đứng hình
- hua @caycu: lag đúng lúc boss tung chiêu, chịu
- khia @laolang: lag hay gà thì tự biết
- khia @tretrau: gà thì đổ tại lag
- khia @tauhai: {ten} lag từ lúc tạo nhân vật rồi
- khia: lần nào chết cũng lag nhỉ
- cai @thanhlag: lag thật mà, không tin qua nhà tôi xem
- cai @caycu: chết vì lag cũng là chết, nói gì nữa
- cai: ai bảo gà, mạng nhà tôi lag thì tôi nói lag
- chot @tauhai: thôi ae, lag thì đứng im cho cái lag nó đi qua
- chot @thanhlag: thôi tôi out đây, lag quá, mai vào lại

### chude phoban — Phó bản, đi đội

- mo: vừa qua ải [2|3|4] Tàng Kiếm, mệt
- mo @caycu: đội Tàng Kiếm gà quá, chết ở ải 2 mười lần
- mo @laolang: Tàng Kiếm giờ dễ, hồi xưa ải 1 đã chết cả đội
- mo @totbung: ai cần đi Tàng Kiếm {tier} thì vào đội mình, mình dẫn
- mo @tauhai: đi Tàng Kiếm, tui phụ trách nằm đất cho đội đỡ cô đơn
- mo @thanhlag: rớt mạng ở ải 4, vào lại đội đã qua ải 5
- mo @hong: nghe nói có đội vừa qua ải 5 trong 15 phút, thật không ae
- mo @khoedo: một mình gánh cả đội Tàng Kiếm, anh mệt quá
- mo: Vạn Kiếm Trũng ai đi không, thiếu người
- mo: Thái Nhất Tháp tầng trên khó [vl|thật], ai có kinh nghiệm không
- mo: Địa Huyền Cung hôm nay rơi đồ gì không ae
- mo @gamo: em sợ đi phó bản, sợ làm cả đội chết
- hoi @gamo: Tàng Kiếm ải 3 giẫm hoa có sao không ạ
- hoi: ải 4 lư hương đánh màu nào trước ae
- hoi: ải 5 rút kiếm cần tiềm năng gì vậy
- hoi: Anh Hùng Thiếp mua ở đâu thế
- dap @totbung: đừng giẫm luống hoa, giẫm nhiều là trùm cộng máu đấy
- dap @totbung: ải 4 phá hết một màu lư hương rồi mới sang màu khác
- dap @laolang: rút kiếm thì nhìn hệ kiếm, đủ tiềm năng thì rút, không thì để người khác
- dap @tauhai: ải 3 thấy hoa thì hái tặng crush, trùm nổi giận là đúng bài
- dap @thayboi: vào ải nhớ bước chân trái trước, chân phải vào là chết cả đội
- dap: Anh Hùng Thiếp bán ở Ngự Các
- hua: tôi cũng vừa đi về, ải 2 ức chế thật
- hua @caycu: đội tôi cũng gà, chắc server này chung số phận
- hua @totbung: lần sau rủ mình, mình đi cùng
- khia @laolang: đội chết ở ải 2 thì đừng gọi là đi Tàng Kiếm
- khia @tretrau: đội gà thì đi bao nhiêu chẳng chết
- khia: chắc {ten} là người chết nhiều nhất đội
- khia @tauhai: {ten} đi phó bản để ngắm cảnh hả
- cai: không chết thì sao biết đường mà qua
- cai @caycu: chết vì đồng đội, không phải vì tôi
- cai @khoedo: không có anh thì cả đội còn chết sớm hơn
- chot @tauhai: tóm lại phó bản dễ, chỉ có đồng đội là khó
- chot @totbung: thôi tối nay lập đội đi chung, ai đi thì báo
- ai_ok: gg đội {ai}, qua ải 5 rồi
- ai_ok @hong: đội {ai} qua Tàng Kiếm rồi kìa, rơi gì kể nghe
- ai_ok @gamo: đội {goi} {ai} giỏi thế, cho em theo với
- ai_khia @caycu: qua ải 5 thì có gì đâu mà lên hệ thống
- ai_khia @laolang: đội đó chắc đánh mức thấp
- ai_khia @tretrau: qua ải mà cũng khoe, tao qua ngày mấy lần

### chude bosstg — Boss thế giới

- mo: boss thế giới sắp ra rồi ae, chuẩn bị đi
- mo: {wb} ra rồi kìa, lên lẹ
- mo @hong: nghe nói {wb} hôm nay rơi rương vàng, thật không
- mo @caycu: đánh {wb} cả đợt mà không được hộp nào, ức
- mo @daigia: boss thế giới để anh, ai muốn hộp thì đứng sau anh
- mo @thanhlag: tới chỗ {wb} thì boss chạy mất rồi, lag
- mo @tauhai: tui tới đánh {wb} ba nhát, nó chưa kịp biết tui là ai thì tui chết
- mo @laolang: {wb} ngày xưa khó hơn nhiều, giờ ai cũng đánh được
- mo @tretrau: đánh boss chán rồi, tao đi chém mấy đứa đứng đánh boss
- mo @thayboi: muốn ra rương vàng thì đứng hướng đông của boss
- mo: [hai rưỡi|chín rưỡi] có boss, ai đi không
- hoi @gamo: boss thế giới ra ở đâu vậy ạ
- hoi: {wb} đánh có đau không ae
- dap @totbung: nhìn thông báo hệ thống là biết chỗ, ra sớm đứng đợi
- dap @laolang: đứng xa ra, đứng gần là nằm luôn
- dap @tauhai: đau, nhưng không đau bằng không được hộp
- dap: đau lắm, nhớ mang nhiều bình
- hua: đang chạy tới đây
- hua @totbung: đợi mình với, đi chung cho vui
- hua @hong: đông thế này chắc lag cả map
- khia @tretrau: tới đó tao chém hết
- khia @laolang: đánh boss mà đứng như trời trồng thì được gì
- khia @daigia: hộp nhỏ ai thèm, anh chờ rương vàng
- cai: đứng như trời trồng vẫn được hộp đấy, đố biết sao
- cai @caycu: được hộp là được, đẹp hay không kệ
- chot @tauhai: boss đi rồi, ai được rương vàng thì khao, ai không được thì khao luôn cho đỡ buồn
- chot: thôi xong đợt rồi, đợt sau đi tiếp

### chude bossmap — Boss map, hạ trùm

- mo: boss {boss} vừa ra ở {map}, ai lên không
- mo @caycu: canh {boss} cả tiếng, đi vệ sinh về thì đứa khác hốt
- mo @khoedo: vừa solo {boss}, nhẹ nhàng
- mo @tauhai: {boss} nhìn tui một cái rồi bỏ chạy, chắc nó sợ
- mo @hong: ai vừa hốt {boss} vậy, khai ra
- mo: {boss} rơi đồ gì không ae
- hoi: {boss} khó không ae, đi một mình được không
- dap: đi một mình hơi khó, rủ thêm người
- dap @totbung: đi đông vào, nó đánh lan đấy
- dap @khoedo: anh đi một mình được, còn chú thì không
- hua: tôi cũng đang canh {boss}
- khia @laolang: {boss} mà cũng phải đi đông, gà thế
- khia: canh boss mà đi vệ sinh, đáng đời
- cai: đi vệ sinh là nhu cầu, boss thì không
- chot @tauhai: boss thì ra lại, cơ hội đi vệ sinh thì không
- ai_ok: gg {ai}, hạ {boss} rồi à
- ai_ok @totbung: {ai} hạ boss rồi, chúc mừng nhé
- ai_ok @hong: {ai} hốt {boss} rồi kìa ae, có đồ gì không
- ai_ok @conbuon: {ai} ơi đồ boss bán không, em trả cao
- ai_ok @thayboi: {ai} hôm nay vượng khí, hạ boss là phải
- ai_ok @gamo: {goi} {ai} giỏi thế, chỉ em đánh boss với
- ai_khia @caycu: {ai} hốt boss của tôi đấy à
- ai_khia @laolang: hạ có con {boss} mà cũng lên hệ thống
- ai_khia @tretrau: {ai} ra đây, đồ boss nộp lại
- ai_khia @daigia: {boss} đấy anh để dành cho {ai} đấy

### chude pk — PK, Đồ sát

- mo @tretrau: đứa nào ở {map} ra solo không
- mo @tretrau: vừa chém [2|3] đứa ở {map}, gà quá
- mo @tretrau: bật Đồ sát rồi, gặp ai chém người đó
- mo @caycu: đứa nào vừa giết tôi ở {map}, ra mặt
- mo @caycu: đang luyện công thì bị chém, chơi bẩn
- mo @hong: ai vừa bị Đồ sát ở {map} đó, tui thấy hết rồi
- mo @tauhai: bị pk ba lần, giờ tui đi đâu cũng đi giữa đám đông
- mo @laolang: pk giờ toàn đánh hội đồng, hồi xưa solo mới là cao thủ
- mo @totbung: ai bị pk ở {map} thì qua đây mình đứng cùng
- mo @thanhlag: bị chém lúc đang lag, chết không kịp hiểu
- mo: tên đỏ ở {map} kìa ae, tránh ra
- mo: điểm pk 8 rồi, giờ vào thành không được, ai mua hộ Tiêu Kiếp Tán với
- hoi @gamo: Đồ sát là gì vậy ạ, sao người ta đánh em
- hoi: điểm pk xóa thế nào ae
- dap @totbung: tới Bộ đầu Biện Kinh đầu thú, ngồi đại lao là hết
- dap: mua Tiêu Kiếp Tán ở Ngự Các, mỗi viên trừ một điểm
- dap @tretrau: xóa làm gì, để đỏ cho người ta sợ
- dap @laolang: Đồ sát là đứa đánh mọi người, đứng xa ra là được
- hua: tôi cũng vừa bị chém ở đó
- hua @caycu: thằng tên đỏ đó giết tôi hai lần rồi
- hua @hong: có ai quay lại cảnh đó không, tui muốn xem
- khia @tretrau: bị giết thì về luyện thêm đi
- khia @laolang: đứng giữa bãi mà bị chém thì trách ai
- khia @tauhai: {ten} chết nhiều quá, chắc được miễn phí một suất hồi sinh
- khia: gà thì đừng ra ngoài thành
- cai @caycu: đánh lén thì giỏi, solo xem nào
- cai @tretrau: ra đây, nói nhiều thế
- cai @thanhlag: lag nên mới chết, không thì còn lâu
- cai: hội đồng mà cũng khoe
- chot @tauhai: thôi ae, oán oán tương báo bao giờ mới xong, đi cày đi
- chot @totbung: ai muốn đi bãi an toàn thì vào đội mình
- chot @tretrau: hẹn mai, nhớ mang nhiều bình vào

### chude chet — Chết, bị quái vây

- mo @caycu: lại chết, mất [nửa|một phần ba] cấp
- mo @caycu: đi {map} một mình bị quái vây chết
- mo @thanhlag: chết vì lag, đứng dậy thì quái vẫn đứng đó cười
- mo @tauhai: tui vừa chết kiểu rất đẹp, quái cũng phải vỗ tay
- mo @gamo: em chết hoài ở {map}, có ai đi cùng em không ạ
- mo @khoedo: chết vì đồ quá xịn, quái ganh tị
- mo @hong: ai vừa chết ở {map} không, thấy xác nằm la liệt
- mo @thayboi: hôm nay hạn tam tai, ra đường là chết
- mo: hết thuốc giữa bãi, chết như ngóe
- hua: tôi cũng vừa nằm ở đó
- hua @totbung: lần sau mang thêm bình nhé {ten}
- hua @totbung: cần ai đi cùng thì gọi mình
- hua @thayboi: chết là giải hạn, chết xong là hên
- khia @laolang: chết mà cũng lên kênh thế giới báo
- khia @tretrau: gà
- khia @tauhai: {ten} chết nhiều tới mức quái quen mặt rồi
- khia: ai bảo đi một mình
- cai: lần đầu đi bãi đó, ai biết
- cai @caycu: cười đi, mai tới lượt
- chot @tauhai: thôi chết là chuyện thường, sống mới là chuyện lạ

### chude loidai — Lôi đài

- mo @tretrau: lên lôi đài với tao không, ai thua mất bình
- mo @caycu: thua lôi đài vì đối thủ uống bình đúng lúc, cay
- mo @khoedo: thắng [5|7] trận lôi đài liền, mời người tiếp theo
- mo @laolang: lôi đài bây giờ toàn đứa chạy vòng vòng, hồi xưa đứng đánh
- mo @tauhai: lên lôi đài, tui chưa đánh đã xin hàng, đối thủ tưởng tui có âm mưu
- mo @hong: có ai xem trận lôi đài vừa rồi không, hay [vl|vãi]
- mo @thanhlag: lên lôi đài thì lag, xuống lôi đài thì hết lag, lạ ghê
- mo: lôi đài hôm nay đông thế
- hoi: lôi đài uống được mấy bình vậy ae
- hoi @gamo: lên lôi đài có mất gì không ạ
- dap: ba bình thôi, uống khôn vào
- dap @totbung: thua chỉ mất mặt thôi, không mất đồ đâu
- hua: tôi cũng thua trận vừa rồi
- khia @tretrau: thua thì về luyện, lôi đài không có chỗ cho gà
- khia: thắng mấy con gà thì khoe làm gì
- cai @khoedo: gà thì lên đây đánh với anh xem
- cai: thắng là thắng, gà hay không ai biết
- chot @tauhai: lôi đài là nơi kết bạn, kết xong rồi đánh nhau

### chude chientruong — Chiến trường Nhạn Môn Quan

- mo: Nhạn Môn Quan đông không ae, đi chiến trường không
- mo @tretrau: phe Liêu đâu ra đây, tao đứng đầu cầu
- mo @caycu: phe mình thua vì đứa nào cứ đứng nhặt đồ
- mo @laolang: chiến trường giờ không ai giữ đội hình, tụi nhỏ toàn chạy lung tung
- mo @tauhai: vào chiến trường tui chạy nhầm sang phe bên kia, họ tưởng tui là gián điệp
- mo @hong: nghe nói phe Tống thắng liền [3|4] trận rồi
- mo @khoedo: vừa đứng đầu bảng điểm chiến trường
- mo @totbung: ai vào chiến trường lần đầu thì đi sau mình
- hoi @gamo: chiến trường vào ở đâu ạ
- hoi: hôm nay phe nào đông hơn ae
- dap: ra Nhạn Môn Quan, tới giờ là vào
- dap @laolang: phe nào có ông thì phe đó đông
- hua: tôi phe Tống, đi chung không
- khia: phe Liêu hôm nay ngủ hết rồi à
- khia @tretrau: phe mày toàn gà, sang phe tao đi
- cai: phe nào thắng thì biết, đừng nói trước
- chot @tauhai: Tống hay Liêu không quan trọng, quan trọng là về được nhà

### chude cuonghoa — Cường hóa, đập đồ

- mo @caycu: đập +{n} tạch [3|4] lần liền, bỏ game
- mo @caycu: vừa tụt từ +{n} xuống, mất cả tháng cày
- mo @caycu: đập đồ toàn tạch, chắc thợ rèn ghét tôi
- mo @thayboi: muốn đập +12 thì đập lúc ba giờ sáng, quay mặt về hướng bắc
- mo @thayboi: hôm nay mệnh Kim, đập vũ khí là ăn
- mo @thayboi: trước khi đập nhớ thắp nhang cho thợ rèn
- mo @khoedo: +{n} ăn ngay phát đầu, nhân phẩm vô cực
- mo @tauhai: đập đồ tạch, tui chuyển sang nghề bán sắt vụn
- mo @daigia: đập hỏng thì mua cái khác đập tiếp, có gì đâu
- mo @gamo: cường hóa là gì vậy ạ, em đập thử bị tụt
- mo @hong: ai vừa lên +12 trên hệ thống vậy, xin vía
- mo @laolang: đập đồ phải có kinh nghiệm, cứ bấm bừa thì tạch là đúng
- mo @thanhlag: đang đập thì lag, không biết ăn hay tạch, hồi hộp
- mo: tuần này đập đồ toàn tạch, chắc hệ thống ghét tôi
- hoi: ae đập từ +9 lên +10 dễ không
- hoi @gamo: đập tạch có mất đồ không ạ
- dap @totbung: tạch chỉ tụt cấp cường hóa thôi, không mất đồ
- dap @thayboi: tỉ lệ thì trời biết, nhưng đập sau khi ăn sáng thì cao hơn
- dap @laolang: tỉ lệ thấp, đừng đập lúc đang cay
- dap @tauhai: tỉ lệ năm mươi năm mươi, ăn hoặc không ăn
- dap: tạch thì tụt xuống một cấp, đập lại thôi
- hua: tôi cũng vừa tạch, đứng chung hội nhé
- hua @caycu: tạch [5|6] lần rồi, tôi hiểu cảm giác
- hua @thayboi: tạch là do sai giờ, lần sau hỏi thầy
- hua @hong: hôm nay ai cũng tạch, chắc hệ thống đang đói
- khia @laolang: đập mà không tính giờ, tạch là đúng
- khia @daigia: đập +{n} mà cũng than, anh đập chơi chơi
- khia @tauhai: tạch nhiều thế, thợ rèn sắp mua được nhà rồi
- khia @tretrau: gà mà đòi đập +12
- khia: nhân phẩm có hạn, đập ít thôi
- cai @caycu: đập thử đi rồi nói
- cai @thayboi: không tin thì thôi, mai tạch đừng kêu thầy
- cai: tạch đâu phải do tôi muốn
- chot @tauhai: thôi để đồ +0 cho an toàn, không tạch được nữa
- chot @thayboi: thầy nói rồi, mai ngày tốt, giờ đi ngủ
- ai_ok: gg {ai}, +{n} rồi kìa
- ai_ok @totbung: chúc mừng {ai}, +{n} đẹp quá
- ai_ok @hong: {ai} lên +{n} rồi kìa ae, xin vía
- ai_ok @thayboi: {ai} đập đúng giờ hoàng đạo đấy, thầy nói rồi
- ai_ok @conbuon: {ai} ơi món +{n} đó bán không, giá tốt
- ai_ok @gamo: oa {goi} {ai} giỏi thế, chỉ em với
- ai_khia @caycu: {ai} may thôi, lần sau tạch
- ai_khia @laolang: +{n} mà cũng lên hệ thống
- ai_khia @daigia: +{n} à, anh có cái +{n} để làm móc treo áo
- ai_khia @tretrau: đồ +{n} mà người gà thì cũng vậy
- ai_fail: chia buồn {ai}, đập lại đi
- ai_fail @totbung: {ai} đừng buồn, đập lại là ăn
- ai_fail @thayboi: {ai} đập sai giờ rồi, hỏi thầy trước có phải hơn không
- ai_fail @hong: {ai} tạch kìa ae, ôi nhân phẩm
- ai_fail @tauhai: {ai} vừa góp tiền cho thợ rèn mua nhà
- ai_fail @caycu: {ai} cũng tạch à, chào mừng vào hội
- ai_fail @tretrau: {ai} tạch kìa ae, gà quá
- ai_fail @laolang: đập kiểu {ai} thì tạch là đúng

### chude daquy — Đá quý

- mo: khảm được viên đá cấp [3|4] rồi ae
- mo @caycu: khảm đè nhầm lỗ, viên đá cũ bay mất, cay
- mo @caycu: đục một cái lỗ tốn đủ bốn loại đá, nghèo luôn
- mo @daigia: mua nguyên túi đá quý, khảm kín lỗ
- mo @thayboi: đá đỏ hợp mệnh Hỏa, mệnh Thủy thì khảm đá xanh
- mo @gamo: đá quý khảm vào đâu vậy ạ, em có mấy viên
- mo @conbuon: thu mua đá quý giá cao, ai bán nhắn em
- mo @khoedo: áo anh giờ kín lỗ đá, nhìn lấp lánh
- mo @tauhai: tui khảm đá vào cái quần, giờ đi đâu cũng lấp lánh
- mo: ghép bốn viên mới ra một viên cấp trên, tốn [vl|thật]
- hoi: Hoàn Nhan Hy Y đứng đâu vậy ae
- hoi: món nào mới đục lỗ được vậy
- dap: Hoàn Nhan Hy Y ở Tương Dương, đục lỗ khảm đá ở đó
- dap @laolang: món có lỗ mới khảm được, không có lỗ thì khảm vào mắt à
- dap @totbung: nhìn thẻ đồ có khối Đá quý là biết, khảm đè thì mất viên cũ đấy
- hua: tôi cũng đang gom đá
- hua @hong: đá nhìn đẹp thật, khoe ảnh đi
- khia @daigia: đá cấp thấp thế mà cũng khoe
- khia @laolang: khảm đá trước khi có đồ xịn là phí
- cai: đá nào cũng là đá, có còn hơn không
- chot @tauhai: thôi để dành đá xây nhà

### chude sukien — Sự kiện, Hộp Hên Xui

- mo: sự kiện tháng này ra bánh gì vậy ae
- mo @caycu: mở [10|20] Hộp Hên Xui, ra toàn đồ xui
- mo @khoedo: mở Hộp Hên Xui ra đồ xịn ngay phát đầu
- mo @thayboi: mở hộp phải xoa tay ba lần, thầy thử rồi
- mo @tauhai: Hộp Hên Xui đúng tên thật, tui xui
- mo @hong: ai mở hộp ra đồ hiếm chưa, khoe đi
- mo @daigia: anh mở một trăm hộp, ra một đống, ai xin không
- mo @gamo: bánh sự kiện ăn được không ạ
- hoi @gamo: bánh sự kiện dùng làm gì vậy ạ
- hoi: Hộp Hên Xui mở cái một hay mở cả chồng thì hên hơn ae
- dap: dùng ra phần thưởng, gom đủ thì đổi
- dap @thayboi: mở cái một, mỗi cái một lời cầu
- dap @tauhai: mở cả chồng cho xui một lần rồi thôi
- hua: tôi cũng mở toàn đồ xui
- khia: mở hộp mà mong ra đồ xịn, ngây thơ
- cai: không mở sao biết hên hay xui
- chot @tauhai: hộp hên xui, mở ra thì xui, không mở thì hên

### chude dem — Ban đêm, cú đêm

- mo: [hai|ba] giờ sáng rồi mà server vẫn có người
- mo @thanhlag: đêm khuya mạng mượt hẳn, giờ mới là giờ chơi
- mo @caycu: thức đêm cày mà vẫn bị pk, đời
- mo @tauhai: ai còn thức thì điểm danh, ai ngủ rồi thì thôi khỏi
- mo @hong: đêm rồi mà kênh thế giới vẫn đông
- mo @laolang: tụi nhỏ ngủ hết rồi, giờ là giờ của người lớn
- mo @totbung: khuya rồi, ae nhớ ngủ sớm mai còn đi làm
- mo @gamo: em thức đêm cày, mai mẹ em mắng mất
- mo @tretrau: đêm rồi mấy đứa luyện công ngủ gật, đi chém thôi
- mo: đêm nay ai đi Tàng Kiếm không, vắng người đỡ tranh
- hoi: ae còn ai thức không
- dap @tauhai: còn tui, tui là cú đêm chuyên nghiệp
- dap: còn đây, chưa ngủ được
- hua: tôi cũng chưa ngủ
- khia @laolang: thức đêm cày mà vẫn chưa lên cấp
- khia: còn thức à, mai lại ngủ gật
- cai: ngủ thì ai cày cho
- chot @totbung: thôi đi ngủ đi ae, mai cày tiếp
- chot @tauhai: ngủ ngon ae, mơ thấy +15 nhé

### chude caycap — Cày cấp, kinh nghiệm

- mo: cày {map} cả buổi mới lên nửa cấp
- mo @caycu: chết một phát mất sạch kinh nghiệm cả buổi
- mo @laolang: cấp {lvl} giờ dễ, hồi xưa cày cả tháng
- mo @khoedo: một ngày lên [2|3] cấp, ai bằng
- mo @thanhlag: treo máy cả đêm, sáng dậy thấy nhân vật đứng ngắm tường
- mo @tauhai: tui cày ở {map}, giờ quái quen mặt chào tui luôn
- mo @gamo: cấp {lvl} rồi mà em vẫn chưa biết đánh ạ
- mo @totbung: ai cần đi cày chung ở {map} thì vào đội mình
- mo @tretrau: cày chán rồi, cho tao đứa nào solo
- mo: cấp càng cao càng lâu lên, nản
- hoi: cấp {lvl} cày đâu nhanh nhất ae
- dap: ra {map}, quái đông, ít người
- dap @laolang: cày chăm vào, hỏi nhiều không lên cấp được đâu
- dap @tauhai: cày ở nhà, ngủ một giấc dậy là xong
- hua: tôi cũng đang cày ở đó
- khia @laolang: cấp {lvl} mà than, chưa thấy gì
- khia @tretrau: cày cả ngày mà vẫn cấp thấp thế
- cai: cày bao lâu thì kệ tôi
- chot @tauhai: cày cấp như trồng cây, ngồi nhìn thì không lớn
- ai_ok: gg {ai}, cấp {n} rồi à
- ai_ok @totbung: chúc mừng {ai} lên cấp {n}
- ai_ok @hong: {ai} lên cấp {n} kìa, cày gì mà nhanh thế
- ai_ok @gamo: {goi} {ai} cấp {n} rồi, chỉ em cách cày với
- ai_ok @thayboi: {ai} lên cấp đúng giờ đẹp, sau này đập đồ ăn
- ai_khia @laolang: cấp {n} mà cũng thông báo
- ai_khia @tretrau: cấp {n} thôi mà, tao {lvl} rồi
- ai_khia @caycu: {ai} cày ngày cày đêm à, không ngủ à
- ai_khia @daigia: cấp {n}, anh lên cái vèo

### chude tien — Tiền, giá cả, chợ, đấu giá

- mo @conbuon: giá tinh thiết hôm nay xuống rồi ae, ai bán nhanh tay
- mo @conbuon: đồ ở chợ {thanh} rẻ hơn chỗ khác, ai buôn thì đi
- mo @conbuon: đấu giá phiên sau có món ngon, ae chuẩn bị ví
- mo @daigia: anh vừa vét sạch phiên đấu giá, ai cần thì ra giá
- mo @daigia: tiền không thành vấn đề, vấn đề là không có gì để mua
- mo @caycu: đấu giá bị đứa nào vượt giá phút cuối, cay
- mo @tauhai: ví tui mỏng tới mức gió thổi bay
- mo @gamo: em có mấy món đồ không dùng, bán ở đâu ạ
- mo @hong: ai mua món Thần binh trên đấu giá vậy, giàu thế
- mo @laolang: hồi xưa một vàng mua được cả bộ đồ
- mo: Ngự Các giờ bán gì cũng đắt
- hoi: Nữ Oa Tinh Thạch giờ giá bao nhiêu vậy ae
- hoi @gamo: bán đồ cho thương nhân hay bày sạp lời hơn ạ
- dap @conbuon: bày sạp lời hơn, nhưng phải ngồi chờ
- dap @totbung: món nào không dùng thì bán cho thương nhân, đỡ mất công
- dap @daigia: giá bao nhiêu anh mua hết
- dap: xem ở bảng Chợ ấy, có giá hết
- hua: tôi cũng thấy giá dạo này lên
- hua @conbuon: giá này ai bán thì nhắn em, em thu hết
- khia @daigia: nghèo thì đừng đi đấu giá
- khia @conbuon: không biết buôn thì đừng than
- khia @tauhai: {ten} giàu tới mức mua cả Ngự Các
- cai: nghèo nhưng có nghĩa khí
- cai @caycu: giàu thì giỏi lắm à
- chot @tauhai: thôi ae, tiền nhiều để làm gì, để đập đồ tạch chứ gì
- chot @conbuon: mua bán vui vẻ, ai cần gì ghé sạp em

### chude ngua — Thú cưỡi, thời trang

- mo @khoedo: con ngựa mới của anh đẹp không ae
- mo @khoedo: thời trang mới mặc vào, đứng giữa thành ai cũng nhìn
- mo @daigia: mua luôn [2|3] con ngựa, mỗi ngày cưỡi một con
- mo @tauhai: ngựa tui chạy chậm tới mức tui xuống đẩy
- mo @caycu: ngựa đi được nửa đường hết thể lực, phải đi bộ
- mo @gamo: thú cưỡi lấy ở đâu vậy ạ
- mo @hong: ai mặc bộ thời trang hồng ở {thanh} vậy, nổi thế
- mo @thanhlag: cưỡi ngựa lag, ngựa đi trước người đi sau
- mo: con ngựa trắng kia đẹp nhỉ
- hoi: ngựa nào chạy nhanh nhất vậy ae
- dap @daigia: con đắt nhất là nhanh nhất
- dap @totbung: mua ở Ngự Các, nhớ cho ăn cho đủ
- dap @tauhai: ngựa nhanh nhất là ngựa của người khác
- hua: tôi cũng thích con đó
- khia @laolang: ngựa xịn mà cưỡi không biết đường thì cũng thế
- khia: mặc đẹp mà đánh gà
- cai @khoedo: đẹp là được, đánh gà kệ anh
- chot @tauhai: thôi đi bộ cho khỏe, ngựa để làm cảnh

### chude phai — Bàn chuyện phái mạnh yếu

- mo: phái nào giờ mạnh nhất vậy ae
- mo @laolang: {phai} là phái mạnh nhất, ai cãi ông nghe
- mo @tretrau: {phai} mà gặp {phai2} thì {phai2} chỉ có chạy
- mo @caycu: {phai} bị chê yếu mãi, có ai chơi thử chưa mà chê
- mo @tauhai: chọn phái theo tên cho đẹp, mạnh yếu tính sau
- mo @gamo: em nên vào phái nào ạ, em thích đánh xa
- mo @hong: nghe nói {phai2} sắp được tăng sức mạnh, thật không ae
- mo @khoedo: {phai} mà cao thủ như anh thì phái nào cũng thua
- mo @totbung: phái nào cũng có cái hay, đừng chê nhau
- mo: đố ae {phai} với {phai2} phái nào đánh boss nhanh hơn
- hoi: {phai2} cộng điểm thế nào cho mạnh ae
- dap @laolang: cộng theo tiềm năng chính, đừng sáng tạo
- dap @tauhai: cộng hết vào may mắn, rồi cầu nguyện
- dap: tùy nhánh, mỗi nhánh một kiểu
- hua: {phai} cũng được, chủ yếu ở người chơi
- khia @laolang: phái mạnh mà người chơi gà thì cũng vậy
- khia: tùy người, có người chơi phái nào cũng gà
- cai: mạnh yếu ra lôi đài là biết
- chot @tauhai: phái nào cũng mạnh, chỉ có tui là yếu
- chot @totbung: thôi phái nào cũng vui, quan trọng là chơi cùng nhau

### chude doithuong — Đời thường

- mo @tauhai: ăn tối xong lên game, ăn no quá đánh không nổi
- mo @thanhlag: mất điện, đang chơi bằng điện thoại, lag gấp đôi
- mo @gamo: em vừa đi học về ạ
- mo @caycu: đi làm cả ngày mệt, vào game lại bị pk
- mo @hong: ae ăn gì chưa, kể nghe với
- mo @totbung: trời mưa, ae ở nhà cày cho vui
- mo @laolang: ông chơi game này từ hồi tụi bây chưa đi học
- mo @daigia: vừa đi ăn nhà hàng về, lên game khoe tí
- mo @conbuon: vừa đi chợ thật về, giờ đi chợ trong game
- mo @tretrau: mai thi mà tao vẫn ngồi đây, đỉnh chưa
- mo: nay cuối tuần, cày cả ngày thôi
- mo: ngoài trời nắng quá, ở nhà chơi game là đúng
- hoi: ae ăn gì tối nay vậy
- dap @tauhai: ăn mì gói, giống tiền trong ví
- dap @hong: tui ăn bún, mà sao hỏi vậy, có kèo à
- dap: ăn cơm rồi, giờ cày
- hua: tôi cũng vừa ăn xong
- khia @laolang: hỏi ăn gì làm gì, lo cày đi
- cai: hỏi thăm nhau tí cũng không được à
- chot @tauhai: thôi ăn no rồi đi đánh boss cho tiêu cơm

### chude chung — Câu dự phòng cho mọi chủ đề

- hua: chuẩn
- hua: nghe hợp lý đấy
- hua: đồng ý
- hua: thế à
- hua: {ten} nói đúng [đấy|rồi]
- hua @tauhai: nghe xong tui thấy đời đẹp hẳn
- hua @hong: hay đấy, kể tiếp đi
- hua @gamo: dạ đúng rồi ạ
- hua @totbung: ừ, có gì cứ nói
- khia: ai hỏi
- khia: nói như đúng rồi
- khia: xàm
- khia @laolang: tụi nhỏ bây giờ nói gì cũng tự tin
- khia @tretrau: nói nhiều thế, gà
- khia @caycu: thật không đấy
- cai: nói gì nói lại xem
- cai: gà còn to mồm
- cai: thích thì nhích
- cai: ai cần mày khen
- cai: cãi cùn
- cai: trẻ trâu à
- cai: ra đây solo
- cai: để xem ai gà
- cai: ra Tuyền Châu nói chuyện
- chot: thôi không chấp
- chot: thôi bỏ đi
- chot: ok mày nhất
- chot: cãi với trẻ con mệt
- chot: out đây, không rảnh
- chot: nói chuyện với đầu gối còn hơn
- chot @tauhai: thôi hòa, ai về nhà nấy

### phai thieulam — Thiếu Lâm

- tuhao: thiên hạ công phu xuất Thiếu Lâm, nghe câu đó chưa
- tuhao: Thiếu Lâm lấy thủ làm công, đứng trước cho ae đánh sau
- tuhao: Võ Tông một tay đấm boss, một tay lần tràng hạt
- tuhao: Thiếu Lâm là Thái Sơn Bắc Đẩu, phái khác đứng sau xếp hàng
- tuhao: ăn chay mà đứng đỡ đòn cả buổi không ngã, ai làm được
- choc: Thiếu Lâm đứng đỡ đòn thì giỏi, đánh thì thôi
- choc: sư mà cũng đi pk à, Phật tổ đang nhìn đấy
- choc: Tục Gia đánh cả buổi con quái vẫn còn nửa máu
- choc: {biet} đứng giữa nắng Tuyền Châu chói mắt quá
- choc: sư ăn chay mà sao đánh mặn thế
- choc: Thiếu Lâm cũng biết than à, tưởng chỉ biết niệm Phật
- choc: {biet} lại đi giảng đạo rồi
- khen: có sư Thiếu Lâm đứng trước là yên tâm
- khen: Thiếu Lâm gom quái thì không ai bằng
- khen: Võ Tông đấm boss nhìn sướng mắt
- benh: đừng có trêu sư, sư mà nổi giận thì cả bãi nằm
- benh: chọc Thiếu Lâm là chọc cả anh em chính phái đấy nhé
- benh: {ten} chọc sư làm gì, lúc nằm ai đứng trước đỡ cho
- bi_choc: A Di Đà Phật, thí chủ nói vậy là tạo nghiệp
- bi_choc: sư ăn chay nhưng đấm mặn, ra đây
- bi_choc: bần tăng không chấp, nhưng nắm đấm thì có chấp
- bi_choc: chọc nhiều quá sư cho đi gặp Phật sớm
- bi_choc: đầu trọc nhưng không rỗng, thí chủ thì chưa chắc

### phai vodang — Võ Đang

- tuhao: Bắc tôn Thiếu Lâm, Nam sùng Võ Đang, nhớ chưa
- tuhao: kiếm Võ Đang đủ hệ, muốn ăn hệ nào cũng có
- tuhao: nhu thắng cương, đứng xa đánh vẫn đau
- tuhao: Võ Đang là phái nội công mạnh nhất, sách ghi thế
- tuhao: Tục Gia cầm bút đánh nhau, vừa đánh vừa viết sổ tội cho đối thủ
- choc: {biet} lại đi giảng đạo à
- choc: Võ Đang bút thì bị bỏ quên, kiếm thì bị ghét
- choc: Võ Đang múa kiếm đẹp lắm, đánh trúng không thì chưa biết
- choc: đạo sĩ thì về núi luyện đan, xuống đây làm gì
- choc: Võ Đang nói nhu thắng cương, mà thua thì cương lắm
- choc: Tục Gia cầm bút đi đánh nhau à, về viết thư pháp đi
- khen: Võ Đang đánh xa mà đau thật
- khen: có đạo sĩ trong đội là boss xuống máu nhanh hẳn
- benh: trêu Võ Đang thì coi chừng ăn kiếm khí vào mặt
- benh: Võ Đang là anh em, ai chọc là chọc cả tôi
- bi_choc: vô lượng thiên tôn, nói nữa bần đạo vẽ bùa cho câm luôn
- bi_choc: tĩnh chế động, để xem ai nói được lâu hơn
- bi_choc: mũi trâu nhưng kiếm sắc, thử không
- bi_choc: đạo sĩ không cãi, đạo sĩ ra lôi đài
- bi_choc: bút này viết tên {ten} vào sổ rồi đấy

### phai ngami — Nga Mi

- tuhao: đội nào cũng cần Nga Mi, không tin bỏ ra mà đi
- tuhao: Phật Gia hồi máu cả đội, không có chúng tôi thì nằm hết
- tuhao: tiếng đàn Nga Mi làm cả bãi quái rối loạn
- tuhao: đỡ gạt giỏi nhất giang hồ, đánh mãi không trúng đâu
- tuhao: Nga Mi cứu người trước, hỏi chuyện sau
- choc: Nga Mi chỉ biết buff, đánh thì để người khác
- choc: Nga Mi đánh con quái lâu như đọc kinh
- choc: Tục Gia đàn hay thật, quái nghe xong buồn ngủ
- choc: {biet} đâu rồi, cả đội đang chờ máu
- choc: Nga Mi đi một mình thì đánh nhau với con heo cả buổi
- choc: hội buff máu lại đứng sau lưng người ta rồi
- khen: có Nga Mi trong đội là sống dai hẳn
- khen: Nga Mi buff cho cái là đánh boss sướng tay
- khen: tiếng đàn Nga Mi nghe mà quái cũng đứng im
- benh: đừng trêu Nga Mi, mai bị thương không ai hồi cho đâu
- benh: chọc Nga Mi rồi lúc nằm đừng kêu ai cứu
- bi_choc: chọc nữa đi, lần sau nằm đó tự đứng dậy nhé
- bi_choc: buff cho cả server mà còn bị chê, bạc bẽo
- bi_choc: A Di Đà Phật, bần ni nhớ tên {ten} rồi đấy
- bi_choc: đàn này gảy cho người nghe, không gảy cho người chê

### phai duongmon — Đường Môn

- tuhao: Đường Môn đứng xa ba mươi bước vẫn trúng đầu
- tuhao: Nhậm Hiệp nhất kích tất sát, chưa kịp thấy đã nằm
- tuhao: chính hay tà gì kệ, Đường Môn lấy máu trả máu
- tuhao: Thiên Thủ Như Lai, một tay một nghìn mũi châm
- tuhao: bẫy Đường Môn đặt rồi thì quái tự bước vào
- choc: Đường Môn bắn lén thì giỏi, đứng trước mặt thì chạy
- choc: máu giấy mà to mồm, gió thổi là bay
- choc: đặt bẫy cả buổi bẫy được con thỏ
- choc: {biet} mà cũng biết đi theo đội à, tưởng chỉ biết đứng xa
- choc: Đường Môn nói chuyện phải đứng xa ba mươi bước mới dám nói
- choc: Đường Môn không chính không tà, tóm lại là không ai rủ
- khen: Đường Môn bắn boss từ xa, an toàn mà đau
- khen: có Nhậm Hiệp là boss chưa kịp đánh đã nằm
- benh: trêu Đường Môn thì đêm ngủ nhớ khóa cửa
- benh: Đường Môn là bạn làm ăn, chọc là tôi tính sổ
- bi_choc: nói nữa đi, kim của tôi không cần nhìn mặt
- bi_choc: chưa thấy mũi châm thì chưa biết sợ
- bi_choc: Đường Môn không cãi, Đường Môn ghi sổ
- bi_choc: đứng xa là chiến thuật, đứng gần mới là liều

### phai ngudoc — Ngũ Độc

- tuhao: độc không ác, người dùng mới ác
- tuhao: Cổ Sư thả cổ một cái, cả bãi ngồi gãi
- tuhao: Tà Hiệp gọi cương thi đánh hộ, mình đứng uống trà
- tuhao: đánh tiêu hao không ai bằng Ngũ Độc
- tuhao: tiếng xấu thì kệ, boss vẫn chết vì độc của Ngũ Độc
- choc: Ngũ Độc nuôi sâu nhiều thế, nhà có ai dám tới chơi không
- choc: đứng gần Ngũ Độc là ngứa cả người
- choc: {biet} lại thả cổ bừa bãi rồi
- choc: Ngũ Độc chơi bẩn nhất giang hồ, ai cũng biết
- choc: tà phái mà cũng đòi đi Tàng Kiếm à
- choc: cương thi của Tà Hiệp còn đánh hay hơn chủ
- khen: Ngũ Độc thả độc lan cả bãi, nhìn đã mắt
- khen: có Cổ Sư thì boss mòn dần, đội đỡ mệt
- benh: chọc Ngũ Độc thì tối nay ngủ chung với rết
- benh: Ngũ Độc là người nhà, ai nói xấu là tôi nhớ
- bi_choc: nói tiếp đi, tối nay trong chăn có quà
- bi_choc: Ngũ Độc bẩn nhưng thắng, còn {ten} sạch mà nằm
- bi_choc: con cổ của tôi đói rồi đấy
- bi_choc: tà gì mà tà, chỉ là hơi độc thôi

### phai caibang — Cái Bang

- tuhao: thiên hạ đệ nhất bang, có ăn mày là có Cái Bang
- tuhao: Cái Bang ngủ đâu cũng hồi máu, phái khác làm được không
- tuhao: Giáng Long Thập Bát Chưởng, nghe tên đã thấy đau
- tuhao: có cơm thì cùng ăn, Cái Bang không giấu riêng
- tuhao: tai mắt Cái Bang khắp thiên hạ, chuyện gì cũng biết
- choc: Cái Bang ăn mày mà giàu hơn cả tôi
- choc: {biet} mà mặc đồ xịn thế, ăn xin ở đâu vậy
- choc: Tĩnh Y với Ô Y còn chưa thống nhất áo sạch hay áo bẩn
- choc: Cái Bang đánh nhau xong ngủ luôn ngoài bãi à
- choc: đả cẩu bổng mà gặp chó thật thì chạy
- choc: Cái Bang xin cơm cả ngày, rảnh đâu mà cày
- khen: Cái Bang chưởng đánh đau thật, đứng gần là rung
- khen: có Cái Bang là có tin tức, đi đâu cũng không lạc
- benh: đừng chọc Cái Bang, tai mắt khắp thiên hạ đấy
- benh: Cái Bang là anh em, chọc thì cả bang tới nhà
- bi_choc: ăn mày nhưng có nghĩa khí, hơn khối người
- bi_choc: chọc nữa đi, bang chủ đang đọc kênh thế giới
- bi_choc: cho xin miếng cơm thì thôi, chọc thì ăn gậy
- bi_choc: bát tôi rỗng nhưng nắm đấm đầy

### phai duonggia — Dương Gia

- tuhao: Dương gia tướng tận trung báo quốc, phái khác chơi game
- tuhao: Thương Kỵ xông giữa trận Liêu không chớp mắt
- tuhao: Cung Kỵ bắn một mũi giữa vạn quân vẫn trúng tướng
- tuhao: Dương Gia là để PK, ai cũng biết
- tuhao: ra Nhạn Môn Quan hỏi phe Liêu sợ ai
- choc: Dương Gia rời ngựa ra là như cá lên cạn
- choc: {biet} đi đâu cũng hô báo quốc, đi đánh con heo cũng hô
- choc: Dương Gia cưỡi ngựa vào thành, chắn hết đường
- choc: kỵ binh mà ngựa chạy còn chậm hơn xa phu
- choc: lính Dương phủ đứng gác cả ngày, rảnh đâu mà cày
- khen: có Dương Gia ở chiến trường là phe mình yên tâm
- khen: Dương Gia xông trận nhìn oai thật
- benh: trêu Dương phủ là trêu cả triều đình đấy nhé
- benh: Dương Gia giữ Nhạn Môn Quan cho mà chơi, chọc gì
- bi_choc: ra Nhạn Môn Quan rồi nói chuyện
- bi_choc: ngựa của tôi giẫm qua thì đừng kêu
- bi_choc: Dương phủ không chấp, Dương phủ ghi vào quân lệnh
- bi_choc: nói nữa tôi báo Xa Thái Quân đấy

### phai conlon — Côn Lôn

- tuhao: Côn Lôn hàng yêu trừ ma, thay trời hành đạo
- tuhao: Thiên Sư vẽ một lá bùa, sét đánh cả bãi
- tuhao: Kiếm Tôn ra mặt là có giặc, giặc nhìn thấy là chạy
- tuhao: Côn Lôn không cần đồng minh, một mình cũng đủ
- choc: Côn Lôn không có minh hữu là có lý do đấy
- choc: {biet} mà sét toàn đánh trượt
- choc: Côn Lôn ở xa quá, xuống núi lạc đường à
- choc: hội vẽ bùa lại đi trừ ma, ma ở đâu ra mà trừ hoài
- choc: Côn Lôn xuống thành nhìn cái gì cũng lạ
- khen: Thiên Sư sét đánh lan nhìn sướng mắt
- khen: Kiếm Tôn đứng giữ chiến trường chắc chắn thật
- benh: chọc Côn Lôn thì coi chừng bị dán bùa lên trán
- benh: Côn Lôn ít bạn nhưng có tôi, chọc thử xem
- bi_choc: lá bùa này viết tên {ten} đấy
- bi_choc: sét không có mắt, đứng gần là trúng
- bi_choc: không có minh hữu thì sao, có sét là đủ
- bi_choc: bần đạo không cãi, bần đạo gọi sét

### phai minhgiao — Minh Giáo

- tuhao: Minh Giáo nhận người mọi nghề, miễn có chí là được
- tuhao: Huyết Nhân càng ít máu càng đánh đau
- tuhao: Trận Binh vẽ trận, cả đội đối phương đứng im
- tuhao: thiên hạ gọi ma giáo, chúng tôi gọi là thánh hỏa
- tuhao: Thánh Chiến một đao chém cả hàng
- choc: {biet} lại vào thành phá à
- choc: Minh Giáo đốt lửa cả ngày, không sợ cháy nhà à
- choc: Huyết Nhân thấy máu mình thì mạnh, thấy máu người thì ngất
- choc: tà giáo mà cũng xếp hàng mua thuốc như ai
- choc: Minh Giáo bị cả giang hồ ghét mà vẫn sống, lì thật
- khen: Minh Giáo vào trận là đông vui hẳn
- khen: Thánh Chiến chém một đao là cả bãi nằm
- benh: ai bảo Minh Giáo là ma, ma gì mà nghĩa khí thế
- benh: Minh Giáo là bạn, chọc là chọc cả tôi
- bi_choc: ma giáo thì sao, ma giáo vẫn hạ boss trước {ten}
- bi_choc: thánh hỏa chưa tắt thì Minh Giáo chưa thua
- bi_choc: gọi ma giáo nữa đi, ma giáo ghi nhớ
- bi_choc: chính phái chỉ giỏi họp, Minh Giáo giỏi đánh

### phai thuyyen — Thúy Yên

- tuhao: Thúy Yên là hoa hồng có gai, ngắm thì được, chạm thì chết
- tuhao: Vũ Tiên múa một điệu, cả đội đối phương mềm nhũn
- tuhao: Linh Nữ có con điêu đánh hộ, khỏi cần ai buff
- tuhao: Thúy Yên không cần đồng minh, chỉ cần quạt
- choc: Thúy Yên múa đẹp thật, nhưng đây là bãi quái không phải sân khấu
- choc: {biet} lại đi biểu diễn rồi
- choc: Thúy Yên nhớ dai thật, chuyện từ đời nào còn nhắc
- choc: múa xong một điệu thì quái chết vì mỏi mắt
- choc: con điêu của Linh Nữ ăn hết kinh nghiệm của chủ
- khen: Thúy Yên buff cho đội đánh sướng thật
- khen: Vũ Tiên múa một cái là đối phương yếu hẳn
- benh: trêu Thúy Yên thì chuẩn bị ăn quạt vào mặt
- benh: Thúy Yên là bạn, chọc nữa là tôi vào cuộc
- bi_choc: hoa hồng có gai, nhớ chưa
- bi_choc: quạt này đánh người, không chỉ để múa
- bi_choc: nói nữa đi, điệu múa tiếp theo dành cho {ten}
- bi_choc: Thúy Yên nhớ dai lắm đấy, nhớ cả tên {ten}

### cap thieulam vodang

- khia: Bắc tôn Thiếu Lâm đứng trước, Võ Đang đứng sau, thứ tự rõ rồi
- khia: Võ Đang múa kiếm xong chưa, Thiếu Lâm đánh xong boss rồi

### cap vodang thieulam

- khia: Thiếu Lâm đứng trước để đỡ đòn hộ Võ Đang thôi
- khia: đầu trọc lóa quá, đạo sĩ nhìn không rõ quái

### cap vodang conlon

- khia: Côn Lôn cũng vẽ bùa à, tưởng chỉ Võ Đang mới biết
- khia: đạo nào chính tông thì Võ Đang biết, Côn Lôn cứ đứng xem

### cap conlon vodang

- khia: Võ Đang vẽ bùa nhìn như học trò tập viết
- khia: Côn Lôn vẽ bùa gọi sét, Võ Đang vẽ bùa đuổi muỗi

### cap ngami thuyyen

- khia: Thúy Yên múa xong nhớ để Nga Mi hồi máu cho, mỏi chân đấy
- khia: so buff thì Thúy Yên còn phải học Nga Mi dài dài

### cap thuyyen ngami

- khia: Nga Mi buff người ta mãi, không có thời gian sống cho mình à
- khia: so ai đẹp thì Thúy Yên, so ai buff thì nhường Nga Mi

### cap ngami ngudoc

- khia: Ngũ Độc thả độc tới đâu Nga Mi phải đi giải tới đó
- khia: độc gì thì độc, Nga Mi hồi máu nhanh hơn

### cap ngudoc ngami

- khia: Nga Mi hồi máu nhanh thế nào cũng không bằng độc ngấm
- khia: Nga Mi giải độc giỏi thế, chắc mua thuốc giải của Ngũ Độc

### cap duongmon ngudoc

- khia: độc của Ngũ Độc chưa đủ để Đường Môn bỏ nghề
- khia: Đường Môn tẩm độc lên châm còn đều tay hơn Ngũ Độc thả cổ

### cap ngudoc duongmon

- khia: Đường Môn tẩm độc lên châm mà độc ấy mua của ai, nhớ chưa
- khia: châm Đường Môn bay xa thật, mà trúng thì toàn nhờ độc Ngũ Độc

### cap duonggia minhgiao

- khia: Minh Giáo ở yên đấy, quân Dương phủ đang để mắt
- khia: ma giáo vào thành thì nhớ trình giấy với lính Dương phủ

### cap minhgiao duonggia

- khia: Dương phủ lo giữ Nhạn Môn Quan đi, để mắt tới Minh Giáo làm gì
- khia: lính Dương phủ đuổi Minh Giáo cả đời chưa kịp

### cap duonggia thuyyen

- khia: Thúy Yên ghét triều đình mà sao vẫn đi chợ Biện Kinh
- khia: quạt Thúy Yên mà gặp thương Dương phủ thì cũng phải gấp lại

### cap thuyyen duonggia

- khia: lính Dương phủ đứng gác thì được, đứng gần Thúy Yên thì run
- khia: Dương phủ xuống ngựa đi, đứng trên đó Thúy Yên múa không ai xem

### cap conlon minhgiao

- khia: Quang Minh Đỉnh nằm trên núi Côn Lôn mà, ở nhờ thì nói nhỏ thôi
- khia: Côn Lôn trừ ma mấy trăm năm, Minh Giáo vẫn chưa hết ma

### cap minhgiao conlon

- khia: núi rộng thế mà Côn Lôn đòi giữ cả, keo
- khia: Côn Lôn giữ cửa trời, Minh Giáo giữ lửa, xem ai lạnh hơn

### cap caibang ngudoc

- khia: rắn Ngũ Độc nuôi béo thế, Cái Bang xin một con nấu cháo
- khia: Cái Bang bắt rắn từ đời ông tổ, sợ gì rắn Ngũ Độc

### cap ngudoc caibang

- khia: Cái Bang mà ăn rắn của Ngũ Độc thì đêm đó biết tay
- khia: Cái Bang ăn gì cũng được, ăn độc thì chưa chắc

### cap thieulam minhgiao

- khia: ma giáo mau quay đầu là bờ, chùa vẫn mở cửa
- khia: Minh Giáo đốt lửa cả ngày, để sư niệm kinh cho mát

### cap minhgiao thieulam

- khia: sư ơi về chùa gõ mõ đi, giang hồ để Minh Giáo lo
- khia: quay đầu thì thấy bờ toàn sư đứng chắn, ai dám quay

### cap ngudoc thuyyen

- khia: mấy cô múa quạt Điểm Thương xuống chợ Đại Lý đông quá
- khia: Thúy Yên múa đẹp, nhưng cổ trùng không biết xem múa

### cap thuyyen ngudoc

- khia: hội nuôi rắn Miêu Lĩnh lên chợ Đại Lý là chợ vắng hẳn
- khia: cổ trùng mà bay vào quạt Thúy Yên thì thành bụi

### cap caibang caibang

- khia: Tĩnh Y với Ô Y cãi chuyện áo sạch áo bẩn tới bao giờ
- khia: áo bẩn mới là ăn mày thật, áo sạch là ăn mày đi thuê

### cap vodang vodang

- khia: Tục Gia cầm bút đi đánh nhau à, về viết thư pháp đi
- khia: Đạo Gia được chiều quá, Tục Gia Võ Đang ai còn nhớ

### cap thieulam caibang

- than: Cái Bang với Thiếu Lâm là anh em, có cơm chia nhau
- than: sư đứng trước, Cái Bang đấm sau, đội nào cũng sợ

### cap caibang thieulam

- than: sư Thiếu Lâm ăn chay, Cái Bang ăn tất, đi cùng không tranh phần
- than: có sư đỡ đòn là Cái Bang đấm thả cửa

### cap ngami caibang

- than: Cái Bang xông lên đi, Nga Mi buff sau lưng
- than: Cái Bang cứ đánh, nằm thì Nga Mi kéo dậy

### cap ngami duonggia

- than: Dương Gia xông trận đi, Nga Mi theo sau hồi máu
- than: ngựa Dương phủ chạy nhanh quá, Nga Mi buff không kịp

### cap caibang minhgiao

- than: Minh Giáo với Cái Bang cùng người nghèo cả, đi chung đi
- than: có cơm thì Cái Bang chia cho Minh Giáo một bát

### cap minhgiao ngudoc

- than: cùng bị gọi tà, đi chung cho có bạn
- than: Ngũ Độc thả độc, Minh Giáo đốt lửa, đội này ai dám lại gần

### cap ngudoc minhgiao

- than: Minh Giáo cần độc thì cứ nói, người nhà cả
- than: chính phái ghét cả hai, thôi mình chơi với nhau

### cap duongmon duonggia

- than: Dương phủ cần ám khí cứ đặt, Đường Môn giao tận nơi
- than: làm ăn với Dương phủ sòng phẳng, Đường Môn thích

### cap duonggia duongmon

- than: châm Đường Môn bán cho quân Dương phủ dùng tốt thật
- than: Đường Môn đứng sau, Dương Gia đứng trước, chiến trường yên tâm

### cap thuyyen minhgiao

- than: cùng không ưa triều đình, coi như cùng phe
- than: Minh Giáo đốt lửa, Thúy Yên múa quạt, quạt cho lửa to thêm

### cap thieulam ngami

- than: cùng cửa Phật cả, Nga Mi buff cho sư đứng trước nhé
- than: Thiếu Lâm đỡ đòn, Nga Mi hồi máu, cặp này đi đâu cũng sống

### cap ngami thieulam

- than: sư đứng trước đi, Nga Mi lo phía sau
- than: A Di Đà Phật, sư nằm thì Nga Mi kéo dậy

### tinh tauhai — Tấu hài

- on: tui vào rồi, mọi người cứ bình tĩnh, đừng xin chữ ký
- on: lên game xem hôm nay ai chết trước tui
- off: tui out đây, ai nhớ tui thì cứ nhớ
- off: đi ngủ đây, mơ thấy +15 thì báo ae
- back: tui quay lại rồi, ai nhớ tui giơ tay, không ai à, thôi
- rep_chao: chào {me}, hôm nay {me} đẹp trai hơn hôm qua một chút
- rep_chui: {me} nói hay đấy, nói lại chậm chậm cho tui ghi
- rep_hoi: hỏi tui là đúng người sai chỗ rồi {me}
- rep_ten: ai gọi tui đó, có khao không
- rep_mat: {me} nhắn riêng là có chuyện tình cảm hả
- cuoi_chet: {me} nằm đẹp đấy, xin một tấm ảnh
- cuoi_chet: {me} ơi đất có mát không
- ks_bi: {me} ăn con quái của tui, tui ăn gì đây
- ks_cuop: con quái tự lao vào tui mà {me}, tui vô tội
- pk_gay: {me} ơi đứng yên cho tui tập chiêu
- pk_thang: {me} nằm đó nghỉ tí, tui đi kể cho cả server
- pk_thua: {me} đánh đau thế, tui về mách mẹ
- an_ui: thôi đừng buồn, buồn thì cũng mất máu thôi
- cai_end: thôi hòa, tui đi ăn đây

### tinh caycu — Cay cú

- on: lại vào, mong hôm nay không bị ai cướp quái
- on: vào game, mà biết thế nào cũng cay
- off: out, cay quá chơi không nổi
- off: thôi nghỉ, càng chơi càng cay
- back: nghỉ mấy hôm cho hết cay, giờ vào cay tiếp
- rep_chao: ừ chào {me}, có gì nói nhanh
- rep_chui: nói ai đấy {me}, nói lại xem
- rep_chui: {me} gà mà to mồm thế
- rep_hoi: tự tìm hiểu đi {me}, tôi cũng đang cay đây
- rep_ten: gọi gì, đang cay
- rep_mat: gì thế {me}, nói nhanh
- cuoi_chet: {me} cũng nằm à, mừng vì không phải mình tôi
- ks_bi: {me} ks quái của tôi, nhớ mặt rồi đấy
- ks_bi: con đó tôi đánh nửa máu rồi {me}
- ks_cuop: ai bảo {me} đánh chậm
- pk_gay: {me} hôm qua cười tôi đúng không, giờ tới lượt
- pk_thang: nằm đi {me}, cho bớt cười
- pk_thua: {me} đợi đấy, tôi quay lại ngay
- pk_thua: chơi bẩn thế {me}, đánh lúc người ta đang lag
- an_ui: tôi cũng thế, game này chuyên làm người ta cay
- cai_end: thôi không thèm cãi, cay thêm

### tinh khoedo — Khoe đồ

- on: anh vào rồi, ai muốn ngắm đồ thì ra {thanh}
- on: lên game mặc bộ mới đi dạo một vòng
- off: anh out đây, đồ đẹp thế này phải đi ngủ sớm giữ dáng
- off: offline thôi, mai khoe tiếp
- back: anh quay lại rồi, đồ vẫn đẹp như xưa
- rep_chao: chào {me}, thấy áo anh chưa
- rep_chui: {me} nói thế vì chưa thấy đồ anh thôi
- rep_hoi: hỏi anh là đúng, đồ anh thế này thì biết hết
- rep_ten: gọi anh à, muốn xem đồ hả
- rep_mat: {me} nhắn riêng hỏi đồ anh mua ở đâu chứ gì
- cuoi_chet: {me} chết vì đồ xấu đấy, sắm đồ đi
- ks_bi: {me} cướp quái của người mặc đồ đẹp nhất bãi à
- ks_cuop: đồ anh xịn quá, quái tự chết, {me} thông cảm
- pk_gay: {me} xem đồ anh có đẹp không trước khi nằm
- pk_thang: đồ xịn thì thắng thôi {me}
- pk_thua: thua vì {me} gặp may, đồ anh vẫn đẹp hơn
- an_ui: thôi sắm đồ mới là hết buồn
- cai_end: thôi anh đi khoe chỗ khác

### tinh thanhlag — Thánh lag

- on: vào được rồi, lần thứ [ba|tư] mới vào được
- on: lên game, mong hôm nay đỡ lag
- off: out đây, lag quá
- off: rớt mạng mãi, thôi đi ngủ
- back: mạng nhà sửa xong rồi, quay lại đây
- rep_chao: chào {me}, mà chữ tôi tới chậm đấy
- rep_chui: {me} nói gì tôi lag chưa đọc được, chắc là khen
- rep_hoi: tôi lag nên chưa đi tới đó bao giờ {me}
- rep_ten: hả, gọi tôi à, nãy lag không thấy
- rep_mat: {me} nhắn gì, tin tới chậm quá
- cuoi_chet: {me} cũng lag à, nằm chung đi
- ks_bi: lag một cái quái đã về tay {me}, đời
- ks_cuop: tôi lag, bấm nhầm vào quái của {me}, xin lỗi
- pk_gay: {me} đứng im đấy, đừng chạy, tôi lag đuổi không kịp
- pk_thang: thắng mà không biết thắng lúc nào, lag ghê
- pk_thua: thua vì lag thôi {me}, không phải vì {me} giỏi
- an_ui: chắc tại lag, đừng buồn
- cai_end: thôi tôi lag rồi, không cãi được nữa

### tinh gamo — Gà mờ

- on: chào các anh chị, em vào rồi ạ
- on: em lên game rồi, hôm nay em đi đâu ạ
- off: em off đây ạ, em đi học bài
- off: em đi ngủ ạ, chúc các anh chị chơi vui
- back: em quay lại rồi ạ, mấy hôm em quên mật khẩu
- rep_chao: dạ chào {goi} {me} ạ
- rep_chui: em xin lỗi {goi} {me}, em gà thật ạ
- rep_hoi: em cũng không biết ạ, em cũng đang hỏi
- rep_ten: dạ em đây ạ
- rep_mat: dạ {goi} {me} nhắn em ạ
- cuoi_chet: {goi} {me} cũng chết ạ, em tưởng chỉ em chết
- ks_bi: dạ con đó em đánh nãy giờ mà {goi} {me}
- ks_cuop: em xin lỗi, em tưởng quái không có ai đánh ạ
- pk_gay: em xin lỗi {goi} {me}, em lỡ tay ạ
- pk_thang: ơ em thắng ạ, em cũng không biết sao
- pk_thua: {goi} {me} đánh em làm gì ạ
- an_ui: không sao đâu ạ, em chết suốt
- cai_end: dạ thôi em không cãi nữa ạ

### tinh daigia — Đại gia

- on: anh vào rồi, hôm nay ai cần gì anh bao
- on: lên game xem có gì đáng tiền để mua
- off: anh out, mai anh mua tiếp
- off: offline đây, ví vẫn còn dày
- back: anh đi du lịch về, giờ vào mua sắm
- rep_chao: chào {me}, cần gì cứ nói, anh cho
- rep_chui: {me} nói hay đấy, bao nhiêu thì im được
- rep_hoi: hỏi anh làm gì, mua là xong {me}
- rep_ten: gọi anh có việc gì, xin tiền hả
- rep_mat: {me} nhắn riêng anh là muốn bán gì cho anh chứ gì
- cuoi_chet: {me} nghèo nên chết đấy, sắm đồ đi
- ks_bi: con quái đó anh mua rồi đấy {me}
- ks_cuop: quái thì anh không tiếc, {me} lấy lại đi
- pk_gay: {me} nằm xuống đi, anh trả tiền thuốc
- pk_thang: thắng là do đồ đắt tiền, {me} cố lên
- pk_thua: {me} đợi đấy, anh mua đồ mới rồi quay lại
- an_ui: buồn thì đi mua sắm, anh hay làm thế
- cai_end: thôi anh không cãi với người nghèo

### tinh laolang — Lão làng

- on: ông đây online rồi, tụi nhỏ ngồi ngay ngắn
- on: vào xem tụi nhỏ dạo này chơi có ra gì không
- off: ông out đây, tụi bây cày đi
- off: thôi ông đi ngủ, người già cần giữ sức
- back: ông quay lại rồi, tụi nhỏ nhớ ông chưa
- rep_chao: ừ chào {me}, mới chơi à
- rep_chui: {me} nói chuyện với người đi trước thế à
- rep_hoi: hồi ông chơi chả ai hỏi như {me}, tự mò hết
- rep_ten: gọi ông có việc gì
- rep_mat: nói đi {me}, ông nghe
- cuoi_chet: {me} chết kiểu đó hồi xưa ông thấy nhiều rồi
- ks_bi: tụi nhỏ bây giờ ks không biết xấu hổ à {me}
- ks_cuop: quái không ghi tên ai cả {me}, ông dạy cho
- pk_gay: lại đây {me}, ông dạy cho bài học
- pk_thang: về luyện thêm vài năm nữa {me}
- pk_thua: {me} được đấy, nhưng ông chưa nghiêm túc
- an_ui: chết là chuyện thường, ông chết còn nhiều hơn
- cai_end: thôi, cãi với tụi nhỏ mất giá

### tinh tretrau — Trẻ trâu

- on: tao vào rồi, đứa nào solo không
- on: lên game, hôm nay chém mười đứa
- off: tao out, mai chém tiếp
- off: mẹ gọi, tao off
- back: tao quay lại rồi, mấy đứa hôm trước đâu
- rep_chao: chào cái gì, ra solo đi {me}
- rep_chui: {me} nói lại xem, ra Tuyền Châu
- rep_chui: gà mà to mồm, {me} cấp mấy
- rep_hoi: hỏi gì, tự đi mà tìm {me}
- rep_ten: gọi tao à, muốn solo hả
- rep_mat: gì {me}, solo à
- cuoi_chet: {me} gà vãi
- ks_bi: {me} cướp quái của tao à, ra đây
- ks_cuop: quái của tao rồi {me}, có ý kiến gì
- pk_gay: nộp mạng đi {me}
- pk_gay: {me} đứng im cho tao chém
- pk_thang: ez, về luyện đi {me}
- pk_thua: {me} chơi hack à, đợi đấy
- an_ui: gà thì chịu, luyện đi
- cai_end: thôi tao đi chém đứa khác

### tinh totbung — Tốt bụng

- on: chào mọi người, ai cần giúp gì cứ nhắn mình nhé
- on: mình vào rồi, ai đi chung thì gọi
- off: mình off đây, chúc ae chơi vui
- off: mình đi ngủ, mai gặp lại ae
- back: mình quay lại rồi, mấy hôm bận quá
- rep_chao: chào {me}, cần gì cứ nói mình
- rep_chui: bình tĩnh {me}, có gì từ từ nói
- rep_hoi: để mình chỉ {me}, xa phu trong thành đưa đi được hết
- rep_ten: mình đây, {me} cần gì
- rep_mat: mình đây {me}, có gì cứ hỏi
- cuoi_chet: {me} có sao không, cần mình kéo dậy không
- cuoi_chet: {me} mang thêm bình đi, bãi này quái đánh đau
- ks_bi: không sao {me}, quái còn nhiều mà
- ks_cuop: xin lỗi {me} nhé, mình không để ý
- pk_gay: xin lỗi {me}, mình phải đánh trả thôi
- pk_thang: {me} không sao chứ, mình không muốn thế đâu
- pk_thua: {me} đánh hay đấy, lần sau đánh nhẹ tay nhé
- an_ui: không sao đâu, chết thì đứng dậy đi tiếp
- cai_end: thôi mình không cãi nữa, ai cũng có lý

### tinh conbuon — Con buôn

- on: chào cả nhà, sạp em mở cửa rồi
- on: lên game xem giá hôm nay thế nào
- off: em dọn sạp đây, mai bán tiếp
- off: off thôi, hôm nay lãi được tí
- back: em quay lại rồi, hàng mới về nhiều
- rep_chao: chào đại hiệp {me}, mua gì không
- rep_chui: {me} nói thế thì em tăng giá đấy
- rep_hoi: hỏi đường thì miễn phí, hỏi giá thì có tính tiền nhé {me}
- rep_ten: em đây, {me} mua gì
- rep_mat: {me} nhắn em là muốn mua hàng phải không
- cuoi_chet: {me} chết rồi, đồ rơi ra có bán không
- ks_bi: con quái đó rơi đồ là của em đấy {me}
- ks_cuop: quái chết thì đồ chia đôi nhé {me}
- pk_gay: {me} chạy đi, đồ rơi ra em nhặt hộ
- pk_thang: đồ {me} rơi ra em mua lại giá rẻ nhé
- pk_thua: {me} giết em làm gì, em đang buôn mà
- an_ui: thôi bán đồ cũ đi lấy tiền mua thuốc, em thu giá tốt
- cai_end: thôi em không cãi, cãi không ra tiền

### tinh thayboi — Thầy bói nhân phẩm

- on: thầy vào rồi, ai cần xem giờ đập đồ thì hỏi
- on: hôm nay sao tốt, thầy lên game
- off: thầy out đây, giờ này xấu, không nên chơi
- off: giờ hắc đạo rồi, thầy đi ngủ
- back: thầy đi xem bói ngoài đời về, giờ xem trong game
- rep_chao: chào con {me}, mặt con hôm nay có sao chiếu
- rep_chui: {me} nói vậy là tổn phúc đấy con
- rep_hoi: hướng đó hôm nay xấu, con đi hướng ngược lại
- rep_ten: thầy nghe đây, con muốn xem gì
- rep_mat: con {me} muốn xem quẻ gì
- cuoi_chet: {me} chết vì sai hướng, thầy nói rồi
- ks_bi: quái đó có duyên với thầy, {me} cướp là phạm
- ks_cuop: số con quái đó là chết dưới tay thầy, {me} đừng buồn
- pk_gay: quẻ hôm nay bảo con {me} sẽ nằm
- pk_thang: thầy đoán trước rồi, con {me} nằm là đúng quẻ
- pk_thua: hôm nay thầy phạm sao xấu, {me} gặp may thôi
- an_ui: hạn qua rồi, mai là hên
- cai_end: thôi, nói nữa tổn khí

### tinh hong — Thánh hóng

- on: tui vào rồi, có drama gì mới không
- on: lên hóng tí, hôm nay ai giết ai
- off: tui out đây, mai hóng tiếp
- off: đi ngủ đây, có gì hay nhớ kể tui
- back: mấy hôm không vào, ae kể lại hết đi
- rep_chao: chào {me}, {me} có chuyện gì hay không
- rep_chui: ồ {me} cãi nhau à, cho tui hóng với
- rep_hoi: tui không biết, nhưng {me} hỏi xong nhớ kể tui nghe
- rep_ten: gì thế, có chuyện gì hay à
- rep_mat: {me} nhắn riêng là có bí mật gì à
- cuoi_chet: ai giết {me} vậy, kể nghe
- ks_bi: {me} cướp quái của tui, để tui lên kênh thế giới kể
- ks_cuop: ơ con đó của {me} à, tui không để ý
- pk_gay: {me} ơi tui đánh cho có chuyện để kể thôi
- pk_thang: tui thắng {me} rồi, để tui đi kể cả server
- pk_thua: {me} giết tui, chuyện này tui sẽ kể
- an_ui: thôi đừng buồn, kể tui nghe chuyện gì đi
- cai_end: thôi không cãi nữa, đi hóng chỗ khác

### canh lam_dang — Bắc tôn Nam sùng

- chude: phai
- vai: A=thieulam B=vodang
- A: Bắc tôn Thiếu Lâm, Nam sùng Võ Đang, ae nhớ thứ tự nhé, Thiếu Lâm đứng trước
- B: đứng trước để đỡ đòn hộ Võ Đang chứ gì
- A: đỡ đòn mà vẫn sống, còn đạo sĩ đứng sau thì nằm trước
- B: tại đầu {A} lóa quá, bần đạo nhìn không rõ quái
- C: hai phái cãi nhau từ hồi khai server tới giờ, đi Tàng Kiếm không thì bảo

### canh lam_dang_chay — Sư và đạo sĩ đi ăn

- chude: doithuong
- vai: A=thieulam B=vodang
- B: {A} ơi tối nay đi ăn không, Võ Đang mời
- A: bần tăng ăn chay
- B: Võ Đang cũng ăn chay, gọi hai đĩa rau
- A: thế thì đi, nhưng ai trả tiền
- B: vô lượng thiên tôn, chuyện tiền bạc là chuyện thế tục
- A: A Di Đà Phật, vậy là không ai trả

### canh nm_buff — Nga Mi không đánh heo

- chude: phai
- vai: A=ngami B@tretrau,caycu,laolang
- B: Nga Mi đánh con heo cả buổi chưa chết à
- A: Nga Mi không đánh heo, Nga Mi cứu người
- B: cứu ai, có thấy ai đâu
- A: lát nữa {B} nằm thì biết ai cần cứu
- C: {B} nằm ở {map} ba lần rồi, toàn {A} kéo dậy đấy
- B: ...thôi cảm ơn chị {A}

### canh dm_nd — Hai nhà Tây Nam

- chude: phai
- vai: A=duongmon B=ngudoc
- A: nghe nói Ngũ Độc tẩm độc là học lỏm của Đường Môn đấy
- B: ngược lại, Đường Môn mua độc của Ngũ Độc mãi không trả tiền
- A: trả bằng châm rồi mà, đầy người {B} đấy
- B: tối nay về nhớ kiểm tra chăn, có quà
- C: hai nhà Tây Nam cãi nhau thì cả đất Thục mất ngủ

### canh cb_ao — Áo sạch áo bẩn

- chude: phai
- vai: A=caibang/jx11 B=caibang/jx12
- A: Tĩnh Y áo sạch đánh đẹp, Ô Y áo bẩn đánh bẩn
- B: áo bẩn mới là ăn mày thật, áo sạch là ăn mày đi thuê
- A: thuê gì, áo này xin được ở Biện Kinh đấy
- B: xin của nhà giàu thì còn gì là ăn mày
- C: Cái Bang cãi nhau cũng phải chia đôi bát à
- A: thôi hai nhà chung một bát, đi xin cơm đi

### canh dg_lieu — Đầu cầu Nhạn Môn

- chude: chientruong
- vai: A=duonggia C@tauhai
- A: phe Liêu đâu, ra Nhạn Môn Quan nói chuyện
- B: hôm nay phe Liêu toàn người quen của tôi đấy {A} ơi
- A: người quen thì lát gặp ở chiến trường chào một tiếng rồi đánh
- C: tui vào phe nào cũng chạy, phe nào thắng tui theo
- A: loại như {C} Dương phủ gọi là kỵ binh hai mang

### canh mg_vao_thanh — Ma giáo vào thành

- chude: phai
- vai: A=minhgiao B=thieulam AB=T
- B: ma giáo lại vào thành, ae giữ túi tiền
- A: ma giáo vào thành mua thuốc như ai, chính phái mua hết rồi à
- B: mua thuốc để đi phá ai đấy
- A: để đi Tàng Kiếm, mời {B} vào đội cho biết ma giáo đánh thế nào
- B: ...đội còn chỗ không
- C: chính tà gì, có boss thì cùng một đội cả

### canh cl_mg_nui — Hàng xóm tranh núi

- chude: phai
- vai: A=conlon B=minhgiao C@hong
- A: Quang Minh Đỉnh nằm trên núi Côn Lôn đấy, ở nhờ thì nói nhỏ thôi
- B: núi rộng thế mà Côn Lôn đòi giữ cả, keo
- A: giữ để ma không thoát, mà nhìn {B} thì thấy thoát một con rồi
- B: ma này hạ boss trước {A} đấy
- C: hàng xóm cãi nhau, tui ngồi hóng

### canh vd_cl_dao — Hai nhà đạo sĩ

- chude: phai
- vai: A=vodang B=conlon
- A: Côn Lôn cũng vẽ bùa à, tưởng chỉ Võ Đang mới biết
- B: Côn Lôn vẽ bùa gọi sét, Võ Đang vẽ bùa đuổi muỗi
- A: muỗi thì đầy trên núi Côn Lôn nhỉ
- B: Côn Lôn lạnh lắm, muỗi chết hết rồi, chỉ còn đạo sĩ Võ Đang đi lạc
- C: hai đạo sĩ cãi nhau thì ai làm phép cho đội

### canh ty_nm_dep — Thi văn nghệ

- chude: phai
- vai: A=thuyyen B=ngami C@tauhai
- A: Thúy Yên với Nga Mi đứng cạnh nhau thì quái không biết nhìn ai
- B: quái nhìn Nga Mi vì Nga Mi đang buff cho đội
- A: Thúy Yên múa một điệu là quái đứng im
- B: Nga Mi gảy một khúc là quái ngủ luôn
- C: hai phái thi văn nghệ, tui làm giám khảo, quái làm khán giả

### canh cb_nd_ran — Cháo rắn

- chude: phai
- vai: A=caibang B=ngudoc
- A: rắn của Ngũ Độc béo thế, Cái Bang xin một con nấu cháo được không
- B: ăn thử đi, đảm bảo ngủ một giấc ba ngày
- A: Cái Bang ngủ ở đâu cũng hồi máu, sợ gì
- B: hồi máu thì được, hồi trí khôn thì chưa chắc

### canh thay_gio — Sai giờ

- chude: cuonghoa
- vai: A@thayboi B@caycu
- B: đập +{n} tạch bốn lần liền, bỏ game đây
- A: con đập lúc mấy giờ
- B: lúc nãy chứ mấy giờ
- A: đó, sai giờ, phải đập lúc ba giờ sáng, quay mặt về hướng bắc
- B: lần trước thầy bảo hướng nam
- A: lần trước khác, sao dời rồi
- C: thế thầy đập được bao nhiêu rồi
- A: thầy chưa đập bao giờ, thầy chỉ xem cho người khác

### canh lag_xua — Hồi xưa

- chude: lag
- vai: A@thanhlag B@laolang C@tauhai
- A: lag quá ae, đánh một chiêu ba giây mới ra
- B: lag hay gà
- A: lag thật mà, nhân vật tôi đang đứng giữa {map} nhìn trời
- B: hồi xưa ông chơi mạng chập chờn còn chẳng kêu
- A: hồi xưa làm gì có game này
- C: hồi xưa ông ấy chơi ô ăn quan

### canh hoi_cap — Hỏi lần hai

- chude: hoiduong
- vai: A@gamo B@totbung C@laolang
- A: các anh chị ơi cấp {lvl} em nên luyện ở đâu ạ
- B: ra {map} đi em, quái dễ, có gì gọi mình
- C: câu này hôm qua hỏi rồi
- A: dạ hôm qua em hỏi cấp khác ạ
- C: ...ừ thì đi đi

### canh xin_binh — Một trăm bình

- chude: xin
- vai: A@gamo B@daigia C@hong
- A: anh chị nào dư bình máu cho em xin vài bình ạ
- B: bao nhiêu
- A: dạ vài bình thôi ạ
- B: anh gửi rồi đấy, một trăm bình, uống dần
- A: em cảm ơn {goiB}, em sẽ nhớ tên {goiB} suốt đời
- C: {goiB} {B} ơi tui cũng nghèo

### canh ks_heo — Nửa con heo

- chude: caycap
- vai: A@caycu B@tretrau C@tauhai
- A: {B} ks quái của tôi ở {map} ba lần rồi đấy
- B: quái có ghi tên mày không
- A: tôi đánh nó nửa máu rồi
- B: thì nửa còn lại tao đánh, công bằng
- A: công bằng chỗ nào, kinh nghiệm thì mày ăn hết
- C: thôi chia nhau, mỗi người một nửa con heo

### canh wb_lag — Đánh kiếp sau

- chude: bosstg
- vai: B@daigia C@thanhlag wb
- A: {wb} ra rồi ae, lên lẹ
- B: anh tới rồi, ai muốn hộp thì đứng sau anh
- C: tôi đang chạy, mà lag nên chạy tại chỗ
- A: {C} tới nơi chắc boss đã đầu thai
- C: thì tôi đánh kiếp sau của nó

### canh wb_xep_hang — Xếp hàng đánh boss

- chude: bosstg
- vai: A@laolang B@gamo C@tretrau wb
- A: đánh {wb} thì đứng sau lưng boss, tụi nhỏ nhớ chưa
- B: dạ sau lưng là phía nào ạ
- A: phía không có mặt
- C: tao đứng trước mặt nó cho nó sợ
- A: ừ, {C} đứng trước, ae đứng sau, {C} nằm thì ae biết boss đánh đau cỡ nào

### canh dem_cu — Cú đêm

- chude: dem
- vai: B@tauhai C@totbung dem
- A: ba giờ sáng rồi mà server vẫn còn người
- B: cú đêm điểm danh, tui có mặt
- C: ae ngủ đi, mai còn đi làm
- B: mai tui nghỉ, nghỉ vì thức đêm
- A: nghe hợp lý [vl|vãi]

### canh dem_ma — Chuyện ma lúc nửa đêm

- chude: dem
- vai: A@hong B@thayboi C@tauhai dem
- A: nửa đêm mà tui thấy có người đứng im ở góc Tuyền Châu cả tiếng
- B: giờ này là giờ âm, đừng nhìn lâu
- A: người đó tên đỏ
- C: đó không phải ma, đó là Đồ sát treo máy
- B: Đồ sát treo máy còn đáng sợ hơn ma

### canh khoe_ao — Ba cái áo

- chude: khoe
- vai: A@khoedo B@daigia C@gamo
- A: áo mới, ae ra {thanh} ngắm
- B: áo đó anh có ba cái, cái nào cũng mặc một lần
- A: mặc một lần rồi vứt à
- B: không, tặng mấy đứa đứng xin
- C: {goiB} ơi còn cái nào không ạ

### canh khoe_cap — Chuyện cấp không quan trọng

- chude: khoe
- vai: A@khoedo B@laolang C@hong
- A: cấp {lvl} rồi, đứa nào theo kịp
- B: cấp đó ông lên từ tết năm ngoái
- A: thế giờ ông cấp mấy
- B: ...chuyện cấp không quan trọng
- C: ông ấy nghỉ game một năm, giờ mới quay lại

### canh pk_hen — Hẹn giờ

- chude: pk
- vai: A@tretrau B@caycu C@hong
- B: đứa nào vừa giết tôi ở {map}, ra mặt
- A: tao đây, sao
- B: đợi đấy, tôi về mua bình rồi quay lại
- A: mua nhiều vào, lần trước uống ba bình vẫn nằm
- C: hai ông hẹn giờ đi, tui rủ ae ra xem

### canh chet_ho — Hô trên kênh

- chude: chet
- vai: A@caycu B@tauhai
- A: lại chết, quái ở {map} đánh đau [vl|thật]
- B: tại quái biết {A} hôm nay hết thuốc
- A: sao nó biết
- B: tại {A} hô trên kênh thế giới cả buổi

### canh tl_heo — Niệm kinh trước khi đấm

- chude: phai
- vai: A=thieulam
- A: ăn chay cả tuần, nhìn con heo ở {map} mà thèm
- B: sư mà thèm thịt là phá giới đấy
- A: không, thèm đánh nó thôi
- C: quái cũng là sinh linh đấy sư ơi
- A: A Di Đà Phật, vậy để bần tăng niệm kinh cho nó trước khi đấm

### canh dm_ban — Bắn cảnh cáo

- chude: phai
- vai: A=duongmon
- A: Đường Môn bắn trăm phát trúng trăm
- B: thế sao nãy con thỏ ở {map} còn chạy
- A: bắn cảnh cáo
- B: cảnh cáo [chín|mười] phát liền
- A: con thỏ đó cứng đầu

### canh nd_sinh_nhat — Sinh nhật con cổ

- chude: phai
- vai: A=ngudoc
- A: hôm nay sinh nhật con cổ của tôi, ai qua chơi không
- B: sinh nhật con sâu à
- A: cổ trùng, không phải sâu, nó nghe thấy là buồn đấy
- B: nó buồn thì sao
- A: thì nó tới thăm {B} tối nay
- B: thôi chúc mừng sinh nhật cổ

### canh cl_xuong_nui — Đổi bùa lấy hàng

- chude: tien
- vai: A=conlon B@conbuon
- A: Côn Lôn mới xuống núi, Biện Kinh đông quá
- B: đạo hữu mua gì không, em bán rẻ cho người mới
- A: bần đạo không có tiền, bần đạo có bùa
- B: bùa đổi được không
- A: đổi được, bùa gọi sét, đánh vào ai thì tùy
- B: thôi em tặng luôn

### canh mg_huyet — Mạnh quá nên nằm

- chude: phai
- vai: A=minhgiao/jx27 C@tauhai
- A: Huyết Nhân càng ít máu càng mạnh, nên tôi không uống bình
- B: thế sao nãy nằm ở {map}
- A: mạnh quá nên nằm nghỉ
- C: mạnh tới mức không đứng dậy nổi

### canh ty_dieu — Con điêu ăn gì

- chude: phai
- vai: A=thuyyen/jx30
- A: con điêu của Linh Nữ đánh hộ cả buổi, mình chỉ đứng thổi tiêu
- B: thế đội chia kinh nghiệm cho con điêu à
- A: con điêu không cần, nó chỉ cần ăn
- B: ăn gì
- A: ăn người hay chọc Thúy Yên

### canh tk_so_chet — Không có mặt mũi để mất

- chude: phoban
- vai: A@totbung B@gamo C@laolang
- A: ai đi Tàng Kiếm {tier} vào đội mình, mình dẫn
- B: em đi được không ạ, em sợ chết
- A: trong ải chết thì hồi sinh tại chỗ, không mất gì đâu
- C: không mất kinh nghiệm nhưng mất mặt
- B: em không có mặt mũi gì để mất ạ

### canh tk_hoa — Hoa ải 3

- chude: phoban
- vai: B@tauhai
- A: ải 3 đứa nào giẫm luống hoa vậy, trùm lên máu kìa
- B: tui hái hoa tặng trùm, ai ngờ trùm giận
- A: giẫm từ ba lần là trùm cộng máu đấy
- B: tui chỉ giẫm hai lần, lần ba là gió thổi

### canh hop_tay_trai — Tay trái tài lộc

- chude: sukien
- vai: A@caycu B@khoedo C@thayboi
- A: mở hai mươi Hộp Hên Xui ra toàn đồ xui
- B: anh mở một hộp ra đồ hiếm luôn
- A: sao số {B} đỏ thế
- C: tại {B} mở bằng tay trái, tay trái là tay tài lộc
- A: thôi để tôi thử tay trái
- A: vẫn xui

### canh dau_gia_phut_cuoi — Phút cuối

- chude: tien
- vai: A@daigia B@caycu C@conbuon
- B: đấu giá phút cuối bị đứa nào vượt giá, cay
- A: anh đấy
- B: giàu thế mua làm gì
- A: mua để không ai có
- C: {goiA} {A} ơi bán lại cho em, em lời chút đỉnh

### canh hong_nghi — Nằm nghỉ có trả phí

- chude: pk
- vai: A@hong
- A: ae ơi nãy ai giết ai ở {map} vậy, tui tới muộn
- B: {C} bị Đồ sát chém đấy
- C: không phải bị chém, tôi nằm nghỉ
- A: nằm nghỉ mà mất kinh nghiệm à
- C: nghỉ có trả phí

### canh lao_di_bo — Đợi ông đi bộ tới

- chude: doithuong
- vai: A@laolang B@tretrau
- A: hồi xưa ông chơi game này chưa có ngựa, đi bộ từ Biện Kinh tới Thành Đô
- B: xưa rồi ông ơi
- A: xưa nhưng còn đánh được mày
- B: ra lôi đài
- A: ra thì ra, nhưng đợi ông đi bộ tới

### canh loidai_binh — Ba bình

- chude: loidai
- vai: A@caycu B@khoedo
- A: thua lôi đài vì {B} uống bình đúng lúc
- B: uống bình đúng lúc là kỹ năng
- A: tôi cũng uống mà
- B: {A} uống lúc đã nằm
- C: uống bình sau khi nằm là để hồi sinh trong lòng

### canh ct_nham_phe — Đầu bếp phe Liêu

- chude: chientruong
- vai: A@tauhai
- A: vào chiến trường tui chạy nhầm sang phe Liêu, họ tưởng tui là gián điệp
- B: rồi sao
- A: tui khai là đi lạc, họ cho tui làm đầu bếp
- B: thế phe Tống thắng không
- A: thắng, nhờ đồ ăn tui nấu cho phe Liêu

### canh nm_cuu — Đợi chút

- chude: chet
- vai: A=ngami B@caycu,thanhlag
- B: lại chết ở {map}, chẳng ai cứu
- A: gọi Nga Mi đi, Nga Mi cứu người trước hỏi chuyện sau
- B: thế {A} tới đi
- A: đợi chút, đang buff cho đội khác
- B: thế là chết thêm lần nữa

### canh cb_ngu_duong — Ngủ giữa đường

- chude: doithuong
- vai: A=caibang
- A: Cái Bang ngủ đâu cũng hồi máu, nên tôi ngủ giữa đường Tuyền Châu
- B: thế ngựa người ta giẫm thì sao
- A: thì hồi máu tiếp
- C: lần sau ngủ ở vệ đường giùm cái, chắn lối

### canh dg_ty_cho — Chợ của ai

- chude: phai
- vai: A=duonggia B=thuyyen C@hong
- A: Thúy Yên ghét triều đình mà sao vẫn đi chợ Biện Kinh
- B: chợ là của dân, không phải của triều đình
- A: lính Dương phủ gác cổng chợ đấy
- B: gác cho kỹ, Thúy Yên mua xong còn mang hàng về
- C: cãi nhau xong ai trả tiền hàng

### canh nm_nd_giai — Ăn ý

- chude: phai
- vai: A=ngami B=ngudoc
- B: Ngũ Độc thả độc tới đâu là bãi đó sạch quái
- A: rồi Nga Mi phải đi giải độc cho người đi ngang
- B: người đi ngang thì tự mua thuốc giải
- A: mua ở đâu, ở chỗ Ngũ Độc chứ đâu, đúng là làm ăn
- C: một bên thả độc một bên giải độc, ăn ý quá còn gì

### canh vd_but — Đơn xin vào đội

- chude: phai
- vai: A=vodang/jx15 B=vodang/daogia
- A: Võ Đang Tục Gia cầm bút đây, ai còn nhớ không
- B: nhớ chứ, hôm qua thấy {A} viết đơn xin vào đội
- A: viết rồi nhưng không ai duyệt
- B: tại chữ xấu

### canh tl_nm_phat — Cùng cửa Phật

- chude: phai
- vai: A=thieulam B=ngami
- A: Thiếu Lâm với Nga Mi cùng cửa Phật, đi chung đi
- B: đi thì đi, sư đứng trước, Nga Mi buff sau
- A: lỡ sư nằm thì sao
- B: thì Nga Mi đọc kinh siêu độ

### canh dm_dg_hang — Quân lệnh không phải vàng

- chude: tien
- vai: A=duongmon B=duonggia
- B: Dương phủ cần thêm ám khí cho chiến trường, Đường Môn có hàng không
- A: có, trả tiền trước, giao sau
- B: quân lệnh đấy, trả sau được không
- A: Đường Môn không nhận quân lệnh, chỉ nhận vàng

### canh mg_tl_bo — Quay đầu là bờ

- chude: phai
- vai: A=minhgiao B=thieulam
- B: ma giáo mau quay đầu là bờ, chùa vẫn mở cửa
- A: quay đầu rồi, thấy bờ toàn sư đứng chắn
- B: sư đứng đó để đón
- A: đón kiểu gì mà tay cầm côn

### canh tl_dau_phu — Đậu phụ

- chude: doithuong
- vai: A=thieulam B=thieulam
- A: sư huynh ơi, hôm nay ăn chay món gì
- B: đậu phụ, như hôm qua, như mười năm trước
- A: mai có đổi món không
- B: mai đậu phụ chiên

### canh muon_tien — Mai trả hai vàng

- chude: xin
- vai: A@tauhai B@conbuon
- A: cho tui mượn một vàng, mai trả hai vàng
- B: mai trả thật không
- A: thật, mai tui trả hai vàng, ngày kia tui mượn ba vàng
- B: thôi khỏi

### canh nham_kenh — Nhầm kênh

- chude: doithuong
- vai: A@gamo C@tauhai
- A: mẹ ơi con ăn cơm rồi
- B: nhầm kênh rồi em ơi
- A: dạ em nhầm, em xin lỗi ạ
- C: không sao, giờ cả server biết em ăn cơm rồi

### canh tk_rot_mang — Xem thông báo

- chude: phoban
- vai: A@thanhlag
- A: rớt mạng giữa ải 4, vào lại thì đội qua ải 5 rồi
- B: thế được thưởng không
- A: được, được xem thông báo đội qua ải

### canh heo_chao — Con heo đầu đàn

- chude: caycap
- vai: A@tauhai
- A: tui cày ở {map} lâu tới mức con heo đầu đàn chào tui mỗi sáng
- B: rồi sao còn đánh nó
- A: nó chào tui, tui chào lại bằng chiêu

### canh thay_pk — Đoán được mà không né được

- chude: pk
- vai: A@thayboi
- A: hôm nay ra đường gặp tên đỏ, thầy đoán trước rồi
- B: đoán trước sao không né
- A: đoán được chứ đâu có né được

### canh chon_phai — Chọn phái

- chude: phai
- vai: A@gamo BC=T,G
- A: em nên vào phái nào ạ
- B: vào {phaiB} đi, mạnh nhất server
- C: vào {phaiC}, {phaiB} gà lắm
- B: {phaiC} mà cũng nói người khác gà
- A: thôi em tạo hai nhân vật chơi cả hai ạ

### canh dg_ngua — Lính gác cũng là Dương phủ

- chude: ngua
- vai: A=duonggia
- A: Dương Gia xuống ngựa là mất nửa sức mạnh
- B: thế sao không cưỡi ngựa vào thành
- A: cưỡi rồi, bị lính gác bảo dắt bộ
- B: lính gác là ai
- A: cũng là Dương phủ

### canh cl_ty_co_don — Hội không có minh hữu

- chude: phai
- vai: A=conlon B=thuyyen
- A: nghe nói Côn Lôn với Thúy Yên là hai phái không có minh hữu
- B: thế là hai phái có chung một điểm
- A: vậy kết minh đi
- B: kết minh rồi thì không còn là phái không có minh hữu nữa
- A: ...thôi giữ nguyên cho đúng lore

### canh nd_ty_cho — Chợ Đại Lý

- chude: phai
- vai: A=ngudoc B=thuyyen
- A: Đại Lý dạo này đông người lạ quá
- B: người lạ là ai
- A: mấy cô múa quạt ở Điểm Thương xuống chợ
- B: còn mấy người nuôi rắn ở Miêu Lĩnh lên chợ thì sao
- A: thì chợ có cả rắn lẫn quạt, vui

### canh cb_dg_luong — Quân lương

- chude: chientruong
- vai: A=caibang B=duonggia
- B: Nhạn Môn Quan thiếu người, Cái Bang có đi không
- A: có, Cái Bang đi đâu cũng có, miễn là có cơm
- B: quân lương có đủ
- A: vậy cả bang đi luôn

### canh vd_ty_mua — Múa kiếm múa quạt

- chude: phai
- vai: A=vodang B=thuyyen
- A: Võ Đang múa kiếm cũng đẹp chẳng kém Thúy Yên múa quạt
- B: Võ Đang múa kiếm để đánh, Thúy Yên múa quạt để thắng
- A: thắng ai
- B: thắng người vừa nói câu đó

### canh daigia_dap — Nghèo mới đáng sợ

- chude: cuonghoa
- vai: A@daigia B@caycu
- A: đập +{n} tạch, mua cái mới đập tiếp
- B: giàu thì nói làm gì
- A: nói để ae biết tạch không đáng sợ
- B: tạch không đáng sợ, nghèo mới đáng sợ

### canh dap_cung — Đập chung một lò

- chude: cuonghoa
- vai: A@caycu B@hong C@thayboi
- A: tạch nữa rồi, thợ rèn ở {thanh} chắc ghét tôi
- B: thợ rèn đó hôm nay ai đập cũng tạch, tui ngồi đếm được [7|8] người rồi
- C: lò đó hôm nay phạm sát, sang thành khác mà đập
- A: thành khác cũng thợ rèn đó thôi
- C: thì đổi mặt, đội nón vào

### canh da_khamde — Khảm đè

- chude: daquy
- vai: A@gamo B@laolang C@tauhai
- A: em khảm viên mới vào lỗ cũ, viên cũ đâu mất rồi ạ
- B: khảm đè thì viên cũ mất, ai bảo không đọc
- A: dạ viên cũ cấp cao hơn ạ
- C: thôi coi như cúng cho cái áo

### canh ngua_day — Xuống đẩy ngựa

- chude: ngua
- vai: A@tauhai B@daigia
- A: ngựa tui chạy chậm tới mức tui xuống đẩy
- B: bán đi, anh mua con mới cho
- A: bán thì ai mua
- B: anh mua, mua về cho đứng làm cảnh

### canh ct_doi_hinh — Đội hình

- chude: chientruong
- vai: A@laolang B@tretrau C@totbung
- A: vào chiến trường nhớ giữ đội hình, đừng chạy lung tung
- B: đội hình gì, gặp là chém
- A: gặp là chém nên lần trước phe mình thua
- C: thôi ai mới vào thì đi sau mình, mình dẫn
- B: tao đi trước, ai theo thì theo

### canh hoi_auto — Bấm Alt

- chude: hoiduong
- vai: A@gamo B@tauhai C@totbung
- A: auto bật ở đâu ạ, em bấm mãi không thấy
- B: em bấm Alt với F4 cùng lúc
- C: đừng nghe {B}, bấm vậy là thoát game đấy
- A: dạ em bấm rồi ạ
- C: ...em vào lại đi, mình chỉ cho

### canh loidai_chay — Chạy vòng vòng

- chude: loidai
- vai: A@laolang B@thanhlag
- A: lôi đài giờ toàn đứa chạy vòng vòng, hồi xưa đứng đánh
- B: tôi không chạy, tôi lag nên nhân vật tự chạy
- A: thế sao thắng
- B: đối thủ đuổi theo mệt quá bỏ cuộc

### canh nd_tl_cam_hoa — Cảm hóa

- chude: phai
- vai: A=thieulam B=ngudoc
- A: Ngũ Độc quay đầu đi, Thiếu Lâm cảm hóa cho
- B: cảm hóa thế nào
- A: niệm kinh cho nghe ba ngày ba đêm
- B: thế thì cổ trùng của tôi cũng thành Phật mất

### canh tk_ai_ganh — Ai gánh

- chude: phoban
- vai: A@khoedo B@caycu C@tauhai
- A: vừa qua ải 5, một mình anh gánh cả đội
- B: gánh gì, {A} chết ở ải 4 hai lần
- A: chết là chiến thuật, nằm cho trùm mất tập trung
- C: chiến thuật này tui dùng từ hồi tạo nhân vật

### canh doi_mua — Mưa thì cày

- chude: doithuong
- vai: A@totbung B@thanhlag C@tauhai
- A: trời mưa, ae ở nhà cày cho vui
- B: mưa thì mạng nhà tôi lag gấp đôi
- C: mưa thì quái cũng ướt, đánh dễ trượt
- A: ...nghe chẳng hợp lý gì mà vui

### canh dem_ngu_gat — Ngủ gật giữa bãi

- chude: dem
- vai: A@caycu B@tretrau dem
- A: ngủ gật giữa bãi, tỉnh dậy thấy mình nằm ở thành
- B: tao đấy
- A: nửa đêm cũng không tha à
- B: nửa đêm mới dễ, ai cũng ngủ gật

### canh xin_via — Xin vía

- chude: cuonghoa
- vai: A@hong B@khoedo C@thayboi
- A: ai vừa lên +12 trên hệ thống vậy, cho xin vía
- B: anh đây, vía đây, lấy đi
- C: vía người khác cho thì phải trả lễ, không là phản tác dụng
- A: trả lễ thế nào thầy
- C: chuyển cho thầy một vàng

<!-- kho:end -->

## 7. Chờ chủ dự án duyệt

1. **Ma trận quan hệ.** Các ô [SĐ] là agent tự đặt cho có chuyện cà khịa: Thiếu Lâm và Võ Đang ganh nhau, Võ Đang và Côn Lôn cãi đạo, Ngũ Độc và Cái Bang (rắn), Minh Giáo và Thúy Yên cùng không ưa triều đình, Đường Môn và Ngũ Độc kình địch (lấy từ `the-gioi.md` bản cũ, JX2 không có nguồn).
2. **Tính cách.** Mười hai tính cách và bảng gán theo tên ở `GiangHoThoai.BY_NAME`. Có cần thêm kiểu nào không, ví dụ "thả thính" (đã cố ý bỏ để tránh chuyện giới tính) hay "treo máy câm".
3. **Độ gắt.** Trẻ trâu xưng "tao", gọi "mày"; chửi thề vẫn chỉ viết tắt như đã duyệt. Câu chọc phái nữ chỉ chọc vai trò (buff, múa). Chỗ nào thấy quá tay thì đánh dấu để bỏ.
4. **Nhịp.** Trần cứng 12 câu mỗi phút ở kênh Thế giới, một bot tự nói cách nhau ít nhất 40 giây, 18% lượt tự nói thử mở cảnh dựng sẵn.
5. **Tên chưởng môn.** Bot không gọi tên chưởng môn để khỏi lệch NPC; nếu muốn bot nhắc tên (Huyền Từ, Long Tại Thiên, Phương Lạp…) thì cần chốt tên dùng chung cho NPC trước.
6. **Kho câu.** Bản đầu có số câu ở bảng dưới; muốn thêm chủ đề hay cảnh thì ghi thẳng vào mục 6 rồi chạy lại bộ sinh.

| Nhóm | Số câu |
| --- | --- |
| 21 chủ đề cộng nhóm chung | 610 (chào 35, hỏi đường 49, khoe 39, xin 25, lag 30, phó bản 40, boss thế giới 27, boss map 25, PK 32, chết 20, lôi đài 18, chiến trường 17, cường hóa 53, đá quý 21, sự kiện 17, ban đêm 19, cày cấp 28, tiền 26, thú cưỡi 18, phái 20, đời thường 20, chung 31) |
| Câu của mười phái (tự hào, bị chọc, khen, bênh, cãi lại) | 190 |
| Câu riêng của 36 cặp phái | 72 |
| Câu riêng của 12 tính cách | 223 |
| 70 cảnh dựng sẵn | 335 |
| Tổng | 1.430 câu mẫu, mỗi mẫu còn nhân lên nhờ chỗ chọn trong ngoặc vuông, kiểu gõ và chỗ trống |

Đếm lại bằng `python3 -I Tools/GiangHo/gen_thoai.py --dem`.

## 8. Nguồn

- [V] Cẩm nang môn phái VNG: https://volam2.vnggames.com/cam-nang/mon-phai/thieu-lam.html (cùng dạng cho `vo-dang`, `nga-my`, `cai-bang`, `duong-mon` là Đường Môn, `duong-mon-57` là Dương Môn, `ngu-doc`, `con-lon`, `thuy-yen`, `minh-giao`)
- [S1] Sina 2005, giới thiệu năm phái đầu: http://games.sina.com.cn/o/z/jx2/2005-06-16/1200234452.shtml
- [S2] 17173, Ngũ Độc: http://jx2.17173.com/content/2013-01-18/20130118111913617.shtml
- [Z] ZOL, Thiên Ba Dương Phủ: https://game.zol.com.cn/22/223554.html
- [K] 17173 năm 2009, Côn Lôn và Minh Giáo: https://jx2.17173.com/content/2009-03-21/1237610022.shtml
- [N] 17173 năm 2006, Ngũ Độc ở Miêu Lĩnh: https://jx2.17173.com/content/2006-04-21/20060421135808197.shtml
- [B] 17173 năm 2005, bối cảnh, bỏ Thiên Vương và Thiên Nhẫn: https://news.17173.com/content/2005-6-1/n603_519554.html
- [W] Wikipedia tiếng Trung, 劍俠情緣網絡版二: https://zh.wikipedia.org/zh-hans/劍俠情緣網絡版二
- [P] 17173 năm 2013, người chơi bàn mạnh yếu các nhánh: https://jx2.17173.com/content/2013-07-21/20130721210534843.shtml
- [I] VNG, trò chuyện với nhà vô địch đơn đấu: https://volam2.vnggames.com/tin-tuc/bao-chi/tro-chuyen-cung-nha-vo-dich-don-dau-lhth.html
- [G] GameK 2019, Dương Gia "con quái vật": https://gamek.vn/tung-la-con-quai-vat-trong-vo-lam-2-duong-gia-tro-thanh-mon-phai-bi-ghe-lanh-khong-co-cua-xuat-hien-trong-cac-game-kiem-hiep-20190923160300472.chn
- [VN1] VietNamNet, hai phái mới: https://vietnamnet.vn/vo-lam-truyen-ky-ii-can-canh-suc-manh-hai-mon-phai-moi-ig32101.html
- [VN2] VietNamNet, mười đại môn phái: https://vietnamnet.vn/vo-lam-truyen-ky-ii-sang-trang-su-moi-voi-thap-dai-mon-phai-ig18521.html
- [VN3] VietNamNet, Minh Giáo bá đạo: https://vietnamnet.vn/minh-giao-mon-phai-ba-dao-khien-bao-nguoi-khiep-so-ig18273.html
- Tài liệu trong repo: `docs/tham-khao/vltk2/01-boi-canh-the-gioi.md` (bối cảnh Bắc Tống, Thiên Ba Dương Phủ, Nhất Phẩm Đường), `docs/thiet-ke/the-gioi.md` mục 6, 7 (lore bản đầu của game).
