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
    /// Bảng Văn Sức của Thiên Công Xảo Thủ Lưu Thi Anh (docs/thiet-ke/van-suc.md mục 4, 6; vòng D), mở từ hộp thoại NPC. Hai thẻ:
    /// Cường hóa (cấp hiện tại và cấp kế, điểm thủ đúng hệ, Lưu Kim, Thiên Văn Thạch, tỉ lệ, hỏng thì ra sao, công tắc dùng đá) và Nâng
    /// phẩm chất (nguyên liệu hợp lệ trong hành trang chọn tối đa ba món, tỉ lệ, nguyên liệu mất dù thành hay hỏng). Trái là danh sách Văn
    /// Sức (đang mặc trước, rồi trong hành trang), giữa là thẻ đồ của món đang chọn, phải là phần việc của thẻ với nút chính ghim ở đáy.
    /// Dạng tờ màn ngang ba cột cạnh nhau, màn dọc xếp đứng (danh sách, rồi phần việc và thẻ đồ cuộn chung). Bảng chỉ gọi lệnh công khai
    /// của Game (Sim/Game.VanSuc.cs). Không dựng lại theo g.Rev (nhật ký, auto làm Rev đổi liên tục, cú chạm sẽ rơi); Frame so dấu của
    /// nguyên liệu, món, chỗ đứng rồi mới dựng lại.
    /// </summary>
    public sealed class VanSucPanel : GearPanelBase
    {
        public override string Id => VanSuc.PANEL;
        public override string Title => "Văn Sức";
        public override bool InMenu => false;
        public override float Width => 900;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override bool Dense => true;
        public override bool RenderOnRev => false;
        /// <summary>Dạng tờ: cửa sổ gọn giữa màn khi ngang; màn dọc rộng theo màn, cao vừa danh sách, phần việc và thẻ đồ</summary>
        public override Vector2 SheetBox => Tall ? new Vector2(0, S_TH) : new Vector2(S_W, S_H);

        /// <summary>Cỡ tờ (đơn vị tờ): ngang S_W × S_H, dọc cao S_TH; bề rộng cột danh sách, cột thẻ đồ; chiều cao danh sách ở màn dọc; nút chính</summary>
        const float S_W = 880, S_H = 440, S_TH = 900, S_LIST = 230, S_CARD = 250, S_TLIST = 190, S_ACT = 36;
        /// <summary>Máy tính: bề rộng cột danh sách, cột thẻ đồ, chiều cao tối đa của các cột cuộn</summary>
        const float D_LIST = 280, D_CARD = 270, D_H = 540;
        const string TAB_CH = "Cường hóa", TAB_PC = "Nâng phẩm chất";

        /// <summary>Chỉ để chụp soi (DevShot "vansuc", "vansuc_pc"): thẻ mở sẵn, món chọn sẵn, số nguyên liệu chọn sẵn</summary>
        public static int DevTab = -1;
        public static Item DevSel;
        public static int DevMats;

        int tab;
        Item sel;
        bool stone;
        readonly List<Item> mats = new List<Item>();
        double sig = double.NaN;
        Vector2 listOff;
        /// <summary>Lần dựng đầu sau khi mở bảng: cuộn danh sách tới món đang chọn (món chọn sẵn có thể nằm dưới phần đang mặc)</summary>
        bool jump;

        int F(int s) => Sheet ? s : s + 1;

        public override void OnOpen(Game g)
        {
            base.OnOpen(g);
            tab = DevTab >= 0 ? DevTab : 0; sel = DevSel; stone = false; mats.Clear(); listOff = Vector2.zero; sig = double.NaN; jump = true;
            if (sel != null && DevMats > 0) foreach (var x in Candidates(g, sel)) { if (mats.Count >= DevMats || mats.Count >= 3) break; mats.Add(x); }
        }

        /// <summary>Dấu của những gì bảng hiện: Lưu Kim, Thiên Văn Thạch, các món Văn Sức (cường hóa, phẩm chất), số món trong túi, chỗ đứng</summary>
        static double Sig(Game g)
        {
            var c = g.C;
            double s = g.VsHave(VanSuc.LUU_KIM) * 31 + g.VsHave(VanSuc.THIEN_VAN) * 17 + c.Bag.Count * 7 + (g.Near(VanSuc.ROLE) ? 1009 : 0);
            for (int i = 0; i < VanSuc.SLOTS.Length; i++) { var it = c.Equip[VanSuc.SLOTS[i]]; if (it != null) s += it.Id * 0.37 + it.Plus * 3 + it.Q * 11 + 101 * (i + 1) + (it.Bind == true ? 7 : 0); }
            foreach (var it in c.Bag) if (VanSuc.Is(it)) s += it.Id * 0.13 + it.Plus * 5 + it.Q * 13 + (it.Bind == true ? 3 : 0);
            return s;
        }

        public override void Frame(Game g)
        {
            double now = Sig(g);
            if (now != sig && !(double.IsNaN(now) && double.IsNaN(sig))) Host.Refresh();
        }

        /// <summary>Văn Sức đang mặc (theo thứ tự năm ô), rồi trong hành trang (theo thứ tự túi)</summary>
        static List<Item> Owned(Game g)
        {
            var c = g.C; var r = new List<Item>();
            foreach (var s in VanSuc.SLOTS) { var it = c.Equip[s]; if (VanSuc.Is(it)) r.Add(it); }
            foreach (var it in c.Bag) if (VanSuc.Is(it)) r.Add(it);
            return r;
        }
        static bool Worn(Game g, Item it) { foreach (var s in VanSuc.SLOTS) if (g.C.Equip[s] == it) return true; return false; }

        /// <summary>Nguyên liệu hợp lệ để nâng phẩm chất món main: Văn Sức khác trong hành trang, cùng cấp món, cùng loại ô, cùng phẩm chất</summary>
        static List<Item> Candidates(Game g, Item main)
        {
            var r = new List<Item>(); var p = VanSuc.Piece(main?.T); if (p == null) return r;
            foreach (var x in g.C.Bag)
            {
                var px = VanSuc.Piece(x.T);
                if (x != main && px != null && px.Lvl == p.Lvl && px.Detail == p.Detail && x.Q == main.Q) r.Add(x);
            }
            return r;
        }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); sig = Sig(g);
            var own = Owned(g);
            if (sel != null && !own.Contains(sel)) { sel = null; mats.Clear(); }
            if (sel == null && own.Count > 0) sel = own[0];
            var cands = Candidates(g, sel);
            mats.RemoveAll(x => !cands.Contains(x));
            bool tall = Sheet && Tall;

            /* ---- Thẻ, nguyên liệu đang có ---- */
            var top = Row(); top.style.flexShrink = 0; top.style.marginBottom = 4;
            top.Add(GearUi.Tab(TAB_CH, tab == 0, () => SetTab(0))); top.Add(GearUi.Tab(TAB_PC, tab == 1, () => SetTab(1)));
            var sp = GearUi.El(); sp.style.flexGrow = 1; top.Add(sp);
            if (!tall) { top.Add(Chip(g, VanSuc.LUU_KIM)); top.Add(Chip(g, VanSuc.THIEN_VAN)); }
            Body.Add(top);
            if (tall) { var ch = Row(true); ch.style.flexShrink = 0; ch.style.marginBottom = 4; ch.Add(Chip(g, VanSuc.LUU_KIM)); ch.Add(Chip(g, VanSuc.THIEN_VAN)); Body.Add(ch); }
            if (!g.Near(VanSuc.ROLE))
            {
                var r = Row(true); r.style.flexShrink = 0; r.style.marginBottom = 4;
                r.Add(Lbl("Đang đứng xa Thiên Công Xảo Thủ Lưu Thi Anh (Đại Lý phủ), lại gần mới cường hóa, nâng phẩm chất được.", F(12), Theme.NG));
                if (g.Map?.Def?.Id == VanSuc.NPC_MAP) r.Add(GearUi.BtnSub("Đi tới", () => g.GoNpc(VanSuc.NPC), F(12)));
                Body.Add(r);
            }

            if (own.Count == 0)
            {
                var e = GearUi.El(); GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3); e.style.paddingLeft = e.style.paddingRight = 18;
                e.style.paddingTop = e.style.paddingBottom = 24; e.style.flexShrink = 0;
                var l = Lbl("Chưa có Văn Sức nào trên người hay trong hành trang. Từ cấp " + Fmt.Num(VanSuc.REQ_LVL) + " nhận khắc bản ở Võ Lâm Minh trưởng lão Bách Hiểu Sinh (Đại Lý phủ) hoặc mua ở Chiết Xung Xã, mở khắc bản trong hành trang ra Văn Sức.", F(13), Theme.TX3);
                l.style.unityTextAlign = TextAnchor.MiddleCenter; e.Add(l); Body.Add(e);
                return;
            }

            if (tall) RenderTall(g, own, cands); else RenderWide(g, own, cands);
        }

        void SetTab(int t) { if (tab == t) return; tab = t; mats.Clear(); Msg = null; Note = null; Host.Refresh(); }

        /// <summary>Máy tính và tờ màn ngang: ba cột danh sách, thẻ đồ, phần việc</summary>
        void RenderWide(Game g, List<Item> own, List<Item> cands)
        {
            var row = Row(); row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
            float lw = Sheet ? S_LIST : D_LIST, cw = Sheet ? S_CARD : D_CARD;

            var lc = GearUi.El(); lc.style.width = lw; lc.style.flexShrink = 0; lc.style.minHeight = 0;
            lc.Add(ListScroll(g, own, Sheet ? 0 : D_H));
            row.Add(lc);

            var cc = GearUi.El(); cc.style.width = cw + 8; cc.style.flexShrink = 0; cc.style.marginLeft = 8; cc.style.minHeight = 0;
            var cs = Sheet ? Scroll() : GearUi.ScrollMax(D_H); cs.verticalScroller.style.width = 4;
            cs.Add(CardOf(g, cw)); cc.Add(cs);
            row.Add(cc);

            var ac = GearUi.El(); ac.style.flexGrow = 1; ac.style.flexShrink = 1; ac.style.flexBasis = 0; ac.style.minWidth = 0; ac.style.marginLeft = 8; ac.style.minHeight = 0;
            var asv = Sheet ? Scroll() : GearUi.ScrollMax(D_H - 60); asv.verticalScroller.style.width = 4;
            asv.Add(tab == 0 ? EnhanceInfo(g, sel) : QualityInfo(g, sel, cands));
            ac.Add(asv);
            AddFoot(g, ac);
            row.Add(ac);
            Body.Add(row);
        }

        /// <summary>Tờ màn dọc: danh sách ở trên (cao cố định), dưới là phần việc rồi thẻ đồ cuộn chung, nút chính ghim ở đáy</summary>
        void RenderTall(Game g, List<Item> own, List<Item> cands)
        {
            var lc = GearUi.El(); lc.style.height = S_TLIST; lc.style.flexShrink = 0; lc.style.marginBottom = 6;
            lc.Add(ListScroll(g, own, 0));
            Body.Add(lc);
            var sv = Scroll(); sv.verticalScroller.style.width = 4; sv.style.minHeight = 0;
            sv.Add(tab == 0 ? EnhanceInfo(g, sel) : QualityInfo(g, sel, cands));
            var gap = GearUi.El(); gap.style.height = 8; sv.Add(gap);
            var cw = GearUi.El(); cw.style.alignItems = Align.Center; cw.Add(CardOf(g, 300)); sv.Add(cw);
            Body.Add(sv);
            AddFoot(g, Body);
        }

        /// <summary>Thẻ đồ của món đang chọn (tranh nhỏ lại ở dạng tờ để chỉ số lên màn đầu)</summary>
        VisualElement CardOf(Game g, float w)
        {
            if (sel == null) return GearUi.El();
            GearUi.ArtScale = Sheet ? 0.4f : 1;
            try { return GearUi.Card(g, sel, Worn(g, sel) ? "Đang mặc" : "Trong hành trang", false, false, null, null, w); }
            finally { GearUi.ArtScale = 1; }
        }

        /// <summary>Ô nguyên liệu đang có: icon món hàng, tên, tổng số (gồm phần khóa)</summary>
        VisualElement Chip(Game g, string id)
        {
            var look = ItemLooks.Goods(id); double n = g.VsHave(id);
            var e = Row(); e.style.flexShrink = 0; GearUi.Bg(e, Theme.BG2); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 2);
            e.style.paddingLeft = 3; e.style.paddingRight = 7; e.style.paddingTop = e.style.paddingBottom = 2; e.style.marginLeft = 6;
            var ic = GearUi.El(); ic.style.width = ic.style.height = F(18); ic.style.marginRight = 4; ic.style.flexShrink = 0;
            var art = GearUi.GoodsArt(id, true, 0); if (art != null) ic.Add(art);
            e.Add(ic);
            // Khoảng cách bằng lề: UI Toolkit bỏ dấu cách cuối nhãn
            var nl = Lbl(look?.Name ?? id, F(11), Theme.TX3); nl.style.marginRight = 5; e.Add(nl);
            e.Add(Lbl(Fmt.Num(n), F(12), n > 0 ? Theme.TX1 : Theme.TX4, true));
            return e;
        }

        /* ---------- Danh sách món ---------- */

        /// <summary>Danh sách Văn Sức cuộn được (qua Ui.FixScroll), dòng không co; maxH 0 là lấp đầy cột. Giữ vị trí cuộn khi dựng lại</summary>
        ScrollView ListScroll(Game g, List<Item> own, float maxH)
        {
            var sv = maxH > 0 ? GearUi.ScrollMax(maxH) : Scroll(); sv.verticalScroller.style.width = 4;
            bool wornHead = false, bagHead = false; VisualElement selRow = null;
            foreach (var it in own)
            {
                bool worn = Worn(g, it);
                if (worn && !wornHead) { sv.Add(ListHead("Đang mặc")); wornHead = true; }
                if (!worn && !bagHead) { sv.Add(ListHead("Trong hành trang")); bagHead = true; }
                var x = it;
                var row = ItemRow(g, it, it == sel, false, () => { if (sel == x) return; sel = x; mats.Clear(); Msg = null; Note = null; Host.Refresh(); });
                if (it == sel) selRow = row;
                sv.Add(row);
            }
            sv.verticalScroller.valueChanged += v => listOff = new Vector2(0, v);
            if (jump && selRow != null)
            {
                // Cuộn tới món đang chọn khi dòng đã có chỗ (sau lượt dàn trang đầu)
                var target = selRow; EventCallback<GeometryChangedEvent> cb = null;
                // Dòng chọn nằm dưới khung nhìn thì đặt nó lên đầu khung (ScrollTo gọi sớm tính theo khung nhìn chưa đủ cao, cuộn quá tay); khung
                // cuộn tự kẹp trong tầm. Dòng đã thấy thì giữ nguyên để còn thấy tiêu đề "Đang mặc"
                cb = _ => { target.UnregisterCallback(cb); jump = false; sv.schedule.Execute(() => { if (target.layout.yMax > sv.contentViewport.layout.height) sv.scrollOffset = new Vector2(0, Mathf.Max(0, target.layout.y - 4)); }).StartingIn(30); };
                target.RegisterCallback(cb);
            }
            else { var off = listOff; if (off.y > 0.5f) sv.schedule.Execute(() => sv.scrollOffset = off); }
            return sv;
        }

        Label ListHead(string t)
        {
            var l = Lbl(t, F(10), Theme.TX3, true); l.style.flexShrink = 0; l.style.marginTop = 4; l.style.marginBottom = 3; l.style.letterSpacing = 1;
            return l;
        }

        /// <summary>
        /// Một dòng món: icon trong viền màu phẩm chất (+n ở góc), tên màu phẩm chất, dòng phụ cấp, hệ, phẩm chất (và khóa). Cả dòng là nút;
        /// mark: dòng nguyên liệu, khi chọn thì viền màu nhấn và ghi "Đã chọn"
        /// </summary>
        Button ItemRow(Game g, Item it, bool on, bool mark, System.Action click)
        {
            var p = VanSuc.Piece(it.T); string qh = Theme.QHex(it.Q); float ic = Sheet ? 34 : 38;
            var b = new Button(click) { text = "" };
            b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = 0; b.style.marginBottom = 3;
            b.style.paddingLeft = b.style.paddingRight = 4; b.style.paddingTop = b.style.paddingBottom = 3;
            b.style.backgroundColor = Theme.Mix(on ? Theme.BG3 : Theme.BG2, qh, on ? 0.16f : 0.05f);
            GearUi.Bd(b, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE), on ? 2 : 1); Radius(b, 3);
            var box = GearUi.El(); box.style.width = box.style.height = ic; box.style.flexShrink = 0; box.style.marginRight = 6;
            box.style.backgroundColor = Theme.Mix(Theme.BG2, qh, 0.12f); GearUi.Bd(box, Theme.QCol(it.Q, 0.75f)); Radius(box, 2);
            var tex = ItemArt.Of(it, true);
            if (tex != null) { var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; Abs(im, 2, 2, 2, 2); box.Add(im); }
            if (it.Plus > 0) { var pl = Lbl("+" + Fmt.Num(it.Plus), F(10), Theme.TX1, true); Abs(pl, null, null, 2, 0); box.Add(pl); }
            b.Add(box);
            var tx = GearUi.El(); tx.style.flexGrow = 1; tx.style.flexShrink = 1; tx.style.minWidth = 0;
            var nm = Lbl(Items.ItemName(it), F(12), qh, true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; tx.Add(nm);
            string sub = $"Cấp {Fmt.Num(p?.Lvl ?? 0)} · {VanSuc.ElemName(p)} · {VanSuc.QName(it.Q)}" + (it.Bind == true ? " · khóa" : "");
            var sl = Lbl(sub, F(10), Theme.TX3); sl.style.whiteSpace = WhiteSpace.NoWrap; sl.style.overflow = Overflow.Hidden; tx.Add(sl);
            b.Add(tx);
            if (mark && on) { var m = Lbl("Đã chọn", F(10), Theme.Cur.Ac, true); m.style.flexShrink = 0; m.style.marginLeft = 4; b.Add(m); }
            return b;
        }

        /* ---------- Phần việc ---------- */

        /// <summary>Dòng "nhãn: giá trị" của phần việc</summary>
        VisualElement KV(string k, string v, string vcol = Theme.TX1)
        {
            var r = Row(); r.style.flexShrink = 0; r.style.marginBottom = 3; r.style.alignItems = Align.FlexStart;
            var kl = Lbl(k, F(12), Theme.TX3); kl.style.width = Sheet ? 104 : 118; kl.style.flexShrink = 0; r.Add(kl);
            var vl = Lbl(v, F(12), vcol, true); vl.style.flexGrow = 1; vl.style.flexShrink = 1; vl.style.minWidth = 0; r.Add(vl);
            return r;
        }

        Label Note2(string t, string col = Theme.TX3)
        {
            var l = Lbl(t, F(11), col); l.style.flexShrink = 0; l.style.marginTop = 4; l.style.whiteSpace = WhiteSpace.Normal; return l;
        }

        /// <summary>Hàng "+a ▶ +b" (hay hai tên phẩm chất) cỡ lớn ở đầu phần việc</summary>
        VisualElement Step(string a, string aCol, string b, string bCol)
        {
            var r = Row(); r.style.flexShrink = 0; r.style.marginTop = 2; r.style.marginBottom = 6;
            r.Add(Lbl(a, F(18), aCol, true));
            var t = GearUi.Tri(2, F(12), Theme.Col(Theme.TX3)); t.style.marginLeft = 8; t.style.marginRight = 8; r.Add(t);
            r.Add(Lbl(b, F(18), bCol, true));
            return r;
        }

        static string RateCol(double r) => r >= 100 ? Theme.OK : r >= 35 ? Theme.BON : Theme.NG;

        /// <summary>Lời "hỏng thì ra sao" của một lần cường hóa (bảng armory_level: Fail_1 không đá, Fail_2 có đá)</summary>
        static string FailText(VsEnhance e, double plus, bool useStone)
        {
            string To(int lv, bool keep) => !keep ? "mất món" : lv >= plus ? "giữ +" + Fmt.Num(plus) : lv == 0 ? "về +0" : "lùi về +" + Fmt.Num(lv);
            if (e.Rate >= 100) return "Chắc chắn thành công.";
            if (e.StoneNeed == 1) return "Hỏng thì " + To(e.FailStoneLv, e.FailStoneKeep) + " (đã có Thiên Văn Thạch).";
            if (e.StoneNeed == 2 && e.Stone > 0)
                return "Hỏng không đá thì " + To(e.FailLv, e.FailKeep) + "; có Thiên Văn Thạch thì " + To(e.FailStoneLv, e.FailStoneKeep) + "."
                    + (useStone ? " Lần này dùng đá." : " Lần này không dùng đá.");
            return "Hỏng thì " + To(e.FailLv, e.FailKeep) + ".";
        }

        /// <summary>Thẻ Cường hóa: cấp hiện tại và cấp kế, kháng hệ, tỉ lệ, Lưu Kim, Thiên Văn Thạch, hỏng thì ra sao, công tắc dùng đá</summary>
        VisualElement EnhanceInfo(Game g, Item it)
        {
            var box = GearUi.El(); var p = VanSuc.Piece(it.T); var e = Game.VsNextEnhance(it);
            box.Add(Head2(TAB_CH + " " + Items.ItemName(it)));
            if (e == null)
            {
                box.Add(Step("+" + Fmt.Num(it.Plus), Theme.BON, "tối đa", Theme.TX3));
                box.Add(KV("Kháng hệ", VanSuc.FastText(p, it.Plus), Theme.AFF));
                box.Add(Note2(Items.ItemName(it) + " đã cường hóa tới +" + Fmt.Num(VanSuc.PlusMax) + ", không lên thêm được.", Theme.BON));
                return box;
            }
            double lk = g.VsHave(VanSuc.LUU_KIM), tv = g.VsHave(VanSuc.THIEN_VAN);
            bool useStone = Game.VsStoneUsed(e, stone);
            box.Add(Step("+" + Fmt.Num(it.Plus), Theme.TX1, "+" + Fmt.Num(e.Lv), Theme.OK));
            box.Add(KV("Kháng hệ", VanSuc.FastText(p, it.Plus) + "  →  +" + Fmt.Num(VanSuc.Fastness(p, e.Lv)), Theme.AFF));
            box.Add(KV("Tỉ lệ thành công", Fmt.Num(e.Rate) + "%", RateCol(e.Rate)));
            box.Add(KV("Lưu Kim", "cần " + Fmt.Num(e.LuuKim) + ", đang có " + Fmt.Num(lk), lk >= e.LuuKim ? Theme.TX1 : Theme.NG));
            string ts = e.StoneNeed == 0 || e.Stone <= 0 ? "không cần"
                : (e.StoneNeed == 1 ? "bắt buộc " : "tùy chọn ") + Fmt.Num(e.Stone) + ", đang có " + Fmt.Num(tv);
            box.Add(KV("Thiên Văn Thạch", ts, (e.StoneNeed == 1 || useStone) && tv < e.Stone ? Theme.NG : e.StoneNeed == 0 ? Theme.TX3 : Theme.TX1));
            box.Add(Note2(FailText(e, it.Plus, useStone), e.Rate >= 100 ? Theme.OK : Theme.TX2));
            if (e.StoneNeed == 2 && e.Stone > 0)
            {
                var tg = stone ? GearUi.BtnMain("Dùng Thiên Văn Thạch: bật", StoneToggle(), F(12)) : GearUi.BtnSub("Dùng Thiên Văn Thạch: tắt", StoneToggle(), F(12));
                tg.style.marginTop = 6; tg.style.marginLeft = tg.style.marginRight = 0; tg.style.flexShrink = 0; box.Add(tg);
            }
            box.Add(Note2("Lưu Kim, Thiên Văn Thạch khóa dùng trước; dùng nguyên liệu khóa không làm món bị khóa."));
            return box;
        }

        System.Action StoneToggle() => () => { stone = !stone; Msg = null; Note = null; Host.Refresh(); };

        /// <summary>Thẻ Nâng phẩm chất: phẩm chất hiện tại và kế, tỉ lệ theo số nguyên liệu, danh sách nguyên liệu hợp lệ chọn tối đa ba món</summary>
        VisualElement QualityInfo(Game g, Item it, List<Item> cands)
        {
            var box = GearUi.El(); int q = (int)it.Q;
            box.Add(Head2(TAB_PC + " " + Items.ItemName(it)));
            if (q >= VanSuc.Q_NAME.Length - 1)
            {
                box.Add(Step(VanSuc.QName(q), Theme.QHex(q), "cao nhất", Theme.TX3));
                box.Add(Note2(Items.ItemName(it) + " đã là " + VanSuc.QName(q) + ", phẩm chất cao nhất của Văn Sức.", Theme.BON));
                return box;
            }
            double rate = Game.VsQualityRate(q, mats.Count), per = Game.VsQualityRate(q, 1);
            box.Add(Step(VanSuc.QName(q), Theme.QHex(q), VanSuc.QName(q + 1), Theme.QHex(q + 1)));
            box.Add(KV("Nguyên liệu", "đã chọn " + Fmt.Num(mats.Count) + "/3, mỗi món +" + Fmt.Num(per) + "%"));
            box.Add(KV("Tỉ lệ thành công", mats.Count > 0 ? Fmt.Num(rate) + "%" : "chưa chọn nguyên liệu", mats.Count > 0 ? RateCol(rate) : Theme.TX3));
            box.Add(KV("Thành công", "lên " + VanSuc.QName(q + 1) + ", mỗi dòng +" + Fmt.Num(VanSuc.QUALITY_LV[q + 1] - VanSuc.QUALITY_LV[q]) + " cấp, loại dòng giữ nguyên"));
            box.Add(Note2("Mọi nguyên liệu đã chọn đều mất dù nâng thành hay hỏng, kể cả cấp cường hóa của chúng.", Theme.BON));
            bool bind = false; foreach (var x in mats) if (x.Bind == true) bind = true;
            if (bind) box.Add(Note2("Có nguyên liệu khóa: món sau khi nâng thành công sẽ bị khóa.", Theme.NG));

            var h = Lbl("Nguyên liệu trong hành trang (" + Fmt.Num(cands.Count) + ")", F(11), Theme.Cur.Ac, true); h.style.marginTop = 8; h.style.marginBottom = 3; h.style.flexShrink = 0; box.Add(h);
            if (cands.Count == 0) box.Add(Note2("Chưa có Văn Sức nào cùng cấp " + Fmt.Num(VanSuc.Piece(it.T)?.Lvl ?? 0) + ", cùng vị trí, cùng phẩm chất " + VanSuc.QName(q) + " trong hành trang."));
            foreach (var x in cands)
            {
                var m = x; bool on = mats.Contains(x);
                box.Add(ItemRow(g, x, on, true, () =>
                {
                    Msg = null; Note = null;
                    if (mats.Contains(m)) mats.Remove(m);
                    else if (mats.Count >= 3) Msg = "Nhiều nhất 3 món nguyên liệu (ba món là chắc chắn thành công).";
                    else mats.Add(m);
                    Host.Refresh();
                }));
            }
            return box;
        }

        Label Head2(string t)
        {
            var l = Lbl(t, F(13), Theme.Cur.Ac, true); l.style.flexShrink = 0; l.style.marginBottom = 2; l.style.whiteSpace = WhiteSpace.Normal; return l;
        }

        /// <summary>Đáy cột việc: lý do chưa làm được (đỏ), kết quả lần trước, nút chính</summary>
        void AddFoot(Game g, VisualElement col)
        {
            var it = sel; string why = tab == 0 ? g.VsEnhanceWhy(it, stone) : g.VsQualityWhy(it, mats);
            bool done = tab == 0 ? Game.VsNextEnhance(it) == null : it.Q >= VanSuc.Q_NAME.Length - 1;
            if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
            {
                var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginTop = 6; m.style.whiteSpace = WhiteSpace.Normal; col.Add(m);
            }
            else if (why != null && !done && g.Near(VanSuc.ROLE))
            {
                var w = Lbl(why, F(11), Theme.NG); w.style.flexShrink = 0; w.style.marginTop = 6; w.style.whiteSpace = WhiteSpace.Normal; col.Add(w);
            }
            if (done) return;
            var b = tab == 0 ? GearUi.BtnMain(TAB_CH, Act(() => DoEnhance(g, it)), F(13)) : GearUi.BtnMain(TAB_PC, Act(() => DoQuality(g, it)), F(13));
            b.style.height = Sheet ? S_ACT : S_ACT + 4; b.style.flexShrink = 0; b.style.marginTop = 6; b.style.marginLeft = b.style.marginRight = 0;
            GearUi.Disable(b, why == null);
            col.Add(b);
        }

        void DoEnhance(Game g, Item it)
        {
            string name = Items.ItemName(it); bool used = Game.VsStoneUsed(Game.VsNextEnhance(it), stone);
            var r = g.VsEnhance(it, stone);
            if (r == "no") Fail(g.VsEnhanceWhy(it, stone) ?? "Không cường hóa được món này.");
            else if (r == "ok") Note = "Cường hóa thành công: " + name + " lên +" + Fmt.Num(it.Plus) + ".";
            else Msg = "Cường hóa thất bại" + (used ? ", Thiên Văn Thạch giữ được +" : ", " + name + " còn +") + Fmt.Num(it.Plus) + ".";
        }

        void DoQuality(Game g, Item it)
        {
            string name = Items.ItemName(it); int n = mats.Count; double rate = Game.VsQualityRate(it.Q, n);
            var r = g.VsQuality(it, mats);
            if (r == "no") { Fail(g.VsQualityWhy(it, mats) ?? "Không nâng phẩm chất được món này."); return; }
            mats.Clear();
            if (r == "ok") Note = "Nâng phẩm chất thành công: " + name + " lên " + VanSuc.QName(it.Q) + ".";
            else Msg = "Nâng phẩm chất thất bại (" + Fmt.Num(rate) + "%), mất " + Fmt.Num(n) + " món nguyên liệu.";
        }
    }
}
