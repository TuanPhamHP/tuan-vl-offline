// Bộ đọc ghi JSON dùng chung (thay JSON.parse, JSON.stringify của bản web). Tên trường camelCase như bản web,
// bỏ trường null (bản web không ghi undefined), số in như String(x) của JS (12345 chứ không 12345.0), JsMap đọc ghi như object.
using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using LacKiem.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace LacKiem.Save
{
    public static class Json
    {
        /// <summary>Thiết lập Newtonsoft dùng chung cho save, cài đặt, bản sao sâu</summary>
        public static readonly JsonSerializerSettings Settings = Make();

        static JsonSerializerSettings Make()
        {
            var s = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy { ProcessDictionaryKeys = false, OverrideSpecifiedNames = false } },
                NullValueHandling = NullValueHandling.Ignore,
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Double,
                Formatting = Formatting.None,
                Culture = CultureInfo.InvariantCulture,
            };
            s.Converters.Add(new JsNumberConverter());
            s.Converters.Add(new JsMapConverter());
            s.Converters.Add(new InsertionMapConverter());
            return s;
        }

        public static JsonSerializer Serializer() => JsonSerializer.Create(Settings);

        /// <summary>JSON.stringify(x)</summary>
        public static string Stringify(object x) => JsonConvert.SerializeObject(x, Settings);
        /// <summary>JSON.parse thành kiểu T</summary>
        public static T Parse<T>(string s) => JsonConvert.DeserializeObject<T>(s, Settings);
        /// <summary>JSON.parse thành cây JToken (không đổi chuỗi ngày, số thực là double)</summary>
        public static JToken ParseTree(string s)
        {
            using (var r = new JsonTextReader(new StringReader(s)) { DateParseHandling = DateParseHandling.None, FloatParseHandling = FloatParseHandling.Double })
            {
                var t = JToken.ReadFrom(r);
                // JSON.parse báo lỗi nếu còn chữ sau giá trị
                while (r.Read()) if (r.TokenType != JsonToken.Comment) throw new JsonReaderException("Thừa dữ liệu sau JSON");
                return t;
            }
        }
        /// <summary>Đổi cây JToken thành kiểu T bằng thiết lập chung</summary>
        public static T FromTree<T>(JToken t) => t.ToObject<T>(Serializer());
        /// <summary>JSON.parse(JSON.stringify(x))</summary>
        public static T DeepClone<T>(T x) => x == null ? default : Parse<T>(Stringify(x));
    }

    /// <summary>Số double như JS: ghi theo String(x) (NaN, vô cực ghi null như JSON.stringify), đọc được số, null, chuỗi số.</summary>
    public sealed class JsNumberConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(double) || t == typeof(double?);

        public override object ReadJson(JsonReader reader, Type t, object existing, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                case JsonToken.Undefined:
                    if (t == typeof(double?)) return null;
                    return 0.0; // Number(null) là 0
                case JsonToken.Integer:
                case JsonToken.Float:
                    return Convert.ToDouble(reader.Value, CultureInfo.InvariantCulture);
                case JsonToken.Boolean:
                    return (bool)reader.Value ? 1.0 : 0.0;
                case JsonToken.String:
                    {
                        var s = ((string)reader.Value).Trim();
                        if (s.Length == 0) return 0.0;
                        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : double.NaN;
                    }
                default:
                    // Object, mảng ở chỗ cần số: Number({}) là NaN; đọc bỏ qua cả khối
                    reader.Skip();
                    return t == typeof(double?) ? (object)null : double.NaN;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null) { writer.WriteNull(); return; }
            double x = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            if (double.IsNaN(x) || double.IsInfinity(x)) writer.WriteNull();
            else writer.WriteRawValue(Js.Num(x));
        }
    }

    /// <summary>JsMap&lt;V&gt; đọc ghi như object JS, giữ thứ tự khóa.</summary>
    public sealed class JsMapConverter : JsonConverter
    {
        static readonly MethodInfo READ = typeof(JsMapConverter).GetMethod(nameof(Read), BindingFlags.NonPublic | BindingFlags.Static);
        static readonly MethodInfo WRITE = typeof(JsMapConverter).GetMethod(nameof(Write), BindingFlags.NonPublic | BindingFlags.Static);

        public override bool CanConvert(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(JsMap<>);

        public override object ReadJson(JsonReader reader, Type t, object existing, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            return READ.MakeGenericMethod(t.GetGenericArguments()[0]).Invoke(null, new object[] { reader, serializer });
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null) { writer.WriteNull(); return; }
            WRITE.MakeGenericMethod(value.GetType().GetGenericArguments()[0]).Invoke(null, new object[] { writer, value, serializer });
        }

        static JsMap<V> Read<V>(JsonReader reader, JsonSerializer serializer)
        {
            var m = new JsMap<V>();
            if (reader.TokenType != JsonToken.StartObject) throw new JsonSerializationException("JsMap cần object, gặp " + reader.TokenType);
            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.EndObject) return m;
                if (reader.TokenType == JsonToken.Comment) continue;
                var k = (string)reader.Value;
                reader.Read();
                m[k] = reader.TokenType == JsonToken.Null ? default : serializer.Deserialize<V>(reader);
            }
            throw new JsonSerializationException("JsMap: object chưa đóng");
        }

        static void Write<V>(JsonWriter writer, JsMap<V> m, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            foreach (var kv in m)
            {
                writer.WritePropertyName(kv.Key);
                if (kv.Value == null) writer.WriteNull(); else serializer.Serialize(writer, kv.Value);
            }
            writer.WriteEndObject();
        }
    }

    /// <summary>InsertionMap&lt;string, V&gt; (Map của JS) ghi như object theo thứ tự chèn; khóa khác chuỗi đổi bằng ToString.</summary>
    public sealed class InsertionMapConverter : JsonConverter
    {
        static readonly MethodInfo READ = typeof(InsertionMapConverter).GetMethod(nameof(Read), BindingFlags.NonPublic | BindingFlags.Static);
        static readonly MethodInfo WRITE = typeof(InsertionMapConverter).GetMethod(nameof(Write), BindingFlags.NonPublic | BindingFlags.Static);

        public override bool CanConvert(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(InsertionMap<,>);

        public override object ReadJson(JsonReader reader, Type t, object existing, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var a = t.GetGenericArguments();
            return READ.MakeGenericMethod(a[0], a[1]).Invoke(null, new object[] { reader, serializer });
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null) { writer.WriteNull(); return; }
            var a = value.GetType().GetGenericArguments();
            WRITE.MakeGenericMethod(a[0], a[1]).Invoke(null, new object[] { writer, value, serializer });
        }

        static InsertionMap<K, V> Read<K, V>(JsonReader reader, JsonSerializer serializer)
        {
            var m = new InsertionMap<K, V>();
            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.EndObject) return m;
                if (reader.TokenType == JsonToken.Comment) continue;
                var ks = (string)reader.Value;
                var k = (K)Convert.ChangeType(ks, typeof(K), CultureInfo.InvariantCulture);
                reader.Read();
                m[k] = reader.TokenType == JsonToken.Null ? default : serializer.Deserialize<V>(reader);
            }
            throw new JsonSerializationException("InsertionMap: object chưa đóng");
        }

        static void Write<K, V>(JsonWriter writer, InsertionMap<K, V> m, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            foreach (var kv in m)
            {
                writer.WritePropertyName(Convert.ToString(kv.Key, CultureInfo.InvariantCulture));
                if (kv.Value == null) writer.WriteNull(); else serializer.Serialize(writer, kv.Value);
            }
            writer.WriteEndObject();
        }
    }
}
