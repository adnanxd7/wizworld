Shader "Academy/Land"
{
    Properties
    {
        [MainTexture] _A("Rock colour", 2D) = "gray" {}
        [Normal] _AN("Rock normal", 2D) = "bump" {}
        _AM("Rock AO, roughness, height", 2D) = "gray" {}
        _W("Woods and grass colour", 2D) = "gray" {}
        _AScale("Tiles per metre", Float) = .045
        _ATint("Rock tint", Color) = (1,1,1,1)
        _WTint("Woods tint", Color) = (1,1,1,1)
        _Snow("Snow colour", Color) = (.92,.95,1,1)
        _ANormal("Normal strength", Range(0,3)) = 1.4
        _Zero("Height of the clouds above the world", Float) = 2000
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
        float4 _A_ST, _W_ST; half4 _ATint, _WTint, _Snow; float _AScale, _Zero; half _ANormal;
        CBUFFER_END
        TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM); TEXTURE2D(_W);

        half3 ALight(Light l, InputData d, ASurf s) { half n = dot(d.normalWS, l.direction); half a = saturate(n), w = saturate((n + .45) / 1.45); return s.albedo * l.color * l.distanceAttenuation * l.shadowAttenuation * lerp(a, w, s.scatter.y * .45) * s.scatter.x; }

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.positionWS, n = normalize(i.normalWS); float dist = distance(_WorldSpaceCameraPos, p); half far = saturate(dist / 700); ATri t = ATriSetup(p, n, _AScale, 5), u = ATriSetup(p, n, _AScale * .19, 5);
            half3 c1 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb, c2 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), u).rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), u).rgb; half g1 = c1.g * 1.8, g2 = c2.g * 1.8; half3 c = lerp(c1, c2, .35 + .5 * far); c = lerp(c, dot(c, half3(.3, .5, .2)).xxx, .08) * _ATint.rgb * lerp(1, g1 * g2 * g2, .85);
            float3 nu = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), u, n, _ANormal * 1.5), nt = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, n, _ANormal * (1 - far * .75)); float3 nW = normalize(nu + nt - n);
            half n1 = ANoise(p * .047), n2 = ANoise(p * .17 + 3), n3 = ANoise(p * .55 + 9), run = ANoise(float3(p.x * .10, p.y * .012, p.z * .10)); half band = sin(p.y * .19 + p.x * .035 - p.z * .02 + n1 * 8); c *= (1 + .16 * band) * (.62 + .75 * run) * (.72 + .56 * n2); { ATri f = ATriSetup(p, n, _AScale * 4.7, 5); half g3 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), f).g * 1.8; c *= lerp(1, g3 * g3, .55 * saturate(1 - dist / 420)); c *= lerp(half3(1.10, .98, .86), half3(.88, .98, 1.12), smoothstep(.35, .7, ANoise(p * .009 + 5))); }
            half keep = saturate(i.color.b * 5 - .25); half sn = i.color.b * 1.2 + keep * ((nW.y - n.y) * .9 + (n1 - .5) * .42 + (n2 - .5) * .14 + (c2.g - .5) * .3) - (1 - keep) * .3; half snow = smoothstep(.13, .25, sn + (c1.g - .5) * .35 + saturate(nW.y - .45) * .22 * keep); half clump = n2 * .5 + n3 * .5; half wood = smoothstep(.34, .60, i.color.a + (clump - .5) * .9 + (n1 - .5) * .5) * (1 - snow);
            half3 w = ATriTex(TEXTURE2D_ARGS(_W, sampler_TrilinearRepeatAniso4), t).rgb * _WTint.rgb * (.35 + 1.1 * clump); c = lerp(c, w, wood); c = lerp(c, _Snow.rgb * (.84 + .16 * g1), snow); nW = normalize(lerp(nW, n, snow * .6));
            s.albedo = c; s.normalWS = nW; s.occlusion = i.color.r * lerp(1, m.r, .8 * (1 - snow)) * (1 - wood * .45 * (1 - clump)); s.scatter = half3(i.color.g, snow, 0); s.smoothness = lerp(.1, .42 + .3 * n3, snow); float up = p.y - _Zero; s.emission = c * half3(.52, .56, .62) * (.30 + .70 * saturate(.5 - .5 * nW.y)) * exp(-max(up + 60, 0) / 130) * (.35 + .65 * i.color.r);   // sunlit clouds below throw light up the walls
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
