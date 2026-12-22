// Thú cưỡi theo JX2: ô thú cưỡi, lên ngựa, xuống ngựa, đổi ngựa, mua ngựa ở thương nhân, ngựa thưởng theo phái, luật chiêu theo
// SkillDef.Horse (1 chỉ đánh khi đi bộ, 2 chỉ đánh khi đang cưỡi). Dữ liệu ngựa ở Data/Mounts.cs, số cân bằng ở Data/MountRules.cs.
// Lên, xuống ngựa tức thì (không có động tác lên ngựa), nên luật chiêu tự lên, xuống ngựa ngay trong lệnh ra đòn mà không mất lệnh.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Danh sách ngựa đã có, sửa cho đủ hình dạng (save thiếu trường)</summary>
        List<string> MountList => C.Mounts ?? (C.Mounts = new List<string>());
        /// <summary>Đã có con ngựa này chưa</summary>
        public bool HasMount(string id) => id != null && MountList.Contains(id);
        /// <summary>Ngựa ở ô thú cưỡi (đã có); ô trống thì null</summary>
        public MountDef CurMount => HasMount(C.Mount) ? Mounts.Get(C.Mount) : null;
        /// <summary>Vì sao chưa cưỡi được con này (chưa có, sai phái, thiếu cấp); null là cưỡi được</summary>
        public string MountWhy(string id) => !HasMount(id) ? "Chưa có thú cưỡi này." : Mounts.UseWhy(Mounts.Get(id), C.Sect, C.Lvl);
        /// <summary>Đang cưỡi: cờ trong save bật và con ở ô vẫn cưỡi được (trùng sinh về cấp thấp thì ngựa cấp cao thôi cưỡi)</summary>
        public bool Riding => C.Riding && RideMount() != null;
        /// <summary>Có con nào cưỡi được không (con ở ô, hoặc con tốt nhất trong số đã có)</summary>
        public bool CanRide => RideMount() != null || BestMount() != null;
        /// <summary>Tốc chạy thêm của con đang cưỡi (phần nhân thêm); không cưỡi thì 0</summary>
        public double RideSpeed => C.Riding ? Mounts.SpeedOf(RideMount()) : 0;

        /// <summary>Con ở ô thú cưỡi nếu cưỡi được, không thì null</summary>
        MountDef RideMount() { var d = CurMount; return d != null && Mounts.UseWhy(d, C.Sect, C.Lvl) == null ? d : null; }
        /// <summary>Con tốt nhất cưỡi được trong số đã có (bậc cao, rồi cấp yêu cầu cao); không có thì null</summary>
        MountDef BestMount()
        {
            MountDef best = null; var l = MountList;
            for (int i = 0; i < l.Count; i++) { var d = Mounts.Get(l[i]); if (d != null && Mounts.UseWhy(d, C.Sect, C.Lvl) == null && Mounts.Better(d, best)) best = d; }
            return best;
        }

        /// <summary>Lên ngựa: con ở ô không cưỡi được thì đổi sang con tốt nhất đã có. Trả false khi không có con nào hoặc đang trọng thương</summary>
        public bool MountUp()
        {
            if (Dead || Riding) return false;
            var d = RideMount() ?? BestMount(); if (d == null) return false;
            C.Mount = d.Id; C.Riding = true; Rev++; return true;
        }
        /// <summary>Xuống ngựa</summary>
        public bool Dismount()
        {
            if (!C.Riding) return false;
            C.Riding = false; Rev++; return true;
        }
        /// <summary>Đang cưỡi thì xuống, đang đi bộ thì lên (nút ở ô thú cưỡi)</summary>
        public bool ToggleRide() => Riding ? Dismount() : MountUp();
        /// <summary>Đặt con ngựa đã có vào ô thú cưỡi (đổi ngựa); đang cưỡi thì cưỡi luôn con mới. Con chưa cưỡi được thì không đổi</summary>
        public bool UseMount(string id)
        {
            if (Dead || id == C.Mount || MountWhy(id) != null) return false;
            C.Mount = id; Rev++; return true;
        }

        /// <summary>Thêm một con vào danh sách; ô trống, hoặc con ở ô kém hơn mà con mới cưỡi được (ngựa thưởng) thì đặt con mới vào ô</summary>
        void GainMount(string id, bool upgrade)
        {
            var d = Mounts.Get(id); if (d == null || HasMount(id)) return;
            MountList.Add(id);
            var cur = RideMount();
            if (CurMount == null || (upgrade && Mounts.UseWhy(d, C.Sect, C.Lvl) == null && Mounts.Better(d, cur))) C.Mount = id;
            Rev++;
        }

        /// <summary>
        /// Ngựa thưởng của phái (Mounts.LadderOf, tạm): mỗi con đủ cấp mà chưa có thì nhận và đặt vào ô nếu tốt hơn con đang dùng. Con ở
        /// ô không còn cưỡi được (trùng sinh) thì đổi sang con tốt nhất. Gọi lúc bái sư, lên cấp, trùng sinh và lúc dựng Game (save cũ).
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
            if (RideMount() == null) { var b = BestMount(); if (b != null && b.Id != C.Mount) { C.Mount = b.Id; Rev++; } }
        }

        /// <summary>Bộ chiêu đang dùng có chiêu chỉ đánh khi cưỡi (Dương Gia): auto giữ trên ngựa</summary>
        public bool HorseSkills { get { foreach (var s in MySkills) if (s.Horse == 2) return true; return false; } }

        /// <summary>
        /// Luật chiêu theo ngựa, gọi ngay trước khi ra đòn (đòn đã qua mọi điều kiện): chiêu chỉ đánh khi cưỡi mà đang đi bộ thì tự lên
        /// ngựa; chiêu chỉ đánh khi đi bộ mà đang cưỡi thì tự xuống ngựa. Đòn thường không ràng buộc (dữ liệu JX2 không đặt Horse)
        /// </summary>
        void HorseFor(SkillDef sd)
        {
            if (sd.Horse == 2 && !Riding) MountUp();
            else if (sd.Horse == 1 && C.Riding) Dismount();
        }
    }
}
