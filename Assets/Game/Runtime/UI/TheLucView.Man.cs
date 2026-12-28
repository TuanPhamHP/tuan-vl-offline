using LacKiem.Sim;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tầng 3 của Tiểu Thế Giới bản 2, màn tính năng (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 8). TheLucView.cs mở màn bằng
    /// OpenMan(khu, thẻ), về màn khu bằng ManBack(); tệp này dựng nội dung trong manHost qua ba hàm:
    /// - ManOpen(g): gọi một lần khi màn mở, lúc manKhu, manThe đã đặt, manHost rỗng và đang hiện;
    /// - ManFrame(g, dt): gọi mỗi khung khi màn đang mở (tự dựng lại khi g.TlRev đổi);
    /// - ManClose(): gọi trước khi TheLucView xóa manHost (rời màn, đổi sang màn khác, rời Tiểu Thế Giới).
    /// Bản tạm của agent A: gọi bảng cũ (TheLucView.Panels.cs, Rooms.cs) dựng vào picHost, panelHost nằm trên manHost. Agent B thay
    /// bằng khuôn mới và sở hữu tệp này từ đây.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Bảng cũ ứng với khu (bản tạm)</summary>
        static string OldRoom(string khu, string the) => khu switch
        {
            "loi" => "dien", "dan" => "dan", "kho" => "kho", "to" => "detu", "khi" => "khi", "ruong" => "plot", "suc" => "pen", "mo" => "mine",
            "ben" => the == "khach" ? "merchant" : "board", _ => null,
        };

        void ManOpen(Game g)
        {
            var r = OldRoom(manKhu, manThe); if (r == null) { ManBack(); return; }
            Open(r); if (manThe != null && manThe != "khach") tab = manThe;
        }

        void ManFrame(Game g, float dt)
        {
            // Bảng cũ có nút Đóng riêng: đóng rồi thì về màn khu
            if (room == null) { ManBack(); return; }
            if (g.TlRev != shownRev || room != shownRoom) BuildPanel(g);
        }

        void ManClose() => Close();

        /// <summary>Mở sẵn một thẻ của màn đang mở (công cụ chụp DevShot): than, luyen, tiem, sinh, the, ngo, ds, hat</summary>
        public void SetTab(string t) { tab = t; shownRev = -1; }

        /// <summary>Chọn sẵn một ô ruộng, linh thú, con nuôi, món trong kho hay một khu (công cụ chụp DevShot)</summary>
        public void Select(double plot = -1, double disc = -1, string key = null, double beast = -1, string zone = null)
        {
            selPlot = plot; selDisc = disc; selKey = key; selBeast = beast; confirm = null;
            if (plot >= 0) OpenRoom("plot"); else if (beast >= 0) OpenRoom("pen"); else if (zone != null) OpenRoom(zone); else if (disc >= 0 && manKhu != "to") OpenRoom("detu");
            shownRev = -1;
        }
    }
}
