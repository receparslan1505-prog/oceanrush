using System;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class RoutePreviewTests
    {
        [Test]
        public void StarRiskAndRocksMatchBayRouteAndWorldRoutes()
        {
            var set=WorldRoutes.Read().worlds[0];
            var sketch=RoutePreview.Build(1,0,720);
            Assert.AreEqual(1,sketch.World);
            Assert.AreEqual(0,sketch.Stage);
            var route=set.Route(0);
            RouteMark? star=null,risk=null,rock=null;
            foreach(var mark in sketch.Marks)
            {
                if(mark.Kind==RouteMarkKind.Star && star==null) star=mark;
                if(mark.Kind==RouteMarkKind.Risk && risk==null) risk=mark;
                if(mark.Kind==RouteMarkKind.Rock && rock==null) rock=mark;
            }
            Assert.IsTrue(star.HasValue && risk.HasValue && rock.HasValue);
            Assert.AreEqual(route.X(1,false),star.Value.Position.x,.0001f);
            Assert.AreEqual(BayRoute.Gap,star.Value.Position.y,.0001f);
            Assert.AreEqual(route.X(1,true),risk.Value.Position.x,.0001f);
            Assert.AreNotEqual(star.Value.Position.x,risk.Value.Position.x);
            Assert.AreEqual(set.Obstacle(route,0,1).x,rock.Value.Position.x,.0001f);
            Assert.AreEqual(set.Obstacle(route,0,1).y,rock.Value.Position.y,.0001f);
            int rocks=0,expected=0;
            foreach(var mark in sketch.Marks) if(mark.Kind==RouteMarkKind.Rock) rocks++;
            for(int n=1;n*set.Gap(0)<720;n++) expected++;
            Assert.AreEqual(expected,rocks);
        }

        [Test]
        public void ParadiseHasLinesWithoutCareerRocks()
        {
            var sketch=RoutePreview.Build(0,0);
            Assert.Greater(sketch.Marks.Length,0);
            foreach(var mark in sketch.Marks)
                Assert.AreNotEqual(RouteMarkKind.Rock,mark.Kind);
            var level=BayCatalog.Read()[0];
            var route=new BayRoute{Seed=level.seed,Width=level.width,World=0};
            Assert.AreEqual(route.X(1,false),sketch.Marks[0].Position.x,.0001f);
        }

        [Test]
        public void RasterPaintsGoldCoralAndRocks()
        {
            var pix=RoutePreview.Raster(RoutePreview.Build(1,15,720));
            Assert.AreEqual(RoutePreview.Width*RoutePreview.Height,pix.Length);
            bool gold=false,coral=false,stone=false,water=false;
            foreach(var p in pix)
            {
                if(Equals(p,RoutePreview.Gold)) gold=true;
                else if(Equals(p,RoutePreview.Coral)) coral=true;
                else if(Equals(p,RoutePreview.Stone)) stone=true;
                else if(Equals(p,RoutePreview.Water)) water=true;
            }
            Assert.IsTrue(gold && coral && stone && water);
            Assert.AreNotEqual(RoutePreview.Stone,RoutePreview.Gold);
            Assert.AreNotEqual(RoutePreview.Stone,RoutePreview.Coral);
            int goldGap=Mathf.Abs(RoutePreview.Stone.r-RoutePreview.Gold.r)+Mathf.Abs(RoutePreview.Stone.g-RoutePreview.Gold.g)+Mathf.Abs(RoutePreview.Stone.b-RoutePreview.Gold.b);
            int coralGap=Mathf.Abs(RoutePreview.Stone.r-RoutePreview.Coral.r)+Mathf.Abs(RoutePreview.Stone.g-RoutePreview.Coral.g)+Mathf.Abs(RoutePreview.Stone.b-RoutePreview.Coral.b);
            Assert.Greater(goldGap,180);
            Assert.Greater(coralGap,120);
            var tex=RoutePreview.Texture(RoutePreview.Build(0,1,360));
            try
            {
                Assert.AreEqual(RoutePreview.Width,tex.width);
                Assert.AreEqual(RoutePreview.Height,tex.height);
            }
            finally { UnityEngine.Object.DestroyImmediate(tex); }
        }

        [Test]
        public void RejectsOutOfRangeStages()
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>RoutePreview.Build(-1,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>RoutePreview.Build(5,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>RoutePreview.Build(0,20));
        }

        [Test]
        public void BuildLiveUsesBayCatalogWorldAndNotWorldRoutes()
        {
            var live=BayCatalog.Read();
            var paradise=RoutePreview.BuildLive(live[0],0);
            var built=RoutePreview.Build(0,0);
            Assert.AreEqual(0,paradise.World);
            Assert.AreEqual(built.Marks.Length,paradise.Marks.Length);
            Assert.AreEqual(built.Marks[0].Position.x,paradise.Marks[0].Position.x,.0001f);
            var sunset=RoutePreview.BuildLive(live[20],1);
            var route=new BayRoute{Seed=live[20].seed,Width=live[20].width,World=1};
            Assert.AreEqual(1,sunset.World);
            Assert.AreEqual(route.X(1,false),sunset.Marks[0].Position.x,.0001f);
            foreach(var mark in sunset.Marks) Assert.AreNotEqual(RouteMarkKind.Rock,mark.Kind);
            var candidate=WorldRoutes.Read().worlds[0];
            Assert.AreNotEqual(candidate.levels[0].seed,live[20].seed);
            Assert.AreNotEqual(candidate.Route(0).X(1,false),sunset.Marks[0].Position.x);
            Assert.Throws<ArgumentNullException>(()=>RoutePreview.BuildLive(null,0));
            Assert.Throws<ArgumentOutOfRangeException>(()=>RoutePreview.BuildLive(live[0],3));
        }

        [Test]
        public void RasterDrawsALineBetweenStars()
        {
            var sketch=new RouteSketch(0,0,720,new[]{
                new RouteMark(new Vector2(-6,18),RouteMarkKind.Star),
                new RouteMark(new Vector2(6,700),RouteMarkKind.Star)
            });
            var pix=RoutePreview.Raster(sketch);
            int gold=0;
            foreach(var p in pix) if(Equals(p,RoutePreview.Gold)) gold++;
            Assert.Greater(gold,2);
        }

        static bool Equals(Color32 a,Color32 b)=>a.r==b.r && a.g==b.g && a.b==b.b && a.a==b.a;
    }
}
