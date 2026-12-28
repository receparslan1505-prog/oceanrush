using UnityEngine;
using System;

namespace OceanRush.Tests
{
    internal static class NavigationChecks
    {
        static void Check(bool ok,string what){if(!ok)throw new Exception("Harbour "+what);}
        public static void Run(SurfRide ride,Action<string> capture)
        {
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var type=typeof(SurfRide);
            var weather=type.GetField("weather",flags);
            var profile=(BaySave)type.GetField("profile",flags).GetValue(ride);
            ride.rideLine=RideLine.OpenRight;
            foreach(var style in new[]{WaveStyle.Rolling,WaveStyle.Steep,WaveStyle.Twin})
            {
                var p=new BreakProfile(style,137,false,0,RideLine.OpenRight);
                var q=Swell.Board(new Vector3(1,0,28),.77f,1,1,p).rotation;
                foreach(float degrees in new[]{0f,9f,20f,42f})
                {
                    float error=Swell.LandingError(1,28,1,q*Quaternion.Euler(0,0,degrees),p);
                    Check(Mathf.Abs(error-degrees)<.1f,"angle "+error);
                }
            }
            Debug.Log("Harbour local landing angles passed");
            weather.SetValue(ride,5);
            ride.PlayCourse(-4);
            Check(ride.Motion.Course && !ride.Motion.Profile.Endless,"mode");
            for(int i=0;i<450 && ride.Motion.Distance<95 && !ride.Motion.Landing.Fallen;i++)
            {
                var m=ride.Motion;
                float goal=m.Distance<22?0:m.Distance<40?-3:m.Distance<59?-8.4f:0;
                float steer=Mathf.Clamp((goal-m.Lateral)*1.3f-.16f*m.CrossSpeed,-1,1);
                ride.Advance(.05f,new RideCommand(new Vector2(steer,0)));
                if(m.Distance<47 && ride.Motion.Distance>=47)capture("Logs/Port-route.png");
            }
            Debug.Log($"Harbour visit {profile.Visited} return {profile.Returned} z {ride.Motion.Distance} x {ride.Motion.Lateral}");
            Check(profile.Visited==1 && profile.Returned==1,"visit and return");
            var save=new BayStore("Library/port-test.json");save.Save(profile);
            var copy=save.Load();
            Check(copy.Visited==1 && copy.Returned==1,"save");
            foreach(int mode in new[]{-1,0})
            {
                ride.PlayCourse(mode);
                Check(!ride.transform.Find("Discovery buoy 0").gameObject.activeSelf,"other mode");
                Check(profile.Visited==1 && profile.Returned==1 && profile.exploreBest==0,"isolation");
            }
            var camera=Camera.main.transform;
            foreach(int preset in new[]{3,4,2})
            {
                weather.SetValue(ride,preset);ride.PlayCourse(-4);ride.Advance(.28f,default);
                var tower=ride.transform.Find("Island 2/Cape lighthouse");
                camera.position=tower.position+new Vector3(32,2,-24);
                camera.LookAt(tower.position+Vector3.up*5);
                capture("Logs/Port-"+preset+".png");
            }
            var old=Vector3.zero;
            for(int i=0;i<600;i++)
            {
                var sky=SurfRide.SkyMix(5,i*.1f);
                Check((sky-old).magnitude<.025f,"sky jump");
                old=sky;
            }
            Check(old.z==1,"sky finish");
            Debug.Log("Harbour checks passed");
        }
    }
}