Shader "Academy/StoneDeep"
{
    Properties
    {
        [MainTexture] _A("Stone colour", 2D) = "gray" {}
        [Normal] _AN("Stone normal", 2D) = "bump" {}
        _AM("Stone AO, roughness, height", 2D) = "gray" {}
        _AScale("Tiles per metre", Float) = .5
        _ATint("Tint", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,3)) = 1
        _Rough("Roughness scale", Range(0,2)) = 1
        _Var("Block-to-block variation", Range(0,1)) = .5
        _Shift("Every block its own piece of stone", Float) = 0
        _TintLo("Variation dark", Color) = (.72,.70,.68,1)
        _TintHi("Variation light", Color) = (1.12,1.08,1.0,1)
        _Edge("Edge wear", Range(0,2)) = .6
        _DirtTint("Colour in the cracks", Color) = (.32,.29,.25,1)
        [Toggle(_MACRO)] _Macro("Break up tiling", Float) = 0
        _MacroScale("Break up size", Float) = .18
        [Toggle(_GROUND)] _Ground("Ground layer on flat parts", Float) = 0
        _B("Ground colour", 2D) = "gray" {}
        [Normal] _BN("Ground normal", 2D) = "bump" {}
        _BM("Ground AO, roughness, height", 2D) = "gray" {}
        _BScale("Ground tiles per metre", Float) = .4
        _BTint("Ground tint", Color) = (1,1,1,1)
        _BSlope("Ground slope", Vector) = (.62,.86,0,0)
        [Toggle(_MOSS)] _MossOn("Moss", Float) = 1
        _M("Moss colour", 2D) = "gray" {}
        _MScale("Moss tiles per metre", Float) = .8
        _MTint("Moss tint", Color) = (1,1,1,1)
        _Moss("Moss amount", Range(0,1)) = .4
        _MossUp("Moss likes tops", Range(0,2)) = 1
        _Wet("Wetness", Range(0,1)) = 0
        _WetY("Water line", Float) = -1000
        [Toggle(ACADEMY_REST_WS)] _WorldGrain("Grain fixed to the world", Float) = 0
        [Toggle(_CARVED)] _Carved("Carved pattern (UV0)", Float) = 0
        [NoScaleOffset] _Carve("Carving: normal xy, depth, light mask", 2D) = "linearGrey" {}
        _CarveStr("Carving strength", Range(0,3)) = 1
        [HDR] _CarveGlow("Carving light", Color) = (0,0,0,0)
        [HDR] _GlowColor("Magic colour", Color) = (3,1.9,.6,1)
        _Disp("Displacement in metres", Float) = .08
        _Glow("Magic amount", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_VERTEX
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _A_ST, _B_ST, _M_ST, _Carve_ST; half4 _ATint, _TintLo, _TintHi, _DirtTint, _BTint, _MTint, _CarveGlow, _GlowColor; float4 _BSlope;
        float _AScale, _MacroScale, _BScale, _MScale, _WetY, _Shift, _Disp; half _ANormal, _Rough, _Var, _Edge, _Moss, _MossUp, _Wet, _CarveStr, _Glow, _Macro, _Ground, _MossOn, _Carved, _WorldGrain;
        CBUFFER_END
        TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM); TEXTURE2D(_B); TEXTURE2D(_BN); TEXTURE2D(_BM); TEXTURE2D(_M); TEXTURE2D(_Carve);

        void AVertexMod(inout AIn i)
        {
            float3 w = TransformObjectToWorld(i.positionOS.xyz), n = TransformObjectToWorldNormal(i.normalOS); float h = SAMPLE_TEXTURE2D_LOD(_AM, sampler_TrilinearRepeatAniso4, w.xz * _AScale + .37, 0).b; float big = AFbm(w * .6); w += n * ((h - .5) * _Disp + (big - .5) * _Disp * 1.4) * i.color.b; i.positionOS.xyz = TransformWorldToObject(w);
        }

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
            float3 p = i.rest.xyz, nO = normalize(i.normalOS); float3 p0 = p; p += i.color.a * _Shift * float3(23.1, 17.7, 29.3); ATri t = ATriSetup(p, nO, _AScale, 7);
            half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t).rgb; half str = _ANormal;
            #ifdef _MACRO
                ATri t2 = ATriSetup(p.xyz * .43 + 13.7, nO, _AScale, 7); half k = smoothstep(.32, .68, AFbm(p * _MacroScale)); half3 c2 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t2).rgb; half3 m2 = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t2).rgb;
                c = lerp(c, c2, k); m = lerp(m, m2, k); c *= lerp(.72, 1.22, AFbm(p * _MacroScale * .31 + 5));
            #endif
            float3 nR = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nO, str);
            #ifdef _MACRO
                nR = normalize(lerp(nR, ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t2, nO, str * 1.25), k));
            #endif
            half carve = 0, light = 0;
            #ifdef _CARVED
                half4 q = SAMPLE_TEXTURE2D(_Carve, sampler_TrilinearRepeatAniso4, i.uv); half2 xy = (q.rg * 2 - 1) * _CarveStr; carve = q.b; light = q.a;
            #endif
            c *= _ATint.rgb; c *= lerp(half3(1,1,1), lerp(_TintLo.rgb, _TintHi.rgb, i.color.a), _Var);
            half e = saturate(i.color.g * _Edge * (.45 + m.b)); c = lerp(c, c * 1.45 + .025, e); half rough = saturate(m.g * _Rough), ao = m.r * i.color.r;
            c *= lerp(_DirtTint.rgb, half3(1,1,1), smoothstep(.12, .78, i.color.r));
            float3 nW;
            #ifdef ACADEMY_REST_WS
                nW = nR;
            #else
                nW = TransformObjectToWorldNormal(nR);
            #endif
            #ifdef _CARVED
                { float3 T = normalize(i.tangentWS.xyz), Bt = cross(i.normalWS, T) * i.tangentWS.w; nW = normalize(nW + T * xy.x + Bt * xy.y); c *= lerp(1, .42, carve); ao *= lerp(1, .55, carve); }
            #endif
            #ifdef _GROUND
                half4 g = SAMPLE_TEXTURE2D(_B, sampler_TrilinearRepeatAniso4, p.xz * _BScale); half3 gm = SAMPLE_TEXTURE2D(_BM, sampler_TrilinearRepeatAniso4, p.xz * _BScale).rgb; half3 gn = UnpackNormalScale(SAMPLE_TEXTURE2D(_BN, sampler_TrilinearRepeatAniso4, p.xz * _BScale), 1);
                half gk = smoothstep(_BSlope.x, _BSlope.y, normalize(i.normalWS).y + (AFbm(p * .7) - .5) * .35 + (gm.b - m.b) * .25 + (i.color.b - .5) * .8);
                c = lerp(c, g.rgb * _BTint.rgb * lerp(.78, 1.15, AFbm(p * .23)), gk); rough = lerp(rough, gm.g, gk); ao = lerp(ao, gm.r * i.color.r, gk); nW = normalize(lerp(nW, normalize(float3(gn.x, gn.z, gn.y) + float3(i.normalWS.x, 0, i.normalWS.z)), gk));
            #endif
            #ifdef _MOSS
                half mk = AMossMask(p, normalize(lerp(nW, i.normalWS, .4)), i.color.b, m.b, _Moss) * (1 - carve * .75) * (1 - light * step(.01, _CarveGlow.a));
                half3 mc = ATriTex(TEXTURE2D_ARGS(_M, sampler_TrilinearRepeatAniso4), ATriSetup(p, nO, _MScale, 4)).rgb * _MTint.rgb; mc *= .65 + .7 * AFbm(p * 2.7);
                c = lerp(c, mc, mk); rough = lerp(rough, .92, mk); nW = normalize(lerp(nW, i.normalWS, mk * .35)); s.scatter = mc * mk * .35;
            #endif
            half wet = saturate(_Wet * (.35 + 1.3 * smoothstep(.35, .7, AFbm(p * .55 + 2.2))) + smoothstep(.35, 0, i.positionWS.y - _WetY)); 
            half pool = wet * saturate(1.4 - m.b * 1.2); c *= lerp(1, .52, wet * .9); rough = lerp(rough, lerp(rough * .55, .07, pool), wet); nW = normalize(lerp(nW, i.normalWS, pool * .55));
            s.albedo = c; s.metallic = 0; s.smoothness = 1 - rough; s.occlusion = ao; s.normalWS = nW; s.emission = light * _CarveGlow.rgb + (_Glow > .001 ? AGlowTerm(p, i.color.g) : half3(0,0,0));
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
            #pragma shader_feature_local _MACRO
            #pragma shader_feature_local _GROUND
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _CARVED
            #pragma shader_feature_local ACADEMY_REST_WS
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
            #pragma shader_feature_local _MACRO
            #pragma shader_feature_local _GROUND
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _CARVED
            #pragma shader_feature_local ACADEMY_REST_WS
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
            #pragma shader_feature_local _MACRO
            #pragma shader_feature_local _GROUND
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _CARVED
            #pragma shader_feature_local ACADEMY_REST_WS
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
            #pragma shader_feature_local _MACRO
            #pragma shader_feature_local _GROUND
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _CARVED
            #pragma shader_feature_local ACADEMY_REST_WS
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
            #pragma shader_feature_local _MACRO
            #pragma shader_feature_local _GROUND
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _CARVED
            #pragma shader_feature_local ACADEMY_REST_WS
            #include "Include/AMeta.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
