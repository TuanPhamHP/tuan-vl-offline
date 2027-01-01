// Sự kiện tháng (Data/SuKienThang.cs, docs/thiet-ke/su-kien-thang.md): hộp nhận từ hoạt động (số server nhân SuKienThang.BOX_MUL), mở ra
// nguyên liệu của tháng; ở Liên Chi (Biện Kinh) đổi bánh A, B, C; dùng bánh cho kinh nghiệm quy đổi, một lần rút bảng thưởng, quà theo mốc bánh C
// và quà khi đủ 2.000, 5.000 bánh A, B. Sang tháng (GMT+7) thì thu hồi hộp, nguyên liệu, bánh của tháng khác và đặt lại số đã dùng. Mọi số ở c.Mats nên
// không đổi hình dạng save; gieo bằng RNG riêng, không đụng chuỗi ngẫu nhiên chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng sktRng;
        /// <summary>RNG riêng của Sự kiện tháng</summary>
        Rng SktRng => sktRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2545f491);
        /// <summary>Câu kết quả của lần mở hộp, đổi, dùng, nhận quà gần nhất (đúng câu ghi nhật ký; hội thoại Liên Chi hiện ở dòng đầu)</summary>
        public string SktLastText { get; private set; }
        /// <summary>Ngày đã xét sang tháng lần cuối trong phiên (không lưu)</summary>
        double sktDay = double.NaN;

        /// <summary>Tháng đang chạy (1..12, GMT+7 theo đồng hồ nhân vật) và bộ áo của nó</summary>
        public int SktMonthNow { get { int m = (int)Math.Round(MonthOf(C.Epoch) % 12); return m == 0 ? 12 : m; } }
        public SktMonth SktNow => SuKienThang.Month(SktMonthNow);
        /// <summary>Số bánh A (0), B (1), C (2) đã dùng tháng này</summary>
        public double SktUsed(int kind) => C.Mats == null ? 0 : Math.Max(0, C.Mats[kind == 0 ? SuKienThang.K_A : kind == 1 ? SuKienThang.K_B : SuKienThang.K_C]);
        public double SktHave(string id) => GoodsAll(id);

        /// <summary>
        /// Sang tháng thì thu hồi Hộp Quà Sự Kiện, nguyên liệu và bánh của mọi tháng khác tháng đang chạy (server chỉ xóa tháng liền trước; game
        /// offline hay vắng lâu nên xóa hết [Đ]), đặt lại số đã dùng và cờ quà, ghi tháng mới. Trả true khi vừa đổi tháng
        /// </summary>
        public bool SktExpire()
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>();
            var m = c.Mats; double mo = MonthOf(c.Epoch); if (m[SuKienThang.K_VER] == mo) return false;
            bool had = m[SuKienThang.K_VER] > 0; double n = 0; int now = SktMonthNow;
            void Drop(string id) { foreach (bool l in new[] { false, true }) { var k = Shops.MatKey(id, l); n += Math.Max(0, m[k]); m.Delete(k); } }
            Drop(SuKienThang.HOP);
            foreach (var mm in SuKienThang.MONTHS) if (mm.Month != now) foreach (var it in mm.Items) Drop(it.Id);
            foreach (var k in new[] { SuKienThang.K_A, SuKienThang.K_B, SuKienThang.K_C, SuKienThang.K_GIFT }) m.Delete(k);
            m[SuKienThang.K_VER] = mo;
            if (had && n >= 1) Log($"Sự kiện tháng trước đã hết: thu hồi {Js.Grp(n)} hộp quà, nguyên liệu và bánh sự kiện. Đang diễn ra: {SktNow.Name}.", "info");
            Rev++; return true;
        }

        /// <summary>AddOnline gọi mỗi khung: lần đầu trong phiên và mỗi lần qua ngày thì xét sang tháng</summary>
        void SktTick()
        {
            double day = Economy.DayOf(C.Epoch); if (day == sktDay) return;
            sktDay = day; SktExpire();
        }

        /// <summary>Nhận Hộp Quà Sự Kiện từ hoạt động (KsgAward:DropEventBox, không trần ngày): n hộp của server nhân SuKienThang.BOX_MUL, không khóa</summary>
        double SktGive(double n, string from)
        {
            if (!(n > 0) || Testing != null) return 0;
            SktExpire(); n *= SuKienThang.BOX_MUL;
            var k = Shops.MatKey(SuKienThang.HOP, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            var look = SuKienThang.LOOKS[SuKienThang.HOP];
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = n, Q = look.Quality });
            Log($"{from}: nhận {Js.Grp(n)} {look.Name}.", "good");
            Rev++; return n;
        }
        /// <summary>
        /// Nhận đúng n Hộp Quà Sự Kiện (hộp nguyên liệu event, không nhân BOX_MUL) từ thưởng Phúc Lợi, Bổ đầu (chủ dự án 27/12/2026); không khóa.
        /// from null thì không ghi nhật ký riêng (lệnh gọi tự ghi chung). Trả số hộp đã nhận
        /// </summary>
        public double SktGiveN(double n, string from)
        {
            if (!(n > 0) || Testing != null) return 0;
            SktExpire();
            var k = Shops.MatKey(SuKienThang.HOP, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            var look = SuKienThang.LOOKS[SuKienThang.HOP];
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = n, Q = look.Quality });
            if (from != null) Log($"{from}: nhận {Js.Grp(n)} {look.Name}.", "good");
            Rev++; return n;
        }
        /// <summary>Chỉ cho test, công cụ chụp: nhận hộp như một hoạt động (n hộp của server)</summary>
        public double SktTestGive(double n) => SktGive(n, "Thử");

        /// <summary>
        /// Mở tối đa max hộp: mỗi hộp rút một lần nguyên liệu 1, 2, 3 (39, 39, 19%, mỗi lần 5 tới 20 cái) hay Ngọc Lười (3%, 2 tới 6 viên), không
        /// khóa. Trả dòng kết quả hay null
        /// </summary>
        public string SktOpen(double max = 1)
        {
            if (SktExpire()) return null;
            if (GoodsAll(SuKienThang.HOP) < 1 || max < 1) return null;
            var mo = SktNow; var rng = SktRng; var p = SuKienThang.BOX_P; var got = new double[p.Length]; double boxes = 0;
            while (boxes < max && GoodsAll(SuKienThang.HOP) >= 1)
            {
                TakeGoods(SuKienThang.HOP, 1); boxes++;
                double r = rng.Next(); int i = 0; while (i < p.Length - 1 && r >= p[i]) r -= p[i++];
                bool tdn = i == 3;
                double n = tdn ? rng.Int(SuKienThang.BOX_TDN_LO, SuKienThang.BOX_TDN_HI) : rng.Int(SuKienThang.BOX_LO, SuKienThang.BOX_HI); got[i] += n;
                var k = Shops.MatKey(tdn ? SuKienThang.TDN : mo.Mat(i + 1), false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            }
            var parts = new List<string>();
            for (int i = 0; i < got.Length; i++) if (got[i] > 0) parts.Add(Js.Num(got[i]) + " " + (i == 3 ? SuKienThang.LOOKS[SuKienThang.TDN].Name : mo.Items[i].Name));
            string text = $"Mở {Js.Grp(boxes)} {SuKienThang.LOOKS[SuKienThang.HOP].Name}: được {string.Join(", ", parts)}.";
            Log(text, "good"); SktLastText = text; Rev++; return text;
        }

        bool SktLvlOk => C.Rebirth * 100 + C.Lvl >= SuKienThang.LVL;
        /// <summary>Vì sao chưa đổi được n lần bánh thường (c false) hay bánh C (c true); null là được: gần Liên Chi, đủ cấp, đủ vật liệu</summary>
        public string SktMakeWhy(bool cake3, double n = 1)
        {
            if (!Near(SuKienThang.ROLE)) return "Phải đứng gần Liên Chi ở Biện Kinh.";
            if (!SktLvlOk) return $"Cấp {Js.Grp(SuKienThang.LVL)} trở lên mới tham gia sự kiện.";
            if (n < 1) return "Số lần không hợp lệ.";
            var mo = SktNow;
            (string Id, double N)[] need = cake3
                ? new[] { (mo.Cake(1), n), (mo.Cake(2), n), (mo.Mat(3), SuKienThang.EX_M3 * n) }
                : new[] { (mo.Mat(1), SuKienThang.EX_M1 * n), (mo.Mat(2), SuKienThang.EX_M2 * n), (SuKienThang.TDN, SuKienThang.EX_TDN * n) };
            foreach (var x in need) if (GoodsAll(x.Id) < x.N) return $"Cần {Js.Grp(x.N)} {ItemLooks.Goods(x.Id)?.Name}.";
            return null;
        }
        /// <summary>Đổi n lần: bánh thường ra A hay B mỗi bên một nửa (IsRate(50)), bánh C từ 1 A, 1 B, 6 nguyên liệu 3. Món ra không khóa</summary>
        public bool SktMake(bool cake3, double n = 1)
        {
            var why = SktMakeWhy(cake3, n); if (why != null) { Log(why, "bad"); return false; }
            var mo = SktNow; var m = C.Mats;
            if (cake3)
            {
                TakeGoods(mo.Cake(1), n); TakeGoods(mo.Cake(2), n); TakeGoods(mo.Mat(3), SuKienThang.EX_M3 * n);
                var k = Shops.MatKey(mo.Cake(3), false); m[k] = Math.Max(0, m[k]) + n;
                Log(SktLastText = $"Đổi được {Js.Grp(n)} {mo.Items[5].Name}.", "good");
            }
            else
            {
                TakeGoods(mo.Mat(1), SuKienThang.EX_M1 * n); TakeGoods(mo.Mat(2), SuKienThang.EX_M2 * n); TakeGoods(SuKienThang.TDN, SuKienThang.EX_TDN * n);
                double a = 0; var rng = SktRng; for (int i = 0; i < n; i++) if (rng.Next() < SuKienThang.EX_AB_P) a++;
                var ka = Shops.MatKey(mo.Cake(1), false); var kb = Shops.MatKey(mo.Cake(2), false);
                m[ka] = Math.Max(0, m[ka]) + a; m[kb] = Math.Max(0, m[kb]) + (n - a);
                Log(SktLastText = $"Đổi được {Js.Grp(a)} {mo.Items[3].Name}, {Js.Grp(n - a)} {mo.Items[4].Name}.", "good");
            }
            Rev++; return true;
        }

        /// <summary>Loại bánh của món id tháng này (0 A, 1 B, 2 C), −1 khi không phải bánh của tháng đang chạy</summary>
        public int SktCakeKind(string id) { var mo = SktNow; for (int i = 0; i < 3; i++) if (mo.Cake(i + 1) == id) return i; return -1; }
        /// <summary>Vì sao chưa dùng được bánh loại kind; null là được: đủ cấp, có bánh, chưa đủ trần tháng, bánh C cần đã dùng đủ 2.000 A và 2.000 B</summary>
        public string SktUseWhy(int kind)
        {
            if (kind < 0 || kind > 2) return "Không phải bánh của sự kiện tháng này.";
            var mo = SktNow;
            if (!SktLvlOk) return $"Cấp {Js.Grp(SuKienThang.LVL)} trở lên mới dùng được {mo.Items[3 + kind].Name}.";
            if (GoodsAll(mo.Cake(kind + 1)) < 1) return $"Không có {mo.Items[3 + kind].Name} trong hành trang.";
            if (SktUsed(kind) >= SuKienThang.MaxUse(kind)) return $"Tháng này đã dùng {Js.Grp(SuKienThang.MaxUse(kind))} {mo.Items[3 + kind].Name}.";
            if (kind == 2 && (SktUsed(0) < SuKienThang.REQ_USE || SktUsed(1) < SuKienThang.REQ_USE))
                return $"Cần dùng đủ {Js.Grp(SuKienThang.REQ_USE)} {mo.Items[3].Name} và {Js.Grp(SuKienThang.REQ_USE)} {mo.Items[4].Name} trước.";
            return null;
        }

        /// <summary>Kết quả các lần dùng bánh, cộng dồn để ghi một dòng nhật ký</summary>
        sealed class SktSum
        {
            public double N, Xp, Fame, Sumon, Ph, Merit, Qi, Ll, Money;
            public readonly List<string> Order = new List<string>(); public readonly Dictionary<string, double> Goods = new Dictionary<string, double>();
            public void Add(string name, double n) { if (!Goods.ContainsKey(name)) { Goods[name] = 0; Order.Add(name); } Goods[name] += n; }
            public string Text()
            {
                var p = new List<string>();
                if (Xp > 0) p.Add(Js.Grp(Xp) + " kinh nghiệm");
                if (Money > 0) p.Add(Economy.Money(Money));
                foreach (var name in Order) p.Add(Js.Num(Goods[name]) + " " + name);
                if (Fame > 0) p.Add(Js.Grp(Fame) + " danh vọng"); if (Sumon > 0) p.Add(Js.Grp(Sumon) + " điểm sư môn");
                if (Ph > 0) p.Add(Js.Grp(Ph) + " điểm Phong Hoa"); if (Merit > 0) p.Add(Js.Grp(Merit) + " công trạng");
                if (Qi > 0) p.Add(Js.Grp(Qi) + " chân khí"); if (Ll > 0) p.Add(Js.Grp(Ll) + " lịch luyện");
                return p.Count == 0 ? "không có gì" : string.Join(", ", p);
            }
        }
        /// <summary>Trao một dòng thưởng (bảng, mốc, quà) vào tổng s; món vào hành trang bản không khóa (nStatus 1)</summary>
        void SktGiveAward(SktAward a, SktSum s, string from)
        {
            if (a.Xp > 0) { double x = SuKienThang.Xp(a.Xp, C.Lvl); if (x > 0) { RewardXp(x); s.Xp += x; } }
            if (a.XpLv > 0 && C.Lvl < World.LEVEL_MAX) { double x = a.XpLv * C.Lvl; RewardXp(x); s.Xp += x; }
            // Kinh nghiệm cộng thẳng của quà tháng; cấp tối đa thì không có như kinh nghiệm quy đổi
            if (a.Exp > 0 && C.Lvl < World.LEVEL_MAX) { RewardXp(a.Exp); s.Xp += a.Exp; }
            if (a.Money > 0) { C.Money += a.Money; s.Money += a.Money; }
            if (a.Fame > 0) { GainFame(a.Fame); s.Fame += a.Fame; }
            if (a.Sumon > 0) { GainSumon(a.Sumon); s.Sumon += a.Sumon; }
            if (a.Merit > 0) { GainMerit(a.Merit); s.Merit += a.Merit; }
            if (a.Ph > 0) { C.Mats[TrangSuc.K_PTS] = Math.Max(0, C.Mats[TrangSuc.K_PTS]) + a.Ph; s.Ph += a.Ph; }
            if (a.Pot != null) GivePots(a.Pot, a.N, from);
            // Chân khí vào Khí Hải (chưa có cảnh giới hay đã đầy thì mất như server), lịch luyện Chân Võ kẹp ở trần LL_MAX [Đ], mật tịch siêu cấp của
            // lưu phái đang theo (Tân Thủ không có lưu phái thì không nhận, như SuperFactionBook trả về khi không có sách)
            if (a.Qi > 0) s.Qi += KmGainQi(a.Qi, null);
            if (a.Ll > 0) { double ll = Math.Min(a.Ll, CvSpace); if (ll > 0) { C.LichLuyen += ll; s.Ll += ll; } }
            if (a.Book && Jx2Books.Loaded) { var d = MatTichNguon.Of("sieu", C.Branch); if (d != null) MtGain(d.Id, from); }
            if (a.Id != null)
            {
                var k = Shops.MatKey(a.Id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + a.N;
                var look = ItemLooks.Goods(a.Id); string name = look?.Name ?? a.Id; s.Add(name, a.N);
                if (a.News) Log($"Chúc mừng {C.Name} từ sự kiện {SktNow.Name} nhận được {Js.Grp(a.N)} {name}!", "ht");
            }
        }
        /// <summary>Rút một dòng của bảng theo trọng số còn lại (dòng game chưa có đã bỏ, chia lại trọng số)</summary>
        static SktAward SktRoll(SktAward[] t, double r)
        {
            double sum = 0; foreach (var a in t) sum += a.W;
            double x = r * sum; foreach (var a in t) { if (x < a.W) return a; x -= a.W; }
            return t[t.Length - 1];
        }

        /// <summary>
        /// Dùng tối đa max bánh loại kind (monthlyEvent_OnUseItem): mỗi cái cộng kinh nghiệm cố định theo cấp và số lần trùng sinh (SuKienThang.CakeXp), rút
        /// một lần bảng 1 (A, B) hay bảng 2 (C), bánh C đủ mốc thì nhận quà mốc. Dừng khi hết bánh hay chạm trần. Trả dòng kết quả, không dùng được thì null
        /// </summary>
        public string SktUse(int kind, double max = 1)
        {
            if (SktExpire()) return null;
            if (SktUseWhy(kind) != null || max < 1) return null;
            var mo = SktNow; var rng = SktRng; var s = new SktSum(); string key = kind == 0 ? SuKienThang.K_A : kind == 1 ? SuKienThang.K_B : SuKienThang.K_C;
            while (s.N < max && SktUseWhy(kind) == null)
            {
                TakeGoods(mo.Cake(kind + 1), 1); s.N++; C.Mats[key] = SktUsed(kind) + 1;
                double x = SuKienThang.CakeXp(kind == 2, C.Lvl, C.Rebirth); if (x > 0) { RewardXp(x); s.Xp += x; }
                SktGiveAward(SktRoll(kind == 2 ? SuKienThang.AWARD2 : SuKienThang.AWARD1, rng.Next()), s, mo.Items[3 + kind].Name);
                if (kind == 2)
                {
                    // Một mốc có thể có nhiều dòng (cùng At): trao hết, ghi nhật ký một lần
                    bool hit = false;
                    foreach (var ms in SuKienThang.MILESTONES)
                        if (ms.At == SktUsed(2)) { SktGiveAward(ms.A, s, "Mốc " + Js.Grp(ms.At)); hit = true; }
                    if (hit) Log($"Đã dùng {Js.Grp(SktUsed(2))} {mo.Items[5].Name}: nhận quà mốc.", "good");
                }
            }
            string text = $"Dùng {Js.Grp(s.N)} {mo.Items[3 + kind].Name}: được {s.Text()}.";
            // Đốt pháo hoa thứ Năm tới Chủ nhật của server tính theo bánh dùng trong ngày: Võ Lâm Bảo Hạp (Game.NgoiSao.cs)
            BhFirework(s.N);
            Log(text, "good"); SktLastText = text; Rev++; return text;
        }
        /// <summary>Mốc bánh C kế tiếp (số lần, phần thưởng), null khi đã qua hết</summary>
        public (double At, SktAward A)? SktNextMilestone()
        {
            foreach (var ms in SuKienThang.MILESTONES) if (ms.At > SktUsed(2)) return ms;
            return null;
        }

        /// <summary>Tháng này đã nhận quà i của SuKienThang.GIFTS chưa (0, 1: đủ 1.200 bánh A, B; 2, 3: đủ 2.000; 4, 5: đủ 5.000; 6, 7: đủ 8.000)</summary>
        public bool SktGiftTaken(int i) => C.Mats != null && i >= 0 && i < SuKienThang.GIFTS.Length
            && ((int)Math.Max(0, C.Mats[SuKienThang.K_GIFT]) & (1 << SuKienThang.GIFT_BIT[i])) != 0;
        /// <summary>Quà i đã đủ số bánh đã dùng và chưa nhận (không xét đứng gần Liên Chi)</summary>
        public bool SktGiftReady(int i) => i >= 0 && i < SuKienThang.GIFTS.Length && !SktGiftTaken(i) && SktUsed(SuKienThang.GiftKind(i)) >= SuKienThang.GIFT_AT[i];
        /// <summary>Quà đầu tiên chờ nhận theo thứ tự GIFTS, −1 khi không có</summary>
        public int SktGiftNext() { for (int i = 0; i < SuKienThang.GIFTS.Length; i++) if (SktGiftReady(i)) return i; return -1; }
        /// <summary>Số quà chờ nhận</summary>
        public int SktGiftsWaiting() { int n = 0; for (int i = 0; i < SuKienThang.GIFTS.Length; i++) if (SktGiftReady(i)) n++; return n; }
        /// <summary>Vì sao chưa nhận được quà i của SuKienThang.GIFTS; null là được</summary>
        public string SktGiftWhy(int i)
        {
            if (i < 0 || i >= SuKienThang.GIFTS.Length) return "Không có quà này.";
            if (!Near(SuKienThang.ROLE)) return "Phải đứng gần Liên Chi ở Biện Kinh.";
            if (SktGiftTaken(i)) return "Tháng này đã nhận quà này rồi.";
            int k = SuKienThang.GiftKind(i);
            return SktUsed(k) < SuKienThang.GIFT_AT[i] ? $"Cần dùng đủ {Js.Grp(SuKienThang.GIFT_AT[i])} {SktNow.Items[3 + k].Name}." : null;
        }
        public bool SktGift(int i)
        {
            if (SktExpire()) return false;
            var why = SktGiftWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[SuKienThang.K_GIFT] = (int)Math.Max(0, C.Mats[SuKienThang.K_GIFT]) | (1 << SuKienThang.GIFT_BIT[i]);
            var s = new SktSum(); foreach (var a in SuKienThang.GIFTS[i]) SktGiveAward(a, s, "Quà sự kiện");
            Log(SktLastText = $"Nhận quà dùng đủ {Js.Grp(SuKienThang.GIFT_AT[i])} {SktNow.Items[3 + SuKienThang.GiftKind(i)].Name}: {s.Text()}.", "good");
            Rev++; return true;
        }

        /// <summary>Vì sao chưa dùng được món sự kiện id ở Túi đồ (UseGoodsWhy gọi); null là dùng được</summary>
        string SktUseGoodsWhy(string id)
        {
            if (id == SuKienThang.HOP) return GoodsAll(id) < 1 ? $"Không có {SuKienThang.LOOKS[id].Name} trong hành trang." : null;
            if (id == SuKienThang.TDN) return "Mang tới Liên Chi ở Biện Kinh để đổi bánh sự kiện.";
            if (id == SuKienThang.TUI_TDN) return GoodsAll(id) < 1 ? $"Không có {SuKienThang.LOOKS[id].Name} trong hành trang." : null;
            int k = SktCakeKind(id); if (k >= 0) return SktUseWhy(k);
            int mo = SuKienThang.MonthOfItem(id);
            if (mo != SktMonthNow) return "Món của sự kiện tháng khác, không còn dùng được.";
            return "Mang tới Liên Chi ở Biện Kinh để đổi bánh sự kiện.";
        }
        /// <summary>Dùng một món sự kiện ở Túi đồ (UseGoods gọi trước khi trừ món): mở một hộp hay dùng một bánh</summary>
        bool SktUseGoods(string id) => id == SuKienThang.HOP ? SktOpen(1) != null : id == SuKienThang.TUI_TDN ? SktOpenTdnBag(1) != null : SktUse(SktCakeKind(id), 1) != null;
        /// <summary>
        /// Mở tối đa max Túi Ngọc Lười (túi khóa trước): mỗi túi ra SuKienThang.TUI_TDN_N Ngọc Lười, túi khóa thì ngọc khóa; một dòng nhật ký. Null
        /// khi không có túi
        /// </summary>
        public string SktOpenTdnBag(double max = 1)
        {
            var m = C.Mats; string lk = Shops.MatKey(SuKienThang.TUI_TDN, true), fk = Shops.MatKey(SuKienThang.TUI_TDN, false);
            double nl = Math.Min(Math.Floor(max), Math.Floor(Math.Max(0, m[lk]))), nf = Math.Min(Math.Floor(max) - nl, Math.Floor(Math.Max(0, m[fk])));
            if (!(nl + nf >= 1)) return null;
            m[lk] = m[lk] - nl; m[fk] = m[fk] - nf;
            void Give(bool lock_, double bags) { if (bags > 0) { var k = Shops.MatKey(SuKienThang.TDN, lock_); m[k] = Math.Max(0, m[k]) + bags * SuKienThang.TUI_TDN_N; } }
            Give(true, nl); Give(false, nf);
            string text = $"Mở {Js.Grp(nl + nf)} {SuKienThang.LOOKS[SuKienThang.TUI_TDN].Name}: được {Js.Grp((nl + nf) * SuKienThang.TUI_TDN_N)} {SuKienThang.LOOKS[SuKienThang.TDN].Name}.";
            Log(text, "good"); SktLastText = text; Rev++; return text;
        }
    }
}
