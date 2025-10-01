Shader "Custom/CircleFill"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Fill ("Fill", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off   // 👈 disable backface culling (double sided)

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };

            sampler2D _MainTex;
            float _Fill;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * 2 - 1; // center at (0,0)
                float angle = atan2(uv.y, uv.x) / 6.2831853 + 0.5;
                float len = length(uv);

                fixed4 col = tex2D(_MainTex, i.uv);

                if (len > 1 || angle > _Fill)
                    col.a = 0; // hide outside fill

                return col;
            }
            ENDCG
        }
    }
}
