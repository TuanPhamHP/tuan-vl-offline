using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thử áo trên chân dung (docs/thiet-ke/thoi-trang.md mục 15, vòng T8; client: "Nhấn chọn thử áo" ở trang Bán, VNG "nhấp chuột trái vào
    /// ngoại trang trong tủ áo để mặc thử"): chọn một món ở thẻ Bán, Đã có, Thu thập thì chân dung 3D (Portrait3D của bảng Nhân vật) mặc món đó
    /// vào ô của nó, các ô khác giữ như đang mặc; kéo ngang để xoay. Chỉ là hình (Portrait3D.TryLook), không đổi đồ đang mặc
    /// </summary>
    public sealed partial class TuAoPanel
    {
        Portrait3D Pv => App != null && App.View != null ? App.View.Portrait : null;
        /// <summary>DevShot: món chọn sẵn ở lần vẽ kế (soi thử áo)</summary>
        public static string DevSel;
        /// <summary>Mẫu đang thử; null là không thử (tắt máy quay chân dung)</summary>
        string tryT;

        VisualElement TryOn(Game g, ItemTpl st)
        {
            var c = g.C; var pv = Pv;
            var f = new VisualElement(); f.style.width = 220; f.style.height = 300; f.style.flexShrink = 0; f.style.marginRight = 10;
            GearUi.Bg(f, Theme.BG1, 0.9f); GearUi.Bd(f, Theme.Col(Theme.LINE)); Radius(f, 3); f.style.overflow = Overflow.Hidden;
            if (pv == null) { f.Add(GearUi.Dim("Chưa có chân dung 3D để thử áo.", 12)); return f; }
            // Look thử: đồ đang mặc, ngoại trang đang xem đặt vào ô của nó, luôn hiện ngoại trang
            var eq = new JsMap<Item>(); foreach (var kv in c.Equip) eq[kv.Key] = kv.Value;
            eq[st.Slot] = ThoiTrang.Preview(st);
            Portrait3D.TryLook = Chars.LookOf(c.Sect, c.Gender, c.HairStyle, c.HairColor, c.Species, eq, true);
            tryT = st.Id;
            var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit };
            img.style.position = Position.Absolute; img.style.left = img.style.right = img.style.top = img.style.bottom = 0;
            img.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv.Grab(); e.StopPropagation(); } });
            f.Add(img);
            var t = Lbl("Thử: " + st.Name, 12, Theme.TX1, true); t.style.position = Position.Absolute; t.style.left = 6; t.style.top = 4; f.Add(t);
            return f;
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
            Portrait3D.TryLook = null; tryT = null;
            Pv?.Show(false);
        }
    }
}
