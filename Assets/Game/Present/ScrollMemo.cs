// Vị trí cuộn của các vùng cuộn trong bảng, nhớ qua những lần bảng dựng lại (chủ dự án 30/12/2026: thẻ chi tiết món đang đọc dở thì tự
// nhảy lên đầu). Phần số thuần, không tham chiếu UnityEngine để test chạy được ngoài Unity; Runtime/UI/Ui.Keep gắn nó vào ScrollView.
using System;
using System.Collections.Generic;

namespace LacKiem.Present
{
    /// <summary>
    /// Mỗi vùng (area, khóa ổn định của một chỗ cuộn, ví dụ "bag.card") nhớ thứ đang xem trong vùng (subject, ví dụ id món) và vị trí cuộn.
    /// Bảng dựng lại thì tạo vùng cuộn mới: cùng thứ đang xem thì cuộn về chỗ cũ, đổi sang thứ khác thì về đầu. Mỗi lần dựng một vùng cuộn
    /// là một lượt (Gen); chỉ lượt mới nhất được ghi, để vùng cuộn cũ đã gỡ khỏi cây không đè số của vùng mới.
    /// </summary>
    public sealed class ScrollMemo
    {
        sealed class Rec { public string Subj = ""; public float Y; public int Gen; }
        readonly Dictionary<string, Rec> recs = new Dictionary<string, Rec>();

        /// <summary>Bắt đầu một lượt dựng vùng area đang xem subject: trả số lượt; y là chỗ cần cuộn tới (0 khi lần đầu hay đổi thứ đang xem)</summary>
        public int Begin(string area, string subject, out float y)
        {
            subject ??= "";
            if (!recs.TryGetValue(area, out var r)) recs[area] = r = new Rec();
            if (r.Subj != subject) { r.Subj = subject; r.Y = 0; }
            r.Gen++; y = r.Y;
            return r.Gen;
        }

        /// <summary>Ghi chỗ cuộn của lượt gen; lượt cũ (vùng cuộn đã bị thay) thì bỏ qua và trả false</summary>
        public bool Save(string area, int gen, float y)
        {
            if (!recs.TryGetValue(area, out var r) || r.Gen != gen) return false;
            r.Y = float.IsNaN(y) || y < 0 ? 0 : y;
            return true;
        }

        /// <summary>Chỗ cuộn đang nhớ của vùng (0 nếu chưa có)</summary>
        public float Get(string area) => recs.TryGetValue(area, out var r) ? r.Y : 0;

        /// <summary>Quên mọi vùng có khóa bắt đầu bằng prefix (bảng vừa mở lại thì thẻ, danh sách về đầu như lần mở đầu tiên)</summary>
        public void Forget(string prefix)
        {
            List<string> drop = null;
            foreach (var k in recs.Keys) if (k.StartsWith(prefix, StringComparison.Ordinal)) (drop ??= new List<string>()).Add(k);
            if (drop == null) return;
            // Giữ số lượt (không xóa bản ghi) để vùng cuộn cũ còn sống không ghi đè được sau khi quên
            foreach (var k in drop) { var r = recs[k]; r.Subj = ""; r.Y = 0; r.Gen++; }
        }
    }
}
