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
        public WorldView View { get; private set; }
        public Hud Hud { get; private set; }
        public bool Running { get; private set; }
        public int Slot = 0;

        double acc;
        float saveT;
        Vector2? hold; float holdT;
        Keyboard keysOf; UnityEngine.InputSystem.Controls.KeyControl[] keys;

        public static double NowMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        void Awake()
        {
            Application.runInBackground = true;
            // Mức đồ họa, cảm ứng: đọc một lần trước khi dựng WorldView, Hud
            Quality.Init();
            Application.targetFrameRate = Quality.FrameRate;
            if (!EnhancedTouchSupport.enabled) EnhancedTouchSupport.Enable();
            Slot = DevShot.Setup(this, Slot);
            View = new GameObject("WorldView").AddComponent<WorldView>();
            View.transform.SetParent(transform, false);
            Hud = new GameObject("Hud").AddComponent<Hud>();
            Hud.transform.SetParent(transform, false);
        }

        void Start() => Begin();

        /// <summary>Nạp save ô 0; không có thì tạo Tân Thủ mới</summary>
        void Begin()
        {
            var now = NowMs();
            var c = SaveStore.Load(Slot, now);
            bool fresh = c == null;
            if (fresh) c = Chars.NewChar("Thiếu hiệp", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), now);
            int seed = (int)(DateTime.UtcNow.Ticks % 1000000000L);
            G = new Game(c, seed);
            B = new BotT(G);
            G.Events.Clear();
            c.Epoch = Math.Max(c.Epoch, now);
            View.Bind(this);
            Hud.Bind(this);
            acc = 0; Running = true;
            if (c.BotOn) B.Start();
            if (fresh) { Save(); Hud.Line("Chào mừng tới Lạc Hà Trấn. Bấm Trưởng trấn Lâm Bá để nhận việc, hoặc bấm Space cho auto lo.", "quest"); }
        }

        public void Save()
        {
            // Đang thử võ công thì không ghi: save giữ nguyên bản trước khi thử
            if (!Running || G == null || G.Testing != null) return;
            // Đồng hồ giờ thật chỉ tiến
            var now = NowMs(); G.C.Epoch = Math.Max(G.C.Epoch, now); G.C.Seen = now;
            SaveStore.Save(Slot, G.C);
        }

        /// <summary>
        /// Bỏ nhân vật hiện tại và tạo Tân Thủ mới như khi không có save. File save cũ không xóa hẳn mà đổi tên thành
        /// save{n}.json.cu (ghi đè bản .cu trước đó), rồi dựng lại App từ đầu (WorldView, Hud là con của App nên đi theo).
        /// </summary>
        public void NewCharacter()
        {
            if (G != null && G.Testing != null) { Hud.Toast("Đang thử võ công. Thoát thử rồi mới tạo nhân vật mới."); return; }
            var p = SaveStore.PathOf(Slot);
            try { if (System.IO.File.Exists(p)) { System.IO.File.Copy(p, p + ".cu", true); System.IO.File.Delete(p); } }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không xóa được save {p}: {e.Message}"); Hud.Toast("Không xóa được file lưu cũ."); return; }
            Running = false;
            int slot = Slot;
            var go = new GameObject("LacKiem"); DontDestroyOnLoad(go);
            Destroy(gameObject);
            go.AddComponent<App>().Slot = slot;
        }

        void OnApplicationQuit() => Save();
        void OnApplicationPause(bool paused) { if (paused) Save(); }
        void OnApplicationFocus(bool focus) { if (!focus) Save(); }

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
                if (e is NpcEvent n && !B.On) Talk(n.Id);
            }
            ev.Clear();
        }

        void Update()
        {
            if (!Running) return;
            float real = Time.unscaledDeltaTime;
            Manual(real);
            acc += Math.Min(real, 0.25);
            int n = 0;
            while (acc >= DT && n < MAX_STEPS) { Step(); acc -= DT; n++; }
            if (n >= MAX_STEPS) acc = Math.Min(acc, DT);
            saveT += real; if (saveT > SAVE_EVERY) { saveT = 0; Save(); }
        }

        void LateUpdate()
        {
            if (!Running) return;
            float al = (float)Math.Min(1, acc / DT), dt = Time.unscaledDeltaTime;
            long t = Perf.Now(); View.Draw(G, dt, al); Perf.Check("WorldView.Draw", t);
            t = Perf.Now(); Hud.Frame(G, dt, al); Perf.Check("Hud.Frame", t);
        }

        /* ---------- Điều khiển ---------- */
        public void ToggleBot() { if (B.On) B.Stop(); else B.Start(); }

        public void Pot(string k)
        {
            var g = G;
            if (!g.UsePot(k) && !g.Dead && Chars.PotTotal(g.C, k) <= 0)
                Hud.Toast($"Hết thuốc {(k == "hp" ? "sinh lực" : "nội lực")}. Mua ở chỗ Dược sư trong trấn.");
        }

        public void UseSkill(int i)
        {
            var g = G; var list = Skills.Bar(g.C.Sect, g.C.Branch); if (i < 0 || i >= list.Count || g.Dead) return;
            UseSkillId(list[i].Id);
        }

        /// <summary>Tung một chiêu theo id: chiêu quanh thân thì dùng ngay, chiêu cần mục tiêu thì đánh con quái đang trỏ hoặc gần nhất</summary>
        public void UseSkillId(string id)
        {
            var g = G; var s = Skills.SKILL[id]; if (s == null || g.Dead) return;
            if (s.Kind == "passive") { Hud.Toast($"{s.Name} là tâm pháp, học rồi thì tự có tác dụng."); return; }
            var st = g.CanCast(s.Id);
            if (st == "lock") { Hud.Toast(g.C.Lvl >= s.Unlock ? $"Chưa học {s.Name}. Mở bảng Võ công để học." : $"{s.Name} học được từ cấp {s.Unlock}."); return; }
            if (st == "mp") { Hud.Toast("Không đủ nội lực."); return; }
            if (st == "cd") return;
            B.Yield();
            if (s.Kind == "buff" || s.Kind == "heal" || s.Kind == "summon" || s.Kind == "nova") { g.Use(s.Id); return; }
            double cur = g.Order != null ? g.Order.Target : View.Hover;
            Actor t = null;
            foreach (var m in g.Mobs) if (m.Id == cur && m.Hp > 0) { t = m; break; }
            if (t == null) t = g.NearestMob();
            if (t == null) { Hud.Toast("Không có mục tiêu ở gần."); return; }
            g.Attack(t.Id, s.Id);
        }

        /// <summary>Mở bảng NPC (bản demo: một bảng chung cho mọi vai)</summary>
        public void Talk(string id) => Hud.OpenNpc(id);

        /// <summary>Nút "Tới nơi" của bảng theo dõi: thần hành nếu khác map, rồi tới NPC, vật nhiệm vụ hoặc bãi quái của bước đang làm</summary>
        public void GoQuest(string id)
        {
            var g = G; var q = Quests.QUEST[id]; if (q == null || g.Dead) return; B.Yield(6);
            var s = g.Qstep(id); bool back = !g.C.Quests.Has(id) || g.QuestReady(id);
            string npc = back ? q.Giver : s?.Kind == "talk" ? s.Npc : s?.Kind == "sect" ? "sugia" : "";
            string map = !string.IsNullOrEmpty(npc) ? "lacha" : s?.Map ?? "lacha";
            if (g.Map.Def.Id != map) { g.Travel(map); return; }
            if (!string.IsNullOrEmpty(npc)) { if (g.NearNpc(npc)) Talk(npc); else g.GoNpc(npc); return; }
            foreach (var o in g.Qobjs) if (o.Quest == id) { g.MoveTo(o.X, o.Y); return; }
            if (s?.Mob == null) return;
            if (World.MOBS[s.Mob]?.Boss == true) { if (g.Map.Boss != null) g.MoveTo(g.Map.Boss.X, g.Map.Boss.Y); return; }
            foreach (var cp in g.Map.Camps) if (cp.Mob == s.Mob) { g.MoveTo(cp.X, cp.Y); return; }
        }

        /// <summary>Bàn phím, chuột (chỉ Input System)</summary>
        void Manual(float dt)
        {
            var g = G; var kb = Keyboard.current; var mouse = Mouse.current;
            if (kb != null && !Hud.Typing)
            {
                int sx = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1 : 0) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1 : 0);
                int sy = (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1 : 0) - (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1 : 0);
                if (sx != 0 || sy != 0) { B.Yield(); g.Nudge(sx + sy, sy - sx); }
                if (kb != keysOf) { keysOf = kb; keys = new[] { kb.digit1Key, kb.digit2Key, kb.digit3Key, kb.digit4Key, kb.digit5Key, kb.digit6Key }; }
                for (int i = 0; i < keys.Length; i++) if (keys[i].wasPressedThisFrame) UseSkill(i);
                if (kb.qKey.wasPressedThisFrame) Pot("hp");
                if (kb.eKey.wasPressedThisFrame) Pot("mp");
                if (kb.spaceKey.wasPressedThisFrame || kb.zKey.wasPressedThisFrame) ToggleBot();
                if (kb.escapeKey.wasPressedThisFrame) { if (Hud.Panels != null && Hud.Panels.IsOpen) Hud.Panels.Close(); else Hud.CloseNpc(); }
                if (kb.tabKey.wasPressedThisFrame) Cycle();
            }
            // Joystick ảo (màn cảm ứng) đi như WASD: sx sang phải, sy xuống dưới màn hình
            var st = Hud.Stick;
            if (st.sqrMagnitude > 0.04f) { float sx = st.x, sy = -st.y; B.Yield(); g.Nudge(sx + sy, sy - sx); }
            // Vừa có chạm thì bỏ chuột: trình duyệt điện thoại giả lập sự kiện chuột sau mỗi lần chạm
            if (Touches(g, dt)) { View.Hover = 0; return; }
            if (mouse == null) return;
            Vector2 mp = mouse.position.ReadValue();
            bool overUi = Hud.OverUi(mp);
            float wheel = mouse.scroll.ReadValue().y;
            if (!overUi && Mathf.Abs(wheel) > 0.01f) View.ZoomStep(wheel > 0 ? -1 : 1);
            View.Hover = overUi ? 0 : View.PickMob(g, mp)?.Id ?? 0;
            if (mouse.leftButton.wasPressedThisFrame && !overUi) Click(mp);
            if (!mouse.leftButton.isPressed) hold = null;
            else if (hold != null && (holdT += dt) > 0.22f)
            {
                // Giữ chuột trên đất: đi theo con trỏ
                holdT = 0.1f; var w = View.ScreenToSim(mp); B.Yield(); g.MoveTo(w.x, w.y);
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
                holdT = 0.1f; var w = View.ScreenToSim(a); B.Yield(); g.MoveTo(w.x, w.y);
            }
            return Time.unscaledTime - lastTouch < TOUCH_QUIET;
        }

        void Click(Vector2 mp)
        {
            var g = G;
            var m = View.PickMob(g, mp);
            if (m != null) { B.Yield(); g.Attack(m.Id); return; }
            var n = View.PickNpc(g, mp);
            if (n != null)
            {
                if (B.On) B.Stop();
                if (g.NearNpc(n.Id)) Talk(n.Id); else g.GoNpc(n.Id);
                return;
            }
            var w = View.ScreenToSim(mp); B.Yield();
            if (g.MoveTo(w.x, w.y)) View.Mark(w);
            hold = mp; holdT = 0;
        }

        /// <summary>Tab: chuyển mục tiêu sang con quái kế tiếp gần nhất</summary>
        void Cycle()
        {
            var g = G; var p = g.Player; var l = new List<Actor>();
            foreach (var m in g.Mobs) if (m.Hp > 0 && Dist(m, p) < 9) l.Add(m);
            if (l.Count == 0) return;
            l.Sort((a, b) => Dist(a, p).CompareTo(Dist(b, p)));
            int i = g.Order == null ? -1 : l.FindIndex(m => m.Id == g.Order.Target);
            B.Yield(); g.Attack(l[(i + 1) % l.Count].Id);
        }

        static double Dist(Actor a, Actor b) { double dx = a.X - b.X, dy = a.Y - b.Y; return Math.Sqrt(dx * dx + dy * dy); }
    }
}
