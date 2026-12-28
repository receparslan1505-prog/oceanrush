using UnityEngine;

namespace OceanRush
{
    public enum QualityBand { Eco, Balanced, High }

    public readonly struct DeviceHint
    {
        public readonly int MemoryMb;
        public readonly string Gpu;
        public readonly int? FrameMs;
        public DeviceHint(int memoryMb,string gpu,int? frameMs)
        {
            MemoryMb=memoryMb;
            Gpu=gpu??"";
            FrameMs=frameMs;
        }
    }

    // Picks a quality band from RAM, GPU name and measured p95 frame time.
    // profile.eco remains the user's choice and always wins for frame rate.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class QualityTier
    {
        public static QualityBand Last { get; private set; } = QualityBand.Balanced;
        public static bool LastUserEco { get; private set; }

        public static DeviceHint Probe(int? frameMs=null)=>
            new DeviceHint(SystemInfo.systemMemorySize,SystemInfo.graphicsDeviceName,frameMs);

        public static QualityBand FromMemory(int memoryMb)=>
            memoryMb>0 && memoryMb<3500?QualityBand.Eco:memoryMb<6000?QualityBand.Balanced:QualityBand.High;

        public static QualityBand FromGpu(string gpu)
        {
            if(string.IsNullOrEmpty(gpu)) return QualityBand.Balanced;
            string n=gpu.ToLowerInvariant();
            if(Has(n,"mali-g31","mali-g51","mali-g52","adreno 3","adreno 4","adreno 505","adreno 506",
                   "adreno 508","adreno 509","adreno 512","adreno 610","powervr","intel hd"))
                return QualityBand.Eco;
            if(Has(n,"adreno 6","mali-g57","mali-g68","mali-g71","mali-g72","mali-g76"))
                return QualityBand.Balanced;
            return QualityBand.High;
        }

        public static QualityBand FromFrame(int? frameMs)
        {
            if(!frameMs.HasValue || frameMs.Value<=0) return QualityBand.High;
            if(frameMs.Value>=33) return QualityBand.Eco;
            if(frameMs.Value>=22) return QualityBand.Balanced;
            return QualityBand.High;
        }

        public static QualityBand Recommend(DeviceHint hint)
        {
            var band=Min(FromMemory(hint.MemoryMb),FromGpu(hint.Gpu),FromFrame(hint.FrameMs));
            return band;
        }

        public static int WaterQuality(bool userEco,QualityBand band)=>
            userEco || band==QualityBand.Eco?0:band==QualityBand.High?2:1;

        public static int TargetFps(bool userEco)=>userEco?30:60;

        public static void Remember(bool userEco,QualityBand band)
        {
            LastUserEco=userEco;
            Last=userEco?QualityBand.Eco:band;
        }

        static QualityBand Min(QualityBand a,QualityBand b,QualityBand c)
        {
            var m=a;
            if(b<m) m=b;
            if(c<m) m=c;
            return m;
        }

        static bool Has(string n,params string[] keys)
        {
            for(int i=0;i<keys.Length;i++)
                if(n.Contains(keys[i])) return true;
            return false;
        }
    }

    // Applies the chosen water-quality band after CollectionView writes eco defaults.
    // Only runs on a device so EditMode waterQuality expectations stay intact.
    public sealed class QualityGate : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(!Application.isPlaying) return;
            if(FindAnyObjectByType<QualityGate>()!=null) return;
            var go=new GameObject("OceanRush.QualityGate");
            DontDestroyOnLoad(go);
            go.hideFlags=HideFlags.HideAndDontSave;
            go.AddComponent<QualityGate>();
        }

        void LateUpdate()
        {
            if(!Application.isMobilePlatform) return;
            var ride=FindAnyObjectByType<SurfRide>();
            ride?.SyncQualityTier();
        }
    }
}
