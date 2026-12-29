Shader "Academy/Polish"
{
    // The wax on the hall's floor: a true mirror image, stronger the flatter you look, broken up by the slabs and by wear.
    Properties
    {
        [HideInInspector] _PlanarOn("Mirror image", Float) = 0
        [HideInInspector] _PlanarTex("Mirror image", 2D) = "black" {}
        [NoScaleOffset] _Waves("Unevenness", 2D) = "bump" {}
        _Slab("Slab width, depth, corner x, corner z", Vector) = (1.2,1.17,0,0)
        _Shine("Shine", Range(0,1)) = .8
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-70" }
        Pass
        {
            Name "Polish" Tags { "LightMode" = "UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Slab; float _PlanarOn, _Shine;
            CBUFFER_END
            TEXTURE2D(_Waves); TEXTURE2D(_PlanarTex);
            half4 Frag(FVar i) : SV_Target
            {
                if (_PlanarOn < .5) return 0; float3 p = i.positionWS, V = GetWorldSpaceNormalizeViewDir(p); half nv = saturate(V.y); float2 q = (p.xz - _Slab.zw) / _Slab.xy, id = floor(q), e = abs(frac(q) - .5);
                half worn = AFbm(float3(p.x * 1.7, 3, p.z * 1.7)), joint = smoothstep(.5, .485, max(e.x, e.y)); float2 tilt = float2(AHash(float3(id, 1)), AHash(float3(id, 7))) - .5; float2 n = UnpackNormal(SAMPLE_TEXTURE2D(_Waves, sampler_TrilinearRepeatAniso4, p.xz * .21)).xy * .012 + tilt * .010;
                float2 s = GetNormalizedScreenSpaceUV(i.positionCS) + n; half3 c = 0; float r = lerp(.0012, .0045, worn);      // a little blurred, more where it is worn
                [unroll] for (int k = 0; k < 5; k++) { float a = k * 2.4 + 6.2831853 * InterleavedGradientNoise(i.positionCS.xy, k); c += SAMPLE_TEXTURE2D_LOD(_PlanarTex, sampler_LinearClamp, s + float2(cos(a), sin(a) * 1.7) * r * sqrt((k + .5) / 5), 0).rgb; }
                half f = (.07 + .78 * pow(1 - nv, 3.2)) * _Shine * joint * lerp(1.08, .45, smoothstep(.42, .72, worn)); return FOutAlpha(c / 5 * f, f, i) ;
            }
            ENDHLSL
        }
    }
}
