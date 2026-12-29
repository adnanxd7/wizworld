Shader "Academy/Stained"
{
    // Coloured glass with the light behind it, and the coloured light that it throws on the floor.
    // In the mesh: colour = the glass, a = which pane; uv = place in the window in metres, 0 in the middle of a pane to 1 at its lead, shade.
    Properties
    {
        [Enum(Window,0,Light on the floor,1)] _Cast("Use", Float) = 0
        _Power("Brightness", Float) = 2.2
        _Sun("Towards the light", Vector) = (.8,.5,-.28,0)
        [HideInInspector] _To("Blend", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-60" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Stained" Tags { "LightMode" = "UniversalForward" } Blend One [_To] ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Sun; float _Cast, _Power, _To;
            CBUFFER_END
            half4 Frag(FVar i) : SV_Target
            {
                float2 p = i.uv.xy; float id = i.color.a * 97, e = i.uv.z; half3 c = i.color.rgb;
                if (_Cast > .5) { float3 w = i.positionWS; half n = AFbm(float3(w.x * 1.9, 5, w.z * 1.9)); return FOutAdd(c * c * (smoothstep(1, .15, e) * i.uv.w * _Power * (.55 + .9 * n)), i); }
                // thick old glass: streaks, seeds, darker towards the lead; the sun shows through where you look towards it
                half cloud = AFbm(float3(p * 2.1, id)), streak = ANoise(float3(p.x * 17, p.y * 1.7, id * 3)), seed = smoothstep(.80, .92, ANoise(float3(p * 46, id)));
                half v = (.34 + .95 * cloud + .22 * streak + .12 * seed) * lerp(1, .30, smoothstep(.70, 1, e)); float3 d = normalize(i.positionWS - _WorldSpaceCameraPos); half s = saturate(dot(d, normalize(_Sun.xyz)));
                half3 o = lerp(c, c * c, .55) * v * (.75 + 1.3 * pow(s, 5) + 1.1 * pow(s, 60)); o += c * pow(s, 26) * .22; return FOutAlpha(o * _Power, 1, i);
            }
            ENDHLSL
        }
    }
}
