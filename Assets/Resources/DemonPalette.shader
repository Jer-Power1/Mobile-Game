Shader "Arcane/DemonPalette" {
Properties { [PerRendererData] _MainTex ("Sprite", 2D) = "white" {} _Color ("Palette",Color)=(1,1,1,1) }
SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
 Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct Input { float4 vertex:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
 struct Vary { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
 sampler2D _MainTex; fixed4 _Color;
 Vary vert(Input a) { Vary o; o.vertex=UnityObjectToClipPos(a.vertex);o.uv=a.uv;o.color=a.color;return o; }
 fixed4 frag(Vary v):SV_Target { fixed4 c=tex2D(_MainTex,v.uv);half l=max(c.r,max(c.g,c.b));half3 hue=lerp(_Color.rgb*l,half3(1,.92,.75),saturate((l-.82)*3));return fixed4(hue,c.a*v.color.a); }
 ENDCG
 }
}
}
