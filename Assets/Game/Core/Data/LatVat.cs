// Lặt vặt nhóm B của bảng thưởng phó bản (docs/thiet-ke/mon-pho-ban.md mục 2; nghiên cứu research/mon-pho-ban/nhom-b-lat-vat.md, chủ dự án chốt
// 27/12/2026): Ngũ Hoa, Thất Hoa Tụ Nguyên Tán (nhóm hiệu lực 196), ba bánh ít (Ngãi hương, chân gà, Bát Bảo), bốn loại Quân Công Chương, Mảnh Thú
// Cưỡi, Thiên Lý Truyền Âm Phù Chỉ, Linh Thạch Nguyên Thạch cấp 1 tới 7. Tên, lời dẫn của usable.txt, other.txt server (bỏ thẻ màu, thêm dấu
// chấm cuối câu); công dụng theo script server. Luật ở Sim/Game.LatVat.cs, chỉ số tạm thời cộng ở Chars.CalcStats.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class LatVat
    {
        /// <summary>Ô atlas jx2goods đầu tiên của khối (gen_goods.py LV_FIRST_CELL, ô cố định 334 tới 358)</summary>
        public const int CELL = 334;
        /// <summary>Ô atlas của ba món ăn cấp 6 (gen_goods.py MC2_FIRST_CELL + 10, dải 565 tới 584 của lô món chưa có 3)</summary>
        public const int FOOD_CELL = 575;

        /* ---------- Ngũ Hoa, Thất Hoa Tụ Nguyên Tán (usable.txt dòng 279 tới 293) ---------- */
        /// <summary>Năm tiềm năng theo thứ tự magic server state_add_strength, energy, vitality, dexterity, observe (Jx2Attrs.MAGIC)</summary>
        public static readonly string[] POT = { "coluc", "noinang", "thechat", "phanxa", "cambien" };
        /// <summary>
        /// Mười lăm món 1/0/261–275 theo thứ tự mã: năm Ngũ Hoa (một tiềm năng) rồi mười Thất Hoa (hai tiềm năng). Cột "ID dược hiệu" bằng 196 ở cả
        /// mười lăm món, cột thay đổi hay xếp chồng bằng 1: cùng lúc chỉ một món có hiệu lực, dùng món khác thì thay món cũ và tính lại giờ
        /// </summary>
        public static readonly string[] TNT =
        {
            "ngu_hoa_coluc", "ngu_hoa_noinang", "ngu_hoa_thechat", "ngu_hoa_phanxa", "ngu_hoa_cambien",
            "that_hoa_luc_can", "that_hoa_luc_than", "that_hoa_luc_dong", "that_hoa_luc_noi", "that_hoa_noi_can",
            "that_hoa_noi_than", "that_hoa_noi_dong", "that_hoa_than_can", "that_hoa_than_dong", "that_hoa_dong_can",
        };
        /// <summary>Tiềm năng (chỉ số trong POT) mỗi món của TNT cộng TNT_V điểm, theo cột "Hồi phục thuộc tính 1, 2" của usable.txt</summary>
        public static readonly int[][] TNT_POT =
        {
            new[] { 0 }, new[] { 1 }, new[] { 2 }, new[] { 3 }, new[] { 4 },
            new[] { 0, 2 }, new[] { 0, 3 }, new[] { 0, 4 }, new[] { 0, 1 }, new[] { 1, 2 },
            new[] { 1, 3 }, new[] { 1, 4 }, new[] { 3, 2 }, new[] { 3, 4 }, new[] { 4, 2 },
        };
        static readonly string[] TNT_TAG = { "sức mạnh", "nội công", "gân cốt", "thân pháp", "nhanh nhẹn", "lực căn", "lực thân", "lực đổng", "lực nội", "nội căn", "nội thân", "nội đổng", "thân căn", "thân đổng", "đổng căn" };
        /// <summary>Chữ tiềm năng trong lời dẫn server (Ngũ Hoa nhanh nhẹn ghi "linh hoạt" như server)</summary>
        static readonly string[] POT_WORD = { "sức mạnh", "nội công", "gân cốt", "thân pháp", "linh hoạt" };
        /// <summary>Mỗi tiềm năng +50 trong 600 giây (cột 600 "Thời gian duy trì", lời dẫn "kéo dài 10 phút"); hồi dùng 36 khung là 2 giây</summary>
        public const double TNT_V = 50, TNT_DUR = 600, TNT_CD = 2;
        /// <summary>Thứ tự (0..14) của món trong TNT; −1 khi không phải</summary>
        public static int TntOf(string id) => id == null ? -1 : Array.IndexOf(TNT, id);
        /// <summary>Mã server 1/0/p của món thứ i trong TNT</summary>
        public static int TntP(int i) => 261 + i;
        /// <summary>Dòng tạm thời của từng món TNT (dựng một lần, Chars.CalcStats chỉ duyệt mảng, không cấp phát)</summary>
        public static readonly Affix[][] TNT_LIVE;

        /* ---------- Bánh ít (script/item/zong_zi_07.lua, other.txt dòng 976 tới 978) ---------- */
        public const string BANH_NGAI = "banh_it_ngai_huong", BANH_GA = "banh_it_chan_ga", BANH_BB = "banh_it_bat_bao";
        /// <summary>Bánh ít Bát Bảo 2/1/1125: năm CastState mỗi tiềm năng +60 trong 3.240 khung (3 phút), mã trạng thái 11251 tới 11255 khác nhóm 196 nên cộng dồn với Ngũ Hoa</summary>
        public const double BB_V = 60, BB_DUR = 180;
        /// <summary>Bánh ít chân gà 2/1/1124: state_life_max_percent_add 30 trong 10.800 khung (10 phút)</summary>
        public const double GA_P = 0.30, GA_DUR = 600;
        /// <summary>Bánh ít Ngãi hương 2/1/1123: floor(100.000 × cấp × cấp / 6.400) kinh nghiệm JX2, mỗi ngày 5 cái (task 1243, 1244)</summary>
        public const double NGAI_K = 100000, NGAI_DIV = 6400, NGAI_DAY = 5;
        public static double NgaiJx2(double lvl) => Math.Floor(NGAI_K * lvl * lvl / NGAI_DIV);
        public static readonly Affix[] BB_LIVE = { new Affix { K = "allPot5", V = BB_V } };
        public static readonly Affix[] GA_LIVE = { new Affix { K = "hpP", V = GA_P } };
        /* ---------- Món ăn cấp 6 (usable.txt dòng 97, 99, 101; docs/thiet-ke/mon-chua-co.md lô 4) ---------- */
        public const string BANH_BOT_VANG = "banh_bot_vang", MINH_NGUYET_DA = "minh_nguyet_da", TAY_BAC_VONG = "tay_bac_vong";
        /// <summary>Ba món ăn theo thứ tự mã 1/1/15, 17, 19; mã dược hiệu 104, 109, 110 khác nhau nên ba món cộng dồn, ăn lại món đang có thì tính lại giờ</summary>
        public static readonly string[] FOOD = { BANH_BOT_VANG, MINH_NGUYET_DA, TAY_BAC_VONG };
        /// <summary>Cột "Thời gian duy trì hiệu lực" 300 (giây, như 600 của Ngũ Hoa là 10 phút)</summary>
        public const double FOOD_DUR = 300;
        /// <summary>
        /// Hiệu lực theo cột hồi phục 1, 2 của usable.txt: Bánh Bột Vàng sức mạnh +90 và 600 sinh lực mỗi 10 giây (state_life_per10s_anytime), Minh Nguyệt
        /// Dạ nội công +90 và 6 nội lực mỗi 10 giây, Tây Bắc Vọng gân cốt +80 và sinh lực tối đa +1.000 (state_life_max_point_add)
        /// </summary>
        public static readonly Affix[][] FOOD_LIVE =
        {
            new[] { new Affix { K = "coluc", V = 90 }, new Affix { K = "hpRegen", V = 60 } },
            new[] { new Affix { K = "noinang", V = 90 }, new Affix { K = "mpRegen", V = 0.6 } },
            new[] { new Affix { K = "thechat", V = 80 }, new Affix { K = "hp", V = 1000 } },
        };
        /// <summary>Khóa c.Mats giờ hết (theo c.Clock) của từng món ăn</summary>
        public static readonly string[] K_FOOD_END = { "mon_an_104_het", "mon_an_109_het", "mon_an_110_het" };
        public static int FoodOf(string id) => id == null ? -1 : Array.IndexOf(FOOD, id);

        /// <summary>Câu của leitai_chk (zong_zi_07.lua dòng 96 tới 104): bánh chân gà, Bát Bảo không dùng ở lôi đài</summary>
        public const string ARENA_SAY = "Lôi đài không thể sử dụng những vật này!";

        /// <summary>
        /// Khóa c.Mats (JsMap số, không đổi SAVE_V): món TNT đang có hiệu lực (1..15) và giờ hết (theo c.Clock, giữ qua đổi map và nạp lại); giờ hết
        /// của Bát Bảo, chân gà; ngày (Economy.DayOf) và số Ngãi hương đã ăn trong ngày
        /// </summary>
        public const string K_TNT = "tnt196_mon", K_TNT_END = "tnt196_het", K_BB_END = "banh_bb_het", K_GA_END = "banh_ga_het", K_NGAI_DAY = "banh_ngai_ngay", K_NGAI_N = "banh_ngai_n";
        /// <summary>Id trạng thái hiển thị trên HUD (Buff chỉ để xem, dựng lại từ c.Mats): "vp:" + id món</summary>
        public const string BUFF_PREFIX = "vp:";

        /* ---------- Quân Công Chương (newbattles/sign_up_npc.lua, other.txt dòng 942 tới 944, 2000) ---------- */
        public const string QC_CHUONG = "quan_cong_chuong", QC_DAI = "quan_cong_dai", QC_HH = "quan_cong_huy_hoang", QC_VD = "quan_cong_vinh_du";
        /// <summary>Loại 1..4 của sign_up_npc.lua (0 là không dùng)</summary>
        public static readonly string[] QC = { null, QC_CHUONG, QC_DAI, QC_HH, QC_VD };
        /// <summary>Công trạng nhân (tbJUNGONGZHANG dòng 403 tới 409), kinh nghiệm nhân (tbExpMultiple dòng 525 tới 532), theo loại 0..4</summary>
        public static readonly double[] QC_MERIT = { 1, 2, 5, 10, 14 }, QC_XP = { 1, 1.5, 2, 2.5, 3 };
        /// <summary>Huân chương anh hùng khi thua (hay hòa) và khi thắng (tYinXiongXunZhang dòng 608 tới 615), theo loại 0..4</summary>
        public static readonly double[] QC_HC_LOSE = { 0, 1, 2, 3, 4 }, QC_HC_WIN = { 1, 2, 3, 4, 5 };
        /// <summary>
        /// Thưởng thêm KSG (ksg_system_listener.lua _ksg_onActivityFinish_NewBattle): hệ số {1, 2, 5, 10, 14} theo loại, thắng cộng 1; Nhạn Môn Quan
        /// thêm KSG_HC × hệ số Huân chương anh hùng (nStatus 4: khóa) và SuKienThang.SRC_CT × hệ số Hộp Quà Sự Kiện
        /// </summary>
        public static readonly double[] KSG_RATE = { 1, 2, 5, 10, 14 };
        public const double KSG_HC = 2;
        public static double KsgRate(int type, bool win) => KSG_RATE[Math.Max(0, Math.Min(4, type))] + (win ? 1 : 0);
        /// <summary>Khóa c.Mats: loại Quân Công đã chọn trước ở NPC báo danh (0..4), hết trận EndBattle tự trừ một cái</summary>
        public const string K_QC_PICK = "qc_chon";
        /// <summary>Loại (1..4) của món Quân Công; 0 khi không phải</summary>
        public static int QcOf(string id) { if (id == null) return 0; for (int k = 1; k < QC.Length; k++) if (QC[k] == id) return k; return 0; }
        /// <summary>Đổi từ hành trang (item_jungongzhang_exchg_imp.lua): 1 Chương, 1 Đại, 1 Huy Hoàng và 100 vàng ra 1 Vinh Dự; server AddItem không khóa, hạn 7 ngày bỏ</summary>
        public const double VD_VANG = 100;
        /// <summary>Giá Ngự Các server (ib.txt mục 6 Quân Cơ): Chương 10, Đại 40, Huy Hoàng 200 xu; Vinh Dự server không bán</summary>
        public const double XU_CHUONG = 10, XU_DAI = 40, XU_HH = 200;

        /* ---------- Mảnh Thú Cưỡi 2/1/31386 (other.txt dòng 2777; settings/item/collect/horse_upgrade.txt) ---------- */
        public const string MANH_NGUA = "manh_thu_cuoi";

        /* ---------- Thiên Lý Truyền Âm Phù Chỉ 2/1/3508 (other.txt dòng 1270) ---------- */
        public const string PHU = "thien_ly_truyen_am";
        /// <summary>Giá bán cho tiệm (Đồng) [Đ: cột Giá server 0; 50 lấy theo giá 2;50 của Tiệm Ngân Phiếu, loại tiền chưa rõ]</summary>
        public static readonly JsMap<double> SELL = new JsMap<double> { [PHU] = 50 };

        /* ---------- Linh Thạch Nguyên Thạch cấp 1 tới 7 2/1/30413–30419 (other.txt dòng 1773 tới 1779) ---------- */
        public const int NT_MAX = 7;
        /// <summary>Khóa Linh Thạch Nguyên Thạch cấp k (không mở đầu "linh_thach" vì đó là tiền tệ, Shops.HELD bỏ qua; giữ tên server); dùng cộng 1 lượt cấp k vào Tụ Linh Đỉnh (task/bagua/source_store.lua, Game.BatQuai.cs)</summary>
        public static string Nt(int k) => "nguyen_thach_" + k;
        public static int NtLv(string id) { for (int k = 1; k <= NT_MAX; k++) if (id == Nt(k)) return k; return 0; }

        /* ---------- Thẻ món ---------- */
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Món có nút Dùng: thuốc, bánh, ba loại Quân Công đổi Vinh Dự, Mảnh Thú Cưỡi (nâng ngựa đang dùng), Linh Thạch Nguyên Thạch (lượt Tụ Linh Đỉnh)</summary>
        public static bool Usable(string id) => TntOf(id) >= 0 || FoodOf(id) >= 0 || NtLv(id) > 0 || id == BANH_NGAI || id == BANH_GA || id == BANH_BB || (QcOf(id) >= 1 && QcOf(id) <= 3) || id == MANH_NGUA;
        /// <summary>Dùng một lần là xong (không chọn số ở Túi đồ)</summary>
        public static bool Once(string id) => TntOf(id) >= 0 || FoodOf(id) >= 0 || id == BANH_GA || id == BANH_BB || (QcOf(id) >= 1 && QcOf(id) <= 3) || id == MANH_NGUA;

        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [BANH_NGAI] = new GoodsLook { Name = "Bánh ít Ngãi hương", Kind = "Thần bí", Desc = "Thời Tống, có 'Bánh ít Ngãi Hương'. (Chuột phải sử dụng, nhận được kinh nghiệm, mỗi ngày dùng 5 lần).", Art = "jx2goods:" + (CELL + 15), Quality = 2 },
            [BANH_GA] = new GoodsLook { Name = "Bánh ít chân gà", Kind = "Thần bí", Desc = "Thời Thanh, xuất hiện 'Bánh ít thị nướng'. (Chuột phải sử dụng, sinh lực tối đa tăng 30%, duy trì 10 phút).", Art = "jx2goods:" + (CELL + 15), Quality = 2 },
            // Server ghi "bánh ít Bác Bảo" ở other.txt nhưng script, VNG gọi "Bát Bảo"
            [BANH_BB] = new GoodsLook { Name = "Bánh ít Bát Bảo", Kind = "Thần bí", Desc = "Bánh ít Bát Bửu Đài Loan, mùi vị thơm ngon. (Chuột phải sử dụng, tất cả năng lực tăng 60 điểm, duy trì 3 phút).", Art = "jx2goods:" + (CELL + 15), Quality = 3 },
            [QC_CHUONG] = new GoodsLook { Name = "Quân Công Chương", Kind = "Thần bí", Desc = "Tăng gấp 2 điểm công trạng và một số điểm kinh nghiệm nhất định khi nhận thưởng (Chỉ dùng được 1 lần).", Art = "jx2goods:" + (CELL + 16), Quality = 2 },
            [QC_DAI] = new GoodsLook { Name = "Quân Công Đại", Kind = "Thần bí", Desc = "Tăng gấp 5 điểm công trạng và một số điểm kinh nghiệm nhất định khi nhận thưởng (Chỉ dùng được 1 lần).", Art = "jx2goods:" + (CELL + 17), Quality = 3 },
            [QC_HH] = new GoodsLook { Name = "Quân Công Huy Hoàng", Kind = "Thần bí", Desc = "Tăng gấp 10 điểm công trạng và một số điểm kinh nghiệm nhất định khi nhận thưởng (Chỉ dùng được 1 lần).", Art = "jx2goods:" + (CELL + 18), Quality = 4 },
            // Server ghi chữ thường "quân công chương vinh dự", VNG viết hoa
            [QC_VD] = new GoodsLook { Name = "Quân Công Chương Vinh Dự", Kind = "Thần bí", Desc = "Khi nhận thưởng có thể nhận quân công gấp 14 lần, điểm kinh nghiệm gấp 3 lần (chỉ được dùng 1 lần).", Art = "jx2goods:" + (CELL + 19), Quality = 4 },
            [MANH_NGUA] = new GoodsLook { Name = "Mảnh Thú Cưỡi", Kind = "Thần bí", Desc = "Giống ngựa Vương Mẫu Động, giúp tăng năng lực của ngựa (Đủ 1000 mảnh có thể tăng vĩnh viễn tốc độ chạy của ngựa đang dùng từ 120% lên 140%).", Art = "jx2goods:" + (CELL + 20), Quality = 3 },
            // Món ăn cấp 6: tên, lời dẫn của usable.txt (Bánh Bột vàng viết hoa như VNG; Minh Nguyệt Dạ đổi dấu chấm than cuối câu thành dấu chấm)
            [BANH_BOT_VANG] = new GoodsLook { Name = "Bánh Bột Vàng", Kind = "Món ăn", Desc = "Sử dụng nhanh chóng phục hồi sức khỏe.", Art = "jx2goods:" + FOOD_CELL, Quality = 3 },
            [MINH_NGUYET_DA] = new GoodsLook { Name = "Minh Nguyệt Dạ", Kind = "Món ăn", Desc = "Món ăn trong truyền thuyết, cách chế biến vẫn còn là điều bí mật.", Art = "jx2goods:" + (FOOD_CELL + 1), Quality = 3 },
            [TAY_BAC_VONG] = new GoodsLook { Name = "Tây Bắc Vọng", Kind = "Món ăn", Desc = "Tên của một loại rượu phía bắc Trường Thành.", Art = "jx2goods:" + (FOOD_CELL + 2), Quality = 3 },
            [PHU] = new GoodsLook { Name = "Thiên Lý Truyền Âm Phù Chỉ", Kind = "Thần bí", Desc = "Có Thiên Lý Truyền Âm Phù Chỉ có thể phát ngôn tại kênh thế giới, kênh bang hội, mỗi lần thành công sẽ tiêu hao số lượng tương ứng.", Art = "jx2goods:" + (CELL + 21), Quality = 1 },
        };

        static LatVat()
        {
            TNT_LIVE = new Affix[TNT.Length][];
            for (int i = 0; i < TNT.Length; i++)
            {
                var ps = TNT_POT[i]; TNT_LIVE[i] = new Affix[ps.Length];
                for (int j = 0; j < ps.Length; j++) TNT_LIVE[i][j] = new Affix { K = POT[ps[j]], V = TNT_V };
                // Lời dẫn server; Thất Hoa 270 tới 275 thiếu "kéo dài 10 phút" hay dấu chấm, Ngũ Hoa gân cốt thừa dấu phẩy ("50, điểm"): sửa cho đủ câu
                string desc = ps.Length == 1
                    ? $"Dược phẩm mật chế, có công hiệu tụ nguyên, sử dụng tăng {POT_WORD[ps[0]]} 50 điểm, kéo dài 10 phút."
                    : $"Dược phẩm mật chế, sử dụng {POT_WORD[ps[0]]} và {POT_WORD[ps[1]]} tăng 50 điểm, kéo dài 10 phút.";
                LOOKS[TNT[i]] = new GoodsLook { Name = (ps.Length == 1 ? "Ngũ Hoa Tụ Nguyên Tán (" : "Thất Hoa Tụ Nguyên Tán (") + TNT_TAG[i] + ")", Kind = "Dược phẩm", Desc = desc, Art = "jx2goods:" + (CELL + i), Quality = ps.Length == 1 ? 2 : 3 };
            }
            // Linh Thạch Nguyên Thạch: ba tranh thấp (cấp 1 tới 3), trung (4, 5), cao (6, 7) như client; phẩm theo tranh [Đ]
            for (int k = 1; k <= NT_MAX; k++)
            {
                int art = k <= 3 ? 22 : k <= 5 ? 23 : 24;
                LOOKS[Nt(k)] = new GoodsLook { Name = "Linh Thạch Nguyên Thạch cấp " + k, Kind = "Thần bí", Desc = $"Được sử dụng 1 lần Linh Thạch cấp {k}, nhấp chuột phải sử dụng.", Art = "jx2goods:" + (CELL + art), Quality = k <= 3 ? 2 : k <= 5 ? 3 : 4 };
            }
        }

        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine); câu tự viết, chờ agent thiết kế (giao-dien/duoc-pham-cua-hang.md mục Chưa chốt)</summary>
        public static string UseLine(string id)
        {
            int t = TntOf(id);
            if (t >= 0) return $"Dùng: {(TNT_POT[t].Length == 1 ? "một tiềm năng" : "hai tiềm năng")} +{Js.Grp(TNT_V)} trong {Js.Grp(TNT_DUR / 60)} phút. Ngũ Hoa, Thất Hoa cùng một nhóm: dùng món mới thì thay món cũ.";
            if (id == BANH_BB) return $"Dùng: cả năm tiềm năng +{Js.Grp(BB_V)} trong {Js.Grp(BB_DUR / 60)} phút, cộng dồn với Ngũ Hoa, Thất Hoa. Không dùng ở lôi đài.";
            if (id == BANH_GA) return $"Dùng: sinh lực tối đa +{Js.Grp(GA_P * 100)}% trong {Js.Grp(GA_DUR / 60)} phút. Không dùng ở lôi đài.";
            if (id == BANH_NGAI) return $"Dùng: nhận kinh nghiệm theo cấp, mỗi ngày tối đa {Js.Grp(NGAI_DAY)} cái.";
            int fo = FoodOf(id);
            if (fo >= 0) return (fo == 0 ? "Dùng: sức mạnh +90, mỗi 10 giây hồi 600 sinh lực" : fo == 1 ? "Dùng: nội công +90, mỗi 10 giây hồi 6 nội lực" : "Dùng: gân cốt +80, sinh lực tối đa +1.000")
                + $" trong {Js.Grp(FOOD_DUR / 60)} phút. Ba món ăn cộng dồn với nhau.";
            int q = QcOf(id);
            if (q > 0) return $"Chọn ở NPC báo danh chiến trường, hết trận tự trừ một cái: công trạng nhân {Js.Grp(QC_MERIT[q])}, kinh nghiệm trận nhân {Js.Num(QC_XP[q]).Replace('.', ',')} ở ba trận đầu mỗi ngày, thêm Huân chương anh hùng."
                + (q <= 3 ? $" Dùng: 1 Chương, 1 Đại, 1 Huy Hoàng và {Js.Grp(VD_VANG)} vàng đổi 1 Vinh Dự." : "");
            if (id == MANH_NGUA) return $"Dùng: {Js.Grp(Mounts.UPGRADE_COST)} mảnh nâng con vĩnh viễn ở ô thú cưỡi lên bản Đẹp (tốc chạy 140%).";
            if (id == PHU) return "Kênh Thế giới của khung chat hiện không tốn phù chỉ; bán cho tiệm được.";
            if (NtLv(id) > 0) return $"Dùng: cộng 1 lượt Linh thạch (Khảm) cấp {NtLv(id)} vào Tụ Linh Đỉnh (lấy viên ở thẻ Tụ Linh Đỉnh trong Túi đồ).";
            return null;
        }
    }
}
