#ifndef ACADEMY_META_INCLUDED
#define ACADEMY_META_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"
struct AMetaIn { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float4 color : COLOR; float2 uv0 : TEXCOORD0; float4 uv1 : TEXCOORD1; float2 uv2 : TEXCOORD2; };
AVar AMetaVert(AMetaIn i)
{
    AVar o = (AVar)0; o.positionCS = MetaVertexPosition(i.positionOS, i.uv1.xy, i.uv2, unity_LightmapST, unity_DynamicLightmapST); o.uv = i.uv0; o.color = i.color; o.rest = i.uv1; o.normalOS = i.normalOS;
    o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.normalWS = TransformObjectToWorldNormal(i.normalOS); o.tangentWS = float4(TransformObjectToWorldDir(i.tangentOS.xyz), i.tangentOS.w);
    #ifdef ACADEMY_REST_OS
    o.rest = float4(i.positionOS.xyz, 0);
    #endif
    #ifdef ACADEMY_REST_WS
    o.rest = float4(o.positionWS, 0); o.normalOS = o.normalWS;
    #endif
    return o;
}
half4 AMetaFrag(AVar i) : SV_Target
{
    ASurf s = (ASurf)0; s.alpha = 1; s.occlusion = 1; s.normalWS = normalize(i.normalWS); s.clip = 1; ASurface(i, 1, s); MetaInput m = (MetaInput)0; m.Albedo = s.albedo; m.Emission = s.emission; return MetaFragment(m);
}
#endif
