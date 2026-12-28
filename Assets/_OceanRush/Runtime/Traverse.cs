using UnityEngine;

namespace OceanRush
{
    public partial struct SurfMotion
    {
        public bool Attached {get;private set;}
        public float FaceOffset {get;private set;}
        public float CrossSpeed {get;private set;}
        public float BoardYaw=>Profile.Traverse?Mathf.Atan2(CrossSpeed,Mathf.Max(5,Speed))*Mathf.Rad2Deg:32*Steering;
        public int Catches {get;private set;}
        float lockout;
        public float Whitewater {get;private set;}
        float FaceDrive=>!Profile.Traverse || Flying?0:Attached?1.8f-2*Trim-Whitewater*3:-Whitewater*2;

        void TrackFace(float dt)
        {
            float t=(float)Time;
            var row=new BreakRow(Distance,t,Profile);
            float side=Profile.Side;
            FaceOffset=row.Offset(Lateral);
            Whitewater=row.Breaking*Mathf.Clamp01(1-FaceOffset);
            if(Time==0) Attached=true;
            lockout-=dt;
            float target=Steering*8.2f;
            if(!Flying)
            {
                if(Mathf.Abs(Steering)>.62f)
                {
                    Attached=false;
                    lockout=.34f;
                }
                var next=new BreakRow(Distance+Speed*.05f,t+.05f,Profile);
                float drift=side*(next.Bank-row.Bank)/.05f;
                if(!Attached && lockout<=0 && Speed>=6 && FaceOffset>.3f && FaceOffset<3.85f &&
                   Mathf.Abs(CrossSpeed-drift)<Speed*.68f && Mathf.Abs(Steering)<.46f)
                {
                    Attached=true;
                    Catches++;
                }
                if(Attached)
                {
                    float desired=2.2f-1.95f*Trim;
                    target=drift+side*(desired-FaceOffset)*2.65f+Steering*4;
                    if(FaceOffset<-.8f || FaceOffset>5.6f)Attached=false;
                }
                CrossSpeed=Mathf.MoveTowards(CrossSpeed,Mathf.Clamp(target,-8.5f,8.5f),dt*23);
            }
            Lateral=Mathf.Clamp(Lateral+CrossSpeed*dt,-Limit,Limit);
            if(Mathf.Abs(Lateral)>=Limit)CrossSpeed=0;
        }
    }

    // Coordinates measured from the nearest crest, positive on the descending face.
    public readonly struct BreakRow
    {
        public readonly float Bank,Spacing,Side,Amplitude,Breaking;
        readonly float ripple;
        public float CrestSpeed=>1.1f+Breaking*Amplitude;
        public BreakRow(float z,float time,BreakProfile p)
        {
            Side=p.Side;
            Bank=-2.2f+2.55f*Mathf.Sin(.098f*z-.36f*time)+1.15f*Mathf.Sin(.047f*z+.47f*time);
            float group=.5f+.5f*Mathf.Sin(.069f*z-.73f*time+p.Phase);
            Spacing=13.4f+1.35f*Mathf.Sin(.048f*z-.42f*time);
            Amplitude=(p.Style==WaveStyle.Steep?3.25f:p.Style==WaveStyle.Twin?2.65f:2.05f)*(.77f+.39f*group);
            Breaking=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.48f,.78f,Mathf.Sin(.155f*z-1.58f*time+p.Phase)));
            ripple=.14f*Mathf.Sin(.63f*z-1.9f*time);
        }
        public float Offset(float x)
        {
            float u=x*Side-Bank;
            return u-Spacing*Mathf.Round(u/Spacing);
        }
        public float Height(float x)
        {
            float angle=Offset(x)*6.283185f/Spacing;
            float lean=.22f+.19f*Breaking;
            float c=Mathf.Cos(angle+lean*(1-Mathf.Cos(angle)));
            return Amplitude*(c+.14f*(2*c*c-1))+ripple;
        }
    }
}