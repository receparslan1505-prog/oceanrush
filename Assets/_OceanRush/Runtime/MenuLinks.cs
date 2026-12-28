using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    // Holds one live career preview texture and releases it when the stage changes.
    internal sealed class RoutePreviewCache
    {
        public Texture2D Texture { get; private set; }
        public int Stage { get; private set; }=-1;
        public int World { get; private set; }=-1;

        public Texture2D Get(BayLevel[] levels,int stage,int world)
        {
            if(Texture && Stage==stage && World==world)return Texture;
            Release();
            Texture=RoutePreview.Texture(RoutePreview.BuildLive(levels[stage],world));
            Texture.name="Route preview";
            Stage=stage;World=world;
            return Texture;
        }

        public void Release()
        {
            if(Texture)
            {
                if(Application.isPlaying)Object.Destroy(Texture);
                else Object.DestroyImmediate(Texture);
            }
            Texture=null;Stage=World=-1;
        }
    }

    public sealed partial class SurfRide
    {
        readonly RiderSelect select=new RiderSelect();
        readonly BoardInspect inspect=new BoardInspect();
        readonly RoutePreviewCache routeMap=new RoutePreviewCache();
        RectTransform productInfo,swatchBox,mapPanel;
        CanvasGroup productFade;
        Text productText,mapLabel;
        Image swatch;
        RawImage mapImage;
        int browseDir=1;
        bool blending;

        internal const float RiderBlendScale=.35f;

        void BuildLinks()
        {
            select.Reset(profile.rider);
            productInfo=RideHud.Box("Product info",card,.045f,.628f,.91f,.105f);
            productFade=productInfo.gameObject.AddComponent<CanvasGroup>();
            productFade.blocksRaycasts=false;productFade.interactable=false;
            swatchBox=RideHud.Box("Shirt",productInfo,.055f,.5f,0,0);
            RideHud.ColorBox(swatchBox,Color.white);
            swatchBox.GetComponent<Image>().sprite=disc;
            var inner=RideHud.Box("Swatch",swatchBox,.12f,.12f,.76f,.76f);
            RideHud.ColorBox(inner,Color.white);
            swatch=inner.GetComponent<Image>();swatch.sprite=disc;
            productText=Line(productInfo,"Description",.12f,0,.88f,1,new Color(.86f,.95f,.97f));
            productText.resizeTextMaxSize=46;
            productInfo.gameObject.SetActive(false);

            mapPanel=RideHud.Box("Route preview",sheet,.018f,.60f,.125f,.365f);
            RideHud.ColorBox(mapPanel,Ink);Round(mapPanel);
            var frame=RideHud.Box("Map frame",mapPanel,.08f,.17f,.84f,.79f);
            var map=RideHud.Box("Route map",frame,0,0,1,1);
            mapImage=map.gameObject.AddComponent<RawImage>();
            mapImage.raycastTarget=false;
            var fit=map.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio=RoutePreview.Width/(float)RoutePreview.Height;
            mapLabel=Line(mapPanel,"Route stage",.06f,.025f,.88f,.13f,Aqua);
            mapPanel.gameObject.SetActive(false);
        }

        void ResetLinks()
        {
            inspect.Reset();
            select.Reset(profile.rider);
            EndBlend();
        }

        static void Anchor(RectTransform r,float x,float y,float w,float h)
        {
            r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x+w,y+h);
            r.offsetMin=r.offsetMax=Vector2.zero;
        }

        void SyncLinks()
        {
            bool product=page==Page.Shop && shelf!=Category.World;
            productInfo.gameObject.SetActive(product);
            if(product)
            {
                Anchor(title.rectTransform,.04f,.80f,.92f,.085f);
                Anchor(caption.rectTransform,.045f,.74f,.91f,.058f);
            }
            else
            {
                Anchor(title.rectTransform,.04f,.742f,.92f,.128f);
                Anchor(caption.rectTransform,.04f,.654f,.92f,.071f);
                EndBlend();
            }
            mapPanel.gameObject.SetActive(page==Page.Career);
        }

        void ShowRider(RiderCard c)
        {
            productText.text=c.Description;
            swatchBox.gameObject.SetActive(true);
            swatch.color=c.Shirt;
            float size=card.rect.height>1?Mathf.Min(card.rect.height*.07f,card.rect.width*.06f):64;
            swatchBox.sizeDelta=Vector2.one*size;
            float width=productInfo.rect.width;
            if(width>1)
            {
                var settings=productText.GetGenerationSettings(new Vector2(width*.86f,productInfo.rect.height));
                settings.resizeTextForBestFit=false;settings.fontSize=productText.resizeTextMaxSize;
                float text=Mathf.Min(width*.86f,productText.cachedTextGeneratorForLayout.GetPreferredWidth(c.Description,settings)/productText.pixelsPerUnit+24);
                float gap=size*.35f,left=(width-text-size-gap)*.5f;
                Anchor(swatchBox,left/width+size*.5f/width,.5f,0,0);
                swatchBox.sizeDelta=Vector2.one*size;
                Anchor(productText.rectTransform,(left+size+gap)/width,0,text/width,1);
            }
            else Anchor(productText.rectTransform,.12f,0,.88f,1);
            if(c.Shortfall>0)caption.text+="   •   "+ShortfallText(c.Shortfall,profile.english);
        }

        internal static string ShortfallText(int missing,bool en)=>
            en?missing+" gold short":missing+" altın eksik";

        void ShowBoard(BoardCard c)
        {
            productText.text=c.Description;
            swatchBox.gameObject.SetActive(false);
            Anchor(productText.rectTransform,0,0,1,1);
        }

        void BrowseRider(int step)
        {
            if(select.Index!=item)select.Reset(item);
            if(step<0)select.Prev();else select.Next();
            item=select.Index;browseDir=step<0?-1:1;
            notice="";RefreshPanel();
            blending=true;
            ApplyBlend();
        }

        void ApplyBlend()
        {
            float t=Mathf.SmoothStep(0,1,select.Progress),rest=1-t;
            productFade.alpha=Mathf.Lerp(.2f,1,t);
            float shift=profile.reducedMotion?0:rest*browseDir*card.rect.width*.04f;
            productInfo.anchoredPosition=new Vector2(shift,0);
            title.rectTransform.anchoredPosition=new Vector2(shift,0);
            caption.rectTransform.anchoredPosition=new Vector2(shift,0);
            if(Body && Body.parent==Deck)
                Body.localRotation=Quaternion.Euler(0,profile.reducedMotion?0:rest*browseDir*35,0);
            if(select.Progress>=1)EndBlend();
        }

        void EndBlend()
        {
            if(!blending)return;
            blending=false;
            productFade.alpha=1;
            productInfo.anchoredPosition=Vector2.zero;
            title.rectTransform.anchoredPosition=Vector2.zero;
            caption.rectTransform.anchoredPosition=Vector2.zero;
            if(Body && Body.parent==Deck)Body.localRotation=Quaternion.identity;
        }

        void LinkStep(float dt)
        {
            if(page!=Page.Shop || !lobby)return;
            if(shelf==Category.Board)
            {
                inspect.Step(dt);
                if(boardHull)TurnBoard();
            }
            else if(shelf==Category.Rider && blending)
            {
                select.Step(dt*RiderBlendScale);
                ApplyBlend();
            }
        }

        // The stage list starts a ride on the first tap, so preview the highlighted stage of this chapter.
        internal static int CareerPreviewStage(int world,int chapter,int access)
        {
            int first=Mathf.Clamp(chapter,0,3)*5;
            int slot=Mathf.Clamp(access-1-first,0,4);
            return world*20+first+slot;
        }

        void ShowRouteMap()
        {
            int stage=CareerPreviewStage(profile.world,chapter,profile.access[profile.world]);
            mapImage.texture=routeMap.Get(levels,stage,profile.world);
            var data=levels[stage];
            mapLabel.text=$"{stage%20+1:00}   "+(profile.CanPlay(stage)?L(data.title,data.titleEn):L("Kilitli","Locked"));
        }

        internal const float ResultClearance=1.6f;

        internal static float ResultWater(float x,float z,float time,BreakProfile profile)
        {
            float y=Swell.Surface(x,z,time,profile);
            if(!profile.Traverse)return y;
            var row=new BreakRow(z,time,profile);
            float reach=.23f+row.Breaking*1.8f;
            float u=(x*row.Side-row.Bank+.23f)/reach;
            if(u>=0 && u<=1)
            {
                float top=row.Height(row.Side*row.Bank);
                float drop=row.Breaking*(u*u*1.65f-.65f*Mathf.Sin(u*3.14f));
                y=Mathf.Max(y,top+.13f-drop);
            }
            return y;
        }

        internal static float ResultLift(Vector3 deck,Vector3 eye,float time,BreakProfile profile)
        {
            var target=deck+Vector3.up*.2f;
            float lift=Mathf.Max(0,ResultWater(eye.x,eye.z,time,profile)+ResultClearance-eye.y);
            const int samples=16;
            for(int i=3;i<=samples;i++)
            {
                float f=i/(float)samples;
                var q=Vector3.Lerp(target,eye,f);
                float need=ResultWater(q.x,q.z,time,profile)+.2f;
                if(q.y<need)lift=Mathf.Max(lift,(need-q.y)/f);
            }
            return lift;
        }

        static readonly float[] ResultYaws={35,-35,70,-70,110,-110,150,-150,180};

        // Keep the standard framing when the board is visible; otherwise orbit and raise the eye.
        internal static Vector3 ResultEye(Vector3 deck,float aspect,float time,BreakProfile profile)
        {
            var eye=LobbyBaseEye(deck,aspect,0);
            float lift=ResultLift(deck,eye,time,profile);
            if(lift>.8f)
            {
                float best=lift;
                foreach(float yaw in ResultYaws)
                {
                    var other=LobbyBaseEye(deck,aspect,yaw);
                    float need=ResultLift(deck,other,time,profile);
                    float cost=need+Mathf.Abs(yaw)*.008f;
                    if(cost<best){best=cost;eye=other;lift=need;}
                }
            }
            eye.y+=lift;
            return eye;
        }

        bool resultFramed;
        Vector3 resultEye,resultDeck;
        double resultTime;
        float resultAspect;
    }
}
