using UnityEngine;

namespace OceanRush
{
    public enum Grade { None, Perfect, Excellent, Great, Good, Rough, Wipeout }

    public struct Landing
    {
        public Grade Result { get; private set; }
        public float Error { get; private set; }
        public int Score { get; private set; }
        public int Pending { get; private set; }
        public bool Fallen => Result == Grade.Wipeout;

        public static Grade Evaluate(float degrees)
        {
            if (degrees < 3) return Grade.Perfect;
            if (degrees < 10) return Grade.Excellent;
            if (degrees < 20) return Grade.Great;
            if (degrees < 30) return Grade.Good;
            return degrees <= 40 ? Grade.Rough : Grade.Wipeout;
        }

        public void TakeOff()
        {
            if (Fallen) return;
            Result = Grade.None;
            Pending = 100;
        }

        public void CreditFlip() { if (Pending > 0) Pending += 300; }

        public bool Resolve(float degrees)
        {
            if (Pending == 0 || Fallen) return false;
            Error = degrees;
            Result = Evaluate(degrees);
            float multiplier = Result switch
            {
                Grade.Perfect => 3, Grade.Excellent => 2, Grade.Great => 1.5f,
                Grade.Good => 1, Grade.Rough => .5f, _ => 0
            };
            Score += Mathf.RoundToInt(Pending * multiplier);
            Pending = 0;
            return true;
        }
    }

    public enum WaveStyle { Rolling, Steep, Twin }
    public readonly struct BreakProfile
    {
        public readonly WaveStyle Style;
        public readonly float Phase;
        public BreakProfile(WaveStyle style, int seed)
        {
            Style = style;
            Phase = (seed % 997)*.006302f;
        }
    }
}
