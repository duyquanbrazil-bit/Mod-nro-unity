Shader "PokeMaster/PokeBuiltinVFX"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Texture", 2D) = "white" {}
        _MaskMap ("Mask Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _Intensity ("Intensity", Float) = 1.0
        _UseMask ("Use Mask", Float) = 0.0
        _IsAdditive ("Is Additive", Float) = 1.0
        _PanSpeed ("Pan Speed", Vector) = (0, 0, 0, 0)
        _UVScale ("UV Scale", Vector) = (1, 1, 0, 0)
        _SrcBlend ("Src Blend", Float) = 5
        _DstBlend ("Dst Blend", Float) = 1
        _ZWrite ("ZWrite", Float) = 0
        _Cull ("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            Blend [_SrcBlend] [_DstBlend]
            Cull [_Cull]
            ZWrite [_ZWrite]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"

            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            sampler2D _MaskMap;
            fixed4 _BaseColor;
            half _Intensity;
            half _UseMask;
            half _IsAdditive;
            float4 _PanSpeed;
            float4 _UVScale;

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 maskUv : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _BaseColor;
                float2 scaled = v.uv * max(float2(0.05, 0.05), _UVScale.xy);
                o.uv = TRANSFORM_TEX(scaled, _BaseMap) + _PanSpeed.xy * _Time.y;
                o.maskUv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_BaseMap, i.uv);
                fixed4 col = tex * i.color;
                col.rgb *= max(0.2, _Intensity);

                if (_UseMask > 0.5)
                {
                    fixed4 m = tex2D(_MaskMap, i.maskUv);
                    col.a *= m.r * m.a;
                }

                // For additive glows, derive alpha from luminance when texture has no alpha channel
                if (_IsAdditive > 0.5)
                {
                    fixed lum = dot(tex.rgb, fixed3(0.299, 0.587, 0.114));
                    col.a *= saturate(max(tex.a, lum));
                }

                return col;
            }
            ENDCG
        }
    }

    FallBack "Sprites/Default"
}
