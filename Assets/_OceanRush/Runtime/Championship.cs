using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace OceanRush
{
    public enum ChampionshipLeague { Bronze, Silver, Gold }

    [Serializable] public class ChampionshipStage
    {
        public string route;
        public int[] scores;
        public bool done;
        public SharedRoute Route=>SharedRoute.TryParse(route,out var r)?r:default;
    }

    [Serializable] public class ChampionshipState
    {
        public const int Version=1;
        public int version=Version;
        public long id;
        public int seed, league, rider, current;
        public int[] rivals;
        public List<ChampionshipStage> stages=new List<ChampionshipStage>();
        public bool paid;
    }

    public readonly struct ChampionshipRow
    {
        public readonly int Rank, Entrant, Rider, Points, Score, Wins;
        public bool Player=>Entrant==0;
        public string Name=>Catalog.Names[(int)Category.Rider][Rider];
        public ChampionshipRow(int rank,int entrant,int rider,int points,int score,int wins)
        { Rank=rank;Entrant=entrant;Rider=rider;Points=points;Score=score;Wins=wins; }
    }

    // Offline multi-stage cup. Entrant 0 is the player; the rest are computer rivals.
    public sealed class Championship
    {
        public const int StageCount=4, RivalCount=4, Entrants=RivalCount+1, StageSeconds=60;
        public const int GhostStageBase=1000;
        public static readonly int[] PlacePoints={10,7,5,3,1};
        static readonly int[] LeagueScore={900,1800,3200};
        static readonly int[] RivalSkill={70,85,100,120};
        static readonly int[] Prizes={150,100,60,30,15};

        public ChampionshipState State {get;private set;}
        Championship(ChampionshipState s){ State=s; }

        public ChampionshipLeague League=>(ChampionshipLeague)State.league;
        public int Current=>State.current;
        public bool Finished=>State.current>=State.stages.Count;
        public int Stages=>State.stages.Count;

        public static ChampionshipLeague LeagueFor(BaySave save)
        {
            int tier=save==null?0:Challenges.Tier(save);
            return tier>=3?ChampionshipLeague.Gold:tier>=1?ChampionshipLeague.Silver:ChampionshipLeague.Bronze;
        }

        static uint Mix(uint x)
        {
            x^=x>>16;x*=0x7feb352d;x^=x>>15;x*=0x846ca68b;x^=x>>16;
            return x;
        }
        static uint Hash(int seed,int a,int b)=>Mix((uint)seed*2654435761u^(uint)(a+1)*40503u^(uint)(b+1)*2246822519u);

        // worldsMask limits the cup to worlds the player owns; an empty mask falls back to the first world.
        public static Championship Create(long id,int seed,ChampionshipLeague league,int rider,int worldsMask=1)
        {
            int riders=Catalog.Names[(int)Category.Rider].Length;
            rider=Math.Max(0,Math.Min(riders-1,rider));
            var worlds=new List<int>();
            for(int w=0;w<Catalog.Names[(int)Category.World].Length;w++) if((worldsMask&(1<<w))!=0) worlds.Add(w);
            if(worlds.Count==0) worlds.Add(0);

            var others=new List<int>();
            for(int r=0;r<riders;r++) if(r!=rider) others.Add(r);
            var rivals=new int[RivalCount];
            for(int i=0;i<RivalCount;i++)
            {
                int pick=(int)(Hash(seed,100,i)%(uint)others.Count);
                rivals[i]=others[pick];
                others.RemoveAt(pick);
            }

            var s=new ChampionshipState{id=id,seed=seed,league=(int)league,rider=rider,rivals=rivals};
            int styles=Enum.GetValues(typeof(WaveStyle)).Length;
            int offset=(int)(Hash(seed,200,0)%(uint)styles);
            for(int i=0;i<StageCount;i++)
            {
                var route=new SharedRoute(worlds[i%worlds.Count],(int)(Hash(seed,i,0)%SharedRoute.SeedRange),
                    (WaveStyle)((offset+i)%styles),RideLine.Classic,StageSeconds);
                var scores=new int[Entrants];
                for(int e=1;e<Entrants;e++) scores[e]=RivalScore(seed,league,i,e);
                s.stages.Add(new ChampionshipStage{route=route.Code,scores=scores});
            }
            return new Championship(s);
        }

        public static Championship For(BaySave save,DateTime utc)=>
            Create(Math.Max(1,(long)(utc-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds),
                SharedRoute.DayIndex(utc),LeagueFor(save),save.rider,save.ownedWorlds);

        public static int RivalScore(int seed,ChampionshipLeague league,int stage,int entrant)
        {
            int jitter=(int)(Hash(seed,stage,entrant)%31)-15;
            long v=(long)LeagueScore[(int)league]*RivalSkill[entrant-1]*(100+10*stage)*(100+jitter)/1000000;
            return (int)Math.Max(1,v);
        }

        public SharedRoute Route(int stage)=>State.stages[stage].Route;
        public int Rider(int entrant)=>entrant==0?State.rider:State.rivals[entrant-1];

        // Ghost slot kept apart from the career stages 0..59.
        public static int GhostStage(int stage)=>GhostStageBase+stage;
        public bool AcceptsGhost(int stage,GhostRun ghost,string build)=>
            stage>=0 && stage<Stages && ghost!=null && ghost.score>0 && ghost.Compatible(GhostStage(stage),Route(stage).Seed,build);

        // Lets a recorded ride stand in for one rival on an upcoming stage.
        public bool UseGhostRival(int stage,int entrant,GhostRun ghost,string build)
        {
            if(entrant<1 || entrant>=Entrants || !AcceptsGhost(stage,ghost,build) || State.stages[stage].done) return false;
            State.stages[stage].scores[entrant]=ghost.score;
            return true;
        }

        public bool Submit(int stage,int score)
        {
            if(Finished || stage!=State.current || score<0) return false;
            var s=State.stages[stage];
            s.scores[0]=score;
            s.done=true;
            State.current++;
            return true;
        }

        // 1-based place of an entrant on a stage. Equal scores share a place.
        public int Place(int stage,int entrant)
        {
            var sc=State.stages[stage].scores;
            int place=1;
            for(int e=0;e<Entrants;e++) if(sc[e]>sc[entrant]) place++;
            return place;
        }
        public int StagePoints(int stage,int entrant)=>State.stages[stage].done?PlacePoints[Place(stage,entrant)-1]:0;
        public int Score(int stage,int entrant)=>State.stages[stage].scores[entrant];

        public List<ChampionshipRow> Standings()
        {
            var rows=new List<ChampionshipRow>();
            for(int e=0;e<Entrants;e++)
            {
                int points=0,wins=0;long score=0;
                for(int i=0;i<State.current;i++)
                {
                    points+=StagePoints(i,e);
                    score+=Score(i,e);
                    if(Place(i,e)==1) wins++;
                }
                rows.Add(new ChampionshipRow(0,e,Rider(e),points,(int)Math.Min(int.MaxValue,score),wins));
            }
            rows.Sort((a,b)=>a.Points!=b.Points?b.Points.CompareTo(a.Points):
                a.Wins!=b.Wins?b.Wins.CompareTo(a.Wins):
                a.Score!=b.Score?b.Score.CompareTo(a.Score):a.Entrant.CompareTo(b.Entrant));
            for(int i=0;i<rows.Count;i++)
            {
                var r=rows[i];
                rows[i]=new ChampionshipRow(i+1,r.Entrant,r.Rider,r.Points,r.Score,r.Wins);
            }
            return rows;
        }

        public int PlayerRank
        {
            get{ foreach(var r in Standings()) if(r.Player) return r.Rank; return Entrants; }
        }

        public int Prize=>Finished?Prizes[PlayerRank-1]*(2+State.league)/2:0;

        // Pays once. The paid id also lives on the career save so a stale cup file cannot pay twice.
        public int ClaimPrize(BaySave save)
        {
            if(save==null || !Finished || State.paid || save.championshipPaid==State.id) return 0;
            int prize=Prize;
            save.coins+=prize;
            save.championshipPaid=State.id;
            State.paid=true;
            return prize;
        }

        public static Championship Restore(ChampionshipState s)
        {
            if(s==null || s.version!=ChampionshipState.Version || s.id<=0) return null;
            int riders=Catalog.Names[(int)Category.Rider].Length;
            if(s.league<0 || s.league>2 || s.rider<0 || s.rider>=riders || s.rivals?.Length!=RivalCount) return null;
            var seen=new HashSet<int>{s.rider};
            foreach(int r in s.rivals) if(r<0 || r>=riders || !seen.Add(r)) return null;
            if(s.stages==null || s.stages.Count!=StageCount || s.current<0 || s.current>StageCount) return null;
            for(int i=0;i<StageCount;i++)
            {
                var st=s.stages[i];
                if(st==null || !SharedRoute.TryParse(st.route,out _) || st.scores?.Length!=Entrants) return null;
                if(st.done!=(i<s.current) || Array.Exists(st.scores,v=>v<0)) return null;
            }
            return new Championship(s);
        }
    }

    public partial class BaySave
    {
        public long championshipPaid;
    }

    public sealed class ChampionshipStore
    {
        public const string FileName="championship.json";
        readonly string path;
        public ChampionshipStore(string file){ path=file; }
        public static ChampionshipStore Default()=>new ChampionshipStore(Path.Combine(Application.persistentDataPath,FileName));

        static Championship Read(string file)
        {
            if(!File.Exists(file)) return null;
            try
            {
                if(new FileInfo(file).Length>64*1024) return null;
                string data=File.ReadAllText(file).Trim();
                if(!data.EndsWith("}")) return null;
                return Championship.Restore(JsonUtility.FromJson<ChampionshipState>(data));
            }
            catch(ArgumentException){ return null; }
            catch(IOException){ return null; }
        }

        // Null when there is no usable cup.
        public Championship Load()=>Read(path) ?? Read(path+".tmp") ?? Read(path+".bak");

        public void Save(Championship cup)
        {
            string tmp=path+".tmp";
            File.WriteAllText(tmp,JsonUtility.ToJson(cup.State));
            if(Read(tmp)==null) throw new InvalidDataException("Invalid championship");
            if(Read(path)!=null) File.Copy(path,path+".bak",true);
            if(File.Exists(path)) File.Delete(path);
            File.Move(tmp,path);
        }

        public void Clear()
        {
            foreach(string ext in new[]{"",".tmp",".bak"}) if(File.Exists(path+ext)) File.Delete(path+ext);
        }
    }
}
