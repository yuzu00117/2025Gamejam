Shader "Unlit/GlowShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"}
        Blend One One
        Cull Off ZWrite Off
        Lighting Off
        Pass
        {
            SetTexture [_MainTex] {
                combine texture * primary
            }
        }
    }
}
