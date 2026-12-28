using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    public partial class BaySave
    {
        public int visitedBuoys,returnedBuoys,exploreDistance;
        public int Visited => CountMarkers(visitedBuoys);
        public int Returned => CountMarkers(returnedBuoys);
        static int CountMarkers(int n)=>(n&1)+((n>>1)&1)+((n>>2)&1);
    }

    public sealed partial class SurfRide
    {
        Transform boat,lightHouse,beacon,lantern,returnGate;
        readonly Transform[] buoys=new Transform[3];
        Text compass;
        int compassKey=-1;
        int returning=-1;
        float returnAt,previousZ,previousX;
        static readonly float[] anchorZ={58,156,270};
        static readonly float[] anchorX={-8.4f,9,-9};
        bool Charting=>Exploring && motion.Course && !motion.Barrels;
        string Waypoint(int i)=>i==0?L("İnci sırtı","Pearl ridge"):i==1?L("Yelken burnu","Sail point"):L("Mavi resif","Blue reef");
        Transform ObjectMesh(Transform parent,string label,Shape s,Vector3 p)
        {
            var t=Sculpture(label,parent);
            t.GetComponent<MeshFilter>().sharedMesh=Keep(s,label);
            t.localPosition=p;
            return t;
        }
        void BuildHarbour()
        {
            var red=Shape.Tint("E34B27");var white=Shape.Tint("FFF7D8");var navy=Shape.Tint("143047");
            var planks=new Shape();
            void Post(Shape shape,Vector3 center,float radius,float height,Color color)
            {
                shape.Ring(center,radius,radius,color,false,12);
                shape.Ring(center+Vector3.up*height,radius,radius,color,true,12);
                shape.Ring(center+Vector3.up*height,0,0,color,true,12);
            }
            for(int i=0;i<22;i++)
            {
                var p=new Vector3(i*.37f,2.04f,0);
                var wood=Color.Lerp(Shape.Tint("855638"),Shape.Tint("D4A576"),.55f+.36f*Mathf.Sin(i*3));
                for(int j=0;j<=3;j++)
                {
                    float x=j==0 || j==3?0:.25f;
                    for(int v=0;v<4;v++)
                        planks.Point(p+new Vector3((v<2?1:-1)*x*.72f,j<2?0:.17f,(v==0 || v==3?1:-1)*x*4.7f),wood);
                    if(j>0)planks.Join(4);
                }
                if(i%5==1)for(int side=-1;side<=1;side+=2)
                {
                    var foot=p+new Vector3(0,-6,side*.9f);
                    Post(planks,foot,.112f,6.85f,navy);
                    Post(planks,foot+Vector3.up*6.6f,.124f,.12f,white);
                }
            }
            ObjectMesh(islands[0],"Landing pier",planks,new Vector3(4.3f,0,0));
            var hull=new Shape();
            hull.Ring(Vector3.down*.45f,.46f,1.5f,navy,false);
            hull.Ring(Vector3.zero,.83f,2.36f,red,true);
            hull.Ring(Vector3.up*.11f,.86f,2.42f,white,true);
            hull.Ring(Vector3.up*.48f,.94f,2.56f,white,true);
            hull.Ring(Vector3.up*.49f,0,0,navy,true);
            hull.Ring(Vector3.up*.48f,.68f,1.18f,white,false);
            hull.Ring(Vector3.up*.93f,.66f,1.06f,white,true);
            hull.Ring(Vector3.up*1.37f,.53f,.83f,navy,true);
            hull.Ring(Vector3.up*1.4f,.63f,.98f,white,true);
            hull.Ring(Vector3.up*1.47f,0,0,white,true);
            Post(hull,Vector3.up*1.44f,.026f,.8f,navy);
            boat=ObjectMesh(transform,"Harbour launch",hull,Vector3.zero);
            var tower=new Shape();
            for(int i=0;i<=10;i++)
            {
                float r=1.64f-.078f*i;
                tower.Ring(Vector3.up*(i*1.22f),r,r,i%4<2?white:red,i!=0,28);
            }
            Post(tower,Vector3.up*12.2f,1.6f,.41f,navy);
            for(int i=0;i<8;i++)
                Post(tower,new Vector3(.76f*Mathf.Cos(i*Mathf.PI/4),12.6f,.76f*Mathf.Sin(i*Mathf.PI/4)),.05f,1.6f,navy);
            tower.Ring(Vector3.up*14.2f,1.31f,1.31f,red,false);
            tower.Ring(Vector3.up*15.3f,.07f,.07f,red,true);
            lightHouse=ObjectMesh(islands[2],"Cape lighthouse",tower,new Vector3(2,5.7f,0));
            lantern=Part("Lantern",lightHouse,Vector3.up*13.37f,Vector3.one*1.35f,"FFF598");
            beacon=Group("Rotating beacon",lightHouse);
            beacon.localPosition=lantern.localPosition;
            var cone=new Shape();
            for(int i=0;i<=14;i++)
            {
                float f=i/14f;
                for(int j=0;j<12;j++)
                {
                    float a=j*Mathf.PI/6;
                    cone.Point(new Vector3(Mathf.Cos(a)*(.42f+2.1f*f),Mathf.Sin(a)*(.42f+1.5f*f),f*33),white,new Vector2(f,0));
                }
                if(i>0)cone.Join(12,true);
            }
            beacon.gameObject.AddComponent<MeshFilter>().sharedMesh=Keep(cone,"Signal sweep");
            var glow=new Material(Resources.Load<Shader>("Beacon"));owned.Add(glow);
            beacon.gameObject.AddComponent<MeshRenderer>().sharedMaterial=glow;
            for(int i=0;i<3;i++)
            {
                var marker=new Shape();
                marker.Oval(Vector3.zero,new Vector3(.43f,.52f,.43f),red);
                Post(marker,Vector3.up*.18f,.23f,.49f,white);
                Post(marker,Vector3.up*.67f,.082f,1.04f,navy);
                marker.Oval(Vector3.up*1.69f,Vector3.one*.22f,Shape.Tint("FFD432"));
                buoys[i]=ObjectMesh(transform,"Discovery buoy "+i,marker,Vector3.zero);
            }
            var ringShape=new Shape();
            for(int i=0;i<=32;i++)
            {
                float a=Mathf.PI*i/16;
                for(int j=0;j<8;j++)
                {
                    float b=j*Mathf.PI/4,r=1.72f+.09f*Mathf.Cos(b);
                    ringShape.Point(new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),.09f*Mathf.Sin(b)),Shape.Tint("43F6B5"));
                }
                if(i>0)ringShape.Join(8);
            }
            returnGate=ObjectMesh(transform,"Home channel",ringShape,Vector3.zero);
        }

        void FloatAt(Transform target,float x,float z,float yaw)
        {
            float t=(float)motion.Time;
            var p=new Vector3(x,Swell.Surface(x,z,t,motion.Profile),z);
            var tilt=Quaternion.FromToRotation(Vector3.up,Swell.Normal(x,z,t,motion.Profile));
            target.SetPositionAndRotation(p,Quaternion.Slerp(Quaternion.identity,tilt,.42f)*Quaternion.Euler(0,yaw,0));
        }
        static bool PassedGate(float x0,float z0,float x,float z,float at,float center,float radius)
        {
            if(z0>=at || z<at)return false;
            return Mathf.Abs(Mathf.Lerp(x0,x,Mathf.InverseLerp(z0,z,at))-center)<radius;
        }
        internal static Vector3 SkyMix(int preset,float t)
        {
            if(preset==2)return Vector3.forward;
            if(preset==3)return Vector3.right;
            if(preset==4)return Vector3.up;
            if(preset!=5)return Vector3.zero;
            float sunset=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3,14,t));
            float clouds=Mathf.SmoothStep(0,1,Mathf.InverseLerp(18,31,t));
            float night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(35,49,t));
            return new Vector3(sunset*(1-clouds),clouds*(1-night),night);
        }

        void Navigation(float z,float t)
        {
            float x=motion.Lateral;
            var light=SkyMix(Exploring?weather:0,t);
            Shader.SetGlobalVector("_SkyMix",new Vector4(light.x,light.y,light.z,0));
            float sail=Mathf.Repeat(t*.068f,1)*Mathf.PI*2;
            float boatZ=82+Mathf.Sin(sail)*16+296*Mathf.Floor((z+158)/296);
            boat.gameObject.SetActive(!lobby && boatZ-z<125);
            if(boat.gameObject.activeSelf)FloatAt(boat,16.45f+1.45f*Mathf.Cos(sail),boatZ,-sail*Mathf.Rad2Deg);
            beacon.localRotation=Quaternion.Euler(6,t*46,0);
            lantern.localScale=Vector3.one*(1.37f+.17f*Mathf.Cos(t*4));
            if(t==0){previousX=previousZ=0;returning=-1;returnAt=0;}
            float nearest=float.PositiveInfinity;
            int next=-1;
            for(int i=0;i<3;i++)
            {
                float at=anchorZ[i]+Reef.Period*Mathf.Floor((z-anchorZ[i]+Reef.Period-10)/Reef.Period);
                float target=anchorX[i]*motion.Profile.Side;
                bool on=Charting && at>=0 && at-z<84;
                buoys[i].gameObject.SetActive(on);
                if(!on)continue;
                FloatAt(buoys[i],target,at,0);
                if(at>=z && at-z<nearest){nearest=at-z;next=i;}
                if(!motion.Landing.Fallen && PassedGate(previousX,previousZ,x,z,at,target,2.15f))
                {
                    returning=i;returnAt=at+36;
                    profile.visitedBuoys|=1<<i;
                    discovery=Waypoint(i)+"  •  "+L("Keşfedildi","Discovered");discoveryUntil=t+1.3f;
                    Persist();
                }
            }
            if(returning>=0 && !motion.Landing.Fallen && PassedGate(previousX,previousZ,x,z,returnAt,0,1.8f))
            {
                profile.returnedBuoys|=1<<returning;
                discovery=L("Koya döndün","Back in the bay")+$"  {profile.Returned}/3";discoveryUntil=t+2.2f;
                returning=-1;Persist();
            }
            if(z>=returnAt)returning=-1;
            returnGate.gameObject.SetActive(Charting && returning>=0);
            if(returnGate.gameObject.activeSelf)
                returnGate.position=new Vector3(0,Swell.Surface(0,returnAt,t,motion.Profile)+1.1f,returnAt);
            previousX=x;previousZ=z;
            bool guide=Charting && !motion.Landing.Fallen && (returning>=0 || next>=0 && nearest<49);
            compass.transform.parent.gameObject.SetActive(guide);
            if(guide)
            {
                float dx=(returning>=0?0:anchorX[next]*motion.Profile.Side)-x;
                string arrow=dx< -1.55f?"←":dx>1.55f?"→":"↑";
                string label=returning>=0?L("Koya dön","Return"):Waypoint(next);
                float range=returning>=0?returnAt-z:nearest;
                int metres=Mathf.CeilToInt(range);
                int key=((returning>=0?3:next)*4+(dx< -1.55f?0:dx>1.55f?1:2))*1000+metres+(profile.english?100000:0);
                if(key!=compassKey){compassKey=key;compass.text=$"{arrow}   {label}    {metres} m";}
            }
        }
    }
}