Shader "Custom/HolographicMetalRod"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.5, 0.5, 0.5, 1)
        _HologramColor ("Hologram Color", Color) = (0, 1, 1, 1)
        _LineSpeed ("Line Speed", Float) = 1.0
        _LineDensity ("Line Density", Float) = 10.0
        _FresnelPower ("Fresnel Power", Float) = 2.0
        _FresnelScale ("Fresnel Scale", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
                float4 pos : SV_POSITION;
            };

            float4 _BaseColor;
            float4 _HologramColor;
            float _LineSpeed;
            float _LineDensity;
            float _FresnelPower;
            float _FresnelScale;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(WorldSpaceViewDir(v.vertex));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Fresnel effect
                float fresnel = pow(1.0 - saturate(dot(i.worldNormal, i.viewDir)), _FresnelPower) * _FresnelScale;

                // Moving scan lines
                float lines = sin(i.uv.y * _LineDensity + _Time.y * _LineSpeed);
                lines = saturate(lines);

                // Combine base color, hologram color, and scan lines
                float4 finalColor = lerp(_BaseColor, _HologramColor, fresnel);
                finalColor.rgb *= lines;

                // Add transparency
                finalColor.a = fresnel * 0.5 + 0.5;

                return finalColor;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}