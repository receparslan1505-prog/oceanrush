using System.IO;
using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        readonly Transform[] gliders=new Transform[3];
        readonly Mesh[] wildlife=new Mesh[14];
        readonly Material[] pelage=new Material[14];
        readonly Transform[] flock=new Transform[5],jellies=new Transform[4],entrySpray=new Transform[12];
        Transform shark,ray,orca;
        int credit;
        string[] sources;
        internal static string[] CreditEntries(string text)
        {
            const string kai="Kai • Man T Pose Model - Meshy\nhttps://www.meshy.ai/\nCC-BY-4.0 (https://creativecommons.org/licenses/by/4.0/)";
            return (text.Replace("\r\n","\n").Replace('\r','\n').Trim()+"\n\n"+kai)
                .Split(new[]{"\n\n"},System.StringSplitOptions.RemoveEmptyEntries);
        }
        void Credits()
        {
            sources??=CreditEntries(Resources.Load<TextAsset>("ReefCredits").text);
            bool kai=credit==sources.Length-1;
            title.text=L("Model sahipleri","Model credits")+"  "+(credit+1)+"/"+sources.Length;
            caption.text=kai?L("Gövde sadeleştirildi, UV, iskelet ve animasyon eklendi","Body simplified, UV mapped, rigged and animated"):
                L("Geometri, doku ve hareket düzenlendi","Geometry, textures and motion adapted");
            string[] info=sources[credit].Split('\n');
            for(int i=0;i<3;i++)Button(info[i],.045f,.49f-i*.13f,.91f,.114f,null);
            Button("‹",.045f,.092f,.12f,.12f,()=>{credit=(credit+sources.Length-1)%sources.Length;RefreshPanel();});
            Button("›",.18f,.092f,.12f,.12f,()=>{credit=(credit+1)%sources.Length;RefreshPanel();});
            Button(L("Unity bildirimleri","Unity notices"),.315f,.092f,.39f,.12f,()=>{noticePage=0;Menu(Page.Notices);});
            Button(L("Geri","Back"),.72f,.092f,.235f,.12f,()=>Menu(Page.Wildlife));
            footer.text=(kai?"Meshy":"Sketchfab")+"  •  CC BY 4.0";
        }

        int noticePage;
        void PackageNotices()
        {
            const int linesPerPage=10;
            string[] lines=Resources.Load<TextAsset>("UnityNotices").text.Replace("\r","").Trim().Split('\n');
            int pages=(lines.Length+linesPerPage-1)/linesPerPage;
            int first=noticePage*linesPerPage;
            title.text=L("Unity bildirimleri","Unity notices")+$"   {noticePage+1}/{pages}";
            caption.text="Cinemachine 6.7.0   •   Universal Render Pipeline 17.7.0";
            Button(string.Join("\n",lines,first,Mathf.Min(linesPerPage,lines.Length-first)),.045f,.225f,.91f,.42f,null);
            var body=buttons[used-1].label;
            body.rectTransform.anchorMin=new Vector2(.025f,.025f);
            body.rectTransform.anchorMax=new Vector2(.975f,.975f);
            Button("‹",.045f,.092f,.215f,.12f,()=>{noticePage=(noticePage+pages-1)%pages;RefreshPanel();});
            Button("›",.275f,.092f,.215f,.12f,()=>{noticePage=(noticePage+1)%pages;RefreshPanel();});
            Button(L("Geri","Back"),.509f,.092f,.446f,.12f,()=>Menu(Page.Credits));
            footer.text=L("Üçüncü taraf yazılımları","Third-party software");
        }

        Mesh ReadAnimal(int species)
        {
            if(species>=12)return SeaShape(species);
            int id=species==11?0:species;
            using var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("ReefMesh"+id).bytes));
            var p=new Vector3[stream.ReadInt32()];
            var faces=new int[stream.ReadInt32()];
            var uv=new Vector2[p.Length];var color=new Color32[p.Length];
            for(int i=0;i<p.Length;i++)
            {
                var q=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
                uv[i]=new Vector2(stream.ReadSingle(),stream.ReadSingle());
                var c=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),255);
                if(id==3 || id==7){q.x=-q.x;q.z=-q.z;}
                if(id==8)q-=new Vector3(.23f,0,.02f);
                if(id==9)q-=new Vector3(.01f,0,.07f);
                if(species==11)
                {
                    bool patch=q.z>.235f && q.z<.365f && q.y>-.013f && q.y<.029f && Mathf.Abs(q.x)>.061f;
                    c=patch || c.r>200?new Color32(231,245,240,255):new Color32(5,11,22,255);
                    q.y*=q.y>.07f?1.63f:1.19f;
                    q.x*=1.18f;
                }
                if(species==4){q=WhaleBulk(q);c=WhaleTint(c,q.y);}
                p[i]=q;color[i]=c;
            }
            for(int i=0;i<faces.Length;i++)faces[i]=stream.ReadUInt16();
            var mesh=new Mesh{name="Marine "+species,vertices=p,triangles=faces,uv=uv,colors32=color};
            mesh.RecalculateNormals();mesh.RecalculateBounds();owned.Add(mesh);
            return mesh;
        }

        Mesh SeaShape(int id)
        {
            var s=new Shape();
            if(id==12)
            {
                for(int i=0;i<=22;i++)
                {
                    float f=i/22f;
                    float r=Mathf.Sin(f*Mathf.PI);
                    for(int k=0;k<18;k++)
                    {
                        float a=k*Mathf.PI/9;
                        s.Point(new Vector3((.025f+.55f*Mathf.Pow(r,4))*Mathf.Cos(a),.085f*r*Mathf.Sin(a),f-.5f),
                            Color.Lerp(Shape.Tint("122D42"),Shape.Tint("478E9A"),f));
                    }
                    if(i>0)s.Join(18,true);
                }
                s.Oval(new Vector3(0,0,-.66f),new Vector3(.012f,.014f,.37f),Shape.Tint("102B38"));
            }
            else
            {
                s.Oval(Vector3.zero,new Vector3(.34f,.19f,.34f),Shape.Tint("F9A9FE"));
                for(int k=0;k<7;k++)
                for(int j=0;j<=7;j++)
                {
                    float a=k*2.4f;
                    s.Ring(new Vector3(.16f*Mathf.Cos(a)+.05f*Mathf.Sin(a+j),-.065f-j*(.07f+.011f*(k%3)),.16f*Mathf.Sin(a)),
                        .019f,.018f,Shape.Tint("59CCE9"),j>0,5);
                }
            }
            return Keep(s,id==12?"Eagle ray":"Moon jelly");
        }
        Transform Specimen(string name,int id,float size)
        {
            if(!wildlife[id])
            {
                wildlife[id]=ReadAnimal(id);
                var bounds=wildlife[id].bounds;bounds.Expand(.68f);wildlife[id].bounds=bounds;
                var mat=pelage[id]=new Material(Resources.Load<Shader>("ReefLife"));
                owned.Add(mat);mat.SetFloat("_Species",id);
                if(id>0 && id<=9)mat.mainTexture=Resources.Load<Texture2D>("ReefSkin"+id);
                if(id==9)mat.SetTexture("_Leaf",Resources.Load<Texture2D>("ReefSkin10"));
            }
            var t=Group(name,transform);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=wildlife[id];
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pelage[id];
            t.localScale=Vector3.one*size;
            t.gameObject.SetActive(false);
            return t;
        }
        void BuildLife()
        {
            creatures[0]=Specimen("Pearl",0,2.42f);
            creatures[1]=Specimen("Turtle",3,1.4f);
            creatures[2]=Specimen("Whale",4,9.6f);
            BuildSpout();
            shark=Specimen("Reef shark",2,3.45f);
            ray=Specimen("Eagle ray",12,1.62f);
            orca=Specimen("Orca",11,5.4f);
            for(int i=0;i<fish.Length;i++)fish[i]=Specimen("Reef fish",6+i%2,.36f+.04f*(i%4));
            for(int i=0;i<gliders.Length;i++)
            {
                var wings=new Shape();
                for(int s=-1;s<=1;s+=2)
                {
                    wings.Oval(new Vector3(.31f*s,.02f,-.02f),new Vector3(.32f,.019f,.16f),Shape.Tint("6AD2ED"),s*14,10,s*18);
                    wings.Oval(new Vector3(.22f*s,-.03f,-.28f),new Vector3(.12f,.012f,.093f),Shape.Tint("316B94"),s*8,8,s*14);
                }
                var g=gliders[i]=Sculpture("Glide fins",fish[i*3]);
                g.GetComponent<MeshFilter>().sharedMesh=Keep(wings,"Flying fish fins");
                g.gameObject.SetActive(false);
            }
            for(int i=0;i<2;i++)fins[i]=Specimen("Spinner dolphin",1,2.05f);
            for(int i=0;i<flock.Length;i++)flock[i]=Specimen("Gull",5,.89f);
            for(int i=0;i<jellies.Length;i++)jellies[i]=Specimen("Moon jelly",13,.62f);
            for(int i=0;i<entrySpray.Length;i++)
            {
                entrySpray[i]=Part("Breach foam",transform,Vector3.zero,Vector3.one,"BCEDED");
                entrySpray[i].gameObject.SetActive(false);
            }
        }
        void PalmTree(Transform parent,Vector3 ground,int seed,float height)
        {
            var tree=Specimen("Palm",8+seed%2,height*2.23f);
            tree.SetParent(parent,false);
            tree.localPosition=ground-Vector3.up*.32f;
            tree.localRotation=Quaternion.Euler(0,137*seed,0);
            tree.gameObject.SetActive(true);
        }

        bool ClearWater(float x,float z,float radius)
        {
            if(lobby || motion.Barrels && SurfMotion.InTube(z))return false;
            if(z<motion.Distance+radius && Mathf.Abs(motion.Lateral-x)<radius+LanePad)return false;
            if(motion.Course)foreach(var r in Reef.Layout)
            {
                if(r.Roof || r.X==0 && !motion.SplitIslandAt(r.At(z)))continue;
                if(Mathf.Abs(r.At(z)-z)<r.Depth+radius && Mathf.Abs(r.X*motion.Profile.Side-x)<r.Width+radius)return false;
            }
            foreach(var c in shores)
                if(Mathf.Abs(c.x-x)<c.z*1.35f+radius && Mathf.Abs(c.y-z)<c.w*1.2f+radius)return false;
            return true;
        }
        bool Show(Transform obj,bool on,Vector3 p,Quaternion rot,float radius)
        {
            on=on && ClearWater(p.x,p.z,radius);
            if(on)
            {
                var eye=view.transform.position;
                var line=Deck.position+Vector3.up*.81f-eye;
                var delta=p-eye;
                float u=Vector3.Dot(line,delta)/Mathf.Max(.01f,line.sqrMagnitude);
                if(u<1.06f && u>0 && (delta-u*line).sqrMagnitude<(radius+.56f)*(radius+.56f))on=false;
            }
            if(obj.gameObject.activeSelf!=on)obj.gameObject.SetActive(on);
            if(on)obj.SetPositionAndRotation(p,rot);
            return on;
        }
        void Discover(int i)
        {
            if(!Exploring || (profile.discoveries&(1<<i))!=0)return;
            profile.discoveries|=1<<i;
            // The whale has its own live cue. Do not leave a timed duplicate after it dives.
            if(i!=2)
            {
                discovery=L("Keşif • ","Found • ")+Animal(i);
                discoveryUntil=(float)motion.Time+2;
            }
            Persist();
        }

        public const int DolphinComboFirst=3;
        public const int DolphinComboSecond=10;
        public const int DolphinComboThird=15;
        public const float WhaleMeetStart=180f;
        public const float WhaleMeetSpan=62f;
        public const float OrcaMeetStart=485f;
        public const float EncounterPeriod=760f;
        public const float DolphinRadius=1.28f;
        public const float DolphinSway=.37f;
        public const float LanePad=1.15f;
        public static int DolphinNeed(int index)=>index<=0?DolphinComboFirst:index==1?DolphinComboSecond:DolphinComboThird;
        public static bool DolphinCalled(int combo,int index)=>combo>=DolphinNeed(index);
        public static float DolphinSide(int index)=>index<=0?-3.15f:index==1?4.45f:-6.25f;
        public static float EncounterPass(float z,int index)=>z%EncounterPeriod-(index==0?WhaleMeetStart:OrcaMeetStart);
        public static bool MeetOpen(float z,int index)
        {
            float pass=EncounterPass(z,index);
            return pass>=0 && pass<WhaleMeetSpan;
        }
        public static bool DolphinClearsLane(int index)=>
            Mathf.Abs(DolphinSide(index))-DolphinSway>DolphinRadius+LanePad;
        void LifeStep(float dt,float x,float z,float t)
        {
            var wind=new Vector2(.88f+.29f*Mathf.Sin(t*.51f),.37f*Mathf.Cos(t*.4f))*(Exploring && weather==1?2.2f:1);
            Shader.SetGlobalVector("_SeaWind",new Vector4(wind.x,wind.y,t,0));
            float Water(float a,float b)=>Swell.Surface(a,b,t,motion.Profile);
            int seen=0;
            for(int i=0;i<3;i++)
            {
                var d=i==0?creatures[0]:fins[i-1];
                bool enabled=DolphinCalled(motion.Landing.Combo,i);
                float phase=Mathf.Repeat(t*.39f+i*.24f,1);
                float arc=phase*2-1;
                float px=x+DolphinSide(i)+DolphinSway*Mathf.Sin(t*2+i),pz=z+3+i*2;
                float elevation=1.97f-3.35f*arc*arc;
                float slope=(Water(px,pz+.6f)-Water(px,pz-.6f))/1.2f;
                bool visible=Show(d,enabled,new Vector3(px,Water(px,pz)+elevation,pz),
                    Quaternion.Euler(51*arc-15*Mathf.Clamp(slope,-1,1),7*Mathf.Cos(t*2+i),12*Mathf.Sin(t*3+i)),DolphinRadius);
                if(i==0 && visible && elevation>1)Discover(0);
                if(visible && elevation>0 && OnScreen(d.position))seen=1;
                for(int k=0;k<4;k++)
                {
                    var spray=entrySpray[i*4+k];
                    float age=(Mathf.Abs(arc)-.71f)*4.3f;
                    bool active=visible && age>=0 && age<1;
                    if(spray.gameObject.activeSelf!=active)spray.gameObject.SetActive(active);
                    if(!active)continue;
                    var point=new Vector3(px+(k%2==0?-1:1)*(.22f+age*.58f),0,pz-.46f*k);
                    point.y=Water(point.x,point.z)+age*(1-age)*2.8f;
                    spray.position=point;spray.localScale=new Vector3(.15f,.46f,.22f)*(1-age);
                }
            }
            for(int i=0;i<fish.Length;i++)
            {
                Vector3 p=shoal[i];
                if(dt==0 || p.z<z-3)p=new Vector3(x+(i%2==0?1:-1)*(.92f+i*.32f),0,z+6+i*2.2f);
                float away=1-Mathf.InverseLerp(1,7,Vector2.Distance(new Vector2(p.x,p.z),new Vector2(x,z+1)));
                float dx=away*7*(p.x>=x?1:-1)+Mathf.Sin(t*2+i);
                p.x=Mathf.Clamp(p.x+dx*dt,-13,13);p.z+=2.6f*dt;shoal[i]=p;
                float a=t*4+i*1.9f;
                bool flying=i%3==0 && away>.12f;
                if(i%3==0 && gliders[i/3].gameObject.activeSelf!=flying)gliders[i/3].gameObject.SetActive(flying);
                p.y=Water(p.x,p.z)+(flying?1.6f*away:.25f*Mathf.Sin(a)-.06f);
                Show(fish[i],!profile.eco || i<4,p,Quaternion.Euler(flying?-12:-28*Mathf.Cos(a),Mathf.Atan2(dx,2.6f)*Mathf.Rad2Deg,0),.32f);
            }
            float sx=x-5.35f+1.6f*Mathf.Sin(t*.78f),sz=z+8+2*Mathf.Sin(t*.57f);
            Show(shark,z%166<65,new Vector3(sx,Water(sx,sz)-.25f+.22f*Mathf.Sin(1.8f*t),sz),
                Quaternion.Euler(0,18*Mathf.Cos(.78f*t),6*Mathf.Sin(t)),1.87f);
            for(int i=0;i<2;i++)
            {
                float u=(i==0?1:-1)*(11.9f+1.6f*Mathf.Sin(t*.76f+i)),v=z+12+4*Mathf.Cos(t*.46f+i);
                var p=new Vector3(u,Water(u,v)+.13f*Mathf.Sin(2*t+i),v);
                if(Show(i==0?creatures[1]:ray,i==0?route.Stars>=2:!profile.eco,p,
                    Quaternion.Euler(7*Mathf.Sin(t*2),18*Mathf.Cos(t*.76f+i),0),.97f) && i==0)Discover(1);
            }
            for(int i=0;i<2;i++)
            {
                float pass=EncounterPass(z,i);
                float f=Mathf.Clamp01(pass/WhaleMeetSpan);
                float u=(i==0?-1:1)*(10+2*Mathf.Cos(f*Mathf.PI)),v=z+24-9*f;
                var p=new Vector3(u,Water(u,v)-2.25f+4.1f*Mathf.Sin(f*Mathf.PI),v);
                bool shown=Show(i==0?creatures[2]:orca,MeetOpen(z,i),p,Quaternion.Euler(-36*Mathf.Cos(f*Mathf.PI),14,0),
                    i==0?4.9f:2.8f);
                if(shown && i==1 && f>.2f && f<.85f && OnScreen(p))seen=3;
                if(i==0 && shown)SpoutStep(f,t);
            }
            NoteEncounter(seen,t);
            for(int i=0;i<flock.Length;i++)
            {
                float u=x+wind.x*3+8*Mathf.Sin(.38f*t)+i*1.7f,v=z+16+Mathf.Abs(i-2)*1.72f;
                Show(flock[i],!profile.eco || i<2,new Vector3(u,9+i*.43f+wind.y+Mathf.Sin(t*2+i)*.47f,v),
                    Quaternion.Euler(0,wind.x*14+17*Mathf.Cos(.38f*t),wind.y*18),.7f);
            }
            for(int i=0;i<jellies.Length;i++)
            {
                float u=x+4+.83f*i,v=z+5+i*1.5f;
                Show(jellies[i],Exploring && SkyMix(weather,t).z>.55f,new Vector3(u,Water(u,v)+.13f+.14f*Mathf.Sin(t*2+i),v),Quaternion.identity,.4f);
            }
        }
    }
}
