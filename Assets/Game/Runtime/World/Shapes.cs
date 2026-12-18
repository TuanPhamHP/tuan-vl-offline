using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>Hình tạm sinh bằng code cho renderer demo: tròn mềm, vòng, chất liệu không ánh sáng</summary>
    public static class Shapes
    {
        static Sprite _dot, _ring;
        static Material _sprite, _mesh;

        /// <summary>Hình tròn mềm mép, đường kính 1 đơn vị</summary>
        public static Sprite Dot => _dot ? _dot : _dot = Make(64, (d) => Mathf.Clamp01((1 - d) * 10));
        /// <summary>Vòng tròn mảnh, đường kính 1 đơn vị</summary>
        public static Sprite Ring => _ring ? _ring : _ring = Make(128, (d) => Mathf.Clamp01(1 - Mathf.Abs(d - 0.93f) * 22));

        static Sprite Make(int n, System.Func<float, float> alpha)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "lk-shape" };
            var px = new Color32[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    float x = (i + 0.5f) / n * 2 - 1, y = (j + 0.5f) / n * 2 - 1, d = Mathf.Sqrt(x * x + y * y);
                    px[j * n + i] = new Color32(255, 255, 255, (byte)(alpha(d) * 255));
                }
            t.SetPixels32(px); t.Apply(false, true);
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n, 0, SpriteMeshType.FullRect);
        }

        /// <summary>Chất liệu sprite không ánh sáng của URP 2D (không cần Light 2D)</summary>
        public static Material SpriteMat
        {
            get
            {
                if (_sprite) return _sprite;
                var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
                _sprite = sh ? new Material(sh) { name = "lk-sprite" } : null;
                return _sprite;
            }
        }

        /// <summary>Chất liệu cho mesh màu đỉnh (nền, nhà)</summary>
        public static Material MeshMat
        {
            get
            {
                if (_mesh) return _mesh;
                var sh = Resources.Load<Shader>("LacKiemUnlit") ?? Shader.Find("LacKiem/Unlit Vertex Color");
                _mesh = new Material(sh) { name = "lk-mesh" };
                return _mesh;
            }
        }

        public static SpriteRenderer NewSprite(Transform parent, string name, Sprite s, Color c)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var r = go.AddComponent<SpriteRenderer>(); r.sprite = s; r.color = c;
            if (SpriteMat) r.sharedMaterial = SpriteMat;
            return r;
        }
    }
}
