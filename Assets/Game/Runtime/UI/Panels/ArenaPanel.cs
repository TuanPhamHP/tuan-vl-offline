using System;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Lôi Đài Tỉ Thí (luật ở Sim/Game.Duel.cs, số ở Core/Data/Arena.cs, chữ ở Core/Data/ArenaText.cs; bố cục theo
    /// docs/thiet-ke/giao-dien/loi-dai.md mục 4 đến 7). Ba màn trong một bảng:
    /// - Đầu quân: lần đầu mở khi đã đủ điều kiện và chưa chọn phe; hai thẻ phe, bấm nút phe thì hiện hộp xác nhận.
    /// - Bảng chính: đầu bảng là chân dung và thoại Lôi Đài Chủ theo trạng thái; trái là khối quân hàm và ô lượt có thưởng (chưa đủ
    ///   điều kiện thì thành "Chưa đầu quân" và danh sách điều kiện); phải là ba thẻ mức.
    /// - Kết quả: hiện ngay sau trận (DuelHud mở lại bảng), có dải thăng chức hoặc dải đủ lượt, nút Đấu tiếp và Rời đài.
    /// Bấm Thách đấu thì bảng đóng và DuelHud lo phần trong trận.
    /// </summary>
    public sealed class ArenaPanel : GearPanelBase
    {
        public override string Id => "arena";
        public override string Title => ArenaText.PANEL;
        public override float Width => 760;
        public override bool Themed => true;

        public const string TONG = "#d8432f", LIEU = "#3d6fd1", GOLD = "#e8c56a", NAME = "#f0d9a0";
        static readonly string[] TIER_COL = { "#6fbf7a", "#e0ac3f", "#ff5a4a" };
        public static string SideCol(string side) => side == Points.SIDE_LIEU ? LIEU : TONG;

        /// <summary>Phe đang chờ ở hộp xác nhận; null là chưa bấm</summary>
        string ask;
        /// <summary>Kết quả đã xem xong (bấm Đấu tiếp): về bảng chính dù LastDuel còn</summary>
        DuelResult seen;
        /// <summary>Thử: phái của đấu thủ do người chơi chọn; null là ngẫu nhiên trong các phái đã có bộ chiêu mới</summary>
        string foeSect;
        /// <summary>Công cụ chụp: ép hiện màn Đầu quân dù nhân vật chưa đủ điều kiện</summary>
        public static bool DevSide;

        public override void OnOpen(Game g) { base.OnOpen(g); ask = null; }

        static bool Eligible(Game g) => g.C.Lvl >= Arena.MIN_LVL && g.C.Fame >= Arena.MIN_FAME;

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect);
            if (g.LastDuel != null && g.LastDuel != seen) { RenderResult(g, g.LastDuel); return; }
            if (string.IsNullOrEmpty(c.Side) && (Eligible(g) || DevSide)) { RenderSide(g); AddMsg(); return; }
            RenderMain(g); AddMsg();
        }

        static Image Pic(string art, bool small, float w, float h)
        {
            var im = new Image { image = ItemArt.Get(art, small), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            im.style.width = w; im.style.height = h; im.style.flexShrink = 0; return im;
        }
        static VisualElement Box(string border, float a = 1)
        {
            var b = GearUi.El(); GearUi.Bg(b, Theme.BG2); GearUi.Bd(b, Theme.Col(border, a)); Radius(b, 3);
            b.style.paddingLeft = b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 8; return b;
        }
        static Label Wrap(Label l) { l.style.whiteSpace = WhiteSpace.Normal; return l; }
        static Label Badge(string side)
        {
            var b = Lbl(Points.SideName(side), 11, "#ffffff", true); b.style.paddingLeft = b.style.paddingRight = 6; b.style.backgroundColor = Theme.Col(SideCol(side)); Radius(b, 2); b.style.flexShrink = 0;
            return b;
        }

        /* =================== Đầu quân =================== */

        void RenderSide(Game g)
        {
            Body.Add(Lbl(ArenaText.SIDE_TITLE, 20, NAME, true));
            var sub = Wrap(Lbl(ArenaText.SIDE_SUB, 13, Theme.TX2)); sub.style.marginBottom = 8; Body.Add(sub);
            var row = Row(); row.style.alignItems = Align.Stretch; if (Tall) row.style.flexDirection = FlexDirection.Column;
            foreach (var side in new[] { Points.SIDE_TONG, Points.SIDE_LIEU })
            {
                string s = side, col = SideCol(side);
                var card = Box(col, 0.7f); card.style.flexGrow = 1; card.style.flexBasis = 0; card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
                if (side == Points.SIDE_TONG) { if (Tall) card.style.marginBottom = 8; else card.style.marginRight = 8; }
                var flag = Pic("cot_co_" + side, false, 84, 132); flag.style.marginRight = 10; card.Add(flag);
                var col2 = GearUi.El(); col2.style.flexGrow = 1; col2.style.flexShrink = 1; col2.style.minWidth = 0;
                var head = Row(); head.style.alignItems = Align.Center;
                var badge = Pic(Points.RankArt(side, 0), true, 30, 30); badge.style.marginRight = 6; head.Add(badge);
                head.Add(Lbl(ArenaText.SideFull(side), 19, col, true)); col2.Add(head);
                var intro = Wrap(Lbl(ArenaText.SideIntro(side), 13, Theme.TX1)); intro.style.marginTop = 4; col2.Add(intro);
                var warn = Lbl(ArenaText.SIDE_WARN, 12, Theme.BON); warn.style.marginTop = 4; col2.Add(warn);
                var b = Btn(ArenaText.SIDE_YES, () => { ask = s; Msg = null; Host.Refresh(); }, col, 14); b.style.marginTop = 8; b.style.height = 38; b.style.alignSelf = Align.FlexStart; b.style.minWidth = 130; col2.Add(b);
                card.Add(col2); row.Add(card);
            }
            Body.Add(row);
            if (ask == null) return;
            // Hộp xác nhận, phủ lên bảng
            string a = ask;
            Body.Add(Confirm($"{ArenaText.SIDE_YES} cho {ArenaText.SideFull(a)}?", ArenaText.SIDE_ASK_BODY, ArenaText.SIDE_YES, SideCol(a), ArenaText.SIDE_NO,
                () => { if (!g.ChooseSide(a)) Fail("Chưa đầu quân được."); ask = null; Host.Refresh(); }, () => { ask = null; Host.Refresh(); }));
        }

        /// <summary>Hộp xác nhận phủ kín vùng cha (cha phải là khối định vị): tiêu đề, thân, nút chính và nút phụ</summary>
        public static VisualElement Confirm(string title, string body, string yes, string yesCol, string no, Action onYes, Action onNo, bool noIsMain = false)
        {
            var veil = new VisualElement(); Abs(veil, 0, 0, 0, 0); veil.style.backgroundColor = new Color(0.01f, 0.03f, 0.04f, 0.82f); veil.style.alignItems = Align.Center; veil.style.justifyContent = Justify.Center;
            var box = Box(GOLD, 0.8f); box.style.minWidth = 300; box.style.maxWidth = 420; box.style.alignItems = Align.Center; GearUi.Bg(box, Theme.BG1);
            box.Add(Wrap(Lbl(title, 18, NAME, true)));
            var bl = Wrap(Lbl(body, 13, Theme.TX1)); bl.style.marginTop = 4; bl.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(bl);
            var acts = Row(); acts.style.marginTop = 12;
            var by = Btn(yes, onYes, noIsMain ? "#3a2222" : yesCol, 14); var bn = Btn(no, onNo, noIsMain ? "#2d3a22" : "#24201a", 14);
            foreach (var b in new[] { by, bn }) { b.style.minWidth = 120; b.style.height = 40; b.style.marginLeft = b.style.marginRight = 5; acts.Add(b); }
            box.Add(acts); veil.Add(box);
            return veil;
        }

        /* =================== Bảng chính =================== */

        void RenderMain(Game g)
        {
            var c = g.C; bool lvOk = c.Lvl >= Arena.MIN_LVL, fameOk = c.Fame >= Arena.MIN_FAME, joined = !string.IsNullOrEmpty(c.Side);
            double left = g.DuelLeft(); string block = g.DuelWhy();

            // Đầu bảng: chân dung tròn và thoại theo trạng thái
            string say = !lvOk ? string.Format(ArenaText.LOW_LVL, Fmt.Num(c.Lvl), Fmt.Num(Arena.MIN_LVL)) : !fameOk ? string.Format(ArenaText.LOW_FAME, Fmt.Num(Arena.MIN_FAME))
                : joined && left <= 0 ? string.Format(ArenaText.DAY_DONE, Fmt.Num(Arena.DAY_FIGHTS)) : c.Side == Points.SIDE_TONG ? ArenaText.HI_TONG : c.Side == Points.SIDE_LIEU ? ArenaText.HI_LIEU : ArenaText.HI_NONE;
            var top = Row(); top.style.alignItems = Align.Center; top.style.marginBottom = 8;
            var face = GearUi.El(); face.style.width = face.style.height = 54; face.style.flexShrink = 0; face.style.marginRight = 10; face.style.overflow = Overflow.Hidden; Radius(face, 27);
            GearUi.Bg(face, Theme.BG3); GearUi.Bd(face, Theme.Col(GOLD, 0.8f));
            var ph = Pic("npc_trinh_bat_thien_chan_dung", true, 54, 54); ph.scaleMode = ScaleMode.ScaleAndCrop; face.Add(ph); top.Add(face);
            var tc = GearUi.El(); tc.style.flexGrow = 1; tc.style.flexShrink = 1; tc.style.minWidth = 0;
            var nr = Row(); nr.style.alignItems = Align.Center; nr.Add(Lbl(ArenaText.NPC_NAME, 15, NAME, true)); var tt = Lbl(ArenaText.NPC_TITLE, 12, Theme.TX3); tt.style.marginLeft = 8; nr.Add(tt); tc.Add(nr);
            tc.Add(Wrap(Lbl(say, 13, Theme.TX1))); top.Add(tc); Body.Add(top);

            var cols = Row(); cols.style.alignItems = Align.Stretch; if (Tall) cols.style.flexDirection = FlexDirection.Column;
            var leftCol = GearUi.El(); leftCol.style.flexShrink = 0; if (Tall) leftCol.style.marginBottom = 8; else { leftCol.style.width = 230; leftCol.style.marginRight = 10; }

            /* ---- Khối quân hàm ---- */
            var rk = Box(joined ? SideCol(c.Side) : Theme.LINE, joined ? 0.7f : 1);
            if (!joined) { rk.Add(Lbl(ArenaText.NOT_JOINED, 16, Theme.TX3, true)); rk.style.opacity = 0.8f; }
            else
            {
                int rank = Points.TierAt(Points.RANK_MARKS, c.Merit); bool max = rank >= Points.RANKS.Length - 1;
                var rh = Row(); rh.style.alignItems = Align.Center;
                var ic = Pic(Points.RankArt(c.Side, rank), true, 46, 46); ic.style.marginRight = 8; rh.Add(ic);
                var rc = GearUi.El(); rc.style.flexGrow = 1; rc.style.minWidth = 0;
                rc.Add(Lbl(Points.RANKS[rank], 17, NAME, true)); var bd = Badge(c.Side); bd.style.alignSelf = Align.FlexStart; rc.Add(bd); rh.Add(rc); rk.Add(rh);
                var l1 = Lbl($"Công trạng tích lũy {Fmt.Num(c.Merit)}", 12, Theme.TX1); l1.style.marginTop = 6; rk.Add(l1);
                rk.Add(Lbl($"Điểm tích lũy chiến trường {Fmt.Num(c.MeritSpend)}", 12, Theme.OK));
                if (max) rk.Add(Lbl(ArenaText.TOP_RANK, 12, NAME));
                else
                {
                    double lo = Points.RANK_MARKS[rank], hi = Points.RANK_MARKS[rank + 1];
                    var bar = GearUi.Bar((float)((c.Merit - lo) / (hi - lo)), Theme.Col(GOLD), 5); bar.style.marginTop = 5; bar.style.flexGrow = 0; rk.Add(bar);
                    rk.Add(Lbl($"Tới {Points.RANKS[rank + 1]}: {Fmt.Num(c.Merit)}/{Fmt.Num(hi)}", 11, Theme.TX3));
                }
            }
            leftCol.Add(rk);

            /* ---- Ô lượt có thưởng, hoặc danh sách điều kiện khi chưa đủ ---- */
            var qt = Box(Theme.LINE); qt.style.marginTop = 6;
            if (!lvOk || !fameOk)
            {
                qt.Add(Lbl($"Cần cấp {Fmt.Num(Arena.MIN_LVL)}", 13, lvOk ? Theme.OK : Theme.NG, true));
                qt.Add(Lbl($"Cần {Fmt.Num(Arena.MIN_FAME)} danh vọng", 13, fameOk ? Theme.OK : Theme.NG, true));
            }
            else if (left > 0) qt.Add(Wrap(Lbl($"Trận có thưởng hôm nay: còn {Fmt.Num(left)}/{Fmt.Num(Arena.DAY_FIGHTS)}", 13, Theme.TX1, true)));
            else qt.Add(Wrap(Lbl(ArenaText.NO_QUOTA, 13, Theme.TX3)));
            leftCol.Add(qt); cols.Add(leftCol);

            /* ---- Ba thẻ mức ---- */
            var tiers = Row(); tiers.style.flexGrow = 1; tiers.style.flexShrink = 1; tiers.style.minWidth = 0; tiers.style.alignItems = Align.Stretch;
            bool locked = !lvOk || !fameOk;
            for (int i = 0; i < Arena.TIERS.Length; i++)
            {
                var t = Arena.TIERS[i]; int k = i; string tcol = locked ? Theme.TX4 : TIER_COL[i];
                var card = Box(Theme.LINE); card.style.flexGrow = 1; card.style.flexBasis = 0; card.style.minWidth = 0; if (i < Arena.TIERS.Length - 1) card.style.marginRight = 6;
                card.style.borderTopWidth = 3; card.style.borderTopColor = Theme.Col(tcol);
                // Một đến ba hình thoi theo độ khó
                var dm = Row(); dm.style.marginBottom = 4; dm.style.height = 10; dm.style.alignItems = Align.Center;
                for (int d = 0; d <= i; d++) { var q = GearUi.El(); q.style.width = q.style.height = 7; q.style.marginRight = 6; q.style.marginLeft = 2; q.style.backgroundColor = Theme.Col(tcol); q.style.rotate = new Rotate(45); dm.Add(q); }
                card.Add(dm);
                card.Add(Wrap(Lbl(t.Name, 15, locked ? Theme.TX3 : Theme.TX1, true)));
                var ds = Wrap(Lbl(ArenaText.TIER_DESC[i], 12, Theme.TX3)); ds.style.marginTop = 2; ds.style.flexGrow = 1; card.Add(ds);
                if (locked)
                {
                    if (!lvOk) card.Add(Lbl($"Cần cấp {Fmt.Num(Arena.MIN_LVL)}", 12, Theme.NG));
                    if (!fameOk) card.Add(Lbl($"Cần {Fmt.Num(Arena.MIN_FAME)} danh vọng", 12, Theme.NG));
                }
                else if (left > 0)
                {
                    var w = Lbl($"Thắng +{Fmt.Num(t.Merit)} công trạng", 13, Theme.BON, true); w.style.marginTop = 4; card.Add(Wrap(w));
                    card.Add(Wrap(Lbl($"Thua +{Fmt.Num(Arena.LOSE_MERIT)} công trạng, −{Fmt.Num(Arena.LOSE_FAME)} danh vọng", 11, Theme.TX3)));
                }
                else { var w = Wrap(Lbl(ArenaText.NO_CREDIT, 12, Theme.TX3)); w.style.marginTop = 4; card.Add(w); }
                var b = Btn(locked ? ArenaText.LOCKED_BTN : "Thách đấu", () =>
                {
                    Msg = null; Note = null;
                    if (!g.StartDuel(k, foeSect)) { Fail(g.DuelWhy() ?? "Chưa thách đấu được."); Host.Refresh(); return; }
                    seen = null; DuelHud.Show(App, g); App.Hud.Panels?.Close();
                }, locked ? "#24201a" : "#2d3a22", 14);
                b.style.marginTop = 6; b.style.height = 38; b.style.alignSelf = Align.Stretch;
                if (locked || block != null) { b.SetEnabled(false); b.style.opacity = 0.45f; }
                card.Add(b); tiers.Add(card);
            }
            cols.Add(tiers); Body.Add(cols);
            // Hàng thử: chọn phái của đấu thủ (phái chưa làm lại bộ chiêu thì đánh bằng chiêu kiểu cũ)
            if (!locked && joined)
            {
                var tr = Row(true); tr.style.marginTop = 8; tr.style.alignItems = Align.Center;
                var tl = Lbl("Thử, phái của đấu thủ:", 12, Theme.TX3); tl.style.marginRight = 6; tr.Add(tl);
                tr.Add(GearUi.Toggle("Ngẫu nhiên", foeSect == null, () => { foeSect = null; Host.Refresh(); }));
                foreach (var sid in Arena.SECTS) { string s0 = sid; tr.Add(GearUi.Toggle(Skills.SECTS[sid].Name, foeSect == sid, () => { foeSect = s0; Host.Refresh(); })); }
                Body.Add(tr);
            }
            { var rule = Lbl("Trên đài không dùng được thuốc sinh lực. Sát thương hai bên gây cho nhau đều giảm như nhau.", 12, Theme.TX3); rule.style.marginTop = 6; rule.style.whiteSpace = WhiteSpace.Normal; Body.Add(rule); }
            // Đang đứng trên đài (đã xem xong kết quả): nút Rời đài về lại chỗ cũ trong thành
            if (g.InArena && g.Duel == null)
            {
                var lv = Btn(ArenaText.LEAVE, () => { g.LeaveArena(); App.Hud.Panels?.Close(); }, "#24201a", 14); lv.style.marginTop = 8; lv.style.height = 36; lv.style.alignSelf = Align.FlexEnd; lv.style.minWidth = 130; Body.Add(lv);
            }
            // Lý do khác (đang ở ngoài thành, đang thử võ công…) không nằm trong chữ của thẻ
            if (!locked && joined && block != null) { var bl = Lbl(block, 13, Theme.NG); bl.style.marginTop = 6; Body.Add(bl); }
        }

        /* =================== Kết quả =================== */

        void RenderResult(Game g, DuelResult r)
        {
            var c = g.C; var t = Arena.TIERS[r.Tier]; string key = r.Why == "left" ? "quit" : r.Why;
            var box = GearUi.El(); box.style.alignItems = Align.Center; box.style.alignSelf = Align.Center; box.style.maxWidth = 420; box.style.width = Length.Percent(100);
            var title = Lbl(ArenaText.ResultTitle(r.Why), 34, r.Win ? GOLD : "#c98a82", true); title.style.letterSpacing = 3; box.Add(title);
            var line = Wrap(Lbl(string.Format(ArenaText.RESULT[key][Mathf.Clamp(r.Line, 0, ArenaText.RESULT[key].Length - 1)], r.Name), 13, Theme.TX1)); line.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(line);
            var who = Wrap(Lbl($"{r.Name} \"{r.Nick}\" · {t.Name}", 13, Theme.TX3)); who.style.marginTop = 4; who.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(who);

            var rw = Box(Theme.LINE); rw.style.marginTop = 8; rw.style.alignSelf = Align.Stretch; rw.style.alignItems = Align.Center;
            if (!r.Counted) rw.Add(Lbl(ArenaText.NO_CREDIT, 14, Theme.TX3));
            else
            {
                rw.Add(Lbl($"+{Fmt.Num(r.Merit)} công trạng", 16, Theme.BON, true));
                if (!r.Win) rw.Add(Lbl($"−{Fmt.Num(Arena.LOSE_FAME)} danh vọng", 14, Theme.NG, true));
            }
            box.Add(rw);
            if (r.Rank != null)
            {
                // Dải thăng chức màu phe, có quân hiệu mới
                var up = Row(); up.style.marginTop = 6; up.style.alignSelf = Align.Stretch; up.style.alignItems = Align.Center; up.style.justifyContent = Justify.Center;
                up.style.paddingTop = up.style.paddingBottom = 6; up.style.backgroundColor = Theme.Col(SideCol(c.Side), 0.35f); GearUi.Bd(up, Theme.Col(SideCol(c.Side))); Radius(up, 3);
                var ic = Pic(Points.RankArt(c.Side, Array.IndexOf(Points.RANKS, r.Rank)), true, 40, 40); ic.style.marginRight = 8; up.Add(ic);
                up.Add(Lbl(string.Format(ArenaText.PROMOTED, r.Rank), 17, "#ffffff", true)); box.Add(up);
            }
            if (r.DayDone)
            {
                var dd = Wrap(Lbl(string.Format(ArenaText.DAY_BONUS, Fmt.Num(Arena.DAY_FIGHTS), Fmt.Num(Arena.DAY_FAME)), 13, NAME, true)); dd.style.marginTop = 6; dd.style.unityTextAlign = TextAnchor.MiddleCenter;
                dd.style.alignSelf = Align.Stretch; dd.style.paddingTop = dd.style.paddingBottom = 5; dd.style.backgroundColor = Theme.Col(GOLD, 0.14f); box.Add(dd);
            }
            double left = g.DuelLeft();
            var ql = Lbl(left > 0 ? $"Trận có thưởng hôm nay: còn {Fmt.Num(left)}/{Fmt.Num(Arena.DAY_FIGHTS)}" : ArenaText.NO_QUOTA, 12, Theme.TX3); ql.style.marginTop = 6; box.Add(Wrap(ql));
            var acts = Row(); acts.style.marginTop = 10;
            var again = Btn(ArenaText.AGAIN, () => { seen = r; Host.Refresh(); }, "#2d3a22", 15); var leave = Btn(ArenaText.LEAVE, () => { seen = r; g.LeaveArena(); App.Hud.Panels?.Close(); }, "#24201a", 15);
            foreach (var b in new[] { again, leave }) { b.style.minWidth = 130; b.style.height = 42; b.style.marginLeft = b.style.marginRight = 5; acts.Add(b); }
            box.Add(acts); Body.Add(box);
        }
    }

    /// <summary>
    /// Phần trong trận lôi đài (loi-dai.md mục 6, 7): khối đối thủ giữa cạnh trên (nhãn phái, tên, cấp, thanh máu có phần trăm, đồng hồ
    /// m:ss, mười giây cuối đỏ), số đếm ngược lớn giữa màn trước trận, nút Bỏ cuộc nhỏ dưới khung người chơi kèm hộp xác nhận (trận
    /// không dừng khi hộp đang mở). Trong trận ẩn bảng nhiệm vụ, nhật ký, hàng icon menu (Hud.DuelMode). Cập nhật mỗi 100 ms; hết trận
    /// thì tự gỡ, hiện lại HUD và mở bảng Lôi đài để xem kết quả. Gốc HUD tính bằng đơn vị nhỏ trên điện thoại nên mọi khối tự phóng theo
    /// chiều cao màn hình như màn mở túi.
    /// </summary>
    public static class DuelHud
    {
        static VisualElement root;
        static App owner;

        public static void Show(App app, Game g)
        {
            Close(); var tree = app?.Hud?.Root; if (tree == null || g.Duel == null) return;
            owner = app; app.Hud.DuelMode(true);
            float th = tree.resolvedStyle.height, tw = tree.resolvedStyle.width;
            float k = float.IsNaN(th) || th <= 0 ? 1 : Quality.Touch ? Mathf.Clamp(th / 440, 1, 3.2f) : Mathf.Clamp(th / 760, 1, 1.6f);
            bool tall = th > tw;
            root = new VisualElement(); Abs(root, 0, 0, 0, 0); root.pickingMode = PickingMode.Ignore; UseBody(root);

            /* ---- Khối đối thủ ---- */
            var d0 = g.Duel; var sect = Skills.SECTS[d0.Sect];
            var holder = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(holder, 0, (tall ? 150 : 8) * k, 0); holder.style.alignItems = Align.Center;
            // Điện thoại ngang: lệch phải một chút để khỏi đè lên ba thanh của khung người chơi
            if (Quality.Touch && !tall && tw > 0) holder.style.paddingLeft = tw * 0.12f;
            var box = GearUi.El(); box.style.width = 250; box.style.paddingLeft = box.style.paddingRight = 10; box.style.paddingTop = 5; box.style.paddingBottom = 6;
            box.style.backgroundColor = new Color(0.02f, 0.05f, 0.06f, 0.82f); Radius(box, 4); GearUi.Bd(box, Theme.Col(ArenaPanel.GOLD, 0.45f));
            box.style.transformOrigin = new TransformOrigin(Length.Percent(50), 0, 0); box.style.scale = new Scale(new Vector3(k, k, 1));
            var head = Row(); head.style.alignItems = Align.Center;
            var tag = Lbl(sect?.Name ?? d0.Sect, 11, "#10161a", true); tag.style.paddingLeft = tag.style.paddingRight = 5; tag.style.backgroundColor = Theme.Col(sect?.C3 ?? ArenaPanel.GOLD); Radius(tag, 2); tag.style.marginRight = 6; head.Add(tag);
            var nm = Lbl(d0.Name, 15, ArenaPanel.NAME, true); nm.style.flexGrow = 1; nm.style.flexShrink = 1; nm.style.minWidth = 0; nm.style.overflow = Overflow.Hidden; nm.style.whiteSpace = WhiteSpace.NoWrap; head.Add(nm);
            head.Add(Lbl("Cấp " + Fmt.Num(g.C.Lvl), 12, Theme.TX3)); box.Add(head);
            var hpRow = Row(); hpRow.style.alignItems = Align.Center; hpRow.style.marginTop = 3;
            var hp = GearUi.Bar(1, Theme.Col(Theme.NG), 9); hpRow.Add(hp); var hpFill = hp[0];
            var pct = LblB("100%", 12, Theme.TX1); pct.style.marginLeft = 6; pct.style.minWidth = 34; pct.style.unityTextAlign = TextAnchor.MiddleRight; hpRow.Add(pct); box.Add(hpRow);
            var time = LblB("", 18, Theme.TX1); time.style.unityTextAlign = TextAnchor.MiddleCenter; time.style.marginTop = 1; box.Add(time);
            holder.Add(box); root.Add(holder);

            /* ---- Số đếm ngược giữa màn ---- */
            var count = LblB("", 96, ArenaPanel.GOLD); Abs(count, 0, 0, 0, 0); count.style.unityTextAlign = TextAnchor.MiddleCenter; count.pickingMode = PickingMode.Ignore;
            count.style.scale = new Scale(new Vector3(k, k, 1)); root.Add(count);

            /* ---- Nút Bỏ cuộc dưới khung người chơi, hộp xác nhận ---- */
            VisualElement confirm = null;
            var me = app.Hud.MeRect;
            var quit = Btn("Bỏ cuộc", null, "#3a2222", 12); quit.style.position = Position.Absolute; quit.style.left = me.width > 0 ? me.xMin + 4 : 12 * k; quit.style.top = (me.height > 0 ? me.yMax : 110 * k) + 6 * k;
            quit.style.height = 26; quit.style.paddingLeft = quit.style.paddingRight = 10; quit.style.transformOrigin = new TransformOrigin(0, 0, 0); quit.style.scale = new Scale(new Vector3(k, k, 1));
            quit.clicked += () =>
            {
                if (confirm != null || g.Duel == null) return;
                confirm = ArenaPanel.Confirm("Bỏ cuộc", ArenaText.QUIT_ASK, ArenaText.QUIT_YES, "#3a2222", ArenaText.QUIT_NO,
                    () => { g.ForfeitDuel(); confirm?.RemoveFromHierarchy(); confirm = null; }, () => { confirm?.RemoveFromHierarchy(); confirm = null; }, true);
                confirm.style.backgroundColor = new Color(0, 0, 0, 0.35f); confirm[0].style.scale = new Scale(new Vector3(k, k, 1));
                root.Add(confirm);
            };
            root.Add(quit); tree.Add(root);

            var mine = root;
            root.schedule.Execute(() =>
            {
                if (mine != root) return;
                var d = g.Duel;
                if (d == null) { Close(); app.Hud.Panels?.Open("arena"); return; }
                var mob = g.Mobs.Find(m => m.Id == d.MobId);
                if (mob != null) { float f = Mathf.Clamp01((float)(mob.Hp / mob.St.HpMax)); hpFill.style.width = Length.Percent(f * 100); pct.text = Mathf.CeilToInt(f * 100) + "%"; }
                int s = Mathf.Max(0, Mathf.CeilToInt((float)d.T)); time.text = $"{s / 60}:{s % 60:00}"; time.style.color = Theme.Col(s <= 10 ? Theme.NG : Theme.TX1);
                count.text = d.Wait > 0 ? Mathf.CeilToInt((float)d.Wait).ToString() : "";
            }).Every(100);
        }

        public static void Close() { root?.RemoveFromHierarchy(); root = null; owner?.Hud?.DuelMode(false); owner = null; }
    }
}
