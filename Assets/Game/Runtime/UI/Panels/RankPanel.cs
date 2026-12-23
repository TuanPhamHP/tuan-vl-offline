using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Xếp hạng (docs/thiet-ke/giang-ho.md, vòng 8): người chơi đứng chung bảng với 100 người chơi ảo theo cấp, lực chiến, tài phú, điểm
    /// PK (Game.GhRank). Hiện GiangHo.RANK_TOP người đầu, người chơi ngoài top thì thêm hàng của mình ở cuối. Mở từ nút nhanh dưới ô chat.
    /// Không vẽ lại theo g.Rev, tự dựng lại mỗi REFRESH giây
    /// </summary>
    public sealed class RankPanel : GearPanelBase
    {
        public override string Id => "rank";
        public override string Title => "Xếp hạng";
        public override bool InMenu => false;
        public override float Width => 600;
        public override bool RenderOnRev => false;
        const float REFRESH = 10;
        float next; static int tab;
        static readonly string[] TABS = { "Cấp", "Lực chiến", "Tài phú", "PK" };

        public override void OnOpen(Game g) { base.OnOpen(g); next = Time.unscaledTime + REFRESH; }
        public override void Frame(Game g) { if (Time.unscaledTime >= next) { next = Time.unscaledTime + REFRESH; Host.Refresh(); } }

        public override void Render(Game g)
        {
            if (g.Gh.Count == 0) { Body.Add(Lbl("Giang hồ chưa mở.", 14, GearUi.DIM)); return; }
            var tr = Row(true); tr.style.marginBottom = 4;
            for (int i = 0; i < TABS.Length; i++) { int k = i; tr.Add(GearUi.Toggle(TABS[i], tab == i, () => { tab = k; Host.Refresh(); })); }
            Body.Add(tr);
            string kind = Game.RANKS[tab];
            var rows = g.GhRank(kind, out var me);
            var list = GearUi.ScrollMax(420);
            foreach (var r in rows) list.Add(RowOf(r, kind));
            if (!rows.Contains(me) && me.Rank > 0) { list.Add(Lbl("…", 13, GearUi.DIM)); list.Add(RowOf(me, kind)); }
            Body.Add(list);
            if (kind == "pk" && me.Rank == 0) Body.Add(GearUi.Dim("Bạn chưa có điểm PK nên chưa có tên trong bảng.", 13));
            if (kind == "power") Body.Add(GearUi.Dim("Lực chiến của người chơi ảo tính theo đồ đang mặc lúc hiện thân.", 12));
        }

        static VisualElement RowOf(RankRow r, string kind)
        {
            var row = Row(); row.style.marginBottom = 2; row.style.paddingTop = 2; row.style.paddingBottom = 2; row.style.paddingLeft = 4; row.style.paddingRight = 4;
            if (r.Me) { row.style.backgroundColor = C("#6a4a22", 0.55f); row.style.borderTopLeftRadius = row.style.borderTopRightRadius = row.style.borderBottomLeftRadius = row.style.borderBottomRightRadius = 4; }
            string col = r.Me ? "#86ff5c" : r.Rank == 1 ? "#ffcf3d" : r.Rank <= 3 ? "#ffe6a8" : "#f6ead0";
            var n = Lbl(Fmt.Num(r.Rank), 14, col, true); n.style.width = 40; row.Add(n);
            var name = Lbl(r.Name, 14, col, r.Me || r.Rank <= 3); name.style.flexGrow = 1; name.style.flexShrink = 1; row.Add(name);
            var sect = Lbl(Skills.SECTS[r.Sect]?.Name ?? "", 12, GearUi.DIM); sect.style.width = 110; row.Add(sect);
            string val = kind == "lvl" ? "cấp " + Fmt.Num(System.Math.Floor(r.Val)) : kind == "power" ? Fmt.Num(r.Val) : kind == "money" ? Fmt.Money(r.Val) : Fmt.Num(r.Val) + " điểm";
            var v = Lbl(val, 13, col, true); v.style.width = 150; v.style.unityTextAlign = TextAnchor.MiddleRight; row.Add(v);
            var on = Lbl(r.On ? "online" : "", 11, "#6fe08a"); on.style.width = 46; on.style.unityTextAlign = TextAnchor.MiddleRight; row.Add(on);
            return row;
        }
    }
}
