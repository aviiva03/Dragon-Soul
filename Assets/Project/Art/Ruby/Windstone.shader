Shader "DragonSoul/Windstone" {
Properties { _Tint("Tint",Color)=(1,1,1,1) }
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fog
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
struct V {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float fog:TEXCOORD2;float3 anchor:TEXCOORD3;float4 tint:COLOR;};
float4 _Tint;
V vert(float3 p:POSITION,float3 n:NORMAL,float4 tint:COLOR){
 V o;o.tint=tint;o.w=TransformObjectToWorld(p);o.anchor=o.w-TransformObjectToWorld(float3(0,0,0));o.pos=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);o.fog=ComputeFogFactor(o.pos.z);return o;
}
float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
float grain(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
#include "RubyRock.hlsl"
half4 frag(V i):SV_Target{
 float2 p=i.w.xz;float3 n=normalize(i.n);float a=grain(p*.145),b=grain(p*.43),d=grain(p*4);
 float wave=p.y*5+p.x*1.8+6*a+2*b;
 float ripple=smoothstep(.55,1,sin(wave))*saturate(1-fwidth(wave)*.32);
 float3 sand=lerp(float3(.64,.305,.118),float3(1,.70,.353),smoothstep(.15,.88,a*.67+b*.33))*(.96+.08*d+.075*ripple);
 Light l=GetMainLight(TransformWorldToShadowCoord(i.w));
 float3 c=lerp(RubyRock(i.anchor,n,i.tint.r*1.16,sand),sand,i.tint.a)*_Tint.rgb;
 c*=float3(.62,.54,.56)+.61*saturate(dot(n,l.direction))*l.shadowAttenuation*l.color;
 return half4(MixFog(c,i.fog),1);
}
ENDHLSL
}
UsePass "Universal Render Pipeline/Lit/ShadowCaster"
UsePass "Universal Render Pipeline/Lit/DepthOnly"
}}





