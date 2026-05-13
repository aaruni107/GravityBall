Shader "Custom/URPCloudShader"
{
    Properties
    {
        _CloudTex ("Cloud Noise", 2D) = "white" {}
        _CloudColor ("Cloud Color", Color) = (1,1,1,1)

        _Speed ("Cloud Speed", Float) = 0.02
        _Density ("Density", Range(0,1)) = 0.3
        _Softness ("Softness", Range(0.01,1)) = 0.4
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_CloudTex);
            SAMPLER(sampler_CloudTex);

            float4 _CloudColor;
            float _Speed;
            float _Density;
            float _Softness;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // Animate cloud movement
                uv.x += _Time.y * _Speed;

                // Sample noise texture
                float noise = SAMPLE_TEXTURE2D(
                    _CloudTex,
                    sampler_CloudTex,
                    uv
                ).r;

                // Create soft cloud mask
                float alpha = smoothstep(
                    _Density,
                    _Density + _Softness,
                    noise
                );

                return float4(
                    _CloudColor.rgb,
                    alpha
                );
            }

            ENDHLSL
        }
    }
}