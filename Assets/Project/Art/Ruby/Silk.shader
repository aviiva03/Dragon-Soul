Shader "DragonSoul/RubySilk" {
Properties{_Color("Tint",Color)=(1,.72,.3,1) _Flow("Sand",Float)=1}
SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
Pass{Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _Color;float _Flow;
struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;float3 n:TEXCOORD2;float fog:TEXCOORD3;};
V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0){
 V o;o.w=TransformObjectToWorld(p);o.n=TransformObjectToWorldNormal(n);o.uv=uv;
 o.w.x+=sin(_Time.y*.95+o.w.y*.42+o.w.z*.17)*uv.y*.64*_Flow;
 o.pos=TransformWorldToHClip(o.w);o.fog=ComputeFogFactor(o.pos.z);return o;}
float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
float grain(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
half4 frag(V i):SV_Target{
 float t=_Time.y;float u=i.uv.x,v=i.uv.y;
 if(_Flow<.5){float rim=pow(1-abs(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w))),2);
 return half4(_Color.rgb*(1.15+rim*2),_Color.a*(.55+rim*.43+.12*sin(5*i.w.y-t*3)));}
 float f=grain(float2(u*19,v*4-t*.9)),h=grain(float2(u*79,v*14-t*5));
 float a=smoothstep(.02,.24,min(u,1-u)+.16*f-.067)*(1-smoothstep(.42,1,v+.16*h-.08))*(.33+.52*f+.21*h);
 return half4(MixFog(lerp(float3(.82,.36,.11),float3(1.46,1.04,.49),.8*f+.32*h),i.fog),a*_Color.a);}
ENDHLSL
}}}
