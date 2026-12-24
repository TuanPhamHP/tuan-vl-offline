using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Phúc Lợi, tab Năng động (docs/thiet-ke/phuc-loi.md mục 4; dữ liệu Data/NangDong.cs, lõi Sim/Game.NangDong.cs): hai tab con Ngày,
    /// Tuần. Mỗi tab con có hàng mốc (điểm cần, thưởng, nút nhận) và tab Ngày thêm danh sách 15 việc với tiến độ. Bố cục chức năng theo
    /// khung Phúc Lợi đang có; khung, tranh mốc cho đẹp để agent thiết kế làm sau. Số tiến độ (quái, giờ online) đổi không tăng Rev nên
    /// NdFrame tự cập nhật nhãn bốn lần mỗi giây.
    /// </summary>
    public sealed partial class WelfarePanel
    {
        /// <summary>Đang xem tab con Tuần (giữ qua các lần mở bảng)</summary>
        public static bool NdWeek;

        sealed class NdCard { public Button Btn; public Label BtnText; public VisualElement Box; public int State = -1; }
        sealed class NdRow { public NdTask T; public Label Prog; public VisualElement Box; public double Shown = -1; public bool Done; }
        NdCard[] ndCards; NdRow[] ndRows; Label ndPts; double ndPtsShown = -1; float ndNext;

        const float ND_CARD_MIN = 92;

        VisualElement NdView(Game g, bool tall)
        {
            var main = GearUi.El(); main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.flexBasis = 0; main.style.minWidth = 0; main.style.minHeight = 0;

            // Tab con Ngày, Tuần và dòng điểm
            var head = Row(); head.style.flexShrink = 0; head.style.alignItems = Align.Center; head.style.marginBottom = U(6);
            foreach (var wk in new[] { false, true })
            {
                bool on = wk == NdWeek; bool w = wk;
                var b = new Button(() => { if (NdWeek == w) return; NdWeek = w; Host.Refresh(); }) { text = wk ? "Tuần" : "Ngày" };
                b.style.height = U(26); b.style.minWidth = U(64); b.style.fontSize = F(14); b.style.marginLeft = 0; b.style.marginRight = U(6); b.style.marginTop = b.style.marginBottom = 0;
                b.style.backgroundColor = Theme.Col(on ? GOLD : "#0d191d", on ? 0.22f : 1); b.style.color = Theme.Col(on ? "#fff6d8" : Theme.TX2);
                GearUi.Bd(b, Theme.Col(on ? GOLD2 : "#2c4048")); Radius(b, U(2));
                head.Add(b);
            }
            ndPts = Lbl("", F(14), "#ffffff", true); ndPts.style.marginLeft = U(6); ndPts.style.whiteSpace = WhiteSpace.NoWrap; head.Add(ndPts);
            var hint = Lbl(NdWeek ? "Điểm tuần cộng dồn điểm mỗi ngày, làm mới 00:00 thứ Hai." : "Làm việc để lấy điểm, qua 0 giờ tính lại từ đầu.", F(12), Theme.TX4);
            hint.style.flexGrow = 1; hint.style.flexShrink = 1; hint.style.flexBasis = 0; hint.style.unityTextAlign = TextAnchor.MiddleRight; hint.style.marginLeft = U(8);
            hint.style.whiteSpace = WhiteSpace.NoWrap; hint.style.overflow = Overflow.Hidden; head.Add(hint);
            main.Add(head);

            var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.style.flexGrow = 1; scroll.style.flexShrink = 1; scroll.style.minHeight = 0;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            main.Add(scroll);

            // Hàng mốc: mỗi mốc một thẻ (điểm cần, thưởng, nút nhận); màn dọc thì xuống dòng
            var gifts = NdWeek ? NangDong.WEEK : NangDong.DAY;
            ndCards = new NdCard[gifts.Length];
            var row = Row(); row.style.flexWrap = Wrap.Wrap; row.style.alignItems = Align.Stretch;
            for (int i = 0; i < gifts.Length; i++) { ndCards[i] = new NdCard(); row.Add(NdCardEl(g, gifts[i], i, ndCards[i])); }
            scroll.Add(row);

            // Danh sách việc (chỉ tab Ngày): hai cột, màn dọc một cột
            ndRows = null;
            if (!NdWeek)
            {
                var cap = Lbl("Việc hôm nay", F(14), Theme.TX2, true); cap.style.marginTop = U(8); cap.style.marginBottom = U(2); scroll.Add(cap);
                var grid = Row(); grid.style.flexWrap = Wrap.Wrap;
                ndRows = new NdRow[NangDong.TASKS.Length];
                for (int i = 0; i < NangDong.TASKS.Length; i++)
                {
                    var t = NangDong.TASKS[i]; var r = ndRows[i] = new NdRow { T = t };
                    var b = Row(); b.style.alignItems = Align.Center; b.style.height = U(24); b.style.paddingLeft = b.style.paddingRight = U(6);
                    b.style.width = tall ? Length.Percent(100) : Length.Percent(50); b.style.borderBottomWidth = 1; b.style.borderBottomColor = Theme.Col(Theme.LINE);
                    bool can = g.NdCan(t);
                    var name = Lbl(t.Name + (can ? "" : t.NeedSect ? " (cần vào phái)" : ""), F(13), can ? "#efe6d4" : Theme.TX4);
                    name.style.flexGrow = 1; name.style.flexShrink = 1; name.style.whiteSpace = WhiteSpace.NoWrap; name.style.overflow = Overflow.Hidden; b.Add(name);
                    r.Prog = Lbl("", F(13), Theme.TX2, true); r.Prog.style.marginLeft = U(6); r.Prog.style.whiteSpace = WhiteSpace.NoWrap; b.Add(r.Prog);
                    var pts = Lbl("+" + Fmt.Num(t.Pts), F(13), GOLD, true); pts.style.marginLeft = U(8); pts.style.width = U(28); pts.style.unityTextAlign = TextAnchor.MiddleRight; b.Add(pts);
                    r.Box = b; grid.Add(b);
                }
                scroll.Add(grid);
            }
            ndPtsShown = -1; ndNext = 0;
            return main;
        }

        /// <summary>Thẻ một mốc: số điểm, các dòng thưởng (kinh nghiệm tính theo cấp hiện tại), nút nhận</summary>
        VisualElement NdCardEl(Game g, NdGift gift, int i, NdCard cd)
        {
            var box = GearUi.El(); box.style.flexGrow = 1; box.style.flexBasis = 0; box.style.minWidth = U(ND_CARD_MIN); box.style.marginRight = U(4); box.style.marginBottom = U(4);
            box.style.paddingLeft = box.style.paddingRight = U(6); box.style.paddingTop = U(4); box.style.paddingBottom = U(6);
            GearUi.Bg(box, "#0d171b"); GearUi.Bd(box, Theme.Col("#24363c")); Radius(box, U(3)); cd.Box = box;
            var at = Lbl(Fmt.Num(gift.At) + " điểm", F(16), "#fff3c9", true); at.style.unityTextAlign = TextAnchor.MiddleCenter; at.style.marginBottom = U(2); box.Add(at);
            void line(string text, string col) { var l = Lbl(text, F(12), col); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; box.Add(l); }
            double xp = g.NdXp(gift);
            if (xp > 0) line(Fmt.Num(xp) + " kinh nghiệm", "#9ff0b8");
            if (gift.LsK > 0) line(Fmt.Num(gift.LsK) + " LT khóa", "#a9d3f0");
            if (gift.LsT > 0) line(Fmt.Num(gift.LsT) + " linh thạch", "#ff9c86");
            if (gift.Nk > 0) line(Fmt.Num(gift.Nk) + " nguyên khí" + (g.TL == null ? " (chưa mở)" : ""), g.TL == null ? Theme.TX4 : "#c9f0e0");
            if (gift.Fame > 0) line(Fmt.Num(gift.Fame) + " danh vọng", "#efe6d4");
            if (gift.Sumon > 0) line(Fmt.Num(gift.Sumon) + " điểm sư môn", "#efe6d4");
            if (gift.TuVi > 0) line(Fmt.Num(gift.TuVi) + " điểm luyện", "#e6c8ff");
            if (gift.RuongTg > 0) line(Fmt.Num(gift.RuongTg) + " " + ItemLooks.Goods(NangDong.RUONG_TG).Name, GOLD);
            if (gift.RuongNc > 0) line(Fmt.Num(gift.RuongNc) + " " + ItemLooks.Goods(NangDong.RUONG_NC).Name, GOLD);
            var sp = GearUi.El(); sp.style.flexGrow = 1; box.Add(sp);
            bool week = NdWeek; int idx = i;
            cd.Btn = new Button(() => { if (g.NdClaim(week, idx)) Host.Refresh(); }) { text = "" };
            cd.Btn.style.height = U(26); cd.Btn.style.marginTop = U(4); cd.Btn.style.marginLeft = cd.Btn.style.marginRight = cd.Btn.style.marginBottom = 0; Radius(cd.Btn, U(3));
            cd.BtnText = Lbl("", F(13), "#ffffff", true); cd.BtnText.style.unityTextAlign = TextAnchor.MiddleCenter; cd.BtnText.style.flexGrow = 1; cd.Btn.Add(cd.BtnText);
            box.Add(cd.Btn);
            return box;
        }

        /// <summary>Mỗi khung khi đang ở tab Năng động: điểm, nút nhận của từng mốc, tiến độ từng việc (bốn lần mỗi giây)</summary>
        void NdFrame(Game g)
        {
            if (ndCards == null) return;
            float now = Time.unscaledTime; if (now < ndNext) return; ndNext = now + 0.25f;
            if (g.C.Sect != sect) { Host.Refresh(); return; }
            if (tabDot != null) { bool on = g.WelfareReady() > 0; if ((tabDot.style.display == DisplayStyle.Flex) != on) tabDot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; }
            if (ndTabDot != null) { bool on = g.NdReady() > 0; if ((ndTabDot.style.display == DisplayStyle.Flex) != on) ndTabDot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; }
            double pts = NdWeek ? g.NdWeekPoints() : g.NdPoints();
            if (pts != ndPtsShown) { ndPtsShown = pts; ndPts.text = (NdWeek ? "Tuần này: " : "Hôm nay: ") + Fmt.Num(pts) + " điểm"; }
            var gifts = NdWeek ? NangDong.WEEK : NangDong.DAY;
            for (int i = 0; i < ndCards.Length; i++)
            {
                var cd = ndCards[i]; int st = g.NdState(NdWeek, i);
                if (st == cd.State && st != NangDong.LOCKED) continue;
                cd.State = st; bool can = st == NangDong.READY;
                cd.Btn.SetEnabled(can);
                cd.Btn.style.backgroundColor = Theme.Col(can ? "#e8b54a" : st == NangDong.CLAIMED ? "#1d3a2a" : "#1a2327");
                cd.BtnText.style.color = Theme.Col(can ? "#3a2306" : st == NangDong.CLAIMED ? "#9ff0b8" : Theme.TX2);
                cd.BtnText.text = can ? "Nhận thưởng" : st == NangDong.CLAIMED ? "Đã nhận" : "Còn " + Fmt.Num(System.Math.Max(0, gifts[i].At - pts)) + " điểm";
                GearUi.Bd(cd.Box, Theme.Col(can ? GOLD2 : "#24363c"));
            }
            if (ndRows == null) return;
            foreach (var r in ndRows)
            {
                double v = g.NdProgress(r.T.Id); if (v == r.Shown) continue;
                r.Shown = v; bool done = v >= r.T.Need;
                r.Prog.text = done ? "Xong" : Fmt.Num(v) + "/" + Fmt.Num(r.T.Need);
                r.Prog.style.color = Theme.Col(done ? "#9ff0b8" : Theme.TX2);
                if (done != r.Done) { r.Done = done; r.Box.style.backgroundColor = done ? Theme.Col("#1d3a2a", 0.45f) : new StyleColor(Color.clear); }
            }
        }
    }
}
