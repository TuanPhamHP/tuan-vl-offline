// Shader nền map (WorldView.BuildGroundTex): texture chất liệu thật lấy mẫu theo tọa độ sim (UV0 = x, y của ô), lặp mỗi _Size ô.
// Bốn lớp: 0 nền theo kiểu map, 1 đường, 2 đá/sỏi, 3 phụ (tuyết, rêu, lá...). Trọng số lớp 1..3 và nước ở _Splat (mỗi texel một ô,
// lọc song tuyến), tra ở tọa độ uốn theo nhiễu hai tầng rồi cắt mềm ở 0,5, nên mép cong tự nhiên, không bậc thang theo ô.
// Màu đỉnh a là độ tối về màu sương (ô bị chặn, tường). Ngoài map (dải WorldView.SKIRT) ngả dần về _Haze, màu nền máy quay.
// Chồng lớp theo thứ tự nền, phụ, đá, đường; mép trộn theo độ cao giả (độ sáng texture) để không thẳng băng.
// Chống lộ lặp: uốn UV theo nhiễu, lớp nền lấy mẫu hai lần (lần hai xoay, đổi cỡ) trộn theo nhiễu, nhân độ sáng theo nhiễu thưa.
// Ánh sáng hướng cố định như LacKiemNature (_LightDir trong không gian thế giới, quy về khung mặt đất của Iso.Tilt) đọc normal map.
// Không có LightMode nên Renderer 2D vẽ trong lượt SRPDefaultUnlit như LacKiemUnlit; vẽ đục, không ghi độ sâu.
Shader "LacKiem/Ground"
{
    Properties
    {
        _Tex0 ("Lớp 0 nền", 2D) = "white" {}
        _Tex1 ("Lớp 1 đường", 2D) = "white" {}
        _Tex2 ("Lớp 2 đá sỏi", 2D) = "white" {}
        _Tex3 ("Lớp 3 phụ", 2D) = "white" {}
        [Normal] _Nrm0 ("Normal 0", 2D) = "bump" {}
        [Normal] _Nrm1 ("Normal 1", 2D) = "bump" {}
        [Normal] _Nrm2 ("Normal 2", 2D) = "bump" {}
        [Normal] _Nrm3 ("Normal 3", 2D) = "bump" {}
        _Tint0 ("Màu nhân 0", Color) = (1, 1, 1, 1)
        _Tint1 ("Màu nhân 1", Color) = (1, 1, 1, 1)
        _Tint2 ("Màu nhân 2", Color) = (1, 1, 1, 1)
        _Tint3 ("Màu nhân 3", Color) = (1, 1, 1, 1)
        _Size ("Cỡ lặp (ô) từng lớp", Vector) = (3.5, 4, 2.5, 4)
        _NrmK ("Độ nổi normal từng lớp", Vector) = (1, 1, 1, 1)
        _Warp ("Uốn UV (ô) từng lớp", Vector) = (0.6, 0.4, 0.2, 0.6)
        _Fog ("Màu sương (ô chặn)", Color) = (0.1, 0.15, 0.12, 1)
        _WaterA ("Nước nông", Color) = (0.17, 0.42, 0.45, 1)
        _WaterB ("Nước sâu", Color) = (0.08, 0.22, 0.26, 1)
        _LightDir ("Hướng sáng (thế giới)", Vector) = (-0.55, 0.65, -0.52, 0)
        _ShadeColor ("Màu chỗ khuất", Color) = (0.8, 0.82, 0.92, 1)
        _HBlend ("Trộn theo độ cao", Range(0, 0.6)) = 0.45
        _Macro ("Loang sáng tối", Range(0, 0.5)) = 0.16
        _Splat ("Trọng số theo ô: đường, đá, phụ, nước", 2D) = "black" {}
        _Map ("Cạnh map, dải ngoài (ô), 1 / cạnh lưới", Vector) = (64, 18, 0.01, 0)
        _Edge ("Mép: uốn thô, uốn mịn (ô), độ mềm", Vector) = (0.9, 0.3, 0.2, 0)
        _Haze ("Sương ngoài map", Color) = (0.12, 0.2, 0.15, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "RenderPipeline" = "UniversalPipeline" }
        Blend One Zero
        ZWrite Off
        ZTest Always
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 pos : POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; half4 col : COLOR; float2 sim : TEXCOORD0; };

            TEXTURE2D(_Tex0); TEXTURE2D(_Tex1); TEXTURE2D(_Tex2); TEXTURE2D(_Tex3);
            TEXTURE2D(_Nrm0); TEXTURE2D(_Nrm1); TEXTURE2D(_Nrm2); TEXTURE2D(_Nrm3);
            // một sampler cho mọi texture (cùng thiết lập lặp, lọc), đỡ trần sampler trên WebGL
            SAMPLER(sampler_Tex0);
            // trọng số theo ô: kẹp mép, lọc song tuyến theo thiết lập của chính texture
            TEXTURE2D(_Splat); SAMPLER(sampler_Splat);

            CBUFFER_START(UnityPerMaterial)
                float4 _Tex0_ST, _Tex1_ST, _Tex2_ST, _Tex3_ST;
                half4 _Tint0, _Tint1, _Tint2, _Tint3;
                float4 _Size, _NrmK, _Warp;
                half4 _Fog, _WaterA, _WaterB, _ShadeColor;
                float4 _LightDir;
                half _HBlend, _Macro;
                float4 _Splat_ST, _Map, _Edge;
                half4 _Haze;
            CBUFFER_END

            // Khung mặt đất trong không gian thế giới (Iso.Tilt): T theo sim +x, B theo sim +y, N vuông góc mặt đất
            static const float3 GT = float3(0.70711, -0.35355, -0.61237);
            static const float3 GB = float3(-0.70711, -0.35355, -0.61237);
            static const float3 GN = float3(0, 0.86603, -0.5);

            float Hash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x);
            }

            // Value noise mượt 0..1
            float VNoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                float a = Hash(i), b = Hash(i + float2(1, 0)), c = Hash(i + float2(0, 1)), d = Hash(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            half Lum(half3 c) { return dot(c, half3(0.3, 0.59, 0.11)); }

            // Hệ số phủ của lớp trên theo trọng số t và độ cao giả hai lớp (mép lởm chởm theo vân texture)
            half Over(half hLo, half hHi, half t)
            {
                half a = hLo * _HBlend + (1 - t), b = hHi * _HBlend + t;
                half m = max(a, b) - 0.15;
                half ba = max(a - m, 0), bb = max(b - m, 0);
                return bb / max(ba + bb, 1e-4);
            }

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(i.pos.xyz);
                o.col = i.col;
                o.sim = i.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 sim = i.sim;
                // uốn UV theo nhiễu thưa (đơn vị ô), mỗi lớp một mức
                float2 wp = float2(VNoise(sim * 0.11), VNoise(sim * 0.11 + 17.3)) * 2 - 1;

                // Lớp 0: hai lần lấy mẫu, lần hai xoay khoảng 34 độ, cỡ lớn hơn, trộn theo nhiễu
                float2 uvA = (sim + wp * _Warp.x) / _Size.x;
                // Bản lấy mẫu thứ hai chỉ lệch chỗ và khác cỡ, không xoay: tranh cỏ vẽ lá chĩa theo hướng nhìn, xoay là lá nằm nghiêng
                float2 sr = sim;
                float2 uvB = sr / (_Size.x * 1.37) + float2(0.37, 0.71);
                // Mép giữa hai bản lấy mẫu hẹp lại: vùng chuyển rộng là hai tranh chồng mờ lên nhau, nhìn nhòe
                half mAB = smoothstep(0.46, 0.54, VNoise(sim * 0.07 + 3.1));
                half3 c0 = lerp(SAMPLE_TEXTURE2D(_Tex0, sampler_Tex0, uvA).rgb, SAMPLE_TEXTURE2D(_Tex0, sampler_Tex0, uvB).rgb, mAB);
                half3 n0 = UnpackNormalScale(SAMPLE_TEXTURE2D(_Nrm0, sampler_Tex0, uvA), _NrmK.x);
                half h0 = Lum(c0);
                c0 *= _Tint0.rgb;

                float2 uv1 = (sim + wp * _Warp.y) / _Size.y;
                half3 c1 = SAMPLE_TEXTURE2D(_Tex1, sampler_Tex0, uv1).rgb;
                half3 n1 = UnpackNormalScale(SAMPLE_TEXTURE2D(_Nrm1, sampler_Tex0, uv1), _NrmK.y);
                half h1 = Lum(c1); c1 *= _Tint1.rgb;

                float2 uv2 = (sim + wp * _Warp.z) / _Size.z;
                half3 c2 = SAMPLE_TEXTURE2D(_Tex2, sampler_Tex0, uv2).rgb;
                half3 n2 = UnpackNormalScale(SAMPLE_TEXTURE2D(_Nrm2, sampler_Tex0, uv2), _NrmK.z);
                half h2 = Lum(c2); c2 *= _Tint2.rgb;

                float2 uv3 = (sim + wp * _Warp.w) / _Size.w;
                half3 c3 = SAMPLE_TEXTURE2D(_Tex3, sampler_Tex0, uv3).rgb;
                half3 n3 = UnpackNormalScale(SAMPLE_TEXTURE2D(_Nrm3, sampler_Tex0, uv3), _NrmK.w);
                half h3 = Lum(c3); c3 *= _Tint3.rgb;

                // Trọng số: tra _Splat ở tọa độ uốn theo nhiễu thô (khoảng 2 ô) cộng nhiễu mịn (vài lần mỗi ô), cắt mềm quanh 0,5
                float2 q1 = float2(VNoise(sim * 0.55 + 3.7), VNoise(sim * 0.55 + 11.3)) - 0.5;
                float2 q2 = float2(VNoise(sim * 2.3 + 5.1), VNoise(sim * 2.3 + 19.7)) - 0.5;
                float2 st = (sim + _Map.y) * _Map.z;
                half4 sp = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, st + (q1 * _Edge.x + q2 * _Edge.y) * _Map.z);
                half3 w = smoothstep(0.5 - _Edge.z, 0.5 + _Edge.z, sp.rgb);
                // nước theo ô chặn của sim: chỉ uốn mịn để bờ không lệch xa ô nước
                half wv = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, st + q2 * (_Edge.y * _Map.z)).a;

                // Chồng lớp: nền, phụ (3), đá (2), đường (1)
                half3 c = c0; half3 n = n0; half h = h0; half f;
                f = Over(h, h3, w.b); c = lerp(c, c3, f); n = lerp(n, n3, f); h = lerp(h, h3, f);
                f = Over(h, h2, w.g); c = lerp(c, c2, f); n = lerp(n, n2, f); h = lerp(h, h2, f);
                f = Over(h, h1, w.r); c = lerp(c, c1, f); n = lerp(n, n1, f);

                // Loang sáng tối thưa để mặt đất không đều màu
                c *= 1 + (VNoise(sim * 0.045 + 9.4) - 0.5) * 2 * _Macro + (VNoise(sim * 0.23 + 1.7) - 0.5) * _Macro;

                // Ánh sáng hướng cố định: pháp tuyến mặt phẳng cho hệ số 1, normal map làm nổi vân
                float3 L = normalize(_LightDir.xyz);
                float3 Lg = float3(dot(L, GT), dot(L, GB), dot(L, GN));
                n = normalize(n);
                half k = (0.45 + 0.55 * saturate(dot(n, Lg))) / (0.45 + 0.55 * saturate(Lg.z));
                c *= k * lerp(_ShadeColor.rgb, half3(1, 1, 1), smoothstep(0.6, 1.0, k));

                // Nước: bờ mềm theo nhiễu, đất sẫm ướt gần bờ, gợn sóng chạy theo thời gian, bọt ở mép
                if (wv > 0.001)
                {
                    c *= lerp(1, 0.7, smoothstep(0.12, 0.45, wv));
                    half wm = smoothstep(0.42, 0.58, wv + (VNoise(sim * 0.7 + 5.3) - 0.5) * 0.3);
                    float t = _Time.y;
                    half r1 = VNoise(sim * 1.6 + float2(t * 0.35, t * 0.22));
                    half r2 = VNoise(sim * 2.7 - float2(t * 0.27, t * 0.4));
                    half rip = r1 + r2;
                    half3 wc = lerp(_WaterA.rgb, _WaterB.rgb, smoothstep(0.55, 1.0, wv));
                    wc *= 0.9 + 0.18 * rip;
                    wc += smoothstep(1.3, 1.7, rip) * 0.2;
                    half foam = smoothstep(0.02, 0.15, wm) * (1 - smoothstep(0.15, 0.5, wm));
                    wc = lerp(wc, half3(0.9, 0.95, 0.95), foam * (0.25 + 0.25 * r1));
                    c = lerp(c, wc, wm);
                }

                // Ô bị chặn, tường: ngả về màu sương
                c = lerp(c, _Fog.rgb, i.col.a);

                // Ngoài map: ngả dần về màu sương (cũng là màu nền máy quay) qua dải ngoài, mép sương uốn theo nhiễu thưa
                float o = max(max(-sim.x, -sim.y), max(sim.x, sim.y) - _Map.x) + (wp.x + wp.y) * 2.0;
                c = lerp(c, _Haze.rgb, smoothstep(1.5, _Map.y - 2.5, o));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
