using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Hai thẻ của mục Thú cưỡi (tên theo [TypeInfo_1] của ini Tủ áo client; ảnh mẫu chủ dự án chốt 29/12/2026). Chạm một con thì khung tròn
    /// hiện riêng con thú như mẫu; thẻ ngựa (MountUi.Card) ở lớp nổi trên máy tính.
    /// Trà mã hộ thị: mọi thú cưỡi cất được vào tủ (MountDef.Group của collect/horse.txt) theo nhóm, nhóm "Bán Thú cưỡi" lên đầu như mẫu. Game
    /// không bán thú cưỡi bằng Điểm Tiếu Y (server để giá "1;1;1" giữ chỗ), nên món mua được theo đường bán sẵn có của game: Ngự Các (linh
    /// thạch, các con nhóm Bán Thú cưỡi), Tiệm quyến rũ (điểm quyến rũ), Tiệm Phong Hoa (phiếu kèm điểm Phong Hoa); con không có đường nào
    /// ghi "[Không bán]" [Đ].
    /// Lễ thượng vãn lai: game chưa có tặng quà giữa người chơi, nên thẻ là thú cưỡi đang có (nút Dùng đặt con đó vào ô thú cưỡi) và thú cưỡi
    /// đổi được ở Tiệm quyến rũ, Tiệm Phong Hoa [Đ]
    /// </summary>
    public sealed partial class TuAoPanel
    {
        /// <summary>Nhóm bày đầu như ảnh mẫu (các con Ngự Các bán)</summary>
        const string G_BAN = "Bán Thú cưỡi";

        /// <summary>Món thú cưỡi d: tên, icon ngựa gốc JX2 viền theo bậc, thú thử, thẻ ngựa; chữ phụ đang có, hạn dùng</summary>
        Ent MountEnt(Game g, string key, MountDef d)
        {
            string sub = null;
            if (g.HasMount(d.Id))
            {
                var exp = g.MountExpire(d.Id);
                sub = d.Id == g.C.Mount ? (g.Riding ? "đang cưỡi" : "ở ô thú cưỡi") : exp is double e ? "còn " + Fmt.Dur(Math.Max(0, (e - g.C.Epoch) / 1000)) : "đã có";
            }
            else if (d.Charm > 0) sub = "mị lực " + Fmt.Num(d.Charm);
            return new Ent { Key = key, Name = d.Name, Group = d.Group, Sub = sub, Dev = d.Id, Mount = d.Id, Icon = MountUi.Icon(d), Q = MountUi.Q(d), Card = () => MountUi.Card(g, d, 300, null) };
        }

        /// <summary>Gắn đường mua cho con id: Ngự Các, Tiệm quyến rũ, Tiệm Phong Hoa (thứ tự đó); không có thì "[Không bán]"</summary>
        void Route(Game g, Ent e, string id)
        {
            e.Mode = 2;
            if (Array.IndexOf(Shops.NGU_CAC_GOODS, id) >= 0 && Shops.LsTOf(id) > 0)
            {
                var line = new[] { new KeyValuePair<string, double>(id, 1) }; string nm = e.Name;
                e.Cur = CUR_LS; e.Cost = new[] { Shops.LsTOf(id) };
                e.Why = _ => g.BuyGoodsWhy(Shops.NGU_CAC, line); e.Buy = _ => g.BuyGoods(Shops.NGU_CAC, line) ? nm : null;
                return;
            }
            int qi = QrMount(g, id); if (qi >= 0) { QrRoute(g, e, qi); return; }
            int pi = PhMount(g, id); if (pi >= 0) { PhRoute(g, e, pi); return; }
            e.Mode = -1; e.NotSale = true;
        }

        /// <summary>Hàng thú cưỡi id của Tiệm quyến rũ hợp dáng người; −1 là không có</summary>
        static int QrMount(Game g, string id)
        {
            for (int i = 0; i < TiemQuyenRu.WARES.Length; i++) { var w = TiemQuyenRu.WARES[i]; if (TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_MOUNT && TiemQuyenRu.MountOf(w.Jx) == id && TiemQuyenRu.Fits(w, g.C)) return i; }
            return -1;
        }
        /// <summary>Hàng thú cưỡi id của Tiệm Phong Hoa hợp dáng người; −1 là không có</summary>
        static int PhMount(Game g, string id)
        {
            for (int i = 0; i < PhongHoa.WARES.Length; i++) { var w = PhongHoa.WARES[i]; if (PhongHoa.Kind(w.Jx) == PhongHoa.K_MOUNT && PhongHoa.MountOf(w.Jx) == id && PhongHoa.Fits(w, g.C)) return i; }
            return -1;
        }

        /// <summary>Trà mã hộ thị: thú cưỡi theo nhóm cất tủ, nhóm Bán Thú cưỡi đầu tiên; mỗi con một đường mua hay "[Không bán]"</summary>
        List<Grp> MountCatalog(Game g)
        {
            var gs = new List<Grp>(); var by = new Dictionary<string, Grp>();
            GroupOf(gs, by, G_BAN);
            foreach (var d in Mounts.ALL)
            {
                if (string.IsNullOrEmpty(d.Group)) continue;
                var e = MountEnt(g, "m" + d.Id, d); Route(g, e, d.Id);
                GroupOf(gs, by, d.Group).Items.Add(e);
            }
            gs.RemoveAll(x => x.Items.Count == 0);
            return gs;
        }

        /// <summary>
        /// Lễ thượng vãn lai: "Thú cưỡi đang có" (chọn rồi bấm Dùng để đặt vào ô thú cưỡi, như ô thú cưỡi của bảng Nhân vật), "Đổi bằng điểm
        /// quyến rũ", "Đổi bằng phiếu Phong Hoa"
        /// </summary>
        List<Grp> MountMine(Game g)
        {
            var c = g.C; var gs = new List<Grp>();
            var mine = new Grp { Name = "Thú cưỡi đang có" };
            if (c.Mounts != null)
                foreach (var id in c.Mounts)
                {
                    var d = Mounts.Get(id); if (d == null) continue;
                    var e = MountEnt(g, "h" + id, d); string key = id, nm = d.Name;
                    e.Why = _ => id == c.Mount ? "Con này đã ở ô thú cưỡi." : g.MountWhy(key);
                    e.Buy = _ => g.UseMount(key) ? "Đã đặt " + nm + " vào ô thú cưỡi." : null;
                    mine.Items.Add(e);
                }
            if (mine.Items.Count > 0) gs.Add(mine);
            var qr = new Grp { Name = "Đổi bằng điểm quyến rũ" };
            for (int i = 0; i < TiemQuyenRu.WARES.Length; i++)
            {
                var w = TiemQuyenRu.WARES[i]; if (TiemQuyenRu.Kind(w.Jx) != TiemQuyenRu.K_MOUNT || !TiemQuyenRu.Fits(w, c)) continue;
                var d = Mounts.Get(TiemQuyenRu.MountOf(w.Jx)); if (d == null) continue;
                var e = MountEnt(g, "r" + i, d); QrRoute(g, e, i); qr.Items.Add(e);
            }
            if (qr.Items.Count > 0) gs.Add(qr);
            var ph = new Grp { Name = "Đổi bằng phiếu Phong Hoa" };
            for (int i = 0; i < PhongHoa.WARES.Length; i++)
            {
                var w = PhongHoa.WARES[i]; if (PhongHoa.Kind(w.Jx) != PhongHoa.K_MOUNT || !PhongHoa.Fits(w, c)) continue;
                var d = Mounts.Get(PhongHoa.MountOf(w.Jx)); if (d == null) continue;
                var e = MountEnt(g, "f" + i, d); PhRoute(g, e, i); ph.Items.Add(e);
            }
            if (ph.Items.Count > 0) gs.Add(ph);
            return gs;
        }
    }
}
