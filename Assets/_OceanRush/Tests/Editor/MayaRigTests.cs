using NUnit.Framework;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace OceanRush.Tests
{
    public sealed class MayaRigTests
    {
        Transform body;
        RiderPose pose;
        SkinnedMeshRenderer skin;
        Mesh snapshot;
        float originalWet;

        [SetUp]
        public void SetUp()
        {
            originalWet=Shader.GetGlobalFloat("_SuitWet");
            body=new GameObject("Pose targets").transform;
            void Target(string name)=>new GameObject(name).transform.SetParent(body,false);
            foreach(string name in new[]{"Shorts","Rash guard","Collar","Head","Rear foot","Front foot"})Target(name);
            foreach(string name in new[]{"Shin","Board shorts","Sleeve","Forearm","Hand"})
            {
                Target(name+" L");
                Target(name+" R");
            }
            body.Find("Rear foot").SetLocalPositionAndRotation(new Vector3(.018f,.108f,-.42f),Quaternion.Euler(0,8,0));
            body.Find("Front foot").SetLocalPositionAndRotation(new Vector3(.018f,.108f,.42f),Quaternion.Euler(0,-26,0));
            pose=new RiderPose(body){Maya=new MayaRig(body)};
            skin=pose.Maya.Root.GetComponent<SkinnedMeshRenderer>();
            snapshot=new Mesh();
        }

        [TearDown]
        public void TearDown()
        {
            Shader.SetGlobalFloat("_SuitWet",originalWet);
            Object.DestroyImmediate(snapshot);
            Object.DestroyImmediate(body.gameObject);
            Object.DestroyImmediate(pose.Maya.Skin);
            Object.DestroyImmediate(pose.Maya.Fabric);
        }

        [Test]
        public void OneAtlasAndSkinWithinMobileBudget()
        {
            Assert.That(skin.sharedMesh.triangles.Length/3,Is.InRange(8000,15000));
            Assert.AreEqual(1,skin.sharedMaterials.Length);
            Assert.AreEqual(1024,skin.sharedMaterial.mainTexture.width);
            Assert.AreEqual(1024,skin.sharedMaterial.mainTexture.height);
            Assert.AreEqual(18,skin.bones.Length);
        }

        [TestCase(-1f)]
        [TestCase(0f)]
        [TestCase(1f)]
        public void BothSolesStayOnDeckWhileCarving(float steer)
        {
            var motion=new SurfMotion{Profile=new BreakProfile(WaveStyle.Steep,137,false,0,RideLine.OpenRight)};
            motion.Step(.3f,new RideCommand(new Vector2(steer,0)),LaunchMode.Release);
            foreach(float impact in new[]{0f,.5f,1f})
            {
                pose.Update(motion,impact,0);
                skin.BakeMesh(snapshot);
                float rear=10,front=10;
                foreach(var v in snapshot.vertices)
                    if(v.z<0)rear=Mathf.Min(rear,v.y);else front=Mathf.Min(front,v.y);
                Assert.AreEqual(.068f,rear,.001f);
                Assert.AreEqual(.068f,front,.001f);
            }
        }

        [TestCase(RideLine.OpenLeft)]
        [TestCase(RideLine.OpenRight)]
        public void BottomTurnKeepsTheDeckInSight(RideLine line)
        {
            var profile=new BreakProfile(WaveStyle.Rolling,137,false,0,line);
            float clearance=float.MaxValue;
            for(int i=0;i<120;i++)
            {
                float t=i*.05f;
                var position=new Vector3(profile.Side*Mathf.Sin(t)*5,0,t*9);
                var deck=Swell.Board(position,Mathf.Sin(t*2),t,1,profile).position;
                var eye=SurfRide.MayaRideEye(deck,t,profile);
                Assert.AreEqual(4.008f,Vector3.Distance(deck,eye),.01f);
                for(int j=1;j<=12;j++)
                {
                    var p=Vector3.Lerp(deck,eye,j/12f);
                    clearance=Mathf.Min(clearance,p.y-Swell.Surface(p.x,p.z,t,profile));
                }
            }
            Assert.Greater(clearance,0);
        }

        [TestCase(-32f)]
        [TestCase(0f)]
        [TestCase(32f)]
        public void CarveFitsBetweenScoreAndPause(float pitch)
        {
            var eye=new Vector3(3.55f,1.1f,-1.5f);
            var aim=Quaternion.LookRotation(new Vector3(.28f,.65f,1.02f)-eye);
            var board=Quaternion.Euler(pitch,-35,0);
            var tip=board*Vector3.forward*1.47f;
            var crown=new Vector3(.36f,1.65f,.15f);
            float fov=48;
            var look=SurfRide.FrameMayaRide(eye,aim,Vector3.zero,tip,crown,ref fov);
            float ScreenY(Vector3 point)
            {
                var p=Quaternion.Inverse(look)*(point-eye);
                return .5f+p.y/(2*p.z*Mathf.Tan(.5f*fov*Mathf.Deg2Rad));
            }
            Assert.GreaterOrEqual(Mathf.Min(ScreenY(tip),ScreenY(-tip)),.249f);
            Assert.LessOrEqual(ScreenY(crown),.841f);
            float sole=Mathf.Min(ScreenY(board*body.Find("Rear foot").localPosition),
                ScreenY(board*body.Find("Front foot").localPosition));
            Assert.Greater(ScreenY(crown)-sole,.35f);
            Assert.AreEqual(aim.eulerAngles.y,look.eulerAngles.y,.01f);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void GrippingHandReachesRail(bool heel)
        {
            var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,RideLine.OpenRight)};
            m.Step(.08f,new RideCommand(Vector2.up,release:true),LaunchMode.Release);
            m.Step(.17f,new RideCommand(Vector2.zero,grab:true,heel:heel),LaunchMode.Release);
            Assert.IsTrue(m.Grabbing);
            pose.Update(m,0,0);
            skin.BakeMesh(snapshot);
            var target=new Vector3(heel?-pose.RearEdge:pose.Edge,.055f,heel?-.21f:.21f);
            float distance=10;
            foreach(var v in snapshot.vertices)distance=Mathf.Min(distance,Vector3.Distance(v,target));
            Assert.Less(distance,.045f);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PortraitKeepsMayaInsideTheLeftPane(bool shop)
        {
            var hull=BoardVertices(0);
            // Project the actual skin, including the bun and toes, into the lobby layout.
            float scale=.5f/Mathf.Tan(SurfRide.MayaPortraitFov*.5f*Mathf.Deg2Rad);
            foreach(float time in new[]{0f,1f,3f,4f})
            {
                var deck=Swell.Board(Vector3.zero,0,time);
                pose.Maya.LobbyPose(time);
                skin.BakeMesh(snapshot);
                var vertices=snapshot.vertices;
                foreach(float aspect in new[]{4f/3,16f/9,20f/9})
                for(int yaw=0;yaw<(shop?360:1);yaw+=45)
                {
                    var frame=SurfRide.MayaPortraitFrame(aspect,yaw,shop,hull);
                    var camera=SurfRide.MayaPortraitPose(deck,frame,time);
                    var rotation=Quaternion.Inverse(camera.rotation);
                    var min=Vector2.one;
                    var max=Vector2.zero;
                    foreach(var vertex in vertices)
                    {
                        var p=rotation*(deck.position+deck.rotation*vertex-camera.position);
                        var screen=new Vector2(.5f+scale*p.x/(aspect*p.z),.5f+scale*p.y/p.z);
                        min=Vector2.Min(min,screen);
                        max=Vector2.Max(max,screen);
                    }
                    Assert.Greater(min.x,0);
                    Assert.Less(max.x,.40f);
                    Assert.Greater(min.y,shop?.10f:0);
                    Assert.Less(max.y,1);
                    // Judge portrait size at its opening angle. The full orbit
                    // checks for clipping even when the stance is foreshortened.
                    if(yaw==0)Assert.Greater(max.y-min.y,aspect<1.6f?.6f:.70f);
                }
            }
        }

        static List<Vector3> BoardVertices(int id)
        {
            var root=new GameObject("Maya board fixture");
            root.SetActive(false);
            var ride=root.AddComponent<SurfRide>();
            var make=typeof(SurfRide).GetMethod("MakeBoard",BindingFlags.NonPublic|BindingFlags.Instance);
            var mesh=(Mesh)make.Invoke(ride,new object[]{id});
            var vertices=new List<Vector3>();
            mesh.GetVertices(vertices);
            Object.DestroyImmediate(mesh);
            Object.DestroyImmediate(root);
            return vertices;
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PortraitFitsEveryHullBesideThePanel(bool shop)
        {
            float half=Mathf.Tan(SurfRide.MayaPortraitFov*.5f*Mathf.Deg2Rad);
            for(int id=0;id<12;id++)
            {
                var hull=BoardVertices(id);
                foreach(float aspect in new[]{4f/3,16f/9,20f/9})
                for(int yaw=0;yaw<(shop?360:1);yaw+=45)
                {
                    var frame=SurfRide.MayaPortraitFrame(aspect,yaw,shop,hull);
                    var inverse=Quaternion.Inverse(frame.rotation);
                    float left=1,right=0,bottom=1;
                    foreach(var vertex in hull)
                    {
                        var p=inverse*(vertex-frame.position);
                        float height=2*p.z*half;
                        left=Mathf.Min(left,.5f+(p.x-.0252f)/(aspect*height));
                        right=Mathf.Max(right,.5f+(p.x+.0252f)/(aspect*height));
                        bottom=Mathf.Min(bottom,.5f+(p.y-.0126f)/height);
                    }
                    Assert.Greater(left,.01f);
                    Assert.Less(right,.39f);
                    Assert.Greater(bottom,shop?.11f:.03f);
                }
            }
        }

        [Test]
        public void PortraitKeepsArmsCloseAndReleasesThemForRiding()
        {
            pose.Update(default,0,0);
            var bones=skin.bones;
            var riding=bones[9].localPosition;
            foreach(float time in new[]{0f,1f,3f,4f})
            {
                pose.Maya.LobbyPose(time);
                foreach(int shoulder in new[]{7,14})
                {
                    var arm=bones[shoulder+1].localPosition-bones[shoulder].localPosition;
                    Assert.Less(arm.y,-.18f);
                    Assert.Less(Mathf.Abs(arm.z),.16f);
                    Assert.Less(Mathf.Abs(bones[shoulder+2].localPosition.z),.36f);
                }
                skin.BakeMesh(snapshot);
                float rear=10,front=10;
                foreach(var v in snapshot.vertices)
                    if(v.z<0)rear=Mathf.Min(rear,v.y);else front=Mathf.Min(front,v.y);
                Assert.AreEqual(.068f,rear,.001f);
                Assert.AreEqual(.068f,front,.001f);
            }
            pose.Update(default,0,0);
            Assert.AreEqual(riding,bones[9].localPosition);
        }
    }
}
