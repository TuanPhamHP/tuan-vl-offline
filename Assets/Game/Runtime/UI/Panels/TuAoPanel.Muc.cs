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
    /// Món của các thẻ ngoại trang, trang sức, Cổ Linh trong danh sách thả xuống (luật mua, giá, hạn giữ nguyên của Game.ThoiTrang,
    /// Game.TrangSuc, Game.TiemCoLinh): Thời trang mới (nhóm theo GroupName của coat.txt, món không bán ghi "[Không bán]", ba hạn bằng Điểm
    /// Tiếu Y, tức "Điểm thưởng" của ini), Tủ áo nhỏ (món đã lưu, Lấy hạn 30 ngày trả vàng, đính kèm phối phương uẩn linh đã lưu), Thu ngoại
    /// trang (món vĩnh viễn trong hành trang thu vào tủ), Thất bảo tháp thụ và Tiểu tiểu ngọc lâu (trang sức đeo hông bằng điểm Phong Hoa,
    /// moneyType 5 của ini), Tiệm Cổ Linh (ngoại trang phái, Cổ Linh Thạch kèm vàng, hạn 30 ngày)
    /// </summary>
    public sealed partial class TuAoPanel
    {
        /// <summary>Món ngoại trang, trang sức mẫu t: icon gốc JX2, mặc thử, thẻ xem trước (máy tính) so với món đang mặc cùng ô</summary>
        Ent TplEnt(Game g, string key, ItemTpl t, string sub)
        {
            return new Ent
            {
                Key = key, Name = t.Name, Sub = sub, Dev = t.Id, Tpls = new[] { t }, Icon = ItemArt.Of(new Item { T = t.Id }, true, big: false), BigIcon = () => ItemArt.Jx2IconOf(t), Q = 2,
                Card = () => { var now = g.C.Equip[t.Slot]; return GearUi.Card(g, ThoiTrang.Preview(t), "Xem trước", false, now != null, now, null, 300); },
            };
        }

        /// <summary>Chữ phụ của dòng: đã lưu, mị lực</summary>
        static string SubOf(bool owned, double charm, string have = "đã lưu") =>
            (owned ? have : "") + (owned && charm > 0 ? " · " : "") + (charm > 0 ? "mị lực " + Fmt.Num(charm) : "");

        /// <summary>Thời trang mới: mọi ngoại trang đúng dáng theo nhóm; món bán mua bằng Điểm Tiếu Y ở hạn đang chọn</summary>
        List<Grp> CoatSale(Game g)
        {
            int body = ThoiTrang.BodyOf(g.C); var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            foreach (var x in ThoiTrang.COATS)
            {
                if (x.Body != body) continue;
                var t = Jx2Items.Get(x.T); if (t == null) continue;
                int idx = x.Idx; bool owned = g.TtOwned(idx);
                var e = TplEnt(g, "c" + idx, t, SubOf(owned, x.Charm)); e.Group = x.Group;
                if (x.ForSale) { e.Cur = CUR_TY; e.Cost = x.Sell; e.Why = m => g.TtBuyWhy(idx, m); e.Buy = m => g.TtBuy(idx, m) is Item it ? Items.ItemName(it) : null; }
                else e.NotSale = true;
                GroupOf(gs, by, x.Group).Items.Add(e);
            }
            return gs;
        }

        /// <summary>
        /// Tủ áo nhỏ: nhóm đầu "Thêu uẩn linh khi lấy ra" (hàng chọn phối phương đã lưu cho từng phần), rồi món đã lưu theo nhóm; Lấy trả
        /// PopPrice vàng (cộng tiền của phối phương đính kèm), nhận bản hạn 30 ngày nên ô 1 Tháng đánh dấu sẵn
        /// </summary>
        List<Grp> CoatOwned(Game g)
        {
            int body = ThoiTrang.BodyOf(g.C); var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            bool anyUl = false; foreach (var u in ThoiTrang.ULS) if (g.TtUlLearned(u.Idx)) { anyUl = true; break; }
            foreach (var x in ThoiTrang.COATS)
            {
                if (x.Body != body || !g.TtOwned(x.Idx)) continue;
                var t = Jx2Items.Get(x.T); if (t == null) continue;
                int idx = x.Idx; int ul = ulPick.TryGetValue(t.Slot, out var pk) ? pk : 0; var ud = ul != 0 ? ThoiTrang.Ul(ul) : null;
                var e = TplEnt(g, "o" + idx, t, (ud != null ? "thêu " + ThoiTrang.UlShort(ud) + " · " : "") + SubOf(false, x.Charm)); e.Group = x.Group;
                e.Cur = CUR_VANG; e.Mode = 1; e.Cost = new[] { x.Pop + (ud != null ? ud.Money / 10000 : 0) };
                e.Why = _ => g.TtPopWhy(idx) ?? (ul != 0 ? g.TtPopUlWhy(idx, ul) : null);
                e.Buy = _ => g.TtPop(idx, ul) is Item it ? Items.ItemName(it) : null;
                GroupOf(gs, by, x.Group).Items.Add(e);
            }
            if (anyUl && gs.Count > 0) gs.Insert(0, new Grp { Name = "Thêu uẩn linh khi lấy ra", Body = () => { var b = new VisualElement(); b.style.paddingLeft = b.style.paddingRight = 6; b.style.paddingBottom = 4; UlChips(g, b); return b; } });
            return gs;
        }

        /// <summary>Thu ngoại trang: ngoại trang và trang sức trong hành trang theo nhóm của tủ; món vĩnh viễn thu vào được (không tốn gì)</summary>
        List<Grp> BagStore(Game g)
        {
            var c = g.C; var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            for (int i = 0; i < c.Bag.Count; i++)
            {
                var it = c.Bag[i]; bool orn = it != null && TrangSuc.IsSlot(it.Slot);
                if (it == null || !(ThoiTrang.Is(it) || orn)) continue;
                var t = Jx2Items.Get(it.T); if (t == null) continue;
                string grp = orn ? TrangSuc.OrnOfT(it.T)?.Group : ThoiTrang.CoatOfT(it.T)?.Group;
                var x = it;
                var e = TplEnt(g, "b" + i + ":" + it.T, t, ThoiTrang.ExpText(it, c.Epoch)); e.Name = Items.ItemName(it); e.Group = grp;
                e.Cur = CUR_FREE; e.Mode = 2; e.Cost = new[] { 0.0 };
                e.Why = _ => g.TtStoreWhy(x); e.Buy = _ => g.TtStore(x) ? Items.ItemName(x) : null;
                e.Card = () => GearUi.Card(g, x, "Hành trang", false, false, null, null, 300);
                GroupOf(gs, by, grp ?? (orn ? "Trang sức đeo hông" : "Ngoại trang")).Items.Add(e);
            }
            return gs;
        }

        /// <summary>Thất bảo tháp thụ: trang sức đeo hông đúng dáng theo nhóm của ornament.txt, ba hạn bằng điểm Phong Hoa</summary>
        List<Grp> OrnSale(Game g)
        {
            int body = ThoiTrang.BodyOf(g.C); var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            foreach (var x in TrangSuc.ORNS)
            {
                if (x.Body != body) continue;
                var t = Jx2Items.Get(x.T); if (t == null) continue;
                int idx = x.Idx; bool owned = g.TsOwned(idx);
                var e = TplEnt(g, "s" + idx, t, SubOf(owned, x.Charm, "đã có")); e.Group = x.Group;
                if (x.ForSale) { e.Cur = CUR_PH; e.Cost = x.Sell; e.Why = m => g.TsBuyWhy(idx, m); e.Buy = m => g.TsBuy(idx, m) is Item it ? Items.ItemName(it) : null; }
                else e.NotSale = true;
                GroupOf(gs, by, x.Group).Items.Add(e);
            }
            return gs;
        }

        /// <summary>Tiểu tiểu ngọc lâu: trang sức đã có trong ngăn, Lấy trả PopPrice vàng, nhận bản hạn 30 ngày</summary>
        List<Grp> OrnOwned(Game g)
        {
            int body = ThoiTrang.BodyOf(g.C); var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            foreach (var x in TrangSuc.ORNS)
            {
                if (x.Body != body || !g.TsOwned(x.Idx)) continue;
                var t = Jx2Items.Get(x.T); if (t == null) continue;
                int idx = x.Idx;
                var e = TplEnt(g, "q" + idx, t, SubOf(false, x.Charm)); e.Group = x.Group;
                e.Cur = CUR_VANG; e.Mode = 1; e.Cost = new[] { x.Pop };
                e.Why = _ => g.TsPopWhy(idx); e.Buy = _ => g.TsPop(idx) is Item it ? Items.ItemName(it) : null;
                GroupOf(gs, by, x.Group).Items.Add(e);
            }
            return gs;
        }

        /// <summary>
        /// Tiệm Cổ Linh (tiệm tạp hóa Cổ Linh Thạch 3001): ngoại trang phái đúng dáng, nhóm theo nhóm của tủ áo; mỗi món Cổ Linh Thạch kèm vàng,
        /// hạn 30 ngày (ô 1 Tháng đánh dấu sẵn); số vàng ghi ở chữ phụ của dòng
        /// </summary>
        List<Grp> ClGroups(Game g)
        {
            int body = ThoiTrang.BodyOf(g.C); var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            for (int i = 0; i < TiemCoLinh.WARES.Length; i++)
            {
                var w = TiemCoLinh.WARES[i]; if (w.Body != body) continue;
                var t = Jx2Items.Get(w.T); if (t == null) continue;
                int k = i; string grp = ThoiTrang.CoatOfT(w.T)?.Group ?? "Ngoại trang phái";
                var e = TplEnt(g, "l" + i, t, "kèm " + Fmt.Num(w.Money / 10000) + " vàng"); e.Group = grp;
                e.Cur = CUR_CL; e.Mode = 1; e.Cost = new[] { w.CoLinh };
                e.Why = _ => g.TclWhy(k); e.Buy = _ => g.TclBuy(k) is Item it ? Items.ItemName(it) : null;
                GroupOf(gs, by, grp).Items.Add(e);
            }
            return gs;
        }
    }
}
