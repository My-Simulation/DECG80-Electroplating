Shader "Custom/GlassShader"
{
    Properties
    {
        _Color ("Glass Color", Color) = (0.9, 0.95, 1.0, 0.15)
        _TintColor ("Tint Color", Color) = (0.85, 0.9, 0.95, 0.1)
        _Glossiness ("Smoothness", Range(0,1)) = 0.98
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Transparency ("Transparency", Range(0, 1)) = 0.15
        _FresnelPower ("Fresnel Power", Range(1, 10)) = 4.0
        _RefractionStrength ("Refraction Strength", Range(0, 0.5)) = 0.05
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
        Cull Back

        Pass
        {
            Name "GlassPass"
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
                float4 _TintColor;
                float _Glossiness;
                float _Metallic;
                float _Transparency;
                float _FresnelPower;
                float _RefractionStrength;
            CBUFFER_END
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                output.viewDirWS = GetWorldSpaceViewDir(output.positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(input.viewDirWS);
                
                // Fresnel effect - glass looks more opaque at edges
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _FresnelPower);
                
                // Base glass color with tint
                float4 glassColor = lerp(_Color, _TintColor, 0.3);
                
                // Basic lighting
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normalWS, mainLight.direction));
                float3 diffuse = glassColor.rgb * (NdotL * 0.3 + 0.7);
                
                // Strong specular for glass-like reflection
                float3 halfDir = normalize(mainLight.direction + viewDirWS);
                float NdotH = saturate(dot(normalWS, halfDir));
                float specular = pow(NdotH, 256.0 * _Glossiness) * _Glossiness * 2.0;
                
                // Add rim lighting for glass edge effect
                float rim = pow(fresnel, 2.0) * 0.5;
                
                // Combine colors
                float3 finalColor = diffuse + specular * mainLight.color + rim;
                
                // Calculate alpha - more opaque at edges (fresnel)
                float alpha = _Transparency + fresnel * 0.4;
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
