using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace OceanRush
{
    public enum AchievementStat
    {
        Runs, Stars, Tricks, BestCombo, BestScore, BestDistance, TotalDistance,
        CleanLandings, PerfectLandings, Flips, Tubes, Medals, Stages, Worlds, Discoveries, ExploreDistance
    }
    public enum AchievementTier { Bronze, Silver, Gold }

    public sealed class AchievementDef
    {
        public readonly string Id, Name, NameEn, Detail, DetailEn;
        public readonly AchievementStat Stat;
        public readonly int Target;
        public readonly AchievementTier Tier;
        public AchievementDef(string id,AchievementStat stat,int target,AchievementTier tier,string name,string nameEn,string detail,string detailEn)
        {
            Id=id;Stat=stat;Target=target;Tier=tier;Name=name;NameEn=nameEn;Detail=detail;DetailEn=detailEn;
        }
        public string Title(bool english)=>english?NameEn:Name;
        public string Description(bool english)=>english?DetailEn:Detail;
    }

    public static class AchievementCatalog
    {
        public static readonly AchievementDef[] All=
        {
            new AchievementDef("first_ride",AchievementStat.Runs,1,AchievementTier.Bronze,"İlk dalga","First wave","Bir sürüşü tamamla","Finish one ride"),
            new AchievementDef("regular",AchievementStat.Runs,25,AchievementTier.Silver,"Kıyının müdavimi","Shore regular","25 sürüş yap","Ride 25 times"),
            new AchievementDef("veteran",AchievementStat.Runs,100,AchievementTier.Gold,"Okyanus kurdu","Sea veteran","100 sürüş yap","Ride 100 times"),
            new AchievementDef("first_stage",AchievementStat.Stages,1,AchievementTier.Bronze,"Kariyer başlangıcı","Career start","Bir kariyer bölümünü geç","Clear one career stage"),
            new AchievementDef("ten_stages",AchievementStat.Stages,10,AchievementTier.Silver,"Yolun yarısı","Halfway","10 kariyer bölümünü geç","Clear 10 career stages"),
            new AchievementDef("twenty_stages",AchievementStat.Stages,20,AchievementTier.Gold,"Koy şampiyonu","Bay champion","20 kariyer bölümünü geç","Clear 20 career stages"),
            new AchievementDef("medals_30",AchievementStat.Medals,30,AchievementTier.Silver,"Madalya avcısı","Medal hunter","30 madalya topla","Earn 30 medals"),
            new AchievementDef("medals_90",AchievementStat.Medals,90,AchievementTier.Gold,"Madalya ustası","Medal master","90 madalya topla","Earn 90 medals"),
            new AchievementDef("worlds_2",AchievementStat.Worlds,2,AchievementTier.Silver,"Yeni ufuk","New horizon","İkinci dünyayı aç","Unlock a second world"),
            new AchievementDef("worlds_3",AchievementStat.Worlds,3,AchievementTier.Gold,"Dünya gezgini","World traveller","Üç dünyayı aç","Unlock three worlds"),
            new AchievementDef("combo_5",AchievementStat.BestCombo,5,AchievementTier.Bronze,"Akış","In the flow","5 kombo yap","Reach a 5 combo"),
            new AchievementDef("combo_15",AchievementStat.BestCombo,15,AchievementTier.Silver,"Kesintisiz","Unbroken","15 kombo yap","Reach a 15 combo"),
            new AchievementDef("combo_30",AchievementStat.BestCombo,30,AchievementTier.Gold,"Durdurulamaz","Unstoppable","30 kombo yap","Reach a 30 combo"),
            new AchievementDef("tricks_50",AchievementStat.Tricks,50,AchievementTier.Bronze,"Numaracı","Trickster","50 numara yap","Land 50 tricks"),
            new AchievementDef("tricks_500",AchievementStat.Tricks,500,AchievementTier.Gold,"Gösteri ustası","Showman","500 numara yap","Land 500 tricks"),
            new AchievementDef("flips_20",AchievementStat.Flips,20,AchievementTier.Silver,"Taklacı","Flipper","20 takla indir","Land 20 flips"),
            new AchievementDef("clean_25",AchievementStat.CleanLandings,25,AchievementTier.Bronze,"Yumuşak iniş","Soft touch","25 temiz iniş yap","Make 25 clean landings"),
            new AchievementDef("perfect_10",AchievementStat.PerfectLandings,10,AchievementTier.Gold,"Kusursuz","Flawless","10 kusursuz iniş yap","Make 10 perfect landings"),
            new AchievementDef("stars_100",AchievementStat.Stars,100,AchievementTier.Bronze,"Yıldız toplayıcı","Star collector","100 yıldız topla","Collect 100 stars"),
            new AchievementDef("stars_1000",AchievementStat.Stars,1000,AchievementTier.Gold,"Takımyıldız","Constellation","1000 yıldız topla","Collect 1000 stars"),
            new AchievementDef("score_2000",AchievementStat.BestScore,2000,AchievementTier.Bronze,"İyi tur","Good run","Bir turda 2000 puan","Score 2000 in one run"),
            new AchievementDef("score_10000",AchievementStat.BestScore,10000,AchievementTier.Silver,"Büyük tur","Big run","Bir turda 10000 puan","Score 10000 in one run"),
            new AchievementDef("score_30000",AchievementStat.BestScore,30000,AchievementTier.Gold,"Efsane tur","Legendary run","Bir turda 30000 puan","Score 30000 in one run"),
            new AchievementDef("distance_1000",AchievementStat.BestDistance,1000,AchievementTier.Silver,"Bir kilometre","One kilometre","Bir turda 1000 m sür","Ride 1000 m in one run"),
            new AchievementDef("total_20000",AchievementStat.TotalDistance,20000,AchievementTier.Gold,"Uzun yol","Long haul","Toplam 20000 m sür","Ride 20000 m in total"),
            new AchievementDef("tube_1",AchievementStat.Tubes,1,AchievementTier.Bronze,"Tüpün içinden","Through the tube","Bir tüpten temiz çık","Exit one tube cleanly"),
            new AchievementDef("tube_10",AchievementStat.Tubes,10,AchievementTier.Silver,"Tüp ustası","Tube master","10 tüpten temiz çık","Exit 10 tubes cleanly"),
            new AchievementDef("wildlife_3",AchievementStat.Discoveries,3,AchievementTier.Silver,"Doğa gözlemcisi","Naturalist","Üç canlıyı keşfet","Discover three animals"),
            new AchievementDef("explore_500",AchievementStat.ExploreDistance,500,AchievementTier.Bronze,"Kâşif","Explorer","Keşifte 500 m sür","Ride 500 m in Explore"),
        };

        public static AchievementDef Find(string id)
        {
            foreach(var d in All) if(d.Id==id) return d;
            return null;
        }
    }

    // One finished ride, filled by the caller. The service never reads SurfRide.
    public struct AchievementRun
    {
        public long RunId;
        public SessionMode Mode;
        public int World, Stage;
        public int Score, Stars, Tricks, BestCombo, Distance, CleanLandings, PerfectLandings, Flips, Tubes;
    }

    [Serializable] public class AchievementUnlock { public string id; public long at; public bool seen; }
    [Serializable] public class BoardEntry { public int score; public long at; public long run; }
    [Serializable] public class BoardRecord
    {
        public string key;
        public List<BoardEntry> entries=new List<BoardEntry>();
    }
    [Serializable] public class AchievementState
    {
        public const int Version=1;
        public int version=Version;
        public long lastRun;
        public int[] stats=new int[Enum.GetValues(typeof(AchievementStat)).Length];
        public List<AchievementUnlock> unlocks=new List<AchievementUnlock>();
        public List<BoardRecord> boards=new List<BoardRecord>();
    }

    public readonly struct AchievementStatus
    {
        public readonly AchievementDef Def;
        public readonly int Progress;
        public readonly bool Unlocked, Seen;
        public readonly long UnlockedAt;
        public AchievementStatus(AchievementDef def,int progress,AchievementUnlock unlock)
        {
            Def=def;Progress=Math.Min(progress,def.Target);Unlocked=unlock!=null;
            Seen=unlock!=null && unlock.seen;UnlockedAt=unlock?.at??0;
        }
        public float Fraction=>Def.Target<=0?1:Progress/(float)Def.Target;
    }

    public readonly struct RankRow
    {
        public readonly int Rank, Score;
        public readonly bool Personal, Target;
        public readonly string Label, LabelEn;
        public readonly long At;
        public RankRow(int rank,int score,bool personal,bool target,string label,string labelEn,long at)
        { Rank=rank;Score=score;Personal=personal;Target=target;Label=label;LabelEn=labelEn;At=at; }
    }

    // Offline leaderboard: the player's own best runs placed among fixed, labelled targets.
    public static class OfflineLadder
    {
        public const int Keep=5;
        static readonly string[] Tr={"Bronz hedef","Gümüş hedef","Altın hedef","Efsane hedef"};
        static readonly string[] En={"Bronze target","Silver target","Gold target","Legend target"};

        public static string Key(SessionMode mode,int world,int stage)=>
            mode==SessionMode.Career && stage>=0?"stage:"+stage:mode.ToString().ToLowerInvariant()+":"+world;

        public static int[] Targets(SessionMode mode,int world)
        {
            int[] baseTargets=mode switch
            {
                SessionMode.Career=>new[]{800,2000,4000,7000},
                SessionMode.Sprint=>new[]{1500,3500,7000,12000},
                SessionMode.Explore=>new[]{1000,2500,5000,9000},
                _=>new[]{2000,6000,15000,30000}
            };
            var r=new int[baseTargets.Length];
            for(int i=0;i<r.Length;i++) r[i]=baseTargets[i]*(10+2*Math.Max(0,Math.Min(4,world)))/10;
            return r;
        }

        public static bool TryKey(string key,out SessionMode mode,out int world)
        {
            mode=SessionMode.Endless;world=0;
            if(string.IsNullOrEmpty(key)) return false;
            int c=key.IndexOf(':');
            if(c<=0 || !int.TryParse(key.Substring(c+1),out int n) || n<0) return false;
            string head=key.Substring(0,c);
            if(head=="stage"){ mode=SessionMode.Career;world=n/20;return true; }
            foreach(SessionMode m in Enum.GetValues(typeof(SessionMode)))
                if(m!=SessionMode.Career && m!=SessionMode.Practice && m.ToString().ToLowerInvariant()==head)
                { mode=m;world=n;return true; }
            return false;
        }

        public static List<RankRow> Build(string key,IList<BoardEntry> own)
        {
            var rows=new List<RankRow>();
            if(!TryKey(key,out var mode,out int world)) return rows;
            var targets=Targets(mode,world);
            for(int i=0;i<targets.Length;i++) rows.Add(new RankRow(0,targets[i],false,true,Tr[i],En[i],0));
            if(own!=null)
                for(int i=0;i<own.Count;i++)
                    rows.Add(new RankRow(0,own[i].score,true,false,i==0?"En iyi turun":"Turun",i==0?"Your best":"Your run",own[i].at));
            rows.Sort((a,b)=>a.Score!=b.Score?b.Score.CompareTo(a.Score):a.Personal!=b.Personal?(a.Personal?-1:1):a.At.CompareTo(b.At));
            for(int i=0;i<rows.Count;i++)
            {
                var r=rows[i];
                rows[i]=new RankRow(i+1,r.Score,r.Personal,r.Target,r.Label,r.LabelEn,r.At);
            }
            return rows;
        }

        // Number of fixed targets reached by a score, 0..4.
        public static int Tier(string key,int score)
        {
            if(!TryKey(key,out var mode,out int world)) return 0;
            int n=0;
            foreach(int t in Targets(mode,world)) if(score>=t) n++;
            return n;
        }
    }

    public sealed class AchievementService
    {
        public AchievementState State {get;private set;}
        public AchievementService(AchievementState state=null){ State=Sanitize(state??new AchievementState()); }

        static long Stamp(DateTime utc)=>(long)(utc-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds;

        public int Value(AchievementStat s)=>State.stats[(int)s];
        void Add(AchievementStat s,int n)
        {
            if(n<=0) return;
            long v=(long)State.stats[(int)s]+n;
            State.stats[(int)s]=(int)Math.Min(int.MaxValue,v);
        }
        void Best(AchievementStat s,int n){ if(n>State.stats[(int)s]) State.stats[(int)s]=n; }

        public static bool Counts(SessionMode mode)=>mode!=SessionMode.Practice;
        // Take one id per finished ride and reuse it if the same ride is reported again.
        public long NextRunId=>State.lastRun+1;

        public List<AchievementDef> Record(AchievementRun run,DateTime utc)
        {
            if(!Counts(run.Mode) || run.RunId<=State.lastRun) return new List<AchievementDef>();
            State.lastRun=run.RunId;
            Add(AchievementStat.Runs,1);
            if(run.Mode==SessionMode.Explore)
            {
                Best(AchievementStat.ExploreDistance,run.Distance);
                Add(AchievementStat.Tubes,run.Tubes);
            }
            else
            {
                Add(AchievementStat.Stars,run.Stars);
                Add(AchievementStat.Tricks,run.Tricks);
                Best(AchievementStat.BestCombo,run.BestCombo);
                Best(AchievementStat.BestScore,run.Score);
                Best(AchievementStat.BestDistance,run.Distance);
                Add(AchievementStat.TotalDistance,run.Distance);
                Add(AchievementStat.CleanLandings,run.CleanLandings);
                Add(AchievementStat.PerfectLandings,run.PerfectLandings);
                Add(AchievementStat.Flips,run.Flips);
                Add(AchievementStat.Tubes,run.Tubes);
            }
            Submit(OfflineLadder.Key(run.Mode,run.World,run.Stage),run.Score,run.RunId,utc);
            return Evaluate(utc);
        }

        // Reads lifetime progress already held by the career save. Does not modify it.
        public List<AchievementDef> Sync(BaySave save,DateTime utc)
        {
            if(save==null) return new List<AchievementDef>();
            int medals=0,stages=0,worlds=0;
            if(save.medals!=null) foreach(int m in save.medals){ medals+=Math.Max(0,m); if(m>0) stages++; }
            for(int w=0;w<Catalog.Names[(int)Category.World].Length;w++) if(save.Owns(Category.World,w)) worlds++;
            Best(AchievementStat.Medals,medals);
            Best(AchievementStat.Stages,stages);
            Best(AchievementStat.Worlds,worlds);
            Best(AchievementStat.BestScore,save.record);
            Best(AchievementStat.BestCombo,save.bestChain);
            Best(AchievementStat.ExploreDistance,save.exploreDistance);
            Best(AchievementStat.Discoveries,(save.discoveries&1)+((save.discoveries>>1)&1)+((save.discoveries>>2)&1));
            return Evaluate(utc);
        }

        List<AchievementDef> Evaluate(DateTime utc)
        {
            var fresh=new List<AchievementDef>();
            foreach(var d in AchievementCatalog.All)
            {
                if(Value(d.Stat)<d.Target || Unlock(d.Id)!=null) continue;
                State.unlocks.Add(new AchievementUnlock{id=d.Id,at=Stamp(utc)});
                fresh.Add(d);
            }
            return fresh;
        }

        AchievementUnlock Unlock(string id)
        {
            foreach(var u in State.unlocks) if(u.id==id) return u;
            return null;
        }

        public AchievementStatus Status(string id)
        {
            var d=AchievementCatalog.Find(id) ?? throw new ArgumentException(id);
            return new AchievementStatus(d,Value(d.Stat),Unlock(id));
        }
        public List<AchievementStatus> All()
        {
            var list=new List<AchievementStatus>(AchievementCatalog.All.Length);
            foreach(var d in AchievementCatalog.All) list.Add(new AchievementStatus(d,Value(d.Stat),Unlock(d.Id)));
            return list;
        }
        public int UnlockedCount=>State.unlocks.Count;
        public List<AchievementDef> Unseen()
        {
            var list=new List<AchievementDef>();
            foreach(var u in State.unlocks) if(!u.seen) list.Add(AchievementCatalog.Find(u.id));
            return list;
        }
        public bool MarkSeen(string id)
        {
            var u=Unlock(id);
            if(u==null || u.seen) return false;
            u.seen=true;return true;
        }

        BoardRecord Board(string key,bool create)
        {
            foreach(var b in State.boards) if(b.key==key) return b;
            if(!create) return null;
            var n=new BoardRecord{key=key};
            State.boards.Add(n);
            return n;
        }

        // Returns the 1-based place among the player's own runs, or 0 when not kept.
        public int Submit(string key,int score,long run,DateTime utc)
        {
            if(score<=0 || !OfflineLadder.TryKey(key,out _,out _)) return 0;
            var b=Board(key,true);
            foreach(var e in b.entries) if(e.run==run) return 0;
            var entry=new BoardEntry{score=score,at=Stamp(utc),run=run};
            b.entries.Add(entry);
            Trim(b);
            return b.entries.IndexOf(entry)+1;
        }
        static void Trim(BoardRecord b)
        {
            b.entries.Sort((x,y)=>x.score!=y.score?y.score.CompareTo(x.score):x.at.CompareTo(y.at));
            if(b.entries.Count>OfflineLadder.Keep) b.entries.RemoveRange(OfflineLadder.Keep,b.entries.Count-OfflineLadder.Keep);
        }

        public int PersonalBest(string key)
        {
            var b=Board(key,false);
            return b==null || b.entries.Count==0?0:b.entries[0].score;
        }
        public IReadOnlyList<BoardEntry> History(string key)=>Board(key,false)?.entries ?? (IReadOnlyList<BoardEntry>)Array.Empty<BoardEntry>();
        public List<RankRow> Ranking(string key)=>OfflineLadder.Build(key,Board(key,false)?.entries);
        public List<string> BoardKeys()
        {
            var keys=new List<string>();
            foreach(var b in State.boards) if(b.entries.Count>0) keys.Add(b.key);
            keys.Sort(StringComparer.Ordinal);
            return keys;
        }

        public static AchievementState Sanitize(AchievementState s)
        {
            int n=Enum.GetValues(typeof(AchievementStat)).Length;
            if(s.stats==null) s.stats=new int[n];
            if(s.stats.Length!=n) Array.Resize(ref s.stats,n);
            for(int i=0;i<n;i++) s.stats[i]=Math.Max(0,s.stats[i]);
            s.lastRun=Math.Max(0,s.lastRun);
            var seen=new HashSet<string>();
            s.unlocks=(s.unlocks??new List<AchievementUnlock>()).FindAll(u=>u!=null && AchievementCatalog.Find(u.id)!=null && seen.Add(u.id));
            seen.Clear();
            s.boards=(s.boards??new List<BoardRecord>()).FindAll(b=>b!=null && OfflineLadder.TryKey(b.key,out _,out _) && seen.Add(b.key));
            foreach(var b in s.boards)
            {
                b.entries=(b.entries??new List<BoardEntry>()).FindAll(e=>e!=null && e.score>0);
                Trim(b);
            }
            return s;
        }
    }

    // Separate file so the career save format stays unchanged.
    public sealed class AchievementStore
    {
        public const string FileName="achievements.json";
        readonly string path;
        public AchievementStore(string file){ path=file; }
        public static AchievementStore Default()=>new AchievementStore(Path.Combine(Application.persistentDataPath,FileName));

        static AchievementState Read(string file)
        {
            if(!File.Exists(file)) return null;
            try
            {
                if(new FileInfo(file).Length>512*1024) return null;
                string data=File.ReadAllText(file).Trim();
                if(!data.EndsWith("}")) return null;
                var s=JsonUtility.FromJson<AchievementState>(data);
                if(s==null || s.version<1 || s.version>AchievementState.Version || s.stats==null) return null;
                return AchievementService.Sanitize(s);
            }
            catch(ArgumentException){ return null; }
            catch(IOException){ return null; }
        }

        public AchievementService Load()=>new AchievementService(Read(path) ?? Read(path+".tmp") ?? Read(path+".bak") ?? new AchievementState());

        public void Save(AchievementService service)
        {
            string tmp=path+".tmp";
            File.WriteAllText(tmp,JsonUtility.ToJson(service.State));
            if(Read(tmp)==null) throw new InvalidDataException("Invalid achievements");
            if(Read(path)!=null) File.Copy(path,path+".bak",true);
            if(File.Exists(path)) File.Delete(path);
            File.Move(tmp,path);
        }
    }
}
