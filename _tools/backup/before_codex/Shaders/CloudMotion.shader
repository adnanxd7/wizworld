Shader "Academy/CloudMotion"
{
    // tells the picture sharpener how the sea of clouds moves, so that it does not smear; draws nothing
    Properties { [NoScaleOffset] _Clouds("Cloud noise", 2D) = "gray" {} _Low("Lowest top", Float) = -175 _High("Highest top", Float) = -38 _Floor("Bottom", Float) = -270 _Wind("Drift", Vector) = (.0011,.0006,0,0) }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            Name "MotionVectors" Tags { "LightMode" = "MotionVectors" } ColorMask RG ZWrite Off ZTest LEqual Cull Front
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Wind; float _Low, _High, _Floor;
            CBUFFER_END
            TEXTURE2D(_Clouds); float4 _AStage;
            float Top(float2 x) { return SAMPLE_TEXTURE2D_LOD(_Clouds, sampler_TrilinearRepeatAniso4, x * (1.0 / 2400) + _Wind.xy * _Time.y, 0).r; }
            float4 Frag(FVar i, out float depth : SV_Depth) : SV_Target
            {
                float3 o = _WorldSpaceCameraPos - _AStage.xyz, v = normalize(i.positionWS - _WorldSpaceCameraPos); float t0 = 0, t1 = 4200; if (o.y > _High) { if (v.y >= -.0005) discard; t0 = (_High - o.y) / v.y; } else if (v.y > .0005) t1 = min(t1, (_High - o.y) / v.y); if (v.y < -.0005) t1 = min(t1, (_Floor - o.y) / v.y); if (t1 <= t0) discard;
                float t = t0, tall = _High - _Low; bool hit = false; [loop] for (int j = 0; j < 40; j++) { float3 q = o + v * t; float over = q.y - _Low - tall * Top(q.xz); if (over < 1.5) { hit = true; break; } t += max(over * (.6 + min(t * .0004, .7)), 1.5 + t * .002); if (t >= t1) break; } if (!hit) discard;
                float4 w = float4(_WorldSpaceCameraPos + v * (t + 4), 1), c = mul(UNITY_MATRIX_VP, w), a = mul(_NonJitteredViewProjMatrix, w), b = mul(_PrevViewProjMatrix, w); depth = c.z / c.w; float2 m = a.xy / a.w - b.xy / b.w;
                #if UNITY_UV_STARTS_AT_TOP
                m.y = -m.y;
                #endif
                return float4(m * .5, 0, 0);
            }
            ENDHLSL
        }
    }
}
