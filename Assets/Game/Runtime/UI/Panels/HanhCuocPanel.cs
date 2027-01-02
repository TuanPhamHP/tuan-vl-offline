using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Hành Cước Thương Nhân (Mật Tịch đợt MT4, Data/HanhCuoc.cs, Sim/Game.HanhCuoc.cs): đổi Lệnh bài sư môn lấy yếu quyết (gói 1, 5, 10 cuốn),
    /// hoặc nộp 5 yếu quyết bất kỳ lấy 1 cuốn của hệ phái tự chọn. Lời thoại lấy từ script JX2 (行脚商人.lua). Mở từ hội thoại NPC
    /// </summary>
    public sealed class HanhCuocPanel : GamePanel
    {
        public override string Id => HanhCuoc.ROLE;
        public override string Title => "Hành Cước Thương Nhân";
        public override bool InMenu => false;
        public override float Width => 760;

        /// <summary>Lời mở đầu và lời lúc chưa tới giờ buôn bán (script JX2)</summary>
        public const string SAY = "Bí kiếp các phái bỗng dưng biến mất, Minh Chủ Kim Sơn sợ rơi vào tay kẻ xấu nên giao cho lão phu. Muốn đổi thì đưa Lệnh bài sư môn, đừng hỏi vì sao lão phu có.";
        public const string SAY_EARLY = "Đừng hỏi sao ta cứ bôn ba khắp nơi! Người ta gọi là tiêu diêu tự tại, chủ nợ gọi là bỏ trốn.";

        /// <summary>Hệ phái chọn ở cách đổi thứ hai; các cuốn vừa nhận (hiện ở cuối bảng)</summary>
        static int route;
        static readonly List<int> lastGot = new List<int>();
        const string GOLD = "#e8c46a";

        public override void OnOpen(Game g) { lastGot.Clear(); if (route == 0) route = DefaultRoute(g); }

        static int RouteOf(string branch)
        {
            foreach (var r in HanhCuoc.SWAP_ROUTES) if (Jx2Books.BranchOf(r) == branch) return r;
            return 0;
        }
        static int DefaultRoute(Game g) { int r = RouteOf(g.C.Branch); return r > 0 ? r : HanhCuoc.SWAP_ROUTES[0]; }
        static string RouteName(int r)
        {
            var b = SkillsJx2.BRANCHES.Find(x => x.Id == Jx2Books.BranchOf(r));
            return b == null ? "Hệ phái " + r : (Skills.SECTS[b.Sect]?.Name ?? b.Sect) + " " + b.Name;
        }

        static VisualElement Icon(JueDef j, float size)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
            var t = ItemArt.JueIcon(j); if (t != null) { e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            return e;
        }

        public override void Render(Game g)
        {
            var c = g.C;
            Body.Add(UiB.Note(g.HourNow >= HanhCuoc.HOUR ? SAY : SAY_EARLY, 13));
            var st = Row(true); st.style.marginTop = 6;
            st.Add(Lbl(HanhCuoc.DAILY > 0 ? $"Hôm nay còn đổi {Fmt.Num(g.HanhCuocLeft)}/{Fmt.Num(HanhCuoc.DAILY)} lần" : "Đổi không giới hạn", 14, GOLD, true));
            string card = HanhCuoc.CARD.TryGetValue(c.Sect ?? "", out var cd) ? $"{cd.Name}: {Fmt.Num(g.CardHave())}" : "Môn phái này không có Lệnh bài sư môn";
            var l1 = Lbl(card, 14, "#f6ead0"); l1.style.marginLeft = 18; st.Add(l1);
            var l2 = Lbl($"Tiền: {Fmt.Money(c.Money)}", 14, "#f6ead0"); l2.style.marginLeft = 18; st.Add(l2);
            Body.Add(st);
            var scroll = Scroll(); scroll.style.maxHeight = Tall ? 520 : 460; scroll.style.marginTop = 6; Body.Add(scroll);

            // Cách 1: Lệnh bài sư môn
            var a = UiB.Card(); scroll.Add(a);
            a.Add(Lbl("Đổi Lệnh bài sư môn lấy bí kiếp", 15, GOLD, true));
            a.Add(UiB.Note($"Mỗi cuốn cần {Fmt.Num(HanhCuoc.CARDS)} Lệnh bài sư môn của môn phái mình và {Fmt.Money(HanhCuoc.COST)}. Ra ngẫu nhiên một trong các yếu quyết cổ điển của mọi môn phái; yếu quyết hiếm rất khó gặp.", 12));
            var row = Row(true); row.style.marginTop = 4; a.Add(row);
            foreach (var n in HanhCuoc.PACKS)
            {
                int k = n; string why = g.HanhCuocWhy(k);
                var b = UiB.On(Btn($"Đổi {k} cuốn", () => { lastGot.Clear(); lastGot.AddRange(g.HanhCuocTrade(k)); Host.Refresh(); }, "#5a3a18", 13), why == null);
                b.style.marginRight = 6; row.Add(b);
            }
            string w1 = g.HanhCuocWhy(1); if (w1 != null) a.Add(UiB.Note(w1, 12, UiB.Bad));

            // Cách 2: nộp 5 yếu quyết
            var s = UiB.Card(); scroll.Add(s);
            s.Add(Lbl($"Nộp {HanhCuoc.SWAP_N} yếu quyết bất kỳ, lấy 1 cuốn của hệ phái tự chọn", 15, GOLD, true));
            s.Add(UiB.Note($"Cần thêm {Fmt.Money(HanhCuoc.SWAP_COST)}. Chọn hệ phái:", 12));
            var rr = Row(true); rr.style.marginTop = 2; s.Add(rr);
            foreach (var r in HanhCuoc.SWAP_ROUTES)
            {
                int k = r; var b = Btn(RouteName(r), () => { route = k; Host.Refresh(); }, k == route ? "#6a4a22" : "#24201a", 12);
                b.style.marginRight = 4; b.style.marginBottom = 4; rr.Add(b);
            }
            var give = g.HanhCuocPick();
            s.Add(Lbl(give.Count == 0 ? "Chưa có yếu quyết nào thừa để nộp." : $"Sẽ nộp ({give.Count}/{HanhCuoc.SWAP_N}): cuốn của hệ phái khác trước, rồi cuốn trùng của hệ phái mình", 12, "#d8cfbe"));
            var gr = Row(true); gr.style.marginTop = 4; s.Add(gr);
            foreach (var id in give)
            {
                var j = Jx2Books.Jue(id); var cell = Row(); cell.style.alignItems = Align.Center; cell.style.marginRight = 10; cell.style.marginBottom = 4;
                cell.Add(Icon(j, 28)); cell.Add(Lbl(" " + (j?.Name ?? "?"), 12, "#f6ead0")); gr.Add(cell);
            }
            string w2 = g.HanhCuocSwapWhy(route, give);
            var sw = UiB.On(Btn($"Nộp và đổi lấy {RouteName(route)}", () =>
            {
                int got = g.HanhCuocSwap(route, g.HanhCuocPick()); lastGot.Clear(); if (got > 0) lastGot.Add(got); Host.Refresh();
            }, "#5a3a18", 13), w2 == null);
            sw.style.alignSelf = Align.FlexStart; sw.style.marginTop = 4; s.Add(sw);
            if (w2 != null) s.Add(UiB.Note(w2, 12, UiB.Bad));

            // Vừa nhận
            if (lastGot.Count > 0)
            {
                var r2 = UiB.Card(); scroll.Add(r2);
                r2.Add(Lbl("Vừa nhận", 15, GOLD, true));
                foreach (var id in lastGot)
                {
                    var j = Jx2Books.Jue(id); if (j == null) continue;
                    var line = Row(); line.style.alignItems = Align.Center; line.style.marginTop = 4;
                    line.Add(Icon(j, 32)); line.Add(Lbl($"  {j.Name} ({Jx2Books.ClsName(j.Cls)}, {RouteName(j.Route)})", 13, j.Cls == "hiem" ? "#ffcf3d" : "#f6ead0", j.Cls == "hiem"));
                    r2.Add(line);
                }
            }
            scroll.Add(UiB.Note($"Luật: chỉ buôn bán ở Biện Kinh, Tương Dương, Thành Đô{(HanhCuoc.HOUR > 0 ? $" từ {Fmt.Num(HanhCuoc.HOUR)} giờ" : ", cả ngày")}; phải đạt cấp {Fmt.Num(HanhCuoc.LVL)} và đã vào môn phái; {(HanhCuoc.DAILY > 0 ? $"mỗi ngày tối đa {Fmt.Num(HanhCuoc.DAILY)} lần" : "đổi bao nhiêu lần cũng được")}. Đã ra một cuốn hiếm thì phải đổi thêm {Fmt.Num(HanhCuoc.RARE_GAP)} lần và qua {Fmt.Num(HanhCuoc.RARE_DAYS)} ngày mới có lại cơ hội hiếm.", 11));
        }
    }

    /// <summary>Chủ quầy yếu quyết của hệ phái mới ở đất môn phái (Mật Tịch đợt MT4): mỗi cuốn một giá như JX2</summary>
    public sealed class YqShopPanel : GamePanel
    {
        public override string Id => HanhCuoc.SHOP_ROLE;
        public override string Title => "Yếu quyết môn phái";
        public override bool InMenu => false;
        public override float Width => 720;

        public override void Render(Game g)
        {
            var wares = Game.YqShopWares(Game.YqShopIn(g.Map?.Def?.Id));
            Body.Add(UiB.Note($"Yếu quyết của môn phái, mỗi cuốn {Fmt.Money(HanhCuoc.SHOP_PRICE)}. Đang có {Fmt.Money(g.C.Money)}.", 13));
            if (wares.Count == 0) { Body.Add(UiB.Note("Quầy chưa có hàng.", 12)); return; }
            var scroll = Scroll(); scroll.style.maxHeight = Tall ? 520 : 460; scroll.style.marginTop = 6; Body.Add(scroll);
            foreach (var j in wares)
            {
                var row = UiB.Card(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.FlexStart;
                var ic = new VisualElement { pickingMode = PickingMode.Ignore }; ic.style.width = 36; ic.style.height = 36; ic.style.marginRight = 8; ic.style.flexShrink = 0;
                var t = ItemArt.JueIcon(j); if (t != null) { ic.style.backgroundImage = new StyleBackground(t); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                row.Add(ic);
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexGrow = 1; col.style.flexShrink = 1; row.Add(col);
                var b = SkillsJx2.BRANCHES.Find(x => x.Id == j.Branch);
                col.Add(Lbl($"{j.Name}{(g.JueHave(j.Id) > 0 ? $" (đang có {Fmt.Num(g.JueHave(j.Id))})" : "")}", 14, "#f6ead0", true));
                col.Add(UiB.Note((b != null ? b.Name + ", " : "") + "dòng " + Jx2Books.LINE[Math.Max(0, Math.Min(3, j.Type - 1))], 11));
                // Số đã nhân theo dòng hỗ trợ của cuốn đang mang (gồm dòng đồ Hỗ trợ mật tịch); chưa mang sách thì giữ số gốc
                col.Add(Lbl(GearUi.JueRich(Jx2Books.JueText(j, g.JueS(j.Type))), 12, "#d8cfbe"));
                string why = g.YqBuyWhy(j.Id); double id = j.Id;
                var buy = UiB.On(Btn("Mua", () => { if (!g.YqBuy(id)) App.Hud.Toast(g.YqBuyWhy(id)); Host.Refresh(); }, "#5a3a18", 12), why == null);
                buy.style.flexShrink = 0; row.Add(buy);
                scroll.Add(row);
            }
        }
    }
}
