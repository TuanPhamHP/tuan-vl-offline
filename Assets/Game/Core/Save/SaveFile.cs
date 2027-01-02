// Port của src/save/save.ts: chuỗi JSON vào, Char ra (và ngược lại). Bỏ localStorage, exportFile (DOM): đọc ghi file do Runtime làm.
// Date.now() của bản web thành tham số `nowMs` (ms UTC) do Runtime truyền vào.
// Migrate chạy trên cây JToken (dữ liệu cũ có trường lạ, sai kiểu), giữ đúng ngữ nghĩa JS của từng bước, rồi mới đổi sang Char.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Save
{
    public class Settings
    {
        public double Music; public double Sfx; public bool Names; public bool LowFx;
        /// <summary>Hiện tên đồ rơi trên đất, màu theo phẩm chất</summary>
        public bool DropNames;
        /// <summary>gfx: 'auto' | 'low' | 'mid' | 'high'</summary>
        public double OfflineHours; public string Gfx; public bool Fps;
        /// <summary>Lề chừa cho thanh trình duyệt trên điện thoại, điểm ảnh; -1 là tự động (padAuto trong ui/dom.ts)</summary>
        public double PadTop; public double PadBottom;
        /// <summary>Độ sáng đồ họa 3D, nhân vào độ phơi sáng của từng map</summary>
        public double Bright;
        /// <summary>Tỉ lệ khung cảnh (máy quay gần xa) so với mức gốc của renderer, từ 0,6; dưới 0,6 là tự động (màn hình cảm ứng gần hơn)</summary>
        public double View;
        /// <summary>Rung màn hình: 0 tắt (kèm tắt hit-stop), 0,5 nhẹ, 1 vừa</summary>
        public double Shake;

        public Settings Clone() => (Settings)MemberwiseClone();
    }

    public static class SaveFile
    {
        /// <summary>Tên thuộc tính cũ trên đồ đổi sang tên tiềm năng mới</summary>
        static readonly JsMap<string> OLD_ATTR = new JsMap<string> { ["sm"] = "coluc", ["nc"] = "noinang", ["gc"] = "thechat", ["ds"] = "cambien", ["tp"] = "phanxa" };
        /// <summary>Thứ tự 13 hồi chương 1 trước bản 7; save cũ đánh số hồi theo danh sách này</summary>
        static readonly string[] MAIN_V6 = { "q1", "q2", "q3", "q3b", "q4", "q5", "q6", "q7", "q8", "q9", "q10", "q11", "q12" };

        /* ---------- Phép JS trên cây JToken ---------- */
        /// <summary>Thuộc tính của một giá trị JS: chỉ object có thuộc tính; còn lại là undefined (null ở đây)</summary>
        static JToken Get(JToken o, string k) => o is JObject j ? j[k] : null;
        /// <summary>x == null của JS: undefined hoặc null</summary>
        static bool Nullish(JToken t) => t == null || t.Type == JTokenType.Null || t.Type == JTokenType.Undefined;
        static bool IsNum(JToken t) => t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float);
        /// <summary>Number(x) của JS cho giá trị JSON; undefined là NaN</summary>
        static double Num(JToken t)
        {
            if (t == null || t.Type == JTokenType.Undefined) return double.NaN;
            switch (t.Type)
            {
                case JTokenType.Null: return 0;
                case JTokenType.Integer: case JTokenType.Float: return t.Value<double>();
                case JTokenType.Boolean: return t.Value<bool>() ? 1 : 0;
                case JTokenType.String:
                    {
                        var s = t.Value<string>().Trim();
                        if (s.Length == 0) return 0;
                        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : double.NaN;
                    }
                default: return double.NaN;
            }
        }
        static bool IsStr(JToken t, string s) => t != null && t.Type == JTokenType.String && t.Value<string>() == s;
        static bool Truthy(JToken t)
        {
            if (Nullish(t)) return false;
            switch (t.Type)
            {
                case JTokenType.Boolean: return t.Value<bool>();
                case JTokenType.Integer: case JTokenType.Float: { double v = t.Value<double>(); return v != 0 && !double.IsNaN(v); }
                case JTokenType.String: return t.Value<string>().Length > 0;
                default: return true;
            }
        }
        /// <summary>String(x) dùng làm khóa: chuỗi giữ nguyên, số theo Js.Num</summary>
        static string KeyOf(JToken t)
        {
            if (t == null) return "undefined";
            switch (t.Type)
            {
                case JTokenType.String: return t.Value<string>();
                case JTokenType.Integer: case JTokenType.Float: return Js.Num(t.Value<double>());
                case JTokenType.Boolean: return t.Value<bool>() ? "true" : "false";
                case JTokenType.Null: return "null";
                default: return "[object Object]";
            }
        }
        static JToken NumTok(double x) => new JValue(x);
        /// <summary>Object.values(x) cho giá trị JS; null, undefined thì ném lỗi như JS</summary>
        static List<JToken> Values(JToken x)
        {
            if (Nullish(x)) throw new InvalidOperationException("Object.values(null)");
            var r = new List<JToken>();
            if (x is JObject o) foreach (var p in o.Properties()) r.Add(p.Value);
            else if (x is JArray a) foreach (var e in a) r.Add(e);
            else if (x.Type == JTokenType.String) foreach (var ch in x.Value<string>()) r.Add(new JValue(ch.ToString()));
            return r;
        }
        /// <summary>[...x]: chỉ mảng và chuỗi lặp được, còn lại ném lỗi như JS</summary>
        static List<JToken> Spread(JToken x)
        {
            if (x is JArray a) return new List<JToken>(a);
            if (x != null && x.Type == JTokenType.String) return Values(x);
            throw new InvalidOperationException("không lặp được");
        }
        /// <summary>Số phẩm cấp mỗi loại bình của hệ thuốc cũ (save bản 5 tới 27): sáu phẩm cấp sinh lực, nội lực</summary>
        const int OLD_POT_TIERS = 6;
        static JArray PotRowTok(int t, JToken n)
        {
            var a = new JArray();
            for (int i = 0; i < OLD_POT_TIERS; i++) a.Add(i == t ? (n == null ? (JToken)new JValue(0.0) : n.DeepClone()) : new JValue(0.0));
            return a;
        }

        /// <summary>
        /// Bản 1 lên bản 2: tiền "bạc" cũ đổi 1:1 sang Đồng; tiềm năng cũ bỏ, trả lại đủ điểm theo công thức mới;
        /// đồ cũ đổi tên dòng thuộc tính và nhận độ bền đầy; thêm linh thạch, trùng sinh, vật phẩm xếp chồng, đồng hồ giờ thật.
        /// </summary>
        static void V1to2(JObject c, double nowMs)
        {
            var gold = c["gold"];
            c["money"] = Nullish(gold) ? new JValue(0.0) : gold.DeepClone(); c.Remove("gold");
            c["lsK"] = 0.0; c["lsT"] = 0.0; c["rebirth"] = 0.0; c["mats"] = new JObject();
            var attr = new JObject(); foreach (var k in Attrs.ATTR_IDS) attr[k] = 0.0;
            c["attr"] = attr; c["attrPts"] = Chars.TotalPotential(Num(c["lvl"]), 0);
            var all = Spread(c["bag"]); all.AddRange(Values(c["equip"]));
            foreach (var it in all)
            {
                if (!Truthy(it)) continue;
                var affix = Get(it, "affix");
                foreach (var f in Spread(affix))
                {
                    if (Nullish(f)) throw new InvalidOperationException("f.k của null");
                    if (f is JObject fo) { var k = fo["k"]; var nk = OLD_ATTR[KeyOf(k)]; if (nk != null) fo["k"] = nk; }
                }
                if (it is JObject io) { double dm = Items.DUR_MAX(Num(io["q"])); io["durMax"] = dm; io["dur"] = dm; }
            }
            c["epoch"] = nowMs; c["daily"] = new JObject { ["day"] = 0.0, ["deaths"] = 0.0, ["tk"] = 0.0 };
            c["v"] = 2.0;
        }

        /// <summary>Bản 7: chương 1 từ 13 lên 26 hồi; hồi mới chen vào trước hồi xa nhất đã làm thì coi như đã xong, không bắt quay lại</summary>
        static void V6to7(JObject c)
        {
            if (!(c["qdone"] is JArray qdone)) throw new InvalidOperationException("qdone không phải mảng");
            var quests = c["quests"]; if (Nullish(quests)) throw new InvalidOperationException("quests null");
            bool done(string id) { foreach (var x in qdone) if (IsStr(x, id)) return true; return false; }
            bool on(string id) => Truthy(Get(quests, id));
            var MAIN = Quests.MAIN;
            int far = -1;
            for (int i = 0; i < MAIN.Count; i++) if (done(MAIN[i].Id) || on(MAIN[i].Id)) far = i;
            // Chưa làm hồi nào thì không có gì để đánh dấu (bản web dùng MAIN.slice(0, -1) nên coi như xong 25 hồi, đã sửa 18/12/2026)
            int end = far < 0 ? 0 : far;
            for (int i = 0; i < end; i++) { var id = MAIN[i].Id; if (!done(id) && !on(id)) qdone.Add(id); }
            var list = new List<JToken>(qdone);
            int idx(JToken t) { for (int i = 0; i < MAIN.Count; i++) if (IsStr(t, MAIN[i].Id)) return i; return -1; }
            Js.Sort(list, (a, b) => idx(a) - idx(b));
            qdone.RemoveAll(); foreach (var t in list) qdone.Add(t);
            c["v"] = 7.0;
        }

        /// <summary>
        /// Tên vũ khí cũ (SECTS[*].weapon lúc save bản 7) đứng cuối tên món, ứng với loại vũ khí. Bảng cố định, không đọc lại SECTS,
        /// để đổi tên hiển thị sau này không làm hỏng migrate. Tên dài đứng trước: "Thô Đoản Côn" phải ra short_staff, không ra staff.
        /// </summary>
        static readonly List<(string, string)> OLD_WEAPON = SortOldWeapon();
        static List<(string, string)> SortOldWeapon()
        {
            var a = new List<(string, string)> { ("Đoản Côn", "short_staff"), ("Phất trần", "whisk"), ("Cổ đao", "gu_blade"), ("Kiếm", "sword"), ("Côn", "staff"), ("Nỏ", "crossbow") };
            Js.Sort(a, (x, y) => y.Item1.Length - x.Item1.Length);
            return a;
        }
        /// <summary>Loại vũ khí đọc từ tên món; tên không phải chuỗi hoặc không đọc ra thì null</summary>
        static string WeaponTypeOfName(JToken name)
        {
            if (name == null || name.Type != JTokenType.String) return null;
            var n = name.Value<string>().ToLowerInvariant();
            foreach (var (w, t) in OLD_WEAPON) { var l = w.ToLowerInvariant(); if (n == l || n.EndsWith(" " + l, StringComparison.Ordinal)) return t; }
            return null;
        }
        /// <summary>
        /// Bản 8: vũ khí mang loại vũ khí (docs/thiet-ke/trang-bi.md mục 12). Chỉ gán khi đọc được tên vũ khí; tên lạ thì để trống,
        /// không đoán theo phái. Món đã có loại và món không phải vũ khí giữ nguyên. Dữ liệu dị dạng không được làm hỏng cả save.
        /// </summary>
        static void V7to8(JObject c)
        {
            void fill(JToken it)
            {
                if (!IsStr(Get(it, "slot"), "weapon") || Truthy(Get(it, "weaponType"))) return;
                var t = WeaponTypeOfName(Get(it, "name")); if (t != null) ((JObject)it)["weaponType"] = t;
            }
            var eq = c["equip"]; foreach (var it in Values(Nullish(eq) ? new JObject() : eq)) fill(it);
            if (c["bag"] is JArray bag) foreach (var it in bag) fill(it);
            c["v"] = 8.0;
        }

        /// <summary>
        /// Bản 11: các bộ chiêu của cụm chiêu trên màn hình (Hotbar.Sets, Set). Save cũ: các chiêu chủ động đã học (trừ đòn thường, là
        /// chiêu đầu của bộ chiêu đang dùng) xếp lần lượt vào bộ đầu rồi các bộ sau; dữ liệu dị dạng thì để trống, không ném lỗi.
        /// </summary>
        static void V10to11(JObject c)
        {
            if (!(c["hotbar"] is JObject hb)) { hb = new JObject { ["l"] = "", ["r"] = "", ["keys"] = new JObject() }; c["hotbar"] = hb; }
            var ids = new List<string>();
            try
            {
                var sect = KeyOf(c["sect"]); var branch = c["branch"] is JValue bv && bv.Type == JTokenType.String ? (string)bv : "";
                if (sect != null && Skills.SECTS.Has(sect) && c["skills"] is JObject sk)
                {
                    var list = Skills.Of(sect, branch);
                    for (int i = 1; i < list.Count; i++)
                        if (list[i].Kind != "passive" && Num(sk[list[i].Id]) > 0) ids.Add(list[i].Id);
                }
            }
            catch (Exception) { ids.Clear(); }
            var sets = new JArray(); int n = 0;
            for (int i = 0; i < Chars.BAR_SETS; i++) { var l = new JArray(); for (int j = 0; j < Chars.BAR_SLOTS; j++) l.Add(n < ids.Count ? ids[n++] : ""); sets.Add(l); }
            hb["sets"] = sets; hb["set"] = 0.0;
            c["v"] = 11.0;
        }

        /// <summary>
        /// Bản 12: nhiệm vụ sư môn (nhiem-vu-v2.md mục 6). Save cũ bắt đầu trống: không điểm, không việc đang làm, bộ đếm ngày và chuỗi bằng 0.
        /// </summary>
        /// <summary>Bản 13: danh vọng, công trạng, phe; điểm sư môn tách tích lũy (pts) và tiêu được (spend, bằng pts vì trước đó chưa có chỗ tiêu)</summary>
        static void V12to13(JObject c)
        {
            c["fame"] = 0.0; c["merit"] = 0.0; c["meritSpend"] = 0.0; c["side"] = "";
            if (c["sumon"] is JObject s) { var p = s["pts"]; s["spend"] = p != null && (p.Type == JTokenType.Integer || p.Type == JTokenType.Float) ? p.DeepClone() : 0.0; }
            c["v"] = 13.0;
        }
        /// <summary>Bản 14: danh sách cây đang trồng</summary>
        static void V13to14(JObject c) { c["plants"] = new JArray(); c["v"] = 14.0; }
        /// <summary>
        /// Bản 15: Thiếu Lâm chia nhánh (Võ Tông, thieu-lam.md mục 6). Nhân vật Thiếu Lâm chưa có nhánh bỏ bộ chiêu côn cũ (chiêu không
        /// còn trong bảng chiêu) và nhận lại số điểm võ công đã cộng vào chúng (trừ tầng 1 của đòn thường vốn miễn phí); nhánh để rỗng,
        /// lần vào game kế tiếp chọn nhánh miễn phí. Phái khác không đổi.
        /// </summary>
        static void V14to15(JObject c)
        {
            if (KeyOf(c["sect"]) == "thieulam" && c["skills"] is JObject sk)
            {
                double back = 0;
                foreach (var p in new List<JProperty>(sk.Properties()))
                {
                    if (Skills.SKILL.Has(p.Name)) continue;
                    double lv = p.Value != null && (p.Value.Type == JTokenType.Integer || p.Value.Type == JTokenType.Float) ? Num(p.Value) : 0;
                    if (lv > 0 && !double.IsNaN(lv) && !double.IsInfinity(lv)) back += lv;
                    sk.Remove(p.Name);
                }
                back = Math.Max(0, back - 1); var sp = c["skillPts"]; double cur = sp != null && (sp.Type == JTokenType.Integer || sp.Type == JTokenType.Float) ? Num(sp) : 0;
                if (back > 0) c["skillPts"] = (double.IsNaN(cur) ? 0 : cur) + back;
                if (!(c["branch"] is JValue b) || b.Type != JTokenType.String || Skills.Branch("thieulam", (string)b) == null) c["branch"] = "";
            }
            c["v"] = 15.0;
        }
        /// <summary>
        /// Bản 16: thú cưỡi (ô thú cưỡi, đang cưỡi hay không). Chỉ thêm trường trống; ngựa thưởng của Dương Gia do Game tự cấp lúc nạp
        /// (Game.GrantMounts), nên bước này không phụ thuộc phái và ghép được với bước migrate khác cùng bản.
        /// </summary>
        static void V15to16(JObject c) { AddMounts(c); c["v"] = 16.0; }
        /// <summary>Bản 18: rương ở Thủ khố (Data/BoxRules) rỗng, mở sẵn số trang mặc định, chưa gửi tiền</summary>
        static void V17to18(JObject c) { c["box"] = new JArray(); c["boxPages"] = (double)BoxRules.PAGES0; c["boxMoney"] = 0.0; c["v"] = 18.0; }
        /// <summary>
        /// Bản 19 (dòng thuộc tính kiểu JX2, đợt 7a): xóa toàn bộ đồ đang có (đang mặc, túi đồ, rương Thủ khố) theo lựa chọn của chủ dự án ở
        /// trang "Duyệt thuộc tính đồ JX2" 22/12/2026; tiền, tiền gửi, số trang rương giữ nguyên
        /// </summary>
        static void V18to19(JObject c) { c["equip"] = new JObject(); c["bag"] = new JArray(); c["box"] = new JArray(); c["v"] = 19.0; }
        /// <summary>
        /// Bản 20 (Mật Tịch JX2, trang duyệt "Duyệt Mật Tịch JX2"): thêm sách, ô Mật tịch, tu vi, giờ nhân sâm, luyện kỹ. Yếu quyết và
        /// Tử Tiêu Kiếm Phổ cũ trong Mats đổi sang đồ JX2 lúc dựng Game (Game.ToJx2Books), vì cần bảng JX2 và RNG của mật tịch
        /// </summary>
        static void V19to20(JObject c) { AddBooks(c); c["v"] = 20.0; }
        /// <summary>Bản 21 (Tàng Kiếm Sơn Trang ải 2, 3): đếm lượt vào Tàng Kiếm trong ngày, bắt đầu từ 0</summary>
        static void V20to21(JObject c) { if (c["daily"] is JObject d) d["tk"] = 0.0; c["v"] = 21.0; }
        /// <summary>
        /// Bản 22 (nền chiến đấu JX2, docs/thiet-ke/chien-dau-jx2.md): món thêm chỉ số gốc riêng PMin, PMax, MMin, MMax, PDef, MDef. Cần bảng
        /// mẫu JX2 nên gieo lúc dựng Game (Game.ToJx2Base); ở đây chỉ đổi số bản
        /// </summary>
        static void V21to22(JObject c) { c["v"] = 22.0; }
        /// <summary>Bản 23 (giang hồ 100 bot, docs/thiet-ke/giang-ho.md): thêm hồ sơ bot; save cũ để trống, Game dựng dàn bot lúc bật giang hồ</summary>
        static void V22to23(JObject c) { c["v"] = 23.0; }
        /// <summary>Bản 24 (Thương Hải Châu, docs/thiet-ke/thuong-hai-chau.md): 7 ô châu và Tráp, save cũ để trống</summary>
        static void V23to24(JObject c) { c["pearls"] = new JObject(); c["pearlBag"] = new JArray(); c["v"] = 24.0; }
        /// <summary>Bản 25 thêm thể lực đang có (Char.Stamina); save cũ chưa có thì đầy</summary>
        static void V24to25(JObject c) { c.Remove("stamina"); c["v"] = 25.0; }
        /// <summary>Bản 26: Chân Võ Mật Tịch (Data/ChanVo.cs). Sách cũ chưa thăng hoa (không có Book.Cv), lịch luyện bằng 0, chưa có Kỷ Yếu</summary>
        static void V25to26(JObject c) { c["lichLuyen"] = 0.0; c["kyYeu"] = new JArray(); c["v"] = 26.0; }
        /// <summary>
        /// Bản 27: rương Thủ khố cất được vật phẩm xếp chồng (theo khóa c.Mats, giữ phần khóa) và bình thuốc (Game.Box.cs). Rương cũ giữ
        /// nguyên trang bị, tiền gửi, số trang; hai phần mới để trống
        /// </summary>
        static void V26to27(JObject c) { c["boxMats"] = new JObject(); c["boxPots"] = new JObject { ["hp"] = PotRowTok(0, null), ["mp"] = PotRowTok(0, null) }; c["v"] = 27.0; }
        /// <summary>Bản 29: Phúc Lợi, mục Tiêu Linh Thạch (Char.Tlt). Save cũ chưa tiêu gì ở Ngự Các: hai bộ đếm và các mốc đã nhận bắt đầu từ 0</summary>
        static void V28to29(JObject c) { c["tlt"] = NewTlt(); c["v"] = 29.0; }
        static JObject NewTlt() => new JObject { ["day"] = 0.0, ["month"] = 0.0, ["daySpent"] = 0.0, ["monthSpent"] = 0.0, ["dayClaim"] = 0.0, ["monthClaim"] = 0.0 };
        /// <summary>Tiêu Linh Thạch (bản 29): không phải object thì về 0; từng số dị dạng, âm hay không hữu hạn về 0, bit mốc lấy phần nguyên</summary>
        static void FixTlt(JObject c)
        {
            if (!(c["tlt"] is JObject t)) { c["tlt"] = NewTlt(); return; }
            foreach (var k in new[] { "day", "month", "daySpent", "monthSpent", "dayClaim", "monthClaim" })
            {
                double v = IsNum(t[k]) ? t[k].Value<double>() : 0;
                t[k] = double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0 : k.EndsWith("Claim") ? Math.Floor(v) : v;
            }
        }
        /// <summary>
        /// Bản 28: thay hệ thuốc sáu phẩm cấp bằng thuốc JX2 (chủ dự án chốt 29/12/2026, docs/thiet-ke/kinh-te.md mục 3.1). Bình cũ giữ số
        /// bình, đổi theo bậc: bậc 0 tới 4 thành cấp 1 tới 5 cùng dòng (sinh lực, nội lực), bậc 5 của cả hai loại thành Cửu Chuyển Hoàn Hồn
        /// Đan; thêm dòng cả hai rỗng. Làm cho cả hành trang (pots) lẫn rương Thủ khố (boxPots)
        /// </summary>
        static void V27to28(JObject c)
        {
            foreach (var key in new[] { "pots", "boxPots" })
            {
                var op = c[key] as JObject; var np = new JObject(); double cc = 0;
                foreach (var k in new[] { "hp", "mp" })
                {
                    var src = op?[k] as JArray; var a = new JArray();
                    for (int i = 0; i < OLD_POT_TIERS; i++)
                    {
                        double v = src != null && i < src.Count && IsNum(src[i]) ? src[i].Value<double>() : 0;
                        v = double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0 : Math.Floor(v);
                        if (i < Economy.POT_TIERS) a.Add(v); else cc += v;
                    }
                    np[k] = a;
                }
                np["hm"] = PotRowNew("hm"); var ccRow = PotRowNew("cc"); ccRow[0] = cc; np["cc"] = ccRow;
                c[key] = np;
            }
            c["v"] = 28.0;
        }
        /// <summary>Bản 29 lên 30: thêm hàng ô phím tắt vật phẩm (Char.ItemBar, Data/OVatPham.cs), mọi ô trống</summary>
        static void V29to30(JObject c)
        {
            var a = new JArray(); for (int i = 0; i < OVatPham.N; i++) a.Add("");
            c["itemBar"] = a; c["v"] = 30.0;
        }
        /// <summary>
        /// Bản 30 lên 31 (chủ dự án chốt 29/12/2026: phím 1 tới 8 chỉ còn cho hàng ô, ô 1, ô 2 mặc định là thuốc nhanh sinh lực, nội lực như hai
        /// nút thuốc cũ): thuốc nhanh chưa có ở ô nào mà ô mặc định của nó còn trống thì đặt vào (OVatPham.AddDefaults)
        /// </summary>
        static void V30to31(JObject c)
        {
            FixItemBar(c);
            var bar = new List<string>(); foreach (var t in (JArray)c["itemBar"]) bar.Add(t.Value<string>());
            OVatPham.AddDefaults(bar);
            c["itemBar"] = new JArray(bar.ToArray()); c["v"] = 31.0;
        }
        /// <summary>
        /// Bản 31 lên 32 (ủy thác luyện mật tịch, chủ dự án chốt 29/12/2026): thêm Char.MedOn, MedCv ghi cuốn và tầng Chân Võ đang tọa thiền lúc
        /// ghi save; save cũ không ghi trạng thái ngồi nên coi như không ngồi
        /// </summary>
        static void V31to32(JObject c)
        {
            c["medOn"] = 0.0; c["medCv"] = 0.0; c["v"] = 32.0;
        }
        /// <summary>
        /// Bản 32 lên 33 (chủ dự án chốt 29/12/2026): ô bộ chiêu giữ được vật phẩm, trang bị, thú cưỡi dạng "o:&lt;khóa&gt;" (Game.OBoChieu.cs), hàng ô
        /// vật phẩm giữ được trang bị "tb:&lt;id món&gt;" và thú cưỡi "ngua:&lt;id&gt;". Save cũ chỉ có chiêu nên bộ chiêu giữ nguyên; chỉ sửa hình dạng
        /// (FixBarSets) để bản cũ của game không đọc nhầm ô vật phẩm thành ô trống rồi xếp chiêu đè lên
        /// </summary>
        static void V32to33(JObject c)
        {
            FixBarSets(c); c["v"] = 33.0;
        }
        /// <summary>
        /// Bản 33 lên 34 (Nga Mi buff, chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): thêm Char.NgaMi, nhân vật Nga Mi Phật gia đi
        /// kèm. Save cũ chưa có nên để trống (Game tạo khi người chơi đặt tên ở tab Nga Mi); FixNgaMi dọn dữ liệu dị dạng mỗi lần nạp
        /// </summary>
        static void V33to34(JObject c)
        {
            c.Remove("ngaMi"); c["v"] = 34.0;
        }
        /// <summary>
        /// Nhân vật Nga Mi (bản 34): không phải object, cấp không phải số hay sai phái thì bỏ (người chơi tạo lại ở tab Nga Mi); còn lại sửa phần
        /// dị dạng, không ném lỗi: nhánh, giới tính đúng Nga Mi Phật gia; equip, attr, skills, mats là object, ô đồ chỉ giữ món là object; Nga Mi
        /// không có túi riêng nên bag rỗng; cấp kẹp 1 tới World.LEVEL_MAX; số âm, NaN về 0; attr đủ khóa ATTR_IDS (CalcStats đọc khóa thiếu ra
        /// NaN); bỏ Nga Mi lồng trong Nga Mi
        /// </summary>
        static void FixNgaMi(JObject c)
        {
            if (c["ngaMi"] == null) return;
            if (!(c["ngaMi"] is JObject n) || !IsNum(n["lvl"]) || n["sect"] == null || n["sect"].Type != JTokenType.String || n["sect"].Value<string>() != NgaMi.SECT) { c.Remove("ngaMi"); return; }
            n.Remove("ngaMi");
            n["branch"] = NgaMi.BRANCH; n["gender"] = NgaMi.GENDER; n["v"] = Chars.SAVE_V;
            if (n["name"] == null || n["name"].Type != JTokenType.String || n["name"].Value<string>().Trim().Length == 0) n["name"] = "Nga Mi";
            foreach (var k in new[] { "equip", "attr", "skills", "mats" }) if (!(n[k] is JObject)) n[k] = new JObject();
            foreach (var pe in new List<JProperty>(((JObject)n["equip"]).Properties())) if (!(pe.Value is JObject)) pe.Remove();
            n["bag"] = new JArray();
            double Clean(JToken t) { double v = IsNum(t) ? t.Value<double>() : 0; return double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0 : v; }
            n["lvl"] = Math.Max(1, Math.Min(World.LEVEL_MAX, Math.Floor(Clean(n["lvl"]))));
            foreach (var k in new[] { "xp", "attrPts", "rebirth", "nextId" }) n[k] = Clean(n[k]);
            var attr = (JObject)n["attr"]; var fa = new JObject(); foreach (var k in Attrs.ATTR_IDS) fa[k] = Clean(attr[k]); n["attr"] = fa;
            var sk = (JObject)n["skills"]; var fs = new JObject(); foreach (var ps in sk.Properties()) { double v = Clean(ps.Value); if (v > 0) fs[ps.Name] = v; } n["skills"] = fs;
            var mt = (JObject)n["mats"]; foreach (var pm in new List<JProperty>(mt.Properties())) if (!IsNum(pm.Value)) pm.Remove();
        }
        /// <summary>
        /// Ô bộ chiêu: phần tử không phải chuỗi thành ô trống; ô vật phẩm "o:&lt;khóa&gt;" giữ khóa lạ (OVatPham.Known sai) thì trống, một khóa chỉ giữ ở ô
        /// đầu tiên của mỗi bộ. Id chiêu giữ nguyên (Game.BarSkill tự bỏ chiêu không còn dùng được)
        /// </summary>
        static void FixBarSets(JObject c)
        {
            if (!(c["hotbar"] is JObject hb) || !(hb["sets"] is JArray sets)) return;
            foreach (var set in sets)
            {
                if (!(set is JArray row)) continue;
                var seen = new HashSet<string>();
                for (int i = 0; i < row.Count; i++)
                {
                    string v = row[i] != null && row[i].Type == JTokenType.String ? row[i].Value<string>() : "";
                    if (OVatPham.IsBar(v, out var key) && (!OVatPham.Known(key) || !seen.Add(key))) v = "";
                    row[i] = v;
                }
            }
        }
        /// <summary>
        /// Hàng ô phím tắt vật phẩm: không phải mảng thì đủ ô trống; đúng OVatPham.N ô (thừa thì cắt, thiếu thì bù ô trống); ô không phải chuỗi hay
        /// giữ khóa lạ (bình không có trong bảng thuốc, món không có thẻ) thì trống; một khóa chỉ giữ ở ô đầu tiên
        /// </summary>
        static void FixItemBar(JObject c)
        {
            var src = c["itemBar"] as JArray; var a = new JArray(); var seen = new HashSet<string>();
            for (int i = 0; i < OVatPham.N; i++)
            {
                var t = src != null && i < src.Count ? src[i] : null;
                string k = t != null && t.Type == JTokenType.String ? t.Value<string>() : "";
                if (!OVatPham.Known(k) || !seen.Add(k)) k = "";
                a.Add(k);
            }
            c["itemBar"] = a;
        }
        static JArray PotRowNew(string k) { var a = new JArray(); for (int i = 0; i < Math.Max(1, Economy.PotTiers(k)); i++) a.Add(0.0); return a; }
        /// <summary>
        /// Bình thuốc trong hành trang (pots) hay rương (boxPots, Game.BoxPots.cs) của save bản 28: đủ bốn dòng Economy.POT_KINDS, mỗi dòng đủ
        /// số cấp, số nguyên không âm; dị dạng về 0
        /// </summary>
        static void FixPots(JObject c, string key)
        {
            var bp = new JObject(); var op = c[key] as JObject;
            foreach (var k in Economy.POT_KINDS)
            {
                var src = op?[k] as JArray; var a = new JArray();
                for (int i = 0; i < Math.Max(1, Economy.PotTiers(k)); i++) { double v = src != null && i < src.Count && IsNum(src[i]) ? src[i].Value<double>() : 0; a.Add(double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0.0 : Math.Floor(v)); }
                bp[k] = a;
            }
            c[key] = bp;
        }
        /// <summary>
        /// Chân Võ trên một cuốn (bản 26): không phải object, AppendixID lạ, cấp tám tầng không phải mảng 8 số thì bỏ (cuốn thành chưa thăng hoa);
        /// cấp kẹp vào khoảng của tầng, bộ đếm trượt thiếu hay dị dạng về 0, tầng đang nạp lạ về 0
        /// </summary>
        static void FixCv(JObject o)
        {
            if (Nullish(o["cv"])) { o.Remove("cv"); return; }
            var cv = o["cv"] as JObject; var app = cv == null || !IsNum(cv["app"]) ? null : LacKiem.Data.ChanVoData.App((int)cv["app"].Value<double>());
            bool eight(JToken x) { if (!(x is JArray a) || a.Count != LacKiem.Data.ChanVoData.LAYERS) return false; foreach (var v in a) if (!IsNum(v)) return false; return true; }
            if (app == null || !eight(cv["l"])) { o.Remove("cv"); return; }
            var l = (JArray)cv["l"];
            for (int i = 0; i < l.Count; i++) { double v = l[i].Value<double>(); l[i] = double.IsNaN(v) || v <= 0 ? 0.0 : Math.Min(app.L[i].Hi, Math.Floor(v)); }
            var f = new JArray(); var of = cv["f"] as JArray;
            for (int i = 0; i < LacKiem.Data.ChanVoData.TRAIN; i++) { double v = of != null && i < of.Count && IsNum(of[i]) ? of[i].Value<double>() : 0; f.Add(double.IsNaN(v) || v < 0 ? 0.0 : Math.Floor(v)); }
            cv["f"] = f;
            if (!IsNum(cv["route"])) cv["route"] = (double)app.Route;
            { double v = IsNum(cv["layer"]) ? cv["layer"].Value<double>() : 0; cv["layer"] = v >= 1 && v <= LacKiem.Data.ChanVoData.TRAIN ? Math.Floor(v) : 0.0; }
            { double v = IsNum(cv["pts"]) ? cv["pts"].Value<double>() : 0; cv["pts"] = double.IsNaN(v) || v < 0 ? 0.0 : Math.Floor(v); }
        }
        /// <summary>Hồ sơ giang hồ dị dạng thì bỏ cả (Game dựng lại); bỏ bot thiếu id hay số không hợp lệ, bot trùng id giữ cái đầu</summary>
        /// <summary>
        /// PK dị dạng thì bỏ (Game dựng lại ở Luyện công); bỏ cừu nhân không phải chuỗi. Chế độ "chien" của bản trước luật JX2 (24/12/2026) đổi
        /// thành Chiến đấu 1, chế độ lạ về Luyện công; điểm PK kẹp 0..PK_MAX (trước đây không có trần)
        /// </summary>
        static void FixPk(JObject c)
        {
            if (Nullish(c["pk"])) { c.Remove("pk"); return; }
            if (!(c["pk"] is JObject o) || (!Nullish(o["pts"]) && !IsNum(o["pts"])) || (!Nullish(o["mode"]) && o["mode"].Type != JTokenType.String)) { c.Remove("pk"); return; }
            var m = o["mode"]?.Value<string>();
            if (m == "chien") o["mode"] = "chien1";
            else if (m != null && Array.IndexOf(LacKiem.Sim.Game.PK_MODES, m) < 0) o["mode"] = "luyen";
            if (IsNum(o["pts"])) o["pts"] = Math.Max(0, Math.Min(GiangHo.PK_MAX, o["pts"].Value<double>()));
            if (!Nullish(o["jail"]) && !(IsNum(o["jail"]) && o["jail"].Value<double>() >= 0)) o.Remove("jail");
            if (!Nullish(o["foes"]))
            {
                var keep = new JArray(); if (o["foes"] is JArray fa) foreach (var t in fa) if (t.Type == JTokenType.String) keep.Add(t);
                o["foes"] = keep;
            }
        }
        /// <summary>
        /// Tiểu Thế Giới (docs/thiet-ke/the-luc.md mục 6): không phải object hay đọc không ra kiểu TlState thì bỏ cả khối (Game dựng lại khởi đầu
        /// khi đủ cấp), trừ phần đan đã dùng dị dạng thì chỉ bỏ phần đó; số âm, mã cây, đan phương, việc lạ thì Game.TlFix đưa về giá trị an toàn
        /// lúc chạy và ghi nhật ký
        /// </summary>
        static void FixTheLuc(JObject c)
        {
            if (Nullish(c["theLuc"])) { c.Remove("theLuc"); return; }
            if (!(c["theLuc"] is JObject o)) { c.Remove("theLuc"); return; }
            // Phần đan đã dùng (bản 4) dị dạng thì chỉ bỏ dòng sai, không bỏ cả khối
            if (!Nullish(o["pill"]))
            {
                if (!(o["pill"] is JObject pl)) o.Remove("pill");
                else foreach (var pr in new List<JProperty>(pl.Properties())) if (!IsNum(pr.Value)) pr.Remove();
            }
            foreach (var k in new[] { "ngo", "tuViDay", "tuViN", "rolls", "rollDay", "rollBuy" }) if (!Nullish(o[k]) && !IsNum(o[k])) o.Remove(k);
            // Khai ngộ (bản 6): cấp, mảnh dị dạng thì bỏ dòng sai; danh sách ô không phải mảng chữ thì bỏ
            // Cấp tòa (bản 9) cũng vậy; tòa đang nâng dị dạng thì bỏ riêng nó
            foreach (var k in new[] { "than", "manh", "toa" })
                if (!Nullish(o[k])) { if (!(o[k] is JObject jo)) o.Remove(k); else foreach (var pr in new List<JProperty>(jo.Properties())) if (!IsNum(pr.Value)) pr.Remove(); }
            if (!Nullish(o["slots"]) && (!(o["slots"] is JArray sa) || sa.Any(x => x.Type != JTokenType.String))) o.Remove("slots");
            if (!Nullish(o["seen"]) && o["seen"].Type != JTokenType.Boolean) o.Remove("seen");
            // Công tắc linh thú tự giao đơn (bản 10) dị dạng thì về mặc định bật, không bỏ cả khối
            if (!Nullish(o["autoGive"]) && o["autoGive"].Type != JTokenType.Boolean) o["autoGive"] = true;
            if (!Nullish(o["build"])) { if (!(o["build"] is JObject bo)) o.Remove("build"); else try { Json.FromTree<TlBuild>(bo); } catch (Exception) { o.Remove("build"); } }
            // Khí Phường (bản 5): lượt chế hay danh sách đồ chờ lấy dị dạng thì bỏ riêng phần đó; món đồ đọc không ra thì bỏ món đó
            if (!Nullish(o["forge"]))
            {
                if (!(o["forge"] is JObject fo)) o.Remove("forge");
                else try { Json.FromTree<TlForge>(fo); } catch (Exception) { o.Remove("forge"); }
            }
            if (!Nullish(o["made"]))
            {
                if (!(o["made"] is JArray ma)) o.Remove("made");
                else
                {
                    var keep = new JArray();
                    foreach (var t in ma) { if (!(t is JObject io)) continue; try { Json.FromTree<Item>(io); keep.Add(io); } catch (Exception) { } }
                    o["made"] = keep;
                }
            }
            try { Json.FromTree<TlState>(o); } catch (Exception) { c.Remove("theLuc"); }
        }
        static bool AllNum(JArray a) { foreach (var t in a) if (!IsNum(t)) return false; return true; }
        static void FixGh(JObject c)
        {
            if (Nullish(c["gh"])) { c.Remove("gh"); return; }
            if (!(c["gh"] is JObject g) || !(g["bots"] is JArray ba) || !IsNum(g["t"]) || !IsNum(g["day"])) { c.Remove("gh"); return; }
            var keep = new JArray(); var seen = new HashSet<string>();
            foreach (var t in ba)
            {
                if (!(t is JObject o) || o["id"] == null || o["id"].Type != JTokenType.String || !seen.Add(o["id"].Value<string>())) continue;
                bool ok = true; foreach (var k in new[] { "lvl", "money" }) if (!IsNum(o[k])) ok = false;
                foreach (var k in new[] { "fr", "quit" }) if (!Nullish(o[k]) && !IsNum(o[k])) ok = false;
                if (!Nullish(o["map"]) && o["map"].Type != JTokenType.String) ok = false;
                if (!Nullish(o["stallDay"]) && !IsNum(o["stallDay"])) ok = false;
                if (!Nullish(o["stallLvl"]) && !IsNum(o["stallLvl"])) ok = false;
                // Hảo hữu, Gần đây, điểm PK (vòng 8, tùy chọn): dị dạng thì bỏ riêng trường đó
                foreach (var k in new[] { "pal", "met", "pk" }) if (!Nullish(o[k]) && !IsNum(o[k])) o.Remove(k);
                if (!Nullish(o["metWhy"]) && o["metWhy"].Type != JTokenType.String) o.Remove("metWhy");
                // Quỹ nâng đồ, trùng sinh riêng, phe cố định (tùy chọn): dị dạng thì bỏ riêng trường đó (trùng sinh, phe gieo lại lúc nạp nếu cần)
                foreach (var k in new[] { "gear", "plus", "rebirth" }) if (!Nullish(o[k]) && !IsNum(o[k])) o.Remove(k);
                if (!Nullish(o["side"]) && (o["side"].Type != JTokenType.String || (o["side"].Value<string>() != "tong" && o["side"].Value<string>() != "lieu"))) o.Remove("side");
                // Danh sách sạp dị dạng thì bỏ riêng danh sách đó (hàng trong ngày bày lại)
                foreach (var k in new[] { "sold", "bought" })
                    if (!Nullish(o[k]) && (!(o[k] is JArray arr) || !AllNum(arr))) o.Remove(k);
                if (ok) keep.Add(o);
            }
            g["bots"] = keep;
            // Đấu giá (tùy chọn): lượt trả giá thiếu số hay cờ sai kiểu thì bỏ lượt đó; món trong hòm không phải đồ hay món hàng thì bỏ
            if (!Nullish(g["auc"]))
            {
                var bids = new JArray();
                if (g["auc"] is JArray aa)
                    foreach (var t in aa)
                    {
                        if (!(t is JObject o)) continue;
                        bool ok = true; foreach (var k in new[] { "s", "i", "amt", "t", "l" }) if (!IsNum(o[k])) ok = false;
                        foreach (var k in new[] { "buy", "back", "done" }) if (!Nullish(o[k]) && o[k].Type != JTokenType.Boolean) ok = false;
                        if (ok) bids.Add(o);
                    }
                g["auc"] = bids;
            }
            if (!Nullish(g["aucBoxes"]))
            {
                var box = new JArray();
                if (g["aucBoxes"] is JArray ba2)
                    foreach (var t in ba2)
                        if (t is JObject o && (o["it"] is JObject || o["goods"]?.Type == JTokenType.String && IsNum(o["n"]))) box.Add(o);
                g["aucBoxes"] = box;
            }
        }
        static void AddBooks(JObject c)
        {
            // Sách dị dạng thì bỏ (thiếu mã, cấp; bốn dòng hỏng), để parse không ném lỗi mà coi cả save là trống
            var keep = new JArray();
            if (c["books"] is JArray ba)
                foreach (var t in ba)
                {
                    if (!(t is JObject o) || !IsNum(o["id"]) || !IsNum(o["n"]) || !IsNum(o["lvl"])) continue;
                    bool four(JToken x) { if (!(x is JArray a) || a.Count != 4) return false; foreach (var v in a) if (!IsNum(v)) return false; return true; }
                    if (!four(o["s"]) || !four(o["t"])) continue;
                    foreach (var k in new[] { "pts", "a", "q", "thanh", "pg" }) if (!IsNum(o[k])) o[k] = 0.0;
                    var jl = new JArray(); if (o["jue"] is JArray ja) foreach (var v in ja) if (IsNum(v)) jl.Add(v);
                    o["jue"] = jl; FixCv(o); keep.Add(o);
                }
            c["books"] = keep;
            foreach (var k in new[] { "bookOn", "tuVi", "tuViT", "samTieu", "samDai" }) if (Nullish(c[k]) || !(c[k].Type == JTokenType.Integer || c[k].Type == JTokenType.Float)) c[k] = 0.0;
            // Lịch luyện (bản 26): không phải số hay âm thì về 0
            { var t = c["lichLuyen"]; double v = IsNum(t) ? t.Value<double>() : 0; c["lichLuyen"] = double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0.0 : v; }
            // Kỷ Yếu Chân Võ (bản 26): không phải mảng thì rỗng; bỏ Kỷ Yếu thiếu id, mã lạ hay Chân Võ dị dạng
            {
                var keepKy = new JArray();
                if (c["kyYeu"] is JArray ka)
                    foreach (var t in ka)
                    {
                        if (!(t is JObject o) || !IsNum(o["id"]) || !IsNum(o["ky"])) continue;
                        double ky = o["ky"].Value<double>(); if (ky < LacKiem.Data.ChanVoData.KY_FIRST || ky > LacKiem.Data.ChanVoData.KY_LAST) continue;
                        FixCv(o); if (o["cv"] == null) continue;
                        keepKy.Add(o);
                    }
                c["kyYeu"] = keepKy;
            }
            if (c["luyenKy"]?.Type != JTokenType.Boolean) c["luyenKy"] = false;
        }
        static void AddMounts(JObject c) { c["mounts"] = new JArray(); c["mount"] = ""; c["riding"] = false; }
        /// <summary>
        /// Chiêu làm tay cũ của Võ Tông (vt_*), Đạo Gia (dg_*) sang chiêu sinh từ JX2 cùng tên (bảng LEGACY trong Tools/Jx2Gen/gen_skills.py).
        /// Long Hổ Thần Công, Thái Hư Chân Khí, Ngũ Hành Kiếm Ý, Huyền Thiên Hộ Thể không có trong JX2 nên bỏ.
        /// </summary>
        public static readonly JsMap<string> V17_IDS = new JsMap<string>
        {
            ["vt_lahancong"] = "jx33", ["vt_thatbao"] = "jx34", ["vt_lahanquyen"] = "jx35", ["vt_cadiep"] = "jx36", ["vt_huenhan"] = "jx37", ["vt_vida"] = "jx38",
            ["vt_vanthu"] = "jx39", ["vt_lahantran"] = "jx40", ["vt_daitudi"] = "jx41", ["vt_voanh"] = "jx42", ["vt_longtrao"] = "jx43", ["vt_nhulai"] = "jx44",
            ["dg_kiemkinh"] = "jx125", ["dg_kiemphap"] = "jx126", ["dg_vonga"] = "jx132", ["dg_thaithanh"] = "jx133", ["dg_trienmong"] = "jx134",
            ["dg_lacsuong"] = "jx135", ["dg_tichduong"] = "jx136", ["dg_huyenvu"] = "jx137", ["dg_ngukiem"] = "jx138", ["dg_luongnghi"] = "jx139",
            ["dg_tamthanh"] = "jx140", ["dg_thanmon"] = "jx141", ["dg_dianinh"] = "jx142", ["dg_thienthanh"] = "jx143", ["dg_batquai"] = "jx144",
            ["dg_chanvu"] = "jx145", ["dg_thaicuc"] = "jx146",
        };
        /// <summary>Chiêu kiểu cũ (Nga Mi nm1–6, Đường Môn dm1–6, Ngũ Độc nd1–6): học bằng điểm võ công</summary>
        static bool OldStyle(string id) => id.Length == 3 && (id.StartsWith("nm") || id.StartsWith("dm") || id.StartsWith("nd")) && id[2] >= '1' && id[2] <= '9';
        /// <summary>
        /// Bản 17 (chủ dự án chốt 21/12/2026): mọi nhánh dùng chiêu sinh từ JX2. Chiêu vt_*, dg_* đổi sang id jx tương ứng, giữ cấp đã
        /// học (kẹp ở cấp tối đa của chiêu JX2); chiêu không còn trong bảng chiêu (bộ kiểu cũ nm, dm, nd, biến thể Mật Tịch đã ẩn, chiêu làm
        /// tay không có trong JX2) bỏ đi, riêng chiêu kiểu cũ trả lại điểm võ công đã cộng (trừ tầng 1 đòn thường vốn miễn phí). Nhánh
        /// Võ Tông, Đạo Gia giữ id nên đòn thường của nhánh được thêm cấp 1; nhân vật Nga Mi, Đường Môn, Ngũ Độc chưa có nhánh chọn nhánh
        /// miễn phí ở lần vào game sau như cũ. Phím tắt, bộ chiêu, bật tắt chiêu của auto và Yếu Quyết trong túi đổi id cùng.
        /// </summary>
        static void V16to17(JObject c)
        {
            string Map(string id) => id == null ? null : V17_IDS.TryGet(id, out var n) ? n : id;
            bool Known(string id) => !string.IsNullOrEmpty(id) && Skills.SKILL.Has(id);
            if (c["skills"] is JObject sk)
            {
                double back = 0; var outSk = new JObject();
                foreach (var p in sk.Properties())
                {
                    double lv = p.Value != null && (p.Value.Type == JTokenType.Integer || p.Value.Type == JTokenType.Float) ? Num(p.Value) : 0;
                    if (double.IsNaN(lv) || double.IsInfinity(lv) || lv < 0) lv = 0;
                    string id = Map(p.Name);
                    if (!Known(id)) { if (OldStyle(p.Name)) back += lv; continue; }
                    var sd = Skills.SKILL[id]; if (sd.Max.HasValue) lv = Math.Min(lv, sd.Max.Value);
                    double cur = outSk[id] != null ? Num(outSk[id]) : 0; outSk[id] = Math.Max(cur, lv);
                }
                back = Math.Max(0, back - 1);
                if (back > 0) { var sp = c["skillPts"]; double cur = sp != null && (sp.Type == JTokenType.Integer || sp.Type == JTokenType.Float) ? Num(sp) : 0; c["skillPts"] = (double.IsNaN(cur) ? 0 : cur) + back; }
                string sect = KeyOf(c["sect"]), br = c["branch"] is JValue bv && bv.Type == JTokenType.String ? (string)bv : "";
                if (!string.IsNullOrEmpty(br) && Skills.SECTS[sect] != null && Skills.Branch(sect, br) != null)
                {
                    var basic = Skills.Basic(sect, br); if (basic != null && !(outSk[basic.Id] != null && Num(outSk[basic.Id]) > 0)) outSk[basic.Id] = 1.0;
                }
                c["skills"] = outSk;
            }
            // Ô chuột, phím tắt, bộ chiêu trên màn hình: đổi id, chiêu đã bỏ thành ô trống
            string Slot(JToken t) { string id = t != null && t.Type == JTokenType.String ? Map((string)t) : ""; return Known(id) ? id : ""; }
            if (c["hotbar"] is JObject hb)
            {
                if (hb["l"] != null) hb["l"] = Slot(hb["l"]);
                if (hb["r"] != null) hb["r"] = Slot(hb["r"]);
                if (hb["keys"] is JObject keys)
                    foreach (var p in new List<JProperty>(keys.Properties()))
                    {
                        if (!(p.Value is JObject k)) continue; string id = Slot(k["s"]);
                        if (id == "") keys.Remove(p.Name); else k["s"] = id;
                    }
                if (hb["sets"] is JArray sets)
                    foreach (var set in sets) if (set is JArray row) for (int i = 0; i < row.Count; i++) row[i] = Slot(row[i]);
            }
            // Bật tắt chiêu của auto
            if (c["bot"] is JObject bot && bot["skills"] is JObject bs)
            {
                var ns = new JObject(); foreach (var p in bs.Properties()) { string id = Map(p.Name); if (Known(id)) ns[id] = p.Value.DeepClone(); }
                bot["skills"] = ns;
            }
            // Yếu Quyết trong túi (c.Mats, id yq_<chiêu>_<phẩm>): đổi id chiêu, cộng dồn nếu trùng
            if (c["mats"] is JObject mats)
                foreach (var p in new List<JProperty>(mats.Properties()))
                {
                    string k = p.Name; if (!k.StartsWith("yq_", StringComparison.Ordinal) || k.Length < 6 || k[k.Length - 2] != '_') continue;
                    string old = k.Substring(3, k.Length - 5);
                    if (!V17_IDS.TryGet(old, out var nid)) { if (old.StartsWith("dg_", StringComparison.Ordinal) || old.StartsWith("vt_", StringComparison.Ordinal)) mats.Remove(k); continue; }
                    string nk = "yq_" + nid + k.Substring(k.Length - 2);
                    double n = p.Value != null && (p.Value.Type == JTokenType.Integer || p.Value.Type == JTokenType.Float) ? Num(p.Value) : 0;
                    mats.Remove(k); if (n > 0) mats[nk] = (mats[nk] != null ? Num(mats[nk]) : 0) + n;
                }
            c["v"] = 17.0;
        }
        /// <summary>
        /// Sửa trường thú cưỡi dị dạng mỗi lần nạp: thiếu thì thêm trống; danh sách không phải mảng thì rỗng, bỏ phần tử không phải chuỗi,
        /// id lạ và id trùng; ngựa ở ô không có trong danh sách thì ô trống; đang cưỡi mà ô trống hoặc không phải bool thì thôi cưỡi.
        /// </summary>
        static void FixMounts(JObject c)
        {
            var keep = new JArray(); var seen = new HashSet<string>();
            if (c["mounts"] is JArray a)
                foreach (var t in a)
                    if (t != null && t.Type == JTokenType.String && Mounts.Get(t.Value<string>()) != null && seen.Add(t.Value<string>())) keep.Add(t.Value<string>());
            c["mounts"] = keep;
            var m = c["mount"]; string id = m != null && m.Type == JTokenType.String ? m.Value<string>() : "";
            if (!seen.Contains(id)) id = "";
            c["mount"] = id;
            var r = c["riding"]; c["riding"] = id != "" && r != null && r.Type == JTokenType.Boolean && r.Value<bool>();
            // Hạn dùng, độ bền, dòng thêm theo id (docs/thiet-ke/thu-cuoi.md mục 3.3): không phải object thì bỏ; bỏ dòng của con không có
            // trong danh sách, trường sai kiểu, dòng "mã:cấp" lạ; độ bền âm về 0; không còn gì thì bỏ cả trường
            if (Nullish(c["mountInfo"])) { c.Remove("mountInfo"); return; }
            if (!(c["mountInfo"] is JObject mi)) { c.Remove("mountInfo"); return; }
            foreach (var pr in new List<JProperty>(mi.Properties()))
            {
                if (!seen.Contains(pr.Name) || !(pr.Value is JObject o)) { pr.Remove(); continue; }
                foreach (var k in new[] { "exp", "dur" }) if (!Nullish(o[k]) && !IsNum(o[k])) o.Remove(k);
                if (IsNum(o["dur"]) && o["dur"].Value<double>() < 0) o["dur"] = 0.0;
                if (!Nullish(o["lines"]))
                {
                    var keepL = new JArray();
                    if (o["lines"] is JArray la) foreach (var t in la) if (t.Type == JTokenType.String && Mounts.SplitLine(t.Value<string>(), out _, out _)) keepL.Add(t);
                    if (keepL.Count > 0) o["lines"] = keepL; else o.Remove("lines");
                }
                foreach (var k in new List<string> { "exp", "dur", "lines" }) if (Nullish(o[k])) o.Remove(k);
                if (!o.HasValues) pr.Remove();
            }
            if (!mi.HasValues) c.Remove("mountInfo");
        }
        static void V11to12(JObject c) { c["sumon"] = Json.ParseTree(Json.Stringify(Chars.NewSumon())); c["v"] = 12.0; }
        /// <summary>
        /// Sửa `sumon` cho đúng hình dạng trước khi đổi sang kiểu: thiếu hoặc sai kiểu ở đâu thì chỗ đó về giá trị trống, số âm hay NaN về 0.
        /// Việc đang làm mà thiếu loại, thiếu đích hoặc số cần không dương thì coi như chưa nhận, để save dị dạng không làm kẹt việc sư môn.
        /// </summary>
        static void FixSumon(JObject c)
        {
            var d = (JObject)Json.ParseTree(Json.Stringify(Chars.NewSumon())); var o = c["sumon"] as JObject;
            double num(JToken t) { if (t == null || (t.Type != JTokenType.Integer && t.Type != JTokenType.Float)) return 0; double v = t.Value<double>(); return double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0 : v; }
            string str(JToken t) => t != null && t.Type == JTokenType.String ? t.Value<string>() : "";
            if (o != null)
            {
                foreach (var k in new[] { "pts", "spend", "day", "today", "streak", "rounds", "done" }) d[k] = num(o[k]);
                if (o["task"] is JObject t)
                {
                    var dt = (JObject)d["task"];
                    foreach (var k in new[] { "kind", "map", "mob", "npc", "item", "hub" }) dt[k] = str(t[k]);
                    dt["need"] = num(t["need"]); dt["n"] = num(t["n"]);
                    string kind = str(t["kind"]); bool fight = kind == "kill" || kind == "collect";
                    bool ok = t["on"] != null && t["on"].Type == JTokenType.Boolean && t["on"].Value<bool>() && num(t["need"]) > 0
                        && (fight ? World.MOBS[str(t["mob"])] != null && World.MAP.Has(str(t["map"])) : kind == "talk" && World.Npc(str(t["npc"])) != null);
                    dt["on"] = ok;
                }
            }
            c["sumon"] = d;
        }

        /// <summary>Bản 10: hai ô chuột và phím tắt (vo-cong.md mục 7); save cũ bắt đầu trống, ô trái đánh bằng đòn thường</summary>
        static void V9to10(JObject c)
        {
            if (!(c["hotbar"] is JObject)) c["hotbar"] = new JObject { ["l"] = "", ["r"] = "", ["keys"] = new JObject() };
            c["v"] = 10.0;
        }

        /// <summary>
        /// Bản 9: nhánh (vo-cong.md mục 10). Mọi nhân vật thêm `branch` rỗng. Phái đã làm lại theo nhánh (Võ Đang) bỏ bộ chiêu cũ
        /// (chiêu của phái mà không còn trong bảng chiêu); nhánh rỗng nghĩa là lần vào game kế tiếp được chọn nhánh miễn phí.
        /// Điểm võ công giữ nguyên (phái cũ còn dùng; mức bù tiền cho phái đã làm lại chờ chốt).
        /// </summary>
        static void V8to9(JObject c)
        {
            if (!(c["branch"] is JValue b) || b.Type != JTokenType.String) c["branch"] = "";
            var sect = KeyOf(c["sect"]);
            if (sect != null && Skills.BranchesOf(sect).Count > 0 && c["skills"] is JObject sk)
                foreach (var p in new List<JProperty>(sk.Properties())) if (!Skills.SKILL.Has(p.Name)) sk.Remove(p.Name);
            c["v"] = 9.0;
        }

        /// <summary>
        /// Bản 6: nhiệm vụ nhiều bước. Hồi chính tuyến trước `quest.idx` coi như đã trả. Hồi đang làm: đã đủ số quái của bản cũ thì
        /// coi như xong mọi bước, chờ trả; chưa đủ thì vào đúng bước hạ loại quái đó, giữ bộ đếm.
        /// </summary>
        static void V5to6(JObject c)
        {
            var q = c["quest"];
            if (Nullish(q)) q = new JObject { ["idx"] = 0.0, ["on"] = false, ["n"] = 0.0 };
            var idxT = Get(q, "idx");
            // MAIN_V6.slice(0, q.idx): undefined là tới cuối; số thì cắt theo ToIntegerOrInfinity
            int end;
            if (idxT == null) end = MAIN_V6.Length;
            else
            {
                double e = Num(idxT); e = double.IsNaN(e) ? 0 : Math.Truncate(e);
                if (e < 0) e = Math.Max(0, MAIN_V6.Length + e);
                end = (int)Math.Min(e, MAIN_V6.Length);
            }
            var qdone = new JArray(); for (int i = 0; i < end; i++) qdone.Add(MAIN_V6[i]);
            c["qdone"] = qdone; var quests = new JObject(); c["quests"] = quests;
            // MAIN_V6[q.idx]: chỉ số nguyên trong mảng mới ra phần tử
            double ix = Num(idxT); string curId = idxT != null && ix >= 0 && ix < MAIN_V6.Length && ix == Math.Floor(ix) ? MAIN_V6[(int)ix] : null;
            var cur = curId != null ? Quests.QUEST[curId] : null;
            if (cur != null && Truthy(Get(q, "on")))
            {
                int i = cur.Steps.FindIndex(st => st.Kind == "kill" || st.Kind == "sect"); var s = i >= 0 ? cur.Steps[i] : null;
                JObject qs;
                if (s == null) qs = new JObject { ["step"] = 0.0, ["n"] = 0.0 };
                else if (Num(Get(q, "n")) >= s.Need) qs = new JObject { ["step"] = (double)cur.Steps.Count, ["n"] = 0.0 };
                else { qs = new JObject { ["step"] = (double)i }; var n = Get(q, "n"); if (n != null) qs["n"] = n.DeepClone(); }
                quests[cur.Id] = qs;
            }
            c.Remove("quest"); c["v"] = 6.0;
        }
        /// <summary>Bản 5: thuốc chia sáu phẩm cấp; bình cũ (hồi theo phần trăm) đổi sang phẩm cấp hợp với cấp nhân vật</summary>
        static void V4to5(JObject c)
        {
            double lvl = Num(c["lvl"]); int t = lvl < 15 ? 0 : lvl < 30 ? 1 : lvl < 50 ? 2 : 3;
            JToken hp = c["hpPot"], mp = c["mpPot"];
            c["pots"] = new JObject { ["hp"] = PotRowTok(t, Nullish(hp) ? null : hp), ["mp"] = PotRowTok(t, Nullish(mp) ? null : mp) };
            c.Remove("hpPot"); c.Remove("mpPot"); c["v"] = 5.0;
        }
        /// <summary>Bản 4: thêm loài muông thú chibi; nhân vật cũ là cáo, nữ là thỏ</summary>
        static void V3to4(JObject c) { c["species"] = IsStr(c["gender"], "nu") ? "tho" : "cao"; c["v"] = 4.0; }
        /// <summary>
        /// Bản 2 lên bản 3: thêm giới tính và tóc (Nga Mi là nữ, phái khác là nam, tóc theo màu cũ của phái).
        /// Nhiệm vụ bái sư "Chọn đường" được chèn vào giữa chuỗi nhiệm vụ, nên ai đã qua vị trí đó thì dời số thứ tự lên 1.
        /// </summary>
        static void V2to3(JObject c)
        {
            c["gender"] = IsStr(c["sect"], "ngami") ? "nu" : "nam"; c["hairStyle"] = 0.0;
            c["hairColor"] = Skills.SECTS[KeyOf(c["sect"])]?.Hair ?? Chars.HAIR_COLORS[0];
            var quest = c["quest"]; if (Nullish(quest)) throw new InvalidOperationException("o.quest.idx của undefined");
            int at = Array.IndexOf(MAIN_V6, "q3b");
            if (quest is JObject qo && qo["idx"] != null && Num(qo["idx"]) >= at) qo["idx"] = Num(qo["idx"]) + 1;
            c["v"] = 3.0;
        }

        public const int SLOTS_N = 3;
        public static Settings DefaultSettings() => new Settings { Music = 0.35, Sfx = 0.5, Names = true, DropNames = true, LowFx = false, OfflineHours = 8, Gfx = "auto", Fps = true, PadTop = -1, PadBottom = -1, Bright = 1, View = -1, Shake = 0.5 };

        /// <summary>
        /// Trả về null nếu dữ liệu hỏng. Thêm bước nâng cấp tại đây khi SAVE_V tăng. `nowMs` thay Date.now() của bản web
        /// (đồng hồ giờ thật cho save bản 1 và save thiếu epoch).
        /// </summary>
        public static Char Parse(string raw, double nowMs)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            try
            {
                if (!(Json.ParseTree(raw) is JObject c)) return null;
                var lvl = c["lvl"];
                if (lvl == null || (lvl.Type != JTokenType.Integer && lvl.Type != JTokenType.Float) || !Truthy(c["sect"]) || Num(c["v"]) > Chars.SAVE_V) return null;
                if (Num(c["v"]) < 2) V1to2(c, nowMs);
                if (Num(c["v"]) < 3) V2to3(c);
                if (Num(c["v"]) < 4) V3to4(c);
                if (Num(c["v"]) < 5) V4to5(c);
                if (Num(c["v"]) < 6) V5to6(c);
                if (Num(c["v"]) < 7) V6to7(c);
                if (Num(c["v"]) < 8) V7to8(c);
                if (Num(c["v"]) < 9) V8to9(c);
                if (Num(c["v"]) < 10) V9to10(c);
                if (Num(c["v"]) < 11) V10to11(c);
                if (Num(c["v"]) < 12) V11to12(c);
                if (Num(c["v"]) < 13) V12to13(c);
                if (Num(c["v"]) < 14) V13to14(c);
                if (Num(c["v"]) < 15) V14to15(c);
                if (Num(c["v"]) < 16) V15to16(c);
                if (Num(c["v"]) < 17) V16to17(c);
                if (Num(c["v"]) < 18) V17to18(c);
                if (Num(c["v"]) < 19) V18to19(c);
                if (Num(c["v"]) < 20) V19to20(c);
                if (Num(c["v"]) < 21) V20to21(c);
                if (Num(c["v"]) < 22) V21to22(c);
                if (Num(c["v"]) < 23) V22to23(c);
                if (Num(c["v"]) < 24) V23to24(c);
                if (Num(c["v"]) < 25) V24to25(c);
                if (Num(c["v"]) < 26) V25to26(c);
                if (Num(c["v"]) < 27) V26to27(c);
                if (Num(c["v"]) < 28) V27to28(c);
                if (Num(c["v"]) < 29) V28to29(c);
                if (Num(c["v"]) < 30) V29to30(c);
                if (Num(c["v"]) < 31) V30to31(c);
                if (Num(c["v"]) < 32) V31to32(c);
                if (Num(c["v"]) < 33) V32to33(c);
                if (Num(c["v"]) < 34) V33to34(c);
                // Bù trường thiếu cho save đang ở bản mới nhất nhưng thiếu dữ liệu
                var bot = (JObject)Json.ParseTree(Json.Stringify(BotConfig.DefaultBot()));
                if (c["bot"] is JObject ob) foreach (var p in ob.Properties()) bot[p.Name] = p.Value.DeepClone();
                c["bot"] = bot;
                if (Nullish(c["mats"])) c["mats"] = new JObject();
                // Thương Hải Châu: ô châu không phải object, Tráp không phải mảng thì rỗng; bỏ phần tử dị dạng
                if (!(c["pearls"] is JObject)) c["pearls"] = new JObject();
                else foreach (var pp in new List<JProperty>(((JObject)c["pearls"]).Properties())) if (!(pp.Value is JObject)) pp.Remove();
                // Thể lực: không phải số hay âm thì coi là đầy
                if (c["stamina"] != null && (!(c["stamina"].Type == JTokenType.Integer || c["stamina"].Type == JTokenType.Float) || Num(c["stamina"]) < 0)) c.Remove("stamina");
                if (!(c["pearlBag"] is JArray)) c["pearlBag"] = new JArray();
                else { var keepLp = new JArray(); foreach (var x in (JArray)c["pearlBag"]) if (x is JObject) keepLp.Add(x); c["pearlBag"] = keepLp; }
                AddBooks(c);
                FixPots(c, "pots");
                FixItemBar(c);
                FixBarSets(c);
                if (Nullish(c["daily"])) c["daily"] = new JObject { ["day"] = 0.0, ["deaths"] = 0.0, ["tk"] = 0.0 };
                if (Nullish(c["epoch"])) c["epoch"] = nowMs;
                FixSumon(c);
                FixMounts(c);
                FixGh(c);
                FixPk(c);
                FixTheLuc(c);
                // Cây: không phải mảng thì rỗng; bỏ phần tử dị dạng (thiếu loại cây, loại lạ, số không hợp lệ)
                {
                    var keep = new JArray();
                    if (c["plants"] is JArray pa)
                        foreach (var t in pa)
                        {
                            if (!(t is JObject o) || o["kind"] == null || o["kind"].Type != JTokenType.String || Plants.Of(o["kind"].Value<string>()) == null || o["map"] == null || o["map"].Type != JTokenType.String) continue;
                            bool ok = true; foreach (var k in new[] { "x", "y", "at", "roll", "done" }) { var v = o[k]; if (v == null || (v.Type != JTokenType.Integer && v.Type != JTokenType.Float) || double.IsNaN(v.Value<double>()) || double.IsInfinity(v.Value<double>())) ok = false; }
                            if (ok) keep.Add(o);
                        }
                    c["plants"] = keep;
                }
                // Điểm: số dị dạng hoặc âm về 0, điểm tiêu được không vượt điểm tích lũy, phe lạ về chưa chọn
                foreach (var k in new[] { "fame", "merit", "meritSpend" }) { var t = c[k]; double v = t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float) ? t.Value<double>() : 0; c[k] = double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0 : v; }
                if (c["meritSpend"].Value<double>() > c["merit"].Value<double>()) c["meritSpend"] = c["merit"].Value<double>();
                if (c["sumon"] is JObject sm && sm["spend"].Value<double>() > sm["pts"].Value<double>()) sm["spend"] = sm["pts"].Value<double>();
                { var t = c["side"]; string sd = t != null && t.Type == JTokenType.String ? t.Value<string>() : ""; c["side"] = sd == Points.SIDE_TONG || sd == Points.SIDE_LIEU ? sd : ""; }
                // Riêng bản C#: Char có kiểu, nên equip không phải object, bag không phải mảng (bản web giữ nguyên dữ liệu dị dạng) thành rỗng
                if (!(c["equip"] is JObject)) c["equip"] = new JObject();
                if (!(c["bag"] is JArray)) c["bag"] = new JArray();
                if (!(c["box"] is JArray)) c["box"] = new JArray();
                { var t = c["boxPages"]; double v = t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float) ? t.Value<double>() : BoxRules.PAGES0; c["boxPages"] = double.IsNaN(v) ? BoxRules.PAGES0 : Math.Max(BoxRules.PAGES0, Math.Min(BoxRules.PAGES_MAX, Math.Floor(v))); }
                { var t = c["boxMoney"]; double v = t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float) ? t.Value<double>() : 0; c["boxMoney"] = double.IsNaN(v) || double.IsInfinity(v) || v < 0 ? 0 : v; }
                // Rương bản 27: vật phẩm xếp chồng là object khóa c.Mats ra số dương (bỏ dòng dị dạng); bình thuốc (bản 28) dọn ở FixPots
                {
                    var bm = new JObject();
                    if (c["boxMats"] is JObject om)
                        foreach (var p in om.Properties()) { if (!IsNum(p.Value)) continue; double v = p.Value.Value<double>(); if (!double.IsNaN(v) && !double.IsInfinity(v) && v > 0) bm[p.Name] = v; }
                    c["boxMats"] = bm;
                    FixPots(c, "boxPots");
                }
                FixTlt(c);
                FixNgaMi(c);
                // Tọa thiền lúc ghi save (bản 32): không phải số, âm hay không phải số nguyên thì coi như không ngồi
                foreach (var k in new[] { "medOn", "medCv" }) { var t = c[k]; double v = IsNum(t) ? t.Value<double>() : 0; c[k] = double.IsNaN(v) || double.IsInfinity(v) || v < 0 || v != Math.Floor(v) ? 0 : v; }
                return Json.FromTree<Char>(c);
            }
            catch { return null; }
        }

        /// <summary>JSON.stringify(c) với tên trường như bản web. Runtime đặt c.Seen = giờ hiện tại trước khi ghi (save() của bản web).</summary>
        public static string Serialize(Char c) => Json.Stringify(c);

        /// <summary>loadSettings: { ...defaultSettings, ...JSON.parse(raw ?? '{}') }; hỏng thì về mặc định</summary>
        public static Settings ParseSettings(string raw)
        {
            try
            {
                var d = (JObject)Json.ParseTree(Json.Stringify(DefaultSettings()));
                if (Json.ParseTree(raw ?? "{}") is JObject o) foreach (var p in o.Properties()) d[p.Name] = p.Value.DeepClone();
                return Json.FromTree<Settings>(d);
            }
            catch { return DefaultSettings(); }
        }
        public static string SerializeSettings(Settings s) => Json.Stringify(s);
    }
}
