using System;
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
        public const int BalancedMs=22, EcoMs=33;
        public const int MaxWaterQuality=1;
        static readonly string[] EcoGpus={"mali-g31","mali-g51","mali-g52","adreno 3","adreno 4","adreno 505","adreno 506",
            "adreno 508","adreno 509","adreno 512","adreno 610","powervr","intel hd"};
        static readonly string[] BalancedGpus={"adreno 6","mali-g57","mali-g68","mali-g71","mali-g72","mali-g76"};
        static bool probed;
        static QualityBand device;

        public static QualityBand Last { get; private set; } = QualityBand.Balanced;
        public static bool LastUserEco { get; private set; }

        // Hardware limits are classified once per process.
        public static QualityBand Device
        {
            get
            {
                if(!probed)
                {
                    device=Min(FromMemory(SystemInfo.systemMemorySize),FromGpu(SystemInfo.graphicsDeviceName),QualityBand.High);
                    probed=true;
                }
                return device;
            }
        }

        public static DeviceHint Probe(int? frameMs=null)=>
            new DeviceHint(SystemInfo.systemMemorySize,SystemInfo.graphicsDeviceName,frameMs);

        public static QualityBand FromMemory(int memoryMb)=>
            memoryMb>0 && memoryMb<3500?QualityBand.Eco:memoryMb<6000?QualityBand.Balanced:QualityBand.High;

        public static QualityBand FromGpu(string gpu)
        {
            if(string.IsNullOrEmpty(gpu)) return QualityBand.Balanced;
            if(Has(gpu,EcoGpus)) return QualityBand.Eco;
            if(Has(gpu,BalancedGpus)) return QualityBand.Balanced;
            return QualityBand.High;
        }

        public static QualityBand FromFrame(int? frameMs)
        {
            if(!frameMs.HasValue || frameMs.Value<=0) return QualityBand.High;
            if(frameMs.Value>=EcoMs) return QualityBand.Eco;
            if(frameMs.Value>=BalancedMs) return QualityBand.Balanced;
            return QualityBand.High;
        }

        public static QualityBand Recommend(DeviceHint hint)
        {
            var band=Min(FromMemory(hint.MemoryMb),FromGpu(hint.Gpu),FromFrame(hint.FrameMs));
            return band;
        }

        // High keeps the previous default until an S22 measurement supports raising it.
        public static int WaterQuality(bool userEco,QualityBand band)=>
            userEco || band==QualityBand.Eco?0:MaxWaterQuality;

        public static int TargetFps(bool userEco)=>userEco?30:60;

        public static void Remember(bool userEco,QualityBand band)
        {
            LastUserEco=userEco;
            Last=userEco?QualityBand.Eco:band;
        }

        internal static QualityBand Min(QualityBand a,QualityBand b,QualityBand c)
        {
            var m=a;
            if(b<m) m=b;
            if(c<m) m=c;
            return m;
        }

        static bool Has(string n,string[] keys)
        {
            for(int i=0;i<keys.Length;i++)
                if(n.IndexOf(keys[i],StringComparison.OrdinalIgnoreCase)>=0) return true;
            return false;
        }
    }

    // Holds the active band until a change has persisted. Rising needs a margin
    // below the drop threshold and a longer wait than dropping.
    public struct QualityHold
    {
        public const float DropDelay=8f, RiseDelay=30f;
        public const int HysteresisMs=4;
        bool ready;
        QualityBand band,pending;
        float held;
        public QualityBand Band=>band;

        public QualityBand Update(QualityBand device,int frameMs,float seconds)
        {
            if(!ready)
            {
                ready=true;
                band=pending=device;
                return band;
            }
            if(band>device) band=pending=device;
            if(frameMs<=0)
            {
                pending=band;
                held=0;
                return band;
            }
            var target=band;
            var measured=QualityTier.Min(device,QualityTier.FromFrame(frameMs),QualityBand.High);
            if(measured<band) target=measured;
            else if(band<device)
            {
                var recovered=QualityTier.Min(device,QualityTier.FromFrame(frameMs+HysteresisMs),QualityBand.High);
                if(recovered>band) target=recovered;
            }
            if(target==band)
            {
                pending=band;
                held=0;
                return band;
            }
            bool dropping=target<band;
            if(pending==band || (pending<band)!=dropping) held=0;
            pending=target;
            held+=Mathf.Max(0,seconds);
            if(held>=(dropping?DropDelay:RiseDelay))
            {
                band=target;
                held=0;
            }
            return band;
        }
    }
}
