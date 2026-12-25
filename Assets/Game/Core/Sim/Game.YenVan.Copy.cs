// Chế độ Sao chép của Kiếm Đãng Yến Vân (vòng A15, docs/thiet-ke/kiem-dang-yen-van.md mục 2.4, 6) theo script server VN: ở bước chuẩn bị ải 1
// bản Thường, đội trưởng trả 10 Thiên Kiêu Lệnh (tstage01.lua JumpToStage(6); bản Trung ghi 25 lệnh), cả đội sang khu ải 6 gặp Hoa Thánh Lạc
// Phi; mở ải thì năm boss Sao chép cùng ra, cả đội mang "Chân Thiên Thần hạ phàm" 5 phút (tGodStates: sinh lực ×10, bạo kích +10, sát thương
// bạo kích +50, phòng thủ bạo kích +10, giảm thương bạo kích +10, miễn dịch). Hạ đủ năm boss: 14,1 triệu kinh nghiệm × hệ số lưu phái quy theo
// phần trăm cấp, +10 danh vọng Chiết Xung Xã, đội trưởng 5 Bảo rương IB và 5 Bảo rương Kiếm Đãng, không lật bài (JDYY_GivePrizeZuoBi). Mở
// rương: Bảo rương IB quay một lá JD_IB1, Bảo rương thường quay một lá JD_free1 (lời Thanh Diên: mỗi rương bằng một lần lật lá trả phí).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- Vào chế độ Sao chép ---------------- */

        /// <summary>Vì sao chưa mở Sao chép được; null là được: bước chuẩn bị ải 1 bản Thường, đứng gần Thanh Diên, đủ 10 Thiên Kiêu Lệnh, chừa 2 ô túi</summary>
        public string YvCopyWhy()
        {
            var d = Dungeon; if (d == null || d.Id != YenVan.ID) return "Đang không ở trong Kiếm Đãng Yến Vân.";
            var y = d.Yv;
            if (y.Mode != YenVan.NORMAL) return "Hình thức Sao chép chỉ có ở bản Thường.";
            if (y.Copy || d.Stage != 1 || y.Phase != "prep") return "Chỉ mở hình thức Sao chép ở bước chuẩn bị ải 1.";
            if (Dead) return "Đang trọng thương.";
            var gd = MobAlive(y.GuideId); if (gd == null || Dist(Player.X, Player.Y, gd.X, gd.Y) > YenVan.NEAR) return $"Đứng gần {YenVan.NPC[YenVan.GUIDE[1]]} mới mở được.";
            if (TklHave() < YenVan.COPY_COST) return $"Thiên Kiêu Lệnh trên người bạn không đủ {Js.Num(YenVan.COPY_COST)} cái!";
            if (Chars.BagFree(C) < YenVan.COPY_BAG) return $"Phải chừa tối thiểu {YenVan.COPY_BAG} chỗ trống túi.";
            return null;
        }

        /// <summary>Đội trưởng mở hình thức Sao chép: trả 10 Thiên Kiêu Lệnh (lệnh khóa trước), cả đội sang bước chuẩn bị ải 6 ở khu ải 5 cạnh Hoa Thánh Lạc Phi</summary>
        public bool YvCopy()
        {
            var why = YvCopyWhy(); if (why != null) { Log(why, "bad"); return false; }
            var m = C.Mats; string lk = Shops.LOCK + ThuongHai.TKL;
            for (int i = 0; i < YenVan.COPY_COST; i++) { if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[ThuongHai.TKL] = m[ThuongHai.TKL] - 1; }
            var d = Dungeon; d.Yv.Copy = true;
            Log($"Đã trả {Js.Num(YenVan.COPY_COST)} Thiên Kiêu Lệnh, mở hình thức Sao chép.", "info");
            YvPrep(d, YenVan.COPY_STAGE);
            return true;
        }

        /* ---------------- Chân Thiên Thần hạ phàm ---------------- */

        /// <summary>Chỉ số gốc của người đang mang Chân Thiên Thần (để gỡ trả lại) và bảng chỉ số đã chỉnh (Refresh dựng bảng mới thì chỉnh lại)</summary>
        sealed class YvGod { public Stats St; public double HpMax, CritD, CritDef, CritDRes; }
        readonly Dictionary<double, YvGod> yvGods = new Dictionary<double, YvGod>();

        /// <summary>Cả đội trong trận mang Chân Thiên Thần hạ phàm 5 phút (JDYY_AddGodState): hồi đầy máu sau khi tăng sinh lực như RestoreAll</summary>
        void YvGodOn(DungeonState d)
        {
            foreach (var a in YvTeam())
            {
                AddBuff(a, new Buff { Id = "yv_than", Name = YenVan.GOD_NAME, T = YenVan.GOD_T, Dur = YenVan.GOD_T, Crit = YenVan.GOD_CRIT, Immune = 1, Good = true, Color = "#ffe08a" });
                YvGodStats(a); a.Hp = a.St.HpMax;
            }
            Log($"Nhận được hiệu quả \"{YenVan.GOD_NAME}\": sinh lực tăng tối đa {Js.Num(YenVan.GOD_HP_K)} lần, tăng bạo kích, sát thương bạo kích, phòng thủ bạo kích, giảm thương bạo kích, trạng thái miễn dịch; duy trì {Js.Num(YenVan.GOD_T / 60)} phút.", "good");
        }
        /// <summary>Chỉnh bảng chỉ số của a theo Chân Thiên Thần (sinh lực, sát thương bạo kích, phòng thủ, giảm thương bạo kích; tỉ lệ bạo kích nằm ở Buff.Crit)</summary>
        void YvGodStats(Actor a)
        {
            var st = a.St; double k = a.Hp / Math.Max(1, st.HpMax);
            var g = new YvGod { St = st, HpMax = st.HpMax, CritD = st.CritD, CritDef = st.CritDef, CritDRes = st.CritDRes };
            st.HpMax = g.HpMax * YenVan.GOD_HP_K; st.CritD = g.CritD + YenVan.GOD_CRITD; st.CritDef = g.CritDef + YenVan.GOD_CRITDEF; st.CritDRes = g.CritDRes + YenVan.GOD_CRITDRES;
            a.Hp = Math.Min(st.HpMax, st.HpMax * k); yvGods[a.Id] = g;
        }
        /// <summary>Mỗi nhịp: hết giờ hay gục thì mất; bảng chỉ số bị dựng lại (Refresh khi đổi đồ) thì chỉnh lại theo bảng mới</summary>
        void YvGodTick()
        {
            if (yvGods.Count == 0) return;
            foreach (var id in new List<double>(yvGods.Keys))
            {
                var a = Actor(id); var g = yvGods[id];
                if (a == null || a.Hp <= 0 || !a.Buffs.Exists(b => b.Id == "yv_than")) { YvGodRestore(a, g); yvGods.Remove(id); continue; }
                if (!ReferenceEquals(a.St, g.St)) YvGodStats(a);
            }
        }
        /// <summary>Gỡ Chân Thiên Thần khỏi cả đội (qua ải, thua, hết giờ; JDYY_ClearAllGodState)</summary>
        void YvGodOff()
        {
            foreach (var kv in new List<KeyValuePair<double, YvGod>>(yvGods)) { var a = Actor(kv.Key); a?.Buffs.RemoveAll(b => b.Id == "yv_than"); YvGodRestore(a, kv.Value); }
            yvGods.Clear();
        }
        void YvGodRestore(Actor a, YvGod g)
        {
            if (a == null || !ReferenceEquals(a.St, g.St)) return;
            var st = a.St; st.HpMax = g.HpMax; st.CritD = g.CritD; st.CritDef = g.CritDef; st.CritDRes = g.CritDRes;
            if (a.Hp > st.HpMax) a.Hp = st.HpMax;
        }

        /* ---------------- Thưởng Sao chép ---------------- */

        /// <summary>
        /// Qua Sao chép (JDYY_GiveExpEtc ải 6, JDYY_GivePrizeZuoBi): 14,1 triệu kinh nghiệm × hệ số lưu phái quy theo phần trăm cấp, +10 danh vọng
        /// Chiết Xung Xã; người chơi là đội trưởng nên nhận 5 Bảo rương IB và 5 Bảo rương Kiếm Đãng (thành viên server nhận 5 rương thường)
        /// </summary>
        void YvCopyReward(DungeonState d)
        {
            var y = d.Yv;
            double xp = YenVan.Xp(YenVan.XP_COPY * YenVan.RouteK(y.Routes), C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Vượt hình thức Sao chép: nhận {Js.Num(xp)} kinh nghiệm ({Js.Num(y.Routes)} lưu phái).", "good");
            YvFameAdd(YenVan.FAME_COPY);
            var m = C.Mats;
            m[YenVan.CHEST_IB] = m[YenVan.CHEST_IB] + YenVan.COPY_CHEST_IB; m[YenVan.CHEST] = m[YenVan.CHEST] + YenVan.COPY_CHEST;
            Log($"Chúc mừng {C.Name} dẫn dắt đội càn quét phó bản {YenVan.NAME}, nhận {Js.Num(YenVan.COPY_CHEST_IB)} {YvGoodsName(YenVan.CHEST_IB, "Bảo rương IB Kiếm Đãng Thường")} và {Js.Num(YenVan.COPY_CHEST)} {YvGoodsName(YenVan.CHEST, "Bảo rương Kiếm Đãng Thường")}.", "good");
            Rev++;
        }
        static string YvGoodsName(string id, string fallback) => ItemLooks.Goods(id)?.Name ?? fallback;

        /* ---------------- Mở rương ---------------- */

        /// <summary>Vì sao chưa mở được rương id (Game.UseGoodsWhy gọi); null là mở được: có rương, chừa một ô túi</summary>
        string YvChestWhy(string id)
        {
            if (Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận món trong rương.";
            return null;
        }

        /// <summary>
        /// Mở một rương (Game.UseGoods đã trừ rương, khóa trước): Bảo rương IB quay một lá JD_IB1, Bảo rương thường quay một lá JD_free1; rương khóa
        /// thì món ra khóa. Món bảng chưa có trong game thì chỉ báo tên như lá lật
        /// </summary>
        void YvChestOpen(string id, bool locked)
        {
            bool ib = id == YenVan.CHEST_IB;
            var goods = ib ? ThuongHai.CARD_PAID_GOODS : ThuongHai.CARD_FREE_GOODS;
            ThuongHai.Card(ib ? ThuongHai.CARD_PAID : ThuongHai.CARD_FREE, goods, YvCardRng, out int lv, out int gi);
            string got = CardGive(lv, gi >= 0 ? goods[gi] : default, locked || !ib);
            Log($"Mở {YvGoodsName(id, ib ? "Bảo rương IB Kiếm Đãng Thường" : "Bảo rương Kiếm Đãng Thường")}: {got}.", "info");
        }
    }
}
