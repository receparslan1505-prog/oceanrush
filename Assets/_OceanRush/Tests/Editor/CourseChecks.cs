using UnityEngine;
using System;

namespace OceanRush.Tests
{
    internal static class CourseChecks
    {
        static void Require(bool ok,string what)
        {
            if(!ok)throw new Exception("Course check failed: "+what);
        }
        static void Channels()
        {
            foreach(float sign in new[]{-1f,1f})
            foreach(bool risk in new[]{false,true})
            foreach(float speed in new[]{9f,32f})
            {
                var route=new BayRoute{Line=sign>0?RideLine.OpenRight:RideLine.OpenLeft};
                var a=new Vector2(route.X(0,risk)*sign,0);
                for(float z=speed/60;z<Reef.Period*2;z+=speed/60)
                {
                    int id=(int)(z/BayRoute.Gap);
                    float x=Mathf.Lerp(route.X(id,risk),route.X(id+1,risk),z/BayRoute.Gap-id);
                    var b=new Vector2(x*sign,z);
                    Require(Mathf.Abs(a.x-b.x)*60<8.2f,"lane velocity");
                    foreach(var r in Reef.Layout)
                        if(!r.Roof)Require(r.Clearance(a,b,r.At(z))>.12f,"route clearance "+z);
                    a=b;
                }
            }
            Require(Reef.Layout[2].Clearance(new Vector2(0,80),new Vector2(0,130),108)<0,"sweep");
            Debug.Log("Course channels passed: both lines x both breaks x 9/32 m/s");
        }
        static void Powers()
        {
            var m=new SurfMotion{Course=true,Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,RideLine.OpenRight)};
            m.EquipPower(1);
            for(int i=0;i<5;i++)m.Charge();
            Require(m.Reserve==3 && m.Magnet,"reserve cap");
            var fire=new RideCommand(Vector2.zero,nitro:true);
            m.Step(.02f,fire);
            Require(m.Super && m.Reserve==0 && m.Activations==1,"super");
            m.Charge();m.Step(.1f,fire);
            Require(m.Activations==1 && m.Reserve==1,"cooldown");
            m.Reset();Require(m.Reserve==0 && m.NitroTime==0 && !m.Shield,"reset");
            m.Course=true;m.EquipPower(2);
            for(int i=0;i<440 && !m.Landing.Fallen;i++)
            {
                float steer=Mathf.Clamp(-m.Lateral*1.4f-m.CrossSpeed*.14f,-1,1);
                m.Step(.1f,new RideCommand(new Vector2(steer,0)),LaunchMode.Release);
            }
            Require(!m.Shield && m.Landing.Fallen && m.Distance>380 && m.Distance<400,"single shield");
            Debug.Log("Course shield saved first island, second impact ended run");
        }
        static void Fit(SurfRide ride,Action<string> capture)
        {
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            var model=(RiderPose)typeof(SurfRide).GetField("rider",flags).GetValue(ride);
            var camera=Camera.main.transform;
            var mesh=new Mesh();
            var stage=Vector3.up*16;
            void Still(string file)
            {
                var skin=ride.Body.GetComponentInChildren<SkinnedMeshRenderer>();
                if(!skin){capture(file);return;}
                // Several poses are sampled in the same editor frame, before GPU skinning updates.
                skin.BakeMesh(mesh);
                var shot=new GameObject("Pose snapshot");
                shot.transform.SetParent(skin.transform,false);
                shot.AddComponent<MeshFilter>().sharedMesh=mesh;
                shot.AddComponent<MeshRenderer>().sharedMaterial=skin.sharedMaterial;
                skin.enabled=false;
                try {capture(file);}
                finally{skin.enabled=true;shot.SetActive(false);UnityEngine.Object.Destroy(shot);}
            }
            ride.Restart();
            for(int id=0;id<6;id++)
            {
                typeof(SurfRide).GetMethod("FitRider",flags).Invoke(ride,new object[]{id});
                ride.Deck.SetPositionAndRotation(stage,Quaternion.identity);
                camera.position=stage+new Vector3(2.58f,1.18f,-1.17f);
                camera.LookAt(stage+Vector3.up*.86f);
                Still("Logs/Lineup-"+id+".png");
                if(id!=1)continue;
                var skin=ride.Body.GetComponentInChildren<SkinnedMeshRenderer>();
                Require(skin && skin.bones.Length==25 && skin.sharedMesh.vertexCount<65535,"Kai rig");
                foreach(float steer in new[]{-.9f,0,.9f})
                {
                    var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Steep,137,false,0,RideLine.OpenRight)};
                    m.Step(.3f,new RideCommand(new Vector2(steer,0)),LaunchMode.Release);
                    var pose=Swell.Board(new Vector3(m.Lateral,0,m.Distance),m.BoardYaw/32,.3f,1,m.Profile);
                    ride.Deck.SetPositionAndRotation(pose.position,pose.rotation);
                    model.Update(m,.5f,0);
                    skin.BakeMesh(mesh);
                    float l=99,r=99;
                    foreach(var v in mesh.vertices)
                        if(v.z<0)l=Mathf.Min(l,v.y);else r=Mathf.Min(r,v.y);
                    Require(Mathf.Abs(l-.068f)<.012f && Mathf.Abs(r-.068f)<.012f,"sole "+l+" "+r);
                    for(int j=0;j<2;j++)
                    {
                        var bones=skin.bones;
                        int k=3+j*5;
                        float shin=Vector3.Distance(bones[k].position,bones[k+2].position);
                        Require(Mathf.Abs(shin-.403f)<.015f,"shin "+shin);
                    }
                }
                ride.Deck.SetPositionAndRotation(stage,Quaternion.identity);
                foreach(bool heel in new[]{false,true})
                {
                    var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,RideLine.OpenRight)};
                    m.Step(.08f,new RideCommand(Vector2.up,release:true),LaunchMode.Release);
                    m.Step(.17f,new RideCommand(Vector2.zero,grab:true,heel:heel),LaunchMode.Release);
                    Require(m.Grabbing,"grab");
                    model.Update(m,0,0);
                    skin.BakeMesh(mesh);
                    float gap=10;
                    var contact=new Vector3(heel?-model.RearEdge:model.Edge,.055f,heel?-.21f:.21f);
                    foreach(var v in mesh.vertices)gap=Mathf.Min(gap,Vector3.Distance(v,contact));
                    Debug.Log("Course grip "+heel+" "+gap);
                    Require(gap<.055f,"grip "+gap);
                    camera.position=stage+new Vector3(heel?-2.2f:2.2f,1.1f,heel?-1:1);
                    camera.LookAt(stage+Vector3.up*.55f);
                    Still("Logs/Grip-"+heel+".png");
                }
            }
            UnityEngine.Object.Destroy(mesh);
            Debug.Log("Course lineup, knee and sole checks passed");
        }
        public static void Run(SurfRide ride,Action<string> capture)
        {
            Channels();Powers();
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            void Pause(bool value)=>typeof(SurfRide).GetMethod("PauseRun",flags).Invoke(ride,new object[]{value});
            ride.rideLine=RideLine.OpenRight;
            ride.PlayCourse(-3);
            ride.seed=137;ride.Restart();
            ride.Advance(.1f,default);
            var time=ride.Motion.Time;
            Pause(true);ride.Advance(1,default);
            Require(ride.Motion.Time==time,"pause");Pause(false);
            for(int j=0;j<4;j++)
            {
                ride.Restart();
                float x=j==0?0:j==1?3.07f:j==2?3.56f:-5;
                for(int i=0;i<900 && !ride.Motion.Landing.Fallen && ride.Motion.Distance<255;i++)
                {
                    var m=ride.Motion;
                    float target=m.Distance<53?0:m.Distance<140?x:0;
                    float steer=Mathf.Clamp((target-m.Lateral)*1.4f-m.CrossSpeed*.14f,-1,1);
                    ride.Advance(.05f,new RideCommand(new Vector2(steer,0)));
                    if(j==3 && (int)m.Distance!=(int)ride.Motion.Distance && ((int)m.Distance==84 || (int)m.Distance==165 || (int)m.Distance==222))
                        capture("Logs/Reef-"+(int)m.Distance+".png");
                    if(j!=3 && ride.Motion.Distance>127)break;
                }
                var result=ride.Motion;
                Debug.Log($"Course path {j} x {result.Lateral} z {result.Distance} event {result.ReefEvent} points {result.ReefBonus} cells {result.Capsules}");
                if(j==0)Require(result.Landing.Fallen && result.ReefEvent==4 && result.Reserve==0,"fall");
                if(j==1)Require(result.ReefEvent==2 && result.ReefBonus==0,"scrape");
                if(j==2)Require(result.ReefEvent==1 && result.ReefBonus==75,"near pass");
                if(j==3)Require(result.Distance>=255 && !result.Landing.Fallen,"cave exit");
            }
            Fit(ride,capture);
            Debug.Log("Course checks passed");
        }
    }
}