Shader "Academy/Veil"
{
    // a torn piece of cloud that the camera flies through
    Properties { _Flow("Flowing noise", 2D) = "gray" {} [HDR] _Sunny("Sunlit side", Color) = (3.6,2.9,2.4,1) _Shade("Shaded side", Color) = (1.15,1.15,1.45,1) _Share("How dense", Range(0,1)) = .6 _Soft("Fade near surfaces", Float) = 12 _Near("Fade close to the camera", Float) = 9 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-10" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Veil" Tags { "LightMode" = "UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            #include "Include/AHaze.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Sunny, _Shade; float _Share, _Soft, _Near;
            CBUFFER_END
            TEXTURE2D(_Flow);
            half N(float2 u) { return SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, u).r; }
            half4 Frag(FVar i) : SV_Target
            {
                float2 p = i.uv.xy * 2 - 1; float2 s = i.color.rg * 7; float2 w = (float2(N(i.uv.xy * .23 + s), N(i.uv.yx * .23 + s + .4)) - .5) * .5; float2 q = i.uv.xy + w * .35; half n = N(q * .30 + s) * .55 + N(q * .74 + s + .3) * .28 + N(q * 1.9 + s + .7) * .17; float r = length(p + w); half d = saturate((n - .44) * 4.2 + (.52 - r) * 1.1) * smoothstep(1, .55, length(p)); d = d * d * (3 - 2 * d);
                float3 v = normalize(i.positionWS - _WorldSpaceCameraPos); half m = saturate(dot(v, _MainLightPosition.xyz)); half lit = saturate(.55 + p.y * .35 + (n - .5) * 1.6); half3 c = lerp(_Shade.rgb, _Sunny.rgb, lit) + _Sunny.rgb * pow(m, 6) * .8; half4 hz = AHaze(i.positionWS); c = c * hz.a + hz.rgb;
                half a = d * _Share * i.color.a * FSoft(i, _Soft) * smoothstep(.5, _Near, i.positionCS.w); clip(a - .003); return half4(c * GetPreExposureMultiplier(), a);
            }
            ENDHLSL
        }
    }
}
