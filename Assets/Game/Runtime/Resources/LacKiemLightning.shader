// Sét, quầng, tia lửa, vết cháy của bộ hiệu ứng Lôi (Runtime/World/Fx/LightningFx.cs): LineRenderer, Particle System, tấm tứ giác.
// Màu ra = texture × màu đỉnh (màu LineRenderer, màu hạt) × _Tint (đặt qua MaterialPropertyBlock để mờ dần từng tia, từng tấm).
// _Add = 1: cộng sáng nhân trước alpha (Blend One OneMinusSrcAlpha): màu cộng thêm = màu × alpha × _Boost, còn nền dưới bị làm tối
//           theo alpha × _Occl. _Occl = 0 là cộng sáng thuần (Blend One One); _Occl khoảng 0,3–0,5 cho quầng tím trên nền cát, cỏ sáng giữ
//           được màu thay vì cháy thành trắng. _Boost > 1 đẩy màu quá 1 nên lõi vàng cháy thành trắng như HDR khi không có bloom (dự án
//           không có Volume hậu kỳ). _Add = 0: trộn alpha thường (vết cháy xém trên đất).
// Không ghi Z; _ZTest = 4 (LessEqual) để model người, ngựa (ghi Z) che đúng phần sét nằm sau thân, 8 (Always) là luôn vẽ.
// Một lượt không có LightMode (SRPDefaultUnlit) nên Renderer 2D vẽ được, như LacKiemFx. Không đọc đèn.
Shader "LacKiem/Lightning"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Boost ("Additive Boost (HDR)", Float) = 1
        _Occl ("Darken Below (additive)", Float) = 0
        _Add ("Additive", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Lightning"
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off
            ZTest [_ZTest]
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Tint;
                half _Boost;
                half _Occl;
                half _Add;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = TRANSFORM_TEX(i.uv, _MainTex);
                o.color = i.color * _Tint;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half a = t.a * i.color.a;
                if (_Add > 0.5h) return half4(i.color.rgb * t.rgb * (a * _Boost), saturate(a * _Occl));
                return half4(i.color.rgb * t.rgb, a);
            }
            ENDHLSL
        }
    }
}
