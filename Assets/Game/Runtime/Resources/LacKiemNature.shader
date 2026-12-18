// Shader cây cỏ, đá 3D (NatureView): vẽ instanced bằng Graphics.RenderMeshInstanced, không đọc đèn nào.
// Ánh sáng hướng cố định trong không gian thế giới chia hai dải mép mềm như LacKiemToon; giữ texture và màu vật liệu gốc.
// Lá tấm ảnh cắt alpha bằng từ khóa _ALPHATEST_ON (chỉ bật cho vật liệu có texture alpha, vì discard mất early-z).
// _VColor = 1 thì nhân màu đỉnh (trúc dựng bằng code). Gió lay theo bình phương độ cao đỉnh trong lưới (y / _WindH), _Wind = 0 cho đá.
// Không đổi pháp tuyến mặt sau: lá hai mặt sáng như mặt trước.
// Lượt Universal2D cho Renderer 2D, UniversalForward cho Universal Renderer. ZWrite On, z theo Iso.Depth như nhân vật 3D.
Shader "LacKiem/Nature"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _ShadeColor ("Shade Color", Color) = (0.62, 0.62, 0.74, 1)
        _LightDir ("Light Dir (world)", Vector) = (-0.55, 0.65, -0.52, 0)
        _Band ("Band", Range(0, 1)) = 0.5
        _Soft ("Band Softness", Range(0.001, 0.5)) = 0.12
        _VColor ("Vertex Color", Range(0, 1)) = 0
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
        _Wind ("Wind (world at top)", Float) = 0
        _WindH ("Wind Height (mesh units)", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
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
            half _VColor;
            half _Cutoff;
            float _Wind;
            float _WindH;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            half4 color : COLOR;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            half4 color : COLOR;
        };

        Varyings NatureVert(Attributes i)
        {
            Varyings o;
            UNITY_SETUP_INSTANCE_ID(i);
            float3 posWS = TransformObjectToWorld(i.positionOS.xyz);
            // Gió: lệch ngang theo bình phương độ cao, pha theo vị trí gốc để cây cạnh nhau không lắc cùng nhịp
            float h = saturate(i.positionOS.y / max(1e-4, _WindH));
            float3 root = UNITY_MATRIX_M._m03_m13_m23;
            float ph = _Time.y * 1.6 + root.x * 0.9 + root.y * 1.7;
            float sway = (sin(ph) * 0.7 + sin(ph * 2.3 + 1.3) * 0.3) * _Wind * h * h;
            posWS.x += sway;
            posWS.y -= abs(sway) * 0.15;
            o.positionCS = TransformWorldToHClip(posWS);
            o.normalWS = TransformObjectToWorldDir(i.normalOS);
            o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
            o.color = i.color;
            return o;
        }

        half4 NatureFrag(Varyings i) : SV_Target
        {
            half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
            #if defined(_ALPHATEST_ON)
            clip(tex.a - _Cutoff);
            #endif
            half3 albedo = tex.rgb * _BaseColor.rgb * lerp(half3(1, 1, 1), i.color.rgb, _VColor);
            float3 n = normalize(i.normalWS);
            half ndl = dot(n, normalize(_LightDir.xyz)) * 0.5h + 0.5h;
            half lit = smoothstep(_Band - _Soft, _Band + _Soft, ndl);
            return half4(albedo * lerp(_ShadeColor.rgb, half3(1, 1, 1), lit), 1);
        }
        ENDHLSL

        // Renderer 2D vẽ lượt này
        Pass
        {
            Name "Nature2D"
            Tags { "LightMode" = "Universal2D" }
            ZWrite On
            ZTest LEqual
            Cull [_Cull]
            Blend Off
            HLSLPROGRAM
            #pragma vertex NatureVert
            #pragma fragment NatureFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _ALPHATEST_ON
            ENDHLSL
        }

        // Universal Renderer (Forward, Forward+)
        Pass
        {
            Name "NatureForward"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            ZTest LEqual
            Cull [_Cull]
            Blend Off
            HLSLPROGRAM
            #pragma vertex NatureVert
            #pragma fragment NatureFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _ALPHATEST_ON
            ENDHLSL
        }
    }
}
