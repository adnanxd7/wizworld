Shader "Hidden/Academy/AirLight"
{
    // Volumetric fog and light, laid over the finished picture. Pass 0 walks along each ray, 1 and 2 smooth without crossing edges, 3 brings it to full size.
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" } ZWrite Off ZTest Always Cull Off
        HLSLINCLUDE
        #pragma target 4.5
        #include "Include/ATypes.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        float4 _AFog;                  // thickness, height of the ground, how fast it thins upwards, how far it is worked out
        float4 _AFogSun, _AFogSky;     // rgb = light of the sun and of the sky in the air; a = how much of it shines forward; a = how patchy
        float4 _AFogSea;               // x = height of the sea, which is not in the depth picture
        float4 _AShaftA[6], _AShaftB[6], _AShaftC[6]; float _AShafts;      // beams indoors: start and radius; direction and length; colour and radius at the end
        float4 _ASmall; float _AFrame, _AirSteps; float4 _AWind;
        float Eye(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }
        half4 Smooth(float2 uv, float2 dir)
        {
            float z = Eye(uv); half4 s = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0) * .28; float w = .28; static const float K[3] = { .22, .12, .05 };
            [unroll] for (int k = 1; k <= 3; k++) [unroll] for (int q = -1; q <= 1; q += 2) { float2 p = uv + dir * (k * q); float e = K[k - 1] * exp(-abs(Eye(p) - z) * 6 / (z + .5)); s += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, p, 0) * e; w += e; } return s / w;
        }
        ENDHLSL
        Pass
        {
            Name "Air light"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord; float raw = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                raw = lerp(UNITY_NEAR_CLIP_VALUE, 1, raw);
                #endif
                float3 a = _WorldSpaceCameraPos, d = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP) - a; float L = length(d); d /= max(L, 1e-4); if (d.y < -1e-4) { float s = (_AFogSea.x - a.y) / d.y; if (s > 0) L = min(L, s); } L = min(L, _AFog.w);
                float n = InterleavedGradientNoise(i.positionCS.xy, (int)_AFrame & 63); half3 l = _MainLightPosition.xyz; half c = dot(d, l), g = _AFogSun.a; half ph = lerp(.35, (1 - g * g) / pow(max(1 + g * g - 2 * g * c, 1e-3), 1.5) * .5, .8); half3 sun = _MainLightColor.rgb * _AFogSun.rgb * ph, sum = 0; half T = 1; float t0 = 0; int N = max((int)_AirSteps, 6);
                [loop] for (int k = 0; k < N; k++)
                {
                    float u = (k + 1.0) / N, t1 = L * u * sqrt(u), dt = t1 - t0; float3 p = a + d * lerp(t0, t1, n); t0 = t1; float rho = _AFog.x * exp(-clamp((p.y - _AFog.y) * _AFog.z, -1, 12)); rho *= lerp(1, 2 * ANoise(p * .13 + float3(_AWind.x, -.12, _AWind.y) * _Time.y * .35), _AFogSky.a); half3 s = _AFogSky.rgb; half sh = 1;
                    #if defined(_MAIN_LIGHT_SHADOWS_CASCADE) || defined(_MAIN_LIGHT_SHADOWS)
                    sh = lerp(SampleMainLightRealtimeShadow(TransformWorldToShadowCoord(p, false), false), 1, GetMainLightShadowFade(p));
                    #endif
                    s += sun * sh;
                    // a beam fades in over the first metres, or standing in one would turn the whole picture white
                    [loop] for (int j = 0; j < (int)_AShafts; j++) { float3 q = p - _AShaftA[j].xyz; float h = dot(q, _AShaftB[j].xyz), v = h / _AShaftB[j].w; if (v > 0 && v < 1) { float3 o = (q - _AShaftB[j].xyz * h) / lerp(_AShaftA[j].w, _AShaftC[j].a, v); float r = length(o); if (r < 1) s += _AShaftC[j].rgb * (smoothstep(.3, 3.5, t0) * smoothstep(1, .55, r) * smoothstep(.22, .66, ANoise(o * 2.6 + j * 7.3)) * 1.7 * smoothstep(0, .06, v) * (1 - v) * (1 - v * .4)); } }
                    half e = exp(-rho * dt); sum += s * (T * (1 - e)); T *= e;
                }
                return half4(min(sum, 40) * GetPreExposureMultiplier(), T);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Smooth across"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings i) : SV_Target { return Smooth(i.texcoord, float2(_ASmall.x, 0)); }
            ENDHLSL
        }
        Pass
        {
            Name "Smooth down"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings i) : SV_Target { return Smooth(i.texcoord, float2(0, _ASmall.y)); }
            ENDHLSL
        }
        Pass
        {
            Name "Over the picture" Blend One SrcAlpha, Zero One
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord, q = uv * _ASmall.zw - .5, b = floor(q), f = q - b; float z = Eye(uv); half4 s = 0; float w = 0;
                [unroll] for (int k = 0; k < 4; k++) { float2 o = float2(k & 1, k >> 1), p = (b + o + .5) * _ASmall.xy; float2 l = lerp(1 - f, f, o); float e = (l.x * l.y + .02) / (.02 + abs(Eye(p) - z) / (z + .1)); s += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, p, 0) * e; w += e; } return s / w;
            }
            ENDHLSL
        }
    }
}
