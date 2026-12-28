using UnityEngine;

namespace OceanRush
{
    public enum LaunchMode { Natural, Release }

    public partial struct SurfMotion
    {
        private const double Tick = 1.0 / 120;
        private double remainder, progress;
        private float releaseWindow, crestWindow, cooldown, velocity, ascent;
        private bool releasePending, exhausted;
        private float flip, pitch, bank;
        private int flipDirection;
        private float spin, hold;
        private bool spinning;
        private int spinDir;
        private Trick spinKind;
        public Trick SpinKind => spinKind;
        public bool Grabbing => Flying && hold>.08f;
        public float Yaw => spin;
        private Landing landing;
        public bool PerfectLandingSlow { get; set; }
        const float PerfectSlowDuration = .42f;
        const float PerfectSlowScale = .38f;
        float perfectSlowLeft;
        public float PerfectSlowLeft => perfectSlowLeft;
        public bool Shield,Barrels,Course;
        public float EntrySpeed {get;private set;}
        public float Touchdown {get;private set;}
        public const float FlowCapBase=19f;
        public const float CruiseCap=25f;
        public const float NitroCap=27f;
        public const float SuperNitroCap=32f;
        public static int ClampFlow(int clean)=>Mathf.Clamp(clean,0,6);
        public static float FlowDrive(int clean,float slope)=>ClampFlow(clean)*(.72f+Mathf.Clamp01(-slope)*1.45f);
        public static float Lift(float speed,int clean,float trim)=>4.8f+.16f*(speed-7)+1.35f*trim+.31f*ClampFlow(clean);
        public static float FlowSpeedCap(int clean)=>Mathf.Min(CruiseCap,FlowCapBase+ClampFlow(clean));
        public static float RideSpeedCap(int clean,float speed,float nitroTime,bool super,float dt)=>
            nitroTime>0?(super?SuperNitroCap:NitroCap):Mathf.Max(FlowSpeedCap(clean),speed-10f*dt);
        public static float StreakTrialSpeed(int clean,int steps=120)
        {
            clean=ClampFlow(clean);
            float speed=9f, cap=FlowSpeedCap(clean);
            for(int i=0;i<steps;i++)
                speed=Mathf.Min(cap,speed+(Acceleration(speed,-.28f,0,false)+FlowDrive(clean,-.28f))/120f);
            return speed;
        }
        public static float StreakAirtime(float speed,int clean)=>2f*Lift(speed,clean,0)/10.8f;
        public WaterSkills Skills;
        public int Cleared=>Skills.Cleared;
        public bool HeelSide {get;private set;}
        public static float Center(float z)=>1.55f*Mathf.Sin((z-40)*.069f);
        public static float RadiusAt(float z)=>3.7f+.85f*Mathf.Clamp01(Mathf.Abs(z%140-69)-22);
        public static bool InTube(float z)=>z%140>=40 && z%140<=98;
        public static float TubeAxis(float z,float t,BreakProfile profile)
        {
            if(!profile.Traverse)return Center(z);
            var row=new BreakRow(z,t,profile);
            return row.Side*(row.Bank+2.25f);
        }
        public static bool HitsWall(float z,float x,float height)
        {
            if(!InTube(z)) return false;
            // Test the board and head against the circular wall, open at the bottom.
            float dx=x-Center(z),r=RadiusAt(z);
            float dy=Mathf.Max(1.9f-height,height+1.7f-1.9f);
            return dx*dx+dy*dy>r*r;
        }
        public const float BalanceAssist=9f;
        public static float BalanceWindow=>Landing.FallLimit+BalanceAssist;
        public static float ApplyBalance(float error)=>Mathf.Max(0,error-BalanceAssist);
        public static bool InBalanceWindow(float rawError)=>rawError>Landing.FallLimit && rawError<=BalanceWindow;
        public int Slowdowns {get;private set;}
        public int BalanceSaves {get;private set;}
        void Impact(float error)
        {
            if(Power==4 && PowerTime>0)
            {
                if(InBalanceWindow(error))BalanceSaves++;
                error=ApplyBalance(error);
            }
            int before=landing.Score;
            if(error>Landing.FallLimit && Shield) { Shield=false; error=Landing.FallLimit; }
            landing.Resolve(error);
            if(Power==5 && PowerTime>0 && landing.Combo>1)ExtraScore+=landing.Score-before;
            if(landing.Result==Grade.Perfect && PerfectLandingSlow) { perfectSlowLeft=PerfectSlowDuration; Slowdowns++; }
            if(landing.Fallen) Speed=0;
        }
        public Landing Landing => landing;
        public float Flip => flip;
        public BreakProfile Profile;
        public Quaternion AirRotation => Quaternion.Euler(0,BoardYaw+spin,0)
            * Quaternion.Euler(pitch+flip,0,bank);
        public void Reset() { this = new SurfMotion { Profile=Profile, Speed=9, Energy=1 }; }
        public double Time { get; private set; }
        public float Lateral { get; private set; }
        public float Steering { get; private set; }
        public bool Turned { get; private set; }
        float turnTravel;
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
            if (landing.Fallen) { perfectSlowLeft=0; return; }
            if(perfectSlowLeft>0 && !Flying && PerfectLandingSlow)
            {
                perfectSlowLeft=Mathf.Max(0,perfectSlowLeft-seconds);
                seconds*=PerfectSlowScale;
            }
            if(Flying && !spinning && flipDirection==0 && landing.Chain<landing.Capacity)
            {
                flipDirection=landing.CanChain(command.Flip>0?Trick.Front:Trick.Back)?command.Flip:0;
                if(command.Spin && flipDirection==0) BeginSpin(command.SpinSign);
            }
            if (Time == 0) { Speed = 9; Energy = 1; }
            if(command.Nitro && seconds>0)Fire();
            remainder += Mathf.Max(0,seconds);
            releasePending |= command.Release;
            while (remainder >= Tick && !landing.Fallen)
            {
                remainder -= Tick;
                Simulate((float)Tick, command, mode);
                Time += Tick;
                if(landing.Fallen){NitroTime=PowerTime=0;Reserve=0;Shield=false;Super=false;}
            }
        }

        public static float Acceleration(float speed, float slope, float trim, bool boost)
            => (9-speed)*.85f - 12*slope - trim*1.8f + (boost ? 8 : 0);

        void BeginSpin(int sign)
        {
            bool reverse=sign<0;
            Trick next=reverse
                ? (landing.CanChain(Trick.Reverse)?Trick.Reverse:Trick.None)
                : (landing.CanChain(Trick.Spin)?Trick.Spin:Trick.None);
            if(next==Trick.None && (landing.Scored(Trick.Spin)||landing.Scored(Trick.Reverse)) && landing.CanChain(Trick.Spin540))
                next=Trick.Spin540;
            if(next==Trick.None) return;
            spinning=true; spinKind=next; spinDir=reverse?-1:1;
        }

        private void Simulate(float dt, RideCommand cmd, LaunchMode mode)
        {
            PowerTick(dt);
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

            float oldX=Lateral;
            Steering = cmd.Stick.x;
            Trim = cmd.Stick.y;
            if(Profile.Traverse) TrackFace(dt);
            else Lateral = Mathf.Clamp(Lateral+6*Steering*dt, -Limit, Limit);
            float t=(float)Time;
            float slope=(Swell.Surface(Lateral,Distance+1,t,Profile)-Swell.Surface(Lateral,Distance-1,t,Profile))*.5f;
            float elevation=Swell.Surface(Lateral,Distance,t,Profile);
            float pump=Skills.Stroke(dt,slope,elevation,Steering,Trim,Speed,Flying);
            // Count a deliberate change of course on water, even if the rider returns to centre.
            if(!Turned && !Profile.Traverse)
            {
                if(Flying || Mathf.Abs(Steering)<.2f)turnTravel=0;
                else
                {
                    if(turnTravel*Steering<0)turnTravel=0;
                    turnTravel+=Lateral-oldX;
                    Turned=Mathf.Abs(turnTravel)>=.32f || Skills.Carve!=0;
                }
            }
            if (!Flying)
                Speed=Mathf.Clamp(Speed+pump + dt*(Acceleration(Speed,slope,Trim,Boosting)+FaceDrive+FlowDrive(landing.Flow,slope)+Jet*17),5,RideSpeedCap(landing.Flow,Speed,NitroTime,Super,dt));
            EntrySpeed=Speed;
            float previous=Distance;
            progress += Speed*Tick;
            float level=Profile.Traverse?Swell.Board(new Vector3(Lateral,0,Distance),BoardYaw/32,t+dt,1,Profile).position.y:
                Swell.Surface(Lateral,Distance,t+dt,Profile)+.055f;
            if(Course && CheckReefs(oldX,previous,Flying?FlightY:level))return;
            float tubeX=Barrels?Lateral-TubeAxis(Distance,t+dt,Profile)+Center(Distance):Lateral;
            float floor=Barrels && Profile.Traverse?Swell.Surface(TubeAxis(Distance,t+dt,Profile),Distance,t+dt,Profile)+.055f:level;
            bool wall=Barrels && HitsWall(Distance,tubeX,(Flying?Mathf.Max(level,FlightY):level)-floor);
            if(Barrels)Skills.Tube(dt,previous,Distance,tubeX,Flying,wall);
            if(wall)
            {
                landing.Crash(FallCause.Tube);
                Speed=0;
                Flying=false;
                return;
            }
            if (Flying)
            {
                float freedom=cmd.Grab && Grabbing?.32f:1;
                pitch = Mathf.Clamp(pitch - Trim*110*dt*freedom,-75,75);
                bank = Mathf.Clamp(bank - Steering*90*dt*freedom,-65,65);
                if (flipDirection != 0)
                {
                    flip += flipDirection*600*dt;
                    if (Mathf.Abs(flip)>=360)
                    {
                        landing.Credit(flipDirection>0?Trick.Front:Trick.Back);
                        flipDirection=0;
                        flip=0;
                    }
                }
                if(spinning)
                {
                    spin+=spinDir*720*dt;
                    if(spinDir>0 && spin>=360 || spinDir<0 && spin<=-360)
                    { spin=0; spinning=false; landing.Credit(spinKind); spinKind=Trick.None; }
                }
                if(hold<=0) HeelSide=cmd.Heel;
                hold=cmd.Grab && !spinning && flipDirection==0 && Mathf.Abs(spin)<.01f ? hold+dt:0;
                if(hold>=.36f) landing.Credit(HeelSide?Trick.Heel:Trick.Grab);
                velocity -= 10.8f*dt;
                FlightY += velocity*dt;
                if (velocity <= 0 && FlightY <= level)
                {
                    Touchdown=-velocity;
                    Impact(Swell.LandingError(Lateral,Distance,t+dt,AirRotation,Profile));
                    Flying = false;hold=0;
                    cooldown = .45f;
                    velocity = 0;
                }
                return;
            }

            // Require a real climb before the crest. Tiny ripples cannot retrigger a jump.
            if (cooldown > 0) return;
            if(Profile.Traverse)
            {
                if(!Attached || releaseWindow<=0 || Trim<.28f || Speed<7 || FaceOffset>2.35f)return;
                crestWindow=.1f;
            }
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
            spin=hold=0; spinning=false; spinDir=0; spinKind=Trick.None; pitch=-6; bank=flip=0; flipDirection=0;
            Flying = true;
            Boosting = false;
            Jumps++;
            velocity = Lift(Speed,landing.Flow,Trim);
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

        // The large swell defines the crest. Small cross waves must not reverse steering at a peak.
        internal static float PhaseAt(float x,float z,float time,BreakProfile profile,out float group)
        {
            float phase = profile.Phase + .205f*z + .12f*x - 1.02f*time + .48f*Mathf.Sin(.23f*x + .25f*time);
            group=0;
            if(profile.Endless)
            {
                float late=Mathf.Clamp01(z/1050);
                float band=.5f+.5f*Mathf.Sin(z*.024f+.000007f*z*Mathf.Clamp01(z/900)*900-time*.25f);
                group=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.76f-.39f*late,1,band))*
                    Mathf.SmoothStep(0,1,Mathf.Clamp01(z/240));
                phase+=.85f*Mathf.Sin(z*.048f-time*.19f)+.22f*group*Mathf.Sin(phase);
            }
            return phase;
        }

        public static float Height(float x, float z, float time, BreakProfile profile = default)
        {
            if(profile.Traverse)return new BreakRow(z,time,profile).Height(x);
            float phase=PhaseAt(x,z,time,profile,out float group);
            float main = profile.Style switch
            {
                WaveStyle.Steep => 1.65f*Mathf.Sin(phase)+.5f*Mathf.Sin(2*phase-.65f),
                WaveStyle.Twin => 1.1f*Mathf.Sin(phase)+.76f*Mathf.Sin(2*phase+1.35f),
                _ => 1.12f*Mathf.Sin(phase) + .22f*Mathf.Sin(2*phase - .7f)
            };
            if(profile.World==1) main+=.22f*Mathf.Sin(.27f*z-1.27f*time);
            if(profile.World==2) main+=.21f*Mathf.Cos(.52f*x+.43f*z-1.6f*time);
            return main*(profile.Endless?BayRoute.Intensity(z)*(.84f+group*1.14f):1)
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

        // Compare the deck normal with the local support plane. Yaw by itself is not a landing fault.
        public static float LandingError(float x,float z,float time,Quaternion board,BreakProfile profile)
        {
            var up=board*Vector3.up;
            if(!profile.Traverse)return Vector3.Angle(up,Normal(x,z,time,profile));
            var forward=board*Vector3.forward;
            float heading=Mathf.Atan2(forward.x,forward.z)*Mathf.Rad2Deg;
            var contact=Board(new Vector3(x,0,z),heading/32,time,1,profile);
            return Vector3.Angle(up,contact.rotation*Vector3.up);
        }

        public static Vector3 Normal(float x,float z,float time,BreakProfile profile)
        {
            float x0=Mathf.Floor(x/Spacing)*Spacing,z0=Mathf.Floor(z/Spacing)*Spacing;
            float a=Height(x0,z0,time,profile), b=Height(x0+Spacing,z0,time,profile);
            float c=Height(x0,z0+Spacing,time,profile), d=Height(x0+Spacing,z0+Spacing,time,profile);
            return ((x-x0)+(z-z0)<=Spacing ? new Vector3(a-b,Spacing,a-c)
                : new Vector3(c-d,Spacing,b-d)).normalized;
        }

        public static int[] Indices(int side=Side)
        {
            var indices = new int[(side-1)*(side-1)*6];
            int next = 0;
            for (int row=0; row<side-1; row++)
            for (int col=0; col<side-1; col++)
            {
                int i = row*side+col;
                indices[next++] = i; indices[next++] = i+side; indices[next++] = i+1;
                indices[next++] = i+1; indices[next++] = i+side; indices[next++] = i+side+1;
            }
            return indices;
        }

        public static void Fill(Vector3[] vertices, float x, float z, float time, BreakProfile profile = default)
        {
            float cx = Mathf.Round(x/Spacing)*Spacing, cz = Mathf.Round(z/Spacing)*Spacing;
            int next = 0;
            bool eco=vertices.Length==81*81;
            int radius=eco?40:Radius;
            for (int j=-radius; j<=radius; j++)
            {
                float pz = cz + (eco?EcoOffset(j):Offset(j));
                BreakRow row=profile.Traverse?new BreakRow(pz,time,profile):default;
                for (int i=-radius; i<=radius; i++)
                {
                    float px = cx + (eco?EcoOffset(i):Offset(i));
                    vertices[next++] = new Vector3(px, profile.Traverse?row.Height(px):Height(px,pz,time,profile), pz);
                }
            }
        }

        static float EcoOffset(int index)
        {
            float edge=Mathf.Max(0,Mathf.Abs(index)-19);
            // Preserve the normal grid's horizon while sharing the central contact samples.
            return index*Spacing+Mathf.Sign(index)*edge*edge*.72f;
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
