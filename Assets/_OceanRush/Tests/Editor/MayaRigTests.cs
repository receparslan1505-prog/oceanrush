using NUnit.Framework;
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
                    var camera=SurfRide.MayaPortraitCamera(deck,aspect,yaw,time,shop);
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
