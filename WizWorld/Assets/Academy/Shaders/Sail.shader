Shader "Academy/Sail"
{
    Properties
    {
        [MainTexture] _A("Cloth colour", 2D) = "gray" {}
        [Normal] _AN("Cloth normal", 2D) = "bump" {}
        _AScale("Tiles per metre", Float) = 2
        _ATint("Tint", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,3)) = .8
        _Through("Light that comes through", Color) = (1,.75,.45,1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_EXTRA
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _A_ST; half4 _ATint, _Through; float _AScale; half _ANormal;
        CBUFFER_END
        TEXTURE2D(_A); TEXTURE2D(_AN);

        half3 ALight(Light l, InputData d, ASurf s) { half n = dot(d.normalWS, l.direction); return s.scatter * l.color * l.distanceAttenuation * (l.shadowAttenuation * .5 + .5) * saturate(-n * .85 + .15) * (.55 + .9 * pow(saturate(dot(-d.viewDirectionWS, l.direction)), 4)); }
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, nO = normalize(i.normalOS); ATri t = ATriSetup(p, nO, _AScale, 8); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb * _ATint.rgb; half seam = smoothstep(.030, .012, abs(frac(length(p.xz) * 1.45) - .5)); half stain = AFbm(p * 1.7);
            c *= (.72 + .5 * stain) * (1 - .30 * seam); s.albedo = c; s.smoothness = .22; s.occlusion = 1; s.normalWS = TransformObjectToWorldNormal(ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nO, _ANormal)); s.scatter = c * _Through.rgb * (1 - .5 * seam);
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
