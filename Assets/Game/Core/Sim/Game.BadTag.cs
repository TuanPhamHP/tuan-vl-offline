// Trạng thái xấu cạnh tên trên đầu (chủ dự án 28/12/2026): "VanA(Choáng, Chậm)". Gom buff xấu đang dính thành mặt nạ bit theo cờ của Buff
// (Stun, Root, Slow, Dps) và tên buff (Stun mang tên "Ngủ say", "Hỗn loạn", "Tê liệt" thì gọi đúng tên đó), rồi tra chuỗi dựng sẵn theo mặt
// nạ nên mỗi khung không tạo chuỗi mới. Chỉ đọc state, HUD gọi.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Tên hiển thị của từng bit, theo thứ tự in: Loạn, Choáng, Ngủ, Tê liệt, Định thân, Chậm, Độc</summary>
        public static readonly string[] BAD_NAMES = { "Loạn", "Choáng", "Ngủ", "Tê liệt", "Định thân", "Chậm", "Độc" };
        public const int BAD_LOAN = 1, BAD_CHOANG = 2, BAD_NGU = 4, BAD_TE = 8, BAD_DINH = 16, BAD_CHAM = 32, BAD_DOC = 64;
        static readonly string[] badText = new string[1 << 7];

        /// <summary>Mặt nạ trạng thái xấu đang dính trên actor a (0 là không có)</summary>
        public static int BadMask(Actor a)
        {
            var l = a?.Buffs; if (l == null) return 0;
            int m = 0;
            for (int i = 0; i < l.Count; i++)
            {
                var b = l[i]; if (b == null || b.Good) continue;
                if (b.Stun == true)
                {
                    string n = b.Name ?? "";
                    m |= n.IndexOf("loạn", StringComparison.OrdinalIgnoreCase) >= 0 ? BAD_LOAN
                        : n.IndexOf("Ngủ", StringComparison.OrdinalIgnoreCase) >= 0 ? BAD_NGU
                        : n.IndexOf("Tê liệt", StringComparison.OrdinalIgnoreCase) >= 0 ? BAD_TE : BAD_CHOANG;
                }
                if (b.Root == true) m |= BAD_DINH;
                if (b.Slow > 0) m |= BAD_CHAM;
                if (b.Dps > 0) m |= BAD_DOC;
            }
            return m;
        }

        /// <summary>Phần thêm sau tên theo mặt nạ, ví dụ "(Choáng, Chậm)"; mặt nạ 0 thì chuỗi rỗng</summary>
        public static string BadText(int mask)
        {
            mask &= badText.Length - 1; if (mask == 0) return "";
            var s = badText[mask]; if (s != null) return s;
            var parts = new List<string>();
            for (int i = 0; i < BAD_NAMES.Length; i++) if ((mask & (1 << i)) != 0) parts.Add(BAD_NAMES[i]);
            return badText[mask] = "(" + string.Join(", ", parts) + ")";
        }

        /// <summary>Tên kèm trạng thái xấu của actor a: "VanA(Choáng, Chậm)"; không dính gì thì trả nguyên tên</summary>
        public static string WithBad(string name, Actor a) { int m = BadMask(a); return m == 0 ? name : name + BadText(m); }
    }
}
