using System;
using System.IO;
using LacKiem.Save;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using CharT = LacKiem.Sim.Char;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Đọc, ghi file save ở Application.persistentDataPath. Chuỗi JSON do lõi lo (SaveFile.Parse, SaveFile.Serialize, cùng hình dạng
    /// với save bản web); ở đây chỉ có file. Mỗi nhân vật một ô (save0 tới save{SLOTS − 1}, chủ dự án 23/12/2026: nhiều nhân vật cùng
    /// một tài khoản đồng bộ); chọn ô ở màn chọn nhân vật (CharSelect).
    /// </summary>
    public static class SaveStore
    {
        /// <summary>Số ô nhân vật trong game (server đồng bộ nhận tới 10)</summary>
        public const int SLOTS = 5;

        public static string PathOf(int slot) => Path.Combine(Application.persistentDataPath, $"save{slot}.json");

        /// <summary>Tóm tắt một ô cho màn chọn nhân vật: tên, cấp, phái, giới tính, giờ lưu (ms); null nếu ô trống hoặc đọc không được</summary>
        public struct Brief { public string Name, Sect, Gender; public double Lvl, Seen, Fmt; }

        public static Brief? Peek(int slot)
        {
            var raw = ReadRaw(slot); if (raw == null) return null;
            try
            {
                using (var r = new JsonTextReader(new StringReader(raw)) { DateParseHandling = DateParseHandling.None })
                {
                    if (!(JToken.ReadFrom(r) is JObject j)) return null;
                    return new Brief { Name = j.Value<string>("name"), Sect = j.Value<string>("sect"), Gender = j["gender"]?.Type == JTokenType.String ? (string)j["gender"] : null, Lvl = j.Value<double?>("lvl") ?? 1, Seen = j.Value<double?>("seen") ?? 0, Fmt = j.Value<double?>("v") ?? 0 };
                }
            }
            catch (Exception) { return null; }
        }

        /// <summary>Xóa ô lưu: file cũ không mất hẳn mà đổi tên thành save{n}.json.cu (ghi đè bản .cu trước đó)</summary>
        public static bool Delete(int slot)
        {
            var p = PathOf(slot);
            try { if (File.Exists(p)) { File.Copy(p, p + ".cu", true); File.Delete(p); } return true; }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không xóa được save {p}: {e.Message}"); return false; }
        }

        /// <summary>Nạp nhân vật ở ô lưu; không có file hoặc dữ liệu hỏng thì trả null (coi ô lưu là trống)</summary>
        public static CharT Load(int slot, double nowMs)
        {
            var p = PathOf(slot);
            if (!File.Exists(p)) return null;
            try
            {
                var c = SaveFile.Parse(File.ReadAllText(p), nowMs);
                if (c == null) Debug.LogWarning($"[LacKiem] Save {p} hỏng hoặc mới hơn bản này: tạo nhân vật mới (file cũ giữ ở {p}.bad).");
                if (c == null) File.Copy(p, p + ".bad", true);
                return c;
            }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không đọc được save {p}: {e.Message}"); return null; }
        }

        /// <summary>Chuỗi JSON nguyên vẹn của ô lưu (đồng bộ đẩy lên server đúng chuỗi này); null nếu chưa có hoặc không đọc được</summary>
        public static string ReadRaw(int slot)
        {
            var p = PathOf(slot);
            try { return File.Exists(p) ? File.ReadAllText(p) : null; }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không đọc được save {p}: {e.Message}"); return null; }
        }

        /// <summary>
        /// Ghi chuỗi JSON kéo từ server vào ô lưu (cùng cách ghi an toàn của Save). Bản đang có trong máy chép sang
        /// save{n}.json.truoc-dong-bo trước, để lỡ chọn "Lấy bản trên server" vẫn còn một bản dự phòng
        /// </summary>
        public static bool WriteRaw(int slot, string json)
        {
            var p = PathOf(slot);
            try { if (File.Exists(p)) File.Copy(p, p + ".truoc-dong-bo", true); }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không chép được bản dự phòng của {p}: {e.Message}"); return false; }
            return Write(p, json);
        }

        /// <summary>Ghi file tạm rồi đổi tên, để tắt máy giữa chừng không hỏng save</summary>
        public static bool Save(int slot, CharT c) => Write(PathOf(slot), SaveFile.Serialize(c));

        static bool Write(string p, string json)
        {
            var tmp = p + ".tmp";
            try
            {
                File.WriteAllText(tmp, json);
                if (!File.Exists(p)) File.Move(tmp, p);
                else
                {
                    // File.Replace không có trên mọi nền (hệ file Emscripten của bản WebGL); hỏng thì chép đè rồi xóa file tạm
                    try { File.Replace(tmp, p, null); }
                    catch (Exception) { File.Copy(tmp, p, true); File.Delete(tmp); }
                }
                return true;
            }
            catch (Exception e) { Debug.LogWarning($"[LacKiem] Không ghi được save {p}: {e.Message}"); return false; }
        }
    }
}
