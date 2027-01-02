// Port của src/data/attrs.ts.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    // LinKey: 'patk' | 'matk' | 'hp' | 'pdef' | 'mdef' | 'mp' | 'mpRegen' | 'dodgeR' | 'accR'
    // CurveKey: 'cdr' | 'resGain' | 'haste' | 'speed' | 'crit' | 'ccRes' | 'dotRed' | 'eleRes' | 'healIn' | 'tier2' | 'tier3' | 'drop' | 'luckGold' | 'stone' | 'qual'
    //   | 'ccDur' | 'effHit' | 'effDur' | 'resPen' | 'critDRes' | 'mpHealIn' (bốn tiềm năng tự phân mới, docs/thiet-ke/tiem-nang.md mục 9)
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
        /// <summary>Bốn tiềm năng tự phân mới (29/12/2026): rút ngắn hiệu ứng xấu (Ý Chí); tỉ lệ, kéo dài hiệu ứng gây ra, xuyên kháng ngũ hành (Linh Thức); giảm sát thương chí mạng nhận (Thân Ảnh)</summary>
        public double CcDur, EffHit, EffDur, ResPen, CritDRes;
        /// <summary>Tăng hồi phục nội lực nhận được từ thuốc và chiêu (Khí Hải, chủ dự án đổi 29/12/2026 từ hồi phục sinh lực nhận được HealIn)</summary>
        public double MpHealIn;
    }

    /// <summary>
    /// Tám loại tiềm năng và cách quy ra chỉ số. Xem docs/thiet-ke/vo-cong.md mục 4.
    /// Phần tuyến tính cộng thẳng theo điểm, không trần. Phần tiệm cận đổi điểm ra phần trăm
    /// bằng trần × điểm / (điểm + K), chỉ tiến sát trần chứ không chạm.
    /// </summary>
    public static class Attrs
    {
        /// <summary>Mười tiềm năng; Linh Thức, Thân Ảnh thêm cuối (29/12/2026) để chỉ số mảng của tám tiềm năng cũ không đổi</summary>
        public static readonly string[] ATTR_IDS = { "coluc", "noinang", "thechat", "khihai", "phanxa", "cambien", "ychi", "mayman", "linhthuc", "thananh" };
        /// <summary>
        /// Bốn tiềm năng tự phân được ngoài năm tiềm năng JX2 (danh sách chủ dự án chốt 29/12/2026): Khí Hải hồi phục, Ý Chí chống hiệu ứng, Linh Thức
        /// tăng hiệu ứng (khắc Ý Chí), Thân Ảnh né và kháng né. May Mắn không tự phân được vì đụng kinh tế
        /// </summary>
        public static readonly string[] COMBAT4 = { "khihai", "ychi", "linhthuc", "thananh" };
        /// <summary>Số tiềm năng có từ trước 29/12/2026 (đầu ATTR_IDS): dòng "Tất cả thuộc tính" bản Cao chỉ vào tám tiềm năng này</summary>
        public const int OLD8 = 8;
        /// <summary>Mỗi điểm Thân Ảnh cho né tránh bằng THAN_ANH_K điểm Thân Pháp, chính xác bằng THAN_ANH_K điểm Linh Hoạt [Đ, chỉnh được]</summary>
        public const double THAN_ANH_K = 0.5;

        /// <summary>Hằng số K chung của mọi đường tiệm cận: chưa trùng sinh đạt khoảng 7% trần, 50 lần trùng sinh khoảng 34%</summary>
        public const double ATTR_K = 2600;
        /// <summary>Dưới cấp này tẩy điểm tiềm năng miễn phí, không giới hạn số lần (chủ dự án 24/12/2026; trước đó chỉ Tân Thủ)</summary>
        public const double FREE_RESET_LVL = 30;

        public static readonly JsMap<AttrDef> ATTRS = new JsMap<AttrDef>
        {
            ["coluc"] = new AttrDef { Name = "Sức Mạnh", Desc = "Tăng ngoại công, thêm chính xác và né tránh", Linear = new JsMap<double> { ["patk"] = 2, ["hp"] = 4 } },
            ["noinang"] = new AttrDef { Name = "Nội Công", Desc = "Tăng nội công và nội lực, thêm chính xác và né tránh", Linear = new JsMap<double> { ["matk"] = 2 } },
            ["thechat"] = new AttrDef { Name = "Dẻo Dai", Old = "Gân cốt", Desc = "Tăng sinh lực, ngoại phòng và nội phòng (bằng nhau), thêm chính xác và né tránh", Linear = new JsMap<double> { ["hp"] = 15, ["pdef"] = 1, ["mdef"] = 1 } },
            // Bốn tiềm năng tự phân mới (docs/thiet-ke/tiem-nang.md mục 9, chủ dự án chốt 29/12/2026): hiệu ứng phần trăm theo đường cong trần × điểm /
            // (điểm + ATTR_K). Khí Hải bỏ hẳn giảm hồi chiêu (chủ dự án dặn) và tốc tích tài nguyên (không ai đọc); dòng hồi phục nhận được chuyển từ Ý Chí
            // sang thì chủ dự án đổi thành tăng hồi phục NỘI LỰC nhận được (mpHealIn, 29/12/2026), trần 0,8 giữ nguyên; hồi phục sinh lực nhận được (healIn)
            // chỉ còn từ dòng đồ
            ["khihai"] = new AttrDef { Name = "Khí Hải", Desc = "Hồi phục: nội lực, hồi nội lực mỗi giây, tăng hồi phục nội lực nhận được từ thuốc và chiêu", Linear = new JsMap<double> { ["mp"] = 6, ["mpRegen"] = 0.05 }, Curve = new JsMap<double> { ["mpHealIn"] = 0.8 } },
            ["phanxa"] = new AttrDef { Name = "Thân Pháp", Desc = "Tăng tốc đánh, thêm chính xác và né tránh", Linear = new JsMap<double> { ["dodgeR"] = 1 }, Curve = new JsMap<double> { ["haste"] = 1, ["speed"] = 0.6 } },
            ["cambien"] = new AttrDef { Name = "Linh Hoạt", Desc = "Tăng bạo kích và tốc đánh, thêm chính xác và né tránh", Linear = new JsMap<double> { ["accR"] = 1 }, Curve = new JsMap<double> { ["crit"] = 0.75 } },
            ["ychi"] = new AttrDef { Name = "Ý Chí", Desc = "Chống hiệu ứng: kháng khống chế, rút ngắn thời gian dính hiệu ứng xấu, kháng ngũ hành, giảm sát thương độc", Curve = new JsMap<double> { ["ccRes"] = 0.7, ["ccDur"] = 0.5, ["eleRes"] = 0.3, ["dotRed"] = 0.5 } },
            ["mayman"] = new AttrDef { Name = "May Mắn", Desc = "Lên tầng chiêu, rơi đồ, rơi tiền, rơi linh thạch", Curve = new JsMap<double> { ["tier2"] = 0.35, ["tier3"] = 0.15, ["drop"] = 2, ["luckGold"] = 2, ["stone"] = 1, ["qual"] = 2 } },
            // Tên Linh Thức, Thân Ảnh chủ dự án duyệt 29/12/2026. Linh Thức: tỉ lệ gây hiệu ứng nhân vào xác suất của chiêu và trừ thẳng vào
            // kháng khống chế của mục tiêu (cùng trần 70% với Ý Chí), kéo dài hiệu ứng khắc rút ngắn của Ý Chí. Thân Ảnh: né, chính xác tuyến tính
            ["linhthuc"] = new AttrDef { Name = "Linh Thức", Desc = "Tăng hiệu ứng: tăng tỉ lệ gây hiệu ứng của chiêu, khắc thẳng kháng khống chế; kéo dài hiệu ứng gây ra; xuyên kháng ngũ hành của mục tiêu", Curve = new JsMap<double> { ["effHit"] = 0.7, ["effDur"] = 0.5, ["resPen"] = 0.3 } },
            ["thananh"] = new AttrDef { Name = "Thân Ảnh", Desc = "Né và kháng né: né tránh bằng nửa một điểm Thân Pháp, chính xác bằng nửa một điểm Linh Hoạt, giảm sát thương chí mạng phải nhận", Linear = new JsMap<double> { ["dodgeR"] = Jx2Combat.DODGE_PT * THAN_ANH_K, ["accR"] = Jx2Combat.ACC_PT * THAN_ANH_K }, Curve = new JsMap<double> { ["critDRes"] = 0.5 } },
        };

        /// <summary>Trần tổng cho mọi nguồn: tiềm năng, trang bị, bị động, bùa tạm thời</summary>
        public static readonly CapsDef CAPS = new CapsDef
        {
            Dodge = 0.75, Crit = 0.8, Haste = 1, Speed = 0.6, Cdr = 0.4, ResGain = 1, CcRes = 0.7, DotRed = 0.5, EleRes = 0.75, HealIn = 0.8, Tier2 = 0.35, Tier3 = 0.15,
            CcDur = 0.5, EffHit = 0.7, EffDur = 0.5, ResPen = 0.3, CritDRes = 0.5, MpHealIn = 0.8,
        };
        /// <summary>Hệ số thời gian hiệu ứng xấu (Linh Thức người gây kéo dài, Ý Chí người chịu rút ngắn) không dưới mức này</summary>
        public const double DUR_K_MIN = 0.3;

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
        /// <summary>Cấp cuối của bảng uplevel.txt (cấp tối đa của server JX2); cấp trên đó nhận điểm bằng cấp này</summary>
        public const int MAX_POT_LVL = 99;
        /// <summary>
        /// Điểm tiềm năng nhận khi lên cấp lvl với số lần trùng sinh rebirth (cột min(rebirth, 5)). Cấp trên 99 nhận bằng cấp 99 của cùng cột: 12, 40,
        /// 62, 87, 99, 100 điểm mỗi cấp theo số lần trùng sinh 0 tới 5 trở lên (chủ dự án chốt 02/01/2027, docs/thiet-ke/tiem-nang.md mục 2; từ
        /// 27/12/2026 tới đó cấp trên 99 không cho điểm như dòng cấp 100 của uplevel.txt)
        /// </summary>
        public static double PotAt(double lvl, double rebirth)
        {
            if (potLv == null)
            {
                var t = new int[POT_LV_SRC.Length][];
                for (int k = 0; k < t.Length; k++) { var f = POT_LV_SRC[k].Split(','); t[k] = new int[f.Length]; for (int i = 0; i < f.Length; i++) t[k][i] = int.Parse(f[i]); }
                potLv = t;
            }
            int l = (int)Math.Floor(lvl); if (l < 2) return 0; if (l > MAX_POT_LVL) l = MAX_POT_LVL;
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
        /// <summary>Tiềm năng được tự phân điểm: năm tiềm năng JX2 (Jx2Attrs.POT5) và bốn tiềm năng COMBAT4 (chủ dự án chốt 29/12/2026); May Mắn chỉ nhận từ dòng đồ</summary>
        public static bool Allocatable(string k) => Array.IndexOf(Jx2Attrs.POT5, k) >= 0 || Array.IndexOf(COMBAT4, k) >= 0;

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
