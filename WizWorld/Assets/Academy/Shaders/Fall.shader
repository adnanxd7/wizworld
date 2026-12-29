Shader "Academy/Fall"
{
    // falling water: a sheet with torn edges. uv.x across, uv.y metres below the lip (less than zero: the stream that leads to it), uv.z which of the two sheets, uv.w how much of it there is. The pattern runs down faster and is drawn out longer the deeper it has fallen
    Properties
    {
        _Flow("Flowing noise", 2D) = "gray" {}
        _White("Water in the light", Color) = (.92,.96,1,1)
        _Deep("Water in the shade", Color) = (.30,.42,.50,1)
        _Speed("Speed", Float) = 1
        _Share("How dense", Range(0,1)) = .9
        _Tall("Height of the fall", Float) = 34
        _Soft("Fade near surfaces", Float) = .5
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-20" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Fall" Tags { "LightMode" = "UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex FVert
            #pragma fragment Frag
            #include "Include/AFx.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _White, _Deep; float _Speed, _Share, _Tall, _Soft;
            CBUFFER_END
            TEXTURE2D(_Flow);
            half N(float2 u) { return SAMPLE_TEXTURE2D(_Flow, sampler_TrilinearRepeatAniso4, u).r; }
            half4 Frag(FVar i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, z = i.uv.z; float s = (y < 0 ? .727 + y * .91 : sqrt(max(y, 0) + .4) * 1.15) - _Time.y * _Speed * (1.5 + .35 * z); float sway = (N(float2(z * .37, s * .11)) - .5) * .22; float u = x + sway * saturate(y / 9);
                half a = N(float2(u * .55 + z * .31, s * .27)), b = N(float2(u * 1.35 + z * .17, s * .52 + .3)), c = N(float2(u * 3.1, s * 1.25 + .7)); half n = a * .5 + b * .32 + c * .22;
                half edge = smoothstep(0, .24, x + (b - .5) * .30) * smoothstep(1, .76, x + (a - .5) * .30); half tear = lerp(.34, .47, saturate(y / _Tall)) + z * .05; half al = saturate((n - tear) * 5.5 + .30) * edge * i.uv.w * _Share * lerp(1, .72, z);
                float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS); half back = pow(saturate(dot(-V, _MainLightPosition.xyz)), 3); half lit = saturate(dot(normalize(i.normalWS), _MainLightPosition.xyz) * .5 + .5); half sun = saturate(lit * 1.25 * smoothstep(.25, .75, n) + back * .5);
                half3 col = lerp(_Deep.rgb, _White.rgb, saturate((n - .30) * 2.6)) * (_MainLightColor.rgb * sun * .62 + half3(.20, .27, .36)); al *= FSoft(i, _Soft); clip(al - .004); return half4(col * GetPreExposureMultiplier(), al);
            }
            ENDHLSL
        }
    }
}
