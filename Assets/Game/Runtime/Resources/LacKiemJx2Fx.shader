// Hiệu ứng chiêu gốc JX2 (Runtime/World/Fx/Jx2FxView.cs): lưới unlit hai mặt, màu và ô flipbook đặt qua MaterialPropertyBlock.
// _Add = 1: cộng sáng (Blend One One, màu × alpha); _Add = 0: trộn alpha thường. Không ghi Z; mặc định không thử Z (vẽ theo thứ tự sorting),
// _ZTest = 4 (LessEqual) thì thử Z: hình trang sức gắn xương (TrangSucView) bị thân người che đúng chỗ.
// _AddA = 1 (chỉ trang sức trên chân dung, nền trong suốt): bản cộng sáng ghi thêm kênh alpha theo độ sáng của màu cộng, để UI ghép ảnh chân dung
// vẫn thấy hiệu ứng ngoài thân người mà không phải tô đặc nền máy quay; mặc định 0 thì như cũ (không đổi alpha).
// Một lượt không có LightMode (SRPDefaultUnlit) nên Renderer 2D vẽ được, như LacKiemFx.
Shader "LacKiem/Jx2Fx"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Add ("Additive", Float) = 1
        _AddA ("Additive writes alpha", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 8
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Jx2Fx"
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
                half4 _Color;
                half _Add;
                half _AddA;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = i.uv * _MainTex_ST.xy + _MainTex_ST.zw;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half a = t.a * _Color.a;
                if (_Add > 0.5h) { half3 c = _Color.rgb * t.rgb * a; return half4(c, _AddA * saturate(max(c.r, max(c.g, c.b)) * 2)); }
                return half4(_Color.rgb * t.rgb, a);
            }
            ENDHLSL
        }
    }
}
