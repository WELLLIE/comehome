Shader "Custom/CRT"
{
    Properties
    {
        _MainTex ("Source Texture", 2D) = "white" {}
        _ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.5
        _ScanlineCount ("Scanline Count", Float) = 240
        _Distortion ("Distortion Amount", Float) = 0.1
        _ChromaticAberration ("Chromatic Aberration", Float) = 0.005
        _ScanlineSpeed ("Scanline Speed", Range(-1, 1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalRenderPipeline" "RenderType"="PostProcessing" }
        Pass
        {
            Name "CRTPass"
            ZTest Always
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float _ScanlineIntensity;
            float _ScanlineCount;
            float _Distortion;
            float _ChromaticAberration;
            float _ScanlineSpeed;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(float4(IN.positionOS, 1.0));
                OUT.uv = IN.uv;
                return OUT;
            }

            float4 Frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // 屏幕畸变
                float2 centeredUV = uv - 0.5;
                float dist = length(centeredUV);
                float distortion = dist * _Distortion;
                float2 distortedUV = uv + centeredUV * distortion;

                // 色差
                float2 chromaOffset = normalize(centeredUV) * _ChromaticAberration;

                // 采样纹理，应用色差
                float4 colR = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV + chromaOffset);
                float4 colG = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV);
                float4 colB = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV - chromaOffset);

                float4 col;
                col.r = colR.r;
                col.g = colG.g;
                col.b = colB.b;
                col.a = colG.a; // 使用绿色通道的 Alpha（假设 Alpha 相同）

                // 扫描线效果
                float scanlineOffset = _ScanlineSpeed * _Time.y;
                float scanline = sin((uv.y + scanlineOffset) * _ScanlineCount * 3.1416) * _ScanlineIntensity;
                col.rgb -= scanline;

                return col;
            }

            ENDHLSL
        }
    }
}
