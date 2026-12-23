Shader "AstroVerse/CustomLighting"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.15, 0.2, 0.3, 1)
        _SpecColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(1, 128)) = 64
        _AmbientStrength ("Ambient Strength", Range(0, 1)) = 0.2
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SpecColor;
                float _Shininess;
                float _AmbientStrength;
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

                Light mainLight = GetMainLight();

                float3 L = normalize(mainLight.direction);

                float3 V = normalize(
                    GetCameraPositionWS() - input.positionWS
                );

                float3 H = normalize(L + V);

                // Ambient lighting
                float3 ambient =
                    _BaseColor.rgb * _AmbientStrength;

                // Lambert diffuse lighting
                float diffuseFactor =
                    max(dot(N, L), 0.0);

                float3 diffuse =
                    _BaseColor.rgb *
                    mainLight.color *
                    diffuseFactor;

                // Blinn-Phong specular lighting
                float specularFactor = 0.0;

                if (diffuseFactor > 0.0)
                {
                    specularFactor = pow(
                        max(dot(N, H), 0.0),
                        _Shininess
                    );
                }

                float3 specular =
                    _SpecColor.rgb *
                    mainLight.color *
                    specularFactor;

                float3 finalColor =
                    ambient + diffuse + specular;

                return half4(finalColor, 1.0);
            }

            ENDHLSL
        }
    }
}