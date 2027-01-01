using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab Nhiệm vụ của bảng Thế Giới (giao-dien/the-gioi.md mục 2): danh sách việc bên trái, chi tiết bên phải (màn dọc: chi tiết ngay dưới
    /// danh sách). Chính tuyến: mỗi chuỗi cốt truyện một đầu mục kèm số hồi, chuỗi xong hẳn thu còn một dòng xanh, việc kế tiếp chưa mở hiện mờ
    /// kèm việc phải xong trước, "Xem việc đã xong" cuối danh sách. Phụ tuyến: việc ở các thành và dòng khác, trống thì hiện lời trống giữa
    /// bảng. Hằng ngày: Truy nã, Việc sư môn, Đưa thư cho Dã Tẩu, mỗi việc ghi số lần hôm nay. Logic của bảng Nhiệm vụ cũ (QCard, QRow,
    /// SectCard, Reward, việc đã xong) giữ nguyên ý nghĩa, chỉ đổi cách bày; phần thưởng thành ô tranh.
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Số việc thế giới nhận được hiện trong danh sách; nhiều hơn thì chỉ ghi số còn lại (như bảng cũ)</summary>
        const int WORLD_MAX = 8;
        /// <summary>Truy nã mở từ cấp này, như dấu "!" của Bộ đầu (Game.Quest.cs) và Bot.BOUNTY_LVL</summary>
        const double BOUNTY_OPEN = 5;
        /// <summary>Danh sách Chính tuyến đang hiện việc đã xong thay cho việc đang làm</summary>
        static bool showDone;

        /// <summary>Một dòng của danh sách: đầu chuỗi (Head), việc (Key), hay dòng ghi chú (Note); Doing là việc đang làm (chọn trước khi mở bảng)</summary>
        sealed class Entry
        {
            public string Key, Name, Sub, SubCol, Right, RightCol; public bool Head, Note, Dim, Doing;
            /// <summary>Nút Auto ở cuối dòng Hằng ngày (chủ dự án 31/12/2026, thay các nút Bắt đầu của bảng theo dõi đã ẩn): bấm gọi Auto; AutoOn là đang chạy (nút ghi Dừng)</summary>
            public Action Auto; public bool AutoOn;
            /// <summary>Chữ nút khi AutoOn: "Dừng" cho chế độ tự làm, "Tắt" cho công tắc đưa thư</summary>
            public string AutoOnText = "Dừng";
        }

        /// <summary>Chi tiết một việc: tên, người giao, lời giao, các bước (chữ, 0 chưa tới, 1 đang làm, 2 xong, tiến độ), lời thêm, quà, dòng kèm theo, dòng phụ, chân bảng</summary>
        sealed class Det
        {
            public string Title, Giver, Quote, Say, Extra, Info;
            public readonly List<(string Text, int St, string Prog)> Steps = new List<(string, int, string)>();
            public readonly List<Gift> Gifts = new List<Gift>();
            public readonly Foot Foot = new Foot();
        }

        void NhiemVu(Game g, VisualElement content)
        {
            int sub = SubOf[T_NV];
            var list = sub == S_CHINH ? (showDone ? DoneList(g) : Chinh(g)) : sub == S_PHU ? Phu(g) : Ngay(g);
            // Việc đang chọn của tab con: giữ trong phiên; mất (đã trả, đổi tab) thì chọn việc đang làm đầu tiên, không có thì dòng đầu
            string sel = SelOf[sub], first = null, doing = null; bool found = false;
            foreach (var e in list) if (e.Key != null) { first ??= e.Key; if (e.Key == sel) found = true; if (doing == null && e.Doing) doing = e.Key; }
            if (!found) sel = SelOf[sub] = doing ?? first;
            if (sub == S_PHU && first == null) { content.Add(Empty()); return; }
            var det = sel != null ? Detail(g, sel) : null;

            if (tall)
            {
                // Màn dọc: danh sách, "Xem việc đã xong", rồi chi tiết ngay dưới; chỉ phần này cuộn, chân bảng đứng yên
                var sc = ScrollBox(); listSc = sc;
                var inner = GearUi.El(); inner.style.paddingLeft = inner.style.paddingRight = d.Pad; inner.style.paddingTop = 4; inner.style.paddingBottom = d.Pad;
                foreach (var e in list) inner.Add(EntryEl(e, sel));
                if (sub == S_CHINH) inner.Add(DoneLink(g));
                VisualElement body = null;
                if (det != null) { inner.Add(Hr(10)); body = DetEl(det); body.style.paddingLeft = body.style.paddingRight = 0; inner.Add(body); }
                sc.Add(inner); content.Add(sc);
                content.Add(FootEl(det?.Foot ?? new Foot()));
                if (toDetail && body != null)
                {
                    toDetail = false; var b0 = body;
                    sc.schedule.Execute(() => sc.ScrollTo(b0)).StartingIn(30);
                }
                else UiB.Restore(sc, listKeep);
                return;
            }

            var row = GearUi.El(); row.style.flexDirection = FlexDirection.Row; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0; row.style.alignItems = Align.Stretch;
            var lc = GearUi.El(); lc.style.width = d.ListW; lc.style.flexShrink = 0; lc.style.borderRightWidth = 1; lc.style.borderRightColor = Theme.Col(LINE);
            lc.style.paddingLeft = lc.style.paddingRight = d.Pad - 2; lc.style.paddingTop = d.Pad; lc.style.paddingBottom = d.Pad - 4;
            var ls = ScrollBox(); listSc = ls;
            foreach (var e in list) ls.Add(EntryEl(e, sel));
            lc.Add(ls);
            if (sub == S_CHINH) lc.Add(DoneLink(g));
            row.Add(lc);
            var dc = GearUi.El(); dc.style.flexGrow = 1; dc.style.flexShrink = 1; dc.style.flexBasis = 0; dc.style.minWidth = 0; dc.style.minHeight = 0;
            var ds = ScrollBox(); detSc = ds;
            if (det != null) ds.Add(DetEl(det));
            dc.Add(ds);
            dc.Add(FootEl(det?.Foot ?? new Foot()));
            row.Add(dc);
            content.Add(row);
            UiB.Restore(ls, listKeep); UiB.Restore(ds, detKeep);
        }

        /* =================== Danh sách =================== */

        /// <summary>Đầu chuỗi: tên vàng (xong hẳn thì xanh), số hồi đã xong bên phải</summary>
        static Entry HeadE(string name, int done, int total) =>
            new Entry { Head = true, Name = name, SubCol = done == total ? Theme.SETC : "#e8c46a", Right = $"{Fmt.Num(done)}/{Fmt.Num(total)} hồi" };

        /// <summary>Lý do việc chưa nhận được: việc đứng trước chưa trả, hay chưa đủ cấp</summary>
        static bool AfterLock(Game g, QuestDef q) => g.AfterWait(q) != null;
        static string AfterName(Game g, QuestDef q) { var w = g.AfterWait(q); return Quests.QUEST[w]?.Name ?? w; }

        /// <summary>Một việc trong danh sách: đang làm (tiến độ bước, hay xong chờ trả), nhận được ("Mới"), chưa mở (mờ, "Khóa")</summary>
        static Entry QE(Game g, QuestDef q)
        {
            var c = g.C; var st = c.Quests[q.Id]; var e = new Entry { Key = "q:" + q.Id, Name = q.Name };
            if (st != null)
            {
                e.Doing = true;
                if (g.QuestReady(q.Id)) { e.Sub = Quests.NpcName(Quests.ToOf(q)) + " đang ngóng"; e.SubCol = Theme.OK; e.Right = "Xong"; e.RightCol = Theme.OK; }
                else { e.Sub = "Đang làm · " + Quests.NpcName(q.Giver); var s = g.Qstep(q.Id); e.Right = s != null ? $"{Fmt.Num(st.N)}/{Fmt.Num(s.Need)}" : ""; e.RightCol = GOLD; }
            }
            else if (g.CanAccept(q.Id)) { e.Sub = "Nhận được · cấp " + Fmt.Num(q.Lvl); e.Right = "Mới"; e.RightCol = GOLD; }
            else { e.Dim = true; e.Sub = AfterLock(g, q) ? "Mở sau " + AfterName(g, q) : "Cấp " + Fmt.Num(q.Lvl) + " hẵng tới"; e.Right = "Khóa"; e.RightCol = LOCK; }
            return e;
        }

        /// <summary>
        /// Chính tuyến: chuỗi chính của thế giới cũ (khi chưa tắt), rồi mỗi chuỗi cốt truyện (QuestDef.Arc) một đầu mục kèm số hồi; trong chuỗi là
        /// việc đang làm, việc nhận được, và một việc kế tiếp chưa mở. Chuỗi chưa chạm tới cũng hiện, kèm việc đầu còn khóa (chủ dự án 26/12/2026:
        /// việc chưa nhận phải hiện ra để biết đường mà nhận); chuỗi xong hẳn chỉ còn đầu mục xanh
        /// </summary>
        List<Entry> Chinh(Game g)
        {
            var c = g.C; var r = new List<Entry>();
            if (!World.QuestsOff && Quests.MAIN.Count > 0)
            {
                int done = 0; foreach (var q in Quests.MAIN) if (g.IsDone(q.Id)) done++;
                r.Add(HeadE("Chính tuyến", done, Quests.MAIN.Count));
                foreach (var id in g.ActiveQuests()) if (Quests.QUEST[id].Line == "main") r.Add(QE(g, Quests.QUEST[id]));
                var nx = g.NextMain(); if (nx != null && c.Quests[nx.Id] == null) r.Add(QE(g, nx));
            }
            foreach (var arc in Quests.ARCS)
            {
                int total = 0, done = 0; var doing = new List<QuestDef>(); var open = new List<QuestDef>(); var shut = new List<QuestDef>();
                foreach (var q in Quests.QUESTS)
                {
                    if (q.Line != "arc" || Quests.ArcOf(q) != arc) continue; total++;
                    if (g.IsDone(q.Id)) done++; else if (c.Quests[q.Id] != null) doing.Add(q); else if (g.CanAccept(q.Id)) open.Add(q); else if (World.QuestOpen(q)) shut.Add(q);
                }
                if (done == 0 && doing.Count == 0 && open.Count == 0 && shut.Count == 0) continue;
                r.Add(HeadE(arc, done, total));
                if (done == total) continue;
                foreach (var q in doing) r.Add(QE(g, q));
                foreach (var q in open) r.Add(QE(g, q));
                // Việc kế tiếp chưa mở: việc nối sau việc đang làm, không có thì nối sau việc nhận được, rồi việc mà việc đứng trước đã trả; không có
                // thì việc đầu tiên chưa mở của chuỗi
                QuestDef next = shut.Find(q => doing.Exists(x => x.Id == q.After)) ?? shut.Find(q => open.Exists(x => x.Id == q.After))
                    ?? shut.Find(q => string.IsNullOrEmpty(q.After) || g.IsDone(q.After)) ?? (shut.Count > 0 ? shut[0] : null);
                if (next != null) r.Add(QE(g, next));
            }
            return r;
        }

        /// <summary>Việc đã xong, mới nhất trước (như bảng cũ): tên, chuỗi hay dòng của việc</summary>
        static List<Entry> DoneList(Game g)
        {
            var c = g.C; var r = new List<Entry>();
            for (int i = c.Qdone.Count - 1; i >= 0; i--)
            {
                var q = Quests.QUEST[c.Qdone[i]]; if (q == null) continue;
                r.Add(new Entry { Key = "d:" + q.Id, Name = q.Name, Sub = q.Line == "arc" ? Quests.ArcOf(q) : Quests.LineName(q.Line), Right = "Xong", RightCol = Theme.TX3 });
            }
            return r;
        }

        /// <summary>
        /// Phụ tuyến: việc thế giới đang làm, việc nhận được ở các thành (cấp cao trước, tối đa WORLD_MAX), mỗi chuỗi danh vọng ba phe một đầu mục
        /// với mọi việc chưa xong (đang làm, nhận được, còn khóa kèm lý do: chủ dự án 26/12/2026 muốn việc chưa nhận hiện hết để biết đường mà
        /// nhận), rồi dòng khác đang làm
        /// </summary>
        static List<Entry> Phu(Game g)
        {
            var r = new List<Entry>(); var ids = g.ActiveQuests();
            var world = g.Available("world").OrderByDescending(q => q.Lvl).ToList();
            bool anyWorld = world.Count > 0;
            foreach (var id in ids) if (Quests.QUEST[id].Line == "world") anyWorld = true;
            if (anyWorld)
            {
                r.Add(new Entry { Head = true, Name = "Thế giới", SubCol = "#e8c46a", Right = world.Count > 0 ? $"{Fmt.Num(world.Count)} việc chờ ở các thành" : null });
                foreach (var id in ids) if (Quests.QUEST[id].Line == "world") r.Add(QE(g, Quests.QUEST[id]));
                for (int i = 0; i < world.Count && i < WORLD_MAX; i++) r.Add(QE(g, world[i]));
                if (world.Count > WORLD_MAX) r.Add(new Entry { Note = true, Name = $"Còn {Fmt.Num(world.Count - WORLD_MAX)} việc cấp thấp hơn, dạo một vòng trong thành là có người nhờ." });
            }
            // Danh vọng ba phe: chuỗi dẫn nhập rồi việc lặp ngày, tuần; việc khóa ghi lý do của lõi (Game.DvAcceptWhy) thay vì cấp
            var dvArcs = new List<string>();
            foreach (var q in Quests.QUESTS) if (DanhVong.Is(q) && World.QuestOpen(q) && !dvArcs.Contains(Quests.ArcOf(q))) dvArcs.Add(Quests.ArcOf(q));
            foreach (var arc in dvArcs)
            {
                var rows = new List<Entry>(); int total = 0, done = 0;
                foreach (var q in Quests.QUESTS)
                {
                    if (!DanhVong.Is(q) || Quests.ArcOf(q) != arc || !World.QuestOpen(q)) continue; total++;
                    if (g.IsDone(q.Id)) { done++; continue; }
                    var e = QE(g, q);
                    if (e.Dim) e.Sub = g.C.Lvl < q.Lvl ? "Cấp " + Fmt.Num(q.Lvl) + " hẵng tới" : g.DvAcceptWhy(q) ?? e.Sub;
                    rows.Add(e);
                }
                if (rows.Count == 0) continue;
                r.Add(HeadE(arc, done, total)); r.AddRange(rows);
            }
            bool other = false;
            foreach (var id in ids)
            {
                var l = Quests.QUEST[id].Line; if (l == "main" || l == "arc" || l == "world" || l == DanhVong.LINE) continue;
                if (!other) { other = true; r.Add(new Entry { Head = true, Name = "Việc linh tinh", SubCol = "#e8c46a" }); }
                r.Add(QE(g, Quests.QUEST[id]));
            }
            return r;
        }

        /// <summary>Dòng phụ của việc hằng ngày đã làm đủ số lần hôm nay</summary>
        const string DONE_DAY = "Đủ rồi, mai tiếp";

        /// <summary>
        /// Hằng ngày: Truy nã quái, Truy nã sát thủ, Việc sư môn, Đưa thư cho Dã Tẩu, Võ Lâm Sứ Giả, Thương Hội; bên phải là số lần hôm nay trên số
        /// lần tối đa. Truy nã quái, sát thủ, việc sư môn có nút Auto bật tắt tự làm (App.ToggleHunt, ToggleKiller, ToggleSect như các nút Bắt đầu
        /// của bảng theo dõi cũ); đưa thư có nút Auto bật tắt BotCfg.LetterJobs (như công tắc ở Cài đặt)
        /// </summary>
        List<Entry> Ngay(Game g)
        {
            var c = g.C; var b = c.Bounty; var r = new List<Entry>(); var bot = App?.B;
            var e = new Entry { Key = "bounty", Name = "Truy nã quái", Right = Fmt.Num(g.BountyToday()), RightCol = GOLD };
            if (c.Lvl < BOUNTY_OPEN) { e.Sub = "Cấp " + Fmt.Num(BOUNTY_OPEN) + " hẵng tới"; e.Dim = true; }
            else if (b.On && b.N >= b.Need) { e.Sub = "Đủ số, về trả"; e.SubCol = Theme.OK; e.Doing = true; }
            else if (b.On) { e.Sub = "Đang lùng " + (World.MOBS[b.Mob]?.Name ?? ""); e.Doing = true; }
            else e.Sub = "Chưa nhận";
            if (c.Lvl >= BOUNTY_OPEN && bot != null) { e.Auto = () => App.ToggleHunt(); e.AutoOn = bot.Hunt; }
            r.Add(e);

            // Truy nã sát thủ: dòng của tab Truy nã ở bảng theo dõi cũ; Auto đi một lượt rồi làm tiếp việc cũ (Bot.StartKiller)
            double st = g.StState; bool kOpen = SatThu.KillerOpen(c.Epoch);
            e = new Entry { Key = "killer", Name = "Truy nã sát thủ" };
            if (c.Lvl < SatThu.LVL_MIN) { e.Sub = "Cấp " + Fmt.Num(SatThu.LVL_MIN) + " hẵng tới"; e.Dim = true; }
            else if (st == 2) { e.Sub = "Đã hạ, về Bộ đầu trả"; e.SubCol = Theme.OK; e.Doing = true; }
            else if (st == 1) { e.Sub = "Đang lùng " + g.StKillerName; e.Doing = true; }
            else e.Sub = kOpen ? "Bộ đầu đang công bố" : "Chưa tới giờ công bố";
            if (c.Lvl >= SatThu.LVL_MIN && bot != null && (bot.KillerRun || st >= 1 || kOpen)) { e.Auto = () => App.ToggleKiller(); e.AutoOn = bot.KillerRun; }
            r.Add(e);

            var sm = g.Sumon; var t = g.SectTaskNow;
            e = new Entry { Key = "sect", Name = "Việc sư môn", Right = $"{Fmt.Num(Economy.SUMON_DAILY - g.SectTaskLeft)}/{Fmt.Num(Economy.SUMON_DAILY)}", RightCol = GOLD };
            if (!g.SectTaskOpen) { e.Sub = "Chưa có sư phụ"; e.Dim = true; }
            else if (g.SectTaskReady) { e.Sub = "Đủ số, về trả"; e.SubCol = Theme.OK; e.Doing = true; }
            else if (t != null) { e.Sub = "Đang chạy việc"; e.Doing = true; }
            else e.Sub = g.SectTaskLeft > 0 ? "Chưa nhận" : DONE_DAY;
            if (g.SectTaskOpen && bot != null) { e.Auto = () => App.ToggleSect(); e.AutoOn = bot.SectRun; }
            r.Add(e);

            e = new Entry { Key = "letter", Name = "Đưa thư cho Dã Tẩu", Right = $"{Fmt.Num(g.DuaThuDone())}/{Fmt.Num(DuaThu.PER_DAY)}", RightCol = GOLD };
            if (!g.DuaThuOpen()) { e.Sub = "Dã Tẩu chưa tin bạn"; e.Dim = true; }
            else if (g.DuaThuTo() != null) { e.Sub = "Thư còn trong ngực áo"; e.Doing = true; }
            else e.Sub = g.DuaThuDone() >= DuaThu.PER_DAY ? DONE_DAY : "Chưa nhận";
            // Đưa thư không có chế độ tự làm riêng: Auto là công tắc BotCfg.LetterJobs (auto đang bật thì rảnh tay đi đưa thư), như ở Cài đặt
            if (g.DuaThuOpen() && c.Bot != null) { var cfg = c.Bot; e.Auto = () => cfg.LetterJobs = !cfg.LetterJobs; e.AutoOn = cfg.LetterJobs; e.AutoOnText = "Tắt"; }
            r.Add(e);

            // Trồng cây (Game.Plant.cs): số cây đã thu hôm nay trên tổng số cây mỗi ngày của ba loại; Auto tự trồng và thu (Bot.StartPlant, 01/01/2027)
            double hv = 0, cap = 0, ripe = 0, grow = 0, minLvl = double.MaxValue;
            foreach (var pd in Plants.ALL) { hv += g.PlantHarvested(pd.Id); cap += pd.DayCap; minLvl = Math.Min(minLvl, pd.MinLvl); }
            foreach (var x in c.Plants) if (x.Done <= 0) { if (g.PlantStage(x) == 3) ripe++; else grow++; }
            e = new Entry { Key = "plant", Name = "Trồng cây", Right = $"{Fmt.Num(hv)}/{Fmt.Num(cap)}", RightCol = GOLD };
            if (c.Lvl < minLvl) { e.Sub = "Cấp " + Fmt.Num(minLvl) + " hẵng trồng"; e.Dim = true; }
            else if (ripe > 0) { e.Sub = $"{Fmt.Num(ripe)} cây đã chín, tới thu"; e.SubCol = Theme.OK; e.Doing = true; }
            else if (grow > 0) { e.Sub = $"{Fmt.Num(grow)} cây đang lớn"; e.Doing = true; }
            else e.Sub = hv >= cap ? DONE_DAY : "Chưa trồng";
            if (c.Lvl >= minLvl && bot != null) { e.Auto = () => App.TogglePlant(); e.AutoOn = bot.PlantRun; }
            r.Add(e);
            // Võ Lâm Sứ Giả, Thương Hội (QuestsPanel.SuGia.cs)
            NgayDaily(g, r);
            return r;
        }

        /// <summary>Một dòng danh sách: đầu chuỗi, dòng ghi chú, hay thẻ việc (tên, dòng phụ, số bên phải; đang chọn thì nền vàng mờ viền vàng)</summary>
        VisualElement EntryEl(Entry e, string sel)
        {
            if (e.Head)
            {
                var h = Row(); h.style.justifyContent = Justify.SpaceBetween; h.style.marginTop = 2; h.style.marginBottom = d.RowGap; h.style.paddingLeft = h.style.paddingRight = 2;
                var n = Lbl(e.Name, d.FArc, e.SubCol, true); n.style.flexShrink = 1; h.Add(n);
                if (e.Right != null) { var rr = Lbl(e.Right, d.FSmall + 1, Theme.TX3); rr.style.flexShrink = 0; rr.style.marginLeft = 8; rr.style.whiteSpace = WhiteSpace.NoWrap; h.Add(rr); }
                return h;
            }
            if (e.Note) { var n = Lbl(e.Name, d.FSmall, Theme.TX3); n.style.marginBottom = d.RowGap; n.style.paddingLeft = 2; return n; }
            bool on = e.Key == sel;
            var r = Row(); r.pickingMode = PickingMode.Position; r.style.minHeight = d.Row; r.style.flexShrink = 0; r.style.marginBottom = d.RowGap;
            r.style.paddingLeft = 12; r.style.paddingRight = 12; r.style.paddingTop = r.style.paddingBottom = 4; Radius(r, 2);
            if (on) { r.style.backgroundColor = Theme.Col(GOLD, 0.12f); GearUi.Bd(r, Theme.Col(GOLD2)); }
            else { r.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(r, Theme.Col(ROW_BD)); }
            var mid = GearUi.El(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minWidth = 0;
            var nm = Lbl(e.Name, d.FName, on ? "#fff6d8" : NAME, true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; nm.style.textOverflow = TextOverflow.Ellipsis; mid.Add(nm);
            if (e.Sub != null) { var sb = Lbl(e.Sub, d.FSmall, e.SubCol ?? Theme.TX3); sb.style.whiteSpace = WhiteSpace.NoWrap; sb.style.overflow = Overflow.Hidden; sb.style.textOverflow = TextOverflow.Ellipsis; mid.Add(sb); }
            r.Add(mid);
            if (!string.IsNullOrEmpty(e.Right)) { var rt = Lbl(e.Right, d.FRight, e.RightCol ?? GOLD, true); rt.style.flexShrink = 0; rt.style.marginLeft = 8; rt.style.whiteSpace = WhiteSpace.NoWrap; r.Add(rt); }
            if (e.Auto != null)
            {
                // Nút Auto cuối dòng: đang chạy thì nền đỏ sẫm, viền xanh, chữ Dừng (Tắt); bấm không chọn dòng (chặn sự kiện lan lên hàng)
                var fn = e.Auto;
                var ab = Btn(e.AutoOn ? e.AutoOnText : "Auto", () => { fn(); Host.Refresh(); }, e.AutoOn ? "#4a2420" : "#2d3a22", d.FSmall + 1);
                ab.style.flexShrink = 0; ab.style.marginLeft = 10; ab.style.marginRight = 0; ab.style.minWidth = sheet ? 54 : 64; ab.style.height = Mathf.Round(d.Row * 0.62f);
                ab.style.paddingTop = ab.style.paddingBottom = 0;
                if (e.AutoOn) GearUi.Bd(ab, Theme.Col(Theme.OK));
                ab.RegisterCallback<PointerDownEvent>(ev => ev.StopPropagation()); ab.RegisterCallback<PointerUpEvent>(ev => ev.StopPropagation());
                r.Add(ab);
            }
            if (e.Dim) r.style.opacity = 0.55f;
            var key = e.Key; int sub = SubOf[T_NV];
            r.AddManipulator(new Clickable(() => { if (SelOf[sub] == key) return; SelOf[sub] = key; toDetail = tall; Host.Refresh(); }));
            return r;
        }

        /// <summary>"Xem việc đã xong (n)" cuối danh sách Chính tuyến (như bảng cũ, bấm lần nữa thì ẩn)</summary>
        VisualElement DoneLink(Game g)
        {
            var l = Lbl("<u>" + (showDone ? "Ẩn" : "Xem") + $" việc đã xong ({Fmt.Num(g.C.Qdone.Count)})</u>", d.FText, Theme.TX2);
            l.pickingMode = PickingMode.Position; l.style.flexShrink = 0; l.style.marginTop = 8; l.style.paddingLeft = 4; l.style.paddingTop = l.style.paddingBottom = 4; l.style.alignSelf = Align.FlexStart;
            l.AddManipulator(new Clickable(() => { showDone = !showDone; SelOf[S_CHINH] = null; Host.Refresh(); }));
            return l;
        }

        /// <summary>Phụ tuyến trống: icon Thế Giới, lời trống giữa bảng (mục 2 của tài liệu)</summary>
        VisualElement Empty()
        {
            var box = GearUi.El(); box.style.flexGrow = 1; box.style.justifyContent = Justify.Center; box.style.alignItems = Align.Center; box.style.paddingLeft = box.style.paddingRight = d.Pad * 2;
            box.style.paddingBottom = d.Pad * 2;
            float s = sheet ? 70 : 104;
            var ic = new Image { image = IconArt.Hud("quests"), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; ic.style.width = ic.style.height = s; box.Add(ic);
            var t = Lbl("Hôm nay không ai nhờ gì", d.FEmpty, "#f3cf7a", true); t.style.marginTop = 10; t.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(t);
            var p = Lbl("Bà con tự tìm được gà lạc, tự đòi được nợ. Giang hồ yên bình đến đáng ngờ. Có việc mới thì tên người nhờ sẽ hiện ở đây.", d.FText + 1, Theme.TX2);
            p.style.marginTop = 6; p.style.maxWidth = sheet ? 380 : 470; p.style.unityTextAlign = TextAnchor.UpperCenter; box.Add(p);
            return box;
        }

        /* =================== Chi tiết =================== */

        Det Detail(Game g, string key)
        {
            if (key == "bounty") return BountyDet(g);
            if (key == "killer") return KillerDet(g);
            if (key == "sect") return SectDet(g);
            if (key == "letter") return LetterDet(g);
            if (key == "plant") return PlantDet(g);
            if (key == "sugia") return SgDet(g);
            if (key == "thuonghoi") return ThDet(g);
            var q = Quests.QUEST[key.Substring(2)]; if (q == null) return null;
            return key.StartsWith("d:", StringComparison.Ordinal) ? DoneDet(g, q) : QuestDet(g, q);
        }

        /// <summary>" ở Biện Kinh": thành NPC đứng, luôn ghi để biết đường đi (như bảng cũ)</summary>
        static string Where(string npc) { var n = World.Npc(npc); return n == null ? "" : " ở " + (World.MAP[n.Map]?.Name ?? n.Map); }
        static string MapName(string map) => map == null ? "" : World.MAP[map]?.Name ?? map;
        /// <summary>Người giao truy nã ở thành gần nhất (Bộ đầu ở thành JX2, Bổ đầu Hàn Thiết ở thế giới cũ)</summary>
        static NpcDef BountyNpc(Game g) => World.NpcOfRole(World.TownWith(g.Map.Def.Id, "bounty"), "bounty");

        /// <summary>Dòng kèm theo dưới hàng ô quà: tiền và tinh thiết chưa có tranh (giao-dien/tranh-trang-bi.md mục Chưa chốt) nên ghi bằng chữ</summary>
        static string Extra(double money, double iron)
        {
            if (money > 0 && iron > 0) return $"Dúi thêm {Fmt.Money(money)} và {Fmt.Num(iron)} tinh thiết.";
            if (money > 0) return $"Dúi thêm {Fmt.Money(money)}.";
            return iron > 0 ? $"Dúi thêm {Fmt.Num(iron)} tinh thiết." : null;
        }

        static Gift XpGift(double xp) { var gf = GiftOf(ItemArt.KinhNghiem(true), "Kinh nghiệm", xp, BD_XP); gf.NoNum = !(xp > 0); return gf; }
        /// <summary>Ô n Túi Quà Võ Lâm, viền màu phẩm chất, chạm mở thẻ món (túi qua trần ngày, Game.TuiQua.cs)</summary>
        static Gift TqGift(double n) { var lk = ItemLooks.Goods(TuiQua.ID); var gf = GiftOf(ItemArt.Goods(TuiQua.ID, true), lk?.Name ?? "Túi Quà Võ Lâm", n, Theme.QHex(lk?.Quality ?? 0)); gf.Goods = TuiQua.ID; return gf; }

        /// <summary>Thưởng khi trả một việc (như Game.TurnIn): kinh nghiệm, linh thạch khóa, bình máu hợp cấp hồi, danh vọng, một món trang bị; tiền và tinh thiết ghi bằng chữ</summary>
        static void QuestGifts(Game g, QuestDef q, Det t)
        {
            // Nhiệm vụ danh vọng ba phe (Game.DanhVong.cs): kinh nghiệm JX2 quy theo cấp của việc dẫn nhập, danh vọng phe khi mở hay mỗi lần trả việc lặp
            var dv = DanhVong.Meta(q.Id);
            if (dv != null)
            {
                if (dv.Jx2Xp > 0) t.Gifts.Add(XpGift(WorldBoss.Xp(dv.Jx2Xp, g.C.Lvl, g.C.Rebirth)));
                double dn = dv.Opens ? DanhVong.OPEN_GAIN : dv.Repeat ? DanhVong.TASK_GAIN : 0;
                if (dn > 0) t.Gifts.Add(GiftOf(ItemArt.DanhVong(true), DanhVong.FACTIONS[dv.Faction].Name, dn, BD_FAME));
                return;
            }
            int mi = Quests.MAIN.IndexOf(q); double stone = mi >= 0 ? Economy.StoneQuest(mi) : 1; int pt = Economy.PotQuestT(q.Lvl);
            if (q.Xp > 0) t.Gifts.Add(XpGift(q.Xp));
            if (stone > 0) t.Gifts.Add(GiftOf(ItemArt.LinhThachKhoa, "LT khóa", stone, BD_LSK));
            if ((q.Pots ?? 0) > 0) t.Gifts.Add(GiftOf(ItemArt.Pot("hp", pt, true), Economy.POTS["hp"][pt].Name, q.Pots.Value, BD_POT));
            // Danh vọng khi trả cộng phần cố định của các bước, lựa chọn (Game.QuestFame); việc cũ chỉ có phần khi trả
            double qf = g.QuestFame(q); if (qf > 0) t.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", qf, BD_FAME));
            // Món JX2 tặng khi trả (QuestDef.Gift, theo giới tính): ô hiện icon client, chạm mở thẻ món mẫu
            foreach (var gt in g.QuestGiftTpls(q)) t.Gifts.Add(GearGift(g, gt, Items.FromTpl(gt, 0, g.C.Sect).Q, q.Name));
            if (q.ItemQ.HasValue)
            {
                // Món trang bị sinh lúc trả (vũ khí hay áo theo thứ tự hồi, cấp nhân vật, phái); ô hiện tranh lớp nền cùng ô, bậc tranh, viền màu phẩm chất
                var c = g.C; bool weapon = (mi + 1) % 2 != 0; var sd = Skills.SECTS[c.Sect];
                string slot = weapon ? (sd?.EntryWeaponTypes != null && sd.EntryWeaponTypes.Count > 0 ? sd.EntryWeaponTypes[0] : "sword") : "armor";
                var look = ItemLooks.BASE_LOOKS["t" + Js.Num(Items.LookTier(c.Lvl)) + "_" + slot]; double iq = q.ItemQ.Value;
                var gf = GiftOf(ItemArt.Get(look?.Art, true), "Trang bị", 1, Theme.QHex(iq)); gf.NoNum = true; gf.Bw = iq >= 3 ? 2 : 1;
                gf.Note = Items.Q_NAME[Mathf.Clamp((int)iq, 0, Items.Q_NAME.Length - 1)]; t.Gifts.Add(gf);
            }
            // Món JX2 cố định của việc (QuestDef.Tpl, chọn theo nhân vật ở Game.QuestTpl) và mật tịch (QuestDef.Book)
            var tp = g.QuestTpl(q); if (tp != null) t.Gifts.Add(GearGift(g, tp, Items.FromTpl(tp, 0, g.C.Sect).Q, q.Name));
            if (q.Book.HasValue) { var bd = Jx2Books.Book(q.Book.Value); if (bd != null) { var gf = GiftOf(ItemArt.BookIcon(bd), bd.Name, 1, Theme.QHex(3)); gf.NoNum = true; t.Gifts.Add(gf); } }
            t.Extra = Extra(q.Gold, q.Iron ?? 0);
        }

        /// <summary>Chi tiết một việc cốt truyện, chính tuyến, thế giới: đang làm, nhận được hay chưa mở (logic của QCard, QRow cũ)</summary>
        Det QuestDet(Game g, QuestDef q)
        {
            var c = g.C; var st = c.Quests[q.Id]; bool on = st != null, ready = on && g.QuestReady(q.Id), can = !on && g.CanAccept(q.Id);
            var t = new Det { Title = q.Name, Giver = $"{Quests.NpcName(q.Giver)} giao{Where(q.Giver)} · cấp {Fmt.Num(q.Lvl)}", Quote = q.Text };
            for (int i = 0; i < q.Steps.Count; i++)
            {
                var s = q.Steps[i]; bool done = on && i < st.Step, cur = on && i == st.Step;
                // Bước của nhánh chưa chọn (QuestStep.If, bước chọn đường) không hiện
                if (!g.StepOn(s)) continue;
                t.Steps.Add((Quests.StepLabel(s), done ? 2 : cur ? 1 : 0, cur && s.Need > 1 ? $"{Fmt.Num(st.N)}/{Fmt.Num(s.Need)}" : null));
            }
            QuestGifts(g, q, t);
            var f = t.Foot; string to = Quests.ToOf(q);
            if (ready) { f.Status = $"Xong rồi, {Quests.NpcName(to)} đang ngóng{Where(to)}. Về trả thôi."; f.Tone = 1; }
            else if (on) f.Status = $"Đang làm bước {Fmt.Num(st.Step + 1)}/{Fmt.Num(q.Steps.Count)}.";
            else if (can) f.Status = $"{Quests.NpcName(q.Giver)}{Where(q.Giver)} đang tìm người nhờ việc.";
            else { f.Status = AfterLock(g, q) ? $"Phải xong việc {AfterName(g, q)} trước đã." : $"Cần cấp {Fmt.Num(q.Lvl)}. Việc vẫn đợi, cứ luyện thong thả."; f.Tone = 2; }
            f.CanGo = (on || can) && !g.Dead; var id = q.Id; f.Go = () => App.GoQuest(id);
            return t;
        }

        /// <summary>Việc đã xong: lời khi trả (như danh sách đã xong của bảng cũ), các bước đã xong, phần thưởng đã nhận</summary>
        Det DoneDet(Game g, QuestDef q)
        {
            var t = new Det { Title = q.Name, Giver = $"{Quests.NpcName(q.Giver)} giao{Where(q.Giver)} · cấp {Fmt.Num(q.Lvl)}", Quote = string.IsNullOrEmpty(q.Done) ? q.Text : q.Done };
            foreach (var s in q.Steps) if (g.StepOn(s)) t.Steps.Add((Quests.StepLabel(s), 2, null));
            QuestGifts(g, q, t);
            t.Foot.Status = "Việc này xong rồi, giờ chỉ còn để kể lại."; t.Foot.Tone = 3;
            return t;
        }

        /// <summary>Truy nã quái: lệnh đang nhận và tiến độ, thưởng nếu trả lúc này (Game.BountyReward), số lần hôm nay (thẻ truy nã của bảng cũ)</summary>
        Det BountyDet(Game g)
        {
            var c = g.C; var b = c.Bounty; var mob = b.On ? World.MOBS[b.Mob] : null; bool on = mob != null, ok = on && b.N >= b.Need;
            var npc = BountyNpc(g); string npcName = npc?.Name ?? "Bộ đầu";
            var t = new Det
            {
                Title = "Truy nã quái", Giver = "Bộ đầu ở các thành",
                Quote = $"Bộ đầu ngồi uống trà, giang hồ đi bắt giặc hộ. Cứ {Fmt.Num(Economy.BOUNTY_BIG)} lần lại có một lệnh lớn cho đỡ buồn tay.",
            };
            if (on) t.Steps.Add(($"Hạ {Fmt.Num(b.Need)} {mob.Name} ở {MapName(b.Map)}", ok ? 2 : 1, $"{Fmt.Num(b.N)}/{Fmt.Num(b.Need)}"));
            // Thưởng nếu trả lệnh đang nhận; chưa nhận thì số kinh nghiệm chưa biết (theo số con của lệnh) nên ô không ghi số
            var r = g.BountyReward();
            t.Gifts.Add(XpGift(on ? r.Xp : 0));
            if (r.LsK > 0) t.Gifts.Add(GiftOf(ItemArt.LinhThachKhoa, "LT khóa", r.LsK, BD_LSK));
            // Linh thạch mỗi lệnh (lệnh lớn nhiều hơn, Economy.BountyLsT); lệnh lớn (bội của Economy.BOUNTY_BIG) thêm điểm luyện, Điểm Tiếu Y, hộp
            // nguyên liệu sự kiện
            if (r.LsT > 0) t.Gifts.Add(GiftOf(ItemArt.LinhThach, "Linh thạch", r.LsT, BD_LST, GLOW_LST));
            // Danh vọng mỗi lệnh, lệnh lớn nhiều hơn (Economy.BOUNTY_FAME, BOUNTY_BIG_FAME; chủ dự án chốt 29/12/2026)
            if (r.Fame > 0) t.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", r.Fame, BD_FAME));
            if (r.TuVi > 0) t.Gifts.Add(GiftOf(ItemArt.DiemLuyen(true), "Điểm luyện", r.TuVi, BD_SUMON));
            if (r.TieuY > 0) t.Gifts.Add(GiftOf(ItemArt.Goods(ThoiTrang.VE_DONG, true), "Điểm Tiếu Y", r.TieuY, BD_SUMON));
            if (r.Boxes > 0) t.Gifts.Add(GiftOf(ItemArt.Goods(SuKienThang.HOP, true), ItemLooks.Goods(SuKienThang.HOP)?.Name ?? "Hộp sự kiện", r.Boxes, BD_SUMON));
            // Túi Quà Võ Lâm của lệnh lớn (TuiQua.BOUNTY_BIG_N, chủ dự án chốt 30/12/2026)
            if (r.Tq > 0) t.Gifts.Add(TqGift(r.Tq));
            t.Extra = Extra(r.Money, r.Iron);
            t.Info = $"Hôm nay bắt hộ {Fmt.Num(g.BountyToday())} lần. Tính cả đời là {Fmt.Num(b.Done)} lần, Bộ đầu vẫn chưa nhớ tên bạn.";
            var f = t.Foot; Action go = () => App.GoBounty();
            if (c.Lvl < BOUNTY_OPEN) { f.Status = $"Cần cấp {Fmt.Num(BOUNTY_OPEN)}. Giờ mà đi bắt giặc thì giặc bắt lại."; f.Tone = 2; }
            else if (ok) { f.Status = $"Đủ số rồi, về gặp {npcName} nhận thưởng."; f.Tone = 1; f.CanGo = npc != null && !g.Dead; f.Go = go; }
            else if (on)
            {
                // Đang săn: Tới nơi đưa tới map và bãi quái của lệnh (App.GoBounty)
                double nth = g.BountyNth(); if (nth <= 0) nth = g.BountyToday() + 1;
                f.Status = $"Đang bắt giặc hộ lần {Fmt.Num(nth)} hôm nay."; f.CanGo = !g.Dead; f.Go = go;
            }
            else { f.Status = $"{npcName} đang uống trà{(npc != null ? " ở " + MapName(npc.Map) : "")}, tới lấy lệnh truy nã quái."; f.CanGo = npc != null && !g.Dead; f.Go = go; }
            return t;
        }

        /// <summary>
        /// Truy nã sát thủ (dòng của tab Truy nã ở bảng theo dõi cũ, chuyển vào đây 31/12/2026): sát thủ đang truy và thời gian còn lại, giờ Bộ đầu
        /// công bố; Tới nơi tới map của sát thủ hay về Bộ đầu trả. Nút Auto ở dòng danh sách đi một lượt (Bot.StartKiller)
        /// </summary>
        Det KillerDet(Game g)
        {
            var c = g.C; double st = g.StState; var sp = g.StPosNow; var npc = BountyNpc(g);
            var t = new Det { Title = "Truy nã sát thủ", Giver = "Bộ đầu ở các thành" };
            if (st >= 1) t.Steps.Add((st == 2 ? $"Đã hạ {g.StKillerName}" : $"Hạ {g.StKillerName} ở {sp?.MapName}", st == 2 ? 2 : 1, st == 1 ? Fmt.Dur(g.StLeft) : null));
            t.Info = "Bộ đầu công bố truy nã sát thủ từ thứ Hai tới thứ Năm, 20:01 tới 23:59. Nút Auto ở dòng danh sách đi một lượt truy nã sát thủ rồi làm tiếp việc đang làm.";
            var f = t.Foot;
            if (c.Lvl < SatThu.LVL_MIN) { f.Status = $"Cần cấp {Fmt.Num(SatThu.LVL_MIN)}."; f.Tone = 2; }
            else if (st == 2) { f.Status = $"Đã hạ {g.StKillerName}, về Bộ đầu trả."; f.Tone = 1; f.CanGo = npc != null && !g.Dead; if (npc != null) f.Go = () => App.GoNpcAt(npc.Id); }
            else if (st == 1) { f.Status = $"{g.StKillerName} đang ở {sp?.MapName}, còn {Fmt.Dur(g.StLeft)}."; f.CanGo = sp != null && World.MAP[sp.Map] != null && !g.Dead; if (sp != null) f.Go = () => App.GoMob(sp.Map, null); }
            else { f.Status = SatThu.KillerOpen(c.Epoch) ? "Bộ đầu đang công bố truy nã sát thủ." : "Chưa tới giờ Bộ đầu công bố truy nã sát thủ."; f.Tone = 3; }
            return t;
        }

        /// <summary>
        /// Trồng cây (Game.Plant.cs, docs/thiet-ke/trong-cay.md): mỗi loại cây một dòng (số hạt, cây đang lớn hay đã chín, số đã thu hôm nay trên số
        /// cây mỗi ngày). Nút Auto ở dòng danh sách tự trồng và thu quanh chỗ đang đứng (Bot.TrongCay.cs)
        /// </summary>
        Det PlantDet(Game g)
        {
            var c = g.C; string here = g.Map.Def.Id; bool anyRipe = false;
            var t = new Det { Title = "Trồng cây", Giver = "Trồng trong thành, mỗi loại một cây một lúc" };
            foreach (var pd in Plants.ALL)
            {
                string name = ItemLooks.Goods(pd.Seed)?.Name ?? pd.Id; var tr = c.Plants.Find(x => x.Kind == pd.Id && x.Done <= 0);
                bool ripe = tr != null && g.PlantStage(tr) == 3; anyRipe |= ripe;
                string st = tr == null ? "" : (ripe ? ", cây đã chín" : ", cây còn " + Fmt.Dur(g.PlantLeftSec(tr))) + (tr.Map != here ? " ở " + MapName(tr.Map) : "");
                string need = c.Lvl < pd.MinLvl ? $" (cần cấp {Fmt.Num(pd.MinLvl)})" : pd.NeedSect && c.Sect == "tanthu" ? " (cần vào phái)" : "";
                t.Steps.Add(($"{name}: còn {Fmt.Num(g.SeedHave(pd.Seed))} hạt{st}{need}", ripe ? 2 : tr != null ? 1 : 0, $"{Fmt.Num(g.PlantHarvested(pd.Id))}/{Fmt.Num(pd.DayCap)}"));
            }
            t.Info = "Nút Auto ở dòng danh sách: auto đứng quanh chỗ bấm trong thành, gieo mỗi loại một cây ở ô trống quanh đó, nhặt trái rơi, cây chín thì tới thu rồi gieo tiếp. Hết hạt hay đủ số cây trong ngày mà không còn cây đang lớn thì auto tự dừng; tự di chuyển cũng dừng.";
            var f = t.Foot; bool run = App?.B?.PlantRun == true;
            if (run) { f.Status = "Đang tự trồng và thu cây."; f.Tone = 1; }
            else if (anyRipe) { f.Status = "Có cây đã chín, lại gần cây rồi bấm Thu hoạch, hay bấm Auto."; f.Tone = 1; }
            else if (!g.Town) f.Status = "Vào thành rồi mới trồng được.";
            else f.Status = "Bấm Trồng trên thẻ hạt trong Túi đồ, hay bấm Auto ở dòng Trồng cây.";
            return t;
        }

        /// <summary>Việc sư môn: việc đang làm và tiến độ, chuỗi của vòng, số việc còn lại hôm nay, điểm, thưởng, Tới nơi, Bỏ việc (thẻ SectCard cũ)</summary>
        Det SectDet(Game g)
        {
            var s = g.Sumon; var tk = g.SectTaskNow; bool ready = g.SectTaskReady; double left = g.SectTaskLeft; var w = g.SectTaskWhere();
            var t = new Det
            {
                Title = "Việc sư môn", Giver = "Sứ giả môn phái ở các thành" + (g.SectTaskOpen ? " · " + (Skills.SECTS[g.C.Sect]?.Name ?? "") : ""),
                Quote = "Sư phụ dạy võ một ngày, sai vặt hai mươi lần. Hỏi thì người bảo sai vặt cũng là một môn võ, tầng cao nhất là làm mà không hỏi.",
            };
            if (tk != null)
            {
                t.Steps.Add((g.SectTaskLabel(), ready ? 2 : 1, tk.Need > 1 ? $"{Fmt.Num(tk.N)}/{Fmt.Num(tk.Need)}" : null));
                var say = g.SectTaskSay(); if (!string.IsNullOrEmpty(say)) t.Say = say;
            }
            var f = t.Foot;
            if (!g.SectTaskOpen) { f.Status = "Chưa vào phái nào. Bái sư đã, rồi mới có người sai vặt."; f.Tone = 2; return t; }
            var r = g.SectTaskReward();
            t.Gifts.Add(XpGift(r.Xp));
            if (r.Pts > 0) t.Gifts.Add(GiftOf(ItemArt.SuMon(true), "Sư môn", r.Pts, BD_SUMON));
            if (r.TuVi > 0) t.Gifts.Add(GiftOf(ItemArt.DiemLuyen(true), "Điểm luyện", r.TuVi, BD_SUMON));
            if (r.LsT > 0) t.Gifts.Add(GiftOf(ItemArt.LinhThach, "Linh thạch", r.LsT, BD_LST, GLOW_LST));
            if (r.Round) t.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", Economy.SUMON_ROUND_FAME, BD_FAME));
            // Túi Quà Võ Lâm mỗi việc (TuiQua.SECT_N, chủ dự án chốt 30/12/2026)
            t.Gifts.Add(TqGift(TuiQua.SECT_N));
            t.Extra = Extra(r.Money, 0);
            t.Info = $"Vòng này: {Fmt.Num(s.Streak)}/{Fmt.Num(Economy.SUMON_ROUND)} việc liên tiếp" + (r.Round ? ", xong việc này là trọn vòng" : "") +
                $". Hôm nay còn {Fmt.Num(left)}/{Fmt.Num(Economy.SUMON_DAILY)} việc. Điểm sư môn: {Fmt.Num(s.Pts)}. Đã xong {Fmt.Num(s.Done)} việc, {Fmt.Num(s.Rounds)} vòng.";
            // Không tìm ra sứ giả thì gọi chung "Sứ giả môn phái" như vế sau của câu chốt
            string envoy = w?.Npc != null && World.Npc(w.Npc) != null ? Quests.NpcName(w.Npc) : "Sứ giả môn phái";
            if (ready) { f.Status = $"Xong rồi, về trả {envoy}{Where(w?.Npc)}. Sứ giả môn phái thành nào cũng nhận."; f.Tone = 1; }
            else if (tk != null) f.Status = $"Đang chạy việc vặt thứ {Fmt.Num(s.Today + 1)}/{Fmt.Num(Economy.SUMON_DAILY)} hôm nay.";
            else if (left > 0) f.Status = $"{envoy}{Where(w?.Npc)} đang tìm người sai vặt.";
            else { f.Status = "Hôm nay sư phụ hết việc để sai rồi, mai quay lại."; f.Tone = 3; }
            f.CanGo = w != null && !g.Dead && (tk != null || left > 0); f.Go = () => App.GoSectTask();
            if (tk != null) { f.Alt = "Bỏ việc"; f.AltFn = () => { g.AbandonSectTask(); Host.Refresh(); }; }
            return t;
        }

        /// <summary>Đưa thư cho Dã Tẩu (Game.DuaThu): lá thư đang cầm, thưởng mỗi lá (như Game.DuaThuGive), linh thạch và Hộp Mù Ngự Các ở lá thứ 10,
        /// 20, rương khi đủ số lá trong ngày</summary>
        Det LetterDet(Game g)
        {
            var c = g.C; bool open = g.DuaThuOpen(); string to = g.DuaThuTo(); double done = g.DuaThuDone();
            var towns = new List<string>(); NpcDef near = null; string hub = World.HubOf(g.Map.Def.Id);
            foreach (var id in DuaThu.GIVERS) { var n = World.Npc(id); if (n == null) continue; towns.Add(MapName(n.Map)); if (near == null || (n.Map == hub && near.Map != hub)) near = n; }
            var t = new Det
            {
                Title = "Đưa thư cho Dã Tẩu", Giver = "Dã Tẩu ở " + string.Join(", ", towns),
                Quote = "Dã Tẩu viết thư nhiều hơn nói. Cả giang hồ đều thắc mắc sao lão không nuôi bồ câu, mà ai hỏi thì bị giao thêm một phong.",
            };
            var tn = to != null ? World.Npc(to) : null;
            if (to != null) t.Steps.Add(($"Đưa thư cho {Quests.NpcName(to)} ở {MapName(tn?.Map)}", 1, null));
            bool high = c.Lvl > DuaThu.HIGH_LVL;
            double xp = c.Lvl >= World.LEVEL_MAX ? 0 : Js.Round(World.XpNeed(c.Lvl, c.Rebirth) * (high ? DuaThu.XP_K_HIGH : DuaThu.XP_K));
            t.Gifts.Add(XpGift(xp));
            // Danh vọng mỗi lá (DuaThu.FAME, chủ dự án chốt 29/12/2026)
            if (DuaThu.FAME > 0) t.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", DuaThu.FAME, BD_FAME));
            if (high && DuaThu.LST_HIGH > 0) t.Gifts.Add(GiftOf(ItemArt.LinhThach, "Linh thạch", DuaThu.LST_HIGH, BD_LST, GLOW_LST));
            // Túi Quà Võ Lâm mỗi lá (TuiQua.THU_N, chủ dự án chốt 30/12/2026)
            t.Gifts.Add(TqGift(TuiQua.THU_N));
            var chest = ItemLooks.Goods(DuaThu.CHEST);
            if (chest != null) { var gf = GiftOf(ItemArt.Goods(DuaThu.CHEST, true), chest.Name, 1, Theme.QHex(chest.Quality)); gf.Goods = DuaThu.CHEST; gf.NoNum = true; t.Gifts.Add(gf); }
            t.Extra = Extra(Js.Round(DuaThu.Money(c.Lvl)), 0);
            var nc = ItemLooks.Goods(NangDong.RUONG_NC);
            if (nc != null) { var gf = GiftOf(ItemArt.Goods(NangDong.RUONG_NC, true), nc.Name, 1, Theme.QHex(nc.Quality)); gf.Goods = NangDong.RUONG_NC; gf.NoNum = true; t.Gifts.Add(gf); }
            var at = new List<string>(); foreach (var a in DuaThu.BONUS_AT) at.Add(Fmt.Num(a));
            t.Info = $"Lá thứ {string.Join(" và ", at)} trong ngày, Dã Tẩu thưởng thêm {Fmt.Num(DuaThu.BONUS_LST)} linh thạch và 1 {nc?.Name ?? "Hộp Mù Ngự Các"}."
                + (chest != null ? $" Đưa đủ {Fmt.Num(DuaThu.PER_DAY)} lá thì tặng thêm {chest.Name}." : "");
            var f = t.Foot;
            if (!open) { f.Status = "Phải xong việc \"Đưa thư\" của chuỗi Tân thủ trước, Dã Tẩu mới dám giao thư."; f.Tone = 2; }
            else if (to != null) { f.Status = $"{Quests.NpcName(to)}{Where(to)} đang chờ thư. Đừng bóc ra xem."; f.CanGo = tn != null && !g.Dead; f.Go = () => App.GoNpcAt(to); }
            else if (done >= DuaThu.PER_DAY) { f.Status = $"Hôm nay đưa đủ {Fmt.Num(DuaThu.PER_DAY)} lá rồi, Dã Tẩu đang mỏi tay. Mai quay lại."; f.Tone = 3; }
            else if (near != null) { f.Status = $"Dã Tẩu{Where(near.Id)} vừa viết xong một phong, tới lấy đi."; f.CanGo = !g.Dead; var nid = near.Id; f.Go = () => App.GoNpcAt(nid); }
            return t;
        }

        /// <summary>Thân chi tiết: tên, người giao, lời giao có vạch vàng bên trái, các bước có hình thoi và tiến độ, "Phần thưởng" và hàng ô quà</summary>
        VisualElement DetEl(Det t)
        {
            var b = GearUi.El(); b.style.paddingLeft = b.style.paddingRight = tall ? d.Pad : d.Pad + 14; b.style.paddingTop = tall ? 2 : d.Pad; b.style.paddingBottom = d.Pad;
            b.Add(Lbl(t.Title, d.FDet, "#ffe6a8", true));
            if (t.Giver != null) { var gv = Lbl(t.Giver, d.FGiver, Theme.TX3); gv.style.marginTop = 1; b.Add(gv); }
            if (!string.IsNullOrEmpty(t.Quote))
            {
                var q = GearUi.El(); q.style.marginTop = sheet ? 8 : 12; q.style.paddingLeft = sheet ? 10 : 14; q.style.borderLeftWidth = 2; q.style.borderLeftColor = Theme.Col(GOLD2);
                q.Add(Lbl(t.Quote, d.FText, Theme.TX2)); b.Add(q);
            }
            float dm = sheet ? 7 : 9;
            for (int i = 0; i < t.Steps.Count; i++)
            {
                var (text, st, prog) = t.Steps[i];
                var r = Row(); r.style.marginTop = i == 0 ? (sheet ? 10 : 16) : (sheet ? 4 : 6); r.style.alignItems = Align.FlexStart;
                var dot = GearUi.El(); dot.style.width = dot.style.height = dm; dot.style.flexShrink = 0; dot.style.marginLeft = 3; dot.style.marginRight = sheet ? 10 : 14; dot.style.marginTop = (d.FText * 1.35f - dm) / 2;
                dot.style.rotate = new Rotate(new Angle(45, AngleUnit.Degree)); dot.style.backgroundColor = Theme.Col(st == 2 ? Theme.SETC : st == 1 ? GOLD : Theme.TX4);
                r.Add(dot);
                var tx = Lbl(text, d.FText, st == 2 ? "#8fb39a" : st == 1 ? "#f6ead0" : Theme.TX3); tx.style.flexGrow = 1; tx.style.flexShrink = 1; r.Add(tx);
                if (prog != null) { var p = Lbl(prog, d.FRight, GOLD, true); p.style.flexShrink = 0; p.style.marginLeft = 10; r.Add(p); }
                b.Add(r);
            }
            if (!string.IsNullOrEmpty(t.Say)) { var sy = Lbl(t.Say, d.FSmall, Theme.TX3); sy.style.marginTop = 4; sy.style.paddingLeft = dm + (sheet ? 13 : 17); b.Add(sy); }
            if (t.Gifts.Count > 0)
            {
                var h = Lbl("Phần thưởng", d.FSec, "#e8c46a", true); h.style.marginTop = sheet ? 12 : 18; h.style.marginBottom = sheet ? 5 : 8; b.Add(h);
                var cells = Cells(t.Gifts, d.QCell); cells.style.marginLeft = 4 - d.CellGap / 2; b.Add(cells);
            }
            if (!string.IsNullOrEmpty(t.Extra)) { var ex = Lbl(t.Extra, d.FSmall + 1, Theme.TX2); ex.style.marginTop = 4; b.Add(ex); }
            if (!string.IsNullOrEmpty(t.Info)) { var inf = Lbl(t.Info, d.FSmall, Theme.TX3); inf.style.marginTop = 6; b.Add(inf); }
            return b;
        }

        /* =================== Chấm đỏ (mục 6) =================== */

        /// <summary>Tab con có chấm: Hằng ngày khi truy nã hay việc sư môn đủ số chờ trả; Chính tuyến, Phụ tuyến khi có việc đã xong chờ trả</summary>
        static bool SubDot(Game g, int i)
        {
            var c = g.C;
            if (i == S_NGAY) return (c.Bounty.On && c.Bounty.N >= c.Bounty.Need && World.MOBS[c.Bounty.Mob] != null) || g.SectTaskReady;
            foreach (var kv in c.Quests)
            {
                var q = Quests.QUEST[kv.Key]; if (q == null || !g.QuestReady(kv.Key)) continue;
                bool main = q.Line == "main" || q.Line == "arc";
                if (main == (i == S_CHINH)) return true;
            }
            return false;
        }

        static bool NvDot(Game g) => SubDot(g, S_CHINH) || SubDot(g, S_PHU) || SubDot(g, S_NGAY);
    }
}
