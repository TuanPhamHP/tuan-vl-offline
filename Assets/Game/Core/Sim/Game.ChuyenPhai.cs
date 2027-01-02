// Chuyển môn phái bằng Tu Luyện Châu (Data/ChuyenPhai.cs, docs/thiet-ke/chuyen-phai.md; chủ dự án chốt 02/01/2027): đổi món ở Sứ giả môn phái,
// dùng trong Túi đồ để sang phái hay nhánh khác theo hệ Phụ Tu của server KSG
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Câu nhật ký của lần đổi, chuyển phái gần nhất (hội thoại Sứ giả, thẻ Tu Luyện Châu đọc)</summary>
        public string CpLastText { get; private set; }

        /* ---------- Đổi Tu Luyện Châu ở Sứ giả môn phái ---------- */
        /// <summary>Vì sao chưa đổi được Tu Luyện Châu; null là được: đứng gần Sứ giả môn phái, đủ vật đổi (ChuyenPhai.COST), hành trang còn chỗ khi chưa có món</summary>
        public string CpBuyWhy()
        {
            if (!Near("sect")) return "Phải đứng gần Sứ giả môn phái.";
            foreach (var (id, n) in ChuyenPhai.COST)
                if (GoodsAll(id) < n) return $"Cần {Js.Grp(n)} {ItemLooks.Goods(id).Name}, đang có {Js.Grp(GoodsAll(id))}.";
            if (GoodsAll(ChuyenPhai.TLC) < 1 && Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Đổi một Tu Luyện Châu: trừ vật đổi (khóa trước), nhận một món khóa</summary>
        public bool CpBuy()
        {
            var why = CpBuyWhy(); if (why != null) { Log(why, "bad"); return false; }
            foreach (var (id, n) in ChuyenPhai.COST) TakeGoods(id, n);
            var k = Shops.MatKey(ChuyenPhai.TLC, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            CpLastText = $"Đã đổi 1 {ItemLooks.Goods(ChuyenPhai.TLC).Name}. Dùng trong Túi đồ để chuyển môn phái."; Log(CpLastText, "good");
            Rev++; return true;
        }

        /* ---------- Chuyển phái ---------- */
        /// <summary>Các phái, nhánh chuyển sang được: phái bái sư được và còn mở (Skills.OPEN) đúng giới tính, mọi nhánh còn mở trừ nhánh đang theo</summary>
        public List<(string Sect, string Branch)> CpTargets()
        {
            var r = new List<(string, string)>(); var c = C;
            foreach (var s in Skills.OPEN)
            {
                var sd = Skills.SECTS[s]; if (sd == null || (!string.IsNullOrEmpty(sd.Gender) && sd.Gender != c.Gender)) continue;
                var bs = Skills.OpenBranchesOf(s);
                if (bs.Count == 0) { if (s != c.Sect) r.Add((s, "")); continue; }
                foreach (var b in bs) if (s != c.Sect || b.Id != c.Branch) r.Add((s, b.Id));
            }
            return r;
        }
        /// <summary>Số trang bị sẽ cởi về hành trang khi chuyển phái: mọi ô đang mặc trừ ngoại trang (chỉ đổi hình, không theo phái)</summary>
        int CpWornCount() { int n = 0; foreach (var kv in C.Equip) if (kv.Value != null && !ThoiTrang.Is(kv.Value)) n++; return n; }
        /// <summary>
        /// Vì sao chưa chuyển được sang phái sect, nhánh branch; null là được: có Tu Luyện Châu, đã trùng sinh ít nhất ChuyenPhai.REBIRTH_MIN lần,
        /// đã nhập môn, không thử võ công, không trọng thương, không trong phó bản, chiến trường hay trạng thái chiến đấu (phutu_ChangeFactionRoute),
        /// phái, nhánh nằm trong CpTargets, hành trang đủ chỗ cho mọi trang bị đang mặc
        /// </summary>
        public string CpWhy(string sect, string branch)
        {
            var c = C;
            if (GoodsAll(ChuyenPhai.TLC) < 1) return $"Cần {ItemLooks.Goods(ChuyenPhai.TLC).Name} (đổi ở Sứ giả môn phái).";
            if (c.Rebirth < ChuyenPhai.REBIRTH_MIN) return $"Phải trùng sinh ít nhất {Js.Grp(ChuyenPhai.REBIRTH_MIN)} lần mới chuyển môn phái được.";
            if (c.Sect == "tanthu") return "Chưa nhập môn, hãy bái sư ở Sứ giả môn phái.";
            if (Testing != null) return "Đang thử võ công.";
            if (Dead) return "Đang trọng thương.";
            if (Dungeon != null || Bf != null) return "Không chuyển môn phái được trong phó bản, chiến trường.";
            if (CombatT <= Jx2Combat.STAMINA_FIGHT_T) return "Đang trong trạng thái chiến đấu, không chuyển môn phái được.";
            branch ??= "";
            if (!CpTargets().Exists(x => x.Sect == sect && x.Branch == branch)) return "Không chuyển sang phái, nhánh này được.";
            int n = CpWornCount(), free = Chars.BagFree(c);
            if (free < n) return $"Hành trang cần {Js.Grp(n)} ô trống để cất trang bị đang mặc (đang trống {Js.Grp(free)}).";
            return null;
        }
        /// <summary>
        /// Chuyển sang phái sect, nhánh branch bằng một Tu Luyện Châu (khóa trước): cởi mọi trang bị trừ ngoại trang về hành trang, cất mật tịch
        /// của hệ phái khác, lưu cấp chiêu trấn phái rồi xóa võ công phái cũ, đổi phái, học sẵn võ công phái mới tới cấp cao nhất đủ điều kiện (không
        /// tốn kinh nghiệm, tiền), lấy lại cấp trấn phái đã lưu, tẩy tiềm năng. Điểm sư môn, danh vọng giữ nguyên như server
        /// </summary>
        public bool CpChange(string sect, string branch)
        {
            var why = CpWhy(sect, branch); if (why != null) { Log(why, "bad"); return false; }
            var c = C; branch ??= ""; string oldSect = c.Sect;
            TakeGoods(ChuyenPhai.TLC, 1); StopMeditate(null);
            // Trang bị về hành trang (phutu_CheckItem bắt tháo vũ khí và đồ khác hệ phái; chủ dự án: cởi hết)
            var slots = new List<string>(); foreach (var kv in c.Equip) if (kv.Value != null && !ThoiTrang.Is(kv.Value)) slots.Add(kv.Key);
            foreach (var s in slots) { var it = c.Equip[s]; c.Equip.Delete(s); c.Bag.Add(it); }
            // Võ công phái cũ: lưu cấp chiêu trấn phái (phutu_SaveSuperSkill) rồi xóa (phutu_RemoveSkills); chiêu mật tịch theo cuốn đang mang
            var drop = new List<string>();
            foreach (var k in c.Skills.Keys())
            {
                var sd = Skills.SKILL[k]; if (sd == null || sd.Km || sd.Book || sd.Sect != oldSect) continue;
                if (Tr(sd.Sk) && c.Skills[k] > 0) c.Mats[ChuyenPhai.K_TRAN + k] = c.Skills[k];
                drop.Add(k);
            }
            foreach (var k in drop) c.Skills.Delete(k);
            c.Sect = sect; c.Branch = branch;
            // Mật tịch, sách trấn phái của hệ phái khác về hành trang (ô Mật tịch, ô phụ)
            if (BookWhy(BookWorn) != null) c.BookOn = 0;
            if (c.BookPhu > 0 && BookWhy(BookById(c.BookPhu)) != null) c.BookPhu = 0;
            var oldHb = c.Hotbar; c.Hotbar = Chars.NewHotbar(); KeepBarItems(oldHb);
            int lv = CpLearnAll(); LearnGather(); ResetQi(); Cds = new JsMap<double>();
            // Tẩy tiềm năng (phutu_ResetAllPoints)
            c.Attr = Chars.EmptyAttr(); Chars.SetGoc1(c); c.AttrPts = PotTotal();
            GrantMounts(true); if (Mounts.LadderOf(sect) != null) RideNow();
            Player.Look = Chars.LookOf(c); Order = null; Queued = null; Refresh(); BarFill();
            Player.Hp = Math.Min(Player.Hp, Player.St.HpMax); Player.Mp = Math.Min(Player.Mp, Player.St.MpMax);
            var bn = Skills.Branch(sect, branch)?.Name;
            CpLastText = $"Đã chuyển sang {Skills.SECTS[sect].Name}" + (bn != null ? $", nhánh {bn}" : "") + $". Võ công phái mới học sẵn {Js.Grp(lv)} cấp, tiềm năng đã tẩy, trang bị cất vào hành trang.";
            Emit(new SectEvent { Id = sect }); Log(CpLastText, "good");
            Rev++; return true;
        }
        /// <summary>
        /// Học sẵn mọi chiêu của phái, nhánh đang theo tới cấp cao nhất đủ điều kiện (LearnWhy trừ kinh nghiệm, tiền: cấp nhân vật, danh vọng, chiêu
        /// cần trước; chiêu trấn phái dừng ở cấp luyện bằng số lần tung như học thường), như phutu_LearnSkills; lặp tới khi không lên thêm vì chiêu cần
        /// trước có thể đứng sau. Không tặng sát khí của lần học đầu chiêu trấn phái. Cấp trấn phái đã lưu (ChuyenPhai.K_TRAN) cao hơn thì lấy lại.
        /// Trả tổng số cấp đã học
        /// </summary>
        int CpLearnAll()
        {
            var c = C; var list = Skills.Of(c.Sect, c.Branch); int total = 0; bool more = true;
            for (int pass = 0; more && pass < 20; pass++)
            {
                more = false;
                foreach (var sd in list)
                {
                    if (!Skills.IsNew(sd)) continue;
                    while (true)
                    {
                        string w = LearnWhy(sd.Id); if (w != null && w != "xp" && w != "money") break;
                        c.Skills[sd.Id] = c.Skills[sd.Id] + 1; total++; more = true;
                    }
                }
            }
            foreach (var sd in list)
            {
                if (!Tr(sd.Sk)) continue;
                double saved = c.Mats[ChuyenPhai.K_TRAN + sd.Id];
                if (saved > c.Skills[sd.Id]) { total += (int)(saved - c.Skills[sd.Id]); c.Skills[sd.Id] = saved; }
            }
            return total;
        }
    }
}
