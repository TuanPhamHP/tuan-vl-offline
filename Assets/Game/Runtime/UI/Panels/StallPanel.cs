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
    /// Sạp hàng của người chơi ảo (docs/thiet-ke/giang-ho.md, vòng 4), dựng đúng cửa sổ xem sạp của JX2 (ui/7bc72b99, 232 × 391; chủ dự án
    /// 23/12/2026: giao diện sạp phải như source offline): tên người bán ở tiêu đề, lưới 5 × 7 ô hàng tại (14, 33), lời rao của sạp ở y 327,
    /// hàng nút đáy y 354 (Mua, Đóng, Nhắn tin). JX2 hiện giá khi rê chuột lên ô; điện thoại không rê được nên chạm ô là chọn, cột bên phải
    /// hiện thẻ món (so với đồ đang mặc) và giá. Đơn thu mua của sạp nằm ở bảng Chợ (MarketPanel), ở đây chỉ có dòng nhắc. Mở bằng chạm
    /// vào chủ sạp, nút ngữ cảnh khi đứng gần, hoặc bảng Giang hồ. Chỉ gọi lệnh công khai của Game.
    /// </summary>
    public sealed class StallPanel : GearPanelBase
    {
        public override string Id => "stall";
        public override string Title => "Sạp hàng";
        public override bool InMenu => false;
        public override bool Bare => true;
        public override bool Dense => true;
        const float BW = 232, BH = 391, GAP = 6, SIDE = 320;
        /// <summary>Hệ số phóng cửa sổ như Thủ khố: máy tính 1,3; dạng tờ 1,25</summary>
        float K => Sheet ? 1.25f : 1.3f;
        /// <summary>Màn rộng thì khung trải hết bề ngang: cửa sổ sạp sát lề trái, cột thẻ món sát lề phải (chủ dự án 24/12/2026)</summary>
        public override float Width => Mathf.Max(BW * K + SIDE + GAP * 3, Host?.RoomW ?? 0);
        public override Vector2 SheetBox => new Vector2(Width, BH * K + 40);
        /// <summary>Màu theo ini: tiêu đề "Người bán", chữ nút, lời rao</summary>
        const string HEAD = "#c6ffa6", ADV = "#faf0c8";
        /// <summary>Bot giang hồ của sạp đang xem (đặt trước khi mở bảng)</summary>
        public static string BotId;
        int pick = -1; string pickBot;

        public override void OnOpen(Game g) { base.OnOpen(g); if (pickBot != BotId) { pick = -1; pickBot = BotId; } }

        public override void Render(Game g)
        {
            var bot = g.GhById(BotId);
            var row = Row(); row.style.alignItems = Align.FlexStart;
            if (bot == null || !g.StallOpen(BotId))
            {
                var w0 = new Jx2Win("box_frame", BW, BH, K); w0.Img("box_back", 7, 28, 220, 354);
                w0.Text("Sạp hàng", 7, 9, 184, 16, 12, HEAD, TextAnchor.MiddleCenter);
                w0.Btn("btn_close", 205, 5, "Đóng", Host.Close);
                w0.Text(bot == null ? "Không tìm thấy sạp." : bot.Def.Name + " đã dọn sạp.", 19, 160, 200, 16, 12, ADV, TextAnchor.MiddleCenter);
                row.Add(w0.Root); Body.Add(row); return;
            }
            var wares = g.StallWares(BotId);
            if (pick >= 0 && (pick >= wares.Count || wares[pick].Left <= 0)) pick = -1;
            row.style.justifyContent = Justify.SpaceBetween; row.style.width = Length.Percent(100);
            row.Add(StallWin(g, bot, wares).Root);
            var side = Side(g, bot, wares); side.style.marginLeft = GAP; row.Add(side);
            Body.Add(row);
            // Dòng báo dưới hai khối, nền tối cho đọc được trên nền game
            string m = Msg ?? Note;
            if (m != null)
            {
                var l = LblB(m, 14, Msg != null ? GearUi.RED : GearUi.UP);
                l.style.backgroundColor = new Color(0.04f, 0.08f, 0.09f, 0.9f); l.style.paddingLeft = l.style.paddingRight = 8; l.style.paddingTop = l.style.paddingBottom = 3;
                l.style.marginTop = 4; l.style.alignSelf = Align.FlexStart; Body.Add(l);
            }
        }

        Jx2Win StallWin(Game g, Game.GhLive bot, System.Collections.Generic.List<Game.StallWare> wares)
        {
            var w = new Jx2Win("box_frame", BW, BH, K);
            w.Img("box_back", 7, 28, 220, 354);
            w.Text(bot.Def.Name, 7, 9, 184, 16, 12, HEAD, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 205, 5, "Đóng", Host.Close);
            // Lưới 5 × 7: món còn hàng theo thứ tự bày (món đã bán hết thì JX2 cất khỏi sạp)
            double now = Chars.CharPower(g.C); int cell = 0;
            for (int i = 0; i < wares.Count && cell < 35; i++)
            {
                var ware = wares[i]; if (ware.Left <= 0) continue; int k = i;
                Action click = () => { pick = pick == k ? -1 : k; Msg = null; Note = null; Host.Refresh(); };
                var e = ware.It != null ? GearUi.Cell(g, ware.It, pick == k, GearUi.Better(g.C, ware.It, now), click, w.CellSize) : GearUi.GoodsCell(g, ware.Goods, pick == k, click, w.CellSize, ware.Left);
                w.Cell(e, cell++, 14, 33, 5);
            }
            if (cell == 0) w.Text("Sạp đã bán hết hàng.", 19, 160, 200, 16, 12, ADV, TextAnchor.MiddleCenter);
            // Lời rao của sạp (bảng hiệu)
            w.Text(g.StallSign(BotId), 19, 327, 200, 14, 12, ADV, TextAnchor.MiddleCenter);
            // Hàng nút đáy: Mua món đang chọn, Đóng, Nhắn tin (gõ sẵn "@tên " để mặc cả)
            string why = pick < 0 ? "Chạm một món trên sạp trước." : g.StallBuyWhy(BotId, pick); int pi = pick;
            TextBtn(w, "btn_4", 14, 354, 67, 21, "Mua", why ?? "Mua món đang chọn", Act(() =>
            {
                if (pi < 0 || !g.StallBuy(BotId, pi)) Fail(pi < 0 ? "Chạm một món trên sạp trước." : g.StallBuyWhy(BotId, pi) ?? "Không mua được.");
                else { Note = "Đã mua."; pick = -1; }
            }), why == null);
            TextBtn(w, "btn_2", 86, 354, 47, 21, "Đóng", "Đóng sạp", Host.Close, true);
            string name = bot.Def.Name;
            TextBtn(w, "btn_4", 139, 354, 67, 21, "Nhắn tin", "Nhắn riêng cho chủ sạp (mặc cả: bớt đi)", () => { App.Hud?.ChatDraft("@" + name + " "); Host.Close(); }, true);
            return w;
        }

        /// <summary>Nút tranh JX2 có chữ (nút 4 chữ, 2 chữ của cửa sổ sạp); thiếu tranh thì nền tối viền xanh như khung JX2</summary>
        internal static void TextBtn(Jx2Win w, string art, float x, float y, float bw, float bh, string text, string tip, Action fn, bool on)
        {
            Texture2D up = Jx2Win.Tex(art), down = Jx2Win.Tex(art + "_1") ?? up, over = Jx2Win.Tex(art + "_2") ?? up;
            var b = new Button(fn) { text = "", tooltip = tip };
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = up == null ? 1 : 0;
            b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = C("#5fa89a");
            b.style.backgroundColor = up == null ? C("#1d3b3a") : Color.clear;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.position = Position.Absolute; b.style.left = x * w.K; b.style.top = y * w.K; b.style.width = bw * w.K; b.style.height = bh * w.K;
            void Show(Texture2D t) { if (t != null) b.style.backgroundImage = new StyleBackground(t); }
            Show(up); b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledSelf) Show(over); });
            b.RegisterCallback<PointerLeaveEvent>(_ => Show(up));
            b.RegisterCallback<PointerDownEvent>(_ => { if (b.enabledSelf) Show(down); }, TrickleDown.TrickleDown);
            b.RegisterCallback<PointerUpEvent>(_ => Show(over), TrickleDown.TrickleDown);
            var l = UseBold(new Label(text) { pickingMode = PickingMode.Ignore });
            l.style.position = Position.Absolute; l.style.left = l.style.right = l.style.top = l.style.bottom = 0;
            l.style.fontSize = Mathf.Max(9, 12 * w.K); l.style.color = C(HEAD); l.style.unityTextAlign = TextAnchor.MiddleCenter;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.18f;
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            b.Add(l);
            b.SetEnabled(on); if (!on) b.style.opacity = 0.45f;
            w.Root.Add(b);
        }

        /// <summary>Cột bên phải: chủ sạp, mặc cả, đứng xa thì nút đi tới, tiền mang theo, thẻ món đang chọn kèm giá, nhắc đơn thu mua ở Chợ</summary>
        VisualElement Side(Game g, Game.GhLive bot, System.Collections.Generic.List<Game.StallWare> wares)
        {
            var col = new VisualElement(); col.style.width = SIDE; col.style.flexShrink = 0;
            col.style.backgroundColor = new Color(0.03f, 0.07f, 0.075f, 0.94f); Radius(col, 4);
            col.style.borderLeftWidth = col.style.borderRightWidth = col.style.borderTopWidth = col.style.borderBottomWidth = 1;
            col.style.borderLeftColor = col.style.borderRightColor = col.style.borderTopColor = col.style.borderBottomColor = C("#3f7f74");
            col.style.paddingLeft = col.style.paddingRight = 10; col.style.paddingTop = col.style.paddingBottom = 8;
            col.Add(LblB($"Sạp của {bot.Def.Name}", 15, "#ffd36b"));
            bool off = Game.IsOff(BotId);
            col.Add(Lbl($"{Skills.SECTS[bot.Def.Sect]?.Name}, cấp {Fmt.Num(Math.Floor(bot.S.Lvl))}" + (off ? " · đang ủy thác (offline)" : ""), 12, GearUi.DIM));
            double disc = g.StallDiscount(BotId);
            if (off) col.Add(GearUi.Dim("Sạp ủy thác bán đúng giá niêm yết, không mặc cả. Tiền bán được vào quỹ giang hồ, sang ngày nâng đồ cho các cao thủ chăm cày.", 12));
            else col.Add(disc > 0 ? Lbl($"Đã mặc cả được: bớt {Fmt.Num(Math.Round(disc * 100))}% trong một lúc.", 12, "#9ff0c4")
                             : GearUi.Dim("Muốn bớt giá thì bấm Nhắn tin rồi gõ \"bớt đi\".", 12));
            var a = g.StallActor(BotId);
            bool near = a != null && Vector2.Distance(new Vector2((float)a.X, (float)a.Y), new Vector2((float)g.Player.X, (float)g.Player.Y)) <= GiangHo.STALL_R + 0.5f;
            if (!near)
            {
                var r0 = Row(true); r0.style.marginTop = 4; r0.style.alignItems = Align.Center;
                r0.Add(Lbl("Đứng xa sạp, lại gần mới mua bán được.", 12, GearUi.WARN));
                if (a != null) { var go = Btn("Đi tới sạp", Act(() => { g.MoveTo(a.X, a.Y); Host.Close(); }), "#2d3a22", 12); go.style.marginLeft = 6; r0.Add(go); }
                col.Add(r0);
            }
            var purse = GearUi.Purse(g, false, true); purse.style.marginTop = 4; col.Add(purse);

            // Thẻ hàng cuộn được và giữ chỗ cuộn khi bảng dựng lại theo g.Rev (Ui.Keep); chọn món khác thì về đầu
            var ware0 = pick >= 0 ? wares[pick] : null;
            var scroll = Ui.Keep(GearUi.ScrollMax(BH * K - 150), "stall.card",
                ware0 == null ? "" : BotId + "|" + (ware0.It != null ? "i" + LacKiem.Core.Js.Num(ware0.It.Id) : "g" + ware0.Goods));
            if (pick >= 0)
            {
                var ware = wares[pick]; double price = g.StallPriceNow(BotId, ware);
                var pr = Row(); pr.style.marginTop = 6; pr.style.marginBottom = 4; pr.style.alignItems = Align.Center;
                pr.Add(Lbl("Giá", 13, GearUi.DIM)); var pv = LblB(Fmt.Money(price), 15, "#ffe6a8"); pv.style.marginLeft = 8; pr.Add(pv);
                if (ware.It == null) { var left = Lbl($"còn {Fmt.Num(ware.Left)}", 12, GearUi.DIM); left.style.marginLeft = 8; pr.Add(left); }
                scroll.Add(pr);
                float cw = SIDE - 24;
                if (ware.It != null)
                {
                    var it = ware.It; var cur = g.C.Equip[Items.EquipSlot(g.C.Equip, it)]; double now = Chars.CharPower(g.C);
                    GearUi.ArtScale = 0.5f;
                    try { scroll.Add(GearUi.Card(g, it, cur != null ? "Hàng trên sạp" : "Ô đang trống", true, true, cur, Chars.PowerWith(g.C, it) - now, cw)); }
                    finally { GearUi.ArtScale = 1f; }
                    if (!Chars.CanEquip(g.C, it)) scroll.Add(Lbl("Bạn chưa mặc được món này.", 12, GearUi.RED));
                }
                else
                {
                    GearUi.ArtScale = 0.5f;
                    try { scroll.Add(GearUi.GoodsCard(g, ware.Goods, cw)); }
                    finally { GearUi.ArtScale = 1f; }
                }
            }
            else scroll.Add(GearUi.Dim("Chạm một món trên sạp để xem giá và so với đồ đang mặc.", 12));

            // Đơn thu mua của sạp nằm ở bảng Chợ (chủ dự án 24/12/2026): ở đây chỉ nhắc và cho nút sang
            var buys = g.StallBuys(BotId); int want = buys == null ? 0 : buys.FindAll(b => b.Left > 0).Count;
            if (want > 0)
            {
                var r = Row(true); r.style.marginTop = 10; r.style.alignItems = Align.Center;
                r.Add(Lbl($"Sạp này đang thu mua {Fmt.Num(want)} món.", 12, "#ffd36b"));
                string id = BotId;
                var go = Btn("Xem ở Chợ", () => { MarketPanel.Tab = MarketPanel.TAB_BAN; MarketPanel.Focus = id; Host.Open("market"); }, "#2d3a22", 12); go.style.marginLeft = 6; r.Add(go);
                scroll.Add(r);
            }
            col.Add(scroll);
            return col;
        }
    }
}
