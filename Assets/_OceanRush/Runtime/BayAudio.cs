using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        AudioSource wind, cues, music, foamAudio, tubeAudio;
        AudioClip rise, land, pickup;
        AudioSource Channel(AudioClip clip)
        {
            var a=gameObject.AddComponent<AudioSource>();
            a.playOnAwake=false;
            if(clip) { a.clip=clip; a.loop=true; a.volume=0; a.Play(); }
            return a;
        }
        AudioClip Synthesize(string label,float seconds,System.Func<float,float> sample)
        {
            const int hz=22050;
            var data=new float[Mathf.RoundToInt(seconds*hz)];
            for(int i=0;i<data.Length;i++) data[i]=sample(i/(float)hz);
            var clip=AudioClip.Create(label,data.Length,1,hz,false);
            clip.SetData(data,0); owned.Add(clip); return clip;
        }
        void BuildAudio()
        {
            var rng=new System.Random(81);
            float low=0;
            float Noise() => (float)rng.NextDouble()*2-1;
            wind=Channel(Synthesize("Wake",3,t=>low+=.21f*(Noise()-low)));
            float hiss=0,rumble=0;
            foamAudio=Channel(Synthesize("Rail foam",4,t=>{
                float n=Noise();
                hiss+=.48f*(n-hiss);
                return (n-hiss)*(.5f+.14f*Mathf.Cos(3.141593f*t)+.16f*Mathf.Sin(14.13717f*t));
            }));
            tubeAudio=Channel(Synthesize("Barrel roar",4,t=>{
                rumble+=.036f*(Noise()-rumble);
                return Mathf.Clamp(3.1f*rumble,-1,1)*(.69f+.2f*Mathf.Cos(t*4.712389f));
            }));
            cues=Channel(null);
            rise=Synthesize("Lift",.38f,t=>(.35f*Noise()+.26f*Mathf.Sin(t*(1200+2400*t)))*Mathf.Sin(t*8.267f));
            land=Synthesize("Touchdown",.55f,t=>(.44f*Noise()+.51f*Mathf.Sin(540*t))*Mathf.Exp(-9*t));
            pickup=Synthesize("Star",.3f,t=>.43f*Mathf.Sin(t*(t<.085f?4950:6600))*Mathf.Exp(-12*t));
            // music stays the shared gain and pitch control; AudioLayers.cs plays the stems.
            music=Channel(null);
            BuildAudioLayers();
        }

        // Fallback loop used only if background synthesis fails.
        AudioClip Rhythm()
        {
            int[] root={45,50,47,52,45,49,50,52};
            int[] pattern={0,7,14,16,12,7,19,14};
            return Synthesize("Tidepool",16,t=>{
                int bar=(int)(t/2),step=(int)(t*4)%8;
                float p=t%.25f,b=t%.5f;
                float Tone(int note,float time) => Mathf.Sin(2764.6f*Mathf.Pow(2,(note-69)/12f)*time);
                int note=root[bar]+pattern[(step+3*bar)%8]+12;
                float bell=(Tone(note,p)+.24f*Tone(note+12,p))*Mathf.Exp(-20*p);
                float bass=Tone(root[bar]-12,b)*Mathf.Exp(-6*b);
                return .36f*bell+.32f*bass+.24f*Mathf.Sin(388*b+4*Mathf.Sin(34*b))*Mathf.Exp(-19*b);
            });
        }

        public static int PulseLength(float angle)=>angle<10?18:angle<30?35:angle<=40?60:95;
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject motor;
        static AndroidJavaClass effect;
        static bool motorReady;
        static void WarmPulse()
        {
            if(motorReady)return;
            motorReady=true;
            try
            {
                using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity=unity.GetStatic<AndroidJavaObject>("currentActivity");
                motor=activity.Call<AndroidJavaObject>("getSystemService","vibrator");
                if(motor!=null && !motor.Call<bool>("hasVibrator")){motor.Dispose();motor=null;}
                if(motor!=null)effect=new AndroidJavaClass("android.os.VibrationEffect");
            }
            catch(AndroidJavaException){ motor=null;effect=null; }
        }
#else
        static void WarmPulse(){}
#endif
        static void Pulse(float angle)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                WarmPulse();
                if(motor==null || effect==null)return;
                using var pulse=effect.CallStatic<AndroidJavaObject>("createOneShot",(long)PulseLength(angle),angle<10?65:angle<30?120:220);
                motor.Call("vibrate",pulse);
            }
            catch(AndroidJavaException){ Handheld.Vibrate(); }
#elif UNITY_IOS && !UNITY_EDITOR
            if(angle>=10)Handheld.Vibrate();
#endif
        }
        void SoundStep(bool tookOff,bool landed,bool collected)
        {
            if(tookOff) cues.PlayOneShot(rise);
            if(landed && !motion.Landing.Fallen) cues.PlayOneShot(land,motion.Landing.Error<10?.44f:.92f);
            if(collected) cues.PlayOneShot(pickup);
            if((landed || motion.Landing.Fallen) && !profile.noVibration && Application.isMobilePlatform)
                Pulse(motion.Landing.Error);
            float tunnel=motion.Barrels?TubeBlend(motion.Distance):0;
            float speed=Mathf.InverseLerp(4,25,motion.Speed);
            float edge=Mathf.Abs(motion.Steering);
            float contact=motion.Flying||motion.Landing.Fallen?0:1;
            wind.volume=motion.Landing.Fallen?0:(.11f+.33f*speed+(motion.Flying?.1f:0))*(1-.68f*tunnel);
            wind.pitch=.16f*motion.Jet+.78f+.74f*speed;
            foamAudio.volume=contact*(.07f+.18f*speed+.16f*edge+.12f*motion.Jet+.15f*motion.Skills.Spray+impact*.18f);
            foamAudio.panStereo=-.52f*motion.Steering;
            foamAudio.pitch=.82f+.51f*speed;
            tubeAudio.volume=motion.Landing.Fallen?0:tunnel*(.28f+.29f*speed+.11f*(1-motion.Skills.CurrentLine));
            tubeAudio.pitch=.74f+.41f*speed;
            music.pitch=1+Mathf.Min(motion.Landing.Combo,15)*.005f;
            LayerCues(landed);
        }
    }
}
