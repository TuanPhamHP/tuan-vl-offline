// Mật Tịch JX2 (đợt MT1, Data/Jx2Books.cs; trang duyệt "Duyệt Mật Tịch JX2" https://claude.ai/artifact/SkpwWFCWKan1Y2ZMcpmMB8):
// mang sách ở ô Mật tịch, tu vi tích khi đang mở game, tọa thiền chuyển tu vi thành điểm luyện, luyện kỹ, khảm và tháo yếu quyết,
// Tu Chân Yếu Quyết và Nhân sâm, đổi đồ Mật Tịch kiểu cũ sang đồ JX2. Hiệu ứng yếu quyết áp vào chiêu ở đợt MT2.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Đang tọa thiền luyện cuốn đang mang hay tầng Chân Võ; giây đã tích chưa đủ một điểm. Từ save bản 32 cuốn đang luyện và tầng Chân Võ
        /// ghi ở Char.MedOn, MedCv để nạp lại vẫn ngồi và ủy thác được (Game.UyThacMt.cs); đứng dậy thì xóa hai trường đó
        /// </summary>
        public bool Meditating
        {
            get => meditating;
            private set { meditating = value; if (!value) { medT = 0; cvLayer = 0; cvT = 0; if (C != null) { C.MedOn = 0; C.MedCv = 0; } } }
        }
        bool meditating;
        double medT;

        /// <summary>Cuốn đang mang ở ô Mật tịch; null khi ô trống</summary>
        public Book BookWorn => BookById(C.BookOn);
        public Book BookById(double id)
        {
            if (!(id > 0) || C.Books == null) return null;
            foreach (var b in C.Books) if (b.Id == id) return b;
            return null;
        }

        /// <summary>Vì sao chưa mang được cuốn này; null là mang được. Cấp đeo theo cột 24, hệ phái theo cột 27 của book.txt</summary>
        public string BookWhy(Book b)
        {
            var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Không có cuốn này.";
            if (C.Lvl < d.Lvl) return "Cần cấp " + Js.Grp(d.Lvl) + " mới mang được " + d.Name + ".";
            if (d.Branch != null && d.Branch != C.Branch) return d.Name + " là mật tịch của hệ phái khác.";
            return null;
        }

        /// <summary>Mang cuốn uid vào ô Mật tịch (thay cuốn đang mang), sách trấn phái vào ô phụ; đang tọa thiền thì đứng dậy</summary>
        public bool BookEquip(double uid)
        {
            var b = BookById(uid); if (BookWhy(b) != null) return false;
            // Sách trấn phái 0,112 mang ở ô mật tịch phụ, sách khác ở ô chính (correct_player_greate_skill.lua: ô 9, ô 11)
            bool tran = IsTran(Jx2Books.Book(b.N));
            StopMeditate(null); if (tran) C.BookPhu = b.Id; else C.BookOn = b.Id; Refresh();
            Log("Đã mang " + Jx2Books.Book(b.N).Name + (tran ? " vào ô mật tịch phụ." : " vào ô Mật tịch."), "good"); Rev++; return true;
        }
        /// <summary>Cất cuốn đang mang về hành trang</summary>
        public void BookOff() { if (!(C.BookOn > 0)) return; StopMeditate(null); C.BookOn = 0; Refresh(); Rev++; }

        /* ---------------- Chiêu mật tịch (đợt MT3) ---------------- */

        /// <summary>
        /// Ghi chiêu mật tịch vào Char.Skills theo cuốn đang mang (gọi đầu Refresh): cuốn đã lĩnh hội từ 1 thành thì các chiêu của cuốn
        /// (SkillDef.Book, cột 7 của book.txt) có cấp bằng số thành, kẹp ở cấp tối đa của chiêu; chiêu mật tịch không thuộc cuốn đang mang
        /// thì xóa. Đang Thử võ công thì giữ nguyên (mọi chiêu cấp tối đa để thử)
        /// </summary>
        void SyncBookSkills()
        {
            var c = C; if (Testing != null || c.Skills == null) return;
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N); bool on = d != null && b.Thanh >= 1;
            List<string> drop = null;
            foreach (var k in c.Skills.Keys())
            {
                var sk = Skills.SKILL[k]; if (sk == null || !sk.Book) continue;
                bool keep = on && Array.IndexOf(d.Skills, ParseJx(k)) >= 0 && (sk.Branch == null || sk.Branch == c.Branch);
                if (!keep) (drop ??= new List<string>()).Add(k);
            }
            if (drop != null) foreach (var k in drop) c.Skills.Delete(k);
            if (!on) return;
            foreach (var n in d.Skills)
            {
                var sk = Skills.SKILL["jx" + n]; if (sk == null || !sk.Book || (sk.Branch != null && sk.Branch != c.Branch)) continue;
                c.Skills[sk.Id] = Math.Min(Skills.MaxLv(sk), b.Thanh);
            }
        }
        static int ParseJx(string id) => id != null && id.StartsWith("jx", StringComparison.Ordinal) && int.TryParse(id.Substring(2), out var n) ? n : -1;

        /// <summary>
        /// Chiêu mật tịch đang có nhờ cuốn đang mang (chiêu của nhánh và chiêu chung route 0 như Tu La Công), theo thứ tự trong bảng sách:
        /// bảng Võ công, bộ chiêu, auto dùng thêm sau bộ chiêu sư phụ dạy (MySkills). Rỗng khi ô Mật tịch trống hay cuốn chưa có thành nào
        /// </summary>
        public List<SkillDef> BookSkills
        {
            get
            {
                var r = new List<SkillDef>(); var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N); if (d == null || C.Skills == null) return r;
                foreach (var n in d.Skills)
                {
                    var sk = Skills.SKILL["jx" + n];
                    if (sk != null && sk.Book && C.Skills[sk.Id] > 0 && Skills.InUse(sk, C.Sect, C.Branch)) r.Add(sk);
                }
                return r;
            }
        }

        /// <summary>
        /// Đồ thử cho công cụ chụp (DevShot "mattich_cq", "skills_mt"): cấp 90, mỗi bậc sư môn một cuốn của nhánh đang theo cùng vài cuốn
        /// phổ thông, mang cuốn Chân Quyển đã lĩnh hội 4 thành. Thử võ công không ghi chiêu mật tịch theo cuốn (SyncBookSkills bỏ qua) nên
        /// ghi thẳng cấp chiêu như lúc thường. Trả id chiêu chủ động của cuốn đang mang; không dùng trong lối chơi
        /// </summary>
        public string TestBookTiers()
        {
            if (!Jx2Books.Loaded) return null;
            if (C.Lvl < 90) C.Lvl = 90;
            Book worn = null;
            foreach (var grp in new[] { "so", "trung", "chan", "cao", "sieu", "bidien" })
            {
                var d = Jx2Books.BOOKS.Find(x => x.Grp == grp && x.Branch == C.Branch); if (d == null) continue;
                var b = GainBook(d.Id, false); for (int i = 1; i < (grp == "chan" ? 47 : 12); i++) Jx2Books.LevelUp(b, bookRng, false);
                if (grp == "chan") worn = b;
            }
            foreach (var id in new[] { 60, 64, 155, 159 }) GainBook(id, false);
            if (worn == null) { Refresh(); Rev++; return null; }
            worn.Thanh = Math.Max(4, worn.Thanh); C.BookOn = worn.Id;
            string act = null; var wd = Jx2Books.Book(worn.N);
            foreach (var n in wd.Skills)
            {
                var sk = Skills.SKILL["jx" + n]; if (sk == null || !Skills.InUse(sk, C.Sect, C.Branch)) continue;
                C.Skills[sk.Id] = Math.Min(Skills.MaxLv(sk), worn.Thanh); if (sk.Kind != "passive" && act == null) act = sk.Id;
            }
            Refresh(); Rev++; return act;
        }

        /// <summary>Cuốn mật tịch dạy chiêu id (theo bảng sách); null khi không phải chiêu mật tịch hoặc chưa nạp bảng</summary>
        public static BookDef BookOfSkill(string id)
        {
            int n = ParseJx(id); if (n < 0) return null;
            foreach (var d in Jx2Books.BOOKS) if (Array.IndexOf(d.Skills, n) >= 0) return d;
            return null;
        }

        /// <summary>
        /// Như BookOfSkill nhưng ưu tiên cuốn đang mang ở ô Mật tịch: Bí Điển và [Siêu] Mật Tịch Siêu Cấp 99 (cũng như Chân Quyển ba bậc) dùng
        /// chung chiêu chủ động, nên thẻ chiêu phải đọc tâm pháp của đúng cuốn đang mang
        /// </summary>
        public BookDef BookOfSkillWorn(string id)
        {
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N); int n = ParseJx(id);
            if (d != null && n >= 0 && Array.IndexOf(d.Skills, n) >= 0) return d;
            return BookOfSkill(id);
        }

        /// <summary>Phần phòng thủ cộng thêm khi máu thấp: mỗi buff có LowHp mà sinh lực đang dưới ngưỡng thì cộng LowDefP (ngoại) hoặc LowMdefP (nội)</summary>
        static double LowHpDef(Actor a, string t)
        {
            double k = 0, hp = a.St.HpMax > 0 ? a.Hp / a.St.HpMax : 1;
            for (int i = 0; i < a.Buffs.Count; i++)
            {
                var b = a.Buffs[i]; if (!(b.LowHp > 0) || hp >= b.LowHp.Value) continue;
                k += (t == "noi" ? b.LowMdefP : b.LowDefP) ?? 0;
            }
            return k;
        }

        /// <summary>
        /// Người chơi bị quái foe đánh trúng: mỗi buff có hiệu ứng khi bị đánh gieo bằng attrRng (chỉ gieo khi có): kẻ đánh bị ngủ (choáng),
        /// bị chậm và giảm công, phòng; người chơi hồi sinh lực; buff được kéo dài. Boss miễn ngủ, làm chậm còn 40% như hiệu ứng khác
        /// </summary>
        void BuffHurt(Actor foe, string t)
        {
            var p = Player; bool bossy = foe.Def?.Boss == true;
            for (int i = 0; i < p.Buffs.Count; i++)
            {
                var b = p.Buffs[i]; if (foe.Hp <= 0 || p.Hp <= 0) return;
                if (b.HurtStun > 0 && !bossy && attrRng.Chance(Math.Min(1, b.HurtStun.Value)))
                {
                    double d = b.HurtStunDur ?? 2;
                    AddBuff(foe, new Buff { Id = "hurt:" + b.Id + ":ngu", Name = "Ngủ say", T = d, Dur = d, Stun = true, Sleep = true, Src = p.Id, Good = false });
                }
                if (b.HurtSlow > 0 || b.HurtDown > 0 || b.HurtAtkSlow > 0)
                {
                    double d = b.HurtDur ?? 3, sl = b.HurtSlow ?? 0, dn = b.HurtDown ?? 0, asl = b.HurtAtkSlow ?? 0;
                    AddBuff(foe, new Buff { Id = "hurt:" + b.Id + ":cham", Name = "Chậm, suy yếu", T = d, Dur = d, Slow = bossy ? sl * 0.4 : sl, AtkP = -dn, DefP = -dn,
                        AtkSlow = asl > 0 ? (bossy ? asl * 0.4 : asl) : (double?)null, Src = p.Id, Good = false });
                }
                if (b.HurtHeal > 0 && attrRng.Chance(b.HurtHeal.Value)) HealPlayer(p.St.HpMax * Skills.HURT_HEAL);
                if (b.HurtExtend > 0 && b.Dur < Skills.HURT_EXTEND && attrRng.Chance(b.HurtExtend.Value))
                {
                    double used = b.Dur - (b.T ?? 0); b.Dur = Skills.HURT_EXTEND; b.T = Math.Max(0, Skills.HURT_EXTEND - used);
                }
            }
        }

        /* ---------------- Tu vi ---------------- */

        /// <summary>Tu vi tối đa theo cấp nhân vật</summary>
        public double TuViMax => Jx2Books.TuViMax(C.Lvl);

        /// <summary>
        /// Tu vi chỉ tích khi đang mở game (chủ dự án chọn, vòng 1 mục mt-tu-vi): Runtime gọi qua AddOnline với giây thật của khung đang
        /// chạy, chạy bù và tab ẩn không gọi. Mỗi TUVI_STEP giây cộng TuViStep theo cấp, tới trần thì thôi. Không tăng Rev: tab Mật tịch
        /// đọc tu vi mỗi khung
        /// </summary>
        void TuViOnline(double dt)
        {
            var c = C; if (!Jx2Books.Loaded) return;
            c.TuViT += dt;
            while (c.TuViT >= Jx2Books.TUVI_STEP) { c.TuViT -= Jx2Books.TUVI_STEP; c.TuVi = Math.Min(TuViMax, c.TuVi + Jx2Books.TuViStep(c.Lvl)); }
        }

        /* ---------------- Tọa thiền ---------------- */

        /// <summary>Hệ số tốc độ tọa thiền đang hưởng: Đại Nhân sâm ×4 trước, rồi Tiểu Nhân sâm ×2, không có thì ×1</summary>
        public double MeditateMul => C.SamDai > 0 ? 4 : C.SamTieu > 0 ? 2 : 1;

        /// <summary>Vì sao chưa tọa thiền được; null là được</summary>
        public string MeditateWhy()
        {
            // Không tọa thiền khi cưỡi (chuỗi engine LOC_G_NPC_RIDE_2)
            if (C.Riding) return "Đang cưỡi ngựa, không thể tọa thiền. Xin hãy xuống ngựa trước!";
            var b = BookTrain; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Chưa mang mật tịch.";
            if (Dead) return "Đang trọng thương.";
            if (C.BotOn) return "Đang bật auto.";
            // Luật PK JX2: mang điểm PK thì không luyện được mật tịch (GiangHo.PK_BAG_STEP…)
            if (C.Pk != null && C.Pk.Pts >= 1) return "Đang mang điểm PK, không luyện được mật tịch. Đầu thú ở Bộ đầu Biện Kinh hoặc dùng Tiêu Kiếp Tán.";
            if (b.Lvl >= Jx2Books.MAX_LV) return d.Name + " đã luyện tới cấp tối đa.";
            if (C.TuVi < 1) return "Chưa có tu vi. Tu vi tự tích khi đang mở game, hoặc dùng Tu Chân Yếu Quyết.";
            double need = Jx2Books.Need(d, b.Lvl, C.LuyenKy);
            if (b.Pts == 0 && Jx2Books.Big(b.Lvl + 1) && C.TuVi < need) return "Cấp " + Js.Grp(b.Lvl + 1) + " là cấp lớn, cần đủ " + Js.Grp(need) + " tu vi một lần.";
            return null;
        }

        /// <summary>Bắt đầu hoặc thôi tọa thiền (nút Tọa thiền trong tab Mật tịch). Tọa thiền thì đứng yên, bỏ lệnh đánh và đường đi</summary>
        public bool Meditate(bool on)
        {
            if (!on) { StopMeditate(null); return true; }
            if (MeditateWhy() != null) return false;
            var p = Player; Order = null; Queued = null; NpcGoal = null; trapGo = null; Gathering = false; p.Path = new List<Pt>(); StopMount();
            Meditating = true; medT = 0; cvLayer = 0; cvT = 0; C.MedOn = BookTrain.Id; C.MedCv = 0;
            Log("Bắt đầu tọa thiền luyện " + Jx2Books.Book(BookTrain.N).Name + ".", "info"); Rev++; return true;
        }
        /// <summary>
        /// Tiến độ đang tọa thiền cho thanh trên đầu nhân vật (Hud, chủ dự án 30/12/2026): what là thứ đang luyện (tên cuốn kèm cấp, hay tầng
        /// Chân Võ kèm cấp), k là phần đã tích của cấp đang luyện (0 tới 1, mật tịch tính cả giây đã ngồi của điểm đang tích). false khi không ngồi
        /// </summary>
        public bool MedProgress(out string what, out double k)
        {
            what = null; k = 0; if (!Meditating) return false;
            if (cvLayer > 0)
            {
                var cv = CvWorn; var a = CvAppWorn; if (cv == null || a == null) return false;
                what = "Chân Võ tầng " + cvLayer + " cấp " + Js.Grp(cv.L[cvLayer - 1]);
                double cn = ChanVoData.Need(a, cv, cvLayer); k = cn > 0 ? Math.Min(1, cv.Pts / cn) : 0; return true;
            }
            var b = BookTrain; var d = b == null ? null : Jx2Books.Book(b.N); if (d == null) return false;
            what = d.Name + " cấp " + Js.Grp(b.Lvl);
            double need = Jx2Books.Need(d, b.Lvl, C.LuyenKy), spp = Jx2Books.SecPerPoint(MeditateMul);
            k = need > 0 ? Math.Min(1, (b.Pts + (spp > 0 ? Math.Min(1, medT / spp) : 0)) / need) : 0; return true;
        }
        void StopMeditate(string why)
        {
            if (!Meditating) return;
            Meditating = false; if (why != null) Log(why, "info"); Rev++;
        }

        /// <summary>
        /// Mỗi nhịp khi đang tọa thiền: đi, đánh, ra chiêu, vào thành khác, bật auto đều làm đứng dậy. Mỗi SecPerPoint giây chuyển một
        /// điểm tu vi thành một điểm luyện; đủ điểm của cấp thì lên cấp (Jx2Books.LevelUp, RNG riêng). Giây nhân sâm chỉ trừ khi đang ngồi.
        /// Tab đang ẩn (TabHidden) thì nhịp này là ủy thác: tiêu thời gian Bạch Câu Hoàn bằng dt, hết thì đứng dậy (Game.UyThacMt.cs)
        /// </summary>
        void TickMeditate(double dt)
        {
            // Tọa thiền luyện tầng Chân Võ (Game.ChanVo.cs): nhịp riêng, không tốn tu vi, nhân sâm không có tác dụng (TimeUsePerPoint = 0)
            if (cvLayer > 0) { TickCv(dt); return; }
            var p = Player; var c = C;
            if (p.Path.Count > 0 || Order != null || p.State == "cast" || Channel != null || trapGo != null || c.BotOn || Dead) { StopMeditate(null); return; }
            var b = BookTrain; var d = b == null ? null : Jx2Books.Book(b.N); if (d == null) { StopMeditate(null); return; }
            if (TabHidden && !MedHiddenSpend(dt, MeditateWhy(), "Ngưng tọa thiền: ")) return;
            double mul = MeditateMul; medT += dt;
            if (c.SamDai > 0) c.SamDai = Math.Max(0, c.SamDai - dt); else if (c.SamTieu > 0) c.SamTieu = Math.Max(0, c.SamTieu - dt);
            double spp = Jx2Books.SecPerPoint(mul);
            while (medT >= spp && Meditating)
            {
                medT -= spp;
                if (!MedPoint(b, d, null)) return;
            }
        }

        /// <summary>
        /// Chuyển một điểm tu vi thành một điểm luyện của cuốn b (đã đủ SecPerPoint giây): không ngồi được nữa thì đứng dậy, đủ điểm của cấp thì
        /// lên cấp. r khác null là đang ủy thác, cộng số liệu vào bảng tổng kết. Trả false khi đã đứng dậy
        /// </summary>
        bool MedPoint(Book b, BookDef d, MedAwayRun r)
        {
            var c = C;
            string why = MeditateWhy(); if (why != null) { if (r != null) r.End = MedEndWhy(why); StopMeditate("Ngưng tọa thiền: " + why); return false; }
            double need = Jx2Books.Need(d, b.Lvl, c.LuyenKy);
            c.TuVi -= 1; b.Pts += 1; if (r != null) { r.Pts++; r.TuVi++; }
            if (b.Pts >= need)
            {
                b.Pts = 0; var (page, thanh) = Jx2Books.LevelUp(b, bookRng, c.LuyenKy); Refresh();
                Log(d.Name + " lên cấp " + Js.Grp(b.Lvl) + (page ? ", thêm một trang phụ lục" : "") + (thanh ? ", lĩnh hội lên " + Js.Grp(b.Thanh) + " thành" : "") + ".", page || thanh ? "good" : "info");
                if (r != null) r.Lv = b.Lvl;
                if (b.Lvl >= Jx2Books.MAX_LV) { if (r != null) r.End = "cuốn đã luyện tới cấp tối đa"; StopMeditate(d.Name + " đã luyện tới cấp tối đa."); }
            }
            Rev++; return Meditating;
        }

        /// <summary>Bật hay tắt luyện kỹ (mỗi cấp tốn gấp đôi, mọi bậc +1). Đang dở một cấp thì điểm đã tích giữ nguyên</summary>
        public void SetLuyenKy(bool on) { if (C.LuyenKy == on) return; C.LuyenKy = on; Rev++; }

        /* ---------------- Khảm và tháo yếu quyết ---------------- */

        /// <summary>Số yếu quyết id đang có trong hành trang (chưa khảm), gồm cả món khóa</summary>
        public double JueHave(double id) => C.Mats == null ? 0 : C.Mats[Jx2Books.JueKey(id)] + C.Mats[Shops.LOCK + Jx2Books.JueKey(id)];

        /// <summary>
        /// Vì sao chưa khảm được yếu quyết id vào cuốn đang mang (hàm 796a0e của server); null là khảm được. Chặn: chưa mang sách, không có
        /// yếu quyết, trùng yếu quyết đã khảm, trùng chiêu loại trừ với một trang khác, khác hệ phái của nhân vật, hết trang
        /// </summary>
        public string JueWhy(double id)
        {
            var j = Jx2Books.Jue(id); if (j == null) return "Không có yếu quyết này.";
            if (JueHave(id) < 1) return "Không có " + j.Name + " trong hành trang.";
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Chưa mang mật tịch.";
            if (j.Branch != null && j.Branch != C.Branch) return j.Name + " là yếu quyết của hệ phái khác.";
            foreach (var x in b.Jue)
            {
                if (x == j.Id) return d.Name + " đã có " + j.Name + ".";
                var o = Jx2Books.Jue(x); if (o != null && j.Excl > 0 && o.Excl == j.Excl) return d.Name + " đã có " + o.Name + " cùng chiêu.";
            }
            if (b.Jue.Count >= b.Pg) return d.Name + " đã hết trang phụ lục.";
            return null;
        }

        /// <summary>Khảm yếu quyết id vào trang trống đầu tiên của cuốn đang mang (nút Khảm, hoặc chuột phải lên yếu quyết)</summary>
        public bool JueInsert(double id)
        {
            if (JueWhy(id) != null) return false;
            var m = C.Mats; string k = Jx2Books.JueKey(id), lk = Shops.LOCK + k;
            if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[k] = m[k] - 1;
            var b = BookWorn; b.Jue.Add(id); Refresh();
            Log("Đã ép " + Jx2Books.Jue(id).Name + " vào phụ lục của " + Jx2Books.Book(b.N).Name + ".", "good"); Rev++; return true;
        }

        /// <summary>
        /// Vì sao chưa tháo được trang page của cuốn đang mang; null là được. keep: dùng Nữ Oa Tinh Thạch, yếu quyết về hành trang;
        /// không keep: dùng Vô Ngấn Thủy, yếu quyết mất
        /// </summary>
        public string JueRemoveWhy(int page, bool keep)
        {
            var b = BookWorn; if (b == null) return "Chưa mang mật tịch.";
            if (page < 0 || page >= b.Jue.Count) return "Trang này còn trống.";
            string tool = keep ? Jx2Books.K_NU_OA : Jx2Books.K_VO_NGAN;
            if (GoodsHave(tool, true) < 1 && GoodsHave(tool, false) < 1) return "Cần " + ItemLooks.Goods(tool).Name + ".";
            return null;
        }

        public bool JueRemove(int page, bool keep)
        {
            if (JueRemoveWhy(page, keep) != null) return false;
            var m = C.Mats; string tool = keep ? Jx2Books.K_NU_OA : Jx2Books.K_VO_NGAN, lk = Shops.MatKey(tool, true), fk = Shops.MatKey(tool, false);
            if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
            var b = BookWorn; double id = b.Jue[page]; b.Jue.RemoveAt(page); Refresh();
            var j = Jx2Books.Jue(id); string name = j?.Name ?? "yếu quyết";
            if (keep) { string k = Jx2Books.JueKey(id); m[k] = m[k] + 1; Log("Đã tháo " + name + " về hành trang.", "good"); }
            else Log("Đã xóa " + name + " khỏi phụ lục.", "info");
            Rev++; return true;
        }

        /* ---------------- Tu Chân Yếu Quyết, Nhân sâm ---------------- */

        static bool BookUsable(string id) => Jx2Books.Usable(id);

        string BookUseWhy(string id) => id == Jx2Books.K_TU_CHAN && C.TuVi >= TuViMax ? "Tu vi đã đầy (" + Js.Grp(TuViMax) + ")." : null;

        /// <summary>Dùng một món Mật Tịch (gọi từ UseGoods sau khi đã trừ món): Tu Chân cộng tu vi tới trần, nhân sâm cộng giờ tọa thiền có hệ số</summary>
        void BookUse(string id)
        {
            var c = C;
            if (id == Jx2Books.K_TU_CHAN)
            {
                double before = c.TuVi; c.TuVi = Math.Min(TuViMax, c.TuVi + Jx2Books.TU_CHAN);
                Log("Đã dùng Tu Chân Yếu Quyết: tu vi +" + Js.Grp(c.TuVi - before) + ".", "good");
            }
            else
            {
                bool dai = id == Jx2Books.K_SAM_DAI;
                if (dai) c.SamDai += Jx2Books.SAM_SEC; else c.SamTieu += Jx2Books.SAM_SEC;
                Log("Đã dùng " + ItemLooks.Goods(id).Name + ": " + Js.Grp(Jx2Books.SAM_SEC / 3600) + " giờ tọa thiền nhanh gấp " + (dai ? "4" : "2") + ".", "good");
            }
        }

        /// <summary>
        /// Đồ Mật Tịch để thử và chụp màn (DevShot "mattich"): cuốn sư môn sơ cấp của nhánh đang theo, luyện tới cấp 37 và mang, ba
        /// yếu quyết cổ điển của nhánh (khảm một), tu vi, Tu Chân Yếu Quyết, Nhân sâm, Nữ Oa Tinh Thạch. Không dùng trong lối chơi
        /// </summary>
        public void TestBooks()
        {
            if (!Jx2Books.Loaded) return;
            var d = Jx2Books.BOOKS.Find(x => x.Grp == "so" && x.Branch == C.Branch) ?? Jx2Books.BOOKS[0];
            if (C.Lvl < d.Lvl) C.Lvl = d.Lvl;
            var b = GainBook(d.Id, false); for (int i = 1; i < 37; i++) Jx2Books.LevelUp(b, bookRng, false); b.Pts = 40; b.Pg = Math.Max(b.Pg, 3);
            C.BookOn = b.Id; GainBook(d.Id + (d.Id % 2 == 1 ? 1 : -1), false);
            int n = 0; foreach (var j in Jx2Books.JUES) if (j.Branch == C.Branch && j.Cls == "pho" && n < 3) { GainJue(j.Id, 1, false); n++; }
            foreach (var j in Jx2Books.JUES) if (j.Branch == C.Branch && j.Cls == "pho") { JueInsert(j.Id); break; }
            C.TuVi = 12000; C.Mats[Jx2Books.K_TU_CHAN] = 3; C.Mats[Jx2Books.K_SAM_DAI] = 1; C.Mats[Jx2Books.K_NU_OA] = 1; C.SamTieu = 5400;
            Refresh(); Rev++;
        }

        /* ---------------- Đại sự kiện sư môn: nguồn sách sư môn sơ cấp ---------------- */

        /// <summary>Khóa c.Mats của bộ đếm đại sự kiện (không đổi hình dạng save)</summary>
        public const string K_EV_DAY = "mt_ev_day", K_EV_N = "mt_ev_n", K_EV_PDAY = "mt_ev_pday", K_EV_PN = "mt_ev_pn";
        /// <summary>Cấp nhận đại sự kiện, xác suất mỗi lần trả việc, số việc trong kỳ mà chưa ra thì kỳ sau chắc có, xác suất ra sách</summary>
        public const double EV_LVL = 50, EV_RATE = 0.03, EV_PITY = 10, EV_BOOK = 0.125, EV_PERIOD = 8;
        /// <summary>Sách phổ thông và Tứ Linh mà đại sự kiện cho khi không ra sách sư môn</summary>
        static readonly int[] EV_PHO = { 64, 65, 66, 60, 63, 61, 62 }, EV_TU_LINH = { 159, 160, 161 };

        /// <summary>
        /// Đại sự kiện sư môn (script factiontasklink_temp.lua của JX2, chủ dự án chọn tính theo ngày ở trang duyệt vòng 1, mục ng-sach).
        /// Mỗi lần trả việc sư môn từ cấp EV_LVL có EV_RATE nhận đại sự kiện, mỗi ngày nhiều nhất một lần; hôm trước làm từ EV_PITY việc
        /// mà chưa ra thì việc đầu hôm nay chắc chắn có. Đại sự kiện xong ngay (game chưa có việc riêng cho nó): EV_BOOK ra một trong hai
        /// cuốn sư môn sơ cấp của nhánh, lần thứ 8 trong kỳ EV_PERIOD ngày chắc chắn ra (JX2: 56 ngày, chia 7 như tuần thành ngày); không
        /// ra thì 80% một cuốn phổ thông, còn lại một cuốn Tứ Linh. Gieo bằng bookRng
        /// </summary>
        void SumonBookEvent()
        {
            var c = C; var m = c.Mats; if (!Jx2Books.Loaded || c.Lvl < EV_LVL || m == null) return;
            double day = Economy.DayOf(c.Epoch); bool sure = false;
            if (m[K_EV_DAY] != day)
            {
                double prev = m[K_EV_N]; m[K_EV_DAY] = day; m[K_EV_N] = 0;
                sure = prev >= EV_PITY && prev < 40;
            }
            if (m[K_EV_N] >= 40) return;
            if (!sure && !(bookRng.Next() < EV_RATE)) { m[K_EV_N] = m[K_EV_N] + 1; return; }
            m[K_EV_N] = 40;
            // Phần thưởng
            if (day - m[K_EV_PDAY] >= EV_PERIOD) { m[K_EV_PN] = 0; m[K_EV_PDAY] = day; }
            double pn = m[K_EV_PN]; bool book = pn == 7 || (pn < 7 && bookRng.Next() < EV_BOOK);
            BookDef got = null;
            if (book)
            {
                var pair = Jx2Books.BOOKS.FindAll(b => b.Grp == "so" && b.Branch == c.Branch);
                if (pair.Count > 0) { got = pair[(int)Math.Min(pair.Count - 1, Math.Floor(bookRng.Next() * pair.Count))]; m[K_EV_PN] = 4; }
            }
            if (got == null)
            {
                m[K_EV_PN] = pn + 1;
                var ids = bookRng.Next() < 0.8 ? EV_PHO : EV_TU_LINH;
                got = Jx2Books.Book(ids[(int)Math.Min(ids.Length - 1, Math.Floor(bookRng.Next() * ids.Length))]);
            }
            if (got == null) return;
            GainBook(got.Id, false);
            Log("Đại sự kiện sư môn: hoàn thành, sư phụ trao " + got.Name + (got.Grp == "so" ? ", mật tịch của môn phái!" : "."), "good");
        }

        /* ---------------- Sinh sách, đổi đồ Mật Tịch kiểu cũ ---------------- */

        /// <summary>Thêm một cuốn mới (sinh bằng bookRng) vào hành trang; trả cuốn vừa thêm</summary>
        public Book GainBook(double n, bool log = true)
        {
            var d = Jx2Books.Book(n); if (d == null) return null;
            if (C.Books == null) C.Books = new List<Book>();
            var b = Jx2Books.Make(d, bookRng, C.NextId++); C.Books.Add(b);
            if (log) Log("Nhận được mật tịch " + d.Name + ".", "good");
            Rev++; return b;
        }

        /// <summary>Cộng n yếu quyết id vào hành trang</summary>
        public void GainJue(double id, double n = 1, bool log = true)
        {
            var j = Jx2Books.Jue(id); if (j == null || !(n > 0)) return;
            string k = Jx2Books.JueKey(id); C.Mats[k] = C.Mats[k] + n;
            if (log) Log("Nhận được " + (n > 1 ? Js.Grp(n) + " " : "") + j.Name + ".", "good");
            Rev++;
        }

        /// <summary>
        /// Đổi đồ Mật Tịch kiểu cũ trong save (trước bản 20) sang đồ JX2 khi bảng đã nạp: yếu quyết cũ yq_&lt;chiêu&gt;_&lt;phẩm&gt; thành
        /// yếu quyết JX2 cổ điển của cùng chiêu (chiêu không có thì thành Tu Chân Yếu Quyết), Tử Tiêu Kiếm Phổ thành Huyền ảnh Mật
        /// tịch cấp 1, Phán Quan Bút Phổ thành Quân Tử Mật tịch. Trả số món đã đổi
        /// </summary>
        int ToJx2Books()
        {
            if (!Jx2Books.Loaded || C.Mats == null) return 0;
            var m = C.Mats; int n = 0; var keys = new List<string>(m.Keys());
            foreach (var k0 in keys)
            {
                bool lk = k0.StartsWith(Shops.LOCK, StringComparison.Ordinal); string k = lk ? k0.Substring(Shops.LOCK.Length) : k0;
                double cnt = m[k0]; if (!(cnt >= 1)) continue;
                if (k.StartsWith("yq_", StringComparison.Ordinal))
                {
                    var parts = k.Split('_'); int sk = parts.Length >= 3 && parts[1].StartsWith("jx") && int.TryParse(parts[1].Substring(2), out var v) ? v : 0;
                    JueDef pick = null;
                    foreach (var j in Jx2Books.JUES) if (j.Excl == sk && (j.Cls == "pho" || j.Cls == "hiem" || j.Cls == "moi") && (pick == null || pick.Cls != "pho")) pick = j;
                    string to = pick != null ? Jx2Books.JueKey(pick.Id) : Jx2Books.K_TU_CHAN; if (lk) to = Shops.LOCK + to;
                    m[to] = m[to] + cnt; m.Delete(k0); n += (int)cnt;
                }
                else if (k == "mt_tu_tieu_kiem_pho" || k == "mt_phan_quan_but_pho")
                {
                    for (int i = 0; i < cnt; i++) GainBook(k == "mt_tu_tieu_kiem_pho" ? 17 : 19, false);
                    m.Delete(k0); n += (int)cnt;
                }
            }
            if (n > 0) Log("Đồ Mật Tịch kiểu cũ đã đổi sang Mật Tịch JX2: " + Js.Grp(n) + " món.", "good");
            return n;
        }
    }
}
