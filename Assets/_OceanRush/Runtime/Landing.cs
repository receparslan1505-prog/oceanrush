using UnityEngine;

namespace OceanRush
{
    public enum Trick { None, Front, Back, Spin, Grab, Heel, Reverse, Spin540 }
    public enum Grade { None, Perfect, Excellent, Great, Good, Rough, Wipeout }
    public enum FallCause { None, Angle, Rock, Tube }

    public struct Landing
    {
        public Grade Result { get; private set; }
        public float Error { get; private set; }
        public float? LastAngle { get; private set; }
        public FallCause Cause { get; private set; }
        public int Clean { get; private set; }
        public int Flips { get; private set; }
        public int Score { get; private set; }
        public int Pending { get; private set; }
        public int Combo, Landings, Tricks, BestCombo;
        public Trick Last, PendingTrick, LandedTrick;
        public const int RepeatCap=4;
        public int Repeats {get;private set;}
        private int mask;
        public int Chain {get;private set;}
        public int Flow {get;private set;}
        public int Perfects {get;private set;}
        public int BestFlow {get;private set;}
        public int LongestChain {get;private set;}
        public int RepeatCuts {get;private set;}
        public int RepeatLost {get;private set;}
        int used,pendingCuts,pendingLost;
        public bool Used(Trick kind)=>kind!=Trick.None && (used&(1<<(int)kind))!=0;
        public int Capacity=>1+Mathf.Min(2,Flow/3);
        public static int RepeatShare(Trick last,Trick kind,int streak)=>
            last==kind?Mathf.Min(RepeatCap,streak+1):1;
        public static int RepeatAward(Trick last,Trick kind,int streak)=>
            TrickBook.Base(kind)/RepeatShare(last,kind,streak);
        public bool CanChain(Trick kind)=>Chain<Capacity && kind!=Trick.None && (mask&(1<<(int)kind))==0
            && (kind!=Trick.Spin540 || Scored(Trick.Spin) || Scored(Trick.Reverse));
        public bool Scored(Trick kind)=>kind!=Trick.None && (mask&(1<<(int)kind))!=0;
        public bool Fallen => Result == Grade.Wipeout;
        public const float FallLimit=40f;
        public static int NextFlow(int flow,float degrees)=>
            degrees<20?Mathf.Min(6,flow+1):degrees>FallLimit?0:Mathf.Max(0,flow-1);

        public static Grade Evaluate(float degrees)
        {
            if (degrees < 3) return Grade.Perfect;
            if (degrees < 10) return Grade.Excellent;
            if (degrees < 20) return Grade.Great;
            if (degrees < 30) return Grade.Good;
            return degrees <= FallLimit ? Grade.Rough : Grade.Wipeout;
        }

        public void TakeOff()
        {
            if (Fallen) return;
            Result = Grade.None;
            mask=Chain=pendingCuts=pendingLost=0; Pending = 100; PendingTrick=Trick.None;
        }

        public void CreditFlip() => Credit(Trick.Front);
        public void Credit(Trick kind)
        {
            if(Pending==0 || !CanChain(kind)) return;
            mask|=1<<(int)kind;Chain++;
            PendingTrick=kind;
            int award=RepeatAward(Last,kind,Repeats);
            Pending+=award;
            int lost=TrickBook.Base(kind)-award;
            if(lost>0){pendingCuts++;pendingLost+=lost;}
        }

        public bool Resolve(float degrees) => Resolve(degrees,FallCause.None);

        internal void Crash(FallCause obstacle)
        {
            if(Pending==0)TakeOff();
            // Keep the old impact strength for the spill and haptics, never as a measured angle.
            Resolve(90,obstacle);
        }

        bool Resolve(float degrees,FallCause obstacle)
        {
            if (Pending == 0 || Fallen) return false;
            LandedTrick=degrees>40?Trick.None:PendingTrick;
            Error = degrees;
            Result = Evaluate(degrees);
            if(obstacle==FallCause.None)LastAngle=degrees;
            if(Fallen)Cause=obstacle==FallCause.None?FallCause.Angle:obstacle;
            float multiplier = Result switch
            {
                Grade.Perfect => 3, Grade.Excellent => 2, Grade.Great => 1.5f,
                Grade.Good => 1, Grade.Rough => .5f, _ => 0
            };
            Flow=NextFlow(Flow,degrees);
            if(Fallen) { Combo=Repeats=0; Last=Trick.None; }
            else
            {
                Landings++;
                if(Result==Grade.Perfect)Perfects++;
                BestFlow=Mathf.Max(BestFlow,Flow);
                LongestChain=Mathf.Max(LongestChain,Chain);
                used|=mask;
                RepeatCuts+=pendingCuts;RepeatLost+=pendingLost;
                if(degrees<20)Clean++;
                if(Scored(Trick.Front))Flips++;
                if(Scored(Trick.Back))Flips++;
                Combo++;
                BestCombo=Mathf.Max(BestCombo,Combo);
                if(PendingTrick!=Trick.None)
                {
                    Tricks+=Chain;
                    Repeats=Last==PendingTrick?Mathf.Min(Repeats+1,RepeatCap):1;
                    Last=PendingTrick;
                }
                Score+=Mathf.RoundToInt(Pending*multiplier*(1+.05f*Mathf.Min(Combo-1,15)));
            }
            PendingTrick=Trick.None;
            Pending = 0;
            return true;
        }
    }

    public enum WaveStyle { Rolling, Steep, Twin }
    public readonly struct BreakProfile
    {
        public readonly WaveStyle Style;
        public readonly float Phase;
        public readonly bool Endless;
        public readonly int World, Seed;
        public readonly RideLine Line;
        public bool Traverse=>Line!=RideLine.Classic;
        public float Side=>Line==RideLine.OpenLeft?-1:1;
        public BreakProfile(WaveStyle style, int seed,bool endless=false,int world=0,RideLine line=RideLine.Classic)
        {
            Line=line; Seed=seed; Style = style; Endless=endless; World=world;
            Phase = (seed % 997)*.006302f;
        }
    }
}
