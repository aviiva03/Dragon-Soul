Shader "DragonSoul/Meadow"{
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct V {float4 p:SV_POSITION; float3 w:TEXCOORD0;};
 V vert(float3 p:POSITION){V o;o.w=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.w);return o;}
 float hash(float2 p){float3 s=frac(p.xyx*.1031);s+=dot(s,s.yzx+33.33);return frac((s.x+s.y)*s.z);}
 float noise(float2 p){
    float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);
    return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
 }
 half4 frag(V i):SV_Target{
    float2 p=i.w.xz;
    float grain=noise(p*.23)*.64+noise(p*.94)*.26+noise(p*6)*.1;
    float path=abs(p.y-124.2-5.9*smoothstep(150,160,-p.x));
    float3 c=lerp(float3(.047,.16,.098),float3(.46,.59,.146),smoothstep(.2,.82,grain));
    c=lerp(c,float3(.37,.289,.147), (1-smoothstep(1,2.7,path+grain-.5)) * smoothstep(140,145,-p.x)*(1-smoothstep(173,180,-p.x)));
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
    c*=float3(.46,.57,.65)+sun.shadowAttenuation*sun.color*.67;
    return half4(lerp(c,float3(.42,.54,.67),smoothstep(20,130,distance(i.w,_WorldSpaceCameraPos))),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
