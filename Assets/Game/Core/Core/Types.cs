// Port của src/core/types.ts (trừ union GameEvent, ở GameEvents.cs).
// Union chuỗi của TS (SectId, Slot, Elem…) là string; hằng tiện dùng ở các lớp tĩnh cuối tệp.
// Tên trường PascalCase; bộ ghi JSON dùng CamelCaseNamingStrategy nên tên trong JSON trùng tên của bản web.
using System.Collections.Generic;

namespace LacKiem.Core
{
    // 'tanthu': chưa nhập môn, từ cấp 1 tới khi bái sư ở cấp 10
    // SectId: 'tanthu' | 'thieulam' | 'vodang' | 'ngami' | 'duongmon' | 'ngudoc'
    // Gender: 'nam' | 'nu'
    // AttrId: 'coluc' | 'noinang' | 'thechat' | 'khihai' | 'phanxa' | 'cambien' | 'ychi' | 'mayman'
    // Elem (ngũ hành, cộng Vô hệ cho đòn không mang hệ): 'kim' | 'moc' | 'thuy' | 'hoa' | 'tho' | 'vo'
    // DmgType (loại đòn: ngoại công hay nội công): 'ngoai' | 'noi'
    // Slot: 'weapon' | 'helm' | 'armor' | 'boots' | 'pendant' | 'ring'
    // AffixId: 'atkP' | 'hpP' | 'defP' | 'crit' | 'critD' | 'haste' | 'leech' | 'mpRegen' | 'speed' | 'xpP' | 'goldP' | AttrId
    // WeaponTypeId (loại vũ khí, id ổn định, docs/thiet-ke/trang-bi.md mục 3.4; tên hiển thị ở WEAPON_TYPES trong Data/Equipment.cs):
    //   'short_staff' | 'staff' | 'sword' | 'whisk' | 'crossbow' | 'gu_blade' | 'claw' | 'gu_nest' | 'magnetic_needles' | 'bow' | 'saber'

    /// <summary>
    /// Một cuốn mật tịch JX2 đang sở hữu (save bản 20, Data/Jx2Books.cs): mã cuốn N (0/107/N), cấp 1–99, điểm luyện đã tích trong cấp
    /// hiện tại, bốn dòng hỗ trợ S (phần trăm) và bậc tăng trưởng T, bậc phụ lục A, phẩm chất chiêu Q, thành, số trang, các yếu quyết
    /// đã khảm (id yếu quyết theo thứ tự trang)
    /// </summary>
    public class Book
    {
        public double Id;
        public double N;
        public double Lvl;
        public double Pts;
        public List<double> S;
        public List<double> T;
        public double A, Q, Thanh, Pg;
        public List<double> Jue;
        /// <summary>Chân Võ Bảo Điển gắn khi thăng hoa bằng Quán Thông Quyển (save bản 26, Data/ChanVo.cs); null là cuốn chưa thăng hoa</summary>
        public ChanVo Cv;
    }

    /// <summary>
    /// Chân Võ Bảo Điển trên một cuốn đã thăng hoa (subdata BookAppendix 65537 của server, chan-vo.md mục 2.2): AppendixID theo hệ phái người
    /// chơi lúc thăng hoa (1–22), hệ phái đó (Route), cấp tám tầng L (0 là chưa luyện), bộ đếm trượt bảy tầng F, tầng đang nạp điểm và số điểm
    /// lịch luyện đã nạp cho lần gieo tới (giữ khi đứng dậy như D+0x5C của server)
    /// </summary>
    public class ChanVo
    {
        public double App, Route;
        public List<double> L;
        public List<double> F;
        public double Layer, Pts;
    }

    /// <summary>
    /// Kỷ Yếu Chân Võ 2/114/121–142 (save bản 26): sinh khi dùng Chân Võ Thủ Ký, mang toàn bộ Chân Võ của cuốn ghi sang (item_zhenwushouji.lua);
    /// Id riêng, mã Kỷ Yếu Ky theo hệ phái của cuốn (ChanVoData.KyOf), Chân Võ đã chép
    /// </summary>
    public class CvNote
    {
        public double Id, Ky;
        public ChanVo Cv;
    }

    public class Affix
    {
        /// <summary>AffixId</summary>
        public string K;
        public double V;
        /// <summary>Mã dòng JX2 (Data/Jx2Attrs, bảng item_attribute) của dòng ngẫu nhiên kiểu JX2; null là dòng riêng của game hoặc đồ cũ</summary>
        public string J;
        /// <summary>Cấp dòng 1..7 (dòng kiểu JX2); null ở đồ cũ</summary>
        public double? L;
        /// <summary>Số thứ tự hiệu ứng trong dòng JX2 (dòng có tới 3 hiệu ứng): null là hiệu ứng 1, 1 và 2 là hiệu ứng 2, 3</summary>
        public double? I;
    }

    public class Item
    {
        public double Id;
        /// <summary>Slot</summary>
        public string Slot;
        public double Lvl;
        public double Q;
        public string Name;
        public double Atk;
        public double Def;
        public double Hp;
        public List<Affix> Affix;
        public double Plus;
        /// <summary>Độ bền hiện tại và tối đa; về 0 thì món đồ mất tác dụng tới khi sửa</summary>
        public double Dur;
        public double DurMax;
        /// <summary>Chỉ vũ khí: loại vũ khí (WeaponTypeId), cố định từ lúc sinh ra (save bản 8)</summary>
        public string WeaponType;
        /// <summary>Mã mẫu món JX2 (Data/Jx2Items, "detail_particular"): tên, icon, yêu cầu theo mẫu; null là đồ lớp nền cũ</summary>
        public string T;
        /// <summary>
        /// Chỉ số gốc JX2 của riêng món (docs/thiet-ke/chien-dau-jx2.md mục 4, save bản 22): vũ khí có ngoại công PMin–PMax, nội công
        /// MMin–MMax; mão, áo, hạ y có ngoại phòng PDef, nội phòng MDef. Gieo một lần khi sinh, mỗi số trong [0,9; 1,1] × bảng; chưa
        /// cường hóa (Items.Jx2Of cộng cường hóa)
        /// </summary>
        public double PMin, PMax, MMin, MMax, PDef, MDef;
        /// <summary>Dòng ẩn của Kim Xà (Data/KimXa): rút khi sinh, mở theo cấp dưỡng thành (KimXa.UnlockLv), chưa mở thì không cộng chỉ số; null ở món khác</summary>
        public List<Affix> Hide;
        /// <summary>Món đã khóa: không bày sạp, bot không hỏi mua, không rơi khi chết vì PK; bán cho thương nhân vẫn được. Kim Xà khóa khi mặc</summary>
        public bool? Bind;
        /// <summary>Hạn dùng (ngoại trang, docs/thiet-ke/thoi-trang.md mục 4): mốc hết hạn theo đồng hồ giờ thật Char.Epoch (ms); null là vĩnh viễn</summary>
        public double? Exp;
        /// <summary>Uẩn linh đang thêu trên ngoại trang (idx phối phương ThoiTrang.ULS, docs/thiet-ke/thoi-trang.md mục 8); hiệu ứng nằm ở Affix; null là chưa thêu</summary>
        public double? Ul;
        /// <summary>Kim Xà (Data/KimXa): cấp dưỡng thành (null là 1) và kinh nghiệm đã có của cấp đang nuôi; null ở món khác</summary>
        public double? Fl, Fx;
        /// <summary>Kim Xà đã định hồn (KimXa.DH7, DH10 cộng lại): cường hóa thất bại từ +7 về +7, từ +10 về +10 thay vì về +0; null là chưa</summary>
        public double? Dh;
        /// <summary>Lỗ đá quý (Data/Gem, tối đa 3): 0 chưa đục, 1 đã đục còn trống, loại × 100 + cấp là đá đang khảm; null là món chưa đục lỗ nào</summary>
        public List<double> Gem;
        /// <summary>Giới hạn linh khí của trang bị linh khí (Data/BatQuai, docs/thiet-ke/bat-quai.md); null là món thường, không khảm Linh thạch (Khảm) được</summary>
        public double? Lk;
        /// <summary>Linh thạch (Khảm) đã khảm theo thứ tự khảm (hào 1 dưới cùng, tối đa 3); hiệu ứng có tác dụng của các viên nằm ở Affix; null là chưa khảm</summary>
        public List<HaoSlot> Hao;
        /// <summary>Món Bát Quái đã kích hoạt ở Thần Du Chân Nhân (cờ 0x4000 của engine); null là chưa</summary>
        public bool? Kh;
        /// <summary>Bộ Bát Quái đã hợp ở Công Dã (vật "bộ" 0/100/81xx của JX2, docs/thiet-ke/bat-quai.md mục 9); null là món chưa vào bộ nào</summary>
        public BqSuit Bs;
    }

    /// <summary>
    /// Bộ Bát Quái của một món (bốn món cùng nhóm, mỗi món giữ một bản): mã bộ S (ba_gua_suit), nhóm G (Id của món đầu lúc hợp), các dòng bộ L
    /// (mã dòng J, cấp L, lần lăn R của HaoSlot; P, Lk không dùng) và hiệu ứng có tác dụng A của chúng (cộng khi mặc đủ bốn món cùng nhóm).
    /// Bộ [Vô] (S = BatQuai.VO_SET, chủ dự án chốt 02/01/2027): tên N người chơi đặt, ba dòng quẻ kép tự chọn cấp 8 (J mã dòng của ô
    /// BatQuai.TWIN, P mã TwinCode, R = 1); bộ của bảng thì N null
    /// </summary>
    public class BqSuit
    {
        public double S, G;
        public string N;
        public List<HaoSlot> L;
        public List<Affix> A;
    }

    /// <summary>
    /// Một Linh thạch (Khảm) đã khảm (Linh Thạch của JX2, docs/thiet-ke/bat-quai.md): mã dòng item_attribute J, ô P (0 đầu, 1 áo, 2 vũ khí, 3 quần), cấp
    /// viên L (1..7), linh khí Lk (lẻ là Dương, chẵn là Âm), lần lăn trị số R (0..1, gieo lúc khảm)
    /// </summary>
    public class HaoSlot
    {
        public string J;
        public double P, L, Lk, R;
    }

    public class Stats
    {
        /// <summary>Bản sao nông (mảng, bảng dùng chung với bản gốc, chỉ để đọc)</summary>
        public Stats Clone() => (Stats)MemberwiseClone();
        /// <summary>Tiềm năng cuối theo Attrs.ATTR_IDS: điểm tự phân cộng dòng đồ, bộ đồ (bảng Nhân vật hiện phần cộng thêm); chưa tính điểm khởi đầu theo hệ phái</summary>
        public double[] Pot;
        /// <summary>Ngoại công, nội công (trung bình của khoảng min–max), ngoại phòng, nội phòng (điểm phòng JX2)</summary>
        public double Patk, Matk, Pdef, Mdef, HpMax, MpMax;
        /// <summary>
        /// Khoảng ngoại công, nội công JX2 (docs/thiet-ke/chien-dau-jx2.md): mỗi đòn gieo một số nguyên trong [min, max − 1]. Phần trăm phòng
        /// thủ (0,2 là 20%) giảm cả điểm phòng lẫn sát thương: floor((V − điểm × (1 − p)) × (1 − p) × k)
        /// </summary>
        public double PatkMin, PatkMax, MatkMin, MatkMax, PdefP, MdefP;
        /// <summary>Ngoại công của vũ khí đang cầm (đã cường hóa, trước tiềm năng và phần trăm): phần F% "điểm công vũ khí" của chiêu JX2 (SkillDef.WpnK)</summary>
        public double WpnPMin, WpnPMax;
        /// <summary>
        /// Điểm hộ giáp ngoại công, nội công (lớp phòng thứ tư của JX2, tâm pháp nền 50 hoặc 80): chủ dự án chốt 24/12/2026 trừ thẳng điểm (giả
        /// định, chưa có số đo) ở đòn giữa người với người, sau khi trừ phần xuyên giáp (Buff.ArmorDec) của đối phương
        /// </summary>
        public double PArmor, MArmor;
        /// <summary>Né tránh, chính xác JX2 (8,5 chính xác và 10 né mỗi cấp, 0,85 và 1 mỗi điểm thuộc tính): quái đánh người trúng theo chính xác / (chính xác + né)</summary>
        public double DodgeR, AccR;
        public double Crit, CritD, Haste, Speed, Cdr, ResGain;
        /// <summary>
        /// Tốc thi triển (JX2 state_burst_enhance_rate): rút ngắn thời gian ra chiêu. Haste là tốc đánh (tiềm năng Thân pháp, Linh hoạt và
        /// state_attack_speed_add), chỉ rút ngắn đòn thường (chủ dự án chốt 24/12/2026: tiềm năng không ảnh hưởng tốc xuất chiêu ở mọi phái)
        /// </summary>
        public double Burst;
        public double CcRes, DotRed, HealIn;
        /// <summary>
        /// Tăng hồi phục nội lực nhận được (Khí Hải, chủ dự án đổi 29/12/2026): Game.MpIn nhân 1 + MpHealIn vào nội lực hồi từ thuốc, đan, chiêu, bùa,
        /// hút nội lực, hạ địch, điểm hồi phó bản; không nhân vào hồi tự nhiên mỗi giây. HealIn chỉ còn cho sinh lực (dòng đồ). Quái để 0
        /// </summary>
        public double MpHealIn;
        /// <summary>
        /// Kéo dài thời gian thương dược (dòng đồ "Hiệu quả thương dược", state_medicine_time_increase; chủ dự án chốt 29/12/2026: hiệu quả
        /// thương dược là kéo dài thời gian, không phải tăng lượng hồi): bình hồi dần kéo dài thêm PotDur lần thời gian, hồi mỗi giây giữ nguyên
        /// </summary>
        public double PotDur;
        /// <summary>
        /// Bốn tiềm năng tự phân mới (docs/thiet-ke/tiem-nang.md mục 9, phần): Ý Chí rút ngắn thời gian hiệu ứng xấu mình chịu (CcDur); Linh Thức tăng
        /// tỉ lệ gây hiệu ứng (EffHit: nhân vào xác suất của chiêu, trừ thẳng vào kháng khống chế của mục tiêu), kéo dài hiệu ứng gây ra (EffDur), xuyên
        /// kháng ngũ hành (ResPen). Thân Ảnh cộng vào CritDRes, DodgeR, AccR có sẵn. Quái để 0
        /// </summary>
        public double CcDur, EffHit, EffDur, ResPen;
        /// <summary>Kháng khống chế theo loại từ tâm pháp (cộng với CcRes chung của đồ ở Game.CcResist): choáng, định thân, đánh lui, giảm làm chậm</summary>
        public double CcStun, CcRoot, CcKnock, CcSlow;
        /// <summary>Nội lực gánh sát thương từ tâm pháp (Thiếu Lâm Tu Tâm Pháp; như Buff.MpGuard, MpGuardK của Vô Ngã Tâm Pháp)</summary>
        public double MpGuard, MpGuardK;
        /// <summary>Record&lt;Elem, number&gt;: game.ts đọc theo khóa động (st.res[e])</summary>
        public JsMap<double> Res;
        /// <summary>May Mắn: lên tầng chiêu, rơi đồ, rơi tiền, rơi linh thạch, phẩm chất đồ rơi</summary>
        public double Tier2, Tier3, Drop, LuckGold, Stone, Qual;
        public double Leech, HpRegen, MpRegen, Dr, DotP, XpP, GoldP;
        /// <summary>
        /// Dòng thuộc tính JX2 đợt 7b (phần, 0,1 là 10%): phản đòn (trả lại phần sát thương nhận), xác suất bỏ qua hoàn toàn phòng ngự của
        /// đối phương (Game.Hit), xác suất giảm nửa sát thương nhận, giảm tiêu hao nội lực, chuyển sát thương gây ra thành nội lực; giết địch hồi sinh lực, nội lực (điểm).
        /// Bốn chỉ số đầu còn cộng được từ Buff cùng tên (Game.Mod)
        /// </summary>
        public double Thorns, Pen, HalfDmg, ManaCost, ManaLeech, KillHp, KillMp;
        /// <summary>Sát thương cộng thêm lên quái (NPC), không áp lên đấu thủ lôi đài (Minh Giáo Thích Cốt Ấn)</summary>
        public double NpcP;
        /// <summary>Bỏ qua giảm thọ thương (JX2 state_ignore_enemy_half_damage, Thương Hải Châu): phần trừ vào xác suất giảm nửa sát thương của người bị đánh</summary>
        public double IgnHalf;
        /// <summary>
        /// Dòng JX2 theo công thức engine SO2GameSvrD (Thương Hải Châu, docs/thiet-ke/thuong-hai-chau.md mục 7): phòng thủ bạo kích trừ vào
        /// xác suất bạo kích của người đánh, giảm sát thương bạo kích trừ vào phần cộng thêm của đòn bạo kích (phần); Phá Địch, Vô Cụ (điểm);
        /// kéo dài hỗ trợ tấn công, phòng thủ của chiêu mình thi triển (phần); xác suất miễn dịch phá phòng; phần sát thương giữ lại mỗi ô của
        /// tấn công phạm vi
        /// </summary>
        public double CritDef, CritDRes, PhaDich, VoCu, AtkBuffT, DefBuffT, IgnIgnDef, Spatter;
        /// <summary>Xác suất mỗi đòn bỏ qua hoàn toàn né tránh của đối phương (JX2 state_ignore_dodge: dòng bộ chiến trường; Game.Hit, phần)</summary>
        public double IgnDodge;
        /// <summary>
        /// Thọ thương (Game.Hurt): thời gian gốc (khung), phần giảm thời gian trúng thương (state_fast_recovery), phần tăng xác suất làm
        /// người bị đánh thọ thương (state_retrusive_rate_add "Đánh ngã đối phương")
        /// </summary>
        public double Recover, FastRec, RetrRate;
        /// <summary>Thể lực tối đa (Jx2Combat.STAMINA_BASE × (1 + phần) + điểm; Char.Stamina là thể lực đang có)</summary>
        public double StaminaMax;
        /// <summary>Hỗ trợ mật tịch (dòng đồ JX2 state_add_book_attribute_value): điểm cộng vào mọi dòng hỗ trợ của cuốn đang mang khi tính yếu quyết</summary>
        public double BookAdd;
        /// <summary>Điểm tiềm năng thật theo thứ tự Attrs.ATTR_IDS (đã cộng tiềm năng trên đồ): chiêu theo tiềm năng (SkillDef.AttrK) đọc</summary>
        public double[] Pts;
        /// <summary>
        /// Điểm công, thủ ngũ hành theo thứ tự Attrs.ELEMS (Văn Sức, docs/thiet-ke/van-suc.md mục 3; Chars.VanSucStats): Game.Hit nhân sát thương
        /// theo công thức VNG với Z = tổng mỗi hệ max(0, công người đánh − thủ người bị đánh). null là không có điểm (quái, người không mặc
        /// Văn Sức), coi là 0
        /// </summary>
        public double[] EleAtk, EleDef;
    }

    /// <summary>
    /// Một hiệu ứng kích hoạt theo xác suất trong trận (Game.BuildProcs dựng lại khi đổi đồ, học chiêu): từ dòng đồ JX2 kích hoạt khi
    /// đánh trúng (Data/Jx2Attrs.AddProcs) hoặc chiêu khai báo ở SkillDef.Procs. Kind là kiểu dựng sẵn (poison, slow, atkslow, stun, root,
    /// atkdown; giảm phòng của đối phương: pdefrdown, mdefrdown là tỉ lệ phòng, pdefdown, mdefdown là phần trăm điểm phòng, pdefptdown,
    /// mdefptdown là điểm phòng, defdown là phần trăm điểm phòng cả ngoại lẫn nội, Game.ApplyProc); có Buff mẫu thì dùng Buff đó thay cho
    /// Kind. Cùng Id thì không cộng dồn (Buff mới thay Buff cũ)
    /// </summary>
    public sealed class ProcLine
    {
        public string Kind, Id;
        /// <summary>Trị số của Kind (phần, hoặc số giây với choáng, định thân), xác suất mỗi lần (0..1), thời gian hiệu quả (giây)</summary>
        public double V, Chance, Dur;
        /// <summary>Khi nào kích: "hit" đánh trúng (mặc định khi null), "hurt" bị đánh trúng</summary>
        public string On;
        /// <summary>Lên bản thân (true) hay lên đối phương (false)</summary>
        public bool Self;
        /// <summary>Giãn cách (giây) giữa hai lần tác dụng của cùng một người mang, 0 là không (dòng hút sinh lực, nội lực của Kim Xà: imme_effect_interval)</summary>
        public double Cd;
        /// <summary>Buff mẫu do chiêu khai báo (bản sao gắn lên đối tượng, T = Dur); null thì dựng theo Kind</summary>
        public Buff Buff;
        /// <summary>
        /// Trị số V theo cấp chiêu khai báo (phần tử i là cấp i + 1; JX2 Thích Cốt ấn giảm công 3% tới 15%, Ngũ Độc Đao Pháp tẩm độc theo cấp);
        /// Game.BuildProcs lấy theo cấp đang học. K là điểm cộng thêm vào độc mỗi giây theo tiềm năng của người chơi (như SkillDef.DpsK), KLv là
        /// K theo cấp chiêu (tiềm năng → mảng theo cấp)
        /// </summary>
        public double[] VLv;
        public JsMap<double> K;
        public JsMap<double[]> KLv;
        public ProcLine Clone() => (ProcLine)MemberwiseClone();
    }

    /// <summary>Hiệu ứng có thời hạn trên một actor. SkillDef.Buff, Debuff dùng cùng lớp (Omit&lt;Buff, 't' | 'id' | 'name'&gt;: ba trường đó để null).</summary>
    public class Buff
    {
        public string Id;
        public string Name;
        public double? T;
        public double Dur;
        public bool Good;
        public double? AtkP, DefP, Dr, Haste, Crit, Dodge, Speed;
        /// <summary>Tốc thi triển cộng thêm (JX2 state_burst_enhance_rate: Bắc Đẩu Thất Tinh trận, Hàn Băng Ngưng Huyết ấn); Haste là tốc đánh, chỉ cho đòn thường</summary>
        public double? Burst;
        /// <summary>Điểm phòng ngự ngoại công, nội công và điểm lực đánh cộng thêm khi đang mang (số điểm JX2, trước phần trăm)</summary>
        public double? Pdef, Mdef, Dmg;
        public double? HpRegenP, MpRegenP, Shield;
        /// <summary>
        /// Giới hạn sinh lực tăng thêm (phần) khi đang mang (JX2 state_life_max_percent_add: Bất Diệt Tâm Pháp 14% → 39%, cộng 0,05% mỗi điểm Gân
        /// cốt, trần 90%): Game.HpBuffSync nhân sinh lực tối đa của người mang với 1 + tổng các tăng sức đang có
        /// </summary>
        public double? HpMaxP;
        /// <summary>Thuốc hồi dần (Game.Pots.cs): điểm sinh lực, nội lực hồi mỗi giây trong lúc hiệu ứng còn (TickBuffs cộng)</summary>
        public double? HotHp, HotMp;
        public bool? Stun, Root;
        /// <summary>
        /// Lưới nhốt (Thiên La Địa Võng, JX2 chiêu con 416: vòng 64 rồi 32 vật cản bán kính 300 rồi 200 điểm bản đồ): định thân có Cage là vòng
        /// bán kính Cage ô quanh (CageX, CageY), người bị nhốt đi lại bên trong được, cố ra ngoài thì mỗi nhịp đánh trừ lực đánh của họ vào độ
        /// bền CageHp (lúc gắn cộng CageHpK × Sức mạnh người đặt bẫy, JX2 damage_reserved Z + A × Sức mạnh); hết độ bền thì lưới rách
        /// </summary>
        public double? Cage, CageX, CageY, CageHp, CageHpK, CageT;
        /// <summary>Đang mang liên kết sinh lực (SkillDef.LinkP): phần sát thương chia cho đồng đội trong LinkR ô</summary>
        public double? LinkP, LinkR;
        /// <summary>
        /// Đòn xung kích kế tiếp mạnh thêm phần này (JX2 state_charge_attack_add, Dương Gia Xảo Chiến Quyết 10% → 50%): đòn đầu tiên của chiêu
        /// xung kích (SkillDef.Charge) nhân 1 + ChargeP rồi phần này mất (chủ dự án chốt 24/12/2026: chỉ một đòn kế tiếp)
        /// </summary>
        public double? ChargeP;
        /// <summary>Tỉ lệ phòng ngoại công, nội công cộng thêm (JX2 state_physical_parmor_poi_add, state_magic_parmor_poi_add), kẹp chung trần 95%</summary>
        public double? PdefR, MdefR;
        /// <summary>Xuyên hộ giáp trên người mang (JX2 state_armor_dec, Bá Vương Tạ Giáp 5 → 85 điểm): hộ giáp của họ coi như bớt chừng này điểm</summary>
        public double? ArmorDec;
        /// <summary>Phong tỏa khinh công (state_block_qinggong của JX2, quyền Cái Bang): người mang không thi triển được khinh công</summary>
        public bool? NoQg;
        public double? Slow;
        /// <summary>Giảm tốc ra đòn (0 tới 1): hồi đòn của quái trôi chậm đi theo tỉ lệ này, nên quái đánh thưa hơn (Lạc Sương Kiếm Ý)</summary>
        public double? AtkSlow;
        public double? Dps, Src, Tick;
        public string Color;
        /// <summary>Cộng điểm chính xác (Huệ Nhãn Chú); tăng nội phòng theo phần trăm (La Hán Trận)</summary>
        public double? Acc, MdefP;
        /// <summary>
        /// Điểm ngoại phòng theo phần trăm (âm là giảm: dòng đồ JX2 kích hoạt state_physical_parmor_per_dec "giảm phòng thủ trang bị", chủ dự án
        /// chốt 29/12/2026 tách ngoại, nội); nhân vào điểm ngoại phòng như MdefP nhân vào điểm nội phòng
        /// </summary>
        public double? PdefP;
        /// <summary>Chính xác theo phần trăm (âm là giảm: vũ đạo Linh Miêu Vận làm kẻ địch khó đánh trúng); nhân vào điểm chính xác của người mang</summary>
        public double? AccP;
        /// <summary>Hiệu ứng xấu chỉ dính với xác suất này (0 tới 1), gieo một lần cho mỗi lần tung chiêu; null là luôn dính</summary>
        public double? Chance;
        /// <summary>Tăng sức bật tắt (La Hán Trận): trừ chừng này nội lực mỗi giây, hết nội lực thì tự tắt</summary>
        public double? Drain;
        /// <summary>Khiên chặn đòn bay (Kỳ Môn Thuẫn): đạn của địch chạm người đang mang thì tan, không gây sát thương</summary>
        public bool? Block;
        /// <summary>
        /// Cộng vào Stats cùng tên khi đang mang (phần): phản đòn, bỏ qua phòng ngự, xác suất giảm nửa sát thương nhận, giảm tiêu hao nội lực.
        /// Nhận sát thương nhiều hơn thì dùng Dr âm (Dr −1 là gấp đôi)
        /// </summary>
        public double? Thorns, Pen, HalfDmg, ManaCost;
        /// <summary>
        /// Bỏ qua chừng này phần điểm phòng của mục tiêu ở mọi đòn của người mang (Long Trảo Thủ 45% → 75%): [E] state_ignore_point_defence_per,
        /// KSpecialAttribute::IgnorePointDefencePercent, chắc chắn mỗi đòn và không đụng tỉ lệ phòng; khác Pen là xác suất bỏ qua hết phòng
        /// </summary>
        public double? PtPen;
        /// <summary>Triệt tiêu sát thương ngoại công (Vô Tướng Thần Công): đòn ngoại công trúng người mang bị trừ thẳng vào lượng này tới khi hết</summary>
        public double? PShield;
        /// <summary>Phá ngũ hành phòng ngự (Phá Ma Chú): người dính coi như không thuộc tính, không còn tương khắc hay kháng ngũ hành</summary>
        public bool? NoElem;
        /// <summary>
        /// Nội lực gánh sát thương (Vô Ngã Tâm Pháp): phần MpGuard của mỗi đòn trúng người mang được trừ vào nội lực, mỗi điểm nội lực chặn
        /// MpGuardK sát thương; hết nội lực thì đòn đi qua đủ
        /// </summary>
        public double? MpGuard, MpGuardK;
        /// <summary>Huệ Nhãn Chú (Võ Tông): đang có ô tụ khí mà bị đánh trúng thì xác suất này hồi 1 ô (tốn Skills.QI_BACK_MP nội lực)</summary>
        public double? QiBack;
        /// <summary>
        /// Phòng thủ khi máu thấp (Phụ Kỳ Lệnh, đợt MT3): sinh lực dưới LowHp (phần) thì phòng thủ ngoại công tăng LowDefP, nội công LowMdefP
        /// </summary>
        public double? LowHp, LowDefP, LowMdefP;
        /// <summary>
        /// Hiệu ứng khi người mang bị quái đánh trúng (Túy Mộng Ngâm, Phồn Hoa Mậu, đợt MT3): kẻ đánh bị ngủ với xác suất HurtStun trong
        /// HurtStunDur giây; kẻ đánh bị chậm HurtSlow và giảm công, phòng HurtDown trong HurtDur giây; xác suất HurtHeal hồi Skills.HURT_HEAL
        /// sinh lực; xác suất HurtExtend kéo dài chính buff này thành Skills.HURT_EXTEND giây
        /// </summary>
        public double? HurtStun, HurtStunDur, HurtSlow, HurtDown, HurtDur, HurtHeal, HurtExtend;

        /// <summary>Bản sao nông, thay cho spread { ...b }</summary>
        /// <summary>
        /// Kháng khống chế theo loại trong lúc tăng sức (JX2 state_vertigo_immune, state_fetter_immune, state_knockback_immune,
        /// state_no_affect_per_att_speed): xác suất bỏ choáng, định thân, đánh lui; CcSlow là phần giảm của làm chậm (Game.CcResist)
        /// </summary>
        public double? CcStun, CcRoot, CcKnock, CcSlow;
        /// <summary>
        /// Đổi đòn thường (JX2 state_convert_common_attack: Long Trảo Thủ, Thất Bảo Chiếu Pháp, Quang Minh Bút Pháp): trong lúc tăng sức còn,
        /// đòn thường của người chơi thành chiêu id này ở cấp của chiêu gốc (Id của tăng sức); Game.SkillAt đổi
        /// </summary>
        public string Basic;
        /// <summary>Miễn dịch trạng thái xấu (JX2 state_immune): xác suất bỏ mọi hiệu ứng xấu và đánh lui, 1 là miễn hẳn, không qua trần kháng khống chế</summary>
        public double? Immune;
        /// <summary>
        /// Độc mỗi giây ngoài phần theo lực đánh (Dps): DpsFlat là số điểm cố định (JX2 Z của state_lost_life_per18: Tỏa Tâm Quyết 1200 điểm),
        /// Game.Hit cộng vào Dps lúc gắn; DpsHpP là phần sinh lực tối đa của người mang mất mỗi giây (state_lost_p_life_per18: Vô ảnh Ma Cổ 1%
        /// tới 3%), tính ở mỗi nhịp độc; boss nhận Skills.BOSS_HPP phần (0: chỉ người chơi và quái thường mất máu theo phần trăm)
        /// </summary>
        public double? DpsFlat, DpsHpP;
        /// <summary>
        /// Độc lên quái nhận thêm chừng này lần (JX2 state_lost_life_per18_monster đi kèm state_lost_life_per18: Phong Cổ với quái gấp ba, tức
        /// DpsNpcK 2); Game.Hit nhân lúc gắn khi mục tiêu là quái
        /// </summary>
        public double? DpsNpcK;
        /// <summary>
        /// Chảy máu (JX2 state_bleeding): trạng thái đánh dấu, tự nó không mất máu; Huyết Cổ (NeedBleed) chỉ hút máu khi người mang đang chảy máu,
        /// ấn có Wound kích khi người mang bị chảy máu
        /// </summary>
        public bool? Bleed, NeedBleed;
        /// <summary>Nhịp độc không hạ sinh lực người mang dưới 1 (độc cổ JX2 "không gây tử vong": Độc Cổ, Huyết Cổ)</summary>
        public bool? NoKill;
        /// <summary>Nhịp độc chỉ trừ máu khi người mang đang di chuyển (JX2 state_move_damage_life_per18: Truy Hồn ấn)</summary>
        public bool? MoveOnly;
        /// <summary>Ngủ (JX2 state_sleep): như choáng (đi kèm Stun), bị đánh trúng thì tỉnh; đòn đánh vào người đang ngủ không gieo trúng trượt (Game.Hit)</summary>
        public bool? Sleep;
        /// <summary>
        /// Tê liệt (JX2 state_paralysis, engine SO2GameSvrD KSpecialAttribute::Palsy, bit 0 ô 0xA8): đi kèm Stun như trước; người mang ra đòn thì
        /// Jx2Combat.PALSY_LOSE phần đòn mất (Game.Hit, chủ dự án chốt 30/12/2026)
        /// </summary>
        public bool? Palsy;
        /// <summary>
        /// Tan khi người mang bước đi (JX2 state_move_del_magic: miễn dịch của Tẩy Tủy Kinh, Đả Cẩu Côn Trận, Độ Nguyên Quyết), khi người mang
        /// tung chiêu khác, không tính đòn thường (CastDel: thế đứng Kỳ Môn Thuẫn), khi người mang ra đòn bất kỳ kể cả đòn thường (AtkDel: Độ
        /// Nguyên Quyết "đi hay đánh thì mất")
        /// </summary>
        public bool? MoveDel, CastDel, AtkDel;
        /// <summary>
        /// Ấn chờ (JX2 state_receive_damage_when_get_wound: Hủ Thương ấn chờ 15 giây): người mang bị chảy máu (Buff.Bleed) thì ấn tan và
        /// gắn Wound (độc đã tính sẵn theo người tung lúc đặt ấn)
        /// </summary>
        public Buff Wound;
        /// <summary>
        /// Mất phần sinh lực tối đa mỗi lần người mang tự ra đòn (JX2 state_damage_life_when_doskill: Nguyệt Thực Khúc 7% tới 11,8%, Thi Cổ),
        /// không hạ dưới 1 sinh lực, thủ lĩnh bỏ qua
        /// </summary>
        public double? CastHurt;
        /// <summary>
        /// Phần điểm mỗi lần tự ra đòn, cộng sau phần CastHurt (JX2 state_damage_life_point_when_doskill): CastHurtAtk là hệ số lực đánh của người
        /// tung theo script server (Thi Cổ 30% tới 110%), lõi đổi ra điểm cộng vào CastHurtFlat lúc gắn
        /// </summary>
        public double? CastHurtFlat, CastHurtAtk;
        /// <summary>Bị quái đánh trúng thì kẻ đánh giảm tốc ra đòn chừng này trong HurtDur giây (Phồn Hoa Mậu, Buff.AtkSlow lên kẻ đánh)</summary>
        public double? HurtAtkSlow;
        /// <summary>Phần triệt tiêu cộng thêm mỗi điểm Dẻo Dai (Vô Tướng Thần Công 6 tới 10 lần Gân cốt theo cấp); null là Skills.PSHIELD_PER_THECHAT</summary>
        public double? PShieldK;
        /// <summary>
        /// Hiệu ứng kích hoạt chỉ khi tăng sức còn (Huyễn Thần quyết: cấp 5 đánh trúng 20% làm chậm đòn 30% trong 2 giây, cấp 6 tẩm độc);
        /// Game.GearProcs gieo cùng các dòng đồ. Chance từng dòng theo cấp đặt bằng LvTab "Buff.Procs.&lt;i&gt;.Chance"
        /// </summary>
        public ProcLine[] Procs;
        /// <summary>
        /// Lời nguyền (JX2 state_random_curse: Tâm Cổ): mỗi giây xác suất Curse rơi vào một trạng thái ngẫu nhiên (choáng, ngủ, định thân,
        /// chảy máu) trong CurseDur giây; gieo bằng RNG riêng. CurseT là đồng hồ đếm giây của lõi
        /// </summary>
        public double? Curse, CurseDur, CurseT;
        /// <summary>Tàng hình (Tàn Ảnh Quyết): quái không thấy người mang, đang nhắm thì mất dấu</summary>
        public bool? Stealth;
        /// <summary>Đòn theo phần sinh lực tối đa khi ấn phát (Buff.Wound của Vẫn Thương ấn: 4% → 10% cộng phần Gân cốt); boss nhận Skills.BOSS_HPP phần (0)</summary>
        public double? HitHpPct;
        /// <summary>Tỉ lệ sát thương tối đa (JX2 state_max_damage: Thiên Hỏa Diễm Dương 4% → 8%): đầu trên của khoảng lực đánh tăng chừng này phần</summary>
        public double? MaxDmgP;
        /// <summary>
        /// Huyễn Thần quyết: cấp 1 mỗi đòn mang ngũ hành ngẫu nhiên (RandElem, gieo bằng RNG riêng); cấp 3 chuyển AtkTrans phần sát thương ngoại
        /// công sang tính như nội công (JX2 state_attack_trans 50%); RandElem là xác suất (1 là mọi đòn) để đặt theo cấp bằng LvTab
        /// </summary>
        public double? RandElem, AtkTrans;
        /// <summary>Phần lực đánh mang hiệu quả thuộc tính âm (Huyễn Thần quyết cấp 2: 75%, tính tương khắc theo hệ âm của bảng JX2)</summary>
        public double? YinP;
        /// <summary>Triệt tiêu sát thương nội công (Vạn Tướng Thần Công 500 → 5000 điểm), như PShield cho ngoại công</summary>
        public double? MShield;
        /// <summary>Phong chiêu (JX2 state_block_type: Thiên Âm Trấn Hồn Khúc): người mang không tung được chiêu, chỉ đánh thường; boss không dùng chiêu đặc biệt</summary>
        public bool? Silence;
        /// <summary>Vô địch: không nhận sát thương (Vạn Tướng Thần Công cứ InvEvery giây cho bản thân và đồng đội gần vô địch InvDur giây)</summary>
        public bool? Inv;
        /// <summary>
        /// Tăng sức phát nhịp (Vạn Tướng Thần Công, chiêu con 522): cứ InvEvery giây bản thân và đồng đội trong Skills.PULSE_R ô vô địch InvDur giây,
        /// giảm InvMana phần nội lực tiêu hao trong lúc đó; Aura là id chiêu con dựng ẩn đánh quanh thân cứ AuraEvery giây (chiêu con 523) trong
        /// AuraR ô. PulseT, AuraT là đồng hồ của lõi
        /// </summary>
        public double? InvEvery, InvDur, InvMana, PulseT;
        public string Aura; public double? AuraEvery, AuraR, AuraT;
        /// <summary>
        /// Ngồi vận công hồi độ bền (Bổ Kim Thuật, Bổ Thạch Thuật; JX2 state_weapon_restore_time, state_armor_restore_time): mỗi RepairT giây
        /// hồi 1 độ bền cho vũ khí (RepairSlot "weapon") hoặc món y phục thấp độ bền nhất ("armor": mão, áo, hạ y), tốn 1 Tinh Thiết.
        /// RepairAcc là đồng hồ của lõi (Game.TickRepair)
        /// </summary>
        public string RepairSlot; public double? RepairT, RepairAcc;
        /// <summary>Tan khi người mang bị đánh trúng (ngồi vận công của Bổ Kim, Bổ Thạch: đi, đánh, bị đánh là dừng như tọa thiền)</summary>
        public bool? HurtDel;
        /// <summary>
        /// Thiên Hà Thần Công (JX2 state_poison_perdure_dec, state_non_poison_perdure_add âm): độc và hiệu ứng xấu người khác gây lên người
        /// mang ngắn đi phần này (Game.AddBuff)
        /// </summary>
        public double? InCut;
        /// <summary>
        /// Tử Hà Thần Công (JX2 state_poison_perdure_add, state_non_poison_perdure_add dương): độc, hiệu ứng xấu người mang gây lên đối thủ
        /// và tăng sức người mang tự tung dài thêm phần này
        /// </summary>
        public double? OutExt;
        /// <summary>Thiên Hà, Tử Hà từ thành 6 (JX2 state_assist_effect_add): trị số tăng sức người mang tự tung mạnh thêm phần này, âm là yếu đi</summary>
        public double? AssistK;
        /// <summary>
        /// Triêm Y Thập Bát Điệt, Tứ Linh (JX2 state_knockback_when_lose_hp): bị đánh trúng thì xác suất này đẩy lùi kẻ đánh Skills.KNOCK_HURT ô
        /// (gieo ccRng như xác suất đánh lui của chiêu)
        /// </summary>
        public double? KnockHurt;
        /// <summary>Điểm né cộng thêm (JX2 state_dodge_point_increase của Tứ Linh): cộng vào Stats.DodgeR khi quái đánh người mang</summary>
        public double? DodgePt;
        /// <summary>Xác suất mỗi đòn của người mang bỏ qua hoàn toàn né tránh của đối phương (JX2 state_ignore_dodge: Huệ Nhãn quyết, Thu Minh quyết)</summary>
        public double? IgnDodge;
        public Buff Clone() => (Buff)MemberwiseClone();
        /// <summary>Đặt một trường số theo tên (bảng SkillDef.LvTab "Buff.&lt;tên&gt;"); false là tên chưa hỗ trợ</summary>
        public bool SetNum(string f, double v)
        {
            switch (f)
            {
                case "Dur": Dur = v; break;
                case "AtkP": AtkP = v; break; case "DefP": DefP = v; break; case "Dr": Dr = v; break; case "Haste": Haste = v; break; case "Burst": Burst = v; break;
                case "Crit": Crit = v; break; case "Dodge": Dodge = v; break; case "Speed": Speed = v; break;
                case "Pdef": Pdef = v; break; case "Mdef": Mdef = v; break; case "Dmg": Dmg = v; break;
                case "HpRegenP": HpRegenP = v; break; case "MpRegenP": MpRegenP = v; break; case "Shield": Shield = v; break; case "HpMaxP": HpMaxP = v; break;
                case "Slow": Slow = v; break; case "AtkSlow": AtkSlow = v; break; case "Dps": Dps = v; break;
                case "Acc": Acc = v; break; case "MdefP": MdefP = v; break; case "PdefP": PdefP = v; break; case "AccP": AccP = v; break; case "Chance": Chance = v; break;
                case "Drain": Drain = v; break; case "Thorns": Thorns = v; break; case "Pen": Pen = v; break; case "PtPen": PtPen = v; break; case "HalfDmg": HalfDmg = v; break;
                case "ManaCost": ManaCost = v; break; case "PShield": PShield = v; break; case "MpGuard": MpGuard = v; break;
                case "MpGuardK": MpGuardK = v; break; case "QiBack": QiBack = v; break;
                case "LowHp": LowHp = v; break; case "LowDefP": LowDefP = v; break; case "LowMdefP": LowMdefP = v; break;
                case "HurtStun": HurtStun = v; break; case "HurtStunDur": HurtStunDur = v; break; case "HurtSlow": HurtSlow = v; break;
                case "HurtDown": HurtDown = v; break; case "HurtDur": HurtDur = v; break; case "HurtHeal": HurtHeal = v; break;
                case "HurtExtend": HurtExtend = v; break;
                case "CcStun": CcStun = v; break; case "CcRoot": CcRoot = v; break; case "CcKnock": CcKnock = v; break; case "CcSlow": CcSlow = v; break;
                case "Immune": Immune = v; break;
                case "DpsFlat": DpsFlat = v; break; case "DpsHpP": DpsHpP = v; break; case "DpsNpcK": DpsNpcK = v; break;
                case "CastHurt": CastHurt = v; break; case "HurtAtkSlow": HurtAtkSlow = v; break; case "PShieldK": PShieldK = v; break;
                case "CastHurtFlat": CastHurtFlat = v; break; case "CastHurtAtk": CastHurtAtk = v; break; case "ChargeP": ChargeP = v; break; case "ArmorDec": ArmorDec = v; break; case "PdefR": PdefR = v; break; case "MdefR": MdefR = v; break; case "Cage": Cage = v; break; case "CageHp": CageHp = v; break; case "CageHpK": CageHpK = v; break;
                case "Curse": Curse = v; break; case "CurseDur": CurseDur = v; break; case "MShield": MShield = v; break;
                case "HitHpPct": HitHpPct = v; break; case "MaxDmgP": MaxDmgP = v; break; case "AtkTrans": AtkTrans = v; break; case "RandElem": RandElem = v; break; case "YinP": YinP = v; break;
                case "InvEvery": InvEvery = v; break; case "InvDur": InvDur = v; break; case "InvMana": InvMana = v; break;
                case "AuraEvery": AuraEvery = v; break; case "AuraR": AuraR = v; break;
                case "RepairT": RepairT = v; break; case "InCut": InCut = v; break; case "OutExt": OutExt = v; break; case "AssistK": AssistK = v; break;
                case "KnockHurt": KnockHurt = v; break; case "DodgePt": DodgePt = v; break;
                default:
                    // "Procs.<i>.<Chance|V|Dur>": chép mảng và dòng đó trước khi đặt (bản sao Buff dùng chung mảng với chiêu gốc)
                    if (f.StartsWith("Procs.", System.StringComparison.Ordinal) && Procs != null)
                    {
                        var ps = f.Split('.'); if (ps.Length != 3 || !int.TryParse(ps[1], out int pi) || pi < 0 || pi >= Procs.Length) return false;
                        var arr = (ProcLine[])Procs.Clone(); var q = arr[pi].Clone(); arr[pi] = q;
                        switch (ps[2]) { case "Chance": q.Chance = v; break; case "V": q.V = v; break; case "Dur": q.Dur = v; break; default: return false; }
                        Procs = arr; return true;
                    }
                    return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Số liệu của chiêu kiểu mới ở một mốc cấp chiêu (cấp 20, hoặc cấp 30 của trấn phái); trường để null là giữ như mốc trước.
    /// Cấp ở giữa nội suy tuyến tính (vo-cong.md mục 6, Cấp chiêu).
    /// </summary>
    public class SkillLv
    {
        public double? Range, Radius, Cd, Mp, Cast, Coef, Flat, FlatNpc, HpPct;
        public double? Count, Spread, Ticks, Every, Heal, Push, Drain, MpP, DefAdd, CoefNpc, PushP, HpCost, RayK, ThornsIgnore, WpnK;
        /// <summary>Sát khí mỗi lần tung ở mốc này (SkillDef.Sk)</summary>
        public double? Sk;
        public Buff Buff, Debuff, Debuff2;
        public JsMap<double> Passive, PassiveK;
        public JsMap<double> AttrK, DpsK, BuffK, DebuffK;
    }

    /// <summary>
    /// Mô tả chiêu JX2 theo cấp (Data/SkillDescJx2.cs sinh từ cột EffectDesc của client): mỗi dòng có chỗ trống {i} ứng với Toks[i];
    /// SkillText.Jx2Lines điền số ở cấp đang xem bằng tiềm năng của người xem
    /// </summary>
    public sealed class SkillDesc { public string[] Lines; public DescTok[] Toks; }

    /// <summary>
    /// Trị số một chỗ trống theo cấp (phần tử i là cấp i + 1, cấp cao hơn mảng lấy phần tử cuối): Z số cố định, X phần trăm lực đánh thường,
    /// K mỗi điểm tiềm năng cộng thêm (khóa tiềm năng của game: coluc, thechat, phanxa, noinang, cambien), T chữ chọn sẵn theo cấp,
    /// Dec là số có phần lẻ (đã chia khung ra giây); không có Dec thì bỏ phần lẻ như client JX2 (Bút pháp 89,8 điểm ghi 89)
    /// </summary>
    public sealed class DescTok { public double[] Z, X; public JsMap<double[]> K; public string[] T; public bool Dec; }

    /// <summary>Một nhịp của đòn nhiều nhịp (SkillDef.Beats)</summary>
    /// <summary>
    /// Một nhịp của đòn nhiều nhịp (SkillDef.Beats): mốc At, hệ số lực đánh K; KA nhân phần theo tiềm năng (AttrK), KF nhân phần cộng thẳng
    /// (Flat, FlatNpc) của riêng nhịp này (Lạc Hoa Quyết: nhát tiếng tiêu không có phần cộng, hai nhát Điêu mạnh 0,72 × Linh hoạt)
    /// </summary>
    public sealed class Beat
    {
        public double At, K, KA = 1, KF = 1;
        public Beat(double at, double k = 1, double ka = 1, double kf = 1) { At = at; K = k; KA = ka; KF = kf; }
        public Beat Clone() => (Beat)MemberwiseClone();
    }

    /// <summary>
    /// Tầng chiêu (chiêu phụ của JX2) khi lên tầng nhờ May Mắn (Stats.Tier2, Tier3): tên tầng, hệ số đòn nhân thêm K, hiệu ứng xấu cộng vào
    /// hiệu ứng của chiêu (trường có giá trị thì đè lên)
    /// </summary>
    public sealed class SkillUp
    {
        public string Name; public double K = 1; public Buff Debuff;
        /// <summary>
        /// Tầng cộng thẳng sát thương mỗi nhát (JX2 thức tầng có damage_life Z lớn hơn thức gốc: Tích Dương Kiếm Khí +3000), đẩy lùi (ô) ở
        /// nhịp tầng; All là tầng thay cả loạt (K, Flat, hiệu ứng áp mọi nhịp, như Mãn Thiên Hoa Vũ, Cà Sa Phục Ma), không thì chỉ nhịp cuối
        /// </summary>
        public double Flat, Push; public bool All;
        /// <summary>
        /// Tầng cộng phần tiềm năng mỗi nhát (AttrK: Thiếu Âm Quyết tầng 2 Thân pháp, Linh hoạt +2 mỗi điểm), lực đánh lấy mức tối đa thay vì gieo
        /// (MaxAtk, state_maximumattack: Nhập Ma Cầu Phật), phá phòng cộng thêm (DefAdd: Đại Tu Di Chưởng), đánh lan quanh mục tiêu SplashK lần
        /// hệ số đòn trong SplashR ô (Tụ Lãm Càn Khôn)
        /// </summary>
        public JsMap<double> AttrK; public bool MaxAtk; public double DefAdd, SplashK, SplashR;
        /// <summary>Tầng nhân phần theo công vũ khí (SkillDef.WpnK) chừng này lần: Khu Xà Côn Pháp tầng 2 F 125% so với 100%, Phần Cầm Chử Hạc Quyết</summary>
        public double WpnMul;
        /// <summary>Tầng của chiêu tăng sức: trường có giá trị đè lên tăng sức của chiêu (Vô Sắc Vô Không: triệt tiêu 15000, Quang Minh Bút Pháp tầng 2 kéo dài 300 giây)</summary>
        public Buff Buff;
        /// <summary>Hiệu ứng xấu riêng của tầng, thời gian riêng, gắn thêm bên cạnh hiệu ứng gốc (Kim Chử Trấn Ma định thân 10 giây cộng Phá Ma Chú 60 giây)</summary>
        public Buff Extra;
        public SkillUp Clone() => (SkillUp)MemberwiseClone();
        /// <summary>
        /// Chiêu con của tầng có gieo trúng trượt không (cột UseAR của chiêu con JX2, như SkillDef.UseAR; Liên Xạ Thuật 735 gieo, chiêu con 759 thì
        /// không): nhịp tầng dùng cờ này thay cho cờ của chiêu (Game.ResolveBeat, Game.UpDef)
        /// </summary>
        public bool UseAR = true;
        /// <summary>Xác suất lên tầng theo cấp chiêu của JX2 (phần tử i là cấp i + 1, cấp cao hơn mảng lấy phần tử cuối); null là 0. Lõi cộng thêm May Mắn</summary>
        public double[] P;
        public double At(double lv) => P == null || P.Length == 0 ? 0 : P[System.Math.Max(0, System.Math.Min(P.Length, (int)lv) - 1)];
    }

    // SkillKind: 'strike' | 'nova' | 'bolt' | 'blast' | 'dash' | 'buff' | 'heal' | 'summon' | 'passive'
    public class SkillDef
    {
        public string Id;
        /// <summary>SectId</summary>
        public string Sect;
        /// <summary>Nhánh (BranchDef.Id); null là chiêu kiểu cũ của phái chưa làm lại, dùng chung cả phái</summary>
        public string Branch;
        /// <summary>Chiêu cuối (trấn phái): đòi danh vọng Points.FAME_ULT</summary>
        public bool Ult;
        /// <summary>
        /// Chiêu mật tịch (đợt MT3): không học ở sư phụ, có khi mang cuốn mật tịch dạy nó và cuốn đã lĩnh hội từ 1 thành; cấp chiêu bằng
        /// số thành (Game.SyncBookSkills ghi vào Char.Skills), cất sách là mất
        /// </summary>
        public bool Book;
        /// <summary>
        /// Cấp chiêu tối đa của chiêu kiểu mới (20, trấn phái 30). Có giá trị thì số liệu ở các trường thường là cấp 1, Hi là cấp 20,
        /// Top là cấp 30, và chiêu đi theo luật mới: học miễn phí, lên cấp tốn kinh nghiệm và tiền. Null là chiêu kiểu cũ (tối đa 10).
        /// </summary>
        public double? Max;
        public SkillLv Hi, Top;
        /// <summary>Nhãn vai trò (vo-cong.md mục 7): aoe, single, control, buff, defense, mobility, trap, stealth…</summary>
        public string[] Tags;
        /// <summary>Tác dụng Yếu Quyết ở 100% hỗ trợ, chỉ để hiện; có tác dụng khi làm Mật Tịch</summary>
        public string Yq;
        public string Name;
        public string Desc;
        /// <summary>SkillKind</summary>
        public string Kind;
        public double Unlock;
        /// <summary>
        /// Cấp nhân vật cần cho từng cấp chiêu (phần tử k − 1 là cấp chiêu k), lấy từ script sư phụ JX2 (Tools/Jx2Gen/jx2learn.py);
        /// null thì Skills.NeedLvl tính theo Unlock như cũ
        /// </summary>
        public double[] Lv;
        /// <summary>Chiêu phải học trước: id chiêu → cấp tối thiểu (script sư phụ JX2). ReqAny: chỉ cần một trong số đó, không thì cần đủ</summary>
        public JsMap<double> Req;
        public bool ReqAny;
        public double Range, Radius, Cd, Mp, Cast, Coef;
        /// <summary>
        /// Trị số cộng thẳng mỗi đòn (JX2 damage_life Z, "lực tấn công 1900") và phần chỉ cộng khi đánh NPC (damage_life_monster Z);
        /// Coef là X% của chiêu chia 100, nhân với lực đánh đã gieo (docs/thiet-ke/chien-dau-jx2.md mục 3)
        /// </summary>
        public double? Flat, FlatNpc;
        /// <summary>
        /// Sát thương theo phần sinh lực tối đa của mục tiêu (JX2 imme_life_percent_damage), chỉ khi đánh người: người chơi, bot giang hồ,
        /// quân chiến trường, đấu thủ lôi đài; đánh quái thì JX2 dùng FlatNpc. Vẫn nhân hệ số PK như mọi đòn giữa người với người
        /// </summary>
        public double? HpPct;
        /// <summary>Số mục tiêu tối đa mỗi nhịp (JX2 missle_damage_num): chiêu quanh thân, vùng chọn, vùng theo nhịp đánh N kẻ gần nhất</summary>
        public double? MaxHit;
        /// <summary>
        /// Đòn kết khi vùng ở điểm nhắm của chiêu hết hạn (Vạn Kiếm Hóa Vũ Trận: Linh Kiếm khổng lồ giáng xuống, chiêu con JX2 1900): id chiêu
        /// con dựng ẩn, đánh quanh tâm vùng bằng số liệu của nó ở cấp của chiêu này
        /// </summary>
        public string EndSkill;
        /// <summary>
        /// Chiêu hai bước (Tàn Ảnh Quyết): bấm lần đầu thì tàng hình Stealth giây (60, 90, 120 theo cấp), vô địch StealthInv giây đầu, không tốn
        /// nội lực, không hồi chiêu; bấm lần nữa khi đang tàng hình thì hiện ra ra đòn, mất tàng hình
        /// </summary>
        public double? Stealth, StealthInv;
        /// <summary>
        /// Điệu cổ vũ (Thiên Hỏa Diễm Dương): chiêu tăng sức tung ra thì múa Ticks × Every giây như vũ đạo (khóa người múa, trừ Drain nội lực mỗi
        /// giây), mỗi nhịp gắn tăng sức cho bản thân và đồng đội trong Radius ô
        /// </summary>
        public bool DanceBuff;
        /// <summary>
        /// Trận kỳ đeo sau lưng (Phụ Kỳ Lệnh, chủ dự án chốt 24/12/2026: cờ đổi theo trận vừa lập): id trận → id chiêu cờ dựng ẩn (Kim Tỏa Trận →
        /// Kim Tỏa Trận Phụ Kỳ 1119…). Tung chiêu này một lần thì đeo cờ tới hết phiên; cờ là hệ của trận người chơi lập gần nhất, cứ
        /// Skills.FLAG_EVERY giây tỏa tăng sức của chiêu cờ (ở cấp của trận đó) cho mình và đồng đội trong FlagR ô
        /// </summary>
        public JsMap<string> Flags; public double? FlagR;
        /// <summary>Tăng sức tung lên cả đồng đội trong chừng này ô (Độ Nguyên Quyết: JX2 450 điểm bản đồ, 7,5 ô)</summary>
        public double? AllyR;
        /// <summary>
        /// Liên kết sinh lực tổ đội (JX2 state_team_life_link, Đả Cẩu Côn Trận chiêu con 530 từ cấp 6): nhịp đầu gắn liên kết LinkDur giây lên
        /// người tung và đồng đội trong LinkR ô; ai mang liên kết bị đánh thì LinkP phần sát thương chia đều cho đồng đội còn sống trong LinkR ô
        /// </summary>
        public double? LinkP, LinkR, LinkDur;
        /// <summary>Chiêu xung kích (JX2 Type 20: lao tới rồi ra chiêu theo sau; Bôn Lang, Đảo Hải, Bích Nguyệt Phi Tinh, Liên Hoàn Toàn Long Thương)</summary>
        public bool Charge;
        /// <summary>Đòn của chiêu bỏ qua phần phản đòn của mục tiêu (JX2 damage_ignore_rebound_per: Xả Thân Quyết 25% → 100%)</summary>
        public double? ThornsIgnore;
        /// <summary>
        /// Phần trăm ngoại công vũ khí cộng vào mỗi đòn (JX2 damage_factor_f, "điểm công vũ khí × F"): Khu Xà Côn Pháp 100%, Đả Cẩu Bổng Pháp 40% →
        /// 100%, Phần Cầm Chử Hạc Quyết chỉ có phần này 550% trở lên. Lõi lấy trung bình ngoại công vũ khí (Stats.WpnPMin, WpnPMax), chiêu lấy
        /// lực đánh tối đa thì lấy mức tối đa; nhân phần nhịp như phần tiềm năng
        /// </summary>
        public double? WpnK;
        /// <summary>
        /// Dòng nhịp thứ hai của cầm khúc (Thiên Âm Trấn Hồn Khúc: luồng cầm khí thẳng phía trước, chiêu con JX2 525): cứ StreamEvery giây phóng
        /// một luồng xuyên thấu theo số liệu chiêu con, chỉ từ cấp StreamFrom
        /// </summary>
        public string Stream; public double? StreamEvery, StreamFrom;
        /// <summary>
        /// Đạn đang bay cứ SubEvery giây phóng SubCount mũi con (Bá Vương Tường Phụng Tiễn: mao tiễn, chiêu con JX2 556; 0 mũi cấp 1–5, 4 → 16
        /// mũi cấp 6–20): mũi con có đạn thật tỏa vòng quanh đạn mẹ, bay theo tốc, quãng của chiêu con SubSkill, số liệu chiêu con ở cấp của chiêu
        /// này (26/12/2026, như JX2; SubR không còn dùng)
        /// </summary>
        public string SubSkill; public double? SubEvery, SubCount, SubR;
        /// <summary>Hiệu ứng xấu chỉ gắn ở nhịp cuối của đòn nhiều nhịp (JX2 thức 2 mới có: Đạt Ma Võ Kinh 30% choáng 2 giây)</summary>
        public bool DebuffLast;
        /// <summary>
        /// Nổ cương thi của chính mình (Thi Bộc Đại Pháp, JX2 imme_npc_corpse_clear "khiến cương thi phát nổ"; chủ dự án báo 02/01/2027 chiêu nổ
        /// không cần xác thi): chỉ tung được khi có thú gọi ra còn sống, vụ nổ đặt ở con gần chỗ nhắm nhất, con đó mất (Skills.NEED_PET)
        /// </summary>
        public bool NeedPet;
        /// <summary>Thời gian ra chiêu không chịu tốc đánh (JX2 BurstSpeed âm: trảo Long Trảo Thủ)</summary>
        public bool NoHaste;
        /// <summary>Vùng bám người của chiêu tan khi người ra chiêu bước đi (JX2 state_move_del_magic của chiêu con miễn dịch: Tẩy Tủy Kinh, Đả Cẩu Côn Trận)</summary>
        public bool MoveStop;
        /// <summary>Tung chiêu thì giải trừ mọi hiệu ứng xấu trên người (JX2 damage_dispell_type: Hỗn Độn Đấu Phách)</summary>
        public bool Cleanse;
        /// <summary>Nội lực tiêu hao theo phần nội lực tối đa (JX2 cost_mana_percent: Yên Vũ Mê Li 4%), cộng với Mp</summary>
        public double? MpP;
        /// <summary>Tốn phần sinh lực tối đa của bản thân khi tung (JX2 cost_life_percent: Thiên Kiếp Phần 5%, Vẫn Thương ấn 4% tới 10%), không hạ dưới 1</summary>
        public double? HpCost;
        /// <summary>
        /// Phá phòng (JX2 damage_attack_enemy_def_add: Đại Tu Di Chưởng 1 tới 4): sát thương nhân 1 + DefAdd × số phần trăm tỷ lệ phòng của mục tiêu
        /// </summary>
        public double? DefAdd;
        /// <summary>Hệ số cộng thêm khi đánh quái (JX2 damage_life_monster X%: Linh Miêu Vận 60% tới 150%), cùng tỉ lệ nhịp với Coef</summary>
        public double? CoefNpc;
        /// <summary>Xác suất đánh lui mỗi nhịp vùng (JX2 xác suất của imme_knockback: Mị Hoa 40% tới 100%); null là luôn đánh lui</summary>
        public double? PushP;
        /// <summary>Xác suất đòn này bỏ qua hoàn toàn điểm và tỷ lệ phòng (phần, cộng với Stats.Pen; từ 1 là luôn bỏ qua: Thiếu Âm Quyết)</summary>
        public double? Pen;
        /// <summary>Xác suất đòn này bỏ qua hoàn toàn né tránh của mục tiêu (phần, cộng với Stats.IgnDodge: Yêu quyết Bá Hoàng Đoạn, Game.JueIgnore)</summary>
        public double? IgnDodge;
        /// <summary>
        /// Đòn của chiêu có gieo trúng trượt không: cột UseAR của settings/skill/skills.txt server JX2 (engine SO2GameSvrD nạp vào m_params[0xE],
        /// ô trống là 1; hàm nhận đòn 0x5B5083 bỏ hẳn bước gieo khi cột là 0). Chủ dự án chốt làm theo engine ngày 30/12/2026: false thì đòn luôn
        /// trúng, không qua né, bùa né (Toái Kim Tiễn 741). Lấy theo chiêu JX2 gây sát thương thật của dạng gốc (Tools/Jx2Gen/gen_skills.py); nhịp
        /// tầng dùng SkillUp.UseAR của chiêu con. Chiêu không có trong skills.txt (Tân Thủ, chiêu dựng riêng của quái, phó bản) giữ true
        /// </summary>
        public bool UseAR = true;
        /// <summary>Lực đánh luôn lấy mức tối đa (tầng chiêu SkillUp.MaxAtk đặt cờ này lên bản sao lúc lên tầng)</summary>
        public bool MaxAtk;
        /// <summary>
        /// Luồng kiếm tỏa sau vụ nổ (Rays): hệ số luồng so với hệ số nổ (RayK; Bát Quái Kiếm Khí 220 → 400 so với 400 → 700), mốc tỏa theo
        /// phần thời gian thi triển (RayAt); tầng chiêu không nhân luồng (JX2 tầng chỉ thay thức nổ)
        /// </summary>
        public double? RayK, RayAt;
        /// <summary>
        /// Phần thời gian thi triển tới mốc phát chiêu; null là 0,45 như mọi đòn của người chơi. Chiêu vận công dài (niệm ấn khoảng
        /// 2 giây rồi phát, chủ dự án chốt 18/12/2026) đặt mốc muộn hơn. Director, binh khí bay, động tác đọc cùng giá trị này.
        /// </summary>
        public double? Impact;
        /// <summary>Chiêu dựng tường (Huyền Vũ Kiếm Trận): chiều dài tường (ô). Tường đặt ở điểm nhắm, vuông góc hướng ra chiêu</summary>
        public double? Wall;
        /// <summary>
        /// Chiêu nổ rồi tỏa kiếm (Địa Ninh Huyền Âm Kiếm): số luồng kiếm chia đều 360 độ quanh tâm nổ và quãng bay của mỗi luồng (ô, tính
        /// từ tâm nổ). Luồng kiếm xuyên thấu, mang sát thương và hiệu ứng xấu của chiêu
        /// </summary>
        public double? Rays, RayLen;
        /// <summary>
        /// Chiêu bắn nối nhau trên một đường thẳng (Thiên Thanh Thuần Dương Kiếm): Gap là số giây giữa hai luồng liên tiếp của cùng một
        /// đòn; Finish là hệ số nhân sát thương của dải lửa quét cuối (bán kính gấp đôi, xuyên thấu), null là không có dải cuối
        /// </summary>
        public double? Gap, Finish;
        /// <summary>
        /// Quãng bay của đạn tính theo số lần tầm tung chiêu (Tích Dương Kiếm Khí: 2, kiếm bay xa gấp đôi tầm tung, kể cả ra ngoài màn
        /// hình); null thì đạn bay Range + 1,2 ô như cũ
        /// </summary>
        public double? Fly;
        /// <summary>Chiêu bắn kèm thế đứng (Kỳ Môn Thuẫn): còn thế đứng thì cứ chừng này giây lại bắn thêm một loạt như lúc bấm</summary>
        public double? Volley;
        /// <summary>
        /// Đẩy lùi (Thái Thanh Kiếm Khí): viên đạn cuối của loạt đẩy kẻ địch nó trúng lùi theo hướng bay tối đa chừng này ô, dừng
        /// trước ô chặn; boss không bị đẩy
        /// </summary>
        public double? Push;
        /// <summary>
        /// Đạn nổ khi chạm (Dương Gia Toái Kim Tiễn, chủ dự án 28/12/2026): chạm kẻ địch hay vật cản thì nổ, mọi kẻ địch trong chừng này ô quanh
        /// chỗ nổ (tâm là mục tiêu trúng) ăn đòn và bị đẩy lùi Push ô ra xa tâm (mục tiêu ở tâm lùi theo hướng bay); null là đạn đánh một mục tiêu.
        /// Người chơi ảo dùng chiêu cũng nổ như người chơi (Game.ProjBlast xét theo phe của đạn)
        /// </summary>
        public double? Blast;
        /// <summary>Đẩy lùi theo từng nhịp của đòn nhiều nhịp (Cà Sa Phục Ma: nhịp đầu 1 ô, nhịp sau 1,5 ô); có thì thay cho Push</summary>
        public double[] PushBeats;
        /// <summary>
        /// Chuỗi liên chiêu Võ Tông theo JX2 (FormerSkillID, skill_cast_effect_time): After là các chiêu phải vừa ra ngay trước (một trong số
        /// đó, cửa sổ còn mở); Link là số giây cửa sổ chiêu này mở cho chiêu nối sau, tính từ lúc dứt động tác
        /// </summary>
        public string[] After; public double? Link;
        /// <summary>Tầng 2, tầng 3 của chiêu (SkillUp); null là chiêu không lên tầng</summary>
        public SkillUp[] Ups;
        /// <summary>Cấp của bản chiêu theo cấp (Skills.At đặt, 1 tới Max); 0 là bản gốc hay chiêu kiểu cũ. Gieo tầng từng kích đọc cấp ở đây (Game.KichUp)</summary>
        public int AtLv;
        /// <summary>
        /// Chiêu triệu hồi kiếm (Vạn Kiếm Quy Tông): số thanh kiếm và bán kính tìm địch quanh điểm nhắm (ô). Mỗi thanh lao tới một kẻ
        /// địch, đâm Ticks lần cách nhau Every giây, mỗi lần gây sát thương trong bán kính Radius quanh kẻ địch đó
        /// </summary>
        public double? Swords, Seek;
        /* ---------- Võ Tông (docs/thiet-ke/mon-phai/thieu-lam.md mục 6) ---------- */
        /// <summary>Số ô tụ khí chiêu tiêu; null là chiêu không dùng tụ khí</summary>
        public double? Qi;
        /// <summary>
        /// Số ô sát khí một lần tung (chiêu trấn phái, JX2 cost_momentum; bảng từng cấp ở LvTab "Sk", Data/SatKhi.cs, Sim/Game.SatKhi.cs); null là
        /// chiêu không tiêu sát khí. Chiêu có Sk không tốn nội lực và không có hồi chiêu như server (Cd chỉ là mức tối thiểu của lõi)
        /// </summary>
        public double? Sk;
        /// <summary>Ràng buộc ngựa của JX2 (HorseLimit): 1 chỉ đánh khi đi bộ, 2 chỉ đánh khi đang cưỡi (Dương Gia); null là sao cũng được</summary>
        public double? Horse;
        /// <summary>
        /// Tầng trong chuỗi liên chiêu (1 tới 4). Chiêu tầng 2 trở lên chỉ tung được khi vừa phát động chiêu tầng ngay dưới và cửa sổ
        /// nối chiêu (Skills.CHAIN_WIN) còn chạy; null là chiêu ngoài chuỗi
        /// </summary>
        public double? Chain;
        /// <summary>
        /// Đòn nhiều nhịp: mỗi nhịp phát ở At (phần thời gian thi triển) với hệ số Coef × K. Có Beats thì Impact phải bằng At của nhịp
        /// đầu (Director lấy mốc trúng từ Impact)
        /// </summary>
        public Beat[] Beats;
        /// <summary>
        /// Bẫy JX2 (Đường Môn, chủ dự án 22/12/2026): đặt quanh người trong Skills.TRAP_NEAR ô, nằm chờ Skills.TRAP_LIFE giây; kẻ địch
        /// chạm vào (trong Radius) thì bẫy kích một lần lên mọi kẻ địch trong Radius (Coef, Debuff) rồi tan. Count là số bẫy tối đa
        /// của chiêu này cùng lúc, đặt thêm thì bẫy cũ nhất mất. Tung quanh thân, không cần mục tiêu
        /// </summary>
        public bool Trap;
        /// <summary>
        /// Xung kích JX2 (Dương Gia thương): lao tới ngay từ đầu đòn, không vận chiêu, tới mốc Impact thì tới nơi (hoặc dừng sớm khi
        /// đâm vào kẻ địch, vật cản) rồi ra đòn theo sau. Shot: đòn theo sau là đạn bay thẳng phía trước Shot ô (đầu sói của Bôn Lang
        /// Thương), trúng tối đa Count kẻ địch (null là mọi kẻ địch trên đường); null thì đánh quanh chỗ tới
        /// </summary>
        public bool Rush;
        public double? Shot;
        /// <summary>Lùi người về sau chừng này ô trong lúc ra chiêu, vẫn quay mặt về phía trước, dừng trước ô chặn (Xảo Chiến Quyết: 3 ô)</summary>
        public double? Hop;
        /// <summary>
        /// Đòn kết khi vùng bám người của chiêu hết hạn (Bích Nguyệt Phi Tinh Thương, chủ dự án 23/12/2026: 3 giây bão kích rồi Phi Tinh
        /// Quyết): ném thương vào kẻ địch gần nhất trong tầm, hệ số bằng hệ số mỗi nhịp của vùng nhân Throw
        /// </summary>
        public double? Throw;
        /// <summary>
        /// Mũi bắn ra không thẳng tắp (độ): mỗi lần tung có 1 tới 3 mũi (đòn nhiều nhịp, mỗi nhịp một mũi) chệch ngẫu nhiên trong ± Wobble độ
        /// so với hướng nhắm (Liên Xạ Thuật 15 độ, chủ dự án chốt 24/12/2026), các mũi khác bay thẳng
        /// </summary>
        public double? Wobble;
        /// <summary>
        /// Tốc bay của đạn (ô mỗi giây) theo bảng đạn JX2: Speed (điểm mỗi khung) × 18 ÷ 60 điểm một ô (tên Dương Gia 120–150 điểm ra 36–45 ô
        /// mỗi giây, phượng Bá Vương 80 ra 24); null là Skills.PROJ_V (chủ dự án chốt 26/12/2026: tốc đạn theo bảng đạn thay 13 ô chung)
        /// </summary>
        public double? Speed;
        /// <summary>
        /// Quạt mũi (MisslesForm 2 của JX2, Liên Xạ Thuật): FanN hướng chia đều trong góc Fan độ quanh hướng nhắm; mỗi nhịp một mũi vào một
        /// hướng chưa dùng, thứ tự ngẫu nhiên (MissleGenerateOrder 3); thay cho Wobble
        /// </summary>
        public double? Fan; public int FanN;
        /// <summary>Tường mũi (MisslesForm 0 của JX2, Lưu Quang Tuyệt Ảnh Tiễn): Count mũi xếp hàng ngang vuông góc hướng bắn, cách nhau Lane ô, bay song song</summary>
        public double? Lane;
        /// <summary>
        /// Tường mũi rải theo nhịp (Lưu Quang Tuyệt Ảnh Tiễn): nhịp k lệch ngang ((k − 1) mod m − (m − 1) / 2) × LaneStep ô với m = Lane ÷ LaneStep,
        /// nên các nhịp liền nhau lấp kín tường làn cách LaneStep như MisslesForm 0 của JX2 (mỗi mũi một làn, ra ở khung ngẫu nhiên)
        /// </summary>
        public double? LaneStep;
        /// <summary>Trong lúc vùng bám người của chiêu này còn, người ra chiêu không tung được chiêu nào khác (Bích Nguyệt Phi Tinh Thương bão kích)</summary>
        public bool Hold;
        /// <summary>Đòn strike chỉ trúng mục tiêu (La Hán Quyền, Ca Diệp Thoái, Long Trảo Thủ); không thì trúng mọi quái trong cung trước mặt</summary>
        public bool Single;
        /// <summary>Đòn strike hình quạt: góc mở (độ) và tầm bằng Radius (Vi Đà Quyền); null là cung mặc định của strike</summary>
        public double? Arc;
        /// <summary>Nhích về phía mục tiêu tối đa chừng này ô ở nhịp đầu, dừng cách mục tiêu 1 ô (Ca Diệp Thoái)</summary>
        public double? Lunge;
        /// <summary>Kéo mục tiêu về sát người ra đòn (Long Trảo Thủ); boss không bị kéo</summary>
        public bool Pull;
        /// <summary>Chiêu vận tụ khí (Thất Bảo Thần Chiếu Tâm Pháp): mỗi lần thi triển xong một nhịp thì +1 ô, tự lặp tới khi đầy hoặc bị ngắt</summary>
        public bool Gather;
        /// <summary>Chiêu đòn thường thay thế (Buff.Basic trỏ tới): không học được, không nằm trong bộ chiêu, không hồi chiêu, không chia ATK_SPEED lúc nạp</summary>
        public bool BasicSub;
        /// <summary>Tăng sức bật tắt (La Hán Trận): tung lần nữa lúc đang bật thì tắt; Drain là nội lực trừ mỗi giây khi đang bật</summary>
        public bool Toggle;
        /// <summary>Kỹ năng huyệt cuối mạch Kinh mạch (Data/KinhMach.SKILL_DEFS): cấp bằng tầng huyệt, không học ở sư phụ, dùng qua Game.KmSkillUse</summary>
        public bool Km;
        /// <summary>
        /// Vũ đạo JX2 (Thúy Yên Vũ Tiên, rà soát 22/12/2026): chiêu nova có vùng theo nhịp là điệu múa bám người, mỗi lúc một điệu (múa điệu
        /// mới thì điệu cũ dừng), trừ Drain nội lực mỗi giây, hết nội lực thì dừng. Đặt trên chiêu buff (Đoạn Vân Quyết) thì là ngưng mọi điệu
        /// đang múa rồi mới tăng sức
        /// </summary>
        public bool Dance;
        /// <summary>
        /// Cầm khúc ngồi tấu (Nga My Tục Gia, chủ dự án 23/12/2026; đi cùng Dance): tung thì ngồi xuống Skills.SIT_IN giây rồi tấu đủ
        /// Ticks × Every giây (không chia theo tốc đánh), mỗi nhịp đánh kẻ địch quanh thân, người đứng yên (State "song"); bước đi, ra
        /// lệnh khác, choáng, định thân, hết nội lực thì khúc dừng. Lõi ở Sim/Game.Song.cs, Game.Playing là khúc đang tấu
        /// </summary>
        public bool Sit;
        /// <summary>Bị động chỉ có tác dụng khi đang cầm loại vũ khí này (WEAPON_TYPES; Thiếu Lâm đao pháp, côn pháp); null là mọi vũ khí</summary>
        public string Weapon;
        /// <summary>
        /// Hệ số theo tiềm năng (JX2 damage_factor_a..e, "hiệu quả liên quan …"): khóa tiềm năng (Attrs.ATTR_IDS) → hệ số đòn cộng thêm
        /// cho mỗi điểm tiềm năng của người ra đòn, mỗi nhát. DpsK cùng cách cho độc mỗi giây (Debuff.Dps). Null là không theo tiềm năng
        /// </summary>
        public JsMap<double> AttrK, DpsK;
        /// <summary>
        /// Tâm pháp có trị số theo thuộc tính (JX2 a..e của state_damage_point, state_o_defence_point_add…, "hiệu quả liên quan đến Thân
        /// pháp"): khóa "&lt;chỉ số&gt;.&lt;tiềm năng&gt;" → điểm cộng thêm mỗi điểm tổng thuộc tính. Chỉ số: dmg (lực đánh, vào cả ngoại công lẫn
        /// nội công như dòng điểm sát thương), pdef, mdef (điểm phòng), acc (điểm chính xác)
        /// </summary>
        public JsMap<double> PassiveK;
        /// <summary>
        /// Tăng sức có trị số theo thuộc tính của người tung (Kim Chung Tráo: điểm phòng ngự ngoại công bằng 25% tới 70% Gân cốt): cùng
        /// khóa như PassiveK, lõi cộng vào Buff.Dmg, Pdef, Mdef, Acc lúc tung chiêu (Game.BuffAttr)
        /// </summary>
        public JsMap<double> BuffK;
        /// <summary>
        /// Đòn có các nhịp do Linh Điêu đánh (Thúy Yên Linh Nữ): các nhịp sau nhịp thứ PetFrom chỉ đánh khi Linh Điêu còn sống, và Linh Điêu
        /// lao tới cạnh mục tiêu; Điêu chết thì chỉ còn đòn tiếng tiêu
        /// </summary>
        public double? PetFrom;
        /// <summary>Hồi theo phần trăm sinh lực tối đa (Hoàn Thần Thuật: 20%); có thì chiêu heal hồi đúng chừng này thay cho công thức theo công</summary>
        public double? HealP;
        public double? Drain;
        /// <summary>
        /// Số mũi mỗi loạt của chiêu bolt. Không nguyên là số mũi trung bình mỗi nhịp của chiêu rải mũi theo thời gian (MissleGenerateOrder 6
        /// của JX2, Lưu Quang Tuyệt Ảnh Tiễn: 18 → 36 mũi mỗi mũi một khung riêng trong 36 khung, chia 9 nhịp thành 2 → 4 mũi): nhịp k bắn
        /// floor(k × Count) − floor((k − 1) × Count) mũi, nên cả lần tung đúng floor(số nhịp × Count) mũi như server
        /// </summary>
        public double? Count;
        public double? Spread;
        public bool? Pierce;
        public double? Ticks, Every;
        public bool? Follow;
        public double? Heal;
        public Buff Buff;
        public Buff Debuff;
        /// <summary>
        /// Hiệu ứng xấu thứ hai có xác suất riêng (Chance), gieo mỗi lần trúng, đi kèm Debuff (JX2 ghi xác suất riêng cho từng trạng thái: Tĩnh
        /// Dạ Tư giảm công luôn dính, ngủ 6% tới 10%; Phong Cổ mất máu luôn dính, chảy máu 70% tới 100%). Gắn với Id "&lt;chiêu&gt;+"
        /// </summary>
        public Buff Debuff2;
        /// <summary>
        /// Hiệu ứng xấu theo tiềm năng của người tung (JX2 a..e của trạng thái xấu: Bạo Sát Kình giảm phòng thêm 0,1% mỗi điểm Linh hoạt):
        /// khóa "&lt;trường Buff&gt;.&lt;tiềm năng&gt;" → lượng cộng vào trường đó mỗi điểm tiềm năng (âm là giảm), "&lt;trường&gt;.cap" là trần trị
        /// tuyệt đối của trường sau khi cộng; Game.Hit cộng lúc gắn Debuff. Trường: DefP, AtkP, AccP, Acc, Slow, AtkSlow
        /// </summary>
        public JsMap<double> DebuffK;
        /// <summary>Loại đòn (DmgType); mặc định theo phái</summary>
        public string Dmg;
        public string Elem;
        /// <summary>Partial&lt;Record&lt;'atkP' | 'hpP' | 'defP' | 'crit' | 'critD' | 'haste' | 'leech' | 'mpRegen' | 'hpRegenP' | 'dotP', number&gt;&gt;; char.ts duyệt bằng Object.entries</summary>
        public JsMap<double> Passive;
        /// <summary>
        /// Trị số tâm pháp theo đúng từng cấp của JX2 (khóa như Passive, phần tử i là cấp i + 1): có thì Skills.At lấy thẳng số này thay cho
        /// nội suy cấp 1 tới Hi (Dương Gia Cung Tâm Pháp: tốc đánh 15, 17, 19, 21, 23, 26 … 35%)
        /// </summary>
        public JsMap<double[]> PassiveLv;
        /// <summary>
        /// Trị số đúng từng cấp của JX2 cho mọi loại chiêu (Tools/Jx2Gen/gen_skills.py lv_tab; chủ dự án 24/12/2026): khóa là tên trường
        /// ("Coef", "Mp", "Cast", "Buff.Haste", "Debuff.Slow", "AttrK.cambien", "Passive.hpP"…), phần tử i là cấp i + 1. Chỉ ghi trường nào
        /// lệch đường thẳng cấp 1 tới Hi; Skills.At đặt đè lên số nội suy (Skills.SetLv)
        /// </summary>
        public JsMap<double[]> LvTab;
        /// <summary>Ghi chú chỗ game đổi so với JX2 (chủ dự án chốt), bảng Võ công in thêm một dòng dưới mô tả chiêu</summary>
        public string Note;
        /// <summary>
        /// Mô tả tâm pháp theo từng dòng EffectDesc của client JX2 (chủ dự án 24/12/2026: bảng Võ công phải ghi đúng mô tả và hiệu quả từng
        /// tầng như JX2). "{0}" thay bằng LineVals[i] ở cấp đang xem; dòng mở đầu "?" thì ẩn khi số đó bằng 0; LineOn[i] false là dòng game
        /// chưa có cơ chế, bảng ghi thêm "chưa có tác dụng". Null là bảng in theo các khóa Passive như cũ
        /// </summary>
        public string[] Lines;
        public double[][] LineVals;
        public bool[] LineOn;
        public string Fx;
        public string Color;
        public string Icon;
        /// <summary>Hiệu ứng kích hoạt theo xác suất khi chiêu đang học và dùng được (bị động, tâm pháp): Game.BuildProcs gom cùng dòng đồ</summary>
        public ProcLine[] Procs;

        /// <summary>Bản sao nông (Skills.At dựng số liệu theo cấp chiêu từ đây)</summary>
        public SkillDef CloneDef() => (SkillDef)MemberwiseClone();
    }

    /// <summary>Trang bị đang mặc, rút gọn cho việc vẽ: [bậc theo cấp đồ 1 đến 5, phẩm chất 0 đến 4]; mảng hai phần tử</summary>
    public class Gear
    {
        public double[] Weapon;
        /// <summary>Bao Tay (vũ khí loại gauntlet) đeo trên hai tay thay cho binh khí bay: cùng [bậc, phẩm chất] với Weapon; null khi cầm loại khác</summary>
        public double[] Hands;
        public double[] Armor;
        /// <summary>Quần (ô thêm ngày 19/12/2026); renderer chưa đọc, lưới quần 3D làm ở phần sau</summary>
        public double[] Pants;
        public double[] Helm;
        public double[] Boots;
        public double? Pendant;
        public double? Ring;
        /// <summary>Mảnh hình JX2 của món đang mặc ở từng ô (ItemTpl.Look); null là ô trống hoặc món không có hình</summary>
        public string HelmLook, ArmorLook, PantsLook, WeaponLook;
        /// <summary>
        /// Mảnh của đồ thật ở ô nón, áo, quần khi ngoại trang đang đè (Chars.LookOf, docs/thiet-ke/thoi-trang.md mục 3): renderer lùi về mảnh này
        /// khi tủ mảnh ngoại trang chưa có mảnh *Look; null là không có ngoại trang đè ô đó
        /// </summary>
        public string HelmBase, ArmorBase, PantsBase;
        /// <summary>Tay cầm vũ khí (ItemTpl.Hand): 0 tay phải, 1 tay trái, 2 hai tay</summary>
        public double Hand;
        /// <summary>
        /// Trang sức đeo hông đang đeo ở ô ts_dau, ts_lung, ts_chan (mã món detail_particular, TrangSuc.HINH); null là ô trống hay nút "Hiển thị
        /// ngoại trang" đang tắt (Chars.LookOf)
        /// </summary>
        public string OrnDau, OrnLung, OrnChan;
    }

    public class Look
    {
        /// <summary>'human' | 'beast' | 'spider' | 'snake' | 'ghost' | 'scorpion' | 'worm'</summary>
        public string Body;
        public string C1, C2, C3;
        public double? Scale;
        public string Hat;
        /// <summary>Nhân vật nữ; kiểu tóc 0 đến 2, chỉ có tác dụng khi mũ không che tóc</summary>
        public bool? Female;
        public double? HairStyle;
        public string Weapon, Hair, Skin;
        public bool? Tusk, Stripes, Bear, Beard;
        /// <summary>Chỉ người chơi có: ngoại hình đổi theo trang bị; không có món vũ khí thì tay không</summary>
        public Gear Gear;
        /// <summary>Khoá model 3D; người chơi là ao&lt;bậc áo&gt; (ao0 khi chưa mặc áo). Có file assets/models tương ứng thì renderer 3D dùng model</summary>
        public string Model;
        /// <summary>Màu linh mạch (người chơi đã bái sư)</summary>
        public string Aura;
        /// <summary>Loài muông thú chibi (renderer 3D); không có thì dựng người. fur: màu lông riêng, thay màu mặc định của loài</summary>
        public string Species, Fur;
        /// <summary>Bộ tranh nhân vật 2,5D riêng (id NPC, quái trong src/char25/data.ts); không có thì dùng bộ C0 theo giới tính</summary>
        public string Rig;
    }

    public class MobDef
    {
        public string Id;
        public string Name;
        public Look Look;
        public double Hp, Atk, Spd, Range, AtkCd;
        public double Xp;
        public bool? Boss;
        public string Proj;
        public double Aggro;
        /// <summary>'slam' | 'summon' | 'poison' | 'frost' | 'blood'</summary>
        public string Special;
        public string Elem;
        public string Dmg;
        public double? PdefK, MdefK;
        /// <summary>Điểm công, thủ ngũ hành theo hệ (thứ tự Attrs.ELEMS) của mẫu server JX2 (npc_wuxing); null là không có điểm</summary>
        public double[] EleAtk, EleDef;
        /// <summary>
        /// Bạo kích, bạo thương, chống bạo kích, chống bạo thương (cột npcs.txt, điểm; mỗi điểm 1%) và Phá Địch, Vô Cụ (NPC_INIT của script
        /// khởi tạo) của mẫu server JX2 (Tools/Jx2Gen/gen_npcs.py); Game cộng vào Stats của quái
        /// </summary>
        public double CritPt, CritDmg, AntiCrit, AntiCritD, PhaDich, VoCu;
        /// <summary>Thọ thương: thời gian gốc (khung, cột recover_time của mẫu; mặc định 17 như Jx2Combat.HURT_FRAMES) và giảm thời gian trúng thương (%, chiêu bị động 635…)</summary>
        public double Recover = 17, FastRec;
    }

    public class CampDef
    {
        public string Mob;
        public double Lvl;
    }

    public class MapBoss
    {
        public string Mob;
        public double Lvl;
        public double Respawn;
    }

    public class MapDef
    {
        public string Id, Name, Desc;
        public double Min, Max, Size, Seed;
        public string Theme;
        public List<CampDef> Camps;
        public MapBoss Boss;
        public bool? Town;
        /// <summary>Thành thị gần nhất: về thành, hồi sinh, trả việc (the-gioi-v2.md); bỏ trống là "lacha"</summary>
        public string Hub;
        /// <summary>'thanh' (thành thị) | 'ngoai' (ngoại thành, dã ngoại) | 'dong' (hang động) | 'phai' (đất môn phái)</summary>
        public string Kind;
        /// <summary>Bộ hình riêng của map (nền, cây cỏ) khi khác Theme; Theme vẫn quyết định cách sinh vật cản</summary>
        public string Skin;
    }

    // QuestLine (dòng nhiệm vụ, nhiem-vu.md mục 3; truy nã giữ cấu trúc riêng trong Char.bounty): 'main' | 'sect' | 'side' | 'daily'
    // và của thế giới mở rộng (nhiem-vu-v2.md): 'arc' (chuỗi cốt truyện) | 'world' (nhiệm vụ thế giới)
    // StepKind (kiểu bước, nhiem-vu.md mục 4): 'kill' | 'collect' | 'talk' | 'reach' | 'interact' | 'defend' | 'elite' | 'sect'
    // | 'give' (nộp Need món hàng Item ở c.Mats cho NPC Npc) | 'level' (luyện tới cấp Need; Map là nơi gợi ý luyện, có thể trống)
    // | 'choose' (chọn một trong Opts ở NPC Npc, Game.Choose; vòng A0 của nhiem-vu-jx2.md) | 'battle' (thắng Need trận chiến trường
    // Nhạn Môn Quan, đếm khi Game.EndBattle báo phe mình thắng)
    public class QuestStep
    {
        /// <summary>StepKind</summary>
        public string Kind;
        /// <summary>số con cần hạ, số vật cần thu hoặc điều tra, số đợt cần canh</summary>
        public double Need;
        /// <summary>map làm bước này; quái cần hạ, rơi vật phẩm hoặc kéo tới khi canh; NPC cần gặp</summary>
        public string Map, Mob, Npc;
        /// <summary>thu vật phẩm: tên vật và tỉ lệ rơi mỗi con; nộp vật phẩm ('give'): id món hàng (ItemLooks.GOODS_LOOKS, c.Mats)</summary>
        public string Item;
        public double? Rate;
        /// <summary>tới nơi, điều tra, canh giữ, thủ lĩnh: tên vật (hoặc tên thủ lĩnh) trên map và chỗ đặt: quanh bãi quái `near`, 'boss' là quanh hang boss, bỏ trống là quanh cổng vào</summary>
        public string Obj, Near;
        /// <summary>bước gặp người: lời NPC; các bước khác: lời kể khi xong bước</summary>
        public string Say;
        /// <summary>Bước chọn ('choose'): các lựa chọn, theo thứ tự hiện ở hội thoại NPC (cái đầu là mặc định của auto khi không gắn phe)</summary>
        public List<QuestOpt> Opts;
        /// <summary>Chỉ làm bước này khi đã chọn lựa chọn có Id này (QuestOpt.Id, ở bất kỳ việc nào); chọn khác hay chưa chọn thì bỏ qua bước</summary>
        public string If;
        /// <summary>Danh vọng cộng ngay khi xong bước, số cố định theo server (Points.FixedFame: việc có số này không vào lượt chia SplitQuestFame)</summary>
        public double Fame;
    }

    /// <summary>Một lựa chọn của bước 'choose' (ví dụ Thiên Môn Trận bước 120: theo Liêu hay theo Tống)</summary>
    public class QuestOpt
    {
        /// <summary>Id duy nhất trong mọi nhiệm vụ: chọn rồi thì ghi c.Mats["qchon_" + Id] = 1 (Game.Picked), không đổi hình dạng save</summary>
        public string Id;
        /// <summary>Chữ trên nút chọn; lời NPC khi chọn (có thể trống)</summary>
        public string Label, Say;
        /// <summary>
        /// Phe chiến trường gắn với lựa chọn (Points.SIDE_*): đã có phe (c.Side) thì chỉ chọn được đúng phe đó; chưa có thì chọn là gia nhập
        /// phe này luôn (Game.ChooseSide, một lần duy nhất). Trống là lựa chọn không dính phe
        /// </summary>
        public string Side;
        /// <summary>Danh vọng cộng ngay khi chọn, số cố định theo server</summary>
        public double Fame;
        /// <summary>Tiền (Đồng) nhận ngay khi chọn, số Earn của server (Trịnh Quán Chi đoạn 7: nhận 25 vàng của Đổng Già La hay từ chối lấy danh vọng)</summary>
        public double Gold;
    }

    public class QuestDef
    {
        public string Id;
        /// <summary>QuestLine</summary>
        public string Line;
        public string Name;
        /// <summary>NPC giao (và nhận trả khi To trống)</summary>
        public string Giver;
        /// <summary>NPC nhận trả khi khác người giao (việc đưa thư của JX2: nhận ở Dã Tẩu, trả ở Triệu Diên Niên); trống là Giver</summary>
        public string To;
        public double Lvl;
        /// <summary>lời giao, lời khi trả</summary>
        public string Text, Done;
        public List<QuestStep> Steps;
        public double Xp, Gold;
        /// <summary>
        /// Danh vọng khi trả: Points.SplitQuestFame chia theo cấp nhiệm vụ lúc nạp bảng, không đặt tay. Việc có danh vọng cố định
        /// (Points.FixedFame: FameFix hay bước có Fame) thì lượt chia bỏ qua, Fame = FameFix (trống là 0)
        /// </summary>
        public double Fame;
        /// <summary>
        /// Danh vọng cố định khi trả, đúng số server (chủ dự án chốt 28/12/2026: việc JX2 mới lấy số server từng bước, không đi qua
        /// SplitQuestFame; 23 việc JX2 cũ giữ số chia như trước). Null là việc chia theo cấp như cũ
        /// </summary>
        public double? FameFix;
        public double? ItemQ;
        /// <summary>tinh thiết, số bình thuốc sinh lực (phẩm cấp hợp cấp hồi) khi trả</summary>
        public double? Iron, Pots;
        /// <summary>
        /// Các món JX2 cùng tặng khi trả (mã mẫu Jx2Items, mỗi lệnh AddItem của server một phần tử): mỗi phần tử là "mẫu nam|mẫu nữ" hay một mẫu
        /// chung, nhận đủ mọi phần tử (khác Tpl chỉ chọn một món); ngoại trang vào túi bằng ThoiTrang.Make, món khác bằng Items.FromTpl, đều khóa
        /// (Game.QuestGiftTpls, GiveQuestGifts). Việc có Gift mà Xp để 0 thì không nhận thưởng chung (Quests không tự đặt kinh nghiệm, tiền, tinh
        /// thiết, thuốc), như chuỗi nhập môn chỉ tặng áo, mũ phái
        /// </summary>
        public string[] Gift;
        /// <summary>Nhiệm vụ phải trả xong trước mới nhận được (chuỗi cốt truyện, nhiem-vu-v2.md); bỏ trống là không cần</summary>
        public string After;
        /// <summary>
        /// Việc thứ hai phải trả xong trước (hai nhánh chạy song song rồi hợp lại: chuỗi Tây Bắc, Tôn Phương Nhân chỉ đưa phương thuốc giả khi
        /// nhánh Côn Lôn đã xong, TASK_XB_ID_02 = 21); bỏ trống là không cần. Game.AfterWait xét cả After lẫn After2
        /// </summary>
        public string After2;
        /// <summary>
        /// Món JX2 tặng khi trả (khóa mẫu Jx2Items, như give_zb_award của server): Game.QuestTpl chọn món hợp giới tính, vũ khí thì hợp loại vũ khí
        /// của nhánh; bỏ trống là không có
        /// </summary>
        public string[] Tpl;
        /// <summary>Mật tịch tặng khi trả (số mật tịch Jx2Books, như AddItem(0,107,n) của server); bỏ trống là không có</summary>
        public double? Book;
        /// <summary>Chỉ nhận được khi đang ở phái này (id SECTS), như chuỗi nhập môn của từng phái (QuestsJx2NhapMon); null là mọi phái</summary>
        public string Sect;
        /// <summary>Tên chuỗi để gom trong sổ nhiệm vụ (ví dụ "Ba phong thư"); bỏ trống là không thuộc chuỗi</summary>
        public string Arc;
    }

    /// <summary>Điểm { x, y } (đường đi, chỗ sinh, điểm tới trấn)</summary>
    public class Pt
    {
        public double X, Y;
        public Pt() { }
        public Pt(double x, double y) { X = x; Y = y; }
    }

    public class Actor
    {
        public double Id;
        /// <summary>'player' | 'mob' | 'pet'</summary>
        public string Kind;
        public string Name;
        public double Lvl;
        public double X, Y, Px, Py, Dir, R;
        public double Hp, Mp;
        public Stats St;
        public List<Buff> Buffs;
        /// <summary>'idle' | 'move' | 'cast' | 'dead'</summary>
        public string State;
        public double StateT, CastDur;
        /// <summary>Chiêu actor đang ra đòn (đồng đội, bot, đấu thủ, boss thế giới): hồi chiêu của nó đứng yên tới khi dứt động tác (Game.CdTick)</summary>
        public string CastId;
        public List<Pt> Path;
        public double Target;
        public Look Look;
        public double AtkCd, Moved;
        public MobDef Def;
        public Pt Home;
        public double? Camp;
        public bool? Elite, Returning;
        public double? Life, SpecialCd, Repath, Tele, Flash;
        /// <summary>
        /// Hệ số sinh lực tối đa đang nhân theo tăng sức (Buff.HpMaxP, Game.HpBuffSync) và bộ chỉ số đã nhân: St bị dựng lại (khác HpBuffSt) thì
        /// coi như chưa nhân. Không lưu
        /// </summary>
        public double HpBuffK = 1;
        public Stats HpBuffSt;
    }

    /// <summary>Vật nhiệm vụ trên map: chỗ cần tới, vật cần điều tra, chỗ cần canh. Chỉ có khi người chơi đang làm bước cần nó</summary>
    public class QObj
    {
        public double Id;
        public string Quest;
        public double Step;
        /// <summary>'reach' | 'interact' | 'defend' | 'elite'</summary>
        public string Kind;
        public string Name;
        public double X, Y, T;
        /// <summary>thủ lĩnh: id con quái đã gọi ra</summary>
        public double? Mob;
    }

    public class Drop
    {
        public double Id;
        public double X, Y;
        public Item Item;
        public double? Money, LsK, Iron, HpPot, MpPot, PotT;
        /// <summary>Linh thạch (không khóa). Chưa nguồn rơi nào sinh ra; hiện chỉ lệnh thử Game.TestDrops dùng để soi hình đồ rơi</summary>
        public double? LsT;
        public string Mat;
        /// <summary>Id tranh riêng của món rơi (trái của Bồ Đề Rụng Vàng); chỉ để vẽ, phần thưởng vẫn theo các trường tiền, linh thạch</summary>
        public string Art;
        /// <summary>Trái của cây bot giang hồ: id bot chủ cây (người chơi nhặt là hôi trái, Game.GiangHo.Tree.cs); null là đồ thường</summary>
        public string Owner;
        public double T;
    }

    public class Projectile
    {
        public double Id;
        public double X, Y, Vx, Vy, Left;
        public double Owner;
        public SkillDef Skill;
        public double Coef;
        public bool Pierce;
        public List<double> Hit;
        public string Fx, Color;
        public bool Friendly;
        public double R;
        /// <summary>Số giây còn phải chờ trước khi đạn rời chỗ bắn (đạn bắn nối nhau, SkillDef.Gap); đang chờ thì chưa bay, chưa xét trúng</summary>
        public double Delay;
        /// <summary>Dải lửa quét cuối của chiêu bắn nối nhau (SkillDef.Finish), để phần hình vẽ khác luồng thường</summary>
        public bool Wave;
        /// <summary>Đồng hồ phóng mũi con của đạn (SkillDef.SubSkill), giây còn lại tới lần phóng sau</summary>
        public double SubT;
        /// <summary>Số ô đẩy lùi kẻ địch bị viên đạn này trúng (SkillDef.Push); 0 là không đẩy</summary>
        public double Push;
        public double? Wall;
        /// <summary>Đạn xuyên trúng tối đa chừng này kẻ địch, sau đó vẫn bay hết quãng nhưng không đánh nữa (đầu sói của Bôn Lang Thương); 0 là không giới hạn</summary>
        public int Max;
    }

    public class Zone
    {
        public double Id;
        public double X, Y, R, T, Dur, Every, Next;
        public double Owner;
        public SkillDef Skill;
        public double Coef;
        public string Fx, Color;
        public bool Friendly;
        public double? Follow;
        /// <summary>Vùng bám theo một con quái (kiếm của Vạn Kiếm Quy Tông): id con quái; nó chết thì vùng đứng lại ở chỗ cuối</summary>
        public double? Chase;
        /// <summary>
        /// Vùng dạng tường (SkillDef.Wall): đoạn thẳng tâm (X, Y), nửa dài R, chạy theo (Wx, Wy); (Nx, Ny) là pháp tuyến (hướng ra chiêu).
        /// HitAt: lần cuối mỗi quái bị tường đánh (theo T của vùng)
        /// </summary>
        public bool Wall;
        public double Wx, Wy, Nx, Ny;
        public Dictionary<double, double> HitAt;
        /// <summary>Bẫy đang nằm chờ (SkillDef.Trap): kích một lần khi kẻ địch chạm vào rồi tan; Dur là thời gian nằm chờ</summary>
        public bool Trap;
    }

    /// <summary>Id phái (SectId)</summary>
    public static class SectIds
    {
        public const string Tanthu = "tanthu", Thieulam = "thieulam", Vodang = "vodang", Ngami = "ngami", Duongmon = "duongmon", Ngudoc = "ngudoc";
    }

    /// <summary>Ô trang bị (Slot)</summary>
    public static class Slots
    {
        public const string Weapon = "weapon", Helm = "helm", Armor = "armor", Pants = "pants", Boots = "boots", Pendant = "pendant", Ring = "ring";
    }
}
