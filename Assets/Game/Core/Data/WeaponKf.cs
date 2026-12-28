// Kích hoạt vũ khí cấp 76 chưa giám định (开封) theo script server JX2 script/item/weapon_kaifeng_head.lua, noactivable_*.lua
// (docs/thiet-ke/boss-su-mon.md mục 6; chủ dự án chốt 25/12/2026 làm đúng server). Hộp 2,1,375-386 rơi ở Túi cao thủ, Túi tùy thân boss sư
// môn; dùng hộp chọn một trong ba mức, trả bằng vật liệu (Thiên thạch, Giám định phù cấp 7, vàng, mức cao cấp thêm Sổ tay chế tạo vũ khí)
// hay trả thay (Bàn Long Bích, Tẩy Tủy Đơn). Gieo số dòng theo Attribute_Num_Rate (mức kỹ, cao cấp có thể hỏng vũ khí), mỗi dòng gieo theo
// bảng của mức (WeaponKfGen.cs, sinh từ weapon_kf_*.txt). Luật chạy ở Sim/Game.WeaponKf.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một hộp vũ khí chưa giám định: khóa món hàng, tên, mã vũ khí ra (Jx2Items), hệ dòng (0 chung, 1 ngoại công, 2 nội công)</summary>
    public sealed class KfBox { public string Id, Name, Weapon; public int Type; }

    /// <summary>Một dòng ra khi kích hoạt: mã dòng (Jx2Attrs id) và cấp dòng 1..7</summary>
    public struct KfLine { public int Attr, Lv; }

    public static class WeaponKf
    {
        /// <summary>
        /// Mười hai hộp (other.txt 534-545, WEAPON_DATA_76, hệ dòng ở dòng 15-20 của noactivable_*.lua): khóa "hop_vk76_&lt;375-386&gt;". Lời dẫn
        /// chung "Thần binh lợi khí, thế gian hiếm thấy."; giao dịch được, không vứt được
        /// </summary>
        public static readonly KfBox[] BOXES =
        {
            new KfBox { Id = "hop_vk76_375", Name = "Vạn Nhẫn chưa giám định", Weapon = "0_14", Type = 0 },
            new KfBox { Id = "hop_vk76_376", Name = "Hỏa Tinh chưa giám định", Weapon = "2_36", Type = 2 },
            new KfBox { Id = "hop_vk76_377", Name = "Liệt Diệm chưa giám định", Weapon = "5_40", Type = 1 },
            new KfBox { Id = "hop_vk76_378", Name = "Mãn Thiên Hoa Vũ chưa giám định", Weapon = "1_53", Type = 1 },
            new KfBox { Id = "hop_vk76_379", Name = "Cổ Đính chưa giám định", Weapon = "3_64", Type = 1 },
            new KfBox { Id = "hop_vk76_380", Name = "Hi Nhân Cầm chưa giám định", Weapon = "10_75", Type = 2 },
            new KfBox { Id = "hop_vk76_381", Name = "Thần Hành chưa giám định", Weapon = "9_86", Type = 1 },
            new KfBox { Id = "hop_vk76_382", Name = "A La Hán Trượng chưa giám định", Weapon = "8_97", Type = 2 },
            new KfBox { Id = "hop_vk76_383", Name = "Đại Hào Lôi Thương chưa giám định", Weapon = "6_108", Type = 1 },
            new KfBox { Id = "hop_vk76_384", Name = "Thần Cung chưa giám định", Weapon = "4_119", Type = 1 },
            new KfBox { Id = "hop_vk76_385", Name = "Mãnh Hổ chưa giám định", Weapon = "11_12", Type = 2 },
            new KfBox { Id = "hop_vk76_386", Name = "Lăng Phong chưa giám định", Weapon = "7_12", Type = 1 },
        };
        public static KfBox Box(string id) => id == null ? null : Array.Find(BOXES, b => b.Id == id);
        /// <summary>Mẫu vũ khí của hộp khai phong (dòng của món ra theo bảng khai phong, không theo bể dòng rơi)</summary>
        public static bool IsKfTpl(string tpl) => tpl != null && Array.Exists(BOXES, b => b.Weapon == tpl);
        /// <summary>Hộp của vũ khí cấp 76 mã game t (BossSuMon.Weapon76); null khi không có</summary>
        public static KfBox BoxOf(string weapon) => weapon == null ? null : Array.Find(BOXES, b => b.Weapon == weapon);

        /* ---------- Vật liệu ---------- */
        /// <summary>
        /// Thiên thạch 2,2,8 (other.txt 64), Giám định phù cấp 7 2,5,7 (fu.txt 8), Bàn Long Bích 2,1,1000 (other.txt 831, Ngự Các 35 Xu, dùng đổi
        /// 35 vàng), Tẩy Tủy Đơn 2,0,136 (quest.txt 122, dùng trả 5 điểm một tiềm năng; server không bán, Ngự Các 140 Xu bằng giá 4 Bàn Long
        /// Bích theo chủ dự án chốt 25/12/2026 [Đ])
        /// </summary>
        public const string THIEN_THACH = "thien_thach", PHU = "giam_dinh_phu_7", BAN_LONG = "ban_long_bich", TAY_TUY = "tay_tuy_don";

        /* ---------- Ba mức (Kf_Cost, tbPLBCost) ---------- */
        /// <summary>Tên mức: 0 thường, 1 kỹ, 2 cao cấp</summary>
        public static readonly string[] TIER = { "Kích hoạt thông thường", "Kích hoạt kỹ", "Kích hoạt cao cấp" };
        /// <summary>Trả bằng vật liệu: Thiên thạch, Giám định phù, vàng JX2 (Pay 10.000, 200.000, 2.000.000 đồng), Sổ tay chế tạo vũ khí</summary>
        public static readonly double[] COST_TT = { 1, 5, 10 }, COST_PHU = { 3, 5, 10 }, COST_VANG = { 1, 20, 200 }, COST_SOTAY = { 0, 0, 1 };
        /// <summary>Trả thay: 2 Bàn Long Bích, 4 Bàn Long Bích, 1 Tẩy Tủy Đơn; kết quả như mức cùng số</summary>
        public static readonly string[] ALT_ID = { BAN_LONG, BAN_LONG, TAY_TUY };
        public static readonly double[] ALT_N = { 2, 4, 1 };
        /// <summary>
        /// Attribute_Num_Rate: mỗi mức ba cặp {phần trăm có dòng, phần trăm hỏng} cho dòng 1, 2, 3; gieo random(1,100) từng dòng theo thứ tự, số
        /// tới cận thứ nhất thì có dòng, số ngay sau trong độ rộng cận thứ hai thì hỏng (mất hộp, vật liệu), còn lại thì dừng
        /// </summary>
        public static readonly int[][] NUM_RATE = { new[] { 60, 0, 40, 0, 30, 0 }, new[] { 80, 10, 30, 0, 25, 0 }, new[] { 75, 15, 20, 0, 15, 0 } };

        /// <summary>
        /// Gieo một lần kích hoạt mức tier (0..2) cho hộp hệ type: trả null khi hỏng; không thì danh sách dòng (có thể rỗng: vũ khí trắng). Dòng 2
        /// trùng mã dòng 1 thì bỏ dòng 2 và dòng 3; dòng 3 trùng một trong hai dòng trước thì bỏ (GetWeaponAttributeID). next trả số trong [0, 1)
        /// </summary>
        public static List<KfLine> Roll(int tier, int type, Func<double> next)
        {
            var nr = NUM_RATE[tier]; int n = 0;
            for (int i = 0; i < 3; i++)
            {
                int r = 1 + (int)Math.Floor(next() * 100);
                if (r <= nr[i * 2]) { n++; continue; }
                if (r <= nr[i * 2] + nr[i * 2 + 1]) return null;
                break;
            }
            var res = new List<KfLine>();
            for (int i = 0; i < n; i++)
            {
                var l = Line(tier, type, next);
                if (i == 1 && l.Attr == res[0].Attr) break;
                if (i == 2 && (l.Attr == res[0].Attr || l.Attr == res[1].Attr)) break;
                res.Add(l);
            }
            return res;
        }

        /// <summary>Một dòng của bảng mức tier: hàng theo trọng số AttributeRate (lọc theo hệ), cấp theo trọng số LevelRate1..7</summary>
        public static KfLine Line(int tier, int type, Func<double> next)
        {
            var rows = WeaponKfGen.ROWS[tier]; double sum = 0;
            foreach (var r in rows) if (Ok(r, type)) sum += r[1];
            double x = next() * sum; int[] pick = null;
            foreach (var r in rows) { if (!Ok(r, type)) continue; pick = r; if (x < r[1]) break; x -= r[1]; }
            double ls = 0; for (int k = 2; k < 9; k++) ls += pick[k];
            double y = next() * ls; int lv = 7;
            for (int k = 2; k < 9; k++) { if (y < pick[k]) { lv = k - 1; break; } y -= pick[k]; }
            return new KfLine { Attr = pick[0], Lv = lv };
        }
        /// <summary>Hàng được dùng cho hệ dòng type: hệ 1 bỏ hàng chỉ nội công, hệ 2 bỏ hàng chỉ ngoại công, hệ 0 giữ hết</summary>
        static bool Ok(int[] r, int type) => type == 0 || r[9] == 0 || r[9] == type;

        /* ---------- Bàn Long Bích (item_billing/panlongbi.lua) ---------- */
        /// <summary>Dùng đổi 35 vàng</summary>
        public const double BL_VANG = 35;
        /// <summary>Số lần dùng mỗi ngày theo cấp: tới cấp 10 một lần, 20 hai, 30 ba, 40 bốn, 50 năm, 60 mười, 70 hai mươi, 75 bốn mươi; từ 76 không giới hạn</summary>
        public static double BlDayMax(double lvl) => lvl <= 10 ? 1 : lvl <= 20 ? 2 : lvl <= 30 ? 3 : lvl <= 40 ? 4 : lvl <= 50 ? 5 : lvl <= 60 ? 10 : lvl <= 70 ? 20 : lvl <= 75 ? 40 : double.PositiveInfinity;
        /// <summary>Khóa c.Mats: ngày và số lần đã dùng Bàn Long Bích trong ngày</summary>
        public const string K_BL_DAY = "ban_long_ngay", K_BL_N = "ban_long_lan";

        /* ---------- Tẩy Tủy Đơn (item_billing/xisuidan.lua) ---------- */
        /// <summary>Dùng trả CHANGE_POINTS điểm của một trong năm tiềm năng gốc về điểm chưa cộng (SetStrength(-5)…)</summary>
        public const double TT_POINTS = 5;

        /* ---------- Nguồn vật liệu ---------- */
        /// <summary>
        /// Đầu mục Thục Sơn rơi Thiên thạch 50% (droprate/npcdroprateshushan013-021.ini: Ninh Nguyệt Tiên Tử, Ninh Nguyệt Sử, Thiên Âm Thích Khách,
        /// Thạch Tinh, Hồ Tinh, Giang Hồ Hỗn Hỗn, Thục Sơn Vượn to, Sát thủ Thiên Âm Giáo, Thiên Âm Giáo Mật thám Đầu Mục; mẫu npcs.txt 2265-2269,
        /// 3080-3083)
        /// </summary>
        public static readonly HashSet<string> TT_MOBS = new HashSet<string> { "jxm_2264", "jxm_2265", "jxm_2266", "jxm_2267", "jxm_2268", "jxm_3079", "jxm_3080", "jxm_3081", "jxm_3082" };
        public const double TT_P = 0.5;
        /// <summary>Tà Tiên Nhân rơi Giám định phù cấp 7 5% (droprate/npcdroprate200.ini mục 18, mẫu npcs.txt 392)</summary>
        public const string PHU_MOB = "jxm_391";
        public const double PHU_P = 0.05;
        /// <summary>Giám định phù cấp 7 bán ở cửa hàng 11 giá 8.500 đồng (0,85 vàng, buysell.txt 12, goods.txt 496); server không NPC nào mở cửa hàng đó, game bày ở thợ rèn [Đ]</summary>
        public const double PHU_VANG = 0.85;
    }
}
