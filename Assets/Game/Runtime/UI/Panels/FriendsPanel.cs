using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Hảo hữu (docs/thiet-ke/giang-ho.md, vòng 8): ba tab Hảo hữu, Cừu nhân, Gần đây. Mỗi người một hàng: tên, phái, cấp, đang online ở
    /// đâu, thân thiện; nút Mật (gõ sẵn "@tên " vào ô chat), Mời đội, Kết bạn, Xóa. Mở từ nút nhanh dưới ô chat. Không vẽ lại theo g.Rev (giữ
    /// vị trí cuộn), tự dựng lại mỗi REFRESH giây vì tầng thế giới đổi liên tục
    /// </summary>
    public sealed class FriendsPanel : GearPanelBase
    {
        public override string Id => "friends";
        public override string Title => "Hảo hữu";
        public override bool InMenu => false;
        public override float Width => 640;
        public override bool RenderOnRev => false;
        const float REFRESH = 3;
        float next; static int tab; Vector2 scroll;
        static readonly string[] TABS = { "Hảo hữu", "Cừu nhân", "Gần đây" };

        public override void OnOpen(Game g) { base.OnOpen(g); next = Time.unscaledTime + REFRESH; scroll = Vector2.zero; }
        public override void Frame(Game g) { if (Time.unscaledTime >= next) { next = Time.unscaledTime + REFRESH; Host.Refresh(); } }

        public override void Render(Game g)
        {
            if (g.Gh.Count == 0) { Body.Add(Lbl("Giang hồ chưa mở.", 14, GearUi.DIM)); return; }
            var tr = Row(true); tr.style.marginBottom = 4;
            for (int i = 0; i < TABS.Length; i++) { int k = i; tr.Add(GearUi.Toggle(TABS[i], tab == i, () => { tab = k; scroll = Vector2.zero; Host.Refresh(); })); }
            Body.Add(tr);
            var list = GearUi.ScrollMax(400);
            list.verticalScroller.valueChanged += v => scroll = list.scrollOffset;
            if (tab == 0)
            {
                var pals = g.Pals(); int on = 0; foreach (var x in pals) if (x.On) on++;
                Body.Add(Lbl($"Hảo hữu {Fmt.Num(pals.Count)}/{Fmt.Num(GiangHo.PAL_MAX)}, đang online {Fmt.Num(on)}.", 14, "#f3d27a", true));
                if (pals.Count == 0) list.Add(GearUi.Dim("Chưa có hảo hữu. Kết bạn ở tab Gần đây hoặc ở bảng Giang hồ; người thân thiện với bạn dễ nhận lời hơn.", 13));
                foreach (var x in pals) list.Add(RowOf(g, x, 0));
            }
            else if (tab == 1)
            {
                var foes = g.PkFoes;
                Body.Add(Lbl($"Cừu nhân {Fmt.Num(foes.Count)}/{Fmt.Num(GiangHo.PK_FOES_MAX)}: người đã giết bạn. Chế độ Chiến đấu đánh được cừu nhân.", 14, "#ffb08a", true));
                if (foes.Count == 0) list.Add(GearUi.Dim("Chưa ai giết bạn.", 13));
                for (int i = foes.Count - 1; i >= 0; i--) { var x = g.GhById(foes[i]); if (x != null) list.Add(RowOf(g, x, 1)); }
            }
            else
            {
                var rec = g.GhRecent();
                Body.Add(Lbl("Người vừa có chuyện với bạn: giao dịch, mua bán, tổ đội, nhắn riêng, PK, hôi trái.", 14, "#f3d27a", true));
                if (rec.Count == 0) list.Add(GearUi.Dim("Chưa gặp ai.", 13));
                foreach (var x in rec) list.Add(RowOf(g, x, 2));
            }
            Body.Add(list); UiB.Restore(list, scroll);
            AddMsg();
        }

        VisualElement RowOf(Game g, Game.GhLive x, int kind)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 4;
            r.style.borderBottomWidth = 1; r.style.borderBottomColor = C("#c9a24a", 0.12f); r.style.paddingBottom = 3;
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.flexGrow = 1; left.style.flexShrink = 1;
            var top = Row(); top.pickingMode = PickingMode.Ignore;
            top.Add(Lbl(x.Def.Name, 14, x.On ? "#ffffff" : "#bfb4a0", true));
            // UI Toolkit cắt dấu cách đầu chữ nên cách tên bằng lề trái
            var sl = Lbl($"{Skills.SECTS[x.Def.Sect]?.Name}, cấp {Fmt.Num(System.Math.Floor(x.S.Lvl))}", 12, GearUi.DIM); sl.style.marginLeft = 8; top.Add(sl);
            left.Add(top);
            string where = World.MAP.Has(x.S.Map ?? "") ? World.MAP[x.S.Map].Name : "";
            string st = !x.On ? "Offline" : x.Act == "phoban" ? "Đang đi phó bản" : where != "" ? "Đang online ở " + where : "Đang online";
            if (kind == 2 && !string.IsNullOrEmpty(x.S.MetWhy)) st = $"{Cap(x.S.MetWhy)}, {Ago(g.C.Epoch - x.S.Met)}. " + st;
            double fr = System.Math.Round(x.S.Fr);
            left.Add(Lbl($"{st}. Thân thiện {Fmt.Num(fr)}", 12, x.On ? "#9ff0c4" : GearUi.DIM));
            r.Add(left);
            var btns = Row(); btns.style.flexShrink = 0;
            var id = x.Def.Id; var name = x.Def.Name;
            if (x.On) btns.Add(Btn("Mật", () => { App.Hud?.ChatDraft("@" + name + " "); Host.Close(); }, "#4a2a4a", 12));
            if (kind == 0 && x.On) btns.Add(Btn("Mời đội", Act(() => { var why = g.GhInviteWhy(id); if (why != null) Fail(why); else g.GhInvite(id); }), "#2a3a4a", 12));
            if (kind != 0 && !Game.IsPal(x) && kind != 1)
            {
                var why = g.PalAskWhy(id); bool asking = g.PalAsking(id);
                var b = Btn(asking ? "Đang chờ" : "Kết bạn", Act(() => { var w = g.PalAskWhy(id); if (w != null) Fail(w); else g.PalAdd(id); }), "#2f4a2a", 12);
                if (why != null) UiB.On(b, false);
                btns.Add(b);
            }
            if (kind == 0) btns.Add(Btn("Xóa", Act(() => g.PalRemove(id)), "#3a2a1a", 12));
            if (kind == 1) btns.Add(Btn("Xóa thù", Act(() => g.PkFoeRemove(id)), "#3a2a1a", 12));
            r.Add(btns);
            return r;
        }

        static string Cap(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);

        /// <summary>Bao lâu trước: vừa xong, n phút, n giờ, n ngày</summary>
        static string Ago(double ms)
        {
            double m = ms / 60000;
            if (m < 1) return "vừa xong";
            if (m < 60) return $"{Fmt.Num(System.Math.Floor(m))} phút trước";
            if (m < 1440) return $"{Fmt.Num(System.Math.Floor(m / 60))} giờ trước";
            return $"{Fmt.Num(System.Math.Floor(m / 1440))} ngày trước";
        }
    }
}
