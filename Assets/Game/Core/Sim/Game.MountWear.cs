// Thú cưỡi: hạn dùng, độ bền, cho ngựa ăn (docs/thiet-ke/thu-cuoi.md mục 3.3). Ngựa không thành món trong túi như server mà nằm trong danh
// sách Char.Mounts; bảng Char.MountInfo theo id giữ hạn (giờ thật theo c.Epoch), độ bền đang có và dòng script gắn thêm. Thiếu dòng là
// vĩnh viễn, đầy độ bền, không dòng thêm, nên save cũ không phải đổi SAVE_V. Mòn theo settings/item/abrade_rate.ini (Horse: bị đánh 160,
// di chuyển 200) quy về thang mòn đồ của game (MountRules.WEAR_*); RNG riêng horseRng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Dòng của con id trong Char.MountInfo; null là vĩnh viễn, đầy độ bền</summary>
        public MountTag MountTagOf(string id) => id != null && C.MountInfo != null ? C.MountInfo[id] : null;
        MountTag TagFor(string id)
        {
            if (C.MountInfo == null) C.MountInfo = new JsMap<MountTag>();
            var t = C.MountInfo[id]; if (t == null) C.MountInfo[id] = t = new MountTag();
            return t;
        }
        /// <summary>Giờ hết hạn (ms theo c.Epoch) của con id; null là vĩnh viễn</summary>
        public double? MountExpire(string id) => MountTagOf(id)?.Exp;
        /// <summary>Độ bền tối đa và đang có của con id</summary>
        public double MountDurMax(string id) => Mounts.Get(id)?.Dur ?? 0;
        public double MountDur(string id) { var t = MountTagOf(id); double mx = MountDurMax(id); return t?.Dur is double d ? Math.Max(0, Math.Min(mx, d)) : mx; }
        /// <summary>Ngựa quá mệt (độ bền ≤ 10% theo luật engine, MountRules.Tired): tự xuống ngựa, dòng ngựa thôi tác dụng, không lên được tới khi cho ăn</summary>
        public bool MountTired(string id) => MountRules.Tired(MountDur(id), MountDurMax(id));
        /// <summary>Phần tốc chạy của dòng script gắn thêm trên con id (Mã Bài 3,403: +100%)</summary>
        public double MountExtraSpeed(string id)
        {
            var l = MountTagOf(id)?.Lines; if (l == null) return 0;
            double v = 0; foreach (var s in l) v += Mounts.LineSpeed(s);
            return v;
        }

        /// <summary>
        /// Nhận con id có hạn sec giây (ngựa trùng sinh, Mã Bài 30 ngày; sec ≤ 0 là vĩnh viễn), kèm dòng script gắn thêm ("mã:cấp"). Đã có con
        /// đó vĩnh viễn thì thôi; đang có bản có hạn thì kéo hạn tới mốc xa hơn [Đ]. API công khai cho Chuồng ngựa (agent Thời trang) phát lại
        /// </summary>
        public bool GainMountTimed(string id, double sec, IList<string> lines = null)
        {
            var d = Mounts.Get(id); if (d == null) return false;
            bool had = HasMount(id);
            if (had && MountExpire(id) == null) return false;
            if (!had) GainMount(id, false);
            if (sec > 0)
            {
                var t = TagFor(id); double at = C.Epoch + sec * 1000;
                t.Exp = t.Exp is double old ? Math.Max(old, at) : at;
            }
            if (lines != null && lines.Count > 0) { var t = TagFor(id); t.Lines = new List<string>(lines); }
            if (C.Riding && C.Mount == id) Refresh(); else Rev++;
            return true;
        }

        /// <summary>Phí cho ngựa ăn đầy độ bền con id (MountDef.Feed nhân phần độ bền đã mất, làm tròn); 0 là ngựa còn khỏe</summary>
        public double FeedCost(string id)
        {
            var d = Mounts.Get(id); if (d == null || !HasMount(id)) return 0;
            double mx = MountDurMax(id), cur = MountDur(id); if (!(mx > 0) || cur >= mx) return 0;
            return Math.Max(1, Js.Round(d.Feed * (mx - cur) / mx));
        }
        /// <summary>Cho ngựa ăn ở Thợ rèn (server: Biện Kinh mã phán FeedHorse, bản VN đã tắt NPC này [Đ]): trả tiền, đầy độ bền</summary>
        public bool FeedMount(string id)
        {
            double k = FeedCost(id); if (!Near("smith") || !(k > 0) || C.Money < k) return false;
            C.Money -= k; var t = TagFor(id); t.Dur = null; CleanTag(id);
            Log("Cho " + Mounts.Get(id).Name + " ăn cỏ loại tốt, hết " + Economy.Money(k) + ".", "info"); Rev++; return true;
        }
        /// <summary>Cho mọi con đã mệt ăn (gọi cùng lượt Sửa đồ ở Thợ rèn); trả số con</summary>
        public double FeedAll() { double n = 0; foreach (var id in MountList.ToArray()) if (FeedCost(id) > 0 && FeedMount(id)) n++; return n; }

        /// <summary>Bỏ dòng MountInfo không còn gì (vĩnh viễn, đầy độ bền, không dòng thêm)</summary>
        void CleanTag(string id)
        {
            var t = MountTagOf(id); if (t == null) return;
            if (t.Exp == null && t.Dur == null && (t.Lines == null || t.Lines.Count == 0)) { C.MountInfo.Delete(id); if (C.MountInfo.Count == 0) C.MountInfo = null; }
        }

        /// <summary>Giây chờ tới lần xét hạn dùng kế tiếp</summary>
        double mountExpT;
        /// <summary>
        /// Mỗi nhịp: mòn khi di chuyển trên lưng ngựa (MountRules.WEAR_MOVE mỗi giây); mỗi giây xét hạn dùng, con hết hạn thì mất (đang
        /// cưỡi thì xuống)
        /// </summary>
        void MountWearTick(double dt)
        {
            if (C.Riding && Player.State == "move" && Duel == null && horseRng.Chance(MountRules.WEAR_MOVE * dt)) MountWear(1);
            // Đoạn kiểm mỗi khung của engine: đang cưỡi con đã mệt (save cũ, ngựa đổi sang con mệt) thì xuống
            if (C.Riding && MountTired(C.Mount)) TiredDismount();
            mountExpT -= dt; if (mountExpT > 0) return; mountExpT = 1;
            if (C.MountInfo == null || C.MountInfo.Count == 0) return;
            foreach (var id in C.MountInfo.Keys())
            {
                var t = C.MountInfo[id];
                if (!HasMount(id)) { C.MountInfo.Delete(id); continue; }
                if (t?.Exp is double e && C.Epoch >= e)
                {
                    var d = Mounts.Get(id); bool cur = C.Mount == id;
                    MountList.Remove(id); C.MountInfo.Delete(id);
                    if (cur) { ForceDismount(); var b = BestMount(); C.Mount = b?.Id ?? ""; }
                    Log((d?.Name ?? id) + " đã hết hạn sử dụng.", "bad"); Rev++;
                }
            }
            if (C.MountInfo != null && C.MountInfo.Count == 0) C.MountInfo = null;
        }
        /// <summary>Bị đánh trúng khi cưỡi: MountRules.WEAR_HIT xác suất mất 1 độ bền ngựa (gọi ở Game.Combat cạnh mòn giáp)</summary>
        void MountHit() { if (C.Riding && horseRng.Chance(MountRules.WEAR_HIT)) MountWear(1); }
        /// <summary>Trừ n độ bền con đang cưỡi; còn ≤ 10% thì tự xuống ngựa (luật engine, MountRules.Tired; chuỗi LOC_MSG_HORSE_IS_TOO_TIRED)</summary>
        void MountWear(double n)
        {
            var id = C.Mount; double mx = MountDurMax(id); if (!(mx > 0)) return;
            double cur = MountDur(id) - n; TagFor(id).Dur = Math.Max(0, cur);
            if (MountRules.Tired(cur, mx)) TiredDismount();
            else if (cur == Math.Floor(mx * 0.2)) Rev++;
        }
        /// <summary>Ngựa mệt: xuống ngựa không xét thể lực, báo một lần</summary>
        void TiredDismount()
        {
            if (!C.Riding && !Mounting) return;
            ForceDismount(); Log("Ngựa bạn quá mệt rồi, cần phải nghỉ ngơi mới có thể đi tiếp! Cho ngựa ăn ở Thợ rèn.", "bad"); Rev++;
        }

        /* ---------- Chiến Tượng Nguyên Soái (bản VN, docs/thiet-ke/thu-cuoi.md mục 12.3) ---------- */

        /// <summary>
        /// Vì sao chưa đổi được Chiến Tượng ở NPC báo danh npcId; null là đổi được. Cần đứng gần NPC báo danh phe mình, ngoài trận, đủ
        /// điều kiện cưỡi (quân hàm Nguyên Soái, 250.000 công trạng), 200.000 điểm tích lũy chiến trường, 4.800 linh thạch; đã có bản vĩnh
        /// viễn thì thôi
        /// </summary>
        public string ChienTuongWhy(string npcId)
        {
            string camp = ChienTruong.CampOfNpc(npcId); if (camp == null) return "Người này không đổi Chiến Tượng.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "người báo danh") + ".";
            if (C.Side != camp) return "Chỉ đổi cho người phe " + Points.SideName(camp) + ".";
            if (Bf != null) return "Đang trong trận, rời chiến trường rồi mới đổi.";
            var d = Mounts.Get(MountRules.CHIEN_TUONG); if (d == null) return "Không có Chiến Tượng.";
            if (HasMount(d.Id) && MountExpire(d.Id) == null) return "Đã có " + d.Name + ".";
            var why = Mounts.UseWhy(d, C); if (why != null) return why;
            if (C.MeritSpend < MountRules.CT_PTS) return "Cần " + Js.Num(MountRules.CT_PTS) + " điểm tích lũy chiến trường, đang có " + Js.Num(Math.Floor(C.MeritSpend)) + ".";
            if (C.LsT < MountRules.CtLsT) return "Cần " + Js.Num(MountRules.CtLsT) + " linh thạch, đang có " + Js.Num(Math.Floor(C.LsT)) + ".";
            return null;
        }
        /// <summary>Đổi Chiến Tượng: trừ điểm tích lũy, linh thạch, nhận con 90 ngày (đang có bản có hạn thì kéo hạn tới mốc xa hơn)</summary>
        public bool BuyChienTuong(string npcId)
        {
            if (ChienTuongWhy(npcId) != null) return false;
            var d = Mounts.Get(MountRules.CHIEN_TUONG);
            C.MeritSpend -= MountRules.CT_PTS; C.LsT -= MountRules.CtLsT;
            GainMountTimed(d.Id, MountRules.CT_DAYS * 86400);
            Log("Đổi " + d.Name + " (" + Js.Num(MountRules.CT_DAYS) + " ngày), hết " + Js.Num(MountRules.CT_PTS) + " điểm tích lũy, " + Js.Num(MountRules.CtLsT) + " linh thạch.", "good");
            Rev++; return true;
        }
    }
}
