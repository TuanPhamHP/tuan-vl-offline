using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thông số hiệu ứng Dương Gia Lưu Quang Tuyệt Ảnh Tiễn (jx744, chủ dự án giao 29/12/2026: kim kiếm khí như sao băng, bóng mờ "Tuyệt Ảnh",
    /// hai tầng Lưu Quang Tứ Tán và Quang Duệ Ảnh Đao). Bộ vẽ là LightningFx.LuuQuang.cs, dùng chung kho tấm, vệt, hạt, shader với Liên Xạ Thuật và
    /// Toái Kim Tiễn. Tinh chỉnh trên Inspector ở Assets/Game/Runtime/Resources/LuuQuangFxSettings.asset; thiếu tệp thì dùng giá trị mặc định ở
    /// đây. Đơn vị: cm theo cỡ nhân vật JX2, ô là ô sim, giây là giờ thật.
    /// </summary>
    [CreateAssetMenu(fileName = "LuuQuangFxSettings", menuName = "LacKiem/Luu Quang Fx Settings")]
    public sealed class LuuQuangFxSettings : ScriptableObject
    {
        public const string PATH = "LuuQuangFxSettings";

        [Header("Màu: lõi trắng chói, quầng và vệt lam băng")]
        [Tooltip("Màu lõi kim (cháy trắng nhờ coreBoost)")]
        [SerializeField] internal Color coreColor = new Color(1f, 1f, 1f, 1f);
        [Tooltip("Màu quầng lam băng nhạt")]
        [SerializeField] internal Color glowColor = new Color(0.682f, 0.933f, 0.933f, 1f);
        [Tooltip("Màu lam băng đậm (đuôi vệt, vết trên đất)")]
        [SerializeField] internal Color deepColor = new Color(0f, 0.749f, 1f, 1f);
        [Tooltip("Bóng mờ xanh đậm mềm dưới kim (trộn alpha, để kim trắng còn đọc được trên nền sáng; không phải viền cứng)")]
        [SerializeField] internal Color shadowColor = new Color(0.02f, 0.08f, 0.2f, 0.35f);
        [Tooltip("Dải khói bạc của kim: màu sát kim, giữa, cuối (mờ hẳn)")]
        [SerializeField] internal Color trailHeadColor = new Color(1f, 1f, 1f, 0.9f), trailMidColor = new Color(0.682f, 0.933f, 0.933f, 0.55f), trailTailColor = new Color(0f, 0.749f, 1f, 0f);
        [Tooltip("Đẩy sáng lõi (giả HDR 2,2, không có bloom)")]
        [SerializeField] internal float coreBoost = 2.2f;
        [Tooltip("Đẩy sáng quầng, vệt")]
        [SerializeField] internal float glowBoost = 1.1f;
        [Tooltip("Độ làm tối nền dưới quầng, vệt (giữ màu lam trên nền sáng)")]
        [Range(0, 1)] [SerializeField] internal float glowDarken = 0.3f;

        [Header("Kim bạc trắng (rộng : dài khoảng 1 : 8)")]
        [Tooltip("Dài, rộng của lõi kim hình giọt dài (cm)")]
        [SerializeField] internal float needleLength = 80f, needleWidth = 10f;
        [Tooltip("Quầng lam băng quanh kim: dài, rộng so với lõi")]
        [SerializeField] internal float glowLength = 1.6f, glowWidth = 3f;
        [Tooltip("Kim thấy ngắn đi khi bay dọc màn hình; giữ lại phần này của chiều dài")]
        [Range(0, 1)] [SerializeField] internal float keepLength = 0.4f;
        [Tooltip("Độ cao lúc rời dây khi cưỡi, khi đi bộ (cm); kim hạ dần như sao băng dropPerTile cm mỗi ô, thấp nhất minLift")]
        [SerializeField] internal float mountLift = 190f, footLift = 140f, dropPerTile = 18f, minLift = 60f;
        [Tooltip("Số bóng mờ Tuyệt Ảnh bám sau kim (mức Thấp bỏ, Trung bình một), cách nhau (ô), độ đậm bóng đầu")]
        [Range(0, 2)] [SerializeField] internal int ghostCount = 2;
        [SerializeField] internal float ghostGap = 0.6f, ghostAlpha = 0.5f;

        [Header("Dải khói bạc (nét cọ như Liên Xạ Thuật bản 5, mảnh hơn), hạt sao rơi")]
        [Tooltip("Đời của vệt lõi, dải quầng (giây): mỗi điểm trên đường bay tắt sau chừng này giây kể từ lúc kim đi qua (bản yêu cầu 0,2 giây)")]
        [SerializeField] internal float coreLife = 0.12f, glowLife = 0.22f;
        [Tooltip("Bề rộng ở sát kim (cm), thuôn về 0; hai làn kim cách nhau 0,2 ô nên dải phải mảnh, không thì cả hàng nhòe thành một mảng")]
        [SerializeField] internal float coreWidth = 3.5f, ribbonWidth = 13f;
        [Tooltip("Ánh sáng chảy: dải lượn lên xuống (cm), bước sóng (ô); không lượn ngang để các làn song song không cắt nhau")]
        [SerializeField] internal float waveLift = 9f, waveLength = 2.2f;
        [Tooltip("Số hạt sao rơi lại dọc đường bay mỗi kim ở mức Cao (Trung bình 1, Thấp 0); kim ở làn lẻ bớt một")]
        [Range(0, 4)] [SerializeField] internal int sparkles = 2;
        [Tooltip("Đời (giây), cỡ (cm) của hạt sao, cứ chừng này ô đường bay rơi một hạt")]
        [SerializeField] internal float sparkleLife = 0.3f, sparkleSize = 11f, sparkleEvery = 0.9f;

        [Header("Vầng cung lúc mỗi hàng tên rời dây")]
        [Tooltip("Cỡ vầng cung trăng khuyết theo trục dài (cm, khoảng 1,5 lần bề ngang tường tên), bề dày so với trục dài")]
        [SerializeField] internal float crescentSize = 230f, crescentThick = 0.45f;
        [Tooltip("Cách trước người (ô), độ cao tâm (cm), thời gian co rồi bung, thời gian vệt mờ đọng lại")]
        [SerializeField] internal float crescentForward = 0.8f, crescentHeight = 150f, crescentLife = 0.15f, crescentLinger = 0.4f;
        [Tooltip("Vệt lóe ngang (lens flare dẹt) qua tâm vầng cung: dài (cm), dày so với dài, thời gian")]
        [SerializeField] internal float flareLength = 360f, flareThick = 0.05f, flareLife = 0.2f;

        [Header("Trúng")]
        [Tooltip("Lóe chữ thập (X hay + xen kẽ): cỡ (cm), thời gian; quầng lam đọng lại: cỡ, thời gian (dư âm)")]
        [SerializeField] internal float crossSize = 60f, crossLife = 0.14f, haloSize = 100f, haloLife = 0.4f;
        [Tooltip("Tia kim theo hướng bay mỗi lần trúng ở mức Cao (Trung bình 1): số, tốc (m mỗi giây), đời (giây), cỡ (cm)")]
        [Range(0, 6)] [SerializeField] internal int hitSparks = 2;
        [SerializeField] internal float hitSparkSpeed = 7f, hitSparkLife = 0.2f, hitSparkSize = 8f;
        [Tooltip("Vệt lóe trên đất theo hướng bay: dài (ô), thời gian mờ, độ đậm")]
        [SerializeField] internal float glintLength = 0.9f, glintLife = 0.55f, glintAlpha = 0.65f;

        [Tooltip("Một mục tiêu dính nhiều kim cùng hàng: kim đầu có đủ lóe, quầng, vệt đất; tới kim thứ crossOnly chỉ còn lóe nhỏ; sau đó chỉ còn tia (cộng sáng chồng nhau thành khối trắng)")]
        [Range(1, 12)] [SerializeField] internal int crossOnly = 4;

        [Header("Tầng Lưu Quang Tứ Tán (hàng tên cuối, sim gieo theo SkillDef.Ups)")]
        [Tooltip("Số vệt sáng bật ra các hướng mỗi lần trúng ở mức Cao (Trung bình bớt một), tốc (m mỗi giây), đời (giây), cỡ (cm)")]
        [Range(0, 6)] [SerializeField] internal int tuTanStreaks = 4;
        [SerializeField] internal float tuTanSpeed = 11f, tuTanLife = 0.15f, tuTanSize = 10f;

        [Header("Tầng Quang Duệ Ảnh Đao (hàng tên cuối)")]
        [Tooltip("Cỡ sóng lưỡi trăng khuyết (cm), kéo ngang, kéo dọc, thời gian chém qua, thời gian bóng mờ đọng lại")]
        [SerializeField] internal float bladeSize = 170f, bladeScaleX = 1.8f, bladeScaleY = 0.6f, bladeLife = 0.2f, bladeLinger = 0.4f;
        [Tooltip("Màu lưỡi bạc trắng")]
        [SerializeField] internal Color bladeColor = new Color(0.93f, 0.97f, 1f, 1f);

        [Header("Hiệu năng")]
        [Tooltip("Số kim cùng lúc (một hàng 6 tới 12 kim)")]
        [Range(1, 48)] [SerializeField] internal int maxNeedles = 36;
        [Tooltip("Số lần trúng đang vẽ cùng lúc")]
        [Range(1, 32)] [SerializeField] internal int maxImpacts = 16;
        [Tooltip("Giữ hình mũi tên bay và hình tan gốc JX2 (fx0343, fx0344); tắt thì chỉ còn kim kiếm khí")]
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
