// Bộ ngoại trang chuyển sinh (docs/thiet-ke/thoi-trang.md mục 15, vòng T6): chọn hướng tu luyện, nhận bộ ba món của tầng min(n, 10) khi trùng
// sinh, đổi hướng, nhận lại. Theo bản KSG của server (ksgvn/libs/lib_reborn.lua: ReceiveCoat, ChangeRoute, ReceiveCoatAndSeal). Luật, bảng ở
// Data/ChuyenSinhTrang.cs. Sim không trùng sinh (không chạm cấp 125) nên mốc sim không đổi; món lấy id riêng của ngoại trang (ThoiTrang.Make).
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Hướng tu luyện đang chọn (ChuyenSinhTrang.LONG…PHUNG), 0 là chưa chọn</summary>
        public int CsRoute => ChuyenSinhTrang.Route(C);
        /// <summary>Tầng bộ ngoại trang chuyển sinh của nhân vật: min(số lần trùng sinh, 10)</summary>
        public int CsTang => ChuyenSinhTrang.Tang(C.Rebirth);

        /// <summary>Vì sao chưa chọn hay đổi được sang hướng r; null là được. Chọn lần đầu miễn phí, đổi hướng tốn tầng × 100 Xu (linh thạch)</summary>
        public string CsRouteWhy(int r)
        {
            var c = C;
            if (System.Array.IndexOf(ChuyenSinhTrang.ROUTES, r) < 0) return "Hướng tu luyện không có.";
            if (!Near("rebirth")) return "Phải tới gặp Bách Hiểu Sinh.";
            if (CsRoute == r) return "Đang tu hướng " + ChuyenSinhTrang.RouteName(r) + ".";
            if (CsRoute != 0 && CsTang >= 1 && c.LsT < ChuyenSinhTrang.ChangeLsT(CsTang))
                return "Đổi hướng cần " + Js.Num(ChuyenSinhTrang.ChangeLsT(CsTang)) + " linh thạch (" + Js.Num(CsTang * ChuyenSinhTrang.CHANGE_XU) + " Xu).";
            return null;
        }

        /// <summary>
        /// Chọn hay đổi hướng tu luyện (KsgReborn:ChangeRoute). Chưa trùng sinh thì chỉ ghi hướng, lần trùng sinh đầu sẽ nhận bộ; đã trùng sinh thì
        /// nhận bộ của tầng hiện tại theo hướng mới (xóa bộ cũ). Đổi hướng khi đã có hướng và đã trùng sinh tốn tầng × 100 Xu
        /// </summary>
        public bool CsChooseRoute(int r)
        {
            var c = C; if (Dead || CsRouteWhy(r) != null) return false;
            if (CsRoute != 0 && CsTang >= 1) c.LsT -= ChuyenSinhTrang.ChangeLsT(CsTang);
            c.Mats[ChuyenSinhTrang.K_ROUTE] = r;
            Log("Tu luyện theo hướng " + ChuyenSinhTrang.RouteName(r) + ".", "good");
            if (CsTang >= 1) CsGive();
            Rev++; return true;
        }

        /// <summary>Vì sao chưa nhận lại được bộ ngoại trang chuyển sinh; null là được</summary>
        public string CsReceiveWhy()
        {
            var c = C;
            if (CsTang < 1) return "Chưa trùng sinh, không thể nhận ngoại trang chuyển sinh.";
            if (CsRoute == 0) return "Chưa chọn hướng tu luyện.";
            if (!Near("rebirth")) return "Phải tới gặp Bách Hiểu Sinh.";
            double m = TrangBiBo.Money(ChuyenSinhTrang.ReceiveVang(CsTang));
            if (c.Money < m) return "Cần " + Economy.Money(m) + ".";
            return null;
        }

        /// <summary>Nhận lại bộ ngoại trang chuyển sinh của tầng, hướng hiện tại (KsgReborn:ReceiveCoatAndSeal): 100 × tầng vàng</summary>
        public bool CsReceive()
        {
            var c = C; if (Dead || CsReceiveWhy() != null) return false;
            c.Money -= TrangBiBo.Money(ChuyenSinhTrang.ReceiveVang(CsTang));
            CsGive(); Rev++; return true;
        }

        /// <summary>
        /// Phát bộ ngoại trang chuyển sinh của tầng, hướng hiện tại theo dáng (KsgReborn:ReceiveCoat): xóa mọi ngoại trang chuyển sinh đang
        /// mặc hay trong túi, rồi trao ba món vĩnh viễn, khóa, mang dòng gắn sẵn; ô ngoại trang trống thì mặc thẳng, không thì vào túi. Trả số
        /// món đã trao (túi đầy thì món đó mất lượt như mọi quà, nhận lại ở Bách Hiểu Sinh)
        /// </summary>
        int CsGive()
        {
            var c = C; int tang = CsTang, route = CsRoute; if (tang < 1 || route == 0) return 0;
            foreach (var s in ThoiTrang.SLOTS) if (ChuyenSinhTrang.IsCoat(c.Equip[s]?.T)) c.Equip.Delete(s);
            for (int i = c.Bag.Count - 1; i >= 0; i--) if (ChuyenSinhTrang.IsCoat(c.Bag[i]?.T)) c.Bag.RemoveAt(i);
            var got = new List<string>();
            foreach (var (t, lines) in ChuyenSinhTrang.Set(tang, route, ThoiTrang.BodyOf(c)))
            {
                var it = TtGive(t, null, true); if (it == null) continue;
                it.Affix = ChuyenSinhTrang.Effect(lines);
                got.Add(Items.ItemName(it));
            }
            // Tầng 9, 10 kèm ba uẩn linh vào ngăn uẩn linh của tủ áo (g_tbRebornCixiuCfg: 148/id, 149/id + 4, 150/id; vòng T7)
            var uls = new List<string>();
            foreach (var x in ChuyenSinhTrang.CIXIU)
            {
                if (x.Tang != tang || x.Route != route) continue;
                foreach (var t in new[] { "148_" + x.Id, "149_" + (x.Id + 4), "150_" + x.Id })
                {
                    var u = ThoiTrang.UlOfT(t); if (u == null) continue;
                    c.Mats[ThoiTrang.KeyUlN(u.Idx)] = System.Math.Max(0, c.Mats[ThoiTrang.KeyUlN(u.Idx)]) + 1; uls.Add(u.Name);
                }
            }
            if (uls.Count > 0) Log("Nhận uẩn linh chuyển sinh vào ngăn Uẩn Linh của Tủ áo: " + string.Join(", ", uls) + ".", "good");
            Player.Look = Chars.LookOf(c); Refresh(); Rev++;
            if (got.Count > 0) Log("Nhận ngoại trang chuyển sinh tầng " + Js.Num(tang) + " hướng " + ChuyenSinhTrang.RouteName(route) + ": " + string.Join(", ", got) + ".", "good");
            return got.Count;
        }

        /// <summary>Gọi trong Rebirth sau khi tăng số lần: đã chọn hướng thì nhận bộ của tầng mới</summary>
        void CsOnRebirth() { if (CsRoute != 0) CsGive(); }
    }
}
