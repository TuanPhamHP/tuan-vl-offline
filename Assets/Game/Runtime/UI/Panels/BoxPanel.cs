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
    /// Thủ khố dựng đúng cửa sổ Rương chứa đồ của JX2 (ui/d869935d, 232 × 391; chủ dự án 23/12/2026): lưới 5 cột × 7 hàng = 35 ô mỗi trang
    /// tại (12, 34), hàng tiền gửi vàng, bạc, đồng ở y 327, hàng nút đáy y 350 (lật trang, Tự động sắp xếp, Tách, Khóa, Đổi mật mã, Gửi tiền,
    /// Rút tiền). Mở cùng cửa sổ Hành trang (Jx2Bag) như JX2: chạm món trong hành trang là gửi, chạm món trong rương là rút; dùng món mở
    /// rộng rương (BoxRules.KEY) trong hành trang là mở thêm trang. Tách, Khóa, Đổi mật mã chưa có trong game nên mờ.
    /// </summary>
    public sealed class BoxPanel : GearPanelBase
    {
        public override string Id => "box";
        public override string Title => "Thủ khố";
        public override bool InMenu => false;
        public override bool Bare => true;
        public override bool Dense => true;
        const float BW = 232, BH = 391, GAP = 6;
        /// <summary>Hệ số phóng cửa sổ: máy tính 1,3; dạng tờ (đơn vị tờ 0,8 px CSS) 1,25</summary>
        float K => Sheet ? 1.25f : 1.3f;
        /// <summary>Bề ngang tối thiểu (hai cửa sổ sát nhau); màn rộng hơn thì khung trải hết bề ngang, cửa sổ trái sát lề trái, Hành trang sát lề phải</summary>
        float MinW => (BW + Jx2Bag.W + (Jx2Bag.ExtOpen ? Jx2Bag.EXT_W : 0)) * K + GAP * 3;
        public override float Width => Mathf.Max(MinW, Host?.RoomW ?? 0);
        public override Vector2 SheetBox => new Vector2(Width, Jx2Bag.H * K + 40);

        int page;
        /// <summary>Lớp chọn số tiền đang mở: 0 không, 1 gửi, 2 rút</summary>
        int ask;

        public override void OnOpen(Game g) { base.OnOpen(g); page = 0; ask = 0; }

        public override void Render(Game g)
        {
            var c = g.C; string why = g.BoxWhy();
            // Cửa sổ trái sát lề trái, Hành trang (cả cửa sổ Mở rộng) sát lề phải, giữa màn để trống (chủ dự án 24/12/2026)
            var row = Row(); row.style.alignItems = Align.FlexStart; row.style.justifyContent = Justify.SpaceBetween; row.style.width = Length.Percent(100);
            row.Add(BoxWin(g).Root);
            var right = Row(); right.style.alignItems = Align.FlexStart; row.Add(right);
            var slots = Jx2Bag.Slots(g);
            VisualElement Cell(Jx2Bag.Slot s, float size) => Jx2Bag.Cell(g, s, size, false, false, Act(() => PutSlot(g, s)));
            var tools = new[]
            {
                new Jx2Bag.Tool { Art = "btn_exbag", X = 12, Tip = "Mở rộng hành trang", Fn = () => { Jx2Bag.ExtOpen = !Jx2Bag.ExtOpen; Host.Refresh(); }, On = true },
                new Jx2Bag.Tool { Art = "btn_sort", X = 42, Tip = "Tự động sắp xếp", Fn = Act(g.SortBag), On = true },
            };
            var bag = Jx2Bag.Main(g, K, slots, Cell, tools, Host.Close); bag.Root.style.marginLeft = GAP; right.Add(bag.Root);
            if (Jx2Bag.ExtOpen) { var ext = Jx2Bag.Ext(g, K, slots, Cell, Host.Refresh); ext.Root.style.marginLeft = GAP; right.Add(ext.Root); }
            Body.Add(row);
            // Dòng báo dưới hai cửa sổ, nền tối cho đọc được trên nền game
            string m = Msg ?? Note ?? why;
            if (m != null)
            {
                var l = LblB(m, 14, Msg != null || (Note == null && why != null) ? GearUi.RED : GearUi.UP);
                l.style.backgroundColor = new Color(0.04f, 0.08f, 0.09f, 0.9f); l.style.paddingLeft = l.style.paddingRight = 8; l.style.paddingTop = l.style.paddingBottom = 3;
                l.style.marginTop = 4; l.style.alignSelf = Align.FlexStart; Body.Add(l);
            }
        }

        /// <summary>Chạm một ô hành trang ở Thủ khố: trang bị thì gửi vào rương, món mở rộng rương thì mở thêm trang, món khác không gửi được</summary>
        void PutSlot(Game g, Jx2Bag.Slot s)
        {
            if (s.It != null) { if (g.BoxPut(s.It)) Note = "Đã gửi " + Items.ItemName(s.It) + " vào rương."; else Fail(g.BoxWhy() ?? "Rương đã đầy."); return; }
            if (s.Goods == BoxRules.KEY)
            {
                double next = g.C.BoxPages + 1;
                if (g.BoxExpand()) Note = $"Đã mở trang {Fmt.Num(next)}."; else Fail(g.BoxExpandWhy() ?? "Không mở được.");
                return;
            }
            Fail("Rương chỉ cất trang bị.");
        }

        Jx2Win BoxWin(Game g)
        {
            var c = g.C; var w = new Jx2Win("box_frame", BW, BH, K);
            w.Img("box_back", 6, 29, 220, 354);
            w.Text("Rương chứa đồ", 43, 8, 112, 16, 16, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 207, 5, "Đóng", Host.Close);
            // Lưới 5 × 7 của trang đang xem
            int pages = (int)Math.Max(BoxRules.PAGES0, Math.Min(BoxRules.PAGES_MAX, c.BoxPages)); if (page >= pages) page = pages - 1;
            for (int i = 0; i < BoxRules.PAGE; i++)
            {
                int at = page * BoxRules.PAGE + i; if (at >= c.Box.Count) break;
                var it = c.Box[at];
                w.Cell(GearUi.Cell(g, it, false, false, Act(() => { if (g.BoxTake(it)) Note = "Đã rút " + Items.ItemName(it) + " về hành trang."; else Fail(g.BoxWhy() ?? "Hành trang đã đầy."); }), w.CellSize), i, 12, 34, 5);
            }
            // Tiền gửi: nhãn, vàng, bạc, đồng
            var m = Economy.SplitMoney(c.BoxMoney);
            w.Text("Tiền gửi", 12, 327, 60, 12, 12, Jx2Win.LABEL, TextAnchor.MiddleCenter);
            w.Img("coin_gold", 81, 327); w.Img("coin_silver", 146, 328); w.Img("coin_copper", 183, 328);
            w.Text(Fmt.Num(m.Vang), 85, 327, 60, 14, 14, Jx2Win.GOLD, TextAnchor.MiddleRight);
            w.Text(Fmt.Num(m.Bac), 156, 327, 24, 14, 14, Jx2Win.SILVER, TextAnchor.MiddleRight);
            w.Text(Fmt.Num(m.Dong), 187, 327, 24, 14, 14, Jx2Win.COPPER, TextAnchor.MiddleRight);
            // Hàng nút đáy: nền ô nút, lật trang, sáu nút chức năng
            foreach (var x in new float[] { 195, 168, 141, 114, 87, 60 }) w.Img("btn_slot", x, 348);
            w.Img("page_box", 27, 355, 39, 15);
            w.Btn("btn_prev", 13, 355, "Trang trước", () => { page--; Host.Refresh(); }, page > 0);
            w.Btn("btn_next", 42, 355, "Trang sau", () => { page++; Host.Refresh(); }, page + 1 < pages);
            w.Text(Fmt.Num(page + 1), 22, 356, 30, 12, 12, Jx2Win.SILVER, TextAnchor.MiddleCenter);
            w.Btn("btn_sort", 62, 350, "Tự động sắp xếp", Act(() => { if (!g.BoxSort()) Fail(g.BoxWhy() ?? "Chưa sắp xếp được."); }));
            w.Btn("btn_split", 89, 350, "Tách chồng: chưa có trong game", null, false);
            w.Btn("btn_lock_box", 116, 350, "Khóa rương: chưa có trong game", null, false);
            w.Btn("btn_password", 143, 350, "Đổi mật mã: chưa có trong game", null, false);
            double cap = BoxRules.MoneyCap(c.Lvl);
            w.Btn("btn_put_money", 170, 350, "Gửi tiền (tối đa " + Fmt.Money(cap) + " ở cấp " + Fmt.Num(c.Lvl) + ")", () => { ask = ask == 1 ? 0 : 1; Host.Refresh(); }, c.Money > 0 && c.BoxMoney < cap);
            w.Btn("btn_get_money", 197, 350, "Rút tiền", () => { ask = ask == 2 ? 0 : 2; Host.Refresh(); }, c.BoxMoney > 0);
            if (ask != 0) AskMoney(g, w, cap);
            return w;
        }

        /// <summary>Lớp chọn số tiền gửi, rút (JX2 mở ô nhập số; game cho bốn mức) đặt trên hàng tiền</summary>
        void AskMoney(Game g, Jx2Win w, double cap)
        {
            var c = g.C; bool put = ask == 1;
            var box = w.Box(14, 262, 204, 60, true);
            box.style.backgroundColor = new Color(0.05f, 0.11f, 0.12f, 0.97f);
            box.style.borderLeftWidth = box.style.borderRightWidth = box.style.borderTopWidth = box.style.borderBottomWidth = 1;
            box.style.borderLeftColor = box.style.borderRightColor = box.style.borderTopColor = box.style.borderBottomColor = C("#5fa89a");
            box.style.paddingLeft = box.style.paddingRight = 4 * w.K; box.style.paddingTop = 3 * w.K;
            var t = Lbl(put ? $"Gửi bao nhiêu? Đang mang {Fmt.Money(c.Money)}" : $"Rút bao nhiêu? Trong rương {Fmt.Money(c.BoxMoney)}", Mathf.RoundToInt(11 * w.K), Jx2Win.TITLE);
            t.style.marginBottom = 3 * w.K; box.Add(t);
            var r = Row(); box.Add(r);
            foreach (var (label, n) in new[] { (Fmt.Money(Economy.Bac(1)), Economy.Bac(1)), (Fmt.Money(Economy.Bac(10)), Economy.Bac(10)), (Fmt.Money(Economy.Bac(100)), Economy.Bac(100)), ("Hết", -1.0) })
            {
                double amt = n;
                var b = new Button(Act(() =>
                {
                    double k = put ? g.BoxPutMoney(amt < 0 ? c.Money : amt) : g.BoxTakeMoney(amt < 0 ? c.BoxMoney : amt);
                    if (k > 0) { Note = (put ? "Đã gửi " : "Đã rút ") + Fmt.Money(k) + "."; ask = 0; }
                    else Fail(g.BoxWhy() ?? (put ? "Không gửi được: hết tiền hoặc rương đã tới trần." : "Không rút được."));
                })) { text = label };
                UseBold(b); b.style.fontSize = 11 * w.K; b.style.color = C("#e8fff4"); b.style.backgroundColor = C("#1d3b3a");
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 1;
                b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = C("#5fa89a");
                b.style.paddingLeft = b.style.paddingRight = 4 * w.K; b.style.paddingTop = b.style.paddingBottom = 1 * w.K;
                b.style.marginLeft = 0; b.style.marginRight = 3 * w.K; b.style.flexGrow = 1;
                b.SetEnabled(put ? c.Money > 0 && c.BoxMoney < cap : c.BoxMoney > 0);
                r.Add(b);
            }
        }
    }
}
