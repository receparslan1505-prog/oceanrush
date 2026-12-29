using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        readonly ReplayBuffer replay=new();
        Transform replayDeck;
        bool Replaying=>replayDeck && replayDeck.gameObject.activeSelf;
        Text replayLabel;
        Vector4 resultWater;
        float resultContact;
        double replayTime;

        // Take a single copy before the result celebration changes the riding stance.
        void PrepareReplay()
        {
            if(replay.Count<2)return;
            replayDeck=Instantiate(Deck,transform);
            replayDeck.gameObject.SetActive(false);
        }

        void BeginReplay()
        {
            if(!finished || lobby || page!=Page.Result || !replayDeck || Replaying || !replay.Begin(out var pose))return;
            replayDeck.gameObject.SetActive(true);
            Deck.gameObject.SetActive(false);
            sheet.gameObject.SetActive(false);
            replayLabel.text=L("Tekrar  •  Çıkmak için dokun","Replay  •  Tap to exit");
            replayLabel.transform.parent.gameObject.SetActive(true);
            resultWater=water.GetVector("_Rider");
            resultContact=water.GetFloat("_Contact");
            input.Clear();
            replayTime=motion.Time-replay.Duration;
            ShowReplay(pose);
        }

        // Keep the terminal pose on screen until the next update, even on a long frame.
        internal void StepReplay(float seconds,bool exit)
        {
            if(exit || !replay.Advance(seconds,out var pose)) { StopReplay();return; }
            replayTime=System.Math.Min(motion.Time,replayTime+seconds);
            ShowReplay(pose);
        }

        void ShowReplay(Pose pose)
        {
            replayDeck.SetPositionAndRotation(pose.position,pose.rotation);
            var p=pose.position;
            float t=(float)replayTime;
            DrawSwell(p.x,p.z,t);
            water.SetVector("_Rider",new Vector4(p.x,p.z,t,0));
            water.SetFloat("_Contact",0);
            var focus=p+Vector3.up*.68f;
            // Fixed viewing angle without camera roll, impact shake or zoom.
            var eye=focus+new Vector3(5.2f,2.35f,-3.4f);
            view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
            sky.position=eye;
        }

        void StopReplay()
        {
            if(!Replaying)return;
            replay.Stop();
            replayDeck.gameObject.SetActive(false);
            Deck.gameObject.SetActive(true);
            replayLabel.transform.parent.gameObject.SetActive(false);
            sheet.gameObject.SetActive(true);
            DrawSwell(motion.Lateral,motion.Distance,(float)motion.Time);
            water.SetVector("_Rider",resultWater);
            water.SetFloat("_Contact",resultContact);
            FrameResult();
            input.Clear();
        }
    }
}
