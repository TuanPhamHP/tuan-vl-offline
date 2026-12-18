// Shader binh khí bay và linh quang (docs/thiet-ke/giao-dien/nhan-vat-3d.md mục 2, the-gioi.md mục 9.4).
// Một lượt không có LightMode (SRPDefaultUnlit) nên cả Renderer 2D lẫn Universal Renderer đều vẽ. Không đọc đèn.
// _Add = 0: thân binh khí đặc, màu đỉnh rgb là màu chất liệu, a là mặt nạ linh quang (cộng _Glow × _GlowK), chia hai dải sáng tối.
// _Add = 1: vệt sáng, quầng cộng sáng: màu ra = màu đỉnh rgb × a × _Glow × _GlowK; _Radial = 1 thì nhân thêm quầng tròn theo uv.
// Blend, ZWrite, Cull là thuộc tính để FlyingWeapon đặt theo từng vật liệu.
Shader "LacKiem/Glow"
{
    Properties
    {
        _Glow ("Glow Color", Color) = (1, 0.7, 0.4, 1)
        _GlowK ("Glow Strength", Float) = 1
        _Add ("Additive Mode", Float) = 0
        _Radial ("Radial Mask", Float) = 0
        _LightDir ("Light Dir (world)", Vector) = (-0.55, 0.65, -0.52, 0)
        _ShadeColor ("Shade Color", Color) = (0.62, 0.6, 0.7, 1)
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 0
        [Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Glow"
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            ZTest LEqual
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Glow;
                half _GlowK;
                half _Add;
                half _Radial;
                float4 _LightDir;
                half4 _ShadeColor;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float2 uv : TEXCOORD1; half4 color : COLOR; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.uv = i.uv;
                o.color = i.color;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                if (_Add > 0.5h)
                {
                    half m = i.color.a;
                    if (_Radial > 0.5h) { half d = saturate(1.0h - length(i.uv * 2.0h - 1.0h)); m *= d * d; }
                    return half4(i.color.rgb * _Glow.rgb * (_GlowK * m), 0);
                }
                // Thân đặc: hai dải sáng tối mềm như LacKiemToon, cộng linh quang theo mặt nạ
                float3 n = normalize(i.normalWS);
                half ndl = dot(n, normalize(_LightDir.xyz)) * 0.5h + 0.5h;
                half lit = smoothstep(0.42h, 0.58h, ndl);
                half3 col = i.color.rgb * lerp(_ShadeColor.rgb, half3(1, 1, 1), lit);
                col += _Glow.rgb * (i.color.a * _GlowK);
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
