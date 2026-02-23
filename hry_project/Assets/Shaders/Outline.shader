Shader "Hidden/Outline"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        //_Outline ("Outline width", Range (0.0, 2.0)) = 0.0
        _Radius ("Radius", Range (0, 10)) = 4
        _StencilComp("Stencil operation", Int) = 6
    }
    SubShader
    {
        // No culling or depth
        Tags{"Queue" = "Transparent"}
        Cull Off ZWrite Off 
        ZTest Off
        Blend SrcAlpha OneMinusSrcAlpha
        
        Stencil {
            Ref 1
            Comp [_StencilComp] // only pass stencil test if stencil value equals 1
            pass Keep
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            half4 _MainTex_TexelSize;
            //float _Outline;
            float _Radius;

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


            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);

                float widthCorrection = _MainTex_TexelSize.w / _MainTex_TexelSize.z;
                float avg = 0;
                int count = 0;

                float searchRadius = _Radius;
                for (int x = -_Radius; x <= _Radius; x++)
                {
                    for (int y = -_Radius; y <= _Radius; y++)
                    {
                        float2 offset = float2(x * widthCorrection, y);

                        if (length(offset) <= _Radius)
                        {
                            fixed4 neighbor = tex2D(_MainTex, i.uv + offset / float2(1000,1000));
                            avg += neighbor.a;
                            count ++;
                        }
                    }
                }
                
                fixed4 outline = avg / count;
                fixed4 mask = (outline) * (1 - col.a);
                mask *= 20;
                fixed4 maskWhole = mask + col.a;

                col = float4(1,1,1,1) * (1 - col.a) + col * (col.a);
                col.a = maskWhole;
                return col;
            }
            ENDCG
        }
    }
}
