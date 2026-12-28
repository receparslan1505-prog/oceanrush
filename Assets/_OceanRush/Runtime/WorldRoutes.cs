using System;
using System.IO;
using UnityEngine;

namespace OceanRush
{
    // Candidate data only. The live BayCatalog and v3 save remain independent.
    [Serializable]
    public sealed class WorldRoutes
    {
        public const int PerWorld=20, WorldCount=5, Total=WorldCount*PerWorld;
        public WorldRouteSet[] worlds;

        public static WorldRoutes Read()
        {
            var asset=Resources.Load<TextAsset>("WorldRoutes");
            if(!asset) throw new InvalidDataException("Missing WorldRoutes.json");
            var data=JsonUtility.FromJson<WorldRoutes>(asset.text);
            if(data?.worlds?.Length!=WorldCount-1)
                throw new InvalidDataException("Expected four candidate worlds");
            for(int i=0;i<data.worlds.Length;i++)
            {
                var set=data.worlds[i];
                if(set==null || set.id!=i+1 || set.levels?.Length!=PerWorld || set.firstGap<5)
                    throw new InvalidDataException($"Invalid route set {i+1}");
            }
            return data;
        }

        // The current resource also has 40 legacy stages. Only Paradise Bay carries over.
        public BayLevel[] Preview(BayLevel[] bay)
        {
            if(bay==null || bay.Length<PerWorld) throw new ArgumentException("Paradise Bay is incomplete",nameof(bay));
            var levels=new BayLevel[Total];
            Array.Copy(bay,levels,PerWorld);
            foreach(var set in worlds) Array.Copy(set.levels,0,levels,set.id*PerWorld,PerWorld);
            return levels;
        }
    }

    [Serializable]
    public sealed class WorldRouteSet
    {
        public int id,firstGap;
        public string name,water,sky,sun;
        public float light;
        public BayLevel[] levels;

        public BreakProfile Profile(int stage) => new BreakProfile(levels[stage].style,levels[stage].seed,false,id);
        public BayRoute Route(int stage) => new BayRoute {World=id,Seed=levels[stage].seed,Width=levels[stage].width};

        // One rock every N star rows. Bring them one row closer each chapter.
        public int Gap(int stage)
        {
            if(stage<0 || stage>=WorldRoutes.PerWorld) throw new ArgumentOutOfRangeException(nameof(stage));
            return (firstGap-stage/5)*BayRoute.Gap;
        }

        // Put the rock beyond the gold line, on the side opposite the risky line.
        // The first rock has ordinal 1. Positions are in world metres (x,z).
        public Vector2 Obstacle(BayRoute route,int stage,int ordinal)
        {
            if(ordinal<1) throw new ArgumentOutOfRangeException(nameof(ordinal));
            int z=ordinal*Gap(stage);
            int row=z/BayRoute.Gap;
            float x=route.X(row,false);
            return new Vector2(x+Mathf.Sign(x-route.X(row,true))*2.6f,z);
        }

        // Reuse the reef sweep including the board footprint. No credit for flying over rocks.
        public static float Clearance(Vector2 rock,Vector2 from,Vector2 to) =>
            new Reef(rock.x,rock.y,.68f,1.4f,0).Clearance(from,to,rock.y);
    }
}
