Shader "DragonSoul/Weathered" {
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass {
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   struct V {float4 pos:SV_POSITION; float4 col:COLOR; float3 world:TEXCOORD0; float3 normal:TEXCOORD1;};
   V vert(float3 p:POSITION,float3 n:NORMAL,float4 c:COLOR) {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.normal=TransformObjectToWorldNormal(n);
    o.col=c;
    return o;
   }
   half4 frag(V i):SV_Target {
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
    float3 c=i.col.rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
    c=SRGBToLinear(c);
    #endif
    // Soft tonal variation across the whole surface.
    c *= .99 + .024 * sin(dot(i.world, float3(.74, 1.15, .53)));
    float diffuse=saturate(dot(normalize(i.normal),sun.direction))*sun.shadowAttenuation;
    float3 lit=c*(float3(.52,.61,.72)+diffuse*sun.color*.78);
    float glow=i.col.a*(1.9+.38*sin(_Time.y*2+i.world.y));
    return half4(lerp(lit+c*glow,float3(.42,.54,.67),smoothstep(20,155,distance(i.world,_WorldSpaceCameraPos))*.85),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}

