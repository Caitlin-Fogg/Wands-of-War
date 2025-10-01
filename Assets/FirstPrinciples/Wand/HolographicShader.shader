Shader "Custom/HolographicShader"
{
    Properties
    {
        _MainTex ("Base Pattern (RGB)", 2D) = "white" {}
        _NoiseTex("Flow / Noise (R)", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _Intensity ("Overall Intensity", Range(0,5)) = 1.0
        _IridescenceStrength ("Iridescence Strength", Range(0,2)) = 0.5
        _IridescenceShift ("Angle Shift (thin film)", Range(0,2)) = 0.6
        _Specular ("Specular", Range(0,1)) = 0.7
        _Smoothness("Smoothness", Range(0,1)) = 0.9
        _Alpha("Alpha", Range(0,1)) = 1.0
        _Desaturation("Desaturation (0=rainbow,1=silver)", Range(0,1)) = 0.7

        // Pulse settings
        _PulseSpeed ("Pulse Speed", Range(0.1,10)) = 2.0
        _PulseStrength ("Pulse Strength", Range(0,2)) = 1.0

        // Colors for pulsing emission
        _PulseColor1 ("Pulse Color (Dim)", Color) = (0.2, 0.1, 0.4, 1) // dark purple
        _PulseColor2 ("Pulse Color (Bright)", Color) = (0.3, 0.6, 1.0, 1) // glowing blue-purple
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back
        ZWrite Off

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows alpha:fade
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _NoiseTex;

        fixed4 _BaseColor;
        float _Intensity;
        float _IridescenceStrength;
        float _IridescenceShift;
        float _Specular;
        float _Smoothness;
        float _Alpha;
        float _Desaturation;
        float _PulseSpeed;
        float _PulseStrength;
        fixed4 _PulseColor1;
        fixed4 _PulseColor2;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_NoiseTex;
            float3 viewDir;
            float3 worldNormal;
            float3 worldPos;
        };

        fixed3 HueToRGB(float h)
        {
            h = frac(h);
            float r = abs(h * 6 - 3) - 1;
            float g = 2 - abs(h * 6 - 2);
            float b = 2 - abs(h * 6 - 4);
            return saturate(fixed3(r,g,b));
        }

        float InterferenceHue(float cosTheta, float shift)
        {
            float i = saturate((1 - cosTheta) * 0.5);
            float band = frac(i * (1.0 + shift*1.5));
            float hue = band * 0.3 + 0.55; // restricted to blue–purple
            return frac(hue);
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Pulse factor oscillates between 0 and 1
            float pulseWave = (sin(_Time.y * _PulseSpeed) * 0.5 + 0.5);

            // Brightness pulse (scales intensity)
            float pulse = lerp(1.0, 1.0 + _PulseStrength, pulseWave);

            // Pulse color shift (purple -> blue)
            fixed3 pulseColor = lerp(_PulseColor1.rgb, _PulseColor2.rgb, pulseWave);

            // Base silver iridescence
            fixed4 baseSample = tex2D(_MainTex, IN.uv_MainTex);
            float3 N = normalize(IN.worldNormal);
            float3 V = normalize(IN.viewDir);
            float cosVN = saturate(dot(V, N));
            float hue = InterferenceHue(cosVN, _IridescenceShift);
            fixed3 iridescent = HueToRGB(hue);
            iridescent = lerp(iridescent, fixed3(1,1,1), _Desaturation);

            fixed3 baseColorRGB = _BaseColor.rgb * baseSample.rgb;
            fixed3 combined = lerp(baseColorRGB, iridescent, _IridescenceStrength);

            // Apply pulsing brightness
            o.Albedo = combined * _Intensity * pulse;

            o.Metallic = 0.8;
            o.Smoothness = _Smoothness;

            // Emission pulses between purple-blue shades
            o.Emission = pulseColor * pulse * 2.0; // *2 to make it really visible

            o.Alpha = _Alpha * baseSample.a;
        }
        ENDCG
    }

    FallBack "Transparent/Diffuse"
}
