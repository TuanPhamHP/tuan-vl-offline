// Port của src/sim/items.ts.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một dòng thuộc tính: tên, trị số tối đa theo cấp đồ, có phải phần trăm, ô được ra (null là mọi ô)</summary>
    public sealed class AffixDef
    {
        public string Name;
        public Func<double, double> Max;
        public bool Pct;
        public string[] Slots;
    }

    public sealed class EnhanceCostDef { public double Money, Iron, Rate; }

    public static class Items
    {
        /// <summary>
        /// Sáu ô trang bị theo JX2 (trang duyệt "Duyệt đồ JX2" 22/12/2026): vũ khí, mão, áo, hạ y và hai ô trang sức. Khóa ô giữ như cũ:
        /// ring, pendant là Trang sức 1, 2 và nhận cùng một loại món (Slot "ring": hương nang, ngọc bội, hộ phù, nhẫn). Ô giày bỏ; giày,
        /// ngọc bội cũ trong save đổi thành trang sức (Items.ToJx2)
        /// </summary>
        public static readonly string[] SLOTS = { "weapon", "helm", "armor", "pants", "ring", "pendant" };
        public static readonly JsMap<string> SLOT_NAME = new JsMap<string> { ["weapon"] = "Vũ khí", ["helm"] = "Mão", ["armor"] = "Áo", ["pants"] = "Hạ y", ["boots"] = "Giày", ["pendant"] = "Trang sức", ["ring"] = "Trang sức",
            // Ba ô Kim Xà (Data/KimXa.SLOTS)
            ["cape"] = "Áo choàng", ["badge"] = "Huy chương", ["foot"] = "Giày",
            // Năm ô Văn Sức (Data/VanSuc.SLOTS): hai ô trang sức cùng tên
            ["vs_mu"] = "Văn Sức Quán", ["vs_ao"] = "Văn Sức Y", ["vs_quan"] = "Văn Sức Trang", ["vs_tsuc"] = "Văn Sức Giới Chỉ", ["vs_tsuc2"] = "Văn Sức Giới Chỉ",
            // Ba ô ngoại trang (Data/ThoiTrang.SLOTS)
            ["tt_mu"] = "Ngoại trang nón", ["tt_ao"] = "Ngoại trang áo", ["tt_quan"] = "Ngoại trang quần",
            // Ba ô trang sức đeo hông (Data/TrangSuc.SLOTS)
            ["ts_dau"] = "Trang sức đầu vai", ["ts_lung"] = "Trang sức lưng", ["ts_chan"] = "Trang sức chân" };
        /// <summary>Ô trang sức thứ hai: món Slot "ring" mặc vào ô ring hoặc ô này (EquipSlot)</summary>
        public const string RING2 = "pendant";
        public static readonly string[] Q_NAME = { "Thường", "Tốt", "Hiếm", "Cực phẩm", "Thần binh" };
        public static readonly string[] Q_COLOR = { "#cfc3ad", "#7fc06a", "#68a9dd", "#c48be8", "#f2c14e" };
        /// <summary>Màu sáu phẩm cấp dược phẩm: năm màu phẩm chất đồ, thêm đỏ cam cho Tiên phẩm</summary>
        public static readonly string[] POT_COLOR = { "#cfc3ad", "#7fc06a", "#68a9dd", "#c48be8", "#f2c14e", "#ff7a45" };

        static readonly string[] TIER = { "Thô", "Thanh Phong", "Huyền Thiết", "U Minh", "Hàn Tinh", "Xích Viêm", "Thiên Cương" };
        static readonly JsMap<string[]> NOUN = new JsMap<string[]>
        {
            ["helm"] = new[] { "Khăn", "Mũ", "Quan" }, ["armor"] = new[] { "Trường Bào", "Giáp Y", "Chiến Bào" }, ["pants"] = new[] { "Quần", "Khố", "Chiến Quần" }, ["boots"] = new[] { "Hài", "Ngoa", "Bộ Vân Hài" },
            ["pendant"] = new[] { "Ngọc Bội", "Hộ Phù", "Ngọc Hoàn" }, ["ring"] = new[] { "Chỉ Hoàn", "Nhẫn", "Ban Chỉ" },
        };

        /// <summary>Trị số tối đa của từng dòng thuộc tính theo cấp đồ</summary>
        public static readonly JsMap<AffixDef> AFFIX = new JsMap<AffixDef>
        {
            ["atkP"] = new AffixDef { Name = "Công lực", Max = l => 0.04 + l * 0.0014, Pct = true, Slots = new[] { "weapon", "ring", "pendant" } },
            ["hpP"] = new AffixDef { Name = "Sinh lực", Max = l => 0.04 + l * 0.0015, Pct = true, Slots = new[] { "armor", "helm", "pendant", "pants" } },
            ["defP"] = new AffixDef { Name = "Phòng thủ", Max = l => 0.06 + l * 0.002, Pct = true, Slots = new[] { "armor", "helm", "boots", "pants" } },
            ["crit"] = new AffixDef { Name = "Chí mạng", Max = l => 0.02 + l * 0.0006, Pct = true, Slots = new[] { "weapon", "ring", "helm" } },
            ["critD"] = new AffixDef { Name = "Sát thương chí mạng", Max = l => 0.08 + l * 0.003, Pct = true, Slots = new[] { "weapon", "ring" } },
            ["haste"] = new AffixDef { Name = "Tốc độ ra đòn", Max = l => 0.03 + l * 0.0008, Pct = true, Slots = new[] { "weapon", "ring", "boots" } },
            ["leech"] = new AffixDef { Name = "Hút máu", Max = l => 0.01 + l * 0.0003, Pct = true, Slots = new[] { "weapon", "pendant" } },
            ["mpRegen"] = new AffixDef { Name = "Hồi nội lực mỗi giây", Max = l => 0.6 + l * 0.05, Pct = false, Slots = new[] { "pendant", "helm", "armor" } },
            ["speed"] = new AffixDef { Name = "Tốc độ chạy", Max = l => 0.04 + l * 0.0008, Pct = true, Slots = new[] { "boots" } },
            ["xpP"] = new AffixDef { Name = "Kinh nghiệm nhận", Max = l => 0.03 + l * 0.0008, Pct = true, Slots = new[] { "pendant", "ring" } },
            ["goldP"] = new AffixDef { Name = "Tiền rơi", Max = l => 0.06 + l * 0.0015, Pct = true, Slots = new[] { "boots", "ring" } },
            ["coluc"] = new AffixDef { Name = "Sức Mạnh", Max = l => 2 + l * 0.5, Pct = false },
            ["noinang"] = new AffixDef { Name = "Nội Công", Max = l => 2 + l * 0.5, Pct = false },
            ["thechat"] = new AffixDef { Name = "Dẻo Dai", Max = l => 2 + l * 0.5, Pct = false },
            ["khihai"] = new AffixDef { Name = "Khí Hải", Max = l => 2 + l * 0.5, Pct = false },
            ["phanxa"] = new AffixDef { Name = "Thân Pháp", Max = l => 2 + l * 0.5, Pct = false },
            ["cambien"] = new AffixDef { Name = "Linh Hoạt", Max = l => 2 + l * 0.5, Pct = false },
            ["ychi"] = new AffixDef { Name = "Ý Chí", Max = l => 2 + l * 0.5, Pct = false },
            ["mayman"] = new AffixDef { Name = "May Mắn", Max = l => 2 + l * 0.5, Pct = false },
        };
        public static string FmtAffix(Affix a) => a.L != null || AFFIX[a.K] == null ? Jx2Attrs.Text(a) :
            AFFIX[a.K].Name + " +" + (AFFIX[a.K].Pct ? Js.Fixed(a.V * 100, 1).Replace('.', ',') + "%" : (a.K == "mpRegen" ? Js.Fixed(a.V, 1).Replace('.', ',') : Js.Num(Js.Round(a.V))));

        /// <summary>Độ bền tối đa theo phẩm chất</summary>
        public static double DUR_MAX(double q) => 80 + q * 20;

        /// <summary>Bậc áo 3D của một món đồ theo cấp: 1 (cấp 1 đến 15) tới 5 (từ cấp 61); chỉ dùng cho ngoại hình 3D (Look.gear, ARMOR_LOOK)</summary>
        public static double GearTier(double lvl) => Math.Min(5, 1 + Math.Floor((Math.Max(1, lvl) - 1) / 15));
        /// <summary>
        /// Bậc tranh và tên của đồ lớp nền theo cấp, khớp tên bậc TIER: 1 (cấp 1 đến 9, Thô) tới 7 (từ cấp 60, Thiên Cương), mỗi bậc 10 cấp.
        /// Tách khỏi gearTier: đổi số bậc tranh không đổi áo 3D (chủ dự án chốt 16/12/2026, docs/thiet-ke/giao-dien/trang-bi.md mục 4)
        /// </summary>
        public static double LookTier(double lvl) => 1 + Math.Min(TIER.Length - 1, Math.Floor(Math.Max(1, lvl) / 10));
        /// <summary>Id tên và tranh của đồ lớp nền: bậc tranh và loại vũ khí (vũ khí) hoặc ô (món khác), ví dụ t1_sword, t2_helm</summary>
        public static string LookKey(Item it) => "t" + Js.Num(LookTier(it.Lvl)) + "_" + (it.Slot == "weapon" ? it.WeaponType ?? "" : it.Slot);
        /// <summary>Tên riêng, lời dẫn và tranh của món; món chưa có dòng trong BASE_LOOKS thì null</summary>
        public static LacKiem.Data.ItemLook ItemLook(Item it) => ItemLooks.BASE_LOOKS[LookKey(it)];
        /// <summary>
        /// Tên hiển thị: món JX2 lấy tên mẫu; đồ lớp nền lấy tên riêng theo bảng nếu có, không thì tên lưu trên món (đồ cũ giữ tên ghép
        /// trong save, chỉ đổi lúc hiển thị)
        /// </summary>
        public static string ItemName(Item it) => (BatQuai.IsVo(it) ? BatQuai.VO_PRE : "") + (Jx2Items.Get(it.T)?.Name ?? ItemLook(it)?.Name ?? it.Name);

        /// <summary>
        /// Trang sức (món Slot "ring" ở hai ô ring, pendant; ngọc bội cũ Slot "pendant"): không cường hóa được và không hiện cấp +N ở đâu cả (chủ
        /// dự án chốt 29/12/2026, docs/thiet-ke/gia-cho-cuong-hoa.md mục 5.4). Trang sức JX2 không có chỉ số gốc nào tăng theo cường hóa mà
        /// Chars.CalcStats cộng, nên cấp +N chỉ là con số vô nghĩa. Món đã có +N trong save hay của bot giữ nguyên dữ liệu, chỉ ẩn lúc hiển thị
        /// </summary>
        public static bool IsJewel(Item it) => it != null && (it.Slot == "ring" || it.Slot == RING2);
        /// <summary>Lý do lệnh cường hóa trả khi món là trang sức (Game.EnhanceWhy, SafeWhy, SoulWhy)</summary>
        public const string JEWEL_NO_ENH = "Trang sức không cường hóa được.";
        /// <summary>Cấp cường hóa được hiện và tính giá của món: trang sức luôn 0 (IsJewel), món khác là it.Plus</summary>
        public static double PlusOf(Item it) => it == null || IsJewel(it) ? 0 : it.Plus;
        /// <summary>Hậu tố " +N" sau tên món ở thẻ, ô đồ, nhật ký, Chợ; món +0 và trang sức không có (PlusOf)</summary>
        public static string PlusTag(Item it) { double p = PlusOf(it); return p > 0 ? " +" + Js.Num(p) : ""; }

        /// <summary>Ô mà món sẽ vào khi mặc: trang sức vào ô ring nếu trống, không thì ô trang sức thứ hai nếu trống, đầy cả hai thì thay món yếu hơn</summary>
        public static string EquipSlot(JsMap<Item> eq, Item it)
        {
            // Trang sức Văn Sức vào một trong hai ô Văn Sức Giới Chỉ
            if (it.Slot == VanSuc.TSUC) return VanSuc.EquipSlot(eq, it);
            if (it.Slot != "ring") return it.Slot;
            var a = eq["ring"]; var b = eq[RING2];
            if (a == null || a == it) return "ring";
            if (b == null || b == it) return RING2;
            return a.Atk + a.Hp <= b.Atk + b.Hp ? "ring" : RING2;
        }

        /// <summary>
        /// Gắn mẫu JX2 cho món: tên, mã mẫu, loại vũ khí theo mẫu. Món mới sinh (fresh) giữ chỉ số theo đường cong của game (MakeItem)
        /// nhân hệ số mạnh yếu K của mẫu, nên nhịp lên cấp giữ như cũ; đồ cũ trong save đổi sang mẫu cùng ô, cấp gần nhất, giữ nguyên
        /// chỉ số, phẩm chất, cường hóa (đề xuất "Đồ cũ trong bản lưu"). Giày, ngọc bội (ô đã bỏ) thành trang sức: trang sức có cả công
        /// lực của nhẫn cũ và nửa sinh lực của ngọc bội cũ. Không có mẫu hợp thì để nguyên món
        /// </summary>
        public static void ApplyJx2(Item it, string sex, string branch, bool fresh)
        {
            if (!Jx2Items.Loaded) return;
            if (it.Slot == "boots" || it.Slot == RING2) it.Slot = "ring";
            var t = Jx2Items.Pick(it.Slot, it.Lvl, it.Slot == "weapon" ? it.WeaponType : null, sex, branch, it.Id);
            // Vũ khí loại chưa có mẫu JX2 (loại riêng của game cũ như nỏ, phất trần) thì lấy mẫu vũ khí bất kỳ loại cùng cấp
            if (t == null && it.Slot == "weapon") t = Jx2Items.Pick("weapon", it.Lvl, null, sex, branch, it.Id);
            if (t == null) return;
            Fit(it, t, fresh);
        }
        /// <summary>Gắn mẫu t cho món: mã, tên, loại vũ khí; fresh thì nhân chỉ số gốc với hệ số K; trang sức có cả công lực và sinh lực</summary>
        static void Fit(Item it, ItemTpl t, bool fresh)
        {
            it.T = t.Id; it.Name = t.Name;
            // Chỉ số gốc JX2 của riêng món (docs/thiet-ke/chien-dau-jx2.md mục 4): gieo một lần bằng RNG riêng theo id món
            if (fresh || !HasJx2Base(it)) RollJx2Base(it, t);
            // Dòng thuộc tính kiểu JX2 (Data/Jx2Attrs, đợt 7a): thay dòng của đồ lớp nền bằng dòng ngẫu nhiên JX2 theo phẩm chất, gieo bằng
            // RNG riêng của món nên không lệch chuỗi ngẫu nhiên chiến đấu; dòng cố định của mẫu không lưu trên món
            // Món có mã bộ (đồ vàng có dòng cố định item_inhesion_attr: sư môn, chiến trường, Cửu Châu, Thái Hư, Tàng Kiếm, món theo bộ khác) chỉ có
            // dòng cố định, không thêm dòng ngẫu nhiên theo phẩm chất (trang-bi-su-mon-chien-truong.md mục 8)
            // Món dưỡng thành (Thiên Hạ Vô Song, Linh Đồ, Hào Hiệp, Ẩm Huyết…; docs/thiet-ke/duong-thanh.md) không có dòng ngẫu nhiên: dòng hiện, dòng ẩn
            // rút theo bảng dưỡng thành (KimXa.RollLines) bằng RNG riêng theo id món
            var dt = fresh ? KimXa.Dt(t.Id) : null;
            if (dt != null) KimXa.RollLines(it, dt, KimXa.ItemRng(it));
            else if (fresh && Jx2Attrs.Loaded) it.Affix = t.Set != 0 ? new List<Affix>() : Jx2Attrs.Roll(t, it.Lvl, it.Q, new Rng(it.Id * 7907 + 101));
            double m = 1 + 0.13 * it.Q;
            if (it.Slot == "weapon") { if (fresh) it.Atk = Js.Round(it.Atk * t.K); if (t.WType != null && Equipment.WEAPON_TYPES[t.WType] != null) it.WeaponType = t.WType; }
            else if (it.Slot == "ring") { if (!Tr(it.Atk)) it.Atk = Js.Round((2 + 0.8 * it.Lvl) * m); if (!Tr(it.Hp)) it.Hp = Js.Round((9 + 3.75 * it.Lvl) * m); }
            else if (fresh) it.Def = Js.Round(it.Def * t.K);
        }
        /// <summary>
        /// Món đúng mẫu t (mua ở cửa hàng NPC): đồ trắng phẩm Thường, cấp bằng cấp yêu cầu của mẫu, chỉ số theo đường cong của game nhân
        /// K. Gieo bằng RNG riêng theo id món nên không đụng chuỗi ngẫu nhiên chiến đấu
        /// </summary>
        public static Item FromTpl(ItemTpl t, double id, string sect) => FromTpl(t, id, sect, 0);
        /// <summary>
        /// Món đúng mẫu t ở phẩm q: chỉ số và dòng thuộc tính JX2 gieo theo phẩm q như đồ rơi ngẫu nhiên (bảng rơi server có MagicRate, như boss
        /// Lan Hoa); q 0 là món cửa hàng như trên
        /// </summary>
        public static Item FromTpl(ItemTpl t, double id, string sect, double q)
        {
            var it = MakeItem(new Rng(id + 7919), id, sect, t.Lvl, q, t.Slot, null, t.WType ?? (t.Slot == "weapon" ? "sword" : null));
            Fit(it, t, true);
            // Món theo bộ mang màu của bộ (TrangBiBo.SetQ); gán sau khi gieo nên chỉ số, độ bền, dòng thuộc tính vẫn như món phẩm Thường
            if (t.Line != null) it.Q = TrangBiBo.SetQ(t);
            // Món theo bộ mà server khóa giao dịch thì nhận về là đồ khóa (TrangBiBo.Locked)
            if (TrangBiBo.Locked(t)) it.Bind = true;
            return it;
        }
        static bool Tr(double v) => v != 0 && !double.IsNaN(v);
        /// <summary>
        /// Món đồ mặc JX2 (vũ khí, mão, áo, hạ y, trang sức) không thuộc hệ riêng ghi dòng vào Affix (Bát Quái, Thương Hải Châu, Kim Xà và món dưỡng
        /// thành khác, Văn Sức, ngoại trang): dòng trong Affix là dòng ngẫu nhiên hay dòng khai phong của Khí Phường
        /// </summary>
        public static bool JxGear(Item it)
        {
            if (it?.T == null || BatQuai.Is(it) || ThuongHai.Is(it) || KimXa.IsDt(it) || VanSuc.Is(it) || ThoiTrang.Is(it)) return false;
            return it.Slot == "weapon" || it.Slot == "helm" || it.Slot == "armor" || it.Slot == "pants" || it.Slot == "ring";
        }

        /// <summary>
        /// Hệ số chỉ số gốc ở cấp cường hóa p theo bảng JX2 (enhance_weapon, enhance_cloth/cap/shoe của server; trang duyệt "Duyệt đồ
        /// JX2" 22/12/2026): mỗi cấp cộng thêm phần trăm chỉ số gốc, vũ khí ENH_WEAPON, món khác ENH_ARMOR, cộng dồn qua các cấp
        /// </summary>
        public static double PlusMul(double p, bool weapon)
        {
            var t = weapon ? ENH_WEAPON : ENH_ARMOR; double s = 0; int n = (int)Math.Min(t.Length, Math.Max(0, p));
            for (int i = 0; i < n; i++) s += t[i];
            return 1 + s / 100;
        }
        public static double PlusMul(Item it) => PlusMul(it.Plus, it.Slot == "weapon");
        /// <summary>Tổng điểm cộng thêm của các cấp cường hóa 1..p theo bảng JX2 (giáp cộng thẳng điểm phòng: Tử Kim mão gốc 20, +13 ra 98)</summary>
        public static double PlusSum(double p, bool weapon)
        {
            var t = weapon ? ENH_WEAPON : ENH_ARMOR; double s = 0; int n = (int)Math.Min(t.Length, Math.Max(0, p));
            for (int i = 0; i < n; i++) s += t[i];
            return s;
        }

        /// <summary>Chỉ số JX2 của một món (Items.Jx2Of): sát thương ngoại công, nội công min–max của vũ khí; ngoại phòng, nội phòng của giáp</summary>
        public struct Jx2Stat { public double PMin, PMax, MMin, MMax, PDef, MDef; }
        /// <summary>Món đã có chỉ số gốc JX2 riêng (gieo khi sinh hoặc lúc nạp save cũ)</summary>
        public static bool HasJx2Base(Item it) => it.PMax > 0 || it.MMax > 0 || it.PDef > 0 || it.MDef > 0;
        /// <summary>
        /// Gieo chỉ số gốc JX2 của món theo mẫu t: mỗi đầu min, max ngoại, nội công và mỗi số phòng trong [0,9; 1,1] × bảng (đo trong game),
        /// RNG riêng theo id món để không lệch chuỗi ngẫu nhiên chiến đấu và để save cũ gieo lại ra cùng số; min không vượt max
        /// </summary>
        public static void RollJx2Base(Item it, ItemTpl t)
        {
            var r = new Rng(it.Id * 7919 + 31);
            it.PMin = Jx2Combat.RollBase(r, t.PMin); it.PMax = Math.Max(it.PMin + 1, Jx2Combat.RollBase(r, t.PMax));
            it.MMin = Jx2Combat.RollBase(r, t.MMin); it.MMax = t.MMax > 0 ? Math.Max(it.MMin + 1, Jx2Combat.RollBase(r, t.MMax)) : 0;
            if (t.PMax <= 0) { it.PMin = 0; it.PMax = 0; }
            it.PDef = Jx2Combat.RollBase(r, t.PDef); it.MDef = Jx2Combat.RollBase(r, t.MDef);
        }

        /// <summary>
        /// Gieo lại một đầu lực công v (số của bảng mẫu) khi mài bằng Ma Đao Thạch, theo hàm 0x77C6EE của engine (nhánh vũ khí sinh từ
        /// 01/09/2013): t = g_Random(100) + 1 chọn dải i của MonPhoBan.KNIFE_BANDS (t trong khoảng tổng trọng số trước i, tổng tới i), rồi
        /// d = (lo + hi) / 2, e = (hi − lo) / 2, x = v + v·d/100, n = ⌊2·x·e/100⌋ + 1, kết quả ⌊x − x·e/100 + g_Random(n)⌋. g_Random(n) là
        /// ⌊Next() × n⌋ của RNG riêng. Không nhỏ hơn 1 như RollBase [Đ]. band trả số thứ tự dải (0..4), −1 khi v không dương (giữ nguyên v)
        /// </summary>
        public static double KnifeRoll(Rng r, double v, out int band)
        {
            band = -1; if (!(v > 0)) return v;
            var B = MonPhoBan.KNIFE_BANDS; double t = Math.Floor(r.Next() * 100) + 1, acc = 0; int i = 0;
            for (; i < B.Length - 1; i++) { acc += B[i].W; if (t <= acc) break; }
            band = i;
            double d = (B[i].Lo + B[i].Hi) / 2, e = (B[i].Hi - B[i].Lo) / 2, x = v + v * d / 100, n = Math.Floor(2 * x * e / 100) + 1;
            return Math.Max(1, Math.Floor(x - x * e / 100 + Math.Floor(r.Next() * n)));
        }
        /// <summary>Số thấp nhất (dải đầu, g_Random ra 0) và cao nhất (dải cuối, g_Random ra n − 1) mà KnifeRoll có thể ra cho đầu v</summary>
        public static (double Lo, double Hi) KnifeSpan(double v)
        {
            if (!(v > 0)) return (v, v);
            var B = MonPhoBan.KNIFE_BANDS; var a = B[0]; var b = B[B.Length - 1];
            double ea = (a.Hi - a.Lo) / 2, xa = v + v * (a.Lo + a.Hi) / 2 / 100;
            double eb = (b.Hi - b.Lo) / 2, xb = v + v * (b.Lo + b.Hi) / 2 / 100, nb = Math.Floor(2 * xb * eb / 100) + 1;
            return (Math.Max(1, Math.Floor(xa - xa * ea / 100)), Math.Max(1, Math.Floor(xb - xb * eb / 100 + nb - 1)));
        }
        /// <summary>
        /// Đầu lực công v của bảng mẫu tính cho món it khi mài: đồ Bát Quái [Vô] nhân BatQuai.VO_K như lúc mua (Game.BqPhoi), không thì mài làm
        /// mất phần tăng của đồ [Vô]; món khác giữ nguyên v
        /// </summary>
        public static double KnifeBase(Item it, double v) => v > 0 && BatQuai.IsVo(it) ? Math.Round(v * BatQuai.VO_K) : v;
        /// <summary>
        /// Mài vũ khí: gieo lại bốn đầu lực công gốc PMin, PMax, MMin, MMax từ bảng mẫu t, mỗi đầu độc lập (KnifeRoll); đầu bằng 0 của mẫu giữ
        /// nguyên số trên món; đồ [Vô] lấy mẫu nhân VO_K (KnifeBase); sau đó min không vượt max như engine. Không đụng cường hóa, dòng thuộc tính, khóa hay trường nào khác
        /// </summary>
        public static void KnifeReroll(Item it, ItemTpl t, Rng r)
        {
            if (t.PMin > 0) it.PMin = KnifeRoll(r, KnifeBase(it, t.PMin), out _);
            if (t.PMax > 0) it.PMax = KnifeRoll(r, KnifeBase(it, t.PMax), out _);
            if (t.MMin > 0) it.MMin = KnifeRoll(r, KnifeBase(it, t.MMin), out _);
            if (t.MMax > 0) it.MMax = KnifeRoll(r, KnifeBase(it, t.MMax), out _);
            if (it.PMax > 0 && it.PMin > it.PMax) it.PMin = it.PMax;
            if (it.MMax > 0 && it.MMin > it.MMax) it.MMin = it.MMax;
        }
        /// <summary>
        /// Chỉ số JX2 của món đã tính cường hóa (chủ dự án 23/12/2026: vũ khí có Ngoại công, Nội kích dạng min–max; mão, áo, hạ y có Ngoại
        /// phòng, Nội phòng): vũ khí nhân dồn phần trăm từng cấp, làm tròn xuống mỗi cấp (đo: Vạn Nhẫn +14 hệ số 1,61–1,71); giáp cộng thẳng
        /// điểm (đo: Tử Kim mão gốc 21, +13 ra 98). Món không có chỉ số JX2, trang sức: mọi số bằng 0
        /// </summary>
        public static Jx2Stat Jx2Of(Item it) => Jx2At(it, it?.Plus ?? 0);
        /// <summary>
        /// Chỉ số JX2 của món it nếu nó ở cấp cường hóa plus (hàm thuần, không đổi món; Jx2Of là Jx2At ở cấp đang có): giá trị gốc trên thẻ đồ
        /// là Jx2At(it, 0), mức tăng lên cấp kế tiếp ở bảng Thợ rèn là Jx2At(it, plus + 1) trừ Jx2At(it, plus) (chủ dự án 29/12/2026)
        /// </summary>
        public static Jx2Stat Jx2At(Item it, double plus)
        {
            var r = new Jx2Stat(); if (it == null || !HasJx2Base(it)) return r;
            if (it.Slot == "weapon")
            {
                double a = it.PMin, b = it.PMax, c = it.MMin, d = it.MMax; int n = (int)Math.Min(ENH_WEAPON.Length, Math.Max(0, plus));
                for (int i = 0; i < n; i++)
                {
                    double k = 1 + ENH_WEAPON[i] / 100;
                    a = Math.Floor(a * k); b = Math.Floor(b * k); c = Math.Floor(c * k); d = Math.Floor(d * k);
                }
                r.PMin = a; r.PMax = b; r.MMin = c; r.MMax = d;
            }
            else if (it.PDef > 0 || it.MDef > 0) { double add = PlusSum(plus, false); r.PDef = it.PDef + add; r.MDef = it.MDef + add; }
            return r;
        }

        /// <summary>
        /// Mọi chỉ số gốc của món chịu ảnh hưởng của cường hóa ở Thợ rèn: món có chỉ số JX2 thì ngoại công, nội công min–max và ngoại phòng,
        /// nội phòng (Jx2At, như Chars.CalcStats cộng); món không có chỉ số JX2 thì công lực, phòng thủ, sinh lực lớp nền nhân PlusMul, làm tròn
        /// như thẻ đồ vẫn in (CalcStats chỉ cộng ba số này cho đồ lớp nền không có mẫu JX2). Thẻ đồ và bảng Thợ rèn chỉ đọc hàm này
        /// </summary>
        public struct EnhStat { public double PMin, PMax, MMin, MMax, PDef, MDef, Atk, Def, Hp; }
        /// <summary>Chỉ số gốc chịu ảnh hưởng cường hóa của món it nếu nó ở cấp cường hóa plus (hàm thuần; gốc là cấp 0)</summary>
        public static EnhStat EnhAt(Item it, double plus)
        {
            var r = new EnhStat(); if (it == null) return r;
            // Trang sức không cường hóa được (IsJewel): số gốc không đổi theo cấp +N còn sót trong save
            if (IsJewel(it)) plus = 0;
            if (HasJx2Base(it)) { var j = Jx2At(it, plus); r.PMin = j.PMin; r.PMax = j.PMax; r.MMin = j.MMin; r.MMax = j.MMax; r.PDef = j.PDef; r.MDef = j.MDef; }
            else
            {
                double m = PlusMul(plus, it.Slot == "weapon");
                r.Atk = Js.Round(it.Atk * m); r.Def = Js.Round(it.Def * m); r.Hp = Js.Round(it.Hp * m);
            }
            return r;
        }
        /// <summary>
        /// Mức tăng của từng chỉ số khi món it lên cấp cường hóa kế tiếp (EnhAt ở cấp + 1 trừ EnhAt ở cấp đang có); null khi món đã ở mức tối
        /// đa PlusMaxOf hay là trang sức (không cường hóa được, IsJewel)
        /// </summary>
        public static EnhStat? EnhNextGain(Item it)
        {
            if (it == null || IsJewel(it) || it.Plus >= PlusMaxOf(it)) return null;
            var a = EnhAt(it, it.Plus); var b = EnhAt(it, it.Plus + 1);
            return new EnhStat
            {
                PMin = b.PMin - a.PMin, PMax = b.PMax - a.PMax, MMin = b.MMin - a.MMin, MMax = b.MMax - a.MMax,
                PDef = b.PDef - a.PDef, MDef = b.MDef - a.MDef, Atk = b.Atk - a.Atk, Def = b.Def - a.Def, Hp = b.Hp - a.Hp,
            };
        }
        /// <summary>Phần trăm chỉ số gốc cộng thêm ở từng cấp cường hóa 1..20 (OutEnhance, InterEnhance của JX2): vũ khí và các món khác</summary>
        static readonly double[] ENH_WEAPON = { 1, 1, 3, 4, 5, 6, 10, 5, 5, 5, 3, 3, 3, 2, 2, 3, 3, 2, 2, 2 };
        static readonly double[] ENH_ARMOR = { 2, 3, 3, 6, 8, 12, 16, 5, 5, 5, 4, 4, 4, 3, 3, 3, 3, 2, 2, 2 };

        public static double RollQuality(Rng rng, double luck)
        {
            double r = rng.Next() / luck;
            if (r < 0.003) return 4;
            if (r < 0.022) return 3;
            if (r < 0.10) return 2;
            if (r < 0.34) return 1;
            return 0;
        }

        /// <summary>
        /// Sinh một món đồ lớp nền. Vũ khí mang một loại nhập môn của phái: phái có nhiều loại (Tân Thủ) thì gieo bằng `wrng`,
        /// một RNG riêng để không làm lệch chuỗi ngẫu nhiên của chiến đấu; không truyền `wrng` thì lấy loại đầu.
        /// </summary>
        /// <summary>weaponType: ép loại vũ khí (vũ khí của chế độ Thử võ công theo nhánh); null thì lấy loại nhập môn của phái như cũ</summary>
        public static Item MakeItem(Rng rng, double id, string sect, double lvl, double q, string slot = null, Rng wrng = null, string weaponType = null)
        {
            string s = slot ?? rng.Pick(SLOTS);
            double l = Math.Max(1, Js.Round(lvl));
            double m = (1 + 0.13 * q) * rng.Range(0.94, 1.06);
            var sd = Skills.SECTS[sect];
            double dm = DUR_MAX(q);
            var it = new Item { Id = id, Slot = s, Lvl = l, Q = q, Name = "", Atk = 0, Def = 0, Hp = 0, Affix = new List<Affix>(), Plus = 0, Dur = dm, DurMax = dm };
            if (s == "weapon") { var ts = sd.EntryWeaponTypes; it.Atk = Js.Round((7 + 2.7 * l) * m); it.WeaponType = weaponType ?? (wrng != null && ts.Count > 1 ? wrng.Pick(ts) : ts[0]); }
            if (s == "ring") it.Atk = Js.Round((2 + 0.8 * l) * m);
            if (s == "armor") { it.Def = Js.Round((5 + 2.3 * l) * m); it.Hp = Js.Round((10 + 4 * l) * m); }
            if (s == "helm") { it.Def = Js.Round((3 + 1.3 * l) * m); it.Hp = Js.Round((6 + 2.5 * l) * m); }
            // Quần: nằm giữa nón và áo (chủ dự án duyệt đề xuất 19/12/2026)
            if (s == "pants") { it.Def = Js.Round((4 + 1.8 * l) * m); it.Hp = Js.Round((8 + 3.2 * l) * m); }
            if (s == "boots") it.Def = Js.Round((3 + 1.3 * l) * m);
            if (s == "pendant") it.Hp = Js.Round((18 + 7.5 * l) * m);
            var pool = AFFIX.Keys().FindAll(k =>
            {
                var sl = AFFIX[k].Slots; return sl == null || Array.IndexOf(sl, s) >= 0;
            });
            for (int i = 0; i < q && pool.Count > 0; i++)
            {
                int at = (int)Math.Floor(rng.Next() * pool.Count);
                string k = pool[at]; pool.RemoveAt(at);
                double v = AFFIX[k].Max(l) * rng.Range(0.55, 1);
                if (!AFFIX[k].Pct && k != "mpRegen") v = Math.Max(1, Js.Round(v));
                it.Affix.Add(new Affix { K = k, V = v });
            }
            string tier = TIER[(int)LookTier(l) - 1];
            // Tên riêng theo bảng BASE_LOOKS nếu có; chưa có thì giữ tên ghép bậc với tên vũ khí hoặc danh từ theo ô
            it.Name = ItemLook(it)?.Name ?? (s == "weapon" ? tier + " " + Equipment.WEAPON_TYPES[it.WeaponType].Name : tier + " " + NOUN[s][(int)Math.Min(2, Math.Floor(q / 2))]);
            return it;
        }

        static readonly double[] SELL_Q = { 1, 1.8, 3.5, 8, 20 };
        static readonly double[] IRON_Q = { 1, 1.6, 3, 7, 18 };
        /// <summary>
        /// Tỉ lệ thành công khi cường hóa từ +p lên +(p+1), cấp đích 1..20 (docs/thiet-ke/gia-cho-cuong-hoa.md): +1..+10 theo SucessOdd của
        /// server JX2 (enhance/weapon_enhance.txt, cloth, cap…); +11..+15 theo VNG sau bảo trì 29/11/2024 (25, 20, 15, 6, 3%; server 20, 20, 10,
        /// 5, 1%); +16..+20 theo server (10, 7, 5, 4, 1%) vì VNG không công bố, kèm bảo hiểm số lần thất bại ENH_PITY của VNG
        /// </summary>
        static readonly double[] ENH_RATE = { 1, 0.7, 0.6, 0.5, 0.4, 0.3, 0.3, 0.3, 0.7, 0.2, 0.25, 0.2, 0.15, 0.06, 0.03, 0.1, 0.07, 0.05, 0.04, 0.01 };
        /// <summary>
        /// Trần cường hóa chung +15 (engine JX2 chỉ đọc 15 dòng, VNG "cấp 15 là cấp cuối" tới 2024). Từ 29/11/2024 VNG mở +16..+20 cho riêng nón,
        /// áo, quần, vũ khí (HI_SLOTS); món khác dừng ở +15
        /// </summary>
        public const double PLUS_HI = 15;
        public static readonly string[] HI_SLOTS = { "weapon", "helm", "armor", "pants" };
        /// <summary>Mức cường hóa tối đa của món: +20 với nón, áo, quần, vũ khí; +15 với món khác</summary>
        public static double PlusMaxOf(Item it) => it != null && Array.IndexOf(HI_SLOTS, it.Slot) >= 0 ? PLUS_MAX : PLUS_HI;
        /// <summary>
        /// Cường hóa +16..+20 của VNG: thất bại giữ nguyên cấp và cộng 1 điểm; đủ số lần thất bại ENH_PITY[cấp đích − 16] (15, 17, 20, 24, 30) thì
        /// lần kế chắc chắn thành công
        /// </summary>
        public static readonly double[] ENH_PITY = { 15, 17, 20, 24, 30 };
        public static double PityMax(double plus) => plus >= PLUS_HI && plus < PLUS_MAX ? ENH_PITY[(int)(plus - PLUS_HI)] : 0;
        /// <summary>
        /// Cấp của món sau một lần cường hóa thường thất bại từ cấp plus (engine JX2 0x8510d9, VNG "cấp 7 tới 15 thất bại rớt xuống 0"): về +10
        /// nếu đã Đại Định Hồn và đang từ +10, về +7 nếu đã Định Hồn và đang từ +7, còn lại về +0; từ +15 trở lên giữ nguyên (VNG +16..+20)
        /// </summary>
        public static double FailTo(Item it, double plus) => plus >= PLUS_HI ? plus : KimXa.EnhFailTo(it, plus);

        public static double SellPrice(Item i) => Js.Round((4 + i.Lvl * 2.2) * SELL_Q[(int)i.Q]);
        /// <summary>Phân giải được không: Kim Xà không phân giải (JX2 dùng món thừa làm thức ăn dưỡng thành, docs/thiet-ke/kim-xa.md), Văn Sức cũng không (van-suc.md mục 1), ngoại trang cũng không (thoi-trang.md mục 2)</summary>
        public static bool CanDismantle(Item i) => !KimXa.Is(i) && !VanSuc.Is(i) && !ThoiTrang.Is(i) && !BatQuai.Is(i);
        public static double IronYield(Item i) => Math.Max(1, Js.Round((1 + i.Lvl / 12) * IRON_Q[(int)i.Q]));
        public static EnhanceCostDef EnhanceCost(Item i) => new EnhanceCostDef
        {
            // Giá tăng chậm hơn bảng 12 cấp cũ (1,35 và 1,28 mỗi cấp) để +20 vẫn với tới được
            Money = Js.Round((30 + i.Lvl * 14) * JsMath.Pow(1.25, i.Plus)),
            Iron = Js.Round((2 + i.Lvl / 9) * JsMath.Pow(1.2, i.Plus)),
            // [..][i.plus] ?? 0: ngoài mảng (hoặc chỉ số lẻ) là undefined
            Rate = i.Plus >= 0 && i.Plus < ENH_RATE.Length && i.Plus == Math.Floor(i.Plus) ? ENH_RATE[(int)i.Plus] : 0,
        };
        /// <summary>Mức cường hóa cao nhất của mọi món (nón, áo, quần, vũ khí; PlusMaxOf cho từng món)</summary>
        public const double PLUS_MAX = 20;
        /// <summary>Giá sửa đầy độ bền (nhóm B): theo cấp, phẩm chất, cường hóa (trang sức không tính +N, PlusOf); tăng theo bình phương phần đã hỏng</summary>
        public static double RepairCost(Item i)
        {
            double lost = (i.DurMax - i.Dur) / i.DurMax;
            var R = Economy.REPAIR;
            return lost <= 0 ? 0 : Math.Max(1, Js.Round((R.Base + i.Lvl * R.PerLvl) * R.QMul[(int)i.Q] * (1 + PlusOf(i) * R.Plus) * lost * lost));
        }
    }
}
