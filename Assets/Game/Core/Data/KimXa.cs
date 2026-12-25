// Kim Xà: trang bị dưỡng thành JX2 (áo choàng, huy chương, giày), docs/thiet-ke/kim-xa.md, chủ dự án duyệt 24/12/2026 (trang duyệt
// "Duyệt Kim Xà cấp 1"). Bảng món và nhóm dòng ở KimXaData.cs (sinh bởi Tools/Jx2Gen/gen_kimxa.py); tệp này là kiểu dữ liệu, ô, túi
// Ngự Các và cách rút dòng. Vòng 1 chỉ có bậc 1 sao, cấp dưỡng thành luôn là 1.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một món Kim Xà: mã mẫu JX2 (detail_particular), ô, tên, lời dẫn, phòng thủ, độ bền, số sao, cấp yêu cầu, mã bảng dưỡng thành</summary>
    public sealed class KxPiece
    {
        public readonly string Id, Slot, Name, Desc;
        public readonly double PDef, MDef, Dur, Star, Lvl;
        public readonly int Grow, Unlock, Exp;
        public KxPiece(string id, string slot, string name, string desc, double pdef, double mdef, double dur, double star, double lvl, int grow, int unlock, int exp)
        {
            Id = id; Slot = slot; Name = name; Desc = desc; PDef = pdef; MDef = mdef; Dur = dur; Star = star; Lvl = lvl; Grow = grow; Unlock = unlock; Exp = exp;
        }
    }

    /// <summary>Một dòng hiện: nhóm rút dòng, cấp dòng tăng Step mỗi LvUp cấp dưỡng thành</summary>
    public readonly struct KxGrow
    {
        public readonly int Group, Step, LvUp;
        public KxGrow(int group, int step, int lvUp) { Group = group; Step = step; LvUp = lvUp; }
    }

    /// <summary>Một dòng ẩn: mở ở cấp dưỡng thành Lv, rút từ nhóm Group</summary>
    public readonly struct KxUnlock
    {
        public readonly int Lv, Group;
        public KxUnlock(int lv, int group) { Lv = lv; Group = group; }
    }

    /// <summary>Một dòng của nhóm: mã dòng JX2, loại hiệu ứng, trị a, b (trị ở cấp dòng n là a + (n − 1)·b, hiện chia 10), trọng số, nhóm xung đột, hạng, cấp dòng</summary>
    public sealed class KxLine
    {
        public readonly int Group, Rate, Conflict, Lv;
        public readonly string Id, Magic, Grade;
        public readonly double A, B;
        public KxLine(int group, string id, string magic, double a, double b, int rate, int conflict, string grade, int lv)
        {
            Group = group; Id = id; Magic = magic; A = a; B = b; Rate = rate; Conflict = conflict; Grade = grade; Lv = lv;
        }
    }

    public static partial class KimXa
    {
        /// <summary>Ba ô Kim Xà, ngoài Items.SLOTS để đồ rơi ngẫu nhiên không sinh ra Kim Xà</summary>
        public static readonly string[] SLOTS = { "cape", "badge", "foot" };
        /// <summary>Túi Kim Xà (vật phẩm 2/1/30544 "Túi Trang Bị Kim Xà Cuồng Vũ" của JX2), bán ở Ngự Các giá BAG_XU xu như VNG lúc ra mắt (trang duyệt KX-6)</summary>
        public const string BAG = "tui_kim_xa";
        public const double BAG_XU = 150;
        /// <summary>Trị số trong bảng item_attribute của dòng dưỡng thành gấp 10 lần số hiện (Sinh lực "2500;200" hiện +250, khớp tooltip VNG)</summary>
        public const double RAW_DIV = 10;

        static Dictionary<string, KxPiece> byId;
        public static KxPiece Piece(string t)
        {
            if (t == null) return null;
            if (byId == null) { var d = new Dictionary<string, KxPiece>(); foreach (var p in PIECES) d[p.Id] = p; byId = d; }
            return byId.TryGetValue(t, out var x) ? x : null;
        }
        /// <summary>Món là Kim Xà (theo mã mẫu)</summary>
        public static bool Is(Item it) => it != null && Piece(it.T) != null;
        public static bool IsSlot(string s) => Array.IndexOf(SLOTS, s) >= 0;

        /// <summary>
        /// Loại hiệu ứng riêng của Kim Xà quy sang khóa chỉ số của game, xét trước Jx2Attrs.MAGIC (chủ dự án 25/12/2026: điểm tổng lực công
        /// kích ngoại công, nội công tính vào Sát thương). Chỉ áp cho Kim Xà để dòng cùng loại trên đồ thường không đổi. Thể lực tối đa, kéo
        /// dài hỗ trợ tấn công, phòng thủ, tấn công phạm vi theo công thức engine (docs/thiet-ke/thuong-hai-chau.md mục 7)
        /// </summary>
        static readonly Dictionary<string, (string K, double M)> ALIAS = new Dictionary<string, (string, double)>
        {
            ["state_p_attack_point_add"] = ("dmg", 1), ["state_m_attack_point_add"] = ("dmg", 1),
            ["state_stamina_max_point_add"] = ("staminaPt", 1), ["state_stamina_max_percent_add"] = ("staminaP", 1),
            ["state_attack_buff_time"] = ("atkBuffT", 1), ["state_defence_buff_time"] = ("defBuffT", 1), ["state_spatter"] = ("spatter", 1),
        };
        static bool KeyOf(string magic, out string key, out double m)
        {
            if (magic != null && ALIAS.TryGetValue(magic, out var a)) { key = a.K; m = a.M; return true; }
            return Jx2Attrs.MagicKey(magic, out key, out m);
        }

        /// <summary>Cấp dòng của dòng hiện thứ i ở cấp dưỡng thành feed: tăng Step mỗi LvUp cấp (equip_feed_grow)</summary>
        public static int GrowLv(KxGrow g, double feed) => 1 + (int)Math.Floor(Math.Max(0, feed - 1) / Math.Max(1, g.LvUp)) * g.Step;

        /// <summary>
        /// Hiệu ứng của dòng l ở cấp dòng n theo khóa chỉ số của game (ALIAS rồi Jx2Attrs.MagicKey): trị (a + (n − 1)·b) / 10 nhân hệ số của loại
        /// hiệu ứng, khóa phần trăm chia thêm 100. Loại hiệu ứng game chưa có thì null (dòng đó không được rút, trang duyệt KX-5)
        /// </summary>
        public static Affix Effect(KxLine l, int n)
        {
            if (l == null || !KeyOf(l.Magic, out var key, out var m) || !Jx2Attrs.CURVE.TryGetValue(key, out var d)) return null;
            double v = (l.A + (n - 1) * l.B) / RAW_DIV * m;
            v = d.Pct ? Math.Round(v / 100, 4) : Js.Round(v);
            return new Affix { K = key, V = v, J = l.Id, L = n };
        }
        /// <summary>Dòng có tác dụng trong game (được rút)</summary>
        public static bool Live(KxLine l) => l.Rate > 0 && KeyOf(l.Magic, out var key, out _) && Jx2Attrs.CURVE.ContainsKey(key);

        /// <summary>Rút một dòng của nhóm theo trọng số, bỏ dòng game chưa có và dòng trùng nhóm xung đột với các dòng đã rút</summary>
        public static KxLine Roll(int group, Rng rng, HashSet<int> taken)
        {
            double sum = 0;
            foreach (var l in LINES) if (l.Group == group && Live(l) && !taken.Contains(l.Conflict)) sum += l.Rate;
            if (!(sum > 0)) return null;
            double x = rng.Next() * sum; KxLine pick = null;
            foreach (var l in LINES)
            {
                if (l.Group != group || !Live(l) || taken.Contains(l.Conflict)) continue;
                pick = l; x -= l.Rate; if (x < 0) break;
            }
            if (pick != null) taken.Add(pick.Conflict);
            return pick;
        }

        /// <summary>Dòng JX2 (mã dòng) của một hiệu ứng trên món</summary>
        public static KxLine LineOf(string id)
        {
            if (id == null) return null;
            foreach (var l in LINES) if (l.Id == id) return l;
            return null;
        }

        /// <summary>
        /// Món Kim Xà p mới (cấp dưỡng thành 1): phòng thủ, độ bền theo bảng; dòng hiện theo bảng phát triển, dòng ẩn theo bảng mở khóa
        /// rút ngay khi sinh (chưa có tác dụng tới khi mở, như tooltip VNG). Một nhóm xung đột chỉ ra một lần trên cả bốn dòng
        /// </summary>
        public static Item Make(KxPiece p, double id, Rng rng)
        {
            var it = new Item
            {
                Id = id, Slot = p.Slot, T = p.Id, Lvl = p.Lvl, Q = 1, Name = p.Name, Affix = new List<Affix>(), Hide = new List<Affix>(),
                Dur = p.Dur, DurMax = p.Dur, PDef = p.PDef, MDef = p.MDef,
            };
            var taken = new HashSet<int>();
            if (GROW.TryGetValue(p.Grow, out var gs))
                foreach (var g in gs) { var a = Effect(Roll(g.Group, rng, taken), GrowLv(g, 1)); if (a != null) it.Affix.Add(a); }
            if (UNLOCK.TryGetValue(p.Unlock, out var us))
                foreach (var u in us) { var l = Roll(u.Group, rng, taken); var a = Effect(l, l?.Lv ?? 1); if (a != null) it.Hide.Add(a); }
            return it;
        }

        /// <summary>Cấp dưỡng thành mở dòng ẩn thứ i của món (bảng mở khóa); 0 khi không có</summary>
        public static double UnlockLv(Item it, int i)
        {
            var p = Piece(it?.T); if (p == null || !UNLOCK.TryGetValue(p.Unlock, out var us) || i < 0 || i >= us.Length) return 0;
            return us[i].Lv;
        }
    }
}
