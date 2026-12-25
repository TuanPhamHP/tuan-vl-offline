// Đọc tài nguyên 3D của client JX2 (mesh, ani, mtl KSword3D) từ thư mục đã bung khỏi .pak.
// Không dùng UnityEngine, để công cụ dòng lệnh ngoài Unity dựng thử được.
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;

namespace LacKiem.Jx2
{
    public sealed class KBone
    {
        public string Name, Parent;
        public Matrix4x4 Offset;   // đỉnh (không gian lưới) sang không gian xương, quy ước vector hàng
        public Matrix4x4 Base;
        public int[] Index;
        public float[] Weight;
    }

    public sealed class KMesh
    {
        public Vector3[] Pos, Normal;
        public Vector2[] Uv;
        public int[] Tri;
        public int[] Subset;      // theo mặt
        public int Subsets;
        public KBone[] Bones = Array.Empty<KBone>();
    }

    public sealed class KAni
    {
        public string Name;
        public string[] Bones;
        public int Frames;
        public float FrameMs;
        public Matrix4x4[][] World;   // [xương][khung], ma trận thế giới tuyệt đối
    }

    public static class Jx2
    {
        static Encoding gbk;
        public static Encoding Gbk
        {
            get
            {
                if (gbk == null)
                {
#if !UNITY_5_3_OR_NEWER
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
                    // Máy không có bảng mã 936 thì đọc tạm Latin-1: đường dẫn ASCII vẫn băm đúng, chỉ tên tiếng Trung hiển thị sai
                    try { gbk = Encoding.GetEncoding(936); } catch { gbk = Encoding.GetEncoding(28591); }
                }
                return gbk;
            }
        }

        // Mã băm tên tệp trong gói (g_FileName2Id của Kingsoft).
        public static uint Hash(string path)
        {
            byte[] s = Gbk.GetBytes(path.Replace('/', '\\').ToLowerInvariant());
            // char của engine có dấu: byte từ 0x80 (chữ Hán GBK) tính là số âm; mọi phép tính quấn 32 bit
            uint id = 0;
            for (int i = 0; i < s.Length; i++)
                id = unchecked((id + (uint)((i + 1) * (sbyte)s[i])) % 0x8000000b * 0xffffffef);
            return id ^ 0x12345678;
        }

        static string Str(byte[] d, int o, int n)
        {
            int e = o;
            while (e < o + n && d[e] != 0) e++;
            return Gbk.GetString(d, o, e - o);
        }

        static Matrix4x4 Mat(byte[] d, int o)
        {
            float f(int i) => BitConverter.ToSingle(d, o + 4 * i);
            return new Matrix4x4(f(0), f(1), f(2), f(3), f(4), f(5), f(6), f(7), f(8), f(9), f(10), f(11), f(12), f(13), f(14), f(15));
        }

        public static bool IsMesh(byte[] d) => d.Length > 0x120 && d[0] == 'K' && d[1] == 'S' && d[2] == 'w' && d[0x54] == 'H' && d[0x55] == 'S';
        public static bool IsAni(byte[] d) => d.Length > 58 && d[0] == 'M' && d[1] == 'I' && d[2] == 'N' && d[3] == 'A';

        /// <summary>
        /// Tệp nén trong client (52 tệp ani NPC, quái, trong đó chồn 七彩貂 của Linh Điêu): u32 2, u32 cỡ gốc, rồi luồng UCL NRV2B như gói
        /// pak (jx2-assets/tools/pak.c). Tệp không nén thì trả nguyên
        /// </summary>
        public static byte[] Unpack(byte[] d)
        {
            if (d == null || d.Length < 9 || BitConverter.ToInt32(d, 0) != 2) return d;
            int dl = BitConverter.ToInt32(d, 4); if (dl <= 0 || dl > 64 << 20) return d;
            var o = new byte[dl]; int ol = 0, il = 8, sl = d.Length; uint bb = 0, last = 1;
            int Gb() { bb = (bb & 0x7f) != 0 ? bb * 2 : (uint)(il < sl ? d[il++] : 0) * 2 + 1; return (int)((bb >> 8) & 1); }
            while (true)
            {
                while (Gb() == 1) { if (ol >= dl || il >= sl) return o; o[ol++] = d[il++]; }
                uint mo = 1;
                do mo = mo * 2 + (uint)Gb(); while (Gb() == 0);
                if (mo == 2) mo = last;
                else { if (il >= sl) return o; mo = (mo - 3) * 256 + d[il++]; if (mo == 0xffffffffu) break; last = ++mo; }
                uint ml = (uint)Gb(); ml = ml * 2 + (uint)Gb();
                if (ml == 0) { ml = 1; do ml = ml * 2 + (uint)Gb(); while (Gb() == 0); ml += 2; }
                if (mo > 0xd00) ml++;
                if (mo > ol) throw new InvalidDataException("luồng NRV2B hỏng");
                for (uint i = 0; i <= ml && ol < dl; i++, ol++) o[ol] = o[ol - mo];
                if (ol >= dl) break;
            }
            return o;
        }

        public static KMesh Mesh(byte[] d)
        {
            if (!IsMesh(d)) throw new InvalidDataException("không phải mesh KSword3D");
            int u(int i) => BitConverter.ToInt32(d, 0x90 + 4 * i);
            int nv = u(0), nf = u(1), pos = u(3), nor = u(4), uv = u(6), fac = u(9), sub = u(10), skin = u(11);
            var m = new KMesh { Subsets = Math.Max(1, u(2)), Pos = new Vector3[nv], Tri = new int[nf * 3], Subset = new int[nf] };
            for (int i = 0; i < nv; i++) m.Pos[i] = V3(d, pos + 12 * i);
            if (nor != 0) { m.Normal = new Vector3[nv]; for (int i = 0; i < nv; i++) m.Normal[i] = V3(d, nor + 12 * i); }
            if (uv != 0) { m.Uv = new Vector2[nv]; for (int i = 0; i < nv; i++) m.Uv[i] = new Vector2(BitConverter.ToSingle(d, uv + 12 * i), BitConverter.ToSingle(d, uv + 12 * i + 4)); }
            for (int i = 0; i < nf * 3; i++) m.Tri[i] = BitConverter.ToInt32(d, fac + 4 * i);
            if (sub != 0) for (int i = 0; i < nf; i++) m.Subset[i] = BitConverter.ToInt32(d, sub + 4 * i);
            if (skin != 0)
            {
                int o = skin, nb = BitConverter.ToInt32(d, o); o += 4;
                m.Bones = new KBone[nb];
                for (int b = 0; b < nb; b++)
                {
                    var k = new KBone { Name = Str(d, o, 30), Parent = Str(d, o + 30, 30) }; o += 60;
                    int nc = BitConverter.ToInt32(d, o); o += 4 + 30 * nc;
                    k.Offset = Mat(d, o); o += 64;
                    k.Base = Mat(d, o); o += 64;
                    int nr = BitConverter.ToInt32(d, o); o += 4;
                    k.Index = new int[nr]; k.Weight = new float[nr];
                    for (int i = 0; i < nr; i++) k.Index[i] = BitConverter.ToInt32(d, o + 4 * i);
                    o += 4 * nr;
                    for (int i = 0; i < nr; i++) k.Weight[i] = BitConverter.ToSingle(d, o + 4 * i);
                    o += 4 * nr;
                    m.Bones[b] = k;
                }
            }
            return m;
        }

        static Vector3 V3(byte[] d, int o) => new Vector3(BitConverter.ToSingle(d, o), BitConverter.ToSingle(d, o + 4), BitConverter.ToSingle(d, o + 8));

        // Tên động tác dạng hex của byte GBK gốc, để so tên mà không cần bảng mã.
        public static string AniKey(byte[] d)
        {
            var sb = new StringBuilder();
            for (int i = 16; i < 46 && d[i] != 0; i++) sb.Append(d[i].ToString("x2"));
            return sb.ToString();
        }

        // Chỉ đọc đầu tệp: tên động tác, số xương, số khung.
        public static (string name, int bones, int frames, float ms) AniHead(byte[] d) =>
            (Str(d, 16, 30), BitConverter.ToInt32(d, 46), BitConverter.ToInt32(d, 50), BitConverter.ToSingle(d, 54));

        public static KAni Ani(byte[] d)
        {
            d = Unpack(d);
            if (!IsAni(d)) throw new InvalidDataException("không phải ani");
            var (name, nb, nf, ms) = AniHead(d);
            var a = new KAni { Name = name, Frames = nf, FrameMs = ms, Bones = new string[nb], World = new Matrix4x4[nb][] };
            int o = 58;
            for (int b = 0; b < nb; b++) a.Bones[b] = Str(d, o + 30 * b, 30);
            o += 30 * nb;
            if (o + (long)nb * nf * 64 > d.Length) throw new InvalidDataException("ani thiếu dữ liệu");
            for (int b = 0; b < nb; b++)
            {
                a.World[b] = new Matrix4x4[nf];
                for (int f = 0; f < nf; f++, o += 64) a.World[b][f] = Mat(d, o);
            }
            return a;
        }

        // Tách ma trận xương (vector hàng) thành vị trí và phép quay cứng; bỏ tỉ lệ, trả tỉ lệ trung bình và định thức để bên gọi soi.
        public static void Rigid(Matrix4x4 m, out Vector3 pos, out Quaternion rot, out float scale, out bool mirrored)
        {
            var x = new Vector3(m.M11, m.M12, m.M13); var y = new Vector3(m.M21, m.M22, m.M23); var z = new Vector3(m.M31, m.M32, m.M33);
            scale = (x.Length() + y.Length() + z.Length()) / 3;
            mirrored = Vector3.Dot(Vector3.Cross(x, y), z) < 0;
            x = Vector3.Normalize(x);
            y = Vector3.Normalize(y - x * Vector3.Dot(x, y));
            z = Vector3.Cross(x, y);
            var r = new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1);
            rot = Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(r));
            pos = m.Translation;
        }

        // Mọi clip trong một tệp ani. Tệp NPC gộp nhiều động tác: đầu tệp "MINA", 0, số clip; mỗi clip là u32 kiểu (10), tên[30],
        // số xương, số khung, ms mỗi khung, tên xương[30 × số xương], ma trận thế giới [xương][khung]. Tệp người chơi thường chỉ một clip.
        public static List<KAni> AniAll(byte[] d)
        {
            d = Unpack(d);
            if (!IsAni(d)) throw new InvalidDataException("không phải ani");
            int cnt = BitConverter.ToInt32(d, 8), o = 12;
            var r = new List<KAni>();
            for (int k = 0; k < cnt && o + 46 <= d.Length; k++)
            {
                string name = Str(d, o + 4, 30);
                int nb = BitConverter.ToInt32(d, o + 34), nf = BitConverter.ToInt32(d, o + 38);
                float ms = BitConverter.ToSingle(d, o + 42);
                if (nb <= 0 || nf <= 0 || nb > 512 || nf > 100000) break;
                long end = o + 46L + 30L * nb + 64L * nb * nf;
                if (end > d.Length) break;
                var a = new KAni { Name = name, Frames = nf, FrameMs = ms, Bones = new string[nb], World = new Matrix4x4[nb][] };
                int p = o + 46;
                for (int b = 0; b < nb; b++) a.Bones[b] = Str(d, p + 30 * b, 30);
                p += 30 * nb;
                for (int b = 0; b < nb; b++)
                {
                    a.World[b] = new Matrix4x4[nf];
                    for (int f = 0; f < nf; f++, p += 64) a.World[b][f] = Mat(d, p);
                }
                r.Add(a);
                o = (int)end;
            }
            return r;
        }

        /// <summary>
        /// Tên tệp texture màu (không kèm đường dẫn) của mtl, theo thứ tự vật liệu. Mtl ghi texture theo ba kiểu (docs/thiet-ke/thu-cuoi.md
        /// mục 12.1): lớp *MAP_DIFFUSE (đa số); không có DIFFUSE thì texture màu nằm ở lớp *MAP_ đầu tiên (thường là *MAP_OPACITY, 121 thú
        /// cưỡi), lấy mọi lớp cùng kiểu đó; không có tên lớp nào (ô tên để trống: byte 0 rồi 0xCC, 71 thú cưỡi) thì lấy đường dẫn ở +20 của
        /// các ô trống đó, cuối cùng là chuỗi .tga/.dds đầu tiên. Đường dẫn của lớp luôn ở +20 tính từ đầu ô tên lớp.
        /// Dùng chung cho bộ nhập ngựa, thú cưỡi, nhân vật và ngoại trang.
        /// </summary>
        public static List<string> MtlTextures(byte[] d)
        {
            var r = MtlLayer(d, "*MAP_DIFFUSE");
            if (r.Count > 0 || d == null) return r;
            string kind = null;
            byte[] map = Encoding.ASCII.GetBytes("*MAP_");
            for (int i = 0; i + 40 <= d.Length && kind == null; i++)
            {
                if (!At(d, i, map)) continue;
                int e = i + map.Length;
                while (e < d.Length && e < i + 20 && ((d[e] >= (byte)'A' && d[e] <= (byte)'Z') || d[e] == (byte)'_')) e++;
                if (e > i + map.Length && e < d.Length && d[e] == 0) kind = Encoding.ASCII.GetString(d, i, e - i);
            }
            if (kind != null) return MtlLayer(d, kind);
            // Ô tên lớp để trống: byte 0 rồi 19 byte 0xCC, đường dẫn ở +20
            for (int i = 0; i + 40 <= d.Length; i++)
            {
                if (d[i] != 0) continue;
                bool fill = true;
                for (int k = 1; k < 20 && fill; k++) fill = d[i + k] == 0xCC;
                if (!fill) continue;
                string p = Str(d, i + 20, Math.Min(256, d.Length - i - 20));
                if (IsTex(p)) r.Add(FileOf(p));
                i += 19;
            }
            if (r.Count > 0) return r;
            // Dự phòng: chuỗi .tga/.dds đầu tiên không có byte đệm 0xCC, 0xCD
            for (int i = 0; i < d.Length; i++)
            {
                if (d[i] == 0 || d[i] == 0xCC || d[i] == 0xCD || (i > 0 && d[i - 1] != 0 && d[i - 1] != 0xCC && d[i - 1] != 0xCD)) continue;
                int e = i; while (e < d.Length && e < i + 256 && d[e] != 0 && d[e] != 0xCC && d[e] != 0xCD) e++;
                if (e < d.Length && d[e] == 0)
                {
                    string p = Gbk.GetString(d, i, e - i);
                    if (IsTex(p)) { r.Add(FileOf(p)); break; }
                }
                i = e;
            }
            return r;
        }

        /// <summary>
        /// Texture màu của từng vật liệu trong mtl theo cấu trúc LTAM (đầu tệp "LTAM", u32, u32 số vật liệu; mỗi vật liệu 80 byte đầu, số map ở
        /// +76; mỗi map u32, ô tên 20 byte, đường dẫn 256 byte, u32): vật liệu thứ i ứng với tập mặt i của lưới. Mỗi vật liệu lấy lớp
        /// *MAP_DIFFUSE, không có thì lớp ô tên trống, rồi *MAP_OPACITY (Hồ Ly: hai vật liệu chỉ có OPACITY mang texture thân, một vật liệu
        /// DIFFUSE mang texture đuôi); vật liệu không có map nào là null. Không đúng cấu trúc thì null (bên gọi dùng MtlTextures)
        /// </summary>
        public static List<string> MtlMaterials(byte[] d)
        {
            if (d == null || d.Length < 12 || d[0] != 'L' || d[1] != 'T' || d[2] != 'A' || d[3] != 'M') return null;
            int n = BitConverter.ToInt32(d, 8), o = 12;
            if (n <= 0 || n > 64) return null;
            var r = new List<string>();
            for (int i = 0; i < n; i++)
            {
                if (o + 80 > d.Length) return null;
                int cnt = BitConverter.ToInt32(d, o + 76); o += 80;
                if (cnt < 0 || cnt > 16 || o + 284L * cnt > d.Length) return null;
                string dif = null, blank = null, opa = null;
                for (int k = 0; k < cnt; k++, o += 284)
                {
                    string name = Str(d, o + 4, 20), path = Str(d, o + 24, 256);
                    if (!IsTex(path)) continue;
                    string f = FileOf(path);
                    if (name == "*MAP_DIFFUSE") dif ??= f; else if (name.Length == 0 || d[o + 4] == 0) blank ??= f; else if (name == "*MAP_OPACITY") opa ??= f;
                }
                r.Add(dif ?? blank ?? opa);
            }
            return r;
        }

        /// <summary>Tên tệp texture của từng lớp tên key (ví dụ "*MAP_DIFFUSE") trong mtl: đường dẫn ở +20 tính từ đầu tên lớp</summary>
        static List<string> MtlLayer(byte[] d, string key)
        {
            var r = new List<string>();
            if (d == null) return r;
            byte[] k = Encoding.ASCII.GetBytes(key);
            for (int i = 0; i + 40 <= d.Length; i++)
            {
                if (!At(d, i, k)) continue;
                r.Add(FileOf(Str(d, i + 20, Math.Min(256, d.Length - i - 20))));
            }
            return r;
        }

        static bool At(byte[] d, int i, byte[] k)
        {
            if (i + k.Length > d.Length) return false;
            for (int j = 0; j < k.Length; j++) if (d[i + j] != k[j]) return false;
            return true;
        }
        static bool IsTex(string p) => p.EndsWith(".tga", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".dds", StringComparison.OrdinalIgnoreCase);
        static string FileOf(string p) { int c = Math.Max(p.LastIndexOf('\\'), p.LastIndexOf('/')); return c >= 0 ? p.Substring(c + 1) : p; }

        // TGA 24/32 bit, thô hoặc RLE; trả RGBA từ trên xuống.
        public static byte[] Tga(byte[] d, out int w, out int h)
        {
            int idLen = d[0], type = d[2], bpp = d[16], desc = d[17];
            w = d[12] | d[13] << 8; h = d[14] | d[15] << 8;
            if ((type != 2 && type != 10) || (bpp != 24 && bpp != 32)) throw new InvalidDataException("TGA kiểu " + type + "/" + bpp);
            int n = bpp / 8, o = 18 + idLen, px = w * h;
            var o32 = new byte[px * 4];
            int i = 0;
            void put(int s) { o32[i * 4] = d[s + 2]; o32[i * 4 + 1] = d[s + 1]; o32[i * 4 + 2] = d[s]; o32[i * 4 + 3] = n == 4 ? d[s + 3] : (byte)255; i++; }
            if (type == 2) for (; i < px; o += n) put(o);
            else while (i < px)
            {
                int c = d[o++], k = (c & 127) + 1;
                if ((c & 128) != 0) { for (int j = 0; j < k && i < px; j++) put(o); o += n; }
                else for (int j = 0; j < k && i < px; j++, o += n) put(o);
            }
            if ((desc & 0x20) == 0)
            {
                var t = new byte[w * 4];
                for (int y = 0; y < h / 2; y++)
                {
                    Buffer.BlockCopy(o32, y * w * 4, t, 0, w * 4);
                    Buffer.BlockCopy(o32, (h - 1 - y) * w * 4, o32, y * w * 4, w * 4);
                    Buffer.BlockCopy(t, 0, o32, (h - 1 - y) * w * 4, w * 4);
                }
            }
            return o32;
        }
    }

    // Thư mục chứa các gói đã bung: <root>/<gói>/<id hex>.<đuôi đoán>.
    public sealed class Jx2Store
    {
        // Gói vá đứng trước: cùng id thì lấy bản ở gói đầu tiên có.
        static readonly string[] ORDER = { "shiina", "update", "update_c", "settings_c", "settings", "resource", "ui", "image", "uimage", "spr", "maps", "script", "sound" };
        readonly Dictionary<uint, string> files = new Dictionary<uint, string>();
        public readonly string Root;

        public Jx2Store(string root)
        {
            Root = root;
            foreach (string pak in ORDER)
            {
                string dir = Path.Combine(root, pak);
                if (!Directory.Exists(dir)) continue;
                foreach (string f in Directory.EnumerateFiles(dir))
                {
                    string n = Path.GetFileNameWithoutExtension(f);
                    if (n.Length == 8 && uint.TryParse(n, System.Globalization.NumberStyles.HexNumber, null, out uint id) && !files.ContainsKey(id)) files[id] = f;
                }
            }
        }

        public IEnumerable<string> All => files.Values;
        public string Find(string path) => files.TryGetValue(Jx2.Hash(path), out string f) ? f : null;
        public byte[] Read(string path) { string f = Find(path); return f == null ? null : File.ReadAllBytes(f); }
        public string Text(string path) { byte[] d = Read(path); return d == null ? null : Jx2.Gbk.GetString(d); }
    }
}
