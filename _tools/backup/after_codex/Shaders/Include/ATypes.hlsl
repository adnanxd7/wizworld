#ifndef ACADEMY_TYPES_INCLUDED
#define ACADEMY_TYPES_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
SAMPLER(sampler_TrilinearRepeatAniso4);

struct AIn
{
    float4 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float4 tangentOS  : TANGENT;
    float4 color      : COLOR;
    float2 uv         : TEXCOORD0;
    float4 rest       : TEXCOORD1;   // where this bit of stone was when it was carved (keeps the grain fixed when pieces move)
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct AVar
{
    float4 positionCS : SV_POSITION;
    float2 uv         : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    float3 normalWS   : TEXCOORD2;
    float4 tangentWS  : TEXCOORD3;
    float4 color      : TEXCOORD4;
    float4 rest       : TEXCOORD5;
    float3 normalOS   : TEXCOORD6;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct ASurf
{
    half3 albedo; half metallic; half smoothness; half occlusion; float3 normalWS; half3 emission; half alpha; half3 scatter; half fuzz; half clip;
};

// ---------- noise
float AHash(float3 p) { p = frac(p * .3183099 + .1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
float ANoise(float3 x)
{
    float3 i = floor(x), f = frac(x); f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(lerp(AHash(i), AHash(i + float3(1,0,0)), f.x), lerp(AHash(i + float3(0,1,0)), AHash(i + float3(1,1,0)), f.x), f.y),
                lerp(lerp(AHash(i + float3(0,0,1)), AHash(i + float3(1,0,1)), f.x), lerp(AHash(i + float3(0,1,1)), AHash(i + float3(1,1,1)), f.x), f.y), f.z);
}
float AFbm(float3 p) { return ANoise(p) * .5 + ANoise(p * 2.03 + 7.1) * .25 + ANoise(p * 4.11 + 3.7) * .125 + .0625; }

// ---------- three-way projection
struct ATri { float3 w; float2 x, y, z; float3 s; };
ATri ATriSetup(float3 p, float3 n, float scale, float sharp)
{
    ATri t; t.w = pow(abs(n) + 1e-4, sharp); t.w /= dot(t.w, 1.0); t.s = float3(n.x < 0 ? -1 : 1, n.y < 0 ? -1 : 1, n.z < 0 ? -1 : 1);
    t.x = p.zy * scale; t.y = p.xz * scale + .37; t.z = p.xy * scale + .71; t.x.x *= t.s.x; t.y.x *= t.s.y; t.z.x *= -t.s.z; return t;
}
half4 ATriTex(TEXTURE2D_PARAM(tx, sm), ATri t) { return SAMPLE_TEXTURE2D(tx, sm, t.x) * t.w.x + SAMPLE_TEXTURE2D(tx, sm, t.y) * t.w.y + SAMPLE_TEXTURE2D(tx, sm, t.z) * t.w.z; }
float3 ATriNormal(TEXTURE2D_PARAM(tx, sm), ATri t, float3 n, half str)
{
    half3 a = UnpackNormalScale(SAMPLE_TEXTURE2D(tx, sm, t.x), str), b = UnpackNormalScale(SAMPLE_TEXTURE2D(tx, sm, t.y), str), c = UnpackNormalScale(SAMPLE_TEXTURE2D(tx, sm, t.z), str);
    a.x *= t.s.x; b.x *= t.s.y; c.x *= -t.s.z;
    a = half3(a.xy + n.zy, abs(a.z) * n.x); b = half3(b.xy + n.xz, abs(b.z) * n.y); c = half3(c.xy + n.xy, abs(c.z) * n.z);
    return normalize(a.zyx * t.w.x + b.xzy * t.w.y + c.xyz * t.w.z);
}
half AHeightBlend(half mask, half h, half soft) { return saturate((mask - (1 - h) * .6) / max(soft, .001)); }
// lamps held close to a body or a wall would burn it white; this softens only the last metre
half ANear(half a) { return a / (1 + a * .62); }
#endif
