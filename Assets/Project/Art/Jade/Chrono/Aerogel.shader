Shader "DragonSoul/Aerogel" {
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(float3 p:POSITION,float3 n:NORMAL){V o;o.w=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);return o;}
 half4 frag(V i):SV_Target{
 float rim=pow(1-saturate(abs(dot(normalize(i.n),GetWorldSpaceNormalizeViewDir(i.w)))),2);
 float glow=.5+.5*sin(i.w.y*2.7+_Time.y);
 return half4(lerp(float3(.14,.81,1.22),float3(1.35,1.76,2),rim+.14*glow),.42+.37*rim+.09*glow);}
 ENDHLSL
 Pass {
 Tags {"LightMode"="SRPDefaultUnlit"}
 ColorMask 0 ZWrite On
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 ENDHLSL
 }
 Pass {
 Tags {"LightMode"="UniversalForward"}
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 ENDHLSL
 }
}
}
