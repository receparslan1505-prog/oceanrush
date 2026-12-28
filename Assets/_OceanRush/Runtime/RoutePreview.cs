using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanRush
{
    public enum RouteMarkKind { Star, Risk, Rock }

    public readonly struct RouteMark
    {
        public readonly Vector2 Position;
        public readonly RouteMarkKind Kind;
        public RouteMark(Vector2 position,RouteMarkKind kind)
        {
            Position=position;Kind=kind;
        }
    }

    public readonly struct RouteSketch
    {
        public readonly int World, Stage;
        public readonly float Metres;
        public readonly RouteMark[] Marks;
        public RouteSketch(int world,int stage,float metres,RouteMark[] marks)
        {
            World=world;Stage=stage;Metres=metres;Marks=marks;
        }
    }

    // Top-down star, risk and rock samples from live BayRoute / WorldRoutes math.
    public static class RoutePreview
    {
        public const int Width=48, Height=80;
        public const float DefaultMetres=720f;
        public static readonly Color32 Water=new Color32(8,36,52,255);
        public static readonly Color32 Gold=new Color32(0xFF,0xCA,0x18,255);
        public static readonly Color32 Coral=new Color32(0xFF,0x49,0x72,255);
        public static readonly Color32 Stone=new Color32(0x7A,0x86,0x8E,255);

        public static RouteSketch Build(int world,int stage,float metres=DefaultMetres)
        {
            if(world<0 || world>=WorldRoutes.WorldCount) throw new ArgumentOutOfRangeException(nameof(world));
            if(stage<0 || stage>=WorldRoutes.PerWorld) throw new ArgumentOutOfRangeException(nameof(stage));
            metres=Mathf.Max(BayRoute.Gap,metres);
            WorldRouteSet set=null;
            BayRoute route;
            if(world==0)
            {
                var level=BayCatalog.Read()[stage];
                route=new BayRoute{Seed=level.seed,Width=level.width,World=0};
            }
            else
            {
                set=WorldRoutes.Read().worlds[world-1];
                route=set.Route(stage);
            }
            return new RouteSketch(world,stage,metres,Sample(route,set,stage,metres));
        }

        // Live career still plays BayCatalog's 60 stages with profile.world, not WorldRoutes.
        public static RouteSketch BuildLive(BayLevel level,int world,float metres=DefaultMetres)
        {
            if(level==null) throw new ArgumentNullException(nameof(level));
            if(world<0 || world>=Catalog.Names[2].Length) throw new ArgumentOutOfRangeException(nameof(world));
            metres=Mathf.Max(BayRoute.Gap,metres);
            var route=new BayRoute{Seed=level.seed,Width=level.width,World=world};
            return new RouteSketch(world,-1,metres,Sample(route,null,0,metres));
        }

        public static RouteMark[] Sample(BayRoute route,WorldRouteSet set,int stage,float metres)
        {
            if(route==null) throw new ArgumentNullException(nameof(route));
            metres=Mathf.Max(BayRoute.Gap,metres);
            int rows=Mathf.FloorToInt(metres/BayRoute.Gap);
            var marks=new List<RouteMark>(rows*2+8);
            for(int i=1;i<=rows;i++)
            {
                float z=i*BayRoute.Gap;
                marks.Add(new RouteMark(new Vector2(route.X(i,false),z),RouteMarkKind.Star));
                marks.Add(new RouteMark(new Vector2(route.X(i,true),z),RouteMarkKind.Risk));
            }
            if(set!=null)
            {
                int gap=set.Gap(stage);
                for(int n=1;n*gap<metres;n++)
                    marks.Add(new RouteMark(set.Obstacle(route,stage,n),RouteMarkKind.Rock));
            }
            return marks.ToArray();
        }

        public static Color32[] Raster(RouteSketch sketch)
        {
            var pix=new Color32[Width*Height];
            for(int i=0;i<pix.Length;i++) pix[i]=Water;
            if(sketch.Marks==null) return pix;
            float metres=Mathf.Max(BayRoute.Gap,sketch.Metres);
            int MapU(float x)=>Mathf.Clamp(Mathf.RoundToInt((x/SurfMotion.Limit*.5f+.5f)*(Width-5))+2,1,Width-2);
            int MapV(float y)=>Mathf.Clamp(Mathf.RoundToInt(y/metres*(Height-3))+1,1,Height-2);
            Vector2Int? lastStar=null,lastRisk=null;
            foreach(var mark in sketch.Marks)
            {
                int u=MapU(mark.Position.x),v=MapV(mark.Position.y);
                if(mark.Kind==RouteMarkKind.Star)
                {
                    if(lastStar.HasValue) Trace(pix,lastStar.Value.x,lastStar.Value.y,u,v,Gold);
                    lastStar=new Vector2Int(u,v);
                }
                else if(mark.Kind==RouteMarkKind.Risk)
                {
                    if(lastRisk.HasValue) Trace(pix,lastRisk.Value.x,lastRisk.Value.y,u,v,Coral);
                    lastRisk=new Vector2Int(u,v);
                }
            }
            foreach(var mark in sketch.Marks)
            {
                int u=MapU(mark.Position.x),v=MapV(mark.Position.y);
                var tint=mark.Kind==RouteMarkKind.Star?Gold:mark.Kind==RouteMarkKind.Risk?Coral:Stone;
                Stamp(pix,u,v,mark.Kind==RouteMarkKind.Rock?1:0,tint);
            }
            return pix;
        }

        public static Texture2D Texture(RouteSketch sketch)
        {
            var tex=new Texture2D(Width,Height,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(Raster(sketch));
            tex.Apply(false,false);
            return tex;
        }

        static void Stamp(Color32[] pix,int u,int v,int radius,Color32 tint)
        {
            for(int y=v-radius;y<=v+radius;y++)
            for(int x=u-radius;x<=u+radius;x++)
            {
                if((uint)x>=Width || (uint)y>=Height) continue;
                pix[y*Width+x]=tint;
            }
        }

        static void Trace(Color32[] pix,int x0,int y0,int x1,int y1,Color32 tint)
        {
            int steps=Mathf.Max(Mathf.Abs(x1-x0),Mathf.Abs(y1-y0));
            if(steps<=0) return;
            for(int i=0;i<=steps;i++)
            {
                float t=i/(float)steps;
                int x=Mathf.RoundToInt(Mathf.Lerp(x0,x1,t));
                int y=Mathf.RoundToInt(Mathf.Lerp(y0,y1,t));
                if((uint)x>=Width || (uint)y>=Height) continue;
                pix[y*Width+x]=tint;
            }
        }
    }
}
