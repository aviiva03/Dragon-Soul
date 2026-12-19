Shader "DragonSoul/Jade Bamboo" {
 Properties { _NaturalDetail ("Natural detail", 2D) = "gray" {}  _BaseMap("Culm",2D)="white"{} }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   sampler2D _BaseMap, _NaturalDetail;
   float4 _BaseMap_ST;
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;float3 n:TEXCOORD2;};
   V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
    V o;o.world=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.world);
    o.n=TransformObjectToWorldNormal(n);o.uv=TRANSFORM_TEX(uv,_BaseMap);return o;
   }
   half4 frag(V i):SV_Target {
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
    half facing=saturate(dot(normalize(i.n),sun.direction)*.5+.5);
    half light=.37+facing*(.32+.46*sun.shadowAttenuation);
    half grain=1+(tex2D(_NaturalDetail,i.uv*float2(1.3,1.9)).r-.5)*.28;
    return half4(tex2D(_BaseMap,i.uv).rgb*grain*half3(.57,.89,1.08)*light,1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
