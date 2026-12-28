// Vòng xung kích của vụ nổ Lôi (Runtime/World/Fx/LightningFx.cs, giai đoạn 3): tấm tứ giác nằm trên đất, mọi hình tính trong shader
// (thay Shader Graph: dự án chỉ có shader HLSL viết tay). uv 0..1 của tấm, tâm vòng ở giữa, bán kính 1 là mép tấm.
// Mép vòng méo theo hai tầng nhiễu giá trị lấy mẫu trên vòng tròn hướng (cos, sin của góc nhân tần số, nên không có đường nối ở góc 0):
// tầng thưa làm vòng lồi lõm, tầng dày (gấp 4) làm mép răng cưa; hai tầng trôi ngược chiều theo _Phase nên vòng run rẩy như năng lượng
// bất ổn chứ không thành elip đều. Vành có lõi mảnh trắng vàng đứt quãng theo nhiễu, quầng tím rộng hai bên, lòng vòng sáng nhẹ dần ra mép
// (_Fill), vệt điện ngắn xuyên ngang vành ở các góc nhiễu nhọn (_Crackle).
// Màu: chỗ nóng (lõi vành, vệt điện) là _ColorIn, lan ra là _ColorOut; cộng sáng nhân trước alpha (Blend One OneMinusSrcAlpha) với nền dưới
// tối đi theo _Occl để quầng tím giữ màu trên nền sáng (0 là cộng sáng thuần). Nhiễu băm không dùng sin (hash12 của Dave Hoskins) cho
// đúng như nhau trên WebGL 2. Không ghi Z, thử Z (người đứng trên vòng che vòng).
Shader "LacKiem/LightningRing"
{
    Properties
    {
        _ColorIn ("Màu lõi", Color) = (1, 0.9, 0.6, 1)
        _ColorOut ("Màu quầng", Color) = (0.46, 0.34, 1, 1)
        _Radius ("Bán kính (phần của tấm)", Float) = 0.6
        _Width ("Bề dày vành (phần bán kính)", Float) = 0.04
        _Noise ("Độ méo mép", Float) = 0.1
        _Freq ("Tần số méo", Float) = 3
        _Seed ("Hạt giống", Float) = 0
        _Phase ("Pha trôi", Float) = 0
        _Alpha ("Độ đậm", Float) = 1
        _Fill ("Sáng lòng vòng", Float) = 0.2
        _Crackle ("Vệt điện", Float) = 0.8
        _Boost ("Additive Boost (HDR)", Float) = 1.2
        _Occl ("Darken Below", Float) = 0.45
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "LightningRing"
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ColorIn, _ColorOut;
                float _Radius, _Width, _Noise, _Freq, _Seed, _Phase, _Alpha, _Fill, _Crackle, _Boost, _Occl;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = i.uv;
                return o;
            }

            float Hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            float VNoise(float2 p)
            {
                float2 i = floor(p), f = frac(p), u = f * f * (3 - 2 * f);
                float a = Hash12(i), b = Hash12(i + float2(1, 0)), c = Hash12(i + float2(0, 1)), d = Hash12(i + float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2 - 1;
                float d = length(p);
                float2 c = p / max(d, 1e-4);
                // Méo mép: tầng thưa (lồi lõm) và tầng dày (răng cưa), trôi ngược chiều
                float n1 = VNoise(c * _Freq + _Seed + float2(_Phase * 0.9, -_Phase * 0.6));
                float n2 = VNoise(c * (_Freq * 4) + _Seed * 1.7 + float2(-_Phase * 2.3, _Phase * 1.9));
                float r = max(_Radius * (1 + _Noise * ((n1 * 0.62 + n2 * 0.38) * 2 - 1)), 1e-3);
                float w = max(_Width * _Radius, 0.003);
                float x = (d - r) / w;
                // Vành: lõi mảnh đứt quãng theo nhiễu dày, thân vành, quầng rộng
                float seg = smoothstep(0.2, 0.7, n2);
                float core = exp(-x * x * 6) * seg * seg;
                float rim = exp(-x * x) * (0.3 + 0.7 * seg);
                float haze = exp(-abs(x) * 0.3) * 0.2 * (0.6 + 0.4 * n1);
                // Lòng vòng sáng nhẹ dần ra mép, tắt ngoài vành
                float fill = pow(saturate(d / r), 4) * saturate(1 - x) * _Fill;
                // Vệt điện: ở các góc nhiễu nhọn có vệt sáng ngắn chạy ngang qua vành (theo bán kính), đổi chỗ nhanh theo pha
                float an = VNoise(c * (_Freq * 9) + _Seed * 2.3 + float2(_Phase * 3.1, -_Phase * 2.7));
                float sx = (d - r) / (w * 5);
                float crack = pow(saturate((an - 0.6) / 0.4), 2) * exp(-sx * sx) * _Crackle;
                float hot = saturate(core * 1.4 + crack);
                half3 col = lerp(_ColorOut.rgb, _ColorIn.rgb, hot);
                float e = (rim * 0.8 + core * 0.6 + haze + fill + crack) * _Alpha * (1 - smoothstep(0.9, 1.0, d));
                return half4(col * (e * _Boost), saturate(e * _Occl));
            }
            ENDHLSL
        }
    }
}
