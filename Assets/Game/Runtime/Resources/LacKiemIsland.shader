// Nền đảo Tiểu Thế Giới (docs/thiet-ke/giao-dien/tieu-the-gioi.md mục 2): cỏ, đường lát, sân đá, đất chuồng trộn theo _Mask (mỗi texel
// một phần tư ô: R đất liền, G đường, B sân đá, A đất chuồng), mép đất trong suốt để thấy trời. UV0 là tọa độ ô của đảo (0..72).
// Texture lặp theo ô (cỏ 9 ô, đường và đá 6 ô, đất 7 ô mỗi tấm 1024) như bản dựng thử cong-cu/dao.py.
Shader "LacKiem/Island"
{
    Properties
    {
        _Grass ("Cỏ", 2D) = "white" {}
        _Road ("Đường lát", 2D) = "white" {}
        _Stone ("Sân đá", 2D) = "white" {}
        _Soil ("Đất", 2D) = "white" {}
        _Mask ("Đất liền, đường, sân, đất chuồng", 2D) = "black" {}
        _N ("Cạnh lưới mặt nạ (ô)", Float) = 72
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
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

            struct Attributes { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 ab : TEXCOORD0; };

            TEXTURE2D(_Grass); TEXTURE2D(_Road); TEXTURE2D(_Stone); TEXTURE2D(_Soil);
            SAMPLER(sampler_Grass);
            TEXTURE2D(_Mask); SAMPLER(sampler_Mask);

            CBUFFER_START(UnityPerMaterial)
                float4 _Grass_ST, _Road_ST, _Stone_ST, _Soil_ST, _Mask_ST;
                float _N;
            CBUFFER_END

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float VNoise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y);
            }

            Varyings vert(Attributes v)
            {
                Varyings o; o.pos = TransformObjectToHClip(v.pos.xyz); o.ab = v.uv; return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 ab = i.ab;
                // mép lượn: uốn tọa độ tra mặt nạ theo nhiễu khoảng một ô
                float2 w = float2(VNoise(ab * 0.9 + 3.1), VNoise(ab * 0.9 + 17.7)) - 0.5;
                half4 m = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, (ab + w * 0.6) / _N);
                half land = smoothstep(0.42, 0.58, m.r);
                if (land <= 0.002) discard;
                half3 grass = SAMPLE_TEXTURE2D(_Grass, sampler_Grass, ab / 9).rgb * half3(0.84, 0.98, 0.86);
                // mảng cỏ đậm, cỏ vàng theo nhiễu thô
                float v = VNoise(ab * 0.13 + 70) * 0.6 + VNoise(ab * 0.5 + 71) * 0.4;
                grass = lerp(grass, half3(0.15, 0.26, 0.13), smoothstep(0.55, 0.9, v) * 0.33);
                grass = lerp(grass, half3(0.59, 0.67, 0.27), smoothstep(0.42, 0.15, v) * 0.22);
                half3 c = grass;
                half3 soil = SAMPLE_TEXTURE2D(_Soil, sampler_Grass, ab / 7).rgb * half3(0.78, 0.82, 0.66);
                c = lerp(c, soil, smoothstep(0.2, 0.8, m.a) * 0.55);
                half3 road = SAMPLE_TEXTURE2D(_Road, sampler_Grass, ab / 6).rgb * half3(0.95, 0.95, 1.04);
                c = lerp(c, road, smoothstep(0.35, 0.65, m.g) * 0.95);
                half3 stone = SAMPLE_TEXTURE2D(_Stone, sampler_Grass, ab / 6).rgb * half3(0.93, 0.96, 1.08);
                c = lerp(c, stone, smoothstep(0.35, 0.65, m.b));
                // mép đất tối dần trước khi rơi xuống vách
                c = lerp(c, half3(0.08, 0.09, 0.16), (1 - smoothstep(0.5, 0.8, m.r)) * 0.4);
                return half4(c, land);
            }
            ENDHLSL
        }
    }
}
