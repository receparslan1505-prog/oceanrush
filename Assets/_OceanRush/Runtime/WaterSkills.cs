using UnityEngine;

namespace OceanRush
{
    public enum SurfaceMove { None, Pump, BottomTurn, Cutback, TubeExit, Snap, Floater, Reentry, Carve }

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
        public const int TubeBase=250;
        public const int TubeLineBonus=350;
        public const int TubeMax=TubeBase+TubeLineBonus;
        public static int TubeAward(float ideal,float entered)=>
            entered<=0?0:TubeBase+Mathf.RoundToInt(TubeLineBonus*Mathf.Clamp01(ideal/entered));
        public float Carve {get;private set;}
        public float Spray {get;private set;}
        public float Compression=>Mathf.Clamp01(load/.22f);
        public bool Loaded=>window>0;
        float load,window,lockout,arc,previousSteer,reverseTime,turnLock,entered,ideal;
        float floatHold,carveHold;
        bool peaked;
        int paidTube;
        bool released,inside;
        void Report(SurfaceMove move,int points)
        {
            Last=move; LastAward=points; Bonus+=points; Feedback=1.05f;
            used|=1<<(int)move;
        }
        int used;
        public bool Used(SurfaceMove move)=>move!=SurfaceMove.None && (used&(1<<(int)move))!=0;
        public float Stroke(float dt,float slope,float elevation,float steer,float trim,float speed,bool air)
        {
            Feedback=Mathf.Max(0,Feedback-dt);
            lockout-=dt;turnLock-=dt;window-=dt;reverseTime-=dt;
            Spray=Mathf.Max(0,Spray-dt*2.8f);
            Carve=Mathf.MoveTowards(Carve,0,dt*2.5f);
            if(air)
            {
                load=window=arc=previousSteer=reverseTime=floatHold=carveHold=0;released=peaked=false;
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
                Report(SurfaceMove.Pump,TrickBook.Base(SurfaceMove.Pump));
            }
            // Remember the last committed edge briefly through the neutral stick zone.
            float strength=Mathf.Abs(steer);
            bool reversed=false;
            if(strength>.48f)
            {
                reversed=reverseTime>0 && steer*previousSteer<-.32f;
                if(reversed && elevation>.48f && Mathf.Abs(slope)<.24f && speed>=6 && turnLock<=0)
                {
                    Report(SurfaceMove.Cutback,TrickBook.Base(SurfaceMove.Cutback));
                    Carve=Mathf.Sign(steer);Spray=1;turnLock=1.25f;arc=0;
                }
                if(reversed)arc=0;
                previousSteer=steer;reverseTime=.26f;
                if(elevation<-.34f && speed>=6)
                {
                    arc+=strength*dt;
                    if(arc>=.22f && slope>-.03f && turnLock<=0)
                    {
                        Report(SurfaceMove.BottomTurn,TrickBook.Base(SurfaceMove.BottomTurn));
                        Carve=.52f*Mathf.Sign(steer);Spray=.58f;turnLock=1.25f;arc=0;
                    }
                }
                else arc=0;
            }
            else arc=0;
            if(elevation>.48f) peaked=true;
            if(turnLock<=0 && speed>=6)
            {
                if(elevation>.48f && strength>.72f && trim<-.18f && !reversed)
                {
                    Report(SurfaceMove.Snap,TrickBook.Base(SurfaceMove.Snap));
                    Carve=Mathf.Sign(steer);Spray=.86f;turnLock=1.25f;
                }
                else if(peaked && slope<-.08f && elevation>.12f && elevation<.52f && strength>.5f)
                {
                    Report(SurfaceMove.Reentry,TrickBook.Base(SurfaceMove.Reentry));
                    Carve=.7f*Mathf.Sign(steer);Spray=.74f;turnLock=1.25f;peaked=false;
                }
            }
            if(elevation>.55f && strength<.28f && trim>.22f && speed>=6) floatHold+=dt;
            else floatHold=0;
            if(floatHold>=.28f && turnLock<=0)
            {
                Report(SurfaceMove.Floater,TrickBook.Base(SurfaceMove.Floater));
                Spray=.42f;turnLock=1.25f;floatHold=0;
            }
            if(elevation>-.28f && elevation<.32f && strength>.55f && speed>=6) carveHold+=dt;
            else carveHold=0;
            if(carveHold>=.32f && turnLock<=0)
            {
                Report(SurfaceMove.Carve,TrickBook.Base(SurfaceMove.Carve));
                Carve=.48f*Mathf.Sign(steer);Spray=.5f;turnLock=1.25f;carveHold=0;
            }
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
                int award=TubeAward(ideal,entered);
                ExitBonus+=award;Report(SurfaceMove.TubeExit,award);
            }
        }
    }
}
