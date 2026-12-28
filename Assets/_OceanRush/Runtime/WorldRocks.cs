using System;
using UnityEngine;

namespace OceanRush
{
    public enum RockHit { None=0, Near=1, Scrape=2, Crash=4 }

    // Career rocks for one world/stage. A fixed window around the rider, no per-frame alloc.
    public sealed class WorldRocks
    {
        public const int Window=4;
        public const float Width=.68f, Depth=1.4f;
        public const float Leave=Depth+4f;
        public const float CrashGap=-.18f, ScrapeGap=.12f, NearGap=.94f;

        readonly Vector2[] rocks=new Vector2[Window];
        readonly int[] ordinals=new int[Window];
        WorldRouteSet set;
        BayRoute route;
        int stage, first, count, touching, near, spent;

        public int Count=>count;
        public int NearPasses { get; private set; }
        public int Event { get; private set; }
        public Vector2 this[int i]=>rocks[i];
        public int Ordinal(int i)=>ordinals[i];

        public void Bind(int world,int stage)
        {
            if(world<0 || world>=WorldRoutes.WorldCount) throw new ArgumentOutOfRangeException(nameof(world));
            if(stage<0 || stage>=WorldRoutes.PerWorld) throw new ArgumentOutOfRangeException(nameof(stage));
            this.stage=stage;
            set=null;
            route=null;
            first=count=touching=near=spent=0;
            NearPasses=Event=0;
            if(world==0) return;
            set=WorldRoutes.Read().worlds[world-1];
            route=set.Route(stage);
        }

        public void Follow(float z)
        {
            if(set==null){ count=first=0; return; }
            int gap=set.Gap(stage);
            int start=Mathf.Max(1,Mathf.CeilToInt((z-Leave)/gap));
            if(count==0 || start<first)
            {
                first=start;
                count=touching=near=spent=0;
            }
            while(first<start && count>0) DropFront();
            first=start;
            while(count<Window)
            {
                int n=first+count;
                rocks[count]=set.Obstacle(route,stage,n);
                ordinals[count]=n;
                count++;
            }
        }

        public RockHit Sweep(Vector2 from,Vector2 to)
        {
            Event=0;
            Follow(to.y);
            var hit=RockHit.None;
            for(int i=0;i<count;i++)
            {
                int bit=1<<i;
                var rock=rocks[i];
                if(rock.y<0 || Mathf.Abs(rock.y-to.y)>Leave)
                {
                    Award(bit);
                    touching&=~bit;near&=~bit;spent&=~bit;
                    continue;
                }
                if((touching&bit)!=0) continue;
                float gap=WorldRouteSet.Clearance(rock,from,to);
                if(gap<CrashGap)
                {
                    touching|=bit;spent|=bit;
                    Event=4;
                    return RockHit.Crash;
                }
                if(gap<ScrapeGap && (spent&bit)==0)
                {
                    spent|=bit;
                    Event=2;
                    hit=RockHit.Scrape;
                }
                else if(gap<NearGap) near|=bit;
            }
            if(Event==1 && hit==RockHit.None) hit=RockHit.Near;
            return hit;
        }

        void DropFront()
        {
            Award(1);
            count--;
            for(int i=0;i<count;i++)
            {
                rocks[i]=rocks[i+1];
                ordinals[i]=ordinals[i+1];
            }
            touching>>=1;near>>=1;spent>>=1;
            first++;
        }

        void Award(int bit)
        {
            if((near&bit)==0 || (spent&bit)!=0) return;
            NearPasses++;
            Event=1;
            spent|=bit;
        }
    }
}
