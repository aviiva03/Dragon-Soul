Shader "DragonSoul/BridalSilk" {
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
Pass {
Tags {"LightMode"="SRPDefaultUnlit"}
Cull Off ColorMask 0 ZWrite On
HLSLPROGRAM
#pragma vertex depth
#pragma fragment clipSilk
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct D{ float4 p:SV_POSITION;float a:TEXCOORD0; };
D depth(float3 p:POSITION,float4 c:COLOR){D o;o.p=TransformObjectToHClip(p);o.a=c.a;return o;}
half4 clipSilk(D i):SV_Target{clip(i.a-.9);return 0;}
ENDHLSL
}
Pass {
Tags {"LightMode"="UniversalForward"}
Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 n:TEXCOORD1;float3 w:TEXCOORD2;float4 c:COLOR;};
V vert(float3 p:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL,float4 c:COLOR){
 V o;
 p.xz+=uv.y*uv.y*float2(.072*sin(_Time.y*1.7+uv.y*4),.049*cos(_Time.y*2+uv.x*4+uv.y*6));
 o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);o.uv=uv;o.c=c;o.n=TransformObjectToWorldNormal(n);return o;
}
half4 frag(V i):SV_Target{
 if(i.c.a>.9)return half4(i.c.rgb*(.57+.64*abs(dot(normalize(i.n),normalize(float3(.65,.45,.62))))+.21*abs(i.n.y)),1);
 float t=i.uv.y;
 float rim=pow(1-saturate(abs(dot(normalize(i.n),GetWorldSpaceNormalizeViewDir(i.w)))),2);
 float u=i.uv.x*6.283185;
 float h=1-t;
 float edge=1-smoothstep(.004,.012,min(h,abs(h-.043-.016*cos(16*u))));
 float d=length(float2((frac(i.uv.x*16+.5)-.5)*.24,h-.097));
 float lace=1-smoothstep(.001,.005,abs(d-.018));
 float gleam=max(edge,lace);
 float fold=.5+.5*sin(u*11+2*t);
 float3 color=lerp(float3(1,.065,.285),float3(1.55,.55,.88),.36*fold+.48*rim+.14*(1-t));
 return half4(lerp(color,float3(1.8,.85,1.14),gleam),saturate(.31+.19*fold+.18*rim+.62*gleam));
}
ENDHLSL
}
}
}

