// Hàng ô phím tắt vật phẩm (Data/OVatPham.cs, docs/thiet-ke/giao-dien/hud.md mục 8): gán, gỡ, đổi chỗ, dùng món từ ô. Dùng món đi qua đúng lệnh
// công khai như nút ở Túi đồ: bình thuốc qua UsePot(k, cấp) với luật uống và giãn cách khi PK (Game.Pots.cs), thuốc nhanh qua UsePot(nhu cầu)
// như hai nút thuốc cũ, túi mở ra món qua OpenPouch, món hàng qua UseGoodsN. Lưu ở c.ItemBar (save bản 30). Auto không dùng các lệnh này.
// Trang bị (khóa "tb:<id>", save bản 33, chủ dự án chốt 29/12/2026): bấm ô là mặc qua Equip nếu món đang trong hành trang (tự thay món ở ô
// trang bị tương ứng), tháo qua Unequip nếu đang mặc; thú cưỡi ("ngua:<id>"): con đang ở ô thú cưỡi thì lên, xuống ngựa, con khác thì đổi.
// Chiêu ("chieu:<id>", chủ dự án chốt 31/12/2026, chỉ hàng ô bản máy tính): gán được chiêu chủ động đã học (Slottable, trừ đòn thường); ra chiêu
// cần chọn mục tiêu nên UI gọi App.UseSkillId như nút Dùng của bảng Võ công, ObKeyUse không tự ra chiêu.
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
            if (OVatPham.IsEquip(key, out var id)) return ObFind(id, out _) != null ? 1 : 0;
            if (OVatPham.IsHorse(key, out var h)) return HasMount(h) ? 1 : 0;
            // Chiêu: 1 khi còn dùng được (đã học, đúng hệ phái đang theo), 0 thì ô mờ mà vẫn giữ gán
            if (OVatPham.IsSkill(key, out var sk)) return Slottable(sk) ? 1 : 0;
            return string.IsNullOrEmpty(key) ? 0 : GoodsHave(key, false) + GoodsHave(key, true);
        }

        /// <summary>Món trang bị có id món là id: đang mặc (slot là ô trang bị) hay trong hành trang (slot null); không còn thì null</summary>
        public Item ObFind(double id, out string slot)
        {
            slot = null; var c = C;
            if (c.Equip != null) foreach (var kv in c.Equip) if (kv.Value != null && kv.Value.Id == id) { slot = kv.Key; return kv.Value; }
            if (c.Bag != null) foreach (var it in c.Bag) if (it != null && it.Id == id) return it;
            return null;
        }

        /// <summary>Món ở khóa key đang được mặc (trang bị đang ở ô trang bị) hay đang cưỡi (thú cưỡi ở ô thú cưỡi và đang cưỡi); để ô vẽ dấu đang mặc</summary>
        public bool ObWorn(string key)
        {
            if (OVatPham.IsEquip(key, out var id)) return ObFind(id, out var s) != null && s != null;
            if (OVatPham.IsHorse(key, out var h)) return C.Mount == h && Riding;
            return false;
        }

        /// <summary>Tên món của khóa để báo: trang bị theo tên món đang có (mất rồi thì "Trang bị đã mất"), các khóa khác theo OVatPham.Name</summary>
        public string ObName(string key)
        {
            if (OVatPham.IsEquip(key, out var id)) { var it = ObFind(id, out _); return it != null ? Items.ItemName(it) : "Trang bị đã mất"; }
            return OVatPham.Name(key);
        }

        /// <summary>
        /// Vì sao bấm ô trang bị id chưa được: món không còn; đang mặc mà hành trang đầy thì không tháo được; trong hành trang mà chưa mặc được
        /// thì lý do của Chars.EquipWhy (cấp, giới tính, hệ phái, loại vũ khí). Null là được
        /// </summary>
        public string ObWearWhy(double id)
        {
            var it = ObFind(id, out var slot);
            if (it == null) return "Món trang bị này không còn trong hành trang.";
            if (slot != null) return Chars.BagFull(C) ? "Hành trang đầy, không tháo " + Items.ItemName(it) + " được." : null;
            return Chars.EquipWhy(C, it);
        }

        /// <summary>
        /// Bấm ô trang bị: đang mặc thì tháo về hành trang (Unequip), đang trong hành trang thì mặc vào (Equip, món đang ở ô trang bị tương ứng về
        /// hành trang; trang sức hai ô theo luật của Túi đồ: ô trống trước, đầy cả hai thì thay món yếu hơn). Không được thì false (lý do ở ObWearWhy)
        /// </summary>
        public bool ObWear(double id)
        {
            if (ObWearWhy(id) != null) return false;
            var it = ObFind(id, out var slot);
            if (slot != null) { Unequip(slot); Rev++; return C.Equip[slot] != it; }
            Equip(it); Rev++; return C.Bag.IndexOf(it) < 0;
        }

        /// <summary>Vì sao bấm ô thú cưỡi id chưa được: chưa có con đó; con đang ở ô thú cưỡi thì lý do lên, xuống ngựa; con khác thì lý do đổi ngựa</summary>
        public string ObHorseWhy(string id)
        {
            if (!HasMount(id)) return "Không còn thú cưỡi " + (Mounts.Get(id)?.Name ?? "này") + ".";
            if (C.Mount == id) return Mounting ? null : Riding ? DismountWhy() : MountUpWhy();
            if (Dead) return "Đang trọng thương.";
            return MountWhy(id);
        }

        /// <summary>Bấm ô thú cưỡi: con đang ở ô thú cưỡi thì lên, xuống ngựa (ToggleRide); con khác thì đặt vào ô thú cưỡi (UseMount, đang cưỡi thì cưỡi luôn con mới)</summary>
        public bool ObHorse(string id)
        {
            if (ObHorseWhy(id) != null) return false;
            return C.Mount == id ? ToggleRide() : UseMount(id);
        }

        /// <summary>Số món của ô i đang có (ô trống là 0)</summary>
        public double ObCount(int i) => ObHave(ObKey(i));

        /// <summary>Vì sao chưa gán được khóa key vào ô i; null là gán được</summary>
        public string ObSetWhy(int i, string key)
        {
            if (!ObIn(i)) return "Không có ô phím tắt này.";
            return ObBindWhy(key);
        }

        /// <summary>Vì sao khóa key chưa gán được vào ô (hàng ô vật phẩm hay ô bộ chiêu); null là gán được. Trang bị, thú cưỡi phải đang có lúc gán</summary>
        public string ObBindWhy(string key)
        {
            if (!OVatPham.Bindable(key)) return (OVatPham.Name(key) ?? "Món này") + " không gán vào ô phím tắt được, chỉ gán món dùng được bằng nút Dùng hay Uống, trang bị, thú cưỡi hay chiêu.";
            if (OVatPham.IsSkill(key, out var sk))
            {
                var d = Skills.SKILL[sk];
                if (d.Kind == "passive") return d.Name + " là tâm pháp, học rồi thì tự có tác dụng, không gán vào ô phím tắt.";
                if (sk == BasicId) return d.Name + " là đòn thường, đã ở ô chuột trái.";
                if (!Slottable(sk)) return "Chưa học " + d.Name + ", hay chiêu không thuộc hệ phái đang theo.";
            }
            if (OVatPham.IsEquip(key, out var id) && ObFind(id, out _) == null) return "Không tìm thấy món trang bị này trong hành trang.";
            if (OVatPham.IsHorse(key, out var h) && !HasMount(h)) return "Chưa có thú cưỡi " + Mounts.Get(h).Name + ".";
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
            if (key == "") return "Ô phím tắt " + (ObIn(i) ? OVatPham.KEYS[i] : "") + " còn trống: kéo món dùng được từ Túi đồ hay chiêu từ bảng Võ công thả vào ô.";
            return ObKeyUseWhy(key);
        }

        /// <summary>Vì sao chưa dùng được món của khóa key (ô hàng vật phẩm hay ô bộ chiêu); null là dùng được</summary>
        public string ObKeyUseWhy(string key)
        {
            if (OVatPham.IsQuick(key, out var need)) return QuickWhy(need);
            if (OVatPham.IsEquip(key, out var id)) return ObWearWhy(id);
            if (OVatPham.IsHorse(key, out var h)) return ObHorseWhy(h);
            if (OVatPham.IsSkill(key, out var sk)) return Slottable(sk) ? null : "Chưa học " + Skills.SKILL[sk].Name + ", hay chiêu không thuộc hệ phái đang theo.";
            if (!OVatPham.Bindable(key)) return (OVatPham.Name(key) ?? "Món này") + " không dùng từ ô phím tắt được.";
            if (ObHave(key) < 1) return "Không còn " + OVatPham.Name(key) + " trong hành trang.";
            if (OVatPham.IsPot(key, out var k, out var t)) return PotWhy(k, t);
            if (Pouches.IsPouch(key)) return OpenPouchWhy(key);
            return UseGoodsWhy(key);
        }

        /// <summary>Dùng một món ở ô i (bấm ô hay bấm phím của ô); hết món thì ô vẫn giữ gán. Không dùng được thì false (lý do ở ObUseWhy)</summary>
        public bool ObUse(int i) => ObKeyUse(ObKey(i));

        /// <summary>Dùng món của khóa key (bấm ô hàng vật phẩm hay ô bộ chiêu): thuốc, món hàng dùng một món; trang bị mặc, tháo; thú cưỡi đổi, lên xuống ngựa</summary>
        public bool ObKeyUse(string key)
        {
            // Thuốc nhanh: đúng lệnh của nút thuốc cũ (tự chọn bình, hết bình nội lực thì Hồi Khí Đan của Thế Lực)
            if (OVatPham.IsQuick(key, out var need)) return UsePot(need);
            if (OVatPham.IsEquip(key, out var id)) return ObWear(id);
            if (OVatPham.IsHorse(key, out var h)) return ObHorse(h);
            // Chiêu ra qua App.UseSkillId (chọn mục tiêu, báo lý do không ra được), không qua đây
            if (OVatPham.IsSkill(key, out _)) return false;
            if (ObKeyUseWhy(key) != null) return false;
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
