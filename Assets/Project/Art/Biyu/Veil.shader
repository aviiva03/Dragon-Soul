Shader "DragonSoul/Biyu Mist" {
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Pass {
   Blend SrcAlpha One
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   V vert(float3 p:POSITION){
    V o;
    float3 center=TransformWorldToView(TransformObjectToWorld(float3(0,0,0)));
    center.xy+=p.xy*.78;
    o.pos=mul(UNITY_MATRIX_P,float4(center,1));
    o.uv=p.xy*2;
    return o;
   }
   half4 frag(V i):SV_Target{
    float2 q=i.uv;
    float t=_Time.y;
    float a=0;
    for(int k=0;k<4;k++){
     float2 p=q-float2(.20*sin(t*1.3+k*2.7+q.y*5),.22*cos(k*3.7+t*.85));
     p.y+=.09*sin(q.x*8+t+k);
     a+=pow(saturate(1-dot(p,p)*2.1),3)*.094;
    }
    return half4(.21,.76,1,a);
   }
   ENDHLSL
  }
 }
}
