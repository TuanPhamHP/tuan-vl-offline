using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Tụ khí và chuỗi liên chiêu của Võ Tông trên HUD (docs/thiet-ke/giao-dien/vo-tong.md mục 3): thanh tràng hạt trên cụm chiêu,
    /// chip số ô trên nút, nhãn tầng chuỗi (Khởi, Nối, Xả, Kết), vành đếm ngược cửa sổ nối chiêu, trạng thái Chưa tới tầng, Thiếu ô,
    /// Đang bật (La Hán Trận), Đang vận (Thất Bảo). Chỉ hiện khi nhánh đang theo dùng tụ khí. Chỉ đọc state của Game.
    /// </summary>
    public sealed partial class Hud
    {
        static readonly Color QI_LIT = Iso.Hex("#ff9b3a"), QI_CORE = Iso.Hex("#ffd27a"), QI_HOT = Iso.Hex("#fffbe8"), QI_RIM = Iso.Hex("#ffe3a0");
        static readonly Color QI_EMPTY = Iso.Hex("#2a1a12"), QI_EMPTY_RIM = Iso.Hex("#8a6428"), QI_RED = Iso.Hex("#ff5a4a"), QI_RING = Iso.Hex("#ffc75a");
        static readonly string[] STAGE = { null, "Khởi", "Nối", "Xả", "Kết" };

        /// <summary>Hình vẽ bằng Painter2D dùng chung: chuỗi hạt ngang, chip hạt trên nút, vành đếm ngược, vòng chấm đang vận</summary>
        sealed class QiArt : VisualElement
        {
            public enum Mode { Beads, Pips, Ring, Dots }
            readonly Mode mode; int max = -1, have = -1; float frac = -1; bool red;
            public QiArt(Mode m) { mode = m; pickingMode = PickingMode.Ignore; generateVisualContent += Draw; }
            /// <summary>Số hạt tối đa, số hạt đang có, độ sáng của hạt kế tiếp (0 tới 1, đang vận), báo đỏ</summary>
            public void Set(int max, int have, float frac = 0, bool red = false)
            {
                frac = Mathf.Round(Mathf.Clamp01(frac) * 60) / 60;
                if (max == this.max && have == this.have && frac == this.frac && red == this.red) return;
                this.max = max; this.have = have; this.frac = frac; this.red = red; MarkDirtyRepaint();
            }
            static void Disc(Painter2D p, Vector2 c, float r, Color col) { p.fillColor = col; p.BeginPath(); p.Arc(c, r, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Fill(); }
            static void Circle(Painter2D p, Vector2 c, float r, Color col, float w) { p.strokeColor = col; p.lineWidth = w; p.BeginPath(); p.Arc(c, r, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Stroke(); }
            static Color A(Color c, float a) => new Color(c.r, c.g, c.b, c.a * a);
            /// <summary>Một hạt: lit từ 0 (trống) tới 1 (sáng đủ)</summary>
            static void Bead(Painter2D p, Vector2 c, float r, float lit, bool red)
            {
                if (lit <= 0.01f) { Disc(p, c, r, QI_EMPTY); Circle(p, c, r * 0.92f, red ? QI_RED : QI_EMPTY_RIM, Mathf.Max(1, r * 0.16f)); return; }
                Disc(p, c, r * 1.45f, A(QI_LIT, 0.28f * lit));
                Disc(p, c, r, Color.Lerp(QI_EMPTY, QI_LIT, lit)); Disc(p, c + new Vector2(-r * 0.12f, -r * 0.12f), r * 0.68f, Color.Lerp(QI_EMPTY, QI_CORE, lit));
                Disc(p, c + new Vector2(-r * 0.28f, -r * 0.3f), r * 0.3f, A(QI_HOT, lit));
                Circle(p, c, r * 0.94f, A(QI_RIM, 0.5f + 0.5f * lit), Mathf.Max(1, r * 0.12f));
            }
            void Draw(MeshGenerationContext mgc)
            {
                var rc = contentRect; float W = rc.width, H = rc.height; if (float.IsNaN(W) || W < 3 || H < 3) return;
                var p = mgc.painter2D; p.lineCap = LineCap.Round;
                switch (mode)
                {
                    case Mode.Beads:
                        {
                            if (max <= 0) return; float step = W / max, r = Mathf.Min(H * 0.5f, step * 0.5f) * (max > 10 ? 0.86f : 0.8f), y = H / 2;
                            // Dây xâu chạy qua tâm các hạt
                            p.strokeColor = red ? QI_RED : Iso.Hex("#e3b65a", 0.85f); p.lineWidth = Mathf.Max(1.5f, H * 0.07f);
                            p.BeginPath(); p.MoveTo(new Vector2(step * 0.5f, y)); p.LineTo(new Vector2(W - step * 0.5f, y)); p.Stroke();
                            for (int i = 0; i < max; i++) Bead(p, new Vector2(step * (i + 0.5f), y), r, i < have ? 1 : i == have ? frac : 0, red);
                            return;
                        }
                    case Mode.Pips:
                        {
                            // Chip số ô chiêu tốn: hạt đủ thì cam, hạt thiếu là vòng rỗng đỏ
                            if (max <= 0) return; float r = H * 0.5f, step = W / max;
                            for (int i = 0; i < max; i++)
                            {
                                var c = new Vector2(step * (i + 0.5f), H / 2);
                                if (i < have) { Disc(p, c, r * 0.78f, QI_LIT); Disc(p, c + new Vector2(-r * 0.15f, -r * 0.15f), r * 0.38f, QI_CORE); }
                                else { Disc(p, c, r * 0.78f, QI_EMPTY); Circle(p, c, r * 0.66f, QI_RED, Mathf.Max(1, r * 0.26f)); }
                            }
                            return;
                        }
                    case Mode.Ring:
                        {
                            // Vành đếm ngược: rút theo chiều kim đồng hồ từ 12 giờ
                            if (frac <= 0) return; float s = Mathf.Min(W, H), w = Mathf.Max(3, s * 0.065f); var c = new Vector2(W / 2, H / 2);
                            p.strokeColor = A(QI_LIT, 0.35f); p.lineWidth = w * 2.2f;
                            p.BeginPath(); p.Arc(c, s / 2 - w, Angle.Degrees(-90), Angle.Degrees(-90 + 360 * frac)); p.Stroke();
                            p.strokeColor = QI_RING; p.lineWidth = w;
                            p.BeginPath(); p.Arc(c, s / 2 - w, Angle.Degrees(-90), Angle.Degrees(-90 + 360 * frac)); p.Stroke();
                            return;
                        }
                    case Mode.Dots:
                        {
                            // Đang vận công: các chấm quanh nút sáng dần theo số ô
                            if (max <= 0) return; float s = Mathf.Min(W, H), r = s * 0.045f; var c = new Vector2(W / 2, H / 2);
                            for (int i = 0; i < max; i++)
                            {
                                float a = (-90 + 360f * i / max) * Mathf.Deg2Rad; var q = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (s / 2 - r * 1.6f);
                                Bead(p, q, r, i < have ? 1 : i == have ? frac : 0, false);
                            }
                            return;
                        }
                }
            }
        }

        /// <summary>Phần phủ thêm của một nút chiêu Võ Tông</summary>
        sealed class QiBtn
        {
            public QiArt Ring, Pips, Dots; public Label Stage, Left, On; public VisualElement Tran;
            public string Look, Id; public float Shake; public int LastSec = -1; public float Size;
        }

        VisualElement qiBar; QiArt qiBeads; Label qiName, qiNum, qiFull;
        float qiAlert, qiSpin; bool qiShown; string qiNumTxt;
        static Texture2D qiTranTex; static bool qiTranTried;

        void BuildQi()
        {
            qiBar = El(); qiBar.style.position = Position.Absolute; qiBar.style.flexDirection = FlexDirection.Row; qiBar.style.alignItems = Align.Center;
            qiBar.style.backgroundColor = C("#140c08", 0.78f); qiBar.style.display = DisplayStyle.None;
            qiName = Lbl("Tụ khí", 14, "#f2c46a", true); qiName.style.unityTextOutlineColor = Color.black; qiName.style.unityTextOutlineWidth = 0.15f; qiBar.Add(qiName);
            qiBeads = new QiArt(QiArt.Mode.Beads); qiBar.Add(qiBeads);
            qiNum = Lbl("", 14, "#ffd75a", true); qiNum.style.unityTextOutlineColor = Color.black; qiNum.style.unityTextOutlineWidth = 0.15f; qiBar.Add(qiNum);
            qiFull = Lbl("Đầy", 11, "#1a0e06", true); qiFull.style.backgroundColor = C("#ffd75a"); qiFull.style.display = DisplayStyle.None; qiBar.Add(qiFull);
            cluster.Add(qiBar);
        }

        /// <summary>Thanh tụ khí cao bao nhiêu (đơn vị HUD) với cỡ nút f; Layout dùng để đẩy vòng nút Auto, Khóa ra nhường chỗ</summary>
        static float QiBarH(float f) => 0.44f * f;

        /// <summary>Đặt thanh tụ khí ngay trên cung chiêu ngoài: đáy thanh cách đáy cụm bottom, mép phải cách mép phải cụm right</summary>
        void LayoutQi(float f, float right, float bottom, int max)
        {
            if (qiBar == null) BuildQi();
            float h = QiBarH(f), bead = (max > 10 ? 0.25f : 0.31f) * f;
            Abs(qiBar, null, null, right, bottom); qiBar.style.height = h; Round(qiBar, h / 2);
            qiBar.style.paddingLeft = qiBar.style.paddingRight = h * 0.45f;
            int fs = Mathf.RoundToInt(Mathf.Max(12, h * 0.52f));
            qiName.style.fontSize = fs; qiNum.style.fontSize = fs; qiName.style.marginRight = h * 0.2f; qiNum.style.marginLeft = h * 0.2f;
            Size(qiBeads, bead * Mathf.Max(1, max), h * 0.72f);
            qiFull.style.fontSize = Mathf.RoundToInt(fs * 0.78f); qiFull.style.marginLeft = h * 0.2f; qiFull.style.paddingLeft = qiFull.style.paddingRight = h * 0.2f; Round(qiFull, h * 0.2f);
        }

        /// <summary>Người chơi bấm chiêu mà thiếu ô hoặc chưa tới tầng: thanh tụ khí chớp đỏ (thiếu ô), nút lắc ngang 0,2 giây</summary>
        public void QiDeny(string id, bool lack)
        {
            if (lack) qiAlert = 0.3f;
            foreach (var s in sk) if (s.Id == id && s.Qi != null) s.Qi.Shake = 0.2f;
        }

        static string StageOf(SkillDef d) { int c = d?.Chain is double v ? (int)v : 0; return c >= 1 && c < STAGE.Length ? STAGE[c] : null; }

        QiBtn MakeQi(SkillBtn b)
        {
            var q = new QiBtn();
            q.Tran = El(); q.Tran.style.position = Position.Absolute; q.Tran.style.display = DisplayStyle.None; q.Tran.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            if (!qiTranTried) { qiTranTried = true; qiTranTex = Resources.Load<Texture2D>("Fx/VoTong/vong_tran"); }
            if (qiTranTex != null) { q.Tran.style.backgroundImage = new StyleBackground(qiTranTex); q.Tran.style.unityBackgroundImageTintColor = C("#f2c46a"); }
            b.El.Insert(0, q.Tran);
            q.Ring = new QiArt(QiArt.Mode.Ring); q.Ring.style.position = Position.Absolute; b.El.Add(q.Ring);
            q.Dots = new QiArt(QiArt.Mode.Dots); q.Dots.style.position = Position.Absolute; b.El.Add(q.Dots);
            q.Pips = new QiArt(QiArt.Mode.Pips); q.Pips.style.position = Position.Absolute; q.Pips.style.backgroundColor = C("#140c08", 0.9f); b.El.Add(q.Pips);
            Label chip(string t, string fg, string bg)
            {
                var l = Lbl(t, 11, fg, true); l.style.position = Position.Absolute; l.style.backgroundColor = C(bg, 0.94f); l.pickingMode = PickingMode.Ignore;
                l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.NoWrap; b.El.Add(l); return l;
            }
            q.Stage = chip("", "#ffe9b8", "#2a1a0c"); q.On = chip("Bật", "#eafff0", "#1f7a3a");
            q.Left = Lbl("", 13, "#ffd75a", true); q.Left.style.position = Position.Absolute; q.Left.pickingMode = PickingMode.Ignore;
            q.Left.style.unityTextOutlineColor = Color.black; q.Left.style.unityTextOutlineWidth = 0.25f; q.Left.style.whiteSpace = WhiteSpace.NoWrap; b.El.Add(q.Left);
            return q;
        }

        /// <summary>Đặt cỡ phần phủ theo đường kính nút d</summary>
        static void SizeQi(QiBtn q, SkillDef def, float d)
        {
            if (q.Size == d) return; q.Size = d;
            float ro = d * 0.13f; Abs(q.Ring, -ro, -ro, -ro, -ro);
            float po = d * 0.2f; Abs(q.Dots, -po, -po, -po, -po); Abs(q.Tran, -po, -po, -po, -po);
            int cost = def?.Qi is double v ? (int)v : 0; float ph = d * 0.17f, pw = ph * Mathf.Max(1, cost) * 1.05f;
            Abs(q.Pips, -d * 0.04f, -d * 0.06f); Size(q.Pips, pw, ph); Round(q.Pips, ph / 2);
            int fs = Mathf.RoundToInt(Mathf.Max(10, d * 0.19f));
            q.Stage.style.fontSize = fs; Abs(q.Stage, -d * 0.08f, null, null, -d * 0.04f); q.Stage.style.paddingLeft = q.Stage.style.paddingRight = d * 0.07f; Round(q.Stage, d * 0.06f);
            q.On.style.fontSize = fs; Abs(q.On, null, -d * 0.1f, -d * 0.1f); q.On.style.paddingLeft = q.On.style.paddingRight = d * 0.07f; Round(q.On, d * 0.06f);
            q.Left.style.fontSize = Mathf.RoundToInt(Mathf.Max(11, d * 0.24f)); Abs(q.Left, null, -d * 0.2f, -d * 0.12f);
        }

        static void Show(VisualElement e, bool on) { var v = on ? DisplayStyle.Flex : DisplayStyle.None; if (e.style.display != v) e.style.display = v; }

        /// <summary>Mỗi khung: thanh tụ khí và phần phủ của từng nút chiêu Võ Tông</summary>
        void QiFrame(Game g, float dt)
        {
            bool on = g.UsesQi;
            if (on != qiShown) { qiShown = on; if (qiBar == null && on) BuildQi(); if (qiBar != null) Show(qiBar, on); Layout(); }
            if (!on) { foreach (var s in sk) if (s.Qi != null) HideQi(s); return; }
            var p = g.Player; int max = (int)g.QiMax, have = (int)g.Qi;
            if (max != qiMaxLaid) { qiMaxLaid = max; Layout(); }
            // Đang vận: hạt kế tiếp sáng dần tới mốc +1 ô
            float grow = g.Gathering && p.State == "cast" && p.CastDur > 0 ? Mathf.Clamp01((float)(p.StateT / (p.CastDur * 0.6))) : 0;
            if (qiAlert > 0) qiAlert -= dt;
            qiBeads.Set(max, have, grow, qiAlert > 0);
            string nt = have + "/" + max; if (nt != qiNumTxt) { qiNumTxt = nt; qiNum.text = nt; }
            var col = qiAlert > 0 ? QI_RED : (Color)Iso.Hex("#ffd75a"); if (qiNum.style.color != col) { qiNum.style.color = col; qiName.style.color = qiAlert > 0 ? QI_RED : (Color)Iso.Hex("#f2c46a"); }
            Show(qiFull, max > 0 && have >= max);
            qiSpin = (qiSpin + dt * 60) % 360;
            bool tran = false; foreach (var b in p.Buffs) if (b.Id == "vt_lahantran") { tran = true; break; }
            foreach (var s in sk)
            {
                var d = s.Id == null ? null : Skills.SKILL[s.Id];
                if (d == null || !(d.Qi.HasValue || d.Chain.HasValue || d.Gather || d.Toggle)) { if (s.Qi != null) HideQi(s); continue; }
                var q = s.Qi ?? (s.Qi = MakeQi(s));
                if (q.Id != s.Id) { q.Id = s.Id; q.Size = 0; q.Look = null; }
                float dia = s.El.resolvedStyle.width; if (!float.IsNaN(dia) && dia > 4) SizeQi(q, d, dia);
                int cost = d.Qi is double cv ? (int)cv : 0;
                Show(q.Pips, cost > 0); if (cost > 0) q.Pips.Set(cost, Math.Min(cost, have));
                string stage = StageOf(d); if (stage != null && q.Stage.text != stage) q.Stage.text = stage; Show(q.Stage, stage != null);
                // Trạng thái: đang chờ nối (vành cam), chưa tới tầng (xám tối), thiếu ô (xám ấm), còn lại như nút thường
                bool chain = d.Chain is double ct && ct >= 2, open = chain && g.ChainOpen(d), cd = g.Cds[s.Id] > 0;
                string look = chain && !open ? "tier" : cost > have ? "qi" : open && !cd ? "wait" : "ok";
                if (look != q.Look)
                {
                    q.Look = look;
                    s.El.style.unityBackgroundImageTintColor = look == "tier" ? new Color(0.45f, 0.45f, 0.47f) : look == "qi" ? new Color(0.74f, 0.66f, 0.58f) : Color.white;
                    s.Frame.style.unityBackgroundImageTintColor = look == "tier" ? new Color(0.6f, 0.6f, 0.6f) : look == "wait" ? (Color)Iso.Hex("#ffb060") : Color.white;
                    q.Stage.style.color = look == "tier" ? C("#9a9a9a") : C("#ffe9b8");
                }
                bool wait = look == "wait";
                double left = wait ? g.ChainLeft(d) : 0, span = g.ChainSpan(d);
                q.Ring.Set(1, 0, wait && span > 0 ? (float)Math.Min(1, left / span) : 0); Show(q.Ring, wait);
                Show(q.Left, wait);
                if (wait) { int ds = (int)Math.Ceiling(Math.Min(left, span) * 10); if (ds != q.LastSec) { q.LastSec = ds; q.Left.text = (ds / 10) + "," + (ds % 10); } }
                bool lit = d.Toggle && tran; Show(q.On, lit); Show(q.Tran, lit);
                if (lit) q.Tran.style.rotate = new Rotate(Angle.Degrees(qiSpin));
                bool vand = d.Gather && g.Gathering; Show(q.Dots, vand); if (vand) q.Dots.Set(max, have, grow);
                if (q.Shake > 0)
                {
                    q.Shake -= dt; float x = q.Shake > 0 ? Mathf.Sin(q.Shake * 80) * dia * 0.06f : 0;
                    s.El.style.translate = new Translate(x, 0);
                }
            }
        }
        int qiMaxLaid = -1;

        void HideQi(SkillBtn s)
        {
            var q = s.Qi; if (q.Look == "off") return; q.Look = "off";
            Show(q.Ring, false); Show(q.Pips, false); Show(q.Dots, false); Show(q.Stage, false); Show(q.Left, false); Show(q.On, false); Show(q.Tran, false);
            s.El.style.unityBackgroundImageTintColor = Color.white; s.Frame.style.unityBackgroundImageTintColor = Color.white; s.El.style.translate = new Translate(0, 0);
        }
    }
}
