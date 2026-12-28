namespace OceanRush
{
    public enum TutorialStep { LeaveWave, CatchWave, Turn, Nitro, Completed, Skipped, Expired }

    // Create once at the start of a traverse course, before the first physics step.
    public sealed class TutorialFlow
    {
        public const double Seconds=60;
        public TutorialStep Step { get; private set; }=TutorialStep.LeaveWave;
        public bool Active => Step!=TutorialStep.Completed && Step!=TutorialStep.Skipped && Step!=TutorialStep.Expired;

        public void Skip()
        {
            if(Active) Step=TutorialStep.Skipped;
        }

        static bool IsTurn(SurfaceMove move) => move==SurfaceMove.BottomTurn || move==SurfaceMove.Cutback ||
            move==SurfaceMove.Carve || move==SurfaceMove.Snap || move==SurfaceMove.Reentry;

        // Call once with the two sides of SurfMotion.Step. A held input cannot re-use an old award.
        public void Observe(in SurfMotion before,in SurfMotion after)
        {
            if(!Active || after.Time<=before.Time) return;
            if(after.Time>=Seconds)
            {
                Step=TutorialStep.Expired;
                return;
            }
            if(!after.Profile.Traverse || !after.Course || after.Landing.Fallen) return;
            switch(Step)
            {
                case TutorialStep.LeaveWave:
                    if(!after.Flying && !after.Attached && (after.Steering>.62f || after.Steering<-.62f))
                        Step=TutorialStep.CatchWave;
                    break;
                case TutorialStep.CatchWave:
                    if(after.Catches>before.Catches) Step=TutorialStep.Turn;
                    break;
                case TutorialStep.Turn:
                    if(after.Skills.Bonus>before.Skills.Bonus && IsTurn(after.Skills.Last))
                        Step=TutorialStep.Nitro;
                    break;
                case TutorialStep.Nitro:
                    if(after.Activations>before.Activations) Step=TutorialStep.Completed;
                    break;
            }
        }

        public string Prompt(bool english,in SurfMotion motion) => Step switch
        {
            TutorialStep.LeaveWave => english?"Drag firmly sideways to leave the wave.":
                "Dalgadan ayrılmak için parmağını iyice yana sürükle.",
            TutorialStep.CatchWave => english?"Steer back to the wave, then ease off to catch it.":
                "Dalgaya geri dön, yaklaşınca yön parmağını kaldır.",
            TutorialStep.Turn => english?"Hold sideways in the trough for a bottom turn.":
                "Dalganın dibinde yana sürükle ve parmağını orada tut.",
            TutorialStep.Nitro when motion.Reserve==0 => english?"Collect a turquoise capsule on the water.":
                "Sudayken turkuaz bir kapsül topla.",
            TutorialStep.Nitro => english?"Tap NITRO while on the water.":
                "Sudayken NITRO düğmesine dokun.",
            _ => string.Empty
        };

        public static string SkipLabel(bool english) => english?"Skip":"Atla";
    }
}
