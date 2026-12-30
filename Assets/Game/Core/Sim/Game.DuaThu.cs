// Đưa thư hằng ngày (Data/DuaThu.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 5): nhận thư ở Dã Tẩu, gặp người nhận (nút "Kể lại sự việc") là xong
// một lần; đủ DuaThu.PER_DAY lần trong ngày thì được Rương đưa thư, dùng ở Túi đồ để mở. Gieo người nhận và rương bằng letterRng riêng.
// Tiến độ ở c.Mats (DuaThu.K_*). Auto, sim tự đưa thư bằng đúng các lệnh công khai ở đây (Bot/Bot.DuaThu.cs, công tắc BotCfg.LetterJobs).
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        readonly Rng letterRng;

        void DuaThuDay() { var m = C.Mats; double day = Economy.DayOf(C.Epoch); if (m[DuaThu.K_DAY] == day) return; m[DuaThu.K_DAY] = day; m[DuaThu.K_N] = 0; }
        /// <summary>Số lá thư đã đưa hôm nay</summary>
        public double DuaThuDone() { var m = C.Mats; return m[DuaThu.K_DAY] == Economy.DayOf(C.Epoch) ? m[DuaThu.K_N] : 0; }
        /// <summary>Người nhận lá thư đang cầm; null khi không cầm thư</summary>
        public string DuaThuTo() { int i = (int)C.Mats[DuaThu.K_TO] - 1; return i >= 0 && i < DuaThu.TO.Length ? DuaThu.TO[i] : null; }
        /// <summary>Đã mở việc đưa thư hằng ngày: thế giới JX2, đã trả việc Đưa thư của chuỗi Tân thủ</summary>
        public bool DuaThuOpen() => World.JX2_ONLY && IsDone(DuaThu.AFTER);
        /// <summary>Dã Tẩu đang có thư để nhờ (dấu "!" trên đầu): đã mở, không cầm thư, hôm nay chưa đủ số lần</summary>
        public bool DuaThuAvail() => DuaThuOpen() && DuaThuTo() == null && DuaThuDone() < DuaThu.PER_DAY;

        /// <summary>Vì sao chưa nhận thư ở NPC này được; null là nhận được</summary>
        public string DuaThuWhy(string giver)
        {
            if (!DuaThu.IsGiver(giver)) return "Người này không nhờ đưa thư.";
            if (!DuaThuOpen()) return "Làm xong việc \"Đưa thư\" của Dã Tẩu đã.";
            var to = DuaThuTo(); if (to != null) return "Đang cầm thư gửi " + Quests.NpcName(to) + ", đưa xong rồi nhận tiếp.";
            if (DuaThuDone() >= DuaThu.PER_DAY) return "Hôm nay đã đưa đủ " + Js.Grp(DuaThu.PER_DAY) + " lá thư, mai quay lại.";
            if (!NearNpc(giver)) return "Lại gần Dã Tẩu để nhận thư.";
            return null;
        }

        /// <summary>Nhận một lá thư ở Dã Tẩu: người nhận gieo ngẫu nhiên, nửa số lần cùng thành, nửa số lần ở thành khác</summary>
        public bool DuaThuTake(string giver)
        {
            if (DuaThuWhy(giver) != null) return false;
            DuaThuDay();
            string town = World.Npc(giver)?.Map; bool same = letterRng.Next() < DuaThu.SAME_TOWN; var pool = new List<int>();
            for (int pass = 0; pass < 2 && pool.Count == 0; pass++)
                for (int i = 0; i < DuaThu.TO.Length; i++)
                {
                    var n = World.Npc(DuaThu.TO[i]); if (n == null || !World.Open(n.Map)) continue;
                    if (pass == 1 || (n.Map == town) == same) pool.Add(i);
                }
            if (pool.Count == 0) { Log("Không có ai để đưa thư.", "bad"); return false; }
            int k = pool[(int)(letterRng.Next() * pool.Count)]; C.Mats[DuaThu.K_TO] = k + 1;
            var to = World.Npc(DuaThu.TO[k]);
            Log($"Nhận thư của Dã Tẩu gửi {to.Name} ở {World.MAP[to.Map]?.Name ?? to.Map} (lần {Js.Grp(DuaThuDone() + 1)}/{Js.Grp(DuaThu.PER_DAY)} hôm nay).", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>
        /// Gặp người nhận thư (Talk gọi): xong một lần, thưởng kinh nghiệm theo cấp và tiền (trên cấp DuaThu.HIGH_LVL thì ít kinh nghiệm hơn
        /// và linh thạch thay tiền), DuaThu.FAME danh vọng; lần thứ DuaThu.BONUS_AT thêm linh thạch và Hộp Mù Ngự Các; lần thứ PER_DAY trong ngày tặng Rương đưa thư. Trả
        /// lời người nhận nói, rỗng khi không phải người nhận
        /// </summary>
        string DuaThuGive(string npc)
        {
            if (DuaThuTo() != npc) return "";
            DuaThuDay(); var c = C; var m = c.Mats; m[DuaThu.K_TO] = 0; m[DuaThu.K_N] = m[DuaThu.K_N] + 1; double n = m[DuaThu.K_N];
            bool high = c.Lvl > DuaThu.HIGH_LVL;
            double xp = c.Lvl >= World.LEVEL_MAX ? 0 : Js.Round(World.XpNeed(c.Lvl, c.Rebirth) * (high ? DuaThu.XP_K_HIGH : DuaThu.XP_K));
            double money = Js.Round(DuaThu.Money(c.Lvl)), lst = high ? DuaThu.LST_HIGH : 0;
            c.Money += money; c.LsT += lst;
            string say = "Thư của Dã Tẩu à? Đa tạ thiếu hiệp đã cất công mang tới.";
            Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest");
            Log($"Đưa thư xong (lần {Js.Grp(n)}/{Js.Grp(DuaThu.PER_DAY)} hôm nay): {Js.Grp(xp)} kinh nghiệm" + (money > 0 ? ", " + Economy.Money(money) : "") + (lst > 0 ? $", {Js.Grp(lst)} linh thạch" : "") + (DuaThu.FAME > 0 ? $", {Js.Grp(DuaThu.FAME)} danh vọng" : "") + ".", "quest");
            if (DuaThu.IsBonus(n))
            {
                c.LsT += DuaThu.BONUS_LST; string kn = Shops.MatKey(NangDong.RUONG_NC, true); m[kn] = m[kn] + 1;
                Log($"Lá thư thứ {Js.Grp(n)} hôm nay, Dã Tẩu thưởng thêm {Js.Grp(DuaThu.BONUS_LST)} linh thạch và 1 {ItemLooks.Goods(NangDong.RUONG_NC).Name}.", "good");
            }
            if (n == DuaThu.PER_DAY) { string k = Shops.MatKey(DuaThu.CHEST, true); m[k] = m[k] + 1; Log($"Đủ {Js.Grp(DuaThu.PER_DAY)} lá thư hôm nay, nhận {ItemLooks.Goods(DuaThu.CHEST).Name}.", "good"); }
            if (xp > 0) RewardXp(xp);
            // Danh vọng mỗi lá (chủ dự án chốt 29/12/2026)
            GainFame(DuaThu.FAME);
            NdAdd(NangDong.THU);
            // Túi Quà Võ Lâm mỗi lá (Game.TuiQua.cs, chủ dự án chốt 30/12/2026)
            TqGive(TuiQua.THU_N, "Đưa thư cho Dã Tẩu");
            Emit(new QuestEvent()); Rev++; return say;
        }

        /// <summary>Mở Rương đưa thư (UseGoods gọi sau khi đã trừ một rương): gieo một dòng của DuaThu.CHEST_TABLE</summary>
        void DuaThuChest()
        {
            var p = DuaThu.CHEST_TABLE[DuaThu.Roll(letterRng)]; var c = C; string got; double xp = 0;
            if (p.LsT > 0) { c.LsT += p.LsT; got = Js.Grp(p.LsT) + " linh thạch"; }
            else if (p.Goods != null) { string k = Shops.MatKey(p.Goods, true); c.Mats[k] = c.Mats[k] + p.N; got = Js.Num(p.N) + " " + (ItemLooks.Goods(p.Goods)?.Name ?? p.Goods); }
            else { xp = c.Lvl >= World.LEVEL_MAX ? 0 : Js.Round(World.XpNeed(c.Lvl, c.Rebirth) * p.XpK); got = Js.Grp(xp) + " kinh nghiệm"; }
            Log("Mở " + ItemLooks.Goods(DuaThu.CHEST).Name + ": " + got + (p.LsT >= 100 ? ". Trúng giải đặc biệt!" : "."), "good");
            if (xp > 0) RewardXp(xp);
        }
    }
}
