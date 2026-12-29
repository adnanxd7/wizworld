Shader "Academy/Barrier"
{
    Properties
    {
        _Flow("Flowing noise", 2D) = "gray" {}
        _Signs("Signs of the ward (light mask in alpha)", 2D) = "black" {}
        [HDR][MainColor] _BaseColor("Colour", Color) = (.35,1.1,1.6,1)
        [HDR] _Edge("Edge colour", Color) = (1.4,3.2,3.8,1)
        _Show("How much is up", Range(0,1)) = 1
        _Hit("Hit place and time", Vector) = (0,0,0,99)
        _Top("Height", Float) = 5.4
        _Middle("Middle of the signs", Vector) = (0,2.35,3.1,0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+8" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Barrier" Tags { "LightMode" = "UniversalForward" } Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Flow_ST; half4 _BaseColor, _Edge; float4 _Hit, _Middle; float _Show, _Top;
            CBUFFER_END
            TEXTURE2D(_Flow); TEXTURE2D(_Signs);
            half Ring(float2 q, float turn, float r0, float r1) { float s, c; sincos(turn, s, c); q = float2(q.x * c - q.y * s, q.x * s + q.y * c); float r = length(q); return SAMPLE_TEXTURE2D(_Signs, sampler_TrilinearRepeatAniso4, q * .5 + .5).a * smoothstep(r0, r0 + .01, r) * smoothstep(r1 + .01, r1, r); }
            half4 Frag(FVar i, bool front : SV_IsFrontFace) : SV_Target
            {
                float2 uv = i.uv.xy; float t = _Time.y; half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, uv * float2(.42, .12) + float2(0, -t * .11)).r, m = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, uv * float2(.9, .22) + float2(t * .02, -t * .19)).g; half silk = smoothstep(.35, .95, n * .6 + m * .55);
                half rim = exp(-i.color.r * 7) + exp(-i.color.r * 34) * 1.6; float2 q = (uv - _Middle.xy) / (_Middle.z * .5); half sg = Ring(q, t * .12, .0, .33) + Ring(q, -t * .16, .33, .585) + Ring(q, t * .10, .585, .83);
                float hd = distance(i.positionWS, _Hit.xyz), hr = _Hit.w * 5.5; half hit = exp(-(hd - hr) * (hd - hr) * 5) * saturate(1 - _Hit.w * .9) + exp(-hd * 1.8) * saturate(1 - _Hit.w * 1.8) * 1.6;
                half3 c = _BaseColor.rgb * (.028 + silk * .105 + sg * .80) + _Edge.rgb * (rim * (.13 + .20 * silk) + hit * (.05 + sg * 1.5 + silk * .16)); float e = _Show * (_Top + 1.0) - uv.y - (n - .5) * .5; half vis = saturate(e * 3.5), line1 = exp(-abs(e) * 9) * step(.001, _Show) * step(_Show, .998); c = c * vis + _Edge.rgb * line1 * .8; c *= lerp(.6, 1, FSoft(i, .25)); return FOutAdd(c, i);
            }
            ENDHLSL
        }
    }
}
