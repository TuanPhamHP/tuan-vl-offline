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
    /// đường nâng Chân Quyển của một tiệm danh vọng (Scope). Mỗi đường một dòng: nguyên liệu kèm số đang có, cuốn sẽ nộp, nút Đổi và lý do
    /// không đổi được. Giao diện tối thiểu; làm đẹp ở vòng M5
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
        const string GOLD = "#e8c46a";

        public override void OnOpen(Game g) { lastGot.Clear(); }

        static VisualElement Icon(Texture2D t, float size)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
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

        public override void Render(Game g)
        {
            var c = g.C; var trades = MatTichNguon.TradesOf(Scope);
            if (Scope == MatTichNguon.S_NST) Body.Add(UiB.Note(MatTichNguon.SAY, 13));
            else
            {
                int f = Scope.Length > 2 && int.TryParse(Scope.Substring(2), out var k) ? k : 0; var fa = DanhVong.FACTIONS[Math.Max(0, Math.Min(DanhVong.FACTIONS.Length - 1, f))];
                Body.Add(UiB.Note($"Tiệm Danh Vọng {fa.Name}: danh vọng hiện có {Fmt.Num(g.DvPoints(f))} ({DanhVong.TierName(g.DvPoints(f))}).", 13));
            }
            var st = Row(true); st.style.marginTop = 6;
            st.Add(Lbl($"Tiền: {Fmt.Money(c.Money)}", 14, "#f6ead0")); Body.Add(st);
            var scroll = Scroll(); scroll.style.maxHeight = Tall ? 520 : 460; scroll.style.marginTop = 6; Body.Add(scroll);

            foreach (var t in trades)
            {
                var card = UiB.Card(); scroll.Add(card);
                var head = Row(); head.style.alignItems = Align.Center;
                var od = t.OutGoods == null && t.Own ? g.MtOwnOut(t) : null;
                head.Add(Icon(t.OutGoods != null ? ItemArt.Goods(t.OutGoods, true) : od != null ? ItemArt.BookIcon(od) : null, 32));
                var hl = Lbl("  " + t.Name, 15, GOLD, true); head.Add(hl); card.Add(head);
                // Nguyên liệu kèm số đang có
                var parts = new List<string>();
                foreach (var (id, n) in t.Mats) parts.Add($"{Fmt.Num(n)} {ItemLooks.Goods(id)?.Name ?? id} (có {Fmt.Num(g.MtGoods(id))})");
                if (t.Vang > 0) parts.Add(Fmt.Money(TrangBiBo.Money(t.Vang)));
                if (t.InGrp != null) parts.Add($"{Fmt.Num(t.InN)} cuốn {(t.InGrp == "so" ? "sơ cấp (cấp 45) bất kỳ" : Jx2Books.GrpName(t.InGrp) + " cùng hệ phái")}");
                if (t.Faction >= 0) parts.Add($"danh vọng từ {Fmt.Num(t.PopMin)} ({DanhVong.TierName(t.PopMin)})");
                card.Add(UiB.Note($"Cần: {string.Join(", ", parts)}. Nhận: {OutText(g, t)}, cấp 1. Nguồn: {t.Src}.", 12));
                // Cuốn sẽ nộp (mặc định: cấp thấp nhất, chưa khảm yếu quyết, không phải cuốn đang mang)
                if (t.InGrp != null)
                {
                    var give = g.MtPick(t.Id);
                    card.Add(Lbl(give.Count == 0 ? "Chưa có cuốn nào nộp được." : $"Sẽ nộp ({give.Count}/{t.InN}):", 12, "#d8cfbe"));
                    var gr = Row(true); gr.style.marginTop = 2; card.Add(gr);
                    foreach (var b in give)
                    {
                        var d = Jx2Books.Book(b.N); var cell = Row(); cell.style.alignItems = Align.Center; cell.style.marginRight = 10; cell.style.marginBottom = 4;
                        cell.Add(Icon(ItemArt.BookIcon(d), 24)); cell.Add(Lbl($" {d?.Name} cấp {Fmt.Num(b.Lvl)}", 12, "#f6ead0")); gr.Add(cell);
                    }
                }
                string why = g.MtTradeWhy(t.Id); string tid = t.Id;
                var btn = UiB.On(Btn("Đổi", () =>
                {
                    var w = g.MtTradeWhy(tid); if (w != null) { App.Hud.Toast(w); Host.Refresh(); return; }
                    var got = g.MtTrade(tid); if (got != null) lastGot.Add(got.N); Host.Refresh();
                }, "#5a3a18", 13), why == null);
                btn.style.alignSelf = Align.FlexStart; btn.style.marginTop = 4; card.Add(btn);
                if (why != null) card.Add(UiB.Note(why, 12, UiB.Bad));
            }

            if (lastGot.Count > 0)
            {
                var r2 = UiB.Card(); scroll.Add(r2);
                r2.Add(Lbl("Vừa nhận", 15, GOLD, true));
                foreach (var n in lastGot)
                {
                    var d = Jx2Books.Book(n); if (d == null) continue;
                    var line = Row(); line.style.alignItems = Align.Center; line.style.marginTop = 4;
                    line.Add(Icon(ItemArt.BookIcon(d), 32)); line.Add(Lbl($"  {d.Name} ({Jx2Books.GrpName(d.Grp)})", 13, "#f6ead0", true));
                    r2.Add(line);
                }
            }
            scroll.Add(UiB.Note("Mật tịch đổi được là cuốn mới ở cấp 1. Cuốn đang mang không bị nộp; muốn nộp cuốn khác thì cất cuốn đang mang hoặc tháo yếu quyết trước.", 11));
        }
    }
}
