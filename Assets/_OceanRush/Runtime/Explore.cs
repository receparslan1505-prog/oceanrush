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
        int weather,power;
        WaveStyle breakStyle;
        bool tube;
        bool Exploring=>mode==SessionMode.Explore && selected==-4;
        string discovery="";
        float discoveryUntil;
        Mesh curlMesh;
        Transform barrel;
        const int Rows=59,Cols=25;
        readonly Vector3[] curlPoints=new Vector3[Rows*Cols];
        readonly Transform[] creatures=new Transform[3];
        readonly Transform[] rain=new Transform[48];
        string PowerName()=>power switch {
            1=>L("Mıknatıs","Magnet"),2=>L("Kalkan","Shield"),3=>L("Yavaş çekim","Slow motion"),4=>L("Denge","Balance"),5=>L("Kombo ×2","Combo ×2"),_=>L("Güç yok","No power")};
        string Animal(int i)=>i==0?L("Şişe burunlu yunus","Bottlenose dolphin"):i==1?L("Kaplumbağa","Turtle"):L("Balina","Whale");
        void ExploreMenu()
        {
            title.text=L("Keşif","Explore");
            caption.text="";
            bank.text=L("Keşif","Explore")+$"   {profile.Visited}/3    •    "+L("Dönüş","Return")+$"   {profile.Returned}/3    •    {profile.exploreDistance} m";
            string direction=rideLine==RideLine.Classic?L("Klasik","Classic"):rideLine==RideLine.OpenRight?L("Sağ kırılma","Right break"):L("Sol kırılma","Left break");
            Button(direction,.045f,.635f,.446f,.106f,()=>{rideLine=(RideLine)(((int)rideLine+1)%3);RefreshPanel();});
            Button(breakStyle==WaveStyle.Rolling?L("Yumuşak","Rolling"):breakStyle==WaveStyle.Steep?L("Dik","Steep"):L("Çift tepe","Twin"),
                .509f,.635f,.446f,.106f,()=>{breakStyle=(WaveStyle)(((int)breakStyle+1)%3);RefreshPanel();});
            Cell(0,weather switch{
                1=>L("Fırtına","Storm"),2=>L("Gece","Night"),3=>L("Gün batımı","Sunset"),
                4=>L("Kapalı","Overcast"),5=>L("Değişken hava","Dynamic sky"),_=>L("Gündüz","Day")
            },()=>{weather=(weather+1)%6;RefreshPanel();});
            Cell(1,L("Tüp dalga","Barrel")+(tube?"  +":"  –"),()=>{tube=!tube;RefreshPanel();});
            Cell(2,PowerName(),()=>{power=(power+1)%6;RefreshPanel();});
            Cell(3,L("Canlılar","Wildlife"),()=>Menu(Page.Wildlife));
            Cell(4,L("Başla","Start"),()=>PlayCourse(-4),true);
            Cell(5,L("Koy","Home"),GoHome);
            footer.text=tube?L("Ortada kal • Burnu indir, tüpte zıplama","Stay central • Hold nose down inside"):
                power switch {1=>L("Mıknatıs • 14 sn","Magnet • 14 s"),2=>L("Bir kaya veya sert iniş","One rock or hard landing"),
                4=>L("İniş hatası −9° • 10 sn","Landing error −9° • 10 s"),5=>L("Seri iniş ×2 • 8 sn","Combo landings ×2 • 8 s"),3=>L("Havada %35 daha yavaş","35% slower in air"),_=>L("Hava ve güç için dokun","Tap weather and power to cycle")};
        }
        void WildlifeMenu()
        {
            title.text=L("Canlılar","Wildlife");
            Button(L("Kaynaklar","Credits"),.69f,.752f,.27f,.083f,()=>Menu(Page.Credits));
            for(int i=0;i<2;i++)
            {
                Cell(i*2,Animal(i),null);
                string goal=i==0?L("3 kombo","3 combo"):L("2 yıldız","2 stars");
                Cell(i*2+1,(profile.discoveries&(1<<i))!=0?L("Keşfedildi","Found"):goal,null);
            }
            caption.text=Animal(2)+"  •  "+((profile.discoveries&4)!=0?L("Keşfedildi","Found"):SurfRide.WhaleMeetStart+" m");
            Cell(4,L("Hayalet","Ghost")+(profile.hideGhost?"  –":"  +"),()=>SaveOption(()=>profile.hideGhost=!profile.hideGhost));
            Cell(5,L("Geri","Back"),()=>Menu(Page.Explore));
            footer.text=L("Hayalet • En iyi kariyer sürüşün","Ghost • Best career ride per stage");
        }
        string ExploreHint()
        {
            if(motion.Landing.Fallen) return L("Düştün • Yeniden dokun","Wipeout • Tap to retry");
            if(motion.Time<discoveryUntil) return discovery;
            float z=motion.Distance%140;
            if(tube && z>=82 && z<=98)return L("Tüp çıkışı","Tube exit")+$"  {Mathf.CeilToInt(98-z)} m";
            if(tube && z>20 && z<82)
            {
                float dx=motion.Lateral-SurfMotion.TubeAxis(motion.Distance,(float)motion.Time,motion.Profile);
                if(Mathf.Abs(dx)>1.65f)return dx>0?L("← Sola dön","← Steer left"):L("Sağa dön →","Steer right →");
                if(z<40)return L("Tüp daralıyor","Tube narrows")+$"  {Mathf.CeilToInt(40-z)} m";
            }
            string state=tube && z>20 && z<98?L("Ortada kal • Burnu indir","Centre • Nose down"):
                power==2 && !motion.Shield?L("Kalkan kullanıldı","Shield spent"):PowerName()+(power==1 || power>=4?" "+Mathf.CeilToInt(motion.PowerTime)+" s":"");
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
            BuildGhost();
        }
        void ResetExplore()
        {
            motion.Barrels=Exploring && tube;
            motion.Course=motion.Profile.Traverse;
            motion.ExploreStart=Exploring;
            motion.EquipPower(Exploring?power:0);
            heard=triggered=0;
            PauseRun(false);
            discoveryUntil=0;
            Shader.SetGlobalFloat("_Weather",Exploring && weather==1?1:0);
            for(int i=0;i<rain.Length;i++) rain[i].gameObject.SetActive(Exploring && weather==1 && (!profile.eco||i<24));
            barrel.gameObject.SetActive(motion.Barrels);
            lipRoot.gameObject.SetActive(motion.Profile.Traverse);
            foreach(var c in creatures)c.gameObject.SetActive(false);
            ResetGhost();
        }
        void ExploreStep()
        {
            if(lobby || testingLegacy) return;
            float z=motion.Distance,t=(float)motion.Time,x=motion.Lateral;
            if(motion.Profile.Traverse)MoveLip(z,t);
            if(motion.Barrels)
            {
                float start=140*Mathf.Floor((z+26)/140)+40;
                for(int i=0;i<Rows;i++)
                {
                    float p=start+i,r=SurfMotion.RadiusAt(p),cx=SurfMotion.TubeAxis(p,t,motion.Profile);
                    float axisFloor=motion.Profile.Traverse?Swell.Surface(cx,p,t,motion.Profile)+.055f:0;
                    for(int j=0;j<Cols;j++)
                    {
                        float angle=Mathf.Lerp(-.79f,Mathf.PI+.79f,j/(Cols-1f));
                        float px=cx+r*Mathf.Cos(angle);
                        float floor=motion.Profile.Traverse?axisFloor:
                            Swell.Surface(px,p,t,motion.Profile)+.055f;
                        curlPoints[i*Cols+j]=new Vector3(px,floor+1.9f+r*Mathf.Sin(angle),p);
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
            TraceStep(t);
        }
    }
}
