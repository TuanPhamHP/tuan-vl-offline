using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Thú cưỡi của Tủ áo (docs/thiet-ke/thoi-trang.md mục 6, 15.7): ngựa đang có, mỗi con một hàng có icon ngựa gốc JX2 trong viền màu
    /// bậc, tên, mị lực, tốc chạy, trạng thái (đang cưỡi, ở ô thú cưỡi, hạn dùng). Chạm hàng thì chân dung bên phải cưỡi thử con đó và thẻ ngựa
    /// xem trước; mở thẻ thì chọn sẵn con ở ô thú cưỡi. Chỉ xem: cưỡi, đổi ngựa ở ô thú cưỡi của bảng Nhân vật
    /// </summary>
    public sealed partial class TuAoPanel
    {
        void NguaTab(Game g, VisualElement list)
        {
            var c = g.C; int n = 0;
            if (selMount == null && c.Mounts != null && c.Mounts.Count > 0) selMount = g.HasMount(c.Mount) ? c.Mount : c.Mounts[0];
            if (c.Mounts != null)
                foreach (var id in c.Mounts)
                {
                    var md = Mounts.Get(id); if (md == null) continue;
                    bool on = selMount == id; string qh = Theme.QHex(MountUi.Q(md));
                    var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4; SelBg(r, on);
                    r.Add(Pic(MountUi.Icon(md), MountUi.Q(md), on, 44, md.Name));
                    var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
                    var nl = Lbl(md.Name, 14, qh, true); nl.style.whiteSpace = WhiteSpace.Normal; info.Add(nl);
                    double sp = Mounts.SpeedOf(md) + g.MountExtraSpeed(id);
                    var exp = g.MountExpire(id);
                    string st = id == c.Mount ? (g.Riding ? " · đang cưỡi" : " · ở ô thú cưỡi") : "";
                    string hl = exp is double e ? " · còn " + Fmt.Dur(System.Math.Max(0, (e - c.Epoch) / 1000)) : "";
                    info.Add(Lbl($"Mị lực {Fmt.Num(ThoiTrang.MountCharm(id))} · bậc {Fmt.Num(md.Tier)}" + (sp > 0 ? " · tốc chạy +" + GearUi.Pct(sp) : "") + st + hl, 12, GearUi.DIM));
                    r.Add(info);
                    string key = id;
                    r.RegisterCallback<ClickEvent>(_ => { ClearSel(); selMount = key; Host.Refresh(); });
                    r.pickingMode = PickingMode.Position;
                    list.Add(r); n++;
                }
            if (n == 0) list.Add(GearUi.Dim("Chưa có thú cưỡi.", 13));
            list.Add(GearUi.Dim("Thú cưỡi đang có tự tính vào mị lực; chạm một con để cưỡi thử trên chân dung. Cưỡi, cất ngựa ở ô thú cưỡi của bảng Nhân vật.", 12));
        }
    }
}
