// Phần Văn Sức của Chars.CalcStats (docs/thiet-ke/van-suc.md mục 2, 3): điểm công, thủ ngũ hành của dòng, điểm thủ đúng hệ theo cường hóa,
// thưởng bộ năm món. Dữ liệu và quy đổi ở Data/VanSuc.cs.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public static partial class Chars
    {
        /// <summary>
        /// Gọi ngay sau vòng duyệt đồ đang mặc của CalcStats. Vòng đó đã cộng dòng thường của Văn Sức (tiềm năng, sinh lực %, sát thương…) qua
        /// AddAffix; khóa ea_, ed_ không có trong Pct.Add nên bị bỏ qua ở đó và được cộng ở đây vào điểm công (atk), thủ (def) năm hệ. Mỗi món
        /// còn hiệu lực cộng điểm thủ đúng hệ của nó theo cấp cường hóa (VanSuc.Fastness); mặc đủ năm ô Văn Sức cùng một mã bộ thì cộng dòng
        /// thưởng bộ (khóa ea_, ed_ vào điểm, khóa khác qua AddAffix). Không mặc Văn Sức thì atk, def là null (Game.Hit coi là 0), không cấp phát
        /// </summary>
        static void VanSucStats(Char c, JsMap<Item> equip, double[] a, Pct p, out double[] atk, out double[] def)
        {
            atk = null; def = null; int n = 0; double suit = -1;
            foreach (var s in VanSuc.SLOTS)
            {
                var it = equip[s]; var pc = VanSuc.Piece(it?.T); if (pc == null || !IsActive(c, it)) continue;
                if (atk == null) { atk = new double[Attrs.ELEMS.Length]; def = new double[Attrs.ELEMS.Length]; }
                if (it.Affix != null) foreach (var f in it.Affix) VanSuc.AddEle(atk, def, f);
                int e = VanSuc.ElemIdx(pc.Elem); if (e >= 0) def[e] += VanSuc.Fastness(pc, it.Plus);
                // Bộ: mọi món phải cùng một mã bộ khác 0
                n++; suit = n == 1 ? pc.Suit : suit == pc.Suit ? suit : 0;
            }
            if (n < VanSuc.SuitNeed || !(suit > 0)) return;
            foreach (var f in VanSuc.SuitLive(suit)) if (!VanSuc.AddEle(atk, def, f)) AddAffix(c, a, p, f);
        }
    }
}
