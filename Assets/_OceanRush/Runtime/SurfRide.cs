using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

namespace OceanRush
{
    [DisallowMultipleComponent]
    public sealed class SurfRide : MonoBehaviour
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
        private void OnApplicationFocus(bool focus) { if (!focus) { input.Clear(); waitForRelease=true; } }
        private void OnApplicationPause(bool paused) { if(paused) OnApplicationFocus(false); }
        private readonly Vector3[] vertices = new Vector3[Swell.Side*Swell.Side];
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

        private void BuildRider()
        {
            Deck = new GameObject("Board").transform;
            Deck.SetParent(transform, false);
            Part("Coral rail",Deck,Vector3.zero,new Vector3(.73f,.14f,2.55f),"FF522F");
            Part("Deck",Deck,new Vector3(0,.025f,0),new Vector3(.64f,.12f,2.38f),"FFF1CA");
            Part("Stringer",Deck,new Vector3(0,.04f,0),new Vector3(.095f,.1f,2.35f),"0F5263");
            Body=new GameObject("Surfer").transform;
            Body.SetParent(Deck,false);
            const string Skin="BA6743", Suit="132344", Top="FF6B27", Hair="251B31";
            string suffix="";
            void Ball(string name, Vector3 p, Vector3 size, string color) => Part(name+suffix,Body,p,size,color);
            void Limb(string name, Vector3 a, Vector3 b, float w, string color)
            {
                var bone = Part(name+suffix,Body,(a+b)*.5f,new Vector3(w,((b-a).magnitude+w*.78f)*.5f,w),color,PrimitiveType.Capsule);
                bone.localRotation = Quaternion.FromToRotation(Vector3.up,b-a);
            }
            var hip = new Vector3(-.09f,.76f,-.075f);
            var neck = new Vector3(.09f,1.25f,.11f);
            Ball("Shorts",hip,new Vector3(.30f,.27f,.39f),Suit);
            Limb("Rash guard",hip+Vector3.up*.11f,neck-Vector3.up*.1f,.32f,Top);
            Limb("Collar",neck-Vector3.up*.05f,neck+Vector3.up*.08f,.135f,Skin);
            var head=neck+new Vector3(.035f,.18f,.035f);
            Ball("Head",head,new Vector3(.27f,.33f,.29f),Skin);
            Ball("Hair",head+new Vector3(-.02f,.075f,-.03f),new Vector3(.315f,.25f,.33f),Hair);
            Ball("Bun",head+new Vector3(-.05f,.18f,-.12f),Vector3.one*.16f,Hair);
            for(int sign=-1;sign<=1;sign+=2)
            {
                bool front=sign>0;
                suffix=front?" R":" L";
                var ankle=new Vector3(-.025f,.15f,sign*.42f);
                var knee=new Vector3(front?.14f:.22f,.46f,sign*(front?.48f:.27f));
                var foot=Part(front?"Front foot":"Rear foot",Body,ankle+new Vector3(.045f,-.035f,0),
                    new Vector3(.275f,.095f,.13f),Skin);
                foot.localRotation=Quaternion.Euler(0,front?-26:8,0);
                Limb("Shin",ankle,knee,.12f,Skin);
                Limb("Board shorts",knee,hip+Vector3.forward*(sign*.11f),.192f,Suit);
                var shoulder=neck+new Vector3(-.045f,-.085f,sign*.139f);
                var elbow=shoulder+new Vector3(front?.045f:.21f,-.13f,sign*.26f);
                var hand=elbow+new Vector3(front?.145f:.13f,front?.035f:-.08f,sign*.24f);
                Limb("Sleeve",shoulder,elbow,.125f,Top);
                Limb("Forearm",elbow,hand,.092f,Skin);
                Ball("Hand",hand,new Vector3(.095f,.095f,.14f),Skin);
            }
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
            rider=new RiderPose(Body);
            spill=new Spill(transform,Paint("BDF8FF"));
            motion.Profile=new BreakProfile(waveStyle,seed);
            hud = new RideHud(FindFirstObjectByType<SafeAreaPanel>().transform);
            Advance(0,default);
        }

        private void Update()
        {
            var keys=Keyboard.current;
            bool tap=Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame;
            foreach(var touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
                tap |= touch.phase==UnityEngine.InputSystem.TouchPhase.Began;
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
            motion.Profile=new BreakProfile(waveStyle,seed);
            Body.SetParent(Deck,false);
            Body.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            spill.Reset();
            Shader.SetGlobalFloat("_OceanDive",0);
            impact=0;
            Advance(0,default);
        }

        public void Advance(float seconds, RideCommand command)
        {
            bool wasFlying=motion.Flying, wasFallen=motion.Landing.Fallen;
            motion.Step(seconds,command,launchMode);
            if(wasFallen)
            {
                spill.Animate(seconds,Deck,Body,view,sky);
                return;
            }
            float x=motion.Lateral, z=motion.Distance, t=(float)motion.Time;
            Swell.Fill(vertices,x,z,t,motion.Profile);
            ocean.vertices=vertices;
            ocean.RecalculateNormals();
            ocean.RecalculateBounds();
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
            else pose.rotation *= Quaternion.Euler(-motion.Trim*7,0,0);
            Deck.SetPositionAndRotation(pose.position,pose.rotation);
            impact=wasFlying && !motion.Flying ? 1 : Mathf.Max(0,impact-seconds*3);
            rider.Update(motion,impact,seconds);
            water.SetFloat("_Detail",waterQuality);
            water.SetVector("_Rider", new Vector4(x, z, t, motion.Steering));
            water.SetFloat("_Contact", 1-Mathf.Clamp01(clearance*4));
            hud.Refresh(motion,launchMode);
            ApplyCamera(sideView);
            if(motion.Landing.Fallen)
            {
                input.Clear();
                Body.SetParent(transform,true);
                spill.Begin(pose.position);
                water.SetFloat("_Contact",0);
            }
        }

        public void ApplyCamera(bool side)
        {
            var center = new Vector3(motion.Lateral, cameraHeight, motion.Distance);
            var eye = center + (side ? new Vector3(8,2.9f,-1.5f) : new Vector3(3.4f,3.2f,-6.3f));
            var aim = center + (side ? new Vector3(0,1.05f,2.6f) : new Vector3(-.2f,1.05f,3.3f));
            view.fieldOfView = 48 + (motion.Speed-9)*.62f;
            view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
            sky.position=eye;
        }

        private void OnDrawGizmos()
        {
            if (!Deck) return;
            Gizmos.color=Color.yellow;
            Gizmos.DrawSphere(Deck.TransformPoint(Vector3.forward),.042f);
            Gizmos.DrawSphere(Deck.TransformPoint(Vector3.back),.042f);
        }

        private void OnDestroy()
        {
            hud?.Dispose();
            spill?.Dispose();
            Shader.SetGlobalFloat("_OceanDive",0);
            foreach (var item in owned) if (item) Destroy(item);
        }
    }
}
