// Sandstone beds and dust on exposed ledges. Coordinates follow each moving island.
float3 RubyRock(float3 pos,float3 n,float pigment,float3 sand)
{
    float2 xz=pos.xz;
    float2 q=float2(dot(xz,float2(.83,.56)),pos.y);
    float warp=grain(xz*.24)+.32*grain(xz*.89);
    float h=pos.y+.39*warp+.11*grain(q*1.35);
    float beds=grain(float2(q.x*.29,h*1.35));
    float layer=grain(float2(q.x*.52,h*5.2));
    float stain=grain(float2(pos.z-.63*pos.x,pos.y)*.65);
    float dust=grain(xz*1.82+pos.y*.64);
    float tone=smoothstep(.15,.87,beds*.52+stain*.32+layer*.16);
    float3 stone=lerp(float3(.195,.082,.041),float3(.56,.292,.133),tone);
    stone*=lerp(.60,1.15,saturate(pigment));
    float bed=h*1.65+.37*stain;
    float aa=saturate(1-fwidth(bed)*1.5);
    float seam=(1-smoothstep(.012,.107,frac(bed)))*smoothstep(.21,.76,layer);
    float rim=smoothstep(.82,.99,frac(bed));
    float fissure=abs(frac(q.x*.44+.11*grain(q*1.36)+.039*h)-.5);
    float crack=(1-smoothstep(.003,.017,fissure))*smoothstep(.48,.74,stain);
    stone*=1+aa*(rim*.24-seam*.49)-.52*crack*saturate(1-fwidth(q.x)*4);
    float grains=grain(q*13.7);
    stone*=.88+.20*layer+.13*(grains-.5)*saturate(1-fwidth(q.x)*8);
    float ledge=smoothstep(.19,.89,n.y+.29*(dust-.5)+.22*(warp-.64));
    stone=lerp(stone,sand*float3(.94,.88,.79),ledge*.84);
    return stone*lerp(float3(.43,.39,.45),float3(1,1,1),smoothstep(-.78,.09,n.y));
}
