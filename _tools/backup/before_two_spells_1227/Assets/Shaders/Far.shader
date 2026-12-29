Shader "Academy/Far"
{
    Properties
    {
        [MainTexture] _A("Colour", 2D) = "gray" {}
        _AScale("Tiles per metre", Float) = .12
        _ATint("Tint", Color) = (1,1,1,1)
        [HDR] _Lit("Light from inside", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_EXTRA
        #define ACADEMY_ONLY_EXTRA
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _A_ST; half4 _ATint, _Lit; float _AScale;
        CBUFFER_END
        TEXTURE2D(_A);

        half3 ALight(Light l, InputData d, ASurf s) { half n = dot(d.normalWS, l.direction); half a = saturate(n), w = saturate((n + .45) / 1.45); return s.albedo * l.color * l.distanceAttenuation * l.shadowAttenuation * lerp(a, w, s.scatter.y * .45) * s.scatter.x; }

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, n = normalize(i.normalWS); ATri t = ATriSetup(i.positionWS, n, _AScale, 5); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb * _ATint.rgb * (1 + (i.color.a - .5) * .25); s.albedo = c; s.emission = _Lit.rgb * (.6 + .8 * i.color.a); s.normalWS = n; s.occlusion = i.color.r; s.scatter = half3(1, 0, 0); s.smoothness = .1;
        }

        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex AForwardVert
            #pragma fragment AForwardFrag
            #include_with_pragmas "Include/APragmas.hlsl"
            #include "Include/AForward.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ADepthVert
            #pragma fragment ADepthFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #define ACADEMY_SHADOW
            #include "Include/ADepth.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ADepthVert
            #pragma fragment ADepthFrag
            #pragma multi_compile_instancing
            #include "Include/ADepth.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ADepthVert
            #pragma fragment ADepthFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile _ _WRITE_SMOOTHNESS
            #define ACADEMY_WRITE_NORMALS
            #define ACADEMY_DETAIL_NORMALS
            #include "Include/ADepth.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
