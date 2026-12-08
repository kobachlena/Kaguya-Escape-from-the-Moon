Shader "Custom/CubeEdgeURP"
{
    Properties
    {
        _OutlineColor ("Edge Color", Color) = (0,0,0,1)
        _OutlineWidth ("Edge Width", Range(0, 0.1)) = 0.02
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry+1"
        }

        Pass
        {
            Cull Back
            ZWrite Off
            ZTest LEqual
            Offset -1, -1

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionOS = input.positionOS.xyz;
                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 scale = float3(
                    length(TransformObjectToWorldDir(float3(1,0,0), false)),
                    length(TransformObjectToWorldDir(float3(0,1,0), false)),
                    length(TransformObjectToWorldDir(float3(0,0,1), false))
                );

                float3 d = abs(0.5 - abs(input.positionOS)) * scale;

                float edge = min(
                    min(max(d.x, d.y), max(d.x, d.z)),
                    max(d.y, d.z)
                );

                clip(_OutlineWidth - edge);

                return _OutlineColor;
            }

            ENDHLSL
        }
    }
}