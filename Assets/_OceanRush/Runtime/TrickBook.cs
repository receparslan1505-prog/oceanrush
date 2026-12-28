namespace OceanRush
{
    public readonly struct TrickRow
    {
        public readonly string Id, Name, NameEn, Input, InputEn, Condition, ConditionEn;
        public readonly int Base;
        public readonly bool Air;
        public readonly Trick Kind;
        public readonly SurfaceMove Surface;
        public TrickRow(string id,string name,string nameEn,string input,string inputEn,string condition,string conditionEn,int points,bool air,Trick kind=Trick.None,SurfaceMove surface=SurfaceMove.None)
        {
            Id=id; Name=name; NameEn=nameEn; Input=input; InputEn=inputEn;
            Condition=condition; ConditionEn=conditionEn; Base=points; Air=air; Kind=kind; Surface=surface;
        }
    }

    // Single table for the fifteen named moves: input, condition and base score.
    public static class TrickBook
    {
        public const int Count=15;
        public static readonly TrickRow[] All=
        {
            new TrickRow("front","Ön takla","Front flip","Beceri başparmağını aşağı kaydır · Q","Swipe the skill thumb down · Q","Havada, zincirde yer varsa","In the air, if the chain has room",300,true,Trick.Front),
            new TrickRow("back","Arka takla","Back flip","Beceri başparmağını yukarı kaydır · E","Swipe the skill thumb up · E","Havada, zincirde yer varsa","In the air, if the chain has room",300,true,Trick.Back),
            new TrickRow("spin","360","360","Beceri başparmağını sağa kaydır · F","Swipe the skill thumb right · F","Havada, zincirde yer varsa","In the air, if the chain has room",250,true,Trick.Spin),
            new TrickRow("reverse","Ters 360","Reverse 360","Beceri başparmağını sola kaydır · B","Swipe the skill thumb left · B","Havada, zincirde yer varsa","In the air, if the chain has room",280,true,Trick.Reverse),
            new TrickRow("spin540","540","540","Aynı sıçramada ikinci yatay kaydırma · F veya B","Second horizontal swipe in the same jump · F or B","Havada, 360 veya ters 360 tamamlandıktan sonra","In the air, after a 360 or reverse 360",340,true,Trick.Spin540),
            new TrickRow("grab","Ön tutuş","Toe grab","Beceri tarafının alt yarısında 0,36 sn tut · G","Hold the lower skill half for 0.36 s · G","Havada, takla ve dönüş yokken","In the air, with no flip or spin active",180,true,Trick.Grab),
            new TrickRow("heel","Arka tutuş","Heel grab","Beceri tarafının üst yarısında 0,36 sn tut · H","Hold the upper skill half for 0.36 s · H","Havada, takla ve dönüş yokken","In the air, with no flip or spin active",220,true,Trick.Heel),
            new TrickRow("pump","Ritmik hızlanma","Pump","Yön başparmağıyla inerken çömel, yükselirken yukarı çek · S sonra W","Crouch on the drop, pull up on the rise · S then W","Suda, eğim ve zaman penceresi uyunca","On the water, when slope and timing match",0,false,surface:SurfaceMove.Pump),
            new TrickRow("bottom","Dip dönüşü","Bottom turn","Yön başparmağını dipte yana yatır · A veya D","Bank the steer thumb sideways in the trough · A or D","Suda, yükseklik −0,34 altında ve hız ≥ 6","On the water, elevation below −0.34 and speed ≥ 6",100,false,surface:SurfaceMove.BottomTurn),
            new TrickRow("cutback","Tepe dönüşü","Cutback","Tepede yönü 0,26 sn içinde tersine çevir · A veya D","Reverse steer within 0.26 s near the crest · A or D","Suda, yükseklik 0,48 üstünde ve hız ≥ 6","On the water, elevation above 0.48 and speed ≥ 6",175,false,surface:SurfaceMove.Cutback),
            new TrickRow("snap","Snap","Snap","Tepede çöküp sert yana kır · S ile A veya D","Compress and snap sideways at the crest · S with A or D","Suda, yükseklik 0,48 üstünde, yön > 0,72, burun aşağı","On the water, elevation above 0.48, steer > 0.72, nose down",140,false,surface:SurfaceMove.Snap),
            new TrickRow("floater","Floater","Floater","Tepede burnu kaldır, yönü nötr tut · W","Lift the nose and keep steer neutral on the crest · W","Suda, yükseklik 0,55 üstünde 0,28 sn","On the water, elevation above 0.55 for 0.28 s",160,false,surface:SurfaceMove.Floater),
            new TrickRow("reentry","Reentry","Reentry","Tepeden inerken yana dön · A veya D","Turn sideways while dropping from the crest · A or D","Suda, tepeden sonra iniş eğiminde","On the water, on the descent after a crest",190,false,surface:SurfaceMove.Reentry),
            new TrickRow("carve","Carve","Carve","Yüz ortasında yana yay çiz · A veya D","Draw a sideways arc on the mid face · A or D","Suda, orta yükseklikte 0,32 sn","On the water, mid-face for 0.32 s",120,false,surface:SurfaceMove.Carve),
            new TrickRow("tube","Tüp","Tube","Tüp içinde merkeze yakın kal, havada zıplama","Stay near the tube centre and do not jump","Tüp açık, duvara çarpmadan temiz çıkış","Tube on, clean exit without hitting the wall",250,false,surface:SurfaceMove.TubeExit)
        };

        public static TrickRow Find(string id)
        {
            foreach(var row in All) if(row.Id==id) return row;
            return default;
        }

        public static int Base(Trick kind)=>kind switch
        {
            Trick.Front=>300, Trick.Back=>300, Trick.Spin=>250, Trick.Reverse=>280,
            Trick.Spin540=>340, Trick.Grab=>180, Trick.Heel=>220, _=>0
        };

        public static int Base(SurfaceMove move)=>move switch
        {
            SurfaceMove.Pump=>0, SurfaceMove.BottomTurn=>100, SurfaceMove.Cutback=>175,
            SurfaceMove.Snap=>140, SurfaceMove.Floater=>160, SurfaceMove.Reentry=>190,
            SurfaceMove.Carve=>120, SurfaceMove.TubeExit=>250, _=>0
        };

        public static string Label(Trick kind,bool english)=>kind switch
        {
            Trick.Spin=>"360°",
            Trick.Front=>english?"FRONT FLIP":"ÖN TAKLA",
            Trick.Back=>english?"BACK FLIP":"ARKA TAKLA",
            Trick.Grab=>english?"TOE GRAB":"ÖN TUTUŞ",
            Trick.Heel=>english?"HEEL GRAB":"ARKA TUTUŞ",
            Trick.Reverse=>english?"REVERSE 360":"TERS 360",
            Trick.Spin540=>"540°",
            _=>""
        };

        public static bool LeftHandSwapsPads(bool leftHand)=>leftHand;
        public static float SkillSide(bool leftHand)=>leftHand?0.25f:0.75f;
        public static float SteerSide(bool leftHand)=>leftHand?0.75f:0.25f;
    }
}
