Shader "Custom/TimelineShader" 
{
    Properties {
        _MainTex("Base (RGB)", 2D) = "white" { }
        _StencilComp("Stencil operation", Int) = 6
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue" = "Transparent" }
        Cull Off ZWrite Off 
        ZTest Off
        Blend SrcAlpha OneMinusSrcAlpha
      
        Stencil {
            Ref 1
            Comp [_StencilComp] // only pass stencil test if stencil value equals 1
            pass Keep
        }

        pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                return i.color * col;
            }
            ENDCG 
        }    
    }
    Fallback Off
}