Shader "Academy/Scan"
{
    Properties
    {
        [MainTexture] _BaseMap("Colour", 2D) = "gray" {}
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        _ARM("AO, roughness, metal", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        _Sat("Saturation", Range(0,1.5)) = 1
        _ANormal("Normal strength", Range(0,3)) = 1
        _Rough("Roughness scale", Range(0,2)) = 1
        _Metal("Metal scale", Range(0,1)) = 1
        [Toggle(_MOSS)] _MossOn("Moss", Float) = 0
        _M("Moss colour", 2D) = "gray" {}
        _MScale("Moss tiles per metre", Float) = .8
        _MTint("Moss tint", Color) = (1,1,1,1)
        _Moss("Moss amount", Range(0,1)) = .4
        _MossUp("Moss likes tops", Range(0,2)) = 1
        _Wet("Wetness", Range(0,1)) = 0
        _WetY("Water line", Float) = -1000
        [HDR] _Emit("Light", Color) = (0,0,0,0)
        [HDR] _GlowColor("Magic colour", Color) = (3,1.9,.6,1)
        _Glow("Magic amount", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_REST_OS
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST, _M_ST; half4 _BaseColor, _MTint, _Emit, _GlowColor; float _MScale, _WetY; half _Sat, _ANormal, _Rough, _Metal, _Moss, _MossUp, _Wet, _Glow, _MossOn;
        CBUFFER_END
        TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); TEXTURE2D(_ARM); TEXTURE2D(_M);

        half AMossMask(float3 p, float3 nW, half bias, half h, half amount)
        {
            half n = AFbm(p * 1.15) * .65 + AFbm(p * 5.3 + 3.1) * .35; half up = nW.y * .5 + .5;
            half m = up * _MossUp + (bias * 2 - 1) * .9 + (n - .5) * 2.2 + amount * 2.4 - 1.5; return smoothstep(.12, .62, m - h * .35);
        }

        half3 AGlowTerm(float3 p, half edge)
        {
            half v = abs(ANoise(p * 3.1) - .5) * 2, w = abs(ANoise(p * 7.7 + 11) - .5) * 2; half vein = exp(-v * 26) + .5 * exp(-w * 22);
            return _GlowColor.rgb * _Glow * (vein * 1.6 + edge * edge * 1.4 + .06);
        }

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float2 uv = i.uv * _BaseMap_ST.xy + _BaseMap_ST.zw; half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, uv).rgb; half3 m = SAMPLE_TEXTURE2D(_ARM, sampler_TrilinearRepeatAniso4, uv).rgb; half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_TrilinearRepeatAniso4, uv), _ANormal);
            float3 T = i.tangentWS.xyz, B = cross(i.normalWS, T) * i.tangentWS.w; float3 nW = normalize(T * n.x + B * n.y + i.normalWS * n.z); float3 p = i.positionWS;
            c = lerp(dot(c, half3(.3,.59,.11)).xxx, c, _Sat) * _BaseColor.rgb; half rough = saturate(m.g * _Rough);
            #ifdef _MOSS
                half mk = AMossMask(p, nW, .5, dot(c, .33), _Moss); half3 mc = ATriTex(TEXTURE2D_ARGS(_M, sampler_TrilinearRepeatAniso4), ATriSetup(p, i.normalWS, _MScale, 4)).rgb * _MTint.rgb; mc *= .65 + .7 * AFbm(p * 2.7);
                c = lerp(c, mc, mk); rough = lerp(rough, .92, mk); m.b *= 1 - mk;
            #endif
            half wet = saturate(_Wet * (.35 + 1.3 * smoothstep(.35, .7, AFbm(p * .55 + 2.2))) + smoothstep(.35, 0, p.y - _WetY)); c *= lerp(1, .55, wet); rough = lerp(rough, rough * .35 + .04, wet);
            s.albedo = c; s.metallic = m.b * _Metal; s.smoothness = 1 - rough; s.occlusion = lerp(.42, 1, m.r); s.normalWS = nW; s.emission = _Emit.rgb * c + (_Glow > .001 ? AGlowTerm(i.rest.xyz, 0) : half3(0,0,0));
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
            #pragma shader_feature_local _MOSS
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
            #pragma shader_feature_local _MOSS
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
            #pragma shader_feature_local _MOSS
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
            #pragma shader_feature_local _MOSS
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
            #pragma shader_feature_local _MOSS
            #include "Include/AMeta.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
