Shader "DragonSoul/Bamboo Leaves" {
 Properties { _NaturalDetail ("Natural detail", 2D) = "gray" {} 
  _MainTex("Leaf colour",2D)="white"{}
  _Mask("Silhouette",2D)="white"{}
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
  Cull Off
  HLSLINCLUDE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  sampler2D _MainTex, _Mask, _NaturalDetail;
  struct Out {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;};
  Out vert(float3 p:POSITION,float2 uv:TEXCOORD0){
   Out o;o.world=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.world);o.uv=uv;return o;
  }
  half4 frag(Out i):SV_Target {
   clip(tex2D(_Mask,i.uv).r-.38);
   half3 c=tex2D(_MainTex,i.uv).rgb;
   c*=1+(tex2D(_NaturalDetail,i.uv*2.35).b-.5)*.24;
   return half4(c*half3(.81,1.15,1.12)+half3(.01,.048,.021),1);
  }
  ENDHLSL
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   ENDHLSL
  }
  Pass {
   Tags {"LightMode"="ShadowCaster"}
   ColorMask 0
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   ENDHLSL
  }
 }
}
