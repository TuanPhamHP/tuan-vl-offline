using System;
using System.IO;
using LacKiem.Save;
using UnityEngine;
using CharT = LacKiem.Sim.Char;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Đọc, ghi file save ở Application.persistentDataPath. Chuỗi JSON do lõi lo (SaveFile.Parse, SaveFile.Serialize, cùng hình dạng
    /// với save bản web); ở đây chỉ có file.
    /// </summary>
    public static class SaveStore
    {
        public static string PathOf(int slot) => Path.Combine(Application.persistentDataPath, $"save{slot}.json");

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

        /// <summary>Ghi chuỗi JSON kéo từ server vào ô lưu (cùng cách ghi an toàn của Save)</summary>
        public static bool WriteRaw(int slot, string json) => Write(PathOf(slot), json);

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
