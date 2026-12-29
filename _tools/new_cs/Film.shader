Shader "Hidden/Academy/Film"
{
    // Adds up the moments of one picture (0) and writes their mean with a little noise against bands in the sky (1).
    Properties { _MainTex("", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex; float4 _MainTex_TexelSize; float _K, _Turn;
        float4 Add(v2f_img i) : SV_Target { return float4(saturate(tex2D(_MainTex, i.uv).rgb) * _K, _K); }
        float4 Mean(v2f_img i) : SV_Target { float3 c = tex2D(_MainTex, i.uv).rgb; float2 p = i.pos.xy + 5.588238 * _Turn; float n = frac(52.9829189 * frac(dot(p, float2(.06711056, .00583715)))) - .5; return float4(GammaToLinearSpace(saturate(LinearToGammaSpace(c) + n / 255)), 1); }
        ENDCG
        Pass { Blend One One CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Add
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Mean
            ENDCG }
    }
}
