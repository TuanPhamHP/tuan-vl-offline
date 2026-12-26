// Thú cưỡi theo JX2 server (docs/thiet-ke/thu-cuoi.md): ô thú cưỡi, lên ngựa (9000/(100 + tốc lên ngựa) khung, có thanh tiến độ, xuống
// tức thì), đổi ngựa, ngựa phái tặng lúc bái sư, luật chiêu theo SkillDef.Horse (1 không thi triển khi cưỡi, 2 chỉ thi triển trên chiến mã
// Dương Môn) và ngự kiếm (không ra chiêu khi cưỡi): sai trạng thái thì từ chối kèm chuỗi của engine, không tự lên, xuống ngựa.
// Dữ liệu ngựa ở Data/Mounts.cs, luật ở Data/MountRules.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Danh sách ngựa đã có, sửa cho đủ hình dạng (save thiếu trường)</summary>
        public List<string> MountList => C.Mounts ?? (C.Mounts = new List<string>());
        /// <summary>Đã có con ngựa này chưa</summary>
        public bool HasMount(string id) => id != null && MountList.Contains(id);
        /// <summary>Ngựa ở ô thú cưỡi (đã có); ô trống thì null</summary>
        public MountDef CurMount => HasMount(C.Mount) ? Mounts.Get(C.Mount) : null;
        /// <summary>Vì sao chưa cưỡi được con này (chưa có, sai phái, thiếu cấp, điều kiện mặc); null là cưỡi được</summary>
        public string MountWhy(string id) => !HasMount(id) ? "Chưa có thú cưỡi này." : Mounts.UseWhy(Mounts.Get(id), C);
        /// <summary>Đang cưỡi: cờ trong save bật và con ở ô vẫn cưỡi được (trùng sinh về cấp thấp thì ngựa cấp cao thôi cưỡi)</summary>
        public bool Riding => C.Riding && RideMount() != null;
        /// <summary>Có con nào cưỡi được không (con ở ô, hoặc con tốt nhất trong số đã có)</summary>
        public bool CanRide => RideMount() != null || BestMount() != null;
        /// <summary>Tốc chạy cộng thêm của con đang cưỡi (phần, cộng vào phần trăm tốc chạy ngoài trần, Chars.CalcStats); đi bộ thì 0</summary>
        public double RideSpeed => Riding ? RideMount().SpeedP + MountExtraSpeed(C.Mount) : 0;
        /// <summary>Con đang cưỡi là ngự kiếm (script yujian.lua): không ra chiêu, không đánh thường, không khinh công</summary>
        public bool RideNoSkill => Riding && RideMount().NoSkill;

        /// <summary>Con ở ô thú cưỡi nếu cưỡi được, không thì null</summary>
        MountDef RideMount() { var d = CurMount; return d != null && Mounts.UseWhy(d, C) == null ? d : null; }
        /// <summary>Con tốt nhất cưỡi được trong số đã có (tốc chạy, rồi bậc); không có thì null</summary>
        MountDef BestMount()
        {
            MountDef best = null; var l = MountList;
            for (int i = 0; i < l.Count; i++) { var d = Mounts.Get(l[i]); if (d != null && Mounts.UseWhy(d, C) == null && Mounts.Better(d, best)) best = d; }
            return best;
        }
        /// <summary>Con chiến mã Dương Môn tốt nhất cưỡi được (chiêu Horse 2 đòi loại này); không có thì null</summary>
        MountDef BestWar()
        {
            MountDef best = null; var l = MountList;
            for (int i = 0; i < l.Count; i++) { var d = Mounts.Get(l[i]); if (d != null && d.War && Mounts.UseWhy(d, C) == null && Mounts.Better(d, best)) best = d; }
            return best;
        }

        /* ---------- Lên ngựa có thời gian (hàm 0x5bade0 của SO2GameSvrD) ---------- */

        /// <summary>Giây còn lại và tổng giây của lượt lên ngựa đang chạy; MountLeft ≤ 0 là không lên ngựa. Thanh tiến độ "Thú cưỡi" đọc hai số này</summary>
        public double MountLeft { get; private set; }
        public double MountTotal { get; private set; }
        /// <summary>Đang lên ngựa (đứng yên chờ thanh tiến độ)</summary>
        public bool Mounting => MountLeft > 0;
        /// <summary>
        /// Tốc lên ngựa cộng thêm (state_mounting_speed_add): tâm pháp Dương Gia 720, 733 và yếu quyết đang khảm (322 Ngự-Dương Gia Ngự Mã
        /// Thuật, Game.Jue.cs) và huyệt Thần Quyết của Kinh mạch (100 tới 200); Kim Xà chưa có
        /// </summary>
        public double MountSpeedAdd()
        {
            double v = jueMount + KinhMach.SumOf(C, KinhMach.M_MOUNT);
            foreach (var id in MountRules.MOUNT_SPEED_SKILLS)
            {
                double lv = C.Skills[id]; var sd = Skills.SKILL[id]; if (!(lv > 0) || sd == null || !Skills.InUse(sd, C.Sect, C.Branch)) continue;
                v += MountRules.MountSpeedAt(sd, lv);
            }
            return v;
        }
        /// <summary>Giây lên ngựa: 9000 / (100 + tốc lên ngựa) khung (tối thiểu 1) ở 18 khung mỗi giây; không cộng thêm là 5 giây</summary>
        public double MountTime() => Math.Max(1, Math.Floor(MountRules.MOUNT_FRAMES / (100 + Math.Max(0, MountSpeedAdd())))) / Jx2Combat.FPS;

        /// <summary>
        /// Vì sao chưa lên ngựa được; null là được. Đang tọa thiền, đang ra đòn, khinh công, bị khống chế, thể lực dưới MountRules.TIRED thể
        /// lực tối đa (chuỗi engine LOC_MSG_CANT_SWITCH_HORSE), ngựa hết độ bền (LOC_MSG_HORSE_IS_TOO_TIRED) thì không lên
        /// </summary>
        public string MountUpWhy()
        {
            if (Dead) return "Đang trọng thương.";
            if (Riding) return "Đang cưỡi ngựa.";
            var d = RideMount() ?? BestMount();
            if (d == null) return CurMount != null ? MountWhy(C.Mount) : "Chưa có thú cưỡi.";
            if (Meditating) return "Không thể lên ngựa khi đang tọa thiền!";
            var p = Player; if (p.State == "cast" || p.State == "leap" || Channel != null || Playing != null || Dancing != null) return "Đang bận, chưa lên ngựa được.";
            if (Controlled(p)) return "Đang bị khống chế, chưa lên ngựa được.";
            if (StaminaNow < StaminaMax * MountRules.TIRED) return "Bạn đã quá mệt, không thể lên xuống ngựa!";
            if (MountTired(d.Id)) return "Ngựa bạn quá mệt rồi, cần phải nghỉ ngơi mới có thể đi tiếp!";
            return null;
        }
        /// <summary>Bị khống chế (choáng, ngủ, loạn, tê liệt: Buff.Stun trừ thọ thương; định thân Buff.Root): hủy lượt lên ngựa</summary>
        bool Controlled(Actor a)
        {
            foreach (var b in a.Buffs) if ((b.Stun == true && b.Id != HURT_ID) || b.Root == true) return true;
            return false;
        }

        /// <summary>
        /// Lên ngựa: con ở ô không cưỡi được thì đổi sang con tốt nhất đã có; đứng yên MountTime() giây (thanh tiến độ), xong mới cưỡi. Bỏ lệnh
        /// đánh, đường đi, chiêu xếp hàng. Trả false khi không lên được (MountUpWhy) hoặc đang lên rồi
        /// </summary>
        public bool MountUp()
        {
            if (Mounting || MountUpWhy() != null) return false;
            var d = RideMount() ?? BestMount();
            if (d.Id != C.Mount) { C.Mount = d.Id; Rev++; }
            var p = Player; p.Path = new List<Pt>(); Order = null; Queued = null; NpcGoal = null; trapGo = null; Gathering = false; leapQ = null;
            MountTotal = MountLeft = MountTime(); Rev++;
            return true;
        }
        /// <summary>Thôi lượt lên ngựa đang chạy (di chuyển, ra chiêu, khinh công, bị khống chế, bấm lại nút)</summary>
        public void StopMount() { if (MountLeft <= 0) return; MountLeft = 0; MountTotal = 0; Rev++; }
        /// <summary>Mỗi nhịp khi đang lên ngựa: hủy nếu di chuyển, ra chiêu, bị khống chế, chết; hết giờ thì cưỡi</summary>
        void MountTick(double dt)
        {
            if (MountLeft <= 0) return;
            var p = Player;
            if (Dead || p.Path.Count > 0 || p.State == "cast" || p.State == "leap" || Order != null || Channel != null || Meditating || Controlled(p) || RideMount() == null)
            { StopMount(); return; }
            MountLeft -= dt;
            if (MountLeft > 1e-9) return;
            MountLeft = 0; MountTotal = 0; C.Riding = true; Refresh();
        }
        /// <summary>Lên ngựa ngay, không chờ (thử võ công, bái sư Dương Gia: server phát ngựa vào ô, người chơi chưa đứng chờ thanh tiến độ)</summary>
        void RideNow()
        {
            var d = RideMount() ?? BestMount(); if (d == null || Dead) return;
            C.Mount = d.Id; MountLeft = 0; MountTotal = 0; C.Riding = true; Refresh();
        }

        /// <summary>Vì sao chưa xuống ngựa được; null là được (thể lực dưới MountRules.TIRED thể lực tối đa thì không xuống, chuỗi engine)</summary>
        public string DismountWhy()
        {
            if (!C.Riding) return "Đang đi bộ.";
            if (Dead) return null;
            if (StaminaNow < StaminaMax * MountRules.TIRED) return "Bạn đã quá mệt, phải nghỉ ngơi mới có thể xuống ngựa được!";
            return null;
        }
        /// <summary>Xuống ngựa (tức thì)</summary>
        public bool Dismount()
        {
            if (DismountWhy() != null) return false;
            C.Riding = false; Refresh(); return true;
        }
        /// <summary>Xuống ngựa không xét thể lực (ngựa hết độ bền, hết hạn, thử võ công)</summary>
        void ForceDismount() { StopMount(); if (!C.Riding) return; C.Riding = false; Refresh(); }
        /// <summary>Đang cưỡi thì xuống, đang lên ngựa thì thôi, đang đi bộ thì bắt đầu lên (nút ở ô thú cưỡi, phím tắt)</summary>
        public bool ToggleRide()
        {
            if (Mounting) { StopMount(); return true; }
            return Riding ? Dismount() : MountUp();
        }
        /// <summary>Đặt con ngựa đã có vào ô thú cưỡi (đổi ngựa); đang cưỡi thì cưỡi luôn con mới. Con chưa cưỡi được thì không đổi</summary>
        public bool UseMount(string id)
        {
            if (Dead || id == C.Mount || MountWhy(id) != null) return false;
            StopMount(); C.Mount = id; if (C.Riding) Refresh(); else Rev++; return true;
        }

        /// <summary>Thêm một con vào danh sách; ô trống, hoặc con ở ô kém hơn mà con mới cưỡi được (ngựa thưởng) thì đặt con mới vào ô</summary>
        void GainMount(string id, bool upgrade)
        {
            var d = Mounts.Get(id); if (d == null || HasMount(id)) return;
            MountList.Add(id);
            var cur = RideMount();
            if (CurMount == null || (upgrade && Mounts.UseWhy(d, C) == null && Mounts.Better(d, cur))) { C.Mount = id; if (C.Riding) { Refresh(); return; } }
            Rev++;
        }

        /// <summary>
        /// Ngựa phái tặng lúc bái sư (Mounts.LadderOf: Dương Gia nhận Chiến mã sơ cấp như server): con đủ cấp mà chưa có thì nhận và đặt vào
        /// ô nếu tốt hơn con đang dùng. Con ở ô không còn cưỡi được (trùng sinh) thì đổi sang con tốt nhất. Gọi lúc bái sư, lên cấp, trùng
        /// sinh và lúc dựng Game (save cũ giữ cả ngựa đã nhận theo bảng tặng theo cấp cũ).
        /// </summary>
        void GrantMounts(bool log)
        {
            var lad = Mounts.LadderOf(C.Sect);
            if (lad != null)
                foreach (var id in lad)
                {
                    var d = Mounts.Get(id); if (d == null || HasMount(id) || C.Lvl < d.Lvl) continue;
                    GainMount(id, true);
                    if (log) Log("Nhận thú cưỡi " + d.Name + ". Mở bảng Nhân vật, chạm ô thú cưỡi để lên, xuống ngựa.", "good");
                }
            // Con ở ô không cưỡi được (hoặc ô trống mà đã có ngựa): đổi sang con tốt nhất cưỡi được
            if (RideMount() == null) { var b = BestMount(); if (b != null && b.Id != C.Mount) { C.Mount = b.Id; if (C.Riding) Refresh(); else Rev++; } }
        }

        /// <summary>Bộ chiêu đang dùng có chiêu chỉ đánh khi cưỡi (Dương Gia): auto giữ trên ngựa</summary>
        public bool HorseSkills { get { foreach (var s in MySkills) if (s.Horse == 2) return true; return false; } }
        /// <summary>Bộ chiêu chủ động đang dùng có chiêu không thi triển được khi cưỡi (Horse 1): auto xuống ngựa trước khi đánh</summary>
        public bool FootSkills { get { foreach (var s in MySkills) if (s.Horse == 1 && s.Kind != "passive" && C.Skills[s.Id] > 0) return true; return false; } }

        /// <summary>
        /// Luật chiêu theo ngựa (CanCast): 'ride' đang cưỡi ngự kiếm (không ra chiêu), 'foot' chiêu Horse 1 mà đang cưỡi, 'horse' chiêu Horse
        /// 2 mà đang đi bộ, 'warhorse' chiêu Horse 2 mà ngựa không phải chiến mã Dương Môn; null là được
        /// </summary>
        string HorseRule(SkillDef sd)
        {
            bool ride = Riding;
            if (ride && RideMount().NoSkill) return "ride";
            if (sd.Horse == 1 && ride) return "foot";
            if (sd.Horse == 2) { if (!ride) return "horse"; if (!RideMount().War) return "warhorse"; }
            return null;
        }
        /// <summary>Chữ báo của luật chiêu theo ngựa (chuỗi engine LOC_G_Skills_42, 43, LOC_G_SkillList_3)</summary>
        public static string HorseMsg(string why) => why == "foot" ? "Đang cưỡi ngựa không thể thi triển."
            : why == "horse" ? "Cần phải tấn công trên ngựa." : why == "warhorse" ? "Bạn cần phải cưỡi chiến mã đặc thù để sử dụng võ công này!"
            : why == "ride" ? "Thú cưỡi đặc biệt, khi cưỡi không thể dùng kỹ năng." : null;
    }
}
