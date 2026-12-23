Shader "AstroVerse/Hologram"
{
    Properties
    {
        [HDR] _HologramColor ("Hologram Color", Color) = (0, 1, 1, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.45
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 3
        _ScanlineDensity ("Scanline Density", Float) = 35
        _ScanlineSpeed ("Scanline Speed", Float) = 2
        _EmissionStrength ("Emission Strength", Float) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _HologramColor;
                float _Opacity;
                float _FresnelPower;
                float _ScanlineDensity;
                float _ScanlineSpeed;
                float _EmissionStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.normalWS =
                    TransformObjectToWorldNormal(input.normalOS);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);

                float3 V = normalize(
                    GetCameraPositionWS() - input.positionWS
                );

                float fresnel = pow(
                    1.0 - saturate(dot(N, V)),
                    _FresnelPower
                );

                float scanline = sin(
                    input.positionWS.y * _ScanlineDensity
                    - _Time.y * _ScanlineSpeed
                );

                scanline = smoothstep(0.2, 0.8, scanline);

                float pulse =
                    0.85 + 0.15 * sin(_Time.y * 3.0);

                float glow =
                    0.3 + fresnel + scanline * 0.5;

                float3 color =
                    _HologramColor.rgb *
                    glow *
                    _EmissionStrength *
                    pulse;

                float alpha = saturate(
                    _Opacity * (0.3 + fresnel + scanline * 0.5)
                );

                return half4(color, alpha);
            }

            ENDHLSL
        }
    }
}