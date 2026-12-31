// Tiểu Thế Giới (docs/thiet-ke/tieu-the-gioi.md; trước là Thế Lực, luật gốc ở the-luc.md, quyết định khi ghép vào game ở mục 0 của tài liệu
// đó). Lõi thế giới 60 cấp: nâng bằng bản nguyên (luyện hóa trang bị, đan, dược liệu, sản vật), nguyên khí và vật phẩm mốc khi lên cảnh;
// mỗi cấp Lõi cho nhân vật 1 điểm tiềm năng (TlState.Pts). Ngày Tiểu Thế Giới dài TheLuc.SECONDS_PER_DAY
// giây chơi, chỉ chạy lúc game đang mở (không tính chạy bù vắng mặt, Away), xử lý trọn từng ngày bằng một hàm TlDay theo thứ tự của mục 2.1.
// Ngẫu nhiên dùng bộ sinh số riêng lưu trong save (TlState.Rng), không đụng chuỗi ngẫu nhiên của trận đấu. Ví là nguyên khí, khép
// kín. Lệnh của người chơi trả lý do không làm được (null là làm được) để giao diện báo; bấm hai lần chỉ tính một lần vì lệnh xét trạng thái.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using static LacKiem.Data.TheLuc;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Đang chạy bù thời gian vắng mặt (App đặt trong lúc chạy bù): ngày Tiểu Thế Giới đứng yên (the-luc.md mục 0)</summary>
        public bool Away;
        /// <summary>Tiểu Thế Giới của nhân vật; null là chưa mở (dưới cấp TheLuc.OPEN_LVL)</summary>
        public TlState TL => C.TheLuc;

        /// <summary>Tăng mỗi khi dữ liệu Tiểu Thế Giới đổi (ngày mới, lệnh của người chơi): bảng Tiểu Thế Giới chỉ dựng lại khi số này đổi, không theo Rev</summary>
        public int TlRev { get; private set; }
        void TlTouch() { Rev++; TlRev++; }

        Rng tlRng; TlState tlRngOf;
        Rng TlR { get { if (tlRng == null || tlRngOf != TL) { tlRng = new Rng(TL.Rng); tlRngOf = TL; } return tlRng; } }
        double TlNext() { var r = TlR.Next(); TL.Rng = TlR.State; return r; }
        int TlInt(int a, int b) => a + (int)Math.Floor(TlNext() * (b - a + 1));
        T TlPick<T>(IReadOnlyList<T> a) => a[Math.Min(a.Count - 1, (int)Math.Floor(TlNext() * a.Count))];

        /* ---------------- Mở, sửa dữ liệu, nhịp ---------------- */

        /// <summary>Dựng Tiểu Thế Giới khởi đầu (mục 2.4): ví, hạt, lò cấp 1, nghề cấp 1, cấp 1, ô đất, ứng viên</summary>
        void TlInit()
        {
            int h = 0; unchecked { foreach (var ch in C.Name ?? "") h = h * 31 + ch; }
            var t = new TlState
            {
                V = STATE_V, Lvl = 1, Lt = START_LT, AutoBuy = true, AutoFeed = true, AutoGive = true, Craft = 1, Furnace = 1, NextId = 1,
                Rng = Js.ToUint32(0x71ea + (h & 0xfffff) + Math.Floor(C.Epoch / 1000) % 1e7),
                Plots = new List<TlPlot>(), Recipes = new List<string>(), Disciples = new List<TlDisciple>(), Candidates = new List<TlDisciple>(),
                Store = new JsMap<double>(), Log = new List<TlLog>(), Beasts = new List<TlBeast>(), Orders = new List<TlOrder>(), Pill = new JsMap<double>(), Made = new List<Item>(),
                Than = new JsMap<double>(), Manh = new JsMap<double>(), Slots = new List<string>(), Toa = new JsMap<double>(),
            };
            foreach (var r in RECIPES) if (r.Buy <= 0) t.Recipes.Add(r.Id);
            foreach (var d in TOA) t.Toa[d.Id] = 1;
            C.TheLuc = t; tlRng = null;
            TlFitPlots(); TlGrantPts(); StoreAdd(SeedKey(START_SEED), START_SEEDS);
            TlNewCandidates(); t.Refresh = t.Day + CANDIDATE_DAYS;
            TlNewOrder(); t.OrderNext = t.Day + ORDER_GAP; t.Weather = WEATHERS[0].Id; t.MerchantNext = t.Day + MERCHANT_FIRST;
            TlLog("the_luc", $"Lập Tiểu Thế Giới: {Js.Grp(START_LT)} nguyên khí, {START_SEEDS} hạt {Crop(START_SEED).Name}, lò cấp 1.");
            Log($"Đã mở Tiểu Thế Giới (Linh Điền, Luyện Đan, linh thú): nhận {Js.Grp(START_LT)} nguyên khí và {START_SEEDS} hạt {Crop(START_SEED).Name}.", "good");
            TlTouch();
        }

        bool tlFixed;
        /// <summary>Đưa dữ liệu sai về giá trị an toàn (mục 6): danh sách null, số âm hay không hợp lệ, mã cây, đan phương, việc lạ; ghi nhật ký</summary>
        void TlFix()
        {
            var t = TL; tlFixed = true; int bad = 0;
            double Safe(double v, double min, double max) { if (double.IsNaN(v) || double.IsInfinity(v) || v < min || v > max) { bad++; return Math.Max(min, Math.Min(max, double.IsNaN(v) || double.IsInfinity(v) ? min : v)); } return v; }
            t.Plots ??= new List<TlPlot>(); t.Recipes ??= new List<string>(); t.Disciples ??= new List<TlDisciple>(); t.Candidates ??= new List<TlDisciple>();
            t.Store ??= new JsMap<double>(); t.Log ??= new List<TlLog>(); t.Beasts ??= new List<TlBeast>(); t.Orders ??= new List<TlOrder>(); t.Pill ??= new JsMap<double>(); t.Made ??= new List<Item>();
            t.Than ??= new JsMap<double>(); t.Manh ??= new JsMap<double>(); t.Slots ??= new List<string>(); t.Toa ??= new JsMap<double>();
            // Bản 6 (Khai ngộ): mỗi cảnh đã lên trước đó cho một lượt
            if (!(t.V >= 6)) t.Rolls = RealmIdx(Safe(t.Lvl, 1, CORE_MAX));
            // Save phiên bản 1 (trước Linh thú viên, ủy thác, thời tiết): đơn ủy thác đầu có từ ngày sau, khách hư không ghé sau MERCHANT_FIRST ngày
            if (!(t.V >= 2)) { t.OrderNext = t.Day; t.MerchantNext = t.Day + MERCHANT_FIRST; }
            if (Weather(t.Weather).Id != t.Weather) { if (t.Weather != null) bad++; t.Weather = WEATHERS[0].Id; }
            t.MerchantNext = Safe(t.MerchantNext, 0, 1e9);
            if (t.Merchant != null)
            {
                if (t.Merchant.Offers == null) { t.Merchant = null; bad++; }
                else
                {
                    int n0 = t.Merchant.Offers.Count;
                    t.Merchant.Offers.RemoveAll(o => o == null || !TlOfferOk(o)); bad += n0 - t.Merchant.Offers.Count;
                    foreach (var o in t.Merchant.Offers) { o.Price = Safe(o.Price, 0, 1e9); o.N = Math.Floor(Safe(o.N, 0, 1e6)); o.Min = Math.Floor(Safe(o.Min, 0, GRADES.Length - 1)); }
                    t.Merchant.Until = Safe(t.Merchant.Until, 0, 1e9);
                }
            }
            // Bản 3 (Tiểu Thế Giới): cấp Thế Lực 1, 2, 3 thành Lõi cấp 1, 3, 5; thưởng đơn ủy thác đang treo đổi từ uy vọng sang bản nguyên
            if (!(t.V >= 3))
            {
                double old = Math.Floor(Safe(t.Lvl, 1, 3)); t.Lvl = old <= 1 ? 1 : old == 2 ? 3 : 5;
                if (t.Orders != null) foreach (var o in t.Orders) if (o != null) o.Uy *= ORDER_BN_K;
            }
            // Bản 7: chăm chỉ thay trung thành, linh dân có cấp (FixD), tự cho ăn mặc định bật
            if (!(t.V >= 7)) t.AutoFeed = true;
            // Bản 8: linh dân thành linh thú: giữ chỉ số, việc, cấp, chăm chỉ; loài lấy theo id, tên người đổi sang tên của loài một lần
            // (chủ dự án chọn 25/12/2026), báo một dòng
            if (!(t.V >= 8))
            {
                var taken = new HashSet<string>();
                foreach (var ds in new[] { t.Disciples, t.Candidates })
                    if (ds != null) foreach (var d in ds) { if (d == null) continue; d.Kind = KindOf(d.Id); d.Name = NameOf(d.Kind, d.Id, taken); taken.Add(d.Name); }
                if (t.Disciples != null && t.Disciples.Exists(d => d != null))
                {
                    const string morph = "Linh khí trên đảo dày quá, linh dân của ngươi mọc tai mọc đuôi hết cả. Ai cũng khen mát, không ai đòi đổi lại.";
                    TlLog("detu", morph); Log("Tiểu Thế Giới: " + morph, "good");
                }
            }
            // Bản 9: tòa có cấp; mọi tòa cấp 1, Đan phòng lấy theo lò cũ (lò 1, 2, 3 thành cấp 1, 4, 6), được cao hơn trần cảnh (trần chỉ chặn
            // nâng tiếp), để không ai mất tỷ lệ thành đang có
            if (!(t.V >= 9))
            {
                foreach (var d in TOA) if (!(t.Toa[d.Id] >= 1)) t.Toa[d.Id] = 1;
                double lo = double.IsNaN(t.Furnace) ? 1 : Math.Max(1, Math.Min(FURNACES.Length, Math.Floor(t.Furnace)));
                t.Toa["dan"] = Math.Max(t.Toa["dan"], FURNACE_TO_DAN[(int)lo]);
            }
            // Bản 10: công tắc linh thú tự giao đơn, mặc định bật (chủ dự án chốt 30/12/2026)
            if (!(t.V >= 10)) t.AutoGive = true;
            if (!(t.V >= STATE_V)) t.V = STATE_V;
            t.Lvl = Math.Floor(Safe(t.Lvl, 1, CORE_MAX)); t.Uy = Safe(t.Uy, 0, 1e15); t.Lt = Safe(t.Lt, 0, 1e15); t.Pts = Math.Floor(Safe(t.Pts, 0, CORE_MAX));
            t.Day = Math.Floor(Safe(t.Day, 0, 1e9)); t.Secs = Safe(t.Secs, 0, SECONDS_PER_DAY); t.Refresh = Safe(t.Refresh, 0, 1e9);
            t.Craft = Math.Floor(Safe(t.Craft, 1, CRAFT_MAX)); t.CraftExp = Safe(t.CraftExp, 0, 1e9); t.Furnace = Math.Floor(Safe(t.Furnace, 1, FURNACES.Length));
            t.NextId = Math.Max(1, Safe(t.NextId, 1, 1e12));
            foreach (var k in t.Pill.Keys()) if (PillStatName(k) == k) { t.Pill.Delete(k); bad++; } else t.Pill[k] = Safe(t.Pill[k], 0, PILL_CAP);
            // Ngộ Đạo Đan: bỏ trần tổng 30 điểm (29/12/2026); điểm cũ giữ nguyên, bộ đếm số viên của save cũ bắt đầu từ 0 [Đ]
            t.Ngo = Math.Floor(Safe(t.Ngo, 0, 1e9)); t.NgoTieu = Math.Floor(Safe(t.NgoTieu, 0, NGO_TIEU_MAX)); t.NgoDai = Math.Floor(Safe(t.NgoDai, 0, NGO_DAI_MAX)); t.NgoThien = Math.Floor(Safe(t.NgoThien, 0, 1e9));
            t.TuViDay = Safe(t.TuViDay, 0, 1e9); t.TuViN = Math.Floor(Safe(t.TuViN, 0, TUVI_DAY));
            if (t.Forge != null && (ForgeSlotName(t.Forge.Slot) == null || !(t.Forge.Tier >= 0 && t.Forge.Tier < FORGES.Length))) { t.Forge = null; bad++; }
            if (t.Forge != null) { t.Forge.Tier = Math.Floor(t.Forge.Tier); t.Forge.Days = Safe(t.Forge.Days, 0, 1e6); t.Forge.Lvl = Math.Floor(Safe(t.Forge.Lvl, 1, 1e4)); t.Forge.Q = Math.Floor(Safe(t.Forge.Q, 0, FORGES[(int)t.Forge.Tier].Q.Length - 1)); }
            foreach (var k in t.Than.Keys()) { var d = Than(k); double lv = d == null ? 0 : Math.Floor(Safe(t.Than[k], 0, THAN_MAX)); if (lv <= 0) t.Than.Delete(k); else t.Than[k] = lv; }
            foreach (var k in t.Manh.Keys()) { if (Than(k) == null) { t.Manh.Delete(k); bad++; } else t.Manh[k] = Math.Floor(Safe(t.Manh[k], 0, 1e6)); }
            var seenSlot = new HashSet<string>(); int nSlot = t.Slots.Count;
            t.Slots.RemoveAll(x => x == null || Than(x) == null || !(t.Than[x] >= 1) || !seenSlot.Add(x)); if (t.Slots.Count > THAN_SLOTS) t.Slots.RemoveRange(THAN_SLOTS, t.Slots.Count - THAN_SLOTS); bad += nSlot - t.Slots.Count;
            t.Rolls = Math.Floor(Safe(t.Rolls, 0, 1e6)); t.RollDay = Safe(t.RollDay, 0, 1e9); t.RollBuy = Math.Floor(Safe(t.RollBuy, 0, 60));
            foreach (var k in t.Toa.Keys()) { if (Toa(k) == null) { t.Toa.Delete(k); bad++; } else t.Toa[k] = Math.Floor(Safe(t.Toa[k], 1, TOA_MAX)); }
            foreach (var d in TOA) if (!(t.Toa[d.Id] >= 1)) t.Toa[d.Id] = 1;
            if (t.Build != null && (Toa(t.Build.Toa) == null || t.Toa[t.Build.Toa] >= TOA_MAX)) { t.Build = null; bad++; }
            if (t.Build != null) { t.Build.To = t.Toa[t.Build.Toa] + 1; t.Build.Days = Math.Ceiling(Safe(t.Build.Days, 0, TOA_MAX)); }
            int nMade = t.Made.Count; t.Made.RemoveAll(it => it == null || it.Slot == null); bad += nMade - t.Made.Count;
            t.Recipes.RemoveAll(r => Recipe(r) == null); foreach (var r in RECIPES) if (r.Buy <= 0 && !t.Recipes.Contains(r.Id)) t.Recipes.Add(r.Id);
            foreach (var p in t.Plots)
            {
                if (p == null) continue;
                p.Age = Safe(p.Age, 0, 1e9); p.Sick = Safe(p.Sick, 0, 1e9); p.OrderGrade = Math.Floor(Safe(p.OrderGrade, 0, GRADES.Length - 1)); p.Fert = Math.Floor(Safe(p.Fert, 0, FERT_DAYS));
                if (p.OrderCrop != null && Crop(p.OrderCrop) == null) { p.OrderCrop = null; bad++; }
                bool live = p.State == "grow" || p.State == "sick" || p.State == "ripe";
                if (live && Crop(p.Crop) == null || !live && p.State != "empty") { p.State = "empty"; p.Crop = null; p.Age = 0; p.Sick = 0; p.Stolen = false; bad++; }
                if (p.State == "empty") { p.Crop = null; p.Age = 0; p.Sick = 0; p.Stolen = false; }
            }
            t.Plots.RemoveAll(p => p == null);
            if (t.Brew != null && (Recipe(t.Brew.Recipe) == null || Fire(t.Brew.Fire) == null)) { t.Brew = null; bad++; }
            if (t.Brew != null && t.Brew.Extra != null && Good(t.Brew.Extra) == null) { t.Brew.Extra = null; bad++; }
            if (t.Brew != null) { t.Brew.Days = Safe(t.Brew.Days, 0, 1e6); t.Brew.Qual = Math.Floor(Safe(t.Brew.Qual, 0, QUALS.Length - 1)); t.Brew.Out = Safe(t.Brew.Out, 0, 1e6); t.Brew.Grade = Math.Floor(Safe(t.Brew.Grade, 0, GRADES.Length - 1)); }
            void FixD(List<TlDisciple> ds)
            {
                ds.RemoveAll(d => d == null);
                foreach (var d in ds)
                {
                    d.Name ??= "Vô danh";
                    d.Root = Safe(d.Root, 1, 100); d.Wit = Safe(d.Wit, 1, 100); d.Body = Safe(d.Body, 1, 100); d.Loyal = Safe(d.Loyal, 0, LOYAL_MAX);
                    // Hái thuốc đã gộp vào Làm ruộng (chủ dự án chốt 31/12/2026): con đang hái, sắp hái, mong được hái thì chuyển sang Làm ruộng
                    if (d.Job == JOB_HAI_OLD) { d.Job = "trong"; d.Trip = 0; }
                    if (d.NextJob == JOB_HAI_OLD) d.NextJob = d.Job == "trong" ? null : "trong";
                    if (d.Wish == "viec" && d.WishItem == JOB_HAI_OLD) d.WishItem = "trong";
                    if (Job(d.Job) == null) { d.Job = JOB_NEW; bad++; }
                    if (d.NextJob != null && Job(d.NextJob) == null) { d.NextJob = null; bad++; }
                    d.Hurt = Safe(d.Hurt, 0, 1e6); d.Trip = Safe(d.Trip, 0, MINE_DAYS); d.Paid = Safe(d.Paid, 0, WAGE_STREAK); d.GiftDay = Safe(d.GiftDay, -1, 1e9);
                    // Save phiên bản 1 chưa có tiềm năng: lấy chỉ số cao nhất cộng giữa khoảng POT_MIN..POT_MAX (không dùng bộ sinh số khi sửa)
                    double top = Math.Max(d.Root, Math.Max(d.Wit, d.Body));
                    if (!(d.Pot > 0)) d.Pot = Math.Min(100, top + (POT_MIN + POT_MAX) / 2);
                    d.Pot = Math.Max(top, Safe(d.Pot, 1, 100)); d.Exp = Safe(d.Exp, 0, 1e6);
                    d.Rest = Math.Floor(Safe(d.Rest, 0, WISH_REST)); d.WishLast = Safe(d.WishLast, 0, 1e9); d.WishDue = Safe(d.WishDue, 0, 1e9); d.WishN = Safe(d.WishN, 0, 1e6);
                    d.Lvl = Math.Floor(Safe(d.Lvl, 1, LV_MAX)); d.LvExp = Safe(d.LvExp, 0, 1e6);
                    if (Kind(d.Kind) == null) { d.Kind = KindOf(d.Id); bad++; }
                    if (d.Wish != null && !TlWishOk(d)) { d.Wish = null; d.WishItem = null; bad++; }
                }
            }
            FixD(t.Disciples); FixD(t.Candidates);
            t.Beasts.RemoveAll(b => b == null || Beast(b.Kind) == null);
            foreach (var b in t.Beasts)
            {
                b.Age = Safe(b.Age, 0, 1e9); b.Hungry = Math.Floor(Safe(b.Hungry, 0, HUNGER_LEAVE)); b.Ready = Math.Floor(Safe(b.Ready, 0, READY_MAX));
                b.Prog = Safe(b.Prog, 0, 1e6); b.DungProg = Safe(b.DungProg, 0, 1e6);
            }
            t.Trough = Math.Floor(Safe(t.Trough, 0, TROUGH_MAX)); t.Dung = Math.Floor(Safe(t.Dung, 0, DUNG_MAX)); t.OrderNext = Safe(t.OrderNext, 0, 1e9);
            int nOrd = t.Orders.Count;
            t.Orders.RemoveAll(o => o == null || o.Lines == null || o.Lines.Count == 0 || o.Lines.Exists(l => l == null || !TlLineOk(l)));
            bad += nOrd - t.Orders.Count;
            foreach (var o in t.Orders) { o.From ??= ORDER_FROM[0]; o.Lt = Safe(o.Lt, 0, 1e9); o.Uy = Safe(o.Uy, 0, 1e7); o.Due = Safe(o.Due, 0, 1e9); }
            foreach (var k in t.Store.Keys()) { var v = t.Store[k]; if (!(v > 0) || double.IsInfinity(v)) { t.Store.Delete(k); if (!(v == 0)) bad++; } else t.Store[k] = Math.Floor(v); }
            TlFitPlots(); TlGrantPts();
            if (bad > 0) TlLog("the_luc", $"Sửa {bad} chỗ dữ liệu Tiểu Thế Giới không hợp lệ về giá trị an toàn.");
        }

        /// <summary>Mỗi nhịp: mở Tiểu Thế Giới khi đạt cấp, cộng giây chơi, đủ một ngày thì xử lý trọn ngày đó</summary>
        void TlTick(double dt)
        {
            if (Testing != null) return;
            if (TL == null) { if (C.Lvl < OPEN_LVL) return; TlInit(); }
            if (!tlFixed) TlFix();
            if (Away || !(dt > 0)) return;
            TlShield(dt);
            TL.Secs += dt;
            while (TL.Secs >= SECONDS_PER_DAY) { TL.Secs -= SECONDS_PER_DAY; TlDay(); }
        }

        /* ---------------- Một ngày (mục 2.1) ---------------- */

        /// <summary>
        /// Xử lý trọn một ngày theo thứ tự bắt buộc: việc mới có hiệu lực; 1 lương, chăm chỉ, tự cho ăn (linh dân không bao giờ bỏ đi); 2 hồi
        /// phục; 3 cây lớn, sâu bệnh, trộm; 4 linh dân làm việc (người lười biếng nghỉ), lên cấp; 5 lò đan; 6 nhật ký (cắt dòng cũ), ứng viên
        /// làm mới mỗi 30 ngày; ủy thác: đơn quá hạn bỏ, linh thú Giao hàng giao đơn kho đủ hàng (sau mọi bước làm ra hàng), đơn mới
        /// </summary>
        void TlDay()
        {
            var t = TL; t.Day++;
            foreach (var d in t.Disciples) if (d.NextJob != null) { d.Job = d.NextJob; d.NextJob = null; d.Exp = 0; }
            // Chăm chỉ đầu ngày, để cuối ngày báo người vừa thành lười biếng
            var lazy0 = new List<bool>(t.Disciples.Count); foreach (var d in t.Disciples) lazy0.Add(d.Loyal <= 0);
            // 1. Lương theo thứ tự gia nhập, không trả một phần
            foreach (var d in t.Disciples)
            {
                double before = d.Loyal;
                if (t.Lt >= WAGE) { t.Lt -= WAGE; d.Paid++; if (d.Paid >= WAGE_STREAK) { d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + WAGE_UP); d.Paid = 0; } }
                else { d.Loyal = Math.Max(0, d.Loyal - WAGE_MISS); d.Paid = 0; TlLog("detu", $"Không đủ nguyên khí trả lương cho {d.Name}, chăm chỉ còn {Js.Grp(d.Loyal)}."); }
                if (before >= LOYAL_WARN && d.Loyal < LOYAL_WARN && d.Loyal > 0) TlLog("detu", $"{d.Name} bắt đầu ngáp, chăm chỉ còn {Js.Grp(d.Loyal)}.");
            }
            // Tự cho ăn: con nào dưới AUTO_FEED_AT thì ăn một món rẻ nhất trong kho
            if (t.AutoFeed) foreach (var d in t.Disciples) if (d.Loyal < AUTO_FEED_AT) TlEat(d, TlCheapFood());
            // 2. Hồi phục: đang nghỉ thì nhanh gấp đôi
            foreach (var d in t.Disciples) if (d.Hurt > 0) d.Hurt = Math.Max(0, d.Hurt - (d.Job == "nghi" ? 2 : 1));
            // 3. Cây lớn thêm một ngày theo thời tiết, sâu bệnh, trộm (canh gác: người có thể lực cao nhất). Nắng hạn: ô không có linh dân
            // trồng trọt chăm thì cây đang lớn đứng tuổi
            var wd = Weather(t.Weather);
            double guard = 0; int tended = 0;
            // Ô của từng người trồng trọt theo thứ tự vào đảo; kỹ năng Thêm 1 ô cho người đó chăm nhiều ô hơn
            var farm = new List<(TlDisciple d, int from, int n)>();
            foreach (var d in t.Disciples)
            {
                if (!TlActive(d)) continue; if (d.Job == "gac") guard = Math.Max(guard, d.Body);
                if (d.Job == "trong") { int n = FarmPlots(d); farm.Add((d, tended, n)); tended += n; }
            }
            // Canh gác: kỹ năng của bất kỳ người canh nào đang làm việc
            double theftK = TlAnyPerk("gac20") ? 0 : (TlAnyPerk("gac5") ? PERK_THEFT_K : 1) * (TlAnyPerk("gac15") ? PERK_THEFT_K : 1) * (TlAnyFit("gac") ? FIT_THEFT_K : 1);
            double pestK = TlAnyPerk("gac10") ? PERK_PEST_K : 1;
            for (int i = 0; i < t.Plots.Count; i++)
            {
                var p = t.Plots[i]; var c = Crop(p.Crop);
                double grow = p.Fert > 0 ? 2 : 1;
                if (p.State != "empty" && p.Fert > 0) p.Fert--;
                if (p.State == "grow")
                {
                    p.Age += wd.Dry && i >= tended ? 0 : grow + wd.Grow;
                    // Cây lớn nhanh: ô của người trồng có kỹ năng này có lúc lớn thêm 1 ngày
                    if (!(wd.Dry && i >= tended) && TlPerk(FarmerAt(farm, i), "trong10") && TlNext() < PERK_GROW_P) p.Age += 1;
                    if (p.Age >= c.Ripe) p.State = "ripe";
                    else if (TlNext() < PEST_P * wd.PestK * pestK * (1 - TOA_PEST * TlToaK("ruong"))) { p.State = "sick"; p.Sick = 0; TlLog("dien", $"Ô {i + 1}: {c.Name} bị sâu bệnh."); }
                }
                else if (p.State == "sick")
                {
                    p.Sick++;
                    if (p.Sick > PEST_DIE) { TlLog("dien", $"Ô {i + 1}: {c.Name} chết vì sâu bệnh không được chữa."); TlClear(p); }
                }
                else if (p.State == "ripe")
                {
                    p.Age += grow;
                    if (!p.Stolen && c.Yield > 1 && GradeOf(p.Age, c.Ripe) >= THEFT_GRADE && TlNext() < THEFT_P * wd.TheftK * (1 - guard / 100) * theftK)
                    { p.Stolen = true; TlLog("dien", $"Ô {i + 1}: trộm lẻn vào hái mất nửa {c.Name}."); }
                }
            }
            // 4. Linh dân làm việc (người đang bị thương, nghỉ phép, lười biếng thì nghỉ), luyện tay nghề, mất chăm chỉ, lên cấp; chăn nuôi chỉ
            // tính người có thể lực cao nhất; giao hàng: con đầu tiên đang làm được, giao ở bước ủy thác cuối ngày. Việc Nghỉ ngơi hồi
            // REST_DILIGENT chăm chỉ mỗi ngày, kể cả con đang bị thương hay đang lười (chủ dự án chốt 31/12/2026)
            TlDisciple herder = null, courier = null;
            foreach (var d in t.Disciples)
            {
                if (d.Job == "nghi") d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + REST_DILIGENT);
                if (d.Hurt > 0) continue;
                if (d.Rest > 0) { d.Rest--; continue; }
                if (d.Loyal <= 0) continue;
                if (d.Job == "trong") { foreach (var f in farm) if (f.d == d) { TlFarm(d, f.from, f.n); break; } }
                else if (d.Job == "nuoi" && (herder == null || d.Body > herder.Body)) herder = d;
                else if (d.Job == "khai") TlMine(d);
                else if (d.Job == "giao" && courier == null) courier = d;
                TlPractice(d);
                if (d.Job != "nghi") { d.Loyal = Math.Max(0, d.Loyal - (DILIGENT_WORK - TOA_DILIGENT * TlToaK("to"))); TlLevel(d); }
            }
            if (herder != null) TlHerd(herder);
            // 4b. Linh thú ăn ở máng, lớn, ra sản vật (kỹ năng của người chăn nuôi); đói quá lâu thì bỏ chuồng
            TlBeasts(herder);
            // 5. Lò đan
            if (t.Brew != null && --t.Brew.Days <= 0) TlBrewDone();
            // 5b. Khí Phường
            if (t.Forge != null && --t.Forge.Days <= 0) TlForgeDone();
            // 5c. Tòa đang nâng
            if (t.Build != null && --t.Build.Days <= 0) TlBuildDone();
            // 6. Ứng viên làm mới; nhật ký giữ LOG_DAYS ngày
            if (t.Day >= t.Refresh) { TlNewCandidates(); t.Refresh = t.Day + CANDIDATE_DAYS; TlLog("detu", "Tổ Linh Thú có ba luồng linh khí mới chờ hóa sinh."); }
            // Tâm nguyện linh dân: quá hạn thì thất vọng, người chưa có thì có lúc nảy tâm nguyện mới
            foreach (var d in t.Disciples)
            {
                if (d.Wish != null && t.Day > d.WishDue)
                {
                    d.Loyal = Math.Max(0, d.Loyal - WISH_EXPIRE); TlLog("detu", $"{d.Name} thất vọng vì tâm nguyện không ai đoái hoài, chăm chỉ −{Js.Grp(WISH_EXPIRE)}.");
                    d.Wish = null; d.WishItem = null; d.WishLast = t.Day;
                }
                else if (d.Wish == null && t.Day - d.WishLast >= WISH_GAP && TlNext() < WISH_P) TlNewWish(d);
            }
            for (int i = 0; i < t.Disciples.Count && i < lazy0.Count; i++)
            {
                var d = t.Disciples[i]; if (lazy0[i] || d.Loyal > 0) continue;
                TlLog("detu", $"{d.Name} lăn ra ngủ, gọi không dậy. Cho ăn hay thưởng đan là chịu làm lại.");
                Log($"Tiểu Thế Giới: linh thú {d.Name} lăn ra ngủ, không chịu làm việc. Cho ăn hay thưởng đan để nó dậy.", "bad");
            }
            // Ủy thác: đơn quá hạn thì bỏ; linh thú Giao hàng giao các đơn kho đủ hàng (sau thu hoạch, hái thuốc, nhặt sản vật, ra lò, nên hàng
            // vừa vào kho được tính); còn chỗ thì cứ ORDER_GAP ngày thêm một đơn
            for (int i = t.Orders.Count - 1; i >= 0; i--) if (t.Day > t.Orders[i].Due) { TlLog("the_luc", $"Đơn ủy thác của {t.Orders[i].From} đã quá hạn."); t.Orders.RemoveAt(i); }
            if (courier != null && t.AutoGive) TlAutoGive(courier);
            if (t.Orders.Count < TlOrderSlots() && t.Day >= t.OrderNext) { TlNewOrder(); t.OrderNext = t.Day + TlOrderGap(); }
            // Khách hư không: hết hạn thì đi, tới lượt thì ghé; thời tiết của ngày mới
            if (t.Merchant != null && t.Day >= t.Merchant.Until) { t.Merchant = null; TlLog("the_luc", "Khách hư không đã rời tiểu thế giới."); }
            if (t.Merchant == null && t.Day >= t.MerchantNext) TlNewMerchant();
            double wr = TlNext(), acc = 0; var nw = WEATHERS[WEATHERS.Length - 1];
            foreach (var x in WEATHERS) { acc += x.P; if (wr < acc) { nw = x; break; } }
            if (nw.Id != t.Weather && nw.Id != WEATHERS[0].Id) TlLog("dien", $"Trời chuyển {nw.Name.ToLowerInvariant()}: {nw.Desc.ToLowerInvariant()}.");
            t.Weather = nw.Id;
            t.Log.RemoveAll(l => l.Day <= t.Day - LOG_DAYS);
            TlTouch();
        }

        /// <summary>
        /// Làm ruộng (chủ dự án chốt 31/12/2026, thay Trồng trọt và Hái thuốc): với từng ô mình chăm, bắt sâu, thu hoạch cây chín từ bậc ô đặt,
        /// gieo ô trống bằng hạt có trong kho (hạt theo lệnh của ô nếu kho còn, không thì loại hạt kho có nhiều nhất, TlSeedFor), không bao giờ
        /// tự mua; bón Linh Phì theo lệnh của ô. Kho hết sạch hạt và các ô mình chăm đều trống thì từ ngày sau về Nghỉ ngơi
        /// </summary>
        void TlFarm(TlDisciple d, int from, int n0)
        {
            var t = TL; bool busy = false;
            for (int i = from; i < Math.Min(t.Plots.Count, from + n0); i++)
            {
                var p = t.Plots[i];
                if (p.State == "sick") { p.State = "grow"; p.Sick = 0; TlLog("dien", $"Ô {i + 1}: {d.Name} bắt sâu."); }
                if (p.State == "ripe")
                {
                    var c = Crop(p.Crop);
                    if (GradeOf(p.Age, c.Ripe) >= p.OrderGrade)
                    {
                        int g = GradeOf(p.Age, c.Ripe), n = TlReap(p, d.Root * FARM_BONUS_K / 100 + TlOut(d) + TOA_FARM_OUT * TlToaK("ruong"), TlPerk(d, "trong20") ? 1 : 0);
                        TlLog("dien", $"Ô {i + 1}: {d.Name} thu {n} {c.Name} ({GRADES[g].Name}).");
                    }
                }
                if (p.State == "empty")
                {
                    var c = TlSeedFor(p);
                    if (c != null && TlSowAt(p, c, false)) TlLog("dien", $"Ô {i + 1}: {d.Name} gieo {c.Name}.");
                }
                if (p.OrderFert && p.State == "grow" && p.Fert <= 0 && StoreTake(GoodKey(FERT), 1)) { p.Fert = FERT_DAYS; TlLog("dien", $"Ô {i + 1}: {d.Name} bón Linh Phì."); }
                if (p.State != "empty") busy = true;
            }
            if (!busy && d.NextJob == null && TlSeedFor(null) == null)
            {
                d.NextJob = JOB_NEW;
                TlLog("detu", $"Kho hết hạt giống, {d.Name} về Nghỉ ngơi từ ngày mai. Mua hạt ở Kho rồi giao lại việc Làm ruộng.");
            }
        }
        /// <summary>
        /// Hạt Làm ruộng gieo vào ô p, chỉ lấy hạt có trong kho: hạt theo lệnh của ô nếu kho còn, không thì loại kho có nhiều nhất (bằng nhau thì
        /// theo thứ tự cây); p null là hỏi kho còn hạt nào không. Null khi kho hết hạt
        /// </summary>
        TlCropDef TlSeedFor(TlPlot p)
        {
            var t = TL;
            if (p?.OrderCrop != null) { var oc = Crop(p.OrderCrop); if (oc != null && t.Store[SeedKey(oc.Id)] >= 1) return oc; }
            TlCropDef best = null; double most = 0;
            foreach (var c in CROPS) { double n = t.Store[SeedKey(c.Id)]; if (n >= 1 && n > most) { best = c; most = n; } }
            return best;
        }

        /// <summary>Chăn nuôi: đổ đầy máng từ kho, nhặt sản vật (mỗi con có cơ hội thêm 1 theo thể lực) và Linh Phì về kho</summary>
        void TlHerd(TlDisciple d)
        {
            var t = TL; if (t.Beasts.Count == 0) return;
            double fed = TlFill(), got = TlGather(d.Body * HERD_BONUS_K / 100 + TlOut(d) + (TlPerk(d, "nuoi10") ? PERK_GATHER_P : 0) + TOA_GATHER * TlToaK("suc"));
            if (fed > 0 || got > 0) TlLog("nuoi", $"{d.Name}" + (fed > 0 ? $" đổ {Js.Grp(fed)} khẩu phần vào máng" : "") + (fed > 0 && got > 0 ? "," : "") + (got > 0 ? $" nhặt {Js.Grp(got)} sản vật" : "") + ".");
            if (t.Trough < TlEatPerDay()) TlLog("nuoi", $"Kho hết {Crop(FOOD).Name}, máng ăn sắp cạn.");
        }

        /// <summary>Khẩu phần cả Linh thú viên ăn trong một ngày</summary>
        public double TlEatPerDay() { double n = 0; if (TL != null) foreach (var b in TL.Beasts) n += Beast(b.Kind).Eat; return n; }

        /// <summary>Đổ máng từ kho (Thanh Linh Thảo bậc thấp trước) tới đầy; trả số khẩu phần đã đổ</summary>
        double TlFill()
        {
            var t = TL; double moved = 0;
            for (int g = 0; g < GRADES.Length && t.Trough < TROUGH_MAX; g++)
            {
                double take = Math.Min(TROUGH_MAX - t.Trough, t.Store[HerbKey(FOOD, g)]);
                if (take > 0) { StoreTake(HerbKey(FOOD, g), take); t.Trough += take; moved += take; }
            }
            return moved;
        }

        /// <summary>Nhặt mọi sản vật và Linh Phì về kho; extraP là cơ hội thêm 1 sản vật mỗi con; trả số món đã nhặt</summary>
        double TlGather(double extraP)
        {
            var t = TL; double n = 0;
            foreach (var b in t.Beasts)
            {
                if (b.Ready <= 0) continue;
                double k = b.Ready + (extraP > 0 && TlNext() < extraP ? 1 : 0);
                StoreAdd(GoodKey(Beast(b.Kind).Good), k); n += k; b.Ready = 0;
            }
            if (t.Dung > 0) { StoreAdd(GoodKey(FERT), t.Dung); n += t.Dung; t.Dung = 0; }
            return n;
        }

        /// <summary>
        /// Linh thú ăn theo thứ tự vào chuồng: đủ khẩu phần thì no, lớn thêm, trưởng thành rồi thì tích tới sản vật, Linh Phì; thiếu thì đói.
        /// herder là người chăn nuôi hôm nay (null là không có): kỹ năng Tiết kiệm khẩu phần, Nhiều da lông, Thú mau lớn
        /// </summary>
        void TlBeasts(TlDisciple herder)
        {
            var t = TL; bool save = TlPerk(herder, "nuoi5"), hides = TlPerk(herder, "nuoi15"), fast = TlPerk(herder, "nuoi20");
            foreach (var b in t.Beasts)
            {
                var bd = Beast(b.Kind);
                bool free = save && TlNext() < PERK_FREE_EAT_P;
                if (!free && t.Trough < bd.Eat) { b.Hungry++; if (b.Hungry == 1) TlLog("nuoi", $"{bd.Name} đói vì máng ăn đã cạn."); continue; }
                if (!free) t.Trough -= bd.Eat;
                b.Hungry = 0; b.Age++;
                if (fast && b.Age < bd.Grow) b.Age++;
                if (b.Age == bd.Grow) TlLog("nuoi", $"{bd.Name} đã trưởng thành.");
                if (b.Age <= bd.Grow) continue;
                if (b.Ready < READY_MAX && ++b.Prog >= bd.Every) { b.Prog = 0; b.Ready++; if (bd.Hide != null && TlNext() < (HIDE_P + TOA_HIDE * TlToaK("suc")) * (hides ? PERK_HIDE_K : 1)) StoreAdd(GoodKey(bd.Hide), 1); }
                if (++b.DungProg >= bd.Dung) { b.DungProg = 0; if (t.Dung < DUNG_MAX) t.Dung++; }
            }
            for (int i = t.Beasts.Count - 1; i >= 0; i--)
            {
                var b = t.Beasts[i]; if (b.Hungry <= HUNGER_LEAVE) continue;
                var bd = Beast(b.Kind); t.Beasts.RemoveAt(i);
                TlLog("nuoi", $"{bd.Name} đói {HUNGER_LEAVE + 1} ngày liền, đã bỏ chuồng."); Log($"Tiểu Thế Giới: một con {bd.Name} đói quá, bỏ chuồng đi mất.", "bad");
            }
        }

        /// <summary>Tay nghề: một ngày làm việc cộng 1 điểm luyện vào chỉ số của việc (phụ luyện chỉ khi lò đang luyện); đủ điểm thì chỉ số +1, tới tiềm năng thì dừng</summary>
        void TlPractice(TlDisciple d)
        {
            var st = JobStat(d.Job); if (st == null || st == "wit" && TL.Brew == null) return;
            double v = TlStat(d, st); if (v >= d.Pot) return;
            if (++d.Exp < PracticeNeed(v)) return;
            d.Exp = 0; TlSetStat(d, st, v + 1);
            TlLog("detu", $"{d.Name} lên tay nghề: {StatName(st)} {Js.Grp(v + 1)}" + (v + 1 >= d.Pot ? " (đã chạm tiềm năng)." : "."));
        }
        public static double TlStat(TlDisciple d, string st) => st == "root" ? d.Root : st == "wit" ? d.Wit : st == "body" ? d.Body : 0;
        static void TlSetStat(TlDisciple d, string st, double v) { v = Math.Min(100, v); if (st == "root") d.Root = v; else if (st == "wit") d.Wit = v; else if (st == "body") d.Body = v; }

        /// <summary>Linh dân đang làm việc được: không bị thương, không nghỉ phép, không lười biếng (chăm chỉ còn trên 0)</summary>
        static bool TlActive(TlDisciple d) => d.Hurt <= 0 && d.Rest <= 0 && d.Loyal > 0;

        /// <summary>Một ngày làm việc: +1 kinh nghiệm; đủ LvNeed thì lên cấp (tối đa LV_MAX)</summary>
        void TlLevel(TlDisciple d)
        {
            if (d.Lvl >= LV_MAX) return;
            // Làm việc hợp loài: kinh nghiệm nhân FIT_EXP; phần dư giữ sang cấp sau
            d.LvExp += (TlFit(d) ? FIT_EXP : 1) * (1 + TOA_EXP * TlToaK("to")); if (d.LvExp < LvNeed(d.Lvl)) return;
            d.LvExp -= LvNeed(d.Lvl); d.Lvl++; if (d.Lvl >= LV_MAX) d.LvExp = 0;
            TlLog("detu", $"{d.Name} lên cấp {Js.Grp(d.Lvl)}" + (d.Lvl >= LV_MAX ? " (tối đa)." : "."));
            Log($"Tiểu Thế Giới: linh thú {d.Name} lên cấp {Js.Grp(d.Lvl)}.", "good");
            // Mốc 5, 10, 15, 20: kỹ năng vừa mở của việc đang làm
            foreach (var p in PERKS) if (p.Job == d.Job && p.Lvl == d.Lvl) { string m = $"{d.Name} học được {p.Name}: {p.Desc.ToLowerInvariant()}."; TlLog("detu", m); Log("Tiểu Thế Giới: " + m, "good"); }
        }

        /// <summary>Linh thú đang làm đúng việc hợp với loài (TheLuc.TlKindDef.Job)</summary>
        public static bool TlFit(TlDisciple d) => d != null && Kind(d.Kind)?.Job == d.Job;
        /// <summary>Có linh thú đang làm việc được mà làm việc hợp loài ở việc job</summary>
        bool TlAnyFit(string job) { if (TL == null) return false; foreach (var d in TL.Disciples) if (d.Job == job && TlActive(d) && TlFit(d)) return true; return false; }
        /// <summary>Phần cộng cơ hội ra thêm 1 của một linh thú: theo cấp, cộng FIT_OUT khi làm việc hợp loài</summary>
        static double TlOut(TlDisciple d) => LvBonus(d.Lvl) + (TlFit(d) ? FIT_OUT : 0);
        /// <summary>Linh dân có kỹ năng bị động id: đang làm đúng việc của kỹ năng và đủ cấp (d null thì không)</summary>
        public static bool TlPerk(TlDisciple d, string id) { var p = Perk(id); return d != null && p != null && d.Job == p.Job && d.Lvl >= p.Lvl; }
        /// <summary>Có linh dân đang làm việc được (không bị thương, nghỉ phép, lười biếng) mang kỹ năng id</summary>
        bool TlAnyPerk(string id) { if (TL == null) return false; foreach (var d in TL.Disciples) if (TlActive(d) && TlPerk(d, id)) return true; return false; }
        /// <summary>Số ô một người trồng trọt chăm: FARM_PLOTS, thêm 1 ở mỗi kỹ năng Thêm 1 ô</summary>
        static int FarmPlots(TlDisciple d) => FARM_PLOTS + (TlPerk(d, "trong5") ? 1 : 0) + (TlPerk(d, "trong15") ? 1 : 0);
        /// <summary>Người trồng trọt chăm ô i hôm nay; null nếu ô không ai chăm</summary>
        static TlDisciple FarmerAt(List<(TlDisciple d, int from, int n)> farm, int i) { foreach (var f in farm) if (i >= f.from && i < f.from + f.n) return f.d; return null; }
        /// <summary>Linh thú trồng trọt đang chăm ô thứ i, chia ô như lúc qua ngày (kể cả kỹ năng Thêm 1 ô); null nếu ô không ai chăm</summary>
        public TlDisciple TlFarmerOf(int i)
        {
            if (TL == null) return null; int from = 0;
            foreach (var d in TL.Disciples) { if (!TlActive(d) || d.Job != "trong") continue; int n = FarmPlots(d); if (i >= from && i < from + n) return d; from += n; }
            return null;
        }

        /// <summary>Món ăn giá bán thấp nhất đang có trong kho (cây bậc thấp trước); null là kho hết đồ ăn</summary>
        string TlCheapFood()
        {
            string best = null; double bp = double.MaxValue;
            foreach (var f in FEED)
            {
                if (f.Good) { string k = GoodKey(f.Id); if (TL.Store[k] >= 1 && SellPrice(k) < bp) { bp = SellPrice(k); best = k; } continue; }
                for (int g = 0; g < GRADES.Length; g++) { string k = HerbKey(f.Id, g); if (TL.Store[k] >= 1 && SellPrice(k) < bp) { bp = SellPrice(k); best = k; } }
            }
            return best;
        }

        /// <summary>Ăn một món key trong kho: trừ kho, cộng chăm chỉ theo FeedVal (tối đa LOYAL_MAX); false nếu không ăn được</summary>
        bool TlEat(TlDisciple d, string key)
        {
            double v = FeedVal(key); if (!(v > 0) || TL.Store[key] < 1 || d.Loyal >= LOYAL_MAX) return false;
            StoreTake(key, 1); d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + v); return true;
        }

        /// <summary>Tâm nguyện hợp lệ: đan phương có thật, việc có thật, số tiền dương</summary>
        static bool TlWishOk(TlDisciple d) => d.Wish switch
        {
            "dan" => Recipe(d.WishItem) != null, "tien" => d.WishN > 0, "nghi" => true, "viec" => Job(d.WishItem) != null, _ => false,
        };

        /// <summary>Nảy một tâm nguyện: xin một viên đan đã học, xin tiền tiêu vặt, xin nghỉ phép (người đang làm việc), xin làm việc khác</summary>
        void TlNewWish(TlDisciple d)
        {
            var t = TL; var kinds = new List<string> { "dan", "tien", "viec" }; if (d.Job != "nghi") kinds.Add("nghi");
            d.Wish = TlPick(kinds); d.WishDue = t.Day + WISH_DAYS; d.WishLast = t.Day; d.WishItem = null; d.WishN = 0;
            if (d.Wish == "dan") d.WishItem = TlPick(t.Recipes);
            else if (d.Wish == "tien") d.WishN = TlInt(WISH_COIN_MIN, WISH_COIN_MAX);
            // Chưa xin làm Giao hàng (việc thêm 30/12/2026): tâm nguyện giữ như trước khi có việc này, chờ chủ dự án chốt
            else if (d.Wish == "viec") { var js = new List<string>(); foreach (var j in JOBS) if (j.Id != d.Job && j.Id != "nghi" && j.Id != "giao") js.Add(j.Id); d.WishItem = TlPick(js); }
            TlLog("detu", $"{d.Name} có tâm nguyện: {TlWishText(d)}.");
        }

        /// <summary>Lời tâm nguyện: "muốn được thưởng một viên Tụ Linh Đan", "xin 20 nguyên khí tiêu vặt", "xin nghỉ phép 3 ngày", "muốn được làm Chăn nuôi"</summary>
        public static string TlWishText(TlDisciple d) => d.Wish switch
        {
            "dan" => $"muốn được thưởng một viên {Recipe(d.WishItem)?.Name}",
            "tien" => $"xin {Js.Grp(d.WishN)} nguyên khí tiêu vặt",
            "nghi" => $"xin nghỉ phép {WISH_REST} ngày",
            "viec" => $"muốn được làm {Job(d.WishItem)?.Name.ToLowerInvariant()}",
            _ => "",
        };

        /// <summary>Dòng ủy thác hợp lệ: loại, mã món, bậc tối thiểu, số lượng dương</summary>
        static bool TlLineOk(TlOrderLine l)
        {
            if (!(l.N >= 1) || !(l.Min >= 0)) return false;
            return l.Kind == "herb" ? Crop(l.Item) != null && l.Min < GRADES.Length : l.Kind == "pill" ? Recipe(l.Item) != null && l.Min < QUALS.Length : l.Kind == "sv" && Good(l.Item) != null;
        }

        /// <summary>Loại hàng ủy thác này Tiểu Thế Giới làm ra được lúc này chưa (cây đã mở theo cấp Lõi, Trúc Cơ Quả từ cấp 3, đan phương đã học, đang nuôi linh thú cho sản vật đó)</summary>
        bool TlOrderable(TlOrderKind k)
        {
            var t = TL;
            if (k.Kind == "herb") return Crop(k.Item).MinLvl <= t.Lvl && (k.Item != "truc_co_qua" || t.Lvl >= 3);
            if (k.Kind == "pill") return t.Recipes.Contains(k.Item);
            foreach (var b in t.Beasts) if (Beast(b.Kind).Good == k.Item) return true;
            return false;
        }

        /// <summary>Thêm một đơn ủy thác: 1 tới 3 dòng hàng khác nhau trong số làm ra được, thưởng theo giá bán gốc, hạn 6 tới 12 ngày</summary>
        void TlNewOrder()
        {
            var t = TL; var pool = new List<TlOrderKind>(); foreach (var k in ORDER_KINDS) if (TlOrderable(k)) pool.Add(k);
            if (pool.Count == 0) return;
            double roll = TlNext(); int lines = 1; while (lines < ORDER_LINES_P.Length && roll >= ORDER_LINES_P[lines - 1]) lines++;
            var o = new TlOrder { Id = t.NextId++, From = TlPick(ORDER_FROM), Lines = new List<TlOrderLine>() };
            double value = 0;
            for (int i = 0; i < lines && pool.Count > 0; i++)
            {
                var k = TlPick(pool); pool.Remove(k);
                int min = k.MaxMin > 0 && TlNext() < 0.4 ? TlInt(1, k.MaxMin) : 0, n = TlInt(k.NMin, k.NMax);
                o.Lines.Add(new TlOrderLine { Kind = k.Kind, Item = k.Item, Min = min, N = n });
                value += SellPrice(OrderKey(k.Kind, k.Item, min)) * n;
            }
            o.Lt = Math.Ceiling(value * (ORDER_PAY_MIN + TlNext() * (ORDER_PAY_MAX - ORDER_PAY_MIN)));
            o.Uy = ORDER_BN_K * Math.Min(ORDER_UY_MAX, 1 + Math.Floor(value / ORDER_UY_DIV));
            o.Due = t.Day + TlInt(ORDER_DUE_MIN, ORDER_DUE_MAX) + (TlAnyPerk("giao5") ? PERK_DUE_ADD : 0);
            t.Orders.Add(o); TlLog("the_luc", $"Có đơn ủy thác mới của {o.From}.");
        }

        /// <summary>Món khách hư không hợp lệ: loại, mã món đúng bảng</summary>
        static bool TlOfferOk(TlOffer o)
        {
            if (o.Kind == "seed") return Crop(o.Item) != null;
            if (o.Kind == "beast") return Beast(o.Item) != null;
            if (o.Kind == "recipe") return Recipe(o.Item) != null;
            return o.Kind == "buy" && (Crop(o.Item) != null || Recipe(o.Item) != null);
        }

        /// <summary>Khách hư không bày món này được không: đan phương chưa học và đã mở theo cấp Lõi (Trúc Cơ Đan từ cấp 3), hạt và thu mua cây đã mở, còn chỗ nuôi linh thú, thu mua đan đã học</summary>
        bool TlOfferable(TlOfferKind k)
        {
            var t = TL;
            if (k.Kind == "recipe") return !t.Recipes.Contains(k.Item) && Recipe(k.Item).MinLvl <= t.Lvl && (k.Item != "truc_co_dan" || t.Lvl >= 3);
            if (k.Kind == "seed" || k.Kind == "buy" && Crop(k.Item) != null) return Crop(k.Item).MinLvl <= t.Lvl;
            if (k.Kind == "beast") return t.Beasts.Count < Realm(t.Lvl).Beasts;
            if (k.Kind == "buy" && Recipe(k.Item) != null) return t.Recipes.Contains(k.Item);
            return true;
        }

        /// <summary>Khách hư không ghé: bày tới MERCHANT_OFFERS món khác nhau trong số có ích, ở MERCHANT_STAY ngày</summary>
        void TlNewMerchant()
        {
            var t = TL; var pool = new List<TlOfferKind>(); foreach (var k in OFFER_KINDS) if (TlOfferable(k)) pool.Add(k);
            var m = new TlMerchant { Until = t.Day + MERCHANT_STAY, Offers = new List<TlOffer>() };
            for (int i = 0; i < MERCHANT_OFFERS && pool.Count > 0; i++)
            {
                var k = TlPick(pool); pool.RemoveAll(x => x.Kind == k.Kind && x.Item == k.Item);
                double price = k.Kind == "seed" ? Math.Ceiling(Crop(k.Item).Seed * k.PriceK) : k.Kind == "beast" ? Math.Ceiling(Beast(k.Item).Price * k.PriceK)
                    : k.Kind == "recipe" ? Math.Ceiling(Recipe(k.Item).Buy * k.PriceK) : Math.Floor(SellPrice(Crop(k.Item) != null ? HerbKey(k.Item, k.Min) : PillKey(k.Item, k.Min)) * k.PriceK);
                m.Offers.Add(new TlOffer { Kind = k.Kind, Item = k.Item, Min = k.Min, Price = price, N = TlInt(k.NMin, k.NMax) });
            }
            t.Merchant = m; t.MerchantNext = m.Until + TlInt(MERCHANT_GAP_MIN, MERCHANT_GAP_MAX);
            TlLog("the_luc", $"Khách hư không ghé tiểu thế giới, ở {MERCHANT_STAY} ngày."); Log("Tiểu Thế Giới: khách hư không ghé tiểu thế giới.", "good");
        }

        /// <summary>Tên món của khách hư không: "Hạt Trúc Cơ Quả", "Bạch Lộc non", "Đan phương Tụ Linh Đan", "Thu mua Tụ Linh Hoa từ Lâu Năm"</summary>
        public static string TlOfferName(TlOffer o)
        {
            if (o.Kind == "seed") return "Hạt " + Crop(o.Item).Name;
            if (o.Kind == "beast") return Beast(o.Item).Name + " non";
            if (o.Kind == "recipe") return "Đan phương " + Recipe(o.Item).Name;
            return "Thu mua " + OrderItemName(Crop(o.Item) != null ? "herb" : "pill", o.Item, (int)o.Min);
        }

        /// <summary>Dòng ủy thác tương ứng món thu mua (để đếm, lấy hàng như giao ủy thác)</summary>
        static TlOrderLine TlOfferLine(TlOffer o) => new TlOrderLine { Kind = Crop(o.Item) != null ? "herb" : "pill", Item = o.Item, Min = o.Min, N = 1 };

        /// <summary>Số hàng trong kho đủ tiêu chuẩn của một dòng ủy thác (mọi bậc, phẩm từ mức tối thiểu)</summary>
        public double TlLineHave(TlOrderLine l)
        {
            if (TL == null) return 0;
            if (l.Kind == "sv") return TL.Store[GoodKey(l.Item)];
            int top = l.Kind == "herb" ? GRADES.Length : QUALS.Length; double n = 0;
            for (int q = (int)l.Min; q < top; q++) n += TL.Store[OrderKey(l.Kind, l.Item, q)];
            return n;
        }

        /// <summary>Mẻ đan xong: thành thì đan vào kho, cộng bản nguyên; thất bại mất nguyên liệu, nửa kinh nghiệm; nghề lên cấp nếu đủ</summary>
        void TlBrewDone()
        {
            var t = TL; var b = t.Brew; var r = Recipe(b.Recipe); t.Brew = null;
            if (b.Ok)
            {
                // Thêm 1 viên: người phụ luyện có kỹ năng này lúc mẻ thành
                if (TlAnyPerk("phu20") && TlNext() < PERK_PILL_P) b.Out++;
                int q = (int)b.Qual; StoreAdd(PillKey(r.Id, q), b.Out);
                double uy = UY_BREW + (q == 2 ? UY_THUONG : q >= 3 ? UY_CUC : 0); t.Uy += uy; t.CraftExp += EXP_PER_TIER * r.Tier;
                TlLog("dan", $"Mẻ {r.Name} thành: {Js.Grp(b.Out)} viên {QUALS[q].Name}, bản nguyên +{Js.Grp(uy)}.");
                Log($"Lò đan: mẻ {r.Name} đã thành, {Js.Grp(b.Out)} viên {QUALS[q].Name}.", "good");
            }
            else
            {
                t.CraftExp += EXP_PER_TIER * r.Tier * EXP_FAIL_K;
                TlLog("dan", $"Mẻ {r.Name} thất bại, mất nguyên liệu.");
                Log($"Lò đan: mẻ {r.Name} thất bại.", "bad");
            }
            while (t.Craft < CRAFT_MAX && t.CraftExp >= EXP_NEED * t.Craft) { t.CraftExp -= EXP_NEED * t.Craft; t.Craft++; TlLog("dan", $"Nghề luyện đan lên cấp {Js.Grp(t.Craft)}."); }
        }

        /// <summary>Khai khoáng: mỗi MINE_DAYS ngày một chuyến; có lúc bị thương như hái thuốc; loại khoáng thấp hơn một bậc dễ ra gấp đôi</summary>
        void TlMine(TlDisciple d)
        {
            if (++d.Trip < (TlPerk(d, "khai10") ? PERK_MINE_DAYS : MINE_DAYS)) return;
            d.Trip = 0;
            if (TlNext() < Math.Max(INJURE_MIN, INJURE_BASE - d.Body / INJURE_DIV) / 100 * (TlPerk(d, "khai5") ? PERK_HURT_K : 1) * (1 - TOA_MINE_HURT * TlToaK("mo")))
            { d.Hurt = INJURE_DAYS; TlLog("detu", $"{d.Name} bị thương khi khai khoáng, nghỉ {INJURE_DAYS} ngày."); return; }
            int k = 0; foreach (var o in ORES) if (o.MinLvl <= TL.Lvl) k++;
            if (k == 0) return;
            double tot = Math.Pow(2, k) - 1, roll = TlNext() * tot; int pick = k - 1;
            for (int i = 0; i < k; i++) { roll -= Math.Pow(2, k - 1 - i); if (roll < 0) { pick = i; break; } }
            int n = TlInt(MINE_MIN, MINE_MAX) + (int)Math.Floor(d.Body / MINE_DIV) + (TlNext() < TlOut(d) + TOA_MINE_OUT * TlToaK("mo") ? 1 : 0) + (TlPerk(d, "khai15") ? 1 : 0); var od = ORES[pick];
            StoreAdd(OreKey(od.Id), n);
            // Khoáng quý: có lúc kèm 1 khoáng loại cao nhất đã mở
            var top = ORES[k - 1]; bool rare = TlPerk(d, "khai20") && TlNext() < PERK_ORE_P; if (rare) StoreAdd(OreKey(top.Id), 1);
            TlLog("detu", $"{d.Name} đào được {n} {od.Name}" + (rare ? $" và 1 {top.Name}." : "."));
        }

        /// <summary>Lượt chế xong: thành thì sinh món (cấp, phẩm đã định), vào túi nếu còn chỗ, không thì giữ ở Khí Phường; hỏng thì mất nguyên liệu</summary>
        void TlForgeDone()
        {
            var t = TL; var f = t.Forge; t.Forge = null; string what = ForgeSlotName(f.Slot);
            if (!f.Ok) { TlLog("khi", $"Chế {what} thất bại. {FORGE_FAIL}"); Log($"Khí Phường: chế {what} thất bại. {FORGE_FAIL}", "bad"); return; }
            var it = NewItem(new Rng(Math.Floor(TlNext() * 1e9)), C.NextId++, C.Sect, f.Lvl, f.Q, f.Slot);
            double uy = FORGE_UY * (f.Q + 1); t.Uy += uy;
            string nm = Items.ItemName(it) + " (" + Items.Q_NAME[(int)it.Q] + ")";
            if (Chars.BagFree(C) > 0) { C.Bag.Add(it); TlLog("khi", $"Chế thành {nm}, đã vào túi, bản nguyên +{Js.Grp(uy)}."); }
            else { t.Made.Add(it); TlLog("khi", $"Chế thành {nm}, túi đầy nên để ở Khí Phường, bản nguyên +{Js.Grp(uy)}."); }
            Log($"Khí Phường: chế thành {nm}. {FORGE_OK}", "good"); Rev++;
        }

        /* ---------------- Trợ giúp ---------------- */

        void TlLog(string kind, string text) => TL.Log.Add(new TlLog { Day = TL.Day, Kind = kind, Text = text });
        void StoreAdd(string key, double n) { if (n > 0) TL.Store[key] = TL.Store[key] + n; }
        bool StoreTake(string key, double n)
        {
            var s = TL.Store; if (!(n > 0) || s[key] < n) return false;
            s[key] = s[key] - n; if (s[key] <= 0) s.Delete(key); return true;
        }
        /// <summary>Số lượng một khóa trong kho Tiểu Thế Giới</summary>
        public double TlCount(string key) => TL == null ? 0 : TL.Store[key];
        /// <summary>Tổng một loại cây trong kho, mọi bậc</summary>
        double TlHerbAll(string crop) { double n = 0; for (int g = 0; g < GRADES.Length; g++) n += TL.Store[HerbKey(crop, g)]; return n; }

        static void TlClear(TlPlot p) { p.State = "empty"; p.Crop = null; p.Age = 0; p.Sick = 0; p.Stolen = false; }
        /// <summary>Thu một ô chín vào kho theo bậc tuổi; extraP là cơ hội thêm 1 sản lượng, plus là phần thêm chắc chắn; trả số dược liệu</summary>
        int TlReap(TlPlot p, double extraP, int plus = 0)
        {
            var c = Crop(p.Crop); int g = GradeOf(p.Age, c.Ripe), n = (p.Stolen ? AfterTheft(c.Yield) : c.Yield) + plus;
            if (extraP > 0 && TlNext() < extraP) n++;
            StoreAdd(HerbKey(c.Id, g), n); TlClear(p); return n;
        }
        /// <summary>Gieo một ô trống: lấy hạt trong kho, hết hạt thì mua bằng nguyên khí nếu được phép mua</summary>
        bool TlSowAt(TlPlot p, TlCropDef c, bool buy)
        {
            if (!StoreTake(SeedKey(c.Id), 1)) { if (!buy || TL.Lt < c.Seed) return false; TL.Lt -= c.Seed; }
            TlClear(p); p.State = "grow"; p.Crop = c.Id; return true;
        }
        /// <summary>Đủ số ô đất theo cảnh của Lõi (ô cũ giữ nguyên)</summary>
        void TlFitPlots() { var t = TL; int need = Realm(t.Lvl).Plots; while (t.Plots.Count < need) t.Plots.Add(new TlPlot { Id = t.NextId++, State = "empty" }); }

        /// <summary>Cộng cho nhân vật phần điểm tiềm năng Lõi còn thiếu (mỗi cấp Lõi 1 điểm, kể cả cấp đầu): lúc mở, nạp save cũ, lên cấp Lõi</summary>
        void TlGrantPts()
        {
            var t = TL; if (t == null || Testing != null) return;
            double give = Math.Floor(t.Lvl) - t.Pts; if (give <= 0) return;
            t.Pts += give; C.AttrPts += give;
        }

        /// <summary>Điểm tiềm năng Lõi và Ngộ Đạo Đan đã cộng cho nhân vật (tẩy điểm, trùng sinh, bái sư đặt lại tiềm năng thì cộng lại phần này)</summary>
        public double TlAttrBonus() => TL == null ? 0 : TL.Pts + TL.Ngo;
        /// <summary>Dòng số viên đã dùng của Ngộ Đạo Đan trên thẻ món (id là khóa đan trong túi); không phải Ngộ Đạo Đan thì null</summary>
        public string NgoUsedLine(string id)
        {
            var (r, _) = BagSplit(id); var rd = r == null ? null : Recipe(r); if (rd?.Use != "pts") return null;
            double cap = NgoCap(rd.Id), n = NgoUsed(TL, rd.Id);
            return cap > 0 ? $"Đã dùng {Js.Grp(n)}/{Js.Grp(cap)} viên {rd.Name}." : $"Đã dùng {Js.Grp(n)} viên {rd.Name}, không giới hạn.";
        }
        void TlNewCandidates()
        {
            var t = TL; t.Candidates = new List<TlDisciple>();
            int lo = StatMin(t.Lvl), hi = StatMax(t.Lvl);
            var taken = new HashSet<string>(); foreach (var x in t.Disciples) taken.Add(x.Name);
            for (int i = 0; i < CANDIDATES; i++)
            {
                // Loài, tên rút theo id (TheLuc.KindOf, NameOf); vẫn rút ba lần như giới tính, họ, tên cũ để chuỗi ngẫu nhiên của chỉ số không lệch
                bool f = TlNext() < 0.5; TlNext(); TlNext();
                double id = t.NextId++; string kind = KindOf(id), name = NameOf(kind, id, taken); taken.Add(name);
                t.Candidates.Add(new TlDisciple
                {
                    Id = id, Female = f, Kind = kind, Name = name,
                    Root = TlInt(lo, hi), Wit = TlInt(lo, hi), Body = TlInt(lo, hi), Loyal = LOYAL_START, Lvl = 1,
                    Job = JOB_NEW, GiftDay = -1,
                });
                var d = t.Candidates[i]; d.Pot = Math.Min(100, Math.Max(d.Root, Math.Max(d.Wit, d.Body)) + TlInt(POT_MIN, POT_MAX));
            }
        }
        TlPlot TlPlotOf(double id) { if (TL == null) return null; foreach (var p in TL.Plots) if (p.Id == id) return p; return null; }
        TlDisciple TlDisc(double id) { if (TL == null) return null; foreach (var d in TL.Disciples) if (d.Id == id) return d; return null; }

        /// <summary>
        /// Có việc cần người chơi ở Tiểu Thế Giới (chấm đỏ trên nút HUD): ô chín, ô sâu bệnh, lò trống mà đủ nguyên liệu Hồi Khí Đan, linh dân sắp
        /// lười biếng hay chăm chỉ thấp, linh thú đói hay đầy sản vật, máng không đủ cho ngày mai, đơn ủy thác giao được
        /// </summary>
        public bool TlAttention()
        {
            var t = TL; if (t == null) return false;
            foreach (var p in t.Plots) if (p.State == "ripe" || p.State == "sick") return true;
            foreach (var d in t.Disciples) if (d.Loyal < LOYAL_WARN || d.Wish != null) return true;
            foreach (var b in t.Beasts) if (b.Hungry > 0 || b.Ready >= READY_MAX) return true;
            if (t.Beasts.Count > 0 && t.Trough < TlEatPerDay()) return true;
            foreach (var o in t.Orders) if (TlOrderWhy(o.Id) == null) return true;
            return t.Brew == null && t.Store[HerbKey("thanh_linh_thao", 0)] >= Recipe("hoi_khi_dan").Main.N;
        }

        /* ---------------- Lệnh Linh Điền ---------------- */

        /// <summary>Lý do chung không dùng được Tiểu Thế Giới; null là dùng được</summary>
        public string TlWhy() => TL != null ? null : $"Tiểu Thế Giới mở từ cấp {Js.Grp(OPEN_LVL)}.";
        /// <summary>Lý do cây, đan phương chưa mở: cần Lõi tới cấp minLvl (tên cảnh, tầng)</summary>
        static string TlLockWhy(string name, double minLvl) => $"{name} mở khi Lõi tới {CoreName(minLvl)}.";

        /// <summary>Gieo một ô trống: dùng hạt trong kho, hết hạt thì mua bằng nguyên khí. Ô chưa có lệnh gieo lại thì nhận luôn loại cây này</summary>
        public string TlSow(double plot, string crop)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); var c = Crop(crop); if (p == null || c == null) return "Không có ô đất hay loại cây này.";
            if (p.State != "empty") return "Ô đất này đang có cây.";
            if (c.MinLvl > TL.Lvl) return TlLockWhy(c.Name, c.MinLvl);
            if (TL.Store[SeedKey(c.Id)] < 1 && TL.Lt < c.Seed) return $"Hết hạt {c.Name}, mua cần {Js.Grp(c.Seed)} nguyên khí.";
            TlSowAt(p, c, true); p.OrderCrop ??= c.Id; TlTouch(); return null;
        }

        /// <summary>Chữa một ô sâu bệnh (miễn phí, một lần bấm)</summary>
        public string TlCure(double plot)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); if (p == null || p.State != "sick") return "Ô này không bị sâu bệnh.";
            p.State = "grow"; p.Sick = 0; TlTouch(); return null;
        }

        /// <summary>Thu hoạch một ô chín; force là nhổ bỏ cây chưa chín (không nhận được gì). Trả lý do không làm được, null là đã làm</summary>
        public string TlHarvest(double plot, bool force = false)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); if (p == null || p.State == "empty") return "Ô này trống.";
            if (p.State != "ripe") { if (!force) return "Cây chưa chín. Nhổ bỏ thì không nhận được gì."; TlClear(p); TlTouch(); return null; }
            var c = Crop(p.Crop); int g = GradeOf(p.Age, c.Ripe), n = TlReap(p, TOA_FARM_OUT * TlToaK("ruong"));
            TlLog("dien", $"Thu {n} {c.Name} ({GRADES[g].Name})."); TlTouch(); NdAdd(NangDong.LINH_DIEN); return null;
        }

        /// <summary>Thu mọi ô chín; trả số ô đã thu</summary>
        public int TlHarvestAll()
        {
            if (TL == null) return 0; int n = 0;
            foreach (var p in TL.Plots) if (p.State == "ripe" && TlHarvest(p.Id) == null) n++;
            return n;
        }

        /// <summary>Lệnh của ô cho linh dân trồng trọt: loại cây gieo lại (null là không gieo), bậc thu hoạch 0..3</summary>
        public string TlSetOrder(double plot, string crop, int grade)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); if (p == null) return "Không có ô đất này.";
            if (crop != null && Crop(crop) == null) return "Không có loại cây này.";
            if (crop != null && Crop(crop).MinLvl > TL.Lvl) return TlLockWhy(Crop(crop).Name, Crop(crop).MinLvl);
            p.OrderCrop = crop; p.OrderGrade = Math.Max(0, Math.Min(GRADES.Length - 1, grade)); TlTouch(); return null;
        }

        /// <summary>Công tắc cho linh dân tự mua hạt khi hết</summary>
        public void TlSetAutoBuy(bool on) { if (TL == null || TL.AutoBuy == on) return; TL.AutoBuy = on; TlTouch(); }
        /// <summary>Bật, tắt tự cho linh dân ăn khi chăm chỉ dưới AUTO_FEED_AT</summary>
        public void TlSetAutoFeed(bool on) { if (TL == null || TL.AutoFeed == on) return; TL.AutoFeed = on; TlTouch(); }
        /// <summary>Bật, tắt linh thú tự giao đơn ủy thác (TlState.AutoGive)</summary>
        public void TlSetAutoGive(bool on) { if (TL == null || TL.AutoGive == on) return; TL.AutoGive = on; TlTouch(); }

        /// <summary>Bón Linh Phì cho ô đang lớn hay đã chín: FERT_DAYS ngày tới cây tăng 2 ngày tuổi mỗi ngày; ô còn phì thì chưa bón thêm được</summary>
        public string TlFertilize(double plot)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); if (p == null || p.State == "empty") return "Ô trống, gieo hạt rồi mới bón.";
            if (p.State == "sick") return "Cây đang sâu bệnh, chữa trước đã.";
            if (p.Fert > 0) return $"Ô này còn phì {Js.Grp(p.Fert)} ngày.";
            if (!StoreTake(GoodKey(FERT), 1)) return "Kho hết Linh Phì: nuôi linh súc rồi nhặt ở Linh súc viên.";
            p.Fert = FERT_DAYS; TlTouch(); return null;
        }

        /// <summary>Lệnh cho linh dân trồng trọt tự bón Linh Phì ô đang lớn (lấy trong kho)</summary>
        public string TlSetOrderFert(double plot, bool on)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); if (p == null) return "Không có ô đất này.";
            p.OrderFert = on; TlTouch(); return null;
        }

        /// <summary>Mua n hạt vào kho</summary>
        public string TlBuySeed(string crop, int n)
        {
            var w = TlWhy(); if (w != null) return w;
            var c = Crop(crop); if (c == null || n < 1) return "Không có loại hạt này.";
            if (c.MinLvl > TL.Lvl) return TlLockWhy(c.Name, c.MinLvl);
            if (TL.Lt < c.Seed * n) return $"Cần {Js.Grp(c.Seed * n)} nguyên khí.";
            TL.Lt -= c.Seed * n; StoreAdd(SeedKey(c.Id), n); TlTouch(); return null;
        }

        /* ---------------- Lệnh Luyện Đan ---------------- */

        /// <summary>Thưởng phụ luyện: ngộ tính ÷ 20 (làm tròn xuống) của người phụ luyện giỏi nhất đang làm việc, cộng kỹ năng Phụ lò +2%, +3%</summary>
        public double TlHelpBonus()
        {
            if (TL == null) return 0; double best = 0;
            foreach (var d in TL.Disciples) if (d.Job == "phu" && TlActive(d)) best = Math.Max(best, Math.Floor(d.Wit / HELP_DIV));
            return best + (TlAnyPerk("phu5") ? PERK_HELP_5 : 0) + (TlAnyPerk("phu15") ? PERK_HELP_15 : 0) + (TlAnyFit("phu") ? FIT_HELP : 0);
        }

        /// <summary>Tỷ lệ thành công (%) và xác suất từng phẩm (Hạ, Trung, Thượng, Cực) của một mẻ nếu khai lò lúc này</summary>
        public (double rate, double[] quals) TlOdds(string recipe, int grade, string fire, string extra = null)
        {
            var r = Recipe(recipe); var f = Fire(fire); var q = new double[QUALS.Length]; var ex = Good(extra);
            if (TL == null || r == null || f == null || grade < 0 || grade >= GRADES.Length) return (0, q);
            double rate = Math.Max(RATE_MIN, Math.Min(RATE_MAX, RATE_BASE + RATE_PER_LVL * (TL.Craft - r.Tier) + f.Rate + TOA_BREW * TlToaK("dan") + TlHelpBonus() + (ex?.Rate ?? 0)));
            double bas = QUAL_PER_LVL * TL.Craft + f.Pts + GRADES[grade].QualPts + (ex?.Pts ?? 0);
            for (int i = 1; i <= QUAL_ROLL; i++) q[TlQualCap(r, QualOf(i + bas))] += 1.0 / QUAL_ROLL;
            // Ngộ Đạo Đan: thành khi mẻ đạt Cực phẩm rồi qua thêm Rare; ra luôn ở phẩm Cực
            if (r.Rare > 0) { rate = q[QUALS.Length - 1] * r.Rare * 100; for (int i = 0; i < q.Length; i++) q[i] = i == q.Length - 1 ? 1 : 0; }
            return (rate, q);
        }

        /// <summary>Phẩm cao nhất mẻ đan này ra được lúc này: Tu Vi Đan chỉ ra Cực phẩm khi Lõi từ CucLvl, phẩm cao hơn thì hạ về Thượng</summary>
        int TlQualCap(TlRecipeDef r, int q) => r.CucLvl > 0 && TL.Lvl < r.CucLvl ? Math.Min(q, QUALS.Length - 2) : q;

        /// <summary>Lý do chưa khai lò được mẻ này; null là được</summary>
        public string TlBrewWhy(string recipe, int grade, string fire, string extra = null)
        {
            var w = TlWhy(); if (w != null) return w;
            var r = Recipe(recipe); if (r == null) return "Không có đan phương này.";
            if (TL.Brew != null) return "Lò đang luyện một mẻ khác.";
            if (r.MinLvl > TL.Lvl) return TlLockWhy(r.Name, r.MinLvl);
            if (!TL.Recipes.Contains(r.Id)) return $"Chưa học đan phương {r.Name}.";
            if (TL.Craft < r.Tier) return $"Cần nghề luyện đan cấp {r.Tier}.";
            if (Fire(fire) == null) return "Chọn hỏa hầu.";
            if (grade < 0 || grade >= GRADES.Length) return "Chọn bậc chủ dược.";
            var mc = Crop(r.Main.Crop);
            if (TL.Store[HerbKey(mc.Id, grade)] < r.Main.N) return $"Thiếu {r.Main.N} {mc.Name} bậc {GRADES[grade].Name}.";
            foreach (var o in r.Others) { var oc = Crop(o.Crop); if (TlHerbAll(oc.Id) < o.N) return $"Thiếu {o.N} {oc.Name}."; }
            if (extra != null)
            {
                var ex = Good(extra); if (ex == null || ex.Rate <= 0 && ex.Pts <= 0) return "Món này không làm dẫn dược được.";
                if (TL.Store[GoodKey(ex.Id)] < 1) return $"Kho hết {ex.Name} làm dẫn dược.";
            }
            return null;
        }

        /// <summary>
        /// Khai lò: lấy nguyên liệu (chủ dược đúng bậc đã chọn, nguyên liệu phụ bậc thấp nhất trước), quyết định luôn kết quả và phẩm (mục 2.2),
        /// lò bận tới khi đủ số ngày
        /// </summary>
        public string TlBrewStart(string recipe, int grade, string fire, string extra = null)
        {
            var why = TlBrewWhy(recipe, grade, fire, extra); if (why != null) return why;
            var r = Recipe(recipe); var f = Fire(fire); var ex = Good(extra);
            StoreTake(HerbKey(r.Main.Crop, grade), r.Main.N);
            foreach (var o in r.Others)
            {
                int left = o.N;
                for (int g = 0; g < GRADES.Length && left > 0; g++) { int take = (int)Math.Min(left, TL.Store[HerbKey(o.Crop, g)]); if (take > 0) { StoreTake(HerbKey(o.Crop, g), take); left -= take; } }
            }
            var (rate, _) = TlOdds(recipe, grade, fire, extra);
            if (ex != null) StoreTake(GoodKey(ex.Id), 1);
            bool ok = TlNext() * 100 < rate;
            double pts = Math.Floor(TlNext() * QUAL_ROLL) + 1 + QUAL_PER_LVL * TL.Craft + f.Pts + GRADES[grade].QualPts + (ex?.Pts ?? 0);
            int qual = TlQualCap(r, QualOf(pts));
            if (r.Rare > 0) { ok = qual == QUALS.Length - 1 && TlNext() < r.Rare; qual = QUALS.Length - 1; }
            // Mẻ ngắn 1 ngày: có người phụ luyện mang kỹ năng này lúc khai lò
            int days = Math.Max(1, r.Days - (TlAnyPerk("phu10") ? 1 : 0));
            TL.Brew = new TlBrew { Recipe = r.Id, Fire = f.Id, Extra = ex?.Id, Days = days, Ok = ok, Qual = qual, Out = r.Out, Grade = grade };
            TlLog("dan", $"Khai lò {r.Name}, {f.Name}, chủ dược {GRADES[grade].Name}" + (ex != null ? $", dẫn dược {ex.Name}" : "") + $": {days} ngày."); TlTouch();
            return null;
        }

        /// <summary>Hủy mẻ đang luyện: mất nguyên liệu, không có kinh nghiệm</summary>
        public string TlBrewCancel()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Brew == null) return "Lò đang trống.";
            TlLog("dan", $"Hủy mẻ {Recipe(TL.Brew.Recipe).Name}, mất nguyên liệu."); TL.Brew = null; TlTouch(); return null;
        }

        /// <summary>Mua đan phương</summary>
        public string TlBuyRecipe(string recipe)
        {
            var w = TlWhy(); if (w != null) return w;
            var r = Recipe(recipe); if (r == null) return "Không có đan phương này.";
            if (TL.Recipes.Contains(r.Id)) return "Đã học đan phương này.";
            if (r.MinLvl > TL.Lvl) return TlLockWhy(r.Name, r.MinLvl);
            if (TL.Lt < r.Buy) return $"Cần {Js.Grp(r.Buy)} nguyên khí.";
            TL.Lt -= r.Buy; TL.Recipes.Add(r.Id); TlLog("dan", $"Học đan phương {r.Name}."); TlTouch(); return null;
        }

        /// <summary>Nâng lò: từ bản 9 lò gộp vào cấp Đan phòng (tieu-the-gioi.md mục 11), lệnh này bắt đầu nâng Đan phòng như TlToaUp("dan")</summary>
        public string TlUpgradeFurnace() => TlToaUp("dan");

        /// <summary>Giao diện nối tu vi, đột phá (the-luc.md mục 4.5, mục 0): game chưa có cảnh giới nên để trống, đan chưa có công dụng này</summary>
        public void TlAddCultivation(double tuVi) { }
        public void TlBreakthroughBonus(double pct) { }

        /* ---------------- Lệnh Tiểu Thế Giới, linh dân ---------------- */

        /* ---------------- Lõi thế giới ---------------- */

        /// <summary>Số đang có của một dòng vật phẩm mốc: tinh thiết, linh thạch khóa, món hàng (cả phần khóa), trang bị đủ phẩm chất và cấp trong túi</summary>
        public double TlMileHave(TlMile m)
        {
            switch (m.Kind)
            {
                case "iron": return C.Iron;
                case "lsk": return C.LsK;
                case "mat": return C.Mats[Shops.MatKey(m.Id, false)] + C.Mats[Shops.MatKey(m.Id, true)];
                case "gear": { double n = 0; foreach (var it in C.Bag) if (it != null && it.Q >= m.Q && it.Lvl >= m.MinLvl) n++; return n; }
            }
            return 0;
        }

        /// <summary>Tên một dòng vật phẩm mốc: "3.000 tinh thiết", "1 Nữ Oa Tinh Thạch", "1 trang bị Hiếm cấp từ 30"</summary>
        public static string TlMileName(TlMile m) => m.Kind switch
        {
            "iron" => $"{Js.Grp(m.N)} tinh thiết",
            "lsk" => $"{Js.Grp(m.N)} linh thạch khóa",
            "mat" => $"{Js.Num(m.N)} {ItemLooks.Goods(m.Id)?.Name ?? m.Id}",
            "gear" => $"{Js.Grp(m.N)} trang bị {Items.Q_NAME[Math.Min(Items.Q_NAME.Length - 1, m.Q)]}" + (m.MinLvl > 0 ? $" cấp từ {Js.Grp(m.MinLvl)}" : ""),
            _ => "",
        };

        /// <summary>Vật phẩm mốc để Lõi lên cấp kế (rỗng nếu cấp kế không phải đầu cảnh mới)</summary>
        public TlMile[] TlCoreMile() => TL != null && CoreMile(TL.Lvl) ? REALMS[RealmIdx(TL.Lvl + 1)].Mile : new TlMile[0];

        /// <summary>Lý do Lõi chưa lên cấp được; null là được</summary>
        public string TlCoreUpWhy(List<double> gear = null)
        {
            var w = TlWhy(); if (w != null) return w;
            if (gear != null) foreach (var id in gear) if (C.Bag.Find(x => x != null && x.Id == id) == null) return "Món chọn làm vật phẩm mốc không còn trong túi.";
            double n = TL.Lvl; if (n >= CORE_MAX) return "Lõi thế giới đã tới cấp cao nhất.";
            if (TL.Uy < CoreBn(n)) return $"Cần {Js.Grp(CoreBn(n))} bản nguyên (đang có {Js.Grp(Math.Floor(TL.Uy))}).";
            if (TL.Lt < CoreNk(n)) return $"Cần {Js.Grp(CoreNk(n))} nguyên khí.";
            foreach (var m in TlCoreMile()) if (TlMileHave(m) < m.N) return $"Lên {REALMS[RealmIdx(n + 1)].Name} cần {TlMileName(m)} (đang có {Js.Grp(TlMileHave(m))}).";
            return null;
        }

        /// <summary>
        /// Lõi lên một cấp: trừ bản nguyên, nguyên khí; lên cảnh mới thì luyện hóa vật phẩm mốc (món khóa trước; trang bị: món chọn trong gear
        /// trước, rồi giá trị thấp nhất) và được 1 lượt Khai ngộ; mở thêm ô ruộng theo cảnh; nhân vật nhận 1 điểm tiềm năng
        /// </summary>
        public string TlCoreUp(List<double> gear = null)
        {
            var why = TlCoreUpWhy(gear); if (why != null) return why;
            var t = TL; double n = t.Lvl; bool realm = CoreMile(n);
            foreach (var m in TlCoreMile())
            {
                if (m.Kind == "iron") C.Iron -= m.N;
                else if (m.Kind == "lsk") C.LsK -= m.N;
                else if (m.Kind == "mat")
                {
                    double left = m.N;
                    foreach (var locked in new[] { true, false }) { var k = Shops.MatKey(m.Id, locked); double take = Math.Min(left, C.Mats[k]); if (take > 0) { C.Mats[k] = C.Mats[k] - take; left -= take; } }
                }
                else if (m.Kind == "gear")
                {
                    // Món người chơi chọn (đủ phẩm, cấp) dùng trước; thiếu thì lấy món giá trị thấp nhất
                    var pick = C.Bag.FindAll(it => it != null && it.Q >= m.Q && it.Lvl >= m.MinLvl);
                    pick.Sort((a, b) => (gear != null && gear.Contains(b.Id) ? 1 : 0).CompareTo(gear != null && gear.Contains(a.Id) ? 1 : 0) * 1000 + RefineValue(a).CompareTo(RefineValue(b)));
                    for (int i = 0; i < m.N && i < pick.Count; i++) C.Bag.Remove(pick[i]);
                }
            }
            t.Uy -= CoreBn(n); t.Lt -= CoreNk(n); t.Lvl = n + 1; TlFitPlots(); TlGrantPts();
            string name = CoreName(t.Lvl);
            TlLog("the_luc", realm ? $"Lõi thế giới đột phá {Realm(t.Lvl).Name}: {Realm(t.Lvl).Plots} ô ruộng, {Realm(t.Lvl).Beasts} chỗ nuôi, {Realm(t.Lvl).Disciples} linh thú." : $"Lõi thế giới lên {name}.");
            if (realm) { t.Rolls++; TlLog("the_luc", "Lên cảnh mới: +1 lượt Khai ngộ."); }
            Log(realm ? $"Tiểu Thế Giới đột phá cảnh {Realm(t.Lvl).Name}! Nhận 1 điểm tiềm năng, 1 lượt Khai ngộ." : $"Lõi thế giới lên {name}, nhận 1 điểm tiềm năng.", "good");
            Refresh(); TlTouch(); return null;
        }

        /// <summary>Lý do chưa luyện hóa được trang bị này; null là được</summary>
        public string TlRefineWhy(double itemId)
        {
            var w = TlWhy(); if (w != null) return w;
            var it = C.Bag.Find(x => x != null && x.Id == itemId); if (it == null) return "Món này không còn trong túi (đồ đang mặc thì tháo ra trước).";
            return null;
        }

        /// <summary>Luyện hóa một trang bị trong túi vào Lõi: mất món, nhận bản nguyên theo cấp, phẩm chất, cường hóa; Cực phẩm, Thần binh thêm nguyên khí (RefineNk)</summary>
        public string TlRefine(double itemId)
        {
            var why = TlRefineWhy(itemId); if (why != null) return why;
            var it = C.Bag.Find(x => x != null && x.Id == itemId); double bn = RefineValue(it), nk = RefineNk(it);
            C.Bag.Remove(it); TL.Uy += bn; TL.Lt += nk;
            TlLog("kho", $"Luyện hóa {Items.ItemName(it)}, bản nguyên +{Js.Grp(bn)}" + (nk > 0 ? $", nguyên khí +{Js.Grp(nk)}." : "."));
            if (it.Q >= 4) { TL.Rolls++; TlLog("the_luc", "Luyện hóa Thần binh: +1 lượt Khai ngộ."); }
            Rev++; TlTouch(); return null;
        }

        /// <summary>Luyện hóa mọi trang bị trong túi từ phẩm chất 0 tới maxQ; trả (số món, bản nguyên nhận)</summary>
        public (int n, double bn) TlRefineBag(int maxQ)
        {
            if (TL == null) return (0, 0);
            int n = 0; double bn = 0, nk = 0;
            for (int i = C.Bag.Count - 1; i >= 0; i--)
            {
                var it = C.Bag[i]; if (it == null || it.Q > maxQ) continue;
                bn += RefineValue(it); nk += RefineNk(it); C.Bag.RemoveAt(i); n++;
            }
            if (n > 0) { TL.Uy += bn; TL.Lt += nk; TlLog("kho", $"Luyện hóa {n} trang bị, bản nguyên +{Js.Grp(bn)}" + (nk > 0 ? $", nguyên khí +{Js.Grp(nk)}." : ".")); Rev++; TlTouch(); }
            return (n, bn);
        }

        /// <summary>Bản nguyên nhận được khi luyện hóa một món trong kho (dược liệu, đan, sản vật): nửa giá bán; hạt không luyện hóa được</summary>
        public static double TlRefineStoreValue(string key) => Math.Floor(SellPrice(key) * REFINE_STORE_K);

        /// <summary>Luyện hóa n món trong kho tiểu thế giới vào Lõi</summary>
        public string TlRefineStore(string key, double n)
        {
            var w = TlWhy(); if (w != null) return w;
            double v = TlRefineStoreValue(key); if (v <= 0) return "Món này không luyện hóa được.";
            if (!(n >= 1) || TL.Store[key] < n) return "Kho không đủ số lượng.";
            double bn = TlRefineStoreGain(key, n);
            StoreTake(key, n); TL.Uy += bn; TlLog("kho", $"Luyện hóa {Js.Grp(n)} {ItemName(key)}, bản nguyên +{Js.Grp(bn)}."); TlTouch(); return null;
        }

        /// <summary>Hóa sinh một linh dân đang chờ ở Linh dân cư (làm ở đâu cũng được): trả phí nguyên khí, +bản nguyên, vào làm việc mặc định</summary>
        public string TlRecruit(double candidate)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TL.Candidates.Find(x => x.Id == candidate); if (d == null) return "Luồng linh khí này đã tan về thức hải.";
            var lv = Realm(TL.Lvl); if (TL.Disciples.Count >= lv.Disciples) return $"Tổ ở cảnh {lv.Name} chỉ đủ chỗ nằm cho {lv.Disciples} linh thú.";
            double fee = RecruitFee(d.Root, d.Wit, d.Body); if (TL.Lt < fee) return $"Cần {Js.Grp(fee)} nguyên khí.";
            TL.Lt -= fee; TL.Candidates.Remove(d); TL.Disciples.Add(d); TL.Uy += UY_RECRUIT;
            TlLog("detu", $"Hóa sinh {d.Name}, bản nguyên +{Js.Grp(UY_RECRUIT)}."); TlTouch(); return null;
        }

        /// <summary>Lý do chưa hóa sinh lượt mới được (null là được): ra ba linh dân chờ mới, tốn RerollFee nguyên khí</summary>
        public string TlRerollWhy()
        {
            var w = TlWhy(); if (w != null) return w;
            double fee = RerollFee(TL.Lvl); return TL.Lt < fee ? $"Cần {Js.Grp(fee)} nguyên khí." : null;
        }

        /// <summary>Hóa sinh lượt mới: bỏ những người đang chờ, ra CANDIDATES người khác; ngày tự ra lượt mới giữ nguyên</summary>
        public string TlReroll()
        {
            var w = TlRerollWhy(); if (w != null) return w;
            double fee = RerollFee(TL.Lvl); TL.Lt -= fee; TlNewCandidates();
            TlLog("detu", $"Hóa sinh lượt mới, tốn {Js.Grp(fee)} nguyên khí."); TlTouch(); return null;
        }

        /// <summary>Cho linh dân rời đi (không mất gì; ô đất giữ nguyên)</summary>
        public string TlDismiss(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có linh thú này.";
            TL.Disciples.Remove(d); TlLog("detu", $"Cho {d.Name} rời Tiểu Thế Giới."); TlTouch(); return null;
        }

        /// <summary>Giao việc: có hiệu lực từ ngày sau</summary>
        public string TlSetJob(double id, string job)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có linh thú này."; if (Job(job) == null) return "Không có việc này.";
            if (job == "khai" && TL.Lvl < MINE_LVL) return TlLockWhy("Mỏ linh khoáng", MINE_LVL);
            d.NextJob = job == d.Job ? null : job; TlTouch(); return null;
        }

        /// <summary>Lý do chưa đáp ứng được tâm nguyện của linh dân này; null là được</summary>
        public string TlWishWhy(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có linh thú này."; if (d.Wish == null) return $"{d.Name} không có tâm nguyện nào.";
            if (d.Wish == "dan") { for (int q = 0; q < QUALS.Length; q++) if (TL.Store[PillKey(d.WishItem, q)] >= 1) return null; return $"Kho không có {Recipe(d.WishItem).Name}."; }
            if (d.Wish == "tien" && TL.Lt < d.WishN) return $"Cần {Js.Grp(d.WishN)} nguyên khí.";
            return null;
        }

        /// <summary>Đáp ứng tâm nguyện: đưa viên đan phẩm thấp nhất, đưa tiền, cho nghỉ phép, đổi việc (từ ngày sau); chăm chỉ +WISH_LOYAL</summary>
        public string TlWishDo(double id)
        {
            var why = TlWishWhy(id); if (why != null) return why;
            var d = TlDisc(id); string text = TlWishText(d);
            if (d.Wish == "dan") { for (int q = 0; q < QUALS.Length; q++) if (StoreTake(PillKey(d.WishItem, q), 1)) break; }
            else if (d.Wish == "tien") TL.Lt -= d.WishN;
            else if (d.Wish == "nghi") d.Rest = WISH_REST;
            else if (d.Wish == "viec") d.NextJob = d.WishItem == d.Job ? null : d.WishItem;
            d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + WISH_LOYAL); d.Wish = null; d.WishItem = null; d.WishLast = TL.Day;
            TlLog("detu", $"Toại nguyện {d.Name} ({text}), chăm chỉ +{Js.Grp(WISH_LOYAL)}."); TlTouch(); return null;
        }

        /// <summary>Từ chối tâm nguyện: chăm chỉ −WISH_DECLINE</summary>
        public string TlWishDecline(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null || d.Wish == null) return "Không có tâm nguyện nào.";
            d.Loyal = Math.Max(0, d.Loyal - WISH_DECLINE); d.Wish = null; d.WishItem = null; d.WishLast = TL.Day;
            TlLog("detu", $"Từ chối tâm nguyện của {d.Name}, chăm chỉ −{Js.Grp(WISH_DECLINE)}."); TlTouch(); return null;
        }

        /// <summary>Lý do chưa cho linh dân này ăn món key trong kho được; null là được</summary>
        public string TlFeedWhy(double id, string key)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có linh thú này.";
            if (!(FeedVal(key) > 0)) return "Món này không ăn được.";
            if (TL.Store[key] < 1) return "Kho không còn món này.";
            if (d.Loyal >= LOYAL_MAX) return $"{d.Name} no căng rồi, chăm chỉ đã đầy.";
            return null;
        }

        /// <summary>Cho linh dân ăn một món trong kho: chăm chỉ cộng theo món (FeedVal), tối đa LOYAL_MAX; người đang lười biếng làm việc lại từ ngày sau</summary>
        public string TlFeed(double id, string key)
        {
            var why = TlFeedWhy(id, key); if (why != null) return why;
            var d = TlDisc(id); bool lazy = d.Loyal <= 0; TlEat(d, key);
            TlLog("detu", $"Cho {d.Name} ăn {ItemName(key)}, chăm chỉ +{Js.Grp(FeedVal(key))}" + (lazy ? ", hết lười rồi." : ".")); TlTouch(); return null;
        }

        /// <summary>Lý do chưa thưởng đan cho linh dân này được; null là được</summary>
        public string TlGiftWhy(double id, string key)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có linh thú này.";
            var (rid, q) = Split(key); var r = Recipe(rid); if (r == null || q < 0) return "Chỉ thưởng được đan.";
            if (TL.Store[key] < 1) return "Kho không còn đan này.";
            if (d.GiftDay >= 0 && TL.Day - d.GiftDay < GIFT_DAYS) return $"{d.Name} vừa được thưởng, {Js.Grp(GIFT_DAYS - (TL.Day - d.GiftDay))} ngày nữa mới thưởng tiếp.";
            return null;
        }

        /// <summary>Thưởng một viên đan trong kho cho linh dân: cộng chăm chỉ theo loại đan, tối đa 100</summary>
        public string TlGift(double id, string key)
        {
            var why = TlGiftWhy(id, key); if (why != null) return why;
            var d = TlDisc(id); var (rid, q) = Split(key); var r = Recipe(rid);
            StoreTake(key, 1); d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + r.Gift); d.GiftDay = TL.Day;
            string more = TlGiftMore(d, rid, q, true);
            TlLog("detu", $"Thưởng {d.Name} một viên {r.Name}, chăm chỉ +{Js.Grp(r.Gift)}{more}."); TlTouch(); return null;
        }

        /// <summary>
        /// Phần thêm của đan thưởng ngoài chăm chỉ: Tụ Linh Đan cộng chỉ số của việc đang làm (Thượng phẩm trở lên gấp đôi, không vượt tiềm
        /// năng), Trúc Cơ Đan cộng tiềm năng; apply false thì chỉ trả dòng mô tả cho giao diện
        /// </summary>
        public string TlGiftMore(TlDisciple d, string recipe, int q, bool apply)
        {
            if (recipe == "tu_linh_dan")
            {
                var st = JobStat(d.Job) ?? "body"; double v = TlStat(d, st), add = Math.Max(0, Math.Min(GIFT_STAT * (q >= 2 ? 2 : 1), d.Pot - v));
                if (apply && add > 0) TlSetStat(d, st, v + add);
                return add > 0 ? $", {StatName(st)} +{Js.Grp(add)}" : $", {StatName(st)} đã chạm tiềm năng";
            }
            if (recipe == "truc_co_dan")
            {
                double add = Math.Max(0, Math.Min(GIFT_POT, 100 - d.Pot)); if (apply) d.Pot += add;
                return add > 0 ? $", tiềm năng +{Js.Grp(add)}" : ", tiềm năng đã tối đa";
            }
            return "";
        }

        /* ---------------- Linh thú viên ---------------- */

        /// <summary>Lý do chưa mua được con non loại này; null là được</summary>
        public string TlBuyBeastWhy(string kind)
        {
            var w = TlWhy(); if (w != null) return w;
            var b = Beast(kind); if (b == null) return "Không có loại linh súc này.";
            var lv = Realm(TL.Lvl); if (TL.Beasts.Count >= lv.Beasts) return $"Cảnh {lv.Name} chỉ nuôi được {lv.Beasts} con.";
            if (TL.Lt < b.Price) return $"Cần {Js.Grp(b.Price)} nguyên khí.";
            return null;
        }

        /// <summary>Mua một con non vào Linh thú viên</summary>
        public string TlBuyBeast(string kind)
        {
            var why = TlBuyBeastWhy(kind); if (why != null) return why;
            var b = Beast(kind); TL.Lt -= b.Price; TL.Beasts.Add(new TlBeast { Id = TL.NextId++, Kind = b.Id });
            TlLog("nuoi", $"Mua một con {b.Name} non."); TlTouch(); return null;
        }

        /// <summary>Đổ máng ăn từ kho tới đầy</summary>
        public string TlFillTrough()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Trough >= TROUGH_MAX) return "Máng ăn đang đầy.";
            double n = TlFill(); if (n <= 0) return $"Kho hết {Crop(FOOD).Name} để đổ máng.";
            TlTouch(); return null;
        }

        /// <summary>Nhặt mọi sản vật và Linh Phì về kho</summary>
        public string TlCollect()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TlGather(TOA_GATHER * TlToaK("suc")) <= 0) return "Chưa có gì để nhặt.";
            TlTouch(); return null;
        }

        /// <summary>Giá bán một linh thú cho lái buôn (con non 0, chỉ thả đi)</summary>
        public double TlBeastPrice(TlBeast b) { var bd = Beast(b?.Kind); return bd == null || b.Age < bd.Grow ? 0 : Math.Floor(bd.Price * BEAST_SELL_K); }

        /// <summary>Bán linh thú trưởng thành (nửa giá con non) hay thả con non đi; sản vật chưa nhặt của con đó mất theo</summary>
        public string TlSellBeast(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var b = TL.Beasts.Find(x => x.Id == id); if (b == null) return "Không có con này.";
            double price = TlBeastPrice(b); TL.Beasts.Remove(b); TL.Lt += price;
            TlLog("nuoi", price > 0 ? $"Bán một con {Beast(b.Kind).Name}, được {Js.Grp(price)} nguyên khí." : $"Thả một con {Beast(b.Kind).Name} non đi."); TlTouch(); return null;
        }

        /* ---------------- Ủy thác ---------------- */

        /// <summary>Lý do chưa giao được đơn này; null là được</summary>
        public string TlOrderWhy(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var o = TL.Orders.Find(x => x.Id == id); if (o == null) return "Đơn này không còn.";
            return TlOrderLack(o);
        }

        /// <summary>
        /// Dòng hàng đầu tiên kho chưa đủ của đơn o ("Thiếu …: có x/y."); null là kho đủ cả đơn. Không xét điều kiện của người chơi, dùng
        /// chung cho giao tay và linh thú giao; by là linh thú giao (null là giao tay): có kỹ năng giao20 thì món đòi từ PERK_SHORT_MIN trở
        /// lên thiếu PERK_SHORT vẫn đủ
        /// </summary>
        string TlOrderLack(TlOrder o, TlDisciple by = null)
        {
            double sh = TlPerk(by, "giao20") ? PERK_SHORT : 0;
            foreach (var l in o.Lines)
                if (TlLineHave(l) < l.N - (l.N >= PERK_SHORT_MIN ? sh : 0)) return $"Thiếu {OrderItemName(l.Kind, l.Item, (int)l.Min)}: có {Js.Grp(TlLineHave(l))}/{Js.Grp(l.N)}.";
            return null;
        }

        /// <summary>Số ngày chờ đơn ủy thác mới: ORDER_GAP, có linh thú Giao hàng đang làm việc mang kỹ năng giao15 thì PERK_ORDER_GAP</summary>
        double TlOrderGap() => TlAnyPerk("giao15") ? PERK_ORDER_GAP : ORDER_GAP;

        /// <summary>
        /// Phần lõi của việc giao đơn o (người gọi đã xét TlOrderLack với cùng by): lấy hàng đủ tiêu chuẩn từ bậc, phẩm thấp nhất được nhận
        /// (thiếu theo giao20 thì lấy hết số đang có), nhận nguyên khí và bản nguyên (theo cấp Bến), đơn mới chờ đủ TlOrderGap ngày; trả bản
        /// nguyên, lt là nguyên khí đã nhận. by là linh thú giao (null là giao tay): giao10 thêm PERK_GIVE_K cả hai, hợp loài thêm FIT_GIVE
        /// nguyên khí, cộng thẳng rồi làm tròn xuống một lần. Không dùng bộ sinh số
        /// </summary>
        double TlOrderGive(TlOrder o, out double lt, TlDisciple by = null)
        {
            foreach (var l in o.Lines)
            {
                double left = l.N; int top = l.Kind == "sv" ? (int)l.Min + 1 : l.Kind == "herb" ? GRADES.Length : QUALS.Length;
                for (int q = (int)l.Min; q < top && left > 0; q++) { var k = OrderKey(l.Kind, l.Item, q); double take = Math.Min(left, TL.Store[k]); if (take > 0) { StoreTake(k, take); left -= take; } }
            }
            double perk = TlPerk(by, "giao10") ? PERK_GIVE_K : 0, fit = by != null && TlFit(by) ? FIT_GIVE : 0;
            double uy = TlOrderUy(o, perk);
            lt = perk + fit > 0 ? Math.Floor(o.Lt * (1 + perk + fit)) : o.Lt;
            TL.Orders.Remove(o); TL.Lt += lt; TL.Uy += uy;
            TL.OrderNext = Math.Max(TL.OrderNext, TL.Day + TlOrderGap());
            return uy;
        }

        /// <summary>Giao đơn ủy thác: lấy hàng đủ tiêu chuẩn từ bậc, phẩm thấp nhất được nhận, nhận nguyên khí và bản nguyên</summary>
        public string TlOrderDo(double id)
        {
            var why = TlOrderWhy(id); if (why != null) return why;
            var o = TL.Orders.Find(x => x.Id == id); double uy = TlOrderGive(o, out double lt);
            TlLog("the_luc", $"Giao xong đơn của {o.From}: {Js.Grp(lt)} nguyên khí, bản nguyên +{Js.Grp(uy)}."); TlTouch(); return null;
        }

        /// <summary>
        /// Linh thú Giao hàng d giao mọi đơn kho đủ hàng, đơn treo trước giao trước (cùng luật giao tay qua TlOrderGive), mỗi đơn một dòng
        /// nhật ký kèm một dòng báo; gọi lúc qua ngày khi công tắc AutoGive bật và d làm việc hôm đó. Không dùng bộ sinh số
        /// </summary>
        void TlAutoGive(TlDisciple d)
        {
            foreach (var o in new List<TlOrder>(TL.Orders))
            {
                if (TlOrderLack(o, d) != null) continue;
                double uy = TlOrderGive(o, out double lt, d);
                string m = $"{d.Name} giao xong đơn của {o.From}: {Js.Grp(lt)} nguyên khí, bản nguyên +{Js.Grp(uy)}.";
                TlLog("the_luc", m); Log("Tiểu Thế Giới: " + m, "good");
            }
        }

        /// <summary>Linh thú làm Giao hàng (việc từ mai cũng tính) đang làm việc được, con đầu tiên theo thứ tự vào tổ; null là không có</summary>
        public TlDisciple TlCourier()
        {
            if (TL == null) return null;
            foreach (var d in TL.Disciples) if ((d.NextJob ?? d.Job) == "giao" && TlActive(d)) return d;
            return null;
        }

        /// <summary>Lý do linh thú chưa tự giao đơn (dòng nhắc dưới công tắc ở Bến Hư Không); null là công tắc bật và có con Giao hàng đang làm được</summary>
        public string TlAutoGiveWhy()
        {
            var w = TlWhy(); if (w != null) return w;
            if (!TL.AutoGive) return "Linh thú tự giao đơn đang tắt.";
            if (TlCourier() != null) return null;
            var off = TL.Disciples.Find(d => (d.NextJob ?? d.Job) == "giao");
            if (off == null) return "Chưa có linh thú nào làm Giao hàng. Giao việc này ở Tổ Linh Thú thì mỗi ngày tự giao đơn kho đủ hàng.";
            return $"{off.Name} đang {(off.Loyal <= 0 ? "lười" : off.Hurt > 0 ? "bị thương" : "nghỉ phép")}, chưa giao đơn được.";
        }

        /// <summary>Từ chối một đơn: bỏ đơn, đơn mới vẫn chờ đủ ORDER_GAP ngày</summary>
        public string TlOrderDecline(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var o = TL.Orders.Find(x => x.Id == id); if (o == null) return "Đơn này không còn.";
            TL.Orders.Remove(o); TL.OrderNext = Math.Max(TL.OrderNext, TL.Day + TlOrderGap());
            TlLog("the_luc", $"Từ chối đơn của {o.From}."); TlTouch(); return null;
        }

        /* ---------------- Khách hư không ---------------- */

        /// <summary>Lý do chưa mua (hay bán, với món thu mua) được n món thứ i của khách hư không; null là được</summary>
        public string TlMerchantWhy(int i, double n = 1)
        {
            var w = TlWhy(); if (w != null) return w;
            var m = TL.Merchant; if (m == null) return "Khách hư không không có ở đây.";
            if (i < 0 || i >= m.Offers.Count) return "Không có món này.";
            var o = m.Offers[i]; if (!(n >= 1) || o.N < n) return o.N <= 0 ? "Món này đã hết." : $"Chỉ còn {Js.Grp(o.N)}.";
            if (o.Kind == "buy") { double have = TlLineHave(TlOfferLine(o)); return have >= n ? null : $"Kho chỉ có {Js.Grp(have)} món đủ tiêu chuẩn."; }
            if (o.Kind == "recipe" && TL.Recipes.Contains(o.Item)) return "Đã học đan phương này.";
            if (o.Kind == "beast") { var lv = Realm(TL.Lvl); if (TL.Beasts.Count + n > lv.Beasts) return $"Cảnh {lv.Name} chỉ nuôi được {lv.Beasts} con."; }
            if (TL.Lt < o.Price * n) return $"Cần {Js.Grp(o.Price * n)} nguyên khí.";
            return null;
        }

        /// <summary>Mua n món thứ i của khách hư không (hạt vào kho, linh thú non vào chuồng, học đan phương), hay bán n món cho món thu mua</summary>
        public string TlMerchantDeal(int i, double n = 1)
        {
            var why = TlMerchantWhy(i, n); if (why != null) return why;
            var o = TL.Merchant.Offers[i]; o.N -= n;
            if (o.Kind == "buy")
            {
                var l = TlOfferLine(o); double left = n; int top = l.Kind == "herb" ? GRADES.Length : QUALS.Length;
                for (int q = (int)l.Min; q < top && left > 0; q++) { var k = OrderKey(l.Kind, l.Item, q); double take = Math.Min(left, TL.Store[k]); if (take > 0) { StoreTake(k, take); left -= take; } }
                TL.Lt += o.Price * n; TlLog("kho", $"Bán cho khách hư không {Js.Grp(n)} {OrderItemName(l.Kind, l.Item, (int)l.Min)}, được {Js.Grp(o.Price * n)} nguyên khí.");
            }
            else
            {
                TL.Lt -= o.Price * n;
                if (o.Kind == "seed") StoreAdd(SeedKey(o.Item), n);
                else if (o.Kind == "beast") for (int k = 0; k < n; k++) TL.Beasts.Add(new TlBeast { Id = TL.NextId++, Kind = o.Item });
                else if (o.Kind == "recipe") TL.Recipes.Add(o.Item);
                TlLog("kho", $"Mua của khách hư không {Js.Grp(n)} {TlOfferName(o)}, hết {Js.Grp(o.Price * n)} nguyên khí.");
            }
            TlTouch(); return null;
        }

        /* ---------------- Kho ---------------- */

        /// <summary>Bán n món trong kho lấy nguyên khí (giá gốc nhân hệ số bậc, phẩm)</summary>
        public string TlSell(string key, double n)
        {
            var w = TlWhy(); if (w != null) return w;
            double price = SellPrice(key); if (price <= 0) return "Món này không bán được.";
            if (!(n >= 1) || TL.Store[key] < n) return "Kho không đủ số lượng.";
            double got = TlSellGain(key, n);
            StoreTake(key, n); TL.Lt += got; TlLog("kho", $"Bán {Js.Grp(n)} {ItemName(key)}, được {Js.Grp(got)} nguyên khí."); TlTouch(); return null;
        }

        /* ---------------- Nâng cấp tòa (tieu-the-gioi.md mục 11) ---------------- */

        /// <summary>Cấp hiện tại của tòa id (1..TOA_MAX); Tiểu Thế Giới chưa mở hay id lạ thì 1</summary>
        public int TlToaLvl(string id) => TL?.Toa == null || Toa(id) == null ? 1 : Math.Max(1, (int)TL.Toa[id]);
        /// <summary>Phần trên cấp 1 của tòa (k trong công thức hiệu quả TheLuc.TOA_*)</summary>
        double TlToaK(string id) => TlToaLvl(id) - 1;
        /// <summary>Dáng tranh của tòa (1..3) theo cấp hiện tại: dáng 1 ở cấp 1 tới 4, dáng 2 ở 5 tới 8, dáng 3 ở 9 tới 12</summary>
        public int TlToaDang(string id) => ToaDang(TlToaLvl(id));
        /// <summary>Trần cấp tòa lúc này: số thứ tự cảnh của Lõi, tối đa TOA_MAX</summary>
        public int TlToaCap() => TL == null ? 1 : Math.Min(TOA_MAX, Canh(TL.Lvl));
        /// <summary>Tòa đã mở theo cấp Lõi (Mỏ, Khí Phường từ MINE_LVL)</summary>
        public bool TlToaOpen(string id) { var d = Toa(id); return TL != null && d != null && TL.Lvl >= d.MinLvl; }
        /// <summary>Chi phí nâng tòa id lên cấp kế (nguyên khí và ba vật liệu); đã tối đa thì rỗng</summary>
        public TlCost[] TlToaCost(string id) { int n = TlToaLvl(id); return n >= TOA_MAX ? new TlCost[0] : ToaCost(id, n); }
        /// <summary>Số ngày nâng tòa id từ cấp hiện tại lên cấp kế</summary>
        public double TlToaDaysNeed(string id) => ToaDays(TlToaLvl(id));
        /// <summary>Số ngày còn lại nếu tòa id đang nâng; không nâng thì 0</summary>
        public double TlToaDaysLeft(string id) => TL?.Build != null && TL.Build.Toa == id ? TL.Build.Days : 0;
        /// <summary>Cỡ đảo trên map theo cảnh của Lõi (TheLuc.IsleSize)</summary>
        public int TlCoDao() => TL == null ? 1 : IsleSize(TL.Lvl);

        /// <summary>Số đang có của một dòng chi phí: nguyên khí, tinh thiết, linh thạch khóa của nhân vật; khoáng, dược liệu (mọi bậc), sản vật trong kho</summary>
        public double TlCostHave(TlCost c)
        {
            if (TL == null || c == null) return 0;
            switch (c.Kind)
            {
                case "lt": return TL.Lt;
                case "iron": return C.Iron;
                case "lsk": return C.LsK;
                case "ore": return TL.Store[OreKey(c.Id)];
                case "herb": return TlHerbAll(c.Id);
                case "sv": return TL.Store[GoodKey(c.Id)];
            }
            return 0;
        }
        /// <summary>Tên một dòng chi phí: "nguyên khí", "tinh thiết", tên khoáng, cây, sản vật</summary>
        public static string TlCostName(TlCost c) => c.Kind switch
        {
            "lt" => "nguyên khí",
            "iron" => "tinh thiết",
            "lsk" => "linh thạch khóa",
            "ore" => Ore(c.Id)?.Name ?? c.Id,
            "herb" => Crop(c.Id)?.Name ?? c.Id,
            "sv" => Good(c.Id)?.Name ?? c.Id,
            _ => "",
        };
        /// <summary>Tranh Pack2 làm icon cho một dòng chi phí; linh thạch khóa không có tranh trong Pack2 nên null (giao diện dùng icon JX2)</summary>
        public static string TlCostArt(TlCost c) => c.Kind switch
        {
            "lt" => "tien_nguyen_khi",
            "iron" => "tinh_thiet",
            "ore" => OreKey(c.Id),
            "herb" => "duoc_" + c.Id,
            "sv" => GoodKey(c.Id),
            _ => null,
        };

        /// <summary>Lý do chưa nâng được tòa id lên cấp kế; null là được</summary>
        public string TlToaUpWhy(string id)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = Toa(id); if (d == null) return "Không có tòa này.";
            if (!TlToaOpen(id)) return TlLockWhy(d.Name, d.MinLvl);
            int n = TlToaLvl(id); if (n >= TOA_MAX) return $"{d.Name} đã tới cấp cao nhất.";
            if (TL.Build != null)
                return TL.Build.Toa == id ? $"{d.Name} đang nâng lên cấp {Js.Grp(TL.Build.To)}, còn {Js.Grp(TL.Build.Days)} ngày."
                    : $"Đang nâng {Toa(TL.Build.Toa)?.Name}, còn {Js.Grp(TL.Build.Days)} ngày. Mỗi lúc chỉ nâng được một tòa.";
            if (n >= TlToaCap()) return $"Cấp tòa không vượt cảnh của Lõi: Lõi tới {REALMS[Math.Min(REALMS.Length - 1, n)].Name} mới nâng {d.Name} lên cấp {n + 1} được.";
            foreach (var c in ToaCost(id, n)) if (TlCostHave(c) < c.N) return $"Cần {Js.Grp(c.N)} {TlCostName(c)} (đang có {Js.Grp(Math.Floor(TlCostHave(c)))}).";
            return null;
        }

        /// <summary>
        /// Bắt đầu nâng tòa id lên cấp kế: trừ chi phí (dược liệu bậc thấp trước), tòa lên cấp sau ToaDays(cấp hiện tại) ngày; khu vẫn chạy ở cấp
        /// cũ trong lúc nâng, mỗi lúc một tòa, không hủy được
        /// </summary>
        public string TlToaUp(string id)
        {
            var why = TlToaUpWhy(id); if (why != null) return why;
            var d = Toa(id); int n = TlToaLvl(id);
            foreach (var c in ToaCost(id, n)) TlPay(c);
            TL.Build = new TlBuild { Toa = id, To = n + 1, Days = ToaDays(n) };
            TlLog("the_luc", $"Bắt đầu nâng {d.Name} lên cấp {n + 1}: {Js.Grp(ToaDays(n))} ngày.");
            Rev++; TlTouch(); return null;
        }

        /// <summary>Trừ một dòng chi phí (đã kiểm đủ)</summary>
        void TlPay(TlCost c)
        {
            switch (c.Kind)
            {
                case "lt": TL.Lt -= c.N; break;
                case "iron": C.Iron -= c.N; break;
                case "lsk": C.LsK -= c.N; break;
                case "ore": StoreTake(OreKey(c.Id), c.N); break;
                case "sv": StoreTake(GoodKey(c.Id), c.N); break;
                case "herb":
                    {
                        double left = c.N;
                        for (int g = 0; g < GRADES.Length && left > 0; g++) { double take = Math.Min(left, TL.Store[HerbKey(c.Id, g)]); if (take > 0) { StoreTake(HerbKey(c.Id, g), take); left -= take; } }
                        break;
                    }
            }
        }

        /// <summary>Hết ngày nâng: tòa lên cấp đích, báo nhật ký (đổi dáng thì báo thêm)</summary>
        void TlBuildDone()
        {
            var t = TL; var b = t.Build; t.Build = null; var d = Toa(b.Toa); if (d == null) return;
            int old = TlToaLvl(b.Toa), to = Math.Min(TOA_MAX, old + 1);
            t.Toa[b.Toa] = to;
            TlLog("the_luc", $"{d.Name} lên cấp {to}." + (ToaDang(to) != ToaDang(old) ? " Tòa đã đổi dáng mới." : ""));
            Log($"Tiểu Thế Giới: {d.Name} lên cấp {to}.", "good");
        }

        /// <summary>Số đơn ủy thác treo cùng lúc theo cấp Bến Hư Không</summary>
        public int TlOrderSlots() => OrderSlots(TlToaLvl("ben"));
        /// <summary>
        /// Bản nguyên nhận khi giao đơn o: thưởng của đơn cộng TOA_ORDER_UY mỗi cấp Bến Hư Không trên 1, cộng thẳng phần thêm extra (kỹ năng
        /// giao10 của linh thú giao) rồi làm tròn xuống một lần
        /// </summary>
        public double TlOrderUy(TlOrder o, double extra = 0) { double k = TlToaK("ben") * TOA_ORDER_UY + extra; return k > 0 ? Math.Floor(o.Uy * (1 + k)) : o.Uy; }
        /// <summary>Nguyên khí nhận khi bán n món key ở Kho: giá bán cộng TOA_SELL mỗi cấp Kho trên 1, làm tròn xuống trên tổng</summary>
        public double TlSellGain(string key, double n) => Math.Floor(SellPrice(key) * n * (1 + TOA_SELL * TlToaK("kho")));
        /// <summary>Bản nguyên nhận khi luyện hóa n món key ở Kho: TlRefineStoreValue cộng TOA_REFINE mỗi cấp Kho trên 1, làm tròn xuống trên tổng</summary>
        public double TlRefineStoreGain(string key, double n) => Math.Floor(TlRefineStoreValue(key) * n * (1 + TOA_REFINE * TlToaK("kho")));
        /// <summary>Tỷ lệ thành và xác suất phẩm chất khi chế ở Khí Phường lúc này (cộng TOA_FORGE điểm mỗi cấp Khí Phường trên 1)</summary>
        public (double rate, double[] quals) TlForgeOdds(int tier, double pts) => ForgeOdds(tier, pts, TOA_FORGE * TlToaK("khi"));

        /* ---------------- Khai ngộ, thần thông ---------------- */

        /// <summary>Đã xem màn mở đầu Tiểu Thế Giới</summary>
        public void TlSeen() { if (TL != null && !TL.Seen) { TL.Seen = true; TlTouch(); } }
        /// <summary>Hóa thân vào đảo (TheLucView gọi mỗi lần vào): việc Năng động "Thăm Tiểu Thế Giới"</summary>
        public void TlVisit() { if (TL != null) NdAdd(NangDong.TTG); }

        /// <summary>Giá lượt Khai ngộ mua thêm kế tiếp (bản nguyên): ROLL_PRICE × 2^(số lượt đã mua hôm nay)</summary>
        public double TlRollPrice()
        {
            if (TL == null) return ROLL_PRICE; double day = Economy.DayOf(C.Epoch);
            return ROLL_PRICE * Math.Pow(2, TL.RollDay == day ? TL.RollBuy : 0);
        }

        public string TlBuyRollWhy() { var w = TlWhy(); if (w != null) return w; double p = TlRollPrice(); return TL.Uy < p ? $"Cần {Js.Grp(p)} bản nguyên." : null; }

        /// <summary>Mua một lượt Khai ngộ bằng bản nguyên (giá gấp đôi mỗi lượt trong cùng ngày thật)</summary>
        public string TlBuyRoll()
        {
            var w = TlBuyRollWhy(); if (w != null) return w;
            double day = Economy.DayOf(C.Epoch), p = TlRollPrice(); if (TL.RollDay != day) { TL.RollDay = day; TL.RollBuy = 0; }
            TL.Uy -= p; TL.RollBuy++; TL.Rolls++; TlLog("the_luc", $"Mua 1 lượt Khai ngộ, tốn {Js.Grp(p)} bản nguyên."); TlTouch(); return null;
        }

        public string TlKhaiNgoWhy() { var w = TlWhy(); if (w != null) return w; return TL.Rolls < 1 ? "Hết lượt Khai ngộ. Lên cảnh mới, mua bằng bản nguyên hay luyện hóa Thần binh để có thêm." : null; }

        /// <summary>
        /// Khai ngộ một lượt: gieo đều trong 12 thần thông; chưa có thì học cấp 1 (còn ô trống thì tự vận), đã có thì được 1 mảnh. Trả mã thần
        /// thông vừa ra qua got (null nếu không làm được)
        /// </summary>
        public string TlKhaiNgo(out string got, out bool learned)
        {
            got = null; learned = false;
            var w = TlKhaiNgoWhy(); if (w != null) return w;
            var d = THAN[Math.Min(THAN.Length - 1, (int)Math.Floor(TlNext() * THAN.Length))]; TL.Rolls--; got = d.Id;
            if (!(TL.Than[d.Id] >= 1))
            {
                learned = true; TL.Than[d.Id] = 1; if (TL.Slots.Count < THAN_SLOTS) TL.Slots.Add(d.Id);
                TlLog("the_luc", $"Khai ngộ: lĩnh hội {d.Name} cấp 1."); Refresh();
            }
            else { TL.Manh[d.Id] = TL.Manh[d.Id] + 1; TlLog("the_luc", $"Khai ngộ: được 1 mảnh {d.Name}."); }
            TlTouch(); return null;
        }

        public string TlThanUpWhy(string id)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = Than(id); if (d == null) return "Không có thần thông này.";
            double lv = TL.Than[id]; if (!(lv >= 1)) return $"Chưa lĩnh hội {d.Name}.";
            if (lv >= THAN_MAX) return $"{d.Name} đã tới cấp {THAN_MAX}.";
            int cost = ThanCost(lv); return TL.Manh[id] < cost ? $"Cần {cost} mảnh {d.Name}." : null;
        }

        /// <summary>Lên một cấp thần thông bằng mảnh</summary>
        public string TlThanUp(string id)
        {
            var w = TlThanUpWhy(id); if (w != null) return w;
            double lv = TL.Than[id]; int cost = ThanCost(lv); TL.Manh[id] = TL.Manh[id] - cost; if (TL.Manh[id] <= 0) TL.Manh.Delete(id);
            TL.Than[id] = lv + 1; TlLog("the_luc", $"{Than(id).Name} lên cấp {Js.Grp(lv + 1)}."); Refresh(); TlTouch(); return null;
        }

        /// <summary>Vận hay thôi vận một thần thông đã học (tối đa THAN_SLOTS cùng lúc)</summary>
        public string TlSlot(string id, bool on)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = Than(id); if (d == null || !(TL.Than[id] >= 1)) return "Chưa lĩnh hội thần thông này.";
            if (on == TL.Slots.Contains(id)) return null;
            if (on && TL.Slots.Count >= THAN_SLOTS) return $"Chỉ vận được {THAN_SLOTS} thần thông cùng lúc; thôi vận một cái trước.";
            if (on) TL.Slots.Add(id); else TL.Slots.Remove(id);
            Refresh(); TlTouch(); return null;
        }

        double tlShieldCd;
        /// <summary>Bất Diệt đang vận: dưới SHIELD_AT máu thì có khiên theo máu tối đa, SHIELD_CD giây một lần</summary>
        void TlShield(double dt)
        {
            if (tlShieldCd > 0) tlShieldCd -= dt;
            double k = ThanBonus(TL, "shield"); if (!(k > 0) || tlShieldCd > 0) return;
            var p = Player; if (p.Hp <= 0 || p.Hp >= p.St.HpMax * SHIELD_AT) return;
            AddBuff(p, new Buff { Id = "tt_bat_diet", Name = "Bất Diệt", T = SHIELD_T, Dur = SHIELD_T, Good = true, Shield = p.St.HpMax * k });
            tlShieldCd = SHIELD_CD; Log("Bất Diệt: khiên hộ thân hiện lên.", "good");
        }

        /* ---------------- Khí Phường ---------------- */

        /// <summary>Tổng điểm cống hiến của các món trong túi (id), mỗi món như bản nguyên khi luyện hóa; món không có trong túi bỏ qua</summary>
        public double TlGiftPts(List<double> gifts)
        {
            double s = 0; if (gifts == null) return 0;
            foreach (var id in gifts) { var it = C.Bag.Find(x => x.Id == id); if (it != null) s += RefineValue(it); }
            return s;
        }

        /// <summary>Lý do chưa chế được (null là được): lò đã mở, lò nguội, đủ khoáng, da lông, tinh thiết, nguyên khí; tối đa FORGE_GIFTS món cống hiến, có trong túi, không trùng</summary>
        public string TlForgeWhy(string slot, int tier, List<double> gifts = null)
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Lvl < MINE_LVL) return TlLockWhy("Khí Phường", MINE_LVL);
            if (ForgeSlotName(slot) == null) return "Chọn món muốn chế.";
            if (tier < 0 || tier >= FORGES.Length) return "Chọn lò.";
            var f = FORGES[tier]; if (f.MinLvl > TL.Lvl) return TlLockWhy(f.Name, f.MinLvl);
            if (TL.Forge != null) return "Khí Phường đang chế một món khác.";
            double lv = C.Lvl; var od = Ore(f.Ore);
            if (TL.Store[OreKey(od.Id)] < ForgeOreN(tier, slot)) return $"Thiếu {ForgeOreN(tier, slot)} {od.Name}.";
            int hide = ForgeHideN(tier, slot); if (hide > 0 && TlHideAll() < hide) return $"Thiếu {hide} da lông (Linh Vũ, Lộc Bì).";
            if (C.Iron < ForgeIron(tier, lv)) return $"Thiếu {Js.Grp(ForgeIron(tier, lv))} tinh thiết.";
            if (TL.Lt < ForgeLt(tier, lv)) return $"Cần {Js.Grp(ForgeLt(tier, lv))} nguyên khí.";
            if (gifts != null)
            {
                if (gifts.Count > FORGE_GIFTS) return $"Cống hiến tối đa {FORGE_GIFTS} món.";
                var seen = new HashSet<double>();
                foreach (var id in gifts) { if (!seen.Add(id)) return "Món cống hiến bị trùng."; if (C.Bag.Find(x => x.Id == id) == null) return "Món cống hiến không còn trong túi."; }
            }
            return null;
        }

        /// <summary>
        /// Bắt đầu chế: lấy khoáng, da lông (Lộc Bì trước, rồi Linh Vũ), tinh thiết, nguyên khí và các món cống hiến; định luôn thành hay hỏng và
        /// phẩm chất theo TheLuc.ForgeOdds; món ra cấp bằng cấp nhân vật lúc bắt đầu
        /// </summary>
        public string TlForgeStart(string slot, int tier, List<double> gifts = null)
        {
            var why = TlForgeWhy(slot, tier, gifts); if (why != null) return why;
            var f = FORGES[tier]; double lv = C.Lvl, pts = TlGiftPts(gifts);
            StoreTake(OreKey(f.Ore), ForgeOreN(tier, slot));
            int hide = ForgeHideN(tier, slot);
            foreach (var hk in new[] { "loc_bi", "linh_vu" }) { int take = (int)Math.Min(hide, TL.Store[GoodKey(hk)]); if (take > 0) { StoreTake(GoodKey(hk), take); hide -= take; } }
            C.Iron -= ForgeIron(tier, lv); TL.Lt -= ForgeLt(tier, lv);
            if (gifts != null) foreach (var id in gifts) C.Bag.RemoveAll(x => x.Id == id);
            var (rate, q) = TlForgeOdds(tier, pts);
            bool ok = TlNext() * 100 < rate; double roll = TlNext(); int qual = 0;
            for (int i = 0; i < q.Length; i++) { roll -= q[i]; if (roll < 0) { qual = i; break; } qual = i; }
            TL.Forge = new TlForge { Slot = slot, Tier = tier, Lvl = lv, Q = qual, Days = f.Days, Ok = ok };
            TlLog("khi", $"Chế {ForgeSlotName(slot)} cấp {Js.Grp(lv)} ở {f.Name}" + (gifts != null && gifts.Count > 0 ? $", cống hiến {gifts.Count} món ({Js.Grp(pts)} điểm)" : "") + $": {f.Days} ngày.");
            TlTouch(); Rev++; return null;
        }

        /// <summary>Hủy lượt chế đang chạy: mất nguyên liệu và món cống hiến</summary>
        public string TlForgeCancel()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Forge == null) return "Khí Phường đang nguội.";
            TlLog("khi", $"Hủy lượt chế {ForgeSlotName(TL.Forge.Slot)}, mất nguyên liệu."); TL.Forge = null; TlTouch(); return null;
        }

        /// <summary>Lấy đồ đã chế đang để ở Khí Phường vào túi (tới khi túi đầy)</summary>
        public string TlTakeMade()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Made.Count == 0) return "Khí Phường không giữ món nào.";
            int n = 0; while (TL.Made.Count > 0 && Chars.BagFree(C) > 0) { C.Bag.Add(TL.Made[0]); TL.Made.RemoveAt(0); n++; }
            if (n == 0) return "Túi đầy.";
            TlLog("khi", $"Lấy {n} món đã chế vào túi."); TlTouch(); Rev++; return null;
        }

        /// <summary>
        /// Các mẫu JX2 món chế ở ô slot có thể ra lúc này (cùng phép lọc với Items.ApplyJx2: cấp nhân vật, loại vũ khí nhập môn của phái, giới
        /// tính, nhánh; vũ khí không có mẫu đúng loại thì lấy mọi loại); rỗng khi chưa nạp bảng mẫu
        /// </summary>
        public List<ItemTpl> TlForgeCandidates(string slot)
        {
            if (!Jx2Items.Loaded || slot == null) return new List<ItemTpl>();
            string wt = slot == "weapon" ? Skills.SECTS[C.Sect].EntryWeaponTypes[0] : null;
            var c = Jx2Items.Candidates(slot, Math.Max(1, Js.Round(C.Lvl)), wt, C.Gender, C.Branch);
            if (c.Count == 0 && slot == "weapon") c = Jx2Items.Candidates(slot, Math.Max(1, Js.Round(C.Lvl)), null, C.Gender, C.Branch);
            return c;
        }

        /// <summary>Tổng da lông trong kho (Linh Vũ, Lộc Bì)</summary>
        double TlHideAll() => TL.Store[GoodKey("linh_vu")] + TL.Store[GoodKey("loc_bi")];

        /* ---------------- Đan trong túi nhân vật ---------------- */

        /// <summary>Lý do chưa dùng được viên đan Tiểu Thế Giới này trong túi; null là dùng được</summary>
        public string TlUseWhy(string id)
        {
            var (r, q) = BagSplit(id); if (r == null) return "Không có món này.";
            var look = TheLuc.Look(id); var rd = Recipe(r);
            if (C.Mats[id] < 1) return "Không có " + look.Name + " trong hành trang.";
            if (rd.Use == null) return look.Name + " chưa có công dụng với nhân vật.";
            if (rd.Use == "mp")
            {
                if (Dead) return "Đang trọng thương.";
                if (MpCd > 0) return $"Thuốc nội lực đang hồi, chờ {Js.Grp(Math.Ceiling(MpCd))} giây.";
                if (Player.Mp >= Player.St.MpMax) return "Nội lực đang đầy.";
                return null;
            }
            var w = TlWhy(); if (w != null) return w;
            if (Testing != null) return "Đang thử võ công, chưa dùng đan được.";
            if (rd.Use == "stat" && TL.Pill[rd.Stat] >= PILL_CAP) return $"Đan đã cộng đủ {Pct(PILL_CAP)} {PillStatName(rd.Stat)}.";
            if (rd.Use == "xp")
            {
                if (C.Lvl >= World.LEVEL_MAX) return "Đã tới cấp cao nhất.";
                if (TL.TuViDay == Economy.DayOf(C.Epoch) && TL.TuViN >= TUVI_DAY) return $"Hôm nay đã dùng đủ {TUVI_DAY} viên Tu Vi Đan.";
            }
            if (rd.Use == "pts" && NgoCap(rd.Id) > 0 && NgoUsed(TL, rd.Id) >= NgoCap(rd.Id)) return $"Đã dùng đủ {Js.Grp(NgoCap(rd.Id))} viên {rd.Name}.";
            return null;
        }

        /// <summary>
        /// Dùng một viên đan Tiểu Thế Giới trong túi: Hồi Khí Đan hồi nội lực (chung hồi chiêu với bình nội lực); đan chỉ số cộng vĩnh viễn phần
        /// trăm theo phẩm tới trần; Tu Vi Đan cho phần kinh nghiệm của cấp đang đứng; Ngộ Đạo Đan cho điểm tiềm năng, giới hạn theo số viên của từng loại
        /// </summary>
        public bool TlUse(string id)
        {
            if (TlUseWhy(id) != null) return false;
            var (r, q) = BagSplit(id); var rd = Recipe(r); var p = Player; string name = TheLuc.Look(id).Name;
            C.Mats[id] = C.Mats[id] - 1; if (C.Mats[id] <= 0) C.Mats.Delete(id);
            switch (rd.Use)
            {
                case "mp": GainMp(p, p.St.MpMax * MpRestore(q)); MpCd = MpCdMax = MP_CD; break;
                case "stat":
                    {
                        double add = Math.Min(STAT_PCT[q], PILL_CAP - TL.Pill[rd.Stat]); TL.Pill[rd.Stat] = TL.Pill[rd.Stat] + add; Refresh();
                        Log($"Dùng {name}: {PillStatName(rd.Stat)} +{Pct(add)}, đan đã cộng {Pct(TL.Pill[rd.Stat])}/{Pct(PILL_CAP)}.", "good"); break;
                    }
                case "xp":
                    {
                        double day = Economy.DayOf(C.Epoch); if (TL.TuViDay != day) { TL.TuViDay = day; TL.TuViN = 0; }
                        TL.TuViN++; double xp = Js.Round(World.XpNeed(C.Lvl, C.Rebirth) * XP_PCT[q]);
                        Log($"Dùng {name}: kinh nghiệm +{Js.Grp(xp)} (hôm nay {Js.Grp(TL.TuViN)}/{TUVI_DAY} viên).", "good"); GainXp(xp); break;
                    }
                case "pts":
                    {
                        double give = rd.Pts, cap = NgoCap(rd.Id); TL.Ngo += give; NgoCount(TL, rd.Id); C.AttrPts += give;
                        string used = cap > 0 ? $"{Js.Grp(NgoUsed(TL, rd.Id))}/{Js.Grp(cap)}" : Js.Grp(NgoUsed(TL, rd.Id));
                        Log($"Dùng {name}: điểm tiềm năng +{Js.Grp(give)}, đã dùng {used} viên {rd.Name}, Ngộ Đạo Đan đã cho {Js.Grp(TL.Ngo)} điểm.", "good"); break;
                    }
            }
            TlTouch(); Rev++; return true;
        }

        /// <summary>Hết bình nội lực: dùng viên Hồi Khí Đan phẩm thấp nhất đang có trong túi; không có thì false</summary>
        bool TlUseBestMp()
        {
            for (int q = 0; q < QUALS.Length; q++) { var id = BagId("hoi_khi_dan", q); if (C.Mats[id] >= 1) return TlUse(id); }
            return false;
        }

        /// <summary>Lấy đan ra túi nhân vật (chỉ đan có công dụng với nhân vật, TheLuc.BAG_RECIPES)</summary>
        public string TlTakeOut(string key, double n)
        {
            var w = TlWhy(); if (w != null) return w;
            var (rid, q) = Split(key); if (Recipe(rid) == null || q < 0 || Array.IndexOf(BAG_RECIPES, rid) < 0) return "Đan này chưa dùng được trên người, để trong kho.";
            if (!(n >= 1) || TL.Store[key] < n) return "Kho không đủ số lượng.";
            StoreTake(key, n); var id = BagId(rid, q); C.Mats[id] = C.Mats[id] + n;
            TlLog("kho", $"Lấy {Js.Grp(n)} {ItemName(key)} ra túi."); TlTouch(); return null;
        }
    }
}
