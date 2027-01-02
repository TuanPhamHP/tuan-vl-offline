// Cửa hàng linh thạch Ngự Các (linh thạch) và Ngự Các khóa (linh thạch khóa) theo Ngự Các của JX2 (22/12/2026, thay Linh Phường và Thiên
// Khố). Chỉ là dữ liệu: món nào bán ở đâu, giá bao nhiêu. Tên, lời dẫn, tranh của món ở ItemLooks.GOODS_LOOKS (ngựa lấy từ Data/Mounts);
// lệnh mua ở Sim/Game.Shop.cs.
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một món bày ở cửa hàng; Id là id tranh, cũng là khóa của ItemLooks.Goods</summary>
    public sealed class ShopGood
    {
        public string Id;
        /// <summary>Giá một món theo tiền của cửa hàng; null là chưa bán (giao diện hiện mờ với nhãn "Chưa bán"), hiện không món nào như vậy</summary>
        public double? Price;
        /// <summary>Giá đề xuất theo món cùng tầm, chờ chủ dự án duyệt (kinh-te.md mục 4); false là giá chủ dự án đã chốt theo ảnh mẫu</summary>
        public bool Proposed;
        /// <summary>Món của hệ thống Mật Tịch (mat-tich.md mục 3, 5): mua được trước, công dụng mở cùng hệ thống đó</summary>
        public bool MatTich;
        /// <summary>Danh vọng Chiết Xung Xã (Game.CxxFame) tối thiểu để mua (tiệm danh vọng Chiết Xung Xã của Văn Sức); 0 là không cần</summary>
        public double Fame;
        /// <summary>Món phải nộp thêm cho mỗi món mua (id món hàng hay điểm trong c.Mats, số lượng; tiệm Chiết Xung Xã đổi bằng Thái Nhất quyển và phụ liệu), món khóa nộp trước; null là không cần</summary>
        public (string Id, double N)[] Cost;
    }

    public sealed class ShopDef
    {
        public string Id, Name;
        /// <summary>Tiền của cửa hàng: "lsK" là linh thạch khóa, "lsT" là linh thạch thường</summary>
        public string Cur;
        /// <summary>Tên tiền để ghi nhật ký và id tranh icon tiền (bản 128 px là &lt;CurArt&gt;_s)</summary>
        public string CurName, CurArt;
        /// <summary>Mọi món mua ra bị khóa: cất ở khóa Mats có tiền tố Shops.LOCK</summary>
        public bool Locks;
        public ShopGood[] Goods;
        /// <summary>Quầy của NPC: vai NPC (NpcDef.Role) phải đứng gần mới mua được, bảng Ngự Các không hiện tab quầy này; null là quầy mở ở mọi nơi</summary>
        public string Npc;
        /// <summary>Các mục (tab) của quầy và mục của từng món; null là mục của Ngự Các (Shops.NGU_CAC_TABS, NguCacTab)</summary>
        public string[] Tabs;
        public System.Func<string, string> Tab;
    }

    public static class Shops
    {
        public const string NGU_CAC = "ngu_cac", NGU_CAC_KHOA = "ngu_cac_khoa";
        /// <summary>Tiền tố khóa Mats của món bị khóa (mua bằng linh thạch khóa), để hệ thống giao dịch sau này phân biệt được</summary>
        public const string LOCK = "k_";
        /// <summary>Số món nhiều nhất của một dòng trong một lần mua</summary>
        public const double BUY_MAX = 999;
        /// <summary>
        /// Giá linh thạch khóa ở Ngự Các khóa bằng bấy nhiêu lần giá linh thạch của cùng món: tỉ giá 1 linh thạch = 6 linh thạch khóa, áp cho mọi
        /// món kể cả đan ủy thác (chủ dự án chốt 31/12/2026; trước đó gấp 10 từ 18/12/2026, đan ủy thác gấp 50)
        /// </summary>
        public const double LSK_RATE = 6;

        /// <summary>LsK: giá linh thạch khóa do chủ dự án đặt riêng, không theo LSK_RATE; null thì theo LSK_RATE</summary>
        sealed class Cost { public double LsT; public double? LsK; public bool Proposed, MatTich; }
        static Cost P(double lsT, bool proposed = false, bool matTich = false) => new Cost { LsT = lsT, Proposed = proposed, MatTich = matTich };

        /// <summary>
        /// Giá một món tính bằng linh thạch thường (chủ dự án chốt 19/12/2026, kinh-te.md mục 4). Giá ở ảnh mẫu tính bằng xu, 1 xu = 2 linh thạch.
        /// Nhóm đầu lấy thẳng từ ảnh mẫu; nhóm sau không có trong ảnh, là giá đề xuất theo món cùng tầm, chờ duyệt (cờ Proposed).
        /// Đổi giá thì sửa ở đây và ở kinh-te.md; ShopTests kiểm đúng từng số.
        /// </summary>
        static readonly JsMap<Cost> PRICE = new JsMap<Cost>
        {
            // Tiểu Nhân Sâm 4, Đại Nhân Sâm 10 linh thạch (chủ dự án chốt 31/12/2026, thay giá xu Ngự Các JX2 30, 90 xu); Ngự Các khóa theo LSK_RATE
            // là 24, 60 linh thạch khóa
            ["tieu_nhan_sam"] = P(4, false, true), ["dai_nhan_sam"] = P(10, false, true),
            // Tiêu Kiếp Tán 15 linh thạch (chủ dự án chốt 02/01/2027, thay giá xu Ngự Các JX2 100 xu); Ngự Các khóa theo LSK_RATE là 90 linh thạch khóa
            [GiangHo.PK_PILL] = P(15),
            // Theo ảnh mẫu (xu × 2). Lõi Tái Thiết theo đan tẩy điểm 400 xu, Đá cường hóa bậc cao theo đá tinh luyện 30 xu
            ["tu_chan_yeu_quyet"] = P(12, false, true),
            ["vo_ngan_thuy"] = P(400, false, true), ["nu_oa_tinh_thach"] = P(1600, false, true),
            ["loi_tai_thiet"] = P(800), ["da_cuong_hoa_cao"] = P(60),
            // Thẻ Tiền Đồ (danh hiệu Phá Gia Chi Bảo): 1.000 linh thạch, chỉ Ngự Các thường (chủ dự án chốt 01/01/2027)
            [DanhHieu.THE] = P(DanhHieu.THE_LS),
            // Giá đề xuất, chờ duyệt
            ["bua_x2_kn"] = P(24, true), ["bua_may_man"] = P(36, true), ["bua_bao_ho"] = P(100, true), ["giay_giam_dinh"] = P(20, true),
            ["manh_mat_tich"] = P(50, true, true), ["mo_rong_tui"] = P(200, true), ["mo_rong_ruong"] = P(200, true),
            ["ngu_hanh_kim"] = P(140, true), ["ngu_hanh_moc"] = P(140, true), ["ngu_hanh_thuy"] = P(140, true),
            ["ngu_hanh_hoa"] = P(140, true), ["ngu_hanh_tho"] = P(140, true),
            ["manh_loi_luan_hoi"] = P(200, true), ["loi_luan_hoi"] = P(2000, true),
            // Đan ủy thác: Bạch Câu Hoàn 10 linh thạch, Đại Bạch Câu Hoàn lấy giá xu ở NGU_CAC_XU (16 xu, tức 32); Ngự Các khóa theo LSK_RATE như mọi
            // món (chủ dự án chốt 31/12/2026, bỏ giá khóa riêng 500, 1.250 của 19/12/2026)
            [Economy.PILL] = P(10), [Economy.PILL_DAI] = P(25),
            // Hạt giống (chủ dự án chốt 20/12/2026): 3, 4, 8 linh thạch một hạt, Ngự Các khóa theo LSK_RATE
            ["hat_bo_de_binh_dan"] = P(3), ["hat_ho_lo"] = P(4), ["hat_bo_de_vang"] = P(8),
            // Vật phẩm nhiệm vụ làm từ kỹ năng sống (chủ dự án 23/12/2026): chỉ bán ở Ngự Các khóa, 1 linh thạch khóa mỗi món
            ["banh_ngo"] = new Cost { LsK = 1 }, ["linh_phu_chi"] = new Cost { LsK = 1 }, ["chu_sa"] = new Cost { LsK = 1 }, ["thieu_tuu"] = new Cost { LsK = 1 }, ["mang_xao"] = new Cost { LsK = 1 },
            // Chuỗi Kiếm Môn quan (Data/QuestsJx2KiemMon.cs): Hoàng liên, Nhiễu minh đậu (canh tác), Bích Huyết Sa, Hắc Khuyển, Huyền Hạc Linh Huyết
            [QuestsJx2KiemMon.HOANG_LIEN] = new Cost { LsK = 1 }, [QuestsJx2KiemMon.NHIEU_MINH_DAU] = new Cost { LsK = 1 }, [QuestsJx2KiemMon.BICH_HUYET_SA] = new Cost { LsK = 1 },
            [QuestsJx2KiemMon.HAC_KHUYEN] = new Cost { LsK = 1 }, [QuestsJx2KiemMon.HUYEN_HAC] = new Cost { LsK = 1 },
            // Chuỗi Phong Đô Quỷ Thành (Data/QuestsJx2PhongDo.cs): server bán ở tiệm phái (Tổ Văn Đạt, Diệp Tử Hinh) và tiệm vũ khí
            [QuestsJx2PhongDo.PHA_MA_CHU] = new Cost { LsK = 1 }, [QuestsJx2PhongDo.XA_LOI] = new Cost { LsK = 1 }, [QuestsJx2PhongDo.THIEN_PHAT] = new Cost { LsK = 1 },
            [QuestsJx2PhongDo.CHIET_XUNG] = new Cost { LsK = 1 },
            // Chuỗi Tây Bắc (Data/QuestsJx2TayBac.cs, việc xb39): 100 Lãnh trùng tơ, 100 Da Sư tử
            [QuestsJx2TayBac.LANH_TRUNG_TO] = new Cost { LsK = 1 }, [QuestsJx2TayBac.DA_SU_TU] = new Cost { LsK = 1 },
            // Chuỗi Tiếu Ngạo việc 10 (Data/QuestsJx2TieuNgao.cs): Ngọc Linh Tán, Lộ Thủy server bán ở tiệm thuốc
            [QuestsJx2TieuNgao.NGOC_LINH] = new Cost { LsK = 1 }, [QuestsJx2TieuNgao.LO_THUY] = new Cost { LsK = 1 },
            // Chuỗi nhập môn Dương Môn (Data/QuestsJx2NhapMon.cs): Cuộn Băng làm bằng kỹ năng sống
            [QuestsJx2NhapMon.CUON_BANG] = new Cost { LsK = 1 },
            // Việc thế giới nhỏ (Data/QuestsJx2ViecNho.cs): server bán ở tiệm thuốc (Cát Cánh, Xạ hương) và tửu lâu (Túy Mộng Tửu)
            [QuestsJx2ViecNho.CAT_CANH] = new Cost { LsK = 1 }, [QuestsJx2ViecNho.XA_HUONG] = new Cost { LsK = 1 }, [QuestsJx2ViecNho.TUY_MONG] = new Cost { LsK = 1 },
            // Đấu hồn (chủ dự án chốt 27/12/2026): 15 linh thạch một viên, xếp dồn như món hàng khác; Ngự Các khóa theo LSK_RATE
            [SatKhi.DAU_HON] = P(SatKhi.DAU_HON_LST),
            // Sư môn mật thất lệnh (2,0,1048, vật phẩm thu phí item_billing của server, không có giá xu): giá đề xuất, chờ duyệt
            [MatThat.LENH] = P(10, true),
            // Túi Linh thạch tự chọn cấp 1 tới 7: 3, 8, 25, 70, 150, 400, 750 linh thạch (chủ dự án chốt 31/12/2026, BatQuai.TC_LST); Ngự Các khóa theo LSK_RATE
            [BatQuai.TC_BAG[0]] = P(BatQuai.TC_LST[0]), [BatQuai.TC_BAG[1]] = P(BatQuai.TC_LST[1]), [BatQuai.TC_BAG[2]] = P(BatQuai.TC_LST[2]), [BatQuai.TC_BAG[3]] = P(BatQuai.TC_LST[3]),
            [BatQuai.TC_BAG[4]] = P(BatQuai.TC_LST[4]), [BatQuai.TC_BAG[5]] = P(BatQuai.TC_LST[5]), [BatQuai.TC_BAG[6]] = P(BatQuai.TC_LST[6]),
            // Túi Linh thạch tự chọn cấp 8: 5.000 linh thạch (chủ dự án chốt 02/01/2027, BatQuai.TC8_LST); Ngự Các khóa theo LSK_RATE
            [BatQuai.TC8] = P(BatQuai.TC8_LST),
        };

        static ShopGood[] Stock(double rate, params string[] ids)
        {
            var r = new ShopGood[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                var c = PRICE[ids[i]]; bool lsK = rate != 1;
                r[i] = new ShopGood { Id = ids[i], Price = c == null ? (double?)null : lsK ? c.LsK ?? c.LsT * rate : c.LsT, Proposed = c != null && c.Proposed, MatTich = c != null && c.MatTich };
            }
            return r;
        }

        /// <summary>
        /// Túi Yếu Quyết bậc Thường của từng hệ phái (túi khóa nhánh Pouches.LockedId, mở ra yếu quyết của hệ phái ghi trên túi), mỗi hệ phái một
        /// ô ở mục Cửu Huyền, bày cuối hàng Ngự Các: YQ_BAG_LST linh thạch, Ngự Các khóa gấp LSK_RATE (chủ dự án chốt 31/12/2026: 5 linh thạch
        /// hoặc 30 linh thạch khóa một túi, chỉ bán bậc Thường). Mua bằng linh thạch khóa thì túi khóa, mở ra yếu quyết khóa (Game.OpenPouch)
        /// </summary>
        public const double YQ_BAG_LST = 5;
        public static readonly string[] NGU_CAC_YQ = YqBags();
        static string[] YqBags()
        {
            var r = new System.Collections.Generic.List<string>();
            foreach (var id in Pouches.IDS)
            {
                var d = Pouches.POUCH[id]; if (!d.Locked || d.Kind != Pouches.YQ || d.Quality != 0) continue;
                r.Add(id); PRICE[id] = P(YQ_BAG_LST, false, true);
            }
            return r.ToArray();
        }
        static string[] Cat(string[] a, string[] b) { var r = new string[a.Length + b.Length]; a.CopyTo(r, 0); b.CopyTo(r, a.Length); return r; }

        /// <summary>
        /// Ngự Các theo JX2 (chủ dự án chọn ở trang "Duyệt đồ JX2" 22/12/2026: thay hẳn bằng hàng Ngự Các của JX2, thêm Ngự Các khóa tiêu
        /// linh thạch khóa). Chỉ bày món game đã có công dụng, xếp theo mục của JX2 (catalog/rules/ngu_cac.tsv): Lạc Viên, Bảo Đường, Cửu
        /// Huyền, Thông Thiên, Bách Thú. Món có trong Ngự Các JX2 lấy giá xu × 2 linh thạch (NGU_CAC_XU); hạt giống, Bạch Câu Hoàn, Lõi
        /// Luân Hồi là món riêng của game mà hệ thống trồng cây, treo máy, trùng sinh cần, vẫn bày ở Ngự Các với giá cũ (chủ dự án chốt
        /// 22/12/2026). Ngự Các khóa
        /// bán cùng hàng, giá linh thạch khóa gấp LSK_RATE, món mua ra bị khóa. Ngựa (id ma&lt;particular&gt; của Data/Mounts) mua xong vào
        /// ô thú cưỡi, không vào c.Mats.
        /// </summary>
        public static readonly string[] NGU_CAC_GOODS = Cat(new[]
        {
            Economy.PILL, Economy.PILL_DAI,
            // Tiêu Kiếp Tán (JX2 2/0/141, Ngự Các mục Bảo Đường; giá 15 linh thạch ở PRICE): giảm 1 điểm PK
            GiangHo.PK_PILL,
            "hat_bo_de_binh_dan", "hat_ho_lo", "hat_bo_de_vang",
            "loi_luan_hoi",
            "mo_rong_ruong", BAG_EXT_ITEM,
            // Mật Tịch JX2 (đợt MT1): đồ tu luyện, tháo yếu quyết
            "tu_chan_yeu_quyet", "tieu_nhan_sam", "dai_nhan_sam", "nu_oa_tinh_thach", "vo_ngan_thuy",
            "ma15", "ma49", "ma50", "ma16", "ma19", "ma20", "ma34",
            // Kim, Thủy, Ngọc, Hỏa Kỳ Lân (ib.txt mục Bách Thú 400 xu, không hạn dùng; cưỡi được khi đã chuyển sinh, docs/thiet-ke/thu-cuoi.md mục 4)
            "ma30001", "ma30002", "ma30003", "ma30004",
            // Tàng Kiếm Sơn Trang: lượt thứ hai trở đi trong ngày nộp một thiếp (Data/TangKiem.cs)
            TangKiem.TICKET,
            // Mật thất sư môn: tiếp ải sau khi gục (2 tấm), thêm một lần nhận bảo rương trong tuần (50 tấm) (Data/MatThat.cs)
            MatThat.LENH,
            // Kim Xà: Túi Trang Bị Kim Xà Cuồng Vũ, VNG bán ở Ngự Các lúc ra mắt (docs/thiet-ke/kim-xa.md mục 4)
            KimXa.BAG,
            // Kim Xà vòng 3: Bí Ngân Toản, Bí Ngân Chùy, Luyện Lô Thiết cấp 3 (tin VNG 6376, Ngự Các 15/06/2013), Băng Tinh Thạch (bingjingshi.lua)
            MonPhoBan.BI_NGAN_TOAN, MonPhoBan.BI_NGAN_CHUY, "luyen_lo_thiet_3", MonPhoBan.BANG_TINH,
            // Kim Xà vòng 4: Bao mảnh Thiên Thạch, Đại Định Hồn (ib.txt dòng 51, 55)
            MonPhoBan.BAO_MANH_TT, MonPhoBan.DAI_DINH_HON,
            // Kinh mạch: Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn (ib.txt dòng 82, 83), Tụ Linh Hoàn (chủ dự án chốt), Dịch Cân Đan (ib.txt dòng 78)
            KinhMach.BOI_NGUYEN, KinhMach.TU_LINH, KinhMach.TU_LINH_HOAN, KinhMach.DICH_CAN,
            // Dung Luyện Thạch (ib.txt dòng 79, Kỳ Trân Các cạnh Dịch Cân Đan): vật liệu đổi Chiến Cuồng lên Hào Hiệp
            DungLuyen.DUNG_LUYEN_THACH,
            // Văn Sức: nguyên liệu cường hóa, VNG bán ở Ngự Các mục Kỳ Trân Các (docs/thiet-ke/van-suc.md mục 5)
            VanSuc.LUU_KIM, VanSuc.THIEN_VAN,
            // Thiên Kiêu Lệnh: lật lá trả phí sau mỗi ải (docs/thiet-ke/thuong-hai-chau.md mục 8)
            ThuongHai.TKL,
            // Thông Thiên Lệnh: gian lận mở ải, lật bài thu phí, quay lại trận ở Hồn Đoạn Thông Thiên Đỉnh (docs/thiet-ke/thong-thien-thai-hu.md)
            ThongThien.TTL,
            // Hoàng Kim Đại Hồng Bao (trống): Ngự Các JX2 trang Thái Hoa, nạp 999 vàng thành bản đầy (docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5)
            TrangBiBo.HB_TRONG,
            // Nguyên liệu nâng đồ chiến trường bán ở Ngự Các JX2 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5 phần 3)
            TrangBiBoCt.TUI_TTTT, TrangBiBoCt.CUU_THIEN, TrangBiBoCt.BKHB_TRONG, TrangBiBoCt.DINH_HON, TrangBiBoCt.NGAN_PHIEU,
            // Kích hoạt vũ khí cấp 76 (docs/thiet-ke/boss-su-mon.md mục 6): Bàn Long Bích như ib.txt, Tẩy Tủy Đơn theo chủ dự án chốt 25/12/2026
            WeaponKf.BAN_LONG, WeaponKf.TAY_TUY,
            // Ma Đao Thạch cấp 1, 2, 3: mài vũ khí, VNG bán ở Ngự Các từ 24/08/2012 (docs/thiet-ke/mon-pho-ban.md mục 2)
            MonPhoBan.MDT_1, MonPhoBan.MDT_2, MonPhoBan.MDT_3,
            // Quân Công Chương, Đại, Huy Hoàng: Ngự Các JX2 mục 6 Quân Cơ (ib.txt; docs/thiet-ke/jx2-cua-hang-thu-kho.md dòng 884 tới 886), hạn 30 ngày bỏ
            LatVat.QC_CHUONG, LatVat.QC_DAI, LatVat.QC_HH,
            // Ngoại trang (docs/thiet-ke/thoi-trang.md mục 5): ba gói VIP và Khiêm Vũ Ngoại Trang Bao ở Kỳ Trân Các, hai rương hôn lễ ở Tình Duyên
            ThoiTrang.VIP_AH, ThoiTrang.VIP_TKH, ThoiTrang.VIP_TND, ThoiTrang.KHIEM_VU, ThoiTrang.HL_Y, ThoiTrang.HL_TS, ThoiTrang.HL_CH,
            // Tinh Lực Hoàn, Tiểu Tinh Lực Hoàn: Ngự Các JX2 mục Bảo Đường (Data/TinhLuc.cs)
            TinhLuc.HOAN, TinhLuc.TIEU_HOAN,
            // Chân Võ Hồn Thạch: Ngự Các JX2 trang 1 (ib.txt), +500 lịch luyện (Data/ChanVo.cs)
            ChanVoData.HON_THACH,
            // Đấu hồn: trị sát khí thành 10 (Data/SatKhi.cs). Server không bày ở Ngự Các; chủ dự án chốt 27/12/2026 bán 15 linh thạch một viên
            SatKhi.DAU_HON,
            // Bát Quái (Data/BatQuai.cs, docs/thiet-ke/bat-quai.md): Linh Thạch bao cấp 7 (ib.txt dòng 50), tám Vòng Thái Hư, Thần Mộc, Tử Kim Bát Quái
            // để kích hoạt, phôi Thiên Địa Huyền Hoàng linh khí 120 và linh khí 119 (khôi, giáp, trang theo giới tính, 12 vũ khí; phôi 119 chủ dự án
            // chốt 27/12/2026 để có quẻ lẻ cho bộ Bát Quái); mua phôi xong vào hành trang
            BatQuai.BAO7, BatQuai.VONG[0], BatQuai.VONG[1], BatQuai.VONG[2], BatQuai.VONG[3], BatQuai.VONG[4], BatQuai.VONG[5], BatQuai.VONG[6], BatQuai.VONG[7],
            BatQuai.THAN_MOC, BatQuai.TU_KIM,
            // Bát Quái vòng 3: Xích Thiết Tinh làm vật thêm vào khi hợp bộ, tách bộ (server không bán, nguồn ở Thái Hư Huyễn Cảnh chưa có)
            BatQuai.XICH_THIET,
            // Bát Quái vòng 4: Thiên Cơ Toàn (ib.txt dòng 42), Thiên Cơ đồ, Túi Bảo Thạch, Vạn Bảo đồ (server không bán, không có nguồn trong game)
            BatQuai.THIEN_CO_TOAN, BatQuai.THIEN_CO_DO, BatQuai.TUI_BAO_THACH, BatQuai.VAN_BAO_DO,
            // Túi Linh thạch tự chọn cấp 1 tới 7 (chủ dự án chốt 31/12/2026), bày đầu mục Linh Khí trước các phôi
            BatQuai.TC_BAG[0], BatQuai.TC_BAG[1], BatQuai.TC_BAG[2], BatQuai.TC_BAG[3], BatQuai.TC_BAG[4], BatQuai.TC_BAG[5], BatQuai.TC_BAG[6], BatQuai.TC8,
            // Đồ [Vô] (chủ dự án chốt 02/01/2027) bày trước phôi 120, 119
            BatQuai.PHOI_VO[0], BatQuai.PHOI_VO[1], BatQuai.PHOI_VO[2], BatQuai.PHOI_VO[3], BatQuai.PHOI_VO[4], BatQuai.PHOI_VO[5], BatQuai.PHOI_VO[6], BatQuai.PHOI_VO[7],
            BatQuai.PHOI_VO[8], BatQuai.PHOI_VO[9], BatQuai.PHOI_VO[10], BatQuai.PHOI_VO[11], BatQuai.PHOI_VO[12], BatQuai.PHOI_VO[13], BatQuai.PHOI_VO[14],
            BatQuai.PHOI[0].Id, BatQuai.PHOI[1].Id, BatQuai.PHOI[2].Id, BatQuai.PHOI[3].Id, BatQuai.PHOI[4].Id, BatQuai.PHOI[5].Id, BatQuai.PHOI[6].Id, BatQuai.PHOI[7].Id,
            BatQuai.PHOI[8].Id, BatQuai.PHOI[9].Id, BatQuai.PHOI[10].Id, BatQuai.PHOI[11].Id, BatQuai.PHOI[12].Id, BatQuai.PHOI[13].Id, BatQuai.PHOI[14].Id,
            BatQuai.PHOI_LE[0], BatQuai.PHOI_LE[1], BatQuai.PHOI_LE[2], BatQuai.PHOI_LE[3], BatQuai.PHOI_LE[4], BatQuai.PHOI_LE[5], BatQuai.PHOI_LE[6], BatQuai.PHOI_LE[7],
            BatQuai.PHOI_LE[8], BatQuai.PHOI_LE[9], BatQuai.PHOI_LE[10], BatQuai.PHOI_LE[11], BatQuai.PHOI_LE[12], BatQuai.PHOI_LE[13], BatQuai.PHOI_LE[14],
            // Ngôi Sao May Mắn, Nữ Oa Bảo Hạp: Ngự Các JX2 mục Lạc Viên (ib.txt; docs/thiet-ke/ngoi-sao-bao-hap.md)
            NgoiSao.SAO, NgoiSao.NU_OA,
            // Cường Tam Thanh Hoàn, Cường Lục Thần Hoàn, Tam Thanh Tiên Đơn, Lục Thần Tiên Đơn: Ngự Các JX2 mục Bảo Đường (ib.txt trang 1; Data/UyThac.cs)
            UyThac.TT2, UyThac.LT2, UyThac.TT3, UyThac.LT3,
            // Xuyên Vân Tiễn Nhỏ, Lớn, túi chìa khóa vàng Lương Sơn 10, 50 chìa (Data/HoangKimGoi.cs; bản offline không bán, giá quy đổi [Đ])
            HoangKimGoi.XVT_NHO, HoangKimGoi.XVT_LON, HoangKimGoi.KEY_BAO_10, HoangKimGoi.KEY_BAO_50,
            // Túi thuốc 100 bình và Bao Cửu Chuyển: Ngự Các JX2 trang Thái Hoa (ib.txt dòng 150, 155–157; Data/PotBags.cs)
            PotBags.VAN_VAT, PotBags.HAC_NGOC, PotBags.SINH_SINH, PotBags.CUU_CHUYEN,
            // Thái Dịch Đồ (hộp), (rương): Ngự Các JX2 mục Thông Thiên (ib.txt; Data/ThaiDich.cs), mở ra 10, 100 Thái Dịch Hỗn Nguyên Công Đồ
            ThaiDich.HOP, ThaiDich.RUONG,
        }, NGU_CAC_YQ);
        /// <summary>
        /// Vật phẩm nhiệm vụ JX2 làm từ kỹ năng sống (Bánh Ngô, Linh Phù Chỉ, Chu Sa…): game chưa có kỹ năng sống nên bán ở Ngự Các khóa giá
        /// 1 linh thạch khóa (chủ dự án 23/12/2026), Ngự Các thường không bán. Nhiệm vụ mới đòi món kỹ năng sống thì thêm vào đây
        /// </summary>
        public static readonly string[] NGU_CAC_QUEST = { "banh_ngo", "linh_phu_chi", "chu_sa", "thieu_tuu", "mang_xao",
            // Chuỗi Kiếm Môn quan (Data/QuestsJx2KiemMon.cs)
            QuestsJx2KiemMon.HOANG_LIEN, QuestsJx2KiemMon.NHIEU_MINH_DAU, QuestsJx2KiemMon.HAC_KHUYEN, QuestsJx2KiemMon.HUYEN_HAC, QuestsJx2KiemMon.BICH_HUYET_SA,
            // Chuỗi Phong Đô Quỷ Thành (Data/QuestsJx2PhongDo.cs)
            QuestsJx2PhongDo.PHA_MA_CHU, QuestsJx2PhongDo.XA_LOI, QuestsJx2PhongDo.THIEN_PHAT, QuestsJx2PhongDo.CHIET_XUNG,
            // Chuỗi Tây Bắc (Data/QuestsJx2TayBac.cs)
            QuestsJx2TayBac.LANH_TRUNG_TO, QuestsJx2TayBac.DA_SU_TU,
            // Chuỗi Tiếu Ngạo (Data/QuestsJx2TieuNgao.cs)
            QuestsJx2TieuNgao.NGOC_LINH, QuestsJx2TieuNgao.LO_THUY,
            // Chuỗi nhập môn Dương Môn (Data/QuestsJx2NhapMon.cs)
            QuestsJx2NhapMon.CUON_BANG,
            // Việc thế giới nhỏ (Data/QuestsJx2ViecNho.cs)
            QuestsJx2ViecNho.CAT_CANH, QuestsJx2ViecNho.XA_HUONG, QuestsJx2ViecNho.TUY_MONG };
        /// <summary>
        /// Món chỉ bán ở Ngự Các thường (linh thạch), không bày ở Ngự Các khóa: Tiêu Dao Ngọc của Sự kiện tháng (ib.txt 1 xu, chủ dự án chốt 26/12/2026
        /// không bán bằng linh thạch khóa), Túi Ngọc Lười 1.000 viên (chủ dự án chốt 01/01/2027), Thẻ Tiền Đồ
        /// </summary>
        public static readonly string[] NGU_CAC_FREE_ONLY = { SuKienThang.TDN, SuKienThang.TUI_TDN, DanhHieu.THE };
        /// <summary>Giá xu ở Ngự Các JX2 của các món có trong bảng ib.txt (Đại Bạch Câu hoàn 2/1/1007, Lệnh bài mở rộng rương 2/1/50257, ngựa Bách Thú)</summary>
        static readonly JsMap<double> NGU_CAC_XU = new JsMap<double>
        {
            [Economy.PILL_DAI] = 16, ["mo_rong_ruong"] = 1000,
            // Tiểu, Đại Nhân Sâm (30, 90 xu ở ib.txt) không lấy giá xu: chủ dự án đặt giá riêng ở PRICE (31/12/2026)
            ["tu_chan_yeu_quyet"] = 15, ["nu_oa_tinh_thach"] = 1000, ["vo_ngan_thuy"] = 400,
            ["ma15"] = 200, ["ma49"] = 200, ["ma50"] = 200, ["ma34"] = 200, ["ma16"] = 150, ["ma19"] = 150, ["ma20"] = 150,
            ["ma30001"] = 400, ["ma30002"] = 400, ["ma30003"] = 400, ["ma30004"] = 400,
            // Sứ giả Tàng Kiếm bán 1 Anh Hùng Thiếp lấy 20 Vật phẩm Xu (TKH:3539-3547)
            [TangKiem.TICKET] = 20,
            // Hoàng Kim Đại Hồng Bao (trống) 20 xu (ib.txt dòng 147)
            [TrangBiBo.HB_TRONG] = 20,
            // Túi Thiên Thạch Tinh Thạch 1.800 xu (8 viên), Cửu Thiên Vô Cực Đơn 3.000, Bạch Kim Hồng Bao trống 80, Định Hồn Thiên Thạch Thần Thạch 2.000,
            // Hoàng Kim Đại Ngân Phiếu 1.000 (ib.txt)
            [TrangBiBoCt.TUI_TTTT] = 1800, [TrangBiBoCt.CUU_THIEN] = 3000, [TrangBiBoCt.BKHB_TRONG] = 80, [TrangBiBoCt.DINH_HON] = 2000, [TrangBiBoCt.NGAN_PHIEU] = 1000,
            // Bàn Long Bích 35 xu (ib.txt dòng 25); Tẩy Tủy Đơn server không bán, 140 xu bằng giá 4 Bàn Long Bích (chủ dự án chốt 25/12/2026 [Đ])
            [WeaponKf.BAN_LONG] = 35, [WeaponKf.TAY_TUY] = 140,
            // Ma Đao Thạch cấp 1, 2, 3: 20, 40, 100 xu (tin VNG "Ngự Các vật phẩm mới ngày 24/08/2012"), tức 40, 80, 200 linh thạch [Đ]
            [MonPhoBan.MDT_1] = 20, [MonPhoBan.MDT_2] = 40, [MonPhoBan.MDT_3] = 100,
            // Quân Công Chương 10, Đại 40, Huy Hoàng 200 xu (ib.txt), quy 1 xu = 2 linh thạch như mọi món Ngự Các [Đ chủ dự án chốt 27/12/2026]
            [LatVat.QC_CHUONG] = LatVat.XU_CHUONG, [LatVat.QC_DAI] = LatVat.XU_DAI, [LatVat.QC_HH] = LatVat.XU_HH,
            // Tinh Lực Hoàn 100 xu, Tiểu Tinh Lực Hoàn 20 xu (ib.txt dòng 48, 49)
            [TinhLuc.HOAN] = 100, [TinhLuc.TIEU_HOAN] = 20,
            // Túi Trang Bị Kim Xà: 150 xu (tin VNG 6376, 6/2013)
            [KimXa.BAG] = KimXa.BAG_XU,
            // Tiêu Dao Ngọc 1 xu một viên (ib.txt dòng 4, 5: túi 100 viên 100 xu, bao 1.000 viên 1.000 xu; game bán lẻ từng viên)
            [SuKienThang.TDN] = 1,
            // Túi Ngọc Lười là Bao Tiêu Dao Ngọc 1.000 viên, 1.000 xu (ib.txt dòng 3), tức 2.000 linh thạch (chủ dự án chốt 01/01/2027)
            [SuKienThang.TUI_TDN] = 1000,
            // Bí Ngân Toản 120 xu, Bí Ngân Chùy 180 xu, Luyện Lô Thiết cấp 3 1.800 xu (tin VNG 6376); Băng Tinh Thạch 90 xu (chú thích đầu bingjingshi.lua)
            [MonPhoBan.BI_NGAN_TOAN] = 120, [MonPhoBan.BI_NGAN_CHUY] = 180, ["luyen_lo_thiet_3"] = 1800, [MonPhoBan.BANG_TINH] = 90,
            // Bao mảnh Thiên Thạch (100 mảnh) 1.000 xu, Đại Định Hồn 5.000 xu (ib.txt dòng 51, 55)
            [MonPhoBan.BAO_MANH_TT] = 1000, [MonPhoBan.DAI_DINH_HON] = 5000,
            // Bồi Nguyên Đơn 10 xu, Tứ Linh Quy Nguyên Đơn 20 xu (ib.txt dòng 82, 83); Tụ Linh Hoàn 30 xu (chủ dự án chốt); Dịch Cân Đan 600 xu (ib.txt dòng 78)
            [KinhMach.BOI_NGUYEN] = KinhMach.XU_BOI, [KinhMach.TU_LINH] = KinhMach.XU_TU_LINH, [KinhMach.TU_LINH_HOAN] = KinhMach.XU_TU_LINH_HOAN, [KinhMach.DICH_CAN] = KinhMach.XU_DICH_CAN,
            // Dung Luyện Thạch 200 xu (ib.txt dòng 79)
            [DungLuyen.DUNG_LUYEN_THACH] = DungLuyen.XU_DUNG_LUYEN_THACH,
            // Lưu Kim 80 xu, Thiên Văn Thạch 50 xu (tin VNG hỗ trợ nguyên liệu cường hóa Văn Sức, 2018)
            [VanSuc.LUU_KIM] = VanSuc.LUU_KIM_XU, [VanSuc.THIEN_VAN] = VanSuc.THIEN_VAN_XU,
            // Thiên Kiêu Lệnh: Ngự Các VN bán Bao Nhỏ 10 lệnh 200 xu, Bao Lớn 50 lệnh 1000 xu (item_billing/packed_ib_item.lua), game bán lẻ từng lệnh
            [ThuongHai.TKL] = ThuongHai.TKL_XU,
            // Thông Thiên Lệnh: server không ghi giá, cùng giá Thiên Kiêu Lệnh [Đ]
            [ThongThien.TTL] = ThongThien.TTL_XU,
            // Ngoại trang: gói VIP 600 xu, Khiêm Vũ 200 xu (ib.txt mục Kỳ Trân Các), rương hôn lễ 100 xu (mục Tình Duyên)
            [ThoiTrang.VIP_AH] = ThoiTrang.VIP_XU, [ThoiTrang.VIP_TKH] = ThoiTrang.VIP_XU, [ThoiTrang.VIP_TND] = ThoiTrang.VIP_XU,
            [ThoiTrang.KHIEM_VU] = ThoiTrang.KHIEM_VU_XU, [ThoiTrang.HL_Y] = ThoiTrang.HL_XU, [ThoiTrang.HL_TS] = ThoiTrang.HL_XU, [ThoiTrang.HL_CH] = ThoiTrang.HL_XU,
            // Chân Võ Hồn Thạch 900 xu (ib.txt trang 1; cột TimeLimit 30 ngày bỏ vì món hàng của game chưa có hạn [Đ])
            [ChanVoData.HON_THACH] = ChanVoData.HON_XU,
            // Linh Thạch bao cấp 7 888 xu (ib.txt dòng 50). Server không bán Vòng Thái Hư, Thần Mộc, Tử Kim, phôi Thiên Địa Huyền Hoàng: 10, 20, 20, 150 xu [Đ]
            [BatQuai.BAO7] = BatQuai.BAO7_XU,
            [BatQuai.VONG[0]] = BatQuai.VONG_XU, [BatQuai.VONG[1]] = BatQuai.VONG_XU, [BatQuai.VONG[2]] = BatQuai.VONG_XU, [BatQuai.VONG[3]] = BatQuai.VONG_XU,
            [BatQuai.VONG[4]] = BatQuai.VONG_XU, [BatQuai.VONG[5]] = BatQuai.VONG_XU, [BatQuai.VONG[6]] = BatQuai.VONG_XU, [BatQuai.VONG[7]] = BatQuai.VONG_XU,
            [BatQuai.THAN_MOC] = BatQuai.MOC_KIM_XU, [BatQuai.TU_KIM] = BatQuai.MOC_KIM_XU,
            // Xích Thiết Tinh server không bán: 5 xu [Đ]
            [BatQuai.XICH_THIET] = BatQuai.XICH_THIET_XU,
            // Thiên Cơ Toàn 1200 xu (ib.txt dòng 42); Thiên Cơ đồ 600, Túi Bảo Thạch 30, Vạn Bảo đồ 100 xu [Đ]
            [BatQuai.THIEN_CO_TOAN] = BatQuai.THIEN_CO_TOAN_XU, [BatQuai.THIEN_CO_DO] = BatQuai.THIEN_CO_DO_XU, [BatQuai.TUI_BAO_THACH] = BatQuai.TUI_BAO_THACH_XU, [BatQuai.VAN_BAO_DO] = BatQuai.VAN_BAO_DO_XU,
            [BatQuai.PHOI[0].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[1].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[2].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[3].Id] = BatQuai.PHOI_XU,
            [BatQuai.PHOI[4].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[5].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[6].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[7].Id] = BatQuai.PHOI_XU,
            [BatQuai.PHOI[8].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[9].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[10].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[11].Id] = BatQuai.PHOI_XU,
            [BatQuai.PHOI[12].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[13].Id] = BatQuai.PHOI_XU, [BatQuai.PHOI[14].Id] = BatQuai.PHOI_XU,
            // Đồ [Vô] 2.500 xu, tức 5.000 linh thạch mỗi món (chủ dự án chốt 02/01/2027)
            [BatQuai.PHOI_VO[0]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[1]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[2]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[3]] = BatQuai.VO_XU,
            [BatQuai.PHOI_VO[4]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[5]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[6]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[7]] = BatQuai.VO_XU,
            [BatQuai.PHOI_VO[8]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[9]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[10]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[11]] = BatQuai.VO_XU,
            [BatQuai.PHOI_VO[12]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[13]] = BatQuai.VO_XU, [BatQuai.PHOI_VO[14]] = BatQuai.VO_XU,
            // Phôi linh khí 119 cùng giá phôi 120 (chủ dự án chốt 27/12/2026, server không bán phôi lẻ [Đ])
            [BatQuai.PHOI_LE[0]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[1]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[2]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[3]] = BatQuai.PHOI_XU,
            [BatQuai.PHOI_LE[4]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[5]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[6]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[7]] = BatQuai.PHOI_XU,
            [BatQuai.PHOI_LE[8]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[9]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[10]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[11]] = BatQuai.PHOI_XU,
            [BatQuai.PHOI_LE[12]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[13]] = BatQuai.PHOI_XU, [BatQuai.PHOI_LE[14]] = BatQuai.PHOI_XU,
            // Ngôi Sao May Mắn 50 xu, Nữ Oa Bảo Hạp 2 xu (ib.txt mục Lạc Viên trang 2 ô 1-3, trang 1 ô 3-1)
            [NgoiSao.SAO] = NgoiSao.SAO_XU, [NgoiSao.NU_OA] = NgoiSao.NU_OA_XU,
            // Cường Tam Thanh 16, Cường Lục Thần 12, Tam Thanh Tiên Đơn 32, Lục Thần Tiên Đơn 24 xu (ib.txt mục Bảo Đường; cột TimeLimit 30 ngày bỏ [Đ])
            [UyThac.TT2] = UyThac.XU_TT2, [UyThac.LT2] = UyThac.XU_LT2, [UyThac.TT3] = UyThac.XU_TT3, [UyThac.LT3] = UyThac.XU_LT3,
            // Xuyên Vân Tiễn Nhỏ 7, Lớn 70, túi chìa khóa vàng Lương Sơn 150, 750 xu (quy từ số server, Data/HoangKimGoi.cs [Đ])
            [HoangKimGoi.XVT_NHO] = HoangKimGoi.XU_XVT_NHO, [HoangKimGoi.XVT_LON] = HoangKimGoi.XU_XVT_LON, [HoangKimGoi.KEY_BAO_10] = HoangKimGoi.XU_KEY_BAO_10, [HoangKimGoi.KEY_BAO_50] = HoangKimGoi.XU_KEY_BAO_50,
            // Vạn Vật Quy Nguyên Đơn (tiểu) 20 xu, Hắc Ngọc Đoạn Tục Cao (tiểu) 25 xu, Sinh Sinh Hóa Tán (tiểu) 25 xu, Bao Cửu Chuyển (100) 360 xu (ib.txt)
            [PotBags.VAN_VAT] = PotBags.BAGS[PotBags.VAN_VAT].Xu, [PotBags.HAC_NGOC] = PotBags.BAGS[PotBags.HAC_NGOC].Xu,
            [PotBags.SINH_SINH] = PotBags.BAGS[PotBags.SINH_SINH].Xu, [PotBags.CUU_CHUYEN] = PotBags.BAGS[PotBags.CUU_CHUYEN].Xu,
            // Thái Dịch Đồ (hộp) 25 xu, (rương) 250 xu (ib.txt mục Thông Thiên trang 1 ô 2-4, 3-1; cột TimeLimit 7 ngày bỏ [Đ])
            [ThaiDich.HOP] = ThaiDich.HOP_XU, [ThaiDich.RUONG] = ThaiDich.RUONG_XU,
        };
        /// <summary>
        /// Các mục của Ngự Các theo thứ tự số mục của JX2 (catalog/rules/ngu_cac.tsv, cột ten_muc: 1 Lạc Viên … 8 Tình Duyên, 12 Thái Hoa), cộng
        /// mục "Nhiệm vụ" riêng của game cho vật phẩm nhiệm vụ làm từ kỹ năng sống (chủ dự án 23/12/2026: tách hàng thành các nhóm như source
        /// offline) và mục "Linh Khí" riêng cho phôi linh khí khảm Bát Quái (chủ dự án 31/12/2026: tách khỏi Kỳ Trân Các). Bảng Ngự Các chỉ hiện
        /// mục đang có hàng
        /// </summary>
        public static readonly string[] NGU_CAC_TABS = { "Lạc Viên", "Bảo Đường", "Cửu Huyền", "Kỳ Trân Các", LINH_KHI, "Thông Thiên", "Quân Cơ", "Bách Thú", "Tình Duyên", "Thái Hoa", "Nhiệm vụ" };
        /// <summary>Mục Ngự Các của phôi Thiên Địa Huyền Hoàng linh khí 120, 119 (BatQuai.PHOI, PHOI_LE) và Túi Linh thạch tự chọn (BatQuai.TC_BAG)</summary>
        public const string LINH_KHI = "Linh Khí";
        /// <summary>
        /// Mục của Ngự Các mà món nằm trong (tab ở bảng Ngự Các, dòng "Mục" trên thẻ món): theo mục JX2 bày món đó; Anh Hùng Thiếp JX2 không
        /// bán ở Ngự Các thì vào Thông Thiên cùng các loại thiệp, lệnh thư; phôi linh khí khảm Bát Quái vào mục Linh Khí, vật liệu Bát Quái vẫn ở
        /// Kỳ Trân Các; món lạ vào Lạc Viên
        /// </summary>
        public static string NguCacTab(string id) => BatQuai.IsPhoi(id) || BatQuai.TcLv(id) > 0 || id == BatQuai.TC8 ? LINH_KHI : PotBags.IsGoods(id) ? "Thái Hoa" : UyThac.IsGoods(id) ? "Bảo Đường" : System.Array.IndexOf(NGU_CAC_QUEST, id) >= 0 ? "Nhiệm vụ" : LatVat.QcOf(id) > 0 ? "Quân Cơ" : id == ThoiTrang.HL_Y || id == ThoiTrang.HL_TS || id == ThoiTrang.HL_CH ? "Tình Duyên" : ThoiTrang.Xu(id) > 0 ? "Kỳ Trân Các" : id == KimXa.BAG || id == VanSuc.LUU_KIM || id == VanSuc.THIEN_VAN || MonPhoBan.IsGoods(id) || BatQuai.IsGoods(id) ? "Kỳ Trân Các" : id.StartsWith("hat_") ? "Lạc Viên" : id == Economy.PILL || id == Economy.PILL_DAI || id == GiangHo.PK_PILL ? "Bảo Đường"
            : id.Contains("luan_hoi") || IsMatTich(id) ? "Cửu Huyền" : id == "mo_rong_ruong" || id == BAG_EXT_ITEM || id == TangKiem.TICKET || id == DanhHieu.THE || id == ThongThien.TTL || id == ThaiDich.HOP || id == ThaiDich.RUONG ? "Thông Thiên" : Mounts.Get(id) != null ? "Bách Thú" : "Lạc Viên";

        /// <summary>Giá một món ở Ngự Các tính bằng linh thạch thường (giá xu JX2 × 2, không có thì theo bảng PRICE); 0 nếu không bán</summary>
        public static double LsTOf(string id) => NGU_CAC_XU.TryGet(id, out var xu) ? xu * 2 : PRICE[id]?.LsT ?? 0;

        static ShopGood[] NguCac(bool lsK)
        {
            var r = new ShopGood[NGU_CAC_GOODS.Length + (lsK ? NGU_CAC_QUEST.Length : NGU_CAC_FREE_ONLY.Length)];
            for (int i = 0; i < NGU_CAC_GOODS.Length; i++)
            {
                string id = NGU_CAC_GOODS[i]; double lsT = LsTOf(id);
                // Giá khóa đặt riêng (Cost.LsK, hiện chỉ có vật phẩm nhiệm vụ) vẫn giữ, món khác gấp LSK_RATE
                r[i] = new ShopGood { Id = id, Price = lsK ? PRICE[id]?.LsK ?? lsT * LSK_RATE : lsT };
            }
            // Ngự Các khóa bày thêm vật phẩm nhiệm vụ, giá riêng 1 linh thạch khóa
            if (lsK) for (int i = 0; i < NGU_CAC_QUEST.Length; i++) r[NGU_CAC_GOODS.Length + i] = new ShopGood { Id = NGU_CAC_QUEST[i], Price = PRICE[NGU_CAC_QUEST[i]].LsK };
            // Ngự Các thường bày thêm món chỉ bán bằng linh thạch
            else for (int i = 0; i < NGU_CAC_FREE_ONLY.Length; i++) r[NGU_CAC_GOODS.Length + i] = new ShopGood { Id = NGU_CAC_FREE_ONLY[i], Price = LsTOf(NGU_CAC_FREE_ONLY[i]) };
            return r;
        }

        public static readonly ShopDef[] ALL =
        {
            new ShopDef { Id = NGU_CAC, Name = "Ngự Các", Cur = "lsT", CurName = "linh thạch", CurArt = "linh_thach", Locks = false, Goods = NguCac(false) },
            new ShopDef { Id = NGU_CAC_KHOA, Name = "Ngự Các (khóa)", Cur = "lsK", CurName = "linh thạch khóa", CurArt = "linh_thach_khoa", Locks = true, Goods = NguCac(true) },
            // Tiệm danh vọng Chiết Xung Xã ở Thiên Công Xảo Thủ Lưu Thi Anh (docs/thiet-ke/van-suc.md mục 5): khắc bản Văn Sức, mở hàng theo
            // danh vọng Chiết Xung Xã, giá Thái Nhất quyển và phụ liệu đúng equip_shop 3079 (ShopGood.Cost, không tốn linh thạch khóa), món mua ra bị khóa
            new ShopDef { Id = VanSuc.SHOP, Name = "Chiết Xung Xã", Cur = "lsK", CurName = "linh thạch khóa", CurArt = "linh_thach_khoa", Locks = true, Goods = VanSuc.ShopGoods(),
                Npc = VanSuc.ROLE, Tabs = VanSuc.SHOP_TABS, Tab = VanSuc.ShopTab },
            // Chiến mã Dương Môn (docs/thiet-ke/thu-cuoi.md mục 4): cửa hàng 51 của Dương Bài Phong ở Thiên Ba Dương Phủ (goods.txt 1085, 1370,
            // 1373); game chưa có map đó nên bày ở Sứ giả môn phái [Đ], trả bằng tiền, chỉ đệ tử Dương Gia mua được
            new ShopDef { Id = DUONG_MA, Name = "Chiến mã Dương Môn", Cur = "money", CurName = "đồng", CurArt = "tien", Locks = false, Goods = DuongMa(),
                Npc = SectTasks.ROLE, Tabs = new[] { "Chiến mã" }, Tab = _ => "Chiến mã" },
        };
        /// <summary>Quầy chiến mã Dương Môn (Dương Bài Phong, cửa hàng 51 của JX2)</summary>
        public const string DUONG_MA = "duong_ma";
        /// <summary>
        /// Giá JX2 của cửa hàng 51 theo đồng JX2 (10 lượng, 10 vàng, 500 vàng), × 10,24 sang Đồng như Jx2Shops (1 lượng JX2 = 1 Bạc):
        /// Chiến mã sơ cấp 10.240, Chiến mã cao cấp 1.024.000, Tướng quân chiến mã 51.200.000
        /// </summary>
        static ShopGood[] DuongMa()
        {
            // Mảng cục bộ: hàm chạy trong lúc dựng ALL, trước các trường tĩnh khai báo sau ALL
            var jx = new (string Id, double Jx)[] { ("ma10", 1000), ("ma22", 100000), ("ma23", 5000000) };
            var r = new ShopGood[jx.Length];
            for (int i = 0; i < r.Length; i++) r[i] = new ShopGood { Id = jx[i].Id, Price = System.Math.Round(jx[i].Jx * 10.24) };
            return r;
        }

        /// <summary>Các mục của quầy (tab ở bảng cửa hàng): mục riêng của quầy, không có thì mục của Ngự Các</summary>
        public static string[] TabsOf(ShopDef s) => s?.Tabs ?? NGU_CAC_TABS;
        /// <summary>Mục của món id ở quầy s (theo TabsOf); quầy không có mục riêng thì theo mục Ngự Các</summary>
        public static string TabOf(ShopDef s, string id) => s?.Tab != null ? s.Tab(id) : NguCacTab(id);

        public static ShopDef Of(string id)
        {
            foreach (var s in ALL) if (s.Id == id) return s;
            return null;
        }

        /// <summary>
        /// Mua lại ở Ngự Các (chủ dự án chốt 01/01/2027): Ngự Các mua lại món nó bán (quầy linh thạch NGU_CAC) còn trong hành trang, chỉ phần
        /// không khóa, giá bằng BUYBACK_MIN tới BUYBACK_MAX phần trăm giá linh thạch của món (30–60%, chủ dự án hạ còn 10–25% rồi nâng lên 15–45% ngày 02/01/2027),
        /// làm tròn xuống, trả bằng linh thạch. Phần trăm là số
        /// nguyên, đổi mỗi BUYBACK_SEC giây theo đồng hồ giờ thật (c.Epoch) và gieo theo số khung giờ, nên trong một khung ai mở cũng thấy cùng
        /// một giá, không đụng chuỗi ngẫu nhiên của trận đấu. Ngựa (vào ô thú cưỡi) và phôi Thiên Địa Huyền Hoàng (thành món đồ) không nằm trong
        /// hành trang dạng món hàng nên không mua lại. Mục "Mua lại" ở cuối hàng mục của quầy Ngự Các (ShopPanel)
        /// </summary>
        public const double BUYBACK_MIN = 15, BUYBACK_MAX = 45, BUYBACK_SEC = 300;
        public const string BUYBACK_TAB = "Mua lại";
        /// <summary>Phần trăm mua lại của khung BUYBACK_SEC giây chứa epochMs (số nguyên BUYBACK_MIN..BUYBACK_MAX, băm số khung giờ)</summary>
        public static double BuybackPct(double epochMs)
        {
            long slot = (long)System.Math.Floor(epochMs / (BUYBACK_SEC * 1000));
            ulong h = unchecked((ulong)slot * 0x9E3779B97F4A7C15UL); h ^= h >> 31; h = unchecked(h * 0xBF58476D1CE4E5B9UL); h ^= h >> 29;
            return BUYBACK_MIN + h % (ulong)(BUYBACK_MAX - BUYBACK_MIN + 1);
        }
        /// <summary>Giá mua lại một món id ở pct phần trăm (linh thạch, làm tròn xuống); món Ngự Các không mua lại thì 0</summary>
        public static double BuybackUnit(string id, double pct)
        {
            if (id == null || Mounts.Get(id) != null || BatQuai.IsPhoi(id)) return 0;
            var d = Good(Of(NGU_CAC), id); return d?.Price == null ? 0 : System.Math.Floor(d.Price.Value * pct / 100);
        }

        public static ShopGood Good(ShopDef s, string id)
        {
            if (s == null || id == null) return null;
            foreach (var g in s.Goods) if (g.Id == id) return g;
            return null;
        }

        /// <summary>Món đã là vật phẩm xếp chồng có sẵn trong Economy.MATS thì dùng lại khóa cũ (trùng sinh đọc c.Mats["loiLuanHoi"])</summary>
        static readonly JsMap<string> MAT_ALIAS = new JsMap<string> { ["loi_luan_hoi"] = "loiLuanHoi", ["loi_tai_thiet"] = "loiTaiThiet" };

        /// <summary>
        /// Mọi món đang bày ở ít nhất một quầy, theo thứ tự bày ở Ngự Các.
        /// </summary>
        public static readonly string[] GOODS = AllGoods();
        /// <summary>
        /// Món có thể đang nằm trong c.Mats: món đang bán (trừ ngựa, vào ô thú cưỡi) rồi tới món của hai quầy cũ Linh Phường, Thiên Khố
        /// mà Ngự Các không bày nữa (bùa, món Mật Tịch...), để người đã mua vẫn thấy trong Túi đồ. Túi đồ và đồ rơi duyệt danh sách này.
        /// </summary>
        public static readonly string[] HELD = AllHeld();
        /// <summary>Khóa c.Mats dựng sẵn của từng món trong HELD (phần tự do, phần khóa), để giao diện đọc mỗi khung không cấp phát</summary>
        static readonly JsMap<string> FREE_KEY = Keys(false), LOCK_KEY = Keys(true);

        static string[] AllGoods()
        {
            var r = new System.Collections.Generic.List<string>();
            foreach (var s in ALL) foreach (var g in s.Goods) if (!r.Contains(g.Id)) r.Add(g.Id);
            return r.ToArray();
        }

        static string[] AllHeld()
        {
            var r = new System.Collections.Generic.List<string>();
            // Ngựa vào ô thú cưỡi, phôi Thiên Địa Huyền Hoàng vào hành trang thành món đồ: không nằm trong c.Mats
            foreach (var id in GOODS) if (Mounts.Get(id) == null && !BatQuai.IsPhoi(id)) r.Add(id);
            foreach (var kv in ItemLooks.GOODS_LOOKS) if (!kv.Key.StartsWith("linh_thach") && !r.Contains(kv.Key)) r.Add(kv.Key);
            // Tủ áo, Vé Tiếu Y không bán ở Ngự Các (Data/ThoiTrang.GOODS)
            foreach (var id in ThoiTrang.GOODS) if (!r.Contains(id)) r.Add(id);
            return r.ToArray();
        }

        static JsMap<string> Keys(bool locked)
        {
            var m = new JsMap<string>();
            foreach (var id in HELD) m[id] = (locked ? LOCK : "") + (MAT_ALIAS[id] ?? id);
            return m;
        }

        /// <summary>Món nằm trong HELD (bán ở tiệm hay có tranh món hàng): hành trang, rương Thủ khố đọc nó theo MatKey, cả phần khóa</summary>
        public static bool IsHeld(string id) => id != null && FREE_KEY[id] != null;
        /// <summary>Khóa của món trong c.Mats: món thường dùng id (hoặc khóa cũ ở MAT_ALIAS), món bị khóa thêm tiền tố LOCK</summary>
        public static string MatKey(string id, bool locked) => (locked ? LOCK_KEY : FREE_KEY)[id] ?? (locked ? LOCK : "") + (MAT_ALIAS[id] ?? id);

        /// <summary>
        /// Ngược của MatKey: id món và phần khóa của một khóa c.Mats. Rương Thủ khố cất vật phẩm xếp chồng theo đúng khóa c.Mats, nên cần
        /// đọc lại id món để vẽ ô. Món trong HELD tra bảng dựng một lần (gồm khóa cũ ở MAT_ALIAS); món khác theo quy ước tiền tố LOCK.
        /// </summary>
        public static string GoodsOfKey(string key, out bool locked)
        {
            locked = false; if (key == null) return null;
            if (keyGoods == null)
            {
                var d = new System.Collections.Generic.Dictionary<string, (string id, bool lk)>(System.StringComparer.Ordinal);
                foreach (var id in HELD) { d[MatKey(id, false)] = (id, false); d[MatKey(id, true)] = (id, true); }
                keyGoods = d;
            }
            if (keyGoods.TryGetValue(key, out var e)) { locked = e.lk; return e.id; }
            if (key.StartsWith(LOCK, System.StringComparison.Ordinal)) { locked = true; return key.Substring(LOCK.Length); }
            return key;
        }
        static System.Collections.Generic.Dictionary<string, (string id, bool lk)> keyGoods;

        /// <summary>Món dùng được bằng nút "Dùng" trong Túi đồ (Game.UseGoods): hiện chỉ hai món đan ủy thác</summary>
        public static bool Usable(string id) => ThoiTrang.IsGoods(id) || DanhVong.IsGoods(id) || id == "banh_ngo" || id == Economy.PILL || id == KimXa.BAG || id == Economy.PILL_DAI || id == BAG_EXT_ITEM || id == DuaThu.CHEST || id == GiangHo.PK_PILL || id == NangDong.RUONG_TG || id == NangDong.RUONG_NC || Jx2Books.Usable(id) || TheLuc.Usable(id) || BaPhe.Usable(id)
            // Bát Quái: Linh Thạch bao cấp 7 cộng lượt vào Tụ Linh Đỉnh; Tụ Linh Đỉnh mở phần lượt ở thẻ món (Data/BatQuai.cs)
            || id == BatQuai.BAO7 || id == BatQuai.DINH || id == BatQuai.BAO_DIEN || id == BatQuai.TUI_BAO_THACH || id == BatQuai.VAN_BAO_DO
            // Sát thủ: Tàng Bảo Đồ, Pháo hoa đưa tin, Mảnh mật tịch thất lạc (Data/SatThu.cs)
            || SatThu.Usable(id)
            // Thiết chùy của Mạc Tam (trang sức Thái Hư, Data/ThaiHu.cs)
            || id == ThaiHu.CHUY
            // Thần Nông Đơn: cộng nguyên khí Tiểu Thế Giới (Data/SuGia.THAN_NONG_NK)
            || id == SuGia.THAN_NONG
            // Thẻ Tiền Đồ: nhận, nâng cấp danh hiệu Phá Gia Chi Bảo (Data/DanhHieu.cs)
            || id == DanhHieu.THE
            // Khắc bản Văn Sức mở ra món; Lưu Kim, Thiên Văn Thạch dùng ở Lưu Thi Anh nên không có nút Dùng
            || VanSuc.PlateOf(id) != null
            // Bảo rương Kiếm Đãng của hình thức Sao chép mở ra một lá (Game.YenVan.Copy.cs)
            || id == YenVan.CHEST_IB || id == YenVan.CHEST
            // Hoàng Kim Đại Hồng Bao: bản trống nạp vàng, bản đầy lấy lại vàng
            || id == TrangBiBo.HB_TRONG || id == TrangBiBo.HB_DAY
            // Cổ Linh Thạch: dùng là mở cửa hàng đổi sư môn bộ 4, 5
            || id == TrangBiBo.CO_LINH
            // Thiên Môn Kim Lệnh mở tiệm Diệu Dương, Ma Tinh mở tiệm Thiên Cung, Huân chương anh hùng mở tiệm 3029 (Data/TrangBiBoDd.cs)
            || id == TrangBiBo.KIM || id == TrangBiBo.MA_TINH || id == VanSuc.HUAN_CHUONG
            // Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, chìa khóa Võ Lâm Bảo Hạp (Game.NgoiSao.cs)
            || NgoiSao.Usable(id)
            // Nguyên liệu chiến trường dùng được: túi Thiên Thạch Tinh Thạch, Bạch Kim Hồng Bao, Hoàng Kim Đại Ngân Phiếu
            || id == TrangBiBoCt.TUI_TTTT || id == TrangBiBoCt.BKHB_TRONG || id == TrangBiBoCt.BKHB || id == TrangBiBoCt.NGAN_PHIEU || id == TrangBiBoCt.CUU_THIEN
            // Hoang Hỏa Lưu Kim: ở Vạn Linh Đài gọi boss Hoang Hỏa Lưu Kim (Chân thân) (Game.HpSummon)
            || id == ThaiNhatThap.HHLJ
            // Món bảng thưởng phó bản dùng được (Data/MonPhoBan.cs; hạt giống bị tắt như server)
            || MonPhoBan.LOOKS.ContainsKey(id)
            // Lặt vặt nhóm B (Data/LatVat.cs): thuốc, bánh ít, ba loại Quân Công đổi Vinh Dự, Mảnh Thú Cưỡi
            || LatVat.Usable(id)
            // Món lẻ của bảng thưởng (Data/MonThuong.cs): Tiểu Bạch Câu, Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch
            || MonThuong.Usable(id)
            // Lương Sơn tín vật, Xuyên Vân Tiễn gọi hào kiệt; túi Xuyên Vân Tiễn, túi chìa khóa vàng Lương Sơn (Data/HoangKimGoi.cs)
            || HoangKimGoi.IsGoods(id)
            // Túi tùy thân của bảy boss sư môn mở ra một dòng thưởng
            || BossSuMon.OfBag(id) != null
            // Bàn Long Bích đổi 35 vàng (giới hạn lần mỗi ngày theo cấp); hộp vũ khí chưa giám định, Tẩy Tủy Đơn chọn ở Túi đồ (BagPanel)
            || id == WeaponKf.BAN_LONG
            // Thuốc tinh lực (Data/TinhLuc.cs)
            || id == TinhLuc.HOAN || id == TinhLuc.TIEU_HOAN
            // Túi Quà Võ Lâm mở ra điểm Phong Hoa hay một món (Data/TuiQua.cs)
            || id == TuiQua.ID
            // Lương Sơn Mật Bảo Rương mở bằng chìa khóa, Mộc Rương ghép Tàng Rương, rương Thần Tài mở ra một dòng (Data/HoangKim.cs)
            || HoangKim.IsGoods(id)
            // Sự kiện tháng: mở hộp, dùng bánh; nguyên liệu, Tiêu Dao Ngọc đổi ở Liên Chi (Data/SuKienThang.cs)
            || SuKienThang.IsGoods(id)
            // Đá quý: mở túi; đá khảm ở Hoàn Nhan Hy Y (Data/Gem.cs)
            || Gem.IsGoods(id)
            // Kinh mạch: đan dược cho chân khí (Data/KinhMach.cs)
            || KinhMach.QiOf(id) > 0 || KinhMach.TuLinhKey(id) != null
            // Túi mật tịch sư môn cao cấp (Data/MatTichNguon.cs)
            || id == MatTichNguon.TUI
            // Chân Võ Mật Tịch: Quán Thông Quyển thăng hoa cuốn đang mang, Chân Võ Thủ Ký chép sang Kỷ Yếu, Chân Võ Hồn Thạch cộng lịch luyện (Data/ChanVo.cs)
            || id == ChanVoData.QUAN_THONG || id == ChanVoData.HON_THACH || id == ChanVoData.THU_KY
            // Đấu hồn, Nghịch Lân nạp sát khí (Data/SatKhi.cs)
            || SatKhi.IsGoods(id)
            // Bồng Lai Lộ Thủy, Tiên Thủy rơi từ Lan Hoa, Anh Tử: Tiên Thảo Lộ nhân kinh nghiệm đánh quái (Data/LanHoa.cs)
            || LanHoa.IsXcl(id)
            // Tam Thanh Hoàn, Lục Thần Hoàn: nạp phút ủy thác đổi điểm sư môn, danh vọng (Data/UyThac.cs)
            || UyThac.IsGoods(id)
            // Túi thuốc 100 bình, Bao Cửu Chuyển: mở ra bình thuốc (Data/PotBags.cs)
            || PotBags.IsGoods(id)
            // Thái Dịch Hỗn Nguyên Công Đồ đổi phổ, hộp, rương Thái Dịch Đồ mở ra tấm đồ (Data/ThaiDich.cs)
            || ThaiDich.Usable(id);
        /// <summary>
        /// Món mở trang hành trang mở rộng thứ hai (vật phẩm 2/1/31527 "Mở rộng hành trang" của JX2: "Dùng xong sẽ mở trang hành trang mở rộng
        /// thứ hai"); tên, lời dẫn, tranh của agent thiết kế (Túi Không Đáy Lắm). Bán ở Ngự Các mục Thông Thiên cạnh món mở rộng rương
        /// </summary>
        public const string BAG_EXT_ITEM = "mo_rong_tui";

        /// <summary>Món của hệ thống Mật Tịch (theo bảng giá)</summary>
        public static bool IsMatTich(string id) { var c = id == null ? null : PRICE[id]; return c != null && c.MatTich; }

        /// <summary>
        /// Dòng công dụng hiện trên thẻ món (cửa hàng và Túi đồ), số lấy từ hằng. inShop: thẻ ở cửa hàng, món chưa có công dụng thì
        /// nói thêm là mua trước được.
        /// </summary>
        public static string UseLine(string id, bool inShop)
        {
            // Huân chương anh hùng: dùng mở tiệm 3029 và mọi chỗ đổi khác (đứng trước dòng phụ liệu Chiết Xung Xã của VanSuc.UseLine)
            if (id == VanSuc.HUAN_CHUONG) return TrangBiBoDd.HcUseLine();
            string pouch = Pouches.UseLine(id) ?? Plants.UseLine(id) ?? TheLuc.UseLine(id) ?? VanSuc.UseLine(id) ?? YenVan.ChestLine(id) ?? ThoiTrang.UseLine(id) ?? DanhVong.UseLine(id) ?? KimXa.UseLine(id) ?? SuKienThang.UseLine(id) ?? Gem.UseLine(id) ?? KinhMach.UseLine(id) ?? MonThuong.UseLine(id) ?? MatTichNguon.UseLine(id) ?? DungLuyen.UseLine(id) ?? ChanVoData.UseLine(id) ?? LanHoa.UseLine(id) ?? HoangKim.UseLine(id) ?? SatKhi.UseLine(id) ?? LatVat.UseLine(id) ?? ChuyenPhai.UseLine(id) ?? PhongHoa.UseLine(id) ?? BaPhe.UseLine(id) ?? BatQuai.UseLine(id) ?? BaPheHd.UseLine(id) ?? NgoiSao.UseLine(id) ?? ThaiHu.UseLine(id) ?? UyThac.UseLine(id) ?? ChiaVang.UseLine(id) ?? HoangKimGoi.UseLine(id) ?? MonDe.UseLine(id) ?? PotBags.UseLine(id) ?? ThaiDich.UseLine(id); if (pouch != null) return pouch;
            string hours = Js.Num(Economy.OFFLINE_PILL_SECONDS / 3600);
            if (id == Economy.PILL) return "Dùng: cộng " + hours + " giờ treo máy lúc rời game.";
            if (id == Economy.PILL_DAI) return "Dùng: cộng " + hours + " giờ treo máy lúc rời game, kinh nghiệm trong thời gian đó nhân " + Js.Num(Economy.OFFLINE_DAI_XP).Replace('.', ',') + ".";
            if (id == "loi_luan_hoi") return "Dùng khi trùng sinh.";
            if (id == "banh_ngo") return "Vật phẩm nhiệm vụ, cũng ăn được: hồi " + Js.Grp(Jx2Combat.FOOD_STAMINA * Jx2Combat.FOOD_T) + " thể lực trong " + Js.Grp(Jx2Combat.FOOD_T) + " giây.";
            if (System.Array.IndexOf(NGU_CAC_QUEST, id) >= 0) return "Vật phẩm nhiệm vụ: mang tới người cần khi làm nhiệm vụ.";
            if (id == DuaThu.CHEST) return "Dùng: mở ra ngẫu nhiên 10 linh thạch, Bạch Câu Hoàn, hạt Bồ Đề Bình Dân hoặc 10% kinh nghiệm một cấp; hiếm khi 100 linh thạch.";
            if (id == TuBaoTrai.HUYEN_THACH) return "Quay " + TuBaoTrai.NAME + " ở Chủ thương hội các thành: mỗi lượt tốn " + Js.Grp(TuBaoTrai.COST_FREE) + " viên, món ra là đồ khóa; danh vọng " + TuBaoTrai.NAME + " đã mở thì mỗi lượt thêm " + Js.Grp(TuBaoTrai.FAME_FREE) + " danh vọng.";
            if (id == GiangHo.PK_PILL) return "Dùng: giảm 1 điểm PK.";
            if (id == DanhHieu.THE) return "Dùng để nhận và nâng cấp danh hiệu Phá Gia Chi Bảo.";
            if (id == SuGia.THAN_NONG) return "Dùng: nhận " + Js.Grp(SuGia.THAN_NONG_NK) + " nguyên khí Tiểu Thế Giới mỗi viên.";
            if (id == TuiQua.ID) return "Dùng: nhận " + Js.Grp(TuiQua.XP_PER_LVL) + " × cấp kinh nghiệm, thường kèm 1 tới 10 điểm Phong Hoa hoặc một món quý. Mỗi ngày nhận tối đa " + Js.Grp(TuiQua.DAILY_MAX) + " túi từ hoạt động (cuối tuần " + Js.Grp(TuiQua.DAILY_MAX * TuiQua.WEEKEND_RATE) + "); túi hết hạn khi sang tháng.";
            if (id == KimXa.BAG) return "Dùng: mở ra một món Kim Xà 1 tới 3 sao ngẫu nhiên (áo choàng, huy chương hoặc giày; 3 sao ngũ hành hiếm). Túi mua bằng linh thạch khóa thì món cũng khóa.";
            if (id == NangDong.RUONG_TG) return "Dùng: mở ra một túi yếu quyết hoặc túi mật tịch của một nhánh ngẫu nhiên (Thường 73%, Tốt 15%, Hiếm 10%, Cực phẩm 2%).";
            if (id == NangDong.RUONG_NC) return "Dùng: mở ra 1 Bạch Câu Hoàn, 4 hạt Bồ Đề Bình Dân, 3 hạt Hồ Lô Hên Xui hoặc 1 hạt Bồ Đề Rụng Vàng.";
            if (id == "mo_rong_ruong") return "Mở thêm trang rương ở Thủ khố.";
            if (id == BAG_EXT_ITEM) return "Dùng: mở trang hành trang mở rộng thứ hai, thêm " + Js.Grp(30) + " ô.";
            if (id == TangKiem.TICKET) return "Vào Tàng Kiếm Sơn Trang từ lượt thứ hai trong ngày: mỗi lượt nộp một thiếp.";
            if (id == ThuongHai.TKL) return "Lật thêm lá sau mỗi ải Kiếm Đãng Yến Vân: " + Js.Grp(ThuongHai.TKL_COST) + " lệnh một lá, tối đa " + ThuongHai.PAID_MAX + " lá mỗi ải.";
            if (id == MatThat.LENH) return "Dùng ở mật thất sư môn: 2 tấm để tiếp ải sau khi gục, 50 tấm thêm một lần nhận bảo rương trong tuần.";
            if (id != null && id.StartsWith("lenh_bai_", System.StringComparison.Ordinal)) return "Đổi yếu quyết ở Hành Cước Thương Nhân (Biện Kinh, Tương Dương, Thành Đô" + (HanhCuoc.HOUR > 0 ? ", từ " + Js.Grp(HanhCuoc.HOUR) + " giờ" : ", cả ngày") + "): " + Js.Grp(HanhCuoc.CARDS) + " tấm và " + Economy.Money(HanhCuoc.COST) + " một cuốn.";
            if (id == Jx2Books.K_TU_CHAN) return "Dùng: tu vi +" + Js.Grp(Jx2Books.TU_CHAN) + " để tọa thiền luyện mật tịch.";
            if (id == Jx2Books.K_SAM_TIEU) return "Dùng: " + Js.Grp(Jx2Books.SAM_SEC / 3600) + " giờ tọa thiền luyện mật tịch nhanh gấp 2.";
            if (id == Jx2Books.K_SAM_DAI) return "Dùng: " + Js.Grp(Jx2Books.SAM_SEC / 3600) + " giờ tọa thiền luyện mật tịch nhanh gấp 4.";
            if (id == Jx2Books.K_NU_OA) return "Tháo một yếu quyết khỏi phụ lục mật tịch, yếu quyết về hành trang.";
            if (id == Jx2Books.K_VO_NGAN) return "Xóa một yếu quyết khỏi phụ lục mật tịch.";
            if (id == TrangBiBo.HB_TRONG) return "Dùng: nạp " + Js.Grp(TrangBiBo.HB_VANG) + " vàng (" + Economy.Money(TrangBiBo.Money(TrangBiBo.HB_VANG)) + ") thành Hoàng Kim Đại Hồng Bao.";
            if (id == TrangBiBo.HB_DAY) return "Nâng sư môn bộ 3 lên bộ 4 ở Học trò Thợ rèn Lưu (Tương Dương). Dùng: lấy lại " + Js.Grp(TrangBiBo.HB_VANG) + " vàng.";
            if (id == TrangBiBoCt.TUI_TTTT) return "Dùng: mở ra " + Js.Grp(TrangBiBoCt.TUI_TTTT_N) + " Thiên Thạch Tinh Thạch.";
            if (id == TrangBiBoCt.BKHB_TRONG) return "Dùng: nạp " + Js.Grp(TrangBiBoCt.BKHB_VANG) + " vàng thành Bạch Kim Hồng Bao.";
            if (id == TrangBiBoCt.BKHB) return "Nâng đồ Nguyên Soái chiến trường ở Học trò Thợ rèn Lưu. Dùng: lấy lại " + Js.Grp(TrangBiBoCt.BKHB_VANG) + " vàng.";
            if (id == TrangBiBoCt.NGAN_PHIEU) return "Dùng: đổi " + Js.Grp(TrangBiBoCt.NGAN_PHIEU_XU) + " Vật phẩm Xu.";
            if (id == TrangBiBoCt.CUU_THIEN) return "Dùng (một lần mỗi nhân vật): lên cấp " + Js.Grp(TrangBiBoCt.CT_CAP) + ", " + Js.Grp(TrangBiBoCt.CT_DANH_VONG) + " danh vọng, " + Js.Grp(TrangBiBoCt.CT_SU_MON) + " điểm sư môn, " + Js.Grp(TrangBiBoCt.CT_CONG_TRANG) + " công trạng (Đô Thống). Cũng là nguyên liệu nâng Lôi Hổ Nguyên Soái.";
            if (BossSuMon.OfBag(id) != null) return "Dùng (đã vào lưu phái): mở ra một món, 30% là mật tịch trung cấp của phái boss; còn lại vũ khí cấp 76 của lưu phái mình kèm kinh nghiệm, đồ sư môn bộ 2, 3, tàn quyển trấn phái hay Sổ tay chế tạo vũ khí.";
            if (id == WeaponKf.BAN_LONG) return "Dùng: đổi " + Js.Grp(WeaponKf.BL_VANG) + " vàng. Mỗi ngày dùng được số lần theo cấp (tới cấp 75 có giới hạn, từ cấp 76 không giới hạn). Cũng trả thay Kích hoạt vũ khí cấp 76.";
            if (TinhLuc.Gain(id) > 0) return "Dùng: hồi " + Js.Grp(TinhLuc.Gain(id)) + " điểm Tinh Lực, không vượt trần (Tinh Lực là vé vào phó bản, mỗi 10 phút tự hồi 1 điểm).";
            if (id == WeaponKf.TAY_TUY) return "Dùng: trả 5 điểm đã cộng của một tiềm năng gốc để cộng lại. Cũng trả thay Kích hoạt cao cấp vũ khí cấp 76.";
            if (WeaponKf.Box(id) != null) return "Kích hoạt ở Túi đồ: ba mức thường, kỹ, cao cấp; mức kỹ, cao cấp ra nhiều dòng hơn nhưng có thể làm hỏng vũ khí.";
            if (id == WeaponKf.THIEN_THACH || id == WeaponKf.PHU) return "Vật liệu Kích hoạt vũ khí cấp 76 chưa giám định.";
            // Ma Đao Thạch: chuỗi LOC_KNIFE_STONE_NOTICE2 của client
            if (MonPhoBan.MdtLv(id) > 0) return "Trong phạm vi nhất định ngẫu nhiên điều chỉnh sức công kích vũ khí.";
            if (id == MonPhoBan.NHAN_SAM_VO) return "Dùng: nhận " + Js.Grp(MonPhoBan.NHAN_SAM_VO_XP) + " kinh nghiệm.";
            if (id == TrangBiBoCt.TTTT || id == TrangBiBoCt.DINH_HON || id == TrangBiBoCt.XU || id == TrangBiBoCt.THIEN_QUAI) return "Nguyên liệu nâng đồ chiến trường ở Học trò Thợ rèn Lưu (Tương Dương).";
            if (id == TrangBiBoCt.PHI_YEN) return "Chế Thiên Quái Thạch ở Học trò Thợ rèn Lưu, nâng đồ Nguyên Soái. Tách đồ Tàng Kiếm ở Thợ rèn Lưu để có.";
            if (id == TrangBiBoCt.TINH_HOA) return "Đổi vũ khí Hỏa Phụng ở Hỏa Phụng Tử (Tuyền Châu).";
            if (id == TrangBiBo.CO_LINH) return "Dùng: mở cửa hàng đổi sư môn bộ 4 (300 viên, vũ khí 375), bộ 5 (600 viên, vũ khí 725). Đổi uẩn linh cấp 1 (40 viên), Khắc bản (30 viên) ở thẻ Uẩn Linh của Tủ áo.";
            if (id == TrangBiBo.THAI_NHAT) return "Nâng trang bị chiến trường Lôi Hổ lên Hỏa Phụng.";
            if (id == TrangBiBo.MA_TINH) return "Đổi sư môn bộ 4, bộ 5 ở Sứ giả môn phái: bộ 4 mỗi món 120 viên (vũ khí 200), bộ 5 mỗi món 180 viên (vũ khí 300), kèm vàng.";
            if (Mounts.Get(id) != null) return "Mua xong vào ô thú cưỡi, mở bảng Nhân vật để lên ngựa.";
            string tail = inShop ? "; mua trước thì cất trong hành trang." : ".";
            return (IsMatTich(id) ? "Dùng trong hệ thống Mật Tịch, sẽ mở ở bản sau" : "Công dụng sẽ mở ở bản sau") + tail;
        }
    }
}
