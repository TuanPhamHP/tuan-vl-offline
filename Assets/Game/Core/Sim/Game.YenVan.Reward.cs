// Thưởng qua ải và lật bài của Kiếm Đãng Yến Vân (vòng A11, A12; docs/thiet-ke/kiem-dang-yen-van.md mục 2.4, 5). Qua ải 1 tới 5: kinh
// nghiệm theo tExp nhân hệ số lưu phái, quy theo phần trăm một cấp như boss thế giới (chủ dự án chốt), +4 danh vọng Chiết Xung Xã tách riêng
// (c.Mats[YenVan.K_FAME]; CxxFameInit của vòng A14 chép mức cũ từ c.Fame một lần), qua ải 5 thì báo cả thiên hạ
// như server. Lật bài: mỗi người một lá miễn phí mỗi ải (bảng JD_free1 bản Thường, YXJD_free1 bản Anh Hùng; Anh Hùng 10 lá mỗi boss mỗi người
// mỗi ngày), 8 lá trả phí 2 Thiên Kiêu Lệnh dùng chung lệnh PearlCardPaid của phiên Thương Hải Châu (JD_IB1, YXJD_IB1). Giao diện 8 lá ở
// Runtime/UI/HudYenVan.cs (vòng A13).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Giao diện lật bài của một lần qua ải: ải, bản Anh Hùng, người chơi còn lá miễn phí không (Anh Hùng hết 10 lá mỗi ngày thì không), lá
    /// miễn phí người chơi đã lật (−1 là chưa); mỗi lá miễn phí, trả phí đã lật thì ghi món ra và người lật (lá của đồng đội chỉ để hiện)
    /// </summary>
    public sealed class YvFlip
    {
        public int Stage; public bool Hero, FreeOk; public int FreeSlot = -1;
        public readonly string[] Free = new string[YenVan.CARDS], FreeWho = new string[YenVan.CARDS], Paid = new string[YenVan.CARDS];
    }

    public partial class Game
    {
        Rng yvCardRng;
        /// <summary>RNG riêng của lá miễn phí Kiếm Đãng (lá trả phí dùng RNG của Thương Hải Châu như PearlCardPaid)</summary>
        Rng YvCardRng => yvCardRng ??= new Rng(0x6b2f);

        /* ---------------- Danh vọng Chiết Xung Xã ---------------- */

        /// <summary>
        /// Cộng danh vọng Chiết Xung Xã vào khóa YenVan.K_FAME (vòng A1); trước đó gọi CxxFameInit (vòng A14, Game.VanSuc.cs) để chép mức cũ từ
        /// danh vọng chung một lần, chung một nguồn với tiệm; lên mức mới thì báo tên mức
        /// </summary>
        void YvFameAdd(double n)
        {
            if (!(n > 0)) return; CxxFameInit(); var m = C.Mats;
            string t0 = YenVan.FameName(m[YenVan.K_FAME]); m[YenVan.K_FAME] = m[YenVan.K_FAME] + n; string t1 = YenVan.FameName(m[YenVan.K_FAME]);
            Log($"Danh vọng Chiết Xung Xã +{Js.Num(n)} (đang có {Js.Num(Math.Floor(m[YenVan.K_FAME]))}).", "good");
            if (t1 != t0) Log($"Danh vọng Chiết Xung Xã lên mức {t1}.", "good");
            Rev++;
        }

        /* ---------------- Thưởng qua ải (vòng A11) ---------------- */

        /// <summary>
        /// Thưởng qua ải (JDYY_GivePrize, JDYY_GiveExpEtc, JDYY_GiveKillBossPop): kinh nghiệm tExp × hệ số lưu phái lúc vào, quy theo phần trăm
        /// một cấp; +4 danh vọng Chiết Xung Xã; qua ải 5 thì báo thiên hạ. Vật nhiệm vụ của server (Hỏa Tinh, Thổ Tinh của chuỗi Văn Sức 426, U
        /// Hỏa Trụy… của chuỗi chuyển sinh 462–466) không phát vì game chưa có các nhiệm vụ đó
        /// </summary>
        void YvReward(DungeonState d)
        {
            var y = d.Yv; if (y.Copy) { YvCopyReward(d); return; }
            if (d.Stage < 1 || d.Stage > YenVan.LAST) return;
            var tab = y.Mode == YenVan.HERO ? YenVan.XP_HERO : YenVan.XP_NORMAL;
            double jx2 = tab[d.Stage] * YenVan.RouteK(y.Routes), xp = YenVan.Xp(jx2, C.Lvl, C.Rebirth);
            GainXp(xp);
            Log($"Vượt ải {d.Stage}: nhận {Js.Num(xp)} kinh nghiệm ({Js.Num(y.Routes)} lưu phái).", "good");
            YvFameAdd(YenVan.FAME_STAGE);
            if (d.Stage == YenVan.LAST)
                Log($"Chúc mừng {C.Name} thống lĩnh tinh anh giang hồ thành công vượt qua {YenVan.NAME} bản {YenVan.ModeName(y.Mode)}!", "good");
        }

        /* ---------------- Lật bài (vòng A12) ---------------- */

        /// <summary>Số lá miễn phí bản Anh Hùng đã lật hôm nay (GMT+7) ở ải st</summary>
        int YvHeroUsed(int st) => C.Mats[YenVan.K_HERO_DAY] == Economy.DayOf(C.Epoch) ? (int)C.Mats[YenVan.K_HERO_FLIP + st] : 0;
        /// <summary>Lá miễn phí bản Anh Hùng còn lật được hôm nay ở ải st (boss của ải đó)</summary>
        public int YvHeroFreeLeft(int st) => Math.Max(0, YenVan.HERO_FREE_DAY - YvHeroUsed(st));
        void YvHeroUse(int st)
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            if (m[YenVan.K_HERO_DAY] != day) { m[YenVan.K_HERO_DAY] = day; for (int i = 1; i <= YenVan.COPY_STAGE; i++) m[YenVan.K_HERO_FLIP + i] = 0; }
            m[YenVan.K_HERO_FLIP + st] = m[YenVan.K_HERO_FLIP + st] + 1;
        }

        /// <summary>Mở giao diện lật bài khi qua ải (YvClear gọi): bản Anh Hùng hết 10 lá miễn phí của boss này thì chỉ còn lá trả phí</summary>
        void YvFlipStart(DungeonState d)
        {
            var y = d.Yv; if (y.Copy) { y.Flip = null; return; }
            bool hero = y.Mode == YenVan.HERO;
            y.Flip = new YvFlip { Stage = d.Stage, Hero = hero, FreeOk = !hero || YvHeroFreeLeft(d.Stage) > 0 };
            Log(y.Flip.FreeOk ? "Lật bài: chọn một lá miễn phí; lá trả phí tốn " + Js.Num(ThuongHai.TKL_COST) + " Thiên Kiêu Lệnh một lá."
                : $"Hôm nay đã lật hết {YenVan.HERO_FREE_DAY} lá miễn phí của boss này, còn lá trả phí.", "info");
        }

        /// <summary>Vì sao chưa lật được lá miễn phí ở ô slot (0 tới 7); null là lật được</summary>
        public string YvFreeWhy(int slot)
        {
            var f = InYenVan ? Dungeon.Yv.Flip : null;
            if (f == null || Dungeon.Yv.Phase != "flip") return "Chỉ lật bài được sau khi qua ải.";
            if (slot < 0 || slot >= YenVan.CARDS) return "Không có lá này.";
            if (f.FreeSlot >= 0) return "Ải này đã lật lá miễn phí.";
            if (f.Free[slot] != null) return "Lá này đã có người lật.";
            if (!f.FreeOk) return $"Hôm nay đã lật hết {YenVan.HERO_FREE_DAY} lá miễn phí của boss này.";
            if (Chars.BagFull(C)) return "Hành trang không đủ chỗ.";
            return null;
        }

        /// <summary>
        /// Lật lá miễn phí ở ô slot: bảng JD_free1 (bản Thường) hay YXJD_free1 (Anh Hùng), món ra đều khóa; bản Anh Hùng tính vào 10 lá của boss
        /// hôm nay. Đồng đội bot lật các ô còn lại ngay sau đó (chỉ để hiện, không ai nhận gì)
        /// </summary>
        public bool YvFreeCard(int slot)
        {
            var why = YvFreeWhy(slot); if (why != null) { Log(why, "bad"); return false; }
            var f = Dungeon.Yv.Flip;
            var goods = f.Hero ? YenVan.CARD_FREE_HERO_GOODS : ThuongHai.CARD_FREE_GOODS;
            ThuongHai.Card(f.Hero ? ThuongHai.CARD_FREE_HERO : ThuongHai.CARD_FREE, goods, YvCardRng, out int lv, out int gi);
            f.Free[slot] = CardGive(lv, gi >= 0 ? goods[gi] : default, true); f.FreeWho[slot] = C.Name; f.FreeSlot = slot;
            if (f.Hero) YvHeroUse(f.Stage);
            // Cổ Linh Thạch theo bảng lá miễn phí Vạn Kiếm Trũng (Game.TrangBiBo.cs, docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5)
            ClCard(f.Stage);
            // Lá của đồng đội: mỗi người một ô trống ngẫu nhiên, món theo cùng bảng
            foreach (var a in Allies)
            {
                var free = new List<int>(); for (int i = 0; i < YenVan.CARDS; i++) if (f.Free[i] == null) free.Add(i);
                if (free.Count == 0) break;
                int k = free[(int)YvCardRng.Int(0, free.Count - 1)];
                ThuongHai.Card(f.Hero ? ThuongHai.CARD_FREE_HERO : ThuongHai.CARD_FREE, goods, YvCardRng, out int alv, out int agi);
                f.Free[k] = alv > 0 ? ItemLooks.Goods(ThuongHai.Unid(alv, true)).Name : goods[agi].Name; f.FreeWho[k] = a.Name;
            }
            Rev++; return true;
        }

        /// <summary>Vì sao chưa lật được lá trả phí ở ô slot (0 tới 7); null là lật được (luật chung PearlCardPaidWhy: 2 Thiên Kiêu Lệnh, 8 lá mỗi ải)</summary>
        public string YvPaidWhy(int slot)
        {
            var f = InYenVan ? Dungeon.Yv.Flip : null;
            if (f == null || Dungeon.Yv.Phase != "flip") return "Chỉ lật bài được sau khi qua ải.";
            if (slot < 0 || slot >= YenVan.CARDS) return "Không có lá này.";
            if (f.Paid[slot] != null) return "Lá này đã lật.";
            return PearlCardPaidWhy();
        }

        /// <summary>Lật lá trả phí ở ô slot: dùng lệnh PearlCardPaid của Thương Hải Châu (bảng JD_IB1, bản Anh Hùng YXJD_IB1), ghi món ra lên ô</summary>
        public bool YvPaidCard(int slot)
        {
            var why = YvPaidWhy(slot); if (why != null) { Log(why, "bad"); return false; }
            bool bind = C.Mats[Shops.LOCK + ThuongHai.TKL] >= 1;
            if (!PearlCardPaid()) return false;
            Dungeon.Yv.Flip.Paid[slot] = lastCard;
            // Thái Nhất Lệnh theo bảng lá trả phí Thái Nhất Tháp (Game.TrangBiBo.cs)
            TnCard(Dungeon.Yv.Mode == YenVan.HERO, bind);
            Rev++; return true;
        }

        /// <summary>Ô lá miễn phí auto chọn (ô trống đầu tiên); −1 khi không lật được</summary>
        public int YvFreeAuto()
        {
            for (int i = 0; i < YenVan.CARDS; i++) if (YvFreeWhy(i) == null) return i;
            return -1;
        }
    }
}
