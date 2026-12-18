using System;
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
            return s;
        }

        public override void Frame(Game g)
        {
            if (g.Rev == rev) return; rev = g.Rev;
            double s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        public override void Render(Game g)
        {
            var c = g.C; var keep = scroll?.scrollOffset ?? Vector2.zero;
            scroll = Scroll(); Body.Add(scroll);

            // Việc đang làm
            scroll.Add(Head("Đang làm"));
            var ids = c.Quests.Keys();
            if (ids.Count == 0) scroll.Add(UiB.Note("Chưa nhận việc nào."));
            foreach (var id in ids) if (Quests.QUEST[id] != null) scroll.Add(QCard(g, id));

            // Hồi chính tuyến tiếp theo khi chưa nhận
            var nx = g.NextMain();
            scroll.Add(Head("Chính tuyến tiếp theo"));
            if (nx == null) scroll.Add(UiB.Note("Cốt truyện chương 1 đã khép lại. Truy nã và boss vẫn lặp lại không giới hạn."));
            else if (c.Quests[nx.Id] != null) scroll.Add(UiB.Note($"Đang làm hồi \"{nx.Name}\"."));
            else scroll.Add(QCard(g, nx.Id));

            // Truy nã
            scroll.Add(Head("Truy nã"));
            var b = c.Bounty;
            if (b.On && World.MOBS[b.Mob] != null)
            {
                bool ok = b.N >= b.Need;
                var card = UiB.Card();
                card.Add(Lbl($"Truy nã {World.MOBS[b.Mob].Name}", 15, "#f6ead0", true));
                card.Add(Lbl(ok ? "Đủ số, về gặp Bổ đầu Hàn Thiết nhận thưởng." : $"Hạ {Fmt.Num(b.Need)} {World.MOBS[b.Mob].Name} ở {World.MAP[b.Map]?.Name}: {Fmt.Num(b.N)}/{Fmt.Num(b.Need)}", 13, ok ? UiB.Good : "#e6dccb"));
                if (!ok) card.Add(Meter((float)(b.N / Math.Max(1, b.Need)), "#d9a441", 220, 6));
                card.Add(UiB.Note($"Đã xong {Fmt.Num(b.Done)} lần.", 12));
                scroll.Add(card);
            }
            else scroll.Add(UiB.Note(c.Lvl >= 5 ? $"Nhận truy nã ở chỗ Bổ đầu Hàn Thiết, làm lại không giới hạn. Đã xong {Fmt.Num(b.Done)} lần." : "Truy nã mở ở cấp 5."));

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

            string hint = !on ? (c.Lvl >= q.Lvl ? $"Gặp {Quests.NpcName(q.Giver)} để nhận." : $"Mở khi đạt cấp {Fmt.Num(q.Lvl)}.")
                : ready ? $"Đã xong, về gặp {Quests.NpcName(q.Giver)} để trả." : "";
            if (hint != "") card.Add(Lbl(hint, 13, ready ? UiB.Good : !on && c.Lvl < q.Lvl ? UiB.Bad : "#ffe6a8"));
            card.Add(UiB.Note(Reward(q), 12));

            var bar = Row(); bar.style.justifyContent = Justify.FlexEnd;
            bool can = !on ? c.Lvl >= q.Lvl : true;
            bar.Add(UiB.On(Btn("Tới nơi", () => { Host.Close(); App.GoQuest(id); }, "#5a3a18", 13), can && !g.Dead));
            card.Add(bar);
            return card;
        }

        static string LineName(string l) => l == "main" ? "Chính tuyến" : l == "sect" ? "Môn phái" : l == "side" ? "Phụ tuyến" : l == "daily" ? "Hằng ngày" : "Nhiệm vụ";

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
