using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hình của map lôi đài (docs/thiet-ke/giao-dien/loi-dai.md mục 8; cách ghép theo Art/_Example/loi-dai/cong-cu/dung-dai.py): mặt đài
    /// gộp sẵn (tranh vẽ cho 16 × 16 ô, phóng lên cho vừa sàn Arena.DECK ô), hai mép tây nam và đông nam, khán đài sau hai cạnh khuất (cạnh tây bắc là bản lật), cột cờ Tống ở góc tây và
    /// nam, Liêu ở góc bắc và đông, trống trận cạnh góc đông, và phông nền đứng yên theo máy quay, đổi theo mức (Game.ArenaScene).
    /// Vị trí tính bằng điểm ảnh của bản ghép (gốc ở góc trên trái hình thoi mặt đài 2048 × 1024, 128 điểm ảnh một ô) rồi đổi ra đơn
    /// vị Unity quanh tâm đài. Tranh nằm trong gói tranh vật phẩm (ItemArt) nên không vào tệp data chính của bản web; thiếu tranh nào
    /// thì bỏ qua mảnh đó.
    /// </summary>
    public sealed class ArenaView
    {
        const float PX = 128, W = 2048, H = 1024;
        const int BACK_ORDER = -31000, STAND_ORDER = -30995, EDGE_ORDER = -30993, DECK_ORDER = -30992;
        Transform root; SpriteRenderer back; int scene = -1; Vector3 center;

        public void Clear() { root = null; back = null; scene = -1; }

        /// <summary>Độ phóng của cả đài so với bản ghép 16 ô của thiết kế (sàn Arena.DECK ô), và độ phóng riêng của cờ, trống</summary>
        static float S => (float)(Arena.DECK / 16);
        const float PROP = 1.5f;

        /// <summary>Điểm ảnh của bản ghép ra điểm thế giới</summary>
        Vector3 At(float px, float py) => center + new Vector3((px - W / 2) * S / PX, (H / 2 - py) * S / PX, 0);

        SpriteRenderer Add(string art, Texture2D tex, Vector3 mid, float widthUnits, int order, bool flip)
        {
            var s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width / widthUnits, 0, SpriteMeshType.FullRect);
            var go = new GameObject(art); go.transform.SetParent(root, false); go.transform.position = mid;
            var r = go.AddComponent<SpriteRenderer>(); r.sprite = s; r.sortingOrder = order; r.flipX = flip;
            if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat;
            return r;
        }

        /// <summary>Mảnh của đài (mặt, mép, khán đài): rộng w điểm ảnh bản ghép, góc trên trái ở (px, py), phóng theo đài. Thiếu tranh thì bỏ qua</summary>
        void Put(string art, float px, float py, float w, int order, bool flip = false)
        {
            var tex = ItemArt.Get(art, false); if (tex == null || root == null) return;
            float h = w * tex.height / tex.width;
            Add(art, tex, At(px + w / 2, py + h / 2), w * S / PX, order, flip);
        }

        /// <summary>
        /// Vật đứng (cờ, trống): chân vật đặt ở điểm (footX, footY) của bản ghép, cao h điểm ảnh nhân PROP (không phóng theo đài, để không
        /// lấn nhân vật); (ax, ay) là chỗ của chân trong tranh tính từ góc trên trái, theo tỉ lệ. Xếp độ sâu theo ô của chân vật.
        /// </summary>
        void Stand(string art, float footX, float footY, float h, float ax, float ay)
        {
            var tex = ItemArt.Get(art, false); if (tex == null || root == null) return;
            float hu = h * PROP / PX, wu = hu * tex.width / tex.height; var foot = At(footX, footY); var sim = Iso.ToSim(foot);
            Add(art, tex, foot + new Vector3((0.5f - ax) * wu, (ay - 0.5f) * hu, 0), wu, Iso.Order(sim.x, sim.y), false);
        }

        public void Build(Transform mapRoot)
        {
            Clear(); if (mapRoot == null) return;
            root = new GameObject("Arena").transform; root.SetParent(mapRoot, false);
            double mid = Arena.RIM + Arena.DECK / 2; center = Iso.W(mid, mid);
            // Khán đài sau lưng, rộng nửa đài cộng 60 điểm ảnh
            float kw = W / 2 + 60; var kt = ItemArt.Get("khan_dai", false); float kh = kt != null ? kw * kt.height / kt.width : 0;
            Put("khan_dai", -70, H / 2 - kh + 10, kw, STAND_ORDER, true);
            Put("khan_dai", W / 2 + 10, H / 2 - kh + 10, kw, STAND_ORDER);
            Put("mep_tay_nam", 0, H / 2, W / 2, EDGE_ORDER);
            Put("mep_dong_nam", W / 2, H / 2, W / 2, EDGE_ORDER);
            Put("mat_dai_16", 0, 0, W, DECK_ORDER);
            // Cột cờ cao 320 điểm ảnh, chân cột ở 12% bề rộng tranh tính từ trái: Liêu góc bắc và đông, Tống góc tây và nam
            Stand("cot_co_lieu", W / 2, 16, 320, 0.12f, 1); Stand("cot_co_tong", 24, H / 2 + 2, 320, 0.12f, 1);
            Stand("cot_co_lieu", W - 24, H / 2 + 2, 320, 0.12f, 1); Stand("cot_co_tong", W / 2, H - 10, 320, 0.12f, 1);
            Stand("trong_tran", W - 150, H / 2 + 30, 163, 0.5f, 0.97f);
            var go = new GameObject("phong"); go.transform.SetParent(root, false);
            back = go.AddComponent<SpriteRenderer>(); back.sortingOrder = BACK_ORDER; if (Shapes.SpriteMat) back.sharedMaterial = Shapes.SpriteMat;
        }

        /// <summary>Mỗi khung: phông theo máy quay và phủ kín khung nhìn; đổi tranh khi mức đổi</summary>
        public void Draw(Game g, Camera cam)
        {
            if (back == null || cam == null) return;
            if (scene != g.ArenaScene || back.sprite == null)
            {
                scene = g.ArenaScene; var tex = ItemArt.Get(Arena.SCENES[Mathf.Clamp(scene, 0, Arena.SCENES.Length - 1)], false);
                back.sprite = tex != null ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect) : null;
            }
            if (back.sprite == null) return;
            var p = cam.transform.position; back.transform.position = new Vector3(p.x, p.y, 0);
            float vh = cam.orthographicSize * 2, vw = vh * cam.aspect; var b = back.sprite.bounds.size;
            float s = Mathf.Max(vw / b.x, vh / b.y) * 1.03f; back.transform.localScale = new Vector3(s, s, 1);
        }
    }
}
