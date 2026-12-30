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
    /// Rút tiền). Mở cùng cửa sổ Hành trang (Jx2Bag) như JX2. Chạm một món ở hành trang hay ở rương thì hiện thẻ chi tiết như ở Túi đồ
    /// (thẻ đồ, thẻ dược phẩm, thẻ món hàng) kèm nút gửi hay rút ngay dưới thẻ (chủ dự án 30/12/2026): thẻ đứng sát cửa sổ chứa món, giữa
    /// màn; màn hẹp không đủ chỗ thì thẻ phủ lên cửa sổ rương. Món xếp chồng có nút Một, Cả chồng, số đã nhập, món có cả phần khóa và phần
    /// tự do thì chọn phần trước; món mở rộng rương (BoxRules.KEY) có thêm nút mở trang. Máy tính: chuột phải vào ô là gửi hay rút ngay
    /// (món xếp chồng thì cả chồng). Tách, Khóa, Đổi mật mã chưa có trong game nên mờ.
    /// </summary>
    public sealed class BoxPanel : GearPanelBase
    {
        public override string Id => "box";
        public override string Title => "Thủ khố";
        public override bool InMenu => false;
        public override bool Bare => true;
        public override bool Dense => true;
        const float BW = 232, BH = 391, GAP = 6;
        /// <summary>Bề ngang thẻ chi tiết và khung modal bọc nó (như thẻ ở Túi đồ, BagPanel.S_CARD)</summary>
        const float CARD = 250, CARD_W = CARD + 20;
        /// <summary>Hệ số phóng cửa sổ: máy tính 1,3; dạng tờ (đơn vị tờ 0,8 px CSS) 1,25</summary>
        float K => Sheet ? 1.25f : 1.3f;
        /// <summary>Bề ngang tối thiểu (hai cửa sổ sát nhau); màn rộng hơn thì khung trải hết bề ngang, cửa sổ trái sát lề trái, Hành trang sát lề phải</summary>
        float MinW => (BW + Jx2Bag.W) * K + GAP * 3;
        public override float Width => Mathf.Max(MinW, Host?.RoomW ?? 0);
        public override Vector2 SheetBox => new Vector2(Width, Jx2Bag.H * K + 40);

        int page;
        /// <summary>Lớp chọn số tiền đang mở: 0 không, 1 gửi, 2 rút</summary>
        int ask;

        /// <summary>
        /// Món đang xem thẻ: gửi (Put) trang bị It, món hàng Goods phần Locked hay bình PotK, PotT từ hành trang; rút trang bị It, ô vật phẩm
        /// có khóa c.Mats Key hay bình PotK, PotT từ rương
        /// </summary>
        sealed class Pick { public bool Put; public Item It; public string Goods, Key, PotK; public bool Locked; public int PotT; }
        Pick pick;
        /// <summary>Số đang nhập ở lớp chọn số lượng</summary>
        double qn = 1;

        public override void OnOpen(Game g) { base.OnOpen(g); page = 0; ask = 0; pick = null; qn = 1; }

        public override void Render(Game g)
        {
            var c = g.C; string why = g.BoxWhy(); Theme.Use(c.Sect);
            // Món đang xem đã gửi, rút hết (hay đổi chỗ ở bảng khác) thì đóng thẻ
            if (pick != null && PickHave(g) < 1) pick = null;
            // Cửa sổ trái sát lề trái, Hành trang sát lề phải, giữa màn để trống (chủ dự án 24/12/2026); cột tab túi thay cửa sổ Mở rộng (29/12/2026)
            var row = Row(); row.style.alignItems = Align.FlexStart; row.style.justifyContent = Justify.SpaceBetween; row.style.width = Length.Percent(100);
            var left = Row(); left.style.alignItems = Align.FlexStart; row.Add(left);
            left.Add(BoxWin(g).Root);
            var right = Row(); right.style.alignItems = Align.FlexStart; row.Add(right);
            var slots = Jx2Bag.Slots(g);
            VisualElement Cell(Jx2Bag.Slot s, float size)
            {
                var e = Jx2Bag.Cell(g, s, size, Picked(s), false, Act(() => PutSlot(g, s)));
                Quick(e, Act(() => PutNow(g, s))); return e;
            }
            var tools = new[]
            {
                new Jx2Bag.Tool { Art = "btn_sort", X = 12, Tip = "Tự động sắp xếp", Fn = Act(g.SortBag), On = true },
            };
            var bag = Jx2Bag.Main(g, K, slots, Cell, tools, Host.Close, Host.Refresh); bag.Root.style.marginLeft = GAP; right.Add(bag.Root);
            // Thẻ món đang xem: sát cửa sổ chứa món (món ở hành trang thì bên trái Hành trang, món ở rương thì bên phải Rương), ngang hàng nút
            // trên như thẻ ở Túi đồ; giữa màn không đủ chỗ thì phủ lên cửa sổ rương
            if (pick != null)
            {
                bool room = Width - MinW >= CARD_W + GAP * 2; float top = room ? 34 * K : 0;
                var card = PickCard(g, Mathf.Max(BH, Jx2Bag.H) * K - top);
                if (!room) { card.style.position = Position.Absolute; card.style.left = 0; card.style.top = 0; left.Add(card); }
                else if (pick.Put) { card.style.marginTop = top; right.Insert(0, card); }
                else { card.style.marginTop = top; card.style.marginLeft = GAP; left.Add(card); }
            }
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

        /// <summary>Ô hành trang này là món đang xem thẻ để gửi</summary>
        bool Picked(Jx2Bag.Slot s) =>
            pick != null && pick.Put && (s.It != null ? s.It == pick.It : s.Goods != null ? s.Goods == pick.Goods : s.PotK != null && s.PotK == pick.PotK && s.PotT == pick.PotT);

        /// <summary>
        /// Chạm một ô hành trang ở Thủ khố: mở thẻ của món kèm nút gửi (món hàng có phần tự do thì chọn phần tự do trước, chỉ có phần khóa
        /// thì phần khóa); chạm lại ô đang xem thì đóng thẻ
        /// </summary>
        void PutSlot(Game g, Jx2Bag.Slot s)
        {
            if (Picked(s)) { pick = null; return; }
            ask = 0; qn = 1;
            pick = s.It != null ? new Pick { Put = true, It = s.It }
                : s.PotK != null ? new Pick { Put = true, PotK = s.PotK, PotT = s.PotT } : new Pick { Put = true, Goods = s.Goods, Locked = g.GoodsHave(s.Goods, false) < 1 };
        }

        /// <summary>Chạm một ô rương: mở thẻ của món kèm nút rút; chạm lại ô đang xem thì đóng thẻ</summary>
        void TakeCell(Game g, BoxSlot s)
        {
            if (TakePicked(s)) { pick = null; return; }
            ask = 0; qn = 1;
            pick = s.It != null ? new Pick { Put = false, It = s.It }
                : s.PotK != null ? new Pick { Put = false, PotK = s.PotK, PotT = s.PotT } : new Pick { Put = false, Key = s.Key, Goods = s.Goods, Locked = s.Locked };
        }

        bool TakePicked(BoxSlot s) => pick != null && !pick.Put &&
            (s.It != null ? s.It == pick.It : s.Key != null ? s.Key == pick.Key : s.PotK != null && s.PotK == pick.PotK && s.PotT == pick.PotT);

        /// <summary>Máy tính: chuột phải vào ô là gửi hay rút ngay, không mở thẻ</summary>
        static void Quick(VisualElement cell, Action fn)
        {
            if (Quality.Touch) return;
            cell.RegisterCallback<PointerUpEvent>(ev => { if (ev.button == 1) fn(); });
        }

        /// <summary>Chuột phải vào ô hành trang: gửi ngay trang bị, cả chồng bình thuốc hay cả phần tự do của món hàng (hết phần tự do thì phần khóa)</summary>
        void PutNow(Game g, Jx2Bag.Slot s)
        {
            ask = 0;
            pick = s.It != null ? new Pick { Put = true, It = s.It }
                : s.PotK != null ? new Pick { Put = true, PotK = s.PotK, PotT = s.PotT } : new Pick { Put = true, Goods = s.Goods, Locked = g.GoodsHave(s.Goods, false) < 1 };
            PickDo(g, double.MaxValue); pick = null;
        }

        /// <summary>Chuột phải vào ô rương: rút ngay trang bị hay cả chồng</summary>
        void TakeNow(Game g, BoxSlot s)
        {
            ask = 0;
            pick = s.It != null ? new Pick { Put = false, It = s.It }
                : s.PotK != null ? new Pick { Put = false, PotK = s.PotK, PotT = s.PotT } : new Pick { Put = false, Key = s.Key, Goods = s.Goods, Locked = s.Locked };
            PickDo(g, double.MaxValue); pick = null;
        }

        /// <summary>Số món của lựa chọn đang có ở phía nguồn (hành trang khi gửi, rương khi rút)</summary>
        double PickHave(Game g)
        {
            var c = g.C; if (pick == null) return 0;
            if (pick.It != null) return (pick.Put ? c.Bag : c.Box)?.Contains(pick.It) == true ? 1 : 0;
            if (pick.PotK != null)
            {
                var row = pick.Put ? c.Pots?[pick.PotK] : c.BoxPots?[pick.PotK];
                return row != null && pick.PotT < row.Count ? row[pick.PotT] : 0;
            }
            return pick.Put ? g.GoodsHave(pick.Goods, pick.Locked) : c.BoxMats?[pick.Key] ?? 0;
        }

        /// <summary>Tên món của lựa chọn đang mở</summary>
        string PickName() => pick.It != null ? Items.ItemName(pick.It) : pick.PotK != null ? Economy.POTS[pick.PotK][pick.PotT].Name : ItemLooks.Goods(pick.Goods).Name;

        /// <summary>Gửi hay rút n món của lựa chọn đang mở (trang bị thì cả món); hết món ở phía nguồn thì đóng thẻ</summary>
        void PickDo(Game g, double n)
        {
            if (pick == null) return;
            if (pick.It != null)
            {
                if (pick.Put ? g.BoxPut(pick.It) : g.BoxTake(pick.It)) { Note = (pick.Put ? "Đã gửi " : "Đã rút ") + PickName() + (pick.Put ? " vào rương." : " về hành trang."); pick = null; }
                else Fail(g.BoxWhy() ?? (pick.Put ? "Rương đã đầy." : "Hành trang đã đầy."));
                return;
            }
            double k = pick.PotK != null
                ? (pick.Put ? g.BoxPutPot(pick.PotK, pick.PotT, n) : g.BoxTakePot(pick.PotK, pick.PotT, n))
                : (pick.Put ? g.BoxPutGoods(pick.Goods, pick.Locked, n) : g.BoxTakeGoods(pick.Key, n));
            if (k <= 0) { Fail(g.BoxWhy() ?? (pick.Put ? "Rương đã đầy." : "Hành trang đã đầy.")); return; }
            Note = (pick.Put ? "Đã gửi " : "Đã rút ") + Fmt.Num(k) + " " + PickName() + (pick.Put ? " vào rương." : " về hành trang.");
            // Phần đang chọn hết: món gửi còn phần kia (khóa hay tự do) thì chuyển sang phần đó, không thì đóng lớp
            if (PickHave(g) < 1) { if (pick.Put && pick.Goods != null && g.GoodsHave(pick.Goods, !pick.Locked) >= 1) pick.Locked = !pick.Locked; else pick = null; }
            if (qn < 1) qn = 1;
        }

        Jx2Win BoxWin(Game g)
        {
            var c = g.C; var w = new Jx2Win("box_frame", BW, BH, K);
            w.Img("box_back", 6, 29, 220, 354);
            w.Text("Rương chứa đồ", 43, 8, 112, 16, 16, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 207, 5, "Đóng", Host.Close);
            // Lưới 5 × 7 của trang đang xem: trang bị, chồng bình thuốc, vật phẩm xếp chồng (số đang gửi ở góc, ổ khóa cho phần khóa)
            int pages = (int)Math.Max(BoxRules.PAGES0, Math.Min(BoxRules.PAGES_MAX, c.BoxPages)); if (page >= pages) page = pages - 1;
            var cells = g.BoxCells();
            for (int i = 0; i < BoxRules.PAGE; i++)
            {
                int at = page * BoxRules.PAGE + i; if (at >= cells.Count) break;
                var s = cells[at]; var click = Act(() => TakeCell(g, s)); bool sel = TakePicked(s);
                VisualElement e;
                if (s.It != null) e = GearUi.Cell(g, s.It, sel, false, click, w.CellSize);
                else if (s.PotK != null) e = GearUi.PotCell(g, s.PotK, s.PotT, sel, click, w.CellSize, s.N);
                else { e = GearUi.GoodsCell(g, s.Goods, sel, click, w.CellSize, s.N); if (s.Locked) e.Add(GearUi.Padlock(Mathf.Max(11, w.CellSize * 0.3f))); }
                Quick(e, Act(() => TakeNow(g, s)));
                w.Cell(e, i, 12, 34, 5);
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
            w.Btn("btn_put_money", 170, 350, "Gửi tiền (tối đa " + Fmt.Money(cap) + " ở cấp " + Fmt.Num(c.Lvl) + ")", () => { ask = ask == 1 ? 0 : 1; pick = null; Host.Refresh(); }, c.Money > 0 && c.BoxMoney < cap);
            w.Btn("btn_get_money", 197, 350, "Rút tiền", () => { ask = ask == 2 ? 0 : 2; pick = null; Host.Refresh(); }, c.BoxMoney > 0);
            if (ask != 0) AskMoney(g, w, cap);
            return w;
        }

        /// <summary>
        /// Thẻ món đang xem trong khung modal như thẻ ở Túi đồ (thẻ đồ, thẻ dược phẩm, thẻ món hàng; cuộn khi cao hơn maxH), dưới thẻ là phần
        /// gửi, rút luôn nằm trong khung nhìn: trang bị một nút; món xếp chồng thì số đang có ở phía nguồn, nút chọn phần tự do, phần khóa khi
        /// gửi món có cả hai, ô nhập số kèm nút cộng trừ (từ hai món), hàng ấn Một, Cả chồng, số đã nhập, Mở trang (món mở rộng rương)
        /// </summary>
        VisualElement PickCard(Game g, float maxH)
        {
            bool put = pick.Put, stack = pick.It == null; double have = PickHave(g); string verb = put ? "Gửi" : "Rút";
            var box = GearUi.Modal(put ? "Gửi vào rương" : "Rút về hành trang", () => { pick = null; Host.Refresh(); }, CARD_W);
            box.style.maxHeight = maxH;
            // Phần dưới thẻ cao chừng này (để thẻ cuộn mà nút vẫn thấy): trang bị một nút; món xếp chồng thêm dòng số, hàng chọn phần, ô nhập số
            bool parts = put && pick.Goods != null && g.GoodsHave(pick.Goods, false) >= 1 && g.GoodsHave(pick.Goods, true) >= 1;
            float ctrlH = !stack ? 44 : 22 + (parts ? 30 : 0) + (have > 1 ? 34 : 0) + 58;
            if (!Quality.Touch) ctrlH += 18;
            // Thẻ dài cuộn được và giữ chỗ cuộn khi bảng dựng lại theo g.Rev (Ui.Keep); chọn món khác thì về đầu
            string pk = (put ? "g" : "r") + (pick.It != null ? "i" + LacKiem.Core.Js.Num(pick.It.Id) : pick.PotK != null ? "p" + pick.PotK + pick.PotT : "s" + pick.Goods);
            var sc = Ui.Keep(GearUi.ScrollMax(Mathf.Max(120, maxH - 44 - ctrlH)), "box.card", pk); box.Add(sc);
            sc.Add(pick.It != null ? GearUi.Card(g, pick.It, put ? "Trong hành trang" : "Trong rương", false, false, null, null, CARD)
                : pick.PotK != null ? GearUi.PotCard(g, pick.PotK, pick.PotT, CARD) : GearUi.GoodsCard(g, pick.Goods, CARD));

            var ctl = GearUi.El(); ctl.style.flexShrink = 0; ctl.style.marginTop = 6; ctl.style.alignItems = Align.Center; box.Add(ctl);
            if (!stack) ctl.Add(UiArt.Gold(put ? "Gửi vào rương" : "Rút về hành trang", Act(() => PickDo(g, 1)), 32, 14));
            else
            {
                string part = pick.PotK != null ? "" : pick.Locked ? " (khóa)" : "";
                var t = Lbl((put ? "Đang mang " : "Trong rương có ") + Fmt.Num(have) + part + ".", 13, Theme.TX2);
                t.style.unityTextAlign = TextAnchor.MiddleCenter; t.style.marginBottom = 4; ctl.Add(t);
                // Món có cả phần tự do và phần khóa: chọn phần sẽ gửi (rương giữ nguyên trạng thái khóa của từng phần)
                if (parts)
                {
                    var kinds = Row(); kinds.style.justifyContent = Justify.Center; kinds.style.marginBottom = 4;
                    foreach (var lk in new[] { false, true })
                    {
                        var k = lk; var b = UiArt.Gold((lk ? "Phần khóa " : "Phần tự do ") + Fmt.Num(g.GoodsHave(pick.Goods, lk)), () => { pick.Locked = k; qn = 1; Host.Refresh(); }, 24, 11);
                        b.style.opacity = pick.Locked == lk ? 1f : 0.5f; kinds.Add(b);
                    }
                    ctl.Add(kinds);
                }
                // Ô nhập số, nút trừ, cộng (chỉ khi có từ hai món); số vượt số đang có thì kẹp lại
                qn = Math.Max(1, Math.Min(Math.Floor(qn), Math.Max(1, Math.Floor(have))));
                if (have > 1)
                {
                    var row = Row(); row.style.alignItems = Align.Center; row.style.justifyContent = Justify.Center; row.style.marginBottom = 4;
                    void Set(double v) { qn = Math.Max(1, Math.Min(Math.Floor(v), Math.Max(1, Math.Floor(have)))); Host.Refresh(); }
                    row.Add(UiArt.Gold("−10", () => Set(qn - 10), 26, 11));
                    row.Add(UiArt.Gold("−1", () => Set(qn - 1), 26, 11));
                    var f = new TextField { value = Fmt.Num(qn) }; f.style.fontSize = 14;
                    f.RegisterValueChangedCallback(e => { var sb = new System.Text.StringBuilder(); foreach (var ch in e.newValue) if (char.IsDigit(ch)) sb.Append(ch); if (double.TryParse(sb.ToString(), out var v) && v >= 1) qn = Math.Floor(v); });
                    var fb = UiArt.Field(f, "Số", 30); fb.style.width = 72; fb.style.marginLeft = fb.style.marginRight = 3; row.Add(fb);
                    row.Add(UiArt.Gold("+1", () => Set(qn + 1), 26, 11));
                    row.Add(UiArt.Gold("+10", () => Set(qn + 10), 26, 11));
                    ctl.Add(row);
                }
                // Hàng ấn: Một, Cả chồng, số đã nhập (từ hai món), Mở trang (món mở rộng rương)
                var acts = Row(); acts.style.justifyContent = Justify.Center; acts.style.alignItems = Align.FlexStart;
                float sz = 34;
                acts.Add(UiIcons.Tile(put ? "gui_tien" : "rut_tien", "Một", Act(() => PickDo(g, 1)), sz, verb + " một"));
                if (have > 1)
                {
                    acts.Add(UiIcons.Tile(put ? "gui_het" : "rut_het", "Cả chồng", Act(() => PickDo(g, double.MaxValue)), sz, verb + " cả chồng"));
                    acts.Add(UiIcons.Tile(put ? "gui_tien" : "rut_tien", verb + " " + Fmt.Num(qn), Act(() => PickDo(g, qn)), sz, verb + " số đã nhập"));
                }
                if (put && pick.Goods == BoxRules.KEY)
                    acts.Add(UiIcons.Tile("mo_trang", "Mở trang", Act(() =>
                    {
                        double next = g.C.BoxPages + 1;
                        // Mở trang tiêu phần khóa trước: phần đang chọn hết mà còn phần kia thì chuyển sang phần kia, hết cả hai thì thẻ tự đóng
                        if (g.BoxExpand()) { Note = $"Đã mở trang {Fmt.Num(next)}."; if (PickHave(g) < 1) pick.Locked = !pick.Locked; }
                        else Fail(g.BoxExpandWhy() ?? "Không mở được.");
                    }), sz, "Dùng lệnh bài mở thêm một trang rương"));
                ctl.Add(acts);
            }
            if (!Quality.Touch)
            {
                var tip = Lbl("Chuột phải vào ô để " + verb.ToLowerInvariant() + " ngay" + (stack ? " cả chồng." : "."), 11, Theme.TX4);
                tip.style.marginTop = 4; tip.style.unityTextAlign = TextAnchor.MiddleCenter; ctl.Add(tip);
            }
            return box;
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
