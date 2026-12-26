using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Chân Võ Mật Tịch (Data/ChanVo.cs, Sim/Game.ChanVo.cs): bảng NPC Trác Thiên Hành ở Tương Dương, cũng mở từ khối Chân Võ ở tab Mật tịch.
    /// Theo kiểu bảng NPC theo token như bảng đổi mật tịch (MatTichPanel): lời NPC, cuốn đang mang và nút Thăng hoa, lịch luyện và nút đổi
    /// tu vi, tám tầng (cấp, bậc màu, tác dụng, nút Tu luyện), Chân Võ Thủ Ký và Kỷ Yếu, tách Chân Quyển ra Tinh Hoa, Cửa Hàng Chân Võ Tinh
    /// Hoa. Lịch luyện và điểm
    /// nạp của tầng đang luyện cập nhật mỗi khung (Frame), không dựng lại cả bảng
    /// </summary>
    public sealed class ChanVoPanel : GamePanel
    {
        public override string Id => ChanVoData.ROLE;
        public override string Title => "Chân Võ Mật Tịch";
        public override bool InMenu => false;
        public override float Width => 760;

        Label llLbl, tvLbl, ptsLbl;
        /// <summary>Cuốn đang chờ bấm lần hai để tách (hỏi lại một lần như server xác nhận hai lần)</summary>
        static double armed;

        public override void OnOpen(Game g) { armed = 0; }

        static VisualElement Icon(Texture2D t, float size)
        {
            var e = GearUi.El(); e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
            if (t != null) { e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            return e;
        }
        static VisualElement Card(string edge)
        {
            var card = GearUi.El(); card.style.marginBottom = 8;
            card.style.paddingLeft = card.style.paddingRight = 10; card.style.paddingTop = card.style.paddingBottom = 8;
            GearUi.Bg(card, Theme.BG2, 0.92f); GearUi.Bd(card, Theme.Col(Theme.LINE)); Radius(card, 4);
            card.style.borderLeftWidth = 3; card.style.borderLeftColor = Theme.Col(edge, 0.85f);
            return card;
        }
        static Label Wrap(Label l) { l.style.whiteSpace = WhiteSpace.Normal; return l; }
        /// <summary>Nút chính khi được, nút phụ mờ khi không; lý do không được hiện cạnh nút</summary>
        VisualElement Act(string text, string why, Action go)
        {
            var act = Row(); act.style.alignItems = Align.Center; act.style.marginTop = 4;
            Action run = () => { if (why != null) { App.Hud.Toast(why); Host.Refresh(); return; } go(); Host.Refresh(); };
            var btn = why == null ? GearUi.BtnMain(text, run) : GearUi.BtnSub(text, run);
            btn.style.opacity = why == null ? 1f : 0.5f; btn.style.flexShrink = 0; act.Add(btn);
            if (why != null) { var wl = Wrap(Lbl(why, 12, Theme.NG)); wl.style.flexShrink = 1; wl.style.marginLeft = 6; act.Add(wl); }
            return act;
        }
        /// <summary>Màu chữ theo bậc màu của tầng (Hoa Văn Linh Long): đá xám, đồng, bạc, vàng, dung nham</summary>
        internal static string GradeColor(int grade) => grade switch { 1 => "#d9a066", 2 => "#d8e2ea", 3 => "#ffd75a", 4 => "#ff7a4a", _ => Theme.TX4 };

        public override void Render(Game g)
        {
            var c = g.C; llLbl = tvLbl = ptsLbl = null;
            var say = GearUi.Say(ChanVoData.SAY); say.style.color = Theme.Col(Theme.LORE); say.style.whiteSpace = WhiteSpace.Normal; Body.Add(say);
            var scroll = Scroll(); scroll.style.maxHeight = Tall ? 560 : 470; scroll.style.marginTop = 4; scroll.style.flexShrink = 1; Body.Add(scroll);

            /* ----- Cuốn đang mang, thăng hoa ----- */
            scroll.Add(GearUi.SecHead("Chân Võ Bảo Điển"));
            var b = g.BookWorn; var d = b == null ? null : Jx2Books.Book(b.N); var cv = b?.Cv; var app = g.CvAppWorn;
            var top = Card(Theme.Q[4]); scroll.Add(top);
            var head = Row(); head.style.alignItems = Align.Center; top.Add(head);
            if (d != null) { var ic = Icon(ItemArt.BookIcon(d), 40); ic.style.marginRight = 8; head.Add(ic); }
            var hc = GearUi.El(); hc.style.flexGrow = 1; hc.style.flexShrink = 1; hc.style.minWidth = 0; head.Add(hc);
            hc.Add(Wrap(Lbl(d == null ? "Ô Mật tịch đang trống" : d.Name, 14, Theme.TX1, true)));
            if (d != null) hc.Add(Lbl($"Cấp {Fmt.Num(b.Lvl)} / {Jx2Books.MAX_LV}" + (cv != null ? $", đã thăng hoa ({app?.Name})" : ""), 12, Theme.TX2));
            if (cv != null && !g.CvFits) top.Add(Wrap(Lbl("Chân Võ Bảo Điển đang trang bị không phù hợp với lưu phái của bạn! Tám tầng không có tác dụng tới khi về đúng hệ phái lúc thăng hoa.", 12, Theme.NG)));
            if (cv == null)
            {
                top.Add(Wrap(Lbl($"Dùng 1 Quán Thông Quyển (đang có {Fmt.Num(g.MtGoods(ChanVoData.QUAN_THONG))}) để thăng hoa Sư Môn Chân Quyển cấp 99 đang mang. Chân Võ Bảo Điển gắn theo hệ phái của ngươi lúc thăng hoa; bốn dòng, phụ lục, yếu quyết của cuốn giữ nguyên.", 12, Theme.TX3)));
                top.Add(Act("Thăng hoa", g.CvAscendWhy(), () => g.CvAscend()));
            }

            /* ----- Lịch luyện ----- */
            scroll.Add(GearUi.SecHead("Lịch luyện"));
            var ll = Card(Theme.Cur.Ac); scroll.Add(ll);
            llLbl = Lbl("", 14, Theme.TX1, true); ll.Add(llLbl);
            tvLbl = Lbl("", 12, Theme.TX2); ll.Add(tvLbl);
            ll.Add(Wrap(Lbl($"Tu vi chuyển hóa lịch luyện, {Fmt.Num(ChanVoData.LL_RATE)}:1. Lịch luyện giữ tối đa {Fmt.Num(ChanVoData.LL_MAX)}; Chân Võ Hồn Thạch (Ngự Các) cộng {Fmt.Num(ChanVoData.HON_LL)}.", 11, Theme.TX4)));
            var ex = Row(true); ex.style.marginTop = 4; ll.Add(ex);
            foreach (double n in new double[] { 1, 10, 100 })
            {
                double k = n; var bt = GearUi.BtnSub("Đổi " + Fmt.Num(k), () => { var w = g.CvExchangeWhy(k); if (w != null) App.Hud.Toast(w); else g.CvExchange(k); Host.Refresh(); });
                bt.style.marginRight = 4; ex.Add(bt);
            }
            double mx = g.CvExchangeMax;
            var all = GearUi.BtnMain("Đổi tối đa (" + Fmt.Num(mx) + ")", () => { var w = g.CvExchangeWhy(Math.Max(1, g.CvExchangeMax)); if (w != null) App.Hud.Toast(w); else g.CvExchange(g.CvExchangeMax); Host.Refresh(); });
            all.style.opacity = mx >= 1 ? 1f : 0.5f; ex.Add(all);
            double hon = g.MtGoods(ChanVoData.HON_THACH);
            if (hon > 0) ll.Add(Act($"Dùng Chân Võ Hồn Thạch ({Fmt.Num(hon)})", g.UseGoodsWhy(ChanVoData.HON_THACH), () => g.UseGoods(ChanVoData.HON_THACH)));

            /* ----- Tám tầng ----- */
            if (cv != null && app != null)
            {
                scroll.Add(GearUi.SecHead("Tám tầng", g.CvTraining > 0 ? "Đang tu luyện tầng " + g.CvTraining : null, Theme.OK));
                for (int i = 0; i < ChanVoData.LAYERS; i++) scroll.Add(LayerCard(g, app, cv, i + 1));
            }

            /* ----- Chân Võ Thủ Ký và Kỷ Yếu ----- */
            if (cv != null || (c.KyYeu != null && c.KyYeu.Count > 0))
            {
                scroll.Add(GearUi.SecHead("Chân Võ Thủ Ký, Kỷ Yếu"));
                var ky = Card(Theme.Q[3]); scroll.Add(ky);
                ky.Add(Wrap(Lbl($"Dùng 1 Chân Võ Thủ Ký (đang có {Fmt.Num(g.MtGoods(ChanVoData.THU_KY))}) chép toàn bộ Chân Võ của cuốn đang mang sang Kỷ Yếu lưu phái, tầng của cuốn về 0. Kỷ Yếu chép vào Chân Quyển cấp 99 đã thăng hoa cùng hệ phái, kể cả bản cao cấp, siêu cấp; Chân Võ cũ của cuốn đó bị ghi đè.", 12, Theme.TX3)));
                if (cv != null) ky.Add(Act("Chép sang Kỷ Yếu", g.CvRecordWhy(), () => g.CvRecord()));
                if (c.KyYeu != null)
                    foreach (var k in c.KyYeu)
                    {
                        double kid = k.Id; var ka = ChanVoData.App((int)k.Cv.App);
                        var row = GearUi.El(); row.style.marginTop = 6; ky.Add(row);
                        row.Add(Lbl(ChanVoData.KyName((int)k.Ky), 13, Theme.TX1, true));
                        var lv = new List<string>(); for (int i = 0; i < ChanVoData.LAYERS; i++) lv.Add(Fmt.Num(k.Cv.L[i]));
                        row.Add(Wrap(Lbl($"{ka?.Name}: cấp tám tầng {string.Join(", ", lv)}", 11, Theme.TX3)));
                        row.Add(Act("Chép vào cuốn đang mang", g.CvApplyWhy(kid), () => g.CvApply(kid)));
                    }
            }

            /* ----- Tách Chân Quyển ----- */
            scroll.Add(GearUi.SecHead("Tách chân quyển"));
            var sp = Card(Theme.Q[3]); scroll.Add(sp);
            sp.Add(Wrap(Lbl("Sư Môn Chân Quyển đã luyện tới cấp 99 tách ra Chân Quyển Tinh Hoa: thường 10, cao cấp 20, siêu cấp 30. Cuốn bị hủy cùng yếu quyết đã khảm và Chân Võ đã luyện; cuốn đang mang phải cất trước. Bấm Tách hai lần để xác nhận.", 12, Theme.TX3)));
            var list = g.CvSplitList();
            if (list.Count == 0) sp.Add(Lbl("Không có Chân Quyển nào trong hành trang.", 12, Theme.TX4));
            foreach (var x in list)
            {
                var xd = Jx2Books.Book(x.N); double uid = x.Id; string why = g.CvSplitWhy(uid);
                var row = Row(); row.style.alignItems = Align.Center; row.style.marginTop = 6; sp.Add(row);
                var ic = Icon(ItemArt.BookIcon(xd), 32); ic.style.marginRight = 6; row.Add(ic);
                var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; row.Add(col);
                col.Add(Wrap(Lbl(xd.Name, 13, Theme.TX1, true)));
                int jue = x.Jue?.Count ?? 0;
                col.Add(Wrap(Lbl($"Cấp {Fmt.Num(x.Lvl)}, ra {Fmt.Num(ChanVoData.SplitOf(xd))} Tinh Hoa" + (x.Cv != null ? ", mất Chân Võ đã luyện" : "") + (jue > 0 ? $", mất {jue} yếu quyết" : ""), 11, x.Cv != null || jue > 0 ? Theme.BON : Theme.TX3)));
                bool arm = armed == uid;
                Action go = () =>
                {
                    var w = g.CvSplitWhy(uid); if (w != null) { App.Hud.Toast(w); Host.Refresh(); return; }
                    if (armed != uid) { armed = uid; Host.Refresh(); return; }
                    armed = 0; g.CvSplit(uid); Host.Refresh();
                };
                var bt = why == null ? GearUi.BtnMain(arm ? "Chắc chắn tách" : "Tách", go) : GearUi.BtnSub("Tách", go);
                bt.style.opacity = why == null ? 1f : 0.5f; bt.style.flexShrink = 0; row.Add(bt);
                if (why != null) sp.Add(Wrap(Lbl(why, 11, Theme.NG)));
            }

            /* ----- Cửa Hàng Chân Võ Tinh Hoa (tiệm 3072) ----- */
            double th = g.MtGoods(ChanVoData.TINH_HOA);
            scroll.Add(GearUi.SecHead("Cửa Hàng Chân Võ Tinh Hoa", "Tinh Hoa đang có: " + Fmt.Num(th)));
            foreach (var (id, cost) in Game.CV_SHOP)
            {
                var gid = id; var card = Card(Theme.Q[4]); scroll.Add(card);
                var r = Row(); r.style.alignItems = Align.Center; card.Add(r);
                var art = GearUi.El(); art.style.width = 44; art.style.height = 44; art.style.marginRight = 8; art.style.flexShrink = 0; art.Add(GearUi.GoodsArt(id, false, 0)); r.Add(art);
                var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; r.Add(col);
                var look = ItemLooks.Goods(id);
                col.Add(Lbl(look?.Name ?? id, 14, Theme.TX1, true));
                col.Add(Wrap(Lbl($"Giá {Fmt.Num(cost)} Chân Quyển Tinh Hoa. Đang có {Fmt.Num(g.MtGoods(id))}. " + (Shops.UseLine(id, true) ?? ""), 11, Theme.TX3)));
                card.Add(Act("Đổi", g.CvBuyWhy(id), () => g.CvBuy(gid)));
            }
            var foot = Wrap(Lbl("Cửa hàng và bảng này cũng mở được từ khối Chân Võ ở tab Mật tịch; chỉ tách Chân Quyển mới phải tới gặp Trác Thiên Hành ở Tương Dương.", 11, Theme.TX4));
            foot.style.marginTop = 6; scroll.Add(foot);
            Frame(g);
        }

        /// <summary>Thẻ một tầng: cấp trên khoảng, bậc màu, tác dụng hiện tại và khi tối đa, điểm mỗi lần gieo, nút Tu luyện hay lý do khóa</summary>
        VisualElement LayerCard(Game g, CvApp app, ChanVo cv, int n)
        {
            var ly = app.L[n - 1]; double lv = cv.L[n - 1]; int grade = lv > 0 ? ChanVoData.Grade(ly.Lo, ly.Hi, lv) : 0;
            var card = Card(GradeColor(grade));
            var r = Row(); r.style.alignItems = Align.Center; card.Add(r);
            var nm = Lbl("Tầng " + n, 14, GradeColor(grade), true); nm.style.width = 64; nm.style.flexShrink = 0; r.Add(nm);
            var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; r.Add(col);
            bool live = ChanVoData.Live(ly);
            col.Add(Wrap(Lbl(lv > 0 ? ChanVoData.Text(ly, lv) : "Chưa luyện", 13, lv > 0 ? Theme.TX1 : Theme.TX4, true)));
            string range = n == ChanVoData.LAYERS ? $"Cấp {Fmt.Num(lv)} / {ly.Hi}: bằng số tầng đã đạt tối đa ở 7 tầng trước, tự kích hoạt." :
                $"Cấp {Fmt.Num(lv)} trong {ly.Lo}–{ly.Hi} ({ChanVoData.GradeName(grade)}). Tối đa: {ChanVoData.Text(ly, ly.Hi)}. Mỗi lần tu luyện tốn {Fmt.Num(ly.Need)} lịch luyện";
            if (n < ChanVoData.LAYERS && lv > 0 && lv < ly.Hi) range += $", trượt liền {Fmt.Num(cv.F[n - 1])}/{ChanVoData.Pity(ly.Lo, ly.Hi, lv)} lần thì chắc lên một cấp";
            col.Add(Wrap(Lbl(range + (n < ChanVoData.LAYERS ? "." : ""), 11, Theme.TX3)));
            if (!live) col.Add(Wrap(Lbl("Tầng này chưa có tác dụng trong bản này (game chưa có bảng chỉnh chiêu của engine hay chưa có chiêu).", 11, Theme.BON)));
            if (n == ChanVoData.LAYERS) return card;
            if (g.CvTraining == n)
            {
                ptsLbl = Lbl("", 12, Theme.OK); col.Add(ptsLbl);
                card.Add(Act("Thôi tu luyện", null, () => g.CvTrain(0)));
            }
            else if (lv < ly.Hi) card.Add(Act("Tu luyện", g.CvTrainWhy(n), () => g.CvTrain(n)));
            return card;
        }

        public override void Frame(Game g)
        {
            var c = g.C;
            if (llLbl != null) llLbl.text = $"Lịch luyện hiện tại {Fmt.Num(c.LichLuyen)} / {Fmt.Num(ChanVoData.LL_MAX)}";
            if (tvLbl != null) tvLbl.text = $"Tu vi {Fmt.Num(Math.Floor(c.TuVi))}, đổi được {Fmt.Num(g.CvExchangeMax)} lịch luyện";
            var cv = g.CvWorn; var a = g.CvAppWorn; int n = g.CvTraining;
            if (ptsLbl != null && cv != null && a != null && n > 0) ptsLbl.text = $"Đang tu luyện: {Fmt.Num(cv.Pts)} / {Fmt.Num(ChanVoData.Need(a, cv, n))} lịch luyện tới lần gieo tới (18 điểm mỗi giây).";
        }
    }
}
