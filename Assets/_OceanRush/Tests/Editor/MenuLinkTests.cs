using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class MenuLinkTests
    {
        [Test]
        public void CareerPreviewFollowsTheHighlightedStage()
        {
            Assert.AreEqual(1,SurfRide.CareerPreviewStage(0,0,2));
            Assert.AreEqual(7,SurfRide.CareerPreviewStage(0,1,8));
            Assert.AreEqual(4,SurfRide.CareerPreviewStage(0,0,12));
            Assert.AreEqual(10,SurfRide.CareerPreviewStage(0,2,3));
            Assert.AreEqual(59,SurfRide.CareerPreviewStage(2,3,20));
        }

        [Test]
        public void RouteMapCacheReusesAndReleasesTextures()
        {
            var levels=BayCatalog.Read();
            var cache=new RoutePreviewCache();
            try
            {
                var first=cache.Get(levels,3,0);
                Assert.AreSame(first,cache.Get(levels,3,0));
                var expected=RoutePreview.Raster(RoutePreview.BuildLive(levels[3],0));
                var actual=first.GetPixels32();
                for(int i=0;i<expected.Length;i++)Assert.AreEqual(expected[i],actual[i]);
                var second=cache.Get(levels,24,1);
                Assert.IsTrue(first==null);
                Assert.IsTrue(second);
                Assert.AreEqual(24,cache.Stage);
                Assert.AreEqual(1,cache.World);
                cache.Release();
                Assert.IsTrue(second==null);
                Assert.IsNull(cache.Texture);
            }
            finally { cache.Release(); }
        }

        [Test]
        public void RiderShortfallIsBilingual()
        {
            var save=BaySave.Fresh();save.coins=40;
            var card=RiderSelect.Of(1,save,false);
            Assert.AreEqual("110 altın eksik",SurfRide.ShortfallText(card.Shortfall,false));
            Assert.AreEqual("110 gold short",SurfRide.ShortfallText(card.Shortfall,true));
        }

        [Test]
        public void TouchDeckReadsControlStyleWithoutAllocating()
        {
            var input=new RideInput();
            var area=new Rect(0,0,2400,1080);
            input.LeftHand=true;
            input.Begin(1,new Vector2(2000,400),area);
            Assert.IsTrue(input.SteeringHeld);
            Assert.IsFalse(input.SkillHeld);
            Assert.AreEqual(ControlUse.Pressed,SurfRide.SteerUse(input.SteeringHeld,input.Consume(),false));
            input.Begin(2,new Vector2(300,400),area);
            Assert.IsTrue(input.SkillHeld);
            Assert.AreEqual(ControlUse.Boost,SurfRide.SkillUse(input.SkillHeld,input.Consume(),false));
            input.Clear();
            Assert.AreEqual(ControlUse.Idle,SurfRide.SteerUse(input.SteeringHeld,input.Consume(),false));
            Assert.AreEqual(ControlUse.Tube,SurfRide.SkillUse(false,default,true));
            var spin=new RideCommand(Vector2.zero,false,false,0,true);
            Assert.AreEqual(ControlStyle.ActiveGlow,ControlStyle.Glow(SurfRide.SkillUse(false,spin,false)));
            var flip=new RideCommand(Vector2.zero,false,false,1);
            Assert.AreEqual(ControlUse.Flip,SurfRide.SkillUse(false,flip,false));

            long before=System.GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<100;i++)
            {
                var use=SurfRide.SkillUse(i%2==0,i%3==0?spin:default,i%5==0);
                SurfRide.SteerUse(i%2==0,default,false);
                ControlStyle.Fill(use);ControlStyle.Ring(use);ControlStyle.Glow(use);ControlStyle.Thumb(use);
                ControlStyle.PadAnchor(i%2==0);
            }
            Assert.AreEqual(before,System.GC.GetAllocatedBytesForCurrentThread());
        }

        [Test]
        public void RestingFingerBleedsBoardSpin()
        {
            var inspect=new BoardInspect();
            inspect.Begin(100,1000);
            for(int i=1;i<=10;i++)inspect.Move(100+i*20,1/60f);
            Assert.Greater(Mathf.Abs(inspect.Velocity),100);
            for(int i=0;i<40;i++)inspect.Move(300,1/60f);
            inspect.End();
            float angle=inspect.Angle;
            inspect.Step(1/60f);
            Assert.AreEqual(angle,inspect.Angle,.001f);
        }

        [Test]
        public void ResultCameraKeepsTheBoardInSight()
        {
            const float aspect=2400f/1080f;
            int blocked=0,kept=0;
            foreach(var line in new[]{RideLine.Classic,RideLine.OpenRight,RideLine.OpenLeft})
            foreach(var style in new[]{WaveStyle.Rolling,WaveStyle.Steep,WaveStyle.Twin})
            {
                var profile=new BreakProfile(style,235,false,0,line);
                for(int i=0;i<24;i++)
                {
                    float z=120+i*17.3f,t=60+i*.37f,x=(i%7-3)*1.1f;
                    if(profile.Traverse)
                    {
                        var row=new BreakRow(z,t,profile);
                        x=row.Side*(row.Bank+1.5f+(i%6)*.8f);
                    }
                    var deck=Swell.Board(new Vector3(x,0,z),0,t,1,profile).position;
                    var standard=SurfRide.LobbyBaseEye(deck,aspect,0);
                    var eye=SurfRide.ResultEye(deck,aspect,t,profile);
                    float before=SurfRide.ResultLift(deck,standard,t,profile);
                    if(before>0)blocked++;
                    if(before==0){kept++;Assert.AreEqual(standard,eye);}
                    Assert.GreaterOrEqual(eye.y,SurfRide.ResultWater(eye.x,eye.z,t,profile)+SurfRide.ResultClearance-.01f);
                    Assert.Less(SurfRide.ResultLift(deck,eye,t,profile),.02f,$"{line} {style} {i}");
                    Assert.Less(eye.y-deck.y,8f,$"{line} {style} {i}");
                }
            }
            Assert.Greater(blocked,0);
            Assert.Greater(kept,0);
        }
    }
}
