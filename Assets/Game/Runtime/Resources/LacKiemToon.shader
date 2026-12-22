// Shader nhân vật 3D kiểu tranh vẽ (docs/thiet-ke/giao-dien/nhan-vat-3d.md mục 4, mốc M1).
// Không đọc đèn nào (kể cả Light 2D): ánh sáng hướng cố định trong không gian thế giới, chia hai dải sáng tối có mép mềm,
// viền sáng (rim) màu linh quang của phái, đường viền mảnh bằng vỏ lật mặt. Giữ texture màu của model.
// Áo tạm bậc 0: màu đỉnh (COLOR) do Hero3D tô theo xương, a = 1 là vùng áo; _Outfit = 0 thì bỏ qua màu đỉnh.
// Áo hanfu (Hanfu.cs): vật liệu hai mặt (_Cull = 0), mặt trong tối hơn; linh mạch là dải UV1 (xy trong dải, z cường độ),
// vẽ đường mạch gấp góc vuông bằng hàm, sáng nhịp theo hơi thở (_Breath giây), màu _GlowColor theo phái.
// Thân dưới áo thu vào trong theo pháp tuyến _Shrink (đơn vị thế giới) nhân UV1.w để da không xuyên áo.
// Chạy được trên cả Renderer 2D (lượt Universal2D cộng SRPDefaultUnlit) lẫn Universal Renderer (UniversalForward cộng SRPDefaultUnlit).
// ZWrite On để model tự che đúng; Queue Transparent để Renderer 2D xếp theo sortingOrder như sprite.
// Lấp lánh của boss, tinh anh (_Shimmer > 0; 0 là tắt, không đổi gì): dải sáng kim nhũ pha cầu vồng quét chậm qua thân, ánh ngũ sắc
// loang theo vị trí, hạt lấp lánh nháy ngẫu nhiên theo lưới 3D quanh gốc model, viền sáng và đường viền đổi màu theo nhịp.
// Cắt theo alpha (từ khóa _ALPHATEST_ON, ngưỡng _Cutoff): chỉ vật liệu bật từ khóa mới cắt (bờm, đuôi ngựa JX2 vẽ bằng alpha của
// texture, HorseRig.cs); vật liệu khác giữ biến thể không có clip nên không mất early-z.
Shader "LacKiem/Toon"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _ShadeColor ("Shade Color", Color) = (0.64, 0.6, 0.72, 1)
        _LightDir ("Light Dir (world)", Vector) = (-0.55, 0.65, -0.52, 0)
        _Band ("Band", Range(0, 1)) = 0.52
        _Soft ("Band Softness", Range(0.001, 0.5)) = 0.06
        _RimColor ("Rim Color", Color) = (1, 0.75, 0.45, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.5
        _Outfit ("Outfit (vertex color)", Range(0, 1)) = 0
        _Flash ("Hit Flash", Range(0, 1)) = 0
        _OutlineColor ("Outline Color", Color) = (0.09, 0.07, 0.07, 1)
        _OutlineWidth ("Outline Width (world)", Float) = 0.007
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        _GlowColor ("Spirit Vein Color", Color) = (0.4, 0.9, 1, 1)
        _Glow ("Spirit Vein Strength", Float) = 0
        _Breath ("Breath Period (s)", Float) = 3.6
        _Shrink ("Shrink Under Cloth (world)", Float) = 0
        _Shimmer ("Boss Shimmer", Range(0, 1.5)) = 0
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Transparent" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _ShadeColor;
            float4 _LightDir;
            half _Band;
            half _Soft;
            half4 _RimColor;
            half _RimPower;
            half _RimStrength;
            half _Outfit;
            half _Flash;
            half4 _OutlineColor;
            float _OutlineWidth;
            half4 _GlowColor;
            half _Glow;
            float _Breath;
            float _Shrink;
            half _Shimmer;
            half _Cutoff;
        CBUFFER_END
            float _LkPx;

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            float4 uv1 : TEXCOORD1;
            half4 color : COLOR;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float3 positionWS : TEXCOORD2;
            float4 vein : TEXCOORD3;
            half4 color : COLOR;
        };

        // Đường mạch in trong dải: một vết gấp góc vuông (sóng vuông) và một vết thẳng sát mép
        half Circuit(float2 uv)
        {
            float p = frac(uv.x);
            float lv = p < 0.5 ? 0.36 : 0.62;
            half hz = saturate(1.0 - abs(uv.y - lv) / 0.09);
            float dp = min(min(p, abs(p - 0.5)), 1.0 - p);
            half vt = saturate(1.0 - dp / 0.03) * step(0.36, uv.y) * step(uv.y, 0.62);
            half edge = saturate(1.0 - abs(uv.y - 0.86) / 0.08);
            return max(max(hz, vt), edge);
        }

        // Màu cầu vồng theo sắc độ h (0 đến 1)
        half3 Hue(float h)
        {
            return saturate(abs(frac(h + float3(0.0, 0.6666667, 0.3333333)) * 6.0 - 3.0) - 1.0);
        }

        float Hash3(float3 p)
        {
            p = frac(p * 0.3183099 + 0.1) * 17.0;
            return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
        }

        // Lấp lánh: trả về (màu cộng thêm, a = phần nhuộm ngũ sắc). o là vị trí so với gốc model (đơn vị thế giới)
        half4 Shimmer(float3 o, half rimEdge, half ndv)
        {
            float t = _Time.y;
            half3 gold = half3(1.0, 0.8, 0.36);
            // Dải sáng quét chéo, chậm (khoảng 2 giây một lượt qua thân)
            float s = dot(o, float3(0.55, 0.8, 0.3)) * 2.4 - t * 0.6;
            half band = pow(saturate(0.5 + 0.5 * sin(s * 3.14159)), 6.0);
            half3 c = lerp(gold, Hue(frac(s * 0.23 + t * 0.06)), 0.55) * band * 0.6;
            // Hạt lấp lánh: mỗi ô của lưới 3D một hạt, nháy theo pha, nhịp riêng; khoảng 45% số ô có hạt
            float3 q = o * 13.0;
            float3 cell = floor(q);
            float h1 = Hash3(cell), h2 = Hash3(cell + 17.31);
            half spot = saturate(1.0 - length(frac(q) - 0.5) * 3.0);
            half tw = pow(saturate(sin(t * (1.8 + 3.2 * h2) + h1 * 6.2831853)), 20.0) * step(0.55, h1);
            c += lerp(half3(1.0, 0.96, 0.82), Hue(h2), 0.35) * spot * spot * tw * 1.8;
            // Viền sáng đổi màu theo nhịp
            half3 rimc = lerp(gold, Hue(frac(t * 0.12)), 0.6) * (0.75 + 0.25 * sin(t * 2.6));
            c += rimc * rimEdge * 1.1;
            // Ánh ngũ sắc loang theo vị trí và góc nhìn (nhuộm nhẹ màu gốc)
            return half4(c * _Shimmer, 0.28 * saturate(_Shimmer));
        }

        Varyings ToonVert(Attributes i)
        {
            Varyings o;
            o.normalWS = TransformObjectToWorldNormal(i.normalOS);
            o.positionWS = TransformObjectToWorld(i.positionOS.xyz) - o.normalWS * (_Shrink * i.uv1.w);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
            o.vein = i.uv1;
            o.color = i.color;
            return o;
        }

        half4 ToonFrag(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
        {
            half4 tex4 = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
            #if defined(_ALPHATEST_ON)
            clip(tex4.a - _Cutoff);
            #endif
            half3 tex = tex4.rgb * _BaseColor.rgb;
            // Mép vùng áo sắc lại: màu đỉnh nội suy qua tam giác ở ranh giới, cắt ở giữa
            half paint = smoothstep(0.42h, 0.58h, i.color.a) * _Outfit;
            half3 albedo = lerp(tex, i.color.rgb, paint);

            float3 n = normalize(i.normalWS);
            // mặt trong của vải: lật pháp tuyến, tối hơn như lớp lót
            n = IS_FRONT_VFACE(face, n, -n);
            albedo *= IS_FRONT_VFACE(face, 1.0h, 0.62h);
            half ndl = dot(n, normalize(_LightDir.xyz)) * 0.5h + 0.5h;
            half lit = smoothstep(_Band - _Soft, _Band + _Soft, ndl);
            half3 col = albedo * lerp(_ShadeColor.rgb, half3(1, 1, 1), lit);

            // Viền sáng linh quang: mạnh hơn ở phía khuất nắng
            float3 v = GetWorldSpaceNormalizeViewDir(i.positionWS);
            half ndv = saturate(dot(n, v));
            half rimEdge = smoothstep(0.3h, 0.7h, pow(saturate(1.0h - ndv), _RimPower));
            half rim = rimEdge * _RimStrength * (1.0h - 0.5h * lit);
            col += _RimColor.rgb * rim;

            // Linh mạch: sáng nhịp chậm theo hơi thở
            half breath = 0.72h + 0.28h * sin(_Time.y * 6.2831853 / max(0.5, _Breath));
            half vein = Circuit(i.vein.xy) * saturate(i.vein.z) * _Glow * breath;
            col += _GlowColor.rgb * vein;

            // Lấp lánh của boss: nhuộm ngũ sắc nhẹ rồi cộng dải sáng, hạt, viền
            if (_Shimmer > 0)
            {
                float3 o = i.positionWS - UNITY_MATRIX_M._m03_m13_m23;
                half4 sh = Shimmer(o, rimEdge, ndv);
                half3 iri = Hue(frac(dot(o, float3(0.4, 0.7, -0.3)) * 0.8 + ndv * 0.35 + _Time.y * 0.07)) * 1.25 + 0.15;
                col = lerp(col, col * iri, sh.a) + sh.rgb;
            }

            col = lerp(col, half3(1, 1, 1), _Flash);
            return half4(col, 1);
        }

        Varyings OutlineVert(Attributes i)
        {
            Varyings o;
            float3 n = TransformObjectToWorldNormal(i.normalOS);
            // Viền dày ít nhất 1,2 điểm ảnh màn hình (_LkPx: đơn vị thế giới mỗi điểm ảnh, WorldView đặt mỗi khung), để máy quay lùi xa
            // viền không mảnh dưới một điểm ảnh rồi đứt quãng
            o.positionWS = TransformObjectToWorld(i.positionOS.xyz) + n * (max(_OutlineWidth, 1.2 * _LkPx) - _Shrink * i.uv1.w);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.normalWS = n;
            o.uv = i.uv;
            o.vein = i.uv1;
            o.color = i.color;
            return o;
        }

        half4 OutlineFrag(Varyings i) : SV_Target
        {
            #if defined(_ALPHATEST_ON)
            clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff);
            #endif
            half3 c = _OutlineColor.rgb;
            // Boss: đường viền ánh kim đổi màu theo nhịp
            if (_Shimmer > 0)
                c = lerp(c, lerp(half3(1.0, 0.8, 0.36), Hue(frac(_Time.y * 0.12 + 0.5)), 0.5), saturate(_Shimmer) * (0.45 + 0.2 * sin(_Time.y * 2.6)));
            return half4(lerp(c, half3(1, 1, 1), _Flash), 1);
        }
        ENDHLSL

        // Renderer 2D vẽ lượt này
        Pass
        {
            Name "Toon2D"
            Tags { "LightMode" = "Universal2D" }
            ZWrite On
            ZTest LEqual
            Cull [_Cull]
            Blend Off
            HLSLPROGRAM
            #pragma vertex ToonVert
            #pragma fragment ToonFrag
            #pragma multi_compile_local _ _ALPHATEST_ON
            ENDHLSL
        }

        // Universal Renderer (Forward, Forward+) vẽ lượt này, để đổi pipeline sau này không phải sửa shader
        Pass
        {
            Name "ToonForward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            ZTest LEqual
            Cull [_Cull]
            Blend Off
            HLSLPROGRAM
            #pragma vertex ToonVert
            #pragma fragment ToonFrag
            #pragma multi_compile_local _ _ALPHATEST_ON
            ENDHLSL
        }

        // Đường viền: không có LightMode nên là SRPDefaultUnlit, cả hai renderer đều vẽ thêm lượt này
        Pass
        {
            Name "Outline"
            ZWrite On
            ZTest LEqual
            Cull Front
            Blend Off
            HLSLPROGRAM
            #pragma vertex OutlineVert
            #pragma fragment OutlineFrag
            #pragma multi_compile_local _ _ALPHATEST_ON
            ENDHLSL
        }
    }
}
