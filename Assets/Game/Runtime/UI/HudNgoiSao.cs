using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Lễ quan ở Tuyền Châu (vai NgoiSao.ROLE; luật ở Sim/Game.NgoiSao.cs, docs/thiet-ke/ngoi-sao-bao-hap.md): đổi Võ Lâm Bảo Hạp kèm vàng
    /// hay Vật phẩm Xu lấy ba chìa khóa, Quân Công theo bảng của server (mỗi nút đổi số lần làm được lúc này, tối đa 10 như server), mở chìa khóa đang
    /// mang. Chỉ đọc state, bấm là gọi lệnh của Game; thành công thì câu kết quả lên dòng đầu
    /// </summary>
    public sealed partial class Hud
    {
        void NsNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            sh.SetRole("Võ Lâm Bảo Hạp");
            double Have(string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
            Say($"Đang mang {Fmt.Num(Have(NgoiSao.HOP))} Võ Lâm Bảo Hạp, {Fmt.Num(Have(TrangBiBoCt.XU))} Vật phẩm Xu. Hôm nay đã nhận {Fmt.Num(g.BhOnToday())}/{Fmt.Num(NgoiSao.ON_MAX)} hộp khi online.");
            Say($"Tuần này chìa khóa đã cho {Fmt.Num(Math.Floor(g.BhWeekXp() / NgoiSao.WEEK_XP * 100))}% trần kinh nghiệm và {Fmt.Num(g.BhWeekMerit())}/{Fmt.Num(NgoiSao.WEEK_MERIT)} quân công.");
            // Chưa đủ cấp, kỹ năng thì một dòng lý do; đủ thì chỉ bày cách đổi đã đủ hộp (thiếu vàng, xu thì nút hiện lý do)
            string gate = g.BhGateWhy(); int shown = 0;
            if (gate != null) Why(gate);
            for (int i = 0; i < NgoiSao.EXCHANGES.Length && gate == null; i++)
            {
                var e = NgoiSao.EXCHANGES[i]; int ii = i; double n = Math.Max(1, g.BhExCan(i));
                if (Have(NgoiSao.HOP) < e.Boxes) continue; shown++;
                var lk = ItemLooks.Goods(e.Out); string pay = e.Vang > 0 ? $"{Fmt.Num(e.Vang)} vàng" : $"{Fmt.Num(e.Xu)} Vật phẩm Xu";
                sh.Choice($"Đổi {Fmt.Num(n)} {lk?.Name ?? e.Out}", () =>
                {
                    if (g.BhEx(ii, n)) { npcSay = g.NsLastText; npcBad = false; } else { npcSay = g.BhExWhy(ii, n); npcBad = true; }
                    npcRev = -1;
                }, sub: $"Mỗi cái {Fmt.Num(e.Boxes)} Võ Lâm Bảo Hạp và {pay}.", why: g.BhExWhy(i, n), pic: ItemArt.Goods(e.Out, true), q: lk?.Quality ?? 1);
            }
            if (gate == null && shown == 0) Say($"Mang đủ {Fmt.Num(NgoiSao.EXCHANGES[0].Boxes)} Võ Lâm Bảo Hạp tới đây để đổi Chìa Khóa Thanh Đồng.");
            for (int k = 0; k < NgoiSao.KEYS.Length; k++)
            {
                var key = NgoiSao.KEYS[k]; double have = Have(key.Id); if (have < 1) continue; int kk = k;
                sh.Choice($"Mở {Fmt.Num(have)} {ItemLooks.Goods(key.Id)?.Name}", () =>
                {
                    if (g.BhOpen(kk, have) > 0) { npcSay = g.NsLastText; npcBad = false; } else { npcSay = g.BhOpenWhy(kk); npcBad = true; }
                    npcRev = -1;
                }, sub: $"Mỗi chìa {Fmt.Num(g.NsXp(key.Xp))} kinh nghiệm" + (key.Merit > 0 ? $", {Fmt.Num(key.Merit)} công trạng khi đã vào phe." : "."), why: g.BhOpenWhy(k),
                    pic: ItemArt.Goods(key.Id, true), q: ItemLooks.Goods(key.Id)?.Quality ?? 1);
            }
            // Cửa hàng Chìa Khóa Vàng (gold_key_shop, Game.ChiaVang.cs): đổi Cường Hóa Quyển 12–15, rút thưởng bằng chìa
            double gk = Have(NgoiSao.KEY_VANG); if (gk < 1) return;
            Say("Ta có một số vật phẩm quí, các hạ có muốn dùng chìa khóa vàng để đổi lấy không?");
            for (int i = 0; i < ChiaVang.SHOP.Length; i++)
            {
                var sv = ChiaVang.SHOP[i]; int ii = i; var lk = ItemLooks.Goods(sv.Id);
                sh.Choice($"Đổi 1 {lk.Name}", () =>
                {
                    if (g.CkvShop(ii)) { npcSay = g.NsLastText; npcBad = false; } else { npcSay = g.CkvShopWhy(ii); npcBad = true; }
                    npcRev = -1;
                }, sub: $"Tiêu hao {Fmt.Num(sv.Keys)} chìa khóa vàng.", why: g.CkvShopWhy(i), pic: ItemArt.Goods(sv.Id, true), q: lk.Quality);
            }
            double dn = Math.Min(gk, ChiaVang.DRAW_MAX);
            sh.Choice($"Dùng {Fmt.Num(dn)} chìa khóa vàng nhận thưởng ngẫu nhiên", () =>
            {
                if (g.CkvDraw(dn) > 0) { npcSay = g.NsLastText; npcBad = false; } else { npcSay = g.CkvDrawWhy(); npcBad = true; }
                npcRev = -1;
            }, sub: $"Mỗi chìa {Fmt.Num(g.NsXp(ChiaVang.DRAW_XP))} kinh nghiệm và một món: Mảnh Bạch Kim, Cường Hóa Quyển, Ma Đao Thạch hay Thiên Huyễn Khắc Bản.", why: g.CkvDrawWhy(),
                pic: ItemArt.Goods(NgoiSao.KEY_VANG, true), q: 3);
        }
    }
}
