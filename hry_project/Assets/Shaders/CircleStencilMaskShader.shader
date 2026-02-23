Shader "Custom/CircleStencilMaskShader"
{
    Properties
    {
        _Color("Main Color", Color) = (0, 0, 0, 1)
        _MainTex("Base (RGB)", 2D) = "white" { }
    }

        SubShader
    {
        Tags { "Queue" = "Overlay" }

        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        ZTest Off // Write to depth buffer
        ZWrite Off

        Stencil
        {
            Ref 1 // Set to the same value used in the platforms' stencil mask shader
            Comp Equal
            Pass Replace
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma exclude_renderers gles xbox360 ps3

            // Custom properties
            float _Radius = 1.0; // Adjust the radius as needed
            float _CenterX = 0.5; // Adjust the center X coordinate as needed
            float _CenterY = 0.5; // Adjust the center Y coordinate as needed

            ENDCG

            SetTexture[_MainTex]
            {
                combine primary
            }
        }
    }

    Fallback "Diffuse"
}