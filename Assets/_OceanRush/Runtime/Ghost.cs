using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace OceanRush
{
    [Serializable] public class GhostRun
    {
        [Serializable] public struct Frame { public float t; public Vector3 p; public Quaternion q; }
        public string version;
        public int seed,stage,score;
        public List<Frame> frames=new List<Frame>();
        public bool Compatible(int index,int key,string build)
        {
            if(index!=stage || key!=seed || build!=version || frames==null || frames.Count<2 || frames.Count>5000) return false;
            float prev=-1;
            foreach(var f in frames)
            {
                if(!(f.t>prev && f.t<300 && f.p.sqrMagnitude<1e8f && Mathf.Abs(Quaternion.Dot(f.q,f.q)-1)<.01f))return false;
                prev=f.t;
            }
            return frames[0].t==0;
        }
        public Pose At(float t,ref int cursor)
        {
            if(cursor<0 || cursor>frames.Count-2 || t<frames[cursor].t) cursor=0;
            while(cursor+1<frames.Count-1 && frames[cursor+1].t<t) cursor++;
            var a=frames[cursor];var b=frames[cursor+1];
            float u=Mathf.InverseLerp(a.t,b.t,t);
            return new Pose(Vector3.Lerp(a.p,b.p,u),Quaternion.Slerp(a.q,b.q,u));
        }
        public float Duration=>frames==null || frames.Count==0?0:frames[frames.Count-1].t;
        // Positive when the player is ahead of the recorded ride along the course.
        public float Lead(float t,float playerZ)
        {
            int c=0;
            return playerZ-At(t,ref c).position.z;
        }
        public static bool WorthSaving(GhostRun next,GhostRun best,int stage,int seed,string build)=>
            next!=null && next.Compatible(stage,seed,build) && (best==null || next.score>best.score);
    }

    public sealed partial class SurfRide
    {
        Transform ghost;
        GhostRun previousRun,trace;
        int cursor;
        string TracePath=>automated?Path.Combine(Application.temporaryCachePath,"review-"+GetEntityId().GetHashCode()+"-"+selected+".json"):
            Path.Combine(Application.persistentDataPath,"ghost-"+selected+".json");
        void BuildGhost()
        {
            ghost=Instantiate(Deck,transform);
            ghost.name="Pace rider";
            foreach(var r in ghost.GetComponentsInChildren<Renderer>(true))
                r.sharedMaterial=Paint("50ECFF",3);
            ghost.gameObject.SetActive(false);
        }
        void ResetGhost()
        {
            ghost.gameObject.SetActive(false);
            cursor=0;previousRun=trace=null;ghostLoad=null;
            if(lobby || selected<0)return;
            trace=new GhostRun{stage=selected,seed=seed,version=Application.version};
            if(UseGhostCache)
            {
                trace.frames.Capacity=Mathf.Min(5000,(level?.seconds??60)*21+64);
                ghostLoad=Ghosts.Request(TracePath);
                TakeGhost();
                return;
            }
            if(!File.Exists(TracePath))return;
            try
            {
                if(new FileInfo(TracePath).Length>1500000)return;
                var old=JsonUtility.FromJson<GhostRun>(File.ReadAllText(TracePath));
                if(old!=null && old.Compatible(selected,seed,Application.version))previousRun=old;
            }
            catch(Exception ex) when(ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
            { Debug.LogWarning("Skipped replay: "+ex.Message); }
        }
        public static bool PaceRiderVisible(bool hasRun,bool hideGhost)=>hasRun && !hideGhost;
        void TraceStep(float t)
        {
            if(trace==null)return;
            if(ghostLoad!=null)TakeGhost();
            var f=trace.frames;
            if(f.Count==0 || t-f[f.Count-1].t>=.049f) AddPose(t);
            if(!PaceRiderVisible(previousRun!=null,profile.hideGhost))return;
            var pose=previousRun.At(t,ref cursor);
            bool visible=t<=previousRun.frames[previousRun.frames.Count-1].t &&
                (pose.position-Deck.position).sqrMagnitude>.65f;
            if(ghost.gameObject.activeSelf!=visible)ghost.gameObject.SetActive(visible);
            if(visible)ghost.SetPositionAndRotation(pose.position,pose.rotation);
        }
        void AddPose(float t)=>trace.frames.Add(new GhostRun.Frame{t=t,p=Deck.position,q=Deck.rotation});
        void SaveTrace()
        {
            if(ghostLoad!=null){ghostLoad.Wait();TakeGhost();}
            if(trace==null || trace.frames.Count==0 || previousRun!=null && previousRun.score>=Points)return;
            if(automated && selected!=0)return;
            trace.score=Points;
            if(trace.frames[trace.frames.Count-1].t<(float)motion.Time) AddPose((float)motion.Time);
            if(!GhostRun.WorthSaving(trace,previousRun,selected,seed,Application.version))
            { Debug.LogWarning("Replay not saved: invalid trace"); return; }
            if(UseGhostCache){Ghosts.Store(TracePath,trace);return;}
            try
            {
                string path=TracePath;
                File.WriteAllText(path+".tmp",JsonUtility.ToJson(trace));
                if(File.Exists(path))File.Replace(path+".tmp",path,null);
                else File.Move(path+".tmp",path);
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
            { Debug.LogWarning("Replay unavailable: "+ex.Message); }
        }
    }
}
