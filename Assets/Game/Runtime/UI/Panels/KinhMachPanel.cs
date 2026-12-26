using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Kinh mạch dạng danh sách tạm (vòng 1, Data/KinhMach.cs, Sim/Game.KinhMach.cs; bảng đồ thị theo client chờ agent thiết kế): cảnh giới,
    /// Khí Hải, Đan Điền trên trần; bốn mạch, mỗi huyệt một hàng có tầng, thuộc tính tầng hiện tại và tầng kế, chân khí cần, nút Đả thông.
    /// Mở từ hội thoại Nhạc Bất Quần (Hoa Sơn). Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed class KinhMachPanel : GearPanelBase
    {
        public override string Id => "kinhmach";
        public override string Title => "Kinh mạch";
        public override bool InMenu => false;
        public override float Width => 720;
        static int mach;
        /// <summary>Câu đùa khi hụt xoay vòng theo bộ đếm của giao diện (không gọi RNG của sim)</summary>
        static int joke;

        public override void Render(Game g)
        {
            int r = g.KmRealm;
            Body.Add(Lbl(r < 1 ? "Chưa có cảnh giới. Gặp Nhạc Bất Quần ở Hoa Sơn để đột phá Võ Hiền (từ cấp 80)." :
                $"Cảnh giới {KinhMach.REALM[r]} · trần mỗi tiềm năng {Fmt.Num(KinhMach.ATTR_CAP[r])} · mở huyệt tới tầng {r}", 14, GearUi.GOLD, true));
            Body.Add(Lbl($"Khí Hải {Fmt.Num(g.KmQi)} chân khí · Đan Điền {Fmt.Num(g.KmDanTian())} · trần {Fmt.Num(g.KmCap)}" + (g.KmTuLinhMin >= 1 ? $" · Tụ Linh còn {Fmt.Num(System.Math.Floor(g.KmTuLinhMin))} phút" : ""), 13, GearUi.TX));
            var tr = Row(true); tr.style.marginTop = 6; tr.style.marginBottom = 4;
            for (int i = 0; i < 4; i++)
            {
                int k = i; double dt = g.KmDanTian(i);
                tr.Add(GearUi.Toggle(KinhMach.MACH[i] + (dt > 0 ? " · " + Fmt.Num(dt) : ""), mach == i, () => { mach = k; Host.Refresh(); }));
            }
            Body.Add(tr);
            // Tẩy mạch đang xem bằng Dịch Cân Đan (KMeridian::Restore): chân khí đã đổ vào mạch trả về Khí Hải
            if (g.KmDanTian(mach) > 0)
            {
                int mk = mach; string rw = g.KmResetWhy(mk);
                var rb = Btn($"{KinhMachTalk.BTN_RESET} {KinhMach.MACH[mk]} (1 {ItemLooks.Goods(KinhMach.DICH_CAN)?.Name}, trả {Fmt.Num(g.KmDanTian(mk))} chân khí)", Act(() => { if (g.KmReset(mk)) Note = g.KmLastText; else Fail(g.KmResetWhy(mk)); }), rw == null ? "#3a2a1a" : "#24201a", 12);
                rb.style.opacity = rw == null ? 1 : 0.55f; rb.style.alignSelf = Align.FlexStart; rb.style.marginBottom = 4; Body.Add(rb);
            }
            AddMsg();
            var list = GearUi.ScrollMax(460);
            foreach (var n in KinhMach.NODES) if (n.Mach == mach) list.Add(NodeRow(g, n));
            Body.Add(list);
            Body.Add(GearUi.Dim("Đả thông huyệt cần một huyệt nối vào đã tới tầng đó; huyệt gốc tầng sau cần huyệt cuối của mạch tới tầng trước. Chân khí đổ vào huyệt cộng với Khí Hải không vượt trần cảnh giới. Tầng 4 trở lên có tỉ lệ; thất bại mất chân khí và vật liệu của lần thử.", 12));
        }

        VisualElement NodeRow(Game g, KmNode n)
        {
            int l = g.KmLevel(n.Id); string why = g.KmNodeWhy(n.Id);
            var row = new VisualElement(); row.style.marginBottom = 4; row.style.paddingLeft = row.style.paddingRight = 6; row.style.paddingTop = row.style.paddingBottom = 4;
            row.style.backgroundColor = C(l > 0 ? "#2a2214" : "#1a1612", 0.9f); Radius(row, 4);
            var top = Row(); top.style.alignItems = Align.Center;
            var nm = Lbl(n.Name, 14, l > 0 ? GearUi.GOLD : GearUi.TX, true); nm.style.width = 120; top.Add(nm);
            var lv = Lbl($"tầng {l}/{KinhMach.MAX_LEVEL}", 13, l > 0 ? GearUi.UP : GearUi.DIM); lv.style.width = 80; top.Add(lv);
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
            if (n.Attrs.Length == 0) info.Add(Lbl(KinhMach.IsRoot(n.Id) ? "Huyệt gốc của mạch" : "", 12, GearUi.DIM));
            foreach (var a in n.Attrs)
            {
                bool live = a.Skill == 0 && KinhMach.Live(a, Mathf.Max(1, l), n.Id).Count > 0;
                string now = l > 0 ? KinhMach.Text(a, l) : null, next = l < KinhMach.MAX_LEVEL ? KinhMach.Text(a, l + 1) : null;
                string t = (now ?? "chưa mở") + (next != null ? $"  →  tầng {l + 1}: {next}" : "") + (live ? "" : " (chưa có tác dụng)");
                var al = Lbl(t, 12, live ? "#cfe4ff" : GearUi.DIM); al.style.whiteSpace = WhiteSpace.Normal; info.Add(al);
            }
            top.Add(info);
            if (l < KinhMach.MAX_LEVEL)
            {
                double q = n.Qi[l]; int id = n.Id; var (mid, mn) = KinhMach.MAT[l + 1]; double rate = g.KmNodeRate(id);
                string cost = (q > 0 ? Fmt.Num(q) : "") + (mid != null ? $"{(q > 0 ? ", " : "")}{Fmt.Num(mn)} {ItemLooks.Goods(mid)?.Name}" : "") + (rate < 100 ? $", {Fmt.Num(rate)}%" : "");
                var b = Btn(cost.Length > 0 ? $"{KinhMachTalk.BTN_NODE} ({cost})" : KinhMachTalk.BTN_NODE, Act(() =>
                {
                    // Hỏi lý do TRƯỚC khi bấm: null trước mà lệnh trả false là hụt (hụt xong hết chân khí thì lý do sau đã khác)
                    var w0 = g.KmNodeWhy(id); if (w0 != null) { Fail(w0); return; }
                    if (g.KmNodeUp(id)) Note = g.KmLastText;
                    else Fail(g.KmLastText + " " + KinhMachTalk.MISS_JOKE[joke++ % KinhMachTalk.MISS_JOKE.Length]);
                }), why == null ? "#4a3a1a" : "#24201a", 13);
                b.style.opacity = why == null ? 1 : 0.55f; b.style.flexShrink = 0; top.Add(b);
            }
            row.Add(top);
            return row;
        }
    }
}
