using System;
using System.Collections.Generic;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tầng 2 của Tiểu Thế Giới bản 2, màn khu (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 2 tới 7): khung 2688 × 1328 phóng phủ kín
    /// màn, không kéo, không zoom. Nền nen_&lt;khu&gt;_0, _1 rộng 1344 mỗi mảnh, vật của khu theo cỡ đảo và đúng thứ tự mảng (tòa theo dáng,
    /// Lõi theo cảnh ở Điện Lõi, 60 ô ruộng ở Linh điền), người và thú chen theo chân (TheLucView.People.cs). Góc trái trên là nút "‹ Map"
    /// và tên khu; khu có màn tính năng thì nút vàng góc phải dưới mở màn đó.
    /// </summary>
    public sealed partial class TheLucView
    {
        VisualElement khuCam, khuVat;
        TtgKhu khuDef; int khuCo; string khuSig;
        float khuK = 1; Vector2 khuV; float kw0, kh0;

        void KhuUp(Game g)
        {
            var bt = BoTri; var t = g.TL; khuDef = bt?.KhuOf(khuId); khuCo = CoDao(t);
            float kw = bt != null ? (float)bt.KhungW : 2688, kh = bt != null ? (float)bt.KhungH : 1328;
            khuCam = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(khuCam, 0, 0); khuCam.style.width = kw; khuCam.style.height = kh;
            khuCam.style.transformOrigin = new TransformOrigin(0, 0, 0); khuHost.Add(khuCam);
            for (int x = 0; x < 2; x++)
            {
                var e = Anh(TtgArt.Tex($"nen_{khuId}_{x}")); Ui.Abs(e, x * kw / 2, 0); e.style.width = kw / 2 + 0.5f; e.style.height = kh; khuCam.Add(e);
            }
            khuVat = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(khuVat, 0, 0, 0, 0); khuCam.Add(khuVat);
            khuSig = null; KhuVat(g);
            // Góc trái trên: về map, tên khu; góc phải dưới: nút vàng mở màn tính năng (mục 4 điểm 1 của kế hoạch: theo tài liệu)
            var top = Ui.Row(); Ui.Abs(top, 28, 24); top.pickingMode = PickingMode.Ignore; top.style.alignItems = Align.Center;
            top.Add(NutA("‹ Map", GoMap));
            var ten = Giay(4, 20); ten.pickingMode = PickingMode.Position; ten.AddToClassList(CTL); ten.style.marginLeft = 16; ten.style.paddingLeft = ten.style.paddingRight = 22; ten.style.paddingTop = 3; ten.style.paddingBottom = 5;
            ten.Add(Chu(khuDef?.Ten ?? khuId, 34)); top.Add(ten); khuHost.Add(top);
            if (khuDef?.Nut != null)
            {
                var mo = NutA(khuDef.Nut, () => OpenMan(khuId), vang: true); Ui.Abs(mo, null, null, 28, 28); khuHost.Add(mo);
            }
            khuHost.RegisterCallback<GeometryChangedEvent>(KhuGeo);
            KhuFit();
        }

        void KhuDown()
        {
            khuHost.UnregisterCallback<GeometryChangedEvent>(KhuGeo);
            khuCam = khuVat = null; khuDef = null;
            ArtRelease(TtgArt.NenGroup(khuId));
        }

        void KhuGeo(GeometryChangedEvent e) => KhuFit();

        /// <summary>Phóng khung phủ kín màn, đặt giữa (màn khác tỉ lệ 2,02 : 1 thì cắt đều hai bên)</summary>
        void KhuFit()
        {
            var bt = BoTri; float w = khuHost.resolvedStyle.width, h = khuHost.resolvedStyle.height;
            if (khuCam == null || bt == null || float.IsNaN(w) || w < 2) return;
            khuK = (float)bt.PhuMan(w, h); kw0 = w; kh0 = h;
            khuV = new Vector2((w - (float)bt.KhungW * khuK) / 2, (h - (float)bt.KhungH * khuK) / 2);
            khuCam.style.translate = new Translate(khuV.x, khuV.y); khuCam.style.scale = new Scale(new Vector3(khuK, khuK, 1));
        }

        /// <summary>Vật của khu theo cỡ đảo, ô ruộng và cây (Linh điền), Lõi theo cảnh</summary>
        void KhuVat(Game g)
        {
            var t = g.TL; khuSig = PlotSig(t); khuVat.Clear();
            if (khuDef == null) return;
            var lop = PlotLayer(t, khuDef.Ruong, khuDef.Z, khuVat);
            DrawVat(khuVat, TtgBoTri.VatTheoCo(khuDef.Vat, khuCo), lop, t, Canh(t));
        }

        float khuT;
        void KhuFrame(Game g, float dt)
        {
            if ((khuT += dt) < 0.5f) return; khuT = 0;
            if (PlotSig(g.TL) != khuSig) KhuVat(g);
        }
    }
}
