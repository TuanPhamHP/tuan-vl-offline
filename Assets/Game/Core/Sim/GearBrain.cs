// Bộ não đồ (docs/thiet-ke/bo-nao-do/3-thiet-ke.md, chủ dự án giao 29/12/2026): chấm dòng ngẫu nhiên của một món theo nhánh và chế độ
// (luyện công hay PK) bằng trọng số GearBrainData, ra độ hợp 0..1 so với món lý tưởng cùng ô, cấp, số dòng, rồi xếp ba hạng Đúng hệ, Dùng
// tạm, Lệch hệ. Giá Chợ của đồ ngẫu nhiên theo hạng của nhánh hưởng lợi nhất; bot mua bán, sinh đồ, auto của sim so đồ đều hỏi ở đây.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public static class GearBrain
    {
        /// <summary>Chế độ chấm: luyện công, đánh trùm (PVE) hay PK, lôi đài, chiến trường (PVP)</summary>
        public const int PVE = 0, PVP = 1;
        /// <summary>Ba hạng theo checklist định giá (2-ma-tran-he-phai.md mục 3.1)</summary>
        public const int RAC = 0, TAM = 1, VIP = 2;
        public static readonly string[] GRADE_NAME = { "Lệch hệ", "Dùng tạm", "Đúng hệ" };
        /// <summary>
        /// Ngưỡng độ hợp của hạng Dùng tạm, Đúng hệ, đặt theo phân bố của đồ rơi ba dòng cấp 20–80 với nhánh hưởng lợi nhất (GearBrainTests,
        /// 29/12/2026): dưới 0,24 khoảng 40% số món là lệch hệ; từ 0,45 và không dòng chết khoảng 7% là đúng hệ. Món lý tưởng là trần lý thuyết
        /// (mọi dòng ở cấp dòng cao nhất, lăn tối đa) mà đồ rơi hiếm khi chạm, nên ngưỡng thấp hơn mốc 5 và 10 trên 15 của checklist
        /// </summary>
        public const double TAM_AT = 0.24, VIP_AT = 0.45;
        /// <summary>Dòng có tổng trọng số không quá chừng này với nhánh là dòng chết: món có dòng chết không lên được hạng Đúng hệ</summary>
        public const double DEAD_W = 1;
        /// <summary>
        /// Hệ số giá Chợ theo hạng của nhánh hưởng lợi nhất (chủ dự án chốt 29/12/2026: ×0,3, ×1, ×3); trong một hạng giá trượt ±PRICE_SPAN theo
        /// độ hợp để hai món cùng hạng vẫn hơn kém nhau
        /// </summary>
        public static readonly double[] PRICE_K = { 0.3, 1, 3 };
        public const double PRICE_SPAN = 0.2;

        static readonly Dictionary<string, int> COL = MakeCols();
        static Dictionary<string, int> MakeCols()
        {
            var d = new Dictionary<string, int>();
            for (int i = 0; i < GearBrainData.COLS.Length; i++) d[GearBrainData.COLS[i]] = i;
            return d;
        }
        static int[] Row(string branch, int mode)
            => GearBrainData.W.TryGetValue(branch ?? "", out var w) || GearBrainData.W.TryGetValue("", out w) ? w[mode] : null;
        static int At(int[] row, string col) => COL.TryGetValue(col, out var i) ? row[i] : 0;
        /// <summary>Nhánh branch đánh nội công (BranchDef.Dmg); Tân Thủ, nhánh lạ coi là ngoại công</summary>
        static bool NoiOf(string branch)
        {
            if (string.IsNullOrEmpty(branch)) return false;
            foreach (var b in Skills.BRANCHES) if (b.Id == branch) return b.Dmg == "noi";
            return false;
        }

        /// <summary>
        /// Trọng số 0..5 của khóa dòng game với nhánh, chế độ. Khóa không có cột riêng thì quy về cột gần nghĩa [Đ]: kháng một hệ về res1, dòng
        /// kích hoạt giảm phòng về defdown (dòng chỉ giảm ngoại phòng hay chỉ giảm nội phòng, tách từ 29/12/2026: đủ trọng số với nhánh đánh
        /// đúng loại đó, 0 với nhánh đánh loại kia [Đ]), các dòng kích hoạt khác về proc, hút máu theo giảm nửa sát thương bớt một bậc, kinh
        /// nghiệm chỉ khi luyện công, hỗ trợ mật tịch 2, thể lực 1, phần trăm phòng thủ trang bị theo điểm phòng đúng loại
        /// </summary>
        public static double Weight(string branch, int mode, string key)
        {
            var row = Row(branch, mode); if (row == null || key == null) return 0;
            if (COL.TryGetValue(key, out var i)) return row[i];
            switch (key)
            {
                case "res_kim": case "res_moc": case "res_thuy": case "res_hoa": case "res_tho": return At(row, "res1");
                case "pdefEq": return At(row, "pdef");
                case "mdefEq": return At(row, "mdef");
                case "proc_defdown": return At(row, "defdown");
                case "proc_pdefrdown": case "proc_pdefdown": case "proc_pdefptdown": return NoiOf(branch) ? 0 : At(row, "defdown");
                case "proc_mdefrdown": case "proc_mdefdown": case "proc_mdefptdown": return NoiOf(branch) ? At(row, "defdown") : 0;
                case "proc_poison": case "proc_slow": case "proc_atkslow": case "proc_stun": case "proc_root": case "proc_atkdown": return At(row, "proc");
                case "killMp": return At(row, "mpRegP");
                case "healIn": case "potDur": return At(row, "hpRegP");
                case "critD": return At(row, "crit");
                case "allPot8": return At(row, "allPot5");
                case "leech": return Math.Max(0, At(row, "halfDmg") - 1);
                case "xpP": return mode == PVE ? 2 : 0;
                case "bookAdd": return 2;
                case "staminaPt": case "staminaP": case "khihai": case "ychi": case "mayman": return 1;
                default: return 0;
            }
        }

        /* ---------- Trần của một dòng (đệm) ---------- */
        static readonly Dictionary<string, double> hiCache = new Dictionary<string, double>();
        /// <summary>Trị lớn nhất dòng a có thể gieo trên món mẫu t cấp lvl (Jx2Attrs.RangeOf); 0 khi dòng không theo lần lăn</summary>
        static double Hi(Affix a, ItemTpl t, double lvl)
        {
            int cap = Jx2Attrs.CapLevel(lvl);
            // Dòng JX2 dùng trị bảng nên trần chỉ theo mã dòng, số thứ tự hiệu ứng, cấp trần; dòng riêng của game còn theo ô và cấp đồ
            string key = a.J != null ? a.J + "|" + (a.I ?? 0) + "|" + cap : a.K + "|" + t?.Slot + "|" + lvl;
            if (hiCache.TryGetValue(key, out var hi)) return hi;
            hi = Jx2Attrs.RangeOf(a, t, lvl, out _, out var h) && h > 0 ? h : 0;
            hiCache[key] = hi;
            return hi;
        }
        /// <summary>Trị số dòng a theo phần trần của nó (giữ dấu: phần âm của dòng đánh đổi ra số âm); dòng không theo lần lăn tính đủ</summary>
        static double Norm(Affix a, ItemTpl t, double lvl)
        {
            double hi = Hi(a, t, lvl);
            return hi > 0 ? Math.Max(-1.5, Math.Min(1.5, a.V / hi)) : Math.Sign(a.V);
        }

        /// <summary>
        /// Món có dòng ngẫu nhiên kiểu JX2 (gieo theo phẩm chất) để chấm: đồ mẫu JX2 không theo bộ, có ít nhất một dòng mang cấp dòng. Đồ dưỡng
        /// thành (Kim Xà, Hào Hiệp, Thiên Hạ Vô Song…: dòng rút theo bảng dưỡng thành), Văn Sức, ngoại trang, Bát Quái có luật dòng riêng nên không chấm
        /// </summary>
        public static bool HasLines(Item it)
        {
            if (it?.Affix == null || it.T == null || KimXa.IsDt(it) || VanSuc.Is(it) || ThoiTrang.Is(it) || BatQuai.Is(it)) return false;
            var t = Jx2Items.Get(it.T); if (t == null || t.Set != 0 || t.Line != null) return false;
            foreach (var a in it.Affix) if (a.L != null) return true;
            return false;
        }

        /* ---------- Món lý tưởng ---------- */
        static readonly Dictionary<string, double> idealCache = new Dictionary<string, double>();
        static readonly List<AttrRow> poolRows = new List<AttrRow>();
        static readonly List<string> poolOwn = new List<string>();
        /// <summary>
        /// Điểm của món lý tưởng cho nhánh, chế độ: n dòng có điểm cao nhất trong bể dòng mẫu t ở cấp lvl gieo được, không trùng loại, không
        /// trùng nhóm đối nghịch như luật gieo (Jx2Attrs.Roll), mỗi dòng ở trần của nó
        /// </summary>
        public static double Ideal(ItemTpl t, double lvl, int n, double q, string branch, int mode)
        {
            if (t == null || n <= 0) return 0;
            string detail = t.Id.Split('_')[0], key = t.Slot + "|" + detail + "|" + Jx2Attrs.CapLevel(lvl) + "|" + n + "|" + (q >= 1 ? 1 : 0) + "|" + branch + "|" + mode;
            if (idealCache.TryGetValue(key, out var v)) return v;
            Jx2Attrs.RollPool(t, lvl, Math.Max(1, q), poolRows, poolOwn);
            var cand = new List<(string Key, string Group, double S)>();
            foreach (var r in poolRows)
            {
                double s = 0;
                foreach (var a in Jx2Attrs.Line(r, Jx2Attrs.CapLevel(lvl), 1, lvl, 1, true)) s += Math.Sign(a.V) * Weight(branch, mode, a.K);
                cand.Add((Jx2Attrs.KeyOf(r), string.IsNullOrEmpty(r.Group) ? null : r.Group, s));
            }
            foreach (var k in poolOwn) cand.Add((k, null, Weight(branch, mode, k)));
            cand.Sort((a, b) => b.S.CompareTo(a.S));
            var usedKey = new HashSet<string>(); var usedGroup = new HashSet<string>(); v = 0; int got = 0;
            foreach (var c in cand)
            {
                if (got >= n) break;
                if (!usedKey.Add(c.Key ?? "")) continue;
                if (c.Group != null && !usedGroup.Add(c.Group)) continue;
                v += Math.Max(0, c.S); got++;
            }
            idealCache[key] = v;
            return v;
        }

        /* ---------- Chấm một món ---------- */
        /// <summary>Kết quả chấm dòng ngẫu nhiên của một món với một nhánh, chế độ</summary>
        public struct Fit
        {
            /// <summary>Tổng điểm dòng (Σ trọng số × phần trần), số dòng, điểm món lý tưởng</summary>
            public double Score, Ideal; public int Lines;
            /// <summary>Có dòng chết (tổng trọng số của dòng không quá DEAD_W)</summary>
            public bool Dead;
            /// <summary>Độ hợp 0..1 (Score ÷ Ideal)</summary>
            public double Ratio => Ideal > 0 ? Math.Max(0, Math.Min(1, Score / Ideal)) : 0;
            public int Grade => GradeOf(Ratio, Dead);
        }
        public static int GradeOf(double ratio, bool dead) => ratio >= VIP_AT && !dead ? VIP : ratio >= TAM_AT ? TAM : RAC;

        /// <summary>
        /// Chấm dòng ngẫu nhiên của món it (bỏ qua dòng cố định của mẫu) với nhánh branch ("" là Tân Thủ), chế độ mode. Món không có dòng
        /// ngẫu nhiên (HasLines) thì Lines = 0
        /// </summary>
        public static Fit Rate(Item it, string branch, int mode) => Rate(it, it?.Affix, branch, mode);
        /// <summary>Như Rate nhưng chấm danh sách dòng aff đặt trên món it (thử dòng gieo lại mà không gán vào món)</summary>
        public static Fit Rate(Item it, List<Affix> aff, string branch, int mode)
        {
            var f = new Fit();
            if (it?.T == null || aff == null) return f;
            var t = Jx2Items.Get(it.T); if (t == null) return f;
            // Gom hiệu ứng theo dòng: dòng JX2 theo mã dòng J (một dòng tới 3 hiệu ứng), dòng riêng của game theo khóa
            string cur = null; double s = 0, raw = 0;
            for (int i = 0; i <= aff.Count; i++)
            {
                var a = i < aff.Count ? aff[i] : null;
                if (a != null && a.L == null) continue;
                string g = a == null ? null : a.J ?? "own:" + a.K;
                if (cur != null && g != cur)
                {
                    f.Score += s; f.Lines++; if (raw <= DEAD_W) f.Dead = true;
                    s = 0; raw = 0;
                }
                if (a == null) break;
                cur = g;
                double w = Weight(branch, mode, a.K);
                s += w * Norm(a, t, it.Lvl); raw += Math.Sign(a.V) * w;
            }
            f.Ideal = Ideal(t, it.Lvl, f.Lines, it.Q, branch, mode);
            return f;
        }

        /* ---------- Ai mặc được, nhánh hưởng lợi nhất ---------- */
        /// <summary>Nhánh branch (id BranchDef, "" là Tân Thủ) mặc được món mẫu t: đúng hệ phái của mẫu nếu mẫu đòi, vũ khí đúng loại của nhánh</summary>
        public static bool Wears(Item it, ItemTpl t, string branch)
        {
            if (t == null) return false;
            if (string.IsNullOrEmpty(branch))
            {
                if (t.Lvl > Skills.SECT_JOIN_LVL || t.Branch != null) return false;
                return it.Slot != "weapon" || it.WeaponType == null || Skills.SECTS["tanthu"].EntryWeaponTypes.Contains(it.WeaponType);
            }
            if (t.Branch != null && t.Branch != branch) return false;
            if (it.Slot != "weapon" || it.WeaponType == null) return true;
            var b = Skills.BRANCHES.Find(x => x.Id == branch);
            var ts = b?.WeaponTypes ?? (b != null ? Skills.SECTS[b.Sect].EntryWeaponTypes : null);
            return ts == null || ts.Contains(it.WeaponType);
        }

        /// <summary>Kết quả chấm với nhánh hưởng lợi nhất</summary>
        public struct Best { public string Branch; public int Mode; public Fit Fit; }
        /// <summary>
        /// Nhánh mặc được món cho độ hợp cao nhất, xét cả hai chế độ (2-ma-tran-he-phai.md mục 3.2: giá giao dịch là giá của nhánh hưởng lợi
        /// nhất); hạng cao hơn thắng trước, rồi độ hợp
        /// </summary>
        public static Best BestOf(Item it)
        {
            var best = new Best { Branch = null, Mode = PVE };
            var t = it?.T != null ? Jx2Items.Get(it.T) : null; if (t == null || !HasLines(it)) return best;
            bool any = false;
            void Try(string br)
            {
                if (!Wears(it, t, br)) return;
                for (int m = PVE; m <= PVP; m++)
                {
                    var f = Rate(it, br, m);
                    if (!any || f.Grade > best.Fit.Grade || (f.Grade == best.Fit.Grade && f.Ratio > best.Fit.Ratio)) { best = new Best { Branch = br, Mode = m, Fit = f }; any = true; }
                }
            }
            Try("");
            foreach (var b in Skills.BRANCHES) Try(b.Id);
            return best;
        }

        /// <summary>Hệ số giá theo hạng và độ hợp: PRICE_K của hạng, trượt ±PRICE_SPAN theo vị trí của độ hợp trong khoảng của hạng</summary>
        public static double PriceKOf(Fit f)
        {
            double r = f.Ratio, lo, hi; int g = f.Grade;
            if (g == VIP) { lo = VIP_AT; hi = 1; } else if (g == TAM) { lo = TAM_AT; hi = VIP_AT; } else { lo = 0; hi = TAM_AT; }
            double pos = Math.Max(0, Math.Min(1, (r - lo) / (hi - lo)));
            return PRICE_K[g] * (1 - PRICE_SPAN + 2 * PRICE_SPAN * pos);
        }
        /// <summary>Hệ số giá Chợ của món theo nhánh hưởng lợi nhất; 1 khi món không có dòng ngẫu nhiên để chấm (đồ trắng, đồ theo bộ, đồ cũ)</summary>
        public static double PriceK(Item it)
        {
            if (!HasLines(it)) return 1;
            var b = BestOf(it);
            return b.Branch == null ? PRICE_K[RAC] * (1 - PRICE_SPAN) : PriceKOf(b.Fit);
        }

        /* ---------- Auto của sim so đồ ---------- */
        /// <summary>
        /// Khóa dòng mà lực chiến (Chars.Power) không tính: tốc thi triển (Power chỉ tính tốc đánh), xác suất xuất chiêu, kháng, kháng khống chế,
        /// thọ thương, nội lực (khiên nội lực, chiêu tốn nội lực), giảm độc, dòng kích hoạt khi đánh trúng
        /// </summary>
        static readonly HashSet<string> OFF_POWER = new HashSet<string>
        {
            "burst", "tierP", "ccRes", "res", "res_kim", "res_moc", "res_thuy", "res_hoa", "res_tho", "fastRec", "retrRate", "manaCost", "mp", "mpP",
            "mpRegP", "dotRed", "killMp", "manaLeech", "healIn", "potDur", "staminaPt", "staminaP",
        };
        /// <summary>Một điểm bộ não (trọng số 1 ở trần) của dòng lực chiến bỏ qua đáng chừng này phần lực chiến [Đ: dòng tốc thi triển ở trần, trọng số 5, ≈ +10%]</summary>
        public const double POWER_PT = 0.02;
        /// <summary>Điểm bộ não của các dòng lực chiến bỏ qua trên món it (dòng ngẫu nhiên theo phần trần, dòng cố định của mẫu tính đủ) với nhánh, chế độ</summary>
        public static double Extra(Item it, string branch, int mode)
        {
            if (it?.T == null) return 0;
            var t = Jx2Items.Get(it.T); if (t == null) return 0; double s = 0;
            if (it.Affix != null) foreach (var a in it.Affix) if (a.L != null && (OFF_POWER.Contains(a.K) || a.K.StartsWith("proc_", StringComparison.Ordinal))) s += Weight(branch, mode, a.K) * Norm(a, t, it.Lvl);
            foreach (var a in Jx2Attrs.FixedLive(t)) if (a?.K != null && (OFF_POWER.Contains(a.K) || a.K.StartsWith("proc_", StringComparison.Ordinal))) s += Weight(branch, mode, a.K) * Math.Sign(a.V);
            return s;
        }
        /// <summary>
        /// Lực chiến theo bộ não của nhân vật c mặc bộ đồ eq (null là đồ đang mặc): lực chiến Chars.Power nhân (1 + POWER_PT × tổng Extra của các
        /// ô) theo nhánh của c. Auto của sim so đồ bằng số này (chủ dự án chốt 29/12/2026); auto trong game không tự mặc đồ
        /// </summary>
        public static double PowerOf(Char c, JsMap<Item> eq, int mode)
        {
            if (eq == null) eq = c.Equip;
            double ex = 0; foreach (var kv in eq) if (kv.Value != null) ex += Extra(kv.Value, c.Branch ?? "", mode);
            return Chars.Power(Chars.CalcStats(c, eq), c.Lvl, Skills.DmgOf(c.Sect, c.Branch)) * (1 + POWER_PT * Math.Max(0, ex));
        }
        /// <summary>PowerOf khi thay món it vào ô của nó</summary>
        public static double PowerWith(Char c, Item it, int mode)
        {
            var eq = new JsMap<Item>();
            foreach (var kv in c.Equip) eq[kv.Key] = kv.Value;
            eq[Items.EquipSlot(c.Equip, it)] = it;
            return PowerOf(c, eq, mode);
        }

        /* ---------- Bot săn đồ ---------- */
        /// <summary>
        /// Gieo lại dòng ngẫu nhiên của món it thêm n − 1 lần (RNG riêng theo id món và lượt, không đụng RNG nào khác) và giữ bộ dòng có điểm
        /// cao nhất với nhánh, chế độ: bot như người chơi thật đi săn, mua đồ hợp hệ (chủ dự án chốt 29/12/2026, số lần theo hạng). n ≤ 1 hay
        /// món không có dòng ngẫu nhiên thì giữ nguyên
        /// </summary>
        public static void Hunt(Item it, string branch, int mode, int n)
        {
            if (n <= 1 || !HasLines(it)) return;
            var t = Jx2Items.Get(it.T);
            var f0 = Rate(it, branch, mode); double best = f0.Score - (f0.Dead ? 0.5 : 0);
            for (int k = 1; k < n; k++)
            {
                var aff = Jx2Attrs.Roll(t, it.Lvl, it.Q, new Rng(it.Id * 7907 + 101 + k * 104729));
                var f = Rate(it, aff, branch, mode); double s = f.Score - (f.Dead ? 0.5 : 0);
                if (s > best) { best = s; it.Affix = aff; }
            }
        }
    }
}
