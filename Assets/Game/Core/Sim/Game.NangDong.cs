// Phúc Lợi, mục Năng động (docs/thiet-ke/phuc-loi.md mục 4, dữ liệu ở Data/NangDong.cs): bộ đếm 15 việc mỗi ngày, điểm ngày và điểm
// tuần (cộng dồn), nhận thưởng mốc, mở Rương Thế Giới và Rương Ngự Các. Mọi số nằm trong c.Mats nên không đổi hình dạng save. Các hệ
// thống gọi NdAdd khi việc của mình xong (sư môn, truy nã, thu hoạch…); quái và giờ online đếm ở KillMob, AddOnline.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng ndRng;
        /// <summary>RNG riêng của hai rương Năng động, để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng NdRng => ndRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2c1b3c6d);

        /// <summary>Đã mở mục Năng động (từ NangDong.OPEN_LVL)</summary>
        public bool NdOpen => C.Lvl >= NangDong.OPEN_LVL;

        /// <summary>Qua ngày (GMT+7 theo đồng hồ nhân vật) thì tiến độ việc, điểm ngày, mốc ngày đã nhận về 0; qua 00:00 thứ Hai thì điểm tuần, mốc tuần về 0</summary>
        void NdDay()
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>();
            var m = c.Mats; double day = Economy.DayOf(c.Epoch);
            if (m[NangDong.K_DAY] != day)
            {
                m[NangDong.K_DAY] = day; m.Delete(NangDong.K_DPTS); m.Delete(NangDong.K_DCLAIM);
                foreach (var t in NangDong.TASKS) m.Delete(NangDong.K_TASK + t.Id);
                foreach (var id in NangDong.OLD_TASKS) m.Delete(NangDong.K_TASK + id);
                Rev++;
            }
            double wk = NangDong.WeekOf(day);
            if (m[NangDong.K_WEEK] != wk) { m[NangDong.K_WEEK] = wk; m.Delete(NangDong.K_WPTS); m.Delete(NangDong.K_WCLAIM); Rev++; }
        }

        /// <summary>Tiến độ hôm nay của một việc (đã qua ngày mà chưa đếm thì 0)</summary>
        public double NdProgress(string id)
        {
            var m = C.Mats; if (m == null || m[NangDong.K_DAY] != Economy.DayOf(C.Epoch)) return 0;
            return Math.Max(0, m[NangDong.K_TASK + id]);
        }
        /// <summary>Điểm năng động hôm nay</summary>
        public double NdPoints() { var m = C.Mats; return m == null || m[NangDong.K_DAY] != Economy.DayOf(C.Epoch) ? 0 : Math.Max(0, m[NangDong.K_DPTS]); }
        /// <summary>Điểm năng động tuần này</summary>
        public double NdWeekPoints() { var m = C.Mats; return m == null || m[NangDong.K_WEEK] != NangDong.WeekOf(Economy.DayOf(C.Epoch)) ? 0 : Math.Max(0, m[NangDong.K_WPTS]); }
        /// <summary>Việc này làm được chưa: đã mở mục, việc cần vào phái thì phải vào phái</summary>
        public bool NdCan(NdTask t) => NdOpen && (!t.NeedSect || C.Sect != "tanthu");

        /// <summary>Cộng n vào tiến độ một việc; đủ mục tiêu thì cộng điểm ngày và điểm tuần, ghi nhật ký. Dưới cấp mở, Thử võ công thì bỏ qua</summary>
        void NdAdd(string id, double n = 1) => NdTo(id, NdProgress(id) + n);

        /// <summary>Chỉ cho test và công cụ chụp: cộng n vào tiến độ một việc như khi hệ thống của việc đó báo xong</summary>
        public void NdTestAdd(string id, double n = 1) => NdAdd(id, n);

        /// <summary>Đặt tiến độ một việc lên v (chỉ tăng): giờ online đặt theo số phút đã online</summary>
        void NdTo(string id, double v)
        {
            var t = NangDong.Task(id); if (t == null || !(v > 0) || !NdCan(t) || Testing != null) return;
            NdDay(); var m = C.Mats; string k = NangDong.K_TASK + id; double was = Math.Max(0, m[k]);
            if (was >= t.Need) return;
            double now = Math.Min(t.Need, Math.Floor(v)); if (now <= was) return;
            m[k] = now;
            if (now < t.Need) return;
            m[NangDong.K_DPTS] = Math.Max(0, m[NangDong.K_DPTS]) + t.Pts; m[NangDong.K_WPTS] = Math.Max(0, m[NangDong.K_WPTS]) + t.Pts;
            Log($"Năng động: xong \"{t.Name}\", +{Js.Grp(t.Pts)} điểm (hôm nay {Js.Grp(m[NangDong.K_DPTS])}, tuần {Js.Grp(m[NangDong.K_WPTS])}).", "good");
            Rev++;
        }

        /// <summary>Quái do người chơi (hay đồng đội) hạ: việc diệt quái cấp nào cũng được, và việc hạ quái hợp cấp nếu quái không quá thấp cấp</summary>
        void NdKill(Actor m)
        {
            if (!NdOpen) return;
            NdAdd(NangDong.KILL_ANY);
            if (m.Lvl >= C.Lvl - NangDong.KILL_GAP) NdAdd(NangDong.KILL);
        }

        /// <summary>Danh sách mốc ngày hay mốc tuần</summary>
        static NdGift[] NdGifts(bool week) => week ? NangDong.WEEK : NangDong.DAY;

        /// <summary>Trạng thái mốc i (NangDong.LOCKED, READY, CLAIMED) của tab ngày hay tuần</summary>
        public int NdState(bool week, int i)
        {
            var gs = NdGifts(week); if (i < 0 || i >= gs.Length) return NangDong.LOCKED;
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            bool now = m != null && (week ? m[NangDong.K_WEEK] == NangDong.WeekOf(day) : m[NangDong.K_DAY] == day);
            if (now && (((long)m[week ? NangDong.K_WCLAIM : NangDong.K_DCLAIM] >> i) & 1) == 1) return NangDong.CLAIMED;
            return (week ? NdWeekPoints() : NdPoints()) >= gs[i].At ? NangDong.READY : NangDong.LOCKED;
        }

        /// <summary>Số mốc đang chờ nhận ở cả hai tab (chấm đỏ trên icon Phúc Lợi)</summary>
        public int NdReady()
        {
            if (!NdOpen) return 0; int n = 0;
            for (int i = 0; i < NangDong.DAY.Length; i++) if (NdState(false, i) == NangDong.READY) n++;
            for (int i = 0; i < NangDong.WEEK.Length; i++) if (NdState(true, i) == NangDong.READY) n++;
            return n;
        }

        /// <summary>
        /// Kinh nghiệm mốc này cho nếu nhận lúc này: hệ số nhân cấp, không dưới mức tối thiểu của mốc, rồi nhân hệ số theo cấp
        /// Welfare.XpLvlMul (từ cấp 60, chủ dự án 28/12/2026); cộng NdGift.XpPct% kinh nghiệm lên cấp của cấp đang đứng (không nhân XpLvlMul,
        /// như cây trồng). Mốc không có kinh nghiệm, cấp tối đa thì 0
        /// </summary>
        public double NdXp(NdGift gift)
        {
            if (C.Lvl >= World.LEVEL_MAX) return 0;
            double xp = gift.XpPerLvl > 0 ? Math.Max(gift.XpMin, gift.XpPerLvl * C.Lvl) * Welfare.XpLvlMul(C.Lvl) : 0;
            if (gift.XpPct > 0) xp += Js.Round(World.XpNeed(C.Lvl, C.Rebirth) * gift.XpPct / 100);
            return xp;
        }

        /// <summary>
        /// Nhận thưởng mốc i: mỗi mốc một lần mỗi ngày (mốc ngày) hay mỗi tuần (mốc tuần), chỉ khi đủ điểm. Nguyên khí vào ví Tiểu Thế Giới
        /// (chưa mở thì bỏ qua), rương vào hành trang bản khóa. true là đã cộng thưởng, ghi một dòng nhật ký và tăng Rev
        /// </summary>
        public bool NdClaim(bool week, int i)
        {
            NdDay();
            if (!NdOpen || NdState(week, i) != NangDong.READY) return false;
            var c = C; var m = c.Mats; var gift = NdGifts(week)[i]; string kc = week ? NangDong.K_WCLAIM : NangDong.K_DCLAIM;
            m[kc] = (long)m[kc] | (1L << i);
            var got = new List<string>(); double xp = NdXp(gift);
            if (xp > 0) got.Add(Js.Grp(xp) + " kinh nghiệm" + (gift.XpPct > 0 ? " (gồm " + Js.Num(gift.XpPct) + "% kinh nghiệm cấp)" : ""));
            if (gift.LsK > 0) { c.LsK += gift.LsK; got.Add(Js.Grp(gift.LsK) + " linh thạch khóa"); }
            if (gift.LsT > 0) { c.LsT += gift.LsT; got.Add(Js.Grp(gift.LsT) + " linh thạch"); }
            if (gift.Nk > 0 && TL != null) { TL.Lt += gift.Nk; got.Add(Js.Grp(gift.Nk) + " nguyên khí"); }
            if (gift.Fame > 0) { GainFame(gift.Fame); got.Add(Js.Grp(gift.Fame) + " danh vọng"); }
            if (gift.Sumon > 0) { GainSumon(gift.Sumon); got.Add(Js.Grp(gift.Sumon) + " điểm sư môn"); }
            if (gift.TuVi > 0) { c.TuVi = Math.Min(TuViMax, c.TuVi + gift.TuVi); got.Add(Js.Grp(gift.TuVi) + " điểm luyện"); }
            if (gift.TieuY > 0) { m[ThoiTrang.K_PTS] = Math.Max(0, m[ThoiTrang.K_PTS]) + gift.TieuY; got.Add(Js.Grp(gift.TieuY) + " Điểm Tiếu Y"); }
            if (gift.Boxes > 0 && SktGiveN(gift.Boxes, null) > 0) got.Add(Js.Num(gift.Boxes) + " " + SuKienThang.LOOKS[SuKienThang.HOP].Name);
            void chest(string id, double n) { if (!(n > 0)) return; string k = Shops.MatKey(id, true); m[k] = m[k] + n; got.Add(Js.Num(n) + " " + ItemLooks.Goods(id).Name); }
            chest(NangDong.RUONG_TG, gift.RuongTg); chest(NangDong.RUONG_NC, gift.RuongNc);
            if (gift.Goods != null)
                foreach (var (id, n, lk) in gift.Goods) { string k = Shops.MatKey(id, lk); m[k] = m[k] + n; got.Add(Js.Grp(n) + " " + ItemLooks.Goods(id).Name + (lk ? " (khóa)" : "")); }
            Log($"Năng động {(week ? "tuần" : "ngày")} mốc {Js.Grp(gift.At)} điểm: nhận {string.Join(", ", got)}.", "good");
            // Túi Quà Võ Lâm qua trần ngày của túi, dòng nhật ký riêng báo số còn nhận được hôm nay (Game.TuiQua.cs)
            if (gift.Tq > 0) TqGive(gift.Tq, $"Năng động {(week ? "tuần" : "ngày")} mốc {Js.Grp(gift.At)} điểm");
            if (xp > 0) GainXp(xp);
            Rev++; return true;
        }

        /// <summary>Mở Rương Ngự Các (UseGoods gọi sau khi đã trừ một rương): một trong bốn phần của NC_LOOT, vào hành trang bản khóa</summary>
        void NdOpenNc()
        {
            double sum = 0; foreach (var e in NangDong.NC_LOOT) sum += e.W;
            double x = NdRng.Next() * sum; var pick = NangDong.NC_LOOT[NangDong.NC_LOOT.Length - 1];
            foreach (var e in NangDong.NC_LOOT) { x -= e.W; if (x < 0) { pick = e; break; } }
            string k = Shops.MatKey(pick.Id, true); C.Mats[k] = C.Mats[k] + pick.N;
            Log($"Mở {ItemLooks.Goods(NangDong.RUONG_NC).Name}: được {Js.Grp(pick.N)} {ItemLooks.Goods(pick.Id).Name}.", "good");
        }

        /// <summary>Mở Rương Thế Giới (UseGoods gọi sau khi đã trừ một rương): một túi yếu quyết hay mật tịch của nhánh ngẫu nhiên, phẩm chất theo TG_Q</summary>
        void NdOpenTg()
        {
            var rng = NdRng; var brs = new List<BranchDef>();
            foreach (var s in Skills.JOINABLE) brs.AddRange(Skills.BranchesOf(s));
            var br = brs[(int)Math.Min(brs.Count - 1, Math.Floor(rng.Next() * brs.Count))];
            string kind = rng.Next() < 0.5 ? Pouches.YQ : Pouches.MT;
            double sum = 0; foreach (var w in NangDong.TG_Q) sum += w;
            double x = rng.Next() * sum; int q = NangDong.TG_Q.Length - 1;
            for (int i = 0; i < NangDong.TG_Q.Length; i++) { x -= NangDong.TG_Q[i]; if (x < 0) { q = i; break; } }
            string id = Pouches.LockedId(kind, br.Id, q); C.Mats[id] = C.Mats[id] + 1;
            Log($"Mở {ItemLooks.Goods(NangDong.RUONG_TG).Name}: được {Pouches.Look(id).Name} ({Pouches.POUCH[id].Label}).", "good");
        }
    }
}
