// Boss Lan Hoa, Anh Tử (Data/LanHoa.cs, docs/thiet-ke/boss-lan-hoa.md; chủ dự án chốt 27/12/2026): mỗi ngày hai đợt 9 giờ 30 và 14 giờ 30 theo
// giờ GMT+7 của đồng hồ game (c.Epoch), mỗi đợt một giờ, hai boss cùng ra ở một chỗ của Thiên Môn trận nội như create_lanhua_boss_viet. Chỉ
// chạy khi LhOn (App bật; sim, test để tắt nên chuỗi ngẫu nhiên, mốc sim không đổi). Không lưu trạng thái đợt: boss nào đã xong (bị hạ, hết
// giờ) ghi khóa đợt ở c.Mats[LhBoss.KDone] để mở lại game giữa đợt thì boss đó không ra lại. Lúc vắng mặt (chạy bù) boss không có thân, không
// có thưởng; tin hệ thống gom lại báo khi người chơi quay về.
// Boss chỉ có thân (quái trong Mobs) khi người chơi đứng ở map của boss; rời map thì giữ máu đã mất. Là boss dã ngoại thường: chỉ số tuyệt
// đối của npcs.txt thay số MkMob tính theo cấp, bộ não quái thường (TickMob: chủ động đánh trong tầm, về chỗ thì không hồi máu), dưới 5% sinh
// lực tung chiêu của BossCfg một lần. Hai con độc lập như server (OnDeath chỉ xóa xác). Gục: đội người chơi ra đòn cuối thì nhận kinh nghiệm
// của mẫu và 10 lượt rơi theo npcdropratelanhua_viet.ini, gieo bằng RNG riêng của nguồn mật tịch (MtRng) nên không đụng chuỗi chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một boss của đợt: "live" còn ở map, "dead" đã gục, "gone" hết giờ hay đã xong từ trước; sinh lực còn, id quái trên map hiện tại (0 là chưa
    /// có thân); người hạ; đã tung chiêu dưới 5%
    /// </summary>
    public sealed class LhLive
    {
        public LhBoss Def; public string Status = "live"; public double Hp = LanHoa.HP, ActorId;
        public string Killer; public bool Sprung;
    }

    /// <summary>Một đợt Lan Hoa, Anh Tử (không lưu): khóa đợt, mốc bắt đầu, hết giờ (ms UTC); chỗ ra (chỉ số trong LanHoaGen.POS, ô sim); hai boss</summary>
    public sealed class LhState
    {
        public double Key, Start, End; public int Pos; public double X, Y;
        public readonly List<LhLive> Bosses = new List<LhLive>();
        /// <summary>Còn con nào đứng ở map</summary>
        public bool Live { get { foreach (var b in Bosses) if (b.Status == "live") return true; return false; } }
        public LhLive Of(string id) { foreach (var b in Bosses) if (b.Def.Id == id) return b; return null; }
    }

    public partial class Game
    {
        /// <summary>Bật boss Lan Hoa, Anh Tử (Runtime/App bật; sim, test để tắt)</summary>
        public bool LhOn;
        /// <summary>Đợt của khung giờ đang chạy (cả khi boss đã gục hay đã đi, để bảng báo đúng); null khi ngoài khung hay tắt</summary>
        public LhState Lh;
        /// <summary>Tin xảy ra lúc vắng mặt, báo một lượt khi người chơi quay về</summary>
        readonly List<string> lhAwayNews = new List<string>();

        /// <summary>Giây còn lại của đợt khi còn con nào sống (0 khi không có)</summary>
        public double LhLeft => Lh == null || !Lh.Live ? 0 : Math.Max(0, (Lh.End - C.Epoch) / 1000);
        /// <summary>Boss của đợt có thân là quái id; null khi không phải</summary>
        public LhLive LhOf(double actorId)
        {
            if (Lh == null || actorId == 0) return null;
            foreach (var l in Lh.Bosses) if (l.ActorId == actorId) return l;
            return null;
        }
        /// <summary>Quái này là thân Lan Hoa hay Anh Tử đang đứng ở map</summary>
        public bool IsLh(Actor m) => Lh != null && m != null && LhOf(m.Id) != null;
        /// <summary>Thân của boss l ở map hiện tại (kể cả vừa gục); null khi không có</summary>
        public Actor LhBody(LhLive l) { if (l == null || l.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == l.ActorId) return m; return null; }
        /// <summary>Thân boss id (LanHoa.ID, LanHoa.AT_ID) ở map hiện tại; null khi không có</summary>
        public Actor LhBody(string id = LanHoa.ID) => LhBody(Lh?.Of(id));
        /// <summary>Thân còn sống gần người chơi nhất (auto đánh con này trước); null khi không có</summary>
        public Actor LhNearest()
        {
            if (Lh == null) return null; var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var l in Lh.Bosses)
            {
                if (l.Status != "live") continue; var b = LhBody(l); if (b == null || b.Hp <= 0) continue;
                double d = Dist(b.X, b.Y, p.X, p.Y); if (d < bd) { bd = d; best = b; }
            }
            return best;
        }
        /// <summary>Chỗ boss đang đứng (thân còn sống gần nhất nếu có, không thì chỗ ra) cho nút Tới nơi và auto</summary>
        public Pt LhSpot() { var b = LhNearest(); return b != null ? new Pt(b.X, b.Y) : Lh != null ? new Pt(Lh.X, Lh.Y) : null; }

        /// <summary>Mỗi nhịp khi LhOn: mở đợt đúng giờ, giữ thân hai boss theo map người chơi, biến mất khi hết một giờ, chiêu dưới 5% sinh lực</summary>
        void TickLh(double dt)
        {
            var c = C;
            if (!Away && lhAwayNews.Count > 0) { foreach (var s in lhAwayNews) Log("Lúc bạn vắng mặt: " + s, "ht"); lhAwayNews.Clear(); }
            if (Lh != null && Lh.Live && c.Epoch >= Lh.End) LhTimeUp();
            int slot = LanHoa.SlotAt(c.Epoch, out double start);
            if (Lh != null && (slot < 0 || start != Lh.Start)) { LhClear(); Lh = null; Rev++; }
            if (slot >= 0 && Lh == null)
            {
                double key = LanHoa.SlotKey(Economy.DayOf(start), slot); int pi = LanHoa.PosOf(start);
                Lh = new LhState { Key = key, Start = start, End = start + LanHoa.LIFE * 1000, Pos = pi, X = LanHoaGen.POS[pi * 2], Y = LanHoaGen.POS[pi * 2 + 1] };
                var names = new List<string>();
                foreach (var b in LanHoa.BOSSES)
                {
                    // Boss đã xong ở đợt này (mở lại game giữa đợt sau khi gục hay đã đi) thì không ra lại
                    var l = new LhLive { Def = b }; if (c.Mats[b.KDone] >= key) l.Status = "gone"; else names.Add(b.Name);
                    Lh.Bosses.Add(l);
                }
                if (names.Count > 0) LhNews(LanHoa.SayAppear(names));
                Rev++;
            }
            var w = Lh; if (w == null) return;
            foreach (var l in w.Bosses)
            {
                if (l.Status != "live") continue;
                var body = LhBody(l);
                if (l.ActorId != 0 && body == null) l.ActorId = 0;   // đổi map: Mobs đã dựng lại, thân cũ không còn
                if (body != null)
                {
                    if (body.Hp <= 0) { if (body.State != "dead") LhDie(body, 0); continue; }
                    if (!LhCanShow()) { LhHide(l, body); continue; }
                    l.Hp = body.Hp;
                    if (!l.Sprung && body.Hp < body.St.HpMax * LanHoa.SPRING_HP) LhSpring(l, body);
                    continue;
                }
                if (LhCanShow()) LhSpawn(l);
            }
        }

        /// <summary>Boss có thân được không: người chơi có mặt ở map boss, không ở lôi đài, phó bản, chiến trường, Thử võ công</summary>
        bool LhCanShow() => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Lh != null && Map.Def.Id == LanHoaGen.MAP;

        /// <summary>Dựng thân boss l ở chỗ ra (Anh Tử lệch LanHoa.AT_OFFSET ô) với chỉ số tuyệt đối của npcs.txt, máu còn lại của đợt</summary>
        Actor LhSpawn(LhLive l)
        {
            var w = Lh; double x = w.X + (l.Def == LanHoa.ANH_TU ? LanHoa.AT_OFFSET : 0);
            var at = PathFind.NearestFree(Map, new Pt(x, w.Y)) ?? new Pt(w.X, w.Y);
            var m = MkMob(l.Def.Mob, LanHoa.LVL, at.X, at.Y, false, false);
            var st = m.St;
            st.HpMax = LanHoa.HP; st.PatkMin = st.MatkMin = LanHoa.ATK_MIN; st.PatkMax = st.MatkMax = LanHoa.ATK_MAX; st.Patk = st.Matk = (LanHoa.ATK_MIN + LanHoa.ATK_MAX) / 2;
            st.Pdef = LanHoa.PDEF; st.PdefP = LanHoa.PDEF_P; st.Mdef = LanHoa.MDEF; st.MdefP = LanHoa.MDEF_P; st.DodgeR = LanHoa.DODGE; st.AccR = LanHoa.ACC;
            m.Hp = Math.Max(1, Math.Min(l.Hp, st.HpMax));
            l.ActorId = m.Id; Rev++;
            return m;
        }

        /// <summary>Bỏ thân boss khỏi map (giữ máu ở đợt); lệnh đánh đang nhắm boss thì thôi</summary>
        void LhHide(LhLive l, Actor body)
        {
            l.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); l.ActorId = 0;
            if (Order != null && Order.Target == body.Id) Order = null;
            Rev++;
        }

        /// <summary>Bỏ thân hai boss khỏi map khi đợt kết thúc</summary>
        void LhClear()
        {
            if (Lh == null) return;
            foreach (var l in Lh.Bosses)
            {
                if (l.ActorId != 0) { double id = l.ActorId; Mobs.RemoveAll(o => o.Id == id); if (Order != null && Order.Target == id) Order = null; }
                l.ActorId = 0;
            }
        }

        /// <summary>Hết một giờ: con nào còn sống thì biến mất, không ai có thưởng, ghi đợt đã xong cho con đó</summary>
        void LhTimeUp()
        {
            var w = Lh; var names = new List<string>();
            foreach (var l in w.Bosses)
            {
                if (l.Status != "live") continue;
                var body = LhBody(l); if (body != null) LhHide(l, body);
                l.Status = "gone"; C.Mats[l.Def.KDone] = Math.Max(C.Mats[l.Def.KDone], w.Key); names.Add(l.Def.Name);
            }
            if (names.Count > 0) LhNews(LanHoa.SayGone(names));
            Rev++;
        }

        /// <summary>Sinh lực dưới 5%: tung chiêu của BossCfg (Lan Hoa vùng băng 664, Anh Tử vùng độc 663) quanh boss một lần mỗi đợt</summary>
        void LhSpring(LhLive l, Actor m)
        {
            l.Sprung = true; var d = l.Def;
            Z(m, m.X, m.Y, LanHoa.SPRING_R, LanHoa.SPRING_DELAY, LanHoa.SPRING_K, d.SpringFx, d.SpringColor, LanHoa.SPRING_DUR, LanHoa.SPRING_EVERY);
            Log(m.Name + " tung " + d.SpringName + ".", "bad");
        }

        /// <summary>
        /// Boss gục (ApplyDamage gọi thay KillMob, kể cả khi bot giang hồ ra đòn cuối): ghi đợt đã xong cho con đó, báo toàn server; đội người chơi
        /// ra đòn cuối thì người chơi nhận kinh nghiệm của mẫu và 10 lượt rơi. Con kia vẫn đứng như server
        /// </summary>
        void LhDie(Actor a, double src)
        {
            var l = LhOf(a.Id); if (l == null || l.Status != "live") return; var d = l.Def;
            a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
            l.Status = "dead"; l.Hp = 0; C.Mats[d.KDone] = Math.Max(C.Mats[d.KDone], Lh.Key);
            bool ours = BsmOurs(src);
            l.Killer = ours ? C.Name : Actor(src)?.Name ?? "hào kiệt giang hồ";
            C.Stat.Kills++; C.Stat.Bosses++;
            if (ours) SkKill(true);
            if (ours && !Away)
            {
                double xp = WorldBoss.Xp(d.KillXp, C.Lvl, C.Rebirth); GainXp(xp);
                Log("Đánh bại " + d.Name + ": được " + Js.Grp(xp) + " kinh nghiệm.", "good");
                LhDrops(d);
            }
            Emit(new KillEvent { Mob = a.Def.Id, Name = a.Name, Boss = true, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
            LhNews(LanHoa.SayKilled(d.Name, l.Killer));
            Rev++;
        }

        /// <summary>10 lượt rơi (LanHoa.ROLLS), mỗi lượt một số MtRng: dòng theo trọng số cộng dồn của bảng server, vượt tổng thì lượt đó trống</summary>
        void LhDrops(LhBoss b)
        {
            var rng = MtRng;
            for (int i = 0; i < LanHoa.ROLLS; i++) { var d = LanHoa.Roll(rng.Next()); if (d != null) LhGive(b, d, rng); }
        }

        /// <summary>Trao một dòng của bảng rơi: mật tịch (MtGain), mẫu đồ items.tsv, món hàng vào kho, Túi Hành Trang mở luôn ra một món trang sức</summary>
        void LhGive(LhBoss b, LhDrop d, Rng rng)
        {
            string from = b.Name + " rơi", got = d.Name;
            if (d.Book > 0)
            {
                var bk = Jx2Books.Loaded ? MtGain(d.Book, from) : null;
                if (bk == null) Log(from + ": " + d.Name + " (chưa nạp bảng mật tịch).", "info");
                else got = Jx2Books.Book(d.Book)?.Name ?? d.Name;
            }
            else if (d.Bag) { var bt = LanHoa.BagRoll(rng.Next()); got = LhGiveTpl(bt, "Túi Hành Trang của " + b.Name, LanHoa.BAG_Q.TryGetValue(bt, out var bq) ? bq : 0, true) ?? d.Name; }
            else if (d.Tpl != null) got = LhGiveTpl(d.Tpl, from, -1, false) ?? d.Name;
            else if (d.Goods != null)
            {
                var k = Shops.MatKey(d.Goods, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
                var look = ItemLooks.Goods(d.Goods); got = look?.Name ?? d.Name;
                Emit(new LootEvent { Kind = "item", Text = got, N = 1, Q = look?.Quality ?? 2 });
                Log(from + ": nhận được 1 " + got + ".", "good"); Rev++;
            }
            if (d.News) Log(LanHoa.SayLucky(C.Name, b.Name, got), "ht");
        }

        /// <summary>
        /// Cho một món theo mẫu items.tsv vào hành trang; trả tên món, null khi chưa nạp bảng đồ (nhật ký ghi tên server). q âm: đồ rơi có dòng ma
        /// pháp, phẩm gieo bằng RNG riêng theo id món (LanHoa.LUCK) nên không lệch chuỗi MtRng; colorOnly: món theo bộ, chỉ đổi màu thành q
        /// </summary>
        string LhGiveTpl(string tid, string from, double q, bool colorOnly)
        {
            var tp = Jx2Items.Get(tid); if (tp == null) { Log(from + ": " + tid + " (chưa nạp bảng đồ).", "info"); return null; }
            var c = C; double id = c.NextId++;
            if (q < 0) q = Items.RollQuality(new Rng(id * 7907 + 211), LanHoa.LUCK * (1 + Player.St.Qual));
            var it = colorOnly ? Items.FromTpl(tp, id, c.Sect) : Items.FromTpl(tp, id, c.Sect, q);
            if (colorOnly && q > 0) it.Q = q;
            c.Bag.Add(it);
            string nm = Items.ItemName(it);
            Emit(new LootEvent { Kind = "item", Text = nm, Q = it.Q });
            Log(from + ": nhận được " + nm + ".", "good"); Rev++;
            return nm;
        }

        /// <summary>Tin hệ thống của Lan Hoa, Anh Tử (kênh Hệ thống); lúc vắng mặt thì gom lại</summary>
        void LhNews(string text)
        {
            if (Away) { lhAwayNews.Add(text); return; }
            Log(text, "ht");
        }

        /* ---------------- Bồng Lai: Tiên Thảo Lộ (xiancao.lua) ---------------- */

        /// <summary>Hệ số kinh nghiệm đánh quái của Tiên Thảo Lộ đang có (KillMob nhân vào); 1 khi không có hay đã hết giờ</summary>
        public double XclK => C.Mats[LanHoa.K_XCL_END] > C.Epoch ? C.Mats[LanHoa.K_XCL_SPEED] / 100 : 1;
        /// <summary>Giây hiệu quả còn lại (0 khi không có)</summary>
        public double XclLeft => Math.Max(0, (C.Mats[LanHoa.K_XCL_END] - C.Epoch) / 1000);

        /// <summary>Vì sao chưa uống được bình id (TestEat): phải có bình; đang có bình mạnh hơn thì không dùng được bình yếu hơn</summary>
        string XclWhy(string id)
        {
            if (GoodsAll(id) < 1) return "Không có " + LanHoa.GOODS[id].Name + " trong hành trang.";
            double sp = LanHoa.XclSpeed(id), cur = C.Mats[LanHoa.K_XCL_SPEED];
            if (XclLeft > 0 && cur > sp) return "Bạn đang có hiệu quả " + LanHoa.XclName(cur) + " mạnh hơn, không thể dùng " + LanHoa.GOODS[id].Name + ".";
            return null;
        }

        /// <summary>Lệnh dùng bình id (Túi đồ): trừ một bình (khóa trước) rồi uống</summary>
        bool XclUse(string id)
        {
            if (XclWhy(id) != null) return false;
            TakeGoods(id, 1); XclEat(id); Rev++; return true;
        }

        /// <summary>
        /// Uống bình id (ConfirmEat, đã trừ món): cùng tốc thì cộng thêm thời gian [Đ: EatXcl nằm trong engine, theo lệ JX2 cộng dồn]; tốc cao hơn thì
        /// thay, thời gian cũ về 0 (server hỏi xác nhận, game thay luôn và báo trong nhật ký [Đ])
        /// </summary>
        void XclEat(string id)
        {
            var m = C.Mats; double sp = LanHoa.XclSpeed(id), sec = LanHoa.XclSec(id), cur = m[LanHoa.K_XCL_SPEED]; bool on = XclLeft > 0;
            string name = LanHoa.GOODS[id].Name;
            if (on && cur == sp) m[LanHoa.K_XCL_END] = m[LanHoa.K_XCL_END] + sec * 1000;
            else
            {
                if (on) Log("Hiệu quả " + LanHoa.XclName(cur) + " cũ mất, thời gian tính lại từ đầu.", "info");
                m[LanHoa.K_XCL_SPEED] = sp; m[LanHoa.K_XCL_END] = C.Epoch + sec * 1000;
            }
            Log("Bạn nhận được hiệu quả " + name + ": đánh quái nhận kinh nghiệm nhân " + Js.Num(sp / 100).Replace('.', ',') + ", còn " + Js.Num(Math.Round(XclLeft / 60)) + " phút.", "good");
        }

        /// <summary>
        /// Vì sao auto chưa đi đánh Lan Hoa, Anh Tử được; null là đi được (cùng luật với boss thế giới, Game.WbAutoWhy): còn con nào đang ra, không
        /// vắng mặt, không ở lôi đài, phó bản, chiến trường, Thử võ công, đại lao; cấp từ LanHoa.AUTO_LVL và đã vào phái [Đ: server không đặt điều kiện]
        /// </summary>
        public string LhAutoWhy()
        {
            var w = Lh; if (w == null || !w.Live) return LanHoa.TITLE + " chưa ra.";
            if (Away) return "Đang vắng mặt.";
            if (Testing != null || Duel != null || Dungeon != null || Bf != null || InArena) return "Đang bận việc khác.";
            if (PkJail > 0) return "Đang ngồi đại lao.";
            if (C.Lvl < LanHoa.AUTO_LVL || C.Sect == "tanthu") return "Cấp " + Js.Grp(LanHoa.AUTO_LVL) + " trở lên đã gia nhập môn phái auto mới đi đánh " + LanHoa.TITLE + ".";
            if (!CanTravel(LanHoaGen.MAP)) return "Chưa tới được " + LanHoa.MapName + ".";
            return null;
        }
    }
}
