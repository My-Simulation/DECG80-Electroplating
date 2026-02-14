Shader "Custom/WaterVolumeUnified"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.2, 0.6, 0.9, 0.65)
        _DeepColor ("Deep Color", Color) = (0.05, 0.25, 0.55, 0.9)
        _Glossiness ("Smoothness", Range(0,1)) = 0.95
        _Transparency ("Transparency", Range(0, 1)) = 0.75
        _FresnelPower ("Fresnel Power", Range(1, 10)) = 2.5
        _WaveSpeed ("Wave Speed", Range(0, 5)) = 1.5
        _WaveScale ("Wave Scale", Range(0, 5)) = 2.0
        _WaveHeight ("Wave Height", Range(0, 0.1)) = 0.02
        _JellyAmount ("Jelly Wobble", Range(0, 1)) = 0.3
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
            Name "WaterVolumeUnifiedPass"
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
                float3 positionOS : TEXCOORD5;
                float3 modifiedNormalOS : TEXCOORD6;
            };
            
            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float _Glossiness;
                float _Transparency;
                float _FresnelPower;
                float _WaveSpeed;
                float _WaveScale;
                float _WaveHeight;
                float _JellyAmount;
            CBUFFER_END
            
            float noise(float2 uv)
            {
                return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
            }
            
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
            
            // Calculate wave height for top surface
            float getWaveHeight(float2 xz, float time)
            {
                float wave1 = sin(xz.x * _WaveScale * 3.0 + time * _WaveSpeed) * 0.4;
                float wave2 = sin(xz.y * _WaveScale * 2.5 + time * _WaveSpeed * 0.8) * 0.4;
                float wave3 = cos((xz.x + xz.y) * _WaveScale * 2.0 + time * _WaveSpeed * 1.2) * 0.3;
                float ripple = smoothNoise(xz * _WaveScale * 2.0 + time * 0.5) * 0.3;
                
                return (wave1 + wave2 + wave3 + ripple) * _WaveHeight;
            }
            
            // Jelly wobble for all surfaces
            float3 getJellyOffset(float3 pos, float time)
            {
                float3 offset = float3(0, 0, 0);
                
                // Gentle wobble on all axes
                offset.x = sin(pos.y * 5.0 + time * 2.0) * _JellyAmount * 0.01;
                offset.z = cos(pos.y * 4.0 + time * 1.8) * _JellyAmount * 0.01;
                
                // Vertical wobble
                offset.y = sin(pos.x * 3.0 + pos.z * 3.0 + time * 2.5) * _JellyAmount * 0.005;
                
                return offset;
            }
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                
                float time = _Time.y;
                float3 modifiedPos = input.positionOS.xyz;
                float3 modifiedNormal = input.normalOS;
                
                // Apply jelly wobble to all surfaces
                modifiedPos += getJellyOffset(input.positionOS.xyz, time);
                
                // Apply wave animation ONLY to the top surface (where normal points up)
                float isTopSurface = saturate(input.normalOS.y * 10.0); // 1 for top, 0 for sides/bottom
                
                if (isTopSurface > 0.5)
                {
                    float waveOffset = getWaveHeight(input.positionOS.xz, time);
                    modifiedPos.y += waveOffset;
                    
                    // Calculate wave normal for top surface
                    float dx = getWaveHeight(input.positionOS.xz + float2(0.01, 0), time) - waveOffset;
                    float dz = getWaveHeight(input.positionOS.xz + float2(0, 0.01), time) - waveOffset;
                    modifiedNormal = normalize(float3(-dx * 5.0, 1.0, -dz * 5.0));
                }
                
                output.positionCS = TransformObjectToHClip(modifiedPos);
                output.positionWS = TransformObjectToWorld(modifiedPos);
                output.normalWS = TransformObjectToWorldNormal(modifiedNormal);
                output.uv = input.uv;
                output.viewDirWS = GetWorldSpaceViewDir(output.positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                output.positionOS = input.positionOS.xyz;
                output.modifiedNormalOS = modifiedNormal;
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(input.viewDirWS);
                
                // Fresnel for edge effect
                float fresnel = pow(1.0 - abs(dot(normalWS, viewDirWS)), _FresnelPower);
                
                // Depth-based color - use Y position for depth
                float normalizedY = saturate((input.positionOS.y + 0.5) * 1.2);
                float4 waterColor = lerp(_DeepColor, _ShallowColor, normalizedY);
                
                // Add animated caustics
                float time = _Time.y;
                float2 causticUV1 = input.positionOS.xz * 4.0 + float2(time * 0.1, time * 0.08);
                float2 causticUV2 = input.positionOS.xz * 3.0 + float2(-time * 0.07, time * 0.09);
                float caustic = smoothNoise(causticUV1) * 0.12 + smoothNoise(causticUV2) * 0.08;
                waterColor.rgb += caustic * _ShallowColor.rgb * 0.5;
                
                // Is this the top surface?
                float isTop = saturate(input.modifiedNormalOS.y * 2.0);
                
                // Add extra shimmer to top surface
                if (isTop > 0.3)
                {
                    float shimmer = smoothNoise(input.positionOS.xz * 8.0 + time * 0.3) * 0.1;
                    waterColor.rgb += shimmer * float3(0.2, 0.3, 0.4);
                }
                
                // Basic lighting
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normalWS, mainLight.direction));
                float3 diffuse = waterColor.rgb * (NdotL * 0.4 + 0.6);
                
                // Specular highlight - stronger on top
                float3 halfDir = normalize(mainLight.direction + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfDir));
                float specPower = lerp(64.0, 128.0, isTop);
                float specular = pow(NdotH, specPower * _Glossiness) * _Glossiness * (0.5 + isTop * 0.5);
                
                // Subsurface scattering
                float sss = saturate(dot(-viewDirWS, mainLight.direction) * 0.5 + 0.5);
                sss = pow(sss, 2.5) * 0.2;
                diffuse += sss * _ShallowColor.rgb;
                
                // Rim lighting for glass-like edge
                float rim = fresnel * 0.3;
                diffuse += rim * float3(0.3, 0.4, 0.5);
                
                // Combine
                float3 finalColor = diffuse + specular * mainLight.color;
                
                // Alpha - more opaque for body, slightly transparent at edges
                float alpha = _Transparency * waterColor.a;
                alpha = lerp(alpha * 0.9, alpha, fresnel * 0.2);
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
