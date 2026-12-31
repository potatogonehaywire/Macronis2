Shader "Custom/PostProcess"
{
   Properties
    {
        _OverlayTex ("Overlay Texture", 2D) = "white" {}
        _Threshold ("Darkness Threshold", Range(0, 1)) = 0.2
        _Softness ("Edge Softness", Range(0.001, 0.5)) = 0.1
        _Intensity ("Overlay Intensity", Range(0, 1)) = 1
        _Tiling ("Tiling", Float) = 4

        [Header(Color)]
        _OverlayColor ("Overlay Color (A = strength)", Color) = (0.5, 0.2, 0.8, 1)

        [Header(Animation)]
        _ScrollSpeed ("Scroll Speed (XY)", Vector) = (0.05, 0.02, 0, 0)
        _DistortAmount ("Distortion Amount", Range(0, 0.5)) = 0.05
        _DistortFrequency ("Distortion Frequency", Float) = 6
        _DistortSpeed ("Distortion Speed", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "DarkOverlay"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            TEXTURE2D(_OverlayTex);
            SAMPLER(sampler_OverlayTex);
            float _Threshold, _Softness, _Intensity, _Tiling;
            float4 _OverlayColor, _ScrollSpeed;
            float _DistortAmount, _DistortFrequency, _DistortSpeed;

            float4 Frag (Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float4 scene = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                float luma = dot(scene.rgb, float3(0.2126, 0.7152, 0.0722));
                float mask = 1.0 - smoothstep(_Threshold - _Softness, _Threshold + _Softness, luma);

                float2 overlayUV = uv * float2(_ScreenParams.x / _ScreenParams.y, 1) * _Tiling;

                // Wavy distortion: X is offset based on Y, and vice versa
                float2 wave = sin(overlayUV.yx * _DistortFrequency + _Time.y * _DistortSpeed);
                overlayUV += wave * _DistortAmount;

                // Constant drift
                overlayUV += _Time.y * _ScrollSpeed.xy;

                float4 overlay = SAMPLE_TEXTURE2D(_OverlayTex, sampler_OverlayTex, overlayUV);
                overlay.rgb *= _OverlayColor.rgb;

                float blend = mask * overlay.a * _OverlayColor.a * _Intensity;
                scene.rgb = lerp(scene.rgb, overlay.rgb, blend);
                return scene;
            }
            ENDHLSL
        }
    }
}