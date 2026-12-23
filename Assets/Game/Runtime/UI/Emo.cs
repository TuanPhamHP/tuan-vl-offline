using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using LacKiem.Data;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Biểu cảm chat JX2 trong chữ (docs/thiet-ke/giang-ho.md mục 5): dựng một SpriteAsset của TextCore lúc chạy từ atlas Ui/Jx2/emo.png
    /// (sinh bởi Tools/Jx2Gen/gen_emo.py, bảng khung ở Data/Jx2Emo.cs) làm sprite mặc định của PanelSettings, rồi đổi mã gõ đứng riêng một
    /// chữ (":)", "(bye)"…) thành thẻ &lt;sprite index=n&gt;. Thiếu atlas thì để nguyên mã như chữ thường. Biểu cảm động mới hiện một khung.
    /// Cùng atlas có ba icon tiền JX2: tiền in qua Economy.Money mang mã Economy.COIN_* (TextCore không tự tra sprite theo mã, font dự phòng vẽ
    /// mã đó thành dấu lạ), Coins đổi mã thành thẻ sprite; Fmt.Money, Rich, Ui.Lbl gọi sẵn, Sweep quét nốt nhãn nào còn sót.
    /// </summary>
    public static class Emo
    {
        /// <summary>Cỡ chữ mà ảnh 20 px hiện đúng 20 px; nhỏ hơn cỡ ảnh nên biểu cảm to hơn chữ một chút</summary>
        const float POINT = 16;
        static readonly Dictionary<string, int> index = new Dictionary<string, int>(StringComparer.Ordinal);
        static bool ready;
        /// <summary>Thẻ sprite của ba icon tiền theo thứ tự Economy.COIN_VANG, COIN_BAC, COIN_DONG</summary>
        static string[] coinTag = new string[0];

        /// <summary>Gắn bộ biểu cảm vào PanelSettings của cây giao diện (gọi một lần khi dựng HUD)</summary>
        public static void Setup(PanelSettings ps)
        {
            if (ps == null) return;
            var tex = Resources.Load<Texture2D>("Ui/Jx2/emo");
            if (tex == null) { Debug.Log("[Emo] thiếu atlas Ui/Jx2/emo (chạy python3 -I Tools/Jx2Gen/gen_emo.py): mã biểu cảm hiện như chữ"); return; }
            try
            {
                var asset = ScriptableObject.CreateInstance<SpriteAsset>();
                asset.name = "lk-emo"; SetInternal(asset, "spriteSheet", tex);
                var shader = Shader.Find("Hidden/TextCore/Sprite") ?? Shader.Find("Text/Sprite") ?? Shader.Find("UI/Default");
                if (shader != null) asset.material = new Material(shader) { mainTexture = tex };
                var fi = asset.faceInfo; fi.pointSize = (int)POINT; fi.scale = 1; fi.lineHeight = POINT * 1.25f; fi.ascentLine = POINT; fi.baseline = 0; fi.descentLine = -POINT * 0.25f;
                SetInternal(asset, "faceInfo", fi);
                if (asset.spriteGlyphTable == null) SetInternal(asset, "spriteGlyphTable", new List<SpriteGlyph>());
                if (asset.spriteCharacterTable == null) SetInternal(asset, "spriteCharacterTable", new List<SpriteCharacter>());
                var glyphs = asset.spriteGlyphTable; var chars = asset.spriteCharacterTable;
                for (int i = 0; i < Jx2Emo.ALL.Length; i++)
                {
                    var e = Jx2Emo.ALL[i];
                    // Ảnh nằm 80% trên đường chân chữ, khoảng cách hai bên 1 px
                    var g = new SpriteGlyph((uint)i, new GlyphMetrics(e.W, e.H, 0, e.H * 0.8f, e.W + 2), new GlyphRect(e.X, e.Y, e.W, e.H), 1f, 0);
                    glyphs.Add(g);
                    chars.Add(new SpriteCharacter(0xE000u + (uint)i, asset, g) { name = "e" + e.Id });
                    index[e.Code] = i;
                }
                // Icon tiền gắn vào mã Economy.COIN_*: chữ nào có các mã đó (Economy.Money, Fmt.Money) cũng hiện nén vàng, nén bạc, đồng xu
                for (int k = 0; k < Jx2Emo.COINS.Length; k++)
                {
                    var e = Jx2Emo.COINS[k];
                    var g = new SpriteGlyph((uint)(Jx2Emo.ALL.Length + k), new GlyphMetrics(e.W, e.H, 0, e.H * 0.85f, e.W + 1), new GlyphRect(e.X, e.Y, e.W, e.H), 1f, 0);
                    glyphs.Add(g);
                    chars.Add(new SpriteCharacter(Economy.COIN_VANG + (uint)k, asset, g) { name = "coin_" + e.Code });
                }
                coinTag = new string[Jx2Emo.COINS.Length];
                for (int k = 0; k < coinTag.Length; k++) coinTag[k] = "<sprite index=" + (Jx2Emo.ALL.Length + k) + ">";
                asset.UpdateLookupTables();
                if (ps.textSettings == null) ps.textSettings = ScriptableObject.CreateInstance<PanelTextSettings>();
                ps.textSettings.defaultSpriteAsset = asset;
                ready = true; Economy.CoinIcons = Jx2Emo.COINS.Length > 0;
            }
            catch (Exception ex) { index.Clear(); Debug.LogWarning("[Emo] không dựng được bộ biểu cảm: " + ex.Message); }
        }

        /// <summary>
        /// Gán thuộc tính có setter internal của SpriteAsset (spriteSheet, faceInfo, bảng glyph): Unity chỉ cho dựng sprite asset bằng
        /// công cụ Editor. Lớp SpriteAsset được giữ nguyên khi cắt mã ở Assets/Game/link.xml, để bản web vẫn gọi được setter qua reflection
        /// </summary>
        static void SetInternal(object o, string prop, object v)
        {
            var set = o.GetType().GetProperty(prop, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetSetMethod(true);
            if (set == null) throw new MissingMethodException("SpriteAsset." + prop);
            set.Invoke(o, new[] { v });
        }

        /// <summary>
        /// Đổi mã biểu cảm (đứng riêng một chữ) thành thẻ sprite. mid (nếu có) xử lý phần chữ trước khi chèn thẻ, như tô màu con số, để không
        /// đụng vào số trong thẻ hay mã có chữ số (":0", "^0^")
        /// </summary>
        public static string Rich(string text, Func<string, string> mid = null)
        {
            if (string.IsNullOrEmpty(text)) return text ?? "";
            if (!ready) return mid != null ? mid(text) : text;
            var parts = text.Split(' '); bool any = false;
            for (int i = 0; i < parts.Length; i++) if (index.TryGetValue(parts[i], out int k)) { parts[i] = ((char)(0xE000 + k)).ToString(); any = true; }
            if (!any) return Coins(mid != null ? mid(text) : text);
            var s = string.Join(" ", parts); if (mid != null) s = mid(s);
            var b = new StringBuilder(s.Length + 32);
            foreach (var c in s) { if (c >= 0xE000 && c < 0xE000 + Jx2Emo.ALL.Length) b.Append("<sprite index=").Append(c - 0xE000).Append('>'); else b.Append(c); }
            return Coins(b.ToString());
        }

        /// <summary>Chữ có mã icon tiền (Economy.COIN_*) không</summary>
        public static bool HasCoin(string s)
        {
            if (s == null) return false;
            foreach (var c in s) if (c >= Economy.COIN_VANG && c < Economy.COIN_VANG + coinTag.Length) return true;
            return false;
        }

        /// <summary>Đổi mã icon tiền thành thẻ sprite (gọi sau khi đã thoát dấu "&lt;" và tô màu số, để không đụng vào thẻ); chưa có bộ sprite thì để nguyên</summary>
        public static string Coins(string s)
        {
            if (!ready || !HasCoin(s)) return s;
            var b = new StringBuilder(s.Length + 40);
            foreach (var c in s) { int k = c - Economy.COIN_VANG; if (k >= 0 && k < coinTag.Length) b.Append(coinTag[k]); else b.Append(c); }
            return b.ToString();
        }

        static readonly Stack<VisualElement> walk = new Stack<VisualElement>();

        /// <summary>
        /// Lưới an toàn: đổi mã icon tiền còn sót trong mọi nhãn, nút của cây giao diện (chữ lấy thẳng từ Core như lý do không làm được,
        /// lời dẫn món hàng). Bỏ qua ô nhập (TextField) để không chèn thẻ vào chữ người chơi gõ. Hud gọi mỗi 0,1 giây
        /// </summary>
        public static void Sweep(VisualElement root)
        {
            if (!ready || root == null) return;
            walk.Clear(); walk.Push(root);
            while (walk.Count > 0)
            {
                var e = walk.Pop();
                if (e is TextField || e.resolvedStyle.display == DisplayStyle.None) continue;
                if (e is UnityEngine.UIElements.TextElement t && HasCoin(t.text)) t.text = Coins(t.text);
                for (int i = e.hierarchy.childCount - 1; i >= 0; i--) walk.Push(e.hierarchy[i]);
            }
        }
    }
}
