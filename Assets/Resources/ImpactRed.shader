Shader "Arcane/ImpactRed"
{
    Properties { [PerRendererData] _MainTex ("Sprite", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct Output { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; fixed alpha : COLOR; };
            sampler2D _MainTex;
            Output vert(Input v)
            {
                Output o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.alpha = v.color.a;
                return o;
            }
            fixed4 frag(Output i) : SV_Target
            {
                fixed4 pixel = tex2D(_MainTex, i.uv);
                half light = max(pixel.r, max(pixel.g, pixel.b));
                half3 red = lerp(half3(.98,.04,.08), half3(1,.70,.65), light * light);
                return fixed4(red, pixel.a * i.alpha);
            }
            ENDCG
        }
    }
}
