Shader "DragonSoul/Jade Cloud Sea"
{
 Properties
 {
    _Clouds ("Rolling mist", 2D) = "white" {}
    _Shade ("Deep mist", Color) = (.46,.64,.73,1)
    _Light ("Pearl mist", Color) = (.87,.95,.96,1)
    _Density ("Shore density", Range(.3,1.5)) = 1
    _Drift ("Drift speed", Range(0,2)) = 1
 }
 SubShader
 {
    Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+15" }
    Pass
    {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_Clouds);
        SAMPLER(sampler_Clouds);
        CBUFFER_START(UnityPerMaterial)
        half4 _Shade, _Light;
        float _Density, _Drift;
        CBUFFER_END

        struct Varyings { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float layer:TEXCOORD1; };

        float boxDistance(float2 p, float2 center, float2 radius)
        {
            float2 d = abs(p-center)-radius;
            return max(d.x,d.y);
        }

        // Positive outside the walkable land, including the cutout below spawn.
        float coast(float2 p)
        {
            float outer = boxDistance(p,float2(-230.8,205.84),float2(125,105.44));
            return max(outer,min(p.x+134.1,159-p.y));
        }

        Varyings vert(float3 p:POSITION, float2 uv:TEXCOORD0)
        {
            Varyings o;
            float3 w = TransformObjectToWorld(p);
            float t = _Time.y * _Drift;
            float swell = sin(w.x*.25+t*.17)+sin(w.z*.34+w.x*.12-t*.14);
            // The distant banks rise against the mountains.
            w.y += swell*.26 + (uv.x*.9)*smoothstep(10,95,coast(w.xz));
            o.world=w;
            o.layer=uv.x;
            o.pos=TransformWorldToHClip(w);
            return o;
        }

        half4 frag(Varyings i):SV_Target
        {
            float2 p=i.world.xz;
            float layer=i.layer;
            float t=_Time.y*_Drift;
            float2 uv=p*.009 + layer*.018;
            float a=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,uv+float2(.0016,-.0007)*t).r;
            float b=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,uv.yx*2.7+float2(-.002,.001)*t+a*.08).r;
            float n=saturate((a*.67+b*.33-.5)*1.8+.5);
            float rim=coast(p);
            float hollow=-boxDistance(p,float2(-236.62,205.8),float2(44,40));
            float d=max(rim,hollow)+(n-.5)*5;
            float mist=smoothstep(-15+layer*.85,-3+layer*.32,d);
            float alpha=mist * saturate((1.36-layer*.17+(n-.5)*.8)*_Density);
            if(layer<.5) alpha=1;
            // Keep the tops of the low stepping stones clear.
            if(layer>4.5) alpha*=lerp(.28,.65,smoothstep(-3,12,rim));
            if(layer>.5) {
                float grazing = abs(normalize(i.world-_WorldSpaceCameraPos).y);
                alpha *= smoothstep(.001,.12,grazing);
            }
            half3 col=lerp(_Shade.rgb,_Light.rgb,saturate(.08+layer*.068+n*.52));
            float distanceFade=smoothstep(45,180,distance(i.world,_WorldSpaceCameraPos));
            col=lerp(col,unity_FogColor.rgb,distanceFade*.94);
            return half4(col,alpha);
        }
        ENDHLSL
    }
 }
}
