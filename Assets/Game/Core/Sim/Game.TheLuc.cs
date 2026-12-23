// Linh Điền, Luyện Đan, Thế Lực (docs/thiet-ke/the-luc.md; quyết định khi ghép vào game ở mục 0). Ngày Thế Lực dài TheLuc.SECONDS_PER_DAY
// giây chơi, chỉ chạy lúc game đang mở (không tính chạy bù vắng mặt, Away), xử lý trọn từng ngày bằng một hàm TlDay theo thứ tự của mục 2.1.
// Ngẫu nhiên dùng bộ sinh số riêng lưu trong save (TlState.Rng), không đụng chuỗi ngẫu nhiên của trận đấu. Ví là linh thạch Thế Lực, khép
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
        /// <summary>Đang chạy bù thời gian vắng mặt (App đặt trong lúc chạy bù): ngày Thế Lực đứng yên (the-luc.md mục 0)</summary>
        public bool Away;
        /// <summary>Thế Lực của nhân vật; null là chưa mở (dưới cấp TheLuc.OPEN_LVL)</summary>
        public TlState TL => C.TheLuc;

        /// <summary>Tăng mỗi khi dữ liệu Thế Lực đổi (ngày mới, lệnh của người chơi): bảng Thế Lực chỉ dựng lại khi số này đổi, không theo Rev</summary>
        public int TlRev { get; private set; }
        void TlTouch() { Rev++; TlRev++; }

        Rng tlRng; TlState tlRngOf;
        Rng TlR { get { if (tlRng == null || tlRngOf != TL) { tlRng = new Rng(TL.Rng); tlRngOf = TL; } return tlRng; } }
        double TlNext() { var r = TlR.Next(); TL.Rng = TlR.State; return r; }
        int TlInt(int a, int b) => a + (int)Math.Floor(TlNext() * (b - a + 1));
        T TlPick<T>(IReadOnlyList<T> a) => a[Math.Min(a.Count - 1, (int)Math.Floor(TlNext() * a.Count))];

        /* ---------------- Mở, sửa dữ liệu, nhịp ---------------- */

        /// <summary>Dựng Thế Lực khởi đầu (mục 2.4): ví, hạt, lò cấp 1, nghề cấp 1, cấp 1, ô đất, ứng viên</summary>
        void TlInit()
        {
            int h = 0; unchecked { foreach (var ch in C.Name ?? "") h = h * 31 + ch; }
            var t = new TlState
            {
                V = STATE_V, Lvl = 1, Lt = START_LT, AutoBuy = true, Craft = 1, Furnace = 1, NextId = 1,
                Rng = Js.ToUint32(0x71ea + (h & 0xfffff) + Math.Floor(C.Epoch / 1000) % 1e7),
                Plots = new List<TlPlot>(), Recipes = new List<string>(), Disciples = new List<TlDisciple>(), Candidates = new List<TlDisciple>(),
                Store = new JsMap<double>(), Log = new List<TlLog>(),
            };
            foreach (var r in RECIPES) if (r.Buy <= 0) t.Recipes.Add(r.Id);
            C.TheLuc = t; tlRng = null;
            TlFitPlots(); StoreAdd(SeedKey(START_SEED), START_SEEDS);
            TlNewCandidates(); t.Refresh = t.Day + CANDIDATE_DAYS;
            TlLog("the_luc", $"Lập Thế Lực: {Js.Num(START_LT)} linh thạch, {START_SEEDS} hạt {Crop(START_SEED).Name}, lò cấp 1.");
            Log($"Đã mở Thế Lực (Linh Điền, Luyện Đan, đệ tử): nhận {Js.Num(START_LT)} linh thạch Thế Lực và {START_SEEDS} hạt {Crop(START_SEED).Name}.", "good");
            TlTouch();
        }

        bool tlFixed;
        /// <summary>Đưa dữ liệu sai về giá trị an toàn (mục 6): danh sách null, số âm hay không hợp lệ, mã cây, đan phương, việc lạ; ghi nhật ký</summary>
        void TlFix()
        {
            var t = TL; tlFixed = true; int bad = 0;
            double Safe(double v, double min, double max) { if (double.IsNaN(v) || double.IsInfinity(v) || v < min || v > max) { bad++; return Math.Max(min, Math.Min(max, double.IsNaN(v) || double.IsInfinity(v) ? min : v)); } return v; }
            t.Plots ??= new List<TlPlot>(); t.Recipes ??= new List<string>(); t.Disciples ??= new List<TlDisciple>(); t.Candidates ??= new List<TlDisciple>();
            t.Store ??= new JsMap<double>(); t.Log ??= new List<TlLog>();
            t.Lvl = Math.Floor(Safe(t.Lvl, 1, LEVELS.Length)); t.Uy = Safe(t.Uy, 0, 1e12); t.Lt = Safe(t.Lt, 0, 1e15);
            t.Day = Math.Floor(Safe(t.Day, 0, 1e9)); t.Secs = Safe(t.Secs, 0, SECONDS_PER_DAY); t.Refresh = Safe(t.Refresh, 0, 1e9);
            t.Craft = Math.Floor(Safe(t.Craft, 1, CRAFT_MAX)); t.CraftExp = Safe(t.CraftExp, 0, 1e9); t.Furnace = Math.Floor(Safe(t.Furnace, 1, FURNACES.Length));
            t.NextId = Math.Max(1, Safe(t.NextId, 1, 1e12));
            t.Recipes.RemoveAll(r => Recipe(r) == null); foreach (var r in RECIPES) if (r.Buy <= 0 && !t.Recipes.Contains(r.Id)) t.Recipes.Add(r.Id);
            foreach (var p in t.Plots)
            {
                if (p == null) continue;
                p.Age = Safe(p.Age, 0, 1e9); p.Sick = Safe(p.Sick, 0, 1e9); p.OrderGrade = Math.Floor(Safe(p.OrderGrade, 0, GRADES.Length - 1));
                if (p.OrderCrop != null && Crop(p.OrderCrop) == null) { p.OrderCrop = null; bad++; }
                bool live = p.State == "grow" || p.State == "sick" || p.State == "ripe";
                if (live && Crop(p.Crop) == null || !live && p.State != "empty") { p.State = "empty"; p.Crop = null; p.Age = 0; p.Sick = 0; p.Stolen = false; bad++; }
                if (p.State == "empty") { p.Crop = null; p.Age = 0; p.Sick = 0; p.Stolen = false; }
            }
            t.Plots.RemoveAll(p => p == null);
            if (t.Brew != null && (Recipe(t.Brew.Recipe) == null || Fire(t.Brew.Fire) == null)) { t.Brew = null; bad++; }
            if (t.Brew != null) { t.Brew.Days = Safe(t.Brew.Days, 0, 1e6); t.Brew.Qual = Math.Floor(Safe(t.Brew.Qual, 0, QUALS.Length - 1)); t.Brew.Out = Safe(t.Brew.Out, 0, 1e6); t.Brew.Grade = Math.Floor(Safe(t.Brew.Grade, 0, GRADES.Length - 1)); }
            void FixD(List<TlDisciple> ds)
            {
                ds.RemoveAll(d => d == null);
                foreach (var d in ds)
                {
                    d.Name ??= "Vô danh";
                    d.Root = Safe(d.Root, 1, 100); d.Wit = Safe(d.Wit, 1, 100); d.Body = Safe(d.Body, 1, 100); d.Loyal = Safe(d.Loyal, 0, LOYAL_MAX);
                    if (Job(d.Job) == null) { d.Job = JOB_NEW; bad++; }
                    if (d.NextJob != null && Job(d.NextJob) == null) { d.NextJob = null; bad++; }
                    d.Hurt = Safe(d.Hurt, 0, 1e6); d.Trip = Safe(d.Trip, 0, HERB_DAYS); d.Paid = Safe(d.Paid, 0, WAGE_STREAK); d.GiftDay = Safe(d.GiftDay, -1, 1e9);
                }
            }
            FixD(t.Disciples); FixD(t.Candidates);
            foreach (var k in t.Store.Keys()) { var v = t.Store[k]; if (!(v > 0) || double.IsInfinity(v)) { t.Store.Delete(k); if (!(v == 0)) bad++; } else t.Store[k] = Math.Floor(v); }
            TlFitPlots();
            if (bad > 0) TlLog("the_luc", $"Sửa {bad} chỗ dữ liệu Thế Lực không hợp lệ về giá trị an toàn.");
        }

        /// <summary>Mỗi nhịp: mở Thế Lực khi đạt cấp, cộng giây chơi, đủ một ngày thì xử lý trọn ngày đó</summary>
        void TlTick(double dt)
        {
            if (Testing != null) return;
            if (TL == null) { if (C.Lvl < OPEN_LVL) return; TlInit(); }
            if (!tlFixed) TlFix();
            if (Away || !(dt > 0)) return;
            TL.Secs += dt;
            while (TL.Secs >= SECONDS_PER_DAY) { TL.Secs -= SECONDS_PER_DAY; TlDay(); }
        }

        /* ---------------- Một ngày (mục 2.1) ---------------- */

        /// <summary>
        /// Xử lý trọn một ngày theo thứ tự bắt buộc: việc mới có hiệu lực; 1 lương, trung thành, rời đi; 2 hồi phục; 3 cây lớn, sâu bệnh, trộm;
        /// 4 đệ tử làm việc; 5 lò đan; 6 nhật ký (cắt dòng cũ), ứng viên làm mới mỗi 30 ngày
        /// </summary>
        void TlDay()
        {
            var t = TL; t.Day++;
            foreach (var d in t.Disciples) if (d.NextJob != null) { d.Job = d.NextJob; d.NextJob = null; }
            // 1. Lương theo thứ tự gia nhập, không trả một phần
            foreach (var d in t.Disciples)
            {
                double before = d.Loyal;
                if (t.Lt >= WAGE) { t.Lt -= WAGE; d.Paid++; if (d.Paid >= WAGE_STREAK) { d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + WAGE_UP); d.Paid = 0; } }
                else { d.Loyal = Math.Max(0, d.Loyal - WAGE_MISS); d.Paid = 0; TlLog("detu", $"Không đủ linh thạch trả lương cho {d.Name}, trung thành còn {Js.Num(d.Loyal)}."); }
                if (before >= LOYAL_WARN && d.Loyal < LOYAL_WARN && d.Loyal > 0) TlLog("detu", $"{d.Name} bất mãn, trung thành chỉ còn {Js.Num(d.Loyal)}.");
            }
            for (int i = t.Disciples.Count - 1; i >= 0; i--)
            {
                var d = t.Disciples[i]; if (d.Loyal > 0) continue;
                t.Disciples.RemoveAt(i); TlLog("detu", $"{d.Name} đã bỏ Thế Lực ra đi.");
                Log($"Đệ tử {d.Name} bỏ Thế Lực ra đi vì trung thành về 0.", "bad");
            }
            // 2. Hồi phục: đang nghỉ thì nhanh gấp đôi
            foreach (var d in t.Disciples) if (d.Hurt > 0) d.Hurt = Math.Max(0, d.Hurt - (d.Job == "nghi" ? 2 : 1));
            // 3. Cây lớn thêm một ngày, sâu bệnh, trộm (canh gác: người có thể lực cao nhất)
            double guard = 0; foreach (var d in t.Disciples) if (d.Job == "gac" && d.Hurt <= 0) guard = Math.Max(guard, d.Body);
            for (int i = 0; i < t.Plots.Count; i++)
            {
                var p = t.Plots[i]; var c = Crop(p.Crop);
                if (p.State == "grow")
                {
                    p.Age++;
                    if (p.Age >= c.Ripe) p.State = "ripe";
                    else if (TlNext() < PEST_P) { p.State = "sick"; p.Sick = 0; TlLog("dien", $"Ô {i + 1}: {c.Name} bị sâu bệnh."); }
                }
                else if (p.State == "sick")
                {
                    p.Sick++;
                    if (p.Sick > PEST_DIE) { TlLog("dien", $"Ô {i + 1}: {c.Name} chết vì sâu bệnh không được chữa."); TlClear(p); }
                }
                else if (p.State == "ripe")
                {
                    p.Age++;
                    if (!p.Stolen && c.Yield > 1 && GradeOf(p.Age, c.Ripe) >= THEFT_GRADE && TlNext() < THEFT_P * (1 - guard / 100))
                    { p.Stolen = true; TlLog("dien", $"Ô {i + 1}: trộm lẻn vào hái mất nửa {c.Name}."); }
                }
            }
            // 4. Đệ tử làm việc (người đang bị thương nghỉ)
            int farmer = 0;
            foreach (var d in t.Disciples)
            {
                if (d.Hurt > 0) continue;
                if (d.Job == "trong") { TlFarm(d, farmer * FARM_PLOTS); farmer++; }
                else if (d.Job == "hai") TlHerb(d);
            }
            // 5. Lò đan
            if (t.Brew != null && --t.Brew.Days <= 0) TlBrewDone();
            // 6. Ứng viên làm mới; nhật ký giữ LOG_DAYS ngày
            if (t.Day >= t.Refresh) { TlNewCandidates(); t.Refresh = t.Day + CANDIDATE_DAYS; TlLog("detu", "Có ứng viên mới ở chỗ chiêu mộ."); }
            t.Log.RemoveAll(l => l.Day <= t.Day - LOG_DAYS);
            TlTouch();
        }

        /// <summary>Đệ tử trồng trọt chăm các ô từ from: chữa sâu, thu khi đạt bậc của lệnh (có cơ hội thêm 1), gieo lại theo lệnh của ô</summary>
        void TlFarm(TlDisciple d, int from)
        {
            var t = TL;
            for (int i = from; i < Math.Min(t.Plots.Count, from + FARM_PLOTS); i++)
            {
                var p = t.Plots[i];
                if (p.State == "sick") { p.State = "grow"; p.Sick = 0; TlLog("dien", $"Ô {i + 1}: {d.Name} chữa sâu bệnh."); }
                if (p.State == "ripe")
                {
                    var c = Crop(p.Crop);
                    if (GradeOf(p.Age, c.Ripe) >= p.OrderGrade)
                    {
                        int g = GradeOf(p.Age, c.Ripe), n = TlReap(p, d.Root * FARM_BONUS_K / 100);
                        TlLog("dien", $"Ô {i + 1}: {d.Name} thu {n} {c.Name} ({GRADES[g].Name}).");
                    }
                }
                if (p.State == "empty" && p.OrderCrop != null)
                {
                    var c = Crop(p.OrderCrop);
                    if (TlSowAt(p, c, t.AutoBuy)) TlLog("dien", $"Ô {i + 1}: {d.Name} gieo {c.Name}.");
                    else TlLog("dien", $"Ô {i + 1}: hết hạt {c.Name}" + (t.AutoBuy ? $" và không đủ {Js.Num(c.Seed)} linh thạch mua hạt" : ", tự mua hạt đang tắt") + ", để trống.");
                }
            }
        }

        /// <summary>Hái thuốc: mỗi HERB_DAYS ngày một chuyến; có lúc bị thương (nghỉ INJURE_DAYS ngày, chuyến đó không có gì)</summary>
        void TlHerb(TlDisciple d)
        {
            if (++d.Trip < HERB_DAYS) return;
            d.Trip = 0;
            if (TlNext() < Math.Max(INJURE_MIN, INJURE_BASE - d.Body / INJURE_DIV) / 100)
            { d.Hurt = INJURE_DAYS; TlLog("detu", $"{d.Name} bị thương khi hái thuốc, nghỉ {INJURE_DAYS} ngày."); return; }
            int n = TlInt(HERB_MIN, HERB_MAX); StoreAdd(HerbKey("thanh_linh_thao", 0), n);
            bool tu = TlNext() < HERB_TU_P; if (tu) StoreAdd(HerbKey("tu_linh_hoa", 0), 1);
            TlLog("detu", $"{d.Name} hái về {n} Thanh Linh Thảo" + (tu ? " và 1 Tụ Linh Hoa." : "."));
        }

        /// <summary>Mẻ đan xong: thành thì đan vào kho, cộng uy vọng; thất bại mất nguyên liệu, nửa kinh nghiệm; nghề lên cấp nếu đủ</summary>
        void TlBrewDone()
        {
            var t = TL; var b = t.Brew; var r = Recipe(b.Recipe); t.Brew = null;
            if (b.Ok)
            {
                int q = (int)b.Qual; StoreAdd(PillKey(r.Id, q), b.Out);
                double uy = UY_BREW + (q == 2 ? UY_THUONG : q >= 3 ? UY_CUC : 0); t.Uy += uy; t.CraftExp += EXP_PER_TIER * r.Tier;
                TlLog("dan", $"Mẻ {r.Name} thành: {Js.Num(b.Out)} viên {QUALS[q].Name}, uy vọng +{Js.Num(uy)}.");
                Log($"Lò đan: mẻ {r.Name} đã thành, {Js.Num(b.Out)} viên {QUALS[q].Name}.", "good");
            }
            else
            {
                t.CraftExp += EXP_PER_TIER * r.Tier * EXP_FAIL_K;
                TlLog("dan", $"Mẻ {r.Name} thất bại, mất nguyên liệu.");
                Log($"Lò đan: mẻ {r.Name} thất bại.", "bad");
            }
            while (t.Craft < CRAFT_MAX && t.CraftExp >= EXP_NEED * t.Craft) { t.CraftExp -= EXP_NEED * t.Craft; t.Craft++; TlLog("dan", $"Nghề luyện đan lên cấp {Js.Num(t.Craft)}."); }
        }

        /* ---------------- Trợ giúp ---------------- */

        void TlLog(string kind, string text) => TL.Log.Add(new TlLog { Day = TL.Day, Kind = kind, Text = text });
        void StoreAdd(string key, double n) { if (n > 0) TL.Store[key] = TL.Store[key] + n; }
        bool StoreTake(string key, double n)
        {
            var s = TL.Store; if (!(n > 0) || s[key] < n) return false;
            s[key] = s[key] - n; if (s[key] <= 0) s.Delete(key); return true;
        }
        /// <summary>Số lượng một khóa trong kho Thế Lực</summary>
        public double TlCount(string key) => TL == null ? 0 : TL.Store[key];
        /// <summary>Tổng một loại cây trong kho, mọi bậc</summary>
        double TlHerbAll(string crop) { double n = 0; for (int g = 0; g < GRADES.Length; g++) n += TL.Store[HerbKey(crop, g)]; return n; }

        static void TlClear(TlPlot p) { p.State = "empty"; p.Crop = null; p.Age = 0; p.Sick = 0; p.Stolen = false; }
        /// <summary>Thu một ô chín vào kho theo bậc tuổi; extraP là cơ hội thêm 1 sản lượng; trả số dược liệu</summary>
        int TlReap(TlPlot p, double extraP)
        {
            var c = Crop(p.Crop); int g = GradeOf(p.Age, c.Ripe), n = p.Stolen ? AfterTheft(c.Yield) : c.Yield;
            if (extraP > 0 && TlNext() < extraP) n++;
            StoreAdd(HerbKey(c.Id, g), n); TlClear(p); return n;
        }
        /// <summary>Gieo một ô trống: lấy hạt trong kho, hết hạt thì mua bằng linh thạch nếu được phép mua</summary>
        bool TlSowAt(TlPlot p, TlCropDef c, bool buy)
        {
            if (!StoreTake(SeedKey(c.Id), 1)) { if (!buy || TL.Lt < c.Seed) return false; TL.Lt -= c.Seed; }
            TlClear(p); p.State = "grow"; p.Crop = c.Id; return true;
        }
        /// <summary>Đủ số ô đất theo cấp Thế Lực (ô cũ giữ nguyên)</summary>
        void TlFitPlots() { var t = TL; int need = Level(t.Lvl).Plots; while (t.Plots.Count < need) t.Plots.Add(new TlPlot { Id = t.NextId++, State = "empty" }); }
        void TlNewCandidates()
        {
            var t = TL; t.Candidates = new List<TlDisciple>();
            for (int i = 0; i < CANDIDATES; i++)
            {
                bool f = TlNext() < 0.5;
                t.Candidates.Add(new TlDisciple
                {
                    Id = t.NextId++, Female = f, Name = TlPick(HO) + " " + TlPick(f ? TEN_NU : TEN_NAM),
                    Root = TlInt(STAT_MIN, STAT_MAX), Wit = TlInt(STAT_MIN, STAT_MAX), Body = TlInt(STAT_MIN, STAT_MAX), Loyal = LOYAL_START,
                    Job = JOB_NEW, GiftDay = -1,
                });
            }
        }
        TlPlot TlPlotOf(double id) { if (TL == null) return null; foreach (var p in TL.Plots) if (p.Id == id) return p; return null; }
        TlDisciple TlDisc(double id) { if (TL == null) return null; foreach (var d in TL.Disciples) if (d.Id == id) return d; return null; }

        /// <summary>
        /// Có việc cần người chơi ở Thế Lực (chấm đỏ trên nút HUD): ô chín, ô sâu bệnh, lò trống mà đủ nguyên liệu Hồi Khí Đan, đệ tử sắp
        /// bỏ đi vì trung thành thấp
        /// </summary>
        public bool TlAttention()
        {
            var t = TL; if (t == null) return false;
            foreach (var p in t.Plots) if (p.State == "ripe" || p.State == "sick") return true;
            foreach (var d in t.Disciples) if (d.Loyal < LOYAL_WARN) return true;
            return t.Brew == null && t.Store[HerbKey("thanh_linh_thao", 0)] >= Recipe("hoi_khi_dan").Main.N;
        }

        /* ---------------- Lệnh Linh Điền ---------------- */

        /// <summary>Lý do chung không dùng được Thế Lực; null là dùng được</summary>
        public string TlWhy() => TL != null ? null : $"Thế Lực mở từ cấp {Js.Num(OPEN_LVL)}.";

        /// <summary>Gieo một ô trống: dùng hạt trong kho, hết hạt thì mua bằng linh thạch Thế Lực. Ô chưa có lệnh gieo lại thì nhận luôn loại cây này</summary>
        public string TlSow(double plot, string crop)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); var c = Crop(crop); if (p == null || c == null) return "Không có ô đất hay loại cây này.";
            if (p.State != "empty") return "Ô đất này đang có cây.";
            if (TL.Store[SeedKey(c.Id)] < 1 && TL.Lt < c.Seed) return $"Hết hạt {c.Name}, mua cần {Js.Num(c.Seed)} linh thạch.";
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
            var c = Crop(p.Crop); int g = GradeOf(p.Age, c.Ripe), n = TlReap(p, 0);
            TlLog("dien", $"Thu {n} {c.Name} ({GRADES[g].Name})."); TlTouch(); return null;
        }

        /// <summary>Thu mọi ô chín; trả số ô đã thu</summary>
        public int TlHarvestAll()
        {
            if (TL == null) return 0; int n = 0;
            foreach (var p in TL.Plots) if (p.State == "ripe" && TlHarvest(p.Id) == null) n++;
            return n;
        }

        /// <summary>Lệnh của ô cho đệ tử trồng trọt: loại cây gieo lại (null là không gieo), bậc thu hoạch 0..3</summary>
        public string TlSetOrder(double plot, string crop, int grade)
        {
            var w = TlWhy(); if (w != null) return w;
            var p = TlPlotOf(plot); if (p == null) return "Không có ô đất này.";
            if (crop != null && Crop(crop) == null) return "Không có loại cây này.";
            p.OrderCrop = crop; p.OrderGrade = Math.Max(0, Math.Min(GRADES.Length - 1, grade)); TlTouch(); return null;
        }

        /// <summary>Công tắc cho đệ tử tự mua hạt khi hết</summary>
        public void TlSetAutoBuy(bool on) { if (TL == null || TL.AutoBuy == on) return; TL.AutoBuy = on; TlTouch(); }

        /// <summary>Mua n hạt vào kho</summary>
        public string TlBuySeed(string crop, int n)
        {
            var w = TlWhy(); if (w != null) return w;
            var c = Crop(crop); if (c == null || n < 1) return "Không có loại hạt này.";
            if (TL.Lt < c.Seed * n) return $"Cần {Js.Num(c.Seed * n)} linh thạch.";
            TL.Lt -= c.Seed * n; StoreAdd(SeedKey(c.Id), n); TlTouch(); return null;
        }

        /* ---------------- Lệnh Luyện Đan ---------------- */

        /// <summary>Thưởng phụ luyện: ngộ tính ÷ 20 (làm tròn xuống) của người phụ luyện giỏi nhất không bị thương</summary>
        public double TlHelpBonus()
        {
            if (TL == null) return 0; double best = 0;
            foreach (var d in TL.Disciples) if (d.Job == "phu" && d.Hurt <= 0) best = Math.Max(best, Math.Floor(d.Wit / HELP_DIV));
            return best;
        }

        /// <summary>Tỷ lệ thành công (%) và xác suất từng phẩm (Hạ, Trung, Thượng, Cực) của một mẻ nếu khai lò lúc này</summary>
        public (double rate, double[] quals) TlOdds(string recipe, int grade, string fire)
        {
            var r = Recipe(recipe); var f = Fire(fire); var q = new double[QUALS.Length];
            if (TL == null || r == null || f == null || grade < 0 || grade >= GRADES.Length) return (0, q);
            double rate = Math.Max(RATE_MIN, Math.Min(RATE_MAX, RATE_BASE + RATE_PER_LVL * (TL.Craft - r.Tier) + f.Rate + FURNACES[(int)TL.Furnace - 1].Bonus + TlHelpBonus()));
            double bas = QUAL_PER_LVL * TL.Craft + f.Pts + GRADES[grade].QualPts;
            for (int i = 1; i <= QUAL_ROLL; i++) q[QualOf(i + bas)] += 1.0 / QUAL_ROLL;
            return (rate, q);
        }

        /// <summary>Lý do chưa khai lò được mẻ này; null là được</summary>
        public string TlBrewWhy(string recipe, int grade, string fire)
        {
            var w = TlWhy(); if (w != null) return w;
            var r = Recipe(recipe); if (r == null) return "Không có đan phương này.";
            if (TL.Brew != null) return "Lò đang luyện một mẻ khác.";
            if (!TL.Recipes.Contains(r.Id)) return $"Chưa học đan phương {r.Name}.";
            if (TL.Craft < r.Tier) return $"Cần nghề luyện đan cấp {r.Tier}.";
            if (Fire(fire) == null) return "Chọn hỏa hầu.";
            if (grade < 0 || grade >= GRADES.Length) return "Chọn bậc chủ dược.";
            var mc = Crop(r.Main.Crop);
            if (TL.Store[HerbKey(mc.Id, grade)] < r.Main.N) return $"Thiếu {r.Main.N} {mc.Name} bậc {GRADES[grade].Name}.";
            foreach (var o in r.Others) { var oc = Crop(o.Crop); if (TlHerbAll(oc.Id) < o.N) return $"Thiếu {o.N} {oc.Name}."; }
            return null;
        }

        /// <summary>
        /// Khai lò: lấy nguyên liệu (chủ dược đúng bậc đã chọn, nguyên liệu phụ bậc thấp nhất trước), quyết định luôn kết quả và phẩm (mục 2.2),
        /// lò bận tới khi đủ số ngày
        /// </summary>
        public string TlBrewStart(string recipe, int grade, string fire)
        {
            var why = TlBrewWhy(recipe, grade, fire); if (why != null) return why;
            var r = Recipe(recipe); var f = Fire(fire);
            StoreTake(HerbKey(r.Main.Crop, grade), r.Main.N);
            foreach (var o in r.Others)
            {
                int left = o.N;
                for (int g = 0; g < GRADES.Length && left > 0; g++) { int take = (int)Math.Min(left, TL.Store[HerbKey(o.Crop, g)]); if (take > 0) { StoreTake(HerbKey(o.Crop, g), take); left -= take; } }
            }
            var (rate, _) = TlOdds(recipe, grade, fire);
            bool ok = TlNext() * 100 < rate;
            double pts = Math.Floor(TlNext() * QUAL_ROLL) + 1 + QUAL_PER_LVL * TL.Craft + f.Pts + GRADES[grade].QualPts;
            TL.Brew = new TlBrew { Recipe = r.Id, Fire = f.Id, Days = r.Days, Ok = ok, Qual = QualOf(pts), Out = r.Out, Grade = grade };
            TlLog("dan", $"Khai lò {r.Name}, {f.Name}, chủ dược {GRADES[grade].Name}: {r.Days} ngày."); TlTouch();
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
            if (TL.Lt < r.Buy) return $"Cần {Js.Num(r.Buy)} linh thạch.";
            TL.Lt -= r.Buy; TL.Recipes.Add(r.Id); TlLog("dan", $"Học đan phương {r.Name}."); TlTouch(); return null;
        }

        /// <summary>Nâng lò lên cấp kế</summary>
        public string TlUpgradeFurnace()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Furnace >= FURNACES.Length) return "Lò đã cấp cao nhất.";
            var f = FURNACES[(int)TL.Furnace]; if (f.Locked) return $"Lò cấp {f.Lvl} chưa mở.";
            if (TL.Lt < f.Price) return $"Cần {Js.Num(f.Price)} linh thạch.";
            TL.Lt -= f.Price; TL.Furnace = f.Lvl; TlLog("dan", $"Nâng lò lên cấp {f.Lvl}."); TlTouch(); return null;
        }

        /// <summary>Giao diện nối tu vi, đột phá (the-luc.md mục 4.5, mục 0): game chưa có cảnh giới nên để trống, đan chưa có công dụng này</summary>
        public void TlAddCultivation(double tuVi) { }
        public void TlBreakthroughBonus(double pct) { }

        /* ---------------- Lệnh Thế Lực, đệ tử ---------------- */

        /// <summary>Lý do chưa lên cấp Thế Lực được; null là được</summary>
        public string TlLevelUpWhy()
        {
            var w = TlWhy(); if (w != null) return w;
            if (TL.Lvl >= LEVELS.Length) return "Thế Lực đã cấp cao nhất.";
            var n = LEVELS[(int)TL.Lvl]; if (n.Locked) return $"Thế Lực cấp {n.Lvl} chưa mở.";
            if (TL.Uy < n.Uy) return $"Cần {Js.Num(n.Uy)} uy vọng.";
            if (TL.Lt < n.Fee) return $"Cần {Js.Num(n.Fee)} linh thạch.";
            return null;
        }

        /// <summary>Lên cấp Thế Lực: trả phí, uy vọng giữ nguyên, thêm ô đất</summary>
        public string TlLevelUp()
        {
            var why = TlLevelUpWhy(); if (why != null) return why;
            var n = LEVELS[(int)TL.Lvl]; TL.Lt -= n.Fee; TL.Lvl = n.Lvl; TlFitPlots();
            TlLog("the_luc", $"Thế Lực lên cấp {n.Lvl}: {n.Plots} ô đất, tối đa {n.Disciples} đệ tử.");
            Log($"Thế Lực lên cấp {n.Lvl}.", "good"); TlTouch(); return null;
        }

        /// <summary>Chiêu mộ một ứng viên (ở NPC chiêu mộ trong thành): trả phí, +uy vọng, vào làm việc mặc định</summary>
        public string TlRecruit(double candidate)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TL.Candidates.Find(x => x.Id == candidate); if (d == null) return "Ứng viên này không còn.";
            var lv = Level(TL.Lvl); if (TL.Disciples.Count >= lv.Disciples) return $"Thế Lực cấp {lv.Lvl} nhận tối đa {lv.Disciples} đệ tử.";
            double fee = RecruitFee(d.Root, d.Wit, d.Body); if (TL.Lt < fee) return $"Cần {Js.Num(fee)} linh thạch.";
            TL.Lt -= fee; TL.Candidates.Remove(d); TL.Disciples.Add(d); TL.Uy += UY_RECRUIT;
            TlLog("detu", $"Chiêu mộ {d.Name}, uy vọng +{Js.Num(UY_RECRUIT)}."); TlTouch(); return null;
        }

        /// <summary>NPC chiêu mộ (TheLuc.RECRUITERS) ở map đang đứng; null nếu map này không có</summary>
        public NpcDef TlRecruiterHere() { foreach (var id in RECRUITERS) { var n = NpcHere(id); if (n != null) return n; } return null; }
        /// <summary>Đang đứng cạnh NPC chiêu mộ (giao diện chỉ cho chiêu mộ ở đó)</summary>
        public bool TlNearRecruiter() { var n = TlRecruiterHere(); return n != null && NearNpc(n.Id); }

        /// <summary>Cho đệ tử rời đi (không mất gì; ô đất giữ nguyên)</summary>
        public string TlDismiss(double id)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có đệ tử này.";
            TL.Disciples.Remove(d); TlLog("detu", $"Cho {d.Name} rời Thế Lực."); TlTouch(); return null;
        }

        /// <summary>Giao việc: có hiệu lực từ ngày sau</summary>
        public string TlSetJob(double id, string job)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có đệ tử này."; if (Job(job) == null) return "Không có việc này.";
            d.NextJob = job == d.Job ? null : job; TlTouch(); return null;
        }

        /// <summary>Lý do chưa thưởng đan cho đệ tử này được; null là được</summary>
        public string TlGiftWhy(double id, string key)
        {
            var w = TlWhy(); if (w != null) return w;
            var d = TlDisc(id); if (d == null) return "Không có đệ tử này.";
            var (rid, q) = Split(key); var r = Recipe(rid); if (r == null || q < 0) return "Chỉ thưởng được đan.";
            if (TL.Store[key] < 1) return "Kho không còn đan này.";
            if (d.GiftDay >= 0 && TL.Day - d.GiftDay < GIFT_DAYS) return $"{d.Name} vừa được thưởng, {Js.Num(GIFT_DAYS - (TL.Day - d.GiftDay))} ngày nữa mới thưởng tiếp.";
            return null;
        }

        /// <summary>Thưởng một viên đan trong kho cho đệ tử: cộng trung thành theo loại đan, tối đa 100</summary>
        public string TlGift(double id, string key)
        {
            var why = TlGiftWhy(id, key); if (why != null) return why;
            var d = TlDisc(id); var r = Recipe(Split(key).id);
            StoreTake(key, 1); d.Loyal = Math.Min(LOYAL_MAX, d.Loyal + r.Gift); d.GiftDay = TL.Day;
            TlLog("detu", $"Thưởng {d.Name} một viên {r.Name}, trung thành +{Js.Num(r.Gift)}."); TlTouch(); return null;
        }

        /* ---------------- Kho ---------------- */

        /// <summary>Bán n món trong kho lấy linh thạch Thế Lực (giá gốc nhân hệ số bậc, phẩm)</summary>
        public string TlSell(string key, double n)
        {
            var w = TlWhy(); if (w != null) return w;
            double price = SellPrice(key); if (price <= 0) return "Món này không bán được.";
            if (!(n >= 1) || TL.Store[key] < n) return "Kho không đủ số lượng.";
            StoreTake(key, n); TL.Lt += price * n; TlLog("kho", $"Bán {Js.Num(n)} {ItemName(key)}, được {Js.Num(price * n)} linh thạch."); TlTouch(); return null;
        }

        /* ---------------- Đan trong túi nhân vật ---------------- */

        /// <summary>Lý do chưa dùng được viên đan Thế Lực này trong túi; null là dùng được</summary>
        public string TlUseWhy(string id)
        {
            var (r, q) = BagSplit(id); if (r == null) return "Không có món này.";
            var look = TheLuc.Look(id);
            if (C.Mats[id] < 1) return "Không có " + look.Name + " trong hành trang.";
            if (r != "hoi_khi_dan") return look.Name + " chưa có công dụng với nhân vật.";
            if (Dead) return "Đang trọng thương.";
            if (MpCd > 0) return $"Thuốc nội lực đang hồi, chờ {Js.Num(Math.Ceiling(MpCd))} giây.";
            if (Player.Mp >= Player.St.MpMax) return "Nội lực đang đầy.";
            return null;
        }

        /// <summary>Dùng một viên Hồi Khí Đan trong túi: hồi phần nội lực theo phẩm, chung hồi chiêu với bình nội lực</summary>
        public bool TlUse(string id)
        {
            if (TlUseWhy(id) != null) return false;
            var (_, q) = BagSplit(id); var p = Player;
            C.Mats[id] = C.Mats[id] - 1; if (C.Mats[id] <= 0) C.Mats.Delete(id);
            p.Mp = Math.Min(p.St.MpMax, p.Mp + p.St.MpMax * MpRestore(q)); MpCd = MpCdMax = MP_CD;
            TlTouch(); return true;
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
            TlLog("kho", $"Lấy {Js.Num(n)} {ItemName(key)} ra túi."); TlTouch(); return null;
        }
    }
}
