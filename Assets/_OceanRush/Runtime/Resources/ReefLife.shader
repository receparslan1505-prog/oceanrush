Shader "OceanRush/ReefLife"
{
    Properties { _MainTex("Diffuse",2D)="white"{} _Leaf("Leaves",2D)="white"{} _Species("Species",Float)=0 }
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
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            TEXTURE2D(_Leaf);SAMPLER(sampler_Leaf);
            float _Species,_OceanDive,_Weather;
            float4 _SeaWind,_SkyMix;
            struct V {float3 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;half4 color:COLOR;};
            struct F {float4 clip:SV_POSITION;float3 n:TEXCOORD0;float2 uv:TEXCOORD1;float3 w:TEXCOORD2;half4 color:COLOR;};
            F vert(V i)
            {
                float3 p=i.p;
                float seed=unity_ObjectToWorld._m03*.21;
                float t=_SeaWind.z, tail=smoothstep(.02,.49,-p.z);
                float beat=t*4.1+p.z*5+seed;
                if(_Species==0 || _Species==1 || _Species==4 || _Species==11)
                {
                    p.y+=tail*.088*sin(beat*(_Species==4?.49:1));
                    p.z+=tail*.024*abs(sin(beat));
                }
                if(_Species==2 || _Species==6 || _Species==7)
                {
                    p.x+=tail*.116*sin(beat*(_Species==2?1.12:2.1));
                    p.y+=smoothstep(.07,.16,abs(p.x))*.024*sin(t*3.7+seed);
                }
                if(_Species==3 || _Species==12)p.y+=smoothstep(.16,.45,abs(p.x))*.13*sin(beat*.64);
                if(_Species==5)
                {
                    float wing=smoothstep(.09,.45,abs(p.x)+max(0,p.y+.26)*.75);
                    float a=wing*(.86+.62*sin(t*5.8+seed));
                    float2 d=float2(abs(p.x)-.085,p.y+.31);
                    p.xy=float2(sign(p.x)*(.085+cos(a)*d.x+sin(a)*d.y),-.31-sin(a)*d.x+cos(a)*d.y);
                }
                if(_Species==8 || _Species==9)
                {
                    p.xz+=p.y*p.y*.032*_SeaWind.xy;
                    p.y+=smoothstep(.58,.88,p.y)*sin(t*3.5+seed+p.z*13)*length(_SeaWind.xy)*.014;
                }
                if(_Species==13)p.xz*=1+.12*sin(beat*1.2);
                F o;o.w=TransformObjectToWorld(p);o.n=TransformObjectToWorldNormal(i.n);o.clip=TransformWorldToHClip(o.w);
                o.uv=i.uv;o.color=i.color;return o;
            }
            half4 frag(F i):SV_Target
            {
                half4 tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                if(_Species==9 && i.color.b<.998)tex=SAMPLE_TEXTURE2D(_Leaf,sampler_Leaf,i.uv);
                if(_Species==8 || _Species==9)clip(tex.a-.43);
                float3 n=normalize(i.n),v=normalize(GetCameraPositionWS()-i.w);
                if(dot(n,v)<0)n=-n;
                float3 key=normalize(float3(.6,.85,.31));
                float3 c=tex.rgb*i.color.rgb*(.49+.75*saturate(dot(n,key)));
                if(_Species<5 || _Species==6 || _Species==7 || _Species>10)
                {
                    c+=.25*pow(saturate(dot(n,normalize(v+key))),40);
                    c+=float3(.012,.086,.099)*pow(1-saturate(dot(n,v)),3);
                }
                c*=1-_SkyMix.z*float3(.76,.6,.37)-_SkyMix.y*.23-_SkyMix.x*float3(.02,.22,.38);
                if(_Species==13)c+=float3(.18,.95,.89)*(.64+.23*sin(_SeaWind.z*3+i.w.y*4));
                c=lerp(c,float3(.53,.73,.81)*(1-.76*_SkyMix.z),smoothstep(30,148,distance(i.w,GetCameraPositionWS()))*.81);
                return half4(lerp(c,c*float3(.22,.68,.83),_OceanDive),1);
            }
            ENDHLSL
        }
    }
}