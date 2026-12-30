using System;
using System.Collections.Generic;
using System.Globalization;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Khung người chơi góc trên trái theo HUD trong thành (docs/thiet-ke/giao-dien/hud.md mục 3, chủ dự án duyệt 20/12/2026): chân
    /// dung tròn trong khung vàng, huy hiệu cấp, tên, thanh HP và MP đầu nhọn, vạch kinh nghiệm mảnh, thẻ phái có ấn; dưới thẻ là
    /// hàng icon trạng thái tốt, xấu kèm thời gian còn lại m:ss. Tọa độ lấy từ mockup (tờ 1920 × 886) nhân hệ số hk.
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Thanh đầu nhọn: nhãn bên trái, số "còn / tối đa" ở giữa. Chỉ gán lại khi giá trị đổi</summary>
        sealed class PBar
        {
            public VisualElement El; public PointBar Art; public Label Tag, Txt;
            string last; double lv = double.NaN, lm;
            public void Set(double v, double m)
            {
                if (v == lv && m == lm) return; lv = v; lm = m;
                Art.Frac = m > 0 ? (float)(v / m) : 0;
                var s = $"{Fmt.Num(Math.Max(0, v))} / {Fmt.Num(m)}";
                if (s != last) { Txt.text = s; last = s; }
            }
        }

        /// <summary>Icon trạng thái: tranh chiêu (hoặc tranh dược phẩm), viền vàng là tốt, viền đỏ là xấu, giờ còn lại bên dưới</summary>
        sealed class BuffIcon { public VisualElement El, Box; public Label Glyph, Time; public string Id, Name; public int Sec = -2; }

        PBar hp, mp;
        VisualElement xpTrack, xpFill, portraitFrame, buffRow;
        /// <summary>Thanh thể lực (xanh lục như JX2) mảnh dưới vạch kinh nghiệm</summary>
        VisualElement staTrack, staFill; double staV = -1, staM = -1;
        /// <summary>
        /// Nút chế độ PK ngang hàng thanh máu, nội lực (chủ dự án 24/12/2026 không tìm thấy nút PK trong hàng lệnh nhanh; 25/12/2026 bỏ thẻ
        /// phái, đưa nút lên): icon theo chế độ, tên chế độ bên dưới
        /// </summary>
        VisualElement pkBtn, pkRing; HudIcon pkArt; Label pkTxt; string pkShown;
        /// <summary>
        /// Nút Nga Mi Phật gia ngay sau nút PK (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): ấn phái Nga Mi dựng từ client JX2 trong
        /// đế chung, tên bên dưới; bấm là nhận mọi buff Nga Mi đã học (Game.NgaMiBuff), chưa có Nga Mi thì mở tab Nga Mi để đặt tên. Ẩn khi
        /// chưa bái sư; mờ khi chưa bấm được (lôi đài, Nga Mi chưa cầm kiếm, chưa học chiêu tăng sức), lý do ở tooltip và khi bấm
        /// </summary>
        VisualElement nmBtn, nmRing, nmArt; Label nmTxt; string nmShown = "\u0001";
        double xpV = -1, xpM = -1;
        readonly List<BuffIcon> buffIcons = new List<BuffIcon>();
        /// <summary>Tối đa icon trạng thái hiện cùng lúc (hai hàng trên màn dọc)</summary>
        const int BUFF_MAX = 12;
        /// <summary>Số icon trạng thái hiện được theo bố cục (màn dọc tối đa 5); phần dư ghi "+n" ở buffMore</summary>
        int buffCap = BUFF_MAX, buffMoreN;
        Label buffMore;
        float buffS = 34;
        /// <summary>Hệ số từ điểm ảnh của mockup sang đơn vị HUD (Layout tính theo cỡ màn)</summary>
        float hk = 1;
        /// <summary>Khung người chơi (chân dung, tên, máu, nội lực, nút PK) thu còn 70% cỡ mockup (chủ dự án 25/12/2026)</summary>
        const float TOP_K = 0.7f;
        /// <summary>Mép dưới khung người chơi (đơn vị mockup, chưa nhân TOP_K): đáy khung chân dung vàng</summary>
        const float TOP_H = 172;
        /// <summary>Mép dưới khung người chơi tính bằng đơn vị HUD: cột menu, hàng icon trạng thái, bảng nhiệm vụ đặt dưới mốc này</summary>
        float TopBottom => TOP_H * TOP_K * hk;

        static VisualElement Pic(string piece)
        {
            var e = El(); var t = ItemArt.UiPiece("Hud/" + piece);
            if (t != null) e.style.backgroundImage = new StyleBackground(t);
            e.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; return e;
        }

        /// <summary>Cỡ chữ theo mockup; mockup tương đương màn 960 điểm CSS nên chữ nhỏ quá khi lên điện thoại thật, có mức sàn</summary>
        float Fs(float px) => Mathf.Round(Mathf.Max(px * hk * 1.1f, Quality.Touch ? 17 : 13));

        /// <summary>Dựng khung người chơi vào meBox (mọi phần đặt tuyệt đối, cỡ và chỗ ở TopLayout)</summary>
        void BuildTop()
        {
            // Chân dung tròn nằm dưới khung vàng; bấm mở Nhân vật
            portraitRing = El(true); portraitRing.style.position = Position.Absolute; portraitRing.style.backgroundColor = C("#1b1410");
            portraitRing.AddManipulator(new Clickable(() => Panels?.Toggle("char")));
            portraitArt = new HudIcon("person"); Fill(portraitArt, 14); portraitRing.Add(portraitArt);
            // Tranh chan_dung là tượng bán thân vuông: hai góc dưới lòi khỏi vòng tròn, nên cắt theo vòng
            portraitRing.style.overflow = Overflow.Hidden;
            portraitFrame = Pic("khung_chan_dung"); portraitFrame.style.position = Position.Absolute;
            lvlBadge = Pic("huy_hieu_cap"); lvlBadge.style.position = Position.Absolute;
            lvlBadge.style.alignItems = Align.Center; lvlBadge.style.justifyContent = Justify.Center;
            lvlTxt = Lbl("", 13, "#fff3d6", true); lvlBadge.Add(lvlTxt);
            meBox.Add(portraitRing); meBox.Add(portraitFrame); meBox.Add(lvlBadge);

            meName = Lbl("", 16, "#fff3d6", true); meName.style.position = Position.Absolute; meName.style.whiteSpace = WhiteSpace.NoWrap;
            meName.style.unityTextOutlineColor = C("#2a1608"); meName.style.unityTextOutlineWidth = 0.18f;
            meBox.Add(meName);
            hp = MkPBar("HP", "#ff8b6e", "#d8342a", "#8e1412"); mp = MkPBar("MP", "#8ee8ff", "#2a9ed8", "#145a8e");
            meBox.Add(hp.El); meBox.Add(mp.El);
            xpTrack = El(); xpTrack.style.position = Position.Absolute; xpTrack.style.backgroundColor = C("#2a1a12"); xpTrack.style.overflow = Overflow.Hidden;
            xpFill = El(); xpFill.style.height = Length.Percent(100); xpFill.style.width = 0;
            xpFill.style.backgroundImage = new StyleBackground(GradX("#c88a2a", "#ffe08a")); xpFill.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            xpTrack.Add(xpFill); meBox.Add(xpTrack);
            staTrack = El(); staTrack.style.position = Position.Absolute; staTrack.style.backgroundColor = C("#2a1a12"); staTrack.style.overflow = Overflow.Hidden;
            staTrack.tooltip = "Thể lực";
            staFill = El(); staFill.style.height = Length.Percent(100); staFill.style.width = 0;
            staFill.style.backgroundImage = new StyleBackground(GradX("#2f8a3a", "#9ff07a")); staFill.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            staTrack.Add(staFill); meBox.Add(staTrack);

            // Nút chế độ PK: đế chung như icon HUD, icon theo chế độ (tranh Icons/Hud/pk_<chế độ> nếu có), tên chế độ màu theo mức nguy hiểm; bấm mở bảng Chiến đấu
            pkBtn = El(true); pkBtn.style.position = Position.Absolute; pkBtn.tooltip = "Chế độ PK";
            pkRing = Pic("de_icon"); pkRing.style.position = Position.Absolute; pkBtn.Add(pkRing);
            pkArt = new HudIcon("pk_luyen"); pkArt.style.position = Position.Absolute; pkBtn.Add(pkArt);
            pkTxt = Lbl("", 13, "#9ff0a8", true); pkTxt.style.position = Position.Absolute; pkTxt.style.whiteSpace = WhiteSpace.NoWrap;
            pkTxt.style.unityTextAlign = TextAnchor.UpperCenter; pkTxt.style.unityTextOutlineColor = C("#2a1608"); pkTxt.style.unityTextOutlineWidth = 0.22f;
            pkBtn.Add(pkTxt);
            pkBtn.AddManipulator(new Clickable(() => Panels?.Toggle("pk")));
            meBox.Add(pkBtn);

            nmBtn = El(true); nmBtn.style.position = Position.Absolute; nmBtn.style.display = DisplayStyle.None;
            nmRing = Pic("de_icon"); nmRing.style.position = Position.Absolute; nmBtn.Add(nmRing);
            nmArt = El(); nmArt.style.position = Position.Absolute; nmArt.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            var nmTex = UiIcons.Get("phai_ngami"); if (nmTex != null) nmArt.style.backgroundImage = new StyleBackground(nmTex);
            nmBtn.Add(nmArt);
            nmTxt = Lbl("Nga Mi Phật gia", 13, "#ffd6e4", true); nmTxt.style.position = Position.Absolute; nmTxt.style.whiteSpace = WhiteSpace.Normal;
            nmTxt.style.unityTextAlign = TextAnchor.UpperCenter; nmTxt.style.unityTextOutlineColor = C("#2a1608"); nmTxt.style.unityTextOutlineWidth = 0.22f;
            nmBtn.Add(nmTxt);
            nmBtn.AddManipulator(new Clickable(NmClick));
            meBox.Add(nmBtn);

            buffRow = El(); buffRow.style.position = Position.Absolute; buffRow.style.flexDirection = FlexDirection.Row; buffRow.style.flexWrap = Wrap.Wrap;
            buffRow.style.alignItems = Align.FlexStart;
            meBox.Add(buffRow);
            // Số icon trạng thái không hiện hết (màn dọc chỉ đủ chỗ 5 icon)
            buffMore = Lbl("", 11, "#fff3d6", true); buffMore.style.whiteSpace = WhiteSpace.NoWrap; buffMore.style.display = DisplayStyle.None;
            buffRow.Add(buffMore);
        }

        PBar MkPBar(string tag, string top, string mid, string bot)
        {
            var b = new PBar { El = El() };
            b.El.style.position = Position.Absolute;
            b.Art = new PointBar(C(top), C(mid), C(bot), C("#2a1a12")); Fill(b.Art); b.El.Add(b.Art);
            // Vạch vàng ở đầu trái
            var edge = El(); Abs(edge, 0, 0, null, 0); edge.style.width = 3; edge.style.backgroundColor = C("#e3b65a"); b.El.Add(edge);
            b.Tag = Lbl(tag, 12, "#fff3d6", true); Abs(b.Tag, 0, 0, null, 0); b.Tag.style.unityTextAlign = TextAnchor.MiddleLeft; b.El.Add(b.Tag);
            b.Txt = Lbl("", 12, "#fff3d6", true); Abs(b.Txt, 0, 0, 0, 0); b.Txt.style.unityTextAlign = TextAnchor.MiddleCenter; b.Txt.style.whiteSpace = WhiteSpace.NoWrap; b.El.Add(b.Txt);
            foreach (var l in new[] { b.Tag, b.Txt }) { l.style.unityTextOutlineColor = C("#2a1608"); l.style.unityTextOutlineWidth = 0.2f; }
            return b;
        }

        static readonly Dictionary<string, Texture2D> grads = new Dictionary<string, Texture2D>();

        /// <summary>Dải màu ngang từ trái sang phải (vạch kinh nghiệm); dựng một lần mỗi cặp màu</summary>
        static Texture2D GradX(string from, string to)
        {
            string key = from + to; if (grads.TryGetValue(key, out var t)) return t;
            Color a = Iso.Hex(from), b = Iso.Hex(to);
            t = new Texture2D(16, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "lk-dai-" + key };
            for (int x = 0; x < 16; x++) t.SetPixel(x, 0, Color.Lerp(a, b, x / 15f));
            t.Apply(false, true); grads[key] = t; return t;
        }

        /// <summary>
        /// Đặt cỡ, chỗ khung người chơi theo mockup nhân hk và TOP_K. Trả về độ cao (tính từ mép trên HUD) của mép dưới khung (TopBottom);
        /// hàng icon trạng thái nằm ngay dưới mốc đó, lệch sang phải cột menu (cột và hàng icon không thu theo TOP_K).
        /// </summary>
        float TopLayout(bool t)
        {
            float k = hk * TOP_K;
            float Ft(float px) => Fs(px * TOP_K);
            void At(VisualElement e, float x, float y, float w, float h) { e.style.left = x * k; e.style.top = y * k; e.style.width = w * k; e.style.height = h * k; }
            At(portraitRing, 52, 36, 110, 110); Round(portraitRing, 55 * k);
            At(portraitFrame, 22, 14, 168, 155);
            At(lvlBadge, 28, 114, 50, 50); lvlTxt.style.fontSize = Ft(20);
            meName.style.left = 196 * k; meName.style.top = 18 * k; meName.style.fontSize = Ft(26);
            At(hp.El, 192, 62, 290, 30); At(mp.El, 192, 96, 270, 30);
            foreach (var b in new[] { hp, mp })
            {
                b.Tag.style.fontSize = b.Txt.style.fontSize = Mathf.Round(Mathf.Min(Ft(17), 30 * k * 0.74f));
                b.Tag.style.paddingLeft = 12 * k; b.Txt.style.paddingLeft = 40 * k; b.Txt.style.paddingRight = 18 * k;
            }
            At(xpTrack, 196, 130, 250, 5); Round(xpTrack, 3 * k);
            At(staTrack, 196, 137, 250, 4); Round(staTrack, 2 * k);
            // Nút PK ngay sau thanh máu, cao bằng hai thanh máu, nội lực; tên chế độ dưới nút
            At(pkBtn, 490, 58, 70, 70);
            At(pkRing, 0, 0, 70, 70); At(pkArt, 4, 4, 62, 62);
            pkTxt.style.left = -34 * k; pkTxt.style.right = -34 * k; pkTxt.style.top = 70 * k; pkTxt.style.fontSize = Ft(15);
            // Nút Nga Mi Phật gia sau nút PK, cùng cỡ, chừa chỗ cho tên chế độ PK tràn sang; tên xuống hai dòng để không đè tên chế độ PK
            At(nmBtn, 612, 58, 70, 70);
            At(nmRing, 0, 0, 70, 70); At(nmArt, 6, 6, 58, 58);
            nmTxt.style.left = -14 * k; nmTxt.style.right = -14 * k; nmTxt.style.top = 70 * k; nmTxt.style.fontSize = Ft(15);
            buffS = t ? Mathf.Max(34, 40 * hk) : 34;
            buffRow.style.left = 132 * hk; buffRow.style.top = TopBottom + 2 * hk; buffRow.style.width = 6 * (buffS + 8) + 4;
            buffCap = BUFF_MAX;
            if (laidTall)
            {
                // Màn dọc (to-doi.md mục 3): hàng icon trạng thái nối bên phải khung người chơi, tối đa 5 icon vừa chỗ trước minimap, dư thì "+n"
                float left = TopRight + P(2), room = (rootSize.x > 1 ? rootSize.x - hud.style.left.value.value - hud.style.right.value.value : 800) - P(6) - P(90) - P(4) - left;
                buffCap = Mathf.Clamp(Mathf.FloorToInt((room - P(20)) / (buffS + 8)), 0, 5);
                buffRow.style.left = left; buffRow.style.top = P(4); buffRow.style.width = room;
            }
            buffMore.style.fontSize = laidTall ? P(11) : Mathf.Round(11 * FONT_K); buffMore.style.marginTop = laidTall ? P(3) : 6;
            foreach (var ic in buffIcons) SizeBuff(ic);
            Size(meBox, PK_RIGHT * k, TOP_H * k);
            return TopBottom;
        }

        /// <summary>Màn dọc: mép dưới hàng icon trạng thái (icon và dòng giờ) nối bên phải khung người chơi</summary>
        float BuffBottom() => laidTall ? P(4) + buffS + Mathf.Round(10 * FONT_K) + 4 : 0;

        /// <summary>Mép phải khung người chơi (cả nút PK và nút Nga Mi Phật gia), đơn vị mockup chưa nhân TOP_K</summary>
        const float PK_RIGHT = 710;
        /// <summary>Mép phải khung người chơi tính bằng đơn vị HUD; HudLayout dùng để đặt khung mục tiêu</summary>
        float TopRight => PK_RIGHT * TOP_K * hk;

        /// <summary>Nút PK: chỉ đổi icon, chữ, màu khi chế độ đổi (Tân Thủ hiện Bảo hộ)</summary>
        void UpdatePk(Game g)
        {
            string mode = g.PkNewbie ? "baoho" : g.PkMode; if (mode == pkShown) return; pkShown = mode;
            string col = mode == "baoho" ? PkPanel.Col("luyen", true) : PkPanel.Col(mode);
            pkTxt.text = mode == "baoho" ? "Bảo hộ" : Game.PkModeName(mode);
            pkTxt.style.color = C(col);
            // Mỗi chế độ một icon (pk_luyen, pk_chien1..3, pk_dosat; giao-dien/chien-dau-pk.md mục 1); Tân Thủ dùng pk_luyen, tên Bảo hộ màu trắng
            pkArt.Kind = "pk_" + (mode == "baoho" ? "luyen" : mode); pkArt.Paint(C(col), C("#fff3d6"));
        }

        /// <summary>
        /// Nút Nga Mi Phật gia: hiện khi đã bái sư; mờ khi chưa bấm được, lý do ở tooltip. Chỉ ghi style khi trạng thái đổi (10 lần mỗi giây)
        /// </summary>
        void UpdateNm(Game g)
        {
            string why = g.NmShown ? g.NmBuffWhy() ?? "" : null;
            if (why == nmShown) return; nmShown = why;
            nmBtn.style.display = why == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (why == null) return;
            bool ok = why.Length == 0;
            nmBtn.style.opacity = ok ? 1f : 0.55f;
            nmBtn.tooltip = ok ? "Nga Mi Phật gia: nhận mọi buff Nga Mi đã học" : "Nga Mi Phật gia: " + why;
        }
        /// <summary>Bấm nút Nga Mi Phật gia: chưa có Nga Mi thì mở tab Nga Mi để đặt tên; không buff được thì báo lý do</summary>
        void NmClick()
        {
            var g = app?.G; if (g == null) return;
            if (g.NmChar == null) { Panels?.Open("ngami"); var w = g.NmBuffWhy(); if (w != null) Toast(w); return; }
            var why = g.NgaMiBuff(); if (why != null) Toast(why);
        }

        void SizeBuff(BuffIcon ic)
        {
            Size(ic.Box, buffS, buffS); ic.Glyph.style.fontSize = Mathf.Round(buffS * 0.36f);
            ic.El.style.width = buffS + 8;
        }

        /* ---------- Cập nhật (10 lần mỗi giây) ---------- */
        void UpdateTop(Game g)
        {
            var c = g.C; var p = g.Player;
            hp.Set(p.Hp, p.St.HpMax); mp.Set(p.Mp, p.St.MpMax);
            UpdatePk(g); UpdateNm(g);
            double xv = c.Lvl >= World.LEVEL_MAX ? 1 : c.Xp, xm = c.Lvl >= World.LEVEL_MAX ? 1 : World.XpNeed(c.Lvl, c.Rebirth);
            if (xv != xpV || xm != xpM) { xpV = xv; xpM = xm; xpFill.style.width = Length.Percent(Mathf.Clamp01((float)(xv / Math.Max(1, xm))) * 100); }
            double sv = Math.Floor(g.StaminaNow), sm = g.StaminaMax;
            if (sv != staV || sm != staM) { staV = sv; staM = sm; staFill.style.width = Length.Percent(Mathf.Clamp01((float)(sv / Math.Max(1, sm))) * 100); staTrack.tooltip = "Thể lực " + Js.Grp(sv) + "/" + Js.Grp(sm); }
            int n = 0, more = 0;
            foreach (var b in p.Buffs)
            {
                if (n >= buffCap) { more++; continue; }
                var ic = n < buffIcons.Count ? buffIcons[n] : AddBuff();
                n++;
                if (ic.Id != b.Id || ic.Name != b.Name) { ic.Id = b.Id; ic.Name = b.Name; BuffLook(ic, b); ic.Sec = -2; }
                // Tăng sức bật tắt (La Hán Trận) không có giờ còn lại
                int sec = b.T is double tl ? (double.IsInfinity(tl) ? -3 : (int)Math.Ceiling(Math.Max(0, tl))) : -1;
                if (sec != ic.Sec) { ic.Sec = sec; ic.Time.text = sec == -3 ? "Bật" : sec < 0 ? "" : $"{sec / 60}:{sec % 60:00}"; }
                if (ic.El.style.display != DisplayStyle.Flex) ic.El.style.display = DisplayStyle.Flex;
            }
            if (more != buffMoreN) { buffMoreN = more; buffMore.text = more > 0 ? "+" + more : ""; buffMore.style.display = more > 0 ? DisplayStyle.Flex : DisplayStyle.None; buffMore.BringToFront(); }
            int rows = laidTall ? 0 : (n + 5) / 6;
            if (rows != buffRowsN) { buffRowsN = rows; PlaceQuest(); }
            for (int i = n; i < buffIcons.Count; i++) if (buffIcons[i].El.style.display != DisplayStyle.None) { buffIcons[i].El.style.display = DisplayStyle.None; buffIcons[i].Id = null; }
        }

        BuffIcon AddBuff()
        {
            var ic = new BuffIcon { El = El(), Box = El() };
            ic.El.style.alignItems = Align.Center;
            Round(ic.Box, 5); ic.Box.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            ic.Glyph = Lbl("", 11, Theme.TX1, true); Fill(ic.Glyph); ic.Glyph.style.unityTextAlign = TextAnchor.MiddleCenter; ic.Box.Add(ic.Glyph);
            // Giờ còn lại: chữ nhỏ trắng, bóng chữ nhẹ của Lbl để đọc được trên nền cỏ
            ic.Time = Ui.UseDisp(Lbl("", 10, "#ffffff")); ic.Time.style.whiteSpace = WhiteSpace.NoWrap; ic.Time.style.unityTextAlign = TextAnchor.UpperCenter; ic.Time.style.marginTop = 1;
            ic.El.Add(ic.Box); ic.El.Add(ic.Time);
            SizeBuff(ic); buffRow.Add(ic.El); buffIcons.Add(ic);
            return ic;
        }

        void BuffLook(BuffIcon ic, Buff b)
        {
            var tex = BuffArt(b);
            ic.Box.style.backgroundImage = tex != null ? new StyleBackground(tex) : new StyleBackground(StyleKeyword.None);
            ic.Box.style.backgroundColor = tex != null ? T(Theme.BG0, 0.85f) : Theme.Mix(Theme.BG1, b.Color ?? (b.Good ? Theme.OK : Theme.NG), 0.45f);
            ic.Glyph.text = tex != null ? "" : Initials(b.Name);
            Ring(ic.Box, b.Good ? T("#e6c46e", 0.95f) : T("#ff5a4a", 0.95f), 1.5f);
        }

        /// <summary>Tranh của trạng thái: thuốc hồi dần lấy tranh dược phẩm đúng phẩm cấp (theo tên), còn lại lấy icon chiêu theo id</summary>
        static Texture2D BuffArt(Buff b)
        {
            if (b.Id == null) return null;
            if (b.Id.StartsWith("thuoc-", StringComparison.Ordinal))
            {
                string k = b.Id.Substring(6); var row = Economy.POTS[k]; int t = 0;
                if (row != null) for (int i = 0; i < row.Length; i++) if (row[i].Name == b.Name) { t = i; break; }
                return ItemArt.Pot(k, t, true);
            }
            // Thuốc, bánh có hạn (Game.LatVat.cs): tranh món
            if (b.Id.StartsWith(LatVat.BUFF_PREFIX, StringComparison.Ordinal)) return ItemArt.Goods(b.Id.Substring(LatVat.BUFF_PREFIX.Length), true);
            return IconArt.Skill(b.Id);
        }

    }
}
