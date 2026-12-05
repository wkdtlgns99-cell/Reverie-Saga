Shader "Hidden/Reverie/Village Contact Shadow"
{
    Properties
    {
        _Color ("Shadow Tint", Color) = (.12,.14,.20,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent-20" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            fixed4 Frag(v2f_img i) : SV_Target
            {
                float2 offset = (i.uv - .5) * 2;
                float radius = dot(offset, offset);
                float opacity = radius < .39 ? .29 : radius < .81 ? .16 : 0;
                return fixed4(_Color.rgb, opacity);
            }
            ENDCG
        }
    }
}
