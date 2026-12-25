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
    /// Bảng Văn Sức của Thiên Công Xảo Thủ Lưu Thi Anh (docs/thiet-ke/van-suc.md mục 4, 6; vòng D, E1), mở từ hộp thoại NPC hoặc từ nút
    /// Dùng của khắc bản Linh Hoạt, Hoàn Mỹ ở Túi đồ (Want). Thẻ thứ ba Mở khắc bản (vòng E1) không cần đứng gần NPC: danh sách khắc bản
    /// đang có, các bước như script server (bộ nếu cấp 4, ngũ hành, dòng 1, dòng 2 trang 9 dòng, dòng 3, tóm tắt có thẻ đồ của món sẽ nhận),
    /// mỗi bước có Trở lại, Rời khỏi; Xác nhận gọi Game.VsOpenPlate. Thẻ thứ tư Chế khắc bản (vòng E3, phải đứng gần NPC): bốn Văn Sức Hoàn
    /// Mỹ cấp 2 cùng ô trong hành trang ra một Khắc Bản Hoàn Mỹ cấp 3 (Game.VsCut). Thẻ thứ năm Chiết Xung Xã (vòng F1, phải đứng gần NPC):
    /// tiệm danh vọng equip_shop 3079 mua bằng linh thạch khóa (Game.BuyGoods), đầu thẻ ghi mức danh vọng như lời Hoa Thánh Lạc Phi. Thẻ thứ
    /// sáu Tách Văn Sức (vòng F2, phải đứng gần Chủ tiệm vũ khí, mở từ hộp thoại thợ rèn): Văn Sức cấp 1, 2 trong hành trang, phần hoàn trả
    /// theo cấp cường hóa, nút Tách trang bị bấm hai lần (Game.VsRecycle). Hai thẻ đầu:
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
        /// <summary>Thẻ Mở khắc bản ở máy tính: cột danh sách khắc bản, cột thẻ hẹp hơn để cột chọn đủ rộng</summary>
        const float D_KLIST = 240, D_KCARD = 250;
        const string TAB_CH = "Cường hóa", TAB_PC = "Nâng phẩm chất", TAB_KB = "Mở khắc bản", TAB_CUT = "Chế khắc bản", TAB_SHOP = "Chiết Xung Xã", TAB_TACH = "Tách Văn Sức";
        /// <summary>Thẻ Mở khắc bản (vòng E1), Chế khắc bản (vòng E3), Chiết Xung Xã (vòng F1), Tách Văn Sức (vòng F2)</summary>
        public const int T_KB = 2, T_CUT = 3, T_SHOP = 4, T_TACH = 5;
        /// <summary>
        /// Các bước của thẻ Mở khắc bản theo armory_box_nb.lua, armory_box_nb_lv4.lua: hộp xác nhận "[Cấp N][+0][Hoàn Mỹ]", chọn bộ (chỉ cấp 4),
        /// ngũ hành, dòng 1, 2, 3, bảng tóm tắt Xác nhận
        /// </summary>
        public const int K_INTRO = 0, K_SUIT = 1, K_ELE = 2, K_L1 = 3, K_L2 = 4, K_L3 = 5, K_SUM = 6;

        /// <summary>Chỉ để chụp soi (DevShot "vansuc", "vansuc_pc", "vansuc_cut"): thẻ mở sẵn, món chọn sẵn, số nguyên liệu chọn sẵn</summary>
        public static int DevTab = -1;
        public static Item DevSel;
        public static int DevMats;
        /// <summary>Chỉ để chụp soi (DevShot "vansuc_kb", "vansuc_kb4"): khắc bản, lựa chọn, bước, trang chọn sẵn của thẻ Mở khắc bản</summary>
        public static string DevPlate;
        public static VsPick DevPick;
        public static int DevStep = -1, DevPage;
        /// <summary>Chỉ để chụp soi (DevShot "vansuc_cxx", "vansuc+"): món chọn sẵn và số lượng ở thẻ Chiết Xung Xã; tắt sẵn công tắc Thiên Văn Thạch</summary>
        public static string DevShop;
        public static int DevQty;
        public static bool DevNoStone;
        static string want;
        static int wantTab = -1;
        /// <summary>Lần mở bảng tới vào thẳng thẻ t (T_SHOP từ nút Chiết Xung Xã của Lưu Thi Anh, T_TACH từ nút Tách Văn Sức của thợ rèn)</summary>
        public static void WantTab(int t) => wantTab = t;
        /// <summary>Lần mở bảng tới vào thẳng thẻ Mở khắc bản, chọn sẵn khắc bản plateId (nút Dùng của khắc bản Linh Hoạt, Hoàn Mỹ ở Túi đồ)</summary>
        public static void Want(string plateId) => want = plateId;

        int tab;
        Item sel;
        bool stone;
        readonly List<Item> mats = new List<Item>();
        double sig = double.NaN;
        Vector2 listOff;
        /// <summary>Lần dựng đầu sau khi mở bảng: cuộn danh sách tới món đang chọn (món chọn sẵn có thể nằm dưới phần đang mặc)</summary>
        bool jump;
        /// <summary>Thẻ Mở khắc bản: khắc bản đang chọn (id món hàng), bước, trang của bước chọn dòng, lựa chọn đã có</summary>
        string plate;
        int step, page;
        VsPick pick = new VsPick();
        /// <summary>Thẻ Chế khắc bản: món đầu và các nguyên liệu cùng ô đã chọn (tối đa VsCut.Stuff)</summary>
        Item cutMain;
        readonly List<Item> cutMats = new List<Item>();
        /// <summary>Thẻ Chiết Xung Xã: id món đang chọn, số lượng đặt mua</summary>
        string shopSel;
        int shopQty = 1;
        /// <summary>Thẻ Tách Văn Sức: món đang chọn, đã bấm lần đầu (bấm lần nữa mới tách, NeedCfm của server)</summary>
        Item tachSel;
        bool tachArmed;
        /// <summary>Thẻ Cường hóa: đã bấm lần đầu ở cấp hỏng là mất món mà không đủ đá (Game.VsRisky); loại đá của cấp đang xem lần dựng trước</summary>
        bool riskArmed;
        int stoneNeedSeen = -1;

        int F(int s) => Sheet ? s : s + 1;

        public override void OnOpen(Game g)
        {
            base.OnOpen(g);
            tab = DevTab >= 0 ? DevTab : 0; sel = DevSel; stone = false; mats.Clear(); listOff = Vector2.zero; sig = double.NaN; jump = true;
            if (sel != null && DevMats > 0) foreach (var x in Candidates(g, sel)) { if (mats.Count >= DevMats || mats.Count >= 3) break; mats.Add(x); }
            plate = null; step = K_INTRO; page = 0; pick = new VsPick();
            if (want != null) { tab = T_KB; plate = want; want = null; }
            else if (tab == T_KB && DevPlate != null) { plate = DevPlate; pick = DevPick?.Clone() ?? new VsPick(); step = DevStep >= 0 ? DevStep : K_INTRO; page = DevPage; }
            cutMain = null; cutMats.Clear();
            if (tab == T_CUT && DevSel != null) { cutMain = DevSel; foreach (var x in g.VsCutMats(cutMain)) { if (cutMats.Count >= DevMats) break; cutMats.Add(x); } }
            if (wantTab >= 0) { tab = wantTab; wantTab = -1; }
            shopSel = DevShop; shopQty = DevQty > 0 ? DevQty : 1; tachSel = tab == T_TACH ? DevSel : null; tachArmed = false; riskArmed = false; stoneNeedSeen = -1;
        }

        static string[] plateIds, shopIds;
        /// <summary>Id các món của tiệm Chiết Xung Xã theo thứ tự bày</summary>
        static string[] ShopIds()
        {
            if (shopIds == null) { var r = new List<string>(); foreach (var d in Shops.Of(VanSuc.SHOP).Goods) r.Add(d.Id); shopIds = r.ToArray(); }
            return shopIds;
        }
        /// <summary>Id món hàng của các khắc bản cho chọn (Linh Hoạt, Hoàn Mỹ), theo thứ tự PLATES</summary>
        static string[] PlateIds()
        {
            if (plateIds == null) { var r = new List<string>(); foreach (var pl in VanSuc.PLATES) if (VanSuc.Choosable(pl)) r.Add(VanSuc.PlateId(pl)); plateIds = r.ToArray(); }
            return plateIds;
        }

        /// <summary>Dấu của những gì bảng hiện: Lưu Kim, Thiên Văn Thạch, các món Văn Sức (cường hóa, phẩm chất), số món trong túi, chỗ đứng</summary>
        static double Sig(Game g)
        {
            var c = g.C;
            double s = g.VsHave(VanSuc.LUU_KIM) * 31 + g.VsHave(VanSuc.THIEN_VAN) * 17 + c.Bag.Count * 7 + (g.Near(VanSuc.ROLE) ? 1009 : 0);
            for (int i = 0; i < VanSuc.SLOTS.Length; i++) { var it = c.Equip[VanSuc.SLOTS[i]]; if (it != null) s += it.Id * 0.37 + it.Plus * 3 + it.Q * 11 + 101 * (i + 1) + (it.Bind == true ? 7 : 0); }
            foreach (var it in c.Bag) if (VanSuc.Is(it)) s += it.Id * 0.13 + it.Plus * 5 + it.Q * 13 + (it.Bind == true ? 3 : 0);
            var ids = PlateIds();
            for (int i = 0; i < ids.Length; i++) s += (i + 1) * (g.GoodsHave(ids[i], true) * 19 + g.GoodsHave(ids[i], false) * 23);
            // Thẻ Chiết Xung Xã: linh thạch khóa, danh vọng Chiết Xung Xã, Thái Nhất quyển, số khắc bản của tiệm; thẻ Tách: đứng gần thợ rèn
            s += c.LsK * 13 + g.CxxFame * 0.71 + (g.Near(VanSuc.RECYCLE_ROLE) ? 2003 : 0);
            s += g.GoodsHave(VanSuc.DONG_QUYEN, true) * 41 + g.GoodsHave(VanSuc.DONG_QUYEN, false) * 43 + g.GoodsHave(VanSuc.THIET_QUYEN, true) * 47 + g.GoodsHave(VanSuc.THIET_QUYEN, false) * 53;
            for (int i = 0; i < VanSuc.SIDE_GOODS.Length; i++) s += (i + 59) * (g.GoodsHave(VanSuc.SIDE_GOODS[i], true) * 7 + g.GoodsHave(VanSuc.SIDE_GOODS[i], false) * 11);
            s += g.GoodsHave(VanSuc.PHONG_HOA, false) * 67;
            var gs = ShopIds();
            for (int i = 0; i < gs.Length; i++) s += (i + 3) * (g.GoodsHave(gs[i], true) * 29 + g.GoodsHave(gs[i], false) * 31);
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
            // Sáu thẻ: hàng thẻ xuống dòng khi tờ hẹp (màn dọc), ô nguyên liệu ở máy tính và màn ngang nằm cuối hàng thẻ
            var top = Row(true); top.style.flexShrink = 0; top.style.marginBottom = 4; top.style.alignItems = Align.Center;
            top.Add(GearUi.Tab(TAB_CH, tab == 0, () => SetTab(0))); top.Add(GearUi.Tab(TAB_PC, tab == 1, () => SetTab(1)));
            top.Add(GearUi.Tab(TAB_KB, tab == T_KB, () => SetTab(T_KB))); top.Add(GearUi.Tab(TAB_CUT, tab == T_CUT, () => SetTab(T_CUT)));
            top.Add(GearUi.Tab(TAB_SHOP, tab == T_SHOP, () => SetTab(T_SHOP))); top.Add(GearUi.Tab(TAB_TACH, tab == T_TACH, () => SetTab(T_TACH)));
            var sp = GearUi.El(); sp.style.flexGrow = 1; top.Add(sp);
            if (!tall && tab < T_KB) { top.Add(Chip(g, VanSuc.LUU_KIM)); top.Add(Chip(g, VanSuc.THIEN_VAN)); }
            if (!tall && tab == T_SHOP) top.Add(CoinChip(g));
            Body.Add(top);
            // Mở khắc bản ở bất cứ đâu (server): không cần Lưu Kim, Thiên Văn Thạch hay đứng gần Lưu Thi Anh
            if (tab == T_KB) { RenderPlates(g, tall); return; }
            // Tách Văn Sức ở Chủ tiệm vũ khí (server: mục "Trang bị tách" của 武器店老板.lua), không phải ở Lưu Thi Anh
            if (tab == T_TACH) { RenderTach(g, tall); return; }
            if (tall && tab < T_KB) { var ch = Row(true); ch.style.flexShrink = 0; ch.style.marginBottom = 4; ch.Add(Chip(g, VanSuc.LUU_KIM)); ch.Add(Chip(g, VanSuc.THIEN_VAN)); Body.Add(ch); }
            if (tall && tab == T_SHOP) { var ch = Row(true); ch.style.flexShrink = 0; ch.style.marginBottom = 4; ch.Add(CoinChip(g)); Body.Add(ch); }
            if (!g.Near(VanSuc.ROLE))
            {
                var r = Row(true); r.style.flexShrink = 0; r.style.marginBottom = 4;
                string act = tab == T_CUT ? "chế khắc bản" : tab == T_SHOP ? "mua ở Chiết Xung Xã" : "cường hóa, nâng phẩm chất";
                r.Add(Lbl("Đang đứng xa Thiên Công Xảo Thủ Lưu Thi Anh (Đại Lý phủ), lại gần mới " + act + " được.", F(12), Theme.NG));
                if (g.Map?.Def?.Id == VanSuc.NPC_MAP) r.Add(GearUi.BtnSub("Đi tới", () => g.GoNpc(VanSuc.NPC), F(12)));
                Body.Add(r);
            }
            if (tab == T_CUT) { RenderCut(g, tall); return; }
            if (tab == T_SHOP) { RenderShop(g, tall); return; }

            if (own.Count == 0)
            {
                var e = GearUi.El(); GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3); e.style.paddingLeft = e.style.paddingRight = 18;
                e.style.paddingTop = e.style.paddingBottom = 24; e.style.flexShrink = 0;
                var l = Lbl("Chưa có Văn Sức nào trên người hay trong hành trang. Từ cấp " + Fmt.Num(VanSuc.REQ_LVL) + " nhận khắc bản ở Võ Lâm Minh trưởng lão Bách Hiểu Sinh (Đại Lý phủ) hoặc mua ở Chiết Xung Xã, mở khắc bản trong hành trang (Khắc Bản Linh Hoạt, Hoàn Mỹ mở ở thẻ " + TAB_KB + ") ra Văn Sức.", F(13), Theme.TX3);
                l.style.unityTextAlign = TextAnchor.MiddleCenter; e.Add(l); Body.Add(e);
                return;
            }

            if (tall) RenderTall(g, own, cands); else RenderWide(g, own, cands);
        }

        void SetTab(int t) { if (tab == t) return; tab = t; mats.Clear(); tachArmed = false; riskArmed = false; Msg = null; Note = null; Host.Refresh(); }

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
                var row = ItemRow(g, it, it == sel, false, () => { if (sel == x) return; sel = x; mats.Clear(); riskArmed = false; Msg = null; Note = null; Host.Refresh(); });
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
            if (e.StoneNeed != 0 && e.Stone > 0)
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
            // Tới cấp nên có đá (+11…+15, hỏng không đá là mất món) thì bật sẵn công tắc Thiên Văn Thạch một lần
            if (e.StoneNeed != stoneNeedSeen) { if (e.StoneNeed == 1 && !DevNoStone) stone = true; stoneNeedSeen = e.StoneNeed; riskArmed = false; }
            bool useStone = Game.VsStoneUsed(e, stone);
            box.Add(Step("+" + Fmt.Num(it.Plus), Theme.TX1, "+" + Fmt.Num(e.Lv), Theme.OK));
            box.Add(KV("Kháng hệ", VanSuc.FastText(p, it.Plus) + "  →  +" + Fmt.Num(VanSuc.Fastness(p, e.Lv)), Theme.AFF));
            box.Add(KV("Tỉ lệ thành công", Fmt.Num(e.Rate) + "%", RateCol(e.Rate)));
            box.Add(KV("Lưu Kim", "cần " + Fmt.Num(e.LuuKim) + ", đang có " + Fmt.Num(lk), lk >= e.LuuKim ? Theme.TX1 : Theme.NG));
            string ts = e.StoneNeed == 0 || e.Stone <= 0 ? "không cần"
                : (e.StoneNeed == 1 ? "nên thêm " : "tùy chọn ") + Fmt.Num(e.Stone) + ", đang có " + Fmt.Num(tv);
            box.Add(KV("Thiên Văn Thạch", ts, useStone && tv < e.Stone ? Theme.NG : e.StoneNeed == 0 ? Theme.TX3 : Theme.TX1));
            box.Add(Note2(FailText(e, it.Plus, useStone), e.Rate >= 100 ? Theme.OK : Theme.TX2));
            // Server cho cường hóa +11…+15 khi chưa đủ đá, hỏi lại vì hỏng là mất Văn Sức (NeedConfirm, LOC_IE2_AL_CONFIRM_INFO)
            if (Game.VsRisky(e, stone)) box.Add(Note2("Không dùng Thiên Văn Thạch: hỏng thì Văn Sức biến mất. Bấm " + TAB_CH + " hai lần để xác nhận.", Theme.NG));
            if (e.StoneNeed != 0 && e.Stone > 0)
            {
                var tg = stone ? GearUi.BtnMain("Dùng Thiên Văn Thạch: bật", StoneToggle(), F(12)) : GearUi.BtnSub("Dùng Thiên Văn Thạch: tắt", StoneToggle(), F(12));
                tg.style.marginTop = 6; tg.style.marginLeft = tg.style.marginRight = 0; tg.style.flexShrink = 0; box.Add(tg);
            }
            box.Add(Note2("Lưu Kim, Thiên Văn Thạch khóa dùng trước; dùng nguyên liệu khóa không làm món bị khóa."));
            return box;
        }

        System.Action StoneToggle() => () => { stone = !stone; riskArmed = false; Msg = null; Note = null; Host.Refresh(); };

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
            string chLbl = tab == 0 && riskArmed && Game.VsRisky(Game.VsNextEnhance(it), stone) ? "Bấm lần nữa: cường hóa không đá" : TAB_CH;
            var b = tab == 0 ? GearUi.BtnMain(chLbl, Act(() => DoEnhance(g, it)), F(13)) : GearUi.BtnMain(TAB_PC, Act(() => DoQuality(g, it)), F(13));
            b.style.height = Sheet ? S_ACT : S_ACT + 4; b.style.flexShrink = 0; b.style.marginTop = 6; b.style.marginLeft = b.style.marginRight = 0;
            GearUi.Disable(b, why == null);
            col.Add(b);
        }

        void DoEnhance(Game g, Item it)
        {
            var e = Game.VsNextEnhance(it);
            // Cấp hỏng là mất món mà không dùng đá: lần bấm đầu chỉ hỏi lại (lời LOC_IE2_AL_CONFIRM_INFO), lần thứ hai mới cường hóa
            if (Game.VsRisky(e, stone) && !riskArmed && g.VsEnhanceWhy(it, stone) == null) { riskArmed = true; Msg = Game.VS_RISK_ASK; return; }
            riskArmed = false;
            string name = Items.ItemName(it); bool used = Game.VsStoneUsed(e, stone);
            var r = g.VsEnhance(it, stone);
            if (r == "no") Fail(g.VsEnhanceWhy(it, stone) ?? "Không cường hóa được món này.");
            else if (r == "ok") Note = "Cường hóa thành công: " + name + " lên +" + Fmt.Num(it.Plus) + ".";
            else if (!g.C.Bag.Contains(it) && !Worn(g, it)) { Msg = "Cường hóa thất bại khi không đủ Thiên Văn Thạch: " + name + " biến mất."; sel = null; }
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

        /* ---------- Thẻ Mở khắc bản (vòng E1) ---------- */

        /// <summary>Khắc bản Linh Hoạt, Hoàn Mỹ đang có trong hành trang (khóa hay không), theo thứ tự PLATES</summary>
        static List<string> PlatesHave(Game g)
        {
            var r = new List<string>();
            foreach (var id in PlateIds()) if (g.VsHave(id) >= 1) r.Add(id);
            return r;
        }

        /// <summary>Các bước chọn của khắc bản pl theo thứ tự script (không gồm hộp xác nhận đầu): bộ nếu có, ngũ hành, dòng 1, 2, 3, tóm tắt</summary>
        static List<int> Steps(VsPlate pl)
        {
            var r = new List<int>();
            if (VanSuc.PlateSuits(pl).Length > 0) r.Add(K_SUIT);
            r.Add(K_ELE); r.Add(K_L1); r.Add(K_L2); r.Add(K_L3); r.Add(K_SUM);
            return r;
        }
        static int Zone(int k) => k >= K_L1 && k <= K_L3 ? k - K_L1 + 1 : 0;

        /// <summary>Sang bước k: trang của bước chọn dòng là trang có lựa chọn đang giữ (khi quay lại sửa)</summary>
        void Go(VsPlate pl, int k)
        {
            step = k; page = 0; int z = Zone(k);
            if (z > 0)
            {
                int i = VanSuc.PlateChoices(pl, z).FindIndex(l => l.No == VanSuc.PickLine(pick, z));
                if (i > 0) page = i / VanSuc.PICK_PAGE;
            }
        }
        void Next(VsPlate pl) { var s = Steps(pl); int i = s.IndexOf(step); Go(pl, i < 0 ? s[0] : s[Mathf.Min(s.Count - 1, i + 1)]); }
        /// <summary>Trở lại bước trước (MakeArmory(nSel, nStep - 1)); bước chọn đầu tiên lùi về hộp xác nhận</summary>
        void Back(VsPlate pl) { var s = Steps(pl); int i = s.IndexOf(step); if (i <= 0) Go(pl, K_INTRO); else Go(pl, s[i - 1]); }
        /// <summary>Rời khỏi: bỏ mọi lựa chọn, về hộp xác nhận (nothing() của script)</summary>
        void Leave() { step = K_INTRO; page = 0; pick = new VsPick(); }
        void PickPlate(string id) { if (plate == id) return; plate = id; Leave(); Msg = null; Note = null; Host.Refresh(); }

        /// <summary>Thẻ Mở khắc bản: danh sách khắc bản, thẻ của khắc bản (bảng tóm tắt là thẻ đồ của món sẽ nhận), phần chọn của bước hiện tại</summary>
        void RenderPlates(Game g, bool tall)
        {
            var ids = PlatesHave(g);
            if (plate != null && !ids.Contains(plate)) { plate = null; Leave(); }
            if (plate == null && ids.Count > 0) plate = ids[0];
            if (ids.Count == 0)
            {
                if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
                {
                    var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginBottom = 6; m.style.whiteSpace = WhiteSpace.Normal; Body.Add(m);
                }
                var e = GearUi.El(); GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3); e.style.paddingLeft = e.style.paddingRight = 18;
                e.style.paddingTop = e.style.paddingBottom = 24; e.style.flexShrink = 0;
                var l = Lbl("Chưa có Khắc Bản Linh Hoạt, Hoàn Mỹ nào trong hành trang. Khắc Bản Linh Hoạt cấp 2 bán ở tiệm Chiết Xung Xã của Thiên Công Xảo Thủ Lưu Thi Anh (Đại Lý phủ). Khắc Bản Vỡ mở ngẫu nhiên bằng nút Dùng trong Túi đồ.", F(13), Theme.TX3);
                l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; e.Add(l); Body.Add(e);
                return;
            }
            var pl = VanSuc.PlateOf(plate);
            if (tall)
            {
                var lc = GearUi.El(); lc.style.height = Mathf.Min(S_TLIST, 26 + ids.Count * 44); lc.style.flexShrink = 0; lc.style.marginBottom = 6;
                lc.Add(PlateList(g, ids, 0)); Body.Add(lc);
                var sv = Scroll(); sv.verticalScroller.style.width = 4; sv.style.minHeight = 0;
                sv.Add(PlateStep(g, pl));
                var gap = GearUi.El(); gap.style.height = 8; sv.Add(gap);
                var cw = GearUi.El(); cw.style.alignItems = Align.Center; cw.Add(PlateCard(g, 300)); sv.Add(cw);
                Body.Add(sv);
                AddPlateFoot(g, Body, pl);
                return;
            }
            var row = Row(); row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
            float lw = Sheet ? S_LIST : D_KLIST, cwd = Sheet ? S_CARD : D_KCARD;
            var lcw = GearUi.El(); lcw.style.width = lw; lcw.style.flexShrink = 0; lcw.style.minHeight = 0;
            lcw.Add(PlateList(g, ids, Sheet ? 0 : D_H)); row.Add(lcw);
            var cc = GearUi.El(); cc.style.width = cwd + 8; cc.style.flexShrink = 0; cc.style.marginLeft = 8; cc.style.minHeight = 0;
            var cs = Sheet ? Scroll() : GearUi.ScrollMax(D_H); cs.verticalScroller.style.width = 4;
            cs.Add(PlateCard(g, cwd)); cc.Add(cs); row.Add(cc);
            var ac = GearUi.El(); ac.style.flexGrow = 1; ac.style.flexShrink = 1; ac.style.flexBasis = 0; ac.style.minWidth = 0; ac.style.marginLeft = 8; ac.style.minHeight = 0;
            var asv = Sheet ? Scroll() : GearUi.ScrollMax(D_H - 60); asv.verticalScroller.style.width = 4;
            asv.Add(PlateStep(g, pl)); ac.Add(asv);
            AddPlateFoot(g, ac, pl);
            row.Add(ac);
            Body.Add(row);
        }

        /// <summary>Danh sách khắc bản cuộn được; maxH 0 là lấp đầy cột</summary>
        ScrollView PlateList(Game g, List<string> ids, float maxH)
        {
            var sv = maxH > 0 ? GearUi.ScrollMax(maxH) : Scroll(); sv.verticalScroller.style.width = 4;
            sv.Add(ListHead("Khắc bản trong hành trang"));
            foreach (var id in ids) { var x = id; sv.Add(PlateRow(g, id, id == plate, () => PickPlate(x))); }
            return sv;
        }

        /// <summary>Một dòng khắc bản: icon trong viền màu phẩm chất của thẻ, tên, số đang có (và số bản khóa)</summary>
        Button PlateRow(Game g, string id, bool on, System.Action click)
        {
            var look = ItemLooks.Goods(id); string qh = Theme.QHex(look?.Quality ?? 3); float ic = Sheet ? 34 : 38;
            double lk = g.GoodsHave(id, true), n = g.VsHave(id);
            var b = new Button(click) { text = "" };
            b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = 0; b.style.marginBottom = 3;
            b.style.paddingLeft = b.style.paddingRight = 4; b.style.paddingTop = b.style.paddingBottom = 3;
            b.style.backgroundColor = Theme.Mix(on ? Theme.BG3 : Theme.BG2, qh, on ? 0.16f : 0.05f);
            GearUi.Bd(b, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE), on ? 2 : 1); Radius(b, 3);
            var box = GearUi.El(); box.style.width = box.style.height = ic; box.style.flexShrink = 0; box.style.marginRight = 6;
            box.style.backgroundColor = Theme.Mix(Theme.BG2, qh, 0.12f); GearUi.Bd(box, Theme.Col(qh, 0.75f)); Radius(box, 2);
            var art = GearUi.GoodsArt(id, true, 2); if (art != null) box.Add(art);
            b.Add(box);
            var tx = GearUi.El(); tx.style.flexGrow = 1; tx.style.flexShrink = 1; tx.style.minWidth = 0;
            var nm = Lbl(look?.Name ?? id, F(12), qh, true); nm.style.whiteSpace = WhiteSpace.Normal; tx.Add(nm);
            var sl = Lbl("Có " + Fmt.Num(n) + (lk > 0 ? " · " + Fmt.Num(lk) + " khóa" : ""), F(10), Theme.TX3); sl.style.whiteSpace = WhiteSpace.NoWrap; tx.Add(sl);
            b.Add(tx);
            return b;
        }

        /// <summary>Thẻ bên cạnh: thẻ món hàng của khắc bản; bước tóm tắt là thẻ đồ của món sẽ nhận (dựng bằng VanSuc.MakePicked, không ghi vào túi)</summary>
        VisualElement PlateCard(Game g, float w)
        {
            GearUi.ArtScale = Sheet ? 0.4f : 1;
            try
            {
                var it = step == K_SUM ? g.VsPlatePreview(plate, pick) : null;
                return it != null ? GearUi.Card(g, it, "Sẽ nhận", false, false, null, null, w) : GearUi.GoodsCard(g, plate, w);
            }
            finally { GearUi.ArtScale = 1; }
        }

        /// <summary>Một lựa chọn của bước: chữ chính, dòng phụ; lựa chọn đang giữ viền màu nhấn kèm "Đã chọn". Chọn xong sang bước kế (như script)</summary>
        Button Opt(string main, string sub, bool on, System.Action click)
        {
            var b = new Button(click) { text = "" };
            b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = 0; b.style.marginBottom = 3;
            b.style.paddingLeft = b.style.paddingRight = 7; b.style.paddingTop = b.style.paddingBottom = 4;
            b.style.backgroundColor = Theme.Col(on ? Theme.BG3 : Theme.BG2); GearUi.Bd(b, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE), on ? 2 : 1); Radius(b, 3);
            var tx = GearUi.El(); tx.style.flexGrow = 1; tx.style.flexShrink = 1; tx.style.minWidth = 0;
            var ml = Lbl(main, F(12), on ? Theme.Cur.Ac : Theme.TX1, true); ml.style.whiteSpace = WhiteSpace.Normal; tx.Add(ml);
            if (!string.IsNullOrEmpty(sub)) { var sl = Lbl(sub, F(10), Theme.TX3); sl.style.whiteSpace = WhiteSpace.Normal; tx.Add(sl); }
            b.Add(tx);
            if (on) { var m = Lbl("Đã chọn", F(10), Theme.Cur.Ac, true); m.style.flexShrink = 0; m.style.marginLeft = 4; b.Add(m); }
            return b;
        }

        static string StepName(int k) => k == K_SUIT ? "chọn bộ" : k == K_ELE ? "hãy chọn ngũ hành" : k == K_SUM ? "xác nhận" : "hãy chọn dòng thuộc tính " + Zone(k);

        /// <summary>Phần chọn của bước hiện tại (lời của script, các lựa chọn, trang)</summary>
        VisualElement PlateStep(Game g, VsPlate pl)
        {
            var box = GearUi.El(); var look = ItemLooks.Goods(plate);
            box.Add(Head2(look?.Name ?? pl.Name));
            var seq = Steps(pl); int at = seq.IndexOf(step);
            if (at >= 0) box.Add(Note2("Bước " + Fmt.Num(at + 1) + "/" + Fmt.Num(seq.Count) + ": " + StepName(step) + ".", Theme.TX2));
            var suits = VanSuc.PlateSuits(pl);
            if (step == K_INTRO)
            {
                double lk = g.GoodsHave(plate, true), n = g.VsHave(plate);
                // Lời hộp xác nhận của script: "Dùng sẽ nhận được 1 Văn Sức có ngũ hành và thuộc tính chỉ định [Cấp N][+0][Hoàn mỹ]"
                var t = Lbl("Dùng sẽ nhận được 1 Văn Sức có ngũ hành và thuộc tính chỉ định [Cấp " + Fmt.Num(pl.Lvl) + "][+" + Fmt.Num(pl.Plus) + "][" + VanSuc.QName(pl.Q) + "].", F(12), Theme.TX1);
                t.style.whiteSpace = WhiteSpace.Normal; t.style.flexShrink = 0; t.style.marginTop = 4; t.style.marginBottom = 6; box.Add(t);
                box.Add(KV("Vị trí", VanSuc.PlatePart(pl)));
                box.Add(KV("Các bước", (suits.Length > 0 ? "bộ, " : "") + "ngũ hành, dòng 1, dòng 2, dòng 3, xác nhận"));
                box.Add(KV("Đang có", Fmt.Num(n) + (lk > 0 ? ", trong đó " + Fmt.Num(lk) + " khóa" : "")));
                box.Add(KV("Hành trang", "cần 1 ô trống"));
                if (lk > 0) box.Add(Note2("Khắc bản khóa dùng trước: món nhận được sẽ bị khóa.", Theme.BON));
                box.Add(Note2("Mở ở bất cứ đâu, không cần tới Lưu Thi Anh. Xác nhận ở bước cuối mới trừ khắc bản; trước đó Trở lại sửa được từng bước."));
                return box;
            }
            if (step == K_SUIT)
            {
                box.Add(Note2(VanSuc.SUIT_HINT, Theme.BON));
                foreach (int k in suits)
                {
                    var su = VanSuc.Suit(VanSuc.PlateSuitId(pl, k)); int kk = k; string sub = "";
                    foreach (var (text, live) in VanSuc.SuitTexts(su)) sub += (sub.Length > 0 ? ", " : "") + text + (live ? "" : " (chưa có tác dụng)");
                    box.Add(Opt("Thuộc tính bộ " + (su?.Name ?? k.ToString()), sub + ". Bật khi mặc đủ " + Fmt.Num(VanSuc.SuitNeed) + " món cùng bộ.", pick.Suit == k, Act(() => { pick.Suit = kk; Next(pl); })));
                }
                return box;
            }
            if (step == K_ELE)
            {
                box.Add(Note2("Văn Sức có điểm thủ (kháng) đúng hệ đã chọn, tăng theo cường hóa."));
                foreach (var e in Attrs.ELEMS)
                {
                    var pc = VanSuc.PlatePiece(pl, e, pick.Suit); string ee = e;
                    string sub = pc == null ? "" : pc.Name + " · " + VanSuc.FastText(pc, pl.Plus);
                    box.Add(Opt("Ngũ hành - " + (Attrs.ELEM_NAME[e] ?? e), sub, pick.Ele == e, Act(() => { pick.Ele = ee; Next(pl); })));
                }
                return box;
            }
            int z = Zone(step);
            if (z > 0)
            {
                var list = VanSuc.PlateChoices(pl, z); int per = VanSuc.PICK_PAGE, pages = Mathf.Max(1, (list.Count + per - 1) / per);
                page = Mathf.Clamp(page, 0, pages - 1);
                for (int i = page * per; i < list.Count && i < (page + 1) * per; i++)
                {
                    var l = list[i]; int no = l.No;
                    box.Add(Opt(VanSuc.ChoiceText(pl, l), l.Desc, VanSuc.PickLine(pick, z) == no, Act(() =>
                    {
                        if (z == 1) pick.L1 = no; else if (z == 2) pick.L2 = no; else pick.L3 = no;
                        Next(pl);
                    })));
                }
                int hid = VanSuc.PlateHidden(pl, z);
                if (hid > 0)
                {
                    string names = "";
                    foreach (int no in pl.Lines[z - 1]) if (!list.Exists(x => x.No == no)) names += (names.Length > 0 ? ", " : "") + (VanSuc.LineAt(z, no)?.Desc ?? no.ToString());
                    box.Add(Note2("Ẩn " + Fmt.Num(hid) + " dòng chưa có tác dụng trong game: " + names + "."));
                }
                return box;
            }
            // Bảng tóm tắt "Đã chọn" (MakeArmory_Confirm)
            box.Add(Note2("Đã chọn", Theme.Cur.Ac));
            box.Add(KV("Vị trí", VanSuc.PlatePart(pl)));
            if (suits.Length > 0) box.Add(KV("Bộ", VanSuc.Suit(VanSuc.PlateSuitId(pl, pick.Suit))?.Name ?? "chưa chọn", Theme.BON));
            box.Add(KV("Ngũ hành", Attrs.ELEM_NAME[pick.Ele ?? ""] ?? "chưa chọn"));
            for (int k = 1; k <= VanSuc.ZONES; k++)
                box.Add(KV("Thuộc tính " + Fmt.Num(k), VanSuc.LineAt(k, VanSuc.PickLine(pick, k)) is VsLine l ? VanSuc.ChoiceText(pl, l) : "chưa chọn", Theme.AFF));
            if (g.VsPlateLocked(plate)) box.Add(Note2("Dùng khắc bản khóa: món nhận được sẽ bị khóa.", Theme.BON));
            return box;
        }

        /// <summary>Đáy cột chọn: kết quả lần trước, lý do chưa mở được (đỏ), nút Đồng ý ở hộp xác nhận, Xác nhận ở bảng tóm tắt, Trở lại, Rời khỏi</summary>
        void AddPlateFoot(Game g, VisualElement col, VsPlate pl)
        {
            string why = step == K_SUM ? g.VsOpenPlateWhy(plate, pick) : g.VsPlateWhy(plate);
            if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
            {
                var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginTop = 6; m.style.whiteSpace = WhiteSpace.Normal; col.Add(m);
            }
            else if (why != null && (step == K_INTRO || step == K_SUM))
            {
                var w = Lbl(why, F(11), Theme.NG); w.style.flexShrink = 0; w.style.marginTop = 6; w.style.whiteSpace = WhiteSpace.Normal; col.Add(w);
            }
            // Nút không co (chữ dựng dọc khi cột hẹp); hàng xuống dòng khi không đủ chỗ cho nút chính
            var r = Row(true); r.style.flexShrink = 0; r.style.marginTop = 6; r.style.alignItems = Align.Center;
            float bh = Sheet ? S_ACT : S_ACT + 4;
            if (step != K_INTRO)
            {
                var bk = GearUi.BtnSub("Trở lại", Act(() => Back(pl)), F(12)); bk.style.height = bh; bk.style.flexShrink = 0; bk.style.marginLeft = 0; r.Add(bk);
                var lv = GearUi.BtnSub("Rời khỏi", Act(Leave), F(12)); lv.style.height = bh; lv.style.flexShrink = 0; r.Add(lv);
            }
            // Trang của bước chọn dòng (Trang trước, Trang kế của script, mỗi trang PICK_PAGE dòng) ghim ở đáy để luôn thấy
            int z = Zone(step), per = VanSuc.PICK_PAGE, pages = z > 0 ? (VanSuc.PlateChoices(pl, z).Count + per - 1) / per : 0;
            if (pages > 1)
            {
                var sp = GearUi.El(); sp.style.flexGrow = 1; r.Add(sp);
                var pv = GearUi.BtnSub("‹", Act(() => page--), F(12)); pv.tooltip = "Trang trước"; pv.style.width = pv.style.height = bh; pv.style.flexShrink = 0; GearUi.Disable(pv, page > 0); r.Add(pv);
                var pn = Lbl("Trang " + Fmt.Num(page + 1) + "/" + Fmt.Num(pages), F(11), Theme.TX2, true); pn.style.marginLeft = pn.style.marginRight = 4; pn.style.flexShrink = 0; r.Add(pn);
                var nx = GearUi.BtnSub("›", Act(() => page++), F(12)); nx.tooltip = "Trang kế"; nx.style.width = nx.style.height = bh; nx.style.flexShrink = 0; nx.style.marginRight = 0; GearUi.Disable(nx, page < pages - 1); r.Add(nx);
            }
            if (step == K_INTRO || step == K_SUM)
            {
                var b = step == K_INTRO ? GearUi.BtnMain("Đồng ý", Act(() => Next(pl)), F(13)) : GearUi.BtnMain("Xác nhận", Act(() => DoOpen(g)), F(13));
                b.style.height = bh; b.style.flexGrow = 1; b.style.flexShrink = 0; b.style.minWidth = 120; b.style.marginRight = 0; if (step == K_INTRO) b.style.marginLeft = 0;
                GearUi.Disable(b, why == null);
                r.Add(b);
            }
            col.Add(r);
        }

        void DoOpen(Game g)
        {
            var it = g.VsOpenPlate(plate, pick);
            if (it == null) { Fail(g.VsOpenPlateWhy(plate, pick) ?? "Chưa mở được khắc bản này."); return; }
            Note = "Nhận được " + Items.ItemName(it) + " (" + VanSuc.QName(it.Q) + ")" + (it.Bind == true ? ", món bị khóa" : "") + ". Xem ở Túi đồ, cường hóa ở thẻ " + TAB_CH + ".";
            Leave();
            if (g.VsHave(plate) < 1) plate = null;
        }

        /* ---------- Thẻ Chế khắc bản (vòng E3, enhance/cut_block_level.txt) ---------- */

        /// <summary>Văn Sức Hoàn Mỹ cấp 2 trong hành trang (đặt được vào chế khắc bản), gom theo ô theo thứ tự SHOP_DETAIL, trong ô theo thứ tự túi</summary>
        static List<Item> CutOwned(Game g)
        {
            var r = new List<Item>();
            foreach (int d in VanSuc.SHOP_DETAIL) foreach (var it in g.C.Bag) if (VanSuc.CutOk(it) && VanSuc.Piece(it.T).Detail == d) r.Add(it);
            return r;
        }
        static string PartTab(int detail) { int i = System.Array.IndexOf(VanSuc.SHOP_DETAIL, detail); return i >= 0 ? VanSuc.SHOP_TABS[i] : ""; }
        /// <summary>Bốn món sẽ đặt vào: món đầu rồi các nguyên liệu đã chọn</summary>
        List<Item> CutFour() { var r = new List<Item>(); if (cutMain != null) r.Add(cutMain); r.AddRange(cutMats); return r; }

        /// <summary>Thẻ Chế khắc bản: danh sách Văn Sức Hoàn Mỹ cấp 2 theo ô, thẻ của khắc bản sẽ nhận, phần chọn nguyên liệu với nút Chế tạo ở đáy</summary>
        void RenderCut(Game g, bool tall)
        {
            var all = CutOwned(g);
            if (cutMain != null && !all.Contains(cutMain)) { cutMain = null; cutMats.Clear(); }
            if (cutMain == null && all.Count > 0) cutMain = all[0];
            var cands = g.VsCutMats(cutMain);
            cutMats.RemoveAll(x => !cands.Contains(x));
            if (all.Count == 0)
            {
                if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
                {
                    var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginBottom = 6; m.style.whiteSpace = WhiteSpace.Normal; Body.Add(m);
                }
                var e = GearUi.El(); GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3); e.style.paddingLeft = e.style.paddingRight = 18;
                e.style.paddingTop = e.style.paddingBottom = 24; e.style.flexShrink = 0;
                var l = Lbl(VanSuc.CUT_MSG + " Chưa có Văn Sức Hoàn Mỹ Cấp 2 nào trong hành trang; Văn Sức này mở từ Khắc Bản Linh Hoạt Cấp 2 (tiệm Chiết Xung Xã của Lưu Thi Anh) ở thẻ " + TAB_KB + ".", F(13), Theme.TX3);
                l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; e.Add(l); Body.Add(e);
                return;
            }
            var cut = VanSuc.CutOf(VanSuc.Piece(cutMain.T).Detail); string pid = VanSuc.CutPlateId(cut);
            if (tall)
            {
                var lc = GearUi.El(); lc.style.height = S_TLIST; lc.style.flexShrink = 0; lc.style.marginBottom = 6;
                lc.Add(CutList(g, all, 0)); Body.Add(lc);
                var sv = Scroll(); sv.verticalScroller.style.width = 4; sv.style.minHeight = 0;
                sv.Add(CutInfo(g, cut, pid, cands));
                var gap = GearUi.El(); gap.style.height = 8; sv.Add(gap);
                var cw = GearUi.El(); cw.style.alignItems = Align.Center; cw.Add(CutCard(g, pid, 300)); sv.Add(cw);
                Body.Add(sv);
                AddCutFoot(g, Body, cut);
                return;
            }
            var row = Row(); row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
            float lw = Sheet ? S_LIST : D_KLIST, cwd = Sheet ? S_CARD : D_KCARD;
            var lcw = GearUi.El(); lcw.style.width = lw; lcw.style.flexShrink = 0; lcw.style.minHeight = 0;
            lcw.Add(CutList(g, all, Sheet ? 0 : D_H)); row.Add(lcw);
            var cc = GearUi.El(); cc.style.width = cwd + 8; cc.style.flexShrink = 0; cc.style.marginLeft = 8; cc.style.minHeight = 0;
            var cs = Sheet ? Scroll() : GearUi.ScrollMax(D_H); cs.verticalScroller.style.width = 4;
            cs.Add(CutCard(g, pid, cwd)); cc.Add(cs); row.Add(cc);
            var ac = GearUi.El(); ac.style.flexGrow = 1; ac.style.flexShrink = 1; ac.style.flexBasis = 0; ac.style.minWidth = 0; ac.style.marginLeft = 8; ac.style.minHeight = 0;
            var asv = Sheet ? Scroll() : GearUi.ScrollMax(D_H - 60); asv.verticalScroller.style.width = 4;
            asv.Add(CutInfo(g, cut, pid, cands)); ac.Add(asv);
            AddCutFoot(g, ac, cut);
            row.Add(ac);
            Body.Add(row);
        }

        /// <summary>Danh sách Văn Sức Hoàn Mỹ cấp 2 gom theo ô (tiêu đề "Áo (4)"…); chạm một món để chọn làm món đầu</summary>
        ScrollView CutList(Game g, List<Item> all, float maxH)
        {
            var sv = maxH > 0 ? GearUi.ScrollMax(maxH) : Scroll(); sv.verticalScroller.style.width = 4;
            int last = -1;
            foreach (var it in all)
            {
                int d = VanSuc.Piece(it.T).Detail;
                if (d != last) { int n = 0; foreach (var x in all) if (VanSuc.Piece(x.T).Detail == d) n++; sv.Add(ListHead(PartTab(d) + " (" + Fmt.Num(n) + ")")); last = d; }
                var m = it;
                sv.Add(ItemRow(g, it, it == cutMain, false, () => { if (cutMain == m) return; cutMain = m; cutMats.Clear(); Msg = null; Note = null; Host.Refresh(); }));
            }
            return sv;
        }

        /// <summary>Thẻ món hàng của khắc bản sẽ nhận (tranh nhỏ lại ở dạng tờ)</summary>
        VisualElement CutCard(Game g, string pid, float w)
        {
            if (pid == null) return GearUi.El();
            GearUi.ArtScale = Sheet ? 0.4f : 1;
            try { return GearUi.GoodsCard(g, pid, w); }
            finally { GearUi.ArtScale = 1; }
        }

        /// <summary>Phần chọn: món đầu, số nguyên liệu, tỉ lệ, khắc bản nhận, cảnh báo mất món, món khóa; danh sách nguyên liệu cùng ô chọn tối đa ba món</summary>
        VisualElement CutInfo(Game g, VsCut cut, string pid, List<Item> cands)
        {
            var box = GearUi.El(); int n = cutMats.Count;
            box.Add(Head2(VanSuc.CUT_TITLE));
            box.Add(KV("Món đầu", Items.ItemName(cutMain) + " (" + PartTab(cut.Detail) + ")", Theme.QHex(cutMain.Q)));
            box.Add(KV("Nguyên liệu", "đã chọn " + Fmt.Num(n) + "/" + Fmt.Num(cut.Stuff) + ", mỗi món +" + Fmt.Num(cut.Add) + "%"));
            double rate = VanSuc.CutRate(cut, n);
            box.Add(KV("Tỉ lệ thành công", n > 0 ? Fmt.Num(rate) + "%" : "chưa chọn nguyên liệu", n > 0 ? RateCol(rate) : Theme.TX3));
            box.Add(KV("Nhận được", Fmt.Num(cut.Count) + " " + (ItemLooks.Goods(pid)?.Name ?? pid), Theme.AFF));
            if (n < cut.Stuff) box.Add(Note2(VanSuc.CUT_MSG, Theme.TX2));
            box.Add(Note2("Cả " + Fmt.Num(VanSuc.CutNeed(cut)) + " món đặt vào đều mất hẳn, kể cả cấp cường hóa của chúng.", Theme.BON));
            bool bind = cutMain.Bind == true; foreach (var x in cutMats) if (x.Bind == true) bind = true;
            if (bind) box.Add(Note2("Có món khóa: khắc bản nhận được sẽ bị khóa.", Theme.NG));
            var h = Lbl("Nguyên liệu cùng vị trí trong hành trang (" + Fmt.Num(cands.Count) + ")", F(11), Theme.Cur.Ac, true); h.style.marginTop = 8; h.style.marginBottom = 3; h.style.flexShrink = 0; box.Add(h);
            if (cands.Count == 0) box.Add(Note2("Chưa có Văn Sức Hoàn Mỹ Cấp 2 nào khác cùng vị trí " + PartTab(cut.Detail) + " trong hành trang (món đang mặc thì tháo ra trước)."));
            foreach (var x in cands)
            {
                var m = x; bool on = cutMats.Contains(x);
                box.Add(ItemRow(g, x, on, true, () =>
                {
                    Msg = null; Note = null;
                    if (cutMats.Contains(m)) cutMats.Remove(m);
                    else if (cutMats.Count >= cut.Stuff) Msg = "Chỉ cần " + Fmt.Num(cut.Stuff) + " món nguyên liệu cùng vị trí với món đầu.";
                    else cutMats.Add(m);
                    Host.Refresh();
                }));
            }
            return box;
        }

        /// <summary>Đáy cột: kết quả lần trước, lý do chưa chế được (đỏ, khi đã đủ món), nút Chế tạo</summary>
        void AddCutFoot(Game g, VisualElement col, VsCut cut)
        {
            var four = CutFour(); string why = g.VsCutWhy(four);
            if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
            {
                var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginTop = 6; m.style.whiteSpace = WhiteSpace.Normal; col.Add(m);
            }
            else if (why != null && g.Near(VanSuc.ROLE) && cutMats.Count >= cut.Stuff)
            {
                var w = Lbl(why, F(11), Theme.NG); w.style.flexShrink = 0; w.style.marginTop = 6; w.style.whiteSpace = WhiteSpace.Normal; col.Add(w);
            }
            var b = GearUi.BtnMain("Chế tạo", Act(() => DoCut(g)), F(13));
            b.style.height = Sheet ? S_ACT : S_ACT + 4; b.style.flexShrink = 0; b.style.marginTop = 6; b.style.marginLeft = b.style.marginRight = 0;
            GearUi.Disable(b, why == null);
            col.Add(b);
        }

        void DoCut(Game g)
        {
            var four = CutFour(); var cut = VanSuc.CutOf(VanSuc.Piece(cutMain?.T)?.Detail ?? 0); string pid = VanSuc.CutPlateId(cut);
            bool bind = false; foreach (var x in four) if (x.Bind == true) bind = true;
            var r = g.VsCut(four);
            if (r == "no") { Fail(g.VsCutWhy(four) ?? "Chưa chế được khắc bản."); return; }
            if (r == "ok") Note = "Chế tạo thành công: nhận được " + Fmt.Num(cut.Count) + " " + (ItemLooks.Goods(pid)?.Name ?? pid) + (bind ? " (khóa)" : "") + ", mở ở thẻ " + TAB_KB + ".";
            else Msg = "Chế khắc bản thất bại, mất " + Fmt.Num(cutMats.Count) + " món nguyên liệu.";
            cutMain = null; cutMats.Clear();
        }

        /* ---------- Thẻ Chiết Xung Xã (vòng F1, equip_shop 3079) ---------- */

        /// <summary>
        /// Ô điểm Phong Hoa đang có ở đầu thẻ Chiết Xung Xã (vòng A14b: tiệm không còn tốn linh thạch khóa; điểm Phong Hoa là điểm, không nằm
        /// trong Túi đồ nên hiện ở đây)
        /// </summary>
        VisualElement CoinChip(Game g)
        {
            var e = Row(); e.style.flexShrink = 0; GearUi.Bg(e, Theme.BG2); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 2);
            e.style.paddingLeft = 7; e.style.paddingRight = 7; e.style.paddingTop = e.style.paddingBottom = 2; e.style.marginLeft = 6;
            var nl = Lbl("Điểm Phong Hoa", F(11), Theme.TX3); nl.style.marginRight = 5; e.Add(nl);
            e.Add(Lbl(Fmt.Num(g.GoodsHave(VanSuc.PHONG_HOA, false)), F(12), "#7fc8d8", true));
            return e;
        }

        /// <summary>Tên ngắn của món nộp thêm trên dòng hàng (bỏ chữ "Thái Nhất" của hai quyển, "Đôn Hoàng" của bốn phụ liệu cho vừa dòng)</summary>
        static string CostShort(string id)
        {
            if (id == VanSuc.DONG_QUYEN) return "Đồng Quyển";
            if (id == VanSuc.THIET_QUYEN) return "Thiết Quyển";
            if (id == VanSuc.HUAN_CHUONG) return "Huân chương";
            string n = VanSuc.CostName(id);
            return n.StartsWith("Đôn Hoàng ") ? n.Substring("Đôn Hoàng ".Length) : n;
        }
        /// <summary>
        /// Giá của qty món d: các món nộp thêm (Thái Nhất quyển) rồi linh thạch khóa, ví dụ "120 Thiết Quyển, 36.000 linh thạch khóa"; full là
        /// tên đầy đủ của quyển, không thì tên ngắn và bỏ chữ linh thạch khóa (dòng hàng của danh sách)
        /// </summary>
        static string PriceText(ShopGood d, double qty, bool full)
        {
            string r = "";
            if (d.Cost != null) foreach (var (id, n) in d.Cost) r += (r.Length > 0 ? ", " : "") + Fmt.Num(n * qty) + " " + (full ? VanSuc.CostName(id) : CostShort(id));
            double ls = (d.Price ?? 0) * qty;
            if (ls > 0 || r.Length == 0) r += (r.Length > 0 ? ", " : "") + Fmt.Num(ls) + (full ? " linh thạch khóa" : "");
            return r;
        }

        /// <summary>Chữ mốc mở hàng của món d: "Danh vọng 2.000 (Bộc lộ tài năng)"; món không cần danh vọng ghi mức đầu</summary>
        static string FameText(ShopGood d) => d.Fame > 0 ? "Danh vọng " + Fmt.Num(d.Fame) + " (" + VanSuc.FameTierName(d.Fame) + ")" : "Không cần danh vọng";

        /// <summary>Thẻ Chiết Xung Xã: danh sách 15 khắc bản theo ô, thẻ món hàng đang chọn, phần mua (mức danh vọng, giá, số lượng) với nút Mua ở đáy</summary>
        void RenderShop(Game g, bool tall)
        {
            var shop = Shops.Of(VanSuc.SHOP); var goods = new List<ShopGood>(shop.Goods);
            if (shopSel == null || !goods.Exists(x => x.Id == shopSel)) shopSel = goods[0].Id;
            var d = goods.Find(x => x.Id == shopSel);
            if (tall)
            {
                var lc = GearUi.El(); lc.style.height = S_TLIST; lc.style.flexShrink = 0; lc.style.marginBottom = 6;
                lc.Add(ShopList(g, goods, 0)); Body.Add(lc);
                var sv = Scroll(); sv.verticalScroller.style.width = 4; sv.style.minHeight = 0;
                sv.Add(ShopInfo(g, shop, d));
                var gap = GearUi.El(); gap.style.height = 8; sv.Add(gap);
                var cw = GearUi.El(); cw.style.alignItems = Align.Center; cw.Add(CutCard(g, d.Id, 300)); sv.Add(cw);
                Body.Add(sv);
                AddShopFoot(g, Body, shop, d);
                return;
            }
            var row = Row(); row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
            float lw = Sheet ? S_LIST : D_KLIST, cwd = Sheet ? S_CARD : D_KCARD;
            var lcw = GearUi.El(); lcw.style.width = lw; lcw.style.flexShrink = 0; lcw.style.minHeight = 0;
            lcw.Add(ShopList(g, goods, Sheet ? 0 : D_H)); row.Add(lcw);
            var cc = GearUi.El(); cc.style.width = cwd + 8; cc.style.flexShrink = 0; cc.style.marginLeft = 8; cc.style.minHeight = 0;
            var cs = Sheet ? Scroll() : GearUi.ScrollMax(D_H); cs.verticalScroller.style.width = 4;
            cs.Add(CutCard(g, d.Id, cwd)); cc.Add(cs); row.Add(cc);
            var ac = GearUi.El(); ac.style.flexGrow = 1; ac.style.flexShrink = 1; ac.style.flexBasis = 0; ac.style.minWidth = 0; ac.style.marginLeft = 8; ac.style.minHeight = 0;
            var asv = Sheet ? Scroll() : GearUi.ScrollMax(D_H - 60); asv.verticalScroller.style.width = 4;
            asv.Add(ShopInfo(g, shop, d)); ac.Add(asv);
            AddShopFoot(g, ac, shop, d);
            row.Add(ac);
            Body.Add(row);
        }

        /// <summary>Danh sách hàng gom theo ô (tiêu đề "Đầu", "Áo"… kèm mốc mở hàng); chạm một món để chọn</summary>
        ScrollView ShopList(Game g, List<ShopGood> goods, float maxH)
        {
            var sv = maxH > 0 ? GearUi.ScrollMax(maxH) : Scroll(); sv.verticalScroller.style.width = 4;
            string last = null;
            foreach (var d in goods)
            {
                string tb = VanSuc.ShopTab(d.Id);
                if (tb != last) { sv.Add(ListHead(tb + (d.Fame > 0 ? " · danh vọng " + Fmt.Num(d.Fame) : ""))); last = tb; }
                var x = d.Id;
                sv.Add(GoodsRow(g, d, d.Id == shopSel, () => { if (shopSel == x) return; shopSel = x; shopQty = 1; Msg = null; Note = null; Host.Refresh(); }));
            }
            return sv;
        }

        /// <summary>Một dòng hàng: icon trong viền màu phẩm chất của thẻ, tên, dòng phụ giá và số đang có, hoặc mốc danh vọng (đỏ) khi chưa mở bán</summary>
        Button GoodsRow(Game g, ShopGood d, bool on, System.Action click)
        {
            var look = ItemLooks.Goods(d.Id); int q = look?.Quality ?? 1; string qh = Theme.QHex(q); float ic = Sheet ? 34 : 38;
            bool lockd = VanSuc.FameLocked(g.CxxFame, d);
            var b = new Button(click) { text = "" };
            b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = 0; b.style.marginBottom = 3;
            b.style.paddingLeft = b.style.paddingRight = 4; b.style.paddingTop = b.style.paddingBottom = 3;
            b.style.backgroundColor = Theme.Mix(on ? Theme.BG3 : Theme.BG2, qh, on ? 0.16f : 0.05f);
            GearUi.Bd(b, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE), on ? 2 : 1); Radius(b, 3);
            var box = GearUi.El(); box.style.width = box.style.height = ic; box.style.flexShrink = 0; box.style.marginRight = 6;
            box.style.backgroundColor = Theme.Mix(Theme.BG2, qh, 0.12f); GearUi.Bd(box, Theme.QCol(q, 0.75f)); Radius(box, 2);
            var art = GearUi.GoodsArt(d.Id, true, 2); if (art != null) box.Add(art);
            if (lockd) box.style.opacity = 0.55f;
            b.Add(box);
            var tx = GearUi.El(); tx.style.flexGrow = 1; tx.style.flexShrink = 1; tx.style.minWidth = 0;
            var nm = Lbl(look?.Name ?? d.Id, F(12), qh, true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; tx.Add(nm);
            double have = g.VsHave(d.Id);
            string sub = lockd ? FameText(d) : PriceText(d, 1, false) + (have > 0 ? " · có " + Fmt.Num(have) : "");
            var sl = Lbl(sub, F(10), lockd ? Theme.NG : Theme.TX3); sl.style.whiteSpace = WhiteSpace.NoWrap; sl.style.overflow = Overflow.Hidden; tx.Add(sl);
            b.Add(tx);
            return b;
        }

        /// <summary>Phần mua: mức danh vọng Chiết Xung Xã đang có và mốc kế, mốc mở hàng, giá, số đang có, chọn số lượng, tổng tiền</summary>
        VisualElement ShopInfo(Game g, ShopDef shop, ShopGood d)
        {
            var box = GearUi.El(); var c = g.C; var look = ItemLooks.Goods(d.Id);
            box.Add(Head2("Danh vọng Chiết Xung Xã"));
            double cxx = g.CxxFame, fame = System.Math.Floor(cxx), next = VanSuc.FameNext(cxx);
            box.Add(KV("Hiện có", Fmt.Num(fame) + " (" + VanSuc.FameTierName(cxx) + ")", Theme.BON));
            box.Add(KV("Mức kế", double.IsNaN(next) ? "đã ở mức cao nhất" : Fmt.Num(next) + " (" + VanSuc.FameTierName(next) + ")"));
            var h = Head2(look?.Name ?? d.Id); h.style.marginTop = 8; box.Add(h);
            bool lockd = VanSuc.FameLocked(cxx, d);
            box.Add(KV("Mở bán", FameText(d), lockd ? Theme.NG : Theme.OK));
            box.Add(KV("Giá", PriceText(d, 1, true)));
            // Nơi nhận phụ liệu trong game (VanSuc.SideFrom); phụ liệu chưa có nguồn thì nói rõ
            var side = VanSuc.ShopSide(d.Id);
            if (side.Id != null) box.Add(KV("Phụ liệu", VanSuc.CostName(side.Id) + ". " + VanSuc.SideFrom(side.Id), Theme.TX3));
            double free = g.GoodsHave(d.Id, false), lk = g.GoodsHave(d.Id, true);
            box.Add(KV("Đang có", Fmt.Num(free + lk) + (lk > 0 ? " (khóa " + Fmt.Num(lk) + ")" : "")));
            if (!lockd)
            {
                // Chọn số lượng: −, số, + (tối đa Shops.BUY_MAX như bảng cửa hàng)
                var r = Row(); r.style.flexShrink = 0; r.style.marginTop = 4; r.style.marginBottom = 4; r.style.alignItems = Align.Center;
                var kl = Lbl("Số lượng", F(12), Theme.TX3); kl.style.width = Sheet ? 104 : 118; kl.style.flexShrink = 0; r.Add(kl);
                float bh = Sheet ? 26 : 30;
                var mn = GearUi.BtnSub("−", () => { shopQty = Mathf.Max(1, shopQty - 1); Msg = null; Note = null; Host.Refresh(); }, F(13)); mn.style.width = mn.style.height = bh; mn.style.marginLeft = 0; GearUi.Disable(mn, shopQty > 1); r.Add(mn);
                var nv = Lbl(Fmt.Num(shopQty), F(14), Theme.TX1, true); nv.style.minWidth = 34; nv.style.unityTextAlign = TextAnchor.MiddleCenter; r.Add(nv);
                var pl = GearUi.BtnSub("+", () => { shopQty = Mathf.Min((int)Shops.BUY_MAX, shopQty + 1); Msg = null; Note = null; Host.Refresh(); }, F(13)); pl.style.width = pl.style.height = bh; GearUi.Disable(pl, shopQty < Shops.BUY_MAX); r.Add(pl);
                box.Add(r);
                // Tổng từng thứ phải nộp cho số lượng đã chọn: quyển, phụ liệu (đang có, phần khóa nộp trước), rồi linh thạch khóa nếu có
                if (d.Cost != null)
                    foreach (var (id, n) in d.Cost)
                    {
                        double need = n * shopQty, lq = g.GoodsHave(id, true), fq = g.GoodsHave(id, false);
                        box.Add(KV(CostShort(id), "cần " + Fmt.Num(need) + ", đang có " + Fmt.Num(lq + fq) + (lq > 0 ? " (khóa " + Fmt.Num(lq) + ")" : ""), need > lq + fq ? Theme.NG : Theme.TX1));
                    }
                double total = shopQty * (d.Price ?? 0);
                if (total > 0) box.Add(KV("Linh thạch khóa", "cần " + Fmt.Num(total) + ", đang có " + Fmt.Num(g.ShopBalance(shop.Id)), total > g.ShopBalance(shop.Id) ? Theme.NG : Theme.TX1));
            }
            box.Add(Note2("Món mua ở Chiết Xung Xã bị khóa. Khắc Bản Vỡ mở bằng nút Dùng trong Túi đồ, Khắc Bản Linh Hoạt mở ở thẻ " + TAB_KB + "."));
            box.Add(Note2("Giá đúng tiệm Chiết Xung Xã của server, món khóa nộp trước món thường. Lật bài ở Kiếm Đãng Yến Vân ra Thái Nhất Đồng Quyển, Huân chương anh hùng, Thiết Tinh cấp 2 (lá miễn phí) và Thiết Quyển (lá trả phí); mỗi ải qua được thêm 4 danh vọng Chiết Xung Xã."));
            return box;
        }

        List<KeyValuePair<string, double>> ShopCart(ShopGood d) => new List<KeyValuePair<string, double>> { new KeyValuePair<string, double>(d.Id, shopQty) };

        /// <summary>Đáy cột mua: kết quả lần mua trước, lý do chưa mua được (đỏ), nút Mua</summary>
        void AddShopFoot(Game g, VisualElement col, ShopDef shop, ShopGood d)
        {
            string why = g.BuyGoodsWhy(shop.Id, ShopCart(d));
            if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
            {
                var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginTop = 6; m.style.whiteSpace = WhiteSpace.Normal; col.Add(m);
            }
            else if (why != null && g.Near(VanSuc.ROLE))
            {
                var w = Lbl(why, F(11), Theme.NG); w.style.flexShrink = 0; w.style.marginTop = 6; w.style.whiteSpace = WhiteSpace.Normal; col.Add(w);
            }
            var b = GearUi.BtnMain("Mua", Act(() => DoBuy(g, shop, d)), F(13));
            b.style.height = Sheet ? S_ACT : S_ACT + 4; b.style.flexShrink = 0; b.style.marginTop = 6; b.style.marginLeft = b.style.marginRight = 0;
            GearUi.Disable(b, why == null);
            col.Add(b);
        }

        void DoBuy(Game g, ShopDef shop, ShopGood d)
        {
            var cart = ShopCart(d); string why = g.BuyGoodsWhy(shop.Id, cart);
            if (why != null) { Fail(why); return; }
            if (!g.BuyGoods(shop.Id, cart)) { Fail("Chưa mua được lúc này."); return; }
            Note = "Đã mua " + Fmt.Num(shopQty) + " " + (ItemLooks.Goods(d.Id)?.Name ?? d.Id) + ", hết " + PriceText(d, shopQty, true) + ". Món mua ra bị khóa.";
            shopQty = 1;
        }

        /* ---------- Thẻ Tách Văn Sức (vòng F2, equip_recycle.txt nhóm "Hoa văn") ---------- */

        /// <summary>Văn Sức cấp 1, 2 trong hành trang (tách được), theo thứ tự túi</summary>
        static List<Item> TachOwned(Game g)
        {
            var r = new List<Item>(); foreach (var it in g.C.Bag) if (VanSuc.RecycleOk(it)) r.Add(it);
            return r;
        }

        /// <summary>Thẻ Tách Văn Sức: nhắc đứng gần Chủ tiệm vũ khí, danh sách Văn Sức cấp 1, 2 trong hành trang, thẻ đồ, phần hoàn trả với nút Tách trang bị</summary>
        void RenderTach(Game g, bool tall)
        {
            if (!g.Near(VanSuc.RECYCLE_ROLE))
            {
                var r = Row(true); r.style.flexShrink = 0; r.style.marginBottom = 4;
                r.Add(Lbl("Đang đứng xa Chủ tiệm vũ khí, lại gần mới tách Văn Sức được.", F(12), Theme.NG));
                var sm = World.NpcOfRole(g.Map?.Def?.Id, VanSuc.RECYCLE_ROLE);
                if (sm != null) { var id = sm.Id; r.Add(GearUi.BtnSub("Đi tới", () => g.GoNpc(id), F(12))); }
                Body.Add(r);
            }
            var all = TachOwned(g);
            if (tachSel != null && !all.Contains(tachSel)) { tachSel = null; tachArmed = false; }
            if (tachSel == null && all.Count > 0) tachSel = all[0];
            if (all.Count == 0)
            {
                if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
                {
                    var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginBottom = 6; m.style.whiteSpace = WhiteSpace.Normal; Body.Add(m);
                }
                var e = GearUi.El(); GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3); e.style.paddingLeft = e.style.paddingRight = 18;
                e.style.paddingTop = e.style.paddingBottom = 24; e.style.flexShrink = 0;
                var l = Lbl("Chưa có Văn Sức cấp 1, cấp 2 nào trong hành trang. Món đang mặc thì tháo ra trước; Văn Sức từ cấp 3 không tách được.", F(13), Theme.TX3);
                l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; e.Add(l); Body.Add(e);
                return;
            }
            if (tall)
            {
                var lc = GearUi.El(); lc.style.height = S_TLIST; lc.style.flexShrink = 0; lc.style.marginBottom = 6;
                lc.Add(TachList(g, all, 0)); Body.Add(lc);
                var sv = Scroll(); sv.verticalScroller.style.width = 4; sv.style.minHeight = 0;
                sv.Add(TachInfo(g, tachSel));
                var gap = GearUi.El(); gap.style.height = 8; sv.Add(gap);
                var cw = GearUi.El(); cw.style.alignItems = Align.Center; cw.Add(ItemCard(g, tachSel, 300)); sv.Add(cw);
                Body.Add(sv);
                AddTachFoot(g, Body);
                return;
            }
            var row = Row(); row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
            float lw = Sheet ? S_LIST : D_LIST, cwd = Sheet ? S_CARD : D_CARD;
            var lcw = GearUi.El(); lcw.style.width = lw; lcw.style.flexShrink = 0; lcw.style.minHeight = 0;
            lcw.Add(TachList(g, all, Sheet ? 0 : D_H)); row.Add(lcw);
            var cc = GearUi.El(); cc.style.width = cwd + 8; cc.style.flexShrink = 0; cc.style.marginLeft = 8; cc.style.minHeight = 0;
            var cs = Sheet ? Scroll() : GearUi.ScrollMax(D_H); cs.verticalScroller.style.width = 4;
            cs.Add(ItemCard(g, tachSel, cwd)); cc.Add(cs); row.Add(cc);
            var ac = GearUi.El(); ac.style.flexGrow = 1; ac.style.flexShrink = 1; ac.style.flexBasis = 0; ac.style.minWidth = 0; ac.style.marginLeft = 8; ac.style.minHeight = 0;
            var asv = Sheet ? Scroll() : GearUi.ScrollMax(D_H - 60); asv.verticalScroller.style.width = 4;
            asv.Add(TachInfo(g, tachSel)); ac.Add(asv);
            AddTachFoot(g, ac);
            row.Add(ac);
            Body.Add(row);
        }

        ScrollView TachList(Game g, List<Item> all, float maxH)
        {
            var sv = maxH > 0 ? GearUi.ScrollMax(maxH) : Scroll(); sv.verticalScroller.style.width = 4;
            sv.Add(ListHead("Văn Sức cấp 1, 2 trong hành trang (" + Fmt.Num(all.Count) + ")"));
            foreach (var it in all) { var x = it; sv.Add(ItemRow(g, it, it == tachSel, false, () => { if (tachSel == x) return; tachSel = x; tachArmed = false; Msg = null; Note = null; Host.Refresh(); })); }
            return sv;
        }

        /// <summary>Thẻ đồ của món it (tranh nhỏ lại ở dạng tờ)</summary>
        VisualElement ItemCard(Game g, Item it, float w)
        {
            if (it == null) return GearUi.El();
            GearUi.ArtScale = Sheet ? 0.4f : 1;
            try { return GearUi.Card(g, it, "Trong hành trang", false, false, null, null, w); }
            finally { GearUi.ArtScale = 1; }
        }

        /// <summary>Chữ phần hoàn trả của lần tách ở cấp cường hóa plus</summary>
        static string BackText(double plus)
        {
            var b = VanSuc.RecycleBack(plus); string s = "";
            if (b.LuuKim > 0) s += Fmt.Num(b.LuuKim) + " " + (ItemLooks.Goods(VanSuc.LUU_KIM)?.Name ?? "Lưu Kim");
            if (b.ThienVan > 0) s += (s.Length > 0 ? ", " : "") + Fmt.Num(b.ThienVan) + " " + (ItemLooks.Goods(VanSuc.THIEN_VAN)?.Name ?? "Thiên Văn Thạch");
            return s.Length > 0 ? s + " (khóa)" : "không có gì";
        }

        /// <summary>Phần tách: cấp cường hóa, sản vật tách trang bị theo bảng hoàn trả, lời nhắc món bị tiêu hủy, bảng hoàn trả rút gọn</summary>
        VisualElement TachInfo(Game g, Item it)
        {
            var box = GearUi.El();
            box.Add(Head2(VanSuc.RECYCLE_TITLE + " " + Items.ItemName(it)));
            box.Add(KV("Cấp cường hóa", "+" + Fmt.Num(it.Plus)));
            box.Add(KV("Sản vật tách", BackText(it.Plus), VanSuc.RecycleBack(it.Plus).LuuKim > 0 ? Theme.AFF : Theme.TX3));
            box.Add(Note2("Trang bị này sẽ bị tiêu hủy, mọi dòng thuộc tính và cấp cường hóa mất theo. Không tốn tiền.", Theme.BON));
            if (it.Plus <= 0) box.Add(Note2("Văn Sức +0 tách ra không nhận được gì.", Theme.NG));
            var h = Lbl("Hoàn trả theo cấp cường hóa", F(11), Theme.Cur.Ac, true); h.style.marginTop = 8; h.style.marginBottom = 3; h.style.flexShrink = 0; box.Add(h);
            foreach (int k in new[] { 1, 4, 7, 10, 12, 13, 15 }) box.Add(KV("+" + Fmt.Num(k), BackText(k), k == (int)it.Plus ? Theme.BON : Theme.TX2));
            return box;
        }

        /// <summary>Đáy cột tách: kết quả, lý do chưa tách được (đỏ), nút Tách trang bị (bấm lần đầu hỏi lại, lần thứ hai mới tách)</summary>
        void AddTachFoot(Game g, VisualElement col)
        {
            var it = tachSel; string why = g.VsRecycleWhy(it);
            if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
            {
                var m = Lbl(Msg ?? Note, F(12), Msg != null ? Theme.NG : Theme.OK, true); m.style.flexShrink = 0; m.style.marginTop = 6; m.style.whiteSpace = WhiteSpace.Normal; col.Add(m);
            }
            else if (why != null && g.Near(VanSuc.RECYCLE_ROLE))
            {
                var w = Lbl(why, F(11), Theme.NG); w.style.flexShrink = 0; w.style.marginTop = 6; w.style.whiteSpace = WhiteSpace.Normal; col.Add(w);
            }
            var b = GearUi.BtnMain(tachArmed ? "Bấm lần nữa: tách" : VanSuc.RECYCLE_TITLE, Act(() => DoTach(g)), F(13));
            b.style.height = Sheet ? S_ACT : S_ACT + 4; b.style.flexShrink = 0; b.style.marginTop = 6; b.style.marginLeft = b.style.marginRight = 0;
            GearUi.Disable(b, why == null);
            col.Add(b);
        }

        void DoTach(Game g)
        {
            var it = tachSel; if (it == null) return;
            string why = g.VsRecycleWhy(it); if (why != null) { tachArmed = false; Fail(why); return; }
            // NeedCfm của server: lần bấm đầu hiện lời hỏi lại (LOC_EQUIP_RECYCLE_MSG), lần thứ hai mới tách
            if (VanSuc.RECYCLE.Confirm && !tachArmed) { tachArmed = true; Msg = string.Format(VanSuc.RECYCLE_ASK, "[" + Items.ItemName(it) + "]"); return; }
            tachArmed = false; string name = Items.ItemName(it), back = BackText(it.Plus); bool any = VanSuc.RecycleBack(it.Plus).LuuKim > 0;
            if (!g.VsRecycle(it)) { Fail(g.VsRecycleWhy(it) ?? "Chưa tách được món này."); return; }
            Note = "[" + name + "] đã bị tách" + (any ? ", nhận được " + back + "." : ", không nhận được gì.");
            tachSel = null;
        }
    }
}
