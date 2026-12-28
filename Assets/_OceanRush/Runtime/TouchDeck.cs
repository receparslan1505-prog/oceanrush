using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Touch=UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        Sprite round,disc,ring;
        RectTransform steeringPad,skillPad,thumb;
        Text tiltLabel,skillLabel,counter,dragTip,moveLabel;
        Image skillGlow,steerFill,steerRing,skillFill,skillRing,thumbFill;
        ControlUse steerUse=ControlUse.Idle,skillUse=ControlUse.Idle;
        float rotation,dragStart,dragAngle;
        int? dragging;
        Sprite Mask(float radius,bool hollow=false)
        {
            const int size=96;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                float u=Mathf.Max(0,Mathf.Abs(x-47.5f)-47+radius);
                float v=Mathf.Max(0,Mathf.Abs(y-47.5f)-47+radius);
                float d=radius-Mathf.Sqrt(u*u+v*v);
                tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(d+.5f)*(hollow?Mathf.Clamp01(3-d):1)));
            }
            tex.Apply(false,true);
            var sprite=Sprite.Create(tex,new Rect(0,0,size,size),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,Vector4.one*20);
            owned.Add(sprite);owned.Add(tex);
            return sprite;
        }
        void Round(RectTransform box)
        {
            var img=box.GetComponent<Image>();
            img.sprite=round;img.type=Image.Type.Sliced;
        }
        void BuildControls()
        {
            moveLabel=Line(rail,"Move",.30f,.67f,.40f,.068f,Ink,true);
            moveLabel.color=Aqua;
            round=Mask(15);
            Round((RectTransform)moveLabel.transform.parent);disc=Mask(47);ring=Mask(47,true);
            Round(card);
            Image Layer(RectTransform parent,Sprite sprite,Color tint,float margin)
            {
                var r=RideHud.Box("Pad",parent,margin,margin,1-2*margin,1-2*margin);
                RideHud.ColorBox(r,tint);var img=r.GetComponent<Image>();img.sprite=sprite;return img;
            }
            RectTransform Pad(string key,out Image fill,out Image edge)
            {
                var r=RideHud.Box(key,rail,0,0,0,0);
                fill=Layer(r,disc,ControlStyle.IdleFill,0);
                edge=Layer(r,ring,ControlStyle.IdleRing,0);
                return r;
            }
            steeringPad=Pad("Steering",out steerFill,out steerRing);
            skillPad=Pad("Skills",out skillFill,out skillRing);
            thumbFill=Layer(steeringPad,disc,ControlStyle.IdleThumb,.34f);
            thumb=thumbFill.rectTransform;
            skillGlow=Layer(skillPad,disc,ControlStyle.IdleGlow,.07f);
            tiltLabel=Line(steeringPad,"Axis",.16f,.14f,.68f,.72f,new Color(1,1,1,.85f));
            tiltLabel.text="↑\n‹      ›\n↓";
            skillLabel=Line(skillPad,"Trick signals",.09f,.18f,.82f,.64f,Color.white);
            counter=Line(card,"Model info",.22f,.302f,.56f,.098f,Aqua);
            dragTip=Line(sheet,"Turntable",.042f,.042f,.31f,.058f,Ink,true);
            Round((RectTransform)dragTip.transform.parent);
        }
        void Controls(RideCommand action)
        {
            bool active=!motion.Landing.Fallen;
            var skill=motion.Skills;
            bool tubeZone=motion.Barrels && SurfMotion.InTube(motion.Distance);
            bool show=active && (tubeZone || skill.Feedback>0 || skill.Loaded || motion.Grabbing);
            bool changed=moveLabel.transform.parent.gameObject.activeSelf!=show;
            if(changed)moveLabel.transform.parent.gameObject.SetActive(show);
            if(show && (motion.Time>=nextHud || changed))
            {
                if(motion.Grabbing)moveLabel.text=motion.HeelSide?L("Arka kenar • Bırak","Heel rail • Release"):L("Ön kenar • Bırak","Toe rail • Release");
                else if(tubeZone)moveLabel.text=$"{skill.TubeSeconds:F1} s  •  {L("Çizgi","Line")} %{Mathf.RoundToInt(skill.CurrentLine*100)}";
                else if(skill.Loaded)moveLabel.text=L("Yükselişte yukarı çek","Pull up on the rise");
                else moveLabel.text=skill.Last switch{
                    SurfaceMove.BottomTurn=>L("Dip dönüşü +100","Bottom turn +100"),
                    SurfaceMove.Cutback=>L("Tepe dönüşü +175","Cutback +175"),
                    SurfaceMove.Snap=>L("Snap +140","Snap +140"),
                    SurfaceMove.Floater=>L("Floater +160","Floater +160"),
                    SurfaceMove.Reentry=>L("Reentry +190","Reentry +190"),
                    SurfaceMove.Carve=>L("Carve +120","Carve +120"),
                    SurfaceMove.TubeExit=>L("Tüp çıkışı +","Tube exit +")+skill.LastAward,
                    _=>L("Ritmik hızlanma","Pump boost")};
            }
            if(steeringPad.gameObject.activeSelf!=active)
            { steeringPad.gameObject.SetActive(active);skillPad.gameObject.SetActive(active); }
            if(!active)return;
            float radius=Mathf.Min(rail.rect.height*.106f,rail.rect.width*.075f);
            void Place(RectTransform r,bool left)
            {
                var anchor=ControlStyle.PadAnchor(left);
                if(r.anchorMin!=anchor || r.anchorMax!=anchor)r.anchorMin=r.anchorMax=anchor;
                if(!Mathf.Approximately(r.sizeDelta.x,radius*2))r.sizeDelta=Vector2.one*radius*2;
            }
            Place(steeringPad,!profile.leftHand);Place(skillPad,profile.leftHand);
            thumb.anchoredPosition=action.Stick*radius*.63f;
            var steer=SteerUse(input.SteeringHeld,action,tubeZone);
            if(steer!=steerUse)
            {
                steerUse=steer;
                steerFill.color=ControlStyle.Fill(steer);
                steerRing.color=ControlStyle.Ring(steer);
                thumbFill.color=ControlStyle.Thumb(steer);
            }
            var use=SkillUse(input.SkillHeld,action,tubeZone);
            if(use!=skillUse)
            {
                skillUse=use;
                skillFill.color=ControlStyle.Fill(use);
                skillRing.color=ControlStyle.Ring(use);
                skillGlow.color=ControlStyle.Glow(use);
            }
            skillLabel.text=motion.Flying?AirPad(motion.Landing,motion.SpinKind,profile.english):L("↑\nHIZ\n↓","↑\nBOOST\n↓");
        }
        internal static ControlUse SteerUse(bool held,RideCommand action,bool tube)=>
            ControlStyle.FromRide(false,held || action.Stick.sqrMagnitude>0,false,false,tube);
        internal static ControlUse SkillUse(bool held,RideCommand action,bool tube)=>
            ControlStyle.FromRide(false,held,action.Boost,action.Grab,tube,action.Spin,action.Flip!=0);
        internal static string AirPad(Landing l,Trick spinning,bool en)
        {
            bool spun=l.Scored(Trick.Spin) || l.Scored(Trick.Reverse) || spinning==Trick.Spin || spinning==Trick.Reverse;
            int chain=l.Chain+(spinning!=Trick.None?1:0);
            if(spun && chain<l.Capacity && !l.Scored(Trick.Spin540) && spinning!=Trick.Spin540)
            {
                bool back=l.Scored(Trick.Reverse) || spinning==Trick.Reverse;
                return en?(back?"‹ 540°\nSWIPE AGAIN\nHOLD · GRAB":"540° ›\nSWIPE AGAIN\nHOLD · GRAB"):
                    (back?"‹ 540°\nTEKRAR KAYDIR\nTUT · TUTUŞ":"540° ›\nTEKRAR KAYDIR\nTUT · TUTUŞ");
            }
            return en?"↑ FLIP ↓\n‹REV 360›\nHOLD · GRAB":"↑ TAKLA ↓\n‹TERS 360›\nTUT · TUTUŞ";
        }
        void RotatePreview(bool tap,Vector2 pos)
        {
            if(page!=Page.Shop || shelf==Category.World){dragging=null;inspect.End();return;}
            var area=Screen.safeArea;
            if(tap && dragging==null && area.Contains(pos) && pos.x<area.xMin+.39f*area.width)
            {
                dragging=-1;
                foreach(var t in Touch.activeTouches)
                    if(t.phase==Phase.Began){dragging=t.touchId;break;}
                dragStart=pos.x;dragAngle=rotation;
                if(shelf==Category.Board)inspect.Begin(pos.x,area.width);
            }
            if(dragging==null)return;
            float x=dragStart;
            bool held=false;
            if(dragging==-1 && Mouse.current!=null)
            {held=Mouse.current.leftButton.isPressed;x=Mouse.current.position.ReadValue().x;}
            else foreach(var t in Touch.activeTouches)
                if(t.touchId==dragging && t.phase!=Phase.Ended && t.phase!=Phase.Canceled)
                {held=true;x=t.screenPosition.x;}
            if(!held){dragging=null;inspect.End();return;}
            if(shelf==Category.Board)
            {
                // Every held frame, so a resting finger bleeds off the spin.
                inspect.Move(x,Time.deltaTime);
                TurnBoard();
                return;
            }
            float angle=dragAngle-(x-dragStart)*540/Mathf.Max(1,area.width);
            if(Mathf.Abs(angle-rotation)<.05f)return;
            rotation=angle;
            FrameProduct(false);
        }
        void TurnBoard()
        {
            boardHull.SetPositionAndRotation(Deck.position+Vector3.up*2.15f,inspect.Pose());
        }
        void FrameProduct(bool preview)
        {
            if(MayaPortrait)
            {
                float t=profile.reducedMotion?0:lobbyTime;
                rider.Maya.LobbyPose(t);
                var portrait=MayaPortraitCamera(new Pose(Deck.position,Deck.rotation),view.aspect,rotation,t,page==Page.Shop);
                view.nearClipPlane=2.4f;
                view.fieldOfView=MayaPortraitFov;
                view.transform.SetPositionAndRotation(portrait.position,portrait.rotation);
                sky.position=portrait.position;
                return;
            }
            var aim=LobbyPageAim(preview,Deck.position,boardHull.position);
            var eye=LobbyPageBaseEye(preview,Deck.position,boardHull.position,view.aspect,rotation);
            // The upright board preview sits closer than the rider.
            view.nearClipPlane=preview?1.4f:2.4f;
            view.fieldOfView=42;
            view.transform.SetPositionAndRotation(eye,LobbyBaseRot(eye,aim,view.aspect));
            sky.position=eye;
        }
    }
}
