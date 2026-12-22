using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Trò chơi dân gian có thưởng (NPC "Trò chơi dân gian" ở mọi thành, Data/Folk.cs; chủ dự án 22/12/2026). Mở từ NPC: ô chọn trò, rồi
    /// Oẳn tù xì: hai bên NPC và người chơi (khung chân dung mây cuộn), đặt cược Linh Thạch thường hoặc khóa (tối thiểu 1, không trần),
    /// Vào ván thì có 7 giây chọn Búa, Kéo hoặc Bao (icon riêng Ui/DanGian) rồi bấm Chọn; hết giờ lấy thứ đang chọn, chưa chọn thì máy
    /// chọn ngẫu nhiên. NPC ra ngẫu nhiên (lõi Game.Rps); hòa thì ra lại ngay với cùng cược. Đóng bảng giữa ván thì ván bỏ, không mất gì.
    /// </summary>
    public sealed class FolkPanel : GamePanel
    {
        public override string Id => Folk.ROLE;
        public override string Title => Folk.NPC_NAME;
        public override bool InMenu => false;
        public override float Width => 720;
        public override bool RenderOnRev => false;

        /// <summary>Trò đang chơi (null: ô chọn trò), cược và loại cược giữ qua các lần mở bảng</summary>
        static string game;
        static double bet = Folk.MIN_BET;
        static bool locked;
        /// <summary>0 đặt cược, 1 đang chọn (đếm 7 giây), 2 lật tay</summary>
        int phase;
        string pick; float until, again;
        RpsResult last;
        Label clock; Image foeImg; Label foeMark; float shuffleT; int shuffle;

        const string GOLD = "#e8c46a", WIN = "#9ff0c4", LOSE = "#ff9c86";
        static Texture2D Hand(string id) => ItemArt.UiPiece("DanGian/" + id);

        public override void OnOpen(Game g) { phase = 0; last = null; }
        public override void OnClose() { phase = 0; last = null; }

        public override void Render(Game g)
        {
            clock = null; foeImg = null; foeMark = null;
            if (game == null) { Games(g); return; }
            Rps(g);
        }

        /* ---------- Ô chọn trò ---------- */
        void Games(Game g)
        {
            Body.Add(UiB.Note(Folk.NPC_SAY, 13));
            var grid = Row(true); grid.style.marginTop = 10; Body.Add(grid);
            foreach (var fg in Folk.GAMES)
            {
                var card = UiB.Card(); card.style.width = 210; card.style.alignItems = Align.Center; card.style.marginRight = 10;
                var icons = Row(); icons.style.justifyContent = Justify.Center; icons.style.marginBottom = 6;
                foreach (var id in Folk.RPS) { var im = new Image { image = Hand(id), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.style.width = im.style.height = 54; icons.Add(im); }
                card.Add(icons);
                card.Add(Lbl(fg.Name, 17, GOLD, true));
                var d = UiB.Note(fg.Desc, 12); d.style.whiteSpace = WhiteSpace.Normal; d.style.unityTextAlign = TextAnchor.MiddleCenter; d.style.marginBottom = 6; card.Add(d);
                var id2 = fg.Id;
                card.Add(UiB.On(UiArt.Gold("Chơi", () => { game = id2; phase = 0; last = null; Host.Refresh(); }, 30, 14), fg.Ready));
                grid.Add(card);
            }
        }

        /* ---------- Oẳn tù xì ---------- */
        void Rps(Game g)
        {
            var c = g.C;
            var top = Row(); top.style.alignItems = Align.Center; top.style.justifyContent = Justify.SpaceBetween; Body.Add(top);
            var back = UiArt.Gold("Trò khác", () => { game = null; phase = 0; Host.Refresh(); }, 26, 12); back.SetEnabled(phase != 1); top.Add(back);
            top.Add(Lbl($"Linh Thạch {Fmt.Num(c.LsT)}  ·  Linh Thạch khóa {Fmt.Num(c.LsK)}", 13, GOLD, true));

            // Hai bên: NPC trái, người chơi phải, giữa là đồng hồ và kết quả
            var duel = Row(); duel.style.justifyContent = Justify.SpaceAround; duel.style.alignItems = Align.Center; duel.style.marginTop = 8; Body.Add(duel);
            duel.Add(Side(Folk.NPC_NAME, true));
            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.alignItems = Align.Center; mid.style.width = 150;
            if (phase == 2 && last != null)
            {
                string t = last.Win > 0 ? "Thắng!" : last.Win < 0 ? "Thua" : "Hòa";
                mid.Add(Lbl(t, 30, last.Win > 0 ? WIN : last.Win < 0 ? LOSE : GOLD, true));
                string kind = last.Locked ? "Linh Thạch khóa" : "Linh Thạch";
                var n = UiB.Note(last.Win > 0 ? $"+{Fmt.Num(last.Bet)} {kind}" : last.Win < 0 ? $"−{Fmt.Num(last.Bet)} {kind}" : "Ra lại ngay…", 13, last.Win > 0 ? WIN : last.Win < 0 ? LOSE : UiB.Dim);
                n.style.unityTextAlign = TextAnchor.MiddleCenter; mid.Add(n);
            }
            else
            {
                clock = Lbl(phase == 1 ? Mathf.CeilToInt(until - Time.unscaledTime).ToString() : "VS", 40, GOLD, true); mid.Add(clock);
                mid.Add(UiB.Note(phase == 1 ? "giây để chọn" : "Oẳn, tù, xì!", 12));
            }
            duel.Add(mid);
            duel.Add(Side(c.Name, false));

            // Ba thứ để ra: chỉ chọn được khi đang đếm giờ
            var picks = Row(); picks.style.justifyContent = Justify.Center; picks.style.marginTop = 10; Body.Add(picks);
            foreach (var id in Folk.RPS)
            {
                var k = id; bool sel = pick == id && phase >= 1;
                var b = new Button(() => { if (phase != 1) return; pick = k; Host.Refresh(); }) { text = "" };
                b.style.backgroundColor = Color.clear; b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
                b.style.marginLeft = b.style.marginRight = 10; b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
                b.style.alignItems = Align.Center;
                float sz = sel ? 96 : 84;
                var fr = UiArt.Framed("Hud/vien_chieu", sz); fr.pickingMode = PickingMode.Ignore;
                var im = new Image { image = Hand(k), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.style.width = im.style.height = sz * 0.8f;
                fr.Add(im); b.Add(fr);
                var nl = Lbl(Folk.RPS_NAME[k], 13, sel ? GOLD : "#f6ead0", sel); nl.pickingMode = PickingMode.Ignore; b.Add(nl);
                b.style.opacity = phase == 1 || sel ? 1f : 0.55f;
                picks.Add(b);
            }

            // Cược và nút hành động
            var act = new VisualElement(); act.style.alignItems = Align.Center; act.style.marginTop = 10; Body.Add(act);
            if (phase == 1)
            {
                act.Add(UiB.Note($"Đang cược {Fmt.Num(bet)} {(locked ? "Linh Thạch khóa" : "Linh Thạch")}", 13, GOLD));
                act.Add(UiArt.Gold("Chọn", () => Throw(App.G), 36, 16));
            }
            else if (phase == 2 && last != null && last.Win == 0)
                act.Add(UiB.Note("Hòa: cùng cược, ra lại sau giây lát.", 13, GOLD));
            else
            {
                act.Add(BetRow(g));
                act.Add(UiArt.Gold(phase == 2 ? "Ván mới" : "Vào ván", () => Start(App.G), 36, 16));
                act.Add(UiB.Note("Búa đập Kéo, Kéo cắt Bao, Bao trùm Búa. Thắng nhận thêm đúng số đã cược, thua mất số đó.", 12));
            }
        }

        /// <summary>Một bên: bảng tên trên khung thẻ phái, ô tay trong khung chân dung mây cuộn</summary>
        VisualElement Side(string name, bool foe)
        {
            var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.alignItems = Align.Center; col.style.width = 200;
            var plate = UiArt.Plate(name, 30); plate.style.width = 200; plate.style.marginBottom = 4; col.Add(plate);
            var fr = UiArt.Framed("Hud/khung_chan_dung", 150); fr.pickingMode = PickingMode.Ignore;
            string show = foe ? (phase == 2 && last != null ? last.Foe : null) : (phase == 2 && last != null ? last.Me : pick);
            var im = new Image { image = show != null ? Hand(show) : null, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            im.style.width = im.style.height = 104; im.style.marginTop = 6;
            var mark = Lbl("?", 54, GOLD, true); mark.pickingMode = PickingMode.Ignore; Abs(mark, 0, 0, 0, 0); mark.style.unityTextAlign = TextAnchor.MiddleCenter;
            mark.style.display = show == null && !(foe && phase == 1) ? DisplayStyle.Flex : DisplayStyle.None;
            fr.Add(im); fr.Add(mark);
            if (foe) { foeImg = im; foeMark = mark; }
            col.Add(fr);
            return col;
        }

        /// <summary>Loại cược (thường, khóa) và số cược: −10, −1, ô gõ, +1, +10, ×2, Tất cả</summary>
        VisualElement BetRow(Game g)
        {
            var box = new VisualElement(); box.style.alignItems = Align.Center; box.style.marginBottom = 4;
            var kinds = Row(); kinds.style.justifyContent = Justify.Center; kinds.style.marginBottom = 4;
            foreach (var lk in new[] { false, true })
            {
                var k = lk; var b = UiArt.Gold(lk ? "Linh Thạch khóa" : "Linh Thạch", () => { locked = k; Host.Refresh(); }, 28, 13);
                b.style.opacity = locked == lk ? 1f : 0.5f; kinds.Add(b);
            }
            box.Add(kinds);
            var row = Row(); row.style.alignItems = Align.Center; row.style.justifyContent = Justify.Center;
            double have = locked ? g.C.LsK : g.C.LsT;
            void Set(double v) { bet = System.Math.Max(Folk.MIN_BET, System.Math.Floor(v)); Host.Refresh(); }
            row.Add(UiArt.Gold("−10", () => Set(bet - 10), 26, 12)); row.Add(UiArt.Gold("−1", () => Set(bet - 1), 26, 12));
            var f = new TextField { value = Fmt.Num(bet) }; f.style.width = 120; f.style.fontSize = 14;
            f.RegisterValueChangedCallback(e => { var s = new System.Text.StringBuilder(); foreach (var ch in e.newValue) if (char.IsDigit(ch)) s.Append(ch); if (double.TryParse(s.ToString(), out var v) && v >= Folk.MIN_BET) bet = System.Math.Floor(v); });
            var fb = UiArt.Field(f, "Cược", 32); fb.style.width = 190; fb.style.marginLeft = fb.style.marginRight = 4; row.Add(fb);
            row.Add(UiArt.Gold("+1", () => Set(bet + 1), 26, 12)); row.Add(UiArt.Gold("+10", () => Set(bet + 10), 26, 12));
            row.Add(UiArt.Gold("×2", () => Set(bet * 2), 26, 12)); row.Add(UiArt.Gold("Tất cả", () => Set(have), 26, 12));
            box.Add(row);
            return box;
        }

        void Start(Game g)
        {
            if (g == null) return;
            var why = g.RpsWhy(bet, locked);
            if (why != null) { App.Hud.Toast(why); return; }
            phase = 1; pick = null; last = null; until = Time.unscaledTime + (float)Folk.RPS_TIME; Host.Refresh();
        }

        void Throw(Game g)
        {
            if (g == null || phase != 1) return;
            var r = g.Rps(pick, bet, locked);
            if (r == null) { App.Hud.Toast(g.RpsWhy(bet, locked) ?? "Không chơi được lúc này."); phase = 0; Host.Refresh(); return; }
            last = r; pick = r.Me; phase = 2; again = Time.unscaledTime + 1.4f; Host.Refresh();
        }

        public override void Frame(Game g)
        {
            if (game == null) return;
            float now = Time.unscaledTime;
            if (phase == 1)
            {
                float left = until - now;
                if (clock != null) clock.text = Mathf.Max(0, Mathf.CeilToInt(left)).ToString();
                // Tay NPC đảo liên tục cho tới lúc lật
                if (foeImg != null && now >= shuffleT) { shuffleT = now + 0.12f; shuffle = (shuffle + 1) % Folk.RPS.Length; foeImg.image = Hand(Folk.RPS[shuffle]); }
                if (left <= 0) Throw(g);
            }
            else if (phase == 2 && last != null && last.Win == 0 && now >= again) Start(g);
        }
    }
}
