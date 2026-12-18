using System;
using System.Collections;
using System.Collections.Generic;

namespace LacKiem.Core
{
    /// <summary>
    /// Object JS dùng làm bảng tra. Thứ tự duyệt như JS: khóa dạng chỉ số mảng ("0" tới "4294967294", không số 0 đứng đầu)
    /// tăng dần trước, rồi các khóa khác theo thứ tự chèn. Get khóa thiếu trả default, như undefined.
    /// </summary>
    public sealed class JsMap<V> : IEnumerable<KeyValuePair<string, V>>
    {
        readonly Dictionary<string, V> map = new Dictionary<string, V>(StringComparer.Ordinal);
        readonly List<string> order = new List<string>();   // khóa thường, theo thứ tự chèn
        readonly List<uint> index = new List<uint>();       // khóa dạng chỉ số, giữ tăng dần

        public JsMap() { }

        public int Count => map.Count;

        public V this[string k]
        {
            get => map.TryGetValue(k, out var v) ? v : default;
            set
            {
                if (!map.ContainsKey(k))
                {
                    if (IsIndex(k, out uint i)) { int p = index.BinarySearch(i); index.Insert(~p, i); }
                    else order.Add(k);
                }
                map[k] = value;
            }
        }

        /// <summary>Cho cú pháp khởi tạo { ["a"] = 1 } và { { "a", 1 } }.</summary>
        public void Add(string k, V v) => this[k] = v;

        public bool Has(string k) => map.ContainsKey(k);

        public bool TryGet(string k, out V v) => map.TryGetValue(k, out v);

        public bool Delete(string k)
        {
            if (!map.Remove(k)) return false;
            if (IsIndex(k, out uint i)) index.RemoveAt(index.BinarySearch(i));
            else order.Remove(k);
            return true;
        }

        public void Clear() { map.Clear(); order.Clear(); index.Clear(); }

        /// <summary>Object.keys.</summary>
        public List<string> Keys()
        {
            var r = new List<string>(map.Count);
            foreach (var i in index) r.Add(i.ToString(System.Globalization.CultureInfo.InvariantCulture));
            r.AddRange(order);
            return r;
        }

        /// <summary>Object.values.</summary>
        public List<V> Values()
        {
            var r = new List<V>(map.Count);
            foreach (var k in Keys()) r.Add(map[k]);
            return r;
        }

        public IEnumerator<KeyValuePair<string, V>> GetEnumerator()
        {
            foreach (var k in Keys()) yield return new KeyValuePair<string, V>(k, map[k]);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Khóa chỉ số mảng của JS: chuỗi thập phân chuẩn của số nguyên 0..2^32−2.</summary>
        static bool IsIndex(string k, out uint i)
        {
            i = 0;
            if (k.Length == 0 || k.Length > 10) return false;
            if (k.Length > 1 && k[0] == '0') return false;
            ulong n = 0;
            foreach (char ch in k)
            {
                if (ch < '0' || ch > '9') return false;
                n = n * 10 + (ulong)(ch - '0');
            }
            if (n > 4294967294UL) return false;
            i = (uint)n;
            return true;
        }
    }

    /// <summary>Map của JS: khóa bất kỳ, duyệt theo thứ tự chèn.</summary>
    public sealed class InsertionMap<K, V> : IEnumerable<KeyValuePair<K, V>>
    {
        readonly Dictionary<K, V> map = new Dictionary<K, V>();
        readonly List<K> order = new List<K>();

        public int Count => map.Count;

        public V this[K k]
        {
            get => map.TryGetValue(k, out var v) ? v : default;
            set { if (!map.ContainsKey(k)) order.Add(k); map[k] = value; }
        }

        public void Add(K k, V v) => this[k] = v;
        public bool Has(K k) => map.ContainsKey(k);
        public bool TryGet(K k, out V v) => map.TryGetValue(k, out v);
        public bool Delete(K k) { if (!map.Remove(k)) return false; order.Remove(k); return true; }
        public void Clear() { map.Clear(); order.Clear(); }
        public List<K> Keys() => new List<K>(order);

        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            foreach (var k in order) yield return new KeyValuePair<K, V>(k, map[k]);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
