Shader "Ninefold/Art Review/World Five Contact Flipbook"
{
    Properties
    {
        [MainTexture] _BaseMap("4 × 4 contact sheet (top-left origin)", 2D) = "white" {}
        [MainColor] _Tint("Tint", Color) = (0.73,0.65,0.54,0.9)
        _Frame("Frame", Range(0,15)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "VFXReview"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _BaseMap_TexelSize;
                float _Frame;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionHCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float frame = floor(clamp(_Frame,0.0,15.0) + 0.5);
                float row = floor(frame * 0.25);
                float col = frame - row * 4.0;
                // Half-texel inset samples no neighboring cell when the atlas is filtered.
                float2 tilePadding = _BaseMap_TexelSize.xy * 2.0;
                float2 localUV = lerp(tilePadding, 1.0-tilePadding, saturate(input.uv));
                float2 atlasUV = (float2(col,3.0-row) + localUV) * 0.25;
                half coverage = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,atlasUV).a;
                return half4(_Tint.rgb,coverage*_Tint.a);
            }
            ENDHLSL
        }
    }
}
