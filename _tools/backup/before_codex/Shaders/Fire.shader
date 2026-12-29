Shader "Academy/Fire"
{
    // dragon fire: hot in the middle, eaten away from the outside as it ages, dark smoke at the end. Particle colour: r = age, b = heat, a = share
    Properties
    {
        _SA("Smoke shapes", 2D) = "white" {}
        _Flow("Flowing noise", 2D) = "gray" {}
        [HDR] _Hot("Hottest", Color) = (4.6,2.5,.72,1)
        [HDR] _Mid("Middle", Color) = (2.9,.70,.05,1)
        [HDR] _Cool("Coolest", Color) = (.75,.06,.006,1)
        _Smoke("Smoke", Color) = (.07,.055,.05,1)
        _Soft("Fade near surfaces", Float) = 1.2
        _Near("Fade close to the camera", Float) = 3
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+10" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Fire" Tags { "LightMode" = "UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Hot, _Mid, _Cool, _Smoke; float _Soft, _Near;
            CBUFFER_END
            TEXTURE2D(_SA); TEXTURE2D(_Flow);
            half4 Frag(FVar i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); half4 a = SAMPLE_TEXTURE2D(_SA, sampler_TrilinearRepeatAniso4, i.uv.xy); half age = i.color.r, body = a.a;
                float3 p = i.positionWS; float t = _Time.y; half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(p.x + p.z * .7, p.y - p.z * .3) * .16 + float2(0, -t * .8)).r, m = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(p.z - p.x * .5, p.y + p.x * .2) * .41 + float2(t * .5, -t * 1.3)).g;
                half heat = body * .95 + (n - .5) * 1.7 + (m - .5) * 1.0 + (a.g - .4) * .5 - .16 - age * .80; heat *= i.color.b; half fire = smoothstep(0, .22, heat) * saturate(body * 4);
                half3 c = lerp(_Cool.rgb, _Mid.rgb, smoothstep(.06, .50, heat)); c = lerp(c, _Hot.rgb, smoothstep(.62, 1.35, heat));
                half smoke = body * smoothstep(.35, .8, age) * smoothstep(1, .8, age) * .5 * (1 - fire); half k = i.color.a * FSoft(i, _Soft) * saturate((i.positionCS.w - .4) / _Near);
                half3 col = c * fire * k + _Smoke.rgb * (_MainLightColor.rgb * .5 + .6) * smoke * k; half al = saturate((fire * .85 + smoke) * k); clip(max(al, fire * k) - .002); return half4(min(col, 60) * GetPreExposureMultiplier(), al);
            }
            ENDHLSL
        }
    }
}
