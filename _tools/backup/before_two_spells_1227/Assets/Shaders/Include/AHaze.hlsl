#ifndef ACADEMY_HAZE_INCLUDED
#define ACADEMY_HAZE_INCLUDED
// the bright air of the high valleys: thicker below, golden towards the sun. rgb = light that is added, a = what still comes through
float4 _AAir;              // browsers only: rgb = colour of the air, a = how thick it is
float4 _AStage;            // xyz = where the flight's own zero point is, w = how thick the air is
half3 AHazeColour(float3 v)
{
    float3 l = _MainLightPosition.xyz; half m = saturate(dot(v, l)); half side = saturate(dot(normalize(v.xz + 1e-4), normalize(l.xz + 1e-4)) * .5 + .5); return lerp(half3(.34, .45, .70), half3(1.0, .76, .60), side * side * .9) + half3(1.15, .70, .36) * (pow(m, 5) * .55 + pow(m, 40) * .6);
}
half4 AHaze(float3 p)
{
    float3 v = p - _WorldSpaceCameraPos; float L = length(v); v /= max(L, .001); const float H = 150; float y0 = _WorldSpaceCameraPos.y - _AStage.y + 260, dy = v.y * L / H; float a = exp(-max(y0, -100) / H), k = abs(dy) > .001 ? a * (1 - exp(-clamp(dy, -8, 8))) / clamp(dy, -8, 8) : a; float od = max(L - 25, 0) * _AStage.w * (.00017 + .00092 * k); half T = exp(-od); return half4(AHazeColour(v) * (1 - T), T);
}
#endif
