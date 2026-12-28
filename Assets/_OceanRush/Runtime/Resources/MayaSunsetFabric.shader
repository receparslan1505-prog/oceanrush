Shader "OceanRush/MayaSunsetFabric"
{
    Properties { _MainTex("Sunset atlas",2D)="white"{} }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _SkyMix;
            float _OceanDive, _SuitWet;
            struct In {float3 position:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0;};
            struct Out {float4 clip:SV_POSITION; half3 normal:TEXCOORD0; float2 uv:TEXCOORD1; half3 eye:TEXCOORD2;};
            Out vert(In input)
            {
                Out o;
                float3 p=TransformObjectToWorld(input.position);
                o.clip=TransformWorldToHClip(p);
                o.normal=TransformObjectToWorldNormal(input.normal);
                o.uv=input.uv;
                o.eye=GetWorldSpaceNormalizeViewDir(p);
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                half3 base=SAMPLE_TEXTURE2D_BIAS(_MainTex,sampler_MainTex,i.uv,-.45).rgb;
                half3 n=normalize(i.normal),v=normalize(i.eye);
                half3 l=normalize(half3(.57,.88,.38));
                half diffuse=saturate(.25+.75*dot(n,l));
                half3 fill=lerp(half3(.36,.35,.42),half3(.6,.64,.7),n.y*.5+.5);
                half3 color=base*(fill+diffuse*half3(.74,.66,.58));
                half rim=pow(1-saturate(dot(n,v)),3);
                half gloss=pow(saturate(dot(n,normalize(v+l))),38);
                color+=half3(.045,.084,.11)*rim+(.014+.036*_SuitWet)*gloss;
                color*=1-_SkyMix.z*half3(.48,.32,.15)-_SkyMix.y*.18-_SkyMix.x*half3(.02,.22,.38);
                return half4(lerp(color,color*half3(.23,.73,.87),saturate(_OceanDive)),1);
            }
            ENDHLSL
        }
    }
}
