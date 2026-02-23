Shader "Hidden/Alarm"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1)
        _Factor ("Factor", Range (0, 1)) = 0.5
        _StencilComp("Stencil operation", Int) = 6
    }
    SubShader
    {
        Tags{"Queue" = "Transparent"}
        Cull Off ZWrite Off 
        ZTest Off
        Blend SrcAlpha OneMinusSrcAlpha
        Blend Zero SrcColor
        
        Stencil {
            Ref 1
            Comp [_StencilComp] // only pass stencil test if stencil value equals 1
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            float _Factor;
            float4 _Color;

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col = _Color*_Factor + fixed4(1,1,1,1)*(1-_Factor);
                col = col*(col.a) + fixed4(1,1,1,1)*(1-col.a);
                return col;
            }
            ENDCG
        }
    }
}
