Shader "DragonSoul/DesertGarden" {
Properties{_BaseMap("Surface",2D)="white"{} _BaseColor("Color",Color)=(1,1,1,1)}
SubShader{Tags{"RenderPipeline"="UniversalPipeline"} Pass{
Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
struct Data{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 tint:COLOR; float fog:TEXCOORD2;};
Data vert(float3 p:POSITION,float3 n:NORMAL,float4 c:COLOR){
 Data o;o.w=TransformObjectToWorld(p);o.w.x+=sin(_Time.y*1.35+o.w.x*.71+o.w.z*.62)*c.a*.082;o.pos=TransformWorldToHClip(o.w);o.tint=c;o.n=TransformObjectToWorldNormal(n);o.fog=ComputeFogFactor(o.pos.z);return o;}
half4 frag(Data i):SV_Target{
 Light l=GetMainLight(TransformWorldToShadowCoord(i.w));
 float3 n=normalize(i.n);float bark=sin(i.w.x*33+i.w.z*27+sin(i.w.y*3+i.w.z*6)*1.5);
 float3 c=i.tint.rgb*(float3(.54,.51,.56)+saturate(dot(n,l.direction))*.75*l.color*l.shadowAttenuation);
 c*=1+.053*bark+.043*sin(i.w.y*31+i.w.z*17);
 return half4(MixFog(c,i.fog),1);}
ENDHLSL
}
UsePass "Universal Render Pipeline/Lit/ShadowCaster"
UsePass "Universal Render Pipeline/Lit/DepthOnly"
}}
