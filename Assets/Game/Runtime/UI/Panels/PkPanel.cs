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
    /// Bảng Chiến đấu (PK, docs/thiet-ke/giang-ho.md mục 8): chọn chế độ Luyện công, Chiến đấu 1, 2, 3, Đồ sát; điểm PK; người quanh đây
    /// đánh được (nút Đánh); cừu nhân (đang online, ở đâu). Mở từ nút PK cạnh thẻ phái. Tự dựng lại mỗi REFRESH giây vì người quanh đây đổi
    /// liên tục. Col là màu tên của từng chế độ (bảng của chủ dự án 24/12/2026), dùng chung cho tên trên đầu và nút PK.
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
            ("luyen", "Luyện công", "Chỉ đánh quái, không đánh được người chơi khác. Người Đồ sát hay cừu nhân đánh bạn trước thì đánh trả được."),
            ("chien1", "Chiến đấu 1", "Phe vàng: đánh được người bật Chiến đấu 2 (tím), Chiến đấu 3 (lam) và Đồ sát (đỏ). Hạ gục không tăng điểm PK."),
            ("chien2", "Chiến đấu 2", "Phe tím: đánh được người bật Chiến đấu 1 (vàng), Chiến đấu 3 (lam) và Đồ sát (đỏ). Hạ gục không tăng điểm PK."),
            ("chien3", "Chiến đấu 3", "Phe lam: đánh được người bật Chiến đấu 1 (vàng), Chiến đấu 2 (tím) và Đồ sát (đỏ). Hạ gục không tăng điểm PK."),
            ("dosat", "Đồ sát", "Đánh được mọi người ở mọi chế độ, trừ Tân Thủ tên trắng. Mỗi mạng hạ gục tăng 1 điểm PK, từ 4 điểm thanh máu chuyển đỏ."),
        };
        /// <summary>Màu tên theo chế độ PK: Luyện công xanh lá, Chiến đấu 1 vàng, 2 tím, 3 lam, Đồ sát đỏ; Tân Thủ (chưa nhập phái) trắng</summary>
        public static string Col(string mode, bool newbie = false) => newbie ? "#f6f2e8" : mode switch
        {
            "chien1" => "#ffd75a", "chien2" => "#c98bff", "chien3" => "#5fb4ff", "dosat" => "#ff5a4a", _ => "#86ff5c",
        };

        public override void OnOpen(Game g) { base.OnOpen(g); next = Time.unscaledTime + REFRESH; }
        public override void Frame(Game g) { if (Time.unscaledTime >= next) { next = Time.unscaledTime + REFRESH; Host.Refresh(); } }

        public override void Render(Game g)
        {
            var mr = Row(true); mr.style.marginBottom = 4;
            foreach (var (id, name, _) in MODES) { var k = id; mr.Add(GearUi.Toggle(name, g.PkMode == id, Act(() => g.SetPkMode(k)))); }
            Body.Add(mr);
            foreach (var (id, _, desc) in MODES) if (id == g.PkMode) Body.Add(Lbl(desc, 13, Col(id, g.PkNewbie), true));
            Body.Add(Lbl($"Điểm PK: {Fmt.Num(System.Math.Floor(g.PkPts))} / {Fmt.Num(GiangHo.PK_MAX)}" + (g.PkRed ? " (thanh máu đỏ)" : ""), 14, g.PkRed ? "#ff7a66" : "#e8dcc8", true));
            // Hình phạt đang chịu theo điểm PK (GiangHo.PK_BAG_STEP…), cách xóa điểm
            double pts = System.Math.Floor(g.PkPts);
            if (g.PkJail > 0) Body.Add(Lbl($"Đang ngồi đại lao ở Biện Kinh: còn {Fmt.Num(System.Math.Ceiling(g.PkJail / 60))} phút, mãn hạn thì điểm PK về 0.", 13, "#ffb08a", true));
            else if (pts >= 1)
            {
                Body.Add(GearUi.Dim("Đang chịu: không luyện được mật tịch; chết thì rơi đồ trong hành trang, mất thêm tiền và kinh nghiệm"
                    + (pts >= GiangHo.PK_RED ? "; thanh máu đỏ, không vào được thành (chết rồi mới vào lại được)" : "")
                    + (pts >= GiangHo.PK_EQUIP_FROM ? $"; chết có {Fmt.Num(System.Math.Round(100 * (pts - GiangHo.PK_EQUIP_FROM + 1) / (GiangHo.PK_MAX - GiangHo.PK_EQUIP_FROM + 1)))}% rơi một món đang mặc" : "") + ".", 13));
                Body.Add(GearUi.Dim("Xóa điểm PK: đầu thú ở Bộ đầu Biện Kinh rồi ngồi đại lao, hoặc dùng Tiêu Kiếp Tán (Ngự Các, mục Bảo Đường), mỗi viên giảm 1 điểm.", 13));
            }
            if (g.PkNewbie) Body.Add(Lbl("Tân Thủ được bảo hộ: chưa vào phái thì không đánh ai và không ai đánh được bạn.", 13, "#9ff0c4", true));
            else if (!g.PkField) Body.Add(GearUi.Dim("Ở đây không được đánh nhau (thành, map phụ, phó bản, lôi đài).", 13));

            Body.Add(Head("Quanh đây"));
            var near = g.PkTargets();
            if (near.Count == 0) Body.Add(GearUi.Dim(g.PkMode == "luyen" ? "Đang Luyện công." : "Không có ai đánh được.", 13));
            foreach (var a in near)
            {
                var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
                string mode = g.PcPkMode(a); bool hostile = g.PcHostile(a);
                r.Add(Lbl($"{a.Name}  cấp {Fmt.Num(a.Lvl)}, {Game.PkModeName(mode)}" + (hostile ? ", đang đánh bạn" : ""), 13, Col(mode), true));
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
