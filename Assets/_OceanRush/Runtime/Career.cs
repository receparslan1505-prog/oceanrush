using System;
using UnityEngine;

namespace OceanRush
{
    public enum Category { Rider, Board, World }
    public enum SessionMode { Career, Endless, Sprint, Practice, Explore }
    public static class Catalog
    {
        public static readonly string[][] Names={
            new[]{"Maya","Kai","Lena","Deniz","Nora","Atlas"},
            new[]{"Citrus","Lagoon","Cherry","Drift","Ember","Pulse","Echo","Lime","Frost","Reef","Solar","Midnight"},
            new[]{"Paradise Bay","Sunset Coast","Coral Kingdom"}
        };
        public static readonly string[] Shirts={"FF6B27","42D7D1","EA3468","FFCA28","8B72F7","134976"};
        public static readonly string[] Rails={"FF522F","00BDB7","CF1742","775644","FF8325","B533EE","3046EF","A9E625","B1FDFF","F15895","FFBB00","101639"};
        public static int Price(Category c,int id) => id==0?0:c==Category.World?id*300:c==Category.Rider?100+id*50:50+id*25;
    }

    public partial class BaySave
    {
        public int coins,xp,rider,board,world,ownedRiders=1,ownedBoards=1,ownedWorlds=1;
        public bool english,leftHand,eco,reducedMotion,quietFx,perfectLandingSlow;
        public int sensitivity=1;
        public int[] access={1,1,1};
        public long paidRun;
        public int day,week,todayStars,weekTricks,bestChain,claimed;
        public int Selected(Category c)=> c==Category.Rider?rider:c==Category.Board?board:world;
        public bool Owns(Category c,int id) => ((c==Category.Rider?ownedRiders:c==Category.Board?ownedBoards:ownedWorlds)&(1<<id))!=0;
        public bool Equip(Category c,int id)
        {
            if(id<0 || id>=Catalog.Names[(int)c].Length) return false;
            int price=Owns(c,id)?0:Catalog.Price(c,id);
            if(coins<price) return false;
            coins-=price;
            switch(c)
            {
                case Category.Rider: ownedRiders|=1<<id; rider=id;break;
                case Category.Board: ownedBoards|=1<<id; board=id;break;
                case Category.World: ownedWorlds|=1<<id; world=id;break;
            }
            return true;
        }
        public bool CanPlay(int i) => i>=0 && i<60 && Owns(Category.World,i/20) && i%20<access[i/20];
        public void Calendar(DateTime utc)
        {
            int d=(int)(utc.Date-new DateTime(1970,1,1)).TotalDays;
            int w=(d+3)/7;
            bool newDay=d>day,newWeek=w>week;
            if(newDay) { day=d;todayStars=0;claimed&=~1; }
            if(newWeek) { week=w;weekTricks=0;claimed&=~2; }
            RollChallenges(newDay,newWeek);
        }
        public int Progress(int id)=>UsesChallenge(id)?ChallengeProgress(id):id==0?todayStars:id==1?weekTricks:bestChain;
        public static int Target(int id)=>id==0?5:id==1?20:10;
        public static int Prize(int id)=>id==0?40:id==1?150:100;
        public bool Claim(int id,DateTime utc)
        {
            Calendar(utc);
            if(id<0 || id>2 || (claimed&(1<<id))!=0 || Progress(id)<GoalTarget(id)) return false;
            coins+=GoalPrize(id);claimed|=1<<id;return true;
        }
        public bool Settle(long run,int index,int earned,bool primary,int score,int stars,int tricks,int chain,DateTime utc)
        {
            if(run<=paidRun) return false;
            paidRun=run;
            Calendar(utc);
            todayStars+=stars;
            weekTricks+=tricks;
            bestChain=Math.Max(bestChain,chain);
            TrackChallenges(index,primary,score,stars,tricks,chain);
            int extra=index<0?0:Math.Max(0,earned-medals[index]);
            coins+=stars*2+extra*15+(primary?20:0)+Math.Min(30,score/200);
            xp+=score/30+tricks*10+stars*3+extra*25;
            Finish(index,earned,primary,score);
            return true;
        }
    }
}
