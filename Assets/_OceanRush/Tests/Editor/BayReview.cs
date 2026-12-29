using UnityEngine;
using UnityEditor.Media;
using UnityEngine.InputSystem;
using System.IO;

namespace OceanRush.Tests
{
    static class BayReview
    {
        public static void VerifyReplay(SurfRide ride,System.Action<string> capture)
        {
            if(!ride.testingLegacy)throw new System.Exception("Preview needs a temporary profile");
            ride.PlayCourse(0);
            for(int i=0;i<650 && !ride.Done && !ride.Motion.Landing.Fallen;i++)
                ride.Advance(.1f,Pilot(ride.Motion,0));
            if(!ride.Done)throw new System.Exception("No result");
            var canvas=Object.FindAnyObjectByType<SafeAreaPanel>().GetComponentInParent<Canvas>();
            void Shot(string name)
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=Camera.main;
                canvas.planeDistance=Camera.main.nearClipPlane+.05f;
                Canvas.ForceUpdateCanvases();
                capture("Logs/"+name+".png");
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                Canvas.ForceUpdateCanvases();
            }
            var profile=typeof(SurfRide).GetField("profile",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(ride);
            string saved=JsonUtility.ToJson(profile);
            var result=(ride.Motion.Time,ride.Points,ride.Passed,ride.Deck.position,ride.Deck.rotation);
            var eye=Camera.main.transform.position;
            Shot("ReplayResult");
            foreach(bool cancel in new[]{false,true})
            {
                var label=System.Array.Find(canvas.GetComponentsInChildren<UnityEngine.UI.Text>(),x=>x.text=="Hareketi izle" || x.text=="Watch replay");
                var pos=RectTransformUtility.WorldToScreenPoint(null,label.transform.position);
                typeof(SurfRide).GetMethod("HandlePanel",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)
                    .Invoke(ride,new object[]{true,pos});
                if(ride.Deck.gameObject.activeSelf)throw new System.Exception("Replay did not start");
                ride.Advance(.1f,default);
                ride.StepReplay(1.8f,false);
                if(!cancel)Shot("ReplayPlaying");
                ride.StepReplay(5,cancel);
                if(!cancel)ride.StepReplay(.1f,false);
                if(!ride.Done || !ride.Deck.gameObject.activeSelf || Camera.main.transform.position!=eye ||
                    result!=(ride.Motion.Time,ride.Points,ride.Passed,ride.Deck.position,ride.Deck.rotation) ||
                    saved!=JsonUtility.ToJson(profile))throw new System.Exception("Replay changed the result or profile");
            }
            Debug.Log("OR-090: replay finished, cancelled and restored result, camera and profile");
        }

        static void VerifyPanel(SurfRide ride,System.Action<string> capture)
        {
            var screen=InputSystem.AddDevice<Touchscreen>();
            int id=50;
            void Tap(float x,float y)
            {
                Canvas.ForceUpdateCanvases();
                var touch=new UnityEngine.InputSystem.LowLevel.TouchState {
                    touchId=id++,position=Screen.safeArea.min+Vector2.Scale(Screen.safeArea.size,new Vector2(x,y)),
                    phase=UnityEngine.InputSystem.TouchPhase.Began
                };
                InputSystem.QueueStateEvent(screen,touch);
                InputSystem.Update();
                ride.SendMessage("Update");
                touch.phase=UnityEngine.InputSystem.TouchPhase.Ended;
                InputSystem.QueueStateEvent(screen,touch);
                InputSystem.Update();
            }
            try
            {
                Tap(.82f,.237f);
                if(!ride.Lobby) throw new System.Exception("Result to home");
                var canvas=Object.FindFirstObjectByType<SafeAreaPanel>().GetComponentInParent<Canvas>();
                void Shot(string name)
                {
                    canvas.renderMode=RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera=Camera.main;canvas.planeDistance=Camera.main.nearClipPlane+.05f;
                    Canvas.ForceUpdateCanvases();
                    capture("Logs/"+name+".png");
                    canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                    Canvas.ForceUpdateCanvases();
                }
                Shot("CareerHome");
                Tap(.88f,.39f);Shot("Explore");
                Tap(.55f,.23f);
                for(int i=0;i<24;i++)ride.Advance(.1f,default);
                Shot("Storm");
                Tap(.06f,.08f);Tap(.88f,.39f);
                Tap(.56f,.56f);Tap(.82f,.56f);
                Tap(.55f,.23f);
                if(!ride.Motion.Barrels) throw new System.Exception("Barrel selection failed");
                for(int i=0;i<110 && ride.Motion.Distance<65;i++)ride.Advance(.1f,new RideCommand(Vector2.down,false));
                if(ride.Motion.Landing.Fallen || ride.Motion.Distance<65) throw new System.Exception("Barrel entry failed");
                Shot("NightBarrel");
                for(int i=0;i<60 && ride.Motion.Distance<104;i++)ride.Advance(.1f,new RideCommand(Vector2.down,false));
                if(ride.Motion.Cleared!=1)throw new System.Exception("Exit failed");
                if(ride.Motion.Skills.ExitBonus<=250 || ride.Motion.Skills.IdealSeconds<=0)throw new System.Exception("Line bonus");
                Shot("ExitLine");
                Tap(.06f,.08f);
                Debug.Log("Explore: storm, night, tube exit passed");
                Tap(.88f,.39f);Tap(.82f,.56f);
                for(int power=1;power<=3;power++)
                {
                    Tap(.55f,.39f);Tap(.55f,.23f);
                    if(ride.Motion.Shield!=(power==2))throw new System.Exception("Shield selection");
                    for(int j=0;j<120;j++)ride.Advance(.1f,Pilot(ride.Motion,1));
                    if(ride.Motion.Landing.Fallen || (ride.Motion.Time<11.95)!=(power==3))
                        throw new System.Exception("Power timing "+power+" "+ride.Motion.Time);
                    Debug.Log($"Explore: power {power} score {ride.Points} stars {ride.route.Stars} time {ride.Motion.Time}");
                    if(power==3)Shot("Night");
                    Tap(.06f,.08f);Tap(.88f,.39f);
                }
                Tap(.82f,.23f);
                void Drag()
                {
                    int finger=id++;
                    void Send(float x,UnityEngine.InputSystem.TouchPhase phase)
                    {
                        InputSystem.QueueStateEvent(screen,new UnityEngine.InputSystem.LowLevel.TouchState{
                            touchId=finger,phase=phase,position=Screen.safeArea.min+Vector2.Scale(Screen.safeArea.size,new Vector2(x,.5f))
                        });
                        InputSystem.Update();ride.SendMessage("Update");
                    }
                    Send(.1f,UnityEngine.InputSystem.TouchPhase.Began);
                    Send(.37f,UnityEngine.InputSystem.TouchPhase.Moved);
                    Send(.37f,UnityEngine.InputSystem.TouchPhase.Ended);
                }
                string Balance()=>GameObject.Find("Balance").GetComponent<UnityEngine.UI.Text>().text;
                var balance=Balance();
                var original=ride.Body.Find("Head").GetComponent<MeshFilter>().sharedMesh;
                var board=ride.Deck.Find("Shaped board");
                var stock=board.GetComponent<MeshFilter>().sharedMesh;
                for(int category=0;category<3;category++)
                {
                    Tap(.56f,.23f);
                    Tap(.50f+.18f*category,.56f);
                    var models=new System.Collections.Generic.HashSet<Mesh>();
                    int count=category==0?6:category==1?12:3;
                    for(int j=0;j<count;j++)
                    {
                        var model=category==0?ride.Body.Find("Head"):board;
                        models.Add(model.GetComponent<MeshFilter>().sharedMesh);
                        if(category==0)
                        {
                            var pose=new RiderPose(ride.Body){Style=j};
                            var movement=new SurfMotion();
                            float initial=ride.Body.Find("Front foot").localPosition.y;
                            for(int step=0;step<21;step++)
                            {
                                movement.Step(.04f,new RideCommand(new Vector2(Mathf.Sin(step),-.65f),true));
                                pose.Update(movement,step==7?1:0,.04f);
                                foreach(string foot in new[]{"Front foot","Rear foot"})
                                {
                                    var f=ride.Body.Find(foot);
                                    if(Mathf.Abs(f.localPosition.y-initial)>.0001f || Mathf.Abs(f.localPosition.z)>.421f ||
                                       Mathf.Abs(f.localPosition.y+f.GetComponent<MeshFilter>().sharedMesh.bounds.min.y-.068f)>.001f)
                                        throw new System.Exception("Stance lost on "+j);
                                }
                            }
                            pose.Update(ride.Motion,0,0);
                        }
                        if(category<2)Shot((category==0?"Rider":"Board")+j);
                        if(category==0 && j==1)
                        {
                            var skin=ride.Body.GetComponentInChildren<SkinnedMeshRenderer>();
                            if(!skin || skin.bones.Length!=25 || !skin.sharedMaterial.mainTexture)
                                throw new System.Exception("Kai skin or texture missing");
                            var camera=Camera.main.transform;
                            var saved=new Pose(camera.position,camera.rotation);
                            var focus=ride.Deck.position+Vector3.up*.85f;
                            camera.position=focus+new Vector3(2.75f,.32f,-.93f);
                            camera.LookAt(focus);
                            capture("Logs/KaiClose.png");
                            camera.position=focus+new Vector3(-2.85f,.5f,-1);
                            camera.LookAt(focus);
                            capture("Logs/KaiBack.png");
                            camera.SetPositionAndRotation(saved.position,saved.rotation);
                        }
                        if(j<count-1)Tap(.89f,.37f);
                    }
                    if(category<2)
                    {
                        var before=category==0?Camera.main.transform.rotation:board.rotation;
                        Drag();
                        if(Quaternion.Angle(before,category==0?Camera.main.transform.rotation:board.rotation)<60)
                            throw new System.Exception("Drag preview "+category);
                        Shot("Rotation"+category);
                    }
                    if(category<2 && models.Count!=count)throw new System.Exception("Product mesh missing "+category);
                    Tap(.92f,.88f);
                    if(!ride.Lobby || Balance()!=balance || !ride.Body.gameObject.activeSelf ||
                       ride.Body.Find("Head").GetComponent<MeshFilter>().sharedMesh!=original ||
                       board.GetComponent<MeshFilter>().sharedMesh!=stock ||
                       GameObject.Find("Title").GetComponent<UnityEngine.UI.Text>().text!="OCEAN RUSH")
                        throw new System.Exception("Shop close changed equipped item or balance");
                }
                Debug.Log("Studio: 18 models, 252 foot samples, 2 drags and 3 close checks passed");
                Tap(.82f,.56f);
                ride.seed=137;ride.Restart();
                float minFoam=999,maxFoam=-999;
                var spray=ride.transform.Find("Island 0").Find("Break spray");
                for(int j=0;j<420;j++)
                {
                    ride.Advance(.1f,new RideCommand(Vector2.down,true));
                    if(spray.gameObject.activeSelf)
                    {
                        minFoam=Mathf.Min(minFoam,spray.position.y);
                        maxFoam=Mathf.Max(maxFoam,spray.position.y);
                    }
                    if(j==54)Shot("Reef");
                    if(j==272)Shot("Swell");
                }
                if(ride.Motion.Landing.Fallen)throw new System.Exception("Downtrim on endless");
                if(maxFoam-minFoam<.1f)throw new System.Exception("Shore spray static");
                Debug.Log($"Studio: wave-driven spray range {minFoam:F2} to {maxFoam:F2}");
                Tap(.06f,.08f);
                Tap(.56f,.23f); // shop
                Tap(.86f,.56f); // worlds
                Tap(.89f,.37f); Shot("SunsetShop");
                Tap(.56f,.23f); // buy sunset
                Tap(.92f,.88f); // close shop
                Tap(.82f,.56f); // endless
                ride.Advance(.8f,default);
                if(ride.Motion.Profile.World!=1) throw new System.Exception("Sunset not equipped");
                capture("Logs/Sunset.png");
                var cam=Camera.main.transform;
                var originalPose=new Pose(cam.position,cam.rotation);
                for(int i=0;i<4;i++)
                {
                    var land=ride.transform.Find("Island "+i);
                    var center=land.position;
                    cam.position=center+new Vector3(-Mathf.Sign(center.x)*31,16,-28);
                    cam.LookAt(center+Vector3.up*(i==1?8:4));
                    var wall=land.Find(i==1?"Headland 01":"Headland 02");
                    bool visible=wall && wall.gameObject.activeSelf;
                    if(wall)wall.gameObject.SetActive(true);
                    capture("Logs/Island"+i+".png");
                    if(wall)wall.gameObject.SetActive(visible);
                }
                cam.SetPositionAndRotation(originalPose.position,originalPose.rotation);
                Tap(.06f,.08f);Tap(.56f,.23f);Tap(.89f,.37f);Tap(.56f,.23f);Tap(.92f,.88f);
                Tap(.82f,.56f);ride.Advance(.8f,default);
                if(ride.Motion.Profile.World!=2) throw new System.Exception("Coral not equipped");
                capture("Logs/Coral.png");
                Tap(.06f,.08f);Tap(.56f,.23f);Tap(.89f,.37f);Tap(.56f,.23f);Tap(.92f,.88f);
                Debug.Log("Bay run: world purchase and switch passed");
                Tap(.895f,.236f); // Settings
                Tap(.55f,.675f);Tap(.83f,.675f);
                Tap(.56f,.565f); // English
                if(GameObject.Find("Title").GetComponent<UnityEngine.UI.Text>().text!="Settings") throw new System.Exception("Translation");
                Tap(.82f,.56f);Tap(.56f,.395f);Tap(.82f,.395f);
                Tap(.56f,.23f);
                Tap(.75f,.23f);
                if(ride.waterQuality!=0) throw new System.Exception("Eco profile");
                Shot("Controls");
                Tap(.89f,.23f);
                Tap(.83f,.56f);
                if(ride.Done || ride.Lobby || !ride.Motion.Profile.Endless) throw new System.Exception("Endless start");
                ride.Advance(.1f,new RideCommand(Vector2.down,true));
                if(Mathf.Abs(Camera.main.fieldOfView-49)>.01f)throw new System.Exception("Reduced camera");
                Tap(.06f,.08f);
                if(!ride.Lobby) throw new System.Exception("Home tap");
                Tap(.56f,.56f);Tap(.56f,.56f);
                if(ride.Lobby || ride.Motion.Profile.Endless) throw new System.Exception("First level tap");
                ride.PlayCourse(0); // Resume chapter may be 16–20. Replay the recorded training course.
                for(int j=0;j<16;j++)ride.Advance(.1f,new RideCommand(Vector2.left*.25f,false));
                if(!ride.transform.Find("Pace rider").gameObject.activeSelf)throw new System.Exception("Ghost missing");
                Shot("Ghost");
                File.Delete(Path.Combine(Application.temporaryCachePath,"review-"+ride.GetEntityId().GetHashCode()+"-0.json"));
                Debug.Log("Bay run: results, language, settings, endless, home and first course taps passed");
            }
            finally { InputSystem.RemoveDevice(screen); }
        }

        internal static RideCommand Pilot(SurfMotion m,int stage)
        {
            if(!m.Flying)
            {
                float steer=stage==0 && m.Time<.29f ? .85f : 0;
                return new RideCommand(Vector2.right*steer,m.Time%4<2);
            }
            // Predict touchdown using the same fixed steps. Correct pitch before contact.
            var probe=m;
            int ticks=0;
            while(probe.Flying && ticks<300) { probe.Step(1f/120,default); ticks++; }
            var normal=Swell.Normal(probe.Lateral,probe.Distance,(float)probe.Time,m.Profile);
            float target=Mathf.Atan2(normal.z,normal.y)*Mathf.Rad2Deg;
            float pitch=Mathf.DeltaAngle(0,m.AirRotation.eulerAngles.x);
            float trim=m.Flip==0 && m.Yaw==0 ? Mathf.Clamp((pitch-target)/11,-.6f,.6f) : 0;
            int trick=stage==2?1:stage==4?3:stage>=5?1:stage<0?m.Jumps%4+1:0;
            return new RideCommand(Vector2.up*trim,false,false,ticks>77?(trick==1?1:trick==2?-1:0):0,
                trick==3 && ticks>64,trick==4);
        }

        public static void Run(SurfRide ride,System.Action<string> capture)
        {
            var timer=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<20;i++)
            {
                ride.PlayCourse(i);
                for(int j=0;j<650 && !ride.Done && !ride.Motion.Landing.Fallen;j++)
                {
                    ride.Advance(.1f,Pilot(ride.Motion,i));
                    if(i==0 && j==10) capture("Logs/Bay.png");
                }
                Debug.Log($"Bay level {i+1} passed={ride.Passed} score={ride.Points} time={ride.Motion.Time} jumps={ride.Motion.Jumps} clean={ride.Motion.Landing.Clean} flips={ride.Motion.Landing.Flips} error={ride.Motion.Landing.Error}");
                if(!ride.Passed) throw new System.Exception("Bay level incomplete "+(i+1));
            }
            Debug.Log("Bay run: 20 stages completed in "+timer.Elapsed.TotalSeconds+" s");
            VerifyPanel(ride,capture);
            ride.PlayCourse(-2);
            for(int j=0;j<610 && !ride.Done;j++) ride.Advance(.1f,Pilot(ride.Motion,2));
            if(!ride.Done) throw new System.Exception("Sprint failed");
            ride.PlayCourse(-3);
            ride.SendMessage("FitRider",1);
            for(int j=0;j<620;j++)
            {
                ride.Advance(.1f,Pilot(ride.Motion,2));
                if(j==11)capture("Logs/KaiRide.png");
                if(j%60==0)
                {
                    var baked=new Mesh();
                    try
                    {
                        ride.Body.GetComponentInChildren<SkinnedMeshRenderer>().BakeMesh(baked);
                        var v=baked.vertices;
                        float floorL=99,floorR=99;
                        foreach(var p in v)
                        {
                            if(p.z<0)floorL=Mathf.Min(floorL,p.y);
                            else floorR=Mathf.Min(floorR,p.y);
                        }
                        if(Mathf.Abs(floorL-.068f)>.012f || Mathf.Abs(floorR-.068f)>.012f)
                            throw new System.Exception($"Kai feet {floorL} {floorR}");
                        var faces=baked.triangles;
                        for(int t=0;t<faces.Length;t+=3)
                        for(int k=0;k<3;k++)
                        {
                            float edge=Vector3.Distance(v[faces[t+k]],v[faces[t+(k+1)%3]]);
                            if(!float.IsFinite(edge) || edge>.39f)
                                throw new System.Exception("Kai stretched triangle "+edge);
                        }
                    }
                    finally { Object.Destroy(baked); }
                }
            }
            if(!ride.Body.GetComponentInChildren<SkinnedMeshRenderer>())throw new System.Exception("Kai missing in practice");
            ride.SendMessage("FitRider",(object)0);
            if(ride.Body.GetComponentInChildren<SkinnedMeshRenderer>())
                throw new System.Exception("Kai still active after rider switch");
            if(ride.Done || ride.Motion.Landing.Fallen) throw new System.Exception("Free ride failed");
            Debug.Log("Bay run: sprint and practice passed");
            if(!File.Exists("Library/OceanRush.movie")) return;
            File.Delete("Library/OceanRush.movie");
            ride.PlayCourse(-1);
            ride.seed=0;ride.Restart();
            const int fps=20,w=960,h=540;
            var camera=Camera.main;
            var target=RenderTexture.GetTemporary(w,h,24);
            var texture=new Texture2D(w,h,TextureFormat.RGBA32,false);
            var old=camera.targetTexture;
            var active=RenderTexture.active;
            var attr=new VideoTrackAttributes {width=w,height=h,frameRate=new MediaRational(fps),includeAlpha=false};
            Directory.CreateDirectory("Builds");
            try
            {
                using var encoder=new MediaEncoder("Builds/ParadiseBay.mp4",attr);
                camera.targetTexture=target;
                bool caught=false;
                for(int i=0;i<180*fps;i++)
                {
                    ride.Advance(1f/fps,Pilot(ride.Motion,-1));
                    if(ride.Motion.Landing.Fallen) throw new System.Exception("Bay run ended "+i+" angle "+ride.Motion.Landing.Error);
                    camera.Render();
                    RenderTexture.active=target;
                    texture.ReadPixels(new Rect(0,0,w,h),0,0,false);
                    if(!encoder.AddFrame(texture)) throw new System.Exception("Bay video frame failed");
                    if(!caught && ride.Motion.Landing.Combo>=15 && ride.transform.Find("Spinner dolphin").position.y>1.4f)
                    {
                        File.WriteAllBytes("Logs/Dolphins.png",texture.EncodeToPNG());caught=true;
                    }
                    if(i%600==0) Debug.Log($"Bay video {i/fps}s combo={ride.Motion.Landing.Combo}");
                }
                Debug.Log($"Bay run 180s distance={ride.Motion.Distance} combo={ride.Motion.Landing.Combo} stars={ride.route.Stars} double={caught}");
            }
            finally
            {
                camera.targetTexture=old;RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target); Object.DestroyImmediate(texture);
            }
        }
    }
}
