Shader "Custom/WoodShader"
{
    Properties
    {
        _MainTex ("Wood Texture", 2D) = "white" {}
        _TintColor ("Tint Color", Color) = (0.6, 0.4, 0.2, 1) // warm brown
        _Intensity ("Color Intensity", Range(0,3)) = 1.0

        _Smoothness ("Smoothness", Range(0,1)) = 0.3
        _Metallic ("Metallic", Range(0,1)) = 0.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _TintColor;
        float _Intensity;
        float _Smoothness;
        float _Metallic;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Sample wood texture
            fixed4 tex = tex2D(_MainTex, IN.uv_MainTex);

            // Apply tint
            fixed3 woodColor = tex.rgb * _TintColor.rgb * _Intensity;

            o.Albedo = woodColor;
            o.Metallic = _Metallic;
            o.Smoothness = _Smoothness;

            // No emission (wood does not glow)
            o.Emission = 0;
        }
        ENDCG
    }

    FallBack "Standard"
}
