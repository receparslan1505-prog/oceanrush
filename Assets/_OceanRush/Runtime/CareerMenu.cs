using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        enum Page { Bay, Career, Shop, Quests, Settings, Result, Explore, Wildlife, Credits, Cup, Notices }
        Page page;
        SessionMode mode;
        Category shelf;
        int item,chapter,deltaCoins,deltaXp;
        long runId;
        string notice="";
        RectTransform card;
        Text bank,title,caption,footer;
        readonly List<(RectTransform rect,Text label,Action click)> buttons=new();
        int used;
        static Color Teal=new Color(.04f,.31f,.39f);
        static Color Orange=new Color(.92f,.285f,.12f);
        string L(string tr,string en)=>profile.english?en:tr;
        string WorldName=>Catalog.Names[2][RideWorld];

        void BuildPanel(Transform safe)
        {
            rail=RideHud.Box("Course status",safe,0,0,1,1);
            home=Line(rail,"Quit",.018f,.045f,.103f,.092f,Ink,true);
            metrics=Line(rail,"Run",.25f,.88f,.47f,.075f,Ink,true);
            hint=Line(rail,"Coach",.14f,.035f,.72f,.105f,Ink,true);
            sheet=RideHud.Box("Travel desk",safe,0,0,1,1);
            replayLabel=Line(safe,"Replay",.04f,.07f,.31f,.105f,Ink,true);
            replayLabel.transform.parent.gameObject.SetActive(false);
            card=RideHud.Box("Panel",sheet,.40f,.035f,.575f,.93f);
            RideHud.ColorBox(card,Ink);
            bank=Line(card,"Balance",.045f,.90f,.91f,.055f,Aqua);
            title=Line(card,"Title",.04f,.742f,.92f,.128f,Color.white);
            caption=Line(card,"Details",.04f,.654f,.92f,.071f,Color.white);
            footer=Line(card,"Note",.04f,.022f,.92f,.06f,Aqua);
            BuildControls();BuildJet();BuildLinks();
        }

        void Button(string label,float x,float y,float w,float h,Action click,bool hot=false)
        {
            if(used==buttons.Count)
            {
                var rect=RideHud.Box("Action",card,0,0,1,1);
                RideHud.ColorBox(rect,Teal);
                Round(rect);
                buttons.Add((rect,Line(rect,"Label",.04f,.15f,.92f,.70f,Color.white),null));
            }
            var b=buttons[used++];
            b.rect.gameObject.SetActive(true);
            b.rect.anchorMin=new Vector2(x,y);
            b.rect.anchorMax=new Vector2(x+w,y+h);
            b.rect.GetComponent<Image>().color=click==null?new Color(.075f,.18f,.24f):hot?Orange:Teal;
            b.label.text=label;
            b.label.color=click==null?new Color(.6f,.75f,.79f):Color.white;
            if(page==Page.Shop)
            {
                b.label.rectTransform.anchorMin=new Vector2(.055f,.276f);
                b.label.rectTransform.anchorMax=new Vector2(.945f,.724f);
                if(hot && click!=null && y>.4f){b.rect.GetComponent<Image>().color=Aqua;b.label.color=Ink;}
            }
            else
            {
                b.label.rectTransform.anchorMin=new Vector2(.04f,.15f);
                b.label.rectTransform.anchorMax=new Vector2(.96f,.85f);
            }
            buttons[used-1]=(b.rect,b.label,click);
        }
        void Cell(int slot,string label,Action action,bool hot=false)
            =>Button(label,.045f+.464f*(slot%2),.462f-.176f*(slot/2),.446f,.152f,action,hot);

        void Menu(Page p)
        {
            rotation=0;dragging=null;ResetLinks();
            page=p; notice="";
            if(p==Page.Career) chapter=(profile.access[profile.world]-1)/5;
            if(p==Page.Shop) item=profile.Selected(shelf);
            RefreshPanel();
        }
        void SaveOption(Action change)
        {
            change(); Persist();RefreshPanel();
        }
        void RefreshPanel()
        {
            bool visible=lobby||finished;
            sheet.gameObject.SetActive(visible); rail.gameObject.SetActive(!visible);
            hud.Visible(!visible);
            wind.mute=foamAudio.mute=tubeAudio.mute=visible||profile.quietFx;
            cues.mute=profile.quietFx;
            spill.Mute(profile.quietFx);
            music.volume=profile.mute?0:.17f;
            if(!visible) return;
            profile.Calendar(DateTime.UtcNow);
            input.LeftHand=profile.leftHand;
            input.Sensitivity=.7f+.3f*profile.sensitivity;
            hud.Translate(profile.english);
            home.text=L("KOY","HOME");

            counter.gameObject.SetActive(page==Page.Shop);
            dragTip.transform.parent.gameObject.SetActive(page==Page.Shop && shelf!=Category.World);
            if(page!=Page.Shop)rotation=0;
            SyncLinks();
            ApplyCollection();
            int total=0;
            foreach(int n in profile.medals) total+=n;
            bank.rectTransform.anchorMax=new Vector2(page==Page.Shop?.818f:.955f,.955f);
            bank.text=$"{profile.coins} {L("ALTIN","GOLD")}    /    {profile.xp} XP    /    {total} {L("YILDIZ","STARS")}";
            title.text="OCEAN RUSH";
            caption.text=WorldName+"    •    "+L("Rekor ","Best ")+profile.record;
            footer.text=notice.Length>0?notice:lastRun;
            used=0;
            switch(page)
            {
                case Page.Bay:
                    Cell(0,LobbyAction(0,profile.english),()=>Menu(Page.Career),true);
                    Cell(1,LobbyAction(1,profile.english),()=>PlayCourse(-1));
                    Cell(2,LobbyAction(2,profile.english),()=>PlayCourse(-2));
                    Button(LobbyAction(3,profile.english),.51f,.286f,.20f,.152f,()=>PlayCourse(-3));
                    Button(LobbyAction(4,profile.english),.72f,.286f,.235f,.152f,()=>Menu(Page.Explore),true);
                    Cell(4,LobbyAction(5,profile.english),()=>Menu(Page.Shop));
                    Button(LobbyAction(6,profile.english),.509f,.11f,.22f,.152f,()=>Menu(Page.Quests));
                    Button(LobbyAction(7,profile.english),.739f,.11f,.216f,.152f,()=>Menu(Page.Settings));
                    break;
                case Page.Explore: ExploreMenu(); break;
                case Page.Wildlife: WildlifeMenu(); break;
                case Page.Career:
                    PrefetchGhosts();
                    ShowRouteMap();
                    title.text=WorldName;
                    caption.text=L("Bölümler","Stages")+$"   {chapter*5+1} – {chapter*5+5}   /   20";
                    for(int j=0;j<5;j++)
                    {
                        int id=profile.world*20+chapter*5+j;
                        var data=levels[id];
                        bool open=profile.CanPlay(id);
                        Cell(j,$"{id%20+1:00}   "+(open?L(data.title,data.titleEn)+"  "+profile.medals[id]+"/3":L("Kilitli","Locked")),
                            open?()=>PlayCourse(id):null,id%20+1==profile.access[profile.world]);
                    }
                    Button("‹",.51f,.11f,.102f,.152f,()=>{chapter=(chapter+3)%4;RefreshPanel();});
                    Button("›",.621f,.11f,.102f,.152f,()=>{chapter=(chapter+1)%4;RefreshPanel();});
                    Button(L("Koy","Home"),.735f,.11f,.22f,.152f,GoHome);
                    break;
                case Page.Shop: Shop(); break;
                case Page.Credits: Credits(); break;
                case Page.Notices: PackageNotices(); break;
                case Page.Settings:
                    title.text=L("Ayarlar","Settings");
                    string On(bool yes)=>yes?L("Açık","On"):L("Kapalı","Off");
                    caption.text="";
                    Button(L("Sabit kamera  ","Steady cam  ")+On(profile.reducedMotion),.045f,.635f,.29f,.106f,
                        ()=>SaveOption(()=>profile.reducedMotion=!profile.reducedMotion),profile.reducedMotion);
                    Button(L("Efekt sesi  ","Effects  ")+On(!profile.quietFx),.345f,.635f,.29f,.106f,
                        ()=>SaveOption(()=>profile.quietFx=!profile.quietFx));
                    Button(L("Kusursuz iniş  ","Perfect landing  ")+On(profile.perfectLandingSlow),.645f,.635f,.29f,.106f,
                        ()=>SaveOption(()=>profile.perfectLandingSlow=!profile.perfectLandingSlow),profile.perfectLandingSlow);
                    Cell(0,profile.english?"English   /   TR":"Türkçe   /   EN",()=>SaveOption(()=>profile.english=!profile.english));
                    Cell(1,L("Solak  ","Left hand  ")+On(profile.leftHand),()=>SaveOption(()=>profile.leftHand=!profile.leftHand));
                    Cell(2,L("Müzik  ","Music  ")+On(!profile.mute),()=>SaveOption(()=>profile.mute=!profile.mute));
                    Cell(3,L("Titreşim  ","Vibration  ")+On(!profile.noVibration),()=>SaveOption(()=>profile.noVibration=!profile.noVibration));
                    Cell(4,L("Hassasiyet","Sensitivity")+" "+Mathf.RoundToInt(input.Sensitivity*100)+"%",()=>SaveOption(()=>profile.sensitivity=(profile.sensitivity+1)%3));
                    Button(profile.eco?"30 FPS":"60 FPS",.51f,.11f,.21f,.152f,()=>SaveOption(()=>profile.eco=!profile.eco));
                    Button(L("Koy","Home"),.735f,.11f,.22f,.152f,GoHome);
                    break;
                case Page.Quests:
                    QuestMenu();
                    Button(L("Koy","Home"),.74f,.115f,.215f,.149f,GoHome);
                    break;
                case Page.Cup: CupMenu(); break;
                case Page.Result:
                    title.text=Exploring?L("Keşif bitti","Explore complete"):mode==SessionMode.Sprint?L("Süre doldu","Time up"):primary?L("Hedef tamam","Stage clear"):L("Tekrar dene","Try again");
                    caption.text=Exploring?$"{Points}  •  {L("Keşif rekoru","Explore best")} {profile.exploreBest}   •   {motion.Cleared} {L("tüp","tubes")}":$"{Points} {L("puan","points")}    +{deltaCoins} {L("altın","gold")}    +{deltaXp} XP";
                    LineResult();
                    Cell(4,L("Tekrar","Retry"),()=>PlayCourse(selected));
                    Cell(5,L("Koy","Home"),GoHome);
                    break;
            }
            for(int i=used;i<buttons.Count;i++) buttons[i].rect.gameObject.SetActive(false);
        }
        void LineResult()
        {
            if(replay.Count>=2)
                Button(L("Hareketi izle","Watch replay"),.045f,.46f,.31f,.15f,BeginReplay,true);
            string outcome=level==null?L("Süre doldu","Time up"):primary?L("Hedef tamam","Goal met"):
                L("Eksik hedef • ","Missed goal • ")+NameOf(level.goals[0].kind);
            footer.text=RideHud.LastLanding(motion.Landing,profile.english)+"    /    "+outcome;
            float left=replay.Count>=2?.37f:.045f;
            Button(motion.Barrels?$"{motion.Skills.TubeSeconds:F1} s    •    {L("İdeal","Ideal")} {motion.Skills.IdealSeconds:F1} s    •    +{motion.Skills.ExitBonus}":level==null?$"{(int)motion.Distance} m   ×{motion.Landing.BestCombo}":Goals(),left,.46f,.955f-left,.15f,null);
            if(level!=null && primary && selected%20<19) Cell(2,L("Sonraki","Next"),()=>PlayCourse(selected+1),true);
            if(Exploring) Cell(3,L("Keşif","Explore"),()=>{GoHome();Menu(Page.Explore);});
            else Cell(3,L("Bölümler","Stages"),()=>Menu(Page.Career));
        }
        void Shop()
        {
            title.text=Catalog.Names[(int)shelf][item];
            bool owned=profile.Owns(shelf,item),selectedItem=profile.Selected(shelf)==item;
            int cost=Catalog.Price(shelf,item);
            dragTip.text=L("Döndürmek için sürükle","Drag to rotate");
            counter.text=$"{item+1:00}   /   {Catalog.Names[(int)shelf].Length:00}";
            if(shelf==Category.Board)counter.text+=$"    •    {outlines[item].length:F2} m";
            if(notice=="")footer.text=shelf==Category.Board?$"{outlines[item].fins} "+L("yüzgeç","fins"):L("OCEAN RUSH   /   KOLEKSİYON","OCEAN RUSH   /   COLLECTION");
            if(notice=="" && shelf==Category.Rider && item==1)
                footer.text="Meshy  ·  CC BY 4.0  ·  "+L("Düzenlendi","Adapted");
            RiderCard riderCard=default;
            if(shelf==Category.Rider)
            {
                riderCard=RiderSelect.Of(item,profile,profile.english);
                title.text=riderCard.Name;owned=riderCard.Owned;selectedItem=riderCard.Equipped;cost=riderCard.Price;
            }
            else if(shelf==Category.Board)
            {
                var boardCard=BoardInspect.Of(item,profile,profile.english);
                title.text=boardCard.Name;owned=boardCard.Owned;selectedItem=boardCard.Equipped;cost=boardCard.Price;
                ShowBoard(boardCard);
            }
            caption.text=selectedItem?L("Seçili","Equipped"):owned?L("Koleksiyonda","Owned"):L("Kilitli   •   ","Locked   •   ")+cost+L(" altın"," gold");
            if(shelf==Category.Rider)
            {
                ShowRider(riderCard);
                if(blending)ApplyBlend();
            }
            for(int j=0;j<3;j++)
            {
                var c=(Category)j;
                Button(j==0?L("Sörfçü","Rider"):j==1?L("Tahta","Board"):L("Dünya","World"),
                    .045f+.31f*j,.46f,.29f,.15f,()=>{shelf=c;Menu(Page.Shop);},shelf==c);
            }
            void Browse(int step)
            {
                if(shelf==Category.Rider){BrowseRider(step);return;}
                int count=Catalog.Names[(int)shelf].Length;
                item=(item+step+count)%count;notice="";RefreshPanel();
            }
            Button("‹",.045f,.286f,.169f,.135f,()=>Browse(-1));
            Button("›",.786f,.286f,.169f,.135f,()=>Browse(1));
            Button(selectedItem?L("Kullanımda","Equipped"):owned?L("Seç","Equip"):L("Satın al","Buy"),.045f,.11f,.91f,.152f,selectedItem?null:()=>{
                if(profile.Equip(shelf,item)){notice=L("Seçildi","Equipped");Persist();}
                else notice=L("Yetersiz altın","Not enough gold");
                RefreshPanel();
            },true);
            Button("×",.84f,.833f,.139f,.143f,()=>{ResetLinks();GoHome();});
        }
        void GoHome()
        {
            FinishSample();
            if(!finished && !motion.Landing.Fallen)BankRun();
            page=Page.Bay;notice="";lobby=true;selected=-1;level=null;cupRoute=null;Restart();
        }
        bool HandlePanel(bool tap,Vector2 pos)
        {
            if(testingLegacy && !finished) return false;
            if(lobby||finished)
            {
                RotatePreview(tap,pos);
                if(tap && dragging==null) for(int i=0;i<used;i++)
                    if(RectTransformUtility.RectangleContainsScreenPoint(buttons[i].rect,pos))
                    { buttons[i].click?.Invoke();break; }
                return true;
            }
            if(tap && holdButton.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(holdButton,pos))
            {PauseRun(!suspended);return true;}
            if(suspended)return true;
            if(tap && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)home.transform.parent,pos))
            { GoHome();return true; }
            return false;
        }
    }
}
