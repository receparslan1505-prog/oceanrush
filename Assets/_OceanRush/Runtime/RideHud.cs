using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    // All graphics stay within the scene's safe area. Touch input is handled separately.
    internal sealed class RideHud
    {
        private readonly RectTransform root, fill;
        private readonly Text speed, action, score, result;
        private readonly RectTransform retry;
        private int oldScore=-1, oldPending=-1;
        private Grade previous;
        private int lastSpeed = -1;

        internal static RectTransform Box(string name, Transform parent, float x, float y, float w, float h)
        {
            var r = (RectTransform)new GameObject(name,typeof(RectTransform)).transform;
            r.SetParent(parent,false);
            r.anchorMin = new Vector2(x,y);
            r.anchorMax = new Vector2(x+w,y+h);
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        internal static void ColorBox(RectTransform r, Color c)
        {
            var image = r.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.color = c;
        }

        internal static Text Label(RectTransform r)
        {
            var text = r.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 6;
            text.resizeTextMaxSize = 64;
            text.raycastTarget = false;
            return text;
        }

        Text retryLabel;
        public bool English;
        internal static string RetryPrompt(bool en,bool touch)=>
            (en?"RETRY • TAP":"TEKRAR • DOKUN")+(touch?"":" / R");
        internal static string Angle(float? degrees)=>degrees.HasValue?$"{Mathf.RoundToInt(degrees.Value)}°":"—";
        internal static string LastLanding(Landing landing,bool en)=>
            (en?"Last landing ":"Son iniş ")+Angle(landing.LastAngle);
        internal static string FallReason(FallCause cause,bool en)=>cause switch{
            FallCause.Rock=>en?"Rock impact":"Kayaya çarptın",
            FallCause.Tube=>en?"Tube wall impact":"Tüp duvarına çarptın",
            FallCause.Angle=>en?"Landing angle over 40°":"İniş açısı 40° sınırını aştı",
            _=>""
        };
        public void Translate(bool en)
        {
            English=en; oldScore=-1;
            retryLabel.text=RetryPrompt(en,Application.isMobilePlatform || UnityEngine.InputSystem.Touchscreen.current!=null);
        }
        public RideHud(Transform parent)
        {
            root = Box("Ride instruments",parent,0,0,1,1);
            var plate = Box("Telemetry",root,.025f,.86f,.205f,.1f);
            ColorBox(plate,new Color(.015f,.09f,.15f,.82f));
            speed = Label(Box("Speed",plate,.04f,.32f,.44f,.55f));
            action = Label(Box("Takeoff",plate,.51f,.38f,.43f,.39f));
            var bar = Box("Charge",plate,.06f,.13f,.88f,.077f);
            ColorBox(bar,new Color(1,1,1,.22f));
            fill = Box("Available",bar,0,0,1,1);
            ColorBox(fill,new Color(.25f,1,.85f));
            var scorePlate=Box("Points",root,.74f,.88f,.235f,.075f);
            ColorBox(scorePlate,new Color(.025f,.10f,.17f,.94f));
            score=Label(Box("Score",scorePlate,.04f,.14f,.92f,.72f));
            score.color=Color.white;
            result=Label(Box("Landing",root,.31f,.765f,.38f,.07f));
            result.color=new Color(.02f,.15f,.24f);
            retry=Box("Retry",root,.31f,.15f,.38f,.099f);
            ColorBox(retry,new Color(.025f,.12f,.2f,.88f));
            retryLabel=Label(Box("Retry prompt",retry,.04f,.12f,.92f,.76f)); Translate(false);
            retry.gameObject.SetActive(false);
        }

        public void Refresh(SurfMotion motion, LaunchMode mode,int total)
        {
            var l=motion.Landing;
            if(oldScore!=total || oldPending!=l.Pending)
            {
                oldScore=total;
                oldPending=l.Pending;
                score.text=l.Pending>0 ? $"{total}  +{l.Pending}" : $"{total} {(English?"PTS":"PUAN")}";
            }
            if(previous!=l.Result)
            {
                previous=l.Result;
                string grade=English?previous.ToString().ToUpperInvariant():previous switch{
                    Grade.Perfect=>"KUSURSUZ",Grade.Excellent=>"HARİKA",Grade.Great=>"ÇOK İYİ",
                    Grade.Good=>"İYİ",Grade.Rough=>"SERT",Grade.Wipeout=>"DÜŞÜŞ",_=>""};
                result.text=previous==Grade.None ? "" : l.Fallen
                    ? $"{grade}  •  {LastLanding(l,English)}" : $"{grade}  {Angle(l.LastAngle)}";
                result.color=l.Fallen?Color.white:new Color(.02f,.15f,.24f);
                retry.gameObject.SetActive(l.Fallen);
            }
            if(motion.Flying)
                result.text=TrickBook.Label(l.PendingTrick,English);
            if(motion.Flying && l.Chain>1) result.text+="  ×"+l.Chain;
            int value = Mathf.RoundToInt(motion.Speed*3.6f);
            if (value != lastSpeed) { speed.text = value + " km/h"; lastSpeed = value; }
            fill.anchorMax = new Vector2(motion.Energy,1);
            action.text = English ? (l.Fallen?"WIPEOUT":motion.Flying?"AIR":mode==LaunchMode.Release && motion.NearCrest?"LET GO":motion.Boosting?"BOOST":mode==LaunchMode.Natural?"AUTO":"MANUAL") : l.Fallen ? "DÜŞÜŞ" : motion.Flying ? "HAVADA" :
                mode == LaunchMode.Release && motion.NearCrest ? "BIRAK" :
                motion.Boosting ? "TURBO" : mode == LaunchMode.Natural ? "DOĞAL" : "MANUEL";
        }

        public void Visible(bool value) => root.gameObject.SetActive(value);
        public void Dispose() { if (root) Object.Destroy(root.gameObject); }
    }
}
