#ifndef ACADEMY_MOTION_INCLUDED
#define ACADEMY_MOTION_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MotionVectorsCommon.hlsl"
struct AMIn { float4 position : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; float3 normalOS : NORMAL; float3 positionOld : TEXCOORD4; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct AMVar { float4 positionCS : SV_POSITION; float4 now : TEXCOORD0; float4 old : TEXCOORD1; float2 uv : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID };
AMVar AMotionVert(AMIn i)
{
    AMVar o = (AMVar)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o);
    o.positionCS = TransformObjectToHClip(i.position.xyz);
    o.now = mul(_NonJitteredViewProjMatrix, mul(UNITY_MATRIX_M, i.position)); float4 prev = (unity_MotionVectorsParams.x == 1) ? float4(i.positionOld, 1) : i.position; o.old = mul(_PrevViewProjMatrix, mul(UNITY_PREV_MATRIX_M, prev)); o.uv = i.uv; return o;
}
float4 AMotionFrag(AMVar i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    #ifdef ACADEMY_CLIP
    AVar v = (AVar)0; v.uv = i.uv; clip(AClipOnly(v) - .5);
    #endif
    return float4(CalcNdcMotionVectorFromCsPositions(i.now, i.old), 0, 0);
}
#endif
