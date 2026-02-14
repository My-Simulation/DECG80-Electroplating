Shader "Custom/WaterShader"
{
    Properties
    {
        _Color("Water Color", Color) = (0, 0.5, 1, 1)
        _WaveSpeed("Wave Speed", Range(0, 5)) = 1
        _WaveStrength("Wave Strength", Range(0, 0.1)) = 0.05
        _Refraction("Refraction Strength", Range(0, 1)) = 0.1
        _FresnelPower("Fresnel Power", Range(0, 5)) = 2
        _DepthBlend("Depth Blend", Range(0, 1)) = 0.5
        _FresnelIntensity("Fresnel Intensity", Range(0, 5)) = 1.5
        _Transparency("Transparency", Range(0, 1)) = 0.5 // New Transparency property
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : NORMAL;
                float3 worldPos : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
            };

            float4 _Color;
            float _WaveSpeed, _WaveStrength, _Refraction, _FresnelPower, _DepthBlend, _FresnelIntensity, _Transparency;

            v2f vert (appdata_t v)
            {
                v2f o;
                float wave = sin(_Time.y * _WaveSpeed + v.vertex.x * 5) * _WaveStrength;
                v.vertex.y += wave;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            sampler2D _CameraDepthTexture;

            half4 frag(v2f i) : SV_Target
            {
                // Calculate camera distance
                float distanceFactor = distance(_WorldSpaceCameraPos, i.worldPos);
                distanceFactor = saturate(distanceFactor * 0.05); // Adjust sensitivity

                // Fresnel Effect - Now scales with distance
                float fresnel = pow(1.0 - dot(normalize(i.worldNormal), normalize(_WorldSpaceCameraPos - i.worldPos)), _FresnelPower);
                fresnel = saturate(fresnel * _FresnelIntensity * (1.0 + distanceFactor));

                // Depth Blend
                float sceneDepth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.screenPos)));
                float surfaceDepth = LinearEyeDepth(i.pos.z / i.pos.w);
                float depthDiff = saturate((sceneDepth - surfaceDepth) * _DepthBlend);

                // Final Color with Transparency
                half4 finalColor = lerp(_Color, _Color + fresnel * 0.8, depthDiff);
                finalColor.a *= (1.0 - _Transparency); // Control transparency

                return finalColor;
            }
            ENDCG
        }
    }
}