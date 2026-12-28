using UnityEngine;

namespace OceanRush
{
    // Gold stars stay five-pointed; risk coins are hex discs. Scale and tint grow
    // with distance so the two pickups stay readable against the water.
    public static class CollectibleMark
    {
        public const string GoldNear="FFCA18", GoldFar="FFF4A0";
        public const string RiskNear="FF4972", RiskFar="FF2AD4";

        public static bool Gold(int slot)=> (slot&1)==0;

        public static float Scale(bool gold,float distance)
        {
            float t=Mathf.Clamp01((Mathf.Max(0,distance)-6f)/42f);
            float grow=Mathf.Lerp(1f,gold?2.6f:2.15f,t*t);
            return (gold?1f:.88f)*grow;
        }

        public static string Hex(bool gold,float distance)
        {
            float t=Mathf.Clamp01((Mathf.Max(0,distance)-8f)/36f);
            if(gold) return t<.5f?GoldNear:GoldFar;
            return t<.5f?RiskNear:RiskFar;
        }

        public static float HueGap(float distance)
        {
            Color.RGBToHSV(Shape.Tint(Hex(true,distance)),out float h0,out _,out _);
            Color.RGBToHSV(Shape.Tint(Hex(false,distance)),out float h1,out _,out _);
            float d=Mathf.Abs(h0-h1);
            return Mathf.Min(d,1-d);
        }

        public static Mesh BuildGold()
        {
            var s=new Shape();
            s.FacetStar(Shape.Tint(GoldNear));
            return s.Finish("Gold star");
        }

        public static Mesh BuildRisk()
        {
            var s=new Shape();
            s.HexCoin(Shape.Tint(RiskNear));
            return s.Finish("Coral coin");
        }
    }
}
