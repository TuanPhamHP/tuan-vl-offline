using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thông số hiệu ứng Dương Gia Liên Xạ Thuật (jx735, chủ dự án giao 29/12/2026: loạt kiếm khí hệ Kim, mũi cuối là đòn kết). Bộ vẽ là phần
    /// mũi kiếm khí của LightningFx (LightningFx.KiArrow.cs, LightningFx.LienXa.cs), dùng chung kho tấm, vật liệu, shader LacKiemLightning với
    /// Toái Kim Tiễn. Chỗ tinh chỉnh trên Inspector là Assets/Game/Runtime/Resources/LienXaFxSettings.asset; thiếu tệp thì dùng giá trị mặc
    /// định ghi ở đây. Đơn vị: cm theo cỡ nhân vật JX2 (người cao khoảng 170 cm), ô là ô sim, giây là giờ thật.
    /// </summary>
    [CreateAssetMenu(fileName = "LienXaFxSettings", menuName = "LacKiem/Lien Xa Fx Settings")]
    public sealed class LienXaFxSettings : ScriptableObject
    {
        public const string PATH = "LienXaFxSettings";

        [Header("Màu mũi kiếm khí: lõi trắng lam, thân lam điện, viền xanh đậm")]
        [Tooltip("Màu lõi ở gốc mũi (cháy trắng nhờ coreBoost)")]
        [SerializeField] internal Color coreColor = new Color(0.878f, 1f, 1f, 1f);
        [Tooltip("Màu đầu mũi và quầng đầu mũi")]
        [SerializeField] internal Color tipColor = new Color(0f, 0.898f, 1f, 1f);
        [Tooltip("Màu thân mũi (lớp đặc, cộng sáng có làm tối nền bodyDarken)")]
        [SerializeField] internal Color bodyColor = new Color(0.118f, 0.565f, 1f, 1f);
        [Tooltip("Màu viền mũi (trộn alpha thường, để mũi đọc rõ trên nền cỏ, cát sáng)")]
        [SerializeField] internal Color edgeColor = new Color(0.03f, 0.09f, 0.3f, 0.9f);
        [Tooltip("Màu vệt đuôi ở sát mũi")]
        [SerializeField] internal Color trailHeadColor = new Color(0f, 1f, 1f, 0.85f);
        [Tooltip("Màu vệt đuôi ở giữa")]
        [SerializeField] internal Color trailMidColor = new Color(0.169f, 0.396f, 0.925f, 0.5f);
        [Tooltip("Màu vệt đuôi ở cuối (mờ hẳn)")]
        [SerializeField] internal Color trailTailColor = new Color(0.294f, 0f, 0.51f, 0f);
        [Tooltip("Hệ số đẩy sáng của lõi (giả HDR, không có bloom)")]
        [SerializeField] internal float coreBoost = 1.8f;
        [Tooltip("Hệ số đẩy sáng của quầng và vệt đuôi")]
        [SerializeField] internal float glowBoost = 1.15f;
        [Tooltip("Độ làm tối nền dưới quầng, vệt đuôi (0 là cộng sáng thuần; lớn hơn thì giữ màu trên nền sáng)")]
        [Range(0, 1)] [SerializeField] internal float glowDarken = 0.35f;
        [Tooltip("Độ làm tối nền dưới thân mũi (gần 1 là thân đặc)")]
        [Range(0, 1)] [SerializeField] internal float bodyDarken = 0.85f;

        [Header("Hình mũi kiếm khí (mũi 1 tới 8)")]
        [Tooltip("Dài, rộng của thân mũi hình thoi (cm)")]
        [SerializeField] internal float headLength = 110f, headWidth = 30f;
        [Tooltip("Dài, rộng của lõi chói (cm)")]
        [SerializeField] internal float coreLength = 78f, coreWidth = 11f;
        [Tooltip("Viền to hơn thân chừng này lần")]
        [SerializeField] internal float edgeGrow = 1.3f;
        [Tooltip("Cỡ quầng đầu mũi (cm)")]
        [SerializeField] internal float headGlow = 95f;
        [Tooltip("Độ cao bay (cm, JX2 bay 100 cm)")]
        [SerializeField] internal float arrowHeight = 105f;
        [Tooltip("Độ cao miệng cung lúc rời dây khi người bắn cưỡi ngựa, khi đi bộ (cm); mũi hạ dần về arrowHeight trong liftSettle ô đầu")]
        [SerializeField] internal float mountLift = 165f, footLift = 120f, liftSettle = 2.5f;
        [Tooltip("Ba làn độ cao xen kẽ: thấp, giữa, cao lệch chừng này cm, để loạt mũi thành các dòng song song dày")]
        [SerializeField] internal float laneStep = 15f;
        [Tooltip("Mũi thấy ngắn đi khi bay dọc màn hình; giữ lại phần này của chiều dài (0 là theo đúng phép chiếu)")]
        [Range(0, 1)] [SerializeField] internal float keepLength = 0.4f;

        [Header("Vệt đuôi")]
        [Tooltip("Dài tối đa của vệt khi mũi đang bay (ô); mũi bay 36 ô mỗi giây nên vệt 0,25 giây theo thời gian sẽ dài 9 ô, nên kẹp theo độ dài")]
        [SerializeField] internal float trailLength = 3f;
        [Tooltip("Mũi dừng (trúng, hết quãng) thì vệt co về chỗ dừng và mờ trong chừng này giây (dư âm)")]
        [SerializeField] internal float trailFade = 0.25f;
        [Tooltip("Bề rộng lõi, quầng của vệt (cm), thuôn dần về đuôi")]
        [SerializeField] internal float trailCoreWidth = 14f, trailGlowWidth = 62f;

        [Header("Mũi thứ 9: Tiễn Tẩu Liên Hoàn (đòn kết hệ Kim)")]
        [Tooltip("Mũi cuối to hơn chừng này lần; khi lên tầng Tiễn Tẩu Liên Hoàn (sim gieo, nhân 1,111 nhịp cuối) thì theo finisherUpScale")]
        [SerializeField] internal float finisherScale = 1.35f, finisherUpScale = 1.5f;
        [Tooltip("Màu lõi vàng trắng của mũi cuối")]
        [SerializeField] internal Color finisherCore = new Color(1f, 0.98f, 0.8f, 1f);
        [Tooltip("Màu quầng vàng của mũi cuối")]
        [SerializeField] internal Color finisherGlow = new Color(1f, 0.86f, 0.5f, 1f);
        [Tooltip("Đẩy sáng lõi mũi cuối")]
        [SerializeField] internal float finisherBoost = 2.2f;
        [Tooltip("Vòng xung kích ở miệng cung khi mũi cuối rời dây: cỡ đầu, cỡ cuối (cm), thời gian")]
        [SerializeField] internal float muzzleRingFrom = 35f, muzzleRingTo = 125f, muzzleRingLife = 0.28f;
        [Tooltip("Số vệt xoắn bám đuôi mũi cuối")]
        [Range(0, 4)] [SerializeField] internal int spiralCount = 4;
        [Tooltip("Bán kính (cm), dài (ô), tốc xoay (vòng mỗi giây) của vệt xoắn")]
        [SerializeField] internal float spiralRadius = 24f, spiralLength = 1.3f, spiralSpin = 3.2f;
        [Tooltip("Bề rộng vệt xoắn (cm)")]
        [SerializeField] internal float spiralWidth = 7f;

        [Header("Trúng (mũi 1 tới 8)")]
        [Tooltip("Màu tia chém bật ngược")]
        [SerializeField] internal Color sparkColor = new Color(0.45f, 0.85f, 1f, 1f);
        [Tooltip("Chớp ở chỗ trúng: cỡ (cm), thời gian; quầng lam đọng lại: cỡ, thời gian (dư âm)")]
        [SerializeField] internal float hitFlash = 100f, hitFlashLife = 0.13f, hitHalo = 180f, hitHaloLife = 0.45f;
        [Tooltip("Sóng hình nón theo hướng bay: cỡ (cm), thời gian chính, thời gian vệt mờ đọng lại")]
        [SerializeField] internal float coneSize = 130f, coneLife = 0.12f, coneLinger = 0.32f;
        [Tooltip("Số tia chém mỗi lần trúng ở mức Cao (Trung bình nhân 0,55, Thấp nhân 0,25)")]
        [Range(0, 24)] [SerializeField] internal int sparkCount = 12;
        [Tooltip("Tốc (m mỗi giây), đời (giây), cỡ (cm) của tia chém; tia bật ngược hướng bay trong góc sparkCone độ")]
        [SerializeField] internal float sparkSpeed = 5.5f, sparkLife = 0.3f, sparkSize = 9f, sparkCone = 55f;
        [Tooltip("Phần tia xuyên qua theo hướng bay")]
        [Range(0, 1)] [SerializeField] internal float sparkThrough = 0.3f;
        [Tooltip("Số đốm lam bay chậm đọng lại sau khi trúng, đời (giây)")]
        [Range(0, 8)] [SerializeField] internal int moteCount = 4;
        [SerializeField] internal float moteLife = 0.75f;
        [Tooltip("Vết chém sáng trên đất theo hướng bay: dài (ô), thời gian mờ (dư âm neo trên đất)")]
        [SerializeField] internal float markLength = 1.3f, markLife = 0.85f, markAlpha = 0.85f;

        [Header("Trúng của mũi cuối")]
        [Tooltip("Chớp vàng trắng (cm); sóng nón to hơn chừng này lần")]
        [SerializeField] internal float finisherFlash = 130f, finisherCone = 1.5f;
        [Tooltip("Số mảnh kiếm khí hệ Kim tỏa tròn (8 tới 10)")]
        [Range(0, 16)] [SerializeField] internal int shardCount = 10;
        [Tooltip("Tốc (m mỗi giây), đời (giây), cỡ (cm) của mảnh")]
        [SerializeField] internal float shardSpeed = 6.5f, shardLife = 0.45f, shardSize = 15f;
        [Tooltip("Màu mảnh")]
        [SerializeField] internal Color shardColor = new Color(1f, 0.97f, 0.82f, 1f);
        [Tooltip("Vòng xung kích đứng vuông góc hướng bay ở chỗ trúng: cỡ cuối (cm), thời gian")]
        [SerializeField] internal float hitRing = 150f, hitRingLife = 0.26f;
        [Tooltip("Vòng méo trên đất (shader LacKiemLightningRing): bán kính (ô), thời gian")]
        [SerializeField] internal float groundRing = 1.1f, groundRingLife = 0.5f;
        [Tooltip("Màu lõi, màu quầng của vòng trên đất")]
        [SerializeField] internal Color ringInner = new Color(0.8f, 1f, 1f, 1f), ringOuter = new Color(0.3f, 0.25f, 0.95f, 1f);

        [Header("Hào quang sau lưng người bắn (suốt loạt tên)")]
        [Tooltip("Màu quầng gió khí")]
        [SerializeField] internal Color auraColor = new Color(0.8f, 0.98f, 1f, 1f);
        [Tooltip("Màu các vệt gió xoáy")]
        [SerializeField] internal Color auraWindColor = new Color(0.45f, 0.92f, 1f, 1f);
        [Tooltip("Cỡ (cm), độ cao tâm khi cưỡi ngựa, khi đi bộ (cm), lùi sau lưng (ô), độ đậm")]
        [SerializeField] internal float auraSize = 250f, auraHeight = 165f, auraHeightFoot = 115f, auraBack = 0.12f, auraAlpha = 0.65f;
        [Tooltip("Độ đậm lớp quầng mềm dưới các vệt gió (thấp thì vệt gió rõ, không thành mảng sương)")]
        [Range(0, 1)] [SerializeField] internal float auraHaze = 0.22f;
        [Tooltip("Hiện dần, tắt dần sau mũi cuối (giây)")]
        [SerializeField] internal float auraFadeIn = 0.15f, auraFadeOut = 0.4f;
        [Tooltip("Nhịp phập phồng mỗi mũi rời dây: cỡ nhảy lên pulseMax rồi lùi về pulseMin trong pulseDecay giây")]
        [SerializeField] internal float pulseMin = 0.95f, pulseMax = 1.1f, pulseDecay = 0.09f;
        [Tooltip("Tốc xoay của vệt gió (độ mỗi giây)")]
        [SerializeField] internal float auraSpin = 80f;

        [Header("Hiệu năng")]
        [Tooltip("Số mũi kiếm khí cùng lúc")]
        [Range(1, 32)] [SerializeField] internal int maxShafts = 20;
        [Tooltip("Số lần trúng đang vẽ cùng lúc")]
        [Range(1, 24)] [SerializeField] internal int maxImpacts = 12;
        [Tooltip("Giữ hình mũi tên bay gốc JX2 (fx0326); tắt thì chỉ còn mũi kiếm khí")]
        [SerializeField] internal bool keepJx2Fly = false;
        [Tooltip("Giữ hình trúng gốc JX2 (fx0389); tắt thì chỉ còn tia chém lam")]
        [SerializeField] internal bool keepJx2Hit = false;

        static LienXaFxSettings cur;
        /// <summary>Bộ thông số đang dùng: tệp trong Resources, thiếu thì bản mặc định dựng trong bộ nhớ</summary>
        public static LienXaFxSettings Get()
        {
            if (cur != null) return cur;
            cur = Resources.Load<LienXaFxSettings>(PATH);
            if (cur == null) { cur = CreateInstance<LienXaFxSettings>(); cur.name = "LienXaFxSettings (mặc định)"; cur.hideFlags = HideFlags.DontSave; }
            return cur;
        }
    }
}
