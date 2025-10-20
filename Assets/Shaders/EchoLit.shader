Shader "Echo/EchoLit"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.0, 0.0, 0.0, 1)
        _EchoColor ("Echo Color", Color) = (1.0, 1.0, 1.0, 1)
        _EchoBoost ("Echo Boost", Range(0,5)) = 1.5
        _FresnelPower ("Fresnel Power", Range(0.1,8)) = 3
        _FresnelStrength ("Fresnel Strength", Range(0,2)) = 0.8
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _EchoColor;
                float _EchoBoost;
                float _FresnelPower;
                float _FresnelStrength;
            CBUFFER_END

            // Données globales poussées par EchoWaveManager
            int     _Echo_WaveCount;
            float4  _Echo_WavePos[64];    // xyz position, w startTime
            float4  _Echo_WaveData1[64];  // x speed, y width, z duration, w intensity

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 posWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionHCS = TransformWorldToHClip(posWS);
                o.positionWS = posWS;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            float waveMask(float3 worldPos)
            {
                float t = _Time.y;
                float accum = 0.0;

                [loop]
                for (int i = 0; i < _Echo_WaveCount; i++)
                {
                    float3 src = _Echo_WavePos[i].xyz;
                    float  t0  = _Echo_WavePos[i].w;

                    float  speed = _Echo_WaveData1[i].x;
                    float  width = _Echo_WaveData1[i].y;
                    float  dur   = _Echo_WaveData1[i].z;
                    float  inten = _Echo_WaveData1[i].w;

                    float age = t - t0;
                    if (age < 0 || age > dur) continue;

                    float radius = age * speed;
                    float d = distance(worldPos, src);

                    float edge = 1.0 - smoothstep(width * 0.9, width, abs(d - radius));
                    float timeFade = saturate(1.0 - (age / dur));
                    accum += edge * timeFade * inten;
                }

                return saturate(accum);
            }


            half4 frag (Varyings i) : SV_Target
            {
                float3 N = normalize(i.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos.xyz - i.positionWS);
                float NdotV = saturate(dot(N, V));
                float fresnel = pow(1.0 - NdotV, _FresnelPower) * _FresnelStrength;

                float m = waveMask(i.positionWS); // 0..1+
                float echo = saturate(m * _EchoBoost);

                float3 baseCol = _BaseColor.rgb;
                float3 echoCol = _EchoColor.rgb * (echo + fresnel * echo * 0.5);

                // Éclairage direct simple (lambert) pour lisibilité
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(N, mainLight.direction));
                float3 lit = baseCol * 0.01;

                float3 finalCol = lit + echoCol;
                return half4(finalCol, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
