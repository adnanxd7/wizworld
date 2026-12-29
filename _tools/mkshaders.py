# Writes the game's surface shaders. Each one is: properties + a surface function + the shared passes.
import os
O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Shaders/'
def shader(name,props,cb,tex,body,defs='',kw='',cull='Back',queue='Geometry',clip=False,motion=False,detailn=True,meta=True,extra='',shadowcull=None,opts=''):
    inc='#include "Include/%s.hlsl"'
    def P(nm,tag,state,prag,inner,d=''):
        return '''        Pass
        {
            Name "%s"
            Tags { "LightMode" = "%s" }
            %s
            HLSLPROGRAM
%s
%s%s
            ENDHLSL
        }
'''%(nm,tag,state,'\n'.join('            '+x for x in prag),''.join('            #define %s\n'%x for x in d.split() ),'\n'.join('            '+x for x in inner))
    k=['#pragma '+x for x in kw.split('\n') if x.strip()]
    s='Shader "Academy/%s"\n{\n    Properties\n    {\n%s\n    }\n    SubShader\n    {\n        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "%s" "Queue" = "%s" }\n        Cull %s\n        HLSLINCLUDE\n        #define ACADEMY_SHADER\n%s        #include "Include/ATypes.hlsl"\n        CBUFFER_START(UnityPerMaterial)\n%s\n        CBUFFER_END\n%s\n%s\n        ENDHLSL\n\n'%(name,'\n'.join('        '+x.strip() for x in props.strip().split('\n')),'TransparentCutout' if clip else 'Opaque',queue,cull,''.join('        #define %s\n'%x.replace('=',' ') for x in (defs+(' ACADEMY_CLIP' if clip else '')).split()),'\n'.join('        '+x.strip() for x in cb.strip().split('\n')),'\n'.join('        '+x.strip() for x in tex.strip().split('\n')),body)
    s+=P('ForwardLit','UniversalForward','ZWrite On ZTest LEqual',['#pragma vertex AForwardVert','#pragma fragment AForwardFrag','#include_with_pragmas "Include/APragmas.hlsl"']+k,[inc%'AForward'],'')
    s+=P('ShadowCaster','ShadowCaster','ZWrite On ZTest LEqual ColorMask 0'+(' Cull '+shadowcull if shadowcull else ''),['#pragma target 4.5','#pragma vertex ADepthVert','#pragma fragment ADepthFrag','#pragma multi_compile_instancing','#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW']+k,[inc%'ADepth'],'ACADEMY_SHADOW')
    s+=P('DepthOnly','DepthOnly','ZWrite On ColorMask R',['#pragma target 4.5','#pragma vertex ADepthVert','#pragma fragment ADepthFrag','#pragma multi_compile_instancing']+k,[inc%'ADepth'])
    s+=P('DepthNormals','DepthNormals','ZWrite On',['#pragma target 4.5','#pragma vertex ADepthVert','#pragma fragment ADepthFrag','#pragma multi_compile_instancing','#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT','#pragma multi_compile _ _WRITE_SMOOTHNESS']+k,[inc%'ADepth'],'ACADEMY_WRITE_NORMALS'+(' ACADEMY_DETAIL_NORMALS' if detailn else ''))
    if motion: s+=P('MotionVectors','MotionVectors','ColorMask RG',['#pragma target 4.5','#pragma vertex AMotionVert','#pragma fragment AMotionFrag','#pragma multi_compile_instancing']+k,[inc%'AMotion'])
    if meta: s+=P('Meta','Meta','Cull Off',['#pragma target 4.5','#pragma vertex AMetaVert','#pragma fragment AMetaFrag','#pragma shader_feature EDITOR_VISUALIZATION']+k,[inc%'AMeta'])
    s+=extra+'    }\n    FallBack Off\n}\n'
    open(O+name+'.shader','w',newline='\n').write(s)

MOSS='''
        half AMossMask(float3 p, float3 nW, half bias, half h, half amount)
        {
            half n = AFbm(p * 1.15) * .65 + AFbm(p * 5.3 + 3.1) * .35; half up = nW.y * .5 + .5;
            half m = up * _MossUp + (bias * 2 - 1) * .9 + (n - .5) * 2.2 + amount * 2.4 - 1.5; return smoothstep(.12, .62, m - h * .35);
        }
'''
GLOW='''
        half3 AGlowTerm(float3 p, half edge)
        {
            half v = abs(ANoise(p * 3.1) - .5) * 2, w = abs(ANoise(p * 7.7 + 11) - .5) * 2; half vein = exp(-v * 26) + .5 * exp(-w * 22);
            return _GlowColor.rgb * _Glow * (vein * 1.6 + edge * edge * 1.4 + .06);
        }
'''
# ------------------------------------------------------------------ stone: kit pieces, cave walls, carved panels
shader('Stone','''
[MainTexture] _A("Stone colour", 2D) = "gray" {}
[Normal] _AN("Stone normal", 2D) = "bump" {}
_AM("Stone AO, roughness, height", 2D) = "gray" {}
_AScale("Tiles per metre", Float) = .5
_ATint("Tint", Color) = (1,1,1,1)
_ANormal("Normal strength", Range(0,3)) = 1
_Rough("Roughness scale", Range(0,2)) = 1
_Var("Block-to-block variation", Range(0,1)) = .5
        _Shift("Every block its own piece of stone", Float) = 0
_TintLo("Variation dark", Color) = (.72,.70,.68,1)
_TintHi("Variation light", Color) = (1.12,1.08,1.0,1)
_Edge("Edge wear", Range(0,2)) = .6
_DirtTint("Colour in the cracks", Color) = (.32,.29,.25,1)
[Toggle(_MACRO)] _Macro("Break up tiling", Float) = 0
_MacroScale("Break up size", Float) = .18
[Toggle(_GROUND)] _Ground("Ground layer on flat parts", Float) = 0
_B("Ground colour", 2D) = "gray" {}
[Normal] _BN("Ground normal", 2D) = "bump" {}
_BM("Ground AO, roughness, height", 2D) = "gray" {}
_BScale("Ground tiles per metre", Float) = .4
_BTint("Ground tint", Color) = (1,1,1,1)
_BSlope("Ground slope", Vector) = (.62,.86,0,0)
[Toggle(_MOSS)] _MossOn("Moss", Float) = 1
_M("Moss colour", 2D) = "gray" {}
_MScale("Moss tiles per metre", Float) = .8
_MTint("Moss tint", Color) = (1,1,1,1)
_Moss("Moss amount", Range(0,1)) = .4
_MossUp("Moss likes tops", Range(0,2)) = 1
_Wet("Wetness", Range(0,1)) = 0
_WetY("Water line", Float) = -1000
[Toggle(ACADEMY_REST_WS)] _WorldGrain("Grain fixed to the world", Float) = 0
[Toggle(_CARVED)] _Carved("Carved pattern (UV0)", Float) = 0
[NoScaleOffset] _Carve("Carving: normal xy, depth, light mask", 2D) = "linearGrey" {}
_CarveStr("Carving strength", Range(0,3)) = 1
[HDR] _CarveGlow("Carving light", Color) = (0,0,0,0)
[HDR] _GlowColor("Magic colour", Color) = (3,1.9,.6,1)
_Glow("Magic amount", Range(0,1)) = 0
''','''
float4 _A_ST, _B_ST, _M_ST, _Carve_ST; half4 _ATint, _TintLo, _TintHi, _DirtTint, _BTint, _MTint, _CarveGlow, _GlowColor; float4 _BSlope;
float _AScale, _MacroScale, _BScale, _MScale, _WetY, _Shift; half _ANormal, _Rough, _Var, _Edge, _Moss, _MossUp, _Wet, _CarveStr, _Glow, _Macro, _Ground, _MossOn, _Carved, _WorldGrain;
''','''
TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM); TEXTURE2D(_B); TEXTURE2D(_BN); TEXTURE2D(_BM); TEXTURE2D(_M); TEXTURE2D(_Carve); ''',MOSS+GLOW+'''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, nO = normalize(i.normalOS); float3 p0 = p; p += i.color.a * _Shift * float3(23.1, 17.7, 29.3); ATri t = ATriSetup(p, nO, _AScale, 7);
            half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t).rgb; half str = _ANormal;
            #ifdef _MACRO
                ATri t2 = ATriSetup(p.xyz * .43 + 13.7, nO, _AScale, 7); half k = smoothstep(.32, .68, AFbm(p * _MacroScale)); half3 c2 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t2).rgb; half3 m2 = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t2).rgb;
                c = lerp(c, c2, k); m = lerp(m, m2, k); c *= lerp(.72, 1.22, AFbm(p * _MacroScale * .31 + 5));
            #endif
            float3 nR = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nO, str);
            #ifdef _MACRO
                nR = normalize(lerp(nR, ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t2, nO, str * 1.25), k));
            #endif
            half carve = 0, light = 0;
            #ifdef _CARVED
                half4 q = SAMPLE_TEXTURE2D(_Carve, sampler_TrilinearRepeatAniso4, i.uv); half2 xy = (q.rg * 2 - 1) * _CarveStr; carve = q.b; light = q.a;
            #endif
            c *= _ATint.rgb; c *= lerp(half3(1,1,1), lerp(_TintLo.rgb, _TintHi.rgb, i.color.a), _Var);
            half e = saturate(i.color.g * _Edge * (.45 + m.b)); c = lerp(c, c * 1.45 + .025, e); half rough = saturate(m.g * _Rough), ao = m.r * i.color.r;
            c *= lerp(_DirtTint.rgb, half3(1,1,1), smoothstep(.12, .78, i.color.r));
            float3 nW;
            #ifdef ACADEMY_REST_WS
                nW = nR;
            #else
                nW = TransformObjectToWorldNormal(nR);
            #endif
            #ifdef _CARVED
                { float3 T = normalize(i.tangentWS.xyz), Bt = cross(i.normalWS, T) * i.tangentWS.w; nW = normalize(nW + T * xy.x + Bt * xy.y); c *= lerp(1, .42, carve); ao *= lerp(1, .55, carve); }
            #endif
            #ifdef _GROUND
                half4 g = SAMPLE_TEXTURE2D(_B, sampler_TrilinearRepeatAniso4, p.xz * _BScale); half3 gm = SAMPLE_TEXTURE2D(_BM, sampler_TrilinearRepeatAniso4, p.xz * _BScale).rgb; half3 gn = UnpackNormalScale(SAMPLE_TEXTURE2D(_BN, sampler_TrilinearRepeatAniso4, p.xz * _BScale), 1);
                half gk = smoothstep(_BSlope.x, _BSlope.y, normalize(i.normalWS).y + (AFbm(p * .7) - .5) * .35 + (gm.b - m.b) * .25 + (i.color.b - .5) * .8);
                c = lerp(c, g.rgb * _BTint.rgb * lerp(.78, 1.15, AFbm(p * .23)), gk); rough = lerp(rough, gm.g, gk); ao = lerp(ao, gm.r * i.color.r, gk); nW = normalize(lerp(nW, normalize(float3(gn.x, gn.z, gn.y) + float3(i.normalWS.x, 0, i.normalWS.z)), gk));
            #endif
            #ifdef _MOSS
                half mk = AMossMask(p, normalize(lerp(nW, i.normalWS, .4)), i.color.b, m.b, _Moss) * (1 - carve * .75) * (1 - light * step(.01, _CarveGlow.a));
                half3 mc = ATriTex(TEXTURE2D_ARGS(_M, sampler_TrilinearRepeatAniso4), ATriSetup(p, nO, _MScale, 4)).rgb * _MTint.rgb; mc *= .65 + .7 * AFbm(p * 2.7);
                c = lerp(c, mc, mk); rough = lerp(rough, .92, mk); nW = normalize(lerp(nW, i.normalWS, mk * .35)); s.scatter = mc * mk * .35;
            #endif
            half wet = saturate(_Wet * (.35 + 1.3 * smoothstep(.35, .7, AFbm(p * .55 + 2.2))) + smoothstep(.35, 0, i.positionWS.y - _WetY)); 
            half pool = wet * saturate(1.4 - m.b * 1.2); c *= lerp(1, .52, wet * .9); rough = lerp(rough, lerp(rough * .55, .07, pool), wet); nW = normalize(lerp(nW, i.normalWS, pool * .55));
            s.albedo = c; s.metallic = 0; s.smoothness = 1 - rough; s.occlusion = ao; s.normalWS = nW; s.emission = light * _CarveGlow.rgb + (_Glow > .001 ? AGlowTerm(p, i.color.g) : half3(0,0,0));
        }
''',kw='shader_feature_local _MACRO\nshader_feature_local _GROUND\nshader_feature_local _MOSS\nshader_feature_local _CARVED\nshader_feature_local ACADEMY_REST_WS',motion=False)
# ------------------------------------------------------------------ scanned rocks, statues, props with their own UVs
shader('Scan','''
[MainTexture] _BaseMap("Colour", 2D) = "gray" {}
[Normal] _BumpMap("Normal", 2D) = "bump" {}
_ARM("AO, roughness, metal", 2D) = "white" {}
[MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
_Sat("Saturation", Range(0,1.5)) = 1
_ANormal("Normal strength", Range(0,3)) = 1
_Rough("Roughness scale", Range(0,2)) = 1
_Metal("Metal scale", Range(0,1)) = 1
[Toggle(_MOSS)] _MossOn("Moss", Float) = 0
_M("Moss colour", 2D) = "gray" {}
_MScale("Moss tiles per metre", Float) = .8
_MTint("Moss tint", Color) = (1,1,1,1)
_Moss("Moss amount", Range(0,1)) = .4
_MossUp("Moss likes tops", Range(0,2)) = 1
_Wet("Wetness", Range(0,1)) = 0
_WetY("Water line", Float) = -1000
[HDR] _Emit("Light", Color) = (0,0,0,0)
[HDR] _GlowColor("Magic colour", Color) = (3,1.9,.6,1)
_Glow("Magic amount", Range(0,1)) = 0
''','''
float4 _BaseMap_ST, _M_ST; half4 _BaseColor, _MTint, _Emit, _GlowColor; float _MScale, _WetY; half _Sat, _ANormal, _Rough, _Metal, _Moss, _MossUp, _Wet, _Glow, _MossOn;
''','''
TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); TEXTURE2D(_ARM); TEXTURE2D(_M);
''',MOSS+GLOW+'''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float2 uv = i.uv * _BaseMap_ST.xy + _BaseMap_ST.zw; half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, uv).rgb; half3 m = SAMPLE_TEXTURE2D(_ARM, sampler_TrilinearRepeatAniso4, uv).rgb; half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_TrilinearRepeatAniso4, uv), _ANormal);
            float3 T = i.tangentWS.xyz, B = cross(i.normalWS, T) * i.tangentWS.w; float3 nW = normalize(T * n.x + B * n.y + i.normalWS * n.z); float3 p = i.positionWS;
            c = lerp(dot(c, half3(.3,.59,.11)).xxx, c, _Sat) * _BaseColor.rgb; half rough = saturate(m.g * _Rough);
            #ifdef _MOSS
                half mk = AMossMask(p, nW, .5, dot(c, .33), _Moss); half3 mc = ATriTex(TEXTURE2D_ARGS(_M, sampler_TrilinearRepeatAniso4), ATriSetup(p, i.normalWS, _MScale, 4)).rgb * _MTint.rgb; mc *= .65 + .7 * AFbm(p * 2.7);
                c = lerp(c, mc, mk); rough = lerp(rough, .92, mk); m.b *= 1 - mk;
            #endif
            half wet = saturate(_Wet * (.35 + 1.3 * smoothstep(.35, .7, AFbm(p * .55 + 2.2))) + smoothstep(.35, 0, p.y - _WetY)); c *= lerp(1, .55, wet); rough = lerp(rough, rough * .35 + .04, wet);
            s.albedo = c; s.metallic = m.b * _Metal; s.smoothness = 1 - rough; s.occlusion = lerp(.42, 1, m.r); s.normalWS = nW; s.emission = _Emit.rgb * c + (_Glow > .001 ? AGlowTerm(i.rest.xyz, 0) : half3(0,0,0));
        }
''',defs='ACADEMY_REST_OS',kw='shader_feature_local _MOSS')
# ------------------------------------------------------------------ props modelled by hand: wood, leather, brass
shader('Prop','''
[MainTexture] _A("Colour", 2D) = "gray" {}
[Normal] _AN("Normal", 2D) = "bump" {}
_AM("AO, roughness, height", 2D) = "gray" {}
_AScale("Tiles per metre", Float) = 1
_Stretch("Grain direction stretch", Vector) = (1,1,1,0)
[Toggle] _Upright("Grain runs upwards", Float) = 0
_Sat("Own colour kept", Range(0,1)) = 1
_ATint("Tint", Color) = (1,1,1,1)
_ANormal("Normal strength", Range(0,3)) = 1
_Rough("Roughness scale", Range(0,2)) = 1
_Metal("Metal", Range(0,1)) = 0
_Edge("Edge wear", Range(0,2)) = .5
_EdgeTint("Worn colour", Color) = (.8,.7,.5,1)
_Var("Variation", Range(0,1)) = .3
[HDR] _Emit("Light", Color) = (0,0,0,0)
[HDR] _GlowColor("Magic colour", Color) = (3,1.9,.6,1)
_Glow("Magic amount", Range(0,1)) = 0
''','''
float4 _A_ST, _Stretch; half4 _ATint, _EdgeTint, _Emit, _GlowColor; float _AScale; half _ANormal, _Rough, _Metal, _Edge, _Var, _Glow, _Upright, _Sat;
''','''
TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM);
''',GLOW+'''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, nO = normalize(i.normalOS); bool up = _Upright > .5; float3 q = up ? p.yxz : p, nQ = up ? nO.yxz : nO; ATri t = ATriSetup(q * _Stretch.xyz, nQ, _AScale, 8); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb; c = lerp(dot(c, half3(.3, .59, .11)).xxx, c, _Sat) * _ATint.rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), t).rgb;
            float3 nT = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nQ, _ANormal); float3 nW = TransformObjectToWorldNormal(up ? nT.yxz : nT); c *= lerp(1, .7 + .6 * i.color.a, _Var);
            half e = saturate(i.color.g * _Edge * (.4 + AFbm(p * 9))); c = lerp(c, c * .5 + _EdgeTint.rgb * .5, e); half rough = saturate(m.g * _Rough - e * .12);
            s.albedo = c * lerp(.35, 1, i.color.r); s.metallic = _Metal; s.smoothness = 1 - rough; s.occlusion = m.r * i.color.r; s.normalWS = nW; s.emission = _Emit.rgb + (_Glow > .001 ? AGlowTerm(p, i.color.g) : half3(0,0,0));
        }
''')
# ------------------------------------------------------------------ people
LIGHTSKIN='''
        half3 ALight(Light l, InputData d, ASurf s)
        {
            half a = l.distanceAttenuation * l.shadowAttenuation, nl = dot(d.normalWS, l.direction); half3 r = 0;
            half w = saturate((nl + .45) / 1.45); r += s.albedo * s.scatter * max(0, w * w - saturate(nl)) * a * l.color;
            half f = 1 - saturate(dot(d.normalWS, d.viewDirectionWS)); r += s.fuzz * s.albedo * f * f * f * saturate(nl * .6 + .4) * a * l.color; r *= s.occlusion;
            half L = max(l.color.r, max(l.color.g, l.color.b)) * a * saturate(nl), over = max(0, L - .9) * .34; return (r - s.albedo * (1 - s.metallic) * saturate(nl) * a * l.color * over * lerp(.6, 1, saturate(s.scatter.r * 1.2))) / (1 + over);   // very strong light rolls off softly on people instead of burning out
        }
'''
shader('Character','''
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
''','''
float4 _BaseMap_ST; half4 _BaseColor, _Scatter, _DirtColor, _RimLight, _SkinTint; half _ANormal, _Smooth, _Fuzz, _Dirt, _RimPower, _Fill, _Weave; float _WeaveScale;
''','''
TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); TEXTURE2D(_Mask); TEXTURE2D(_WeaveC); TEXTURE2D(_WeaveN); half4 _AHeroA, _AHeroB, _AHeroF;
        // a film-maker's light on the people: a cool edge from one side, a warm one from the other, both from behind, and a little fill
        half3 AHero(half3 n, half3 v, half3 albedo)
        {
            half3 R = UNITY_MATRIX_V[0].xyz, U = UNITY_MATRIX_V[1].xyz; half e = 1 - saturate(dot(n, v)); half k = e * e * (.35 + .65 * e); half3 c = .10 + albedo * 1.5;
            return c * k * (_AHeroA.rgb * saturate(dot(n, normalize(-R * .85 + U * .55 - v * .35)) * 1.25) + _AHeroB.rgb * saturate(dot(n, normalize(R * .90 + U * .35 - v * .35)) * 1.25)) + albedo * _AHeroF.rgb * (saturate(dot(n, normalize(v + U * .7 + R * .35))) * .85 + .15);
        }
''',LIGHTSKIN.replace('ALight(Light','ALight(Light')+'''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_TrilinearRepeatAniso4, i.uv).rgb * _BaseColor.rgb; half4 m = SAMPLE_TEXTURE2D(_Mask, sampler_TrilinearRepeatAniso4, i.uv); half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_TrilinearRepeatAniso4, i.uv), _ANormal);
            float3 N = normalize(i.normalWS) * facing, T = i.tangentWS.xyz, B = cross(N, T) * i.tangentWS.w; half skin = m.b; c *= lerp(1, _SkinTint.rgb, skin); half cl = _Weave * (1 - skin) * (1 - m.r); if (cl > .01) { half3 wn = UnpackNormal(SAMPLE_TEXTURE2D(_WeaveN, sampler_TrilinearRepeatAniso4, i.uv * _WeaveScale)); half wc = dot(SAMPLE_TEXTURE2D(_WeaveC, sampler_TrilinearRepeatAniso4, i.uv * _WeaveScale).rgb, .333); n.xy += wn.xy * cl; c *= lerp(1, clamp(wc * 2.6, .45, 1.6), min(cl, 1) * .8); }
            half d = _Dirt * smoothstep(.38, .72, AFbm(i.rest.xyz * 7) + AFbm(i.rest.xyz * 23) * .4 - .1) * (1 - skin * .45); c = lerp(c, _DirtColor.rgb, d * .7);
            s.albedo = c; s.metallic = m.r * (1 - d); s.occlusion = m.g; s.smoothness = saturate(m.a * _Smooth) * (1 - d * .7); s.normalWS = normalize(T * n.x + B * n.y + N * n.z); s.scatter = _Scatter.rgb * skin; s.fuzz = _Fuzz * (1 - skin) * (1 - m.r);
            half3 V = GetWorldSpaceNormalizeViewDir(i.positionWS); half fr = pow(1 - saturate(dot(s.normalWS, V)), _RimPower); s.emission = _RimLight.rgb * SampleSH(normalize(s.normalWS + float3(0, .6, 0))) * fr * m.g * (.35 + s.albedo) + s.albedo * (1 - s.metallic) * SampleSH(V) * _Fill * (saturate(dot(s.normalWS, V)) * .8 + .2) * m.g + AHero(s.normalWS, V, s.albedo * (1 - s.metallic * .5)) * m.g;
        }
''',defs='ACADEMY_REST_OS ACADEMY_EXTRA ACADEMY_NEARLAMP=2.1',cull='Off',motion=True)
shader('Hair','''
[MainTexture] _BaseMap("Colour and shape", 2D) = "white" {}
[Normal] _BumpMap("Normal", 2D) = "bump" {}
[MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
_ANormal("Normal strength", Range(0,3)) = 1
_Spec("Shine", Range(0,2)) = .6
_Cut("Cut", Range(0,1)) = .4
_Fill("Soft light from the viewer's side", Range(0,3)) = 1.1
''','''
float4 _BaseMap_ST; half4 _BaseColor; half _ANormal, _Spec, _Cut, _Fill;
''','''
TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); float _AFrame; static float3 gT; static half gS; half4 _AHeroA, _AHeroB, _AHeroF;
        // a film-maker's light on the people: a cool edge from one side, a warm one from the other, both from behind, and a little fill
        half3 AHero(half3 n, half3 v, half3 albedo)
        {
            half3 R = UNITY_MATRIX_V[0].xyz, U = UNITY_MATRIX_V[1].xyz; half e = 1 - saturate(dot(n, v)); half k = e * e * (.35 + .65 * e); half3 c = .10 + albedo * 1.5;
            return c * k * (_AHeroA.rgb * saturate(dot(n, normalize(-R * .85 + U * .55 - v * .35)) * 1.25) + _AHeroB.rgb * saturate(dot(n, normalize(R * .90 + U * .35 - v * .35)) * 1.25)) + albedo * _AHeroF.rgb * (saturate(dot(n, normalize(v + U * .7 + R * .35))) * .85 + .15);
        }

''','''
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
''',defs='ACADEMY_EXTRA ACADEMY_ONLY_EXTRA ACADEMY_NEARLAMP=2.1',cull='Off',queue='AlphaTest',clip=True,motion=True,detailn=False,meta=False)
# ------------------------------------------------------------------ leaves and grass
shader('Foliage','''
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
''','''
float4 _BaseMap_ST; half4 _BaseColor; float _Stiff; half _ANormal, _Cut, _Through, _Wind, _Up, _Edge;
''','''
TEXTURE2D(_BaseMap); TEXTURE2D(_BumpMap); TEXTURE2D(_ARM); float _AFrame; float4 _AWind;
''','''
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
                float3 g = cross(ddx(i.positionWS), ddy(i.positionWS)); half e = abs(dot(g, GetWorldSpaceNormalizeViewDir(i.positionWS))) / max(length(g), 1e-9); a *= smoothstep(_Edge * .22, _Edge, e);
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
''',defs='ACADEMY_VERTEX ACADEMY_EXTRA',cull='Off',queue='AlphaTest',clip=True,detailn=False)
# ------------------------------------------------------------------ grass: real blades. colour r = height on the blade, g = its number, b = how dry, a = blade length; rest = where it grows
shader('Grass','''
[MainColor] _Root("Colour at the ground", Color) = (.05,.075,.02,1)
_Tip("Colour at the tip", Color) = (.30,.36,.10,1)
_Dry("Dry colour", Color) = (.62,.47,.18,1)
_Through("Light through blades", Range(0,3)) = 1.2
_Wind("Wind", Range(0,2)) = 1
_Far("Gone at this distance", Float) = 48
''','''
half4 _Root, _Tip, _Dry; float _Far; half _Through, _Wind;
''','''
float4 _AWind, _APlayer;
''','''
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
''',defs='ACADEMY_VERTEX ACADEMY_EXTRA',cull='Off',detailn=False,meta=False)
# ------------------------------------------------------------------ glowing minerals: light that seems to sit inside the stone
shader('Crystal','''
[MainColor] _BaseColor("Colour", Color) = (.10,.35,.45,1)
[HDR] _GlowA("Light inside", Color) = (.25,1.6,2.0,1)
[HDR] _GlowB("Light at the edges", Color) = (.5,1.5,1.7,1)
_Power("Brightness", Float) = 1
_Pulse("Slow breathing", Range(0,1)) = .15
''','''
half4 _BaseColor, _GlowA, _GlowB; float _Power; half _Pulse;
''',''' ''','''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS), N = normalize(i.normalWS); float3 R = TransformWorldToObjectDir(refract(-V, N, .70)); float3 p = i.rest.xyz; half a = 0;
            [unroll] for (int k = 1; k <= 5; k++) { float3 q = p + R * (k * .055) + i.color.a * 9; half n = ANoise(q * float3(11, 2.6, 11)); a += pow(saturate(1 - abs(n * 2 - 1) * 1.5), 5) * (1.05 - k * .16); half m = ANoise(q * float3(3.2, 1.3, 3.2) + 4); a += m * m * .16; }
            half fr = pow(1 - saturate(dot(N, V)), 2.6); half h = i.color.r; float2 e = abs(i.uv.xy * 2 - 1); half line_ = smoothstep(.86, .99, e.x) * .55; half br = 1 + _Pulse * sin(_Time.y * .8 + i.color.a * 20); half base = lerp(1.35, .28, sqrt(h));
            half frost = ANoise(p * 23) * ANoise(p * 7 + 3); s.albedo = _BaseColor.rgb * (.35 + frost); s.metallic = 0; s.smoothness = lerp(.93, .55, frost); s.occlusion = lerp(.55, 1, saturate(h * 4)); s.normalWS = N;
            s.emission = _Power * br * (_GlowA.rgb * (a * .55 + .10) * base + _GlowB.rgb * (fr * .55 + line_ * .5) * lerp(.9, .5, h));
        }
''',meta=True)
# ------------------------------------------------------------------ old coloured glass: the point's colour is the colour of its pane; it can fill with light from the middle outwards
shader('Glass','''
[HDR][MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
_Power("Brightness when lit", Float) = 6
_Dim("Brightness when dark", Range(0,1)) = .05
_Lit("How far the light has spread", Range(0,1)) = 1
_Mid("Middle of the window, radius", Vector) = (0,12,0,2.1)
''','''
half4 _BaseColor; float4 _Mid; float _Power; half _Dim, _Lit;
''',''' ''','''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz; half n = ANoise(p * float3(5, 5, 1)), m = ANoise(p * float3(19, 19, 1) + 7), b = smoothstep(.70, .95, ANoise(p * float3(47, 47, 1) + 3)); float r = distance(p.xy, _Mid.xy) / _Mid.w; half on = smoothstep(r * .85, r * .85 + .15, _Lit); half3 c = i.color.rgb * _BaseColor.rgb;
            float3 N = normalize(i.normalWS), T = normalize(cross(float3(0,1,0), N)); s.normalWS = normalize(N + T * (n - .5) * .22 + float3(0,1,0) * (m - .5) * .18); s.albedo = c * .10; s.metallic = 0; s.smoothness = .90; s.occlusion = 1;
            s.emission = c * lerp(_Dim, _Power, on) * (.45 + .75 * n + .30 * m) * (1 + b * .8) * (1 + .06 * sin(_Time.y * .9 + n * 9));
        }
''',meta=True)
# ------------------------------------------------------------------ creatures: hide, horn, wing skin and living stone. UV0 holds the direction the skin faced before it moved
shader('Beast','''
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
''','''
float4 _A_ST, _M_ST; half4 _ATint, _Belly, _Skin, _Through, _MTint, _GlowColor; float _AScale, _MScale; half _ANormal, _Rough, _Edge, _MossOn, _Moss, _MossUp, _Glow, _Fade, _ScalesOn, _ScaleBump; float _ScaleSize;
''','''
TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM); TEXTURE2D(_M);
''',MOSS+'''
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
''',defs='ACADEMY_EXTRA',cull='Off',kw='shader_feature_local _MOSS\nshader_feature_local _SCALES',motion=True)
shader('Eye','''
[HDR] _Iris("Iris", Color) = (2.6,1.2,.2,1)
[HDR] _Rim("Iris edge", Color) = (.7,.12,.02,1)
_White("Around the iris", Color) = (.05,.03,.02,1)
_Pupil("Pupil width", Range(0,1)) = .25
_Slit("Slit pupil", Range(0,1)) = 1
_Size("Iris size", Range(.2,1.5)) = .8
_Lid("Closed", Range(0,1)) = 0
_LidColor("Lid colour", Color) = (.09,.08,.07,1)
_Power("Brightness", Float) = 1
''','''
half4 _Iris, _Rim, _White, _LidColor; half _Pupil, _Slit, _Size, _Lid; float _Power;
''',''' ''','''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 d = normalize(i.rest.xyz); float a = acos(clamp(d.z, -1, 1)) / _Size; float2 q = normalize(d.xy + 1e-5) * a; float an = atan2(d.y, d.x); half ir = smoothstep(1.02, .94, a); half f1 = ANoise(float3(an * 9, a * 1.6, 2)) * .6 + ANoise(float3(an * 25, a * 2.4, 5)) * .4; half ring_ = smoothstep(.15, 1, a);
            float w = lerp(1, .32, _Slit); float pd = length(float2(q.x / max(_Pupil * w, .01), q.y / max(lerp(_Pupil, .80, _Slit), .01))); half pu = smoothstep(.86, 1.08, pd); half3 ic = lerp(_Iris.rgb, _Rim.rgb, ring_ * ring_) * (.35 + 1.25 * f1) * pu * lerp(1.3, 1, saturate(pd - 1));
            float lid = abs(d.y) - (1 - _Lid) * 1.02 + .10 * d.x * d.x; half ld = smoothstep(-.02, .01, lid); half3 em = ic * ir * _Power * (1 - ld);
            s.albedo = lerp(lerp(_White.rgb, half3(.01,.01,.01), ir), _LidColor.rgb * (.6 + .8 * AFbm(i.rest.xyz / max(length(i.rest.xyz), .001) * 6)), ld); s.metallic = 0; s.smoothness = lerp(.95, .3, ld); s.occlusion = 1; s.normalWS = normalize(i.normalWS); s.emission = em;
        }
''',defs='ACADEMY_REST_OS',motion=True)
import re
src=open(__file__,encoding='utf-8').read(); q=re.search(r"shader\('Stone',(.*?)\n# -{20,} scanned",src,re.S).group(1)
VERT='''
        void AVertexMod(inout AIn i)
        {
            float3 w = TransformObjectToWorld(i.positionOS.xyz), n = TransformObjectToWorldNormal(i.normalOS); float h = SAMPLE_TEXTURE2D_LOD(_AM, sampler_TrilinearRepeatAniso4, w.xz * _AScale + .37, 0).b; float big = AFbm(w * .6); w += n * ((h - .5) * _Disp + (big - .5) * _Disp * 1.4) * i.color.b; i.positionOS.xyz = TransformWorldToObject(w);
        }
'''
q=q.replace("_Glow("+'"Magic amount"',"_Disp("+'"Displacement in metres", Float) = .08\n_Glow("Magic amount"',1).replace('_Shift; half _ANormal','_Shift, _Disp; half _ANormal',1).replace("MOSS+GLOW+","VERT+MOSS+GLOW+",1)
q=q.rstrip()[:-1]+",defs='ACADEMY_VERTEX')"
exec("shader('StoneDeep',"+q)
print('shaders written',len(os.listdir(O)))

# ------------------------------------------------------------------ the wide land of the opening flight, and everything built far away: sunlight worked out beforehand, thick bright air in between
HAZE='''
        half3 ALight(Light l, InputData d, ASurf s) { half n = dot(d.normalWS, l.direction); half a = saturate(n), w = saturate((n + .45) / 1.45); return s.albedo * l.color * l.distanceAttenuation * l.shadowAttenuation * lerp(a, w, s.scatter.y * .45) * s.scatter.x; }
'''
shader('Sail','''
[MainTexture] _A("Cloth colour", 2D) = "gray" {}
[Normal] _AN("Cloth normal", 2D) = "bump" {}
_AScale("Tiles per metre", Float) = 2
_ATint("Tint", Color) = (1,1,1,1)
_ANormal("Normal strength", Range(0,3)) = .8
_Through("Light that comes through", Color) = (1,.75,.45,1)
''','''
float4 _A_ST; half4 _ATint, _Through; float _AScale; half _ANormal;
''','''
TEXTURE2D(_A); TEXTURE2D(_AN);''','''
        half3 ALight(Light l, InputData d, ASurf s) { half n = dot(d.normalWS, l.direction); return s.scatter * l.color * l.distanceAttenuation * (l.shadowAttenuation * .5 + .5) * saturate(-n * .85 + .15) * (.55 + .9 * pow(saturate(dot(-d.viewDirectionWS, l.direction)), 4)); }
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, nO = normalize(i.normalOS); ATri t = ATriSetup(p, nO, _AScale, 8); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb * _ATint.rgb; half seam = smoothstep(.030, .012, abs(frac(length(p.xz) * 1.45) - .5)); half stain = AFbm(p * 1.7);
            c *= (.72 + .5 * stain) * (1 - .30 * seam); s.albedo = c; s.smoothness = .22; s.occlusion = 1; s.normalWS = TransformObjectToWorldNormal(ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, nO, _ANormal)); s.scatter = c * _Through.rgb * (1 - .5 * seam);
        }
''',defs='ACADEMY_EXTRA',meta=False)
shader('Land','''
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
''','''
float4 _A_ST, _W_ST; half4 _ATint, _WTint, _Snow; float _AScale, _Zero; half _ANormal;
''','''
TEXTURE2D(_A); TEXTURE2D(_AN); TEXTURE2D(_AM); TEXTURE2D(_W);''',HAZE+'''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.positionWS, n = normalize(i.normalWS); float dist = distance(_WorldSpaceCameraPos, p); half far = saturate(dist / 700); ATri t = ATriSetup(p, n, _AScale, 5), u = ATriSetup(p, n, _AScale * .19, 5);
            half3 c1 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb, c2 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), u).rgb; half3 m = ATriTex(TEXTURE2D_ARGS(_AM, sampler_TrilinearRepeatAniso4), u).rgb; half g1 = c1.g * 1.8, g2 = c2.g * 1.8; half3 c = lerp(c1, c2, .35 + .5 * far); c = lerp(c, dot(c, half3(.3, .5, .2)).xxx, .25) * _ATint.rgb * lerp(1, g1 * g2 * g2, .85);
            float3 nu = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), u, n, _ANormal * 1.5), nt = ATriNormal(TEXTURE2D_ARGS(_AN, sampler_TrilinearRepeatAniso4), t, n, _ANormal * (1 - far * .75)); float3 nW = normalize(nu + nt - n);
            half n1 = ANoise(p * .047), n2 = ANoise(p * .17 + 3), n3 = ANoise(p * .55 + 9), run = ANoise(float3(p.x * .10, p.y * .012, p.z * .10)); half band = sin(p.y * .19 + p.x * .035 - p.z * .02 + n1 * 8); c *= (1 + .16 * band) * (.62 + .75 * run) * (.72 + .56 * n2); { ATri f = ATriSetup(p, n, _AScale * 4.7, 5); half g3 = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), f).g * 1.8; c *= lerp(1, g3 * g3, .55 * saturate(1 - dist / 420)); c *= lerp(half3(1.10, .98, .86), half3(.88, .98, 1.12), smoothstep(.35, .7, ANoise(p * .009 + 5))); }
            half keep = saturate(i.color.b * 5 - .25); half sn = i.color.b * 1.2 + keep * ((nW.y - n.y) * .9 + (n1 - .5) * .42 + (n2 - .5) * .14 + (c2.g - .5) * .3) - (1 - keep) * .3; half snow = smoothstep(.20, .34, sn + (c1.g - .5) * .35 + saturate(nW.y - .45) * .22 * keep); half clump = n2 * .5 + n3 * .5; half wood = smoothstep(.34, .60, i.color.a + (clump - .5) * .9 + (n1 - .5) * .5) * (1 - snow);
            half3 w = ATriTex(TEXTURE2D_ARGS(_W, sampler_TrilinearRepeatAniso4), t).rgb * _WTint.rgb * (.35 + 1.1 * clump); c = lerp(c, w, wood); c = lerp(c, _Snow.rgb * (.84 + .16 * g1), snow); nW = normalize(lerp(nW, n, snow * .6));
            s.albedo = c; s.normalWS = nW; s.occlusion = i.color.r * lerp(1, m.r, .8 * (1 - snow)) * (1 - wood * .45 * (1 - clump)); s.scatter = half3(i.color.g, snow, 0); s.smoothness = .1; float up = p.y - _Zero; s.emission = c * half3(.52, .56, .62) * (.30 + .70 * saturate(.5 - .5 * nW.y)) * exp(-max(up + 60, 0) / 130) * (.35 + .65 * i.color.r);   // sunlit clouds below throw light up the walls
        }
''',defs='ACADEMY_EXTRA ACADEMY_ONLY_EXTRA',meta=False)
shader('Far','''
[MainTexture] _A("Colour", 2D) = "gray" {}
_AScale("Tiles per metre", Float) = .12
_ATint("Tint", Color) = (1,1,1,1)
[HDR] _Lit("Light from inside", Color) = (0,0,0,0)
''','''
float4 _A_ST; half4 _ATint, _Lit; float _AScale;
''','''
TEXTURE2D(_A);''',HAZE+'''
        void ASurface(AVar i, float facing, inout ASurf s)
        {
            float3 p = i.rest.xyz, n = normalize(i.normalWS); ATri t = ATriSetup(i.positionWS, n, _AScale, 5); half3 c = ATriTex(TEXTURE2D_ARGS(_A, sampler_TrilinearRepeatAniso4), t).rgb * _ATint.rgb * (1 + (i.color.a - .5) * .25); s.albedo = c; s.emission = _Lit.rgb * (.6 + .8 * i.color.a); s.normalWS = n; s.occlusion = i.color.r; s.scatter = half3(1, 0, 0); s.smoothness = .1;
        }
''',defs='ACADEMY_EXTRA ACADEMY_ONLY_EXTRA',meta=False)
