# Prompt cho agent thiết kế: tranh Tiểu Thế Giới bị mờ khi phóng, biển nướng sẵn trong nền map

Viết ngày 30/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Tiểu Thế Giới bản 2 vẽ bằng gói tranh `Assets/Game/Art/TieuTheGioi/Pack2/` mà bạn xuất bằng `Art/_Example/tieu-the-gioi/style-moi/cong-cu/xuat-moi.py`. Ngày 30/12/2026 chủ dự án xem trên điện thoại và thấy nhiều hình mờ nhòe, nhất là chiếc thuyền ở Bến Hư Không. Agent code đã sửa phần kỹ thuật và chỗ đặt. Phần còn lại là tranh gốc quá nhỏ so với cỡ vẽ, và hai biển nướng sẵn trong nền map cỡ 3 nằm đúng chỗ ruộng. Việc của bạn là xuất lại tranh. Bạn không viết code.

**Agent code đã làm (đừng làm lại):**
- Bản web nén mọi tranh `Pack2` bằng ASTC 6×6 thay 8×8. Nén 8×8 làm viền nâu đậm loang và vỡ khối khi phóng, đây là lý do chính khiến thuyền trông vỡ. Vật trong cảnh (neo đáy) có mipmap vì map tổng vẽ chúng nhỏ 0,12 tới 0,4 lần; người, thú, đồ nghề, ô ruộng, cây ruộng không có mipmap. Luật nằm ở `Editor/BuildWeb.cs` (`WebTextures.ApplyTtg`) và `Present/TtgKeys.CoMipmap`, nên lần nhập sau tự đặt lại dù `.meta` xuất ra vẫn ghi 8×8 và tắt mipmap. Bạn có thể sửa `xuat-moi.py` cho `.meta` ghi sẵn ASTC 6×6 (50) để hai bên khớp nhau.
- Hai mảnh nền màn khu và sáu mảnh nền map giờ chồng nhau 1 đơn vị, hết đường kẻ màu trời mảnh ở đường ghép.
- Dời chỗ thuyền, cầu tàu, biển ở Bến Hư Không; biển và luống ruộng ở Linh điền; vài biển, đèn, cây ở mười khu khác. Bố trí chỉnh bằng `python3 -I Tools/Ttg/chinh_bo_tri.py`. **Mỗi lần xuất lại `bo-tri.json` thì chạy lệnh này ngay sau `xuat-moi.py`**, hoặc đưa các chỗ đặt trong bảng `VAT`, `RUONG_KHU`, `RUONG_MAP` của tệp đó vào nguồn bố trí của bạn rồi báo agent code bỏ bảng. Lý do từng chỗ ghi ngay trong tệp.
- Thuyền ở Bến Hư Không đang vẽ rộng 234 đơn vị, bằng 1,5 lần tranh 156 × 132, thay cho 363 đơn vị như bố trí cũ để đỡ mờ.

**Đọc trước:** `docs/thiet-ke/giao-dien/tieu-the-gioi-2.md`, gồm mục 4 (`bo-tri.json`), mục 10 (tranh) và mục 11 (Chưa chốt điểm 7, 8; bảng điểm lệch dòng 17 tới 19). Tham khảo thêm `Art/_Example/tieu-the-gioi/style-moi/bang-tranh.tsv` (cỡ từng tệp).

**Cách đo:** màn chuẩn 2682 × 1320 điểm ảnh (điện thoại ngang, dpr 3) bằng khung 2688 × 1328, nên 1 đơn vị khung gần đúng 1 điểm ảnh. Tranh vẽ rộng hơn bề rộng tệp thì bị phóng và mờ. Map tổng còn zoom tới 2,4 lần. `xuat-moi.py` hiện thu tranh về trần 256 cho cảnh vật, 240 cho đồ khu `khu_*`, 512 cho tòa, 320 cho Lõi, và thu nền khu về 1792 × 888 (hai mảnh 896 × 888) rồi màn khu vẽ ra 2688 × 1328.

**Cần làm:**

1. **Xuất lại tranh lớn hơn** cho các tệp vẽ quá 1,5 lần cỡ tệp. Số trong ngoặc là bề rộng vẽ lớn nhất trong màn khu, và tệp nên rộng ít nhất chừng đó:
   - `thuyen` (cần khoảng 384 px để vẽ lại cỡ cũ 363, nặng nhất), `thap` (250; hiện 119 px), `dinh` (383; hiện 200), `cay_tron` (292; hiện 151), `hoa_dao` (280; hiện 148), `truc` (245; hiện 147), `den_da` (104; hiện 62), `cq_da_lon` (250; hiện 158).
   - Đồ khu: `khu_suc_1` (403; hiện 219), `khu_suc_2` (242; hiện 147), `day_a` (444; hiện 256), `tuulau` (375; hiện 244).
   - Tòa dáng 3 vẽ 750 tới 830 trong màn khu mà tệp bị thu về 512: `toa_to_linh_thu_3`, `toa_mo_3`, `toa_dan_phong_3`, `toa_dien_loi`, `toa_kho_3`, `toa_khi_phuong_3`. Nên xuất 1024 cho dáng 3, dáng 1 và 2 theo cùng tỉ lệ.
   - Nền khu: nếu ảnh ghép gốc `ghep-thu/_x_<khu>.png` có cỡ 2688 × 1328 thì xuất đủ cỡ thay vì thu về 1792 × 888. Mỗi mảnh không quá 1024 cạnh dài để giữ trần texture web, ví dụ chia 3 × 2 mảnh như nền map. Đổi số mảnh thì ghi lại để agent code sửa chỗ ghép.
   - Nền map: map zoom 2,4 lần nên chi tiết nướng sẵn (cây, người, biển) vỡ khi phóng gần. Nếu có ảnh gốc lớn hơn 2688 × 1328 thì đề xuất cỡ xuất và số mảnh trước khi làm, vì mỗi cỡ đảo là một gói tải riêng.
   - Giữ nguyên tên tệp, điểm neo, bố cục trong tranh, chỉ tăng độ phân giải. Agent code không cần sửa `w` trong `bo-tri.json` vì cỡ vẽ tính theo đơn vị khung.
2. **Nền map cỡ 3 (`map_3_*`):** hai biển nướng sẵn quanh Linh điền, ở khoảng (1155, 987) và (1514, 993) trên khung map, nằm đúng chỗ hai luống ruộng cuối của thiết kế. Đó là luống (1, 0) và (−1, 3) trên lưới luống, ô đầu ở (1482, 966) và (1196, 970). Map cỡ 3 vì thế đang chỉ vẽ 48 ô thay vì 60. Đề xuất dời hai biển ra ngoài vùng ruộng (hay bỏ khỏi nền) rồi nướng lại `map_3_*`, sau đó báo agent code đặt `MAP_SO_O["3"]` về 60 và thêm hai luống đó vào cuối `RUONG_MAP`. Map cỡ 2 cũng có một cây nướng sẵn ở chỗ luống (1, 1), nhưng cỡ 2 chỉ vẽ 36 ô nên không vướng. Khi nướng lại nền map (cả ba cỡ), sửa luôn khu Bến Hư Không cho khớp màn khu: cầu tàu nướng sẵn đang ở phía trên, xa chiếc thuyền ở mép vách; đặt cầu tàu ra mép vách cạnh thuyền, biển "Mua Một Tặng Hư Không" ở đầu cầu tàu.
3. Ghi kết quả vào mục 11 của `tieu-the-gioi-2.md` (Chưa chốt điểm 7, 8; bảng điểm lệch dòng 17 tới 19), cập nhật `bang-tranh.tsv`, rồi viết prompt ngắn cho agent code nếu cần đổi code (số mảnh nền, cỡ vẽ, số ô map).

**Không làm:** không đổi tên tệp hay vẽ thêm vật mới ngoài danh sách trên, không đổi chữ biển quảng cáo.
