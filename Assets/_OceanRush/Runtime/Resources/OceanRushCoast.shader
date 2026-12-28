Shader "OceanRush/Coast"
{
    Properties { _Tint("Tint", Color) = (1,1,1,1) _Mode("Layer", Float) = 0
        _Panorama("Sky",2D)="white"{}
        _Amber("Sunset",2D)="white"{}
        _Cloud("Clouds",2D)="white"{}
        _Sea("Wave slopes and foam",2D)="gray"{}
        _Sand("Beach",2D)="white"{}
        _Stone("Rock",2D)="white"{}
        _Ground("Headland",2D)="white"{}
        _Cliff("Cliff",2D)="white"{}
    }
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
                float _Mode, _Contact, _Detail, _WakeSpeed;
                float4 _Coast[4];
            CBUFFER_END
            float4 _SeaWind, _ShoreWave[4], _Falls;
            float _SuitWet, _OceanDive, _RushWorld, _Weather, _LensWater;
            float4 _SkyMix;
            TEXTURE2D(_Amber); SAMPLER(sampler_Amber);
            TEXTURE2D(_Cloud); SAMPLER(sampler_Cloud);
            TEXTURE2D(_Panorama); SAMPLER(sampler_Panorama);
            TEXTURE2D(_Sea); SAMPLER(sampler_Sea);
            TEXTURE2D(_Sand); SAMPLER(sampler_Sand);
            TEXTURE2D(_Ground); SAMPLER(sampler_Ground);
            TEXTURE2D(_Stone); SAMPLER(sampler_Stone);
            TEXTURE2D(_Cliff); SAMPLER(sampler_Cliff);
            float3 daylight(float3 dir,float lod)
            {
                float2 uv=float2(.5+atan2(dir.x,dir.z)*.159155,.5+asin(clamp(dir.y,.055,.98))*.31831);
                float3 skyTex=SAMPLE_TEXTURE2D_LOD(_Panorama,sampler_Panorama,uv,lod).rgb;
                return min(1.35,sqrt(max(0,skyTex))*float3(.82,1.74,2.94));
            }
            float3 skyMap(float3 original,float3 dir,float lod)
            {
                if(_SkyMix.x+_SkyMix.y<=0)return original;
                float2 uv=float2(.5+atan2(dir.x,dir.z)*.159155,.5+asin(clamp(dir.y,.025,.995))*.31831);
                float3 amber=SAMPLE_TEXTURE2D_LOD(_Amber,sampler_Amber,uv,lod).rgb;
                float3 grey=SAMPLE_TEXTURE2D_LOD(_Cloud,sampler_Cloud,uv,lod).rgb;
                return original*(1-_SkyMix.x-_SkyMix.y)+_SkyMix.x*(amber*float3(1.32,.84,.63)+float3(.23,.055,.016))
                    +_SkyMix.y*(grey*.73+float3(.058,.1,.14));
            }
            float spark(float2 p)
            {
                float3 q=frac(floor(p).xyx*float3(.1031,.103,.0973));
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float noiseField(float2 p)
            {
                float2 f=frac(p);f=f*f*(3-2*f);
                float2 b=floor(p);
                return lerp(lerp(spark(b),spark(b+float2(1,0)),f.x),
                    lerp(spark(b+float2(0,1)),spark(b+1),f.x),f.y);
            }
            float cloudField(float2 p)
            {
                p=p*.016+float2(_Time.y*.023,.007*_Time.y);
                return smoothstep(.32,.78,.72*noiseField(p)+.28*noiseField(p*2.83));
            }
            float ridgeAt(float a,float layer)
            {
                float k=a*(7+layer*2)+layer*13+_RushWorld*8;
                float2 p=float2(k,layer*11);
                float n=noiseField(p)*.58+noiseField(p*2.8)*.25+noiseField(p*7.8)*.12+noiseField(p*18)*.05;
                return .002+(.092+.049*layer+.028*_RushWorld)*n*smoothstep(.05,.49,abs(a+.46));
            }
            struct V { float4 position : POSITION; float3 normal : NORMAL; float4 tint : COLOR; float2 uv : TEXCOORD0; };
            struct F { float4 clip : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; half4 tint : COLOR; float2 uv : TEXCOORD2; };
            F Vert(V i)
            {
                F o;
                o.tint=i.tint;o.uv=i.uv;
                float3 local=i.position.xyz;
                if(_Mode==5 && i.tint.a<.2)
                    local.x-=.018*_SuitWet*saturate(-local.x*5)*(.75+.25*sin(_Time.y*8+local.y*27));
                if(_Mode>=8)
                {
                    float phase=unity_ObjectToWorld._m03*.75+local.z*3.2;
                    float tail=smoothstep(.12,1.06,-local.z);
                    if(_Mode==8 || _Mode==10)
                        local.x+=tail*.24*sin(phase+_Time.y*(_Mode==8?4.6:10));
                    if(_Mode==9)local.y+=tail*.245*sin(phase+_Time.y*4.17);
                    if(_Mode==11)local.y+=smoothstep(.32,.8,abs(local.x))*.23*sin(phase+_Time.y*3.4);
                    if(_Mode==12)
                    {
                        float breeze=sin(_Time.y*1.55+unity_ObjectToWorld._m23*.19);
                        local.x+=local.y*local.y*.005*breeze;
                        if(i.uv.y==1)local.y+=i.uv.x*i.uv.x*.26*sin(3*_Time.y+local.x+phase);
                    }
                }
                o.world=TransformObjectToWorld(local);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(i.normal);
                return o;
            }
            half4 Frag(F i) : SV_Target
            {
                float3 ray=normalize(i.world-_WorldSpaceCameraPos);
                float lens=0;
                if(_LensWater>0)
                {
                    float2 drops=i.clip.xy/_ScreenParams.y*9;
                    drops.y+=_LensWater*.42;
                    float radius=length((frac(drops)-.5)*float2(1.17,.93));
                    lens=_LensWater*step(.73,spark(drops))*(1-smoothstep(.008,.042,abs(radius-.105)));
                }
                float3 sun=normalize(float3(-.34,.119,.89));
                float3 horizon=float3(.72,.88,.99);
                if(_RushWorld==1) horizon=float3(1,.26,.094);
                if(_RushWorld==2) horizon=float3(.94,.55,.82);
                float3 n=normalize(i.normal);
                if(_Mode==13)
                {
                    float stream=noiseField(float2(i.uv.x*23,i.uv.y*4+_SeaWind.z*4.7));
                    float mist=noiseField(i.world.zy*float2(5,1.9)+float2(0,_SeaWind.z*7));
                    float lace=smoothstep(.16,.92,stream*.59+.54*mist);
                    clip(lace+.08-abs(i.uv.x-.5)*.87);
                    float3 falls=lerp(float3(.14,.53,.63),float3(.91,1,1),saturate(lace+.43*(1-i.uv.y)));
                    return half4(falls*(1-.68*_SkyMix.z),1);
                }
                if(_Mode>4.5)
                {
                    float3 key=normalize(float3(.64,.92,.41));
                    float3 albedo=i.tint.rgb;
                    float gloss=.045;
                    if(_Mode>7.5)gloss=_Mode==12?.014:.25;
                    else if(_Mode>6.5)
                    {
                        float variation=spark(i.world.xz*17)*.085+.044*sin(i.world.y*4+i.world.x+sin(i.world.z*3));
                        if(_Mode>7.1)
                        {
                            albedo=SAMPLE_TEXTURE2D(_Cliff,sampler_Cliff,i.uv).rgb*1.34;
                            if(dot(n,ray)>0)n=-n;
                        }
                        else
                        {
                            float2 land=i.world.xz*.19;
                            float2 face=float2(abs(n.x)>abs(n.z)?i.world.z:i.world.x,i.world.y)*.16;
                            float3 sand=SAMPLE_TEXTURE2D(_Sand,sampler_Sand,land+face*.38).rgb;
                            float3 stone=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,face).rgb;
                            float3 top=SAMPLE_TEXTURE2D(_Ground,sampler_Ground,land).rgb;
                            float green=smoothstep(.025,.16,albedo.g-albedo.r);
                            green*=.38+.62*smoothstep(.22,.79,abs(n.y));
                            float beach=smoothstep(.12,.47,albedo.r-albedo.b);
                            float wet=0;
                              if(beach>.01)
                              {
                                  [unroll] for(int shoreId=0;shoreId<4;shoreId++)
                                  {
                                      float4 shore=_Coast[shoreId];
                                      float4 h=_ShoreWave[shoreId];
                                      float u=saturate(.5+(i.world.z-shore.y)/max(1,2*shore.w));
                                      float surge=lerp(lerp(h.x,h.y,saturate(u*2)),h.z,saturate(u*2-1));
                                      if(abs(i.world.z-shore.y)<shore.w*1.6)
                                          wet=1-smoothstep(surge+.07,surge+.87,i.world.y);
                                  }
                              }
                              sand*=1-wet*.42;
                              float3 rock=lerp(stone*1.5,top*1.28,smoothstep(.48,.9,abs(n.y)));
                            albedo=lerp(lerp(rock,sand*float3(1.5,1.38,1.22),beach),albedo*(.64+top*1.5),green);
                        }
                        albedo*=(.87+variation)*lerp(.62,1,smoothstep(.18,2.1,i.world.y));
                        if(_RushWorld==1) albedo*=float3(1,.64,.45);
                        if(_RushWorld==2) albedo*=float3(.79,.66,.89);
                        gloss=.006;
                          if(_Mode<7.1)gloss+=.2*(1-smoothstep(.1,1.6,i.world.y));
                    }
                    else if(_Mode>5.5)
                    {
                        gloss=.38;
                        albedo=lerp(albedo,float3(.96,.79,.43),.88*(1-smoothstep(.006,.014,abs(abs(i.uv.x)-.855))));
                    }
                    else
                    {
                        float damp=_SuitWet*(1-smoothstep(.54,.9,i.tint.a));
                        gloss+=damp*.14;
                        albedo*=1-.18*damp;
                        float weave=sin(i.uv.x*420)*sin(i.uv.y*142);
                        albedo*=1+.045*weave*(1-saturate(fwidth(i.uv.y)*80));
                    }
                    float diffuse=saturate(dot(n,key)*.78+.23);
                    float rim=pow(1-saturate(dot(n,-ray)),3);
                    float spec=pow(saturate(dot(n,normalize(key-ray))),32);
                    float3 rgb=albedo*(float3(.31,.36,.44)+float3(.88,.79,.68)*diffuse)
                        +float3(.095,.16,.19)*rim+gloss*spec;
                    rgb*=1-.24*cloudField(i.world.xz);
                    rgb*=1-_SkyMix.x*float3(.02,.32,.53)-_SkyMix.y*.25-_SkyMix.z*float3(.56,.46,.24);
                    if(_Mode>6.5)
                    {
                        float distanceFog=length(i.world-_WorldSpaceCameraPos);
                        rgb=lerp(rgb,lerp(float3(.22,.55,.64),float3(.075,.065,.18),_SkyMix.z),smoothstep(56,312,distanceFog)*.84);
                        if(_Mode==7)
                        {
                            float leafMask=smoothstep(.005,.09,albedo.g-albedo.r);
                            rgb*=1+leafMask*(noiseField(i.world.xz*8+i.world.y)-.5)*.86;
                            rgb=lerp(rgb,float3(.004,.07,.15),_OceanDive*smoothstep(5,17,distanceFog));
                        }
                    }
                    return half4(lerp(rgb,rgb*float3(.16,.52,.8)+float3(.01,.1,.16),_OceanDive),1);
                }
                if(_Mode>3.5)
                {
                    float h=i.world.y;
                    float path=i.world.z*.68+_Time.y*1.7;
                    float flow=4*h+2.8*i.world.x+sin(path)+.5*sin(1.9*path+h*1.8);
                    float vein=sin(flow)+.4*sin(3*flow+path)+.2*sin(flow*7.2-path);
                    float rim=saturate(abs(dot(n,ray)));
                    float3 wall=lerp(float3(.004,.045,.16),float3(.02,.62,.73),saturate(.18+.54*rim+.12*vein));
                    float froth=SAMPLE_TEXTURE2D(_Sea,sampler_Sea,float2(path*.21,h*.23-_Time.y*.3)).b;
                    wall=lerp(wall,float3(.69,.96,.98),smoothstep(.34,.74,froth+.15*vein));
                    wall+=float3(.12,.36,.34)*smoothstep(.86,1.6,vein);
                    wall=lerp(wall,float3(.47,.92,.95),.7*(1-smoothstep(.15,1.6,h+.26*vein)));
                    if(_Mode>4.1)wall=lerp(wall,float3(.82,.98,1),.49+.4*froth);
                    wall*=1-_SkyMix.x*float3(.02,.31,.49)-_SkyMix.y*.21-_SkyMix.z*float3(.48,.39,.11);
                    return half4(wall,1);
                }
                if(_Mode>2.5)
                {
                    clip(frac((i.clip.x+2*i.clip.y)*.25)-.45);
                    return half4(.08,.95,1,1);
                }
                if (_Mode>1.5)
                {
                    float3 sky=lerp(horizon,float3(.045,.46,.92),smoothstep(.005,.245,ray.y));
                    if(_RushWorld==1) sky=lerp(horizon,float3(.25,.059,.36),smoothstep(.01,.29,ray.y));
                    if(_RushWorld==2) sky=lerp(horizon,float3(.138,.47,.83),smoothstep(.01,.29,ray.y));
                    if(_Weather==0 && _RushWorld==0)
                        sky=lerp(sky,daylight(ray,0),.69*smoothstep(.02,.125,ray.y));
                    float d=distance(ray,sun);
                    sky+=float3(1,.62,.21)*(.55*exp(-d*9)+2*(1-smoothstep(.037,.039,d)));
                    sky=skyMap(sky,ray,0);
                    if(_Weather==1)
                    {
                        float cloud=sin(ray.x*12+_Time.y*.25)+sin(ray.y*42+ray.x*19)+.35*sin(ray.x*41+ray.y*57);
                        sky=lerp(float3(.51,.67,.75),float3(.035,.074,.16),smoothstep(.0,.29,ray.y+.037*cloud));
                    }
                    if(_SkyMix.z>0)
                    {
                        float2 uv=ray.xy*138;
                        float star=step(.974,spark(uv))*(1-smoothstep(.025,.16,length(frac(uv)-.5)));
                        float3 night=lerp(float3(.21,.12,.46),float3(.009,.014,.081),smoothstep(0,.22,ray.y));
                        night+=star*.94+float3(.55,.82,1)*(.45*exp(-d*14)+1-smoothstep(.031,.034,d));
                        sky=lerp(sky,night,_SkyMix.z);
                    }
                    if(_Weather<1.5 && ray.y>.008)
                    {
                        float2 cp=_WorldSpaceCameraPos.xz+ray.xz*(19/max(.06,ray.y));
                        float cloud=cloudField(cp)*smoothstep(.016,.12,ray.y);
                        sky=lerp(sky,_Weather==1?float3(.16,.22,.29):lerp(horizon,1,.82),cloud*(_Weather==0?.23:.73)*(1-_SkyMix.z));
                    }
                    if(ray.y<.32)
                    {
                        float a=atan2(ray.x,ray.z);
                        [unroll] for(int layer=2;layer>=0;layer--)
                        {
                            float angle=a+dot(_WorldSpaceCameraPos.xz,float2(ray.z,-ray.x))/(280+layer*660);
                            float ridge=ridgeAt(angle,layer);
                            ridge+=.016*smoothstep(.02,.09,ridge)*noiseField(float2(angle*91,layer*19));
                            float haze=saturate(.085+.25*layer+.17*(1-smoothstep(.01,.13,ray.y))+(_Weather==1?.13:0));
                            float3 rock=lerp(float3(.024,.132,.123),float3(.17,.25,.28),smoothstep(.01,.105,ray.y));
                            rock*=.64+.58*noiseField(float2(angle*74+ray.y*25,ray.y*11));
                            if(_RushWorld==1)rock*=float3(1.7,.62,.89);
                            if(_RushWorld==2)rock*=float3(.75,.75,1.54);
                            rock*=1-_SkyMix.z*.72;
                            sky=lerp(sky,lerp(rock,sky,haze),1-smoothstep(ridge-.001,ridge+.001,ray.y));
                        }
                    }
                    return half4(lens*.55+lerp(sky,float3(.002,.07,.15)+.17*saturate(ray.y),_OceanDive),1);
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
                float3 waveN=n;
                float range=length(p-_WorldSpaceCameraPos.xz);
                float3 a=SAMPLE_TEXTURE2D(_Sea,sampler_Sea,p*.069+float2(.018,-.054)*t).rgb;
                float3 b=a;
                if(_Detail>.5)b=SAMPLE_TEXTURE2D(_Sea,sampler_Sea,p.yx*.153+float2(-.061,.024)*t+a.xy*.025).rgb;
                float2 chop=(a.xy-.5)*.42+(b.yx-.5)*.19;
                chop*=1-smoothstep(16,78,range);
                n=normalize(n+float3(chop.x+.012*ripple,0,chop.y+.012*curl));
                float fres=pow(1-saturate(dot(n,-ray)),3);
                float elevation=smoothstep(-1.7,1.55,i.world.y+.18*curl);
                float3 col=lerp(float3(.002,.035,.106),float3(.004,.42,.38),elevation);
                if(_RushWorld==1) col=lerp(float3(.04,.022,.13),float3(.61,.14,.115),elevation);
                if(_RushWorld==2) col=lerp(float3(.024,.042,.33),float3(.04,.89,.84),elevation);
                float3 mirrored=reflect(ray,n);
                float3 reflection=lerp(horizon,float3(.08,.49,.77),smoothstep(0,.48,mirrored.y));
                if(_Weather==0 && _RushWorld==0)
                {
                    if(_Detail>.5) reflection=lerp(reflection,daylight(mirrored,2.0),.76);
                    float transmission=pow(saturate(dot(-ray,sun)),4)*smoothstep(.3,2.4,i.world.y);
                    col=lerp(float3(.002,.036,.084),float3(.004,.33,.31),elevation);
                    col+=float3(.015,.29,.19)*transmission;
                }
                reflection=skyMap(reflection,mirrored,2);
                col=lerp(col,reflection,.04+fres*.77);
                col=lerp(col,col*float3(1.18,.53,.58)+float3(.112,.024,.016),_SkyMix.x);
                col=lerp(col,col*float3(.58,.7,.74)+.027,_SkyMix.y);
                float shine=saturate(dot(reflect(ray,n),sun));
                float shade=cloudField(p);
                col*=1-.26*shade;
                col+=float3(1,.81,.54)*(.29*pow(shine,58)+1.32*pow(shine,480))*(1-.73*shade)*(_Weather==1?.12:.89);
                if(_Detail>.5)
                {
                    float small=sin(p.x*16+p.y*8+t+2*curl)*sin(p.y*14-t*3+curl);
                    float glints=pow(saturate(shine+.034*small),112);
                    col+=float3(1,.91,.72)*glints*(.24+.22*small)*(1-shade);
                    col*=1+.052*small*(1-smoothstep(5,28,length(p-_WorldSpaceCameraPos.xz)));
                }
                float2 trail=p-_Rider.xy;
                float back=-trail.y;
                float side=abs(trail.x+.54*_Rider.w*back);
                float wake=(1-smoothstep(.03,.29,abs(side-.24-.25*back+.06*curl)))
                    *smoothstep(.0,.7,back)*(1-smoothstep(.65,2.4+_WakeSpeed*.34,back));
                float bubbles=saturate(1.9*a.b+1.45*b.b);
                float slope=length(waveN.xz);
                float crest=smoothstep(.91,2.32,i.world.y+.35*waveN.z+.3*bubbles);
                float breaker=crest*(.36+.64*smoothstep(.06,.48,slope));
                float foam=smoothstep(.63,1.32,breaker+.65*bubbles)*smoothstep(.45,1.35,length(trail));
                float wash=(1-smoothstep(.03,.36+.23*max(back,0),side))*smoothstep(.1,.8,back)
                    *(1-smoothstep(1,3.8+_WakeSpeed*.34,back));
                wake=saturate(wake*(.39+.83*bubbles)+wash*bubbles*bubbles*.69)*_Contact;
                col=lerp(col,float3(.75,.96,.98),saturate(foam*(.61+.39*bubbles)+wake));
                if(_Weather==1) col=col*float3(.6,.72,.88)+.08*foam;
                if(_SkyMix.z>0)
                {
                    float2 grid=p*3+float2(sin(t+p.y),cos(t+p.x))*.26;
                    float glow=step(.79,spark(grid))*(1-smoothstep(.02,.24,length(frac(grid)-.5)));
                    float clear=smoothstep(1.6,3.1,abs(trail.x));
                    col=lerp(col,col*float3(.27,.39,.69)+float3(.01,.03,.13)
                        +float3(.03,.94,.83)*(glow*clear*(1-smoothstep(8,22,length(trail)))+.68*wake+.14*foam),_SkyMix.z);
                }
                // Refract the camera ray through a shallow shelf to a sand and coral bed.
                float shelf=1-smoothstep(15,28,abs(p.x));
                float depth=max(.45,8.2-shelf*(1+abs(p.x)*.41)+1.24*sin(p.y*.13)+i.world.y*.38);
                if(depth<6 && _SkyMix.z<1 && _Detail>.5)
                {
                    float3 v=refract(ray,n,.752);
                    float2 bed=p+v.xz*depth/max(.19,-v.y);
                    float coral=smoothstep(.55,.76,noiseField(bed*.91)+.14*noiseField(bed*5));
                    float caustic=1-smoothstep(.02,.26,abs(sin(bed.x*3+t)+sin(bed.y*4-t*.53)+.45*sin(dot(bed,float2(7,4)))));
                    float colony=noiseField(bed*.48);
                    float3 branches=lerp(float3(.35,.046,.12),float3(.97,.37,.13),colony);
                    float3 sand=lerp(float3(.84,.76,.56),branches,coral);
                    sand*=.52+SAMPLE_TEXTURE2D(_Sand,sampler_Sand,bed*.19).rgb;
                    float3 shallow=sand*exp(-depth*float3(.61,.18,.15))+float3(.009,.29,.28)+caustic*.14;
                    col=lerp(col,shallow,(1-_SkyMix.z)*(1-fres)*(1-smoothstep(.8,6,depth))*.74);
                }
                if(abs(p.x)>13)
                {
                    // The four shoreline bands never overlap along the route.
                    [unroll] for(int k=0;k<4;k++)
                    {
                        float4 coast=_Coast[k];
                        if(abs(p.y-coast.y)<coast.w*1.58 && abs(p.x-coast.x)<coast.z*1.75)
                        {
                            float2 q=(p-coast.xy)/max(coast.zw,.01);
                            q.x=(q.x-.14*sin(q.y*4)-.09*q.y)/(1+.09*sin(8*q.y+k));
                            float slope=k==0?.086:k==1?.025:k==2?.056:.04;
                            float edge=(length(q)-1+slope*i.world.y)*coast.z;
                            clip(edge+.24);
                            float4 wave=_ShoreWave[k];
                            float u=saturate(.5+.5*q.y);
                            float runup=lerp(lerp(wave.x,wave.y,saturate(u*2)),wave.z,saturate(u*2-1));
                            float foamLine=1-smoothstep(.24,2.12+.31*curl+.21*runup,edge);
                            float surge=.21+.74*bubbles+.22*sin(8*edge-4*t+curl);
                            col=lerp(col,float3(.82,1,.99),saturate(foamLine*surge+.48*(1-smoothstep(.1,.46,edge))));
                        }
                    }
                }
                float shadowWidth=lerp(3.5,9.0,_Contact);
                col*=1-.64*exp(-side*side*shadowWidth-back*back*1.2);
                float dist=length(i.world-_WorldSpaceCameraPos);
                col=lerp(col,lerp(lerp(float3(.07,.26,.34),horizon,.21),float3(.085,.08,.24),_SkyMix.z),.78*smoothstep(46,192,dist));
                float2 delta=p-_Falls.xy;
                float plunge=length(delta);
                float current=abs(p.x-(_Falls.z+1.6*sin(p.y*.17)));
                if(current<2 && abs(delta.y)<18)
                {
                    float marks=smoothstep(.64,.98,sin(p.y*2.3+current*1.9-t*6+curl*.14));
                    col=lerp(col,float3(.32,1,.89),marks*(1-smoothstep(.3,2,current))*.55);
                }
                col=lerp(col,float3(.76,.99,1),saturate(1-plunge*.22)*(.56+.35*bubbles+.18*sin(plunge*8-t*6+curl*3)));
                float3 below=float3(.004,.072,.15)+float3(.025,.43,.51)*saturate(ray.y+.09*curl+.04*ripple);
                if(_OceanDive>0)
                {
                    float beams=pow(saturate(.5+.5*sin(ray.x*36+ray.y*9+_Time.y*1.4)),6);
                    float shafts=pow(saturate(.5+.5*sin(ray.x*19+ray.z*27+_Time.y*.67)),4);
                      below+=float3(.06,.29,.31)*(beams+.56*shafts)*saturate(.6+ray.y);
                      below+=float3(.01,.12,.13)*pow(saturate(1-abs(curl*.68+ripple)),7);
                }
                return half4(lens*.62+lerp(col,below,_OceanDive),1);
            }
            ENDHLSL
        }
    }
}
