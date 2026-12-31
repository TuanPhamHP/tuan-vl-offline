// Số liệu lớp hoạt động đồ sát của bộ não PK chung (docs/thiet-ke/pk-ai.md mục 4; chủ dự án 26/12/2026: bot PK "thông minh" ở mọi hoạt
// động). Bot giang hồ dựng như người chơi cùng cấp chọn lúc gây sự (người chơi yếu, đang mất máu, đang mải đánh quái), gọi đồng bọn đánh hội
// đồng, rút lui khi bất lợi, chạy khi sắp chết, hồi máu rồi quay lại báo thù. Mọi số do agent code chọn, chỉnh theo bộ đo Tools/Sim
// (DoSatRun); chủ dự án giữ bản nháp này (chốt 26/12/2026).
namespace LacKiem.Data
{
    public static class DoSat
    {
        /// <summary>
        /// Hạng đồ (FighterBuild.TIERS) theo hồ sơ, khi quỹ giang hồ chưa nâng đồ cao hơn: chăm cày cộng hiếu chiến từ TIER2_SUM là người chơi chịu
        /// chơi (hạng cao nhất), chăm cày từ TIER1_GRIND hay hiếu chiến từ TIER1_WAR là người chơi thường, còn lại như người mới. Chủ dự án chốt
        /// 31/12/2026 "nhiều bot hạng cao hơn": trước đó chỉ chăm cày từ 0,7 mới lên hạng giữa (72% bot ở hạng thấp nhất, hạng cao nhất chỉ nhờ
        /// quỹ); nay theo 100 hồ sơ có khoảng 23% hạng cao nhất, 37% hạng giữa, 40% hạng thấp nhất [Đ: ngưỡng]
        /// </summary>
        public const double TIER1_GRIND = 0.5, TIER1_WAR = 0.6, TIER2_SUM = 1.2;
        public static int ProfileTier(GhDef d) => d.Grind + d.War >= TIER2_SUM ? 2 : d.Grind >= TIER1_GRIND || d.War >= TIER1_WAR ? 1 : 0;

        /// <summary>
        /// Cân nhắc gây sự mỗi LOOK giây; chỉ gây sự khi máu từ READY_HP. Thế trận = (sinh lực hiệu dụng × sát thương mỗi giây) của mình chia của
        /// người chơi cộng đồng đội gần người chơi; người chơi đang mải đánh quái nhân BUSY_K, máu dưới nửa nhân LOW_K, dưới 3/4 nhân HURT_K; mỗi
        /// đồng bọn sẵn lòng tới giúp cộng HELP_K. Gây sự khi thế trận từ THR − THR_WAR × hiếu chiến (báo thù: THR_REVENGE − THR_WAR × hiếu chiến)
        /// </summary>
        public const double LOOK = 1, READY_HP = 0.85, BUSY_K = 1.35, LOW_K = 1.6, HURT_K = 1.25, HELP_K = 0.6;
        public const double THR = 1.35, THR_REVENGE = 1.1, THR_WAR = 0.6;

        /// <summary>
        /// Gọi đồng bọn: bot trong CALL_R ô quanh mình, máu từ CALL_HP, chế độ PK cho phép đánh người chơi (hay đang thù). Công bằng: cùng lúc
        /// tối đa GANG bot đánh người chơi (đã đủ thì bot khác không gây sự, không gọi thêm); hạ được người chơi thì cả bọn nghỉ SATED giây
        /// mới gây sự lại (không canh xác, chờ người chơi quay lại bãi để giết tiếp)
        /// </summary>
        public const double CALL_R = 14, CALL_HP = 0.7, SATED = 120;
        public const int GANG = 3;
        /// <summary>
        /// Ban đêm (chủ dự án chốt 27/12/2026): từ NIGHT_FROM giờ tới trước NIGHT_TO giờ (giờ GMT+7 của đồng hồ giờ thật trong game, c.Epoch)
        /// cùng lúc tối đa NIGHT_GANG bot đánh người chơi: không gọi đồng bọn, đã có một bot đang đánh thì bot khác không gây sự, không báo thù;
        /// báo thù tay đôi vẫn được
        /// </summary>
        public const int NIGHT_FROM = 23, NIGHT_TO = 7, NIGHT_GANG = 1;

        /// <summary>
        /// Rút: chỉ xét sau FIGHT_MIN giây giao chiến. Nhịp mất máu tính trên cửa sổ WIN giây (giảm dần theo hàm mũ). Sắp chết: máu dưới
        /// FLEE_HP × (FLEE_WAR0 − FLEE_WAR × hiếu chiến), hết bình hay bình đang hồi, người chơi còn từ FINISH máu (sắp hạ được thì liều). Bất lợi:
        /// máu dưới RETREAT_HP, không còn đồng bọn đánh cùng, và giây mình còn trụ được dưới LOSE_K lần giây người chơi còn trụ
        /// </summary>
        public const double FIGHT_MIN = 3, WIN = 6, FLEE_HP = 0.25, FLEE_WAR0 = 1.3, FLEE_WAR = 0.6, FINISH = 0.15, RETREAT_HP = 0.5, LOSE_K = 0.6;

        /// <summary>Chạy: tối đa FLEE_T giây, ra xa SAFE ô thì thoát; thoát rồi BACK giây sau (đã hồi máu) mới quay lại báo thù được</summary>
        public const double FLEE_T = 10, SAFE = 17, BACK = 25;
        /// <summary>Chạy mà STUCK_S giây không ra xa thêm (kẹt vách) và đã cách từ 0,7 SAFE thì coi như đã thoát [Đ, 28/12/2026]</summary>
        public const double STUCK_S = 3;

        /// <summary>Câu nói trong lúc đánh (ArenaTalk.SAY: combo, ne, binh_toi, khinh; câu gọi đồng bọn, bỏ chạy, quay lại ở DoSatTalk): mỗi bot tối đa một câu mỗi TALK_GAP giây, xác suất TALK_P + TALK_FUN × hài hước</summary>
        public const double TALK_GAP = 10, TALK_P = 0.25, TALK_FUN = 0.3;
        public static readonly string[] TALK = { "combo", "ne", "binh_toi", "khinh" };
    }
}
