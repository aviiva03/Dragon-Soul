Shader "DragonSoul/JadeMural" {
 Properties { [MainTexture] _BaseMap ("Pigment", 2D) = "white" {} }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0) {
 V o; o.pos=TransformObjectToHClip(p);o.uv=uv;return o;
 }
 half4 frag(V i):SV_Target {
 half4 pigment=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
 clip(pigment.a-.5);
 float2 p=i.uv-.5;
 pigment.rgb*=1.08-.8*dot(p,p);
 return pigment;
 }
 ENDHLSL
 }
 }
}
