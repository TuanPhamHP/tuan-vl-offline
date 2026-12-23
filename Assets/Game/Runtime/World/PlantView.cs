using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cây người chơi và cây của bot giang hồ trồng trên map đang đứng (Sim/Game.Plant.cs; tranh theo docs/thiet-ke/giao-dien/diem-va-tui.md mục 6). Mỗi cây
    /// một sprite, tranh theo giai đoạn: 1 mầm (dùng chung, Bồ Đề Rụng Vàng có mầm riêng), 2 cây non, 3 có trái (Hồ Lô Hên Xui đổi màu
    /// quả theo dòng thưởng đã gieo), 4 đã thu. Khung tranh 512 vuông neo giữa đáy, tỉ lệ giữa các giai đoạn đã giữ sẵn trong khung;
    /// đại thụ cao khoảng 2,5 lần nhân vật. Tranh nằm trong gói tranh vật phẩm (ItemArt). Xếp độ sâu theo ô gốc cây như mọi vật đứng.
    /// Nhãn tên, chủ, đồng hồ do Hud vẽ.
    /// </summary>
    public sealed class PlantView
    {
        /// <summary>Chiều cao khung tranh trên map (đơn vị Unity): đại thụ chiếm 92% khung, nhân vật cao khoảng 1,25</summary>
        public const float FRAME = 3.4f;
        sealed class Item { public SpriteRenderer R; public int Stage = -1; public bool Seen; }
        readonly Dictionary<PlantT, Item> items = new Dictionary<PlantT, Item>();
        readonly List<PlantT> gone = new List<PlantT>();
        readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        Transform root;

        public void Clear() { foreach (var kv in items) if (kv.Value.R) Object.Destroy(kv.Value.R.gameObject); items.Clear(); root = null; }

        public static string ArtOf(PlantT p, int stage)
        {
            var d = Plants.Of(p.Kind); if (d == null) return null;
            if (stage == 1) return d.Id == "bo_de_vang" ? d.Art + "_1" : "cay_mam_1";
            if (stage == 3 && d.Id == "ho_lo") return d.Art + "_3_q" + Mathf.Clamp((int)p.Roll, 0, 4);
            return d.Art + "_" + stage;
        }

        Sprite Spr(string art)
        {
            if (art == null) return null; if (sprites.TryGetValue(art, out var s)) return s;
            var tex = ItemArt.Get(art, false);
            s = tex != null ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0), tex.height / FRAME, 0, SpriteMeshType.FullRect) : null;
            sprites[art] = s; return s;
        }

        public void Draw(Game g, Transform mapRoot)
        {
            var list = g.C.Plants; var bots = g.GhTrees;
            if ((list == null || list.Count == 0) && bots.Count == 0 && items.Count == 0) return;
            if (root == null || root.parent != mapRoot) { Clear(); if (mapRoot == null) return; root = new GameObject("Plants").transform; root.SetParent(mapRoot, false); }
            foreach (var kv in items) kv.Value.Seen = false;
            string map = g.Map.Def.Id;
            if (list != null) foreach (var p in list) Put(g, p, map);
            // Cây của bot giang hồ (vòng 8) vẽ như cây người chơi
            foreach (var t in bots) Put(g, t.P, map);
            gone.Clear(); foreach (var kv in items) if (!kv.Value.Seen) gone.Add(kv.Key);
            foreach (var p in gone) { if (items[p].R) Object.Destroy(items[p].R.gameObject); items.Remove(p); }
        }

        void Put(Game g, PlantT p, string map)
        {
            if (p.Map != map) return;
            if (!items.TryGetValue(p, out var it))
            {
                var go = new GameObject("cay " + p.Kind); go.transform.SetParent(root, false); go.transform.position = Iso.W(p.X, p.Y);
                it = new Item { R = go.AddComponent<SpriteRenderer>() }; it.R.sortingOrder = Iso.Order(p.X, p.Y); if (Shapes.SpriteMat) it.R.sharedMaterial = Shapes.SpriteMat;
                items[p] = it;
            }
            it.Seen = true; int st = g.PlantStage(p);
            if (st != it.Stage) { it.Stage = st; it.R.sprite = Spr(ArtOf(p, st)); }
        }

        /// <summary>Chiều cao ngọn cây ở giai đoạn này (đơn vị Unity), để Hud đặt nhãn tên ngay trên ngọn</summary>
        public static float TopOf(int stage) => FRAME * (stage == 1 ? 0.24f : stage == 2 ? 0.52f : 0.92f);
    }
}
