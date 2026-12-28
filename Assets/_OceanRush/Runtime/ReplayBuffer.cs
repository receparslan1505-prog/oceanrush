using System;
using UnityEngine;

namespace OceanRush
{
    // One ride, one clock (SurfMotion.Time). During playback the ring is frozen.
    public sealed class ReplayBuffer
    {
        struct Frame
        {
            public double time;
            public Pose pose;
        }

        readonly Frame[] frames;
        readonly double window;
        int first,cursor;
        double elapsed;

        public int Count { get; private set; }
        public bool Playing { get; private set; }
        public double Duration => Count<2?0:At(Count-1).time-At(0).time;

        public ReplayBuffer(double seconds=4,int capacity=481)
        {
            if(!double.IsFinite(seconds) || seconds<=0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if(capacity<2) throw new ArgumentOutOfRangeException(nameof(capacity));
            window=seconds;
            frames=new Frame[capacity];
        }

        Frame At(int offset) => frames[(first+offset)%frames.Length];

        public bool Record(double time,Pose pose)
        {
            if(Playing || !double.IsFinite(time) || time<0 || (Count>0 && time<=At(Count-1).time))
                return false;
            float norm=Quaternion.Dot(pose.rotation,pose.rotation);
            if(!float.IsFinite(pose.position.sqrMagnitude) || !(Mathf.Abs(norm-1)<.01f)) return false;

            while(Count>0 && (Count==frames.Length || time-At(0).time>window))
            {
                first=(first+1)%frames.Length;
                Count--;
            }
            frames[(first+Count)%frames.Length]=new Frame {time=time,pose=pose};
            Count++;
            return true;
        }

        public bool Begin(out Pose pose)
        {
            cursor=0;
            elapsed=0;
            Playing=Count>=2;
            pose=Playing?At(0).pose:Pose.identity;
            return Playing;
        }

        // Returns the final pose exactly once, even when the last time step overshoots.
        public bool Advance(double seconds,out Pose pose)
        {
            pose=Pose.identity;
            if(!Playing || !double.IsFinite(seconds) || seconds<0) return false;
            elapsed+=seconds;
            if(elapsed>=Duration)
            {
                pose=At(Count-1).pose;
                Stop();
                return true;
            }
            double time=At(0).time+elapsed;
            while(cursor+2<Count && At(cursor+1).time<=time) cursor++;
            var a=At(cursor);
            var b=At(cursor+1);
            float u=(float)((time-a.time)/(b.time-a.time));
            pose=new Pose(Vector3.Lerp(a.pose.position,b.pose.position,u),
                Quaternion.Slerp(a.pose.rotation,b.pose.rotation,u));
            return true;
        }

        public void Stop() => Playing=false;

        public void Clear()
        {
            Stop();
            first=Count=0;
        }
    }
}
