Shader "Academy/Foliage"
{
    Properties
    {
        [MainTexture] _BaseMap("Colour and shape", 2D) = "white" {}
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        _ARM("AO, roughness", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,3)) = 1
        _Cut("Cut", Range(0,1)) = .4
        _Through("Light through leaves", Range(0,2)) = .8
        _Wind("Wind", Range(0,2)) = .5
        _Stiff("Height where wind is full", Float) = .6
        _Up("Normals bend up", Range(0,1)) = .4
        _Edge("Fade when seen edge-on", Range(0.001,.6)) = .30
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        Cull Off
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_VERTEX
        #define ACADEMY_EXTRA
        #define ACADEMY_CLIP
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _BaseColor; float _Stiff; half _ANormal, _Cut, _Through, _Wind, _Up, _Edge;
        CBUFFER_END
        TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); TEXTURE2D(_ARM); float _AFrame; float4 _AWind;

        void AVertexMod(inout AIn i)
        {
            float3 w = TransformObjectToWorld(i.positionOS.xyz); float3 o = TransformObjectToWorld(float3(0,0,0)); float h = saturate((w.y - o.y) / _Stiff); float t = _Time.y;
            float g = ANoise(float3(w.xz * .16 - t * float2(.55,.32), t * .13)); float2 d = normalize(_AWind.xy + float2(1e-3, 1e-3)) * (g * 1.3 - .2) * (1 + _AWind.z) + .16 * float2(sin(t * 3.1 + w.x * 2.7 + w.z), cos(t * 2.7 + w.z * 2.3));
            w.xz += d * h * h * _Wind * .30; w.y -= length(d) * h * h * _Wind * .06; i.positionOS.xyz = TransformWorldToObject(w);
        }
        half AClipOnly(AVar i)
        {
            half a = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, i.uv).a;
            #if defined(ACADEMY_SHADOW)
                return a > _Cut ? 1 : 0;
            #else
                float3 g = cross(ddx(i.positionWS), ddy(i.positionWS)); half e = abs(dot(g, GetWorldSpaceNormalizeViewDir(i.positionWS))) / max(length(g), 1e-9); a *= smoothstep(_Edge * .22, _Edge, e); a *= smoothstep(.35, 1.2, distance(i.positionWS, _WorldSpaceCameraPos));      // a plant right at the lens dissolves instead of hiding the player
                return a - _Cut + .5 + (InterleavedGradientNoise(i.positionCS.xy, (int)_AFrame) - .5) * .3;
            #endif
        }
        half3 ALight(Light l, InputData d, ASurf s)
        {
            half a = l.distanceAttenuation * l.shadowAttenuation; half b = saturate(dot(-d.normalWS, l.direction)); half v = pow(saturate(dot(d.viewDirectionWS, -l.direction)), 4); return s.albedo * half3(1.05,1.15,.55) * _Through * (b * .55 + v * .9) * a * l.color * s.occlusion;
        }
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, i.uv) * _BaseColor; half3 m = SAMPLE_TEXTURE2D(_ARM, sampler_TrilinearRepeatAniso4, i.uv).rgb; half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_TrilinearRepeatAniso4, i.uv), _ANormal);
            float3 N = normalize(i.normalWS) * facing, T = i.tangentWS.xyz, B = cross(N, T) * i.tangentWS.w; float3 w = normalize(T * n.x + B * n.y + N * n.z); float3 o = TransformObjectToWorld(float3(0,0,0)); half h = saturate((i.positionWS.y - o.y) / _Stiff);
            s.albedo = c.rgb * lerp(.75, 1.2, ANoise(o * .37 + i.positionWS * .21)); s.occlusion = m.r * lerp(.35, 1, h); s.smoothness = (1 - m.g) * .7; s.normalWS = normalize(lerp(w, float3(0,1,0), _Up)); s.clip = AClipOnly(i);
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
