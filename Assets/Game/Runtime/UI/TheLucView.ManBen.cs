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
    /// Màn Bến Hư Không (tieu-the-gioi-2.md mục 8, mẫu 10): thẻ Ủy thác (các đơn đang treo, đơn đang chọn, cần giao, được trả, Từ chối, Giao
    /// hàng, công tắc linh thú tự giao đơn kèm dòng nhắc), Khách (khách hư không, nội dung bảng cũ), Về (rời Tiểu Thế Giới) và Nâng cấp.
    /// Điểm lệch 11 của kế hoạch: người giao giữ tên trong game (ORDER_FROM), không chân dung, thẻ đơn dùng icon món hàng đầu tiên. Bản
    /// nguyên đọc từ TlOrderUy, số đơn treo từ TlOrderSlots.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Đơn ủy thác đang chọn</summary>
        double selOrder = -1;

        /// <summary>Tranh một dòng hàng của đơn: dược liệu, đan, sản vật</summary>
        static string OrderArt(TlOrderLine l) => l.Kind == "herb" ? "duoc_" + l.Item : l.Kind == "pill" ? "dan_" + l.Item : "sv_" + l.Item;
        /// <summary>Tranh một món khách bày bán hay thu mua</summary>
        static string OfferArt(TlOffer o) => o.Kind == "seed" ? "hat_" + o.Item : o.Kind == "beast" ? $"thu_{o.Item}_0" : o.Kind == "recipe" ? "dan_" + o.Item : TL.Crop(o.Item) != null ? "duoc_" + o.Item : "dan_" + o.Item;

        void ManBen(Game g, TlState t)
        {
            mTitle = "Bến Hư Không";
            var tb = ManTabs(("uythac", "toa_uy_thac", "Ủy thác", null), ("khach", t.Merchant != null ? "khach_0" : "khach_1", "Khách", null), ("ve", "thuyen", "Về", null), TheNang(g, "ben"));
            ManCanh("trong_ben");
            if (tb == "nang") { ManNangCap(g, t, "ben"); return; }
            if (t.Merchant != null)
            {
                var sh = P(new VisualElement { pickingMode = PickingMode.Ignore }, 312, 545, 120, 24); Ui.Radius(sh, 60); sh.style.backgroundColor = C("#3a2418", 0.3f);
                P(Hinh("khach_0", 180, 178), 285, 382);
            }
            ManNhanCanh(null, tb == "khach" ? (t.Merchant != null ? $"Khách ở lại {Fmt.Num(Math.Max(1, t.Merchant.Until - t.Day))} ngày" : "Khách chưa ghé") : $"{t.Orders.Count}/{g.TlOrderSlots()} đơn đang treo");
            if (tb == "khach") { BenKhach(g, t); return; }
            BenUyThac(g, t);
        }

        /// <summary>
        /// Công tắc Linh thú tự giao đơn (TlState.AutoGive, chủ dự án chốt 30/12/2026) ở góc phải dưới, cạnh nút Giao hàng; dòng nhắc ở (30, hy),
        /// rộng hw: bật mà chưa có linh thú Giao hàng đang làm được thì báo lý do, có thì báo con nào đang giao
        /// </summary>
        void BenTuGiao(Game g, TlState t, float hy, float hw)
        {
            B(Nut("toa_uy_thac", t.AutoGive ? "Tự giao: bật" : "Tự giao: tắt", () => MDo(() => { g.TlSetAutoGive(!t.AutoGive); return null; },
                t.AutoGive ? "Đã tắt linh thú tự giao đơn." : "Đã bật linh thú tự giao đơn: mỗi ngày linh thú làm Giao hàng giao các đơn kho đủ hàng."), MSay, t.AutoGive), 626, 606);
            if (!t.AutoGive) return;
            var why = g.TlAutoGiveWhy(); var c = g.TlCourier();
            B(X(why ?? $"{c?.Name} tự giao đơn kho đủ hàng mỗi ngày.", why == null ? XANH : "#b8741a", true), 30, hy, hw);
        }

        void BenUyThac(Game g, TlState t)
        {
            if (t.Orders.Count == 0)
            {
                B(Ten("Chưa có đơn"), 30, 20); B(Ld($"Cứ {TL.ORDER_GAP} ngày có thêm một đơn, treo cùng lúc tối đa {g.TlOrderSlots()} đơn."), 30, 68, 842);
                BenTuGiao(g, t, 640, 560); return;
            }
            if (t.Orders.Find(x => x.Id == selOrder) == null) selOrder = t.Orders[0].Id;
            bool big = t.Orders.Count <= 3;
            for (int i = 0; i < t.Orders.Count && i < 6; i++)
            {
                var o = t.Orders[i]; var oid = o.Id; bool sel = oid == selOrder; double left = Math.Max(0, o.Due - t.Day);
                string art = o.Lines.Count > 0 ? OrderArt(o.Lines[0]) : "toa_uy_thac";
                VisualElement box;
                if (big)
                {
                    box = B(Hop(sel), 28 + i * 284, 22, 270, 236);
                    box.Add(At(Hinh(art, 136, 116), 64, 10));
                    var cl = At(new VisualElement { pickingMode = PickingMode.Ignore }, 8, 130, 248); cl.style.alignItems = Align.Center; box.Add(cl);
                    var n = Chu(o.From, 23, CHU, true); n.style.unityTextAlign = TextAnchor.MiddleCenter; cl.Add(n);
                    var d = X($"còn {Fmt.Num(left)} ngày", left <= 1 ? DO : CHU_X); d.style.unityTextAlign = TextAnchor.MiddleCenter; cl.Add(d);
                }
                else
                {
                    box = B(Hop(sel), 28 + (i % 2) * 426, 22 + (i / 2) * 112, 414, 102);
                    box.Add(At(Hinh(art, 80, 80), 10, 8));
                    var cl = At(new VisualElement { pickingMode = PickingMode.Ignore }, 102, 6, 300); box.Add(cl);
                    cl.Add(Chu(o.From, 21, CHU, true)); cl.Add(Chu($"còn {Fmt.Num(left)} ngày", 20, left <= 1 ? DO : CHU_X));
                }
                box.pickingMode = PickingMode.Position; box.RegisterCallback<ClickEvent>(_ => { if (selOrder != oid) MPick(() => { selOrder = oid; mConfirm = null; }); });
            }
            var so = t.Orders.Find(x => x.Id == selOrder); float y0 = big ? 280 : 366;
            B(Ten($"Đơn của {so.From}"), 30, y0);
            B(Ld($"Giao đủ hàng trong {Fmt.Num(Math.Max(0, so.Due - t.Day))} ngày tới. Món có bậc, phẩm từ mức ghi trên đơn trở lên đều được tính."), 30, y0 + 48, 842);
            B(H("Cần giao"), 30, y0 + 100);
            var nr = B(Hang(12), 30, y0 + 138);
            foreach (var l in so.Lines)
            {
                double have = g.TlLineHave(l); var nm = TL.OrderItemName(l.Kind, l.Item, (int)l.Min); var nn = l.N;
                var c = O(TtgArt.Tex(OrderArt(l)), $"{Fmt.Num(have)}/{Fmt.Num(l.N)}", false, false, have < l.N, 104, 104, 76);
                c.RegisterCallback<ClickEvent>(_ => MSay($"{nm}: kho có {Fmt.Num(have)}, cần {Fmt.Num(nn)}.")); HangAdd(nr, c, 12);
            }
            float px = 30 + Math.Max(2, so.Lines.Count) * 116 + 30;
            B(H("Được trả"), px, y0 + 100);
            var pr = B(Hang(12), px, y0 + 138);
            HangAdd(pr, O(TtgArt.Tex("tien_ban_nguyen"), Fmt.Num(g.TlOrderUy(so)), false, false, false, 104, 104, 76), 12);
            HangAdd(pr, O(TtgArt.Tex("tien_nguyen_khi"), Fmt.Num(so.Lt), false, false, false, 104, 104, 76), 12);
            // Đáy: tình trạng đơn, dòng nhắc tự giao (cột trái); Từ chối, công tắc Tự giao, Giao hàng (phải)
            var why = g.TlOrderWhy(so.Id); var soid = so.Id;
            B(X(why == null ? "Đủ hàng trong Kho, giao được ngay" : why, why == null ? XANH : DO, true), 30, 616, 400);
            BenTuGiao(g, t, 676, 400);
            bool armed = mConfirm == "tc" + soid;
            B(Loc(null, armed ? "Chắc chứ?" : "Từ chối", armed, () =>
            {
                if (!armed) { mConfirm = "tc" + soid; MSay("Bấm lần nữa: bỏ đơn này"); mRev = -1; }
                else MDo(() => g.TlOrderDecline(soid));
            }, null, 62), 440, 634);
            B(Nut("nut_tui", "Giao hàng", () => MDo(() => g.TlOrderDo(soid), "Đã giao đơn."), MSay, true, why), 752, 606);
        }

        /* ---------------- Khách (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void BenKhach(Game g, TlState t)
        {
            var m = t.Merchant;
            B(Ten("Khách hư không"), 30, 18);
            if (m == null) { B(Ld("Khách hư không chưa ghé. Thỉnh thoảng có khách cập bến, bày bán hạt, con non, đan phương hay thu mua dược liệu, đan."), 30, 68, 842); return; }
            B(X($"Ở lại {Fmt.Num(Math.Max(1, m.Until - t.Day))} ngày"), 300, 32);
            for (int i = 0; i < m.Offers.Count && i < 6; i++)
            {
                var o = m.Offers[i]; int ii = i;
                var box = B(Hop(), 28, 80 + i * 108, 842, 98);
                box.Add(At(O(TtgArt.Tex(OfferArt(o)), Fmt.Num(o.N), false, false, false, 80, 80, 60), 10, 6));
                string name = o.Kind == "seed" ? "Hạt " + TL.Crop(o.Item).Name : o.Kind == "beast" ? TL.Beast(o.Item).Name + " non" : o.Kind == "recipe" ? "Đan phương " + TL.Recipe(o.Item).Name
                    : "Thu mua " + TL.OrderItemName(TL.Crop(o.Item) != null ? "herb" : "pill", o.Item, (int)o.Min);
                box.Add(At(Chu(name, 25), 108, 10, 520)); box.Add(At(X((o.Kind == "buy" ? "trả " : "giá ") + Fmt.Num(o.Price) + " nguyên khí mỗi món"), 108, 50));
                var why = g.TlMerchantWhy(ii);
                box.Add(At(Loc(o.Kind == "buy" ? "nut_ban" : "nut_tui", o.Kind == "buy" ? "Bán" : "Mua", why == null, () => { if (why != null) MSay(why); else MDo(() => g.TlMerchantDeal(ii), "Xong."); }, null, 54), 680, 20));
            }
        }
    }
}
