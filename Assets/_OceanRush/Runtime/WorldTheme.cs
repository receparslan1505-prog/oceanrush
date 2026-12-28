using UnityEngine;

namespace OceanRush
{
    public readonly struct WorldTheme
    {
        public readonly int Id;
        public readonly string Name, SkyHex, WaterHex, SunHex, FogHex, Sand, Frond;
        public readonly float Light;
        public WorldTheme(int id,string name,string sky,string water,string sun,string fog,float light,string sand,string frond)
        {
            Id=id;Name=name;SkyHex=sky;WaterHex=water;SunHex=sun;FogHex=fog;Light=light;Sand=sand;Frond=frond;
        }
        public Color Sky=>WorldThemes.Parse(SkyHex);
        public Color Water=>WorldThemes.Parse(WaterHex);
        public Color Sun=>WorldThemes.Parse(SunHex);
        public Color Fog=>WorldThemes.Parse(FogHex);
        public Color SandColor=>WorldThemes.Parse(Sand);
        public Color FrondColor=>WorldThemes.Parse(Frond);
    }

    // Sky, water, sun, fog and the CollectionView sand/frond hexes for each world.
    public static class WorldThemes
    {
        public const int Count=5;
        static WorldTheme[] cache;

        public static WorldTheme For(int world)
        {
            var all=All();
            if(world<0) world=0;
            if(world>=all.Length) world=all.Length-1;
            return all[world];
        }

        public static WorldTheme[] All()
        {
            if(cache!=null) return cache;
            var list=new WorldTheme[Count];
            list[0]=new WorldTheme(0,"Paradise Bay","B8E0FC","006F88","FF9E36","388CA3",1f,"FFD399","52B94A");
            var data=WorldRoutes.Read();
            for(int i=0;i<data.worlds.Length;i++)
            {
                var set=data.worlds[i];
                list[set.id]=new WorldTheme(set.id,set.name,Strip(set.sky),Strip(set.water),Strip(set.sun),
                    FogOf(set.id),set.light,SandOf(set.id),FrondOf(set.id));
            }
            cache=list;
            return cache;
        }

        // CollectionView sand / frond for 0–2; 3–4 keep the same contrast idea for later wiring.
        public static string SandOf(int world)=>world switch
        {
            1=>"D2745B",
            2=>"FF8B91",
            3=>"8A8E86",
            4=>"2A2450",
            _=>"FFD399"
        };

        public static string FrondOf(int world)=>world switch
        {
            1=>"824964",
            2=>"46E2CE",
            3=>"3D5C48",
            4=>"1A3A4A",
            _=>"52B94A"
        };

        static string FogOf(int world)=>world switch
        {
            1=>"6B2A38",
            2=>"2378D4",
            3=>"1A2E3C",
            4=>"0C0820",
            _=>"388CA3"
        };

        static string Strip(string hex)
        {
            if(string.IsNullOrEmpty(hex)) return "000000";
            return hex[0]=='#'?hex.Substring(1):hex;
        }

        public static Color Parse(string hex)
        {
            if(string.IsNullOrEmpty(hex)) return Color.black;
            if(hex[0]!='#') hex="#"+hex;
            ColorUtility.TryParseHtmlString(hex,out var color);
            return color;
        }
    }
}
