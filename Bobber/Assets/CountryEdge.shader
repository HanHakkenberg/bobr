Shader "Custom/CountryEdge"
{
    Properties {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Color ("Albedo Color", Color) = (1,1,1,1)
        _ColorOutline ("Outline", Color) = (1,1,1,1)
        _PulseRateMod ("Pulse Rate Modifier", Float) = 4.0
        _OutlineWidth ("Outline Pixel Width", Float) = 1.0
    }
    Subshader {
        Tags{ "Queue" = "Overlay" "IgnoreProjector" = "True" "RenderType" = "Transparent" }

        ZWrite off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Offset -0.5, 0

        Stencil {
            ReadMask 2
            WriteMask 2
            Ref 2
            Comp NotEqual
            Pass Replace
        }

        CGINCLUDE
            #include "UnityCG.cginc"

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vertDefault (appdata_base v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                return o;
            }

            float _OutlineWidth;

            v2f vertOutline (appdata_base v, float2 offsetDir)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);

                o.pos.xy += (offsetDir * 2.0) / _ScreenParams.xy * o.pos.w * _OutlineWidth;

                return o;
            }

            float _PulseRateMod;
            fixed4 pulse(fixed4 a, fixed4 b) { return lerp(a, b, saturate(sin(_Time.y * _PulseRateMod) * 0.5 + 0.5)); }

            fixed4 _ColorOutline;
            fixed4 _Color;

            fixed4 fragOutline (v2f i) : SV_Target
            {
                return _ColorOutline;
            }
        ENDCG

        Pass {
            Name "Fill"
            ZTest LEqual

            CGPROGRAM
            #pragma vertex vertDefault
            #pragma fragment frag

            #pragma multi_compile_instancing

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= _Color; // Modulate color with albedo color
                return pulse(col, col);
            }
            ENDCG
        }

        Pass {
            Name "Outline UR"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragOutline

            #pragma multi_compile_instancing

            v2f vert(appdata_base v)
            {
                return vertOutline(v, float2( 1, 1));
            }
            ENDCG
        }

        Pass {
            Name "Outline UL"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragOutline

            #pragma multi_compile_instancing

            v2f vert(appdata_base v)
            {
                return vertOutline(v, float2(-1, 1));
            }
            ENDCG
        }

        Pass {
            Name "Outline DR"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragOutline

            #pragma multi_compile_instancing

            v2f vert(appdata_base v)
            {
                return vertOutline(v, float2( 1,-1));
            }
            ENDCG
        }

        Pass {
            Name "Outline DL"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragOutline

            #pragma multi_compile_instancing

            v2f vert(appdata_base v)
            {
                return vertOutline(v, float2(-1,-1));
            }
            ENDCG
        }
    }
}
