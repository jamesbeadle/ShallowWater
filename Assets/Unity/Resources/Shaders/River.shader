Shader "Shallow Water/River"
{
    Properties
    {
        _Deep ("Deep water", Color) = (0.1, 0.1, 0.085, 1)
        _Shallow ("Silted water by the banks", Color) = (0.27, 0.24, 0.18, 1)
        _BankReflection ("Banks seen in the water", Color) = (0.09, 0.12, 0.06, 1)
        _Leaves ("Fallen leaves", Color) = (0.62, 0.36, 0.12, 1)
        _Scum ("Scum carried on the water", Color) = (0.56, 0.53, 0.44, 1)
        _HalfWidth ("Half width in metres", Float) = 10
        _Flow ("Flow in metres a second", Float) = 0.35
        _Ripple ("Ripple strength", Float) = 1
        _LeafAmount ("Fallen leaf amount", Range(0, 0.5)) = 0.05
        _ScumAmount ("Scum amount", Range(0, 0.5)) = 0.05
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry-20" }
        LOD 200

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #pragma multi_compile_fog
            #pragma target 3.5
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            #include "Sky.cginc"
            #include "Ripples.cginc"

            #define WATER_REFLECTANCE 0.02
            #define GLINT_SHARPNESS 700.0
            #define GLINT_STRENGTH 5.0
            #define FLECKS_PER_METRE 2.2
            #define FLECK_SIZE 0.13
            #define STREAK_LENGTH_METRES 9.0
            #define STREAK_WIDTH_METRES 0.8
            #define SLOWER_BY_THE_BANK 0.55

            fixed4 _Deep;
            fixed4 _Shallow;
            fixed4 _BankReflection;
            fixed4 _Leaves;
            fixed4 _Scum;
            float _HalfWidth;
            float _Flow;
            float _Ripple;
            float _LeafAmount;
            float _ScumAmount;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 surfacePlace : TEXCOORD1;
                SHADOW_COORDS(2)
                UNITY_FOG_COORDS(3)
            };

            v2f vert (appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.surfacePlace = v.texcoord.xy;
                TRANSFER_SHADOW(o)
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float2 UpstreamOnTheGround(float along, float2 ground)
            {
                float2 acrossTheScreen = ddx(ground);
                float2 downTheScreen = ddy(ground);
                float2 change = float2(ddx(along), ddy(along));
                float turned = acrossTheScreen.x * downTheScreen.y - acrossTheScreen.y * downTheScreen.x;
                float2 gradient = float2(downTheScreen.y * change.x - acrossTheScreen.y * change.y, acrossTheScreen.x * change.y - downTheScreen.x * change.x);
                return normalize(gradient * sign(turned) + float2(1e-6, 0.0));
            }

            float3 Reflection(float3 reflected, float nearTheBank)
            {
                float3 upward = float3(reflected.x, abs(reflected.y), reflected.z);
                return lerp(SkyColour(upward), _BankReflection.rgb, nearTheBank);
            }

            float3 Flecks(float3 colour, float3 light, float2 afloat, float nearTheBank)
            {
                float2 fleckPlace = afloat * FLECKS_PER_METRE;
                float3 cells = Cells(fleckPlace);
                float isAFleck = step(cells.z, FLECK_SIZE) * PatternDetail(fleckPlace);
                float isALeaf = isAFleck * step(cells.y, _LeafAmount * lerp(0.5, 2.0, nearTheBank));
                float isScum = isAFleck * step(1.0 - _ScumAmount, cells.y);
                float3 leaf = lerp(_Leaves.rgb, _Deep.rgb * 2.5, frac(cells.y * 37.0) * 0.6) * light;
                colour = lerp(colour, leaf, isALeaf);
                return lerp(colour, _Scum.rgb * light, isScum * 0.8);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 toTheEye = _WorldSpaceCameraPos - i.worldPos;
                float eyeDistance = length(toTheEye);
                float3 view = toTheEye / eyeDistance;
                float calm = saturate(eyeDistance / RIPPLES_FADE_METRES);
                float fromTheMiddle = abs(i.surfacePlace.y);
                float nearTheBank = smoothstep(0.45, 1.0, fromTheMiddle);
                float2 upstream = UpstreamOnTheGround(i.surfacePlace.x, i.worldPos.xz);
                float2 acrossTheFlow = float2(upstream.y, -upstream.x);
                float carried = _Time.y * _Flow;
                float2 afloat = float2(i.surfacePlace.x + carried, i.surfacePlace.y * _HalfWidth);
                float2 slowWater = float2(i.surfacePlace.x + carried * SLOWER_BY_THE_BANK, i.surfacePlace.y * _HalfWidth);
                float2 ripple = RippleSlope(afloat, _Time.y) * _Ripple * (1.0 - calm * 0.85);
                float streak = ValueNoise(float2(afloat.x / STREAK_LENGTH_METRES, afloat.y / STREAK_WIDTH_METRES));
                ripple *= lerp(0.55, 1.35, streak);
                float2 slope = upstream * ripple.x + acrossTheFlow * ripple.y;
                float3 normal = normalize(float3(-slope.x, 1.0, -slope.y));
                float3 sun = _WorldSpaceLightPos0.xyz;
                float shadow = SHADOW_ATTENUATION(i);
                float3 light = ShadeSH9(float4(normal, 1.0)) + _LightColor0.rgb * saturate(dot(normal, sun)) * shadow;
                float3 body = lerp(_Deep.rgb, _Shallow.rgb, nearTheBank * 0.75) * light;
                float facing = saturate(dot(normal, view));
                float fresnel = WATER_REFLECTANCE + (1.0 - WATER_REFLECTANCE) * pow(1.0 - facing, 5.0);
                float3 reflected = reflect(-view, normal);
                float3 colour = lerp(body, Reflection(reflected, nearTheBank * 0.8), fresnel);
                float glint = pow(saturate(dot(reflected, sun)), GLINT_SHARPNESS) * GLINT_STRENGTH;
                colour += _LightColor0.rgb * glint * shadow;
                colour = Flecks(colour, light, lerp(afloat, slowWater, step(0.7, fromTheMiddle)), nearTheBank);
                UNITY_APPLY_FOG(i.fogCoord, colour);
                return fixed4(colour, 1.0);
            }
            ENDCG
        }
    }
    FallBack "Legacy Shaders/VertexLit"
}
