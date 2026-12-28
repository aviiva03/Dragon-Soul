Shader "DragonSoul/BridgeCloud"
{
 Properties { _Noise ("Noise", 2D) = "white" {} }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
 struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0) {
 V o;o.w=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.w);o.uv=uv;return o;
 }
 half4 frag(V i):SV_Target {
 float2 q=float2(i.w.x+i.w.z*.62,i.w.y+i.w.z*.34)*.035;
 float a=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,q+_Time.y*float2(.009,-.002)).r;
 float b=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,q*2.7-_Time.y*.006).r;
 float f=saturate(a*.72+b*.28);
 float r=length((i.uv-.5)*2);
 half alpha=1-smoothstep(.35,1.04,r+(.5-f)*.46);
 return half4(lerp(half3(.33,.51,.65),half3(.94,.99,1),f),alpha);
 }
 ENDHLSL
 }
 }
}
