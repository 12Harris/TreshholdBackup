Shader "Custom/MirrorShader"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" { }
        _ReflectionTex ("Reflection Texture", 2D) = "white" { }
        _ReflectColor ("Reflect Color", Color) = (.5, .5, .5, 1)
        _Shininess ("Shininess", Range(0, 1)) = 0.5
        _ReflectIntensity ("Reflect Intensity", Range(0, 1)) = 0.8
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            uniform float _Shininess;
            uniform float _ReflectIntensity;
            uniform float4 _ReflectColor;

            sampler2D _MainTex;
            sampler2D _ReflectionTex;
            //float _Time;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.vertex.xy * 0.5 + 0.5; // Simple UV mapping
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                // Get the reflection from the reflection texture
                half4 reflection = tex2D(_ReflectionTex, i.uv);
                
                // Mix the reflection with base texture and color
                half4 baseColor = tex2D(_MainTex, i.uv);
                reflection.rgb *= _ReflectIntensity; // Apply reflection intensity
                baseColor.rgb = lerp(baseColor.rgb, reflection.rgb, _Shininess); // Blend

                return baseColor * _ReflectColor;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}