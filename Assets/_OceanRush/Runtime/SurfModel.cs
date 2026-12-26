using UnityEngine;

namespace OceanRush
{
    public enum LaunchMode { Natural, Release }

    public struct SurfMotion
    {
        private const double Tick = 1.0 / 120;
        private double remainder, progress;
        private float releaseWindow, crestWindow, cooldown, velocity, ascent;
        private bool releasePending, exhausted;
        private float flip, pitch, bank;
        private int flipDirection;
        private Landing landing;
        public Landing Landing => landing;
        public float Flip => flip;
        public BreakProfile Profile;
        public Quaternion AirRotation => Quaternion.Euler(0,32*Steering,0)
            * Quaternion.Euler(pitch+flip,0,bank);
        public void Reset() { this = new SurfMotion { Profile=Profile, Speed=9, Energy=1 }; }
        public double Time { get; private set; }
        public float Lateral { get; private set; }
        public float Steering { get; private set; }
        public float Trim { get; private set; }
        public float Distance => (float)progress;
        public float Speed { get; private set; }
        public float Energy { get; private set; }
        public bool Boosting { get; private set; }
        public bool Flying { get; private set; }
        public float FlightY { get; private set; }
        public float VerticalSpeed => velocity;
        public int Jumps { get; private set; }
        public bool NearCrest => !Flying && Speed >= 7 && (crestWindow > 0 || (ascent > .12f && approaching));
        private bool approaching;
        public const float Limit = 12f;

        public void Step(float seconds, RideCommand command, LaunchMode mode = LaunchMode.Natural)
        {
            if (landing.Fallen) return;
            if (Flying && command.Flip != 0 && flipDirection == 0) flipDirection=command.Flip;
            if (Time == 0) { Speed = 9; Energy = 1; }
            remainder += Mathf.Max(0,seconds);
            releasePending |= command.Release;
            while (remainder >= Tick && !landing.Fallen)
            {
                remainder -= Tick;
                Simulate((float)Tick, command, mode);
                Time += Tick;
            }
        }

        public static float Acceleration(float speed, float slope, float trim, bool boost)
            => (9-speed)*.85f - 12*slope - trim*1.8f + (boost ? 8 : 0);

        private void Simulate(float dt, RideCommand cmd, LaunchMode mode)
        {
            releaseWindow = releasePending && !Flying ? .27f : releaseWindow-dt;
            releasePending = false;
            crestWindow -= dt;
            cooldown -= dt;
            if (!cmd.Boost) exhausted = false;
            Boosting = cmd.Boost && !exhausted && !Flying && Energy > 0;
            if (Boosting)
            {
                Energy = Mathf.Max(0, Energy-dt*.4f);
                if (Energy == 0) { exhausted = true; Boosting = false; }
            }
            else if (!cmd.Boost) Energy = Mathf.Min(1,Energy+dt*.23f);

            Steering = cmd.Stick.x;
            Trim = cmd.Stick.y;
            Lateral = Mathf.Clamp(Lateral+6*Steering*dt, -Limit, Limit);
            float t=(float)Time;
            float slope=(Swell.Surface(Lateral,Distance+1,t,Profile)-Swell.Surface(Lateral,Distance-1,t,Profile))*.5f;
            if (!Flying)
                Speed=Mathf.Clamp(Speed + dt*Acceleration(Speed,slope,Trim,Boosting),5,19);
            progress += Speed*Tick;
            float level=Swell.Surface(Lateral,Distance,t+dt,Profile)+.055f;
            if (Flying)
            {
                pitch = Mathf.Clamp(pitch - Trim*110*dt,-75,75);
                bank = Mathf.Clamp(bank - Steering*90*dt,-65,65);
                if (flipDirection != 0)
                {
                    flip += flipDirection*600*dt;
                    if (Mathf.Abs(flip)>=360)
                    {
                        landing.CreditFlip();
                        flipDirection=0;
                        flip=0;
                    }
                }
                velocity -= 10.8f*dt;
                FlightY += velocity*dt;
                if (velocity <= 0 && FlightY <= level)
                {
                    var normal = Swell.Normal(Lateral,Distance,t+dt,Profile);
                    landing.Resolve(Vector3.Angle(AirRotation*Vector3.up,normal));
                    if (landing.Fallen) Speed=0;
                    Flying = false;
                    cooldown = .45f;
                    velocity = 0;
                }
                return;
            }

            // Require a real climb before the crest. Tiny ripples cannot retrigger a jump.
            if (cooldown > 0) return;
            ascent = Mathf.Max(ascent, slope);
            approaching = slope < .12f && slope < ascent;
            if (slope <= .04f && ascent > .12f)
            {
                crestWindow = .17f;
                ascent = 0;
            }
            if (crestWindow <= 0 || Speed < 7 || Trim < -.45f) return;
            if (mode == LaunchMode.Release && releaseWindow <= 0) return;
            landing.TakeOff();
            pitch=-6; bank=flip=0; flipDirection=0;
            Flying = true;
            Boosting = false;
            Jumps++;
            velocity = 4.8f + .16f*(Speed-7) + 1.35f*Trim;
            FlightY = level;
            ascent = crestWindow = releaseWindow = 0;
        }
    }

    public static class Swell
    {
        public const float Spacing = .5f;
        public const int Radius = 64;
        public const int Side = Radius * 2 + 1;

        // Uniform contact grid near the rider, expanding out to the horizon.
        public static float Offset(int index)
        {
            float edge = Mathf.Max(Mathf.Abs(index) - 38, 0);
            return index * Spacing + Mathf.Sign(index) * edge * edge * .45f;
        }

        public static float Height(float x, float z, float time, BreakProfile profile = default)
        {
            float phase = profile.Phase + .205f*z + .12f*x - 1.02f*time + .48f*Mathf.Sin(.23f*x + .25f*time);
            float main = profile.Style switch
            {
                WaveStyle.Steep => 1.65f*Mathf.Sin(phase)+.5f*Mathf.Sin(2*phase-.65f),
                WaveStyle.Twin => 1.1f*Mathf.Sin(phase)+.76f*Mathf.Sin(2*phase+1.35f),
                _ => 1.12f*Mathf.Sin(phase) + .22f*Mathf.Sin(2*phase - .7f)
            };
            return main
                + .32f*Mathf.Sin(.39f*z - .19f*x - 1.48f*time)
                + .09f*Mathf.Sin(.74f*x + .66f*z - 2.3f*time);
        }

        // Interpolate on the exact diagonal used by the visible mesh.
        public static float Surface(float x, float z, float time, BreakProfile profile = default)
        {
            float x0 = Mathf.Floor(x / Spacing)*Spacing, z0 = Mathf.Floor(z / Spacing)*Spacing;
            float u = (x-x0)/Spacing, v = (z-z0)/Spacing;
            float b = Height(x0+Spacing,z0,time,profile), c = Height(x0,z0+Spacing,time,profile);
            if (u+v <= 1)
                return Height(x0,z0,time,profile)*(1-u-v) + b*u + c*v;
            return Height(x0+Spacing,z0+Spacing,time,profile)*(u+v-1) + b*(1-v) + c*(1-u);
        }

        public static Vector3 Normal(float x,float z,float time,BreakProfile profile)
        {
            float x0=Mathf.Floor(x/Spacing)*Spacing,z0=Mathf.Floor(z/Spacing)*Spacing;
            float a=Height(x0,z0,time,profile), b=Height(x0+Spacing,z0,time,profile);
            float c=Height(x0,z0+Spacing,time,profile), d=Height(x0+Spacing,z0+Spacing,time,profile);
            return ((x-x0)+(z-z0)<=Spacing ? new Vector3(a-b,Spacing,a-c)
                : new Vector3(c-d,Spacing,b-d)).normalized;
        }

        public static int[] Indices()
        {
            var indices = new int[(Side-1)*(Side-1)*6];
            int next = 0;
            for (int row=0; row<Side-1; row++)
            for (int col=0; col<Side-1; col++)
            {
                int i = row*Side+col;
                indices[next++] = i; indices[next++] = i+Side; indices[next++] = i+1;
                indices[next++] = i+1; indices[next++] = i+Side; indices[next++] = i+Side+1;
            }
            return indices;
        }

        public static void Fill(Vector3[] vertices, float x, float z, float time, BreakProfile profile = default)
        {
            float cx = Mathf.Round(x/Spacing)*Spacing, cz = Mathf.Round(z/Spacing)*Spacing;
            int next = 0;
            for (int j=-Radius; j<=Radius; j++)
            {
                float pz = cz + Offset(j);
                for (int i=-Radius; i<=Radius; i++)
                {
                    float px = cx + Offset(i);
                    vertices[next++] = new Vector3(px, Height(px,pz,time,profile), pz);
                }
            }
        }

        public static Pose Board(Vector3 center, float steering, float time, float amplitude = 1, BreakProfile profile = default)
        {
            Vector3 forward = Quaternion.Euler(0, 32*steering, 0)*Vector3.forward;
            Vector3 side = Vector3.Cross(Vector3.up, forward);
            float Sample(Vector3 p) => amplitude*Surface(p.x,p.z,time,profile);
            float nose = Sample(center + forward), tail = Sample(center - forward);
            float slope = (Sample(center+.3f*side) - Sample(center-.3f*side))/.6f;
            Vector3 along = forward + Vector3.up*((nose-tail)*.5f);
            Vector3 normal = Vector3.Cross(along, side + Vector3.up*slope);
            center.y = Mathf.Max((nose+tail)*.5f, Sample(center)) + .055f;
            return new Pose(center, Quaternion.LookRotation(along, normal));
        }
    }
}
