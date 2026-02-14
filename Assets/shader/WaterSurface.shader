Shader "Custom/WaterSurface"
{
    Properties
    {
        _Color ("Water Color", Color) = (0.1, 0.4, 0.8, 0.7)
        _DeepColor ("Deep Color", Color) = (0.0, 0.2, 0.5, 0.9)
        _Glossiness ("Smoothness", Range(0,1)) = 0.95
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _WaveSpeed ("Wave Speed", Range(0, 5)) = 1.0
        _WaveScale ("Wave Scale", Range(0, 2)) = 0.5
        _WaveHeight ("Wave Height", Range(0, 0.5)) = 0.1
        _FresnelPower ("Fresnel Power", Range(1, 10)) = 3.0
        _Transparency ("Transparency", Range(0, 1)) = 0.7
        _RippleSpeed ("Ripple Speed", Range(0, 5)) = 2.0
        _RippleScale ("Ripple Scale", Range(0, 10)) = 5.0
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }
        
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "WaterSurfacePass"
            Tags { "LightMode" = "UniversalForward" }
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float3 viewDirWS : TEXCOORD3;
                float fogFactor : TEXCOORD4;
            };
            
            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _DeepColor;
                float _Glossiness;
                float _Metallic;
                float _WaveSpeed;
                float _WaveScale;
                float _WaveHeight;
                float _FresnelPower;
                float _Transparency;
                float _RippleSpeed;
                float _RippleScale;
            CBUFFER_END
            
            // Simple noise function for wave animation
            float noise(float2 uv)
            {
                return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
            }
            
            // Smooth noise
            float smoothNoise(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                f = f * f * (3.0 - 2.0 * f);
                
                float a = noise(i);
                float b = noise(i + float2(1.0, 0.0));
                float c = noise(i + float2(0.0, 1.0));
                float d = noise(i + float2(1.0, 1.0));
                
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }
            
            // Water wave function
            float waterWave(float2 uv, float time)
            {
                float wave1 = sin(uv.x * _WaveScale * 3.0 + time * _WaveSpeed) * 0.5;
                float wave2 = sin(uv.y * _WaveScale * 2.5 + time * _WaveSpeed * 0.8) * 0.5;
                float wave3 = cos((uv.x + uv.y) * _WaveScale * 2.0 + time * _WaveSpeed * 1.2) * 0.3;
                float ripple = smoothNoise(uv * _RippleScale + time * _RippleSpeed * 0.5) * 0.3;
                
                return (wave1 + wave2 + wave3 + ripple) * _WaveHeight;
            }
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                
                float time = _Time.y;
                float waveOffset = waterWave(input.uv, time);
                
                // Apply wave displacement to vertex
                float3 modifiedPos = input.positionOS.xyz;
                modifiedPos.y += waveOffset;
                
                // Calculate modified normal for wave
                float3 modifiedNormal = input.normalOS;
                float dx = waterWave(input.uv + float2(0.01, 0), time) - waveOffset;
                float dz = waterWave(input.uv + float2(0, 0.01), time) - waveOffset;
                modifiedNormal = normalize(float3(-dx * 10.0, 1.0, -dz * 10.0));
                
                output.positionCS = TransformObjectToHClip(modifiedPos);
                output.positionWS = TransformObjectToWorld(modifiedPos);
                output.normalWS = TransformObjectToWorldNormal(modifiedNormal);
                output.uv = input.uv;
                output.viewDirWS = GetWorldSpaceViewDir(output.positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(input.viewDirWS);
                
                // Fresnel effect for edge transparency
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _FresnelPower);
                
                // Blend between main color and deep color based on fresnel
                float4 waterColor = lerp(_Color, _DeepColor, fresnel * 0.5);
                
                // Add some animated color variation
                float time = _Time.y;
                float2 animUV = input.uv + float2(time * 0.05, time * 0.03);
                float colorVar = smoothNoise(animUV * 3.0) * 0.1;
                waterColor.rgb += colorVar;
                
                // Basic lighting
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normalWS, mainLight.direction));
                float3 diffuse = waterColor.rgb * (NdotL * 0.5 + 0.5);
                
                // Specular highlight
                float3 halfDir = normalize(mainLight.direction + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfDir));
                float specular = pow(NdotH, 128.0 * _Glossiness) * _Glossiness;
                
                // Combine colors
                float3 finalColor = diffuse + specular * mainLight.color;
                
                // Apply transparency with fresnel
                float alpha = _Transparency + fresnel * 0.3;
                alpha = saturate(alpha);
                
                // Apply fog
                finalColor = MixFog(finalColor, input.fogFactor);
                
                return half4(finalColor, alpha);
            }
            ENDHLSL
        }
    }
    
    FallBack "Universal Render Pipeline/Lit"
}
