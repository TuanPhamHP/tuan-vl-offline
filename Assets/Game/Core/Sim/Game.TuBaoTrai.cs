// Tụ Bảo Trai (Data/TuBaoTrai.cs, docs/thiet-ke/tu-bao-trai.md) theo script server VNG ksgvn/event/tubaotrai: quay ở Chủ thương hội bằng Huyền
// Thạch (bảng miễn phí, món theo cột miễn phí, không tính lượt) hay Thiên Kiêu Lệnh (bảng trả phí, tính lượt tích lũy, lệnh khóa dùng trước thì món
// ra cũng khóa); mốc tích lũy 100 tới 10.000 lượt; mỗi tháng GMT+7 là một kỳ, sang kỳ thì lượt, mốc, bộ đếm đặt lại. Mỗi lượt cộng danh vọng Tụ Bảo
// Trai khi đã mở [Đ]. Huyền Thạch nhận khi trả việc ngày Lương Sơn, Vạn Kiếm Trũng, Địa Huyền Cung (TbtStone). Mọi số ở c.Mats (khóa tbt_*), không
// đổi hình dạng save; gieo bằng RNG riêng, không đụng chuỗi ngẫu nhiên chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng tbtRng;
        /// <summary>RNG riêng của Tụ Bảo Trai</summary>
        Rng TbtRng => tbtRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x5b8d3a17);

        /// <summary>Các dòng bảng vừa ra ở lần quay gần nhất (theo thứ tự lượt; không lưu), bảng của lần đó, câu kết quả</summary>
        public readonly List<int> TbtLastRows = new List<int>();
        public bool TbtLastIb { get; private set; }
        public string TbtLastText { get; private set; }

        /// <summary>Kỳ đang chạy: Năm × 12 + tháng theo GMT+7 của đồng hồ nhân vật (EVENT_TUBAOTRAI_VERSION của server)</summary>
        public double TbtPeriodNow => MonthOf(C.Epoch);
        /// <summary>Bảng quay của kỳ đang chạy</summary>
        public TbtAward[] TbtTable => TuBaoTrai.Table(TbtPeriodNow);
        /// <summary>Số liệu trong c.Mats thuộc kỳ đang chạy (sang tháng mà chưa quay thì coi như trống, không cần ghi)</summary>
        bool TbtFresh => C.Mats != null && C.Mats[TuBaoTrai.K_VER] == TbtPeriodNow;
        /// <summary>Số lượt trả phí tích lũy của kỳ này</summary>
        public double TbtCount() => TbtFresh ? Math.Max(0, C.Mats[TuBaoTrai.K_N]) : 0;
        /// <summary>Đã nhận mốc i của kỳ này (bit i của K_GOT; server bit 2 + i của TASKID_TUBAOTRAI_AWARD)</summary>
        public bool TbtClaimed(int i) => TbtFresh && i >= 0 && i < 31 && ((long)Math.Max(0, C.Mats[TuBaoTrai.K_GOT]) & (1L << i)) != 0;
        /// <summary>Số lần dòng i đã ra trong kỳ ở bảng trả phí (ib) hay miễn phí</summary>
        public double TbtLimitN(bool ib, int i) => TbtFresh ? Math.Max(0, C.Mats[TuBaoTrai.KLim(ib, i)]) : 0;
        /// <summary>Huyền Thạch đang có (khóa và không khóa)</summary>
        public double HuyenThachHave() => GoodsAll(TuBaoTrai.HUYEN_THACH);

        /// <summary>
        /// Sang kỳ mới thì xóa lượt, mốc, bộ đếm ngưỡng xuất hiện và giới hạn của kỳ cũ rồi ghi kỳ mới (tubaotrai_OnNpcTalk đặt lại task khi phiên bản
        /// sự kiện đổi). Gọi trước mọi lệnh đổi số liệu Tụ Bảo Trai
        /// </summary>
        void TbtSync()
        {
            if (C.Mats == null) C.Mats = new JsMap<double>();
            if (TbtFresh) return;
            var m = C.Mats; m.Delete(TuBaoTrai.K_N); m.Delete(TuBaoTrai.K_GOT);
            foreach (bool ib in new[] { false, true })
            {
                m.Delete(TuBaoTrai.KCnt(ib));
                // Bảng mỗi kỳ có thể khác số dòng: xóa theo bảng dài nhất đã khai báo
                int n = TuBaoTrai.AWARDS.Length; foreach (var kv in TuBaoTrai.BY_PERIOD) n = Math.Max(n, kv.Value.Length);
                for (int i = 0; i < n; i++) m.Delete(TuBaoTrai.KLim(ib, i));
            }
            m[TuBaoTrai.K_VER] = TbtPeriodNow;
        }

        /// <summary>
        /// Vì sao chưa quay được một lượt bằng Thiên Kiêu Lệnh (ib) hay Huyền Thạch; null là quay được: đứng gần Chủ thương hội, chưa đủ 10.000 lượt
        /// (server chặn cả hai cách quay, tubaotrai_CheckCondition), hành trang còn 2 ô trống, đủ Huyền Thạch hay Thiên Kiêu Lệnh
        /// </summary>
        public string TbtSpinWhy(bool ib)
        {
            if (!NearThuongHoi()) return TuBaoTrai.SAY_FAR;
            if (TbtCount() >= TuBaoTrai.MAX) return TuBaoTrai.SAY_MAX;
            if (Chars.BagFree(C) < TuBaoTrai.ROOM_SPIN) return string.Format(TuBaoTrai.SAY_ROOM, TuBaoTrai.ROOM_SPIN);
            if (ib) { if (TklHave() < TuBaoTrai.COST_IB) return TuBaoTrai.SAY_TKL; }
            else if (HuyenThachHave() < TuBaoTrai.COST_FREE) return TuBaoTrai.SAY_HT;
            return null;
        }

        /// <summary>
        /// Rút một dòng của bảng (tubaotrai_RandomOne): theo trọng số của cột; dòng có ngưỡng xuất hiện chỉ ra khi bộ đếm lượt của bảng đã tới ngưỡng,
        /// dòng có giới hạn chỉ ra khi chưa đủ số lần trong kỳ (server rút lại tới khi trúng dòng hợp lệ, tức rút theo trọng số của các dòng hợp lệ).
        /// Ra dòng có ngưỡng thì bộ đếm về 0, dòng khác thì bộ đếm cộng 1; dòng có giới hạn thì tăng số lần của nó. Không có dòng nào thì −1
        /// </summary>
        int TbtRoll(bool ib)
        {
            var t = TbtTable; var m = C.Mats; string kc = TuBaoTrai.KCnt(ib); double cnt = Math.Max(0, m[kc]);
            var w = new double[t.Length]; double sum = 0;
            for (int i = 0; i < t.Length; i++)
            {
                var a = t[i]; double x = a.W(ib); if (!(x > 0)) continue;
                if (a.Timing(ib) > 0 && cnt < a.Timing(ib)) continue;
                if (a.Limit(ib) > 0 && Math.Max(0, m[TuBaoTrai.KLim(ib, i)]) >= a.Limit(ib)) continue;
                w[i] = x; sum += x;
            }
            if (!(sum > 0)) return -1;
            double r = TbtRng.Next() * sum; int pick = -1;
            for (int i = 0; i < t.Length; i++) { if (w[i] <= 0) continue; pick = i; if (r < w[i]) break; r -= w[i]; }
            var p = t[pick];
            m[kc] = p.Timing(ib) > 0 ? 0 : cnt + 1;
            if (p.Limit(ib) > 0) { string kl = TuBaoTrai.KLim(ib, pick); m[kl] = Math.Max(0, m[kl]) + 1; }
            return pick;
        }

        /// <summary>Trao một dòng bảng (khóa theo bind): món hàng vào c.Mats, đan dược vào ô thuốc qua GivePots; tin toàn server khi dòng có Notice</summary>
        void TbtGive(TbtAward a, bool bind, bool ib)
        {
            string name;
            if (a.Pot != null) { GivePots(a.Pot, a.N, TuBaoTrai.NAME); name = a.Name; }
            else
            {
                var k = Shops.MatKey(a.Id, bind); C.Mats[k] = Math.Max(0, C.Mats[k]) + a.N;
                var look = ItemLooks.Goods(a.Id); name = look?.Name ?? a.Name;
                Emit(new LootEvent { Kind = "item", Text = name, N = a.N, Q = look?.Quality ?? 2 });
            }
            if (a.News(ib)) Log(string.Format(TuBaoTrai.NEWS, C.Name, Js.Grp(a.N), name), "ht");
        }

        /// <summary>
        /// Quay tối đa n lượt bằng Thiên Kiêu Lệnh (ib) hay Huyền Thạch (tubaotrai_StartLottery, tubaotrai_GiveAward): mỗi lượt xét lại điều kiện,
        /// trả giá, rút một dòng, trao món. Huyền Thạch: món theo cột miễn phí (khóa theo freeBind), không tính lượt. Thiên Kiêu Lệnh: 1 lệnh một lượt
        /// (lệnh khóa trước; đã dùng lệnh khóa thì món ra khóa), cộng 1 lượt tích lũy. Danh vọng Tụ Bảo Trai đã mở thì mỗi lượt cộng FAME_FREE hay
        /// FAME_IB [Đ]. Trả số lượt đã quay; ghi các dòng ra ở TbtLastRows
        /// </summary>
        public int TbtSpin(bool ib, int n = 1)
        {
            if (Dead || n < 1) return 0;
            TbtSync();
            var why = TbtSpinWhy(ib); if (why != null) { Log(why, "bad"); return 0; }
            TbtLastRows.Clear(); TbtLastIb = ib;
            var t = TbtTable; var m = C.Mats; int done = 0; double fame = 0;
            var order = new List<string>(); var sums = new Dictionary<string, double>();
            while (done < n && TbtSpinWhy(ib) == null)
            {
                int row = TbtRoll(ib); if (row < 0) break;
                bool bind;
                if (ib)
                {
                    string lk = Shops.LOCK + ThuongHai.TKL; bool usedLock = false;
                    for (int i = 0; i < TuBaoTrai.COST_IB; i++) { if (m[lk] >= 1) { m[lk] = m[lk] - 1; usedLock = true; } else m[ThuongHai.TKL] = m[ThuongHai.TKL] - 1; }
                    bind = t[row].PaidBind || usedLock;
                    m[TuBaoTrai.K_N] = TbtCount() + 1;
                }
                else { TakeGoods(TuBaoTrai.HUYEN_THACH, TuBaoTrai.COST_FREE); bind = t[row].FreeBind; }
                var a = t[row]; TbtGive(a, bind, ib); TbtLastRows.Add(row); done++;
                string nm = a.Id != null ? ItemLooks.Goods(a.Id)?.Name ?? a.Name : a.Name;
                if (!sums.ContainsKey(nm)) { sums[nm] = 0; order.Add(nm); }
                sums[nm] += a.N;
                if (DvOpen(TuBaoTrai.DV)) fame += ib ? TuBaoTrai.FAME_IB : TuBaoTrai.FAME_FREE;
            }
            if (done == 0) { Log(TbtSpinWhy(ib) ?? TuBaoTrai.SAY_MAX, "bad"); return 0; }
            var parts = new List<string>(); foreach (var nm in order) parts.Add(Js.Num(sums[nm]) + " " + nm);
            string text = $"{TuBaoTrai.NAME} ({(ib ? "Thiên Kiêu Lệnh" : "Huyền Thạch")}, {Js.Grp(done)} lượt): được {string.Join(", ", parts)}.";
            if (ib) text += " " + string.Format(TuBaoTrai.SAY_SPIN_NUM, Js.Grp(TbtCount())) + ".";
            Log(text, "good"); TbtLastText = text;
            if (fame > 0 && DvPoints(TuBaoTrai.DV) < DanhVong.CAP) DvAdd(TuBaoTrai.DV, fame);
            else if (!DvOpen(TuBaoTrai.DV)) Log(TuBaoTrai.SAY_DV_LOCKED, "info");
            Rev++; return done;
        }

        /// <summary>Mốc i đã đạt mà chưa nhận</summary>
        public bool TbtReady(int i) => i >= 0 && i < TuBaoTrai.MILESTONES.Length && TbtCount() >= TuBaoTrai.MILESTONES[i].At && !TbtClaimed(i);
        /// <summary>Có mốc chờ nhận (chấm đỏ ở bảng Thế Giới)</summary>
        public bool TbtAnyReady() { for (int i = 0; i < TuBaoTrai.MILESTONES.Length; i++) if (TbtReady(i)) return true; return false; }

        /// <summary>Vì sao chưa nhận được mốc i; null là nhận được: đứng gần Chủ thương hội, đủ lượt, chưa nhận, hành trang còn 3 ô trống (lời server)</summary>
        public string TbtClaimWhy(int i)
        {
            if (i < 0 || i >= TuBaoTrai.MILESTONES.Length) return TuBaoTrai.SAY_WRONG;
            if (!NearThuongHoi()) return TuBaoTrai.SAY_FAR;
            var ms = TuBaoTrai.MILESTONES[i];
            if (TbtCount() < ms.At) return string.Format(TuBaoTrai.SAY_NOT_YET, Js.Grp(ms.At));
            if (TbtClaimed(i)) return TuBaoTrai.SAY_GOT;
            if (Chars.BagFree(C) < TuBaoTrai.ROOM_CLAIM) return string.Format(TuBaoTrai.SAY_ROOM, TuBaoTrai.ROOM_CLAIM);
            return null;
        }

        /// <summary>
        /// Nhận mốc i (tubaotrai_GetAccumulateAward): ghi bit, trao món không khóa; mốc cuối (10.000 lượt) nhận xong thì đặt lại lượt và mọi mốc để
        /// tích lũy lại như server (bộ đếm ngưỡng xuất hiện, giới hạn giữ tới hết kỳ)
        /// </summary>
        public bool TbtClaim(int i)
        {
            TbtSync();
            var why = TbtClaimWhy(i); if (why != null) { Log(why, "bad"); return false; }
            var ms = TuBaoTrai.MILESTONES[i]; var m = C.Mats; string from = "Mốc " + Js.Grp(ms.At) + " lượt " + TuBaoTrai.NAME;
            m[TuBaoTrai.K_GOT] = (long)Math.Max(0, m[TuBaoTrai.K_GOT]) | (1L << i);
            string name = ms.Name;
            if (ms.Pearl > 0) { PearlGain(from, ms.Pearl, false); name = ItemLooks.Goods(ThuongHai.Unid(ms.Pearl, false))?.Name ?? ms.Name; }
            else if (ms.Kx != null && ms.Kx.Length > 0)
            {
                var p = KimXa.Piece(ms.Kx[(int)Math.Min(ms.Kx.Length - 1, Math.Floor(TbtRng.Next() * ms.Kx.Length))]);
                if (p != null)
                {
                    var it = KimXa.Make(p, C.NextId++, TbtRng); C.Bag.Add(it); name = Items.ItemName(it);
                    Emit(new LootEvent { Kind = "item", Text = name, Q = it.Q }); Log($"{from}: nhận được {name}.", "good");
                }
            }
            else if (ms.Id != null)
            {
                var k = Shops.MatKey(ms.Id, false); m[k] = Math.Max(0, m[k]) + ms.N;
                var look = ItemLooks.Goods(ms.Id); name = Js.Grp(ms.N) + " " + (look?.Name ?? ms.Id);
                Emit(new LootEvent { Kind = "item", Text = look?.Name ?? ms.Id, N = ms.N, Q = look?.Quality ?? 2 });
                Log($"{from}: nhận được {name}.", "good");
            }
            if (ms.News) Log(string.Format(TuBaoTrai.NEWS_MILE, C.Name, Js.Grp(ms.N), name), "ht");
            if (ms.At >= TuBaoTrai.MAX) { m.Delete(TuBaoTrai.K_N); m.Delete(TuBaoTrai.K_GOT); Log(TuBaoTrai.SAY_RESET, "good"); }
            Rev++; return true;
        }

        /// <summary>
        /// Trả một việc ngày nguồn Huyền Thạch (tubaotrai_GiveHuyenThach): cộng 1 Huyền Thạch khóa. Server cần 1 ô trống; game xếp chồng nên chỉ
        /// cần ô trống khi chưa có Huyền Thạch [Đ], hết chỗ thì không nhận như server
        /// </summary>
        void TbtStone(string from)
        {
            if (C.Mats == null || Testing != null) return;
            if (HuyenThachHave() < 1 && Chars.BagFree(C) < 1) { Log($"{from}: hành trang đầy, không nhận được Huyền Thạch.", "bad"); return; }
            var k = Shops.MatKey(TuBaoTrai.HUYEN_THACH, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + TuBaoTrai.STONE_PER_TASK;
            var look = ItemLooks.Goods(TuBaoTrai.HUYEN_THACH);
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = TuBaoTrai.STONE_PER_TASK, Q = look.Quality });
            Log($"{from}: nhận {Js.Grp(TuBaoTrai.STONE_PER_TASK)} {look.Name}.", "good"); Rev++;
        }
    }
}
