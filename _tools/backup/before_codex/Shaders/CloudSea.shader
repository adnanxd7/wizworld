Shader "Academy/CloudSea"
{
    Properties
    {
        [NoScaleOffset] _Clouds("Cloud noise", 2D) = "gray" {}
        _Low("Lowest top", Float) = -175
        _High("Highest top", Float) = -38
        _Floor("Bottom", Float) = -270
        _Thick("How dense", Float) = .075
        _Wind("Drift", Vector) = (.0011,.0006,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-60" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Clouds" Tags { "LightMode" = "UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Front
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            #include "Include/AHaze.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Wind; float _Low, _High, _Floor, _Thick;
            CBUFFER_END
            TEXTURE2D(_Clouds); float _AFrame; float4 _AFire;
            // the upper side of the clouds is one baked surface: height, sunlight, sky light, wisps
            half4 Map(float2 x) { return SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, x * (1.0 / 2400) + _Wind.xy * _Time.y, 0); }
            half4 Frag(FVar i) : SV_Target
            {
                float2 s = GetNormalizedScreenSpaceUV(i.positionCS); float raw = SampleSceneDepth(s); float3 o = _WorldSpaceCameraPos - _AStage.xyz, e = i.positionWS - _WorldSpaceCameraPos, v = normalize(e); float solid = 1e6;
                #if UNITY_REVERSED_Z
                if (raw > 0) solid = LinearEyeDepth(raw, _ZBufferParams) / max(dot(v, -UNITY_MATRIX_V[2].xyz), .05);
                #else
                if (raw < 1) solid = LinearEyeDepth(raw, _ZBufferParams) / max(dot(v, -UNITY_MATRIX_V[2].xyz), .05);
                #endif
                float t0 = 0, t1 = min(solid, 4200); if (o.y > _High) { if (v.y >= -.0005) return 0; t0 = (_High - o.y) / v.y; } else if (v.y > .0005) t1 = min(t1, (_High - o.y) / v.y); if (v.y < -.0005) t1 = min(t1, (_Floor - o.y) / v.y); if (t1 <= t0) return 0;
                float t = t0, tall = _High - _Low; float push = .60;
                [loop] for (int j = 0; j < 40; j++) { float3 q = o + v * t; float over = q.y - _Low - tall * Map(q.xz).r; if (over < 1.5) break; t += max(over * (push + min(t * .0004, .7)), 1.5 + t * .002); if (t >= t1) return 0; }
                float3 l = _MainLightPosition.xyz; half3 sun = lerp(dot(_MainLightColor.rgb, half3(.3, .5, .2)), _MainLightColor.rgb, .62); half mu = saturate(dot(v, l)); half ph = .82 + .5 * pow(mu, 4) + 2.0 * pow(mu, 18); float n = InterleavedGradientNoise(i.positionCS.xy, (int)((uint)_AFrame & 31u)); half3 c = 0; half T = 1; float d = 3.2 + t * .007; t = max(t - 3, t0) + d * n;
                [loop] for (int k = 0; k < 24; k++)
                {
                    if (t >= t1) break; float3 q = o + v * t; half4 m = Map(q.xz); float deep = _Low + tall * m.r - q.y; float dt = d;
                    if (deep > 0)
                    {
                        half w = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, (q.xz + q.y * float2(.6, -.4)) * .0052 + _Wind.xy * _Time.y * 6, 0).a; half dens = saturate(deep / 10 + (w - .55) * 1.25 * saturate(1 - deep / 30)) * saturate((solid - t) * .045); [branch] if (deep < 22 && t < 420) { half e1 = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, q.xy * .013 + .37, 0).a, e2 = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, q.zy * .013 + .11, 0).a; dens = saturate(dens - (1 - deep / 22) * saturate(1.15 - (e1 + e2)) * 1.3 * saturate(2 - t / 210)); } half a = 1 - exp(-dens * _Thick * min(dt, t1 - t));
                        half3 lit = sun * m.g * m.g * exp(-deep * .022) * ph * .62 + lerp(half3(.17, .19, .33), half3(.56, .62, .86), m.b * m.b * m.b * exp(-deep * .014)) * .58; { float3 fd = q + _AStage.xyz - _AFire.xyz; lit += half3(9, 2.6, .5) * _AFire.w * exp(-deep * .03) / (1 + dot(fd, fd) * .0045); } half4 hz = AHaze(q + _AStage.xyz); c += T * a * (lit * hz.a + hz.rgb); T *= 1 - a; if (T < .02) break;
                    }
                    else dt = max(-deep * .6, d);
                    t += dt;
                }
                half al = 1 - T; if (T < .02) { c /= max(al, .01); al = 1; } return half4(c * GetPreExposureMultiplier(), al);
            }
            ENDHLSL
        }
    }
}
