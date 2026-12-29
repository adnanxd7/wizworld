Shader "Academy/Beast"
{
    Properties
    {
        [MainTexture] _A("Hide colour", 2D) = "gray" {}
        [Normal] _AN("Hide normal", 2D) = "bump" {}
        _AM("AO, roughness, height", 2D) = "gray" {}
        _AScale("Tiles per metre", Float) = 1
        _ATint("Tint", Color) = (1,1,1,1)
        _Belly("Tint underneath", Color) = (1,1,1,1)
        _ANormal("Normal strength", Range(0,4)) = 1
        _Rough("Roughness scale", Range(0,2)) = 1
        _Edge("Edge light", Range(0,2)) = .5
        _Skin("Wing skin colour", Color) = (.3,.2,.18,1)
        [HDR] _Through("Light through wing skin", Color) = (.8,.25,.12,1)
        [Toggle(_SCALES)] _ScalesOn("Scales", Float) = 0
        _ScaleSize("Scales per metre", Float) = 7
        _ScaleBump("Scale height", Range(0,2)) = .8
        [Toggle(_MOSS)] _MossOn("Moss", Float) = 0
        _M("Moss colour", 2D) = "gray" {}
        _MScale("Moss tiles per metre", Float) = .8
        _MTint("Moss tint", Color) = (1,1,1,1)
        _Moss("Moss amount", Range(0,1)) = .4
        _MossUp("Moss likes tops", Range(0,2)) = 1
        [HDR] _GlowColor("Light in the cracks", Color) = (3,1.4,.3,1)
        _Glow("Crack light amount", Range(0,1)) = 0
        _Fade("Lost in shadow", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Off
        HLSLINCLUDE
        #define ACADEMY_SHADER
        #define ACADEMY_EXTRA
        #include "Include/ATypes.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _A_ST, _M_ST; half4 _ATint, _Belly, _Skin, _Through, _MTint, _GlowColor; float _AScale, _MScale; half _ANormal, _Rough, _Edge, _MossOn, _Moss, _MossUp, _Glow, _Fade, _ScalesOn, _ScaleBump; float _ScaleSize;
        CBUFFER_END
        TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM); TEXTURE2D(_M);

        half AMossMask(float3 p, float3 nW, half bias, half h, half amount)
        {
            half n = AFbm(p * 1.15) * .65 + AFbm(p * 5.3 + 3.1) * .35; half up = nW.y * .5 + .5;
            half m = up * _MossUp + (bias * 2 - 1) * .9 + (n - .5) * 2.2 + amount * 2.4 - 1.5; return smoothstep(.12, .62, m - h * .35);
        }

        // cells in space: x = distance to the centre, y = distance to the joint, z = a number for this cell; away = from the centre to here
        float3 ACells(float3 p, out float3 away)
        {
            float3 c = floor(p), f = p - c; float a = 9, b = 9; away = 0; float id = 0;
            for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++)
            {
                float3 o = float3(x, y, z), q = c + o; float3 h = frac(sin(float3(dot(q, float3(127.1, 311.7, 74.7)), dot(q, float3(269.5, 183.3, 246.1)), dot(q, float3(113.5, 271.9, 124.6)))) * 43758.5453); float3 d = f - o - .18 - h * .64; float k = dot(d, d);
                if (k < a) { b = a; a = k; away = d; id = h.x; } else if (k < b) b = k;
            }
            a = sqrt(a); b = sqrt(b); return float3(a, b - a, id);
        }
        half3 ALight(Light l, InputData d, ASurf s)
        {
            half a = l.distanceAttenuation * l.shadowAttenuation; half b = saturate(dot(-d.normalWS, l.direction)); half v = pow(saturate(dot(d.viewDirectionWS, -l.direction)), 3); return s.scatter * (b * .6 + v * .7) * a * l.color;
        }
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float2 f = i.uv; float3 nR = float3(f.xy, 1 - abs(f.x) - abs(f.y)); float tt = saturate(-nR.z); nR.xy += float2(nR.x >= 0 ? -tt : tt, nR.y >= 0 ? -tt : tt); nR = normalize(nR);
            float3 p = i.rest.xyz; ATri t = ATriSetup(p, nR, _AScale, 6); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t).rgb; ATri t2 = ATriSetup(p + 3.1, nR, _AScale * 2.7, 6);
            half thin = i.color.b; float3 nT = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nR, _ANormal * (1 - thin * .75)); nT = normalize(nT + (ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t2, nR, _ANormal * .7) - nR) * (1 - thin) * .6);
            float3 nO = normalize(i.normalOS) * facing, cr = cross(nR, nO); float k0 = 1 / max(1 + dot(nR, nO), .02); nT = nT + cross(cr, nT) + cross(cr, cross(cr, nT)) * k0; float3 nW = TransformObjectToWorldNormal(normalize(nT));
            c *= lerp(_Belly.rgb, _ATint.rgb, smoothstep(-.75, .15, nR.y + (AFbm(p * 1.7) - .5) * .5)); c *= lerp(.65, 1.25, AFbm(p * .9 + 4)); half e = saturate(i.color.g * _Edge * (.5 + m.b)); c = lerp(c, c * 1.9 + .02, e); c *= lerp(.38, 1, i.color.r); half rough = saturate(m.g * _Rough), ao = m.r * i.color.r;
            #ifdef _SCALES
                if (thin < .5)
                {
                    float3 sp = p * float3(1, 1, .72); float hd = smoothstep(7.0, 8.4, p.z), belly = smoothstep(-.35, -.75, nR.y) * smoothstep(.62, .35, abs(p.x)) * (1 - hd); float sz = _ScaleSize * (hd > .5 ? 2.3 : 1); float3 aw; float3 k = ACells(sp * sz, aw); half gr = smoothstep(.02, .20, k.y);
                    float bz = p.z * 3.4 + sin(p.x * 3) * .12, bf = frac(bz); half bg = smoothstep(0, .10, bf) * smoothstep(1.0, .97, bf); float3 bn = float3(0, 0, (bf - .55) * .9); gr = lerp(gr, bg, belly); half id = lerp(k.z, frac(floor(bz) * .37), belly);
                    float far = saturate(length(fwidth(sp * sz)) * 1.6 - .25); float3 push = lerp(aw * float3(1, 1, 1.25) + float3(0, 0, -.25), bn, belly); push -= nR * dot(push, nR); nW = normalize(nW + TransformObjectToWorldDir(push + cross(cr, push) + cross(cr, cross(cr, push)) * k0, false) * _ScaleBump * (1 - far)); 
                    c *= lerp(.28, 1, lerp(gr, .8, far)) * lerp(.72, 1.35, id); c = lerp(c, c * half3(1.35, 1.0, .72), saturate(id * 1.6 - .8) * .6); rough = lerp(.95, rough * lerp(.8, 1.15, id), gr); ao *= lerp(.55, 1, gr);
                }
            #endif
            half vn = abs(ANoise(p * float3(1.3, 1, 2.2)) - .5) * 2, v2 = abs(ANoise(p * float3(3.7, 2, 5.1) + 7) - .5) * 2; half vein = exp(-vn * 13) * .8 + exp(-v2 * 11) * .45; half3 sk = _Skin.rgb * lerp(.7, 1.25, AFbm(p * 2.3)) * lerp(1, .55, saturate(vein)); c = lerp(c, sk, thin); rough = lerp(rough, .62, thin); s.scatter = _Through.rgb * thin * lerp(1, .22, saturate(vein)) * lerp(.7, 1.2, AFbm(p * 1.1 + 9));
            #ifdef _MOSS
                half mk = AMossMask(p, nR, .5, m.b, _Moss) * (_Glow > .01 ? smoothstep(.1, .5, i.color.a) : 1); half3 mc = ATriTex(TEXTURE2D_ARGS(_M, sampler_TrilinearRepeatAniso4), ATriSetup(p, nR, _MScale, 4)).rgb * _MTint.rgb; c = lerp(c, mc, mk); rough = lerp(rough, .92, mk);
            #endif
            half gv = abs(ANoise(p * 4.3) - .5) * 2, gw = abs(ANoise(p * 9.7 + 11) - .5) * 2; half area = smoothstep(.40, .68, AFbm(p * 1.1 + 2)); half wd = saturate(i.color.a + (ANoise(p * 21) - .5) * .12); half crk = smoothstep(.30, .06, wd); half cr2 = crk * crk * (.05 + 1.1 * area) + smoothstep(.75, .1, wd) * .035 * area; c *= lerp(.25, 1, smoothstep(.0, .42, wd)); half pulse = .8 + .2 * sin(_Time.y * 2.1 + p.z * 1.7); s.emission = _GlowColor.rgb * _Glow * cr2 * pulse * (1 - thin);
            s.albedo = c * (1 - _Fade); s.metallic = 0; s.smoothness = (1 - rough) * (1 - _Fade); s.occlusion = ao; s.normalWS = nW;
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
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _SCALES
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
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _SCALES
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
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _SCALES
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
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _SCALES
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
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _SCALES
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
            #pragma shader_feature_local _MOSS
            #pragma shader_feature_local _SCALES
            #include "Include/AMeta.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
