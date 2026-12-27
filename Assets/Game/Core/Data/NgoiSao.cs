// Ngôi Sao May Mắn 2/1/30191, Nữ Oa Bảo Hạp 2/1/30154, Võ Lâm Bảo Hạp 2/1/30132 và ba chìa khóa 2/1/30133–30135 (docs/thiet-ke/ngoi-sao-bao-hap.md;
// chủ dự án chốt 27/12/2026 theo server JX2). Nguồn server:
//   online_activites/2010_04/activities_01/item/item_luckystar.lua (dùng sao), online_activites/2010_09/activites_02/time_trigger.lua (kinh nghiệm
//   mỗi 15 giây), vng/award/feature_award.lua (Use_Award_NgoiSao, _16, Use_Award_NuOa, _100), online_activites/2010_03/activites_01/item/
//   item_nvwabaohe.lua (dùng Nữ Oa), online/viet_event/volambaohap/head.lua (đổi hộp, mở chìa, nhận hộp), ksgvn/autoexec/ksg_system_listener.lua
//   (Túi Quà Võ Lâm, Hộp Quà Sự Kiện ở mốc 16, 32 sao và 100, 200 Nữ Oa), online_activites/head/activity_kill_npc_task.lua và
//   online/viet_event/firework_10/head.lua (hai hoạt động rơi hộp).
// Mọi số đếm nằm ở c.Mats nên không đổi hình dạng save. Luật chạy ở Sim/Game.NgoiSao.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một cách đổi Võ Lâm Bảo Hạp ở Lễ quan: món ra, số hộp, vàng hay Vật phẩm Xu (một trong hai) cho một lần đổi</summary>
    public sealed class BhExchange
    {
        public string Out; public double Boxes, Vang, Xu;
        public BhExchange(string o, double boxes, double vang, double xu) { Out = o; Boxes = boxes; Vang = vang; Xu = xu; }
    }

    /// <summary>Một loại chìa khóa: id món, kinh nghiệm JX2, quân công khi mở (tExpKeyAward; cột chân khí của server đã bị chú thích, không trao)</summary>
    public sealed class BhKey
    {
        public string Id; public double Xp, Merit;
        public BhKey(string id, double xp, double merit) { Id = id; Xp = xp; Merit = merit; }
    }

    public static class NgoiSao
    {
        /// <summary>Id món hàng (c.Mats)</summary>
        public const string SAO = "ngoi_sao_may_man", NU_OA = "nu_oa_bao_hap", HOP = "vo_lam_bao_hap",
            KEY_DONG = "chia_khoa_thanh_dong", KEY_BAC = "chia_khoa_bach_ngan", KEY_VANG = "chia_khoa_vang";
        /// <summary>Ô atlas jx2goods đầu tiên của khối (gen_goods.py NS_FIRST_CELL, ô cố định 440 tới 445 trong dải 440 tới 459)</summary>
        public const int CELL = 440;
        /// <summary>Vai NPC đổi Võ Lâm Bảo Hạp: Lễ quan ở Tuyền Châu (礼官; server đổi qua Tiếu Ngạo Giang Hồ Lục, game đặt ở NPC [Đ])</summary>
        public const string ROLE = "baohap", NPC = "jx100_21";

        /* ---------- Ngôi Sao May Mắn (item_luckystar.lua, time_trigger.lua) ---------- */
        /// <summary>Cấp tối thiểu; số sao mỗi ngày (LUCKY_STAR_MAX_USE = 16; Danh phận Đại Hiệp 32, game không có tài khoản VIP)</summary>
        public const double SAO_LVL = 10, SAO_MAX = 16;
        /// <summary>Mỗi sao chạy một bộ đếm: cứ SAO_TICK giây nhận kinh nghiệm một lần, tất cả SAO_TICKS lần (giây 15, 30, 45, 60)</summary>
        public const double SAO_TICK = 15, SAO_TICKS = 4;
        /// <summary>Kinh nghiệm JX2 mỗi lần của sao thứ i trong ngày (tLuckyRewardExp, chỉ số 0 là sao thứ nhất)</summary>
        public static readonly double[] SAO_XP = { 2e6, 2e6, 2e6, 4e6, 5e6, 5e6, 5e6, 8e6, 2e6, 2e6, 2e6, 4e6, 5e6, 5e6, 5e6, 10e6 };
        /// <summary>Mỗi sao (Use_Award_NgoiSao): 20 chân khí (đã có cảnh giới Kinh mạch), 50 công trạng (đã vào phe); 3 Linh Lực Bạn Đồng Hành bỏ [Đ]</summary>
        public const double SAO_QI = 20, SAO_MERIT = 50;
        /// <summary>
        /// Sao thứ 16 trong ngày (Use_Award_NgoiSao_16): 6 vàng (Earn 60000), 60 phút Bạch Câu Hoàn vào quỹ ủy thác, 60 phút Tụ Linh, 60 phút Tam
        /// Thanh Hoàn và 60 phút Lục Thần Hoàn vào quỹ thường (EatSanqin(1, 60), EatLiushen(1, 60); Data/UyThac.cs)
        /// </summary>
        public const double SAO16_VANG = 6, SAO16_BACH_CAU_MIN = 60, SAO16_TU_LINH_MIN = 60, SAO16_TAM_THANH_MIN = 60, SAO16_LUC_THAN_MIN = 60;
        /// <summary>Mốc dùng sao trong ngày có quà của ksg_system (16 và 32), mỗi mốc 10 Túi Quà Võ Lâm và 50 Hộp Quà Sự Kiện (trước BOX_MUL)</summary>
        public static readonly double[] SAO_MARKS = { 16, 32 };
        public const double MARK_TQ = 10, MARK_SKT = 50;
        /// <summary>Khóa c.Mats: ngày và số sao đã dùng hôm nay; sao đang chạy (1), số giây đã chạy, số lần đã nhận kinh nghiệm, kinh nghiệm cộng dồn</summary>
        public const string K_SAO_DAY = "ns_ngay", K_SAO_N = "ns_lan", K_SAO_RUN = "ns_chay", K_SAO_T = "ns_giay", K_SAO_K = "ns_nhip", K_SAO_XP = "ns_kn";

        /* ---------- Nữ Oa Bảo Hạp (item_nvwabaohe.lua) ---------- */
        /// <summary>Cấp tối thiểu, phải vào phái; số hộp mỗi ngày (100; VBonus 200 không có)</summary>
        public const double NU_OA_LVL = 73, NU_OA_MAX = 100;
        /// <summary>Mỗi hộp (Use_Award_NuOa): 1 triệu kinh nghiệm JX2, 2 chân khí, 2 công trạng</summary>
        public const double NU_OA_XP = 1e6, NU_OA_QI = 2, NU_OA_MERIT = 2;
        /// <summary>Hộp thứ 100 (Use_Award_NuOa_100): 3 Đại Nhân Sâm, 3 Tiểu Nhân Sâm, 3 Tu Chân Yếu Quyết (hạn 7 ngày bỏ), 30 vàng; điểm Bạn Đồng Hành bỏ [Đ]</summary>
        public static readonly (string Id, double N)[] NU_OA_100 = { ("dai_nhan_sam", 3), ("tieu_nhan_sam", 3), ("tu_chan_yeu_quyet", 3) };
        public const double NU_OA_100_VANG = 30;
        /// <summary>Mốc dùng Nữ Oa trong ngày có quà của ksg_system (100 và 200)</summary>
        public static readonly double[] NU_OA_MARKS = { 100, 200 };
        public const string K_NO_DAY = "noa_ngay", K_NO_N = "noa_lan";

        /* ---------- Võ Lâm Bảo Hạp (volambaohap/head.lua) ---------- */
        /// <summary>Đổi hộp, mở chìa: cấp 79; đổi hộp cần kỹ năng cấp 55 của lưu phái đủ cấp 7 (gf_Check55MaxSkill); mở chìa không xét kỹ năng như server</summary>
        public const double LVL = 79;
        /// <summary>Nhận hộp khi online (Rec_VLBH của server: cấp 80, kỹ năng 55 đủ cấp)</summary>
        public const double RECV_LVL = 80;
        /// <summary>Online đủ ON_SEC giây được 1 hộp, tối đa ON_MAX hộp mỗi ngày (bản VNG chủ dự án chọn; server 2 hộp mỗi lần bấm, 3 khung giờ)</summary>
        public const double ON_SEC = 180, ON_MAX = 100;
        /// <summary>Nhiệm vụ diệt quái hằng tháng (fakct_Award201404_TaskStep_2, mỗi ngày một lần): 100 hộp; game trao ở lệnh truy nã lớn đầu tiên trong ngày [Đ]</summary>
        public const double BOUNTY_N = 100;
        /// <summary>
        /// Đốt pháo hoa thứ Năm tới Chủ nhật (firework_10): cấp 73, mỗi ngày tối đa 60 lần, lần thứ 2, 4, 6… được 1 hộp. Game chưa có đốt pháo hoa
        /// theo giờ: tính theo bánh Sự kiện tháng dùng trong ngày [Đ]
        /// </summary>
        public const double FW_LVL = 73, FW_MAX = 60;
        /// <summary>Đổi hộp (vlbh_exchange_key_gold, vlbh_exchange_key_xu): mỗi lần 1 tới EX_MAX</summary>
        public const double EX_MAX = 10;
        /// <summary>
        /// Các cách đổi theo thứ tự hội thoại của server: ba chìa khóa và Huy Hiệu Chiến Công Huy Hoàng bằng vàng; ba chìa khóa, Huy Hoàng, Đại, Quân
        /// Công Chương, Tụ Linh Tiên Đơn bằng Vật phẩm Xu (Tụ Linh Tiên Đơn mở lại ngày 27/12/2026, docs/thiet-ke/mon-chua-co.md); Đại Ngân Phiếu server đã tắt
        /// </summary>
        public static readonly BhExchange[] EXCHANGES =
        {
            new BhExchange(KEY_DONG, 10, 11, 0), new BhExchange(KEY_BAC, 100, 123, 0), new BhExchange(KEY_VANG, 999, 1200, 0), new BhExchange(LatVat.QC_HH, 999, 869, 0),
            new BhExchange(KEY_DONG, 10, 0, 3), new BhExchange(KEY_BAC, 100, 0, 30), new BhExchange(KEY_VANG, 999, 0, 349), new BhExchange(LatVat.QC_HH, 999, 0, 249),
            new BhExchange(LatVat.QC_DAI, 399, 0, 99), new BhExchange(LatVat.QC_CHUONG, 99, 0, 24), new BhExchange(KinhMach.TU_LINH_TIEN, 449, 0, 249),
        };
        /// <summary>Ba chìa khóa: Thanh Đồng 1 triệu kinh nghiệm JX2, Bạch Ngân 10 triệu và 200 quân công, Vàng 120 triệu và 3.500 quân công</summary>
        public static readonly BhKey[] KEYS = { new BhKey(KEY_DONG, 1e6, 0), new BhKey(KEY_BAC, 10e6, 200), new BhKey(KEY_VANG, 120e6, 3500) };
        /// <summary>Trần mỗi tuần (thứ Hai GMT+7) của thưởng chìa khóa: 1,8 tỷ kinh nghiệm JX2 (MAX_KEY_EXP) và 52.500 quân công (VLBH_MAX_QUANCONG)</summary>
        public const double WEEK_XP = 1.8e9, WEEK_MERIT = 52500;
        /// <summary>
        /// Khóa c.Mats: tuần và kinh nghiệm JX2, quân công đã nhận từ chìa khóa (TSK_VLBH_EXP, TSK_VLBH_QUANCONG); ngày, số hộp, số giây online dồn
        /// chưa đủ một hộp; ngày, số lần dùng bánh tính pháo hoa; ngày đã nhận hộp từ truy nã
        /// </summary>
        public const string K_WEEK = "bh_tuan", K_WEEK_XP = "bh_kn", K_WEEK_MERIT = "bh_qc", K_ON_DAY = "bh_on_ngay", K_ON_N = "bh_on_lan", K_ON_S = "bh_on_giay",
            K_FW_DAY = "bh_ph_ngay", K_FW_N = "bh_ph_lan", K_BT_DAY = "bh_tn_ngay";

        /// <summary>Chỉ số chìa khóa của món id (0 Thanh Đồng, 1 Bạch Ngân, 2 Vàng); món khác −1</summary>
        public static int KeyOf(string id) { for (int i = 0; i < KEYS.Length; i++) if (KEYS[i].Id == id) return i; return -1; }
        /// <summary>Map là một trong bảy đại thành (Tuyền Châu, Dương Châu, Biện Kinh, Thành Đô, Tương Dương, Đại Lý, Phượng Tường; Jx2Maps.TOWNS)</summary>
        public static bool IsCity(string mapId) { if (mapId == null) return false; foreach (var t in Jx2Maps.TOWNS) if (t.Id == mapId) return true; return false; }
        /// <summary>Món của khối này</summary>
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Món có nút Dùng ở Túi đồ: sao, Nữ Oa, ba chìa khóa (hộp thì mang tới Lễ quan đổi)</summary>
        public static bool Usable(string id) => id == SAO || id == NU_OA || KeyOf(id) >= 0;

        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine); món khác null</summary>
        public static string UseLine(string id)
        {
            if (id == SAO) return $"Dùng ở bảy đại thành từ cấp {Js.Grp(SAO_LVL)}, mỗi ngày {Js.Grp(SAO_MAX)} sao: đứng trong thành {Js.Grp(SAO_TICK * SAO_TICKS)} giây nhận kinh nghiệm {Js.Grp(SAO_TICKS)} lần, thêm {Js.Grp(SAO_QI)} chân khí và {Js.Grp(SAO_MERIT)} công trạng; sao thứ {Js.Grp(SAO_MAX)} có quà mốc.";
            if (id == NU_OA) return $"Dùng từ cấp {Js.Grp(NU_OA_LVL)}, đã vào phái, mỗi ngày {Js.Grp(NU_OA_MAX)} hộp: nhận kinh nghiệm, {Js.Grp(NU_OA_QI)} chân khí và {Js.Grp(NU_OA_MERIT)} công trạng; hộp thứ {Js.Grp(NU_OA_MAX)} có quà mốc.";
            if (id == HOP) return $"Mang tới Lễ quan ở Tuyền Châu đổi chìa khóa hay Quân Công (cấp {Js.Grp(LVL)}, chiêu cấp 55 đủ cấp).";
            int k = KeyOf(id);
            if (k >= 0) return $"Dùng từ cấp {Js.Grp(LVL)}: nhận kinh nghiệm" + (KEYS[k].Merit > 0 ? $" và {Js.Grp(KEYS[k].Merit)} công trạng khi đã vào phe" : "") + ", tính vào trần mỗi tuần.";
            return null;
        }

        /// <summary>Thẻ món: tên, lời dẫn theo other.txt (câu Danh phận Đại Hiệp bỏ vì game không có), icon gốc JX2</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [SAO] = new GoodsLook { Name = "Ngôi Sao May Mắn", Kind = "Thần bí", Desc = "Mang lại sự may mắn, mỗi ngày chỉ có thể sử dụng 16 lần.", Art = "jx2goods:" + CELL, Quality = 2 },
            [NU_OA] = new GoodsLook { Name = "Nữ Oa Bảo Hạp", Kind = "Thần bí", Desc = "Bảo Hạp của Nữ Oa Nương Nương, mỗi ngày có thể sử dụng 100 lần.", Art = "jx2goods:" + (CELL + 1), Quality = 2 },
            [HOP] = new GoodsLook { Name = "Võ Lâm Bảo Hạp", Kind = "Thần bí", Desc = "Mừng sinh nhật Võ Lâm Truyền Kỳ II.", Art = "jx2goods:" + (CELL + 2), Quality = 1 },
            [KEY_DONG] = new GoodsLook { Name = "Chìa Khóa Thanh Đồng", Kind = "Thần bí", Desc = "Dùng để mở Võ Lâm Bảo Hạp có giá trị liên thành.", Art = "jx2goods:" + (CELL + 3), Quality = 1 },
            [KEY_BAC] = new GoodsLook { Name = "Chìa Khóa Bạch Ngân", Kind = "Thần bí", Desc = "Dùng để mở Võ Lâm Bảo Hạp có giá trị liên thành.", Art = "jx2goods:" + (CELL + 4), Quality = 2 },
            [KEY_VANG] = new GoodsLook { Name = "Chìa Khóa Vàng", Kind = "Thần bí", Desc = "Dùng để mở Võ Lâm Bảo Hạp có giá trị liên thành.", Art = "jx2goods:" + (CELL + 5), Quality = 3 },
        };
        /// <summary>Giá xu ở Ngự Các JX2 (ib.txt): Ngôi Sao May Mắn 50 xu (Lạc Viên trang 2), Nữ Oa Bảo Hạp 2 xu (Lạc Viên trang 1)</summary>
        public const double SAO_XU = 50, NU_OA_XU = 2;
    }
}
