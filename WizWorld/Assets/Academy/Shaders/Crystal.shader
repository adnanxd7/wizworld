Shader "Academy/Crystal"
{
    Properties
    {
        [MainColor] _BaseColor("Colour", Color) = (.10,.35,.45,1)
        [HDR] _GlowA("Light inside", Color) = (.25,1.6,2.0,1)
        [HDR] _GlowB("Light at the edges", Color) = (.5,1.5,1.7,1)
        _Obsidian("Obsidian", Float) = 0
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
        half4 _BaseColor, _GlowA, _GlowB; float _Power, _Obsidian; half _Pulse, _Shine;
        CBUFFER_END
        

        // The rest coordinate spans the whole formation. The deep striae move
        // with each plate after the blow, while the reflected sky moves with the eye.
        void Obsidian(AVar i, inout ASurf s)
        {
            float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS);
            float3 n = normalize(i.normalWS);
            float3 p = i.rest.xyz;
            float3 through = TransformWorldToObjectDir(refract(-V,n,.66));
            float3 q = p + through * (.095 + .13*i.color.a);
            float3 grain = float3(q.x - .39*q.y, q.y*.58, q.z);
            float warp = ANoise(grain*3.3+8);
            float strata = ANoise(grain*float3(30,4,9) + warp*2.5);
            float flint = ANoise(grain*float3(100,17,25) + strata*2);
            float cloud = ANoise(q*float3(2.6,1.7,3.1));
            float etch = sin(47*length(grain.xy + float2(.3,1.2)) + warp*5 + strata*.5);
            n = normalize(n + (.016*(strata-.5) + .006*etch + .008*(flint-.5))*float3(1,.52,.37));
            float3 r = reflect(-V,n);
            float rim = pow(1-saturate(dot(n,V)),3);
            float lip = i.color.g;
            float fissure = i.color.b;
            float hollow = 1-i.color.r;
            float hot = saturate(3.45*cloud + .84*strata - 2.05);
            float pulse = 1 + _Pulse*sin(_Time.y*1.24 + 2.9*warp + p.y*1.3 - p.x*.7);
            float depth = ANoise((p+through*.26)*float3(4.5,2.2,5.6)+3.1);
            // Screen-filtered inner fractures stay thin without breaking into dots on the approach.
            float vein = 1 - smoothstep(.003,.014 + min(.017,.68*fwidth(depth)),abs(depth-.5));
            float hair = saturate(1-abs(strata-.54)*32);
            float light = hot*pulse*lerp(1,.32,i.rest.w);
            // Soft internal echo offset from the fine fracture, seen through the polish.
            float fringe = saturate(1-abs(depth-.50)*9);
            float glow = (fissure*fissure*1.16 + hollow*hollow*.022 + vein*vein*.22 + fringe*fringe*.068 + hair*.027)*light;
            glow += .015*cloud*strata*(.3+hot);
            float horizon = smoothstep(-.05,.48,r.y + .15*warp);
            float glint = smoothstep(.62,.99,r.y*.65-r.x*.62-r.z*.21);
            s.normalWS = n;
            s.smoothness = saturate(.89 - .085*flint - .038*strata + lip*.073);
            s.metallic = .36;
            s.occlusion = _Shine*(.42 + .5*i.color.r + .25*lip);
            s.albedo = _BaseColor.rgb*(.55+cloud+.35*strata);
            s.emission = _Power*(_GlowA.rgb*glow + _GlowB.rgb*(lip*lip*(.009+.25*hot*hot)+.026*rim));
            // A narrow band of warm sky between the two banks, broken by the uneven polish.
            float sky = smoothstep(.26,.58,r.y-.33*abs(r.x)+.24*cloud);
            float edge = pow(saturate(1-abs(r.y-.36*r.x+.22*warp-.49)),18);
            s.emission += _Shine*float3(.064,.074,.080)*(horizon*(.25+.58*rim+.35*lip)+glint*.96)*(.44+strata);
            s.emission += _Shine*float3(.23,.20,.15)*(.24*sky + .43*edge)*(.24+flint)*(.34+i.color.r);
        }

        void ASurface(AVar i, float facing, inout ASurf s)
        {
            if (_Obsidian > .5) { Obsidian(i,s); return; }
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
