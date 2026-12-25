using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Nhiệm vụ: việc đang làm (các bước, tiến độ, thưởng, nút Tới nơi), hồi chính tiếp theo, truy nã, việc đã xong (p_quest của bản web)</summary>
    public sealed class QuestsPanel : GamePanel
    {
        public override string Id => "quests";
        public override string Title => "Nhiệm vụ";
        public override Key? Hotkey => Key.J;
        public override float Width => 660;
        public override bool RenderOnRev => false;

        ScrollView scroll; bool showDone; double rev = -1, sig = -1;

        public override void OnOpen(Game g) { scroll = null; rev = g.Rev; sig = Sig(g); }

        /// <summary>Dựng lại khi tiến độ, cấp, truy nã hoặc danh sách đã xong đổi</summary>
        static double Sig(Game g)
        {
            var c = g.C; double s = c.Lvl * 7 + c.Qdone.Count * 1009 + c.Bounty.N * 13 + (c.Bounty.On ? 5 : 0) + c.Bounty.Done * 31 + c.Quests.Count * 100003;
            foreach (var kv in c.Quests) s += (kv.Value.Step * 1000 + kv.Value.N) * (kv.Key.Length + 1);
            // Nhiệm vụ sư môn: việc đang làm, tiến độ, chuỗi, số việc trong ngày
            var sm = g.Sumon; s += (sm.Task.On ? 17 + sm.Task.N * 19 + sm.Task.Need * 23 : 0) + sm.Streak * 29 + sm.Today * 37 + sm.Done * 41 + (c.Sect == "tanthu" ? 0 : 43);
            return s;
        }

        public override void Frame(Game g)
        {
            if (g.Rev == rev) return; rev = g.Rev;
            double s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        /// <summary>Tên người giao truy nã ở thành gần nhất (Bộ đầu ở thành JX2, Bổ đầu Hàn Thiết ở thế giới cũ)</summary>
        static string BountyNpc(Game g) => World.NpcOfRole(World.TownWith(g.Map.Def.Id, "bounty"), "bounty")?.Name ?? "Bộ đầu";

        public override void Render(Game g)
        {
            var c = g.C; var keep = scroll?.scrollOffset ?? Vector2.zero;
            scroll = Scroll(); Body.Add(scroll);

            // Gom theo dòng: Chính tuyến, Cốt truyện (theo từng chuỗi QuestDef.Arc), Thế giới, rồi các dòng khác
            var ids = g.ActiveQuests();
            var nx = g.NextMain();
            scroll.Add(Head("Chính tuyến"));
            foreach (var id in ids) if (Quests.QUEST[id].Line == "main") scroll.Add(QCard(g, id));
            if (nx == null && World.QuestsOff) scroll.Add(UiB.Note($"Chính tuyến đang được viết lại theo thế giới mới. Người mới làm chuỗi {QuestsJx2.ARC} của {Quests.NpcName(QuestsJx2.GIVER)} ở mục Cốt truyện; truy nã, việc sư môn và boss nhận ở các thành."));
            else if (nx == null) scroll.Add(UiB.Note("Cốt truyện chương 1 đã khép lại. Truy nã và boss vẫn lặp lại không giới hạn."));
            else if (c.Quests[nx.Id] == null) scroll.Add(QCard(g, nx.Id));

            // Cốt truyện: mỗi chuỗi một nhóm, kèm số hồi đã xong; việc nhận được tiếp theo của chuỗi hiện dạng dòng gọn
            if (Quests.ARCS.Count > 0) scroll.Add(Head("Cốt truyện"));
            foreach (var arc in Quests.ARCS)
            {
                int total = 0, done = 0; var open = new List<QuestDef>(); var doing = new List<string>();
                foreach (var q in Quests.QUESTS)
                {
                    if (q.Line != "arc" || Quests.ArcOf(q) != arc) continue; total++;
                    if (g.IsDone(q.Id)) done++; else if (c.Quests[q.Id] != null) doing.Add(q.Id); else if (g.CanAccept(q.Id)) open.Add(q);
                }
                // Chuỗi chưa chạm tới và chưa mở việc nào thì chưa hiện, để sổ không dài
                if (done == 0 && doing.Count == 0 && open.Count == 0) continue;
                scroll.Add(Lbl($"{arc}  ·  {done}/{total} hồi", 14, done == total ? UiB.Good : "#e8c46a", true));
                foreach (var id in doing) scroll.Add(QCard(g, id));
                foreach (var q in open) scroll.Add(QRow(g, q));
                if (done == total) scroll.Add(UiB.Note("Chuỗi này đã khép lại.", 12));
            }

            // Thế giới: việc đang làm, rồi việc nhận được hợp cấp ở các thành (tối đa WORLD_MAX dòng, cấp cao trước)
            var world = g.Available("world"); bool anyWorld = world.Count > 0;
            foreach (var id in ids) if (Quests.QUEST[id].Line == "world") anyWorld = true;
            if (anyWorld) scroll.Add(Head("Thế giới"));
            foreach (var id in ids) if (Quests.QUEST[id].Line == "world") scroll.Add(QCard(g, id));
            if (world.Count > 0)
            {
                world.Sort((a, b) => b.Lvl.CompareTo(a.Lvl));
                scroll.Add(UiB.Note($"Nhận được ở các thành: {world.Count} việc.", 12));
                for (int i = 0; i < world.Count && i < WORLD_MAX; i++) scroll.Add(QRow(g, world[i]));
                if (world.Count > WORLD_MAX) scroll.Add(UiB.Note($"Còn {world.Count - WORLD_MAX} việc cấp thấp hơn, gặp người trong thành để nhận.", 12));
            }

            // Dòng khác (môn phái, phụ tuyến, hằng ngày) nếu có
            bool other = false;
            foreach (var id in ids) { var l = Quests.QUEST[id].Line; if (l == "main" || l == "arc" || l == "world") continue; if (!other) { other = true; scroll.Add(Head("Việc khác")); } scroll.Add(QCard(g, id)); }

            // Sư môn: việc lặp lại của sứ giả môn phái (nhiem-vu-v2.md mục 6)
            scroll.Add(Head("Sư môn"));
            if (!g.SectTaskOpen) scroll.Add(UiB.Note("Bái sư nhập môn rồi mới nhận được việc sư môn ở sứ giả môn phái của mỗi thành."));
            else scroll.Add(SectCard(g));

            // Truy nã
            scroll.Add(Head("Truy nã"));
            var b = c.Bounty;
            if (b.On && World.MOBS[b.Mob] != null)
            {
                bool ok = b.N >= b.Need;
                var card = UiB.Card();
                card.Add(Lbl($"Truy nã {World.MOBS[b.Mob].Name}", 15, "#f6ead0", true));
                card.Add(Lbl(ok ? $"Đủ số, về gặp {BountyNpc(g)} nhận thưởng." : $"Hạ {Fmt.Num(b.Need)} {World.MOBS[b.Mob].Name} ở {World.MAP[b.Map]?.Name}: {Fmt.Num(b.N)}/{Fmt.Num(b.Need)}", 13, ok ? UiB.Good : "#e6dccb"));
                if (!ok) card.Add(Meter((float)(b.N / Math.Max(1, b.Need)), "#d9a441", 220, 6));
                card.Add(UiB.Note($"Đã xong {Fmt.Num(b.Done)} lần.", 12));
                scroll.Add(card);
            }
            else scroll.Add(UiB.Note(c.Lvl >= 5 ? $"Nhận truy nã ở chỗ {BountyNpc(g)}, làm lại không giới hạn. Đã xong {Fmt.Num(b.Done)} lần." : "Truy nã mở ở cấp 5."));

            // Đã xong, gập được
            var row = Row(); row.style.marginTop = 8;
            row.Add(Btn((showDone ? "Ẩn" : "Xem") + $" việc đã xong ({c.Qdone.Count})", () => { showDone = !showDone; Host.Refresh(); }, "#24201a", 13));
            scroll.Add(row);
            if (showDone)
                for (int i = c.Qdone.Count - 1; i >= 0; i--)
                {
                    var q = Quests.QUEST[c.Qdone[i]]; if (q == null) continue;
                    var card = UiB.Card(); card.style.opacity = 0.85f;
                    card.Add(Lbl(q.Name, 14, "#cfc4ae", true));
                    if (!string.IsNullOrEmpty(q.Done)) card.Add(UiB.Note(q.Done, 12));
                    scroll.Add(card);
                }
            UiB.Restore(scroll, keep);
        }

        /// <summary>Thẻ một nhiệm vụ: tên, người giao, lời giao, các bước (bước xong mờ, bước đang làm có tiến độ), gợi ý, thưởng, Tới nơi</summary>
        VisualElement QCard(Game g, string id)
        {
            var c = g.C; var q = Quests.QUEST[id]; var st = c.Quests[id]; bool on = st != null, ready = g.QuestReady(id);
            var card = UiB.Card();
            var top = Row(); top.style.justifyContent = Justify.SpaceBetween;
            top.Add(Lbl(q.Name, 16, "#ffe6a8", true));
            top.Add(UiB.Note(LineName(q.Line) + ", " + Quests.NpcName(q.Giver), 12));
            card.Add(top);
            if (!string.IsNullOrEmpty(q.Text)) card.Add(Lbl(q.Text, 13, "#e6dccb"));

            for (int i = 0; i < q.Steps.Count; i++)
            {
                var s = q.Steps[i]; bool done = on && i < st.Step, cur = on && i == st.Step;
                var r = Row(); r.style.marginTop = 2;
                r.Add(Lbl("• " + Quests.StepLabel(s) + (done ? " (xong)" : ""), 13, done ? "#7f9a85" : cur ? "#f6ead0" : UiB.Dim));
                if (cur && s.Need > 1) { r.Add(Lbl($"  {Fmt.Num(st.N)}/{Fmt.Num(s.Need)}", 13, UiB.Gold, true)); }
                card.Add(r);
                if (cur && s.Need > 1) { var mt = Meter((float)(st.N / s.Need), "#d9a441", 220, 5); mt.style.marginLeft = 14; card.Add(mt); }
            }

            string hint = !on ? (c.Lvl >= q.Lvl ? $"Gặp {Quests.NpcName(q.Giver)}{Where(q.Giver)} để nhận." : $"Mở khi đạt cấp {Fmt.Num(q.Lvl)}.")
                : ready ? $"Đã xong, về gặp {Quests.NpcName(Quests.ToOf(q))}{Where(Quests.ToOf(q))} để trả." : "";
            if (hint != "") card.Add(Lbl(hint, 13, ready ? UiB.Good : !on && c.Lvl < q.Lvl ? UiB.Bad : "#ffe6a8"));
            card.Add(UiB.Note(Reward(q), 12));

            var bar = Row(); bar.style.justifyContent = Justify.FlexEnd;
            bool can = !on ? c.Lvl >= q.Lvl : true;
            bar.Add(UiB.On(Btn("Tới nơi", () => { Host.Close(); App.GoQuest(id); }, "#5a3a18", 13), can && !g.Dead));
            card.Add(bar);
            return card;
        }

        /// <summary>Thẻ việc sư môn: việc đang làm và tiến độ (hoặc lời nhắc đi nhận), chuỗi của vòng, số việc còn lại hôm nay, điểm, thưởng, Tới nơi, Bỏ việc</summary>
        VisualElement SectCard(Game g)
        {
            var s = g.Sumon; var t = g.SectTaskNow; bool ready = g.SectTaskReady; double left = g.SectTaskLeft; var w = g.SectTaskWhere();
            var card = UiB.Card();
            var top = Row(); top.style.justifyContent = Justify.SpaceBetween;
            top.Add(Lbl(t != null ? g.SectTaskLabel() : "Việc sư môn", 16, "#ffe6a8", true));
            top.Add(UiB.Note(Skills.SECTS[g.C.Sect]?.Name ?? "", 12));
            card.Add(top);
            if (t != null)
            {
                var say = g.SectTaskSay(); if (!string.IsNullOrEmpty(say)) card.Add(Lbl(say, 13, "#e6dccb"));
                if (ready) card.Add(Lbl($"Đã xong, về gặp {Quests.NpcName(w?.Npc)}{Where(w?.Npc)} để trả. Sứ giả môn phái ở thành nào cũng nhận.", 13, UiB.Good));
                else if (t.Need > 1) { card.Add(Lbl($"Tiến độ: {Fmt.Num(t.N)}/{Fmt.Num(t.Need)}", 13, UiB.Gold, true)); card.Add(Meter((float)(t.N / Math.Max(1, t.Need)), "#d9a441", 220, 5)); }
                var r = g.SectTaskReward();
                card.Add(UiB.Note($"Thưởng: {Fmt.Num(r.Xp)} kinh nghiệm, {Fmt.Money(r.Money)}, {Fmt.Num(r.Pts)} điểm sư môn" + (r.LsT > 0 ? $", {Fmt.Num(r.LsT)} linh thạch" : "") + (r.Round ? ", đã gồm thưởng khép vòng." : "."), 12));
            }
            else card.Add(Lbl(left > 0 ? $"Gặp {Quests.NpcName(w?.Npc)}{Where(w?.Npc)} để nhận việc." : "Hôm nay đã làm đủ việc sư môn, mai quay lại.", 13, left > 0 ? "#ffe6a8" : UiB.Dim));
            card.Add(UiB.Note($"Vòng này: {Fmt.Num(s.Streak)}/{Fmt.Num(Economy.SUMON_ROUND)} việc liên tiếp. Hôm nay còn {Fmt.Num(left)}/{Fmt.Num(Economy.SUMON_DAILY)} việc. Điểm sư môn: {Fmt.Num(s.Pts)}. Đã xong {Fmt.Num(s.Done)} việc, {Fmt.Num(s.Rounds)} vòng.", 12));
            var bar = Row(); bar.style.justifyContent = Justify.FlexEnd;
            if (t != null) bar.Add(Btn("Bỏ việc", () => { g.AbandonSectTask(); Host.Refresh(); }, "#3a1f1a", 13));
            bar.Add(UiB.On(Btn("Tới nơi", () => { Host.Close(); App.GoSectTask(); }, "#5a3a18", 13), w != null && !g.Dead && (t != null || left > 0)));
            card.Add(bar);
            return card;
        }

        static string LineName(string l) => Quests.LineName(l);
        /// <summary>Số việc thế giới nhận được hiện trong sổ; nhiều hơn thì chỉ ghi số còn lại</summary>
        const int WORLD_MAX = 8;
        /// <summary>" ở Biện Kinh": thành NPC đứng, luôn ghi để biết đường đi</summary>
        static string Where(string npc) { var n = World.Npc(npc); return n == null ? "" : " ở " + (World.MAP[n.Map]?.Name ?? n.Map); }

        /// <summary>Dòng gọn cho việc nhận được mà chưa nhận: tên, cấp, người giao và thành, nút Tới nơi</summary>
        VisualElement QRow(Game g, QuestDef q)
        {
            var card = UiB.Card(); card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1;
            mid.Add(Lbl(q.Name, 14, "#f6ead0", true));
            mid.Add(UiB.Note($"Cấp {Fmt.Num(q.Lvl)}. Gặp {Quests.NpcName(q.Giver)}{Where(q.Giver)} để nhận.", 12));
            card.Add(mid);
            var id = q.Id; card.Add(UiB.On(Btn("Tới nơi", () => { Host.Close(); App.GoQuest(id); }, "#5a3a18", 13), !g.Dead));
            return card;
        }

        static string Reward(QuestDef q)
        {
            int mi = Quests.MAIN.IndexOf(q); double st = mi >= 0 ? Economy.StoneQuest(mi) : 1;
            var pot = Economy.POTS["hp"][Economy.PotDropTier(q.Lvl, false)].Name;
            var s = $"Thưởng: {Fmt.Num(q.Xp)} kinh nghiệm, {Fmt.Money(q.Gold)}, {Fmt.Num(st)} linh thạch khóa, {Fmt.Num(q.Iron ?? 0)} tinh thiết, {Fmt.Num(q.Pots ?? 0)} {pot}";
            if (q.ItemQ.HasValue) s += $", một món {Items.Q_NAME[(int)q.ItemQ.Value].ToLowerInvariant()}";
            return s + ".";
        }
    }
}
