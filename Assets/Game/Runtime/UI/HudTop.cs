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
    /// Khung người chơi góc trên trái (chủ dự án 19/12/2026, theo HUD VL2 trên điện thoại): cạnh chân dung là một hàng ba thanh máu,
    /// nội lực, kinh nghiệm kiểu tu tiên (khung sơn mài viền vàng, đầu ngọc hình thoi hai bên, ruột chuyển màu có vệt sáng, số nhỏ
    /// dưới thanh); dưới hàng thanh là tên và phái; dưới nữa là hàng icon trạng thái tốt, xấu kèm thời gian còn lại m:ss.
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Thanh kiểu tu tiên; số nằm dưới thanh. Chỉ gán lại khi giá trị đổi</summary>
        sealed class XBar
        {
            public VisualElement Cell, Frame, Track, Fill, CapL, CapR; public Label Txt;
            /// <summary>Hiện phần trăm hai chữ số lẻ (kinh nghiệm) thay vì "còn / tối đa"</summary>
            public bool Pct;
            string last; double lv = double.NaN, lm;
            public void Set(double v, double m)
            {
                if (v == lv && m == lm) return; lv = v; lm = m;
                float k = m > 0 ? Mathf.Clamp01((float)(v / m)) : 0; Fill.style.width = Length.Percent(k * 100);
                var s = Pct ? (Math.Floor(Math.Min(1, Math.Max(0, v / Math.Max(1, m))) * 10000) / 100).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + "%"
                    : $"{Fmt.Num(Math.Max(0, v))} / {Fmt.Num(m)}";
                if (s != last) { Txt.text = s; last = s; }
            }
        }

        /// <summary>Icon trạng thái: tranh chiêu (hoặc tranh dược phẩm), viền vàng là tốt, viền đỏ là xấu, giờ còn lại bên dưới</summary>
        sealed class BuffIcon { public VisualElement El, Box; public Label Glyph, Time; public string Id, Name; public int Sec = -2; }

        XBar hp, mp, xp;
        VisualElement topCol, barRow, nameRow, buffRow;
        readonly List<BuffIcon> buffIcons = new List<BuffIcon>();
        /// <summary>Tối đa icon trạng thái hiện cùng lúc (hai hàng trên màn dọc)</summary>
        const int BUFF_MAX = 12;
        float barH = 15, buffS = 34;

        /// <summary>Cột bên phải chân dung: hàng thanh, tên và phái, hàng icon trạng thái</summary>
        VisualElement BuildTopCol()
        {
            topCol = El(); topCol.style.marginLeft = 12;
            barRow = El(); barRow.style.flexDirection = FlexDirection.Row; barRow.style.alignItems = Align.FlexStart;
            hp = MkXBar("#d8433a", "#ffd9d0"); mp = MkXBar("#3b7fe0", "#d6e6ff"); xp = MkXBar("#a77bf0", "#eadcff"); xp.Pct = true;
            barRow.Add(hp.Cell); barRow.Add(mp.Cell); barRow.Add(xp.Cell);
            nameRow = El(); nameRow.style.flexDirection = FlexDirection.Row; nameRow.style.alignItems = Align.FlexEnd; nameRow.style.flexWrap = Wrap.Wrap;
            nameRow.style.marginTop = 1;
            meName = Lbl("", 16, Theme.TX1, true); meName.style.whiteSpace = WhiteSpace.NoWrap;
            meSect = Lbl("", 12, Theme.TX3); meSect.style.whiteSpace = WhiteSpace.NoWrap; meSect.style.marginLeft = 8; meSect.style.marginBottom = 2;
            nameRow.Add(meName); nameRow.Add(meSect);
            buffRow = El(); buffRow.style.flexDirection = FlexDirection.Row; buffRow.style.flexWrap = Wrap.Wrap; buffRow.style.alignItems = Align.FlexStart;
            buffRow.style.marginTop = 4;
            topCol.Add(barRow); topCol.Add(nameRow); topCol.Add(buffRow);
            return topCol;
        }

        XBar MkXBar(string col, string txt)
        {
            var b = new XBar { Cell = El(), Frame = El(), Track = El(), Fill = El() };
            b.Frame.style.backgroundColor = C("#0a0705", 0.86f); Ring(b.Frame, C("#d9b25e", 0.92f), 1);
            b.Frame.style.paddingLeft = b.Frame.style.paddingRight = b.Frame.style.paddingTop = b.Frame.style.paddingBottom = 2;
            b.Track.style.flexGrow = 1; b.Track.style.overflow = Overflow.Hidden; b.Track.style.backgroundColor = C("#1a120c", 0.9f);
            b.Fill.style.height = Length.Percent(100); b.Fill.style.width = 0;
            b.Fill.style.backgroundImage = new StyleBackground(Grad(col)); b.Fill.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            b.Track.Add(b.Fill);
            // Vệt sáng như ống ngọc: dải trắng mờ phủ nửa trên cả phần đầy lẫn phần rỗng
            var gloss = El(); Abs(gloss, 0, 0, 0); gloss.style.height = Length.Percent(42); gloss.style.backgroundColor = new Color(1, 1, 1, 0.16f);
            b.Track.Add(gloss);
            b.Frame.Add(b.Track);
            b.CapL = Cap(col, true); b.CapR = Cap(col, false); b.Frame.Add(b.CapL); b.Frame.Add(b.CapR);
            b.Txt = Lbl("", 11, txt, true); b.Txt.style.unityTextAlign = TextAnchor.UpperCenter; b.Txt.style.whiteSpace = WhiteSpace.NoWrap; b.Txt.style.marginTop = 1;
            b.Cell.Add(b.Frame); b.Cell.Add(b.Txt);
            return b;
        }

        /// <summary>Đầu thanh hình thoi vàng; đầu trái to có viên ngọc cùng màu ruột thanh</summary>
        VisualElement Cap(string col, bool gem)
        {
            var d = El(); d.style.position = Position.Absolute; d.style.rotate = new Rotate(Angle.Degrees(45));
            d.style.backgroundColor = C("#e8c878"); Ring(d, C("#3a2610", 0.95f), 1);
            if (gem)
            {
                var g = El(); Fill(g, 22); g.style.backgroundImage = new StyleBackground(Grad(col)); g.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
                Ring(g, C("#fff4d0", 0.55f), 0.5f); d.Add(g);
            }
            return d;
        }

        static readonly Dictionary<string, Texture2D> grads = new Dictionary<string, Texture2D>();

        /// <summary>Ruột thanh: dải màu dọc, trên sáng (pha trắng), giữa đúng màu, dưới sẫm; dựng một lần mỗi màu</summary>
        static Texture2D Grad(string hex)
        {
            if (grads.TryGetValue(hex, out var t)) return t;
            var c = Iso.Hex(hex);
            t = new Texture2D(1, 16, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "lk-thanh-" + hex };
            for (int y = 0; y < 16; y++)
            {
                // y = 0 là hàng dưới cùng của texture
                float v = y / 15f;
                var k = v > 0.55f ? Color.Lerp(c, Color.white, (v - 0.55f) * 0.85f) : Color.Lerp(c * 0.55f, c, v / 0.55f);
                k.a = 1; t.SetPixel(0, y, k);
            }
            t.Apply(false, true); grads[hex] = t; return t;
        }

        /// <summary>
        /// Cỡ hàng thanh và icon trạng thái theo chỗ trống: màn dọc từ sau chân dung tới trước minimap, màn ngang tới trước khung mục
        /// tiêu ở giữa trên. Trả về độ cao (tính từ mép trên HUD) mà phần dưới khung người chơi bắt đầu.
        /// </summary>
        float TopLayout(float W, bool t, bool tall, float pd, float s)
        {
            barH = t ? 18 : 15; buffS = t ? 40 : 34;
            float capL = Mathf.Round(barH * 1.15f), capR = Mathf.Round(barH * 0.75f), gap = 6;
            float avail = tall ? W - 3 * M - pd - 12 - s : W / 2 - 170 - M - pd - 12;
            float cell = Mathf.Clamp((avail - 2 * gap) / 3, 110, 220);
            SizeBar(hp, cell, capL, capR, gap); SizeBar(mp, cell, capL, capR, gap); SizeBar(xp, cell, capL, capR, 0);
            nameRow.style.maxWidth = 3 * cell + 2 * gap; buffRow.style.maxWidth = 3 * cell + 2 * gap;
            float numH = Mathf.Round(11 * FONT_K) + 3, nameH = Mathf.Round(16 * FONT_K) + 3, buffH = buffS + Mathf.Round(10 * FONT_K) + 6;
            buffRow.style.minHeight = buffH;
            foreach (var ic in buffIcons) SizeBuff(ic);
            return M + Mathf.Max(pd + 10, barH + numH + nameH + buffH + 4) + 10;
        }

        void SizeBar(XBar b, float cell, float capL, float capR, float gap)
        {
            b.Cell.style.width = cell; b.Cell.style.marginRight = gap;
            b.Cell.style.paddingLeft = capL / 2; b.Cell.style.paddingRight = capR / 2;
            b.Frame.style.height = barH; Round(b.Frame, barH / 2); Round(b.Track, Mathf.Max(1, (barH - 6) / 2));
            // Vị trí tuyệt đối tính từ mép trong viền khung (cao barH − 2): tâm hai đầu ngọc nằm đúng mép ngoài khung
            Size(b.CapL, capL, capL); b.CapL.style.left = -capL / 2 - 1; b.CapL.style.top = (barH - 2 - capL) / 2;
            Size(b.CapR, capR, capR); b.CapR.style.right = -capR / 2 - 1; b.CapR.style.top = (barH - 2 - capR) / 2;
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
            if (c.Lvl >= World.LEVEL_MAX) xp.Set(1, 1); else xp.Set(c.Xp, World.XpNeed(c.Lvl, c.Rebirth));
            int n = 0;
            foreach (var b in p.Buffs)
            {
                if (n >= BUFF_MAX) break;
                var ic = n < buffIcons.Count ? buffIcons[n] : AddBuff();
                n++;
                if (ic.Id != b.Id || ic.Name != b.Name) { ic.Id = b.Id; ic.Name = b.Name; BuffLook(ic, b); ic.Sec = -2; }
                int sec = b.T is double tl ? (int)Math.Ceiling(Math.Max(0, tl)) : -1;
                if (sec != ic.Sec) { ic.Sec = sec; ic.Time.text = sec < 0 ? "" : $"{sec / 60}:{sec % 60:00}"; }
                if (ic.El.style.display != DisplayStyle.Flex) ic.El.style.display = DisplayStyle.Flex;
            }
            for (int i = n; i < buffIcons.Count; i++) if (buffIcons[i].El.style.display != DisplayStyle.None) { buffIcons[i].El.style.display = DisplayStyle.None; buffIcons[i].Id = null; }
        }

        BuffIcon AddBuff()
        {
            var ic = new BuffIcon { El = El(), Box = El() };
            ic.El.style.alignItems = Align.Center;
            Round(ic.Box, 5); ic.Box.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            ic.Glyph = Lbl("", 11, Theme.TX1, true); Fill(ic.Glyph); ic.Glyph.style.unityTextAlign = TextAnchor.MiddleCenter; ic.Box.Add(ic.Glyph);
            // Giờ còn lại: chữ nhỏ trắng, bóng chữ nhẹ của Lbl để đọc được trên nền cỏ
            ic.Time = Lbl("", 10, "#ffffff"); ic.Time.style.whiteSpace = WhiteSpace.NoWrap; ic.Time.style.unityTextAlign = TextAnchor.UpperCenter; ic.Time.style.marginTop = 1;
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
            return IconArt.Skill(b.Id);
        }
    }
}
