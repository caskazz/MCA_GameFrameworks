Shader "Custom/PS1Camera"
{
    Properties
    {
        _Resolution ("Resolution", Vector) = (320, 240, 0, 0)
        _ColorLevels ("Color Levels (32 = 15-bit)", Float) = 32
        _DitherStrength ("Dither Strength", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "PS1Camera"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _Resolution;
            float _ColorLevels;
            float _DitherStrength;

            static const float bayer[16] =
            {
                 0,  8,  2, 10,
                12,  4, 14,  6,
                 3, 11,  1,  9,
                15,  7, 13,  5
            };

            float4 Frag(Varyings input) : SV_Target
            {
                float2 pixel = floor(input.texcoord * _Resolution.xy);
                float2 uv = (pixel + 0.5) / _Resolution.xy;

                float3 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, uv).rgb;

                int2 p = int2(pixel) % 4;
                float d = bayer[p.y * 4 + p.x] / 16.0 - 0.5;

                float L = _ColorLevels - 1.0;
                col = floor(col * L + 0.5 + d * _DitherStrength) / L;

                return float4(saturate(col), 1);
            }
            ENDHLSL
        }
    }
}