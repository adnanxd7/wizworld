Shader "Academy/Sea"
{
    // The open sea below the cliffs: long swells, small ripples, foam where it meets the rock, and the sun on it.
    Properties
    {
        [NoScaleOffset] _Waves("Ripples", 2D) = "bump" {}
        [NoScaleOffset] _FoamTex("Foam: lace, bubbles, patches", 2D) = "gray" {}
        [NoScaleOffset] _Shore("Distance to the rock, and which way the water flows (flow map)", 2D) = "white" {}
        _ShoreAt("Corner x, corner z, 1/width, 1/depth", Vector) = (0,0,0,0)
        _ShoreFar("Largest distance in the picture", Float) = 40
        _Deep("Deep colour", Color) = (.004,.050,.085,1)
        _Mid("Colour in the waves", Color) = (.02,.17,.20,1)
        _Shallow("Colour near the rock", Color) = (.08,.34,.34,1)
        _Top("High sky", Color) = (.13,.27,.52,1)
        _Middle("Middle sky", Color) = (.36,.52,.72,1)
        _Low("Low sky", Color) = (.95,.78,.60,1)
        [HDR] _SunCol("Sun", Color) = (1,.80,.55,1)
        _Sky("Sky brightness", Float) = 1
        _Height("Wave height", Float) = .55
        _Bump("Ripple strength", Float) = .5
        _Air("Haze per metre", Float) = .0011
        _Calm("Fade of the swell: centre x, z, half width, half depth", Vector) = (95,70,120,185)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-60" }
        Pass
        {
            Name "Sea" Tags { "LightMode" = "UniversalForward" } Blend One Zero ZWrite On Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _ShoreAt, _Calm; half4 _Deep, _Mid, _Shallow, _Top, _Middle, _Low, _SunCol; float _ShoreFar, _Sky, _Height, _Bump, _Air;
            CBUFFER_END
            TEXTURE2D(_Waves); TEXTURE2D(_FoamTex); TEXTURE2D(_Shore);
            // five long swells: x = height, yz = slope
            float3 Swell(float2 p, float t)
            {
                float3 o = 0; static const float4 W[5] = { float4(-.86,.51,.088,.52), float4(-.98,-.17,.146,.27), float4(-.55,.84,.231,.17), float4(-.77,-.64,.39,.075), float4(-.30,.95,.62,.045) };
                [unroll] for (int i = 0; i < 5; i++) { float2 d = W[i].xy; float k = W[i].z, a = W[i].w, f = k * dot(d, p) - sqrt(9.8 * k) * t * .82 + i * 1.7; float s, c; sincos(f, s, c); float e = exp(s - 1); o.x += a * (e * 2 - .7); o.yz += a * 2 * e * c * k * d; }      // sharp crests, wide troughs
                return o;
            }
            half Lace(float2 p, float t) { p *= .062; return SAMPLE_TEXTURE2D(_FoamTex, sampler_TrilinearRepeatAniso4, p + t * float2(-.004, .003)).r * .6 + SAMPLE_TEXTURE2D(_FoamTex, sampler_TrilinearRepeatAniso4, p.yx * 2.7 - t * float2(.005, .004)).r * .4; }
            float Reach(float2 p) { float2 q = abs(p - _Calm.xy) / _Calm.zw; return saturate((1 - max(q.x, q.y)) * 6); }
            FVar Vert(FIn i) { FVar o = (FVar)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); float3 p = TransformObjectToWorld(i.positionOS.xyz); p.y += Swell(p.xz, _Time.y).x * _Height * Reach(p.xz); o.positionWS = p; o.positionCS = TransformWorldToHClip(p); o.normalWS = float3(0,1,0); return o; }
            half3 SkyAt(float3 d)
            {
                float3 l = _MainLightPosition.xyz; float up = max(d.y, 0), m = saturate(dot(d, l)); half3 c = lerp(_Low.rgb, _Middle.rgb, smoothstep(-.02, .22, up)); c = lerp(c, _Top.rgb, smoothstep(.12, .85, up)); half side = saturate(dot(normalize(d.xz + 1e-4), normalize(l.xz)) * .5 + .5); c = lerp(c, c * half3(.86, .92, 1.06), (1 - side) * .8);
                return (c + _SunCol.rgb * (pow(m, 5) * .22 + pow(m, 40) * .45)) * _Sky;
            }
            half4 Frag(FVar i) : SV_Target
            {
                float t = _Time.y; float3 p = i.positionWS, V = GetWorldSpaceNormalizeViewDir(p), L = _MainLightPosition.xyz; float dist = distance(p, _WorldSpaceCameraPos); half3 sun = _MainLightColor.rgb; half far = saturate(dist / 900);
                float3 sw = Swell(p.xz, t); half near = 1 / (1 + dist * .0035);
                float2 a = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p.xz * .043 + t * float2(-.014, .009))).xy, b = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p.zx * .117 + t * float2(.021, -.017))).xy, c0 = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p.xz * .0091 + t * float2(-.004, .002))).xy;
                float2 sl = sw.yz * _Height * (1 - far * .55) + (a * .75 + b.yx * .55 * near + c0 * .9) * _Bump * (1 - far * .45); float3 N = normalize(float3(-sl.x, 1, -sl.y)); half nv = saturate(dot(N, V));
                // how far the rock is
                float2 su = (p.xz - _ShoreAt.xy) * _ShoreAt.zw; float4 sh = any(su != saturate(su)) ? float4(1, 0, 0, 0) : SAMPLE_TEXTURE2D_LOD(_Shore, sampler_LinearClamp, su, 0); float d = sh.r * _ShoreFar;
                // light that comes back out of the water
                half crest = saturate(sw.x * .55 + .35); half through = pow(saturate(dot(V, -normalize(L + N * .35))), 3) * crest; half3 am = SkyAt(float3(0, 1, 0)); half3 lit = am * .55 + sun * saturate(L.y) * .32;
                half3 body = lerp(_Deep.rgb, _Mid.rgb, crest * .65 + .25 * (1 - nv)); body = lerp(body, _Shallow.rgb, exp(-d * .17) * .8); half3 c = body * lit * 1.5 + _Mid.rgb * sun * through * 1.6;
                half f = .02 + .90 * pow(1 - nv, 5) * (1 - far * .35); float3 R = reflect(-V, N); R.y = abs(R.y) + .03; c = c * (1 - f) + SkyAt(normalize(R)) * f;
                // the path of the sun: wide and broken into sparks
                { float3 H = normalize(L + V); half nh = saturate(dot(N, H)); half ru = lerp(.10, .24, far), a2 = ru * ru; half q = nh * nh * (a2 - 1) + 1; half g = a2 / (3.14159 * q * q); half n1 = SAMPLE_TEXTURE2D(_FoamTex, sampler_TrilinearRepeatAniso4, p.xz * .11 + t * float2(.03, .02)).g, n2 = SAMPLE_TEXTURE2D(_FoamTex, sampler_TrilinearRepeatAniso4, p.zx * .083 - t * float2(.02, .035)).g; half spark = lerp(smoothstep(.34, .62, n1 * n2 * 2.1) * 2.4 + .25, 1, far); c += sun * min(g * spark * (.05 + f) * .55, 9); }
                // foam: churned at the rock, lines that run in, and a little on the crests
                half n0 = SAMPLE_TEXTURE2D(_FoamTex, sampler_TrilinearRepeatAniso4, p.xz * .017 + t * .004).b; float ph = t * .16 + n0 * .6, f0 = frac(ph), f1 = frac(ph + .5); half lace = lerp(Lace(p.xz - sh.gb * f0 * 7 + sl * 1.6, t), Lace(p.xz - sh.gb * f1 * 7 + sl * 1.6 + 31.7, t), abs(f0 * 2 - 1));      // carried along by the flow map, in two phases that take turns
                half run = sin(d * .46 + t * .85 + n0 * 9); half fo = exp(-d * .42) * 1.25 + pow(saturate(run * .5 + .5), 7) * exp(-d * .085) * 1.05 + exp(-d * .12) * .26; fo += smoothstep(1.15, 2.1, sw.x + n0 * 1.3) * .62 * Reach(p.xz) + smoothstep(.78, .98, n0) * .10; fo *= .72 + .5 * n0;
                half fm = smoothstep(1 - fo, 1 - fo + .42, lace) * saturate(fo * 3); c = lerp(c, half3(.86, .93, .95) * (am * .62 + sun * saturate(dot(N, L)) * .42), saturate(fm) * .93);
                float2 s = GetNormalizedScreenSpaceUV(i.positionCS); float z = LinearEyeDepth(SampleSceneDepth(s), _ZBufferParams) - i.positionCS.w; c = lerp(c, half3(.86, .93, .95) * (am * .62 + sun * .34), (z > 0 ? saturate(1 - z * .55) : 0) * .75 * smoothstep(.18, .5, lace));
                float3 v = -V; v.y = .012; half T = exp(-max(dist - 40, 0) * _Air); c = lerp(SkyAt(normalize(v)), c, T); return FOutAlpha(c, 1, i);
            }
            ENDHLSL
        }
    }
}
