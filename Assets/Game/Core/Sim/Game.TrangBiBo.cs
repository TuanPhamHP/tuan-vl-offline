// Trang bị theo bộ dòng Sư môn: nâng bộ 3 lên bộ 4 ở Học trò Thợ rèn Lưu (docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5; weapon_upgrade/
// upgrade_npc.lua do_upgrade loại 83). Món bộ 3 trong hành trang, nón, áo, quần, vũ khí cường hóa +7 trở lên; trả 1.200 vàng, Nữ Oa Tinh Thạch và
// Hoàng Kim Đại Hồng Bao theo ô; thành công 100%, món bộ 4 ra +0, không giao dịch được (bảng đồ ghi cột giao dịch 2), khảm, dòng cũ không giữ.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>RNG riêng cho nguồn nguyên liệu trang bị theo bộ, để không làm lệch chuỗi lật bài, chiến đấu</summary>
        Rng TbbRng => tbbRng ??= new Rng(0x7b5c);
        Rng tbbRng;

        /// <summary>
        /// Lá miễn phí Kim Rương Vạn Kiếm Trũng: Cổ Linh Thạch theo nhóm đại tệ của bảng gốc (TrangBiBo.ClChance, CL_N, CL_W), trần CL_DAY_MAX
        /// viên mỗi ngày; viên khóa như món của lá miễn phí. Trả số viên nhận được, 0 thì lá ra món tạp vật như thường
        /// </summary>
        public double ClCard(double stage)
        {
            var c = C; double day = Economy.DayOf(c.Epoch);
            if (c.Mats[TrangBiBo.K_CL_DAY] != day) { c.Mats[TrangBiBo.K_CL_DAY] = day; c.Mats[TrangBiBo.K_CL_N] = 0; }
            double left = TrangBiBo.CL_DAY_MAX - c.Mats[TrangBiBo.K_CL_N];
            if (left <= 0 || !TbbRng.Chance(TrangBiBo.ClChance(stage))) return 0;
            double r = TbbRng.Next() * 10000, acc = 0, n = TrangBiBo.CL_N[TrangBiBo.CL_N.Length - 1];
            for (int i = 0; i < TrangBiBo.CL_W.Length; i++) { acc += TrangBiBo.CL_W[i]; if (r < acc) { n = TrangBiBo.CL_N[i]; break; } }
            n = System.Math.Min(n, left); c.Mats[TrangBiBo.K_CL_N] = c.Mats[TrangBiBo.K_CL_N] + n;
            var k = Shops.MatKey(TrangBiBo.CO_LINH, true); c.Mats[k] = System.Math.Max(0, c.Mats[k]) + n;
            Log("Lật bài: thêm " + Js.Num(n) + " Cổ Linh Thạch.", "good"); Rev++; return n;
        }
        /// <summary>Lá trả phí qua ải Kiếm Đãng: thêm Thái Nhất Lệnh theo bảng Thái Nhất Tháp (bản Thường 5% ra 1, 5% ra 2; Anh Hùng 15% ra 1); khóa khi lá trả bằng lệnh khóa</summary>
        public double TnCard(bool hero, bool bind)
        {
            double r = TbbRng.Next(), n = hero ? (r < TrangBiBo.TN_HERO_P1 ? 1 : 0) : r < TrangBiBo.TN_P1 ? 1 : r < TrangBiBo.TN_P1 + TrangBiBo.TN_P2 ? 2 : 0;
            if (n <= 0) return 0;
            var k = Shops.MatKey(TrangBiBo.THAI_NHAT, bind); C.Mats[k] = System.Math.Max(0, C.Mats[k]) + n;
            Log("Lật bài: thêm " + Js.Num(n) + " Thái Nhất Lệnh.", "good"); Rev++; return n;
        }

        /// <summary>Rương Vàng Boss thế giới (mỗi người một rương mỗi ngày): một lần rút theo bảng Boss Năm Mới, ra Thiên Cang Lệnh hoặc Thiên Môn Kim Lệnh</summary>
        public void TbbBossRoll(string from)
        {
            double r = TbbRng.Next(); string id = r < TrangBiBo.CANG_P ? TrangBiBo.CANG : r < TrangBiBo.CANG_P + TrangBiBo.KIM_P ? TrangBiBo.KIM : null;
            if (id == null) return;
            C.Mats[id] = System.Math.Max(0, C.Mats[id]) + 1; var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = 1, Q = look.Quality }); Log(from + ": nhận 1 " + look.Name + ".", "good"); Rev++;
        }
        /// <summary>Vì sao chưa nhận được Hỏa Phụng Linh tuần ở NPC báo danh npcId; null là nhận được</summary>
        public string HplWhy(string npcId)
        {
            var c = C; string camp = ChienTruong.CampOfNpc(npcId);
            if (camp == null || c.Side != camp) return "Chỉ nhận ở người báo danh phe mình.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "người báo danh") + ".";
            if (TrangBiBo.HplOf(Chars.RankOf(c)) <= 0) return "Quân hàm Tướng Quân trở lên mới được nhận Hỏa Phụng Linh mỗi tuần.";
            if (c.Mats[TrangBiBo.K_HPL_WEEK] == NangDong.WeekOf(Economy.DayOf(c.Epoch))) return "Tuần này đã nhận Hỏa Phụng Linh.";
            return null;
        }
        /// <summary>Nhận Hỏa Phụng Linh tuần theo quân hàm (TrangBiBo.HplOf), khóa</summary>
        public bool HplClaim(string npcId)
        {
            if (HplWhy(npcId) != null) return false;
            var c = C; double n = TrangBiBo.HplOf(Chars.RankOf(c)); var k = Shops.MatKey(TrangBiBo.HPL, true);
            c.Mats[k] = System.Math.Max(0, c.Mats[k]) + n; c.Mats[TrangBiBo.K_HPL_WEEK] = NangDong.WeekOf(Economy.DayOf(c.Epoch));
            Log("Nhận " + Js.Num(n) + " Hỏa Phụng Linh tuần này (quân hàm " + Points.RANKS[Chars.RankOf(c) - 1] + ").", "good"); Rev++; return true;
        }

        /// <summary>Vì sao chưa nâng được món it lên sư môn bộ 4; null là nâng được</summary>
        public string SumonUpWhy(Item it)
        {
            var c = C; var tp = it == null ? null : Jx2Items.Get(it.T); var to = Jx2Items.Get(TrangBiBo.Up34(it?.T));
            if (tp == null || to == null) return "Chỉ nâng được trang bị sư môn bộ 3 của 14 hệ phái cũ.";
            if (!c.Bag.Contains(it)) return "Món phải nằm trong hành trang.";
            if (!NearNpc(TrangBiBo.UP_NPC)) return "Phải đứng gần " + (World.Npc(TrangBiBo.UP_NPC)?.Name ?? "Học trò Thợ rèn Lưu") + ".";
            if (c.Sect == "tanthu" || string.IsNullOrEmpty(c.Branch)) return "Phải gia nhập hệ phái mới nâng được.";
            if (TrangBiBo.UpNeedPlus(tp) && it.Plus < TrangBiBo.UP_PLUS) return "Món phải cường hóa +" + Js.Num(TrangBiBo.UP_PLUS) + " trở lên.";
            if (c.Money < TrangBiBo.Money(TrangBiBo.UP_VANG)) return "Cần " + Js.Num(TrangBiBo.UP_VANG) + " vàng (" + Economy.Money(TrangBiBo.Money(TrangBiBo.UP_VANG)) + ").";
            if (GoodsAll(TrangBiBo.HB_DAY) < TrangBiBo.UpHongBao(tp)) return "Cần " + Js.Num(TrangBiBo.UpHongBao(tp)) + " Hoàng Kim Đại Hồng Bao (đã nạp vàng).";
            if (NuOaHave() < TrangBiBo.UpNuOa(tp)) return "Cần " + Js.Num(TrangBiBo.UpNuOa(tp)) + " Nữ Oa Tinh Thạch.";
            return null;
        }
        /// <summary>Nâng món it lên sư môn bộ 4 (cùng hệ phái, ô, dáng theo TrangBiBo.Up34); trả món mới hoặc null</summary>
        public Item SumonUp(Item it)
        {
            if (SumonUpWhy(it) != null) return null;
            var c = C; var tp = Jx2Items.Get(it.T); var to = Jx2Items.Get(TrangBiBo.Up34(it.T));
            c.Bag.Remove(it);
            c.Money -= TrangBiBo.Money(TrangBiBo.UP_VANG);
            TakeGoods(Jx2Books.K_NU_OA, TrangBiBo.UpNuOa(tp)); TakeGoods(TrangBiBo.HB_DAY, TrangBiBo.UpHongBao(tp));
            var ni = Items.FromTpl(to, c.NextId++, c.Sect); ni.Bind = true; c.Bag.Add(ni);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(ni), Q = ni.Q });
            Log("Học trò Thợ rèn Lưu nâng " + Items.ItemName(it) + " thành " + Items.ItemName(ni) + ".", "good");
            Rev++; return ni;
        }
    }
}
