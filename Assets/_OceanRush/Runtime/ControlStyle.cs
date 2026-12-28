using UnityEngine;

namespace OceanRush
{
    public enum ControlUse { Hidden, Idle, Tube, Pressed, Grab, Boost, Menu, Spin, Flip }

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
            ControlUse.Grab or ControlUse.Spin or ControlUse.Flip=>WithAlpha(IdleFill,.50f),
            ControlUse.Boost=>WithAlpha(IdleFill,.56f),
            ControlUse.Menu=>new Color(.015f,.09f,.15f,.82f),
            _=>IdleFill
        };

        public static Color Ring(ControlUse use)=>use switch
        {
            ControlUse.Hidden=>WithAlpha(IdleRing,0),
            ControlUse.Pressed or ControlUse.Grab or ControlUse.Boost or ControlUse.Spin or ControlUse.Flip=>WithAlpha(IdleRing,.78f),
            ControlUse.Tube=>WithAlpha(IdleRing,.66f),
            _=>IdleRing
        };

        public static Color Thumb(ControlUse use)=>use==ControlUse.Hidden?WithAlpha(IdleThumb,0):
            use==ControlUse.Pressed?WithAlpha(IdleThumb,.86f):IdleThumb;

        public static Color Glow(ControlUse use)=>use switch
        {
            ControlUse.Hidden=>WithAlpha(IdleGlow,0),
            ControlUse.Boost or ControlUse.Grab or ControlUse.Spin or ControlUse.Flip=>ActiveGlow,
            ControlUse.Tube=>new Color(.07f,.94f,.81f,.38f),
            ControlUse.Pressed=>new Color(.08f,.44f,.53f,.32f),
            _=>IdleGlow
        };

        public static float Alpha(ControlUse use)=>Fill(use).a;

        public static ControlUse FromRide(bool hidden,bool pressed,bool boost,bool grab,bool tube)=>
            FromRide(hidden,pressed,boost,grab,tube,false,false);

        public static ControlUse FromRide(bool hidden,bool pressed,bool boost,bool grab,bool tube,bool spin,bool flip)
        {
            if(hidden) return ControlUse.Hidden;
            if(boost) return ControlUse.Boost;
            if(grab) return ControlUse.Grab;
            if(spin) return ControlUse.Spin;
            if(flip) return ControlUse.Flip;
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

        // Pads live on rail, already a child of SafeAreaPanel. Do not apply screen bounds again.
        public static Vector2 PadAnchor(bool left)=>new Vector2(left?PadX:1f-PadX,PadY);

        // Screen-space placement only, when the pad is not parented to the safe panel.
        public static Vector2 PadAnchor(bool left,SafeBounds bounds)
        {
            float x=left?Mathf.Max(PadX,bounds.Left+PadClear):Mathf.Min(1f-PadX,bounds.Right-PadClear);
            float y=Mathf.Max(PadY,bounds.Bottom+PadClear*1.4f);
            return new Vector2(x,y);
        }

        // Rounded-corner bite for a control that actually sits in a corner. Leave the rest of the panel alone.
        public static Vector2 CornerAnchor(bool left,bool top,SafeBounds area,int width,int height,float cornerPx)
        {
            float cx=Mathf.Max(0,cornerPx)/Mathf.Max(1,width);
            float cy=Mathf.Max(0,cornerPx)/Mathf.Max(1,height);
            float x=left?Mathf.Max(area.Left,cx):Mathf.Min(area.Right,1f-cx);
            float y=top?Mathf.Min(area.Top,1f-cy):Mathf.Max(area.Bottom,cy);
            return new Vector2(x,y);
        }

        static Color WithAlpha(Color c,float a)
        {
            c.a=a;
            return c;
        }
    }
}
