# Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp

Chủ dự án chốt ngày 27/12/2026: làm theo server JX2 offline, chỗ server bỏ trống thì theo VNG, chỗ tự quyết ghi **[Đ]**. Dữ liệu ở `Assets/Game/Core/Data/NgoiSao.cs`, luật ở `Sim/Game.NgoiSao.cs`, auto ở `Bot/Bot.NgoiSao.cs`, hội thoại Lễ quan ở `Runtime/UI/HudNgoiSao.cs`, thẻ Thế Giới ở `Runtime/UI/Panels/QuestsPanel.NgoiSao.cs`, test `NgoiSaoTests`. Mọi số đếm nằm ở `c.Mats` (khóa `ns_*`, `noa_*`, `bh_*`), không đổi hình dạng save, không gieo ngẫu nhiên.

## 1. Nguồn server

Thư mục `~/personal/jx2offline_tuan/extract/server/script/`:

| Tệp | Việc |
|---|---|
| `online_activites/2010_04/activities_01/item/item_luckystar.lua` | Dùng Ngôi Sao May Mắn (2/1/30191): cấp 10, bảy đại thành, `LUCKY_STAR_MAX_USE = 16`, một sao một lúc |
| `online_activites/2010_09/activites_02/time_trigger.lua` | Bộ đếm của sao: mỗi 15 giây một lần kinh nghiệm theo `tLuckyRewardExp`, bốn lần, rời thành thì tắt |
| `vng/award/feature_award.lua` | `Use_Award_NgoiSao`, `Use_Award_NgoiSao_16`, `Use_Award_NuOa`, `Use_Award_NuOa_100` |
| `online_activites/2010_03/activites_01/item/item_nvwabaohe.lua` | Dùng Nữ Oa Bảo Hạp (2/1/30154): cấp 73, đã vào phái, 100 hộp mỗi ngày |
| `online/viet_event/volambaohap/head.lua` | Võ Lâm Bảo Hạp (2/1/30132): đổi hộp lấy chìa khóa, Quân Công; mở chìa; `Rec_VLBH` nhận hộp |
| `online_activites/head/activity_kill_npc_task.lua`, `online/viet_event/firework_10/head.lua` | Hai hoạt động rơi hộp |
| `ksgvn/autoexec/ksg_system.lua`, `ksg_system_listener.lua` | Mốc 16, 32 sao và 100, 200 Nữ Oa: 10 Túi Quà Võ Lâm, 50 Hộp Quà Sự Kiện |
| `settings/item/other.txt` (bảng món) | Tên, lời dẫn, tranh lớn của sáu món; `ib.txt`: giá Ngự Các |

## 2. Ngôi Sao May Mắn

- **Nguồn**: Ngự Các mục Lạc Viên, 50 xu (100 linh thạch, Ngự Các khóa gấp `LSK_RATE`) theo `ib.txt`.
- **Dùng** (nút Dùng ở Túi đồ): cấp 10 trở lên (đã trùng sinh thì luôn đủ), đứng ở một trong bảy đại thành (`Jx2Maps.TOWNS`: Tuyền Châu, Dương Châu, Biện Kinh, Thành Đô, Tương Dương, Đại Lý, Phượng Tường), chưa đủ 16 sao hôm nay (ngày GMT+7 theo `c.Epoch`), không có sao khác đang chạy. Chữ lỗi lấy nguyên của server.
- **Mỗi sao**: 20 chân khí (đã có cảnh giới Kinh mạch, `KmGainQi`), 50 công trạng khi đã vào phe (`GetTask(701) ≠ 0`). Bật bộ đếm 60 giây theo đồng hồ game (`NsTick` trong `Game.Tick`): giây 15, 30, 45, 60 mỗi lần nhận kinh nghiệm của sao thứ n trong ngày: 2, 2, 2, 4, 5, 5, 5, 8, 2, 2, 2, 4, 5, 5, 5, 10 triệu kinh nghiệm JX2 (cả ngày 272 triệu). Rời thành (hay vào Thử võ công) thì bộ đếm tắt, mất các lần còn lại như server. Kinh nghiệm JX2 quy về game bằng `WorldBoss.Xp` (cùng phần trăm một cấp, mốc cấp 90) như các hoạt động JX2 khác **[Đ]**. Bộ đếm lưu ở `c.Mats`, nên thoát game giữa chừng thì lần sau vào vẫn chạy tiếp.
- **Sao thứ 16**: 6 vàng, 60 phút Bạch Câu Hoàn cộng vào quỹ ủy thác (`Economy.OFFLINE_S`), 60 phút Tụ Linh (`KinhMach.K_TU_LINH_S`). 60 phút Tam Thanh Hoàn và 60 phút Lục Thần Hoàn vào quỹ thường (`UyThac.K_TT`, `K_LT`; thêm ngày 27/12/2026, `docs/thiet-ke/mon-chua-co.md` mục 14).
- **Mốc ksg_system**: dùng sao thứ 16 nhận 10 Túi Quà Võ Lâm (`TqGive`, theo trần ngày của túi) và 50 Hộp Quà Sự Kiện (`SktGive`, nhân `BOX_MUL`). Mốc 32 không tới được vì game không có Danh phận Đại Hiệp **[Đ]**. Nối luôn nguồn đang treo ở `thoi-trang.md` mục 15.6.
- Bỏ **[Đ]**: 3 Linh Lực Bạn Đồng Hành mỗi sao, điểm nâng cấp Bạn Đồng Hành ở lần 60 giây (game chưa có Bạn Đồng Hành); nguyên liệu sự kiện tháng 6, 7/2011 (`VietLuckyStar`), Tiểu Như Ý trước 20/01/2013, chuỗi Chuyển Sinh 6, cdkey; hạn dùng 31/12/2017 của món.

## 3. Nữ Oa Bảo Hạp

Server có đủ dữ liệu (`item_nvwabaohe.lua`), nên làm luôn.

- **Nguồn**: Ngự Các mục Lạc Viên, 2 xu (4 linh thạch).
- **Dùng**: cấp 73, đã vào phái, 100 hộp mỗi ngày (VBonus 200 không có). Dùng ở đâu cũng được. Túi đồ cho chọn số hộp, ghi một dòng gộp.
- **Mỗi hộp**: 1 triệu kinh nghiệm JX2 quy đổi, 2 chân khí, 2 công trạng (server cộng cả khi chưa vào phe, game giữ như vậy).
- **Hộp thứ 100**: 3 Đại Nhân Sâm, 3 Tiểu Nhân Sâm, 3 Tu Chân Yếu Quyết (hạn 7 ngày bỏ như mọi món của game), 30 vàng; mốc ksg_system 100 nhận 10 Túi Quà Võ Lâm, 50 Hộp Quà Sự Kiện. Điểm kinh nghiệm, Linh Lực Bạn Đồng Hành bỏ **[Đ]**.
- Bỏ **[Đ]**: nhiệm vụ Làm Giàu, chuyển sinh 5, 6, nguyên liệu sự kiện cũ.

## 4. Võ Lâm Bảo Hạp

### 4.1 Nhận hộp (chủ dự án chọn cả hai cách; ngày 27/12/2026 chốt giữ hai nguồn thay thế truy nã lớn đầu ngày và bánh Sự kiện tháng)

| Nguồn | Server | Trong game |
|---|---|---|
| Online | `Rec_VLBH`: cấp 80, kỹ năng 55 đủ cấp, bấm mỗi 3 phút được 2 hộp trong ba khung giờ, 100 hộp ngày, 1.400 hộp tuần | Như VNG chủ dự án chọn: online đủ 3 phút được 1 hộp, tối đa 100 hộp mỗi ngày, tự nhận không cần bấm (`BhOnline` gọi từ `AddOnline`, Runtime cộng giây game đang mở). Giữ điều kiện cấp 80, kỹ năng 55 của `Rec_VLBH`; bỏ khung giờ và trần tuần (100 × 7 không vượt 1.400) **[Đ]**. Sim không gọi |
| Nhiệm vụ diệt quái hằng tháng | Bước 2 của nhiệm vụ ngày (`fakct_Award201404_TaskStep_2`): 100 hộp | Game chưa có nhiệm vụ này: trao 100 hộp khi trả lệnh truy nã lớn đầu tiên trong ngày (lệnh thứ 5, cũng phải hạ khoảng 100 con), mỗi ngày một lần **[Đ]** |
| Đốt pháo hoa thứ Năm tới Chủ nhật | `firework_10`: cấp 73, 60 lần mỗi ngày, lần thứ 2, 4, 6… được 1 hộp | Game chưa có đốt pháo hoa theo giờ: tính theo bánh Sự kiện tháng dùng trong ngày (cũng là món dùng lấy kinh nghiệm), thứ Năm tới Chủ nhật, cấp 73, đếm tối đa 60 bánh, tối đa 30 hộp mỗi ngày **[Đ]** |

Không làm **[Đ]**: thưởng VIP và điểm tích lũy hoạt động phụ (`acitivity_additional_head.lua`: 2.010 và 9.999 hộp), Chí Tôn Vương Lệnh máy chủ mới (999 hộp), hỗ trợ 900 hộp (`HoTroVLBH`), nhận tiện lợi 20 hộp bằng 20 vàng (`Rec_VLBH_2`).

### 4.2 Đổi hộp ở Lễ quan

Server đổi qua Tiếu Ngạo Giang Hồ Lục (vật phẩm tân thủ). Game chưa có món đó nên đặt ở **Lễ quan ở Tuyền Châu** (礼官, `jx100_21`, vai `baohap`; sinh bằng `NPC_ROLE_CS` của `Tools/Jx2Gen/jx2link.py`) **[Đ]**. Đổi cần cấp 79 và kỹ năng cấp 55 của lưu phái đủ cấp 7 (`gf_Check55MaxSkill`, cùng bảng `BossSuMon.SKILL55`); mỗi lần 1 tới 10. Món ra không khóa; hạn 7 ngày của Quân Công bỏ.

| Món ra | Bằng vàng | Bằng Vật phẩm Xu |
|---|---|---|
| Chìa Khóa Thanh Đồng | 10 hộp, 11 vàng | 10 hộp, 3 xu |
| Chìa Khóa Bạch Ngân | 100 hộp, 123 vàng | 100 hộp, 30 xu |
| Chìa Khóa Vàng | 999 hộp, 1.200 vàng | 999 hộp, 349 xu |
| Quân Công Huy Hoàng (Huy Hiệu Chiến Công Huy Hoàng 2/1/9977) | 999 hộp, 869 vàng | 999 hộp, 249 xu |
| Quân Công Đại (2/1/9998) | | 399 hộp, 99 xu |
| Quân Công Chương (2/1/9999) | | 99 hộp, 24 xu |

Tụ Linh Tiên Đơn (449 hộp, 249 xu) mở lại ngày 27/12/2026 khi game có món này (`docs/thiet-ke/mon-chua-co.md`); Đại Ngân Phiếu server đã tắt. Vàng quy về Đồng bằng `TrangBiBo.Money`; Vật phẩm Xu là món `TrangBiBoCt.XU`.

### 4.3 Mở chìa khóa

`receive_keyprize`: cấp 79 (server không xét kỹ năng 55 ở bước này). Mở ở Túi đồ hay ở Lễ quan.

| Chìa | Kinh nghiệm JX2 | Quân công |
|---|---|---|
| Thanh Đồng | 1 triệu | 0 |
| Bạch Ngân | 10 triệu | 200 |
| Vàng | 120 triệu | 3.500 |

Trần mỗi tuần (thứ Hai GMT+7, `NangDong.WeekOf`): 1,8 tỷ kinh nghiệm JX2 (180.000 vạn) và 52.500 quân công. Chìa cuối chỉ cho phần kinh nghiệm còn lại của trần; chạm trần kinh nghiệm hay trần quân công thì không mở được nữa, như server. Quân công chỉ cộng khi đã vào phe; như server, phần kẹp theo trần chỉ dùng để đếm, còn cộng đủ số của chìa. Cột chân khí của server đã bị chú thích, không trao. Cửa hàng Chìa Khóa Vàng (`gold_key_shop`) server đã tắt; chủ dự án chốt mở lại ngày 27/12/2026 ở Lễ quan: đổi Cường Hóa Quyển 12 tới 15, rút thưởng có 33% Mảnh Bạch Kim (`docs/thiet-ke/chia-khoa-vang.md`).

## 5. Auto

- Nữ Oa: như vật phẩm danh vọng ba phe, mỗi khi `g.Rev` đổi thì dùng hết lượt ngày (lệnh công khai `UseGoodsN`).
- Ngôi Sao: auto ở bảy đại thành thì dùng sao khi được, rồi đứng yên trong thành tới khi sao cháy hết (tối đa 16 phút mỗi ngày) vì rời thành là mất lần còn lại. Boss thế giới, Lan Hoa xét trước.
- Võ Lâm Bảo Hạp: đổi tốn vàng hay xu nên auto không đổi, không mở chìa **[Đ]**.
- Sim không có sao, Nữ Oa và không gọi `AddOnline`; hộp từ truy nã, bánh sự kiện chỉ là món nằm trong `c.Mats`, không đổi nhịp lên cấp.

## 6. Giao diện

- Thẻ "Ngôi Sao, Bảo Hạp" là tab con thứ 11 của tab Hoạt động bảng Thế Giới (`H_NS`, sau Lan Hoa, Anh Tử): lời dẫn tạm, các dòng Ngôi Sao, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp, Đổi chìa khóa, Tuần này; nhãn trên tranh "Hôm nay x/16 sao" hay "Sao đang cháy · còn mm:ss"; câu tình trạng đếm ngược tới hộp online kế tiếp; quà năm nhóm đọc từ `Data/NgoiSao.cs`; nút Tới nơi đưa tới Lễ quan.
- Hội thoại Lễ quan: hai dòng tình trạng (hộp, xu, hộp online hôm nay, trần tuần), mỗi cách đổi một nút (đổi số lần làm được lúc này, tối đa 10), mỗi loại chìa đang mang một nút mở hết.
- Icon gốc JX2 ở atlas `goods-icons.png` ô 440 tới 445 (`gen_goods.py` khối `NS_FIRST_CELL`, dải 440 tới 459 của phiên này; ô 446 tới 459 còn trống).

## 7. Chưa chốt

- Tranh thẻ, lời dẫn thẻ, nhãn, câu tình trạng: chờ agent thiết kế (mục 8 của `giao-dien/the-gioi.md`).
- Lễ quan ở Tuyền Châu là chỗ tự chọn để đổi hộp; nếu chủ dự án muốn có Tiếu Ngạo Giang Hồ Lục như server thì chuyển sang món đó.
- Ngôi Sao, Nữ Oa của VNG còn cho Linh Lực, điểm Bạn Đồng Hành: thêm khi game có Bạn Đồng Hành.
- Tụ Linh Tiên Đơn đã vào bảng đổi từ 27/12/2026. Tam Thanh Hoàn, Lục Thần Hoàn đã có từ 27/12/2026, sao thứ 16 trao phút như server.
- Trị Quốc Bình Thiên Hạ (VNG, nộp Nữ Oa Bảo Hạp, Ngôi Sao May Mắn ở hướng Cúng Tế) chưa làm.
