Shader "Academy/Crystal"
{
    Properties
    {
        [MainColor] _BaseColor("Colour", Color) = (.10,.35,.45,1)
        [HDR] _GlowA("Light inside", Color) = (.25,1.6,2.0,1)
        [HDR] _GlowB("Light at the edges", Color) = (.5,1.5,1.7,1)
        _Shine("Reflections", Range(0,1)) = 1
        _Power("Brightness", Float) = 1
        _Pulse("Slow breathing", Range(0,1)) = .15
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Back
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _BaseColor, _GlowA, _GlowB; float _Power; half _Pulse, _Shine;
        CBUFFER_END
        

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS), N = normalize(i.normalWS); float3 R = TransformWorldToObjectDir(refract(-V, N, .70)); float3 p = i.rest.xyz; half a = 0;
            [unroll] for (int k = 1; k <= 5; k++) { float3 q = p + R * (k * .055) + i.color.a * 9; half n = ANoise(q * float3(11, 2.6, 11)); a += pow(saturate(1 - abs(n * 2 - 1) * 1.5), 5) * (1.05 - k * .16); half m = ANoise(q * float3(3.2, 1.3, 3.2) + 4); a += m * m * .16; }
            half fr = pow(1 - saturate(dot(N, V)), 2.6); half h = i.color.r; float2 e = abs(i.uv.xy * 2 - 1); half line_ = smoothstep(.86, .99, e.x) * .55; half br = 1 + _Pulse * sin(_Time.y * .8 + i.color.a * 20); half base = lerp(1.35, .28, sqrt(h));
            half frost = ANoise(p * 23) * ANoise(p * 7 + 3); s.albedo = _BaseColor.rgb * (.35 + frost); s.metallic = 0; s.smoothness = lerp(.93, .55, frost); s.occlusion = _Shine * lerp(.55, 1, saturate(h * 4)); s.normalWS = N;
            s.emission = _Power * br * (_GlowA.rgb * (a * .55 + .10) * base + _GlowB.rgb * (fr * .55 + line_ * .5) * lerp(.9, .5, h));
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
