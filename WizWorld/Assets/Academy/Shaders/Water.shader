Shader "Academy/Water"
{
    Properties
    {
        [NoScaleOffset] _Waves("Ripples", 2D) = "bump" {}
        [NoScaleOffset] _Flow("Noise", 2D) = "gray" {}
        _Deep("Deep colour", Color) = (.004,.018,.024,1)
        _Shallow("Shallow colour", Color) = (.05,.16,.16,1)
        _Clear("How far you can see down", Float) = 3
        _Scale("Ripple size", Vector) = (.11,.23,.03,.045)
        _Bump("Ripple strength", Range(0,2)) = .5
        _Bend("Bending of what is below", Range(0,.2)) = .04
        _Shine("Smoothness", Range(0,1)) = .95
        _Mirror("Reflection strength", Range(0,3)) = 1
        _Foam("Foam", Range(0,2)) = 0
        _FoamAt("Foam depth", Float) = 1.2
        [HDR] _GlowIn("Light from within", Color) = (0,0,0,0)
        _Swell("Swell height", Float) = 0
        _Flat("Calm ripples far away", Float) = 60
        [HideInInspector] _PlanarOn("Mirror image", Float) = 0
        [HideInInspector] _PlanarTex("Mirror image", 2D) = "black" {}
        _Current("Current: direction xz, speed, swirl", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-50" }
        Pass
        {
            Name "Water" Tags { "LightMode" = "UniversalForward" } Blend One Zero ZWrite On Cull Back
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Deep, _Shallow, _GlowIn; float4 _Scale; float _Clear, _Bump, _Bend, _Shine, _Mirror, _Foam, _FoamAt, _Swell, _Flat, _PlanarOn; float4 _Current;
            CBUFFER_END
            TEXTURE2D(_Waves); TEXTURE2D(_Flow); TEXTURE2D(_PlanarTex);
            FVar Vert(FIn i) { FVar o = (FVar)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); float3 p = TransformObjectToWorld(i.positionOS.xyz); float t = _Time.y; if (_Swell > .001) { float d = saturate(1 - distance(p, _WorldSpaceCameraPos) / 700); p.y += _Swell * d * (sin(p.x * .11 + t * .9) * .5 + sin(p.z * .16 - t * 1.1 + p.x * .05) * .35 + sin((p.x + p.z) * .31 + t * 1.7) * .15); } o.positionWS = p; o.positionCS = TransformWorldToHClip(p); o.normalWS = float3(0,1,0); o.uv = i.uv; o.color = i.color; return o; }
            half3 Rip(float2 p, float t, float k)
            {
                float2 a = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p * _Scale.x + t * _Scale.zw)).xy, b = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p.yx * _Scale.y - t * _Scale.wz * 1.3)).xy, c = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p * _Scale.x * .13 + t * _Scale.zw * .2)).xy;
                float2 n = (a + b * .8 + c * 1.2) * _Bump * k; return normalize(half3(n.x, 1, n.y));
            }
            half4 Frag(FVar i) : SV_Target
            {
                float t = _Time.y; float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS); float dist = i.positionCS.w; half k = lerp(1, .22, saturate(dist / max(_Flat, 1))); half3 N;
                // flow map: the noise texture bends the current, and two copies of the ripples are carried along it in turn
                float2 fl = _Current.xy + (SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, i.positionWS.xz * .021).rg * 2 - 1) * _Current.w; if (_Current.z > .001) { float pa = frac(t * .12), pb = frac(t * .12 + .5); float2 go = fl * _Current.z * 8; N = normalize(lerp(Rip(i.positionWS.xz - go * pa, t * .4, k), Rip(i.positionWS.xz - go * pb + 3.7, t * .4, k), abs(pa * 2 - 1))); } else N = Rip(i.positionWS.xz, t, k); float2 s = GetNormalizedScreenSpaceUV(i.positionCS);
                float d0 = LinearEyeDepth(SampleSceneDepth(s), _ZBufferParams), z = d0 - dist; float2 s2 = s + N.xz * _Bend * saturate(z * .7) / max(1, dist * .12); float d1 = LinearEyeDepth(SampleSceneDepth(s2), _ZBufferParams); if (d1 < dist) { s2 = s; d1 = d0; } float thick = d1 - dist; float down = thick * max(V.y, .12);
                half3 under = SampleSceneColor(s2) / max(GetPreExposureMultiplier(), 1e-4); half3 tr = exp(-down / max(_Clear, .01) * half3(1.7, .85, .75)); half3 am = SampleSH(float3(0,1,0)); Light ml = GetMainLight(TransformWorldToShadowCoord(i.positionWS)); half3 lit = am + ml.color * ml.shadowAttenuation * saturate(ml.direction.y) * .5;
                half3 body = lerp(_Deep.rgb, _Shallow.rgb, saturate(tr.g)) * lit * 2 + _GlowIn.rgb * (1 - tr.g); half3 c = under * tr + body * (1 - tr);
                half f = .02 + .98 * pow(1 - saturate(dot(N, V)), 5); float3 R = reflect(-V, N); R.y = abs(R.y); half3 refl = GlossyEnvironmentReflection(R, i.positionWS, (1 - _Shine) * .7, 1, s) * _Mirror;
                if (_PlanarOn > .5) { float2 m = s + N.xz * float2(.55, .9) * .16 / (1 + dist * .035); refl = SAMPLE_TEXTURE2D_LOD(_PlanarTex, sampler_LinearClamp, m, 0).rgb; }
                float rough = max(1 - _Shine, .02); float a2 = rough * rough * rough * rough + 1e-5; half3 sp = 0;
                #define SPECOF(L, C) { float3 H = normalize(L + V); float nh = saturate(dot(N, H)); float q = nh * nh * (a2 * 30 - 1) + 1; sp += C * (a2 * 30 / (3.14159 * q * q)) * saturate(dot(N, L)) * .25 * f * 12; }
                SPECOF(ml.direction, ml.color * ml.shadowAttenuation)
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS; inputData.normalizedScreenSpaceUV = s; inputData.positionCS = i.positionCS; uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light l = GetAdditionalLight(lightIndex, i.positionWS, half4(1,1,1,1)); SPECOF(l.direction, l.color * l.distanceAttenuation * l.shadowAttenuation) c += l.color * l.distanceAttenuation * _Shallow.rgb * .08 * (1 - tr);
                LIGHT_LOOP_END
                #endif
                c = c * (1 - f) + refl * f + min(sp, 24);
                if (_Foam > .001) { half n1 = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, i.positionWS.xz * .09 + t * .012).g, n2 = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, i.positionWS.xz * .31 - t * .02).b; half e = saturate(1 - down / _FoamAt); half w = saturate((sin(down * 5 - t * 1.4 + n1 * 9) * .5 + .5) * e); half fm = saturate(e * 1.3 + w * .5 - (1 - n2 * n1 * 2.4)) * _Foam; c = lerp(c, lit * .85, saturate(fm)); }
                half edge = saturate(z * 9); c = lerp(under, c, edge); return FOutAlpha(c, 1, i);
            }
            ENDHLSL
        }
    }
}
