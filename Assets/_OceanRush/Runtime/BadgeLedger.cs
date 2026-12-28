using System;
using System.Collections.Generic;
using System.IO;

namespace OceanRush
{
    // One AchievementService in memory. Records a ride once; BankRun and GoHome can both call CloseRide.
    public sealed class BadgeLedger
    {
        public const float MinDistance=18f;
        static readonly AchievementDef[] None=Array.Empty<AchievementDef>();
        readonly string path;
        readonly AchievementStore store;
        bool closed;

        public AchievementService Service { get; private set; }

        public BadgeLedger(string file)
        {
            if(string.IsNullOrEmpty(file)) throw new ArgumentNullException(nameof(file));
            path=file;
            store=new AchievementStore(file);
            Service=store.Load();
        }

        public void BeginRide(){ closed=false; }

        public IReadOnlyList<AchievementDef> CloseRide(SurfMotion motion,BayRoute route,SessionMode mode,
            int world,int stage,bool lobby,DateTime utc)
        {
            if(closed || lobby || mode==SessionMode.Practice) return None;
            int stars=route!=null?route.Stars:0;
            int score=route!=null?route.Points(motion):motion.Landing.Score;
            if(motion.Distance<MinDistance && stars==0 && score<=0 && motion.Landing.Tricks==0) return None;
            closed=true;
            var run=BadgeBoard.FromRide(Service,motion,route,mode,world,stage);
            var fresh=Service.Record(run,utc);
            store.Save(Service);
            return fresh;
        }

        public void ResetCareer()
        {
            Wipe(path);
            Service=store.Load();
            closed=false;
        }

        public static void Wipe(string file)
        {
            if(string.IsNullOrEmpty(file)) throw new ArgumentNullException(nameof(file));
            foreach(var ext in new[]{"",".tmp",".bak"})
                if(File.Exists(file+ext)) File.Delete(file+ext);
        }
    }
}
