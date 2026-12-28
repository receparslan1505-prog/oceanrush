using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase = UnityEngine.InputSystem.TouchPhase;

namespace OceanRush
{
    public readonly struct RideCommand
    {
        public readonly Vector2 Stick;
        public readonly bool Boost, Release, Spin, Grab, Heel, Nitro;
        public readonly int Flip, SpinSign;
        public RideCommand(Vector2 stick, bool boost = false, bool release = false, int flip = 0, bool spin=false, bool grab=false,bool heel=false,bool nitro=false,int spinSign=0)
        {
            Stick = Vector2.ClampMagnitude(stick, 1);
            Nitro=nitro; Boost = boost; Spin=spin; Grab=grab; Heel=heel;
            Release = release;
            Flip = Mathf.Clamp(flip,-1,1);
            SpinSign = !spin ? 0 : spinSign<0 ? -1 : 1;
        }
    }

    // Ownership is assigned on contact, never by the current screen position.
    public sealed class RideInput
    {
        public bool LeftHand;
        public float Sensitivity=1;
        public RectTransform NitroButton;
        private bool fire;
        private int? left, right;
        private Vector2 origin, stick;
        private bool release;
        private float startY,startX;
        private bool spin;
        private bool swipeUsed,heel;
        private int flip,spinDir;
        private const int MouseId = -1;

        public void Begin(int id, Vector2 position, Rect safe)
        {
            if (!safe.Contains(position) || left == id || right == id) return;
            if(NitroButton && RectTransformUtility.RectangleContainsScreenPoint(NitroButton,position))
            {fire=true;return;}
            if ((position.x < safe.center.x) != LeftHand)
            {
                if (left.HasValue) return;
                left = id;
                origin = position;
                stick = Vector2.zero;
            }
            else if (!right.HasValue) { right=id; heel=position.y>safe.center.y; startX=position.x; startY=position.y; swipeUsed=false; }
        }

        public void Move(int id, Vector2 position, float height)
        {
            if(id==right && !swipeUsed && Mathf.Abs(position.x-startX)>height*.12f && Mathf.Abs(position.x-startX)>Mathf.Abs(position.y-startY))
            { spin=true; spinDir=position.x>startX?1:-1; swipeUsed=true; }
            else if (id == right && !swipeUsed && Mathf.Abs(position.y-startY) > height*.085f)
            {
                flip = position.y>startY ? -1 : 1;
                swipeUsed = true;
            }
            if (id != left) return;
            var displacement = (position-origin)*Sensitivity/Mathf.Max(1, height*.145f);
            stick = displacement.normalized * Mathf.InverseLerp(.07f, 1f, displacement.magnitude);
        }

        public void End(int id, bool canceled = false)
        {
            if (id == left) { left = null; stick = Vector2.zero; }
            if (id == right) { right = null; release = !canceled; }
        }

        public void Clear()
        {
            fire=false;left = right = null; spin=false;
            flip=spinDir=0;
            stick = Vector2.zero;
            release = false;
        }

        public RideCommand Consume()
        {
            var command = new RideCommand(stick, right.HasValue, release,flip,spin,right.HasValue && !swipeUsed,heel,fire,spinDir);
            fire=false;
            spin=false;
            flip=spinDir=0;
            release = false;
            return command;
        }

        public RideCommand Read()
        {
            var area = Screen.safeArea;
            foreach (var touch in Touch.activeTouches)
            {
                var id = touch.touchId;
                switch (touch.phase)
                {
                    case Phase.Began: Begin(id, touch.startScreenPosition, area); break;
                    case Phase.Moved: Move(id, touch.screenPosition, area.height); break;
                    case Phase.Ended: End(id); break;
                    case Phase.Canceled: End(id,true); break;
                }
            }

            var mouse = Mouse.current;
            if (mouse != null && Touch.activeTouches.Count == 0)
            {
                var p = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame) Begin(MouseId,p,area);
                if (mouse.leftButton.isPressed) Move(MouseId,p,area.height);
                if (mouse.leftButton.wasReleasedThisFrame) End(MouseId);
            }
            else if (left == MouseId || right == MouseId) End(MouseId,true);

            var result = Consume();
            var keys = Keyboard.current;
            if (keys == null) return result;
            var axis = result.Stick;
            if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) axis.x--;
            if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) axis.x++;
            if (keys.wKey.isPressed || keys.upArrowKey.isPressed) axis.y++;
            if (keys.sKey.isPressed || keys.downArrowKey.isPressed) axis.y--;
            return new RideCommand(axis, result.Boost || keys.spaceKey.isPressed,
                result.Release || keys.spaceKey.wasReleasedThisFrame,
                keys.qKey.wasPressedThisFrame ? -1 : keys.eKey.wasPressedThisFrame ? 1 : result.Flip,
                keys.fKey.wasPressedThisFrame || keys.bKey.wasPressedThisFrame || result.Spin,keys.gKey.isPressed || keys.hKey.isPressed || result.Grab,keys.hKey.isPressed || result.Heel,result.Nitro || keys.nKey.wasPressedThisFrame,
                keys.bKey.wasPressedThisFrame?-1:result.Spin?result.SpinSign:keys.fKey.wasPressedThisFrame?1:0);
        }
    }
}
