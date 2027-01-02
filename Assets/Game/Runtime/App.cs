using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using BotT = LacKiem.Bot.Bot;
using ETouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TPhase = UnityEngine.InputSystem.TouchPhase;
using CharT = LacKiem.Sim.Char;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Port của src/main.ts: MonoBehaviour duy nhất giữ Game. Nhịp sim 0,05 giây bằng bộ tích lũy thời gian thật,
    /// tối đa 5 nhịp mỗi khung; mỗi nhịp Game.Tick → Bot.Tick → phân phát sự kiện → xóa sự kiện.
    /// </summary>
    public sealed class App : MonoBehaviour
    {
        public const double DT = 0.05;
        const int MAX_STEPS = 5;
        const float SAVE_EVERY = 30;

        public Game G { get; private set; }
        public BotT B { get; private set; }
        /// <summary>Tần suất chat của bot giang hồ (Cài đặt: 0 tắt, 0,35 ít, 1 vừa); lưu ở PlayerPrefs, không đụng save</summary>
        public double GhChat
        {
            get => PlayerPrefs.GetFloat("lk_gh_chat", 1f);
            set { PlayerPrefs.SetFloat("lk_gh_chat", (float)value); PlayerPrefs.Save(); if (G != null) G.GhChatK = value; }
        }
        /// <summary>
        /// Cài đặt "Tự chọn mục tiêu trong tầm chiêu" (chủ dự án chốt 02/01/2027), mặc định bật; lưu ở PlayerPrefs theo máy, không đụng save.
        /// Bật: chiêu quay về mục tiêu đang khóa hay con gần nhất trong tầm chiêu (Game.AimInRange), không có ai thì tung theo hướng mặt.
        /// Tắt: mọi chiêu tung theo hướng mặt, không nhắm mục tiêu khóa hay quái trong tầm, không chạy theo ai (UseSkillId)
        /// </summary>
        public static bool AutoAim
        {
            get => PlayerPrefs.GetInt("lk_tu_nham", 1) != 0;
            set { PlayerPrefs.SetInt("lk_tu_nham", value ? 1 : 0); PlayerPrefs.Save(); }
        }
        public WorldView View { get; private set; }
        public Hud Hud { get; private set; }
        /// <summary>Đồng bộ save giữa các máy (Web/worker/README.md); tắt khi soi tự động</summary>
        public SaveSync Sync { get; private set; }
        public bool Running { get; private set; }
        public int Slot = 0;

        double acc;
        float saveT;
        Vector2? hold; float holdT;
        /// <summary>Phím tắt chiêu, cùng thứ tự với Game.HOTKEYS</summary>
        static readonly Key[] HOTKEYS = { Key.Q, Key.W, Key.E, Key.R, Key.A, Key.S, Key.D, Key.F, Key.Z, Key.X, Key.C };
        /// <summary>
        /// Phím của 8 ô phím tắt vật phẩm dưới khung chat, cùng thứ tự với OVatPham.KEYS: 1 tới 8 hàng số trên bàn phím, không tính bàn phím số
        /// (chủ dự án chốt 29/12/2026)
        /// </summary>
        static readonly Key[] ITEM_KEYS = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8 };

        public static double NowMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        void Awake()
        {
            Application.runInBackground = true;
            // Mức đồ họa, cảm ứng: đọc một lần trước khi dựng WorldView, Hud
            Quality.Init();
            Application.targetFrameRate = Quality.FrameRate;
            if (!EnhancedTouchSupport.enabled) EnhancedTouchSupport.Enable();
            Slot = DevShot.Setup(this, Slot);
            Sync = gameObject.AddComponent<SaveSync>(); Sync.Init(this, GetComponent<DevShot>() == null && !Application.isBatchMode);
            View = new GameObject("WorldView").AddComponent<WorldView>();
            View.transform.SetParent(transform, false);
            Hud = new GameObject("Hud").AddComponent<Hud>();
            Hud.transform.SetParent(transform, false);
        }

        /// <summary>Bản build chờ gói tranh đồ tải xong rồi mới dựng game (ItemArt.Load); Editor đọc tranh thẳng từ dự án nên vào ngay</summary>
        void Start()
        {
            // Bảng đồ JX2 phải có trước khi nạp save (Game đổi đồ cũ sang đồ JX2 lúc dựng)
            if (Application.isEditor) { UI.ItemArt.LoadJx2Local(); Begin(); } else StartCoroutine(BeginWithArt());
        }

        System.Collections.IEnumerator BeginWithArt()
        {
            yield return UI.ItemArt.LoadJx2();
            yield return UI.ItemArt.Load();
            yield return Jx2Anims.Load();
            yield return Jx2Closet.Load();
            yield return Jx2NpcKit.Load();
            Begin();
        }

        /// <summary>Lần dựng App kế tiếp mở màn chọn nhân vật dù chỉ có một nhân vật (Đổi nhân vật trong Cài đặt)</summary>
        static bool pickNext;

        /// <summary>
        /// Chọn ô nhân vật (chủ dự án 23/12/2026: nhiều nhân vật cùng một tài khoản): đếm ô có nhân vật trong máy và trên server (đã đăng
        /// nhập đồng bộ); đúng một ô thì vào thẳng như trước, không ô nào hoặc từ hai ô thì mở màn chọn (CharSelect). Soi tự động vào thẳng
        /// ô DevShot đặt.
        /// </summary>
        void Begin()
        {
            var ds = GetComponent<DevShot>();
            // Chụp màn chọn nhân vật (DevShot -lk-charsel): không nạp ô lưu nào, không dựng Game; DevShot tự mở màn chọn với nhân vật giả
            if (ds != null && ds.CharSel) { ds.BeginCharSel(); return; }
            if (ds != null) { BeginSlot(); return; }
            StartCoroutine(ChooseSlot());
        }

        System.Collections.IEnumerator ChooseSlot()
        {
            Newtonsoft.Json.Linq.JArray remote = null;
            if (Sync.Active) yield return Sync.FetchList(r => remote = r);
            int only = -1, n = 0;
            for (int i = 0; i < SaveStore.SLOTS; i++)
            {
                bool has = SaveStore.Peek(i) != null;
                if (!has && remote != null) foreach (var t in remote) if (t is Newtonsoft.Json.Linq.JObject o && o.Value<int>("slot") == i) has = true;
                if (has) { n++; only = i; }
            }
            bool pick = pickNext; pickNext = false;
            if (n == 1 && !pick) { Slot = only; BeginSlot(); yield break; }
            UI.CharSelect.Show(this, remote, s => { Slot = s; BeginSlot(); });
        }

        /// <summary>Đã đăng nhập đồng bộ thì so ô đã chọn với bản trên server trước (có thể kéo về hoặc hỏi giữ bản nào), rồi mới nạp save</summary>
        void BeginSlot()
        {
            Sync.UseSlot(Slot);
            if (Sync.Active) StartCoroutine(Sync.BeforeLoad(BeginLocal)); else BeginLocal();
        }

        /// <summary>Nạp save của ô đã chọn; không có thì mở màn tạo nhân vật (soi tự động bằng DevShot thì tạo ngay Tân Thủ mặc định)</summary>
        void BeginLocal()
        {
            var c = SaveStore.Load(Slot, NowMs());
            if (c != null) { Enter(c, false); return; }
            if (GetComponent<DevShot>() != null) { Create("Thiếu hiệp", "nam"); return; }
            NewCharScreen.Show(transform, Create);
        }

        void Create(string name, string gender) =>
            Enter(Chars.NewChar(name, new NewLook { Species = "cao", Gender = gender }, BotConfig.DefaultBot(), NowMs()), true);

        /// <summary>Dựng Game, auto, thế giới, HUD cho nhân vật c rồi chạy</summary>
        void Enter(CharT c, bool fresh)
        {
            var now = NowMs();
            // Rời game lúc auto đang bật: chạy bù thời gian vắng mặt (c.Seen là lúc ghi save gần nhất)
            double away = !fresh && c.BotOn && c.Seen > 0 ? (now - c.Seen) / 1000 : 0;
            int seed = (int)(DateTime.UtcNow.Ticks % 1000000000L);
            G = new Game(c, seed);
            // Giang hồ 100 người chơi ảo (Sim/Game.GiangHo.cs): chỉ bật trong game, sim và test để tắt; số bot hiện thân theo mức đồ họa
            G.GhOn = true; G.GhViewCap = Quality.Low ? 10 : 24; G.OffViewCap = Quality.Low ? 12 : 36; G.GhChatK = GhChat;
            // Boss thế giới hai đợt mỗi ngày theo giờ thật (Sim/Game.WorldBoss.cs), boss sư môn 10 giờ, 22 giờ (Sim/Game.BossSuMon.cs): như giang
            // hồ, chỉ bật trong game
            G.WbOn = true;
            G.BsmOn = true;
            G.LhOn = true;
            // Quân Đoàn của Thế Lực Ba Phe (Sim/Game.BaPheHd.cs): sim, test để tắt
            G.QdOn = true;
            G.HkOn = true;
            // Thời trang: phát Tủ áo Thiên Biến Tiếu lần đầu như lúc đăng nhập của server (sim, test không có)
            G.TtLogin();
            // Sát khí: offline từ lần ghi save trước trừ 1 ô mỗi 360 giây như engine lúc nạp nhân vật; thời gian chạy bù cũng tính như offline
            // (Sim/Game.SatKhi.cs, chủ dự án 27/12/2026)
            // Tam Thanh Hoàn, Lục Thần Hoàn: thời gian rời mạng đổi ra điểm sư môn, danh vọng (Sim/Game.UyThac.cs)
            if (!fresh && c.Seen > 0) { G.SkOffline((now - c.Seen) / 1000); G.UtOffline((now - c.Seen) / 1000); }
            B = new BotT(G);
            G.Events.Clear();
            c.Epoch = Math.Max(c.Epoch, now);
            View.Bind(this);
            Hud.Bind(this);
            acc = 0; Running = true; lastFrameMs = now;
            if (c.BotOn) B.Start();
            if (away > Economy.OFFLINE_MIN) StartCoroutine(CatchUp(Math.Min(away, Economy.OFFLINE_MAX)));
            // Ủy thác luyện mật tịch (Sim/Game.UyThacMt.cs): rời game lúc đang tọa thiền thì Game đã ngồi lại theo save, luyện bù thời gian vắng
            // mặt bằng Bạch Câu Hoàn. Auto bật thì không ngồi được nên không tới đây
            else if (!fresh && G.Meditating && c.Seen > 0 && (now - c.Seen) / 1000 > Jx2Books.AWAY_GAP) MedAwayGo((now - c.Seen) / 1000);
            if (fresh)
            {
                // Thế giới JX2: Dã Tẩu giao luôn việc Tân thủ đầu tiên (Game.StartNewbie), bấm dòng nhiệm vụ trên bảng theo dõi là tự tìm đường
                bool tt = G.StartNewbie(); Save();
                Hud.Line(tt ? $"Chào mừng tới {World.MAP[c.Map]?.Name}. {Quests.NpcName(QuestsJx2.GIVER)} đã giao việc Tân thủ đầu tiên: bấm dòng nhiệm vụ bên trái là tự tìm đường. Ra bãi quái thì bấm Space cho auto tự đánh và nhặt đồ."
                    : "Chào mừng tới Lạc Hà Trấn. Bấm Trưởng trấn Lâm Bá để nhận việc. Ra bãi quái thì bấm Space cho auto tự đánh và nhặt đồ.", "quest");
            }
        }

        public void Save()
        {
            // Đang thử võ công thì không ghi: save giữ nguyên bản trước khi thử
            if (!Running || G == null || G.Testing != null || catching) return;
            // Đồng hồ giờ thật chỉ tiến
            var now = NowMs(); G.C.Epoch = Math.Max(G.C.Epoch, now); G.C.Seen = now;
            SaveStore.Save(Slot, G.C);
        }

        /// <summary>
        /// Đổi nhân vật (Cài đặt, tab Dữ liệu): lưu, đẩy lên server nếu đã đăng nhập đồng bộ (chờ xong), rồi dựng lại App mở màn chọn
        /// nhân vật. Tạo nhân vật mới và xóa nhân vật làm ở màn chọn.
        /// </summary>
        public void SwitchCharacter()
        {
            if (G != null && G.Testing != null) { Hud.Toast("Đang thử võ công. Thoát thử rồi mới đổi nhân vật."); return; }
            StartCoroutine(SwitchRoutine());
        }

        System.Collections.IEnumerator SwitchRoutine()
        {
            Save();
            if (Sync.Active) { Hud.Toast("Đang đồng bộ trước khi đổi nhân vật…"); yield return Sync.Flush(); }
            pickNext = true;
            Reload();
        }

        /// <summary>
        /// Dựng lại App từ đầu (WorldView, Hud là con của App nên đi theo) và nạp lại save của ô đang chơi. Dùng sau khi tạo nhân vật
        /// mới, và sau khi đồng bộ kéo bản trên server ghi đè file save (không ghi save trong lúc này: Running tắt trước).
        /// </summary>
        public void Reload()
        {
            Running = false;
            int slot = Slot;
            var go = new GameObject("LacKiem"); DontDestroyOnLoad(go);
            Destroy(gameObject);
            go.AddComponent<App>().Slot = slot;
        }

        void OnApplicationQuit() { Save(); Sync?.PushNow(); }
        void OnApplicationPause(bool paused) { if (paused) { Save(); Sync?.PushNow(); } }
        void OnApplicationFocus(bool focus) { if (!focus) { Save(); Sync?.PushNow(); } }

        /* ---------- Vòng lặp ---------- */
        void Step()
        {
            var g = G; long t = Perf.Now(); g.Tick(DT); Perf.Check("Game.Tick", t);
            t = Perf.Now(); B.Tick(DT); Perf.Check("Bot.Tick", t);
            var ev = g.Events;
            for (int i = 0; i < ev.Count; i++)
            {
                var e = ev[i];
                B.OnEvent(e);
                t = Perf.Now(); View.OnEvent(e); Perf.Check("WorldView.OnEvent", e.T, t);
                Hud.OnEvent(e);
                Jx2FxView.OnEvent(e, G);
                // Auto chỉ đánh và nhặt thì tới chỗ NPC vẫn mở bảng nói chuyện (nhiệm vụ làm bằng tay)
                // Bàn đổi thưởng chiến trường (lệnh chat "ctdoi"), cửa hàng đổi Cổ Linh Thạch, tiệm Diệu Dương, Thiên Cung (dùng món) là người chơi tự
                // gọi nên luôn mở
                if (e is NpcEvent n && (n.Id == ChienTruong.AWARD_NPC || n.Id == TrangBiBo.CL_SHOP || TrangBiBoDd.ItemShop(n.Id) || ((!B.On || !G.C.Bot.AutoQuest) && !(Hud.SonMon != null && Hud.SonMon.On)))) Talk(n.Id);
            }
            ev.Clear();
        }

        /* ---------- Chạy bù thời gian vắng mặt (ủy thác rời mạng) ---------- */
        bool catching, catchStop; double lastFrameMs;

        /// <summary>
        /// Mô phỏng thật `sec` giây game với auto, không vẽ: mỗi khung chạy nhịp trong khoảng 40 ms rồi nhường cho trình duyệt, có bảng
        /// tiến độ và nút dừng. Đồng hồ giờ thật lùi về lúc rời đi để ngày theo GMT+7 qua đúng lúc. Auto tự tắt giữa chừng (chết liên
        /// tiếp) thì dừng ở đó. Xong thì dựng lại cảnh theo map đang đứng và hiện bảng tổng kết.
        /// Từ 19/12/2026 chạy bù tiêu quỹ thời gian ủy thác (người chơi bấm "Dùng" viên Bạch Câu Hoàn trong Túi đồ để nạp quỹ): mỗi
        /// nhịp gọi Game.SpendOffline, trả 0 (hết quỹ) thì dừng ở đó; khác 0 thì đó là hệ số kinh nghiệm của nhịp (1,5 trong quỹ của
        /// Đại Bạch Câu Hoàn), đặt vào Game.XpMul rồi mới chạy nhịp. Quỹ bằng 0 thì không chạy bù, chỉ báo một dòng. Kết thúc kiểu nào cũng trả XpMul về 1. Auto chạy lúc game đang mở
        /// thì vẫn miễn phí.
        /// </summary>
        System.Collections.IEnumerator CatchUp(double sec)
        {
            // Đang đứng trong thành thì auto chỉ chờ (không làm nhiệm vụ), chạy bù vô ích
            if (catching || G == null || (G.Town && !G.C.Bot.AutoQuest)) yield break;
            double left = G.OfflineLeft();
            if (left < 1)
            {
                const string none = "Chưa dùng Bạch Câu Hoàn nên auto không đánh thay lúc rời game. Mua ở Ngự Các rồi mở Túi đồ bấm Dùng.";
                Hud.Line(none, "bad"); Hud.Toast(none);
                yield break;
            }
            sec = Math.Min(sec, left);
            catching = true; catchStop = false;
            var g = G; var b = B; double l0 = g.C.Lvl, money0 = g.C.Money, usedDai = 0, usedPill = 0; long total = (long)(sec / DT), i = 0; int rare = 0; bool spent = false;
            b.ResetSession();
            g.C.Epoch = NowMs() - sec * 1000;
            Hud.CatchShow(() => catchStop = true);
            var sw = new System.Diagnostics.Stopwatch();
            // Chạy bù không tính ngày Thế Lực (docs/thiet-ke/the-luc.md mục 0: chỉ chạy lúc game đang mở)
            g.Away = true;
            try
            {
                while (i < total && !catchStop && Running && b.On && !spent)
                {
                    sw.Restart();
                    while (i < total && sw.ElapsedMilliseconds < 40 && b.On)
                    {
                        double mul = g.SpendOffline(DT);
                        if (mul == 0) { spent = true; break; }
                        if (mul != g.XpMul) g.SetXpMul(mul);
                        if (mul == Economy.OFFLINE_DAI_XP || mul == MonPhoBan.TIEN_XP) usedDai += DT; else usedPill += DT;
                        g.Tick(DT); b.Tick(DT);
                        var ev = g.Events;
                        for (int k = 0; k < ev.Count; k++) { var e = ev[k]; b.OnEvent(e); if (e is LootEvent le && le.Kind == "item" && le.Q >= 2) rare++; }
                        ev.Clear(); i++;
                    }
                    Hud.CatchProgress((float)i / Math.Max(1, total), $"{Fmt.Dur(i * DT)} trên {Fmt.Dur(sec)}. Cấp {Fmt.Num(g.C.Lvl)}, hạ {Fmt.Num(b.Sess.Kills)} quái.");
                    yield return null;
                }
            }
            finally { g.SetXpMul(1); g.Away = false; }
            var s = b.Sess;
            g.C.Epoch = Math.Max(g.C.Epoch, NowMs());
            View.OnEvent(new MapEvent { Id = g.Map.Def.Id });
            acc = 0; lastFrameMs = NowMs(); catching = false;
            Save();
            double leftNow = g.OfflineLeft(out double leftDai);
            Hud.CatchDone($"Auto đã chạy {Fmt.Dur(i * DT)}" + (!b.On ? ", rồi tự tắt" : leftNow < 1 ? ", rồi hết thời gian ủy thác" : ""), new[]
            {
                ("Cấp", l0 == g.C.Lvl ? Fmt.Num(l0) : $"{Fmt.Num(l0)} lên {Fmt.Num(g.C.Lvl)}"),
                ("Kinh nghiệm", Fmt.Short(s.Xp)),
                ("Tiền", Fmt.Money(Math.Max(0, g.C.Money - money0))),
                ("Quái đã hạ", Fmt.Num(s.Kills)),
                ("Trọng thương", Fmt.Num(s.Deaths)),
                ("Đồ hiếm trở lên", Fmt.Num(rare)),
                ("Đã dùng", usedDai > 0 && usedPill > 0 ? $"Đại {Fmt.Dur(usedDai)}, thường {Fmt.Dur(usedPill)}" : usedDai > 0 ? $"Đại Bạch Câu Hoàn {Fmt.Dur(usedDai)}" : $"Bạch Câu Hoàn {Fmt.Dur(usedPill)}"),
                ("Thời gian ủy thác còn", leftNow < 1 ? "hết" : leftDai >= 1 ? $"{Fmt.Dur(leftNow)} (Đại {Fmt.Dur(leftDai)})" : Fmt.Dur(leftNow)),
            });
        }

        /* ---------- Ủy thác luyện mật tịch (Sim/Game.UyThacMt.cs) ---------- */
        const string MED_NONE = "Chưa dùng Bạch Câu Hoàn nên rời game không luyện tiếp mật tịch. Mua ở Ngự Các rồi mở Túi đồ bấm Dùng.";

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int LkHidden();
        /// <summary>Trang đang ẩn (tab nền, khóa máy) mà trình duyệt vẫn chạy khung; lớp tuyết (UI.Snow) cũng đọc để đứng yên</summary>
        internal static bool PageHidden() { try { return LkHidden() != 0; } catch (Exception) { return false; } }
#else
        internal static bool PageHidden() => false;
#endif

        /// <summary>
        /// Luyện bù sec giây vắng mặt lúc đang tọa thiền: từ OFFLINE_MIN giây thì chạy qua bảng chạy bù (MedCatchUp), ngắn hơn thì tính liền rồi
        /// báo một dòng. Trả true khi đã mở bảng chạy bù (khung này không chạy nhịp nữa)
        /// </summary>
        bool MedAwayGo(double sec)
        {
            sec = Math.Min(sec, Economy.OFFLINE_MAX);
            if (sec > Economy.OFFLINE_MIN) { StartCoroutine(MedCatchUp(sec)); return true; }
            var r = G.MedAway(sec); if (r == null) return false;
            if (r.NoPill) Hud.Toast(MED_NONE);
            else if (r.Done > 0) Hud.Line($"Ủy thác luyện mật tịch {Fmt.Dur(r.Done)} lúc vắng mặt, {MedGain(r)}, tốn {Fmt.Dur(r.Used)} Bạch Câu Hoàn.", "info");
            return false;
        }

        static string MedGain(MedAwayRun r) => r.Layer > 0 ? $"nạp {Fmt.Num(r.Pts)} lịch luyện" : $"thêm {Fmt.Num(r.Pts)} điểm luyện";

        /// <summary>
        /// Bảng chạy bù cho ủy thác luyện mật tịch: tính rất nhanh nên chia khoảng 90 khung để thấy tiến độ và kịp bấm "Dừng ở đây" (phần chưa
        /// chạy không tiêu Bạch Câu Hoàn, nhân vật vẫn ngồi). Không có thời gian Bạch Câu Hoàn thì Game cho đứng dậy, chỉ báo. Xong thì hiện bảng
        /// tổng kết: cuốn, điểm luyện, cấp, tu vi, Bạch Câu Hoàn đã dùng và còn lại
        /// </summary>
        System.Collections.IEnumerator MedCatchUp(double sec)
        {
            if (catching || G == null) yield break;
            var g = G; var r = g.MedAwayBegin(sec); if (r == null) yield break;
            if (r.NoPill) { Hud.Toast(MED_NONE); yield break; }
            catching = true; catchStop = false;
            Hud.CatchShow(() => catchStop = true, "Đang ủy thác luyện mật tịch");
            double per = Math.Max(60, r.Total / 90);
            try
            {
                while (!r.Over && Running)
                {
                    if (catchStop) { g.MedAwayStop(r); break; }
                    g.MedAwayStep(r, per);
                    var ev = g.Events; for (int k = 0; k < ev.Count; k++) if (ev[k] is LogEvent) Hud.OnEvent(ev[k]);
                    ev.Clear();
                    Hud.CatchProgress((float)(r.Done / Math.Max(1e-9, r.Total)), $"{Fmt.Dur(r.Done)} trên {Fmt.Dur(r.Total)}, {MedGain(r)}.");
                    yield return null;
                }
            }
            finally { catching = false; }
            acc = 0; lastFrameMs = NowMs();
            Save();
            double left = g.OfflineLeft(out double leftDai);
            bool cv = r.Layer > 0;
            var rows = new List<(string, string)> { ("Mật tịch", cv ? $"{r.Book}, tầng {r.Layer} Chân Võ" : r.Book) };
            rows.Add((cv ? "Lịch luyện đã nạp" : "Điểm luyện", Fmt.Num(r.Pts)));
            if (cv) rows.Add(("Lần gieo", r.Ups > 0 ? $"{Fmt.Num(r.Feeds)}, lên cấp {Fmt.Num(r.Ups)} lần" : Fmt.Num(r.Feeds)));
            rows.Add((cv ? "Cấp của tầng" : "Cấp", r.Lv == r.Lv0 ? Fmt.Num(r.Lv0) : $"{Fmt.Num(r.Lv0)} lên {Fmt.Num(r.Lv)}"));
            if (!cv) rows.Add(("Tu vi đã tốn", Fmt.Num(r.TuVi)));
            rows.Add(("Bạch Câu Hoàn đã dùng", Fmt.Dur(r.Used)));
            rows.Add(("Bạch Câu Hoàn còn", left < 1 ? "hết" : leftDai >= 1 ? $"{Fmt.Dur(left)} (Đại {Fmt.Dur(leftDai)})" : Fmt.Dur(left)));
            string tail = r.End != null ? $", dừng vì {r.End}" : catchStop && r.Total - r.Done > 1e-6 ? ", dừng theo lệnh, vẫn đang tọa thiền" : g.Meditating ? ", vẫn đang tọa thiền" : "";
            Hud.CatchDone($"Đã ủy thác luyện mật tịch {Fmt.Dur(r.Done)}{tail}", rows.ToArray());
        }

        void Update()
        {
            if (!Running || catching) return;
            // Trình duyệt ngừng vẽ khi ẩn tab hay khóa máy: khung kế tiếp cách khung trước quá lâu thì chạy bù khoảng đó
            double nowMs = NowMs(), gap = (nowMs - lastFrameMs) / 1000; lastFrameMs = nowMs;
            // Khoảng game không chạy là offline với sát khí (Sim/Game.SatKhi.cs)
            if (gap > Economy.OFFLINE_MIN && G.Testing == null) { G.SkOffline(gap); G.UtOffline(gap); }
            if (gap > Economy.OFFLINE_MIN && B.On && G.Testing == null) { StartCoroutine(CatchUp(Math.Min(gap, Economy.OFFLINE_MAX))); return; }
            // Khoảng game không chạy (tab ẩn, khóa máy) lúc đang tọa thiền là ủy thác luyện mật tịch (Sim/Game.UyThacMt.cs)
            if (gap > Jx2Books.AWAY_GAP && G.Meditating && G.Testing == null && MedAwayGo(gap)) return;
            // Tab ẩn mà trình duyệt vẫn chạy khung: tọa thiền lúc này tiêu thời gian Bạch Câu Hoàn, không tích tu vi, không đếm giờ online
            bool hid = PageHidden(); G.SetTabHidden(hid && G.Testing == null);
            float real = Time.unscaledDeltaTime;
            Manual(real);
            // Quà Online (Phúc Lợi): chỉ đếm giây game đang mở và đang chạy, mỗi khung kẹp như vòng lặp; chạy bù và tab ẩn không tới đây
            if (G.Testing == null && !hid) G.AddOnline(Math.Min(real, 0.25));
            acc += Math.Min(real, 0.25);
            int n = 0;
            while (acc >= DT && n < MAX_STEPS) { Step(); acc -= DT; n++; }
            if (n >= MAX_STEPS) acc = Math.Min(acc, DT);
            saveT += real; if (saveT > SAVE_EVERY) { saveT = 0; Save(); }
            if (stallGoal != null) StallGoalTick();
        }

        void LateUpdate()
        {
            if (!Running || catching) return;
            float al = (float)Math.Min(1, acc / DT), dt = Time.unscaledDeltaTime;
            long t = Perf.Now(); View.Draw(G, dt, al); Perf.Check("WorldView.Draw", t);
            t = Perf.Now(); Hud.Frame(G, dt, al); Perf.Check("Hud.Frame", t);
        }

        /* ---------- Điều khiển ---------- */
        public void ToggleBot() { if (B.On) B.Stop(); else B.Start(); }
        /// <summary>Nút Bắt đầu, Dừng ở hàng truy nã quái (tab Truy nã) của bảng theo dõi: tự làm truy nã quái (Bot.StartHunt); không bắt đầu được thì báo lý do</summary>
        public void ToggleHunt() { if (B.Hunt) B.StopHunt("Dừng truy nã quái."); else { var why = B.StartHunt(); if (why != null) Hud.Toast(why); } }
        /// <summary>
        /// Nút Bắt đầu, Dừng ở hàng truy nã sát thủ (tab Truy nã) và lựa chọn ở hội thoại Bộ đầu: auto đi một lượt truy nã sát thủ rồi làm tiếp việc
        /// cũ (Bot.StartKiller, chủ dự án 28/12/2026); không bắt đầu được thì báo lý do
        /// </summary>
        public void ToggleKiller() { if (B.KillerRun) B.StopKiller("Dừng truy nã sát thủ."); else { var why = B.StartKiller(); if (why != null) Hud.Toast(why); } }
        /// <summary>Nút Bắt đầu, Dừng ở dòng sư môn (tab Nhiệm vụ) của bảng theo dõi: tự làm việc sư môn (Bot.StartSect); không bắt đầu được thì báo lý do</summary>
        public void ToggleSect() { if (B.SectRun) B.StopSect("Dừng việc sư môn."); else { var why = B.StartSect(); if (why != null) Hud.Toast(why); } }
        /// <summary>Nút Auto ở dòng Trồng cây (bảng Thế Giới, mục Hằng ngày): tự trồng và thu ba loại cây quanh chỗ đang đứng (Bot.StartPlant); không bắt đầu được thì báo lý do</summary>
        public void TogglePlant() { if (B.PlantRun) B.StopPlant("Dừng tự trồng cây."); else { var why = B.StartPlant(); if (why != null) Hud.Toast(why); } }

        public void Pot(string k)
        {
            var g = G;
            if (g.UsePot(k) || g.Dead) return;
            // Ô thứ ba của màn cảm ứng (k = "hm"): thuốc sinh lực và nội lực, chỉ đầy cả hai mới thôi
            var pl = g.Player; bool hpFull = pl.Hp >= pl.St.HpMax, mpFull = pl.Mp >= pl.St.MpMax;
            if (k == "hm" ? hpFull && mpFull : k == "hp" ? hpFull : mpFull) return;
            double have = k == "hm" ? Chars.PotTotal(g.C, "hm") : Chars.PotQuick(g.C, k);
            if (have <= 0) { Hud.Toast($"Hết thuốc {(k == "hp" ? "sinh lực" : k == "mp" ? "nội lực" : "sinh lực và nội lực")}. Mua ở chỗ Dược sư trong trấn."); return; }
            // Còn bình mà chưa uống được: báo đang giãn cách khi PK hay thuốc cùng dòng đang có tác dụng (Game.Pots.cs)
            foreach (var kk in k == "hm" ? new[] { "hm" } : new[] { k, "hm" })
            {
                double cd = g.PotCdLeft(kk);
                if (g.PotPk && cd > 0 && Chars.PotTotal(g.C, kk) > 0) { Hud.Toast($"{Economy.POT_KIND_NAME[kk]} đang giãn cách khi PK, chờ {Fmt.Num(System.Math.Ceiling(cd))} giây."); return; }
            }
            Hud.Toast("Thuốc đang có tác dụng, chờ hết rồi uống tiếp.");
        }

        /// <summary>
        /// Tung một chiêu theo id: chiêu quanh thân thì dùng ngay; chiêu cần mục tiêu thì đánh t (quái được chỉ định, ví dụ bấm chuột phải lên
        /// quái). Không chỉ định con nào thì theo cài đặt AutoAim: bật là mục tiêu khóa hay con gần nhất trong tầm chiêu, tắt hay không có ai thì
        /// tung theo hướng mặt. Đòn thường đánh trúng một con thì đánh tiếp bằng chiêu ở ô chuột trái.
        /// </summary>
        public void UseSkillId(string id, Actor t = null)
        {
            var g = G; var s = Skills.SKILL[id]; if (s == null || g.Dead) return;
            // Kỹ năng huyệt Kinh mạch: lý do riêng (cưỡi ngựa, hết thể lực, hồi chiêu); Thiểm Hiển dịch chuyển về điểm đang trỏ nếu có
            if (s.Km)
            {
                int kn = KinhMach.SkillNodeOf(s.Id); var why = g.KmSkillWhy(kn); if (why != null) { Hud.Toast(why); return; }
                if (kn == KinhMach.SK_THIEM_HIEN) { var tp = TrapPoint(t); if (tp.HasValue) { CastAtPoint(s.Id, tp.Value); return; } }
                g.Use(s.Id); return;
            }
            if (s.Kind == "passive") { Hud.Toast($"{s.Name} là tâm pháp, học rồi thì tự có tác dụng."); return; }
            var st = g.CanCast(s.Id);
            if (st == "lock") { Hud.Toast(g.C.Lvl >= s.Unlock ? $"Chưa học {s.Name}. Mở bảng Võ công để học." : $"{s.Name} học được từ cấp {s.Unlock}."); return; }
            if (st == "mp") { Hud.Toast("Không đủ nội lực."); return; }
            if (st == "weapon") { Hud.Toast($"Không cầm vũ khí hợp phái ({Chars.WeaponTypeNames(g.C)}) nên không thi triển được {s.Name}."); return; }
            // Luật chiêu theo ngựa (Game.Mount.cs, chuỗi của engine JX2): chiêu Horse 1 khi cưỡi, Horse 2 khi đi bộ hay không cưỡi chiến mã
            // Dương Môn, cưỡi ngự kiếm; server từ chối, không tự lên, xuống ngựa
            if (st == "horse" || st == "foot" || st == "warhorse" || st == "ride") { Hud.Toast(Game.HorseMsg(st)); return; }
            if (st == "cd") return;
            // Nổ cương thi (SkillDef.NeedPet, Thi Bộc Đại Pháp): phải có cương thi đã gọi ra
            if (st == "pet") { Hud.Toast($"{s.Name} cần cương thi để nổ: gọi cương thi trước đã."); return; }
            // Võ Tông (vo-tong.md mục 5.1): thiếu ô, lỡ nhịp nối chiêu, hoặc chưa ra chiêu tầng dưới
            if (st == "qi") { Hud.Toast($"Tràng hạt chưa đủ, cần {s.Qi} hạt. Ngồi vận công đi đã."); Hud.QiDeny(s.Id, true); return; }
            if (st == "chain") { Hud.Toast(g.ChainLapsed(s) ? "Lỡ nhịp rồi, đánh lại từ Khởi chiêu." : $"Phải ra {g.ChainNeed(s)} trước đã."); Hud.QiDeny(s.Id, false); return; }
            // Chiêu trấn phái (Sim/Game.SatKhi.cs): thiếu sát khí, hay đang ở chiến trường, lôi đài
            if (st == "sk") { var sa = Skills.At(s, g.SkillLv(s.Id)); Hud.Toast($"Trị sát khí chưa đủ: {s.Name} cần {Js.Grp(sa.Sk ?? 0)} điểm, đang có {Js.Grp(g.Sk)}."); Hud.SkDeny(); return; }
            if (st == "skban") { Hud.Toast("Ở đây không dùng được chiêu trấn phái."); return; }
            B.Yield();
            // Bẫy Đường Môn (chủ dự án 22/12/2026): chỉ đặt trong 1 ô quanh người, nên nhắm quái hay điểm xa hơn thì chạy tới đó rồi đặt.
            // Không có gì để nhắm (chạm nhanh trên màn cảm ứng, bấm nút chiêu trên HUD) thì đặt ngay cạnh người
            if (s.Trap) { var tp = TrapPoint(t); if (tp.HasValue) CastAtPoint(s.Id, tp.Value); else g.Use(s.Id); return; }
            if (Skills.SelfCast(s)) { g.Use(s.Id); return; }
            // Tắt "Tự chọn mục tiêu trong tầm chiêu" (chủ dự án chốt 02/01/2027): không chỉ định con nào thì tung theo hướng mặt, không nhắm
            // mục tiêu khóa hay quái trong tầm, không chạy theo ai (Thiếu Lâm quyền cước không bị kéo đi); đòn đơn chỉ trúng con đứng trước mặt
            if (t == null && !AutoAim) { CastAtPoint(s.Id, FacePoint(s), false); return; }
            // Dương Gia (chủ dự án 22/12/2026): mọi chiêu cung, thương bắn, lao theo hướng chỉ, không cần chọn đúng mục tiêu
            if (s.Sect == "duonggia") { CastAtPoint(s.Id, AimPoint(s, t)); return; }
            // Không chỉ định con nào: mục tiêu đang khóa (nút Khóa, phím Tab), rồi con dưới con trỏ, rồi con đang đánh hay con gần nhất trong
            // tầm chiêu (Game.AimInRange), nên chỉ chạy tới mục tiêu khóa; không có ai thì tung theo hướng mặt (trước: con gần nhất trong 9 ô
            // dù ngoài tầm, phái khác Thiếu Lâm báo không có mục tiêu)
            if (t == null) t = g.AimInRange(s, View.Hover);
            if (t == null) { CastAtPoint(s.Id, FacePoint(s)); return; }
            // Chiêu có hồi chiêu chỉ tung một lần rồi đứng yên, không tự đánh thường tiếp (chủ dự án 18/12/2026); đòn thường thì đánh lặp
            // Chiêu tốn tụ khí cũng vậy: bấm một lần ra một chiêu, không đánh lặp tới cạn ô (chủ dự án 21/12/2026)
            if (s.Cd > 0 || s.Qi.HasValue) g.Attack(t.Id, s.Id, false);
            else g.Attack(t.Id, s.Id, true, MainSkill());
        }

        /// <summary>
        /// Điểm nhắm của chiêu theo hướng (Dương Gia): quái được chỉ định hoặc dưới con trỏ, rồi mục tiêu đang khóa; không có thì con trỏ chuột trên đất (máy
        /// tính, chuột không nằm trên giao diện); màn cảm ứng hoặc bấm nút chiêu trên HUD thì con đang đánh hoặc gần nhất trong tầm,
        /// không có thì hướng đang quay mặt
        /// </summary>
        Vector2 AimPoint(SkillDef s, Actor t)
        {
            var g = G; var p = g.Player;
            if (t == null && View.Hover != 0) foreach (var m in g.Mobs) if (m.Id == View.Hover && m.Hp > 0) { t = m; break; }
            // Đang khóa mục tiêu thì bắn về mục tiêu khóa trước con trỏ chuột trên đất
            if (t == null) t = g.Locked;
            if (t != null) return new Vector2((float)t.X, (float)t.Y);
            var ms = UnityEngine.InputSystem.Mouse.current;
            if (!Quality.Touch && ms != null) { var mp = ms.position.ReadValue(); if (!Hud.OverUi(mp)) return View.ScreenToSim(mp); }
            if (g.Order != null) foreach (var m in g.Mobs) if (m.Id == g.Order.Target && m.Hp > 0) { t = m; break; }
            if (t == null) { t = g.NearestMob(); if (t != null && Dist(t, p) > s.Range + 2) t = null; }
            if (t != null) return new Vector2((float)t.X, (float)t.Y);
            return new Vector2((float)(p.X + Math.Cos(p.Dir) * s.Range), (float)(p.Y + Math.Sin(p.Dir) * s.Range));
        }

        /// <summary>
        /// Điểm tung khi không nhắm ai: máy tính bấm chuột trên đất thì về phía con trỏ; màn cảm ứng hay bấm nút chiêu trên HUD thì hết tầm chiêu
        /// theo hướng đang quay mặt
        /// </summary>
        Vector2 FacePoint(SkillDef s)
        {
            var p = G.Player; var ms = UnityEngine.InputSystem.Mouse.current;
            if (!Quality.Touch && ms != null) { var mp = ms.position.ReadValue(); if (!Hud.OverUi(mp)) return View.ScreenToSim(mp); }
            double r = Math.Max(1, s.Range);
            return new Vector2((float)(p.X + Math.Cos(p.Dir) * r), (float)(p.Y + Math.Sin(p.Dir) * r));
        }

        /// <summary>
        /// Chỗ đặt bẫy: quái được chỉ định hoặc dưới con trỏ, không có thì con trỏ chuột trên đất (máy tính, chuột không nằm trên giao
        /// diện); null là không có gì để nhắm
        /// </summary>
        Vector2? TrapPoint(Actor t)
        {
            var g = G;
            if (t == null && View.Hover != 0) foreach (var m in g.Mobs) if (m.Id == View.Hover && m.Hp > 0) { t = m; break; }
            if (t != null) return new Vector2((float)t.X, (float)t.Y);
            var ms = UnityEngine.InputSystem.Mouse.current;
            if (!Quality.Touch && ms != null) { var mp = ms.position.ReadValue(); if (!Hud.OverUi(mp)) return View.ScreenToSim(mp); }
            return null;
        }

        /// <summary>Tung chiêu vào điểm đã nhắm trên đất (giữ nút chiêu rồi kéo, HudCast.cs)</summary>
        /// <summary>Tung chiêu về điểm sim; đang dở đòn thì xếp hàng (Game.UseAt). aim = false: đòn đơn không tự nhắm con gần nhất</summary>
        public void CastAtPoint(string id, Vector2 sim, bool aim = true)
        {
            var g = G; if (id == null || g.Dead) return;
            B.Yield();
            var r = g.UseAt(id, sim.x, sim.y, aim);
            if (r == "mp") Hud.Toast("Không đủ nội lực.");
        }

        /// <summary>
        /// Khinh công (Game.LeapTo, HudLeap.cs) tới điểm sim trên đất; null là nhảy hết tầm về hướng đang quay mặt. Bị khống chế hay vướng
        /// vật cản thì báo, đang giãn cách thì im
        /// </summary>
        public void LeapAt(Vector2? sim)
        {
            var g = G; if (g == null || g.Dead) return;
            B.Yield();
            var p = g.Player; var at = sim ?? new Vector2((float)p.X, (float)p.Y);
            var r = g.LeapTo(at.x, at.y);
            if (r == "lock") Hud.Toast("Đang bị khống chế, không thi triển được khinh công.");
            else if (r == "far") Hud.Toast("Vướng vật cản, không nhảy được.");
            else if (r == "stamina") Hud.Toast("Thể lực không đủ, không thi triển được khinh công.");
            // Chuỗi engine LOC_G_NPC_RIDE_1: đang cưỡi thì server từ chối khinh công, không tự xuống ngựa
            else if (r == "horse") Hud.Toast("Đang cưỡi ngựa, không thể sử dụng khinh công!");
        }

        /// <summary>Phím H, nút thú cưỡi: lên ngựa (đứng yên vài giây), xuống ngựa, hay thôi lượt lên ngựa đang chạy; không được thì báo lý do</summary>
        public void RideKey()
        {
            var g = G; if (g == null) return;
            B.Yield();
            if (g.Mounting) { g.StopMount(); return; }
            var w = g.Riding ? g.DismountWhy() : g.MountUpWhy();
            if (w != null) { Hud.Toast(w); return; }
            if (g.Riding) g.Dismount(); else g.MountUp();
        }

        /// <summary>Người chơi tự di chuyển lúc đang niệm ấn thì ngắt niệm (vẫn mất nội lực và tính hồi chiêu); đòn thường không ngắt</summary>
        void Interrupt() { if (G.CancelCast()) Hud.Toast("Đã ngắt vận chiêu."); }

        /// <summary>Chiêu đánh lặp khi bấm quái: chiêu ở ô chuột trái, trừ chiêu quanh thân (khi đó đánh đòn thường)</summary>
        string MainSkill() { var id = G.SlotSkill("L"); var s = id == null ? null : Skills.SKILL[id]; return s == null || Skills.SelfCast(s) ? null : id; }

        /// <summary>Tung chiêu ở ô chuột ('L' | 'R') lên t (null là con quái đang trỏ, đang đánh hoặc gần nhất)</summary>
        public void CastSlot(string m, Actor t = null)
        {
            var id = G.SlotSkill(m);
            if (id == null) { Hud.Toast("Ô chuột phải đang trống. Bấm vào ô để chọn chiêu."); return; }
            UseSkillId(id, t);
        }

        /// <summary>Phím tắt: chiêu quanh thân dùng ngay; chiêu khác nạp vào ô chuột đã gán (vo-cong.md mục 7)</summary>
        void PressHotkey(string key)
        {
            var g = G; var h = g.HotKeyOf(key);
            if (h == null) { Hud.Toast($"Phím {key} chưa gán chiêu. Bấm vào ô chuột, di chuột lên một chiêu rồi bấm {key}."); return; }
            var s = Skills.SKILL[h.S];
            // Màn cảm ứng không có ô chuột phải nên chiêu quanh thân dùng ngay; máy tính thì phím chỉ nạp chiêu vào ô, bấm chuột mới
            // phát động (chủ dự án 21/12/2026)
            if (Skills.SelfCast(s) && Quality.Touch) { UseSkillId(s.Id); return; }
            // Chiêu quanh thân luôn vào ô chuột phải: ô chuột trái là chiêu đánh lặp khi bấm quái, không phát chiêu quanh thân
            string m = Skills.SelfCast(s) ? "R" : h.M;
            if (g.SlotSkill(m) != s.Id) { g.SetSlot(m, s.Id); Hud.SlotFlash(m); }
        }

        /// <summary>Mở bảng NPC (bản demo: một bảng chung cho mọi vai)</summary>
        public void Talk(string id) => Hud.OpenNpc(id);

        /// <summary>Nút "Tới nơi" của bảng theo dõi: thần hành nếu khác map, rồi tới NPC, vật nhiệm vụ hoặc bãi quái của bước đang làm</summary>
        public void GoQuest(string id)
        {
            var g = G; var q = Quests.QUEST[id]; if (q == null || g.Dead) return; B.Moved(6);
            // Nơi cần tới do lõi tính (Game.QuestWhere): NPC đứng ở thành nào thì Thần hành tới thành đó
            var s = g.Qstep(id); var w = g.QuestWhere(id); if (w == null) return;
            string npc = w.Npc ?? "", map = w.Map;
            if (g.Map.Def.Id != map) { g.Travel(map); return; }
            if (!string.IsNullOrEmpty(npc)) { if (g.NearNpc(npc)) Talk(npc); else g.GoNpc(npc); return; }
            foreach (var o in g.Qobjs) if (o.Quest == id) { g.MoveTo(o.X, o.Y); return; }
            if (s?.Mob == null) return;
            if (World.MOBS[s.Mob]?.Boss == true) { if (g.Map.Boss != null) g.MoveTo(g.Map.Boss.X, g.Map.Boss.Y); return; }
            foreach (var cp in g.Map.Camps) if (cp.Mob == s.Mob) { g.MoveTo(cp.X, cp.Y); return; }
        }

        /// <summary>Tới một NPC ở bất kỳ thành nào (người nhận thư hằng ngày): khác map thì Thần hành tới thành đó trước, bấm lần nữa để đi tiếp</summary>
        public void GoNpcAt(string npc)
        {
            var g = G; var n = World.Npc(npc); if (n == null || g.Dead) return; B.Moved(6);
            if (g.Map.Def.Id != n.Map) { g.Travel(n.Map); return; }
            if (g.NearNpc(npc)) Talk(npc); else g.GoNpc(npc);
        }

        /// <summary>"Tới nơi" của Quân Đoàn Thế Lực Ba Phe (bảng theo dõi): khác map thì Thần hành tới bản đồ thế lực có Quân Đoàn, đã ở map thì chạy tới chủ tướng</summary>
        public void GoQuanDoan()
        {
            var g = G; if (g.Dead || g.Qd == null) return; B.Moved(6);
            var map = BaPheHd.MAPS[g.Qd.F];
            if (g.Map.Def.Id != map) { g.Travel(map); return; }
            var at = g.QdSpot(); if (at != null) g.MoveTo(at.X, at.Y);
        }

        /// <summary>
        /// "Tới nơi" của boss Lan Hoa, Anh Tử (thẻ ở tab Hoạt động): khác map thì Thần hành tới Thiên Môn trận nội, bấm lần nữa (hay đã ở map) thì
        /// chạy tới boss còn sống gần nhất (Game.LhSpot)
        /// </summary>
        public void GoLanHoa()
        {
            var g = G; if (g.Dead || g.Lh == null) return; B.Moved(6);
            if (g.Map.Def.Id != LanHoaGen.MAP) { g.Travel(LanHoaGen.MAP); return; }
            var at = g.LhSpot(); if (at != null) g.MoveTo(at.X, at.Y);
        }

        /// <summary>
        /// "Tới nơi" của Boss Hoàng Kim (thẻ ở tab Hoạt động): khác map thì Thần hành tới map của đợt, bấm lần nữa (hay đã ở map) thì chạy tới chỗ
        /// boss đứng (Game.HkSpot), boss đã gục thì tới rương gần nhất còn mở được
        /// </summary>
        public void GoHoangKim()
        {
            var g = G; if (g.Dead || g.Hk == null) return; B.Moved(6);
            if (g.Map.Def.Id != g.Hk.Map) { g.Travel(g.Hk.Map); return; }
            var want = g.Hk.Live ? null : g.HkWant();
            var at = want != null ? new Pt(want.X, want.Y) : g.HkSpot(); if (at != null) g.MoveTo(at.X, at.Y);
        }

        /// <summary>
        /// "Tới nơi" của truy nã (bảng Thế Giới, giao-dien/the-gioi.md mục 5): chưa nhận lệnh hay đã đủ số thì tới Bộ đầu thành gần nhất; đang
        /// săn thì Thần hành tới map của lệnh, bấm lần nữa để chạy tới bãi quái của lệnh
        /// </summary>
        public void GoBounty()
        {
            var g = G; if (g.Dead) return; var b = g.C.Bounty;
            if (b == null || !b.On || b.N >= b.Need)
            {
                var n = World.NpcOfRole(World.TownWith(g.Map.Def.Id, "bounty"), "bounty");
                if (n != null) GoNpcAt(n.Id);
                return;
            }
            B.Moved(6);
            if (g.Map.Def.Id != b.Map) { g.Travel(b.Map); return; }
            foreach (var cp in g.Map.Camps) if (cp.Mob == b.Mob) { g.MoveTo(cp.X, cp.Y); return; }
        }

        /// <summary>
        /// "Tới nơi" của việc sư môn (Game.SectTaskWhere): chưa nhận hoặc đã đủ số thì tới sứ giả môn phái gần nhất, đưa thư thì tới người
        /// nhận ở thành của họ, hạ quái và thu vật phẩm thì tới bãi quái. Khác map thì Thần hành trước, bấm lần nữa để đi tiếp.
        /// </summary>
        public void GoSectTask()
        {
            var g = G; if (g.Dead) return; var w = g.SectTaskWhere(); if (w == null) return; B.Moved(6);
            if (g.Map.Def.Id != w.Map) { g.Travel(w.Map); return; }
            if (!string.IsNullOrEmpty(w.Npc)) { if (g.NearNpc(w.Npc)) Talk(w.Npc); else g.GoNpc(w.Npc); return; }
            var t = g.SectTaskNow; if (t == null) return;
            foreach (var cp in g.Map.Camps) if (cp.Mob == t.Mob) { g.MoveTo(cp.X, cp.Y); return; }
        }

        /// <summary>
        /// "Tới nơi" một bãi quái (việc cá nhân Võ Lâm Sứ Giả, việc hạ quái Thương Hội: QuestsPanel.SuGia.cs): khác map thì Thần hành trước, bấm
        /// lần nữa thì tới bãi của quái `mob` (không có thì chỉ tới map)
        /// </summary>
        public void GoMob(string map, string mob)
        {
            var g = G; if (g.Dead || map == null) return; B.Moved(6);
            if (g.Map.Def.Id != map) { g.Travel(map); return; }
            foreach (var cp in g.Map.Camps) if (cp.Mob == mob) { g.MoveTo(cp.X, cp.Y); return; }
        }

        /// <summary>Bàn phím, chuột (chỉ Input System)</summary>
        void Manual(float dt)
        {
            var g = G; var kb = Keyboard.current; var mouse = Mouse.current;
            // Tiểu Thế Giới phủ kín màn (TheLucView): kéo, zoom, bấm do lớp giao diện tự nhận; map ngoài không nhận phím đi, chuột, chạm.
            // Esc lùi một tầng, phím cách vẫn bật tắt auto của thân thật
            var isle = Hud.SonMon != null && Hud.SonMon.On ? Hud.SonMon : null;
            if (isle != null)
            {
                if (kb != null && !Hud.Typing)
                {
                    if (kb.escapeKey.wasPressedThisFrame) { if (Hud.Panels != null && Hud.Panels.IsOpen) Hud.Panels.Close(); else isle.Back(); }
                    if (kb.spaceKey.wasPressedThisFrame) ToggleBot();
                }
                // Vẫn đếm ngón chạm để bật chế độ cảm ứng; ngón nào cũng nằm trên lớp phủ nên không thành lệnh trên map ngoài
                Touches(g, dt); hold = null;
                return;
            }
            if (kb != null && !Hud.Typing)
            {
                // Đi bằng phím mũi tên (WASD là phím tắt chiêu theo VL2)
                int sx = (kb.rightArrowKey.isPressed ? 1 : 0) - (kb.leftArrowKey.isPressed ? 1 : 0);
                int sy = (kb.downArrowKey.isPressed ? 1 : 0) - (kb.upArrowKey.isPressed ? 1 : 0);
                if (sx != 0 || sy != 0) { B.Moved(); Interrupt(); g.Nudge(sx + sy, sy - sx); }
                // Phím tắt chiêu: đang mở bảng chọn chiêu và trỏ vào một chiêu thì gán phím, không thì nạp hoặc dùng chiêu
                for (int i = 0; i < HOTKEYS.Length; i++)
                {
                    if (!kb[HOTKEYS[i]].wasPressedThisFrame) continue; var k = Game.HOTKEYS[i];
                    if (Hud.PickHover != null) { g.BindKey(k, Hud.PickHover, Hud.PickSlot); Hud.RefreshPicker(); } else PressHotkey(k);
                }
                if ((kb.deleteKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame) && Hud.PickHover != null) { var k = g.KeyFor(Hud.PickHover); if (k != null) g.UnbindKey(k); Hud.RefreshPicker(); }
                // F1 tới F4: đổi bộ chiêu của cụm chiêu
                if (kb.f1Key.wasPressedThisFrame) g.SetBar(0); if (kb.f2Key.wasPressedThisFrame) g.SetBar(1);
                if (kb.f3Key.wasPressedThisFrame) g.SetBar(2); if (kb.f4Key.wasPressedThisFrame) g.SetBar(3);
                // 1 tới 8: dùng món ở hàng ô phím tắt vật phẩm (HudItemBar.cs, Game.ObUse). Phím 1, 2 thôi gọi thẳng thuốc nhanh: ô 1, ô 2 mặc định
                // giữ thuốc nhanh sinh lực, nội lực nên bấm vẫn uống như trước
                for (int i = 0; i < ITEM_KEYS.Length; i++) if (kb[ITEM_KEYS[i]].wasPressedThisFrame) Hud.UseItemSlot(i);
                if (kb.spaceKey.wasPressedThisFrame) ToggleBot();
                // H: lên, xuống ngựa (đang lên thì thôi)
                if (kb.hKey.wasPressedThisFrame) RideKey();
                // Khinh công: nhảy về phía con trỏ chuột trên đất (xa hơn tầm thì nhảy hết tầm), chuột trên giao diện thì theo hướng quay mặt
                if (kb.vKey.wasPressedThisFrame)
                {
                    var ms = Mouse.current; Vector2? at = null;
                    if (ms != null) { var mpos = ms.position.ReadValue(); if (!Hud.OverUi(mpos)) at = View.ScreenToSim(mpos); }
                    LeapAt(at);
                }
                // Esc: không còn bảng, hội thoại nào để đóng thì bỏ khóa mục tiêu [Đ]
                if (kb.escapeKey.wasPressedThisFrame) { if (Hud.PickerOpen) Hud.ClosePicker(); else if (Hud.Panels != null && Hud.Panels.IsOpen) Hud.Panels.Close(); else if (Hud.SonMon != null && Hud.SonMon.IsOpen) Hud.SonMon.Hide(); else if (Hud.NpcId == null && g.LockTarget != 0) g.LockOff(); else Hud.DismissNpc(); }
                if (kb.tabKey.wasPressedThisFrame) Cycle();
            }
            // Joystick ảo (màn cảm ứng) đi như WASD: sx sang phải, sy xuống dưới màn hình
            var st = Hud.Stick;
            if (st.sqrMagnitude > 0.04f) { float sx = st.x, sy = -st.y; B.Moved(); Interrupt(); g.Nudge(sx + sy, sy - sx); }
            // Vừa có chạm thì bỏ chuột: trình duyệt điện thoại giả lập sự kiện chuột sau mỗi lần chạm
            if (Touches(g, dt)) { View.Hover = 0; View.Drops.HoverId = 0; return; }
            if (mouse == null) return;
            Vector2 mp = mouse.position.ReadValue();
            bool overUi = Hud.OverUi(mp);
            float wheel = mouse.scroll.ReadValue().y;
            if (!overUi && Mathf.Abs(wheel) > 0.01f) View.ZoomStep(wheel > 0 ? -1 : 1);
            View.Hover = overUi ? 0 : View.PickMob(g, mp)?.Id ?? 0;
            // Rê chuột lên đồ rơi thì hiện tên món (quái dưới con trỏ được ưu tiên)
            View.Drops.HoverId = overUi || View.Hover != 0 ? 0 : View.Drops.Pick(g, View.ScreenToWorld(mp), 0.34f)?.Id ?? 0;
            if (mouse.leftButton.wasPressedThisFrame && !overUi) { Hud.ClosePicker(); Click(mp); }
            // Chuột phải: tung chiêu ở ô chuột phải lên con quái dưới con trỏ (không có thì con đang đánh hoặc gần nhất)
            if (mouse.rightButton.wasPressedThisFrame && !overUi) { Hud.ClosePicker(); B.Yield(); CastSlot("R", View.PickMob(g, mp)); }
            if (!mouse.leftButton.isPressed) hold = null;
            else if (hold != null && (holdT += dt) > 0.22f)
            {
                // Giữ chuột trên đất: đi theo con trỏ
                holdT = 0.1f; var w = View.ScreenToSim(mp); B.Moved(); g.MoveTo(w.x, w.y);
            }
        }

        /* ---------- Cảm ứng ---------- */
        /// <summary>Ngón đang chạm → bắt đầu trên giao diện (nút, joystick): ngón đó không thành lệnh trên bản đồ</summary>
        readonly Dictionary<int, bool> fingerUi = new Dictionary<int, bool>();
        float lastTouch = -10, pinch0; bool pinching; int holdFinger = -1;
        const float PINCH_STEP = 1.25f, TOUCH_QUIET = 0.6f;

        /// <summary>
        /// Một ngón chạm đất như bấm chuột trái (đi, đánh, nói chuyện; giữ ngón trên đất thì đi theo ngón), hai ngón chụm, mở
        /// đổi nấc zoom. Lần chạm đầu bật chế độ cảm ứng của HUD. Trả true khi vừa có chạm (để bỏ chuột giả lập).
        /// </summary>
        bool Touches(Game g, float dt)
        {
            if (!EnhancedTouchSupport.enabled) return false;
            var list = ETouch.activeTouches;
            int n = 0; Vector2 a = default, b = default; int aId = -1;
            // Ngón đất đã chạm từ trước: có thì ngón mới là ngón thứ hai (chụm), không phải cú bấm
            int held = 0;
            for (int i = 0; i < list.Count; i++)
            {
                var ph0 = list[i].phase;
                if (ph0 != TPhase.Began && ph0 != TPhase.Ended && ph0 != TPhase.Canceled && !(fingerUi.TryGetValue(list[i].touchId, out var u0) && u0)) held++;
            }
            for (int i = 0; i < list.Count; i++)
            {
                var t = list[i]; int id = t.touchId; var p = t.screenPosition; var ph = t.phase;
                lastTouch = Time.unscaledTime;
                if (ph == TPhase.Began)
                {
                    fingerUi[id] = Hud.OverUi(p);
                    if (!Quality.Touch) { Quality.Touch = true; Hud.SetTouch(true); }
                }
                bool ended = ph == TPhase.Ended || ph == TPhase.Canceled;
                bool ui = fingerUi.TryGetValue(id, out var u) && u;
                // Chạm nhanh có thể bắt đầu và kết thúc trong cùng khung: vẫn tính là một cú bấm
                if (ph == TPhase.Began && !ui && !pinching && held == 0) { Click(p); holdFinger = id; held++; }
                if (ended) { fingerUi.Remove(id); if (id == holdFinger) { holdFinger = -1; hold = null; } continue; }
                if (ui) continue;
                if (n == 0) { a = p; aId = id; } else if (n == 1) b = p;
                n++;
            }
            if (n >= 2)
            {
                float d = Vector2.Distance(a, b);
                if (!pinching) { pinching = true; pinch0 = Mathf.Max(d, 1); hold = null; holdFinger = -1; }
                else if (d > pinch0 * PINCH_STEP) { View.ZoomStep(-1); pinch0 = d; }
                else if (d < pinch0 / PINCH_STEP) { View.ZoomStep(1); pinch0 = Mathf.Max(d, 1); }
            }
            else if (n == 0) pinching = false;
            else if (!pinching && aId == holdFinger && hold != null && (holdT += dt) > 0.22f)
            {
                // Giữ ngón trên đất: đi theo ngón như giữ chuột
                holdT = 0.1f; var w = View.ScreenToSim(a); B.Moved(); g.MoveTo(w.x, w.y);
            }
            return Time.unscaledTime - lastTouch < TOUCH_QUIET;
        }

        /// <summary>
        /// Sạp đang đi tới sau khi chạm chủ sạp ở xa: tới gần thì mở bảng stallThen (Sạp hàng, hay Chợ khi đi bán cho đơn thu mua) trong
        /// Update, ra lệnh khác thì thôi
        /// </summary>
        string stallGoal, stallThen;

        /// <summary>
        /// Chạm chủ sạp (JX2: bấm vào người bày bán là mở sạp), hay nút Đi tới của bảng Chợ: đứng gần thì mở bảng then, xa thì đi tới rồi mở
        /// </summary>
        public void GoStall(string botId, string then = "stall")
        {
            var g = G; var a = g.StallActor(botId); if (a == null) return;
            if (B.On) B.Stop();
            if (Dist(a, g.Player) <= GiangHo.STALL_R) { OpenStall(botId, then); return; }
            if (g.MoveTo(a.X, a.Y)) { stallGoal = botId; stallThen = then; }
        }

        void OpenStall(string botId, string then)
        {
            stallGoal = null; LacKiem.Runtime.UI.StallPanel.BotId = botId;
            if (then == "market") { LacKiem.Runtime.UI.MarketPanel.Focus = botId; LacKiem.Runtime.UI.MarketPanel.Tab = LacKiem.Runtime.UI.MarketPanel.TAB_BAN; }
            Hud.Panels?.Open(then ?? "stall");
        }

        void StallGoalTick()
        {
            var g = G; var a = g.StallActor(stallGoal);
            if (a == null || !g.StallOpen(stallGoal)) { stallGoal = null; return; }
            if (Dist(a, g.Player) <= GiangHo.STALL_R) { OpenStall(stallGoal, stallThen); return; }
            // Dừng lại mà chưa tới (bị chặn, đổi ý) thì thôi
            if (g.Player.Path.Count == 0 && g.Player.State != "move") stallGoal = null;
        }

        void Click(Vector2 mp)
        {
            var g = G; stallGoal = null;
            // Chạm hoặc bấm gần đồ rơi: hiện tên món một lúc; cú chạm vẫn đi, đánh như thường
            View.Drops.Tap(g, View.ScreenToWorld(mp));
            var m = View.PickMob(g, mp);
            if (m != null)
            {
                var main = MainSkill();
                // Chiêu chính tốn tụ khí (Võ Tông): mỗi lần bấm vào quái ra một chiêu, thiếu ô thì báo như bấm nút chiêu
                if (main != null && Skills.SKILL[main].Qi.HasValue) { UseSkillId(main, m); return; }
                B.Yield(); g.Attack(m.Id, main, true, main); return;
            }
            // Bot giang hồ đang bày sạp: chạm là tới sạp, đứng gần thì mở bảng Sạp hàng
            var pc = View.PickPc(g, mp);
            if (pc != null && g.PcSign(pc) != null) { GoStall(g.PcDef(pc).Id); return; }
            var n = View.PickNpc(g, mp);
            if (n != null)
            {
                if (B.On) B.Stop();
                if (g.NearNpc(n.Id)) Talk(n.Id); else g.GoNpc(n.Id);
                return;
            }
            var w = View.ScreenToSim(mp); B.Moved(); Interrupt();
            if (g.MoveTo(w.x, w.y)) View.Mark(w);
            hold = mp; holdT = 0;
        }

        /// <summary>
        /// Tab hoặc nút Khóa trên HUD: khóa mục tiêu kế tiếp gần tới xa trong tầm (Game.LockNext), không đi, không đánh, không nhường auto
        /// (chủ dự án chốt 29/12/2026). Không còn ai trong tầm, hay chỉ còn đúng con đang khóa, thì bỏ khóa
        /// </summary>
        public void Cycle()
        {
            var g = G; bool had = g.LockTarget != 0;
            if (g.LockNext() == 0 && had) Hud.Toast("Đã bỏ khóa mục tiêu.");
        }

        static double Dist(Actor a, Actor b) { double dx = a.X - b.X, dy = a.Y - b.Y; return Math.Sqrt(dx * dx + dy * dy); }
    }
}
