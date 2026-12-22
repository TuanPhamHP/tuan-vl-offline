// Port của src/sim/catalog.ts. Bản web kiểm object JSON thuần (kể cả sai kiểu), nên bản C# kiểm cây JToken;
// CheckCatalog(Catalog) đổi catalog có kiểu sang JToken rồi kiểm như nhau.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using LacKiem.Core;
using LacKiem.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace LacKiem.Sim
{
    /// <summary>
    /// Kiểm dữ liệu catalog trang bị (docs/thiet-ke/trang-bi.md mục 6). Dữ liệu là JSON thuần nên kiểm cả kiểu lúc chạy:
    /// thiếu trường, thừa trường, sai kiểu, sai khóa, rồi tới các luật giữa định nghĩa, bộ đồ, thưởng bộ, hiệu ứng, bể dòng.
    /// Trả danh sách lỗi, rỗng là hợp lệ. Chỉ test gọi; game không gọi hàm này.
    /// </summary>
    public static class Catalog
    {
        static bool IsObj(JToken x) => x is JObject;
        static bool IsStr(JToken x) => x != null && x.Type == JTokenType.String && x.Value<string>().Length > 0;
        /// <summary>Number.isInteger</summary>
        static bool IsInt(JToken x)
        {
            if (x == null) return false;
            if (x.Type == JTokenType.Integer) return true;
            if (x.Type != JTokenType.Float) return false;
            double v = x.Value<double>(); return !double.IsNaN(v) && !double.IsInfinity(v) && Math.Floor(v) == v;
        }
        static bool IsNum(JToken x) => x != null && (x.Type == JTokenType.Integer || x.Type == JTokenType.Float);
        static double D(JToken x) => x.Value<double>();
        static string S(JToken x) => x.Value<string>();
        /// <summary>x === null (thiếu trường là undefined, khác null)</summary>
        static bool IsNull(JToken x) => x != null && x.Type == JTokenType.Null;
        static JToken Get(JToken o, string k) => o is JObject j ? j[k] : null;
        static bool Has(JToken o, string k) => o is JObject j && j.ContainsKey(k);
        /// <summary>JSON.stringify(x) cho lời báo lỗi; undefined in là "undefined" như template string</summary>
        static string Str(JToken x)
        {
            if (x == null) return "undefined";
            switch (x.Type)
            {
                case JTokenType.Null: return "null";
                case JTokenType.String: return JsonConvert.ToString(S(x));
                case JTokenType.Integer: case JTokenType.Float: { double v = D(x); return double.IsNaN(v) || double.IsInfinity(v) ? "null" : Js.Num(v); }
                case JTokenType.Boolean: return x.Value<bool>() ? "true" : "false";
                default: return x.ToString(Formatting.None);
            }
        }
        /// <summary>String(x) cho template string</summary>
        static string Txt(JToken x)
        {
            if (x == null) return "undefined";
            switch (x.Type)
            {
                case JTokenType.Null: return "null";
                case JTokenType.String: return S(x);
                case JTokenType.Integer: case JTokenType.Float: return Js.Num(D(x));
                case JTokenType.Boolean: return x.Value<bool>() ? "true" : "false";
                case JTokenType.Array: { var parts = new List<string>(); foreach (var e in (JArray)x) parts.Add(e == null || e.Type == JTokenType.Null ? "" : Txt(e)); return string.Join(",", parts); }
                default: return "[object Object]";
            }
        }
        /// <summary>a === b của JS cho giá trị JSON: giá trị nguyên thủy so theo giá trị, object so tham chiếu</summary>
        static bool Eq(JToken a, JToken b)
        {
            if (a == null || b == null) return a == null && b == null;
            if (IsNum(a) && IsNum(b)) return D(a) == D(b);
            if (a.Type != b.Type) return false;
            switch (a.Type)
            {
                case JTokenType.Null: return true;
                case JTokenType.String: return S(a) == S(b);
                case JTokenType.Boolean: return a.Value<bool>() == b.Value<bool>();
                default: return ReferenceEquals(a, b);
            }
        }
        /// <summary>Số code point ([...s].length)</summary>
        static int CodePoints(string s) { int n = 0; for (int i = 0; i < s.Length; i++) { n++; if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) i++; } return n; }
        static bool Includes(IEnumerable<string> a, JToken x) { if (x == null || x.Type != JTokenType.String) return false; var s = S(x); foreach (var v in a) if (v == s) return true; return false; }

        /// <summary>
        /// Sáu vị trí của một bộ đồ: vũ khí, nón, áo, giày, ngọc bội, nhẫn (mục 4.3 của docs/thiet-ke/trang-bi.md, chủ dự án chốt 5 bộ × 6 vị trí).
        /// Ô quần (thêm ngày 19/12/2026) chưa thuộc bộ nào: món quần trong catalog chỉ là món lẻ, tới khi chủ dự án chốt lại số vị trí của bộ.
        /// </summary>
        static readonly string[] SET_SLOTS = { "weapon", "helm", "armor", "boots", "pendant", "ring" };
        /// <summary>
        /// Bảy ô của thiết kế catalog này (trước khi chuyển sang đồ JX2 ngày 22/12/2026, game còn ô giày, ngọc bội riêng). Catalog vẫn
        /// trống và chờ thiết kế lại theo ô JX2, nên bộ kiểm giữ danh sách ô của thiết kế cũ thay vì Items.SLOTS
        /// </summary>
        static readonly string[] CAT_SLOTS = { "weapon", "helm", "armor", "pants", "boots", "pendant", "ring" };
        /// <summary>Số món của một bộ suy ra từ sáu vị trí SET_SLOTS, mỗi ô một vị trí</summary>
        static readonly int SET_PIECES = SET_SLOTS.Length;
        static readonly string[] ITEM_KEYS = { "id", "name", "slot", "equipmentTier", "requiredLevel", "equipmentScope", "branch", "set", "weaponType", "baseStats", "affixPool", "effects", "desc", "art", "isActive" };
        /// <summary>Lời dẫn tối đa 120 ký tự để vừa thẻ trên điện thoại (docs/thiet-ke/giao-dien/trang-bi.md mục 5)</summary>
        const int DESC_MAX = 120;
        static readonly Regex ART_ID = new Regex("^[a-z0-9]+(_[a-z0-9]+)*$", RegexOptions.CultureInvariant);
        static readonly string[] SET_KEYS = { "id", "name", "equipmentScope", "branch", "bonusRules", "isActive" };
        static readonly string[] RULE_KEYS = { "pieces", "effects" };
        static readonly string[] EFFECT_KEYS = { "id", "kind", "mods" };
        static readonly string[] PARTS = { "items", "sets", "effects", "pools" };

        /// <summary>Kiểm catalog có kiểu (CATALOG): đổi sang JSON như bản web rồi kiểm</summary>
        public static List<string> CheckCatalog(LacKiem.Data.Catalog cat)
        {
            // Ghi cả trường null (branch, set, weaponType… là null có nghĩa), trừ requiredAttr tùy chọn
            var st = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy { ProcessDictionaryKeys = false } },
                NullValueHandling = NullValueHandling.Include,
            };
            foreach (var cv in LacKiem.Save.Json.Settings.Converters) st.Converters.Add(cv);
            var raw = LacKiem.Save.Json.ParseTree(JsonConvert.SerializeObject(cat, st));
            if (Get(raw, "items") is JObject items) foreach (var p in items.Properties()) if (p.Value is JObject o && IsNull(o["requiredAttr"])) o.Remove("requiredAttr");
            return CheckCatalog(raw);
        }

        public static List<string> CheckCatalog(JToken raw)
        {
            var err = new List<string>(); void e(string s) => err.Add(s);
            foreach (var part in PARTS) if (!IsObj(Get(raw, part))) e(part + ": không phải bảng");
            if (raw is JObject ro) foreach (var p in ro.Properties()) if (Array.IndexOf(PARTS, p.Name) < 0) e("catalog: thừa bảng " + p.Name);
            if (err.Count > 0) return err;
            JObject items = (JObject)raw["items"], sets = (JObject)raw["sets"], effects = (JObject)raw["effects"], pools = (JObject)raw["pools"];

            // Đúng là object, đủ trường bắt buộc, không có trường lạ (code, equipmentType, rebirthTier, pieceCount… đều bị từ chối)
            bool shape(string at, JToken x, string[] need, string[] opt = null)
            {
                if (!IsObj(x)) { e(at + ": không phải object"); return false; }
                var o = (JObject)x;
                foreach (var k in need) if (!o.ContainsKey(k)) e(at + ": thiếu trường " + k);
                foreach (var p in o.Properties()) if (Array.IndexOf(need, p.Name) < 0 && (opt == null || Array.IndexOf(opt, p.Name) < 0)) e(at + ": thừa trường " + p.Name);
                return true;
            }
            void idOk(string at, JToken x, string key) { var id = Get(x, "id"); if (!(id != null && id.Type == JTokenType.String && S(id) == key)) e(at + ": id " + Str(id) + " khác khóa " + key); }
            void refs(string at, JToken x, JObject table, string what, bool nonEmpty = false)
            {
                if (!(x is JArray a)) { e(at + ": không phải danh sách"); return; }
                if (nonEmpty && a.Count == 0) e(at + ": danh sách rỗng");
                var seen = new List<string>();
                foreach (var r in a)
                {
                    if (!IsStr(r) || !table.ContainsKey(S(r))) e(at + ": " + Str(r) + " không có trong " + what);
                    else if (seen.Contains(S(r))) e(at + ": " + S(r) + " lặp lại"); else seen.Add(S(r));
                }
            }
            void mods(string at, JToken x, IList<string> keys, bool nonEmpty)
            {
                if (!(x is JArray a)) { e(at + ": không phải danh sách"); return; }
                if (nonEmpty && a.Count == 0) e(at + ": danh sách rỗng");
                var seen = new List<string>();
                for (int i = 0; i < a.Count; i++)
                {
                    var m = a[i]; string ai = at + "[" + i + "]";
                    if (!shape(ai, m, new[] { "k", "v" })) continue;
                    var k = m["k"];
                    if (!Includes(keys, k)) e(ai + ": khóa " + Str(k) + " không được dùng ở đây");
                    else if (seen.Contains(S(k))) e(ai + ": khóa " + S(k) + " lặp lại"); else seen.Add(S(k));
                    var v = m["v"];
                    if (!IsNum(v) || double.IsNaN(D(v)) || double.IsInfinity(D(v)) || D(v) == 0) e(ai + ": trị số " + Str(v) + " phải là số khác 0");
                }
            }
            void scope(string at, JToken x)
            {
                var sc = Get(x, "equipmentScope");
                if (sc != null && sc.Type == JTokenType.String && S(sc) == "branch_only") e(at + ": đồ nhánh chưa có ở giai đoạn B (cần bảng nhánh của giai đoạn C)");
                else if (!(sc != null && sc.Type == JTokenType.String && S(sc) == "universal")) e(at + ": equipmentScope " + Str(sc) + " không hợp lệ");
                if (!IsNull(Get(x, "branch"))) e(at + ": đồ universal phải có branch = null");
            }

            // Hiệu ứng: giai đoạn B chỉ có kind 'stat'
            foreach (var p in effects.Properties())
            {
                string key = p.Name, at = "effects." + key; var x = p.Value; if (!shape(at, x, EFFECT_KEYS)) continue; idOk(at, x, key);
                var kind = x["kind"];
                if (!(kind != null && kind.Type == JTokenType.String && S(kind) == "stat")) e(at + ": kind " + Str(kind) + " chưa được hỗ trợ ở giai đoạn B (chỉ có 'stat')");
                mods(at + ".mods", x["mods"], Equipment.STAT_KEYS.Keys(), true);
            }
            // Bể dòng thuộc tính: AffixId (cũng là khóa trong STAT_KEYS) đến trọng số không âm, ít nhất một trọng số dương
            foreach (var p in pools.Properties())
            {
                string key = p.Name, at = "pools." + key; var x = p.Value;
                if (!IsObj(x)) { e(at + ": không phải object dòng thuộc tính đến trọng số"); continue; }
                var o = (JObject)x; var ks = new List<string>(); foreach (var q in o.Properties()) ks.Add(q.Name);
                if (ks.Count == 0) e(at + ": bể rỗng");
                foreach (var k in ks)
                {
                    if (!Items.AFFIX.Has(k) || !Equipment.STAT_KEYS.Has(k)) e(at + ": " + JsonConvert.ToString(k) + " không phải dòng thuộc tính");
                    var w = o[k];
                    if (!IsNum(w) || double.IsNaN(D(w)) || double.IsInfinity(D(w)) || D(w) < 0) e(at + "." + k + ": trọng số " + Str(w) + " phải là số không âm");
                }
                if (ks.Count > 0 && !ks.Exists(k => IsNum(o[k]) && D(o[k]) > 0)) e(at + ": cần ít nhất một trọng số dương");
            }
            // Định nghĩa trang bị
            foreach (var p in items.Properties())
            {
                string key = p.Name, at = "items." + key; var x = p.Value; if (!shape(at, x, ITEM_KEYS, new[] { "requiredAttr" })) continue; idOk(at, x, key);
                if (!IsStr(x["name"])) e(at + ": name phải là chuỗi khác rỗng");
                var slotT = x["slot"]; string slot = slotT != null && slotT.Type == JTokenType.String ? S(slotT) : null;
                if (!Includes(CAT_SLOTS, slotT)) e(at + ": ô " + Str(slotT) + " không hợp lệ");
                var tierT = x["equipmentTier"]; var lvT = x["requiredLevel"];
                if (!IsInt(tierT) || D(tierT) < 1 || D(tierT) > Equipment.EQUIP_TIERS.Length) e(at + ": equipmentTier " + Str(tierT) + " phải là số nguyên 1 đến " + Equipment.EQUIP_TIERS.Length);
                else if (!IsInt(lvT)) e(at + ": requiredLevel " + Str(lvT) + " phải là số nguyên");
                else if (Equipment.EquipmentTierOf(D(lvT)) != D(tierT)) e(at + ": requiredLevel " + Txt(lvT) + " không thuộc bậc T" + Txt(tierT));
                if (((JObject)x).ContainsKey("requiredAttr"))
                {
                    var ra = x["requiredAttr"];
                    if (!IsObj(ra)) e(at + ".requiredAttr: không phải object");
                    else foreach (var q in ((JObject)ra).Properties())
                        {
                            if (Array.IndexOf(Attrs.ATTR_IDS, q.Name) < 0) e(at + ".requiredAttr: " + q.Name + " không phải tiềm năng");
                            if (!IsInt(q.Value) || D(q.Value) <= 0) e(at + ".requiredAttr." + q.Name + ": " + Str(q.Value) + " phải là số nguyên dương");
                        }
                }
                scope(at, x);
                var set = x["set"];
                if (!IsNull(set) && !(IsStr(set) && sets.ContainsKey(S(set)))) e(at + ": bộ " + Str(set) + " không có trong sets");
                // Vũ khí ngoài bộ mang loại cố định; vũ khí của bộ để null (gán lúc sinh); ô khác không có loại
                var wt = x["weaponType"];
                if (slot == "weapon" && IsNull(set)) { if (!(IsStr(wt) && Equipment.WEAPON_TYPES.Has(S(wt)))) e(at + ": vũ khí ngoài bộ cần weaponType có trong WEAPON_TYPES, có " + Str(wt)); }
                else if (!IsNull(wt)) e(at + ": weaponType phải là null (" + (slot == "weapon" ? "vũ khí của bộ nhận loại lúc sinh món" : "không phải vũ khí") + ")");
                mods(at + ".baseStats", x["baseStats"], Equipment.BASE_STAT_KEYS, false);
                var ap = x["affixPool"];
                if (!IsNull(ap))
                {
                    if (!(IsStr(ap) && pools.ContainsKey(S(ap)))) e(at + ": bể dòng " + Str(ap) + " không có trong pools");
                    else if (pools[S(ap)] is JObject po) foreach (var q in po.Properties()) { var sl = Items.AFFIX[q.Name]?.Slots; if (sl != null && Array.IndexOf(sl, slot) < 0) e(at + ": dòng " + q.Name + " trong bể " + S(ap) + " không dùng được ở ô " + Txt(slotT)); }
                }
                refs(at + ".effects", x["effects"], effects, "effects");
                var desc = x["desc"];
                if (!IsStr(desc) || S(desc).Trim().Length == 0) e(at + ": desc (lời dẫn) phải là chuỗi khác rỗng");
                else if (CodePoints(S(desc)) > DESC_MAX) e(at + ": lời dẫn dài " + CodePoints(S(desc)) + " ký tự, tối đa " + DESC_MAX);
                // Vũ khí của bộ dùng tranh lớp nền theo loại vũ khí của món nên để null; món khác cần id tranh
                var art = x["art"];
                if (slot == "weapon" && !IsNull(set)) { if (!IsNull(art)) e(at + ": vũ khí của bộ phải có art = null (dùng tranh lớp nền theo loại vũ khí)"); }
                else if (!(IsStr(art) && ART_ID.IsMatch(S(art)))) e(at + ": art " + Str(art) + " phải là id tranh (chữ thường, số, gạch dưới)");
                var act = x["isActive"];
                if (act == null || act.Type != JTokenType.Boolean) e(at + ": isActive phải là true hoặc false");
            }
            // Bộ đồ: thưởng nằm trong bộ (mốc 2 đến 6, không trùng mốc); đủ 6 vị trí, mỗi ô một món, cùng phạm vi
            foreach (var p in sets.Properties())
            {
                string key = p.Name, at = "sets." + key; var x = p.Value; if (!shape(at, x, SET_KEYS)) continue; idOk(at, x, key);
                if (!IsStr(x["name"])) e(at + ": name phải là chuỗi khác rỗng");
                scope(at, x);
                var act = x["isActive"];
                if (act == null || act.Type != JTokenType.Boolean) e(at + ": isActive phải là true hoặc false");
                if (!(x["bonusRules"] is JArray rules)) e(at + ".bonusRules: không phải danh sách");
                else
                {
                    var marks = new List<double>();
                    for (int i = 0; i < rules.Count; i++)
                    {
                        var r = rules[i]; string ra = at + ".bonusRules[" + i + "]"; if (!shape(ra, r, RULE_KEYS)) continue;
                        var pc = r["pieces"];
                        if (!IsInt(pc) || D(pc) < 2 || D(pc) > SET_PIECES) e(ra + ": pieces " + Str(pc) + " phải là số nguyên 2 đến " + SET_PIECES);
                        else if (marks.Contains(D(pc))) e(at + ": hai thưởng cùng mốc " + Txt(pc) + " món"); else marks.Add(D(pc));
                        refs(ra + ".effects", r["effects"], effects, "effects", true);
                    }
                }
                var pieces = new List<JObject>();
                foreach (var q in items.Properties()) if (q.Value is JObject it && IsStr(it["set"]) && S(it["set"]) == key) pieces.Add(it);
                var slots = pieces.ConvertAll(pp => pp["slot"]);
                if (pieces.Count != SET_PIECES) e(at + ": có " + pieces.Count + " món, cần đúng " + SET_PIECES);
                foreach (var v in slots) if (v != null && v.Type == JTokenType.String && Array.IndexOf(CAT_SLOTS, S(v)) >= 0 && Array.IndexOf(SET_SLOTS, S(v)) < 0) e(at + ": ô " + S(v) + " chưa thuộc bộ đồ, bộ chỉ có sáu vị trí");
                foreach (var s in SET_SLOTS) { int cnt = slots.FindAll(v => v != null && v.Type == JTokenType.String && S(v) == s).Count; if (cnt != 1) e(at + ": ô " + s + " có " + cnt + " món, cần đúng 1"); }
                foreach (var pp in pieces)
                {
                    if (!Eq(pp["equipmentScope"], x["equipmentScope"]) || !Eq(pp["branch"], x["branch"])) e(at + ": món " + Txt(pp["id"]) + " khác phạm vi hoặc nhánh với bộ");
                    bool on(JToken t) => t != null && t.Type == JTokenType.Boolean && t.Value<bool>();
                    if (on(x["isActive"]) && !on(pp["isActive"])) e(at + ": bộ đang dùng nhưng món " + Txt(pp["id"]) + " không dùng");
                }
            }
            return err;
        }
    }
}
