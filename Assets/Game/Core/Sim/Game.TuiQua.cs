// Túi Quà Võ Lâm (Data/TuiQua.cs, docs/thiet-ke/thoi-trang.md mục 15.6): nhận túi qua hoạt động theo trần ngày (cuối tuần gấp đôi), túi của
// tháng trước bị thu hồi khi sang tháng, mở túi rút một lần trên bảng điểm Phong Hoa và món. Nguồn đã gắn: online 60 phút trong ngày
// (AddOnline, Runtime gọi; sim không gọi), hạ boss thế giới, Đại Chiến Bảo Hạp, Rương Vàng Đại Chiến (Game.WorldBoss.cs, chỉ chạy khi WbOn;
// sim, test để tắt), mốc 16 Ngôi Sao, 100 Nữ Oa (Game.NgoiSao.cs); nguồn riêng của game (chủ dự án chốt 30/12/2026): mốc Năng động ngày,
// ba lượt đầu chiến trường, mỗi lá thư Dã Tẩu, mỗi việc sư môn, lệnh truy nã lớn. Mọi số nằm ở c.Mats nên không đổi hình dạng save. Gieo
// bằng RNG riêng, không đụng chuỗi ngẫu nhiên chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng tqRng;
        /// <summary>RNG riêng của Túi Quà Võ Lâm</summary>
        Rng TqRng => tqRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x6d2b79f5);
        /// <summary>Ngày đã xét hết hạn lần cuối trong phiên (không lưu): AddOnline chạy mỗi khung, chỉ xét lại khi qua ngày</summary>
        double tqDay = double.NaN;

        /// <summary>Số túi đang có (phần tự do cộng phần khóa)</summary>
        public double TqHave() => GoodsAll(TuiQua.ID);
        /// <summary>Trần túi hôm nay (GMT+7 theo đồng hồ nhân vật)</summary>
        public double TqLimit() => TuiQua.Limit(C.Epoch);
        /// <summary>Số túi đã nhận qua hoạt động hôm nay</summary>
        public double TqToday() => C.Mats != null && C.Mats[TuiQua.K_NGAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[TuiQua.K_NHAN]) : 0;
        /// <summary>Túi đang giữ thuộc tháng trước (chưa thu hồi)</summary>
        public bool TqStale => TqHave() >= 1 && C.Mats[TuiQua.K_THANG] != MonthOf(C.Epoch);

        /// <summary>
        /// Sang tháng (GMT+7) thì thu hồi mọi túi đang giữ và ghi tháng mới (KsgItem:DeleteAll khi đăng nhập, nhận, dùng túi). Trả số túi bị thu
        /// hồi; tháng chưa đổi thì 0 và không đổi gì
        /// </summary>
        public double TqExpire()
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>();
            var m = c.Mats; double mo = MonthOf(c.Epoch); if (m[TuiQua.K_THANG] == mo) return 0;
            double n = TqHave(); m.Delete(Shops.MatKey(TuiQua.ID, false)); m.Delete(Shops.MatKey(TuiQua.ID, true)); m[TuiQua.K_THANG] = mo;
            if (n >= 1) { Log("Túi Quà Võ Lâm của tháng trước đã hết hạn: thu hồi " + Js.Grp(n) + " túi.", "info"); Rev++; }
            return n;
        }

        /// <summary>AddOnline gọi mỗi khung: lần đầu trong phiên và mỗi lần qua ngày thì xét hết hạn (thay cho lúc đăng nhập của server)</summary>
        void TqTick()
        {
            double day = Economy.DayOf(C.Epoch); if (day == tqDay) return;
            tqDay = day; TqExpire();
        }

        /// <summary>
        /// Nhận n túi từ hoạt động (KsgAward:TuiQua): thu hồi túi tháng trước, rồi nếu số đã nhận hôm nay chưa vượt trần thì cộng cả n túi (như
        /// server xét số đã nhận trước khi cộng, nên lần cuối có thể vượt trần một ít). Trả số túi đã cộng
        /// </summary>
        double TqGive(double n, string from)
        {
            if (!(n > 0) || Testing != null) return 0;
            TqExpire();
            var m = C.Mats; double lim = TqLimit(), cur = TqToday();
            if (cur > lim) return 0;
            m[TuiQua.K_NGAY] = Economy.DayOf(C.Epoch); m[TuiQua.K_NHAN] = cur + n;
            string k = Shops.MatKey(TuiQua.ID, false); m[k] = Math.Max(0, m[k]) + n;
            Emit(new LootEvent { Kind = "item", Text = TuiQua.LOOKS[TuiQua.ID].Name, N = n, Q = TuiQua.LOOKS[TuiQua.ID].Quality });
            Log(from + ": nhận " + Js.Grp(n) + " Túi Quà Võ Lâm. " + string.Format(TuiQua.LEFT, Js.Grp(Math.Max(0, lim - cur - n)), Js.Grp(lim)) + ".", "good");
            Rev++; return n;
        }

        /// <summary>Chỉ cho test và công cụ chụp: nhận n túi như một hoạt động (trần ngày, thu hồi khi sang tháng vẫn áp)</summary>
        public double TqTestGive(double n) => TqGive(n, "Thử");

        /// <summary>Vì sao chưa mở được túi; null là mở được</summary>
        public string TqOpenWhy()
        {
            if (TqStale) return TuiQua.EXPIRED;
            if (TqHave() < 1) return "Không có Túi Quà Võ Lâm trong hành trang.";
            return null;
        }

        /// <summary>Kết quả các túi vừa mở, cộng dồn để ghi một dòng nhật ký</summary>
        sealed class TqSum
        {
            public double Bags, Ph, Xp, Fame, Sumon;
            public readonly List<string> Order = new List<string>();
            public readonly Dictionary<string, double> Goods = new Dictionary<string, double>();
            public void Add(string name, double n) { if (!Goods.ContainsKey(name)) { Goods[name] = 0; Order.Add(name); } Goods[name] += n; }
            public string Text()
            {
                var parts = new List<string>();
                if (Ph > 0) parts.Add(Js.Grp(Ph) + " điểm Phong Hoa");
                foreach (var name in Order) parts.Add(Js.Num(Goods[name]) + " " + name);
                if (Xp > 0) parts.Add(Js.Grp(Xp) + " kinh nghiệm");
                if (Fame > 0) parts.Add(Js.Grp(Fame) + " danh vọng");
                if (Sumon > 0) parts.Add(Js.Grp(Sumon) + " điểm sư môn");
                return parts.Count == 0 ? "không có gì" : string.Join(", ", parts);
            }
        }

        /// <summary>
        /// Mở một túi (item_tuiqua_volam.lua): trừ một túi, cộng kinh nghiệm thay thế (cấp tối đa thì danh vọng hay điểm sư môn), rồi rút một lần
        /// trên bảng: điểm Phong Hoa, hay một món vào hành trang bản khóa (nStatus 4), hay không có gì
        /// </summary>
        void TqOpenOne(TqSum s)
        {
            var c = C; var m = c.Mats; var rng = TqRng;
            TakeGoods(TuiQua.ID, 1); s.Bags++;
            double xp = TuiQua.Xp(c.Lvl);
            if (xp > 0) { s.Xp += xp; GainXp(xp); }
            else if (rng.Next() < TuiQua.FULL_FAME_P) { s.Fame += TuiQua.FULL_FAME; GainFame(TuiQua.FULL_FAME); }
            else { s.Sumon += TuiQua.FULL_SUMON; GainSumon(TuiQua.FULL_SUMON); }
            var (ph, e) = TuiQua.Roll(rng.Next(), Jx2Books.Loaded);
            if (ph > 0) { m[TrangSuc.K_PTS] = Math.Max(0, m[TrangSuc.K_PTS]) + ph; s.Ph += ph; return; }
            if (e == null) return;
            string name;
            if (e.Book)
            {
                int id = TuiQua.BOOK_MIN + (int)Math.Min(TuiQua.BOOK_MAX - TuiQua.BOOK_MIN, Math.Floor(rng.Next() * (TuiQua.BOOK_MAX - TuiQua.BOOK_MIN + 1)));
                var b = GainBook(id, false); if (b == null) return;
                name = "mật tịch " + Jx2Books.Book(id).Name;
            }
            else
            {
                string k = Shops.MatKey(e.Id, true); m[k] = Math.Max(0, m[k]) + e.N;
                var look = ItemLooks.Goods(e.Id); name = look?.Name ?? e.Id;
                Emit(new LootEvent { Kind = "item", Text = name, N = e.N, Q = look?.Quality ?? 2 });
            }
            s.Add(name, e.N);
            if (e.News > 0) Log(string.Format(TuiQua.NEWS[e.News], C.Name, Js.Num(e.N), name), "ht");
        }

        /// <summary>Mở tối đa max túi (giao diện: 1 là "Dùng", TuiQua.OPEN_ALL là "Mở hết"); trả dòng kết quả, không mở được thì null (lý do ở TqOpenWhy)</summary>
        public string TqOpen(int max = 1)
        {
            if (TqExpire() >= 1) { Log(TuiQua.EXPIRED, "bad"); return null; }
            if (TqOpenWhy() != null || max < 1) return null;
            var s = new TqSum();
            while (s.Bags < max && TqHave() >= 1) TqOpenOne(s);
            string text = "Mở " + (s.Bags > 1 ? Js.Grp(s.Bags) + " " : "") + "Túi Quà Võ Lâm: được " + s.Text() + ".";
            Log(text, "good");
            Rev++; return text;
        }
    }
}
