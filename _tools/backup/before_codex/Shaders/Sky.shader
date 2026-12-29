Shader "Academy/Sky"
{
    Properties
    {
        _Top("High sky", Color) = (.13,.27,.52,1)
        _Mid("Middle sky", Color) = (.36,.52,.72,1)
        _Low("Low sky", Color) = (.95,.78,.60,1)
        _Below("Below the horizon", Color) = (.55,.56,.60,1)
        [HDR] _SunCol("Sun", Color) = (1,.80,.55,1)
        _SunDir("Where the sun is", Vector) = (.48,.51,.71,0)
        [NoScaleOffset] _Clouds("Cloud noise", 2D) = "gray" {}
        _Cover("Cloud cover", Range(0,1)) = .52
        _Size("Cloud size", Float) = .055
        _Dome("How round the cloud layer is", Float) = .16
        [HDR] _Bright("Cloud light", Color) = (1.25,1.05,.86,1)
        _Dark("Cloud shade", Color) = (.44,.47,.58,1)
        _Wind("Wind", Vector) = (.0016,.0007,0,0)
        _Power("Brightness", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Top, _Mid, _Low, _Below, _SunCol, _Bright, _Dark; float4 _SunDir, _Wind; float _Cover, _Size, _Power, _Dome;
            CBUFFER_END
            TEXTURE2D(_Clouds);
            float _ASkyBoost;      // seen from a dark place, the sky is much brighter than what is around you
            struct V2 { float4 cs : SV_POSITION; float3 d : TEXCOORD0; };
            V2 Vert(float4 p : POSITION) { V2 o; o.cs = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            half Puff(float2 u) { half4 a = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, u, 0), b = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, u * 3.7 + .31, 0); half c = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, u * .31 + .6, 0).a; return a.r * .72 + b.g * .16 + b.r * .12 + (c - .5) * lerp(.5, .3, saturate(_Dome * 2 - .4)); }
            half4 Frag(V2 i) : SV_Target
            {
                float3 d = normalize(i.d), s = normalize(_SunDir.xyz); float up = d.y, m = saturate(dot(d, s)); float t = _Time.y;
                half3 c = lerp(_Low.rgb, _Mid.rgb, smoothstep(-.02, .22, up)); c = lerp(c, _Top.rgb, smoothstep(.12, .85, up)); half side = saturate(dot(normalize(d.xz + 1e-4), normalize(s.xz)) * .5 + .5); c = lerp(c, c * half3(.86, .92, 1.06), (1 - side) * .8);
                half3 glow = _SunCol.rgb * (pow(m, 5) * .22 + pow(m, 40) * .45 + pow(m, 420) * 1.6); half disc = smoothstep(.99965, .99985, dot(d, s));
                half cov = 0; half3 cl = 0;
                [branch] if (up > .012)
                {
                    float2 q = d.xz / (up + _Dome), w = _Wind.xy * t; float2 u = q * _Size + w; half p = Puff(u), edge = 1 - _Cover; half a = smoothstep(edge, edge + .30, p); half p2 = Puff(u + s.xz * .010), p3 = Puff(u + s.xz * .026); half shade = saturate((p2 * .6 + p3 * .4 - edge) * 2.6); half lit = exp(-shade * 1.7) * lerp(1, .72, a * a);
                    cl = lerp(_Dark.rgb, _Bright.rgb, lit) + _SunCol.rgb * pow(m, 9) * (1 - a) * .9; cov = a * .95;
                    half st = SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, q * _Size * .55 * float2(1, .8) + w * .5 + .2, 0).b; half thin = smoothstep(.55, 1, st) * .42 * saturate((.5 - _Dome) * 3) * (1 - cov); c = lerp(c, _Bright.rgb * .92 + glow * .4, thin);
                    half fade = smoothstep(.012, .16, up); cov *= fade;
                }
                c += glow; c += _SunCol.rgb * disc * 26 * (1 - cov); c = lerp(c, cl + glow * .35, cov); c = lerp(c, _Below.rgb, smoothstep(.0, -.10, up));
                half far = max(_ASkyBoost, 1); c = lerp(max(c, 0), dot(max(c, 0), half3(.3, .5, .2)).xxx, saturate((far - 1) * .16)); return half4(c * _Power * far * GetPreExposureMultiplier(), 1);
            }
            ENDHLSL
        }
    }
}
