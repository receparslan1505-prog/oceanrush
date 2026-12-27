Shader "OceanRush/KaiFabric"
{
    Properties { _MainTex("Albedo",2D)="white"{} }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float _OceanDive;
            struct In {float3 p:POSITION;float3 n:NORMAL;float2 rest:TEXCOORD0;};
            struct Out {float4 clip:SV_POSITION;float3 n:TEXCOORD0;float2 rest:TEXCOORD1;float3 world:TEXCOORD2;};
            Out vert(In v)
            {
                Out o;
                o.world=TransformObjectToWorld(v.p);
                o.clip=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(v.n);
                o.rest=v.rest;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                float3 color=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,i.rest.xy,0).rgb*1.26;
                float gloss=.025;
                float3 n=normalize(i.n),l=normalize(float3(.57,.88,.38)),v=normalize(GetCameraPositionWS()-i.world);
                float3 lit=color*(.56+.66*saturate(dot(n,l))+.11*n.y);
                lit+=gloss*pow(saturate(dot(n,normalize(l+v))),32);
                lit+=float3(.021,.045,.056)*pow(1-saturate(abs(dot(n,v))),3);
                return half4(lerp(lit,lit*float3(.23,.73,.87),saturate(_OceanDive)),1);
            }
            ENDHLSL
        }
    }
}
