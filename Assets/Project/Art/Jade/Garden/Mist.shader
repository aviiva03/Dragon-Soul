Shader "DragonSoul/Valley Mist" {
 SubShader {
  Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
  Cull Off ZWrite Off
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 pos:SV_POSITION; float3 ray:TEXCOORD0;};
   V vert(float3 p:POSITION){V o;o.ray=p;o.pos=TransformObjectToHClip(p);return o;}
   half4 frag(V i):SV_Target{
    float3 d=normalize(i.ray);
    float s=distance(d,normalize(float3(-.57,.34,.92)));
    float3 c=lerp(float3(.64,.79,.81),float3(.073,.29,.49),smoothstep(.015,.72,d.y));
    c=lerp(c,float3(.17,.33,.41),smoothstep(.03,.94,-d.y));
    c+=float3(1,.68,.34)*(.56*exp(-s*5)+1-smoothstep(.04,.043,s));
    return half4(c,1);
   }
   ENDHLSL
  }
 }
}
