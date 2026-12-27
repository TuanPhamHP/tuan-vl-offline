// Boss Lan Hoa (Data/LanHoa.cs, docs/thiet-ke/boss-lan-hoa.md; chủ dự án chốt 27/12/2026): mỗi ngày hai đợt 9 giờ 30 và 14 giờ 30 theo giờ
// GMT+7 của đồng hồ game (c.Epoch), mỗi đợt một giờ ở Thiên Môn trận nội. Chỉ chạy khi LhOn (App bật; sim, test để tắt nên chuỗi ngẫu nhiên,
// mốc sim không đổi). Không lưu trạng thái đợt: đợt đã xong (bị hạ, hết giờ) ghi khóa đợt ở c.Mats[LanHoa.K_DONE] để mở lại game giữa đợt thì
// boss không ra lại. Lúc vắng mặt (chạy bù) boss không có thân, không có thưởng; tin hệ thống gom lại báo khi người chơi quay về.
// Boss chỉ có thân (quái trong Mobs) khi người chơi đứng ở map của boss; rời map thì giữ máu đã mất. Là boss dã ngoại thường: chỉ số tuyệt
// đối của npcs.txt thay số MkMob tính theo cấp, bộ não quái thường (TickMob: chủ động đánh trong tầm, bắn tên, về chỗ thì không hồi máu),
// dưới 5% sinh lực tung vùng băng một lần (lanhua_viet.ini). Gục: đội người chơi ra đòn cuối thì nhận kinh nghiệm của mẫu và 10 lượt rơi theo
// npcdropratelanhua_viet.ini, gieo bằng RNG riêng của nguồn mật tịch (MtRng) nên không đụng chuỗi ngẫu nhiên chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một đợt Lan Hoa (không lưu): khóa đợt, mốc bắt đầu, hết giờ (ms UTC); chỗ ra (chỉ số trong LanHoaGen.POS, ô sim); "live" còn ở map, "dead"
    /// đã gục, "gone" hết giờ hay đã xong từ trước; sinh lực còn, id quái trên map hiện tại (0 là chưa có thân); người hạ; đã tung vùng băng
    /// </summary>
    public sealed class LhState
    {
        public double Key, Start, End; public int Pos; public double X, Y;
        public string Status = "live"; public double Hp = LanHoa.HP, ActorId;
        public string Killer; public bool Sprung;
    }

    public partial class Game
    {
        /// <summary>Bật boss Lan Hoa (Runtime/App bật; sim, test để tắt)</summary>
        public bool LhOn;
        /// <summary>Đợt Lan Hoa của khung giờ đang chạy (cả khi boss đã gục hay đã đi, để bảng báo đúng); null khi ngoài khung hay tắt</summary>
        public LhState Lh;
        /// <summary>Tin xảy ra lúc vắng mặt, báo một lượt khi người chơi quay về</summary>
        readonly List<string> lhAwayNews = new List<string>();

        /// <summary>Giây còn lại của đợt khi boss còn sống (0 khi không có)</summary>
        public double LhLeft => Lh == null || Lh.Status != "live" ? 0 : Math.Max(0, (Lh.End - C.Epoch) / 1000);
        /// <summary>Quái này là thân Lan Hoa đang đứng ở map</summary>
        public bool IsLh(Actor m) => Lh != null && m != null && Lh.ActorId != 0 && m.Id == Lh.ActorId;
        /// <summary>Thân Lan Hoa ở map hiện tại (kể cả vừa gục); null khi không có</summary>
        public Actor LhBody() { if (Lh == null || Lh.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == Lh.ActorId) return m; return null; }
        /// <summary>Chỗ boss đang đứng (thân nếu có, không thì chỗ ra) cho nút Tới nơi và auto</summary>
        public Pt LhSpot() { var b = LhBody(); return b != null ? new Pt(b.X, b.Y) : Lh != null ? new Pt(Lh.X, Lh.Y) : null; }

        /// <summary>Mỗi nhịp khi LhOn: mở đợt đúng giờ, giữ thân boss theo map người chơi, biến mất khi hết một giờ, tung vùng băng dưới 5% sinh lực</summary>
        void TickLh(double dt)
        {
            var c = C;
            if (!Away && lhAwayNews.Count > 0) { foreach (var s in lhAwayNews) Log("Lúc bạn vắng mặt: " + s, "ht"); lhAwayNews.Clear(); }
            if (Lh != null && Lh.Status == "live" && c.Epoch >= Lh.End) LhTimeUp();
            int slot = LanHoa.SlotAt(c.Epoch, out double start);
            if (Lh != null && (slot < 0 || start != Lh.Start)) { LhClear(); Lh = null; Rev++; }
            if (slot >= 0 && Lh == null)
            {
                double key = LanHoa.SlotKey(Economy.DayOf(start), slot); int pi = LanHoa.PosOf(start);
                Lh = new LhState { Key = key, Start = start, End = start + LanHoa.LIFE * 1000, Pos = pi, X = LanHoaGen.POS[pi * 2], Y = LanHoaGen.POS[pi * 2 + 1] };
                // Đợt đã xong (mở lại game giữa đợt sau khi boss gục hay đã đi) thì không ra lại
                if (c.Mats[LanHoa.K_DONE] >= key) Lh.Status = "gone"; else LhNews(LanHoa.SayAppear());
                Rev++;
            }
            var w = Lh; if (w == null || w.Status != "live") return;
            var body = LhBody();
            if (w.ActorId != 0 && body == null) w.ActorId = 0;   // đổi map: Mobs đã dựng lại, thân cũ không còn
            if (body != null)
            {
                if (body.Hp <= 0) { if (body.State != "dead") LhDie(body, 0); return; }
                if (!LhCanShow()) { LhHide(body); return; }
                w.Hp = body.Hp;
                if (!w.Sprung && body.Hp < body.St.HpMax * LanHoa.SPRING_HP) LhSpring(body);
                return;
            }
            if (LhCanShow()) LhSpawn();
        }

        /// <summary>Boss có thân được không: người chơi có mặt ở map boss, không ở lôi đài, phó bản, chiến trường, Thử võ công</summary>
        bool LhCanShow() => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Lh != null && Map.Def.Id == LanHoaGen.MAP;

        /// <summary>Dựng thân boss ở chỗ ra với chỉ số tuyệt đối của npcs.txt, máu còn lại của đợt</summary>
        Actor LhSpawn()
        {
            var w = Lh;
            var at = PathFind.NearestFree(Map, new Pt(w.X, w.Y)) ?? new Pt(w.X, w.Y);
            var m = MkMob(LanHoa.MOB, LanHoa.LVL, at.X, at.Y, false, false);
            var st = m.St;
            st.HpMax = LanHoa.HP; st.PatkMin = st.MatkMin = LanHoa.ATK_MIN; st.PatkMax = st.MatkMax = LanHoa.ATK_MAX; st.Patk = st.Matk = (LanHoa.ATK_MIN + LanHoa.ATK_MAX) / 2;
            st.Pdef = LanHoa.PDEF; st.PdefP = LanHoa.PDEF_P; st.Mdef = LanHoa.MDEF; st.MdefP = LanHoa.MDEF_P; st.DodgeR = LanHoa.DODGE; st.AccR = LanHoa.ACC;
            m.Hp = Math.Max(1, Math.Min(w.Hp, st.HpMax));
            w.ActorId = m.Id; Rev++;
            return m;
        }

        /// <summary>Bỏ thân boss khỏi map (giữ máu ở đợt); lệnh đánh đang nhắm boss thì thôi</summary>
        void LhHide(Actor body)
        {
            Lh.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); Lh.ActorId = 0;
            if (Order != null && Order.Target == body.Id) Order = null;
            Rev++;
        }

        /// <summary>Bỏ thân boss khỏi map khi đợt kết thúc</summary>
        void LhClear()
        {
            if (Lh == null) return;
            if (Lh.ActorId != 0) { double id = Lh.ActorId; Mobs.RemoveAll(o => o.Id == id); if (Order != null && Order.Target == id) Order = null; }
            Lh.ActorId = 0;
        }

        /// <summary>Hết một giờ mà boss còn sống: biến mất, không ai có thưởng, ghi đợt đã xong</summary>
        void LhTimeUp()
        {
            var w = Lh; var body = LhBody(); if (body != null) LhHide(body);
            w.Status = "gone"; C.Mats[LanHoa.K_DONE] = Math.Max(C.Mats[LanHoa.K_DONE], w.Key);
            LhNews(LanHoa.SayGone());
            Rev++;
        }

        /// <summary>Sinh lực dưới 5%: tung 664 (vùng băng quanh boss, gây sát thương theo nhịp) một lần mỗi đợt</summary>
        void LhSpring(Actor m)
        {
            Lh.Sprung = true;
            Z(m, m.X, m.Y, LanHoa.SPRING_R, LanHoa.SPRING_DELAY, LanHoa.SPRING_K, "frost", "#bfe9ff", LanHoa.SPRING_DUR, LanHoa.SPRING_EVERY);
            Log(m.Name + " tung " + LanHoa.SPRING_NAME + ".", "bad");
        }

        /// <summary>
        /// Boss gục (ApplyDamage gọi thay KillMob, kể cả khi bot giang hồ ra đòn cuối): ghi đợt đã xong, báo toàn server; đội người chơi ra đòn
        /// cuối thì người chơi nhận kinh nghiệm của mẫu và 10 lượt rơi
        /// </summary>
        void LhDie(Actor a, double src)
        {
            var w = Lh; if (w == null || w.Status != "live") return;
            a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
            w.Status = "dead"; w.Hp = 0; C.Mats[LanHoa.K_DONE] = Math.Max(C.Mats[LanHoa.K_DONE], w.Key);
            bool ours = BsmOurs(src);
            w.Killer = ours ? C.Name : Actor(src)?.Name ?? "hào kiệt giang hồ";
            C.Stat.Kills++; C.Stat.Bosses++;
            if (ours && !Away)
            {
                double xp = WorldBoss.Xp(LanHoa.KILL_XP, C.Lvl, C.Rebirth); GainXp(xp);
                Log("Đánh bại " + LanHoa.NAME + ": được " + Js.Num(xp) + " kinh nghiệm.", "good");
                LhDrops();
            }
            Emit(new KillEvent { Mob = a.Def.Id, Name = a.Name, Boss = true, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
            LhNews(LanHoa.SayKilled(w.Killer));
            Rev++;
        }

        /// <summary>10 lượt rơi (LanHoa.ROLLS), mỗi lượt một số MtRng: dòng theo trọng số cộng dồn của bảng server, vượt tổng thì lượt đó trống</summary>
        void LhDrops()
        {
            var rng = MtRng;
            for (int i = 0; i < LanHoa.ROLLS; i++) { var d = LanHoa.Roll(rng.Next()); if (d != null) LhGive(d, rng); }
        }

        /// <summary>Trao một dòng của bảng rơi: mật tịch (MtGain), mẫu đồ items.tsv, món hàng vào kho, Túi Hành Trang mở luôn ra một món trang sức</summary>
        void LhGive(LhDrop d, Rng rng)
        {
            string from = LanHoa.NAME + " rơi", got = d.Name;
            if (d.Book > 0)
            {
                var bk = Jx2Books.Loaded ? MtGain(d.Book, from) : null;
                if (bk == null) Log(from + ": " + d.Name + " (chưa nạp bảng mật tịch).", "info");
                else got = Jx2Books.Book(d.Book)?.Name ?? d.Name;
            }
            else if (d.Bag) got = LhGiveTpl(LanHoa.BagRoll(rng.Next()), "Túi Hành Trang của " + LanHoa.NAME) ?? d.Name;
            else if (d.Tpl != null) got = LhGiveTpl(d.Tpl, from) ?? d.Name;
            else if (d.Goods != null)
            {
                var k = Shops.MatKey(d.Goods, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
                var look = ItemLooks.Goods(d.Goods); got = look?.Name ?? d.Name;
                Emit(new LootEvent { Kind = "item", Text = got, N = 1, Q = look?.Quality ?? 2 });
                Log(from + ": nhận được 1 " + got + ".", "good"); Rev++;
            }
            if (d.News) Log(LanHoa.SayLucky(C.Name, got), "ht");
        }

        /// <summary>Cho một món theo mẫu items.tsv vào hành trang; trả tên món, null khi chưa nạp bảng đồ (nhật ký ghi tên server)</summary>
        string LhGiveTpl(string tid, string from)
        {
            var tp = Jx2Items.Get(tid); if (tp == null) { Log(from + ": " + tid + " (chưa nạp bảng đồ).", "info"); return null; }
            var c = C; var it = Items.FromTpl(tp, c.NextId++, c.Sect); c.Bag.Add(it);
            string nm = Items.ItemName(it);
            Emit(new LootEvent { Kind = "item", Text = nm, Q = it.Q });
            Log(from + ": nhận được " + nm + ".", "good"); Rev++;
            return nm;
        }

        /// <summary>Tin hệ thống của Lan Hoa (kênh Hệ thống); lúc vắng mặt thì gom lại</summary>
        void LhNews(string text)
        {
            if (Away) { lhAwayNews.Add(text); return; }
            Log(text, "ht");
        }

        /// <summary>
        /// Vì sao auto chưa đi đánh Lan Hoa được; null là đi được (cùng luật với boss thế giới, Game.WbAutoWhy): boss đang ra, không vắng mặt,
        /// không ở lôi đài, phó bản, chiến trường, Thử võ công, đại lao; cấp từ LanHoa.AUTO_LVL và đã vào phái [Đ: server không đặt điều kiện]
        /// </summary>
        public string LhAutoWhy()
        {
            var w = Lh; if (w == null || w.Status != "live") return "Lan Hoa chưa ra.";
            if (Away) return "Đang vắng mặt.";
            if (Testing != null || Duel != null || Dungeon != null || Bf != null || InArena) return "Đang bận việc khác.";
            if (PkJail > 0) return "Đang ngồi đại lao.";
            if (C.Lvl < LanHoa.AUTO_LVL || C.Sect == "tanthu") return "Cấp " + Js.Num(LanHoa.AUTO_LVL) + " trở lên đã gia nhập môn phái auto mới đi đánh " + LanHoa.NAME + ".";
            if (!CanTravel(LanHoaGen.MAP)) return "Chưa tới được " + LanHoa.MapName + ".";
            return null;
        }
    }
}
