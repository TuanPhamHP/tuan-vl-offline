// Dòng thuộc tính của đồ JX2 (đợt 7a, chủ dự án duyệt ở trang "Duyệt thuộc tính đồ JX2" 22/12/2026). Nguồn: bảng item_attribute của
// server (Jx2Data/attrs.tsv, Tools/Jx2Gen/gen_items.py sinh), dòng cố định của từng mẫu ở cột "fixed" của bảng mẫu (item_inhesion_attr).
// JX2 quyết định dòng nào (bể theo item_attr_match của server), cấp mấy (1..7), ngẫu nhiên trong khoảng nào; từ 28/12/2026 trị số đúng bảng
// chia 10 như engine (dòng cố định, dòng bộ, dòng ngẫu nhiên; trước dòng ngẫu nhiên theo đường cong CURVE của game, dòng cố định của món
// thường nhân FIXED_K). Món có mã bộ chỉ có dòng cố định (Items.Fit). Năm thuộc tính gốc JX2 vào tiềm năng cùng nghĩa; Hút máu, Tốc chạy
// là dòng riêng của game còn giữ. Dòng kích hoạt khi đánh trúng giữ cách quy riêng của game. Dòng lõi chưa tính được (theo chiêu, hệ thống
// chưa có) vẫn hiện trên thẻ đồ nhưng không có tác dụng và không rơi ngẫu nhiên. Tài liệu: trang-bi-su-mon-chien-truong.md mục 8.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một dòng của bảng item_attribute: loại (magic), trị số a;b, cách sinh, điều kiện phát sinh, tỉ lệ cấp 1..7, giới hạn xuất hiện</summary>
    public sealed class AttrRow
    {
        public string Id, Magic, Desc, Group;
        /// <summary>Hiệu ứng 1 (Magic, A, B là bản sao của Magics[0], As[0], Bs[0]); một dòng có tới 3 hiệu ứng, miêu tả ghi /1, /2, /3</summary>
        public double A, B;
        public string[] Magics = new string[3];
        public double[] As = new double[3], Bs = new double[3];
        /// <summary>0 ngẫu nhiên trong khoảng của cấp, 1 cố định a + (cấp − 1)·b</summary>
        public int Flag;
        /// <summary>Điều kiện phát sinh: 0 khi mặc; 1, 2, 3, 5, 6 kích hoạt theo đòn đánh (chưa làm, đợt 7c)</summary>
        public int Trig;
        /// <summary>Tỉ lệ xuất hiện của cấp 1..7 (thang 1.000.000); tổng 0 là dòng chỉ có ở dạng cố định</summary>
        public double[] Rate = new double[7];
        /// <summary>
        /// Loại món (detail của JX2) chỉ được có, không được có dòng này; rỗng là không giới hạn. Bảng server ghi "a;b" là khoảng a tới b
        /// (item_attr_match.txt: "0;11" mọi vũ khí, "0;127" mọi món tức dòng chỉ có ở dạng cố định; dòng 133 ghi chỉ "3;6", không "4;5" là đao,
        /// thương), không phải danh sách hai số
        /// </summary>
        public int[] Only = new int[0], Not = new int[0];
        /// <summary>Nguồn: 1 chỉ từ kỹ năng sống (không rơi từ quái), 2 quái rơi, 0 không ghi</summary>
        public int Src;
        public double RateSum { get { double s = 0; foreach (var r in Rate) s += r; return s; } }
        /// <summary>Dòng kích hoạt khi đánh trúng (đợt 7c): xác suất mỗi lần trúng (0..1) và thời gian hiệu quả theo cấp 1..7 (giây; 0 là bảng gốc bỏ trống)</summary>
        public double Prob;
        public double[] Dur = new double[7];
        /// <summary>
        /// Dòng thuộc dải dòng ma pháp cổ điển (mã 1 tới 395, dải của item_attr_match.txt): chỉ các dòng này gieo ngẫu nhiên. Bảng server chỉ liệt kê
        /// dòng có giới hạn, nên dòng trong dải mà vắng mặt (tiềm năng 94 tới 98) gieo được trên mọi món; dòng sau dải chỉ ở dạng cố định
        /// </summary>
        public bool Match;
    }


    /// <summary>Một dòng cố định của mẫu: dòng gốc, cấp, và các hiệu ứng có tác dụng đã quy đổi (rỗng là dòng chưa có tác dụng)</summary>
    public sealed class FixedLine { public AttrRow Row; public int Lv; public Affix[] Live; }

    /// <summary>Một bộ đồ JX2 (suit_attribute): tên, số ô khác nhau các mẫu của bộ chiếm, dòng thưởng (mã dòng, cấp), cấp đồ thấp nhất của bộ</summary>
    public sealed class SuitDef
    {
        public string Id, Name;
        public int Slots;
        public List<(AttrRow Row, int Lv)> Lines = new List<(AttrRow, int)>();
        /// <summary>Hiệu ứng có tác dụng của từng dòng thưởng, quy đổi ở cấp đồ thấp nhất của bộ (Jx2Attrs.SuitLive tính lần đầu cần)</summary>
        internal Affix[][] Live;
    }

    public static class Jx2Attrs
    {
        public const string TSV = "jx2-attrs.tsv", SRC_TSV = "attrs.tsv";
        public static readonly Dictionary<string, AttrRow> BY_ID = new Dictionary<string, AttrRow>();
        public static bool Loaded => BY_ID.Count > 0;

        /// <summary>Nạp bảng từ nội dung tệp attrs.tsv; nạp lại thì thay bảng cũ (dòng cố định của mẫu tính lại lần sau)</summary>
        public static void Load(string tsv)
        {
            Unload();
            if (string.IsNullOrEmpty(tsv)) return;
            var ci = CultureInfo.InvariantCulture;
            foreach (var raw in tsv.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                var f = line.Split('\t'); if (f.Length < 18) continue;
                double N(int i) => double.TryParse(f[i], NumberStyles.Float, ci, out var v) ? v : 0;
                var r = new AttrRow { Id = f[0], Magic = f[1], A = N(2), B = N(3), Flag = (int)N(4), Trig = (int)N(5), Desc = f[6], Src = (int)N(16), Group = f[17] };
                for (int i = 0; i < 7; i++) r.Rate[i] = N(7 + i);
                r.Only = Ints(f[14]); r.Not = Ints(f[15]);
                r.Magics[0] = r.Magic; r.As[0] = r.A; r.Bs[0] = r.B;
                for (int i = 1; i < 3; i++) if (f.Length > 15 + 3 * i + 2 && f[15 + 3 * i].Length > 0) { r.Magics[i] = f[15 + 3 * i]; r.As[i] = N(16 + 3 * i); r.Bs[i] = N(17 + 3 * i); }
                if (f.Length > 31) { r.Prob = N(24) / 1000; for (int i = 0; i < 7; i++) r.Dur[i] = N(25 + i) / 18; }
                if (PROC_FIX.TryGetValue(r.Id, out var pf)) { r.Prob = pf.Prob; for (int i = 0; i < 7; i++) r.Dur[i] = pf.Dur; }
                // Dòng giảm phòng đối phương khi đánh trúng mà server ghi xác suất 50% thì kích mỗi lần trúng (chủ dự án chốt 02/01/2027: "tỉ lệ trừ
                // là 100% cho các dòng ghi rõ trừ thủ"); dòng ghi xác suất khác trong lời (25%, 30%) giữ nguyên, thời gian giữ theo bảng
                if (r.Trig == 5 && r.Prob == 0.5 && Array.IndexOf(DEF_DEC, r.Magic) >= 0) r.Prob = 1;
                if (f.Length > 32) { r.Match = f[32] == "1"; hasMatch = true; }
                BY_ID[r.Id] = r;
            }
        }
        public static void Unload() { BY_ID.Clear(); SUITS.Clear(); hasMatch = false; Reset(); }
        /// <summary>Bảng có cột match (attrs.tsv sinh từ 28/12/2026); bảng cũ không có thì không lọc theo cột này</summary>
        static bool hasMatch;
        /// <summary>Bỏ bộ đệm tính từ bảng mẫu (Jx2Items nạp lại hay bỏ bảng thì gọi)</summary>
        public static void Reset() { pools.Clear(); BatQuai.Reset(); SkillMods.Reset(); }
        /// <summary>Ô loại món của item_attr_match: một số, hay "a;b" là mọi số từ a tới b (trước 28/12/2026 đọc nhầm thành hai số a, b)</summary>
        static int[] Ints(string s)
        {
            if (string.IsNullOrEmpty(s)) return new int[0];
            var p = s.Split(';'); var l = new List<int>();
            if (p.Length == 2 && int.TryParse(p[0], out var a) && int.TryParse(p[1], out var b) && b >= a) { for (int v = a; v <= b; v++) l.Add(v); return l.ToArray(); }
            foreach (var x in p) if (int.TryParse(x, out var v)) l.Add(v);
            return l.ToArray();
        }
        public static AttrRow Get(string id) => id != null && BY_ID.TryGetValue(id, out var r) ? r : null;

        /// <summary>Đọc Jx2Data/attrs.tsv cạnh bảng mẫu (Editor, sim, test); không có tệp thì false</summary>
        public static bool LoadFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
            Load(File.ReadAllText(path)); return Loaded;
        }

        /* ---------- Bộ đồ (đợt 8, trang duyệt "Duyệt bộ đồ JX2" 22/12/2026) ---------- */

        public const string SUITS_TSV = "jx2-suits.tsv", SRC_SUITS = "suits.tsv";
        public static readonly Dictionary<string, SuitDef> SUITS = new Dictionary<string, SuitDef>();

        /// <summary>Nạp bảng bộ đồ (Jx2Data/suits.tsv: set, tên, số ô, mã:cấp,...); cần nạp bảng dòng thuộc tính trước</summary>
        public static void LoadSuits(string tsv)
        {
            SUITS.Clear();
            if (string.IsNullOrEmpty(tsv)) return;
            foreach (var raw in tsv.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                var f = line.Split('\t'); if (f.Length < 4) continue;
                var d = new SuitDef { Id = f[0], Name = f[1], Slots = int.TryParse(f[2], out var n) ? n : 0 };
                foreach (var pair in f[3].Split(','))
                {
                    var kv = pair.Split(':'); var r = Get(kv[0]); if (r == null) continue;
                    d.Lines.Add((r, kv.Length > 1 && int.TryParse(kv[1], out var lv) ? Math.Max(1, Math.Min(7, lv)) : 1));
                }
                if (d.Slots >= 2 && d.Lines.Count > 0) SUITS[d.Id] = d;
            }
        }
        public static bool LoadSuitsFile(string path) { if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false; LoadSuits(File.ReadAllText(path)); return SUITS.Count > 0; }

        /// <summary>Bộ của mẫu t; null là món không thuộc bộ nào có thưởng</summary>
        public static SuitDef SuitOf(ItemTpl t) => t != null && t.Set != 0 && SUITS.TryGetValue(Js.Num(t.Set), out var d) ? d : null;

        /// <summary>
        /// Số dòng thưởng đang bật khi mặc n ô của bộ (phương án chủ dự án chọn): từ 2 ô, số dòng × n / số ô của bộ làm tròn xuống;
        /// đủ bộ thì bật hết
        /// </summary>
        public static int SuitOn(SuitDef d, int n) => d == null || n < 2 ? 0 : n >= d.Slots ? d.Lines.Count : Math.Min(d.Lines.Count, d.Lines.Count * n / d.Slots);
        /// <summary>Số ô cần mặc để bật dòng thưởng thứ k (đếm từ 1)</summary>
        public static int SuitNeed(SuitDef d, int k) { for (int n = 2; n <= d.Slots; n++) if (SuitOn(d, n) >= k) return n; return d.Slots; }

        /// <summary>
        /// Hiệu ứng có tác dụng của dòng thưởng thứ i của bộ (quy đổi ở cấp đồ thấp nhất của bộ), đúng trị bảng server chia 10
        /// (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 1, mục 8)
        /// </summary>
        public static Affix[] SuitLive(SuitDef d, int i)
        {
            if (d.Live == null)
            {
                double lvl = double.MaxValue;
                foreach (var t in Jx2Items.ALL) if (t.Set != 0 && Js.Num(t.Set) == d.Id && t.Lvl < lvl) lvl = t.Lvl;
                if (lvl == double.MaxValue) lvl = 1;
                d.Live = new Affix[d.Lines.Count][];
                // Mọi bộ lấy đúng trị bảng chia 10 như engine (28/12/2026; trước chỉ bộ có ItemTpl.Line, bộ khác nhân SET_K 0,6)
                for (int k = 0; k < d.Lines.Count; k++) d.Live[k] = Line(d.Lines[k].Row, d.Lines[k].Lv, 0.5, lvl, 1, true).ToArray();
            }
            return d.Live[i];
        }

        /// <summary>
        /// Dòng thưởng thứ i của bộ có tác dụng trong game: có chỉ số (SuitLive) hay là dòng chỉnh chiêu game giải được (SkillMods, Game.GearMods
        /// đổ vào bảng chỉnh chiêu của yếu quyết); thẻ đồ ghi "(chưa có tác dụng)" khi false
        /// </summary>
        public static bool SuitLineLive(SuitDef d, int i) => SuitLive(d, i).Length > 0 || SkillMods.RowLive(d.Lines[i].Row, d.Lines[i].Lv);
        /// <summary>Dòng cố định f của mẫu có tác dụng: có chỉ số hay là dòng chỉnh chiêu game giải được (852 Liên Hoa Tâm Kinh của Liên Kiếm Diệu Dương…)</summary>
        public static bool FixedLineLive(FixedLine f) => f != null && (f.Live.Length > 0 || SkillMods.RowLive(f.Row, f.Lv));

        /// <summary>Chữ của dòng thưởng thứ i của bộ</summary>
        public static string SuitText(SuitDef d, int i) => RowText(d.Lines[i].Row, d.Lines[i].Lv, SuitLive(d, i));

        /* ---------- Loại dòng JX2 sang khóa chỉ số game ---------- */

        /// <summary>
        /// Loại dòng (magic) có tác dụng trong đợt này sang khóa chỉ số của game (Chars.CalcStats) và hệ số nhân thêm (dòng công nhỏ
        /// nhất, lớn nhất trên vũ khí tính nửa dòng sát thương). Loại không có ở đây là dòng chưa có tác dụng.
        /// </summary>
        static readonly Dictionary<string, (string K, double M)> MAGIC = new Dictionary<string, (string, double)>
        {
            ["state_life_max_point_add"] = ("hp", 1), ["state_life_max_percent_add"] = ("hpP", 1),
            ["state_neili_max_point_add"] = ("mp", 1), ["state_neili_max_percent_add"] = ("mpP", 1),
            ["state_p_attack_percent_add"] = ("patkP", 1), ["state_m_attack_percent_add"] = ("matkP", 1),
            ["state_damage_point"] = ("dmg", 1),
            ["state_inc_max_physics_damage"] = ("dmg", 0.5), ["state_inc_min_physics_damage"] = ("dmg", 0.5),
            ["state_inc_max_neili_damage"] = ("dmg", 0.5), ["state_inc_min_neili_damage"] = ("dmg", 0.5),
            ["state_o_defence_point_add"] = ("pdef", 1), ["state_i_defence_point_add"] = ("mdef", 1),
            // Ba lớp phòng của engine (docs/thiet-ke/co-che-lech-29-12.md mục 5, bo-nao-do/1-nen-tang-thuoc-tinh.md mục 1.4): *_parmor_poi_* là tỉ
            // lệ phòng ("Phòng ngự ngoại công ±x%", Stats.PdefP, MdefP); *_parmor_per_* là phần trăm phòng thủ trang bị ("Trang bị phòng ngự ngoại
            // công ±x%", cùng lớp với điều chỉnh phòng ngự hệ phái, Chars.CalcStats nhân vào điểm phòng của giáp đúng loại; trước 29/12/2026 quy
            // nhầm vào tỉ lệ phòng); tỉ lệ phòng cộng thêm (dòng bộ 493–495) trước chưa có tác dụng
            ["state_physical_parmor_poi_add"] = ("pdefP", 1), ["state_magic_parmor_poi_add"] = ("mdefP", 1),
            ["state_physical_parmor_per_add"] = ("pdefEq", 1), ["state_magic_parmor_per_add"] = ("mdefEq", 1),
            // "Ngoại phòng −x%" (hiệu ứng 2 của dòng là Ngoại công +%), bản nội công
            ["state_physical_parmor_poi_dec"] = ("pdefP", -1), ["state_magic_parmor_poi_dec"] = ("mdefP", -1),
            // tốc thi triển (chiêu) tách khỏi tốc đánh (đòn thường), chủ dự án chốt 24/12/2026
            ["state_burst_enhance_rate"] = ("burst", 1), ["state_attack_speed_add"] = ("haste", 1),
            ["state_accuracy_point_increase"] = ("accR", 1), ["state_dodge_point_increase"] = ("dodgeR", 1),
            // Điểm Bạo Kích cộng vào xác suất bạo kích như engine SO2GameSvrD (mỗi điểm 1%; trước quy sang sát thương chí mạng, chủ dự án chốt
            // sửa theo server 25/12/2026)
            ["state_max_damage"] = ("crit", 1), ["state_critical_hit_rate"] = ("crit", 1), ["state_critical_point_increase"] = ("crit", 1),
            ["state_element_metal_defend_point_add"] = ("res_kim", 1), ["state_element_wood_defend_point_add"] = ("res_moc", 1),
            ["state_element_water_defend_point_add"] = ("res_thuy", 1), ["state_element_fire_defend_point_add"] = ("res_hoa", 1),
            ["state_element_earth_defend_point_add"] = ("res_tho", 1), ["state_element_all_defend_point_add"] = ("res", 1),
            ["state_life_percent_per10s_anytime"] = ("hpRegP", 1), ["state_neili_percent_per10s_anytime"] = ("mpRegP", 1),
            // Kháng choáng và chống từng loại khống chế gộp vào kháng khống chế; "Đồng đội tránh hỗn loạn..." tính cho bản thân (chơi một mình)
            ["state_interrupt_rate_dec"] = ("ccRes", 1), ["state_diffuse_skill_effect"] = ("ccRes", 1),
            ["state_slow_immune"] = ("ccRes", 1), ["state_attack_burst_dec_immune"] = ("ccRes", 1), ["state_knockback_immune"] = ("ccRes", 1),
            ["state_knockdown_immune"] = ("ccRes", 1), ["state_paralysis_immune"] = ("ccRes", 1), ["state_vertigo_immune"] = ("ccRes", 1),
            ["state_fetter_immune"] = ("ccRes", 1), ["state_confusion_immune"] = ("ccRes", 1), ["state_sleep_immune"] = ("ccRes", 1),
            ["state_poison_defence"] = ("dotRed", 1), ["state_ignore_poison_damage"] = ("dotRed", 1),
            ["state_medicine_time_increase"] = ("potDur", 1), ["state_inc_exp_gain"] = ("xpP", 1),
            ["state_add_strength"] = ("coluc", 1), ["state_add_energy"] = ("noinang", 1), ["state_add_vitality"] = ("thechat", 1),
            ["state_add_dexterity"] = ("phanxa", 1), ["state_add_observe"] = ("cambien", 1), ["state_add_allability"] = ("allPot5", 1),
            // Đợt 7b: chỉ số mới ở lõi (Stats.Thorns, Pen, HalfDmg, ManaCost, ManaLeech, KillHp, KillMp)
            ["state_physic_damage_rebound"] = ("thorns", 1), ["state_ignore_defence"] = ("pen", 1), ["state_receive_half_damage"] = ("halfDmg", 1),
            ["state_mana_cost_reduce"] = ("manaCost", 1), ["state_damage_to_mana"] = ("manaLeech", 1),
            ["state_add_life_immd"] = ("killHp", 1), ["state_add_neili_immd"] = ("killMp", 1),
            // Mật Tịch (đợt MT2): cộng điểm vào dòng hỗ trợ của cuốn đang mang
            ["state_add_book_attribute_value"] = ("bookAdd", 1),
            // Thể lực, thọ thương theo engine SO2GameSvrD (chủ dự án chốt mở trên đồ thường 25/12/2026): trị đúng bảng (khóa Raw của CURVE)
            ["state_stamina_max_point_add"] = ("staminaPt", 1), ["state_stamina_max_percent_add"] = ("staminaP", 1),
            ["state_fast_recovery"] = ("fastRec", 1), ["state_retrusive_rate_add"] = ("retrRate", 1),
            // Xác suất xuất chiêu cộng thẳng vào xác suất lên tầng 2, tầng 3 của mọi chiêu như Khởi Vũ (chủ dự án chốt 29/12/2026)
            ["state_cast_technique_rate"] = ("tierP", 1),
            // Bỏ qua né tránh đối phương (dòng bộ chiến trường 326; chủ dự án chốt 29/12/2026 bỏ luật người chơi đánh luôn trúng): xác suất mỗi đòn
            // không bị né (Game.Hit)
            ["state_ignore_dodge"] = ("ignDodge", 1),
            // Miễn dịch phá phòng (người bị đánh gieo trước, trúng thì đòn đó không bỏ qua phòng ngự, Game.Hit): dùng chung cho châu, Kim Xà, Uẩn Linh
            // chuyển sinh và đồ (13243, 14228); trước chỉ châu có (ThuongHai.ALIAS)
            ["state_ignore_ignore_defence"] = ("ignIgnDef", 1),
            // Thời gian hỗ trợ tấn công, phòng thủ tăng (chủ dự án chốt 31/12/2026): dòng đồ thường 41, 42 (vũ khí), 292, 293, 13022, 13023 và
            // dòng ghép (852, 13012, 13325, 13581, 13705); trước chỉ châu, Kim Xà, Bát Quái, Kinh mạch có. Người tung đọc khi đặt tăng sức có
            // Style1 8 (tấn công), 10 (phòng thủ) theo skills.txt (ThuongHai.BuffTimeK)
            ["state_attack_buff_time"] = ("atkBuffT", 1), ["state_defence_buff_time"] = ("defBuffT", 1),
        };
        /// <summary>Khóa chỉ số của game và hệ số của một loại hiệu ứng JX2 (MAGIC); false là loại chưa có tác dụng</summary>
        public static bool MagicKey(string magic, out string key, out double m)
        {
            if (magic != null && MAGIC.TryGetValue(magic, out var x)) { key = x.K; m = x.M; return true; }
            key = null; m = 0; return false;
        }
        /// <summary>
        /// Dòng kích hoạt khi đánh trúng, tác dụng lên địch (điều kiện 5, đợt 7c) sang kiểu hiệu ứng (Game.ApplyProc): độc sát theo phần công
        /// mỗi giây, làm chậm chạy, làm chậm đòn, choáng (gây mê, gây ngủ, loạn trí cũng tính là choáng), định thân, giảm phòng, giảm công.
        /// Giảm thuộc tính, hút nội lực, hủy sinh lực của địch chưa làm (quái không có các chỉ số đó)
        /// </summary>
        /// <remarks>
        /// Giảm phòng tách ngoại, nội và đúng lớp phòng của engine (chủ dự án chốt 29/12/2026 "sửa hết"; trước gộp một kiểu defdown giảm phần
        /// trăm điểm phòng cả hai loại): *_parmor_poi_dec là tỉ lệ phòng ("Phòng ngự ngoại công −x%", phần trăm giảm sát thương trực tiếp),
        /// *_parmor_per_dec là phần trăm phòng thủ trang bị ("Trang bị phòng ngự ngoại công −x%", game nhân vào điểm phòng), *_def_point_dec,
        /// neili_defence_point_dec là điểm phòng [S: jx2-combat-formula README mục magic phòng ngự, bo-nao-do/1-nen-tang-thuoc-tinh.md]
        /// </remarks>
        static readonly Dictionary<string, string> PROC = new Dictionary<string, string>
        {
            ["state_poison_damage"] = "poison", ["state_gu_poison_damage"] = "poison",
            ["state_slow"] = "slow", ["state_attack_speed_dec"] = "atkslow",
            ["state_vertigo"] = "stun", ["state_paralysis"] = "stun", ["state_sleep"] = "stun", ["state_confusion"] = "stun",
            ["state_fetter"] = "root",
            ["state_physical_parmor_poi_dec"] = "pdefrdown", ["state_magic_parmor_poi_dec"] = "mdefrdown",
            ["state_physical_parmor_per_dec"] = "pdefdown", ["state_magic_parmor_per_dec"] = "mdefdown",
            ["state_physical_def_point_dec"] = "pdefptdown", ["state_neili_defence_point_dec"] = "mdefptdown",
            ["state_p_attack_percent_dec"] = "atkdown",
        };
        /// <summary>
        /// Kiểu hiệu ứng kích hoạt (Game.ApplyProc, ProcLine.Kind) của loại hiệu ứng JX2 magic theo bảng PROC, dùng chung cho mọi nguồn có dòng
        /// kích hoạt khi đánh trúng lên đối phương (dòng đồ, Thương Hải Châu, sau này Kim Xà, dưỡng thành): cùng magic thì cùng lớp phòng, cùng
        /// loại (docs/thiet-ke/co-che-lech-29-12.md mục 5). Trả null khi game chưa có kiểu cho magic đó (xuyên hộ giáp, giảm thuộc tính…).
        /// Cách dùng: nguồn nào lưu khóa riêng trên món thì lấy kiểu theo magic của dòng (không theo khóa lưu, để món cũ tự đúng), rồi dựng
        /// <c>new ProcLine { Kind = kind, V = độ lớn, Chance, Dur, Id }</c> không có Buff mẫu cho ApplyProc gắn. Riêng "poison" của ApplyProc
        /// tính theo phần công (đơn vị đường cong của đồ thường), nguồn ghi độc sát theo điểm mỗi giây thì tự dựng Buff mẫu
        /// </summary>
        public static string ProcKind(string magic) => magic != null && PROC.TryGetValue(magic, out var kind) ? kind : null;
        /// <summary>
        /// Xác suất (phần), số giây hiệu quả ghi đè cho dòng kích hoạt theo mã dòng (chủ dự án chốt 29/12/2026): "Tấn công khiến ngoại phòng đối
        /// phương −x%" (63), "… nội phòng …" (64) kích mỗi lần đánh trúng, 10 giây; server ghi xác suất 500 (50%), 180 khung. Áp lúc nạp bảng nên
        /// mọi nơi dùng dòng (dòng ngẫu nhiên, dòng cố định của mẫu, thưởng bộ, Bát Quái) và chữ trên thẻ đồ đều theo
        /// </summary>
        static readonly Dictionary<string, (double Prob, double Dur)> PROC_FIX = new Dictionary<string, (double, double)>
        {
            ["63"] = (1, 10), ["64"] = (1, 10),
        };
        /// <summary>Hiệu ứng giảm phòng đối phương (điểm, tỉ lệ, phần trăm điểm; ngoại, nội) của dòng kích hoạt khi đánh trúng</summary>
        static readonly string[] DEF_DEC =
        {
            "state_physical_def_point_dec", "state_neili_defence_point_dec", "state_physical_parmor_poi_dec", "state_magic_parmor_poi_dec",
            "state_physical_parmor_per_dec", "state_magic_parmor_per_dec",
        };
        /// <summary>Hiệu ứng phát sinh khi hạ địch (điều kiện 2) mà lõi đã tính: giết địch hồi sinh lực, nội lực</summary>
        static readonly HashSet<string> ON_KILL = new HashSet<string> { "state_add_life_immd", "state_add_neili_immd" };

        /// <summary>Khóa chỉ số game của hiệu ứng i của dòng (chỉ dòng phát sinh khi mặc); null là hiệu ứng chưa có tác dụng</summary>
        public static string KeyAt(AttrRow r, int i)
        {
            if (r == null || r.Magics[i] == null) return null;
            if (r.Trig == 5) { var kind = ProcKind(r.Magics[i]); return kind != null ? "proc_" + kind : null; }
            return (r.Trig == 0 || (r.Trig == 2 && ON_KILL.Contains(r.Magics[i]))) && MAGIC.TryGetValue(r.Magics[i], out var m) ? m.K : null;
        }
        /// <summary>Thời gian hiệu quả (giây) của dòng r ở cấp n; bảng gốc bỏ trống cấp đó thì lấy cấp gần nhất có số, không có số nào thì 2 giây</summary>
        public static double DurAt(AttrRow r, int n)
        {
            int k = Math.Max(1, Math.Min(7, n)) - 1;
            for (int d = 0; d < 7; d++) { if (k + d < 7 && r.Dur[k + d] > 0) return r.Dur[k + d]; if (k - d >= 0 && r.Dur[k - d] > 0) return r.Dur[k - d]; }
            return 2;
        }
        /// <summary>Khóa của hiệu ứng chính (hiệu ứng 1): dòng ngẫu nhiên chỉ rút dòng có hiệu ứng chính có tác dụng</summary>
        public static string KeyOf(AttrRow r) => KeyAt(r, 0);

        /// <summary>Một khóa chỉ số game: tên hiển thị (dòng riêng của game, tiềm năng), có phải phần trăm, trần theo cấp đồ</summary>
        /// <summary>Khóa chỉ số của dòng: tên, phần hay điểm, trần theo cấp đồ; Raw là lấy đúng trị bảng server chia RAW_DIV (không theo trần)</summary>
        public sealed class KeyDef { public string Name; public bool Pct; public Func<double, double> Max; public bool Raw; }
        static KeyDef D(string name, bool pct, Func<double, double> max) => new KeyDef { Name = name, Pct = pct, Max = max };
        static KeyDef R(string name, bool pct) => new KeyDef { Name = name, Pct = pct, Max = l => 0, Raw = true };
        /// <summary>Engine chia trị dòng trong item_attribute.txt cho 10 (khóa Raw)</summary>
        public const double RAW_DIV = 10;
        /// <summary>
        /// Trị số lớn nhất của một dòng ở cấp đồ l (dòng cấp trần, lăn tối đa). Khóa đã có trong game giữ đúng trần cũ của Items.AFFIX;
        /// khóa mới đặt theo cỡ chỉ số gốc của đồ cùng cấp. Phần trăm ghi dạng phần (0,05 là 5%)
        /// </summary>
        public static readonly Dictionary<string, KeyDef> CURVE = new Dictionary<string, KeyDef>
        {
            ["hp"] = D("Sinh lực", false, l => 6 + 2 * l), ["hpP"] = D("Sinh lực", true, l => 0.04 + l * 0.0015),
            ["mp"] = D("Nội lực", false, l => 4 + 1.2 * l), ["mpP"] = D("Nội lực", true, l => 0.04 + l * 0.0015),
            ["patkP"] = D("Công kích ngoại công", true, l => 0.04 + l * 0.0014), ["matkP"] = D("Công kích nội công", true, l => 0.04 + l * 0.0014),
            ["dmg"] = D("Sát thương", false, l => 2 + 0.6 * l),
            ["pdef"] = D("Ngoại phòng", false, l => 2 + 0.8 * l), ["mdef"] = D("Nội phòng", false, l => 2 + 0.8 * l),
            ["pdefP"] = D("Ngoại phòng", true, l => 0.06 + l * 0.002), ["mdefP"] = D("Nội phòng", true, l => 0.06 + l * 0.002),
            ["haste"] = D("Tốc độ đánh", true, l => 0.03 + l * 0.0008), ["burst"] = D("Tốc độ xuất chiêu", true, l => 0.03 + l * 0.0008),
            ["accR"] = D("Chính xác", false, l => 3 + l), ["dodgeR"] = D("Né tránh", false, l => 3 + l),
            ["crit"] = D("Chí mạng", true, l => 0.02 + l * 0.0006), ["critD"] = D("Sát thương chí mạng", true, l => 0.08 + l * 0.003),
            ["res_kim"] = D("Kháng kim", true, l => 0.03 + l * 0.0008), ["res_moc"] = D("Kháng mộc", true, l => 0.03 + l * 0.0008),
            ["res_thuy"] = D("Kháng thủy", true, l => 0.03 + l * 0.0008), ["res_hoa"] = D("Kháng hỏa", true, l => 0.03 + l * 0.0008),
            ["res_tho"] = D("Kháng thổ", true, l => 0.03 + l * 0.0008), ["res"] = D("Kháng ngũ hành", true, l => 0.02 + l * 0.0006),
            ["hpRegP"] = D("Mỗi 10 giây hồi sinh lực", true, l => 0.004 + l * 0.0001), ["mpRegP"] = D("Mỗi 10 giây hồi nội lực", true, l => 0.004 + l * 0.0001),
            ["ccRes"] = D("Kháng khống chế", true, l => 0.02 + l * 0.0006), ["dotRed"] = D("Giảm độc sát", true, l => 0.03 + l * 0.001),
            ["healIn"] = D("Hiệu quả thương dược", true, l => 0.03 + l * 0.001), ["potDur"] = D("Hiệu quả thương dược", true, l => 0.03 + l * 0.001), ["xpP"] = D("Kinh nghiệm nhận", true, l => 0.03 + l * 0.0008),
            // Tiềm năng: trần như dòng tiềm năng cũ; Tất cả thuộc tính cộng mỗi tiềm năng nửa dòng đơn lẻ (5 tiềm năng ghép JX2, bản Cao cả 8)
            ["coluc"] = D("Sức Mạnh", false, l => 2 + l * 0.5), ["noinang"] = D("Nội Công", false, l => 2 + l * 0.5),
            ["thechat"] = D("Dẻo Dai", false, l => 2 + l * 0.5), ["khihai"] = D("Khí Hải", false, l => 2 + l * 0.5),
            ["phanxa"] = D("Thân Pháp", false, l => 2 + l * 0.5), ["cambien"] = D("Linh Hoạt", false, l => 2 + l * 0.5),
            ["ychi"] = D("Ý Chí", false, l => 2 + l * 0.5), ["mayman"] = D("May Mắn", false, l => 2 + l * 0.5),
            ["allPot5"] = D("Tất cả thuộc tính", false, l => 1 + l * 0.25), ["allPot8"] = D("(Cao) Tất cả thuộc tính", false, l => 1 + l * 0.25),
            // Đợt 7b
            ["thorns"] = D("Phản đòn sát thương", true, l => 0.03 + l * 0.001), ["pen"] = D("Bỏ qua phòng ngự đối phương", true, l => 0.03 + l * 0.0008),
            ["halfDmg"] = D("Xác suất giảm nửa thọ thương", true, l => 0.03 + l * 0.0008), ["manaCost"] = D("Giảm tiêu hao nội lực", true, l => 0.03 + l * 0.001),
            ["manaLeech"] = D("Chuyển hóa sát thương thành nội lực", true, l => 0.01 + l * 0.0003),
            ["killHp"] = D("Giết chết kẻ địch, hồi sinh lực", false, l => 5 + l * 1.5), ["killMp"] = D("Giết chết kẻ địch, hồi nội lực", false, l => 2 + l * 0.6),
            // Hỗ trợ mật tịch: điểm phần trăm cộng thẳng vào dòng hỗ trợ (JX2 10 tới 80), trần theo cấp dòng
            ["bookAdd"] = D("Hỗ trợ mật tịch", false, l => 10 + l * 10),
            // Đợt 7c, dòng kích hoạt khi đánh trúng: độc sát là phần công mỗi giây; làm chậm là phần (theo bảng gốc, trần 60%); choáng, định thân là
            // số giây (theo bảng gốc); giảm phòng thủ, giảm công là phần
            ["proc_poison"] = D("Kèm theo độc sát", true, l => 0.04 + l * 0.001), ["proc_slow"] = D("Làm chậm", true, l => 0.5),
            ["proc_atkslow"] = D("Làm chậm đòn", true, l => 0.5), ["proc_stun"] = D("Gây choáng", false, l => 2), ["proc_root"] = D("Định thân", false, l => 2),
            ["proc_defdown"] = D("Giảm phòng thủ đối phương", true, l => 0.03 + l * 0.001), ["proc_atkdown"] = D("Giảm sức chiến đấu đối phương", true, l => 0.03 + l * 0.001),
            // Giảm phòng tách ngoại, nội (29/12/2026, PROC): tỉ lệ phòng, phần trăm điểm phòng là phần theo trần cũ của proc_defdown; điểm phòng
            // lấy đúng trị bảng chia RAW_DIV như engine (khóa Raw: game trước quy ra phần trăm, không có đường cong điểm)
            ["proc_pdefrdown"] = D("Giảm tỉ lệ ngoại phòng đối phương", true, l => 0.03 + l * 0.001), ["proc_mdefrdown"] = D("Giảm tỉ lệ nội phòng đối phương", true, l => 0.03 + l * 0.001),
            ["proc_pdefdown"] = D("Giảm ngoại phòng đối phương", true, l => 0.03 + l * 0.001), ["proc_mdefdown"] = D("Giảm nội phòng đối phương", true, l => 0.03 + l * 0.001),
            ["proc_pdefptdown"] = R("Giảm điểm ngoại phòng đối phương", false), ["proc_mdefptdown"] = R("Giảm điểm nội phòng đối phương", false),
            // Dòng riêng của game giữ lại (chủ dự án: bỏ Tiền rơi, giữ Hút máu, Tốc chạy)
            ["leech"] = D("Hút máu", true, l => 0.01 + l * 0.0003), ["speed"] = D("Tốc độ chạy", true, l => 0.04 + l * 0.0008),
            // Khóa theo công thức engine SO2GameSvrD (docs/thiet-ke/thuong-hai-chau.md mục 7) cho dòng Thương Hải Châu, Kim Xà, Văn Sức: chỉ
            // để biết tên và là phần hay điểm; MAGIC của đồ thường chưa trỏ tới các khóa này nên đường cong không dùng
            ["staminaPt"] = R("Thể lực tối đa", false), ["staminaP"] = R("Thể lực tối đa", true),
            ["retrRate"] = R("Đánh ngã đối phương", true), ["fastRec"] = R("Giảm thời gian trúng thương", true),
            ["tierP"] = R("Xác suất xuất chiêu", true), ["ignDodge"] = R("Bỏ qua né tránh đối phương", true),
            // Thời gian hỗ trợ tấn công, phòng thủ tăng: dòng đồ thường lấy đúng trị bảng chia RAW_DIV như châu, Kim Xà (dòng 41 cấp 1 là 5%)
            ["atkBuffT"] = R("Thời gian hỗ trợ tấn công tăng", true), ["defBuffT"] = R("Thời gian hỗ trợ phòng thủ tăng", true),
            ["spatter"] = D("Tấn công phạm vi", true, l => 0),
            ["phaDich"] = D("Điểm Phá Địch", false, l => 0), ["voCu"] = D("Điểm Vô Cụ", false, l => 0),
            ["critDef"] = D("Phòng thủ bạo kích", true, l => 0), ["critDRes"] = D("Giảm sát thương bạo kích", true, l => 0),
            ["ignHalf"] = D("Bỏ qua giảm thọ thương", true, l => 0), ["ignIgnDef"] = R("Xác suất miễn dịch phá phòng", true),
            // Phần trăm phòng thủ trang bị (state_*_parmor_per_add, 29/12/2026): trị bảng chia 10 như engine, Chars.CalcStats nhân vào điểm phòng của
            // giáp đúng loại, cùng lớp với điều chỉnh phòng ngự hệ phái
            ["pdefEq"] = R("Trang bị ngoại phòng", true), ["mdefEq"] = R("Trang bị nội phòng", true),
            // Dòng tự tăng khi bị đánh trúng của Kim Xà, dưỡng thành (KimXa.HURT_K, vòng V4 29/12/2026): chỉ để biết tên và là phần hay điểm, không cộng
            // vào chỉ số (Game.CharProcs dựng hiệu ứng khi bị đánh)
            ["procs_dodge"] = R("Bị đánh tăng né tránh", false), ["procs_speed"] = R("Bị đánh tăng tốc chạy", true),
        };
        /// <summary>Năm tiềm năng ghép với thuộc tính gốc JX2 (dòng Tất cả thuộc tính cộng vào đây)</summary>
        public static readonly string[] POT5 = { "coluc", "noinang", "thechat", "phanxa", "cambien" };

        /// <summary>Dòng riêng của game rơi ngẫu nhiên cùng dòng JX2: khóa và ô được có (null là mọi ô); bản Cao chỉ từ phẩm Cực phẩm</summary>
        /// <remarks>
        /// 28/12/2026 bỏ Khí Hải, Ý Chí, May Mắn, (Cao) Tất cả thuộc tính: server không có các dòng này (chủ dự án: "các option đồ vẫn sai").
        /// Giữ Hút máu, Tốc chạy theo lời chủ dự án trước đó ("bỏ Tiền rơi, giữ Hút máu, Tốc chạy") [Đ]
        /// </remarks>
        static readonly (string K, string[] Slots, double MinQ)[] OWN =
        {
            ("leech", new[] { "weapon", "ring" }, 0), ("speed", new[] { "pants" }, 0),
        };

        /// <summary>Cấp dòng cao nhất có thể ở cấp đồ lvl (trang duyệt: cấp 1–9 tối đa 2, 10–19 cấp 3, 20–34 cấp 4, 35–49 cấp 5, 50–64 cấp 6, từ 65 cấp 7)</summary>
        public static int CapLevel(double lvl) => lvl < 10 ? 2 : lvl < 20 ? 3 : lvl < 35 ? 4 : lvl < 50 ? 5 : lvl < 65 ? 6 : 7;
        /// <summary>Khoảng trị số gốc JX2 của cấp n: cấp 1 từ a/2 tới a, cấp n từ a + (n−2)·b tới a + (n−1)·b; dòng cố định (Flag 1) là a + (n−1)·b</summary>
        public static double RawMin(AttrRow r, int n, int i = 0) => r.Flag == 1 ? RawMax(r, n, i) : n <= 1 ? r.As[i] / 2 : r.As[i] + (n - 2) * r.Bs[i];
        public static double RawMax(AttrRow r, int n, int i = 0) => n <= 1 ? r.As[i] : r.As[i] + (n - 1) * r.Bs[i];

        /// <summary>
        /// Hệ số dòng của ngoại trang (ThoiTrang.UlEffect, ChuyenSinhTrang: thoi-trang.md mục 9 chọn nhân 0,6 vì bản gốc quá mạnh). Từ 28/12/2026
        /// đồ mặc (dòng cố định, dòng bộ, dòng ngẫu nhiên) không nhân hệ số này nữa
        /// </summary>
        public const double FIXED_K = 0.6;

        /// <summary>
        /// Các hiệu ứng có tác dụng của dòng JX2 r cấp n, lăn roll trong [0, 1], trên món cấp lvl: mỗi hiệu ứng một Affix cùng mã dòng J,
        /// cấp L, số thứ tự I. Hiệu ứng chưa có tác dụng thì bỏ (thẻ đồ vẫn in theo lời gốc)
        /// </summary>
        public static List<Affix> Line(AttrRow r, int n, double roll, double lvl, double k = 1, bool useRaw = false)
        {
            var res = new List<Affix>();
            if (r == null) return res;
            for (int i = 0; i < 3; i++)
            {
                var key = KeyAt(r, i); if (key == null || !CURVE.TryGetValue(key, out var d)) continue;
                double top = RawMax(r, CapLevel(lvl), i); if (!(top > 0)) continue;
                double rv = RawMin(r, n, i) + (RawMax(r, n, i) - RawMin(r, n, i)) * Math.Max(0, Math.Min(1, roll));
                // Dòng kích hoạt: trị là độ lớn hiệu ứng lên đối phương, không nhân hệ số của MAGIC (MAGIC ghi state_*_parmor_poi_dec −1 cho dòng
                // tự trừ phòng khi mặc; trước 29/12/2026 dòng kích hoạt 63, 64, 90 ra trị âm nên Buff "giảm phòng" thành tăng phòng của địch)
                double mk = key.StartsWith("proc_", StringComparison.Ordinal) ? 1 : MAGIC.TryGetValue(r.Magics[i], out var mm) ? mm.M : 1;
                // Khóa Raw (thể lực, thọ thương) hay món trang bị theo bộ (raw): đúng trị bảng chia RAW_DIV như engine, khóa phần trăm chia thêm
                // 100; dòng kích hoạt khi đánh trúng giữ cách quy riêng của nó
                bool asRaw = d.Raw || (useRaw && !key.StartsWith("proc_", StringComparison.Ordinal));
                double v = asRaw ? rv / RAW_DIV / (d.Pct ? 100 : 1) * mk * k : d.Max(lvl) * mk * rv / top * k;
                // Kích hoạt khi trúng: làm chậm lấy phần từ bảng gốc (500 là 50%), choáng, định thân lấy số giây của cấp
                if (key == "proc_slow" || key == "proc_atkslow") v = Math.Max(0.1, Math.Min(0.6, RawMax(r, n, i) / 1000));
                else if (key == "proc_stun" || key == "proc_root") v = DurAt(r, n);
                // Điểm theo trị bảng (hệ số k = 1): làm tròn số server rồi mới nhân hệ số của MAGIC, để chữ in đúng số server (dòng công nhỏ nhất,
                // lớn nhất trên vũ khí tính nửa dòng sát thương: số server 15 vào chỉ số 7,5 chứ không làm tròn thành 8 rồi in 16)
                if (asRaw && !d.Pct && k == 1 && !key.StartsWith("proc_", StringComparison.Ordinal) && mk != 0)
                {
                    double sv = v / mk; v = Math.Sign(sv) * Math.Max(1, Js.Round(Math.Abs(sv))) * mk;
                }
                // Dòng server ghi điểm (lời không có % sau chỗ số: "Giảm độc sát /1", "+/1 điểm kháng thuộc tính hỏa", "Bạo kích +/1") mà game tính
                // bằng phần (mỗi điểm 1%): làm tròn số điểm của server rồi mới quy ra phần, chữ in số điểm (PtDesc)
                else if (asRaw && d.Pct && k == 1 && !key.StartsWith("proc_", StringComparison.Ordinal) && mk != 0 && PtDesc(r, i))
                {
                    double sv = v / mk * 100; v = Math.Sign(sv) * Math.Max(1, Js.Round(Math.Abs(sv))) / 100 * mk;
                }
                else v = d.Pct ? Math.Round(v, 4) : key.StartsWith("proc_", StringComparison.Ordinal) ? Math.Round(v, 2) : Math.Sign(v) * Math.Max(1, Js.Round(Math.Abs(v)));
                res.Add(new Affix { K = key, V = v, J = r.Id, L = n, I = i > 0 ? i : (double?)null });
            }
            return res;
        }

        /// <summary>Dòng cố định của mẫu t (cột "fixed"), quy đổi một lần rồi giữ trong mẫu; bảng thuộc tính chưa nạp thì rỗng</summary>
        public static List<FixedLine> FixedOf(ItemTpl t)
        {
            if (t == null || !Loaded) return EMPTY;
            if (t.FixedLines != null) return t.FixedLines;
            var l = new List<FixedLine>();
            if (!string.IsNullOrEmpty(t.Fixed))
                foreach (var pair in t.Fixed.Split(','))
                {
                    var kv = pair.Split(':'); var r = Get(kv[0]); if (r == null) continue;
                    int n = kv.Length > 1 && int.TryParse(kv[1], out var x) ? Math.Max(1, Math.Min(7, x)) : 1;
                    // Mọi mẫu lấy đúng trị bảng server chia 10 như engine (28/12/2026; trước chỉ món theo bộ có ItemTpl.Line, món khác nhân FIXED_K
                    // 0,6 trên đường cong của game, như đồ Tàng Kiếm)
                    l.Add(new FixedLine { Row = r, Lv = n, Live = Line(r, n, 0.5, t.Lvl, 1, true).ToArray() });
                }
            var live = new List<Affix>(); foreach (var f in l) live.AddRange(f.Live);
            t.FixedLive = live.ToArray();
            return t.FixedLines = l;
        }
        static readonly List<FixedLine> EMPTY = new List<FixedLine>();
        static readonly Affix[] NONE = new Affix[0];
        /// <summary>Phần có tác dụng của dòng cố định (CalcStats đọc mỗi lần, không cấp phát)</summary>
        public static Affix[] FixedLive(ItemTpl t) { if (t == null || !Loaded) return NONE; if (t.FixedLive == null) FixedOf(t); return t.FixedLive ?? NONE; }

        /* ---------- Dòng ngẫu nhiên ---------- */

        static readonly Dictionary<string, List<AttrRow>> pools = new Dictionary<string, List<AttrRow>>();

        /// <summary>
        /// Dòng JX2 rơi được trên món ô slot, loại detail: dòng có tỉ lệ, phát sinh khi mặc, có tác dụng, đúng giới hạn loại món của server,
        /// không phải dòng chỉ từ kỹ năng sống; mỗi loại lấy một dòng đại diện (tổng tỉ lệ lớn nhất)
        /// </summary>
        static List<AttrRow> Pool(string slot, int detail)
        {
            string key = slot + "|" + detail;
            if (pools.TryGetValue(key, out var l)) return l;
            var best = new Dictionary<string, AttrRow>();
            foreach (var r in BY_ID.Values)
            {
                // Bể dòng theo server (item_attr_match.txt): dòng có tỉ lệ, không chỉ từ kỹ năng sống, đúng giới hạn loại món. Trước 28/12/2026 còn
                // lọc theo loại dòng từng thấy cố định trên ô (MagicOfSlot), không phải luật server. Dòng game chưa có tác dụng thì bỏ [Đ]
                // Chỉ dòng trong dải của item_attr_match gieo ngẫu nhiên (mã 1..395); dòng thêm sau cho đồ vàng, bộ, hệ khác (13014 Gân cốt 250;100…) chỉ ở
                // dạng cố định [Đ: engine chưa đọc]
                if (r.RateSum <= 0 || KeyOf(r) == null || r.Src == 1 || (hasMatch && !r.Match)) continue;
                if (r.Only.Length > 0 && Array.IndexOf(r.Only, detail) < 0) continue;
                if (Array.IndexOf(r.Not, detail) >= 0) continue;
                if (!best.TryGetValue(r.Magic, out var o) || r.RateSum > o.RateSum || (r.RateSum == o.RateSum && string.CompareOrdinal(r.Id, o.Id) < 0)) best[r.Magic] = r;
            }
            l = new List<AttrRow>(best.Values);
            l.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            return pools[key] = l;
        }

        static double Weight(AttrRow r, int cap) { double s = 0; for (int i = 0; i < cap && i < 7; i++) s += r.Rate[i]; return s; }
        /// <summary>
        /// Các dòng Roll gieo được trên món mẫu t cấp lvl, phẩm chất q (bể dòng của ô, tỉ lệ khác 0 ở các cấp tới CapLevel) và khóa dòng riêng
        /// của game được có (Hút máu, Tốc chạy); bộ não đồ (GearBrain) dựng món lý tưởng từ đây. rows, own được xóa rồi điền lại
        /// </summary>
        public static void RollPool(ItemTpl t, double lvl, double q, List<AttrRow> rows, List<string> own)
        {
            rows.Clear(); own.Clear();
            if (t == null || !Loaded) return;
            int detail = int.TryParse(t.Id.Split('_')[0], out var dv) ? dv : -1, cap = CapLevel(lvl);
            var pool = Pool(t.Slot, detail);
            if (Proto(pool) == null) return;
            foreach (var r in pool) if (Weight(r, cap) > 0) rows.Add(r);
            foreach (var (k, slots, minQ) in OWN) if ((slots == null || Array.IndexOf(slots, t.Slot) >= 0) && q >= minQ) own.Add(k);
        }
        static int PickLevel(AttrRow r, int cap, Rng rng)
        {
            double w = Weight(r, cap); if (!(w > 0)) return 1;
            double x = rng.Next() * w;
            for (int i = 0; i < cap && i < 7; i++) { x -= r.Rate[i]; if (x < 0) return i + 1; }
            return cap;
        }

        /// <summary>
        /// Gieo dòng ngẫu nhiên cho món mẫu t, cấp lvl, phẩm chất q: q dòng khác loại, khác nhóm đối nghịch, chọn theo tỉ lệ của bảng JX2
        /// trong các cấp không quá CapLevel(lvl); dòng riêng của game (OWN) mượn tỉ lệ của dòng Sức mạnh cùng ô. rng là RNG riêng của món
        /// </summary>
        public static List<Affix> Roll(ItemTpl t, double lvl, double q, Rng rng)
        {
            var res = new List<Affix>();
            if (t == null || !Loaded || q < 1) return res;
            int detail = int.TryParse(t.Id.Split('_')[0], out var dv) ? dv : -1, cap = CapLevel(lvl);
            var pool = Pool(t.Slot, detail);
            AttrRow proto = Proto(pool);
            if (proto == null) return res;
            // Ứng viên: dòng JX2 và dòng riêng (mượn tỉ lệ, khoảng trị số của dòng mẫu proto)
            var cand = new List<(AttrRow R, string Own, double W)>();
            foreach (var r in pool) cand.Add((r, null, Weight(r, cap)));
            foreach (var (k, slots, minQ) in OWN)
                if ((slots == null || Array.IndexOf(slots, t.Slot) >= 0) && q >= minQ) cand.Add((proto, k, Weight(proto, cap)));
            var usedKey = new HashSet<string>(); var usedGroup = new HashSet<string>();
            for (int i = 0; i < q && cand.Count > 0; i++)
            {
                double sum = 0; foreach (var c in cand) sum += c.W;
                if (!(sum > 0)) break;
                double x = rng.Next() * sum; int at = cand.Count - 1;
                for (int j = 0; j < cand.Count; j++) { x -= cand[j].W; if (x < 0) { at = j; break; } }
                var pick = cand[at];
                string key = pick.Own ?? KeyOf(pick.R);
                cand.RemoveAll(c => (c.Own ?? KeyOf(c.R)) == key || (pick.Own == null && c.Own == null && !string.IsNullOrEmpty(pick.R.Group) && c.R.Group == pick.R.Group));
                if (!usedKey.Add(key)) { i--; continue; }
                int n = PickLevel(pick.R, cap, rng); double roll = rng.Next();
                // Trị đúng bảng chia 10 như engine (28/12/2026; trước theo đường cong của game CURVE, trần ở cấp trần bằng trần của game)
                if (pick.Own == null) res.AddRange(Line(pick.R, n, roll, lvl, 1, true));
                else res.Add(new Affix { K = pick.Own, V = OwnV(CURVE[pick.Own], proto, n, roll, lvl), L = n });
            }
            return res;
        }
        /// <summary>Dòng mẫu của các dòng riêng của game (OWN) trên ô: dòng Sức mạnh của ô, không có thì dòng đầu của ô</summary>
        static AttrRow Proto(List<AttrRow> pool) => pool.Find(r => r.Magic == "state_add_strength") ?? (pool.Count > 0 ? pool[0] : null);
        /// <summary>Trị số dòng riêng của game cấp n, lăn roll: mượn khoảng của dòng mẫu proto, tỉ lệ theo trần của khóa ở cấp đồ lvl</summary>
        static double OwnV(KeyDef d, AttrRow proto, int n, double roll, double lvl)
        {
            double top = RawMax(proto, CapLevel(lvl));
            double raw = RawMin(proto, n) + (RawMax(proto, n) - RawMin(proto, n)) * roll, v = d.Max(lvl) * raw / top;
            return d.Pct ? Math.Round(v, 4) : Math.Max(1, Js.Round(v));
        }

        /// <summary>Khóa dòng riêng của game đã bỏ khỏi dòng ngẫu nhiên ngày 28/12/2026 (server không có): bỏ khỏi đồ cũ lúc đổi (ToServerLines)</summary>
        static readonly string[] OWN_GONE = { "khihai", "ychi", "mayman", "allPot8" };
        /// <summary>
        /// Đổi dòng ngẫu nhiên của đồ cũ (gieo theo đường cong CURVE trước 28/12/2026, món cấp lvl) sang trị bảng chia 10 như engine: lấy lại
        /// trị gốc rv của bảng từ trị cũ (v = trần CURVE ở cấp lvl × hệ số × rv ÷ trị bảng ở cấp trần), rồi tính lại như Line với useRaw. Dòng
        /// đã là trị bảng (khóa Raw), dòng kích hoạt khi đánh trúng giữ nguyên; dòng riêng của game đã bỏ (OWN_GONE) thì xóa
        /// </summary>
        public static void ToServerLines(List<Affix> list, double lvl)
        {
            if (list == null) return;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var a = list[i];
                if (a.J == null) { if (a.L != null && Array.IndexOf(OWN_GONE, a.K) >= 0) list.RemoveAt(i); continue; }
                var r = Get(a.J); if (r == null || a.K == null || !CURVE.TryGetValue(a.K, out var d) || d.Raw || a.K.StartsWith("proc_", StringComparison.Ordinal)) continue;
                int ix = (int)(a.I ?? 0); if (ix < 0 || ix > 2 || r.Magics[ix] == null) continue;
                double top = RawMax(r, CapLevel(lvl), ix), cur = d.Max(lvl), mk = MAGIC.TryGetValue(r.Magics[ix], out var mm) ? mm.M : 1;
                if (!(top > 0) || !(cur > 0) || mk == 0) continue;
                double rv = Math.Abs(a.V) * top / (cur * Math.Abs(mk)), sv = rv / RAW_DIV / (d.Pct ? 100 : 1);
                double v = d.Pct ? Math.Round(sv * Math.Abs(mk), 4) : Math.Max(1, Js.Round(sv)) * Math.Abs(mk);
                a.V = Math.Sign(a.V) * v;
            }
        }

        /// <summary>Dòng r gieo ngẫu nhiên được trên loại món detail theo luật server (như lọc của Pool, không cần là dòng đại diện của loại)</summary>
        public static bool Eligible(AttrRow r, int detail)
        {
            if (r == null || r.RateSum <= 0 || KeyOf(r) == null || r.Src == 1 || (hasMatch && !r.Match)) return false;
            if (r.Only.Length > 0 && Array.IndexOf(r.Only, detail) < 0) return false;
            return Array.IndexOf(r.Not, detail) < 0;
        }
        /// <summary>
        /// Đổi lần hai của đồ cũ (28/12/2026 tối, chủ dự án: "đồ lẻ mà tăng điểm tiềm năng lớn thế"): bể dòng cũ lỡ gieo dòng chỉ có ở dạng cố định
        /// hay dòng sau dải 395 (13014 tới 13018 Gân cốt, Linh hoạt… 250;100, 1510 giảm nửa thọ thương 10;190, 14895 kháng ngũ hành), và lần đổi
        /// thứ nhất (ToServerLines) đã quy chúng ra trị bảng nên rất lớn. Dòng không gieo được trên loại món (Eligible) thay bằng một dòng của bể
        /// server, rút theo tỉ lệ như Roll bằng RNG riêng theo id món, cùng cấp dòng (hạ về cấp có tỉ lệ gần nhất, không quá cấp trần) và cùng chỗ
        /// trong khoảng của cấp; dòng hợp lệ giữ nguyên. Số dòng (phẩm), cường hóa, khóa không đổi. Món khai phong của Khí Phường không đổi
        /// </summary>
        public static void FixPoolLines(Item it, ItemTpl t)
        {
            if (!Loaded || it?.Affix == null || it.Affix.Count == 0 || t == null || WeaponKf.IsKfTpl(t.Id)) return;
            int detail = int.TryParse(t.Id.Split('_')[0], out var dv) ? dv : -1, cap = CapLevel(it.Lvl);
            var keep = new List<Affix>(); var bad = new List<(int N, double Frac)>();
            var list = it.Affix;
            for (int i = 0; i < list.Count;)
            {
                var a = list[i]; int j = i + 1;
                if (a.J == null || a.L == null) { keep.Add(a); i = j; continue; }
                while (j < list.Count && list[j].J == a.J && list[j].L == a.L) j++;
                var r = Get(a.J);
                if (r != null && Eligible(r, detail)) { for (int k = i; k < j; k++) keep.Add(list[k]); }
                else
                {
                    // Chỗ trong khoảng của cấp dòng: lấy từ hiệu ứng chính đã ở trị bảng (sau lần đổi thứ nhất); không suy được thì giữa khoảng
                    double frac = 0.5; int n = (int)a.L;
                    if (r != null && a.K != null && CURVE.TryGetValue(a.K, out var d) && !a.K.StartsWith("proc_", StringComparison.Ordinal))
                    {
                        int ix = (int)(a.I ?? 0); double mk = ix >= 0 && ix < 3 && r.Magics[ix] != null && MAGIC.TryGetValue(r.Magics[ix], out var mm) && mm.M != 0 ? Math.Abs(mm.M) : 1;
                        double rv = Math.Abs(a.V) / mk * RAW_DIV * (d.Pct ? 100 : 1), lo = RawMin(r, n, ix), hi = RawMax(r, n, ix);
                        if (hi > lo) frac = Math.Max(0, Math.Min(1, (rv - lo) / (hi - lo)));
                    }
                    bad.Add((n, frac));
                }
                i = j;
            }
            if (bad.Count == 0) return;
            var usedKey = new HashSet<string>(); var usedGroup = new HashSet<string>();
            foreach (var a in keep)
            {
                usedKey.Add(a.J != null && Get(a.J) != null ? KeyOf(Get(a.J)) ?? a.K : a.K);
                var g = a.J != null ? Get(a.J)?.Group : null; if (!string.IsNullOrEmpty(g)) usedGroup.Add(g);
            }
            var pool = Pool(t.Slot, detail); var rng = new Rng(it.Id * 7907 + 977);
            foreach (var (n0, frac) in bad)
            {
                var cand = pool.FindAll(r => !usedKey.Contains(KeyOf(r)) && (string.IsNullOrEmpty(r.Group) || !usedGroup.Contains(r.Group)) && Weight(r, cap) > 0);
                if (cand.Count == 0) continue;
                double sum = 0; foreach (var c in cand) sum += Weight(c, cap);
                double x = rng.Next() * sum; var pick = cand[cand.Count - 1];
                foreach (var c in cand) { x -= Weight(c, cap); if (x < 0) { pick = c; break; } }
                // Cấp dòng: cấp cũ nếu dòng mới có tỉ lệ ở cấp đó, không thì cấp có tỉ lệ gần nhất, không quá cấp trần
                int n = 1, best = int.MaxValue;
                foreach (int lv in Levels(pick, cap)) { int dd = Math.Abs(lv - Math.Min(n0, cap)); if (dd < best) { best = dd; n = lv; } }
                keep.AddRange(Line(pick, n, frac, it.Lvl, 1, true));
                usedKey.Add(KeyOf(pick)); if (!string.IsNullOrEmpty(pick.Group)) usedGroup.Add(pick.Group);
            }
            it.Affix = keep;
        }

        /* ---------- Khoảng gieo của dòng ngẫu nhiên ---------- */

        /// <summary>Kích hoạt khi trúng mà trị số theo cấp dòng chứ không theo lần lăn (giây choáng, định thân; phần làm chậm): không ghi khoảng</summary>
        static readonly string[] NO_RANGE = { "proc_slow", "proc_atkslow", "proc_stun", "proc_root" };

        /// <summary>
        /// Khoảng trị số của các dòng ngẫu nhiên trên món (thẻ đồ ghi "May Mắn +7 | (1 - 12)", chủ dự án 25/12/2026): mỗi phần tử ứng với
        /// một dòng chữ của Lines(it.Affix), là trị nhỏ nhất và lớn nhất Roll gieo được cho dòng đó trên món này (mọi cấp dòng rút được tới
        /// CapLevel của cấp đồ, lăn từ 0 tới 1, làm tròn như lúc gieo). Phần tử null: dòng không gieo kiểu JX2 (đồ cũ, Kim Xà, Thương Hải
        /// Châu, Văn Sức) hoặc không có khoảng. Dòng nhiều hiệu ứng ghi khoảng từng hiệu ứng, cách nhau dấu phẩy
        /// </summary>
        public static List<string> RangeTexts(Item it)
        {
            var res = new List<string>(); var list = it?.Affix; if (list == null) return res;
            bool jx2 = Loaded && !KimXa.IsDt(it) && !ThuongHai.Is(it) && !VanSuc.Is(it) && !ThoiTrang.Is(it) && !BatQuai.Is(it);
            var t = jx2 ? Jx2Items.Get(it.T) : null;
            // Cùng cách gộp dòng chữ của Lines: các hiệu ứng liền nhau cùng mã dòng, cùng cấp là một dòng
            for (int i = 0; i < list.Count;)
            {
                var a = list[i]; var r = a.J != null ? Get(a.J) : null; int j = i + 1;
                if (r != null) while (j < list.Count && list[j].J == a.J && list[j].L == a.L) j++;
                var parts = new List<string>();
                if (jx2)
                    foreach (var x in Shown(r, list, i, j))
                        if (RangeOf(x, t, it.Lvl, out double lo, out double hi))
                        {
                            // Khoảng in theo số của server như chữ của dòng (RowText)
                            double k = r != null ? ShowK(r, (int)(x.I ?? 0)) : 1;
                            parts.Add(RangeText(x.K, lo / k, hi / k, r != null && PtDesc(r, (int)(x.I ?? 0))));
                        }
                res.Add(parts.Count > 0 ? "(" + string.Join(", ", parts) + ")" : null);
                i = j;
            }
            return res;
        }
        /// <summary>
        /// Các hiệu ứng của dòng list[i..j) có con số trên chữ của RowText, theo thứ tự đọc: tiềm năng hay lời gốc không có chỗ trống thì
        /// chỉ hiệu ứng đầu; còn lại là hiệu ứng có chỗ /1, /2, /3 trong lời gốc (dòng "Nội, ngoại công /1%" có hai hiệu ứng, một con số)
        /// </summary>
        static List<Affix> Shown(AttrRow r, IList<Affix> list, int i, int j)
        {
            var res = new List<Affix>();
            if (r == null) { res.Add(list[i]); return res; }
            Affix At(int n) { for (int k = i; k < j; k++) if ((int)(list[k].I ?? 0) == n) return list[k]; return null; }
            var a0 = At(0); string s = (r.Desc ?? r.Magic).Replace("<enter>", " ");
            if (a0 != null && (Array.IndexOf(Attrs.ATTR_IDS, a0.K) >= 0 || (s.IndexOf("/1", StringComparison.Ordinal) < 0 && s.IndexOf("/t", StringComparison.Ordinal) < 0))) { res.Add(a0); return res; }
            var at = new List<(int Pos, Affix A)>();
            for (int n = 0; n < 3; n++) { int p = s.IndexOf("/" + (n + 1), StringComparison.Ordinal); var x = At(n); if (p >= 0 && x != null) at.Add((p, x)); }
            at.Sort((x, y) => x.Pos.CompareTo(y.Pos));
            foreach (var x in at) res.Add(x.A);
            return res;
        }
        /// <summary>
        /// Trị nhỏ nhất, lớn nhất của một dòng gieo bởi Roll trên món mẫu t cấp lvl; false là dòng không gieo kiểu JX2 (đồ cũ không có cấp
        /// dòng), trị số không theo lần lăn, hay hai đầu bằng nhau
        /// </summary>
        public static bool RangeOf(Affix a, ItemTpl t, double lvl, out double lo, out double hi)
        {
            lo = double.MaxValue; hi = double.MinValue;
            if (a?.K == null || a.L == null || Array.IndexOf(NO_RANGE, a.K) >= 0 || !CURVE.TryGetValue(a.K, out var d)) return false;
            int cap = CapLevel(lvl);
            if (a.J != null)
            {
                // Dòng JX2: tính lại bằng chính Line ở mọi cấp dòng rút được, lăn 0 và 1, lấy hiệu ứng cùng số thứ tự
                var r = Get(a.J); if (r == null) return false; int ix = (int)(a.I ?? 0);
                foreach (int n in Levels(r, cap))
                    foreach (double roll in ROLLS)
                        foreach (var x in Line(r, n, roll, lvl, 1, true)) if ((int)(x.I ?? 0) == ix) { double v = Math.Abs(x.V); lo = Math.Min(lo, v); hi = Math.Max(hi, v); }
            }
            else
            {
                // Dòng riêng của game: mượn khoảng của dòng mẫu cùng ô như Roll
                if (t == null || Array.FindIndex(OWN, o => o.K == a.K) < 0) return false;
                int detail = int.TryParse(t.Id.Split('_')[0], out var dv) ? dv : -1;
                var proto = Proto(Pool(t.Slot, detail)); if (proto == null) return false;
                foreach (int n in Levels(proto, cap))
                    foreach (double roll in ROLLS) { double v = Math.Abs(OwnV(d, proto, n, roll, lvl)); lo = Math.Min(lo, v); hi = Math.Max(hi, v); }
            }
            return hi > lo;
        }
        static readonly double[] ROLLS = { 0, 1 };
        /// <summary>Các cấp dòng PickLevel rút được trong các cấp tới cap (tỉ lệ khác 0); không cấp nào có tỉ lệ thì chỉ cấp 1</summary>
        static List<int> Levels(AttrRow r, int cap)
        {
            var l = new List<int>(); for (int n = 1; n <= cap && n <= 7; n++) if (r.Rate[n - 1] > 0) l.Add(n);
            if (l.Count == 0) l.Add(1);
            return l;
        }
        /// <summary>Chữ một khoảng theo cách ghi trị số của dòng: "1 - 12", phần trăm "1,0% - 5,2%"; pt: dòng server ghi điểm mà game tính bằng phần</summary>
        static string RangeText(string key, double lo, double hi, bool pt = false)
        {
            if (pt) return Num(lo * 100, false) + " - " + Num(hi * 100, false);
            bool pct = CURVE.TryGetValue(key, out var d) && d.Pct; string p = pct ? "%" : "";
            return Num(lo, pct) + p + " - " + Num(hi, pct) + p;
        }
        /// <summary>
        /// Lời server của hiệu ứng i ghi điểm (chỗ số "/1", "/2", "/3" không có % liền sau) mà khóa game là phần: kháng ngũ hành từng hệ, Giảm độc
        /// sát, Bạo kích. Engine tính mỗi điểm 1%, game giữ phần nhưng chữ in số điểm như client
        /// </summary>
        static bool PtDesc(AttrRow r, int i)
        {
            if (r?.Desc == null || i < 0 || i > 2 || r.Magics[i] == null || !MAGIC.TryGetValue(r.Magics[i], out var m) || !CURVE.TryGetValue(m.K, out var d) || !d.Pct) return false;
            string ph = "/" + (i + 1); int at = r.Desc.IndexOf(ph, StringComparison.Ordinal);
            return at >= 0 && !(at + ph.Length < r.Desc.Length && r.Desc[at + ph.Length] == '%');
        }

        /* ---------- Chữ hiển thị ---------- */

        /// <summary>Hệ số đã nhân vào trị hiệu ứng i của dòng r khi tính chỉ số game (MAGIC, dòng công trên vũ khí 0,5); chữ chia lại để in số server</summary>
        static double ShowK(AttrRow r, int i)
        {
            if (r == null || i < 0 || i > 2 || r.Magics[i] == null || !MAGIC.TryGetValue(r.Magics[i], out var m) || m.M == 0) return 1;
            return Math.Abs(m.M);
        }

        static string Num(double v, bool pct) => pct ? Js.Fixed(Math.Abs(v) * 100, 1).Replace('.', ',') : Js.Num(Js.Round(Math.Abs(v)));

        /// <summary>
        /// Chữ của một dòng JX2 cấp n: lời gốc của bảng, /1, /2, /3 thay bằng trị số của từng hiệu ứng (hiệu ứng có tác dụng lấy trị số
        /// của game trong live, hiệu ứng chưa có tác dụng lấy số gốc JX2). Dòng chỉ một hiệu ứng là tiềm năng thì dùng tên tiềm năng của game
        /// </summary>
        public static string RowText(AttrRow r, int n, IList<Affix> live)
        {
            Affix At(int i) { if (live != null) foreach (var a in live) if ((int)(a.I ?? 0) == i) return a; return null; }
            var a0 = At(0);
            if (a0 != null && Array.IndexOf(Attrs.ATTR_IDS, a0.K) >= 0)
            {
                // Dòng hai tiềm năng (uẩn linh Thần Lực, Cuồng Nhận…; dòng 694–705): ghi đủ mọi hiệu ứng có tác dụng, không chỉ hiệu ứng đầu
                if (live.Count < 2) return OwnText(a0);
                var parts = new List<string>();
                for (int i = 0; i < 3; i++)
                {
                    var a = At(i); if (a == null) continue;
                    if (Array.IndexOf(Attrs.ATTR_IDS, a.K) >= 0) { parts.Add(OwnText(a)); continue; }
                    CURVE.TryGetValue(a.K, out var d); bool pct = d?.Pct ?? false;
                    parts.Add((d?.Name ?? a.K) + " +" + Num(a.V, pct) + (pct ? "%" : ""));
                }
                return string.Join(", ", parts);
            }
            string s = (r.Desc ?? r.Magic).Replace("<enter>", " ");
            if (s.IndexOf("/1", StringComparison.Ordinal) < 0 && s.IndexOf("/t", StringComparison.Ordinal) < 0 && a0 != null) return OwnText(a0);
            for (int i = 0; i < 3; i++)
            {
                string ph = "/" + (i + 1); int at = s.IndexOf(ph, StringComparison.Ordinal); if (at < 0) continue;
                var a = At(i); string v; bool pctAfter = at + ph.Length < s.Length && s[at + ph.Length] == '%';
                if (a != null)
                {
                    // Số in ra là số của server: bỏ hệ số tính vào chỉ số game (dòng công nhỏ nhất, lớn nhất trên vũ khí tính nửa dòng sát thương)
                    CURVE.TryGetValue(a.K, out var d); bool pct = d?.Pct ?? false;
                    v = pct && PtDesc(r, i) ? Num(a.V / ShowK(r, i) * 100, false) : Num(a.V / ShowK(r, i), pct) + (pct && !pctAfter ? "%" : "");
                }
                // Hiệu ứng chưa có tác dụng: số gốc JX2; dòng phần trăm của bảng gốc tính theo phần nghìn (1 là 0,1%)
                else v = pctAfter ? Js.Fixed(RawMax(r, n, i) / 10, 1).Replace('.', ',').Replace(",0", "") : Js.Num(RawMax(r, n, i));
                // Lời gốc hay dính chữ với số ("hồi phục/1%"): chèn dấu cách
                if (at > 0 && char.IsLetter(s[at - 1])) v = " " + v;
                s = s.Substring(0, at) + v + s.Substring(at + ph.Length);
            }
            // /t là số giây hiệu quả; dòng kích hoạt khi đánh trúng ghi thêm xác suất
            s = s.Replace("/t", Js.Fixed(DurAt(r, n), 1).Replace('.', ',').Replace(",0", "") + " ").Replace("  ", " ").Trim();
            if (r.Trig == 5 && r.Prob > 0 && r.Prob < 1) s += " (xác suất " + Js.Fixed(r.Prob * 100, 1).Replace('.', ',').Replace(",0", "") + "%)";
            return s;
        }

        /// <summary>
        /// Dòng kích hoạt khi đánh trúng trong danh sách dòng (it.Affix hoặc dòng cố định của mẫu), thêm vào list. Kiểu lấy theo loại hiệu ứng
        /// của dòng (KeyAt), không theo khóa lưu trên món: món lưu trước 29/12/2026 mang khóa gộp proc_defdown và trị âm ở dòng 63, 64, 90
        /// (ToProcKinds đổi một lần lúc nạp save); trị là độ lớn
        /// </summary>
        public static void AddProcs(IList<Affix> affs, List<ProcLine> list)
        {
            if (affs == null) return;
            foreach (var a in affs) AddProc(a, list);
        }
        /// <summary>Một dòng của AddProcs (KimXa.Procs gọi cho dòng không thuộc bảng dưỡng thành trên món dưỡng thành)</summary>
        public static void AddProc(Affix a, List<ProcLine> list)
        {
            if (a?.K == null || !a.K.StartsWith("proc_", StringComparison.Ordinal)) return;
            var r = Get(a.J); if (r == null) return;
            int n = (int)(a.L ?? 1), ix = (int)(a.I ?? 0);
            string k = ix >= 0 && ix < 3 ? KeyAt(r, ix) : null; if (k == null || !k.StartsWith("proc_", StringComparison.Ordinal)) k = a.K;
            list.Add(new ProcLine { Kind = k.Substring(5), Id = a.J + ":" + ix, V = Math.Abs(a.V), Chance = r.Prob > 0 ? Math.Min(1, r.Prob) : 1, Dur = DurAt(r, n) });
        }
        /// <summary>
        /// Đổi dòng kích hoạt giảm phòng lưu trên món trước 29/12/2026 (khóa gộp proc_defdown) sang khóa theo loại hiệu ứng (KeyAt) trên món cấp
        /// lvl: tỉ lệ phòng, phần trăm điểm phòng giữ trị cũ theo độ lớn (dòng 63, 64, 90 lưu trị âm); điểm phòng lấy lại trị gốc rv của bảng từ
        /// trị cũ (trần proc_defdown ở cấp lvl × rv ÷ trị bảng ở cấp trần) rồi chia RAW_DIV như Line. Trả số hiệu ứng đã đổi
        /// </summary>
        public static int ToProcKinds(List<Affix> list, double lvl)
        {
            if (list == null || !Loaded) return 0; int cnt = 0;
            foreach (var a in list)
            {
                if (a?.K != "proc_defdown" || a.J == null) continue;
                var r = Get(a.J); int ix = (int)(a.I ?? 0); if (r == null || ix < 0 || ix > 2 || r.Magics[ix] == null) continue;
                var k = KeyAt(r, ix); if (k == null || k == a.K || !CURVE.TryGetValue(k, out var d)) continue;
                double v = Math.Abs(a.V);
                if (d.Raw)
                {
                    double top = RawMax(r, CapLevel(lvl), ix), cur = CURVE[a.K].Max(lvl); if (!(top > 0) || !(cur > 0)) continue;
                    v = Math.Round(v * top / cur / RAW_DIV, 2);
                }
                a.K = k; a.V = v; cnt++;
            }
            return cnt;
        }
        /// <summary>Chữ theo tên của game: tiềm năng, Tất cả thuộc tính, dòng riêng</summary>
        static string OwnText(Affix a)
        {
            CURVE.TryGetValue(a.K ?? "", out var d); bool pct = d?.Pct ?? false;
            return (d?.Name ?? a.K) + (a.V < 0 ? " -" : " +") + Num(a.V, pct) + (pct ? "%" : "");
        }

        /// <summary>Chữ của một Affix lẻ (đồ cũ, dòng riêng của game, hay một hiệu ứng của dòng JX2)</summary>
        public static string Text(Affix a)
        {
            var r = Get(a.J);
            return r == null ? OwnText(a) : RowText(r, (int)(a.L ?? 1), new[] { a });
        }

        /// <summary>Chữ của danh sách dòng ngẫu nhiên trên món: các hiệu ứng liền nhau cùng mã dòng, cùng cấp gộp thành một dòng chữ</summary>
        public static List<string> Lines(IList<Affix> list)
        {
            var res = new List<string>(); if (list == null) return res;
            for (int i = 0; i < list.Count;)
            {
                var a = list[i]; var r = Get(a.J);
                if (r == null) { res.Add(OwnText(a)); i++; continue; }
                int j = i + 1; while (j < list.Count && list[j].J == a.J && list[j].L == a.L) j++;
                var g = new List<Affix>(); for (int k = i; k < j; k++) g.Add(list[k]);
                res.Add(RowText(r, (int)(a.L ?? 1), g)); i = j;
            }
            return res;
        }

        /// <summary>Chữ của dòng cố định: hiệu ứng có tác dụng theo trị số của game, hiệu ứng chưa có tác dụng theo số gốc JX2</summary>
        public static string FixedText(FixedLine f) => RowText(f.Row, f.Lv, f.Live);
    }
}
