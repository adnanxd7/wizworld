Shader "Academy/Glow"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        _Flow("Flowing noise", 2D) = "gray" {}
        [HDR][MainColor] _BaseColor("Colour", Color) = (1,1,1,1)
        [Enum(Texture,0,Dot,1,Ribbon,2,Star,3,Ring,4,Flame,5,Beam,6)] _Shape("Shape", Float) = 1
        _Soft("Fade near surfaces", Float) = .3
        _Speed("Flow speed", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 0
        [Enum(Off,0,On,1)] _ZTestAlways("Draw over everything", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+20" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Glow" Tags { "LightMode" = "UniversalForward" } Blend One One ZWrite Off Cull [_Cull]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST, _Flow_ST; half4 _BaseColor; float _Shape, _Soft, _Speed, _Cull, _ZTestAlways;
            CBUFFER_END
            TEXTURE2D(_BaseMap); TEXTURE2D(_Flow);
            half4 Frag(FVar i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); float2 uv = i.uv.xy, p = uv * 2 - 1; float r = length(p); half v = 0; half3 hot = 0; float t = _Time.y * _Speed; int s = (int)(_Shape + .5);
                if (s == 0) { half4 q = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, uv * _BaseMap_ST.xy + _BaseMap_ST.zw); v = q.a * dot(q.rgb, .3334); }
                else if (s == 1) { v = exp(-r * r * 5.5) * saturate((1 - r) * 4); v += exp(-r * r * 60) * 1.5; }
                else if (s == 2) { half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(uv.x * .35 - t * 1.7, uv.y * .3)).g, m = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(uv.x * .9 - t * 2.9, uv.y * .5 + .3)).b; float y = abs(p.y + (n - .5) * .7); v = exp(-y * y * 9) * (.25 + 1.2 * n * m * 2.2); half c = exp(-y * y * 90); v += c * 1.4; hot = c * .5; }
                else if (s == 3) { float2 a = abs(p); v = exp(-r * r * 26) * 2.2 + .55 * exp(-a.x * 26) * exp(-a.y * 3.2) + .55 * exp(-a.y * 26) * exp(-a.x * 3.2) + .10 * exp(-r * r * 4); v *= saturate((1 - r) * 3); }
                else if (s == 4) { float a = atan2(p.y, p.x) / 6.2832; half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(a * 3 + t * .2, r * .4 - t * .3)).r; float d = abs(r - .80 + (n - .5) * .10); v = exp(-d * d * 700) * 1.6 + exp(-d * d * 60) * .35 * n; v *= saturate((1 - r) * 8); }
                else if (s == 5)
                {
                    half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(uv.x * .5 + i.color.r * 7.3, uv.y * .45 - t * .9)).r, m = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(uv.x * .9 + .4, uv.y * .8 - t * 1.7)).g;
                    float y = uv.y; float x = p.x + ((n - .5) * .9 + (m - .5) * .5) * y; float w = .52 * sqrt(saturate(y * 5)) * pow(saturate(1 - y), .75) + .001; float d = saturate(1 - abs(x) / w); v = smoothstep(0, .55, d) * smoothstep(1, .55, y + (m - .5) * .5) * saturate(y * 12); hot = v * saturate(1 - y * 1.6) * half3(.25, .22, .10) * 3;
                }
                else { v = smoothstep(1, 0, abs(p.x)); v = v * v * smoothstep(0, .25, uv.y) * smoothstep(1, .55, uv.y); half n = SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, float2(uv.x * .6 + t * .01, uv.y * .08 - t * .006)).r; v *= .5 + n; }
                half4 vc = s == 5 ? half4(1,1,1, i.color.a) : i.color; half3 c = _BaseColor.rgb * vc.rgb * v * vc.a * _BaseColor.a + hot * vc.a * _BaseColor.a * dot(_BaseColor.rgb, .33);
                if (_Soft > .001) c *= FSoft(i, _Soft); return FOutAdd(c, i);
            }
            ENDHLSL
        }
    }
}
