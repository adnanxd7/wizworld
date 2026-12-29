Shader "Academy/Glass"
{
    Properties
    {
        [HDR][MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        _Power("Brightness when lit", Float) = 6
        _Dim("Brightness when dark", Range(0,1)) = .05
        _Lit("How far the light has spread", Range(0,1)) = 1
        _Mid("Middle of the window, radius", Vector) = (0,12,0,2.1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _BaseColor; float4 _Mid; float _Power; half _Dim, _Lit;
        CBUFFER_END
        

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz; half n = ANoise(p * float3(5, 5, 1)), m = ANoise(p * float3(19, 19, 1) + 7), b = smoothstep(.70, .95, ANoise(p * float3(47, 47, 1) + 3)); float r = distance(p.xy, _Mid.xy) / _Mid.w; half on = smoothstep(r * .85, r * .85 + .15, _Lit); half3 c = i.color.rgb * _BaseColor.rgb;
            float3 N = normalize(i.normalWS), T = normalize(cross(float3(0,1,0), N)); s.normalWS = normalize(N + T * (n - .5) * .22 + float3(0,1,0) * (m - .5) * .18); s.albedo = c * .10; s.metallic = 0; s.smoothness = .90; s.occlusion = 1;
            s.emission = c * lerp(_Dim, _Power, on) * (.45 + .75 * n + .30 * m) * (1 + b * .8) * (1 + .06 * sin(_Time.y * .9 + n * 9));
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
