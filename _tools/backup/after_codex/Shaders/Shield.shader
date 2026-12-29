Shader "Academy/Shield"
{
    Properties
    {
        _Flow("Flowing noise", 2D) = "gray" {}
        [HDR][MainColor] _BaseColor("Colour", Color) = (.4,.9,2,1)
        [HDR] _Edge("Edge colour", Color) = (3,2,.8,1)
        _Show("How much is up", Range(0,1)) = 1
        _Hit("Hit place and time", Vector) = (0,0,0,99)
        _From("Where it starts to grow, as a direction", Vector) = (0,-1,0,0)
        _Cells("Pattern size", Float) = 5
        _Crack("How broken it is", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+10" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Shield" Tags { "LightMode" = "UniversalForward" } Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Flow_ST; half4 _BaseColor, _Edge; float4 _Hit, _From; float _Show, _Cells, _Crack;
            CBUFFER_END
            TEXTURE2D(_Flow);
            float Hex(float2 p, out float2 id) { p.x *= 1.1547; p.y += fmod(floor(p.x), 2) * .5; float2 q = abs(frac(p) - .5); id = floor(p); return abs(max(q.x * 1.5 + q.y, q.y * 2) - 1); }
            half4 Frag(FVar i, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS), N = normalize(i.normalWS); half f = pow(saturate(1 - abs(dot(V, N))), 2.6); float2 uv = i.uv.xy; float t = _Time.y; float3 o = TransformObjectToWorld(float3(0,0,0)); float3 d = normalize(i.positionWS - o);
                half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, uv * float2(3, 1.5) + t * float2(.03, .05)).r, m = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, uv * float2(6, 3) - t * float2(.05, .02)).g; float2 id; float h = Hex(uv * float2(_Cells * 4, _Cells * 2), id); half cell = AHash(float3(id, 3)); half line1 = exp(-h * 26) * (.25 + .75 * smoothstep(.45, .8, n));
                float front2 = .5 - .5 * dot(d, normalize(_From.xyz + 1e-4)); float edge = _Show * 1.25 - front2 + (n - .5) * .22; half vis = saturate(edge * 6); half rim = exp(-abs(edge) * 16) * step(.001, _Show) * step(_Show, .995);
                half3 c = _BaseColor.rgb * (f * .50 + line1 * .55 + .012 + .05 * m * step(.75, cell)); float hd = distance(i.positionWS, _Hit.xyz); float hr = _Hit.w * 7; half hit = exp(-(hd - hr) * (hd - hr) * 2.9) * saturate(1 - _Hit.w * 1.1) + exp(-hd * 1.4) * saturate(1 - _Hit.w * 2.2) * 1.5; c += _Edge.rgb * hit * (.10 + line1 * 1.7 + m * .28);
                { half broke = step(cell, _Crack * .62) * step(.001, _Crack); half jag = exp(-abs(n - m) * 34); half beat = .7 + .3 * sin(t * 23 + cell * 40); c = c * (1 + .5 * _Crack * sin(t * 31)) + _Edge.rgb * broke * (line1 * 1.1 + jag * .45) * beat * (.4 + _Crack); }
                half touch = 1 - FSoft(i, .35); c += _BaseColor.rgb * touch * .8; c = c * vis + _Edge.rgb * rim; c *= front ? 1 : .55; c *= saturate(i.positionCS.w * .42 - .35); return FOutAdd(c, i);
            }
            ENDHLSL
        }
    }
}
