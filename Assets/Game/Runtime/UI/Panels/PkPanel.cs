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
    /// Bảng Chiến đấu (PK, docs/thiet-ke/giang-ho.md vòng 6): chọn chế độ Luyện công, Chiến đấu, Đồ sát; điểm PK; người quanh đây đánh
    /// được (nút Đánh); cừu nhân (đang online, ở đâu). Mở từ nút nhanh dưới ô chat. Tự dựng lại mỗi REFRESH giây vì người quanh đây đổi liên tục.
    /// </summary>
    public sealed class PkPanel : GearPanelBase
    {
        public override string Id => "pk";
        public override string Title => "Chiến đấu";
        public override bool InMenu => false;
        public override float Width => 600;
        const float REFRESH = 2;
        float next;

        static readonly (string id, string name, string desc)[] MODES =
        {
            ("luyen", "Luyện công", "Không đánh được người. Người Đồ sát vẫn đánh được bạn ở map ngoài."),
            ("chien", "Chiến đấu", "Đánh được người đang Chiến đấu, Đồ sát, cừu nhân và kẻ đang đánh mình."),
            ("dosat", "Đồ sát", "Đánh được mọi người. Giết người vô tội thì tăng điểm PK, tên đỏ, chết mất nhiều kinh nghiệm hơn."),
        };

        public override void OnOpen(Game g) { base.OnOpen(g); next = Time.unscaledTime + REFRESH; }
        public override void Frame(Game g) { if (Time.unscaledTime >= next) { next = Time.unscaledTime + REFRESH; Host.Refresh(); } }

        public override void Render(Game g)
        {
            var mr = Row(true); mr.style.marginBottom = 4;
            foreach (var (id, name, _) in MODES) { var k = id; mr.Add(GearUi.Toggle(name, g.PkMode == id, Act(() => g.SetPkMode(k)))); }
            Body.Add(mr);
            foreach (var (id, _, desc) in MODES) if (id == g.PkMode) Body.Add(GearUi.Dim(desc, 13));
            Body.Add(Lbl($"Điểm PK: {Fmt.Num(System.Math.Ceiling(g.PkPts))}" + (g.PkRed ? " (tên đỏ)" : ""), 14, g.PkRed ? "#ff7a66" : "#e8dcc8", true));
            if (g.PkNewbie) Body.Add(Lbl("Tân Thủ được bảo hộ: chưa vào phái thì không đánh ai và không ai đánh được bạn.", 13, "#9ff0c4", true));
            else if (!g.PkField) Body.Add(GearUi.Dim("Ở đây không được đánh nhau (thành, map phụ, phó bản, lôi đài).", 13));

            Body.Add(Head("Quanh đây"));
            var near = g.PkTargets();
            if (near.Count == 0) Body.Add(GearUi.Dim(g.PkMode == "luyen" ? "Đang Luyện công." : "Không có ai đánh được.", 13));
            foreach (var a in near)
            {
                var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
                string mode = g.PcPkMode(a); bool hostile = g.PcHostile(a);
                r.Add(Lbl($"{a.Name}  cấp {Fmt.Num(a.Lvl)}" + (hostile ? ", đang đánh bạn" : mode == "dosat" ? ", Đồ sát" : mode == "chien" ? ", Chiến đấu" : ""), 13, hostile || mode == "dosat" ? "#ff8a76" : "#f6ead0", true));
                var id = a.Id; r.Add(Btn("Đánh", Act(() => { var why = g.PkAttack(id); if (why != null) Fail(why); else Host.Close(); }), "#5a2a1a", 12));
                Body.Add(r);
            }

            Body.Add(Head($"Cừu nhân ({Fmt.Num(g.PkFoes.Count)})"));
            if (g.PkFoes.Count == 0) Body.Add(GearUi.Dim("Chưa ai giết bạn.", 13));
            for (int i = g.PkFoes.Count - 1; i >= 0; i--)
            {
                var b = g.Gh.Find(x => x.Def.Id == g.PkFoes[i]); if (b == null) continue;
                string where = World.MAP.Has(b.S.Map ?? "") ? World.MAP[b.S.Map].Name : "";
                Body.Add(Lbl($"{b.Def.Name}, {Skills.SECTS[b.Def.Sect]?.Name} cấp {Fmt.Num(System.Math.Floor(b.S.Lvl))}: " + (b.On ? "đang online" + (where != "" ? " ở " + where : "") : "offline"), 13, b.On ? "#ffb08a" : GearUi.DIM));
            }
            AddMsg();
        }
    }
}
