using System;
using UnityEngine;

namespace OceanRush
{
    // Independent v3 → v4 draft. Does not touch BayStore, Fresh or live validation.
    public sealed class SaveExpansion
    {
        public const int Version=4, Stages=100, Worlds=5, Live=60, LiveWorlds=3;
        public readonly BaySave Kept, Draft;

        SaveExpansion(BaySave kept,BaySave draft){ Kept=kept; Draft=draft; }

        public BaySave Revert()=>Clone(Kept);

        public static bool IsV3(BaySave s)
        {
            if(s==null || s.version!=3 || s.record<0 || s.coins<0) return false;
            if(s.medals==null || s.medals.Length!=Live || s.access==null || s.access.Length!=LiveWorlds) return false;
            if(s.rider<0 || s.rider>=6 || s.board<0 || s.board>=12) return false;
            if(s.world<0 || s.world>=LiveWorlds || s.sensitivity<0 || s.sensitivity>2) return false;
            for(int i=0;i<s.access.Length;i++) if(s.access[i]<1 || s.access[i]>20) return false;
            return true;
        }

        public static bool IsV4(BaySave s)
        {
            if(s==null || s.version!=Version || s.record<0 || s.coins<0) return false;
            if(s.medals==null || s.medals.Length!=Stages || s.access==null || s.access.Length!=Worlds) return false;
            if(s.rider<0 || s.rider>=6 || s.board<0 || s.board>=12) return false;
            if(s.world<0 || s.world>=Worlds || s.sensitivity<0 || s.sensitivity>2) return false;
            if((s.ownedWorlds&~31)!=0 || (s.ownedWorlds&(1<<s.world))==0) return false;
            if(s.unlocked!=s.access[0]) return false;
            for(int i=0;i<s.medals.Length;i++) if(s.medals[i]<0 || s.medals[i]>3) return false;
            for(int i=0;i<s.access.Length;i++) if(s.access[i]<1 || s.access[i]>20) return false;
            return true;
        }

        public static bool CareerIndex(int i)=>i>=0 && i<Stages;
        public static bool SpecialMode(int i)=>i<0;

        public static bool CanPlay(BaySave s,int i)
        {
            if(!CareerIndex(i) || !IsV4(s)) return false;
            return (s.ownedWorlds&(1<<(i/20)))!=0 && i%20<s.access[i/20];
        }

        public static bool TryFromV3(BaySave source,out SaveExpansion expansion)
        {
            expansion=null;
            if(!IsV3(source) || IsV4(source)) return false;
            var kept=Clone(source);
            var draft=Clone(source);
            draft.version=Version;
            var medals=new int[Stages];
            for(int i=0;i<Live;i++) medals[i]=Mathf.Clamp(source.medals[i],0,3);
            draft.medals=medals;
            draft.access=new[]{source.access[0],source.access[1],source.access[2],1,1};
            draft.ownedWorlds=source.ownedWorlds&7;
            if((draft.ownedWorlds&1)==0) draft.ownedWorlds|=1;
            if((draft.ownedWorlds&(1<<draft.world))==0) draft.world=0;
            draft.unlocked=draft.access[0];
            if(!IsV4(draft)) return false;
            expansion=new SaveExpansion(kept,draft);
            return true;
        }

        public static SaveExpansion FromV3(BaySave source)
        {
            if(!TryFromV3(source,out var expansion)) throw new InvalidOperationException("Not a valid v3 profile");
            return expansion;
        }

        public static BaySave PreviewFresh()
        {
            var s=BaySave.Fresh();
            s.version=Version;
            s.medals=new int[Stages];
            s.access=new[]{1,1,1,1,1};
            s.ownedWorlds=1;
            s.unlocked=1;
            s.world=0;
            return s;
        }

        static BaySave Clone(BaySave s)=>JsonUtility.FromJson<BaySave>(JsonUtility.ToJson(s));
    }
}
