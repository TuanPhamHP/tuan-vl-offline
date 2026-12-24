# Thương Hải Châu (Thương Hải Di Châu, 沧海遗珠)

Chủ dự án giao ngày 25/12/2026: làm trọn tính năng Thương Hải Di Châu, bám sát JX2 server nguyên bản; điểm nào phân vân thì chọn theo server. Nghiên cứu đầy đủ (nguồn từng số) lưu ở nháp của phiên `lackiem-5c`; tài liệu này gom lại phần dùng cho game.

Ký hiệu: **[S]** đọc thẳng từ source server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`), **[V]** từ trang VNG volam2.vnggames.com, **[Đ]** tự chọn khi JX2 không có số.

## 1. Thương Hải Di Châu trong JX2

- Không phải vật phẩm cộng điểm tiềm năng tự phân: đó là một **hệ trang bị riêng 7 ô châu** (mã server `left_pearl`, genre 0, detail 122), mở bằng nút "Thương Hải Châu" trong bảng nhân vật F3 **[S]** (`item_define.lua`: 7 ô `itempart_left_pearl_1..7`, kho riêng `pos_left_pearl_bag`).
- Ra ở Trung Quốc 19/09/2019 cùng bản 一世江湖, ở Việt Nam sau bảo trì 18/03/2020 với điều kiện "Tất cả nhân vật đạt chuyển sinh 1 trở lên" **[V]**; bản Trung Quốc mở bằng nhiệm vụ cho cấp từ 100 **[V]**. Script server chỉ đòi đã vào hệ phái (`CanEquipLeftPearl`: "Chưa gia nhập môn phái không thể dùng Thương Hải Châu") **[S]**.
- Châu có tiềm năng nhưng cộng thẳng như dòng đồ (châu Nguyệt +5 → 50 một tiềm năng, dòng phụ tiềm năng +10 → 50, bộ +25 → 55 hai tiềm năng), không phải điểm tự phân và không bị tẩy điểm **[S]**.

## 2. Châu

- **20 loại** theo chữ Hán trong tên tranh: Nhật, Nguyệt, Tinh, Thần, Thiên, Địa, Sơn, Hải, Phong, Vụ, Xuân, Hạ, Thu, Đông, Thủy, Thạch, Vân, Vũ, Tuyết, Sương **[S]** (`settings/item/left_pearl.txt` cột 13). Mỗi loại có 3 đến 6 viên khác dòng chính và một viên "Ngự Kình" (hộ giáp).
- **Cấp 1 tới 7.** Bảng có cột cấp 8 nhưng không có châu, script giám định chỉ nhận 1–7: game bỏ cấp 8 **[S]**.
- **Dòng chính** cố định theo viên và cấp (`left_pearl_attr.txt`), **không đổi khi tôi luyện** **[S]**.
- **Dòng phụ** theo cấp 1–7: 0, 0, 1, 1, 2, 3, 4 dòng (`g_tLevelAttrCount`; trang VNG ghi cấp 4 có 2 dòng, theo script là 1) **[S]**. Dòng phụ rút ngẫu nhiên theo trọng số xuất hiện của nhóm (`left_pearl_attr_group.txt`), không lặp trong một viên; mỗi dòng có trị khởi đầu và mức tăng mỗi lần tôi luyện (Sinh lực 5.000 + 2.000 mỗi lần, Sức mạnh +10, mỗi lần +2) **[S]**.
- **Trị số trong bảng gấp 10 lần số hiện** (Vọng Thư bảng ghi 50 hiện +5; khớp từng số với trang VNG) **[S][V]**: game chia 10, cùng cách với Kim Xà (`KimXa.RAW_DIV`).
- Tên viên đã giám định "Loại-Tên" (Nhật-U Dương, Nguyệt-Vọng Thư…), lời dẫn "Châu chứa sức mạnh to lớn, dùng trong hệ thống Thương Hải Châu.", phân loại Thần bí **[S]**. Tên, lời dẫn, tranh lấy nguyên của JX2 (quy tắc 6 của dự án).

## 3. Vật phẩm đi kèm

| Món | Lời dẫn JX2 | Game |
|---|---|---|
| Thương Hải Châu Cấp N (Chưa giám định), N = 1…7, loại khóa và không khóa | "Thương Hải Châu chưa giám định. Vào hệ thống Thương Hải Châu giám định, nhận 1 Thương Hải Châu Cấp N ngẫu nhiên." | Món ở `c.Mats` (đếm số), không chiếm ô túi |
| Bột Trân Châu | "Bột nhận được khi tách Thương Hải Châu, nguyên liệu không thể thiếu khi tôi luyện Thương Hải Châu." | Món ở `c.Mats`, luôn khóa |
| Tráp | Kho riêng 60 ô cho châu | Kho `c.PearlBag` 60 ô, có sẵn khi mở tính năng [Đ: JX2 là vật phẩm mở kho] |

## 4. Luật trang bị [S]

- 7 ô, mở cùng lúc khi dùng được tính năng (script không có điều kiện mở từng ô).
- **Mỗi loại và mỗi dòng chính chỉ một viên** ("Chỉ được trang bị 1 Thương Hải Châu cùng loại hoặc cùng thuộc tính chính").
- **Chỉ đổi châu khi ở kiểu PK Luyện Công** ("Chỉ có thể hoán đổi Thương Hải Châu trong kiểu Luyện Công"); game dùng `PkMode == "luyen"`.
- Đã vào hệ phái.
- **Điều kiện mở tính năng trong game [Đ theo bản chính thức]:** cấp từ 100 (bản Trung Quốc) hoặc đã trùng sinh ít nhất một lần (tương ứng "chuyển sinh 1 trở lên" của VNG). Script server không xét cấp, nhưng châu làm cho cuối game (một viên Nguyên Tự cấp 1 đã +5.000 sinh lực, cấp 7 +30.000); mở sớm hơn sẽ hạ độ khó, trái nguyên tắc giữ độ khó.

## 5. Giám định, tôi luyện, tách [S]

- **Giám định:** miễn phí, xóa một viên chưa giám định cấp N, ra một châu cấp N (`left_pearl_identify.txt`): mỗi loại trọng số ngang nhau (5% mỗi loại), trong loại theo trọng số từng viên (Nguyệt: năm viên tiềm năng 11% mỗi viên, Hồn Uyên "Tất cả thuộc tính" 1%, Ngự Kình 44%). Châu từ viên khóa cũng khóa. Viên có dòng chính game chưa có tác dụng không được ra (cùng cách Kim Xà bỏ dòng chưa có), trọng số chia lại cho viên còn lại.
- **Tôi luyện:** chỉ châu cấp 3 trở lên, tối đa 20 lần mỗi viên (`left_pearl_quenchmaxnum.txt`). Lần thứ n tốn 20n Bột Trân Châu và 10n vàng (bảng MoneyNeed; VNG ghi vàng [V]; game tính 10n × 10.000 đồng [Đ]). Tỉ lệ thành công theo cấp châu và số lần (`left_pearl_quench.txt`), lần thứ 5, 10, 15, 20 luôn thành công, cấp 7 luôn thành công. Thành công thì cộng mức tăng vào một dòng phụ đang có, chọn theo trọng số tôi luyện của nhóm ("淬炼成功 随机强化某条已有副属性"); không thêm dòng mới (trang VNG viết sai). Thành công hay thất bại thì số lần tôi luyện đều tăng. RNG riêng.
- **Tách:** châu cấp 1–7 ra 10, 20, 30, 60, 100, 150, 200 Bột Trân Châu (`left_pearl_disassembly.txt`), số lần tôi luyện không đổi số bột. Viên chưa giám định cấp 1–3 tách được (`left_pearl_disassembly_whitelist.txt`; VNG ghi không, theo server). Châu đang đeo không tách được.

## 6. Bộ châu [S]

- 25 bộ (`left_pearl_suit.txt`), dòng bộ đọc trong `item_attribute.txt` (cũng gấp 10). Bảy viên phải **đúng loại và đúng thứ tự ô 1 → 7** (cột SuitPermutation). **Cấp bộ bằng cấp thấp nhất** trong 7 viên.
- Dòng bộ 1 và 2 là chung; dòng 3 riêng theo hệ phái (cột `AttrID3_<route>`) chỉ bật ở bộ cấp 6–7 **[V]**: game chưa làm dòng 3 (hiệu ứng "xóa chờ kỹ năng" theo từng phái cần cơ chế riêng).
- Châu Vạn Tượng thay được cho loại bất kỳ trong bộ (tối đa 2) có trong bảng client nhưng không có trong bảng server: game chưa làm.
- Bộ cộng tiềm năng: Vị Ương (Sức mạnh, Gân cốt), Quý Bạch (Nội công, Linh hoạt), Lương Nguyệt (Thân pháp, Gân cốt), Cô Nguyệt (Linh hoạt, Gân cốt), Quất Đồ (Sức mạnh, Linh hoạt), Thụ Y (Sức mạnh, Thân pháp), Mộ Thương (Thân pháp, Linh hoạt), Cam Hương (Nội công, Thân pháp), Cô Tẩy (Nội công, Gân cốt): mỗi tiềm năng +25 → 55 theo cấp bộ, kèm Sinh lực %; Di Tắc, Tuế Mạo: tất cả thuộc tính +16 → 40.

## 7. Chỉ số trong game

- Dòng chính, dòng phụ, dòng bộ đi qua cùng đường với dòng đồ JX2 (`Jx2Attrs.MagicKey`, `Chars.AddAffix`): khóa tiềm năng cộng vào tiềm năng (kẹp trần 999 của thuộc tính), khóa phần trăm chia 100. `state_add_allability` là "Tất cả thuộc tính" (bảng client), cộng cả năm tiềm năng JX2.
- Loại hiệu ứng game chưa có (thể lực, hỗ trợ tấn công kéo dài, Vô Cụ, Phá Địch, hiệu quả thương dược…) thì dòng đó không được rút (dòng phụ) và viên có dòng chính đó không ra khi giám định, như Kim Xà. Danh sách loại có tác dụng ở `Data/ThuongHai.cs`.
- Cộng chỉ số qua một hàm riêng `Chars.PearlStats` gọi từ `CalcStats` (để phần Văn Sức của phiên khác đặt khối riêng ngay sau vòng duyệt đồ, không chung dòng).

## 8. Nguồn châu [Đ]

JX2 Việt Nam cho châu qua phó bản Kiếm Đãng Yên Vân (NPC Hoa Thánh Lạc Phi), lật bài mỗi ải ra viên chưa giám định cấp 1–7; bảng lật bài nằm trong engine nên không có tỉ lệ **[S][V]**. Game chưa có phó bản đó, dùng phó bản gần nhất là Tàng Kiếm:

- Qua mỗi ải Tàng Kiếm, mỗi người chơi đủ điều kiện mở tính năng được lật một lá: `ThuongHai.CARD_P` xác suất ra một viên chưa giám định (không khóa).
- Trùm (Boss) cấp từ 100 bị người chơi đủ điều kiện hạ: `ThuongHai.BOSS_P` xác suất ra một viên.
- Cấp viên theo trọng số `ThuongHai.DROP_W` (cấp 1 nhiều nhất, cấp 7 hiếm nhất; tỉ lệ cấp 4/5/6/7 theo đúng thứ tự của Bách Bảo Rương server KSG 1,5 / 0,75 / 0,25 / 0,07).

Hiện bản đồ mới tới cấp 61 nên tính năng chờ chương 2; luật, dữ liệu và giao diện đã đủ.

## 9. Save

`Char.Pearls` (7 ô, ô trống là null) và `Char.PearlBag` (Tráp, tối đa 60 món), SAVE_V 23 → 24 (migrate thêm hai trường rỗng). Viên chưa giám định và Bột Trân Châu ở `Char.Mats`. Châu là `Item` với `Slot = "pearl"`, `T = "lp<mã viên>"`, `Lvl` = cấp châu, `Plus` = số lần đã tôi luyện, `Affix` = dòng chính rồi các dòng phụ (`Affix.J` giữ mã dòng JX2 để tôi luyện cộng đúng mức tăng).

## 10. Giao diện

Nút "Thương Hải Châu" ở bảng Nhân vật (như `btnLeftPearl` của JX2) mở bảng riêng: 7 ô theo thứ tự, Tráp, viên chưa giám định, Bột Trân Châu, các nút Giám định, Tôi luyện, Tách, Tháo; dòng bộ đang bật. Tranh châu, viên chưa giám định, Bột Trân Châu, Tráp lấy từ SPR JX2 (`\image\item\canghaiyizhu\<loại><cấp>a1.spr` và `a0.spr`, `珍珠Na1.spr`, `珍珠粉末a1.spr`, `翡翠玉匣.spr`).

## 11. Điểm tiềm năng (phần liên quan)

Luật điểm tiềm năng do phiên `lackiem-84` làm (tài liệu `van-suc.md` mục 7), theo nghiên cứu cùng đợt: mỗi cấp 2–99 cho 3 + ⌊cấp/10⌋ điểm (`uplevel.txt`, tổng 744 tới cấp 99); năm cột sau là **Phục Sinh 1–5** (không phải chuyển sinh: `csm_fusheng3..5`, +120/+120/+100/+100/+100 khớp VNG); trần điểm tự phân mỗi tiềm năng 350, sau Phục Sinh 1–5 là 450/500/550/600/650; tổng mỗi thuộc tính 999; chỉ năm tiềm năng JX2 nhận điểm tự phân; save cũ được trả điểm (tẩy miễn phí) một lần. Thương Hải Châu không đụng điểm tự phân.

## 12. Chưa làm, chờ sau

- Dòng bộ thứ 3 theo hệ phái (cấp 6–7), châu Vạn Tượng, cấp 8.
- Khóa Tỏa Hồn, mở khóa rương; giao dịch châu với bot giang hồ.
- Các loại hiệu ứng game chưa có (thể lực, Vô Cụ, Phá Địch, hiệu quả thương dược, hỗ trợ kéo dài, hồi khi hạ địch).
