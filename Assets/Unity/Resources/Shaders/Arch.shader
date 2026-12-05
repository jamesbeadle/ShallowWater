Shader "Shallow Water/Arch"
{
    Properties
    {
        _Colour ("Brick colour", Color) = (0.6, 0.31, 0.21, 1)
        _Variation ("Second brick colour", Color) = (0.43, 0.22, 0.16, 1)
        _Mortar ("Lime mortar", Color) = (0.6, 0.56, 0.49, 1)
        _Soot ("Soot", Color) = (0.12, 0.11, 0.1, 1)
        _Damp ("Green of the damp", Color) = (0.2, 0.25, 0.13, 1)
        _Lime ("Lime run out of the joints", Color) = (0.78, 0.76, 0.7, 1)
        _IsSoffit ("Under the arch, not its face", Float) = 0
        _ArcLength ("Length of the arch from springing to springing, in metres", Float) = 7
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.5
        #include "Noise.cginc"
        #include "Relief.cginc"
        #include "Bond.cginc"

        #define DAMP_REACHES_UP_THE_ARCH 1.6
        #define SOOT_BAND_HALF_WIDTH 1.2

        fixed4 _Colour;
        fixed4 _Variation;
        fixed4 _Mortar;
        fixed4 _Soot;
        fixed4 _Damp;
        fixed4 _Lime;
        float _IsSoffit;
        float _ArcLength;

        struct Input
        {
            float3 worldPos;
            float2 surfacePlace;
            float3 worldNormal;
            INTERNAL_DATA
        };

        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.surfacePlace = v.texcoord.xy;
        }

        Laid RingOfHeaders(float2 ring)
        {
            float course = floor(ring.y / HEADER);
            float shifted = ring.x / COURSE + frac(course * 0.5);
            Laid laid;
            laid.isHeader = 1.0;
            laid.isJoint = (frac(shifted) * COURSE < JOINT || frac(ring.y / HEADER) * HEADER < JOINT) ? 1.0 : 0.0;
            laid.id = Hash21(float2(floor(shifted), course + 11.0));
            laid.place = float2(shifted, ring.y / HEADER);
            return laid;
        }

        float3 Aged(float3 colour, float2 place, float alongTheArc)
        {
            float fromTheSpringing = min(alongTheArc, _ArcLength - alongTheArc);
            float damp = (1.0 - smoothstep(0.0, DAMP_REACHES_UP_THE_ARCH, fromTheSpringing)) * (0.5 + 0.5 * Fbm(place * 0.8));
            float fromTheCrown = abs(alongTheArc - _ArcLength * 0.5);
            float smoked = (1.0 - smoothstep(0.0, SOOT_BAND_HALF_WIDTH, fromTheCrown)) * (0.45 + 0.4 * Fbm(place * 0.5 + 3.7));
            float runs = smoothstep(0.72, 0.9, ValueNoise(float2(place.x * 2.2, place.y * 0.35))) * _IsSoffit;
            colour = lerp(colour, _Damp.rgb, damp * 0.55);
            colour = lerp(colour, _Lime.rgb, runs * 0.35);
            return lerp(colour, _Soot.rgb, smoked * lerp(0.25, 0.7, _IsSoffit));
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 place = IN.surfacePlace;
            bool isSoffit = _IsSoffit > 0.5;
            Laid laid;
            if (isSoffit) laid = Stretchers(place);
            else laid = RingOfHeaders(place);
            float alongTheArc = isSoffit ? place.y : place.x;
            float detail = PatternDetail(laid.place);
            float3 brick = lerp(_Colour.rgb, _Variation.rgb, laid.id) * (0.86 + 0.26 * ValueNoise(laid.place * float2(3.0, 1.5)));
            float3 face = laid.isJoint > 0.5 ? _Mortar.rgb : brick;
            float3 average = lerp(lerp(_Colour.rgb, _Variation.rgb, 0.5), _Mortar.rgb, 0.2);
            o.Albedo = Aged(lerp(average, face, detail), place, alongTheArc);
            o.Smoothness = laid.isJoint > 0.5 ? 0.05 : lerp(0.14, 0.3, _IsSoffit);
            float relief = ((laid.isJoint > 0.5 ? -0.007 : 0.0) + ValueNoise(laid.place * 4.0) * 0.002) * detail;
            o.Normal = WORLD_TO_TANGENT(IN, Raised(IN.worldPos, VERTEX_NORMAL(IN), relief));
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
