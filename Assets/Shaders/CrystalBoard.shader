Shader "Challenge 5/Crystal Board"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.08, 0.13, 0.20, 1)
        _EdgeColor ("Edge Color", Color) = (0.05, 0.08, 0.13, 1)
        _GridColor ("Grid Color", Color) = (0.19, 0.28, 0.36, 1)
        _FrameColor ("Frame Color", Color) = (0.28, 0.42, 0.53, 1)
        _GridStrength ("Grid Strength", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }
        Cull Off

        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor, _EdgeColor, _GridColor, _FrameColor;
                half _GridStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float2 gridUV = uv * 4.0;
                float2 lineDistance = abs(frac(gridUV + 0.5) - 0.5);
                float2 gridPixel = max(fwidth(gridUV), 1e-5);
                float2 grid = 1.0 - smoothstep(gridPixel * 0.15, gridPixel * 1.1, lineDistance);
                float edge = min(min(uv.x, 1.0 - uv.x), min(uv.y, 1.0 - uv.y));
                float pixel = max(fwidth(edge), 1e-5);
                float frame = 1.0 - smoothstep(pixel * 0.3, pixel * 1.5, abs(edge - 0.008));
                float vignette = saturate(dot(uv - 0.5, uv - 0.5) * 1.55);
                half3 color = lerp(_BaseColor.rgb, _EdgeColor.rgb, vignette);
                color = lerp(color, _GridColor.rgb, max(grid.x, grid.y) * 0.68);
                color = lerp(color, _FrameColor.rgb, frame * 0.75);
                return half4(lerp(_BaseColor.rgb, color, _GridStrength), 1.0);
            }
            ENDHLSL
        }
    }
}
