using UnityEngine;

namespace OceanRush
{
    public enum ControlUse { Hidden, Idle, Tube, Pressed, Grab, Boost, Menu }

    // Pad tints and the combined notch + rounded-corner layout used by the ride HUD.
    public static class ControlStyle
    {
        public const float PadX=.105f, PadY=.306f, PadClear=.08f;
        public const float DefaultCorner=36f;
        public static readonly Color IdleFill=new Color(.015f,.08f,.14f,.26f);
        public static readonly Color IdleRing=new Color(.9f,1,1,.54f);
        public static readonly Color IdleThumb=new Color(.8f,1,1,.67f);
        public static readonly Color IdleGlow=new Color(.08f,.44f,.53f,.16f);
        public static readonly Color ActiveGlow=new Color(.07f,.94f,.81f,.56f);

        public static Color Fill(ControlUse use)=>use switch
        {
            ControlUse.Hidden=>WithAlpha(IdleFill,0),
            ControlUse.Tube=>WithAlpha(IdleFill,.42f),
            ControlUse.Pressed=>WithAlpha(IdleFill,.48f),
            ControlUse.Grab=>WithAlpha(IdleFill,.50f),
            ControlUse.Boost=>WithAlpha(IdleFill,.56f),
            ControlUse.Menu=>new Color(.015f,.09f,.15f,.82f),
            _=>IdleFill
        };

        public static Color Ring(ControlUse use)=>use switch
        {
            ControlUse.Hidden=>WithAlpha(IdleRing,0),
            ControlUse.Pressed or ControlUse.Grab or ControlUse.Boost=>WithAlpha(IdleRing,.78f),
            ControlUse.Tube=>WithAlpha(IdleRing,.66f),
            _=>IdleRing
        };

        public static Color Thumb(ControlUse use)=>use==ControlUse.Hidden?WithAlpha(IdleThumb,0):
            use==ControlUse.Pressed?WithAlpha(IdleThumb,.86f):IdleThumb;

        public static Color Glow(ControlUse use)=>use switch
        {
            ControlUse.Hidden=>WithAlpha(IdleGlow,0),
            ControlUse.Boost or ControlUse.Grab=>ActiveGlow,
            ControlUse.Tube=>new Color(.07f,.94f,.81f,.38f),
            ControlUse.Pressed=>new Color(.08f,.44f,.53f,.32f),
            _=>IdleGlow
        };

        public static float Alpha(ControlUse use)=>Fill(use).a;

        public static ControlUse FromRide(bool hidden,bool pressed,bool boost,bool grab,bool tube)
        {
            if(hidden) return ControlUse.Hidden;
            if(boost) return ControlUse.Boost;
            if(grab) return ControlUse.Grab;
            if(pressed) return ControlUse.Pressed;
            if(tube) return ControlUse.Tube;
            return ControlUse.Idle;
        }

        public static bool TryLayout(int width,int height,Rect safeArea,float cornerPx,out SafeBounds bounds)
        {
            bounds=default;
            if(!SafeBounds.TryNormalize(width,height,safeArea.xMin,safeArea.yMin,safeArea.xMax,safeArea.yMax,out var inner))
                return false;
            return SafeBounds.TryWithCorner(inner,width,height,cornerPx,out bounds);
        }

        // TouchDeck Place() uses (.105,.306) / (.895,.306). Push inward past notch and corner.
        public static Vector2 PadAnchor(bool left,SafeBounds bounds)
        {
            float x=left?Mathf.Max(PadX,bounds.Left+PadClear):Mathf.Min(1f-PadX,bounds.Right-PadClear);
            float y=Mathf.Max(PadY,bounds.Bottom+PadClear*1.4f);
            return new Vector2(x,y);
        }

        static Color WithAlpha(Color c,float a)
        {
            c.a=a;
            return c;
        }
    }
}
