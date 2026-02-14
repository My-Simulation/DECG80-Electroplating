Shader "Custom/WaterVolume"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.2, 0.6, 0.9, 0.6)
        _DeepColor ("Deep Color", Color) = (0.05, 0.25, 0.55, 0.85)
        _Glossiness ("Smoothness", Range(0,1)) = 0.9
        _Transparency ("Transparency", Range(0, 1)) = 0.7
        _FresnelPower ("Fresnel Power", Range(1, 10)) = 2.0
        _DepthFade ("Depth Fade", Range(0, 2)) = 1.0
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent-1"
            "RenderPipeline" = "UniversalPipeline"
        }
        
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "WaterVolumePass"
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
            };
            
            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float _Glossiness;
                float _Transparency;
                float _FresnelPower;
                float _DepthFade;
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
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                
                float time = _Time.y;
                
                // Subtle wave movement for organic feel
                float3 modifiedPos = input.positionOS.xyz;
                float wave = sin(input.positionOS.x * 8.0 + time * 1.5) * 0.002;
                wave += sin(input.positionOS.z * 6.0 + time * 1.2) * 0.002;
                wave += cos((input.positionOS.x + input.positionOS.z) * 5.0 + time * 1.8) * 0.001;
                modifiedPos.y += wave;
                
                output.positionCS = TransformObjectToHClip(modifiedPos);
                output.positionWS = TransformObjectToWorld(modifiedPos);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                output.viewDirWS = GetWorldSpaceViewDir(output.positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                output.positionOS = input.positionOS.xyz;
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(input.viewDirWS);
                
                // Fresnel for edge highlights
                float fresnel = pow(1.0 - abs(dot(normalWS, viewDirWS)), _FresnelPower);
                
                // Depth-based color - darker at bottom, lighter at top
                float normalizedY = saturate((input.positionOS.y + 0.5) * _DepthFade);
                float4 waterColor = lerp(_DeepColor, _ShallowColor, normalizedY);
                
                // Add animated caustics pattern
                float time = _Time.y;
                float2 causticUV1 = input.positionOS.xz * 3.0 + float2(time * 0.08, time * 0.06);
                float2 causticUV2 = input.positionOS.xz * 2.5 + float2(-time * 0.05, time * 0.07);
                float caustic1 = smoothNoise(causticUV1) * 0.15;
                float caustic2 = smoothNoise(causticUV2) * 0.1;
                waterColor.rgb += (caustic1 + caustic2) * _ShallowColor.rgb;
                
                // Subtle color variation based on position
                float variation = smoothNoise(input.positionOS.xz * 2.0 + time * 0.02) * 0.08;
                waterColor.rgb += variation * float3(0.1, 0.15, 0.2);
                
                // Basic lighting
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normalWS, mainLight.direction));
                float3 diffuse = waterColor.rgb * (NdotL * 0.35 + 0.65);
                
                // Specular highlight
                float3 halfDir = normalize(mainLight.direction + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfDir));
                float specular = pow(NdotH, 64.0 * _Glossiness) * _Glossiness * 0.4;
                
                // Subsurface scattering simulation
                float sss = saturate(dot(-viewDirWS, mainLight.direction) * 0.5 + 0.5);
                sss = pow(sss, 3.0) * 0.15;
                diffuse += sss * _ShallowColor.rgb;
                
                // Combine colors
                float3 finalColor = diffuse + specular * mainLight.color;
                
                // Calculate alpha - consistent fill with slight edge variation
                float alpha = _Transparency * waterColor.a;
                alpha = lerp(alpha, alpha * 1.1, fresnel * 0.3);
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
