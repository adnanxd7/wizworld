#ifndef ACADEMY_FORWARD_INCLUDED
#define ACADEMY_FORWARD_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
#include "AHaze.hlsl"

struct AFVar
{
    AVar v;
    #if USE_VERTEX_SH_INTERPOLATOR
    half3 vertexSH : TEXCOORD8;
    #endif
    #ifdef USE_APV_PROBE_OCCLUSION
    float4 probeOcclusion : TEXCOORD9;
    #endif
};

AVar AVertCommon(AIn i)
{
    AVar o = (AVar)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o);
    #ifdef ACADEMY_VERTEX
    AVertexMod(i);
    #endif
    VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz); VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
    o.positionCS = p.positionCS; o.positionWS = p.positionWS; o.normalWS = n.normalWS; o.tangentWS = float4(n.tangentWS, i.tangentOS.w * GetOddNegativeScale());
    o.uv = i.uv; o.color = i.color; o.rest = i.rest; o.normalOS = i.normalOS;
    #ifdef ACADEMY_REST_OS
    o.rest = float4(i.positionOS.xyz, 0);
    #endif
    #ifdef ACADEMY_REST_WS
    o.rest = float4(p.positionWS, 0); o.normalOS = n.normalWS;
    #endif
    return o;
}

AFVar AForwardVert(AIn i)
{
    AFVar o = (AFVar)0; o.v = AVertCommon(i);
    #if USE_VERTEX_SH_INTERPOLATOR
        #ifdef USE_APV_PROBE_OCCLUSION
        o.vertexSH = SampleProbeSHVertex(o.v.positionWS, o.v.normalWS, GetWorldSpaceNormalizeViewDir(o.v.positionWS), o.probeOcclusion);
        #else
        o.vertexSH = SampleProbeSHVertex(o.v.positionWS, o.v.normalWS, GetWorldSpaceNormalizeViewDir(o.v.positionWS));
        #endif
    #endif
    return o;
}

// Unity's standard lighting, with two changes for lamp-lit places: lamps soften in the last metre, and each lamp also gives a little bounced light.
#ifndef ACADEMY_NEARLAMP
#define ACADEMY_NEARLAMP .62      // how strongly a lamp that is very close is held back; people hold theirs right beside the face
#endif
Light ASoft(Light l) { l.distanceAttenuation = l.distanceAttenuation / (1 + l.distanceAttenuation * ACADEMY_NEARLAMP); return l; }

// ---------- sun shadows that are sharp where things touch and grow softer with distance (percentage-closer soft shadows)
float4 _ASunSoft;   // x = how wide the sun looks, y = widest blur in metres, z = on
#if defined(_MAIN_LIGHT_SHADOWS_CASCADE) || defined(_MAIN_LIGHT_SHADOWS)
half APcss(float3 p, float2 pix)
{
    half ci = _MAIN_LIGHT_SHADOWS_CASCADE ? ComputeCascadeIndex(p) : 0; if (ci > 3.5) return 1; float4x4 M = _MainLightWorldToShadow[ci]; float3 c = mul(M, float4(p, 1)).xyz; if (c.z <= 0 || c.z >= 1) return 1;
    float perM = length(M[0].xyz), depM = length(M[2].xyz); float2 lo = 0, hi = 1; if (_MAIN_LIGHT_SHADOWS_CASCADE) { lo = float2(fmod(ci, 2), floor(ci * .5)) * .5; hi = lo + .5; } float e = _MainLightShadowmapSize.x * 1.5; lo += e; hi -= e;
    float a0 = InterleavedGradientNoise(pix, (int)((uint)(_Time.y * 60) & 63u)) * 6.2831853; float wide = _ASunSoft.y * perM; float sum = 0, cnt = 0; float z = c.z;
    [loop] for (int k = 0; k < 10; k++) { float r = sqrt((k + .5) / 10), a = a0 + k * 2.3999632; float d = SAMPLE_TEXTURE2D_LOD(_MainLightShadowmapTexture, sampler_PointClamp, clamp(c.xy + float2(cos(a), sin(a)) * r * wide, lo, hi), 0).r;
        #if UNITY_REVERSED_Z
        if (d > z + .0004) { sum += d - z; cnt++; }
        #else
        if (d < z - .0004) { sum += z - d; cnt++; }
        #endif
    }
    if (cnt < .5) return 1; float gap = sum / cnt / max(depM, 1e-6); float blur = clamp(gap * _ASunSoft.x, .012, _ASunSoft.y) * perM; blur = max(blur, _MainLightShadowmapSize.x * 1.2); half lit = 0;
    [loop] for (int j = 0; j < 14; j++) { float r = sqrt((j + .5) / 14), a = a0 + j * 2.3999632; lit += SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, float3(clamp(c.xy + float2(cos(a), sin(a)) * r * blur, lo, hi), z)); }
    return lerp(lit / 14, 1, GetMainLightShadowFade(p));
}
#endif
Light AMainLight(InputData d, half4 sm, AmbientOcclusionFactor ao)
{
    Light m = (Light)0;
    #if defined(_MAIN_LIGHT_SHADOWS_CASCADE) || defined(_MAIN_LIGHT_SHADOWS)
    [branch] if (_ASunSoft.z > .5) { m = GetMainLight(); m.shadowAttenuation = 1; if (dot(m.color, 1) > .001) m.shadowAttenuation = lerp(1, APcss(d.positionWS, d.positionCS.xy), GetMainLightShadowParams().x); m.color *= ao.directAmbientOcclusion; }
    else
    #endif
    m = GetMainLight(d, sm, ao, true, false);
    return m;
}
// ---------- light bent by moving water: on the bed below it and, fainter, on rock beside it
float4 _ACausticA[2], _ACausticB[2], _ACausticC[2];
half AWeb(float2 q, float t)
{
    float2 w = float2(ANoise(float3(q * .7, t * .35)), ANoise(float3(q.yx * .7 + 9, t * .31))) * 1.5; half a = 1 - abs(ANoise(float3(q + w, t * .55)) * 2 - 1), b = 1 - abs(ANoise(float3(q * 1.31 - w.yx + 4, t * .47 + 7)) * 2 - 1); half m = min(a, b); m *= m; m *= m; return m * m * 3 + m * .35;
}
half3 ACaustics(float3 p, float3 n)
{
    // only one pool can be near a point, so the pattern is worked out once
    float4 A = _ACausticA[0], B = _ACausticB[0]; half3 C = _ACausticC[0].rgb; float2 d = abs(p.xz - A.xy) - A.zw, d2 = abs(p.xz - _ACausticA[1].xy) - _ACausticA[1].zw; float edge = max(d.x, d.y), e2 = max(d2.x, d2.y); if (e2 < edge) { A = _ACausticA[1]; B = _ACausticB[1]; C = _ACausticC[1].rgb; edge = e2; }
    float h = p.y - B.x; half w = h < 0 ? exp(h * .30) * saturate(n.y * .6 + .5) * smoothstep(0, -.12, h) : exp(-h / max(B.z, .01) * 2.2) * saturate(.75 - n.y) * .55; w *= saturate(1 - max(edge, 0) / max(B.z * 1.5, .01)) * step(.001, B.y); half3 o = 0;
    [branch] if (w > .003) { float2 q = h < 0 ? p.xz : p.xz * .6 + float2(p.y, -p.y) * .8; o = AWeb(q * B.w, _Time.y) * w * B.y * C; }
    return o;
}
half4 APbr(InputData inputData, SurfaceData u)
{
    BRDFData b = InitializeBRDFData(u, false, false); BRDFData none = CreateEmptyBRDFData(); half4 sm = CalculateShadowMask(inputData); AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(inputData, u, false); uint layers = GetMeshRenderingLayer();
    Light ml = AMainLight(inputData, sm, ao); MixRealtimeAndBakedGI(ml, inputData.normalWS, inputData.bakedGI);
    half3 c = GlobalIllumination(b, none, 0, inputData.bakedGI, ao.indirectAmbientOcclusion, inputData.positionWS, inputData.normalWS, inputData.viewDirectionWS, inputData.normalizedScreenSpaceUV, false, true);
    c += LightingPhysicallyBased(b, none, ml, inputData.normalWS, inputData.viewDirectionWS, 0, true, false);
    #if defined(_ADDITIONAL_LIGHTS)
    uint cnt = GetAdditionalLightsCount();
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
    {
        CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
        Light l = GetAdditionalLight(lightIndex, inputData, sm, ao, true, false); c += LightingPhysicallyBased(b, none, l, inputData.normalWS, inputData.viewDirectionWS, 0, true, false);
    }
    #endif
    LIGHT_LOOP_BEGIN(cnt)
        Light l = ASoft(GetAdditionalLight(lightIndex, inputData, sm, ao, true, false)); c += LightingPhysicallyBased(b, none, l, inputData.normalWS, inputData.viewDirectionWS, 0, true, false);
        c += b.diffuse * l.color * l.distanceAttenuation * ao.indirectAmbientOcclusion * u.occlusion * (.055 + .035 * dot(inputData.normalWS, l.direction));
    LIGHT_LOOP_END
    #endif
    c += b.diffuse * ACaustics(inputData.positionWS, inputData.normalWS) * u.occlusion;
    return half4(min(c + u.emission, HALF_MAX), 1);
}

half4 AForwardFrag(AFVar f, bool front : SV_IsFrontFace) : SV_Target0
{
    AVar i = f.v; UNITY_SETUP_INSTANCE_ID(i);
    ASurf s = (ASurf)0; s.alpha = 1; s.occlusion = 1; s.normalWS = normalize(i.normalWS); s.clip = 1;
    ASurface(i, front ? 1.0 : -1.0, s);
    #ifdef ACADEMY_CLIP
    clip(s.clip - .5);
    #endif
    InputData d = (InputData)0; d.positionWS = i.positionWS; d.positionCS = i.positionCS; d.normalWS = normalize(s.normalWS); d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
    d.shadowCoord = TransformWorldToShadowCoord(i.positionWS, false); d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS); d.preExposureMultiplier = GetPreExposureMultiplier();
    GIParams g = (GIParams)0; g.positionWS = d.positionWS; g.normalWS = d.normalWS; g.viewDirWS = d.viewDirectionWS; g.positionSS = i.positionCS.xy;
    #if USE_VERTEX_SH_INTERPOLATOR
    g.vertexSH = f.vertexSH;
    #endif
    #ifdef USE_APV_PROBE_OCCLUSION
    g.vertexProbeOcclusion = f.probeOcclusion;
    #endif
    InitializeBakedGI(g, d.bakedGI, d.shadowMask);
    #ifdef ACADEMY_GI
    AGiMod(d, s);
    #endif
    half4 c;
    #ifndef ACADEMY_ONLY_EXTRA
    SurfaceData u = (SurfaceData)0; u.albedo = s.albedo; u.metallic = s.metallic; u.smoothness = s.smoothness; u.occlusion = s.occlusion; u.emission = s.emission; u.alpha = 1; u.normalTS = half3(0,0,1);
    c = APbr(d, u);
    #else
    c = half4(d.bakedGI * s.albedo * s.occlusion + s.emission, 1);
    #endif
    #ifdef ACADEMY_EXTRA
    {
        SurfaceData q = (SurfaceData)0; q.occlusion = s.occlusion; q.alpha = 1; half4 sm = CalculateShadowMask(d); AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(d, q, false); InputData inputData = d;
        Light ml = AMainLight(d, sm, ao); half3 e = ALight(ml, d, s);
        #if defined(_ADDITIONAL_LIGHTS)
        uint cnt = GetAdditionalLightsCount();
        #if USE_CLUSTER_LIGHT_LOOP
        [loop] for (uint li = 0; li < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); li++) { Light l = GetAdditionalLight(li, d, sm, ao, true, false); e += ALight(l, d, s); }
        #endif
        LIGHT_LOOP_BEGIN(cnt)
            Light l = ASoft(GetAdditionalLight(lightIndex, d, sm, ao, true, false)); e += ALight(l, d, s);
        LIGHT_LOOP_END
        #endif
        c.rgb += e;
    }
    #endif
    [branch] if (_AStage.w > 0) { half4 hz = AHaze(i.positionWS); c.rgb = c.rgb * hz.a + hz.rgb; }
    #ifdef SHADER_API_WEBGPU
    else c.rgb = lerp(_AAir.rgb, c.rgb, exp(-distance(i.positionWS, _WorldSpaceCameraPos) * _AAir.a));      // browsers have no volumetric fog, so the caves get this plain haze
    #endif
    c.rgb = ClampExposed(d.preExposureMultiplier * BlendDistanceFog(c.rgb, i.positionCS));
    return half4(c.rgb, s.alpha);
}
#endif
