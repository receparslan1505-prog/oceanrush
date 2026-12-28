using System.Globalization;
using System.IO;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class RideReferenceTests
    {
        const string DirectoryName="Docs/RideReference/";
        static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        [Test]
        public void ReplayParadiseBay070()
        {
            var events=File.ReadAllLines(DirectoryName+"touches.csv");
            var input=new RideInput();
            var motion=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137)};
            motion.Reset();
            var area=new Rect(0,0,1920,1080);
            int cursor=1;
            var output=new List<string>{"frame,x,z,speed,energy,jumps,waterHeight,stickX,stickY,boost,release"};
            for(int frame=0;frame<3600;frame++)
            {
                while(cursor<events.Length)
                {
                    string[] row=events[cursor].Split(',');
                    if(int.Parse(row[0],Inv)!=frame)break;
                    int id=int.Parse(row[1],Inv);
                    var pos=new Vector2(float.Parse(row[3],Inv),float.Parse(row[4],Inv));
                    switch(row[2])
                    {
                        case "begin": input.Begin(id,pos,area);break;
                        case "move": input.Move(id,pos,area.height);break;
                        case "end": input.End(id);break;
                        default: Assert.Fail(row[2]);break;
                    }
                    cursor++;
                }
                var c=input.Consume();
                motion.Step(1f/60,c,LaunchMode.Release);
                Assert.IsFalse(motion.Landing.Fallen,"Frame "+frame);
                if((frame+1)%30!=0 && !c.Release && frame!=0)continue;
                float h=Swell.Surface(motion.Lateral,motion.Distance,(float)motion.Time,motion.Profile);
                output.Add(string.Format(Inv,"{0},{1:R},{2:R},{3:R},{4:R},{5},{6:R},{7:R},{8:R},{9},{10}",
                    frame,motion.Lateral,motion.Distance,motion.Speed,motion.Energy,motion.Jumps,h,c.Stick.x,c.Stick.y,c.Boost?1:0,c.Release?1:0));
            }
            Assert.AreEqual(events.Length,cursor);
            var baseline=File.ReadAllLines(DirectoryName+"route070.csv");
            Assert.AreEqual(baseline.Length,output.Count);
            Assert.AreEqual(baseline[0],output[0]);
            for(int i=1;i<baseline.Length;i++)
            {
                var expected=baseline[i].Split(',');
                var actual=output[i].Split(',');
                for(int k=0;k<expected.Length;k++)
                {
                    float tolerance=k==0 || k==5 || k>=9 ? 0f : .001f;
                    Assert.AreEqual(float.Parse(expected[k],Inv),float.Parse(actual[k],Inv),
                        tolerance,$"Frame {expected[0]}, column {k}");
                }
            }
        }

        [Test]
        public void ClassicDoesNotActivateWaveGuidance()
        {
            Assert.IsFalse(WaveFrame.Sample(0,0,0,default,default).Active);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WaveDirectionsAgreeWithMovingPhase(bool endless)
        {
            foreach(WaveStyle style in System.Enum.GetValues(typeof(WaveStyle)))
            for(int world=0;world<3;world++)
            for(int i=0;i<40;i++)
            {
                var profile=new BreakProfile(style,137,endless,world);
                float x=12*Mathf.Sin(i),z=i*37.3f,t=i*2.14f;
                var right=WaveFrame.Sample(x,z,t,profile,RideLine.OpenRight);
                var left=WaveFrame.Sample(x,z,t,profile,RideLine.OpenLeft);
                Assert.IsTrue(right.Active);
                Assert.AreEqual(1,right.Crest.magnitude,.00001);
                Assert.AreEqual(1,right.Forward.magnitude,.00001);
                Assert.AreEqual(0,Vector3.Dot(right.Crest,right.Forward),.00001);
                Assert.AreEqual(right.Crest,right.OpenFace);
                Assert.AreEqual(-right.OpenFace,left.OpenFace);
                Assert.AreEqual(left.Forward,right.Forward);
                Assert.Greater(right.Crest.x,0);
                float Phase(Vector3 d)=>Swell.PhaseAt(x+d.x,z+d.z,t,profile,out _);
                var along=.15f*right.Crest;
                Assert.AreEqual(Phase(along),Phase(-along),.001f);
                Assert.Greater(Phase(right.Forward),Phase(-right.Forward));
                Assert.Less(Swell.PhaseAt(x,z,t+.1f,profile,out _),Phase(Vector3.zero));
            }
        }
    }
}