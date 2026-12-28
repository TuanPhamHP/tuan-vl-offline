using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>Bảng rộng khi vào tòa: Điện Lõi (bốn thẻ), Đan phòng (bốn nhóm đan), Kho, Linh dân cư (hóa sinh, danh sách), Khí Phường</summary>
    public sealed partial class TheLucView
    {
        /// <summary>Hàng thẻ tab hình (mục 4): (mã, hình, chữ, lý do khóa)</summary>
        void Tabs(params (string id, string icon, string label, string lockWhy)[] ts)
        {
            if (tab == null) tab = ts[0].id;
            var r = Row(); r.style.marginBottom = 14;
            foreach (var (id, icon, label, lk) in ts) { var k = id; r.Add(Tab(icon, label, tab == id, () => Pick(() => { tab = k; confirm = null; }), Say, lk)); }
            body.Add(r);
        }

        /* ================= Điện Lõi ================= */

        void DienPanel(Game g, TlState t)
        {
            // Lõi của cảnh đặt trên bệ của tranh Điện Lõi, tên cảnh và dòng trạng thái trên tranh
            int ri = TL.RealmIdx(t.Lvl);
            var loi = Pic($"loi_{ri + 1:00}", 300, 380); loi.style.position = Position.Absolute; loi.style.left = Length.Percent(50); loi.style.translate = new Translate(-150, 0); loi.style.top = 250; picHost.Add(loi);
            var nm = Title(TL.Realm(t.Lvl).Name, 44); nm.style.position = Position.Absolute; nm.style.left = 0; nm.style.right = 0; nm.style.top = 110; nm.style.unityTextAlign = TextAnchor.MiddleCenter;
            nm.style.unityTextOutlineColor = Color.black; nm.style.unityTextOutlineWidth = 0.3f; picHost.Add(nm);
            var sub = Txt($"Cảnh thứ {ri + 1} trong 12 · Lõi cấp {Fmt.Num(t.Lvl)}", 21, TEXT, true); sub.style.position = Position.Absolute; sub.style.left = 0; sub.style.right = 0; sub.style.top = 168;
            sub.style.unityTextAlign = TextAnchor.MiddleCenter; sub.style.unityTextOutlineColor = Color.black; sub.style.unityTextOutlineWidth = 0.3f; picHost.Add(sub);
            Tabs(("nang", "nut_nang", "Nâng Lõi", null), ("luyen", "nut_luyen", "Luyện hóa", null), ("tiem", "tt_kim_cuong", "Tiềm năng", null), ("than", "nut_ngo", "Thần thông", null));
            switch (tab)
            {
                case "luyen": Luyen(g, t); break;
                case "tiem": Tiem(g, t); break;
                case "than": Than(g, t); break;
                default: Nang(g, t); break;
            }
        }

        void Nang(Game g, TlState t)
        {
            double n = t.Lvl;
            var b1 = Block();
            if (n >= TL.CORE_MAX) { b1.Add(Title("Lõi thế giới đã tới cấp cao nhất")); body.Add(b1); return; }
            var hr = Row(); hr.style.justifyContent = Justify.SpaceBetween; hr.Add(Title($"Cấp {Fmt.Num(n)} lên cấp {Fmt.Num(n + 1)}", 26));
            int toNext = TL.REALM_SIZE - ((int)n - 1) % TL.REALM_SIZE; if (n + toNext <= TL.CORE_MAX && toNext > 1) hr.Add(Txt($"còn {toNext - 1} cấp tới {TL.REALMS[Math.Min(11, TL.RealmIdx(n) + 1)].Name}", 19, DIM));
            b1.Add(hr);
            b1.Add(Txt("Bản nguyên", 19, TEXT, true));
            var bar = Row(); bar.style.marginTop = 4; bar.style.marginBottom = 8; bar.Add(Bar(t.Uy, TL.CoreBn(n), 0, $"{Fmt.Num(Math.Floor(t.Uy))} / {Fmt.Num(TL.CoreBn(n))}")); b1.Add(bar);
            var nk = Row(); nk.style.justifyContent = Justify.SpaceBetween;
            var nl = Row(); var nkt = Txt("Nguyên khí", 19, TEXT, true); nkt.style.marginRight = 8; nl.Add(nkt); nl.Add(Txt($"{Fmt.Num(t.Lt)} / {Fmt.Num(TL.CoreNk(n))}", 19, t.Lt >= TL.CoreNk(n) ? GOOD : BAD, true)); nk.Add(nl);
            nk.Add(Txt("Lên cấp: +1 điểm tiềm năng", 19, DIM)); b1.Add(nk); body.Add(b1);
            // Lên cảnh: vật phẩm mốc (đồ chọn được), những thứ mở thêm
            if (TL.CoreMile(n))
            {
                var nx = TL.REALMS[TL.RealmIdx(n + 1)]; var b2 = Block();
                var h2 = Row(); h2.Add(Title($"Lên cảnh {nx.Name}", 24)); var hl = Txt($"  khi Lõi đạt cấp {Fmt.Num(n)}", 19, DIM); h2.Add(hl); b2.Add(h2);
                var mr = Row(true); mr.style.marginTop = 8;
                foreach (var m in g.TlCoreMile())
                {
                    double have = g.TlMileHave(m); var cell = Row(); cell.style.marginRight = 18; cell.style.marginBottom = 8;
                    Texture2D tex = m.Kind == "gear" ? (mileGear.Count > 0 ? ItemArt.Of(g.C.Bag.Find(x => x.Id == mileGear[0]), true) : null) : m.Kind == "mat" ? ItemArt.Get(ItemLooks.Goods(m.Id)?.Art, true) : null;
                    cell.Add(Cell(tex, m.Kind == "gear" ? m.Q : -1, null, 84));
                    var cc = new VisualElement(); cc.Add(Txt(Game.TlMileName(m), 19, TEXT, true)); cc.Add(Txt($"{Fmt.Num(have)} / {Fmt.Num(m.N)}", 20, have >= m.N ? GOOD : BAD, true));
                    if (m.Kind == "gear") { var ch = Txt("Chọn", 19, HOT, true); ch.pickingMode = PickingMode.Position; ch.RegisterCallback<ClickEvent>(_ => Pick(() => { tab = "chon"; })); cc.Add(ch); }
                    cell.Add(cc); mr.Add(cell);
                }
                b2.Add(mr);
                b2.Add(Txt("Mở thêm khi lên cảnh", 19, TITLE, true));
                var cr = Row(true); cr.style.marginTop = 6; var cur = TL.Realm(n);
                if (nx.Plots > cur.Plots) cr.Add(Chip($"{nx.Plots} ô ruộng")); if (nx.Disciples > cur.Disciples) cr.Add(Chip($"{nx.Disciples} linh thú")); if (nx.Beasts > cur.Beasts) cr.Add(Chip($"{nx.Beasts} chỗ nuôi"));
                foreach (var r in TL.RECIPES) if (r.MinLvl == n + 1) cr.Add(Chip(r.Name));
                foreach (var o in TL.ORES) if (o.MinLvl == n + 1) cr.Add(Chip(o.Name));
                cr.Add(Chip("1 lượt Khai ngộ")); b2.Add(cr);
                b2.Add(Txt(TL.REALM_LORE[TL.RealmIdx(n + 1)], 18, DIM)); body.Add(b2);
            }
            var why = g.TlCoreUpWhy(mileGear.Count > 0 ? mileGear : null);
            var fr = Row(); fr.style.justifyContent = Justify.SpaceBetween; fr.style.alignItems = Align.FlexEnd;
            double lack = TL.CoreBn(n) - t.Uy;
            fr.Add(Txt(why == null ? "Đủ điều kiện nâng Lõi." : lack > 0 ? $"Thiếu {Fmt.Num(Math.Ceiling(lack))} bản nguyên. Luyện hóa thêm đồ để đủ." : why, 19, why == null ? GOOD : TEXT));
            var br = Row(); br.Add(IconBtn("nut_luyen", "Luyện", () => Pick(() => tab = "luyen"), Say, main: lack > 0));
            br.Add(IconBtn("nut_nang", "Nâng", () => Do(() => { var r = g.TlCoreUp(mileGear.Count > 0 ? new List<double>(mileGear) : null); if (r == null) mileGear.Clear(); return r; }, "Lõi thế giới đã lên cấp."), Say, main: why == null, lockWhy: why));
            fr.Add(br); body.Add(fr);
            if (tab == "chon") { }
        }

        void Luyen(Game g, TlState t)
        {
            var bag = g.C.Bag.FindAll(it => it != null); bag.Sort((x, y) => TL.RefineValue(y).CompareTo(TL.RefineValue(x)));
            double gain = 0; foreach (var it in bag) if (it.Q <= 2) gain += TL.RefineValue(it);
            double need = t.Lvl < TL.CORE_MAX ? TL.CoreBn(t.Lvl) : t.Uy;
            var b1 = Block(); b1.Add(Txt("Bản nguyên", 19, TEXT, true));
            var br = Row(); br.style.marginTop = 4; br.Add(Bar(t.Uy, need, gain, $"{Fmt.Num(Math.Floor(t.Uy))} (+{Fmt.Num(gain)}) / {Fmt.Num(need)}")); b1.Add(br);
            b1.Add(Txt("Phần vàng là số sẽ nhận khi luyện hết đồ Thường, Tốt, Hiếm trong túi.", 18, DIM)); body.Add(b1);
            var grid = Row(true);
            for (int i = 0; i < bag.Count && i < 30; i++)
            {
                var it = bag[i]; double id = it.Id, v = TL.RefineValue(it), nk = TL.RefineNk(it);
                var col = new VisualElement(); col.style.alignItems = Align.Center; col.style.width = 104;
                var cell = Cell(ItemArt.Of(it, true), it.Q, "+" + Fmt.Num(v), 92, confirm == "lh_" + id); col.Add(cell);
                cell.RegisterCallback<ClickEvent>(_ =>
                {
                    if (it.Q >= 3 && confirm != "lh_" + id) { confirm = "lh_" + id; Say($"Chạm lần nữa để luyện hóa {Items.ItemName(it)} ({Items.Q_NAME[(int)it.Q]}), được thêm {Fmt.Num(nk)} nguyên khí."); shownRev = -1; return; }
                    confirm = null; Do(() => g.TlRefine(id), $"Bản nguyên +{Fmt.Num(v)}" + (nk > 0 ? $", nguyên khí +{Fmt.Num(nk)}." : "."));
                });
                grid.Add(col);
            }
            if (bag.Count == 0) grid.Add(Txt("Túi không có trang bị.", 19, DIM));
            body.Add(grid);
            var r = Row(true); r.style.justifyContent = Justify.FlexEnd;
            for (int q = 0; q <= 2; q++)
            {
                int qq = q; double cnt = 0, sum = 0; foreach (var it in bag) if (it.Q <= q) { cnt++; sum += TL.RefineValue(it); }
                r.Add(Confirm("lh_q" + q, "nut_luyen", "Tới " + Items.Q_NAME[q], $"Bấm lần nữa: luyện hóa {Fmt.Num(cnt)} món (+{Fmt.Num(sum)} bản nguyên)", () => { var (n2, bn) = g.TlRefineBag(qq); return n2 > 0 ? null : "Không có món nào."; }, q == 2));
            }
            body.Add(r);
            body.Add(Txt("Bản nguyên một món = cấp × hệ số bậc (Thường 1, Tốt 3, Hiếm 10, Cực phẩm 40, Thần binh 200) × (1 + 0,1 × cường hóa). Từ Cực phẩm hỏi lại một lần; Cực phẩm thêm {Fmt.Num(TL.REFINE_NK[3])} nguyên khí, Thần binh thêm {Fmt.Num(TL.REFINE_NK[4])} nguyên khí và 1 lượt Khai ngộ.", 17, DIM));
        }

        readonly Dictionary<string, double> tiemAdd = new Dictionary<string, double>();
        void Tiem(Game g, TlState t)
        {
            var c = g.C; double pts = c.AttrPts, used = 0; foreach (var v in tiemAdd.Values) used += v;
            var b1 = Block(); var hr = Row(); hr.style.justifyContent = Justify.SpaceBetween;
            hr.Add(Title($"Điểm tiềm năng còn {Fmt.Num(pts - used)}", 26)); hr.Add(Txt($"Lõi đã cho {Fmt.Num(t.Pts)} · Ngộ Đạo Đan {Fmt.Num(t.Ngo)}/{Fmt.Num(TL.NGO_MAX)}", 19, DIM)); b1.Add(hr); body.Add(b1);
            foreach (var k in Attrs.ATTR_IDS)
            {
                var d = Attrs.ATTRS[k]; if (d == null || !Attrs.Allocatable(k)) continue; var key = k; tiemAdd.TryGetValue(k, out double add);
                var r = Row(); r.style.marginBottom = 8; r.style.backgroundColor = C(BLOCK); Ui.Radius(r, 10); r.style.paddingLeft = 16; r.style.paddingRight = 8; r.style.height = 62;
                var nl = Txt(d.Name, 21, TEXT, true); nl.style.flexGrow = 1; r.Add(nl);
                r.Add(Txt(Fmt.Num(c.Attr[k]) + (add > 0 ? $" +{Fmt.Num(add)}" : ""), 21, add > 0 ? GOOD : HOT, true));
                foreach (var (lbl, n) in new[] { ("−", -1.0), ("+1", 1.0), ("+5", 5.0) })
                {
                    var nn = n; var b = Ui.Btn(lbl, () => Pick(() => { tiemAdd.TryGetValue(key, out double a); double left = pts - used; double v = Math.Max(0, Math.Min(a + nn, a + left)); if (v <= 0) tiemAdd.Remove(key); else tiemAdd[key] = v; }), "#2a2650", 20);
                    b.style.minWidth = 56; r.Add(b);
                }
                body.Add(r);
            }
            Btns(IconBtn("nut_nho", "Bỏ", () => Pick(() => tiemAdd.Clear()), Say),
                 IconBtn("nut_nang", "Xác nhận", () => Pick(() => { foreach (var kv in tiemAdd) g.AddAttr(kv.Key, kv.Value); tiemAdd.Clear(); Say("Đã cộng tiềm năng."); }), Say, main: used > 0, lockWhy: used > 0 ? null : "Chưa cộng điểm nào."));
            body.Add(Txt("Điểm chỉ cộng khi bấm Xác nhận. Mỗi cấp Lõi cho 1 điểm.", 17, DIM));
        }

        string thanSel;
        void Than(Game g, TlState t)
        {
            var sr = Row(true); sr.style.marginBottom = 10; sr.Add(Txt("Đang vận", 21, TITLE, true));
            for (int i = 0; i < TL.THAN_SLOTS; i++)
            {
                var chip = Row(); chip.pickingMode = PickingMode.Position; chip.style.marginLeft = 10; chip.style.height = 58; chip.style.paddingRight = 14; chip.style.backgroundColor = C(BLOCK);
                Ui.Border(chip, i < t.Slots.Count ? EDGE : BLOCK_EDGE, 1, 1.5f); Ui.Radius(chip, 12);
                if (i < t.Slots.Count) { var d = TL.Than(t.Slots[i]); chip.Add(Pic("tt_" + d.Id, 50, 50)); chip.Add(Txt(d.Name, 19, TEXT, true)); var id = d.Id; chip.RegisterCallback<ClickEvent>(_ => Do(() => g.TlSlot(id, false), $"Thôi vận {d.Name}.")); }
                else { var e = new VisualElement(); e.style.width = 46; e.style.height = 46; Ui.Radius(e, 23); Ui.Border(e, BLOCK_EDGE, 1, 2); e.style.marginLeft = 4; chip.Add(e); chip.Add(Txt(" Ô trống", 19, DIM)); }
                sr.Add(chip);
            }
            body.Add(sr);
            var grid = Row(true);
            foreach (var d in TL.THAN)
            {
                double lv = t.Than[d.Id], mn = t.Manh[d.Id]; bool has = lv >= 1, on = t.Slots.Contains(d.Id); int cost = TL.ThanCost(lv); bool up = has && lv < TL.THAN_MAX && mn >= cost;
                var card = Row(); card.pickingMode = PickingMode.Position; card.style.width = 300; card.style.height = 92; card.style.marginRight = 10; card.style.marginBottom = 10;
                card.style.backgroundColor = C(BLOCK); Ui.Border(card, on ? EDGE : up ? GOOD : BLOCK_EDGE, 1, on || up ? 2 : 1.5f); Ui.Radius(card, 12); card.style.paddingLeft = 8;
                var ic = Pic("tt_" + d.Id, 66, 66); Ui.Radius(ic, 33); if (!has) { ic.style.opacity = 0.35f; } card.Add(ic);
                var cc = new VisualElement(); cc.style.marginLeft = 8; cc.style.flexShrink = 1;
                var nr = Row(); nr.Add(Txt(d.Name, 19, has ? TEXT : DIM, true)); if (has) nr.Add(Txt(" " + Fmt.Num(lv), 19, TITLE, true)); cc.Add(nr);
                cc.Add(Txt(has ? $"{d.Desc} +{TL.Pct(d.Per * lv)}" : "Chưa khai ngộ", 17, DIM));
                if (has) cc.Add(Txt(lv >= TL.THAN_MAX ? "cấp tối đa" : $"mảnh {Fmt.Num(mn)}/{cost}", 17, up ? GOOD : DIM));
                card.Add(cc);
                var id = d.Id; card.RegisterCallback<ClickEvent>(_ => Pick(() => thanSel = thanSel == id ? null : id));
                grid.Add(card);
            }
            body.Add(grid);
            if (thanSel != null && TL.Than(thanSel) is TlThanDef sd)
            {
                double lv = t.Than[sd.Id]; var b = Block(); b.Add(Title(sd.Name + (lv >= 1 ? $" · cấp {Fmt.Num(lv)}" : ""), 22)); b.Add(Txt(sd.Lore, 18, DIM));
                var r = Row(); r.style.justifyContent = Justify.FlexEnd;
                if (lv >= 1)
                {
                    bool on = t.Slots.Contains(sd.Id);
                    r.Add(IconBtn("nut_ngo", on ? "Thôi vận" : "Vận", () => Do(() => g.TlSlot(sd.Id, !on)), Say, main: !on));
                    r.Add(IconBtn("nut_nang", "Lên cấp", () => Do(() => g.TlThanUp(sd.Id), $"{sd.Name} lên cấp."), Say, main: g.TlThanUpWhy(sd.Id) == null, lockWhy: g.TlThanUpWhy(sd.Id)));
                }
                b.Add(r); body.Add(b);
            }
            var kb = Block(); var kr = Row(); kr.style.justifyContent = Justify.SpaceBetween;
            var kc = new VisualElement(); kc.style.flexShrink = 1;
            var kt = Row(); kt.Add(Txt("Khai ngộ ", 21, TEXT, true)); kt.Add(Txt(t.Rolls >= 1 ? $"{Fmt.Num(t.Rolls)} lượt miễn phí" : "hết lượt", 21, t.Rolls >= 1 ? GOOD : DIM, true)); kc.Add(kt);
            kc.Add(Txt($"Hết lượt thì đổi {Fmt.Num(g.TlRollPrice())} bản nguyên, mỗi lượt sau trong ngày gấp đôi.", 18, DIM)); kr.Add(kc);
            var bb = Row();
            if (t.Rolls < 1) bb.Add(IconBtn("tien_ban_nguyen", "Đổi", () => Do(() => g.TlBuyRoll(), "Được 1 lượt Khai ngộ."), Say, lockWhy: g.TlBuyRollWhy(), full: $"Đổi {Fmt.Num(g.TlRollPrice())} bản nguyên lấy 1 lượt"));
            bb.Add(IconBtn("nut_ngo", "Khai ngộ", () => Do(() =>
            {
                var r = g.TlKhaiNgo(out var got, out bool learned); if (r != null) return r;
                var d = TL.Than(got); Say(learned ? $"Lĩnh hội {d.Name}!" : $"Được 1 mảnh {d.Name}."); thanSel = got; return null;
            }), Say, main: t.Rolls >= 1, lockWhy: g.TlKhaiNgoWhy()));
            kr.Add(bb); kb.Add(kr); body.Add(kb);
        }

        /* ================= Đan phòng ================= */

        static string GroupOf(TlRecipeDef r) => r.Use == "xp" || r.Use == "mp" || r.Use == null ? "tuvi" : r.Use == "pts" ? "ngo" : r.Stat == "hp" || r.Stat == "mp" || r.Stat == "hpReg" || r.Stat == "mpReg" ? "sinh" : "the";

        void DanPanel(Game g, TlState t)
        {
            bool on = t.Brew != null;
            if (on)
            {
                var rd0 = TL.Recipe(t.Brew.Recipe); var b = Block();
                b.Add(Title($"Đang luyện {rd0.Name}")); b.Add(Txt($"{TL.Fire(t.Brew.Fire).Name}" + (t.Brew.Extra != null ? $" · dẫn dược {TL.Good(t.Brew.Extra).Name}" : "") + $" · còn {Fmt.Num(t.Brew.Days)} ngày", 20));
                b.Add(Txt("Kết quả đã định lúc khai lò. Hủy mẻ thì mất nguyên liệu, không có kinh nghiệm.", 18, DIM)); body.Add(b);
                Btns(Confirm("huy_me", "nut_nho", "Hủy mẻ", "Bấm lần nữa: hủy mẻ, mất nguyên liệu", () => g.TlBrewCancel()));
                return;
            }
            Tabs(("tuvi", "dan_tu_vi_dan", "Tu vi", null), ("sinh", "dan_huyet_khi_dan", "Sinh lực", null), ("the", "dan_kim_cot_dan", "Thể chất", null), ("ngo", "dan_tieu_ngo_dao_dan", "Ngộ đạo", null));
            var rs = Row(true);
            foreach (var r in TL.RECIPES)
            {
                if (GroupOf(r) != tab) continue;
                var rid = r.Id; bool open = r.MinLvl <= t.Lvl, learned = t.Recipes.Contains(rid);
                var col = new VisualElement(); col.style.alignItems = Align.Center; col.style.width = 112; col.style.marginBottom = 6;
                var cell = Cell(TtgArt.Tex("dan_" + rid), -1, learned ? null : open ? Fmt.Num(r.Buy) : "🔒", 92, recipe == rid); if (!open) cell.style.opacity = 0.4f;
                cell.RegisterCallback<ClickEvent>(_ =>
                {
                    if (!open) { Say($"{r.Name} mở khi Lõi tới {TL.CoreName(r.MinLvl)}."); return; }
                    if (!learned) { Do(() => g.TlBuyRecipe(rid), $"Đã học đan phương {r.Name}."); return; }
                    Pick(() => recipe = rid);
                });
                col.Add(cell); var nm = Txt(r.Name, 17, learned ? TEXT : DIM, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; col.Add(nm);
                if (r.Use == "stat") { var bar = Bar(t.Pill[r.Stat], TL.PILL_CAP, 0, null, 8); bar.style.width = 90; bar.style.flexGrow = 0; bar.style.marginTop = 3; col.Add(bar); }
                rs.Add(col);
            }
            body.Add(rs);
            // Đan đang chọn không thuộc nhóm đang mở thì lấy đan đã học đầu tiên của nhóm
            if (!t.Recipes.Contains(recipe) || TL.Recipe(recipe).MinLvl > t.Lvl || GroupOf(TL.Recipe(recipe)) != tab)
            { var first = Array.Find(TL.RECIPES, r => GroupOf(r) == tab && t.Recipes.Contains(r.Id) && r.MinLvl <= t.Lvl); recipe = first?.Id ?? (t.Recipes.Contains(recipe) ? recipe : "hoi_khi_dan"); }
            var rd = TL.Recipe(recipe); var mc = TL.Crop(rd.Main.Crop);
            var b1 = Block();
            var hd = Row(); hd.Add(Pic("dan_" + rd.Id, 72, 72)); var hc = new VisualElement(); hc.style.marginLeft = 10; hc.style.flexShrink = 1;
            hc.Add(Title(rd.Name, 24)); if (rd.Alt != null) hc.Add(Txt(rd.Alt, 17, DIM)); if (rd.Use != null) hc.Add(Txt(TL.RecipeUse(rd), 18, HOT));
            if (rd.Use == "stat") hc.Add(Txt($"Đã cộng {TL.Pct(t.Pill[rd.Stat])} / {TL.Pct(TL.PILL_CAP)}", 18, DIM)); hd.Add(hc); b1.Add(hd);
            if (rd.Lore != null) b1.Add(Txt(rd.Lore, 17, DIM));
            body.Add(b1);
            var b2 = Block(); b2.Add(Txt($"Chủ dược {mc.Name} ×{rd.Main.N}", 19, TITLE, true));
            var gr = Row(true); gr.style.marginTop = 6;
            for (int k = 0; k < TL.GRADES.Length; k++)
            {
                int kk = k; double have = g.TlCount(TL.HerbKey(mc.Id, k));
                var cell = Cell(TtgArt.Tex("duoc_" + mc.Id), k, Fmt.Num(have), 84, grade == k); cell.RegisterCallback<ClickEvent>(_ => Pick(() => grade = kk)); gr.Add(cell);
            }
            b2.Add(gr);
            if (rd.Others.Length > 0)
            {
                var parts = new List<string>(); foreach (var o in rd.Others) { var oc = TL.Crop(o.Crop); double hv = 0; for (int k = 0; k < TL.GRADES.Length; k++) hv += g.TlCount(TL.HerbKey(oc.Id, k)); parts.Add($"{oc.Name} ×{o.N} (có {Fmt.Num(hv)})"); }
                b2.Add(Txt("Phụ: " + string.Join(", ", parts), 18, DIM));
            }
            var fr = Row(true); fr.style.marginTop = 8; fr.Add(Txt("Hỏa hầu ", 19, TEXT, true));
            foreach (var f in TL.FIRES) { var fid = f.Id; var b = Ui.Btn($"{f.Name} ({(f.Rate >= 0 ? "+" : "")}{Fmt.Num(f.Rate)}%, +{Fmt.Num(f.Pts)})", () => Pick(() => fire = fid), fire == fid ? "#1f4a5c" : "#2a2650", 18); fr.Add(b); }
            b2.Add(fr);
            var xr = Row(true); xr.Add(Txt("Dẫn dược ", 19, TEXT, true)); xr.Add(Ui.Btn("Không", () => Pick(() => extra = null), extra == null ? "#1f4a5c" : "#2a2650", 18));
            foreach (var gd in TL.GOODS) { if (gd.Rate <= 0 && gd.Pts <= 0) continue; var gid = gd.Id; xr.Add(Ui.Btn($"{gd.Name} ({Fmt.Num(g.TlCount(TL.GoodKey(gid)))})", () => Pick(() => extra = gid), extra == gid ? "#1f4a5c" : "#2a2650", 18)); }
            b2.Add(xr); body.Add(b2);
            var (rate, qs) = g.TlOdds(recipe, grade, fire, extra);
            var odds = new List<string>(); for (int k = 0; k < qs.Length; k++) odds.Add($"{TL.QUALS[k].Name} {Math.Round(qs[k] * 100)}%");
            body.Add(Txt(rd.Rare > 0 ? $"Chỉ thành khi đạt Cực phẩm, rồi còn {TL.Pct(rd.Rare)} nữa. Tỷ lệ thành lúc này {TL.Pct(rate / 100)}." : $"Tỷ lệ thành {Fmt.Num(rate)}% · {string.Join(" · ", odds)}", 19, TITLE, true));
            var why = g.TlBrewWhy(recipe, grade, fire, extra);
            var fb = Btns(IconBtn("nut_lo", "Khai lò", () => Do(() => g.TlBrewStart(recipe, grade, fire, extra), "Đã khai lò."), Say, main: why == null, lockWhy: why, full: $"Khai lò ({rd.Days} ngày, {rd.Out} viên)"));
            if (t.Furnace < TL.FURNACES.Length && !TL.FURNACES[(int)t.Furnace].Locked)
            { var nf = TL.FURNACES[(int)t.Furnace]; fb.Insert(0, IconBtn("nut_nang", "Nâng lò", () => Do(() => g.TlUpgradeFurnace()), Say, full: $"Nâng lò cấp {nf.Lvl} ({Fmt.Num(nf.Price)} nguyên khí, +{Fmt.Num(nf.Bonus)}%)")); }
            body.Add(Txt($"Nghề luyện đan cấp {Fmt.Num(t.Craft)} ({Fmt.Num(t.CraftExp)}/{Fmt.Num(TL.EXP_NEED * t.Craft)}) · lò cấp {Fmt.Num(t.Furnace)}", 17, DIM));
        }

        /* ================= Kho ================= */

        void KhoPanel(Game g, TlState t)
        {
            Tabs(("do", "nut_kho", "Kho", null), ("hat", "hat_thanh_linh_thao", "Hạt giống", null));
            if (tab == "hat")
            {
                var gr = Row(true);
                foreach (var cd in TL.CROPS)
                {
                    if (cd.MinLvl > t.Lvl) continue; var key = TL.SeedKey(cd.Id); var cid = cd.Id;
                    var col = new VisualElement(); col.style.alignItems = Align.Center; col.style.width = 112;
                    var cell = Cell(TtgArt.Tex(key), -1, Fmt.Num(t.Store[key]), 92); col.Add(cell); col.Add(Txt(cd.Name, 17, TEXT, true));
                    var b = Ui.Btn($"Mua 5 ({Fmt.Num(cd.Seed * 5)})", () => Do(() => g.TlBuySeed(cid, 5), $"Đã mua 5 hạt {cd.Name}."), "#2a2650", 17); col.Add(b); gr.Add(col);
                }
                body.Add(gr);
                var ab = Row(); ab.Add(Txt("Linh thú tự mua hạt khi hết ", 19)); ab.Add(Ui.Btn(t.AutoBuy ? "Đang bật" : "Đang tắt", () => Do(() => { g.TlSetAutoBuy(!t.AutoBuy); return null; }), t.AutoBuy ? "#1f5a3c" : "#5a2a1a", 18)); body.Add(ab);
                return;
            }
            var keys = t.Store.Keys(); keys.RemoveAll(k => k.StartsWith("hat_")); keys.Sort(string.CompareOrdinal);
            if (selKey == null || t.Store[selKey] < 1) selKey = keys.Count > 0 ? keys[0] : null;
            var grid = Row(true);
            foreach (var k in keys)
            {
                var kk = k; var cell = Cell(ArtOf(k), QOf(k) >= 0 ? QOf(k) : -1, Fmt.Num(t.Store[k]), 88, k == selKey);
                cell.RegisterCallback<ClickEvent>(_ => Pick(() => selKey = kk)); grid.Add(cell);
            }
            if (keys.Count == 0) grid.Add(Txt("Kho còn trống: thu hoạch, hái thuốc, luyện đan rồi đồ sẽ về đây.", 19, DIM));
            body.Add(grid);
            if (selKey == null) return;
            var key2 = selKey; double have = t.Store[key2], price = TL.SellPrice(key2), rv = Game.TlRefineStoreValue(key2);
            var (rid, q) = TL.Split(key2); var rd = TL.Recipe(rid);
            var b1 = Block(); var hr = Row(); hr.Add(Cell(ArtOf(key2), q >= 0 ? q : -1, null, 96));
            var hc = new VisualElement(); hc.style.marginLeft = 12; hc.style.flexShrink = 1; hc.Add(Title(TL.ItemName(key2), 22));
            string alt = rd?.Alt ?? TL.Crop(rid)?.Alt ?? (key2.StartsWith("kh_") ? TL.Ore(key2.Substring(3))?.Alt : null); if (alt != null) hc.Add(Txt(alt, 17, DIM));
            if (rd?.Use != null) hc.Add(Txt(TL.UseLine(TL.BagId(rid, Math.Max(0, q))), 18, HOT));
            string lore = rd?.Lore ?? TL.Crop(rid)?.Lore ?? (key2.StartsWith("kh_") ? TL.Ore(key2.Substring(3))?.Lore : key2.StartsWith("sv_") ? TL.Good(key2.Substring(3))?.Lore : null); if (lore != null) hc.Add(Txt(lore, 17, DIM));
            hc.Add(Txt($"Có {Fmt.Num(have)}" + (price > 0 ? $" · bán {Fmt.Num(price)} nguyên khí" : "") + (rv > 0 ? $" · luyện +{Fmt.Num(rv)} bản nguyên" : ""), 18));
            hr.Add(hc); b1.Add(hr); body.Add(b1);
            var bs = Row(true); bs.style.justifyContent = Justify.FlexEnd;
            if (rd?.Use != null && Array.IndexOf(TL.BAG_RECIPES, rid) >= 0)
            {
                bs.Add(IconBtn("nut_uong", "Uống", () => Do(() => { var r = g.TlTakeOut(key2, 1); if (r != null) return r; return g.UseGoods(TL.BagId(rid, q)) ? null : g.UseGoodsWhy(TL.BagId(rid, q)); }, "Đã dùng."), Say, main: true, full: "Lấy 1 viên ra túi rồi dùng ngay"));
                bs.Add(IconBtn("nut_tui", "Lấy", () => Do(() => g.TlTakeOut(key2, have), "Đã cất vào túi đồ."), Say, full: "Lấy hết ra túi"));
            }
            if (rv > 0) bs.Add(IconBtn("nut_luyen", "Luyện", () => Do(() => g.TlRefineStore(key2, have), $"Bản nguyên +{Fmt.Num(rv * have)}."), Say, full: $"Luyện hóa hết (+{Fmt.Num(rv * have)} bản nguyên)"));
            if (price > 0) bs.Add(Confirm("ban_" + key2, "nut_ban", "Bán", $"Bấm lần nữa: bán hết được {Fmt.Num(price * have)} nguyên khí", () => g.TlSell(key2, have)));
            body.Add(bs);
        }

        /* ================= Tổ Linh Thú (giao-dien/linh-thu.md mục 7) ================= */

        /// <summary>Màu viền, nền thẻ con lười và con sắp lười (mục 7)</summary>
        const string LAZY_EDGE = "#ff6a5a", LAZY_BG = "#2b1530", WARN_EDGE = "#ffb13d";
        /// <summary>Câu thoại cho ngay sau khi cho ăn (con, câu); bảng dựng lại thì vẫn giữ tới khi chọn con khác</summary>
        double talkDisc = -1; string talkLine;

        /// <summary>
        /// Tổ Linh Thú: thẻ Hóa sinh và thẻ Linh thú (danh sách cả đàn, chạm một ô thì thẻ một con), công tắc Tự cho ăn ở góc phải hàng thẻ
        /// vì áp cho cả đàn
        /// </summary>
        void DetuPanel(Game g, TlState t)
        {
            var lv = TL.Realm(t.Lvl); int lazy = 0, warn = 0;
            foreach (var d in t.Disciples) { if (d.Loyal <= 0) lazy++; else if (d.Loyal < TL.LOYAL_WARN) warn++; }
            var cap = Txt($"{t.Disciples.Count}/{lv.Disciples} linh thú" + (lazy > 0 ? $" · {lazy} con đang lười" : ""), 21, lazy > 0 ? LAZY_EDGE : TEXT, true);
            cap.style.position = Position.Absolute; cap.style.left = 0; cap.style.right = 0; cap.style.top = 168;
            cap.style.unityTextAlign = TextAnchor.MiddleCenter; cap.style.unityTextOutlineColor = Color.black; cap.style.unityTextOutlineWidth = 0.3f; picHost.Add(cap);
            if (showCandidates) { tab = "hoa"; showCandidates = false; }
            if (selDisc >= 0 && tab == null) tab = "the";
            if (tab == null) tab = "ds";
            var tr = Row(); tr.style.marginBottom = 10; tr.style.alignItems = Align.Center;
            tr.Add(Tab("nut_hoa", "Hóa sinh", tab == "hoa", () => Pick(() => { tab = "hoa"; confirm = null; }), Say));
            tr.Add(Tab("linhthu_cao", "Linh thú", tab != "hoa", () => Pick(() => { tab = "ds"; confirm = null; }), Say));
            tr.Add(FeedSwitch(g, t, true)); body.Add(tr);
            if (tab == "hoa") { Candidates(g, t, lv); return; }
            var sd = TlDiscOf(t, selDisc);
            if (tab == "the" && sd != null) { DiscCard(g, t, sd); return; }
            tab = "ds"; DiscGrid(g, t, lv, lazy, warn);
        }

        /// <summary>Cả đàn theo chăm chỉ tăng dần (con lười, sắp lười đứng trước), cùng chăm chỉ thì theo thứ tự vào tổ</summary>
        static List<TlDisciple> Herd(TlState t)
        {
            var r = new List<TlDisciple>(t.Disciples); var at = new Dictionary<double, int>();
            for (int i = 0; i < r.Count; i++) at[r[i].Id] = i;
            r.Sort((a, b) => a.Loyal != b.Loyal ? a.Loyal.CompareTo(b.Loyal) : at[a.Id].CompareTo(at[b.Id]));
            return r;
        }

        static string KindName(TlDisciple d) => TL.Kind(d.Kind)?.Name ?? "";

        /// <summary>Công tắc Tự cho ăn: ấn tranh, chữ trạng thái, viên gạt; head là bản to ở hàng thẻ, không thì dòng nhỏ dưới hàng món ăn</summary>
        VisualElement FeedSwitch(Game g, TlState t, bool head)
        {
            var b = new VisualElement { pickingMode = PickingMode.Position }; b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center;
            if (head) { b.style.width = 320; b.style.height = 84; b.style.marginLeft = 5; b.style.paddingLeft = 10; b.style.paddingRight = 12; b.style.backgroundColor = C(BLOCK); Ui.Border(b, BLOCK_EDGE, 1, 1.5f); Ui.Radius(b, 10); }
            else b.style.marginTop = 8;
            b.Add(Pic("nut_tu_cho_an", head ? 60 : 40, head ? 60 : 40));
            var tc = new VisualElement(); tc.style.flexGrow = 1; tc.style.flexShrink = 1; tc.style.marginLeft = 8;
            string at = $"dưới {Fmt.Num(TL.AUTO_FEED_AT)}";
            if (head) { tc.Add(Txt("Tự cho ăn", 20, TEXT, true)); tc.Add(Txt((t.AutoFeed ? "đang bật" : "đang tắt") + " · " + at, 17, DIM)); }
            else tc.Add(Txt($"Tự cho ăn cả đàn, con nào {at} thì ăn món rẻ nhất", 17, TEXT));
            b.Add(tc);
            var sw = new VisualElement { pickingMode = PickingMode.Ignore }; sw.style.width = 64; sw.style.height = 32; sw.style.flexShrink = 0; Ui.Radius(sw, 16);
            sw.style.backgroundColor = C(t.AutoFeed ? "#2f9e6a" : "#2a2550"); Ui.Border(sw, BLOCK_EDGE, 1, 1.5f);
            var knob = new VisualElement { pickingMode = PickingMode.Ignore }; knob.style.position = Position.Absolute; knob.style.width = 26; knob.style.height = 26; knob.style.top = 2;
            knob.style.left = t.AutoFeed ? 34 : 3; knob.style.backgroundColor = C("#f2ead8"); Ui.Radius(knob, 13); sw.Add(knob); b.Add(sw);
            b.RegisterCallback<ClickEvent>(_ => Do(() => { g.TlSetAutoFeed(!t.AutoFeed); return null; }, t.AutoFeed ? "Đã tắt tự cho ăn." : "Đã bật tự cho ăn."));
            return b;
        }

        /// <summary>Thanh chăm chỉ có số: xanh từ AUTO_FEED_AT, vàng dưới mốc đó, đỏ dưới LOYAL_WARN</summary>
        static VisualElement DiligBar(double v, float h = 24)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.height = h; e.style.flexGrow = 1; e.style.backgroundColor = C("#07061a"); Ui.Radius(e, h / 2); Ui.Border(e, BLOCK_EDGE, 1, 1.5f);
            string col = v >= TL.AUTO_FEED_AT ? "#4fd08a" : v >= TL.LOYAL_WARN ? "#e8c46a" : "#ff5a4a";
            var f = new VisualElement { pickingMode = PickingMode.Ignore }; f.style.position = Position.Absolute; f.style.left = 0; f.style.top = 0; f.style.bottom = 0;
            f.style.width = Length.Percent(Mathf.Clamp01((float)(v / TL.LOYAL_MAX)) * 100); f.style.backgroundColor = C(col); f.style.borderTopLeftRadius = f.style.borderBottomLeftRadius = h / 2; e.Add(f);
            var l = Ui.Lbl(Fmt.Num(v), FS_MIN, "#ffffff", true); l.style.position = Position.Absolute; l.style.left = 0; l.style.right = 0; l.style.top = 0; l.style.bottom = 0;
            l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.3f; e.Add(l);
            return e;
        }

        /// <summary>Huy hiệu cấp: tranh huy_hieu_cap, số cấp giữa huy hiệu</summary>
        static VisualElement LvBadge(double lvl, float size)
        {
            var b = Pic("huy_hieu_cap", size, size); b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var l = Ui.Lbl(Fmt.Num(lvl), Math.Max(FS_MIN, (int)(size * 0.42f)), "#fff3d6", true); l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.3f; b.Add(l);
            return b;
        }

        /// <summary>Danh sách cả đàn: lưới 4 cột, con chăm chỉ thấp đứng trước; dòng trên đếm con lười, sắp lười</summary>
        void DiscGrid(Game g, TlState t, TlRealmDef lv, int lazy, int warn)
        {
            if (t.Disciples.Count == 0) { body.Add(Txt("Tổ còn trống. Sang thẻ Hóa sinh để giữ lại một con.", 19, DIM)); return; }
            var hr = Row(); hr.style.alignItems = Align.Center; hr.style.marginBottom = 8;
            hr.Add(Txt($"{t.Disciples.Count}/{lv.Disciples}", 24, TITLE, true));
            if (lazy > 0) { var l = Txt($"  {lazy} con lười, cần cho ăn", 19, LAZY_EDGE, true); hr.Add(l); }
            if (warn > 0) { var l = Txt($"{(lazy > 0 ? " ·" : "")}  {warn} con sắp lười", 19, WARN_EDGE, true); hr.Add(l); }
            var sp = new VisualElement(); sp.style.flexGrow = 1; hr.Add(sp); hr.Add(Txt("Con chăm chỉ thấp đứng trước", 17, DIM));
            body.Add(hr);
            var grid = Row(true);
            foreach (var d in Herd(t)) grid.Add(DiscTile(d));
            body.Add(grid);
        }

        /// <summary>Một ô của danh sách: huy hiệu cấp, đồ nghề của việc, chân dung (lười thì khung ngủ mờ, ấn an_luoi, zzz), tên, việc, thanh chăm chỉ</summary>
        VisualElement DiscTile(TlDisciple d)
        {
            bool lazy = d.Loyal <= 0, warn = !lazy && d.Loyal < TL.LOYAL_WARN; var id = d.Id; string kind = d.Kind ?? TL.KindOf(d.Id);
            var c = new VisualElement { pickingMode = PickingMode.Position }; c.style.width = 226; c.style.marginRight = 10; c.style.marginBottom = 10;
            c.style.paddingLeft = c.style.paddingRight = 10; c.style.paddingTop = 8; c.style.paddingBottom = 10;
            c.style.backgroundColor = C(lazy ? LAZY_BG : BLOCK); Ui.Border(c, lazy ? LAZY_EDGE : warn ? WARN_EDGE : BLOCK_EDGE, 1, lazy || warn ? 2.5f : 1.5f); Ui.Radius(c, 12);
            var art = new VisualElement { pickingMode = PickingMode.Ignore }; art.style.height = 130; art.style.alignItems = Align.Center; art.style.justifyContent = Justify.Center;
            var pic = Pic(lazy ? $"linhthu_{kind}_luoi" : $"linhthu_{kind}", 170, 126); if (lazy) pic.style.opacity = 0.6f; art.Add(pic);
            if (lazy)
            {
                var z = Pic("zzz", 54, 54); z.style.position = Position.Absolute; z.style.left = 6; z.style.top = 22; art.Add(z);
                var s = Pic("an_luoi", 62, 62); s.style.position = Position.Absolute; s.style.right = -2; s.style.top = 28; art.Add(s);
            }
            var lb = LvBadge(d.Lvl, 46); lb.style.position = Position.Absolute; lb.style.left = -4; lb.style.top = -2; art.Add(lb);
            if (JobIcon(d.Job) is string ic) { var j = Pic(ic, 36, 36); j.style.position = Position.Absolute; j.style.right = 0; j.style.top = 0; art.Add(j); }
            c.Add(art);
            var nr = Row(); nr.style.justifyContent = Justify.SpaceBetween; nr.style.alignItems = Align.Center; nr.style.marginTop = 4;
            nr.Add(Txt(d.Name, 19, TEXT, true));
            nr.Add(Txt(lazy ? "lười rồi" : warn ? "sắp lười" : TL.Job(d.Job)?.Name ?? "", 17, lazy ? LAZY_EDGE : warn ? WARN_EDGE : DIM, lazy || warn));
            c.Add(nr);
            var br = Row(); br.style.marginTop = 6; br.Add(DiligBar(d.Loyal, 24)); c.Add(br);
            c.RegisterCallback<ClickEvent>(_ => Pick(() => { selDisc = id; tab = "the"; }));
            return c;
        }

        /// <summary>
        /// Thẻ một con: dải chân dung cả đàn để chuyển con, nút Cả đàn; khối thông tin (loài, việc hợp, lời dẫn, cấp, chăm chỉ, chỉ số); hàng
        /// việc; hàng kỹ năng của việc đang giao; Cho ăn, công tắc tự cho ăn; Thưởng đan, Tâm nguyện. Con đang chọn đứng ở tranh bên trái,
        /// có bong bóng thoại (lười thì nằm ngủ kèm zzz)
        /// </summary>
        void DiscCard(Game g, TlState t, TlDisciple sd)
        {
            if (talkDisc != sd.Id) { talkDisc = -1; talkLine = null; }
            string kind = sd.Kind ?? TL.KindOf(sd.Id); var kd = TL.Kind(kind); bool lazy = sd.Loyal <= 0;
            // Dải chân dung và nút Cả đàn
            var strip = Row(); strip.style.alignItems = Align.Center; strip.style.marginBottom = 8;
            strip.Add(IconBtn("linhthu_cao", "Cả đàn", () => Pick(() => tab = "ds"), Say));
            foreach (var d in Herd(t))
            {
                var id = d.Id; bool sel = id == sd.Id, dl = d.Loyal <= 0, dw = !dl && d.Loyal < TL.LOYAL_WARN;
                var m = new VisualElement { pickingMode = PickingMode.Position }; m.style.width = 62; m.style.height = 76; m.style.marginLeft = 6; m.style.alignItems = Align.Center; m.style.justifyContent = Justify.FlexEnd;
                m.style.backgroundColor = C(dl ? LAZY_BG : BLOCK); Ui.Border(m, sel ? HOT : dl ? LAZY_EDGE : dw ? WARN_EDGE : BLOCK_EDGE, 1, sel ? 3 : 1.5f); Ui.Radius(m, 8);
                var p = Pic($"linhthu_{d.Kind ?? TL.KindOf(d.Id)}", 56, 60); if (dl) p.style.opacity = 0.55f; m.Add(p);
                var bb = new VisualElement { pickingMode = PickingMode.Ignore }; bb.style.alignSelf = Align.Stretch; bb.style.height = 5; bb.style.marginLeft = bb.style.marginRight = 4; bb.style.marginBottom = 3;
                bb.style.backgroundColor = C(d.Loyal >= TL.AUTO_FEED_AT ? "#4fd08a" : d.Loyal >= TL.LOYAL_WARN ? "#e8c46a" : "#ff5a4a"); bb.style.width = Length.Percent(Mathf.Max(6, (float)d.Loyal)); m.Add(bb);
                m.RegisterCallback<ClickEvent>(_ => Pick(() => selDisc = id)); strip.Add(m);
            }
            body.Add(strip);
            // Khối thông tin
            var b = Block(); var top = Row(); top.style.alignItems = Align.FlexStart;
            var pw = new VisualElement(); pw.style.width = 150; pw.style.height = 180; pw.style.alignItems = Align.Center; pw.style.justifyContent = Justify.Center; pw.style.flexShrink = 0;
            pw.Add(Pic($"linhthu_{kind}", 140, 176)); var lb = LvBadge(sd.Lvl, 50); lb.style.position = Position.Absolute; lb.style.left = 0; lb.style.top = 0; pw.Add(lb); top.Add(pw);
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.marginLeft = 14;
            var nr = Row(true); nr.style.alignItems = Align.FlexEnd; nr.Add(Title(sd.Name, 26));
            nr.Add(Txt("  " + (kd?.Name ?? ""), 19, HOT, true));
            if (kd != null) nr.Add(Txt($"  hợp {TL.Job(kd.Job)?.Name ?? kd.Job}: +{Fmt.Num(TL.FIT_OUT * 100)}% sản lượng, kinh nghiệm ×{TL.FIT_EXP.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')}" + (Game.TlFit(sd) ? " (đang hưởng)" : ""), 17, Game.TlFit(sd) ? GOOD : DIM));
            info.Add(nr);
            if (kd != null) { var lo = Txt(kd.Lore, 17, DIM); lo.style.marginTop = 2; info.Add(lo); }
            var lr = Row(); lr.style.alignItems = Align.Center; lr.style.marginTop = 6; var ll = Txt($"Cấp {Fmt.Num(sd.Lvl)}", 19, TEXT, true); ll.style.width = 110; lr.Add(ll);
            lr.Add(sd.Lvl >= TL.LV_MAX ? Bar(1, 1, 0, "tối đa", 24) : Bar(Math.Floor(sd.LvExp), TL.LvNeed(sd.Lvl), 0, $"{Fmt.Num(Math.Floor(sd.LvExp))}/{Fmt.Num(TL.LvNeed(sd.Lvl))} ngày", 24)); info.Add(lr);
            var dr = Row(); dr.style.alignItems = Align.Center; dr.style.marginTop = 6; var dlb = Txt("Chăm chỉ", 19, TEXT, true); dlb.style.width = 110; dr.Add(dlb); dr.Add(DiligBar(sd.Loyal, 24)); info.Add(dr);
            var st = Txt($"Linh căn {Fmt.Num(sd.Root)}   Ngộ tính {Fmt.Num(sd.Wit)}   Thể lực {Fmt.Num(sd.Body)}   Tiềm năng {Fmt.Num(sd.Pot)}", 19, TEXT, true); st.style.marginTop = 6; info.Add(st);
            string state = (lazy ? "lăn ra ngủ, cho ăn hay thưởng đan để dậy" : "") + (sd.Hurt > 0 ? (lazy ? " · " : "") + $"bị thương {Fmt.Num(sd.Hurt)} ngày" : "") + (sd.Rest > 0 ? (lazy || sd.Hurt > 0 ? " · " : "") + $"nghỉ phép {Fmt.Num(sd.Rest)} ngày" : "");
            if (state.Length > 0) info.Add(Txt(state, 18, lazy ? LAZY_EDGE : BAD, true));
            top.Add(info); b.Add(top); body.Add(b);
            // Hàng việc: 7 nút hình; việc mới có hiệu lực từ ngày sau thì ghi "từ mai"
            var jb = Block(); var jr = Row(true); jr.style.alignItems = Align.Center; jr.Add(Txt("Việc  ", 20, TITLE, true));
            foreach (var j in TL.JOBS)
            {
                var jid = j.Id; bool cur = (sd.NextJob ?? sd.Job) == jid; string label = sd.NextJob == jid ? "Từ mai" : j.Name;
                jr.Add(IconBtn(JobIcon(jid) ?? "zzz", label, () => Do(() => g.TlSetJob(sd.Id, jid), $"{sd.Name} sẽ {j.Name.ToLowerInvariant()} từ ngày mai."), Say, main: cur, full: j.Name + ": " + j.Desc,
                    lockWhy: jid == "khai" && t.Lvl < TL.MINE_LVL ? $"Mỏ linh khoáng mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}." : null));
            }
            jb.Add(jr); body.Add(jb);
            // Kỹ năng của việc đang giao (việc mới nếu vừa đổi): đã mở sáng kèm công dụng, chưa mở xám kèm cấp mở; chạm icon đọc lời dẫn
            var pj = sd.NextJob ?? sd.Job; var perks = TL.PerksOf(pj);
            if (perks.Count > 0)
            {
                var kb = Block(); var kh = Row(); kh.style.alignItems = Align.FlexEnd;
                kh.Add(Txt($"Kỹ năng {TL.Job(pj)?.Name ?? pj}", 20, TITLE, true)); kh.Add(Txt("  đổi việc thì đổi bộ kỹ năng", 17, DIM)); kb.Add(kh);
                var kr = Row(); kr.style.marginTop = 6; kr.style.alignItems = Align.FlexStart;
                foreach (var pk in perks)
                {
                    bool open = sd.Lvl >= pk.Lvl; var p = pk;
                    var cell = Row(); cell.style.flexGrow = 1; cell.style.flexBasis = 0; cell.style.marginRight = 10; cell.style.alignItems = Align.FlexStart;
                    var ic = Cell(TtgArt.Tex($"kn_{pk.Job}_{pk.Lvl}"), -1, null, 72); if (!open) ic.style.opacity = 0.35f;
                    ic.RegisterCallback<ClickEvent>(_ => Say($"{p.Name}: {p.Lore}")); cell.Add(ic);
                    var tc = new VisualElement(); tc.style.flexShrink = 1; tc.Add(Txt(pk.Name, 18, open ? TEXT : DIM, true)); tc.Add(Txt(open ? pk.Desc : $"mở ở cấp {pk.Lvl}", 17, open ? GOOD : DIM)); cell.Add(tc);
                    kr.Add(cell);
                }
                kb.Add(kr); body.Add(kb);
            }
            // Cho ăn (trái) và Thưởng đan, Tâm nguyện (phải)
            var bot = Row(); bot.style.alignItems = Align.Stretch;
            var fb = Block(); fb.style.flexGrow = 1; fb.style.flexBasis = 0; fb.style.marginRight = 10;
            var fh = Row(); fh.style.alignItems = Align.Center; fh.Add(Pic("nut_cho_an", 44, 44)); fh.Add(Txt(" Cho ăn", 20, TITLE, true)); fh.Add(Txt("  chạm một món là ăn ngay", 17, DIM)); fb.Add(fh);
            var fr = Row(true); fr.style.marginTop = 6;
            foreach (var f in TL.FEED)
            {
                string key = null;
                if (f.Good) { if (g.TlCount(TL.GoodKey(f.Id)) >= 1) key = TL.GoodKey(f.Id); }
                else for (int q = 0; q < TL.GRADES.Length && key == null; q++) if (g.TlCount(TL.HerbKey(f.Id, q)) >= 1) key = TL.HerbKey(f.Id, q);
                if (key == null) continue; var fk = key;
                var cell = Cell(ArtOf(key), f.Good ? -1 : TL.Split(key).lvl, $"+{Fmt.Num(f.Val)}", 84);
                cell.RegisterCallback<ClickEvent>(_ =>
                {
                    var why = g.TlFeedWhy(sd.Id, fk); if (why != null) { Say(why); return; }
                    talkDisc = sd.Id; talkLine = TL.TALK_FED[(int)(Math.Abs(t.Day + sd.Id) % TL.TALK_FED.Length)];
                    Do(() => g.TlFeed(sd.Id, fk));
                });
                fr.Add(cell);
            }
            if (fr.childCount == 0) fr.Add(Txt("Kho chưa có gì ăn được: Thanh Linh Thảo, Tụ Linh Hoa, Linh Kê Noãn, Lộc Nhung…", 18, DIM));
            fb.Add(fr); fb.Add(FeedSwitch(g, t, false)); bot.Add(fb);
            var gb = Block(); gb.style.flexGrow = 1; gb.style.flexBasis = 0;
            gb.Add(Txt("Thưởng đan", 20, TITLE, true)); var gr = Row(true); gr.style.marginTop = 6;
            foreach (var r in TL.RECIPES)
            {
                string key = null; for (int q = 0; q < TL.QUALS.Length && key == null; q++) if (g.TlCount(TL.PillKey(r.Id, q)) >= 1) key = TL.PillKey(r.Id, q);
                if (key == null) continue; var k2 = key; var more = g.TlGiftMore(sd, r.Id, TL.Split(key).lvl, false);
                var cell = Cell(TtgArt.Tex("dan_" + r.Id), TL.Split(key).lvl, $"+{Fmt.Num(r.Gift)}", 72);
                cell.RegisterCallback<ClickEvent>(_ => Do(() => g.TlGift(sd.Id, k2), $"Đã thưởng {r.Name}{more}.")); gr.Add(cell);
            }
            if (gr.childCount == 0) gr.Add(Txt("Kho chưa có đan để thưởng.", 18, DIM));
            gb.Add(gr);
            if (sd.Wish != null)
            {
                var wt = Txt("Tâm nguyện", 20, TITLE, true); wt.style.marginTop = 8; gb.Add(wt);
                gb.Add(Txt(Game.TlWishText(sd) + $" (còn {Fmt.Num(Math.Max(0, sd.WishDue - t.Day))} ngày)", 18));
                var wr = Row(); wr.style.justifyContent = Justify.FlexEnd;
                wr.Add(IconBtn("nut_tui", "Đáp ứng", () => Do(() => g.TlWishDo(sd.Id), $"{sd.Name} vui tới mức vẫy cả đuôi."), Say, main: g.TlWishWhy(sd.Id) == null, lockWhy: g.TlWishWhy(sd.Id)));
                wr.Add(Confirm("tu" + sd.Id, "nut_nho", "Từ chối", "Bấm lần nữa: từ chối tâm nguyện", () => g.TlWishDecline(sd.Id)));
                gb.Add(wr);
            }
            bot.Add(gb); body.Add(bot);
            Btns(Confirm("roi" + sd.Id, "nut_nho", "Cho rời", $"Bấm lần nữa: {sd.Name} rời Tiểu Thế Giới", () => g.TlDismiss(sd.Id)));
            // Tranh bên trái: con đang chọn đứng trước hồ sen (lười thì nằm ngủ kèm zzz), bong bóng thoại
            var stand = Pic(lazy ? $"linhthu_{kind}_luoi" : $"linhthu_{kind}_dung", 300, 300); Ui.Abs(stand, null, null, null, 40);
            stand.style.left = Length.Percent(50); stand.style.translate = new Translate(Length.Percent(-50), 0); picHost.Add(stand);
            if (lazy) { var z = Pic("zzz", 80, 80); Ui.Abs(z, null, null, null, 300); z.style.left = Length.Percent(56); picHost.Add(z); }
            string say = lazy ? TL.TALK_LAZY[(int)(Math.Abs(t.Day + sd.Id) % TL.TALK_LAZY.Length)] : talkLine ?? TL.TalkWork(sd.Job);
            if (say != null)
            {
                var bub = Txt($"“{say}”", 19, "#2a1d10", true); Ui.Abs(bub, null, null, null, 350); bub.style.left = Length.Percent(50); bub.style.translate = new Translate(Length.Percent(-50), 0);
                bub.style.maxWidth = 380; bub.style.backgroundColor = C("#fff6e0"); Ui.Radius(bub, 16); bub.style.paddingLeft = bub.style.paddingRight = 14; bub.style.paddingTop = bub.style.paddingBottom = 8;
                bub.style.unityTextAlign = TextAnchor.MiddleCenter; picHost.Add(bub);
            }
        }

        /// <summary>Hóa sinh: ba luồng linh khí, mỗi con đủ chân dung, tên, loài, việc hợp, lời dẫn, ba chỉ số, tiềm năng, phí; Lại, Giữ</summary>
        void Candidates(Game g, TlState t, TlRealmDef lv)
        {
            body.Add(Title("Ba luồng linh khí vừa mọc tai mọc đuôi, giữ lại một con", 24));
            var row = Row(); row.style.marginTop = 10; row.style.alignItems = Align.Stretch;
            if (candSel < 0 || !t.Candidates.Exists(x => x.Id == candSel)) candSel = t.Candidates.Count > 0 ? t.Candidates[0].Id : -1;
            foreach (var d in t.Candidates)
            {
                var id = d.Id; bool sel = id == candSel; var kd = TL.Kind(d.Kind ?? TL.KindOf(d.Id));
                var card = new VisualElement { pickingMode = PickingMode.Position }; card.style.flexGrow = 1; card.style.flexBasis = 0; card.style.marginRight = 12; card.style.alignItems = Align.Center;
                card.style.backgroundColor = C(BLOCK); Ui.Border(card, sel ? EDGE : BLOCK_EDGE, 1, sel ? 2.5f : 1.5f); Ui.Radius(card, 14); card.style.paddingTop = 12; card.style.paddingBottom = 12; card.style.paddingLeft = card.style.paddingRight = 14;
                card.Add(Pic($"linhthu_{kd?.Id}", 150, 190)); card.Add(Title(d.Name, 22));
                if (kd != null) { card.Add(Txt(kd.Name, 19, HOT, true)); card.Add(Txt("hợp " + (TL.Job(kd.Job)?.Name ?? kd.Job).ToLowerInvariant(), 17, DIM)); var lo = Txt(kd.Lore, 17, DIM); lo.style.marginTop = 4; lo.style.unityTextAlign = TextAnchor.UpperCenter; card.Add(lo); }
                foreach (var (nm, v) in new[] { ("Linh căn", d.Root), ("Ngộ tính", d.Wit), ("Thể lực", d.Body) })
                {
                    var r = Row(); r.style.alignSelf = Align.Stretch; r.style.marginTop = 4; var l = Txt(nm, 17); l.style.width = 84; r.Add(l);
                    var bar = Bar(v, 100, 0, null, 12); r.Add(bar); var vl = Txt(Fmt.Num(v), 18, TEXT, true); vl.style.marginLeft = 8; vl.style.width = 32; r.Add(vl); card.Add(r);
                }
                var pt = Row(); pt.style.marginTop = 8; pt.Add(Txt("Tiềm năng", 19, TEXT, true)); pt.Add(Txt(" " + Fmt.Num(d.Pot), 20, TITLE, true)); card.Add(pt);
                card.Add(Txt($"phí {Fmt.Num(TL.RecruitFee(d.Root, d.Wit, d.Body))} nguyên khí", 17, DIM));
                card.RegisterCallback<ClickEvent>(_ => Pick(() => candSel = id));
                row.Add(card);
            }
            if (t.Candidates.Count == 0) row.Add(Txt("Lượt này không còn luồng linh khí nào chờ.", 19, DIM));
            body.Add(row);
            var fr = Row(); fr.style.justifyContent = Justify.SpaceBetween; fr.style.marginTop = 12; fr.style.alignItems = Align.FlexEnd;
            fr.Add(Txt($"Hai luồng không chọn tan về thức hải, lần sau lại mọc tai khác. Lượt mới tự ra sau {Fmt.Num(Math.Max(0, t.Refresh - t.Day))} ngày.", 18, DIM));
            var br = Row();
            br.Add(IconBtn("nut_hoa", "Lại", () => Do(() => g.TlReroll(), "Ba luồng linh khí mới đang mọc tai."), Say, lockWhy: g.TlRerollWhy(), full: $"Hóa sinh lượt mới ({Fmt.Num(TL.RerollFee(t.Lvl))} nguyên khí)"));
            bool full = t.Disciples.Count >= lv.Disciples; string pick = t.Candidates.Find(x => x.Id == candSel)?.Name;
            br.Add(IconBtn("nut_hoa", "Giữ", () => Do(() => g.TlRecruit(candSel), $"{pick} đã vào tổ, đang chọn chỗ nằm."), Say, main: true,
                lockWhy: full ? $"Tổ ở cảnh {lv.Name} chỉ đủ chỗ nằm cho {lv.Disciples} linh thú." : candSel < 0 ? "Chọn một con." : null));
            fr.Add(br); body.Add(fr);
        }

        static TlDisciple TlDiscOf(TlState t, double id) => t.Disciples.Find(x => x.Id == id);

        /* ================= Khí Phường ================= */

        void KhiPanel(Game g, TlState t)
        {
            if (t.Lvl < TL.MINE_LVL) { body.Add(Txt($"Khí Phường mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}.", 20)); return; }
            if (t.Made.Count > 0)
            {
                var mb = Block(); var mr = Row(); mr.style.justifyContent = Justify.SpaceBetween;
                var mi = Row(); foreach (var it in t.Made) mi.Add(Cell(ItemArt.Of(it, true), it.Q, null, 72)); mr.Add(mi);
                mr.Add(IconBtn("nut_tui", "Lấy", () => Do(() => g.TlTakeMade(), "Đã cất vào túi đồ."), Say, main: true, full: "Lấy đồ đã chế vào túi")); mb.Add(mr); body.Add(mb);
            }
            if (t.Forge != null)
            {
                var b = Block(); b.Add(Title($"Đang chế {TL.ForgeSlotName(t.Forge.Slot)} cấp {Fmt.Num(t.Forge.Lvl)}"));
                b.Add(Txt($"{TL.FORGES[(int)t.Forge.Tier].Name} · còn {Fmt.Num(t.Forge.Days)} ngày. Xong thì món vào túi; hủy thì mất nguyên liệu và món cống hiến.", 19)); body.Add(b);
                Btns(Confirm("huy_che", "nut_nho", "Hủy", "Bấm lần nữa: hủy, mất nguyên liệu", () => g.TlForgeCancel()));
                return;
            }
            if (forgeTier >= TL.FORGES.Length || TL.FORGES[forgeTier].MinLvl > t.Lvl) forgeTier = 0;
            double lv = g.C.Lvl; var fd = TL.FORGES[forgeTier]; var od = TL.Ore(fd.Ore);
            // Món chế
            var b1 = Block(); b1.Add(Txt("Món chế", 20, TITLE, true)); var sr = Row(true); sr.style.marginTop = 6;
            var cands = g.TlForgeCandidates(forgeSlot);
            foreach (var (k, n) in TL.FORGE_SLOTS) { var kk = k; sr.Add(IconBtn(k == "weapon" ? "nut_ren" : "nut_tui", n, () => Pick(() => forgeSlot = kk), Say, main: forgeSlot == k)); }
            b1.Add(sr); body.Add(b1);
            // Lò
            var b2 = Block(); b2.Add(Txt("Lò", 20, TITLE, true)); var tr = Row(true); tr.style.marginTop = 6;
            for (int i = 0; i < TL.FORGES.Length; i++)
            {
                var f = TL.FORGES[i]; int ii = i; bool open = f.MinLvl <= t.Lvl;
                var col = new VisualElement(); col.style.alignItems = Align.Center; col.style.width = 120;
                var cell = Cell(TtgArt.Tex("kh_" + f.Ore), f.Q.Length - 1, Fmt.Num(t.Store[TL.OreKey(f.Ore)]), 84, forgeTier == i); if (!open) cell.style.opacity = 0.4f;
                cell.RegisterCallback<ClickEvent>(_ => { if (!open) Say($"{f.Name} mở khi Lõi tới {TL.CoreName(f.MinLvl)}."); else Pick(() => forgeTier = ii); });
                col.Add(cell); col.Add(Txt("tới " + Items.Q_NAME[f.Q.Length - 1], 17, open ? TEXT : DIM)); tr.Add(col);
            }
            b2.Add(tr); body.Add(b2);
            // Mẫu có thể ra (mục 5): mọi mẫu Jx2Items.Pick có thể trả với ô, cấp, giới tính, nhánh hiện tại
            var b3 = Block(); b3.Add(Txt("Có thể ra một trong các mẫu", 20, TITLE, true)); var mr2 = Row(true); mr2.style.marginTop = 6;
            for (int i = 0; i < cands.Count && i < 4; i++) { var tp = cands[i]; var cell = Cell(ItemArt.Jx2IconOf(tp), -1, null, 72); cell.RegisterCallback<ClickEvent>(_ => Say(tp.Name)); mr2.Add(cell); }
            if (cands.Count > 4) mr2.Add(Txt($"+{cands.Count - 4}", 22, DIM, true)); if (cands.Count == 0) mr2.Add(Txt("Món thường của game (chưa có mẫu JX2 hợp).", 18, DIM));
            b3.Add(mr2); body.Add(b3);
            // Nguyên liệu
            int oreN = TL.ForgeOreN(forgeTier, forgeSlot), hideN = TL.ForgeHideN(forgeTier, forgeSlot); double hides = t.Store[TL.GoodKey("linh_vu")] + t.Store[TL.GoodKey("loc_bi")];
            var b4 = Block(); b4.Add(Txt("Nguyên liệu", 20, TITLE, true)); var nr = Row(true); nr.style.marginTop = 6;
            void Need(Texture2D tex, string name, double have, double need) { var c = Row(); c.style.marginRight = 16; c.Add(Cell(tex, -1, null, 64)); var cc = new VisualElement(); cc.Add(Txt(name, 17)); cc.Add(Txt($"{Fmt.Num(have)}/{Fmt.Num(need)}", 19, have >= need ? GOOD : BAD, true)); c.Add(cc); nr.Add(c); }
            Need(TtgArt.Tex("kh_" + od.Id), od.Name, t.Store[TL.OreKey(od.Id)], oreN);
            if (hideN > 0) Need(TtgArt.Tex("sv_loc_bi"), "Da lông", hides, hideN);
            Need(null, "Tinh thiết", g.C.Iron, TL.ForgeIron(forgeTier, lv)); Need(TtgArt.Tex("tien_nguyen_khi"), "Nguyên khí", t.Lt, TL.ForgeLt(forgeTier, lv));
            b4.Add(nr); body.Add(b4);
            // 5 ô cống hiến: chạm ô trống để chọn món trong túi (giá trị cao trước), chạm ô có món để bỏ
            gifts.RemoveAll(id => g.C.Bag.Find(x => x.Id == id) == null);
            double pts = g.TlGiftPts(gifts);
            var b5 = Block(); b5.Add(Txt($"Cống hiến {gifts.Count}/{TL.FORGE_GIFTS} · {Fmt.Num(pts)} điểm", 20, TITLE, true)); var gr = Row(true); gr.style.marginTop = 6;
            for (int i = 0; i < TL.FORGE_GIFTS; i++)
            {
                if (i < gifts.Count) { var it = g.C.Bag.Find(x => x.Id == gifts[i]); var id = it.Id; var cell = Cell(ItemArt.Of(it, true), it.Q, null, 72); cell.RegisterCallback<ClickEvent>(_ => Pick(() => gifts.Remove(id))); gr.Add(cell); }
                else { var cell = Cell(null, -1, "+", 72); cell.RegisterCallback<ClickEvent>(_ => Pick(() => tab = tab == "gift" ? null : "gift")); gr.Add(cell); }
            }
            b5.Add(gr);
            if (tab == "gift")
            {
                var bag = g.C.Bag.FindAll(it => it != null && !gifts.Contains(it.Id)); bag.Sort((x, y) => TL.RefineValue(y).CompareTo(TL.RefineValue(x)));
                var pr = Row(true); pr.style.marginTop = 6;
                for (int i = 0; i < bag.Count && i < 16; i++) { var it = bag[i]; var id = it.Id; var cell = Cell(ItemArt.Of(it, true), it.Q, Fmt.Num(TL.RefineValue(it)), 72); cell.RegisterCallback<ClickEvent>(_ => Pick(() => { if (gifts.Count < TL.FORGE_GIFTS) gifts.Add(id); if (gifts.Count >= TL.FORGE_GIFTS) tab = null; })); pr.Add(cell); }
                if (bag.Count == 0) pr.Add(Txt("Túi không còn trang bị.", 18, DIM)); b5.Add(pr);
            }
            body.Add(b5);
            var (rate, qs) = TL.ForgeOdds(forgeTier, pts);
            var odds = new List<string>(); for (int k = 0; k < qs.Length; k++) odds.Add($"{Items.Q_NAME[k]} {Fmt.Num(Math.Round(qs[k] * 1000) / 10)}%");
            var fr = Row(); fr.style.justifyContent = Justify.SpaceBetween; fr.style.alignItems = Align.FlexEnd;
            var oc = new VisualElement(); oc.style.flexShrink = 1; oc.Add(Txt($"Tỷ lệ thành {Fmt.Num(rate)}%", 21, TITLE, true)); oc.Add(Txt(string.Join(" · ", odds), 18)); oc.Add(Txt("Mỗi 100 điểm cống hiến +1% tỷ lệ thành; đủ 100% thì dời phẩm chất lên, tối đa 50%. Đồ chế ra không khóa.", 17, DIM)); fr.Add(oc);
            var why = g.TlForgeWhy(forgeSlot, forgeTier, gifts);
            fr.Add(IconBtn("nut_ren", "Khai lò", () => Do(() => { var r = g.TlForgeStart(forgeSlot, forgeTier, new List<double>(gifts)); if (r == null) gifts.Clear(); return r; }, "Đã nhóm lò."), Say, main: why == null, lockWhy: why, full: $"Chế {TL.ForgeSlotName(forgeSlot)} cấp {Fmt.Num(lv)} ({fd.Days} ngày)"));
            body.Add(fr);
        }
    }
}
