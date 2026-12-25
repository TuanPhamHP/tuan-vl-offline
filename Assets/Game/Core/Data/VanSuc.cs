// Văn Sức (纹饰, trang bị ngũ hành JX2, docs/thiet-ke/van-suc.md): năm ô riêng, món cấp 1–6 mỗi món một hệ, ba dòng gán lúc tạo, bốn phẩm
// chất, cường hóa +0…+15 tăng điểm thủ đúng hệ của món, bộ năm món. Bảng số ở VanSucData.cs (sinh bởi Tools/Jx2Gen/gen_vansuc.py từ bảng rời
// và script của server); tệp này là kiểu dữ liệu, ô, cách rút dòng, quy đổi hiệu ứng sang khóa chỉ số của game và điểm công, thủ ngũ hành
// (Chars.VanSucStats cộng vào Stats.EleAtk, EleDef; Game.Hit áp công thức VNG). Vòng B chưa có nguồn nhận, NPC, giao diện (vòng C, D).
// Vòng F2: kiểu của bảng tách Văn Sức (VsRecycle, VsBack). Vòng F3: dòng kích hoạt 2.23, 2.24 (VsTrig, TRIG_KEY) theo special_state_config.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một món Văn Sức (armory.txt): mã mẫu JX2 (detail_particular), ô của game, detail, tên, lời dẫn, cấp món 1–6, hệ, mã bộ (0 là không thuộc bộ)</summary>
    public sealed class VsPiece
    {
        public readonly string Id, Slot, Name, Desc, Elem;
        public readonly int Detail, Lvl, Suit;
        public VsPiece(string id, string slot, int detail, string name, string desc, int lvl, string elem, int suit)
        {
            Id = id; Slot = slot; Detail = detail; Name = name; Desc = desc; Lvl = lvl; Elem = elem; Suit = suit;
        }
    }

    /// <summary>
    /// Một lựa chọn của nhóm dòng (g_tMagicAttribute.tMagicInfo): nhóm 1–3, thứ tự trong nhóm, tỉ trọng theo phần (mũ, áo, quần, trang sức),
    /// mô tả, mã dòng (item_attribute) và cấp dòng gốc theo cấp món 1–4
    /// </summary>
    public sealed class VsLine
    {
        public readonly int Zone, No;
        public readonly int[] W, Lv;
        public readonly string Desc;
        public readonly string[] Attr;
        public VsLine(int zone, int no, int[] w, string desc, string[] attr, int[] lv) { Zone = zone; No = no; W = w; Desc = desc; Attr = attr; Lv = lv; }
    }

    /// <summary>Một hiệu ứng của mã dòng: loại (magic), trị a, b (trị ở cấp dòng n là a + (n − 1)·b, hiện chia 10), điều kiện phát sinh (0 khi mặc)</summary>
    public readonly struct VsEff
    {
        public readonly string Magic;
        public readonly double A, B;
        public readonly int Trig;
        public VsEff(string magic, double a, double b, int trig) { Magic = magic; A = a; B = b; Trig = trig; }
    }

    /// <summary>Một mã dòng của item_attribute mà Văn Sức dùng: mô tả gốc (/1, /2, /3 là trị của từng hiệu ứng) và tới 3 hiệu ứng</summary>
    public sealed class VsAttr
    {
        public readonly string Desc;
        public readonly VsEff[] Effs;
        public VsAttr(string desc, params VsEff[] effs) { Desc = desc; Effs = effs; }
    }

    /// <summary>Bộ năm món (suit_attribute.txt): mã bộ, tên, mã dòng thưởng và cấp dòng</summary>
    public sealed class VsSuit
    {
        public readonly int Id;
        public readonly string Name;
        public readonly string[] Attr;
        public readonly int[] Lv;
        public VsSuit(int id, string name, string[] attr, int[] lv) { Id = id; Name = name; Attr = attr; Lv = lv; }
    }

    /// <summary>
    /// Một cấp cường hóa (armory_level.txt): cấp đạt tới, tỉ lệ thành công (%), số Lưu Kim, số Thiên Văn Thạch, đá (0 không cần, 1 nên có ở
    /// +11…+15, 2 tùy chọn ở +4…+10), điểm thủ đúng hệ của món theo cấp món 1–6 (Fastness), hỏng không đá về cấp FailLv (FailKeep: còn món),
    /// hỏng có đá về FailStoneLv. Confirm (cột NeedConfirm, vòng F5): cường hóa không dùng đủ đá thì phải xác nhận, vì hỏng là mất món
    /// (LOC_IE2_AL_CONFIRM_INFO)
    /// </summary>
    public sealed class VsEnhance
    {
        public readonly int Lv, Rate, LuuKim, Stone, StoneNeed, FailLv, FailStoneLv;
        public readonly double[] Fast;
        public readonly bool FailKeep, FailStoneKeep, Confirm;
        public VsEnhance(int lv, int rate, int luuKim, int stone, int stoneNeed, double[] fast, int failLv, bool failKeep, int failStoneLv, bool failStoneKeep, bool confirm = false)
        {
            Lv = lv; Rate = rate; LuuKim = luuKim; Stone = stone; StoneNeed = stoneNeed; Fast = fast; FailLv = failLv; FailKeep = failKeep; FailStoneLv = failStoneLv; FailStoneKeep = failStoneKeep;
            Confirm = confirm;
        }
    }

    /// <summary>
    /// Nhóm tách Văn Sức của bảng tách trang bị (equip_recycle.txt nhóm 11 "Hoa văn", vòng F2): món genre 0 có detail trong [DetailLo,
    /// DetailHi] và particular trong [PLo, PHi] (Văn Sức cấp 1, 2 mọi phẩm chất); Confirm (NeedCfm) là phải xác nhận hai lần
    /// </summary>
    public sealed class VsRecycle
    {
        public readonly int DetailLo, DetailHi, PLo, PHi;
        public readonly bool Confirm;
        public VsRecycle(int detailLo, int detailHi, int pLo, int pHi, bool confirm) { DetailLo = detailLo; DetailHi = detailHi; PLo = pLo; PHi = pHi; Confirm = confirm; }
    }

    /// <summary>Hoàn trả khi tách Văn Sức ở cấp cường hóa Plus (equip_recycle_enhance.txt EnhanceType 2): số Lưu Kim, số Thiên Văn Thạch, đều khóa</summary>
    public readonly struct VsBack
    {
        public readonly int Plus, LuuKim, ThienVan;
        public VsBack(int plus, int luuKim, int thienVan) { Plus = plus; LuuKim = luuKim; ThienVan = thienVan; }
    }

    /// <summary>
    /// Dòng kích hoạt của Văn Sức (vòng F3): mã dòng 2.23, 2.24 trỏ tới một dòng của special_state_config.txt. State là số dòng, On là lúc
    /// kích ("hurt" bị quái đánh trúng, "hit" đánh trúng quái), Magic là hiệu ứng (điểm thủ hay công mọi hệ), V là trị (điểm engine, bằng
    /// điểm của game vì trị của item_attribute đã gấp 10 lần), Prob là xác suất (%) mỗi lần, Time là thời gian, Cd là giãn cách (khung, 18
    /// khung một giây)
    /// </summary>
    public sealed class VsTrig
    {
        public readonly int State;
        public readonly string On, Magic;
        public readonly double V, Prob, Time, Cd;
        public VsTrig(int state, string on, string magic, double v, double prob, double time, double cd) { State = state; On = on; Magic = magic; V = v; Prob = prob; Time = time; Cd = cd; }
        /// <summary>Xác suất mỗi lần (phần)</summary>
        public double Chance => Prob / 100;
        /// <summary>Thời gian hiệu quả và giãn cách (giây)</summary>
        public double Dur => Time / VanSuc.FPS;
        public double CdS => Cd / VanSuc.FPS;
        /// <summary>Điểm công mọi hệ (true) hay thủ mọi hệ</summary>
        public bool Atk => Magic == "state_element_all_attack_point_add";
        string buffId;
        /// <summary>Id tăng sức hiển thị trên người chơi khi dòng kích (tiền tố "vs:" và số dòng trạng thái)</summary>
        public string BuffId => buffId ??= "vs:" + State;
    }

    /// <summary>
    /// Một khắc bản (g_tItem, g_tItem_NB của armory_head.lua): mã vật phẩm JX2 G, D, P, tên, detail ô, cấp món, loại ("vo" hệ và dòng ngẫu nhiên;
    /// "linhhoat", "hoanmy" chọn hệ và từng dòng), phẩm chất và cấp cường hóa của món ra, các lựa chọn của ba nhóm dòng (null là rút theo tỉ
    /// trọng), các bộ được chọn ở cấp 4 (1 Long Văn, 2 Phượng Văn; null là không). Vòng C dùng
    /// </summary>
    public sealed class VsPlate
    {
        public readonly int G, D, P, Detail, Lvl, Q, Plus;
        public readonly string Name, Kind;
        public readonly int[][] Lines;
        public readonly int[] Suits;
        public VsPlate(int g, int d, int p, string name, int detail, int lvl, string kind, int q, int plus, int[][] lines, int[] suits)
        {
            G = g; D = d; P = p; Name = name; Detail = detail; Lvl = lvl; Kind = kind; Q = q; Plus = plus; Lines = lines; Suits = suits;
        }
    }

    /// <summary>
    /// Một dòng chế khắc bản (enhance/cut_block_level.txt, vòng E3): detail ô, số món chính (Item_Count), số nguyên liệu cùng ô (tổng
    /// Stuff_n_Count), tỉ lệ gốc (SuccessProbability, %), tỉ lệ cộng mỗi nguyên liệu (ProbabilityAdd, %), mã P của khắc bản ra (AwardItem
    /// 2/1/P) và số khắc bản ra (AwardCount)
    /// </summary>
    public sealed class VsCut
    {
        public readonly int Detail, Main, Stuff, Base, Add, Award, Count;
        public VsCut(int detail, int main, int stuff, int @base, int add, int award, int count)
        {
            Detail = detail; Main = main; Stuff = stuff; Base = @base; Add = add; Award = award; Count = count;
        }
    }

    public static partial class VanSuc
    {
        /// <summary>Năm ô Văn Sức (JX2 ô 17–21): Quán (mũ), Y (áo), Trang (quần), hai ô Giới Chỉ (trang sức, ngọc bội)</summary>
        public const string MU = "vs_mu", AO = "vs_ao", QUAN = "vs_quan", TSUC = "vs_tsuc", TSUC2 = "vs_tsuc2";
        /// <summary>Năm ô, ngoài Items.SLOTS để đồ rơi, quà, bot không sinh ra Văn Sức. Món trang sức (detail 115, 117) mang Slot TSUC, mặc vào TSUC hoặc TSUC2</summary>
        public static readonly string[] SLOTS = { MU, AO, QUAN, TSUC, TSUC2 };
        /// <summary>Cấp nhân vật để mặc (tài liệu mục 1, 7: Văn Sức mở từ cấp 90)</summary>
        public const double REQ_LVL = 90;
        /// <summary>Trị số trong item_attribute gấp 10 lần số hiện (bộ Long Văn 100/100/500 ra "10%, 10, 50" như lời trong script)</summary>
        public const double RAW_DIV = 10;
        /// <summary>Độ bền hiện trên thẻ (Văn Sức không hao mòn: ô Văn Sức không nằm trong danh sách mòn đồ của Game.Hit)</summary>
        public const double DUR = 100;
        /// <summary>Script tạo món chỉ có dòng cho cấp món 1–4; món cấp 5, 6 dùng bộ dòng của cấp 4</summary>
        public const int LINE_TIERS = 4;
        /// <summary>Số nhóm dòng mỗi món (dòng 1 tiềm năng và công mọi hệ, dòng 2 theo ô, dòng 3 cố định)</summary>
        public const int ZONES = 3;
        /// <summary>Tên bốn phẩm chất (破碎, 普通, 无暇, 完美; tài liệu mục 4)</summary>
        public static readonly string[] Q_NAME = { "Vỡ", "Phổ Thông", "Vô Hạ", "Hoàn Mỹ" };
        /// <summary>Công thức VNG: sát thương nhân 1 + ELE_K·Z/(Z + ELE_C), Z là tổng phần công vượt thủ của năm hệ (Z = 70 ra +20,59%; trần 50%)</summary>
        public const double ELE_K = 0.5, ELE_C = 100;
        /// <summary>Khung mỗi giây của bảng server (thời gian, giãn cách của dòng kích hoạt)</summary>
        public const double FPS = 18;
        /// <summary>
        /// Khóa Affix của dòng kích hoạt (vòng F3): V là trị (điểm), J là mã dòng tra TRIGS. CalcStats bỏ qua khóa này (Pct.Add không biết nó),
        /// Game.Hit gieo theo TRIGS lúc đánh trúng, bị đánh trúng
        /// </summary>
        public const string TRIG_KEY = "vs_trig";
        /// <summary>Dòng kích hoạt của mã dòng id; null nếu không phải</summary>
        public static VsTrig TrigOf(string id) => id != null && TRIGS.TryGetValue(id, out var t) ? t : null;

        static Dictionary<string, VsPiece> byId;
        public static VsPiece Piece(string t)
        {
            if (t == null) return null;
            if (byId == null) { var d = new Dictionary<string, VsPiece>(); foreach (var p in PIECES) d[p.Id] = p; byId = d; }
            return byId.TryGetValue(t, out var x) ? x : null;
        }
        /// <summary>Món là Văn Sức (theo mã mẫu)</summary>
        public static bool Is(Item it) => it != null && Piece(it.T) != null;
        public static bool IsSlot(string s) => Array.IndexOf(SLOTS, s) >= 0;
        /// <summary>Phần của món (1 mũ, 2 áo, 3 quần, 4 trang sức), chọn cột tỉ trọng của dòng</summary>
        public static int Part(VsPiece p) => p != null && PART.TryGetValue(p.Detail, out var x) ? x : 4;
        /// <summary>Thứ tự hệ của món trong Attrs.ELEMS; −1 nếu không rõ</summary>
        public static int ElemIdx(string e) => Array.IndexOf(Attrs.ELEMS, e);
        /// <summary>Bậc cấp món để tra mã dòng (1–4, xem LINE_TIERS)</summary>
        public static int LineTier(VsPiece p) => Math.Max(1, Math.Min(LINE_TIERS, p?.Lvl ?? 1));

        /* ---------- Khóa chỉ số ---------- */

        /// <summary>
        /// Khóa điểm công (ea_), thủ (ed_) ngũ hành của Văn Sức: một hệ hay mọi hệ (all). Chỉ Văn Sức dùng; Chars.VanSucStats cộng vào
        /// Stats.EleAtk, EleDef, Pct.Add của CalcStats bỏ qua các khóa này
        /// </summary>
        static readonly Dictionary<string, (bool Atk, int E)> ELE_KEY = new Dictionary<string, (bool, int)>
        {
            ["ea_kim"] = (true, 0), ["ea_moc"] = (true, 1), ["ea_thuy"] = (true, 2), ["ea_hoa"] = (true, 3), ["ea_tho"] = (true, 4), ["ea_all"] = (true, -1),
            ["ed_kim"] = (false, 0), ["ed_moc"] = (false, 1), ["ed_thuy"] = (false, 2), ["ed_hoa"] = (false, 3), ["ed_tho"] = (false, 4), ["ed_all"] = (false, -1),
        };
        /// <summary>Tên hiển thị của khóa ea_, ed_ (điểm, không phải phần trăm)</summary>
        public static readonly Dictionary<string, string> ELE_NAME = new Dictionary<string, string>
        {
            ["ea_kim"] = "Công Kim", ["ea_moc"] = "Công Mộc", ["ea_thuy"] = "Công Thủy", ["ea_hoa"] = "Công Hỏa", ["ea_tho"] = "Công Thổ", ["ea_all"] = "Công ngũ hành",
            ["ed_kim"] = "Thủ Kim", ["ed_moc"] = "Thủ Mộc", ["ed_thuy"] = "Thủ Thủy", ["ed_hoa"] = "Thủ Hỏa", ["ed_tho"] = "Thủ Thổ", ["ed_all"] = "Thủ ngũ hành",
        };
        /// <summary>Khóa k là điểm công (atk) hay thủ ngũ hành, hệ e (thứ tự Attrs.ELEMS, −1 là mọi hệ); false là khóa khác</summary>
        public static bool EleKey(string k, out bool atk, out int e)
        {
            if (k != null && ELE_KEY.TryGetValue(k, out var x)) { atk = x.Atk; e = x.E; return true; }
            atk = false; e = 0; return false;
        }

        /// <summary>
        /// Loại hiệu ứng riêng của Văn Sức, xét trước Jx2Attrs.MAGIC (tài liệu mục 3): công, thủ ngũ hành là điểm theo hệ thay cho phần trăm
        /// kháng của đồ thường; "giảm công các hệ khác" là công mọi hệ trừ đi (dòng đó còn hiệu ứng 3 cộng lại đúng hệ, nên hệ chính giữ phần
        /// tăng). Chỉ áp cho Văn Sức để dòng cùng loại trên đồ thường không đổi
        /// </summary>
        static readonly Dictionary<string, (string K, double M)> ALIAS = new Dictionary<string, (string, double)>
        {
            ["state_element_metal_attack_point_add"] = ("ea_kim", 1), ["state_element_wood_attack_point_add"] = ("ea_moc", 1),
            ["state_element_water_attack_point_add"] = ("ea_thuy", 1), ["state_element_fire_attack_point_add"] = ("ea_hoa", 1),
            ["state_element_earth_attack_point_add"] = ("ea_tho", 1), ["state_element_all_attack_point_add"] = ("ea_all", 1),
            ["state_element_all_attack_point_dec"] = ("ea_all", -1),
            ["state_element_metal_defend_point_add"] = ("ed_kim", 1), ["state_element_wood_defend_point_add"] = ("ed_moc", 1),
            ["state_element_water_defend_point_add"] = ("ed_thuy", 1), ["state_element_fire_defend_point_add"] = ("ed_hoa", 1),
            ["state_element_earth_defend_point_add"] = ("ed_tho", 1), ["state_element_all_defend_point_add"] = ("ed_all", 1),
            // Phá Địch, Vô Cụ (dòng 2.21, 2.20 và thưởng bộ): điểm engine, Game.Hit áp công thức (Jx2Attrs.CURVE phaDich, voCu)
            ["state_destiny_attack_point_add"] = ("phaDich", 1), ["state_destiny_armor_point_add"] = ("voCu", 1),
        };
        /// <summary>
        /// Khóa chỉ số game và hệ số của một hiệu ứng: chỉ hiệu ứng phát sinh khi mặc (điều kiện 0), ALIAS rồi Jx2Attrs.MagicKey (khóa phải có
        /// trong Jx2Attrs.CURVE). false là hiệu ứng game chưa có (độc sát kích hoạt khi đánh trúng) hoặc hiệu ứng kích hoạt
        /// (state_..._2_magic, Effects dựng riêng theo TRIGS)
        /// </summary>
        static bool KeyOf(VsEff e, out string key, out double m)
        {
            key = null; m = 0;
            if (e.Trig != 0 || e.Magic == null) return false;
            if (ALIAS.TryGetValue(e.Magic, out var a)) { key = a.K; m = a.M; return true; }
            return Jx2Attrs.MagicKey(e.Magic, out key, out m) && Jx2Attrs.CURVE.ContainsKey(key);
        }

        /// <summary>
        /// Các hiệu ứng có tác dụng của mã dòng id ở cấp dòng n: mỗi hiệu ứng một Affix cùng mã dòng J, cấp L, số thứ tự I (như Jx2Attrs.Line).
        /// Trị (a + (n − 1)·b) / 10 nhân hệ số; khóa phần trăm của CURVE ghi dạng phần (chia thêm 100, làm tròn 4 chữ số), khóa điểm làm tròn
        /// như Math.round của JS (Js.Round, như KimXa.Effect). Hiệu ứng kích hoạt (mã dòng có trong TRIGS, vòng F3) ra một Affix khóa TRIG_KEY
        /// mang trị của dòng trạng thái (không theo cấp dòng). Hiệu ứng game chưa có thì bỏ
        /// </summary>
        public static List<Affix> Effects(string id, int n)
        {
            var res = new List<Affix>();
            if (id == null || !ATTRS.TryGetValue(id, out var a)) return res;
            var tg = TrigOf(id);
            for (int i = 0; i < a.Effs.Length; i++)
            {
                if (tg != null && IsTrigEff(a.Effs[i])) { res.Add(new Affix { K = TRIG_KEY, V = tg.V, J = id, L = n, I = i > 0 ? i : (double?)null }); continue; }
                if (!KeyOf(a.Effs[i], out var key, out var m)) continue;
                double v = (a.Effs[i].A + (n - 1) * a.Effs[i].B) / RAW_DIV * m;
                v = !ELE_KEY.ContainsKey(key) && Jx2Attrs.CURVE[key].Pct ? Math.Round(v / 100, 4) : Js.Round(v);
                res.Add(new Affix { K = key, V = v, J = id, L = n, I = i > 0 ? i : (double?)null });
            }
            return res;
        }
        /// <summary>Hiệu ứng kích hoạt (state_be_attacked_2_magic, state_npc_event_2_magic) của mã dòng có trong TRIGS</summary>
        static bool IsTrigEff(VsEff e) => e.Magic != null && e.Magic.EndsWith("_2_magic", StringComparison.Ordinal);
        /// <summary>
        /// Dòng có ít nhất một hiệu ứng game đã có ở bậc cấp món tier (dòng không còn hiệu ứng nào thì không được rút). Dòng kích hoạt có trong
        /// TRIGS (2.23, 2.24 từ vòng F3) tính là có hiệu ứng
        /// </summary>
        public static bool Live(VsLine l, int tier)
        {
            if (l == null || tier < 1 || tier > l.Attr.Length || !ATTRS.TryGetValue(l.Attr[tier - 1], out var a)) return false;
            if (TrigOf(l.Attr[tier - 1]) != null) return true;
            foreach (var e in a.Effs) if (KeyOf(e, out _, out _)) return true;
            return false;
        }

        /* ---------- Tạo món ---------- */

        /// <summary>
        /// Rút một dòng của nhóm zone theo tỉ trọng của phần part (RandomSelected của armory_box.lua), chỉ trong các dòng còn tác dụng ở bậc
        /// tier; null khi nhóm không còn dòng nào
        /// </summary>
        public static VsLine Roll(int zone, int part, int tier, Rng rng)
        {
            int k = Math.Max(1, Math.Min(4, part)) - 1; double sum = 0;
            foreach (var l in LINES) if (l.Zone == zone && l.W[k] > 0 && Live(l, tier)) sum += l.W[k];
            if (!(sum > 0)) return null;
            double x = rng.Next() * sum; VsLine pick = null;
            foreach (var l in LINES)
            {
                if (l.Zone != zone || l.W[k] <= 0 || !Live(l, tier)) continue;
                pick = l; x -= l.W[k]; if (x < 0) break;
            }
            return pick;
        }
        /// <summary>Lựa chọn thứ no của nhóm zone (thứ tự trong tMagicInfo); null nếu không có</summary>
        public static VsLine LineAt(int zone, int no)
        {
            foreach (var l in LINES) if (l.Zone == zone && l.No == no) return l;
            return null;
        }
        /// <summary>Lựa chọn của nhóm dòng có mã dòng id ở bậc cấp món bất kỳ (thẻ đồ tra mô tả dòng từ Affix.J); null nếu không có</summary>
        public static VsLine LineOf(string id)
        {
            if (id == null) return null;
            foreach (var l in LINES) if (Array.IndexOf(l.Attr, id) >= 0) return l;
            return null;
        }
        /// <summary>Cấp dòng của lựa chọn l trên món p phẩm chất q: cấp dòng gốc của script cộng AttributeLevelAdd của phẩm chất (armory_quality.txt)</summary>
        public static int LineLv(VsLine l, VsPiece p, double q) => l.Lv[LineTier(p) - 1] + QUALITY_LV[Math.Max(0, Math.Min(QUALITY_LV.Length - 1, (int)q))];

        static Item Blank(VsPiece p, double q, double id) => new Item
        {
            Id = id, Slot = p.Slot, T = p.Id, Lvl = REQ_LVL, Q = Math.Max(0, Math.Min(QUALITY_LV.Length - 1, Math.Floor(q))), Name = p.Name,
            Affix = new List<Affix>(), Dur = DUR, DurMax = DUR,
        };
        static void AddLine(Item it, VsPiece p, VsLine l) { if (l != null) it.Affix.AddRange(Effects(l.Attr[LineTier(p) - 1], LineLv(l, p, it.Q))); }

        /// <summary>
        /// Món Văn Sức p mới, phẩm chất q (0 Vỡ … 3 Hoàn Mỹ), cấp yêu cầu REQ_LVL, chưa cường hóa: ba dòng, dòng 1, 2 rút theo tỉ trọng của phần
        /// ứng với detail của món, dòng 3 cố định (một lựa chọn); cấp dòng = 1 + phẩm chất. Không khóa (Văn Sức giao dịch được, server cờ giao
        /// dịch 0). rng là RNG riêng của nơi tạo món
        /// </summary>
        public static Item Make(VsPiece p, double q, double id, Rng rng)
        {
            var it = Blank(p, q, id); int part = Part(p), tier = LineTier(p);
            for (int z = 1; z <= ZONES; z++) AddLine(it, p, Roll(z, part, tier, rng));
            return it;
        }
        /// <summary>Món với đúng các lựa chọn dòng nos[k] của nhóm k + 1 (khắc bản Linh Hoạt, Hoàn Mỹ cho chọn từng dòng); lựa chọn hết tác dụng thì bỏ</summary>
        public static Item MakeWith(VsPiece p, double q, double id, params int[] nos)
        {
            var it = Blank(p, q, id); int tier = LineTier(p);
            for (int z = 1; z <= ZONES && z <= nos.Length; z++) { var l = LineAt(z, nos[z - 1]); if (Live(l, tier)) AddLine(it, p, l); }
            return it;
        }

        /* ---------- Ô, kháng theo cường hóa, bộ ---------- */

        /// <summary>
        /// Ô mà món Văn Sức sẽ vào khi mặc (Items.EquipSlot gọi): trang sức vào TSUC nếu trống, không thì TSUC2 nếu trống, đầy cả hai thì thay
        /// món yếu hơn (cấp món, phẩm chất, cường hóa; bằng nhau thì ô đầu). Món khác vào đúng ô của nó
        /// </summary>
        public static string EquipSlot(JsMap<Item> eq, Item it)
        {
            if (it.Slot != TSUC) return it.Slot;
            var a = eq[TSUC]; var b = eq[TSUC2];
            if (a == null || a == it) return TSUC;
            if (b == null || b == it) return TSUC2;
            return Rank(a) <= Rank(b) ? TSUC : TSUC2;
        }
        static double Rank(Item x) => (Piece(x.T)?.Lvl ?? 0) * 1000 + x.Q * 100 + x.Plus;

        /// <summary>Điểm thủ đúng hệ của món p ở cấp cường hóa plus (armory_level.txt, cột Fastness theo cấp món): cấp 1 từ 10 (+0) tới 100 (+15)</summary>
        public static double Fastness(VsPiece p, double plus)
        {
            if (p == null) return 0;
            var e = ENHANCE[(int)Math.Max(0, Math.Min(ENHANCE.Length - 1, plus))];
            return e.Fast[Math.Max(1, Math.Min(e.Fast.Length, p.Lvl)) - 1];
        }
        /// <summary>Cấp cường hóa cao nhất (+15)</summary>
        public static int PlusMax => ENHANCE.Length - 1;

        /// <summary>Bộ theo mã; null nếu không có</summary>
        public static VsSuit Suit(double id)
        {
            foreach (var s in SUITS) if (s.Id == id) return s;
            return null;
        }
        /// <summary>Số món cùng mã bộ phải mặc để bật thưởng bộ (VNG: đủ năm món)</summary>
        public static int SuitNeed => SLOTS.Length;
        static Dictionary<double, Affix[]> suitLive;
        static readonly Affix[] NONE = new Affix[0];
        /// <summary>Hiệu ứng có tác dụng của mọi dòng thưởng của bộ id (quy đổi một lần rồi giữ; CalcStats đọc mỗi lần, không cấp phát)</summary>
        public static Affix[] SuitLive(double id)
        {
            if (suitLive == null)
            {
                var d = new Dictionary<double, Affix[]>();
                foreach (var s in SUITS)
                {
                    var l = new List<Affix>(); for (int i = 0; i < s.Attr.Length; i++) l.AddRange(Effects(s.Attr[i], s.Lv[i]));
                    d[s.Id] = l.ToArray();
                }
                suitLive = d;
            }
            return suitLive.TryGetValue(id, out var x) ? x : NONE;
        }

        /* ---------- Điểm công, thủ ngũ hành ---------- */

        /// <summary>Cộng hiệu ứng f vào điểm công (atk), thủ (def) năm hệ nếu là khóa ea_, ed_ (mọi hệ thì cộng cả năm); false là khóa khác</summary>
        public static bool AddEle(double[] atk, double[] def, Affix f)
        {
            if (f == null || !EleKey(f.K, out bool a, out int e)) return false;
            var arr = a ? atk : def; if (arr == null) return true;
            if (e < 0) for (int i = 0; i < arr.Length; i++) arr[i] += f.V;
            else if (e < arr.Length) arr[e] += f.V;
            return true;
        }
        /// <summary>Z của công thức VNG: tổng mỗi hệ max(0, công người đánh − thủ người bị đánh); mảng null coi là 0</summary>
        public static double EleZ(double[] atk, double[] def)
        {
            if (atk == null) return 0;
            double z = 0;
            for (int i = 0; i < atk.Length; i++) { double d = atk[i] - (def != null && i < def.Length ? def[i] : 0); if (d > 0) z += d; }
            return z;
        }
        /// <summary>Hệ số sát thương theo điểm công, thủ ngũ hành (Game.Hit): 1 + 0,5·Z/(Z + 100), Z = 0 thì 1</summary>
        public static double EleMul(double[] atk, double[] def)
        {
            double z = EleZ(atk, def);
            return z > 0 ? 1 + ELE_K * z / (z + ELE_C) : 1;
        }
    }
}
