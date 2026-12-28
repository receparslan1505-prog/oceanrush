using System;
using NUnit.Framework;

namespace OceanRush.Tests
{
    public sealed class AudioLayerTests
    {
        static float Rms(float[] d)
        {
            double s=0;
            foreach(float v in d) s+=v*v;
            return (float)Math.Sqrt(s/d.Length);
        }
        static void AssertClean(float[] d,float peak)
        {
            Assert.Greater(d.Length,0);
            float max=0;
            foreach(float v in d)
            {
                if(float.IsNaN(v) || float.IsInfinity(v)) Assert.Fail("Non-finite sample");
                max=Math.Max(max,Math.Abs(v));
            }
            Assert.AreEqual(peak,max,.001f);
            Assert.Greater(Rms(d),.01f);
        }

        [Test]
        public void MenuMusicIsACleanSeamlessLoop()
        {
            var d=AudioSynth.Music(MusicStem.Menu,0);
            Assert.AreEqual(AudioSynth.LoopLength(AudioSynth.Menu),d.Length);
            AssertClean(d,AudioSynth.StemPeak);
            Assert.Less(Math.Abs(d[0]-d[d.Length-1]),.15f);
        }

        [Test]
        public void RideStemsShareLengthAndLoopCleanly()
        {
            for(int w=0;w<AudioSynth.Worlds.Length;w++)
            {
                int len=AudioSynth.LoopLength(AudioSynth.Theme(w));
                foreach(var stem in new[]{MusicStem.Bed,MusicStem.Drive,MusicStem.Lead})
                {
                    var d=AudioSynth.Music(stem,w);
                    Assert.AreEqual(len,d.Length);
                    AssertClean(d,AudioSynth.StemPeak);
                    Assert.Less(Math.Abs(d[0]-d[len-1]),.2f,stem+" "+w);
                }
            }
        }

        [Test]
        public void EachWorldHasItsOwnTheme()
        {
            Assert.GreaterOrEqual(AudioSynth.Worlds.Length,Catalog.Names[(int)Category.World].Length);
            for(int i=0;i<AudioSynth.Worlds.Length;i++)
            for(int j=i+1;j<AudioSynth.Worlds.Length;j++)
            {
                var a=AudioSynth.Worlds[i];var b=AudioSynth.Worlds[j];
                Assert.AreNotEqual(a.Name,b.Name);
                Assert.AreNotEqual(a.Bpm,b.Bpm);
                Assert.AreNotEqual(a.Root,b.Root);
            }
            for(int w=0;w<Catalog.Names[(int)Category.World].Length;w++)
                Assert.AreEqual(Catalog.Names[(int)Category.World][w],AudioSynth.Theme(w).Name);
            Assert.AreSame(AudioSynth.Worlds[0],AudioSynth.Theme(-3));
            Assert.AreSame(AudioSynth.Worlds[AudioSynth.Worlds.Length-1],AudioSynth.Theme(99));
        }

        [Test]
        public void ExploreWeatherPicksMatchingTheme()
        {
            Assert.AreEqual(2,AudioSynth.ThemeFor(2,false,1));
            Assert.AreEqual(3,AudioSynth.ThemeFor(0,true,1));
            Assert.AreEqual(4,AudioSynth.ThemeFor(0,true,2));
            Assert.AreEqual(1,AudioSynth.ThemeFor(0,true,3));
            Assert.AreEqual(0,AudioSynth.ThemeFor(0,true,0));
        }

        [Test]
        public void ScaleDegreesWrapAcrossOctaves()
        {
            var t=AudioSynth.Theme(0);
            Assert.AreEqual(t.Root,t.Note(0));
            Assert.AreEqual(t.Root+12,t.Note(7));
            Assert.AreEqual(t.Root-1,t.Note(-1));
        }

        [Test]
        public void SynthesisIsDeterministic()
        {
            CollectionAssert.AreEqual(AudioSynth.Music(MusicStem.Drive,1),AudioSynth.Music(MusicStem.Drive,1));
        }

        [Test]
        public void EveryCueIsShortCleanAndEndsSilent()
        {
            Assert.AreEqual(Enum.GetValues(typeof(AudioCue)).Length-1,AudioSynth.Cues.Length);
            foreach(var cue in AudioSynth.Cues)
            {
                var d=AudioSynth.Cue(cue,0);
                AssertClean(d,AudioSynth.CuePeak);
                Assert.LessOrEqual(d.Length,AudioSynth.Rate);
                Assert.AreEqual(0,d[d.Length-1],.0001f);
                Assert.Greater(CueTracker.Gain(cue),0);
            }
        }

        [Test]
        public void SpeedAndComboThickenTheRideMix()
        {
            var slow=AudioLayerMix.Target(false,false,false,8,0);
            var fast=AudioLayerMix.Target(false,false,false,24,0);
            var combo=AudioLayerMix.Target(false,false,false,8,12);
            var both=AudioLayerMix.Target(false,false,false,24,12);
            Assert.Greater(fast.Drive,slow.Drive);
            Assert.Greater(combo.Lead,slow.Lead);
            Assert.Greater(both.Total,fast.Total);
            Assert.Greater(both.Total,combo.Total);
            Assert.AreEqual(0,both.Menu);
            Assert.Less(AudioLayerMix.Intensity(10,2),AudioLayerMix.Intensity(18,8));
        }

        [Test]
        public void MenuResultAndWipeoutMixes()
        {
            var menu=AudioLayerMix.Target(true,false,false,20,10);
            Assert.AreEqual(1,menu.Menu);
            Assert.AreEqual(0,menu.Bed+menu.Drive+menu.Lead);
            foreach(var m in new[]{AudioLayerMix.Target(false,true,false,20,10),AudioLayerMix.Target(false,false,true,20,10)})
            {
                Assert.Greater(m.Bed,0);
                Assert.AreEqual(0,m.Drive+m.Lead+m.Menu);
            }
        }

        [Test]
        public void MusicSettingAndMasterGainControlLayers()
        {
            Assert.AreEqual(0,AudioLayerMix.Volume(1,AudioLayerMix.Master,true));
            Assert.AreEqual(0,AudioLayerMix.Volume(1,0,false));
            Assert.AreEqual(.085f,AudioLayerMix.Volume(.5f,AudioLayerMix.Master,false),.0001f);
            var mix=AudioLayerMix.Approach(default,AudioLayerMix.Target(true,false,false,0,0),.1f);
            Assert.That(mix.Menu,Is.InRange(.01f,.99f));
        }

        static CueInput Frame(double t,int combo=0,int chain=0)=>new CueInput{Time=t,Run=1,Combo=combo,Chain=chain};

        [Test]
        public void LandingGradesMapToCues()
        {
            var tr=new CueTracker();
            var f=Frame(1,1);f.Landed=true;f.Grade=Grade.Perfect;
            CollectionAssert.AreEqual(new[]{AudioCue.Perfect},tr.Step(f));
            f=Frame(2,2);f.Landed=true;f.Grade=Grade.Great;
            CollectionAssert.AreEqual(new[]{AudioCue.Clean},tr.Step(f));
            f=Frame(3,4);f.Landed=true;f.Grade=Grade.Rough;
            CollectionAssert.AreEqual(new[]{AudioCue.Rough},tr.Step(f));
            f=Frame(4,0);f.Landed=true;f.Fallen=true;f.Grade=Grade.Wipeout;
            Assert.IsEmpty(tr.Step(f));
        }

        [Test]
        public void TricksChainsAndCombosFireOnce()
        {
            var tr=new CueTracker();
            var f=Frame(1,0,1);f.Trick=Trick.Front;
            CollectionAssert.AreEqual(new[]{AudioCue.TrickHigh},tr.Step(f));
            f.Time=1.1;
            Assert.IsEmpty(tr.Step(f));
            f=Frame(1.2,0,2);f.Trick=Trick.Spin;
            CollectionAssert.AreEqual(new[]{AudioCue.Chain},tr.Step(f));

            tr=new CueTracker();
            tr.Step(Frame(1,2));
            f=Frame(2,3);f.Landed=true;f.Grade=Grade.Good;
            CollectionAssert.AreEqual(new[]{AudioCue.Combo},tr.Step(f));
            tr.Step(Frame(3,9));
            f=Frame(4,10);f.Landed=true;f.Grade=Grade.Good;
            CollectionAssert.AreEqual(new[]{AudioCue.ComboBig},tr.Step(f));
            Assert.IsFalse(AudioLayerMix.ComboMark(4));
            Assert.IsTrue(AudioLayerMix.ComboMark(15));
        }

        [Test]
        public void SurfaceTubeAndNearPassCues()
        {
            var tr=new CueTracker();
            var f=Frame(1);f.SkillBonus=100;
            CollectionAssert.AreEqual(new[]{AudioCue.Surface},tr.Step(f));
            f.Time=1.2;f.SkillBonus=200;
            Assert.IsEmpty(tr.Step(f));
            f.Time=2;f.SkillBonus=450;f.Tubes=1;
            CollectionAssert.AreEqual(new[]{AudioCue.Tube},tr.Step(f));
            f.Time=3;f.ReefBonus=SurfMotion.ReefNearScore;
            CollectionAssert.AreEqual(new[]{AudioCue.NearPass},tr.Step(f));
            var next=Frame(0);next.Run=2;
            Assert.IsEmpty(tr.Step(next));
        }

        [Test]
        public void CueTrackerFollowsARealLanding()
        {
            var l=new Landing();
            var tr=new CueTracker();
            l.TakeOff();l.Credit(Trick.Grab);
            var f=Frame(1,l.Combo,l.Chain);f.Trick=l.PendingTrick;
            CollectionAssert.AreEqual(new[]{AudioCue.Trick},tr.Step(f));
            l.Resolve(1);
            f=Frame(2,l.Combo,l.Chain);f.Landed=true;f.Grade=l.Result;
            CollectionAssert.AreEqual(new[]{AudioCue.Perfect},tr.Step(f));
        }

        [Test]
        public void ForgeBakesInTheBackground()
        {
            using var forge=new AudioForge();
            Assert.IsTrue(forge.Start(1,true));
            Assert.IsTrue(forge.Busy);
            Assert.IsFalse(forge.Start(2,false));
            Assert.IsTrue(forge.Wait(60000));
            Assert.IsTrue(forge.TryTake(out var b));
            Assert.IsNull(forge.Failure);
            Assert.AreEqual(1,b.World);
            Assert.IsNotNull(b.Menu);
            Assert.AreEqual(b.Bed.Length,b.Drive.Length);
            Assert.AreEqual(b.Bed.Length,b.Lead.Length);
            foreach(var cue in AudioSynth.Cues) Assert.IsNotNull(b.Cues[(int)cue]);
            Assert.IsFalse(forge.Busy);
        }

        [Test]
        public void DisposedForgeStartsNothing()
        {
            var forge=new AudioForge();
            forge.Start(0,false);
            forge.Dispose();
            Assert.IsFalse(forge.Busy);
            Assert.IsFalse(forge.Start(0,false));
            Assert.IsFalse(forge.TryTake(out _));
        }

        [Test]
        public void AudioLayersLeaveRideRulesAlone()
        {
            Assert.AreEqual(18,SurfRide.PulseLength(3));
            Assert.AreEqual(95,SurfRide.PulseLength(45));
            Assert.AreEqual(Grade.Perfect,Landing.Evaluate(0));
            Assert.AreEqual(40f,Landing.FallLimit);
            Assert.AreEqual(3,SurfRide.DolphinComboFirst);
            Assert.IsTrue(AudioLayerMix.ComboMark(SurfRide.DolphinComboFirst));
            Assert.IsTrue(AudioLayerMix.ComboMark(SurfRide.DolphinComboSecond));
            Assert.IsTrue(AudioLayerMix.ComboMark(SurfRide.DolphinComboThird));
        }
    }
}
