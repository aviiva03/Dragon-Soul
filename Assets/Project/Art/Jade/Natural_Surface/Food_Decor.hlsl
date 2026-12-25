#ifndef DRAGON_SOUL_FOOD_DECOR_INCLUDED
#define DRAGON_SOUL_FOOD_DECOR_INCLUDED
TEXTURE2D(_FoodFlags);
SAMPLER(sampler_FoodFlags);
TEXTURE2D(_LanternPaper);
SAMPLER(sampler_LanternPaper);

float3 JadeFoodDecor(float3 baseColor, float4 decor, out float3 paperLight)
{
    paperLight = 0;
    if (decor.w > 6.95 && decor.w < 7.05)
    {
        float angle = atan2(decor.z, decor.x) * 0.15915494 + 0.5;
        float height = saturate(0.5 + 0.5 * decor.y);
        float3 paper = SAMPLE_TEXTURE2D(_LanternPaper, sampler_LanternPaper, float2(angle, height)).rgb;
        paperLight = paper * (0.20 * smoothstep(0.0, 0.23, height) * (1.0 - smoothstep(0.74, 1.0, height)));
        return paper;
    }
    if (decor.w > 5.95 && decor.w < 6.05)
        return SAMPLE_TEXTURE2D(_FoodFlags, sampler_FoodFlags, decor.xy).rgb;
    return baseColor;
}
#endif
