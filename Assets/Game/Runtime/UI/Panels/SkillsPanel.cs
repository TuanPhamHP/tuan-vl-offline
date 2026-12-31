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
    /// <summary>
    /// Võ công: lưới hình chiêu của phái (hoặc của nhánh đang theo) và khung chi tiết chiêu đang chọn; học và lên cấp (p_skills của bản web).
    /// Bộ chiêu cũ lên tầng bằng điểm võ công; nhánh kiểu mới lên cấp chiêu bằng kinh nghiệm và tiền, chiêu chủ động có nút Dùng để thử.
    /// </summary>
    public sealed partial class SkillsPanel : GamePanel
    {
        public override string Id => "skills";
        public override string Title => "Võ công";
        public override Key? Hotkey => Key.K;
        public override float Width => 900;
        // Tự dựng lại khi điểm, cấp hoặc tầng chiêu đổi (xem Frame), không theo mọi lần g.Rev đổi để không mất chỗ cuộn
        public override bool RenderOnRev => false;

        ScrollView scroll; double rev = -1, sig = -1;

        static readonly Dictionary<string, string> PASSIVE = new Dictionary<string, string>
        {
            ["atkP"] = "công lực", ["hpP"] = "sinh lực", ["defP"] = "phòng thủ", ["crit"] = "chí mạng", ["critD"] = "sát thương chí mạng",
            ["haste"] = "tốc đánh (đòn thường)", ["burst"] = "tốc xuất chiêu", ["leech"] = "hút máu", ["mpRegen"] = "hồi nội lực", ["hpRegenP"] = "hồi máu mỗi giây", ["dotP"] = "sát thương độc",
            ["mpP"] = "nội lực tối đa", ["accP"] = "chính xác", ["dodgeP"] = "né tránh", ["speed"] = "tốc chạy",
            ["dmg"] = "lực đánh", ["pdef"] = "ngoại phòng", ["mdef"] = "nội phòng", ["accR"] = "chính xác",
            ["ccStun"] = "kháng choáng", ["ccRoot"] = "kháng định thân", ["ccKnock"] = "kháng đánh lui", ["ccSlow"] = "giảm ảnh hưởng làm chậm",
            ["parmor"] = "hộ giáp ngoại công", ["marmor"] = "hộ giáp nội công",
        };
        /// <summary>Dòng tâm pháp tính bằng điểm (JX2 ghi số điểm), không phải phần trăm</summary>
        static readonly HashSet<string> PASSIVE_PTS = new HashSet<string> { "dmg", "pdef", "mdef", "accR", "parmor", "marmor" };

        public override void OnOpen(Game g) { scroll = null; rev = g.Rev; sig = Nm ? SigNm(g) : Sig(g); }

        static double Sig(Game g)
        {
            var c = g.C; double s = c.SkillPts * 7919 + c.Lvl * 131 + c.Sect.GetHashCode() % 1000 + (c.Branch ?? "").GetHashCode() % 997;
            foreach (var sd in g.MySkills) s += c.Skills[sd.Id] * (sd.Unlock + 3) + (Skills.IsNew(sd) && g.CanLearn(sd.Id) ? sd.Unlock * 0.37 : 0);
            return s;
        }

        public override void Frame(Game g)
        {
            if (tab == 1) { BookFrame(g); if (g.Rev == rev) return; rev = g.Rev; Host.Refresh(); return; }
            if (Nm) { if (g.Rev == rev) return; rev = g.Rev; double sn = SigNm(g); if (sn != sig) { sig = sn; Host.Refresh(); } return; }
            if (g.Rev == rev) return; rev = g.Rev;
            double s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        /// <summary>Tab đang mở: 0 Võ công, 1 Mật tịch (Mật Tịch JX2 là tab của bảng Kỹ năng như JX2), 2 Võ công của Nga Mi buff (SkillsPanel.NgaMi.cs)</summary>
        static int tab;
        /// <summary>Công cụ chụp (DevShot "mattich") mở sẵn tab Mật tịch</summary>
        public static int DevTab { set => tab = value; }
        static readonly string[] TABS = { "Võ công", "Mật tịch", "Võ công (Nga Mi buff)" };

        /// <summary>Chiêu đang xem chi tiết (giữ qua các lần dựng lại)</summary>
        static string sel;
        /// <summary>Chọn sẵn một chiêu để bảng mở ra là thấy chi tiết chiêu đó (công cụ chụp -lk-skill)</summary>
        public static void Focus(string id) => sel = id;
        /// <summary>Cỡ ô chiêu và khe giữa hai ô: trong tờ (điện thoại) ô nhỏ lại để cả bốn hàng chiêu nằm gọn trong một màn</summary>
        float CELL => Sheet ? (Tall ? 60 : 50) : 78;
        float GAP => Sheet ? 6 : 8;

        static readonly Dictionary<string, string> KIND = new Dictionary<string, string>
        {
            ["strike"] = "Cận chiến", ["bolt"] = "Kiếm khí bay", ["blast"] = "Đánh vào vùng chọn", ["nova"] = "Đánh quanh thân", ["buff"] = "Tăng sức",
            ["heal"] = "Hồi phục", ["summon"] = "Triệu hồi", ["dash"] = "Thân pháp", ["passive"] = "Tâm pháp",
        };
        static readonly Dictionary<string, string> ELEM = new Dictionary<string, string>
        { ["kim"] = "hệ Kim", ["moc"] = "hệ Mộc", ["thuy"] = "hệ Thủy", ["hoa"] = "hệ Hỏa", ["tho"] = "hệ Thổ", ["vo"] = "hệ Vô" };

        /// <summary>
        /// Bố cục như bảng võ công của game kiếm hiệp trên điện thoại (chủ dự án gửi video 18/12/2026): bên trái lưới ô hình chiêu theo
        /// thứ tự cấp mở, số cấp chiêu ở góc ô, chiêu chưa học thì mờ; chạm một ô thì bên phải hiện chi tiết: tên, loại, "Luyện đến",
        /// lời tả, số liệu cấp hiện tại và cấp kế tiếp, nút học, lên cấp, dùng thử, đặt vào ô chuột.
        /// </summary>
        public override void Render(Game g)
        {
            var keep = scroll?.scrollOffset ?? Vector2.zero;
            // Tab hiện được: Võ công luôn có, Mật tịch khi đã nạp bảng sách JX2, Võ công (Nga Mi buff) khi đã bái sư (Game.NmShown)
            var ids = new List<int> { 0 }; if (Jx2Books.Loaded) ids.Add(1); if (g.NmShown) ids.Add(2);
            if (!ids.Contains(tab)) tab = 0;
            if (ids.Count > 1) Body.Add(UiB.Tabs(ids.ConvertAll(i => TABS[i]).ToArray(), ids.IndexOf(tab), i => { int t = ids[i]; if (tab != t) { tab = t; scroll = null; sel = null; Host.Refresh(); } }));
            if (tab == 1) { RenderBook(g, keep); return; }
            List<SkillDef> all;
            if (Nm) { if ((all = NmHead(g)) == null) { scroll = null; return; } }
            else
            {
                var c = g.C;
                var head = Row(true); head.style.justifyContent = Justify.SpaceBetween; head.style.marginBottom = 6;
                var br = Skills.Branch(c.Sect, c.Branch);
                head.Add(Lbl(Skills.SECTS[c.Sect].Name + (br != null ? $", {br.Name}" : ""), 16, "#e8c46a", true));
                if (br == null) head.Add(Lbl($"{Fmt.Num(c.SkillPts)} điểm võ công", 16, c.SkillPts > 0 ? UiB.Good : "#f6ead0", true));
                else head.Add(Lbl($"Kinh nghiệm đang tích {Fmt.Num(c.Xp)}, tiền {Fmt.Money(c.Money)}", 14, "#f6ead0"));
                Body.Add(head);
                // Bộ chiêu sư phụ dạy, rồi chiêu mật tịch đang có theo số thành của cuốn đang mang, kể cả chiêu chung route 0 của cuốn phổ thông.
                // Tâm pháp của cuốn có chiêu chủ động không thành ô riêng: gộp vào thẻ chiêu chủ động ở khối "Hiệu quả vĩnh viễn" như client JX2
                all = g.MySkills; var bks = g.BookSkills; bool bact = bks.Exists(x => x.Kind != "passive");
                foreach (var bs in bks) if (!(bact && bs.Kind == "passive")) all.Add(bs);
                // Kỹ năng huyệt cuối mạch Kinh mạch đã thông (Data/KinhMach.SKILL_DEFS)
                all.AddRange(g.KmSkills);
                if (Skills.NeedBranch(c.Sect, c.Branch) || all.Count == 0) { Body.Add(UiB.Note("Chưa chọn nhánh. Chọn nhánh ở bảng giữa màn hình để học võ công.")); scroll = null; return; }
            }
            if (sel == null || !all.Exists(x => x.Id == sel)) sel = all[0].Id;

            // Màn dọc: lưới chiêu ở trên, chi tiết chiêu đang chọn ở dưới
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; wrap.style.flexShrink = 1; wrap.style.minHeight = 0; Body.Add(wrap);
            if (Tall) { wrap.style.flexDirection = FlexDirection.Column; wrap.style.alignItems = Align.Stretch; }
            // Lưới ô chiêu
            var grid = new VisualElement { pickingMode = PickingMode.Ignore };
            grid.style.flexDirection = FlexDirection.Row; grid.style.flexWrap = Wrap.Wrap; grid.style.width = 5 * (CELL + GAP) + 18 + GAP; grid.style.flexShrink = 0;
            grid.style.backgroundColor = C("#0e0a08", 0.75f); Radius(grid, 6); Border(grid, "#c9a24a", 0.45f);
            grid.style.paddingLeft = grid.style.paddingTop = 8; grid.style.paddingRight = grid.style.paddingBottom = 8; grid.style.marginRight = 12;
            if (Who(g).Sect == "vodang") ElemGrid(g, grid, all); else foreach (var s in all) grid.Add(Cell(g, s));
            wrap.Add(grid);
            // Chi tiết chiêu đang chọn
            if (Tall) { grid.style.marginRight = 0; grid.style.marginBottom = 8; grid.style.alignSelf = Align.Center; }
            scroll = Scroll(); scroll.style.flexGrow = 1; scroll.style.flexShrink = 1; scroll.style.maxHeight = Tall ? 330 : Sheet ? 420 : 470; wrap.Add(scroll);
            Detail(g, Skills.SKILL[sel]);
            UiB.Restore(scroll, keep);
        }

        /// <summary>Năm hành theo thứ tự cột của lưới chiêu Võ Đang: id hệ, tên, màu (cùng màu binh khí sáng lúc tụ chiêu)</summary>
        static readonly (string id, string name, string color)[] HANH =
        {
            ("kim", "Kim", "#f4f8ff"), ("moc", "Mộc", "#3fe06a"), ("thuy", "Thủy", "#2f9bff"), ("hoa", "Hỏa", "#ff3b1f"), ("tho", "Thổ", "#f0b232"),
        };

        /// <summary>
        /// Lưới chiêu Võ Đang xếp theo ngũ hành (chủ dự án chốt 19/12/2026): năm cột Kim, Mộc, Thủy, Hỏa, Thổ, mỗi cột là các chiêu
        /// của hành đó theo cấp mở. Chiêu hệ Vô nằm bên dưới: một hàng chiêu chủ động, một hàng tâm pháp.
        /// </summary>
        void ElemGrid(Game g, VisualElement grid, List<SkillDef> all)
        {
            VisualElement Line() { var r = Row(); r.style.width = Length.Percent(100); return r; }
            var cols = new List<SkillDef>[HANH.Length]; int rows = 0; var head = Line();
            for (int i = 0; i < HANH.Length; i++)
            {
                var (id, name, color) = HANH[i]; cols[i] = all.FindAll(s => s.Elem == id); rows = Math.Max(rows, cols[i].Count);
                var h = Lbl(name, 12, color, true); h.style.width = CELL; h.style.marginRight = GAP; h.style.marginBottom = 5; h.style.unityTextAlign = TextAnchor.MiddleCenter;
                h.style.backgroundColor = C(color, 0.16f); h.style.borderBottomWidth = 2; h.style.borderBottomColor = C(color, 0.9f); Radius(h, 4);
                head.Add(h);
            }
            grid.Add(head);
            for (int r = 0; r < rows; r++)
            {
                var row = Line();
                for (int i = 0; i < HANH.Length; i++)
                {
                    if (r < cols[i].Count) { row.Add(Cell(g, cols[i][r])); continue; }
                    var gap = new VisualElement { pickingMode = PickingMode.Ignore }; gap.style.width = CELL; gap.style.height = CELL; gap.style.marginRight = GAP; gap.style.marginBottom = GAP; row.Add(gap);
                }
                grid.Add(row);
            }
            var rest = all.FindAll(s => Array.FindIndex(HANH, x => x.id == s.Elem) < 0); if (rest.Count == 0) return;
            var lb = Lbl("Vô hệ và tâm pháp", 12, "#8fe8ff", true); lb.style.width = Length.Percent(100); lb.style.marginBottom = 5;
            lb.style.borderBottomWidth = 1; lb.style.borderBottomColor = C("#8fe8ff", 0.5f); grid.Add(lb);
            foreach (var part in new[] { rest.FindAll(s => s.Kind != "passive"), rest.FindAll(s => s.Kind == "passive") })
            {
                if (part.Count == 0) continue;
                var row = Row(true); row.style.width = Length.Percent(100); foreach (var s in part) row.Add(Cell(g, s)); grid.Add(row);
            }
        }

        /// <summary>Một ô trong lưới: hình chiêu (thiếu tranh thì ô màu có hai chữ đầu), số cấp vàng ở góc, viền vàng khi đang chọn</summary>
        VisualElement Cell(Game g, SkillDef s)
        {
            double lv = Who(g).Skills[s.Id]; bool on = s.Id == sel, can = Skills.IsNew(s) ? WhyOf(g, s.Id) == null : g.CanLearn(s.Id);
            var e = new VisualElement { pickingMode = PickingMode.Position };
            e.style.width = CELL; e.style.height = CELL; e.style.marginRight = GAP; e.style.marginBottom = GAP; Radius(e, Sheet ? 6 : 8);
            var tex = IconArt.Skill(s.Id);
            if (tex != null) { e.style.backgroundImage = new StyleBackground(tex); e.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop; }
            else
            {
                e.style.backgroundColor = C(s.Color ?? "#3a2a1a", 0.45f); e.style.alignItems = Align.Center; e.style.justifyContent = Justify.Center;
                var w = s.Name.Split(' '); e.Add(Lbl(w.Length > 1 ? $"{w[0][0]}{w[1][0]}" : s.Name.Substring(0, 1), 20, "#f6ead0", true));
            }
            Border(e, on ? "#ffe27a" : lv > 0 ? (s.Color ?? "#c9a24a") : "#6a5a48", on ? 1f : 0.8f, on ? 3 : 1.5f);
            if (lv <= 0) e.style.unityBackgroundImageTintColor = new Color(0.45f, 0.45f, 0.45f, 1);
            var n = Lbl(lv > 0 ? Fmt.Num(lv) : Fmt.Num(s.Unlock), lv > 0 ? (Sheet ? 14 : 18) : (Sheet ? 12 : 13), lv > 0 ? "#ffe15a" : can ? "#9fe89a" : "#bfb4a0", true);
            n.style.position = Position.Absolute; n.style.right = Sheet ? 3 : 4; n.style.bottom = Sheet ? 0 : 1;
            n.style.unityTextOutlineWidth = 0.3f; n.style.unityTextOutlineColor = Color.black;
            e.Add(n);
            if (lv <= 0)
            {
                var lk = Lbl(can ? (Sheet ? "Học" : "Học được") : (Sheet ? "Mở" : "Cấp mở"), 10, can ? "#9fe89a" : "#bfb4a0", true); lk.style.position = Position.Absolute; lk.style.left = 4; lk.style.top = 2;
                lk.style.unityTextOutlineWidth = 0.3f; lk.style.unityTextOutlineColor = Color.black; e.Add(lk);
            }
            var id = s.Id; e.RegisterCallback<PointerUpEvent>(ev => { if (sel != id) { sel = id; scroll = null; Host.Refresh(); } });
            // Máy tính: kéo chiêu chủ động đã học của chính nhân vật thả vào hàng ô phím tắt dưới khung chat (HudItemBar), bấm ô hay phím là ra chiêu
            if (!Quality.Touch && Who(g) == g.C && g.Slottable(id) && id != g.BasicId)
                e.RegisterCallback<PointerDownEvent>(ev => { if (ev.button == 0) App?.Hud?.ItemDragArm(OVatPham.SkillKey(id)); }, TrickleDown.TrickleDown);
            return e;
        }

        void Detail(Game g, SkillDef s)
        {
            var c = Who(g); double lv = c.Skills[s.Id], need = Skills.NeedLvl(s, lv + 1), max = Skills.MaxLv(s); bool nw = Skills.IsNew(s);
            var top = Row(); top.style.alignItems = Align.Center; top.style.marginBottom = 6;
            var icon = new VisualElement { pickingMode = PickingMode.Ignore }; icon.style.width = 72; icon.style.height = 72; icon.style.flexShrink = 0; icon.style.marginRight = 10; Radius(icon, 8);
            var tex = IconArt.Skill(s.Id);
            if (tex != null) { icon.style.backgroundImage = new StyleBackground(tex); icon.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop; } else icon.style.backgroundColor = C(s.Color ?? "#3a2a1a", 0.45f);
            Border(icon, s.Color ?? "#c9a24a", 0.9f, 2); top.Add(icon);
            // Bảng chi tiết chiêu theo bảng Võ công JX2 (chủ dự án 23/12/2026, mọi loại chiêu): tên chữ vàng, loại chiêu chữ xanh, mô tả và
            // hiệu quả chữ trắng với con số chữ xanh lam, "(Cao nhất)" chữ đỏ; tầng 1 là mọi dòng hiệu quả ở trên, tầng 2, tầng 3 là khối
            // "Chiêu 1: tên", "Chiêu 2: tên" chữ cam vàng ở dưới, mỗi khối kèm hiệu quả riêng và tỉ lệ xuất hiện
            var tcol = new VisualElement { pickingMode = PickingMode.Ignore }; tcol.style.flexShrink = 1;
            tcol.Add(Lbl(s.Name, 19, D_NAME, true));
            string kind = KIND.TryGetValue(s.Kind ?? "", out var kn) ? kn : s.Kind; string el = s.Elem != null && ELEM.TryGetValue(s.Elem, out var en) ? en : null;
            tcol.Add(Lbl(el != null ? $"{kind}, {el}" : kind, 13, D_KIND));
            tcol.Add(lv > 0 ? Lbl($"Luyện đến: {(nw ? "cấp" : "tầng")} {Num(Fmt.Num(lv))}{(lv >= max ? $" <color={D_MAX}>(Cao nhất)</color>" : $" / {Num(Fmt.Num(max))}")}", 14, D_TEXT, true)
                : Lbl($"Chưa học, mở ở cấp {Num(Fmt.Num(s.Unlock))}", 14, UiB.Dim, true));
            top.Add(tcol); scroll.Add(top);

            scroll.Add(Lbl(s.Desc, 14, D_TEXT));
            // Chỗ game đổi so với JX2 (SkillDef.Note, chủ dự án chốt)
            if (!string.IsNullOrEmpty(s.Note)) scroll.Add(Lbl("Khác JX2: " + s.Note, 13, UiB.Dim));
            var eff = new VisualElement { pickingMode = PickingMode.Ignore }; eff.style.marginTop = 6;
            // Phần theo tiềm năng trong mô tả JX2 tính bằng tiềm năng hiện có của nhân vật (cả phần cộng thêm từ đồ, như bảng Nhân vật)
            var pts = Nm ? g.NmStats()?.Pts : g.Player?.St?.Pts;
            Func<string, double> pf = k => { int i = Array.IndexOf(Attrs.ATTR_IDS, k); return pts != null && i >= 0 && i < pts.Length ? pts[i] : 0; };
            // Sát thương tính sẵn cạnh phần trăm lực đánh (chủ dự án 25/12/2026): lực đánh hiện có của nhân vật × phần trăm + phần cộng thẳng,
            // trước chí mạng, ngũ hành và phòng thủ của mục tiêu
            Func<double, double, string> df = null;
            if (g.Player?.St != null && !Nm)
            {
                var (alo, ahi) = g.AtkSpan(s);
                df = (x, z) => { double a = Math.Floor(alo * x + z), b = Math.Floor(ahi * x + z); return a == b ? Fmt.Num(a) : Fmt.Num(a) + "–" + Fmt.Num(b); };
            }
            foreach (var line in MetaParts(s, lv, pf, df)) eff.Add(Lbl(Num(Cap(line)), 13, D_TEXT));
            scroll.Add(eff);
            Forever(g, s, lv, pf);
            UpBlocks(g, s, Math.Max(1, lv));
            if (lv > 0 && lv < max)
            {
                var h = Lbl("Cấp kế tiếp", 14, D_UP, true); h.style.marginTop = 8; scroll.Add(h);
                foreach (var line in MetaParts(s, lv + 1, pf, df)) scroll.Add(Lbl(Num(Cap(line)), 13, D_TEXT));
            }
            var hk = lv > 0 && !Nm ? g.KeyFor(s.Id) : null; if (hk != null) scroll.Add(UiB.Note($"Phím tắt {hk}", 12, "#ffd75a"));
            if (Nm) NmNote(s);
            AssistNote(g, s, lv);
            // Chỉnh số liệu chiêu này (Game.JueNote): yếu quyết đang khảm ở cuốn đang mang (đợt MT2), dòng bộ châu, Chân Võ, dòng chỉnh chiêu của đồ
            var jn = lv > 0 && !Nm ? g.JueNote(s.Id) : null; if (jn != null) scroll.Add(UiB.Note("Chiêu đang được chỉnh bởi yếu quyết, đồ đang mặc, châu: " + jn + ".", 12, UiB.Good));

            // Dòng "Yêu cầu" (docs/thiet-ke/giao-dien/diem-va-tui.md mục 7.2): hai ô ghép Cấp | D.Vọng, vế đạt màu xanh, chưa đạt màu đỏ,
            // không ghi số còn thiếu; chiêu không đòi danh vọng chỉ hiện vế Cấp
            if (lv < max)
            {
                double fame = Points.FameNeed(s);
                var rq = Row(); rq.style.marginTop = 8; rq.style.alignItems = Align.Center;
                var rl = Lbl("Yêu cầu", 12, UiB.Dim); rl.style.marginRight = 8; rq.Add(rl);
                VisualElement Cell(string t, bool ok, bool first)
                {
                    var l = Lbl(t, 13, ok ? Theme.OK : Theme.NG, true); l.style.paddingLeft = l.style.paddingRight = 8; l.style.paddingTop = l.style.paddingBottom = 2;
                    l.style.backgroundColor = C("#0b1519", 0.9f); Border(l, "#3a4a52", 0.9f, 1); if (!first) l.style.borderLeftWidth = 0;
                    return l;
                }
                rq.Add(Cell($"Cấp {Fmt.Num(need)}", c.Lvl >= need, true));
                if (fame > 0) rq.Add(Cell($"D.Vọng {Fmt.Num(fame)}", g.FameOk(s), false));
                scroll.Add(rq);
            }

            var acts = Row(true); acts.style.marginTop = 10; acts.style.alignItems = Align.Center;
            // Chiêu mật tịch (đợt MT3): không học ở đây, cấp chiêu theo số thành của cuốn đang mang
            if (s.Km)
            {
                int kmNode = KinhMach.SkillNodeOf(s.Id);
                acts.Add(UiB.Note(KinhMach.SkillText(kmNode, (int)Math.Max(1, lv)) + $" Cấp kỹ năng bằng tầng huyệt {KinhMach.Node(kmNode)?.Name}, đả thông ở bảng Kinh mạch.  ", 12, UiB.Dim));
            }
            else if (s.Book)
            {
                var bk = g.BookOfSkillWorn(s.Id);
                acts.Add(UiB.Note($"Chiêu mật tịch{(bk != null ? " của " + bk.Name : "")}: mang cuốn đã lĩnh hội từ 1 thành thì có, cấp chiêu bằng số thành (tối đa {Fmt.Num(max)}).  ", 12, UiB.Dim));
            }
            else if (lv >= max) acts.Add(Lbl("Đã luyện tới cấp cao nhất  ", 14, UiB.Gold, true));
            // Chiêu trấn phái cấp 6–10: luyện bằng số lần tung, 100 điểm mỗi cấp (Sim/Game.SatKhi.cs)
            // Nga Mi không ra trận: chiêu trấn phái dừng ở cấp luyện bằng số lần tung, sách trấn phái (Game.NmLearnWhy "luyen", "tran")
            else if (nw && Nm && (WhyOf(g, s.Id) == "luyen" || WhyOf(g, s.Id) == "tran")) acts.Add(UiB.Note("Nga Mi không ra trận nên chiêu trấn phái dừng ở cấp này.  ", 12, UiB.Dim));
            else if (nw && !Nm && g.SkPracticing(s.Id))
            {
                double pr = g.SkPractice(s.Id), nl = Skills.NeedLvl(s, lv + 1);
                string tail = pr >= SatKhi.PRACTICE && c.Lvl < nl ? $" Đã đủ điểm, lên cấp khi nhân vật đạt cấp {Js.Grp(nl)}." : "";
                acts.Add(UiB.Note($"Cấp {Js.Grp(SatKhi.PRACTICE_FROM + 1)} tới {Js.Grp(SatKhi.PRACTICE_TO)} luyện bằng số lần tung, mỗi lần tung được 1 điểm luyện. Điểm luyện {Js.Grp(pr)}/{Js.Grp(SatKhi.PRACTICE)}.{tail}  ", 12, UiB.Dim));
            }
            // Chiêu trấn phái từ cấp 10: lên nhờ thành của sách trấn phái ở ô mật tịch phụ (Data/TranPhai.cs)
            else if (nw && !Nm && TranPhai.IsTranSkill(s.Id) && lv >= TranPhai.ULT_LEARN)
            {
                double tb = g.TranBonus(s.Id);
                acts.Add(UiB.Note(TranPhai.SAY_LEARN + (tb > 0 ? $" Sách trấn phái đang cộng {Fmt.Num(tb)} cấp." : " Mang sách trấn phái ở ô mật tịch phụ, mỗi thành cộng một cấp.") + "  ", 12, tb > 0 ? UiB.Good : UiB.Dim));
            }
            else if (nw)
            {
                var why = WhyOf(g, s.Id); var k = CostOf(g, s.Id); bool ok = why == null;
                acts.Add(UiB.On(Btn(lv > 0 ? "Lên cấp" : "Học", () => { if (LearnOf(g, s.Id)) { sig = -1; Host.Refresh(); } }, ok ? "#5a3a18" : "#3a2a1a"), ok));
                if (why == "lvl") acts.Add(UiB.Note($"  Cần cấp {Fmt.Num(need)}  ", 12, UiB.Bad));
                else if (why == "req" && s.Req != null)
                {
                    // Chiêu phải học trước theo sư phụ JX2: "Cần Thất Bảo Chiếu Pháp cấp 2" (nhiều chiêu thì nối bằng "và" hoặc "hoặc")
                    var parts = new List<string>(); foreach (var kv in s.Req) { var r = Skills.SKILL[kv.Key]; if (r != null) parts.Add($"{r.Name} cấp {Fmt.Num(kv.Value)}"); }
                    acts.Add(UiB.Note($"  Cần {string.Join(s.ReqAny ? " hoặc " : " và ", parts)}  ", 12, UiB.Bad));
                }
                // Thiếu danh vọng (võ công cấp 55 cần 3.000, cấp 80 cần 10.000 như server): "Cần 3.000 danh vọng, đang có 455."
                else if (why == "fame") acts.Add(UiB.Note($"  {g.FameWhy(s)}  ", 12, UiB.Bad));
                else if (lv > 0) acts.Add(UiB.Note($"  {Fmt.Num(k.Xp)} kinh nghiệm{(Nm ? " của Nga Mi" : "")}, {Fmt.Money(k.Money)}  ", 12, ok ? "#d8cfbe" : UiB.Bad));
            }
            else
            {
                bool ok = g.CanLearn(s.Id);
                acts.Add(UiB.On(Btn(lv > 0 ? "Lên tầng" : "Học", () => { if (g.Learn(s.Id)) { sig = -1; Host.Refresh(); } }, ok ? "#5a3a18" : "#3a2a1a"), ok));
                if (!ok && (c.Lvl < need || g.FameOk(s))) acts.Add(UiB.Note(c.Lvl < need ? $"  Cần cấp {Fmt.Num(need)}  " : "  Hết điểm võ công  ", 12, UiB.Bad));
            }
            // Chiêu chủ động đã học: dùng thử ngay, hoặc đặt vào ô chuột trái, phải của cụm chiêu
            if (lv > 0 && s.Kind != "passive" && !Nm)
            {
                var id = s.Id; void Gap(VisualElement b) { b.style.marginLeft = 6; }
                var u = Btn("Dùng", () => App.UseSkillId(id), "#1f3a4a", 13); Gap(u); acts.Add(u);
                if (g.Slottable(id))
                {
                    var l = Btn(g.SlotSkill("L") == id ? "Đang ở ô chính" : "Đặt ô chính", () => { g.SetSlot("L", id); Host.Refresh(); }, "#2a3a1f", 13); Gap(l); acts.Add(l);
                    var r = Btn("Xếp bộ chiêu", () => Host.Open("bar"), "#2a3a1f", 13); Gap(r); acts.Add(r);
                }
            }
            scroll.Add(acts);
        }

        static string Cap(string t) => string.IsNullOrEmpty(t) ? t : char.ToUpper(t[0]) + t.Substring(1);

        /// <summary>Số liệu ngắn ở cấp hiện tại (chưa học thì cấp 1): hệ số công lực, hồi chiêu, nội lực; tâm pháp thì các dòng tăng</summary>
        /// <summary>Màu chữ bảng chi tiết chiêu theo bảng Võ công JX2: tên, loại chiêu, chữ thường, con số, "(Cao nhất)", tên tầng chiêu</summary>
        const string D_NAME = "#ffe24a", D_KIND = "#5fd2ff", D_TEXT = "#efe9dc", D_NUM = "#4aa8ff", D_MAX = "#ff4a3a", D_UP = "#ffae2e";
        static readonly System.Text.RegularExpressions.Regex NUMS = new System.Text.RegularExpressions.Regex(@"[+−-]?\d[\d.,]*%?");
        /// <summary>Tô màu xanh lam cho các con số trong một dòng (rich text của Label)</summary>
        static string Num(string t) => string.IsNullOrEmpty(t) ? t : NUMS.Replace(t, m => $"<color={D_NUM}>{m.Value}</color>");

        /// <summary>
        /// Khối tầng 2, tầng 3 của chiêu (SkillUp): "Chiêu 1: tên" chữ cam vàng, các dòng hiệu quả riêng, "Tỷ lệ xuất hiện x%" bằng xác suất
        /// theo cấp chiêu của JX2 cộng May Mắn của nhân vật (lõi gieo đúng số này ở Game.Begin)
        /// </summary>
        void UpBlocks(Game g, SkillDef s0, double lv)
        {
            var s = Skills.At(s0, lv); if (s.Ups == null || s.Ups.Length == 0) return;
            var st = Nm ? g.NmStats() : g.Player.St; if (st == null) return;
            for (int i = 0; i < s.Ups.Length; i++)
            {
                var u = s.Ups[i]; double p = u.At(lv) + (i == 0 ? st.Tier2 : st.Tier3);
                var b = new VisualElement { pickingMode = PickingMode.Ignore }; b.style.marginTop = 8;
                b.Add(Lbl($"Chiêu {i + 1}: {u.Name}", 14, D_UP, true));
                foreach (var line in SkillText.UpParts(u)) b.Add(Lbl(Num(Cap(line)), 13, D_TEXT));
                b.Add(Lbl(Num($"Tỷ lệ xuất hiện {UiB.Pct(p)}"), 13, D_TEXT));
                scroll.Add(b);
            }
        }

        /* ---------- Khối "Hiệu quả vĩnh viễn" của chiêu mật tịch (mat-tich-day-du.md mục 3.4, 8; vòng M5) ---------- */

        /// <summary>Dòng mở đầu phần tâm pháp trong mô tả client JX2 của chiêu chủ động mật tịch</summary>
        const string FOREVER = "Hiệu quả vĩnh viễn";
        /// <summary>Dòng tâm pháp của client mà lõi chưa có chỉ số (M1 bỏ qua): tốc thi triển riêng một chiêu, chuyển sát thương qua Cương Thi</summary>
        static readonly System.Text.RegularExpressions.Regex NOCORE = new System.Text.RegularExpressions.Regex("tốc độ xuất chiêu|tốc độ thi triển|cương thi",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

        /// <summary>
        /// Tâm pháp đi cùng chiêu chủ động mật tịch act trong một cuốn (BookDef.Skills; Chân Quyển, cao cấp, siêu cấp dùng chung một cặp chiêu
        /// nên cuốn nào cũng ra cùng tâm pháp). Bí Điển và [Siêu] Mật Tịch Siêu Cấp 99 chung chiêu chủ động mà khác tâm pháp: có g thì lấy
        /// theo cuốn đang mang (Game.BookOfSkillWorn). null khi act là tâm pháp, không phải chiêu mật tịch, hay cuốn không có tâm pháp
        /// </summary>
        static SkillDef TamPhapOf(SkillDef act, Game g = null)
        {
            if (act == null || !act.Book || act.Kind == "passive") return null;
            var d = g != null ? g.BookOfSkillWorn(act.Id) : Game.BookOfSkill(act.Id); if (d == null) return null;
            foreach (var n in d.Skills) { var sk = Skills.SKILL["jx" + n]; if (sk != null && sk.Book && sk.Kind == "passive") return sk; }
            return null;
        }

        /// <summary>Tên một dòng tâm pháp mật tịch theo khóa Passive (Tools/Jx2Gen/gen_skills.py passive_of) và dòng đó tính bằng phần trăm hay điểm</summary>
        static (string name, bool pct) TpKey(string k)
        {
            switch (k)
            {
                case "allPot5": return ("Tất cả thuộc tính", false);
                case "phaDich": return ("Phá Địch", false);
                case "voCu": return ("Vô Cụ", false);
                case "hp": return ("Sinh lực tối đa", false);
                case "mp": return ("Nội lực tối đa", false);
                case "hpP": return ("Sinh lực tối đa", true);
                case "mpP": return ("Nội lực tối đa", true);
                case "atkP": return ("Công lực", true);
                case "accP": return ("Chính xác", true);
                case "dodgeP": return ("Né tránh", true);
                case "tierP": return ("Xác suất lên tầng chiêu", true);
            }
            // Năm tiềm năng riêng mang tên tiềm năng của game (Sức Mạnh, Nội Công, Dẻo Dai, Thân Pháp, Linh Hoạt); khóa dòng đồ theo bảng Jx2Attrs
            var ad = Attrs.ATTRS[k]; if (ad != null) return (ad.Name, false);
            if (Jx2Attrs.CURVE.TryGetValue(k, out var kd)) return (kd.Name, kd.Pct);
            return (PASSIVE.TryGetValue(k, out var t) ? Cap(t) : k, !PASSIVE_PTS.Contains(k));
        }
        static string TpVal(string k, double v) => TpKey(k).pct ? "+" + UiB.Pct(v) : "+" + Fmt.Num(Math.Round(v));

        /// <summary>
        /// Khối "Hiệu quả vĩnh viễn" ở thẻ chiêu chủ động mật tịch: như client JX2, tâm pháp cùng cuốn không thành thẻ riêng mà liệt kê tác
        /// dụng ở đây, một cột theo thành hiện tại (cấp chiêu bằng số thành của cuốn đang mang) và một cột ở thành 10. Số đọc từ Passive của
        /// tâm pháp, đúng số lõi cộng ở CalcStats; dòng client mà lõi chưa có chỉ số thì ghi chưa có tác dụng
        /// </summary>
        void Forever(Game g, SkillDef s, double lv, Func<string, double> pf)
        {
            var tp = TamPhapOf(s, g); if (tp == null) return;
            double mx = Skills.MaxLv(tp), cur = Math.Max(1, Math.Min(mx, lv)); bool top = cur >= mx;
            var a = Skills.At(tp, cur).Passive; var z = Skills.At(tp, mx).Passive;
            var box = new VisualElement { pickingMode = PickingMode.Ignore }; box.style.marginTop = 8; box.style.paddingTop = 6;
            box.style.borderTopWidth = 1; box.style.borderTopColor = C(D_UP, 0.35f);
            box.Add(Lbl(FOREVER, 14, D_UP, true));
            // Tên tâm pháp JX2 đa số đã có chữ "tâm pháp" ("Vô Song Tiềm Long Túc Diệt Công tâm pháp"): không thêm lần nữa
            string tpn = tp.Name.IndexOf("tâm pháp", StringComparison.OrdinalIgnoreCase) >= 0 ? Cap(tp.Name) : "Tâm pháp " + tp.Name;
            box.Add(Lbl($"{tpn}, cùng cấp với chiêu này" + (top ? $" <color={D_MAX}>(Cao nhất)</color>" : ""), 12, UiB.Dim));
            float vw = Sheet ? 64 : 88;
            void Line(string name, string v1, string v2, string col, string vcol, bool head)
            {
                var r = Row(); r.style.alignItems = Align.FlexStart; r.style.marginTop = head ? 4 : 2;
                var n = Lbl(name, 13, col, head); n.style.flexGrow = 1; n.style.flexShrink = 1; n.style.whiteSpace = WhiteSpace.Normal; r.Add(n);
                foreach (var v in top ? new[] { v1 } : new[] { v1, v2 })
                {
                    var l = Lbl(v, 13, vcol, true); l.style.width = vw; l.style.flexShrink = 0; l.style.unityTextAlign = TextAnchor.UpperRight; r.Add(l);
                }
                box.Add(r);
            }
            Line("", $"Thành {Fmt.Num(cur)}", $"Thành {Fmt.Num(mx)}", UiB.Dim, D_KIND, true);
            int rows = 0;
            if (z != null)
                foreach (var kv in z)
                {
                    double v1 = a != null ? a[kv.Key] : 0;
                    Line(TpKey(kv.Key).name, TpVal(kv.Key, v1), TpVal(kv.Key, kv.Value), D_TEXT, D_NUM, false); rows++;
                }
            // Dòng tâm pháp lõi chưa có chỉ số, ghi ở SkillDef.Lines với LineOn false (tâm pháp [Siêu] Mật Tịch Siêu Cấp 99: Đỡ đòn, Bỏ qua đỡ đòn)
            if (tp.Lines != null && tp.LineVals != null)
                for (int i = 0; i < tp.Lines.Length; i++)
                {
                    if (tp.LineOn == null || (i < tp.LineOn.Length && tp.LineOn[i])) continue;
                    var lt = i < tp.LineVals.Length ? tp.LineVals[i] : null;
                    string LV(double k) => lt == null || lt.Length == 0 ? "" : "+" + Fmt.Num(lt[Math.Max(1, Math.Min(lt.Length, (int)k)) - 1]);
                    Line(Cap(tp.Lines[i]) + " (chưa có tác dụng trong bản này)", LV(cur), LV(mx), UiB.Dim, UiB.Dim, false); rows++;
                }
            // Dòng client mà lõi chưa có chỉ số: lấy chữ và số của client ở hai cấp
            var jd = SkillText.Jx2Desc(s.Id);
            if (jd != null && jd.Lines.Length > 0)
            {
                var l1 = SkillText.Jx2Lines(jd, cur, pf); var l2 = SkillText.Jx2Lines(jd, mx, pf); int at = l1.IndexOf(FOREVER);
                for (int i = at + 1; at >= 0 && i < l1.Count && i < l2.Count; i++)
                {
                    if (!NOCORE.IsMatch(l1[i])) continue;
                    var m1 = NUMS.Match(l1[i]); var m2 = NUMS.Match(l2[i]);
                    string name = m1.Success ? l1[i].Remove(m1.Index, m1.Length).Trim() : l1[i];
                    Line(Cap(name) + " (chưa có tác dụng trong bản này)", m1.Success ? m1.Value : "", m2.Success ? m2.Value : "", UiB.Dim, UiB.Dim, false); rows++;
                }
            }
            if (rows > 0) scroll.Add(box);
        }

        /// <summary>
        /// Dòng loại hỗ trợ của chiêu tăng sức (chủ dự án chốt 31/12/2026): hỗ trợ tấn công, phòng thủ theo Style1 của skills.txt (ThuongHai.AssistOf)
        /// và thời gian duy trì sau khi nhân dòng thời gian hỗ trợ tăng của người tung (ThuongHai.BuffTimeK; tab Nga Mi buff đọc chỉ số của Nga Mi).
        /// Chiêu tăng sức ngoài hai loại thì ghi dòng đó không kéo dài chiêu này
        /// </summary>
        void AssistNote(Game g, SkillDef s, double lv)
        {
            var b = Skills.At(s, Math.Max(1, lv))?.Buff ?? s.Buff; if (b == null || !(b.Dur > 0)) return;
            int k = ThuongHai.AssistOf(s.Id);
            if (k == 0) { scroll.Add(UiB.Note("Không thuộc hỗ trợ tấn công hay phòng thủ: dòng thời gian hỗ trợ tăng không kéo dài chiêu này.", 12, UiB.Dim)); return; }
            var st = Nm ? g.NmStats() : g.Player?.St; double tk = ThuongHai.BuffTimeK(s, st);
            string S(double x) => Js.Num(Math.Round(x * 10) / 10).Replace('.', ',');
            string t = (k == 8 ? "Hỗ trợ tấn công" : "Hỗ trợ phòng thủ") + $" · duy trì {S(b.Dur)} giây";
            if (tk > 1 + 1e-9) t += $" (+{S((tk - 1) * 100)}% → {S(b.Dur * tk)} giây)";
            scroll.Add(UiB.Note(t, 12, tk > 1 + 1e-9 ? UiB.Good : UiB.Dim));
        }

        static List<string> MetaParts(SkillDef s0, double lv, Func<string, double> pts = null, Func<double, double, string> dmg = null)
        {
            // Sát thương tính sẵn của k phần lực đánh (dmg), ghi trong ngoặc ngay sau phần trăm; không có dmg thì để trống
            string D(double k) => dmg != null ? " (" + dmg(k, 0) + ")" : "";
            double l = Math.Max(1, lv); bool nw = Skills.IsNew(s0); var s = Skills.At(s0, l); double pl = nw ? 1 : l;
            var parts = new List<string>();
            // Mô tả đúng từng dòng EffectDesc của client JX2 với số của cấp đang xem và phần theo tiềm năng của nhân vật (chủ dự án 24/12/2026,
            // mọi phái); tâm pháp có dòng chỉnh tay (Lines, ghi dòng chưa có tác dụng) thì dùng dòng đó
            var jd = s0.Lines == null ? SkillText.Jx2Desc(s0.Id) : null;
            if (jd != null && jd.Lines.Length > 0)
            {
                // Chiêu mật tịch có tâm pháp: phần "Hiệu quả vĩnh viễn" của mô tả client vẽ riêng ở khối Forever, đọc từ số liệu tâm pháp
                var jl = SkillText.Jx2Lines(jd, l, pts, dmg); int cut = TamPhapOf(s0) != null ? jl.IndexOf(FOREVER) : -1;
                if (cut >= 0) jl.RemoveRange(cut, jl.Count - cut);
                return jl;
            }
            if (s.Passive != null && s0.Lines != null)
            {
                // Mô tả đúng từng dòng của JX2 (SkillDef.Lines), số theo cấp đang xem
                int li = (int)Math.Max(1, Math.Round(l));
                for (int i = 0; i < s0.Lines.Length; i++)
                {
                    string ln = s0.Lines[i]; var vals = s0.LineVals != null && i < s0.LineVals.Length ? s0.LineVals[i] : null;
                    double v = vals != null && vals.Length > 0 ? vals[Math.Min(li, vals.Length) - 1] : 0;
                    bool opt = ln.StartsWith("?"); if (opt) { ln = ln.Substring(1); if (v == 0) continue; }
                    ln = ln.Replace("{0}", Fmt.Num(v));
                    bool on = s0.LineOn == null || i >= s0.LineOn.Length || s0.LineOn[i];
                    parts.Add(on ? ln : ln + " (chưa có tác dụng trong bản này)");
                }
                parts.AddRange(SkillText.KLines(s.PassiveK));
                return parts;
            }
            if (s.Passive != null)
            {
                foreach (var kv in s.Passive)
                {
                    string n = PASSIVE.TryGetValue(kv.Key, out var t) ? t : kv.Key;
                    parts.Add(kv.Key == "mpRegen" ? $"{n} +{(kv.Value * pl).ToString("0.0").Replace('.', ',')}"
                        : PASSIVE_PTS.Contains(kv.Key) ? $"{n} +{Fmt.Num(Math.Round(kv.Value * pl))} điểm" : $"{n} +{UiB.Pct(kv.Value * pl)}");
                }
                // Phần theo thuộc tính (Cung Pháp Tổng quyết: lực đánh cộng thêm 20% Thân Pháp)
                parts.AddRange(SkillText.KLines(s.PassiveK));
                if (parts.Count == 0) parts.Add("Chưa có tác dụng trong bản này.");
                return parts;
            }
            if (s.Coef > 0)
            {
                // Đòn nhiều nhịp (Beats): cộng hệ số của mọi nhịp
                double beats = 1; if (s.Beats != null && s.Beats.Length > 0) { beats = 0; foreach (var bt in s.Beats) beats += bt.K; }
                double k = (nw ? s.Coef : Skills.SkillCoef(s, l)) * beats * (s.Ticks ?? 1) * (s.Count.HasValue && s.Kind == "bolt" && s.Pierce != true ? s.Count.Value : 1);
                if (s.Swords.HasValue) parts.Add($"{Fmt.Num(s.Swords.Value)} thanh kiếm, mỗi thanh chém {Fmt.Num(s.Ticks ?? 3)} lượt, mỗi lượt {UiB.Pct(s.Coef)}{D(s.Coef)} công lực");
                else if (s.Gap.HasValue && !s.Finish.HasValue && s.Count.HasValue) parts.Add($"{Fmt.Num(s.Count.Value)} đường kiếm khí, mỗi đường {UiB.Pct(s.Coef)}{D(s.Coef)} công lực");
                else if (s.Gap.HasValue) parts.Add($"{Fmt.Num(s.Count ?? 1)} ngọn lửa nối nhau, mỗi ngọn {UiB.Pct(s.Coef)}{D(s.Coef)} công lực{(s.Finish.HasValue ? $"; dải lửa cuối {UiB.Pct(s.Coef * s.Finish.Value)}{D(s.Coef * s.Finish.Value)}" : "")}");
                else parts.Add($"{UiB.Pct(k)}{D(k)} công lực{(s.Kind == "summon" ? " mỗi cú cắn" : "")}");
                // Trị số cộng thẳng mỗi đòn (JX2 Z): cộng với mọi mục tiêu, và phần chỉ cộng khi đánh quái
                if (s.Flat > 0) parts.Add($"mỗi đòn cộng thêm {Fmt.Num(Math.Round(s.Flat.Value))} điểm sát thương");
                if (s.FlatNpc > 0) parts.Add($"đánh quái cộng thêm {Fmt.Num(Math.Round(s.FlatNpc.Value))} điểm sát thương");
            }
            // Phần theo công vũ khí (JX2 F: Khu Xà Côn Pháp, Phần Cầm Chử Hạc Quyết chỉ có phần này)
            if (s.WpnK > 0) parts.Add($"mỗi đòn cộng {UiB.Pct(s.WpnK.Value)} ngoại công vũ khí");
            if (s.Heal.HasValue && s.Heal.Value > 0) parts.Add(s.Kind == "bolt" ? $"hút {UiB.Pct(s.Heal.Value)} sát thương thành máu" : $"hồi máu {UiB.Pct(s.Heal.Value * (nw ? 1 : 1 + 0.08 * (l - 1)))} công lực");
            // Hiệu quả tăng sức, hiệu ứng lên kẻ địch, tầng chiêu: đọc từ số liệu (Data/SkillText.cs)
            if (nw) parts.AddRange(SkillText.BuffLines(s.Buff));
            if (nw) parts.AddRange(SkillText.KLines(s.BuffK));
            if (nw && s.Buff != null) parts.Add($"kéo dài {s.Buff.Dur.ToString("0.#").Replace('.', ',')} giây");
            if (nw) parts.AddRange(SkillText.DebuffLines(s.Debuff));
            if (nw) parts.AddRange(SkillText.DebuffLines(s.Debuff2));
            if (nw) parts.AddRange(SkillText.TeamLines(s));
            if (s.PushBeats != null) parts.Add("đẩy lùi " + string.Join(" rồi ", Array.ConvertAll(s.PushBeats, x => x.ToString("0.#").Replace('.', ',') + " ô")));
            else if (s.Push.HasValue) parts.Add($"đẩy lùi {s.Push.Value.ToString("0.#").Replace('.', ',')} ô");
            if (s.Hop.HasValue) parts.Add($"giật lùi {s.Hop.Value.ToString("0.#").Replace('.', ',')} ô");
            if (s.Throw.HasValue && s.Ticks.HasValue && s.Every.HasValue)
                parts.Add($"bám người {(s.Ticks.Value * s.Every.Value).ToString("0.#").Replace('.', ',')} giây, mỗi {s.Every.Value.ToString("0.#").Replace('.', ',')} giây đánh quanh thân {UiB.Pct(s.Coef)} công lực; hết thì ném thương vào kẻ địch gần nhất {UiB.Pct(s.Coef * s.Throw.Value)} công lực");
            // Tầng 2, tầng 3 vẽ thành khối riêng dưới các dòng này (UpBlocks trong Detail)
            if (s.Rays.HasValue) parts.Add($"{Fmt.Num(s.Rays.Value)} luồng kiếm xuyên thấu, mỗi luồng bay {(s.RayLen ?? 7).ToString("0.#").Replace('.', ',')} ô từ tâm nổ");
            // Hồi chiêu một nhịp (0,05 giây: chiêu không hồi chiêu mà không thành đòn thường, như Toái Kim Tiễn) thì không ghi
            if (s.Cd >= 0.1) parts.Add($"hồi chiêu {s.Cd.ToString("0.#").Replace('.', ',')} giây");
            if (s.Mp > 0) parts.Add($"{Fmt.Num(s.Mp)} nội lực");
            if (s.Range > 0) parts.Add($"tầm {s.Range.ToString("0.#").Replace('.', ',')} ô" + (s.Fly.HasValue ? $", kiếm bay xa {(s.Range * s.Fly.Value).ToString("0.#").Replace('.', ',')} ô" : ""));
            if (s.Radius > 0 && s.Kind != "bolt" && s.Kind != "dash") parts.Add($"bán kính {s.Radius.ToString("0.#").Replace('.', ',')} ô");
            if (s.Impact.HasValue) parts.Add($"niệm ấn {(s.Cast * s.Impact.Value).ToString("0.#").Replace('.', ',')} giây");
            return parts;
        }
    }
}
