using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tranh icon của agent thiết kế (docs/thiet-ke/giao-dien/prompt-icon.md): icon HUD ở Resources/Icons/Hud/&lt;tên&gt;.png,
    /// icon chiêu ở Resources/Icons/Skills/&lt;id chiêu&gt;.png. Thiếu tranh thì trả null để HUD vẽ hình tạm bằng code.
    /// Có lưu đệm cả kết quả thiếu để không gọi Resources.Load mỗi khung.
    /// </summary>
    public static class IconArt
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        /// <summary>Kiểu hình của HudIcon sang tên tệp icon HUD</summary>
        static readonly Dictionary<string, string> HUD = new Dictionary<string, string>
        {
            ["bag"] = "tui_do", ["char"] = "nhan_vat", ["skills"] = "vo_cong", ["quests"] = "the_gioi",
            ["map"] = "ban_do", ["settings"] = "cai_dat", ["lock"] = "khoa", ["auto"] = "auto", ["gift"] = "phuc_loi", ["arena"] = "loi_dai", ["shop"] = "linh_phuong", ["market"] = "cho", ["theluc"] = "tieu_the_gioi", ["pk_luyen"] = "pk_luyen", ["pk_chien1"] = "pk_chien1", ["pk_chien2"] = "pk_chien2", ["pk_chien3"] = "pk_chien3", ["pk_dosat"] = "pk_dosat", ["attack"] = "danh_thuong",
            // Bộ icon thay hình code tự vẽ (docs/thiet-ke/giao-dien/icon-code.md mục 5): npc là nút nói với NPC, talk là nút mở chat
            ["mob"] = "muc_tieu", ["up"] = "thu_gon", ["down"] = "mo_rong", ["person"] = "chan_dung", ["check"] = "da_nhan", ["talk"] = "tro_chuyen", ["npc"] = "noi_chuyen",
        };

        public static Texture2D Hud(string kind) => kind != null && HUD.TryGetValue(kind, out var f) ? Load("Icons/Hud/" + f) : null;

        public static Texture2D Skill(string id) => string.IsNullOrEmpty(id) ? null : Load("Icons/Skills/" + id);

        static Texture2D Load(string path)
        {
            if (!cache.TryGetValue(path, out var t)) { t = Resources.Load<Texture2D>(path); cache[path] = t; }
            return t;
        }
    }
}
