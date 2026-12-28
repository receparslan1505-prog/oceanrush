using System.IO;
using UnityEngine;

namespace OceanRush
{
    // Metres in right-break space. Rendering and swept board tests share the same placements.
    internal readonly struct Reef
    {
        internal const float Period=288;
        internal readonly float X,Z,Width,Depth,Top;
        internal readonly bool Roof;
        internal Reef(float x,float z,float w,float d,float top,bool roof=false)
        {X=x;Z=z;Width=w;Depth=d;Top=top;Roof=roof;}
        internal static readonly Reef[] Layout={
            new(-10,36,4,5,5),new(10,72,3,4,6),new(0,108,2.65f,6,6),
            new(-10,144,3,6,6),new(-9,180,3,6,12),new(9,180,3,6,12),
            new(0,180,11,4,14,true),
            new(-9,234,3.5f,14,13),new(9,234,3.5f,14,13),new(0,234,12,13,15,true),
            new(10,270,3,4,5)};
        internal float At(float z)=>Z+Period*Mathf.Round((z-Z)/Period);
        internal static float Lane(float z,bool risk)
        {
            var phase=z%Period;
            float split=Mathf.SmoothStep(0,1,Mathf.Clamp01(1-Mathf.Abs(phase-108)/57));
            float bend=.92f*Mathf.Sin(phase*Mathf.PI/72);
            return Mathf.Lerp(risk?3.65f+.25f*bend:bend,risk?5:-5,split);
        }
        internal float Clearance(Vector2 a,Vector2 b,float center)
        {
            // Expand by the board footprint and sweep the full substep in ellipse space.
            var scale=new Vector2(1/(Width+.32f),1/(Depth+1));
            var origin=Vector2.Scale(a-new Vector2(X,center),scale);
            var delta=Vector2.Scale(b-a,scale);
            float t=Mathf.Clamp01(-Vector2.Dot(origin,delta)/Mathf.Max(1e-10f,delta.sqrMagnitude));
            return ((origin+delta*t).magnitude-1)*(Width+.32f);
        }
    }

    public partial struct SurfMotion
    {
        public const int ReefNearScore=75;
        internal bool ExploreStart;
        internal bool SplitIslandAt(float centre)=>!Barrels && !(ExploreStart && centre<Reef.Period);
        public const float ReefScrapeKeep=.73f;
        public int ReefBonus {get;private set;}
        public int ReefEvent {get;private set;} // 1 near, 2 scrape, 3 saved, 4 crash
        public double ReefUntil {get;private set;}
        int touching,near,spent;
        public int NearPasses=>ReefBonus/ReefNearScore;
        public bool NearReef=>(near&~spent)!=0;
        void SignalReef(int code){ReefEvent=code;ReefUntil=Time+1.1;}
        bool CheckReefs(float oldX,float previous,float y)
        {
            var a=new Vector2(oldX*Profile.Side,previous);
            var b=new Vector2(Lateral*Profile.Side,Distance);
            for(int i=0;i<Reef.Layout.Length;i++)
            {
                var r=Reef.Layout[i];
                float center=r.At(Distance);
                if(i==2 && !SplitIslandAt(center))continue;
                int bit=1<<i;
                if(center<0 || Mathf.Abs(center-Distance)>r.Depth+4)
                {
                    if((near&bit)!=0 && (spent&bit)==0){ReefBonus+=ReefNearScore;SignalReef(1);}
                    touching&=~bit;near&=~bit;spent&=~bit;
                    continue;
                }
                if((touching&bit)!=0 || (r.Roof?y+1.7f<9:y>r.Top))continue;
                float gap=r.Clearance(a,b,center);
                if(gap<-.18f)
                {
                    touching|=bit;spent|=bit;
                    if(Shield){Shield=false;SignalReef(3);continue;}
                    landing.Crash(FallCause.Rock);Speed=0;Flying=false;SignalReef(4);
                    return true;
                }
                if(gap<.12f && (spent&bit)==0)
                {
                    Speed=Mathf.Max(5,Speed*ReefScrapeKeep);spent|=bit;SignalReef(2);
                }
                else if(gap<.94f && !r.Roof)near|=bit;
            }
            return false;
        }
    }

    public sealed partial class SurfRide
    {
        readonly Transform[] shoals=new Transform[Reef.Layout.Length];
        Transform grove;
        void BuildShoals()
        {
            for(int type=0;type<2;type++)
            {
                string suffix=type==0?"02":"05";
                using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Shoal"+suffix).bytes));
                var points=new Vector3[input.ReadInt32()];
                var faces=new int[input.ReadInt32()];
                var uv=new Vector2[points.Length];
                for(int j=0;j<points.Length;j++)
                {
                    points[j]=new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                    uv[j]=new Vector2(input.ReadSingle(),input.ReadSingle());
                }
                for(int j=0;j<faces.Length;j++)faces[j]=input.ReadUInt16();
                var mesh=new Mesh{name="Bay shelf "+suffix,vertices=points,uv=uv,triangles=faces};
                mesh.RecalculateNormals();owned.Add(mesh);
                var mat=Paint("BCEE"+suffix,7.25f);
                mat.SetTexture("_Cliff",Resources.Load<Texture2D>("coast_rocks_"+suffix));
                for(int i=type;i<shoals.Length;i+=2)
                {
                    var r=Reef.Layout[i];
                    var t=shoals[i]=Group(mesh.name,transform);
                    t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                    t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
                    // The scan is a loose group of stones. Give it a continuous basalt core.
                    var core=new Shape();
                    for(int layer=0;layer<=12;layer++)
                    {
                        // Cap both ends of the stone column.
                        for(int k=0;k<36;k++)
                        {
                            float a=k*Mathf.PI/18;
                            float radial=.475f+.02f*Mathf.Sin(7*a+i)+.016f*Mathf.Sin(layer*2+3*a);
                            if(layer==0 || layer==12)radial=0;
                            float h=Mathf.Clamp01((layer-1)/10f);
                            if(r.Roof)
                            {
                                float shoulder=Mathf.Abs(Mathf.Cos(a));
                                h=.035f+.8f*h+.046f*Mathf.Sin(3*a)+.14f*(1-shoulder)*h;
                                radial*=1+.05f*Mathf.Cos(4*a);
                            }
                            else
                            {
                                radial*=1+.09f*Mathf.Sin(2*a+layer*.55f)+.065f*Mathf.Sin(4*a-layer*.2f);
                                h*=.94f+.053f*Mathf.Sin(4*a);
                            }
                            core.Point(new Vector3(radial*Mathf.Cos(a),h,radial*Mathf.Sin(a)),Color.gray);
                        }
                        if(layer>0)core.Join(36);
                    }
                    Sculpture("Basalt",t,7).GetComponent<MeshFilter>().sharedMesh=Keep(core,"Stone spine");
                    t.localScale=new Vector3(2*r.Width,r.Top-(r.Roof?9:-5),2*r.Depth);
                    t.localRotation=Quaternion.Euler(0,i%3==0?180:0,0);
                    t.gameObject.SetActive(false);
                }
            }
            grove=Group("Split island",transform);
            PalmTree(grove,new Vector3(0,4,0),7,4);
            PalmTree(grove,new Vector3(.55f,3.65f,1.3f),9,3);
        }

        void PositionShoals(float z)
        {
            for(int i=0;i<shoals.Length;i++)
            {
                var r=Reef.Layout[i];
                float at=r.Z+Reef.Period*Mathf.Floor((z-r.Z+Reef.Period-32)/Reef.Period);
                bool visible=motion.Profile.Traverse && at>=0 && at-z<(profile.eco?78:140) && (i!=2 || motion.SplitIslandAt(at));
                var t=shoals[i];
                if(t.gameObject.activeSelf!=visible)t.gameObject.SetActive(visible);
                if(i==2){grove.gameObject.SetActive(visible);grove.localPosition=Vector3.forward*at;}
                if(!visible)continue;
                t.localPosition=new Vector3(r.X*motion.Profile.Side,r.Roof?9:-5,at);
            }
        }
    }
}
