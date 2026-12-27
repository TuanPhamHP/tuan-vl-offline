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
    /// Thử áo trên chân dung (docs/thiet-ke/thoi-trang.md mục 15, vòng T8, 15.7; client: "Nhấn chọn thử áo" ở trang Bán, VNG "nhấp chuột trái
    /// vào ngoại trang trong tủ áo để mặc thử"): chọn một hàng ở bất cứ thẻ nào thì chân dung 3D (Portrait3D của bảng Nhân vật) mặc các món đó
    /// vào ô của chúng (một món, cả bộ của hộp, túi), các ô khác giữ như đang mặc, hoặc ngồi trên thú cưỡi đang xem; kéo ngang để xoay.
    /// Chỉ là hình (Portrait3D.TryLook, TryMount), không đổi đồ, ngựa đang dùng
    /// </summary>
    public sealed partial class TuAoPanel
    {
        Portrait3D Pv => App != null && App.View != null ? App.View.Portrait : null;
        /// <summary>DevShot: món chọn sẵn ở lần vẽ kế (soi thử áo)</summary>
        public static string DevSel;
        /// <summary>Mẫu đang thử; null là không thử (tắt máy quay chân dung)</summary>
        string tryT;

        /// <summary>
        /// Khung chân dung mặc thử: các mẫu tpls đặt vào ô của chúng (null là giữ đồ đang mặc), mount là id thú cưỡi thử (null là đứng), title
        /// ghi ở góc; under (danh sách món của bộ) xếp dưới khung trong cùng cột
        /// </summary>
        VisualElement TryOn(Game g, IList<ItemTpl> tpls, string mount, string title, VisualElement under = null)
        {
            var c = g.C; var pv = Pv;
            var col = new VisualElement(); col.style.width = TRY_W; col.style.flexShrink = 0; col.style.marginRight = 10;
            var f = new VisualElement(); f.style.width = TRY_W; f.style.height = TRY_H; f.style.flexShrink = 0;
            GearUi.Bg(f, Theme.BG1, 0.9f); GearUi.Bd(f, Theme.Col(Theme.LINE)); Radius(f, 3); f.style.overflow = Overflow.Hidden;
            // Nền như chân dung bảng Nhân vật: quầng màu phái và vòng sáng dưới chân nằm sau ảnh trong suốt (bản T14 tô đặc nền máy quay khi thử
            // trang sức đeo hông nên che mất hai lớp này; chủ dự án 27/12/2026)
            var tone = Theme.Cur;
            var glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.Col(tone.Ac2, 0.12f + tone.Aura * 0.45f), pickingMode = PickingMode.Ignore };
            Abs(glow); glow.style.left = glow.style.right = Length.Percent(8); glow.style.top = Length.Percent(12); glow.style.bottom = Length.Percent(6);
            f.Add(glow);
            // Vòng sáng nhích lên dưới chân người (khung thử thấp hơn khung bảng Nhân vật), không đè dòng "Kéo ngang để xoay"
            var fig = GearUi.El(); Abs(fig, 0, 0, 0, 0); fig.style.bottom = 16; fig.pickingMode = PickingMode.Ignore;
            var ground = Theme.Col(tone.Ac, 0.3f);
            fig.generateVisualContent += ctx => CharPanel.DrawGround(ctx.painter2D, fig.contentRect, ground);
            fig.RegisterCallback<GeometryChangedEvent>(_ => fig.MarkDirtyRepaint());
            f.Add(fig);
            col.Add(f);
            if (under != null) col.Add(under);
            if (pv == null) { NoTry(); f.Add(GearUi.Dim("Chưa có chân dung 3D để thử.", 12)); return col; }
            // Look thử: đồ đang mặc, các món đang xem đặt vào ô của chúng, luôn hiện ngoại trang
            var eq = new JsMap<Item>(); foreach (var kv in c.Equip) eq[kv.Key] = kv.Value;
            if (tpls != null) foreach (var st in tpls) if (st != null) eq[st.Slot] = ThoiTrang.Preview(st);
            Portrait3D.TryLook = Chars.LookOf(c.Sect, c.Gender, c.HairStyle, c.HairColor, c.Species, eq, true);
            Portrait3D.TryMount = mount;
            tryT = title ?? "";
            // Đổi hàng đang xem thì về góc mặc định; món có trang sức lưng thì quay lưng ra trước (cánh, sáo, búp bê treo sau lưng). Thú cưỡi
            // do Portrait3D tự đặt góc khi đổi con
            string key = (mount ?? "") + "|" + title;
            if (key != tryKey)
            {
                tryKey = key; bool back = false;
                if (tpls != null) foreach (var st in tpls) if (st != null && st.Slot == TrangSuc.LUNG) back = true;
                pv.Show(true);   // bật trước khi đặt góc: lần bật đầu Portrait3D về góc mặc định
                if (mount == null) pv.Yaw = back ? pv.Yaw0 - 180 : pv.Yaw0;
            }
            var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit };
            img.style.position = Position.Absolute; img.style.left = img.style.right = img.style.top = img.style.bottom = 0;
            img.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv.Grab(); e.StopPropagation(); } });
            f.Add(img);
            var t = Lbl((mount != null ? "Cưỡi thử: " : "Thử: ") + title, 12, Theme.TX1, true); t.style.position = Position.Absolute; t.style.left = 6; t.style.right = 6; t.style.top = 4;
            t.style.whiteSpace = WhiteSpace.Normal; f.Add(t);
            var hint = Lbl("Kéo ngang để xoay", 10, Theme.TX4); hint.style.position = Position.Absolute; hint.style.left = 6; hint.style.bottom = 3; hint.pickingMode = PickingMode.Ignore; f.Add(hint);
            return col;
        }
        /// <summary>Hàng đang xem ở lần dựng trước (đổi hàng thì đặt lại góc xoay chân dung)</summary>
        string tryKey;
        /// <summary>Cỡ khung chân dung mặc thử</summary>
        const float TRY_W = 220, TRY_H = 300;

        /// <summary>Thôi thử: tắt máy quay chân dung, bỏ Look và thú cưỡi thử</summary>
        void NoTry() { tryT = null; tryKey = null; Portrait3D.TryLook = null; Portrait3D.TryMount = null; }

        /// <summary>
        /// Danh sách món của bộ (hộp, túi ở Quyến rũ) dưới chân dung: icon, tên, phần; chạm một món thì thẻ bên phải đổi sang món đó, chạm lại thì
        /// về thẻ của hộp, túi
        /// </summary>
        VisualElement SetList(IList<ItemTpl> tpls, ItemTpl pick)
        {
            var box = new VisualElement(); box.style.marginTop = 4;
            var hd = Lbl("Mở ra (" + Fmt.Num(tpls.Count) + " món)", 11, Theme.TX3, true); hd.style.marginBottom = 2; box.Add(hd);
            foreach (var st in tpls)
            {
                bool on = st == pick; string id = st.Id;
                var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 2; r.style.paddingLeft = 2; Radius(r, 3); if (on) r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f);
                r.Add(Pic(ItemArt.Of(new Item { T = st.Id }, true), 0, on, 28));
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
                var nl = Lbl(st.Name, 12, Theme.TX1, true); nl.style.whiteSpace = WhiteSpace.Normal; info.Add(nl);
                info.Add(Lbl(ThoiTrang.PartName(st.Slot), 10, Theme.TX3));
                r.Add(info);
                r.RegisterCallback<ClickEvent>(_ => { selPiece = selPiece == id ? null : id; Host.Refresh(); });
                r.pickingMode = PickingMode.Position;
                box.Add(r);
            }
            return box;
        }

        public override void Frame(Game g)
        {
            var pv = Pv; if (pv == null) return;
            bool on = tryT != null && Portrait3D.TryLook != null;
            pv.Show(on);
            if (on) pv.Draw(g, Time.unscaledDeltaTime);
        }

        public override void OnClose()
        {
            base.OnClose();
            NoTry();
            Pv?.Show(false);
        }
    }
}
