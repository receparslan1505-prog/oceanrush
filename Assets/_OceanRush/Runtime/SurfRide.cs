using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

namespace OceanRush
{
    [DisallowMultipleComponent]
    public sealed partial class SurfRide : MonoBehaviour
    {
        public Transform Deck { get; private set; }
        public SurfMotion Motion => motion;
        private SurfMotion motion;
        public WaveStyle waveStyle;
        public int seed;
        [Range(0,2)] public int waterQuality=1;
        public Transform Body { get; private set; }
        private RiderPose rider;
        private Spill spill;
        private float impact;
        private bool waitForRelease;
        public LaunchMode launchMode;
        public bool sideView;
        [Tooltip("Practice and Explore use this break direction. Classic preserves 0.7.0.")]
        public RideLine rideLine=RideLine.OpenRight;
        public WaveFrame CurrentWave => WaveFrame.Sample(motion.Lateral,motion.Distance,
            (float)motion.Time,motion.Profile,motion.Profile.Line);
        private readonly RideInput input = new RideInput();
        private RideHud hud;
        private float cameraHeight;
        private void OnEnable() => EnhancedTouchSupport.Enable();
        private void OnDisable() { StopReplay(); input.Clear(); EnhancedTouchSupport.Disable(); }
        private void OnApplicationFocus(bool focus) { if (!focus) { FlushGhosts(); if(profile!=null) {Persist();if(motion.Course && !finished && !motion.Landing.Fallen && !suspended)PauseRun(true);} FinishSample(); input.Clear(); waitForRelease=true; } }
        private void OnApplicationPause(bool paused) { if(paused) OnApplicationFocus(false); }
        private Vector3[] vertices = new Vector3[Swell.Side*Swell.Side];
        private readonly List<Object> owned = new List<Object>();
        private readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
        private Mesh ocean;
        private Material water;
        private Camera view;
        private Transform sky;

        Shader coastShader;
        private Material Paint(string color, float mode = 0)
        {
            if (palette.TryGetValue(color, out var existing)) return existing;
            if(!coastShader)coastShader=Resources.Load<Shader>("OceanRushCoast");
            var material = new Material(coastShader);
            ColorUtility.TryParseHtmlString("#"+color, out var tint);
            material.SetColor("_Tint", tint);
            material.SetFloat("_Mode", mode);
            if(mode==1 || mode==2)
            {
                material.SetTexture("_Panorama",Resources.Load<Texture2D>("Ingwe"));
                material.SetTexture("_Amber",Resources.Load<Texture2D>("AmberBay"));
                material.SetTexture("_Cloud",Resources.Load<Texture2D>("CloudBay"));
            }
            if(mode==1 || mode==4 || mode==4.25f)material.SetTexture("_Sea",Resources.Load<Texture2D>("SeaDetail"));
            if(mode==1 || mode==7)material.SetTexture("_Sand",Resources.Load<Texture2D>("coast_sand_01"));
            if(mode==7)
            {
                material.SetTexture("_Stone",Resources.Load<Texture2D>("seaside_rock"));
                material.SetTexture("_Ground",Resources.Load<Texture2D>("coast_land_rocks_01"));
            }
            palette.Add(color, material);
            owned.Add(material);
            return material;
        }

        private Transform Part(string label, Transform parent, Vector3 position, Vector3 scale,
            string color, PrimitiveType shape = PrimitiveType.Sphere)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = label;
            part.GetComponent<Collider>().enabled = false;
            part.GetComponent<MeshRenderer>().sharedMaterial = Paint(color);
            var t = part.transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            t.localScale = scale;
            return t;
        }

        private void Start()
        {
            errorLog=LocalErrorLog.Default();
            errorLog.Attach();
            if(DeferBoot(Application.isEditor,Application.isBatchMode))ShowLoading();
            else BuildRide();
        }

        void BuildRide()
        {
            view = Camera.main;
            view.fieldOfView = 46;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.95f,.8f,.65f);
            var sea = new GameObject("Continuous swell",typeof(MeshFilter),typeof(MeshRenderer));
            sea.transform.SetParent(transform,false);
            ocean = new Mesh { name = "Swell" };
            owned.Add(ocean);
            ocean.MarkDynamic();
            ocean.vertices = vertices;
            ocean.triangles = Swell.Indices();
            sea.GetComponent<MeshFilter>().sharedMesh = ocean;
            water = Paint("006F88",1);
            sea.GetComponent<MeshRenderer>().sharedMaterial = water;
            var dome = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dome.name="Sky";
            dome.GetComponent<Collider>().enabled=false;
            dome.GetComponent<MeshRenderer>().sharedMaterial=Paint("A1E6F7",2);
            sky=dome.transform;
            sky.SetParent(transform,false);
            sky.localScale=Vector3.one*800;
            BuildRider();
            BuildWake();BuildLip();BuildShoals();
            spill=new Spill(transform,Paint("BDF8FF"));
            motion.Profile=new BreakProfile(waveStyle,seed);
            var safe=FindFirstObjectByType<SafeAreaPanel>().transform;
            hud = new RideHud(safe);
            InitializeBay(safe);
            Advance(0,default);
            startup=Time.realtimeSinceStartup;
        }

        private void Update()
        {
            if(BootStep())return;
            var keys=Keyboard.current;
            bool tap=Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame;
            var pos=tap?Mouse.current.position.ReadValue():Vector2.zero;
            foreach(var touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
                if(touch.phase==UnityEngine.InputSystem.TouchPhase.Began) { tap=true; pos=touch.screenPosition; break; }
            if(Replaying)
            {
                StepReplay(Time.unscaledDeltaTime,tap || keys!=null && keys.escapeKey.wasPressedThisFrame);
                return;
            }
            if(HandlePanel(tap,pos))
            {
                if(Replaying)return;
                if(LobbySceneMoves(lobby)) { LinkStep(Time.deltaTime); LobbyIdle(Time.deltaTime); }
                else if(finished)
                {
                    if(!motion.Landing.Fallen && FinishCameraActive(finished,lobby,level==null || primary,motion.Flying))
                        rider.Victory=Mathf.MoveTowards(rider.Victory,1,Time.deltaTime*2.6f);
                    rider.Update(motion,0,Time.deltaTime);
                    FrameResult();
                }
                return;
            }
            SampleRun();
            if (keys!=null && keys.rKey.wasPressedThisFrame || motion.Landing.Fallen && tap)
            {
                Restart();
                return;
            }
            if(keys!=null && keys.vKey.wasPressedThisFrame) waterQuality=(waterQuality+1)%3;
            if(!cupRoute.HasValue && keys!=null && keys.tabKey.wasPressedThisFrame)
            {
                waveStyle=(WaveStyle)(((int)waveStyle+1)%3);
                Restart();
                return;
            }
            if(waitForRelease && (keys==null || !keys.spaceKey.isPressed && !keys.wKey.isPressed &&
                !keys.sKey.isPressed && !keys.aKey.isPressed && !keys.dKey.isPressed &&
                !keys.leftArrowKey.isPressed && !keys.rightArrowKey.isPressed &&
                !keys.upArrowKey.isPressed && !keys.downArrowKey.isPressed)) waitForRelease=false;
            if (keys != null && keys.cKey.wasPressedThisFrame) sideView = !sideView;
            if (keys != null && keys.jKey.wasPressedThisFrame)
                launchMode = launchMode == LaunchMode.Natural ? LaunchMode.Release : LaunchMode.Natural;
            input.Airborne(motion.Flying,motion.SpinKind!=Trick.None || motion.Flip!=0);
            Advance(Time.deltaTime,waitForRelease || !RideControlOpen(lobby,finished,suspended,motion.Landing.Fallen) ? default : input.Read());
        }

        public void Restart()
        {
            StopReplay();
            float began=Time.realtimeSinceStartup;
            input.Clear();
            waitForRelease=true;
            resultFramed=false;
            EndBlend();
            rider.Victory=0;
            FinishSample();
            motion.Reset();
            ResetBay();
            Body.SetParent(Deck,false);
            Body.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            spill.Reset();
            music.volume=profile.mute?0:.17f;
            Shader.SetGlobalFloat("_OceanDive",0);
            impact=0;
            Advance(0,default);
            transition=Time.realtimeSinceStartup-began;
        }

        public static float ExploreAirScale(bool exploring,int power,bool flying)=>
            exploring && power==3 && flying ? .65f : 1f;
        public static bool RideControlOpen(bool lobby,bool finished,bool suspended,bool fallen)=>
            !lobby && !finished && !suspended && !fallen;
        public static bool FinishCameraActive(bool finished,bool lobby,bool stageOrEndless,bool flying)=>
            finished && !lobby && stageOrEndless && !flying;
        public static bool RecordBreakKeepsRide=>true;
        public static bool RecordBreakUpdates(bool exploring,bool practice,int points,int record,bool landed,bool collect)=>
            RecordBreakKeepsRide && !exploring && !practice && points>record && (landed || collect);
        public static readonly string[] LobbyActionsTr={"Kariyer","Sonsuz","60 sn yarış","Serbest","Keşif","Mağaza","Görevler","Ayarlar"};
        public static readonly string[] LobbyActionsEn={"Career","Endless","60s sprint","Practice","Explore","Shop","Quests","Settings"};
        public static int LobbyActionCount=>LobbyActionsTr.Length;
        public static string LobbyAction(int index,bool english)=>
            (english?LobbyActionsEn:LobbyActionsTr)[Mathf.Clamp(index,0,LobbyActionCount-1)];
        public static bool LobbySceneMoves(bool lobby)=>lobby;
        public static float LobbyClock(float time,float dt)=>time+Mathf.Max(0,dt);
        public static Vector3 LobbySway(float time)=>new Vector3(.09f*Mathf.Sin(time*.72f),.045f*Mathf.Sin(time*1.15f),0);
        public static float LobbySwayLimit=>.11f;
        public static Vector3 LobbyAim(Vector3 deck)=>deck+new Vector3(-.08f,.78f,0);
        public static Vector3 LobbyBaseEye(Vector3 deck,float aspect,float yaw)
        {
            float fit=Mathf.Max(1,2.2f/Mathf.Max(.01f,aspect));
            return LobbyAim(deck)+fit*(Quaternion.Euler(0,yaw,0)*new Vector3(5.12f,1.95f,2.62f));
        }
        public static Quaternion LobbyBaseRot(Vector3 eye,Vector3 aim,float aspect)=>
            Quaternion.LookRotation(aim-eye)*Quaternion.Euler(0,Mathf.Atan(.59f*aspect*Mathf.Tan(21*Mathf.Deg2Rad))*Mathf.Rad2Deg,0);
        public static Vector3 LobbyEye(Vector3 baseEye,Quaternion baseRot,float time)
        {
            var sway=LobbySway(time);
            return baseEye+baseRot*Vector3.right*sway.x+baseRot*Vector3.up*sway.y;
        }
        public static Vector3 LobbyPageAim(bool boardPreview,Vector3 deck,Vector3 board)=>
            boardPreview?board:LobbyAim(deck);
        public static Vector3 LobbyPageBaseEye(bool boardPreview,Vector3 deck,Vector3 board,float aspect,float yaw)
        {
            if(!boardPreview)return LobbyBaseEye(deck,aspect,yaw);
            float fit=Mathf.Max(1,2.2f/Mathf.Max(.01f,aspect));
            return board+fit*new Vector3(4.95f,.21f,-.15f);
        }
        public static Vector3 LobbyPageEye(bool boardPreview,Vector3 deck,Vector3 board,float aspect,float yaw,float time)
        {
            var aim=LobbyPageAim(boardPreview,deck,board);
            var baseEye=LobbyPageBaseEye(boardPreview,deck,board,aspect,yaw);
            return LobbyEye(baseEye,LobbyBaseRot(baseEye,aim,aspect),time);
        }
        public static bool LobbyKeepsRideClosed=>true;
        void FrameResult()
        {
            var deck=Deck.position;
            var focus=LobbyAim(deck);
            if(!resultFramed || resultDeck!=deck || resultTime!=motion.Time || resultAspect!=view.aspect)
            {
                resultEye=ResultEye(deck,view.aspect,(float)motion.Time,motion.Profile);
                resultDeck=deck;resultTime=motion.Time;resultAspect=view.aspect;resultFramed=true;
            }
            var eye=resultEye;
            view.nearClipPlane=2.4f;
            view.fieldOfView=42;
            view.transform.SetPositionAndRotation(eye,LobbyBaseRot(eye,focus,view.aspect));
            sky.position=eye;
        }
        bool MayaPortrait=>lobby && displayedRider==0 && (page==Page.Bay || page==Page.Shop && shelf==Category.Rider);
        internal const float MayaPortraitFov=28.5f;

        readonly List<Vector3> portraitHull=new();
        (Mesh hull,float aspect,float yaw,bool shop) portraitKey;
        Pose portraitFrame;

        // Fit once in deck space. Neither breathing nor the wave changes the fit.
        Pose MayaPortraitCamera(bool shop,float time)
        {
            var hull=boards[displayedBoard];
            if(portraitKey!=(hull,view.aspect,rotation,shop))
            {
                if(portraitKey.hull!=hull)hull.GetVertices(portraitHull);
                portraitKey=(hull,view.aspect,rotation,shop);
                portraitFrame=MayaPortraitFrame(view.aspect,rotation,shop,portraitHull);
            }
            return MayaPortraitPose(new Pose(Deck.position,Deck.rotation),portraitFrame,time);
        }

        internal static Pose MayaPortraitPose(Pose deck,Pose frame,float time)
        {
            var look=deck.rotation*frame.rotation;
            return new Pose(deck.position+deck.rotation*frame.position+look*(LobbySway(time)*.28f),look);
        }

        internal static Pose MayaPortraitFrame(float aspect,float yaw,bool shop,List<Vector3> hull)
        {
            // Look more along the board on narrow screens, keeping the face close.
            float azimuth=Mathf.Clamp(22*aspect-11,19,40);
            var offset=Quaternion.Euler(-5,yaw+azimuth,0)*Vector3.forward;
            var aim=Vector3.up*(shop?.66f:.755f);
            float half=Mathf.Tan(.5f*MayaPortraitFov*Mathf.Deg2Rad);
            float bias=.60f*aspect*half; // centre of the left 40% pane
            float angle=Mathf.Atan(bias);
            var look=Quaternion.LookRotation(-offset)*Quaternion.Euler(0,angle*Mathf.Rad2Deg,0);
            var inverse=Quaternion.Inverse(look);
            float depth=4.69f*Mathf.Cos(angle)*Mathf.Max(1,1.54f/aspect);
            // Moving back along offset adds depth while keeping x/z = -bias
            // at the aim point. Reserve sway and the shop's drag label as well.
            foreach(var vertex in hull)
            {
                var p=inverse*(vertex-aim);
                float width=(Mathf.Abs(p.x+bias*p.z)+.026f)/(.37f*aspect*half);
                float height=(.013f-p.y)/((shop?.77f:.93f)*half);
                depth=Mathf.Max(depth,Mathf.Max(width,height)-p.z);
            }
            return new Pose(aim+offset*(depth/Mathf.Cos(angle)),look);
        }

        float lobbyTime;
        void LobbyIdle(float dt)
        {
            if(!LobbySceneMoves(lobby) || ocean==null || Deck==null || rider==null || view==null)return;
            lobbyTime=LobbyClock(lobbyTime,dt);
            float x=motion.Lateral,z=motion.Distance,t=lobbyTime;
            Swell.Fill(vertices,x,z,t,motion.Profile);
            ocean.vertices=vertices;
            ocean.RecalculateNormals();
            ocean.bounds=new Bounds(new Vector3(x,0,z),new Vector3(680,36,680));
            var pose=Swell.Board(new Vector3(x,0,z),motion.BoardYaw/32,t,1,motion.Profile);
            Deck.SetPositionAndRotation(pose.position,pose.rotation);
            rider.Update(motion,0,dt);
            if(water!=null)
            {
                water.SetFloat("_Detail",waterQuality);
                water.SetVector("_Rider",new Vector4(x,z,t,0));
            }
            ApplyCollection();
            if(MayaPortrait)return; // FrameProduct already applied the portrait and its sway.
            bool preview=page==Page.Shop && shelf==Category.Board && lobby;
            var board=boardHull!=null?boardHull.position:Deck.position;
            var aim=LobbyPageAim(preview,Deck.position,board);
            var baseEye=LobbyPageBaseEye(preview,Deck.position,board,view.aspect,rotation);
            var baseRot=LobbyBaseRot(baseEye,aim,view.aspect);
            view.nearClipPlane=preview?1.4f:2.4f;
            view.fieldOfView=42;
            view.transform.SetPositionAndRotation(LobbyPageEye(preview,Deck.position,board,view.aspect,rotation,t),baseRot);
            if(sky!=null)sky.position=view.transform.position;
        }

        void DrawSwell(float x,float z,float t)
        {
            Swell.Fill(vertices,x,z,t,motion.Profile);
            ocean.vertices=vertices;
            ocean.RecalculateNormals();
            ocean.bounds=new Bounds(new Vector3(x,0,z),new Vector3(680,36,680));
        }

        public void Advance(float seconds, RideCommand command)
        {
            if(suspended || Replaying || finished)return;
            bool wasFlying=motion.Flying, wasFallen=motion.Landing.Fallen;
            seconds*=ExploreAirScale(Exploring,power,motion.Flying);
            motion.PerfectLandingSlow=profile.perfectLandingSlow;
            motion.Step(seconds,command,launchMode);
            if(wasFallen)
            {
                if(mode==SessionMode.Practice && spill.Age>=1.25f) { Restart();return; }
                rider.Update(motion,0,seconds);
                spill.Animate(seconds,Deck,Body,view,sky);
                float depth=Mathf.Clamp01(spill.Age*1.5f);
                music.volume=profile.mute?0:Mathf.Lerp(.17f,.035f,depth);
                music.pitch=1-depth*.35f;
                wind.volume=0;
                return;
            }
            float x=motion.Lateral, z=motion.Distance, t=(float)motion.Time;
            DrawSwell(x,z,t);
            var center=new Vector3(x,0,z);
            Pose pose=Swell.Board(center,motion.BoardYaw/32,t,1,motion.Profile);
            float clearance = motion.Flying ? Mathf.Max(0,motion.FlightY-pose.position.y) : 0;
            cameraHeight = Mathf.Lerp(cameraHeight,pose.position.y*.64f + clearance*.48f,
                seconds == 0 ? 1 : 1-Mathf.Exp(-6*seconds));
            if (motion.Flying)
            {
                pose.position.y += clearance;
                pose.rotation = motion.AirRotation;
                // Keep the centre of rotation near the hips while flipping.
                var pivot=Vector3.up*.68f;
                pose.position+=pivot-Quaternion.Euler(0,motion.BoardYaw,0)*Quaternion.Euler(motion.Flip,0,0)*pivot;
            }
            else pose.rotation *= Quaternion.Euler(-motion.Trim*7,18*motion.Skills.Carve,-14*motion.Skills.Carve);
            Deck.SetPositionAndRotation(pose.position,pose.rotation);
            if(!lobby) replay.Record(motion.Time,pose);
            Controls(command);
            WakeStep(seconds,wasFlying && !motion.Flying);
            impact=wasFlying && !motion.Flying ? Mathf.Clamp(motion.Touchdown*.16f,.56f,1.32f) : Mathf.Max(0,impact-seconds*3);
            rider.Update(motion,impact,seconds);
            water.SetFloat("_Detail",waterQuality);
            water.SetVector("_Rider", new Vector4(x, z, t, motion.Profile.Traverse?motion.CrossSpeed/Mathf.Max(5,motion.Speed)/.54f:motion.Steering));
            water.SetFloat("_Contact", 1-Mathf.Clamp01(clearance*4));
            BayStep(seconds,wasFlying);
            hud.Refresh(motion,launchMode,Points);
            if(lobby) ApplyCollection();
            else if(finished) FrameResult();
            else
            {
                float target=motion.Attached?1:0;
                faceView=seconds==0?target:Mathf.MoveTowards(faceView,target,seconds*1.45f);
                ApplyCamera(sideView);
            }
            CueStep();
            if(motion.Landing.Fallen && !finished)
            {
                input.Clear();
                Body.SetParent(transform,true);
                spill.Begin(pose,motion);
                water.SetFloat("_Contact",0);
            }
        }

        float faceView;
        public void ApplyCamera(bool side)
        {
            view.nearClipPlane=.3f;
            var center = new Vector3(motion.Lateral, cameraHeight, motion.Distance);
            float tunnel=motion.Barrels?TubeBlend(motion.Distance):0;
            float dynamic=profile.reducedMotion?0:1;
            var eye = center + (side ? new Vector3(8,2.9f,-1.5f) : new Vector3(3.4f,3.2f,-6.3f));
            var aim = center + (side ? new Vector3(0,1.05f,2.6f) : new Vector3(-.2f,1.05f,3.3f));
            if(motion.Profile.Traverse && !side)
            {
                float blend=profile.reducedMotion?.34f:Mathf.SmoothStep(0,1,faceView);
                float s=motion.Profile.Side;
                float ahead=Mathf.Clamp(1.48f+motion.Speed*.105f,2.2f,3.9f);
                eye=center+new Vector3(s*Mathf.Lerp(1.65f,4.85f,blend),2.65f,Mathf.Lerp(-5.25f,-2.9f,blend));
                aim=center+new Vector3(.15f*motion.CrossSpeed,.88f,ahead);
                float tm=(float)motion.Time;
                if(displayedRider==0)
                {
                    // See the compression across the face of the wave. Keep the
                    // route ahead and let the existing passage and tube cameras take over.
                    float altitude=Deck.position.y-Swell.Surface(center.x,center.z,tm,motion.Profile);
                    float close=1-Mathf.Clamp01((altitude-.35f)*.65f);
                    eye=Vector3.Lerp(eye,MayaRideEye(Deck.position,tm,motion.Profile),close);
                    aim=Vector3.Lerp(aim,Deck.position+new Vector3(s*.28f,.65f,1.02f),close);
                }
                float location=motion.Distance%Reef.Period;
                float split=motion.SplitIslandAt(motion.Distance)?1-Mathf.InverseLerp(13,42,Mathf.Abs(location-108)):0;
                float arch=1-Mathf.InverseLerp(11,33,Mathf.Abs(location-180));
                float cave=1-Mathf.InverseLerp(21,41,Mathf.Abs(location-234));
                float passage=Mathf.Max(split,Mathf.Max(arch,cave));
                eye=Vector3.Lerp(eye,Deck.position+new Vector3(0,2.2f,-5),passage);
                aim=Vector3.Lerp(aim,center+new Vector3(0,.8f,4),passage);
                for(int i=1;i<=4;i++)
                {
                    float f=i*.25f;
                    var q=Vector3.Lerp(Deck.position+Vector3.up*.86f,eye,f);
                    float y=Swell.Surface(q.x,q.z,tm,motion.Profile);
                    eye.y+=Mathf.Max(0,(y+.46f-q.y)/f);
                }
                aim.y=Mathf.Max(aim.y,Deck.position.y+.5f);
            }
            if(motion.Flying && !side && !motion.Profile.Traverse)
            {
                // Solve for the descending intersection, then frame the water ahead.
                float flight=.45f;
                for(int i=0;i<3;i++)
                {
                    float y=Swell.Surface(center.x,center.z+flight*motion.Speed,(float)motion.Time+flight,motion.Profile);
                    float v=motion.VerticalSpeed;
                    flight=Mathf.Clamp((v+Mathf.Sqrt(Mathf.Max(0,v*v+21.6f*(motion.FlightY-y))))/10.8f,0,2);
                }
                float height=Mathf.Clamp01((motion.FlightY-Swell.Surface(center.x,center.z,(float)motion.Time,motion.Profile))*.58f);
                aim.z+=height*Mathf.Min(3,flight*motion.Speed*.27f);
                eye.y+=height*(.82f+dynamic*.64f);
                eye.z-=height*1.1f;
            }
            if(motion.Profile.Traverse && tunnel>0)
            {
                var c=new Vector3(center.x,Deck.position.y,center.z);
                eye=Vector3.Lerp(eye,c+new Vector3(0,1.7f,-3.4f),tunnel);
                aim=Vector3.Lerp(aim,c+new Vector3(0,.9f,4),tunnel);
                tunnel=0;
            }
            eye=Vector3.Lerp(eye,center+new Vector3(0,2.1f,-5.2f),tunnel);
            aim=Vector3.Lerp(aim,center+new Vector3(0,.35f,4),tunnel);
            eye.y+=dynamic*impact*.065f*Mathf.Sin(impact*9);
            if(motion.Profile.Endless && !side)
            {
                float floor=Swell.Surface(eye.x,eye.z,(float)motion.Time,motion.Profile)+1.65f;
                float ahead=Swell.Surface(aim.x,aim.z,(float)motion.Time,motion.Profile);
                eye.y=Mathf.Max(eye.y,floor,Deck.position.y+2.65f);
                aim.y=Mathf.Max(aim.y,ahead+.5f,Deck.position.y+.38f);
            }
            view.fieldOfView = 49+dynamic*(motion.Jet*5+Mathf.Clamp(motion.Speed-9,-4,16)*.58f+tunnel*3);
            var look=Quaternion.LookRotation(aim-eye);
            if(motion.Profile.Traverse && !side && !motion.Flying)
            {
                var tip=Deck.forward*outlines[displayedBoard].length*.5f;
                if(displayedRider==0)
                {
                    float fov=view.fieldOfView;
                    look=FrameMayaRide(eye,look,Deck.position,tip,rider.Maya.Crown,ref fov);
                    view.fieldOfView=fov;
                }
                else look=FrameRideBoard(eye,look,Deck.position,tip,view.fieldOfView);
            }
            view.transform.SetPositionAndRotation(eye,look);
            sky.position=eye;
        }

        // The normal route camera clears the chest, which can still leave the
        // feet behind a crest in a bottom turn. Raise the ray from the deck,
        // then stay on that ray at the same viewing distance.
        internal static Vector3 MayaRideEye(Vector3 deck,float time,BreakProfile profile)
        {
            var offset=new Vector3(profile.Side*3.55f,1.10f,-1.5f);
            float distance=offset.magnitude;
            for(int i=1;i<=6;i++)
            {
                float f=i/6f;
                var q=deck+offset*f;
                float surface=Swell.Surface(q.x,q.z,time,profile);
                offset.y=Mathf.Max(offset.y,(surface+.14f-deck.y)/f);
            }
            return deck+offset.normalized*distance;
        }

        // On a steep bank the low tail can push the bun into the score strip.
        // Widen only when the two HUD margins cannot both be met by pitch alone.
        internal static Quaternion FrameMayaRide(Vector3 eye,Quaternion look,Vector3 deck,Vector3 tip,Vector3 crown,ref float fov)
        {
            var inverse=Quaternion.Inverse(look);
            float Elevation(Vector3 point)
            {
                var p=inverse*(point-eye);
                return Mathf.Atan2(p.y,p.z);
            }
            float low=Mathf.Min(Elevation(deck+tip),Elevation(deck-tip));
            float high=Elevation(crown);
            float half=Mathf.Max(Mathf.Tan(fov*.5f*Mathf.Deg2Rad),Mathf.Tan((high-low)*.5f)/.58f);
            fov=2*Mathf.Atan(half)*Mathf.Rad2Deg;
            float pitch=Mathf.Clamp(0,-Mathf.Atan(.50f*half)-low,Mathf.Atan(.68f*half)-high);
            return look*Quaternion.Euler(pitch*Mathf.Rad2Deg,0,0);
        }

        // Keep both tips above the pause button without changing the horizontal route heading.
        internal static Quaternion FrameRideBoard(Vector3 eye,Quaternion look,Vector3 deck,Vector3 tip,float fov)
        {
            var inverse=Quaternion.Inverse(look);
            var nose=inverse*(deck+tip-eye);
            var tail=inverse*(deck-tip-eye);
            float lower=Mathf.Min(Mathf.Atan2(nose.y,nose.z),Mathf.Atan2(tail.y,tail.z));
            float floor=Mathf.Atan(-.5f*Mathf.Tan(.5f*fov*Mathf.Deg2Rad));
            return look*Quaternion.Euler(Mathf.Max(0,floor-lower)*Mathf.Rad2Deg,0,0);
        }

        public static float TubeBlend(float distance)
        {
            float z=distance%140;
            return Mathf.SmoothStep(0,1,Mathf.InverseLerp(24,39,z))*
                (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(102,119,z)));
        }

        private void OnDrawGizmos()
        {
            if (!Deck) return;
            var wave=CurrentWave;
            if(wave.Active)
            {
                Vector3 origin=Deck.position+Vector3.up*.18f;
                Gizmos.color=Color.cyan;
                Gizmos.DrawLine(origin-wave.Crest*3,origin+wave.Crest*3);
                Gizmos.color=Color.green;
                Gizmos.DrawSphere(origin+wave.OpenFace*3,.14f);
                Gizmos.color=Color.blue;
                Gizmos.DrawRay(origin,wave.Forward*2);
            }
            Gizmos.color=Color.yellow;
            Gizmos.DrawSphere(Deck.TransformPoint(Vector3.forward),.042f);
            Gizmos.DrawSphere(Deck.TransformPoint(Vector3.back),.042f);
        }

        private void OnApplicationQuit() { FlushGhosts(); if(profile!=null) {Persist();if(motion.Course && !finished && !motion.Landing.Fallen && !suspended)PauseRun(true);} }

        private void OnDestroy()
        {
            errorLog?.Dispose();
            Shader.SetGlobalFloat("_Weather",0);
            Shader.SetGlobalFloat("_RushWorld",0);
            Shader.SetGlobalFloat("_LensWater",0);
            hud?.Dispose();
            routeMap.Release();
            if(loading)Destroy(loading);
            spill?.Dispose();
            Shader.SetGlobalFloat("_OceanDive",0);
            foreach (var item in owned) if (item) Destroy(item);
        }
    }
}
