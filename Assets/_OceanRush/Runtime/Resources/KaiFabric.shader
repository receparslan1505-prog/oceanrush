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
            float4 _SkyMix;
            float _OceanDive, _Wet, _Breeze;
            struct In {float4 mask:COLOR;float3 p:POSITION;float3 n:NORMAL;float2 rest:TEXCOORD0;};
            struct Out {half3 mask:TEXCOORD3;float4 clip:SV_POSITION;float3 n:TEXCOORD0;float2 rest:TEXCOORD1;float3 world:TEXCOORD2;};
            Out vert(In v)
            {
                Out o;
                o.world=TransformObjectToWorld(v.p);
                o.mask=v.mask.rgb;
                o.world.z-=v.mask.g*.012*_Breeze*(1+.34*sin(_Time.y*9+v.p.y*34+v.p.x*11));
                o.clip=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(v.n);
                o.rest=v.rest;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                float3 color=SAMPLE_TEXTURE2D_BIAS(_MainTex,sampler_MainTex,i.rest.xy,-.35).rgb;
                float cloth=i.mask.r, hair=i.mask.g, skin=(1-cloth)*(1-hair);
                // Suppress stray bright texels on the dark jersey and shorts.
                float jersey=cloth*i.mask.b;
                color=lerp(color,min(color,float3(.049,.086,.15)),jersey*.86);
                color=lerp(color,float3(.012,.037,.049),cloth*(1-i.mask.b)*smoothstep(.005,.04,color.r-color.g));
                color*=1.19*(1-.19*_Wet*cloth-.13*hair);
                float gloss=.018+_Wet*(.105*cloth+.042*skin+.074*hair);
                float3 n=normalize(i.n),l=normalize(float3(.57,.88,.38)),v=normalize(GetCameraPositionWS()-i.world);
                float3 lit=color*(.63+.61*saturate(dot(n,l))+.11*n.y);
                lit+=gloss*pow(saturate(dot(n,normalize(l+v))),32);
                lit+=float3(.021,.045,.056)*pow(1-saturate(abs(dot(n,v))),3);
                lit*=1-_SkyMix.z*float3(.48,.32,.15)-_SkyMix.y*.18-_SkyMix.x*float3(.02,.22,.38);
                return half4(lerp(lit,lit*float3(.23,.73,.87),saturate(_OceanDive)),1);
            }
            ENDHLSL
        }
    }
}
