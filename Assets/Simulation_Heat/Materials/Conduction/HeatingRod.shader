Shader "Custom/HeatRodShader"
{
    Properties
    {
        _BaseTexture ("Base Texture", 2D) = "white" {} // Cold part texture
        _BaseColor ("Base Color", Color) = (0, 0, 0, 1) // Black when cold
        _HeatColor ("Heat Color", Color) = (1, 0, 0, 1) // Red when hot
        _HeatProgress ("Heat Progress", Range(0,1)) = 1 // 0 = Cold, 1 = Fully Hot
        _HeatDirection ("Heat Direction", Vector) = (1, 0, 0, 0) // Default: Left to Right
        _MetallicMap ("Metallic Map", 2D) = "white" {} // Controls metallic parts
        _MetallicValue ("Metallic", Range(0,1)) = 0.5
        _Smoothness ("Smoothness", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalRenderPipeline" "Queue" = "Geometry" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct appdata_t
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 worldNormal : TEXCOORD2;
            };

            TEXTURE2D(_BaseTexture);
            SAMPLER(sampler_BaseTexture);
            TEXTURE2D(_MetallicMap);
            SAMPLER(sampler_MetallicMap);

            float4 _BaseColor;
            float4 _HeatColor;
            float _HeatProgress;
            float4 _HeatDirection;
            float _MetallicValue;
            float _Smoothness;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.position = TransformObjectToHClip(v.position.xyz);
                o.uv = v.uv;
                o.worldPos = TransformObjectToWorld(v.position.xyz);
                o.worldNormal = TransformObjectToWorldNormal(v.normal);
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                // Sample base texture
                float4 baseTexColor = SAMPLE_TEXTURE2D(_BaseTexture, sampler_BaseTexture, i.uv);

                // Sample metallic map
                float metallicFromMap = SAMPLE_TEXTURE2D(_MetallicMap, sampler_MetallicMap, i.uv).r;
                float finalMetallic = metallicFromMap * _MetallicValue;

                // Calculate heat spread
                float heatFactor = dot(i.uv, _HeatDirection.xy);

                // Fix: Ensure full black at _HeatProgress = 0 and full red at _HeatProgress = 1
                heatFactor = smoothstep(_HeatProgress * 0.9, _HeatProgress, heatFactor);

                // Blend between black (cold) and red (hot)
                half4 finalColor = lerp(_BaseColor, _HeatColor, heatFactor);

                // Apply PBR shading
                half3 normalWS = normalize(i.worldNormal);
                half3 viewDirWS = normalize(_WorldSpaceCameraPos - i.worldPos);
                half3 lightDir = normalize(_MainLightPosition.xyz);
                half3 halfVector = normalize(lightDir + viewDirWS);

                half NdotL = max(dot(normalWS, lightDir), 0.0);
                half NdotH = max(dot(normalWS, halfVector), 0.0);
                half specular = pow(NdotH, _Smoothness * 100.0) * finalMetallic;

                half3 diffuse = finalColor.rgb * NdotL;
                half3 specularHighlight = specular * _MainLightColor.rgb;

                return half4(diffuse + specularHighlight, finalColor.a);
            }
            ENDHLSL
        }
    }
}