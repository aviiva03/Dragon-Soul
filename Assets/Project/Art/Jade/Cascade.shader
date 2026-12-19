Shader "DragonSoul/Jade Cascade" {
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1;};
   V vert(float3 p:POSITION,float2 uv:TEXCOORD0) {
    V o;o.uv=uv;
    p.x+=sin(uv.y*8-_Time.y*1.6)*.075*uv.y;
    o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);return o;
   }
   float hash(float2 p){float3 s=frac(p.xyx*.1031);s+=dot(s,s.yzx+33.33);return frac((s.x+s.y)*s.z);}
   float noise(float2 p){
    float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);
    return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
   }
   half4 frag(V i):SV_Target{
    float t=_Time.y;
    float y=i.uv.y;
    float x=frac(i.uv.x);
    float edge=abs(x*2-1);
    float2 flow=float2(i.uv.x*21,y*6-t*2.7);
    float mist=noise(float2(i.uv.x*6+t*.36,y*8-t*.65));
    if(i.uv.x>4) {
     float a=pow(saturate(1-edge*edge-(y-.66)*(y-.66)*7),2)*(.09+mist*.33);
     return half4(.66,.93,1,a);
    }
    float stream=noise(flow)*.7+noise(flow*float2(2.4,.51))*.3;
    float foam=smoothstep(.58,.8,stream+.14*edge)+.24*(1-smoothstep(.03,.16,y));
    float3 c=lerp(float3(.063,.53,.66),float3(.84,1,1),saturate(foam+stream*.25+y*.28));
    float a=(1-smoothstep(.38,1,y+.22*(.5-stream)))*(1-smoothstep(.69,1,edge+mist*.12));
    a*=lerp(.72,.99,foam)*smoothstep(.09,.43,stream+.18-y*.28);
    return half4(c,a);
   }
   ENDHLSL
  }
 }
}
