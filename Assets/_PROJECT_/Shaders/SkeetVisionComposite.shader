Shader "Custom/SkeetVisionComposite"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 1)) = 1
        _HighlightTint("Highlight Tint", Color) = (0.820, 0.620, 0.247)
        [ToggleUI] _TintNormal ("Tint Normal", float) = 0
        _NormalTint ("Normal Tint", Color) = (0.196, 0.090, 0.569)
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

            #pragma vertex Vert
            #pragma fragment Frag

            CBUFFER_START(UnityPerMaterial)
                float _Intensity;
                float4 _HighlightTint;
                bool _TintNormal;
                float4 _NormalTint;
            CBUFFER_END

            Texture2D _SkeetVisionMask;

            float4 Frag(Varyings i) : SV_Target
            {
                float4 texColor  = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, i.texcoord);
                float4 passColor = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord);

                // Check if this frag is in the mask
                if (length(passColor.xyz) >= 1)
                {
                    return lerp(texColor, _HighlightTint, _Intensity);;
                }
                else
                {
                    if (_TintNormal > .5f)
                        return lerp(texColor, _NormalTint, min(_Intensity, .5));
                    
                    else
                        return texColor;
                }
            }

            ENDHLSL
        }
    }
}