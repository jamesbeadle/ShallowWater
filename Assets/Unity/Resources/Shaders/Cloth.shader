Shader "Shallow Water/Cloth"
{
    Properties
    {
        _Colour ("Colour", Color) = (0.5, 0.5, 0.5, 1)
        _Worn ("Worn colour", Color) = (0.4, 0.4, 0.4, 1)
        _Grain ("Grain colour", Color) = (0.3, 0.3, 0.3, 1)
        _PatchMetres ("Patch size in metres", Float) = 6
        _GrainMetres ("Grain size in metres", Float) = 0.15
        _GrainAmount ("Grain amount", Range(0, 1)) = 0.3
        _Smoothness ("Smoothness", Range(0, 1)) = 0.1
        _Metallic ("Metallic", Range(0, 1)) = 0
        _Aboard ("Moves with its object", Float) = 0
        _Relief ("Relief in metres", Float) = 0.004
        _Soot ("Soot", Range(0, 1)) = 0
        _SootColour ("Soot and coal dust", Color) = (0.05, 0.045, 0.04, 1)
        _ThreadMetres ("Rib or wale spacing in metres", Float) = 0.002
        _WeaveLean ("Lean of the ribs, 0 upright to 1 diagonal", Float) = 1
        _WeaveBand ("Ribs to a herringbone band, 0 for none", Float) = 0
        _WeaveAmount ("How strongly the weave shows", Range(0, 1)) = 0.3
        _WeaveRelief ("Rib depth in metres", Float) = 0.0004
        _Nap ("Nap catching the light at the edges", Range(0, 1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma multi_compile_instancing
        #pragma target 3.5
        #include "Noise.cginc"
        #include "Relief.cginc"

        fixed4 _Colour;
        fixed4 _Worn;
        fixed4 _Grain;
        float _PatchMetres;
        float _GrainMetres;
        float _GrainAmount;
        float _Smoothness;
        float _Metallic;
        float _Aboard;
        float _Relief;
        float _Soot;
        fixed4 _SootColour;
        float _ThreadMetres;
        float _WeaveLean;
        float _WeaveBand;
        float _WeaveAmount;
        float _WeaveRelief;
        float _Nap;

        #define FULL_TURN 6.2831853
        #define NAP_FALLOFF 3.0

        float Ribs(float2 threads)
        {
            float band = floor(threads.x / max(_WeaveBand, 1.0));
            float isLeaningBack = step(0.5, _WeaveBand) * fmod(abs(band), 2.0);
            float lean = _WeaveLean * (1.0 - 2.0 * isLeaningBack);
            return 0.5 + 0.5 * sin(FULL_TURN * (threads.x + threads.y * lean));
        }

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
            float3 viewDir;
            INTERNAL_DATA
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float3 aboardPosition = mul(unity_WorldToObject, float4(IN.worldPos, 1.0)).xyz;
            float3 vertexNormal = VERTEX_NORMAL(IN);
            float3 aboardNormal = mul((float3x3)unity_WorldToObject, vertexNormal);
            float3 position = lerp(IN.worldPos, aboardPosition, _Aboard);
            float3 normal = lerp(vertexNormal, aboardNormal, _Aboard);
            float2 place = FacePlace(position, normal);
            float patches = Fbm(place / _PatchMetres);
            float3 colour = lerp(_Colour.rgb, _Worn.rgb, smoothstep(0.3, 0.75, patches));
            float2 grainPlace = place / _GrainMetres;
            float grain = lerp(0.5, ValueNoise(grainPlace), PatternDetail(grainPlace));
            float2 finePlace = grainPlace * 3.7;
            float fine = lerp(0.5, ValueNoise(finePlace), PatternDetail(finePlace));
            colour = lerp(colour, _Grain.rgb, _GrainAmount * (grain * 0.7 + fine * 0.3));
            float2 threads = place / _ThreadMetres;
            float weaveDetail = PatternDetail(threads);
            float ribs = lerp(0.5, Ribs(threads), weaveDetail);
            colour = lerp(colour, _Grain.rgb, _WeaveAmount * (1.0 - ribs));
            float soot = saturate(_Soot * (0.5 + Fbm(place * 1.3 + 7.7)));
            float3 sooted = lerp(colour, _SootColour.rgb, soot);
            o.Smoothness = _Smoothness * lerp(0.6, 1.3, patches);
            o.Metallic = _Metallic;
            float relief = ((patches - 0.5) * 0.4 + (grain - 0.5) + (fine - 0.5) * 0.5) * _Relief + (ribs - 0.5) * _WeaveRelief;
            o.Normal = WORLD_TO_TANGENT(IN, Raised(IN.worldPos, vertexNormal, relief));
            float facing = saturate(dot(normalize(IN.viewDir), o.Normal));
            float nap = _Nap * pow(1.0 - facing, NAP_FALLOFF);
            o.Albedo = sooted * (1.0 + nap);
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
