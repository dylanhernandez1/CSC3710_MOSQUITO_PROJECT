Shader "Custom/SkeetVisionComposite"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 1)) = 1
        _HighlightTint ("Highlight Tint", Color) = (0.820, 0.620, 0.247)
        _HighlightEdgeWidth ("Highlight Edge Width (Pixels)", Range(0, 20)) = 2
        _HighlightEdgeStrength ("Highlight Edge Strength", Range(0, 1)) = 0.25
        [ToggleUI] _TintNormal ("Do Tint Normal", float) = 0
        _NormalTint ("Fog Tint", Color) = (0.196, 0.090, 0.569)
        _SecondaryTint ("Secondary Tint", Color) = (0.055, 0.000, 0.561)
        _NormalTintBound ("Normal Tint Intensity Upper Bound", Range(0, 1)) = .6
        _NormalTintFogStart ("Normal Tint Fog Start", float) = .3
        _NormalTintFogFalloff ("Normal Tint Fog Falloff", float) = 1.5
        _FogDensity ("Fog Density", Range(0, 1)) = .6
    }

    SubShader
    {
        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            CBUFFER_START(UnityPerMaterial)
                float _Intensity;
                float4 _HighlightTint;
                float _HighlightEdgeWidth;
                float _HighlightEdgeStrength;
                bool _TintNormal;
                float4 _NormalTint;
                float4 _SecondaryTint;
                float _NormalTintBound;
                float _NormalTintFogStart;
                float _NormalTintFogFalloff;
                float _FogDensity;
            CBUFFER_END

            Texture2D _SkeetVisionMask;

            float4 Frag(Varyings i) : SV_Target
            {
                float4 texColor  = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, i.texcoord);
                float4 passColor = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord);

                // Check if this frag is in the mask
                if (length(passColor.xyz) >= 1)
                {
                    // The mask matches the camera texture size, so its texel size
                    // gives us screen-space offsets in pixels.
                    float2 offset = _BlitTexture_TexelSize.xy * _HighlightEdgeWidth;
                    float left = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord - float2(offset.x, 0)).r;
                    float right = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord + float2(offset.x, 0)).r;
                    float down = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord - float2(0, offset.y)).r;
                    float up = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord + float2(0, offset.y)).r;

                    // A nearby black pixel means this highlighted pixel is near an edge.
                    float edge = 1.0 - min(min(left, right), min(down, up));
                    float4 highlight = lerp(texColor, _HighlightTint, _Intensity);
                    highlight.rgb = lerp(highlight.rgb, float3(1, 1, 1), edge * _HighlightEdgeStrength * _Intensity);
                    return highlight;
                }
                else
                {
                    if (_TintNormal > .5f)
                    {
                        float rawDepth = SampleSceneDepth(i.texcoord);
                        float eyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);

                        float fogAmount = saturate(
                            (eyeDepth - _NormalTintFogStart) / _NormalTintFogFalloff
                        );

                        //return float4(rawDepth, rawDepth, rawDepth, 1);
                        float4 baseColor = lerp(
                            texColor, 
                            _SecondaryTint, 
                            min(
                                _Intensity, 
                                _NormalTintBound
                            ) 
                        );

                        float4 fogColor = _NormalTint * fogAmount;

                        return normalize(lerp(baseColor, fogColor, min(_Intensity, _FogDensity)));
                    }
                    
                    else
                        return texColor;
                }
            }

            ENDHLSL
        }
    }
}
