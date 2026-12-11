Shader "Custom/SkeetVisionComposite"
{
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
    
            Texture2D _SkeetVisionMask;

            float4 Frag(Varyings i) : SV_Target
            {
                float4 passColor = SAMPLE_TEXTURE2D(_SkeetVisionMask, sampler_LinearClamp, i.texcoord);

                if (length(passColor.xyz) >= 1)
                {
                    return float4(0, 1, 0, 1);
                }
                else
                {
                    return float4(1, 0, 0, 1);
                }
            }

            ENDHLSL
        }
    }
}