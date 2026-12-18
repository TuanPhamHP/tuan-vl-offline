using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng tra tranh đồ và dược phẩm theo id tranh (thay artUrl của src/ui/art.ts). Tranh là PNG trong
    /// Assets/Game/Art/Items/Resources/Items/, cắt bằng scripts/item-art.py: &lt;id&gt; 512 px cho thẻ, &lt;id&gt;_s 128 px cho ô.
    /// Nạp lần đầu khi cần rồi giữ trong cache (cả kết quả thiếu); thiếu tranh thì trả null, giao diện vẽ ô thường.
    /// </summary>
    public static class ItemArt
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        public static Texture2D Get(string artId, bool small)
        {
            if (string.IsNullOrEmpty(artId)) return null;
            string key = small ? artId + "_s" : artId;
            if (cache.TryGetValue(key, out var t)) return t;
            t = Resources.Load<Texture2D>("Items/" + key);
            cache[key] = t;
            return t;
        }

        /// <summary>Id tranh của món đồ: lớp nền tra theo LookKey (ô, loại vũ khí, bậc tranh)</summary>
        public static string IdOf(Item it) => it == null ? null : Items.ItemLook(it)?.Art;

        public static Texture2D Of(Item it, bool small) => Get(IdOf(it), small);

        /// <summary>Tranh dược phẩm: k là "hp" hoặc "mp", t là phẩm cấp 0..5</summary>
        public static Texture2D Pot(string k, int t, bool small)
        {
            var row = Economy.POTS[k];
            return row != null && t >= 0 && t < row.Length ? Get(row[t].Art, small) : null;
        }

        static Texture2D glow;

        /// <summary>Quầng tròn mờ màu trắng (tô màu phẩm chất bằng tintColor), đặt sau tranh vì USS không có box-shadow, gradient</summary>
        public static Texture2D Glow
        {
            get
            {
                if (glow != null) return glow;
                const int N = 64;
                glow = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "quang" };
                var px = new Color32[N * N];
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float dx = (x + 0.5f) / N * 2 - 1, dy = (y + 0.5f) / N * 2 - 1;
                        float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                        float a = (1 - d) * (1 - d);
                        px[y * N + x] = new Color32(255, 255, 255, (byte)(a * 255));
                    }
                glow.SetPixels32(px); glow.Apply(false, true);
                return glow;
            }
        }
    }
}
