#ifndef SHALLOW_WATER_MIRROR_INCLUDED
#define SHALLOW_WATER_MIRROR_INCLUDED

sampler2D _WaterMirror;
UNITY_DECLARE_DEPTH_TEXTURE(_WaterMirrorDepth);
float4x4 _WaterMirrorSight;
float _WaterMirrorLevel;
float _WaterMirrorShare;

#define MIRROR_REACHES_UP_METRES 0.05
#define FARTHEST_MIRRORED_METRES 80.0
#define NEAREST_EYE_METRES 0.01
#define THICKEST_HAZE 0.001

struct Mirrored
{
    float3 colour;
    float cover;
    float share;
};

float MirrorShare(float waterHeight)
{
    return _WaterMirrorShare * step(waterHeight, _WaterMirrorLevel + MIRROR_REACHES_UP_METRES);
}

float MirroredDepth(float2 place)
{
    float stored = SAMPLE_DEPTH_TEXTURE(_WaterMirrorDepth, place);
    float4 seen = mul(_WaterMirrorSight, float4(place, stored, 1.0));
    float depth = -seen.z / seen.w;
    return depth > 0.0 ? depth : FARTHEST_MIRRORED_METRES;
}

float2 MirrorPlace(float3 mirroredPoint)
{
    float4 onScreen = ComputeNonStereoScreenPos(mul(UNITY_MATRIX_VP, float4(mirroredPoint, 1.0)));
    return onScreen.xy / max(onScreen.w, NEAREST_EYE_METRES);
}

float ClearThrough(float depth)
{
#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
    UNITY_CALC_FOG_FACTOR_RAW(depth);
    return saturate(unityFogFactor);
#else
    return 1.0;
#endif
}

float4 HazedBeyond(float4 seen, float depth, float waterDepth)
{
    float clear = saturate(ClearThrough(max(depth, waterDepth)) / max(ClearThrough(waterDepth), THICKEST_HAZE));
    seen.rgb = lerp(unity_FogColor.rgb * seen.a, seen.rgb, clear);
    return seen;
}

Mirrored MirroredAt(float3 water, float4 stillPlace, float3 reflected, float eyeDistance)
{
    float waterDepth = max(stillPlace.w, NEAREST_EYE_METRES);
    float2 still = stillPlace.xy / waterDepth;
    float stillDepth = MirroredDepth(still);
    float beyond = clamp(stillDepth - waterDepth, 0.0, FARTHEST_MIRRORED_METRES) * eyeDistance / waterDepth;
    float3 mirroredRay = float3(reflected.x, -abs(reflected.y), reflected.z);
    float2 swayed = MirrorPlace(water + mirroredRay * beyond);
    float swayedDepth = MirroredDepth(swayed);
    float isBeyondTheWater = step(waterDepth, swayedDepth);
    float2 place = lerp(still, swayed, isBeyondTheWater);
    float depth = lerp(stillDepth, swayedDepth, isBeyondTheWater);
    float4 seen = HazedBeyond(tex2D(_WaterMirror, place), depth, waterDepth);
    Mirrored mirrored;
    mirrored.share = MirrorShare(water.y);
    mirrored.colour = seen.rgb;
    mirrored.cover = saturate(seen.a);
    return mirrored;
}

#endif
