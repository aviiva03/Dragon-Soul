Shader "DragonSoul/Biyu" {
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-5"}
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite On
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   struct V {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 world:TEXCOORD1;float3 color:COLOR;float height:TEXCOORD2;};
   V vert(float3 p:POSITION,float3 n:NORMAL,float4 c:COLOR){
    float wave=smoothstep(.09,.60,-p.y);
    p.x+=wave*.046*sin(_Time.y*2.1+p.y*7);
    p.z+=wave*.024*cos(_Time.y*2.1+p.y*7);
    V o;o.world=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.world);
    o.height=p.y;o.normal=TransformObjectToWorldNormal(n);o.color=c.rgb;return o;
   }
   half4 frag(V i):SV_Target{
    half3 n=normalize(i.normal);
    half3 c=i.color;
    float rim=pow(1-saturate(dot(n,normalize(_WorldSpaceCameraPos-i.world))),3);
    float lit=saturate(dot(n,normalize(float3(-.5,.9,.42)))*.55+.45);
    float luminous=smoothstep(.72,.97,c.g)*smoothstep(.72,.96,c.b);
    float3 shaded=c*lerp(float3(.51,.58,.79),float3(1.05,1.04,1.04),lit);
    shaded+=float3(.39,.91,1)*rim*.48*smoothstep(.2,.8,c.b);
    shaded+=luminous*float3(.06,.12,.15)*(.85+.15*sin(_Time.y*2));
    float fade=smoothstep(.23,.66,-i.height+.012*sin(i.height*48+_Time.y*2));
    shaded=lerp(shaded,float3(.52,1,1),fade*.68);
    #ifndef UNITY_COLORSPACE_GAMMA
    shaded=pow(max(shaded,0),2.2);
    #endif
    return half4(shaded,1-.74*fade);
   }
   ENDHLSL
  }
 }
}

