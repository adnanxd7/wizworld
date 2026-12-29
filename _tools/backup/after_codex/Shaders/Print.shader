Shader "Academy/Print"
{
    // Marks on a floor, thrown onto whatever stone lies inside a flat box, so they follow every bump. The picture darkens or lightens what is there (half grey changes nothing), so all light on the floor still counts.
    // In the mesh: uv = middle (x,z) and direction (x,z); colour = side, size, height of the middle, strength.
    Properties { [MainTexture] _BaseMap("Mark", 2D) = "gray" {} _Strength("Strength", Range(0,1)) = 1 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-40" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Print" Tags { "LightMode" = "UniversalForward" } Blend DstColor SrcColor, Zero One ZWrite Off ZTest Always Cull Front
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; float4 _BaseMap_TexelSize; float _Strength;
            CBUFFER_END
            TEXTURE2D(_BaseMap);
            half4 Frag(FVar i) : SV_Target
            {
                float2 s = GetNormalizedScreenSpaceUV(i.positionCS); float z = SampleSceneDepth(s); float3 P = ComputeWorldSpacePosition(s, z, UNITY_MATRIX_I_VP); float w = LinearEyeDepth(z, _ZBufferParams);
                float2 d = P.xz - i.uv.xy, f = i.uv.zw, r = float2(f.y, -f.x), q = float2(dot(d, r) * i.color.r, dot(d, f)) / i.color.g; float up = abs(P.y - i.color.b); clip(min(.5 - max(abs(q.x), abs(q.y)), .10 - up));
                float lod = log2(max(1, _BaseMap_TexelSize.z / i.color.g * w * 1.15 * (_ScreenParams.w - 1))) - .4; half m = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_TrilinearRepeatAniso4, q + .5, lod).r;
                half v = lerp(.5, m, _Strength * i.color.a * saturate((.10 - up) * 30) * saturate(1 - (w - 9) / 14)); return half4(v.xxx, 1);
            }
            ENDHLSL
        }
    }
}
