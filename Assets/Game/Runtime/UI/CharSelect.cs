using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using CharT = LacKiem.Sim.Char;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màn chọn nhân vật (chủ dự án 23/12/2026: nhiều nhân vật cùng một tài khoản đồng bộ; 27/12/2026: làm theo màn chọn nhân vật JX2).
    /// Bố cục theo cửa sổ [SelRole] của client (ui/fb1b47c4.txt): tranh nền đền đá của client phủ cả màn, nhân vật đang chọn đứng giữa
    /// bằng hình 3D (Portrait3D riêng, dựng từ ô lưu vì App chưa dựng Game), dưới chân là bảng tên (tên, cấp, phái theo màu phái, bản lưu
    /// đang ở đâu) và nút Bắt đầu; tấm "Chọn nhân vật" của client giữ SaveStore.SLOTS ô, ô đang chọn có khung sáng xanh, dưới tấm là nút
    /// Tạo mới nhân vật, Xóa nhân vật. Màn ngang: tấm đứng bên phải như client; màn dọc: tấm giãn ngang dưới nhân vật, nút Bắt đầu ở đáy.
    /// Tranh, nút lấy từ client qua Tools/Jx2Gen/gen_ui.py (cs_*); thiếu tranh thì về khung tối và nút vàng.
    /// Ô có nhân vật thì Bắt đầu (bản chỉ có trên server thì SaveSync.BeforeLoad kéo về), ô trống thì Tạo mới nhân vật; Xóa bấm hai lần, xóa
    /// cả bản trên server (bản đó vào lịch sử). Đăng nhập đồng bộ nằm trong hộp riêng mở bằng nút Đồng bộ (tự mở khi máy chưa có nhân vật
    /// nào mà chưa đăng nhập, để máy mới lấy nhân vật về mà không phải tạo nhân vật tạm). UIDocument riêng trên HUD như NewCharScreen.
    /// </summary>
    public sealed class CharSelect : MonoBehaviour
    {
        App app; Action<int> pick; JArray remote;
        PanelSettings ps; VisualElement root;
        int armDel = -1; string msg; bool wait;
        string lName = "", lPw = "", lDev;
        /// <summary>Ô đang chọn; hộp đồng bộ đang mở; đã dựng cây giao diện theo cỡ màn (lw × lh)</summary>
        int sel; bool syncOpen, built; float lw, lh;

        /// <summary>
        /// Soi bằng DevShot (-lk-charsel): DevPeek thay SaveStore.Peek bằng ô nhân vật giả chỉ trong bộ nhớ (null là đọc file lưu thật, có
        /// DevPeek thì Xóa không đụng file lưu, nhân vật 3D dựng từ tên, cấp, phái, giới tính của ô giả, mặc đồ JX2 hợp cấp); DevSync giả
        /// trạng thái đồng bộ mà không gọi mạng: 0 theo SaveSync thật, 1 chưa đăng nhập, 2 đã đăng nhập tài khoản DevAccount trên máy
        /// DevDevice; DevSyncOpen mở sẵn hộp đồng bộ
        /// </summary>
        public static Func<int, SaveStore.Brief?> DevPeek;
        public static int DevSync;
        public static string DevAccount, DevDevice;
        public static bool DevSyncOpen;

        bool SyncOn => DevSync > 0 || app.Sync.On;
        bool SyncActive => DevSync > 0 ? DevSync == 2 : app.Sync.Active;
        string Account => DevSync == 2 ? DevAccount : app.Sync.Account;
        string Device => DevSync == 2 ? DevDevice : app.Sync.Device;

        public static CharSelect Show(App app, JArray remote, Action<int> pick)
        {
            var go = new GameObject("CharSelect"); go.SetActive(false); go.transform.SetParent(app.transform, false);
            var s = go.AddComponent<CharSelect>(); s.app = app; s.remote = remote; s.pick = pick;
            go.SetActive(true);
            return s;
        }

        /// <summary>Đã dựng cây giao diện theo cỡ màn (DevShot chờ cái này trước khi chụp)</summary>
        public bool Ready => root != null && built;

        /// <summary>Soi bằng DevShot: vẽ màn chọn vào texture rt thay vì màn hình (cỡ panel theo cỡ texture); null là trả về màn hình</summary>
        public void RenderTo(RenderTexture rt)
        {
            ps.targetTexture = rt; ps.clearColor = rt != null; ps.colorClearValue = new Color(0, 0, 0, 0);
            snow.Fake = rt != null ? new Vector2Int(rt.width, rt.height) : default;
        }

        /// <summary>Tuyết rơi (Snow) trên tranh nền, dưới tấm chọn và nút; giữ qua các lần dựng lại cây để hạt không gieo lại</summary>
        Snow snow;

        void Awake()
        {
            ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.name = "lk-chonnv";
            ps.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = Quality.UiRef;
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = 50;
            snow = new Snow(50);
        }

        void Start()
        {
            sel = Latest();
            bool none = true; for (int i = 0; i < SaveStore.SLOTS; i++) if (!Empty(i)) none = false;
            syncOpen = DevSyncOpen || (SyncOn && !SyncActive && none);
            var go = new GameObject("UIDocument"); go.SetActive(false); go.transform.SetParent(transform, false);
            var doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps;
            go.SetActive(true);
            root = doc.rootVisualElement;
            root.style.position = Position.Absolute; root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;
            // Bố cục theo cỡ thật của panel: dựng lại khi cỡ đổi (xoay màn, đổi cỡ cửa sổ)
            root.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                float w = root.resolvedStyle.width, h = root.resolvedStyle.height;
                if (!built || Mathf.Abs(w - lw) > 1 || Mathf.Abs(h - lh) > 1) Render();
            });
            Render();
        }

        void OnDestroy() { if (ps != null) Destroy(ps); }

        void Update()
        {
            if (pv != null && cur != null && curLook != null)
            {
                try { pv.Draw(cur, curLook, Time.unscaledDeltaTime); }
                catch (Exception e)
                {
                    // Dựng hình hỏng thì về bóng người, không lặp lỗi mỗi khung
                    Debug.LogWarning($"[LacKiem] Màn chọn nhân vật không vẽ được nhân vật 3D: {e.Message}");
                    pv.Show(false); pv = null; Render();
                }
            }
            var kb = Keyboard.current; if (kb == null || root == null) return;
            if (syncOpen) { if (kb.escapeKey.wasPressedThisFrame) { syncOpen = false; msg = null; Render(); } return; }
            if (kb.upArrowKey.wasPressedThisFrame) Select((sel + SaveStore.SLOTS - 1) % SaveStore.SLOTS);
            else if (kb.downArrowKey.wasPressedThisFrame) Select((sel + 1) % SaveStore.SLOTS);
            else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Pick(sel);
        }

        /* ---------- Dữ liệu ô ---------- */

        JObject Remote(int slot)
        {
            if (remote == null) return null;
            foreach (var t in remote) if (t is JObject o && o.Value<int>("slot") == slot) return o;
            return null;
        }

        SaveStore.Brief? Local(int i) => DevPeek != null ? DevPeek(i) : SaveStore.Peek(i);
        bool Empty(int i) => Local(i) == null && Remote(i) == null;

        /// <summary>Ô lưu gần nhất (giờ lưu trong máy hay trên server), để mở màn là chọn sẵn nhân vật vừa chơi như client</summary>
        int Latest()
        {
            int best = -1; double at = -1;
            for (int i = 0; i < SaveStore.SLOTS; i++)
            {
                var loc = Local(i); var rem = Remote(i);
                if (loc == null && rem == null) continue;
                double t = Math.Max(loc?.Seen ?? 0, rem?.Value<double?>("savedAt") ?? 0);
                if (t > at) { at = t; best = i; }
            }
            return best >= 0 ? best : 0;
        }

        void Reload()
        {
            wait = true; Render();
            StartCoroutine(app.Sync.FetchList(r => { remote = r; wait = false; Render(); }));
        }

        static string Clock(double ms) => ms > 0 ? DateTimeOffset.FromUnixTimeMilliseconds((long)ms).ToOffset(TimeSpan.FromHours(7)).ToString("HH:mm dd/MM") : "";

        static string SectName(string id) => id != null && Skills.SECTS.TryGet(id, out var s) ? s.Name : "Tân Thủ";

        /// <summary>Màu phái: màu linh quang của phái (SectDef.Aura), phái không có thì màu nhấn của áo</summary>
        static string SectCol(string id)
        {
            if (id == null || !Skills.SECTS.TryGet(id, out var s)) return "#d9c49a";
            return !string.IsNullOrEmpty(s.Aura) ? s.Aura : !string.IsNullOrEmpty(s.C3) ? s.C3 : "#d9c49a";
        }

        /// <summary>Tên, phái, cấp của ô (bản trong máy trước, không có thì bản trên server)</summary>
        void Info(int i, out string name, out string sect, out double lvl)
        {
            var loc = Local(i); var rem = Remote(i);
            name = loc?.Name ?? rem?.Value<string>("name") ?? ""; sect = loc?.Sect ?? rem?.Value<string>("sect");
            lvl = loc?.Lvl ?? rem?.Value<double?>("lvl") ?? 1;
        }

        /// <summary>Bản lưu nằm ở đâu, câu đầy đủ cho bảng tên</summary>
        string Where(int i)
        {
            var loc = Local(i); var rem = Remote(i);
            return loc != null && rem != null ? $"Trong máy (lưu {Clock(loc.Value.Seen)}) và trên server (lưu {Clock(rem.Value<double?>("savedAt") ?? 0)} trên {rem.Value<string>("device")})"
                : loc != null ? $"Chỉ trong máy này, lưu {Clock(loc.Value.Seen)}"
                : $"Trên server, lưu {Clock(rem.Value<double?>("savedAt") ?? 0)} trên {rem.Value<string>("device")}: vào là lấy về máy này";
        }

        /// <summary>Bản lưu nằm ở đâu, chữ ngắn cho ô của tấm chọn</summary>
        string WhereShort(int i)
        {
            var loc = Local(i); var rem = Remote(i);
            return loc != null && rem != null ? "Trong máy và trên server" : loc != null ? "Chỉ trong máy này" : "Chỉ trên server";
        }

        double SavedAt(int i) => Math.Max(Local(i)?.Seen ?? 0, Remote(i)?.Value<double?>("savedAt") ?? 0);

        /* ---------- Nhân vật 3D ---------- */

        /// <summary>
        /// RenderTexture khung nhân vật của màn chọn (vuông: khung đứng hẹp 560 × 900 từng cắt mất vũ khí cầm ngang, nhất là lúc kéo xoay) và tỉ lệ
        /// ngang trên cao của nó
        /// </summary>
        const int RT_W = 900, RT_H = 900;
        const float ASPECT = (float)RT_W / RT_H;
        /// <summary>Nhân vật đọc từ ô lưu (null: ô không có bản trong máy hay đọc không được), giữ tới khi ô đổi</summary>
        readonly Dictionary<int, CharT> chars = new Dictionary<int, CharT>();
        /// <summary>Hai bản Portrait3D theo dáng nam, nữ (dựng lần đầu cần), bản đang hiện và nhân vật nó đang mặc</summary>
        Portrait3D pvNam, pvNu, pv; bool triedNam, triedNu, modelDone;
        CharT cur; Look curLook;

        /// <summary>
        /// Nhân vật của ô i dựng từ chuỗi save (SaveFile.Parse, không ghi gì ra file), để Portrait3D mặc đúng đồ, ngoại trang; ô chỉ có trên
        /// server thì null (danh sách server không kèm save). Ô giả của DevShot dựng nhân vật mới theo tên, phái, cấp, giới tính
        /// </summary>
        CharT CharOf(int i)
        {
            if (chars.TryGetValue(i, out var c)) return c;
            var loc = Local(i);
            if (loc == null) c = null;
            else if (DevPeek != null) c = Fake(loc.Value);
            else
            {
                try { c = SaveFile.Parse(SaveStore.ReadRaw(i), App.NowMs()); }
                catch (Exception e) { Debug.LogWarning($"[LacKiem] Màn chọn nhân vật không đọc được ô {i + 1}: {e.Message}"); c = null; }
            }
            chars[i] = c;
            return c;
        }

        /// <summary>Nhân vật giả cho DevShot: Tân Thủ mới đặt phái, cấp theo ô giả, mặc vũ khí, mão, áo, hạ y JX2 cao nhất hợp cấp và dáng</summary>
        static CharT Fake(SaveStore.Brief b)
        {
            var c = Chars.NewChar(b.Name ?? "Thiếu hiệp", new NewLook { Species = "cao", Gender = b.Gender ?? "nam" }, BotConfig.DefaultBot(), 0);
            c.Sect = b.Sect ?? "tanthu"; c.Lvl = b.Lvl;
            int body = c.Gender == "nu" ? 3 : 1, sex = body == 3 ? 2 : 1;
            var wts = Skills.SECTS.TryGet(c.Sect, out var sd) ? sd.EntryWeaponTypes : null;
            double id = 1;
            foreach (var slot in new[] { "weapon", "helm", "armor", "pants" })
            {
                ItemTpl best = null;
                foreach (var t in Jx2Items.ALL)
                {
                    if (t.Slot != slot || string.IsNullOrEmpty(t.Look) || t.RSect != null || t.Line != null || t.Lvl > c.Lvl) continue;
                    if (t.Body != 0 && t.Body != body) continue;
                    if (t.Sex != 0 && t.Sex != sex) continue;
                    if (slot == "weapon" && (wts == null || !wts.Contains(t.WType))) continue;
                    if (best == null || t.Lvl > best.Lvl) best = t;
                }
                if (best == null) continue;
                c.Equip[slot] = new Item { Id = id++, Slot = slot, Lvl = best.Lvl, Q = 2, Name = "", Affix = new List<Affix>(), Dur = 1, DurMax = 1, T = best.Id, WeaponType = slot == "weapon" ? best.WType : null };
            }
            return c;
        }

        Portrait3D Pv(ref Portrait3D p, ref bool tried, string gender)
        {
            if (tried) return p;
            tried = true;
            try { p = Portrait3D.Create(transform, gender, RT_W, RT_H); }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Màn chọn nhân vật không dựng được nhân vật 3D: {e.Message}"); p = null; }
            // Khung từ đầu tới chân, chừa chút trên đầu; nhìn gần ngang tầm mắt, quay 3/4 về máy quay như client
            if (p != null) { p.Fill = 1.16f; p.Center = 0.53f; p.Pitch = 5; p.Yaw0 = 200; }
            return p;
        }

        /// <summary>
        /// Nhân vật 3D theo ô đang chọn: đổi ô thì mặc theo nhân vật mới (đổi dáng nam, nữ thì đổi bản), về góc 3/4. Ô không dựng được
        /// nhân vật (trống, chỉ trên server, save hỏng) hay máy thiếu bộ nhân vật thì pv null, Stage vẽ bóng người
        /// </summary>
        void EnsureModel()
        {
            var c = CharOf(sel);
            if (modelDone && ReferenceEquals(c, cur)) return;
            modelDone = true; cur = c; curLook = null;
            Portrait3D want = null;
            if (c != null)
            {
                want = c.Gender == "nu" ? Pv(ref pvNu, ref triedNu, "nu") : Pv(ref pvNam, ref triedNam, "nam");
                if (want != null) { curLook = Chars.LookOf(c); want.Yaw = want.Yaw0; }
            }
            if (pvNam != null && pvNam != want) pvNam.Show(false);
            if (pvNu != null && pvNu != want) pvNu.Show(false);
            pv = want;
            pv?.Show(true);
        }

        /* ---------- Thao tác ---------- */

        void Select(int i)
        {
            if (i == sel) return;
            sel = i; armDel = -1; msg = null;
            Render();
        }

        void Pick(int i) { if (wait) return; Destroy(gameObject); pick(i); }

        /// <summary>Tạo mới nhân vật: ô đang chọn trống thì tạo ở đó, không thì ở ô trống đầu tiên</summary>
        void Create()
        {
            if (wait) return;
            if (Empty(sel)) { Pick(sel); return; }
            for (int i = 0; i < SaveStore.SLOTS; i++) if (Empty(i)) { Pick(i); return; }
        }

        bool AnyEmpty() { for (int i = 0; i < SaveStore.SLOTS; i++) if (Empty(i)) return true; return false; }

        void Delete(int i, JObject rem)
        {
            if (wait || DevPeek != null) return;
            if (armDel != i) { armDel = i; msg = null; Render(); return; }
            armDel = -1;
            chars.Remove(i);
            if (rem == null || !app.Sync.Active) { SaveStore.Delete(i); msg = null; Render(); return; }
            wait = true; Render();
            StartCoroutine(app.Sync.DeleteSlot(i, rem.Value<long>("rev"), e =>
            {
                if (e == null) SaveStore.Delete(i);
                msg = e; Reload();
            }));
        }

        void Login()
        {
            // Đang soi bằng DevShot (đồng bộ giả) thì không gọi mạng
            if (wait || DevPeek != null) return;
            if (lName.Trim().Length < 2 || lPw.Length == 0) { msg = "Nhập tên tài khoản và mật khẩu."; Render(); return; }
            wait = true; msg = null; Render();
            app.Sync.StartLogin(lName.Trim().ToLowerInvariant(), lPw, lDev, e =>
            {
                lPw = ""; wait = false; msg = e;
                if (e == null) { syncOpen = false; Reload(); } else Render();
            }, false);
        }

        /* ---------- Dựng giao diện ---------- */

        /// <summary>Lớp tối đậm ở đáy, nhạt dần tới giữa, hơi tối lại ở mép trên (USS không có gradient), để chữ đọc rõ trên tranh nền</summary>
        static Texture2D shade;
        static Texture2D Shade
        {
            get
            {
                if (shade != null) return shade;
                const int N = 128;
                shade = new Texture2D(1, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "chonnv-toi" };
                var px = new Color32[N];
                for (int y = 0; y < N; y++)
                {
                    // Hàng 0 là đáy tranh
                    float t = (y + 0.5f) / N;
                    float bot = Mathf.SmoothStep(0, 1, Mathf.Clamp01((0.42f - t) / 0.42f)), top = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - 0.8f) / 0.2f));
                    px[y] = new Color32(2, 4, 6, (byte)(255 * Mathf.Max(0.78f * bot, 0.5f * top)));
                }
                shade.SetPixels32(px); shade.Apply();
                return shade;
            }
        }

        /// <summary>
        /// Nền cắt 9 mảnh từ tranh JX2 tên n (bề ngang gốc sw): bốn mép l, t, r, b điểm ảnh gốc hiện ở tỉ lệ k, phần giữa giãn. Bản web có
        /// thể hạ cỡ tranh nên số cắt tính theo cỡ tranh đang có. Thiếu tranh thì khung tối viền xanh
        /// </summary>
        static VisualElement Nine(string n, float sw, float l, float t, float r, float b, float k)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            var tex = Jx2Win.Tex(n);
            if (tex == null) { e.style.backgroundColor = C(Theme.BG2, 0.92f); Border(e, "#5f8a84", 0.7f); Radius(e, 4); return e; }
            float q = tex.width / sw;
            e.style.backgroundImage = new StyleBackground(tex);
            e.style.unitySliceLeft = Mathf.RoundToInt(l * q); e.style.unitySliceTop = Mathf.RoundToInt(t * q);
            e.style.unitySliceRight = Mathf.RoundToInt(r * q); e.style.unitySliceBottom = Mathf.RoundToInt(b * q);
            e.style.unitySliceScale = k / q;
            return e;
        }

        static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute; e.style.left = x; e.style.top = y; e.style.width = w; e.style.height = h;
        }

        /// <summary>Chữ viền đen để đọc rõ trên tranh</summary>
        static Label Out(Label l, float w = 0.2f) { l.style.unityTextOutlineColor = new Color(0, 0, 0, 0.92f); l.style.unityTextOutlineWidth = w; return l; }

        /// <summary>Chữ một dòng, tràn thì ba chấm</summary>
        static Label One(string t, float size, string col, bool bold = false)
        {
            var l = Lbl(t, Mathf.Max(10, Mathf.RoundToInt(size)), col, bold);
            l.style.whiteSpace = WhiteSpace.NoWrap; l.style.overflow = Overflow.Hidden; l.style.textOverflow = TextOverflow.Ellipsis;
            return l;
        }

        /// <summary>Nút tranh JX2 ba khung cỡ tranh nhân k; thiếu tranh thì nút vàng mây cuộn mang chữ text</summary>
        static Button Art(string name, string text, Action fn, float k, bool on)
        {
            if (Jx2Win.Tex(name) != null) return Jx2Win.ArtBtn(name, text, fn, k, on);
            var b = UiArt.Gold(text, fn, 26 * k, Mathf.RoundToInt(11 * k));
            b.SetEnabled(on); if (!on) b.style.opacity = 0.45f;
            return b;
        }

        /// <summary>Cỡ nút tranh name nhân k (như Jx2Win.ArtBtn); thiếu tranh thì cỡ gốc w × h nhân k</summary>
        static Vector2 ArtSize(string name, float w, float h, float k)
        {
            var t = Jx2Win.Tex(name);
            return t != null ? new Vector2(t.width * k, t.height * k) : new Vector2(w * k, h * k);
        }

        void Render()
        {
            if (root == null) return;
            float W = root.resolvedStyle.width, H = root.resolvedStyle.height;
            // Chưa có cỡ (khung đầu): chờ GeometryChangedEvent
            if (float.IsNaN(W) || float.IsNaN(H) || W < 50 || H < 50) return;
            lw = W; lh = H; built = true;
            root.Clear();
            UseBody(root);
            root.style.color = C(Theme.TX1); root.style.fontSize = 16;
            root.style.backgroundColor = C(Theme.BG0, 1);
            EnsureModel();

            var bg = Jx2Win.Tex("cs_bg");
            if (bg != null) { var im = new Image { image = bg, scaleMode = ScaleMode.ScaleAndCrop, pickingMode = PickingMode.Ignore }; Abs(im, 0, 0, 0, 0); root.Add(im); }
            var sh = new Image { image = Shade, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; Abs(sh, 0, 0, 0, 0); root.Add(sh);
            root.Add(snow);

            float g = Mathf.Clamp(Mathf.Min(W, H) * 0.03f, 12, 32);
            if (W >= H) Wide(W, H, g); else Tall(W, H, g);
            if (syncOpen && SyncOn) root.Add(SyncBox(W, H, g));
        }

        /// <summary>Chiều cao gốc của tấm chọn: tấm đứng của màn ngang (ô 117 × 65 bước 74 như client), tấm giãn ngang của màn dọc (ô cao 42 bước 48)</summary>
        static float PanelH(bool rows) => rows ? 41 + SaveStore.SLOTS * 48 - 6 + 40 : 41 + SaveStore.SLOTS * 74 - 9 + 27;

        /// <summary>
        /// Màn ngang: tấm chọn đứng sát mép phải, cao gần hết màn (tỉ lệ k theo chiều cao), hai nút dưới tấm; tên game, nút Đồng bộ ở góc trái
        /// trên; nhân vật đứng giữa phần còn lại, bảng tên và nút Bắt đầu dưới chân
        /// </summary>
        void Wide(float W, float H, float g)
        {
            float ph0 = PanelH(false), extra = 6 + 24 + 4 + 24;
            float k = Mathf.Clamp((H - 2 * g) / (ph0 + extra), 0.7f, 2.6f);
            k = Mathf.Min(k, W * 0.3f / 148);
            float pw = 148 * k, ph = ph0 * k, px = W - g - pw, py = Mathf.Max(g, (H - (ph0 + extra) * k) / 2);
            root.Add(Panel(px, py, pw, ph, k, false));
            var bn = NewBtn(k); Abs(bn, px + 12 * k, py + ph + 6 * k); root.Add(bn);
            var bd = DelBtn(k); Abs(bd, px + 12 * k, py + ph + 34 * k); root.Add(bd);

            float tfs = Mathf.Clamp(H * 0.045f, 22, 46);
            var top = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(top, g, g); top.style.maxWidth = W * 0.42f;
            top.Add(Out(Lbl("Lạc Hà Kiếm Ký", Mathf.RoundToInt(tfs), "#e8c46a", true), 0.25f));
            if (SyncOn)
            {
                var r = Row(); r.style.marginTop = tfs * 0.2f;
                r.Add(SyncBtn(tfs * 0.95f, Mathf.RoundToInt(tfs * 0.42f)));
                var st = Out(Lbl(Status(), Mathf.RoundToInt(tfs * 0.4f), StatusCol())); st.style.marginLeft = 8; st.style.flexShrink = 1;
                r.Add(st); top.Add(r);
            }
            root.Add(top);
            float titleR = g + Mathf.Min(W * 0.42f, tfs * 7.5f), titleB = g + tfs * 1.3f + (SyncOn ? tfs * 1.2f : 0);

            float x0 = g, x1 = px - g, cx = (x0 + x1) / 2, colW = x1 - x0;
            float kb = k * 1.25f, btnH = 29 * kb;
            float plateH = Mathf.Clamp(H * 0.15f, 96, 180), msgH = Mathf.Clamp(H * 0.032f, 18, 34), gap = 6;
            float mh = H - 2 * g - plateH - btnH - msgH - 3 * gap, topY = g;
            // Màn hẹp (gần 4:3): nhân vật đè lên tên game thì hạ xuống dưới khối tên
            if (cx - mh * ASPECT / 2 < titleR) { topY = titleB + gap; mh = H - g - topY - plateH - btnH - msgH - 3 * gap; }
            float mw = mh * ASPECT;
            root.Add(Stage(cx - mw / 2, topY, mw, mh));
            float plw = Mathf.Min(colW, Mathf.Max(mw * 1.6f, 460)), ply = topY + mh + gap;
            root.Add(Plate(cx - plw / 2, ply, plw, plateH));
            var go = StartBtn(kb, out var gs); Abs(go, cx - gs.x / 2, ply + plateH + gap); root.Add(go);
            var m = MsgLbl(msgH * 0.62f); if (m != null) { Place(m, cx - plw / 2, ply + plateH + gap + btnH + 4, plw, msgH); root.Add(m); }
        }

        /// <summary>
        /// Màn dọc: thanh trên có tên game và nút Đồng bộ; nhân vật đứng giữa, bảng tên dưới chân; tấm chọn giãn đủ bề ngang, mỗi ô một hàng;
        /// hàng Tạo mới nhân vật, Xóa nhân vật; nút Bắt đầu ở đáy cho ngón cái
        /// </summary>
        void Tall(float W, float H, float g)
        {
            float tfs = Mathf.Clamp(W * 0.055f, 20, 44);
            float barH = tfs * 1.3f + (SyncOn ? tfs * 0.6f : 0);
            var bar = Row(); Abs(bar, g, g, g, null); bar.style.justifyContent = Justify.SpaceBetween; bar.style.alignItems = Align.FlexStart;
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.flexShrink = 1; left.style.minWidth = 0;
            left.Add(Out(Lbl("Lạc Hà Kiếm Ký", Mathf.RoundToInt(tfs), "#e8c46a", true), 0.25f));
            if (SyncOn) left.Add(Out(One(Status(), tfs * 0.42f, StatusCol())));
            bar.Add(left);
            if (SyncOn) { var sb = SyncBtn(tfs * 1.05f, Mathf.RoundToInt(tfs * 0.45f)); sb.style.flexShrink = 0; sb.style.marginLeft = 8; bar.Add(sb); }
            root.Add(bar);

            float plateH = Mathf.Clamp(H * 0.085f, 90, 150), gap = 8;
            float ph0 = PanelH(true), fixK = ph0 + 6 + 24 + 29 * 1.25f;
            float k = Mathf.Clamp(Mathf.Min(W / 420f, (H * 0.64f - plateH - barH - 2 * g - 4 * gap) / fixK), 0.7f, 2.4f);
            float kb = k * 1.25f, btnH = 29 * kb, pw = W - 2 * g, ph = ph0 * k;
            float yStart = H - g - btnH;
            var go = StartBtn(kb, out var gs); Abs(go, W / 2 - gs.x / 2, yStart); root.Add(go);
            float yRow = yStart - gap - 24 * k;
            var bn = NewBtn(k); var bd = DelBtn(k); float rw = (124 + 10 + 124) * k;
            Abs(bn, W / 2 - rw / 2, yRow); Abs(bd, W / 2 + rw / 2 - 124 * k, yRow); root.Add(bn); root.Add(bd);
            float yPanel = yRow - 6 * k - ph;
            root.Add(Panel(g, yPanel, pw, ph, k, true));
            float plw = Mathf.Min(pw, 720), yPlate = yPanel - gap - plateH;
            root.Add(Plate(W / 2 - plw / 2, yPlate, plw, plateH));
            float yTop = g + barH + gap, yFeet = yPlate + plateH * 0.12f;
            float mh = Mathf.Max(80, yFeet - yTop), mw = mh * ASPECT;
            if (mw > W - 2 * g) { mw = W - 2 * g; mh = mw / ASPECT; }
            root.Add(Stage(W / 2 - mw / 2, yFeet - mh, mw, mh));
            // Lời báo (xóa, lỗi): dải tối ngay trên bảng tên
            var m = MsgLbl(Mathf.Clamp(W * 0.032f, 14, 22));
            if (m != null)
            {
                m.style.backgroundColor = C(Theme.BG0, 0.78f); Radius(m, 6); m.style.paddingLeft = m.style.paddingRight = 10; m.style.paddingTop = m.style.paddingBottom = 4;
                Abs(m, g, null, g, H - yPlate + 6); root.Add(m);
            }
        }

        /// <summary>Lời báo dưới nút Bắt đầu: nhắc bấm Xóa lần nữa, lỗi đồng bộ; null khi không có gì (hộp đồng bộ đang mở thì báo trong hộp)</summary>
        Label MsgLbl(float size)
        {
            string t = null;
            if (armDel >= 0 && armDel == sel)
            {
                Info(sel, out var name, out _, out _);
                t = $"Bấm Xóa nhân vật lần nữa để xóa {name}" + (Remote(sel) != null && SyncActive ? ", xóa cả bản trên server." : ".");
            }
            else if (!syncOpen && !string.IsNullOrEmpty(msg)) t = msg;
            if (t == null) return null;
            var l = Out(Lbl(t, Mathf.RoundToInt(size), "#ff9c86", true));
            l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal;
            return l;
        }

        string Status()
        {
            if (!SyncActive) return "Chưa đăng nhập đồng bộ";
            return wait ? $"Tài khoản {Account}, đang tải danh sách…" : remote == null ? $"Tài khoản {Account}, chưa lấy được danh sách" : $"Tài khoản {Account} trên {Device}";
        }
        string StatusCol() => SyncActive && remote != null ? "#5fd8c8" : Theme.TX3;

        Button SyncBtn(float h, int size)
        {
            var b = UiArt.Gold("Đồng bộ", () => { syncOpen = true; msg = null; Render(); }, h, size);
            b.tooltip = "Đăng nhập đồng bộ để lấy nhân vật từ máy khác";
            return b;
        }

        Button NewBtn(float k) => Art("cs_new", "Tạo mới nhân vật", Create, k, !wait && AnyEmpty());

        Button DelBtn(float k)
        {
            bool has = !Empty(sel);
            var b = Art("cs_del", "Xóa nhân vật", () => Delete(sel, Remote(sel)), k, !wait && has);
            // Đã bấm một lần: nút ngả đỏ, lời nhắc dưới nút Bắt đầu
            if (armDel == sel && has) b.style.unityBackgroundImageTintColor = new Color(1f, 0.5f, 0.45f);
            return b;
        }

        /// <summary>Nút lớn dưới chân nhân vật: Bắt đầu khi ô có nhân vật, Tạo mới nhân vật khi ô trống (cùng chiều cao); s là cỡ nút</summary>
        Button StartBtn(float kb, out Vector2 s)
        {
            if (Empty(sel))
            {
                float k2 = 29 * kb / 24;
                s = ArtSize("cs_new", 124, 24, k2);
                return Art("cs_new", "Tạo mới nhân vật", () => Pick(sel), k2, !wait);
            }
            s = ArtSize("cs_ok", 170, 29, kb);
            return Art("cs_ok", "Bắt đầu", () => Pick(sel), kb, !wait);
        }

        /// <summary>
        /// Tấm "Chọn nhân vật" của client: nền cắt 9 mảnh (hoa văn bốn góc giữ nguyên), chữ tiêu đề giữa mép trên, SaveStore.SLOTS ô; ô đang
        /// chọn có khung sáng xanh. rows: tấm giãn ngang của màn dọc, mỗi ô một hàng thấp
        /// </summary>
        VisualElement Panel(float x, float y, float w, float h, float k, bool rows)
        {
            var p = new VisualElement { pickingMode = PickingMode.Ignore }; Place(p, x, y, w, h);
            var bg = Nine("cs_panel", 148, 38, 34, 38, 50, k); Abs(bg, 0, 0, 0, 0); p.Add(bg);
            var tt = Jx2Win.Tex("cs_title");
            if (tt != null) { var t = new Image { image = tt, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; Place(t, (w - 112 * k) / 2, 4 * k, 112 * k, 24 * k); p.Add(t); }
            else { var t = Out(Lbl("Chọn nhân vật", Mathf.RoundToInt(13 * k), "#e8c46a", true)); t.style.unityTextAlign = TextAnchor.MiddleCenter; Place(t, 0, 4 * k, w, 24 * k); p.Add(t); }
            float sx = 15 * k, sw = w - 31 * k, sh = (rows ? 42 : 65) * k, pitch = (rows ? 48 : 74) * k;
            for (int i = 0; i < SaveStore.SLOTS; i++) p.Add(Slot(i, sx, 41 * k + pitch * i, sw, sh, k, rows));
            return p;
        }

        /// <summary>Một ô của tấm chọn: tên, cấp và phái (màu phái), bản lưu ở đâu; ô trống ghi Ô trống. Bấm là chọn, bấm đúp là vào</summary>
        VisualElement Slot(int i, float x, float y, float w, float h, float k, bool rows)
        {
            var s = Nine("cs_slot", 117, 6, 6, 6, 6, k); Place(s, x, y, w, h); s.pickingMode = PickingMode.Position;
            s.RegisterCallback<ClickEvent>(e => { if (e.clickCount >= 2 && i == sel) Pick(i); else Select(i); });
            if (i == sel)
            {
                // Khung sáng xanh của ô đang chọn: trên nền ô, dưới chữ như client (viền sáng nằm cách mép tranh khoảng 3 điểm ảnh gốc)
                var ring = Nine("cs_ring", 123, 10, 10, 10, 10, k); Place(ring, -3 * k, -3 * k, w + 6 * k, h + 6 * k);
                if (Jx2Win.Tex("cs_ring") == null) { ring.style.backgroundColor = Color.clear; Border(ring, "#53e08c", 1, 2); }
                s.Add(ring);
            }
            float pad = 7 * k;
            if (Empty(i))
            {
                var l = Lbl("Ô trống", Mathf.RoundToInt((rows ? 11 : 10) * k), Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter;
                Abs(l, 0, 0, 0, 0); s.Add(l);
                return s;
            }
            Info(i, out var name, out var sect, out var lvl);
            string lv = $"Cấp {Fmt.Num(lvl)} · {SectName(sect)}";
            if (!rows)
            {
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(col, pad, 5 * k, pad, 4 * k); col.style.justifyContent = Justify.SpaceAround;
                col.Add(One(name, 11 * k, "#ffe27a", true));
                col.Add(One(lv, 9.5f * k, SectCol(sect), true));
                col.Add(One(WhereShort(i), 8.5f * k, Theme.TX3));
                s.Add(col);
                return s;
            }
            var row = Row(); Abs(row, pad, 3 * k, pad, 3 * k); row.style.justifyContent = Justify.SpaceBetween;
            var a = new VisualElement { pickingMode = PickingMode.Ignore }; a.style.flexShrink = 1; a.style.minWidth = 0; a.style.flexGrow = 1;
            a.Add(One(name, 12 * k, "#ffe27a", true));
            a.Add(One(lv, 10 * k, SectCol(sect), true));
            row.Add(a);
            var b = new VisualElement { pickingMode = PickingMode.Ignore }; b.style.flexShrink = 0; b.style.alignItems = Align.FlexEnd; b.style.marginLeft = 8 * k;
            var w1 = One(WhereShort(i), 8.5f * k, Theme.TX3); w1.style.unityTextAlign = TextAnchor.MiddleRight; b.Add(w1);
            var w2 = One($"Lưu {Clock(SavedAt(i))}", 8.5f * k, Theme.TX3); w2.style.unityTextAlign = TextAnchor.MiddleRight; b.Add(w2);
            row.Add(b);
            s.Add(row);
            return s;
        }

        /// <summary>
        /// Chỗ nhân vật đứng: hình 3D từ máy quay của Portrait3D (kéo ngang để xoay), quầng màu phái dưới chân. Không dựng được 3D (ô chỉ có
        /// trên server, máy thiếu bộ nhân vật, save hỏng) thì bóng người vẽ tay như bảng Nhân vật; ô trống thì bóng mờ
        /// </summary>
        VisualElement Stage(float x, float y, float w, float h)
        {
            var st = new VisualElement { pickingMode = PickingMode.Position }; Place(st, x, y, w, h);
            bool empty = Empty(sel);
            Info(sel, out _, out var sect, out _);
            var col = Theme.Col(SectCol(sect));
            var glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore, tintColor = new Color(col.r, col.g, col.b, empty ? 0.18f : 0.5f) };
            Place(glow, w * 0.25f, h * 0.9f, w * 0.5f, h * 0.11f); st.Add(glow);
            if (!empty && pv != null && cur != null && pv.Rt != null)
            {
                var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit };
                Abs(img, 0, 0, 0, 0);
                img.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv?.Grab(); e.StopPropagation(); } });
                st.Add(img);
                return st;
            }
            var tone = Theme.Of(sect);
            Color fill = empty ? new Color(0.6f, 0.65f, 0.66f, 0.16f) : Theme.Col(tone.Acd, 0.95f), line = empty ? new Color(0.8f, 0.85f, 0.86f, 0.25f) : Theme.Col(tone.Ac, 0.55f);
            var fig = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(fig, 0, 0, 0, 0);
            fig.generateVisualContent += ctx => CharPanel.DrawFigure(ctx.painter2D, fig.contentRect, fill, line, Color.clear);
            fig.RegisterCallback<GeometryChangedEvent>(_ => fig.MarkDirtyRepaint());
            st.Add(fig);
            return st;
        }

        /// <summary>Bảng tên dưới chân nhân vật (khung báo tin của màn đăng nhập client): tên, cấp và phái, bản lưu ở đâu; ô trống thì lời nhắc</summary>
        VisualElement Plate(float x, float y, float w, float h)
        {
            float kk = Mathf.Clamp(h / 120f, 0.7f, 1.6f);
            var p = Nine("cs_tip", 354, 22, 22, 22, 22, kk); Place(p, x, y, w, h);
            p.style.alignItems = Align.Center; p.style.justifyContent = Justify.Center;
            p.style.paddingLeft = p.style.paddingRight = 20 * kk; p.style.paddingTop = p.style.paddingBottom = 8 * kk;
            Label L(Label l) { l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.maxWidth = w - 40 * kk; p.Add(l); return l; }
            if (Empty(sel))
            {
                L(One("Ô trống", h * 0.22f, Theme.TX2, true));
                L(One($"Ô {sel + 1} chưa có nhân vật", h * 0.14f, Theme.TX3, true));
                L(Lbl("Bấm Tạo mới nhân vật để bước vào giang hồ.", Mathf.RoundToInt(Mathf.Max(11, h * 0.115f)), Theme.TX3));
                return p;
            }
            Info(sel, out var name, out var sect, out var lvl);
            L(Out(One(name, h * 0.24f, "#f2d58a", true), 0.15f));
            L(One($"Cấp {Fmt.Num(lvl)} · {SectName(sect)}", h * 0.15f, SectCol(sect), true));
            var wl = L(Lbl(Where(sel), Mathf.RoundToInt(Mathf.Max(11, h * 0.115f)), Theme.TX2)); wl.style.whiteSpace = WhiteSpace.Normal;
            return p;
        }

        /// <summary>
        /// Hộp đồng bộ (khung báo tin của client) giữa màn, lớp tối chặn bấm phía sau. Chưa đăng nhập: ô tài khoản, mật khẩu, tên máy và nút
        /// Đăng nhập (Enter trong ô gõ cũng đăng nhập); đã đăng nhập: tài khoản, máy, danh sách trên server và nút Tải lại danh sách. Trở lại
        /// (hay phím Esc) là đóng
        /// </summary>
        VisualElement SyncBox(float W, float H, float g)
        {
            var ov = new VisualElement { pickingMode = PickingMode.Position }; Abs(ov, 0, 0, 0, 0);
            ov.style.backgroundColor = new Color(0, 0, 0, 0.62f); ov.style.alignItems = Align.Center; ov.style.justifyContent = Justify.Center;
            float kk = Mathf.Clamp(Mathf.Min(W, H) / 620f, 1f, 1.8f);
            int fs = Mathf.RoundToInt(15 * kk);
            var box = Nine("cs_tip", 354, 22, 22, 22, 22, kk); box.pickingMode = PickingMode.Position;
            box.style.width = Mathf.Min(W - 2 * g, 330 * kk + 160);
            box.style.paddingLeft = box.style.paddingRight = 26 * kk; box.style.paddingTop = 18 * kk; box.style.paddingBottom = 16 * kk;
            ov.Add(box);
            var t = Out(Lbl("Đồng bộ nhân vật", Mathf.RoundToInt(fs * 1.35f), "#e8c46a", true)); t.style.unityTextAlign = TextAnchor.MiddleCenter; t.style.marginBottom = 8 * kk;
            box.Add(t);
            bool active = SyncActive;
            Label P(string s, string col) { var l = Lbl(s, fs, col); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 6 * kk; box.Add(l); return l; }
            if (!active)
            {
                P("Chưa đăng nhập đồng bộ: nhân vật chỉ nằm trong máy này.", Theme.TX3);
                P("Đăng nhập để lấy nhân vật từ máy khác về đây. Nhân vật chỉ có trên server sẽ hiện trong tấm chọn, bấm Bắt đầu là lấy về máy này.", Theme.TX2);
                lDev ??= app.Sync.Device ?? SaveSync.DefaultDevice;
                box.Add(Field("Tên tài khoản", lName, v => lName = v, false, 32, kk, fs, Login));
                box.Add(Field("Mật khẩu", lPw, v => lPw = v, true, 128, kk, fs, Login));
                box.Add(Field("Tên máy này", lDev, v => lDev = v, false, 32, kk, fs, Login));
            }
            else
            {
                P($"Đồng bộ: tài khoản {Account} trên {Device}.", "#5fd8c8");
                int n = 0; if (remote != null) foreach (var x in remote) if (x is JObject) n++;
                P(wait ? "Đang tải danh sách nhân vật trên server…" : remote == null ? "Chưa lấy được danh sách trên server."
                    : $"Trên server có {n} nhân vật. Ô chỉ có trên server thì bấm Bắt đầu là lấy về máy này.", Theme.TX2);
            }
            if (!string.IsNullOrEmpty(msg)) UseBold(P(msg, "#ff9c86"));
            var row = Row(); row.style.justifyContent = Justify.Center; row.style.marginTop = 8 * kk;
            float bh = 34 * kk;
            var ok = active ? UiArt.Gold(wait ? "Đang tải…" : "Tải lại danh sách", () => { if (!wait && DevPeek == null) Reload(); }, bh, Mathf.RoundToInt(fs * 0.95f))
                : UiArt.Gold(wait ? "Đang đăng nhập…" : "Đăng nhập", Login, bh, Mathf.RoundToInt(fs * 0.95f));
            ok.style.marginRight = 12 * kk; row.Add(ok);
            var back = Art("cs_back", "Trở lại", () => { syncOpen = false; msg = null; Render(); }, bh / 24f, true);
            row.Add(back);
            box.Add(row);
            return ov;
        }

        /// <summary>Ô gõ trên thanh ô gõ của màn đăng nhập client (cắt 9 mảnh giãn ngang): nhãn bên trái, chữ gõ màu ngọc; Enter gọi enter</summary>
        static VisualElement Field(string label, string v, Action<string> set, bool pw, int max, float kk, int fs, Action enter)
        {
            var row = Row(); row.style.marginBottom = 8 * kk;
            var l = Lbl(label, fs, "#bfb4a0"); l.style.width = 118 * kk; l.style.flexShrink = 0; row.Add(l);
            var f = new TextField { value = v, maxLength = max, isPasswordField = pw };
            f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.marginLeft = f.style.marginRight = f.style.marginTop = f.style.marginBottom = 0; f.style.fontSize = fs;
            f.textSelection.cursorColor = C("#e8c46a"); f.textSelection.selectionColor = C("#c9a24a", 0.45f);
            var input = f.Q(className: TextField.inputUssClassName);
            float hh = 36 * kk;
            if (input != null)
            {
                input.style.height = hh; input.style.minHeight = hh; input.style.color = C("#d8fff0"); input.style.justifyContent = Justify.Center;
                input.style.borderLeftWidth = input.style.borderRightWidth = input.style.borderTopWidth = input.style.borderBottomWidth = 0;
                var tex = Jx2Win.Tex("cs_input");
                if (tex != null)
                {
                    float q = tex.width / 171f, s = hh / 26f;
                    input.style.backgroundColor = Color.clear; input.style.backgroundImage = new StyleBackground(tex);
                    input.style.unitySliceLeft = Mathf.RoundToInt(17 * q); input.style.unitySliceRight = Mathf.RoundToInt(14 * q);
                    input.style.unitySliceTop = 0; input.style.unitySliceBottom = 0; input.style.unitySliceScale = s / q;
                    input.style.paddingLeft = 17 * s + 2; input.style.paddingRight = 14 * s + 2;
                }
                else { input.style.backgroundColor = C(Theme.BG1); Border(input, "#c9a24a", 0.6f); Radius(input, 5); input.style.paddingLeft = 8; }
            }
            f.RegisterValueChangedCallback(e => set(e.newValue));
            f.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) enter?.Invoke(); });
            row.Add(f);
            return row;
        }
    }
}
