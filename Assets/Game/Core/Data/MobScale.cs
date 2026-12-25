// Độ cứng của quái trên thang JX2 (chủ dự án 25/12/2026: quái bãi luyện công quá yếu dù vượt cấp, cả máu lẫn lực đánh; "bổ sung hệ số
// tăng dần theo cấp, 3 hệ số cho Máu, Tốc đánh, Lực tay"). Thang quái JX2 (Jx2Combat.MobAt) ở cấp 10 tới 20 mỏng so với sinh lực, phòng
// thủ người chơi: phòng thủ JX2 trừ thẳng điểm nên quái cấp 16 (công 27–35) đánh người có 52 ngoại phòng chỉ còn 1 sát thương mỗi đòn,
// còn người chơi hạ nó trong 3 đòn. MOB_HARD cũ (Data/World.cs) không còn nhân vào máu, công từ khi đổi sang thang JX2.
namespace LacKiem.Data
{
    public static class MobScale
    {
        /// <summary>
        /// Mốc hệ số theo cấp quái: giữa hai mốc nội suy tuyến tính, trước mốc đầu và sau mốc cuối giữ nguyên. Tân Thủ (tới cấp 8) giữ thang
        /// JX2; đủ mức ở cấp 30 rồi giữ. Máu nhân sinh lực, Lực tay nhân công min–max (trước khi trừ phòng thủ), Tốc đánh chia thời gian giữa
        /// hai đòn. Số chọn để quái cấp 16 gần lại độ cứng của MOB_HARD cũ (khoảng 1.400 máu, công 80–100), chỉnh theo sim 64 giờ
        /// </summary>
        public static readonly (double Lv, double K)[] HP = { (8, 1), (18, 2.5), (30, 3) };
        public static readonly (double Lv, double K)[] ATK = { (8, 1), (18, 3), (30, 3.5) };
        public static readonly (double Lv, double K)[] SPD = { (8, 1), (18, 1.25), (30, 1.4) };
        /// <summary>Trùm chỉ nhận phần này của mức tăng (như MOB_HARD cũ), vì trùm đã nhân sẵn BOSS_HP, BOSS_ATK; tinh anh nhận đủ</summary>
        public const double BOSS = 0.5;
        /// <summary>
        /// Phần tăng chung nhân sau bảng theo cấp (chủ dự án 25/12/2026: "quái vẫn quá yếu", máu thêm 30%, tốc đánh 10%, sát thương 10%):
        /// mọi cấp, cả tinh anh và trùm nhận đủ
        /// </summary>
        public const double HP_ALL = 1.3, ATK_ALL = 1.1, SPD_ALL = 1.1;
        /// <summary>Điểm công ngũ hành một hệ của quái dã ngoại JX2 cấp 75–99 (npc_wuxing: Cung tượng, Dược Nhân, Yêu Hồ…), mốc để lực chiến tính điểm thủ ngũ hành</summary>
        public const double ELE_REF = 50;

        /// <summary>Hệ số của bảng t ở cấp quái lvl; trùm nhận BOSS phần mức tăng</summary>
        public static double K((double Lv, double K)[] t, double lvl, bool boss = false)
        {
            double k = t[t.Length - 1].K;
            if (lvl <= t[0].Lv) k = t[0].K;
            else
                for (int i = 1; i < t.Length; i++)
                    if (lvl <= t[i].Lv) { k = t[i - 1].K + (t[i].K - t[i - 1].K) * (lvl - t[i - 1].Lv) / (t[i].Lv - t[i - 1].Lv); break; }
            return boss ? 1 + (k - 1) * BOSS : k;
        }
    }
}
