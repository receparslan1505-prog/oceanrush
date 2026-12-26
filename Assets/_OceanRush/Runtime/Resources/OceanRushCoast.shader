Shader "OceanRush/Coast"
{
    Properties { _Tint("Tint", Color) = (1,1,1,1) _Mode("Layer", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint, _Rider;
                float _Mode, _Contact, _Detail;
            CBUFFER_END
            float _OceanDive;
            struct V { float4 position : POSITION; float3 normal : NORMAL; };
            struct F { float4 clip : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; };
            F Vert(V i)
            {
                F o;
                o.world=TransformObjectToWorld(i.position.xyz);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(i.normal);
                return o;
            }
            half4 Frag(F i) : SV_Target
            {
                float3 ray=normalize(i.world-_WorldSpaceCameraPos);
                float3 sun=normalize(float3(-.34,.119,.89));
                float3 horizon=float3(1,.67,.38);
                float3 n=normalize(i.normal);
                if (_Mode>1.5)
                {
                    float3 sky=lerp(horizon,float3(.045,.46,.92),smoothstep(.005,.245,ray.y));
                    float d=distance(ray,sun);
                    sky+=float3(1,.62,.21)*(.55*exp(-d*9)+2*(1-smoothstep(.037,.039,d)));
                    float a=atan2(ray.x,ray.z);
                    float ridge=.03+.026*sin(12*a)+.015*sin(29*a)+.006*sin(68*a);
                    ridge*=smoothstep(.15,.58,abs(a+.5));
                    sky=lerp(sky,float3(.077,.28,.34),.8*(1-smoothstep(ridge,ridge+.002,ray.y)));
                    return half4(lerp(sky,float3(.002,.07,.15)+.17*saturate(ray.y),_OceanDive),1);
                }
                if (_Mode<.5)
                {
                    float diffuse=saturate(dot(n,normalize(float3(.45,.88,.28))));
                    float rim=pow(1-saturate(dot(n,-ray)),3);
                    float3 tint=_Tint.rgb*(.49+.64*diffuse)+float3(.14,.084,.04)*rim;
                    return half4(lerp(tint,tint*float3(.19,.63,.9)+float3(.01,.12,.17),_OceanDive),1);
                }
                float2 p=i.world.xz;
                float t=_Rider.z;
                float curl=sin(2.4*p.x+1.8*p.y-t)+sin(3.1*p.y-1.7*t);
                float ripple=0;
                if (_Detail>.5) ripple=sin(p.y*12+curl*1.9-t*3)*sin(p.x*7.4+curl+t)*(1-smoothstep(8,22,length(p-_WorldSpaceCameraPos.xz)));
                if (_Detail>1.5) ripple+=.42*sin(p.x*16-t*4+curl)*cos(p.y*18+t*1.9)*(1-smoothstep(7,16,length(p-_WorldSpaceCameraPos.xz)));
                n=normalize(n+float3(ripple*.062,0,curl*.026));
                float fres=pow(1-saturate(dot(n,-ray)),3);
                float elevation=smoothstep(-1.7,1.55,i.world.y+.18*curl);
                float3 col=lerp(float3(.002,.055,.145),float3(.006,.65,.57),elevation);
                float3 mirrored=reflect(ray,n);
                float3 reflection=lerp(horizon,float3(.08,.49,.77),smoothstep(0,.48,mirrored.y));
                col=lerp(col,reflection,fres*.66);
                float shine=saturate(dot(reflect(ray,n),sun));
                col+=float3(1,.75,.39)*(.6*pow(shine,80)+1.5*pow(shine,500));
                float2 trail=p-_Rider.xy;
                float back=-trail.y;
                float side=abs(trail.x+.54*_Rider.w*back);
                float wake=(1-smoothstep(.03,.29,abs(side-.24-.25*back+.06*curl)))
                    *smoothstep(.0,.7,back)*(1-smoothstep(.8,4.6,back));
                float foam=smoothstep(1.22,1.65,i.world.y+.19*curl+.14*ripple);
                foam*=smoothstep(.55,1.7,length(trail));
                col=lerp(col,float3(.79,1,1),saturate(foam+wake*_Contact*(.85+.42*ripple)));
                float shadowWidth=lerp(3.5,9.0,_Contact);
                col*=1-.64*exp(-side*side*shadowWidth-back*back*1.2);
                float dist=length(i.world-_WorldSpaceCameraPos);
                col=lerp(col,float3(.22,.55,.64),smoothstep(18,125,dist));
                float3 below=float3(.004,.072,.15)+float3(.025,.43,.51)*saturate(ray.y+.09*curl+.04*ripple);
                return half4(lerp(col,below,_OceanDive),1);
            }
            ENDHLSL
        }
    }
}
