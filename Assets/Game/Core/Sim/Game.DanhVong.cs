// Danh vọng ba phe Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai (docs/thiet-ke/danh-vong.md, Data/DanhVong.cs): đọc, cộng, mở danh vọng;
// nhận, trả nhiệm vụ danh vọng (Game.CanAccept, Game.TurnIn chuyển sang đây); dùng vật phẩm danh vọng; vật phẩm +10 ở Túi cao thủ Boss sư môn.
// Mọi số ở c.Mats, không đổi hình dạng save.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Danh vọng phe f (0 Thiên Hành Tiêu Cục, 1 Lục Phiến Môn, 2 Tụ Bảo Trai); chưa mở hay hỏng là 0</summary>
        public double DvPoints(int f) { double v = C.Mats?[DanhVong.Key(f)] ?? 0; return double.IsNaN(v) ? 0 : Math.Max(0, Math.Min(DanhVong.CAP, v)); }
        /// <summary>Đã mở danh vọng phe f (xong chuỗi dẫn nhập)</summary>
        public bool DvOpen(int f) => C.Mats != null && C.Mats[DanhVong.KeyOpen(f)] == 1;
        /// <summary>Mức danh vọng phe f (chỉ số trong DanhVong.TIER_NAMES)</summary>
        public int DvTier(int f) => DanhVong.TierOf(DvPoints(f));

        /// <summary>Cộng n danh vọng phe f (kẹp trần DanhVong.CAP), ghi nhật ký và báo khi lên mức</summary>
        void DvAdd(int f, double n)
        {
            if (n <= 0) return; var fa = DanhVong.FACTIONS[f]; double v0 = DvPoints(f), v1 = Math.Min(DanhVong.CAP, v0 + n);
            C.Mats[DanhVong.Key(f)] = v1;
            Log($"Bạn nhận được {Js.Num(v1 - v0)} danh vọng {fa.Name} (đang có {Js.Num(v1)}).", "good");
            if (DanhVong.TierOf(v1) > DanhVong.TierOf(v0)) Log($"Danh vọng {fa.Name} lên mức {DanhVong.TierName(v1)}.", "good");
            Rev++;
        }
        /// <summary>Mở danh vọng phe f và cộng OPEN_GAIN (_gtask_award); đã mở thì thôi</summary>
        void DvOpenNow(int f)
        {
            if (DvOpen(f)) return; C.Mats[DanhVong.KeyOpen(f)] = 1;
            Log($"Đã mở danh vọng {DanhVong.FACTIONS[f].Name}.", "good"); DvAdd(f, DanhVong.OPEN_GAIN);
        }

        /// <summary>Số ngày GMT+7 hiện tại và số tuần (như Năng động)</summary>
        double DvDay => Economy.DayOf(C.Epoch);
        double DvWeek => NangDong.WeekOf(Economy.DayOf(C.Epoch));
        /// <summary>Việc ngày id đã trả hôm nay</summary>
        public bool DvDoneToday(string id) { var m = DanhVong.Meta(id); return m != null && m.Kind == DanhVong.K_DAY && C.Mats[DanhVong.KeyDay(m)] == DvDay; }
        /// <summary>Số lần đã trả việc tuần id trong tuần này</summary>
        public double DvWeekN(string id)
        {
            var m = DanhVong.Meta(id); if (m == null || m.Kind != DanhVong.K_WEEK || C.Mats[DanhVong.KeyWeek(m)] != DvWeek) return 0;
            return Math.Max(0, C.Mats[DanhVong.KeyWeekN(m)]);
        }

        /// <summary>
        /// Vì sao chưa nhận được nhiệm vụ danh vọng q; null là nhận được. Cấp DanhVong.LVL, việc trước của chuỗi đã trả, chưa giữ; việc lặp phải
        /// mở danh vọng phe đó, việc ngày chưa trả hôm nay, việc tuần chưa đủ WEEK_MAX lần trong tuần
        /// </summary>
        public string DvAcceptWhy(QuestDef q)
        {
            var m = DanhVong.Meta(q?.Id); if (m == null) return "Không có nhiệm vụ này.";
            if (C.Lvl < q.Lvl) return $"Cấp {Js.Num(q.Lvl)} trở lên mới nhận được.";
            if (C.Quests[q.Id] != null) return "Đang làm nhiệm vụ này.";
            if (!m.Repeat) return IsDone(q.Id) ? "Đã làm nhiệm vụ này." : !string.IsNullOrEmpty(q.After) && !IsDone(q.After) ? "Phải xong việc trước của chuỗi." : null;
            if (!DvOpen(m.Faction)) return DanhVong.SAY_LOCKED;
            if (m.Kind == DanhVong.K_DAY && DvDoneToday(q.Id)) return "Đã hoàn thành nhiệm vụ này! Ngày mai hãy quay lại";
            if (m.Kind == DanhVong.K_WEEK && DvWeekN(q.Id) >= DanhVong.WEEK_MAX) return "Đã hoàn thành nhiệm vụ này! Tuần sau hãy quay lại";
            return null;
        }
        /// <summary>Game.CanAccept gọi cho nhiệm vụ danh vọng (đã kiểm map mở, chưa giữ, chưa trả, đủ cấp)</summary>
        bool DvCanAccept(QuestDef q) => DvAcceptWhy(q) == null;

        /// <summary>
        /// Game.TurnIn gọi cho nhiệm vụ danh vọng (đã kiểm xong mọi bước, đứng gần người nhận trả): việc dẫn nhập vào c.Qdone, 100.000 kinh nghiệm
        /// JX2 quy theo cấp; việc cuối của chuỗi mở danh vọng và cộng 2.000; việc lặp cộng 100 và ghi ngày, tuần
        /// </summary>
        bool DvTurnIn(QuestDef q)
        {
            var m = DanhVong.Meta(q.Id); var c = C; c.Quests.Delete(q.Id);
            Log("Hoàn thành \"" + q.Name + "\". " + (q.Done ?? ""), "quest");
            if (!m.Repeat)
            {
                c.Qdone.Add(q.Id);
                if (m.Jx2Xp > 0) { double xp = WorldBoss.Xp(m.Jx2Xp, c.Lvl, c.Rebirth); Log("Nhận " + Js.Num(xp) + " kinh nghiệm.", "quest"); GainXp(xp); }
                if (m.Opens) DvOpenNow(m.Faction);
            }
            else
            {
                if (m.Kind == DanhVong.K_DAY) c.Mats[DanhVong.KeyDay(m)] = DvDay;
                else { double n = DvWeekN(q.Id); c.Mats[DanhVong.KeyWeek(m)] = DvWeek; c.Mats[DanhVong.KeyWeekN(m)] = n + 1; }
                DvAdd(m.Faction, DanhVong.TASK_GAIN);
            }
            Emit(new QuestEvent()); Rev++; return true;
        }

        /* ---------- Vật phẩm danh vọng ---------- */

        /// <summary>Vì sao chưa dùng được vật phẩm danh vọng id; null là dùng được: có trong hành trang, đã mở danh vọng phe đó, chưa tới trần</summary>
        public string DvUseWhy(string id)
        {
            var (f, _) = DanhVong.ItemGain(id); if (f < 0) return "Không có món này.";
            var look = ItemLooks.Goods(id); string name = look?.Name ?? id;
            if (GoodsHave(id, true) < 1 && GoodsHave(id, false) < 1) return "Không có " + name + " trong hành trang.";
            if (!DvOpen(f)) return "Hãy mở danh vọng " + DanhVong.FACTIONS[f].Name + " rồi dùng vật phẩm này";
            if (DvPoints(f) >= DanhVong.CAP) return "Danh vọng " + DanhVong.FACTIONS[f].Name + " đã tới mức cao nhất.";
            return null;
        }
        /// <summary>Dùng một vật phẩm danh vọng (món khóa trước): cộng 100 hay 10 danh vọng phe của nó</summary>
        public bool DvUse(string id)
        {
            var why = DvUseWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var (f, n) = DanhVong.ItemGain(id); var mt = C.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            if (mt[lk] >= 1) mt[lk] = mt[lk] - 1; else mt[fk] = mt[fk] - 1;
            DvAdd(f, n); return true;
        }

        Rng dvRng;
        /// <summary>RNG riêng của vật phẩm danh vọng, để không lệch chuỗi ngẫu nhiên của chiến đấu và Vé Tiếu Y</summary>
        Rng DvRng => dvRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2d4b6e31);
        /// <summary>
        /// Túi cao thủ Boss sư môn [Đ]: mỗi loại vật phẩm +10 (Độn Kiếm Tiêu Sư, Mật Thư Lục Phiến Môn, Hàng hóa bị mất) một lần gieo, xác suất
        /// DanhVong.BSM_P, ra DanhVong.BSM_N cái khóa (Sư môn phong thưởng bảo rương của Đại Hội Tỷ Võ)
        /// </summary>
        void DvBsmRoll(string from)
        {
            foreach (var fa in DanhVong.FACTIONS)
            {
                if (DvRng.Next() >= DanhVong.BSM_P) continue;
                string k = Shops.MatKey(fa.ItemSmall, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + DanhVong.BSM_N;
                Log($"{from}: nhận {Js.Num(DanhVong.BSM_N)} {ItemLooks.Goods(fa.ItemSmall)?.Name}.", "good");
            }
        }
    }
}
