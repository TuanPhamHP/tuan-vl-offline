// Hàng ô phím tắt vật phẩm (Data/OVatPham.cs, docs/thiet-ke/giao-dien/hud.md mục 8): gán, gỡ, đổi chỗ, dùng món từ ô. Dùng món đi qua đúng lệnh
// công khai như nút ở Túi đồ: bình thuốc qua UsePot(k, cấp) với luật uống và giãn cách khi PK (Game.Pots.cs), thuốc nhanh qua UsePot(nhu cầu)
// như hai nút thuốc cũ, túi mở ra món qua OpenPouch, món hàng qua UseGoodsN. Lưu ở c.ItemBar (save bản 30). Auto không dùng các lệnh này.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Hàng ô của nhân vật, luôn đủ OVatPham.N ô (save dựng tay hay nhân vật thử thiếu thì bù ô trống)</summary>
        List<string> Ob
        {
            get
            {
                var b = C.ItemBar; if (b == null) C.ItemBar = b = OVatPham.New();
                while (b.Count < OVatPham.N) b.Add("");
                return b;
            }
        }

        static bool ObIn(int i) => i >= 0 && i < OVatPham.N;

        /// <summary>Khóa đang gán ở ô i ("" là ô trống)</summary>
        public string ObKey(int i) => ObIn(i) ? Ob[i] ?? "" : "";

        /// <summary>Ô đang giữ khóa key; không có thì −1</summary>
        public int ObSlotOf(string key)
        {
            if (string.IsNullOrEmpty(key)) return -1;
            var b = Ob; for (int i = 0; i < OVatPham.N; i++) if (b[i] == key) return i;
            return -1;
        }

        /// <summary>Số món của khóa đang mang trong hành trang: số bình của dòng và cấp đó, hay số món hàng gộp phần khóa và phần thường</summary>
        public double ObHave(string key)
        {
            if (OVatPham.IsQuick(key, out var need)) return Chars.PotQuick(C, need);
            if (OVatPham.IsPot(key, out var k, out var t)) { var row = C.Pots?[k]; return row != null && t < row.Count ? row[t] : 0; }
            return string.IsNullOrEmpty(key) ? 0 : GoodsHave(key, false) + GoodsHave(key, true);
        }

        /// <summary>Số món của ô i đang có (ô trống là 0)</summary>
        public double ObCount(int i) => ObHave(ObKey(i));

        /// <summary>Vì sao chưa gán được khóa key vào ô i; null là gán được</summary>
        public string ObSetWhy(int i, string key)
        {
            if (!ObIn(i)) return "Không có ô phím tắt này.";
            if (!OVatPham.Bindable(key)) return (OVatPham.Name(key) ?? "Món này") + " không gán vào ô phím tắt được, chỉ gán món dùng được bằng nút Dùng hay Uống.";
            return null;
        }

        /// <summary>Gán khóa key vào ô i; khóa đó đang ở ô khác thì chuyển sang ô i (mỗi món một ô). Ô i đang có món khác thì món đó bị thay</summary>
        public bool ObSet(int i, string key)
        {
            if (ObSetWhy(i, key) != null) return false;
            var b = Ob; int j = ObSlotOf(key); if (j >= 0) b[j] = "";
            b[i] = key; Rev++; return true;
        }

        /// <summary>Gỡ món ở ô i (bấm chuột phải hay kéo ra ngoài); ô đã trống thì false</summary>
        public bool ObClear(int i)
        {
            if (!ObIn(i) || string.IsNullOrEmpty(Ob[i])) return false;
            Ob[i] = ""; Rev++; return true;
        }

        /// <summary>Đổi chỗ hai ô (kéo ô này thả lên ô kia)</summary>
        public bool ObSwap(int a, int b)
        {
            if (!ObIn(a) || !ObIn(b) || a == b) return false;
            var r = Ob; var x = r[a]; r[a] = r[b]; r[b] = x; Rev++; return true;
        }

        /// <summary>
        /// Bình mà ô thuốc nhanh need đang chỉ tới để vẽ tranh: bình sẽ uống khi bấm (PotNext), không có thì bình cấp cao nhất đang mang của dòng đó
        /// hay dòng cả hai; hết sạch thì bình cấp 1 của dòng đó
        /// </summary>
        public (string K, int T) ObQuickPot(string need)
        {
            var (pk, pt) = PotNext(need); if (pk != null) return (pk, pt);
            foreach (var k in new[] { need, "hm" })
            {
                var row = C.Pots?[k]; if (row == null) continue;
                for (int t = System.Math.Min(row.Count, Economy.PotTiers(k)) - 1; t >= 0; t--) if (row[t] > 0) return (k, t);
            }
            return (need, 0);
        }

        /// <summary>
        /// Vì sao chưa dùng được món ở ô i lúc này; null là dùng được. Lý do lấy từ lệnh dùng tương ứng (PotWhy, OpenPouchWhy, UseGoodsWhy). Ô thuốc
        /// nhanh thì là lý do để báo khi ObUse không uống được, theo lời của hai nút thuốc cũ
        /// </summary>
        public string ObUseWhy(int i)
        {
            string key = ObKey(i);
            if (key == "") return "Ô phím tắt " + (ObIn(i) ? OVatPham.KEYS[i] : "") + " còn trống: kéo món dùng được từ Túi đồ thả vào ô.";
            if (OVatPham.IsQuick(key, out var need)) return QuickWhy(need);
            if (!OVatPham.Bindable(key)) return (OVatPham.Name(key) ?? "Món này") + " không dùng từ ô phím tắt được.";
            if (ObHave(key) < 1) return "Không còn " + OVatPham.Name(key) + " trong hành trang.";
            if (OVatPham.IsPot(key, out var k, out var t)) return PotWhy(k, t);
            if (Pouches.IsPouch(key)) return OpenPouchWhy(key);
            return UseGoodsWhy(key);
        }

        /// <summary>Dùng một món ở ô i (bấm ô hay bấm phím của ô); hết món thì ô vẫn giữ gán. Không dùng được thì false (lý do ở ObUseWhy)</summary>
        public bool ObUse(int i)
        {
            string key = ObKey(i);
            // Thuốc nhanh: đúng lệnh của nút thuốc cũ (tự chọn bình, hết bình nội lực thì Hồi Khí Đan của Thế Lực)
            if (OVatPham.IsQuick(key, out var need)) return UsePot(need);
            if (ObUseWhy(i) != null) return false;
            if (OVatPham.IsPot(key, out var k, out var t)) return UsePot(k, t);
            if (Pouches.IsPouch(key)) return OpenPouch(key) != null;
            return UseGoodsN(key, 1) >= 1;
        }

        /// <summary>Lý do thuốc nhanh need chưa uống được (lời của App.Pot cũ): trọng thương, đã đầy, hết thuốc, giãn cách khi PK, thuốc cùng dòng đang có tác dụng</summary>
        string QuickWhy(string need)
        {
            if (Dead) return "Đang trọng thương.";
            var p = Player; bool hp = need == "hp";
            if (hp ? p.Hp >= p.St.HpMax : p.Mp >= p.St.MpMax) return hp ? "Sinh lực đang đầy." : "Nội lực đang đầy.";
            var (pk, pt) = PotNext(need); if (pk != null) return PotWhy(pk, pt);
            if (Chars.PotQuick(C, need) <= 0) return "Hết thuốc " + (hp ? "sinh lực" : "nội lực") + ". Mua ở chỗ Dược sư trong trấn.";
            foreach (var k in new[] { need, "hm" })
                if (PotPk && PotCdLeft(k) > 0 && Chars.PotTotal(C, k) > 0) return Economy.POT_KIND_NAME[k] + " đang giãn cách khi PK, chờ " + Js.Grp(System.Math.Ceiling(PotCdLeft(k))) + " giây.";
            return "Thuốc đang có tác dụng, chờ hết rồi uống tiếp.";
        }
    }
}
