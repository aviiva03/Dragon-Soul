Shader "DragonSoul/TeaHousePaper" {
 Properties { _FoodFlags ("Food menu flags", 2D) = "white" {} _LanternPaper ("Red lantern paper", 2D) = "white" {}  _CliffStone ("Cliff stone grain", 2D) = "gray" {} _RockGrass ("Rock grass patches", 2D) = "gray" {}  _NaturalDetail ("Natural detail", 2D) = "gray" {}  _InkMap ("Paper lettering", 2D) = "white" {} }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass {
   Cull Off
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_InkMap);
   SAMPLER(sampler_InkMap);
   #include "../../Natural_Surface/NaturalDetail.hlsl"
   #include "../../Natural_Surface/Stone_and_Grass.hlsl"
   #include "../../Natural_Surface/Food_Decor.hlsl"
   struct V {float4 pos:SV_POSITION; float4 col:COLOR; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float3 obj:TEXCOORD3; float3 nObj:TEXCOORD4; float4 natural:TEXCOORD5; float4 decor:TEXCOORD6; float2 uv:TEXCOORD2;};
   V vert(float3 p:POSITION,float3 n:NORMAL,float4 c:COLOR,float2 uv:TEXCOORD0,float4 natural:TEXCOORD2, float4 decor:TEXCOORD3) {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.normal=TransformObjectToWorldNormal(n);
    o.col=c;
    o.obj=p;
    o.nObj=n;
    o.natural=natural;
    o.decor=decor;
    o.uv=uv;
    return o;
   }
   half4 frag(V i):SV_Target {
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
    float3 c=i.col.rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
    c=SRGBToLinear(c);
    #endif
    half ink = SAMPLE_TEXTURE2D(_InkMap,sampler_InkMap,i.uv).r;
    c *= lerp(1, max(.035,ink), step(.5,i.col.a));
    c *= JadeTerrainDetail(i.world,i.normal,i.obj,i.nObj,i.natural);
    float3 paperLight;
    c=JadeFoodDecor(c,i.decor,paperLight);
    float diffuse=saturate(dot(normalize(i.normal),sun.direction))*sun.shadowAttenuation;
    float3 lit=c*(float3(.52,.61,.72)+diffuse*sun.color*.78);
    float glow=0;
    return half4(lerp(lit+c*glow+paperLight,float3(.42,.54,.67),smoothstep(20,155,distance(i.world,_WorldSpaceCameraPos))*.85),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
