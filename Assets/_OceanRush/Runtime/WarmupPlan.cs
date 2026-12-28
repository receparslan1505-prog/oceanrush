using System;
using System.Collections.Generic;

namespace OceanRush
{
    // Splits named first-pass work across frames. Not wired into SurfRide.
    public sealed class WarmupPlan
    {
        public static readonly string[] Labels=
        {
            "CoastShader",
            "PanoramaTextures",
            "SeaAndSandTextures",
            "BoardMeshes",
            "RiderMeshes",
            "KaiRig",
            "AudioCues",
            "AudioStems",
            "FaunaMeshes",
            "ShoalMeshes"
        };

        readonly Queue<Action> jobs=new Queue<Action>();
        public int Remaining=>jobs.Count;
        public int Completed { get; private set; }
        public bool Finished=>jobs.Count==0;

        public void Enqueue(Action job)
        {
            if(job==null) throw new ArgumentNullException(nameof(job));
            jobs.Enqueue(job);
        }

        public int Pump(int budget)
        {
            if(budget<=0) return 0;
            int n=0;
            while(n<budget && jobs.Count>0)
            {
                jobs.Dequeue().Invoke();
                Completed++;
                n++;
            }
            return n;
        }

        public static WarmupPlan Named(Action<string> work=null)
        {
            var plan=new WarmupPlan();
            foreach(var label in Labels)
            {
                string name=label;
                plan.Enqueue(()=>work?.Invoke(name));
            }
            return plan;
        }
    }
}
