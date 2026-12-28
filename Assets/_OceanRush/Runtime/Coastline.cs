using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        // Radius at the waterline in metres, inland taper per metre and summit height.
        static readonly Vector4[] terrain={
            new Vector4(7,10,.086f,4.8f),new Vector4(10,8,.025f,16),
            new Vector4(14,20,.056f,7),new Vector4(8,15,.04f,11)
        };
        readonly Vector4[] shores=new Vector4[4];
        readonly Transform[,] splashes=new Transform[4,12];
        static Vector3 CoastPoint(int id,float angle,float radius,float y)
        {
            var p=terrain[id];
            float z=radius*Mathf.Sin(angle);
            float x=radius*Mathf.Cos(angle)*(1+.09f*Mathf.Sin(8*z+id))+.14f*Mathf.Sin(4*z)+.09f*z;
            return new Vector3(x*p.x,y,z*p.y);
        }
        static float Peak(int id,float angle,float u)
        {
            float noise=.13f*Mathf.Sin(5*angle+id)+.08f*Mathf.Cos(8*angle-id)+.07f*Mathf.Sin(13*angle);
            return Mathf.Lerp(4.6f,terrain[id].w,Mathf.Pow(u,id==1?.49f:1.1f)+noise*4*u*(1-u));
        }
        readonly MeshFilter[] coastRenderer=new MeshFilter[4];
        readonly Mesh[] fullCoast=new Mesh[4], distantCoast=new Mesh[4];
        readonly Transform[] ledges=new Transform[4];
        void AddLedge(int id,Transform root)
        {
            string suffix=id==1?"01":"02";
            using var f=new System.IO.BinaryReader(new System.IO.MemoryStream(Resources.Load<TextAsset>("Reef"+suffix).bytes));
            var v=new Vector3[f.ReadInt32()];
            var triangles=new int[f.ReadInt32()];
            var uv=new Vector2[v.Length];
            for(int j=0;j<v.Length;j++)
            {
                v[j]=new Vector3(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
                uv[j]=new Vector2(f.ReadSingle(),f.ReadSingle());
            }
            for(int j=0;j<triangles.Length;j++)triangles[j]=f.ReadUInt16();
            // Bend the scanned strips around the same irregular contour as shore foam.
            const int arcs=3;
            var points=new Vector3[v.Length*arcs];
            var tex=new Vector2[points.Length];
            var faces=new int[triangles.Length*arcs];
            for(int part=0;part<arcs;part++)
            {
                for(int j=0;j<v.Length;j++)
                {
                    float a=part*2*Mathf.PI/arcs+v[j].x*2.23f;
                    float height=(id==1?11.7f:8.4f)*(1+.19f*Mathf.Sin(3*a+id)+.13f*Mathf.Cos(5*a));
                    float y=v[j].y*height-2.2f;
                    float radius=1-terrain[id].z*y+.045f-.32f*v[j].z;
                    points[part*v.Length+j]=CoastPoint(id,a,radius,y);
                    tex[part*v.Length+j]=uv[j];
                }
                for(int j=0;j<triangles.Length;j++)
                    faces[part*triangles.Length+j]=triangles[j]+part*v.Length;
            }
            var m=new Mesh{name="Headland "+suffix,vertices=points,uv=tex,triangles=faces};
            m.RecalculateNormals();owned.Add(m);
            var t=ledges[id]=Group(m.name,root);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
            var mat=Paint("ABCE"+suffix,7.25f);
            mat.SetTexture("_Cliff",Resources.Load<Texture2D>("coastal_cliff_"+suffix));
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
        void BuildCoast(int id,Transform root)
        {
            if(id==1||id==3)AddLedge(id,root);
            if(id==1)MakeFalls(root);
            coastRenderer[id]=Sculpture("Shore",root,7).GetComponent<MeshFilter>();
            fullCoast[id]=Keep(CoastShape(id,72,10),"Coast "+id);
            distantCoast[id]=Keep(CoastShape(id,20,4),"Distant coast "+id);
            coastRenderer[id].sharedMesh=fullCoast[id];
            for(int k=0;k<12;k++)
            {
                var drop=Part("Break spray",root,Vector3.zero,Vector3.one,"DBF8F9");
                drop.gameObject.SetActive(false);
                splashes[id,k]=drop;
            }
        }
        static Shape CoastShape(int id,int segments,int steps)
        {
            var p=terrain[id];
            Color sand=Shape.Tint("FFD397"),stone=Shape.Tint("75645C"),leaf=Shape.Tint("378253");
            bool cliff=id==1 || id==3;
            var mesh=new Shape();
            for(int ring=0;ring<=2*steps;ring++)
            {
                float u=Mathf.Max(0,ring-steps)/(float)steps;
                float h=Mathf.Lerp(-6,4.6f,ring/(float)steps);
                float radius=(1-h*p.z)*(1-u);
                for(int j=0;j<segments;j++)
                {
                    float a=2*Mathf.PI*j/segments;
                    float y=ring<=steps?h:Peak(id,a,u);
                    float relief=(.23f*Mathf.Sin(4*a+id)+.12f*Mathf.Cos(9*a+u*7))
                        *Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.2f,4.6f,h))*(1-u);
                    y+=relief*(cliff?3.2f:1.8f);
                    var c=cliff?Color.Lerp(stone,leaf,Mathf.SmoothStep(0,1,(y-4)/6)):
                        Color.Lerp(sand,leaf,Mathf.SmoothStep(0,1,(y-2.55f)/1.6f));
                    float shade=.91f+.09f*Mathf.Sin(a*11+id)+.045f*Mathf.Sin(3*h+a*18);
                    mesh.Point(CoastPoint(id,a,radius*(1+.27f*relief),y),c*shade);
                }
                if(ring>0)mesh.Join(segments);
            }
            if(steps<=4 || cliff)return mesh;
            // Broken ledges and low dune vegetation in the same draw as the island.
            for(int j=0;j<32;j++)
            {
                float a=j*2.39996f+id;
                float amp=.5f+.5f*Mathf.Sin(17*a);
                bool bush=j%3!=0 && (!cliff || j%2==0);
                float altitude=bush?3.4f:1.2f+amp*.9f;
                var at=CoastPoint(id,a,1-p.z*altitude-.045f,altitude);
                if(bush)
                {
                    float size=(.43f+.64f*amp)*(id==2?1.15f:1);
                    if(j%2==0)
                    {
                        Plant(mesh,at,size*1.42f,a,j%4==0?Shape.Tint("A7C549"):Shape.Tint("27A075"));
                        continue;
                    }
                    at=CoastPoint(id,a,1-p.z*4.15f-.11f,4.27f);
                    Plant(mesh,at,size*1.29f,a,Shape.Tint("7CBC42"));
                    for(int sprig=0;sprig<4;sprig++)
                    {
                        float turn=sprig*2.4f+j;
                        var shift=new Vector3(Mathf.Cos(turn)*.37f,.13f*sprig-.12f,Mathf.Sin(turn)*.34f);
                        var leafTint=Color.Lerp(Shape.Tint("0C4738"),Shape.Tint("8DAB2B"),(.5f+.45f*Mathf.Sin(turn*5))*.5f+sprig*.09f);
                        mesh.Oval(at+shift*size,new Vector3( .68f,.59f,.55f)*size,leafTint,turn*4,7);
                    }
                }
                else
                {
                    float h=cliff?3.6f+8*amp:1.2f+1.4f*amp;
                    float width=cliff?2.2f:1.26f;
                    var c=Color.Lerp(Shape.Tint("594F53"),Shape.Tint("A58972"),amp);
                    for(int row=0;row<6;row++)
                    {
                        float f=row*.2f;
                        float r=width*(1-.66f*f+.09f*Mathf.Sin(row+j));
                        for(int k=0;k<8;k++)
                        {
                            float theta=k*Mathf.PI*.25f;
                            float dx=Mathf.Cos(theta)*r*(1+.16f*Mathf.Sin(3*k+j));
                            float dy=-3+f*(h+2)+f*.54f*Mathf.Sin(theta+j);
                            mesh.Point(at+new Vector3(dx-.94f*f,dy,r*Mathf.Sin(theta)),c*(.69f+f*.4f));
                        }
                        if(row!=0)mesh.Join(8);
                    }
                    mesh.Ring(at+new Vector3(-.94f,h-.73f,0),0,0,c,true,8);
                }
            }
            return mesh;
        }
        void MoveCoast(int id,float distance,float time)
        {
            var root=islands[id];var p=terrain[id];
            float start=38+74*id;
            float z=start+296*Mathf.Floor((distance-start+260)/296);
            float x=(id%2==0?-1:1)*(21+p.x);
            root.position=new Vector3(x,0,z);
            shores[id]=new Vector4(x,z,p.x,p.y);
            float range=profile.eco?70:118;
            var filter=coastRenderer[id];
            bool detailed=z-distance<range+(filter.sharedMesh==fullCoast[id]?5:0);
            var desired=detailed?fullCoast[id]:distantCoast[id];
            if(filter.sharedMesh!=desired)filter.sharedMesh=desired;
            if(ledges[id] && ledges[id].gameObject.activeSelf!=detailed)ledges[id].gameObject.SetActive(detailed);
            bool near=z-distance<70 && z-distance>-22;
            for(int j=0;j<12;j++)
            {
                var drop=splashes[id,j];
                if(!near || profile.eco && j%2==1)
                {
                    if(drop.gameObject.activeSelf)drop.gameObject.SetActive(false);
                    continue;
                }
                float angle=(x<0?0:Mathf.PI)+.33f*(j/3-1.5f);
                var q=root.position+CoastPoint(id,angle,1,0);
                float h=Swell.Surface(q.x,q.z,time,motion.Profile);
                // Move the impact point along the same taper used by the water shader.
                for(int k=0;k<2;k++)
                {
                    q=root.position+CoastPoint(id,angle,1-p.z*h,0);
                    h=Swell.Surface(q.x,q.z,time,motion.Profile);
                }
                float previous=lastHeight[id,j];
                lastHeight[id,j]=h;
                if(time==0 || hitTime[id,j]>time+.16f)powerAtHit[id,j]=0;
                if(previous<=.32f && h>.32f && time>0)
                {
                    hitTime[id,j]=time+.052f*(j%3);
                    hitPoint[id,j]=q+Vector3.up*h;
                    powerAtHit[id,j]=Mathf.Clamp(.52f+3*(h-previous),.52f,1.3f);
                }
                float energy=powerAtHit[id,j];
                float age=(time-hitTime[id,j])/.72f;
                bool active=energy>0 && age>=0 && age<1;
                if(drop.gameObject.activeSelf!=active)drop.gameObject.SetActive(active);
                if(!active)continue;
                q=hitPoint[id,j];
                float size=(.18f+.26f*energy)*(1-age*.72f);
                drop.localScale=new Vector3(size,size*(1.3f+2*(1-age)),size);
                drop.position=q+new Vector3(-Mathf.Sign(x)*(.16f+age*1.1f),energy*age*(1-age)*(6+j%3),age*(j%3-1));
                drop.rotation=Quaternion.Euler(0,0,Mathf.Sign(x)*29);
            }
        }
    }
}
