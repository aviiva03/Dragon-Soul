Shader "DragonSoul/Jade" {
 Properties { _FoodFlags ("Food menu flags", 2D) = "white" {} _LanternPaper ("Red lantern paper", 2D) = "white" {}  _NaturalDetail ("Natural detail", 2D) = "gray" {} _CliffStone ("Cliff stone grain", 2D) = "gray" {} _RockGrass ("Rock grass patches", 2D) = "gray" {} }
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
   #include "Natural_Surface/NaturalDetail.hlsl"
   #include "Natural_Surface/Stone_and_Grass.hlsl"
   #include "Natural_Surface/Food_Decor.hlsl"
   struct V {float4 pos:SV_POSITION; float4 col:COLOR; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float3 obj:TEXCOORD3; float3 nObj:TEXCOORD4; float4 natural:TEXCOORD5; float4 decor:TEXCOORD6;};
   V vert(float3 p:POSITION,float3 n:NORMAL,float4 c:COLOR,float4 natural:TEXCOORD2, float4 decor:TEXCOORD3) {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.normal=TransformObjectToWorldNormal(n);
    o.col=c;
    o.obj=p;
    o.nObj=n;
    o.natural=natural;
    o.decor=decor;
    return o;
   }
   float3 JadeOchreTile(float3 baseColor, float3 obj, float4 tile)
   {
    if (tile.w < 10.95 || tile.w > 11.05)
     return baseColor;
    // Soft mineral stains, small clay pores, and exposed pale material at the tile ends.
    float2 uv = obj.xz + obj.y * float2(0.39, 0.63);
    float broad = SAMPLE_TEXTURE2D(_CliffStone, sampler_CliffStone, uv * 0.67).r;
    float fine = SAMPLE_TEXTURE2D(_CliffStone, sampler_CliffStone, uv * 4.3 + float2(0.27, 0.48)).r;
    float worn = smoothstep(0.49, 0.76, broad + (fine - 0.5) * 0.30);
    float rim = smoothstep(0.72, 1.0, abs(tile.z)) * smoothstep(0.35, 0.67, fine);
    float3 pigment = lerp(baseColor, baseColor * float3(1.16, 1.24, 1.42), saturate(worn * 0.70 + rim * 0.66));
    return pigment * (0.96 + (broad - 0.5) * 0.42 + (fine - 0.5) * 0.34);
   }
   half4 frag(V i):SV_Target {
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
    float3 c=i.col.rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
    c=SRGBToLinear(c);
    #endif
    c *= JadeTerrainDetail(i.world,i.normal,i.obj,i.nObj,i.natural);
    float3 paperLight;
    c=JadeFoodDecor(c,i.decor,paperLight);
    c=JadeOchreTile(c,i.obj,i.decor);
    float diffuse=saturate(dot(normalize(i.normal),sun.direction))*sun.shadowAttenuation;
    float3 lit=c*(float3(.52,.61,.72)+diffuse*sun.color*.78);
    float glow=i.col.a*(1.9+.38*sin(_Time.y*2+i.world.y));
    return half4(lerp(lit+c*glow+paperLight,float3(.42,.54,.67),smoothstep(20,155,distance(i.world,_WorldSpaceCameraPos))*.85),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
