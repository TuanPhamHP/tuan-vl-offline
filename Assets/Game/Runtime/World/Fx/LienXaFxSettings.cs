using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thông số hiệu ứng Dương Gia Liên Xạ Thuật (jx735). Bản 5 (29/12/2026) theo ảnh mẫu chủ dự án gửi sau khi chê bản 4 "mũi thoi cứng như
    /// laser": chùm luồng kiếm khí dạng dải khói nét cọ uốn lượn đan nhau từ miệng cung, đầu luồng là mũi năng lượng giọt nước trắng lam, vòng
    /// gió dẹt cắt ngang đường bay, dải gió lam tím quanh người bắn, vòng pháp trận mờ dưới chân người bắn và mục tiêu, trúng là lóe trắng vàng,
    /// vệt chém trăng khuyết, tia tóe. Bộ vẽ là LightningFx.LienXa.cs (dùng chung kho, shader với Toái Kim Tiễn). Tinh chỉnh trên Inspector ở
    /// Assets/Game/Runtime/Resources/LienXaFxSettings.asset; thiếu tệp thì dùng giá trị mặc định ở đây. Đơn vị: cm theo cỡ nhân vật JX2, ô là ô
    /// sim, giây là giờ thật.
    /// </summary>
    [CreateAssetMenu(fileName = "LienXaFxSettings", menuName = "LacKiem/Lien Xa Fx Settings")]
    public sealed class LienXaFxSettings : ScriptableObject
    {
        public const string PATH = "LienXaFxSettings";

        [Header("Màu")]
        [Tooltip("Lõi mũi và vệt lõi: trắng tinh (cháy trắng nhờ coreBoost)")]
        [SerializeField] internal Color coreColor = new Color(1f, 1f, 1f, 1f);
        [Tooltip("Quầng ngoài của mũi")]
        [SerializeField] internal Color tipGlow = new Color(0f, 0.749f, 1f, 1f);
        [Tooltip("Dải khói kiếm khí: màu sát mũi, màu giữa, màu đuôi (mờ hẳn)")]
        [SerializeField] internal Color ribbonHead = new Color(0.55f, 0.88f, 1f, 0.75f), ribbonColor = new Color(0.118f, 0.565f, 1f, 0.65f), ribbonTail = new Color(0.42f, 0.25f, 0.95f, 0f);
        [Tooltip("Sợi khói tím quấn quanh dải chính")]
        [SerializeField] internal Color wispColor = new Color(0.58f, 0.42f, 1f, 0.6f);
        [Tooltip("Bóng mờ xanh đậm dưới mũi (trộn alpha, để mũi trắng còn đọc được trên nền cát, cỏ sáng; mềm, không phải viền cứng)")]
        [SerializeField] internal Color shadowColor = new Color(0.02f, 0.07f, 0.22f, 0.4f);
        [Tooltip("Vòng gió dẹt")]
        [SerializeField] internal Color ringColor = new Color(0.88f, 0.97f, 1f, 0.85f);
        [Tooltip("Đẩy sáng lõi (giả HDR 2,0, không có bloom)")]
        [SerializeField] internal float coreBoost = 2f;
        [Tooltip("Đẩy sáng quầng, dải khói")]
        [SerializeField] internal float glowBoost = 1.15f;
        [Tooltip("Độ làm tối nền dưới quầng, dải khói (giữ màu lam trên nền sáng)")]
        [Range(0, 1)] [SerializeField] internal float glowDarken = 0.4f;

        [Header("Mũi năng lượng hình giọt nước (mũi kim nhọn, đuôi loe mềm)")]
        [Tooltip("Dài, rộng của lõi giọt (cm)")]
        [SerializeField] internal float headLength = 95f, headWidth = 24f;
        [Tooltip("Quầng lam quanh mũi: dài, rộng so với lõi")]
        [SerializeField] internal float glowLength = 1.7f, glowWidth = 2.6f;
        [Tooltip("Mũi thấy ngắn đi khi bay dọc màn hình; giữ lại phần này của chiều dài")]
        [Range(0, 1)] [SerializeField] internal float keepLength = 0.4f;
        [Tooltip("Độ cao bay (cm, JX2 bay 100 cm); miệng cung khi cưỡi, khi đi bộ; hạ về arrowHeight trong liftSettle ô đầu")]
        [SerializeField] internal float arrowHeight = 105f, mountLift = 165f, footLift = 120f, liftSettle = 2.5f;
        [Tooltip("Ba làn độ cao xen kẽ lệch chừng này cm")]
        [SerializeField] internal float laneStep = 12f;

        [Header("Dải khói kiếm khí (mỗi mũi một vệt lõi, một dải quầng, một sợi tím)")]
        [Tooltip("Đời của vệt lõi, dải quầng, sợi tím (giây): mỗi điểm trên đường bay tắt sau chừng này giây kể từ lúc mũi đi qua. Bản yêu cầu ghi 0,15 và 0,25; mũi rời dây cách nhau 0,11 giây nên dải 0,25 giây chỉ chồng hai luồng, kéo dài để bốn, năm luồng đan thành chùm như ảnh mẫu")]
        [SerializeField] internal float coreLife = 0.18f, glowLife = 0.42f, wispLife = 0.5f;
        [Tooltip("Bề rộng ở sát mũi (cm), thuôn về 0 ở đuôi")]
        [SerializeField] internal float coreWidth = 10f, ribbonWidth = 40f, wispWidth = 18f;
        [Tooltip("Lượn: biên độ ngang (ô), biên độ đứng (cm), bước sóng (ô), quãng đầu (ô) để biên độ tăng dần từ miệng cung")]
        [SerializeField] internal float waveAmp = 0.2f, waveLift = 16f, waveLength = 1.7f, waveRise = 0.8f;

        [Header("Vòng gió dẹt cắt ngang đường bay")]
        [Tooltip("Vòng ở miệng cung mỗi mũi: cỡ đầu, cỡ cuối (cm), thời gian")]
        [SerializeField] internal float muzzleRingFrom = 30f, muzzleRingTo = 95f, muzzleRingLife = 0.12f;
        [Tooltip("Vòng thứ hai dọc đường bay: ở quãng (ô), cỡ đầu, cỡ cuối (cm), thời gian")]
        [SerializeField] internal float pathRingAt = 1.8f, pathRingFrom = 55f, pathRingTo = 115f, pathRingLife = 0.2f;

        [Header("Mũi thứ 9: Tiễn Tẩu Liên Hoàn (đòn kết hệ Kim)")]
        [Tooltip("Mũi cuối to hơn chừng này lần; khi sim lên tầng thì theo finisherUpScale")]
        [SerializeField] internal float finisherScale = 1.35f, finisherUpScale = 1.5f;
        [Tooltip("Dải khói của mũi cuối rộng hơn chừng này lần (to bằng đầu mũi thì dải thành cột trắng)")]
        [SerializeField] internal float finisherRibbon = 1.15f;
        [Tooltip("Lõi vàng trắng, quầng vàng của mũi cuối")]
        [SerializeField] internal Color finisherCore = new Color(1f, 0.98f, 0.8f, 1f), finisherGlow = new Color(1f, 0.86f, 0.5f, 1f);
        [Tooltip("Đẩy sáng lõi mũi cuối")]
        [SerializeField] internal float finisherBoost = 2.2f;
        [Tooltip("Vòng xung kích ở miệng cung khi mũi cuối rời dây: cỡ đầu, cỡ cuối (cm), thời gian")]
        [SerializeField] internal float shockFrom = 40f, shockTo = 150f, shockLife = 0.25f;
        [Tooltip("Số vệt xoắn bám đuôi mũi cuối, bán kính (cm), dài (ô), tốc xoay (vòng mỗi giây), bề rộng (cm)")]
        [Range(0, 4)] [SerializeField] internal int spiralCount = 3;
        [SerializeField] internal float spiralRadius = 22f, spiralLength = 1.3f, spiralSpin = 3.2f, spiralWidth = 7f;

        [Header("Trúng")]
        [Tooltip("Màu chớp, vệt trăng khuyết (trắng vàng); màu tia tóe (vàng); màu quầng đọng (lam)")]
        [SerializeField] internal Color hitColor = new Color(1f, 0.96f, 0.85f, 1f), sparkColor = new Color(1f, 0.82f, 0.45f, 1f), haloColor = new Color(0.45f, 0.8f, 1f, 1f);
        [Tooltip("Chớp: cỡ (cm), thời gian; quầng đọng: cỡ, thời gian (dư âm)")]
        [SerializeField] internal float hitFlash = 105f, hitFlashLife = 0.14f, hitHalo = 160f, hitHaloLife = 0.45f;
        [Tooltip("Vệt chém trăng khuyết theo hướng bay: cỡ (cm), thời gian, thời gian bóng mờ đọng")]
        [SerializeField] internal float coneSize = 130f, coneLife = 0.12f, coneLinger = 0.32f;
        [Tooltip("Số tia tóe mỗi lần trúng ở mức Cao (Trung bình nhân 0,55)")]
        [Range(0, 24)] [SerializeField] internal int sparkCount = 12;
        [Tooltip("Tốc (m mỗi giây), đời (giây), cỡ (cm), góc bật ngược (độ) của tia tóe")]
        [SerializeField] internal float sparkSpeed = 5.5f, sparkLife = 0.3f, sparkSize = 9f, sparkCone = 60f;
        [Tooltip("Phần tia xuyên qua theo hướng bay")]
        [Range(0, 1)] [SerializeField] internal float sparkThrough = 0.35f;
        [Tooltip("Số đốm bay chậm đọng lại, đời (giây)")]
        [Range(0, 8)] [SerializeField] internal int moteCount = 4;
        [SerializeField] internal float moteLife = 0.75f;
        [Tooltip("Vết chém sáng trên đất theo hướng bay: dài (ô), thời gian mờ, độ đậm")]
        [SerializeField] internal float markLength = 1.3f, markLife = 0.85f, markAlpha = 0.7f;

        [Header("Trúng của mũi cuối")]
        [Tooltip("Chớp (cm); vệt trăng khuyết to hơn chừng này lần")]
        [SerializeField] internal float finisherFlash = 135f, finisherCone = 1.5f;
        [Tooltip("Số mảnh kiếm khí tỏa tròn, tốc (m mỗi giây), đời (giây), cỡ (cm), màu")]
        [Range(0, 16)] [SerializeField] internal int shardCount = 10;
        [SerializeField] internal float shardSpeed = 6.5f, shardLife = 0.45f, shardSize = 15f;
        [SerializeField] internal Color shardColor = new Color(1f, 0.97f, 0.82f, 1f);
        [Tooltip("Vòng đứng quanh trục bay ở chỗ trúng: cỡ cuối (cm), thời gian")]
        [SerializeField] internal float hitRing = 150f, hitRingLife = 0.26f;
        [Tooltip("Vòng méo trên đất (shader LacKiemLightningRing): bán kính (ô), thời gian, màu lõi, màu quầng")]
        [SerializeField] internal float groundRing = 1.1f, groundRingLife = 0.5f;
        [SerializeField] internal Color ringInner = new Color(0.9f, 0.95f, 1f, 1f), ringOuter = new Color(0.45f, 0.3f, 1f, 1f);

        [Header("Dải gió lam tím quanh người bắn (suốt loạt tên)")]
        [Tooltip("Màu dải lam, dải tím")]
        [SerializeField] internal Color auraTeal = new Color(0.3f, 0.9f, 0.88f, 0.7f), auraViolet = new Color(0.6f, 0.42f, 1f, 0.65f);
        [Tooltip("Bán kính vòng quấn (ô), độ cao tâm khi cưỡi, khi đi bộ (cm), bề rộng dải (cm), tốc quay (độ mỗi giây)")]
        [SerializeField] internal float auraRadius = 0.6f, auraHeight = 150f, auraHeightFoot = 100f, auraWidth = 34f, auraSpin = 150f;
        [Tooltip("Hiện dần, tắt dần sau mũi cuối (giây)")]
        [SerializeField] internal float auraFadeIn = 0.15f, auraFadeOut = 0.4f;
        [Tooltip("Phập phồng mỗi mũi rời dây: bán kính nhảy lên pulseMax rồi lùi về pulseMin trong pulseDecay giây")]
        [SerializeField] internal float pulseMin = 0.95f, pulseMax = 1.1f, pulseDecay = 0.09f;

        [Header("Vòng pháp trận mờ dưới chân")]
        [Tooltip("Màu vòng dưới người bắn, dưới mục tiêu (độ đậm 0 là tắt)")]
        [SerializeField] internal Color sigilCaster = new Color(0.3f, 0.75f, 1f, 0.7f), sigilTarget = new Color(0.66f, 0.45f, 1f, 0.7f);
        [Tooltip("Bán kính (ô), tốc xoay (độ mỗi giây), vòng dưới mục tiêu còn chừng này giây sau lần trúng cuối")]
        [SerializeField] internal float sigilRadius = 1f, sigilSpin = 20f, sigilHold = 0.6f;

        [Header("Bản 6: mũi dày, đầu mũi tên (chủ dự án chốt 21:10 29/12/2026, theo Lưu Quang bản 5, giữ màu Liên Xạ)")]
        [Tooltip("Độ dày dải so với bản 5 đã duyệt; mặt cắt mềm sáng dần vào giữa thay nét cọ (soft); hạ độ đậm quầng, sợi quấn chừng này lần khi dải dày để các luồng chồng nhau không cháy trắng")]
        [SerializeField] internal float thick = 3.5f, thickAlpha = 0.65f;
        [SerializeField] internal bool soft = true;
        [Tooltip("Đầu mũi tên tam giác có ngạnh mờ dần ra ngoài thay giọt năng lượng: dài, rộng (cm, mũi kết nhân finisherScale), đẩy sáng thân; bóng tối rất nhẹ quanh")]
        [SerializeField] internal bool arrowHead = true;
        [SerializeField] internal float arrowLength = 240f, arrowWidth = 150f, arrowBoost = 1.3f;
        [SerializeField] internal Color arrowOutline = new Color(0.02f, 0.06f, 0.18f, 0.45f);

        [Header("Hiệu năng")]
        [Tooltip("Số mũi cùng lúc")]
        [Range(1, 32)] [SerializeField] internal int maxShafts = 20;
        [Tooltip("Số lần trúng đang vẽ cùng lúc")]
        [Range(1, 24)] [SerializeField] internal int maxImpacts = 12;
        [Tooltip("Giữ hình mũi tên bay gốc JX2 (fx0326); tắt thì chỉ còn luồng kiếm khí")]
        [SerializeField] internal bool keepJx2Fly = false;
        [Tooltip("Giữ hình trúng gốc JX2 (fx0389)")]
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
