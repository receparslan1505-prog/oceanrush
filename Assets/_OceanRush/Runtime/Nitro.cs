using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    public partial struct SurfMotion
    {
        public int Reserve {get;private set;}
        public int Capsules {get;private set;}
        public int ExtraScore {get;private set;}
        public float NitroTime {get;private set;}
        public bool Super {get;private set;}
        public int Activations {get;private set;}
        public int Power {get;private set;}
        public float PowerTime {get;private set;}
        public bool Magnet=>Power==1 && PowerTime>0;
        public float Jet=>Mathf.Clamp01(NitroTime*3)*(Super?1.5f:1);
        public const int Interval=36;
        public static float PickupZ(int id)=>15+id*Interval;
        public float PickupX(int id)=>Barrels?TubeAxis(PickupZ(id),(float)Time,Profile):
            Profile.Side*Reef.Lane(PickupZ(id),id%4==3);
        int nextPickup;
        float recharge;
        public void EquipPower(int choice)
        {
            Power=choice;Shield=choice==2;
            PowerTime=choice==1?14:choice==4?10:choice==5?8:0;
        }
        internal void Charge()
        {
            Capsules++;
            Reserve=Mathf.Min(3,Reserve+1);
            if(Capsules%4==0 && Power!=2)EquipPower(Power);
        }
        void Fire()
        {
            if(!Course || Reserve==0 || recharge>0 || Flying || NitroTime>0)return;
            Super=Reserve==3;
            Reserve-=Super?3:1;
            NitroTime=Super?2.6f:1.45f;
            recharge=NitroTime+.65f;
            Activations++;
        }
        void PowerTick(float dt)
        {
            NitroTime=Mathf.Max(0,NitroTime-dt);
            recharge=Mathf.Max(0,recharge-dt);
            PowerTime=Mathf.Max(0,PowerTime-dt);
            if(!Course)return;
            float gap=PickupZ(nextPickup)-Distance;
            if(gap< -1.2f){nextPickup++;return;}
            if(!Flying && gap<=1.2f && Mathf.Abs(PickupX(nextPickup)-Lateral)<(Magnet?3.25f:1.95f))
            {Charge();nextPickup++;}
        }
        public bool Collected(int id)=>id<nextPickup;
    }

    public sealed partial class SurfRide
    {
        readonly Transform[] cells=new Transform[4];
        readonly Image[] bars=new Image[3];
        Text jetText,holdText;
        RectTransform jetButton,holdButton;
        bool suspended;
        int heard,triggered;
        void BuildJet()
        {
            for(int i=0;i<cells.Length;i++)
            {
                var t=cells[i]=Group("Nitro cell",transform);
                Part("Core",t,Vector3.zero,new Vector3(.52f,.58f,.52f),"06F2EC",PrimitiveType.Capsule);
                foreach(int s in new[]{-1,1})
                {
                    Part("Cap",t,Vector3.up*s*.42f,new Vector3(.55f,.064f,.55f),"103552",PrimitiveType.Cylinder);
                    Part("Rim",t,Vector3.up*s*.32f,new Vector3(.56f,.028f,.56f),"D9FFFF",PrimitiveType.Cylinder);
                }
                t.gameObject.SetActive(false);
            }
            jetButton=RideHud.Box("Nitro",rail,.816f,.463f,.158f,.115f);
            RideHud.ColorBox(jetButton,Ink);Round(jetButton);
            jetText=Line(jetButton,"Reserve",.04f,.33f,.92f,.56f,Aqua);
            for(int i=0;i<3;i++)
            {
                var bar=RideHud.Box("Cell",jetButton,.075f+.293f*i,.14f,.26f,.12f);
                RideHud.ColorBox(bar,Aqua);bars[i]=bar.GetComponent<Image>();
            }
            holdText=Line(rail,"Pause",.452f,.151f,.096f,.075f,Ink,true);
            holdButton=(RectTransform)holdText.transform.parent;Round(holdButton);
        }
        void PauseRun(bool state)
        {
            suspended=state;input.Clear();
            if(state) {wind.Pause();foamAudio.Pause();tubeAudio.Pause();music.Pause();cues.Pause();}
            else {wind.UnPause();foamAudio.UnPause();tubeAudio.UnPause();music.UnPause();cues.UnPause();}
            holdText.text=state?L("Devam","Resume"):"II";
        }
        void JetStep()
        {
            bool show=motion.Course && !motion.Landing.Fallen && !lobby;
            jetButton.gameObject.SetActive(show);
            holdButton.gameObject.SetActive(show);
            input.NitroButton=show?jetButton:null;
            float left=profile.leftHand?.026f:.816f;
            jetButton.anchorMin=new Vector2(left,.463f);
            jetButton.anchorMax=new Vector2(left+.158f,.578f);
            for(int i=0;i<cells.Length;i++)
            {
                int id=Mathf.Max(0,Mathf.CeilToInt((motion.Distance-16.2f)/SurfMotion.Interval))+i;
                var t=cells[i];
                bool on=show && !motion.Collected(id) && (!profile.eco || i<2);
                if(t.gameObject.activeSelf!=on)t.gameObject.SetActive(on);
                if(!on)continue;
                float z=SurfMotion.PickupZ(id),x=motion.PickupX(id),time=(float)motion.Time;
                t.position=new Vector3(x,Swell.Surface(x,z,time,motion.Profile)+1.05f+.14f*Mathf.Sin(4*time),z);
                t.rotation=Quaternion.Euler(8,time*110,26);
            }
            if(!show)return;
            if(heard!=motion.Capsules)
            {
                heard=motion.Capsules;cues.PlayOneShot(pickup);
                if(!profile.noVibration && Application.isMobilePlatform)Pulse(4);
            }
            if(triggered!=motion.Activations)
            {
                triggered=motion.Activations;cues.PlayOneShot(rise);
                if(!profile.noVibration && Application.isMobilePlatform)Pulse(motion.Super?31:17);
            }
            jetText.text=motion.NitroTime>0?(motion.Super?"SUPER":"NITRO")+" "+Mathf.CeilToInt(motion.NitroTime):
                motion.Reserve==3?"SUPER":motion.Reserve==0?"NITRO":"NITRO +";
            jetText.color=motion.Reserve==3 || motion.Super && motion.NitroTime>0?new Color(1,.76f,.23f):Aqua;
            for(int i=0;i<3;i++)bars[i].color=i<motion.Reserve?jetText.color:Teal;
        }
    }
}