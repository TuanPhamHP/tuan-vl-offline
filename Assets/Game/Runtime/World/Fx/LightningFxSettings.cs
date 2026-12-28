using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thông số của bộ hiệu ứng Lôi (LightningFx): màu, độ giật của sét, bán kính và thời gian của từng giai đoạn, ngân sách cho WebGL.
    /// Game dựng hình bằng code, không có prefab trong scene, nên chỗ tinh chỉnh trên Inspector là tệp
    /// Assets/Game/Runtime/Resources/LightningFxSettings.asset (chọn tệp trong Project rồi sửa; vào Play thì đổi lúc chạy vẫn ăn ngay vì
    /// LightningFx đọc thông số mỗi khung). Thiếu tệp thì dùng giá trị mặc định ghi ở đây. Đơn vị: cm là theo cỡ nhân vật JX2 (người cao
    /// khoảng 170 cm), ô là ô sim, giây là giờ thật.
    /// </summary>
    [CreateAssetMenu(fileName = "LightningFxSettings", menuName = "LacKiem/Lightning Fx Settings")]
    public sealed class LightningFxSettings : ScriptableObject
    {
        public const string PATH = "LightningFxSettings";

        [Header("Màu: lõi trắng chuyển vàng rực, hào quang xanh tím")]
        [Tooltip("Màu lõi sét ở gốc tia (đầu mũi tên, tâm nổ)")]
        [SerializeField] internal Color coreColor = new Color(1f, 1f, 1f, 1f);
        [Tooltip("Màu lõi sét ở ngọn tia (lõi chuyển dần từ coreColor sang màu này)")]
        [SerializeField] internal Color coreTipColor = new Color(1f, 0.76f, 0.26f, 1f);
        [Tooltip("Màu hào quang ngoài của sét (lớp rộng, cộng sáng)")]
        [SerializeField] internal Color glowColor = new Color(0.42f, 0.34f, 1f, 1f);
        [Tooltip("Màu chớp lóe lúc kích nổ")]
        [SerializeField] internal Color flashColor = new Color(1f, 0.93f, 0.66f, 1f);
        [Tooltip("Màu tia lửa bắn ra lúc nổ")]
        [SerializeField] internal Color sparkColor = new Color(1f, 0.82f, 0.4f, 1f);
        [Tooltip("Màu lõi vành vòng xung kích")]
        [SerializeField] internal Color ringInnerColor = new Color(1f, 0.88f, 0.55f, 1f);
        [Tooltip("Màu quầng vòng xung kích")]
        [SerializeField] internal Color ringOuterColor = new Color(0.46f, 0.34f, 1f, 1f);
        [Tooltip("Màu vệt sáng hắt xuống đất (thay Light 2D)")]
        [SerializeField] internal Color groundLightColor = new Color(0.66f, 0.52f, 1f, 1f);
        [Tooltip("Màu vết cháy xém")]
        [SerializeField] internal Color scorchColor = new Color(0.07f, 0.05f, 0.05f, 1f);
        [Tooltip("Màu than hồng trong vết cháy")]
        [SerializeField] internal Color emberColor = new Color(1f, 0.56f, 0.16f, 1f);
        [Tooltip("Hệ số đẩy sáng của lõi (giả HDR: lớn hơn 1 thì vàng cháy thành trắng)")]
        [SerializeField] internal float coreBoost = 1.9f;
        [Tooltip("Hệ số đẩy sáng của hào quang")]
        [SerializeField] internal float glowBoost = 1.2f;
        [Tooltip("Hào quang, quầng làm tối nền ngay dưới nó (0 là cộng sáng thuần; 0,3–0,5 để quầng tím giữ màu trên nền cát, cỏ sáng)")]
        [Range(0, 1)] [SerializeField] internal float glowDarken = 0.4f;

        [Header("Giai đoạn 1: tia sét bám mũi tên (LineRenderer, Midpoint Displacement)")]
        [Tooltip("Nhịp dựng lại hình gấp khúc (giây), 0,03 tới 0,05")]
        [SerializeField] internal float boltRefresh = 0.04f;
        [Tooltip("Số lần chia đôi trung điểm của tia chính (tia có 2^n + 1 điểm)")]
        [Range(2, 6)] [SerializeField] internal int boltDepth = 5;
        [Tooltip("Biên độ lệch giảm theo hệ số này mỗi lần chia (nhỏ thì tia mượt, lớn thì gai góc)")]
        [Range(0.3f, 0.8f)] [SerializeField] internal float boltRoughness = 0.58f;
        [Tooltip("Số tia sét chạy dọc mũi tên")]
        [Range(1, 4)] [SerializeField] internal int arrowStrands = 2;
        [Tooltip("Đầu mũi tên cách gốc hình bay JX2 bao nhiêu cm theo hướng bay (hình mũi tên Toái Kim Tiễn dựng dài về trước gốc)")]
        [SerializeField] internal float arrowFront = 200f;
        [Tooltip("Sét kéo về sau đầu mũi tên bao xa (cm)")]
        [SerializeField] internal float arrowTail = 300f;
        [Tooltip("Biên độ giật của tia dọc mũi tên (phần độ dài tia)")]
        [SerializeField] internal float arrowJitter = 0.17f;
        [Tooltip("Bề rộng lõi, hào quang của tia dọc mũi tên (cm)")]
        [SerializeField] internal float arrowCoreWidth = 7f, arrowGlowWidth = 34f;
        [Tooltip("Cỡ quầng sáng ở đầu mũi tên (cm, đường kính)")]
        [SerializeField] internal float arrowHeadGlow = 120f;
        [Tooltip("Bán kính vệt sáng mũi tên hắt xuống đất (ô)")]
        [SerializeField] internal float arrowGroundLight = 1.1f;
        [Tooltip("Độ đậm vệt sáng mũi tên hắt xuống đất")]
        [SerializeField] internal float arrowGroundAlpha = 0.32f;

        [Header("Giai đoạn 2: điểm kích nổ (chớp lóe, tia lửa, rung màn hình)")]
        [Tooltip("Độ cao chỗ chớp lóe so với chân mục tiêu (cm; mũi tên bay ở 100 cm)")]
        [SerializeField] internal float flashHeight = 100f;
        [Tooltip("Đường kính chớp lõi, quầng ngoài (cm)")]
        [SerializeField] internal float flashSize = 170f, haloSize = 320f;
        [Tooltip("Thời gian sống của chớp lõi, quầng ngoài (giây)")]
        [SerializeField] internal float flashLife = 0.16f, haloLife = 0.4f;
        [Tooltip("Số vệt sao chớp, dài (cm), sống (giây)")]
        [Range(0, 8)] [SerializeField] internal int streakCount = 4;
        [SerializeField] internal float streakLength = 300f, streakLife = 0.13f;
        [Tooltip("Số tia sét giáng từ chỗ chớp xuống đất, thời gian sống (giây)")]
        [Range(0, 4)] [SerializeField] internal int strikeBolts = 2;
        [SerializeField] internal float strikeLife = 0.16f;
        [Tooltip("Số tia lửa mỗi vụ nổ ở mức hiệu ứng Cao (Trung bình, Thấp bớt theo FxLevel); trần cứng 48")]
        [Range(0, 48)] [SerializeField] internal int sparkCount = 40;
        [Tooltip("Tốc độ tia lửa (m mỗi giây theo cỡ nhân vật), thời gian sống (giây), hệ số trọng lực")]
        [SerializeField] internal float sparkSpeed = 7f, sparkLife = 0.45f, sparkGravity = 0.5f;
        [Tooltip("Bề ngang tia lửa (cm) và độ kéo dài theo vận tốc (Stretched Billboard)")]
        [SerializeField] internal float sparkSize = 11f, sparkStretch = 0.13f;
        [Tooltip("Rung màn hình khi nổ trong khung nhìn")]
        [SerializeField] internal bool shake = true;
        [Tooltip("Biên độ rung (đơn vị thế giới; 0,03 khoảng 4 điểm ảnh ở zoom gần), thời gian (giây), tần số (Hz)")]
        [SerializeField] internal float shakeAmplitude = 0.035f, shakeTime = 0.12f, shakeFreq = 34f;

        [Header("Giai đoạn 3: lan tỏa trên đất (vòng xung kích méo, sét đất, vết cháy)")]
        [Tooltip("Bán kính vùng hình so với bán kính nổ của chiêu (SkillDef.Blast)")]
        [SerializeField] internal float aoeScale = 1f;
        [Tooltip("Vòng xung kích: thời gian sống, thời gian loang tới mép (giây), bán kính lúc đầu (phần bán kính nổ)")]
        [SerializeField] internal float ringLife = 0.55f, ringGrow = 0.3f, ringStart = 0.15f;
        [Tooltip("Vòng xung kích: bề dày vành (phần bán kính), độ méo mép, tần số méo, sợi điện, sáng lòng vòng, tốc độ trôi nhiễu")]
        [SerializeField] internal float ringWidth = 0.05f, ringNoise = 0.1f, ringNoiseFreq = 3f, ringCrackle = 1f, ringFill = 0.2f, ringDrift = 3f;
        [Tooltip("Vòng xung kích: đẩy sáng, làm tối nền dưới quầng (0 là cộng sáng thuần)")]
        [SerializeField] internal float ringBoost = 1.15f;
        [Range(0, 1)] [SerializeField] internal float ringDarken = 0.45f;
        [Tooltip("Số nhánh sét chạy trên đất (ngẫu nhiên trong khoảng)")]
        [Range(0, 8)] [SerializeField] internal int groundBoltsMin = 3;
        [Range(0, 8)] [SerializeField] internal int groundBoltsMax = 5;
        [Tooltip("Nhánh sét đất: thời gian sống, thời gian vươn tới mép (giây), biên độ giật (phần độ dài), xác suất rẽ nhánh phụ")]
        [SerializeField] internal float groundBoltLife = 0.5f, groundBoltGrow = 0.07f, groundBoltJitter = 0.22f, groundForkChance = 0.6f;
        [Tooltip("Bề rộng lõi, hào quang của sét đất và sét giáng (cm)")]
        [SerializeField] internal float groundCoreWidth = 7f, groundGlowWidth = 26f;
        [Tooltip("Vệt sáng trên đất ở tâm nổ (thay Light 2D): thời gian (giây), độ đậm, cỡ (phần bán kính nổ)")]
        [SerializeField] internal float groundLightLife = 0.7f, groundLightAlpha = 0.6f, groundLightScale = 1.35f;
        [Tooltip("Vết cháy xém: thời gian sống (giây, mờ hẳn lúc đó), lúc bắt đầu mờ, độ đậm, cỡ (phần bán kính nổ)")]
        [SerializeField] internal float scorchLife = 1.5f, scorchHold = 0.45f, scorchAlpha = 0.95f, scorchScale = 0.7f;
        [Tooltip("Than hồng trong vết cháy: thời gian (giây)")]
        [SerializeField] internal float emberLife = 0.8f;

        [Header("Hiệu năng WebGL (pool, trần)")]
        [Tooltip("Số vụ nổ vẽ cùng lúc; quá thì vụ cũ nhất tắt sớm")]
        [Range(1, 12)] [SerializeField] internal int maxBlasts = 6;
        [Tooltip("Số mũi tên có sét cùng lúc")]
        [Range(1, 12)] [SerializeField] internal int maxArrows = 6;
        [Tooltip("Số nguồn sáng giả (quầng đầu mũi tên và vệt sáng trên đất, thay Light 2D) cùng lúc")]
        [Range(0, 8)] [SerializeField] internal int maxLights = 4;
        [Tooltip("Giữ hình tan gốc JX2 (sao tím fx0337) ở chỗ nổ; tắt thì chỉ còn hình của bộ Lôi")]
        [SerializeField] internal bool keepJx2Vanish = false;

        static LightningFxSettings cur;
        /// <summary>Bộ thông số đang dùng: tệp trong Resources, thiếu thì bản mặc định dựng trong bộ nhớ</summary>
        public static LightningFxSettings Get()
        {
            if (cur != null) return cur;
            cur = Resources.Load<LightningFxSettings>(PATH);
            if (cur == null) { cur = CreateInstance<LightningFxSettings>(); cur.name = "LightningFxSettings (mặc định)"; cur.hideFlags = HideFlags.DontSave; }
            return cur;
        }
    }
}
