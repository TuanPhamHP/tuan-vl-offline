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

## 5. Bản đầy đủ (27/12/2026)

Chủ dự án giao làm đầy đủ Kinh mạch trong đợt 7 giờ không hỏi. Bản tra cứu phần còn lại: `~/personal/jx2-combat-formula/research/kinh-mach/kinh-mach-bo-sung.md`. Ký hiệu [Đ] là quyết định của agent theo lệnh "luôn ưu tiên thông tin sát với JX2 server nguyên bản".

### 5.1 Bốn kỹ năng huyệt cuối mạch (vòng 3a)

Engine cho kỹ năng với cấp bằng tầng huyệt (tối đa 6), gỡ khi huyệt về tầng 0. Trị nội suy tuyến tính giữa cấp 1 và 6. Ba chiêu chủ động dùng được trong thành, không giới hạn vũ khí; auto không dùng [Đ]. Đã làm (`Game.KinhMach.Skill.cs`, `KmSkillUse`, `KmSkillWhy`, chỉ số ở `CalcStats` qua `KinhMach.NoiHoaLive`, `PhaPhuLive`, `CapTocLive`): ấn Dùng hay Bật/Tắt nằm ở thẻ huyệt của bảng Kinh mạch. Bốn kỹ năng còn là chiêu `jx30122`–`jx30125` (`KinhMach.SKILL_DEFS`, cờ `SkillDef.Km`, icon client qua `gen_skill_icons.py`): cấp đồng bộ vào `c.Skills` theo tầng huyệt (`Game.KmSyncSkills` trong `Refresh`), hiện ở bảng Võ công, bảng xếp chiêu, cụm chiêu, đặt lên phím được; `CanCast`, `Use` chuyển sang `KmSkillWhy`, `KmSkillUse`; tẩy mạch thì mất chiêu. Thiểm Hiển dịch chuyển theo hướng đang nhìn tới ô đi được xa nhất trong tầm vì giao diện chưa có chọn điểm [Đ].

| Huyệt | Kỹ năng | Luật |
|---|---|---|
| Bách Li (Nhậm) | Cấp Tốc | Bật, tắt. Mỗi giây trừ 2 thể lực, hết thể lực thì tắt. Khi di chuyển, cứ 2 giây thêm một nấc tốc chạy 15% (tầng 5, 6: 20%) tới trần 37%, 40%, 43%; đứng yên thì nấc về 0 [Đ]. Né tránh +20 tới +80. Không dùng khi cưỡi ngựa, không tốn nội lực, không hồi chiêu. Dùng chiêu khác không tắt [Đ: script không có luật này]. |
| Tinh Minh (Đốc) | Thiểm Hiển | Tốn 5% nội lực tối đa, dịch chuyển tức thì tới điểm chọn trong tầm 600 đơn vị engine, không vào ô chặn [Đ]. Hồi chiêu 300, 240, 180, 120, 60, 30 giây. Không dùng khi cưỡi ngựa; dùng mọi nơi trừ chỗ game đã cấm dịch chuyển [Đ]. |
| Thiếu Xung (Đới) | Phá Phủ | Tốn 5% nội lực tối đa, 10 giây sinh lực tối đa +3.000 tới +8.000, phòng nội và ngoại +200 tới +400; hồi chiêu 300 giây; dùng được khi cưỡi ngựa. Không hồi máu; hết hiệu lực thì sinh lực kẹp về trần cũ. |
| Khí Xung (Xung) | Nội Hỏa | Bị động: Nội công +25 tới +50, đánh chí mạng +5% tới +20%. Chữ theo magic `state_critical_hit_rate`, không theo chữ "chính xác" của client [Đ]. |

### 5.2 Sáu hiệu ứng "tấn công có tỷ lệ" (vòng 3b)

Khi đánh trúng đối thủ (cùng luật đối thủ với dòng kích hoạt Văn Sức), duyệt các huyệt đang mở; gieo bằng RNG riêng và chỉ gieo khi có huyệt, để sim không lệch.

| Huyệt | Hiệu ứng | Trị tầng 1 tới 6 | Luật |
|---|---|---|---|
| Hậu Đỉnh | Kèm độc sát | 150 tới 480 | Game chưa có độc sát: giữ "chưa có tác dụng" như dòng cùng loại của Văn Sức [Đ] |
| Bách Hội | Sát thương tăng thêm | 120 tới 384 | 10% mỗi đòn trúng, 10 giây, giãn cách 2 giây |
| Thân Trụ | Cổ độc lên mục tiêu | 200 tới 640 | Mỗi đòn trúng gắn hay làm mới cổ độc 10 giây |
| Phong Phủ | Đòn kèm cổ độc | 250 tới 800 | 10% nhận lớp 10 giây (giãn cách 2 giây); trong lớp, mỗi đòn trúng gắn cổ độc như Thân Trụ |
| Thiên Tông | Ngoại công % | 10% tới 30% | 10%, 10 giây, giãn cách 2 giây |
| Thương Khúc | Nội công % | 10% tới 30% | như Thiên Tông |

Trạng thái cùng dòng làm mới thời gian, không cộng dồn. Cổ độc dùng đường độc của yếu quyết.

### 5.3 Nguồn chân khí thêm (vòng 3c)

- Chiến trường Nhạn Môn Quan: nhận thưởng sau trận cộng 10 chân khí khi thua (hay hòa), 30 khi thắng (`t_award_zhanchang`; đã làm ở `EndBattle`). Trận nhỏ 5, 15 khi game có trận nhỏ.
- Tẩy Trần Đan (2,1,30613, atlas `jx2goods` ô 309): rơi ở rương boss Lương Sơn nhóm 4 (4%) và nhóm 5 (5%) theo box.lua, gieo riêng (`KmLsRoll`, RNG riêng). Mỗi viên 400 chân khí, chỉ dùng khi Khí Hải + Đan Điền < 150.000 (đã làm; dùng nhiều viên qua `UseGoodsN`).
- Danh hiệu cảnh giới chỉ để hiển thị, không cộng thuộc tính; làm khi game có bảng danh hiệu.
- Để sau vì game chưa có hoạt động: Thiên Môn Trận (180 tới 420 khi thắng), Tài Nguyên Chiến (10), ba chuỗi gtask Hoa Sơn (2.185, 8.000 chân khí), Bắc Đẩu Tụ Khí Thuật với đồng đội AI, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn.

### 5.4 Thuộc tính huyệt có cơ chế riêng

- Kiến Li (`state_dec_equip_need`): giảm cấp yêu cầu trang bị 3 tới 8 (`Chars.EquipWhy`). Cùng đợt sửa điều kiện cấp mặc đồ: cấp từ 100 trở lên là cấp quy đổi của JX2 (590 là trùng sinh 5 cấp 90, 690 là trùng sinh 6 cấp 90) như Kim Xà đã làm; trước đó đồ Hào Hiệp, Hỏa Phụng, nhẫn 790 không mặc được từ túi.
- Quan Nguyên (`state_inc_exp_gain`): kinh nghiệm nhận được tăng 5% tới 30% (`Game.GainXp`).
- Tuyền Ky, Tử Cung, Thiên Đột, Liêm Tuyền: mỗi 600 giây hồi 2 tới 4 độ bền cho nón, áo, quần, vũ khí đang mặc (`Game.KmRestoreTick`, theo đồng hồ nhân vật).
- Kiên Tĩnh, Chính Doanh, Âm Đô: phần sinh lực do Gân cốt, phần ngoại công do Sức mạnh, phần nội công do Nội công tăng 5% tới 20% (`KinhMach.PerOf`, đặt sau khi có tiềm năng cuối trong `CalcStats`, phiên Mật tịch đồng ý).
- Thần Quyết: tốc lên ngựa cộng thêm 100 tới 200 (`Game.MountSpeedAdd`, cùng chỗ tâm pháp Dương Gia, thời gian lên ngựa 9000 / (100 + tốc) khung). Mục Song: tránh đẩy lùi 5% tới 10% (quy về kháng đánh lui `ccKnock`).
- Còn chưa có cơ chế: độc sát (Huyền Khu, Hậu Đỉnh; Văn Sức cũng để chờ), vác năng (game không có sức mang).

### 5.5 Không làm

Cảnh giới 7 tới 12 và huyệt tầng 7 tới 12 của client mới (Võ Thần, Động Minh…): server không có [Đ].

## 6. Kế hoạch tổng thể đợt 27/12/2026

Cùng đợt với [tiem-nang.md](tiem-nang.md) và [dung-luyen.md](dung-luyen.md). Mỗi lượt build, test, sim lần lượt theo luật RAM, commit và push sau mỗi lượt lớn, không build web, không deploy.

1. (Đã làm) Tiềm năng sát server (tiem-nang.md), sim 64 giờ trước và sau; sửa bố cục bảng Kinh mạch ở màn ngang thấp.
2. (Đã làm) Kinh mạch vòng 3b (`Game.KinhMach.Trig.cs`, `KinhMach.TRIGS`) và 3c (chiến trường, Tẩy Trần Đan).
3. (Đã làm) Dung Luyện DL1 (lõi, chỉ số, nguồn tạm) và DL2 (bảng, nút ở bảng Nhân vật).
4. (Đã làm) Kinh mạch vòng 3a (bốn kỹ năng huyệt).
5. (Đã làm) Dung Luyện DL3 (Dung Luyện Thạch, Hào Hiệp, Vẩy Kỳ Lân).
6. DevShot, cập nhật tài liệu, prompt cho agent thiết kế (`giao-dien/prompt-dung-luyen.md`: tranh món Dung Luyện, bảng Dung Luyện).

## 7. Chưa chốt

- Giao diện: cầm dọc đã có tab bốn mạch và Toàn đồ, xem một mạch có tên huyệt (máy tính 1180 đơn vị nên chưa hiện tên ở toàn đồ, như mục 2.1 của thiết kế); màn 16:9 nhỏ chưa tách riêng. Còn: Thiểm Hiển chọn điểm đến bằng chạm (đang theo hướng nhìn).
- Chờ chủ dự án chọn: Bắc Đẩu Tụ Khí Thuật với đồng đội AI. Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn đã có nguồn (lô Hoàng Kim A, `mon-chua-co.md` mục 13); ba quỹ Tụ Linh tự tiêu quỹ mạnh trước, chủ dự án chốt 27/12/2026.
- Các [Đ] ở mục 5 nếu chủ dự án muốn khác: Cấp Tốc tắt khi ra chiêu, Hậu Đỉnh quy về độc, chữ Nội Hỏa.
