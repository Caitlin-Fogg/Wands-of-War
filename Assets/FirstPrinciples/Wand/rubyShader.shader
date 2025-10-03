Shader "Custom/rubyShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _RubyColor ("Ruby Color", Color) = (0.7, 0.0, 0.0, 1) // deep red
        _Intensity ("Color Intensity", Range(0,5)) = 1.5

        _Smoothness ("Smoothness", Range(0,1)) = 0.9
        _Metallic ("Metallic", Range(0,1)) = 0.2

        _RimColor ("Rim Glow Color", Color) = (1, 0.3, 0.3, 1)
        _RimPower ("Rim Power", Range(0.5,6)) = 2.5
        _RimStrength ("Rim Strength", Range(0,3)) = 1.2

        _EmissionStrength ("Inner Glow Strength", Range(0,3)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _RubyColor;
        float _Intensity;
        float _Smoothness;
        float _Metallic;
        fixed4 _RimColor;
        float _RimPower;
        float _RimStrength;
        float _EmissionStrength;

        struct Input
        {
            float2 uv_MainTex;
            float3 viewDir;
            float3 worldNormal;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Base ruby red
            fixed4 tex = tex2D(_MainTex, IN.uv_MainTex);
            fixed3 baseColor = tex.rgb * _RubyColor.rgb * _Intensity;

            o.Albedo = baseColor;
            o.Metallic = _Metallic;
            o.Smoothness = _Smoothness;

            // Fresnel rim glow (bright edges)
            float3 N = normalize(IN.worldNormal);
            float3 V = normalize(IN.viewDir);
            float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);
            fixed3 rim = _RimColor.rgb * fresnel * _RimStrength;

            // Inner ruby glow
            fixed3 emission = baseColor * _EmissionStrength + rim;

            o.Emission = emission;
        }
        ENDCG
    }

    FallBack "Standard"
}
