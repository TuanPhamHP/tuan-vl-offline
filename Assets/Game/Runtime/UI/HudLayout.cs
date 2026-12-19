using System;
using System.Collections.Generic;
using System.Text;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bố cục HUD kiểu nhập vai kiếm hiệp trên điện thoại (18/12/2026), dùng chung cho máy tính: trên trái chân dung, cấp, ba thanh;
    /// giữa trên khung mục tiêu; trên phải hàng icon tính năng và minimap; bên trái bảng nhiệm vụ gập được; dưới giữa nhật ký có tab;
    /// dưới phải cụm chiêu vòng cung quanh nút đánh thường, nút Khóa, hàng ô nhanh; dưới trái joystick và dòng khung/giây, giờ.
    /// Màu theo token của Theme (màu nhấn theo phái). Chỉ đọc state, nút gọi lệnh qua App; chữ chỉ gán lại khi giá trị đổi.
    /// </summary>
    public sealed partial class Hud
    {
        const float M = 12;

        /* ---------- Phần tử ---------- */
        VisualElement meBox, portraitRing, lvlBadge, trBox, iconGrid, mmBox, mmInner, mmDot, mmMarks;
        VisualElement questBox, questBody, questFold, logWrap, logFold, cluster, lockBtn, talkBtn, quick, qHp, qMp, qAuto;
        Label talkName; string talkId;
        /// <summary>NPC đứng trong tầm này (ô) thì hiện nút nói chuyện nhanh cạnh cụm chiêu, khỏi phải chạm vào NPC (chủ dự án 19/12/2026)</summary>
        const double TALK_R = 3.5;
        HudIcon portraitArt, tgtArt, questFoldArt, logFoldArt, autoArt;
        Label lvlTxt, meSect, mmName, mmXY, questTitle, bountyTxt, infoTxt, qHpN, qMpN, qAutoN;
        readonly List<Label> keyLabels = new List<Label>();
        readonly List<VisualElement> questTabs = new List<VisualElement>(), logTabs = new List<VisualElement>();

        sealed class MenuItem { public string Id; public VisualElement Btn, Ring; public HudIcon Art; public Label Key, Name; public bool On; }
        readonly List<MenuItem> menuItems = new List<MenuItem>();
        static readonly (string id, string name, string kind)[] MENU =
        {
            ("bag", "Túi đồ", "bag"), ("char", "Nhân vật", "char"), ("skills", "Võ công", "skills"),
            ("quests", "Nhiệm vụ", "quests"), ("map", "Bản đồ", "map"), ("shop-linh", "Linh Phường", "shop"), ("settings", "Cài đặt", "settings"),
        };

        /// <summary>Nút chiêu: ô chuột trái (nút to ở góc), ô chuột phải (nút nhỏ phía trong), hoặc chiêu trên cung (Slot null)</summary>
        sealed class SkillBtn
        {
            public string Id, Elem, Slot, LastKey; public VisualElement El; public HudIcon Cd; public Label Glyph, Tier, Secs, Key;
            /// <summary>Ô của bộ chiêu (0 tới BAR_SLOTS − 1); −1 là ô chuột</summary>
            public int Bar = -1;
            public double Max, LastLeft = -1, LastTier = -1; public int LastSec = -1; public string LastState;
        }
        readonly List<SkillBtn> sk = new List<SkillBtn>();
        readonly List<Label> touchChips = new List<Label>();
        /// <summary>Nút đổi bộ chiêu (1 tới BAR_SETS) dưới cụm chiêu</summary>
        readonly List<VisualElement> setPills = new List<VisualElement>();
        VisualElement pillBar; int lastSet = -1;

        /* ---------- Trạng thái hiển thị (chỉ cập nhật khi đổi) ---------- */
        string toneSect, meKey, meSectK, meBranchK, tgtKey, mmMap, botStatus;
        double lastLvl = -1, lastMoney = -1, lastHpN = -1, lastMpN = -1, lastTgt = -1;
        int mmObjs = -1, mmX = int.MinValue, mmY = int.MinValue, questTab, logTab;
        bool questOpen = true, logOpen = true, lastBot, lastBotSet;
        float mmW, mmH, mmS = 150;
        Vector2 mmLast = new Vector2(-1e6f, 0);

        static Color T(string hex, float a = 1) => Theme.Col(hex, a);

        static VisualElement El(bool pick = false)
        {
            var e = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
            return e;
        }

        static void Size(VisualElement e, float w, float h) { e.style.width = w; e.style.height = h; }

        static void Fill(VisualElement e, float pad = 0)
        {
            e.style.position = Position.Absolute;
            e.style.left = Length.Percent(pad); e.style.top = Length.Percent(pad); e.style.right = Length.Percent(pad); e.style.bottom = Length.Percent(pad);
        }

        static void Ring(VisualElement e, Color col, float w) { e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w; e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = col; }

        static void SetText(Label l, string t) { if (l.text != t) l.text = t; }

        /// <summary>Nhãn phím tắt nhỏ ở góc nút (chỉ hiện khi dùng chuột, bàn phím)</summary>
        Label KeyChip(string t, VisualElement parent, float? left = -4, float? top = -4, float? right = null)
        {
            var k = Lbl(t, 10, Theme.TX2, true); Abs(k, left, top, right);
            k.style.backgroundColor = T(Theme.BG0, 0.9f); Round(k, 3);
            k.style.paddingLeft = k.style.paddingRight = 3; k.style.whiteSpace = WhiteSpace.NoWrap;
            parent.Add(k); keyLabels.Add(k); return k;
        }

        /* ---------- Dựng ---------- */
        void BuildCorners()
        {
            // Góc trên trái: chân dung tròn (bấm mở Nhân vật), huy hiệu cấp, tên, phái, máu, nội lực, kinh nghiệm
            meBox = El(); Abs(meBox, M, M); meBox.style.flexDirection = FlexDirection.Row; meBox.style.alignItems = Align.FlexStart;
            portraitRing = El(true); portraitRing.style.backgroundColor = T(Theme.BG1, 0.9f);
            portraitRing.AddManipulator(new Clickable(() => Panels?.Toggle("char")));
            portraitArt = new HudIcon("person"); Fill(portraitArt, 14); portraitRing.Add(portraitArt);
            lvlBadge = El(); Abs(lvlBadge, null, null, -6, -6); lvlBadge.style.backgroundColor = T(Theme.BG0, 0.95f);
            lvlBadge.style.alignItems = Align.Center; lvlBadge.style.justifyContent = Justify.Center;
            lvlTxt = Lbl("", 13, Theme.TX1, true); lvlBadge.Add(lvlTxt); portraitRing.Add(lvlBadge);
            meBox.Add(portraitRing);
            // Hàng thanh máu, nội lực, kinh nghiệm, tên, icon trạng thái (HudTop.cs)
            meBox.Add(BuildTopCol()); hud.Add(meBox);

            // Giữa trên: mục tiêu (chân dung nhỏ, tên, cấp, phần trăm máu)
            tgtBox = El(); Abs(tgtBox, null, M); tgtBox.style.left = Length.Percent(50); tgtBox.style.translate = new Translate(Length.Percent(-50), 0);
            tgtBox.style.flexDirection = FlexDirection.Row; tgtBox.style.alignItems = Align.Center;
            tgtBox.style.backgroundColor = T(Theme.BG0, 0.72f); Round(tgtBox, 4); tgtBox.style.paddingLeft = tgtBox.style.paddingRight = 8; tgtBox.style.paddingTop = tgtBox.style.paddingBottom = 5;
            var face = El(); Size(face, 40, 40); Round(face, 20); face.style.backgroundColor = T(Theme.BG2, 0.95f); Ring(face, T("#c8443a", 0.8f), 1.5f);
            tgtArt = new HudIcon("mob"); Fill(tgtArt, 16); face.Add(tgtArt); tgtBox.Add(face);
            var tc = El(); tc.style.marginLeft = 8;
            tgtName = Lbl("", 14, "#ffcfb8", true); tgtName.style.whiteSpace = WhiteSpace.NoWrap;
            tgtBar = MkBar("#c8443a", 200, 12); tgtBar.Pct = true;
            tc.Add(tgtName); tc.Add(tgtBar.El); tgtBox.Add(tc);
            tgtBox.style.display = DisplayStyle.None; hud.Add(tgtBox);

            // Góc trên phải: hàng icon tính năng (bên trái), minimap vuông có tên map, tọa độ, tiền (bên phải)
            trBox = El(); Abs(trBox, null, M, M); trBox.style.flexDirection = FlexDirection.Row; trBox.style.alignItems = Align.FlexStart;
            iconGrid = El(); iconGrid.style.flexDirection = FlexDirection.Row; iconGrid.style.flexWrap = Wrap.Wrap; iconGrid.style.justifyContent = Justify.FlexEnd;
            iconGrid.style.marginRight = 8; trBox.Add(iconGrid);
            var mmCol = El(); mmCol.style.alignItems = Align.FlexEnd;
            mmBox = El(true); mmBox.style.overflow = Overflow.Hidden; mmBox.style.backgroundColor = T(Theme.BG0, 0.85f); Round(mmBox, 4);
            mmBox.AddManipulator(new Clickable(() => Panels?.Toggle("map")));
            mmInner = El(); mmInner.style.position = Position.Absolute; mmInner.style.left = 0; mmInner.style.top = 0; mmBox.Add(mmInner);
            mmMarks = El(); Fill(mmMarks); mmInner.Add(mmMarks);
            mmDot = El(); Abs(mmDot); Size(mmDot, 9, 9); Round(mmDot, 4.5f); mmDot.style.backgroundColor = T("#7ff0c8"); Ring(mmDot, T("#120807"), 1.5f);
            mmDot.style.left = Length.Percent(50); mmDot.style.top = Length.Percent(50); mmDot.style.translate = new Translate(-4.5f, -4.5f); mmBox.Add(mmDot);
            mmName = Lbl("", 12, Theme.TX1, true); Abs(mmName, 0, 0, 0); mmName.style.unityTextAlign = TextAnchor.MiddleCenter;
            mmName.style.backgroundColor = T(Theme.BG0, 0.7f); mmName.style.whiteSpace = WhiteSpace.NoWrap; mmName.style.paddingTop = mmName.style.paddingBottom = 2; mmBox.Add(mmName);
            mmXY = Lbl("", 11, Theme.TX2); Abs(mmXY, null, null, 4, 2); mmXY.style.backgroundColor = T(Theme.BG0, 0.6f); mmXY.style.paddingLeft = mmXY.style.paddingRight = 3; mmBox.Add(mmXY);
            mmCol.Add(mmBox);
            coin = Lbl("", 12, "#ffd75a"); coin.style.marginTop = 3; mmCol.Add(coin);
            trBox.Add(mmCol); hud.Add(trBox);

            // Bên trái: bảng nhiệm vụ gập mở, tab dọc Nhiệm vụ, Truy nã
            questBox = El(); Abs(questBox, M, 150); questBox.style.flexDirection = FlexDirection.Row; questBox.style.alignItems = Align.FlexStart;
            var strip = El(); strip.style.marginRight = 4;
            questFold = TabBtn(strip, "left", () => { questOpen = !questOpen; QuestShow(); }, out questFoldArt);
            questTabs.Add(TabBtn(strip, "quests", () => { questTab = 0; questOpen = true; QuestShow(); }, out _));
            questTabs.Add(TabBtn(strip, "lock", () => { questTab = 1; questOpen = true; QuestShow(); }, out _));
            questBox.Add(strip);
            questBody = El(); questBody.style.width = 380; questBody.style.overflow = Overflow.Hidden;
            questBody.style.backgroundColor = T(Theme.BG0, 0.6f); Round(questBody, 4); questBody.style.paddingLeft = questBody.style.paddingRight = 6; questBody.style.paddingTop = questBody.style.paddingBottom = 4;
            questTitle = Lbl("", 13, Theme.TX1, true); questTitle.style.marginBottom = 2; questBody.Add(questTitle);
            track = El(); questBody.Add(track);
            bountyTxt = Lbl("", 14, Theme.TX1, true); questBody.Add(bountyTxt);
            questBox.Add(questBody); hud.Add(questBox);
            QuestShow();

            // Dưới giữa: nhật ký có tab Tổng hợp, Chiến đấu, Hệ thống; gập được
            logWrap = El(); Abs(logWrap, null, null, null, M); logWrap.style.width = 460;
            var head = El(); head.style.flexDirection = FlexDirection.Row; head.style.alignItems = Align.Center;
            string[] tabs = { "Tổng hợp", "Chiến đấu", "Hệ thống" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int k = i; var b = El(true); b.style.paddingLeft = b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 4; b.style.marginRight = 3;
                Round(b, 3); b.Add(Lbl(tabs[i], 13, Theme.TX1, true));
                b.AddManipulator(new Clickable(() => { logTab = k; logOpen = true; LogShow(); }));
                head.Add(b); logTabs.Add(b);
            }
            var sp = El(); sp.style.flexGrow = 1; head.Add(sp);
            logFold = El(true); Size(logFold, 30, 24); Round(logFold, 3); logFold.style.backgroundColor = T(Theme.BG1, 0.8f);
            logFoldArt = new HudIcon("down"); Fill(logFoldArt, 12); logFold.Add(logFoldArt);
            logFold.AddManipulator(new Clickable(() => { logOpen = !logOpen; LogShow(); }));
            head.Add(logFold); logWrap.Add(head);
            logBox = El(); logBox.style.backgroundColor = T(Theme.BG0, 0.55f); Round(logBox, 4); logBox.style.marginTop = 2;
            logBox.style.paddingLeft = logBox.style.paddingRight = 8; logBox.style.paddingTop = logBox.style.paddingBottom = 4;
            for (int i = 0; i < logLbl.Length; i++) { logLbl[i] = Lbl("", 14, null, true); logLbl[i].style.display = DisplayStyle.None; logBox.Add(logLbl[i]); }
            logWrap.Add(logBox); hud.Add(logWrap);
            LogShow();

            // Dưới phải: cụm chiêu (dựng theo phái ở BuildSkills), nút Khóa, hàng ô nhanh, trạng thái auto
            cluster = El(); Abs(cluster, null, null, 0, 0); hud.Add(cluster);
            lockBtn = El(true); lockBtn.style.backgroundColor = T(Theme.BG1, 0.88f);
            var la = new HudIcon("lock"); Fill(la, 20); la.style.bottom = Length.Percent(30); lockBtn.Add(la);
            var ll = Lbl("Khóa", 11, Theme.TX1, true); Abs(ll, 0, null, 0, 0); ll.style.bottom = Length.Percent(10); ll.style.unityTextAlign = TextAnchor.MiddleCenter; lockBtn.Add(ll);
            KeyChip("Tab", lockBtn, null, -6, -10);
            lockBtn.RegisterCallback<PointerDownEvent>(e => { app?.Cycle(); e.StopPropagation(); });
            cluster.Add(lockBtn);
            // Nút nói chuyện nhanh: chỉ hiện khi có NPC đứng gần, chạm là mở bảng của NPC đó
            talkBtn = El(true); talkBtn.style.backgroundColor = T(Theme.BG1, 0.88f); talkBtn.style.display = DisplayStyle.None;
            var ta = new HudIcon("talk"); Fill(ta, 18); talkBtn.Add(ta);
            talkName = Lbl("", 11, "#86ff5c", true); Abs(talkName, null, null, null, null); talkName.style.top = Length.Percent(100); talkName.style.left = Length.Percent(50);
            talkName.style.translate = new Translate(Length.Percent(-50), 0); talkName.style.whiteSpace = WhiteSpace.NoWrap; talkName.style.marginTop = 1; talkBtn.Add(talkName);
            talkBtn.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); if (talkId != null) app?.Talk(talkId); });
            cluster.Add(talkBtn);

            quick = El(); Abs(quick, null, null, 300, M); quick.style.flexDirection = FlexDirection.Row; hud.Add(quick);
            qHp = QuickSlot("hp", "1", () => app?.Pot("hp"), out qHpN, out _);
            qMp = QuickSlot("mp", "2", () => app?.Pot("mp"), out qMpN, out _);
            qAuto = QuickSlot("auto", "Space", () => app?.ToggleBot(), out qAutoN, out autoArt);
            qAutoN.text = "Auto";
            botTxt = Lbl("", 12, "#cfe8c8"); Abs(botTxt, null, null, 300, 80); botTxt.style.unityTextAlign = TextAnchor.LowerRight;
            botTxt.style.backgroundColor = T(Theme.BG0, 0.5f); Round(botTxt, 3); botTxt.style.paddingLeft = botTxt.style.paddingRight = 4;
            hud.Add(botTxt);

            // Dưới trái: dòng khung/giây và giờ (dưới joystick khi cảm ứng)
            infoTxt = Lbl("", 11, Theme.TX2); Abs(infoTxt, 6, null, null, 2); infoTxt.style.whiteSpace = WhiteSpace.NoWrap; hud.Add(infoTxt);
        }

        VisualElement TabBtn(VisualElement strip, string kind, Action fn, out HudIcon art)
        {
            var b = El(true); Size(b, 40, 40); Round(b, 4); b.style.marginBottom = 4; b.style.backgroundColor = T(Theme.BG1, 0.82f);
            art = new HudIcon(kind); Fill(art, 18); b.Add(art);
            b.AddManipulator(new Clickable(fn)); strip.Add(b); return b;
        }

        VisualElement QuickSlot(string kind, string key, Action fn, out Label n, out HudIcon art)
        {
            var b = El(true); Round(b, 8); b.style.backgroundColor = T(Theme.BG1, 0.88f); b.style.marginLeft = 8;
            art = new HudIcon(kind); Fill(art, 14); art.style.bottom = Length.Percent(24); b.Add(art);
            n = Lbl("", 11, Theme.TX1, true); Abs(n, 0, null, 0, 2); n.style.unityTextAlign = TextAnchor.MiddleCenter; n.style.whiteSpace = WhiteSpace.NoWrap; b.Add(n);
            KeyChip(key, b);
            b.RegisterCallback<PointerDownEvent>(e => { fn(); e.StopPropagation(); });
            quick.Add(b); return b;
        }

        /// <summary>Hàng icon tính năng thay thanh menu chữ cũ của PanelHost (phím tắt vẫn do PanelHost xử lý)</summary>
        void BuildMenu()
        {
            iconGrid.Clear(); menuItems.Clear();
            foreach (var (id, name, kind) in MENU)
            {
                var it = new MenuItem { Id = id };
                it.Btn = El(true); it.Btn.style.alignItems = Align.Center; it.Btn.style.justifyContent = Justify.FlexStart;
                it.Ring = El(); it.Ring.style.backgroundColor = T(Theme.BG1, 0.85f);
                it.Art = new HudIcon(kind); Fill(it.Art, 20); it.Ring.Add(it.Art);
                it.Btn.Add(it.Ring);
                it.Name = Lbl(name, 13, Theme.TX1, true); it.Name.style.marginTop = 2; it.Name.style.whiteSpace = WhiteSpace.NoWrap;
                it.Name.style.unityTextOutlineWidth = 0.22f;
                it.Btn.Add(it.Name);
                var k = Panels?.KeyOf(id); if (k != null) it.Key = KeyChip(k, it.Btn, null, -2, 0);
                var pid = id; it.Btn.AddManipulator(new Clickable(() => Panels?.Toggle(pid)));
                iconGrid.Add(it.Btn); menuItems.Add(it);
            }
            toneSect = null; Layout();
        }

        /// <summary>
        /// Cụm chiêu (chủ dự án chốt 18/12/2026 theo video game kiếm hiệp trên điện thoại): nút đánh chính to ở góc (ô chuột trái, mặc
        /// định đòn thường); quanh nó là 8 ô của bộ chiêu đang dùng, 3 ô vòng trong và 5 ô vòng ngoài; dưới cụm là hàng nút 1 tới 4 để
        /// đổi bộ. Chạm ô có chiêu là tung (giữ hoặc kéo để nhắm), chạm ô trống hoặc chạm lại nút bộ đang dùng thì mở bảng Bộ chiêu để
        /// xếp. Ô chuột phải chỉ hiện khi dùng chuột. Chuột: bấm ô chuột mở bảng chọn chiêu; cảm ứng: chip "Đổi" mở bảng chọn.
        /// </summary>
        void BuildSkills(Game g)
        {
            sect = g.C.Sect; branch = g.C.Branch; ClosePicker();
            foreach (var s in sk) { s.El.RemoveFromHierarchy(); keyLabels.Remove(s.Key); }
            foreach (var c in touchChips) c.RemoveFromHierarchy();
            sk.Clear(); touchChips.Clear();
            sk.Add(MakeSkill(null, "L", 0)); sk.Add(MakeSkill(null, "R", 1));
            for (int i = 0; i < Chars.BAR_SLOTS; i++) { var b = MakeSkill(g.BarSkill(i), null, i + 2); b.Bar = i; if (b.Id == null) b.Glyph.text = (i + 1).ToString(); sk.Add(b); }
            if (pillBar == null)
            {
                pillBar = El(); pillBar.style.backgroundColor = T(Theme.BG0, 0.55f); cluster.Add(pillBar);
                for (int i = 0; i < Chars.BAR_SETS; i++)
                {
                    int k = i; var p = El(true); p.style.alignItems = Align.Center; p.style.justifyContent = Justify.Center;
                    var n = Lbl((i + 1).ToString(), 13, Theme.TX1, true); p.Add(n);
                    p.RegisterCallback<PointerDownEvent>(e =>
                    {
                        e.StopPropagation(); var gg = app?.G; if (gg == null) return;
                        if (gg.BarSet == k) Panels?.Toggle("bar"); else gg.SetBar(k);
                    });
                    cluster.Add(p); setPills.Add(p);
                }
            }
            lastSet = -1; toneSect = null; Layout();
        }

        SkillBtn MakeSkill(string id, string slot, int i)
        {
            var d = id == null ? null : Skills.SKILL[id];
            var b = new SkillBtn { Id = id, Elem = d?.Elem, Slot = slot };
            b.El = El(true);
            b.Glyph = Lbl(d != null ? Initials(d.Name) : "", 17, Theme.TX1, true); Fill(b.Glyph); b.Glyph.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.Glyph.style.unityTextOutlineColor = Color.black; b.Glyph.style.unityTextOutlineWidth = 0.12f;
            b.El.Add(b.Glyph);
            b.Cd = new HudIcon("cd"); Fill(b.Cd); b.Cd.Paint(new Color(0, 0, 0, 0.62f), Color.black); b.El.Add(b.Cd);
            b.Secs = Lbl("", 18, "#ffffff", true); Fill(b.Secs); b.Secs.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.Secs.style.unityTextOutlineColor = Color.black; b.Secs.style.unityTextOutlineWidth = 0.15f; b.El.Add(b.Secs);
            // Cấp chiêu: số vàng có viền tối ở giữa đáy nút (cỡ chữ đặt theo cỡ nút ở Layout)
            b.Tier = Lbl("", 15, "#ffe15a", true); Abs(b.Tier, 0, null, 0, 0); b.Tier.style.unityTextAlign = TextAnchor.LowerCenter;
            b.Tier.style.unityTextOutlineWidth = 0.25f; b.Tier.style.display = DisplayStyle.None; b.El.Add(b.Tier);
            b.Key = KeyChip(slot == "L" ? "Trái" : slot == "R" ? "Phải" : "", b.El, -2, -2);
            if (slot == null) b.Key.style.display = DisplayStyle.None;
            if (slot != null)
            {
                var m = slot;
                b.El.RegisterCallback<PointerDownEvent>(e =>
                {
                    e.StopPropagation();
                    // Chuột: mở bảng chọn chiêu cho ô; cảm ứng: tung chiêu trong ô (ô phải trống thì mở bảng chọn), giữ hoặc kéo để nhắm
                    if (!Quality.Touch || (m == "R" && app?.G?.SlotSkill("R") == null)) TogglePicker(m); else SkillDown(e, b);
                });
                // Chip "Đổi" (chỉ cảm ứng): mở bảng chọn chiêu cho ô này
                var sw = Lbl("Đổi", 11, Theme.TX1, true); sw.pickingMode = PickingMode.Position;
                if (m == "L") Abs(sw, -8, null, null, -4); else { Abs(sw, null, null, null, -16); sw.style.left = Length.Percent(50); sw.style.translate = new Translate(Length.Percent(-50), 0); }
                sw.style.backgroundColor = T(Theme.BG2, 0.95f); Round(sw, 4); sw.style.paddingLeft = sw.style.paddingRight = 6; sw.style.paddingTop = sw.style.paddingBottom = 2;
                sw.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); TogglePicker(m); });
                b.El.Add(sw); touchChips.Add(sw);
            }
            else
            {
                var sid = id;
                b.El.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); SkillDown(e, b); });
            }
            b.El.RegisterCallback<PointerMoveEvent>(e => AimMove(e, b));
            b.El.RegisterCallback<PointerUpEvent>(e => AimUp(e, b));
            b.El.RegisterCallback<PointerCancelEvent>(e => { if (aimBtn == b) AimEnd(); });
            cluster.Add(b.El);
            return b;
        }

        /// <summary>
        /// Chạm một nút chiêu: chiêu quanh thân, chiêu chưa dùng được (chưa học, đang hồi, thiếu nội lực) thì xử lý ngay như cũ; chiêu
        /// nhắm được thì chờ thả (chạm nhanh là tung vào mục tiêu, giữ hoặc kéo là nhắm điểm, xem HudCast.cs)
        /// </summary>
        void SkillDown(PointerDownEvent e, SkillBtn b)
        {
            var g = app?.G; if (g == null) return;
            string id = b.Slot != null ? g.SlotSkill(b.Slot) : b.Id; var s = id != null ? Skills.SKILL[id] : null;
            if (b.Bar >= 0 && s == null) { Panels?.Open("bar"); return; }
            if (s == null || Skills.SelfCast(s) || g.CanCast(id) != "ok" || aimBtn != null) { QuickCast(b); return; }
            AimDown(e, b, id);
        }

        /// <summary>Tô nút chiêu theo hệ: nền nhuốm màu hệ, viền màu hệ (ô chuột trái viền màu nhấn của phái)</summary>
        void PaintSkill(SkillBtn b, Theme.Tone t)
        {
            string eh = ElemHex(b.Elem, t);
            // Tranh icon chiêu của agent thiết kế (theo id chiêu); thiếu tranh thì giữ nền màu ngũ hành và chữ cái tạm
            var tex = IconArt.Skill(b.Id);
            b.El.style.backgroundImage = tex != null ? new StyleBackground(tex) : new StyleBackground(StyleKeyword.None);
            b.El.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            if (b.Glyph != null) b.Glyph.style.display = tex != null ? DisplayStyle.None : DisplayStyle.Flex;
            if (b.Id == null) { b.El.style.backgroundColor = T(Theme.BG1, 0.7f); Ring(b.El, T(t.Ac, 0.35f), 1.5f); return; }
            b.El.style.backgroundColor = Theme.Mix(Theme.BG1, eh, b.Slot == "L" ? 0.3f : 0.38f);
            Ring(b.El, b.Slot == "L" ? T(t.Ac) : T(eh, 0.95f), b.Slot == "L" ? 3 : 2);
        }

        /// <summary>Chữ tạm trên nút chiêu: chữ cái đầu của hai từ đầu (tới khi có icon PNG 128)</summary>
        static string Initials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "?";
            var w = name.Split(' ');
            return w.Length > 1 && w[1].Length > 0 ? $"{char.ToUpperInvariant(w[0][0])}{char.ToUpperInvariant(w[1][0])}" : char.ToUpperInvariant(name[0]).ToString();
        }

        static string ElemHex(string e, Theme.Tone t) =>
            e == "kim" ? Theme.KIM : e == "moc" ? Theme.MOC : e == "thuy" ? Theme.THUY : e == "hoa" ? Theme.HOA : e == "tho" ? Theme.THO : t.Ac2;

        /* ---------- Bố cục theo cỡ màn hình và chế độ cảm ứng ---------- */
        /// <summary>Đặt cỡ, chỗ mọi phần theo đơn vị panel; gọi khi đổi cỡ màn hình, bật tắt cảm ứng, dựng lại cụm chiêu</summary>
        void Layout()
        {
            if (cluster == null) return;
            bool t = Quality.Touch;
            float u = t ? Mathf.Max(64, touchSize) : 62;
            float W = rootSize.x > 1 ? rootSize.x - hud.style.left.value.value - hud.style.right.value.value : 1600;
            float H = rootSize.y > 1 ? rootSize.y - hud.style.top.value.value - hud.style.bottom.value.value : 900;
            // Màn dọc (điện thoại cầm đứng, chủ dự án 19/12/2026): bề ngang chỉ đủ một cột mỗi bên, nên menu thành một cột dưới
            // minimap, khung mục tiêu xuống dưới khung người chơi, ô nhanh và nhật ký lên trên joystick, bên trái cụm chiêu
            bool tall = t && H > W * 1.15f;

            // Cụm chiêu: tâm nút đánh chính cách mép phải cr, cách đáy cb (chừa hàng nút đổi bộ ở đáy); 3 ô vòng trong bán kính ri
            // (178°, 133°, 88°), 5 ô vòng ngoài bán kính R (183° tới 83°, cách 25°); nút Khóa nhỏ ở trên cùng bên phải;
            // ô chuột phải (chỉ khi dùng chuột) ở ngoài cùng bên trái
            float ub = 1.25f * u, R = 2.5f * u, cr = M + 0.72f * u, cb = cr + 0.62f * u, ri = 1.42f * u, us = 0.75f * u;
            float span = cr + R + 0.5f * u + (t ? 4 : 1.2f * u);
            Size(cluster, span, cb + R + 1.6f * u);
            foreach (var b in sk)
            {
                float d, r, deg;
                if (b.Slot == "L") { d = ub; r = 0; deg = 0; }
                else if (b.Slot == "R") { d = us; r = R + 1.0f * u; deg = 180; b.El.style.display = t ? DisplayStyle.None : DisplayStyle.Flex; }
                else if (b.Bar < 3) { d = u; r = ri; deg = 178 - 45 * b.Bar; }
                else { d = u; r = R; deg = 183 - 25 * (b.Bar - 3); }
                float a = deg * Mathf.Deg2Rad, cx = r * Mathf.Cos(a), cy = r * Mathf.Sin(a);
                Abs(b.El, null, null, cr - cx - d / 2, cb + cy - d / 2); Size(b.El, d, d); Round(b.El, d / 2);
                b.Glyph.style.fontSize = Mathf.Round(d * (b.Slot == "L" ? 0.3f : 0.32f));
                b.Secs.style.fontSize = Mathf.Round(d * 0.34f);
                b.Tier.style.fontSize = Mathf.Round(d * 0.26f);
            }
            {
                float a = 86 * Mathf.Deg2Rad, rl = R + 0.95f * u;
                Abs(lockBtn, null, null, cr - rl * Mathf.Cos(a) - us / 2, cb + rl * Mathf.Sin(a) - us / 2); Size(lockBtn, us, us); Round(lockBtn, us / 2);
                // Nút nói chuyện nhanh: cùng vòng với nút Khóa, lùi sang trái
                float at = 112 * Mathf.Deg2Rad;
                Abs(talkBtn, null, null, cr - rl * Mathf.Cos(at) - us / 2, cb + rl * Mathf.Sin(at) - us / 2); Size(talkBtn, us, us); Round(talkBtn, us / 2);
            }
            // Hàng nút đổi bộ ở đáy, dưới cụm chiêu: dải nền tối và các nút tròn 1 tới BAR_SETS
            if (pillBar != null)
            {
                float pld = 0.5f * u, step = 0.82f * u, x0 = 0.55f * u, pb = Mathf.Max(3, M * 0.4f);
                Abs(pillBar, null, null, x0 - pld * 0.3f, pb + pld * 0.25f); Size(pillBar, step * (setPills.Count - 1) + pld * 0.6f, pld * 0.5f); Round(pillBar, pld * 0.25f);
                for (int i = 0; i < setPills.Count; i++)
                {
                    var p = setPills[i];
                    Abs(p, null, null, x0 + (setPills.Count - 1 - i) * step - pld / 2, pb); Size(p, pld, pld); Round(p, pld / 2);
                }
            }
            foreach (var c in touchChips) c.style.display = t ? DisplayStyle.Flex : DisplayStyle.None;

            // Hàng ô nhanh bên trái cụm chiêu, sát đáy; màn dọc thì nằm ngay trên joystick
            float q = t ? u : 56, qRight = span + 0.15f * u, qW = 3 * (q + 8);
            float stickD = 2.2f * touchSize, qBot = tall ? 24 + stickD + 14 : M, logBot = M;
            foreach (var c in quick.Children()) Size(c, q, q);
            quick.style.bottom = qBot; botTxt.style.bottom = qBot + q + 6;
            if (tall)
            {
                // Ô đầu có lề trái 8 nên lùi hàng 8 cho thẳng mép với joystick
                quick.style.right = StyleKeyword.Auto; quick.style.left = M - 8;
                botTxt.style.right = StyleKeyword.Auto; botTxt.style.left = M; botTxt.style.unityTextAlign = TextAnchor.LowerLeft;
                botTxt.style.maxWidth = Mathf.Max(200, W - span - 2 * M);
                // Nhật ký: trên dòng trạng thái auto, rộng tới sát cụm chiêu
                logBot = qBot + q + 6 + 24;
                logWrap.style.left = M; logWrap.style.width = Mathf.Clamp(W - span - M - 8, 220, 480);
            }
            else
            {
                quick.style.left = StyleKeyword.Auto; quick.style.right = qRight;
                botTxt.style.left = StyleKeyword.Auto; botTxt.style.right = qRight; botTxt.style.unityTextAlign = TextAnchor.LowerRight;
                botTxt.style.maxWidth = Mathf.Max(qW, 260);
                // Nhật ký: giữa đáy, chừa joystick bên trái và hàng ô nhanh bên phải
                float lo = t ? 24 + stickD + 16 : M, hi = W - qRight - qW - 16;
                float lw = Mathf.Clamp(hi - lo, 240, 480);
                float lx = Mathf.Clamp((W - lw) / 2, lo, Mathf.Max(lo, hi - lw));
                logWrap.style.left = lx; logWrap.style.width = lw;
            }
            logWrap.style.bottom = logBot;
            float tabH = t ? Mathf.Max(30, 0.42f * u) : 26;
            foreach (var b in logTabs) b.style.height = tabH;
            Size(logFold, tabH * 1.3f, tabH);

            // Trên trái: chân dung
            float pd = t ? Mathf.Max(84, 0.8f * u) : 84, bd = Mathf.Round(pd * 0.36f);
            Size(portraitRing, pd, pd); Round(portraitRing, pd / 2);
            Size(lvlBadge, bd, bd); Round(lvlBadge, bd / 2); lvlTxt.style.fontSize = Mathf.Round(bd * 0.46f);

            // Trên phải: icon tính năng (một hàng khi dùng chuột, hai hàng bốn và ba icon khi cảm ứng, một cột dưới minimap khi màn
            // dọc), minimap vuông. Dùng chuột thì bảy icon nằm một hàng, nên ô hẹp lại (58) và tên hạ cỡ chữ, để hàng icon không lấn
            // sang khung mục tiêu ở giữa.
            float ib = tall ? 0.95f * u : t ? 1.1f * u : 58, ic = tall ? 0.68f * u : t ? 0.78f * u : 46; int cols = tall ? 1 : t ? (MENU.Length + 1) / 2 : MENU.Length;
            iconGrid.style.width = cols * (ib + 4);
            trBox.style.flexDirection = tall ? FlexDirection.ColumnReverse : FlexDirection.Row;
            trBox.style.alignItems = tall ? Align.FlexEnd : Align.FlexStart;
            // Màn dọc: tên icon rộng hơn icon nên tràn hai bên, lùi cột vào 12 để chữ không bị cắt ở mép phải
            iconGrid.style.marginRight = tall ? 12 : 8; iconGrid.style.marginTop = tall ? 6 : 0;
            foreach (var it in menuItems)
            {
                Size(it.Btn, ib, t ? ib : ib + 4); it.Btn.style.marginLeft = 4; it.Btn.style.marginBottom = t ? 2 : 0;
                Size(it.Ring, ic, ic); Round(it.Ring, ic / 2);
                it.Name.style.fontSize = Mathf.Round((t ? 13 : 11) * FONT_K);
            }
            float s = tall ? Mathf.Max(140, 1.5f * u) : t ? Mathf.Max(175, 1.9f * u) : 170;
            if (Mathf.Abs(s - mmS) > 0.5f) { mmS = s; mmMap = null; }
            Size(mmBox, mmS, mmS);
            // Hàng thanh máu, nội lực, kinh nghiệm và icon trạng thái: co theo khoảng trống cạnh chân dung (HudTop.cs)
            float under = TopLayout(W, t, tall, pd, s);

            // Khung mục tiêu: giữa trên; màn dọc thì xuống dưới khung người chơi để không đè lên nó
            tgtBox.style.top = tall ? under : M;

            // Bên trái: bảng nhiệm vụ dưới khung người chơi (màn dọc: dưới khung mục tiêu), không đè joystick, nhật ký
            float tb = t ? Mathf.Max(44, 0.5f * u) : 40;
            float qTop = under + (tall ? 58 : 0);
            questBox.style.top = qTop;
            questBody.style.width = tall ? Mathf.Clamp(W - 2 * M - tb - 4 - (ib + 12), 220, 380) : 380;
            float qBottom = tall ? H - logBot - 170 : t ? H - 24 - stickD - 12 : H - M - 20;
            questBox.style.maxHeight = Mathf.Max(120, qBottom - qTop); questBody.style.maxHeight = Mathf.Max(120, qBottom - qTop);
            Size(questFold, tb, tb); foreach (var b in questTabs) Size(b, tb, tb);

            foreach (var k in keyLabels) if (k != null) k.style.display = t ? DisplayStyle.None : DisplayStyle.Flex;
            foreach (var b in sk) if (b.Slot == null) { b.LastKey = null; b.Key.style.display = DisplayStyle.None; }
        }

        /* ---------- Màu theo phái ---------- */
        void ApplyTone(string sectId)
        {
            if (toneSect == sectId) return; toneSect = sectId;
            var t = Theme.Of(sectId);
            Color ac = T(t.Ac), ac2 = T(t.Ac2), tx = T(Theme.TX1);
            Ring(portraitRing, T(t.Ac, 0.9f), 2); portraitArt.Paint(T(t.Ac2, 0.85f), ac);
            Ring(lvlBadge, ac, 1.5f);
            Ring(mmBox, T(t.Ac, 0.55f), 1.5f);
            foreach (var it in menuItems) { it.On = !it.On; MenuMark(it, !it.On, t); it.Art.Paint(tx, ac); }
            Ring(lockBtn, T(t.Ac, 0.7f), 1.5f); lockBtn.Q<HudIcon>()?.Paint(tx, ac2);
            Ring(talkBtn, T("#86ff5c", 0.8f), 1.5f); talkBtn.Q<HudIcon>()?.Paint(T("#d8ffd0"), T(Theme.BG0));
            foreach (var c in quick.Children()) Ring(c, T(t.Ac, 0.45f), 1.5f);
            foreach (var b in sk) PaintSkill(b, t);
            foreach (var b in questTabs) b.Q<HudIcon>()?.Paint(tx, ac);
            questFoldArt.Paint(ac, ac); logFoldArt.Paint(ac, ac);
            qHp.Q<HudIcon>().Paint(T("#d8443a"), T(Theme.LORE)); qMp.Q<HudIcon>().Paint(T("#3a7ad8"), T(Theme.LORE));
            lastBotSet = false;
            QuestShow(); LogShow();
        }

        void MenuMark(MenuItem it, bool on, Theme.Tone t)
        {
            if (it.On == on) return; it.On = on;
            Ring(it.Ring, on ? T(t.Ac) : T(t.Ac, 0.55f), on ? 2.5f : 1.5f);
            it.Ring.style.backgroundColor = on ? Theme.Mix(Theme.BG1, t.Acd, 0.8f) : T(Theme.BG1, 0.85f);
            it.Name.style.color = on ? T(t.Ac) : T(Theme.TX1);
        }

        void QuestShow()
        {
            if (questBody == null) return;
            var t = Theme.Of(toneSect);
            questBody.style.display = questOpen ? DisplayStyle.Flex : DisplayStyle.None;
            questFoldArt.Kind = questOpen ? "left" : "right";
            track.style.display = questTab == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            bountyTxt.style.display = questTab == 1 ? DisplayStyle.Flex : DisplayStyle.None;
            SetText(questTitle, questTab == 0 ? "Nhiệm vụ" : "Truy nã");
            for (int i = 0; i < questTabs.Count; i++)
            {
                bool on = questOpen && i == questTab;
                questTabs[i].style.backgroundColor = on ? Theme.Mix(Theme.BG1, t.Acd, 0.85f) : T(Theme.BG1, 0.82f);
                Ring(questTabs[i], on ? T(t.Ac, 0.9f) : T(t.Ac, 0.3f), 1);
            }
            Ring(questFold, T(t.Ac, 0.3f), 1);
        }

        /* ---------- Cập nhật (10 lần mỗi giây; chữ chỉ gán khi đổi) ---------- */
        void UpdateCorners(Game g)
        {
            var c = g.C; var p = g.Player; var bot = app.B;
            ApplyTone(c.Sect);
            var tone = Theme.Of(c.Sect);

            // Người chơi
            if (meKey != c.Name || meSectK != c.Sect || meBranchK != c.Branch)
            {
                meKey = c.Name; meSectK = c.Sect; meBranchK = c.Branch; SetText(meName, c.Name ?? "");
                var bn = Skills.Branch(c.Sect, c.Branch)?.Name;
                SetText(meSect, bn != null ? $"{Skills.SECTS[c.Sect]?.Name}, nhánh {bn}" : Skills.SECTS[c.Sect]?.Name ?? "");
            }
            if (c.Lvl != lastLvl) { lastLvl = c.Lvl; lvlTxt.text = Fmt.Num(c.Lvl); }
            UpdateTop(g);
            if (c.Money != lastMoney) { lastMoney = c.Money; coin.text = Fmt.Money(c.Money); }

            // Hàng icon: sáng icon của bảng đang mở
            if (Panels != null) foreach (var it in menuItems) MenuMark(it, Panels.Shown(it.Id), tone);

            // Cụm chiêu: bộ chiêu trên cung (đổi khi học chiêu), chiêu trong hai ô chuột, trạng thái học, nội lực, tầng chiêu, phím
            int set = g.BarSet;
            if (set != lastSet)
            {
                lastSet = set;
                for (int i = 0; i < setPills.Count; i++)
                {
                    bool on = i == set;
                    setPills[i].style.backgroundColor = on ? Theme.Mix(Theme.BG1, tone.Ac, 0.55f) : T(Theme.BG1, 0.92f);
                    Ring(setPills[i], on ? T(tone.Ac) : T(tone.Ac, 0.4f), on ? 2.5f : 1.5f);
                }
            }
            foreach (var s in sk)
            {
                if (s.Slot != null || s.Bar >= 0)
                {
                    var id = s.Slot != null ? g.SlotSkill(s.Slot) : g.BarSkill(s.Bar);
                    if (id != s.Id || s.LastState == null && id == null)
                    {
                        var d = id == null ? null : Skills.SKILL[id];
                        s.Id = id; s.Elem = d?.Elem; s.Max = 0; s.LastState = null; s.LastTier = -1; s.LastLeft = -1; s.LastSec = -1;
                        s.Glyph.text = d != null ? Initials(d.Name) : s.Bar >= 0 ? (s.Bar + 1).ToString() : "+"; PaintSkill(s, tone);
                    }
                    float fl = s.Slot != null && flashT.TryGetValue(s.Slot, out var f0) ? f0 : 0;
                    if (fl > 0) { flashT[s.Slot] = fl - 0.1f; Ring(s.El, T("#ffffff", 0.95f), 3); if (fl - 0.1f <= 0) PaintSkill(s, tone); }
                }
                if (s.Slot == null && !Quality.Touch && s.Id != null)
                {
                    var k = g.KeyFor(s.Id);
                    if (k != s.LastKey) { s.LastKey = k; s.Key.text = k ?? ""; s.Key.style.display = k != null ? DisplayStyle.Flex : DisplayStyle.None; }
                }
                if (s.Id == null) { if (s.LastState != "none") { s.LastState = "none"; s.El.style.opacity = s.Bar >= 0 ? 0.6f : 0.75f; s.Tier.style.display = DisplayStyle.None; s.Secs.text = ""; s.Cd.Frac = 0; if (s.Key != null) s.Key.style.display = DisplayStyle.None; } continue; }
                string st = g.CanCast(s.Id); double lv = g.SkillLv(s.Id);
                if (st != s.LastState) { s.LastState = st; s.El.style.opacity = st == "lock" ? 0.38f : st == "mp" ? 0.62f : 1; }
                if (lv != s.LastTier) { s.LastTier = lv; s.Tier.text = lv > 0 ? Fmt.Num(lv) : ""; s.Tier.style.display = lv > 0 ? DisplayStyle.Flex : DisplayStyle.None; }
            }

            // Nút nói chuyện nhanh: NPC gần nhất của map đang đứng trong tầm TALK_R (bảng NPC đang mở thì ẩn)
            NpcDef near = null;
            if (g.Town && !g.Dead && !NpcOpen)
            {
                double best = TALK_R * TALK_R; var ns = World.NpcsOf(g.Map.Def.Id);
                for (int i = 0; i < ns.Count; i++) { var q = ns[i]; double dx = q.X - p.X, dy = q.Y - p.Y, d2 = dx * dx + dy * dy; if (d2 < best) { best = d2; near = q; } }
            }
            string nid = near?.Id;
            if (nid != talkId) { talkId = nid; talkBtn.style.display = near != null ? DisplayStyle.Flex : DisplayStyle.None; if (near != null) SetText(talkName, near.Name); }

            // Ô nhanh
            double nh = Chars.PotTotal(c, "hp"), nm = Chars.PotTotal(c, "mp");
            if (nh != lastHpN) { lastHpN = nh; qHpN.text = Fmt.Num(nh); qHp.style.opacity = nh > 0 ? 1 : 0.5f; }
            if (nm != lastMpN) { lastMpN = nm; qMpN.text = Fmt.Num(nm); qMp.style.opacity = nm > 0 ? 1 : 0.5f; }
            if (!lastBotSet || bot.On != lastBot)
            {
                lastBotSet = true; lastBot = bot.On;
                qAuto.style.backgroundColor = bot.On ? Theme.Mix(Theme.BG1, "#3d7a3a", 0.75f) : T(Theme.BG1, 0.88f);
                autoArt.Paint(bot.On ? T("#9ff0a8") : T(Theme.TX2), bot.On ? T("#d8ffd0") : T(tone.Ac));
                qAutoN.text = bot.On ? "Auto bật" : "Auto";
                botTxt.style.display = bot.On ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (bot.On && !ReferenceEquals(botStatus, bot.Status)) { botStatus = bot.Status; botTxt.text = bot.Status; }

            // Mục tiêu
            Actor tg = null;
            if (g.Order != null) foreach (var m in g.Mobs) if (m.Id == g.Order.Target) { tg = m; break; }
            tgtBox.style.display = tg != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (tg != null)
            {
                if (tg.Id != lastTgt || tgtKey != tg.Name)
                {
                    lastTgt = tg.Id; tgtKey = tg.Name;
                    bool boss = tg.Def?.Boss == true, elite = tg.Elite == true;
                    string col = boss ? "#ffcf3d" : elite ? "#ffb070" : "#ffcfb8";
                    tgtName.text = $"{tg.Name}, cấp {Fmt.Num(tg.Lvl)}"; tgtName.style.color = T(col);
                    tgtArt.Paint(T(col, 0.9f), T(Theme.BG0));
                }
                tgtBar.Set(tg.Hp, tg.St.HpMax);
            }
            else lastTgt = -1;

            // Truy nã (tab thứ hai của bảng nhiệm vụ)
            if (questTab == 1)
            {
                var bo = c.Bounty;
                SetText(bountyTxt, !bo.On ? "Chưa nhận truy nã."
                    : bo.N >= bo.Need ? $"Đủ số truy nã {World.MOBS[bo.Mob]?.Name}, về trấn trả." : $"{World.MOBS[bo.Mob]?.Name}: {Fmt.Num(bo.N)}/{Fmt.Num(bo.Need)}");
            }
        }

        /// <summary>Mỗi khung: vòng quét hồi chiêu, minimap theo người chơi (rẻ: vài số, translate không dựng lại bố cục)</summary>
        void FrameFast(Game g, float dt)
        {
            foreach (var s in sk)
            {
                if (s.Id == null) continue;
                double left = g.Cds[s.Id];
                if (left <= 0) s.Max = 0; else if (left > s.Max || s.LastLeft <= 0) s.Max = left;
                s.LastLeft = left;
                s.Cd.Frac = s.Max > 0 ? (float)(left / s.Max) : 0;
                int sec = left > 0 ? (int)Math.Ceiling(left) : 0;
                if (sec != s.LastSec) { s.LastSec = sec; s.Secs.text = sec > 0 ? sec.ToString() : ""; }
            }
            Minimap(g);
            Info(dt);
        }

        /* ---------- Minimap ---------- */
        void Minimap(Game g)
        {
            var m = g.Map; int n = m.N; if (n <= 0) return;
            if (mmMap != m.Def.Id)
            {
                mmMap = m.Def.Id; mmObjs = -1;
                mmW = Mathf.Max(mmS, n * mmS / 18f); mmH = mmW / 2;
                Size(mmInner, mmW, mmH);
                // Tranh toàn map chụp từ cảnh thật; chưa chụp được thì dùng ảnh tô màu theo ô
                var ov = app?.View?.Overview() as RenderTexture;
                mmInner.style.backgroundImage = ov != null ? new StyleBackground(Background.FromRenderTexture(ov)) : new StyleBackground(MapPanel.Tex(m));
                mmName.text = m.Def.Name;
                mmLast = new Vector2(-1e6f, 0);
            }
            if (g.Qobjs.Count != mmObjs)
            {
                mmObjs = g.Qobjs.Count; mmMarks.Clear();
                foreach (var q in World.NpcsOf(m.Def.Id)) MmDot(q.X, q.Y, n, "#ffe3a1", 6);
                if (m.Boss != null) MmDot(m.Boss.X, m.Boss.Y, n, "#ff5a5a", 8);
                foreach (var o in g.Qobjs) MmDot(o.X, o.Y, n, "#ffcf3d", 7);
            }
            var pp = MmP(g.Player.X, g.Player.Y, n);
            if ((pp - mmLast).sqrMagnitude > 0.09f)
            {
                mmLast = pp;
                mmInner.style.translate = new Translate(mmS / 2 - pp.x, mmS / 2 - pp.y);
            }
            int x = (int)Math.Floor(g.Player.X), y = (int)Math.Floor(g.Player.Y);
            if (x != mmX || y != mmY) { mmX = x; mmY = y; mmXY.text = $"{x}, {y}"; }
        }

        /// <summary>Ô sim ra điểm trên ảnh minimap (hình thoi 2:1, như MapPanel)</summary>
        Vector2 MmP(double x, double y, int n) => new Vector2((float)(((x - y) / n + 1) * mmW / 2), (float)((x + y) / n * mmH / 2));

        void MmDot(double x, double y, int n, string col, float r)
        {
            var e = El(); var p = MmP(x, y, n);
            e.style.position = Position.Absolute; e.style.left = p.x - r / 2; e.style.top = p.y - r / 2; Size(e, r, r); Round(e, r / 2);
            e.style.backgroundColor = T(col); mmMarks.Add(e);
        }

        /* ---------- Dòng khung/giây, giờ ---------- */
        float infoT; int infoFrames, infoFps = -1, infoMin = -1;
        void Info(float dt)
        {
            infoT += dt; infoFrames++;
            if (infoT < 0.5f) return;
            int fps = Mathf.RoundToInt(infoFrames / infoT); infoT = 0; infoFrames = 0;
            var now = DateTime.Now; int min = now.Hour * 60 + now.Minute;
            if (fps == infoFps && min == infoMin) return;
            infoFps = fps; infoMin = min;
            infoTxt.text = $"{fps} khung/giây  ·  {now:HH:mm}";
        }

        /* ---------- Nhật ký có tab ---------- */
        struct LogE { public string T, Tone; public Color Col; }
        readonly LogE[] logs = new LogE[64];
        readonly Label[] logLbl = new Label[6];
        int logN, logAt;

        /// <summary>Tab Chiến đấu: thua trận, boss, đồ hỏng, nhặt đồ; Hệ thống: phần còn lại</summary>
        static bool Combat(string tone) => tone == "bad" || tone == "loot";
        bool LogPass(string tone) => logTab == 0 || (logTab == 1) == Combat(tone);

        public void Line(string t, string tone, Color? col = null)
        {
            var e = new LogE { T = t, Tone = tone, Col = col ?? C(TONE.TryGetValue(tone ?? "", out var h) ? h : "#e8dcc8") };
            logs[logAt] = e; logAt = (logAt + 1) % logs.Length; if (logN < logs.Length) logN++;
            if (logOpen && LogPass(tone)) LogRender();
        }

        void LogReset() { logN = 0; logAt = 0; LogRender(); }

        void LogShow()
        {
            if (logBox == null) return;
            var t = Theme.Of(toneSect);
            logBox.style.display = logOpen ? DisplayStyle.Flex : DisplayStyle.None;
            logFoldArt.Kind = logOpen ? "down" : "up";
            for (int i = 0; i < logTabs.Count; i++)
            {
                bool on = i == logTab;
                logTabs[i].style.backgroundColor = on ? Theme.Mix(Theme.BG1, t.Acd, 0.85f) : T(Theme.BG0, 0.6f);
                Ring(logTabs[i], on ? T(t.Ac, 0.8f) : T(t.Ac, 0.2f), 1);
                var l = logTabs[i].Q<Label>(); if (l != null) l.style.color = on ? T(t.Ac) : T(Theme.TX3);
            }
            LogRender();
        }

        /// <summary>Sáu dòng mới nhất qua bộ lọc tab, dòng mới ở dưới; nhãn dùng lại, không tạo mới</summary>
        void LogRender()
        {
            if (logBox == null) return;
            int shown = 0, k = logLbl.Length - 1;
            for (int i = 0; i < logN && k >= 0; i++)
            {
                var e = logs[(logAt - 1 - i + logs.Length * 2) % logs.Length];
                if (!LogPass(e.Tone)) continue;
                var l = logLbl[k--]; SetText(l, e.T); l.style.color = e.Col; l.style.display = DisplayStyle.Flex; shown++;
            }
            for (; k >= 0; k--) logLbl[k].style.display = DisplayStyle.None;
        }
    }
}
