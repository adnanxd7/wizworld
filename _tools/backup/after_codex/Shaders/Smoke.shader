Shader "Academy/Smoke"
{
    Properties
    {
        _SA("Lit from right, top, back + shape", 2D) = "white" {}
        _SB("Lit from left, below, front", 2D) = "white" {}
        [HDR][MainColor] _BaseColor("Colour", Color) = (1,1,1,1)
        _Soft("Fade near surfaces", Float) = .8
        _Glow("Light from inside", Range(0,8)) = 0
        _Through("Light coming through", Range(0,3)) = 1
        _Near("Fade close to the camera", Float) = 1.5
        _Far("Unfogged share", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Smoke" Tags { "LightMode" = "UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _SA_ST, _SB_ST; half4 _BaseColor; float _Soft, _Glow, _Through, _Near, _Far;
            CBUFFER_END
            TEXTURE2D(_SA); TEXTURE2D(_SB);
            half4 Frag(FVar i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); half4 a = SAMPLE_TEXTURE2D(_SA, sampler_TrilinearRepeatAniso4, i.uv.xy), b = SAMPLE_TEXTURE2D(_SB, sampler_TrilinearRepeatAniso4, i.uv.xy); half al = a.a * i.color.a * _BaseColor.a; al *= FSoft(i, _Soft) * saturate((i.positionCS.w - .3) / max(_Near, .01)); clip(al - .002);
                float3 dx = ddx(i.positionWS), dy = ddy(i.positionWS); float2 ux = ddx(i.uv.xy), uy = ddy(i.uv.xy); float det = ux.x * uy.y - ux.y * uy.x; float3 T = normalize((dx * uy.y - dy * ux.y) * (det < 0 ? -1 : 1)), B = normalize((dy * ux.x - dx * uy.x) * (det < 0 ? -1 : 1)); float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half3 P = a.rgb, N = half3(b.r, b.g, b.b);
                #define LITBY(L) (dot(half3(max(dot(L, T), 0), max(dot(L, B), 0), max(-dot(L, V), 0) * _Through) , P * half3(max(dot(L, T), 0), max(dot(L, B), 0), max(-dot(L, V), 0))) + dot(half3(max(-dot(L, T), 0), max(-dot(L, B), 0), max(dot(L, V), 0)), N * half3(max(-dot(L, T), 0), max(-dot(L, B), 0), max(dot(L, V), 0))))
                Light ml = GetMainLight(TransformWorldToShadowCoord(i.positionWS)); half3 c = ml.color * ml.shadowAttenuation * LITBY(ml.direction);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS); inputData.positionCS = i.positionCS; uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light l = GetAdditionalLight(lightIndex, i.positionWS); c += l.color * min(l.distanceAttenuation, 2) * LITBY(l.direction);
                LIGHT_LOOP_END
                #endif
                c /= 1 + .55 * max(c.r, max(c.g, c.b)); half3 amb = SampleSH(float3(0,1,0)) * (P.g * .6 + .1) + SampleSH(float3(0,-1,0)) * (N.g * .4) + SampleSH(V) * .25; half3 col = (c + amb) * _BaseColor.rgb * i.color.rgb + _Glow * i.color.rgb * a.a;
                return FOutAlpha(col, al, i);
            }
            ENDHLSL
        }
    }
}
