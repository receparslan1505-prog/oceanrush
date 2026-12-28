using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace OceanRush
{
    public enum MusicStem { Menu, Bed, Drive, Lead }
    public enum AudioCue { None, Perfect, Clean, Rough, Trick, TrickHigh, Chain, Surface, Tube, Combo, ComboBig, NearPass }

    public sealed class MusicTheme
    {
        public readonly string Name;
        public readonly int Root, Bpm, Tone;
        public readonly int[] Scale, Chords, Motif;
        public readonly float Swing, Bright;
        public MusicTheme(string name,int root,int bpm,int tone,int[] scale,int[] chords,int[] motif,float swing,float bright)
        {
            Name=name;Root=root;Bpm=bpm;Tone=tone;Scale=scale;Chords=chords;Motif=motif;Swing=swing;Bright=bright;
        }
        public int Note(int degree)
        {
            int n=Scale.Length;
            int octave=(int)Math.Floor(degree/(double)n);
            return Root+12*octave+Scale[degree-octave*n];
        }
    }

    // Pure sample synthesis. Safe to run off the main thread.
    public static class AudioSynth
    {
        public const int Rate=22050;
        public const int Bars=8;
        public const float StemPeak=.72f, CuePeak=.6f;
        static readonly int[] Major={0,2,4,5,7,9,11};
        static readonly int[] Mixolydian={0,2,4,5,7,9,10};
        static readonly int[] Lydian={0,2,4,6,7,9,11};
        static readonly int[] Minor={0,2,3,5,7,8,10};
        static readonly int[] Dorian={0,2,3,5,7,9,10};

        public static readonly MusicTheme Menu=new MusicTheme("Harbour",53,80,0,Major,
            new[]{0,5,3,4,0,5,1,4},new[]{4,-1,2,-1,1,-1,-1,-1,2,-1,4,-1,5,-1,4,-1},.12f,.35f);
        public static readonly MusicTheme[] Worlds=
        {
            new MusicTheme("Paradise Bay",57,112,0,Major,new[]{0,4,5,3,0,4,3,4},
                new[]{0,2,4,2,5,4,2,-1,1,2,4,6,5,-1,4,2},.08f,.7f),
            new MusicTheme("Sunset Coast",50,98,1,Mixolydian,new[]{0,6,3,0,0,6,4,3},
                new[]{4,-1,3,2,-1,0,2,-1,4,-1,5,4,2,-1,1,-1},.18f,.45f),
            new MusicTheme("Coral Kingdom",62,120,2,Lydian,new[]{0,1,0,4,5,1,3,4},
                new[]{0,4,2,6,4,2,7,4,1,5,3,7,5,3,4,-1},.04f,.9f),
            new MusicTheme("Storm Break",52,132,3,Minor,new[]{0,0,5,6,0,0,3,4},
                new[]{0,0,2,0,3,2,0,-1,4,4,3,2,3,2,1,0},0f,.55f),
            new MusicTheme("Midnight Abyss",45,88,2,Dorian,new[]{0,3,0,6,0,3,4,6},
                new[]{0,-1,-1,4,-1,-1,2,-1,6,-1,-1,4,-1,3,-1,-1},.1f,.25f),
        };
        public static MusicTheme Theme(int world)=>Worlds[Math.Max(0,Math.Min(Worlds.Length-1,world))];
        public static int ThemeFor(int world,bool exploring,int weather)
        {
            if(exploring)
            {
                if(weather==1) return 3;
                if(weather==2) return 4;
                if(weather==3) return 1;
            }
            return Math.Max(0,Math.Min(Worlds.Length-1,world));
        }

        const int TableSize=4096;
        static readonly float[] Sine=BuildSine();
        static float[] BuildSine()
        {
            var t=new float[TableSize+1];
            for(int i=0;i<=TableSize;i++) t[i]=(float)Math.Sin(2*Math.PI*i/TableSize);
            return t;
        }
        static float Wave(float phase)=>Sine[(int)(phase*TableSize)&(TableSize-1)];
        static float Hz(int midi)=>440f*(float)Math.Pow(2,(midi-69)/12.0);

        public static int LoopLength(MusicTheme theme)=>(int)Math.Round(Bars*4*60.0/theme.Bpm*Rate);

        struct Noise
        {
            uint s;
            public Noise(uint seed){s=seed==0?1u:seed;}
            public float Next(){s^=s<<13;s^=s>>17;s^=s<<5;return (s&0xFFFFFF)/8388608f-1f;}
        }

        enum Voice { Pad, Bass, Pluck, Bell, Keys, Brass }

        static void Add(float[] buf,int start,float seconds,int midi,float gain,Voice voice,float bright,bool wrap)
        {
            int count=(int)(seconds*Rate);
            float step=Hz(midi)/Rate, phase=0, over=0, over2=0;
            float attack=voice==Voice.Pad?.35f:voice==Voice.Brass?.03f:.004f;
            float release=voice==Voice.Pad?.5f:.03f;
            int a=Math.Max(1,(int)(attack*Rate)), r=Math.Max(1,(int)(release*Rate));
            float decay=voice switch
            {
                Voice.Pluck=>9f, Voice.Bell=>4.5f, Voice.Keys=>3.2f, Voice.Bass=>4f, Voice.Brass=>2.5f, _=>0f
            };
            float env=1, fall=(float)Math.Exp(-decay/Rate);
            int len=buf.Length;
            for(int i=0;i<count;i++)
            {
                int k=start+i;
                if(k>=len){ if(!wrap) break; k%=len; }
                float g=env;
                if(i<a) g*=i/(float)a;
                if(i>count-r) g*=(count-i)/(float)r;
                float v;
                switch(voice)
                {
                    case Voice.Pad:
                        v=Wave(phase)+.35f*Wave(phase*2)+.12f*bright*Wave(phase*3);break;
                    case Voice.Bass:
                        v=Wave(phase)+.3f*Wave(phase*2);break;
                    case Voice.Pluck:
                        v=Wave(phase)+.45f*bright*env*Wave(phase*2)+.2f*bright*env*Wave(phase*4);break;
                    case Voice.Bell:
                        v=Wave(phase)+.4f*env*Wave(over)+.18f*bright*env*Wave(over2);
                        over+=step*2.76f; over-=(int)over;
                        over2+=step*5.4f; over2-=(int)over2;break;
                    case Voice.Keys:
                        v=Wave(phase)+.3f*Wave(phase*2)+.1f*bright*Wave(phase*3);break;
                    default:
                        v=Wave(phase)+.5f*Wave(phase*2)+.33f*Wave(phase*3)+.2f*bright*Wave(phase*4);break;
                }
                buf[k]+=v*g*gain;
                phase+=step; if(phase>=1) phase-=1;
                env*=fall;
            }
        }

        static void Kick(float[] buf,int start,float gain)
        {
            int count=(int)(.28f*Rate);float phase=0;
            for(int i=0;i<count;i++)
            {
                float t=i/(float)Rate;
                float f=48+110*(float)Math.Exp(-t*32);
                phase+=f/Rate; if(phase>=1) phase-=1;
                buf[(start+i)%buf.Length]+=Wave(phase)*gain*(float)Math.Exp(-t*13)*Math.Min(1,(count-i)/200f);
            }
        }
        static void Hit(float[] buf,int start,float seconds,float gain,float decay,bool bright,ref Noise noise)
        {
            int count=(int)(seconds*Rate);float low=0,env=1,fall=(float)Math.Exp(-decay/Rate);
            for(int i=0;i<count;i++)
            {
                float n=noise.Next();
                low+=.35f*(n-low);
                float v=bright?n-low:low*1.6f;
                buf[(start+i)%buf.Length]+=v*env*gain*Math.Min(1,(count-i)/100f);
                env*=fall;
            }
        }

        static Voice Lead(MusicTheme t)=>t.Tone switch{0=>Voice.Pluck,1=>Voice.Keys,2=>Voice.Bell,_=>Voice.Brass};

        public static float[] Music(MusicStem stem,int world,CancellationToken cancel=default)
        {
            var theme=stem==MusicStem.Menu?Menu:Theme(world);
            var buf=new float[LoopLength(theme)];
            float beat=60f/theme.Bpm;
            int At(float beats)
            {
                float eighth=beats*2;
                int whole=(int)Math.Floor(eighth);
                float swung=whole%2==1?beats+theme.Swing*.5f:beats;
                return (int)(swung*beat*Rate)%buf.Length;
            }
            var noise=new Noise((uint)(theme.Root*7919+(int)stem*31+17));
            for(int bar=0;bar<Bars;bar++)
            {
                cancel.ThrowIfCancellationRequested();
                int chord=theme.Chords[bar%theme.Chords.Length];
                float b0=bar*4;
                switch(stem)
                {
                    case MusicStem.Menu:
                        for(int c=0;c<3;c++) Add(buf,At(b0),beat*4.6f,theme.Note(chord+c*2),.16f,Voice.Pad,theme.Bright,true);
                        Add(buf,At(b0),beat*3,theme.Note(chord)-12,.22f,Voice.Bass,.3f,true);
                        for(int s=0;s<8;s++)
                        {
                            int m=theme.Motif[(bar%2)*8+s];
                            if(m<0) continue;
                            Add(buf,At(b0+s*.5f),beat*1.6f,theme.Note(m+(bar>=4?2:0))+12,.2f,Voice.Keys,theme.Bright,true);
                        }
                        break;
                    case MusicStem.Bed:
                        for(int c=0;c<3;c++) Add(buf,At(b0),beat*4.5f,theme.Note(chord+c*2),.13f,Voice.Pad,theme.Bright,true);
                        for(int s=0;s<4;s++)
                        {
                            int deg=s==2?chord+4:chord;
                            Add(buf,At(b0+s),beat*.9f,theme.Note(deg)-12,.3f,Voice.Bass,.4f,true);
                        }
                        for(int s=0;s<8;s+=2)
                            Add(buf,At(b0+s*.5f+.5f),beat*.7f,theme.Note(chord+(s/2%3)*2)+12,.1f,Lead(theme),theme.Bright,true);
                        break;
                    case MusicStem.Drive:
                        bool hard=theme.Tone==3, soft=theme.Bpm<95;
                        for(int s=0;s<4;s++)
                        {
                            if(!soft || s%2==0) Kick(buf,At(b0+s),.7f);
                            if(s%2==1) Hit(buf,At(b0+s),.18f,.4f,22,false,ref noise);
                        }
                        if(hard) Kick(buf,At(b0+2.5f),.45f);
                        int hats=soft?8:16;
                        for(int s=0;s<hats;s++)
                            Hit(buf,At(b0+s*4f/hats),.05f,s%2==0?.16f:.09f,70,true,ref noise);
                        for(int s=0;s<8;s++)
                            Add(buf,At(b0+s*.5f),beat*.4f,theme.Note(chord)-12,.18f,Voice.Bass,.5f,true);
                        break;
                    case MusicStem.Lead:
                        for(int s=0;s<8;s++)
                        {
                            int m=theme.Motif[(bar%2)*8+s];
                            if(m<0) continue;
                            int lift=bar>=4 && bar%2==1?1:0;
                            Add(buf,At(b0+s*.5f),beat*1.1f,theme.Note(m+lift+chord%3)+12,.28f,Lead(theme),theme.Bright,true);
                        }
                        if(bar%2==1) Add(buf,At(b0+3.5f),beat,theme.Note(chord+4)+24,.1f,Voice.Bell,theme.Bright,true);
                        break;
                }
            }
            Normalize(buf,StemPeak);
            return buf;
        }

        public static float[] Cue(AudioCue cue,int world)
        {
            var t=Theme(world);
            float seconds=cue switch
            {
                AudioCue.Perfect=>.7f, AudioCue.Clean=>.35f, AudioCue.Rough=>.3f,
                AudioCue.Trick=>.28f, AudioCue.TrickHigh=>.32f, AudioCue.Chain=>.36f,
                AudioCue.Surface=>.22f, AudioCue.Tube=>.8f, AudioCue.Combo=>.5f,
                AudioCue.ComboBig=>.9f, AudioCue.NearPass=>.25f, _=>.05f
            };
            var buf=new float[(int)(seconds*Rate)];
            var noise=new Noise((uint)(101+(int)cue*977));
            int S(float x)=>(int)(x*Rate);
            int N(int d)=>t.Note(d)+12;
            switch(cue)
            {
                case AudioCue.Perfect:
                    Add(buf,0,.7f,N(4),.4f,Voice.Bell,.8f,false);
                    Add(buf,S(.07f),.6f,N(7),.35f,Voice.Bell,.8f,false);
                    Add(buf,S(.14f),.55f,N(9),.3f,Voice.Bell,.8f,false);break;
                case AudioCue.Clean:
                    Add(buf,0,.35f,N(4),.4f,Voice.Pluck,.6f,false);
                    Add(buf,S(.06f),.29f,N(7),.3f,Voice.Pluck,.6f,false);break;
                case AudioCue.Rough:
                    Add(buf,0,.3f,t.Root-12,.6f,Voice.Bass,.2f,false);
                    Hit(buf,0,.2f,.3f,20,false,ref noise);break;
                case AudioCue.Trick:
                    Add(buf,0,.2f,N(2),.4f,Voice.Pluck,.7f,false);
                    Add(buf,S(.06f),.22f,N(4),.35f,Voice.Pluck,.7f,false);break;
                case AudioCue.TrickHigh:
                    Add(buf,0,.2f,N(4),.4f,Voice.Pluck,.8f,false);
                    Add(buf,S(.06f),.26f,N(7),.35f,Voice.Pluck,.8f,false);break;
                case AudioCue.Chain:
                    for(int i=0;i<3;i++) Add(buf,S(i*.06f),.24f,N(4+i*2),.35f,Voice.Bell,.8f,false);break;
                case AudioCue.Surface:
                    Add(buf,0,.22f,N(0),.4f,Voice.Keys,.5f,false);break;
                case AudioCue.Tube:
                    for(int i=0;i<4;i++) Add(buf,S(i*.08f),.5f,N(i*2),.3f,Voice.Bell,.7f,false);break;
                case AudioCue.Combo:
                    Add(buf,S(.1f),.4f,N(7),.35f,Voice.Bell,.7f,false);
                    Add(buf,S(.18f),.32f,N(11),.3f,Voice.Bell,.7f,false);break;
                case AudioCue.ComboBig:
                    for(int i=0;i<5;i++) Add(buf,S(.08f+i*.07f),.5f,N(i*2+2),.3f,Voice.Bell,.9f,false);break;
                case AudioCue.NearPass:
                    Hit(buf,0,.25f,.35f,14,true,ref noise);
                    Add(buf,S(.03f),.2f,N(5),.3f,Voice.Pluck,.6f,false);break;
            }
            int tail=Math.Min(buf.Length,S(.02f));
            for(int i=0;i<tail;i++) buf[buf.Length-1-i]*=i/(float)tail;
            Normalize(buf,CuePeak);
            return buf;
        }

        static void Normalize(float[] buf,float target)
        {
            float peak=0;
            for(int i=0;i<buf.Length;i++) peak=Math.Max(peak,Math.Abs(buf[i]));
            if(peak<=1e-6f) return;
            float k=target/peak;
            for(int i=0;i<buf.Length;i++) buf[i]*=k;
        }

        public static readonly AudioCue[] Cues=
        {
            AudioCue.Perfect,AudioCue.Clean,AudioCue.Rough,AudioCue.Trick,AudioCue.TrickHigh,
            AudioCue.Chain,AudioCue.Surface,AudioCue.Tube,AudioCue.Combo,AudioCue.ComboBig,AudioCue.NearPass
        };
    }

    public struct MusicMix
    {
        public float Menu,Bed,Drive,Lead;
        public float Total=>Menu+Bed+Drive+Lead;
    }

    public static class AudioLayerMix
    {
        public const float Master=.17f;
        public static float SpeedLevel(float speed)=>Mathf.Clamp01((speed-7f)/17f);
        public static float ComboLevel(int combo)=>Mathf.Clamp01(combo/12f);
        public static float Intensity(float speed,int combo)=>
            Mathf.Clamp01(.55f*SpeedLevel(speed)+.45f*ComboLevel(combo));

        // Gains are fractions of the shared music master.
        public static MusicMix Target(bool menu,bool finished,bool fallen,float speed,int combo)
        {
            if(menu) return new MusicMix{Menu=1};
            if(finished || fallen) return new MusicMix{Bed=.7f};
            float s=SpeedLevel(speed), c=ComboLevel(combo);
            return new MusicMix
            {
                Bed=.78f-.12f*Intensity(speed,combo),
                Drive=.62f*Mathf.SmoothStep(0,1,Mathf.Clamp01((s-.08f)/.7f)),
                Lead=.55f*Mathf.SmoothStep(0,1,Mathf.Clamp01(c*1.1f+.15f*s))
            };
        }
        public static float Volume(float gain,float master,bool muted)=>muted?0:Mathf.Clamp01(gain*Mathf.Max(0,master));
        public static MusicMix Approach(MusicMix from,MusicMix to,float dt)
        {
            float k=1-Mathf.Exp(-2.2f*Mathf.Max(0,dt));
            return new MusicMix
            {
                Menu=Mathf.Lerp(from.Menu,to.Menu,k),Bed=Mathf.Lerp(from.Bed,to.Bed,k),
                Drive=Mathf.Lerp(from.Drive,to.Drive,k),Lead=Mathf.Lerp(from.Lead,to.Lead,k)
            };
        }
        public static bool ComboMark(int combo)=>combo==3 || combo==5 || combo>=10 && combo%5==0;
    }

    public struct CueInput
    {
        public double Time;
        public long Run;
        public bool Landed, Fallen;
        public Grade Grade;
        public int Combo, Chain, SkillBonus, Tubes, ReefBonus;
        public Trick Trick;
    }

    public sealed class CueTracker
    {
        CueInput last;
        bool primed;
        double surfaceAt=-10;
        public readonly List<AudioCue> Fired=new List<AudioCue>(4);

        public List<AudioCue> Step(CueInput now)
        {
            Fired.Clear();
            if(!primed || now.Run!=last.Run || now.Time<last.Time)
            {
                last=default;surfaceAt=-10;primed=true;
            }
            if(!now.Fallen)
            {
                if(now.Chain>last.Chain)
                    Fired.Add(now.Chain>1?AudioCue.Chain:
                        now.Trick==Trick.Front || now.Trick==Trick.Back || now.Trick==Trick.Spin540?AudioCue.TrickHigh:AudioCue.Trick);
                if(now.Tubes>last.Tubes) Fired.Add(AudioCue.Tube);
                else if(now.SkillBonus>last.SkillBonus && now.Time-surfaceAt>.6)
                { Fired.Add(AudioCue.Surface);surfaceAt=now.Time; }
                if(now.ReefBonus>last.ReefBonus) Fired.Add(AudioCue.NearPass);
                if(now.Landed)
                {
                    switch(now.Grade)
                    {
                        case Grade.Perfect: Fired.Add(AudioCue.Perfect);break;
                        case Grade.Excellent: case Grade.Great: Fired.Add(AudioCue.Clean);break;
                        case Grade.Rough: Fired.Add(AudioCue.Rough);break;
                    }
                    if(now.Combo>last.Combo && AudioLayerMix.ComboMark(now.Combo))
                        Fired.Add(now.Combo>=10?AudioCue.ComboBig:AudioCue.Combo);
                }
            }
            last=now;
            return Fired;
        }

        public static float Gain(AudioCue cue)=>cue switch
        {
            AudioCue.Perfect=>.42f, AudioCue.Clean=>.26f, AudioCue.Rough=>.3f,
            AudioCue.Trick=>.3f, AudioCue.TrickHigh=>.32f, AudioCue.Chain=>.34f,
            AudioCue.Surface=>.16f, AudioCue.Tube=>.4f, AudioCue.Combo=>.3f,
            AudioCue.ComboBig=>.4f, AudioCue.NearPass=>.22f, _=>0
        };
    }

    public sealed class AudioBatch
    {
        public int World;
        public float[] Menu,Bed,Drive,Lead;
        public float[][] Cues;
    }

    // One background synthesis job at a time. Results are collected on the main thread.
    public sealed class AudioForge : IDisposable
    {
        readonly CancellationTokenSource cancel=new CancellationTokenSource();
        Task<AudioBatch> job;
        public bool Busy=>job!=null;
        public Exception Failure {get;private set;}

        public bool Start(int world,bool withMenu)
        {
            if(job!=null || cancel.IsCancellationRequested) return false;
            var token=cancel.Token;
            job=Task.Run(()=>Bake(world,withMenu,token),token);
            return true;
        }
        public static AudioBatch Bake(int world,bool withMenu,CancellationToken token=default)
        {
            var batch=new AudioBatch{World=world,Cues=new float[Enum.GetValues(typeof(AudioCue)).Length][]};
            foreach(var cue in AudioSynth.Cues) batch.Cues[(int)cue]=AudioSynth.Cue(cue,world);
            if(withMenu) batch.Menu=AudioSynth.Music(MusicStem.Menu,world,token);
            batch.Bed=AudioSynth.Music(MusicStem.Bed,world,token);
            batch.Drive=AudioSynth.Music(MusicStem.Drive,world,token);
            batch.Lead=AudioSynth.Music(MusicStem.Lead,world,token);
            return batch;
        }
        public bool TryTake(out AudioBatch batch)
        {
            batch=null;
            if(job==null || !job.IsCompleted) return false;
            if(job.Status==TaskStatus.RanToCompletion) batch=job.Result;
            else Failure=job.Exception?.GetBaseException() ?? new OperationCanceledException();
            job=null;
            return batch!=null;
        }
        public bool Wait(int milliseconds)
        {
            if(job==null) return true;
            try { return job.Wait(milliseconds); }
            catch(AggregateException) { return true; }
        }
        public void Dispose()
        {
            if(cancel.IsCancellationRequested) return;
            cancel.Cancel();
            if(job!=null) job.ContinueWith(t=>{ var _=t.Exception; },TaskContinuationOptions.OnlyOnFaulted);
            job=null;
        }
    }

    // Drives the layers every frame, including lobby, pause and wipeout where SoundStep is idle.
    public sealed class AudioLayers : MonoBehaviour
    {
        internal Action<float> Tick;
        internal Action Release;
        void LateUpdate()=>Tick?.Invoke(Time.unscaledDeltaTime);
        void OnDestroy(){ Release?.Invoke();Tick=null;Release=null; }
    }

    public sealed partial class SurfRide
    {
        AudioForge forge;
        AudioSource menuLayer,bedLayer,driveLayer,leadLayer;
        AudioClip[] cueClips;
        readonly CueTracker cueTracker=new CueTracker();
        MusicMix layerMix;
        AudioBatch pendingBatch;
        int pendingStep,layerWorld=-1;
        bool layersPaused,layersFailed;
        float resyncAt;

        void BuildAudioLayers()
        {
            var host=new GameObject("Audio layers");
            host.transform.SetParent(transform,false);
            AudioSource Layer()
            {
                var a=host.AddComponent<AudioSource>();
                a.playOnAwake=false;a.loop=true;a.volume=0;a.spatialBlend=0;
                return a;
            }
            menuLayer=Layer();bedLayer=Layer();driveLayer=Layer();leadLayer=Layer();
            var driver=host.AddComponent<AudioLayers>();
            driver.Tick=LayerTick;
            driver.Release=()=>forge?.Dispose();
            forge=new AudioForge();
            forge.Start(LayerWorld(),true);
        }

        int LayerWorld()=>AudioSynth.ThemeFor(profile.world,!lobby && Exploring,weather);

        AudioClip Upload(string label,float[] data)
        {
            var clip=AudioClip.Create(label,data.Length,1,AudioSynth.Rate,false);
            clip.SetData(data,0);
            owned.Add(clip);
            return clip;
        }
        void Swap(AudioSource source,AudioClip clip)
        {
            var old=source.clip;
            source.Stop();
            source.clip=clip;
            if(old){ owned.Remove(old);Destroy(old); }
        }

        void LayerTick(float dt)
        {
            if(forge==null || profile==null || music==null) return;
            if(pendingBatch==null && forge.TryTake(out var batch)){ pendingBatch=batch;pendingStep=0; }
            if(forge.Failure!=null && !layersFailed)
            {
                layersFailed=true;
                Debug.LogWarning("Audio layers unavailable: "+forge.Failure.Message);
                if(layerWorld<0 && !music.clip){ music.clip=Rhythm();music.loop=true;music.Play();if(suspended)music.Pause(); }
            }
            if(pendingBatch!=null) UploadStep();
            else if(!layersFailed && !forge.Busy && layerWorld!=LayerWorld()) forge.Start(LayerWorld(),menuLayer.clip==null);

            if(suspended!=layersPaused)
            {
                layersPaused=suspended;
                if(suspended){ menuLayer.Pause();bedLayer.Pause();driveLayer.Pause();leadLayer.Pause(); }
                else { menuLayer.UnPause();bedLayer.UnPause();driveLayer.UnPause();leadLayer.UnPause(); }
            }
            if(suspended) return;

            var l=motion.Landing;
            if(lobby) music.pitch=Mathf.MoveTowards(music.pitch,1,dt*.2f);
            var target=AudioLayerMix.Target(lobby,finished,l.Fallen,motion.Speed,l.Combo);
            layerMix=AudioLayerMix.Approach(layerMix,target,dt);
            float master=music.volume;
            menuLayer.volume=AudioLayerMix.Volume(layerMix.Menu,master,profile.mute);
            bedLayer.volume=AudioLayerMix.Volume(layerMix.Bed,master,profile.mute);
            driveLayer.volume=AudioLayerMix.Volume(layerMix.Drive,master,profile.mute);
            leadLayer.volume=AudioLayerMix.Volume(layerMix.Lead,master,profile.mute);
            bedLayer.pitch=driveLayer.pitch=leadLayer.pitch=music.pitch;
            if(bedLayer.clip && Time.unscaledTime>=resyncAt)
            {
                resyncAt=Time.unscaledTime+1;
                Resync(driveLayer);Resync(leadLayer);
            }
        }

        void Resync(AudioSource stem)
        {
            if(!stem.clip || !bedLayer.isPlaying || !stem.isPlaying) return;
            int len=bedLayer.clip.samples;
            int d=Math.Abs(stem.timeSamples-bedLayer.timeSamples);
            d=Math.Min(d,len-d);
            if(d>AudioSynth.Rate/20) stem.timeSamples=bedLayer.timeSamples;
        }

        AudioClip nextBed,nextDrive,nextLead;
        void UploadStep()
        {
            var b=pendingBatch;
            string name=AudioSynth.Theme(b.World).Name;
            switch(pendingStep++)
            {
                case 0:
                    if(cueClips!=null) foreach(var c in cueClips) if(c){ owned.Remove(c);Destroy(c); }
                    cueClips=new AudioClip[b.Cues.Length];
                    foreach(var cue in AudioSynth.Cues) cueClips[(int)cue]=Upload(cue.ToString(),b.Cues[(int)cue]);
                    break;
                case 1:
                    if(b.Menu!=null)
                    {
                        Swap(menuLayer,Upload("Menu "+AudioSynth.Menu.Name,b.Menu));
                        menuLayer.Play();
                        if(layersPaused) menuLayer.Pause();
                    }
                    break;
                case 2: nextBed=Upload(name+" bed",b.Bed);break;
                case 3: nextDrive=Upload(name+" drive",b.Drive);break;
                case 4: nextLead=Upload(name+" lead",b.Lead);break;
                default:
                    Swap(bedLayer,nextBed);Swap(driveLayer,nextDrive);Swap(leadLayer,nextLead);
                    nextBed=nextDrive=nextLead=null;
                    double at=AudioSettings.dspTime+.05;
                    bedLayer.PlayScheduled(at);driveLayer.PlayScheduled(at);leadLayer.PlayScheduled(at);
                    if(layersPaused){ bedLayer.Pause();driveLayer.Pause();leadLayer.Pause(); }
                    layerMix.Bed=layerMix.Drive=layerMix.Lead=0;
                    layerWorld=b.World;
                    pendingBatch=null;
                    break;
            }
        }

        void LayerCues(bool landed)
        {
            if(lobby) return;
            var l=motion.Landing;
            var fired=cueTracker.Step(new CueInput
            {
                Time=motion.Time,Run=runId,Landed=landed,Fallen=l.Fallen,Grade=l.Result,
                Combo=l.Combo,Chain=l.Chain,Trick=l.PendingTrick!=Trick.None?l.PendingTrick:l.LandedTrick,
                SkillBonus=motion.Skills.Bonus,Tubes=motion.Cleared,ReefBonus=motion.ReefBonus
            });
            if(cueClips==null || profile.quietFx) return;
            for(int i=0;i<fired.Count;i++)
            {
                var clip=cueClips[(int)fired[i]];
                if(clip) cues.PlayOneShot(clip,CueTracker.Gain(fired[i]));
            }
        }
    }
}
