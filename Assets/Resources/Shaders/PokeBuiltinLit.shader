Shader "PokeMaster/PokeBuiltinLit"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1, 1, 1, 1)
        _Cutoff ("Alpha Cutoff", Range(0.0, 1.0)) = 0.35
        _AlphaClip ("Alpha Clip", Float) = 0
        _RimPower ("Rim Power", Float) = 3.2
        _RimStrength ("Rim Strength", Float) = 0.22
        _RimColor ("Rim Color", Color) = (0.72, 0.90, 1.0, 1.0)
        _GroundGlowColor ("Ground Glow Color", Color) = (0, 0, 0, 0)
        _GroundGlowStrength ("Ground Glow Strength", Float) = 0.0
        _SrcBlend ("Src Blend", Float) = 1
        _DstBlend ("Dst Blend", Float) = 0
        _ZWrite ("ZWrite", Float) = 1
        _Cull ("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }

            Blend [_SrcBlend] [_DstBlend]
            Cull [_Cull]
            ZWrite [_ZWrite]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            half _Cutoff;
            half _AlphaClip;
            half _RimPower;
            half _RimStrength;
            fixed4 _RimColor;
            fixed4 _GroundGlowColor;
            half _GroundGlowStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.normalWS = normalize(UnityObjectToWorldNormal(v.normal));
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDirWS = normalize(_WorldSpaceCameraPos.xyz - worldPos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed4 tint = _Color;
                fixed alpha = tex.a * tint.a;

                if (_AlphaClip > 0.5)
                {
                    clip(alpha - _Cutoff);
                }

                float3 n = normalize(i.normalWS);
                float3 v = normalize(i.viewDirWS);
                if (dot(n, v) < 0.0) n = -n;

                // Soft studio key + fill half-Lambert lighting so 3D Pokémon stay bright and vivid on Android
                float3 keyDir = normalize(float3(0.45, 0.72, -0.52));
                float3 fillDir = normalize(float3(-0.65, 0.25, -0.72));
                float ndl = saturate(dot(n, keyDir) * 0.5 + 0.5);
                float fill = saturate(dot(n, fillDir) * 0.5 + 0.5);

                fixed3 lit = tex.rgb * tint.rgb * (0.58 + 0.42 * ndl + 0.14 * fill);

                // Studio rim light (Bá Chủ gold / Cộng Hưởng crimson / cosmic cyan)
                float fresnel = pow(1.0 - saturate(dot(n, v)), max(0.5, _RimPower));
                lit += _RimColor.rgb * (fresnel * _RimStrength);

                // Ground bounce glow
                float groundMask = saturate(-n.y * 0.5 + 0.5);
                lit += _GroundGlowColor.rgb * (groundMask * _GroundGlowStrength);

                return fixed4(lit, alpha);
            }
            ENDCG
        }
    }

    FallBack "Mobile/Diffuse"
}
