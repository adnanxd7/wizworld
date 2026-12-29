Shader "Academy/Eye"
{
    Properties
    {
        [HDR] _Iris("Iris", Color) = (2.6,1.2,.2,1)
        [HDR] _Rim("Iris edge", Color) = (.7,.12,.02,1)
        _White("Around the iris", Color) = (.05,.03,.02,1)
        _Pupil("Pupil width", Range(0,1)) = .25
        _Slit("Slit pupil", Range(0,1)) = 1
        _Size("Iris size", Range(.2,1.5)) = .8
        _Lid("Closed", Range(0,1)) = 0
        _LidColor("Lid colour", Color) = (.09,.08,.07,1)
        _Power("Brightness", Float) = 1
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
        half4 _Iris, _Rim, _White, _LidColor; half _Pupil, _Slit, _Size, _Lid; float _Power;
        CBUFFER_END
        

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 d = normalize(i.rest.xyz); float a = acos(clamp(d.z, -1, 1)) / _Size; float2 q = normalize(d.xy + 1e-5) * a; float an = atan2(d.y, d.x); half ir = smoothstep(1.02, .94, a); half f1 = ANoise(float3(an * 9, a * 1.6, 2)) * .6 + ANoise(float3(an * 25, a * 2.4, 5)) * .4; half ring_ = smoothstep(.15, 1, a);
            float w = lerp(1, .32, _Slit); float pd = length(float2(q.x / max(_Pupil * w, .01), q.y / max(lerp(_Pupil, .80, _Slit), .01))); half pu = smoothstep(.86, 1.08, pd); half3 ic = lerp(_Iris.rgb, _Rim.rgb, ring_ * ring_) * (.35 + 1.25 * f1) * pu * lerp(1.3, 1, saturate(pd - 1));
            float lid = abs(d.y) - (1 - _Lid) * 1.02 + .10 * d.x * d.x; half ld = smoothstep(-.02, .01, lid); half3 em = ic * ir * _Power * (1 - ld);
            s.albedo = lerp(lerp(_White.rgb, half3(.01,.01,.01), ir), _LidColor.rgb * (.6 + .8 * AFbm(i.rest.xyz / max(length(i.rest.xyz), .001) * 6)), ld); s.metallic = 0; s.smoothness = lerp(.95, .3, ld); s.occlusion = 1; s.normalWS = normalize(i.normalWS); s.emission = em;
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
