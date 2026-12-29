Shader "Academy/Character"
{
    Properties
    {
        [MainTexture] _BaseMap("Colour", 2D) = "gray" {}
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        _Mask("Metal, AO, skin, smoothness", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,3)) = 1
        _Smooth("Smoothness scale", Range(0,2)) = 1
        _Scatter("Skin glow", Color) = (.85,.30,.16,1)
        _Fuzz("Cloth fuzz", Range(0,3)) = .8
        _Dirt("Dust after the crash", Range(0,1)) = 0
        _SkinTint("Skin tint", Color) = (.80,.71,.66,1)
        [HDR] _RimLight("Edge light", Color) = (.55,.75,.95,1)
        _RimPower("Edge light tightness", Range(1,8)) = 3.6
        _Fill("Soft light from the viewer's side", Range(0,3)) = 1.1
        _DirtColor("Dust colour", Color) = (.36,.31,.25,1)
        [NoScaleOffset] _WeaveC("Cloth weave", 2D) = "gray" {}
        [NoScaleOffset][Normal] _WeaveN("Cloth weave bumps", 2D) = "bump" {}
        _Weave("Cloth weave strength", Range(0,2)) = 0
        _WeaveScale("Cloth weave size", Float) = 10
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Off
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_REST_OS
        #define ACADEMY_EXTRA
        #define ACADEMY_NEARLAMP 2.1
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _BaseColor, _Scatter, _DirtColor, _RimLight, _SkinTint; half _ANormal, _Smooth, _Fuzz, _Dirt, _RimPower, _Fill, _Weave; float _WeaveScale;
        CBUFFER_END
        TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); TEXTURE2D(_Mask); TEXTURE2D(_WeaveC); TEXTURE2D(_WeaveN); half4 _AHeroA, _AHeroB, _AHeroF;
        // a film-maker's light on the people: a cool edge from one side, a warm one from the other, both from behind, and a little fill
        half3 AHero(half3 n, half3 v, half3 albedo)
        {
        half3 R = UNITY_MATRIX_V[0].xyz, U = UNITY_MATRIX_V[1].xyz; half e = 1 - saturate(dot(n, v)); half k = e * e * (.35 + .65 * e) * saturate(1 + 3 * dot(n, v)); half3 c = .10 + albedo * 1.5;
        return c * k * (_AHeroA.rgb * saturate(dot(n, normalize(-R * .85 + U * .55 - v * .35)) * 1.25) + _AHeroB.rgb * saturate(dot(n, normalize(R * .90 + U * .35 - v * .35)) * 1.25)) + albedo * _AHeroF.rgb * (saturate(dot(n, normalize(v + U * .7 + R * .35))) * .85 + .15);
        }

        half3 ALight(Light l, InputData d, ASurf s)
        {
            half a = l.distanceAttenuation * l.shadowAttenuation, nl = dot(d.normalWS, l.direction); half3 r = 0;
            half w = saturate((nl + .45) / 1.45); r += s.albedo * s.scatter * max(0, w * w - saturate(nl)) * a * l.color;
            half f = 1 - saturate(dot(d.normalWS, d.viewDirectionWS)); r += s.fuzz * s.albedo * f * f * f * saturate(nl * .6 + .4) * a * l.color; r *= s.occlusion;
            half L = max(l.color.r, max(l.color.g, l.color.b)) * a * saturate(nl), over = max(0, L - .9) * .34; return (r - s.albedo * (1 - s.metallic) * saturate(nl) * a * l.color * over * lerp(.6, 1, saturate(s.scatter.r * 1.2))) / (1 + over);   // very strong light rolls off softly on people instead of burning out
        }

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, i.uv).rgb * _BaseColor.rgb; half4 m = SAMPLE_TEXTURE2D(_Mask, sampler_TrilinearRepeatAniso4, i.uv); half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_TrilinearRepeatAniso4, i.uv), _ANormal);
            float3 N = normalize(i.normalWS) * facing, T = i.tangentWS.xyz, B = cross(N, T) * i.tangentWS.w; half skin = m.b; c *= lerp(1, _SkinTint.rgb, skin); half cl = _Weave * (1 - skin) * (1 - m.r); if (cl > .01) { half3 wn = UnpackNormal(SAMPLE_TEXTURE2D(_WeaveN, sampler_TrilinearRepeatAniso4, i.uv * _WeaveScale)); half wc = dot(SAMPLE_TEXTURE2D(_WeaveC, sampler_TrilinearRepeatAniso4, i.uv * _WeaveScale).rgb, .333); n.xy += wn.xy * cl; c *= lerp(1, clamp(wc * 2.6, .45, 1.6), min(cl, 1) * .8); }
            half d = _Dirt * smoothstep(.38, .72, AFbm(i.rest.xyz * 7) + AFbm(i.rest.xyz * 23) * .4 - .1) * (1 - skin * .45); c = lerp(c, _DirtColor.rgb, d * .7);
            m.g *= facing > 0 ? 1 : .3; s.albedo = c; s.metallic = m.r * (1 - d); s.occlusion = m.g; s.smoothness = saturate(m.a * _Smooth) * (1 - d * .7); s.normalWS = normalize(T * n.x + B * n.y + N * n.z); s.scatter = _Scatter.rgb * skin; s.fuzz = _Fuzz * (1 - skin) * (1 - m.r);      // m.g: the inside of clothes is dark
            half3 V = GetWorldSpaceNormalizeViewDir(i.positionWS); half at = dot(s.normalWS, V), fr = pow(1 - saturate(at), _RimPower) * saturate(1 + 3 * at);      // the edge of a sleeve gets it, the inside of a coat, which looks away from us, does not
            half3 up = SampleSH(normalize(s.normalWS + float3(0, .6, 0))), to = SampleSH(V); up /= 1 + up * .5; to /= 1 + to * .5;      // under a bright sky people need less help
            s.emission = _RimLight.rgb * up * fr * m.g * (.35 + s.albedo) + s.albedo * (1 - s.metallic) * to * _Fill * (saturate(at) * .8 + .2) * m.g + AHero(s.normalWS, V, s.albedo * (1 - s.metallic * .5)) * m.g;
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
