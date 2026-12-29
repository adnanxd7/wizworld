#ifndef ACADEMY_DEPTH_INCLUDED
#define ACADEMY_DEPTH_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
float3 _LightDirection; float3 _LightPosition;
AVar ADepthVert(AIn i)
{
    AVar o = (AVar)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o);
    #ifdef ACADEMY_VERTEX
    AVertexMod(i);
    #endif
    float3 p = TransformObjectToWorld(i.positionOS.xyz); VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
    #ifdef ACADEMY_SHADOW
        #if _CASTING_PUNCTUAL_LIGHT_SHADOW
        float3 L = normalize(_LightPosition - p);
        #else
        float3 L = _LightDirection;
        #endif
        o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n.normalWS, L)));
    #else
        o.positionCS = TransformWorldToHClip(p);
    #endif
    o.positionWS = p; o.normalWS = n.normalWS; o.tangentWS = float4(n.tangentWS, i.tangentOS.w * GetOddNegativeScale()); o.uv = i.uv; o.color = i.color; o.rest = i.rest; o.normalOS = i.normalOS;
    #ifdef ACADEMY_REST_OS
    o.rest = float4(i.positionOS.xyz, 0);
    #endif
    #ifdef ACADEMY_REST_WS
    o.rest = float4(p, 0); o.normalOS = n.normalWS;
    #endif
    return o;
}
half4 ADepthFrag(AVar i, bool front : SV_IsFrontFace) : SV_Target0
{
    UNITY_SETUP_INSTANCE_ID(i);
    #ifdef ACADEMY_CLIP
    clip(AClipOnly(i) - .5);
    #endif
    #ifdef ACADEMY_WRITE_NORMALS
    float3 n = normalize(i.normalWS);
        #ifdef ACADEMY_DETAIL_NORMALS
        ASurf s = (ASurf)0; s.alpha = 1; s.occlusion = 1; s.normalWS = n; s.clip = 1; ASurface(i, front ? 1.0 : -1.0, s); n = normalize(s.normalWS); return half4(PackNormalWSToTexture(n), s.smoothness);
        #endif
    return half4(PackNormalWSToTexture(front ? n : -n), 0);
    #else
    return 0;
    #endif
}
#endif
