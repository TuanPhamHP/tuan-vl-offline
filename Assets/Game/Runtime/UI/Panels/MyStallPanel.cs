using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Sạp của người chơi (docs/thiet-ke/giang-ho.md, vòng 5), dựng đúng cửa sổ bày sạp của JX2 (ui/6b461df4, 232 × 391; chủ dự án 23/12/2026:
    /// giao diện bày bán phải như source offline): tên người bán ở tiêu đề, lưới 5 × 7 món đang bày tại (13, 33), ô lời rao (bảng hiệu) ở y 329,
    /// hàng nút đáy y 353 (Bày bán hoặc Thu sạp, Định giá, Đã bán). Mở cùng cửa sổ Hành trang (Jx2Bag) như Thủ khố: chạm món trong hành trang
    /// rồi bấm Định giá chọn 90, 100, 130% giá thị trường là bày lên sạp (sạp chưa mở thì mở luôn với lời rao đang gõ); chạm món trên sạp rồi
    /// Định giá là thu về. Sạp ở ngay chỗ đang đứng trong thành, đi khỏi chỗ là tự dọn. Mở từ nút nhanh "Bày sạp" dưới ô chat.
    /// </summary>
    public sealed class MyStallPanel : GearPanelBase
    {
        public override string Id => "mystall";
        public override string Title => "Sạp của tôi";
        public override bool InMenu => false;
        public override bool Bare => true;
        public override bool Dense => true;
        const float BW = 232, BH = 391, GAP = 6;
        float K => Sheet ? 1.25f : 1.3f;
        /// <summary>Bề ngang tối thiểu (hai cửa sổ sát nhau); màn rộng hơn thì khung trải hết bề ngang, cửa sổ trái sát lề trái, Hành trang sát lề phải</summary>
        float MinW => (BW + Jx2Bag.W + (Jx2Bag.ExtOpen ? Jx2Bag.EXT_W : 0)) * K + GAP * 3;
        public override float Width => Mathf.Max(MinW, Host?.RoomW ?? 0);
        public override Vector2 SheetBox => new Vector2(Width, Jx2Bag.H * K + 40);
        /// <summary>Màu theo ini: tiêu đề, lời rao</summary>
        const string HEAD = "#a6ffca", ADV = "#ffff78";
        string sign;
        /// <summary>Món đang chọn: trong hành trang (để bày) hoặc trên sạp (để thu về); lớp định giá đang mở</summary>
        double pickBag = -1, pickWare = -1; bool ask;

        public override void OnOpen(Game g) { base.OnOpen(g); pickBag = pickWare = -1; ask = false; }

        public override void Render(Game g)
        {
            // Cửa sổ trái sát lề trái, Hành trang (cả cửa sổ Mở rộng) sát lề phải, giữa màn để trống (chủ dự án 24/12/2026)
            var row = Row(); row.style.alignItems = Align.FlexStart; row.style.justifyContent = Justify.SpaceBetween; row.style.width = Length.Percent(100);
            row.Add(StallWin(g).Root);
            var right = Row(); right.style.alignItems = Align.FlexStart; row.Add(right);
            var slots = Jx2Bag.Slots(g);
            VisualElement Cell(Jx2Bag.Slot s, float size) => Jx2Bag.Cell(g, s, size, s.It != null && s.It.Id == pickBag, false, () => PickSlot(g, s));
            var tools = new[]
            {
                new Jx2Bag.Tool { Art = "btn_exbag", X = 12, Tip = "Mở rộng hành trang", Fn = () => { Jx2Bag.ExtOpen = !Jx2Bag.ExtOpen; Host.Refresh(); }, On = true },
                new Jx2Bag.Tool { Art = "btn_sort", X = 42, Tip = "Tự động sắp xếp", Fn = Act(g.SortBag), On = true },
            };
            var bag = Jx2Bag.Main(g, K, slots, Cell, tools, Host.Close); bag.Root.style.marginLeft = GAP; right.Add(bag.Root);
            if (Jx2Bag.ExtOpen) { var ext = Jx2Bag.Ext(g, K, slots, Cell, Host.Refresh); ext.Root.style.marginLeft = GAP; right.Add(ext.Root); }
            Body.Add(row);
            string why = g.MyStallOn ? null : g.MyStallWhy();
            string m = Msg ?? Note ?? why;
            if (m != null)
            {
                var l = LblB(m, 14, Msg != null || (Note == null && why != null) ? GearUi.RED : GearUi.UP);
                l.style.backgroundColor = new Color(0.04f, 0.08f, 0.09f, 0.9f); l.style.paddingLeft = l.style.paddingRight = 8; l.style.paddingTop = l.style.paddingBottom = 3;
                l.style.marginTop = 4; l.style.alignSelf = Align.FlexStart; Body.Add(l);
            }
        }

        /// <summary>Chạm một ô hành trang: trang bị thì chọn để định giá, món khác không bày được</summary>
        void PickSlot(Game g, Jx2Bag.Slot s)
        {
            Msg = null; Note = null; ask = false;
            if (s.It == null) { Fail("Sạp chỉ bày trang bị."); Host.Refresh(); return; }
            if (g.MyWares.Exists(w => w.ItemId == s.It.Id)) { pickWare = s.It.Id; pickBag = -1; }
            else { pickBag = pickBag == s.It.Id ? -1 : s.It.Id; pickWare = -1; }
            if (pickBag >= 0) Note = $"{GearUi.NameOf(s.It)}: giá thị trường {Fmt.Money(Game.MarketPrice(s.It))}. Bấm Định giá để bày.";
            Host.Refresh();
        }

        Jx2Win StallWin(Game g)
        {
            var c = g.C; var w = new Jx2Win("box_frame", BW, BH, K);
            w.Img("box_back", 6, 29, 220, 354);
            w.Text(c.Name, 7, 8, 184, 16, 12, HEAD, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 205, 5, "Đóng", Host.Close);
            // Lưới 5 × 7 món đang bày
            int cell = 0;
            foreach (var ware in g.MyWares)
            {
                var it = c.Bag.Find(x => x.Id == ware.ItemId); if (it == null || cell >= 35) continue;
                double id = it.Id;
                w.Cell(GearUi.Cell(g, it, pickWare == id, false, () => { pickWare = pickWare == id ? -1 : id; pickBag = -1; ask = false; Msg = null; Note = pickWare >= 0 ? $"{GearUi.NameOf(it)}: đang bán {Fmt.Money(ware.Price)}. Bấm Định giá để thu về." : null; Host.Refresh(); }, w.CellSize), cell++, 13, 33, 5);
            }
            if (cell == 0) w.Text(g.MyStallOn ? "Chạm món trong hành trang rồi bấm Định giá." : "Sạp đang trống.", 19, 160, 200, 16, 12, ADV, TextAnchor.MiddleCenter);
            // Lời rao: sửa được lúc chưa bày; đang bày thì hiện như bảng hiệu trên đầu
            if (!g.MyStallOn)
            {
                var box = w.Box(19, 329, 200, 18, true);
                var f = new TextField { maxLength = 40, value = sign ?? "Sạp của " + c.Name };
                f.style.position = Position.Absolute; f.style.left = f.style.top = 0; f.style.right = f.style.bottom = 0;
                f.style.marginLeft = f.style.marginRight = f.style.marginTop = f.style.marginBottom = 0; f.style.fontSize = 12 * w.K;
                var input = f.Q(className: TextField.inputUssClassName);
                if (input != null)
                {
                    input.style.backgroundColor = new Color(0, 0, 0, 0.35f); input.style.color = C(ADV);
                    input.style.borderLeftWidth = input.style.borderRightWidth = input.style.borderTopWidth = input.style.borderBottomWidth = 0;
                    input.style.paddingLeft = 4; input.style.paddingTop = input.style.paddingBottom = 0;
                }
                f.RegisterValueChangedCallback(e => sign = e.newValue);
                box.Add(f);
            }
            else w.Text(g.MyStallSign, 19, 329, 200, 18, 12, ADV, TextAnchor.MiddleCenter);
            // Hàng nút đáy: Bày bán hoặc Thu sạp, Định giá, Đã bán
            if (!g.MyStallOn)
                StallPanel.TextBtn(w, "btn_4", 13, 353, 67, 21, "Bày bán", g.MyStallWhy() ?? "Mở sạp ngay chỗ đang đứng", Act(() => { if (!g.MyStallOpen(Sign(g))) Fail(g.MyStallWhy() ?? "Không mở được sạp."); }), g.MyStallWhy() == null);
            else
                StallPanel.TextBtn(w, "btn_4", 13, 353, 67, 21, "Thu sạp", "Dọn sạp, món vẫn ở trong hành trang", Act(() => { g.MyStallClose(); pickWare = -1; }), true);
            bool canMark = pickBag >= 0 || pickWare >= 0;
            StallPanel.TextBtn(w, "btn_2", 92, 353, 47, 21, "Định giá", canMark ? "Đặt giá món đang chọn" : "Chạm một món trước", () => { ask = !ask; Msg = null; Host.Refresh(); }, canMark);
            StallPanel.TextBtn(w, "btn_4", 142, 353, 67, 21, "Đã bán", "Số món đã bán lần này", () => { Msg = null; Note = $"Lần này đã bán {Fmt.Num(g.MyStallSold)} món, được {Fmt.Money(g.MyStallEarned)}."; Host.Refresh(); }, true);
            if (ask && canMark) AskPrice(g, w);
            return w;
        }

        string Sign(Game g) => string.IsNullOrWhiteSpace(sign) ? "Sạp của " + g.C.Name : sign;

        /// <summary>Lớp định giá đặt trên hàng lời rao: món trong hành trang thì chọn 90, 100, 130% giá thị trường; món trên sạp thì thu về</summary>
        void AskPrice(Game g, Jx2Win w)
        {
            var c = g.C;
            var box = w.Box(14, 262, 204, 60, true);
            box.style.backgroundColor = new Color(0.05f, 0.11f, 0.12f, 0.97f);
            box.style.borderLeftWidth = box.style.borderRightWidth = box.style.borderTopWidth = box.style.borderBottomWidth = 1;
            box.style.borderLeftColor = box.style.borderRightColor = box.style.borderTopColor = box.style.borderBottomColor = C("#5fa89a");
            box.style.paddingLeft = box.style.paddingRight = 4 * w.K; box.style.paddingTop = 3 * w.K;
            var r = Row();
            Button Opt(string label, Action fn, bool on)
            {
                var b = new Button(Act(fn)) { text = label };
                UseBold(b); b.style.fontSize = 11 * w.K; b.style.color = C("#e8fff4"); b.style.backgroundColor = C("#1d3b3a");
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 1;
                b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = C("#5fa89a");
                b.style.paddingLeft = b.style.paddingRight = 3 * w.K; b.style.paddingTop = b.style.paddingBottom = 1 * w.K;
                b.style.marginLeft = 0; b.style.marginRight = 3 * w.K; b.style.flexGrow = 1;
                b.SetEnabled(on); if (!on) b.style.opacity = 0.45f;
                return b;
            }
            if (pickWare >= 0)
            {
                var it = c.Bag.Find(x => x.Id == pickWare);
                var t = Lbl(it != null ? GearUi.NameOf(it) : "Món đã rời hành trang", Mathf.RoundToInt(11 * w.K), HEAD); t.style.marginBottom = 3 * w.K; box.Add(t);
                double id = pickWare;
                r.Add(Opt("Thu về", () => { g.MyStallRemove(id); pickWare = -1; ask = false; Note = "Đã thu về."; }, true));
            }
            else
            {
                var it = c.Bag.Find(x => x.Id == pickBag); if (it == null) { pickBag = -1; ask = false; return; }
                double v = Game.MarketPrice(it);
                var t = Lbl($"{GearUi.NameOf(it)}: giá thị trường {Fmt.Money(v)}", Mathf.RoundToInt(11 * w.K), HEAD); t.style.marginBottom = 3 * w.K; box.Add(t);
                foreach (var (k, label) in new[] { (0.9, "90%"), (1.0, "100%"), (1.3, "130%") })
                {
                    double price = v * k; var x = it;
                    r.Add(Opt($"{label} · {Fmt.Money(price)}", () =>
                    {
                        // Chưa mở sạp thì mở luôn với lời rao đang gõ (JX2: định giá xong mới bấm Bày bán)
                        if (!g.MyStallOn && !g.MyStallOpen(Sign(g))) { Fail(g.MyStallWhy() ?? "Không mở được sạp."); return; }
                        if (!g.MyStallAdd(x, price)) Fail(g.MyStallAddWhy(x, price) ?? "Không bày được.");
                        else { Note = $"Đã bày {GearUi.NameOf(x)} giá {Fmt.Money(price)}."; pickBag = -1; ask = false; }
                    }, g.MyStallOn ? g.MyStallAddWhy(x, price) == null : g.MyStallWhy() == null));
                }
            }
            box.Add(r);
        }
    }
}
