using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng tra tranh đồ, dược phẩm và hàng cửa hàng linh thạch theo id tranh (thay artUrl của src/ui/art.ts). Tranh là PNG trong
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

        /// <summary>Tranh món hàng cửa hàng linh thạch theo id tranh (ItemLooks.GOODS_LOOKS, bìa mật tịch); id lạ trả null</summary>
        public static Texture2D Goods(string id, bool small)
        {
            var d = ItemLooks.Goods(id);
            return d != null ? Get(d.Art, small) : null;
        }

        /// <summary>
        /// Trần cỡ texture trên bản web của tranh món hàng (Editor/BuildWeb.WebTextures đọc): món đang bày ở cửa hàng 256, tranh chưa
        /// hiện cỡ lớn ở đâu (icon tiền, bìa mật tịch) 128; 0 là id này không phải tranh món hàng. Sau này bảng Mật Tịch hiện bìa cỡ lớn
        /// thì nâng trần của bìa ở đây.
        /// </summary>
        public static int GoodsWebMax(string id)
        {
            if (ItemLooks.Goods(id) == null) return 0;
            foreach (var s in Shops.ALL) if (Shops.Good(s, id) != null) return 256;
            return 128;
        }

        /// <summary>Icon tiền cỡ 128 px cho dòng giá và số dư: linh thạch thường (linh_thach_s) và linh thạch khóa (linh_thach_khoa_s)</summary>
        public static Texture2D LinhThach => Get("linh_thach", true);
        public static Texture2D LinhThachKhoa => Get("linh_thach_khoa", true);
        /// <summary>Icon tiền theo mã tiền của cửa hàng (ShopDef.Cur): "lsK" là linh thạch khóa, còn lại là linh thạch thường</summary>
        public static Texture2D Coin(string cur) => cur == "lsK" ? LinhThachKhoa : LinhThach;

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
