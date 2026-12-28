using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanRush
{
    public enum BadgeFlag { Fresh, Open, Locked }

    public readonly struct BadgeRow
    {
        public readonly string Id, Title, Detail;
        public readonly AchievementTier Tier;
        public readonly int Progress, Target;
        public readonly float Fraction;
        public readonly BadgeFlag Flag;
        public BadgeRow(AchievementStatus status,bool english)
        {
            Id=status.Def.Id;
            Title=status.Def.Title(english);
            Detail=status.Def.Description(english);
            Tier=status.Def.Tier;
            Progress=status.Progress;
            Target=status.Def.Target;
            Fraction=status.Fraction;
            Flag=!status.Unlocked?BadgeFlag.Locked:status.Seen?BadgeFlag.Open:BadgeFlag.Fresh;
        }
    }

    public readonly struct RecordSheet
    {
        public readonly string Key;
        public readonly int Best;
        public readonly IReadOnlyList<RankRow> Rows;
        public RecordSheet(string key,int best,IReadOnlyList<RankRow> rows)
        {
            Key=key;Best=best;Rows=rows;
        }
    }

    // Screen rows for AchievementService / OfflineLadder. Does not write a save file.
    public sealed class BadgeBoard
    {
        public const int PageSize=8;
        readonly List<BadgeRow> rows=new List<BadgeRow>();
        readonly List<RecordSheet> records=new List<RecordSheet>();
        public int Page { get; private set; }
        public int UnlockedCount { get; private set; }
        public int PageCount=>Mathf.Max(1,(rows.Count+PageSize-1)/PageSize);
        public IReadOnlyList<BadgeRow> All=>rows;
        public IReadOnlyList<RecordSheet> Records=>records;
        public IReadOnlyList<BadgeRow> Visible
        {
            get
            {
                int start=Page*PageSize;
                int n=Mathf.Clamp(rows.Count-start,0,PageSize);
                return rows.GetRange(start,n);
            }
        }

        public BadgeBoard(AchievementService service,bool english)
        {
            if(service==null) throw new ArgumentNullException(nameof(service));
            Bind(service,english);
        }

        public void Bind(AchievementService service,bool english)
        {
            if(service==null) throw new ArgumentNullException(nameof(service));
            rows.Clear();
            records.Clear();
            foreach(var status in service.All()) rows.Add(new BadgeRow(status,english));
            rows.Sort(Compare);
            UnlockedCount=service.UnlockedCount;
            foreach(var key in service.BoardKeys())
                records.Add(new RecordSheet(key,service.PersonalBest(key),service.Ranking(key)));
            Page=Mathf.Clamp(Page,0,PageCount-1);
        }

        public bool NextPage()
        {
            if(Page+1>=PageCount) return false;
            Page++;
            return true;
        }

        public bool PrevPage()
        {
            if(Page<=0) return false;
            Page--;
            return true;
        }

        // Caller supplies the finished ride. RunId is the next unused id; Record still owns incrementing.
        // BankRun and GoHome can both call this. BadgeLedger.CloseRide records the ride once.
        public static AchievementRun FromRide(AchievementService service,SurfMotion motion,BayRoute route,
            SessionMode mode,int world,int stage)
        {
            if(service==null) throw new ArgumentNullException(nameof(service));
            var landing=motion.Landing;
            return new AchievementRun
            {
                RunId=service.NextRunId,
                Mode=mode,
                World=world,
                Stage=stage,
                Score=route!=null?route.Points(motion):landing.Score,
                Stars=route!=null?route.Stars:0,
                Tricks=landing.Tricks,
                BestCombo=landing.BestCombo,
                Distance=(int)motion.Distance,
                CleanLandings=landing.Clean,
                PerfectLandings=landing.Perfects,
                Flips=landing.Flips,
                Tubes=motion.Cleared
            };
        }

        static int Compare(BadgeRow a,BadgeRow b)
        {
            int fa=(int)a.Flag,fb=(int)b.Flag;
            if(fa!=fb) return fa.CompareTo(fb);
            if(a.Flag==BadgeFlag.Locked)
            {
                int f=b.Fraction.CompareTo(a.Fraction);
                if(f!=0) return f;
            }
            return string.CompareOrdinal(a.Id,b.Id);
        }
    }
}
