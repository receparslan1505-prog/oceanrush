using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class ControlStyleTests
    {
        [Test]
        public void IdleMatchesTouchDeckAndUseRaisesAlpha()
        {
            Assert.AreEqual(new Color(.015f,.08f,.14f,.26f),ControlStyle.IdleFill);
            Assert.AreEqual(new Color(.9f,1,1,.54f),ControlStyle.IdleRing);
            Assert.AreEqual(new Color(.8f,1,1,.67f),ControlStyle.IdleThumb);
            Assert.AreEqual(new Color(.08f,.44f,.53f,.16f),ControlStyle.IdleGlow);
            Assert.AreEqual(new Color(.07f,.94f,.81f,.56f),ControlStyle.ActiveGlow);
            Assert.AreEqual(.26f,ControlStyle.Alpha(ControlUse.Idle),.0001f);
            Assert.Greater(ControlStyle.Alpha(ControlUse.Tube),ControlStyle.Alpha(ControlUse.Idle));
            Assert.Greater(ControlStyle.Alpha(ControlUse.Pressed),ControlStyle.Alpha(ControlUse.Tube));
            Assert.Greater(ControlStyle.Alpha(ControlUse.Boost),ControlStyle.Alpha(ControlUse.Pressed));
            Assert.AreEqual(0,ControlStyle.Alpha(ControlUse.Hidden));
            Assert.AreEqual(ControlUse.Boost,ControlStyle.FromRide(false,true,true,false,true));
            Assert.AreEqual(ControlUse.Tube,ControlStyle.FromRide(false,false,false,false,true));
            Assert.AreEqual(ControlUse.Spin,ControlStyle.FromRide(false,true,false,false,false,true,false));
            Assert.AreEqual(ControlUse.Flip,ControlStyle.FromRide(false,false,false,false,true,false,true));
            Assert.AreEqual(ControlStyle.ActiveGlow,ControlStyle.Glow(ControlUse.Boost));
            Assert.AreEqual(ControlStyle.ActiveGlow,ControlStyle.Glow(ControlUse.Spin));
            Assert.AreEqual(ControlStyle.ActiveGlow,ControlStyle.Glow(ControlUse.Flip));
            Assert.AreEqual(ControlStyle.IdleGlow,ControlStyle.Glow(ControlUse.Idle));
        }

        [Test]
        public void LayoutAddsCornerInsideTheNotchAndPadsStayClear()
        {
            var area=new Rect(90,12,2220,1056);
            Assert.IsTrue(ControlStyle.TryLayout(2400,1080,area,ControlStyle.DefaultCorner,out var bounds));
            Assert.AreEqual(90/2400f,bounds.Left,0.0001f);
            Assert.AreEqual(36/1080f,bounds.Bottom,0.0001f);
            Assert.AreEqual((2400-90)/2400f,bounds.Right,0.0001f);
            Assert.AreEqual((1080-36)/1080f,bounds.Top,0.0001f);
            Assert.Greater(bounds.NotchLeft,0);
            Assert.Greater(bounds.NotchRight,0);
            var left=ControlStyle.PadAnchor(true,bounds);
            var right=ControlStyle.PadAnchor(false,bounds);
            Assert.GreaterOrEqual(left.x,bounds.Left+ControlStyle.PadClear-.0001f);
            Assert.LessOrEqual(right.x,bounds.Right-ControlStyle.PadClear+.0001f);
            Assert.AreEqual(ControlStyle.PadY,left.y,.0001f);
            Assert.Greater(right.x,left.x);
            Assert.IsTrue(ControlStyle.TryLayout(2400,1080,new Rect(0,0,2400,1080),36,out var round));
            Assert.AreEqual(36/2400f,round.Left,0.0001f);
            Assert.AreEqual(36/1080f,round.Bottom,0.0001f);
            var open=ControlStyle.PadAnchor(true,round);
            Assert.AreEqual(ControlStyle.PadX,open.x,.0001f);
        }

        [Test]
        public void DeepNotchPushesPadsInward()
        {
            Assert.IsTrue(SafeBounds.TryNormalize(2400,1080,240,0,2160,1080,out var notch));
            Assert.IsTrue(SafeBounds.TryWithCorner(notch,2400,1080,48,out var bounds));
            var left=ControlStyle.PadAnchor(true,bounds);
            Assert.Greater(left.x,ControlStyle.PadX);
            Assert.GreaterOrEqual(left.x,bounds.Left+ControlStyle.PadClear-.0001f);
            Assert.IsFalse(SafeBounds.TryWithCorner(notch,0,1080,36,out _));
        }

        [Test]
        public void InPanelPadAnchorSkipsScreenBoundsAndCornerStaysOnTheCorner()
        {
            Assert.IsTrue(SafeBounds.TryNormalize(2400,1080,240,0,2160,1080,out var notch));
            var local=ControlStyle.PadAnchor(true);
            Assert.AreEqual(ControlStyle.PadX,local.x,.0001f);
            Assert.AreEqual(ControlStyle.PadY,local.y,.0001f);
            var screen=ControlStyle.PadAnchor(true,notch);
            Assert.Greater(screen.x,local.x);
            var close=ControlStyle.CornerAnchor(false,true,notch,2400,1080,ControlStyle.DefaultCorner);
            Assert.AreEqual(notch.Right,close.x,.0001f);
            Assert.AreEqual(1f-36f/1080f,close.y,.0001f);
            Assert.IsTrue(SafeBounds.TryNormalize(2400,1080,0,0,2400,1080,out var full));
            var open=ControlStyle.CornerAnchor(true,false,full,2400,1080,36);
            Assert.AreEqual(36f/2400f,open.x,.0001f);
            Assert.AreEqual(36f/1080f,open.y,.0001f);
        }
    }
}
