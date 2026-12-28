using UnityEngine;

namespace OceanRush
{
    // Zero preserves existing scenes and saves. Right/Left are viewed facing the wave's travel.
    public enum RideLine { Classic, OpenRight, OpenLeft }

    public readonly struct WaveFrame
    {
        public readonly Vector3 Forward;
        public readonly Vector3 Crest;
        public readonly Vector3 OpenFace;
        public bool Active => Forward.sqrMagnitude>.5f;

        WaveFrame(Vector3 forward,RideLine line)
        {
            Forward=forward;
            Crest=Vector3.Cross(Vector3.up,forward);
            OpenFace=line==RideLine.OpenLeft ? -Crest : Crest;
        }

        public static WaveFrame Sample(float x,float z,float t,BreakProfile profile,RideLine line)
        {
            if(line==RideLine.Classic)return default;
            if(profile.Traverse)
            {
                var a=new BreakRow(z-.25f,t,profile);
                var b=new BreakRow(z+.25f,t,profile);
                float index=Mathf.Round((x*a.Side-a.Bank)/a.Spacing);
                float bend=2*(b.Bank-a.Bank+index*(b.Spacing-a.Spacing));
                return new WaveFrame(new Vector3(a.Side,0,-bend).normalized,
                    profile.Side>0?RideLine.OpenLeft:RideLine.OpenRight);
            }
            // Increasing phase points toward the advancing face even at a crest or trough.
            // Only the endless profile bends the Z component.
            Vector3 gradient;
            if(profile.Endless)
            {
                const float h=Swell.Spacing;
                float dx=Swell.PhaseAt(x+h,z,t,profile,out _)-Swell.PhaseAt(x-h,z,t,profile,out _);
                float dz=Swell.PhaseAt(x,z+h,t,profile,out _)-Swell.PhaseAt(x,z-h,t,profile,out _);
                gradient=new Vector3(dx,0,dz);
            }
            else gradient=new Vector3(.12f+.48f*.23f*Mathf.Cos(.23f*x+.25f*t),0,.205f);
            return new WaveFrame(gradient.sqrMagnitude>1e-10f ? gradient.normalized : Vector3.forward,line);
        }
    }
}