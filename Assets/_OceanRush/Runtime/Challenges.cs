using System;

namespace OceanRush
{
    public enum ChallengeKind
    {
        Stars, Tricks, Combo, BestScore, Runs, Clears, TotalScore, ActiveDays, Distance, CleanLandings
    }

    public sealed class ChallengeDef
    {
        public readonly ChallengeKind Kind;
        public readonly string Name, NameEn;
        public readonly int[] Targets;
        public readonly int PrizePercent;
        public readonly bool Extra;
        public ChallengeDef(ChallengeKind kind,string name,string nameEn,int prizePercent,bool extra,params int[] targets)
        {
            Kind=kind;Name=name;NameEn=nameEn;PrizePercent=prizePercent;Extra=extra;Targets=targets;
        }
        public string Title(bool english)=>english?NameEn:Name;
        public bool Best=>Kind==ChallengeKind.Combo || Kind==ChallengeKind.BestScore;
    }

    [Serializable] public class ChallengeSlot
    {
        public int period, kind, tier, target, prize, progress, lastDay;
        public bool legacy;
    }

    public readonly struct ChallengeStatus
    {
        public readonly int Id, Progress, Target, Prize, Tier;
        public readonly ChallengeKind Kind;
        public readonly bool Claimed, Legacy;
        public readonly string Name, NameEn;
        public ChallengeStatus(int id,ChallengeKind kind,string name,string nameEn,int progress,int target,int prize,int tier,bool claimed,bool legacy)
        {
            Id=id;Kind=kind;Name=name;NameEn=nameEn;Target=target;Progress=Math.Min(Math.Max(0,progress),target);
            Prize=prize;Tier=tier;Claimed=claimed;Legacy=legacy;
        }
        public bool Ready=>!Claimed && Progress>=Target;
        public float Fraction=>Target<=0?1:Progress/(float)Target;
        public string Title(bool english)=>english?NameEn:Name;
    }

    // Rotating daily and weekly goals scaled to the player's career progress.
    public static class Challenges
    {
        public const int Daily=0, Weekly=1, Tiers=4;
        public static readonly int[] DailyPrize={40,50,60,70};
        public static readonly int[] WeeklyPrize={150,180,210,240};
        public static readonly string[] TierNames={"Acemi","Kıyı","Açık deniz","Usta"};
        public static readonly string[] TierNamesEn={"Rookie","Shore","Open sea","Master"};

        public static readonly ChallengeDef[] DailyPool=
        {
            new ChallengeDef(ChallengeKind.Stars,"Yıldız topla","Collect stars",100,false,5,8,12,16),
            new ChallengeDef(ChallengeKind.Tricks,"Numara yap","Land tricks",100,false,3,5,8,12),
            new ChallengeDef(ChallengeKind.Combo,"Tek turda kombo","Combo in one run",110,false,3,4,6,8),
            new ChallengeDef(ChallengeKind.BestScore,"Tek turda puan","Score in one run",100,false,600,1000,1500,2200),
            new ChallengeDef(ChallengeKind.Runs,"Sürüş yap","Take rides",90,false,2,3,3,4),
            new ChallengeDef(ChallengeKind.Clears,"Kariyer bölümü geç","Clear career stages",110,false,1,1,2,2),
            new ChallengeDef(ChallengeKind.Distance,"Metre sür","Ride metres",100,true,400,700,1000,1400),
            new ChallengeDef(ChallengeKind.CleanLandings,"Temiz iniş yap","Make clean landings",110,true,3,5,8,12),
        };

        public static readonly ChallengeDef[] WeeklyPool=
        {
            new ChallengeDef(ChallengeKind.Tricks,"Numara yap","Land tricks",100,false,20,30,45,60),
            new ChallengeDef(ChallengeKind.Stars,"Yıldız topla","Collect stars",100,false,30,45,65,90),
            new ChallengeDef(ChallengeKind.TotalScore,"Toplam puan","Total score",100,false,3000,5000,8000,12000),
            new ChallengeDef(ChallengeKind.Clears,"Kariyer bölümü geç","Clear career stages",110,false,4,6,8,10),
            new ChallengeDef(ChallengeKind.ActiveDays,"Farklı günlerde sür","Ride on different days",100,false,3,3,4,4),
            new ChallengeDef(ChallengeKind.Combo,"Tek turda kombo","Combo in one run",110,false,4,6,8,10),
            new ChallengeDef(ChallengeKind.Distance,"Metre sür","Ride metres",100,true,2500,4000,6000,9000),
            new ChallengeDef(ChallengeKind.CleanLandings,"Temiz iniş yap","Make clean landings",110,true,15,25,40,60),
        };

        public static ChallengeDef[] Pool(int id)=>id==Daily?DailyPool:WeeklyPool;

        public static ChallengeDef Find(int id,ChallengeKind kind)
        {
            foreach(var d in Pool(id)) if(d.Kind==kind) return d;
            return null;
        }

        public static int Stages(BaySave s)
        {
            int n=0;
            if(s.medals!=null) foreach(int m in s.medals) if(m>0) n++;
            return n;
        }

        // 0..3 from cleared career stages or lifetime XP, whichever is further along.
        public static int Tier(BaySave s)
        {
            int stages=Stages(s),xp=Math.Max(0,s.xp);
            if(stages>=30 || xp>=8000) return 3;
            if(stages>=15 || xp>=2500) return 2;
            if(stages>=5 || xp>=500) return 1;
            return 0;
        }

        static uint Mix(uint x)
        {
            x^=x>>16;x*=0x7feb352d;x^=x>>15;x*=0x846ca68b;x^=x>>16;
            return x;
        }

        // Each block of periods visits every goal once, and neighbouring periods never repeat.
        public static ChallengeDef Pick(int id,int period,bool extras)
        {
            var pool=Array.FindAll(Pool(id),d=>extras || !d.Extra);
            int n=pool.Length;
            period=Math.Max(0,period);
            int block=period/n,slot=period%n;
            var order=Order(id,block,n);
            return pool[order[slot]];
        }

        static int[] Shuffle(int id,int block,int n)
        {
            var o=new int[n];
            for(int i=0;i<n;i++) o[i]=i;
            uint h=Mix((uint)block*2654435761u+(uint)(id+1)*97u);
            for(int i=n-1;i>0;i--)
            {
                h=Mix(h+(uint)i);
                int j=(int)(h%(uint)(i+1));
                (o[i],o[j])=(o[j],o[i]);
            }
            return o;
        }

        static int[] Order(int id,int block,int n)
        {
            var o=Shuffle(id,block,n);
            // Only the first two entries are swapped, so the previous block's last entry is stable.
            if(block>0 && Shuffle(id,block-1,n)[n-1]==o[0]) (o[0],o[1])=(o[1],o[0]);
            return o;
        }

        public static int PrizeFor(int id,ChallengeDef def,int tier)
        {
            int basePrize=(id==Daily?DailyPrize:WeeklyPrize)[Math.Max(0,Math.Min(Tiers-1,tier))];
            return (basePrize*def.PrizePercent/100+2)/5*5;
        }

        public static ChallengeSlot Create(int id,int period,int tier,bool extras)
        {
            var def=Pick(id,period,extras);
            tier=Math.Max(0,Math.Min(Tiers-1,tier));
            return new ChallengeSlot{period=period,kind=(int)def.Kind,tier=tier,target=def.Targets[tier],prize=PrizeFor(id,def,tier)};
        }

        public static ChallengeSlot Legacy(int id,int period)=>new ChallengeSlot
        {
            period=period,kind=(int)(id==Daily?ChallengeKind.Stars:ChallengeKind.Tricks),
            target=BaySave.Target(id),prize=BaySave.Prize(id),legacy=true
        };

        public static bool Valid(int id,ChallengeSlot s,int period)=>
            s!=null && s.period==period && s.target>0 && s.prize>0 && s.prize<=1000 &&
            s.tier>=0 && s.tier<Tiers && Find(id,(ChallengeKind)s.kind)!=null;
    }

    public partial class BaySave
    {
        // Off until the quest screen is switched over; the old fixed goals stay in charge.
        public bool challengesOn, challengeExtras;
        public ChallengeSlot dailyChallenge, weeklyChallenge;
        public long challengeExtraRun;

        public void EnableChallenges(DateTime utc,bool extras=false)
        {
            Calendar(utc);
            // Extras stay on once enabled so an active distance or landing goal can still be finished.
            challengeExtras|=extras;
            if(challengesOn) return;
            challengesOn=true;
            // A period already under way keeps the goal the player was shown.
            dailyChallenge=todayStars>0 || (claimed&1)!=0?Challenges.Legacy(0,day):Challenges.Create(0,day,Challenges.Tier(this),extras);
            weeklyChallenge=weekTricks>0 || (claimed&2)!=0?Challenges.Legacy(1,week):Challenges.Create(1,week,Challenges.Tier(this),extras);
        }

        ChallengeSlot Slot(int id)
        {
            int period=id==0?day:week;
            var s=id==0?dailyChallenge:weeklyChallenge;
            if(Challenges.Valid(id,s,period)) return s;
            s=Challenges.Create(id,period,Challenges.Tier(this),challengeExtras);
            if(id==0) dailyChallenge=s; else weeklyChallenge=s;
            return s;
        }

        void RollChallenges(bool newDay,bool newWeek)
        {
            if(!challengesOn) return;
            int tier=Challenges.Tier(this);
            if(newDay) dailyChallenge=Challenges.Create(0,day,tier,challengeExtras);
            if(newWeek) weeklyChallenge=Challenges.Create(1,week,tier,challengeExtras);
        }

        bool UsesChallenge(int id)=>challengesOn && (id==0 || id==1);

        public int GoalTarget(int id)=>UsesChallenge(id)?Slot(id).target:Target(id);
        public int GoalPrize(int id)=>UsesChallenge(id)?Slot(id).prize:Prize(id);

        int ChallengeProgress(int id)
        {
            var s=Slot(id);
            if(s.legacy) return id==0?todayStars:weekTricks;
            return Math.Max(0,s.progress);
        }

        public ChallengeStatus Challenge(int id)
        {
            if(id<0 || id>2) throw new ArgumentOutOfRangeException(nameof(id));
            bool paid=(claimed&(1<<id))!=0;
            if(!UsesChallenge(id))
            {
                var k=id==0?ChallengeKind.Stars:id==1?ChallengeKind.Tricks:ChallengeKind.Combo;
                string tr=id==0?"Yıldız topla":id==1?"Numara yap":"En iyi seri";
                string en=id==0?"Collect stars":id==1?"Land tricks":"Best combo";
                return new ChallengeStatus(id,k,tr,en,Progress(id),Target(id),Prize(id),0,paid,true);
            }
            var s=Slot(id);
            var def=Challenges.Find(id,(ChallengeKind)s.kind);
            return new ChallengeStatus(id,def.Kind,def.Name,def.NameEn,ChallengeProgress(id),s.target,s.prize,s.tier,paid,s.legacy);
        }

        // Optional matching course for the current period.
        public SharedRoute ChallengeRoute(int id)
        {
            var when=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddDays(Math.Max(0,day));
            return id==1?SharedRoute.Weekly(when,world):SharedRoute.Daily(when,world);
        }

        void TrackChallenges(int index,bool primary,int score,int stars,int tricks,int chain)
        {
            if(!challengesOn) return;
            score=Math.Max(0,score);stars=Math.Max(0,stars);tricks=Math.Max(0,tricks);chain=Math.Max(0,chain);
            bool active=score>0 || stars>0 || tricks>0;
            for(int id=0;id<2;id++)
            {
                var s=Slot(id);
                if(s.legacy) continue;
                int add=(ChallengeKind)s.kind switch
                {
                    ChallengeKind.Stars=>stars,
                    ChallengeKind.Tricks=>tricks,
                    ChallengeKind.Combo=>chain,
                    ChallengeKind.BestScore=>score,
                    ChallengeKind.TotalScore=>score,
                    ChallengeKind.Runs=>active?1:0,
                    ChallengeKind.Clears=>index>=0 && primary?1:0,
                    ChallengeKind.ActiveDays=>active && s.lastDay!=day?1:0,
                    _=>0
                };
                if((ChallengeKind)s.kind==ChallengeKind.ActiveDays && add>0) s.lastDay=day;
                Advance(id,s,add);
            }
        }

        static void Advance(int id,ChallengeSlot s,int value)
        {
            if(value<=0) return;
            var def=Challenges.Find(id,(ChallengeKind)s.kind);
            s.progress=def.Best?Math.Max(s.progress,value):(int)Math.Min(int.MaxValue,(long)Math.Max(0,s.progress)+value);
        }

        // Call right after a successful Settle with the same run id.
        public bool TrackChallengeExtras(long run,int distance,int cleanLandings)
        {
            if(!challengesOn || run!=paidRun || run<=challengeExtraRun) return false;
            challengeExtraRun=run;
            for(int id=0;id<2;id++)
            {
                var s=Slot(id);
                if(s.legacy) continue;
                var k=(ChallengeKind)s.kind;
                if(k==ChallengeKind.Distance) Advance(id,s,distance);
                else if(k==ChallengeKind.CleanLandings) Advance(id,s,cleanLandings);
            }
            return true;
        }
    }
}
