using System;
using LacKiem.Data;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màn chọn nhân vật (chủ dự án 23/12/2026: nhiều nhân vật cùng một tài khoản đồng bộ). SaveStore.SLOTS ô, mỗi ô một nhân vật: tên,
    /// cấp, phái, bản lưu đang nằm ở đâu (trong máy, trên server hay cả hai, giờ lưu và máy lưu của bản trên server). Ô có nhân vật thì
    /// Vào (bản chỉ có trên server thì SaveSync.BeforeLoad kéo về), ô trống thì Tạo nhân vật; Xóa bấm hai lần, xóa cả bản trên server
    /// (bản đó vào lịch sử). Chưa đăng nhập đồng bộ thì có ô đăng nhập ngay ở đây, để máy mới lấy nhân vật về mà không phải tạo nhân vật
    /// tạm. UIDocument riêng trên HUD như NewCharScreen; App chưa dựng Game cho tới khi chọn ô.
    /// </summary>
    public sealed class CharSelect : MonoBehaviour
    {
        App app; Action<int> pick; JArray remote;
        PanelSettings ps; VisualElement root;
        int armDel = -1; string msg; bool wait;
        string lName = "", lPw = "", lDev;

        /// <summary>
        /// Soi bằng DevShot (-lk-charsel): DevPeek thay SaveStore.Peek bằng ô nhân vật giả chỉ trong bộ nhớ (null là đọc file lưu thật, có
        /// DevPeek thì Xóa không đụng file lưu); DevSync giả trạng thái đồng bộ mà không gọi mạng: 0 theo SaveSync thật, 1 chưa đăng nhập
        /// (có ô đăng nhập), 2 đã đăng nhập tài khoản DevAccount trên máy DevDevice
        /// </summary>
        public static Func<int, SaveStore.Brief?> DevPeek;
        public static int DevSync;
        public static string DevAccount, DevDevice;

        bool SyncOn => DevSync > 0 || app.Sync.On;
        bool SyncActive => DevSync > 0 ? DevSync == 2 : app.Sync.Active;

        public static CharSelect Show(App app, JArray remote, Action<int> pick)
        {
            var go = new GameObject("CharSelect"); go.SetActive(false); go.transform.SetParent(app.transform, false);
            var s = go.AddComponent<CharSelect>(); s.app = app; s.remote = remote; s.pick = pick;
            go.SetActive(true);
            return s;
        }

        /// <summary>Đã dựng cây giao diện (DevShot chờ cái này trước khi chụp)</summary>
        public bool Ready => root != null;

        /// <summary>Soi bằng DevShot: vẽ màn chọn vào texture rt thay vì màn hình (cỡ panel theo cỡ texture); null là trả về màn hình</summary>
        public void RenderTo(RenderTexture rt) { ps.targetTexture = rt; ps.clearColor = rt != null; ps.colorClearValue = new Color(0, 0, 0, 0); }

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
        }

        void Start()
        {
            var go = new GameObject("UIDocument"); go.SetActive(false); go.transform.SetParent(transform, false);
            var doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps;
            go.SetActive(true);
            root = doc.rootVisualElement;
            Render();
        }

        void OnDestroy() { if (ps != null) Destroy(ps); }

        JObject Remote(int slot)
        {
            if (remote == null) return null;
            foreach (var t in remote) if (t is JObject o && o.Value<int>("slot") == slot) return o;
            return null;
        }

        void Reload()
        {
            wait = true; Render();
            StartCoroutine(app.Sync.FetchList(r => { remote = r; wait = false; Render(); }));
        }

        static string Clock(double ms) => ms > 0 ? DateTimeOffset.FromUnixTimeMilliseconds((long)ms).ToOffset(TimeSpan.FromHours(7)).ToString("HH:mm dd/MM") : "";

        static string SectName(string id) => id != null && Skills.SECTS.TryGet(id, out var s) ? s.Name : "Tân Thủ";

        void Render()
        {
            if (root == null) return;
            root.Clear();
            UseBody(root);
            root.style.color = C(Theme.TX1); root.style.fontSize = 16;
            root.style.position = Position.Absolute; root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;
            root.style.backgroundColor = C(Theme.BG0, 1);
            root.style.alignItems = Align.Center; root.style.justifyContent = Justify.Center;

            var card = Box(24, Theme.BG2, 1);
            card.pickingMode = PickingMode.Position;
            card.style.width = Length.Percent(94); card.style.maxWidth = 720;
            root.Add(card);
            var title = Lbl("Lạc Hà Kiếm Ký", 36, "#e8c46a", true); title.style.unityTextAlign = TextAnchor.MiddleCenter; card.Add(title);
            var sub = Lbl("Chọn nhân vật", 20, Theme.TX2); sub.style.unityTextAlign = TextAnchor.MiddleCenter; sub.style.marginBottom = 10; card.Add(sub);

            var sy = app.Sync; bool on = SyncOn, active = SyncActive;
            string account = DevSync == 2 ? DevAccount : sy.Account, device = DevSync == 2 ? DevDevice : sy.Device;
            string acc = !on ? null : active ? $"Đồng bộ: tài khoản {account} trên {device}" + (wait ? ", đang tải danh sách…" : remote == null ? ", chưa lấy được danh sách trên server" : "")
                : "Chưa đăng nhập đồng bộ: nhân vật chỉ nằm trong máy này.";
            if (acc != null) { var a = Lbl(acc, 13, active && remote != null ? "#5fd8c8" : Theme.TX3); a.style.unityTextAlign = TextAnchor.MiddleCenter; a.style.marginBottom = 10; card.Add(a); }

            for (int i = 0; i < SaveStore.SLOTS; i++) card.Add(Row(i));

            if (!string.IsNullOrEmpty(msg)) { var m = Lbl(msg, 14, "#ff9c86"); m.style.whiteSpace = WhiteSpace.Normal; m.style.marginTop = 6; card.Add(m); }
            if (on && !active) card.Add(Login());
        }

        VisualElement Row(int i)
        {
            var loc = DevPeek != null ? DevPeek(i) : SaveStore.Peek(i); var rem = Remote(i);
            var r = Ui.Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 8;
            r.style.paddingLeft = r.style.paddingRight = 12; r.style.paddingTop = r.style.paddingBottom = 8;
            r.style.backgroundColor = C(Theme.BG1); Border(r, "#3f6e6a", loc != null || rem != null ? 1 : 0.4f); Radius(r, 4);
            var n = Lbl($"Ô {i + 1}", 13, "#5fd8c8", true); n.style.width = 44; n.style.flexShrink = 0; r.Add(n);
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0; r.Add(info);
            if (loc == null && rem == null)
            {
                info.Add(Lbl("Ô trống", 16, Theme.TX3));
                var mk = Btn("Tạo nhân vật", () => Pick(i), "#2d3a22", 14); UiIcons.Dress(mk, "tao_moi"); r.Add(mk);
                return r;
            }
            string name = loc?.Name ?? rem.Value<string>("name"), sect = loc?.Sect ?? rem.Value<string>("sect");
            double lvl = loc?.Lvl ?? rem.Value<double?>("lvl") ?? 1;
            info.Add(Lbl($"{name}  ·  cấp {Fmt.Num(lvl)}  ·  {SectName(sect)}", 17, Theme.TX1, true));
            string where = loc != null && rem != null ? $"Trong máy (lưu {Clock(loc.Value.Seen)}) và trên server (lưu {Clock(rem.Value<double?>("savedAt") ?? 0)} trên {rem.Value<string>("device")})"
                : loc != null ? $"Chỉ trong máy này, lưu {Clock(loc.Value.Seen)}"
                : $"Trên server, lưu {Clock(rem.Value<double?>("savedAt") ?? 0)} trên {rem.Value<string>("device")}: vào là lấy về máy này";
            var w = Lbl(where, 12, Theme.TX3); w.style.whiteSpace = WhiteSpace.Normal; info.Add(w);
            var go = Btn("Vào", () => Pick(i), "#2d3a22", 14); UiIcons.Dress(go, "vao"); r.Add(go);
            var del = Btn(armDel == i ? "Bấm lần nữa để xóa" : "Xóa", () => Delete(i, rem), armDel == i ? "#7a2418" : "#3a2418", 13); UiIcons.Dress(del, "dong");
            del.style.marginLeft = 6; r.Add(del);
            return r;
        }

        void Pick(int i) { if (wait) return; Destroy(gameObject); pick(i); }

        void Delete(int i, JObject rem)
        {
            if (wait || DevPeek != null) return;
            if (armDel != i) { armDel = i; msg = null; Render(); return; }
            armDel = -1;
            if (rem == null || !app.Sync.Active) { SaveStore.Delete(i); msg = null; Render(); return; }
            wait = true; Render();
            StartCoroutine(app.Sync.DeleteSlot(i, rem.Value<long>("rev"), e =>
            {
                if (e == null) SaveStore.Delete(i);
                msg = e; Reload();
            }));
        }

        VisualElement Login()
        {
            var box = new VisualElement(); box.style.marginTop = 10;
            var h = Lbl("Đăng nhập đồng bộ để lấy nhân vật từ máy khác", 14, "#e8c46a", true); h.style.marginBottom = 6; box.Add(h);
            lDev ??= app.Sync.Device ?? SaveSync.DefaultDevice;
            TextField F(string label, string v, Action<string> set, bool pw = false, int max = 32)
            {
                var f = new TextField(label) { value = v, maxLength = max, isPasswordField = pw };
                f.style.fontSize = 14; f.style.marginBottom = 6;
                f.labelElement.style.minWidth = 130; f.labelElement.style.color = C("#bfb4a0");
                var input = f.Q(className: TextField.inputUssClassName);
                if (input != null) { input.style.backgroundColor = C(Theme.BG1); input.style.color = C(Theme.TX1); Border(input, "#c9a24a", 0.6f); Radius(input, 5); input.style.minHeight = 30; input.style.paddingLeft = 8; }
                f.RegisterValueChangedCallback(e => set(e.newValue));
                box.Add(f); return f;
            }
            F("Tên tài khoản", lName, v => lName = v);
            F("Mật khẩu", lPw, v => lPw = v, true, 128);
            F("Tên máy này", lDev, v => lDev = v);
            var b = Btn(wait ? "Đang đăng nhập…" : "Đăng nhập", () =>
            {
                // Đang soi bằng DevShot (đồng bộ giả) thì không gọi mạng
                if (wait || DevPeek != null) return;
                if (lName.Trim().Length < 2 || lPw.Length == 0) { msg = "Nhập tên tài khoản và mật khẩu."; Render(); return; }
                wait = true; msg = null; Render();
                app.Sync.StartLogin(lName.Trim().ToLowerInvariant(), lPw, lDev, e => { lPw = ""; wait = false; msg = e; if (e == null) Reload(); else Render(); }, false);
            }, "#2d3a22", 14);
            UiIcons.Dress(b, "vao"); b.style.alignSelf = Align.FlexStart; box.Add(b);
            return box;
        }
    }
}
