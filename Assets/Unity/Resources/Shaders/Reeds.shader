Shader "Shallow Water/Reeds"
{
    Properties
    {
        _Colour ("Stems and leaves gone to straw", Color) = (0.62, 0.52, 0.3, 1)
        _Worn ("Leaves still green", Color) = (0.4, 0.42, 0.18, 1)
        _Head ("Plumes and seed heads", Color) = (0.27, 0.17, 0.15, 1)
        _StillGreen ("Share still green", Range(0, 1)) = 0.3
        _Plant ("Plant: 0 reed, 1 reedmace, 2 sedge, 3 rush", Float) = 0
        _Translucency ("Light through the leaves", Float) = 0.5
        _Sway ("Sway at the top, in metres a metre", Float) = 0.09
        _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        LOD 200
        Cull Off

        CGPROGRAM
        #pragma surface surf Reeds vertex:vert alphatest:_Cutoff addshadow fullforwardshadows
        #pragma target 3.5
        #include "UnityPBSLighting.cginc"
        #include "Noise.cginc"
        #include "Wind.cginc"
        #include "MarginPlants.cginc"

        #define THIN_FROM_METRES 110.0
        #define THIN_BY_METRES 420.0
        #define FEWEST_KEPT 0.3
        #define EVERY_TUFT 1.1
        #define THINNING_BAND 0.1
        #define WIDEST_FAR_OFF 2.2
        #define FADE_FROM_METRES 800.0
        #define FARTHEST_METRES 1000.0
        #define UPWARD_SHARE 1.6
        #define TRANSLUCENCY_FOCUS 3.0
        #define SHADE_AT_THE_FOOT 0.5
        #define SHADED_SHARE 0.45
        #define OCCLUSION_AT_THE_FOOT 0.45

        fixed4 _Colour;
        fixed4 _Worn;
        fixed4 _Head;
        float _StillGreen;
        float _Plant;
        float _Translucency;
        float _Sway;

        struct Input
        {
            float2 place;
            float3 tuft;
        };

        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float4 tuft = v.texcoord1;
            float2 corner = v.texcoord.xy;
            float3 foot = v.vertex.xyz;
            float3 footInTheWorld = mul(unity_ObjectToWorld, float4(foot, 1)).xyz;
            float away = distance(footInTheWorld, _WorldSpaceCameraPos);
            float thinned = smoothstep(THIN_FROM_METRES, THIN_BY_METRES, away);
            float kept = lerp(EVERY_TUFT, FEWEST_KEPT, thinned);
            float grown = saturate((kept - tuft.w) / THINNING_BAND) * (1.0 - smoothstep(FADE_FROM_METRES, FARTHEST_METRES, away));
            float width = tuft.z * lerp(1.0, WIDEST_FAR_OFF, thinned);
            float height = tuft.x * grown;
            float3 level = float3(UNITY_MATRIX_V[0].x, 0, UNITY_MATRIX_V[0].z);
            float3 across = normalize(mul((float3x3)unity_WorldToObject, normalize(level + float3(1e-5, 0, 0))));
            float3 upward = normalize(mul((float3x3)unity_WorldToObject, float3(0, 1, 0)));
            float3 leaning = mul((float3x3)unity_WorldToObject, Gusted(footInTheWorld.xz, tuft.y)) * _Sway * height * corner.y;
            v.vertex.xyz = foot + across * (corner.x * width * 0.5) + upward * (corner.y * height) + leaning;
            float3 towardTheEye = normalize(ObjSpaceViewDir(float4(foot, 1)));
            v.normal = normalize(upward * UPWARD_SHARE + towardTheEye);
            o.place = float2(corner.x * tuft.z * 0.5, corner.y * tuft.x);
            o.tuft = tuft.xyz;
        }

        inline half4 LightingReeds (SurfaceOutputStandard s, half3 viewDir, UnityGI gi)
        {
            half4 lit = LightingStandard(s, viewDir, gi);
            half through = pow(saturate(dot(viewDir, -gi.light.dir)), TRANSLUCENCY_FOCUS);
            lit.rgb += s.Albedo * gi.light.color * through * _Translucency * s.Occlusion;
            return lit;
        }

        inline void LightingReeds_GI (SurfaceOutputStandard s, UnityGIInput data, inout UnityGI gi)
        {
            LightingStandard_GI(s, data, gi);
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float4 card = float4(IN.tuft, 0);
            PlantCover cover = MarginPlant(IN.place, card, _Plant);
            float isStillGreen = step(frac(cover.tone * 5.3), _StillGreen);
            float3 leaf = lerp(_Colour.rgb, _Worn.rgb, isStillGreen) * (0.78 + 0.44 * frac(cover.tone * 7.3));
            float upTheTuft = smoothstep(0.0, SHADED_SHARE, IN.place.y / card.x);
            o.Albedo = lerp(leaf, _Head.rgb, cover.head) * lerp(SHADE_AT_THE_FOOT, 1.0, upTheTuft);
            o.Occlusion = lerp(OCCLUSION_AT_THE_FOOT, 1.0, upTheTuft);
            o.Smoothness = 0.12;
            o.Alpha = cover.amount;
        }
        ENDCG
    }
    FallBack "Legacy Shaders/Transparent/Cutout/VertexLit"
}
