// Món của bảng thưởng phó bản (Vạn Kiếm Trũng, Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung) mà trước đây game chưa có, nhóm A: dùng được ngay với
// hệ game đã có (docs/thiet-ke/mon-pho-ban.md; nghiên cứu ở scratchpad mon-chua-co.tsv của phiên). Tên, lời dẫn của other.txt, quest.txt của server;
// công dụng theo script dùng của từng món. Luật chạy ở Sim/Game.MonPhoBan.cs.
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class MonPhoBan
    {
        /* ---------- Khóa món hàng (c.Mats) ---------- */
        public const string MANH_TU_CHAN = "manh_tu_chan_yeu_quyet", THANH_VAT = "thanh_vat_su_mon", BACH_CAU_TIEN = "bach_cau_tien_don",
            MANH_THIEN_MON = "manh_thien_mon", TUI_TIEN = "tui_tien", NHAN_SAM_VN = "nhan_sam_van_nam", MANH_THIEN_CANG = "manh_thien_cang",
            TT_LINH_THACH = "thien_thach_linh_thach", BAO_THIEN_THACH = "bao_thien_thach", HOA_THI_BICH = "hoa_thi_bich", TAY_TUY_LINH = "tay_tuy_linh_don", BAT_BAO_TAY_TUY = "bat_bao_tay_tuy_tien_don",
            MANH_HC6 = "manh_huy_chuong_kx6", MANH_HC7 = "manh_huy_chuong_kx7";
        /// <summary>
        /// Món chưa có lô 3 (docs/thiet-ke/mon-chua-co.md mục 5, 6): Mảnh Giày Kim Xà cấp 6 2/1/31383, Mảnh Phi Phong Kim Xà cấp 6 31385, Mảnh Giày cấp 7
        /// 31397, Mảnh Phi Phong cấp 7 31399 (ghép như mảnh huy chương); Rương Trấn Phái 2/1/50027 (ksgvn/item/item_ruongtranphai.lua)
        /// </summary>
        public const string MANH_GIAY6 = "manh_giay_kx6", MANH_PP6 = "manh_phi_phong_kx6", MANH_GIAY7 = "manh_giay_kx7", MANH_PP7 = "manh_phi_phong_kx7",
            RUONG_TRAN_PHAI = "ruong_tran_phai";
        /// <summary>
        /// Kim Xà vòng 3 (docs/thiet-ke/kim-xa.md mục 10): Luyện Lô Thiết cấp 1 tới 7 (2/1/30527–30532, 31401; tinh luyện), Tẩy Tâm Thạch cấp
        /// 1 tới 6 (30521–30526; trùng luyện, server tắt), hai loại khoáng (30536, 30537), Bí Ngân Toản, Bí Ngân Chùy (30538, 30539), Băng Tinh
        /// Thạch (30554). Luật ở Data/KimXa.cs, Sim/Game.KimXa.cs
        /// </summary>
        public const string KHOANG_TTT = "khoang_tay_tam_thach", KHOANG_LLT = "khoang_luyen_lo_thiet", BI_NGAN_TOAN = "bi_ngan_toan", BI_NGAN_CHUY = "bi_ngan_chuy",
            BANG_TINH = "bang_tinh_thach";
        /// <summary>
        /// Kim Xà vòng 4 (docs/thiet-ke/kim-xa.md mục 11): Mảnh Thiên thạch 2/2/7 (cường hóa +1 tới +4), Hộp Mảnh Thiên Thạch (Nhỏ) 2/1/30788 ra 10
        /// mảnh, Bao mảnh Thiên Thạch 2/1/1049 ra 100 mảnh, Đại Định Hồn 2/1/1113 (giữ +10 khi cường hóa thất bại)
        /// </summary>
        public const string MANH_TT = "manh_thien_thach", HOP_MANH_TT = "hop_manh_thien_thach", BAO_MANH_TT = "bao_manh_thien_thach", DAI_DINH_HON = "dai_dinh_hon";
        public const double HOP_MANH_N = 10, BAO_MANH_N = 100;
        public const int LLT_MAX = 7, TTT_MAX = 6;
        /// <summary>Khóa Luyện Lô Thiết, Tẩy Tâm Thạch cấp k</summary>
        public static string Llt(int k) => "luyen_lo_thiet_" + k;
        public static string Ttt(int k) => "tay_tam_thach_" + k;
        /// <summary>Cấp của một viên Luyện Lô Thiết (0 khi không phải)</summary>
        public static int LltLv(string id) { for (int k = 1; k <= LLT_MAX; k++) if (id == Llt(k)) return k; return 0; }
        public static int TttLv(string id) { for (int k = 1; k <= TTT_MAX; k++) if (id == Ttt(k)) return k; return 0; }

        /* ---------- Ma Đao Thạch: mài vũ khí (docs/thiet-ke/mon-pho-ban.md mục 2) ---------- */
        /// <summary>
        /// Ma Đao Thạch cấp 1, 2, 3 (2/1/30428–30430, other.txt dòng 1788 tới 1790; script item_knife_stone.lua gọi KnifeStone của engine): gieo
        /// lại lực công gốc của một vũ khí, giữ cường hóa, dòng thuộc tính, khóa. Luật ở Sim/Game.MonPhoBan.cs (KnifeWhy, Knife), gieo ở Items.KnifeRoll
        /// </summary>
        public const string MDT_1 = "ma_dao_thach_1", MDT_2 = "ma_dao_thach_2", MDT_3 = "ma_dao_thach_3";
        public static readonly string[] MDT = { MDT_1, MDT_2, MDT_3 };
        /// <summary>Cấp của một viên Ma Đao Thạch (0 khi không phải)</summary>
        public static int MdtLv(string id) { for (int k = 0; k < MDT.Length; k++) if (id == MDT[k]) return k + 1; return 0; }
        /// <summary>Ô atlas jx2goods của Ma Đao Thạch cấp 1 (gen_goods.py MDT_FIRST_CELL, ô cố định AT); cấp 2, 3 ở hai ô kế tiếp</summary>
        public const int MDT_CELL = 315;
        /// <summary>Cấp cường hóa cao nhất mài được: bảng item_knife_stone.txt chỉ có dòng +0 tới +15, vũ khí +16 trở lên không mài được [Đ]</summary>
        public const double KNIFE_PLUS_MAX = 15;
        /// <summary>Bảng item_knife_stone.txt dòng 2 tới 17, theo cấp cường hóa +0..+15: loại đá (cấp Ma Đao Thạch), số viên; vàng JX2 là cấp cường hóa + 1</summary>
        public static readonly int[] KNIFE_STONE = { 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3 };
        public static readonly double[] KNIFE_N = { 1, 2, 3, 4, 5, 6, 1, 2, 3, 4, 5, 1, 2, 3, 4, 5 };
        /// <summary>Chi phí mài vũ khí cường hóa +plus: khóa món đá, số viên, vàng JX2 (NeedMoney, quy sang Đồng bằng TrangBiBo.Money); false khi ngoài bảng</summary>
        public static bool KnifeCost(double plus, out string stone, out double n, out double vang)
        {
            stone = null; n = 0; vang = 0;
            if (!(plus >= 0) || plus > KNIFE_PLUS_MAX || plus != System.Math.Floor(plus)) return false;
            int p = (int)plus; stone = MDT[KNIFE_STONE[p] - 1]; n = KNIFE_N[p]; vang = p + 1; return true;
        }
        /// <summary>
        /// Năm dải gieo của engine cho vũ khí sinh từ 01/09/2013 (bảng 0x13EDAC0 của SO2GameSvrD, hàm 0x77C6EE): trọng số trên 100, cận dưới, cận trên
        /// (phần trăm so với bảng). Mài đặt lại mốc sinh món bằng giờ hiện tại nên luôn gieo theo năm dải này
        /// </summary>
        public static readonly (double W, double Lo, double Hi)[] KNIFE_BANDS = { (50, -10, 0), (35, 0, 4), (10, 4, 7), (4, 7, 9), (1, 9, 10) };
        /// <summary>Khóa c.Mats: số lần đã mài của nhân vật, góp vào hạt RNG riêng của lần mài (Game.Knife) để không lệch chuỗi chiến đấu</summary>
        public const string K_KNIFE_N = "mai_vk_n";
        /// <summary>Hệ số của bộ đếm lần mài trong hạt RNG: id món × 7919 + 31 (hạt gieo lúc sinh, Items.RollJx2Base) + KNIFE_SEED_K × (số lần đã mài + 1)</summary>
        public const double KNIFE_SEED_K = 104729;

        /* ---------- Công dụng (script dùng của server) ---------- */
        /// <summary>Mảnh Tu Chân Yếu Quyết 2/1/30315: 50 điểm tu luyện mỗi mảnh (item_use_add.ini dòng 24, ModifyPopur), không vượt trần tu vi</summary>
        public const double TU_CHAN_MANH = 50;
        /// <summary>Thánh Vật Sư Môn 2/1/30311: 2 điểm cống hiến sư môn (item_use_add.ini dòng 22)</summary>
        public const double THANH_VAT_PTS = 2;
        /// <summary>Bạch Câu Tiên Đơn 2/1/1008: 8 giờ ủy thác rời mạng, hiệu quả gấp 2 Bạch Câu Hoàn (baiju.lua dòng 45 tới 50, lời dẫn)</summary>
        public const double TIEN_XP = 2;
        /// <summary>Mảnh Thiên Môn 2/1/30410: 200 mảnh ghép 1 Thiên Môn Kim Lệnh (item_tianmensuipian.lua dòng 10 tới 23)</summary>
        public const double THIEN_MON_GHEP = 200;
        /// <summary>Túi tiền 2/1/30367: nhận tiền bằng giá bán của món, 9 vàng JX2 (jinqiandai.lua dòng 3 tới 10)</summary>
        public const double TUI_TIEN_VANG = 9;
        /// <summary>Nhân Sâm Vạn Năm 2/1/30071: 5.000.000 kinh nghiệm JX2, từ cấp 60, tối đa 200 viên mỗi tháng (ginseng_item.lua dòng 14 tới 39)</summary>
        public const double NHAN_SAM_XP = 5000000, NHAN_SAM_LVL = 60, NHAN_SAM_MONTH = 200;
        public const string K_NHAN_SAM_THANG = "nsvn_thang", K_NHAN_SAM_N = "nsvn_n";
        /// <summary>
        /// Nhân Sâm (Vô): quà dùng đủ 8.000 bánh A, B của Sự kiện tháng (chủ dự án 01/01/2027, không có ở server): mỗi viên NHAN_SAM_VO_XP kinh
        /// nghiệm cộng thẳng, không trần tháng; tranh mượn ô Nhân Sâm Vạn Năm của client, khung phẩm cao hơn một bậc
        /// </summary>
        public const string NHAN_SAM_VO = "nhan_sam_vo";
        public const double NHAN_SAM_VO_XP = 1e9;
        /// <summary>Mảnh Thiên Cang 2/1/30390: 1 mảnh đổi 400.000 kinh nghiệm JX2, hay 999 mảnh ghép 1 Thiên Cang Lệnh báo toàn server (tiangangsuipian.lua dòng 19 tới 57)</summary>
        public const double THIEN_CANG_XP = 400000, THIEN_CANG_GHEP = 999;
        /// <summary>
        /// Mảnh Huy Chương Kim Xà cấp 6 2/1/31384, cấp 7 2/1/31398: đủ 1.000 mảnh trùng luyện được một huy chương 6, 7 sao (lời dẫn; script
        /// golden_snake_equip_fragment.lua không có trong bản bung). Game bốc đều một trong ba huy chương của bậc [Đ]
        /// </summary>
        public const double HC_GHEP = 1000;
        public static readonly string[] HC6 = { "153_32", "153_33", "153_34" }, HC7 = { "153_35", "153_36", "153_37" };
        /// <summary>Giày, phi phong Kim Xà 6, 7 sao (KimXaData 154_32–37, 152_32–37): mảnh giày, phi phong cùng luật 1.000 mảnh, bốc đều một trong ba của bậc [Đ]</summary>
        public static readonly string[] GIAY6 = { "154_32", "154_33", "154_34" }, GIAY7 = { "154_35", "154_36", "154_37" }, PP6 = { "152_32", "152_33", "152_34" }, PP7 = { "152_35", "152_36", "152_37" };
        /// <summary>Bộ mẫu Kim Xà mà mảnh id trùng luyện ra (huy chương, giày, phi phong cấp 6, 7); null khi id không phải mảnh Kim Xà</summary>
        public static string[] KxSet(string id) => id == MANH_HC6 ? HC6 : id == MANH_HC7 ? HC7 : id == MANH_GIAY6 ? GIAY6 : id == MANH_GIAY7 ? GIAY7 : id == MANH_PP6 ? PP6 : id == MANH_PP7 ? PP7 : null;
        /// <summary>
        /// Id của lá bài là bình thuốc (ThuongHai.CARD_FREE_GOODS): "pot:" rồi chuỗi bậc bình như POTS ("hp:1"); Thiên Môn Hồng Dược 1/0/30003, Lam Dược
        /// 30004 là thuốc cấp 2 nên quy về bình bậc 2 của game, bỏ luật chỉ dùng trong phó bản của server (item_tianmen_medicine.lua) [Đ]
        /// </summary>
        public const string POT_ID = "pot:";
        public static string PotSpec(string id) => id != null && id.StartsWith(POT_ID, System.StringComparison.Ordinal) ? id.Substring(POT_ID.Length) : null;
        /// <summary>
        /// Thiên Thạch linh thạch 2/1/1068: ở Thợ rèn Lưu nâng thẳng một món dưới +7 lên +7 (cường hóa cao cấp, kiểu 1 của engine 0x850b47). Chủ dự
        /// án chốt 28/12/2026 mở cho mọi món như server: món có bảng cường hóa của engine là vũ khí, mão, áo, hạ y và Kim Xà (áo choàng, huy
        /// chương, giày; VNG 10/07/2013); trang sức không có bảng (docs/thiet-ke/gia-cho-cuong-hoa.md)
        /// </summary>
        public const double TT_LINH_PLUS = 7;
        public static readonly string[] TT_LINH_SLOTS = { "weapon", "helm", "armor", "pants", "cape", "badge", "foot" };
        /// <summary>Bao Thiên Thạch 2/1/1050: 100 Thiên thạch 2/2/8 (dabaoyuntie.lua dòng 16 tới 33)</summary>
        public const double BAO_THIEN_THACH_N = 100;
        /// <summary>Hòa Thị Bích 2/1/1001: đổi 2.000 vàng; cấp 50 trở xuống không dùng được, cấp 51 tới 75 mỗi ngày một viên, trên 75 không giới hạn (heshibi.lua dòng 17 tới 70)</summary>
        public const double HTB_VANG = 2000, HTB_LVL_MIN = 51, HTB_LVL_FREE = 76;
        public const string K_HTB_DAY = "htb_ngay";
        /// <summary>
        /// Ba hạt giống của bảng thưởng là hạt cây Bồ Đề của game (chủ dự án 26/12/2026: hệ cây Bát Nhã của JX2 chính là cây Bồ Đề, sửa cho đồng bộ):
        /// Cây Bát Nhã nhỏ 2/0/504 → Bồ Đề Bình Dân, Cây Bát Nhã (Đa Mật, cần vào phái, rơi trái) 2/0/398 → Bồ Đề Rụng Vàng, Cây Tứ Linh (bốn loại
        /// quả) 2/1/30269 → Hồ Lô Hên Xui. Luật trồng theo Data/Plants.cs (docs/thiet-ke/trong-cay.md), không theo script server (đã tắt)
        /// </summary>
        public static readonly Dictionary<string, string> SEED_OF = new Dictionary<string, string>
        {
            ["2,0,504"] = "hat_bo_de_binh_dan", ["2,0,398"] = "hat_bo_de_vang", ["2,1,30269"] = "hat_ho_lo",
        };
        /// <summary>Khóa hạt riêng của bản f687d8d (đã phát qua bảng thưởng) → hạt cây Bồ Đề; Game chuyển khi nạp nhân vật</summary>
        public static readonly (string Old, string New)[] SEED_RENAME = { ("hat_bat_nha_nho", "hat_bo_de_binh_dan"), ("hat_bat_nha", "hat_bo_de_vang"), ("hat_tu_linh", "hat_ho_lo") };

        /// <summary>
        /// Thuốc JX2 của bảng thưởng trỏ thẳng bình cùng mã của Economy.POTS ("dòng:cấp − 1"; thuốc JX2 từ save bản 28). Thuốc cấp 6 của Sự kiện
        /// tháng, lá Thương Hải chưa có trong bộ thuốc của game nên quy về cấp 5 cùng dòng; Thiên Môn Hồng, Lam Dược (chỉ dùng trong phó bản)
        /// quy về cấp 2 cùng dòng như trước [Đ]
        /// </summary>
        public static readonly Dictionary<string, string> POTS = new Dictionary<string, string>
        {
            ["1,0,6"] = "hp:4",        // Hắc Ngọc Đoạn Tục Cao
            ["1,0,16"] = "hm:4",       // Sinh Sinh Hóa Tán
            ["1,0,11"] = "mp:4",       // Vạn Vật Quy Nguyên Đơn
            ["1,0,32"] = "cc:0",       // Cửu Chuyển Hoàn Hồn Đan
            // Thuốc cấp 6 của Sự kiện tháng, lá Thương Hải (docs/thiet-ke/mon-chua-co.md lô 3; cột Cấp của usable.txt là 6 và 2)
            ["1,0,30009"] = "hp:4",       // Linh Chi Tục Mệnh Hoàn: hồi sinh lực tức thì
            ["1,0,30010"] = "mp:4",       // Dao Trì Đại Hoàn Đơn: bổ sung nội lực
            ["1,0,30011"] = "hm:4",       // Tuyết Sâm Phản Khí Hoàn: hồi cả khí huyết, nội lực
            ["1,0,30003"] = "hp:1",       // Thiên Môn Hồng Dược
            ["1,0,30004"] = "mp:1",       // Thiên Môn Lam Dược
        };

        /// <summary>Món của nhóm này (giữ tên, lời dẫn của server như các món JX2 khác)</summary>
        /// <summary>Ô atlas jx2goods đầu tiên của bốn mảnh giày, phi phong Kim Xà (gen_goods.py MC2_FIRST_CELL + 6, dải 565 tới 584 của lô món chưa có 3)</summary>
        public const int MC2_CELL = 571;
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Tên, lời dẫn của server và ô atlas món hàng (gen_goods.py)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [MANH_TU_CHAN] = new GoodsLook { Name = "Mảnh Tu Chân Yếu Quyết", Kind = "Thần bí", Desc = "Sử dụng có thể nhận được 50 điểm tu luyện.", Art = "jx2goods:130", Quality = 2 },
            [THANH_VAT] = new GoodsLook { Name = "Thánh Vật Sư Môn", Kind = "Thần bí", Desc = "Sử dụng có thể nhận được 2 điểm cống hiến sư môn.", Art = "jx2goods:131", Quality = 2 },
            [BACH_CAU_TIEN] = new GoodsLook { Name = "Bạch Câu Tiên Đơn", Kind = "Dược phẩm", Desc = "Tập hợp tinh hoa khi chế tạo Bạch Câu Hoàn. Ủy thác rời mạng 8 giờ, hiệu quả gấp 2 lần Bạch Câu Hoàn.", Art = "jx2goods:132", Quality = 3 },
            [MANH_THIEN_MON] = new GoodsLook { Name = "Mảnh Thiên Môn", Kind = "Thần bí", Desc = "Có thể ghép thành Thiên Môn Kim Lệnh.", Art = "jx2goods:133", Quality = 2 },
            [TUI_TIEN] = new GoodsLook { Name = "Túi tiền", Kind = "Thần bí", Desc = "Túi đựng tiền, mở ra nhận 9 vàng.", Art = "jx2goods:134", Quality = 2 },
            [NHAN_SAM_VN] = new GoodsLook { Name = "Nhân Sâm Vạn Năm", Kind = "Dược phẩm", Desc = "Giang hồ đồn rằng, ai sử dụng Nhân Sâm Vạn Năm sẽ được trường sinh bất lão.", Art = "jx2goods:135", Quality = 3 },
            [NHAN_SAM_VO] = new GoodsLook { Name = "Nhân Sâm (Vô)", Kind = "Dược phẩm", Desc = "Tiền không mua được tất cả? Vậy đây là cái gì hả?", Art = "jx2goods:135", Quality = 4 },
            [MANH_THIEN_CANG] = new GoodsLook { Name = "Mảnh Thiên Cang", Kind = "Thần bí", Desc = "Có thể ghép thành Thiên Cang Lệnh, đổi các loại kỳ binh diệu khí.", Art = "jx2goods:136", Quality = 3 },
            [TT_LINH_THACH] = new GoodsLook { Name = "Thiên Thạch linh thạch", Kind = "Thần bí", Desc = "Có thể tăng cấp vũ khí đến một giới hạn nhất định. Trực tiếp tăng đến cấp 7, đến Thợ rèn Lưu để thao tác.", Art = "jx2goods:137", Quality = 3 },
            [BAO_THIEN_THACH] = new GoodsLook { Name = "Bao Thiên Thạch", Kind = "Thần bí", Desc = "Thiên Thạch lớn, chứa 100 Thiên Thạch.", Art = "jx2goods:138", Quality = 3 },
            [HOA_THI_BICH] = new GoodsLook { Name = "Hòa Thị Bích", Kind = "Thần bí", Desc = "Hội tụ tinh hoa đất trời, giá trị vô song. Nhấp chuột phải để đổi 2000 vàng.", Art = "jx2goods:139", Quality = 4 },
            [TAY_TUY_LINH] = new GoodsLook { Name = "Tẩy Tủy linh đơn", Kind = "Dược phẩm", Desc = "Các tiên nhân đặc biệt bào chế cho người muốn chuyển hướng luyện công. Tùy ý phân phối lại điểm tiềm năng.", Art = "jx2goods:140", Quality = 4 },
            // Bát Bảo Tẩy Tủy Tiên Đơn 2,0,138 (quest.json, babaoxisuixiandan.lua): cả năm tiềm năng về gốc 1, thưởng bảng 2 của Sự kiện tháng (docs/thiet-ke/tiem-nang.md mục 5)
            [BAT_BAO_TAY_TUY] = new GoodsLook { Name = "Bát Bảo Tẩy Tủy Tiên Đơn", Kind = "Dược phẩm", Desc = "Thần dược của Thái Thượng lão quân chế luyện. Tẩy lại tất cả điểm tiềm năng.", Art = "jx2goods:310", Quality = 4 },
            [MANH_HC6] = new GoodsLook { Name = "Mảnh Huy Chương Kim Xà Cấp 6", Kind = "Thần bí", Desc = "Đủ 1000 mảnh trùng luyện được 1 Huy Chương Kim Xà Cấp 6.", Art = "jx2goods:141", Quality = 4 },
            [MANH_HC7] = new GoodsLook { Name = "Mảnh Huy Chương Cấp 7", Kind = "Thần bí", Desc = "Đủ 1000 mảnh trùng luyện được 1 Huy Chương Cấp 7.", Art = "jx2goods:142", Quality = 4 },
            // Món chưa có lô 3: mảnh giày, phi phong Kim Xà (other.txt dòng 2774, 2776, 2788, 2790), Rương Trấn Phái (dòng 3221; tranh secr_001 dùng chung ô 6)
            [MANH_GIAY6] = new GoodsLook { Name = "Mảnh Giày Kim Xà Cấp 6", Kind = "Thần bí", Desc = "Mảnh Giày Kim Xà Cấp 6, đủ 1000 mảnh trùng luyện được 1 Giày Kim Xà Cấp 6.", Art = "jx2goods:" + MC2_CELL, Quality = 4 },
            [MANH_PP6] = new GoodsLook { Name = "Mảnh Phi Phong Kim Xà Cấp 6", Kind = "Thần bí", Desc = "Mảnh Phi Phong Kim Xà Cấp 6, đủ 1000 mảnh trùng luyện được 1 Phi Phong Kim Xà Cấp 6.", Art = "jx2goods:" + (MC2_CELL + 1), Quality = 4 },
            [MANH_GIAY7] = new GoodsLook { Name = "Mảnh Giày Cấp 7", Kind = "Thần bí", Desc = "Mảnh Giày Cấp 7, đủ 1000 mảnh trùng luyện được 1 Giày Cấp 7.", Art = "jx2goods:" + (MC2_CELL + 2), Quality = 4 },
            [MANH_PP7] = new GoodsLook { Name = "Mảnh Phi Phong Cấp 7", Kind = "Thần bí", Desc = "Mảnh Phi Phong Cấp 7, đủ 1000 mảnh trùng luyện được 1 Phi Phong Cấp 7.", Art = "jx2goods:" + (MC2_CELL + 3), Quality = 4 },
            [RUONG_TRAN_PHAI] = new GoodsLook { Name = "Rương Trấn Phái", Kind = "Thần bí", Desc = "Rương chứa 1 loại mật tịch đặc biệt của các đại môn phái. Mở ra nhận được 1 mật tịch Trấn Phái ngẫu nhiên.", Art = "jx2goods:6", Quality = 4 },
            [KHOANG_TTT] = new GoodsLook { Name = "Tẩy Tâm Thạch Khoáng", Kind = "Nguyên liệu", Desc = "Tẩy Tâm Thạch Khoáng, có thể nhận được các loại cấp độ Tẩy Tâm Thạch, cần phải dùng Bí Ngân Toản (Ngự Các có bán) để mở.", Art = "jx2goods:157", Quality = 2 },
            [KHOANG_LLT] = new GoodsLook { Name = "Luyện Lô Thiết Khoáng", Kind = "Nguyên liệu", Desc = "Luyện Lô Thiết Khoáng, có thể nhận được các loại cấp độ Luyện Lô Thiết, cần phải dùng Bí Ngân Chùy (Ngự Các có bán) để mở.", Art = "jx2goods:158", Quality = 2 },
            [BI_NGAN_TOAN] = new GoodsLook { Name = "Bí Ngân Toản", Kind = "Nguyên liệu", Desc = "Công cụ dùng để mở Tẩy Tâm Thạch Khoáng, nhận được Tẩy Tâm Thạch.", Art = "jx2goods:159", Quality = 2 },
            [BI_NGAN_CHUY] = new GoodsLook { Name = "Bí Ngân Chùy", Kind = "Nguyên liệu", Desc = "Công cụ dùng để mở Luyện Lô Thiết Khoáng, nhận được Luyện Lô Thiết.", Art = "jx2goods:160", Quality = 2 },
            [MANH_TT] = new GoodsLook { Name = "Mảnh Thiên thạch", Kind = "Nguyên liệu", Desc = "Nguyên liệu để đúc thần khí.", Art = "jx2goods:162", Quality = 2 },
            [HOP_MANH_TT] = new GoodsLook { Name = "Hộp Mảnh Thiên Thạch (Nhỏ)", Kind = "Túi", Desc = "Một hộp Mảnh Thiên Thạch (Nhỏ), hình như bên trong có chứa một ít Mảnh Thiên Thạch. Nhận được 10 Mảnh Thiên Thạch.", Art = "jx2goods:163", Quality = 2 },
            [BAO_MANH_TT] = new GoodsLook { Name = "Bao mảnh Thiên Thạch", Kind = "Túi", Desc = "Mảnh Thiên Thạch lớn (chứa 100 mảnh Thiên Thạch).", Art = "jx2goods:164", Quality = 3 },
            [DAI_DINH_HON] = new GoodsLook { Name = "Đại Định Hồn", Kind = "Thần bí", Desc = "Tinh Hoa Thiên Thạch được Mạc Gia Đại Sư tinh luyện. Vũ khí cường hóa đến cấp 10 khi thất bại sẽ trở về cấp 10, được sử dụng tại thợ rèn Lưu.", Art = "jx2goods:165", Quality = 4 },
            [BANG_TINH] = new GoodsLook { Name = "Băng Tinh Thạch", Kind = "Nguyên liệu", Desc = "Có thể lấy Luyện Lô Thiết, Tẩy Tâm Thạch từ cấp thấp hợp thành cấp cao.", Art = "jx2goods:161", Quality = 3 },
        };
        /// <summary>Luyện Lô Thiết ở ô atlas 143 tới 149, Tẩy Tâm Thạch ở ô 151 tới 156 (ô 150 là Túi Quà Võ Lâm); phẩm theo cấp [Đ]</summary>
        static MonPhoBan()
        {
            for (int k = 1; k <= LLT_MAX; k++)
                LOOKS[Llt(k)] = new GoodsLook { Name = "Luyện Lô Thiết cấp " + k, Kind = "Nguyên liệu", Desc = $"Luyện Lô Thiết cấp {k}, có thể tinh luyện thuộc tính mở khóa trang bị {k} sao.", Art = "jx2goods:" + (142 + k), Quality = StoneQ(k) };
            for (int k = 1; k <= TTT_MAX; k++)
                LOOKS[Ttt(k)] = new GoodsLook { Name = "Tẩy Tâm Thạch cấp " + k, Kind = "Nguyên liệu", Desc = $"Tẩy Tâm Thạch cấp {k}, có thể trùng luyện thuộc tính dưỡng thành trang bị {k} sao.", Art = "jx2goods:" + (150 + k), Quality = StoneQ(k) };
            // Ma Đao Thạch: tên, lời dẫn của other.txt (cấp 2 server gõ nhầm "Ma Đạo", sửa theo VNG), loại "Thần bí" như server; phẩm theo cấp [Đ]
            string[] mdtDesc = { "0-5", "6-10", "11-15" };
            for (int k = 1; k <= MDT.Length; k++)
                LOOKS[MDT[k - 1]] = new GoodsLook { Name = "Ma Đao Thạch cấp " + k, Kind = "Thần bí", Desc = "Có thể điều chỉnh sức công kích của vũ khí cường hóa cấp " + mdtDesc[k - 1] + ".", Art = "jx2goods:" + (MDT_CELL + k - 1), Quality = k + 1 };
        }
        static int StoneQ(int k) => k <= 3 ? 2 : k <= 5 ? 3 : 4;
    }
}
