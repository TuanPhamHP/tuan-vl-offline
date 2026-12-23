using System;
using System.Collections;
using System.IO;
using System.Text;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Đồng bộ save giữa các máy qua API của Worker lackiem (Web/worker/README.md; chủ dự án duyệt 23/12/2026). Đăng nhập bằng tài
    /// khoản chủ dự án tạo sẵn (không có đăng ký); khóa phiên, tên máy và rev đã đồng bộ của ô lưu nằm ở sync.json cạnh save, riêng từng
    /// máy. Mở game (BeforeLoad): bản trên server mới hơn bản đã đồng bộ lần trước mà máy này chưa đổi gì thì kéo về; cả hai cùng đổi
    /// thì hỏi giữ bản nào (SyncDialog). Đang chơi: cứ PUSH_EVERY giây đọc file save, khác bản đã đồng bộ thì đẩy lên; mất focus thì đẩy
    /// ngay. Máy khác ghi trước (409) thì thôi đẩy và hỏi. Server chỉ nhận save có định dạng không cũ hơn bản đang lưu, game chỉ kéo
    /// save có định dạng không mới hơn Chars.SAVE_V. Tắt khi soi tự động (DevShot) hay batchmode.
    /// </summary>
    public sealed class SaveSync : MonoBehaviour
    {
        const string SERVER_DEV = "https://lackiem.phamanhtuan290896.workers.dev";
        /// <summary>Giây giữa hai lần tự đẩy (đã duyệt: 2 phút); lỗi mạng thì thử lại sau RETRY giây</summary>
        const float PUSH_EVERY = 120, RETRY = 60;
        /// <summary>Lúc mở game chờ server tối đa START_TIMEOUT giây rồi vào bằng bản trong máy</summary>
        const int START_TIMEOUT = 6, REQ_TIMEOUT = 20;

        App app;
        int slot;
        /// <summary>Đồng bộ được bật cho phiên chạy này (tắt khi DevShot, batchmode)</summary>
        public bool On { get; private set; }
        string token, account, device;
        /// <summary>Ô đang chơi: rev đã đồng bộ, băm của chuỗi save lúc đồng bộ, giờ server ghi (ms)</summary>
        long rev; string hash; double at;
        bool busy, blocked, forceNext;
        float nextPush;
        JObject conflict;
        string err;

        public bool Active => On && token != null;
        public string Account => account;
        public string Device => device;
        public static string DefaultDevice => Quality.Touch ? "Điện thoại" : "Máy tính";

        static string StatePath => Path.Combine(Application.persistentDataPath, "sync.json");

        /// <summary>Máy chủ API: bản web gọi đúng tên miền đang mở trang (cả link xem trước), Editor gọi tên miền chính</summary>
        static string Server
        {
            get
            {
                if (Application.platform == RuntimePlatform.WebGLPlayer && Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var u) && (u.Scheme == "https" || u.Scheme == "http"))
                    return u.GetLeftPart(UriPartial.Authority);
                return SERVER_DEV;
            }
        }

        public void Init(App a, bool on)
        {
            app = a; slot = a.Slot; On = on;
            if (on) Load();
        }

        /// <summary>Đổi ô đang đồng bộ (màn chọn nhân vật chọn xong ô, trước khi App nạp save): đọc rev, băm đã đồng bộ của ô đó</summary>
        public void UseSlot(int s)
        {
            slot = s; rev = 0; hash = null; at = 0; forceNext = false; conflict = null; err = null; blocked = false;
            if (On) Load();
        }

        /// <summary>Danh sách ô trên server cho màn chọn nhân vật (meta, không kèm save); done(null) khi chưa đăng nhập hay lỗi mạng</summary>
        public IEnumerator FetchList(Action<JArray> done)
        {
            if (!Active) { done(null); yield break; }
            long code = 0; string resp = null;
            yield return Call("GET", "/api/saves", null, START_TIMEOUT, (c, r) => { code = c; resp = r; });
            if (code == 401) { Drop("Phiên đăng nhập đồng bộ đã hết. Đăng nhập lại."); done(null); yield break; }
            if (code != 200) err = "Chưa kết nối được server đồng bộ.";
            done(code == 200 ? Parse(resp)?["saves"] as JArray : null);
        }

        /// <summary>Xóa ô s trên server (bản đang lưu vào lịch sử trước) khi người chơi xóa nhân vật; done(null) khi xong, done(lời báo) khi lỗi</summary>
        public IEnumerator DeleteSlot(int s, long baseRev, Action<string> done)
        {
            if (!Active) { Forget(s); done(null); yield break; }
            long code = 0; string resp = null;
            yield return Call("DELETE", $"/api/saves/{s}?base={baseRev}", null, REQ_TIMEOUT, (c, r) => { code = c; resp = r; });
            if (code == 200) { Forget(s); done(null); }
            else done(code == 409 ? "Máy khác vừa lưu nhân vật này, mở lại màn chọn rồi thử lại." : code == 0 ? "Chưa kết nối được server." : $"Server báo lỗi {code}.");
        }

        /// <summary>Đẩy ngay nếu save đã đổi và chờ xong (tối đa REQ_TIMEOUT giây), trước khi đổi nhân vật dựng lại App</summary>
        public IEnumerator Flush()
        {
            if (!Active || blocked || conflict != null) yield break;
            while (busy) yield return null;
            yield return Push();
        }

        /// <summary>Dòng trạng thái cho Cài đặt</summary>
        public string Status
        {
            get
            {
                if (!Active) return "Chưa đăng nhập";
                if (blocked) return err;
                if (conflict != null) return "Đang chờ chọn bản lưu";
                if (busy) return "Đang đồng bộ…";
                if (err != null) return err;
                return at > 0 ? $"Đã đồng bộ lúc {Clock(at)}" : "Chưa đồng bộ lần nào";
            }
        }

        /// <summary>Đẩy ngay ở khung kế tiếp (mất focus, bấm Đồng bộ ngay); save chưa đổi so với bản đã đồng bộ thì không gửi gì</summary>
        public void PushNow() { nextPush = 0; if (!blocked) err = null; }

        void Update()
        {
            if (!Active || busy || blocked || conflict != null || app == null || !app.Running || app.G == null || app.G.Testing != null) return;
            if (Time.unscaledTime < nextPush) return;
            StartCoroutine(Push());
        }

        /* ---------- Gọi API ---------- */

        IEnumerator Call(string method, string path, string body, int timeout, Action<long, string> done)
        {
            using (var req = new UnityWebRequest(Server + path, method))
            {
                if (body != null)
                {
                    req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                    req.SetRequestHeader("Content-Type", "application/json");
                }
                req.downloadHandler = new DownloadHandlerBuffer();
                if (token != null) req.SetRequestHeader("Authorization", "Bearer " + token);
                req.timeout = timeout;
                yield return req.SendWebRequest();
                long code = req.result == UnityWebRequest.Result.ConnectionError ? 0 : req.responseCode;
                done(code, req.downloadHandler != null ? req.downloadHandler.text : null);
            }
        }

        static JObject Parse(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            try
            {
                using (var r = new JsonTextReader(new StringReader(s)) { DateParseHandling = DateParseHandling.None })
                    return JToken.ReadFrom(r) as JObject;
            }
            catch (JsonException) { return null; }
        }

        static string NetErr(long code) => code == 0 ? "Chưa kết nối được server, sẽ thử lại." : $"Server báo lỗi {code}, sẽ thử lại.";

        /// <summary>Phiên hết hạn hoặc bị đăng xuất từ máy khác: bỏ khóa phiên, giữ rev đã đồng bộ để đăng nhập lại khỏi hỏi thừa</summary>
        void Drop(string why)
        {
            token = null; err = why; Store();
            app?.Hud?.Toast(why);
        }

        /* ---------- Đẩy, kéo ---------- */

        IEnumerator Push()
        {
            string text = SaveStore.ReadRaw(slot);
            string h = text != null ? Hash(text) : null;
            if (text == null || (h == hash && !forceNext)) { nextPush = Time.unscaledTime + PUSH_EVERY; yield break; }
            bool force = forceNext;
            busy = true;
            long code = 0; string resp = null;
            yield return Call("PUT", $"/api/saves/{slot}?base={rev}" + (force ? "&force=1" : ""), text, REQ_TIMEOUT, (c, r) => { code = c; resp = r; });
            busy = false;
            var j = Parse(resp);
            if (code == 200 && j != null)
            {
                rev = j.Value<long>("rev"); at = j.Value<double>("savedAt"); hash = h; forceNext = false; err = null; Store();
                nextPush = Time.unscaledTime + PUSH_EVERY;
            }
            else if (code == 409 && j?.Value<string>("error") == "dinh_dang_cu")
                Block("Máy khác đã dùng bản game mới hơn. Tải lại trang để cập nhật game rồi đồng bộ tiếp.");
            else if (code == 409)
            {
                // Ô trên server đã bị xóa (rev hiện tại là null): ghi lại từ đầu; còn lại là máy khác ghi trước, hỏi giữ bản nào
                var cur = j?["current"] as JObject;
                if (cur == null) { rev = 0; Store(); nextPush = 0; }
                else { conflict = cur; AskConflict(); }
            }
            else if (code == 401) Drop("Phiên đăng nhập đồng bộ đã hết. Đăng nhập lại ở Cài đặt, tab Đồng bộ.");
            else if (code == 413) Block("Save quá lớn để đồng bộ (trên 1,9 MB).");
            else { err = NetErr(code); nextPush = Time.unscaledTime + RETRY; }
        }

        void Block(string why) { blocked = true; err = why; app?.Hud?.Toast(why); }

        /// <summary>
        /// Kéo ô lưu về, ghi đè file save trong máy; done(true) khi đã ghi. Lấy đúng chuỗi save server trả (khóa "data" đứng cuối thân
        /// trả về, tên máy đi qua JSON.stringify nên không chứa được chuỗi ,"data": thật) để không phải phân tích rồi ghi lại.
        /// </summary>
        IEnumerator Pull(Action<bool> done)
        {
            busy = true;
            long code = 0; string resp = null;
            yield return Call("GET", $"/api/saves/{slot}", null, REQ_TIMEOUT, (c, r) => { code = c; resp = r; });
            busy = false;
            int k = code == 200 && resp != null ? resp.IndexOf(",\"data\":", StringComparison.Ordinal) : -1;
            var meta = k > 0 ? Parse(resp.Substring(0, k) + "}") : null;
            if (meta == null)
            {
                if (code == 401) Drop("Phiên đăng nhập đồng bộ đã hết. Đăng nhập lại ở Cài đặt, tab Đồng bộ.");
                else err = code == 404 ? null : NetErr(code);
                done(false); yield break;
            }
            if (meta.Value<double>("fmt") > Chars.SAVE_V)
            {
                Block("Bản trên server dùng định dạng save mới hơn bản game này. Tải lại trang để cập nhật game.");
                done(false); yield break;
            }
            string data = resp.Substring(k + 8, resp.Length - k - 9).Trim();
            if (!SaveStore.WriteRaw(slot, data)) { err = "Không ghi được save kéo về vào máy."; done(false); yield break; }
            rev = meta.Value<long>("rev"); at = meta.Value<double>("savedAt"); hash = Hash(data); forceNext = false; err = null; Store();
            done(true);
        }

        /* ---------- Mở game, đăng nhập ---------- */

        /// <summary>Gọi trước khi App nạp save: so ô lưu trên server với bản đã đồng bộ lần trước, kéo về hoặc hỏi, rồi done()</summary>
        public IEnumerator BeforeLoad(Action done)
        {
            if (!Active) { done(); yield break; }
            long code = 0; string resp = null;
            yield return Call("GET", "/api/saves", null, START_TIMEOUT, (c, r) => { code = c; resp = r; });
            if (code == 401) { Drop("Phiên đăng nhập đồng bộ đã hết. Đăng nhập lại ở Cài đặt, tab Đồng bộ."); done(); yield break; }
            var remote = code == 200 ? FindSlot(Parse(resp)) : null;
            if (code != 200) err = "Chưa kết nối được server đồng bộ, đang chơi bằng bản trong máy.";
            string local = SaveStore.ReadRaw(slot);
            if (remote == null) { done(); yield break; }
            // Ô chỉ có trên server (máy mới, hay máy mất file save do xóa dữ liệu trang): kéo về, không để màn tạo nhân vật đẩy Tân Thủ đè lên.
            // Xóa nhân vật ở màn chọn thì xóa cả bản trên server, nên ô đó không bị kéo về lại
            if (local == null) { yield return Pull(_ => { }); done(); yield break; }
            if (remote.Value<long>("rev") == rev) { done(); yield break; }
            if (Hash(local) == hash) { yield return Pull(_ => { }); done(); yield break; }
            bool? keepLocal = null;
            SyncDialog.Show(transform, "Hai máy cùng có tiến độ mới", "Từ lần đồng bộ trước, cả máy này và máy khác đều đã chơi tiếp. Chọn bản muốn giữ; bản kia vẫn nằm trong lịch sử trên server.",
                LocalLine(Parse(local)), RemoteLine(remote), () => keepLocal = true, () => keepLocal = false);
            while (keepLocal == null) yield return null;
            if (keepLocal == true) { rev = remote.Value<long>("rev"); forceNext = true; Store(); nextPush = 0; }
            else yield return Pull(_ => { });
            done();
        }

        JObject FindSlot(JObject list)
        {
            if (!(list?["saves"] is JArray a)) return null;
            foreach (var t in a) if (t is JObject o && o.Value<int>("slot") == slot) return o;
            return null;
        }

        /// <summary>Đăng nhập từ Cài đặt; done(null) khi xong, done(lời báo) khi lỗi. Xong thì so ô lưu: server có bản thì hỏi giữ bản nào</summary>
        public void StartLogin(string name, string pw, string dev, Action<string> done, bool check = true) => StartCoroutine(Login(name, pw, dev, done, check));

        /// <summary>check false (đăng nhập ở màn chọn nhân vật, chưa vào ô nào): chỉ lấy phiên, không so ô lưu, không hỏi</summary>
        IEnumerator Login(string name, string pw, string dev, Action<string> done, bool check)
        {
            // busy suốt cả đăng nhập lẫn bước so ô lưu: vòng tự đẩy không được chen vào đẩy bản máy này lên trước khi biết server có gì
            busy = true;
            long code = 0; string resp = null;
            var body = new JObject { ["name"] = name, ["password"] = pw, ["device"] = string.IsNullOrWhiteSpace(dev) ? DefaultDevice : dev.Trim() };
            yield return Call("POST", "/api/login", body.ToString(Formatting.None), REQ_TIMEOUT, (c, r) => { code = c; resp = r; });
            var j = Parse(resp);
            if (code != 200 || j == null)
            {
                busy = false;
                done(code == 401 ? "Sai tên tài khoản hoặc mật khẩu."
                    : code == 429 ? $"Sai quá nhiều lần, thử lại sau {Math.Max(1, (j?.Value<int>("retryAfter") ?? 300) / 60)} phút."
                    : code == 0 ? "Chưa kết nối được server." : $"Server báo lỗi {code}.");
                yield break;
            }
            string acc = j.Value<string>("name");
            // Đăng nhập tài khoản khác trên máy này: bỏ rev đã đồng bộ của tài khoản cũ
            if (acc != account) { rev = 0; hash = null; at = 0; }
            token = j.Value<string>("token"); account = acc; device = j.Value<string>("device");
            blocked = false; err = null; conflict = null; Store();
            done(null);
            if (!check) { busy = false; yield break; }
            yield return Call("GET", "/api/saves", null, REQ_TIMEOUT, (c, r) => { code = c; resp = r; });
            var remote = code == 200 ? FindSlot(Parse(resp)) : null;
            if (remote != null && remote.Value<long>("rev") != rev)
            {
                conflict = remote;
                AskConflict("Tài khoản này đã có bản lưu trên server", "Chọn giữ nhân vật đang chơi trên máy này (đè lên bản trên server) hay lấy bản trên server về máy này. Bản không chọn vẫn nằm trong lịch sử trên server.");
            }
            else nextPush = 0;
            busy = false;
        }

        /// <summary>Đăng xuất máy này (server bỏ phiên); rev đã đồng bộ giữ lại</summary>
        public void Logout()
        {
            if (token != null) StartCoroutine(Call("POST", "/api/logout", null, REQ_TIMEOUT, (c, r) => { }));
            token = null; err = null; blocked = false; conflict = null; Store();
        }

        /// <summary>Đang chơi mà server có bản khác bản đã đồng bộ: hỏi. Giữ bản máy này thì đẩy đè (bản server vào lịch sử); lấy bản server thì kéo về rồi dựng lại game</summary>
        void AskConflict(string title = "Máy khác vừa lưu tiến độ", string msg = "Server đang giữ một bản khác với bản của máy này. Chọn bản muốn giữ; bản kia vẫn nằm trong lịch sử trên server.")
        {
            var cur = conflict;
            SyncDialog.Show(transform, title, msg,
                app.G != null ? LocalLine(app.G.C) : LocalLine(Parse(SaveStore.ReadRaw(slot))), RemoteLine(cur),
                () => { rev = cur.Value<long>("rev"); forceNext = true; conflict = null; Store(); app.Save(); nextPush = 0; },
                () => StartCoroutine(Pull(ok => { conflict = null; if (ok) app.Reload(); else nextPush = Time.unscaledTime + RETRY; })));
        }

        /* ---------- Hiển thị ---------- */

        static string Clock(double ms) => DateTimeOffset.FromUnixTimeMilliseconds((long)ms).ToOffset(TimeSpan.FromHours(7)).ToString("HH:mm dd/MM");

        static string[] LocalLine(LacKiem.Sim.Char c) => c == null ? new[] { "Chưa có nhân vật" }
            : new[] { c.Name, $"Cấp {Fmt.Num(c.Lvl)}", Fmt.Money(c.Money), c.Seen > 0 ? $"Đang chơi, lưu gần nhất lúc {Clock(c.Seen)}" : "Đang chơi" };

        static string[] LocalLine(JObject s) => s == null ? new[] { "Chưa có nhân vật" }
            : new[] { s.Value<string>("name") ?? "", $"Cấp {Fmt.Num(s.Value<double?>("lvl") ?? 0)}", Fmt.Money(s.Value<double?>("money") ?? 0), $"Lưu lúc {Clock(s.Value<double?>("seen") ?? 0)}" };

        static string[] RemoteLine(JObject m) => new[]
        {
            m.Value<string>("name") ?? "", $"Cấp {Fmt.Num(m.Value<double?>("lvl") ?? 0)}", Fmt.Money(m.Value<double?>("money") ?? 0),
            $"Lưu lúc {Clock(m.Value<double?>("savedAt") ?? 0)} trên {m.Value<string>("device") ?? "máy khác"}",
        };

        /* ---------- sync.json ---------- */

        void Load()
        {
            try
            {
                if (!File.Exists(StatePath)) return;
                var j = Parse(File.ReadAllText(StatePath)); if (j == null) return;
                token = j.Value<string>("token"); account = j.Value<string>("account"); device = j.Value<string>("device");
                var s = j["slots"]?[slot.ToString()] as JObject;
                if (s != null) { rev = s.Value<long>("rev"); hash = s.Value<string>("hash"); at = s.Value<double>("at"); }
            }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không đọc được {StatePath}: {e.Message}"); }
        }

        /// <summary>Bỏ trạng thái đồng bộ của ô s (đã xóa nhân vật): lần sau ô đó như chưa từng đồng bộ</summary>
        void Forget(int s)
        {
            if (s == slot) { rev = 0; hash = null; at = 0; forceNext = false; }
            try
            {
                var j = File.Exists(StatePath) ? Parse(File.ReadAllText(StatePath)) : null;
                if (j?["slots"] is JObject slots && slots.Remove(s.ToString())) File.WriteAllText(StatePath, j.ToString(Formatting.None));
            }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không ghi được {StatePath}: {e.Message}"); }
        }

        void Store()
        {
            try
            {
                var j = File.Exists(StatePath) ? Parse(File.ReadAllText(StatePath)) ?? new JObject() : new JObject();
                j["token"] = token; j["account"] = account; j["device"] = device;
                if (!(j["slots"] is JObject slots)) j["slots"] = slots = new JObject();
                slots[slot.ToString()] = new JObject { ["rev"] = rev, ["hash"] = hash, ["at"] = at };
                File.WriteAllText(StatePath, j.ToString(Formatting.None));
            }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không ghi được {StatePath}: {e.Message}"); }
        }

        /// <summary>Băm FNV-1a 64 bit của chuỗi save: chỉ để biết save đã đổi so với lần đồng bộ trước</summary>
        static string Hash(string s)
        {
            ulong h = 14695981039346656037UL;
            foreach (char ch in s) { h ^= ch; h *= 1099511628211UL; }
            return h.ToString("x16");
        }
    }
}
