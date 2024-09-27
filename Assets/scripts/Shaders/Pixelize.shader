Shader "Custom/Pixelize"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _PixelSize ("Pixel Size", Range(0.001, 0.15)) = 0.001
        _FadeScale ("Fade Scale", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalRenderPipeline" }

        Pass
        {
            Name "PixelizePass"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // 声明纹理和采样器
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float _PixelSize;
            float _FadeScale;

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
                // 将对象空间位置转换为齐次剪裁空间
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS);
                OUT.uv = IN.uv;
                return OUT;
            }

            float4 Frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // 计算像素化的 UV 坐标
                float ratioX = floor(uv.x / _PixelSize + 0.5) * _PixelSize;
                float ratioY = floor(uv.y / _PixelSize + 0.5) * _PixelSize;
                float2 pixelUV = float2(ratioX, ratioY);

                // 使用像素化的 UV 坐标采样纹理
                float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, pixelUV);

                // 应用淡化效果
                col = lerp(col, float4(0, 0, 0, 0), _PixelSize * _FadeScale);
                return col;
            }
            ENDHLSL
        }
    }
}
