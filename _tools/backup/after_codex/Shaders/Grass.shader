Shader "Academy/Grass"
{
    Properties
    {
        [MainColor] _Root("Colour at the ground", Color) = (.05,.075,.02,1)
        _Tip("Colour at the tip", Color) = (.30,.36,.10,1)
        _Dry("Dry colour", Color) = (.62,.47,.18,1)
        _Through("Light through blades", Range(0,3)) = 1.2
        _Wind("Wind", Range(0,2)) = 1
        _Far("Gone at this distance", Float) = 48
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Off
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_VERTEX
        #define ACADEMY_EXTRA
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _Root, _Tip, _Dry; float _Far; half _Through, _Wind;
        CBUFFER_END
        float4 _AWind, _APlayer;

        void AVertexMod(inout AIn i)
        {
            float3 w = TransformObjectToWorld(i.positionOS.xyz), o = TransformObjectToWorld(i.rest.xyz); float h = i.color.r, len = i.color.a, t = _Time.y; w = lerp(o, w, 1 - smoothstep(_Far * .55, _Far, distance(o, _WorldSpaceCameraPos)));
            float g = ANoise(float3(o.xz * .23 - t * float2(.85,.5), t * .16)), g2 = ANoise(float3(o.xz * 1.1 - t * 1.4, t * .6)); float2 d = normalize(_AWind.xy + float2(.8, .35)) * (g * 1.5 - .25 + g2 * .35) + .12 * float2(sin(t * 3.7 + i.color.g * 40), cos(t * 3.1 + i.color.g * 60)); d *= _Wind * (1 + _AWind.z) * .42;
            float2 away = o.xz - _APlayer.xz; float r = length(away); float push = saturate(1 - r / max(_APlayer.w, .01)) * step(abs(o.y - _APlayer.y), 1.2); d += away / max(r, .05) * push * push * 1.5; float b = h * h * len; w.xz += d * b; w.y -= dot(d, d) * b * .38 + push * push * b * .5; i.positionOS.xyz = TransformWorldToObject(w);
        }
        half3 ALight(Light l, InputData d, ASurf s)
        {
            half a = l.distanceAttenuation * l.shadowAttenuation; half v = pow(saturate(dot(d.viewDirectionWS, -l.direction)), 3); half b = saturate(dot(-d.normalWS, l.direction) * .5 + .5); return s.albedo * half3(1.1,1.12,.5) * _Through * (b * .30 + v * 1.1) * a * l.color * s.occlusion;
        }
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            half h = i.color.r; half pt = ANoise(i.rest.xyz * .45); half3 tip = lerp(_Tip.rgb, _Dry.rgb, saturate(i.color.b * .75 + (pt - .5) * .9)); half3 c = lerp(_Root.rgb, tip, saturate(h * 1.15)); c *= lerp(.72, 1.25, i.color.g);
            float3 N = normalize(i.normalWS) * facing; s.albedo = c; s.occlusion = lerp(.30, 1, h); s.smoothness = .32 * h; s.normalWS = normalize(lerp(N, float3(0,1,0), .62));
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
    }
    FallBack Off
}
