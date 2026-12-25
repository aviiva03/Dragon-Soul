#ifndef DRAGON_SOUL_STONE_GRASS_INCLUDED
#define DRAGON_SOUL_STONE_GRASS_INCLUDED
   TEXTURE2D(_CliffStone);
   SAMPLER(sampler_CliffStone);
   float JadeCliffDetail(float3 p, float3 normalOS, float cameraDistance)
   {
    float3 w = pow(abs(normalize(normalOS)), 6.0);
    w /= max(0.001, w.x + w.y + w.z);
    // Triplanar projection: fixed at a common world scale, no UV seams.
    float3 q = p * 0.22;
    float x = SAMPLE_TEXTURE2D(_CliffStone, sampler_CliffStone, q.zy).r;
    float y = SAMPLE_TEXTURE2D(_CliffStone, sampler_CliffStone, q.xz + float2(0.31, 0.47)).r;
    float z = SAMPLE_TEXTURE2D(_CliffStone, sampler_CliffStone, q.xy + float2(0.62, 0.23)).r;
    float stone = dot(float3(x, y, z), w) - 0.5;
    return 1.0 + stone * 0.60 * (1.0 - smoothstep(45.0, 130.0, cameraDistance));
   }

   TEXTURE2D(_RockGrass);
   SAMPLER(sampler_RockGrass);
   float JadeRockGrassDetail(float3 world, float cameraDistance)
   {
    float2 p = world.xz;
    float broad = SAMPLE_TEXTURE2D(_RockGrass, sampler_RockGrass, p * 0.22).r - 0.5;
    float small = SAMPLE_TEXTURE2D(_RockGrass, sampler_RockGrass, p * 0.92 + float2(0.47, 0.31)).r - 0.5;
    return 1.0 + (broad * 0.72 + small * 0.33) * (1.0 - smoothstep(25.0, 115.0, cameraDistance));
   }
   float JadeTerrainDetail(float3 world,float3 normalWS,float3 obj,float3 normalOS,float4 data)
   {
    if (data.w > 8.95 && data.w < 9.05)
    {
     float d = distance(world, _WorldSpaceCameraPos);
     float broad = JadeCliffDetail(world, normalWS, d);
     float chips = JadeCliffDetail(world * 3.6 + float3(0.15, 0.41, 0.27), normalWS, d);
     return 1.0 + (broad - 1.0) * 0.35 + (chips - 1.0) * 1.05;
    }
    if (data.w > 4.95 && data.w < 5.05 && data.z > 0.99)
     return JadeRockGrassDetail(world,distance(world,_WorldSpaceCameraPos));
    if (data.w > 3.5 && data.w < 4.05)
     return JadeCliffDetail(world,normalWS,distance(world,_WorldSpaceCameraPos));
    return JadeNaturalDetail(obj,normalOS,data);
   }
#endif
