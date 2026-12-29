using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace OceanRush.Tests
{
    internal static class RidePreview
    {
        private const string Request="Library/OceanRush.preview";
        private const string Active="OceanRush.PreviewActive";
        private const string Replay="OceanRush.ReplayPreview";
        private static Vector3 front, rear;
        private static int samples;
        private static bool capturedJump;

        [InitializeOnLoadMethod]
        private static void Init()
        {
            if(Application.isBatchMode) return;
            if(SessionState.GetBool(Active,false)) EditorApplication.update+=Check;
            else if(File.Exists("Library/OceanRush.replay")) EditorApplication.delayCall+=PreviewReplay;
            else if(File.Exists(Request)) EditorApplication.delayCall+=Begin;
        }

        [MenuItem("Ocean Rush/Verify result replay")]
        static void PreviewReplay()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall+=PreviewReplay;
                return;
            }
            if(File.Exists("Library/OceanRush.replay"))
                File.Move("Library/OceanRush.replay","Logs/ReplayRequest-"+System.DateTime.UtcNow.Ticks);
            var scene=SceneManager.GetActiveScene();
            if(scene.isDirty || SceneManager.sceneCount!=1)return;
            if(scene.path=="")EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            if(SceneManager.GetActiveScene().path!="Assets/Scenes/SampleScene.unity")return;
            SessionState.SetBool(Replay,true);
            Begin();
        }

        [MenuItem("Ocean Rush/Preview ride and verify feet")]
        private static void Begin()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall+=Begin;
                return;
            }
            if(File.Exists("Library/OceanRush.runchecks"))
            {
                EditorApplication.delayCall+=Begin;
                return;
            }
            if(File.Exists(Request)) File.Delete(Request);
            var scene=SceneManager.GetActiveScene();
            if(scene.path!="Assets/Scenes/SampleScene.unity" || scene.isDirty)
            {
                Debug.LogWarning("Ocean Rush: open the saved SampleScene to preview.");
                return;
            }
            if(!Object.FindFirstObjectByType<SurfRide>())
            {
                new GameObject("Surf Ride",typeof(SurfRide));
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            SessionState.SetBool(Active,true);
            samples=0;
            capturedJump=false;
            EditorApplication.update-=Check;
            EditorApplication.update+=Check;
            EditorApplication.EnterPlaymode();
        }

        private static void Check()
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode) { Stop(); return; }
            if(!Application.isPlaying || Time.timeSinceLevelLoad<.25f) return;
            var ride=Object.FindFirstObjectByType<SurfRide>();
            if(!ride || !ride.Deck || Time.timeSinceLevelLoad>12)
            {
                Debug.LogError("Ocean Rush preview timed out or missing board");
                Stop();
                return;
            }
            if(SessionState.GetBool(Replay,false))
            {
                try { BayReview.VerifyReplay(ride,Capture); }
                finally { Stop(); }
                return;
            }
            if(File.Exists("Library/OceanRush.traverse"))
            {
                File.Delete("Library/OceanRush.traverse");
                try {
                    if(File.Exists("Library/OceanRush.port"))
                    {
                        File.Delete("Library/OceanRush.port");
                        NavigationChecks.Run(ride,Capture);
                    }
                    else if(File.Exists("Library/OceanRush.living"))
                    {
                        File.Delete("Library/OceanRush.living");
                        LivingChecks.Run(ride,Capture);
                    }
                    else if(File.Exists("Library/OceanRush.course"))
                    {
                        File.Delete("Library/OceanRush.course");
                        CourseChecks.Run(ride,Capture);
                    }
                    else TraverseChecks.Run(ride,Capture);
                }
                finally { Stop(); }
                return;
            }
            var deck=ride.Deck;
            var f=deck.InverseTransformPoint(ride.Body.Find("Front foot").position);
            var r=deck.InverseTransformPoint(ride.Body.Find("Rear foot").position);
            if(samples==0) { front=f; rear=r; }
            if(Vector3.Distance(front,f)>.0001f || Vector3.Distance(rear,r)>.0001f)
            {
                Debug.LogError("Ocean Rush: foot drift");
                Stop();
                return;
            }
            if(samples++==0) Compare(ride,"approach");
            if(!capturedJump && ride.Motion.Flying && Mathf.Abs(ride.Motion.VerticalSpeed)<.6f)
            {
                Compare(ride,"apex");
                capturedJump=true;
            }
            if(capturedJump && !ride.Motion.Flying && samples>5)
            {
                Debug.Log($"Ocean Rush preview: {samples} stable samples, distance {ride.Motion.Distance:F2} m");
                Compare(ride,"landing");
                try { ride.rideLine=RideLine.Classic; CheckRide(ride); }
                finally { Stop(); }
            }
        }

        private static void CheckRide(SurfRide ride)
        {
            if(ride.Motion.Landing.Fallen) throw new System.Exception("Neutral ride fell");
            for(int q=0;q<=2;q++)
            {
                ride.waterQuality=q;
                ride.Advance(0,default);
                Capture($"Logs/water-{q}.png");
            }
            ride.waterQuality=1;
            foreach(WaveStyle style in System.Enum.GetValues(typeof(WaveStyle)))
            {
                ride.waveStyle=style;
                ride.Restart();
                ride.Advance(.4f,default);
                Capture($"Logs/course-{style}.png");
            }
            ride.waveStyle=WaveStyle.Rolling;
            ride.Restart();
            ride.Advance(.24f,new RideCommand(Vector2.right));
            CloseUp(ride,"carve");
            ride.Restart();
            for(int i=0;i<120 && !ride.Motion.Flying;i++) ride.Advance(.04f,default);
            CloseUp(ride,"launch");
            ride.Advance(.30f,new RideCommand(Vector2.zero,false,false,1));
            Capture("Logs/flip.png");
            ride.Advance(.42f,new RideCommand(Vector2.up));
            ride.Advance(.4f,new RideCommand(Vector2.up));
            if(!ride.Motion.Landing.Fallen) ride.Advance(.8f,new RideCommand(Vector2.up));
            if(!ride.Motion.Landing.Fallen) throw new System.Exception("Wipeout not triggered");
            var sound=ride.transform.Find("Splash").GetComponent<AudioSource>();
            if(!sound || !sound.isPlaying) throw new System.Exception("Splash sound did not start");
            ride.Advance(.3f,default);
            Capture("Logs/splash.png");
            ride.Advance(1.1f,default);
            Capture("Logs/dive.png");
            if(ride.Body.parent==ride.Deck)
                throw new System.Exception("Spill effects missing");
            var screen=InputSystem.AddDevice<Touchscreen>();
            try
            {
                InputSystem.QueueStateEvent(screen,new UnityEngine.InputSystem.LowLevel.TouchState {
                    touchId=11, position=Screen.safeArea.center, phase=UnityEngine.InputSystem.TouchPhase.Began
                });
                InputSystem.Update();
                ride.SendMessage("Update");
                if(ride.Motion.Landing.Fallen || ride.Body.parent!=ride.Deck || sound.isPlaying)
                    throw new System.Exception("Tap did not reset spill");
                Debug.Log("Ocean Rush demo: splash audio and touch retry passed");
            }
            finally { InputSystem.RemoveDevice(screen); }
            for(int i=0;i<20;i++)
            {
                ride.Restart();
                if(ride.Motion.Distance!=0 || ride.Body.parent!=ride.Deck || ride.Motion.Landing.Fallen)
                    throw new System.Exception("Retry state leaked");
                ride.Advance(.05f,new RideCommand(Vector2.right,true));
            }
            BayReview.Run(ride,Capture);
            Debug.Log("Ocean Rush demo checks passed: 3 water levels, 3 courses, flip, spill, 20 retries");
        }

        private static void CloseUp(SurfRide ride,string stage)
        {
            var camera=Camera.main;
            var aim=ride.Deck.position+Vector3.up*.8f;
            var eye=aim+new Vector3(3.2f,1.1f,-1.15f);
            camera.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
            camera.fieldOfView=35;
            try { Capture($"Logs/pose-{stage}.png"); }
            finally { ride.ApplyCamera(ride.sideView); }
        }

        private static void Compare(SurfRide ride,string stage)
        {
            foreach(var side in new[]{false,true})
            {
                ride.ApplyCamera(side);
                Capture($"Logs/{stage}-{(side ? "side" : "follow")}.png");
            }
            ride.ApplyCamera(ride.sideView);
            CloseUp(ride,stage);
        }

        private static void Capture(string path)
        {
            var camera=Camera.main;
            var old=camera.targetTexture;
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(960,540,24);
            var texture=new Texture2D(960,540,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=target;
                camera.Render();
                RenderTexture.active=target;
                texture.ReadPixels(new Rect(0,0,960,540),0,0);
                File.WriteAllBytes(path,texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=old;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(texture);
            }
        }

        private static void Stop()
        {
            SessionState.SetBool(Replay,false);
            SessionState.SetBool(Active,false);
            EditorApplication.update-=Check;
            EditorApplication.delayCall+=()=>{if(EditorApplication.isPlaying) EditorApplication.ExitPlaymode();};
        }
    }
}
