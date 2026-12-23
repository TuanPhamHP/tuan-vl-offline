# Nền chiến đấu JX2

Chủ dự án chốt ngày 23/12/2026: đồ, công thức đòn, phòng thủ, sinh lực, nội lực và quái dùng đúng số JX2; đổi trọn một lượt; nhịp lên cấp để đúng JX2, chậm cũng được (không chỉnh lại kinh nghiệm). Nguồn số liệu và số đo trong game: `~/personal/jx2-combat-formula/` (README mục 0 là các phép đo, nhãn [Đo]), `~/personal/jx2-skill-timeline/` (chiêu), bảng đồ và quái trong `~/personal/jx2-assets/catalog/rules/`.

## 1. Thuộc tính

Giữ 8 tiềm năng của game và 5 điểm tự phân mỗi cấp. Năm tiềm năng nhận tác dụng của năm thuộc tính JX2: Cơ Lực là Sức mạnh, Phản Xạ là Thân pháp, Nội Năng là Nội công, Thể Chất là Gân cốt, Cảm Biến là Linh hoạt. Khí Hải, Ý Chí, May Mắn giữ tác dụng cũ.

Tổng một thuộc tính = điểm khởi đầu (5, 4, 4, 5, 2 theo thứ tự Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt; đo trên dáng nam tiêu chuẩn) + phần tự cộng theo hệ phái tại cấp L (`faction_bounce.txt`, đã là tổng, tối đa 80 điểm cả năm thuộc tính ở cấp 99) + điểm tự phân + dòng đồ, kẹp ở 999.

| Thuộc tính | Tác dụng mỗi điểm [Đo] |
|---|---|
| Sức mạnh | +1 ngoại công vào cả min và max |
| Nội công | +1 nội công vào cả min và max; nội lực theo nhóm (mục 2) |
| Gân cốt | sinh lực theo nhóm (mục 2) |
| Gân cốt → ngoại phòng, Nội công → nội phòng | floor(0,5·min(v,50) + 0,25·kẹp(v−50, 0, 100) + 0,2·max(v−150, 0)) |
| Mọi thuộc tính | +0,85 chính xác, +1 né tránh |
| Thân pháp | tốc đánh +0,17 trên nền 71 |
| Linh hoạt | chí mạng +0,1%, tốc đánh +0,12 trên nền 71 |

Một số hệ phái cộng thêm Thân pháp hoặc Linh hoạt vào công kích theo tâm pháp nền (README mục 1.3); hệ số đo chưa có nên tính 100% là +1 mỗi điểm như Sức mạnh.

## 2. Sinh lực, nội lực

Theo nhóm của route [Đo]: Sĩ (route 2, 11, 17, 18, 25, 26, 31) 100·L + 30·G sinh lực, 10 + (L + N) nội lực; Hiệp (6, 9, 12, 15, 20, 27, 29, 30) 75·L + 25·G, 10 + 3·(L + N); Ẩn (3, 4, 8, 14, 21, 23, 32) 50·L + 20·G, 10 + 6·(L + N). Tâm pháp nền cộng thêm hệ số × (L + 1) sinh lực (504 Sĩ, 420 Hiệp, 336 Ẩn). Chưa vào phái: 50·L + 20·G, 10 + L + N. Sinh lực từ 10.000 làm tròn xuống bội 100.

## 3. Một đòn

1. Lực đánh R gieo đều một số nguyên trong [min, max − 1] của ngoại công (chiêu ngoại công) hoặc nội công (chiêu nội công).
2. Trị số = R × X% + phần thuộc tính (A..E% mỗi điểm) + Z; X là `factor_x` của chiêu ("%LựcĐánh"), mỗi nhịp một X.
3. Bạo kích: 5% + 0,1% mỗi điểm Linh hoạt (trần 50%), floor(V × 1,1).
4. Ngũ hành: bảng `anti_series.txt`.
5. Phòng thủ [Đo]: floor((V − điểm phòng × (1 − p)) × (1 − p) × k), p là phần trăm phòng, k = 0,85 khi mục tiêu cao cấp hơn người đánh (chưa đo ở chênh nhỏ: giả định), tối thiểu 1.
6. Các lớp giảm cuối của game giữ nguyên: giảm sát thương, khiên, triệt tiêu ngoại công, nội lực gánh.

Người chơi đánh quái luôn trúng [Đo]. Quái đánh người chơi trúng theo chính xác / (chính xác + né), kẹp 50–100%; chính xác, né tránh của người chơi: 8,5 và 10 mỗi cấp cộng phần thuộc tính.

## 4. Đồ

Vũ khí có ngoại công min–max và nội công min–max; mão, áo, hạ y có ngoại phòng, nội phòng (bảng đồ JX2). Khi sinh, mỗi đầu min, max và mỗi số phòng gieo độc lập trong [0,9; 1,1] × bảng [Đo], lưu trên món. Cường hóa vũ khí nhân dồn phần trăm từng cấp, làm tròn xuống mỗi cấp [Đo]; giáp cộng thẳng điểm [Đo]. Trang sức không có chỉ số gốc, chỉ có dòng thuộc tính.

## 5. Quái

Bãi quái của game gán mẫu JX2 lệch cấp nhiều (cùng tên có nhiều biến thể theo cấp), nên thang số quái lấy theo cấp bãi từ trung vị 190 mẫu quái thật trong map: sinh lực, công min–max, chính xác, né tránh, ngoại phòng, nội phòng điểm và phần trăm (`Jx2Combat.MobAt`). Trùm nhân sinh lực 10 lần, công 2,5 lần; tinh anh nhân sinh lực 5 lần, công 1,5 lần (tỉ lệ trung vị trùm, quái xanh của bảng JX2). Kinh nghiệm, tiền, đồ rơi giữ đường cong của game.

## 6. Chiêu

Hệ số mỗi nhịp là đúng X% / 100 của JX2 (bỏ quy đổi cũ X% × 1,5 + Z × 3/800 và mọi sàn, trần hệ số); Z thành `SkillDef.Flat` (và `FlatNpc` cho phần chỉ cộng khi đánh NPC), A..E thành điểm cộng thẳng mỗi điểm thuộc tính (`SkillDef.AttrK`, cộng ở `Game.HitFlat`). Hệ số chỉnh tay cũ trong bảng OVR giữ đúng tỉ lệ so với hệ số tự sinh cùng thang cũ rồi áp lên số JX2 thô (khóa `raw` là số đã ở thang JX2). Đòn thường 100% lực đánh, 1,5 giây mỗi đòn. Chiêu kiểu cũ (Tân Thủ) chia hệ số cho 1,5 lúc nạp bảng. Độc giữ cách cũ (phần trăm lực đánh mỗi giây), phần theo thuộc tính cộng thẳng.

## 7. Phần phụ

- Nhân vật mới (cấp 1, chưa có món nào) nhận vũ khí, mão, áo, hạ y JX2 cấp 1 (`Game.StarterKit`): lực đánh JX2 là sát thương vũ khí cộng thuộc tính, tay không gần như không đánh được.
- Đồ sinh ngẫu nhiên bỏ các mẫu đặc biệt cấp yêu cầu thấp mà chỉ số cao bất thường (K vượt `Jx2Items.K_DROP` 1,25 so với trung vị cùng ô, cùng cấp; ví dụ Thạch Duyện kiếm yêu cầu cấp 10 có 300–450 ngoại công).
- Save bản 22: món JX2 chưa có chỉ số riêng thì gieo lúc dựng Game (`Game.ToJx2Base`), cùng RNG theo id món như lúc sinh.
- Kết quả sim 64 giờ (23/12/2026): chết 0, kẹt 0 ở cả 10 phái, nghỉ lâu nhất dưới 160 giây; cấp 20 lúc 12–23 giờ, cấp 30 lúc 27–58 giờ (trước 12–15 và 26–36 giờ).

## 8. Khinh công

Chủ dự án chốt ngày 23/12/2026: mọi nhân vật có sẵn khinh công (võ công căn bản, skill 20 "Khinh công" của JX2, thi triển Thế Vân Tung), không học, không lên cấp, không tốn nội lực. Khinh công không bị làm chậm hay tăng tốc thi triển: tốc đánh, tốc chạy, làm chậm, giảm tốc ra đòn và giảm hồi chiêu đều không đổi thời gian nhảy hay giãn cách. Nó chỉ bị khóa bởi tê liệt, phong (trói, phong tỏa khinh công như quyền Cái Bang) và khi người dùng không thi triển được chiêu (choáng, ngủ, loạn).

Số đo trong GameServer JX2 (phiên source offline, 23/12/2026; 18 khung mỗi giây, 60 điểm bản đồ mỗi ô):

| Số | Giá trị | Đo trong JX2 |
|---|---|---|
| Tầm | 10 ô | UseRange 600 điểm; bấm xa hơn thì nhảy đúng 600 theo hướng bấm, thời gian như nhảy đủ tầm |
| Cất cánh | đứng yên 5 khung đầu | pha cất cánh 8 khung, nhân vật bắt đầu đi từ khoảng khung 6 |
| Bay | đều 9 ô mỗi giây | 30 điểm mỗi khung, không tăng tốc hay giảm tốc |
| Hạ cánh | bắt đầu 2 khung trước khi dừng, sau khi dừng cứng người 7 khung | pha hạ cánh 8 khung, 2 khung đầu còn trượt |
| Cả cú | 12 + d/30 khung (d tính bằng điểm) | 600 điểm rảnh ở khung 32 (khoảng 1,78 giây), 300 điểm khung 22, 120 điểm khung 15 |
| Quãng ngắn dưới 2,5 ô | cứng người 6 khung | không có pha bay, cất cánh và hạ cánh mỗi pha 7 khung |
| Vướng vật cản | dừng ngay mép, hạ cánh còn 3 khung | không bay xuyên mép sân hay vùng chặn |
| Giãn cách | 9 khung tính từ lúc rảnh tay | lệnh lúc đang bay hay vừa rảnh tay bị bỏ, không xếp hàng |

Bấm một điểm thì nhảy tới đó, bấm ngay chỗ đứng thì nhảy hết tầm về hướng đang quay mặt. Nhảy theo đường thẳng. Trong lúc nhảy không ra chiêu được, chiêu bấm lúc đó chờ đáp đất rồi tung; dính khống chế giữa không trung thì vẫn bay hết cú. Khinh công không ngắt chiêu đang ra, kể cả niệm ấn: bấm lúc đó thì chờ chiêu xong rồi nhảy (đo được lệnh giữ suốt một chiêu dài 109 khung). Đang cưỡi ngựa thì xuống ngựa rồi nhảy (HorseLimit 1 của JX2). Trói, phong tỏa khinh công, choáng, ngủ, loạn chặn khinh công; làm chậm (50% và 90%), giảm tốc ra đòn, tốc đánh và tốc chạy cộng thêm 100% không đổi thời gian hay quãng nhảy. Tê liệt trong JX2 không chặn khinh công (đo với giá trị 100), nhưng chủ dự án dặn tê liệt phải chặn, và lõi đang coi tê liệt là choáng, nên game vẫn chặn. Trạng thái PK của JX2 tốn 5 điểm thể lực mỗi lần; game chưa có thể lực và trạng thái PK nên chưa tính.

## 9. Chưa đo, đang giả định

- Hệ số k = 0,85 theo chênh cấp (mới đo ở mục tiêu cao hơn 64–69 cấp).
- Công thức phòng phần trăm (mới một bia).
- Quy đổi thuộc tính ở các route có tâm pháp cộng Thân pháp, Linh hoạt vào công kích.
- Điểm khởi đầu của các dáng người khác.
- Khinh công: vật cản mỏng nằm giữa đường chưa thử (sân đo không có).
