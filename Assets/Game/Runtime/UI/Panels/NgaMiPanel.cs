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
    /// Tab Nga Mi cạnh Nhân vật, Túi đồ (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): nhân vật Nga Mi Phật gia đi kèm (Game.NgaMi.cs).
    /// Chưa có Nga Mi thì ô đặt tên; có rồi thì lực chiến, chín ô đồ quanh chân dung 3D (cột trái vũ khí, mão, áo, hạ y, giày; cột phải hai
    /// trang sức, áo choàng, huy chương), cấp, kinh nghiệm, rồi các tab Tiềm năng, Thuộc tính, Buff (buff nút Nga Mi Phật gia sẽ đặt lên nhân
    /// vật chính, tính theo đồ, tiềm năng, cấp chiêu của Nga Mi), Danh vọng (của nhân vật chính). Chạm ô đồ đang mặc thì thẻ đồ có nút Tháo ra;
    /// chạm ô thì hiện các món trong Túi đồ hợp ô đó, chạm món thì thẻ đồ có nút Mặc cho Nga Mi. Máy tính mở kèm Túi đồ bên phải; tờ (điện
    /// thoại) là tab thứ ba của nhóm Nhân vật | Túi đồ | Nga Mi, màn ngang chia hai cột. Không dựng lại theo mọi lần g.Rev đổi, để ô đặt tên
    /// không mất chữ đang gõ: Frame so dấu dữ liệu của Nga Mi (Sig) rồi mới dựng lại
    /// </summary>
    public sealed class NgaMiPanel : GearPanelBase
    {
        public override string Id => "ngami";
        public override string Title => "Nga Mi";
        public override bool InMenu => false;
        public override float Width => 540;
        public override string Companion => "bag";
        public override bool Themed => true;
        public override bool Dense => true;
        public override bool RenderOnRev => false;
        /// <summary>Máy tính: như bảng Nhân vật, sát lề trái và cao bằng Túi đồ</summary>
        public override bool Edges => true;
        public override float FrameH => BagPanel.PairH(Host);
        /// <summary>Tờ: cùng cỡ với bảng Nhân vật để chuyển tab không nhảy khung</summary>
        public override Vector2 SheetBox => Tall ? new Vector2(0, 1060) : new Vector2(980, 540);
        /// <summary>Nhóm tab của tờ: Nhân vật | Túi đồ | Nga Mi (PanelHost.OpenSheet); bảng Nhân vật, Túi đồ khai cùng nhóm</summary>
        public static readonly string[] GROUP = { "char", "bag", "ngami" };
        public override string[] SheetGroup => GROUP;
        public override bool InGroup(Game g) => g.NmShown;

        /// <summary>Ô trang bị, khoảng dưới ô cho tên ô (như bảng Nhân vật máy tính); tờ ngang (cao 540) nhỏ hơn để khối nhân vật vừa một màn</summary>
        float SLOT => Wide ? 52 : 60;
        float ROW_GAP => Wide ? 16 : 18;
        /// <summary>Tờ màn ngang: hai cột, khối nhân vật bên trái, các tab bên phải</summary>
        bool Wide => Sheet && !Tall;
        static readonly string[] LEFT = { "weapon", "helm", "armor", "pants", "foot" }, RIGHT = { "ring", "pendant", "cape", "badge" };
        /// <summary>Tab đang mở: "attr" Tiềm năng, "stat" Thuộc tính, "buff" Buff, "pts" Danh vọng</summary>
        static string tab = "attr";
        /// <summary>Ô đang chọn (thẻ món đang mặc, hay danh sách món trong Túi đồ hợp ô); món trong Túi đồ đang xem</summary>
        string sel; Item pick;
        /// <summary>Chữ đang gõ ở ô đặt tên (giữ qua các lần dựng lại)</summary>
        string draft = "";
        double rev = -1, sig = double.NaN;
        Look look; string lookKey;

        Portrait3D Pv => App != null && App.View != null ? App.View.NmPortrait : null;
        /// <summary>Chỉ để chụp soi (DevShot "ngami+", "ngami_buff", "ngami_stat"): mở bảng là chọn sẵn ô này, mở sẵn tab này</summary>
        public static string DevSel, DevTab;

        public override void OnOpen(Game g)
        {
            base.OnOpen(g); sel = DevSel; pick = null; rev = g.Rev; sig = Sig(g); DevSel = null;
            if (DevTab != null) { tab = DevTab; DevTab = null; }
            // Chân dung nhân vật chính cùng chỗ đặt, cùng layer: tắt trước rồi mới bật của Nga Mi
            App?.View?.Portrait?.Show(false);
            if (g.NmChar != null) Pv?.Show(true);
        }
        public override void OnClose() => App?.View?.NmPortraitBuilt?.Show(false);

        public override void Frame(Game g)
        {
            var nm = g.NmChar;
            if (nm != null) { var pv = Pv; if (pv != null) { pv.Show(true); pv.Draw(nm, LookOf(nm), Time.unscaledDeltaTime); } }
            if (g.Rev == rev) return; rev = g.Rev;
            double s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        /// <summary>Ngoại hình của Nga Mi theo đồ đang mặc; dựng lại khi đồ đổi</summary>
        Look LookOf(Char nm)
        {
            string key = nm.Lvl + ":"; foreach (var s in NgaMi.SLOTS) key += (nm.Equip[s]?.Id ?? 0) + ",";
            if (look == null || key != lookKey) { look = Chars.LookOf(nm); lookKey = key; }
            return look;
        }

        /// <summary>
        /// Dấu dữ liệu tab hiển thị: có Nga Mi chưa, cấp, kinh nghiệm, điểm tiềm năng, tiềm năng, cấp chiêu, đồ của Nga Mi; Túi đồ, tiền, danh vọng,
        /// cấp nhân vật chính; buff Nga Mi trên người. Chưa có Nga Mi thì chỉ đổi khi tab hiện, ẩn (ô đặt tên không bị dựng lại khi đang gõ)
        /// </summary>
        static double Sig(Game g)
        {
            var nm = g.NmChar; if (nm == null) return g.NmShown ? -1 : -2;
            double s = nm.Lvl * 1e6 + nm.Xp * 1e-3 + nm.AttrPts * 977 + g.C.Lvl * 7919 + g.C.Fame * 3 + g.C.Money * 1e-7 + g.C.Bag.Count * 131;
            foreach (var it in g.C.Bag) s += it.Id * 0.013;
            foreach (var k in Attrs.ATTR_IDS) s += nm.Attr[k] * (k.Length + 17);
            foreach (var kv in nm.Skills) s += kv.Value * (kv.Key.Length * 31 + kv.Key[kv.Key.Length - 1]);
            foreach (var sl in NgaMi.SLOTS) { var it = nm.Equip[sl]; if (it != null) s += it.Id * 1.7 + it.Plus * 13; }
            foreach (var b in g.Player.Buffs) if (b.Src == NgaMi.SRC) s += 0.5;
            return s;
        }

        public override void Render(Game g)
        {
            var nm = g.NmChar; Theme.Use(g.C.Sect);
            if (!Sheet) Body.Add(DeskTabs());
            if (nm == null) { Create(g); return; }
            if (sel != null && System.Array.IndexOf(NgaMi.SLOTS, sel) < 0) sel = null;
            if (pick != null && !g.C.Bag.Contains(pick)) pick = null;
            GearUi.Who = nm;
            try
            {
                bool two = Wide;
                var wrap = two ? Row() : GearUi.El(); wrap.style.alignItems = Align.FlexStart;
                var hero = GearUi.El(); if (two) { hero.style.width = 450; hero.style.flexShrink = 0; hero.style.marginRight = 14; }
                Hero(g, nm, hero); wrap.Add(hero);
                var side = GearUi.El(); side.style.flexGrow = 1; side.style.flexShrink = 1; if (!two) side.style.marginTop = 8;
                Side(g, nm, side); wrap.Add(side);
                Body.Add(wrap);
            }
            finally { GearUi.Who = null; }
            AddMsg();
        }

        /// <summary>Máy tính: hàng tab như bảng Nhân vật (Trang bị, Tin tức ở bảng Nhân vật; Nga Mi đang mở)</summary>
        VisualElement DeskTabs()
        {
            var tabs = Row(); tabs.style.marginBottom = 6;
            tabs.Add(GearUi.Tab("Trang bị", false, () => Host.Open("char")));
            tabs.Add(GearUi.Tab("Nga Mi", true, () => { }));
            return tabs;
        }

        /// <summary>Chưa có Nga Mi: lời giới thiệu, ô đặt tên, nút tạo</summary>
        void Create(Game g)
        {
            var box = GearUi.El(); GearUi.Bg(box, Theme.BG1, 0.9f); GearUi.Bd(box, Theme.Col(Theme.LINE)); Radius(box, 3); box.style.paddingLeft = box.style.paddingRight = 14; box.style.paddingTop = box.style.paddingBottom = 12;
            box.Add(GearUi.SecHead("Nga Mi Phật gia đi kèm"));
            var t = Lbl("Nga Mi Phật gia đi kèm nhân vật chính, không ra trận. Nga Mi bắt đầu ở cấp 10, đã bái sư, cầm kiếm nhập môn. Mọi kinh nghiệm nhân vật chính nhận, Nga Mi cũng nhận đúng số đó, nhưng không vượt cấp nhân vật chính. Đồ lấy từ Túi đồ, chiêu học bằng kinh nghiệm của Nga Mi và tiền chung, danh vọng tính của nhân vật chính. Nút Nga Mi Phật gia cạnh nút chế độ PK đặt các chiêu tăng sức Nga Mi đã học lên nhân vật chính.", 13, Theme.TX2);
            t.style.whiteSpace = WhiteSpace.Normal; t.style.marginBottom = 10; box.Add(t);
            if (!g.NmCanCreate) { box.Add(Lbl(g.NmBuffWhy() ?? "Chưa tạo được Nga Mi.", 13, Theme.NG)); Body.Add(box); AddMsg(); return; }
            box.Add(Lbl("Đặt tên cho Nga Mi", 12, Theme.TX3));
            var f = new TextField { maxLength = NgaMi.NAME_MAX, value = draft }; f.style.marginTop = 4; f.style.marginBottom = 8; f.style.maxWidth = 320; f.style.marginLeft = 0;
            // Ô chữ mặc định của UI Toolkit trong suốt trên nền tối: nền, viền, chữ theo token như ô chat (HudChat)
            var input = f.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                GearUi.Bg(input, Theme.BG2, 1); GearUi.Bd(input, Theme.Col(Theme.Cur.Ac, 0.6f)); Radius(input, 3);
                input.style.color = Theme.Col(Theme.TX1); input.style.fontSize = 16; input.style.height = 36; input.style.paddingLeft = 8;
            }
            f.RegisterValueChangedCallback(e => draft = e.newValue ?? "");
            box.Add(f);
            var b = GearUi.BtnMain("Tạo Nga Mi", Act(() => { var why = g.NmCreate(draft); if (why != null) Fail(why); else { Note = "Nga Mi " + g.NmChar.Name + " đã bái sư Nga Mi, theo nhánh Phật Gia."; draft = ""; Pv?.Show(true); } }));
            b.style.alignSelf = Align.FlexStart; b.style.minWidth = 160; box.Add(b);
            Body.Add(box); AddMsg();
        }

        /// <summary>Khối nhân vật: lực chiến, chín ô quanh chân dung, phái và cấp, kinh nghiệm</summary>
        void Hero(Game g, Char nm, VisualElement col)
        {
            var pw = GearUi.El(); pw.style.alignItems = Align.Center; pw.style.marginBottom = 6;
            var pn = Lbl(Fmt.Num(g.NmPower()), Wide ? 24 : 30, Theme.TX1, true); pn.style.unityTextAlign = TextAnchor.MiddleCenter; pw.Add(pn);
            pw.Add(GearUi.Cap("Lực chiến Nga Mi", Theme.TX3, 11, 3));
            col.Add(pw);

            var mid = Row(); mid.style.alignItems = Align.FlexStart; mid.style.justifyContent = Justify.SpaceBetween;
            mid.Add(SlotCol(g, nm, LEFT)); mid.Add(Portrait(nm)); mid.Add(SlotCol(g, nm, RIGHT));
            col.Add(mid);

            var info = Row(true); info.style.justifyContent = Justify.SpaceBetween; info.style.marginTop = 8;
            info.Add(Lbl($"Nga Mi Phật Gia · cấp {Fmt.Num(nm.Lvl)}" + (nm.Lvl >= World.LEVEL_MAX ? " (tối đa)" : ""), 14, Theme.TX1, true));
            var wl = Lbl("Vũ khí dùng được: kiếm", 12, Theme.TX3); wl.style.marginLeft = 10; info.Add(wl);
            col.Add(info);

            double need = World.XpNeed(nm.Lvl, nm.Rebirth);
            var xr = Row(); xr.style.marginTop = 6;
            var xl = Lbl("Kinh nghiệm", 11, Theme.TX3); xl.style.width = 78; xr.Add(xl);
            xr.Add(GearUi.Bar(nm.Lvl >= World.LEVEL_MAX ? 1 : (float)(need > 0 ? nm.Xp / need : 0), Theme.Col(Theme.Cur.Ac2), 5));
            var xv = Lbl(nm.Lvl >= World.LEVEL_MAX ? "  đã đầy" : $"  {Fmt.Short(nm.Xp)} / {Fmt.Short(need)}", 11, Theme.TX2); xv.style.flexShrink = 0; xr.Add(xv);
            col.Add(xr);
            if (nm.Lvl >= g.C.Lvl && nm.Lvl < World.LEVEL_MAX)
            {
                var cap = Lbl("Nga Mi đã bằng cấp nhân vật chính: kinh nghiệm tích tới đầy thanh rồi chờ nhân vật chính lên cấp.", 11, Theme.TX3);
                cap.style.whiteSpace = WhiteSpace.Normal; cap.style.marginTop = 3; col.Add(cap);
            }
            if (!Wide) { var a = Acts(g); a.style.marginTop = 8; col.Add(a); }
        }

        /// <summary>
        /// Ba nút: mở tab Võ công của Nga Mi, cửa hàng sư môn Nga Mi Phật gia của Sứ giả môn phái gần nhất (xem ở đâu cũng được, mua thì phải
        /// đứng gần Sứ giả), nhận buff ngay (như nút Nga Mi Phật gia trên HUD)
        /// </summary>
        VisualElement Acts(Game g)
        {
            var acts = Row(true); acts.style.flexWrap = Wrap.Wrap;
            acts.Add(GearUi.BtnSub("Võ công (Nga Mi buff)", () => SkillsPanel.OpenNm(Host)));
            var sm = GearUi.BtnSub("Cửa hàng sư môn", Act(() =>
            {
                // Nhân vật chính đã là Nga Mi Phật gia thì cửa hàng sư môn của chính mình đã bày đủ đồ đó
                var id = g.NmEnvoy(); bool nmShop = id != null && g.NmShopOf(id) != null;
                if (id == null || (!nmShop && g.ShopOf(id) == null)) { Fail("Chưa mở được cửa hàng sư môn Nga Mi Phật gia."); return; }
                NpcShopPanel.NpcId = id; NpcShopPanel.Nm = nmShop; App?.Hud?.OpenShop("shop-npc");
            }));
            sm.style.marginLeft = 6; acts.Add(sm);
            var bf = GearUi.BtnMain("Nga Mi buff", Act(() => { var why = g.NgaMiBuff(); if (why != null) Fail(why); else Note = "Đã nhận buff của Nga Mi."; }));
            bf.style.marginLeft = 6; if (g.NmBuffWhy() != null) { bf.SetEnabled(false); bf.style.opacity = 0.5f; }
            acts.Add(bf);
            return acts;
        }

        VisualElement SlotCol(Game g, Char nm, string[] keys)
        {
            var col = GearUi.El(); col.style.width = SLOT + 4; col.style.alignItems = Align.Center; col.style.flexShrink = 0;
            foreach (var k in keys)
            {
                var it = nm.Equip[k]; var key = k;
                col.Add(GearUi.SlotCell(g, k, it, sel == k, () => { sel = sel == key ? null : key; pick = null; Msg = null; Note = null; Host.Refresh(); }, SLOT, null, Wide ? 9 : 11));
                var l = Lbl(Items.SLOT_NAME[k], 11, it != null ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 1; l.style.marginBottom = 3; l.style.height = ROW_GAP - 4;
                col.Add(l);
            }
            return col;
        }

        /// <summary>Khung chân dung 3D của Nga Mi (Portrait3D riêng, nữ), cao bằng cột năm ô; không có HeroKit thì bóng người</summary>
        VisualElement Portrait(Char nm)
        {
            var tone = Theme.Of(NgaMi.SECT);
            var f = GearUi.El(); f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.marginLeft = f.style.marginRight = 10;
            f.style.height = LEFT.Length * (SLOT + ROW_GAP) - 8; GearUi.Bg(f, Theme.BG1, 0.9f); GearUi.Bd(f, Theme.Col(Theme.LINE)); Radius(f, 3);
            f.style.overflow = Overflow.Hidden;
            var glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.Col(tone.Ac2, 0.12f + tone.Aura * 0.45f), pickingMode = PickingMode.Ignore };
            Abs(glow); glow.style.left = glow.style.right = Length.Percent(8); glow.style.top = Length.Percent(12); glow.style.bottom = Length.Percent(6);
            f.Add(glow);
            var pv = Pv;
            var fig = GearUi.El(); Abs(fig, 0, 0, 0, 0); fig.pickingMode = PickingMode.Ignore;
            Color body = Theme.Col(tone.Acd, 0.95f), line = Theme.Col(tone.Ac, 0.4f), ground = Theme.Col(tone.Ac, 0.3f);
            if (pv != null) fig.generateVisualContent += ctx => CharPanel.DrawGround(ctx.painter2D, fig.contentRect, ground);
            else fig.generateVisualContent += ctx => CharPanel.DrawFigure(ctx.painter2D, fig.contentRect, body, line, ground);
            fig.RegisterCallback<GeometryChangedEvent>(_ => fig.MarkDirtyRepaint());
            f.Add(fig);
            if (pv != null)
            {
                var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit };
                Abs(img, 0, 0, 0, 0);
                img.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv.Grab(); e.StopPropagation(); } });
                f.Add(img);
            }
            var n = Lbl(nm.Name, 15, Theme.TX1, true); n.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(n, 4, 8, 4, null); f.Add(n);
            var sn = Lbl("Nga Mi · Phật Gia", 11, tone.Ac); sn.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(sn, 4, 28, 4, null); f.Add(sn);
            return f;
        }

        /// <summary>Khu bên phải (màn ngang) hay bên dưới: thẻ đồ, danh sách món hợp ô khi đang chọn ô; không thì hàng tab và phần của tab</summary>
        void Side(Game g, Char nm, VisualElement col)
        {
            float maxH = Sheet ? (Tall ? 520 : 470) : FrameH > 0 ? Mathf.Max(220, FrameH - 600) : 360;
            if (sel != null) { SlotSide(g, nm, col, maxH); return; }
            if (Wide) { var a = Acts(g); a.style.marginBottom = 8; col.Add(a); maxH -= 50; }
            var tabs = Row(true); tabs.style.marginBottom = 6;
            void T(string id, string name) { tabs.Add(GearUi.Tab(name, tab == id, () => { tab = id; Msg = null; Note = null; Host.Refresh(); })); }
            T("attr", nm.AttrPts > 0 ? $"Tiềm năng ({Fmt.Num(nm.AttrPts)})" : "Tiềm năng"); T("stat", "Thuộc tính"); T("buff", "Buff"); T("pts", "Danh vọng");
            col.Add(tabs);
            var sc = GearUi.ScrollMax(Sheet ? maxH : Mathf.Max(maxH, 240)); col.Add(sc); Ui.Keep(sc, "ngami.tab:" + tab);
            switch (tab)
            {
                case "stat": StatTab(g, sc); break;
                case "buff": BuffTab(g, sc); break;
                case "pts": FameTab(g, sc); break;
                default: Attr(g, nm, sc); break;
            }
        }

        /// <summary>Đang chọn một ô: thẻ món đang mặc (Tháo ra), rồi các món trong Túi đồ hợp ô đó; chạm món thì thẻ của món kèm nút Mặc cho Nga Mi</summary>
        void SlotSide(Game g, Char nm, VisualElement col, float maxH)
        {
            var head = Row(); head.style.alignItems = Align.Center; head.style.marginBottom = 6;
            var hl = Lbl("Ô " + Items.SLOT_NAME[sel].ToLowerInvariant() + " của Nga Mi", 14, Theme.TX1, true); hl.style.flexGrow = 1; head.Add(hl);
            head.Add(GearUi.BtnSub("Đóng", () => { sel = null; pick = null; Msg = null; Note = null; Host.Refresh(); }));
            col.Add(head);
            var sc = GearUi.ScrollMax(Sheet ? maxH : Mathf.Max(maxH, 300)); col.Add(sc);
            var cur = nm.Equip[sel]; float cw = Sheet ? 380 : 300; string k = sel;
            if (pick != null)
            {
                var why = g.NmEquipWhy(pick);
                var wear = GearUi.BtnMain(cur != null ? "Mặc thay cho Nga Mi" : "Mặc cho Nga Mi", Act(() => { var w = g.NmEquip(pick); if (w != null) Fail(w); else { Note = "Nga Mi đã mặc " + Items.ItemName(pick) + "."; pick = null; } }));
                if (why != null) { wear.SetEnabled(false); wear.style.opacity = 0.5f; }
                sc.Add(GearUi.Card(g, pick, cur != null ? "Đồ mới" : "Ô đang trống", false, cur != null, cur, null, cw, wear, GearUi.BtnSub("Thôi", () => { pick = null; Host.Refresh(); })));
                if (why != null) { var wl = Lbl(why, 12, Theme.NG); wl.style.whiteSpace = WhiteSpace.Normal; wl.style.marginTop = 4; sc.Add(wl); }
                return;
            }
            if (cur != null) sc.Add(GearUi.Card(g, cur, "Nga Mi đang mặc", false, false, null, null, cw, GearUi.BtnDanger("Tháo ra", Act(() => { var w = g.NmUnequip(k); if (w != null) Fail(w); else Note = "Đã tháo về Túi đồ."; }))));
            var list = Candidates(g, k);
            var sh = GearUi.SecHead("Trong Túi đồ", list.Count > 0 ? Fmt.Num(list.Count) + " món" : null); sh.style.marginTop = 8; sc.Add(sh);
            if (list.Count == 0) { var e = Lbl("Túi đồ không có món nào cho ô này. Khoảng 1/5 món rơi khi hạ quái là đồ dành cho Nga Mi Phật gia.", 12, Theme.TX3); e.style.whiteSpace = WhiteSpace.Normal; sc.Add(e); return; }
            var grid = Row(true);
            foreach (var it in list) { var x = it; grid.Add(GearUi.Cell(g, it, false, false, () => { pick = x; Msg = null; Note = null; Host.Refresh(); }, 56)); }
            sc.Add(grid);
            var hint = Lbl("Món có dấu ! là Nga Mi chưa mặc được (cấp, giới tính, hệ phái).", 11, Theme.TX4); hint.style.marginTop = 4; sc.Add(hint);
        }

        /// <summary>Món trong Túi đồ hợp ô k: cùng loại ô (hai ô trang sức cùng nhận trang sức); món Nga Mi mặc được xếp trước</summary>
        static List<Item> Candidates(Game g, string k)
        {
            var r = new List<Item>(); string want = k == Items.RING2 ? "ring" : k;
            foreach (var it in g.C.Bag) if (it != null && it.Slot == want) r.Add(it);
            var ok = new HashSet<Item>(); foreach (var it in r) if (g.NmCanEquip(it)) ok.Add(it);
            r.Sort((a, b) => { int x = (ok.Contains(b) ? 1 : 0) - (ok.Contains(a) ? 1 : 0); return x != 0 ? x : b.Lvl.CompareTo(a.Lvl); });
            return r;
        }

        /// <summary>Tab Tiềm năng: điểm chưa cộng, nút tẩy (luôn miễn phí), các tiềm năng tự phân với +1, +5, Hết</summary>
        void Attr(Game g, Char nm, VisualElement sc)
        {
            var ah = GearUi.SecHead(nm.AttrPts > 0 ? $"{Fmt.Num(nm.AttrPts)} điểm chưa cộng" : "Đã cộng hết điểm", null);
            if (g.NmResetWhy() == null)
            {
                var sp = GearUi.El(); sp.style.flexGrow = 1; ah.Add(sp);
                ah.Add(GearUi.BtnSub("Tẩy điểm", Act(() => { if (!g.NmResetAttrs()) Fail(g.NmResetWhy() ?? "Chưa tẩy được."); else Note = "Đã tẩy điểm tiềm năng của Nga Mi."; })));
            }
            sc.Add(ah);
            var tip = Lbl("Tẩy điểm tiềm năng của Nga Mi luôn miễn phí. Hiệu quả buff tăng theo Nội Công, Thể Chất của Nga Mi.", 11, Theme.TX3); tip.style.whiteSpace = WhiteSpace.Normal; tip.style.marginBottom = 4; sc.Add(tip);
            var st = g.NmStats();
            foreach (var k in Attrs.ATTR_IDS) if (Attrs.Allocatable(k)) sc.Add(AttrCell(g, nm, st, k));
        }

        VisualElement AttrCell(Game g, Char nm, Stats st, string k)
        {
            int role = Skills.AttrRole(nm.Sect, nm.Branch, k); bool main = role == 2;
            var d = Attrs.ATTRS[k]; double pts = nm.AttrPts;
            var cell = GearUi.El(); cell.style.width = Length.Percent(100); cell.style.marginBottom = 6;
            GearUi.Bg(cell, role > 0 ? Theme.BG2 : Theme.BG1, 0.9f); GearUi.Bd(cell, Theme.Col(role > 0 ? Theme.Cur.Ac : Theme.LINE, main ? 0.45f : role == 1 ? 0.3f : 1)); Radius(cell, 2);
            cell.style.paddingLeft = cell.style.paddingRight = 6; cell.style.paddingTop = cell.style.paddingBottom = 4;
            var r = Row();
            var nl = Lbl(d.Name, 13, main ? Theme.Cur.Ac : Theme.TX1, true); nl.style.flexGrow = 1; nl.style.flexShrink = 1; r.Add(nl);
            var v = Lbl(Fmt.Num(nm.Attr[k]), 14, Theme.TX1, true); v.style.marginRight = 4; r.Add(v);
            // Tiềm năng cộng thêm từ đồ, bộ đồ của Nga Mi (Stats.Pot trừ điểm tự phân), như bảng Nhân vật
            int i = System.Array.IndexOf(Attrs.ATTR_IDS, k);
            if (st?.Pot != null && i >= 0 && i < st.Pot.Length) { double bn = System.Math.Round(st.Pot[i] - nm.Attr[k]); if (bn != 0) { var bl = Lbl((bn > 0 ? "+" : "") + Fmt.Num(bn), 12, bn > 0 ? Theme.OK : Theme.NG, true); bl.style.marginRight = 4; r.Add(bl); } }
            r.Add(GearUi.BtnMini("+1", Act(() => g.NmAddAttr(k, 1)), pts >= 1));
            r.Add(GearUi.BtnMini("+5", Act(() => g.NmAddAttr(k, 5)), pts >= 5));
            r.Add(GearUi.BtnMini("Hết", Act(() => g.NmAddAttr(k, g.NmChar.AttrPts)), pts >= 1));
            cell.Add(r);
            var ds = Lbl(CharPanel.AttrText(nm, k, true), 10, Theme.TX4); ds.style.marginTop = 1; ds.style.whiteSpace = WhiteSpace.Normal; cell.Add(ds);
            return cell;
        }

        static string Range(double lo, double hi) => hi > lo ? $"{Fmt.Num(lo)} – {Fmt.Num(hi)}" : Fmt.Num(hi);

        /// <summary>Tab Thuộc tính: chỉ số của Nga Mi tính bằng CalcStats (đồ, tiềm năng, chiêu của Nga Mi)</summary>
        static void StatTab(Game g, VisualElement sc)
        {
            var st = g.NmStats(); if (st == null) return;
            sc.Add(GearUi.SecHead("Chỉ số của Nga Mi"));
            sc.Add(GearUi.Line("Sinh lực", Fmt.Num(st.HpMax))); sc.Add(GearUi.Line("Nội lực", Fmt.Num(st.MpMax)));
            sc.Add(GearUi.Line("Ngoại công", Range(st.PatkMin, st.PatkMax))); sc.Add(GearUi.Line("Nội công", Range(st.MatkMin, st.MatkMax)));
            sc.Add(GearUi.Line("Ngoại phòng", Fmt.Num(st.Pdef))); sc.Add(GearUi.Line("Nội phòng", Fmt.Num(st.Mdef)));
            sc.Add(GearUi.Line("Chí mạng", GearUi.Pct(st.Crit))); sc.Add(GearUi.Line("Tốc xuất chiêu", "+" + GearUi.Pct(st.Burst)));
            sc.Add(GearUi.Line("Thời gian hỗ trợ tấn công tăng", "+" + GearUi.Pct(st.AtkBuffT))); sc.Add(GearUi.Line("Thời gian hỗ trợ phòng thủ tăng", "+" + GearUi.Pct(st.DefBuffT)));
            if (st.Pts != null)
            {
                var h = GearUi.SecHead("Tiềm năng (cả phần từ đồ)"); h.style.marginTop = 8; sc.Add(h);
                for (int i = 0; i < Attrs.ATTR_IDS.Length && i < st.Pts.Length; i++) sc.Add(GearUi.Line(Attrs.ATTRS[Attrs.ATTR_IDS[i]].Name, Fmt.Num(st.Pts[i])));
            }
        }

        /// <summary>Tab Buff: các buff nút Nga Mi Phật gia sẽ đặt lên nhân vật chính, đúng số tính theo đồ, tiềm năng, cấp chiêu của Nga Mi</summary>
        static void BuffTab(Game g, VisualElement sc)
        {
            var why = g.NmBuffWhy();
            if (why != null) { var w = Lbl(why, 13, Theme.NG); w.style.whiteSpace = WhiteSpace.Normal; w.style.marginBottom = 6; sc.Add(w); }
            var list = g.NmPreview();
            if (list.Count == 0) { sc.Add(Lbl("Nga Mi chưa học chiêu tăng sức nào. Học ở bảng Võ công, tab Võ công (Nga Mi buff).", 12, Theme.TX3)); return; }
            var nm = g.NmChar;
            foreach (var (sd, b) in list)
            {
                var h = GearUi.SecHead($"{sd.Name} · cấp {Fmt.Num(nm.Skills[sd.Id])}" + (b.T is double t && !double.IsInfinity(t) ? " · " + Fmt.Dur(t) : "")); sc.Add(h);
                var lines = SkillText.BuffLines(b);
                var l = Lbl(lines.Count > 0 ? string.Join(", ", lines) : sd.Desc, 12, Theme.TX2); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 6; sc.Add(l);
                if (b.MoveDel == true || b.AtkDel == true) { var m = Lbl("Mất khi di chuyển hay ra đòn.", 11, Theme.TX4); m.style.marginTop = -4; m.style.marginBottom = 6; sc.Add(m); }
            }
        }

        /// <summary>Tab Danh vọng: Nga Mi thừa hưởng danh vọng, điểm sư môn, công trạng, phe của nhân vật chính</summary>
        static void FameTab(Game g, VisualElement sc)
        {
            var c = g.C;
            var t = Lbl("Nga Mi thừa hưởng toàn bộ danh vọng của nhân vật chính: điều kiện học chiêu và mặc đồ của Nga Mi tính bằng các điểm dưới đây.", 12, Theme.TX3);
            t.style.whiteSpace = WhiteSpace.Normal; t.style.marginBottom = 6; sc.Add(t);
            sc.Add(GearUi.Line("Danh vọng", Fmt.Num(c.Fame)));
            sc.Add(GearUi.Line("Điểm sư môn", Fmt.Num(c.Sumon?.Pts ?? 0)));
            sc.Add(GearUi.Line("Công trạng", Fmt.Num(c.Merit)));
            sc.Add(GearUi.Line("Phe", string.IsNullOrEmpty(c.Side) ? "chưa chọn" : LacKiem.Data.Points.SideName(c.Side)));
        }
    }
}
