Shader "Custom/PortalShader" {
    Properties {
        _MainTex ("Base (RGB)", 2D) = "white" { }
    }
    SubShader
    {
        Tags{"Queue" = "Transparent"}
        ZTest Off
        Blend SrcAlpha OneMinusSrcAlpha
      
        Pass
        {
            Stencil {
                Ref 1
                Comp Always // always stencil test
                Pass Replace // set stencil value to 1 if stencil test and depth test pass
            }

            Cull Off // turn off backface culling
         
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
         
            #include "UnityCG.cginc"
            


            float4 vert (float4 vertex: POSITION) : SV_POSITION
            {
                return UnityObjectToClipPos(vertex);
            }
         
            fixed4 frag () : SV_Target
            {
                return float4(0.0, 1.0, 0.0, 1.0);
            }
            ENDCG
        }
    }
}