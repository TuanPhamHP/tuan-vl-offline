using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Khối "Chân Võ" ở tab Mật tịch (Data/ChanVo.cs): cuốn đang mang đã thăng hoa thì hiện gọn tám tầng (cấp, tác dụng theo bậc màu), lịch
    /// luyện và nút mở bảng Chân Võ Mật Tịch để tu luyện; cuốn Chân Quyển cấp 99 chưa thăng hoa thì một dòng nhắc dùng Quán Thông Quyển.
    /// Tệp riêng để khỏi đụng phần còn lại của tab (vòng M5)
    /// </summary>
    public sealed partial class SkillsPanel
    {
        void ChanVoBlock(Game g, Book b, VisualElement parent)
        {
            var d = b == null ? null : Jx2Books.Book(b.N); if (d == null) return;
            var cv = b.Cv;
            if (cv == null)
            {
                if (!ChanVoData.Ascendable(d) || b.Lvl < Jx2Books.MAX_LV) return;
                var tip = UiB.Card(); parent.Add(tip);
                tip.Add(Lbl("Chân Võ", 15, "#e8c46a", true));
                tip.Add(UiB.Note("Chân Quyển đã đầy cấp 99: dùng Quán Thông Quyển để thăng hoa thành Chân Võ Mật Tịch (Trác Thiên Hành, Tương Dương).", 12));
                var open = Btn("Chân Võ Mật Tịch", () => Host.Open(ChanVoData.ROLE), "#5a3a18", 13); open.style.marginTop = 6; open.style.alignSelf = Align.FlexStart; tip.Add(open);
                return;
            }
            var a = ChanVoData.App((int)cv.App); if (a == null) return;
            var box = UiB.Card(); parent.Add(box);
            var head = Row(); head.style.justifyContent = Justify.SpaceBetween; box.Add(head);
            head.Add(Lbl("Chân Võ Bảo Điển", 15, "#e8c46a", true));
            head.Add(Lbl(a.Name, 12, UiB.Dim));
            bool fit = g.CvFits;
            if (!fit) box.Add(UiB.Note("Không phù hợp với lưu phái hiện tại: tám tầng không có tác dụng.", 12, UiB.Bad));
            for (int i = 0; i < ChanVoData.LAYERS; i++)
            {
                var ly = a.L[i]; double lv = cv.L[i]; int grade = lv > 0 ? ChanVoData.Grade(ly.Lo, ly.Hi, lv) : 0;
                var r = Row(); r.style.marginTop = 2; box.Add(r);
                var t = Lbl("Tầng " + (i + 1), 12, ChanVoPanel.GradeColor(grade), true); t.style.width = 54; t.style.flexShrink = 0; r.Add(t);
                string txt = lv > 0 ? ChanVoData.Text(ly, lv) + $" (cấp {Fmt.Num(lv)}/{ly.Hi})" : "Chưa luyện";
                if (lv > 0 && !ChanVoData.Live(ly)) txt += ", chưa có tác dụng";
                var l = Lbl(txt, 12, lv > 0 && fit ? "#f6ead0" : UiB.Dim); l.style.whiteSpace = WhiteSpace.Normal; l.style.flexShrink = 1; r.Add(l);
            }
            box.Add(UiB.Note($"Lịch luyện {Fmt.Num(g.C.LichLuyen)} / {Fmt.Num(ChanVoData.LL_MAX)}" + (g.CvTraining > 0 ? $", đang tu luyện tầng {g.CvTraining}." : "."), 12, g.CvTraining > 0 ? UiB.Good : UiB.Dim));
            var go = Btn("Tu luyện Chân Võ", () => Host.Open(ChanVoData.ROLE), "#5a3a18", 13); go.style.marginTop = 6; go.style.alignSelf = Align.FlexStart; box.Add(go);
        }
    }
}
