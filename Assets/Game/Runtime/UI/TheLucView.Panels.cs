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
    /// <summary>
    /// Các bảng bên phải của Tiểu Thế Giới (tieu-the-gioi.md mục 4 phần nhìn): bảng hẹp 640 cho ô ruộng, mỏ, chuồng, ủy thác, khách (vẫn thấy
    /// đảo), bảng rộng 1.010 khi vào tòa (700 bên trái là tranh trong_*). Thanh trên có tên, ngày, thiên tượng, hai loại tiền, Về đảo, Đóng.
    /// </summary>
    public sealed partial class TheLucView
    {
        double selPlot = -1, selDisc = -1, selBeast = -1; string selKey, confirm; bool showCandidates;
        bool wide; VisualElement body;
        string tab;
        string recipe = "hoi_khi_dan", fire = "van", extra; int grade;
        string forgeSlot = "armor"; int forgeTier; readonly List<double> gifts = new List<double>(), mileGear = new List<double>();
        double candSel = -1;
        /// <summary>Hạt đang chọn ở bảng ô ruộng (chạm chỉ chọn để đọc, nút Gieo hạt mới gieo) và ô của lựa chọn đó</summary>
        string sowSel; double sowPlot = -1;
        /// <summary>Bậc chờ đang chọn ở bảng ô ruộng (chạm chỉ chọn để đọc, nút Hẹn thu mới đặt lệnh) và ô của lựa chọn đó</summary>
        int gradeSel = -1; double gradePlot = -1;

        static bool IsWide(string r) => r == "dien" || r == "dan" || r == "kho" || r == "detu" || r == "khi" || r == "mocanh";
        static string PicOf(string r) => r switch { "dien" => "trong_dien_loi", "dan" => "trong_dan_phong", "kho" => "trong_kho", "detu" => "trong_to_linh_thu", "khi" => "trong_khi_phuong", _ => null };

        void Open(string r)
        {
            if (r == "cong") { Exit(); return; }
            if (r == "merchant" && app.G.TL.Merchant == null) { Say("Khách hư không chưa ghé."); return; }
            if (r != room) { tab = null; confirm = null; if (r != "khi") gifts.Clear(); }
            room = r; wide = IsWide(r); shownRev = -1; path.Clear(); goal = null;
            app.Hud.IslandPanel(true);
        }

        void Close()
        {
            room = null; panelHost.Clear(); picHost.Clear(); picHost.style.display = DisplayStyle.None; confirm = null;
            foreach (var e in new[] { money, notices, mini, dayLbl, topBtns, botBtns, actBtn }) e.style.display = DisplayStyle.Flex;
            if (On) app.Hud.IslandPanel(false);
        }

        void PanelFrame(Game g, float dt) { }

        /* ---------------- Dựng bảng ---------------- */

        void BuildPanel(Game g)
        {
            shownRev = g.TlRev; shownRoom = room; var t = g.TL;
            panelHost.Clear(); picHost.Clear();
            foreach (var e in new[] { money, notices, mini, dayLbl, topBtns, botBtns, actBtn }) e.style.display = DisplayStyle.None;
            if (room == "mocanh") { Intro(g, t); return; }
            picHost.style.display = wide ? DisplayStyle.Flex : DisplayStyle.None;
            if (wide)
            {
                var pic = Pic(PicOf(room), PIC, 842, ScaleMode.ScaleAndCrop); Ui.Abs(pic, 0, 0, 0, 0); pic.style.width = StyleKeyword.Auto; pic.style.height = StyleKeyword.Auto; picHost.Add(pic);
                picHost.style.backgroundColor = C(BG);
            }
            var panel = Panel(wide, out body); panel.style.paddingTop = 82; panelHost.Add(panel);
            TopBar(g, t);
            switch (room)
            {
                case "plot": PlotPanel(g, t); break;
                case "pen": PenPanel(g, t); break;
                case "mine": MinePanel(g, t); break;
                case "board": BoardPanel(g, t); break;
                case "merchant": MerchantPanel(g, t); break;
                case "dien": DienPanel(g, t); break;
                case "dan": DanPanel(g, t); break;
                case "kho": KhoPanel(g, t); break;
                case "detu": DetuPanel(g, t); break;
                case "khi": KhiPanel(g, t); break;
                default: body.Add(Txt("Chưa có bảng cho " + room, 20)); break;
            }
        }

        /// <summary>Thanh trên: tên (tòa, hay cảnh khi ở bảng hẹp), ngày, thiên tượng, nguyên khí, bản nguyên; Về đảo và Đóng ở góc phải</summary>
        void TopBar(Game g, TlState t)
        {
            var bar = Row(); bar.pickingMode = PickingMode.Ignore; Ui.Abs(bar, 18, 14, 18); bar.style.height = 58;
            string title = wide ? (KhuOfRoom(room).khu is string kr ? KhuTen(kr) : "Tiểu Thế Giới") : TL.Realm(t.Lvl).Name;
            var tl = Title(title, 30); tl.style.marginRight = 20; tl.style.unityTextOutlineColor = Color.black; tl.style.unityTextOutlineWidth = 0.25f; bar.Add(tl);
            var day = new VisualElement { pickingMode = PickingMode.Ignore }; day.style.flexDirection = FlexDirection.Row; day.style.alignItems = Align.Center;
            day.style.backgroundColor = C(BLOCK, 0.92f); Ui.Border(day, BLOCK_EDGE, 1, 1.5f); Ui.Radius(day, 20); day.style.paddingLeft = day.style.paddingRight = 14; day.style.height = 44; day.style.marginRight = 10;
            day.Add(Txt($"Ngày {Fmt.Num(t.Day)}", 20, TEXT, true)); var db = Bar(t.Secs, TL.SECONDS_PER_DAY, 0, null, 12); db.style.width = 80; db.style.flexGrow = 0; db.style.marginLeft = 10; day.Add(db); bar.Add(day);
            var wd = TL.Weather(t.Weather); bar.Add(BarChip(null, wd.Id == "nang" ? "Trời quang" : wd.Name));
            bar.Add(BarChip("tien_nguyen_khi", Fmt.Num(t.Lt))); bar.Add(BarChip("tien_ban_nguyen", Fmt.Num(t.Uy)));
            panelHost.Add(bar);
            var rt = Row(); Ui.Abs(rt, null, 10, 14); rt.pickingMode = PickingMode.Ignore;
            rt.Add(RoundBtn("nut_cong", () => { Close(); }));
            rt.Add(RoundBtn(null, () => { Close(); }, "✕"));
            panelHost.Add(rt);
        }
        static VisualElement BarChip(string icon, string text)
        {
            var c = Row(); c.pickingMode = PickingMode.Ignore; c.style.backgroundColor = C(BLOCK, 0.92f); Ui.Border(c, BLOCK_EDGE, 1, 1.5f); Ui.Radius(c, 20);
            c.style.paddingLeft = 10; c.style.paddingRight = 14; c.style.height = 44; c.style.marginRight = 10;
            if (icon != null) c.Add(Pic(icon, 34, 34)); var l = Txt(text, 20, TEXT, true); l.style.marginLeft = icon != null ? 6 : 4; c.Add(l); return c;
        }
        VisualElement RoundBtn(string icon, Action fn, string glyph = null)
        {
            var b = new VisualElement { pickingMode = PickingMode.Position }; b.style.width = 60; b.style.height = 60; b.style.marginLeft = 10;
            b.style.backgroundColor = C(BLOCK, 0.95f); Ui.Border(b, BTN_EDGE, 1, 2); Ui.Radius(b, 30); b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            if (icon != null) b.Add(Pic(icon, 44, 44)); if (glyph != null) b.Add(Txt(glyph, 28, TEXT, true));
            b.RegisterCallback<ClickEvent>(_ => fn()); return b;
        }

        /// <summary>Hàng nút hình đặt dưới cùng bảng</summary>
        VisualElement Btns(params VisualElement[] bs) { var r = Row(true); r.style.justifyContent = Justify.FlexEnd; r.style.marginTop = 6; foreach (var b in bs) if (b != null) r.Add(b); body.Add(r); return r; }
        /// <summary>Nút hỏi lại một lần (Cực phẩm, hủy mẻ, cho rời đi): lần đầu đổi chữ, lần hai mới làm</summary>
        VisualElement Confirm(string key, string icon, string label, string again, Func<string> fn, bool main = false)
        {
            bool armed = confirm == key;
            return IconBtn(icon, armed ? "Chắc chứ?" : label, () => { if (confirm != key) { confirm = key; Say(again); shownRev = -1; } else { confirm = null; Do(fn); } }, Say, main || armed, full: armed ? again : label);
        }

        /// <summary>Tranh của một khóa kho: dược liệu, đan, hạt, sản vật, khoáng</summary>
        static Texture2D ArtOf(string key)
        {
            if (key == null) return null;
            if (key.StartsWith("hat_") || key.StartsWith("sv_") || key.StartsWith("kh_")) return TtgArt.Tex(key);
            var (id, _) = TL.Split(key);
            return TL.Crop(id) != null ? TtgArt.Tex("duoc_" + id) : TtgArt.Tex("dan_" + id);
        }
        static int QOf(string key) { var (_, n) = TL.Split(key); return n; }

        /* ---------------- Màn mở đầu ---------------- */

        void Intro(Game g, TlState t)
        {
            picHost.style.display = DisplayStyle.None;
            var bg = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(bg, 0, 0, 0, 0); bg.style.backgroundColor = C("#0b0920", 0.86f); panelHost.Add(bg);
            var box = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(box, 90, 200); box.style.width = 820; bg.Add(box);
            box.Add(Title("Thức hải khai mở", 64));
            var p1 = Txt("Vừa nhắm mắt định ngủ trưa, ngươi bỗng thấy cả một bầu trời sao trong đầu mình. Giữa biển mây có một hòn đảo nhỏ, một cục đá biết phát sáng, và hai người đang cãi nhau xem ai tưới cây.", 24); p1.style.marginTop = 18; box.Add(p1);
            var p2 = Txt("Từ nay ngươi có một thế giới của riêng mình. Nó hơi bừa.", 24, HOT, true); p2.style.marginTop = 12; box.Add(p2);
            if (g.TL.Disciples.Count > 0 || g.TL.Day > 2) { var p3 = Txt(TL.OPEN_OLD, 22, GOOD); p3.style.marginTop = 10; box.Add(p3); }
            var go = Ui.Btn("Bước vào Tiểu Thế Giới", () => Close(), "#8a6a20", 24); go.style.marginTop = 26; go.style.alignSelf = Align.FlexStart; go.style.paddingLeft = go.style.paddingRight = 26; box.Add(go);
        }

        /* ---------------- Ô ruộng ---------------- */

        void PlotPanel(Game g, TlState t)
        {
            var p = t.Plots.Find(x => x.Id == selPlot) ?? (t.Plots.Count > 0 ? t.Plots[0] : null); if (p == null) { body.Add(Txt("Chưa có ô ruộng.", 20)); return; }
            int idx = t.Plots.IndexOf(p); var c = TL.Crop(p.Crop); var id = p.Id;
            var head = Row(); head.style.marginBottom = 12;
            head.Add(Pic(c != null ? $"cay_{c.Id}_2" : "cay_mam", 96, 96));
            var hc = new VisualElement(); hc.style.marginLeft = 14; hc.style.flexShrink = 1;
            if (c == null) { hc.Add(Title($"Ô {idx + 1} · trống")); hc.Add(Txt("Chạm một hạt để xem, bấm Gieo hạt để gieo; hết hạt thì mua bằng nguyên khí.", 18, DIM)); }
            else
            {
                int gr = TL.GradeOf(p.Age, c.Ripe);
                hc.Add(Title(c.Name)); if (c.Alt != null) hc.Add(Txt(c.Alt, 17, DIM));
                string st = p.State == "ripe" ? "Đã chín" : p.State == "sick" ? $"Sâu bệnh {Fmt.Num(p.Sick)}/{TL.PEST_DIE} ngày" : $"Còn {Fmt.Num(Math.Max(0, c.Ripe - p.Age))} ngày";
                var r1 = Row(); r1.Add(Txt(st, 19, p.State == "sick" ? BAD : GOOD, true)); r1.Add(Txt(" · " + TL.GRADES[gr].Name, 19)); hc.Add(r1);
                if (gr + 1 < TL.GRADES.Length) hc.Add(Txt($"{Fmt.Num(Math.Max(0, Math.Ceiling(TL.GRADES[gr + 1].From * c.Ripe - p.Age)))} ngày nữa lên {TL.GRADES[gr + 1].Name}", 18, DIM));
                if (p.Fert > 0) hc.Add(Txt($"Linh Phì còn {Fmt.Num(p.Fert)} ngày", 18, HOT)); if (p.Stolen) hc.Add(Txt("Đã bị trộm một nửa", 18, BAD));
            }
            head.Add(hc); body.Add(head);
            var acts = Row(true); acts.style.marginBottom = 10;
            int ripeN = 0; foreach (var x in t.Plots) if (x.State == "ripe") ripeN++;
            double fert = g.TlCount(TL.GoodKey(TL.FERT));
            acts.Add(IconBtn("nut_thu", "Thu", () => Do(() => g.TlHarvest(id)), Say, main: p.State == "ripe", badge: ripeN, lockWhy: p.State == "ripe" ? null : "Chưa chín."));
            acts.Add(IconBtn("nut_bon", "Bón", () => Do(() => g.TlFertilize(id), $"Đã bón: {TL.FERT_DAYS} ngày tới cây lớn gấp đôi."), Say, badge: (int)fert, lockWhy: (p.State == "grow" || p.State == "ripe") && p.Fert <= 0 ? null : "Ô này chưa bón được."));
            if (p.State == "sick") acts.Add(IconBtn("nut_hoa", "Chữa", () => Do(() => g.TlCure(id)), Say, main: true));
            if (p.State == "grow" || p.State == "sick") acts.Add(Confirm("nho" + id, "nut_nho", "Nhổ", "Bấm lần nữa: nhổ cây, không nhận gì", () => g.TlHarvest(id, true)));
            body.Add(acts);
            // Gieo (ô trống) hay gieo lại (lệnh cho linh thú): chạm hạt chỉ chọn để đọc, bấm nút Gieo hạt hay Gieo lại mới làm (chủ dự án 25/12/2026)
            if (sowPlot != id || TL.Crop(sowSel) == null) { sowPlot = id; sowSel = p.OrderCrop ?? p.Crop ?? TL.CROPS[0].Id; }
            var b1 = Block(); b1.Add(Txt(p.State == "empty" ? "Gieo" : "Gieo lại", 20, TITLE, true)); var gr1 = Row(true); gr1.style.marginTop = 8;
            foreach (var cd in TL.CROPS)
            {
                var cid = cd.Id; bool open = cd.MinLvl <= t.Lvl; double seeds = g.TlCount(TL.SeedKey(cid));
                var cell = Cell(TtgArt.Tex("duoc_" + cid), -1, open ? Fmt.Num(seeds) : null, 84, sowSel == cid);
                if (!open) cell.style.opacity = 0.4f;
                cell.RegisterCallback<ClickEvent>(_ => Pick(() => sowSel = cid));
                gr1.Add(cell);
            }
            b1.Add(gr1);
            var sc = TL.Crop(sowSel); bool sOpen = sc.MinLvl <= t.Lvl; double sN = g.TlCount(TL.SeedKey(sc.Id));
            string sLock = sOpen ? null : $"{sc.Name} mở khi Lõi tới {TL.CoreName(sc.MinLvl)}.";
            var sr = Row(); sr.style.marginTop = 10; sr.style.alignItems = Align.Center; sr.style.justifyContent = Justify.SpaceBetween;
            var si = new VisualElement(); si.style.flexShrink = 1; si.style.marginRight = 10;
            var sh = Row(); sh.Add(Txt(sc.Name, 20, TEXT, true)); if (sc.Alt != null) sh.Add(Txt("  " + sc.Alt, 17, DIM)); si.Add(sh);
            si.Add(Txt($"Chín sau {Fmt.Num(sc.Ripe)} ngày, mỗi lần thu được {Fmt.Num(sc.Yield)} cây.", 18, DIM));
            si.Add(Txt(sLock ?? (sN >= 1 ? $"Còn {Fmt.Num(sN)} hạt trong kho." : $"Hết hạt, gieo thì mua một hạt giá {Fmt.Num(sc.Seed)} nguyên khí."), 18, sLock != null ? BAD : sN >= 1 ? GOOD : HOT));
            if (sc.Lore != null) si.Add(Txt(sc.Lore, 17, DIM));
            if (p.State != "empty" && TL.Crop(p.OrderCrop) is TlCropDef oc) si.Add(Txt($"Linh thú đang hẹn gieo lại {oc.Name}.", 17, DIM));
            sr.Add(si);
            if (p.State == "empty")
                sr.Add(IconBtn("nut_gieo", "Gieo hạt", () => Do(() => g.TlSow(id, sc.Id), $"Đã gieo {sc.Name}."), Say, main: true, lockWhy: sLock, full: $"Gieo {sc.Name} vào ô {idx + 1}"));
            else
                sr.Add(IconBtn("nut_gieo", "Gieo lại", () => Do(() => g.TlSetOrder(id, sc.Id, (int)p.OrderGrade), $"Linh thú sẽ gieo lại {sc.Name}."), Say, main: p.OrderCrop != sc.Id,
                    lockWhy: sLock ?? (p.OrderCrop == sc.Id ? $"Đã hẹn gieo lại {sc.Name}." : null), full: $"Thu xong, linh thú gieo lại {sc.Name}"));
            b1.Add(sr); body.Add(b1);
            // Bậc chờ: chạm ô chỉ chọn để đọc, bấm nút Hẹn thu mới đặt lệnh (chủ dự án 25/12/2026)
            if (gradePlot != id || gradeSel < 0 || gradeSel >= TL.GRADES.Length) { gradePlot = id; gradeSel = (int)p.OrderGrade; }
            var b2 = Block(); b2.Add(Txt("Đợi tới bậc", 20, TITLE, true)); var gr2 = Row(true); gr2.style.marginTop = 8;
            string ord = p.OrderCrop ?? p.Crop ?? "thanh_linh_thao";
            for (int k = 0; k < TL.GRADES.Length; k++)
            {
                int kk = k; var cell = Cell(TtgArt.Tex("duoc_" + ord), k, new[] { "", "II", "III", "IV" }[k], 84, gradeSel == k);
                cell.RegisterCallback<ClickEvent>(_ => Pick(() => gradeSel = kk)); gr2.Add(cell);
            }
            b2.Add(gr2);
            var gd = TL.GRADES[gradeSel]; var oc2 = TL.Crop(ord);
            var gq = Row(); gq.style.marginTop = 10; gq.style.alignItems = Align.Center; gq.style.justifyContent = Justify.SpaceBetween;
            var gi = new VisualElement(); gi.style.flexShrink = 1; gi.style.marginRight = 10;
            gi.Add(Txt(gd.Name, 20, TEXT, true));
            if (oc2 != null) gi.Add(Txt(gradeSel == 0 ? $"Thu ngay khi {oc2.Name} chín, sau {Fmt.Num(oc2.Ripe)} ngày, bán giá gốc."
                : $"Thu khi {oc2.Name} đủ {Fmt.Num(Math.Ceiling(gd.From * oc2.Ripe))} ngày tuổi, bán giá gấp {gd.PriceK.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')} lần bậc Thường.", 18, DIM));
            gi.Add(Txt($"Linh thú đang hẹn thu ở bậc {TL.GRADES[(int)p.OrderGrade].Name}.", 17, DIM));
            gq.Add(gi);
            gq.Add(IconBtn("nut_thu", "Hẹn thu", () => Do(() => g.TlSetOrder(id, p.OrderCrop, gradeSel), $"Thu khi đạt {gd.Name}."), Say, main: gradeSel != (int)p.OrderGrade,
                lockWhy: gradeSel == (int)p.OrderGrade ? $"Đã hẹn thu ở bậc {gd.Name}." : null, full: $"Linh thú đợi cây tới bậc {gd.Name} mới thu"));
            b2.Add(gq); body.Add(b2);
            // Người trồng ô này
            var farmer = g.TlFarmerOf(idx);
            var fr = Row(); fr.style.marginTop = 6;
            fr.Add(Pic(farmer != null ? PortraitOf(farmer) : "do_trong", 64, 92));
            var fc = new VisualElement(); fc.style.marginLeft = 10; fc.style.flexGrow = 1;
            fc.Add(Txt(farmer != null ? farmer.Name : "Chưa có linh thú trồng", 20, TEXT, true));
            fc.Add(Txt(p.OrderFert ? "tự bón Linh Phì" : "không tự bón", 18, DIM)); fr.Add(fc);
            fr.Add(IconBtn("nut_bon", p.OrderFert ? "Bật" : "Tắt", () => Do(() => g.TlSetOrderFert(id, !p.OrderFert)), Say, main: p.OrderFert, full: "Linh thú tự bón Linh Phì"));
            body.Add(fr);
        }

        /// <summary>Tranh người cố định theo giới tính và id linh dân (mục 3); việc đang làm hiện bằng hình nút nhỏ</summary>
        /// <summary>Chân dung linh thú theo loài (linhthu_&lt;loài&gt;, giao-dien/linh-thu.md mục 8): thẻ, danh sách, hóa sinh, ô ruộng, mỏ</summary>
        static string PortraitOf(TlDisciple d) => "linhthu_" + (d.Kind ?? TL.KindOf(d.Id));

        /* ---------------- Linh súc viên ---------------- */

        void PenPanel(Game g, TlState t)
        {
            var lv = TL.Realm(t.Lvl); double eat = g.TlEatPerDay();
            body.Add(Title("Linh súc viên"));
            body.Add(Txt($"{t.Beasts.Count}/{lv.Beasts} con · máng {Fmt.Num(t.Trough)}/{Fmt.Num(TL.TROUGH_MAX)} khẩu phần (mỗi ngày ăn {Fmt.Num(eat)}) · Linh Phì chờ nhặt {Fmt.Num(t.Dung)}", 19, t.Trough < eat ? BAD : TEXT));
            double goods = t.Dung; foreach (var b in t.Beasts) goods += b.Ready;
            Btns(IconBtn("nut_thu", "Nhặt", () => Do(() => g.TlCollect(), "Đã nhặt về kho."), Say, main: goods > 0, badge: (int)goods),
                 IconBtn("nut_uong", "Đổ máng", () => Do(() => g.TlFillTrough(), "Đã đổ máng."), Say, full: "Đổ đầy máng bằng Thanh Linh Thảo trong kho"));
            var b1 = Block(); b1.Add(Txt("Đang nuôi", 20, TITLE, true));
            foreach (var b in t.Beasts)
            {
                var bd = TL.Beast(b.Kind); bool young = b.Age < bd.Grow; var bid = b.Id;
                var r = Row(); r.style.marginTop = 8; r.Add(Pic((b.Kind == "linh_ke" ? "thu_linh_ke_0" : "thu_bach_loc_0"), 64, 64));
                var c = new VisualElement(); c.style.marginLeft = 10; c.style.flexGrow = 1;
                c.Add(Txt($"{bd.Name}" + (young ? $" non · còn {Fmt.Num(bd.Grow - b.Age)} ngày" : $" · sản vật chờ {Fmt.Num(b.Ready)}"), 19, TEXT, true));
                if (b.Hungry > 0) c.Add(Txt($"Đói {Fmt.Num(b.Hungry)} ngày", 18, BAD)); r.Add(c);
                r.Add(Confirm("ban" + bid, "nut_ban", "Bán", $"Bấm lần nữa: bán {bd.Name}", () => g.TlSellBeast(bid)));
                b1.Add(r);
            }
            if (t.Beasts.Count == 0) b1.Add(Txt("Chưa nuôi con nào.", 18, DIM));
            body.Add(b1);
            var b2 = Block(); b2.Add(Txt("Mua con non", 20, TITLE, true)); var br = Row(true); br.style.marginTop = 8;
            foreach (var bd in TL.BEASTS)
            {
                var k = bd.Id; var why = g.TlBuyBeastWhy(k);
                br.Add(IconBtn(k == "linh_ke" ? "nut_thu" : "nut_hoa", Fmt.Num(bd.Price), () => Do(() => g.TlBuyBeast(k), $"Đã mua {bd.Name}."), Say, lockWhy: why, full: $"{bd.Name}: {Fmt.Num(bd.Price)} nguyên khí"));
            }
            b2.Add(br); body.Add(b2);
        }

        /* ---------------- Mỏ linh khoáng ---------------- */

        void MinePanel(Game g, TlState t)
        {
            body.Add(Title("Mỏ linh khoáng"));
            if (t.Lvl < TL.MINE_LVL) { body.Add(Txt($"Mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}.", 20)); return; }
            var b1 = Block(); b1.Add(Txt("Bốn loại khoáng", 20, TITLE, true)); var r = Row(true); r.style.marginTop = 8;
            foreach (var o in TL.ORES)
            {
                bool open = o.MinLvl <= t.Lvl; var col = new VisualElement(); col.style.alignItems = Align.Center; col.style.marginRight = 10;
                var cell = Cell(TtgArt.Tex("kh_" + o.Id), -1, open ? Fmt.Num(t.Store[TL.OreKey(o.Id)]) : null, 96); if (!open) cell.style.opacity = 0.4f;
                col.Add(cell); col.Add(Txt(o.Name, 17, open ? TEXT : DIM)); if (!open) col.Add(Txt(TL.REALMS[TL.RealmIdx(o.MinLvl)].Name, 17, DIM));
                var oid = o; cell.RegisterCallback<ClickEvent>(_ => Say($"{oid.Name} ({oid.Alt}): {oid.Lore}")); r.Add(col);
            }
            b1.Add(r); body.Add(b1);
            var b2 = Block(); b2.Add(Txt("Linh thú đào mỏ", 20, TITLE, true));
            int n = 0;
            foreach (var d in t.Disciples)
            {
                if (d.Job != "khai") continue; n++;
                var rr = Row(); rr.style.marginTop = 8; rr.Add(Pic(PortraitOf(d), 56, 80));
                var c = new VisualElement(); c.style.marginLeft = 10; c.Add(Txt(d.Name, 19, TEXT, true));
                c.Add(Txt(d.Hurt > 0 ? $"bị thương {Fmt.Num(d.Hurt)} ngày" : $"thể lực {Fmt.Num(d.Body)} · chuyến sau {Fmt.Num(TL.MINE_DAYS - d.Trip)} ngày", 18, d.Hurt > 0 ? BAD : DIM)); rr.Add(c); b2.Add(rr);
            }
            if (n == 0) b2.Add(Txt("Mỏ đang vắng. Vào Tổ Linh Thú giao việc Khai khoáng cho một con.", 18, DIM));
            body.Add(b2);
            body.Add(Txt($"Mỗi {TL.MINE_DAYS} ngày một chuyến, {TL.MINE_MIN} tới {TL.MINE_MAX} khoáng cộng thể lực ÷ {Fmt.Num(TL.MINE_DIV)}. Loại thấp dễ ra hơn.", 18, DIM));
            Btns(IconBtn("linhthu_cao", "Linh thú", () => Open("detu"), Say), IconBtn("nut_ren", "Khí Phường", () => GoRoom("khi"), Say, main: true));
        }

        /* ---------------- Bảng ủy thác ---------------- */

        void BoardPanel(Game g, TlState t)
        {
            body.Add(Title("Bảng ủy thác"));
            if (t.Orders.Count == 0) body.Add(Txt($"Chưa có đơn. Cứ {TL.ORDER_GAP} ngày có thêm một đơn.", 19, DIM));
            foreach (var o in t.Orders)
            {
                var b = Block(); var oid = o.Id;
                b.Add(Txt(o.From, 20, TITLE, true));
                var r = Row(true); r.style.marginTop = 6;
                foreach (var l in o.Lines)
                {
                    double have = 0; for (int n = (int)l.Min; n < 4; n++) have += t.Store[TL.OrderKey(l.Kind, l.Item, n)];
                    string art = l.Kind == "herb" ? "duoc_" + l.Item : l.Kind == "pill" ? "dan_" + l.Item : "sv_" + l.Item;
                    var cell = Cell(TtgArt.Tex(art), l.Min, $"{Fmt.Num(have)}/{Fmt.Num(l.N)}", 84); var nm = TL.OrderItemName(l.Kind, l.Item, (int)l.Min);
                    cell.RegisterCallback<ClickEvent>(_ => Say(nm)); r.Add(cell);
                }
                b.Add(r);
                b.Add(Txt($"Thưởng {Fmt.Num(o.Lt)} nguyên khí, {Fmt.Num(o.Uy)} bản nguyên · hạn {Fmt.Num(Math.Max(0, o.Due - t.Day))} ngày", 18, DIM));
                var br = Row(); br.style.justifyContent = Justify.FlexEnd;
                br.Add(IconBtn("nut_tui", "Giao", () => Do(() => g.TlOrderDo(oid), "Đã giao đơn."), Say, main: g.TlOrderWhy(oid) == null, lockWhy: g.TlOrderWhy(oid)));
                br.Add(Confirm("tc" + oid, "nut_nho", "Từ chối", "Bấm lần nữa: bỏ đơn này", () => g.TlOrderDecline(oid)));
                b.Add(br); body.Add(b);
            }
        }

        /* ---------------- Khách hư không ---------------- */

        void MerchantPanel(Game g, TlState t)
        {
            var m = t.Merchant; body.Add(Title("Khách hư không"));
            if (m == null) { body.Add(Txt("Khách đã đi.", 19, DIM)); return; }
            body.Add(Txt($"Ở lại {Fmt.Num(Math.Max(1, m.Until - t.Day))} ngày", 19, DIM));
            for (int i = 0; i < m.Offers.Count; i++)
            {
                var o = m.Offers[i]; int ii = i; var b = Block(); var r = Row();
                string art = o.Kind == "seed" ? "hat_" + o.Item : o.Kind == "beast" ? (o.Item == "linh_ke" ? "thu_linh_ke_0" : "thu_bach_loc_0") : o.Kind == "recipe" ? "dan_" + o.Item : TL.Crop(o.Item) != null ? "duoc_" + o.Item : "dan_" + o.Item;
                r.Add(Cell(TtgArt.Tex(art), o.Kind == "buy" ? o.Min : -1, Fmt.Num(o.N), 84));
                string name = o.Kind == "seed" ? "Hạt " + TL.Crop(o.Item).Name : o.Kind == "beast" ? TL.Beast(o.Item).Name + " non" : o.Kind == "recipe" ? "Đan phương " + TL.Recipe(o.Item).Name : "Thu mua " + TL.OrderItemName(TL.Crop(o.Item) != null ? "herb" : "pill", o.Item, (int)o.Min);
                var c = new VisualElement(); c.style.flexGrow = 1; c.style.marginLeft = 10; c.Add(Txt(name, 19, TEXT, true));
                c.Add(Txt((o.Kind == "buy" ? "trả " : "giá ") + Fmt.Num(o.Price) + " nguyên khí mỗi món", 18, DIM)); r.Add(c);
                var why = g.TlMerchantWhy(ii);
                r.Add(IconBtn(o.Kind == "buy" ? "nut_ban" : "nut_tui", o.Kind == "buy" ? "Bán" : "Mua", () => Do(() => g.TlMerchantDeal(ii), "Xong."), Say, main: why == null, lockWhy: why));
                b.Add(r); body.Add(b);
            }
        }
    }
}
