// Port của src/save/save.ts: chuỗi JSON vào, Char ra (và ngược lại). Bỏ localStorage, exportFile (DOM): đọc ghi file do Runtime làm.
// Date.now() của bản web thành tham số `nowMs` (ms UTC) do Runtime truyền vào.
// Migrate chạy trên cây JToken (dữ liệu cũ có trường lạ, sai kiểu), giữ đúng ngữ nghĩa JS của từng bước, rồi mới đổi sang Char.
using System;
using System.Collections.Generic;
using System.Globalization;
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
        static JArray PotRowTok(int t, JToken n)
        {
            var a = new JArray();
            for (int i = 0; i < Economy.POT_TIERS; i++) a.Add(i == t ? (n == null ? (JToken)new JValue(0.0) : n.DeepClone()) : new JValue(0.0));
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
            c["epoch"] = nowMs; c["daily"] = new JObject { ["day"] = 0.0, ["deaths"] = 0.0 };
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
                foreach (var k in new[] { "pts", "day", "today", "streak", "rounds", "done" }) d[k] = num(o[k]);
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
                // Bù trường thiếu cho save đang ở bản mới nhất nhưng thiếu dữ liệu
                var bot = (JObject)Json.ParseTree(Json.Stringify(BotConfig.DefaultBot()));
                if (c["bot"] is JObject ob) foreach (var p in ob.Properties()) bot[p.Name] = p.Value.DeepClone();
                c["bot"] = bot;
                if (Nullish(c["mats"])) c["mats"] = new JObject();
                if (Nullish(c["daily"])) c["daily"] = new JObject { ["day"] = 0.0, ["deaths"] = 0.0 };
                if (Nullish(c["epoch"])) c["epoch"] = nowMs;
                FixSumon(c);
                // Riêng bản C#: Char có kiểu, nên equip không phải object, bag không phải mảng (bản web giữ nguyên dữ liệu dị dạng) thành rỗng
                if (!(c["equip"] is JObject)) c["equip"] = new JObject();
                if (!(c["bag"] is JArray)) c["bag"] = new JArray();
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
