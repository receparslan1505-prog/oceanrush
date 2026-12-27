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
        private readonly RideInput input = new RideInput();
        private RideHud hud;
        private float cameraHeight;
        private void OnEnable() => EnhancedTouchSupport.Enable();
        private void OnDisable() { input.Clear(); EnhancedTouchSupport.Disable(); }
        private void OnApplicationFocus(bool focus) { if (!focus) { if(profile!=null) Persist(); FinishSample(); input.Clear(); waitForRelease=true; } }
        private void OnApplicationPause(bool paused) { if(paused) OnApplicationFocus(false); }
        private Vector3[] vertices = new Vector3[Swell.Side*Swell.Side];
        private readonly List<Object> owned = new List<Object>();
        private readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
        private Mesh ocean;
        private Material water;
        private Camera view;
        private Transform sky;

        private Material Paint(string color, float mode = 0)
        {
            if (palette.TryGetValue(color, out var existing)) return existing;
            var material = new Material(Resources.Load<Shader>("OceanRushCoast"));
            ColorUtility.TryParseHtmlString("#"+color, out var tint);
            material.SetColor("_Tint", tint);
            material.SetFloat("_Mode", mode);
            if(mode==1 || mode==2)material.SetTexture("_Panorama",Resources.Load<Texture2D>("Ingwe"));
            if(mode==1 || mode==4)material.SetTexture("_Sea",Resources.Load<Texture2D>("SeaDetail"));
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
            BuildWake();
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
            var keys=Keyboard.current;
            bool tap=Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame;
            var pos=tap?Mouse.current.position.ReadValue():Vector2.zero;
            foreach(var touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
                if(touch.phase==UnityEngine.InputSystem.TouchPhase.Began) { tap=true; pos=touch.screenPosition; break; }
            if(HandlePanel(tap,pos)) return;
            SampleRun();
            if (keys!=null && keys.rKey.wasPressedThisFrame || motion.Landing.Fallen && tap)
            {
                Restart();
                return;
            }
            if(keys!=null && keys.vKey.wasPressedThisFrame) waterQuality=(waterQuality+1)%3;
            if(keys!=null && keys.tabKey.wasPressedThisFrame)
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
            Advance(Time.deltaTime,waitForRelease || motion.Landing.Fallen ? default : input.Read());
        }

        public void Restart()
        {
            input.Clear();
            waitForRelease=true;
            motion.Reset();
            ResetBay();
            Body.SetParent(Deck,false);
            Body.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            spill.Reset();
            music.volume=profile.mute?0:.17f;
            Shader.SetGlobalFloat("_OceanDive",0);
            impact=0;
            Advance(0,default);
        }

        public void Advance(float seconds, RideCommand command)
        {
            bool wasFlying=motion.Flying, wasFallen=motion.Landing.Fallen;
            if(Exploring && power==3 && motion.Flying) seconds*=.65f;
            motion.Step(seconds,command,launchMode);
            if(wasFallen)
            {
                if(mode==SessionMode.Practice && spill.Age>=1.25f) { Restart();return; }
                spill.Animate(seconds,Deck,Body,view,sky);
                float depth=Mathf.Clamp01(spill.Age*1.5f);
                music.volume=profile.mute?0:Mathf.Lerp(.17f,.035f,depth);
                music.pitch=1-depth*.35f;
                wind.volume=0;
                return;
            }
            float x=motion.Lateral, z=motion.Distance, t=(float)motion.Time;
            Swell.Fill(vertices,x,z,t,motion.Profile);
            ocean.vertices=vertices;
            ocean.RecalculateNormals();
            ocean.bounds=new Bounds(new Vector3(x,0,z),new Vector3(680,36,680));
            var center=new Vector3(x,0,z);
            Pose pose=Swell.Board(center,motion.Steering,t,1,motion.Profile);
            float clearance = motion.Flying ? Mathf.Max(0,motion.FlightY-pose.position.y) : 0;
            cameraHeight = Mathf.Lerp(cameraHeight,pose.position.y*.64f + clearance*.48f,
                seconds == 0 ? 1 : 1-Mathf.Exp(-6*seconds));
            if (motion.Flying)
            {
                pose.position.y += clearance;
                pose.rotation = motion.AirRotation;
                // Keep the centre of rotation near the hips while flipping.
                var pivot=Vector3.up*.68f;
                pose.position+=pivot-Quaternion.Euler(0,32*motion.Steering,0)*Quaternion.Euler(motion.Flip,0,0)*pivot;
            }
            else pose.rotation *= Quaternion.Euler(-motion.Trim*7,18*motion.Skills.Carve,-14*motion.Skills.Carve);
            Deck.SetPositionAndRotation(pose.position,pose.rotation);
            Controls(command);
            WakeStep(seconds,wasFlying && !motion.Flying);
            impact=wasFlying && !motion.Flying ? Mathf.Clamp(motion.Touchdown*.16f,.56f,1.32f) : Mathf.Max(0,impact-seconds*3);
            rider.Update(motion,impact,seconds);
            water.SetFloat("_Detail",waterQuality);
            water.SetVector("_Rider", new Vector4(x, z, t, motion.Steering));
            water.SetFloat("_Contact", 1-Mathf.Clamp01(clearance*4));
            BayStep(seconds,wasFlying);
            hud.Refresh(motion,launchMode,Points);
            if(lobby) ApplyCollection(); else ApplyCamera(sideView);
            if(motion.Landing.Fallen)
            {
                input.Clear();
                Body.SetParent(transform,true);
                spill.Begin(pose,motion);
                water.SetFloat("_Contact",0);
            }
        }

        public void ApplyCamera(bool side)
        {
            view.nearClipPlane=.3f;
            var center = new Vector3(motion.Lateral, cameraHeight, motion.Distance);
            float tunnel=motion.Barrels?TubeBlend(motion.Distance):0;
            float dynamic=profile.reducedMotion?0:1;
            var eye = center + (side ? new Vector3(8,2.9f,-1.5f) : new Vector3(3.4f,3.2f,-6.3f));
            var aim = center + (side ? new Vector3(0,1.05f,2.6f) : new Vector3(-.2f,1.05f,3.3f));
            if(motion.Flying && !side)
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
            view.fieldOfView = 49+dynamic*(Mathf.Clamp(motion.Speed-9,-4,16)*.58f+tunnel*3);
            view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
            sky.position=eye;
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
            Gizmos.color=Color.yellow;
            Gizmos.DrawSphere(Deck.TransformPoint(Vector3.forward),.042f);
            Gizmos.DrawSphere(Deck.TransformPoint(Vector3.back),.042f);
        }

        private void OnApplicationQuit() { if(profile!=null) Persist(); }

        private void OnDestroy()
        {
            Shader.SetGlobalFloat("_Weather",0);
            Shader.SetGlobalFloat("_RushWorld",0);
            hud?.Dispose();
            spill?.Dispose();
            Shader.SetGlobalFloat("_OceanDive",0);
            foreach (var item in owned) if (item) Destroy(item);
        }
    }
}
