using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Giang hồ (docs/thiet-ke/giang-ho.md, vòng 1): ai đang online trong 100 người chơi ảo, phái, cấp, đang làm gì ở đâu; lọc tất cả,
    /// cùng map, cùng phái; mời kết bạn, sang bảng Hảo hữu, Xếp hạng (vòng 8). Mở từ nút nhanh dưới ô chat. Chỉ đọc Game.Gh; tự dựng lại mỗi REFRESH giây vì tầng thế giới không tăng g.Rev
    /// </summary>
    public sealed class GiangHoPanel : GamePanel
    {
        public override string Id => "online";
        public override string Title => "Giang hồ";
        public override bool InMenu => false;
        public override float Width => 620;
        const float REFRESH = 5;
        float next; int filter;
        static readonly string[] FILTERS = { "Tất cả", "Cùng map", "Cùng phái", "Sạp hàng" };

        public override void OnOpen(Game g) { next = Time.unscaledTime + REFRESH; }

        public override void Frame(Game g) { if (Time.unscaledTime >= next) { next = Time.unscaledTime + REFRESH; Host.Refresh(); } }

        public override void Render(Game g)
        {
            if (g.Gh.Count == 0) { Body.Add(Lbl("Giang hồ chưa mở.", 14, GearUi.DIM)); return; }
            var on = g.Gh.FindAll(x => x.On && (filter == 0 || filter == 1 && x.S.Map == g.Map.Def.Id || filter == 2 && x.Def.Sect == g.C.Sect || filter == 3 && x.Stall && x.S.Map == g.Map.Def.Id));
            on.Sort((a, b) => b.S.Lvl != a.S.Lvl ? b.S.Lvl.CompareTo(a.S.Lvl) : string.CompareOrdinal(a.Def.Id, b.Def.Id));
            Body.Add(Lbl($"Đang online {Fmt.Num(g.GhOnline())}/{Fmt.Num(g.Gh.Count)} người. Trên map này có {Fmt.Num(g.Pcs.Count)} người hiện quanh bạn.", 14, "#f3d27a", true));
            if (g.Offs.Count > 0) Body.Add(Lbl($"Chợ ủy thác giữa thành: {Fmt.Num(g.Offs.Count)} sạp đang treo. Quỹ giang hồ (tiền sạp ủy thác bán được, sang ngày nâng đồ cho các cao thủ chăm cày): {Fmt.Money(g.GhFund)}.", 13, "#c9c2b2", true));
            var fr = Row(true); fr.style.marginTop = 6; fr.style.marginBottom = 4;
            for (int i = 0; i < FILTERS.Length; i++) { int k = i; fr.Add(GearUi.Toggle(FILTERS[i], filter == i, () => { filter = k; Host.Refresh(); })); }
            // Vòng 8: sang bảng Hảo hữu, Xếp hạng
            fr.Add(Btn("Hảo hữu", () => Host.Open("friends"), "#3a2a4a", 13)); fr.Add(Btn("Xếp hạng", () => Host.Open("rank"), "#3a2a4a", 13));
            Body.Add(fr);
            var list = GearUi.ScrollMax(380);
            if (on.Count == 0) list.Add(GearUi.Dim("Không có ai.", 13));
            foreach (var x in on) list.Add(RowOf(g, x, Host));
            Body.Add(list);
        }

        static VisualElement RowOf(Game g, Game.GhLive x, PanelHost host)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            var left = Row(); left.style.flexGrow = 1; left.style.flexShrink = 1;
            bool here = x.S.Map == g.Map.Def.Id;
            left.Add(Lbl(x.Def.Name, 13, here ? "#ffffff" : "#e8dcc8", true));
            var sl = Lbl($"{Skills.SECTS[x.Def.Sect]?.Name}, cấp {Fmt.Num(System.Math.Floor(x.S.Lvl))}", 12, GearUi.DIM); sl.style.marginLeft = 8; left.Add(sl);
            r.Add(left);
            string where = World.MAP.Has(x.S.Map ?? "") ? World.MAP[x.S.Map].Name : "";
            string act = x.Stall ? "bày sạp" : x.Act == "thanh" ? "dạo thành" : x.Act == "phoban" ? "đi phó bản" : "luyện công";
            r.Add(Lbl(x.Act == "phoban" || where == "" ? act : $"{act}, {where}", 12, here ? "#9ff0c4" : GearUi.DIM));
            // Sạp ở map này: xem hàng (đứng xa thì bảng Sạp hàng có nút đi tới)
            if (x.Stall && here) { var id = x.Def.Id; r.Add(Btn("Xem sạp", () => { StallPanel.BotId = id; host.Open("stall"); }, "#3a2a1a", 12)); }
            // Kết bạn (vòng 8): đã mời thì chờ trả lời
            if (!Game.IsPal(x))
            {
                var pid = x.Def.Id; var b = Btn(g.PalAsking(pid) ? "Đang chờ" : "Kết bạn", () => { g.PalAdd(pid); host.Refresh(); }, "#2f4a2a", 12);
                if (g.PalAskWhy(pid) != null) UiB.On(b, false);
                r.Add(b);
            }
            else r.Add(Lbl("Hảo hữu", 12, "#f0a8f5"));
            return r;
        }
    }
}
