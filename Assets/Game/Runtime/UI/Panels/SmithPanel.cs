using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Thợ rèn (p_smith của panels.ts): sửa từng món, sửa hết; cường hóa đồ đang mặc; phân giải đồ trong túi.</summary>
    public sealed class SmithPanel : GearPanelBase
    {
        public override string Id => "shop-smith";
        public override string Title => "Thợ rèn Thiết Ngưu";
        public override bool InMenu => false;
        public override float Width => 820;

        int maxQ = 0;

        public override void Render(Game g)
        {
            var c = g.C;
            Body.Add(GearUi.Say("Từ +2 trở đi có thể hỏng, hỏng là món về +0. Định Hồn giữ được +7, Đại Định Hồn giữ +10. Từ +16 hỏng thì giữ cấp, đập đủ số lần là ăn. Búa của ta không có lỗi, ta hỏi nó rồi."));
            NearOr(g, "smith", "thoren", "Thợ rèn");
            Body.Add(GearUi.Purse(g, false, true));
            var scroll = GearUi.ScrollMax(540);

            /* ---- Sửa đồ ---- */
            scroll.Add(Head("Sửa đồ"));
            var worn = new List<Item>(); double total = 0;
            foreach (var k in Items.SLOTS) { var it = c.Equip[k]; if (it != null && it.Dur < it.DurMax) { worn.Add(it); total += Items.RepairCost(it); } }
            // Ngựa mất độ bền hồi ở đây bằng cho ngựa ăn (Game.FeedMount, docs/thiet-ke/thu-cuoi.md mục 3.3). Trước 31/12/2026 bảng này không có
            // dòng ngựa, nên ngựa mệt mà đồ còn nguyên độ bền thì không có nút nào để hồi
            var tired = new List<string>(); foreach (var id in g.MountList) { double f = g.FeedCost(id); if (f > 0) { tired.Add(id); total += f; } }
            if (worn.Count == 0 && tired.Count == 0) scroll.Add(GearUi.Dim("Đồ đang mặc và ngựa còn nguyên độ bền.", 13));
            foreach (var it in worn)
            {
                var x = it; double cost = Items.RepairCost(it);
                var r = Line(it, it.Dur > 0 ? $"Độ bền {Fmt.Num(it.Dur)}/{Fmt.Num(it.DurMax)}" : "Đã hỏng, không có tác dụng", it.Dur < it.DurMax * 0.2 ? GearUi.RED : GearUi.DIM);
                r.Add(Lbl(Fmt.Money(cost) + "  ", 13, c.Money >= cost ? "#ffe6a8" : GearUi.RED));
                r.Add(GearUi.Disable(Btn("Sửa", Act(() =>
                {
                    if (g.Repair(x)) Note = $"Đã sửa {Items.ItemName(x)}."; else Fail(!g.Near("smith") ? "Phải đứng gần Thợ rèn." : "Không đủ tiền.");
                }), "#3a2a1a", 12), c.Money >= cost));
                scroll.Add(r);
            }
            foreach (var id in tired)
            {
                var x = id; var d = Mounts.Get(id); double cost = g.FeedCost(id), dm = g.MountDurMax(id), dc = System.Math.Floor(g.MountDur(id));
                var r = HorseLine(d.Name, (g.MountTired(id) ? "Ngựa quá mệt, chưa cưỡi được. " : "") + $"Độ bền {Fmt.Num(dc)}/{Fmt.Num(dm)}", dc < dm * 0.2 ? GearUi.RED : GearUi.DIM);
                r.Add(Lbl(Fmt.Money(cost) + "  ", 13, c.Money >= cost ? "#ffe6a8" : GearUi.RED));
                r.Add(GearUi.Disable(Btn("Cho ăn", Act(() =>
                {
                    if (g.FeedMount(x)) Note = $"Đã cho {d.Name} ăn, độ bền đầy lại."; else Fail(!g.Near("smith") ? "Phải đứng gần Thợ rèn." : "Không đủ tiền.");
                }), "#3a2a1a", 12), c.Money >= cost));
                scroll.Add(r);
            }
            if (worn.Count + tired.Count > 0)
                scroll.Add(GearUi.Disable(Btn($"Sửa tất cả, {Fmt.Money(total)}", Act(() =>
                {
                    double n = g.RepairAll(), left = 0; foreach (var id in g.MountList) if (g.FeedCost(id) > 0) left++;
                    double fed = tired.Count - left, fixd = n - fed;
                    if (n <= 0) Fail(!g.Near("smith") ? "Phải đứng gần Thợ rèn." : "Không đủ tiền.");
                    else Note = fed > 0 && fixd > 0 ? $"Đã sửa {Fmt.Num(fixd)} món và cho {Fmt.Num(fed)} con ngựa ăn." : fed > 0 ? $"Đã cho {Fmt.Num(fed)} con ngựa ăn." : $"Đã sửa {Fmt.Num(fixd)} món.";
                }), "#2d3a22", 13), c.Money >= total));

            /* ---- Cường hóa ---- */
            scroll.Add(Head("Cường hóa đồ đang mặc"));
            bool any = false;
            foreach (var k in Items.SLOTS)
            {
                // Trang sức không cường hóa được nên không liệt kê (chủ dự án chốt 29/12/2026, Items.IsJewel)
                var it = c.Equip[k]; if (it == null || Items.IsJewel(it)) continue; any = true;
                double top = Items.PlusMaxOf(it); bool max = it.Plus >= top; var e = Items.EnhanceCost(it);
                bool money = c.Money >= e.Money, iron = c.Iron >= e.Iron;
                // Tranh món (ô đồ viền phẩm, nhãn +N), dòng mức tăng lên cấp kế tiếp theo công thức cường hóa (Items.EnhNextGain), dòng tỉ lệ
                // và hỏng thì sao (chủ dự án 29/12/2026)
                var r = Line(g, it, max ? $"Đã đạt mức tối đa +{Fmt.Num(top)}, không cường hóa thêm được." : $"Lên +{Fmt.Num(it.Plus + 1)}: {GainText(it)}", max ? GearUi.GOLD : GearUi.UP,
                    max ? null : $"Tỉ lệ {GearUi.Pct(e.Rate)}" + EnhRisk(g, it), e.Rate < 1 ? GearUi.WARN : GearUi.DIM);
                if (!max)
                {
                    var cost = Row(); cost.Add(Lbl(Fmt.Money(e.Money), 13, money ? "#ffe6a8" : GearUi.RED)); cost.Add(Lbl($", {Fmt.Num(e.Iron)} tinh thiết  ", 13, iron ? "#d8d2c6" : GearUi.RED));
                    r.Add(cost);
                    var x = it;
                    r.Add(GearUi.Disable(Btn("Cường hóa", Act(() =>
                    {
                        double was = x.Plus; var res = g.Enhance(x);
                        if (res == "no") Fail(g.EnhanceWhy(x) ?? "Chưa cường hóa được lúc này.");
                        else if (res == "ok") Note = $"{Items.ItemName(x)} lên +{Fmt.Num(x.Plus)}.";
                        else Msg = x.Plus == was ? $"Cường hóa thất bại, vẫn giữ +{Fmt.Num(x.Plus)}." : $"Cường hóa thất bại, món rớt về +{Fmt.Num(x.Plus)}.";
                    }), "#3a2a3a", 12), money && iron));
                    // Cường hóa an toàn bằng Cường Hóa Quyển của cấp đích +12..+15 (Game.ChiaVang.cs): chỉ hiện khi đang mang quyển
                    var sq = g.SafeQuyen(it);
                    if (sq != null && g.GoodsHave(sq, true) + g.GoodsHave(sq, false) > 0)
                        r.Add(GearUi.Disable(Btn("An toàn", Act(() =>
                        {
                            var res = g.Enhance(x, true);
                            if (res == "no") Fail(g.EnhanceWhy(x, true) ?? "Chưa cường hóa được lúc này.");
                            else if (res == "ok") Note = $"{Items.ItemName(x)} lên +{Fmt.Num(x.Plus)}.";
                            else Msg = $"Cường hóa an toàn thất bại, vẫn giữ +{Fmt.Num(x.Plus)}.";
                        }), "#2a3a3a", 12), money && iron));
                    // Định hồn (Định Hồn Thiên Thạch Thần Thạch giữ +7, Đại Định Hồn giữ +10): chỉ hiện khi đang mang viên và món chưa có cờ đó
                    foreach (bool big in new[] { false, true })
                    {
                        bool b = big; string gid = big ? MonPhoBan.DAI_DINH_HON : TrangBiBoCt.DINH_HON;
                        if (KimXa.Is(it) || VanSuc.Is(it) || ThoiTrang.Is(it) || BatQuai.InSuit(it)) break;
                        if (KimXa.HasDh(it, big ? KimXa.DH10 : KimXa.DH7) || g.GoodsHave(gid, true) + g.GoodsHave(gid, false) <= 0) continue;
                        r.Add(Btn(big ? "Định hồn +10" : "Định hồn +7", Act(() =>
                        {
                            if (g.Soul(x, b)) Note = $"{Items.ItemName(x)} đã định hồn, hỏng từ +{(b ? 10 : 7)} trở lên chỉ về +{(b ? 10 : 7)}."; else Fail(g.SoulWhy(x, b) ?? "Không định hồn được.");
                        }), "#2a2a3a", 12));
                    }
                }
                scroll.Add(r);
            }
            if (!any) scroll.Add(GearUi.Dim("Chưa mặc món nào cường hóa được.", 13));

            /* ---- Phân giải ---- */
            scroll.Add(Head("Phân giải lấy tinh thiết"));
            var br = Row(true);
            br.Add(Lbl("Phân giải hết đồ từ phẩm  ", 13, GearUi.DIM));
            for (int q = 0; q < 4; q++) { int k = q; br.Add(GearUi.Toggle(Items.Q_NAME[q] + " trở xuống", maxQ == q, () => { maxQ = k; Host.Refresh(); })); }
            scroll.Add(br);
            var junk = GearUi.Junk(c, maxQ); double ir = 0; foreach (var it in junk) ir += Items.IronYield(it);
            scroll.Add(GearUi.Disable(Btn(junk.Count > 0 ? $"Phân giải {Fmt.Num(junk.Count)} món, được {Fmt.Num(ir)} tinh thiết" : "Không có món nào để phân giải", Act(() =>
            {
                int n = 0; double got = 0;
                foreach (var it in GearUi.Junk(c, maxQ)) { double y = Items.IronYield(it); if (g.Dismantle(it)) { n++; got += y; } }
                if (n == 0) Fail("Không phân giải được món nào."); else Note = $"Đã phân giải {Fmt.Num(n)} món, được {Fmt.Num(got)} tinh thiết.";
            }), "#3a2020", 13), junk.Count > 0));
            scroll.Add(GearUi.Dim("Phân giải hết giữ lại đồ mạnh hơn đồ đang mặc (dấu tam giác xanh). Phân giải làm được ở mọi nơi, cả trong Túi đồ."));
            double now = Chars.CharPower(c);
            foreach (var it in c.Bag)
            {
                var x = it; var r = Line(it, $"{GearUi.TypeName(it)}, cấp {Fmt.Num(it.Lvl)}" + (GearUi.Better(c, it, now) ? ", mạnh hơn đồ đang mặc" : ""), GearUi.DIM);
                r.Add(Lbl($"+{Fmt.Num(Items.IronYield(it))} tinh thiết  ", 13, "#d8d2c6"));
                r.Add(Btn("Phân giải", Act(() => { double y = Items.IronYield(x); if (g.Dismantle(x)) Note = $"Được {Fmt.Num(y)} tinh thiết."; else Fail("Không phân giải được."); }), "#3a2020", 12));
                scroll.Add(r);
            }
            Body.Add(scroll);
            AddMsg();
        }

        /// <summary>Hỏng thì sao (luật VNG, Items.FailTo): rớt về +0, +7, +10 theo định hồn; từ +15 giữ cấp, kèm điểm cường hóa</summary>
        static string EnhRisk(Game g, Item it)
        {
            if (it.Plus >= Items.PLUS_HI) return $", hỏng thì giữ cấp, điểm {Fmt.Num(g.EnhPts(it))}/{Fmt.Num(Items.PityMax(it.Plus))}";
            var e = Items.EnhanceCost(it); if (e.Rate >= 1) return "";
            double to = Items.FailTo(it, it.Plus);
            return to >= it.Plus ? ", hỏng thì giữ cấp" : $", hỏng thì về +{Fmt.Num(to)}";
        }

        /// <summary>
        /// Mức tăng từng chỉ số khi lên cấp kế tiếp, đọc Items.EnhNextGain: "Ngoại công +8 – +17, Nội công +5 – +9", "Ngoại phòng +8, Nội phòng
        /// +8"; món không có số nào tăng theo cường hóa thì ghi rõ
        /// </summary>
        static string GainText(Item it)
        {
            var d = Items.EnhNextGain(it); if (d == null) return "";
            var x = d.Value; var parts = new List<string>();
            void R(string n, double lo, double hi) { if (lo > 0 || hi > 0) parts.Add(hi != lo ? $"{n} +{Fmt.Num(lo)} – +{Fmt.Num(hi)}" : $"{n} +{Fmt.Num(hi)}"); }
            R("Ngoại công", x.PMin, x.PMax); R("Nội công", x.MMin, x.MMax); R("Ngoại phòng", x.PDef, x.PDef); R("Nội phòng", x.MDef, x.MDef);
            R("Công lực", x.Atk, x.Atk); R("Phòng thủ", x.Def, x.Def); R("Sinh lực", x.Hp, x.Hp);
            return parts.Count > 0 ? string.Join(", ", parts) : "chỉ số gốc không đổi";
        }

        /// <summary>Dòng một món: tên màu phẩm chất, dòng phụ bên dưới; nút, giá thêm vào cuối</summary>
        static VisualElement Line(Item it, string sub, string subCol)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 3;
            var info = new VisualElement { pickingMode = PickingMode.Ignore }; info.style.flexGrow = 1; info.style.flexShrink = 1;
            info.Add(GearUi.Lq(GearUi.NameOf(it), it.Q, 13, true));
            info.Add(Lbl(sub, 12, subCol));
            r.Add(info);
            return r;
        }

        /// <summary>Dòng một con ngựa ở mục Sửa đồ: tên màu vàng, dòng độ bền bên dưới; nút, giá thêm vào cuối</summary>
        static VisualElement HorseLine(string name, string sub, string subCol)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 3;
            var info = new VisualElement { pickingMode = PickingMode.Ignore }; info.style.flexGrow = 1; info.style.flexShrink = 1;
            info.Add(Lbl(name, 13, GearUi.GOLD));
            info.Add(Lbl(sub, 12, subCol));
            r.Add(info);
            return r;
        }

        /// <summary>Dòng một món ở mục Cường hóa: ô đồ có tranh, viền phẩm, nhãn +N bên trái, rồi tên và hai dòng phụ; giá, nút thêm vào cuối</summary>
        static VisualElement Line(Game g, Item it, string sub, string subCol, string sub2, string sub2Col)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 6;
            var cell = GearUi.Cell(g, it, false, false, null, 56); cell.pickingMode = PickingMode.Ignore; cell.style.marginBottom = 0; cell.style.marginRight = 10; r.Add(cell);
            var info = new VisualElement { pickingMode = PickingMode.Ignore }; info.style.flexGrow = 1; info.style.flexShrink = 1;
            info.Add(GearUi.Lq(GearUi.NameOf(it), it.Q, 14, true));
            var l1 = Lbl(sub, 12, subCol); l1.style.whiteSpace = WhiteSpace.Normal; info.Add(l1);
            if (sub2 != null) info.Add(Lbl(sub2, 12, sub2Col));
            r.Add(info);
            return r;
        }
    }
}
