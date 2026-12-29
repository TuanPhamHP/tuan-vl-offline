// Port của src/data/attrs.ts.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    // LinKey: 'patk' | 'matk' | 'hp' | 'pdef' | 'mdef' | 'mp' | 'mpRegen' | 'dodgeR' | 'accR'
    // CurveKey: 'cdr' | 'resGain' | 'haste' | 'speed' | 'crit' | 'ccRes' | 'dotRed' | 'eleRes' | 'healIn' | 'tier2' | 'tier3' | 'drop' | 'luckGold' | 'stone' | 'qual'
    public class AttrDef
    {
        public string Name;
        /// <summary>Tên thuộc tính JX2 mà tiềm năng mang tác dụng (chien-dau-jx2.md); null là tiềm năng riêng của game</summary>
        public string Old;
        /// <summary>Tác dụng chung theo luật JX2 (Chars.CalcStats); tác dụng riêng của từng hệ phái ở Skills.AttrNote</summary>
        public string Desc;
        /// <summary>Partial&lt;Record&lt;LinKey, number&gt;&gt;, char.ts duyệt bằng Object.entries</summary>
        public JsMap<double> Linear;
        /// <summary>Partial&lt;Record&lt;CurveKey, number&gt;&gt;, char.ts duyệt bằng Object.entries</summary>
        public JsMap<double> Curve;
    }

    /// <summary>Trần tổng (CAPS); bản web là object `as const`, chỉ đọc theo tên trường</summary>
    public sealed class CapsDef
    {
        public double Dodge, Crit, Haste, Speed, Cdr, ResGain, CcRes, DotRed, EleRes, HealIn, Tier2, Tier3;
    }

    /// <summary>
    /// Tám loại tiềm năng và cách quy ra chỉ số. Xem docs/thiet-ke/vo-cong.md mục 4.
    /// Phần tuyến tính cộng thẳng theo điểm, không trần. Phần tiệm cận đổi điểm ra phần trăm
    /// bằng trần × điểm / (điểm + K), chỉ tiến sát trần chứ không chạm.
    /// </summary>
    public static class Attrs
    {
        public static readonly string[] ATTR_IDS = { "coluc", "noinang", "thechat", "khihai", "phanxa", "cambien", "ychi", "mayman" };

        /// <summary>Hằng số K chung của mọi đường tiệm cận: chưa trùng sinh đạt khoảng 7% trần, 50 lần trùng sinh khoảng 34%</summary>
        public const double ATTR_K = 2600;
        /// <summary>Dưới cấp này tẩy điểm tiềm năng miễn phí, không giới hạn số lần (chủ dự án 24/12/2026; trước đó chỉ Tân Thủ)</summary>
        public const double FREE_RESET_LVL = 30;

        public static readonly JsMap<AttrDef> ATTRS = new JsMap<AttrDef>
        {
            ["coluc"] = new AttrDef { Name = "Sức Mạnh", Desc = "Tăng ngoại công, thêm chính xác và né tránh", Linear = new JsMap<double> { ["patk"] = 2, ["hp"] = 4, ["pdef"] = 0.5 } },
            ["noinang"] = new AttrDef { Name = "Nội Công", Desc = "Tăng nội công và nội lực, thêm chính xác và né tránh", Linear = new JsMap<double> { ["matk"] = 2, ["mdef"] = 0.5 } },
            ["thechat"] = new AttrDef { Name = "Dẻo Dai", Old = "Gân cốt", Desc = "Tăng sinh lực, ngoại phòng và nội phòng (bằng nhau), thêm chính xác và né tránh", Linear = new JsMap<double> { ["hp"] = 15, ["pdef"] = 1, ["mdef"] = 1 } },
            ["khihai"] = new AttrDef { Name = "Khí Hải", Desc = "Nội lực, hồi nội lực, giảm hồi chiêu", Linear = new JsMap<double> { ["mp"] = 6, ["mpRegen"] = 0.05 }, Curve = new JsMap<double> { ["cdr"] = 0.3, ["resGain"] = 1 } },
            ["phanxa"] = new AttrDef { Name = "Thân Pháp", Desc = "Tăng tốc đánh, thêm chính xác và né tránh", Linear = new JsMap<double> { ["dodgeR"] = 1 }, Curve = new JsMap<double> { ["haste"] = 1, ["speed"] = 0.6 } },
            ["cambien"] = new AttrDef { Name = "Linh Hoạt", Desc = "Tăng bạo kích và tốc đánh, thêm chính xác và né tránh", Linear = new JsMap<double> { ["accR"] = 1 }, Curve = new JsMap<double> { ["crit"] = 0.75 } },
            ["ychi"] = new AttrDef { Name = "Ý Chí", Desc = "Kháng khống chế, kháng ngũ hành, giảm độc, tăng hồi phục nhận được", Curve = new JsMap<double> { ["ccRes"] = 0.7, ["dotRed"] = 0.5, ["eleRes"] = 0.3, ["healIn"] = 0.8 } },
            ["mayman"] = new AttrDef { Name = "May Mắn", Desc = "Lên tầng chiêu, rơi đồ, rơi tiền, rơi linh thạch", Curve = new JsMap<double> { ["tier2"] = 0.35, ["tier3"] = 0.15, ["drop"] = 2, ["luckGold"] = 2, ["stone"] = 1, ["qual"] = 2 } },
        };

        /// <summary>Trần tổng cho mọi nguồn: tiềm năng, trang bị, bị động, bùa tạm thời</summary>
        public static readonly CapsDef CAPS = new CapsDef
        {
            Dodge = 0.75, Crit = 0.8, Haste = 1, Speed = 0.6, Cdr = 0.4, ResGain = 1, CcRes = 0.7, DotRed = 0.5, EleRes = 0.75, HealIn = 0.8, Tier2 = 0.35, Tier3 = 0.15,
        };

        /// <summary>Phần trăm theo đường tiệm cận</summary>
        public static double Curve(double pts, double cap) => pts <= 0 ? 0 : cap * pts / (pts + ATTR_K);
        /// <summary>Điểm chỉ số tương đương một phần trăm nhỏ, để đồ cũ cộng phần trăm thẳng chuyển sang cộng điểm vào cùng đường cong</summary>
        public static double RatingOf(double pct, double cap) => pct * ATTR_K / cap;

        /// <summary>Né tránh đối kháng: điểm né của người bị đánh đối với điểm chính xác của người đánh</summary>
        public const double DODGE_K = 2600;
        public static double DodgeChance(double dodgeR, double accR) => CAPS.Dodge * Math.Max(0, dodgeR) / (Math.Max(0, dodgeR) + Math.Max(0, accR) + DODGE_K);
        public static double MobAcc(double lvl, bool boss) => (boss ? 6 : 2) * lvl;
        public static double MobDodge(double lvl, bool boss) => (boss ? 2 : 1) * lvl;

        /// <summary>Chí mạng gốc, cộng phần tiệm cận của Linh Hoạt thành trần 80%</summary>
        public const double CRIT_BASE = 0.05;
        public const double CRIT_DMG_BASE = 1.6;

        /// <summary>Điểm tiềm năng mỗi cấp theo số lần trùng sinh</summary>
        /// <summary>
        /// Điểm tiềm năng nhận khi lên từng cấp 2…99 theo bảng uplevel.txt của server JX2 (docs/thiet-ke/van-suc.md mục 7, chủ dự án 25/12/2026:
        /// bám sát JX2): cột 0 là 3 + ⌊cấp/10⌋, cột 1…5 là Phục Sinh 1…5 (cho nhiều hơn từ khoảng cấp 66; trùng sinh n của game dùng cột min(n, 5)). Trước bản này
        /// game cho 5 điểm mỗi cấp, cộng 0,5 mỗi lần trùng sinh
        /// </summary>
        static readonly string[] POT_LV_SRC =
        {
            "3,3,3,3,3,3,3,3,4,4,4,4,4,4,4,4,4,4,5,5,5,5,5,5,5,5,5,5,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7,7,7,7,7,8,8,8,8,8,8,8,8,8,8,9,9,9,9,9,9,9,9,9,9,10,10,10,10,10,10,10,10,10,10,11,11,11,11,11,11,11,11,11,11,12,12,12,12,12,12,12,12,12,12",
            "3,3,3,3,3,3,3,3,4,4,4,4,4,4,4,4,4,4,5,5,5,5,5,5,5,5,5,5,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7,7,7,7,7,8,8,8,8,8,8,8,8,8,8,9,9,9,9,9,9,9,9,9,9,10,10,10,10,12,12,12,12,12,12,12,12,12,12,12,14,14,14,14,14,15,15,16,16,16,17,20,23,30,40",
            "3,3,3,3,3,3,3,3,4,4,4,4,4,4,4,4,4,4,5,5,5,5,5,5,5,5,5,5,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7,7,7,7,7,8,8,8,8,8,8,8,8,8,8,9,9,9,9,9,9,9,9,9,9,10,10,10,10,12,12,14,14,14,14,14,16,16,16,16,16,16,16,18,18,18,18,20,20,24,26,28,32,40,62",
            "3,3,3,3,3,3,3,3,4,4,4,4,4,4,4,4,4,4,5,5,5,5,5,5,5,5,5,5,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7,7,7,7,7,8,8,8,8,8,8,8,8,8,8,9,9,9,9,9,9,9,9,9,10,10,10,10,10,12,12,14,14,14,14,14,16,16,16,16,16,16,16,18,18,18,18,20,20,29,36,43,52,65,87",
            "3,3,3,3,3,3,3,3,4,4,4,4,4,4,4,4,4,4,5,5,5,5,5,5,5,5,5,5,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7,7,7,7,7,8,8,8,8,8,8,8,8,8,8,9,9,9,9,9,9,9,9,9,10,10,10,10,10,14,14,16,16,16,16,16,16,18,18,18,18,18,18,20,20,20,20,20,20,33,45,57,69,75,99",
            "3,3,3,3,3,3,3,3,4,4,4,4,4,4,4,4,4,4,5,5,5,5,5,5,5,5,5,5,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7,7,7,7,7,8,8,8,8,8,8,8,8,8,8,9,9,9,9,9,9,9,9,9,10,10,10,10,10,18,18,20,20,20,20,20,20,22,22,22,22,22,22,24,24,24,24,24,24,36,48,60,70,84,100",
        };
        static int[][] potLv;
        /// <summary>Cấp cuối cùng còn nhận điểm tiềm năng (cấp tối đa của server JX2)</summary>
        public const int MAX_POT_LVL = 99;
        /// <summary>
        /// Điểm tiềm năng nhận khi lên cấp lvl với số lần trùng sinh rebirth (cột min(rebirth, 5)). Cấp trên 99 không cho điểm: uplevel.txt dòng cấp 100
        /// bằng 0 và engine không cho lên quá 99 (docs/thiet-ke/tiem-nang.md mục 2, 27/12/2026; trước đó cấp 100–125 cho bằng cấp 99)
        /// </summary>
        public static double PotAt(double lvl, double rebirth)
        {
            if (potLv == null)
            {
                var t = new int[POT_LV_SRC.Length][];
                for (int k = 0; k < t.Length; k++) { var f = POT_LV_SRC[k].Split(','); t[k] = new int[f.Length]; for (int i = 0; i < f.Length; i++) t[k][i] = int.Parse(f[i]); }
                potLv = t;
            }
            int l = (int)Math.Floor(lvl); if (l < 2 || l > MAX_POT_LVL) return 0;
            var col = potLv[(int)Math.Max(0, Math.Min(potLv.Length - 1, rebirth))];
            return col[l - 2];
        }
        /// <summary>
        /// Trần điểm tự phân vào một tiềm năng: JX2 350, sau Phục Sinh 1–5 là 450, 500, 550, 600, 650 (trùng sinh n của game dùng mức Phục Sinh n);
        /// game trùng sinh không giới hạn nên từ lần thứ 6 mỗi lần thêm CAP_TL_STEP, không dừng (chủ dự án chốt 29/12/2026: trùng sinh 10 là 900,
        /// 20 là 1.400)
        /// </summary>
        static readonly double[] ALLOC_CAP = { 350, 450, 500, 550, 600, 650 };
        /// <summary>Từ lần trùng sinh thứ CAP_TL_FROM + 1, mỗi lần trần tự phân và trần tổng mỗi tiềm năng thêm CAP_TL_STEP (chủ dự án chốt 29/12/2026)</summary>
        public const double CAP_TL_FROM = 5, CAP_TL_STEP = 50;
        public static double AllocCap(double rebirth)
        {
            double r = Math.Max(0, Math.Floor(rebirth));
            return r < ALLOC_CAP.Length ? ALLOC_CAP[(int)r] : ALLOC_CAP[ALLOC_CAP.Length - 1] + CAP_TL_STEP * (r - CAP_TL_FROM);
        }
        /// <summary>
        /// Trần tổng mỗi tiềm năng (gốc + tự phân + dòng đồ; phần tự cộng hệ phái ngoài trần như engine): mức của cảnh giới Kinh mạch (999 tới
        /// 2.200, KinhMach.ATTR_CAP) cộng CAP_TL_STEP mỗi lần trùng sinh từ lần thứ 6 (chủ dự án chốt 29/12/2026). KinhMach.AttrCap gọi hàm này
        /// </summary>
        public static double TotalCap(double realmCap, double rebirth) => realmCap + CAP_TL_STEP * Math.Max(0, Math.Floor(rebirth) - CAP_TL_FROM);
        /// <summary>Tiềm năng được tự phân điểm: năm tiềm năng JX2 (Jx2Attrs.POT5). Khí Hải, Ý Chí, May Mắn của game chỉ còn nhận từ dòng đồ</summary>
        public static bool Allocatable(string k) => Array.IndexOf(Jx2Attrs.POT5, k) >= 0;

        /* ---------- Ngũ hành ---------- */
        public static readonly string[] ELEMS = { "kim", "moc", "thuy", "hoa", "tho" };
        public static readonly JsMap<string> ELEM_NAME = new JsMap<string> { ["kim"] = "Kim", ["moc"] = "Mộc", ["thuy"] = "Thủy", ["hoa"] = "Hỏa", ["tho"] = "Thổ", ["vo"] = "Vô" };
        /// <summary>Hệ bên trái khắc hệ bên phải</summary>
        public static readonly JsMap<string> ELEM_BEATS = new JsMap<string> { ["kim"] = "moc", ["moc"] = "tho", ["tho"] = "thuy", ["thuy"] = "hoa", ["hoa"] = "kim", ["vo"] = null };
        public const double ELEM_WIN = 1.25, ELEM_LOSE = 0.8;
        /// <summary>Hệ số sát thương khi hệ `a` đánh vào hệ `b`</summary>
        public static double ElemMul(string a, string b) => ELEM_BEATS[a] == b ? ELEM_WIN : ELEM_BEATS[b] == a ? ELEM_LOSE : 1;
        /// <summary>Kháng gốc mỗi hệ theo cấp, quái có thêm kháng hệ của chính mình</summary>
        public static double BaseRes(double lvl) => Math.Min(0.3, lvl * 0.0012);
        public const double OWN_ELEM_RES = 0.15;
    }
}
