Shader "DragonSoul/Quicksand"{

SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"}
Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
V vert(float3 p:POSITION){V o;o.p=TransformObjectToHClip(p);o.uv=p.xy*2;return o;}
half4 frag(V i):SV_Target{
 float2 v=i.uv;float2 b=v*v; float edge=dot(b*b,b); float r=length(v*float2(1.43,1));
 float t=_Time.y;
 float a=atan2(v.y,v.x+.00001);
 float d=r+.07*sin(v.x*8+v.y*4)+.033*sin(5*a+r*8+t*.44)+.023*sin(3*a-r*4-t*.36);
 float f=d*49+2*a+t*3.1+sin(d*22+t);
 float wave=.5+.5*sin(f);
 float fleck=pow(saturate(sin(f*2+sin(a*17))*.5+.5),9);
 float3 c=lerp(float3(.21,.074,.026),float3(.87,.435,.155),.16+.32*saturate(d)+.21*wave+.12*fleck);
 c+=float3(.27,.18,.07)*pow(wave,6)*saturate(.6+sin(a*7+d*19));
 return half4(c,(1-smoothstep(.54+.09*sin(v.x*16+v.y*14),1,edge))*.91);
}
ENDHLSL
}}}



