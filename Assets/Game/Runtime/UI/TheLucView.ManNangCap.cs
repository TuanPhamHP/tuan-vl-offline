using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Khuôn Nâng cấp chung cho tám tòa (tieu-the-gioi-2.md mục 8, mẫu 4; luật ở docs/thiet-ke/tieu-the-gioi.md mục 11): ba dáng tòa (đang ở,
    /// dáng kế, chưa mở), các dòng hiệu quả "trước › sau" (TheLuc.ToaLines), chi phí nguyên khí và ba vật liệu (đủ, thiếu), số ngày nâng,
    /// tòa đang nâng, nút Nâng cấp (TlToaUp). Cảnh trong là bản xem trước dáng kế. Vật liệu chỉ dùng thứ game đã có, không có gỗ.
    /// </summary>
    public sealed partial class TheLucView
    {
        void ManNangCap(Game g, TlState t, string id)
        {
            var d = TL.Toa(id); if (d == null) return;
            int n = g.TlToaLvl(id), cap = g.TlToaCap(), dang = TL.ToaDang(n); bool max = n >= TL.TOA_MAX;
            int dk = max ? dang : TL.ToaDang(n + 1) > dang ? dang + 1 : Math.Min(3, dang + 1);
            // Cảnh: trời, cỏ, dáng kế của tòa đứng giữa; trời lố 200 mỗi bên để màn dọc (cảnh trong rộng hơn 660) không hở nền cỏ ở hai góc trên
            mPic.Clear();
            var sky = P(new VisualElement { pickingMode = PickingMode.Ignore }, -200, 0, PIC_W + 400, 330); sky.style.backgroundColor = C("#96cdee");
            var sh = P(new VisualElement { pickingMode = PickingMode.Ignore }, 120, 610, 420, 70); Ui.Radius(sh, 210); sh.style.backgroundColor = C("#3a2418", 0.25f);
            P(Hinh($"{d.Tranh}_{dk}", 560, 528), 50, 140);
            ManNhanCanh(null, max ? $"{d.Name} cấp cao nhất" : "Xem trước dáng kế");
            B(Ten($"Nâng cấp {d.Name}"), 30, 20);
            bool here = t.Build != null && t.Build.Toa == id;
            string st = $"Cấp {n} trên {TL.TOA_MAX}. Cấp tòa không vượt cảnh của Lõi, lúc này tối đa cấp {cap}."
                + (here ? $" Đang nâng lên cấp {Fmt.Num(t.Build.To)}, còn {Fmt.Num(t.Build.Days)} ngày." : t.Build != null ? $" Đang nâng {TL.Toa(t.Build.Toa)?.Name}, còn {Fmt.Num(t.Build.Days)} ngày." : "");
            B(Ld(st), 30, 66, 842);
            // Ba dáng: dáng 1 ở cấp 1 tới 4, dáng 2 ở 5 tới 8, dáng 3 ở 9 tới 12
            for (int i = 1; i <= 3; i++)
            {
                var box = B(Hop(i == dk && !max), 30 + (i - 1) * 284, 130, 268, 214);
                var im = At(Hinh($"{d.Tranh}_{i}", 220, 160), 24, 8); box.Add(im);
                if (i > dk) { im.style.unityBackgroundImageTintColor = new Color(0.2f, 0.13f, 0.08f); im.style.opacity = 0.35f; }
                string lb = i == dang ? "Đang ở" : i == dk ? "Dáng kế" : i < dang ? "Đã qua" : "Chưa mở";
                var l = Chu($"{lb} · cấp {i * 4 - 3} tới {i * 4}", 22); l.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(l, 0, 172, 262));
            }
            B(H("Được gì"), 30, 360);
            var lines0 = TL.ToaLines(id, n); var lines1 = max ? null : TL.ToaLines(id, n + 1);
            B(Hop(), 28, 398, 842, 112);
            for (int i = 0; i < lines0.Length && i < 2; i++)
            {
                var r = Hang(12); HangAdd(r, X(lines0[i].name), 16); HangAdd(r, X(lines0[i].value, CHU), 10);
                if (lines1 != null) r.Add(X($"›  {lines1[i].value}", XANH));
                B(r, 52, 412 + i * 44);
            }
            if (lines0.Length == 1) B(X($"Cấp {n}" + (max ? " là cấp cao nhất." : $" lên cấp {n + 1}."), CHU_LD), 52, 456);
            var why = g.TlToaUpWhy(id);
            if (!max)
            {
                B(H("Cần"), 30, 528);
                var cr = B(Hang(12), 30, 566);
                foreach (var c in g.TlToaCost(id))
                {
                    double have = g.TlCostHave(c); bool ok = have >= c.N; var art = Game.TlCostArt(c); var cc = c;
                    var o = O(art != null ? TtgArt.Tex(art) : ItemArt.LinhThachKhoa, ok ? "đủ" : "thiếu", false, false, !ok);
                    o.RegisterCallback<ClickEvent>(_ => MSay($"{Fmt.Num(cc.N)} {Game.TlCostName(cc)}: đang có {Fmt.Num(Math.Floor(g.TlCostHave(cc)))}."));
                    HangAdd(cr, o);
                }
                B(X($"Chạm một món để xem số cần, số đang có. Nâng mất {Fmt.Num(g.TlToaDaysNeed(id))} ngày tiểu thế giới, khu vẫn chạy trong lúc nâng.", CHU_X, true), 30, 668, 680);
            }
            B(Nut("nut_nang", "Nâng cấp", () => MDo(() => g.TlToaUp(id), $"Bắt đầu nâng {d.Name} lên cấp {n + 1}."), MSay, true, why), 740, 600);
        }
    }
}
