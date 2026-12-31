using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màn mở túi (docs/thiet-ke/giao-dien/diem-va-tui.md mục 7.4), phủ kín giao diện. Mở một túi: ba nhịp (túi rung có quầng màu túi,
    /// túi bung chớp sáng, món bay ra giữa với quầng màu của món), dưới là tên món, dòng phụ, nút "Nhận" và "Mở tiếp (n)". Hiệu ứng tăng
    /// theo phẩm chất món, dựng bằng code: Hiếm thêm vòng tia xoay chậm, Cực phẩm thêm hạt sáng, Thần binh tia xoay nhanh, hạt vàng rơi
    /// và rung nhẹ. "Mở hết": lưới kết quả, ô lật lần lượt cách nhau FLIP giây, nút "Nhận hết". Chạm bất kỳ đâu để bỏ qua hoạt cảnh.
    /// Món đã vào hành trang ngay khi gọi Game.OpenPouch; màn này chỉ trình diễn, đóng lúc nào cũng không mất gì.
    /// </summary>
    public sealed class PouchOpen
    {
        const float SHAKE = 0.4f, BURST = 0.2f, POP = 0.25f, FLIP = 0.15f, STAGE = 240, ART = 190, CELL = 64;

        readonly Game g; readonly string pouch; readonly VisualElement root, box, stage, fx, flash, artBox, info, btns, grid;
        readonly Image glow; readonly Label name, sub;
        readonly int pouchQ;
        string got; int gotQ; List<string> all; float t; bool shown;
        readonly List<VisualElement> cells = new List<VisualElement>();
        IVisualElementScheduledItem tick; float last;

        public static void Show(VisualElement anchor, Game g, string pouchId, bool openAll)
        {
            var tree = anchor?.panel?.visualTree; if (tree == null) return;
            CloseCurrent();
            var po = new PouchOpen(g, pouchId, tree); current = po;
            if (openAll) po.OpenAll(); else po.OpenOne();
        }

        PouchOpen(Game g, string pouchId, VisualElement tree)
        {
            this.g = g; pouch = pouchId; pouchQ = Pouches.POUCH[pouchId].Quality;
            root = new VisualElement(); root.style.position = Position.Absolute; root.style.left = root.style.top = root.style.right = root.style.bottom = 0;
            root.style.backgroundColor = new Color(0.01f, 0.03f, 0.04f, 0.96f); root.style.alignItems = Align.Center; root.style.justifyContent = Justify.Center;
            root.RegisterCallback<ClickEvent>(_ => Skip());
            Ui.UseBody(root);
            // Nội dung dựng ở cỡ cố định rồi phóng theo chiều cao màn hình: điện thoại ngang chỉ cao chừng 390 điểm ảnh CSS nhưng cần chữ, nút to
            box = GearUi.El(); box.style.alignItems = Align.Center; box.style.flexShrink = 0; root.Add(box);
            root.RegisterCallback<GeometryChangedEvent>(e => { rootH = e.newRect.height; Fit(); });

            stage = GearUi.El(); stage.style.width = stage.style.height = STAGE; stage.style.flexShrink = 0;
            fx = GearUi.El(); Ui.Abs(fx, 0, 0, 0, 0); fx.generateVisualContent += Paint; stage.Add(fx);
            glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; glow.style.position = Position.Absolute;
            glow.style.left = glow.style.top = glow.style.right = glow.style.bottom = 0; stage.Add(glow);
            artBox = GearUi.El(); artBox.style.position = Position.Absolute; artBox.style.width = artBox.style.height = ART; artBox.style.left = artBox.style.top = (STAGE - ART) / 2; stage.Add(artBox);
            flash = GearUi.El(); Ui.Abs(flash, 0, 0, 0, 0); flash.style.backgroundImage = new StyleBackground(ItemArt.Glow); flash.style.opacity = 0; stage.Add(flash);
            box.Add(stage);

            grid = Ui.Row(true); grid.style.justifyContent = Justify.Center; grid.style.maxWidth = (CELL + 8) * 8; grid.style.flexShrink = 1; box.Add(grid);

            info = GearUi.El(); info.style.alignItems = Align.Center; info.style.marginTop = 6; info.style.maxWidth = 520;
            name = Ui.Lbl("", 22, Theme.TX1, true); name.style.unityTextAlign = TextAnchor.MiddleCenter; info.Add(name);
            sub = Ui.Lbl("", 13, Theme.TX2); sub.style.unityTextAlign = TextAnchor.MiddleCenter; sub.style.whiteSpace = WhiteSpace.Normal; sub.style.marginTop = 2; info.Add(sub);
            box.Add(info);
            btns = Ui.Row(); btns.style.marginTop = 14; btns.style.justifyContent = Justify.Center; box.Add(btns);
            tree.Add(root);
            last = Time.unscaledTime;
            tick = root.schedule.Execute(Step).Every(16);
        }

        static PouchOpen current;
        /// <summary>Đóng màn mở túi đang hiện (nếu có)</summary>
        public static void CloseCurrent() { current?.Close(); }
        float rootH;
        /// <summary>Đặt độ phóng của nội dung; lưới "Mở hết" nhiều hàng thì thu lại cho vừa chiều cao màn hình</summary>
        void Fit()
        {
            if (rootH <= 0) return;
            float k = Quality.Touch ? Mathf.Clamp(rootH / 440, 1, 3.2f) : Mathf.Clamp(rootH / 760, 1, 1.6f);
            if (all != null) { float need = Mathf.Ceil(all.Count / 8f) * (CELL + 8) + 120; k = Mathf.Min(k, rootH * 0.94f / need); }
            box.style.scale = new Scale(new Vector3(k, k, 1));
        }

        void Close() { tick?.Pause(); root.RemoveFromHierarchy(); if (current == this) current = null; }

        Button Act(string text, Action fn, string bg)
        {
            var b = Ui.Btn(text, fn, bg, 15); b.style.minWidth = 120; b.style.height = 42; b.style.marginLeft = b.style.marginRight = 6;
            // Nút tự xử lý, không để lần chạm lọt xuống nền thành "bỏ qua hoạt cảnh"
            b.RegisterCallback<ClickEvent>(e => e.StopPropagation());
            return b;
        }

        /* ---------------- Mở một túi ---------------- */

        void OpenOne()
        {
            got = g.OpenPouch(pouch); if (got == null) { Close(); return; }
            gotQ = ItemLooks.Goods(got).Quality; all = null; t = 0; shown = false;
            grid.style.display = DisplayStyle.None; stage.style.display = DisplayStyle.Flex;
            SetArt(pouch); glow.tintColor = Theme.QCol(pouchQ, 0.55f);
            info.style.visibility = Visibility.Hidden; btns.Clear(); Fit();
        }

        void SetArt(string id)
        {
            artBox.Clear(); var a = GearUi.GoodsArt(id, false, 0); if (a != null) artBox.Add(a);
        }

        /// <summary>Nhịp ba: đổi tranh sang món nhận được, hiện tên, dòng phụ và nút</summary>
        void Reveal()
        {
            shown = true; var d = ItemLooks.Goods(got);
            SetArt(got); glow.tintColor = Theme.QCol(gotQ, 0.6f);
            name.text = d.Name; name.style.color = Theme.QCol(gotQ);
            sub.text = Items.Q_NAME[Mathf.Clamp(gotQ, 0, Items.Q_NAME.Length - 1)] + " · " + Shops.UseLine(got, false);
            info.style.visibility = Visibility.Visible;
            btns.Clear(); btns.Add(Act("Nhận", Close, "#2d3a22"));
            double left = g.PouchHave(pouch);
            if (left >= 1) btns.Add(Act($"Mở tiếp ({Fmt.Num(left)})", OpenOne, "#3a3222"));
        }

        /* ---------------- Mở hết ---------------- */

        void OpenAll()
        {
            all = g.OpenPouchAll(pouch); if (all.Count == 0) { Close(); return; }
            t = 0; stage.style.display = DisplayStyle.None; grid.style.display = DisplayStyle.Flex; grid.Clear(); cells.Clear();
            foreach (var id in all)
            {
                int q = ItemLooks.Goods(id).Quality;
                var c = GearUi.El(); c.style.width = c.style.height = CELL; c.style.marginLeft = c.style.marginRight = 4; c.style.marginBottom = 8;
                c.style.backgroundColor = Theme.Mix(Theme.BG2, Theme.QHex(q), 0.14f); GearUi.Bd(c, Theme.QCol(q, 0.8f)); Ui.Radius(c, 3);
                // Món Cực phẩm trở lên có quầng
                if (q >= 3) { var gl = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.QCol(q, 0.7f), pickingMode = PickingMode.Ignore }; Ui.Abs(gl, -10, -10, -10, -10); c.Add(gl); }
                var a = GearUi.GoodsArt(id, true, 3); if (a != null) c.Add(a);
                c.style.scale = new Scale(new Vector3(0, 1, 1)); c.style.opacity = 0;
                grid.Add(c); cells.Add(c);
            }
            Fit();
            name.text = $"Mở {Fmt.Num(all.Count)} túi"; name.style.color = Theme.Col(Theme.TX1);
            sub.text = ""; info.style.visibility = Visibility.Visible;
            btns.Clear(); btns.Add(Act("Nhận hết", Close, "#2d3a22"));
            double left = g.PouchHave(pouch);
            if (left >= 1) btns.Add(Act($"Mở tiếp ({Fmt.Num(left)})", OpenAll, "#3a3222"));
        }

        /* ---------------- Hoạt cảnh ---------------- */

        void Skip()
        {
            if (all != null) { if (t < all.Count * FLIP + FLIP) t = all.Count * FLIP + FLIP; return; }
            if (!shown) t = SHAKE + BURST;
        }

        void Step()
        {
            float now = Time.unscaledTime, dt = Mathf.Min(0.1f, now - last); last = now; t += dt;
            if (all != null)
            {
                for (int i = 0; i < cells.Count; i++)
                {
                    float k = Mathf.Clamp01((t - i * FLIP) / FLIP);
                    cells[i].style.scale = new Scale(new Vector3(k, 1, 1)); cells[i].style.opacity = k > 0 ? 1 : 0;
                }
                return;
            }
            if (t < SHAKE)
            {
                // Nhịp một: túi rung, mạnh dần
                float a = t / SHAKE, x = Mathf.Sin(t * 70) * (2 + 5 * a);
                artBox.style.translate = new Translate(x, 0); artBox.style.rotate = new Rotate(Mathf.Sin(t * 55) * 4 * a);
                artBox.style.scale = new Scale(Vector3.one); flash.style.opacity = 0;
            }
            else if (t < SHAKE + BURST)
            {
                // Nhịp hai: túi phồng lên rồi tan trong chớp sáng
                float a = (t - SHAKE) / BURST;
                artBox.style.translate = new Translate(0, 0); artBox.style.rotate = new Rotate(0);
                artBox.style.scale = new Scale(Vector3.one * (1 + 0.3f * a)); artBox.style.opacity = 1 - a; flash.style.opacity = a;
            }
            else
            {
                if (!shown) Reveal();
                float a = Mathf.Clamp01((t - SHAKE - BURST) / POP), e = 1 - (1 - a) * (1 - a);
                artBox.style.opacity = 1; artBox.style.rotate = new Rotate(0); artBox.style.scale = new Scale(Vector3.one * (0.6f + 0.4f * e));
                flash.style.opacity = 1 - a;
                // Thần binh: rung nhẹ lúc món vừa hiện
                float sh = gotQ >= 4 && a < 1 ? (1 - a) * 5 : 0;
                artBox.style.translate = new Translate(Mathf.Sin(t * 90) * sh, Mathf.Cos(t * 77) * sh);
            }
            fx.MarkDirtyRepaint();
        }

        /// <summary>Vòng tia và hạt quanh món, theo phẩm chất của món (chỉ sau khi món hiện)</summary>
        void Paint(MeshGenerationContext ctx)
        {
            if (!shown || gotQ < 2) return;
            var p = ctx.painter2D; float c = STAGE / 2, life = t - SHAKE - BURST, fade = Mathf.Clamp01(life / POP);
            Color col = Theme.QCol(gotQ);
            // Vòng tia: Hiếm, Cực phẩm xoay chậm; Thần binh nhiều tia hơn và xoay nhanh
            int rays = gotQ >= 4 ? 20 : 12; float spin = life * (gotQ >= 4 ? 1.1f : 0.3f), r0 = ART * 0.3f, r1 = STAGE * 0.5f;
            p.fillColor = new Color(col.r, col.g, col.b, 0.2f * fade);
            for (int i = 0; i < rays; i++)
            {
                float a = spin + i * Mathf.PI * 2 / rays, w = Mathf.PI / rays * 0.42f;
                p.BeginPath();
                p.MoveTo(new Vector2(c + Mathf.Cos(a) * r0, c + Mathf.Sin(a) * r0));
                p.LineTo(new Vector2(c + Mathf.Cos(a - w) * r1, c + Mathf.Sin(a - w) * r1));
                p.LineTo(new Vector2(c + Mathf.Cos(a + w) * r1, c + Mathf.Sin(a + w) * r1));
                p.ClosePath(); p.Fill();
            }
            if (gotQ < 3) return;
            // Hạt sáng lấp lánh quanh món
            for (int i = 0; i < 16; i++)
            {
                float ph = i * 2.399f, a = ph + life * 0.5f, rr = ART * (0.36f + 0.14f * Mathf.Sin(ph * 3 + life * 1.3f));
                float tw = 0.5f + 0.5f * Mathf.Sin(life * 5 + ph * 2);
                p.fillColor = new Color(1, 0.96f, 0.8f, 0.85f * tw * fade);
                p.BeginPath(); p.Arc(new Vector2(c + Mathf.Cos(a) * rr, c + Mathf.Sin(a) * rr), 1.5f + 1.5f * tw, 0, 360); p.Fill();
            }
            if (gotQ < 4) return;
            // Thần binh: hạt vàng rơi qua khung
            for (int i = 0; i < 22; i++)
            {
                float ph = i * 1.618f, x = (ph * 97 % STAGE), sp = 60 + (i * 37 % 50), y = (life * sp + ph * 53) % STAGE;
                float k = 1 - Mathf.Abs(y / STAGE - 0.5f) * 2;
                p.fillColor = new Color(1, 0.84f, 0.35f, 0.9f * k * fade);
                p.BeginPath(); p.Arc(new Vector2(x, y), 2, 0, 360); p.Fill();
            }
        }
    }
}
