using System;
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
    /// Tab Mật tịch của bảng Kỹ năng (đợt MT1, Data/Jx2Books.cs, Sim/Game.Book.cs; trang duyệt "Duyệt Mật Tịch JX2"): bìa lớn của cuốn
    /// đang mang, cấp và điểm luyện, thành, bốn dòng hỗ trợ; tu vi, nút Tọa thiền và Luyện kỹ, Tu Chân Yếu Quyết và Nhân sâm; các trang
    /// phụ lục với nút Tháo (Nữ Oa Tinh Thạch), Xóa (Vô Ngấn Thủy); yếu quyết trong hành trang với nút Khảm; sách khác với nút Mang.
    /// Hiệu ứng yếu quyết áp vào chiêu ở đợt MT2, chiêu mật tịch theo thành ở đợt MT3.
    /// </summary>
    public sealed partial class SkillsPanel
    {
        Label tuViLbl, ptsLbl, medLbl, awayLbl; VisualElement ptsFill; Button medBtn;
        /// <summary>Công cụ chụp (DevShot "mattich_list"): tab Mật tịch mở ra thì cuộn tới danh sách sách trong hành trang</summary>
        public static bool DevList;
        /// <summary>Công cụ chụp (DevShot "chanvo_mt"): tab Mật tịch mở ra thì cuộn tới khối Chân Võ</summary>
        public static bool DevCv;
        /// <summary>Nút Tháo, Xóa đang chờ bấm lần hai (hỏi lại một lần): "tháo:0", "xóa:1"…</summary>
        static string armed; static float armedT;

        static VisualElement Img(Texture2D t, float size)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
            if (t != null) { e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            else e.style.backgroundColor = C("#2a2018", 0.8f);
            return e;
        }
        static string F(double v) => Fmt.Num(Math.Floor(v));

        /// <summary>
        /// Màu bậc sách theo token phẩm chất (Theme.Q): phổ thông nhạt, sơ cấp lục, trung cấp lam, Chân Quyển tím, cao cấp cam, siêu cấp vàng,
        /// Bí Điển đỏ, [Siêu] Mật Tịch Siêu Cấp 99 hồng, trấn phái vàng nhạt
        /// </summary>
        internal static string TierColor(string grp) => grp switch
        {
            "so" => Theme.Q[1], "trung" => Theme.Q[2], "chan" => Theme.Q[3], "cao" => Theme.Q[5], "sieu" => Theme.Q[4], "bidien" => Theme.NG, MatTich99.GRP => Theme.GEM[1], "tran" => Theme.BON, _ => Theme.Q[0],
        };
        /// <summary>Nhãn bậc sách (Jx2Books.TierName): chữ màu bậc trên nền cùng màu, vạch màu bên trái; bảng đổi mật tịch dùng chung</summary>
        internal static Label TierTag(string grp)
        {
            string col = TierColor(grp); var l = Lbl(Jx2Books.TierName(grp), 12, col, true);
            l.style.alignSelf = Align.FlexStart; l.style.paddingLeft = 6; l.style.paddingRight = 8; l.style.paddingTop = l.style.paddingBottom = 1; l.style.marginTop = 2;
            l.style.backgroundColor = C(col, 0.14f); l.style.borderLeftWidth = 3; l.style.borderLeftColor = C(col, 0.9f); Radius(l, 3);
            return l;
        }
        static string Sec(double s) => s.ToString("0.#").Replace('.', ',');

        /// <summary>Màu bốn dòng hỗ trợ của mật tịch: lam ngọc chuyển dần sang tím (chủ dự án 28/12/2026)</summary>
        const string LINE_A = "#5fd8ff", LINE_B = "#b98cff";
        /// <summary>
        /// Lấp lánh nhẹ cho một dòng hỗ trợ: màu đổi qua lại giữa lam ngọc và tím theo sóng chậm (chu kỳ khoảng 3 giây), mỗi dòng lệch pha nên thành
        /// gợn sáng chạy dọc bốn dòng, kèm quầng mờ cùng màu. Lịch chạy gắn vào nhãn nên tự dừng khi bảng đóng
        /// </summary>
        static void Shimmer(Label a, Label b, int i)
        {
            Color ca = C(LINE_A), cb = C(LINE_B);
            a.schedule.Execute(() =>
            {
                float k = 0.5f + 0.5f * Mathf.Sin(Time.realtimeSinceStartup * 2.1f - i * 0.9f), glow = 0.25f + 0.35f * k;
                var col = Color.Lerp(ca, cb, k); var sh = new TextShadow { offset = Vector2.zero, blurRadius = 4, color = new Color(col.r, col.g, col.b, glow) };
                a.style.color = b.style.color = col; a.style.textShadow = b.style.textShadow = sh;
            }).Every(60);
        }

        /// <summary>Ô chiêu của cuốn mật tịch: hình chiêu (thiếu tranh thì ô màu), tên, cấp đang có hay "chưa lĩnh hội"; bấm là mở chiêu ở tab Võ công</summary>
        VisualElement BookSkillChip(Game g, SkillDef s)
        {
            double lv = g.C.Skills[s.Id]; bool tp = s.Kind == "passive";
            var e = Row(); e.pickingMode = PickingMode.Position; e.style.alignItems = Align.Center; e.style.marginRight = 14; e.style.marginBottom = 6;
            e.style.paddingLeft = e.style.paddingRight = 6; e.style.paddingTop = e.style.paddingBottom = 4; e.style.backgroundColor = C("#0b0806", 0.55f); Radius(e, 6); Border(e, lv > 0 ? (s.Color ?? "#c9a24a") : "#6a5a48", 0.8f);
            var ic = new VisualElement { pickingMode = PickingMode.Ignore }; float sz = Sheet ? 44 : 52; ic.style.width = ic.style.height = sz; ic.style.flexShrink = 0; ic.style.marginRight = 8; Radius(ic, 6);
            var tex = IconArt.Skill(s.Id);
            if (tex != null) { ic.style.backgroundImage = new StyleBackground(tex); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop; } else ic.style.backgroundColor = C(s.Color ?? "#3a2a1a", 0.45f);
            if (lv <= 0) ic.style.unityBackgroundImageTintColor = new Color(0.5f, 0.5f, 0.5f, 1);
            Border(ic, s.Color ?? "#c9a24a", 0.9f, 1.5f); e.Add(ic);
            var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexShrink = 1; e.Add(col);
            col.Add(Lbl(s.Name, 13, "#f6ead0", true));
            col.Add(UiB.Note((tp ? "Tâm pháp" : "Chiêu chủ động") + " · " + (lv > 0 ? "cấp " + Fmt.Num(lv) : "chưa lĩnh hội"), 11, lv > 0 ? UiB.Good : UiB.Dim));
            var id = s.Id; e.RegisterCallback<PointerUpEvent>(ev => { sel = id; tab = 0; scroll = null; Host.Refresh(); });
            return e;
        }

        /// <summary>Màn dọc: phần tờ ngoài vùng cuộn của tab Mật tịch (thanh trên có nút đóng, hàng tab, lề)</summary>
        const float TALL_CHROME = 200;

        void RenderBook(Game g, Vector2 keep)
        {
            var c = g.C; tuViLbl = ptsLbl = medLbl = awayLbl = null; ptsFill = null; medBtn = null;
            ItemArt.WantBig(App, () => Host.Refresh());
            // Màn dọc: vùng cuộn cao theo tờ (trừ thanh trên, hàng tab), không thì cả tab chỉ chiếm chừng nửa màn điện thoại cầm đứng
            float tallH = Host.SheetH > 0 ? Mathf.Max(560, Host.SheetH * 0.95f - TALL_CHROME) : 560;
            scroll = Scroll(); scroll.style.flexGrow = 1; scroll.style.flexShrink = 1; scroll.style.maxHeight = Tall ? tallH : Sheet ? 470 : 520; Body.Add(scroll);
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; scroll.Add(wrap);
            if (Tall) wrap.style.flexDirection = FlexDirection.Column;
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.width = Tall ? Length.Percent(100) : 330; left.style.flexShrink = 0; left.style.marginRight = Tall ? 0 : 12;
            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.minWidth = 0;
            wrap.Add(left); wrap.Add(right);

            var b = g.BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            /* ----- Cuốn đang mang ----- */
            var box = UiB.Card(); left.Add(box);
            if (d == null)
            {
                box.Add(Lbl("Ô Mật tịch đang trống", 16, "#e8c46a", true));
                box.Add(UiB.Note(c.Books != null && c.Books.Count > 0 ? "Chọn một cuốn ở danh sách bên dưới để mang." : "Chưa có mật tịch. Sách sư môn nhận ở đại sự kiện sư môn từ cấp 50."));
            }
            else
            {
                var top = Row(); top.style.alignItems = Align.Center; box.Add(top);
                var big = Img(ItemArt.BookBig(d), Sheet ? 84 : 104); big.style.marginRight = 10; top.Add(big);
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexShrink = 1; top.Add(col);
                col.Add(Lbl(d.Name, 17, "#ffe6a8", true));
                col.Add(TierTag(d.Grp));
                col.Add(UiB.Note("Cấp đeo " + Fmt.Num(d.Lvl), 12));
                col.Add(Lbl("Cấp " + Fmt.Num(b.Lvl) + " / " + Jx2Books.MAX_LV, 15, "#f6ead0", true));
                col.Add(Lbl("Lĩnh hội " + Fmt.Num(b.Thanh) + " / " + Jx2Books.THANH_MAX + " thành", 13, b.Thanh > 0 ? UiB.Good : UiB.Dim));
                // Thanh điểm luyện của cấp đang luyện
                var bar = new VisualElement { pickingMode = PickingMode.Ignore }; bar.style.height = 10; bar.style.marginTop = 8; bar.style.backgroundColor = C("#0b0806", 0.9f); Radius(bar, 5); Border(bar, "#c9a24a", 0.5f);
                ptsFill = new VisualElement { pickingMode = PickingMode.Ignore }; ptsFill.style.height = Length.Percent(100); ptsFill.style.backgroundColor = C("#e0b040", 0.95f); Radius(ptsFill, 5); bar.Add(ptsFill); box.Add(bar);
                ptsLbl = UiB.Note("", 12); box.Add(ptsLbl);
                // Bốn dòng hỗ trợ: cộng dòng đồ "Hỗ trợ mật tịch" (Stats.BookAdd) như lúc tính yếu quyết (Game.JueS), phần từ đồ ghi trong ngoặc
                double add = g.Player?.St?.BookAdd ?? 0;
                var lines = new VisualElement { pickingMode = PickingMode.Ignore }; lines.style.marginTop = 6; box.Add(lines);
                for (int i = 0; i < 4; i++)
                {
                    var r = Row(); r.style.justifyContent = Justify.SpaceBetween;
                    var ln = Lbl(Jx2Books.LINE[i], 13, LINE_A); var lv = Lbl(F(b.S[i] + add) + "%" + (add > 0 ? $" (+{F(add)})" : ""), 14, LINE_A, true);
                    r.Add(ln); r.Add(lv); lines.Add(r); Shimmer(ln, lv, i);
                }
                if (add > 0) lines.Add(UiB.Note($"Dòng Hỗ trợ mật tịch trên đồ đang cộng {F(add)}% vào cả bốn dòng.", 11, UiB.Good));
                if (d.SkillName != null)
                {
                    // Chiêu mật tịch có khi cuốn đã lĩnh hội từ 1 thành, cấp chiêu bằng số thành (đợt MT3); tâm pháp cùng cuốn hiện ở khối
                    // "Hiệu quả vĩnh viễn" trên thẻ chiêu chủ động (vòng M5)
                    var sk = d.Skills.Length > 0 ? Skills.SKILL["jx" + d.Skills[0]] : null; bool tpm = TamPhapOf(sk) != null;
                    // Hình các chiêu của cuốn (chủ động rồi tâm pháp): bấm là mở chiêu đó ở tab Võ công
                    var sks = new VisualElement { pickingMode = PickingMode.Ignore }; sks.style.flexDirection = FlexDirection.Row; sks.style.flexWrap = Wrap.Wrap; sks.style.marginTop = 8;
                    foreach (var n in d.Skills) { var s1 = Skills.SKILL["jx" + n]; if (s1 != null) sks.Add(BookSkillChip(g, s1)); }
                    if (sks.childCount > 0) box.Add(sks);
                    string t = sk == null ? $"Chiêu mật tịch: {d.SkillName}, cuốn bậc này chưa có chiêu trong bản này."
                        : b.Thanh >= 1 ? $"Chiêu mật tịch: {d.SkillName} cấp {Fmt.Num(Math.Min(Skills.MaxLv(sk), b.Thanh))}" + (tpm ? ", tâm pháp ghi ở khối Hiệu quả vĩnh viễn của thẻ chiêu" : "") + ", xem ở tab Võ công."
                        : $"Chiêu mật tịch: {d.SkillName}" + (tpm ? " và tâm pháp" : "") + ", có khi lĩnh hội được 1 thành (gieo ở các cấp 10, 20, …).";
                    box.Add(UiB.Note(t, 12, sk != null && b.Thanh >= 1 ? UiB.Good : UiB.Dim));
                }
                var off = Btn("Cất sách", () => { g.BookOff(); Host.Refresh(); }, "#3a2a1a", 13); off.style.marginTop = 8; off.style.alignSelf = Align.FlexStart; box.Add(off);
            }
            // Chân Võ Mật Tịch (SkillsPanel.ChanVo.cs): tám tầng của cuốn đang mang đã thăng hoa, hay lời nhắc thăng hoa khi cuốn đủ điều kiện
            int cv0 = left.childCount; ChanVoBlock(g, b, left); int cv1 = left.childCount;
            // Công cụ chụp ("chanvo_mt"): cuộn tới khối Chân Võ
            if (DevCv && left.childCount > cv0) { var cvb = left[cv0]; var sv0 = scroll; sv0.schedule.Execute(() => sv0.ScrollTo(cvb)).StartingIn(100); }

            /* ----- Ô mật tịch phụ: sách trấn phái 0,112 (Data/TranPhai.cs) ----- */
            var pb = g.BookPhuWorn; var pd = pb == null ? null : Jx2Books.Book(pb.N);
            var phu = UiB.Card(); left.Add(phu);
            if (pd == null)
            {
                phu.Add(Lbl("Ô mật tịch phụ đang trống", 15, "#e8c46a", true));
                phu.Add(UiB.Note("Mang Mật tịch trấn phái ở đây: mỗi thành cộng một cấp cho chiêu trấn phái từ cấp " + Fmt.Num(TranPhai.ULT_LEARN) + " trở đi. Sách ghép từ tàn quyển ở sư phụ lưu phái.", 12));
            }
            else
            {
                var pt = Row(); pt.style.alignItems = Align.Center; phu.Add(pt);
                var pi = Img(ItemArt.BookBig(pd), Sheet ? 64 : 76); pi.style.marginRight = 10; pt.Add(pi);
                var pc = new VisualElement { pickingMode = PickingMode.Ignore }; pc.style.flexShrink = 1; pt.Add(pc);
                pc.Add(Lbl(pd.Name, 16, "#ffe6a8", true));
                pc.Add(UiB.Note("Mật tịch trấn phái (ô phụ), cấp đeo " + Fmt.Num(pd.Lvl), 12));
                pc.Add(Lbl("Cấp " + Fmt.Num(pb.Lvl) + " / " + Jx2Books.MAX_LV + ", lĩnh hội " + Fmt.Num(pb.Thanh) + " / " + Jx2Books.THANH_MAX + " thành", 13, pb.Thanh > 0 ? UiB.Good : UiB.Dim));
                var usk = pd.Skills.Length > 0 ? "jx" + pd.Skills[0] : null; double tb = usk != null ? g.TranBonus(usk) : 0;
                phu.Add(UiB.Note(pd.SkillName != null ? $"Chiêu trấn phái {pd.SkillName}: " + (tb > 0 ? $"cộng {Fmt.Num(tb)} cấp." : c.Skills[usk ?? ""] >= 1 ? "chưa lĩnh hội thành nào." : "chưa học chiêu này.") : "", 12, tb > 0 ? UiB.Good : UiB.Dim));
                if (b != null) phu.Add(UiB.Note("Tọa thiền luyện cuốn ở ô chính; cất cuốn ô chính thì tọa thiền luyện sách trấn phái.", 11));
                var poff = Btn("Cất sách", () => { g.BookPhuOff(); Host.Refresh(); }, "#3a2a1a", 13); poff.style.marginTop = 8; poff.style.alignSelf = Align.FlexStart; phu.Add(poff);
            }

            /* ----- Tu vi, tọa thiền ----- */
            var tv = UiB.Card(); left.Add(tv);
            tuViLbl = Lbl("", 14, "#f6ead0", true); tv.Add(tuViLbl);
            tv.Add(UiB.Note("Đang mở game thì cứ " + Fmt.Num(Jx2Books.TUVI_STEP / 60) + " phút tu vi tự cộng " + Fmt.Num(Jx2Books.TuViStep(c.Lvl)) + ".", 12));
            var acts = Row(true); acts.style.marginTop = 6; tv.Add(acts);
            medBtn = Btn(g.Meditating ? "Thôi tọa thiền" : "Tọa thiền", () => { if (g.Meditating) g.Meditate(false); else if (!g.Meditate(true)) App.Hud.Toast(g.MeditateWhy()); Host.Refresh(); },
                g.Meditating ? "#2f6a3a" : "#5a3a18", 14);
            acts.Add(medBtn);
            var ky = Btn("Luyện kỹ: " + (c.LuyenKy ? "Bật" : "Tắt"), () => { g.SetLuyenKy(!c.LuyenKy); Host.Refresh(); }, c.LuyenKy ? "#2f6a3a" : "#3a2a1a", 13); ky.style.marginLeft = 6; acts.Add(ky);
            tv.Add(UiB.Note("Luyện kỹ: mỗi cấp tốn gấp đôi tu vi, bốn dòng hỗ trợ tăng nhanh hơn, dễ thêm trang phụ lục hơn.", 12));
            medLbl = UiB.Note("", 12); tv.Add(medLbl);
            // Ủy thác luyện mật tịch (Sim/Game.UyThacMt.cs): đang ngồi thì nhắc rời game có luyện tiếp không
            awayLbl = UiB.Note("", 12); awayLbl.style.display = DisplayStyle.None; tv.Add(awayLbl);
            var use = Row(true); use.style.marginTop = 4; tv.Add(use);
            foreach (var id in new[] { Jx2Books.K_TU_CHAN, Jx2Books.K_SAM_TIEU, Jx2Books.K_SAM_DAI })
            {
                double n = g.GoodsHave(id, false) + g.GoodsHave(id, true); if (n < 1) continue;
                string k = id; var u = Btn($"Dùng {ItemLooks.Goods(id).Name} ({Fmt.Num(n)})", () => { if (!g.UseGoods(k)) App.Hud.Toast(g.UseGoodsWhy(k)); Host.Refresh(); }, "#1f3a4a", 12);
                u.style.marginRight = 6; u.style.marginTop = 4; use.Add(u);
            }

            /* ----- Trang phụ lục ----- */
            var pg = UiB.Card(); right.Add(pg);
            pg.Add(Lbl(d == null ? "Trang phụ lục" : $"Trang phụ lục ({b.Jue.Count} / {Fmt.Num(b.Pg)})", 15, "#e8c46a", true));
            if (d == null) pg.Add(UiB.Note("Mang mật tịch rồi mới khảm được yếu quyết.", 12));
            else
            {
                if (b.Pg < 1) pg.Add(UiB.Note("Cuốn này không có trang phụ lục.", 12));
                for (int i = 0; i < b.Pg; i++)
                {
                    var row = Row(); row.style.alignItems = Align.FlexStart; row.style.marginTop = 6; row.style.paddingBottom = 4; row.style.borderBottomWidth = 1; row.style.borderBottomColor = C("#c9a24a", 0.15f);
                    if (i >= b.Jue.Count) { row.Add(UiB.Note($"Trang {i + 1}: còn trống", 13)); pg.Add(row); continue; }
                    var j = Jx2Books.Jue(b.Jue[i]); var ic = Img(ItemArt.JueIcon(j), 36); ic.style.marginRight = 8; row.Add(ic);
                    var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexShrink = 1; col.style.flexGrow = 1; row.Add(col);
                    col.Add(Lbl(j?.Name ?? "Yếu quyết lạ", 14, "#ffe6a8", true));
                    if (j != null)
                    {
                        // Dòng hỗ trợ như lúc tính hiệu lực (Game.JueS): dòng của cuốn đang mang cộng dòng đồ "Hỗ trợ mật tịch"
                        double s = g.JueS(j.Type), add = g.Player?.St?.BookAdd ?? 0;
                        col.Add(Lbl(GearUi.JueRich(Jx2Books.JueText(j, s)), 12, "#d8cfbe"));
                        var (live, all) = Game.JueCover(j);
                        string cov = live == all ? "Đang có tác dụng." : live == 0 ? "Chưa có tác dụng trong bản này." : $"Có tác dụng {live}/{all} hiệu ứng, phần còn lại chưa có trong bản này.";
                        col.Add(UiB.Note($"Theo dòng {Jx2Books.LINE[Math.Max(0, Math.Min(3, j.Type - 1))]} {F(s)}%{(add > 0 ? $" (gồm +{F(add)}% từ đồ)" : "")}. {cov}", 11, live == all ? UiB.Good : UiB.Dim));
                    }
                    var btns = Row(true); btns.style.marginTop = 2; col.Add(btns);
                    int page = i;
                    void Tool(string name, string key, bool keep, string color)
                    {
                        if (g.JueRemoveWhy(page, keep) != null) return;
                        string tag = key + ":" + page; bool arm = armed == tag && Time.unscaledTime - armedT < 4;
                        var t = Btn(arm ? "Bấm lần nữa để " + name.ToLower() : name, () =>
                        {
                            if (armed == tag && Time.unscaledTime - armedT < 4) { armed = null; g.JueRemove(page, keep); }
                            else { armed = tag; armedT = Time.unscaledTime; }
                            Host.Refresh();
                        }, color, 12);
                        t.style.marginRight = 6; btns.Add(t);
                    }
                    Tool("Tháo", "thao", true, "#1f3a4a"); Tool("Xóa", "xoa", false, "#4a1f1f");
                    if (btns.childCount == 0) btns.Add(UiB.Note("Tháo cần Nữ Oa Tinh Thạch, xóa cần Vô Ngấn Thủy (mua ở Ngự Các).", 11));
                    pg.Add(row);
                }
            }

            /* ----- Yếu quyết trong hành trang ----- */
            var jl = UiB.Card(); right.Add(jl);
            jl.Add(Lbl("Yếu quyết trong hành trang", 15, "#e8c46a", true));
            var have = new List<JueDef>();
            foreach (var j in Jx2Books.JUES) if (g.JueHave(j.Id) >= 1) have.Add(j);
            if (have.Count == 0) jl.Add(UiB.Note("Chưa có yếu quyết nào.", 12));
            foreach (var j in have)
            {
                var row = Row(); row.style.alignItems = Align.FlexStart; row.style.marginTop = 6;
                var ic = Img(ItemArt.JueIcon(j), 36); ic.style.marginRight = 8; row.Add(ic);
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexShrink = 1; col.style.flexGrow = 1; row.Add(col);
                col.Add(Lbl($"{j.Name} ×{Fmt.Num(g.JueHave(j.Id))}", 14, "#f6ead0", true));
                col.Add(UiB.Note(Jx2Books.ClsName(j.Cls) + ", dòng " + Jx2Books.LINE[Math.Max(0, Math.Min(3, j.Type - 1))], 11));
                // Số đã nhân theo dòng hỗ trợ của cuốn đang mang (gồm dòng đồ Hỗ trợ mật tịch), như khi khảm vào
                col.Add(Lbl(GearUi.JueRich(Jx2Books.JueText(j, g.JueS(j.Type))), 12, "#d8cfbe"));
                string why = g.JueWhy(j.Id); double id = j.Id;
                var k = UiB.On(Btn("Khảm", () => { if (!g.JueInsert(id)) App.Hud.Toast(g.JueWhy(id)); Host.Refresh(); }, "#5a3a18", 12), why == null);
                k.style.alignSelf = Align.FlexStart; k.style.marginTop = 2; col.Add(k);
                if (why != null) col.Add(UiB.Note(why, 11, UiB.Bad));
                jl.Add(row);
            }

            /* ----- Sách khác ----- */
            var bl = UiB.Card(); left.Add(bl);
            bl.Add(Lbl("Mật tịch trong hành trang", 15, "#e8c46a", true));
            int other = 0;
            // Nhóm theo bậc từ cao xuống thấp (Jx2Books.GrpRank, sách trấn phái cuối cùng); trong một bậc thì nhiều thành, cấp cao lên trước
            var list = new List<Book>();
            if (c.Books != null) foreach (var x in c.Books) if (x.Id != c.BookOn && x.Id != c.BookPhu && Jx2Books.Book(x.N) != null) list.Add(x);
            int Rank(Book x) => Jx2Books.GrpRank(Jx2Books.Book(x.N).Grp);
            list.Sort((p, q) => Rank(p) != Rank(q) ? Rank(q).CompareTo(Rank(p)) : p.Thanh != q.Thanh ? q.Thanh.CompareTo(p.Thanh) : p.Lvl != q.Lvl ? q.Lvl.CompareTo(p.Lvl) : p.Id.CompareTo(q.Id));
            string grp = null;
            foreach (var x in list)
            {
                var xd = Jx2Books.Book(x.N); other++;
                // Mỗi bậc một dòng tiêu đề (Phổ thông gộp cả Ngũ Hành, Bách Thảo, Tứ Linh)
                string gn = Jx2Books.TierName(xd.Grp);
                if (gn != grp) { grp = gn; var hd = TierTag(xd.Grp); hd.style.marginTop = 10; bl.Add(hd); }
                var row = Row(); row.style.alignItems = Align.Center; row.style.marginTop = 6;
                var ic = Img(ItemArt.BookIcon(xd), 36); ic.style.marginRight = 8; row.Add(ic);
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexShrink = 1; col.style.flexGrow = 1; row.Add(col);
                col.Add(Lbl(xd.Name, 14, "#f6ead0", true));
                col.Add(UiB.Note($"Cấp {Fmt.Num(x.Lvl)}, {x.Jue.Count}/{Fmt.Num(x.Pg)} trang, {Fmt.Num(x.Thanh)} thành", 11));
                string why = g.BookWhy(x); double uid = x.Id;
                var m = UiB.On(Btn("Mang", () => { if (!g.BookEquip(uid)) App.Hud.Toast(g.BookWhy(g.BookById(uid))); Host.Refresh(); }, "#5a3a18", 12), why == null);
                // Tên sách dài không được ép nút xuống hai dòng ("Ma / ng")
                m.style.flexShrink = 0; m.style.whiteSpace = WhiteSpace.NoWrap; row.Add(m);
                // Phân giải Chân Quyển ra Chân Quyển Tinh Hoa theo cấp (Game.CvBreak, chủ dự án chốt 02/01/2027): bấm hai lần trong 4 giây, lần đầu
                // nút ghi số Tinh Hoa sẽ nhận
                double tinh = Game.CvBreakOf(x);
                if (tinh > 0)
                {
                    string tag = "pg:" + Js.Num(uid); bool arm = armed == tag && Time.unscaledTime - armedT < 4;
                    var pgb = Btn(arm ? $"Bấm lần nữa: {Fmt.Num(tinh)} Tinh Hoa" : "Phân giải", () =>
                    {
                        if (armed == tag && Time.unscaledTime - armedT < 4) { armed = null; if (g.CvBreak(uid) <= 0) App.Hud.Toast(g.CvBreakWhy(uid)); }
                        else { armed = tag; armedT = Time.unscaledTime; }
                        Host.Refresh();
                    }, arm ? "#6a2a1a" : "#3a2a1a", 12);
                    pgb.style.flexShrink = 0; pgb.style.whiteSpace = WhiteSpace.NoWrap; pgb.style.marginLeft = 6; row.Add(pgb);
                }
                bl.Add(row);
                if (why != null) bl.Add(UiB.Note(why, 11, UiB.Bad));
                if (tinh > 0 && armed == "pg:" + Js.Num(uid) && Time.unscaledTime - armedT < 4)
                    bl.Add(UiB.Note($"Phân giải {xd.Name} cấp {Fmt.Num(x.Lvl)} ra {Fmt.Num(tinh)} Chân Quyển Tinh Hoa (cấp 99 ra {Fmt.Num(ChanVoData.SplitOf(xd))}). Cuốn mất hẳn cả Chân Võ đã thăng hoa, yếu quyết đã khảm về hành trang.", 11, UiB.Bad));
            }
            if (other == 0) bl.Add(UiB.Note("Không có cuốn nào khác.", 12));
            // Màn dọc (một cột): việc dùng nhiều lên trước (cuốn đang mang, tọa thiền, trang phụ lục, yếu quyết), rồi Chân Võ, ô phụ, danh sách
            // sách dài xuống cuối; thứ tự hai cột của màn ngang giữ nguyên
            if (Tall)
            {
                var cv = new List<VisualElement>(); for (int i = cv0; i < cv1; i++) cv.Add(left[i]);
                left.Clear(); right.Clear();
                foreach (var e in new[] { box, tv, pg, jl }) left.Add(e);
                foreach (var e in cv) left.Add(e);
                left.Add(phu); left.Add(bl);
            }
            // Công cụ chụp ("mattich_list"): cuộn tới danh sách sách trong hành trang
            if (DevList) { var sv = scroll; sv.schedule.Execute(() => sv.ScrollTo(bl)).StartingIn(100); }

            BookFrame(g);
            UiB.Restore(scroll, keep);
        }

        /// <summary>Mỗi khung: tu vi, điểm luyện, trạng thái tọa thiền và giờ nhân sâm (không dựng lại cả tab)</summary>
        void BookFrame(Game g)
        {
            var c = g.C;
            if (tuViLbl != null) tuViLbl.text = $"Tu vi {F(c.TuVi)} / {F(g.TuViMax)}";
            var b = g.BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d != null && ptsLbl != null)
            {
                double need = Jx2Books.Need(d, b.Lvl, c.LuyenKy);
                ptsLbl.text = need > 0 ? $"Điểm luyện {F(b.Pts)} / {F(need)}" + (Jx2Books.Big(b.Lvl + 1) ? " (cấp lớn, phải đủ tu vi một lần)" : "") : "Đã luyện tới cấp cao nhất.";
                if (ptsFill != null) ptsFill.style.width = Length.Percent(need > 0 ? (float)Math.Min(100, b.Pts / need * 100) : 100);
            }
            if (medLbl != null)
            {
                double mul = g.MeditateMul; string sam = c.SamDai > 0 ? $"Đại Nhân sâm còn {Fmt.Dur(c.SamDai)}" + (c.SamTieu > 0 ? $", Tiểu Nhân sâm còn {Fmt.Dur(c.SamTieu)}" : "")
                    : c.SamTieu > 0 ? $"Tiểu Nhân sâm còn {Fmt.Dur(c.SamTieu)}" : "chưa dùng Nhân sâm";
                medLbl.text = (g.Meditating ? "Đang tọa thiền" : "Tọa thiền") + $": {Sec(Jx2Books.SecPerPoint(mul))} giây một điểm (×{Fmt.Num(mul)}), {sam}.";
            }
            if (awayLbl != null)
            {
                double left = g.OfflineLeft();
                string t = !g.Meditating ? "" : left >= 1 ? $"Còn {Fmt.Dur(left)} Bạch Câu Hoàn: rời game vẫn luyện tiếp." : "Chưa có Bạch Câu Hoàn nên rời game sẽ dừng luyện.";
                if (awayLbl.text != t)
                {
                    awayLbl.text = t; awayLbl.style.display = t.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    awayLbl.style.color = Ui.C(left >= 1 ? UiB.Good : UiB.Bad);
                }
            }
        }
    }
}
