using System;
using System.Globalization;

namespace OceanRush
{
    // Offline description of a route that two players can ride identically.
    public readonly struct SharedRoute : IEquatable<SharedRoute>
    {
        public const int SeedRange=997;
        public readonly int World,Seed,Seconds;
        public readonly WaveStyle Style;
        public readonly RideLine Line;

        public SharedRoute(int world,int seed,WaveStyle style,RideLine line,int seconds)
        {
            World=world;Seed=seed;Style=style;Line=line;Seconds=seconds;
        }

        public bool Valid=>World>=0 && World<Catalog.Names[(int)Category.World].Length &&
            Seed>=0 && Seed<100000 && Seconds>=20 && Seconds<=240 &&
            Enum.IsDefined(typeof(WaveStyle),Style) && Enum.IsDefined(typeof(RideLine),Line);

        public static int DayIndex(DateTime utc)=>(int)(utc.Date-new DateTime(1970,1,1)).TotalDays;

        static uint Mix(uint x)
        {
            x^=x>>16;x*=0x7feb352d;x^=x>>15;x*=0x846ca68b;x^=x>>16;
            return x;
        }

        public static SharedRoute Daily(DateTime utc,int world)
        {
            uint h=Mix((uint)DayIndex(utc)*2654435761u^(uint)(world+1)*40503u);
            return new SharedRoute(world,(int)(h%SeedRange),(WaveStyle)((h>>12)%3),RideLine.Classic,60);
        }

        public static SharedRoute Weekly(DateTime utc,int world)
        {
            int week=(DayIndex(utc)+3)/7;
            uint h=Mix((uint)week*2246822519u^(uint)(world+1)*3266489917u);
            return new SharedRoute(world,(int)(h%SeedRange),(WaveStyle)((h>>12)%3),RideLine.Classic,90);
        }

        public string Code=>string.Format(CultureInfo.InvariantCulture,"OR1-{0}-{1}-{2}-{3}-{4}",
            World,Seed,(int)Style,(int)Line,Seconds);

        public static bool TryParse(string code,out SharedRoute route)
        {
            route=default;
            if(string.IsNullOrEmpty(code) || code.Length>40) return false;
            var p=code.Trim().ToUpperInvariant().Split('-');
            if(p.Length!=6 || p[0]!="OR1") return false;
            var v=new int[5];
            for(int i=0;i<5;i++)
                if(!int.TryParse(p[i+1],NumberStyles.None,CultureInfo.InvariantCulture,out v[i])) return false;
            var r=new SharedRoute(v[0],v[1],(WaveStyle)v[2],(RideLine)v[3],v[4]);
            if(!r.Valid) return false;
            route=r;
            return true;
        }

        public bool Equals(SharedRoute o)=>World==o.World && Seed==o.Seed && Seconds==o.Seconds && Style==o.Style && Line==o.Line;
        public override bool Equals(object o)=>o is SharedRoute r && Equals(r);
        public override int GetHashCode()=>((World*397^Seed)*397^Seconds)*397^(int)Style*3+(int)Line;
    }
}
