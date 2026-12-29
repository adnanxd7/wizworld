Shader "Academy/Hair"
{
    Properties
    {
        [MainTexture] _BaseMap("Colour and shape", 2D) = "white" {}
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,3)) = 1
        _Spec("Shine", Range(0,2)) = .6
        _Cut("Cut", Range(0,1)) = .4
        _Fill("Soft light from the viewer's side", Range(0,3)) = 1.1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        Cull Off
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_EXTRA
        #define ACADEMY_ONLY_EXTRA
        #define ACADEMY_NEARLAMP 2.1
        #define ACADEMY_CLIP
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _BaseColor; half _ANormal, _Spec, _Cut, _Fill;
        CBUFFER_END
        TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); float _AFrame; static float3 gT; static half gS; half4 _AHeroA, _AHeroB, _AHeroF;
        // a film-maker's light on the people: a cool edge from one side, a warm one from the other, both from behind, and a little fill
        half3 AHero(half3 n, half3 v, half3 albedo)
        {
        half3 R = UNITY_MATRIX_V[0].xyz, U = UNITY_MATRIX_V[1].xyz; half e = 1 - saturate(dot(n, v)); half k = e * e * (.35 + .65 * e) * saturate(1 + 3 * dot(n, v)); half3 c = .05 + albedo * 1.5;
        return c * k * (_AHeroA.rgb * saturate(dot(n, normalize(-R * .85 + U * .55 - v * .35)) * 1.25) + _AHeroB.rgb * saturate(dot(n, normalize(R * .90 + U * .35 - v * .35)) * 1.25)) + albedo * _AHeroF.rgb * (saturate(dot(n, normalize(v + U * .7 + R * .35))) * .85 + .15);
        }

        half AClipOnly(AVar i)
        {
            half a = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, i.uv).a;
            #if defined(ACADEMY_SHADOW)
                return a > _Cut ? 1 : 0;
            #else
                return (a - _Cut * .55) / (1 - _Cut * .55) + .5 - (.08 + .84 * InterleavedGradientNoise(i.positionCS.xy, (int)_AFrame)) * .8;
            #endif
        }
        half3 ALight(Light l, InputData d, ASurf s)
        {
            float3 H = normalize(l.direction + d.viewDirectionWS); half a = l.distanceAttenuation * l.shadowAttenuation, nl = dot(d.normalWS, l.direction);
            float3 t1 = normalize(gT + d.normalWS * (gS * .22 - .06)), t2 = normalize(gT + d.normalWS * (gS * .22 + .16)); half h1 = dot(t1, H), h2 = dot(t2, H);
            half s1 = pow(saturate(1 - h1 * h1), 46), s2 = pow(saturate(1 - h2 * h2), 11); half back = pow(saturate(dot(d.viewDirectionWS, -l.direction)), 5);
            half3 r = s.albedo * saturate(nl * .62 + .38) + _Spec * (s1 * .055 + s2 * s.albedo * .55) * saturate(nl * .8 + .45) + s.albedo * back * .9; return r * a * l.color * s.occlusion;
        }
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, i.uv) * _BaseColor; half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_TrilinearRepeatAniso4, i.uv), _ANormal); float3 N = normalize(i.normalWS), T = normalize(i.tangentWS.xyz), B = cross(N, T) * i.tangentWS.w;
            s.albedo = c.rgb; s.occlusion = lerp(.45, 1, saturate((1 - i.uv.y) * 1.8)); s.normalWS = normalize(N + T * n.x * .6); s.smoothness = .25; s.clip = AClipOnly(i); gT = B; gS = dot(c.rgb, 3) - .5; half3 V = GetWorldSpaceNormalizeViewDir(i.positionWS); s.emission = c.rgb * SampleSH(V) * _Fill * s.occlusion * (saturate(dot(s.normalWS, V)) * .7 + .3) + AHero(s.normalWS, V, c.rgb * 1.6 + .02) * s.occlusion;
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
            #include "Include/ADepth.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "MotionVectors"
            Tags { "LightMode" = "MotionVectors" }
            ColorMask RG
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex AMotionVert
            #pragma fragment AMotionFrag
            #pragma multi_compile_instancing
            #include "Include/AMotion.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
