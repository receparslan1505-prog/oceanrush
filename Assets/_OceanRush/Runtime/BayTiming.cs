using UnityEngine;
using System.IO;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        int frames,slow,lateFrames;
        readonly int[] frameTimes=new int[501];
        string initialTemp;
        int Percentile95()
        {
            int remaining=Mathf.CeilToInt(frames*.95f);
            for(int i=0;i<frameTimes.Length;i++)
                if((remaining-=frameTimes[i])<=0)return i;
            return 500;
        }
        float startup;
        long memoryPeak;
        float sampleAt;
        static string BatteryTemperature()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var context=player.GetStatic<AndroidJavaObject>("currentActivity");
                using var filter=new AndroidJavaObject("android.content.IntentFilter","android.intent.action.BATTERY_CHANGED");
                using var intent=context.Call<AndroidJavaObject>("registerReceiver",new object[]{null,filter});
                int temp=intent.Call<int>("getIntExtra","temperature",-999);
                if(temp!=-999) return (temp*.1f).ToString("F1")+" C";
            }
            catch(AndroidJavaException) { }
#endif
            return "N/A";
        }
        float elapsed,peak,transition,peakAt;
        string lastRun="";
        void SampleRun()
        {
            if(automated || motion.Landing.Fallen || !Application.isMobilePlatform) return;
            float dt=Time.unscaledDeltaTime;
            if(dt<=0) return;
            if(frames==0 && initialTemp==null)initialTemp=BatteryTemperature();
            frameTimes[Mathf.Min(500,Mathf.CeilToInt(dt*1000))]++;
            if(Application.targetFrameRate>0 && dt>1f/Application.targetFrameRate+.001f)lateFrames++;
            elapsed+=dt;
            frames++;
            if(dt>.03334f) slow++;
            if(dt>peak){peak=dt;peakAt=elapsed;}
            if(elapsed>=sampleAt)
            {
                memoryPeak=System.Math.Max(memoryPeak,UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
                sampleAt=elapsed+1;
            }
            if(frames==1 || frames%45==0) SyncQualityTier();
            if(elapsed>=1800) FinishSample();
        }
        QualityHold qualityHold;
        float qualityAt;
        public void SyncQualityTier()
        {
            if(profile==null) return;
            // The 30 FPS eco cap would otherwise read as a slow device.
            int frameMs=frames>=90 && !profile.eco?Percentile95():0;
            float since=Mathf.Max(0,elapsed-qualityAt);
            qualityAt=elapsed;
            var band=qualityHold.Update(QualityTier.Device,frameMs,since);
            QualityTier.Remember(profile.eco,band);
            if(!Application.isMobilePlatform) return;
            waterQuality=QualityTier.WaterQuality(profile.eco,band);
        }
        void FinishSample()
        {
            if(frames>0 && elapsed>1)
            {
                lastRun=$"{elapsed:F1} s   •   {frames/elapsed:F1} FPS   •   {elapsed*1000/frames:F1} ms";
                string battery=BatteryTemperature();
                string report=$"{WorldName} / {Application.version} / {SystemInfo.deviceModel} / {SystemInfo.operatingSystem}\n"+
                    $"{Screen.width}x{Screen.height} / {SystemInfo.graphicsDeviceName}\n"+
                    $"Course {selected} / seed {motion.Profile.Seed} / eco {profile.eco} / barrels {motion.Barrels}\n"+
                    $"p95 (ms, capped at 500): {Percentile95()} / over budget +1ms: {lateFrames} / initial battery: {initialTemp}\n"+
                    $"{lastRun}\nKare: {frames} / 33,34 ms üzeri: {slow} / En uzun: {peak*1000:F1} ms\n"+
                    $"Unity peak {memoryPeak/1048576f:F1} MiB / battery {battery} / menu ready {startup:F2}s / target {Application.targetFrameRate} FPS\n"+
                    $"quality {QualityTier.Last} / water {waterQuality} / user eco {profile.eco}\n"+
                    $"Geçiş hazırlığı: {transition*1000:F1} ms / en uzun kare anı: {peakAt:F2} s\n"+
                    $"Ses katmanları: {(layersFailed?"hata":layerWorld>=0?AudioSynth.Theme(layerWorld).Name:"hazırlanıyor")} / menü {(menuLayer && menuLayer.clip?"var":"yok")} / ipucu {(cueClips!=null?"var":"yok")}\n"+
                    RunTally.Report(motion);
                initialTemp=battery;
                try
                {
                    File.WriteAllText(Path.Combine(Application.persistentDataPath,"bay-last-run.txt"),report);
                    if(elapsed>=180) File.WriteAllText(Path.Combine(Application.persistentDataPath,$"bay-{Application.targetFrameRate}-{(elapsed>=1800?30:3)}min.txt"),report);
                }
                catch(IOException e) { Debug.LogWarning(e.Message); }
            }
            elapsed=peak=sampleAt=qualityAt=0;memoryPeak=0;frames=slow=lateFrames=0;
            System.Array.Clear(frameTimes,0,frameTimes.Length);
        }
    }
}
