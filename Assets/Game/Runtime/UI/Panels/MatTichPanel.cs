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
    /// Đổi mật tịch (vòng M3, Data/MatTichNguon.cs, Sim/Game.MatTichNguon.cs): các đường đổi của Nhà Sưu Tầm Mật Tịch ở Phụng Tường phủ, hoặc
    /// đường nâng Chân Quyển của một tiệm danh vọng (Scope dv0 đến dv2 dùng chung bảng). Bố cục theo docs/thiet-ke/giao-dien/mat-tich.md mục 2
    /// (mẫu Art/_Example/mat-tich/mockup/mat-tich.html): cột trái là danh sách đường đổi (tranh bìa, tên màu bậc, giá rút gọn, chấm xanh khi đổi
    /// được, mua 1 và 10 mảnh gộp một dòng; tiệm danh vọng thêm thanh danh vọng), cột phải là một công thức (nguyên liệu có/cần, mũi tên, cuốn
    /// nhận, lưới sách nộp chạm để chọn, mặc định Game.MtPick), chân bảng một câu lý do và ấn Đổi hay Mua. Cầm dọc thì danh sách hai cột ở trên,
    /// công thức ở dưới. Bìa sách là tranh client (atlas Jx2Books), món là icon client (atlas Jx2Goods)
    /// </summary>
    public sealed class MatTichPanel : GamePanel
    {
        public override string Id => MatTichNguon.ROLE;
        public override string Title => Scope == MatTichNguon.S_NST ? MatTichNguon.NPC_NAME : MatTichTalk.TITLE_DV;
        public override bool InMenu => false;
        public override float Width => MtUi.DESK.W;
        public override bool Themed => true;
        public override bool Bare => true;
        public override bool Dense => true;
        public override bool SheetFill => true;
        public override Vector2 SheetBox => Tall ? new Vector2(MtUi.PORT.W, MtUi.PORT.H) : new Vector2(MtUi.LAND.W, MtUi.LAND.H);

        /// <summary>Phạm vi đang mở: MatTichNguon.S_NST hay ScopeDv(f); Hud đặt trước khi mở bảng</summary>
        public static string Scope = MatTichNguon.S_NST;
        /// <summary>Cuốn vừa nhận (cuốn cuối hiện ở chân bảng)</summary>
        static readonly List<double> lastGot = new List<double>();
        /// <summary>Cuốn người chơi đã chọn để nộp theo từng đường đổi (id cuốn); chưa có thì dùng Game.MtPick</summary>
        static readonly Dictionary<string, List<double>> picks = new Dictionary<string, List<double>>();
        /// <summary>Đường đổi đang xem theo phạm vi (id đường đổi; dòng mua mảnh lưu id đường mua 1 mảnh)</summary>
        static readonly Dictionary<string, string> selOf = new Dictionary<string, string>();
        /// <summary>Công cụ chụp (DevShot "nhasuutam+"): bảng mở ra thì chọn sẵn đường đổi này</summary>
        public static string DevScroll;

        MtDim d; ScrollView listSc; Vector2 listKeep; string keepScope;
        static MatTichPanel live;
        /// <summary>Bảng đang dựng (DevShot bấm nút qua Do, Select)</summary>
        internal static MatTichPanel Live => live;
        /// <summary>DevShot: số cuốn đầu của lưới sách nộp chọn sẵn khi mở (cảnh "mt_nst-sach": đã chọn 4/5)</summary>
        static int devPick;

        public override void OnOpen(Game g)
        {
            lastGot.Clear(); picks.Clear(); listSc = null; listKeep = Vector2.zero;
            var dt = DevScroll != null ? MatTichNguon.Trade(DevScroll) : null; if (dt != null) selOf[dt.Scope] = DevScroll;
            if (dt != null && devPick > 0 && dt.InGrp != null)
            {
                var ids = new List<double>(); foreach (var b in g.MtCandidates(dt.Id)) if (ids.Count < devPick) ids.Add(b.Id);
                picks[dt.Id] = ids;
            }
        }

        /// <summary>
        /// DevShot ("mt_nst", "mt_nst-sach", "mt_nst-thieu", "mt_nst-mua", "mt_dv"; tên theo ảnh của mẫu): thoát Thử võ công, dựng sẵn món, tiền,
        /// sách theo tình huống, chọn sẵn đường đổi; trả id NPC cần đứng cạnh (lệnh đổi chỉ chạy ở đúng map). Chỉ để chụp
        /// </summary>
        public static string DevSeed(Game g, string tag)
        {
            g.EndTest(); var c = g.C;
            if (c.Sect == "tanthu" || string.IsNullOrEmpty(c.Branch)) g.TestBoost("vodang");
            if (c.Lvl < 90) c.Lvl = 90; if (c.Pk != null) c.Pk.Pts = 0;
            devPick = 0; Scope = MatTichNguon.S_NST; string npc = MatTichNguon.NPC_ID;
            c.Mats[TrangBiBo.KIM] = 23; c.Mats[TrangBiBo.CANG] = 12; c.Mats[WorldBoss.MANH_MAT_TICH] = 64; c.Mats[MatTichNguon.MANH90] = 37; c.Money = TrangBiBo.Money(62);
            if (tag == "mt_nst-sach" && Jx2Books.Loaded)
            {
                // Sáu cuốn sơ cấp của nhánh, một cuốn đã khảm yếu quyết; chọn sẵn bốn cuốn để chân bảng báo thiếu một cuốn
                var so = Jx2Books.BOOKS.FindAll(x => x.Grp == "so" && x.Branch == c.Branch);
                for (int i = 0; i < 6 && so.Count > 0; i++) { var bk = g.GainBook(so[i % so.Count].Id, false); bk.Lvl = 1 + i * 7; }
                var jq = Jx2Books.JUES.Find(x => x.Branch == c.Branch && x.Cls == "pho"); var b5 = so.Count > 0 ? c.Books[c.Books.Count - 1] : null;
                if (jq != null && b5 != null && b5.Pg >= 1) b5.Jue.Add(jq.Id);
                c.Money = TrangBiBo.Money(150); DevScroll = "trung_5so"; devPick = 4;
            }
            else if (tag == "mt_nst-thieu") DevScroll = "bd_manh200";
            else if (tag == "mt_nst-mua") { DevScroll = "manh90_1"; c.Money = TrangBiBo.Money(6500); }
            else if (tag == "mt_dv")
            {
                int f = MatTichNguon.MANH99_DV; Scope = MatTichNguon.ScopeDv(f); DevScroll = "dv_cao_" + f; npc = DanhVong.FACTIONS[f].Npc;
                c.Mats[DanhVong.Key(f)] = 26400; c.Mats[VanSuc.HAO_HIEP] = 620;
                var cq = MatTichNguon.Of("chan", c.Branch);
                if (cq != null) for (int i = 0; i < 6; i++) { var bk = g.GainBook(cq.Id, false); bk.Lvl = new[] { 1, 18, 33, 60, 71, 99 }[i]; }
            }
            else DevScroll = "cq_tmkl";
            g.Refresh(); g.Rev++;
            return npc;
        }

        /// <summary>Một dòng của danh sách: một đường đổi, hay hai đường mua 1 và 10 mảnh gộp lại (T mua 1, T10 mua 10)</summary>
        sealed class Entry { public MtTrade T, T10; }
        static List<Entry> Entries(string scope)
        {
            var l = new List<Entry>();
            foreach (var t in MatTichNguon.TradesOf(scope))
            {
                if (t.OutGoods != null)
                {
                    var e = l.Find(x => x.T.OutGoods == t.OutGoods);
                    if (e != null) { if (t.OutN > e.T.OutN) e.T10 = t; else { e.T10 = e.T; e.T = t; } continue; }
                }
                l.Add(new Entry { T = t });
            }
            return l;
        }

        /// <summary>Cuốn sẽ nộp cho đường đổi t: cuốn đã chọn còn nộp được (bỏ cuốn đã mất, đã mang), chưa chọn thì theo MtPick</summary>
        static List<Book> Chosen(Game g, MtTrade t, List<Book> cand)
        {
            if (!picks.TryGetValue(t.Id, out var ids)) return g.MtPick(t.Id);
            var r = new List<Book>(); foreach (var id in ids) { var b = cand.Find(x => x.Id == id); if (b != null && !r.Contains(b)) r.Add(b); }
            return r;
        }
        /// <summary>Chạm một cuốn: đang chọn thì bỏ, chưa thì thêm; đã đủ số thì thay cuốn chọn sớm nhất</summary>
        void Toggle(Game g, MtTrade t, List<Book> cand, Book b)
        {
            var cur = Chosen(g, t, cand); var ids = new List<double>(); foreach (var x in cur) ids.Add(x.Id);
            if (ids.Contains(b.Id)) ids.Remove(b.Id);
            else { if (ids.Count >= t.InN) ids.RemoveAt(0); ids.Add(b.Id); }
            picks[t.Id] = ids; lastGot.Clear(); Host.Refresh();
        }
        /// <summary>Danh sách id cuốn đã chọn tay để truyền cho lệnh (null khi chưa chọn tay: lệnh tự lấy theo MtPick)</summary>
        static List<double> PickIds(MtTrade t) => t.InGrp != null && picks.TryGetValue(t.Id, out var ids) ? new List<double>(ids) : null;

        /// <summary>
        /// Lý do chưa đổi được cho chân bảng: thiếu món, thiếu tiền, chưa chọn đủ sách đổi sang câu của bảng (mat-tich.md mục 1.3); lý do đứng
        /// trước trong MtTradeWhy (chưa nạp bảng, sai chỗ, hệ phái, danh vọng) và lý do khác giữ nguyên câu của MtTradeWhy
        /// </summary>
        static string Reason(Game g, MtTrade t, List<double> pick, int chosen)
        {
            var why = g.MtTradeWhy(t.Id, pick); if (why == null) return null;
            bool dv = t.Faction >= 0;
            if (!Jx2Books.Loaded || g.Map?.Def?.Id != (dv ? DanhVong.NPC_MAP : MatTichNguon.NPC_MAP) || (t.Own && g.MtOwnOut(t) == null) || (dv && g.DvPoints(t.Faction) < t.PopMin)) return why;
            foreach (var (id, n) in t.Mats) { double h = g.MtGoods(id); if (h < n) return string.Format(MatTichTalk.SHORT, Fmt.Num(n - h), ItemLooks.Goods(id)?.Name ?? id); }
            if (t.Vang > 0 && g.C.Money < TrangBiBo.Money(t.Vang)) return string.Format(MatTichTalk.SHORT_MONEY, Fmt.Money(TrangBiBo.Money(t.Vang) - g.C.Money));
            if (t.InGrp != null && chosen < t.InN) return string.Format(MatTichTalk.PICK_MORE, t.InN - chosen);
            return why;
        }

        /// <summary>Số mảnh mua được ngay theo tiền và món đang có (tối đa 999)</summary>
        static double CanBuy(Game g, MtTrade t)
        {
            double n = 999;
            if (t.Vang > 0) n = Math.Min(n, Math.Floor(g.C.Money / TrangBiBo.Money(t.Vang)));
            foreach (var (id, k) in t.Mats) n = Math.Min(n, Math.Floor(g.MtGoods(id) / k));
            return Math.Max(0, n * t.OutN);
        }

        /// <summary>Tranh bìa của đường đổi: cuốn đúng hệ phái người chơi, không có thì cuốn đầu của nhóm; món hàng thì icon món</summary>
        static Texture2D OutTex(Game g, MtTrade t, bool big)
        {
            if (t.OutGoods != null) return ItemArt.Goods(t.OutGoods, !big);
            var d = g.MtOwnOut(t); if (d == null) { var pool = MatTichNguon.Pool(t.OutGrp); if (pool.Count > 0) d = pool[0]; }
            return big ? ItemArt.BookBig(d) : ItemArt.BookIcon(d);
        }
        /// <summary>Tiền hai bậc xuống dòng giữa hai bậc ("9 vàng" trên, "784 bạc" dưới) cho vừa ô</summary>
        static string TwoLines(string m)
        {
            var at = new List<int>(); for (int i = 0; i < m.Length; i++) if (m[i] == ' ') at.Add(i);
            if (at.Count == 0) return m; int k = at[at.Count / 2]; return m.Substring(0, k) + "\n" + m.Substring(k + 1);
        }
        static Texture2D GrpTex(string grp) { var pool = MatTichNguon.Pool(grp); return pool.Count > 0 ? ItemArt.BookIcon(pool[0]) : null; }
        static string Col(MtTrade t) => t.OutGoods != null ? Theme.Q[4] : SkillsPanel.TierColor(t.OutGrp);

        /* ---------- Lệnh (DevShot gọi các hàm này như bấm nút) ---------- */

        /// <summary>Bấm Đổi hay Mua của đường đổi tid với các cuốn đã chọn: không được thì báo lý do; trả cuốn vừa nhận (null khi nhận món hàng hay không đổi được)</summary>
        internal Book Do(Game g, string tid)
        {
            var t = MatTichNguon.Trade(tid); var pk = t == null ? null : PickIds(t);
            var w = g.MtTradeWhy(tid, pk); if (w != null) { App?.Hud?.Toast(w); Host?.Refresh(); return null; }
            var got = g.MtTrade(tid, pk); if (got != null) lastGot.Add(got.N); picks.Remove(tid); Host?.Refresh();
            return got;
        }
        /// <summary>Chọn dòng của đường đổi tid (bỏ câu "Vừa nhận" của dòng trước)</summary>
        internal void Select(string tid) { var t = MatTichNguon.Trade(tid); if (t == null) return; selOf[t.Scope] = tid; lastGot.Clear(); Host?.Refresh(); }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); ItemArt.WantBig(App, () => Host.Refresh()); live = this;
            bool sheet = Sheet, tall = sheet && Tall; d = MtUi.Pick(Host, sheet, tall);
            if (keepScope == Scope && listSc != null) listKeep = listSc.scrollOffset; else listKeep = Vector2.zero;
            keepScope = Scope; listSc = null;

            var entries = Entries(Scope); if (entries.Count == 0) return;
            selOf.TryGetValue(Scope, out var sid);
            var cur = entries.Find(e => e.T.Id == sid || e.T10?.Id == sid) ?? entries[0];
            var t = cur.T;

            var root = MtUi.Root(d, sheet);
            root.Add(MtUi.Header(d, Title, null, Fmt.Money(c.Money), () => Host.Close()));
            var inner = MtUi.El(); inner.style.flexGrow = 1; inner.style.flexShrink = 1; inner.style.minHeight = 0;
            inner.style.flexDirection = d.Port ? FlexDirection.Column : FlexDirection.Row;
            inner.style.paddingLeft = inner.style.paddingRight = d.PadX; inner.style.paddingTop = d.PadT; inner.style.paddingBottom = d.PadB;
            root.Add(inner);

            /* ----- Trái: danh sách đường đổi ----- */
            var left = MtUi.Box(); left.style.flexShrink = 0;
            if (d.Port) left.style.marginBottom = d.Gap; else { left.style.width = d.ListW; left.style.marginRight = d.Gap; }
            inner.Add(left);
            VisualElement list;
            if (d.Port) { list = Row(true); left.Add(list); }
            else { var sc = MtUi.Scroller(); listSc = sc; left.Add(sc); list = sc; }
            foreach (var e in entries) list.Add(RowEl(g, e, e == cur));
            if (Scope != MatTichNguon.S_NST) left.Add(DvBar(g));
            if (listSc != null && listKeep != Vector2.zero) { var sc = listSc; var k = listKeep; sc.schedule.Execute(() => sc.scrollOffset = k); }

            /* ----- Phải: một công thức ----- */
            var right = MtUi.Box(); right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.flexBasis = 0;
            inner.Add(right);
            var body = MtUi.El(); body.style.flexGrow = 1; body.style.flexShrink = 1; body.style.minHeight = 0;
            body.style.paddingLeft = body.style.paddingRight = d.BodyX; body.style.paddingTop = d.BodyT; body.style.paddingBottom = 8;
            if (t.InGrp == null) body.style.justifyContent = Justify.Center;
            right.Add(body);

            List<Book> cand = null, sel = null; var pick = PickIds(t);
            if (t.InGrp != null) { cand = g.MtCandidates(t.Id); sel = Chosen(g, t, cand); }
            body.Add(Recipe(g, t, sel?.Count ?? 0));
            // Lời dẫn: mảnh thì lời dẫn món, đường ngẫu nhiên không nộp sách thì câu của lão
            string dan = t.OutGoods != null ? ItemLooks.Goods(t.OutGoods)?.Desc : t.InGrp == null && !t.Own ? MatTichTalk.RANDOM_NOTE : null;
            if (!string.IsNullOrEmpty(dan)) { var dl = MtUi.Txt(dan, d.FDan, MtUi.LORE); dl.style.marginTop = d.DanTop; dl.style.flexShrink = 0; if (t.InGrp == null) dl.style.unityTextAlign = TextAnchor.UpperCenter; body.Add(dl); }
            if (t.InGrp != null) body.Add(GiveGrid(g, t, cand, sel));

            right.Add(Foot(g, cur, pick, sel?.Count ?? 0));
            root.Add(MtUi.Corners());
            Body.Add(root);
        }

        /// <summary>Một dòng danh sách: vạch màu bậc bên trái, ô bìa, tên màu bậc, dòng nhỏ (đúng hệ phái hay ngẫu nhiên kèm giá), chấm xanh khi đổi được</summary>
        VisualElement RowEl(Game g, Entry e, bool on)
        {
            var t = e.T; string col = Col(t);
            var r = MtUi.El(true); r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center; r.style.height = d.Row; r.style.flexShrink = 0;
            r.style.paddingLeft = d.Port ? 7 : d.Small ? 8 : 12; r.style.paddingRight = d.Port || d.Small ? 6 : 10;
            r.style.borderBottomWidth = 1; r.style.borderBottomColor = C("#16232a"); r.style.borderLeftWidth = 3; r.style.borderLeftColor = C(col);
            if (d.Port) r.style.width = Length.Percent(50);
            if (on) r.style.backgroundColor = C(col, 0.15f);
            var ic = MtUi.Cell(OutTex(g, t, false), col, d.RowIcon); ic.style.marginRight = d.Small || d.Port ? 7 : 9; r.Add(ic);
            var tc = MtUi.El(); tc.style.flexGrow = 1; tc.style.flexShrink = 1; tc.style.minWidth = 0; r.Add(tc);
            tc.Add(MtUi.Txt(MatTichTalk.RowName(t), d.FRow, col, true, false));
            string price = t.OutGoods != null ? (t.Mats.Length > 0 ? MatTichTalk.Price(t) : Fmt.Money(TrangBiBo.Money(t.Vang))) : (t.Own ? MatTichTalk.OWN : MatTichTalk.RANDOM) + " · " + MatTichTalk.Price(t);
            tc.Add(MtUi.Txt(price, d.FRowSmall, on ? "#d5dfe3" : MtUi.DIM, false, false));
            // Chấm xanh: đổi được ngay với các cuốn đang chọn (mua mảnh: mua được 1)
            if (g.MtTradeWhy(t.Id, PickIds(t)) == null)
            {
                var dot = MtUi.El(); dot.style.width = dot.style.height = 11; Radius(dot, 6); dot.style.backgroundColor = C(MtUi.GOOD); Border(dot, "#06222c", 1, 2); dot.style.flexShrink = 0; dot.style.marginLeft = 4;
                r.Add(dot);
            }
            string id = t.Id; r.AddManipulator(new Clickable(() => Select(id)));
            return r;
        }

        /// <summary>Thanh danh vọng của tiệm: tên phe, điểm, vạch ở các mốc đang dùng trong dữ liệu, câu mốc</summary>
        VisualElement DvBar(Game g)
        {
            int f = Scope.Length > 2 && int.TryParse(Scope.Substring(2), out var k) ? k : 0; f = Math.Max(0, Math.Min(DanhVong.FACTIONS.Length - 1, f));
            double pts = g.DvPoints(f);
            var box = MtUi.El(); box.style.flexShrink = 0; box.style.paddingLeft = box.style.paddingRight = 14; box.style.paddingTop = box.style.paddingBottom = d.Small ? 8 : 12;
            box.style.borderTopWidth = 1; box.style.borderTopColor = C(MtUi.LINE);
            var h = Row(); h.style.justifyContent = Justify.SpaceBetween; box.Add(h);
            h.Add(MtUi.Txt(DanhVong.FACTIONS[f].Name, d.FRow + 1, "#f6e7bf", true, false)); h.Add(MtUi.Txt(Fmt.Num(pts), d.FRow + 1, "#f6e7bf", true, false));
            var bar = MtUi.Bar(box, (float)(pts / DanhVong.CAP), "#e0a63e", 12, out _); bar.style.marginTop = 7; bar.style.marginBottom = 5; bar.style.overflow = Overflow.Visible;
            var marks = new List<double>(); foreach (var t in MatTichNguon.TradesOf(Scope)) if (t.PopMin > 0 && !marks.Contains(t.PopMin)) marks.Add(t.PopMin);
            marks.Sort(); var notes = new List<string>();
            foreach (var m in marks)
            {
                notes.Add(string.Format(MatTichTalk.DV_MARK, DanhVong.TierName(m), Js.Grp(m)));
                if (m >= DanhVong.CAP) continue;
                var u = MtUi.El(); Abs(u, null, -3, null, -3); u.style.left = Length.Percent((float)(m / DanhVong.CAP * 100)); u.style.width = 2; u.style.backgroundColor = C("#fff3c4"); bar.Add(u);
            }
            box.Add(MtUi.Txt(string.Join(" ", notes), d.FRowSmall, MtUi.DIM));
            return box;
        }

        /// <summary>Dòng công thức: các ô nguyên liệu (món, tiền, sách nộp) nối bằng dấu cộng, mũi tên, cuốn nhận (ngẫu nhiên thì dấu hỏi trên bìa)</summary>
        VisualElement Recipe(Game g, MtTrade t, int chosen)
        {
            var c = g.C; var rc = MtUi.El(); rc.style.flexShrink = 0; rc.style.alignItems = Align.Center;
            rc.style.flexDirection = d.Port ? FlexDirection.Column : FlexDirection.Row;
            var ins = Row(true); ins.style.flexGrow = d.Port ? 0 : 1; ins.style.flexShrink = 1; ins.style.minWidth = 0; ins.style.justifyContent = Justify.Center; ins.style.alignItems = Align.FlexStart;
            rc.Add(ins);
            void Plus() { var p = Lbl("+", d.FPlus, "#6d8a92", true); p.style.height = d.Ov; p.style.unityTextAlign = TextAnchor.MiddleCenter; p.style.marginLeft = p.style.marginRight = 2; ins.Add(p); }
            int n = 0;
            foreach (var (id, k) in t.Mats)
            {
                if (n++ > 0) Plus(); double h = g.MtGoods(id);
                ins.Add(MtUi.Ov(d, ItemArt.Goods(id, true), ItemLooks.Goods(id)?.Name ?? id, $"{Fmt.Num(h)}/{Fmt.Num(k)}", h < k));
            }
            if (t.Vang > 0)
            {
                if (n++ > 0) Plus(); double m = TrangBiBo.Money(t.Vang); bool bad = c.Money < m;
                var cell = MtUi.Cell(null, null, d.Ov); cell.style.backgroundColor = C("#1a1408"); cell.style.justifyContent = Justify.Center; cell.style.alignItems = Align.Center;
                var ml = MtUi.Txt(Emo.Coins(TwoLines(Economy.Money(m))), d.Small ? 12 : 13, "#ffd35a", true); ml.style.unityTextAlign = TextAnchor.MiddleCenter; cell.Add(ml);
                ins.Add(MtUi.Ov(d, null, MatTichTalk.MONEY, null, bad, cell));
            }
            if (t.InGrp != null)
            {
                if (n++ > 0) Plus(); bool bad = chosen < t.InN;
                ins.Add(MtUi.Ov(d, GrpTex(t.InGrp), Jx2Books.GrpName(t.InGrp), $"{chosen}/{t.InN}", bad));
            }
            var arrow = Lbl("›", d.FArrow, "#c9a24a", true); arrow.style.unityTextAlign = TextAnchor.MiddleCenter; arrow.style.flexShrink = 0;
            if (d.Port) { arrow.style.rotate = new Rotate(Angle.Degrees(90)); arrow.style.height = d.Arrow; arrow.style.marginTop = 2; arrow.style.marginBottom = 2; }
            else { arrow.style.height = d.Ov; arrow.style.marginLeft = arrow.style.marginRight = 10; }
            rc.Add(arrow);
            // Cuốn nhận
            string q = Col(t); bool rnd = t.OutGoods == null && !t.Own;
            var ra = MtUi.El(); ra.style.flexShrink = 0; ra.style.alignItems = Align.Center; if (d.RaW > 0) ra.style.width = d.RaW;
            var big = MtUi.Cell(OutTex(g, t, true), q, d.Ra, null, false, 13, 2); big.style.marginBottom = 6;
            if (rnd) { var qm = Lbl("?", Mathf.RoundToInt(d.Ra * 0.5f), "#ffffff", true); Abs(qm, 0, 0, 0, 0); qm.style.unityTextAlign = TextAnchor.MiddleCenter; qm.style.unityTextOutlineWidth = 1.5f; qm.style.unityTextOutlineColor = Color.black; big.Add(qm); }
            ra.Add(big);
            var od = t.OutGoods == null && t.Own ? g.MtOwnOut(t) : null;
            string name = t.OutGoods != null ? ItemLooks.Goods(t.OutGoods)?.Name : od != null ? od.Name : string.Format(MatTichTalk.OUT_ONE, Jx2Books.GrpName(t.OutGrp));
            var nl = MtUi.Txt(name, d.FRaName, q, true); nl.style.unityTextAlign = TextAnchor.UpperCenter; ra.Add(nl);
            string small;
            if (t.OutGoods != null) small = MatTichTalk.PER_PIECE;
            else if (rnd) small = MatTichTalk.OUT_RANDOM;
            else { var app = ChanVoData.AppOfRoute(ChanVoData.RouteOf(c.Branch)); small = app != null ? string.Format(MatTichTalk.OUT_OWN, app.Name) : MatTichTalk.OUT_OWN0; }
            var sl = MtUi.Txt(small, d.FRaSmall, MtUi.CAP); sl.style.unityTextAlign = TextAnchor.UpperCenter; ra.Add(sl);
            rc.Add(ra);
            return rc;
        }

        /// <summary>Lưới sách nộp: đầu lưới (nhóm sách, đã chọn x/y), ô sách chạm để chọn hay bỏ (tên một dòng, cấp, thành, yếu quyết vàng), cuộn trong ô</summary>
        VisualElement GiveGrid(Game g, MtTrade t, List<Book> cand, List<Book> sel)
        {
            var box = MtUi.El(); box.style.flexGrow = 1; box.style.flexShrink = 1; box.style.minHeight = 0;
            box.style.marginTop = d.Small ? 6 : 10; box.style.paddingTop = d.Small ? 5 : 8; box.style.borderTopWidth = 1; box.style.borderTopColor = C(MtUi.SUB);
            var h = Row(); h.style.justifyContent = Justify.SpaceBetween; h.style.marginBottom = 6; h.style.flexShrink = 0; box.Add(h);
            h.Add(MtUi.Txt(t.InGrp == "so" ? MatTichTalk.GIVE_SO : string.Format(MatTichTalk.GIVE_SAME, Jx2Books.GrpName(t.InGrp)), d.FDan, MtUi.DIM, false, false));
            var cnt = MtUi.Txt(string.Format(MatTichTalk.PICKED, sel.Count, t.InN), d.FDan, sel.Count >= t.InN ? MtUi.GOOD : MtUi.BAD, true, false); cnt.style.flexShrink = 0; cnt.style.marginLeft = 8; h.Add(cnt);
            if (cand.Count == 0) { box.Add(MtUi.Txt(MatTichTalk.GIVE_NONE, d.FGrid, Theme.TX4)); return box; }
            var sc = MtUi.Scroller(); box.Add(sc);
            var grid = Row(true); grid.style.justifyContent = Justify.SpaceBetween; sc.Add(grid);
            string tc = SkillsPanel.TierColor(t.InGrp);
            foreach (var b in cand)
            {
                var bd = Jx2Books.Book(b.N); bool on = sel.Contains(b); var bb = b; int jue = b.Jue?.Count ?? 0;
                var cell = MtUi.El(true); cell.style.flexDirection = FlexDirection.Row; cell.style.alignItems = Align.Center; cell.style.minHeight = d.Grid;
                cell.style.width = new Length(50 - 0.6f, LengthUnit.Percent); cell.style.marginBottom = d.GridGap;
                cell.style.paddingLeft = 5; cell.style.paddingRight = 8; cell.style.paddingTop = cell.style.paddingBottom = 3;
                cell.style.backgroundColor = on ? C("#c9953a", 0.14f) : C("#0d191d"); Border(cell, on ? "#c9953a" : MtUi.LINE, 1);
                cell.Add(MtUi.Cell(ItemArt.BookIcon(bd), tc, d.GridIcon));
                var col = MtUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; col.style.marginLeft = 8; cell.Add(col);
                col.Add(MtUi.Txt(bd?.Name ?? "Mật tịch", d.FGrid, on ? "#ffffff" : Theme.TX2, true, false));
                col.Add(MtUi.Txt(string.Format(MatTichTalk.BOOK_LINE, Fmt.Num(b.Lvl), Fmt.Num(b.Thanh)) + (jue > 0 ? string.Format(MatTichTalk.BOOK_JUE, jue) : ""), d.FGridSmall, jue > 0 ? "#ffd35a" : MtUi.DIM, false, false));
                // Nút tròn: viền xám khi chưa chọn, vàng có chấm khi đã chọn
                var tk = MtUi.El(); tk.style.width = tk.style.height = 22; tk.style.flexShrink = 0; Radius(tk, 11); Border(tk, on ? "#ffd35a" : MtUi.CELL_BD, 1, 1.5f);
                tk.style.justifyContent = Justify.Center; tk.style.alignItems = Align.Center;
                if (on) { var dt = MtUi.El(); dt.style.width = dt.style.height = 10; Radius(dt, 5); dt.style.backgroundColor = C("#ffd35a"); tk.Add(dt); }
                cell.Add(tk);
                cell.AddManipulator(new Clickable(() => Toggle(g, t, cand, bb)));
                grid.Add(cell);
            }
            return box;
        }

        /// <summary>Chân bảng: câu vừa nhận, lý do (đỏ), câu nhắc sách nộp, hay câu đủ điều kiện (xanh); ấn Đổi, hay hai ấn Mua 1, Mua 10</summary>
        VisualElement Foot(Game g, Entry e, List<double> pick, int chosen)
        {
            var t = e.T; var f = Row(); f.style.alignItems = Align.Center; f.style.flexShrink = 0; f.style.minHeight = d.Foot;
            f.style.borderTopWidth = 1; f.style.borderTopColor = C(MtUi.SUB); f.style.paddingLeft = d.Small ? 10 : 16; f.style.paddingRight = d.Small ? 6 : 10; f.style.paddingTop = 5; f.style.paddingBottom = 4;
            var l = MtUi.El(); l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.minWidth = 0; l.style.marginRight = 8; f.Add(l);
            string why = Reason(g, t, pick, chosen);
            var got = lastGot.Count > 0 && t.OutGoods == null ? Jx2Books.Book(lastGot[lastGot.Count - 1]) : null;
            if (got != null)
            {
                var r = Row(); r.style.alignItems = Align.Center; l.Add(r);
                var ic = MtUi.Cell(ItemArt.BookIcon(got), SkillsPanel.TierColor(got.Grp), 40); ic.style.marginRight = 8; r.Add(ic);
                var gl = MtUi.Txt(string.Format(MatTichTalk.GOT, got.Name), d.FFoot, MtUi.GOOD, true); gl.style.flexShrink = 1; r.Add(gl);
            }
            else if (why != null) l.Add(MtUi.Txt(why, d.FFoot, MtUi.BAD, true));
            else if (t.InGrp != null) l.Add(MtUi.Txt(MatTichTalk.GIVE_NOTE, d.FFoot, MtUi.DIM));
            else l.Add(MtUi.Txt(t.OutGoods != null ? string.Format(MatTichTalk.BUY_CAN, Fmt.Num(CanBuy(g, t))) : MatTichTalk.READY, d.FFoot, MtUi.GOOD, true));
            string id = t.Id;
            if (t.OutGoods != null)
            {
                f.Add(MtUi.Seal(d, "mua", MatTichTalk.BTN_BUY1, () => Do(g, id), why == null));
                if (e.T10 != null) { string id10 = e.T10.Id; f.Add(MtUi.Seal(d, "mo_het", MatTichTalk.BTN_BUY10, () => Do(g, id10), g.MtTradeWhy(id10) == null)); }
            }
            else f.Add(MtUi.Seal(d, "doi", MatTichTalk.BTN_TRADE, () => Do(g, id), why == null));
            return f;
        }
    }
}
