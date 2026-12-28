using System;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class WorldRocksTests
    {
        static WorldRocks Bound(int world,int stage)
        {
            var rocks=new WorldRocks();
            rocks.Bind(world,stage);
            return rocks;
        }

        static Vector2 Along(Vector2 rock,float dx,float z)=>new Vector2(rock.x+dx,z);

        [Test]
        public void WorldZeroStaysEmptyWithoutCourse()
        {
            var rocks=Bound(0,0);
            var m=new SurfMotion();
            Assert.IsFalse(m.Course);
            rocks.Follow(200);
            Assert.AreEqual(0,rocks.Count);
            Assert.AreEqual(RockHit.None,rocks.Sweep(new Vector2(0,0),new Vector2(0,400)));
            Assert.AreEqual(0,rocks.NearPasses);
            Assert.AreEqual(0,rocks.Event);
        }

        [Test]
        public void WindowMatchesObstacleAndDoesNotAllocate()
        {
            var set=WorldRoutes.Read().worlds[0];
            var route=set.Route(0);
            var rocks=Bound(1,0);
            rocks.Follow(0);
            Assert.AreEqual(WorldRocks.Window,rocks.Count);
            for(int i=0;i<rocks.Count;i++)
            {
                var expected=set.Obstacle(route,0,i+1);
                Assert.AreEqual(i+1,rocks.Ordinal(i));
                Assert.AreEqual(expected.x,rocks[i].x,.0001f);
                Assert.AreEqual(expected.y,rocks[i].y,.0001f);
            }
            long before=GC.GetAllocatedBytesForCurrentThread();
            for(int n=0;n<400;n++)
            {
                float z=n*4f;
                rocks.Sweep(new Vector2(0,z),new Vector2(0,z+4f));
            }
            Assert.AreEqual(before,GC.GetAllocatedBytesForCurrentThread());
        }

        [Test]
        public void CrossingCentreCrashesAndStarLinesStayOpen()
        {
            var set=WorldRoutes.Read().worlds[0];
            var route=set.Route(0);
            var rock=set.Obstacle(route,0,1);
            var rocks=Bound(1,0);
            var stride=Vector2.up*4;
            Assert.AreEqual(RockHit.Crash,rocks.Sweep(rock-stride,rock+stride));
            Assert.AreEqual(4,rocks.Event);
            Assert.AreEqual(0,rocks.NearPasses);
            foreach(bool risk in new[]{true,false})
            {
                var open=Bound(1,0);
                var star=new Vector2(route.X((int)rock.y/BayRoute.Gap,risk),rock.y);
                Assert.Greater(WorldRouteSet.Clearance(rock,star-stride,star+stride),WorldRocks.ScrapeGap);
                Assert.AreNotEqual(RockHit.Crash,open.Sweep(star-stride,star+stride));
            }
        }

        [Test]
        public void ScrapeNearAndLeaveMatchShoalsThresholds()
        {
            Assert.AreEqual(-.18f,WorldRocks.CrashGap);
            Assert.AreEqual(.12f,WorldRocks.ScrapeGap);
            Assert.AreEqual(.94f,WorldRocks.NearGap);
            Assert.AreEqual(1.4f+4f,WorldRocks.Leave);
            var set=WorldRoutes.Read().worlds[3];
            var route=set.Route(19);
            var rock=set.Obstacle(route,19,1);
            var scrape=Bound(4,19);
            Assert.AreEqual(RockHit.Scrape,scrape.Sweep(Along(rock,.95f,rock.y-3),Along(rock,.95f,rock.y+3)));
            Assert.AreEqual(2,scrape.Event);
            Assert.AreEqual(0,scrape.NearPasses);
            Assert.AreEqual(RockHit.None,scrape.Sweep(Along(rock,.95f,rock.y+3),Along(rock,.95f,rock.y+20)));
            Assert.AreEqual(0,scrape.NearPasses);
            var near=Bound(4,19);
            Assert.AreEqual(RockHit.None,near.Sweep(Along(rock,1.5f,rock.y-3),Along(rock,1.5f,rock.y+3)));
            Assert.AreEqual(RockHit.Near,near.Sweep(Along(rock,1.5f,rock.y+3),Along(rock,1.5f,rock.y+20)));
            Assert.AreEqual(1,near.NearPasses);
            Assert.AreEqual(RockHit.None,near.Sweep(Along(rock,1.5f,rock.y+20),Along(rock,1.5f,rock.y+40)));
            Assert.AreEqual(1,near.NearPasses);
        }

        [Test]
        public void RejectsOutOfRangeWorlds()
        {
            var rocks=new WorldRocks();
            Assert.Throws<ArgumentOutOfRangeException>(()=>rocks.Bind(-1,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>rocks.Bind(5,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>rocks.Bind(1,20));
        }
    }
}
