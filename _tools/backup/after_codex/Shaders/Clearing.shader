Shader "Academy/Clearing"
{
    Properties
    {
        [MainTexture] _A("Colour", 2D) = "gray" {}
        [Normal] _AN("Normal", 2D) = "bump" {}
        _AM("AO, roughness, height", 2D) = "gray" {}
        _AScale("Tiles per metre", Float) = 1
        _Stretch("Grain direction stretch", Vector) = (1,1,1,0)
        [Toggle] _Upright("Grain runs upwards", Float) = 0
        _Sat("Own colour kept", Range(0,1)) = 1
        _ATint("Tint", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,3)) = 1
        _Rough("Roughness scale", Range(0,2)) = 1
        _Metal("Metal", Range(0,1)) = 0
        _Edge("Edge wear", Range(0,2)) = .5
        _EdgeTint("Worn colour", Color) = (.8,.7,.5,1)
        _Var("Variation", Range(0,1)) = .3
        [HDR] _Emit("Light", Color) = (0,0,0,0)
        [HDR] _GlowColor("Magic colour", Color) = (3,1.9,.6,1)
        _Glow("Magic amount", Range(0,1)) = 0
        _Open("How far it has cleared, metres", Float) = 0
        _Mid("Where it begins to clear, in the world", Vector) = (0,0,0,0)
        [HDR] _Rim("Light at the border", Color) = (1.2,3.4,7,1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_CLIP
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _A_ST, _Stretch; half4 _ATint, _EdgeTint, _Emit, _GlowColor; float _AScale; half _ANormal, _Rough, _Metal, _Edge, _Var, _Glow, _Upright, _Sat; float _Open; float4 _Mid; half4 _Rim;
        CBUFFER_END
        TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM);

        half3 AGlowTerm(float3 p, half edge)
        {
            half v = abs(ANoise(p * 3.1) - .5) * 2, w = abs(ANoise(p * 7.7 + 11) - .5) * 2; half vein = exp(-v * 26) + .5 * exp(-w * 22);
            return _GlowColor.rgb * _Glow * (vein * 1.6 + edge * edge * 1.4 + .06);
        }

        // stone turns clear from one point outwards, with a border that is never still
        float AEdge(float3 w) { float3 q = w * 1.7; return distance(w, _Mid.xyz) + (AFbm(q + _Time.y * .11) - .5) * 1.9 * saturate(_Open) - _Open; }
        half AClipOnly(AVar i) { return AEdge(i.positionWS) > 0 ? 1 : 0; }

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, nO = normalize(i.normalOS); bool up = _Upright > .5; float3 q = up ? p.yxz : p, nQ = up ? nO.yxz : nO; ATri t = ATriSetup(q * _Stretch.xyz, nQ, _AScale, 8); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb; c = lerp(dot(c, half3(.3, .59, .11)).xxx, c, _Sat) * _ATint.rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t).rgb;
            float3 nT = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nQ, _ANormal); float3 nW = TransformObjectToWorldNormal(up ? nT.yxz : nT); c *= lerp(1, .7 + .6 * i.color.a, _Var);
            half e = saturate(i.color.g * _Edge * (.4 + AFbm(p * 9))); c = lerp(c, c * .5 + _EdgeTint.rgb * .5, e); half rough = saturate(m.g * _Rough - e * .12);
            s.albedo = c * lerp(.35, 1, i.color.r); s.metallic = _Metal; s.smoothness = 1 - rough; s.occlusion = m.r * i.color.r; s.normalWS = nW; s.emission = _Emit.rgb + (_Glow > .001 ? AGlowTerm(p, i.color.g) : half3(0,0,0));
            float ed = AEdge(i.positionWS); clip(ed); s.emission += _Rim.rgb * saturate(_Open * 3) * (exp(-ed * 9) + .16 * exp(-ed * 1.7));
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
        Pass
        {
            Name "Meta"
            Tags { "LightMode" = "Meta" }
            Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex AMetaVert
            #pragma fragment AMetaFrag
            #pragma shader_feature EDITOR_VISUALIZATION
            #include "Include/AMeta.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
