#ifndef ACADEMY_FX_INCLUDED
#define ACADEMY_FX_INCLUDED
#include "ATypes.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VolumetricFog.hlsl"
struct FIn { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float4 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct FVar { float4 positionCS : SV_POSITION; float4 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; float3 normalWS : TEXCOORD2; float4 color : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
FVar FVert(FIn i)
{
    FVar o = (FVar)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS); o.normalWS = TransformObjectToWorldNormal(i.normalOS); o.uv = i.uv; o.color = i.color; return o;
}
// 1 when far from whatever is behind, 0 when touching it
half FSoft(FVar i, half dist) { float2 s = GetNormalizedScreenSpaceUV(i.positionCS); float d = LinearEyeDepth(SampleSceneDepth(s), _ZBufferParams); return saturate((d - i.positionCS.w) / max(dist, .001)) * saturate((i.positionCS.w - _ProjectionParams.y) * 1.6); }
half4 FOutAdd(half3 c, FVar i) { c = MixVolumetricFog(c, 1, 2, false, i.positionCS); return half4(min(c, 60) * GetPreExposureMultiplier(), 1); }
half4 FOutAlpha(half3 c, half a, FVar i) { c *= GetPreExposureMultiplier(); c = MixVolumetricFog(c, a, 0, false, i.positionCS); return half4(c, a); }
#endif
