#ifndef DRAGON_SOUL_NATURAL_DETAIL_INCLUDED
#define DRAGON_SOUL_NATURAL_DETAIL_INCLUDED
TEXTURE2D(_NaturalDetail);
SAMPLER(sampler_NaturalDetail);

float JadeNaturalDetail(float3 p, float3 normalOS, float4 data)
{
    // Zero axis = untouched surface, including meshes with no detail channel.
    if (dot(data.xyz, data.xyz) < .24 || data.w < .55)
        return 1.0;
    float3 n = normalize(normalOS);
    bool painted = data.w > 7.95 && data.w < 8.05;
    bool strongTimber = data.w > 9.95 && data.w < 10.05;
    if (data.w > 2.5 && !painted && !strongTimber)
    {
        float3 w = pow(abs(n), 5.0);
        w /= max(.001, w.x + w.y + w.z);
        p *= .58;
        float a = SAMPLE_TEXTURE2D(_NaturalDetail, sampler_NaturalDetail, p.zy).b;
        float b = SAMPLE_TEXTURE2D(_NaturalDetail, sampler_NaturalDetail, p.xz + .34).b;
        float c = SAMPLE_TEXTURE2D(_NaturalDetail, sampler_NaturalDetail, p.xy + .69).b;
        return 1.0 + (dot(float3(a,b,c), w) - .5) * .72;
    }
    const float3 up = float3(0,1,0);
    float3 axis = normalize(data.xyz);
    float3 u = normalize(cross(abs(axis.y) > .89 ? float3(0,0,1) : up, axis));
    float3 v = cross(axis, u);
    float y = dot(p, axis);
    float x = dot(p, u);
    float z = dot(p, v);
    float3 w = pow(abs(float3(dot(n,u), dot(n,v), dot(n,axis))), 5.0);
    w /= max(.001, w.x + w.y + w.z);
    const float2 scale = float2(1.75, .53);
    float3 a = SAMPLE_TEXTURE2D(_NaturalDetail, sampler_NaturalDetail, float2(z,y)*scale).rgb;
    float3 b = SAMPLE_TEXTURE2D(_NaturalDetail, sampler_NaturalDetail, float2(x,y)*scale + float2(.23,.41)).rgb;
    float r = length(float2(x,z)+float2(.157,.09));
    float3 c = SAMPLE_TEXTURE2D(_NaturalDetail, sampler_NaturalDetail, float2(1.45*r, .29 + atan2(z,x)*.10)).rgb;
    float wood = dot(float3(a.r,b.r,c.r),w);
    float bark = dot(float3(a.g,b.g,c.g),w);
    if (painted)
    {
        float coat = smoothstep(0.18, 0.44, wood);
        // Subdued, worn pigment: dark directional pores and a faint paint sheen.
        return 0.88 + coat * 0.12 + (wood - 0.5) * 0.86;
    }
    if (strongTimber)
        return 1.0 + (wood - 0.5) * 0.72;
    return 1.0 + (data.w > 1.5 ? (bark-.5)*.51 : (wood-.5)*.45);
}
#endif

