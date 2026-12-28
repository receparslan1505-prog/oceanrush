using System;

namespace OceanRush
{
    public enum StreakResult { Started, Continued, GraceUsed, Reset, AlreadyToday, ClockRollback }

    [Serializable] public class StreakState
    {
        public int count, best, lastDay, sinceGrace, pending, totalDays;
        public bool graceUsed;
        public long seen;
    }

    public readonly struct StreakStatus
    {
        public readonly int Count, Best, Pending, NextReward, CycleDay;
        public readonly bool PlayedToday, GraceReady, Alive, ClockRollback;
        public StreakStatus(int count,int best,int pending,int next,int cycle,bool played,bool grace,bool alive,bool rollback)
        {
            Count=count;Best=best;Pending=pending;NextReward=next;CycleDay=cycle;
            PlayedToday=played;GraceReady=grace;Alive=alive;ClockRollback=rollback;
        }
    }

    // Consecutive-day streak on UTC days, the same day boundary as BaySave.Calendar.
    public static class DailyStreak
    {
        public static readonly int[] Rewards={10,15,20,25,30,40,60};
        public const int WeekBonus=5, MaxWeekBonus=20;
        public const int GraceRecharge=5;
        public const int MaxPending=500;
        public const long ClockSkew=300;

        public static long Stamp(DateTime utc)=>(long)Math.Floor((utc-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds);
        public static int DayOf(long stamp)=>(int)Math.Floor(stamp/86400.0);

        public static int Reward(int streakDay)
        {
            if(streakDay<=0) return 0;
            int i=(streakDay-1)%Rewards.Length;
            int weeks=(streakDay-1)/Rewards.Length;
            return Rewards[i]+Math.Min(MaxWeekBonus,weeks*WeekBonus);
        }

        static StreakState Clean(BaySave save)
        {
            var s=save.streak??=new StreakState();
            s.count=Math.Max(0,s.count);
            s.best=Math.Max(s.count,s.best);
            s.pending=Math.Max(0,Math.Min(MaxPending,s.pending));
            s.sinceGrace=Math.Max(0,s.sinceGrace);
            s.totalDays=Math.Max(0,s.totalDays);
            s.seen=Math.Max(0,s.seen);
            s.lastDay=Math.Max(0,s.lastDay);
            return s;
        }

        static bool RolledBack(StreakState s,long now)=>
            s.seen>0 && (now<s.seen-ClockSkew || s.count>0 && DayOf(now)<s.lastDay);

        // Records that the player rode today and banks that day's reward.
        public static StreakResult CheckIn(BaySave save,DateTime utc)
        {
            var s=Clean(save);
            long now=Stamp(utc);
            if(now<=0 || RolledBack(s,now)) return StreakResult.ClockRollback;
            now=Math.Max(now,s.seen);
            s.seen=now;
            int day=DayOf(now);
            StreakResult result;
            if(s.count==0) { s.count=1; result=StreakResult.Started; }
            else
            {
                int gap=day-s.lastDay;
                if(gap<=0) return StreakResult.AlreadyToday;
                if(gap==1) { s.count++; result=StreakResult.Continued; }
                else if(gap==2 && !s.graceUsed)
                {
                    s.count++;s.graceUsed=true;s.sinceGrace=0;result=StreakResult.GraceUsed;
                }
                else { s.count=1;s.graceUsed=false;s.sinceGrace=0;result=StreakResult.Reset; }
            }
            if(result==StreakResult.Continued && s.graceUsed && ++s.sinceGrace>=GraceRecharge)
            { s.graceUsed=false;s.sinceGrace=0; }
            s.lastDay=day;
            s.totalDays++;
            s.best=Math.Max(s.best,s.count);
            s.pending=Math.Min(MaxPending,s.pending+Reward(s.count));
            return result;
        }

        // Moves banked rewards into the wallet. Returns the amount paid.
        public static int Claim(BaySave save,DateTime utc)
        {
            var s=Clean(save);
            long now=Stamp(utc);
            if(now<=0 || RolledBack(s,now) || s.pending<=0) return 0;
            s.seen=Math.Max(now,s.seen);
            int paid=s.pending;
            s.pending=0;
            save.coins+=paid;
            return paid;
        }

        public static StreakStatus Status(BaySave save,DateTime utc)
        {
            var s=Clean(save);
            long now=Stamp(utc);
            bool rollback=RolledBack(s,now);
            int day=DayOf(Math.Max(now,s.seen));
            int gap=day-s.lastDay;
            bool played=s.count>0 && gap<=0;
            bool alive=s.count>0 && (gap<=1 || gap==2 && !s.graceUsed);
            int count=alive?s.count:0;
            int next=count+1;
            int shown=played?count:next;
            return new StreakStatus(count,s.best,s.pending,Reward(next),(shown-1)%Rewards.Length+1,
                played,!s.graceUsed || !alive,alive,rollback);
        }

        // The seven rewards of the cycle that contains the given streak day.
        public static int[] Cycle(int streakDay)
        {
            int start=(Math.Max(1,streakDay)-1)/Rewards.Length*Rewards.Length;
            var r=new int[Rewards.Length];
            for(int i=0;i<r.Length;i++) r[i]=Reward(start+i+1);
            return r;
        }
    }

    public partial class BaySave
    {
        public StreakState streak;
    }
}
