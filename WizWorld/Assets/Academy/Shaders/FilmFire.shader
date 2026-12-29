Shader "Hidden/Academy/FilmFire"
{
    // The dragon's fire for the film: a real volume along the path that the burning breath takes, looked through step by step. Too slow for play.
    Properties
    {
        [HDR] _Hot("Hottest", Color) = (7.5,3.3,.85,1)
        [HDR] _Mid("Middle", Color) = (3.2,.62,.035,1)
        [HDR] _Cool("Coolest", Color) = (.62,.045,.004,1)
        _Smoke("Smoke", Color) = (.045,.038,.036,1)
        _Dense("How dense", Float) = 5
        _Rough("How torn", Float) = 1.75
        _Size("Size of the billows", Float) = 1.9
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+9" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Fire" Tags { "LightMode" = "UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Front
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            #define NODES 56
            CBUFFER_START(UnityPerMaterial)
            half4 _Hot, _Mid, _Cool, _Smoke; float _Dense, _Rough, _Size;
            CBUFFER_END
            float4 _FNode[NODES], _FMore[NODES]; int _FCount; float4 _FLow, _FHigh, _FWay, _FPole; float4x4 _FBall, _FBack; float _FTurn, _FHit, _FClock;      // node: place, radius (below 0: nothing before it); more: age 0..1, metres along
            float Hash(int3 p) { uint n = ((uint)p.x * 1597334673u) ^ ((uint)p.y * 3812015801u) ^ ((uint)p.z * 2798796415u); n = (n ^ (n >> 15)) * 2246822519u; n = (n ^ (n >> 13)) * 3266489917u; return (n ^ (n >> 16)) * (1.0 / 4294967296.0); }
            float Val(float3 p) { int3 i = (int3)floor(p); float3 f = p - floor(p); f = f * f * f * (f * (f * 6 - 15) + 10); return lerp(lerp(lerp(Hash(i), Hash(i + int3(1, 0, 0)), f.x), lerp(Hash(i + int3(0, 1, 0)), Hash(i + int3(1, 1, 0)), f.x), f.y), lerp(lerp(Hash(i + int3(0, 0, 1)), Hash(i + int3(1, 0, 1)), f.x), lerp(Hash(i + int3(0, 1, 1)), Hash(i + int3(1, 1, 1)), f.x), f.y), f.z); }
            // big rolls with sharp creases between them, smaller ones on top
            float Billow(float3 p, int n) { float a = 0, w = .5, s = 0; for (int k = 0; k < n; k++) { a += w * abs(Val(p) * 2 - 1); s += w; w *= .55; p = float3(p.y * 1.6 + p.z * 1.2, p.z * 1.6 - p.x * 1.2, p.x * 1.6 + p.y * 1.2) + 13.7; } return 1 - a / s; }
            // the nearest place on the stream: metres outside of it, its radius there, age, metres along, and the way from the middle
            float Stream(float3 p, out float r, out float age, out float along, out float3 off)
            {
                float best = 1e6; r = 1; age = 1; along = 0; off = 0;
                [loop] for (int i = 1; i < _FCount; i++) { float4 a = _FNode[i - 1], b = _FNode[i]; if (b.w < 0) continue; float3 ab = b.xyz - a.xyz; float u = saturate(dot(p - a.xyz, ab) / max(dot(ab, ab), 1e-5)); float R = lerp(abs(a.w), b.w, u); float3 o = p - a.xyz - ab * u; float d = length(o) - R; if (d < best) { best = d; r = R; off = o; age = lerp(_FMore[i - 1].x, _FMore[i].x, u); along = lerp(_FMore[i - 1].y, _FMore[i].y, u); } }
                return best;
            }
            half3 Heat(float h) { half3 c = lerp(_Cool.rgb, _Mid.rgb, smoothstep(.04, .42, h)); c = lerp(c, _Hot.rgb, smoothstep(.40, .92, h)); return c * (1 + 1.3 * smoothstep(.95, 1.5, h)); }
            half4 Frag(FVar i) : SV_Target
            {
                float2 s = GetNormalizedScreenSpaceUV(i.positionCS); float raw = SampleSceneDepth(s); float3 o = _WorldSpaceCameraPos, v = normalize(i.positionWS - o); float solid = raw > 0 ? LinearEyeDepth(raw, _ZBufferParams) / max(dot(v, -UNITY_MATRIX_V[2].xyz), .05) : 1e6;
                float3 inv = 1 / (abs(v) < 1e-5 ? 1e-5 : v); float3 a = (_FLow.xyz - o) * inv, b = (_FHigh.xyz - o) * inv, mn = min(a, b), mx = max(a, b); float t = max(max(mn.x, max(mn.y, mn.z)), .05), t1 = min(min(mx.x, min(mx.y, mx.z)), solid); if (t >= t1 || _FCount < 1) return 0;
                float jit = InterleavedGradientNoise(i.positionCS.xy, (int)_FTurn); half3 c = 0; float T = 1;
                [loop] for (int k = 0; k < 150; k++)
                {
                    if (t >= t1 || T < .008) break; float3 p = o + v * t; float r, age, along; float3 off; float d = Stream(p, r, age, along, off); float ds = 0, sig = 0; half3 src = 0;
                    if (d < r * .35)
                    {
                        float q = 1 + d / r; float3 w = off / r * _Size + _FWay.xyz * (along * .30) - float3(0, age * 1.1, 0); w += (Val(w * .9 + age * 2) - .5) * .7; float n = Billow(w, 4); float e = (1 - q * q) * 1.15 + (n - .60) * _Rough * (.55 + 1.2 * q + .9 * age) - age * age * 1.05 + .02 + .5 * saturate(1 - age * 14);
                        if (e > 0) { float body = saturate(e * 2.4); float h = saturate(e * 1.05) * lerp(1.30, .50, age) + (n - .6) * .55 + .55 * saturate(1 - age * 9); src = Heat(max(h, 0)); float soot = smoothstep(.45, .95, age) * smoothstep(.34, .05, h); src = lerp(src, _Smoke.rgb * (_MainLightColor.rgb * .22 + .35), soot); sig = body * (.18 + 1.25 * saturate(h) + .55 * soot) * _Dense / r; }
                        ds = clamp(r * .085, .035, .55);
                    }
                    else ds = max((d - r * .30) * .9, .05);
                    // where it breaks on the shield it runs off to all sides
                    if (_FHit > .01)
                    {
                        float3 l = mul(_FBall, float4(p, 1)).xyz; float R = length(l); float up = (R - .5) * 6.6; float3 nl = l / max(R, 1e-4); if (R < .5) { sig = 0; ds = max(ds, .05); ds = min(ds, max(-up * .6, .12)); }
                        else if (up < 4)
                        {
                            float mu = dot(nl, _FPole.xyz); float far = acos(clamp(mu, -1, 1)) * 3.3; float tall = .30 + .20 * far; float3 round = normalize(nl - _FPole.xyz * mu + 1e-4); float g = up / tall;
                            if (g < 1.6) { float3 w = round * 2.6 * saturate(far) + _FPole.xyz * (far * .55 - _FClock * 3.4) + nl * g * .8; float n = Billow(w, 4); float e = (1 - (g - .30) * (g - .30) * 1.5) * .75 * smoothstep(-.75, .45, mu) * _FHit + (n - .60) * _Rough * 1.05 - .16; if (e > 0) { float h = saturate(e * 1.2) * (.55 + .75 * saturate(mu)) + (n - .6) * .5; float sg = saturate(e * 2.2) * (.2 + saturate(h)) * _Dense * .42; src = (src * sig + Heat(max(h, 0)) * sg) / max(sig + sg, 1e-4); sig += sg; } ds = min(ds, .11); }
                            else ds = min(ds, max((up - tall * 1.5) * .6, .10));
                        }
                        else ds = min(ds, (up - 3.4) * .8);
                    }
                    if (sig > 0) { sig *= saturate((t - .6) * .5); float al = 1 - exp(-sig * ds); c += T * al * src; T *= 1 - al; }
                    t += ds * (k == 0 ? jit : .82 + .36 * frac(jit + k * .618034));
                }
                return half4(min(c, 60) * GetPreExposureMultiplier(), 1 - T);
            }
            ENDHLSL
        }
    }
}
