// Luật và số cân bằng của thú cưỡi (bảng ngựa gốc JX2 sinh ở Mounts.cs bởi Tools/Jx2Gen/gen_horses.py).
// Số tốc chạy và giá ở đây là số quy đổi đề xuất (dữ liệu gốc không có số dùng thẳng được cho lõi), chờ chủ dự án duyệt.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static partial class Mounts
    {
        static Dictionary<string, MountDef> byId;

        /// <summary>Ngựa theo id; id lạ hoặc rỗng thì null. Bảng tra dựng lần đầu gọi (không phụ thuộc thứ tự khởi tạo của hai tệp partial)</summary>
        public static MountDef Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (byId == null)
            {
                var d = new Dictionary<string, MountDef>();
                foreach (var m in ALL) d[m.Id] = m;
                byId = d;
            }
            return byId.TryGetValue(id, out var r) ? r : null;
        }

        /// <summary>
        /// Tốc chạy thêm khi đang cưỡi, theo bậc ngựa: phần nhân thêm vào tốc chạy của nhân vật (0,3 là nhanh hơn 30%). Số quy đổi: JX2
        /// cộng tốc chạy theo từng con, ở đây gom theo bậc; ngựa quý bậc 7 và 9 nhỉnh hơn ngựa thường bậc 4.
        /// </summary>
        public static double SpeedOf(MountDef d)
        {
            if (d == null) return 0;
            double t = d.Tier;
            return t >= 9 ? 0.55 : t >= 7 ? 0.5 : t >= 4 ? 0.45 : t >= 3 ? 0.4 : t >= 2 ? 0.35 : 0.3;
        }

        /// <summary>
        /// Ngựa thưởng theo phái (tạm, dữ liệu gốc không ghi cách nhận): bái sư thì nhận con đầu, lên tới cấp yêu cầu của con kế tiếp thì
        /// nhận con đó. Dương Gia: Chiến mã sơ cấp (cấp 10), cao cấp (30), Tướng quân chiến mã (60), Nguyên soái chiến mã (75).
        /// </summary>
        static readonly Dictionary<string, string[]> LADDER = new Dictionary<string, string[]>
        {
            ["duonggia"] = new[] { "ma10", "ma22", "ma23", "ma24" },
        };
        /// <summary>Dãy ngựa thưởng của phái; phái không có thì null</summary>
        public static string[] LadderOf(string sect) => sect != null && LADDER.TryGetValue(sect, out var l) ? l : null;

        /// <summary>Vì sao nhân vật (phái, cấp) chưa cưỡi được con này; null là cưỡi được</summary>
        public static string UseWhy(MountDef d, string sect, double lvl)
        {
            if (d == null) return "Không có thú cưỡi này.";
            if (d.Sect != null && d.Sect != sect) return "Chỉ đệ tử " + (Skills.SECTS[d.Sect]?.Name ?? d.Sect) + " cưỡi được.";
            if (lvl < d.Lvl) return "Cần đạt cấp " + Js.Num(d.Lvl) + ".";
            return null;
        }

        /// <summary>Con tốt hơn khi tự chọn ngựa: bậc cao hơn, cùng bậc thì cấp yêu cầu cao hơn</summary>
        public static bool Better(MountDef a, MountDef b) => b == null || a.Tier > b.Tier || (a.Tier == b.Tier && a.Lvl > b.Lvl);
    }
}
