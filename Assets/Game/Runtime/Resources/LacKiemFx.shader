// Shader hiệu ứng chiêu (docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md mục 2.1), dùng cho cả SpriteRenderer lẫn Particle System.
// Một lượt không có LightMode (SRPDefaultUnlit) như LacKiemGlow, nên Renderer 2D vẽ được. Texture trắng xám, tô bằng màu đỉnh.
// _Add = 0: thân trộn thường; _Edge = 1 thì thêm viền tối mảnh khoảng 1,5 điểm ảnh màn hình (dò alpha quanh điểm theo fwidth),
//           màu viền = màu thân × _EdgeK, để thân đọc được trên nền cỏ sáng.
// _Add = 1: quầng, tia lửa cộng sáng (Blend One One): màu ra = màu đỉnh × texture × alpha × _Boost (lõi gần trắng cần _Boost > 1
//           để nổi trên nền cỏ sáng khi không có bloom).
// _MainTex_ST chọn một ô trong lưới (hat.png 4×4, net_bua.png 2×2) cho Particle System; SpriteRenderer tự mang UV của sprite.
Shader "LacKiem/Fx"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Add ("Additive Mode", Float) = 0
        _Edge ("Dark Edge", Float) = 1
        _EdgeK ("Edge Darken", Float) = 0.3
        _EdgePx ("Edge Width (px)", Float) = 1.5
        _Boost ("Additive Boost", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 10
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Fx"
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off
            ZTest LEqual
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half _Add, _Edge, _EdgeK, _EdgePx, _Boost;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = TRANSFORM_TEX(i.uv, _MainTex);
                o.color = i.color;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                if (_Add > 0.5h)
                {
                    half a = t.a * i.color.a;
                    return half4(i.color.rgb * t.rgb * (a * _Boost), 0);
                }
                half body = t.a;
                half edge = 0;
                if (_Edge > 0.5h)
                {
                    // Viền: alpha lớn nhất của 8 điểm quanh, cách _EdgePx điểm ảnh màn hình
                    float2 d = fwidth(i.uv) * _EdgePx;
                    half m = 0;
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + float2(d.x, 0)).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv - float2(d.x, 0)).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + float2(0, d.y)).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv - float2(0, d.y)).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + d * 0.7).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv - d * 0.7).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + float2(d.x, -d.y) * 0.7).a);
                    m = max(m, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + float2(-d.x, d.y) * 0.7).a);
                    edge = saturate(m - body);
                }
                half3 bodyCol = i.color.rgb * t.rgb;
                half3 edgeCol = i.color.rgb * _EdgeK;
                half a = body + edge;
                half3 col = (bodyCol * body + edgeCol * edge) / max(a, 1e-3h);
                return half4(col, saturate(a) * i.color.a);
            }
            ENDHLSL
        }
    }
}
