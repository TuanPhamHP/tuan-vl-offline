using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thông số hiệu ứng Dương Gia Lưu Quang Tuyệt Ảnh Tiễn (jx744, chủ dự án giao 29/12/2026; bản 3 cùng ngày: 9 đợt nối đuôi, mỗi đợt 4 mũi,
    /// bắn chéo từ trên cao xuống như video JX2). Mũi là chính hình mũi Liên Xạ Thuật bản 5 (LightningFx.LienXa.cs, LienXaFxSettings cho hình,
    /// độ dài, đời của dải, vòng gió) thu nhỏ theo size, tông màu theo các màu ở đây (vàng kim chốt 29/12/2026, đổi sang tím chốt 00:20 30/12/2026). Bộ vẽ là
    /// LightningFx.LuuQuang.cs. Tinh chỉnh trên Inspector ở Assets/Game/Runtime/Resources/LuuQuangFxSettings.asset; thiếu tệp thì dùng giá trị
    /// mặc định ở đây. Đơn vị: cm theo cỡ nhân vật JX2, ô là ô sim, giây là giờ thật.
    /// </summary>
    [CreateAssetMenu(fileName = "LuuQuangFxSettings", menuName = "LacKiem/Luu Quang Fx Settings")]
    public sealed class LuuQuangFxSettings : ScriptableObject
    {
        public const string PATH = "LuuQuangFxSettings";

        [Header("Màu tím (chủ dự án chốt 00:20 30/12/2026): lõi trắng ánh tím, quầng và dải khói tím #B06CFF tới #7A2BD9, mép mờ hẳn")]
        [Tooltip("Màu lõi mũi, vệt lõi (trắng ánh tím, sáng nhất)")]
        [SerializeField] internal Color coreColor = new Color(0.97f, 0.92f, 1f, 1f);
        [Tooltip("Màu quầng tím quanh mũi, lóe trúng (#B06CFF)")]
        [SerializeField] internal Color glowColor = new Color(0.69f, 0.42f, 1f, 1f);
        [Tooltip("Màu tím đậm (vệt trên đất, bóng mờ đọng, #7A2BD9)")]
        [SerializeField] internal Color deepColor = new Color(0.48f, 0.17f, 0.85f, 1f);
        [Tooltip("Bóng mờ tím sẫm mềm dưới mũi (trộn alpha, để mũi sáng còn đọc được trên nền sáng)")]
        [SerializeField] internal Color shadowColor = new Color(0.12f, 0.03f, 0.2f, 0.4f);
        [Tooltip("Dải thân của mũi: màu sát mũi, giữa, cuối (mờ hẳn); bản 5 dải dày 3,5 lần nên độ đậm thấp để bốn làn chồng nhau không cháy trắng")]
        [SerializeField] internal Color ribbonHead = new Color(0.9f, 0.8f, 1f, 0.34f), ribbonColor = new Color(0.69f, 0.42f, 1f, 0.28f), ribbonTail = new Color(0.48f, 0.17f, 0.85f, 0f);
        [Tooltip("Sợi khói quấn quanh dải: tím đậm hơn quầng")]
        [SerializeField] internal Color wispColor = new Color(0.6f, 0.3f, 0.95f, 0.35f);
        [Tooltip("Vòng gió dẹt ở miệng cung và giữa đường bay")]
        [SerializeField] internal Color ringColor = new Color(0.92f, 0.85f, 1f, 0.8f);
        [Tooltip("Đẩy sáng lõi (giả HDR, không có bloom), quầng; độ làm tối nền dưới quầng (giữ màu trên nền sáng)")]
        [SerializeField] internal float coreBoost = 2.2f, glowBoost = 1.1f;
        [Range(0, 1)] [SerializeField] internal float glowDarken = 0.3f;

        [Header("Mũi Liên Xạ thu nhỏ")]
        [Tooltip("Cỡ so với mũi Liên Xạ Thuật bản 5 (bề rộng dải, cỡ giọt năng lượng, vòng gió); 4 mũi một đợt cách nhau 0,6 ô nên phải nhỏ để không nhòe")]
        [Range(0.2f, 1.2f)] [SerializeField] internal float size = 0.5f;
        [Tooltip("Phần biên độ lượn ngang, đứng so với Liên Xạ (lượn ít để các làn song song không cắt nhau)")]
        [Range(0, 1)] [SerializeField] internal float wave = 0.15f;
        [Tooltip("Đầu mũi tên thay giọt năng lượng của Liên Xạ (chủ dự án chốt 20:10 29/12/2026): mũi nhọn tam giác, hai ngạnh, thân đặc, viền tối mảnh; "
                 + "không lông đuôi, không thân gỗ (thân vẫn là dải khói)")]
        [SerializeField] internal bool arrowHead = true;
        [Tooltip("Dài, rộng đầu mũi tên (cm, ngang hai ngạnh; bản 5 gấp 3,5 lần bản 4 là 42 × 26), đẩy sáng thân")]
        [SerializeField] internal float headLength = 147f, headWidth = 91f, headBoost = 0.7f;
        [Tooltip("Màu thân đầu mũi tên (tím, cộng sáng), bóng tối quanh (trộn alpha; bản mềm để rất nhẹ cho đọc được trên nền sáng mà không cản độ mờ ra mép)")]
        [SerializeField] internal Color headColor = new Color(0.69f, 0.42f, 1f, 1f), outlineColor = new Color(0.1f, 0.02f, 0.18f, 0.45f);
        [Tooltip("Bản 5 (chủ dự án chốt 20:40 29/12/2026): độ dày dải so với bản 4 (3,5 lần), mặt cắt mềm sáng dần vào giữa thay nét cọ, đầu mũi tên mềm có lõi sáng nhất")]
        [SerializeField] internal float thick = 3.5f;
        [Tooltip("Giãn khoảng cách hình giữa các làn mũi so với đường bay sim (chủ dự án chốt 21:10 29/12/2026: thêm 10%); sim giữ nguyên làn 0,6 ô")]
        [SerializeField] internal float laneSpread = 1.1f;
        [Tooltip("Số mũi hình mỗi đợt 4 mũi sim (chủ dự án chốt 23:50 29/12/2026: 7; sim vẫn 4 mũi, sát thương không đổi): mũi thêm vào khe giữa mũi thật")]
        [Range(4, 12)] [SerializeField] internal int perWave = 7;
        [Tooltip("Phần đời của dải so với Liên Xạ, tức độ dài mũi (bản 8 là 0,3, khoảng 6 ô, để các đợt tách thành từng chùm; bản 9 chủ dự án chốt 30/12/2026 "
                 + "kéo dài thêm 45%: 0,435, khoảng 8,7 ô)")]
        [Range(0.1f, 1)] [SerializeField] internal float trailLife = 0.435f;
        [Tooltip("So le trong đợt cho thành chùm tên, không thành hàng rào: lệch ngang tối đa (ô), lệch trước sau tối đa (ô), ổn định theo đợt")]
        [SerializeField] internal float jitterLat = 0.12f, jitterLead = 0.5f;
        [SerializeField] internal bool soft = true;
        [Tooltip("Độ cao bay khi cưỡi (hình JX2 của người bắn nhảy khỏi ngựa lên khoảng 4,5 m), khi đi bộ (cm): mũi bay thẳng ngang ở độ cao này suốt "
                 + "đường bay, lóe trúng ở đó (chủ dự án chốt 23:50 29/12/2026); minLift là độ cao thấp nhất khi soi trong khung")]
        [SerializeField] internal float mountLift = 430f, footLift = 260f, minLift = 45f;
        [Tooltip("Chỗ rời dây lùi sau người chừng này ô khi cưỡi (hình nhảy JX2 bật ra sau lưng ngựa)")]
        [SerializeField] internal float mountBack = 0.3f;

        [Header("Đuôi khói (bản 9, chủ dự án chốt 30/12/2026): khói tím xám mềm sau đuôi dải mỗi mũi, nở to, bay lên nhẹ rồi tan")]
        [SerializeField] internal bool smoke = true;
        [Tooltip("Màu khói (trộn alpha, không cộng sáng, để đọc được trên nền sáng); alpha là độ đậm lúc đậm nhất")]
        [SerializeField] internal Color smokeColor = new Color(0.6f, 0.54f, 0.7f, 0.62f);
        [Tooltip("Số cụm khói mỗi giây mỗi mũi ở mức Cao (Trung bình một nửa, Thấp không có), cỡ lúc phát (cm), cỡ lúc tan so với lúc phát, đời (giây)")]
        [SerializeField] internal float smokeRate = 30f, smokeSize = 55f, smokeGrow = 2.2f, smokeLife = 0.45f;
        [Tooltip("Chỗ phát khói trên dải, tính từ đuôi dải về đầu mũi (0 là đúng đuôi, nơi dải đã mờ hẳn; 1 là đầu mũi)")]
        [Range(0, 1)] [SerializeField] internal float smokeAt = 0.3f;
        [Tooltip("Tốc bay lên (cm mỗi giây), độ tản ngang lúc phát (cm), độ trôi ngược hướng bay (phần tốc mũi, rất nhỏ cho khói đọng lại sau mũi)")]
        [SerializeField] internal float smokeRise = 45f, smokeSpread = 18f, smokeDrift = 0.03f;
        [Tooltip("Số cụm khói cùng lúc tối đa")]
        [Range(50, 2000)] [SerializeField] internal int maxSmoke = 700;

        [Header("Vầng cung lúc mỗi đợt mũi rời dây (ở độ cao rời dây)")]
        [Tooltip("Cỡ vầng cung trăng khuyết theo trục dài (cm, khoảng 1,5 lần bề ngang một đợt 4 mũi), bề dày so với trục dài")]
        [SerializeField] internal float crescentSize = 150f, crescentThick = 0.45f;
        [Tooltip("Cách trước người (ô), thời gian co rồi bung, thời gian vệt mờ đọng lại")]
        [SerializeField] internal float crescentForward = 0.8f, crescentLife = 0.15f, crescentLinger = 0.3f;
        [Tooltip("Vệt lóe ngang (lens flare dẹt) qua tâm vầng cung: dài (cm), dày so với dài, thời gian")]
        [SerializeField] internal float flareLength = 360f, flareThick = 0.05f, flareLife = 0.2f;

        [Header("Trúng")]
        [Tooltip("Lóe chữ thập (X hay + xen kẽ): cỡ (cm), thời gian; quầng tím đọng lại: cỡ, thời gian (dư âm)")]
        [SerializeField] internal float crossSize = 90f, crossLife = 0.14f, haloSize = 130f, haloLife = 0.4f;
        [Tooltip("Lóe lớn ở mũi đầu của mỗi đợt trúng một mục tiêu (video JX2: khối sáng to hơn người, tia sao tỏa quanh): cỡ khối sáng (cm), "
                 + "thời gian (dài hơn khoảng 0,22 giây giữa hai đợt để lóe nối nhau liên tục như video), độ đậm; cỡ sao tám cánh (cm)")]
        [SerializeField] internal float flashSize = 230f, flashLife = 0.36f, flashAlpha = 0.75f, starSize = 200f;
        [Tooltip("Màu lóe lớn (trắng ánh tím)")]
        [SerializeField] internal Color flashColor = new Color(0.96f, 0.9f, 1f, 1f);
        [Tooltip("Tia theo hướng bay mỗi lần trúng ở mức Cao (Trung bình 1): số, tốc (m mỗi giây), đời (giây), cỡ (cm)")]
        [Range(0, 6)] [SerializeField] internal int hitSparks = 2;
        [SerializeField] internal float hitSparkSpeed = 7f, hitSparkLife = 0.2f, hitSparkSize = 8f;
        [Tooltip("Vệt lóe trên đất theo hướng bay: dài (ô), thời gian mờ, độ đậm")]
        [SerializeField] internal float glintLength = 0.9f, glintLife = 0.55f, glintAlpha = 0.65f;

        [Tooltip("Một mục tiêu dính nhiều mũi cùng đợt: mũi đầu có đủ lóe lớn, quầng, vệt đất; tới mũi thứ crossOnly chỉ còn lóe nhỏ; sau đó chỉ còn tia (cộng sáng chồng nhau thành khối sáng)")]
        [Range(1, 12)] [SerializeField] internal int crossOnly = 4;

        [Header("Tầng Lưu Quang Tứ Tán (cả lần tung, sim gieo theo SkillDef.Ups)")]
        [Tooltip("Số vệt sáng bật ra các hướng mỗi lần trúng ở mức Cao (Trung bình bớt một), tốc (m mỗi giây), đời (giây), cỡ (cm)")]
        [Range(0, 6)] [SerializeField] internal int tuTanStreaks = 4;
        [SerializeField] internal float tuTanSpeed = 11f, tuTanLife = 0.15f, tuTanSize = 10f;

        [Header("Tầng Quang Duệ Ảnh Đao (cả lần tung)")]
        [Tooltip("Cỡ sóng lưỡi trăng khuyết (cm), kéo ngang, kéo dọc, thời gian chém qua, thời gian bóng mờ đọng lại")]
        [SerializeField] internal float bladeSize = 170f, bladeScaleX = 1.8f, bladeScaleY = 0.6f, bladeLife = 0.2f, bladeLinger = 0.4f;
        [Tooltip("Màu lưỡi trắng ánh tím")]
        [SerializeField] internal Color bladeColor = new Color(0.95f, 0.9f, 1f, 1f);

        [Header("Hiệu năng")]
        [Tooltip("Số mũi cùng lúc (mỗi đợt hình 7 mũi; dải khói Liên Xạ sống 0,4 giây nên khoảng 5 đợt cùng hiện)")]
        [Range(1, 64)] [SerializeField] internal int maxNeedles = 48;
        [Tooltip("Số lần trúng đang vẽ cùng lúc")]
        [Range(1, 32)] [SerializeField] internal int maxImpacts = 16;
        [Tooltip("Giữ hình mũi tên bay và hình tan gốc JX2 (fx0343, fx0344); tắt thì chỉ còn mũi kiếm khí")]
        [SerializeField] internal bool keepJx2Fly = false;

        static LuuQuangFxSettings cur;
        /// <summary>Bộ thông số đang dùng: tệp trong Resources, thiếu thì bản mặc định dựng trong bộ nhớ</summary>
        public static LuuQuangFxSettings Get()
        {
            if (cur != null) return cur;
            cur = Resources.Load<LuuQuangFxSettings>(PATH);
            if (cur == null) { cur = CreateInstance<LuuQuangFxSettings>(); cur.name = "LuuQuangFxSettings (mặc định)"; cur.hideFlags = HideFlags.DontSave; }
            return cur;
        }
    }
}
