// Shader nhân vật 3D kiểu tranh vẽ (docs/thiet-ke/giao-dien/nhan-vat-3d.md mục 4, mốc M1).
// Không đọc đèn nào (kể cả Light 2D): ánh sáng hướng cố định trong không gian thế giới, chia hai dải sáng tối có mép mềm,
// viền sáng (rim) màu linh quang của phái, đường viền mảnh bằng vỏ lật mặt. Giữ texture màu của model.
// Áo tạm bậc 0: màu đỉnh (COLOR) do Hero3D tô theo xương, a = 1 là vùng áo; _Outfit = 0 thì bỏ qua màu đỉnh.
// Áo hanfu (Hanfu.cs): vật liệu hai mặt (_Cull = 0), mặt trong tối hơn; linh mạch là dải UV1 (xy trong dải, z cường độ),
// vẽ đường mạch gấp góc vuông bằng hàm, sáng nhịp theo hơi thở (_Breath giây), màu _GlowColor theo phái.
// Thân dưới áo thu vào trong theo pháp tuyến _Shrink (đơn vị thế giới) nhân UV1.w để da không xuyên áo.
// Chạy được trên cả Renderer 2D (lượt Universal2D cộng SRPDefaultUnlit) lẫn Universal Renderer (UniversalForward cộng SRPDefaultUnlit).
// ZWrite On để model tự che đúng; Queue Transparent để Renderer 2D xếp theo sortingOrder như sprite.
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
        CBUFFER_END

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
            half3 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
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
            half rim = pow(saturate(1.0h - saturate(dot(n, v))), _RimPower);
            rim = smoothstep(0.3h, 0.7h, rim) * _RimStrength * (1.0h - 0.5h * lit);
            col += _RimColor.rgb * rim;

            // Linh mạch: sáng nhịp chậm theo hơi thở
            half breath = 0.72h + 0.28h * sin(_Time.y * 6.2831853 / max(0.5, _Breath));
            half vein = Circuit(i.vein.xy) * saturate(i.vein.z) * _Glow * breath;
            col += _GlowColor.rgb * vein;

            col = lerp(col, half3(1, 1, 1), _Flash);
            return half4(col, 1);
        }

        Varyings OutlineVert(Attributes i)
        {
            Varyings o;
            float3 n = TransformObjectToWorldNormal(i.normalOS);
            o.positionWS = TransformObjectToWorld(i.positionOS.xyz) + n * (_OutlineWidth - _Shrink * i.uv1.w);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.normalWS = n;
            o.uv = i.uv;
            o.vein = i.uv1;
            o.color = i.color;
            return o;
        }

        half4 OutlineFrag(Varyings i) : SV_Target
        {
            return half4(lerp(_OutlineColor.rgb, half3(1, 1, 1), _Flash), 1);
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
            ENDHLSL
        }
    }
}
