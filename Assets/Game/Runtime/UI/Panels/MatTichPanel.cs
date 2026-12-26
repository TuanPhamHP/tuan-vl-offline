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
    /// Đổi mật tịch (vòng M3, Data/MatTichNguon.cs, Sim/Game.MatTichNguon.cs): các đường đổi của Nhà Sưu Tầm Mật Tịch ở Phụng Tường phủ, hoặc
    /// đường nâng Chân Quyển của một tiệm danh vọng (Scope). Vòng M5 làm theo kiểu bảng NPC theo token (như Ngự Các): lời NPC, ví tiền, mỗi
    /// đường đổi một thẻ có tranh cuốn nhận và nhãn bậc, nguyên liệu dạng ô có tranh và số đang có (đủ xanh, thiếu đỏ), danh sách cuốn nộp
    /// được để chạm chọn (mặc định Game.MtPick: cấp thấp nhất, chưa khảm yếu quyết), nút Đổi và lý do không đổi được
    /// </summary>
    public sealed class MatTichPanel : GamePanel
    {
        public override string Id => MatTichNguon.ROLE;
        public override string Title => Scope == MatTichNguon.S_NST ? MatTichNguon.NPC_NAME : "Nâng cấp mật tịch";
        public override bool InMenu => false;
        public override float Width => 760;

        /// <summary>Phạm vi đang mở: MatTichNguon.S_NST hay ScopeDv(f); Hud đặt trước khi mở bảng</summary>
        public static string Scope = MatTichNguon.S_NST;
        /// <summary>Cuốn vừa nhận (hiện ở cuối bảng)</summary>
        static readonly List<double> lastGot = new List<double>();
        /// <summary>Cuốn người chơi đã chọn để nộp theo từng đường đổi (id cuốn); chưa có thì dùng Game.MtPick</summary>
        static readonly Dictionary<string, List<double>> picks = new Dictionary<string, List<double>>();

        public override void OnOpen(Game g) { lastGot.Clear(); picks.Clear(); }
        /// <summary>Công cụ chụp (DevShot "nhasuutam+"): bảng mở ra thì cuộn tới thẻ của đường đổi này</summary>
        public static string DevScroll;

        static VisualElement Icon(Texture2D t, float size)
        {
            var e = GearUi.El(); e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
            if (t != null) { e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            return e;
        }

        /// <summary>Chữ thứ nhận của đường đổi: cuốn đúng hệ phái, hay "1 cuốn [nhóm] hệ phái ngẫu nhiên", hay món hàng</summary>
        static string OutText(Game g, MtTrade t)
        {
            if (t.OutGoods != null) return $"{Fmt.Num(t.OutN)} {ItemLooks.Goods(t.OutGoods)?.Name}";
            if (t.Own) { var d = g.MtOwnOut(t); return d != null ? d.Name : $"1 cuốn {Jx2Books.GrpName(t.OutGrp)} đúng hệ phái"; }
            return $"1 cuốn {Jx2Books.GrpName(t.OutGrp)} hệ phái ngẫu nhiên";
        }

        /// <summary>Cuốn sẽ nộp cho đường đổi t: cuốn đã chọn còn nộp được (bỏ cuốn đã mất, đã mang), chưa chọn thì theo MtPick</summary>
        static List<Book> Chosen(Game g, MtTrade t, List<Book> cand)
        {
            if (!picks.TryGetValue(t.Id, out var ids)) return g.MtPick(t.Id);
            var r = new List<Book>(); foreach (var id in ids) { var b = cand.Find(x => x.Id == id); if (b != null && !r.Contains(b)) r.Add(b); }
            return r;
        }
        /// <summary>Chạm một cuốn: đang chọn thì bỏ, chưa thì thêm; đã đủ số thì thay cuốn chọn sớm nhất</summary>
        void Toggle(Game g, MtTrade t, List<Book> cand, Book b)
        {
            var cur = Chosen(g, t, cand); var ids = new List<double>(); foreach (var x in cur) ids.Add(x.Id);
            if (ids.Contains(b.Id)) ids.Remove(b.Id);
            else { if (ids.Count >= t.InN) ids.RemoveAt(0); ids.Add(b.Id); }
            picks[t.Id] = ids; Host.Refresh();
        }

        public override void Render(Game g)
        {
            var trades = MatTichNguon.TradesOf(Scope);
            if (Scope == MatTichNguon.S_NST) { var say = GearUi.Say(MatTichNguon.SAY); say.style.color = Theme.Col(Theme.LORE); say.style.whiteSpace = WhiteSpace.Normal; Body.Add(say); }
            else
            {
                int f = Scope.Length > 2 && int.TryParse(Scope.Substring(2), out var k) ? k : 0; var fa = DanhVong.FACTIONS[Math.Max(0, Math.Min(DanhVong.FACTIONS.Length - 1, f))];
                var l = Lbl($"Tiệm Danh Vọng {fa.Name}: danh vọng hiện có {Fmt.Num(g.DvPoints(f))} ({DanhVong.TierName(g.DvPoints(f))}).", 13, Theme.LORE);
                l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 6; Body.Add(l);
            }
            Body.Add(GearUi.Wallet(g));
            var scroll = Scroll(); scroll.style.maxHeight = Tall ? 560 : 470; scroll.style.marginTop = 4; scroll.style.flexShrink = 1; Body.Add(scroll);

            // Đường đổi ra mật tịch trước, đường mua mảnh sau
            bool books = false, goods = false;
            foreach (var t in trades)
            {
                bool isGoods = t.OutGoods != null;
                if (!isGoods && !books) { books = true; scroll.Add(GearUi.SecHead(Scope == MatTichNguon.S_NST ? "Đổi mật tịch" : "Nâng cấp mật tịch")); }
                if (isGoods && !goods) { goods = true; scroll.Add(GearUi.SecHead("Mảnh mật tịch")); }
                var card = Card(g, t); scroll.Add(card);
                if (DevScroll == t.Id) scroll.schedule.Execute(() => scroll.ScrollTo(card)).StartingIn(100);
            }

            if (lastGot.Count > 0)
            {
                scroll.Add(GearUi.SecHead("Vừa nhận"));
                foreach (var n in lastGot)
                {
                    var d = Jx2Books.Book(n); if (d == null) continue;
                    var line = Row(); line.style.alignItems = Align.Center; line.style.marginTop = 4;
                    line.Add(Icon(ItemArt.BookIcon(d), 32));
                    var nm = Lbl(d.Name, 13, Theme.TX1, true); nm.style.marginLeft = 6; nm.style.marginRight = 6; line.Add(nm);
                    line.Add(SkillsPanel.TierTag(d.Grp));
                    scroll.Add(line);
                }
            }
            var foot = Lbl("Mật tịch đổi được là cuốn mới ở cấp 1. Cuốn đang mang không bị nộp; cuốn đã khảm yếu quyết chỉ nộp khi chọn tay, yếu quyết đi theo cuốn.", 11, Theme.TX4);
            foot.style.whiteSpace = WhiteSpace.Normal; foot.style.marginTop = 8; scroll.Add(foot);
        }

        /// <summary>Thẻ một đường đổi</summary>
        VisualElement Card(Game g, MtTrade t)
        {
            var c = g.C; var card = GearUi.El(); card.style.marginBottom = 8;
            card.style.paddingLeft = card.style.paddingRight = 10; card.style.paddingTop = card.style.paddingBottom = 8;
            GearUi.Bg(card, Theme.BG2, 0.92f); GearUi.Bd(card, Theme.Col(Theme.LINE)); Radius(card, 4);
            string tc = t.OutGoods != null ? Theme.Q[4] : SkillsPanel.TierColor(t.OutGrp);
            card.style.borderLeftWidth = 3; card.style.borderLeftColor = Theme.Col(tc, 0.85f);

            // Đầu thẻ: tranh thứ nhận, tên đường đổi, nhãn bậc và chữ thứ nhận
            var head = Row(); head.style.alignItems = Align.Center;
            var od = t.OutGoods == null && t.Own ? g.MtOwnOut(t) : null;
            var art = GearUi.El(); art.style.width = 48; art.style.height = 48; art.style.flexShrink = 0; art.style.marginRight = 10;
            GearUi.Bg(art, Theme.BG1, 0.9f); GearUi.Bd(art, Theme.Col(tc, 0.6f)); Radius(art, 3);
            var tex = t.OutGoods != null ? ItemArt.Goods(t.OutGoods, true) : od != null ? ItemArt.BookIcon(od) : null;
            if (tex == null && t.OutGrp != null) { var pool = MatTichNguon.Pool(t.OutGrp); if (pool.Count > 0) tex = ItemArt.BookIcon(pool[0]); }
            var im = Icon(tex, 44); im.style.position = Position.Absolute; im.style.left = 1; im.style.top = 1; art.Add(im); head.Add(art);
            var hc = GearUi.El(); hc.style.flexGrow = 1; hc.style.flexShrink = 1; hc.style.minWidth = 0; head.Add(hc);
            var nm = Lbl(t.Name, 14, Theme.TX1, true); nm.style.whiteSpace = WhiteSpace.Normal; hc.Add(nm);
            var sub = Row(true); sub.style.alignItems = Align.Center; sub.style.marginTop = 2; hc.Add(sub);
            if (t.OutGrp != null) { var tag = SkillsPanel.TierTag(t.OutGrp); tag.style.marginRight = 6; sub.Add(tag); }
            var ot = Lbl("Nhận " + OutText(g, t) + (t.OutGoods == null ? ", cấp 1" : ""), 12, Theme.TX2); ot.style.whiteSpace = WhiteSpace.Normal; ot.style.flexShrink = 1; sub.Add(ot);
            card.Add(head);

            // Nguyên liệu: mỗi món một ô có tranh, số đang có trên số cần (đủ xanh, thiếu đỏ)
            var need = Row(true); need.style.marginTop = 6; card.Add(need);
            void Chip(VisualElement pic, string name, string val, bool ok)
            {
                var e = Row(); e.style.alignItems = Align.Center; e.style.marginRight = 6; e.style.marginBottom = 4;
                e.style.paddingLeft = 4; e.style.paddingRight = 8; e.style.paddingTop = e.style.paddingBottom = 2;
                GearUi.Bg(e, Theme.BG1, 0.9f); GearUi.Bd(e, Theme.Col(ok ? Theme.LINE : Theme.NG, ok ? 1 : 0.45f)); Radius(e, 3);
                if (pic != null) { var box = GearUi.El(); box.style.width = 22; box.style.height = 22; box.style.marginRight = 4; box.style.flexShrink = 0; box.Add(pic); e.Add(box); }
                var nl = Lbl(name, 12, Theme.TX2); nl.style.marginRight = 5; e.Add(nl);
                e.Add(Lbl(val, 13, ok ? Theme.OK : Theme.NG, true));
                need.Add(e);
            }
            foreach (var (id, n) in t.Mats) { double h = g.MtGoods(id); Chip(GearUi.GoodsArt(id, true, 0), ItemLooks.Goods(id)?.Name ?? id, $"{Fmt.Num(h)}/{Fmt.Num(n)}", h >= n); }
            if (t.Vang > 0) { double m = TrangBiBo.Money(t.Vang); Chip(null, "Tiền", Fmt.Money(m), c.Money >= m); }
            if (t.Faction >= 0) Chip(null, "Danh vọng " + DanhVong.FACTIONS[t.Faction].Name, $"{DanhVong.TierName(t.PopMin)} ({Fmt.Num(t.PopMin)})", g.DvPoints(t.Faction) >= t.PopMin);

            // Cuốn nộp: chạm để chọn trong các cuốn nộp được
            List<double> pick = null;
            if (t.InGrp != null)
            {
                var cand = g.MtCandidates(t.Id); var sel = Chosen(g, t, cand);
                if (picks.ContainsKey(t.Id)) { pick = new List<double>(); foreach (var b in sel) pick.Add(b.Id); }
                string what = t.InGrp == "so" ? "sư môn sơ cấp (cấp 45) bất kỳ" : Jx2Books.GrpName(t.InGrp) + " cùng hệ phái";
                var ph = Row(true); ph.style.alignItems = Align.Center; ph.style.marginTop = 4;
                ph.Add(Lbl($"Nộp {Fmt.Num(t.InN)} cuốn {what}, chạm để chọn", 12, Theme.TX3));
                var cnt = Lbl($"đã chọn {sel.Count}/{t.InN}", 12, sel.Count >= t.InN ? Theme.OK : Theme.NG, true); cnt.style.marginLeft = 6; ph.Add(cnt);
                card.Add(ph);
                if (cand.Count == 0) { var no = Lbl("Chưa có cuốn nào nộp được trong hành trang.", 12, Theme.TX4); no.style.marginTop = 2; card.Add(no); }
                var grid = Row(true); grid.style.marginTop = 4; card.Add(grid);
                foreach (var b in cand)
                {
                    var d = Jx2Books.Book(b.N); bool on = sel.Contains(b); var bb = b; int jue = b.Jue?.Count ?? 0;
                    var cell = new Button(() => Toggle(g, t, cand, bb)) { text = "" }; UseDisp(cell);
                    cell.style.flexDirection = FlexDirection.Row; cell.style.alignItems = Align.Center;
                    cell.style.width = Tall ? Length.Percent(100) : Length.Percent(49); cell.style.marginLeft = 0; cell.style.marginRight = Tall ? 0 : 4; cell.style.marginTop = 0; cell.style.marginBottom = 4;
                    cell.style.paddingLeft = cell.style.paddingRight = 6; cell.style.paddingTop = cell.style.paddingBottom = 4;
                    cell.style.backgroundColor = on ? Theme.Col(Theme.Cur.Ac, 0.14f) : Theme.Col(Theme.BG1, 0.9f);
                    GearUi.Bd(cell, Theme.Col(on ? Theme.Cur.Ac : Theme.LINE, on ? 0.9f : 1), on ? 2 : 1); Radius(cell, 3);
                    cell.Add(Icon(ItemArt.BookIcon(d), 32));
                    var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; col.style.marginLeft = 6; cell.Add(col);
                    var bn = Lbl(d?.Name ?? "Mật tịch", 12, on ? Theme.TX1 : Theme.TX2, true); bn.style.whiteSpace = WhiteSpace.Normal; col.Add(bn);
                    col.Add(Lbl($"Cấp {Fmt.Num(b.Lvl)}, {Fmt.Num(b.Thanh)} thành" + (jue > 0 ? $", {jue} yếu quyết" : ""), 11, jue > 0 ? Theme.BON : Theme.TX3));
                    var mk = Lbl(on ? "Nộp" : "", 11, Theme.Cur.Ac, true); mk.style.flexShrink = 0; mk.style.marginLeft = 4; cell.Add(mk);
                    grid.Add(cell);
                }
            }

            // Nút Đổi và lý do
            string why = g.MtTradeWhy(t.Id, pick); string tid = t.Id; var pk = pick;
            var act = Row(); act.style.alignItems = Align.Center; act.style.marginTop = 6; card.Add(act);
            Action go = () =>
            {
                var w = g.MtTradeWhy(tid, pk); if (w != null) { App.Hud.Toast(w); Host.Refresh(); return; }
                var got = g.MtTrade(tid, pk); if (got != null) lastGot.Add(got.N); picks.Remove(tid); Host.Refresh();
            };
            var btn = why == null ? GearUi.BtnMain("Đổi", go) : GearUi.BtnSub("Đổi", go);
            btn.SetEnabled(why == null); btn.style.opacity = why == null ? 1f : 0.5f; btn.style.flexShrink = 0; act.Add(btn);
            if (why != null) { var wl = Lbl(why, 12, Theme.NG); wl.style.whiteSpace = WhiteSpace.Normal; wl.style.flexShrink = 1; wl.style.marginLeft = 6; act.Add(wl); }
            var src = Lbl("Nguồn: " + t.Src, 10, Theme.TX4); src.style.marginTop = 4; card.Add(src);
            return card;
        }
    }
}
