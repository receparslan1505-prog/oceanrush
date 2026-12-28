using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace OceanRush
{
    [Serializable] public class BayGoal { public string kind; public int count; }
    [Serializable] public class BayLevel
    {
        public string title,hint,titleEn,hintEn;
        public WaveStyle style;
        public int seed,seconds;
        public float width;
        public BayGoal[] goals;
    }
    [Serializable] public class BayCatalog
    {
        public BayLevel[] levels;
        public static BayLevel[] Read() => JsonUtility.FromJson<BayCatalog>(Resources.Load<TextAsset>("BayLevels").text).levels;
    }

    [Serializable] public partial class BaySave
    {
        public int version,record,unlocked;
        public bool mute,noVibration;
        public int[] medals;
        public static BaySave Fresh() => new BaySave { version=3,unlocked=1,medals=new int[60] };
        public bool Finish(int index,int earned,bool primary,int score)
        {
            int old=record;
            record=Math.Max(score,record);
            if(index<0) return old!=record;
            int previous=medals[index],before=unlocked;
            medals[index]=Math.Max(previous,earned);
            if(primary)
            {
                access[index/20]=Math.Max(access[index/20],Math.Min(20,index%20+2));
                unlocked=access[0];
            }
            return old!=record || before!=unlocked || previous!=medals[index];
        }
    }

    public sealed class BayStore
    {
        readonly string path;
        public BayStore(string file) { path=file; }
        static BaySave Read(string file)
        {
            if(!File.Exists(file)) return null;
            try
            {
                string data=File.ReadAllText(file).Trim();
                if(!data.EndsWith("}")) return null;
                var s=JsonUtility.FromJson<BaySave>(data);
                if(s==null || s.record<0) return null;
                if(s.version==1) { s.version=2; s.medals=new int[5]; s.unlocked=Mathf.Clamp(s.unlocked,1,5); }
                if(s.version==2 && s.medals?.Length==5 && s.unlocked>=1 && s.unlocked<=5)
                {
                    s.version=3;
                    Array.Resize(ref s.medals,60);
                    s.access=new[]{s.medals[4]>0?6:s.unlocked,1,1};
                    s.ownedRiders=s.ownedBoards=s.ownedWorlds=1;
                    s.sensitivity=1;
                }
                if(s.version!=3 || s.medals?.Length!=60 || s.access?.Length!=3 || s.coins<0 ||
                   s.rider<0 || s.rider>=6 || s.board<0 || s.board>=12 || s.world<0 || s.world>=3 ||
                   s.sensitivity<0 || s.sensitivity>2 || Array.Exists(s.access,n=>n<1 || n>20)) return null;
                s.unlocked=s.access[0];
                return s;
            }
            catch(ArgumentException) { return null; }
            catch(IOException) { return null; }
        }
        public BaySave Load() => Read(path) ?? Read(path+".tmp") ?? Read(path+".bak") ?? BaySave.Fresh();
        public void Save(BaySave state)
        {
            string tmp=path+".tmp",bak=path+".bak",gate=path+".lock";
            using var hold=new FileStream(gate,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            DurableWrite(tmp,JsonUtility.ToJson(state));
            if(Read(tmp)==null) throw new InvalidDataException("Invalid profile");
            if(File.Exists(path))
            {
                // Only a readable profile may replace the backup.
                bool valid=Read(path)!=null;
                try { File.Replace(tmp,path,valid?bak:null); }
                catch(Exception ex) when (ex is IOException || ex is NotSupportedException || ex is UnauthorizedAccessException)
                {
                    if(valid && Read(path)!=null) File.Copy(path,bak,true);
                    if(File.Exists(path)) File.Delete(path);
                    File.Move(tmp,path);
                }
            }
            else File.Move(tmp,path);
            if(!File.Exists(bak)) File.Copy(path,bak);
        }
        static void DurableWrite(string file,string json)
        {
            using var stream=new FileStream(file,FileMode.Create,FileAccess.Write,FileShare.None);
            using var writer=new StreamWriter(stream,new UTF8Encoding(false));
            writer.Write(json);
            writer.Flush();
            stream.Flush(true);
        }
    }

    public class BayRoute
    {
        public const int Gap=18;
        public int Seed,World;
        public RideLine Line;
        public float Width;
        public int Stars, Risk;
        int last;
        public static float Intensity(float z) => 1+.65f*Mathf.SmoothStep(0,1,Mathf.Clamp01(z/1200));
        public float X(int id,bool risk)
        {
            if(Line!=RideLine.Classic)
                {
                    float sign=Line==RideLine.OpenRight?1:-1;
                    return sign*Reef.Lane(id*Gap,risk);
                }
                float phase=Seed*.618f+id*(World==2?.91f:.61f);
            if(World==1) return Mathf.Sin(phase)*Width-(risk?3.35f:0);
            if(World==2) return Mathf.Sin(phase)*Width+(risk?3.45f:0);
            return Mathf.Sin(phase)*Width+(risk?Mathf.Lerp(3.2f,4.1f,Mathf.Clamp01((id-1)*.5f))+.45f*Mathf.Cos(phase):0);
        }
        public bool Collect(float z,float x,bool magnet=false)
        {
            int id=Mathf.RoundToInt(z/Gap);
            if(id<=last || Mathf.Abs(z-id*Gap)>1.3f) return false;
            if(Mathf.Abs(x-X(id,true))<.86f) Risk++;
            else if(Mathf.Abs(x-X(id,false))>(magnet?3f:1.25f)) return false;
            last=id; Stars++; return true;
        }
        public bool Taken(int id) => id<=last;
        public int Points(SurfMotion m) => m.ExtraScore+m.ReefBonus+m.Landing.Score+m.Skills.Bonus+Stars*30+Risk*60;
        public int Count(string kind,SurfMotion m) => kind switch
        {
            "jump"=>m.Jumps, "land"=>m.Landing.Landings,"trick"=>m.Landing.Tricks,
            "combo"=>m.Landing.BestCombo,"score"=>Points(m),"flip"=>m.Landing.Flips,"clean"=>m.Landing.Clean,
            "turn"=>m.Turned || m.Profile.Traverse && TraverseTurn(m.Skills)?1:0,"stars"=>Stars,"distance"=>(int)m.Distance,
            _=>throw new ArgumentException(kind)
        };
        // SurfMotion.Turned is tracked only on the classic line; the new lines keep their water turns in Skills.
        static bool TraverseTurn(WaterSkills s)=>
            s.Used(SurfaceMove.Carve) || s.Used(SurfaceMove.BottomTurn) || s.Used(SurfaceMove.Cutback) ||
            s.Used(SurfaceMove.Snap) || s.Used(SurfaceMove.Reentry);
    }
}
