using UnityEngine;

namespace OceanRush
{
    public partial class BaySave
    {
        public int discoveries,exploreBest;
        public bool hideGhost;
    }

    public sealed partial class SurfRide
    {
        int weather=1,power;
        bool tube;
        bool Exploring=>selected==-4;
        string discovery="";
        float discoveryUntil;
        Mesh curlMesh;
        Transform barrel;
        const int Rows=59,Cols=25;
        readonly Vector3[] curlPoints=new Vector3[Rows*Cols];
        readonly Transform[] creatures=new Transform[3];
        readonly Transform[] rain=new Transform[48];
        string PowerName()=>power switch {
            1=>L("Mıknatıs","Magnet"),2=>L("Kalkan","Shield"),3=>L("Yavaş çekim","Slow motion"),_=>L("Güç yok","No power")};
        string Animal(int i)=>i==0?L("Beyaz yunus","White dolphin"):i==1?L("Kaplumbağa","Turtle"):L("Balina","Whale");
        void ExploreMenu()
        {
            title.text=L("Keşif","Explore");
            caption.text=L("60 sn • Ayrı rekor  ","60s • Separate best  ")+profile.exploreBest;
            Cell(0,weather==1?L("Fırtına","Storm"):weather==2?L("Gece","Night"):L("Gündüz","Day"),()=>{weather=(weather+1)%3;RefreshPanel();});
            Cell(1,L("Tüp dalga","Barrel")+(tube?"  +":"  –"),()=>{tube=!tube;RefreshPanel();});
            Cell(2,PowerName(),()=>{power=(power+1)%4;RefreshPanel();});
            Cell(3,L("Canlılar","Wildlife"),()=>Menu(Page.Wildlife));
            Cell(4,L("Başla","Start"),()=>PlayCourse(-4),true);
            Cell(5,L("Koy","Home"),GoHome);
            footer.text=tube?L("Ortada kal • Burnu indir, tüpte zıplama","Stay central • Hold nose down inside"):
                power switch {1=>L("Altın yıldız menzili 3 m","Gold star reach 3 m"),2=>L("Bir sert inişi kurtarır","Saves one bad landing"),
                3=>L("Havada %35 daha yavaş","35% slower in air"),_=>L("Hava ve güç için dokun","Tap weather and power to cycle")};
        }
        void WildlifeMenu()
        {
            title.text=L("Canlılar","Wildlife");
            for(int i=0;i<2;i++)
            {
                Cell(i*2,Animal(i),null);
                string goal=i==0?L("3 kombo","3 combo"):L("2 yıldız","2 stars");
                Cell(i*2+1,(profile.discoveries&(1<<i))!=0?L("Keşfedildi","Found"):goal,null);
            }
            caption.text=Animal(2)+"  •  "+((profile.discoveries&4)!=0?L("Keşfedildi","Found"):"180 m");
            Cell(4,L("Hayalet","Ghost")+(profile.hideGhost?"  –":"  +"),()=>SaveOption(()=>profile.hideGhost=!profile.hideGhost));
            Cell(5,L("Geri","Back"),()=>Menu(Page.Explore));
            footer.text=L("Hayalet • En iyi kariyer sürüşün","Ghost • Best career ride per stage");
        }
        string ExploreHint()
        {
            if(motion.Landing.Fallen) return L("Düştün • Yeniden dokun","Wipeout • Tap to retry");
            if(motion.Time<discoveryUntil) return discovery;
            float z=motion.Distance%140;
            string state=tube && z>20 && z<98?L("Ortada kal • Burnu indir","Centre • Nose down"):
                power==2 && !motion.Shield?L("Kalkan kullanıldı","Shield spent"):PowerName();
            return $"{60-(int)motion.Time} s   •   {state}   •   {Points}";
        }
        void BuildExplore()
        {
            barrel=Group("Curl",transform);
            curlMesh=new Mesh{name="Barrel"};
            owned.Add(curlMesh);curlMesh.MarkDynamic();
            curlMesh.vertices=curlPoints;
            var triangles=new int[(Rows-1)*(Cols-1)*6];
            int n=0;
            for(int i=0;i<Rows-1;i++)
            for(int j=0;j<Cols-1;j++)
            {
                int k=i*Cols+j;
                triangles[n++]=k;triangles[n++]=k+1;triangles[n++]=k+Cols;
                triangles[n++]=k+1;triangles[n++]=k+1+Cols;triangles[n++]=k+Cols;
            }
            curlMesh.triangles=triangles;
            barrel.gameObject.AddComponent<MeshFilter>().sharedMesh=curlMesh;
            barrel.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint("007F90",4);
            barrel.gameObject.SetActive(false);
            for(int i=0;i<rain.Length;i++)
            {
                rain[i]=Part("Rain",transform,Vector3.zero,new Vector3(.026f,.44f,.026f),"D0E9FF",PrimitiveType.Cube);
                rain[i].rotation=Quaternion.Euler(0,0,-18);
                rain[i].gameObject.SetActive(false);
            }
            creatures[0]=AnimalMesh("Pearl",Swimmer(1,"E7F8FF"),9,1.25f);
            creatures[1]=AnimalMesh("Turtle",SeaTurtle(),11,1);
            creatures[2]=AnimalMesh("Whale",Swimmer(2,"203B59"),9,3.9f);
            foreach(var c in creatures)c.gameObject.SetActive(false);
            BuildGhost();
        }
        void ResetExplore()
        {
            motion.Barrels=Exploring && tube;
            motion.Shield=Exploring && power==2;
            discoveryUntil=0;
            Shader.SetGlobalFloat("_Weather",Exploring?weather:0);
            for(int i=0;i<rain.Length;i++) rain[i].gameObject.SetActive(Exploring && weather==1 && (!profile.eco||i<24));
            barrel.gameObject.SetActive(motion.Barrels);
            foreach(var c in creatures)c.gameObject.SetActive(false);
            ResetGhost();
        }
        void ExploreStep()
        {
            if(lobby || testingLegacy) return;
            float z=motion.Distance,t=(float)motion.Time,x=motion.Lateral;
            if(motion.Barrels)
            {
                float start=140*Mathf.Floor((z+26)/140)+40;
                for(int i=0;i<Rows;i++)
                {
                    float p=start+i,r=SurfMotion.RadiusAt(p),cx=SurfMotion.Center(p);
                    for(int j=0;j<Cols;j++)
                    {
                        float angle=Mathf.Lerp(-.79f,Mathf.PI+.79f,j/(Cols-1f));
                        float px=cx+r*Mathf.Cos(angle);
                        curlPoints[i*Cols+j]=new Vector3(px,Swell.Surface(px,p,t,motion.Profile)+1.955f+r*Mathf.Sin(angle),p);
                    }
                }
                curlMesh.vertices=curlPoints;curlMesh.RecalculateNormals();curlMesh.RecalculateBounds();
            }
            if(Exploring && weather==1)
            for(int i=0;i<(profile.eco?24:48);i++)
            {
                float h=Mathf.Repeat(i*4.17f-t*13,10);
                rain[i].position=new Vector3(x+(i%2==0?-1:1)*(2.6f+i%7+.32f*h),h-1,z+2+i*13%17);
            }
            for(int i=0;i<3;i++)
            {
                bool visible=i==0?motion.Landing.Combo>=3:i==1?route.Stars>=2:z>=180;
                var c=creatures[i];
                if(c.gameObject.activeSelf!=visible)c.gameObject.SetActive(visible);
                if(!visible)continue;
                float a=t*(i==0?2.4f:i==1?1.6f:.94f);
                float px=x+(i==0?-2.65f:i==1?2.25f:-7.8f),pz=z+(i==0?3:i==1?5:15);
                px=Mathf.Clamp(px,-13,13);
                float y=Swell.Surface(px,pz,t,motion.Profile)+(i==0?1.9f:i==1?.19f:2.25f)*Mathf.Sin(a)+(i==1?.22f:0);
                c.SetPositionAndRotation(new Vector3(px,y,pz),Quaternion.Euler(-(i==1?9:44)*Mathf.Cos(a),i==1?-24:8,0));
                if((profile.discoveries&(1<<i))==0 && Mathf.Sin(a)>.4f && (!motion.Barrels || !SurfMotion.InTube(z)))
                {
                    profile.discoveries|=1<<i; discovery=L("Keşif • ","Found • ")+Animal(i);discoveryUntil=t+2;Persist();
                }
            }
            TraceStep(t);
        }
    }
}
