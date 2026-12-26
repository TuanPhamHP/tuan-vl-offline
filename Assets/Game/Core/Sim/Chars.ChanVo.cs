// Chân Võ Mật Tịch vào chỉ số (Data/ChanVo.cs, docs/thiet-ke/mat-tich-day-du.md mục 11): tầng 1, 2, 3, 7, 8 của cuốn đang mang ở ô Mật tịch
// đã thăng hoa cộng như dòng đồ (GS 0xd8de40 áp dòng magic khi cuốn ở ô 11 và đúng hệ phái). Tầng 4–6 chỉnh chiêu ở Game.CvMods.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public static partial class Chars
    {
        /// <summary>Chân Võ của cuốn đang mang ở ô Mật tịch chính; null khi ô trống hay cuốn chưa thăng hoa</summary>
        public static ChanVo CvOn(Char c)
        {
            if (!(c.BookOn > 0) || c.Books == null) return null;
            foreach (var b in c.Books) if (b.Id == c.BookOn) return b.Cv;
            return null;
        }
        /// <summary>
        /// Chân Võ có tác dụng với nhân vật không: hệ phái người chơi phải trùng hệ phái lưu lúc thăng hoa (LOC_G_BOOK_APP_ROUTE_NOT_FIT "Chân Võ
        /// Bảo Điển đang trang bị không phù hợp với lưu phái của bạn!"), nên đổi phái thì hết tác dụng
        /// </summary>
        public static bool CvFits(Char c, ChanVo cv) => cv != null && cv.L != null && cv.L.Count == ChanVoData.LAYERS && ChanVoData.RouteOf(c.Branch) == (int)cv.Route && ChanVoData.App((int)cv.App) != null;

        /// <summary>Cộng tầng chỉ số của Chân Võ đang mang vào p (gọi trong CalcStats sau vòng tâm pháp); không tạo object</summary>
        static void ChanVoStats(Char c, Pct p)
        {
            var cv = CvOn(c); if (!CvFits(c, cv)) return;
            var a = ChanVoData.App((int)cv.App);
            for (int i = 0; i < ChanVoData.LAYERS; i++)
            {
                double lv = cv.L[i]; if (!(lv > 0)) continue;
                var ly = a.L[i];
                if (ChanVoData.STAT.TryGetValue(ly.Magic, out var s)) p.Add(s.K, ChanVoData.Effect(ly.Low, lv) / s.Div);
            }
        }
    }
}
