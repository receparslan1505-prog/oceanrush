using UnityEngine;

namespace OceanRush
{
    public enum SurfaceMove { None, Pump, BottomTurn, Cutback, TubeExit }

    // Stepped with SurfMotion at 120 Hz, including when the renderer misses frames.
    public struct WaterSkills
    {
        public SurfaceMove Last {get;private set;}
        public float Feedback {get;private set;}
        public int Bonus {get;private set;}
        public int LastAward {get;private set;}
        public int Pumps {get;private set;}
        public float TubeSeconds {get;private set;}
        public float IdealSeconds {get;private set;}
        public float CurrentLine {get;private set;}
        public int Cleared {get;private set;}
        public int ExitBonus {get;private set;}
        public float Carve {get;private set;}
        public float Spray {get;private set;}
        public float Compression=>Mathf.Clamp01(load/.22f);
        public bool Loaded=>window>0;
        float load,window,lockout,arc,previousSteer,reverseTime,turnLock,entered,ideal;
        int paidTube;
        bool released,inside;
        void Report(SurfaceMove move,int points)
        {
            Last=move; LastAward=points; Bonus+=points; Feedback=1.05f;
        }
        public float Stroke(float dt,float slope,float elevation,float steer,float trim,float speed,bool air)
        {
            Feedback=Mathf.Max(0,Feedback-dt);
            lockout-=dt;turnLock-=dt;window-=dt;reverseTime-=dt;
            Spray=Mathf.Max(0,Spray-dt*2.8f);
            Carve=Mathf.MoveTowards(Carve,0,dt*2.5f);
            if(air)
            {
                load=window=arc=previousSteer=reverseTime=0;released=false;
                return 0;
            }
            float impulse=0;
            if(trim<-.48f && slope<-.055f && lockout<=0)
            {
                load+=dt;
                if(load>=.16f)window=.84f;
                released=false;
            }
            else
            {
                load=0;
                if(trim>-.25f)released=true;
            }
            if(window>0 && released && trim>.35f && slope>.025f && lockout<=0)
            {
                impulse=3.35f; Pumps++; window=0;lockout=1.05f;
                Report(SurfaceMove.Pump,0);
            }
            // Remember the last committed edge briefly through the neutral stick zone.
            float strength=Mathf.Abs(steer);
            if(strength>.48f)
            {
                bool reversed=reverseTime>0 && steer*previousSteer<-.32f;
                if(reversed && elevation>.48f && Mathf.Abs(slope)<.24f && speed>=6 && turnLock<=0)
                {
                    Report(SurfaceMove.Cutback,175);
                    Carve=Mathf.Sign(steer);Spray=1;turnLock=1.25f;arc=0;
                }
                if(reversed)arc=0;
                previousSteer=steer;reverseTime=.26f;
                if(elevation<-.34f && speed>=6)
                {
                    arc+=strength*dt;
                    if(arc>=.22f && slope>-.03f && turnLock<=0)
                    {
                        Report(SurfaceMove.BottomTurn,100);
                        Carve=.52f*Mathf.Sign(steer);Spray=.58f;turnLock=1.25f;arc=0;
                    }
                }
                else arc=0;
            }
            else arc=0;
            return impulse;
        }

        public void Tube(float dt,float previous,float z,float x,bool flying,bool collided)
        {
            bool now=SurfMotion.InTube(z);
            if(collided){inside=false;CurrentLine=0;return;}
            if(now)
            {
                if(!inside){inside=true;entered=ideal=0;}
                entered+=dt;TubeSeconds+=dt;
                float error=Mathf.Abs(x-SurfMotion.Center(z));
                CurrentLine=flying?0:Mathf.Clamp01(1-error/2.6f);
                if(!flying && error<1.05f){ideal+=dt;IdealSeconds+=dt;}
            }
            else if(inside && SurfMotion.InTube(previous))
            {
                inside=false; CurrentLine=0;
                int tube=1+Mathf.FloorToInt(previous/140);
                if(tube<=paidTube || entered<=0)return;
                paidTube=tube;
                Cleared++;
                int award=250+Mathf.RoundToInt(350*ideal/entered);
                ExitBonus+=award;Report(SurfaceMove.TubeExit,award);
            }
        }
    }
}
